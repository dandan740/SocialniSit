using SocialniSit.Contracts.Profiles;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Infrastructure.Profiles;

public sealed class UserProfileService(
    IUserProfileRepository repository,
    IAvatarStorage storage) : IUserProfileService
{
    private const int MaxDisplayNameLength = 60;
    private const int MaxBioLength = 300;
    private const int MaxCityLength = 80;
    private const long MaxAvatarSize = 2 * 1024 * 1024;

    public Task<UserProfile?> GetForCurrentUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        return repository.GetByUserIdAsync(userId, cancellationToken);
    }

    public Task<IReadOnlyList<UserProfile>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return repository.GetAllAsync(cancellationToken);
    }

    public Task<UserProfile?> GetPublicProfileAsync(string userId, CancellationToken cancellationToken = default)
    {
        return repository.GetByUserIdAsync(userId, cancellationToken);
    }

    public async Task<UserProfile> UpsertAsync(
        string userId,
        string displayName,
        string? bio,
        string? city,
        Stream? avatar,
        string? avatarFileName,
        CancellationToken cancellationToken = default)
    {
        displayName = displayName?.Trim() ?? string.Empty;
        bio = bio?.Trim();
        city = city?.Trim();

        if (string.IsNullOrWhiteSpace(displayName) || displayName.Length > MaxDisplayNameLength)
        {
            throw new ArgumentException($"Jméno musí mít 1 až {MaxDisplayNameLength} znaků.", nameof(displayName));
        }

        if (!string.IsNullOrWhiteSpace(bio) && bio.Length > MaxBioLength)
        {
            throw new ArgumentException($"Bio nesmí být delší než {MaxBioLength} znaků.", nameof(bio));
        }

        if (!string.IsNullOrWhiteSpace(city) && city.Length > MaxCityLength)
        {
            throw new ArgumentException($"Město nesmí být delší než {MaxCityLength} znaků.", nameof(city));
        }

        var existing = await repository.GetByUserIdAsync(userId, cancellationToken);
        var currentAvatar = existing?.AvatarPath;

        if (avatar is not null)
        {
            if (string.IsNullOrWhiteSpace(avatarFileName) || avatar.Length > MaxAvatarSize)
            {
                throw new ArgumentException("Profilový obrázek musí být menší než 2 MB.", nameof(avatar));
            }

            var newAvatar = await storage.SaveAsync(avatar, avatarFileName, cancellationToken);
            if (existing is null)
            {
                var profile = new UserProfile(userId, displayName)
                {
                    // initialization is done via setters below
                };
                profile.Update(displayName, bio, city);
                profile.SetAvatar(newAvatar);
                await repository.AddAsync(profile, cancellationToken);
                return profile;
            }

            existing.Update(displayName, bio, city);
            if (!string.IsNullOrWhiteSpace(existing.AvatarPath) && !string.Equals(existing.AvatarPath, newAvatar, StringComparison.Ordinal))
            {
                await storage.DeleteAsync(existing.AvatarPath, cancellationToken);
            }

            existing.SetAvatar(newAvatar);
            await repository.UpdateAsync(existing, cancellationToken);
            return existing;
        }

        if (existing is null)
        {
            var profile = new UserProfile(userId, displayName);
            profile.Update(displayName, bio, city);
            await repository.AddAsync(profile, cancellationToken);
            return profile;
        }

        existing.Update(displayName, bio, city);
        if (string.IsNullOrWhiteSpace(currentAvatar) == false && string.IsNullOrWhiteSpace(existing.AvatarPath))
        {
            await storage.DeleteAsync(currentAvatar, cancellationToken);
        }

        await repository.UpdateAsync(existing, cancellationToken);
        return existing;
    }

    public async Task<bool> DeleteAsync(string userId, CancellationToken cancellationToken = default)
    {
        var profile = await repository.GetByUserIdAsync(userId, cancellationToken);
        if (profile is null)
        {
            return false;
        }

        await repository.DeleteAsync(profile, cancellationToken);
        if (!string.IsNullOrWhiteSpace(profile.AvatarPath))
        {
            await storage.DeleteAsync(profile.AvatarPath, cancellationToken);
        }

        return true;
    }
}
