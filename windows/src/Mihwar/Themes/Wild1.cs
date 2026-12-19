using System;
using Avalonia;
using Avalonia.Media;
using Mihwar.UI;

namespace Mihwar.Themes;

/// <summary>خاتم الخط — the apps ride a band of Arabic letterforms.</summary>
public sealed class CalligraphyRing : IWheelTheme
{
    public string Id => "calligraphy";
    public string Name => "خاتم الخط";
    public string Tagline => "حلقة من الحروف العربية، ذهب على ليل";

    public Palette Palette { get; } = new(
        0xFF07070C, 0xFF12101C, 0xFFD8B16A, 0xFFF7E7BC, 0xFFF7F0E3, 0xFFA99A82,
        0x12FFFFFF, 0x38D8B16A, 0xD8B16A, false);

    static readonly string[] Letters =
    {
        "م", "ح", "و", "ر", "ا", "ل", "ل", "ي", "ل", "و", "ا", "ل", "ن", "ه", "ا", "ر"
    };

    public void DrawBackground(DrawingContext c, WheelState s)
    {
        c.DrawRectangle(P.LG(0, 0, 1, 1, (0, 0xFF06060A), (0.5, 0xFF0C0A14), (1, 0xFF15101A)), null, new Rect(s.Size));
        P.Glow(c, s.Center, s.Radius * 1.7, 0xD8B16A, 0.14);
        P.Glow(c, new Point(s.Size.Width * 0.12, s.Size.Height * 0.9), 620, 0x6A4FA0, 0.18);
        var rnd = new Random(11);
        for (int i = 0; i < 140; i++)
            P.Dot(c, new Point(rnd.NextDouble() * s.Size.Width, rnd.NextDouble() * s.Size.Height),
                0.6 + rnd.NextDouble(), 0xF7E7BC, 0.08 + rnd.NextDouble() * 0.35);
    }

    public void DrawWheel(DrawingContext c, WheelState s)
    {
        var center = s.Center;
        double R = s.Radius;

        // the band
        double rIn = R * 0.80, rOut = R * 1.14;
        c.DrawEllipse(null, new Pen(P.LG(0, 0, 1, 1, (0, 0xFF171320), (1, 0xFF0B0A10)), rOut - rIn), center, (rOut + rIn) / 2, (rOut + rIn) / 2);
        c.DrawEllipse(null, P.PenS(0xD8B16A, 1.2, 0.55), center, rOut, rOut);
        c.DrawEllipse(null, P.PenS(0xD8B16A, 1.0, 0.35), center, rIn, rIn);

        // letters around the band
        for (int i = 0; i < Letters.Length; i++)
        {
            double a = s.Time * 1.2 + i * (360.0 / Letters.Length);
            var p = P.OnCircle(center, (rIn + rOut) / 2, a);
            using (c.PushTransform(Matrix.CreateRotation((a + 90) * Math.PI / 180) * Matrix.CreateTranslation(p.X, p.Y)))
            {
                var ft = P.Txt(Letters[i], R * 0.21, P.CA(0xF7E7BC, 0.22));
                c.DrawText(ft, new Point(-ft.Width / 2, -ft.Height / 2));
            }
        }

        // hovered letter lit behind its item
        if (s.Hover >= 0)
        {
            double a = -90 + s.Hover * (360.0 / Math.Max(1, s.Count));
            var p = P.OnCircle(center, (rIn + rOut) / 2, a);
            P.Glow(c, p, R * 0.22, 0xD8B16A, 0.30);
        }

        var pts = s.ItemPoints(R);
        for (int i = 0; i < s.Apps.Count; i++)
            WheelPaint.Item(c, s.Apps[i], pts[i], R * 0.235, Palette, i == s.Hover, i != s.Hover && s.HoverActive, R);

        WheelPaint.Hub(c, s, Palette, R * 0.56,
            P.LG(0, 0, 1, 1, (0, 0x1CFFFFFF), (1, 0x66000000)),
            new Pen(P.CA(0xD8B16A, 0.65), 1.3));
    }
}

/// <summary>النجمة الثمانية — a star whose points are the apps, turning slowly.</summary>
public sealed class StarEight : IWheelTheme
{
    public string Id => "star";
    public string Name => "النجمة الثمانية";
    public string Tagline => "نجمة إسلامية بتلف، وبرامجك على رؤوسها";

    public Palette Palette { get; } = new(
        0xFF06090A, 0xFF0D1618, 0xFFC9A24E, 0xFFF2DDA4, 0xFFF3EEE2, 0xFF9E9583,
        0x12FFFFFF, 0x38C9A24E, 0xC9A24E, false);

    public void DrawBackground(DrawingContext c, WheelState s)
    {
        c.DrawRectangle(P.LG(0, 0, 1, 1, (0, 0xFF05080A), (0.55, 0xFF0A1214), (1, 0xFF101A1C)), null, new Rect(s.Size));
        P.Glow(c, s.Center, s.Radius * 1.8, 0x2E7C86, 0.16);
        P.Glow(c, new Point(s.Size.Width * 0.9, s.Size.Height * 0.08), 520, 0xC9A24E, 0.16);
        var rnd = new Random(3);
        for (int i = 0; i < 90; i++)
            P.Dot(c, new Point(rnd.NextDouble() * s.Size.Width, rnd.NextDouble() * s.Size.Height), 0.7, 0xFFFFFF, 0.12 + rnd.NextDouble() * 0.3);
    }

    public void DrawWheel(DrawingContext c, WheelState s)
    {
        var center = s.Center;
        double R = s.Radius;
        int n = Math.Max(3, s.Count);
        double rot = s.Time * 3;

        // 16-point star (n points, alternating), the apps sit on the outer points
        var outer = new Point[n * 2];
        for (int i = 0; i < n * 2; i++)
        {
            double rr = i % 2 == 0 ? R * 0.99 : R * 0.56;
            outer[i] = P.OnCircle(center, rr, rot + i * (180.0 / n));
        }
        c.DrawGeometry(P.LG(0, 0, 1, 1, (0, 0x2AC9A24E), (1, 0x0AC9A24E)), new Pen(P.CA(0xC9A24E, 0.85), 1.6), P.Poly(outer));

        // second star, offset, dimmer
        var outer2 = new Point[n * 2];
        for (int i = 0; i < n * 2; i++)
        {
            double rr = i % 2 == 0 ? R * 0.93 : R * 0.55;
            outer2[i] = P.OnCircle(center, rr, -rot * 0.6 + 18 + i * (180.0 / n));
        }
        c.DrawGeometry(null, new Pen(P.CA(0xC9A24E, 0.35), 1.0), P.Poly(outer2));

        c.DrawEllipse(null, P.PenS(0xC9A24E, 1, 0.25), center, R * 1.10, R * 1.10);

        var pts = s.ItemPoints(R);
        for (int i = 0; i < s.Apps.Count; i++)
        {
            var dir = new Point(pts[i].X - center.X, pts[i].Y - center.Y);
            double len = Math.Sqrt(dir.X * dir.X + dir.Y * dir.Y);
            var tip = new Point(center.X + dir.X / len * R * 0.99, center.Y + dir.Y / len * R * 0.99);
            c.DrawLine(new Pen(P.CA(0xC9A24E, i == s.Hover ? 0.6 : 0.2), i == s.Hover ? 1.6 : 1.0), center, tip);
            WheelPaint.Item(c, s.Apps[i], pts[i], R * 0.235, Palette, i == s.Hover, i != s.Hover && s.HoverActive, R);
        }

        WheelPaint.Hub(c, s, Palette, R * 0.52,
            P.LG(0, 0, 1, 1, (0, 0x1AFFFFFF), (1, 0x66000000)),
            new Pen(P.CA(0xC9A24E, 0.6), 1.3));
    }
}

/// <summary>الزئبق — a liquid metal ring that ripples under the cursor.</summary>
public sealed class Mercury : IWheelTheme
{
    public string Id => "mercury";
    public string Name => "الزئبق";
    public string Tagline => "معدن سائل بيتموّج ويتقسم";

    public Palette Palette { get; } = new(
        0xFF0A0B0D, 0xFF1A1D22, 0xFFCFD6DE, 0xFFF2F6FA, 0xFFEDF1F5, 0xFF9AA3AD,
        0x1AFFFFFF, 0x55CFD6DE, 0x9FB6C6, false);

    public void DrawBackground(DrawingContext c, WheelState s)
    {
        c.DrawRectangle(P.LG(0, 0, 1, 1, (0, 0xFF0B0C0F), (0.5, 0xFF15181D), (1, 0xFF0A0B0E)), null, new Rect(s.Size));
        P.Glow(c, s.Center, s.Radius * 1.9, 0x8FA6BC, 0.14);
        P.Glow(c, new Point(s.Size.Width * 0.15, s.Size.Height * 0.15), 560, 0x4C6272, 0.16);
    }

    Point[] Blob(Point center, double baseR, double t, double amp)
    {
        var pts = new Point[120];
        for (int i = 0; i < 120; i++)
        {
            double a = i * 3 * Math.PI / 180;
            double wob = Math.Sin(3 * a + t * 1.3) * 0.035 + Math.Sin(5 * a - t * 0.9) * 0.02 + Math.Sin(7 * a + t * 2.1) * 0.012;
            double r = baseR * (1 + wob * amp);
            pts[i] = new Point(center.X + r * Math.Cos(a), center.Y + r * Math.Sin(a));
        }
        return pts;
    }

    public void DrawWheel(DrawingContext c, WheelState s)
    {
        var center = s.Center;
        double R = s.Radius;

        // outer metal ring
        var outer = Blob(center, R * 0.99, s.Time, 2.0);
        c.DrawGeometry(P.LG(0, 0, 1, 1, (0, 0xFF4A545E), (0.35, 0xFFB9C4CF), (0.7, 0xFF39424B), (1, 0xFF7C8792)),
            new Pen(P.CA(0xFFFFFF, 0.5), 1.0), P.Poly(outer));

        // inner cut
        var inner = Blob(center, R * 0.845, -s.Time * 0.7, 1.6);
        c.DrawGeometry(P.LG(0, 0, 1, 1, (0, 0xFF101317), (1, 0xFF1B2027)), null, P.Poly(inner));

        // highlight sweeps
        P.Arc(c, center, R * 0.92, -60 + s.Time * 18, 70, new Pen(P.CA(0xFFFFFF, 0.35), 3.0, null, PenLineCap.Round, PenLineJoin.Round));
        P.Arc(c, center, R * 0.91, 130 - s.Time * 12, 46, new Pen(P.CA(0xFFFFFF, 0.18), 1.6, null, PenLineCap.Round, PenLineJoin.Round));

        // droplets orbiting
        for (int i = 0; i < 5; i++)
        {
            double a = s.Time * 9 + i * 72;
            var p = P.OnCircle(center, R * 1.22, a);
            double rr = R * (0.018 + 0.008 * Math.Sin(s.Time * 2 + i));
            c.DrawEllipse(P.LG(0, 0, 1, 1, (0, 0xFFF6FAFF), (1, 0xFF7C8792)), null, p, rr, rr);
        }

        var pts = s.ItemPoints(R * 1.06);
        for (int i = 0; i < s.Apps.Count; i++)
        {
            bool hov = i == s.Hover;
            WheelPaint.Item(c, s.Apps[i], pts[i], R * 0.235, Palette, hov, i != s.Hover && s.HoverActive, R,
                new SolidColorBrush(P.Col(hov ? 0xFF2A323B : 0xF0141A21)),
                new Pen(P.CA(hov ? 0xFFFFFFu : 0xCFD6DEu, hov ? 0.9 : 0.35), hov ? 1.8 : 1.1));
        }

        WheelPaint.Hub(c, s, Palette, R * 0.52,
            P.LG(0, 0, 1, 1, (0, 0xFF2A3138), (0.5, 0xFF171C22), (1, 0xFF0D1116)),
            new Pen(P.CA(0xE6F2F6FA, 0.55), 1.3));
    }
}

/// <summary>الدوّامة — a galaxy vortex: the apps spiral out of the core.</summary>
public sealed class Vortex : IWheelTheme
{
    public string Id => "vortex";
    public string Name => "الدوّامة";
    public string Tagline => "مجرة بتلف، والبرامج بتطلع من قلبها";

    public Palette Palette { get; } = new(
        0xFF05030C, 0xFF140B2A, 0xFFC9A0FF, 0xFFF0E4FF, 0xFFF4F0FF, 0xFFA79BC4,
        0x14FFFFFF, 0x4AC9A0FF, 0xC9A0FF, false);

    public void DrawBackground(DrawingContext c, WheelState s)
    {
        c.DrawRectangle(P.LG(0, 0, 1, 1, (0, 0xFF04030A), (0.45, 0xFF0B0618), (1, 0xFF160D2E)), null, new Rect(s.Size));
        P.Glow(c, s.Center, s.Radius * 2.2, 0x6B3BC8, 0.20);
        P.Glow(c, new Point(s.Size.Width * 0.85, s.Size.Height * 0.85), 620, 0x2E6CC8, 0.16);
        var rnd = new Random(5);
        for (int i = 0; i < 220; i++)
            P.Dot(c, new Point(rnd.NextDouble() * s.Size.Width, rnd.NextDouble() * s.Size.Height),
                0.5 + rnd.NextDouble() * 1.2, 0xFFFFFF, 0.10 + rnd.NextDouble() * 0.45);
    }

    public void DrawWheel(DrawingContext c, WheelState s)
    {
        var center = s.Center;
        double R = s.Radius;

        // spiral arms
        for (int arm = 0; arm < 4; arm++)
        {
            var sp = new System.Collections.Generic.List<Point>();
            for (int k = 0; k <= 90; k++)
            {
                double t = k / 90.0;
                double r = R * (0.10 + t * 1.05);
                double a = arm * 90 + t * 240 + s.Time * 12;
                sp.Add(P.OnCircle(center, r, a));
            }
            c.DrawGeometry(null, new Pen(P.CA(0xC9A0FF, 0.16), 1.4), P.Poly(sp, false));
            c.DrawGeometry(null, new Pen(P.CA(0xFFFFFF, 0.06), 5.0), P.Poly(sp, false));
        }

        // core
        P.Glow(c, center, R * 0.40, 0xC9A0FF, 0.30);
        c.DrawEllipse(P.LG(0, 0, 1, 1, (0, 0xFFFFFFFF), (1, 0xFF7B4BD8)), null, center, R * 0.13, R * 0.13);

        var pts = s.ItemPoints(R);
        for (int i = 0; i < s.Apps.Count; i++)
        {
            bool hov = i == s.Hover;
            // spoke from core to the app
            c.DrawLine(new Pen(P.CA(0xC9A0FF, hov ? 0.55 : 0.16), hov ? 1.6 : 1.0), P.OnCircle(center, R * 0.52, -90 + i * (360.0 / Math.Max(1, s.Count))), pts[i]);
            WheelPaint.Item(c, s.Apps[i], pts[i], R * 0.235, Palette, hov, i != s.Hover && s.HoverActive, R,
                new SolidColorBrush(P.Col(hov ? 0x332A1550u : 0x1F1A0F33u)),
                new Pen(P.CA(hov ? 0xF0E4FFu : 0xC9A0FFu, hov ? 0.95 : 0.35), hov ? 1.8 : 1.0));
        }

        WheelPaint.Hub(c, s, Palette, R * 0.50,
            P.LG(0, 0, 1, 1, (0, 0x3AFFFFFF), (0.6, 0x14120626), (1, 0x88000000)),
            new Pen(P.CA(0xC9A0FF, 0.6), 1.3));
    }
}
