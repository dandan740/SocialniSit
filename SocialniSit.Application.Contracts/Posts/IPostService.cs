using SocialniSit.Domain.Entities;

namespace SocialniSit.Contracts.Posts;

public interface IPostService
{
    Task<IReadOnlyList<PostListItem>> GetLatestAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Post>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Post?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<PostEditDto?> GetOwnAsync(string userId, int id, CancellationToken cancellationToken = default);

    Task CreateAsync(string userId, string content, Stream? image, string? imageFileName, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, string content, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PostListItem>> GetForYouAsync(string? excludedUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PostListItem>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);

    Task<bool> UpdateOwnAsync(string userId, int id, string content, CancellationToken cancellationToken = default);

    Task<bool> DeleteOwnAsync(string userId, int id, CancellationToken cancellationToken = default);
}
