namespace SocialniSit.Application.ViewModels.Admin;

public sealed record AdminPostViewModel(int Id, string Content, DateTime CreatedAtUtc, string? ImagePath);
