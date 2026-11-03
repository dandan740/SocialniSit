namespace SocialniSit.Application.Follows;

public sealed record FollowDto(int Id, string FollowerUserId, string FollowedUserId, DateTime CreatedAtUtc);
