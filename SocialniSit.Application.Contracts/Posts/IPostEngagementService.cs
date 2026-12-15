namespace SocialniSit.Contracts.Posts;

public interface IPostEngagementService
{
    Task<IReadOnlyList<PostFeedItem>> EnrichAsync(
        IReadOnlyList<PostListItem> posts,
        string? currentUserId,
        CancellationToken cancellationToken = default);

    Task<bool> AddCommentAsync(int postId, string userId, string content, CancellationToken cancellationToken = default);

    Task<bool> ToggleLikeAsync(int postId, string userId, CancellationToken cancellationToken = default);
}
