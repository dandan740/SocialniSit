using SocialniSit.Domain.Entities;

namespace SocialniSit.Application.Posts;

public sealed class PostService(IPostRepository posts, IImageStorage images) : IPostService
{
    private const int MaxContentLength = 500;
    private const long MaxImageSize = 5 * 1024 * 1024;

    public async Task<IReadOnlyList<PostDto>> GetLatestAsync(CancellationToken cancellationToken = default)
    {
        var postsList = await posts.GetLatestAsync(cancellationToken);
        return postsList
            .Select(post => new PostDto(post.Id, post.Content, post.ImagePath, post.CreatedAtUtc))
            .ToList();
    }

    public async Task CreateAsync(string content, Stream? image, string? imageFileName, CancellationToken cancellationToken = default)
    {
        content = content?.Trim() ?? string.Empty;
        if (content.Length is 0 or > MaxContentLength)
        {
            throw new ArgumentException($"Text příspěvku musí mít 1 až {MaxContentLength} znaků.", nameof(content));
        }

        if (image is not null && (string.IsNullOrWhiteSpace(imageFileName) || !image.CanSeek || image.Length > MaxImageSize))
        {
            throw new ArgumentException("Obrázek musí být platný a nesmí být větší než 5 MB.", nameof(image));
        }

        var post = new Post(content);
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
}
