namespace api.Dtos;

public sealed record SceneDto(
    int SceneNumber,
    string Set,
    string Synopsis,
    string IntExt,
    string DayNight,
    List<string> CastIds,
    TimeSpan EstimatedTime,
    int ScriptPages
);
