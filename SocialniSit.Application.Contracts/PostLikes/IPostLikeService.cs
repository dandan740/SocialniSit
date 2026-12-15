namespace SocialniSit.Contracts.PostLikes;

public interface IPostLikeService
{
    Task<IReadOnlyList<AdminPostLikeDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<AdminPostLikeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PostLikeSummary>> GetSummariesAsync(IReadOnlyList<int> postIds, string? userId, CancellationToken cancellationToken = default);

    Task<bool> ToggleAsync(int postId, string userId, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, int postId, string userId, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
