using IdentityService.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Data;

public class AppIdentityDbContext
    : IdentityDbContext<ApplicationUser>
{
    public AppIdentityDbContext(
        DbContextOptions<AppIdentityDbContext> options)
        : base(options)
    {
    }
}