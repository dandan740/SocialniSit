using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SocialniSit.Identity;

namespace SocialniSit.Infrastructure.Identity;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        await using var scope = services.CreateAsyncScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await EnsureRoleAsync(roleManager, IdentityRoles.User);
        await EnsureRoleAsync(roleManager, IdentityRoles.Admin);

        var email = configuration["Admin:Email"];
        var password = configuration["Admin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new ApplicationUser { UserName = email, Email = email };
            var createResult = await userManager.CreateAsync(admin, password);
            EnsureSuccess(createResult, "Nelze vytvořit účet správce.");
        }

        if (!await userManager.IsInRoleAsync(admin, IdentityRoles.Admin))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, IdentityRoles.Admin);
            EnsureSuccess(roleResult, "Nelze přiřadit roli správce.");
        }
    }

    private static async Task EnsureRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var result = await roleManager.CreateAsync(new IdentityRole(roleName));
            EnsureSuccess(result, $"Nelze vytvořit roli {roleName}.");
        }
    }

    private static void EnsureSuccess(IdentityResult result, string message)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"{message} {string.Join(" ", result.Errors.Select(error => error.Description))}");
        }
    }
}
