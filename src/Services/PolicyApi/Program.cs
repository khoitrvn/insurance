var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddJwtAuth();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
app.MapDefaultEndpoints();
app.UseAuthentication();
app.UseAuthorization();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/api/policies/ping", () => "policy ok");
app.MapGet("/api/policies/secure-ping", () => "policy secure ok").RequireAuthorization();

app.Run();
