using CoopWallet.Application.Dto;
using CoopWallet.Domain;

namespace CoopWallet.Application.Abstractions;

public interface IClock
{
    DateTime UtcNow { get; }
}

public interface IDemoMode
{
    bool Enabled { get; }
}

public interface IEmailSender
{
    Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default);
}

public interface IPasswordHasher
{
    string HashPassword(Member member, string password);
    bool VerifyHashedPassword(Member member, string password, string passwordHash);
}

public interface ITokenService
{
    AccessTokenResult CreateAccessToken(Member member);
    TimeSpan RefreshTokenLifetime { get; }
}

public sealed record AccessTokenResult(string Token, DateTime ExpiresAtUtc);

public interface IFcmSender
{
    Task<bool> SendAsync(string deviceToken, string title, string message, CancellationToken cancellationToken = default);
}

public interface ITransferReceiptPdfGenerator
{
    byte[] Generate(TransferReceiptResponse receipt);
}
