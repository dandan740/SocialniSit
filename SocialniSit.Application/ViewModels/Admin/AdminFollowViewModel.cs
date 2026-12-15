namespace SocialniSit.Application.ViewModels.Admin;

public sealed record AdminFollowViewModel(int Id, string FollowerUserId, string FollowedUserId, DateTime CreatedAtUtc);
