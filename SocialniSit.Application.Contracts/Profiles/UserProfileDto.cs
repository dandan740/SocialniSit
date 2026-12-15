namespace SocialniSit.Contracts.Profiles;

public sealed record UserProfileDto(
    string UserId,
    string DisplayName,
    string? Bio,
    string? City,
    string? AvatarPath,
    DateTime CreatedAtUtc);
