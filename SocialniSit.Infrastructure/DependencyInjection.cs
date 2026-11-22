using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SocialniSit.Contracts.Accounts;
using SocialniSit.Contracts.Posts;
using SocialniSit.Contracts.Profiles;
using SocialniSit.Contracts.Follows;
using SocialniSit.Identity;
using SocialniSit.Infrastructure.Accounts;
using SocialniSit.Infrastructure.Identity;
using SocialniSit.Infrastructure.Persistence;
using SocialniSit.Infrastructure.Profiles;
using SocialniSit.Infrastructure.Storage;
using SocialniSit.Infrastructure.Posts;
using SocialniSit.Infrastructure.Follows;

namespace SocialniSit.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string webRootPath)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' není nakonfigurován.");
        services.AddDbContext<PostDbContext>(options => options.UseNpgsql(connectionString));
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 10;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.MaxFailedAccessAttempts = 5;
            })
            .AddEntityFrameworkStores<PostDbContext>()
            .AddDefaultTokenProviders();
        services.AddScoped<IPostRepository, PostRepository>();
        services.AddScoped<IAccountService, IdentityAccountService>();
        services.AddScoped<IAdminUserService, IdentityAdminUserService>();
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<IUserProfileService, UserProfileService>();
        services.AddScoped<IFollowRepository, FollowRepository>();
        services.AddScoped<IFollowService, FollowService>();
        services.AddScoped<IUserFeedService, UserFeedService>();
        services.AddSingleton<IImageStorage>(new LocalImageStorage(Path.Combine(webRootPath, "uploads")));
        services.AddSingleton<IAvatarStorage>(new LocalAvatarStorage(Path.Combine(webRootPath, "uploads")));
        return services;
    }
}
