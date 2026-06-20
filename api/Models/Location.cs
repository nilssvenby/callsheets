namespace api.Models;

public class Location
{
    public required string Name { get; set; }
    public required string Address { get; set; }
    public required double Latitude { get; set; }
    public required double Longitude { get; set; }
}
