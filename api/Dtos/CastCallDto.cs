namespace api.Dtos;

public sealed record CastCallDto(
    int CastNumber,
    string SWF,
    string CharacterName,
    string ActorName,
    List<SceneDto> Scenes,
    TimeOnly Pickup,
    TimeOnly HairMakeup,
    TimeOnly Wardrobe,
    TimeOnly OnSet
    );
