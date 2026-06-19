namespace api.Dtos;

public sealed record WeatherDto(
    string Conditions,
    double Temperature,
    double Wind,
    double Precipitation
    );
