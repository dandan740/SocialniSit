using System.ComponentModel.DataAnnotations;

namespace SocialniSit.Application.ViewModels.Admin;

public sealed class EditPostViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Text příspěvku je povinný.")]
    [StringLength(500, ErrorMessage = "Text může mít nejvýše 500 znaků.")]
    [Display(Name = "Text příspěvku")]
    public string Content { get; set; } = string.Empty;

    public string? ImagePath { get; set; }
}
