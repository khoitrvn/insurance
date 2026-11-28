using Dapr.Client;
var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddJwtAuth();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDaprClient();

var app = builder.Build();
app.MapDefaultEndpoints();
app.UseAuthentication();
app.UseAuthorization();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/api/proposals/ping", () => "proposal ok");
app.MapGet("/api/proposals/secure-ping", () => "proposal secure ok").RequireAuthorization();

app.MapPost("/api/proposals/test-publish", async (DaprClient dapr) =>
{
    await dapr.PublishEventAsync("pubsub", "proposal.uw-requested", new { ProposalId = Guid.NewGuid() });
    return Results.Ok("published");
});

app.Run();
