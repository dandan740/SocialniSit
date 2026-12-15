using SocialniSit.Contracts.Follows;
using SocialniSit.Contracts.Posts;

namespace SocialniSit.Application.Posts;

public sealed class UserFeedService(IPostRepository postRepository, IFollowRepository followRepository) : IUserFeedService
{
    public async Task<IReadOnlyList<PostListItem>> GetFeedAsync(string userId, CancellationToken cancellationToken = default)
    {
        var following = await followRepository.GetByFollowerAsync(userId, cancellationToken);
        var userIds = following
            .Select(follow => follow.FollowedUserId)
            .Append(userId)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        return await postRepository.GetFeedAsync(userIds, cancellationToken);
    }
}
