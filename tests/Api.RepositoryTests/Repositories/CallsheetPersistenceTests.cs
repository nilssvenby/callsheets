using System.Text.Json;
using api.Models;
using api.Repositories;
using Api.RepositoryTests.Infrastructure;
using Api.UnitTests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace Api.RepositoryTests.Repositories;

public sealed class CallsheetPersistenceTests(PostgreSqlFixture fixture) : RepositoryTestBase(fixture)
{
    [Fact]
    public async Task SaveAsync_StoresQueryableJsonbForSchemaVersionOne()
    {
        var callsheet = CallsheetSamples.CreateModel();
        callsheet.ProductionInfo.Title = "Daylight";
        await using var writer = await CreateContextAsync();
        var saved = await new CallsheetRepository(writer).SaveAsync(callsheet);

        // Check the stored shape independently of the repository's deserializer.
        await using var reader = await CreateContextAsync();
        const string expected = """{"ProductionInfo":{"Title":"Daylight"},"Scenes":[{"SceneNumber":12}]}""";
        Assert.True(await reader.Callsheets.AnyAsync(row =>
            row.Guid == saved.Metadata.Guid && row.SchemaVersion == 1 &&
            EF.Functions.JsonContains(row.CallsheetJson, expected)));
    }

    [Fact]
    public async Task SaveAsync_PreservesOrderOfCollectionsAndNestedScenes()
    {
        var callsheet = CallsheetSamples.CreateModel();
        callsheet.CastCalls.Reverse();
        callsheet.Contacts.Reverse();
        callsheet.CastCalls[1].Scenes[0].CastIds.Reverse();

        var loaded = await SaveAndReloadAsync(callsheet);

        Assert.Equal(new int?[] { 12, 5 }, loaded.Scenes.Select(scene => scene.SceneNumber));
        Assert.Equal(new[] { "A", "B" }, loaded.Scenes[0].CastIds);
        Assert.Equal(new[] { "B", "A" }, loaded.CastCalls.Select(call => call.CastId));
        Assert.Equal(new[] { "Sam Cruz", "Alex Green" }, loaded.Contacts.Select(contact => contact.Name));
        var nested = loaded.CastCalls[1].Scenes;
        Assert.Equal(new int?[] { 12, 5 }, nested.Select(scene => scene.SceneNumber));
        Assert.Equal(new[] { "B", "A" }, nested[0].CastIds);
    }

    [Fact]
    public async Task SaveAsync_PreservesEmptySectionsAndCollections()
    {
        var empty = new Callsheet
        {
            ProductionInfo = new(), ShootingDay = new(), Location = new(), Weather = new(),
            Scenes = [], CastCalls = [], Contacts = []
        };

        var loaded = await SaveAndReloadAsync(empty);

        Assert.Equivalent(empty, loaded, strict: true);
    }

    [Fact]
    public async Task SaveAsync_DistinguishesZeroAndMidnightFromMissingValues()
    {
        var partial = CallsheetSamples.CreateModel(emptyLists: true);
        partial.ShootingDay = new() { WorkDayStart = TimeOnly.MinValue };
        partial.Weather = new() { Temperature = 0 };
        partial.Scenes.Add(new Scene { ScriptPages = 0 });
        partial.CastCalls.Add(new CastCall { CharacterName = "Lead" });

        var loaded = await SaveAndReloadAsync(partial);

        Assert.Equivalent(partial, loaded, strict: true);
    }

    [Fact]
    public async Task SaveAsync_PreservesDatesTimesAndFractionalDurations()
    {
        var callsheet = CallsheetSamples.CreateModel();
        var date = new DateOnly(2028, 2, 29);
        var time = TimeOnly.MaxValue;
        var duration = TimeSpan.FromMinutes(90) + TimeSpan.FromTicks(1234567);
        callsheet.ShootingDay.Date = date;
        callsheet.CastCalls[0].Pickup = time;
        callsheet.Scenes[0].EstimatedTime = duration;

        var loaded = await SaveAndReloadAsync(callsheet);

        Assert.Equal(date, loaded.ShootingDay.Date);
        Assert.Equal(time, loaded.CastCalls[0].Pickup);
        Assert.Equal(duration, loaded.Scenes[0].EstimatedTime);
    }

    [Fact]
    public async Task SaveAsync_PreservesUnicodeAndJsonEscapes()
    {
        const string text = "Göteborg 🎬 — \"夜\"\nTake 2 \\ Platform";
        var callsheet = CallsheetSamples.CreateModel();
        callsheet.Scenes[0].Synopsis = text;

        var loaded = await SaveAndReloadAsync(callsheet);

        Assert.Equal(text, loaded.Scenes[0].Synopsis);
    }

    [Fact]
    public async Task Database_RejectsDuplicateCallsheetGuid()
    {
        var guid = Guid.NewGuid();
        await InsertJsonAsync(guid, "{}");
        await using var context = await CreateContextAsync();
        context.Callsheets.Add(new CallsheetRecord { Guid = guid });

        var failure = await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());

        var postgres = Assert.IsType<PostgresException>(failure.InnerException);
        Assert.Equal(PostgresErrorCodes.UniqueViolation, postgres.SqlState);
    }

    [Fact]
    public async Task GetAsync_ReturnsNullForStoredJsonNull()
    {
        var guid = Guid.NewGuid();
        await InsertJsonAsync(guid, "null");
        await using var context = await CreateContextAsync();

        var result = await new CallsheetRepository(context).GetAsync(guid);

        Assert.Null(result);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("{}")]
    public async Task GetAsync_ThrowsForIncompatibleJson(string json)
    {
        var guid = Guid.NewGuid();
        await InsertJsonAsync(guid, json);
        await using var context = await CreateContextAsync();

        await Assert.ThrowsAsync<JsonException>(() => new CallsheetRepository(context).GetAsync(guid));
    }

    private async Task<Callsheet> SaveAndReloadAsync(Callsheet callsheet)
    {
        await using var writer = await CreateContextAsync();
        var saved = await new CallsheetRepository(writer).SaveAsync(callsheet);
        await using var reader = await CreateContextAsync();
        var loaded = await new CallsheetRepository(reader).GetAsync(saved.Metadata.Guid);
        Assert.NotNull(loaded);
        return loaded.Callsheet;
    }

    private async Task InsertJsonAsync(Guid guid, string json)
    {
        await using var context = await CreateContextAsync();
        context.Callsheets.Add(new CallsheetRecord { Guid = guid, CallsheetJson = json });
        await context.SaveChangesAsync();
    }
}
