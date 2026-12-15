using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SocialniSit.Contracts.Posts;
using SocialniSit.Web.Models;

namespace SocialniSit.Web.Controllers;

public sealed class PostsController(IPostService posts, ILogger<PostsController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        IReadOnlyList<PostListItem> feed;
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (User.Identity?.IsAuthenticated == true)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            feed = await posts.GetByUserIdAsync(userId, cancellationToken);
        }
        else
        {
            feed = await posts.GetLatestAsync(cancellationToken);
        }

        return View(new PostsPageViewModel { Posts = feed, CurrentUserId = userId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Create(PostsPageViewModel viewModel, CancellationToken cancellationToken)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action(nameof(Index), "Posts") });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        if (viewModel.NewPost.Image is { Length: > 5 * 1024 * 1024 })
        {
            ModelState.AddModelError("NewPost.Image", "Obrázek nesmí být větší než 5 MB.");
        }

        if (!ModelState.IsValid)
        {
            var invalidFields = ModelState
                .Where(entry => entry.Value?.Errors.Count > 0)
                .Select(entry => entry.Key)
                .ToList();

            logger.LogWarning("Uživatel {UserId} odeslal neplatná pole při vytváření příspěvku: {InvalidFields}", userId, string.Join(", ", invalidFields));
        }

        if (ModelState.IsValid)
        {
            try
            {
                var image = viewModel.NewPost.Image is { Length: > 0 }
                    ? viewModel.NewPost.Image.OpenReadStream()
                    : null;

                if (image is not null)
                {
                    await using (image)
                    {
                        await posts.CreateAsync(userId, viewModel.NewPost.Content, image, viewModel.NewPost.Image!.FileName, cancellationToken);
                    }
                }
                else
                {
                    await posts.CreateAsync(userId, viewModel.NewPost.Content, null, null, cancellationToken);
                }

                logger.LogInformation("Uživatel {UserId} úspěšně vytvořil příspěvek s obrázkem: {HasImage}", userId, image is not null);
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException exception)
            {
                logger.LogWarning(exception, "Vytváření příspěvku bylo zamítnuto pro uživatele {UserId}.", userId);
                ModelState.AddModelError("NewPost.Image", exception.Message);
            }
            catch (IOException exception)
            {
                logger.LogError(exception, "Nastala chyba při ukládání obrázku uživatele {UserId}.", userId);
                ModelState.AddModelError("NewPost.Image", "Obrázek se nepodařilo uložit na server.");
            }
            catch (UnauthorizedAccessException exception)
            {
                logger.LogError(exception, "Nastala chyba při pokusu o přístup k obrázku uživatele {UserId}.", userId);
                ModelState.AddModelError("NewPost.Image", "K obrázku není dostatečný přístup.");
            }
            catch (DbUpdateException exception)
            {
                logger.LogError(exception, "Nastala chyba při ukládání příspěvku od uživatele {UserId} do databáze.", userId);
                ModelState.AddModelError(string.Empty, "Příspěvek se nepodařilo uložit do databáze.");
            }
        }

        viewModel.Posts = User.Identity?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(userId)
            ? await posts.GetByUserIdAsync(userId, cancellationToken)
            : await posts.GetLatestAsync(cancellationToken);
        viewModel.CurrentUserId = userId;
        return View(nameof(Index), viewModel);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var post = await posts.GetByIdAsync(id, cancellationToken);
        if (post is null || post.UserId != userId)
        {
            return NotFound();
        }

        return View(new EditMyPostViewModel { Id = post.Id, Content = post.Content, ImagePath = post.ImagePath });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditMyPostViewModel model, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        if (!ModelState.IsValid)
        {
            var post = await posts.GetByIdAsync(model.Id, cancellationToken);
            if (post is null || post.UserId != userId)
            {
                return NotFound();
            }

            return View(model);
        }

        try
        {
            var updated = await posts.UpdateOwnAsync(userId, model.Id, model.Content, cancellationToken);
            if (!updated)
            {
                return NotFound();
            }
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(nameof(EditMyPostViewModel.Content), exception.Message);
            return View(model);
        }

        TempData["SuccessMessage"] = "Příspěvek byl úspěšně upraven.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var deleted = await posts.DeleteOwnAsync(userId, id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Příspěvek byl úspěšně odstraněn.";
        return RedirectToAction(nameof(Index));
    }
}
