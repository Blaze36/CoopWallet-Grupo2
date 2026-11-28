namespace CoopWallet.Application;

public sealed class AppException : Exception
{
    public int StatusCode { get; }
    public string Code { get; }
    public IReadOnlyDictionary<string, string[]>? Details { get; }

    public AppException(int statusCode, string code, string message, IReadOnlyDictionary<string, string[]>? details = null)
        : base(message)
    {
        StatusCode = statusCode;
        Code = code;
        Details = details;
    }

    public static AppException Validation(string message, IReadOnlyDictionary<string, string[]>? details = null) =>
        new(400, "validation_error", message, details);
}
