namespace SocialniSit.Application.Accounts;

public sealed record AdminUserDto(
    string Id,
    string? Email,
    string? UserName,
    string? PhoneNumber,
    bool IsAdmin);
