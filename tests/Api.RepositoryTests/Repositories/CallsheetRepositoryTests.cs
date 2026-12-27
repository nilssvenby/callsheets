using System.Text.Json;
using api.Models;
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

    [Fact]
    public async Task SaveAsync_InitializesIdentityVersionsAndUtcTimestamps()
    {
        await using var writer = await CreateContextAsync();
        var before = DateTimeOffset.UtcNow;
        var saved = await new CallsheetRepository(writer).SaveAsync(CallsheetSamples.CreateModel());
        var metadata = saved.Metadata;

        Assert.NotEqual(Guid.Empty, metadata.Guid);
        Assert.Equal(1, metadata.Version);
        Assert.Equal(1, metadata.SchemaVersion);
        Assert.Equal(TimeSpan.Zero, metadata.CreatedAtUtc.Offset);
        Assert.InRange(metadata.CreatedAtUtc, before, DateTimeOffset.UtcNow);
        Assert.True(metadata.CreatedAtUtc.EqualsExact(metadata.UpdatedAtUtc));

        await using var reader = await CreateContextAsync();
        var row = await reader.Callsheets.SingleAsync();
        Assert.Equal(metadata.Guid, row.Guid);
        Assert.Equal(metadata.Version, row.Version);
        Assert.Equal(metadata.SchemaVersion, row.SchemaVersion);
        Assert.Equal(PostgreSqlTimestamp(metadata.CreatedAtUtc), row.CreatedAtUtc);
        Assert.Equal(row.CreatedAtUtc, row.UpdatedAtUtc);
    }

    [Fact]
    public async Task SaveAsync_CreatesDistinctRecordsForIdenticalCallsheets()
    {
        await using var writer = await CreateContextAsync();
        var repository = new CallsheetRepository(writer);
        var callsheet = CallsheetSamples.CreateModel();

        var first = await repository.SaveAsync(callsheet);
        var second = await repository.SaveAsync(callsheet);

        Assert.NotEqual(first.Metadata.Guid, second.Metadata.Guid);
        await using var reader = await CreateContextAsync();
        var ids = await reader.Callsheets.Select(row => row.Guid).ToListAsync();
        Assert.Equal(new[] { first.Metadata.Guid, second.Metadata.Guid }.Order(), ids.Order());
    }

    [Fact]
    public async Task GetAsync_SelectsRequestedCallsheetAndItsStoredMetadata()
    {
        await SeedAsync("First");
        var target = await SeedAsync("Second");
        await using var reader = await CreateContextAsync();

        var loaded = await new CallsheetRepository(reader).GetAsync(target.Guid);

        Assert.NotNull(loaded);
        Assert.Equal("Second", loaded.Callsheet.ProductionInfo.Title);
        Assert.Equal(new CallsheetMetadata(target.Guid, target.CreatedAtUtc, target.UpdatedAtUtc,
            target.Version, target.SchemaVersion), loaded.Metadata);
    }

    [Fact]
    public async Task GetAsync_DoesNotTrackTheRetrievedRecord()
    {
        var row = await SeedAsync();
        await using var reader = await CreateContextAsync();

        var loaded = await new CallsheetRepository(reader).GetAsync(row.Guid);

        Assert.NotNull(loaded);
        Assert.Empty(reader.ChangeTracker.Entries<CallsheetRecord>());
    }

    [Fact]
    public async Task GetAsync_ReturnsNullForMissingGuidEvenWhenOtherRecordsExist()
    {
        await SeedAsync();
        await using var reader = await CreateContextAsync();

        var loaded = await new CallsheetRepository(reader).GetAsync(Guid.NewGuid());

        Assert.Null(loaded);
    }

    [Fact]
    public async Task UpdateAsync_ReplacesOnlyTheRequestedCallsheet()
    {
        var other = await SeedAsync("Other");
        var target = await SeedAsync("Original");
        var replacement = CallsheetSamples.CreateModel(emptyLists: true);
        replacement.Weather.Temperature = null;
        await using var writer = await CreateContextAsync();

        var updated = await new CallsheetRepository(writer).UpdateAsync(target.Guid, replacement);

        Assert.NotNull(updated);
        Assert.Equivalent(replacement, updated.Callsheet, strict: true);
        await using var reader = await CreateContextAsync();
        var loaded = await new CallsheetRepository(reader).GetAsync(target.Guid);
        Assert.NotNull(loaded);
        Assert.Equivalent(replacement, loaded.Callsheet, strict: true);
        Assert.Equivalent(other, await reader.Callsheets.SingleAsync(row => row.Guid == other.Guid), strict: true);
    }

    [Fact]
    public async Task UpdateAsync_AdvancesVersionAndTimestampAndPreservesOriginalMetadata()
    {
        var original = await SeedAsync();
        await using var writer = await CreateContextAsync();
        var before = DateTimeOffset.UtcNow;

        var updated = await new CallsheetRepository(writer).UpdateAsync(original.Guid, CallsheetSamples.CreateModel());

        Assert.NotNull(updated);
        var metadata = updated.Metadata;
        Assert.Equal(original.Guid, metadata.Guid);
        Assert.Equal(original.CreatedAtUtc, metadata.CreatedAtUtc);
        Assert.Equal(original.SchemaVersion, metadata.SchemaVersion);
        Assert.Equal(original.Version + 1, metadata.Version);
        Assert.Equal(TimeSpan.Zero, metadata.UpdatedAtUtc.Offset);
        Assert.True(metadata.UpdatedAtUtc > original.UpdatedAtUtc);
        Assert.InRange(metadata.UpdatedAtUtc, before, DateTimeOffset.UtcNow);

        await using var reader = await CreateContextAsync();
        var row = await reader.Callsheets.SingleAsync();
        Assert.Equal(original.Id, row.Id);
        Assert.Equal(metadata.Guid, row.Guid);
        Assert.Equal(metadata.CreatedAtUtc, row.CreatedAtUtc);
        Assert.Equal(metadata.SchemaVersion, row.SchemaVersion);
        Assert.Equal(metadata.Version, row.Version);
        Assert.Equal(PostgreSqlTimestamp(metadata.UpdatedAtUtc), row.UpdatedAtUtc);
    }

    [Fact]
    public async Task UpdateAsync_IncrementsThePersistedVersionOncePerUpdate()
    {
        var original = await SeedAsync();
        for (var i = 1; i <= 3; i++)
        {
            await using var writer = await CreateContextAsync();
            var updated = await new CallsheetRepository(writer).UpdateAsync(original.Guid, CallsheetSamples.CreateModel());

            Assert.NotNull(updated);
            Assert.Equal(original.Version + i, updated.Metadata.Version);
            await using var reader = await CreateContextAsync();
            Assert.Equal(original.Version + i, await reader.Callsheets.Select(row => row.Version).SingleAsync());
        }
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNullWithoutInsertingOrModifyingOtherRowsForMissingGuid()
    {
        var original = await SeedAsync();
        await using var writer = await CreateContextAsync();

        var updated = await new CallsheetRepository(writer).UpdateAsync(Guid.NewGuid(), CallsheetSamples.CreateModel());

        Assert.Null(updated);
        await using var reader = await CreateContextAsync();
        Assert.Equivalent(original, await reader.Callsheets.SingleAsync(), strict: true);
    }

    private async Task<CallsheetRecord> SeedAsync(string title = "Original")
    {
        var callsheet = CallsheetSamples.CreateModel();
        callsheet.ProductionInfo.Title = title;
        var row = new CallsheetRecord
        {
            Guid = Guid.NewGuid(),
            CallsheetJson = JsonSerializer.Serialize(callsheet),
            CreatedAtUtc = new(2020, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAtUtc = new(2020, 1, 2, 0, 0, 0, TimeSpan.Zero),
            Version = 7,
            SchemaVersion = 2
        };
        await using var context = await CreateContextAsync();
        context.Callsheets.Add(row);
        await context.SaveChangesAsync();
        // Reload the JSONB representation for exact comparisons of untouched rows.
        await context.Entry(row).ReloadAsync();
        return row;
    }

    // PostgreSQL persists timestamps at microsecond precision.
    private static DateTimeOffset PostgreSqlTimestamp(DateTimeOffset value) =>
        value.AddTicks(-(value.Ticks % TimeSpan.TicksPerMicrosecond));
}
