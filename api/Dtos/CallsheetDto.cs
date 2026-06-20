namespace api.Dtos;

public sealed record CallsheetDto(
    ProductionInfoDto ProductionInfo,
    ShootingDayDto ShootingDay,
    LocationDto Location,
    WeatherDto Weather,
    List<SceneDto> Scenes,
    List<CastCallDto> CastCalls,
    List<ContactDto> Contacts
);
