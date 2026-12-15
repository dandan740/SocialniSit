namespace SocialniSit.Contracts.Posts;

public sealed record PostListItem(
    int Id,
    string? UserId,
    string Content,
    string? ImagePath,
    DateTime CreatedAtUtc,
    string? AuthorUserName);
