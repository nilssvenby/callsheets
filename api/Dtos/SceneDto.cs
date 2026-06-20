namespace api.Dtos;

public sealed record SceneDto(
    int SceneNumber,
    string Set,
    string Synopsis,
    string IntExt,
    string DayNight,
    TimeSpan EstimatedTime,
    int ScriptPages
    );
