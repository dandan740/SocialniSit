namespace SocialniSit.Application.Posts;

public interface IUserFeedService
{
    Task<IReadOnlyList<PostDto>> GetFeedAsync(string userId, CancellationToken cancellationToken = default);
}
