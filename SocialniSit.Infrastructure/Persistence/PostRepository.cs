using Microsoft.EntityFrameworkCore;
using SocialniSit.Contracts.Posts;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Infrastructure.Persistence;

public sealed class PostRepository(PostDbContext dbContext) : GenericRepository<Post, int>(dbContext), IPostRepository
{
    public async Task<IReadOnlyList<Post>> GetLatestAsync(CancellationToken cancellationToken = default)
    {
        return await Entities
            .AsNoTracking()
            .OrderByDescending(post => post.CreatedAtUtc)
            .Take(100)
            .ToListAsync(cancellationToken);
    }

    public override async Task<IReadOnlyList<Post>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Entities
            .AsNoTracking()
            .OrderByDescending(post => post.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Post>> GetFeedAsync(IReadOnlyList<string> userIds, CancellationToken cancellationToken = default)
    {
        if (userIds.Count == 0)
        {
            return [];
        }

        return await Entities
            .AsNoTracking()
            .Where(post => post.UserId != null && userIds.Contains(post.UserId))
            .OrderByDescending(post => post.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }
}
