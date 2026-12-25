namespace api.Models;

public class CastCall
{
    public string? CastId { get; set; }
    public string? SWF { get; set; }
    public string? CharacterName { get; set; }
    public string? ActorName { get; set; }
    public List<Scene> Scenes { get; set; } = [];
    public TimeOnly? Pickup { get; set; }
    public TimeOnly? HairMakeup { get; set; }
    public TimeOnly? Wardrobe { get; set; }
    public TimeOnly? OnSet { get; set; }
}
