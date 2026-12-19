using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Mihwar;
using Mihwar.UI;

internal static class Shots
{
    [STAThread]
    public static void Main(string[] args)
    {
        string outDir = args.Length > 0 ? args[0] : "/workspace/mihwar/shots";
        Directory.CreateDirectory(outDir);

        AppBuilder.Configure<App>()
            .UseSkia()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
            .SetupWithoutStarting();

        var only = args.Skip(1).ToArray();

        foreach (var theme in ThemeRegistry.All)
        {
            if (only.Length > 0 && !only.Contains(theme.Id)) continue;

            var state = WheelState.Sample();
            state.ThemeName = theme.Name;
            state.Time = 2.5;

            var window = new WheelWindow(state, theme);
            if (Environment.GetEnvironmentVariable("MIHWAR_SETTINGS") == "1")
                window.View.SettingsOpen = true;
            if (Environment.GetEnvironmentVariable("MIHWAR_CATS") == "1")
            {
                window.View.Start();
                if (Environment.GetEnvironmentVariable("MIHWAR_LEVEL") == "1")
                {
                    var first = window.View.State.CategoryEntries.FirstOrDefault();
                    if (first != null) window.View.EnterCategory(first);
                }
            }
            window.Show();
            Dispatcher.UIThread.RunJobs();

            var frame = window.CaptureRenderedFrame();
            if (frame == null)
            {
                Console.WriteLine($"FAIL {theme.Id}: no frame");
                continue;
            }

            var prefix = Environment.GetEnvironmentVariable("MIHWAR_SETTINGS") == "1" ? "settings-"
                : Environment.GetEnvironmentVariable("MIHWAR_CATS") == "1"
                    ? (Environment.GetEnvironmentVariable("MIHWAR_LEVEL") == "1" ? "catlevel-" : "cats-")
                    : "theme-";
            var path = Path.Combine(outDir, prefix + theme.Id + ".png");
            frame.Save(path);
            Console.WriteLine($"OK {theme.Id} -> {path}");
        }

        Console.WriteLine("done");
    }
}
