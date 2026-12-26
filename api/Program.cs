using Scalar.AspNetCore;
using api.Contexts;
using Microsoft.EntityFrameworkCore;
using api.Endpoints;
using api.Repositories;
using api.Services;

var builder = WebApplication.CreateBuilder(args);

var applicationConnectionString =
    builder.Configuration.GetConnectionString("Application")
    ?? throw new InvalidOperationException(
        "Application connection string not configured.");

builder.Services.AddDbContext<CallsheetContext>(options =>
    options.UseNpgsql(applicationConnectionString, npgsql =>
        npgsql.MigrationsHistoryTable(
            "__EFMigrationsHistory",
            "callsheets")));

builder.Services.AddScoped<ICallsheetRepository, CallsheetRepository>();
builder.Services.AddScoped<ICallsheetService, CallsheetService>();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.RespectNullableAnnotations = true;
    options.SerializerOptions.RespectRequiredConstructorParameters = true;
});

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapCallsheetEndpoints();

app.Run();

// Expose the entry point to WebApplicationFactory in the HTTP tests.
public partial class Program { }
