using SocialniSit.Identity;

namespace SocialniSit.Domain.Entities;

public sealed class UserProfile
{
    private UserProfile()
    {
    }

    public UserProfile(string userId, string displayName)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("Uživatelské id je povinné.", nameof(userId));
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("Jméno je povinné.", nameof(displayName));
        }

        UserId = userId;
        DisplayName = displayName.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }

    public int Id { get; private set; }

    public string UserId { get; private set; } = string.Empty;

    public string DisplayName { get; private set; } = string.Empty;

    public string? Bio { get; private set; }

    public string? City { get; private set; }

    public string? AvatarPath { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public ApplicationUser User { get; private set; } = null!;

    public void Update(string displayName, string? bio, string? city)
    {
        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("Jméno je povinné.", nameof(displayName));
        }

        DisplayName = displayName.Trim();
        Bio = string.IsNullOrWhiteSpace(bio) ? null : bio.Trim();
        City = string.IsNullOrWhiteSpace(city) ? null : city.Trim();
    }

    public void SetAvatar(string? avatarPath)
    {
        AvatarPath = avatarPath;
    }
}
