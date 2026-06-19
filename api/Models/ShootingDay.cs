namespace api.Models;

public class ShootingDay
{
    public DateOnly Data { get; set; }
    public int DayNumber { get; set; }
    public TimeOnly Sunrise { get; set; }
    public TimeOnly Sunset { get; set; }
}
