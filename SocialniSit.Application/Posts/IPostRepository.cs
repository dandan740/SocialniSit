using SocialniSit.Domain.Entities;

namespace SocialniSit.Application.Posts;

public interface IPostRepository
{
    Task<IReadOnlyList<Post>> GetLatestAsync(CancellationToken cancellationToken = default);

    Task AddAsync(Post post, CancellationToken cancellationToken = default);
}
