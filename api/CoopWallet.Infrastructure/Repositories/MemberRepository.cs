using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;
using CoopWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoopWallet.Infrastructure.Repositories;

public sealed class MemberRepository(AppDbContext context) : IMemberRepository
{
    public Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Members.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<Member?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        var email = normalizedEmail.Trim().ToLowerInvariant();
        return await context.Members.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
    }

    public async Task<Member?> GetByMemberNumberAsync(string memberNumber, CancellationToken cancellationToken = default)
    {
        var number = memberNumber.Trim().ToUpperInvariant();
        return await context.Members.FirstOrDefaultAsync(x => x.MemberNumber == number, cancellationToken);
    }

    public async Task<PagedResult<AdminMemberResponse>> GetAdminMembersAsync(MemberAdminQuery query, CancellationToken cancellationToken = default)
    {
        var members = context.Members.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLowerInvariant();
            members = members.Where(x => x.FullName.ToLower().Contains(search) ||
                                         x.Email.ToLower().Contains(search) ||
                                         x.MemberNumber.ToLower().Contains(search) ||
                                         x.Id.ToString().ToLower().Contains(search));
        }

        if (query.Blocked.HasValue)
        {
            members = members.Where(x => x.IsBlocked == query.Blocked.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Role))
        {
            members = members.Where(x => x.Role == query.Role);
        }

        var total = await members.CountAsync(cancellationToken);
        var items = await members
            .OrderBy(x => x.MemberNumber)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new AdminMemberResponse
            {
                Id = x.Id,
                MemberNumber = x.MemberNumber,
                FullName = x.FullName,
                Email = x.Email,
                Role = x.Role,
                EmailVerified = x.EmailVerified,
                IsBlocked = x.IsBlocked,
                LockoutEndUtc = x.LockoutEndUtc,
                CreatedAtUtc = x.CreatedAtUtc,
                AccountNumber = context.Accounts.Where(a => a.MemberId == x.Id).Select(a => a.AccountNumber).FirstOrDefault(),
                Balance = context.Accounts.Where(a => a.MemberId == x.Id).Select(a => (decimal?)a.Balance).FirstOrDefault()
            })
            .ToListAsync(cancellationToken);
        return new PagedResult<AdminMemberResponse>(items, query.PageNumber, query.PageSize, total);
    }

    public async Task AddAsync(Member member, CancellationToken cancellationToken = default) =>
        await context.Members.AddAsync(member, cancellationToken);
}
