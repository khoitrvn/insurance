using Microsoft.AspNetCore.Identity;

namespace IdentityApi;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IdentityDb>();
        await db.Database.EnsureCreatedAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        await EnsureUser(users, "admin@insurance.local", "Admin@123", "System Admin", Roles.Admin);
        await EnsureUser(users, "uw@insurance.local", "Uw@12345", "Default Underwriter", Roles.Underwriter);
        await EnsureUser(users, "member@insurance.local", "Member@123", "Default Member", Roles.Member);
    }

    private static async Task EnsureUser(
        UserManager<AppUser> users, string email, string password, string fullName, string role)
    {
        if (await users.FindByEmailAsync(email) is not null) return;

        var user = new AppUser { UserName = email, Email = email, FullName = fullName };
        var result = await users.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"Seed user {email} failed: {string.Join("; ", result.Errors.Select(e => e.Description))}");
        await users.AddToRoleAsync(user, role);
    }
}