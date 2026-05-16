using IdentityService.Entities;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager)
    {
        var email = "admin@test.com";

        var existingUser =
            await userManager.FindByEmailAsync(email);

        if (existingUser != null)
        {
            return;
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        await userManager.CreateAsync(
            user,
            "Admin@123");
    }
}