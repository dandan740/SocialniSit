using SocialniSit.Contracts.Comments;

namespace SocialniSit.Contracts.Posts;

public sealed record PostFeedItem(
    PostListItem Post,
    int LikeCount,
    bool IsLikedByCurrentUser,
    IReadOnlyList<CommentListItem> Comments);
