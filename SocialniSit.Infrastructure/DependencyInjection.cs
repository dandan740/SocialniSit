using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SocialniSit.Application.Accounts;
using SocialniSit.Application.Posts;
using SocialniSit.Application.Profiles;
using SocialniSit.Application.Follows;
using SocialniSit.Application.Initialization;
using SocialniSit.Infrastructure.Accounts;
using SocialniSit.Infrastructure.Identity;
using SocialniSit.Infrastructure.Persistence;
using SocialniSit.Infrastructure.Profiles;
using SocialniSit.Infrastructure.Storage;
using SocialniSit.Infrastructure.Posts;
using SocialniSit.Infrastructure.Follows;
using SocialniSit.Infrastructure.Initialization;

namespace SocialniSit.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string webRootPath)
    {
        var connectionString = configuration["ConnectionStrings:DefaultConnection"] ?? "Data Source=socialnisit.db";
        services.AddDbContext<PostDbContext>(options => options.UseSqlite(connectionString));
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 10;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
            })
            .AddEntityFrameworkStores<PostDbContext>()
            .AddDefaultTokenProviders();
        services.AddScoped<IPostRepository, PostRepository>();
        services.AddScoped<IPostService, PostService>();
        services.AddScoped<IAccountService, IdentityAccountService>();
        services.AddScoped<IAdminUserService, IdentityAdminUserService>();
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<IUserProfileService, UserProfileService>();
        services.AddScoped<IFollowRepository, FollowRepository>();
        services.AddScoped<IFollowService, FollowService>();
        services.AddScoped<IUserFeedService, UserFeedService>();
        services.AddScoped<IApplicationInitializer, DatabaseInitializer>();
        services.AddSingleton<IImageStorage>(new LocalImageStorage(Path.Combine(webRootPath, "uploads")));
        services.AddSingleton<IAvatarStorage>(new LocalAvatarStorage(Path.Combine(webRootPath, "uploads")));
        return services;
    }
}
