namespace SocialniSit.Domain.Entities;

public sealed class Post
{
    private Post()
    {
    }

    public Post(string userId, string content)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("Uživatel je povinný.", nameof(userId));
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("Obsah příspěvku nesmí být prázdný.", nameof(content));
        }

        UserId = userId;
        Content = content.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }

    public int Id { get; private set; }

    public string UserId { get; private set; } = string.Empty;

    public string Content { get; private set; } = string.Empty;

    public string? ImagePath { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public void SetImagePath(string? imagePath)
    {
        ImagePath = imagePath;
    }

    public void UpdateContent(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("Obsah příspěvku nesmí být prázdný.", nameof(content));
        }

        Content = content.Trim();
    }
}
