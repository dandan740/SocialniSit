namespace SocialniSit.Web.Areas.Admin.Models;

public sealed record AdminPostViewModel(int Id, string Content, DateTime CreatedAtUtc, string? ImagePath);
