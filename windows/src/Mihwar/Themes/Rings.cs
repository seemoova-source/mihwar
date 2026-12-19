using System;
using Avalonia;
using Avalonia.Media;
using Mihwar.UI;

namespace Mihwar.Themes;

/// <summary>Ring silhouettes and per-theme motion, shared by the twenty generated themes.</summary>
public static class Rings
{
    public const int Circle = 0, Hex = 1, Wave = 2, Rose = 3, Star = 4, Spiral = 5,
        Squircle = 6, Petal = 7, Zigzag = 8, Dashed = 9;

    public static double Mult(int kind, double t)
    {
        switch (kind)
        {
            case Hex:
            {
                double n = 6, seg = 2 * Math.PI / n;
                double a = t % seg;
                if (a < 0) a += seg;
                return Math.Cos(Math.PI / n) / Math.Cos(a - Math.PI / n);
            }
            case Wave: return 1 + 0.055 * Math.Sin(6 * t);
            case Rose: return 1 + 0.11 * Math.Sin(5 * t);
            case Star: return 1 + 0.13 * Math.Cos(8 * t);
            case Spiral:
            {
                double u = (t + Math.PI) / (2 * Math.PI);
                return 0.72 + 0.34 * u;
            }
            case Squircle:
            {
                double ct = Math.Abs(Math.Cos(t)), st = Math.Abs(Math.Sin(t));
                return 1.0 / Math.Pow(Math.Pow(ct, 6) + Math.Pow(st, 6), 1.0 / 6);
            }
            case Petal: return 1 + 0.075 * Math.Cos(9 * t);
            case Zigzag:
            {
                double seg = 2 * Math.PI / 14;
                double a = t % seg;
                if (a < 0) a += seg;
                return 1 + 0.06 * (a / seg - 0.5) * 2;
            }
            default: return 1;
        }
    }

    public static Point PointAt(Point c, double R, int kind, double angleRad)
    {
        double r = R * Mult(kind, angleRad);
        return new Point(c.X + r * Math.Cos(angleRad), c.Y + r * Math.Sin(angleRad));
    }

    public static void Ring(DrawingContext c, Point center, double R, int kind, IPen pen, double phase = 0)
    {
        if (kind == Dashed)
        {
            c.DrawEllipse(null, P.Dash(0xFFFFFF, 1.6, 0.55, 3, 7), center, R, R);
            return;
        }
        var geo = new StreamGeometry();
        using (var g = geo.Open())
        {
            int steps = 220;
            bool first = true;
            for (int i = 0; i <= steps; i++)
            {
                double t = i * 2 * Math.PI / steps - Math.PI + phase;
                double r = R * Mult(kind, t);
                var pt = new Point(center.X + r * Math.Cos(t), center.Y + r * Math.Sin(t));
                if (first) { g.BeginFigure(pt, false); first = false; }
                else g.LineTo(pt);
            }
            if (kind != Spiral) g.EndFigure(true);
        }
        c.DrawGeometry(null, pen, geo);
    }

    public const int MNone = 0, MSparks = 1, MBubbles = 2, MStars = 3, MInk = 4, MRain = 5,
        MSand = 6, MHoney = 7, MSnake = 8, MSpiralDots = 9, MSnow = 10, MLeaves = 11,
        MScale = 12, MDiamond = 13, MCandle = 14, MAnts = 15, MRainbow = 16, MBrush = 17,
        MGlass = 18, MClock = 19;

    public static void Motion(DrawingContext c, WheelState s, Palette pal, int motion, double R)
    {
        var center = s.Center;
        double t = s.Time;
        switch (motion)
        {
            case MSparks:
                for (int i = 0; i < 8; i++)
                {
                    double a = t * 1.4 + i * Math.PI / 4;
                    var p = new Point(center.X + R * Math.Cos(a), center.Y + R * Math.Sin(a));
                    P.Glow(c, p, R * 0.16, pal.Gold, 0.55, 10);
                    P.Dot(c, p, R * 0.012, pal.GoldSoft);
                }
                break;
            case MBubbles:
                for (int i = 0; i < 14; i++)
                {
                    double ph = (t * 0.20 + i * 0.137) % 1;
                    double x = center.X + Math.Sin(i * 2.1 + t * 0.5) * R * 0.9;
                    double y = center.Y + R * 1.05 - ph * R * 2.1;
                    c.DrawEllipse(null, P.PenS(pal.GoldSoft, 1.5, 0.45), new Point(x, y), R * (0.012 + 0.02 * (i % 3)), R * (0.012 + 0.02 * (i % 3)));
                }
                break;
            case MStars:
                for (int i = 0; i < 40; i++)
                {
                    double x = center.X + Math.Sin(i * 12.9898) * R * 1.25;
                    double y = center.Y + Math.Cos(i * 78.233) * R * 1.25;
                    double a = 0.25 + 0.55 * Math.Abs(Math.Sin(t * 0.9 + i));
                    P.Dot(c, new Point(x, y), R * 0.005 + R * 0.004 * (i % 3), 0xFFFFFF, a);
                }
                break;
            case MInk:
                for (int i = 0; i < 5; i++)
                {
                    double ph = (t * 0.22 + i * 0.2) % 1;
                    var p = new Point(center.X + Math.Sin(i * 2.3) * R * 0.5, center.Y + Math.Cos(i * 1.7) * R * 0.5);
                    double rr = R * (0.05 + ph * 0.55);
                    c.DrawEllipse(null, P.PenS(pal.Gold, 2, 0.22 * (1 - ph)), p, rr, rr);
                }
                break;
            case MRain:
                for (int i = 0; i < 26; i++)
                {
                    double ph = (t * 1.6 + i * 0.11) % 1;
                    double x = center.X - R * 1.2 + (i * 0.093) * R * 2.4;
                    double y = center.Y - R * 1.1 + ph * R * 2.2;
                    c.DrawLine(P.PenS(pal.GoldSoft, 2, 0.35), new Point(x, y), new Point(x - R * 0.012, y + R * 0.09));
                }
                break;
            case MSand:
                for (int i = 0; i < 18; i++)
                {
                    double ph = (t * 0.7 + i * 0.13) % 1;
                    double x = center.X + Math.Sin(i * 1.9) * R * 0.05 * (0.3 + ph);
                    double y = center.Y - R * 0.22 + ph * R * 0.44;
                    P.Dot(c, new Point(x, y), R * 0.007, pal.GoldSoft, 0.75);
                }
                break;
            case MHoney:
            {
                double cell = R * 0.13;
                for (int row = -3; row <= 3; row++)
                    for (int col = -3; col <= 3; col++)
                    {
                        double x = center.X + col * cell * 1.5 + (row % 2 == 0 ? 0 : cell * 0.75);
                        double y = center.Y + row * cell * 1.3;
                        if (Math.Sqrt((x - center.X) * (x - center.X) + (y - center.Y) * (y - center.Y)) > R * 1.15) continue;
                        double a = 0.10 + 0.22 * Math.Abs(Math.Sin(t * 0.8 + row + col));
                        var geo = new StreamGeometry();
                        using (var g = geo.Open())
                        {
                            for (int k = 0; k < 6; k++)
                            {
                                double ang = Math.PI / 180 * (60 * k - 30);
                                var pt = new Point(x + Math.Cos(ang) * cell * 0.5, y + Math.Sin(ang) * cell * 0.5);
                                if (k == 0) g.BeginFigure(pt, false); else g.LineTo(pt);
                            }
                            g.EndFigure(true);
                        }
                        c.DrawGeometry(null, P.PenS(pal.Gold, 1.5, a), geo);
                    }
                break;
            }
            case MSnake:
                for (int i = 0; i < 22; i++)
                {
                    double a = t * 0.9 - i * 0.08;
                    double r = R * (0.98 + 0.02 * Math.Sin(t * 3 + i * 0.5));
                    var p = new Point(center.X + r * Math.Cos(a), center.Y + r * Math.Sin(a));
                    P.Dot(c, p, R * (0.020 - 0.0006 * i), pal.GoldSoft, 0.65 * (1 - i / 22.0));
                }
                break;
            case MSpiralDots:
                for (int i = 0; i < 26; i++)
                {
                    double u = (t * 0.12 + i * 0.038) % 1;
                    double a = u * Math.PI * 6;
                    double r = R * (0.25 + 0.75 * u);
                    var p = new Point(center.X + r * Math.Cos(a), center.Y + r * Math.Sin(a));
                    P.Dot(c, p, R * 0.011, pal.Gold, 0.5 * (1 - u));
                }
                break;
            case MSnow:
                for (int i = 0; i < 26; i++)
                {
                    double ph = (t * 0.18 + i * 0.09) % 1;
                    double x = center.X + Math.Sin(i * 3.3 + t * 0.6) * R * 0.85;
                    double y = center.Y + R * 1.05 - ph * R * 2.0;
                    P.Dot(c, new Point(x, y), R * 0.008, 0xFFFFFF, 0.55);
                }
                break;
            case MLeaves:
                for (int i = 0; i < 12; i++)
                {
                    double ph = (t * 0.16 + i * 0.11) % 1;
                    double x = center.X + Math.Sin(i * 2.7 + t * 0.9) * R * 0.9;
                    double y = center.Y - R * 1.1 + ph * R * 2.2;
                    c.DrawEllipse(P.CA(pal.GoldSoft, 0.4), null, new Point(x, y), R * 0.02, R * 0.008);
                }
                break;
            case MScale:
            {
                double tilt = Math.Sin(t * 0.8) * 9;
                double by = center.Y - R * 1.02;
                c.DrawLine(P.PenS(pal.Gold, 3, 0.7), new Point(center.X, by - R * 0.10), new Point(center.X, by + R * 0.06));
                double lx = center.X - R * 0.22, rx = center.X + R * 0.22;
                double dy = Math.Tan(Math.PI / 180 * tilt) * R * 0.22;
                c.DrawLine(P.PenS(pal.Gold, 3, 0.7), new Point(lx, by - dy), new Point(rx, by + dy));
                P.Dot(c, new Point(lx, by - dy), R * 0.018, pal.GoldSoft, 0.6);
                P.Dot(c, new Point(rx, by + dy), R * 0.018, pal.GoldSoft, 0.6);
                break;
            }
            case MDiamond:
                for (int i = 0; i < 6; i++)
                {
                    double a = t * 0.5 + i * Math.PI / 3;
                    var p = new Point(center.X + R * 1.05 * Math.Cos(a), center.Y + R * 1.05 * Math.Sin(a));
                    double k = 0.35 + 0.65 * Math.Abs(Math.Sin(t * 1.6 + i));
                    var geo = new StreamGeometry();
                    using (var g = geo.Open())
                    {
                        g.BeginFigure(new Point(p.X, p.Y - R * 0.05 * k), true);
                        g.LineTo(new Point(p.X + R * 0.035 * k, p.Y));
                        g.LineTo(new Point(p.X, p.Y + R * 0.05 * k));
                        g.LineTo(new Point(p.X - R * 0.035 * k, p.Y));
                        g.EndFigure(true);
                    }
                    c.DrawGeometry(P.CA(0xFFFFFF, 0.35 * k), null, geo);
                }
                break;
            case MCandle:
                for (int i = 0; i < 3; i++)
                {
                    double f = 0.85 + 0.15 * Math.Sin(t * 6 + i);
                    var p = new Point(center.X + (i - 1) * R * 0.16, center.Y - R * 1.02);
                    P.Glow(c, p, R * 0.16 * f, 0xFFC061, 0.55, 12);
                    c.DrawEllipse(P.CA(0xFFE7B0, 0.85), null, p, R * 0.018 * f, R * 0.04 * f);
                }
                break;
            case MAnts:
                for (int i = 0; i < 10; i++)
                {
                    double a = t * 0.7 + i * 0.63;
                    var p = new Point(center.X + R * 1.03 * Math.Cos(a), center.Y + R * 1.03 * Math.Sin(a));
                    P.Dot(c, p, R * 0.009, pal.GoldSoft, 0.8);
                }
                break;
            case MRainbow:
            {
                uint[] cols = { 0xFF6B6B, 0xFFA94D, 0xFFE066, 0x7ED957, 0x4FC3F7, 0x9B7BFF };
                for (int i = 0; i < 6; i++)
                    P.Arc(c, center, R * (0.98 - i * 0.05), t * 20, 120,
                        new Pen(P.CA(cols[i], 0.28), R * 0.022));
                break;
            }
            case MBrush:
                for (int i = 0; i < 7; i++)
                {
                    double ph = (t * 0.30 + i * 0.14) % 1;
                    double a = i * Math.PI / 3.5;
                    var p1 = new Point(center.X + R * 0.75 * Math.Cos(a), center.Y + R * 0.75 * Math.Sin(a));
                    var p2 = new Point(center.X + R * 1.18 * Math.Cos(a + 0.25), center.Y + R * 1.18 * Math.Sin(a + 0.25));
                    c.DrawLine(P.PenS(0x101010, R * 0.02, 0.30 * (1 - ph)), p1, p2);
                }
                break;
            case MGlass:
                for (int i = 0; i < 9; i++)
                {
                    double a = i * 0.7;
                    double len = R * (0.25 + 0.5 * Math.Abs(Math.Sin(i * 3.7)));
                    var p1 = new Point(center.X + R * 0.35 * Math.Cos(a), center.Y + R * 0.35 * Math.Sin(a));
                    var p2 = new Point(center.X + (R * 0.35 + len) * Math.Cos(a), center.Y + (R * 0.35 + len) * Math.Sin(a));
                    double k = 0.15 + 0.35 * Math.Abs(Math.Sin(t * 1.1 + i));
                    c.DrawLine(P.PenS(0xE6F7FF, 1.6, k), p1, p2);
                }
                break;
            case MClock:
            {
                double rr = R * 0.10;
                c.DrawEllipse(null, P.PenS(pal.Gold, 2, 0.5), center, rr, rr);
                double ha = t * 0.9;
                c.DrawLine(P.PenS(pal.GoldSoft, 2.5, 0.85), center,
                    new Point(center.X + R * 0.09 * Math.Cos(ha), center.Y + R * 0.09 * Math.Sin(ha)));
                break;
            }
        }
    }
}
