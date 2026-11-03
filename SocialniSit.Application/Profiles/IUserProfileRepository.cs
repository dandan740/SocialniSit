using SocialniSit.Domain.Entities;

namespace SocialniSit.Application.Profiles;

public interface IUserProfileRepository
{
    Task<UserProfile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserProfile>> GetAllAsync(CancellationToken cancellationToken = default);

    Task AddAsync(UserProfile profile, CancellationToken cancellationToken = default);

    Task UpdateAsync(UserProfile profile, CancellationToken cancellationToken = default);

    Task DeleteAsync(UserProfile profile, CancellationToken cancellationToken = default);
}

