namespace api.Dtos;

public sealed record SceneDto(
    List<string> CastIds,
    int? SceneNumber = null,
    string? Set = null,
    string? Synopsis = null,
    string? IntExt = null,
    string? DayNight = null,
    TimeSpan? EstimatedTime = null,
    int? ScriptPages = null
);
