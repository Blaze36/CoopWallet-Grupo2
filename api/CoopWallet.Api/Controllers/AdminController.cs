using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoopWallet.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = Roles.Administrador)]
public sealed class AdminController(IAdminService adminService) : ApiControllerBase
{
    [HttpGet("miembros")]
    public async Task<IActionResult> Members([FromQuery] MemberAdminQuery query, CancellationToken cancellationToken) =>
        Ok(await adminService.GetMembersAsync(CurrentMemberId, query, cancellationToken));

    [HttpGet("socios")]
    public async Task<IActionResult> MembersAlias([FromQuery] MemberAdminQuery query, CancellationToken cancellationToken) =>
        Ok(await adminService.GetMembersAsync(CurrentMemberId, query, cancellationToken));

    [HttpPost("miembros/{memberId:guid}/bloqueo")]
    public async Task<IActionResult> SetBlocked(Guid memberId, UpdateMemberBlockRequest request, CancellationToken cancellationToken) =>
        Ok(await adminService.SetBlockedAsync(CurrentMemberId, memberId, request, cancellationToken));

    [HttpPatch("socios/{memberId:guid}/bloqueo")]
    public async Task<IActionResult> SetBlockedAlias(Guid memberId, MobileBlockRequest request, CancellationToken cancellationToken) =>
        Ok(await adminService.SetBlockedAsync(CurrentMemberId, memberId, new UpdateMemberBlockRequest
        {
            IsBlocked = request.Bloqueado,
            Reason = request.Motivo ?? request.Reason ?? (request.Bloqueado ? "Bloqueado por un administrador" : "Cuenta habilitada por un administrador")
        }, cancellationToken));

    [HttpGet("reportes/transacciones")]
    public async Task<IActionResult> TransactionReport([FromQuery] TransactionReportQuery query, CancellationToken cancellationToken) =>
        Ok(await adminService.GetTransactionReportAsync(CurrentMemberId, query, cancellationToken));

    [HttpGet("transacciones")]
    public async Task<IActionResult> TransactionReportAlias([FromQuery] TransactionReportQuery query, CancellationToken cancellationToken) =>
        Ok(await adminService.GetTransactionReportAsync(CurrentMemberId, query, cancellationToken));
}
