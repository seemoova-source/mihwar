import re
p = 'java/com/mihwar/app/WheelView.java'
s = open(p, encoding='utf-8').read()

# ---------------- state fields ----------------
s = s.replace("""    int order = 0;               // 0 alphabetical, 1 most used
    int iconSize = 1;            // 0 small, 1 medium, 2 large""",
"""    int order = 0;               // 0 alphabetical, 1 most used
    int iconSize = 1;            // 0 small, 1 medium, 2 large
    int wheelSize = 1;           // 0 small .. 3 huge
    int ringWidth = 1;           // 0 thin, 1 normal, 2 thick
    int ornament = 1;            // 0 none, 1 ticks, 2 dots
    int alphaPct = 100;          // 20..100
    int accent = 0;              // 0 gold, 1 silver, 2 blue, 3 red
    int labelSize = 1;           // 0 14sp, 1 15sp, 2 17sp
    boolean labelShadow = true;
    boolean categoryIcons = false;
    int speed = 1;               // 0 slow, 1 normal, 2 fast
    float settingsScroll = 0f;""")

s = s.replace("""        showSearch = p.getBoolean("search", true);
        ballOn = p.getBoolean("ball", true);""",
"""        showSearch = p.getBoolean("search", true);
        ballOn = p.getBoolean("ball", true);
        wheelSize = p.getInt("wsize", 1);
        ringWidth = p.getInt("ringw", 1);
        ornament = p.getInt("ornament", 1);
        alphaPct = p.getInt("alpha", 100);
        accent = p.getInt("accent", 0);
        labelSize = p.getInt("lsize", 1);
        labelShadow = p.getBoolean("lshadow", true);
        categoryIcons = p.getBoolean("caticons", false);
        speed = p.getInt("speed", 1);""")

# ---------------- per-frame state ----------------
s = s.replace("""        s.iconScale = iconSize == 0 ? 0.86f : iconSize == 2 ? 1.16f : 1f;""",
"""        s.iconScale = iconSize == 0 ? 0.86f : iconSize == 2 ? 1.16f : 1f;
        s.wheelScale = wheelSize == 0 ? 0.82f : wheelSize == 2 ? 1.14f : wheelSize == 3 ? 1.28f : 1f;
        s.ringW = ringWidth == 0 ? 2f : ringWidth == 2 ? 5.5f : 3.4f;
        s.ornament = ornament;
        s.accent = accentColor(th.gold);
        s.labelPx = labelSize == 0 ? 14f : labelSize == 2 ? 17f : 15f;
        s.labelShadow = labelShadow;
        s.categoryIcons = categoryIcons;
        s.speed = speed == 0 ? 0.45f : speed == 2 ? 2.1f : 1f;""")

s = s.replace("""        s.spin = s.t * 0.22f;""","""        s.spin = s.t * 0.22f * s.speed;""")

# wheel radius follows the size setting
s = s.replace("""        s.R = min * 0.40f;
        int pg = pageCount();
        if (pg > 1) s.R *= 0.88f;""","""        s.R = min * 0.40f * (wheelSize == 0 ? 0.82f : wheelSize == 2 ? 1.14f : wheelSize == 3 ? 1.28f : 1f);
        int pg = pageCount();
        if (pg > 1) s.R *= 0.88f;""")

# accent helper
s = s.replace("""    RectF settingsPanelRect(""","""    int accentColor(int themeGold) {
        switch (accent) {
            case 1: return 0xFFD8DEE6;
            case 2: return 0xFF4FC3F7;
            case 3: return 0xFFFF5C5C;
            default: return themeGold;
        }
    }

    RectF settingsPanelRect(""")

# global transparency: wrap the whole frame
s = s.replace("""        Theme th = Themes.ALL[themeIndex % Themes.ALL.length];""",
"""        Theme th = Themes.ALL[themeIndex % Themes.ALL.length];
        int layer = alphaPct < 100 ? c.saveLayerAlpha(0, 0, w, h, Math.round(255f * alphaPct / 100f)) : -1;""")
s = s.replace("""        // keep the frame loop running: rings spin, tiles breathe, background elements move
        postInvalidateOnAnimation();""",
"""        if (layer >= 0) c.restoreToCount(layer);
        // keep the frame loop running: rings spin, tiles breathe, background elements move
        postInvalidateOnAnimation();""")

open(p, 'w', encoding='utf-8').write(s)
print('view state ok')
