using System.ComponentModel.DataAnnotations;
using SocialniSit.Web.Models.Validation;

namespace SocialniSit.Web.Models;

public sealed class CreatePostInputModel
{
    [Required(ErrorMessage = "Zadejte text příspěvku.")]
    [StringLength(500, ErrorMessage = "Text může mít nejvýše 500 znaků.")]
    [Display(Name = "Text příspěvku")]
    public string Content { get; set; } = string.Empty;

    [AllowedImage]
    [Display(Name = "Obrázek (JPG, PNG nebo WebP, max. 5 MB)")]
    public IFormFile? Image { get; set; }
}
