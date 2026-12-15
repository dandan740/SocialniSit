using Microsoft.EntityFrameworkCore;
using SocialniSit.Contracts.Comments;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Infrastructure.Persistence;

public sealed class CommentRepository(PostDbContext dbContext) : GenericRepository<Comment, int>(dbContext), ICommentRepository
{
    public async Task<IReadOnlyList<CommentListItem>> GetByPostIdsAsync(IReadOnlyList<int> postIds, CancellationToken cancellationToken = default)
    {
        return await Entities
            .AsNoTracking()
            .Where(comment => postIds.Contains(comment.PostId))
            .OrderBy(comment => comment.CreatedAtUtc)
            .Select(comment => new CommentListItem(
                comment.Id,
                comment.PostId,
                comment.UserId,
                dbContext.Users.Where(user => user.Id == comment.UserId).Select(user => user.UserName).FirstOrDefault(),
                comment.Content,
                comment.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }
}
