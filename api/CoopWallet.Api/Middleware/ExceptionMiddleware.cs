using CoopWallet.Application;
using Microsoft.AspNetCore.Http.Features;

namespace CoopWallet.Api.Middleware;

public sealed class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (AppException exception)
        {
            logger.LogWarning("Solicitud rechazada ({Code}): {Message}", exception.Code, exception.Message);
            await ApiErrorWriter.WriteAsync(context, exception.StatusCode, exception.Code, exception.Message, exception.Details, context.RequestAborted);
        }
        catch (BadHttpRequestException exception)
        {
            await ApiErrorWriter.WriteAsync(context, exception.StatusCode, "malformed_request", "La solicitud HTTP no es válida.", cancellationToken: context.RequestAborted);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            context.Response.StatusCode = 499;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Error no controlado procesando {Method} {Path}", context.Request.Method, context.Request.Path);
            await ApiErrorWriter.WriteAsync(context, 500, "internal_error", "Ocurrió un error interno. Intenta más tarde.", cancellationToken: context.RequestAborted);
        }
    }
}
