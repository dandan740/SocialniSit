using System.ComponentModel.DataAnnotations;
using SocialniSit.Web.Models.Validation;

namespace SocialniSit.Web.Areas.Admin.Models;

public sealed class EditUserProfileInputModel
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Jméno je povinné.")]
    [StringLength(60, ErrorMessage = "Jméno může mít nejvýše 60 znaků.")]
    [Display(Name = "Jméno")]
    public string DisplayName { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Bio může mít nejvýše 300 znaků.")]
    [Display(Name = "Bio")]
    public string? Bio { get; set; }

    [StringLength(80, ErrorMessage = "Město může mít nejvýše 80 znaků.")]
    [Display(Name = "Město")]
    public string? City { get; set; }

    [AllowedImage]
    [Display(Name = "Profilový obrázek")]
    public IFormFile? Avatar { get; set; }

    public string? CurrentAvatarPath { get; set; }
}
