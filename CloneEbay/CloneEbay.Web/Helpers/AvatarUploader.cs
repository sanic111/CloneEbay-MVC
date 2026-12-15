namespace CloneEbay.Web.Helpers;

/// <summary>Saves avatars under wwwroot/uploads/avatars with a random file name.
/// For several web replicas switch this class to a shared storage (S3, Azure Blob, ...).</summary>
public class AvatarUploader
{
    public const long MaxBytes = 2 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

    private readonly IWebHostEnvironment _env;

    public AvatarUploader(IWebHostEnvironment env)
    {
        _env = env;
    }

    /// <summary>Returns (url, null) on success or (null, errorMessage).</summary>
    public async Task<(string? Url, string? Error)> SaveAsync(IFormFile file, int userId)
    {
        if (file.Length == 0) return (null, "The selected file is empty.");
        if (file.Length > MaxBytes) return (null, "The image must not be larger than 2 MB.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension)) return (null, "Only .jpg, .jpeg, .png and .webp images are allowed.");
        if (file.ContentType == null || !file.ContentType.StartsWith("image/")) return (null, "The file is not an image.");

        var folder = Path.Combine(_env.WebRootPath, "uploads", "avatars");
        Directory.CreateDirectory(folder);

        var fileName = $"{userId}_{Guid.NewGuid():N}{extension}";
        await using (var stream = File.Create(Path.Combine(folder, fileName)))
        {
            await file.CopyToAsync(stream);
        }
        return ($"/uploads/avatars/{fileName}", null);
    }

    /// <summary>Deletes an old avatar, only when it is one of our own uploads.</summary>
    public void DeleteLocal(string? url)
    {
        const string prefix = "/uploads/avatars/";
        if (string.IsNullOrEmpty(url) || !url.StartsWith(prefix)) return;

        var name = Path.GetFileName(url); // strips any path tricks
        var path = Path.Combine(_env.WebRootPath, "uploads", "avatars", name);
        if (File.Exists(path)) File.Delete(path);
    }
}
