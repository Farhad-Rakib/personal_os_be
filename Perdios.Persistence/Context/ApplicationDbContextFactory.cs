using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Perdios.Persistence.Context;

public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var provider = "postgres".ToLowerInvariant();

        const string postgresConnection = "Host=localhost;Port=5432;Database=PerdiosDb;Username=postgres;Password=postgres";

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        if (provider == "postgres")
        {
            optionsBuilder.UseNpgsql(postgresConnection);
        }
        else
        {
            throw new InvalidOperationException($"Unsupported database provider '{provider}'. Supported values: postgres, sqlserver.");
        }

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
