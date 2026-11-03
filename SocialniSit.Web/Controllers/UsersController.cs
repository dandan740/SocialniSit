using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialniSit.Application.Follows;
using SocialniSit.Application.Profiles;

namespace SocialniSit.Web.Controllers;

[Authorize]
public sealed class UsersController(IUserProfileService profiles, IFollowService follows) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var users = await profiles.GetAllAsync(cancellationToken);
        return View(users);
    }

    [HttpGet]
    public async Task<IActionResult> Details(string id, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetPublicProfileAsync(id, cancellationToken);
        if (profile is null)
        {
            return NotFound();
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return Challenge();
        }

        ViewBag.IsFollowing = await follows.IsFollowingAsync(currentUserId, id, cancellationToken);
        ViewBag.IsCurrentUser = string.Equals(currentUserId, id, StringComparison.Ordinal);
        return View(profile);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFollow(string id, CancellationToken cancellationToken)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return Challenge();
        }

        if (string.IsNullOrWhiteSpace(id) || string.Equals(currentUserId, id, StringComparison.Ordinal))
        {
            return BadRequest();
        }

        if (await profiles.GetPublicProfileAsync(id, cancellationToken) is null)
        {
            return NotFound();
        }

        await follows.ToggleFollowAsync(currentUserId, id, cancellationToken);
        return RedirectToAction(nameof(Details), new { id });
    }
}
