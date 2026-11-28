using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Application.Options;
using CoopWallet.Domain;
using Microsoft.Extensions.Logging;

namespace CoopWallet.Application.Services;

public sealed class AuthService(
    IMemberRepository members,
    IAccountRepository accounts,
    IRefreshTokenRepository refreshTokens,
    IVerificationTokenRepository verificationTokens,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IUnitOfWork unitOfWork,
    IClock clock,
    IDemoMode demoMode,
    IEmailSender emailSender,
    INotificationService notifications,
    ILogger<AuthService> logger) : IAuthService
{
    private const string InvalidCredentials = "Correo o contraseña inválidos.";
    private const string InvalidCode = "Código inválido o vencido.";

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var email = InputGuard.NormalizeEmail(request.Email);
        var memberNumber = InputGuard.RequireText(request.MemberNumber, 3, 30, "memberNumber", "El número de socio").ToUpperInvariant();
        var fullName = InputGuard.RequireText(request.FullName, 2, 150, "fullName", "El nombre completo");
        InputGuard.ValidatePassword(request.Password);

        if (await members.GetByEmailAsync(email, cancellationToken) is not null ||
            await members.GetByMemberNumberAsync(memberNumber, cancellationToken) is not null)
        {
            throw new AppException(409, "member_already_exists", "El correo o número de socio ya está registrado.");
        }

        var member = new Member
        {
            MemberNumber = memberNumber,
            FullName = fullName,
            Email = email,
            Role = Roles.Socio,
            EmailVerified = false,
            CreatedAtUtc = clock.UtcNow
        };
        var code = SecurityHash.NewCode();
        member.PasswordHash = passwordHasher.HashPassword(member, request.Password);
        await members.AddAsync(member, cancellationToken);
        await verificationTokens.AddAsync(new VerificationToken
        {
            MemberId = member.Id,
            Purpose = VerificationPurpose.EmailVerification,
            CodeHash = SecurityHash.Code(member.Id.ToString(), code),
            CreatedAtUtc = clock.UtcNow,
            ExpiresAtUtc = clock.UtcNow.AddMinutes(SecurityRules.VerificationCodeLifetimeMinutes)
        }, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (demoMode.Enabled)
        {
            logger.LogWarning("DemoMode activo: se expone el código de verificación del socio {MemberId}. Solo para demostración académica.", member.Id);
            await notifications.CreateAsync(member.Id, "Verifica tu correo",
                $"Código de demostración: {code}. Vence en 15 minutos. No uses DemoMode en producción.",
                NotificationKind.Security, member.Id, cancellationToken);
            return new RegisterResponse(member.Id,
                "Registro creado. DemoMode expone el código de verificación solo en esta respuesta.", code);
        }

        await TrySendEmailAsync(member.Email, "Verifica tu correo de CoopWallet",
            $"<p>Tu código de verificación es <strong>{code}</strong>. Vence en 15 minutos.</p>", cancellationToken);
        return new RegisterResponse(member.Id,
            "Registro creado. Si el correo está disponible, recibirás un código de verificación.", null);
    }

    public async Task<MessageResponse> VerifyEmailAsync(VerifyEmailRequest request, CancellationToken cancellationToken = default)
    {
        var email = InputGuard.NormalizeEmail(request.Email);
        var member = await members.GetByEmailAsync(email, cancellationToken) ??
            throw new AppException(400, "invalid_verification_code", InvalidCode);
        var token = await verificationTokens.GetActiveAsync(member.Id, VerificationPurpose.EmailVerification, cancellationToken) ??
            throw new AppException(400, "invalid_verification_code", InvalidCode);

        if (!ConsumeCode(token, member.Id, request.Code, clock.UtcNow))
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw new AppException(400, "invalid_verification_code", InvalidCode);
        }

        member.EmailVerified = true;
        member.FailedAccessCount = 0;
        member.LockoutEndUtc = null;
        if (await accounts.GetByMemberIdAsync(member.Id, cancellationToken: cancellationToken) is null)
        {
            var accountNumber = await NewAccountNumberAsync(cancellationToken);
            await accounts.AddAsync(new Account
            {
                MemberId = member.Id,
                AccountNumber = accountNumber,
                Balance = 0m,
                Currency = "HNL",
                CreatedAtUtc = clock.UtcNow
            }, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await notifications.CreateAsync(member.Id, "Cuenta verificada", "Tu correo ya está verificado. Ya puedes iniciar sesión.",
            NotificationKind.Security, member.Id, cancellationToken);
        return new MessageResponse("Correo verificado correctamente.");
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var email = InputGuard.NormalizeEmail(request.Email);
        var member = await members.GetByEmailAsync(email, cancellationToken);
        if (member is null)
        {
            throw new AppException(401, "invalid_credentials", InvalidCredentials);
        }

        EnsureCanLogin(member, clock.UtcNow);
        if (!member.EmailVerified)
        {
            throw new AppException(403, "email_not_verified", "Debes verificar tu correo antes de iniciar sesión.");
        }

        if (!passwordHasher.VerifyHashedPassword(member, request.Password, member.PasswordHash))
        {
            member.FailedAccessCount++;
            if (member.FailedAccessCount >= SecurityRules.MaximumFailedLogins)
            {
                member.LockoutEndUtc = clock.UtcNow.Add(SecurityRules.LockoutDuration);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw new AppException(401, "invalid_credentials", InvalidCredentials);
        }

        member.FailedAccessCount = 0;
        member.LockoutEndUtc = null;
        return await IssueTokensAsync(member, cancellationToken);
    }

    public async Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        var hash = SecurityHash.Sha256(request.EffectiveRefreshToken);
        var token = await refreshTokens.GetByHashAsync(hash, cancellationToken);
        if (token is null)
        {
            throw new AppException(401, "invalid_refresh_token", "La sesión de actualización es inválida.");
        }

        var member = await members.GetByIdAsync(token.MemberId, cancellationToken);
        if (member is null)
        {
            throw new AppException(401, "invalid_refresh_token", "La sesión de actualización es inválida.");
        }

        if (token.RevokedAtUtc.HasValue)
        {
            await refreshTokens.RevokeSessionAsync(member.Id, token.SessionId, clock.UtcNow, cancellationToken: cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw new AppException(401, "refresh_token_reused", "La sesión fue revocada. Inicia sesión nuevamente.");
        }

        if (token.ExpiresAtUtc <= clock.UtcNow)
        {
            throw new AppException(401, "refresh_token_expired", "La sesión de actualización venció. Inicia sesión nuevamente.");
        }

        EnsureCanLogin(member, clock.UtcNow);
        if (!member.EmailVerified)
        {
            throw new AppException(401, "invalid_refresh_token", "La cuenta no está verificada.");
        }

        var rawToken = SecurityHash.NewOpaqueToken();
        var newHash = SecurityHash.Sha256(rawToken);
        var expiresAt = clock.UtcNow.Add(tokenService.RefreshTokenLifetime);
        token.RevokedAtUtc = clock.UtcNow;
        token.ReplacedByTokenHash = newHash;
        await refreshTokens.AddAsync(new RefreshToken
        {
            MemberId = member.Id,
            SessionId = token.SessionId,
            TokenHash = newHash,
            CreatedAtUtc = clock.UtcNow,
            ExpiresAtUtc = expiresAt,
            Device = token.Device
        }, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var access = tokenService.CreateAccessToken(member);
        return AuthResult(access, rawToken, expiresAt, member);
    }

    public async Task LogoutAsync(LogoutRequest request, CancellationToken cancellationToken = default)
    {
        var hash = SecurityHash.Sha256(request.EffectiveRefreshToken);
        var token = await refreshTokens.GetByHashAsync(hash, cancellationToken);
        if (token is { RevokedAtUtc: null })
        {
            await refreshTokens.RevokeSessionAsync(token.MemberId, token.SessionId, clock.UtcNow, cancellationToken: cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<MessageResponse> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default)
    {
        var email = InputGuard.NormalizeEmail(request.Email);
        var member = await members.GetByEmailAsync(email, cancellationToken);
        var generic = new MessageResponse("Si la cuenta existe y está verificada, recibirás instrucciones para restablecer la contraseña.");
        if (member is null || !member.EmailVerified || member.IsBlocked)
        {
            return generic;
        }

        var code = SecurityHash.NewCode();
        await verificationTokens.InvalidateActiveAsync(member.Id, VerificationPurpose.PasswordReset, clock.UtcNow, cancellationToken);
        await verificationTokens.AddAsync(new VerificationToken
        {
            MemberId = member.Id,
            Purpose = VerificationPurpose.PasswordReset,
            CodeHash = SecurityHash.Code(member.Id.ToString(), code),
            CreatedAtUtc = clock.UtcNow,
            ExpiresAtUtc = clock.UtcNow.AddMinutes(SecurityRules.VerificationCodeLifetimeMinutes)
        }, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (demoMode.Enabled)
        {
            logger.LogWarning("DemoMode: código de restablecimiento para {Email}: {Code}. No se afirma entrega por correo.", email, code);
            await notifications.CreateAsync(member.Id, "Restablecimiento de contraseña",
                $"Código de demostración: {code}. Vence en 15 minutos.", NotificationKind.Security, member.Id, cancellationToken);
        }
        else
        {
            await TrySendEmailAsync(member.Email, "Restablece tu contraseña",
                $"<p>Tu código es <strong>{code}</strong>. Vence en 15 minutos.</p>", cancellationToken);
        }

        return generic;
    }

    public async Task<MessageResponse> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default)
    {
        var email = InputGuard.NormalizeEmail(request.Email);
        InputGuard.ValidatePassword(request.NewPassword);
        var member = await members.GetByEmailAsync(email, cancellationToken) ??
            throw new AppException(400, "invalid_reset_code", InvalidCode);
        var token = await verificationTokens.GetActiveAsync(member.Id, VerificationPurpose.PasswordReset, cancellationToken) ??
            throw new AppException(400, "invalid_reset_code", InvalidCode);
        if (!ConsumeCode(token, member.Id, request.Code, clock.UtcNow))
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw new AppException(400, "invalid_reset_code", InvalidCode);
        }

        member.PasswordHash = passwordHasher.HashPassword(member, request.NewPassword);
        member.FailedAccessCount = 0;
        member.LockoutEndUtc = null;
        await refreshTokens.RevokeAllAsync(member.Id, clock.UtcNow, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await notifications.CreateAsync(member.Id, "Contraseña actualizada", "Todas tus sesiones anteriores fueron revocadas.",
            NotificationKind.Security, member.Id, cancellationToken);
        return new MessageResponse("Contraseña restablecida. Inicia sesión con la nueva contraseña.");
    }

    private async Task<string> NewAccountNumberAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var candidate = $"CW-{Random.Shared.Next(1_000_000, 9_999_999)}";
            if (await accounts.GetByNumberAsync(candidate, cancellationToken) is null)
            {
                return candidate;
            }
        }

        throw new AppException(409, "account_number_conflict", "No se pudo asignar un número de cuenta. Intenta verificar nuevamente.");
    }

    private bool ConsumeCode(VerificationToken token, Guid memberId, string code, DateTime now)
    {
        if (token.UsedAtUtc.HasValue || token.ExpiresAtUtc <= now)
        {
            return false;
        }

        token.Attempts++;
        if (!SecurityHash.FixedTimeEquals(token.CodeHash, SecurityHash.Code(memberId.ToString(), code)))
        {
            if (token.Attempts >= SecurityRules.MaximumCodeAttempts)
            {
                token.UsedAtUtc = now;
            }

            return false;
        }

        token.UsedAtUtc = now;
        return true;
    }

    private static void EnsureCanLogin(Member member, DateTime now)
    {
        if (member.IsBlocked)
        {
            throw new AppException(403, "account_blocked", "La cuenta está bloqueada por un administrador.");
        }

        if (member.LockoutEndUtc is { } lockoutEnd && lockoutEnd > now)
        {
            throw new AppException(401, "invalid_credentials", InvalidCredentials);
        }

        if (member.LockoutEndUtc.HasValue && member.LockoutEndUtc <= now)
        {
            member.LockoutEndUtc = null;
            member.FailedAccessCount = 0;
        }
    }

    private async Task<AuthResponse> IssueTokensAsync(Member member, CancellationToken cancellationToken)
    {
        var rawToken = SecurityHash.NewOpaqueToken();
        var expiresAt = clock.UtcNow.Add(tokenService.RefreshTokenLifetime);
        await refreshTokens.AddAsync(new RefreshToken
        {
            MemberId = member.Id,
            TokenHash = SecurityHash.Sha256(rawToken),
            CreatedAtUtc = clock.UtcNow,
            ExpiresAtUtc = expiresAt,
            Device = null
        }, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return AuthResult(tokenService.CreateAccessToken(member), rawToken, expiresAt, member);
    }

    private static AuthResponse AuthResult(AccessTokenResult access, string refreshToken, DateTime refreshExpiresAt, Member member) => new()
    {
        AccessToken = access.Token,
        AccessTokenExpiresAtUtc = access.ExpiresAtUtc,
        RefreshToken = refreshToken,
        RefreshTokenExpiresAtUtc = refreshExpiresAt,
        Member = new MemberSummary(member.Id, member.MemberNumber, member.FullName, member.Email, member.Role),
        User = new MemberSummary(member.Id, member.MemberNumber, member.FullName, member.Email, member.Role)
    };

    private async Task TrySendEmailAsync(string email, string subject, string htmlBody, CancellationToken cancellationToken)
    {
        try
        {
            await emailSender.SendAsync(email, subject, htmlBody, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "No se pudo enviar el correo a {Email}. No se afirma entrega.", email);
        }
    }
}
