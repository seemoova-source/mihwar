using System;
using Avalonia;
using Avalonia.Media;
using Mihwar.UI;

namespace Mihwar.Themes;

/// <summary>
/// One of the twenty generated themes: its own ring silhouette, its own moving element,
/// and its own icon shape. Same code path for all of them, so they stay consistent.
/// </summary>
public sealed class GenericTheme : IWheelTheme
{
    readonly int _ring, _motion, _shape;

    public string Id { get; }
    public string Name { get; }
    public string Tagline { get; }
    public Palette Palette { get; }
    public int IconShape => _shape;

    public GenericTheme(string id, string name, string tagline, Palette palette, int ring, int motion, int shape)
    {
        Id = id; Name = name; Tagline = tagline; Palette = palette;
        _ring = ring; _motion = motion; _shape = shape;
    }

    public void DrawBackground(DrawingContext c, WheelState s) { /* no background: the wheel floats */ }

    public void DrawWheel(DrawingContext c, WheelState s)
    {
        var center = s.Center;
        double R = s.Radius;

        double spin = s.Time * 0.22;
        P.Glow(c, center, R * 1.35, Palette.Glow, 0.12, 14);
        Rings.Ring(c, center, R * 1.10, _ring, P.PenS(Palette.Gold, 1.6, 0.16), -spin * 0.6);
        Rings.Motion(c, s, Palette, _motion, R);
        Rings.Ring(c, center, R * 0.96, _ring, P.PenS(Palette.Gold, 3, 0.55), spin);

        int n = Math.Max(1, s.Count);
        double seg = 360.0 / n;
        for (int i = 0; i < n; i++)
        {
            double a0 = -90 + i * seg + s.TurnOffset;
            double rr = R * 0.96 * Rings.Mult(_ring, a0 * Math.PI / 180);
            bool hov = i == s.Hover;
            P.Arc(c, center, rr, a0 + 3, seg - 6,
                new Pen(P.CA(hov ? Palette.GoldSoft : Palette.Gold, hov ? 0.95 : 0.22), hov ? 4 : 2));
        }

        // items sit on the ring itself, not on a circle
        for (int i = 0; i < s.Apps.Count; i++)
        {
            double a = -90 + i * seg + s.TurnOffset;
            var p = Rings.PointAt(center, R * 0.96, _ring, a * Math.PI / 180);
            double breathe = 1 + 0.022 * Math.Sin(s.Time * 2 + i * 0.7);
            WheelPaint.Item(c, s.Apps[i], p, R * 0.235, Palette, i == s.Hover,
                i != s.Hover && s.HoverActive, R, corner: CornerFor(_shape), shape: _shape,
                scale: i == s.Hover ? 1 : breathe);
        }

        var hubFill = P.LG(0, 0, 1, 1, (0, 0x26FFFFFF), (0.5, 0x0CFFFFFF), (1, 0x66000000));
        c.DrawEllipse(null, new Pen(P.CA(Palette.Gold, 0.12), 8), center, R * 0.60, R * 0.60);
        WheelPaint.Hub(c, s, Palette, R * 0.56, hubFill, new Pen(P.CA(Palette.Gold, 0.75), 1.4));
    }

    static double CornerFor(int shape) => shape switch
    {
        0 => 0.5,    // circle
        2 => 0.02,   // diamond handled by shape
        6 => 0.06,   // sharp
        7 => 0.36,   // round
        _ => 0.28
    };
}
