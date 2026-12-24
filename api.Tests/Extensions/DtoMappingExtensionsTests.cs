using api.Dtos;
using api.Extensions;
using api.Models;
using Xunit;

namespace api.Tests.Extensions;

public class DtoMappingExtensionsTests
{
    [Fact]
    public void Callsheet_ToModel_ToDto_PreservesAllData()
    {
        var original = CreateCallsheetDto();

        var result = original.ToModel().ToDto();

        Assert.Equivalent(original, result, strict: true);
        Assert.Equal(original.Scenes.Select(s => s.SceneNumber), result.Scenes.Select(s => s.SceneNumber));
    }

    [Fact]
    public void CastCall_ToModel_PreservesScenesAndCallTimes()
    {
        var dto = CreateCastCallDto();

        var model = dto.ToModel();

        Assert.Equal(dto.CastId, model.CastId);
        Assert.Equal(dto.SWF, model.SWF);
        Assert.Equal(dto.CharacterName, model.CharacterName);
        Assert.Equal(dto.ActorName, model.ActorName);
        Assert.Equal(dto.Pickup, model.Pickup);
        Assert.Equal(dto.HairMakeup, model.HairMakeup);
        Assert.Equal(dto.Wardrobe, model.Wardrobe);
        Assert.Equal(dto.OnSet, model.OnSet);
        Assert.Collection(model.Scenes,
            first => Assert.Equivalent(dto.Scenes[0], first, strict: true),
            second => Assert.Equivalent(dto.Scenes[1], second, strict: true));
    }

    [Fact]
    public void CallsheetWithMetadata_ToResponseDto_PreservesMetadata()
    {
        var metadata = new CallsheetMetadata(
            Guid: Guid.Parse("5a554a2d-9852-40a9-b211-75bf3c35f0ef"),
            CreatedAtUtc: new DateTimeOffset(2026, 6, 1, 9, 0, 0, TimeSpan.Zero),
            UpdatedAtUtc: new DateTimeOffset(2026, 6, 2, 15, 30, 0, TimeSpan.Zero),
            Version: 7,
            SchemaVersion: 2);
        var source = new CallsheetWithMetadata(CreateCallsheetDto().ToModel(), metadata);

        var response = source.ToResponseDto();

        var expected = new CallsheetMetadataDto(
            metadata.Guid, metadata.CreatedAtUtc, metadata.UpdatedAtUtc,
            metadata.Version, metadata.SchemaVersion);
        Assert.Equal(expected, response.Metadata);
    }

    private static CallsheetDto CreateCallsheetDto()
    {
        var castCall = CreateCastCallDto();
        return new CallsheetDto(
            ProductionInfo: new ProductionInfoDto("Last Ferry"),
            ShootingDay: new ShootingDayDto(
                Date: new DateOnly(2026, 6, 3),
                DayNumber: 3,
                TotalDays: 12,
                WorkDayStart: new TimeOnly(7, 0),
                WorkDayEnd: new TimeOnly(17, 30),
                WorkDayDuration: TimeSpan.FromMinutes(630),
                Sunrise: new TimeOnly(5, 12),
                Sunset: new TimeOnly(20, 48)),
            Location: new LocationDto("Pier 4", "12 Harbour Road", 50.81, -1.09),
            Weather: new WeatherDto("Cloudy", 16.5, 12, 0.3),
            Scenes:
            [
                .. castCall.Scenes,
                new SceneDto(8, "Deck", "Ferry departs", "EXT", "DAY", ["B2"], TimeSpan.FromMinutes(30), 1)
            ],
            CastCalls: [castCall],
            Contacts: [new ContactDto("Director", "Alex Reed", "07700 900123")]);
    }

    private static CastCallDto CreateCastCallDto() =>
        new(
            CastId: "A1",
            SWF: "W",
            CharacterName: "Skipper",
            ActorName: "Sam Lee",
            Scenes:
            [
                new SceneDto(12, "Pier", "Crew boards", "EXT", "DAY", ["A1", "B2"], TimeSpan.FromMinutes(90), 3),
                new SceneDto(4, "Cabin", "Radio check", "INT", "NIGHT", ["A1"], TimeSpan.FromMinutes(45), 1)
            ],
            Pickup: new TimeOnly(6, 15),
            HairMakeup: new TimeOnly(7, 0),
            Wardrobe: new TimeOnly(7, 30),
            OnSet: new TimeOnly(8, 0));
}
