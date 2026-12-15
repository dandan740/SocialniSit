using Microsoft.EntityFrameworkCore;
using SocialniSit.Contracts.PostLikes;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Infrastructure.Persistence;

public sealed class PostLikeRepository(PostDbContext dbContext) : GenericRepository<PostLike, int>(dbContext), IPostLikeRepository
{
    public Task<bool> ExistsAsync(int postId, string userId, int exceptId, CancellationToken cancellationToken = default)
    {
        return Entities.AsNoTracking().AnyAsync(
            like => like.Id != exceptId && like.PostId == postId && like.UserId == userId,
            cancellationToken);
    }

    public Task<PostLike?> GetByPostAndUserAsync(int postId, string userId, CancellationToken cancellationToken = default)
    {
        return Entities.SingleOrDefaultAsync(
            like => like.PostId == postId && like.UserId == userId,
            cancellationToken);
    }

    public async Task<IReadOnlyList<PostLikeSummary>> GetSummariesAsync(IReadOnlyList<int> postIds, string? userId, CancellationToken cancellationToken = default)
    {
        return await Entities
            .AsNoTracking()
            .Where(like => postIds.Contains(like.PostId))
            .GroupBy(like => like.PostId)
            .Select(group => new PostLikeSummary(
                group.Key,
                group.Count(),
                userId != null && group.Any(like => like.UserId == userId)))
            .ToListAsync(cancellationToken);
    }
}
