namespace api.Models;

public class Callsheet
{
    public required ProductionInfo ProductionInfo { get; set; }
    public required ShootingDay ShootingDay { get; set; }
    public required Location Location { get; set; }
    public required Weather Weather { get; set; }
    public required List<Scene> Scenes { get; set; } = [];
    public required List<CastCall> CastCalls { get; set; } = [];
    public required List<Contact> Contacts { get; set; } = [];
}
