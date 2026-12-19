import re
base = 'java/com/mihwar/app/'

# ---------- CanvasState fields ----------
p = base + 'WheelView.java'
s = open(p, encoding='utf-8').read()
s = s.replace("""    float turn = 0f;      // page/category transition offset, in degrees
    float spin = 0f;      // ring rotation phase, in radians""",
"""    float turn = 0f;      // page/category transition offset, in degrees
    float spin = 0f;      // ring rotation phase, in radians
    float wheelScale = 1f, ringW = 3.4f, labelPx = 15f, speed = 1f;
    int ornament = 1, accent = 0;
    boolean labelShadow = true, categoryIcons = false;""")
open(p, 'w', encoding='utf-8').write(s)

# ---------- Themes: ring width, accent, ornament, label size/shadow, category icons ----------
p = base + 'Themes.java'
s = open(p, encoding='utf-8').read()
s = s.replace("""        Rings.ring(c, th.ring, s.cx, s.cy, R * 1.10f, Painter.stroke(Painter.withAlpha(th.gold, 0.16f), 1.6f), -s.spin * 0.6f);
        Rings.motion(c, th, s, R);
        Rings.ring(c, th.ring, s.cx, s.cy, R * 0.96f, Painter.stroke(Painter.withAlpha(th.gold, 0.55f), 3f), s.spin);""",
"""        int gold = s.accent;
        Rings.ring(c, th.ring, s.cx, s.cy, R * 1.10f, Painter.stroke(Painter.withAlpha(gold, 0.16f), 1.6f), -s.spin * 0.6f);
        Rings.motion(c, th, s, R);
        Rings.ring(c, th.ring, s.cx, s.cy, R * 0.96f, Painter.stroke(Painter.withAlpha(gold, 0.55f), s.ringW), s.spin);

        // ring ornament: ticks or dots riding the silhouette
        if (s.ornament > 0) {
            for (int k = 0; k < 36; k++) {
                float a = (float) (k * 2 * Math.PI / 36) + s.spin;
                float rr = R * 0.96f * Rings.mult(th.ring, a);
                float x = s.cx + rr * (float) Math.cos(a), y = s.cy + rr * (float) Math.sin(a);
                if (s.ornament == 1) {
                    float x2 = s.cx + rr * 1.05f * (float) Math.cos(a), y2 = s.cy + rr * 1.05f * (float) Math.sin(a);
                    c.drawLine(x, y, x2, y2, Painter.stroke(Painter.withAlpha(gold, 0.45f), 1.6f));
                } else {
                    c.drawCircle(x, y, R * 0.008f, Painter.fill(Painter.withAlpha(gold, 0.7f)));
                }
            }
        }""")
s = s.replace("""                    Painter.stroke(Painter.withAlpha(hov ? th.goldSoft : th.gold, hov ? 0.95f : 0.22f), hov ? 4f : 2f));""",
"""                    Painter.stroke(Painter.withAlpha(hov ? th.goldSoft : gold, hov ? 0.95f : 0.22f), hov ? 4f : 2f));""")
s = s.replace("""        Paint fill = Painter.fill(hov ? Painter.blend(0xFF16110C, 0xFFD9B46A, 0.30f) : th.tileFill);
        Paint line = Painter.stroke(hov ? 0xFFE9C87E : Painter.withAlpha(th.tileLine, 0.75f), hov ? 4f : 2f);""",
"""        Paint fill = Painter.fill(hov ? Painter.blend(0xFF16110C, 0xFFD9B46A, 0.30f) : th.tileFill);
        Paint line = Painter.stroke(hov ? 0xFFE9C87E : Painter.withAlpha(s.accent == 0 ? th.tileLine : s.accent, 0.75f), hov ? 4f : 2f);""")
# label size / shadow from settings
s = s.replace("""        float lsize = 15f * s.res.getDisplayMetrics().scaledDensity * (hov ? 1.06f : 1f);
        Paint lp = Painter.text(hov ? (th.light ? 0xFF6B4A0C : 0xFFF6E4B4) : 0xFFFFFFFF, lsize, true);
        lp.setTypeface(android.graphics.Typeface.DEFAULT_BOLD);
        lp.setShadowLayer(9f, 0f, 3f, 0xE6000000);""",
"""        float lsize = s.labelPx * s.res.getDisplayMetrics().scaledDensity * (hov ? 1.06f : 1f);
        Paint lp = Painter.text(hov ? (th.light ? 0xFF6B4A0C : 0xFFF6E4B4) : 0xFFFFFFFF, lsize, true);
        lp.setTypeface(android.graphics.Typeface.DEFAULT_BOLD);
        if (s.labelShadow) lp.setShadowLayer(9f, 0f, 3f, 0xE6000000);""")
# category tiles: icon instead of text when asked
s = s.replace("""        String label = it.label;
        String l1 = label, l2 = null;""",
"""        String label = it.label;
        if (s.categoryIcons && it.category != null) {
            String nm = label.contains(" · ") ? label.substring(0, label.indexOf(" · ")) : label;
            float fs = lsize * 0.62f;
            Paint cp = Painter.text(hov ? 0xFFF6E4B4 : 0xFFFFFFFF, fs, true);
            cp.setTypeface(android.graphics.Typeface.DEFAULT_BOLD);
            if (s.labelShadow) cp.setShadowLayer(7f, 0f, 2f, 0xE6000000);
            c.drawText(nm, x, y + half + fs * 1.1f, cp);
            return;
        }
        String l1 = label, l2 = null;""")
open(p, 'w', encoding='utf-8').write(s)
print("themes ok")
