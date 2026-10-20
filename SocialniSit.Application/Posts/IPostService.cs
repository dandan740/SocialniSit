namespace SocialniSit.Application.Posts;

public interface IPostService
{
    Task<IReadOnlyList<PostDto>> GetLatestAsync(CancellationToken cancellationToken = default);

    Task CreateAsync(string content, Stream? image, string? imageFileName, CancellationToken cancellationToken = default);
}
