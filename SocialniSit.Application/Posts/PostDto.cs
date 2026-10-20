namespace SocialniSit.Application.Posts;

public sealed record PostDto(int Id, string Content, string? ImagePath, DateTime CreatedAtUtc);
