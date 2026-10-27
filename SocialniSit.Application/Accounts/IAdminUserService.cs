namespace SocialniSit.Application.Accounts;

public interface IAdminUserService
{
    Task<IReadOnlyList<AdminUserDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<AdminUserDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    Task<AccountResult> UpdateAsync(
        string id,
        string email,
        string userName,
        string? phoneNumber,
        CancellationToken cancellationToken = default);

    Task<AccountResult> DeleteAsync(
        string id,
        string currentAdminId,
        CancellationToken cancellationToken = default);
}
