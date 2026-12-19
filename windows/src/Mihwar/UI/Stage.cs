using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using Mihwar.Model;

namespace Mihwar.UI;

/// <summary>Chrome around the wheel: search, brand, window fan, quick tools, hints.</summary>
public static class Stage
{
    static string N(int n)
    {
        var map = new[] { '٠', '١', '٢', '٣', '٤', '٥', '٦', '٧', '٨', '٩' };
        var s = n.ToString();
        var chars = new char[s.Length];
        for (int i = 0; i < s.Length; i++) chars[i] = map[s[i] - '0'];
        return new string(chars);
    }

    public static void Back(DrawingContext c, WheelState s, Palette pal)
    {
        double k = s.Size.Width / 1600.0;
        var panelFill = new SolidColorBrush(P.Col(pal.Light ? 0xB3FFFFFFu : 0xB3161310u));
        var panelLine = new Pen(new SolidColorBrush(P.Col(pal.TileLine)), 1);
        var muted = new SolidColorBrush(P.Col(pal.Muted));
        var gold = new SolidColorBrush(P.Col(pal.GoldSoft));
        var text = new SolidColorBrush(P.Col(pal.Text));

        // ---- window fan (left) ----
        double fx = 64 * k, fy = 262 * k, fw = 428 * k;
        double cy = fy;
        P.Label(c, s.HoveredApp != null ? $"نوافذ {s.HoveredApp.Name} المفتوحة" : "النوافذ المفتوحة",
            fx + fw, cy, 12.5 * k, pal.Muted);
        cy += 26 * k;

        int shown = 0;
        foreach (var w in s.Windows)
        {
            if (shown >= 3) break;
            var card = new Rect(fx, cy, fw, 98 * k);
            bool cur = w.IsCurrent;
            IBrush fill = cur
                ? P.LG(0, 0, 1, 1, (0, WheelPaint.Blend(pal.Light ? 0xFFFFFFFFu : 0xFF16120Eu, pal.Gold, pal.Light ? 0.22 : 0.16)), (1, pal.Light ? 0xFFFBF7EFu : 0xFF121016u))
                : panelFill;
            var line = cur ? new Pen(gold, 1.4) : panelLine;
            c.DrawRectangle(fill, line, card, 18 * k, 18 * k);

            var thumb = new Rect(card.X + 14 * k, card.Y + 12 * k, 120 * k, 74 * k);
            c.DrawRectangle(P.LG(0, 0, 1, 1, (0, pal.Light ? 0xFFE8E0D2u : 0xFF2B2F3Au), (1, pal.Light ? 0xFFDCD2C0u : 0xFF3D2F2Au)),
                new Pen(new SolidColorBrush(P.Col(0x22FFFFFF)), 1), thumb, 9 * k, 9 * k);
            for (int i = 0; i < 4; i++)
            {
                double ly = thumb.Y + (22 + i * 13) * k;
                double lw = thumb.Width * (0.62 - i * 0.08);
                c.DrawRectangle(new SolidColorBrush(P.Col(pal.Light ? 0x55251F17u : 0x33FFFFFF)), null,
                    new Rect(thumb.X + 10 * k, ly, lw, 3.2 * k), 1.6 * k, 1.6 * k);
            }

            double tx = card.X + fw - 150 * k;
            P.Label(c, w.Title, tx + 0, card.Y + 30 * k, 13.5 * k, pal.Text, true, FontWeight.Medium);
            P.Dot(c, new Point(card.X + 24 * k, card.Y + 74 * k), 3 * k, 0xFF4ECB71);
            P.Label(c, $"{w.AppName} · {(cur ? "مفتوحة الآن" : "نافذة ثانية")}", tx, card.Y + 72 * k, 11 * k, pal.Muted);

            cy += 112 * k;
            shown++;
        }

        if (s.HoveredApp != null)
        {
            var add = new Rect(fx, cy, fw, 54 * k);
            c.DrawRectangle(new SolidColorBrush(P.Col(pal.Light ? 0x33FFFFFFu : 0x14FFFFFFu)),
                new Pen(new SolidColorBrush(P.Col(pal.TileLine)), 1, new DashStyle(new double[] { 4, 3 }, 0)),
                add, 14 * k, 14 * k);
            P.Glyph(c, "app", new Point(add.Center.X + 44 * k, add.Center.Y), 17 * k, gold);
            P.Text(c, "نافذة جديدة", 12.5 * k, muted, add.Center.X, add.Center.Y);
        }

        // ---- quick tools (bottom left) ----
        double ty = s.Size.Height - 196 * k;
        P.Label(c, "أدوات سريعة", fx + fw, ty - 20 * k, 12.5 * k, pal.Muted);
        var chips = new[] { ("مؤقّت", "timer"), ("قفل الشاشة", "lock"), ("الصوت", "volume"), ("ملاحظة", "note"), ("إعدادات", "settings") };
        double cx = fx + fw;
        double cy2 = ty;
        foreach (var (label, glyph) in chips)
        {
            var ft = P.Txt(label, 12.5 * k, text);
            double w = ft.Width + 58 * k;
            if (cx - w < fx) { cx = fx + fw; cy2 += 52 * k; }
            var r = new Rect(cx - w, cy2, w, 42 * k);
            c.DrawRectangle(panelFill, panelLine, r, 13 * k, 13 * k);
            P.Glyph(c, glyph, new Point(r.X + 22 * k, r.Center.Y), 17 * k, gold);
            c.DrawText(ft, new Point(r.X + 40 * k, r.Center.Y - ft.Height / 2));
            cx -= w + 10 * k;
        }
    }

    public static void Front(DrawingContext c, WheelState s, Palette pal)
    {
        double k = s.Size.Width / 1600.0;
        var panelFill = new SolidColorBrush(P.Col(pal.Light ? 0xD9FFFFFFu : 0xD9161310u));
        var panelLine = new Pen(new SolidColorBrush(P.Col(pal.TileLine)), 1);
        var muted = new SolidColorBrush(P.Col(pal.Muted));
        var gold = new SolidColorBrush(P.Col(pal.GoldSoft));
        var text = new SolidColorBrush(P.Col(pal.Text));

        // search pill over the wheel
        double sw = 470 * k, sh = 54 * k;
        var sr = new Rect(s.Center.X - sw / 2, 104 * k, sw, sh);
        c.DrawRectangle(panelFill, new Pen(new SolidColorBrush(P.Col(pal.TileLine)), 1.2), sr, sh / 2, sh / 2);
        P.Glyph(c, "search", new Point(sr.X + sw - 26 * k, sr.Center.Y), 19 * k, gold);
        var ph = s.Search.Length > 0 ? s.Search : "ابحث… أو اكتب اسم برنامج";
        var ft = P.Txt(ph, 15 * k, s.Search.Length > 0 ? text : muted);
        c.DrawText(ft, new Point(sr.Right - 58 * k - ft.Width, sr.Center.Y - ft.Height / 2));
        var esc = P.Txt("Esc", 11.5 * k, muted);
        c.DrawRectangle(new SolidColorBrush(P.Col(pal.Light ? 0x14000000u : 0x18FFFFFFu)), null,
            new Rect(sr.X + 12 * k, sr.Center.Y - 13 * k, esc.Width + 16 * k, 26 * k), 6 * k, 6 * k);
        c.DrawText(esc, new Point(sr.X + 20 * k, sr.Center.Y - esc.Height / 2));

        // brand (top right)
        double bx = s.Size.Width - 56 * k, by = 42 * k;
        var word = P.Txt("مِحور", 20 * k, text, FontWeight.SemiBold);
        c.DrawText(word, new Point(bx - word.Width, by));
        var sub = P.Txt(s.ThemeName, 12.5 * k, muted);
        c.DrawText(sub, new Point(bx - sub.Width, by + 26 * k));
        var markC = new Point(bx - word.Width - 22 * k, by + 16 * k);
        c.DrawEllipse(null, new Pen(gold, 1), markC, 17 * k, 17 * k);
        c.DrawEllipse(P.LG(0, 0, 1, 1, (0, pal.GoldSoft), (1, pal.Gold)), null, markC, 8 * k, 8 * k);

        // stats (top left)
        int running = 0;
        foreach (var a in s.Apps) if (a.Running) running++;
        DrawPill(c, 56 * k, 48 * k, $"{N(s.Apps.Count)} برامج", pal, panelFill, panelLine, k);
        DrawPill(c, 56 * k + 118 * k, 48 * k, $"{N(s.Windows.Count)} نوافذ مفتوحة", pal, panelFill, panelLine, k);

        // hint (bottom, right to left)
        double hx = s.Size.Width / 2 + 230 * k;
        double hy = s.Size.Height - 56 * k;
        foreach (var key in new[] { "Ctrl", "Alt" })
        {
            var kt = P.Txt(key, 12 * k, text);
            var kr = new Rect(hx - (kt.Width + 22 * k), hy, kt.Width + 22 * k, 28 * k);
            c.DrawRectangle(panelFill, panelLine, kr, 8 * k, 8 * k);
            c.DrawText(kt, new Point(kr.X + 11 * k, kr.Center.Y - kt.Height / 2));
            hx = kr.X - 8 * k;
        }
        var hint1 = P.Txt("اضغط مطوّل وافتح العجلة", 12.5 * k, muted);
        c.DrawText(hint1, new Point(hx - hint1.Width, hy + 14 * k - hint1.Height / 2));
        hx -= hint1.Width + 14 * k;
        c.DrawRectangle(new SolidColorBrush(P.Col(pal.TileLine)), null, new Rect(hx, hy + 4 * k, 1, 20 * k));
        hx -= 16 * k;
        var nine = P.Txt("1-9", 12 * k, text);
        var nr = new Rect(hx - (nine.Width + 22 * k), hy, nine.Width + 22 * k, 28 * k);
        c.DrawRectangle(panelFill, panelLine, nr, 8 * k, 8 * k);
        c.DrawText(nine, new Point(nr.X + 11 * k, nr.Center.Y - nine.Height / 2));
        var hint2 = P.Txt("اختيار سريع", 12.5 * k, muted);
        c.DrawText(hint2, new Point(nr.X - 10 * k - hint2.Width, hy + 14 * k - hint2.Height / 2));
    }

    static void DrawPill(DrawingContext c, double x, double y, string label, Palette pal, IBrush fill, IPen line, double k)
    {
        var ft = P.Txt(label, 13 * k, new SolidColorBrush(P.Col(pal.Muted)));
        var r = new Rect(x, y, ft.Width + 34 * k, 36 * k);
        c.DrawRectangle(fill, line, r, 18 * k, 18 * k);
        c.DrawText(ft, new Point(r.X + 17 * k, r.Center.Y - ft.Height / 2));
    }
}
