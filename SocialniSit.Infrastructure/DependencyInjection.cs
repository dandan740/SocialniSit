using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SocialniSit.Application.Posts;
using SocialniSit.Infrastructure.Persistence;
using SocialniSit.Infrastructure.Storage;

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
        services.AddScoped<IPostRepository, PostRepository>();
        services.AddScoped<IPostService, PostService>();
        services.AddSingleton<IImageStorage>(new LocalImageStorage(Path.Combine(webRootPath, "uploads")));
        return services;
    }
}
