namespace api.Models;

public sealed record CallsheetMetadata(
    Guid Guid,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    int Version,
    int SchemaVersion
);
