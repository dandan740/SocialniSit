namespace SocialniSit.Contracts.Posts;

public interface IUserFeedService
{
    Task<IReadOnlyList<PostDto>> GetFeedAsync(string userId, CancellationToken cancellationToken = default);
}
