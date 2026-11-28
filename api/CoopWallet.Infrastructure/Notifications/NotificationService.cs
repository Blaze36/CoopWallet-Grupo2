using CoopWallet.Application;
using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;
using Microsoft.Extensions.Logging;

namespace CoopWallet.Infrastructure.Notifications;

public sealed class NotificationService(
    INotificationRepository notifications,
    IMemberRepository members,
    IUnitOfWork unitOfWork,
    IClock clock,
    IFcmSender fcm,
    ILogger<NotificationService> logger) : INotificationService
{
    public async Task CreateAsync(Guid memberId, string title, string message, NotificationKind kind, Guid? relatedEntityId = null, CancellationToken cancellationToken = default)
    {
        await notifications.AddAsync(new Notification
        {
            MemberId = memberId,
            Title = title,
            Message = message,
            Kind = kind,
            RelatedEntityId = relatedEntityId,
            CreatedAtUtc = clock.UtcNow
        }, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var member = await members.GetByIdAsync(memberId, cancellationToken);
        if (member?.FcmToken is not { Length: > 0 } deviceToken)
        {
            return;
        }

        try
        {
            await fcm.SendAsync(deviceToken, title, message, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "Falló el hook FCM. La notificación in-app quedó persistida para {MemberId}.", memberId);
        }
    }

    public async Task<PagedResult<NotificationResponse>> GetMineAsync(Guid memberId, NotificationQuery query, CancellationToken cancellationToken = default)
    {
        InputGuard.Pagination(query.PageNumber, query.PageSize);
        return await notifications.GetForMemberAsync(memberId, query, cancellationToken);
    }

    public async Task MarkReadAsync(Guid memberId, Guid notificationId, CancellationToken cancellationToken = default)
    {
        var notification = await notifications.GetByIdAsync(notificationId, tracking: true, cancellationToken: cancellationToken) ??
            throw new AppException(404, "notification_not_found", "Notificación no encontrada.");
        if (notification.MemberId != memberId)
        {
            throw new AppException(404, "notification_not_found", "Notificación no encontrada.");
        }

        notification.IsRead = true;
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
