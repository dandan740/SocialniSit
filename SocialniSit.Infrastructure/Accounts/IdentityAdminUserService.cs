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
        return await userManager.Users
            .AsNoTracking()
            .OrderBy(user => user.Email)
            .Select(user => new AdminUserDto(user.Id, user.Email, user.UserName, user.PhoneNumber))
            .ToListAsync(cancellationToken);
    }

    public async Task<AdminUserDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(id);
        return user is null ? null : new AdminUserDto(user.Id, user.Email, user.UserName, user.PhoneNumber);
    }

    public async Task<IReadOnlySet<string>> GetAdminIdsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var admins = await userManager.GetUsersInRoleAsync(IdentityRoles.Admin);
        return admins.Select(user => user.Id).ToHashSet(StringComparer.Ordinal);
    }

    public async Task<bool> IsAdminAsync(string id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(id);
        return user is not null && await userManager.IsInRoleAsync(user, IdentityRoles.Admin);
    }

    public async Task<AccountResult> UpdateAsync(
        string id,
        string email,
        string userName,
        string? phoneNumber,
        bool isAdmin,
        string currentAdminId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return AccountResult.Failure(["Uživatel nebyl nalezen."]);
        }

        var currentlyAdmin = await userManager.IsInRoleAsync(user, IdentityRoles.Admin);
        if (currentlyAdmin && !isAdmin)
        {
            if (string.Equals(id, currentAdminId, StringComparison.Ordinal))
            {
                return AccountResult.Failure(["Nemůžete odebrat vlastní roli správce."]);
            }

            var admins = await userManager.GetUsersInRoleAsync(IdentityRoles.Admin);
            if (admins.Count <= 1)
            {
                return AccountResult.Failure(["Nelze odebrat roli poslednímu správci."]);
            }
        }

        user.Email = email.Trim();
        user.UserName = userName.Trim();
        user.PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim();

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return AccountResult.Failure(result.Errors.Select(error => error.Description));
        }

        if (isAdmin && !currentlyAdmin)
        {
            result = await userManager.AddToRoleAsync(user, IdentityRoles.Admin);
        }
        else if (!isAdmin && currentlyAdmin)
        {
            result = await userManager.RemoveFromRoleAsync(user, IdentityRoles.Admin);
        }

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
}
