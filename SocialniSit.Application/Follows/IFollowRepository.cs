using SocialniSit.Domain.Entities;

namespace SocialniSit.Application.Follows;

public interface IFollowRepository
{
    Task<bool> IsFollowingAsync(string followerUserId, string followedUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Follow>> GetByFollowerAsync(string followerUserId, CancellationToken cancellationToken = default);

    Task AddAsync(Follow follow, CancellationToken cancellationToken = default);

    Task RemoveAsync(Follow follow, CancellationToken cancellationToken = default);
}
