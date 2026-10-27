using SocialniSit.Application.Follows;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Infrastructure.Follows;

public sealed class FollowService(IFollowRepository repository) : IFollowService
{
    public Task<bool> IsFollowingAsync(string followerUserId, string followedUserId, CancellationToken cancellationToken = default)
    {
        return repository.IsFollowingAsync(followerUserId, followedUserId, cancellationToken);
    }

    public async Task<IReadOnlyList<FollowDto>> GetFollowingAsync(string followerUserId, CancellationToken cancellationToken = default)
    {
        var follows = await repository.GetByFollowerAsync(followerUserId, cancellationToken);
        return follows
            .Select(follow => new FollowDto(follow.FollowerUserId, follow.FollowedUserId, follow.CreatedAtUtc))
            .ToList();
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

        await repository.RemoveAsync(relation, cancellationToken);
    }
}
