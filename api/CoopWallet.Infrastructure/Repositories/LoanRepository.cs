using CoopWallet.Application.Abstractions;
using CoopWallet.Domain;
using CoopWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoopWallet.Infrastructure.Repositories;

public sealed class LoanRepository(AppDbContext context) : ILoanRepository
{
    public Task<LoanApplication?> GetByIdAsync(Guid id, bool tracking = false, CancellationToken cancellationToken = default)
    {
        var query = context.LoanApplications.Include(x => x.Member).AsQueryable();
        if (!tracking) query = query.AsNoTracking();
        return query.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<PagedResult<LoanApplication>> GetForMemberAsync(Guid memberId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.LoanApplications.AsNoTracking().Include(x => x.Member).Where(x => x.MemberId == memberId);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(x => x.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<LoanApplication>(items, pageNumber, pageSize, total);
    }

    public async Task<PagedResult<LoanApplication>> GetByStatusAsync(LoanStatus status, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.LoanApplications.AsNoTracking().Include(x => x.Member).Where(x => x.Status == status);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(x => x.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<LoanApplication>(items, pageNumber, pageSize, total);
    }

    public async Task AddAsync(LoanApplication loan, CancellationToken cancellationToken = default) =>
        await context.LoanApplications.AddAsync(loan, cancellationToken);
}
