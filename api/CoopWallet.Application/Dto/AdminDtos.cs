using System.ComponentModel.DataAnnotations;

namespace CoopWallet.Application.Dto;

public sealed record AdminMemberResponse
{
    public required Guid Id { get; init; }
    public required string MemberNumber { get; init; }
    public required string FullName { get; init; }
    public required string Email { get; init; }
    public required string Role { get; init; }
    public required bool EmailVerified { get; init; }
    public required bool IsBlocked { get; init; }
    public DateTime? LockoutEndUtc { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public string? AccountNumber { get; init; }
    public decimal? Balance { get; init; }

    public string NumeroSocio => MemberNumber;
    public string Nombre => FullName;
    public string? CuentaId => AccountNumber;
    public bool Bloqueado => IsBlocked;
}

public sealed record MobileBlockRequest
{
    public bool Bloqueado { get; init; }
    public string? Motivo { get; init; }
    public string? Reason { get; init; }
}

public sealed class MemberAdminQuery
{
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;

    [StringLength(100)]
    public string? Search { get; set; }

    public bool? Blocked { get; set; }
    public string? Role { get; set; }
}

public sealed record UpdateMemberBlockRequest
{
    public required bool IsBlocked { get; init; }

    [Required, StringLength(500, MinimumLength = 3)]
    public string Reason { get; init; } = string.Empty;
}

public sealed class TransactionReportQuery
{
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;

    public DateTime? FromUtc { get; set; }
    public DateTime? ToUtc { get; set; }
    public Domain.MovementType? Type { get; set; }
    public string? MemberNumber { get; set; }
    public string? AccountNumber { get; set; }
}

public sealed record TransactionReportRow
{
    public required Guid MovementId { get; init; }
    public required DateTime OccurredAtUtc { get; init; }
    public required string MemberNumber { get; init; }
    public required string MemberName { get; init; }
    public required string AccountNumber { get; init; }
    public required Domain.MovementType Type { get; init; }
    public required decimal Amount { get; init; }
    public required decimal BalanceAfter { get; init; }
    public required string Description { get; init; }
    public Guid? TransferId { get; init; }
}
