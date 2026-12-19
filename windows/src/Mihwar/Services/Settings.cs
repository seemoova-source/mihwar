using System;
using System.IO;

namespace Mihwar.Services;

/// <summary>One line on disk: which shape the user picked.</summary>
public static class Settings
{
    static string PathFile
    {
        get
        {
            var dir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            if (string.IsNullOrEmpty(dir)) dir = Path.GetTempPath();
            var d = Path.Combine(dir, "Mihwar");
            Directory.CreateDirectory(d);
            return Path.Combine(d, "settings.txt");
        }
    }

    public static string Load()
    {
        try
        {
            if (File.Exists(PathFile))
            {
                var t = File.ReadAllText(PathFile).Trim();
                if (t.Length > 0) return t;
            }
        }
        catch { }
        return "night-gold";
    }

    public static void Save(string themeId)
    {
        try { File.WriteAllText(PathFile, themeId); } catch { }
    }
}
