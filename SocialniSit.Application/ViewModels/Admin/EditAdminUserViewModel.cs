using System.ComponentModel.DataAnnotations;

namespace SocialniSit.Application.ViewModels.Admin;

public sealed class EditAdminUserViewModel
{
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-mail je povinný.")]
    [EmailAddress(ErrorMessage = "Zadejte platný e-mail.")]
    [StringLength(256)]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Uživatelské jméno je povinné.")]
    [StringLength(256)]
    [Display(Name = "Uživatelské jméno")]
    public string UserName { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Zadejte platné telefonní číslo.")]
    [Display(Name = "Telefon")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Správce")]
    public bool IsAdmin { get; set; }
}
