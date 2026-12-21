namespace SportsStore.Web.Services;

public class ImageUploadService : IImageUploadService
{
    private const long MaxFileSizeBytes = 2 * 1024 * 1024; // 2 MB
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private readonly string _uploadRoot;

    public ImageUploadService(IConfiguration configuration, IWebHostEnvironment env)
    {
        var configuredPath = configuration["UPLOAD_PATH"]
            ?? configuration["UploadPath"]
            ?? Path.Combine("wwwroot", "uploads");

        _uploadRoot = Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.Combine(env.ContentRootPath, configuredPath);

        Directory.CreateDirectory(_uploadRoot);
    }

    public async Task<(bool Success, string? RelativeUrl, string? ErrorMessage)> SaveImageAsync(IFormFile file)
    {
        if (file is null || file.Length == 0)
        {
            return (false, null, "Please select a non-empty image file.");
        }

        if (file.Length > MaxFileSizeBytes)
        {
            return (false, null, "Image size must not exceed 2 MB.");
        }

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrEmpty(ext) || !AllowedExtensions.Contains(ext))
        {
            return (false, null, "Only .jpg, .jpeg, .png, and .webp images are allowed.");
        }

        // Verify magic bytes
        byte[] header = new byte[12];
        using (var stream = file.OpenReadStream())
        {
            int read = await stream.ReadAsync(header.AsMemory(0, 12));
            if (!IsValidImageSignature(ext, header, read))
            {
                return (false, null, "File content does not match a valid JPG, PNG, or WebP image.");
            }
        }

        Directory.CreateDirectory(_uploadRoot);
        var fileName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var fullPath = Path.Combine(_uploadRoot, fileName);

        await using (var fs = new FileStream(fullPath, FileMode.CreateNew))
        {
            await file.CopyToAsync(fs);
        }

        return (true, $"/uploads/{fileName}", null);
    }

    public void DeleteImageIfUploaded(string? relativeUrl)
    {
        if (string.IsNullOrWhiteSpace(relativeUrl) || !relativeUrl.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var fileName = Path.GetFileName(relativeUrl);
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return;
        }

        var fullPath = Path.Combine(_uploadRoot, fileName);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }

    private static bool IsValidImageSignature(string ext, byte[] header, int bytesRead)
    {
        if (bytesRead < 3)
        {
            return false;
        }

        return ext.ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => bytesRead >= 8
                && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47
                && header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A,
            ".webp" => bytesRead >= 12
                && header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F'
                && header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P',
            _ => false
        };
    }
}
