using SocialniSit.Contracts.Follows;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Infrastructure.Follows;

public sealed class FollowService(IFollowRepository repository) : IFollowService
{
    public Task<bool> IsFollowingAsync(string followerUserId, string followedUserId, CancellationToken cancellationToken = default)
    {
        return repository.IsFollowingAsync(followerUserId, followedUserId, cancellationToken);
    }

    public Task<IReadOnlyList<Follow>> GetFollowingAsync(string followerUserId, CancellationToken cancellationToken = default)
    {
        return repository.GetByFollowerAsync(followerUserId, cancellationToken);
    }

    public Task<IReadOnlyList<Follow>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return repository.GetAllAsync(cancellationToken);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return repository.DeleteByIdAsync(id, cancellationToken);
    }

    public async Task ToggleFollowAsync(string followerUserId, string followedUserId, CancellationToken cancellationToken = default)
    {
        if (string.Equals(followerUserId, followedUserId, StringComparison.Ordinal))
        {
            return;
        }

        var existing = await repository.GetByFollowerAsync(followerUserId, cancellationToken);
        var relation = existing.FirstOrDefault(follow => follow.FollowedUserId == followedUserId);

        if (relation is null)
        {
            await repository.AddAsync(new Follow(followerUserId, followedUserId), cancellationToken);
            return;
        }

        await repository.DeleteAsync(relation, cancellationToken);
    }

    public Task<Follow?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return repository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<bool> UpdateAsync(int id, string followerUserId, string followedUserId, CancellationToken cancellationToken = default)
    {
        var follow = await repository.GetByIdAsync(id, cancellationToken);
        if (follow is null)
        {
            return false;
        }

        var changesUsers = !string.Equals(follow.FollowerUserId, followerUserId, StringComparison.Ordinal)
            || !string.Equals(follow.FollowedUserId, followedUserId, StringComparison.Ordinal);
        if (changesUsers && await repository.IsFollowingAsync(followerUserId, followedUserId, cancellationToken))
        {
            return false;
        }

        follow.UpdateUsers(followerUserId, followedUserId);
        await repository.UpdateAsync(follow, cancellationToken);
        return true;
    }
}
