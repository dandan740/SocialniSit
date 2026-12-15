using Microsoft.Extensions.DependencyInjection;
using SocialniSit.Contracts.Follows;
using SocialniSit.Contracts.Posts;
using SocialniSit.Contracts.Profiles;
using SocialniSit.Application.Follows;
using SocialniSit.Application.Posts;
using SocialniSit.Application.Profiles;

namespace SocialniSit.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPostService, PostService>();
        services.AddScoped<IUserFeedService, UserFeedService>();
        services.AddScoped<IUserProfileService, UserProfileService>();
        services.AddScoped<IFollowService, FollowService>();
        return services;
    }
}
