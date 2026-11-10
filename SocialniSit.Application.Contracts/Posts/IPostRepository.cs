using SocialniSit.Contracts.Repositories;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Contracts.Posts;

public interface IPostRepository : IRepository<Post, int>
{
    Task<IReadOnlyList<Post>> GetLatestAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Post>> GetFeedAsync(IReadOnlyList<string> userIds, CancellationToken cancellationToken = default);
}
