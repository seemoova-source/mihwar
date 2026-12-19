using System;
using Avalonia;
using Avalonia.Media;
using Mihwar.UI;

namespace Mihwar.Themes;

/// <summary>الزجاج المتشقق — a pane of glass cracked into facets, one app per shard.</summary>
public sealed class CrackedGlass : IWheelTheme
{
    public string Id => "cracked";
    public string Name => "الزجاج المتشقق";
    public string Tagline => "زجاج بيتشقق لما تفتح، وكل برنامج على كسر";

    public Palette Palette { get; } = new(
        0xFF0A0F14, 0xFF16222C, 0xFF9FD8F0, 0xFFE6F7FF, 0xFFEAF6FB, 0xFF93A9B8,
        0x1AFFFFFF, 0x559FD8F0, 0x9FD8F0, false);

    public void DrawBackground(DrawingContext c, WheelState s)
    {
        c.DrawRectangle(P.LG(0, 0, 1, 1, (0, 0xFF080D12), (0.5, 0xFF0F1A22), (1, 0xFF060A0E)), null, new Rect(s.Size));
        P.Glow(c, new Point(s.Size.Width * 0.72, s.Size.Height * 0.18), 620, 0x6FB6D8, 0.18);
        P.Glow(c, new Point(s.Size.Width * 0.18, s.Size.Height * 0.82), 560, 0x2A6C8C, 0.16);
    }

    public void DrawWheel(DrawingContext c, WheelState s)
    {
        var center = s.Center;
        double R = s.Radius;
        int n = Math.Max(3, s.Count);
        var rnd = new Random(23);

        // facet radii: one spoke per app, jittered
        var angles = new double[n];
        for (int i = 0; i < n; i++) angles[i] = -90 + i * (360.0 / n) + (rnd.NextDouble() - 0.5) * 6;

        for (int i = 0; i < n; i++)
        {
            double a0 = angles[i], a1 = i + 1 < n ? angles[i + 1] : angles[0] + 360;
            double mid = (a0 + a1) / 2;
            var p0 = P.OnCircle(center, R * 1.12, a0);
            var p1 = P.OnCircle(center, R * 1.12, a1);
            var pm = P.OnCircle(center, R * (0.98 + rnd.NextDouble() * 0.10), mid);
            var shard = P.Poly(new[] { center, p0, pm, p1 });

            bool hov = i == s.Hover;
            var fill = P.LG(0, 0, 1, 1,
                (0, hov ? 0x55CFEFFFu : 0x33BFE6F8u),
                (0.55, 0x0F7FB8D8u),
                (1, 0x06080C12u));
            c.DrawGeometry(fill, new Pen(P.CA(0xDFF6FF, hov ? 0.85 : 0.45), hov ? 1.8 : 1.2), shard);
            // bright fracture edge on the leading side of each shard
            c.DrawLine(new Pen(P.CA(0xFFFFFF, hov ? 0.55 : 0.22), hov ? 1.6 : 1.0), center, p0);
        }

        // bright fracture highlights just outside the hub
        for (int i = 0; i < n; i++)
        {
            var p0 = P.OnCircle(center, R * 0.52, angles[i]);
            var p1 = P.OnCircle(center, R * 0.98, angles[i] + 1.2);
            c.DrawLine(new Pen(P.CA(0xFFFFFF, 0.16), 1.0), p0, p1);
        }
        c.DrawEllipse(null, new Pen(P.CA(0xDFF6FF, 0.35), 1.0), center, R * 1.06, R * 1.06);
        P.Glow(c, center, R * 0.35, 0xBFE6F8, 0.16);

        var pts = s.ItemPoints(R);
        for (int i = 0; i < s.Apps.Count; i++)
        {
            bool hov = i == s.Hover;
            WheelPaint.Item(c, s.Apps[i], pts[i], R * 0.235, Palette, hov, i != s.Hover && s.HoverActive, R,
                new SolidColorBrush(P.Col(hov ? 0x33BFE6F8u : 0x1A0E1A22u)),
                new Pen(P.CA(hov ? 0xE6F7FFu : 0x9FD8F0u, hov ? 0.95 : 0.35), hov ? 1.8 : 1.0));
        }

        WheelPaint.Hub(c, s, Palette, R * 0.50,
            P.LG(0, 0, 1, 1, (0, 0x2AFFFFFF), (1, 0x77060A0E)),
            new Pen(P.CA(0xBFE6F8, 0.45), 1.2));
    }
}

/// <summary>الفانوس — a Ramadan lantern: warm glass panels, gold frame, hanging chain.</summary>
public sealed class Lantern : IWheelTheme
{
    public string Id => "lantern";
    public string Name => "الفانوس";
    public string Tagline => "فانوس زجاجي دافي، والبرامج في بيوته";

    public Palette Palette { get; } = new(
        0xFF0C0603, 0xFF241005, 0xFFFFC061, 0xFFFFE7B0, 0xFFFFF3DC, 0xFFC79A63,
        0x24FFC061, 0x66FFC061, 0xFFC061, false);

    public void DrawBackground(DrawingContext c, WheelState s)
    {
        c.DrawRectangle(P.LG(0, 0, 1, 1, (0, 0xFF0A0503), (0.45, 0xFF180B04), (1, 0xFF0C0604)), null, new Rect(s.Size));
        P.Glow(c, s.Center, s.Radius * 2.0, 0xFF9A3C, 0.22);
        P.Glow(c, new Point(s.Size.Width * 0.1, s.Size.Height * 0.12), 500, 0xFFB050, 0.10);
        var rnd = new Random(31);
        for (int i = 0; i < 80; i++)
            P.Dot(c, new Point(rnd.NextDouble() * s.Size.Width, rnd.NextDouble() * s.Size.Height),
                0.7 + rnd.NextDouble(), 0xFFD79A, 0.10 + rnd.NextDouble() * 0.3);
    }

    public void DrawWheel(DrawingContext c, WheelState s)
    {
        var center = s.Center;
        double R = s.Radius;

        // hanging chain from the top of the stage
        c.DrawLine(new Pen(P.CA(0xFFC061, 0.35), 2), new Point(center.X, 0), new Point(center.X, center.Y - R * 1.30));
        for (double y = 0; y < center.Y - R * 1.3; y += 16)
            c.DrawEllipse(null, new Pen(P.CA(0xFFC061, 0.45), 1.2), new Point(center.X, y), 5, 7);

        // lantern body: warm glass
        double rBody = R * 1.02;
        c.DrawEllipse(P.LG(0, 0, 1, 1, (0, 0x66FFC061), (0.55, 0x33FF8A2A), (1, 0x14FF6A10)),
            new Pen(P.CA(0xFFE7B0, 0.85), 2.4), center, rBody, rBody);

        // gold ribs
        int ribs = 10;
        for (int i = 0; i < ribs; i++)
        {
            double a = -90 + i * (360.0 / ribs);
            var p0 = P.OnCircle(center, rBody * 0.20, a);
            var p1 = P.OnCircle(center, rBody, a);
            c.DrawLine(new Pen(P.CA(0xFFC061, 0.55), 1.4), p0, p1);
        }

        // top cap and base sit outside the ring of apps
        c.DrawEllipse(P.LG(0, 0, 1, 1, (0, 0xFFFFE7B0), (1, 0xFFB87A22)), new Pen(P.CA(0xFFC061, 0.9), 1.6),
            new Point(center.X, center.Y - rBody * 1.09), R * 0.17, R * 0.09);
        c.DrawEllipse(P.LG(0, 0, 1, 1, (0, 0xFFE8B25E), (1, 0xFF9A6418)), new Pen(P.CA(0xFFC061, 0.9), 1.6),
            new Point(center.X, center.Y + rBody * 1.09), R * 0.19, R * 0.10);

        // inner flame
        P.Glow(c, center, R * 0.5, 0xFFC061, 0.35);

        var pts = s.ItemPoints(R);
        for (int i = 0; i < s.Apps.Count; i++)
        {
            bool hov = i == s.Hover;
            WheelPaint.Item(c, s.Apps[i], pts[i], R * 0.235, Palette, hov, i != s.Hover && s.HoverActive, R,
                new SolidColorBrush(P.Col(hov ? 0x66FFC061u : 0x33FF9A3Cu)),
                new Pen(P.CA(hov ? 0xFFE7B0u : 0xFFC061u, hov ? 1.0 : 0.45), hov ? 1.9 : 1.1));
        }

        WheelPaint.Hub(c, s, Palette, R * 0.48,
            P.LG(0, 0, 1, 1, (0, 0x55FFC061), (1, 0x661A0A03)),
            new Pen(P.CA(0xFFE7B0, 0.55), 1.3));
    }
}

/// <summary>البوصلة — an old brass compass; the needle swings to the app you hover.</summary>
public sealed class Compass : IWheelTheme
{
    public string Id => "compass";
    public string Name => "البوصلة";
    public string Tagline => "بوصلة نحاسية قديمة، وإبرتها بتلف على اختيارك";

    public Palette Palette { get; } = new(
        0xFF0B0805, 0xFF1E1710, 0xFFD9A94E, 0xFFFFE3A8, 0xFFF6EEDC, 0xFFB49A70,
        0x1AFFFFFF, 0x66D9A94E, 0xD9A94E, false);

    public void DrawBackground(DrawingContext c, WheelState s)
    {
        c.DrawRectangle(P.LG(0, 0, 1, 1, (0, 0xFF0A0806), (0.5, 0xFF171008), (1, 0xFF0B0805)), null, new Rect(s.Size));
        P.Glow(c, s.Center, s.Radius * 1.8, 0xD9A94E, 0.14);
        // faint radial leather grain
        var rnd = new Random(17);
        for (int i = 0; i < 200; i++)
        {
            var p = new Point(rnd.NextDouble() * s.Size.Width, rnd.NextDouble() * s.Size.Height);
            P.Dot(c, p, 0.8, 0x2A1A0E, 0.4);
        }
    }

    public void DrawWheel(DrawingContext c, WheelState s)
    {
        var center = s.Center;
        double R = s.Radius;

        // brass bezel
        c.DrawEllipse(P.LG(0, 0, 1, 1, (0, 0xFF6B4E1E), (0.35, 0xFFE8C079), (0.7, 0xFF8A6526), (1, 0xFFC79A45)),
            new Pen(P.CA(0x2A1A0E, 0.9), 2.0), center, R * 1.15, R * 1.15);
        c.DrawEllipse(P.LG(0, 0, 1, 1, (0, 0xFF16100A), (1, 0xFF241A10)), new Pen(P.CA(0xE8C079, 0.5), 1.4),
            center, R * 1.06, R * 1.06);

        // 72 ticks
        for (int i = 0; i < 72; i++)
        {
            double a = i * 5;
            bool major = i % 9 == 0;
            bool mid = i % 3 == 0;
            var p0 = P.OnCircle(center, R * 1.05, a);
            var p1 = P.OnCircle(center, R * (major ? 0.95 : mid ? 0.99 : 1.02), a);
            c.DrawLine(new Pen(P.CA(0xD9A94E, major ? 0.9 : mid ? 0.55 : 0.3), major ? 2.0 : mid ? 1.4 : 1.0), p0, p1);
        }

        // cardinal letters
        var card = new[] { ("ش", -90.0), ("ق", 0.0), ("ج", 90.0), ("غ", 180.0) };
        foreach (var (letter, ang) in card)
        {
            var p = P.OnCircle(center, R * 1.105, ang);
            var ft = P.Txt(letter, R * 0.10, P.CA(0x2A1A0E, 0.9), FontWeight.SemiBold);
            c.DrawText(ft, new Point(p.X - ft.Width / 2, p.Y - ft.Height / 2));
        }

        // needle to the hovered app
        if (s.Hover >= 0 && s.HoverActive)
        {
            double a = -90 + s.Hover * (360.0 / Math.Max(1, s.Count));
            var tip = P.OnCircle(center, R * 0.72, a);
            var back = P.OnCircle(center, R * 0.22, a + 180);
            double na = (a + 90) * Math.PI / 180;
            var w = new Point(Math.Cos(na) * R * 0.035, Math.Sin(na) * R * 0.035);
            var needle = P.Poly(new[]
            {
                new Point(tip.X, tip.Y),
                new Point(center.X + w.X, center.Y + w.Y),
                new Point(back.X, back.Y),
                new Point(center.X - w.X, center.Y - w.Y)
            });
            c.DrawGeometry(P.LG(0, 0, 1, 1, (0, 0xFFE8503A), (1, 0xFF7A1A0E)), new Pen(P.CA(0xFFE3A8, 0.7), 1.0), needle);
            c.DrawEllipse(P.LG(0, 0, 1, 1, (0, 0xFFF0D9A0), (1, 0xFF8A6526)), new Pen(P.CA(0x2A1A0E, 0.8), 1.2),
                center, R * 0.055, R * 0.055);
        }

        var pts = s.ItemPoints(R);
        for (int i = 0; i < s.Apps.Count; i++)
        {
            bool hov = i == s.Hover;
            WheelPaint.Item(c, s.Apps[i], pts[i], R * 0.235, Palette, hov, i != s.Hover && s.HoverActive, R,
                new SolidColorBrush(P.Col(hov ? 0x2EFFE3A8u : 0x1A1E1710u)),
                new Pen(P.CA(hov ? 0xFFE3A8u : 0xD9A94Eu, hov ? 0.95 : 0.40), hov ? 1.8 : 1.0));
        }

        WheelPaint.Hub(c, s, Palette, R * 0.46,
            P.LG(0, 0, 1, 1, (0, 0xFF1B130C), (1, 0xFF0D0906)),
            new Pen(P.CA(0xD9A94E, 0.5), 1.2));
    }
}

/// <summary>المشكال — a kaleidoscope: mirrored petals that shift hue every open.</summary>
public sealed class Kaleidoscope : IWheelTheme
{
    public string Id => "kaleidoscope";
    public string Name => "المشكال";
    public string Tagline => "مشكال بيتغيّر لونه كل مرة تفتح";

    public Palette Palette { get; } = new(
        0xFF05040A, 0xFF120A22, 0xFFFF9AE0, 0xFFFFE0F6, 0xFFFBF2FF, 0xFFB39BC8,
        0x1AFFFFFF, 0x55FF9AE0, 0xFF9AE0, false);

    static uint Hsv(double h, double s, double v, double a = 1)
    {
        h = ((h % 360) + 360) % 360 / 60.0;
        int i = (int)Math.Floor(h);
        double f = h - i;
        double p = v * (1 - s), q = v * (1 - s * f), t = v * (1 - s * (1 - f));
        double r, g, b;
        switch (i % 6)
        {
            case 0: r = v; g = t; b = p; break;
            case 1: r = q; g = v; b = p; break;
            case 2: r = p; g = v; b = t; break;
            case 3: r = p; g = q; b = v; break;
            case 4: r = t; g = p; b = v; break;
            default: r = v; g = p; b = q; break;
        }
        return ((uint)(a * 255) << 24) | ((uint)(r * 255) << 16) | ((uint)(g * 255) << 8) | (uint)(b * 255);
    }

    public void DrawBackground(DrawingContext c, WheelState s)
    {
        c.DrawRectangle(P.LG(0, 0, 1, 1, (0, 0xFF050409), (0.5, 0xFF0E0818), (1, 0xFF080510)), null, new Rect(s.Size));
        P.Glow(c, s.Center, s.Radius * 2.0, Hsv(280 + s.Time * 20, 0.7, 1), 0.18);
        P.Glow(c, new Point(s.Size.Width * 0.12, s.Size.Height * 0.1), 520, Hsv(190 + s.Time * 20, 0.8, 1), 0.12);
        P.Glow(c, new Point(s.Size.Width * 0.9, s.Size.Height * 0.92), 520, Hsv(40 + s.Time * 20, 0.8, 1), 0.12);
    }

    public void DrawWheel(DrawingContext c, WheelState s)
    {
        var center = s.Center;
        double R = s.Radius;
        int n = Math.Max(4, s.Count);
        double step = 360.0 / n;

        for (int i = 0; i < n; i++)
        {
            double a0 = -90 + i * step + s.Time * 6;
            double hue = 250 + i * (360.0 / n) + s.Time * 24;
            var p1 = P.OnCircle(center, R * 1.02, a0);
            var p2 = P.OnCircle(center, R * 1.02, a0 + step);
            var ctrl = P.OnCircle(center, R * 0.34, a0 + step / 2);
            var petal = P.Poly(new[] { center, p1, P.OnCircle(center, R * 0.86, a0 + step / 2), p2 });
            c.DrawGeometry(
                P.LG(0, 0, 1, 1, (0, Hsv(hue, 0.75, 1, 0.20)), (1, Hsv(hue + 40, 0.9, 0.6, 0.03))),
                new Pen(P.CA(Hsv(hue, 0.5, 1, 0.55), 1.1)), petal);

            // mirrored inner petal
            var inner = P.Poly(new[] { ctrl, P.OnCircle(center, R * 0.62, a0), P.OnCircle(center, R * 0.62, a0 + step) });
            c.DrawGeometry(new SolidColorBrush(P.Col(Hsv(hue + 180, 0.8, 1, 0.16))), null, inner);
        }

        c.DrawEllipse(null, new Pen(P.CA(0xFFFFFF, 0.22), 1.2), center, R * 1.02, R * 1.02);
        P.Glow(c, center, R * 0.30, Hsv(300 + s.Time * 30, 0.6, 1), 0.20);

        var pts = s.ItemPoints(R);
        for (int i = 0; i < s.Apps.Count; i++)
        {
            bool hov = i == s.Hover;
            double hue = 250 + i * (360.0 / n) + s.Time * 24;
            WheelPaint.Item(c, s.Apps[i], pts[i], R * 0.235, Palette, hov, i != s.Hover && s.HoverActive, R,
                new SolidColorBrush(P.Col(Hsv(hue, 0.55, 0.22, hov ? 0.95 : 0.8))),
                new Pen(P.CA(Hsv(hue, 0.4, 1, hov ? 0.95 : 0.5), hov ? 1.9 : 1.1)));
        }

        WheelPaint.Hub(c, s, Palette, R * 0.48,
            P.LG(0, 0, 1, 1, (0, 0x33FFFFFF), (1, 0x88050309)),
            new Pen(P.CA(Hsv(300 + s.Time * 30, 0.5, 1, 0.6), 1.3)));
    }
}
