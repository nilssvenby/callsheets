namespace api.Dtos;

public sealed record LocationDto(
    string? Name = null,
    string? Address = null,
    double? Latitude = null,
    double? Longitude = null
);
