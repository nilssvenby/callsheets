// Run with dotnet run --file tests/IncompleteCallsheet.cs against a migrated development database.
// Uses the API's Application connection and rolls back all test rows.
#:property PublishAot=false
#:package Microsoft.EntityFrameworkCore.Relational@11.0.1
#:project ../api/api.csproj

using api.Contexts;
using api.Dtos;
using api.Repositories;
using api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .AddUserSecrets<CallsheetContext>()
    .AddEnvironmentVariables()
    .Build();
var options = new DbContextOptionsBuilder<CallsheetContext>()
    .UseNpgsql(config.GetConnectionString("Application")
        ?? throw new InvalidOperationException("Application connection missing."))
    .Options;
await using var db = new CallsheetContext(options);
await using var transaction = await db.Database.BeginTransactionAsync();
var service = new CallsheetService(new CallsheetRepository(db));

var empty = new CallsheetDto(
    new(), new(), new(), new(), [], [], []);
var created = await service.CreateAsync(empty);
var id = created.Metadata.Guid;
var initial = await service.GetAsync(id);
if (initial is null || initial.Callsheet.ShootingDay != empty.ShootingDay ||
    initial.Callsheet.Weather != empty.Weather || initial.Callsheet.Location != empty.Location ||
    initial.Callsheet.ProductionInfo.Title != null || initial.Callsheet.Scenes.Count != 0)
    throw new Exception("Empty callsheet changed on reload.");

var partial = empty with
{
    ProductionInfo = new("Daylight"),
    ShootingDay = empty.ShootingDay with { WorkDayStart = TimeOnly.MinValue },
    Weather = new("Cloudy", 0, null, null),
    Scenes = [new([], SceneNumber: 12)],
    CastCalls = [new([], CharacterName: "Lead")],
    Contacts = [new("Director", null, "  ")]
};
await service.UpdateAsync(id, partial);
var updated = await service.GetAsync(id);
if (updated is null || updated.Metadata.Version != 2 ||
    updated.Callsheet.ProductionInfo != partial.ProductionInfo ||
    updated.Callsheet.Weather != partial.Weather ||
    updated.Callsheet.ShootingDay != partial.ShootingDay ||
    updated.Callsheet.Scenes.Single() is not { SceneNumber: 12, CastIds.Count: 0, EstimatedTime: null } ||
    updated.Callsheet.CastCalls.Single() is not { CharacterName: "Lead", ActorName: null, Pickup: null } ||
    updated.Callsheet.Contacts.Single() is not { Role: "Director", Phone: null })
    throw new Exception("Partial callsheet changed on reload.");

await transaction.RollbackAsync();
Console.WriteLine("Empty and partial callsheets round-tripped successfully.");
