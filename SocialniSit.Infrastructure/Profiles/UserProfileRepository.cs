using Microsoft.EntityFrameworkCore;
using SocialniSit.Contracts.Profiles;
using SocialniSit.Domain.Entities;
using SocialniSit.Infrastructure.Persistence;

namespace SocialniSit.Infrastructure.Profiles;

public sealed class UserProfileRepository(PostDbContext dbContext) : GenericRepository<UserProfile, int>(dbContext), IUserProfileRepository
{
    public async Task<UserProfile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await Entities
            .AsNoTracking()
            .SingleOrDefaultAsync(profile => profile.UserId == userId, cancellationToken);
    }

    public override async Task<IReadOnlyList<UserProfile>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Entities
            .AsNoTracking()
            .OrderBy(profile => profile.DisplayName)
            .ToListAsync(cancellationToken);
    }
}
