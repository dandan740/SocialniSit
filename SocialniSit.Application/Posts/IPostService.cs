namespace SocialniSit.Application.Posts;

public interface IPostService
{
    Task<IReadOnlyList<PostDto>> GetLatestAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PostDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<PostDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task CreateAsync(string userId, string content, Stream? image, string? imageFileName, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, string content, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
