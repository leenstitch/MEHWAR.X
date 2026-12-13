using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using MEHWAR.Core.Entities.Identity;
namespace MEHWAR.Infrastructure.Data.Seed;

public static class AdminSeeder
{
    public static async Task SeedAdminAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
    {
        string? email = configuration["AdminSeed:Email"];
        string? password = configuration["AdminSeed:Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Admin seed credentials are missing."
            );
        }

        var admin = await userManager.FindByEmailAsync(email);

        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = "Platform Admin",
                EmailConfirmed = true,
                IsActive = true
            };

            var result = await userManager.CreateAsync(admin, password);

            if (!result.Succeeded)
            {
                throw new Exception(
                    "Failed to create Admin: " +
                    string.Join(", ", result.Errors.Select(e => e.Description))
                );
            }
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, "Admin");

            if (!roleResult.Succeeded)
            {
                throw new Exception(
                    "Failed to assign Admin role: " +
                    string.Join(", ", roleResult.Errors.Select(e => e.Description))
                );
            }
        }
    }
}