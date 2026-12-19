p = 'java/com/mihwar/app/WheelView.java'
s = open(p, encoding='utf-8').read()

start = s.index("    void drawSettings(Canvas c, Theme th, CanvasState s, float min) {")
end = s.index("    // ---------------- touch ----------------")
new_block = '''    static final class SRow {
        int kind;      // 0 header, 1 stepper, 2 options
        int key;
        String label;
        String[] opts;
        int cur;
    }

    SRow header(String label) {
        SRow r = new SRow();
        r.kind = 0;
        r.label = label;
        return r;
    }

    SRow stepper(int key, String label, String cur) {
        SRow r = new SRow();
        r.kind = 1;
        r.key = key;
        r.label = label;
        r.opts = new String[]{cur};
        return r;
    }

    SRow options(int key, String label, String[] opts, int cur) {
        SRow r = new SRow();
        r.kind = 2;
        r.key = key;
        r.label = label;
        r.opts = opts;
        r.cur = cur;
        return r;
    }

    int alphaIndex() {
        return alphaPct >= 100 ? 4 : alphaPct >= 80 ? 3 : alphaPct >= 60 ? 2 : alphaPct >= 40 ? 1 : 0;
    }

    java.util.List<SRow> settingsRows() {
        java.util.List<SRow> r = new java.util.ArrayList<>();
        r.add(header("الشكل والحركة"));
        r.add(stepper(0, "الشكل", Themes.ALL[themeIndex % Themes.ALL.length].name));
        r.add(stepper(1, "شكل الأيقونات", SHAPE_NAMES[shapeOverride < 0 ? 8 : shapeOverride]));
        r.add(options(2, "حجم العجلة", new String[]{"صغير", "وسط", "كبير", "ضخم"}, wheelSize));
        r.add(options(3, "سمك الحلقة", new String[]{"رفيع", "عادي", "سميك"}, ringWidth));
        r.add(options(4, "زخرفة الحلقة", new String[]{"بدون", "شرطات", "نقط"}, ornament));
        r.add(options(5, "شفافية العجلة", new String[]{"٢٠٪", "٤٠٪", "٦٠٪", "٨٠٪", "١٠٠٪"}, alphaIndex()));
        r.add(options(6, "لون التمييز", new String[]{"دهبي", "فضّي", "أزرق", "أحمر"}, accent));
        r.add(options(7, "حجم الخط", new String[]{"١٤", "١٥", "١٧"}, labelSize));
        r.add(options(8, "ظل الخط", new String[]{"مفيش", "موجود"}, labelShadow ? 1 : 0));
        r.add(options(9, "الفئات", new String[]{"بالنص", "بأيقونات"}, categoryIcons ? 1 : 0));
        r.add(options(10, "سرعة الحركة", new String[]{"بطيء", "عادي", "سريع"}, speed));
        r.add(header("الترتيب والبحث"));
        r.add(options(11, "الترتيب", ORDER_NAMES, order));
        r.add(options(12, "البحث", SEARCH_NAMES, showSearch ? 0 : 1));
        r.add(options(13, "الكورة العائمة", BALL_NAMES, ballOn ? 0 : 1));
        return r;
    }

    float rowH(float min, SRow r) {
        return r.kind == 0 ? min * 0.082f : min * 0.100f;
    }

    float settingsTop(float min) {
        return settingsPanelRect(min, getHeight(), getWidth()).top + min * 0.095f;
    }

    float settingsBottom(float min) {
        return settingsPanelRect(min, getHeight(), getWidth()).bottom - min * 0.025f;
    }

    float settingsMaxScroll(float min) {
        float total = 0;
        for (SRow r : settingsRows()) total += rowH(min, r);
        return Math.max(0, total - (settingsBottom(min) - settingsTop(min)));
    }

    void drawSettings(Canvas c, Theme th, CanvasState s, float min) {
        float w = getWidth(), h = getHeight();
        RectF panel = settingsPanelRect(min, h, w);
        c.drawRoundRect(panel, 34, 34, Painter.fill(0xF20B0A0F));
        c.drawRoundRect(panel, 34, 34, Painter.stroke(Painter.withAlpha(th.gold, 0.55f), 2.5f));
        c.drawText("الإعدادات", w / 2f, panel.top + min * 0.055f, Painter.text(th.goldSoft, min * 0.038f, true));

        float top = settingsTop(min), bottom = settingsBottom(min);
        settingsScroll = Math.max(0, Math.min(settingsScroll, settingsMaxScroll(min)));
        c.save();
        c.clipRect(panel.left + 12, top, panel.right - 12, bottom);
        float y = top - settingsScroll;
        for (SRow r : settingsRows()) {
            float rh = rowH(min, r);
            if (r.kind == 0) {
                c.drawText(r.label, panel.right - min * 0.040f, y + rh * 0.70f,
                        Painter.text(Painter.withAlpha(th.gold, 0.95f), min * 0.030f, true));
                c.drawLine(panel.left + min * 0.040f, y + rh * 0.78f, panel.right - min * 0.040f, y + rh * 0.78f,
                        Painter.stroke(Painter.withAlpha(th.gold, 0.25f), 1.5f));
            } else {
                float cy = y + rh / 2f;
                c.drawText(r.label, panel.right - min * 0.040f, cy + min * 0.011f, Painter.text(th.text, min * 0.032f, true));
                float left = panel.left + min * 0.035f;
                float right = panel.left + panel.width() * 0.50f;
                if (r.kind == 1) {
                    c.drawCircle(left + min * 0.028f, cy, min * 0.028f, Painter.fill(0x33000000));
                    c.drawText("‹", left + min * 0.028f, cy + min * 0.010f, Painter.text(th.goldSoft, min * 0.036f, true));
                    c.drawCircle(right, cy, min * 0.028f, Painter.fill(0x33000000));
                    c.drawText("›", right, cy + min * 0.010f, Painter.text(th.goldSoft, min * 0.036f, true));
                    c.drawText(r.opts[0], (left + right) / 2f, cy + min * 0.010f, Painter.text(th.goldSoft, min * 0.027f, false));
                } else {
                    float cw = (right - left) / r.opts.length;
                    for (int k = 0; k < r.opts.length; k++) {
                        RectF cr = new RectF(left + k * cw + 3, cy - min * 0.026f, left + (k + 1) * cw - 3, cy + min * 0.026f);
                        boolean sel = k == r.cur;
                        c.drawRoundRect(cr, 16, 16, sel ? Painter.fill(Painter.withAlpha(th.gold, 0.85f)) : Painter.stroke(Painter.withAlpha(th.gold, 0.5f), 2f));
                        c.drawText(r.opts[k], cr.centerX(), cr.centerY() + min * 0.009f,
                                Painter.text(sel ? 0xFF16110C : th.goldSoft, min * 0.023f, sel));
                    }
                }
            }
            y += rh;
        }
        c.restore();

        if (settingsMaxScroll(min) > 0) {
            float trackTop = top, trackH = bottom - top;
            float frac = trackH / (trackH + settingsMaxScroll(min));
            float knobH = Math.max(min * 0.06f, trackH * frac);
            float knobY = trackTop + (trackH - knobH) * (settingsScroll / settingsMaxScroll(min));
            c.drawRoundRect(new RectF(panel.right - min * 0.018f, knobY, panel.right - min * 0.008f, knobY + knobH),
                    6, 6, Painter.fill(Painter.withAlpha(th.gold, 0.55f)));
        }
    }

    /** returns the row under a y inside the panel, or null */
    SRow rowAt(float y, float min) {
        float top = settingsTop(min);
        float yy = top - settingsScroll;
        for (SRow r : settingsRows()) {
            float rh = rowH(min, r);
            if (y >= yy && y < yy + rh) return r;
            yy += rh;
        }
        return null;
    }

    void applyRow(SRow r, float x, float min) {
        float panelLeft = settingsPanelRect(min, getHeight(), getWidth()).left;
        float left = panelLeft + min * 0.035f;
        float right = panelLeft + settingsPanelRect(min, getHeight(), getWidth()).width() * 0.50f;
        if (r.kind == 1) {
            int dir = x < (left + right) / 2f ? -1 : 1;
            stepSetting(r.key, dir);
        } else {
            float cw = (right - left) / r.opts.length;
            int k = (int) ((x - left) / cw);
            if (k < 0) k = 0;
            if (k >= r.opts.length) k = r.opts.length - 1;
            setSetting(r.key, k);
        }
    }

'''
s = s[:start] + new_block + s[end:]

# ---------- settings touch ----------
old_touch_start = s.index("                if (settingsOpen) {")
old_touch_end = s.index("                float xr = min * 0.075f;")
new_touch = '''                if (settingsOpen) {
                    SRow row = rowAt(y, min);
                    if (row != null && row.kind != 0) { applyRow(row, x, min); return true; }
                    settingsOpen = false;
                    invalidate();
                    return true;
                }

'''
s = s[:old_touch_start] + new_touch + s[old_touch_end:]

# drag to scroll inside the panel
s = s.replace("""            case MotionEvent.ACTION_MOVE: {
                int hh = hit(x, y);""","""            case MotionEvent.ACTION_MOVE: {
                if (settingsOpen) {
                    float min0 = Math.min(getWidth(), getHeight());
                    settingsScroll = Math.max(0, Math.min(settingsScroll - (y - downY), settingsMaxScroll(min0)));
                    downY = y;
                    invalidate();
                    return true;
                }
                int hh = hit(x, y);""")
open(p, 'w', encoding='utf-8').write(s)
print("settings screen replaced")
