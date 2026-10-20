namespace SocialniSit.Domain.Entities;

public sealed class Post
{
    private Post()
    {
    }

    public Post(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("Obsah příspěvku nesmí být prázdný.", nameof(content));
        }

        Content = content.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }

    public int Id { get; private set; }

    public string Content { get; private set; } = string.Empty;

    public string? ImagePath { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public void SetImagePath(string? imagePath)
    {
        ImagePath = imagePath;
    }
}
