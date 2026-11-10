using SocialniSit.Identity;

namespace SocialniSit.Domain.Entities;

public sealed class Follow
{
    private Follow()
    {
    }

    public Follow(string followerUserId, string followedUserId)
    {
        if (string.IsNullOrWhiteSpace(followerUserId))
        {
            throw new ArgumentException("Follower je povinný.", nameof(followerUserId));
        }

        if (string.IsNullOrWhiteSpace(followedUserId))
        {
            throw new ArgumentException("Sledovaný uživatel je povinný.", nameof(followedUserId));
        }

        if (string.Equals(followerUserId, followedUserId, StringComparison.Ordinal))
        {
            throw new ArgumentException("Uživatel nemůže sledovat sám sebe.", nameof(followedUserId));
        }

        FollowerUserId = followerUserId;
        FollowedUserId = followedUserId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public int Id { get; private set; }

    public string FollowerUserId { get; private set; } = string.Empty;

    public string FollowedUserId { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    public ApplicationUser Follower { get; private set; } = null!;

    public ApplicationUser Followed { get; private set; } = null!;

    public void UpdateUsers(string followerUserId, string followedUserId)
    {
        if (string.IsNullOrWhiteSpace(followerUserId))
        {
            throw new ArgumentException("Follower je povinný.", nameof(followerUserId));
        }

        if (string.IsNullOrWhiteSpace(followedUserId))
        {
            throw new ArgumentException("Sledovaný uživatel je povinný.", nameof(followedUserId));
        }

        if (string.Equals(followerUserId, followedUserId, StringComparison.Ordinal))
        {
            throw new ArgumentException("Uživatel nemůže sledovat sám sebe.", nameof(followedUserId));
        }

        FollowerUserId = followerUserId;
        FollowedUserId = followedUserId;
    }
}
