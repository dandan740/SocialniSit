using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SocialniSit.Application.Initialization;
using SocialniSit.Infrastructure.Identity;
using SocialniSit.Infrastructure.Persistence;

namespace SocialniSit.Infrastructure.Initialization;

public sealed class DatabaseInitializer(
    PostDbContext dbContext,
    IServiceProvider services,
    IConfiguration configuration) : IApplicationInitializer
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);
        await IdentitySeeder.SeedAsync(services, configuration);
    }
}
