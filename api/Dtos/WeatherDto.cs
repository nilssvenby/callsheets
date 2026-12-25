namespace api.Dtos;

public sealed record WeatherDto(
    string? Conditions = null,
    double? Temperature = null,
    double? Wind = null,
    double? Precipitation = null
);
