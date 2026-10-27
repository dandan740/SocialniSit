namespace SocialniSit.Application.Profiles;

public interface IAvatarStorage
{
    Task<string> SaveAsync(Stream image, string fileName, CancellationToken cancellationToken = default);

    Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default);
}
