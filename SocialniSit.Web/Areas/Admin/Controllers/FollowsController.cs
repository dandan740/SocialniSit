using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SocialniSit.Application.ViewModels.Admin;
using SocialniSit.Contracts.Accounts;
using SocialniSit.Contracts.Follows;

namespace SocialniSit.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class FollowsController(IFollowService follows, IAdminUserService users) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewBag.SuccessMessage = TempData["SuccessMessage"];
        var allFollows = await follows.GetAllAsync(cancellationToken);
        var model = allFollows.Select(follow => new AdminFollowViewModel(follow.Id, follow.FollowerUserId, follow.FollowedUserId, follow.CreatedAtUtc));
        return View(model.ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var follow = await follows.GetByIdAsync(id, cancellationToken);
        if (follow is null)
        {
            return NotFound();
        }

        var model = new EditFollowViewModel
        {
            Id = follow.Id,
            FollowerUserId = follow.FollowerUserId,
            FollowedUserId = follow.FollowedUserId
        };
        await PopulateUsersAsync(model, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditFollowViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateUsersAsync(model, cancellationToken);
            return View(model);
        }

        if (await users.GetByIdAsync(model.FollowerUserId, cancellationToken) is null
            || await users.GetByIdAsync(model.FollowedUserId, cancellationToken) is null)
        {
            ModelState.AddModelError(string.Empty, "Vybraný uživatel neexistuje.");
            await PopulateUsersAsync(model, cancellationToken);
            return View(model);
        }

        try
        {
            if (!await follows.UpdateAsync(model.Id, model.FollowerUserId, model.FollowedUserId, cancellationToken))
            {
                ModelState.AddModelError(string.Empty, "Vztah neexistuje nebo by vzniklo duplicitní sledování.");
                await PopulateUsersAsync(model, cancellationToken);
                return View(model);
            }
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            await PopulateUsersAsync(model, cancellationToken);
            return View(model);
        }

        TempData["SuccessMessage"] = "Sledování bylo upraveno.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        if (!await follows.DeleteAsync(id, cancellationToken))
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Sledování bylo smazáno.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateUsersAsync(EditFollowViewModel model, CancellationToken cancellationToken)
    {
        var allUsers = await users.GetAllAsync(cancellationToken);
        var userOptions = allUsers.Select(user => new SelectListItem(user.Email ?? user.UserName ?? user.Id, user.Id)).ToList();
        ViewBag.FollowerUsers = new SelectList(userOptions, nameof(SelectListItem.Value), nameof(SelectListItem.Text), model.FollowerUserId);
        ViewBag.FollowedUsers = new SelectList(userOptions, nameof(SelectListItem.Value), nameof(SelectListItem.Text), model.FollowedUserId);
    }
}
