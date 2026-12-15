namespace SocialniSit.Domain.Entities;

public sealed class PostLike
{
    private PostLike()
    {
    }

    public PostLike(int postId, string userId)
    {
        if (postId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(postId));
        }

        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("Uživatel je povinný.", nameof(userId));
        }

        PostId = postId;
        UserId = userId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public int Id { get; private set; }

    public int PostId { get; private set; }

    public string? UserId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public Post Post { get; private set; } = null!;

    public void UpdateTarget(int postId, string userId)
    {
        if (postId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(postId));
        }

        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("Uživatel je povinný.", nameof(userId));
        }

        PostId = postId;
        UserId = userId;
    }
}
