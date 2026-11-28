using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;

namespace CoopWallet.Application.Services;

public sealed class AdminService(IMemberRepository members, IRefreshTokenRepository refreshTokens, IMovementRepository movements, IUnitOfWork unitOfWork, IClock clock, INotificationService notifications) : IAdminService
{
    public async Task<PagedResult<AdminMemberResponse>> GetMembersAsync(Guid actorMemberId, MemberAdminQuery query, CancellationToken cancellationToken = default)
    {
        await RequireAdminAsync(actorMemberId, cancellationToken);
        InputGuard.Pagination(query.PageNumber, query.PageSize);
        return await members.GetAdminMembersAsync(query, cancellationToken);
    }

    public async Task<AdminMemberResponse> SetBlockedAsync(Guid actorMemberId, Guid memberId, UpdateMemberBlockRequest request, CancellationToken cancellationToken = default)
    {
        var actor = await RequireAdminAsync(actorMemberId, cancellationToken);
        if (actor.Id == memberId && request.IsBlocked)
        {
            throw new AppException(409, "cannot_block_self", "Un administrador no puede bloquearse a sí mismo.");
        }

        var reason = InputGuard.RequireText(request.Reason, 3, 500, "reason", "El motivo");
        var member = await members.GetByIdAsync(memberId, cancellationToken) ??
            throw new AppException(404, "member_not_found", "Socio no encontrado.");
        member.IsBlocked = request.IsBlocked;
        member.ConcurrencyStamp = Guid.NewGuid();
        if (request.IsBlocked)
        {
            await refreshTokens.RevokeAllAsync(member.Id, clock.UtcNow, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await notifications.CreateAsync(member.Id, request.IsBlocked ? "Cuenta bloqueada" : "Cuenta habilitada",
            $"Motivo: {reason}", NotificationKind.Account, member.Id, cancellationToken);
        var result = await members.GetAdminMembersAsync(new MemberAdminQuery { Search = member.Id.ToString(), PageSize = 1 }, cancellationToken);
        return result.Items.FirstOrDefault(x => x.Id == member.Id) ??
            throw new AppException(404, "member_not_found", "Socio no encontrado.");
    }

    public async Task<PagedResult<TransactionReportRow>> GetTransactionReportAsync(Guid actorMemberId, TransactionReportQuery query, CancellationToken cancellationToken = default)
    {
        await RequireAdminAsync(actorMemberId, cancellationToken);
        InputGuard.Pagination(query.PageNumber, query.PageSize);
        AccountService.ValidateDates(query.FromUtc, query.ToUtc);
        return await movements.GetReportAsync(query, cancellationToken);
    }

    private async Task<Member> RequireAdminAsync(Guid actorMemberId, CancellationToken cancellationToken)
    {
        var actor = await members.GetByIdAsync(actorMemberId, cancellationToken) ??
            throw new AppException(401, "unauthorized", "Sesión inválida.");
        if (actor.Role != Roles.Administrador)
        {
            throw new AppException(403, "forbidden", "Se requiere rol Administrador.");
        }

        return actor;
    }
}
