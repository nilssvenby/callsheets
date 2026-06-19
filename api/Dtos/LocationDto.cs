namespace api.Dtos;

public sealed record LocationDto(
    string Name,
    string Address,
    double Latitude,
    double Longitude
    );
