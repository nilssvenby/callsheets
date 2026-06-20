namespace api.Models;

public class Callsheet
{
    public ProductionInfo ProductionInfo { get; set; }
    public ShootingDay ShootingDay { get; set; }
    public Location Location { get; set; }
    public Weather Weather { get; set; }
    public List<Scene> Scenes { get; set; } = [];
    public List<CastCall> CastCalls { get; set; } = [];
}
