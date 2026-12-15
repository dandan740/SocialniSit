using SocialniSit.Contracts.Posts;

namespace SocialniSit.Web.Models;

public sealed class PostsPageViewModel
{
    public CreatePostViewModel NewPost { get; set; } = new();

    public IReadOnlyList<PostListItem> Posts { get; set; } = [];

    public string? CurrentUserId { get; set; }
}
