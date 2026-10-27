namespace SocialniSit.Application.Profiles;

public sealed record UserProfileDto(
    int Id,
    string UserId,
    string DisplayName,
    string? Bio,
    string? City,
    string? AvatarPath,
    DateTime CreatedAtUtc);
