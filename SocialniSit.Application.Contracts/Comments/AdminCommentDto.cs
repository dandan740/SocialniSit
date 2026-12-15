namespace SocialniSit.Contracts.Comments;

public sealed record AdminCommentDto(int Id, int PostId, string? UserId, string Content, DateTime CreatedAtUtc);
