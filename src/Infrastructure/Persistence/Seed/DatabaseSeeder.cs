using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    /// <summary>
    /// Aplica migraciones y siembra los datos de demostración. Pensado para Development,
    /// invocado desde la API al arrancar (una sola línea en Program.cs).
    /// </summary>
    public static async Task MigrateAndSeedDevelopmentAsync(
        this IServiceProvider services,
        CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.MigrateAsync(ct);
        await DemoSeeder.SeedAsync(context, ct);
    }
}
