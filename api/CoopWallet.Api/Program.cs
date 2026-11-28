using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using CoopWallet.Api.Middleware;
using CoopWallet.Application;
using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Options;
using CoopWallet.Infrastructure;
using CoopWallet.Infrastructure.Data;
using CoopWallet.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// A development-only ephemeral key lets `dotnet run` work without committing a secret.
// Production fails fast unless Jwt:Key is supplied by the deployment environment.
if (builder.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(builder.Configuration["Jwt:Key"]))
{
    builder.Configuration["Jwt:Key"] = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
    builder.Logging.AddSimpleConsole();
}

builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter(System.Text.Json.JsonNamingPolicy.CamelCase));
});

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = actionContext =>
    {
        var httpContext = actionContext.HttpContext;
        var errors = actionContext.ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .ToDictionary(x => x.Key, x => x.Value!.Errors.Select(e => e.ErrorMessage).Distinct().ToArray());
        ApiErrorWriter.WriteAsync(httpContext, 400, "validation_error", "La solicitud contiene errores de validación.", errors,
            httpContext.RequestAborted).GetAwaiter().GetResult();
        return new EmptyResult();
    };
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CoopWallet API",
        Version = "v1",
        Description = "Prototipo académico de billetera cooperativa. Los préstamos son simulados y no constituyen oferta real. DemoMode expone códigos únicamente con configuración explícita."
    });
    var scheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Pega el accessToken devuelto por /api/auth/login."
    };
    options.AddSecurityDefinition("Bearer", scheme);
    options.AddSecurityRequirement(_ => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", null!, null!)] = []
    });
    var xmlPath = Path.Combine(AppContext.BaseDirectory, "CoopWallet.Api.xml");
    if (File.Exists(xmlPath)) options.IncludeXmlComments(xmlPath);
});

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
if (allowedOrigins.Length == 0)
{
    allowedOrigins = ["http://localhost:5173", "http://localhost:4200", "http://localhost:8081"];
}

builder.Services.AddCors(options => options.AddPolicy("CoopWalletCors", policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

var jwt = builder.Configuration.GetSection(JwtOptions.SectionName);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Issuer"] ?? "CoopWallet",
            ValidateAudience = true,
            ValidAudience = jwt["Audience"] ?? "CoopWalletClient",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"] ?? string.Empty)),
            ValidateLifetime = true,
            RequireExpirationTime = true,
            RequireSignedTokens = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = ClaimTypes.NameIdentifier,
            RoleClaimType = ClaimTypes.Role
        };
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                await ApiErrorWriter.WriteAsync(context.HttpContext, 401, "unauthorized", "Se requiere un accessToken válido.",
                    cancellationToken: context.HttpContext.RequestAborted);
            },
            OnForbidden = async context =>
            {
                await ApiErrorWriter.WriteAsync(context.HttpContext, 403, "forbidden", "Tu rol no tiene permiso para este recurso.",
                    cancellationToken: context.HttpContext.RequestAborted);
            },
            OnTokenValidated = async context =>
            {
                if (!Guid.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var memberId))
                {
                    context.Fail("Identificador de socio inválido.");
                    return;
                }

                using var scope = context.HttpContext.RequestServices.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IMemberRepository>();
                var member = await repository.GetByIdAsync(memberId, context.HttpContext.RequestAborted);
                if (member is null || member.IsBlocked || !member.EmailVerified ||
                    context.Principal!.FindFirstValue(ClaimTypes.Role) != member.Role)
                {
                    context.Fail("Cuenta no habilitada.");
                }
            }
        };
    });

builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 120, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
    options.OnRejected = async (rejectedContext, cancellationToken) =>
    {
        rejectedContext.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await ApiErrorWriter.WriteAsync(rejectedContext.HttpContext, 429, "rate_limited", "Demasiadas solicitudes. Intenta nuevamente en un minuto.",
            cancellationToken: cancellationToken);
    };
});

var app = builder.Build();

if (app.Configuration.GetValue<bool>("DemoMode:Enabled"))
{
    app.Logger.LogWarning("DemoMode está ACTIVO. Los códigos académicos pueden aparecer en respuestas/notificaciones. Desactívalo en producción.");
}

if (!app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseCors("CoopWalletCors");
app.UseRateLimiter();
app.UseMiddleware<ApiNotFoundMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

if (app.Configuration.GetValue("Swagger:Enabled", true))
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "CoopWallet API v1"));
}

app.MapGet("/", () => Results.Ok(new { service = "CoopWallet API", version = "v1", documentation = "/swagger" })).AllowAnonymous();
app.MapGet("/health/live", () => Results.Ok(new { status = "Healthy" })).AllowAnonymous();
app.MapGet("/health/ready", async (IServiceProvider services, CancellationToken cancellationToken) =>
{
    var result = await services.GetRequiredService<HealthCheckService>().CheckHealthAsync(cancellationToken);
    return result.Status == HealthStatus.Healthy
        ? Results.Ok(new { status = result.Status.ToString() })
        : Results.Json(new { status = result.Status.ToString() }, statusCode: StatusCodes.Status503ServiceUnavailable);
}).AllowAnonymous();

app.MapControllers();
await DatabaseInitializer.InitializeAsync(app.Services);
app.Run();

public partial class Program
{
}
