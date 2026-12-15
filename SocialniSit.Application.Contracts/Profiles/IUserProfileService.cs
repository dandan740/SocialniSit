namespace SocialniSit.Contracts.Profiles;

public interface IUserProfileService
{
    Task<UserProfileDto?> GetForCurrentUserAsync(string userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserProfileDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<UserProfileDto?> GetPublicProfileAsync(string userId, CancellationToken cancellationToken = default);

    Task<UserProfileDto> UpsertAsync(
        string userId,
        string displayName,
        string? bio,
        string? city,
        Stream? avatar,
        string? avatarFileName,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(string userId, CancellationToken cancellationToken = default);

    Task<bool> RemoveAvatarAsync(string userId, CancellationToken cancellationToken = default);
}
