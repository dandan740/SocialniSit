using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SocialniSit.Contracts.Posts;
using SocialniSit.Web.Models;

namespace SocialniSit.Web.Controllers;

public class HomeController(IPostService posts) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var feed = await posts.GetForYouAsync(userId, cancellationToken);
        return View(new PostsPageViewModel { Posts = feed, CurrentUserId = userId });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
