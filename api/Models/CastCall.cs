namespace api.Models;

public class CastCall
{
    public required string CastId { get; set; }
    public string SWF { get; set; } = string.Empty;
    public required string CharacterName { get; set; }
    public string ActorName { get; set; } = string.Empty;
    public List<Scene> Scenes { get; set; } = [];
    public TimeOnly Pickup { get; set; }
    public TimeOnly HairMakeup { get; set; }
    public TimeOnly Wardrobe { get; set; }
    public TimeOnly OnSet { get; set; }
}
