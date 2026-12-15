using Microsoft.AspNetCore.Mvc;
using SocialniSit.Contracts.Accounts;
using SocialniSit.Web.Models;

namespace SocialniSit.Web.Controllers;

public sealed class AccountController(IAccountService accounts) : Controller
{
    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        return View(new RegisterInputModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterInputModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await accounts.RegisterAsync(model.Email, model.Password, cancellationToken);
        if (!result.Succeeded)
        {
            AddErrors(result);
            return View(model);
        }

        await accounts.SignInAsync(model.Email, model.Password, rememberMe: false, cancellationToken);
        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return LocalRedirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Posts");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new LoginInputModel { ReturnUrl = returnUrl });
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginInputModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await accounts.SignInAsync(model.Email, model.Password, model.RememberMe, cancellationToken);
        if (!result.Succeeded)
        {
            AddErrors(result);
            return View(model);
        }

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return LocalRedirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Posts");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await accounts.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    private void AddErrors(AccountResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error);
        }
    }
}
