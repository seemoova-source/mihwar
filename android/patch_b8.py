p = 'java/com/mihwar/app/WheelView.java'
s = open(p, encoding='utf-8').read()

# ---------- draw the action sheet ----------
s = s.replace("""        // settings gear (bottom-right, opposite the ✕)""","""        if (sheetIndex >= 0 && sheetIndex < items.size()) {
            Item it = items.get(sheetIndex);
            String[] acts = {"مفضلة", "إخفاء", "إخفاء الفئة", "مخصصة"};
            float bw = min * 0.26f, bh = min * 0.062f;
            float bx = w / 2f - bw / 2f;
            float by = min * 0.34f;
            c.drawRoundRect(new RectF(bx, by, bx + bw, by + acts.length * bh), 22, 22, Painter.fill(0xF20B0A0F));
            c.drawRoundRect(new RectF(bx, by, bx + bw, by + acts.length * bh), 22, 22, Painter.stroke(Painter.withAlpha(th.gold, 0.6f), 2f));
            for (int k = 0; k < acts.length; k++) {
                String label = acts[k];
                if (k == 0 && isFav(it.packageName)) label = "شيل من المفضلة";
                c.drawText(label, bx + bw / 2f, by + k * bh + bh * 0.62f,
                        Painter.text(k == 1 ? 0xFFFF8A8A : th.goldSoft, min * 0.030f, false));
            }
        }

        // settings gear (bottom-right, opposite the ✕)""")

# ---------- touch: sheet handling replaces the plain favourite long press ----------
s = s.replace("""                if (!longFired && System.currentTimeMillis() - downTime > 480
                        && Math.hypot(x - downX, y - downY) < 24) {
                    int hi = hit(x, y);
                    if (hi >= 0 && level == 1) {
                        longFired = true;
                        toggleFav(items.get(hi).packageName);
                        return true;
                    }
                }""","""                if (!longFired && System.currentTimeMillis() - downTime > 480
                        && Math.hypot(x - downX, y - downY) < 24) {
                    int hi = hit(x, y);
                    if (hi >= 0) {
                        longFired = true;
                        sheetIndex = hi;
                        buzz();
                        invalidate();
                        return true;
                    }
                }""")

s = s.replace("""                if (settingsOpen) {
                    SRow row = rowAt(y, min);""","""                if (sheetIndex >= 0) {
                    float bw = min * 0.26f, bh = min * 0.062f;
                    float bx = getWidth() / 2f - bw / 2f, by = min * 0.34f;
                    if (x >= bx && x <= bx + bw && y >= by && y <= by + 4 * bh) {
                        int k = (int) ((y - by) / bh);
                        Item it = items.get(sheetIndex);
                        if (k == 0) toggleFav(it.packageName);
                        else if (k == 1) hideApp(it.packageName);
                        else if (k == 2 && it.category != null) hideCategory(it.category.name);
                        else if (k == 3) addCustom(it.packageName);
                        sheetIndex = -1;
                        invalidate();
                        return true;
                    }
                    sheetIndex = -1;
                    invalidate();
                    return true;
                }

                if (settingsOpen) {
                    SRow row = rowAt(y, min);""")

# ---------- ball settings rows ----------
s = s.replace("""        r.add(options(13, "الكورة العائمة", BALL_NAMES, ballOn ? 0 : 1));""",
"""        r.add(options(13, "الكورة العائمة", BALL_NAMES, ballOn ? 0 : 1));
        r.add(options(18, "حجم الكورة", new String[]{"صغير", "وسط", "كبير"}, sp().getInt("bsize", 1)));
        r.add(options(19, "مكان الكورة", new String[]{"يمين", "شمال"}, sp().getInt("bside", 0)));
        r.add(options(20, "شفافية الكورة", new String[]{"٦٠٪", "٨٠٪", "١٠٠٪"}, sp().getInt("balpha", 2)));
        r.add(options(21, "ارتفاع الكورة", new String[]{"فوق", "وسط", "تحت"}, sp().getInt("bheight", 1)));
        r.add(button(22, "إظهار البرامج المخفية"));""")

s = s.replace("""    SRow options(int key, String label, String[] opts, int cur) {""","""    SRow button(int key, String label) {
        SRow r = new SRow();
        r.kind = 3;
        r.key = key;
        r.label = label;
        r.opts = new String[]{""};
        return r;
    }

    SRow options(int key, String label, String[] opts, int cur) {""")

s = s.replace("""            case 14: bgMode = value;""","""            case 18: e.putInt("bsize", value); applyBallPrefs(); break;
            case 19: e.putInt("bside", value); applyBallPrefs(); break;
            case 20: e.putInt("balpha", value); applyBallPrefs(); break;
            case 21: e.putInt("bheight", value); applyBallPrefs(); break;
            case 14: bgMode = value;""")

s = s.replace("""    void stepSetting(int key, int dir) {""","""    void applyBallPrefs() {
        WheelService svc = WheelService.inst;
        if (svc != null) svc.rebuildBall();
    }

    void stepSetting(int key, int dir) {""")

# button row drawing + hit
s = s.replace("""                if (r.kind == 1) {""","""                if (r.kind == 3) {
                    RectF br = new RectF(left, cy - min * 0.026f, right, cy + min * 0.026f);
                    c.drawRoundRect(br, 16, 16, Painter.stroke(Painter.withAlpha(th.gold, 0.55f), 2f));
                    c.drawText(r.opts[0], br.centerX(), cy + min * 0.009f, Painter.text(th.goldSoft, min * 0.023f, false));
                } else if (r.kind == 1) {""")

s = s.replace("""        if (r.kind == 1) {
            int dir = x < (left + right) / 2f ? -1 : 1;
            stepSetting(r.key, dir);
        } else {""","""        if (r.kind == 3) {
            if (r.key == 22) unhideAll();
        } else if (r.kind == 1) {
            int dir = x < (left + right) / 2f ? -1 : 1;
            stepSetting(r.key, dir);
        } else {""")

open(p, 'w', encoding='utf-8').write(s)
print("sheet + ball rows ok")
