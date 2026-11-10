using Microsoft.EntityFrameworkCore;
using SocialniSit.Contracts.Follows;
using SocialniSit.Domain.Entities;
using SocialniSit.Infrastructure.Persistence;

namespace SocialniSit.Infrastructure.Follows;

public sealed class FollowRepository(PostDbContext dbContext) : GenericRepository<Follow, int>(dbContext), IFollowRepository
{
    public async Task<bool> IsFollowingAsync(string followerUserId, string followedUserId, CancellationToken cancellationToken = default)
    {
        return await Entities
            .AsNoTracking()
            .AnyAsync(follow => follow.FollowerUserId == followerUserId && follow.FollowedUserId == followedUserId, cancellationToken);
    }

    public async Task<IReadOnlyList<Follow>> GetByFollowerAsync(string followerUserId, CancellationToken cancellationToken = default)
    {
        return await Entities
            .AsNoTracking()
            .Where(follow => follow.FollowerUserId == followerUserId)
            .OrderByDescending(follow => follow.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public override async Task<IReadOnlyList<Follow>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Entities
            .AsNoTracking()
            .OrderByDescending(follow => follow.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Entities
            .Where(follow => follow.Id == id)
            .ExecuteDeleteAsync(cancellationToken) > 0;
    }
}
