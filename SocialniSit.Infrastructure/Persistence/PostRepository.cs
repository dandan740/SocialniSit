using Microsoft.EntityFrameworkCore;
using SocialniSit.Application.Posts;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Infrastructure.Persistence;

public sealed class PostRepository(PostDbContext dbContext) : IPostRepository
{
    public async Task<IReadOnlyList<Post>> GetLatestAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Posts
            .AsNoTracking()
            .OrderByDescending(post => post.CreatedAtUtc)
            .Take(100)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Post>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Posts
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

        return await dbContext.Posts
            .AsNoTracking()
            .Where(post => post.UserId != null && userIds.Contains(post.UserId))
            .OrderByDescending(post => post.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<Post?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return dbContext.Posts.SingleOrDefaultAsync(post => post.Id == id, cancellationToken);
    }

    public async Task AddAsync(Post post, CancellationToken cancellationToken = default)
    {
        dbContext.Posts.Add(post);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Post post, CancellationToken cancellationToken = default)
    {
        dbContext.Posts.Update(post);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Post post, CancellationToken cancellationToken = default)
    {
        dbContext.Posts.Remove(post);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
