using System;
using System.Collections.Generic;
using Avalonia;
using Mihwar.Model;

namespace Mihwar.UI;

public sealed record Palette(
    uint Bg0, uint Bg1, uint Gold, uint GoldSoft, uint Text, uint Muted,
    uint TileFill, uint TileLine, uint Glow, bool Light);

public sealed class WheelState
{
    public Size Size { get; set; } = new(1600, 1000);
    public double Time { get; set; }
    public int Hover { get; set; } = 2;
    public bool HoverActive { get; set; } = true;
    public string Search { get; set; } = "";
    public bool SearchActive { get; set; }
    public List<AppEntry> Apps { get; set; } = new();
    public List<WindowEntry> Windows { get; set; } = new();
    public string ThemeName { get; set; } = "";
    public bool ShowChrome { get; set; } = true;
    public const int PageSize = 12;
    public int Level { get; set; }               // 0 = categories, 1 = apps of one category
    public string? CategoryKey { get; set; }
    public int Page { get; set; }
    public List<AppEntry> AllApps { get; set; } = new();
    public List<AppEntry> CategoryEntries { get; set; } = new();
    public List<AppEntry> Source { get; set; } = new();
    public int PageCount => Math.Max(1, (Source.Count + PageSize - 1) / PageSize);
    public double TurnStart { get; set; } = -10;
    public int TurnDir { get; set; } = 1;

    /// <summary>eased offset (degrees) while a page/category change is still animating</summary>
    public double TurnOffset
    {
        get
        {
            double k = Math.Clamp((Time - TurnStart) / 0.28, 0, 1);
            return (1 - k) * (1 - k) * 34 * TurnDir;
        }
    }

    public Point Center => new(Size.Width * 0.695, Size.Height * 0.515);
    public double Radius => Math.Min(Size.Height * 0.345, 340);

    public AppEntry? HoveredApp => Hover >= 0 && Hover < Apps.Count ? Apps[Hover] : null;

    public int Count => Apps.Count;

    public Point[] ItemPoints(double radius, double startDeg = -90)
    {
        int n = Math.Max(1, Apps.Count);
        var pts = new Point[n];
        for (int i = 0; i < n; i++)
            pts[i] = P.OnCircle(Center, radius, startDeg + i * (360.0 / n));
        return pts;
    }

    public static WheelState Sample()
    {
        var s = new WheelState();
        var names = new (string Name, string Glyph, int Win, string Cat)[]
        {
            ("الملفات", "files", 2, "النظام"),
            ("كروم", "browser", 4, "إنترنت"),
            ("وورد", "word", 3, "إنتاجية"),
            ("VS Code", "code", 1, "برمجة"),
            ("واتساب", "chat", 0, "تواصل"),
            ("سبوتيفاي", "music", 0, "وسائط"),
            ("الصوت", "volume", 0, "النظام"),
            ("واي فاي", "wifi", 0, "النظام"),
            ("بلوتوث", "bluetooth", 0, "النظام"),
            ("الإعدادات", "settings", 0, "النظام")
        };
        foreach (var (n, g, w, cat) in names)
            s.Apps.Add(new AppEntry { Name = n, Glyph = g, WindowCount = w, Category = cat });

        s.Windows.Add(new WindowEntry { AppName = "وورد", Title = "رواية «بيت في ألف بيت»", IsCurrent = true, Glyph = "word" });
        s.Windows.Add(new WindowEntry { AppName = "وورد", Title = "فهرس الروايات — فصل ٤", Glyph = "word" });
        s.Windows.Add(new WindowEntry { AppName = "كروم", Title = "مكتبة السراج — الرئيسية", Glyph = "browser" });
        return s;
    }
}
