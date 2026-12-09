using System.Security.Cryptography.X509Certificates;
using LeagueHQ.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("LeagueHQWeb", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod();
    });
});

var connectionString =
    builder.Configuration.GetConnectionString("LeagueHQ");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "The LeagueHQ database connection string is not configured.");
}

builder.Services.AddDbContext<LeagueHQDbContext> (options =>
{
    options.UseNpgsql(connectionString);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("LeagueHQWeb");

app.MapGet("/api/health", () =>
{
    return Results.Ok(new
    {
        Status = "Healthy",
        Application = "LeagueHQ"
    });
});

app.MapGet("/api/health/ready", async (LeagueHQDbContext db) =>
{
    if (await db.Database.CanConnectAsync())
    {
        return Results.Ok(new
        {
            Status = "Database Connection Ok"
        });
    }
    else
    {
        return Results.StatusCode(503);
    }
});

app.Run();