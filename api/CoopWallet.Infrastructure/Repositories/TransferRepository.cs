using CoopWallet.Application.Abstractions;
using CoopWallet.Domain;
using CoopWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoopWallet.Infrastructure.Repositories;

public sealed class TransferRepository(AppDbContext context) : ITransferRepository
{
    public Task<Transfer?> GetByIdAsync(Guid id, bool tracking = false, CancellationToken cancellationToken = default)
    {
        var query = context.Transfers
            .Include(x => x.SourceAccount)
            .Include(x => x.DestinationAccount)
            .Include(x => x.Sender)
            .AsQueryable();
        if (!tracking) query = query.AsNoTracking();
        return query.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<Transfer?> GetLatestPendingMatchingAsync(Guid memberId, Guid sourceAccountId, Guid destinationAccountId, decimal amount, DateTime nowUtc, CancellationToken cancellationToken = default) =>
        context.Transfers.AsNoTracking()
            .Where(x => x.SenderMemberId == memberId && x.SourceAccountId == sourceAccountId &&
                        x.DestinationAccountId == destinationAccountId && x.Amount == amount &&
                        x.Status == TransferStatus.PendingOtp && x.OtpExpiresAtUtc > nowUtc)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<decimal> GetCompletedDailyTotalAsync(Guid sourceAccountId, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default) =>
        (await context.Transfers.AsNoTracking()
            .Where(x => x.SourceAccountId == sourceAccountId && x.Status == TransferStatus.Completed &&
                        x.ConfirmedAtUtc >= fromUtc && x.ConfirmedAtUtc < toUtc)
            .SumAsync(x => (decimal?)x.Amount, cancellationToken)) ?? 0m;

    public Task<IdempotencyRecord?> GetByIdempotencyKeyAsync(Guid memberId, string key, bool tracking = false, CancellationToken cancellationToken = default)
    {
        var query = context.IdempotencyRecords.AsQueryable();
        if (!tracking) query = query.AsNoTracking();
        return query.FirstOrDefaultAsync(x => x.MemberId == memberId && x.Key == key, cancellationToken);
    }

    public async Task AddAsync(Transfer transfer, CancellationToken cancellationToken = default) =>
        await context.Transfers.AddAsync(transfer, cancellationToken);

    public async Task AddIdempotencyRecordAsync(IdempotencyRecord record, CancellationToken cancellationToken = default) =>
        await context.IdempotencyRecords.AddAsync(record, cancellationToken);
}
