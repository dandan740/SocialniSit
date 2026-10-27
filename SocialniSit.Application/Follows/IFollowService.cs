namespace SocialniSit.Application.Follows;

public interface IFollowService
{
    Task<bool> IsFollowingAsync(string followerUserId, string followedUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FollowDto>> GetFollowingAsync(string followerUserId, CancellationToken cancellationToken = default);

    Task ToggleFollowAsync(string followerUserId, string followedUserId, CancellationToken cancellationToken = default);
}
