using Microsoft.EntityFrameworkCore;
using SocialniSit.Contracts.Posts;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Infrastructure.Persistence;

public sealed class PostRepository : GenericRepository<Post, int>, IPostRepository
{
    private readonly PostDbContext dbContext;

    public PostRepository(PostDbContext dbContext) : base(dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyList<PostListItem>> GetLatestAsync(CancellationToken cancellationToken = default)
    {
        return await ProjectListItems(Entities
            .AsNoTracking()
            .OrderByDescending(post => post.CreatedAtUtc)
            .Take(100), cancellationToken);
    }

    public override async Task<IReadOnlyList<Post>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Entities
            .AsNoTracking()
            .OrderByDescending(post => post.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PostListItem>> GetFeedAsync(IReadOnlyList<string> userIds, CancellationToken cancellationToken = default)
    {
        if (userIds.Count == 0)
        {
            return [];
        }

        return await ProjectListItems(Entities
            .AsNoTracking()
            .Where(post => post.UserId != null && userIds.Contains(post.UserId))
            .OrderByDescending(post => post.CreatedAtUtc), cancellationToken);
    }

    public async Task<IReadOnlyList<PostListItem>> GetForYouAsync(string? excludedUserId, CancellationToken cancellationToken = default)
    {
        IQueryable<Post> query = Entities.AsNoTracking();

        if (excludedUserId != null)
        {
            query = query.Where(post => post.UserId != excludedUserId);
        }

        return await ProjectListItems(query
            .OrderByDescending(post => post.CreatedAtUtc)
            .Take(100), cancellationToken);
    }

    public async Task<IReadOnlyList<PostListItem>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await ProjectListItems(Entities
            .AsNoTracking()
            .Where(post => post.UserId == userId)
            .OrderByDescending(post => post.CreatedAtUtc)
            .Take(100), cancellationToken);
    }

    private async Task<IReadOnlyList<PostListItem>> ProjectListItems(IQueryable<Post> query, CancellationToken cancellationToken)
    {
        return await query
            .Select(post => new PostListItem(post.Id, post.UserId, post.Content, post.ImagePath, post.CreatedAtUtc, dbContext.Users
                .Where(user => user.Id == post.UserId)
                .Select(user => user.UserName)
                .FirstOrDefault()))
            .ToListAsync(cancellationToken);
    }
}
