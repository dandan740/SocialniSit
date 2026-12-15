using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SocialniSit.Application.ViewModels.Admin;
using SocialniSit.Contracts.Accounts;
using SocialniSit.Contracts.PostLikes;
using SocialniSit.Contracts.Posts;

namespace SocialniSit.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class PostLikesController(IPostLikeService likes, IPostService posts, IAdminUserService users) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewBag.SuccessMessage = TempData["SuccessMessage"];
        return View(await likes.GetAllAsync(cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var like = await likes.GetByIdAsync(id, cancellationToken);
        if (like is null)
        {
            return NotFound();
        }

        var model = new EditPostLikeViewModel { Id = like.Id, PostId = like.PostId, UserId = like.UserId ?? string.Empty };
        await PopulateOptionsAsync(model, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditPostLikeViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateOptionsAsync(model, cancellationToken);
            return View(model);
        }

        if (!await likes.UpdateAsync(model.Id, model.PostId, model.UserId, cancellationToken))
        {
            ModelState.AddModelError(string.Empty, "Reakci se nepodařilo upravit: záznam neexistuje, cílová data nejsou platná nebo by vznikla duplicita.");
            await PopulateOptionsAsync(model, cancellationToken);
            return View(model);
        }

        TempData["SuccessMessage"] = "Reakce byla upravena.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        if (!await likes.DeleteAsync(id, cancellationToken))
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Reakce byla smazána.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateOptionsAsync(EditPostLikeViewModel model, CancellationToken cancellationToken)
    {
        var allPosts = await posts.GetAllAsync(cancellationToken);
        var allUsers = await users.GetAllAsync(cancellationToken);
        ViewBag.Posts = new SelectList(allPosts.Select(post => new SelectListItem($"#{post.Id}: {post.Content}", post.Id.ToString())), nameof(SelectListItem.Value), nameof(SelectListItem.Text), model.PostId);
        ViewBag.Users = new SelectList(allUsers.Select(user => new SelectListItem(user.Email ?? user.UserName ?? user.Id, user.Id)), nameof(SelectListItem.Value), nameof(SelectListItem.Text), model.UserId);
    }
}
