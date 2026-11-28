using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;
using CoopWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoopWallet.Infrastructure.Repositories;

public sealed class NotificationRepository(AppDbContext context) : INotificationRepository
{
    public async Task AddAsync(Notification notification, CancellationToken cancellationToken = default) =>
        await context.Notifications.AddAsync(notification, cancellationToken);

    public async Task<PagedResult<NotificationResponse>> GetForMemberAsync(Guid memberId, NotificationQuery query, CancellationToken cancellationToken = default)
    {
        var notifications = context.Notifications.AsNoTracking().Where(x => x.MemberId == memberId);
        if (query.UnreadOnly == true) notifications = notifications.Where(x => !x.IsRead);
        var total = await notifications.CountAsync(cancellationToken);
        var items = await notifications.OrderByDescending(x => x.CreatedAtUtc)
            .Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize)
            .Select(x => new NotificationResponse
            {
                Id = x.Id,
                Title = x.Title,
                Message = x.Message,
                Kind = x.Kind,
                RelatedEntityId = x.RelatedEntityId,
                IsRead = x.IsRead,
                CreatedAtUtc = x.CreatedAtUtc
            }).ToListAsync(cancellationToken);
        return new PagedResult<NotificationResponse>(items, query.PageNumber, query.PageSize, total);
    }

    public Task<Notification?> GetByIdAsync(Guid id, bool tracking = false, CancellationToken cancellationToken = default)
    {
        var query = context.Notifications.AsQueryable();
        if (!tracking) query = query.AsNoTracking();
        return query.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}
