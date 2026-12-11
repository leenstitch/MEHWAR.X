using Microsoft.AspNetCore.Identity;
using MEHWAR.Core.Entities.Identity;
namespace MEHWAR.Infrastructure.Data.Seed;

public static class RoleSeeder
{
    public static async Task SeedRolesAsync(
        RoleManager<ApplicationRole> roleManager)
    {
        string[] roles =
        {
            "Student",
            "HousingOwner",
            "Provider",
            "Admin"
        };

        foreach (var roleName in roles)
        {
            bool roleExists = await roleManager.RoleExistsAsync(roleName);

            if (!roleExists)
            {
                var role = new ApplicationRole
                {
                    Name = roleName
                };

                var result = await roleManager.CreateAsync(role);

                if (!result.Succeeded)
                {
                    throw new Exception(
                        $"Failed to create role {roleName}: " +
                        string.Join(", ", result.Errors.Select(e => e.Description))
                    );
                }
            }
        }
    }
}