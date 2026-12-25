namespace api.Dtos;

public sealed record ShootingDayDto(
    DateOnly? Date = null,
    int? DayNumber = null,
    int? TotalDays = null,
    TimeOnly? WorkDayStart = null,
    TimeOnly? WorkDayEnd = null,
    TimeSpan? WorkDayDuration = null,
    TimeOnly? Sunrise = null,
    TimeOnly? Sunset = null
);
