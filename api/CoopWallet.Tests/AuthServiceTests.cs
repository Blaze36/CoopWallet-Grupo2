using CoopWallet.Application;
using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Application.Options;
using CoopWallet.Application.Services;
using CoopWallet.Domain;
using CoopWallet.Infrastructure;
using CoopWallet.Infrastructure.Data;
using CoopWallet.Infrastructure.Repositories;
using CoopWallet.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace CoopWallet.Tests;

public sealed class AuthServiceTests : IAsyncLifetime
{
    private readonly Guid _memberId = Guid.Parse("30000000-0000-0000-0000-000000000001");
    private readonly FixedClock _clock = new(DateTime.UtcNow);
    private readonly Mock<INotificationService> _notifications = new();
    private readonly Mock<IEmailSender> _emails = new();
    private AppDbContext _context = null!;
    private AuthService _service = null!;
    private Member _member = null!;

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        _context = new AppDbContext(options);
        var hasher = new IdentityPasswordHasher();
        _member = new Member
        {
            Id = _memberId,
            MemberNumber = "AUTH-001",
            FullName = "Usuario Auth",
            Email = "auth@test.local",
            Role = Roles.Socio,
            EmailVerified = true,
            CreatedAtUtc = _clock.UtcNow
        };
        _member.PasswordHash = hasher.HashPassword(_member, "Socio123!");
        _context.Members.Add(_member);
        await _context.SaveChangesAsync();
        _service = new AuthService(
            new MemberRepository(_context), new AccountRepository(_context),
            new RefreshTokenRepository(_context), new VerificationTokenRepository(_context),
            hasher, new JwtTokenService(Options.Create(new JwtOptions { Key = "test-only-signing-key-with-32-characters" }), _clock),
            new UnitOfWork(_context), _clock, new DemoModeOptions { Enabled = true },
            _emails.Object, _notifications.Object, NullLogger<AuthService>.Instance);
    }

    [Fact]
    public async Task Five_failed_logins_lock_account_for_fifteen_minutes()
    {
        for (var attempt = 0; attempt < SecurityRules.MaximumFailedLogins; attempt++)
        {
            await Assert.ThrowsAsync<AppException>(() => _service.LoginAsync(new LoginRequest { Email = _member.Email, Password = "Wrong123!" }));
        }

        Assert.Equal(SecurityRules.MaximumFailedLogins, _member.FailedAccessCount);
        Assert.Equal(_clock.UtcNow.Add(SecurityRules.LockoutDuration), _member.LockoutEndUtc);
        var locked = await Assert.ThrowsAsync<AppException>(() => _service.LoginAsync(new LoginRequest { Email = _member.Email, Password = "Socio123!" }));
        Assert.Equal("invalid_credentials", locked.Code);
        Assert.Equal(5, _member.FailedAccessCount);
    }

    [Fact]
    public async Task Successful_login_resets_failure_counter_and_issues_fifteen_minute_access_token()
    {
        _member.FailedAccessCount = 3;
        await _context.SaveChangesAsync();
        var response = await _service.LoginAsync(new LoginRequest { Email = _member.Email, Password = "Socio123!" });
        Assert.Equal(0, _member.FailedAccessCount);
        Assert.Null(_member.LockoutEndUtc);
        Assert.Equal(_clock.UtcNow.AddMinutes(15), response.AccessTokenExpiresAtUtc);
        Assert.Equal(_clock.UtcNow.AddDays(7), response.RefreshTokenExpiresAtUtc);
        Assert.NotEmpty(response.RefreshToken);
    }

    [Fact]
    public async Task Unverified_user_cannot_login()
    {
        _member.EmailVerified = false;
        await _context.SaveChangesAsync();
        var exception = await Assert.ThrowsAsync<AppException>(() => _service.LoginAsync(new LoginRequest { Email = _member.Email, Password = "Socio123!" }));
        Assert.Equal("email_not_verified", exception.Code);
    }

    [Fact]
    public async Task Refresh_rotates_token_and_reuse_revokes_session()
    {
        var login = await _service.LoginAsync(new LoginRequest { Email = _member.Email, Password = "Socio123!" });
        var refreshed = await _service.RefreshAsync(new RefreshTokenRequest { RefreshToken = login.RefreshToken });
        Assert.NotEqual(login.RefreshToken, refreshed.RefreshToken);
        var old = await _context.RefreshTokens.SingleAsync(x => x.TokenHash == SecurityHash.Sha256(login.RefreshToken));
        Assert.NotNull(old.RevokedAtUtc);
        Assert.Equal(SecurityHash.Sha256(refreshed.RefreshToken), old.ReplacedByTokenHash);

        var exception = await Assert.ThrowsAsync<AppException>(() => _service.RefreshAsync(new RefreshTokenRequest { RefreshToken = login.RefreshToken }));
        Assert.Equal("refresh_token_reused", exception.Code);
        Assert.All(_context.RefreshTokens.Where(x => x.MemberId == _memberId), token => Assert.NotNull(token.RevokedAtUtc));
    }

    [Fact]
    public async Task Logout_revokes_refresh_token_idempotently()
    {
        var login = await _service.LoginAsync(new LoginRequest { Email = _member.Email, Password = "Socio123!" });
        await _service.LogoutAsync(new LogoutRequest { RefreshToken = login.RefreshToken });
        await _service.LogoutAsync(new LogoutRequest { RefreshToken = login.RefreshToken });
        var exception = await Assert.ThrowsAsync<AppException>(() => _service.RefreshAsync(new RefreshTokenRequest { RefreshToken = login.RefreshToken }));
        Assert.Equal("refresh_token_reused", exception.Code);
    }

    [Fact]
    public async Task Demo_registration_returns_code_verification_creates_zero_balance_account()
    {
        var response = await _service.RegisterAsync(new RegisterRequest
        {
            MemberNumber = "NEW-001",
            FullName = "Nuevo Socio",
            Email = "nuevo@test.local",
            Password = "Nuevo123!"
        });
        Assert.NotNull(response.DemoVerificationCode);
        Assert.Equal(6, response.DemoVerificationCode.Length);
        _emails.Verify(x => x.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        var registered = await _context.Members.SingleAsync(x => x.Id == response.MemberId);
        Assert.False(registered.EmailVerified);

        await _service.VerifyEmailAsync(new VerifyEmailRequest { Email = registered.Email, Code = response.DemoVerificationCode! });
        Assert.True(registered.EmailVerified);
        var account = await _context.Accounts.SingleAsync(x => x.MemberId == registered.Id);
        Assert.Equal(0m, account.Balance);
        Assert.StartsWith("CW-", account.AccountNumber);
    }

    [Fact]
    public async Task Weak_password_is_rejected_before_registration()
    {
        var exception = await Assert.ThrowsAsync<AppException>(() => _service.RegisterAsync(new RegisterRequest
        {
            MemberNumber = "NEW-002",
            FullName = "Nuevo Socio",
            Email = "otro@test.local",
            Password = "password"
        }));
        Assert.Equal("validation_error", exception.Code);
        Assert.DoesNotContain(_context.Members, x => x.Email == "otro@test.local");
    }

    [Fact]
    public async Task Password_reset_revokes_sessions_and_changes_password()
    {
        var login = await _service.LoginAsync(new LoginRequest { Email = _member.Email, Password = "Socio123!" });
        var response = await _service.ForgotPasswordAsync(new ForgotPasswordRequest { Email = _member.Email });
        Assert.DoesNotContain("codigo", response.Message, StringComparison.OrdinalIgnoreCase);
        var notification = _notifications.Invocations.First(x => x.Method.Name == nameof(INotificationService.CreateAsync));
        var message = (string)notification.Arguments[2]!;
        var code = new string(message.Where(char.IsDigit).Take(6).ToArray());
        Assert.Equal(6, code.Length);

        await _service.ResetPasswordAsync(new ResetPasswordRequest { Email = _member.Email, Code = code, NewPassword = "Otra123!" });
        var oldLogin = await Assert.ThrowsAsync<AppException>(() => _service.LoginAsync(new LoginRequest { Email = _member.Email, Password = "Socio123!" }));
        Assert.Equal("invalid_credentials", oldLogin.Code);
        await _service.LoginAsync(new LoginRequest { Email = _member.Email, Password = "Otra123!" });
        var refresh = await Assert.ThrowsAsync<AppException>(() => _service.RefreshAsync(new RefreshTokenRequest { RefreshToken = login.RefreshToken }));
        Assert.Equal("refresh_token_reused", refresh.Code);
    }

    public async Task DisposeAsync() => await _context.DisposeAsync();
}
