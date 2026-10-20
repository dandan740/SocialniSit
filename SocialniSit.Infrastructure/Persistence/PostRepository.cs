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

    public async Task AddAsync(Post post, CancellationToken cancellationToken = default)
    {
        dbContext.Posts.Add(post);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
