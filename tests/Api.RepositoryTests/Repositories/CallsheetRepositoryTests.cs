using api.Repositories;
using Api.RepositoryTests.Infrastructure;
using Api.UnitTests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Api.RepositoryTests.Repositories;

public sealed class CallsheetRepositoryTests(PostgreSqlFixture fixture) : RepositoryTestBase(fixture)
{
    [Fact]
    public async Task Database_ConnectsToPostgreSql19()
    {
        await using var context = await CreateContextAsync();

        Assert.True(await context.Database.CanConnectAsync());
        Assert.StartsWith("19.", context.Database.GetDbConnection().ServerVersion);
    }

    [Fact]
    public async Task Database_AppliesAllApiMigrations()
    {
        await using var context = await CreateContextAsync();

        var applied = await context.Database.GetAppliedMigrationsAsync();

        Assert.NotEmpty(applied);
        Assert.Equal(context.Database.GetMigrations(), applied);
    }

    [Fact]
    public async Task SaveAsync_ReloadsCallsheetThroughFreshContext()
    {
        var callsheet = CallsheetSamples.CreateModel();
        await using var writer = await CreateContextAsync();
        var saved = await new CallsheetRepository(writer).SaveAsync(callsheet);

        await using var reader = await CreateContextAsync();
        var loaded = await new CallsheetRepository(reader).GetAsync(saved.Metadata.Guid);

        Assert.NotNull(loaded);
        Assert.Equal(saved.Metadata.Guid, loaded.Metadata.Guid);
        Assert.Equivalent(callsheet, loaded.Callsheet, strict: true);
    }

    [Fact]
    public async Task RollbackAsync_RemovesSavedRows()
    {
        Guid guid;
        await using (var writer = await CreateContextAsync())
        {
            var saved = await new CallsheetRepository(writer).SaveAsync(CallsheetSamples.CreateModel());
            guid = saved.Metadata.Guid;
            Assert.True(await writer.Callsheets.AnyAsync(row => row.Guid == guid));
        }

        await RollbackAsync();

        await using var reader = await CreateContextAsync();
        Assert.False(await reader.Callsheets.AnyAsync(row => row.Guid == guid));
    }
}
