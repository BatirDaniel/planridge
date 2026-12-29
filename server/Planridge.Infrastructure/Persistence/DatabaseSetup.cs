using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Planridge.Infrastructure.Persistence;

/// <summary>
/// Picks the database from the <c>Database:Provider</c> setting. SQL Server is the production database and
/// owns the migrations. SQLite exists so the app runs and tests without installing a server; its schema is
/// created from the model, so delete the file after a model change.
/// </summary>
public static class DatabaseSetup
{
    public static IServiceCollection AddPlanridgeDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var provider = configuration["Database:Provider"] ?? "SqlServer";
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        return services.AddDbContext<AppDbContext>(options =>
        {
            if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase)) options.UseSqlite(connectionString);
            else if (provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase)) options.UseSqlServer(connectionString);
            else throw new InvalidOperationException($"Unknown Database:Provider '{provider}'. Use SqlServer or Sqlite.");
        });
    }

    public static async Task PrepareAsync(AppDbContext db)
    {
        if (db.Database.IsSqlite()) await db.Database.EnsureCreatedAsync();
        else await db.Database.MigrateAsync();
    }
}
