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
            .Produces<CallsheetResponseDto>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapPut("/{guid}", UpdateCallsheet)
            .Produces<CallsheetResponseDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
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
        if (!HasValidItems(callsheet))
        {
            return Results.BadRequest();
        }

        var created = await service.CreateAsync(callsheet, cancellationToken);

        return Results.Created($"/callsheets/{created.Metadata.Guid}", created);
    }

    public static async Task<IResult> UpdateCallsheet(Guid guid, CallsheetDto callsheet, ICallsheetService service, CancellationToken cancellationToken)
    {
        if (!HasValidItems(callsheet))
        {
            return Results.BadRequest();
        }

        var updated = await service.UpdateAsync(guid, callsheet, cancellationToken);

        if (updated == null)
        {
            return Results.NotFound();
        }

        return Results.Ok(updated);
    }

    // System.Text.Json enforces nullability on properties, but not collection elements.
    private static bool HasValidItems(CallsheetDto callsheet)
    {
        static bool ValidScene(SceneDto? scene) =>
            scene is not null && !scene.CastIds.Any(string.IsNullOrWhiteSpace);

        return callsheet.Scenes.All(ValidScene)
            && callsheet.CastCalls.All(call => call is not null && call.Scenes.All(ValidScene))
            && callsheet.Contacts.All(contact => contact is not null);
    }
}
