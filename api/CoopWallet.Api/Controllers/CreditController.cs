using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoopWallet.Api.Controllers;

[ApiController]
[Route("api/creditos")]
[Authorize(Roles = Roles.CreditStaff)]
public sealed class CreditController(ILoanService loanService) : ApiControllerBase
{
    [HttpGet("pendientes")]
    public async Task<IActionResult> Pending([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default) =>
        Ok(await loanService.GetPendingAsync(CurrentMemberId, pageNumber, pageSize, cancellationToken));

    [HttpPost("solicitudes/{loanId:guid}/decision")]
    public async Task<IActionResult> Review(Guid loanId, LoanDecisionRequest request, CancellationToken cancellationToken) =>
        Ok(await loanService.ReviewAsync(CurrentMemberId, loanId, request, cancellationToken));
}
