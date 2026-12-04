
using System.Collections.Generic;
using System.Linq;

namespace XenoOS.Core;

public class FileSystem
{
    private readonly Dictionary<string, string> files = new();

    private readonly HashSet<string> directories = new()
    {
        "/",
        "/Desktop",
        "/Documents",
        "/Downloads",
        "/Pictures",
        "/Music",
        "/Videos"
    };

    public IEnumerable<string> GetDirectories()
    {
        return directories.OrderBy(path => path);
    }

    public IEnumerable<string> GetFiles()
    {
        return files.Keys.OrderBy(path => path);
    }

    public void CreateDirectory(string path)
    {
        path = NormalizePath(path);
        directories.Add(path);
    }

    public void WriteFile(string path, string content)
    {
        path = NormalizePath(path);

        string? parent = GetParentPath(path);

        if (parent is not null && !directories.Contains(parent))
        {
            CreateDirectory(parent);
        }

        files[path] = content;
    }

    public string? ReadFile(string path)
    {
        path = NormalizePath(path);

        return files.TryGetValue(path, out var content)
            ? content
            : null;
    }

    public bool Exists(string path)
    {
        path = NormalizePath(path);

        return files.ContainsKey(path) ||
               directories.Contains(path);
    }

    public bool DeleteFile(string path)
    {
        path = NormalizePath(path);
        return files.Remove(path);
    }

    private static string NormalizePath(string path)
    {
        return "/" + path.Replace('\\', '/').Trim('/');
    }

    private static string? GetParentPath(string path)
    {
        int index = path.LastIndexOf('/');

        if (index <= 0)
            return "/";

        return path[..index];
    }
}
