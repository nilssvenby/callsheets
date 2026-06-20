namespace api.Dtos;

public sealed record CastCallDto(
    string CastId,
    string SWF,
    string CharacterName,
    string ActorName,
    List<SceneDto> Scenes,
    TimeOnly Pickup,
    TimeOnly HairMakeup,
    TimeOnly Wardrobe,
    TimeOnly OnSet
);
