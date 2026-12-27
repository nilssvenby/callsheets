using api.Dtos;
using api.Endpoints;
using api.Services;
using Api.UnitTests.Fixtures;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NSubstitute;
using Xunit;

namespace Api.UnitTests.Endpoints;

public class CallsheetEndpointsTests
{
    private readonly ICallsheetService _service = Substitute.For<ICallsheetService>();

    [Fact]
    public async Task GetCallsheet_ReturnsOkWithServiceResponse()
    {
        using var cts = new CancellationTokenSource();
        var response = CallsheetSamples.CreateResponse();
        var guid = response.Metadata.Guid;
        _service.GetAsync(guid, cts.Token).Returns(response);

        var result = await CallsheetEndpoints.GetCallsheet(guid, _service, cts.Token);

        var ok = Assert.IsType<Ok<CallsheetResponseDto>>(result);
        Assert.Equal(StatusCodes.Status200OK, ok.StatusCode);
        Assert.Same(response, ok.Value);
        await _service.Received(1).GetAsync(guid, cts.Token);
    }

    [Fact]
    public async Task GetCallsheet_ReturnsNotFoundWhenMissing()
    {
        var guid = Guid.NewGuid();
        _service.GetAsync(guid).Returns((CallsheetResponseDto?)null);

        var result = await CallsheetEndpoints.GetCallsheet(guid, _service, CancellationToken.None);

        Assert.Equal(StatusCodes.Status404NotFound, Assert.IsType<NotFound>(result).StatusCode);
        await _service.Received(1).GetAsync(guid);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CreateCallsheet_ReturnsCreatedWithServiceResponseAndLocation(bool emptyLists)
    {
        using var cts = new CancellationTokenSource();
        var request = CallsheetSamples.CreateDto(emptyLists);
        var response = CallsheetSamples.CreateResponse(emptyLists);
        _service.CreateAsync(request, cts.Token).Returns(response);

        var result = await CallsheetEndpoints.CreateCallsheet(request, _service, cts.Token);

        var created = Assert.IsType<Created<CallsheetResponseDto>>(result);
        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);
        Assert.Equal($"/callsheets/{response.Metadata.Guid}", created.Location);
        Assert.Same(response, created.Value);
        await _service.Received(1).CreateAsync(request, cts.Token);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UpdateCallsheet_ReturnsOkWithServiceResponse(bool emptyLists)
    {
        using var cts = new CancellationTokenSource();
        var request = CallsheetSamples.CreateDto(emptyLists);
        var response = CallsheetSamples.CreateResponse(emptyLists);
        var guid = response.Metadata.Guid;
        _service.UpdateAsync(guid, request, cts.Token).Returns(response);

        var result = await CallsheetEndpoints.UpdateCallsheet(guid, request, _service, cts.Token);

        var ok = Assert.IsType<Ok<CallsheetResponseDto>>(result);
        Assert.Equal(StatusCodes.Status200OK, ok.StatusCode);
        Assert.Same(response, ok.Value);
        await _service.Received(1).UpdateAsync(guid, request, cts.Token);
    }

    [Fact]
    public async Task UpdateCallsheet_ReturnsNotFoundWhenMissing()
    {
        var guid = Guid.NewGuid();
        var request = CallsheetSamples.CreateDto();
        _service.UpdateAsync(guid, request).Returns((CallsheetResponseDto?)null);

        var result = await CallsheetEndpoints.UpdateCallsheet(guid, request, _service, CancellationToken.None);

        Assert.Equal(StatusCodes.Status404NotFound, Assert.IsType<NotFound>(result).StatusCode);
        await _service.Received(1).UpdateAsync(guid, request);
    }

    [Theory]
    [MemberData(nameof(InvalidItems))]
    public async Task CreateCallsheet_RejectsInvalidItemsBeforeCallingService(InvalidItem item)
    {
        var request = CreateInvalidRequest(item);

        var result = await CallsheetEndpoints.CreateCallsheet(request, _service, CancellationToken.None);

        Assert.Equal(StatusCodes.Status400BadRequest, Assert.IsType<BadRequest>(result).StatusCode);
        Assert.Empty(_service.ReceivedCalls());
    }

    [Theory]
    [MemberData(nameof(InvalidItems))]
    public async Task UpdateCallsheet_RejectsInvalidItemsBeforeCallingService(InvalidItem item)
    {
        var request = CreateInvalidRequest(item);

        var result = await CallsheetEndpoints.UpdateCallsheet(Guid.NewGuid(), request, _service, CancellationToken.None);

        Assert.Equal(StatusCodes.Status400BadRequest, Assert.IsType<BadRequest>(result).StatusCode);
        Assert.Empty(_service.ReceivedCalls());
    }

    public enum InvalidItem
    {
        NullScene, NullCastCall, NullNestedScene, NullContact,
        NullCastId, EmptyCastId, WhitespaceCastId,
        NullNestedCastId, EmptyNestedCastId, WhitespaceNestedCastId
    }

    public static TheoryData<InvalidItem> InvalidItems => new(Enum.GetValues<InvalidItem>());

    private static CallsheetDto CreateInvalidRequest(InvalidItem item)
    {
        var request = CallsheetSamples.CreateDto();
        var scene = request.Scenes[0];
        var call = request.CastCalls[0];

        // JSON arrays can contain null elements even when the element type is non-nullable.
        switch (item)
        {
            case InvalidItem.NullScene: request.Scenes.Add(null!); break;
            case InvalidItem.NullCastCall: request.CastCalls.Add(null!); break;
            case InvalidItem.NullNestedScene: call.Scenes.Add(null!); break;
            case InvalidItem.NullContact: request.Contacts.Add(null!); break;
            case InvalidItem.NullCastId: scene.CastIds.Add(null!); break;
            case InvalidItem.EmptyCastId: scene.CastIds.Add(""); break;
            case InvalidItem.WhitespaceCastId: scene.CastIds.Add(" \t"); break;
            case InvalidItem.NullNestedCastId: call.Scenes[0].CastIds.Add(null!); break;
            case InvalidItem.EmptyNestedCastId: call.Scenes[0].CastIds.Add(""); break;
            case InvalidItem.WhitespaceNestedCastId: call.Scenes[0].CastIds.Add(" \t"); break;
        }

        return request;
    }
}
