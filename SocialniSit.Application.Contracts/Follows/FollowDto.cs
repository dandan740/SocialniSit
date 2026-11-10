namespace SocialniSit.Contracts.Follows;

public sealed record FollowDto(int Id, string FollowerUserId, string FollowedUserId, DateTime CreatedAtUtc);
