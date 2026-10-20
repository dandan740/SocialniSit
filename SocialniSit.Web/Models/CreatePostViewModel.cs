using System.ComponentModel.DataAnnotations;

namespace SocialniSit.Web.Models;

public sealed class CreatePostViewModel
{
    [Required(ErrorMessage = "Zadejte text příspěvku.")]
    [StringLength(500, ErrorMessage = "Text může mít nejvýše 500 znaků.")]
    [Display(Name = "Text příspěvku")]
    public string Content { get; set; } = string.Empty;

    [Display(Name = "Obrázek (JPG, PNG nebo WebP, max. 5 MB)")]
    public IFormFile? Image { get; set; }
}
