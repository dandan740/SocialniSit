using Microsoft.EntityFrameworkCore;
using SocialniSit.Application.Follows;
using SocialniSit.Domain.Entities;
using SocialniSit.Infrastructure.Persistence;

namespace SocialniSit.Infrastructure.Follows;

public sealed class FollowRepository(PostDbContext dbContext) : IFollowRepository
{
    public async Task<bool> IsFollowingAsync(string followerUserId, string followedUserId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Follows
            .AsNoTracking()
            .AnyAsync(follow => follow.FollowerUserId == followerUserId && follow.FollowedUserId == followedUserId, cancellationToken);
    }

    public async Task<IReadOnlyList<Follow>> GetByFollowerAsync(string followerUserId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Follows
            .AsNoTracking()
            .Where(follow => follow.FollowerUserId == followerUserId)
            .OrderByDescending(follow => follow.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Follow follow, CancellationToken cancellationToken = default)
    {
        dbContext.Follows.Add(follow);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(Follow follow, CancellationToken cancellationToken = default)
    {
        dbContext.Follows.Remove(follow);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
