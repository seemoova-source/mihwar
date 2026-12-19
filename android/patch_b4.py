p = 'java/com/mihwar/app/WheelView.java'
s = open(p, encoding='utf-8').read()

start = s.index("    void stepSetting(int row, int dir) {")
end = s.index("    void launch(Item it) {")
new = '''    void stepSetting(int key, int dir) {
        if (key == 0) {
            themeIndex = (themeIndex + dir + Themes.ALL.length) % Themes.ALL.length;
            sp().edit().putInt("theme", themeIndex).apply();
        } else if (key == 1) {
            int cur = shapeOverride < 0 ? 8 : shapeOverride;
            int next = (cur + dir + 9) % 9;
            shapeOverride = next == 8 ? -1 : next;
            sp().edit().putInt("shape", shapeOverride).apply();
        }
        invalidate();
    }

    void setSetting(int key, int value) {
        android.content.SharedPreferences.Editor e = sp().edit();
        switch (key) {
            case 2: wheelSize = value; e.putInt("wsize", wheelSize); break;
            case 3: ringWidth = value; e.putInt("ringw", ringWidth); break;
            case 4: ornament = value; e.putInt("ornament", ornament); break;
            case 5: alphaPct = new int[]{20, 40, 60, 80, 100}[Math.min(4, value)]; e.putInt("alpha", alphaPct); break;
            case 6: accent = value; e.putInt("accent", accent); break;
            case 7: labelSize = value; e.putInt("lsize", labelSize); break;
            case 8: labelShadow = value == 1; e.putBoolean("lshadow", labelShadow); break;
            case 9: categoryIcons = value == 1; e.putBoolean("caticons", categoryIcons); break;
            case 10: speed = value; e.putInt("speed", speed); break;
            case 11: order = value; e.putInt("order", order); break;
            case 12: showSearch = value == 0; e.putBoolean("search", showSearch); break;
            case 13:
                ballOn = value == 0;
                e.putBoolean("ball", ballOn);
                WheelService svc = WheelService.inst;
                if (svc != null) svc.applyBall(ballOn);
                break;
        }
        e.apply();
        invalidate();
    }

'''
s = s[:start] + new + s[end:]
open(p, 'w', encoding='utf-8').write(s)
print("settings setters ok")
