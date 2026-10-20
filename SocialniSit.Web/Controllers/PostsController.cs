using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialniSit.Application.Posts;
using SocialniSit.Web.Models;

namespace SocialniSit.Web.Controllers;

public sealed class PostsController(IPostService posts) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var viewModel = new PostsPageViewModel
        {
            Posts = await posts.GetLatestAsync(cancellationToken)
        };

        return View(viewModel);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Create(PostsPageViewModel viewModel, CancellationToken cancellationToken)
    {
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
                        await posts.CreateAsync(viewModel.NewPost.Content, image, viewModel.NewPost.Image!.FileName, cancellationToken);
                    }
                }
                else
                {
                    await posts.CreateAsync(viewModel.NewPost.Content, null, null, cancellationToken);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException exception)
            {
                ModelState.AddModelError("NewPost.Image", exception.Message);
            }
        }

        viewModel.Posts = await posts.GetLatestAsync(cancellationToken);
        return View(nameof(Index), viewModel);
    }
}
