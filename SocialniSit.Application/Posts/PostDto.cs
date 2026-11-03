namespace SocialniSit.Application.Posts;

public sealed record PostDto(int Id, string? UserId, string Content, string? ImagePath, DateTime CreatedAtUtc);
