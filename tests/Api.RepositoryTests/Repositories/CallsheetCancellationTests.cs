using api.Repositories;
using Api.RepositoryTests.Infrastructure;
using Api.UnitTests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Api.RepositoryTests.Repositories;

public sealed class CallsheetCancellationTests(PostgreSqlFixture fixture) : RepositoryTestBase(fixture)
{
    private static readonly CancellationToken Canceled = new(canceled: true);

    [Fact]
    public async Task GetAsync_PropagatesCancellationInsteadOfReportingMissing()
    {
        await using var context = await CreateContextAsync();
        var repository = new CallsheetRepository(context);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => repository.GetAsync(Guid.NewGuid(), Canceled));
    }

    [Fact]
    public async Task SaveAsync_CanceledRequestDoesNotInsert()
    {
        await using var writer = await CreateContextAsync();
        var repository = new CallsheetRepository(writer);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => repository.SaveAsync(CallsheetSamples.CreateModel(), Canceled));

        await using var reader = await CreateContextAsync();
        Assert.False(await reader.Callsheets.AnyAsync());
    }

    [Fact]
    public async Task UpdateAsync_CanceledRequestLeavesStoredRecordUnchanged()
    {
        await using var writer = await CreateContextAsync();
        var repository = new CallsheetRepository(writer);
        var saved = await repository.SaveAsync(CallsheetSamples.CreateModel());
        var replacement = CallsheetSamples.CreateModel(emptyLists: true);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => repository.UpdateAsync(saved.Metadata.Guid, replacement, Canceled));

        await using var reader = await CreateContextAsync();
        var loaded = await new CallsheetRepository(reader).GetAsync(saved.Metadata.Guid);
        Assert.NotNull(loaded);
        Assert.Equal(saved.Metadata.Version, loaded.Metadata.Version);
        Assert.Equivalent(saved.Callsheet, loaded.Callsheet, strict: true);
    }
}
