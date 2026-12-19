using Avalonia.Media.Imaging;

namespace Mihwar.Model;

public sealed class AppEntry
{
    public string Name { get; set; } = "";
    public string Glyph { get; set; } = "app";
    public string? Target { get; set; }
    public string? Arguments { get; set; }
    public int WindowCount { get; set; }
    public string[] WindowTitles { get; set; } = System.Array.Empty<string>();
    public bool Running => WindowCount > 0;
    public Bitmap? Icon { get; set; }
    public bool IsSystem { get; set; }
    public string? SystemAction { get; set; }
    public string Category { get; set; } = "أخرى";
    public bool IsCategory { get; set; }
    public string? CategoryKey { get; set; }
    public int AppCount { get; set; }
}

public sealed class WindowEntry
{
    public string AppName { get; set; } = "";
    public string Title { get; set; } = "";
    public long Handle { get; set; }
    public string Glyph { get; set; } = "app";
    public bool IsCurrent { get; set; }
}
