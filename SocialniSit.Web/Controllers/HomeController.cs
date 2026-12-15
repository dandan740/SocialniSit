using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SocialniSit.Application.ViewModels;
using SocialniSit.Contracts.Posts;
using SocialniSit.Web.Models;

namespace SocialniSit.Web.Controllers;

public class HomeController(IPostService posts, IPostEngagementService engagement) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var feed = await posts.GetForYouAsync(userId, cancellationToken);
        ViewBag.SuccessMessage = TempData["InteractionSuccess"];
        ViewBag.ErrorMessage = TempData["InteractionError"];
        return View(new PostsPageViewModel
        {
            Posts = await engagement.EnrichAsync(feed, userId, cancellationToken),
            CurrentUserId = userId
        });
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
