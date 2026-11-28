namespace CoopWallet.Api.Middleware;

public sealed class ApiNotFoundMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        await next(context);
        if (context.Response.StatusCode == StatusCodes.Status404NotFound &&
            context.Request.Path.StartsWithSegments("/api") &&
            !context.Response.HasStarted)
        {
            await ApiErrorWriter.WriteAsync(context, 404, "not_found", "Recurso o endpoint no encontrado.", cancellationToken: context.RequestAborted);
        }
    }
}
