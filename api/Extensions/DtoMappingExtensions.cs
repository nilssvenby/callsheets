using api.Dtos;
using api.Models;

namespace api.Extensions;

public static class DtoMappingExtensions
{
    public static ProductionInfoDto ToDto(this ProductionInfo productionInfo) =>
        new(
            Title: productionInfo.Title
        );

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

    public static ContactDto ToDto(this Contact contact) =>
        new(
            Role: contact.Role,
            Name: contact.Name,
            Phone: contact.Phone
        );

    public static LocationDto ToDto(this Location location) =>
        new(
            Name: location.Name,
            Address: location.Address,
            Latitude: location.Latitude,
            Longitude: location.Longitude
        );

    public static WeatherDto ToDto(this Weather weather) =>
        new(
            Conditions: weather.Conditions,
            Temperature: weather.Temperature,
            Wind: weather.Wind,
            Precipitation: weather.Precipitation
        );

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
