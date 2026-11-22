using SocialniSit.Domain.Entities;

namespace SocialniSit.Contracts.Follows;

public interface IFollowService
{
    Task<bool> IsFollowingAsync(string followerUserId, string followedUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Follow>> GetFollowingAsync(string followerUserId, CancellationToken cancellationToken = default);

    Task ToggleFollowAsync(string followerUserId, string followedUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Follow>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Follow?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, string followerUserId, string followedUserId, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
