namespace api.Dtos;

public sealed record ShootingDayDto(
    DateOnly Date,
    int DayNumber,
    TimeOnly Sunrise,
    TimeOnly Sunset
    );
