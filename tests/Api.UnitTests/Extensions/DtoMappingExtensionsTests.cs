using api.Dtos;
using api.Extensions;
using api.Models;
using Api.UnitTests.Fixtures;
using Xunit;

namespace Api.UnitTests.Extensions;

public class DtoMappingExtensionsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ToModel_MapsAllCallsheetFieldsInOrder(bool emptyLists)
    {
        var expected = CallsheetSamples.CreateModel(emptyLists);

        var actual = CallsheetSamples.CreateDto(emptyLists).ToModel();

        Assert.Equivalent(expected, actual, strict: true);
        // Equivalent compares collection contents without regard to order.
        Assert.Equal(expected.Contacts.Select(c => c.Name), actual.Contacts.Select(c => c.Name));
        Assert.Equal(expected.CastCalls.Select(c => c.CastId), actual.CastCalls.Select(c => c.CastId));
        AssertSceneOrder(expected.Scenes, actual.Scenes);
        foreach (var (expectedCall, actualCall) in expected.CastCalls.Zip(actual.CastCalls))
        {
            AssertSceneOrder(expectedCall.Scenes, actualCall.Scenes);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ToDto_MapsAllCallsheetFieldsInOrder(bool emptyLists)
    {
        var expected = CallsheetSamples.CreateDto(emptyLists);

        var actual = CallsheetSamples.CreateModel(emptyLists).ToDto();

        AssertCallsheetDto(expected, actual);
    }

    [Fact]
    public void ToResponseDto_IncludesCallsheetAndAllMetadata()
    {
        var expected = CallsheetSamples.CreateResponse();

        var actual = CallsheetSamples.CreateWithMetadata().ToResponseDto();

        Assert.Equal(expected.Metadata, actual.Metadata);
        AssertCallsheetDto(expected.Callsheet, actual.Callsheet);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData(" \t\n", null)]
    [InlineData(" Last Train ", " Last Train ")]
    public void ToModel_NormalizesOnlyBlankText(string? input, string? expected)
    {
        var production = new ProductionInfoDto(input).ToModel();
        var location = new LocationDto(input, input).ToModel();
        var weather = new WeatherDto(input).ToModel();
        var contact = new ContactDto(input, input, input).ToModel();
        var scene = new SceneDto([], Set: input, Synopsis: input, IntExt: input, DayNight: input).ToModel();
        var castCall = new CastCallDto([], input, input, input, input).ToModel();

        Assert.Equal(expected, production.Title);
        Assert.Equal(expected, location.Name);
        Assert.Equal(expected, location.Address);
        Assert.Equal(expected, weather.Conditions);
        Assert.Equal(expected, contact.Role);
        Assert.Equal(expected, contact.Name);
        Assert.Equal(expected, contact.Phone);
        Assert.Equal(expected, scene.Set);
        Assert.Equal(expected, scene.Synopsis);
        Assert.Equal(expected, scene.IntExt);
        Assert.Equal(expected, scene.DayNight);
        Assert.Equal(expected, castCall.CastId);
        Assert.Equal(expected, castCall.SWF);
        Assert.Equal(expected, castCall.CharacterName);
        Assert.Equal(expected, castCall.ActorName);
    }

    [Fact]
    public void ToDto_PreservesStoredTextIncludingWhitespace()
    {
        var contact = new Contact { Role = "", Name = " Alex ", Phone = "  " };

        Assert.Equal(new ContactDto("", " Alex ", "  "), contact.ToDto());
    }

    [Fact]
    public void ToModel_DistinguishesMissingValuesFromZeroAndMidnight()
    {
        var day = new ShootingDayDto(WorkDayStart: TimeOnly.MinValue).ToModel();
        var weather = new WeatherDto(Temperature: 0).ToModel();

        Assert.Equivalent(new ShootingDay { WorkDayStart = TimeOnly.MinValue }, day, strict: true);
        Assert.Equivalent(new Weather { Temperature = 0 }, weather, strict: true);
        Assert.Equivalent(new Location(), new LocationDto().ToModel(), strict: true);
        Assert.Equivalent(new Scene(), new SceneDto([]).ToModel(), strict: true);
        Assert.Equivalent(new CastCall(), new CastCallDto([]).ToModel(), strict: true);
    }

    [Fact]
    public void ToDto_DistinguishesMissingValuesFromZeroAndMidnight()
    {
        var day = new ShootingDay { WorkDayStart = TimeOnly.MinValue }.ToDto();
        var weather = new Weather { Temperature = 0 }.ToDto();

        Assert.Equal(new ShootingDayDto(WorkDayStart: TimeOnly.MinValue), day);
        Assert.Equal(new WeatherDto(Temperature: 0), weather);
        Assert.Equal(new LocationDto(), new Location().ToDto());
        Assert.Equivalent(new SceneDto([]), new Scene().ToDto(), strict: true);
        Assert.Equivalent(new CastCallDto([]), new CastCall().ToDto(), strict: true);
    }

    private static void AssertCallsheetDto(CallsheetDto expected, CallsheetDto actual)
    {
        Assert.Equivalent(expected, actual, strict: true);
        Assert.Equal(expected.Contacts, actual.Contacts);
        Assert.Equal(expected.CastCalls.Select(c => c.CastId), actual.CastCalls.Select(c => c.CastId));
        AssertSceneOrder(expected.Scenes, actual.Scenes);
        foreach (var (expectedCall, actualCall) in expected.CastCalls.Zip(actual.CastCalls))
        {
            AssertSceneOrder(expectedCall.Scenes, actualCall.Scenes);
        }
    }

    private static void AssertSceneOrder(List<Scene> expected, List<Scene> actual)
    {
        Assert.Equal(expected.Select(s => s.SceneNumber), actual.Select(s => s.SceneNumber));
        foreach (var (expectedScene, actualScene) in expected.Zip(actual))
        {
            Assert.Equal(expectedScene.CastIds, actualScene.CastIds);
        }
    }

    private static void AssertSceneOrder(List<SceneDto> expected, List<SceneDto> actual)
    {
        Assert.Equal(expected.Select(s => s.SceneNumber), actual.Select(s => s.SceneNumber));
        foreach (var (expectedScene, actualScene) in expected.Zip(actual))
        {
            Assert.Equal(expectedScene.CastIds, actualScene.CastIds);
        }
    }
}
