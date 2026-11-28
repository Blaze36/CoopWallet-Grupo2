using System.Diagnostics;
using System.Text.Json;
using CoopWallet.Application.Dto;

namespace CoopWallet.Api.Middleware;

public static class ApiErrorWriter
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static Task WriteAsync(HttpContext context, int statusCode, string code, string message,
        IReadOnlyDictionary<string, string[]>? details = null, CancellationToken cancellationToken = default)
    {
        if (context.Response.HasStarted)
        {
            return Task.CompletedTask;
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";
        var response = new ApiErrorResponse
        {
            Error = new ApiErrorBody { Code = code, Message = message, Details = details },
            TraceId = Activity.Current?.Id ?? context.TraceIdentifier
        };
        return context.Response.WriteAsync(JsonSerializer.Serialize(response, Options), cancellationToken);
    }
}
