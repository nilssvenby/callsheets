namespace api.Models;

public class ShootingDay
{
    public DateOnly? Date { get; set; }
    public int? DayNumber { get; set; }
    public int? TotalDays { get; set; }
    public TimeOnly? WorkDayStart { get; set; }
    public TimeOnly? WorkDayEnd { get; set; }
    public TimeSpan? WorkDayDuration { get; set; }
    public TimeOnly? Sunrise { get; set; }
    public TimeOnly? Sunset { get; set; }
}
