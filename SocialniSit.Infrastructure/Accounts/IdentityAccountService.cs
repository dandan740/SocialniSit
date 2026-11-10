using Microsoft.AspNetCore.Identity;
using SocialniSit.Contracts.Accounts;
using SocialniSit.Identity;
using SocialniSit.Infrastructure.Identity;

namespace SocialniSit.Infrastructure.Accounts;

public sealed class IdentityAccountService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : IAccountService
{
    public async Task<AccountResult> RegisterAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = new ApplicationUser
        {
            UserName = email.Trim(),
            Email = email.Trim()
        };

        var createResult = await userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            return AccountResult.Failure(createResult.Errors.Select(error => error.Description));
        }

        var roleResult = await userManager.AddToRoleAsync(user, IdentityRoles.User);
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            return AccountResult.Failure(roleResult.Errors.Select(error => error.Description));
        }

        return AccountResult.Success();
    }

    public async Task<AccountResult> SignInAsync(string email, string password, bool rememberMe, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var result = await signInManager.PasswordSignInAsync(email.Trim(), password, rememberMe, lockoutOnFailure: true);
        return result.Succeeded
            ? AccountResult.Success()
            : AccountResult.Failure(["Neplatný e-mail nebo heslo."]);
    }

    public Task SignOutAsync() => signInManager.SignOutAsync();
}
