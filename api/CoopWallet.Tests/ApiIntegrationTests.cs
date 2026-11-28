using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using CoopWallet.Infrastructure.Data;
using Xunit;

namespace CoopWallet.Tests;

public sealed class ApiIntegrationTests
{
    [Fact]
    public async Task Health_and_swagger_are_public_and_available()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/ready")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/swagger/v1/swagger.json")).StatusCode);
    }

    [Fact]
    public async Task Anonymous_and_validation_errors_use_standard_json()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        var unauthorized = await client.GetAsync("/api/cuentas/mia");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        var body = await unauthorized.Content.ReadFromJsonAsync<ApiErrorResponse>();
        Assert.Equal("unauthorized", body!.Error.Code);
        Assert.NotEmpty(body.TraceId);
        var missing = await client.GetAsync("/api/no-existe");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("not_found", (await missing.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Error.Code);

        var invalid = await client.PostAsJsonAsync("/api/auth/login", new { });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        body = await invalid.Content.ReadFromJsonAsync<ApiErrorResponse>();
        Assert.Equal("validation_error", body!.Error.Code);
        Assert.NotNull(body.Error.Details);
    }

    [Fact]
    public async Task Demo_registration_verification_and_login_work_without_smtp()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var registration = await client.PostAsJsonAsync("/api/auth/registro", new
        {
            memberNumber = $"NEW-{suffix}",
            fullName = "Nuevo Socio",
            email = $"nuevo-{suffix}@test.local",
            password = "Nuevo123!"
        });
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);
        var registered = await registration.Content.ReadFromJsonAsync<RegisterResponse>();
        Assert.NotNull(registered!.DemoVerificationCode);
        var verify = await client.PostAsJsonAsync("/api/auth/verificar", new { email = $"nuevo-{suffix}@test.local", code = registered.DemoVerificationCode });
        Assert.Equal(HttpStatusCode.OK, verify.StatusCode);
        var auth = await LoginAsync(client, $"nuevo-{suffix}@test.local", "Nuevo123!");
        Assert.Equal(Roles.Socio, auth.Member.Role);
        using var request = Authorized(HttpMethod.Get, "/api/cuentas/mia", auth.AccessToken);
        var account = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, account.StatusCode);
        Assert.Equal(0m, (await account.Content.ReadFromJsonAsync<AccountResponse>())!.Balance);
    }

    [Fact]
    public async Task Role_authorization_blocks_socio_and_allows_credit_and_admin_staff()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        var socio = await LoginAsync(client, "socio@coopwallet.test", "Socio123!");
        using (var socioRequest = Authorized(HttpMethod.Get, "/api/creditos/pendientes", socio.AccessToken))
        {
            var forbidden = await client.SendAsync(socioRequest);
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
            Assert.Equal("forbidden", (await forbidden.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Error.Code);
        }

        var official = await LoginAsync(client, "oficial@coopwallet.test", "Oficial123!");
        using (var officialRequest = Authorized(HttpMethod.Get, "/api/creditos/pendientes", official.AccessToken))
        {
            Assert.Equal(HttpStatusCode.OK, (await client.SendAsync(officialRequest)).StatusCode);
        }

        var admin = await LoginAsync(client, "admin@coopwallet.test", "Admin123!");
        using (var adminRequest = Authorized(HttpMethod.Get, "/api/admin/reportes/transacciones", admin.AccessToken))
        {
            Assert.Equal(HttpStatusCode.OK, (await client.SendAsync(adminRequest)).StatusCode);
        }
    }

    [Fact]
    public async Task Demo_transfer_is_idempotent_and_produces_pdf_and_in_app_notifications()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        var auth = await LoginAsync(client, "socio@coopwallet.test", "Socio123!");
        var otpResponse = await PostAuthorizedJsonAsync(client, "/api/transferencias/otp", new
        {
            destinationAccountNumber = "001-000002",
            amount = 100m,
            description = "Pago de prueba"
        }, auth.AccessToken);
        Assert.Equal(HttpStatusCode.OK, otpResponse.StatusCode);
        var otp = await otpResponse.Content.ReadFromJsonAsync<TransferOtpResponse>();
        Assert.NotNull(otp!.DemoOtp);

        using var confirmRequest = Authorized(HttpMethod.Post, $"/api/transferencias/{otp.TransferId}/confirmar", auth.AccessToken);
        confirmRequest.Headers.Add("Idempotency-Key", "integration-idempotency-key");
        confirmRequest.Content = JsonContent.Create(new { otp = otp.DemoOtp });
        var first = await client.SendAsync(confirmRequest);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var receipt = await first.Content.ReadFromJsonAsync<TransferReceiptResponse>();
        Assert.Equal(3_900m, receipt!.SourceBalanceAfter);
        Assert.Equal(3_100m, receipt.DestinationBalanceAfter);

        using var repeatRequest = Authorized(HttpMethod.Post, $"/api/transferencias/{otp.TransferId}/confirmar", auth.AccessToken);
        repeatRequest.Headers.Add("Idempotency-Key", "integration-idempotency-key");
        repeatRequest.Content = JsonContent.Create(new { otp = otp.DemoOtp });
        var repeated = await client.SendAsync(repeatRequest);
        Assert.Equal(HttpStatusCode.OK, repeated.StatusCode);
        Assert.Equal(receipt.TransferId, (await repeated.Content.ReadFromJsonAsync<TransferReceiptResponse>())!.TransferId);

        using var accountRequest = Authorized(HttpMethod.Get, "/api/cuentas/mia", auth.AccessToken);
        Assert.Equal(3_900m, (await (await client.SendAsync(accountRequest)).Content.ReadFromJsonAsync<AccountResponse>())!.Balance);
        using var pdfRequest = Authorized(HttpMethod.Get, $"/api/transferencias/{otp.TransferId}/recibo.pdf", auth.AccessToken);
        var pdf = await client.SendAsync(pdfRequest);
        Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("%PDF-", Encoding.ASCII.GetString((await pdf.Content.ReadAsByteArrayAsync()), 0, 5));
        using var notificationRequest = Authorized(HttpMethod.Get, "/api/notificaciones/mias?unreadOnly=true", auth.AccessToken);
        using var notifications = JsonDocument.Parse(await (await client.SendAsync(notificationRequest)).Content.ReadAsStringAsync());
        Assert.Contains(notifications.RootElement.GetProperty("items").EnumerateArray(),
            item => item.GetProperty("message").GetString()!.Contains("Referencia", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Refresh_rotation_logout_and_reuse_protection_work()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        var auth = await LoginAsync(client, "socio@coopwallet.test", "Socio123!");
        var refreshed = await client.PostAsJsonAsync("/api/auth/refresh", new { refreshToken = auth.RefreshToken });
        Assert.Equal(HttpStatusCode.OK, refreshed.StatusCode);
        var rotated = await refreshed.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotEqual(auth.RefreshToken, rotated!.RefreshToken);
        var reuse = await client.PostAsJsonAsync("/api/auth/refresh", new { refreshToken = auth.RefreshToken });
        Assert.Equal(HttpStatusCode.Unauthorized, reuse.StatusCode);
        Assert.Equal("refresh_token_reused", (await reuse.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Error.Code);

        var login = await LoginAsync(client, "socio@coopwallet.test", "Socio123!");
        var logout = await client.PostAsJsonAsync("/api/auth/logout", new { refreshToken = login.RefreshToken });
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        var afterLogout = await client.PostAsJsonAsync("/api/auth/refresh", new { refreshToken = login.RefreshToken });
        Assert.Equal(HttpStatusCode.Unauthorized, afterLogout.StatusCode);
    }

    [Fact]
    public async Task Login_rate_limit_returns_standard_429()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        for (var attempt = 1; attempt <= 6; attempt++)
        {
            var response = await client.PostAsJsonAsync("/api/auth/login", new { email = "socio@coopwallet.test", password = "Wrong123!" });
            if (attempt <= 5)
            {
                Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            }
            else
            {
                Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
                Assert.Equal("rate_limited", (await response.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Error.Code);
            }
        }
    }

    [Fact]
    public async Task Loan_simulation_returns_spanish_financial_fields_and_enforces_policy()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        var auth = await LoginAsync(client, "socio@coopwallet.test", "Socio123!");
        using var simulationRequest = Authorized(HttpMethod.Get, "/api/prestamos/simulacion?amount=10000&termMonths=24&tipoPrestamo=consumo", auth.AccessToken);
        var response = await client.SendAsync(simulationRequest);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(0.15m, document.RootElement.GetProperty("tasaInteresAnual").GetDecimal());
        Assert.Equal(0m, document.RootElement.GetProperty("comisiones").GetDecimal());
        Assert.True(document.RootElement.GetProperty("cuotaMensual").GetDecimal() > 0m);
        Assert.True(document.RootElement.GetProperty("costoTotal").GetDecimal() > 10_000m);
        Assert.Contains("prototipo", document.RootElement.GetProperty("aviso").GetString(), StringComparison.OrdinalIgnoreCase);

        using var invalidRequest = Authorized(HttpMethod.Get, "/api/prestamos/simulacion?amount=10000&termMonths=25&tipoPrestamo=consumo", auth.AccessToken);
        var invalid = await client.SendAsync(invalidRequest);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Equal("validation_error", (await invalid.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Error.Code);
    }

    [Fact]
    public async Task Admin_block_revokes_existing_access_and_refresh_session()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        var socio = await LoginAsync(client, "socio2@coopwallet.test", "Socio123!");
        var admin = await LoginAsync(client, "admin@coopwallet.test", "Admin123!");
        var block = await PostAuthorizedJsonAsync(client, "/api/admin/miembros/22222222-2222-2222-2222-222222222222/bloqueo",
            new { isBlocked = true, reason = "Cuenta de prueba bloqueada" }, admin.AccessToken);
        Assert.Equal(HttpStatusCode.OK, block.StatusCode);
        using var request = Authorized(HttpMethod.Get, "/api/cuentas/mia", socio.AccessToken);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.SendAsync(request)).StatusCode);
        var refresh = await client.PostAsJsonAsync("/api/auth/refresh", new { refreshToken = socio.RefreshToken });
        Assert.Equal(HttpStatusCode.Unauthorized, refresh.StatusCode);
    }

    private static async Task<AuthResponse> LoginAsync(HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest { Email = email, Password = password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<AuthResponse>())!;
    }

    private static HttpRequestMessage Authorized(HttpMethod method, string url, string token)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }

    private static async Task<HttpResponseMessage> PostAuthorizedJsonAsync(HttpClient client, string url, object body, string token)
    {
        using var request = Authorized(HttpMethod.Post, url, token);
        request.Content = JsonContent.Create(body);
        return await client.SendAsync(request);
    }
}

public sealed class CoopWalletApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"coopwallet-tests-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "integration-test-signing-key-with-at-least-32-characters",
            ["Database:Path"] = _databasePath,
            ["ConnectionStrings:Sqlite"] = "",
            ["DemoMode:Enabled"] = "true",
            ["Seed:Enabled"] = "true",
            ["Smtp:Host"] = "",
            ["Fcm:Enabled"] = "false"
        }));
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite($"Data Source={_databasePath}"));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing) return;
        SqliteConnection.ClearAllPools();
        foreach (var suffix in new[] { "", "-wal", "-shm" })
        {
            var path = _databasePath + suffix;
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
