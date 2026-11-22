using SocialniSit.Contracts.Follows;
using SocialniSit.Contracts.Posts;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Infrastructure.Posts;

public sealed class UserFeedService(IPostRepository postRepository, IFollowRepository followRepository) : IUserFeedService
{
    public async Task<IReadOnlyList<Post>> GetFeedAsync(string userId, CancellationToken cancellationToken = default)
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
