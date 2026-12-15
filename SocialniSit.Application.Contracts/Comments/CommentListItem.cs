namespace SocialniSit.Contracts.Comments;

public sealed record CommentListItem(int Id, int PostId, string? UserId, string? AuthorUserName, string Content, DateTime CreatedAtUtc);
