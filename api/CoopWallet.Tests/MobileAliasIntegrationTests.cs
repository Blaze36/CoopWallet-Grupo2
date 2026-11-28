using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CoopWallet.Tests;

public sealed class MobileAliasIntegrationTests
{
    [Fact]
    public async Task Mobile_alias_paths_are_documented_in_openapi()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var paths = document.RootElement.GetProperty("paths");
        string[] expected =
        [
            "/api/auth/register", "/api/auth/verify-email", "/api/auth/login", "/api/auth/refresh",
            "/api/auth/forgot-password", "/api/auth/reset-password", "/api/auth/logout", "/api/cuentas",
            "/api/cuentas/{id}/movimientos", "/api/transferencias/otp", "/api/transferencias",
            "/api/transferencias/{transferId}/comprobante", "/api/prestamos/simular",
            "/api/prestamos/solicitudes", "/api/prestamos/solicitudes/{loanId}", "/api/admin/socios",
            "/api/admin/socios/{memberId}/bloqueo", "/api/admin/transacciones", "/api/notificaciones"
        ];
        Assert.All(expected, path => Assert.True(paths.TryGetProperty(path, out _), $"Missing OpenAPI path: {path}"));
    }

    [Fact]
    public async Task Mobile_auth_aliases_register_verify_and_map_all_login_roles()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var email = $"movil-{suffix}@test.local";
        var register = await client.PostAsJsonAsync("/api/auth/register", new
        {
            nombre = "Socio Móvil",
            email,
            password = "Nuevo123!",
            numeroSocio = $"MOV-{suffix}"
        });
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);
        var registered = await register.Content.ReadFromJsonAsync<RegisterResponse>();
        Assert.NotNull(registered!.DemoVerificationCode);

        var verify = await client.PostAsJsonAsync("/api/auth/verify-email", new { email, token = registered.DemoVerificationCode });
        Assert.Equal(HttpStatusCode.OK, verify.StatusCode);
        var socio = await LoginAsync(client, email, "Nuevo123!");
        Assert.Equal(Roles.Socio, socio.Member.Role);
        Assert.Equal($"MOV-{suffix}".ToUpperInvariant(), socio.Member.NumeroSocio);
        Assert.Equal("Socio Móvil", socio.User.Nombre);
        Assert.Equal(socio.Member.Id, socio.User.Id);
        Assert.Equal(Roles.Socio, socio.User.Rol);

        var oficial = await LoginAsync(client, "oficial@coopwallet.test", "Oficial123!");
        Assert.Equal(Roles.OficialCreditos, oficial.User.Rol);
        Assert.Equal(Roles.OficialCreditos, oficial.User.Role);
        var admin = await LoginAsync(client, "admin@coopwallet.test", "Admin123!");
        Assert.Equal(Roles.Administrador, admin.Member.Rol);
        Assert.Equal(Roles.Administrador, admin.User.Role);
    }

    [Fact]
    public async Task Mobile_refresh_forgot_reset_logout_and_notification_aliases_work()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        var login = await LoginAsync(client, "socio@coopwallet.test", "Socio123!");
        var refresh = await client.PostAsJsonAsync("/api/auth/refresh", new { token = login.RefreshToken });
        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
        var rotated = await refresh.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotEqual(login.RefreshToken, rotated!.RefreshToken);

        var forgot = await client.PostAsJsonAsync("/api/auth/forgot-password", new { correo = "socio@coopwallet.test" });
        Assert.Equal(HttpStatusCode.OK, forgot.StatusCode);
        using var notificationRequest = Authorized(HttpMethod.Get, "/api/notificaciones?unreadOnly=true", rotated.AccessToken);
        var notificationResponse = await client.SendAsync(notificationRequest);
        Assert.Equal(HttpStatusCode.OK, notificationResponse.StatusCode);
        using var notifications = JsonDocument.Parse(await notificationResponse.Content.ReadAsStringAsync());
        var notification = notifications.RootElement.GetProperty("items").EnumerateArray().First();
        Assert.False(string.IsNullOrWhiteSpace(notification.GetProperty("title").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(notification.GetProperty("mensaje").GetString()));
        Assert.Equal(notification.GetProperty("isRead").GetBoolean(), notification.GetProperty("leida").GetBoolean());
        Assert.Equal(notification.GetProperty("createdAtUtc").GetDateTime(), notification.GetProperty("fecha").GetDateTime());
        var message = notification.GetProperty("mensaje").GetString()!;
        var code = new string(message.Where(char.IsDigit).Take(6).ToArray());
        Assert.Equal(6, code.Length);

        var reset = await client.PostAsJsonAsync("/api/auth/reset-password", new
        {
            correo = "socio@coopwallet.test",
            token = code,
            password = "Otra123!"
        });
        Assert.Equal(HttpStatusCode.OK, reset.StatusCode);
        var oldLogin = await client.PostAsJsonAsync("/api/auth/login", new { email = "socio@coopwallet.test", password = "Socio123!" });
        Assert.Equal(HttpStatusCode.Unauthorized, oldLogin.StatusCode);
        var newLogin = await LoginAsync(client, "socio@coopwallet.test", "Otra123!");
        var revokedRefresh = await client.PostAsJsonAsync("/api/auth/refresh", new { token = rotated.RefreshToken });
        Assert.Equal(HttpStatusCode.Unauthorized, revokedRefresh.StatusCode);

        var logout = await client.PostAsJsonAsync("/api/auth/logout", new { token = newLogin.RefreshToken });
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        var afterLogout = await client.PostAsJsonAsync("/api/auth/refresh", new { token = newLogin.RefreshToken });
        Assert.Equal(HttpStatusCode.Unauthorized, afterLogout.StatusCode);

        await client.PostAsJsonAsync("/api/auth/forgot-password", new { email = "socio@coopwallet.test" });
        using var secondNotificationRequest = Authorized(HttpMethod.Get, "/api/notificaciones?unreadOnly=true", newLogin.AccessToken);
        using var secondNotifications = JsonDocument.Parse(await (await client.SendAsync(secondNotificationRequest)).Content.ReadAsStringAsync());
        var secondMessage = secondNotifications.RootElement.GetProperty("items").EnumerateArray().First().GetProperty("mensaje").GetString()!;
        var secondCode = new string(secondMessage.Where(char.IsDigit).Take(6).ToArray());
        var resetWithSpanishFields = await client.PostAsJsonAsync("/api/auth/reset-password", new
        {
            correo = "socio@coopwallet.test",
            codigo = secondCode,
            nuevaPassword = "Final123!"
        });
        Assert.Equal(HttpStatusCode.OK, resetWithSpanishFields.StatusCode);
        await LoginAsync(client, "socio@coopwallet.test", "Final123!");
    }

    [Fact]
    public async Task Mobile_accounts_items_page_and_movements_accept_own_guid_or_account_number()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        var auth = await LoginAsync(client, "socio@coopwallet.test", "Socio123!");
        using var accountsRequest = Authorized(HttpMethod.Get, "/api/cuentas", auth.AccessToken);
        var accountsResponse = await client.SendAsync(accountsRequest);
        Assert.Equal(HttpStatusCode.OK, accountsResponse.StatusCode);
        using var accounts = JsonDocument.Parse(await accountsResponse.Content.ReadAsStringAsync());
        Assert.Equal(JsonValueKind.Object, accounts.RootElement.ValueKind);
        Assert.Equal(JsonValueKind.Array, accounts.RootElement.GetProperty("items").ValueKind);
        Assert.Equal(1, accounts.RootElement.GetProperty("pageNumber").GetInt32());
        Assert.Equal(20, accounts.RootElement.GetProperty("pageSize").GetInt32());
        Assert.Equal(1, accounts.RootElement.GetProperty("totalItems").GetInt32());
        Assert.Equal(1, accounts.RootElement.GetProperty("totalPages").GetInt32());
        Assert.False(accounts.RootElement.GetProperty("hasNextPage").GetBoolean());
        var account = accounts.RootElement.GetProperty("items").EnumerateArray().Single();
        Assert.Equal("001-000001", account.GetProperty("id").GetString());
        Assert.Equal(account.GetProperty("id").GetString(), account.GetProperty("numeroCuenta").GetString());
        Assert.Equal("Ahorros", account.GetProperty("tipoCuenta").GetString());
        Assert.Equal("HNL", account.GetProperty("moneda").GetString());
        Assert.True(account.GetProperty("saldo").GetDecimal() >= 0m);
        var accountGuid = account.GetProperty("accountId").GetGuid();

        foreach (var id in new[] { "001-000001", accountGuid.ToString() })
        {
            using var request = Authorized(HttpMethod.Get, $"/api/cuentas/{id}/movimientos?desde=2000-01-01T00:00:00Z&hasta=2100-01-01T00:00:00Z&pageSize=20", auth.AccessToken);
            var response = await client.SendAsync(request);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            using var page = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.True(page.RootElement.GetProperty("totalItems").GetInt32() >= 2);
            var movement = page.RootElement.GetProperty("items").EnumerateArray().First();
            Assert.NotEqual(Guid.Empty, movement.GetProperty("id").GetGuid());
            Assert.True(movement.GetProperty("monto").GetDecimal() > 0m);
            Assert.NotEqual(default, movement.GetProperty("fecha").GetDateTime());
            Assert.False(string.IsNullOrWhiteSpace(movement.GetProperty("tipo").GetString()));
            Assert.False(string.IsNullOrWhiteSpace(movement.GetProperty("descripcion").GetString()));
            Assert.Equal("Completado", movement.GetProperty("estado").GetString());
            Assert.True(movement.TryGetProperty("transferId", out _));
        }

        using var foreign = Authorized(HttpMethod.Get, "/api/cuentas/001-000002/movimientos", auth.AccessToken);
        Assert.Equal(HttpStatusCode.NotFound, (await client.SendAsync(foreign)).StatusCode);
        using var invalidDates = Authorized(HttpMethod.Get, "/api/cuentas/001-000001/movimientos?desde=2026-02-01T00:00:00Z&hasta=2026-01-01T00:00:00Z", auth.AccessToken);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.SendAsync(invalidDates)).StatusCode);
    }

    [Fact]
    public async Task Mobile_two_call_otp_transfer_confirm_receipt_and_idempotency_work()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        var auth = await LoginAsync(client, "socio@coopwallet.test", "Socio123!");
        var invalidOrigin = await PostAuthorizedAsync(client, "/api/transferencias/otp", new
        {
            cuentaOrigenId = "001-000002",
            cuentaDestinoId = "001-000001",
            monto = 10m
        }, auth.AccessToken);
        Assert.Equal(HttpStatusCode.Forbidden, invalidOrigin.StatusCode);

        var otpResponse = await PostAuthorizedAsync(client, "/api/transferencias/otp", new
        {
            cuentaOrigenId = "001-000001",
            cuentaDestinoId = "001-000002",
            monto = 125m
        }, auth.AccessToken);
        Assert.Equal(HttpStatusCode.OK, otpResponse.StatusCode);
        using var otpDocument = JsonDocument.Parse(await otpResponse.Content.ReadAsStringAsync());
        var transferId = otpDocument.RootElement.GetProperty("transferId").GetGuid();
        var otp = otpDocument.RootElement.GetProperty("demoOtp").GetString()!;
        Assert.Equal(125m, otpDocument.RootElement.GetProperty("monto").GetDecimal());
        Assert.Equal("001-000001", otpDocument.RootElement.GetProperty("cuentaOrigenId").GetString());
        Assert.Equal("001-000002", otpDocument.RootElement.GetProperty("cuentaDestinoId").GetString());

        var body = new
        {
            cuentaOrigenId = "001-000001",
            cuentaDestinoId = "001-000002",
            monto = 125m,
            otp,
            idempotencyKey = "mobile-alias-idempotency"
        };
        var confirm = await PostAuthorizedAsync(client, "/api/transferencias", body, auth.AccessToken, "mobile-alias-idempotency");
        Assert.Equal(HttpStatusCode.OK, confirm.StatusCode);
        using var receipt = JsonDocument.Parse(await confirm.Content.ReadAsStringAsync());
        Assert.Equal(transferId, receipt.RootElement.GetProperty("transferId").GetGuid());
        Assert.Equal(125m, receipt.RootElement.GetProperty("monto").GetDecimal());
        Assert.Equal("001-000001", receipt.RootElement.GetProperty("cuentaOrigenId").GetString());

        var replay = await PostAuthorizedAsync(client, "/api/transferencias", body, auth.AccessToken, "mobile-alias-idempotency");
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        using var replayReceipt = JsonDocument.Parse(await replay.Content.ReadAsStringAsync());
        Assert.Equal(transferId, replayReceipt.RootElement.GetProperty("transferId").GetGuid());
        Assert.Equal(receipt.RootElement.GetProperty("sourceBalanceAfter").GetDecimal(), replayReceipt.RootElement.GetProperty("sourceBalanceAfter").GetDecimal());

        using var pdfRequest = Authorized(HttpMethod.Get, $"/api/transferencias/{transferId}/comprobante", auth.AccessToken);
        var pdf = await client.SendAsync(pdfRequest);
        Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("%PDF-", Encoding.ASCII.GetString(await pdf.Content.ReadAsByteArrayAsync(), 0, 5));

        var mismatch = await PostAuthorizedAsync(client, "/api/transferencias", new
        {
            cuentaOrigenId = "001-000001",
            cuentaDestinoId = "001-000002",
            monto = 125m,
            otp,
            idempotencyKey = "different-body-key"
        }, auth.AccessToken, "mobile-alias-idempotency");
        Assert.Equal(HttpStatusCode.BadRequest, mismatch.StatusCode);
    }

    [Fact]
    public async Task Mobile_loan_aliases_enforce_roles_and_return_spanish_statuses()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        var socio = await LoginAsync(client, "socio@coopwallet.test", "Socio123!");
        var oficial = await LoginAsync(client, "oficial@coopwallet.test", "Oficial123!");
        var admin = await LoginAsync(client, "admin@coopwallet.test", "Admin123!");

        var personal = await PostAuthorizedAsync(client, "/api/prestamos/simular", new { tipo = "personal", monto = 5000m, meses = 12 }, socio.AccessToken);
        Assert.Equal(HttpStatusCode.OK, personal.StatusCode);
        using var personalDocument = JsonDocument.Parse(await personal.Content.ReadAsStringAsync());
        Assert.Equal(0.18m, personalDocument.RootElement.GetProperty("tasaInteresAnual").GetDecimal());
        Assert.Equal("Personal", personalDocument.RootElement.GetProperty("tipo").GetString());
        Assert.Equal(12, personalDocument.RootElement.GetProperty("meses").GetInt32());
        var consumption = await PostAuthorizedAsync(client, "/api/prestamos/simular", new { tipo = "consumo", monto = 10000m, meses = 24 }, socio.AccessToken);
        Assert.Equal(HttpStatusCode.OK, consumption.StatusCode);
        using var consumptionDocument = JsonDocument.Parse(await consumption.Content.ReadAsStringAsync());
        Assert.Equal(0.15m, consumptionDocument.RootElement.GetProperty("tasaInteresAnual").GetDecimal());
        Assert.Equal(0m, consumptionDocument.RootElement.GetProperty("comisiones").GetDecimal());
        var invalidTerm = await PostAuthorizedAsync(client, "/api/prestamos/simular", new { tipo = "consumo", monto = 10000m, meses = 25 }, socio.AccessToken);
        Assert.Equal(HttpStatusCode.BadRequest, invalidTerm.StatusCode);

        var create = await PostAuthorizedAsync(client, "/api/prestamos/solicitudes", new { tipo = "personal", monto = 5000m, meses = 12 }, socio.AccessToken);
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        using var created = JsonDocument.Parse(await create.Content.ReadAsStringAsync());
        var loanId = created.RootElement.GetProperty("id").GetGuid();
        Assert.Equal("Pendiente", created.RootElement.GetProperty("estado").GetString());
        Assert.Equal("Personal", created.RootElement.GetProperty("tipo").GetString());
        Assert.Equal("personal", created.RootElement.GetProperty("tipoPrestamo").GetString());
        Assert.Equal(5000m, created.RootElement.GetProperty("monto").GetDecimal());
        Assert.Equal(12, created.RootElement.GetProperty("meses").GetInt32());
        Assert.Equal(12, created.RootElement.GetProperty("plazoMeses").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(created.RootElement.GetProperty("purpose").GetString()));

        using var mineRequest = Authorized(HttpMethod.Get, "/api/prestamos/solicitudes", socio.AccessToken);
        using var mine = JsonDocument.Parse(await (await client.SendAsync(mineRequest)).Content.ReadAsStringAsync());
        Assert.Contains(mine.RootElement.GetProperty("items").EnumerateArray(), x => x.GetProperty("id").GetGuid() == loanId);
        using var pendingRequest = Authorized(HttpMethod.Get, "/api/prestamos/solicitudes", oficial.AccessToken);
        using var pending = JsonDocument.Parse(await (await client.SendAsync(pendingRequest)).Content.ReadAsStringAsync());
        Assert.Contains(pending.RootElement.GetProperty("items").EnumerateArray(), x => x.GetProperty("id").GetGuid() == loanId);
        using var adminRequest = Authorized(HttpMethod.Get, "/api/prestamos/solicitudes", admin.AccessToken);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(adminRequest)).StatusCode);

        var approve = await SendPatchAsync(client, $"/api/prestamos/solicitudes/{loanId}", new { decision = "Aprobada", comentario = "Aprobado por oficial" }, oficial.AccessToken);
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        using var approved = JsonDocument.Parse(await approve.Content.ReadAsStringAsync());
        Assert.Equal("Aprobada", approved.RootElement.GetProperty("estado").GetString());
        Assert.Equal("Aprobado por oficial", approved.RootElement.GetProperty("comentario").GetString());
        var adminPatch = await SendPatchAsync(client, $"/api/prestamos/solicitudes/{loanId}", new { decision = "Rechazada", comentario = "Admin no autorizado" }, admin.AccessToken);
        Assert.Equal(HttpStatusCode.Forbidden, adminPatch.StatusCode);

        var secondCreate = await PostAuthorizedAsync(client, "/api/prestamos/solicitudes", new { tipo = "consumo", monto = 3000m, meses = 6 }, socio.AccessToken);
        using var second = JsonDocument.Parse(await secondCreate.Content.ReadAsStringAsync());
        var secondId = second.RootElement.GetProperty("id").GetGuid();
        var reject = await SendPatchAsync(client, $"/api/prestamos/solicitudes/{secondId}", new { decision = "Rechazada", comentario = "Rechazado por oficial" }, oficial.AccessToken);
        Assert.Equal(HttpStatusCode.OK, reject.StatusCode);
        using var rejected = JsonDocument.Parse(await reject.Content.ReadAsStringAsync());
        Assert.Equal("Rechazada", rejected.RootElement.GetProperty("estado").GetString());
        var socioPatch = await SendPatchAsync(client, $"/api/prestamos/solicitudes/{secondId}", new { decision = "Aprobada", comentario = "Socio no autorizado" }, socio.AccessToken);
        Assert.Equal(HttpStatusCode.Forbidden, socioPatch.StatusCode);
    }

    [Fact]
    public async Task Mobile_admin_socios_block_and_transactions_aliases_work()
    {
        using var factory = new CoopWalletApiFactory();
        using var client = factory.CreateClient();
        var admin = await LoginAsync(client, "admin@coopwallet.test", "Admin123!");
        using var membersRequest = Authorized(HttpMethod.Get, "/api/admin/socios?search=SOC", admin.AccessToken);
        var membersResponse = await client.SendAsync(membersRequest);
        Assert.Equal(HttpStatusCode.OK, membersResponse.StatusCode);
        using var members = JsonDocument.Parse(await membersResponse.Content.ReadAsStringAsync());
        var member = members.RootElement.GetProperty("items").EnumerateArray().First(x => x.GetProperty("numeroSocio").GetString() == "SOC-0002");
        Assert.Equal(member.GetProperty("fullName").GetString(), member.GetProperty("nombre").GetString());
        Assert.Equal(member.GetProperty("accountNumber").GetString(), member.GetProperty("cuentaId").GetString());
        Assert.Equal(member.GetProperty("isBlocked").GetBoolean(), member.GetProperty("bloqueado").GetBoolean());
        Assert.True(member.GetProperty("balance").GetDecimal() >= 0m);

        var block = await SendPatchAsync(client, "/api/admin/socios/22222222-2222-2222-2222-222222222222/bloqueo", new { bloqueado = true }, admin.AccessToken);
        Assert.Equal(HttpStatusCode.OK, block.StatusCode);
        using var blocked = JsonDocument.Parse(await block.Content.ReadAsStringAsync());
        Assert.True(blocked.RootElement.GetProperty("bloqueado").GetBoolean());
        Assert.False(string.IsNullOrWhiteSpace(blocked.RootElement.GetProperty("isBlocked").ToString()));

        using var transactionsRequest = Authorized(HttpMethod.Get, "/api/admin/transacciones?pageSize=20", admin.AccessToken);
        var transactions = await client.SendAsync(transactionsRequest);
        Assert.Equal(HttpStatusCode.OK, transactions.StatusCode);
        using var report = JsonDocument.Parse(await transactions.Content.ReadAsStringAsync());
        Assert.True(report.RootElement.GetProperty("totalItems").GetInt32() >= 4);

        var unblock = await SendPatchAsync(client, "/api/admin/socios/22222222-2222-2222-2222-222222222222/bloqueo", new { bloqueado = false }, admin.AccessToken);
        Assert.Equal(HttpStatusCode.OK, unblock.StatusCode);
        using var unblocked = JsonDocument.Parse(await unblock.Content.ReadAsStringAsync());
        Assert.False(unblocked.RootElement.GetProperty("bloqueado").GetBoolean());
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

    private static async Task<HttpResponseMessage> PostAuthorizedAsync(HttpClient client, string url, object body, string token, string? idempotencyKey = null)
    {
        using var request = Authorized(HttpMethod.Post, url, token);
        request.Content = JsonContent.Create(body);
        if (idempotencyKey is not null) request.Headers.Add("Idempotency-Key", idempotencyKey);
        return await client.SendAsync(request);
    }

    private static async Task<HttpResponseMessage> SendPatchAsync(HttpClient client, string url, object body, string token)
    {
        using var request = Authorized(HttpMethod.Patch, url, token);
        request.Content = JsonContent.Create(body);
        return await client.SendAsync(request);
    }
}
