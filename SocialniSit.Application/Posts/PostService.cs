using SocialniSit.Domain.Entities;
using SocialniSit.Contracts.Posts;

namespace SocialniSit.Application.Posts;

public sealed class PostService(IPostRepository posts, IImageStorage images) : IPostService
{
    private const int MaxContentLength = 500;
    private const long MaxImageSize = 5 * 1024 * 1024;

    public Task<IReadOnlyList<PostListItem>> GetLatestAsync(CancellationToken cancellationToken = default)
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

    public async Task<PostEditDto?> GetOwnAsync(string userId, int id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return null;
        }

        var post = await posts.GetByIdAsync(id, cancellationToken);
        return post is not null && post.UserId == userId
            ? new PostEditDto(post.Id, post.Content, post.ImagePath)
            : null;
    }

    public Task<IReadOnlyList<PostListItem>> GetForYouAsync(string? excludedUserId, CancellationToken cancellationToken = default)
    {
        return posts.GetForYouAsync(excludedUserId, cancellationToken);
    }

    public Task<IReadOnlyList<PostListItem>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        return posts.GetByUserIdAsync(userId, cancellationToken);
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
        catch (Exception exception)
        {
            if (imagePath is not null)
            {
                try
                {
                    await images.DeleteAsync(imagePath, CancellationToken.None);
                }
                catch (Exception cleanupException)
                {
                    throw new AggregateException("Příspěvek ani nahraný obrázek se nepodařilo uložit nebo uklidit.", exception, cleanupException);
                }
            }

            if (exception is OperationCanceledException)
            {
                throw;
            }

            throw new PostCreationException(exception);
        }
    }

    public async Task<bool> UpdateAsync(int id, string content, CancellationToken cancellationToken = default)
    {
        return await UpdatePostAsync(id, content, ownerUserId: null, cancellationToken);
    }

    private async Task<bool> UpdatePostAsync(int id, string content, string? ownerUserId, CancellationToken cancellationToken)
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

        if (ownerUserId is not null && post.UserId != ownerUserId)
        {
            return false;
        }

        post.UpdateContent(content);
        await posts.UpdateAsync(post, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await DeletePostAsync(id, ownerUserId: null, cancellationToken);
    }

    private async Task<bool> DeletePostAsync(int id, string? ownerUserId, CancellationToken cancellationToken)
    {
        var post = await posts.GetByIdAsync(id, cancellationToken);
        if (post is null)
        {
            return false;
        }

        if (ownerUserId is not null && post.UserId != ownerUserId)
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

    public async Task<bool> UpdateOwnAsync(string userId, int id, string content, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("Uživatel je povinný.", nameof(userId));
        }

        return await UpdatePostAsync(id, content, userId, cancellationToken);
    }

    public async Task<bool> DeleteOwnAsync(string userId, int id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("Uživatel je povinný.", nameof(userId));
        }

        return await DeletePostAsync(id, userId, cancellationToken);
    }
}
