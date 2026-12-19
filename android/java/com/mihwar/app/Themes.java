package com.mihwar.app;

import android.content.res.Resources;
import android.graphics.Bitmap;
import android.graphics.Canvas;
import android.graphics.Color;
import android.graphics.Paint;
import android.graphics.Path;
import android.graphics.RectF;

/** Ten shapes, drawn on a Canvas. */
final class Themes {

    static final Theme[] ALL = {
            new Theme(0, "الليل والذهب", 0xFF07070A, 0xFF16121C, 0xFFD9B46A, 0xFFF6E4B4, 0xFFF6EFE2, 0xFFA89A83, 0x22FFFFFF, 0x55D9B46A, false),
            new Theme(1, "البورسلين", 0xFFF3EDE2, 0xFFE2D6C2, 0xFF8A6212, 0xFF6B4A0C, 0xFF1F1912, 0xFF5E4E36, 0xF7FFFFFF, 0x998A6212, true),
            new Theme(2, "خاتم الخط", 0xFF06060A, 0xFF15101A, 0xFFD8B16A, 0xFFF7E7BC, 0xFFF7F0E3, 0xFFA99A82, 0x22FFFFFF, 0x55D8B16A, false),
            new Theme(3, "النجمة الثمانية", 0xFF05080A, 0xFF101A1C, 0xFFC9A24E, 0xFFF2DDA4, 0xFFF3EEE2, 0xFF9E9583, 0x22FFFFFF, 0x55C9A24E, false),
            new Theme(4, "الزئبق", 0xFF0B0C0F, 0xFF15181D, 0xFFCFD6DE, 0xFFF2F6FA, 0xFFEDF1F5, 0xFF9AA3AD, 0x2AFFFFFF, 0x88CFD6DE, false),
            new Theme(5, "الدوّامة", 0xFF04030A, 0xFF160D2E, 0xFFC9A0FF, 0xFFF0E4FF, 0xFFF4F0FF, 0xFFA79BC4, 0x22FFFFFF, 0x66C9A0FF, false),
            new Theme(6, "الزجاج المتشقق", 0xFF080D12, 0xFF0F1A22, 0xFF9FD8F0, 0xFFE6F7FF, 0xFFEAF6FB, 0xFF93A9B8, 0x2AFFFFFF, 0x669FD8F0, false),
            new Theme(7, "الفانوس", 0xFF0A0503, 0xFF180B04, 0xFFFFC061, 0xFFFFE7B0, 0xFFFFF3DC, 0xFFC79A63, 0x33FFC061, 0x88FFC061, false),
            new Theme(8, "البوصلة", 0xFF0A0806, 0xFF171008, 0xFFD9A94E, 0xFFFFE3A8, 0xFFF6EEDC, 0xFFB49A70, 0x2AFFFFFF, 0x88D9A94E, false),
            new Theme(9, "المشكال", 0xFF050409, 0xFF0E0818, 0xFFFF9AE0, 0xFFFFE0F6, 0xFFFBF2FF, 0xFFB39BC8, 0x22FFFFFF, 0x66FF9AE0, false),
            new Theme(10, "النيون", 0xFF05040C, 0xFF120A22, 0xFF00FFC6, 0xFFB6FFE9, 0xFFEAFFF9, 0xFF7FA99E, 0x22FFFFFF, 0x8800FFC6, false),
            new Theme(11, "المحيط", 0xFF03121C, 0xFF062736, 0xFF3FC8E4, 0xFFBFF0FA, 0xFFE8FBFF, 0xFF7FA3B0, 0x22FFFFFF, 0x883FC8E4, false),
            new Theme(12, "الفضاء", 0xFF03030A, 0xFF0B0A1E, 0xFF9BB0FF, 0xFFDDE4FF, 0xFFF2F4FF, 0xFF9A9CC0, 0x22FFFFFF, 0x889BB0FF, false),
            new Theme(13, "المخطوطة", 0xFF1A1206, 0xFF2B1E0C, 0xFFD8B87A, 0xFFF3E3C0, 0xFFF7EEDA, 0xFFB3A183, 0x2AFFFFFF, 0x88D8B87A, false),
            new Theme(14, "الساعة الرملية", 0xFF100B06, 0xFF221709, 0xFFE0B875, 0xFFFFE6B8, 0xFFFFF6E4, 0xFFB9A582, 0x22FFFFFF, 0x88E0B875, false),
            new Theme(15, "خلية النحل", 0xFF120C03, 0xFF241705, 0xFFFFB300, 0xFFFFE08A, 0xFFFFF7E2, 0xFFC0A472, 0x22FFFFFF, 0x99FFB300, false),
            new Theme(16, "الثعبان", 0xFF07120A, 0xFF0E2413, 0xFF7BD86A, 0xFFD2F5C4, 0xFFEFFBE9, 0xFF88A882, 0x22FFFFFF, 0x887BD86A, false),
            new Theme(17, "الدرج الحلزوني", 0xFF0A0714, 0xFF1A1030, 0xFFC9A0FF, 0xFFEBDCFF, 0xFFF7F2FF, 0xFFA99CC4, 0x22FFFFFF, 0x88C9A0FF, false),
            new Theme(18, "الحبر في الماية", 0xFF04080C, 0xFF0A1A22, 0xFF5FB4D8, 0xFFCBEAF7, 0xFFEEF9FD, 0xFF88A4B0, 0x22FFFFFF, 0x665FB4D8, false),
            new Theme(19, "كرة الثلج", 0xFF0A0F18, 0xFF17243A, 0xFFBBD8FF, 0xFFEAF3FF, 0xFFFFFFFF, 0xFF9FB0C6, 0x2AFFFFFF, 0x88BBD8FF, false),
            new Theme(20, "أوراق الشجر", 0xFF0B1206, 0xFF1C2A0E, 0xFFA8C96A, 0xFFE4F3C4, 0xFFF4FAE8, 0xFF9DAA84, 0x22FFFFFF, 0x88A8C96A, false),
            new Theme(21, "الميزان", 0xFF0D0B08, 0xFF1E1910, 0xFFD9C08A, 0xFFF5E8C8, 0xFFFAF4E8, 0xFFB0A48C, 0x22FFFFFF, 0x88D9C08A, false),
            new Theme(22, "الصحراء", 0xFF1A1008, 0xFF34200E, 0xFFE8A85C, 0xFFFFD9A8, 0xFFFFF1DE, 0xFFC3A583, 0x22FFFFFF, 0x88E8A85C, false),
            new Theme(23, "المطر", 0xFF060B10, 0xFF101C26, 0xFF8FC4DE, 0xFFD6ECF7, 0xFFF0F8FC, 0xFF90A6B3, 0x22FFFFFF, 0x668FC4DE, false),
            new Theme(24, "الماس", 0xFF07090E, 0xFF141A26, 0xFFDCEBFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFA3B2C6, 0x2AFFFFFF, 0x99DCEBFF, false),
            new Theme(25, "الشمعدان", 0xFF120804, 0xFF24100A, 0xFFFFC061, 0xFFFFE7B0, 0xFFFFF5E2, 0xFFC79A63, 0x22FFFFFF, 0x88FFC061, false),
            new Theme(26, "بيت النمل", 0xFF140E08, 0xFF2A1C0E, 0xFFC9944E, 0xFFF0D9AE, 0xFFF8EFE0, 0xFFB39A78, 0x22FFFFFF, 0x88C9944E, false),
            new Theme(27, "قوس قزح", 0xFF08080F, 0xFF151426, 0xFF9B7BFF, 0xFFE6DCFF, 0xFFF8F5FF, 0xFFA79FC4, 0x22FFFFFF, 0x889B7BFF, false),
            new Theme(28, "الحبر الصيني", 0xFF0B0B0B, 0xFF191919, 0xFFE8E8E8, 0xFFFFFFFF, 0xFFF5F5F5, 0xFFA0A0A0, 0x1AFFFFFF, 0x66FFFFFF, false),
            new Theme(29, "الزجاج المتشقق ٢", 0xFF080D12, 0xFF0F1A22, 0xFF9FD8F0, 0xFFE6F7FF, 0xFFEAF6FB, 0xFF93A9B8, 0x2AFFFFFF, 0x669FD8F0, false)
    };

    static final int[] THEME_SHAPE = {0, 7, 2, 5, 4, 3, 6, 3, 1, 2,
            0, 4, 0, 6, 2, 3, 4, 2, 0, 0, 7, 6, 4, 0, 2, 3, 0, 7, 6, 2};
    static final int[] THEME_RING = {Rings.CIRCLE, Rings.CIRCLE, Rings.CIRCLE, Rings.STAR, Rings.CIRCLE,
            Rings.CIRCLE, Rings.CIRCLE, Rings.CIRCLE, Rings.CIRCLE, Rings.CIRCLE,
            Rings.WAVE, Rings.WAVE, Rings.CIRCLE, Rings.SQUIRCLE, Rings.SQUIRCLE, Rings.HEX,
            Rings.SPIRAL, Rings.SPIRAL, Rings.WAVE, Rings.CIRCLE, Rings.PETAL, Rings.SQUIRCLE,
            Rings.WAVE, Rings.DASHED, Rings.STAR, Rings.HEX, Rings.SPIRAL, Rings.CIRCLE,
            Rings.DASHED, Rings.CIRCLE};
    static final int[] THEME_MOTION = {Rings.M_NONE, Rings.M_NONE, Rings.M_NONE, Rings.M_NONE, Rings.M_NONE,
            Rings.M_NONE, Rings.M_GLASS, Rings.M_CANDLE, Rings.M_NONE, Rings.M_NONE,
            Rings.M_SPARKS, Rings.M_BUBBLES, Rings.M_STARS, Rings.M_BRUSH, Rings.M_SAND, Rings.M_HONEY,
            Rings.M_SNAKE, Rings.M_SPIRAL_DOTS, Rings.M_INK, Rings.M_SNOW, Rings.M_LEAVES, Rings.M_SCALE,
            Rings.M_SAND, Rings.M_RAIN, Rings.M_DIAMOND, Rings.M_CANDLE, Rings.M_ANTS, Rings.M_RAINBOW,
            Rings.M_BRUSH, Rings.M_GLASS};

    static {
        // runs after the tables above exist
        for (Theme t : ALL) {
            t.ring = THEME_RING[t.id % THEME_RING.length];
            t.motion = THEME_MOTION[t.id % THEME_MOTION.length];
            t.shape = THEME_SHAPE[t.id % THEME_SHAPE.length];
        }
    }

    static int shapeFor(Theme th) {
        return THEME_SHAPE[th.id % THEME_SHAPE.length];
    }

    // ---------------------------------------------------------------- background

    static void background(Canvas c, Theme th, CanvasState s) {
        Paint p = new Paint();
        p.setShader(Painter.vertical(th.bg0, th.bg1, 0, s.h));
        c.drawRect(0, 0, s.w, s.h, p);
        switch (th.id) {
            case 0:
                Painter.glow(c, s.w * 0.2f, s.h * 0.1f, s.R * 1.9f, 0x7856BE, 0.30f);
                Painter.glow(c, s.w * 0.9f, s.h * 0.1f, s.R * 1.7f, 0xC48C3C, 0.26f);
                Painter.glow(c, s.w * 0.3f, s.h * 1.0f, s.R * 1.9f, 0x326E8C, 0.22f);
                stars(c, s, 0xFFFFFF, 0.35f);
                break;
            case 1:
                Painter.glow(c, s.w * 0.2f, s.h * 0.1f, s.R * 1.7f, 0xC9A55C, 0.18f);
                Painter.glow(c, s.w * 0.9f, s.h * 0.9f, s.R * 1.6f, 0xB9A184, 0.14f);
                break;
            case 2:
                Painter.glow(c, s.cx, s.cy, s.R * 1.8f, 0xD8B16A, 0.14f);
                stars(c, s, 0xF7E7BC, 0.4f);
                break;
            case 3:
                Painter.glow(c, s.cx, s.cy, s.R * 1.9f, 0x2E7C86, 0.16f);
                stars(c, s, 0xFFFFFF, 0.3f);
                break;
            case 4:
                Painter.glow(c, s.cx, s.cy, s.R * 2.0f, 0x8FA6BC, 0.14f);
                break;
            case 5:
                Painter.glow(c, s.cx, s.cy, s.R * 2.2f, 0x6B3BC8, 0.22f);
                stars(c, s, 0xFFFFFF, 0.45f);
                break;
            case 6:
                Painter.glow(c, s.w * 0.72f, s.h * 0.18f, s.R * 1.8f, 0x6FB6D8, 0.18f);
                Painter.glow(c, s.w * 0.18f, s.h * 0.85f, s.R * 1.7f, 0x2A6C8C, 0.16f);
                break;
            case 7:
                Painter.glow(c, s.cx, s.cy, s.R * 2.1f, 0xFF9A3C, 0.24f);
                break;
            case 8:
                Painter.glow(c, s.cx, s.cy, s.R * 1.8f, 0xD9A94E, 0.14f);
                break;
            case 9:
                Painter.glow(c, s.cx, s.cy, s.R * 2.0f, Painter.hsv(280 + s.t * 20, 0.7f, 1f), 0.18f);
                Painter.glow(c, s.w * 0.12f, s.h * 0.1f, s.R * 1.5f, Painter.hsv(190 + s.t * 20, 0.8f, 1f), 0.12f);
                Painter.glow(c, s.w * 0.9f, s.h * 0.92f, s.R * 1.5f, Painter.hsv(40 + s.t * 20, 0.8f, 1f), 0.12f);
                break;
        }
    }

    static void stars(Canvas c, CanvasState s, int color, float maxAlpha) {
        Paint p = Painter.fill(color);
        for (int i = 0; i < 110; i++) {
            float x = (float) ((Math.sin(i * 12.9898) * 43758.5453) % 1.0);
            float y = (float) ((Math.sin(i * 78.233) * 12345.6789) % 1.0);
            x = Math.abs(x); y = Math.abs(y);
            p.setAlpha((int) (255 * (0.08f + Math.abs(Math.sin(i * 3.1)) * maxAlpha)));
            c.drawCircle(x * s.w, y * s.h, 1.2f + (i % 3) * 0.5f, p);
        }
    }

    // ---------------------------------------------------------------- wheel

    static void wheel(Canvas c, Theme th, CanvasState s) {
        switch (th.id) {
            case 0: nightGold(c, th, s); break;
            case 1: porcelain(c, th, s); break;
            case 2: calligraphy(c, th, s); break;
            case 3: star(c, th, s); break;
            case 4: mercury(c, th, s); break;
            case 5: vortex(c, th, s); break;
            case 6: cracked(c, th, s); break;
            case 7: lantern(c, th, s); break;
            case 8: compass(c, th, s); break;
            case 9: kaleidoscope(c, th, s); break;
            default: generic(c, th, s); break;
        }
    }

    /** the twenty new themes: their own ring silhouette, their own moving element */
    static void generic(Canvas c, Theme th, CanvasState s) {
        float R = s.R;
        Painter.glow(c, s.cx, s.cy, R * 1.35f, th.glow, 0.12f);
        int gold = s.accent;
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
        }
        int n = Math.max(1, s.count);
        float seg = 360f / n;
        for (int i = 0; i < n; i++) {
            boolean hov = i == s.hover;
            float a = -90 + i * seg + 3 + s.turn;
            float rr = R * 0.96f * Rings.mult(th.ring, (float) Math.toRadians(-90 + i * seg + s.turn));
            c.drawArc(new RectF(s.cx - rr, s.cy - rr, s.cx + rr, s.cy + rr), a, seg - 6, false,
                    Painter.stroke(Painter.withAlpha(hov ? th.goldSoft : gold, hov ? 0.95f : 0.22f), hov ? 4f : 2f));
        }
        items(c, th, s, R * 0.96f, 0.30f);
        hub(c, th, s, 0.56f);
    }

    static void nightGold(Canvas c, Theme th, CanvasState s) {
        Painter.glow(c, s.cx, s.cy, s.R * 1.3f, th.glow, 0.10f);
        Painter.ring(c, s.cx, s.cy, s.R * 1.06f, Painter.withAlpha(th.gold, 0.18f), 1.5f);
        int n = Math.max(1, s.count);
        float seg = 360f / n;
        for (int i = 0; i < n; i++) {
            boolean hov = i == s.hover;
            Painter.arc(c, s.cx, s.cy, s.R * 0.96f, -90 + i * seg + 3, seg - 6,
                    Painter.stroke(Painter.withAlpha(hov ? th.goldSoft : th.gold, hov ? 0.95f : 0.45f), hov ? 4f : 2.6f));
        }
        Painter.ring(c, s.cx, s.cy, s.R * 0.62f, Painter.withAlpha(th.gold, 0.14f), 1.2f);
        items(c, th, s, s.R, 0.30f);
        hub(c, th, s, 0.56f);
    }

    static void porcelain(Canvas c, Theme th, CanvasState s) {
        Painter.glow(c, s.cx, s.cy, s.R * 1.3f, 0x8A6A2A, 0.26f);
        Paint plate = Painter.fill(0xFFFFFFFF);
        c.drawCircle(s.cx, s.cy, s.R * 1.06f, plate);
        Painter.ring(c, s.cx, s.cy, s.R * 1.06f, Painter.withAlpha(th.gold, 0.65f), 3f);
        Painter.ring(c, s.cx, s.cy, s.R * 0.965f, Painter.withAlpha(th.gold, 0.75f), 2f);
        int n = Math.max(1, s.count);
        for (int i = 0; i < n * 4; i++) {
            float a = i * (360f / (n * 4));
            boolean major = i % 4 == 0;
            c.drawLine(Painter.px(s.cx, s.R * 0.965f, a), Painter.py(s.cy, s.R * 0.965f, a),
                    Painter.px(s.cx, s.R * (major ? 1.03f : 1.0f), a), Painter.py(s.cy, s.R * (major ? 1.03f : 1.0f), a),
                    Painter.stroke(Painter.withAlpha(th.gold, major ? 0.8f : 0.4f), major ? 2.4f : 1.6f));
        }
        items(c, th, s, s.R, 0.30f);
        hub(c, th, s, 0.56f);
    }

    static void calligraphy(Canvas c, Theme th, CanvasState s) {
        float rIn = s.R * 0.80f, rOut = s.R * 1.14f;
        Paint band = Painter.stroke(0xFF171320, rOut - rIn);
        c.drawCircle(s.cx, s.cy, (rOut + rIn) / 2f, band);
        Painter.ring(c, s.cx, s.cy, rOut, Painter.withAlpha(th.gold, 0.55f), 1.8f);
        Painter.ring(c, s.cx, s.cy, rIn, Painter.withAlpha(th.gold, 0.35f), 1.5f);

        String letters = "محورالليلونهار";
        Paint tp = Painter.text(Painter.withAlpha(0xF7E7BC, 0.22f), s.R * 0.21f, false);
        for (int i = 0; i < letters.length(); i++) {
            float a = s.t * 1.2f + i * (360f / letters.length());
            float x = Painter.px(s.cx, (rIn + rOut) / 2f, a);
            float y = Painter.py(s.cy, (rIn + rOut) / 2f, a);
            c.save();
            c.rotate(a + 90, x, y);
            c.drawText(String.valueOf(letters.charAt(i)), x, y + s.R * 0.07f, tp);
            c.restore();
        }
        items(c, th, s, s.R, 0.30f);
        hub(c, th, s, 0.56f);
    }

    static void star(Canvas c, Theme th, CanvasState s) {
        int n = Math.max(3, s.count);
        float rot = s.t * 3f;
        float[] pts = new float[n * 4];
        for (int i = 0; i < n * 2; i++) {
            float rr = i % 2 == 0 ? s.R * 0.99f : s.R * 0.56f;
            float a = rot + i * (180f / n);
            pts[i * 2] = Painter.px(s.cx, rr, a);
            pts[i * 2 + 1] = Painter.py(s.cy, rr, a);
        }
        Paint sp = Painter.fill(Painter.withAlpha(th.gold, 0.10f));
        sp.setStyle(Paint.Style.FILL_AND_STROKE);
        sp.setStrokeWidth(2.4f);
        sp.setColor(Painter.withAlpha(th.gold, 0.85f));
        c.drawPath(Painter.poly(pts, true), sp);
        Painter.ring(c, s.cx, s.cy, s.R * 1.10f, Painter.withAlpha(th.gold, 0.25f), 1.5f);
        for (int i = 0; i < s.count; i++) {
            float a = -90 + i * (360f / Math.max(1, s.count));
            c.drawLine(s.cx, s.cy, Painter.px(s.cx, s.R * 0.99f, a), Painter.py(s.cy, s.R * 0.99f, a),
                    Painter.stroke(Painter.withAlpha(th.gold, i == s.hover ? 0.6f : 0.2f), i == s.hover ? 2.4f : 1.4f));
        }
        items(c, th, s, s.R, 0.30f);
        hub(c, th, s, 0.52f);
    }

    static void mercury(Canvas c, Theme th, CanvasState s) {
        Path outer = blob(s.cx, s.cy, s.R * 0.99f, s.t, 2.0f);
        Paint metal = Painter.fill(0xFF9AA5B0);
        metal.setShader(new android.graphics.LinearGradient(s.cx - s.R, s.cy - s.R, s.cx + s.R, s.cy + s.R,
                new int[]{0xFF4A545E, 0xFFB9C4CF, 0xFF39424B, 0xFF7C8792}, null, android.graphics.Shader.TileMode.CLAMP));
        c.drawPath(outer, metal);
        c.drawPath(blob(s.cx, s.cy, s.R * 0.845f, -s.t * 0.7f, 1.6f), Painter.fill(0xFF11151A));
        Painter.arc(c, s.cx, s.cy, s.R * 0.92f, -60 + s.t * 18, 70, Painter.stroke(0x59FFFFFF, 5f));
        items(c, th, s, s.R * 1.06f, 0.30f);
        hub(c, th, s, 0.52f);
    }

    static Path blob(float cx, float cy, float r, float t, float amp) {
        float[] pts = new float[240];
        for (int i = 0; i < 120; i++) {
            double a = Math.toRadians(i * 3);
            double wob = Math.sin(3 * a + t * 1.3) * 0.035 + Math.sin(5 * a - t * 0.9) * 0.02 + Math.sin(7 * a + t * 2.1) * 0.012;
            double rr = r * (1 + wob * amp);
            pts[i * 2] = (float) (cx + rr * Math.cos(a));
            pts[i * 2 + 1] = (float) (cy + rr * Math.sin(a));
        }
        return Painter.poly(pts, true);
    }

    static void vortex(Canvas c, Theme th, CanvasState s) {
        for (int arm = 0; arm < 4; arm++) {
            Path p = new Path();
            for (int k = 0; k <= 60; k++) {
                float tt = k / 60f;
                float r = s.R * (0.10f + tt * 1.05f);
                float a = arm * 90 + tt * 240 + s.t * 12;
                float x = Painter.px(s.cx, r, a), y = Painter.py(s.cy, r, a);
                if (k == 0) p.moveTo(x, y); else p.lineTo(x, y);
            }
            c.drawPath(p, Painter.stroke(Painter.withAlpha(th.gold, 0.16f), 2.2f));
            c.drawPath(p, Painter.stroke(0x10FFFFFF, 7f));
        }
        Painter.glow(c, s.cx, s.cy, s.R * 0.40f, th.gold, 0.30f);
        c.drawCircle(s.cx, s.cy, s.R * 0.13f, Painter.fill(0xFFEDE4FF));
        for (int i = 0; i < s.count; i++) {
            float a = -90 + i * (360f / Math.max(1, s.count));
            c.drawLine(Painter.px(s.cx, s.R * 0.52f, a), Painter.py(s.cy, s.R * 0.52f, a),
                    Painter.px(s.cx, s.R, a), Painter.py(s.cy, s.R, a),
                    Painter.stroke(Painter.withAlpha(th.gold, i == s.hover ? 0.55f : 0.16f), i == s.hover ? 2.4f : 1.4f));
        }
        items(c, th, s, s.R, 0.30f);
        hub(c, th, s, 0.50f);
    }

    static void cracked(Canvas c, Theme th, CanvasState s) {
        int n = Math.max(3, s.count);
        float[] ang = new float[n];
        for (int i = 0; i < n; i++) ang[i] = -90 + i * (360f / n) + (float) (Math.sin(i * 7.7) * 3);
        for (int i = 0; i < n; i++) {
            float a0 = ang[i];
            float a1 = i + 1 < n ? ang[i + 1] : ang[0] + 360;
            float mid = (a0 + a1) / 2f;
            float[] shard = {s.cx, s.cy,
                    Painter.px(s.cx, s.R * 1.12f, a0), Painter.py(s.cy, s.R * 1.12f, a0),
                    Painter.px(s.cx, s.R * 1.04f, mid), Painter.py(s.cy, s.R * 1.04f, mid),
                    Painter.px(s.cx, s.R * 1.12f, a1), Painter.py(s.cy, s.R * 1.12f, a1)};
            boolean hov = i == s.hover;
            Paint fp = Painter.fill(Painter.withAlpha(hov ? 0xCFEFFF : 0xBFE6F8, hov ? 0.22f : 0.12f));
            fp.setStyle(Paint.Style.FILL_AND_STROKE);
            fp.setStrokeWidth(hov ? 2.6f : 1.8f);
            fp.setColor(Painter.withAlpha(0xDFF6FF, hov ? 0.85f : 0.45f));
            c.drawPath(Painter.poly(shard, true), fp);
        }
        Painter.ring(c, s.cx, s.cy, s.R * 1.12f, Painter.withAlpha(0xDFF6FF, 0.35f), 1.5f);
        items(c, th, s, s.R, 0.30f);
        hub(c, th, s, 0.50f);
    }

    static void lantern(Canvas c, Theme th, CanvasState s) {
        float body = s.R * 1.02f;
        c.drawCircle(s.cx, s.cy, body, Painter.fill(Painter.withAlpha(0xFFC061, 0.30f)));
        Painter.ring(c, s.cx, s.cy, body, Painter.withAlpha(0xFFE7B0, 0.85f), 3f);
        for (int i = 0; i < 10; i++) {
            float a = -90 + i * 36;
            c.drawLine(Painter.px(s.cx, body * 0.2f, a), Painter.py(s.cy, body * 0.2f, a),
                    Painter.px(s.cx, body, a), Painter.py(s.cy, body, a),
                    Painter.stroke(Painter.withAlpha(0xFFC061, 0.55f), 2f));
        }
        RectF capTop = new RectF(s.cx - s.R * 0.19f, s.cy - body * 1.09f - s.R * 0.09f, s.cx + s.R * 0.19f, s.cy - body * 1.09f + s.R * 0.09f);
        c.drawOval(capTop, Painter.fill(0xFFE8B25E));
        RectF capBot = new RectF(s.cx - s.R * 0.22f, s.cy + body * 1.09f - s.R * 0.10f, s.cx + s.R * 0.22f, s.cy + body * 1.09f + s.R * 0.10f);
        c.drawOval(capBot, Painter.fill(0xFFB87A22));
        Painter.glow(c, s.cx, s.cy, s.R * 0.5f, 0xFFC061, 0.35f);
        items(c, th, s, s.R, 0.30f);
        hub(c, th, s, 0.48f);
    }

    static void compass(Canvas c, Theme th, CanvasState s) {
        c.drawCircle(s.cx, s.cy, s.R * 1.15f, Painter.fill(0xFF6B4E1E));
        c.drawCircle(s.cx, s.cy, s.R * 1.15f, Painter.stroke(Painter.withAlpha(0xFFE8C079, 0.9f), 3f));
        c.drawCircle(s.cx, s.cy, s.R * 1.06f, Painter.fill(0xFF16100A));
        for (int i = 0; i < 72; i++) {
            float a = i * 5;
            boolean major = i % 9 == 0, mid = i % 3 == 0;
            c.drawLine(Painter.px(s.cx, s.R * 1.05f, a), Painter.py(s.cy, s.R * 1.05f, a),
                    Painter.px(s.cx, s.R * (major ? 0.95f : mid ? 0.99f : 1.02f), a),
                    Painter.py(s.cy, s.R * (major ? 0.95f : mid ? 0.99f : 1.02f), a),
                    Painter.stroke(Painter.withAlpha(th.gold, major ? 0.9f : mid ? 0.55f : 0.3f), major ? 3f : mid ? 2f : 1.5f));
        }
        String[] card = {"ش", "ق", "ج", "غ"};
        float[] angs = {-90, 0, 90, 180};
        Paint cp = Painter.text(Painter.withAlpha(0x2A1A0E, 0.9f), s.R * 0.10f, true);
        for (int i = 0; i < 4; i++)
            c.drawText(card[i], Painter.px(s.cx, s.R * 1.105f, angs[i]), Painter.py(s.cy, s.R * 1.105f, angs[i]) + s.R * 0.035f, cp);

        if (s.hover >= 0) {
            float a = -90 + s.hover * (360f / Math.max(1, s.count));
            float[] needle = {Painter.px(s.cx, s.R * 0.72f, a), Painter.py(s.cy, s.R * 0.72f, a),
                    s.cx + (float) Math.cos(Math.toRadians(a + 90)) * s.R * 0.035f,
                    s.cy + (float) Math.sin(Math.toRadians(a + 90)) * s.R * 0.035f,
                    Painter.px(s.cx, s.R * 0.22f, a + 180), Painter.py(s.cy, s.R * 0.22f, a + 180),
                    s.cx - (float) Math.cos(Math.toRadians(a + 90)) * s.R * 0.035f,
                    s.cy - (float) Math.sin(Math.toRadians(a + 90)) * s.R * 0.035f};
            c.drawPath(Painter.poly(needle, true), Painter.fill(0xFFE8503A));
        }
        items(c, th, s, s.R, 0.30f);
        hub(c, th, s, 0.46f);
    }

    static void kaleidoscope(Canvas c, Theme th, CanvasState s) {
        int n = Math.max(4, s.count);
        float step = 360f / n;
        for (int i = 0; i < n; i++) {
            float a0 = -90 + i * step + s.t * 6;
            float hue = 250 + i * (360f / n) + s.t * 24;
            float[] petal = {s.cx, s.cy,
                    Painter.px(s.cx, s.R * 1.02f, a0), Painter.py(s.cy, s.R * 1.02f, a0),
                    Painter.px(s.cx, s.R * 1.02f, a0 + step), Painter.py(s.cy, s.R * 1.02f, a0 + step)};
            Paint pp = Painter.fill(Painter.withAlpha(Painter.hsv(hue, 0.75f, 1f), 0.20f));
            pp.setStyle(Paint.Style.FILL_AND_STROKE);
            pp.setStrokeWidth(1.8f);
            pp.setColor(Painter.withAlpha(Painter.hsv(hue, 0.5f, 1f), 0.55f));
            c.drawPath(Painter.poly(petal, true), pp);
        }
        Painter.ring(c, s.cx, s.cy, s.R * 1.02f, 0x38FFFFFF, 2f);
        items(c, th, s, s.R, 0.30f);
        hub(c, th, s, 0.48f);
    }

    // ---------------------------------------------------------------- shared pieces

    static void items(Canvas c, Theme th, CanvasState s, float radius, float sizeFactor) {
        if (s.count == 0) return;
        float seg = 360f / s.count;
        for (int i = 0; i < s.count; i++) {
            float a = -90 + i * seg + s.turn;
            float rr = radius * Rings.mult(th.ring, (float) Math.toRadians(a));
            float x = Painter.px(s.cx, rr, a);
            float y = Painter.py(s.cy, rr, a);
            boolean hov = i == s.hover;
            float breathe = 1f + 0.022f * (float) Math.sin(s.t * 2f + i * 0.7f);
            float tile = s.R * sizeFactor * (hov ? 1.45f : 1f) * s.iconScale * (hov ? 1f : breathe);
            item(c, th, s, s.items.get(i), x, y, tile, hov);
        }
    }

    static void item(Canvas c, Theme th, CanvasState s, Item it, float x, float y, float tile, boolean hov) {
        float half = tile / 2f;
        RectF r = new RectF(x - half, y - half, x + half, y + half);
        int shape = s.shape;
        Path sp = Painter.shapePath(shape, r);

        if (hov) Painter.glow(c, x, y, tile * 1.2f, th.glow, 0.55f);

        Paint fill = Painter.fill(hov ? Painter.blend(0xFF16110C, 0xFFD9B46A, 0.30f) : th.tileFill);
        Paint line = Painter.stroke(hov ? 0xFFE9C87E : Painter.withAlpha(s.accent == 0 ? th.tileLine : s.accent, 0.75f), hov ? 4f : 2f);
        if (th.light && !hov) fill.setColor(0xFFFFFDF8);
        if (hov) {
            RectF halo = new RectF(r.left - 7, r.top - 7, r.right + 7, r.bottom + 7);
            c.drawPath(Painter.shapePath(shape, halo), Painter.stroke(Painter.withAlpha(0xE9C87E, 0.45f), 2f));
        }
        c.drawPath(sp, fill);
        c.drawPath(sp, line);

        float is = tile * (hov ? 0.56f : 0.52f);
        Bitmap bmp = it.packageName != null ? Store.icon(it) : it.icon;
        if (bmp != null) {
            float inset = (shape == 2 || shape == 5) ? 0.34f : 0.30f;
            float s2 = is * (1f - inset);
            RectF dst = new RectF(x - s2 / 2f, y - s2 / 2f, x + s2 / 2f, y + s2 / 2f);
            c.save();
            c.clipPath(sp);
            c.drawBitmap(bmp, null, dst, new Paint(Paint.ANTI_ALIAS_FLAG | Paint.FILTER_BITMAP_FLAG));
            c.restore();
        } else if (it.iconRes != 0) {
            try {
                android.graphics.drawable.Drawable d = s.res.getDrawable(it.iconRes, null);
                d.setBounds((int) (x - is / 2f), (int) (y - is / 2f), (int) (x + is / 2f), (int) (y + is / 2f));
                d.setTint(hov ? 0xFFF6E4B4 : th.text);
                d.draw(c);
            } catch (Exception ignored) { }
        } else {
            Paint fp = Painter.text(hov ? 0xFFF6E4B4 : th.text, is * 0.55f, true);
            c.drawText(it.label.substring(0, 1), x, y + is * 0.20f, fp);
        }

        // label: 15sp bold with a strong shadow, up to two lines, and room under the icon
        float lsize = s.labelPx * s.res.getDisplayMetrics().scaledDensity * (hov ? 1.06f : 1f);
        Paint lp = Painter.text(hov ? (th.light ? 0xFF6B4A0C : 0xFFF6E4B4) : 0xFFFFFFFF, lsize, true);
        lp.setTypeface(android.graphics.Typeface.DEFAULT_BOLD);
        if (s.labelShadow) lp.setShadowLayer(9f, 0f, 3f, 0xE6000000);
        float maxW = tile * 1.95f;
        String[] lines = splitLabel(it.label, lp, maxW);
        float ly = y + half + lsize * 1.15f;
        for (int li = 0; li < lines.length; li++) {
            c.drawText(lines[li], x, ly, lp);
            ly += lsize * 1.18f;
        }
    }

    static String[] splitLabel(String text, Paint p, float maxW) {
        if (p.measureText(text) <= maxW) return new String[]{text};
        int cut = -1;
        for (int i = 1; i < text.length(); i++) {
            if (text.charAt(i) == ' ' && p.measureText(text.substring(0, i)) <= maxW) cut = i;
        }
        if (cut <= 0) return new String[]{fit(text, p, maxW)};
        String l1 = text.substring(0, cut);
        String rest = text.substring(cut + 1).trim();
        return new String[]{l1, fit(rest, p, maxW)};
    }

    static String fit(String text, Paint p, float maxW) {
        if (p.measureText(text) <= maxW) return text;
        for (int i = text.length() - 1; i > 1; i--) {
            String t = text.substring(0, i) + "…";
            if (p.measureText(t) <= maxW) return t;
        }
        return text.substring(0, 1) + "…";
    }

    static void hub(Canvas c, Theme th, CanvasState s, float radiusFactor) {
        float r = s.R * radiusFactor;
        c.drawCircle(s.cx, s.cy, r, Painter.fill(th.light ? 0xF7FFFFFF : 0xF00A090E));
        c.drawCircle(s.cx, s.cy, r, Painter.stroke(Painter.withAlpha(th.gold, 0.7f), 2.2f));

        c.drawText("مِحور", s.cx, s.cy - r * 0.18f, Painter.text(th.goldSoft, r * 0.34f, true));
        c.drawText("مُشغّل تطبيقاتك تحت مؤشرك", s.cx, s.cy + r * 0.10f, Painter.text(th.muted, r * 0.115f, false));

        float bw = r * 1.15f;
        RectF bar = new RectF(s.cx - bw / 2f, s.cy + r * 0.42f, s.cx + bw / 2f, s.cy + r * 0.42f + r * 0.045f);
        c.drawRoundRect(bar, bar.height(), bar.height(), Painter.fill(th.light ? 0x22604818 : 0x33FFFFFF));
        RectF on = new RectF(bar.left + bw * 0.35f, bar.top, bar.right, bar.bottom);
        c.drawRoundRect(on, bar.height(), bar.height(), Painter.fill(th.gold));
    }
}

final class Theme {
    final int id;
    int shape;
    int ring;
    int motion;
    final String name;
    final int bg0, bg1, gold, goldSoft, text, muted, tileFill, tileLine, glow;
    final boolean light;

    Theme(int id, String name, int bg0, int bg1, int gold, int goldSoft, int text, int muted,
          int tileFill, int tileLine, boolean light) {
        this.id = id;
        this.name = name;
        this.bg0 = bg0;
        this.bg1 = bg1;
        this.gold = gold;
        this.goldSoft = goldSoft;
        this.text = text;
        this.muted = muted;
        this.tileFill = tileFill;
        this.tileLine = tileLine;
        this.glow = gold;
        this.light = light;
    }
}
