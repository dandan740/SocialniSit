namespace SocialniSit.Application.Posts;

public interface IImageStorage
{
    Task<string> SaveAsync(Stream image, string fileName, CancellationToken cancellationToken = default);

    Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default);
}
