using Microsoft.Extensions.DependencyInjection;
using SocialniSit.Contracts.Follows;
using SocialniSit.Contracts.Posts;
using SocialniSit.Contracts.Profiles;
using SocialniSit.Contracts.Comments;
using SocialniSit.Contracts.PostLikes;
using SocialniSit.Application.Follows;
using SocialniSit.Application.Posts;
using SocialniSit.Application.Profiles;
using SocialniSit.Application.Comments;
using SocialniSit.Application.PostLikes;

namespace SocialniSit.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPostService, PostService>();
        services.AddScoped<IUserFeedService, UserFeedService>();
        services.AddScoped<IUserProfileService, UserProfileService>();
        services.AddScoped<IFollowService, FollowService>();
        services.AddScoped<ICommentService, CommentService>();
        services.AddScoped<IPostLikeService, PostLikeService>();
        services.AddScoped<IPostEngagementService, PostEngagementService>();
        return services;
    }
}
