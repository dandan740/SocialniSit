using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SocialniSit.Infrastructure;
using SocialniSit.Infrastructure.Identity;
using SocialniSit.Infrastructure.Persistence;

var builder = Host.CreateApplicationBuilder(args);
var webRootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");

var webSettingsPath = Path.Combine(AppContext.BaseDirectory, "websettings.json");
if (string.IsNullOrWhiteSpace(builder.Configuration["ConnectionStrings:DefaultConnection"]) && File.Exists(webSettingsPath))
{
    using (var jsonDocument = JsonDocument.Parse(File.ReadAllText(webSettingsPath)))
    {
        var root = jsonDocument.RootElement;
        if (root.TryGetProperty("ConnectionStrings", out var connectionStrings) &&
            connectionStrings.TryGetProperty("DefaultConnection", out var defaultConnection) &&
            defaultConnection.ValueKind == JsonValueKind.String)
        {
            builder.Configuration["ConnectionStrings:DefaultConnection"] = defaultConnection.GetString();
        }
    }
}

builder.Services.AddInfrastructure(builder.Configuration, webRootPath);

using var host = builder.Build();
await using var scope = host.Services.CreateAsyncScope();
var services = scope.ServiceProvider;

var dbContext = services.GetRequiredService<PostDbContext>();
await dbContext.Database.MigrateAsync();
await IdentitySeeder.SeedAsync(host.Services, builder.Configuration);

Console.WriteLine("Databázové migrace a seeding byly úspěšně dokončeny.");
