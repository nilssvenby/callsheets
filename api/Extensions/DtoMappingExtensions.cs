using api.Dtos;
using api.Models;

namespace api.Extensions;

public static class DtoMappingExtensions
{
    private static string? NullIfBlank(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;

    public static ProductionInfo ToModel(this ProductionInfoDto productionInfoDto) =>
        new()
        {
            Title = NullIfBlank(productionInfoDto.Title)
        };

    public static ProductionInfoDto ToDto(this ProductionInfo productionInfo) =>
        new(
            Title: productionInfo.Title
        );

    public static ShootingDay ToModel(this ShootingDayDto shootingDayDto) =>
        new()
        {
            Date = shootingDayDto.Date,
            DayNumber = shootingDayDto.DayNumber,
            TotalDays = shootingDayDto.TotalDays,
            WorkDayStart = shootingDayDto.WorkDayStart,
            WorkDayEnd = shootingDayDto.WorkDayEnd,
            WorkDayDuration = shootingDayDto.WorkDayDuration,
            Sunrise = shootingDayDto.Sunrise,
            Sunset = shootingDayDto.Sunset
        };

    public static ShootingDayDto ToDto(this ShootingDay shootingDay) =>
        new(
            Date: shootingDay.Date,
            DayNumber: shootingDay.DayNumber,
            TotalDays: shootingDay.TotalDays,
            WorkDayStart: shootingDay.WorkDayStart,
            WorkDayEnd: shootingDay.WorkDayEnd,
            WorkDayDuration: shootingDay.WorkDayDuration,
            Sunrise: shootingDay.Sunrise,
            Sunset: shootingDay.Sunset
        );

    public static Contact ToModel(this ContactDto contactDto) =>
        new()
        {
            Role = NullIfBlank(contactDto.Role),
            Name = NullIfBlank(contactDto.Name),
            Phone = NullIfBlank(contactDto.Phone)
        };

    public static ContactDto ToDto(this Contact contact) =>
        new(
            Role: contact.Role,
            Name: contact.Name,
            Phone: contact.Phone
        );

    public static Location ToModel(this LocationDto locationDto) =>
        new()
        {
            Name = NullIfBlank(locationDto.Name),
            Address = NullIfBlank(locationDto.Address),
            Latitude = locationDto.Latitude,
            Longitude = locationDto.Longitude
        };

    public static LocationDto ToDto(this Location location) =>
        new(
            Name: location.Name,
            Address: location.Address,
            Latitude: location.Latitude,
            Longitude: location.Longitude
        );

    public static Weather ToModel(this WeatherDto weatherDto) =>
        new()
        {
            Conditions = NullIfBlank(weatherDto.Conditions),
            Temperature = weatherDto.Temperature,
            Wind = weatherDto.Wind,
            Precipitation = weatherDto.Precipitation
        };

    public static WeatherDto ToDto(this Weather weather) =>
        new(
            Conditions: weather.Conditions,
            Temperature: weather.Temperature,
            Wind: weather.Wind,
            Precipitation: weather.Precipitation
        );

    public static Scene ToModel(this SceneDto sceneDto) =>
        new()
        {
            SceneNumber = sceneDto.SceneNumber,
            Set = NullIfBlank(sceneDto.Set),
            Synopsis = NullIfBlank(sceneDto.Synopsis),
            IntExt = NullIfBlank(sceneDto.IntExt),
            DayNight = NullIfBlank(sceneDto.DayNight),
            CastIds = sceneDto.CastIds,
            EstimatedTime = sceneDto.EstimatedTime,
            ScriptPages = sceneDto.ScriptPages
        };

    public static SceneDto ToDto(this Scene scene) =>
        new(
            SceneNumber: scene.SceneNumber,
            Set: scene.Set,
            Synopsis: scene.Synopsis,
            IntExt: scene.IntExt,
            DayNight: scene.DayNight,
            CastIds: scene.CastIds,
            EstimatedTime: scene.EstimatedTime,
            ScriptPages: scene.ScriptPages
        );

    public static CastCall ToModel(this CastCallDto castCallDto) =>
        new()
        {
            CastId = NullIfBlank(castCallDto.CastId),
            SWF = NullIfBlank(castCallDto.SWF),
            CharacterName = NullIfBlank(castCallDto.CharacterName),
            ActorName = NullIfBlank(castCallDto.ActorName),
            Scenes = castCallDto.Scenes.Select(scene => scene.ToModel()).ToList(),
            Pickup = castCallDto.Pickup,
            HairMakeup = castCallDto.HairMakeup,
            Wardrobe = castCallDto.Wardrobe,
            OnSet = castCallDto.OnSet
        };

    public static CastCallDto ToDto(this CastCall castCall) =>
        new(
            CastId: castCall.CastId,
            SWF: castCall.SWF,
            CharacterName: castCall.CharacterName,
            ActorName: castCall.ActorName,
            Scenes: castCall.Scenes.Select(scene => scene.ToDto()).ToList(),
            Pickup: castCall.Pickup,
            HairMakeup: castCall.HairMakeup,
            Wardrobe: castCall.Wardrobe,
            OnSet: castCall.OnSet
        );

    public static Callsheet ToModel(this CallsheetDto callsheetDto) =>
        new()
        {
            ProductionInfo = callsheetDto.ProductionInfo.ToModel(),
            ShootingDay = callsheetDto.ShootingDay.ToModel(),
            Location = callsheetDto.Location.ToModel(),
            Weather = callsheetDto.Weather.ToModel(),
            Scenes = callsheetDto.Scenes.Select(scene => scene.ToModel()).ToList(),
            CastCalls = callsheetDto.CastCalls.Select(castCall => castCall.ToModel()).ToList(),
            Contacts = callsheetDto.Contacts.Select(contact => contact.ToModel()).ToList()
        };

    public static CallsheetDto ToDto(this Callsheet callsheet) =>
        new(
            ProductionInfo: callsheet.ProductionInfo.ToDto(),
            ShootingDay: callsheet.ShootingDay.ToDto(),
            Location: callsheet.Location.ToDto(),
            Weather: callsheet.Weather.ToDto(),
            Scenes: callsheet.Scenes.Select(scene => scene.ToDto()).ToList(),
            CastCalls: callsheet.CastCalls.Select(castCall => castCall.ToDto()).ToList(),
            Contacts: callsheet.Contacts.Select(contact => contact.ToDto()).ToList()
        );

    public static CallsheetMetadataDto ToDto(this CallsheetMetadata callsheetMetadata) =>
        new(
            Guid: callsheetMetadata.Guid,
            CreatedAtUtc: callsheetMetadata.CreatedAtUtc,
            UpdatedAtUtc: callsheetMetadata.UpdatedAtUtc,
            Version: callsheetMetadata.Version,
            SchemaVersion: callsheetMetadata.SchemaVersion
        );

    public static CallsheetResponseDto ToResponseDto(this CallsheetWithMetadata callsheetWithMetadata) =>
        new(
            Callsheet: callsheetWithMetadata.Callsheet.ToDto(),
            Metadata: callsheetWithMetadata.Metadata.ToDto()
        );
}
