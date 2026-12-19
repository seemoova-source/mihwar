package com.mihwar.app;

import android.graphics.Canvas;
import android.graphics.Color;
import android.graphics.LinearGradient;
import android.graphics.Paint;
import android.graphics.Path;
import android.graphics.RadialGradient;
import android.graphics.RectF;
import android.graphics.Shader;
import android.graphics.Typeface;

/** Small drawing helpers shared by every theme. */
final class Painter {

    /** 0 circle, 1 squircle, 2 diamond, 3 hexagon, 4 oval, 5 eight-point star, 6 sharp, 7 round. */
    static Path shapePath(int shape, RectF r) {
        Path p = new Path();
        float cx = r.centerX(), cy = r.centerY();
        float rx = r.width() / 2f, ry = r.height() / 2f;
        switch (shape) {
            case 0:
                p.addCircle(cx, cy, Math.min(rx, ry), Path.Direction.CW);
                break;
            case 4:
                p.addOval(r, Path.Direction.CW);
                break;
            case 2:
                p.moveTo(cx, r.top); p.lineTo(r.right, cy); p.lineTo(cx, r.bottom); p.lineTo(r.left, cy); p.close();
                break;
            case 3:
                for (int i = 0; i < 6; i++) {
                    double a = Math.toRadians(-90 + i * 60);
                    float x = cx + (float) (rx * Math.cos(a)), y = cy + (float) (ry * Math.sin(a));
                    if (i == 0) p.moveTo(x, y); else p.lineTo(x, y);
                }
                p.close();
                break;
            case 5:
                for (int i = 0; i < 16; i++) {
                    double a = Math.toRadians(-90 + i * 22.5);
                    float k = (i % 2 == 0) ? 1f : 0.70f;
                    float x = cx + (float) (rx * k * Math.cos(a)), y = cy + (float) (ry * k * Math.sin(a));
                    if (i == 0) p.moveTo(x, y); else p.lineTo(x, y);
                }
                p.close();
                break;
            case 6:
                p.addRoundRect(r, r.width() * 0.06f, r.width() * 0.06f, Path.Direction.CW);
                break;
            case 7:
                p.addRoundRect(r, r.width() * 0.36f, r.width() * 0.36f, Path.Direction.CW);
                break;
            case 8:   // خليجي: قوس/قبّة
                p.moveTo(r.left, r.bottom);
                p.lineTo(r.left, cy);
                p.quadTo(r.left, r.top, cx, r.top);
                p.quadTo(r.right, r.top, r.right, cy);
                p.lineTo(r.right, r.bottom);
                p.close();
                break;
            case 9: { // قلب
                p.moveTo(cx, r.bottom);
                p.cubicTo(r.left - rx * 0.15f, cy + ry * 0.25f, r.left + rx * 0.12f, r.top - ry * 0.12f, cx, r.top + ry * 0.32f);
                p.cubicTo(r.right - rx * 0.12f, r.top - ry * 0.12f, r.right + rx * 0.15f, cy + ry * 0.25f, cx, r.bottom);
                p.close();
                break;
            }
            default:
                p.addRoundRect(r, r.width() * 0.28f, r.width() * 0.28f, Path.Direction.CW);
                break;
        }
        return p;
    }
    static final Typeface AR = Typeface.create("sans-serif", Typeface.NORMAL);
    static final Typeface AR_BOLD = Typeface.create("sans-serif", Typeface.BOLD);
    static final Typeface AR_LIGHT = Typeface.create("sans-serif-light", Typeface.NORMAL);

    static Paint fill(int color) {
        Paint p = new Paint(Paint.ANTI_ALIAS_FLAG);
        p.setStyle(Paint.Style.FILL);
        p.setColor(color);
        return p;
    }

    static Paint stroke(int color, float w) {
        Paint p = new Paint(Paint.ANTI_ALIAS_FLAG);
        p.setStyle(Paint.Style.STROKE);
        p.setColor(color);
        p.setStrokeWidth(w);
        p.setStrokeCap(Paint.Cap.ROUND);
        return p;
    }

    static Paint text(int color, float size, boolean bold) {
        Paint p = new Paint(Paint.ANTI_ALIAS_FLAG);
        p.setColor(color);
        p.setTextSize(size);
        p.setTypeface(bold ? AR_BOLD : AR);
        p.setTextAlign(Paint.Align.CENTER);
        return p;
    }

    static void glow(Canvas c, float cx, float cy, float r, int color, float alpha) {
        int col = Color.argb((int) (255 * alpha), Color.red(color), Color.green(color), Color.blue(color));
        Paint p = new Paint(Paint.ANTI_ALIAS_FLAG);
        p.setShader(new RadialGradient(cx, cy, Math.max(1, r), new int[]{col, Color.argb(0, Color.red(color), Color.green(color), Color.blue(color))},
                new float[]{0f, 1f}, Shader.TileMode.CLAMP));
        c.drawCircle(cx, cy, r, p);
    }

    static void ring(Canvas c, float cx, float cy, float r, int color, float w) {
        c.drawCircle(cx, cy, r, stroke(color, w));
    }

    static void arc(Canvas c, float cx, float cy, float r, float startDeg, float sweepDeg, Paint p) {
        RectF o = new RectF(cx - r, cy - r, cx + r, cy + r);
        c.drawArc(o, startDeg, sweepDeg, false, p);
    }

    static Path poly(float[] pts, boolean close) {
        Path p = new Path();
        if (pts.length < 2) return p;
        p.moveTo(pts[0], pts[1]);
        for (int i = 2; i + 1 < pts.length; i += 2) p.lineTo(pts[i], pts[i + 1]);
        if (close) p.close();
        return p;
    }

    static float[] circlePts(float cx, float cy, float r, int steps, float startDeg, float sweepDeg) {
        float[] out = new float[steps * 2];
        for (int i = 0; i < steps; i++) {
            double a = Math.toRadians(startDeg + sweepDeg * i / (double) (steps - 1));
            out[i * 2] = (float) (cx + r * Math.cos(a));
            out[i * 2 + 1] = (float) (cy + r * Math.sin(a));
        }
        return out;
    }

    static float px(float cx, float r, float deg) { return (float) (cx + r * Math.cos(Math.toRadians(deg))); }
    static float py(float cy, float r, float deg) { return (float) (cy + r * Math.sin(Math.toRadians(deg))); }

    static int blend(int a, int b, float t) {
        int ar = Color.red(a), ag = Color.green(a), ab = Color.blue(a);
        int br = Color.red(b), bg = Color.green(b), bb = Color.blue(b);
        return Color.rgb((int) (ar + (br - ar) * t), (int) (ag + (bg - ag) * t), (int) (ab + (bb - ab) * t));
    }

    static int withAlpha(int color, float a) {
        return Color.argb((int) (255 * Math.max(0, Math.min(1, a))), Color.red(color), Color.green(color), Color.blue(color));
    }

    static LinearGradient vertical(int top, int bottom, float y0, float y1) {
        return new LinearGradient(0, y0, 0, y1, top, bottom, Shader.TileMode.CLAMP);
    }

    static int hsv(float h, float s, float v) {
        return Color.HSVToColor(new float[]{(h % 360 + 360) % 360, s, v});
    }
}
