using System;
using Avalonia;
using Avalonia.Media;
using Mihwar.Model;

namespace Mihwar.UI;

public interface IWheelTheme
{
    string Id { get; }
    string Name { get; }
    string Tagline { get; }
    Palette Palette { get; }
    void DrawBackground(DrawingContext c, WheelState s);
    void DrawWheel(DrawingContext c, WheelState s);
}

public static class WheelPaint
{
    public static void Item(DrawingContext c, AppEntry app, Point p, double size, Palette pal,
        bool hover, bool dim, double radiusPx, IBrush? tileFill = null, IPen? tilePen = null,
        double corner = 0.28, bool showLabel = true, int shape = -1, double scale = 1)
    {
        double tile = (hover ? size * 1.46 : size) * scale;
        double half = tile / 2;
        var rect = new Rect(p.X - half, p.Y - half, tile, tile);
        double r = tile * corner;

        double alpha = dim ? 0.55 : 1.0;
        using (c.PushOpacity(alpha))
        {
            if (hover)
                P.Glow(c, p, tile * 1.15, pal.Glow, 0.55, 14);

            var fill = tileFill ?? new SolidColorBrush(P.Col(pal.TileFill));
            var pen = tilePen ?? new Pen(new SolidColorBrush(P.Col(pal.TileLine)), hover ? 1.6 : 1.0);

            if (hover)
            {
                fill = pal.Light
                    ? P.LG(0, 0, 1, 1, (0, 0xFFFFFFFF), (1, 0xFFFDF6E7))
                    : P.LG(0, 0, 1, 1, (0, Blend(0xFF16110C, 0xFFD9B46A, 0.30)), (1, 0xFF14100C));
                pen = new Pen(new SolidColorBrush(P.Col(0xFFE9C87E)), 2.2);
                c.DrawRectangle(null, new Pen(P.CA(0xE9C87E, 0.45), 1.0),
                    new Rect(rect.X - 5, rect.Y - 5, rect.Width + 10, rect.Height + 10), r + 5, r + 5);
            }

            if (pal.Light && !hover)
                c.DrawRectangle(new SolidColorBrush(P.Col(0x0F000000)), null,
                    new Rect(rect.X, rect.Y + 3, rect.Width, rect.Height), r, r);

            var geo = TileGeo(shape, rect, r);
            if (geo == null) c.DrawRectangle(fill, pen, rect, r, r);
            else c.DrawGeometry(fill, pen, geo);
            if (app.IsCategory)
            {
                var catColor = hover ? (pal.Light ? 0xFF6B4A0C : 0xFFF6E4B4) : pal.Text;
                var br = new SolidColorBrush(P.Col(catColor));
                var nm = app.Name.Contains(" \u00B7 ") ? app.Name.Split(" \u00B7 ")[0] : app.Name;
                double fs = tile * 0.26;
                var probe = P.Txt(nm, fs, br, FontWeight.SemiBold);
                if (probe.Width > tile * 0.78) fs *= (tile * 0.78) / probe.Width;
                P.Text(c, nm, fs, br, p.X, p.Y, FontWeight.SemiBold);
            }
            else if (app.Icon != null)
            {
                double s2 = tile * (hover ? 0.56 : 0.52) * (shape == 2 || shape == 5 ? 0.66 : 0.70);
                var g2 = TileGeo(shape, rect, r);
                if (g2 != null) { using (c.PushGeometryClip(g2)) c.DrawImage(app.Icon, new Rect(p.X - s2 / 2, p.Y - s2 / 2, s2, s2)); }
                else c.DrawImage(app.Icon, new Rect(p.X - s2 / 2, p.Y - s2 / 2, s2, s2));
            }
            else
            {
                var glyphColor = hover ? (pal.Light ? 0xFF6B4A0C : 0xFFF6E4B4) : pal.Text;
                P.Glyph(c, app.Glyph, p, tile * (hover ? 0.50 : 0.46),
                    new SolidColorBrush(P.Col(glyphColor)), 1.7);
            }

            if (showLabel)
            {
                double fs = hover ? 17 : 15;
                var color = hover ? (pal.Light ? 0xFF6B4A0C : 0xFFF6E4B4) : 0xFFF2F2F2;
                var brush = new SolidColorBrush(P.Col(color));
                var shadow = new SolidColorBrush(P.Col(0xE6000000));
                var lines = Wrap(app.Name, fs, tile * 1.95);
                double ly = p.Y + half + fs * 1.25;
                foreach (var line in lines)
                {
                    var t1 = P.Txt(line, fs, shadow, FontWeight.Bold);
                    c.DrawText(t1, new Point(p.X - t1.Width / 2 + 1.2, ly + 2.2));
                    var t2 = P.Txt(line, fs, brush, FontWeight.Bold);
                    c.DrawText(t2, new Point(p.X - t2.Width / 2, ly));
                    ly += fs * 1.2;
                }
            }

            if (app.Running)
            {
                var dot = new Point(p.X + half - tile * 0.12, p.Y - half + tile * 0.12);
                P.Dot(c, dot, hover ? 3.6 : 3.0, 0xFF4ECB71);
            }
        }
    }

    static Geometry? TileGeo(int shape, Rect rect, double corner)
    {
        switch (shape)
        {
            case 2:
            {
                var g = new StreamGeometry();
                using (var ctx = g.Open())
                {
                    ctx.BeginFigure(new Point(rect.Center.X, rect.Top), true);
                    ctx.LineTo(new Point(rect.Right, rect.Center.Y));
                    ctx.LineTo(new Point(rect.Center.X, rect.Bottom));
                    ctx.LineTo(new Point(rect.Left, rect.Center.Y));
                    ctx.EndFigure(true);
                }
                return g;
            }
            case 3:
            {
                var g = new StreamGeometry();
                using (var ctx = g.Open())
                {
                    for (int i = 0; i < 6; i++)
                    {
                        double a = Math.PI / 180 * (60 * i - 90);
                        var pt = new Point(rect.Center.X + Math.Cos(a) * rect.Width / 2, rect.Center.Y + Math.Sin(a) * rect.Height / 2);
                        if (i == 0) ctx.BeginFigure(pt, true); else ctx.LineTo(pt);
                    }
                    ctx.EndFigure(true);
                }
                return g;
            }
            case 5:
            {
                var g = new StreamGeometry();
                using (var ctx = g.Open())
                {
                    for (int i = 0; i < 16; i++)
                    {
                        double a = Math.PI / 180 * (22.5 * i - 90);
                        double k = i % 2 == 0 ? 1 : 0.70;
                        var pt = new Point(rect.Center.X + Math.Cos(a) * rect.Width / 2 * k, rect.Center.Y + Math.Sin(a) * rect.Height / 2 * k);
                        if (i == 0) ctx.BeginFigure(pt, true); else ctx.LineTo(pt);
                    }
                    ctx.EndFigure(true);
                }
                return g;
            }
            case 4:
                return new EllipseGeometry(rect);
            case 0:
                return new EllipseGeometry(new Rect(rect.X, rect.Y, Math.Min(rect.Width, rect.Height), Math.Min(rect.Width, rect.Height)));
            default:
                return null;
        }
    }

    static System.Collections.Generic.List<string> Wrap(string text, double size, double maxW)
    {
        if (P.Txt(text, size, Brushes.White, FontWeight.Bold).Width <= maxW)
            return new System.Collections.Generic.List<string> { text };
        int cut = -1;
        for (int i = 1; i < text.Length; i++)
            if (text[i] == ' ' && P.Txt(text[..i], size, Brushes.White, FontWeight.Bold).Width <= maxW) cut = i;
        if (cut <= 0) return new System.Collections.Generic.List<string> { Fit(text, size, maxW) };
        return new System.Collections.Generic.List<string> { text[..cut], Fit(text[(cut + 1)..].Trim(), size, maxW) };
    }

    static string Fit(string text, double size, double maxW)
    {
        if (P.Txt(text, size, Brushes.White, FontWeight.Bold).Width <= maxW) return text;
        for (int i = text.Length - 1; i > 1; i--)
        {
            var t = text[..i] + "…";
            if (P.Txt(t, size, Brushes.White, FontWeight.Bold).Width <= maxW) return t;
        }
        return text[..1] + "…";
    }

    public static uint Blend(uint a, uint b, double t)
    {
        double ar = (a >> 16) & 0xFF, ag = (a >> 8) & 0xFF, ab = a & 0xFF;
        double br = (b >> 16) & 0xFF, bg = (b >> 8) & 0xFF, bb = b & 0xFF;
        byte r = (byte)Math.Round(ar + (br - ar) * t);
        byte g = (byte)Math.Round(ag + (bg - ag) * t);
        byte bl = (byte)Math.Round(ab + (bb - ab) * t);
        return 0xFF000000u | ((uint)r << 16) | ((uint)g << 8) | bl;
    }

    public static void Hub(DrawingContext c, WheelState s, Palette pal, double radius,
        IBrush? fill = null, IPen? border = null, bool showWord = true)
    {
        var center = s.Center;
        if (fill != null)
        {
            c.DrawEllipse(new SolidColorBrush(P.Col(pal.Light ? 0xF7FFFFFFu : 0xF00A090Eu)), border, center, radius, radius);
            c.DrawEllipse(fill, null, center, radius, radius);
        }

        var gold = new SolidColorBrush(P.Col(pal.Gold));
        var goldSoft = new SolidColorBrush(P.Col(pal.GoldSoft));
        var muted = new SolidColorBrush(P.Col(pal.Muted));
        var text = new SolidColorBrush(P.Col(pal.Text));

        if (showWord)
        {
            P.Text(c, "مِحور", radius * 0.245, goldSoft, center.X, center.Y - radius * 0.22, FontWeight.SemiBold);
            P.Text(c, "مُشغّل تطبيقاتك تحت مؤشرك", radius * 0.068, muted, center.X, center.Y - radius * 0.045);
        }

        // rule
        double rw = radius * 0.62;
        c.DrawRectangle(P.LG(0, 0, 1, 0, (0, 0x00FFFFFF), (0.5, pal.Gold), (1, 0x00FFFFFF)), null,
            new Rect(center.X - rw / 2, center.Y + radius * 0.06, rw, 1));

        // volume bar
        double by = center.Y + radius * 0.22;
        double bw = radius * 0.62;
        double bx = center.X - bw / 2;
        c.DrawRectangle(new SolidColorBrush(P.Col(pal.Light ? 0x22604818u : 0x22FFFFFFu)), null,
            new Rect(bx, by, bw, 4), 2, 2);
        c.DrawRectangle(P.LG(0, 0, 1, 0, (0, pal.Gold), (1, pal.GoldSoft)), null,
            new Rect(bx + bw * 0.35, by, bw * 0.65, 4), 2, 2);
        P.Text(c, "٦٥٪", radius * 0.062, muted, bx - radius * 0.10, by + 2);
        P.Glyph(c, "volume", new Point(bx + bw + radius * 0.10, by + 2), radius * 0.085, gold);
    }

    public static void Label(DrawingContext c, string text, double x, double y, double size, uint color, bool right = true, FontWeight w = FontWeight.Normal)
    {
        var ft = P.Txt(text, size, new SolidColorBrush(P.Col(color)), w);
        c.DrawText(ft, new Point(right ? x - ft.Width : x, y));
    }
}
