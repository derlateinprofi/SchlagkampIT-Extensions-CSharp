using Microsoft.Extensions.Logging;

namespace SchlagkampIT.Extensions;

public static class IOExtensions
{
    public static bool EnsureDirectory(this string? path, bool clearDirectory = false)
    {
        try
        {
            if (string.IsNullOrEmpty(path)) return false;
            if (clearDirectory)
            {
                EnsureDeletedDirectory(path);
            }

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            return true;
        }
        catch (Exception ex)
        {
            Log.CreateLogger(typeof(IOExtensions)).LogError(ex, "Error ensuring directory: {Path}", path);
            return false;
        }
    }

    public static bool EnsureDeletedFile(this string? path)
    {
        try
        {
            if (string.IsNullOrEmpty(path)) return true;
            if (File.Exists(path))
            {
                File.Delete(path);
            }
            return true;
        }
        catch (Exception ex)
        {
            Log.CreateLogger(typeof(IOExtensions)).LogError(ex, "Error deleting file: {Path}", path);
            return false;
        }
    }

    public static bool EnsureDeletedDirectory(this string? path)
    {
        try
        {
            if (string.IsNullOrEmpty(path)) return true;
            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }
            return true;
        }
        catch (Exception ex)
        {
            Log.CreateLogger(typeof(IOExtensions)).LogError(ex, "Error deleting directory: {Path}", path);
            return false;
        }
    }

    public static IEnumerable<string> EnumerateFilesBottomUp(this DirectoryInfo dir, string searchPattern = "*", SearchOption searchOption = SearchOption.TopDirectoryOnly)
    {
        if (searchOption == SearchOption.AllDirectories)
        {
            foreach (var subDir in dir.GetDirectories())
            {
                foreach (var file in subDir.EnumerateFilesBottomUp(searchPattern, searchOption))
                {
                    yield return file;
                }
            }
        }

        foreach (var file in dir.GetFiles(searchPattern))
        {
            yield return file.FullName;
        }
    }

    public static IEnumerable<string> EnumerateFilesBottomUp(this string path, string searchPattern = "*", SearchOption searchOption = SearchOption.TopDirectoryOnly)
    {
        if (searchOption == SearchOption.AllDirectories)
        {
            foreach (var subDir in Directory.GetDirectories(path))
            {
                foreach (var file in subDir.EnumerateFilesBottomUp(searchPattern, searchOption))
                {
                    yield return file;
                }
            }
        }

        foreach (var file in Directory.GetFiles(path, searchPattern))
        {
            yield return file;
        }
    }

    public static IEnumerable<string> EnumerateFilesWithExtensions(string path, string[] extensions, SearchOption searchOption)
    {
        foreach (var ext in extensions)
        {
            foreach (var file in Directory.EnumerateFiles(path, ext, searchOption))
            {
                yield return file;
            }
        }
    }

    public static string FormatSize(long bytes)
    {
        string[] sizeUnits = { "B", "KB", "MB", "GB", "TB", "PB", "EB" };
        double size = bytes;
        int unitIndex = 0;

        while (size >= 1024 && unitIndex < sizeUnits.Length - 1)
        {
            size /= 1024;
            unitIndex++;
        }

        return $"{size:0.00} {sizeUnits[unitIndex]}";
    }
}
