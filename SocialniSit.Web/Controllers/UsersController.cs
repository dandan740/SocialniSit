using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialniSit.Application.Profiles;

namespace SocialniSit.Web.Controllers;

[Authorize]
public sealed class UsersController(IUserProfileService profiles) : Controller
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

        return View(profile);
    }
}
