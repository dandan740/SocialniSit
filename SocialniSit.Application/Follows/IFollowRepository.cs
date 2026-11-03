using SocialniSit.Domain.Entities;

namespace SocialniSit.Application.Follows;

public interface IFollowRepository
{
    Task<bool> IsFollowingAsync(string followerUserId, string followedUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Follow>> GetByFollowerAsync(string followerUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Follow>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Follow?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Follow follow, CancellationToken cancellationToken = default);

    Task UpdateAsync(Follow follow, CancellationToken cancellationToken = default);

    Task RemoveAsync(Follow follow, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
