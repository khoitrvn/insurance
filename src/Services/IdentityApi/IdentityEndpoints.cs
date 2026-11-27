using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityApi;

public static class IdentityEndpoints
{
    public static void MapIdentityEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/identity");

        g.MapPost("/login", async (LoginRequest req, UserManager<AppUser> users, TokenService tokens) =>
        {
            var user = await users.FindByEmailAsync(req.Email);
            if (user is null || !await users.CheckPasswordAsync(user, req.Password))
                return Results.Unauthorized();

            var roles = await users.GetRolesAsync(user);
            return Results.Ok(new LoginResponse(tokens.Create(user, roles), user.Email!, roles.ToArray()));
        });

        g.MapGet("/me", async (ClaimsPrincipal principal, UserManager<AppUser> users) =>
        {
            var id = principal.FindFirstValue("sub");
            var user = id is null ? null : await users.FindByIdAsync(id);
            if (user is null) return Results.NotFound();

            var roles = await users.GetRolesAsync(user);
            return Results.Ok(new UserDto(user.Id, user.Email!, user.FullName, user.MemberId, roles.ToArray()));
        }).RequireAuthorization();

        var admin = g.MapGroup("/users").RequireAuthorization(p => p.RequireRole(Roles.Admin));

        admin.MapGet("", async (UserManager<AppUser> users) =>
        {
            var list = await users.Users.OrderBy(u => u.Email).ToListAsync();
            var result = new List<UserDto>();
            foreach (var u in list)
            {
                var roles = await users.GetRolesAsync(u);
                result.Add(new UserDto(u.Id, u.Email!, u.FullName, u.MemberId, roles.ToArray()));
            }
            return Results.Ok(result);
        });

        admin.MapPost("", async (CreateUserRequest req, UserManager<AppUser> users) =>
        {
            if (!Roles.All.Contains(req.Role))
                return Results.BadRequest($"Unknown role '{req.Role}'");

            var user = new AppUser { UserName = req.Email, Email = req.Email, FullName = req.FullName };
            var result = await users.CreateAsync(user, req.Password);
            if (!result.Succeeded)
                return Results.BadRequest(result.Errors.Select(e => e.Description));

            await users.AddToRoleAsync(user, req.Role);
            return Results.Created($"/api/identity/users/{user.Id}",
                new UserDto(user.Id, user.Email!, user.FullName, user.MemberId, [req.Role]));
        });

        admin.MapPut("/{id}/role", async (string id, ChangeRoleRequest req, UserManager<AppUser> users) =>
        {
            if (!Roles.All.Contains(req.Role))
                return Results.BadRequest($"Unknown role '{req.Role}'");

            var user = await users.FindByIdAsync(id);
            if (user is null) return Results.NotFound();

            await users.RemoveFromRolesAsync(user, await users.GetRolesAsync(user));
            await users.AddToRoleAsync(user, req.Role);
            return Results.NoContent();
        });
    }
}