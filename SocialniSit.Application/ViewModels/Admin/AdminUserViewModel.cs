namespace SocialniSit.Application.ViewModels.Admin;

public sealed class AdminUserViewModel
{
    public string Id { get; init; } = string.Empty;

    public string? Email { get; init; }

    public string? UserName { get; init; }

    public string? PhoneNumber { get; init; }

    public bool IsAdmin { get; init; }
}
