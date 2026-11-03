namespace SocialniSit.Application.Follows;

public interface IFollowService
{
    Task<bool> IsFollowingAsync(string followerUserId, string followedUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FollowDto>> GetFollowingAsync(string followerUserId, CancellationToken cancellationToken = default);

    Task ToggleFollowAsync(string followerUserId, string followedUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FollowDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<FollowDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, string followerUserId, string followedUserId, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
