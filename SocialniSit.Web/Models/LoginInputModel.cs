using System.ComponentModel.DataAnnotations;

namespace SocialniSit.Web.Models;

public sealed class LoginInputModel
{
    [Required(ErrorMessage = "Zadejte e-mail.")]
    [EmailAddress(ErrorMessage = "Zadejte platný e-mail.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Zadejte heslo.")]
    [DataType(DataType.Password)]
    [Display(Name = "Heslo")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Zůstat přihlášen")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}
