using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialniSit.Application.ViewModels.Admin;
using SocialniSit.Contracts.Posts;

namespace SocialniSit.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class PostsController(IPostService posts) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewBag.SuccessMessage = TempData["SuccessMessage"];
        var allPosts = await posts.GetAllAsync(cancellationToken);
        var model = allPosts
            .Select(post => new AdminPostViewModel(post.Id, post.Content, post.CreatedAtUtc, post.ImagePath))
            .ToList();
        return View(model);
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
        return post is null ? NotFound() : View(new AdminPostViewModel(post.Id, post.Content, post.CreatedAtUtc, post.ImagePath));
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
