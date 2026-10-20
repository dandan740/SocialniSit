using SocialniSit.Application.Posts;

namespace SocialniSit.Web.Models;

public sealed class PostsPageViewModel
{
    public CreatePostViewModel NewPost { get; set; } = new();

    public IReadOnlyList<PostDto> Posts { get; set; } = [];
}
