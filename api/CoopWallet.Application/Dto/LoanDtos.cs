using System.ComponentModel.DataAnnotations;
using CoopWallet.Domain;

namespace CoopWallet.Application.Dto;

public sealed class LoanSimulationQuery
{
    [Range(typeof(decimal), "500", "100000")]
    public decimal Amount { get; init; }

    [Range(6, 36)]
    public int TermMonths { get; init; } = 12;

    public LoanType TipoPrestamo { get; init; } = LoanType.Personal;
}

public sealed record MobileLoanSimulationRequest
{
    [Required]
    public string Tipo { get; init; } = "personal";

    [Range(typeof(decimal), "500", "100000")]
    public decimal Monto { get; init; }

    [Range(6, 36)]
    public int Meses { get; init; } = 12;
}

public sealed record AmortizationRow(int Month, decimal Payment, decimal Principal, decimal Interest, decimal RemainingBalance);

public sealed record LoanSimulationResponse
{
    public required decimal Monto { get; init; }
    public required LoanType TipoPrestamo { get; init; }
    public required int PlazoMeses { get; init; }
    public required decimal TasaInteresAnual { get; init; }
    public required decimal Comisiones { get; init; }
    public required decimal CuotaMensual { get; init; }
    public required decimal CostoTotal { get; init; }
    public required decimal TotalIntereses { get; init; }
    public required IReadOnlyList<AmortizationRow> Schedule { get; init; }
    public required string Aviso { get; init; }

    public string Tipo => TipoPrestamo.ToString();
    public int Meses => PlazoMeses;
}

public sealed record CreateLoanRequest
{
    public decimal Amount { get; init; }
    public int TermMonths { get; init; }
    public LoanType TipoPrestamo { get; init; } = LoanType.Personal;
    public string Purpose { get; init; } = string.Empty;

    public decimal Monto { get; init; }
    public int Meses { get; init; }
    public string? Tipo { get; init; }
    public string? Proposito { get; init; }
}

public sealed record LoanApplicationResponse
{
    public required Guid Id { get; init; }
    public required Guid MemberId { get; init; }
    public required string MemberNumber { get; init; }
    public required string MemberName { get; init; }
    public required decimal Amount { get; init; }
    public required int TermMonths { get; init; }
    public required LoanType TipoPrestamo { get; init; }
    public required decimal AnnualInterestRate { get; init; }
    public required decimal MonthlyPayment { get; init; }
    public required decimal CuotaMensual { get; init; }
    public required decimal CostoTotal { get; init; }
    public required decimal Comisiones { get; init; }
    public required string Purpose { get; init; }
    public required LoanStatus Status { get; init; }
    public string? OfficerComment { get; init; }
    public DateTime? ReviewedAtUtc { get; init; }
    public required DateTime CreatedAtUtc { get; init; }

    public string Tipo => TipoPrestamo.ToString();
    public decimal Monto => Amount;
    public int Meses => TermMonths;
    public int PlazoMeses => TermMonths;
    public string Estado => Status switch
    {
        LoanStatus.Pending => "Pendiente",
        LoanStatus.Approved => "Aprobada",
        LoanStatus.Rejected => "Rechazada",
        _ => Status.ToString()
    };
    public string? Comentario => OfficerComment;
}

public sealed record LoanDecisionRequest
{
    public required bool Approved { get; init; }
    public required string Comment { get; init; } = string.Empty;
}

public sealed record MobileLoanDecisionRequest
{
    [Required]
    public string Decision { get; init; } = string.Empty;

    [Required, StringLength(500, MinimumLength = 3)]
    public string Comentario { get; init; } = string.Empty;
}
