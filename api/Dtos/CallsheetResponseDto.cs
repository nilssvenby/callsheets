namespace api.Dtos;

public sealed record CallsheetResponseDto(
    Guid Guid,
    CallsheetDto Callsheet
    );
