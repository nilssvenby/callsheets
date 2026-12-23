using api.Services;
using api.Dtos;

namespace api.Endpoints;

public static class CallsheetEndpoints
{

    public static IEndpointRouteBuilder MapCallsheetEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/callsheets");

        group.MapGet("/{guid}", GetCallsheet)
            .Produces<CallsheetResponseDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("", CreateCallsheet)
            .Produces<CallsheetResponseDto>(StatusCodes.Status201Created);

        group.MapPut("/{guid}", UpdateCallsheet)
            .Produces<CallsheetResponseDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        return group;
    }

    public static async Task<IResult> GetCallsheet(Guid guid, ICallsheetService service, CancellationToken cancellationToken)
    {
        var callsheet = await service.GetAsync(guid, cancellationToken);

        if (callsheet == null)
        {
            return Results.NotFound();
        }

        return Results.Ok(callsheet);
    }

    public static async Task<IResult> CreateCallsheet(CallsheetDto callsheet, ICallsheetService service, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(callsheet, cancellationToken);

        return Results.Created($"/callsheets/{created.Metadata.Guid}", created);
    }

    public static async Task<IResult> UpdateCallsheet(Guid guid, CallsheetDto callsheet, ICallsheetService service, CancellationToken cancellationToken)
    {
        var updated = await service.UpdateAsync(guid, callsheet, cancellationToken);

        if (updated == null)
        {
            return Results.NotFound();
        }

        return Results.Ok(updated);
    }
}
