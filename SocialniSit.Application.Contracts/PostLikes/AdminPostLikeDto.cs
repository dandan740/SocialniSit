namespace SocialniSit.Contracts.PostLikes;

public sealed record AdminPostLikeDto(int Id, int PostId, string? UserId, DateTime CreatedAtUtc);
