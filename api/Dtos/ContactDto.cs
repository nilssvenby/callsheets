namespace api.Dtos;

public sealed record ContactDto(
    string? Role = null,
    string? Name = null,
    string? Phone = null
);
