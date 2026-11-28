using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Options;
using CoopWallet.Infrastructure.Data;
using CoopWallet.Infrastructure.Health;
using CoopWallet.Infrastructure.Notifications;
using CoopWallet.Infrastructure.Receipts;
using CoopWallet.Infrastructure.Repositories;
using CoopWallet.Infrastructure.Security;
using CoopWallet.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace CoopWallet.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>().Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(x => !string.IsNullOrWhiteSpace(x.Key) && x.Key.Length >= 32, "Jwt:Key debe tener al menos 32 caracteres.")
            .Validate(x => x.AccessTokenMinutes is >= 1 and <= 60, "Jwt:AccessTokenMinutes debe estar entre 1 y 60.")
            .ValidateOnStart();
        services.AddOptions<SmtpOptions>().Bind(configuration.GetSection(SmtpOptions.SectionName));
        services.AddOptions<FcmOptions>().Bind(configuration.GetSection(FcmOptions.SectionName));
        services.AddOptions<SeedOptions>().Bind(configuration.GetSection(SeedOptions.SectionName));
        services.AddSingleton<IDemoMode>(sp => sp.GetRequiredService<IOptions<DemoModeOptions>>().Value);
        services.Configure<DemoModeOptions>(configuration.GetSection(DemoModeOptions.SectionName));

        var connectionString = SqliteConnectionString.Resolve(configuration);
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IMemberRepository, MemberRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ITransferRepository, TransferRepository>();
        services.AddScoped<IMovementRepository, MovementRepository>();
        services.AddScoped<ILoanRepository, LoanRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IVerificationTokenRepository, VerificationTokenRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();

        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IPasswordHasher, IdentityPasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();
        services.AddSingleton<IEmailSender, EmailSender>();
        services.AddSingleton<ITransferReceiptPdfGenerator, TransferReceiptPdfGenerator>();
        services.AddHttpClient("fcm", client => client.Timeout = TimeSpan.FromSeconds(10));
        services.AddSingleton<IFcmSender, FcmHttpSender>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("sqlite");
        return services;
    }
}
