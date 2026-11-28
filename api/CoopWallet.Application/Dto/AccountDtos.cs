using CoopWallet.Domain;
using RangeAttribute = System.ComponentModel.DataAnnotations.RangeAttribute;

namespace CoopWallet.Application.Dto;

public sealed record AccountResponse(Guid AccountId, string AccountNumber, decimal Balance, string Currency, string OwnerName);

public sealed record MobileAccountResponse
{
    public required string Id { get; init; }
    public required string NumeroCuenta { get; init; }
    public required decimal Saldo { get; init; }
    public required string TipoCuenta { get; init; }
    public required string Moneda { get; init; }
    public Guid AccountId { get; init; }
}

public sealed record MovementResponse
{
    public required Guid Id { get; init; }
    public required MovementType Type { get; init; }
    public required decimal Amount { get; init; }
    public required decimal BalanceAfter { get; init; }
    public required string Description { get; init; }
    public required DateTime OccurredAtUtc { get; init; }
    public Guid? TransferId { get; init; }

    public decimal Monto => Amount;
    public DateTime Fecha => OccurredAtUtc;
    public string Tipo => Type.ToString();
    public string Descripcion => Description;
    public string Estado => "Completado";
    public decimal SaldoDespues => BalanceAfter;
}

public sealed class MovementQuery
{
    [RangeAttribute(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [RangeAttribute(1, 100)]
    public int PageSize { get; set; } = 20;

    public MovementType? Type { get; set; }
    public DateTime? FromUtc { get; set; }
    public DateTime? ToUtc { get; set; }
}

public sealed class MobileMovementQuery
{
    [RangeAttribute(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [RangeAttribute(1, 100)]
    public int PageSize { get; set; } = 20;

    public MovementType? Type { get; set; }
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public DateTime? FromUtc { get; set; }
    public DateTime? ToUtc { get; set; }
}
