using CoopWallet.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CoopWallet.Infrastructure.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var context = provider.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync(cancellationToken);
        if (provider.GetRequiredService<IOptions<SeedOptions>>().Value.Enabled)
        {
            await DemoSeeder.SeedAsync(context, provider, cancellationToken);
        }
    }
}
