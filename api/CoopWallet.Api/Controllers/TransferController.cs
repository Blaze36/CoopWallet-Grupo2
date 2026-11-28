using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoopWallet.Api.Controllers;

[ApiController]
[Route("api/transferencias")]
[Authorize(Roles = Roles.Socio)]
public sealed class TransferController(ITransferService transferService, ITransferReceiptPdfGenerator pdfGenerator) : ApiControllerBase
{
    [HttpPost("otp")]
    public async Task<IActionResult> CreateOtp(CreateTransferOtpRequest request, CancellationToken cancellationToken) =>
        Ok(await transferService.CreateOtpAsync(CurrentMemberId, request, cancellationToken));

    [HttpPost]
    public async Task<IActionResult> ConfirmMobile([FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        MobileTransferRequest request, CancellationToken cancellationToken) =>
        Ok(await transferService.ConfirmMobileAsync(CurrentMemberId, idempotencyKey, request, cancellationToken));

    [HttpPost("{transferId:guid}/confirmar")]
    public async Task<IActionResult> Confirm(Guid transferId, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        ConfirmTransferRequest request, CancellationToken cancellationToken) =>
        Ok(await transferService.ConfirmAsync(CurrentMemberId, transferId, idempotencyKey, request, cancellationToken));

    [HttpGet("{transferId:guid}/recibo.pdf")]
    public async Task<IActionResult> ReceiptPdf(Guid transferId, CancellationToken cancellationToken)
    {
        var receipt = await transferService.GetReceiptAsync(CurrentMemberId, transferId, cancellationToken);
        var pdf = pdfGenerator.Generate(receipt);
        return File(pdf, "application/pdf", $"CoopWallet-{transferId:N}.pdf");
    }

    [HttpGet("{transferId:guid}/comprobante")]
    public async Task<IActionResult> ReceiptAlias(Guid transferId, CancellationToken cancellationToken) =>
        await ReceiptPdf(transferId, cancellationToken);
}
