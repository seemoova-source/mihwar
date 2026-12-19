using System;
using Avalonia;
using Avalonia.Media;
using Mihwar.UI;

namespace Mihwar.Themes;

/// <summary>البورسلين — the calm light theme: ivory, old gold, soft shadows.</summary>
public sealed class Porcelain : IWheelTheme
{
    public string Id => "porcelain";
    public string Name => "البورسلين";
    public string Tagline => "أبيض عاجي، ذهب قديم، ظلال ناعمة";

    public Palette Palette { get; } = new(
        0xFFEFE8DC, 0xFFE3D9C8, 0xFF8A6212, 0xFF6B4A0C, 0xFF1F1912, 0xFF5E4E36,
        0xF2FFFFFF, 0x998A6212, 0x8A6212, true);

    public void DrawBackground(DrawingContext c, WheelState s)
    {
        var b = new Rect(s.Size);
        c.DrawRectangle(P.LG(0, 0, 0.85, 1,
            (0, 0xFFF3EDE2), (0.42, 0xFFEDE4D6), (1, 0xFFE2D6C2)), null, b);

        P.Glow(c, new Point(s.Size.Width * 0.16, s.Size.Height * 0.08), 560, 0xC9A55C, 0.18, 16);
        P.Glow(c, new Point(s.Size.Width * 0.95, s.Size.Height * 0.1), 520, 0xD8C08A, 0.22, 16);
        P.Glow(c, new Point(s.Size.Width * 0.3, s.Size.Height * 1.05), 600, 0xB9A184, 0.14, 16);

        // fine gold guilloche rings, very quiet
        for (int i = 0; i < 4; i++)
        {
            double r = s.Radius * (1.06 + i * 0.13);
            P.Arc(c, s.Center, r, s.Time * 4 + i * 70, 140, new Pen(P.CA(0x986F28, 0.07), 1.0));
        }
    }

    public void DrawWheel(DrawingContext c, WheelState s)
    {
        var center = s.Center;
        double R = s.Radius;

        // porcelain plate shadow + rim
        P.Glow(c, center, R * 1.3, 0x8A6A2A, 0.26, 16);
        c.DrawEllipse(P.LG(0, 0, 1, 1, (0, 0xFFFFFFFF), (1, 0xFFF3EBDC)), new Pen(P.CA(0x8A6212, 0.65), 2.0),
            center, R * 1.06, R * 1.06);
        c.DrawEllipse(null, new Pen(P.CA(0x8A6212, 0.75), 1.4), center, R * 0.965, R * 0.965);
        c.DrawEllipse(null, new Pen(P.CA(0x8A6212, 0.40), 1.1), center, R * 0.885, R * 0.885);

        // delicate radial ticks
        int n = Math.Max(1, s.Count);
        for (int i = 0; i < n * 4; i++)
        {
            double a = i * (360.0 / (n * 4));
            bool major = i % 4 == 0;
            var p0 = P.OnCircle(center, R * 0.97, a);
            var p1 = P.OnCircle(center, R * (major ? 1.03 : 1.0), a);
            c.DrawLine(new Pen(P.CA(0x8A6212, major ? 0.80 : 0.40), major ? 1.5 : 1.0), p0, p1);
        }

        var pts = s.ItemPoints(R);
        for (int i = 0; i < s.Apps.Count; i++)
        {
            bool hov = i == s.Hover;
            WheelPaint.Item(c, s.Apps[i], pts[i], R * 0.235, Palette, hov, i != s.Hover && s.HoverActive, R,
                new SolidColorBrush(P.Col(hov ? 0xFFFFFFFFu : 0xFFFFFDF8u)),
                new Pen(P.CA(hov ? 0x6B4A0Cu : 0x8A6212u, hov ? 1.0 : 0.50), hov ? 2.0 : 1.2),
                0.30);
        }

        WheelPaint.Hub(c, s, Palette, R * 0.56,
            P.LG(0, 0, 1, 1, (0, 0xFFFFFFFF), (1, 0xFFF6EFE2)),
            new Pen(P.CA(0x6B4A0C, 0.75), 1.6));
    }
}
