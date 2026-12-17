namespace ChudoObuv.Forms;

public static class ImageStore
{
    private static readonly Dictionary<string, Image?> cache = new(StringComparer.OrdinalIgnoreCase);

    public static string GetPath(string fileName)
    {
        return Path.Combine(AppContext.BaseDirectory, "resources", fileName);
    }

    public static Image? GetProductImage(string? fileName)
    {
        Image? image = string.IsNullOrWhiteSpace(fileName) ? null : Load(Path.GetFileName(fileName));
        return image ?? Load("picture.png");
    }

    public static Image? Load(string fileName)
    {
        if (cache.TryGetValue(fileName, out Image? cached))
        {
            return cached;
        }
        Image? image = null;
        try
        {
            using var stream = File.OpenRead(GetPath(fileName));
            using var source = Image.FromStream(stream);
            image = new Bitmap(source);
        }
        catch (Exception exception) when (exception is IOException or ArgumentException or UnauthorizedAccessException)
        {
            // Отсутствующий или повреждённый файл заменяется заглушкой
        }
        cache[fileName] = image;
        return image;
    }
}
