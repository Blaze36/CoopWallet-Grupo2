using CoopWallet.Application.Abstractions;
using CoopWallet.Domain;
using CoopWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoopWallet.Infrastructure.Repositories;

public sealed class RefreshTokenRepository(AppDbContext context) : IRefreshTokenRepository
{
    public Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken = default) =>
        context.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

    public async Task AddAsync(RefreshToken token, CancellationToken cancellationToken = default) =>
        await context.RefreshTokens.AddAsync(token, cancellationToken);

    public async Task RevokeSessionAsync(Guid memberId, Guid sessionId, DateTime revokedAtUtc, string? replacementHash = null, CancellationToken cancellationToken = default)
    {
        var tokens = await context.RefreshTokens
            .Where(x => x.MemberId == memberId && x.SessionId == sessionId && x.RevokedAtUtc == null)
            .ToListAsync(cancellationToken);
        foreach (var token in tokens)
        {
            token.RevokedAtUtc = revokedAtUtc;
            token.ReplacedByTokenHash = replacementHash;
        }
    }

    public async Task RevokeAllAsync(Guid memberId, DateTime revokedAtUtc, CancellationToken cancellationToken = default)
    {
        var tokens = await context.RefreshTokens.Where(x => x.MemberId == memberId && x.RevokedAtUtc == null)
            .ToListAsync(cancellationToken);
        foreach (var token in tokens)
        {
            token.RevokedAtUtc = revokedAtUtc;
        }
    }
}
