using SocialniSit.Infrastructure;
using SocialniSit.Application;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(
    builder.Configuration,
    builder.Environment.WebRootPath ?? Path.Combine(builder.Environment.ContentRootPath, "wwwroot"));

var app = builder.Build();

// Logovani chyb po tom co to po stopadesate spadne
AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
{
    var exception = e.ExceptionObject as Exception;
    if (exception != null)
    {
        app.Logger.LogCritical(exception, "Unhandled exception. Is terminating: {IsTerminating}", e.IsTerminating);
    }
    else
    {
        app.Logger.LogCritical("Unhandled exception object is not an Exception: {ExceptionObject}", e.ExceptionObject);
        app.Logger.LogCritical("Is terminating: {IsTerminating}", e.IsTerminating);
    }
};

app.Lifetime.ApplicationStopping.Register(() =>
{
    app.Logger.LogWarning("Application is stopping.");
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
