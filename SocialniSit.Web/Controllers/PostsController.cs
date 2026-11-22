using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SocialniSit.Contracts.Posts;
using SocialniSit.Domain.Entities;
using SocialniSit.Web.Models;

namespace SocialniSit.Web.Controllers;

public sealed class PostsController(IPostService posts, IUserFeedService userFeed) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        IReadOnlyList<Post> feed;
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            feed = await userFeed.GetFeedAsync(userId, cancellationToken);
        }
        else
        {
            feed = await posts.GetLatestAsync(cancellationToken);
        }

        return View(new PostsPageViewModel { Posts = feed });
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

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException exception)
            {
                ModelState.AddModelError("NewPost.Image", exception.Message);
            }
        }

        viewModel.Posts = User.Identity?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(userId)
            ? await userFeed.GetFeedAsync(userId, cancellationToken)
            : await posts.GetLatestAsync(cancellationToken);
        return View(nameof(Index), viewModel);
    }
}
