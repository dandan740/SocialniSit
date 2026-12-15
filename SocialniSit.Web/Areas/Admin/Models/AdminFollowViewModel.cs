namespace SocialniSit.Web.Areas.Admin.Models;

public sealed record AdminFollowViewModel(int Id, string FollowerUserId, string FollowedUserId, DateTime CreatedAtUtc);
