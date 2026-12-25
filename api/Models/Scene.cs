namespace api.Models;

public class Scene
{
    public int SceneNumber { get; set; }
    public required string IntExt { get; set; }
    public required string DayNight { get; set; }
    public required string Set { get; set; }
    public string Synopsis { get; set; } = string.Empty;
    public List<string> CastIds { get; set; } = [];
    public TimeSpan EstimatedTime { get; set; }
    public int ScriptPages { get; set; }
}
