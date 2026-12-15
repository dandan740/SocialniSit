using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialniSit.Contracts.Profiles;
using SocialniSit.Web.Areas.Admin.Models;

namespace SocialniSit.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class ProfilesController(IUserProfileService profiles) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewBag.SuccessMessage = TempData["SuccessMessage"];
        return View(await profiles.GetAllAsync(cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetPublicProfileAsync(id, cancellationToken);
        if (profile is null)
        {
            return NotFound();
        }

        return View(new EditUserProfileInputModel
        {
            UserId = profile.UserId,
            DisplayName = profile.DisplayName,
            Bio = profile.Bio,
            City = profile.City,
            CurrentAvatarPath = profile.AvatarPath
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditUserProfileInputModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var current = await profiles.GetPublicProfileAsync(model.UserId, cancellationToken);
            model.CurrentAvatarPath = current?.AvatarPath;
            return View(model);
        }

        try
        {
            if (model.Avatar is { Length: > 0 })
            {
                await using var avatar = model.Avatar.OpenReadStream();
                await profiles.UpsertAsync(
                    model.UserId,
                    model.DisplayName,
                    model.Bio,
                    model.City,
                    avatar,
                    model.Avatar.FileName,
                    cancellationToken);
            }
            else
            {
                await profiles.UpsertAsync(
                    model.UserId,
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
            var current = await profiles.GetPublicProfileAsync(model.UserId, cancellationToken);
            model.CurrentAvatarPath = current?.AvatarPath;
            return View(model);
        }

        TempData["SuccessMessage"] = "Profil byl upraven.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveAvatar(string id, CancellationToken cancellationToken)
    {
        if (!await profiles.RemoveAvatarAsync(id, cancellationToken))
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Obrázek profilu byl odstraněn.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetPublicProfileAsync(id, cancellationToken);
        return profile is null ? NotFound() : View(profile);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id, CancellationToken cancellationToken)
    {
        if (!await profiles.DeleteAsync(id, cancellationToken))
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Profil byl smazán.";
        return RedirectToAction(nameof(Index));
    }
}
