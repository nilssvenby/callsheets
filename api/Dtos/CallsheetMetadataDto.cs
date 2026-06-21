namespace api.Dtos;

public sealed record CallsheetMetadataDto(
    Guid Guid,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    int Version,
    int SchemaVersion
);
