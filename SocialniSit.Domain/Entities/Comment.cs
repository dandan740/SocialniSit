namespace SocialniSit.Domain.Entities;

public sealed class Comment
{
    private Comment()
    {
    }

    public Comment(int postId, string userId, string content)
    {
        if (postId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(postId));
        }

        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("Uživatel je povinný.", nameof(userId));
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("Text komentáře nesmí být prázdný.", nameof(content));
        }

        var normalizedContent = content.Trim();
        if (normalizedContent.Length > 1000)
        {
            throw new ArgumentException("Komentář nesmí být delší než 1000 znaků.", nameof(content));
        }

        PostId = postId;
        UserId = userId;
        Content = normalizedContent;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public int Id { get; private set; }

    public int PostId { get; private set; }

    public string? UserId { get; private set; }

    public string Content { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    public Post Post { get; private set; } = null!;

    public void UpdateContent(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("Text komentáře nesmí být prázdný.", nameof(content));
        }

        var normalizedContent = content.Trim();
        if (normalizedContent.Length > 1000)
        {
            throw new ArgumentException("Komentář nesmí být delší než 1000 znaků.", nameof(content));
        }

        Content = normalizedContent;
    }
}
