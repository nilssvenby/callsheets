using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using api.Dtos;
using Api.HttpTests.Infrastructure;
using Api.UnitTests.Fixtures;
using NSubstitute;
using Xunit;

namespace Api.HttpTests.Endpoints;

public sealed class CallsheetHttpTests : IDisposable
{
    private readonly CallsheetApiFactory _factory = new();
    private readonly HttpClient _client;

    public CallsheetHttpTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    public async Task Get_ReturnsCallsheetInWireFormat()
    {
        var expected = CallsheetSamples.CreateResponse();
        var guid = expected.Metadata.Guid;
        _factory.Service.GetAsync(guid, Arg.Any<CancellationToken>()).Returns(expected);

        using var response = await _client.GetAsync($"/callsheets/{guid}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var metadata = body.GetProperty("metadata");
        Assert.Equal(guid, metadata.GetProperty("guid").GetGuid());
        Assert.Equal(expected.Metadata.CreatedAtUtc, metadata.GetProperty("createdAtUtc").GetDateTimeOffset());
        Assert.Equal(expected.Metadata.UpdatedAtUtc, metadata.GetProperty("updatedAtUtc").GetDateTimeOffset());
        Assert.Equal(expected.Metadata.Version, metadata.GetProperty("version").GetInt32());
        Assert.Equal(expected.Metadata.SchemaVersion, metadata.GetProperty("schemaVersion").GetInt32());

        var callsheet = body.GetProperty("callsheet");
        var day = callsheet.GetProperty("shootingDay");
        Assert.Equal("2026-05-03", day.GetProperty("date").GetString());
        Assert.Equal("07:00:00", day.GetProperty("workDayStart").GetString());
        Assert.Equal("10:30:00", day.GetProperty("workDayDuration").GetString());
        var scene = callsheet.GetProperty("castCalls")[0].GetProperty("scenes")[0];
        Assert.Equal("01:30:00", scene.GetProperty("estimatedTime").GetString());
        Assert.Equal("B", scene.GetProperty("castIds")[1].GetString());
    }

    [Fact]
    public async Task Post_BindsRequestAndReturnsFollowableLocation()
    {
        var request = CallsheetSamples.CreateDto();
        var created = CallsheetSamples.CreateResponse();
        var guid = created.Metadata.Guid;
        CallsheetDto? received = null;
        _factory.Service.CreateAsync(Arg.Do<CallsheetDto>(dto => received = dto), Arg.Any<CancellationToken>())
            .Returns(created);
        _factory.Service.GetAsync(guid, Arg.Any<CancellationToken>()).Returns(created);

        using var response = await _client.PostAsJsonAsync("/callsheets", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equivalent(request, received, strict: true);
        Assert.Equivalent(created, await response.Content.ReadFromJsonAsync<CallsheetResponseDto>(), strict: true);
        Assert.Equal($"/callsheets/{guid}", response.Headers.Location?.OriginalString);

        using var followUp = await _client.GetAsync(response.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, followUp.StatusCode);
        Assert.Equivalent(created, await followUp.Content.ReadFromJsonAsync<CallsheetResponseDto>(), strict: true);
    }

    [Fact]
    public async Task Put_BindsGuidAndPreservesMissingFieldsZeroAndMidnight()
    {
        const string json = """
            {
              "productionInfo": {},
              "shootingDay": { "workDayStart": "00:00:00" },
              "location": {},
              "weather": { "temperature": 0 },
              "scenes": [{ "castIds": [] }],
              "castCalls": [{ "scenes": [] }],
              "contacts": []
            }
            """;
        var expected = new CallsheetDto(new(), new(WorkDayStart: TimeOnly.MinValue), new(),
            new(Temperature: 0), [new([])], [new([])], []);
        var updated = CallsheetSamples.CreateResponse() with { Callsheet = expected };
        var guid = updated.Metadata.Guid;
        CallsheetDto? received = null;
        _factory.Service.UpdateAsync(guid, Arg.Do<CallsheetDto>(dto => received = dto), Arg.Any<CancellationToken>())
            .Returns(updated);

        using var response = await _client.PutAsync($"/callsheets/{guid}", JsonBody(json));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equivalent(expected, received, strict: true);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var callsheet = body.GetProperty("callsheet");
        Assert.Equal(JsonValueKind.Null, callsheet.GetProperty("productionInfo").GetProperty("title").ValueKind);
        Assert.Equal("00:00:00", callsheet.GetProperty("shootingDay").GetProperty("workDayStart").GetString());
        Assert.Equal(0, callsheet.GetProperty("weather").GetProperty("temperature").GetDouble());
        Assert.Equal(guid, body.GetProperty("metadata").GetProperty("guid").GetGuid());
    }

    [Fact]
    public async Task Get_ReturnsNotFoundForUnknownGuid()
    {
        var guid = Guid.NewGuid();
        _factory.Service.GetAsync(guid, Arg.Any<CancellationToken>()).Returns((CallsheetResponseDto?)null);

        using var response = await _client.GetAsync($"/callsheets/{guid}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await _factory.Service.Received(1).GetAsync(guid, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Put_ReturnsNotFoundForUnknownGuid()
    {
        var guid = Guid.NewGuid();
        _factory.Service.UpdateAsync(guid, Arg.Any<CallsheetDto>(), Arg.Any<CancellationToken>())
            .Returns((CallsheetResponseDto?)null);

        using var response = await _client.PutAsJsonAsync($"/callsheets/{guid}", CallsheetSamples.CreateDto());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await _factory.Service.Received(1).UpdateAsync(guid, Arg.Any<CallsheetDto>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("GET", "/callsheets/invalid", HttpStatusCode.BadRequest)]
    [InlineData("PUT", "/callsheets/invalid", HttpStatusCode.BadRequest)]
    [InlineData("DELETE", "/callsheets", HttpStatusCode.MethodNotAllowed)]
    [InlineData("GET", "/unknown", HttpStatusCode.NotFound)]
    public async Task Routing_RejectsInvalidRequests(string method, string uri, HttpStatusCode expected)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), uri);
        if (request.Method == HttpMethod.Put)
            request.Content = JsonContent.Create(CallsheetSamples.CreateDto());

        using var response = await _client.SendAsync(request);

        Assert.Equal(expected, response.StatusCode);
        Assert.Empty(_factory.Service.ReceivedCalls());
    }

    private const string EmptyCallsheet = """
        {
          "productionInfo": {}, "shootingDay": {}, "location": {}, "weather": {},
          "scenes": [], "castCalls": [], "contacts": []
        }
        """;

    [Fact]
    public async Task Post_AcceptsEmptySectionsAndCollections()
    {
        CallsheetDto? received = null;
        _factory.Service.CreateAsync(Arg.Do<CallsheetDto>(dto => received = dto), Arg.Any<CancellationToken>())
            .Returns(CallsheetSamples.CreateResponse(emptyLists: true));

        using var response = await _client.PostAsync("/callsheets", JsonBody(EmptyCallsheet));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equivalent(new CallsheetDto(new(), new(), new(), new(), [], [], []), received, strict: true);
    }

    [Theory]
    [InlineData(null, HttpStatusCode.BadRequest)]
    [InlineData("{", HttpStatusCode.BadRequest)]
    [InlineData("{}", HttpStatusCode.BadRequest)]
    [InlineData("null", HttpStatusCode.BadRequest)]
    [InlineData(EmptyCallsheet, HttpStatusCode.UnsupportedMediaType, "text/plain")]
    public async Task Post_RejectsInvalidBodies(string? body, HttpStatusCode expected, string mediaType = "application/json")
    {
        using var content = body is null ? null : new StringContent(body, Encoding.UTF8, mediaType);

        using var response = await _client.PostAsync("/callsheets", content);

        Assert.Equal(expected, response.StatusCode);
        Assert.Empty(_factory.Service.ReceivedCalls());
    }

    [Theory]
    [InlineData("productionInfo", null)]
    [InlineData("weather", null)]
    [InlineData("scenes", null)]
    [InlineData("contacts", null)]
    [InlineData("location", "null")]
    [InlineData("shootingDay", "null")]
    [InlineData("castCalls", "null")]
    [InlineData("scenes", "null")]
    [InlineData("shootingDay", """{"date":"2026-02-30"}""")]
    [InlineData("shootingDay", """{"workDayStart":"25:00:00"}""")]
    [InlineData("shootingDay", """{"workDayDuration":"invalid"}""")]
    [InlineData("scenes", "[{}]")]
    [InlineData("castCalls", "[{}]")]
    [InlineData("contacts", "[null]")]
    [InlineData("castCalls", """[{"scenes":[{"castIds":[" "]}]}]""")]
    public async Task Put_RejectsInvalidFields(string field, string? replacement)
    {
        var request = JsonNode.Parse(EmptyCallsheet)!.AsObject();
        if (replacement is null)
            request.Remove(field);
        else
            request[field] = JsonNode.Parse(replacement);

        using var response = await _client.PutAsync($"/callsheets/{Guid.NewGuid()}", JsonBody(request.ToJsonString()));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(_factory.Service.ReceivedCalls());
    }

    private static StringContent JsonBody(string json) => new(json, Encoding.UTF8, "application/json");
}
