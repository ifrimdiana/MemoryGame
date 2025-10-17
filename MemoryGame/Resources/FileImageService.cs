using System.IO;

public class FileImageService
{
    private readonly string _avatarFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "Avatars");
    private readonly string _baseImageFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

    public List<string> GetAvailableAvatars()
    {
        if (!Directory.Exists(_avatarFolder))
            throw new DirectoryNotFoundException($"Folderul de avataruri nu există: {_avatarFolder}");

        return Directory.GetFiles(_avatarFolder, "*.*")
            .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                        f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                        f.EndsWith(".gif", StringComparison.OrdinalIgnoreCase))
            .Select(f => Path.Combine("Images", "Avatars", Path.GetFileName(f)).Replace("\\", "/"))
            .ToList();
    }

    public List<string> LoadImagesFromCategory(string category)
    {
        string categoryFolder = Path.Combine(_baseImageFolder, category);

        if (!Directory.Exists(categoryFolder))
            throw new DirectoryNotFoundException($"Folder not found: {categoryFolder}");

        return Directory.GetFiles(categoryFolder)
            .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                        f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                        f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
            .Select(f => Path.Combine("Images", category, Path.GetFileName(f)))
            .ToList();
    }
}
