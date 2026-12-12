namespace AniGame.Server;

public static class StaticFiles
{
    public static string GetContentType(string filePath)
    {
        string extension = Path.GetExtension(filePath).ToLowerInvariant();

        return extension switch
        {
            ".html" => "text/html; charset=utf-8",
            ".css" => "text/css; charset=utf-8",
            ".js" => "text/javascript; charset=utf-8",
            ".png" => "image/png",
            ".jpg" => "image/jpeg",
            ".jpeg" => "image/jpeg",
            ".avif" => "image/avif",
            ".webp" => "image/webp",
            ".svg" => "image/svg+xml",
            ".gif" => "image/gif",
            ".ico" => "image/x-icon",
            ".woff" => "font/woff",
            ".woff2" => "font/woff2",
            _ => "application/octet-stream"
        };
    }

    public static string? GetFilePath(string rootPath, string? path)
    {
        if (string.IsNullOrEmpty(path) || !path.StartsWith('/'))
            return null;

        string relativePath = Uri.UnescapeDataString(path[1..]);
        string[] parts = relativePath.Split('/');

        foreach (string part in parts)
        {
            if (string.IsNullOrEmpty(part) ||
                part.EndsWith('.') ||
                part.EndsWith(' ') ||
                part.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                part.Contains('\\') ||
                part.Contains(':'))
            {
                return null;
            }
        }

        string filePath = Path.GetFullPath(
            Path.Combine(rootPath, relativePath));

        string rootDirectory = Path.GetFullPath(rootPath) + Path.DirectorySeparatorChar;

        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

        if (!filePath.StartsWith(rootDirectory, comparison))
            return null;

        return filePath;
    }
}