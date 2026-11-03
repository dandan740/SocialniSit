using Microsoft.EntityFrameworkCore;
using SocialniSit.Application.Profiles;
using SocialniSit.Domain.Entities;
using SocialniSit.Infrastructure.Persistence;

namespace SocialniSit.Infrastructure.Profiles;

public sealed class UserProfileRepository(PostDbContext dbContext) : IUserProfileRepository
{
    public async Task<UserProfile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await dbContext.UserProfiles
            .AsNoTracking()
            .SingleOrDefaultAsync(profile => profile.UserId == userId, cancellationToken);
    }

    public async Task<IReadOnlyList<UserProfile>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.UserProfiles
            .AsNoTracking()
            .OrderBy(profile => profile.DisplayName)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(UserProfile profile, CancellationToken cancellationToken = default)
    {
        dbContext.UserProfiles.Add(profile);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(UserProfile profile, CancellationToken cancellationToken = default)
    {
        dbContext.UserProfiles.Update(profile);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(UserProfile profile, CancellationToken cancellationToken = default)
    {
        dbContext.UserProfiles.Remove(profile);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
