using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace Mihwar.UI;

public static class P
{
    public static readonly FontFamily Family =
        new FontFamily("Noto Kufi Arabic, Noto Sans Arabic, Segoe UI, Tahoma, Arial");

    public static readonly CultureInfo Ar = CultureInfo.GetCultureInfo("ar-EG");

    public static Color Col(uint argb) => Color.FromUInt32(argb);

    public static SolidColorBrush C(uint argb) => new SolidColorBrush(Color.FromUInt32(argb));

    public static SolidColorBrush CA(uint argb, double alpha)
    {
        var col = Color.FromUInt32(argb);
        return new SolidColorBrush(Color.FromArgb((byte)Math.Clamp(alpha * 255, 0, 255), col.R, col.G, col.B));
    }

    public static Pen PenS(uint argb, double w, double alpha = 1) => new Pen(CA(argb, alpha), w);

    public static Pen Dash(uint argb, double w, double alpha, double on, double off)
        => new Pen(CA(argb, alpha), w, new DashStyle(new double[] { on, off }, 0));

    public static LinearGradientBrush LG(double x0, double y0, double x1, double y1, params (double Offset, uint Color)[] stops)
    {
        var b = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(x0, y0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(x1, y1, RelativeUnit.Relative)
        };
        foreach (var s in stops) b.GradientStops.Add(new GradientStop(Color.FromUInt32(s.Color), s.Offset));
        return b;
    }

    public static FormattedText Txt(string text, double size, IBrush brush, FontWeight weight = FontWeight.Normal)
        => new FormattedText(text, Ar, FlowDirection.RightToLeft,
            new Typeface(Family, FontStyle.Normal, weight), size, brush);

    public static void Text(DrawingContext c, string text, double size, IBrush brush, double cx, double cy,
        FontWeight weight = FontWeight.Normal)
    {
        var ft = Txt(text, size, brush, weight);
        c.DrawText(ft, new Point(cx - ft.Width / 2, cy - ft.Height / 2));
    }

    public static void TextLeft(DrawingContext c, string text, double size, IBrush brush, double x, double cy,
        FontWeight weight = FontWeight.Normal)
    {
        var ft = Txt(text, size, brush, weight);
        c.DrawText(ft, new Point(x, cy - ft.Height / 2));
    }

    /// <summary>Soft radial glow (single gradient ellipse, no banding).</summary>
    public static void Glow(DrawingContext c, Point center, double radius, uint color, double strength = 0.5, int steps = 16)
    {
        var col = Color.FromUInt32(color);
        var brush = new RadialGradientBrush
        {
            Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(0.5, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(0.5, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.FromArgb((byte)Math.Clamp(strength * 255, 0, 255), col.R, col.G, col.B), 0),
                new GradientStop(Color.FromArgb((byte)Math.Clamp(strength * 120, 0, 255), col.R, col.G, col.B), 0.5),
                new GradientStop(Color.FromArgb(0, col.R, col.G, col.B), 1)
            }
        };
        c.DrawEllipse(brush, null, center, radius, radius);
    }

    public static void Arc(DrawingContext c, Point center, double radius, double startDeg, double sweepDeg, IPen pen)
    {
        if (Math.Abs(sweepDeg) < 0.05) return;
        double a0 = startDeg * Math.PI / 180.0;
        double a1 = (startDeg + sweepDeg) * Math.PI / 180.0;
        var p0 = new Point(center.X + radius * Math.Cos(a0), center.Y + radius * Math.Sin(a0));
        var p1 = new Point(center.X + radius * Math.Cos(a1), center.Y + radius * Math.Sin(a1));
        var g = new StreamGeometry();
        using (var gc = g.Open())
        {
            gc.BeginFigure(p0, false);
            gc.ArcTo(p1, new Size(radius, radius), 0, Math.Abs(sweepDeg) > 180,
                sweepDeg >= 0 ? SweepDirection.Clockwise : SweepDirection.CounterClockwise);
            gc.EndFigure(false);
        }
        c.DrawGeometry(null, pen, g);
    }

    public static Geometry Poly(IReadOnlyList<Point> pts, bool closed = true)
    {
        var g = new StreamGeometry();
        using (var gc = g.Open())
        {
            if (pts.Count == 0) return g;
            gc.BeginFigure(pts[0], closed);
            for (int i = 1; i < pts.Count; i++) gc.LineTo(pts[i]);
            gc.EndFigure(closed);
        }
        return g;
    }

    public static Point OnCircle(Point center, double radius, double deg)
    {
        double a = deg * Math.PI / 180.0;
        return new Point(center.X + radius * Math.Cos(a), center.Y + radius * Math.Sin(a));
    }

    public static void Glyph(DrawingContext c, string key, Point center, double size, IBrush brush, double thickness = 1.7)
    {
        double k = size / 24.0;
        var pen = new Pen(brush, thickness / k, null, PenLineCap.Round, PenLineJoin.Round);
        using (c.PushTransform(Matrix.CreateScale(k, k) * Matrix.CreateTranslation(center.X - size / 2, center.Y - size / 2)))
        {
            foreach (var (path, fill) in Glyphs.Get(key))
            {
                var g = Geometry.Parse(path);
                c.DrawGeometry(fill ? brush : null, fill ? null : pen, g);
            }
        }
    }

    /// <summary>Rounded icon tile with an optional halo behind it.</summary>
    public static void Tile(DrawingContext c, Rect r, double radius, IBrush fill, IPen? pen, uint? halo = null, double haloAlpha = 0)
    {
        if (halo.HasValue && haloAlpha > 0)
            c.DrawRectangle(CA(halo.Value, haloAlpha), null,
                r.Inflate(r.Width * 0.28), radius * 1.6, radius * 1.6);
        c.DrawRectangle(fill, pen, r, radius, radius);
    }

    public static void Label(DrawingContext c, string text, double x, double y, double size, uint color,
        bool right = true, FontWeight w = FontWeight.Normal)
    {
        var ft = Txt(text, size, new SolidColorBrush(Color.FromUInt32(color)), w);
        c.DrawText(ft, new Point(right ? x - ft.Width : x, y));
    }

    public static void Dot(DrawingContext c, Point p, double r, uint color, double alpha = 1)
        => c.DrawEllipse(CA(color, alpha), null, p, r, r);
}
