namespace Library.MVC.Services;

/// <summary>Saves and deletes cover images under wwwroot/uploads/covers.</summary>
public static class ImageStorage
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxFileSize = 2 * 1024 * 1024; // 2 MB

    public static bool IsSupported(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return false;

        if (file.Length > MaxFileSize)
            return false;

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        return AllowedExtensions.Contains(extension);
    }

    public static async Task<string> SaveAsync(IFormFile file, string webRootPath)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var folder = Path.Combine(webRootPath, "uploads", "covers");
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(folder, fileName);

        await using var stream = File.Create(fullPath);
        await file.CopyToAsync(stream);

        return $"/uploads/covers/{fileName}";
    }

    public static void Delete(string? relativePath, string webRootPath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return;

        // Only ever touch files inside our own uploads folder.
        var fileName = Path.GetFileName(relativePath);
        var fullPath = Path.Combine(webRootPath, "uploads", "covers", fileName);

        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}
