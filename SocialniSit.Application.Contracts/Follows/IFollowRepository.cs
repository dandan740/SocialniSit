using SocialniSit.Contracts.Repositories;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Contracts.Follows;

public interface IFollowRepository : IRepository<Follow, int>
{
    Task<bool> IsFollowingAsync(string followerUserId, string followedUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Follow>> GetByFollowerAsync(string followerUserId, CancellationToken cancellationToken = default);

    Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken = default);
}
