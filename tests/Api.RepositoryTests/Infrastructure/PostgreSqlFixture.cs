using api.Contexts;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Testcontainers.PostgreSql;
using Xunit;

namespace Api.RepositoryTests.Infrastructure;

[CollectionDefinition(nameof(PostgreSqlFixture))]
public sealed class PostgreSqlCollection : ICollectionFixture<PostgreSqlFixture> { }

public sealed class PostgreSqlFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:19-alpine")
        .WithDatabase("callsheets_test")
        .WithPassword(Guid.NewGuid().ToString("N"))
        .Build();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        await using var connection = CreateConnection();
        await using var context = CreateContext(connection);
        await context.Database.MigrateAsync();
    }

    internal NpgsqlConnection CreateConnection() => new(_container.GetConnectionString());

    internal static CallsheetContext CreateContext(NpgsqlConnection connection)
    {
        var options = new DbContextOptionsBuilder<CallsheetContext>()
            .UseNpgsql(connection, npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "callsheets"))
            .Options;

        return new CallsheetContext(options);
    }

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();
}
