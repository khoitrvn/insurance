using IdentityApi;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<IdentityDb>("identitydb");
builder.AddJwtAuth();

builder.Services
    .AddIdentityCore<AppUser>(o =>
    {
        o.User.RequireUniqueEmail = true;
        o.Password.RequiredLength = 6;
        o.Password.RequireNonAlphanumeric = false;
        o.Password.RequireUppercase = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<IdentityDb>();

builder.Services.AddSingleton<TokenService>();

var app = builder.Build();

await DbSeeder.SeedAsync(app.Services);

app.MapDefaultEndpoints();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/identity/ping", () => "identity ok");
app.MapIdentityEndpoints();

app.Run();