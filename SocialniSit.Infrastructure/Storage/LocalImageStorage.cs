using SocialniSit.Contracts.Posts;

namespace SocialniSit.Infrastructure.Storage;

public sealed class LocalImageStorage(string uploadDirectory) : IImageStorage
{
    private static readonly HashSet<string> AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public async Task<string> SaveAsync(Stream image, string fileName, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension) || !await HasValidSignatureAsync(image, extension, cancellationToken))
        {
            throw new ArgumentException("Podporované jsou pouze platné obrázky JPG, PNG a WebP.", nameof(image));
        }

        image.Position = 0;
        Directory.CreateDirectory(uploadDirectory);
        var storedFileName = $"{Guid.NewGuid():N}{extension}";
        var destination = Path.Combine(uploadDirectory, storedFileName);

        await using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None, 262144, useAsync: true);
        await image.CopyToAsync(output, cancellationToken);
        return $"/uploads/{storedFileName}";
    }

    public Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        var fileName = Path.GetFileName(relativePath);
        var path = Path.Combine(uploadDirectory, fileName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }

        return Task.CompletedTask;
    }

    private static async Task<bool> HasValidSignatureAsync(Stream image, string extension, CancellationToken cancellationToken)
    {
        byte[] header = new byte[12];
        int bytesRead = 0;

        try
        {
            while (bytesRead < header.Length)
            {
                int read = await image.ReadAsync(header.AsMemory(bytesRead, header.Length - bytesRead), cancellationToken);
                if (read == 0)
                {
                    break;
                }

                bytesRead += read;
            }

            image.Position = 0;

            return extension switch
            {
                ".png" => bytesRead >= 8 && header.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
                ".jpg" or ".jpeg" => bytesRead >= 3 && header[0] == 255 && header[1] == 216 && header[2] == 255,
                ".webp" => bytesRead >= 12 && header.AsSpan(0, 4).SequenceEqual("RIFF"u8) && header.AsSpan(8, 4).SequenceEqual("WEBP"u8),
                _ => false
            };
        }
        finally
        {
            image.Position = 0;
        }
    }
}
