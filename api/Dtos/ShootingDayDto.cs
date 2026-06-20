namespace api.Dtos;

public sealed record ShootingDayDto(
    DateOnly Date,
    int DayNumber,
    int TotalDays,
    TimeOnly WorkDayStart,
    TimeOnly WorkDayEnd,
    TimeSpan WorkDayDuration,
    TimeOnly Sunrise,
    TimeOnly Sunset
);
