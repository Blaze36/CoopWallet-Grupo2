using System.ComponentModel.DataAnnotations;

namespace CoopWallet.Application.Dto;

public sealed record CreateTransferOtpRequest
{
    [StringLength(30)]
    public string DestinationAccountNumber { get; init; } = string.Empty;

    public decimal Amount { get; init; }

    [StringLength(250)]
    public string Description { get; init; } = string.Empty;

    public string? CuentaOrigenId { get; init; }
    public string? CuentaDestinoId { get; init; }
    public decimal Monto { get; init; }
}

public sealed record TransferOtpResponse(Guid TransferId, string DestinationAccountNumber, decimal Amount, DateTime ExpiresAtUtc, string? DemoOtp)
{
    public string? CuentaOrigenId { get; init; }
    public string? CuentaDestinoId { get; init; }
    public decimal Monto { get; init; }
}

public sealed record ConfirmTransferRequest
{
    [Required, StringLength(6, MinimumLength = 6)]
    public string Otp { get; init; } = string.Empty;
}

public sealed record MobileTransferRequest
{
    [Required]
    public string CuentaOrigenId { get; init; } = string.Empty;

    [Required]
    public string CuentaDestinoId { get; init; } = string.Empty;

    public decimal Monto { get; init; }

    [Required, StringLength(6, MinimumLength = 6)]
    public string Otp { get; init; } = string.Empty;

    [StringLength(128)]
    public string? IdempotencyKey { get; init; }

    public Guid? TransferId { get; init; }
}

public sealed record TransferReceiptResponse
{
    public required Guid TransferId { get; init; }
    public required string Reference { get; init; }
    public required DateTime ConfirmedAtUtc { get; init; }
    public required string SourceAccountNumber { get; init; }
    public required string DestinationAccountNumber { get; init; }
    public required decimal Amount { get; init; }
    public required string Description { get; init; }
    public required decimal SourceBalanceAfter { get; init; }
    public required decimal DestinationBalanceAfter { get; init; }

    public string CuentaOrigenId => SourceAccountNumber;
    public string CuentaDestinoId => DestinationAccountNumber;
    public decimal Monto => Amount;
}
