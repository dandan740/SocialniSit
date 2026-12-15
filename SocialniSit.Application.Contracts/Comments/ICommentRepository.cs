using SocialniSit.Contracts.Repositories;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Contracts.Comments;

public interface ICommentRepository : IRepository<Comment, int>
{
    Task<IReadOnlyList<CommentListItem>> GetByPostIdsAsync(IReadOnlyList<int> postIds, CancellationToken cancellationToken = default);
}
