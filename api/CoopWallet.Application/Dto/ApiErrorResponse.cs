namespace CoopWallet.Application.Dto;

public sealed record ApiErrorBody
{
    public required string Code { get; init; }
    public required string Message { get; init; }
    public IReadOnlyDictionary<string, string[]>? Details { get; init; }
}

public sealed record ApiErrorResponse
{
    public required ApiErrorBody Error { get; init; }
    public required string TraceId { get; init; }
}
