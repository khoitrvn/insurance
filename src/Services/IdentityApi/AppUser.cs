using Microsoft.AspNetCore.Identity;

namespace IdentityApi;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = "";
    public Guid MemberId { get; set; } = Guid.NewGuid();
}