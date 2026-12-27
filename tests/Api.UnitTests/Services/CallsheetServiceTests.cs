using api.Models;
using api.Repositories;
using api.Services;
using Api.UnitTests.Fixtures;
using NSubstitute;
using Xunit;

namespace Api.UnitTests.Services;

public class CallsheetServiceTests
{
    private readonly ICallsheetRepository _repository = Substitute.For<ICallsheetRepository>();
    private readonly CallsheetService _service;

    public CallsheetServiceTests()
    {
        _service = new CallsheetService(_repository);
    }

    [Fact]
    public async Task GetAsync_ReturnsTheRequestedCallsheetWithMetadata()
    {
        using var cts = new CancellationTokenSource();
        var stored = CallsheetSamples.CreateWithMetadata();
        var guid = stored.Metadata.Guid;
        _repository.GetAsync(guid, cts.Token).Returns(stored);

        var result = await _service.GetAsync(guid, cts.Token);

        await _repository.Received(1).GetAsync(guid, cts.Token);
        Assert.Equivalent(CallsheetSamples.CreateResponse(), result, strict: true);
    }

    [Fact]
    public async Task GetAsync_ReturnsNullWhenMissing()
    {
        var guid = Guid.NewGuid();
        _repository.GetAsync(guid).Returns((CallsheetWithMetadata?)null);

        var result = await _service.GetAsync(guid);

        Assert.Null(result);
        await _repository.Received(1).GetAsync(guid);
    }

    [Fact]
    public async Task CreateAsync_SavesMappedRequestOnceAndReturnsStoredCallsheet()
    {
        using var cts = new CancellationTokenSource();
        var request = CallsheetSamples.CreateDto();
        var stored = CallsheetSamples.CreateWithMetadata(emptyLists: true);
        Callsheet? saved = null;
        _repository.SaveAsync(Arg.Do<Callsheet>(model => saved = model), cts.Token).Returns(stored);

        var result = await _service.CreateAsync(request, cts.Token);

        await _repository.Received(1).SaveAsync(Arg.Any<Callsheet>(), cts.Token);
        Assert.Equivalent(CallsheetSamples.CreateModel(), saved, strict: true);
        Assert.Equivalent(CallsheetSamples.CreateResponse(emptyLists: true), result, strict: true);
    }

    [Fact]
    public async Task UpdateAsync_SendsMappedReplacementAndReturnsStoredCallsheet()
    {
        using var cts = new CancellationTokenSource();
        var request = CallsheetSamples.CreateDto();
        var stored = CallsheetSamples.CreateWithMetadata(emptyLists: true);
        var guid = stored.Metadata.Guid;
        Callsheet? replacement = null;
        _repository.UpdateAsync(guid, Arg.Do<Callsheet>(model => replacement = model), cts.Token)
            .Returns(stored);

        var result = await _service.UpdateAsync(guid, request, cts.Token);

        await _repository.Received(1).UpdateAsync(guid, Arg.Any<Callsheet>(), cts.Token);
        Assert.Equivalent(CallsheetSamples.CreateModel(), replacement, strict: true);
        Assert.Equivalent(CallsheetSamples.CreateResponse(emptyLists: true), result, strict: true);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNullWithoutInsertingWhenMissing()
    {
        var guid = Guid.NewGuid();
        _repository.UpdateAsync(guid, Arg.Any<Callsheet>()).Returns((CallsheetWithMetadata?)null);

        var result = await _service.UpdateAsync(guid, CallsheetSamples.CreateDto());

        Assert.Null(result);
        await _repository.Received(1).UpdateAsync(guid, Arg.Any<Callsheet>());
        await _repository.DidNotReceive().SaveAsync(Arg.Any<Callsheet>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetAsync_PropagatesRepositoryFailure()
    {
        var guid = Guid.NewGuid();
        var failure = new TimeoutException();
        _repository.GetAsync(guid).Returns(Task.FromException<CallsheetWithMetadata?>(failure));

        var error = await Assert.ThrowsAsync<TimeoutException>(() => _service.GetAsync(guid));

        Assert.Same(failure, error);
    }

    [Fact]
    public async Task CreateAsync_PropagatesRepositoryFailure()
    {
        var failure = new TimeoutException();
        _repository.SaveAsync(Arg.Any<Callsheet>())
            .Returns(Task.FromException<CallsheetWithMetadata>(failure));

        var error = await Assert.ThrowsAsync<TimeoutException>(
            () => _service.CreateAsync(CallsheetSamples.CreateDto()));

        Assert.Same(failure, error);
    }

    [Fact]
    public async Task UpdateAsync_PropagatesRepositoryFailure()
    {
        var guid = Guid.NewGuid();
        var failure = new TimeoutException();
        _repository.UpdateAsync(guid, Arg.Any<Callsheet>())
            .Returns(Task.FromException<CallsheetWithMetadata?>(failure));

        var error = await Assert.ThrowsAsync<TimeoutException>(
            () => _service.UpdateAsync(guid, CallsheetSamples.CreateDto()));

        Assert.Same(failure, error);
    }

    [Fact]
    public async Task GetAsync_PropagatesRepositoryCancellation()
    {
        var guid = Guid.NewGuid();
        var token = new CancellationToken(canceled: true);
        _repository.GetAsync(guid, token).Returns(Task.FromCanceled<CallsheetWithMetadata?>(token));

        var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => _service.GetAsync(guid, token));

        Assert.Equal(token, error.CancellationToken);
    }

    [Fact]
    public async Task CreateAsync_PropagatesRepositoryCancellation()
    {
        var token = new CancellationToken(canceled: true);
        _repository.SaveAsync(Arg.Any<Callsheet>(), token)
            .Returns(Task.FromCanceled<CallsheetWithMetadata>(token));

        var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => _service.CreateAsync(CallsheetSamples.CreateDto(), token));

        Assert.Equal(token, error.CancellationToken);
    }

    [Fact]
    public async Task UpdateAsync_PropagatesRepositoryCancellation()
    {
        var guid = Guid.NewGuid();
        var token = new CancellationToken(canceled: true);
        _repository.UpdateAsync(guid, Arg.Any<Callsheet>(), token)
            .Returns(Task.FromCanceled<CallsheetWithMetadata?>(token));

        var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => _service.UpdateAsync(guid, CallsheetSamples.CreateDto(), token));

        Assert.Equal(token, error.CancellationToken);
    }
}
