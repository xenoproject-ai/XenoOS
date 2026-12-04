
using System;
using System.Collections.Generic;
using System.Linq;

namespace XenoOS.Core;

public sealed class DesktopApp
{
    public string Id { get; }
    public string Name { get; }
    public string Description { get; }

    public DesktopApp(string id, string name, string description)
    {
        Id = id;
        Name = name;
        Description = description;
    }
}

public class AppManager
{
    public List<DesktopApp> InstalledApps { get; } = new()
    {
        new("explorer", "File Explorer", "Browse your files"),
        new("notepad", "Notepad", "Simple text editor"),
        new("settings", "Settings", "Customize XenoOS"),
        new("terminal", "Terminal", "Command line interface"),
        new("system-info", "System Information", "View system details"),
        new("about", "About XenoOS", "Learn about XenoOS")
    };

    public event Action<DesktopApp>? AppLaunchRequested;

    public void Launch(string appId)
    {
        var app = InstalledApps.FirstOrDefault(
            item => item.Id == appId);

        if (app is null)
            return;

        AppLaunchRequested?.Invoke(app);
    }

    public DesktopApp? FindApp(string appId)
    {
        return InstalledApps.FirstOrDefault(
            item => item.Id == appId);
    }
}
