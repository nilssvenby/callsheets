using api.Contexts;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace Api.RepositoryTests.Infrastructure;

[Collection(nameof(PostgreSqlFixture))]
public abstract class RepositoryTestBase(PostgreSqlFixture fixture) : IAsyncLifetime
{
    private readonly NpgsqlConnection _connection = fixture.CreateConnection();
    private NpgsqlTransaction? _transaction;

    public Task InitializeAsync() => _connection.OpenAsync();

    protected async Task<CallsheetContext> CreateContextAsync()
    {
        // Share uncommitted changes across contexts. After a rollback, start a new transaction.
        _transaction ??= await _connection.BeginTransactionAsync();
        var context = PostgreSqlFixture.CreateContext(_connection);
        await context.Database.UseTransactionAsync(_transaction);
        return context;
    }

    protected async Task RollbackAsync()
    {
        if (_transaction is null)
            return;

        await using var transaction = _transaction;
        _transaction = null;
        await transaction.RollbackAsync();
    }

    public async Task DisposeAsync()
    {
        await using var connection = _connection;
        await RollbackAsync();
    }
}
