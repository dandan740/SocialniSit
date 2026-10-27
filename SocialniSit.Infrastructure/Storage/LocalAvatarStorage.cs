using SocialniSit.Application.Profiles;

namespace SocialniSit.Infrastructure.Storage;

public sealed class LocalAvatarStorage(string uploadDirectory) : IAvatarStorage
{
    private static readonly HashSet<string> AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public async Task<string> SaveAsync(Stream image, string fileName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("Název souboru je povinný.", nameof(fileName));
        }

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            throw new ArgumentException("Podporované formáty jsou JPG, PNG a WebP.", nameof(fileName));
        }

        if (image.Length > 2 * 1024 * 1024)
        {
            throw new ArgumentException("Profilový obrázek nesmí být větší než 2 MB.", nameof(image));
        }

        Directory.CreateDirectory(uploadDirectory);
        var storedName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(uploadDirectory, storedName);

        image.Position = 0;
        await using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
        await image.CopyToAsync(output, cancellationToken);

        return $"/uploads/{storedName}";
    }

    public Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        var fileName = Path.GetFileName(relativePath);
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return Task.CompletedTask;
        }

        var fullPath = Path.Combine(uploadDirectory, fileName);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }
}
