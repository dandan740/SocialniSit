using SocialniSit.Domain.Entities;

namespace SocialniSit.Contracts.Profiles;

public interface IUserProfileService
{
    Task<UserProfile?> GetForCurrentUserAsync(string userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserProfile>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<UserProfile?> GetPublicProfileAsync(string userId, CancellationToken cancellationToken = default);

    Task<UserProfile> UpsertAsync(
        string userId,
        string displayName,
        string? bio,
        string? city,
        Stream? avatar,
        string? avatarFileName,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(string userId, CancellationToken cancellationToken = default);
}
