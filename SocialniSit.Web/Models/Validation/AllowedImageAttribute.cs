using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SocialniSit.Web.Models.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class AllowedImageAttribute : ValidationAttribute
{
    public AllowedImageAttribute()
        : base("Obrázek musí být platný soubor JPG, PNG nebo WebP.")
    {
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null || value is IFormFile { Length: 0 })
        {
            return ValidationResult.Success;
        }

        if (value is not IFormFile file)
        {
            return new ValidationResult(ErrorMessage);
        }

        Span<byte> header = stackalloc byte[12];
        using var stream = file.OpenReadStream();
        var bytesRead = 0;

        while (bytesRead < header.Length)
        {
            var read = stream.Read(header.Slice(bytesRead));
            if (read == 0)
            {
                break;
            }

            bytesRead += read;
        }

        var extension = Path.GetExtension(file.FileName);

        var isJpeg = bytesRead >= 3
            && header[0] == 0xFF
            && header[1] == 0xD8
            && header[2] == 0xFF
            && (extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase)
                || extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase));

        var isPng = bytesRead >= 8
            && header[0] == 0x89
            && header[1] == 0x50
            && header[2] == 0x4E
            && header[3] == 0x47
            && header[4] == 0x0D
            && header[5] == 0x0A
            && header[6] == 0x1A
            && header[7] == 0x0A
            && extension.Equals(".png", StringComparison.OrdinalIgnoreCase);

        var isWebp = bytesRead >= 12
            && header[0] == 0x52
            && header[1] == 0x49
            && header[2] == 0x46
            && header[3] == 0x46
            && header[8] == 0x57
            && header[9] == 0x45
            && header[10] == 0x42
            && header[11] == 0x50
            && extension.Equals(".webp", StringComparison.OrdinalIgnoreCase);

        return isJpeg || isPng || isWebp
            ? ValidationResult.Success
            : new ValidationResult(ErrorMessage);
    }
}
