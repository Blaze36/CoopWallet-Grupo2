using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;
using CoopWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoopWallet.Infrastructure.Repositories;

public sealed class MovementRepository(AppDbContext context) : IMovementRepository
{
    public async Task AddAsync(Movement movement, CancellationToken cancellationToken = default) =>
        await context.Movements.AddAsync(movement, cancellationToken);

    public async Task<PagedResult<MovementResponse>> GetForMemberAsync(Guid memberId, MovementQuery query, CancellationToken cancellationToken = default)
    {
        var accountId = queryAccountId(memberId);
        return await GetForAccountAsync(accountId, query, cancellationToken);
    }

    public async Task<PagedResult<MovementResponse>> GetForAccountAsync(Guid accountId, MovementQuery query, CancellationToken cancellationToken = default)
    {
        var movements = context.Movements.AsNoTracking().Where(x => x.AccountId == accountId);
        movements = ApplyFilters(movements, query.Type, query.FromUtc, query.ToUtc);
        var total = await movements.CountAsync(cancellationToken);
        var items = await movements
            .OrderByDescending(x => x.OccurredAtUtc)
            .ThenByDescending(x => x.Id)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new MovementResponse
            {
                Id = x.Id,
                Type = x.Type,
                Amount = x.Amount,
                BalanceAfter = x.BalanceAfter,
                Description = x.Description,
                OccurredAtUtc = x.OccurredAtUtc,
                TransferId = x.TransferId
            })
            .ToListAsync(cancellationToken);
        return new PagedResult<MovementResponse>(items, query.PageNumber, query.PageSize, total);
    }

    public async Task<PagedResult<TransactionReportRow>> GetReportAsync(TransactionReportQuery query, CancellationToken cancellationToken = default)
    {
        var movements = context.Movements.AsNoTracking();
        movements = ApplyFilters(movements, query.Type, query.FromUtc, query.ToUtc);
        if (!string.IsNullOrWhiteSpace(query.MemberNumber))
        {
            var memberNumber = query.MemberNumber.Trim();
            movements = movements.Where(x => context.Accounts.Any(a => a.Id == x.AccountId &&
                context.Members.Any(m => m.Id == a.MemberId && m.MemberNumber == memberNumber)));
        }

        if (!string.IsNullOrWhiteSpace(query.AccountNumber))
        {
            var accountNumber = query.AccountNumber.Trim();
            movements = movements.Where(x => context.Accounts.Any(a => a.Id == x.AccountId && a.AccountNumber == accountNumber));
        }

        var total = await movements.CountAsync(cancellationToken);
        var items = await movements
            .OrderByDescending(x => x.OccurredAtUtc)
            .ThenByDescending(x => x.Id)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new TransactionReportRow
            {
                MovementId = x.Id,
                OccurredAtUtc = x.OccurredAtUtc,
                MemberNumber = context.Accounts.Where(a => a.Id == x.AccountId)
                    .Select(a => context.Members.Where(m => m.Id == a.MemberId).Select(m => m.MemberNumber).First()).First(),
                MemberName = context.Accounts.Where(a => a.Id == x.AccountId)
                    .Select(a => context.Members.Where(m => m.Id == a.MemberId).Select(m => m.FullName).First()).First(),
                AccountNumber = context.Accounts.Where(a => a.Id == x.AccountId).Select(a => a.AccountNumber).First(),
                Type = x.Type,
                Amount = x.Amount,
                BalanceAfter = x.BalanceAfter,
                Description = x.Description,
                TransferId = x.TransferId
            })
            .ToListAsync(cancellationToken);
        return new PagedResult<TransactionReportRow>(items, query.PageNumber, query.PageSize, total);
    }

    private Guid queryAccountId(Guid memberId) =>
        context.Accounts.AsNoTracking().Where(x => x.MemberId == memberId).Select(x => x.Id).First();

    private static IQueryable<Movement> ApplyFilters(IQueryable<Movement> query, MovementType? type, DateTime? fromUtc, DateTime? toUtc)
    {
        if (type.HasValue) query = query.Where(x => x.Type == type.Value);
        if (fromUtc.HasValue) query = query.Where(x => x.OccurredAtUtc >= fromUtc.Value);
        if (toUtc.HasValue) query = query.Where(x => x.OccurredAtUtc <= toUtc.Value);
        return query;
    }
}
