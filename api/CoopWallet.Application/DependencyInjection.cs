using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CoopWallet.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ITransferService, TransferService>();
        services.AddScoped<ILoanService, LoanService>();
        services.AddScoped<IAdminService, AdminService>();
        return services;
    }
}
