using SocialniSit.Domain.Entities;

namespace SocialniSit.Contracts.Posts;

public interface IPostService
{
    Task<IReadOnlyList<Post>> GetLatestAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Post>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Post?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task CreateAsync(string userId, string content, Stream? image, string? imageFileName, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, string content, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
