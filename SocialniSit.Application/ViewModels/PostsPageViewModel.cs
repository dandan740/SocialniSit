using SocialniSit.Contracts.Posts;

namespace SocialniSit.Application.ViewModels;

public sealed class PostsPageViewModel
{
    public IReadOnlyList<PostFeedItem> Posts { get; set; } = [];

    public string? CurrentUserId { get; set; }
}
