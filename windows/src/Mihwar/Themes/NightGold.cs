using System;
using Avalonia;
using Avalonia.Media;
using Mihwar.UI;

namespace Mihwar.Themes;

/// <summary>الليل والذهب — the calm default: deep black, muted gold, dark glass.</summary>
public sealed class NightGold : IWheelTheme
{
    public string Id => "night-gold";
    public string Name => "الليل والذهب";
    public string Tagline => "أسود عميق، ذهب مِطفي، زجاج داكن";

    public Palette Palette { get; } = new(
        0xFF07070A, 0xFF16121C, 0xFFD9B46A, 0xFFF6E4B4, 0xFFF6EFE2, 0xFFA89A83,
        0x14FFFFFF, 0x33D9B46A, 0xD9B46A, false);

    public void DrawBackground(DrawingContext c, WheelState s)
    {
        var b = new Rect(s.Size);
        c.DrawRectangle(P.LG(0, 0, 1, 1,
            (0, 0xFF08080B), (0.45, 0xFF0D0A12), (1, 0xFF141017)), null, b);

        P.Glow(c, new Point(s.Size.Width * 0.18, s.Size.Height * 0.1), 620, 0x7856BE, 0.30, 18);
        P.Glow(c, new Point(s.Size.Width * 0.92, s.Size.Height * 0.12), 560, 0xC48C3C, 0.26, 18);
        P.Glow(c, new Point(s.Size.Width * 0.30, s.Size.Height * 1.02), 640, 0x326E8C, 0.22, 18);
        P.Glow(c, new Point(s.Size.Width * 0.86, s.Size.Height * 0.98), 520, 0x8C3C6E, 0.18, 18);

        // slow cosmic swirls
        for (int i = 0; i < 5; i++)
        {
            double r = s.Radius * (1.05 + i * 0.16);
            double start = s.Time * (6 + i * 2) + i * 40;
            P.Arc(c, s.Center, r, start, 110, new Pen(P.CA(0xD9B46A, 0.05 + 0.02 * i), 1.1, null,
                PenLineCap.Round, PenLineJoin.Round));
        }

        var rnd = new Random(7);
        for (int i = 0; i < 110; i++)
        {
            double x = rnd.NextDouble() * s.Size.Width;
            double y = rnd.NextDouble() * s.Size.Height;
            double a = 0.10 + rnd.NextDouble() * 0.45;
            double rr = 0.6 + rnd.NextDouble() * 1.1;
            P.Dot(c, new Point(x, y), rr, 0xFFFFFF, a);
        }
    }

    public void DrawWheel(DrawingContext c, WheelState s)
    {
        var center = s.Center;
        double R = s.Radius;

        P.Glow(c, center, R * 1.35, 0xD9B46A, 0.10, 16);

        // outer hairline
        c.DrawEllipse(null, P.PenS(0xD9B46A, 1, 0.18), center, R + 0.06 * R, R + 0.06 * R);

        // segmented ring
        int n = Math.Max(1, s.Count);
        double seg = 360.0 / n;
        for (int i = 0; i < n; i++)
        {
            double a0 = -90 + i * seg + 3;
            bool hov = i == s.Hover;
            P.Arc(c, center, R * 0.96, a0, seg - 6,
                new Pen(P.CA(hov ? 0xF6E4B4u : 0xD9B46Au, hov ? 0.95 : 0.45), hov ? 2.6 : 1.8));
        }
        c.DrawEllipse(null, P.PenS(0xD9B46A, 1, 0.16), center, R * 0.88, R * 0.88);
        c.DrawEllipse(null, P.Dash(0xD9B46A, 1, 0.14, 1, 9), center, R * 0.62, R * 0.62);

        // items
        var pts = s.ItemPoints(R);
        for (int i = 0; i < s.Apps.Count; i++)
            WheelPaint.Item(c, s.Apps[i], pts[i], R * 0.235, Palette, i == s.Hover,
                i != s.Hover && s.HoverActive, R);

        // hub
        var hubFill = P.LG(0, 0, 1, 1, (0, 0x26FFFFFF), (0.5, 0x0CFFFFFF), (1, 0x66000000));
        c.DrawEllipse(null, new Pen(P.CA(0xD9B46A, 0.12), 8), center, R * 0.60, R * 0.60);
        WheelPaint.Hub(c, s, Palette, R * 0.56, hubFill, new Pen(P.CA(0xD9B46A, 0.75), 1.4));
    }
}
