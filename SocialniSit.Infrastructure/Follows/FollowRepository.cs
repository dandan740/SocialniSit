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

    public async Task<IReadOnlyList<Follow>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Follows
            .AsNoTracking()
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

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Follows
            .Where(follow => follow.Id == id)
            .ExecuteDeleteAsync(cancellationToken) > 0;
    }

    public Task<Follow?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return dbContext.Follows.SingleOrDefaultAsync(follow => follow.Id == id, cancellationToken);
    }

    public async Task UpdateAsync(Follow follow, CancellationToken cancellationToken = default)
    {
        dbContext.Follows.Update(follow);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
