using api.Dtos;
using api.Models;

namespace api.Extensions;

public static class DtoMappingExtensions
{
    public static CallsheetDto ToDto(this Callsheet callsheet)
    {
        return new CallsheetDto(
            ProductionInfo: callsheet.ProductionInfo,
            ShootingDay: callsheet.ShootingDay,
            Location: callsheet.Location,
            Weather: callsheet.Weather,
            Scenes: callsheet.Scenes,
            CastCalls: callsheet.CastCalls
        );
    }

    public static CallsheetResponseDto ToResponseDto(this Callsheet callsheet, Guid guid)
    {
        return new CallsheetResponseDto(
            Guid: guid,
            Callsheet: callsheet.ToDto()
        );
    }
}
