using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialniSit.Contracts.Posts;
using SocialniSit.Domain.Entities;
using SocialniSit.Web.Areas.Admin.Models;

namespace SocialniSit.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class PostsController(IPostService posts) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewBag.SuccessMessage = TempData["SuccessMessage"];
        return View(await posts.GetAllAsync(cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var post = await posts.GetByIdAsync(id, cancellationToken);
        if (post is null)
        {
            return NotFound();
        }

        return View(new EditPostViewModel { Id = post.Id, Content = post.Content, ImagePath = post.ImagePath });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditPostViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            if (!await posts.UpdateAsync(model.Id, model.Content, cancellationToken))
            {
                return NotFound();
            }
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(nameof(model.Content), exception.Message);
            return View(model);
        }

        TempData["SuccessMessage"] = "Příspěvek byl upraven.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var post = await posts.GetByIdAsync(id, cancellationToken);
        return post is null ? NotFound() : View(post);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        if (!await posts.DeleteAsync(id, cancellationToken))
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Příspěvek byl smazán.";
        return RedirectToAction(nameof(Index));
    }
}
