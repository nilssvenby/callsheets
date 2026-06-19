namespace api.Models;

public class ShootingDay
{
    DateOnly Data { get; set; }
    int DayNumber { get; set; }
    TimeOnly Sunrise { get; set; }
    TimeOnly Sunset { get; set; }
}
