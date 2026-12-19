p = 'java/com/mihwar/app/WheelView.java'
s = open(p, encoding='utf-8').read()

# ---- favourites + recents in prefs ----
s = s.replace("""    android.content.SharedPreferences sp() {""","""    java.util.List<String> csv(String key) {
        String v = sp().getString(key, "");
        java.util.List<String> out = new java.util.ArrayList<>();
        if (v == null || v.isEmpty()) return out;
        for (String p : v.split(",")) if (!p.isEmpty()) out.add(p);
        return out;
    }

    void saveCsv(String key, java.util.List<String> list) {
        StringBuilder sb = new StringBuilder();
        for (String p : list) { if (sb.length() > 0) sb.append(','); sb.append(p); }
        sp().edit().putString(key, sb.toString()).apply();
    }

    boolean isFav(String pkg) { return pkg != null && csv("fav").contains(pkg); }

    void toggleFav(String pkg) {
        if (pkg == null) return;
        java.util.List<String> f = csv("fav");
        if (f.contains(pkg)) f.remove(pkg); else f.add(pkg);
        saveCsv("fav", f);
        buzz();
        buildCategories();
        if (level == 0) showCategories(); else refresh();
    }

    void pushRecent(String pkg) {
        if (pkg == null) return;
        java.util.List<String> r = csv("recent");
        r.remove(pkg);
        r.add(0, pkg);
        while (r.size() > 6) r.remove(r.size() - 1);
        saveCsv("recent", r);
    }

    android.content.SharedPreferences sp() {""")

# ---- categories: favourites + recents first ----
s = s.replace("""        int[] palette = {0xFFD9B46A, 0xFF9FD8F0, 0xFFC9A0FF, 0xFFFF9AE0, 0xFF7FD1A8, 0xFFE8B25E, 0xFFA8B6C4};""",
"""        // المفضلة and آخر المستخدم come first when they have anything in them
        List<Item> fav = new ArrayList<>();
        for (Item i : allItems) if (isFav(i.packageName)) fav.add(i);
        if (!fav.isEmpty()) {
            Cat c = new Cat();
            c.name = "المفضلة";
            c.items = fav;
            c.color = 0xFFFFD479;
            c.icon = Store.letterIcon("المفضلة", c.color);
            cats.add(c);
        }
        List<Item> rec = new ArrayList<>();
        for (String pkg : csv("recent")) {
            for (Item i : allItems) if (pkg.equals(i.packageName)) { rec.add(i); break; }
        }
        if (!rec.isEmpty()) {
            Cat c = new Cat();
            c.name = "آخر المستخدم";
            c.items = rec;
            c.color = 0xFF9FD8F0;
            c.icon = Store.letterIcon("آخر المستخدم", c.color);
            cats.add(c);
        }

        int[] palette = {0xFFD9B46A, 0xFF9FD8F0, 0xFFC9A0FF, 0xFFFF9AE0, 0xFF7FD1A8, 0xFFE8B25E, 0xFFA8B6C4};""")

# ---- long press = favourite ----
s = s.replace("""    float downX, downY;""","""    float downX, downY;
    long downTime = 0;
    boolean longFired = false;""")
s = s.replace("""            case MotionEvent.ACTION_DOWN:
                downX = x;
                downY = y;""","""            case MotionEvent.ACTION_DOWN:
                downX = x;
                downY = y;
                downTime = System.currentTimeMillis();
                longFired = false;""")
s = s.replace("""                int hh = hit(x, y);
                if (hh != hover) { hover = hh; invalidate(); }
                return true;""","""                if (!longFired && System.currentTimeMillis() - downTime > 480
                        && Math.hypot(x - downX, y - downY) < 24) {
                    int hi = hit(x, y);
                    if (hi >= 0 && level == 1) {
                        longFired = true;
                        toggleFav(items.get(hi).packageName);
                        return true;
                    }
                }
                int hh = hit(x, y);
                if (hh != hover) { hover = hh; invalidate(); }
                return true;""")

# ---- recents on launch ----
s = s.replace("""        if (it.packageName != null) {
            String key = "use_" + it.packageName;""","""        if (it.packageName != null) {
            pushRecent(it.packageName);
            String key = "use_" + it.packageName;""")
open(p, 'w', encoding='utf-8').write(s)
print("favourites + recents ok")
