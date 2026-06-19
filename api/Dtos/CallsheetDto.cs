using api.Models;

namespace api.Dtos;

public sealed record CallsheetDto(
    ProductionInfo ProductionInfo,
    ShootingDay ShootingDay,
    LocationDto Location,
    WeatherDto Weather,
    List<Scene> Scenes,
    List<CastCall> CastCalls
    );
