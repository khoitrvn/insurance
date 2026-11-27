namespace IdentityApi;

public record LoginRequest(string Email, string Password);
public record LoginResponse(string Token, string Email, string[] Roles);
public record UserDto(string Id, string Email, string FullName, Guid MemberId, string[] Roles);
public record CreateUserRequest(string Email, string Password, string FullName, string Role);
public record ChangeRoleRequest(string Role);