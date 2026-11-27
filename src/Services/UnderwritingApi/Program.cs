using Dapr;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDaprClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

app.MapGet("/api/uw-cases/ping", () => "underwriting ok");
app.UseCloudEvents();
app.MapSubscribeHandler();
app.MapPost("/events/uw-requested",
    [Topic("pubsub", "proposal.uw-requested")]
(JsonElement e, ILogger<Program> log) =>
    {
        log.LogInformation("UW received event: {Event}", e.ToString());
        return Results.Ok();
    });

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
