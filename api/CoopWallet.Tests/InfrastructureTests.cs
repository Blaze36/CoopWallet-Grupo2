using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;
using CoopWallet.Infrastructure;
using CoopWallet.Infrastructure.Notifications;
using CoopWallet.Infrastructure.Receipts;
using CoopWallet.Infrastructure.Security;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace CoopWallet.Tests;

public sealed class InfrastructureTests
{
    [Fact]
    public void Identity_password_hasher_accepts_only_correct_password()
    {
        var hasher = new IdentityPasswordHasher();
        var member = new Member { Id = Guid.NewGuid(), Email = "hash@test.local" };
        var hash = hasher.HashPassword(member, "Socio123!");
        Assert.True(hasher.VerifyHashedPassword(member, "Socio123!", hash));
        Assert.False(hasher.VerifyHashedPassword(member, "Wrong123!", hash));
        Assert.NotEqual("Socio123!", hash);
    }

    [Fact]
    public void Jwt_access_token_has_role_and_fifteen_minute_expiry()
    {
        var clock = new FixedClock(new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc));
        var service = new JwtTokenService(Options.Create(new JwtOptions { Key = "unit-test-signing-key-at-least-32-characters" }), clock);
        var member = new Member { Id = Guid.NewGuid(), Email = "jwt@test.local", MemberNumber = "JWT-1", Role = Roles.OficialCreditos };
        var result = service.CreateAccessToken(member);
        var token = new JwtSecurityTokenHandler().ReadJwtToken(result.Token);
        Assert.Equal(member.Id.ToString(), token.Claims.Single(x => x.Type == ClaimTypes.NameIdentifier).Value);
        Assert.Equal(Roles.OficialCreditos, token.Claims.Single(x => x.Type == ClaimTypes.Role).Value);
        Assert.Equal(clock.UtcNow.AddMinutes(15), result.ExpiresAtUtc);
        Assert.Equal(TimeSpan.FromDays(7), service.RefreshTokenLifetime);
    }

    [Fact]
    public void Receipt_generator_creates_valid_pdf_header()
    {
        var pdf = new TransferReceiptPdfGenerator().Generate(new TransferReceiptResponse
        {
            TransferId = Guid.NewGuid(),
            Reference = "CW-TEST-001",
            ConfirmedAtUtc = DateTime.UtcNow,
            SourceAccountNumber = "001-000001",
            DestinationAccountNumber = "001-000002",
            Amount = 100m,
            Description = "Prueba PDF",
            SourceBalanceAfter = 900m,
            DestinationBalanceAfter = 100m
        });
        Assert.StartsWith("%PDF-", System.Text.Encoding.ASCII.GetString(pdf, 0, 5));
        Assert.True(pdf.Length > 1_000);
    }

    [Fact]
    public async Task Disabled_fcm_hook_does_not_claim_delivery()
    {
        var sender = new FcmHttpSender(Options.Create(new CoopWallet.Infrastructure.FcmOptions { Enabled = false }),
            new NoHttpClientFactory(), NullLogger<FcmHttpSender>.Instance);
        var result = await sender.SendAsync("device-token", "Título", "Mensaje");
        Assert.False(result);
    }

    [Fact]
    public async Task Missing_smtp_configuration_only_logs_and_returns()
    {
        var sender = new EmailSender(Options.Create(new CoopWallet.Infrastructure.SmtpOptions()), NullLogger<EmailSender>.Instance);
        await sender.SendAsync("demo@test.local", "Prueba", "<p>Sin entrega real</p>");
    }

    private sealed class NoHttpClientFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => throw new InvalidOperationException("No HTTP client should be created when FCM is disabled.");
    }
}
