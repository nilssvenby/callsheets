namespace api.Dtos;

public sealed record CallsheetResponseDto(
    CallsheetDto Callsheet,
    CallsheetMetadataDto Metadata
);
