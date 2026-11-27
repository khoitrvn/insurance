using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IdentityApi;

public class IdentityDb(DbContextOptions<IdentityDb> options)
    : IdentityDbContext<AppUser>(options);