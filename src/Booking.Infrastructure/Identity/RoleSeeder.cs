using Microsoft.AspNetCore.Identity;

namespace Booking.Infrastructure.Identity;

public static class RoleSeeder
{
    public static async Task SeedAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        string[] roles = { "Admin", "User" };

        foreach (var roleName in roles)
        {
            var exists = await roleManager.RoleExistsAsync(roleName);
            if (exists)
                continue;
            
            var result = await roleManager.CreateAsync(
                new IdentityRole<Guid>(roleName)
            );

            if (!result.Succeeded)
            {
                throw new Exception(
                    $"Failed to create role '{roleName}': " +
                    string.Join(", ", result.Errors.Select(e => e.Description))
                );
            }
        }
    }
}