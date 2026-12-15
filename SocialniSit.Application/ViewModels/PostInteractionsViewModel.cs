using SocialniSit.Contracts.Posts;

namespace SocialniSit.Application.ViewModels;

public sealed record PostInteractionsViewModel(PostFeedItem Item, string? CurrentUserId, string ReturnUrl);
