namespace SocialniSit.Application.Follows;

public sealed record FollowDto(string FollowerUserId, string FollowedUserId, DateTime CreatedAtUtc);
