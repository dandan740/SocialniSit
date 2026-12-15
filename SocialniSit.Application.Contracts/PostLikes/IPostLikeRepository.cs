using SocialniSit.Contracts.Repositories;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Contracts.PostLikes;

public interface IPostLikeRepository : IRepository<PostLike, int>
{
    Task<bool> ExistsAsync(int postId, string userId, int exceptId, CancellationToken cancellationToken = default);

    Task<PostLike?> GetByPostAndUserAsync(int postId, string userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PostLikeSummary>> GetSummariesAsync(IReadOnlyList<int> postIds, string? userId, CancellationToken cancellationToken = default);
}
