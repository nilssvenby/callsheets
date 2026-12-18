using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace api.Contexts;

public class CallsheetContextFactory
    : IDesignTimeDbContextFactory<CallsheetContext>
{
    public CallsheetContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<CallsheetContextFactory>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("Migrations")
            ?? throw new InvalidOperationException(
                "Migration connection string not configured.");

        var options = new DbContextOptionsBuilder<CallsheetContext>()
            .UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable(
                    "__EFMigrationsHistory",
                    "callsheets"))
            .Options;

        return new CallsheetContext(options);
    }
}
