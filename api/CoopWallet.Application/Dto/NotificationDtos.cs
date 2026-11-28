using System.ComponentModel.DataAnnotations;
using CoopWallet.Domain;

namespace CoopWallet.Application.Dto;

public sealed record NotificationResponse
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required string Message { get; init; }
    public required NotificationKind Kind { get; init; }
    public Guid? RelatedEntityId { get; init; }
    public required bool IsRead { get; init; }
    public required DateTime CreatedAtUtc { get; init; }

    public string Mensaje => Message;
    public bool Leida => IsRead;
    public DateTime Fecha => CreatedAtUtc;
}

public sealed class NotificationQuery
{
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;

    public bool? UnreadOnly { get; set; }
}
