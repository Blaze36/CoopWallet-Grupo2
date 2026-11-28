using CoopWallet.Application.Abstractions;
using CoopWallet.Domain;
using CoopWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoopWallet.Infrastructure.Repositories;

public sealed class AccountRepository(AppDbContext context) : IAccountRepository
{
    public Task<Account?> GetByIdAsync(Guid id, bool tracking = false, CancellationToken cancellationToken = default)
    {
        var query = context.Accounts.AsQueryable();
        if (!tracking) query = query.AsNoTracking();
        return query.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<Account?> GetByMemberIdAsync(Guid memberId, bool tracking = false, CancellationToken cancellationToken = default)
    {
        var query = context.Accounts.AsQueryable();
        if (!tracking) query = query.AsNoTracking();
        return query.FirstOrDefaultAsync(x => x.MemberId == memberId, cancellationToken);
    }

    public Task<Account?> GetByNumberAsync(string accountNumber, CancellationToken cancellationToken = default) =>
        context.Accounts.AsNoTracking().FirstOrDefaultAsync(x => x.AccountNumber == accountNumber.Trim(), cancellationToken);

    public Task<Account?> GetByIdOrNumberAsync(string accountIdOrNumber, CancellationToken cancellationToken = default)
    {
        var value = accountIdOrNumber.Trim();
        return Guid.TryParse(value, out var id)
            ? context.Accounts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            : context.Accounts.AsNoTracking().FirstOrDefaultAsync(x => x.AccountNumber == value, cancellationToken);
    }

    public async Task AddAsync(Account account, CancellationToken cancellationToken = default) =>
        await context.Accounts.AddAsync(account, cancellationToken);
}
