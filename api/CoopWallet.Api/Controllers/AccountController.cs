using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoopWallet.Api.Controllers;

[ApiController]
[Route("api/cuentas")]
[Authorize]
public sealed class AccountController(IAccountService accountService) : ApiControllerBase
{
    [HttpGet]
    [Authorize(Roles = Roles.Socio)]
    public async Task<IActionResult> ListMyAccounts([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default) =>
        Ok(await accountService.GetMyAccountsAsync(CurrentMemberId, pageNumber, pageSize, cancellationToken));

    [HttpGet("mia")]
    public async Task<IActionResult> GetMyAccount(CancellationToken cancellationToken) =>
        Ok(await accountService.GetMyAccountAsync(CurrentMemberId, cancellationToken));

    [HttpGet("mis-movimientos")]
    public async Task<IActionResult> GetMyMovements([FromQuery] MovementQuery query, CancellationToken cancellationToken) =>
        Ok(await accountService.GetMyMovementsAsync(CurrentMemberId, query, cancellationToken));

    [HttpGet("{id}/movimientos")]
    [Authorize(Roles = Roles.Socio)]
    public async Task<IActionResult> GetAccountMovements(string id, [FromQuery] MobileMovementQuery query, CancellationToken cancellationToken) =>
        Ok(await accountService.GetMyAccountMovementsAsync(CurrentMemberId, id, query, cancellationToken));
}
