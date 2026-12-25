namespace api.Dtos;

public sealed record CastCallDto(
    List<SceneDto> Scenes,
    string? CastId = null,
    string? SWF = null,
    string? CharacterName = null,
    string? ActorName = null,
    TimeOnly? Pickup = null,
    TimeOnly? HairMakeup = null,
    TimeOnly? Wardrobe = null,
    TimeOnly? OnSet = null
);
