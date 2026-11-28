using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoopWallet.Api.Controllers;

[ApiController]
[Route("api/notificaciones")]
[Authorize]
public sealed class NotificationController(INotificationService notificationService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMine([FromQuery] NotificationQuery query, CancellationToken cancellationToken) =>
        Ok(await notificationService.GetMineAsync(CurrentMemberId, query, cancellationToken));

    [HttpGet("mias")]
    public async Task<IActionResult> GetMineAlias([FromQuery] NotificationQuery query, CancellationToken cancellationToken) =>
        Ok(await notificationService.GetMineAsync(CurrentMemberId, query, cancellationToken));

    [HttpPost("{notificationId:guid}/leida")]
    public async Task<IActionResult> MarkRead(Guid notificationId, CancellationToken cancellationToken)
    {
        await notificationService.MarkReadAsync(CurrentMemberId, notificationId, cancellationToken);
        return NoContent();
    }
}
