using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SocialniSit.Application.ViewModels;
using SocialniSit.Contracts.Posts;
using SocialniSit.Web.Models;

namespace SocialniSit.Web.Controllers;

public sealed class PostsController(IPostService posts, IPostEngagementService engagement, ILogger<PostsController> logger) : Controller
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

        ViewBag.SuccessMessage = TempData["InteractionSuccess"];
        ViewBag.ErrorMessage = TempData["InteractionError"];
        return View(new PostsPageViewModel
        {
            Posts = await engagement.EnrichAsync(feed, userId, cancellationToken),
            CurrentUserId = userId
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Create(CreatePostInputModel input, CancellationToken cancellationToken)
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

        if (input.Image is { Length: > 5 * 1024 * 1024 })
        {
            ModelState.AddModelError(nameof(input.Image), "Obrázek nesmí být větší než 5 MB.");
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
                var image = input.Image is { Length: > 0 }
                    ? input.Image.OpenReadStream()
                    : null;

                if (image is not null)
                {
                    await using (image)
                    {
                        await posts.CreateAsync(userId, input.Content, image, input.Image!.FileName, cancellationToken);
                    }
                }
                else
                {
                    await posts.CreateAsync(userId, input.Content, null, null, cancellationToken);
                }

                logger.LogInformation("Uživatel {UserId} úspěšně vytvořil příspěvek s obrázkem: {HasImage}", userId, image is not null);
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException exception)
            {
                logger.LogWarning(exception, "Vytváření příspěvku bylo zamítnuto pro uživatele {UserId}.", userId);
                ModelState.AddModelError(nameof(input.Image), exception.Message);
            }
            catch (IOException exception)
            {
                logger.LogError(exception, "Nastala chyba při ukládání obrázku uživatele {UserId}.", userId);
                ModelState.AddModelError(nameof(input.Image), "Obrázek se nepodařilo uložit na server.");
            }
            catch (UnauthorizedAccessException exception)
            {
                logger.LogError(exception, "Nastala chyba při pokusu o přístup k obrázku uživatele {UserId}.", userId);
                ModelState.AddModelError(nameof(input.Image), "K obrázku není dostatečný přístup.");
            }
            catch (PostCreationException exception)
            {
                logger.LogError(exception, "Nastala chyba při ukládání příspěvku od uživatele {UserId} do databáze.", userId);
                ModelState.AddModelError(string.Empty, "Příspěvek se nepodařilo uložit do databáze.");
            }
        }

        var feed = User.Identity?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(userId)
            ? await posts.GetByUserIdAsync(userId, cancellationToken)
            : await posts.GetLatestAsync(cancellationToken);
        ViewBag.ErrorMessage = ModelState.Values.SelectMany(value => value.Errors).FirstOrDefault()?.ErrorMessage;
        return View(nameof(Index), new PostsPageViewModel
        {
            Posts = await engagement.EnrichAsync(feed, userId, cancellationToken),
            CurrentUserId = userId
        });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int postId, string content, string? returnUrl, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        try
        {
            if (!await engagement.AddCommentAsync(postId, userId, content, cancellationToken))
            {
                TempData["InteractionError"] = "Příspěvek již není dostupný.";
            }
            else
            {
                TempData["InteractionSuccess"] = "Komentář byl přidán.";
            }
        }
        catch (ArgumentException exception)
        {
            TempData["InteractionError"] = exception.Message;
        }

        return RedirectToLocal(returnUrl);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLike(int postId, string? returnUrl, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        if (!await engagement.ToggleLikeAsync(postId, userId, cancellationToken))
        {
            TempData["InteractionError"] = "Příspěvek již není dostupný.";
        }
        else
        {
            TempData["InteractionSuccess"] = "Stav označení To se mi líbí byl aktualizován.";
        }

        return RedirectToLocal(returnUrl);
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction(nameof(Index));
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

        var post = await posts.GetOwnAsync(userId, id, cancellationToken);
        if (post is null)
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
            var post = await posts.GetOwnAsync(userId, model.Id, cancellationToken);
            if (post is null)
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
