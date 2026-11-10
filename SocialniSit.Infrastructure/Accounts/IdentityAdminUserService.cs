using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SocialniSit.Contracts.Accounts;
using SocialniSit.Identity;
using SocialniSit.Infrastructure.Identity;

namespace SocialniSit.Infrastructure.Accounts;

public sealed class IdentityAdminUserService(UserManager<ApplicationUser> userManager) : IAdminUserService
{
    public async Task<IReadOnlyList<AdminUserDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await userManager.Users
            .AsNoTracking()
            .OrderBy(user => user.Email)
            .ToListAsync(cancellationToken);
        var admins = await userManager.GetUsersInRoleAsync(IdentityRoles.Admin);
        var adminIds = admins.Select(user => user.Id).ToHashSet(StringComparer.Ordinal);

        return users
            .Select(user => Map(user, adminIds.Contains(user.Id)))
            .ToList();
    }

    public async Task<AdminUserDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return null;
        }

        return Map(user, await userManager.IsInRoleAsync(user, IdentityRoles.Admin));
    }

    public async Task<AccountResult> UpdateAsync(
        string id,
        string email,
        string userName,
        string? phoneNumber,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return AccountResult.Failure(["Uživatel nebyl nalezen."]);
        }

        user.Email = email.Trim();
        user.UserName = userName.Trim();
        user.PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim();

        var result = await userManager.UpdateAsync(user);
        return result.Succeeded
            ? AccountResult.Success()
            : AccountResult.Failure(result.Errors.Select(error => error.Description));
    }

    public async Task<AccountResult> DeleteAsync(
        string id,
        string currentAdminId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.Equals(id, currentAdminId, StringComparison.Ordinal))
        {
            return AccountResult.Failure(["Nelze smazat vlastní účet správce."]);
        }

        var user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return AccountResult.Failure(["Uživatel nebyl nalezen."]);
        }

        if (await userManager.IsInRoleAsync(user, IdentityRoles.Admin))
        {
            var admins = await userManager.GetUsersInRoleAsync(IdentityRoles.Admin);
            if (admins.Count <= 1)
            {
                return AccountResult.Failure(["Nelze smazat posledního správce."]);
            }
        }

        var result = await userManager.DeleteAsync(user);
        return result.Succeeded
            ? AccountResult.Success()
            : AccountResult.Failure(result.Errors.Select(error => error.Description));
    }

    private static AdminUserDto Map(ApplicationUser user, bool isAdmin)
    {
        return new AdminUserDto(user.Id, user.Email, user.UserName, user.PhoneNumber, isAdmin);
    }
}
