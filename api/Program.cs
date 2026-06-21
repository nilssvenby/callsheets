using Scalar.AspNetCore;
using api.Contexts;
using Microsoft.EntityFrameworkCore;
using api.Endpoints;
using api.Repositories;
using api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CallsheetContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("CallsheetDb")));

builder.Services.AddScoped<ICallsheetRepository, CallsheetRepository>();
builder.Services.AddScoped<ICallsheetService, CallsheetService>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapCallsheetEndpoints();

app.Run();
