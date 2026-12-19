import re
base = 'java/com/mihwar/app/'

# ---------------- 2) two more icon shapes ----------------
p = base + 'Painter.java'
s = open(p, encoding='utf-8').read()
s = s.replace("""            case 7:
                p.addRoundRect(r, r.width() * 0.36f, r.width() * 0.36f, Path.Direction.CW);
                break;""","""            case 7:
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
            }""")
open(p, 'w', encoding='utf-8').write(s)

# ---------------- shapes list, day/night, background, open animation, haptics ----------------
p = base + 'WheelView.java'
s = open(p, encoding='utf-8').read()

s = s.replace('''    static final String[] SHAPE_NAMES = {"دائري", "مقوّس", "معيّن", "سداسي", "بيضاوي", "نجمة", "حاد", "مستدير", "تلقائي"};''',
'''    static final String[] SHAPE_NAMES = {"دائري", "مقوّس", "معيّن", "سداسي", "بيضاوي", "نجمة", "حاد", "مستدير", "خليجي", "قلب", "تلقائي"};''')

# new settings fields
s = s.replace("""    int speed = 1;               // 0 slow, 1 normal, 2 fast
    float settingsScroll = 0f;""","""    int speed = 1;               // 0 slow, 1 normal, 2 fast
    int bgMode = 0;              // 0 transparent, 1 soft scrim, 2 solid theme background
    boolean autoDay = false;
    int openFx = 1;              // 0 rotate, 1 zoom, 2 slide
    boolean haptics = true;
    float settingsScroll = 0f;""")
s = s.replace("""        speed = p.getInt("speed", 1);""","""        speed = p.getInt("speed", 1);
        bgMode = p.getInt("bgmode", 0);
        autoDay = p.getBoolean("autoday", false);
        openFx = p.getInt("openfx", 1);
        haptics = p.getBoolean("haptics", true);""")

# rows
s = s.replace('''        r.add(options(10, "سرعة الحركة", new String[]{"بطيء", "عادي", "سريع"}, speed));''',
'''        r.add(options(10, "سرعة الحركة", new String[]{"بطيء", "عادي", "سريع"}, speed));
        r.add(options(14, "الخلفية", new String[]{"شفافة", "ضباب", "صلبة"}, bgMode));
        r.add(options(15, "ليلي/نهاري", new String[]{"يدوي", "تلقائي"}, autoDay ? 1 : 0));
        r.add(options(16, "حركة الفتح", new String[]{"دوران", "تكبير", "انزلاق"}, openFx));
        r.add(options(17, "اهتزاز", new String[]{"مقفول", "شغال"}, haptics ? 1 : 0));''')

# setters
s = s.replace("""            case 13:
                ballOn = value == 0;""","""            case 14: bgMode = value; e.putInt("bgmode", bgMode); break;
            case 15: autoDay = value == 1; e.putBoolean("autoday", autoDay); break;
            case 16: openFx = value; e.putInt("openfx", openFx); break;
            case 17: haptics = value == 1; e.putBoolean("haptics", haptics); break;
            case 13:
                ballOn = value == 0;""")

# shape cycling with 11 slots
s = s.replace("""            int cur = shapeOverride < 0 ? 8 : shapeOverride;
            int next = (cur + dir + 9) % 9;
            shapeOverride = next == 8 ? -1 : next;""","""            int cur = shapeOverride < 0 ? 10 : shapeOverride;
            int next = (cur + dir + 11) % 11;
            shapeOverride = next == 10 ? -1 : next;""")
s = s.replace('''        r.add(stepper(1, "شكل الأيقونات", SHAPE_NAMES[shapeOverride < 0 ? 8 : shapeOverride]));''',
'''        r.add(stepper(1, "شكل الأيقونات", SHAPE_NAMES[shapeOverride < 0 ? 10 : shapeOverride]));''')

# theme choice honours day/night
s = s.replace("""        Theme th = Themes.ALL[themeIndex % Themes.ALL.length];""",
"""        Theme th = Themes.ALL[themeIndex % Themes.ALL.length];
        if (autoDay) {
            int hour = java.util.Calendar.getInstance().get(java.util.Calendar.HOUR_OF_DAY);
            if (hour >= 7 && hour < 18) th = Themes.ALL[1];
        }""")

# open animation + background mode around the whole frame
s = s.replace("""        int layer = alphaPct < 100 ? c.saveLayerAlpha(0, 0, w, h, Math.round(255f * alphaPct / 100f)) : -1;""",
"""        int layer = alphaPct < 100 ? c.saveLayerAlpha(0, 0, w, h, Math.round(255f * alphaPct / 100f)) : -1;
        float openK = Math.min(1f, (System.currentTimeMillis() - openStart) / 260f);
        openK = 1f - (1f - openK) * (1f - openK);
        int fx = c.save();
        if (openK < 1f) {
            if (openFx == 0) {
                c.rotate((1f - openK) * -14f, w / 2f, h / 2f);
                c.scale(0.9f + 0.1f * openK, 0.9f + 0.1f * openK, w / 2f, h / 2f);
            } else if (openFx == 1) {
                c.scale(0.82f + 0.18f * openK, 0.82f + 0.18f * openK, w / 2f, h / 2f);
            } else {
                c.translate((1f - openK) * min * 0.28f, 0);
            }
        }
        if (bgMode == 1) {
            Paint scrim = Painter.fill(0x33000000);
            c.drawRect(0, 0, w, h, scrim);
        } else if (bgMode == 2) {
            Themes.background(c, th, s);
        }""")
s = s.replace("""        if (layer >= 0) c.restoreToCount(layer);""",
"""        c.restoreToCount(fx);
        if (layer >= 0) c.restoreToCount(layer);""")

# open timestamp + haptics
s = s.replace("""    long turnStart = 0;""","""    long openStart = System.currentTimeMillis();
    long turnStart = 0;""")
s = s.replace("""    void turnPage(int delta) {
        turnDir = delta;""","""    void buzz() {
        if (!haptics) return;
        try {
            android.os.Vibrator v = (android.os.Vibrator) getContext().getSystemService(Context.VIBRATOR_SERVICE);
            if (v != null) v.vibrate(android.os.VibrationEffect.createOneShot(12, 60));
        } catch (Exception ignored) { }
    }

    void turnPage(int delta) {
        buzz();
        turnDir = delta;""")
s = s.replace("""    void showCategory(int index) {
        if (index < 0 || index >= cats.size()) return;""","""    void showCategory(int index) {
        if (index < 0 || index >= cats.size()) return;
        buzz();""")
s = s.replace("""    public void load() {
        Store.init(getContext());""","""    public void load() {
        openStart = System.currentTimeMillis();
        Store.init(getContext());""")
open(p, 'w', encoding='utf-8').write(s)
print("batch1 remainder ok")
