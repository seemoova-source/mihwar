package com.mihwar.app;

import android.graphics.Canvas;
import android.graphics.DashPathEffect;
import android.graphics.Paint;
import android.graphics.Path;
import android.graphics.RectF;

/**
 * Ring geometry and per-theme motion. Every theme gets its own ring silhouette and its own
 * moving element, so the twenty themes are twenty different worlds, not one circle recoloured.
 */
final class Rings {

    // ---- ring kinds ----
    static final int CIRCLE = 0, HEX = 1, WAVE = 2, ROSE = 3, STAR = 4, SPIRAL = 5,
            SQUIRCLE = 6, PETAL = 7, ZIGZAG = 8, DASHED = 9;

    /** radius multiplier at angle t (radians) for a ring kind */
    static float mult(int kind, float t) {
        switch (kind) {
            case HEX: {
                float n = 6f, seg = (float) (2 * Math.PI / n);
                float a = t % seg;
                if (a < 0) a += seg;
                return (float) (Math.cos(Math.PI / n) / Math.cos(a - Math.PI / n));
            }
            case WAVE:
                return 1f + 0.055f * (float) Math.sin(6 * t);
            case ROSE:
                return 1f + 0.11f * (float) Math.sin(5 * t);
            case STAR:
                return 1f + 0.13f * (float) Math.cos(8 * t);
            case SPIRAL: {
                float u = (float) ((t + Math.PI) / (2 * Math.PI));   // 0..1 around
                return 0.72f + 0.34f * u;
            }
            case SQUIRCLE: {
                float ct = Math.abs((float) Math.cos(t)), st = Math.abs((float) Math.sin(t));
                return (float) (1.0 / Math.pow(Math.pow(ct, 6) + Math.pow(st, 6), 1.0 / 6));
            }
            case PETAL:
                return 1f + 0.075f * (float) Math.cos(9 * t);
            case ZIGZAG: {
                float seg = (float) (2 * Math.PI / 14);
                float a = t % seg;
                if (a < 0) a += seg;
                return 1f + 0.06f * (a / seg - 0.5f) * 2f;
            }
            default:
                return 1f;
        }
    }

    static float px(float cx, float r, float deg) {
        return cx + r * (float) Math.cos(Math.toRadians(deg));
    }

    static float py(float cy, float r, float deg) {
        return cy + r * (float) Math.sin(Math.toRadians(deg));
    }

    /** point on the ring for a given angle (radians) */
    static float[] point(int kind, float cx, float cy, float R, float t) {
        float r = R * mult(kind, t);
        return new float[]{cx + r * (float) Math.cos(t), cy + r * (float) Math.sin(t)};
    }

    /** the ring outline itself */
    static void ring(Canvas c, int kind, float cx, float cy, float R, Paint paint, float phase) {
        if (kind == DASHED) {
            Paint p = new Paint(paint);
            p.setStyle(Paint.Style.STROKE);
            p.setPathEffect(new DashPathEffect(new float[]{R * 0.10f, R * 0.055f}, phase * R * 0.4f));
            c.drawCircle(cx, cy, R, p);
            return;
        }
        Path path = new Path();
        int steps = 220;
        for (int i = 0; i <= steps; i++) {
            float t = (float) (i * 2 * Math.PI / steps) - (float) Math.PI + phase;
            float r = R * mult(kind, t);
            float x = cx + r * (float) Math.cos(t), y = cy + r * (float) Math.sin(t);
            if (i == 0) path.moveTo(x, y); else path.lineTo(x, y);
        }
        if (kind != SPIRAL) path.close();
        c.drawPath(path, paint);
    }

    // ---- motion kinds ----
    static final int M_NONE = 0, M_SPARKS = 1, M_BUBBLES = 2, M_STARS = 3, M_INK = 4, M_RAIN = 5,
            M_SAND = 6, M_HONEY = 7, M_SNAKE = 8, M_SPIRAL_DOTS = 9, M_SNOW = 10, M_LEAVES = 11,
            M_SCALE = 12, M_DIAMOND = 13, M_CANDLE = 14, M_ANTS = 15, M_RAINBOW = 16, M_BRUSH = 17,
            M_GLASS = 18, M_CLOCK = 19;

    /** one moving element, drawn behind the tiles */
    static void motion(Canvas c, Theme th, CanvasState s, float R) {
        float cx = s.cx, cy = s.cy, t = s.t;
        int n, i;
        switch (th.motion) {
            case M_SPARKS:            // neon sparks running round the ring
                for (i = 0; i < 8; i++) {
                    float a = (float) (t * 1.4 + i * Math.PI / 4);
                    float x = cx + R * (float) Math.cos(a), y = cy + R * (float) Math.sin(a);
                    Painter.glow(c, x, y, R * 0.16f, th.gold, 0.55f);
                    c.drawCircle(x, y, R * 0.012f, Painter.fill(th.goldSoft));
                }
                break;
            case M_BUBBLES:           // ocean bubbles drifting up
                for (i = 0; i < 14; i++) {
                    float ph = (t * 0.20f + i * 0.137f) % 1f;
                    float x = cx + (float) Math.sin(i * 2.1f + t * 0.5f) * R * 0.9f;
                    float y = cy + R * 1.05f - ph * R * 2.1f;
                    c.drawCircle(x, y, R * (0.012f + 0.02f * (i % 3)), Painter.stroke(Painter.withAlpha(th.goldSoft, 0.45f), 1.5f));
                }
                break;
            case M_STARS:             // twinkling starfield
                for (i = 0; i < 40; i++) {
                    float x = cx + (float) Math.sin(i * 12.9898f) * R * 1.25f;
                    float y = cy + (float) Math.cos(i * 78.233f) * R * 1.25f;
                    float a = 0.25f + 0.55f * (float) Math.abs(Math.sin(t * 0.9f + i));
                    c.drawCircle(x, y, R * 0.005f + R * 0.004f * (i % 3), Painter.fill(Painter.withAlpha(0xFFFFFF, a)));
                }
                break;
            case M_INK:               // ink blooming in water
                for (i = 0; i < 5; i++) {
                    float ph = (t * 0.22f + i * 0.2f) % 1f;
                    c.drawCircle(cx + (float) Math.sin(i * 2.3f) * R * 0.5f, cy + (float) Math.cos(i * 1.7f) * R * 0.5f,
                            R * (0.05f + ph * 0.55f), Painter.stroke(Painter.withAlpha(th.gold, 0.22f * (1 - ph)), 2f));
                }
                break;
            case M_RAIN:
                for (i = 0; i < 26; i++) {
                    float ph = (t * 1.6f + i * 0.11f) % 1f;
                    float x = cx - R * 1.2f + (i * 0.093f) * R * 2.4f;
                    float y = cy - R * 1.1f + ph * R * 2.2f;
                    c.drawLine(x, y, x - R * 0.012f, y + R * 0.09f, Painter.stroke(Painter.withAlpha(th.goldSoft, 0.35f), 2f));
                }
                break;
            case M_SAND:              // hourglass sand falling
                for (i = 0; i < 18; i++) {
                    float ph = (t * 0.7f + i * 0.13f) % 1f;
                    float x = cx + (float) Math.sin(i * 1.9f) * R * 0.05f * (0.3f + ph);
                    float y = cy - R * 0.22f + ph * R * 0.44f;
                    c.drawCircle(x, y, R * 0.007f, Painter.fill(Painter.withAlpha(th.goldSoft, 0.75f)));
                }
                break;
            case M_HONEY: {           // honeycomb cells lighting up
                float cell = R * 0.13f;
                for (int row = -3; row <= 3; row++) {
                    for (int col = -3; col <= 3; col++) {
                        float x = cx + col * cell * 1.5f + (row % 2 == 0 ? 0 : cell * 0.75f);
                        float y = cy + row * cell * 1.3f;
                        if (Math.hypot(x - cx, y - cy) > R * 1.15f) continue;
                        float a = 0.10f + 0.22f * (float) Math.abs(Math.sin(t * 0.8f + row + col));
                        Path p = new Path();
                        for (int k = 0; k < 6; k++) {
                            double ang = Math.toRadians(60 * k - 30);
                            float px = x + (float) (Math.cos(ang) * cell * 0.5f), py = y + (float) (Math.sin(ang) * cell * 0.5f);
                            if (k == 0) p.moveTo(px, py); else p.lineTo(px, py);
                        }
                        p.close();
                        c.drawPath(p, Painter.stroke(Painter.withAlpha(th.gold, a), 1.5f));
                    }
                }
                break;
            }
            case M_SNAKE: {           // a snake chasing itself round the ring
                for (i = 0; i < 22; i++) {
                    float a = (float) (t * 0.9 - i * 0.08);
                    float r = R * (0.98f + 0.02f * (float) Math.sin(t * 3 + i * 0.5f));
                    float x = cx + r * (float) Math.cos(a), y = cy + r * (float) Math.sin(a);
                    float fade = 1f - i / 22f;
                    c.drawCircle(x, y, R * (0.020f - 0.0006f * i), Painter.fill(Painter.withAlpha(th.goldSoft, 0.65f * fade)));
                }
                break;
            }
            case M_SPIRAL_DOTS: {     // dots sliding down a spiral staircase
                for (i = 0; i < 26; i++) {
                    float u = ((t * 0.12f + i * 0.038f) % 1f);
                    float a = (float) (u * Math.PI * 6);
                    float r = R * (0.25f + 0.75f * u);
                    float x = cx + r * (float) Math.cos(a), y = cy + r * (float) Math.sin(a);
                    c.drawCircle(x, y, R * 0.011f, Painter.fill(Painter.withAlpha(th.gold, 0.5f * (1 - u))));
                }
                break;
            }
            case M_SNOW:              // snow globe flakes
                for (i = 0; i < 26; i++) {
                    float ph = (t * 0.18f + i * 0.09f) % 1f;
                    float x = cx + (float) Math.sin(i * 3.3f + t * 0.6f) * R * 0.85f;
                    float y = cy + R * 1.05f - ph * R * 2.0f;
                    c.drawCircle(x, y, R * 0.008f, Painter.fill(Painter.withAlpha(0xFFFFFF, 0.55f)));
                }
                break;
            case M_LEAVES:            // leaves drifting down
                for (i = 0; i < 12; i++) {
                    float ph = (t * 0.16f + i * 0.11f) % 1f;
                    float x = cx + (float) Math.sin(i * 2.7f + t * 0.9f) * R * 0.9f;
                    float y = cy - R * 1.1f + ph * R * 2.2f;
                    c.save();
                    c.rotate(ph * 360 + i * 20, x, y);
                    RectF lf = new RectF(x - R * 0.02f, y - R * 0.008f, x + R * 0.02f, y + R * 0.008f);
                    c.drawOval(lf, Painter.fill(Painter.withAlpha(th.goldSoft, 0.4f)));
                    c.restore();
                }
                break;
            case M_SCALE: {           // a balance tipping
                float tilt = (float) Math.sin(t * 0.8f) * 9f;
                float by = cy - R * 1.02f;
                c.drawLine(cx, by - R * 0.10f, cx, by + R * 0.06f, Painter.stroke(Painter.withAlpha(th.gold, 0.7f), 3f));
                float lx = cx - R * 0.22f, rx = cx + R * 0.22f;
                float dy = (float) Math.tan(Math.toRadians(tilt)) * R * 0.22f;
                c.drawLine(lx, by - dy, rx, by + dy, Painter.stroke(Painter.withAlpha(th.gold, 0.7f), 3f));
                c.drawCircle(lx, by - dy, R * 0.018f, Painter.fill(Painter.withAlpha(th.goldSoft, 0.6f)));
                c.drawCircle(rx, by + dy, R * 0.018f, Painter.fill(Painter.withAlpha(th.goldSoft, 0.6f)));
                break;
            }
            case M_DIAMOND:           // facets catching the light
                for (i = 0; i < 6; i++) {
                    float a = (float) (t * 0.5 + i * Math.PI / 3);
                    float x = cx + R * 1.05f * (float) Math.cos(a), y = cy + R * 1.05f * (float) Math.sin(a);
                    float k = 0.35f + 0.65f * (float) Math.abs(Math.sin(t * 1.6f + i));
                    Path d = new Path();
                    d.moveTo(x, y - R * 0.05f * k);
                    d.lineTo(x + R * 0.035f * k, y);
                    d.lineTo(x, y + R * 0.05f * k);
                    d.lineTo(x - R * 0.035f * k, y);
                    d.close();
                    c.drawPath(d, Painter.fill(Painter.withAlpha(0xFFFFFF, 0.35f * k)));
                }
                break;
            case M_CANDLE:            // a flame flickering on top
                for (i = 0; i < 3; i++) {
                    float f = (float) (0.85 + 0.15 * Math.sin(t * 6 + i));
                    float x = cx + (i - 1) * R * 0.16f, y = cy - R * 1.02f;
                    Painter.glow(c, x, y, R * 0.16f * f, 0xFFC061, 0.55f);
                    c.drawOval(new RectF(x - R * 0.018f * f, y - R * 0.05f * f, x + R * 0.018f * f, y + R * 0.03f * f),
                            Painter.fill(Painter.withAlpha(0xFFE7B0, 0.85f)));
                }
                break;
            case M_ANTS:              // ants walking the ring
                for (i = 0; i < 10; i++) {
                    float a = (float) (t * 0.7 + i * 0.63);
                    float x = cx + R * 1.03f * (float) Math.cos(a), y = cy + R * 1.03f * (float) Math.sin(a);
                    c.drawCircle(x, y, R * 0.009f, Painter.fill(Painter.withAlpha(th.goldSoft, 0.8f)));
                    c.drawCircle(x + R * 0.010f * (float) Math.cos(a), y + R * 0.010f * (float) Math.sin(a), R * 0.006f, Painter.fill(Painter.withAlpha(th.goldSoft, 0.6f)));
                }
                break;
            case M_RAINBOW: {         // a rainbow arc rotating
                for (i = 0; i < 6; i++) {
                    int[] cols = {0xFFFF6B6B, 0xFFFFA94D, 0xFFFFE066, 0xFF7ED957, 0xFF4FC3F7, 0xFF9B7BFF};
                    Paint p = Painter.stroke(Painter.withAlpha(cols[i], 0.28f), R * 0.022f);
                    c.drawArc(new RectF(cx - R * (0.98f - i * 0.05f), cy - R * (0.98f - i * 0.05f),
                            cx + R * (0.98f - i * 0.05f), cy + R * (0.98f - i * 0.05f)),
                            (float) (t * 20), 120f, false, p);
                }
                break;
            }
            case M_BRUSH:             // brush strokes appearing and fading
                for (i = 0; i < 7; i++) {
                    float ph = (t * 0.30f + i * 0.14f) % 1f;
                    float a = (float) (i * Math.PI / 3.5);
                    float x1 = cx + R * 0.75f * (float) Math.cos(a), y1 = cy + R * 0.75f * (float) Math.sin(a);
                    float x2 = cx + R * 1.18f * (float) Math.cos(a + 0.25f), y2 = cy + R * 1.18f * (float) Math.sin(a + 0.25f);
                    c.drawLine(x1, y1, x2, y2, Painter.stroke(Painter.withAlpha(0x101010, 0.30f * (1 - ph)), R * 0.02f));
                }
                break;
            case M_GLASS:             // cracks glinting
                for (i = 0; i < 9; i++) {
                    float a = (float) (i * 0.7);
                    float len = R * (0.25f + 0.5f * (float) Math.abs(Math.sin(i * 3.7f)));
                    float x1 = cx + R * 0.35f * (float) Math.cos(a), y1 = cy + R * 0.35f * (float) Math.sin(a);
                    float x2 = cx + (R * 0.35f + len) * (float) Math.cos(a), y2 = cy + (R * 0.35f + len) * (float) Math.sin(a);
                    float k = 0.15f + 0.35f * (float) Math.abs(Math.sin(t * 1.1f + i));
                    c.drawLine(x1, y1, x2, y2, Painter.stroke(Painter.withAlpha(0xE6F7FF, k), 1.6f));
                }
                break;
            case M_CLOCK:             // a sweeping hand
                c.drawCircle(cx, cy, R * 0.10f, Painter.stroke(Painter.withAlpha(th.gold, 0.5f), 2f));
                float ha = (float) (t * 0.9);
                c.drawLine(cx, cy, cx + R * 0.09f * (float) Math.cos(ha), cy + R * 0.09f * (float) Math.sin(ha),
                        Painter.stroke(Painter.withAlpha(th.goldSoft, 0.85f), 2.5f));
                break;
            default:
                break;
        }
    }
}
