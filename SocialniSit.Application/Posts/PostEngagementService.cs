using SocialniSit.Contracts.Comments;
using SocialniSit.Contracts.PostLikes;
using SocialniSit.Contracts.Posts;

namespace SocialniSit.Application.Posts;

public sealed class PostEngagementService(ICommentService comments, IPostLikeService likes) : IPostEngagementService
{
    public async Task<IReadOnlyList<PostFeedItem>> EnrichAsync(
        IReadOnlyList<PostListItem> posts,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        if (posts.Count == 0)
        {
            return [];
        }

        var postIds = posts.Select(post => post.Id).Distinct().ToList();
        var allComments = await comments.GetByPostIdsAsync(postIds, cancellationToken);
        var commentsByPost = allComments.GroupBy(comment => comment.PostId).ToDictionary(group => group.Key, group => (IReadOnlyList<CommentListItem>)group.ToList());
        var likeSummaries = await likes.GetSummariesAsync(postIds, currentUserId, cancellationToken);
        var likesByPost = likeSummaries.ToDictionary(summary => summary.PostId);

        return posts.Select(post =>
        {
            likesByPost.TryGetValue(post.Id, out var summary);
            commentsByPost.TryGetValue(post.Id, out var postComments);
            return new PostFeedItem(
                post,
                summary?.LikeCount ?? 0,
                summary?.IsLikedByCurrentUser ?? false,
                postComments ?? []);
        }).ToList();
    }

    public Task<bool> AddCommentAsync(int postId, string userId, string content, CancellationToken cancellationToken = default)
    {
        return comments.AddAsync(postId, userId, content, cancellationToken);
    }

    public Task<bool> ToggleLikeAsync(int postId, string userId, CancellationToken cancellationToken = default)
    {
        return likes.ToggleAsync(postId, userId, cancellationToken);
    }
}
