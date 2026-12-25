namespace api.Models;

public class Scene
{
    public int? SceneNumber { get; set; }
    public string? IntExt { get; set; }
    public string? DayNight { get; set; }
    public string? Set { get; set; }
    public string? Synopsis { get; set; }
    public List<string> CastIds { get; set; } = [];
    public TimeSpan? EstimatedTime { get; set; }
    public int? ScriptPages { get; set; }
}
