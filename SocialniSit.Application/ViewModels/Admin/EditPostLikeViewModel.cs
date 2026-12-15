using System.ComponentModel.DataAnnotations;

namespace SocialniSit.Application.ViewModels.Admin;

public sealed class EditPostLikeViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vyberte příspěvek.")]
    [Display(Name = "Příspěvek")]
    public int PostId { get; set; }

    [Required(ErrorMessage = "Vyberte uživatele.")]
    [Display(Name = "Uživatel")]
    public string UserId { get; set; } = string.Empty;
}
