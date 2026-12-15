using System.ComponentModel.DataAnnotations;

namespace SocialniSit.Application.ViewModels.Admin;

public sealed class EditFollowViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vyberte sledujícího uživatele.")]
    [Display(Name = "Sledující uživatel")]
    public string FollowerUserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vyberte sledovaného uživatele.")]
    [Display(Name = "Sledovaný uživatel")]
    public string FollowedUserId { get; set; } = string.Empty;
}
