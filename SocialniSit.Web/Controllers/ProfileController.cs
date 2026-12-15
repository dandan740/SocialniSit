using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialniSit.Contracts.Profiles;
using SocialniSit.Web.Models;

namespace SocialniSit.Web.Controllers;

[Authorize]
public sealed class ProfileController(IUserProfileService userProfiles) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var profile = await userProfiles.GetForCurrentUserAsync(userId, cancellationToken);
        if (profile is null)
        {
            return RedirectToAction(nameof(Edit));
        }

        return View(profile);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var profile = await userProfiles.GetForCurrentUserAsync(userId, cancellationToken);
        return View(new ProfileEditInputModel
        {
            DisplayName = profile?.DisplayName ?? User.Identity?.Name ?? string.Empty,
            Bio = profile?.Bio,
            City = profile?.City,
            CurrentAvatarPath = profile?.AvatarPath
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileEditInputModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        try
        {
            var avatar = model.Avatar is { Length: > 0 } ? model.Avatar.OpenReadStream() : null;
            if (avatar is not null)
            {
                await using (avatar)
                {
                    await userProfiles.UpsertAsync(
                        userId,
                        model.DisplayName,
                        model.Bio,
                        model.City,
                        avatar,
                        model.Avatar!.FileName,
                        cancellationToken);
                }
            }
            else
            {
                await userProfiles.UpsertAsync(
                    userId,
                    model.DisplayName,
                    model.Bio,
                    model.City,
                    null,
                    null,
                    cancellationToken);
            }
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }
}
