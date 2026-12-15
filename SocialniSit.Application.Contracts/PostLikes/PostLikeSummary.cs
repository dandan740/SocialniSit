namespace SocialniSit.Contracts.PostLikes;

public sealed record PostLikeSummary(int PostId, int LikeCount, bool IsLikedByCurrentUser);
