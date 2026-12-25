using api.Dtos;
using api.Models;

namespace Api.UnitTests.Fixtures;

internal static class CallsheetSamples
{
    private static readonly Guid Id = new("38455d6e-c06c-4c79-8b2a-8b370b8f94bc");
    private static readonly DateTimeOffset Created = new(2026, 5, 1, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Updated = new(2026, 5, 2, 15, 30, 0, TimeSpan.Zero);

    public static CallsheetWithMetadata CreateWithMetadata(bool emptyLists = false) =>
        new(CreateModel(emptyLists), new(Id, Created, Updated, Version: 3, SchemaVersion: 1));

    public static CallsheetResponseDto CreateResponse(bool emptyLists = false) =>
        new(CreateDto(emptyLists), new(Id, Created, Updated, Version: 3, SchemaVersion: 1));

    public static CallsheetDto CreateDto(bool emptyLists = false) =>
        new(
            ProductionInfo: new("Last Train"),
            ShootingDay: new(
                Date: new(2026, 5, 3), DayNumber: 2, TotalDays: 8,
                WorkDayStart: new(7, 0), WorkDayEnd: new(17, 30),
                WorkDayDuration: TimeSpan.FromMinutes(630),
                Sunrise: new(5, 45), Sunset: new(19, 20)),
            Location: new("Union Station", "42 Main St", 34.056, -118.236),
            Weather: new("Cloudy", Temperature: 18.5, Wind: 7, Precipitation: 0.2),
            Scenes: emptyLists ? [] : [PlatformDto(), LobbyDto()],
            CastCalls: emptyLists ? [] :
            [
                new([PlatformDto(), LobbyDto()], "A", "SW", "Conductor", "Jo Reed",
                    new(6, 10), new(6, 30), new(6, 50), new(7, 15)),
                new([PlatformDto()], "B", "W", "Passenger", "Lee Park",
                    new(6, 20), new(6, 40), new(7, 10), new(7, 25))
            ],
            Contacts: emptyLists ? [] :
            [
                new("Director", "Alex Green", "555-0101"),
                new("Producer", "Sam Cruz", "555-0102")
            ]);

    private static SceneDto PlatformDto() =>
        new(["A", "B"], 12, "Platform", "The train arrives", "EXT", "DAY", TimeSpan.FromMinutes(90), 3);

    private static SceneDto LobbyDto() =>
        new(["A"], 5, "Lobby", "The station closes", "INT", "NIGHT", TimeSpan.FromMinutes(45), 1);

    public static Callsheet CreateModel(bool emptyLists = false) =>
        new()
        {
            ProductionInfo = new() { Title = "Last Train" },
            ShootingDay = new()
            {
                Date = new(2026, 5, 3), DayNumber = 2, TotalDays = 8,
                WorkDayStart = new(7, 0), WorkDayEnd = new(17, 30),
                WorkDayDuration = TimeSpan.FromMinutes(630),
                Sunrise = new(5, 45), Sunset = new(19, 20)
            },
            Location = new()
            {
                Name = "Union Station", Address = "42 Main St", Latitude = 34.056, Longitude = -118.236
            },
            Weather = new() { Conditions = "Cloudy", Temperature = 18.5, Wind = 7, Precipitation = 0.2 },
            Scenes = emptyLists ? [] : [Platform(), Lobby()],
            CastCalls = emptyLists ? [] :
            [
                new()
                {
                    CastId = "A", SWF = "SW", CharacterName = "Conductor", ActorName = "Jo Reed",
                    Scenes = [Platform(), Lobby()],
                    Pickup = new(6, 10), HairMakeup = new(6, 30), Wardrobe = new(6, 50), OnSet = new(7, 15)
                },
                new()
                {
                    CastId = "B", SWF = "W", CharacterName = "Passenger", ActorName = "Lee Park",
                    Scenes = [Platform()],
                    Pickup = new(6, 20), HairMakeup = new(6, 40), Wardrobe = new(7, 10), OnSet = new(7, 25)
                }
            ],
            Contacts = emptyLists ? [] :
            [
                new() { Role = "Director", Name = "Alex Green", Phone = "555-0101" },
                new() { Role = "Producer", Name = "Sam Cruz", Phone = "555-0102" }
            ]
        };

    private static Scene Platform() =>
        new()
        {
            SceneNumber = 12, Set = "Platform", Synopsis = "The train arrives", IntExt = "EXT", DayNight = "DAY",
            CastIds = ["A", "B"], EstimatedTime = TimeSpan.FromMinutes(90), ScriptPages = 3
        };

    private static Scene Lobby() =>
        new()
        {
            SceneNumber = 5, Set = "Lobby", Synopsis = "The station closes", IntExt = "INT", DayNight = "NIGHT",
            CastIds = ["A"], EstimatedTime = TimeSpan.FromMinutes(45), ScriptPages = 1
        };
}
