using SocialniSit.Domain.Entities;
using SocialniSit.Contracts.Posts;

namespace SocialniSit.Application.Posts;

public sealed class PostService(IPostRepository posts, IImageStorage images) : IPostService
{
    private const int MaxContentLength = 500;
    private const long MaxImageSize = 5 * 1024 * 1024;

    public Task<IReadOnlyList<Post>> GetLatestAsync(CancellationToken cancellationToken = default)
    {
        return posts.GetLatestAsync(cancellationToken);
    }

    public Task<IReadOnlyList<Post>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return posts.GetAllAsync(cancellationToken);
    }

    public Task<Post?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return posts.GetByIdAsync(id, cancellationToken);
    }

    public async Task CreateAsync(string userId, string content, Stream? image, string? imageFileName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("Uživatel je povinný.", nameof(userId));
        }

        content = content?.Trim() ?? string.Empty;
        if (content.Length is 0 or > MaxContentLength)
        {
            throw new ArgumentException($"Text příspěvku musí mít 1 až {MaxContentLength} znaků.", nameof(content));
        }

        if (image is not null && (string.IsNullOrWhiteSpace(imageFileName) || !image.CanSeek || image.Length > MaxImageSize))
        {
            throw new ArgumentException("Obrázek musí být platný a nesmí být větší než 5 MB.", nameof(image));
        }

        var post = new Post(userId, content);
        string? imagePath = null;
        if (image is not null)
        {
            imagePath = await images.SaveAsync(image, imageFileName!, cancellationToken);
            post.SetImagePath(imagePath);
        }

        try
        {
            await posts.AddAsync(post, cancellationToken);
        }
        catch
        {
            if (imagePath is not null)
            {
                await images.DeleteAsync(imagePath, cancellationToken);
            }

            throw;
        }
    }

    public async Task<bool> UpdateAsync(int id, string content, CancellationToken cancellationToken = default)
    {
        content = content?.Trim() ?? string.Empty;
        if (content.Length is 0 or > MaxContentLength)
        {
            throw new ArgumentException($"Text příspěvku musí mít 1 až {MaxContentLength} znaků.", nameof(content));
        }

        var post = await posts.GetByIdAsync(id, cancellationToken);
        if (post is null)
        {
            return false;
        }

        post.UpdateContent(content);
        await posts.UpdateAsync(post, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var post = await posts.GetByIdAsync(id, cancellationToken);
        if (post is null)
        {
            return false;
        }

        await posts.DeleteAsync(post, cancellationToken);
        if (!string.IsNullOrWhiteSpace(post.ImagePath))
        {
            await images.DeleteAsync(post.ImagePath, cancellationToken);
        }

        return true;
    }
}
