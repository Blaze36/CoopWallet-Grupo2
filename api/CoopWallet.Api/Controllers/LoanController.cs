using System.Security.Claims;
using CoopWallet.Application;
using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoopWallet.Api.Controllers;

[ApiController]
[Route("api/prestamos")]
[Authorize]
public sealed class LoanController(ILoanService loanService) : ApiControllerBase
{
    [HttpGet("simulacion")]
    public async Task<IActionResult> Simulate([FromQuery] LoanSimulationQuery query, CancellationToken cancellationToken) =>
        Ok(await loanService.SimulateAsync(query, cancellationToken));

    [HttpPost("simular")]
    public async Task<IActionResult> SimulateAlias(MobileLoanSimulationRequest request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<LoanType>(request.Tipo, ignoreCase: true, out var loanType) || !Enum.IsDefined(loanType))
        {
            throw AppException.Validation("Tipo de préstamo inválido.",
                new Dictionary<string, string[]> { ["tipo"] = ["Valores permitidos: personal o consumo."] });
        }

        return Ok(await loanService.SimulateAsync(new LoanSimulationQuery
        {
            Amount = request.Monto,
            TermMonths = request.Meses,
            TipoPrestamo = loanType
        }, cancellationToken));
    }

    [HttpPost("solicitudes")]
    [Authorize(Roles = Roles.Socio)]
    public async Task<IActionResult> Apply(CreateLoanRequest request, CancellationToken cancellationToken)
    {
        var response = await loanService.ApplyAsync(CurrentMemberId, request, cancellationToken);
        return CreatedAtAction(nameof(Apply), new { id = response.Id }, response);
    }

    [HttpGet("solicitudes")]
    [Authorize(Roles = Roles.Socio + "," + Roles.OficialCreditos)]
    public async Task<IActionResult> GetApplications([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        return role == Roles.OficialCreditos
            ? Ok(await loanService.GetPendingAsync(CurrentMemberId, pageNumber, pageSize, cancellationToken))
            : Ok(await loanService.GetMineAsync(CurrentMemberId, pageNumber, pageSize, cancellationToken));
    }

    [HttpPatch("solicitudes/{loanId:guid}")]
    [Authorize(Roles = Roles.OficialCreditos)]
    public async Task<IActionResult> ReviewAlias(Guid loanId, MobileLoanDecisionRequest request, CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Decision, "Aprobada", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(request.Decision, "Rechazada", StringComparison.OrdinalIgnoreCase))
        {
            throw AppException.Validation("Decisión inválida.",
                new Dictionary<string, string[]> { ["decision"] = ["Valores permitidos: Aprobada o Rechazada."] });
        }

        return Ok(await loanService.ReviewAsync(CurrentMemberId, loanId, new LoanDecisionRequest
        {
            Approved = string.Equals(request.Decision, "Aprobada", StringComparison.OrdinalIgnoreCase),
            Comment = request.Comentario
        }, cancellationToken));
    }

    [HttpGet("mis-solicitudes")]
    [Authorize(Roles = Roles.Socio)]
    public async Task<IActionResult> GetMine([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default) =>
        Ok(await loanService.GetMineAsync(CurrentMemberId, pageNumber, pageSize, cancellationToken));
}
