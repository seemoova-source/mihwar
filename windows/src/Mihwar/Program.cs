using System;
using Avalonia;

namespace Mihwar;

internal static class Program
{
    public static bool Demo;
    public static string? ShotPath;

    [STAThread]
    public static void Main(string[] args)
    {
        Demo = Array.IndexOf(args, "--demo") >= 0;
        foreach (var a in args) if (a.StartsWith("--shot=")) ShotPath = a.Substring(7);
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}
