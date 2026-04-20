using Dockyard.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Dockyard.Data;

public static class DependencyInjection
{
    /// <summary>
    /// Registriert eine DbContext-Factory. Blazor-Komponenten erzeugen pro Vorgang einen eigenen Kontext.
    /// </summary>
    public static IServiceCollection AddDockyardData(this IServiceCollection services, string connectionString)
    {
        services.AddDbContextFactory<DockyardDbContext>(options => options.UseSqlServer(connectionString));
        return services;
    }

    /// <summary>Nur in Development: Migrationen anwenden und eine leere Datenbank mit Beispieldaten füllen.</summary>
    public static async Task PrepareDevelopmentDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var factory = services.GetRequiredService<IDbContextFactory<DockyardDbContext>>();
        await using var context = await factory.CreateDbContextAsync(cancellationToken);
        await context.Database.MigrateAsync(cancellationToken);
        await DevelopmentData.SeedIfEmptyAsync(context, cancellationToken);
    }
}
