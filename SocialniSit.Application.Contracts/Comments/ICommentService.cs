namespace SocialniSit.Contracts.Comments;

public interface ICommentService
{
    Task<IReadOnlyList<AdminCommentDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<AdminCommentDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CommentListItem>> GetByPostIdsAsync(IReadOnlyList<int> postIds, CancellationToken cancellationToken = default);

    Task<bool> AddAsync(int postId, string userId, string content, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, string content, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
