using SocialniSit.Domain.Entities;

namespace SocialniSit.Contracts.Posts;

public interface IUserFeedService
{
    Task<IReadOnlyList<Post>> GetFeedAsync(string userId, CancellationToken cancellationToken = default);
}
