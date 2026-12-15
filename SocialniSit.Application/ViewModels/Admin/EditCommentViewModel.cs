using System.ComponentModel.DataAnnotations;

namespace SocialniSit.Application.ViewModels.Admin;

public sealed class EditCommentViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Text komentáře je povinný.")]
    [StringLength(1000, ErrorMessage = "Komentář může mít nejvýše 1000 znaků.")]
    [Display(Name = "Text komentáře")]
    public string Content { get; set; } = string.Empty;
}
