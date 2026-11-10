using SocialniSit.Contracts.Repositories;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Contracts.Profiles;

public interface IUserProfileRepository : IRepository<UserProfile, int>
{
    Task<UserProfile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
}
