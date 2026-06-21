namespace api.Models;

public sealed record CallsheetWithMetadata(
    Callsheet Callsheet,
    CallsheetMetadata Metadata
);
