using CoopWallet.Application.Abstractions;
using CoopWallet.Domain;
using CoopWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoopWallet.Infrastructure.Repositories;

public sealed class VerificationTokenRepository(AppDbContext context) : IVerificationTokenRepository
{
    public Task<VerificationToken?> GetActiveAsync(Guid memberId, VerificationPurpose purpose, CancellationToken cancellationToken = default) =>
        context.VerificationTokens
            .Where(x => x.MemberId == memberId && x.Purpose == purpose && x.UsedAtUtc == null && x.ExpiresAtUtc > DateTime.UtcNow)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(VerificationToken token, CancellationToken cancellationToken = default) =>
        await context.VerificationTokens.AddAsync(token, cancellationToken);

    public async Task InvalidateActiveAsync(Guid memberId, VerificationPurpose purpose, DateTime nowUtc, CancellationToken cancellationToken = default)
    {
        var tokens = await context.VerificationTokens
            .Where(x => x.MemberId == memberId && x.Purpose == purpose && x.UsedAtUtc == null && x.ExpiresAtUtc > nowUtc)
            .ToListAsync(cancellationToken);
        foreach (var token in tokens)
        {
            token.UsedAtUtc = nowUtc;
        }
    }
}
