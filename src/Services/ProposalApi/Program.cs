using Dapr.Client;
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

app.MapGet("/api/proposals/ping", () => "proposal ok");

app.MapPost("/api/proposals/test-publish", async (DaprClient dapr) =>
{
    await dapr.PublishEventAsync("pubsub", "proposal.uw-requested", new { ProposalId = Guid.NewGuid() });
    return Results.Ok("published");
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
