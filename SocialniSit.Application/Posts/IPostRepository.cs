using SocialniSit.Domain.Entities;

namespace SocialniSit.Application.Posts;

public interface IPostRepository
{
    Task<IReadOnlyList<Post>> GetLatestAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Post>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Post>> GetFeedAsync(IReadOnlyList<string> userIds, CancellationToken cancellationToken = default);

    Task<Post?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Post post, CancellationToken cancellationToken = default);

    Task UpdateAsync(Post post, CancellationToken cancellationToken = default);

    Task DeleteAsync(Post post, CancellationToken cancellationToken = default);
}
