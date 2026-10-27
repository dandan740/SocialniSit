using SocialniSit.Application.Follows;
using SocialniSit.Application.Posts;

namespace SocialniSit.Infrastructure.Posts;

public sealed class UserFeedService(IPostRepository postRepository, IFollowRepository followRepository) : IUserFeedService
{
    public async Task<IReadOnlyList<PostDto>> GetFeedAsync(string userId, CancellationToken cancellationToken = default)
    {
        var following = await followRepository.GetByFollowerAsync(userId, cancellationToken);
        var userIds = following
            .Select(follow => follow.FollowedUserId)
            .Append(userId)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        var posts = await postRepository.GetFeedAsync(userIds, cancellationToken);
        return posts
            .Select(post => new PostDto(post.Id, post.UserId, post.Content, post.ImagePath, post.CreatedAtUtc))
            .ToList();
    }
}
