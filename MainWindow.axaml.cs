using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Input;
using Avalonia.Interactivity;
using System;
using System.IO;
using System.Linq;

namespace XenoOS;

public partial class MainWindow : Window
{
    private readonly string dataPath =
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "XenoOS",
            "Files"
        );

    private Border? startMenu;
    private Border? appWindow;
    private TextBlock? appTitle;
    private ContentControl? appBody;

    public MainWindow()
    {
        InitializeComponent();

        Directory.CreateDirectory(dataPath);

        Title = "XenoOS Desktop";
        Content = BuildDesktop();
    }

    // =========================
    // DESKTOP
    // =========================

    private Control BuildDesktop()
    {
        var root = new Grid();

        root.RowDefinitions.Add(
            new RowDefinition(1, GridUnitType.Star));

        root.RowDefinitions.Add(
            new RowDefinition(56, GridUnitType.Pixel));

        var desktop = new Grid();

        // Default Frutiger Aero gradient
        desktop.Background = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(
                0, 0, RelativeUnit.Relative),

            EndPoint = new RelativePoint(
                1, 1, RelativeUnit.Relative),

            GradientStops =
            {
                new GradientStop(
                    Color.Parse("#42C7E8"), 0),

                new GradientStop(
                    Color.Parse("#B5F0E7"), 0.55),

                new GradientStop(
                    Color.Parse("#39A8C9"), 1)
            }
        };

        // Optional wallpaper
        string wallpaper = Path.Combine(
            AppContext.BaseDirectory,
            "Assets",
            "Wallpapers",
            "frutiger-aero.jpg"
        );

        if (File.Exists(wallpaper))
        {
            desktop.Background = new ImageBrush
            {
                Source = new Bitmap(wallpaper),
                Stretch = Stretch.UniformToFill
            };
        }

        var icons = new StackPanel
        {
            Spacing = 15,
            Margin = new Thickness(18, 18, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top
        };

        icons.Children.Add(
            DesktopIcon("🖥️", "Computer",
                () => OpenApp("System Info")));

        icons.Children.Add(
            DesktopIcon("📁", "Explorer",
                () => OpenApp("Explorer")));

        icons.Children.Add(
            DesktopIcon("📝", "Notepad",
                () => OpenApp("Notepad")));

        icons.Children.Add(
            DesktopIcon("⚙️", "Settings",
                () => OpenApp("Settings")));

        desktop.Children.Add(icons);

        root.Children.Add(desktop);

        // Taskbar
        var taskbar = BuildTaskbar();

        Grid.SetRow(taskbar, 1);
        root.Children.Add(taskbar);

        // Application window
        appWindow = BuildAppWindow();

        appWindow.IsVisible = false;
        appWindow.HorizontalAlignment =
            HorizontalAlignment.Center;

        appWindow.VerticalAlignment =
            VerticalAlignment.Center;

        root.Children.Add(appWindow);

        // Start menu
        startMenu = BuildStartMenu();

        startMenu.IsVisible = false;
        startMenu.HorizontalAlignment =
            HorizontalAlignment.Left;

        startMenu.VerticalAlignment =
            VerticalAlignment.Bottom;

        startMenu.Margin = new Thickness(
            10, 0, 0, 64);

        Grid.SetRowSpan(startMenu, 2);

        root.Children.Add(startMenu);

        return root;
    }

    // =========================
    // DESKTOP ICONS
    // =========================

    private Button DesktopIcon(
        string icon,
        string name,
        Action action)
    {
        var content = new StackPanel
        {
            Spacing = 4,
            HorizontalAlignment =
                HorizontalAlignment.Center
        };

        content.Children.Add(new TextBlock
        {
            Text = icon,
            FontSize = 29,
            HorizontalAlignment =
                HorizontalAlignment.Center
        });

        content.Children.Add(new TextBlock
        {
            Text = name,
            Foreground = Brushes.White,
            FontSize = 12,
            HorizontalAlignment =
                HorizontalAlignment.Center
        });

        var button = new Button
        {
            Content = content,
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(8)
        };

        button.Click += (_, _) => action();

        return button;
    }

    // =========================
    // TASKBAR
    // =========================

    private Control BuildTaskbar()
    {
        var bar = new Border
        {
            Background = new SolidColorBrush(
                Color.FromArgb(220, 205, 245, 250)),

            BorderBrush = new SolidColorBrush(
                Color.Parse("#FFFFFF")),

            BorderThickness = new Thickness(0, 1, 0, 0)
        };

        var layout = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(
                    1, GridUnitType.Star),

                new ColumnDefinition(
                    140, GridUnitType.Pixel)
            }
        };

        var left = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            VerticalAlignment = VerticalAlignment.Center,
            Spacing = 7,
            Margin = new Thickness(8, 0)
        };

        var startButton = new Button
        {
            Content = "🌐 Start",
            FontSize = 14,
            Padding = new Thickness(15, 7),
            Background = new SolidColorBrush(
                Color.Parse("#E7FFFFFF"))
        };

        startButton.Click += (_, _) =>
        {
            if (startMenu != null)
                startMenu.IsVisible =
                    !startMenu.IsVisible;
        };

        left.Children.Add(startButton);

        left.Children.Add(TaskButton(
            "📁", "Explorer",
            () => OpenApp("Explorer")));

        left.Children.Add(TaskButton(
            "📝", "Notepad",
            () => OpenApp("Notepad")));

        left.Children.Add(TaskButton(
            "⚙️", "Settings",
            () => OpenApp("Settings")));

        Grid.SetColumn(left, 0);
        layout.Children.Add(left);

        var clock = new TextBlock
        {
            Text = DateTime.Now.ToString("HH:mm\n dd/MM/yyyy"),
            FontSize = 11,
            Foreground = Brushes.DarkSlateGray,
            TextAlignment = TextAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        var timer = new Avalonia.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };

        timer.Tick += (_, _) =>
        {
            clock.Text =
                DateTime.Now.ToString("HH:mm\n dd/MM/yyyy");
        };

        timer.Start();

        Grid.SetColumn(clock, 1);
        layout.Children.Add(clock);

        bar.Child = layout;

        return bar;
    }

    private Button TaskButton(
        string icon,
        string name,
        Action action)
    {
        var button = new Button
        {
            Content = icon + " " + name,
            Padding = new Thickness(9, 7),
            Background = Brushes.Transparent
        };

        button.Click += (_, _) => action();

        return button;
    }

    // =========================
    // START MENU
    // =========================

    private Border BuildStartMenu()
    {
        var panel = new Border
        {
            Width = 290,
            Padding = new Thickness(15),
            Background = new SolidColorBrush(
                Color.FromArgb(245, 230, 250, 255)),

            BorderBrush = Brushes.White,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10)
        };

        var content = new StackPanel
        {
            Spacing = 9
        };

        content.Children.Add(new TextBlock
        {
            Text = "XenoOS",
            FontSize = 23,
            FontWeight = FontWeight.Bold,
            Foreground = Brushes.DarkSlateBlue
        });

        content.Children.Add(new TextBlock
        {
            Text = "Welcome back, Xeno!",
            Foreground = Brushes.SlateGray,
            Margin = new Thickness(0, 0, 0, 10)
        });

        AddMenuButton(content, "📁 Explorer",
            () => OpenApp("Explorer"));

        AddMenuButton(content, "📝 Notepad",
            () => OpenApp("Notepad"));

        AddMenuButton(content, "⚙️ Settings",
            () => OpenApp("Settings"));

        AddMenuButton(content, "🖥️ System Info",
            () => OpenApp("System Info"));

        AddMenuButton(content, "ℹ️ About XenoOS",
            () => OpenApp("About"));

        content.Children.Add(new Separator());

        AddMenuButton(content, "⏻ Shut Down",
            () => Close());

        panel.Child = content;

        return panel;
    }

    private void AddMenuButton(
        StackPanel parent,
        string text,
        Action action)
    {
        var button = new Button
        {
            Content = text,
            HorizontalContentAlignment =
                HorizontalAlignment.Left,

            Padding = new Thickness(10),
            Background = Brushes.Transparent
        };

        button.Click += (_, _) =>
        {
            if (startMenu != null)
                startMenu.IsVisible = false;

            action();
        };

        parent.Children.Add(button);
    }

    // =========================
    // APPLICATION WINDOW
    // =========================

    private Border BuildAppWindow()
    {
        var window = new Border
        {
            Width = 760,
            Height = 480,
            MaxWidth = 1000,
            MaxHeight = 650,

            Background = new SolidColorBrush(
                Color.Parse("#F2F8FC")),

            BorderBrush = Brushes.White,
            BorderThickness = new Thickness(2),
            CornerRadius = new CornerRadius(10),

            BoxShadow = new BoxShadows(
                new BoxShadow
                {
                    Blur = 25,
                    Color = Color.FromArgb(
                        90, 0, 40, 80),
                    OffsetY = 8
                })
        };

        var layout = new Grid();

        layout.RowDefinitions.Add(
            new RowDefinition(42, GridUnitType.Pixel));

        layout.RowDefinitions.Add(
            new RowDefinition(1, GridUnitType.Star));

        // Window title bar
        var titleBar = new Grid
        {
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(
                    0, 0, RelativeUnit.Relative),

                EndPoint = new RelativePoint(
                    0, 1, RelativeUnit.Relative),

                GradientStops =
                {
                    new GradientStop(
                        Color.Parse("#DFFFFFFF"), 0),

                    new GradientStop(
                        Color.Parse("#9ACDE8"), 1)
                }
            },

            ColumnDefinitions =
            {
                new ColumnDefinition(
                    1, GridUnitType.Star),

                new ColumnDefinition(
                    GridLength.Auto)
            }
        };

        appTitle = new TextBlock
        {
            Text = "XenoOS Application",
            FontWeight = FontWeight.Bold,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(12, 0)
        };

        Grid.SetColumn(appTitle, 0);
        titleBar.Children.Add(appTitle);

        var close = new Button
        {
            Content = "✕",
            Width = 42,
            Background = new SolidColorBrush(
                Color.Parse("#DDEB7070"))
        };

        close.Click += (_, _) =>
        {
            window.IsVisible = false;
        };

        Grid.SetColumn(close, 1);
        titleBar.Children.Add(close);

        Grid.SetRow(titleBar, 0);
        layout.Children.Add(titleBar);

        appBody = new ContentControl
        {
            Margin = new Thickness(15)
        };

        Grid.SetRow(appBody, 1);
        layout.Children.Add(appBody);

        window.Child = layout;

        return window;
    }

    // =========================
    // APP MANAGER
    // =========================

    private void OpenApp(string name)
    {
        if (appWindow == null ||
            appTitle == null ||
            appBody == null)
            return;

        appTitle.Text = name;

        appBody.Content = name switch
        {
            "Explorer" => ExplorerApp(),
            "Notepad" => NotepadApp(),
            "Settings" => SettingsApp(),
            "System Info" => SystemInfoApp(),
            "About" => AboutApp(),
            _ => new TextBlock
            {
                Text = "Application not found."
            }
        };

        appWindow.IsVisible = true;
        appWindow.ZIndex = 10;
    }

    // =========================
    // EXPLORER
    // =========================

    private Control ExplorerApp()
    {
        var layout = new StackPanel
        {
            Spacing = 12
        };

        layout.Children.Add(new TextBlock
        {
            Text = "Xeno Explorer",
            FontSize = 22,
            FontWeight = FontWeight.Bold
        });

        layout.Children.Add(new TextBlock
        {
            Text = dataPath,
            FontSize = 11,
            Foreground = Brushes.Gray
        });

        var list = new StackPanel
        {
            Spacing = 7
        };

        foreach (string file in Directory.GetFiles(dataPath))
        {
            list.Children.Add(new TextBlock
            {
                Text = "📄 " + Path.GetFileName(file),
                FontSize = 14
            });
        }

        layout.Children.Add(new ScrollViewer
        {
            Content = list,
            MaxHeight = 300
        });

        return layout;
    }

    // =========================
    // NOTEPAD
    // =========================

    private Control NotepadApp()
    {
        var layout = new StackPanel
        {
            Spacing = 10
        };

        layout.Children.Add(new TextBlock
        {
            Text = "Xeno Notepad",
            FontSize = 22,
            FontWeight = FontWeight.Bold
        });

        var editor = new TextBox
        {
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            MinHeight = 280,
            VerticalAlignment = VerticalAlignment.Stretch,
            Watermark = "Start writing..."
        };

        var save = new Button
        {
            Content = "💾 Save Notes",
            Padding = new Thickness(15, 8)
        };

        save.Click += (_, _) =>
        {
            string path = Path.Combine(
                dataPath, "notes.txt");

            File.WriteAllText(
                path, editor.Text ?? "");

            save.Content = "Saved successfully!";
        };

        layout.Children.Add(editor);
        layout.Children.Add(save);

        return layout;
    }

    // =========================
    // SETTINGS
    // =========================

    private Control SettingsApp()
    {
        var layout = new StackPanel
        {
            Spacing = 12
        };

        layout.Children.Add(new TextBlock
        {
            Text = "Xeno Settings",
            FontSize = 22,
            FontWeight = FontWeight.Bold
        });

        layout.Children.Add(new TextBlock
        {
            Text = "Personalization",
            FontWeight = FontWeight.Bold
        });

        layout.Children.Add(new TextBlock
        {
            Text = "Theme: Windows 7 Aero / Frutiger Aero"
        });

        layout.Children.Add(new TextBlock
        {
            Text = "Wallpaper: frutiger-aero.jpg"
        });

        layout.Children.Add(new TextBlock
        {
            Text = "More settings coming soon!"
        });

        return layout;
    }

    // =========================
    // SYSTEM INFO
    // =========================

    private Control SystemInfoApp()
    {
        var layout = new StackPanel
        {
            Spacing = 9
        };

        layout.Children.Add(new TextBlock
        {
            Text = "System Information",
            FontSize = 22,
            FontWeight = FontWeight.Bold
        });

        string[] information =
        {
            "OS: XenoOS",
            "Version: 0.1.0",
            "Developer: Xeno",
            "Framework: .NET / Avalonia",
            "Machine: " + Environment.MachineName,
            "Processor Cores: " + Environment.ProcessorCount,
            "Architecture: " + System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture,
            "Runtime: " + Environment.Version
        };

        foreach (string info in information)
        {
            layout.Children.Add(new TextBlock
            {
                Text = info,
                FontSize = 14
            });
        }

        return layout;
    }

    // =========================
    // ABOUT
    // =========================

    private Control AboutApp()
    {
        return new StackPanel
        {
            Spacing = 12,
            Children =
            {
                new TextBlock
                {
                    Text = "🌊 XenoOS",
                    FontSize = 30,
                    FontWeight = FontWeight.Bold
                },

                new TextBlock
                {
                    Text = "Version 0.1.0"
                },

                new TextBlock
                {
                    Text = "Created by Xeno."
                },

                new TextBlock
                {
                    Text = "A refreshing desktop experience inspired by Windows 7 Aero and Frutiger Aero.",
                    TextWrapping = TextWrapping.Wrap
                }
            }
        };
    }
}
