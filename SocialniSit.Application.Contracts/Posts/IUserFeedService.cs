using SocialniSit.Contracts.Posts;

namespace SocialniSit.Contracts.Posts;

public interface IUserFeedService
{
    Task<IReadOnlyList<PostListItem>> GetFeedAsync(string userId, CancellationToken cancellationToken = default);
}
