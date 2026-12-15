using SocialniSit.Contracts.Repositories;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Contracts.Posts;

public interface IPostRepository : IRepository<Post, int>
{
    Task<IReadOnlyList<PostListItem>> GetLatestAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PostListItem>> GetFeedAsync(IReadOnlyList<string> userIds, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PostListItem>> GetForYouAsync(string? excludedUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PostListItem>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
}
