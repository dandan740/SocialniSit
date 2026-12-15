namespace SocialniSit.Contracts.Accounts;

public interface IAdminUserService
{
    Task<IReadOnlyList<AdminUserDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<AdminUserDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    Task<IReadOnlySet<string>> GetAdminIdsAsync(CancellationToken cancellationToken = default);

    Task<bool> IsAdminAsync(string id, CancellationToken cancellationToken = default);

    Task<AccountResult> UpdateAsync(
        string id,
        string email,
        string userName,
        string? phoneNumber,
        bool isAdmin,
        string currentAdminId,
        CancellationToken cancellationToken = default);

    Task<AccountResult> DeleteAsync(
        string id,
        string currentAdminId,
        CancellationToken cancellationToken = default);
}
