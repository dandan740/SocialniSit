using SocialniSit.Domain.Entities;

namespace SocialniSit.Web.Models;

public sealed class PostsPageViewModel
{
    public CreatePostViewModel NewPost { get; set; } = new();

    public IReadOnlyList<Post> Posts { get; set; } = [];
}
