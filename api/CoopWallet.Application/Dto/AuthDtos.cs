using System.ComponentModel.DataAnnotations;

namespace CoopWallet.Application.Dto;

public sealed record RegisterRequest
{
    [Required, StringLength(30, MinimumLength = 3)]
    public string MemberNumber { get; init; } = string.Empty;

    [Required, StringLength(150, MinimumLength = 2)]
    public string FullName { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 8)]
    public string Password { get; init; } = string.Empty;
}

public sealed record MobileRegisterRequest
{
    [Required, StringLength(30, MinimumLength = 3)]
    public string NumeroSocio { get; init; } = string.Empty;

    [Required, StringLength(150, MinimumLength = 2)]
    public string Nombre { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 8)]
    public string Password { get; init; } = string.Empty;
}

public sealed record VerifyEmailRequest
{
    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(6, MinimumLength = 6)]
    public string Code { get; init; } = string.Empty;
}

public sealed record MobileVerifyEmailRequest
{
    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;

    [StringLength(6, MinimumLength = 6)]
    public string? Codigo { get; init; }

    [StringLength(256)]
    public string? Token { get; init; }

    [StringLength(6, MinimumLength = 6)]
    public string? Code { get; init; }
}

public sealed record LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}

public sealed record RefreshTokenRequest
{
    public string RefreshToken { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
    public string EffectiveRefreshToken => string.IsNullOrWhiteSpace(RefreshToken) ? Token : RefreshToken;
}

public sealed record ForgotPasswordRequest
{
    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;
}

public sealed record MobileForgotPasswordRequest
{
    [EmailAddress]
    public string? Email { get; init; }

    public string? Correo { get; init; }
}

public sealed record ResetPasswordRequest
{
    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(6, MinimumLength = 6)]
    public string Code { get; init; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 8)]
    public string NewPassword { get; init; } = string.Empty;
}

public sealed record MobileResetPasswordRequest
{
    [EmailAddress]
    public string? Email { get; init; }

    public string? Correo { get; init; }

    [StringLength(6, MinimumLength = 6)]
    public string? Codigo { get; init; }

    [StringLength(256)]
    public string? Token { get; init; }

    [StringLength(6, MinimumLength = 6)]
    public string? Code { get; init; }

    [StringLength(128, MinimumLength = 8)]
    public string? Password { get; init; }

    [StringLength(128, MinimumLength = 8)]
    public string? NewPassword { get; init; }

    [StringLength(128, MinimumLength = 8)]
    public string? NuevaPassword { get; init; }
}

public sealed record LogoutRequest
{
    public string RefreshToken { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
    public string EffectiveRefreshToken => string.IsNullOrWhiteSpace(RefreshToken) ? Token : RefreshToken;
}

public sealed record MemberSummary(Guid Id, string MemberNumber, string FullName, string Email, string Role)
{
    public string NumeroSocio => MemberNumber;
    public string Nombre => FullName;
    public string Rol => Role;
}

public sealed record AuthResponse
{
    public required string AccessToken { get; init; }
    public required DateTime AccessTokenExpiresAtUtc { get; init; }
    public required string RefreshToken { get; init; }
    public required DateTime RefreshTokenExpiresAtUtc { get; init; }
    public required MemberSummary Member { get; init; }
    public required MemberSummary User { get; init; }
}

public sealed record RegisterResponse(Guid MemberId, string Message, string? DemoVerificationCode);

public sealed record MessageResponse(string Message);
