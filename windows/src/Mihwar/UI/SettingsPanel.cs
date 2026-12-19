using System;
using Avalonia;
using Avalonia.Media;

namespace Mihwar.UI;

/// <summary>The settings panel: pick one of the ten shapes.</summary>
public static class SettingsPanel
{
    public const int Cols = 5;
    public const int Rows = 2;

    public static Rect Panel(WheelState s)
    {
        double w = Math.Min(s.Size.Width * 0.66, 980);
        double h = 470;
        return new Rect((s.Size.Width - w) / 2, (s.Size.Height - h) / 2, w, h);
    }

    public static Rect Tile(WheelState s, int i)
    {
        var p = Panel(s);
        int col = i % Cols, row = i / Cols;
        double cw = p.Width / Cols;
        double ch = (p.Height - 96 - 64) / Rows;
        return new Rect(p.X + col * cw, p.Y + 96 + row * ch, cw, ch);
    }

    public static int Hit(Point pt, WheelState s)
    {
        for (int i = 0; i < ThemeRegistry.All.Length; i++)
            if (Tile(s, i).Contains(pt)) return i;
        return -1;
    }

    public static void Draw(DrawingContext c, WheelState s, Palette pal, int current)
    {
        // dim the wheel behind
        c.DrawRectangle(new SolidColorBrush(Color.FromArgb(150, 0, 0, 0)), null, new Rect(s.Size));

        var p = Panel(s);
        var fill = pal.Light
            ? P.LG(0, 0, 1, 1, (0, 0xFFFDFAF3), (1, 0xFFF0E8D9))
            : P.LG(0, 0, 1, 1, (0, 0xFF14110E), (1, 0xFF0A0908));
        c.DrawRectangle(fill, new Pen(P.CA(pal.Gold, 0.55), 1.4), p, 22, 22);

        var gold = new SolidColorBrush(P.Col(pal.GoldSoft));
        var muted = new SolidColorBrush(P.Col(pal.Muted));
        P.Text(c, "الشكل", 24, gold, p.Center.X, p.Y + 40, FontWeight.SemiBold);
        P.Text(c, "اختار شكل العجلة — بيتحفظ ويعود مع كل تشغيل", 13, muted, p.Center.X, p.Y + 70);

        for (int i = 0; i < ThemeRegistry.All.Length; i++)
        {
            var t = ThemeRegistry.All[i];
            var cell = Tile(s, i);
            bool on = i == current;
            var center = new Point(cell.Center.X, cell.Center.Y - 12);
            double r = 40;

            if (on) P.Glow(c, center, r * 1.9, pal.Gold, 0.35);
            var palette = t.Palette;
            c.DrawEllipse(new SolidColorBrush(P.Col(palette.Light ? 0xFFF6F0E4u : 0xFF12100Fu)),
                new Pen(new SolidColorBrush(P.Col(on ? pal.Gold : palette.TileLine)), on ? 2.4 : 1.0), center, r, r);

            for (int k = 0; k < 8; k++)
            {
                var dot = P.OnCircle(center, r * 0.74, -90 + k * 45);
                P.Dot(c, dot, 3.4, palette.Gold, on ? 1 : 0.6);
            }
            P.Dot(c, center, 5.2, palette.Gold, on ? 1 : 0.7);

            P.Text(c, t.Name, 12.5, on ? gold : muted, cell.Center.X, cell.Center.Y + 52, on ? FontWeight.SemiBold : FontWeight.Normal);
        }

        P.Text(c, "S للإعدادات  ·  T للتبديل السريع  ·  Esc للإغلاق", 12, muted, p.Center.X, p.Bottom - 22);
    }
}
