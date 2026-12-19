package com.mihwar.app;

import android.content.Context;
import android.content.Intent;
import android.graphics.Bitmap;
import android.graphics.Canvas;
import android.graphics.Path;
import android.graphics.RectF;
import android.graphics.Paint;
import android.view.MotionEvent;
import android.view.View;

import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;

/** The wheel: first ring = categories, second ring = the apps inside one category. */
public class WheelView extends View {

    static final int PER_PAGE = 12;

    final List<Item> allItems = new ArrayList<>();
    final List<Cat> cats = new ArrayList<>();
    final List<Item> items = new ArrayList<>();
    final List<Item> filtered = new ArrayList<>();

    int level = 0;
    int catIndex = -1;
    int hover = -1;
    int page = 0;
    String filter = "";
    int themeIndex = 0;
    int sheetIndex = -1;          // long-press action sheet target
    int dragIndex = -1;           // tile being dragged
    long openStart = System.currentTimeMillis();
    long turnStart = 0;
    int turnDir = 1;
    int shapeOverride = -1;      // -1 = follow the theme
    boolean shapePanel = false;
    boolean settingsOpen = false;
    int order = 0;               // 0 alphabetical, 1 most used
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
    int bgMode = 0;              // 0 transparent, 1 soft scrim, 2 solid theme background
    boolean autoDay = false;
    int openFx = 1;              // 0 rotate, 1 zoom, 2 slide
    boolean haptics = true;
    boolean tickSound = false;
    boolean autoClose = false;
    boolean oneHand = false;
    boolean smartSuggest = true;
    long lastTouch = 0;
    float settingsScroll = 0f;
    boolean showSearch = true;
    boolean ballOn = true;

    static final String[] SHAPE_NAMES = {"دائري", "مقوّس", "معيّن", "سداسي", "بيضاوي", "نجمة", "حاد", "مستدير", "خليجي", "قلب", "تلقائي"};
    static final String[] ORDER_NAMES = {"أبجدي", "الأكثر استخدامًا"};
    static final String[] SIZE_NAMES = {"صغير", "وسط", "كبير"};
    static final String[] SEARCH_NAMES = {"ظاهر", "مخفي"};
    static final String[] BALL_NAMES = {"شغالة", "مقفولة"};

    java.util.List<String> csv(String key) {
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

    boolean isHidden(String pkg) { return pkg != null && csv("hidden").contains(pkg); }

    void hideApp(String pkg) {
        if (pkg == null) return;
        java.util.List<String> h = csv("hidden");
        if (!h.contains(pkg)) h.add(pkg);
        saveCsv("hidden", h);
        buzz();
        buildCategories();
        showCategories();
    }

    void unhideAll() {
        saveCsv("hidden", new java.util.ArrayList<String>());
        buildCategories();
        showCategories();
    }

    void hideCategory(String name) {
        if (name == null) return;
        java.util.List<String> h = csv("hidcats");
        if (!h.contains(name)) h.add(name);
        saveCsv("hidcats", h);
        buzz();
        buildCategories();
        showCategories();
    }

    void applyManualOrder(String catName, List<Item> list) {
        String v = sp().getString("ord_" + catName, "");
        if (v == null || v.isEmpty()) return;
        final java.util.List<String> order = java.util.Arrays.asList(v.split(","));
        java.util.Collections.sort(list, new java.util.Comparator<Item>() {
            public int compare(Item a, Item b) {
                int ia = order.indexOf(a.packageName), ib = order.indexOf(b.packageName);
                if (ia < 0) ia = 9999;
                if (ib < 0) ib = 9999;
                if (ia != ib) return ia - ib;
                return a.label.compareToIgnoreCase(b.label);
            }
        });
    }

    void saveManualOrder(String catName, List<Item> list) {
        StringBuilder sb = new StringBuilder();
        for (Item i : list) { if (sb.length() > 0) sb.append(','); sb.append(i.packageName); }
        sp().edit().putString("ord_" + catName, sb.toString()).apply();
    }

    void addCustom(String pkg) {
        if (pkg == null) return;
        java.util.List<String> c = csv("custom");
        if (!c.contains(pkg)) c.add(pkg);
        saveCsv("custom", c);
        buzz();
        buildCategories();
        showCategories();
    }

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

    android.content.SharedPreferences sp() {
        return getContext().getSharedPreferences("mihwar", 0);
    }
    long startedAt = System.currentTimeMillis();
    Runnable onClose;

    public WheelView(Context ctx) {
        super(ctx);
        setLayerType(LAYER_TYPE_HARDWARE, null);
        android.content.SharedPreferences p = ctx.getSharedPreferences("mihwar", 0);
        shapeOverride = p.getInt("shape", -1);
        themeIndex = p.getInt("theme", 0);
        order = p.getInt("order", 0);
        iconSize = p.getInt("size", 1);
        showSearch = p.getBoolean("search", true);
        ballOn = p.getBoolean("ball", true);
        wheelSize = p.getInt("wsize", 1);
        ringWidth = p.getInt("ringw", 1);
        ornament = p.getInt("ornament", 1);
        alphaPct = p.getInt("alpha", 100);
        accent = p.getInt("accent", 0);
        labelSize = p.getInt("lsize", 1);
        labelShadow = p.getBoolean("lshadow", true);
        categoryIcons = p.getBoolean("caticons", false);
        speed = p.getInt("speed", 1);
        bgMode = p.getInt("bgmode", 0);
        autoDay = p.getBoolean("autoday", false);
        openFx = p.getInt("openfx", 1);
        haptics = p.getBoolean("haptics", true);
        tickSound = p.getBoolean("tick", false);
        autoClose = p.getBoolean("autoclose", false);
        oneHand = p.getBoolean("onehand", false);
        smartSuggest = p.getBoolean("suggest", true);
    }

    /** Nothing heavy here: the store already has the list (from disk or memory). */
    public void load() {
        openStart = System.currentTimeMillis();
        Store.init(getContext());
        Store.onUpdate = new Runnable() {
            public void run() {
                pullFromStore();
            }
        };
        pullFromStore();
    }

    void pullFromStore() {
        boolean changed;
        synchronized (Store.lock) {
            changed = allItems.size() != Store.items.size();
            if (changed) {
                allItems.clear();
                allItems.addAll(Store.items);
            }
        }
        if (order == 1 && !allItems.isEmpty()) {
            final android.content.SharedPreferences p = sp();
            java.util.Collections.sort(allItems, new java.util.Comparator<Item>() {
                public int compare(Item a, Item b) {
                    int ua = a.packageName == null ? -1 : p.getInt("use_" + a.packageName, 0);
                    int ub = b.packageName == null ? -1 : p.getInt("use_" + b.packageName, 0);
                    if (ua != ub) return ub - ua;
                    return a.label.compareToIgnoreCase(b.label);
                }
            });
            changed = true;
        }
        if (changed || cats.isEmpty()) {
            buildCategories();
            if (level == 0) showCategories();
            else if (catIndex >= 0 && catIndex < cats.size()) refresh();
        }
        invalidate();
    }

    // ---------------- categories ----------------

    void buildCategories() {
        cats.clear();
        java.util.List<String> hidCats = csv("hidcats");
        java.util.List<String> customPkgs = csv("custom");
        LinkedHashMap<String, List<Item>> map = new LinkedHashMap<>();
        for (Item i : allItems) {
            if (isHidden(i.packageName)) continue;
            String key = i.cat == null ? "أخرى" : i.cat;
            if (hidCats.contains(key)) continue;
            List<Item> l = map.get(key);
            if (l == null) { l = new ArrayList<>(); map.put(key, l); }
            l.add(i);
        }
        List<Item> custom = new ArrayList<>();
        for (String pkg : customPkgs) {
            for (Item i : allItems) if (pkg.equals(i.packageName)) { custom.add(i); break; }
        }
        if (!custom.isEmpty()) {
            Cat cc = new Cat();
            cc.name = "مخصصة";
            cc.items = custom;
            cc.color = 0xFFFF9AE0;
            cc.icon = Store.letterIcon("مخصصة", cc.color);
            cats.add(cc);
        }
        // المفضلة and آخر المستخدم come first when they have anything in them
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

        if (smartSuggest) {
            int hour = java.util.Calendar.getInstance().get(java.util.Calendar.HOUR_OF_DAY);
            String[] want = hour < 12 ? new String[]{"تواصل", "إنتاجية", "أخبار"}
                    : hour < 17 ? new String[]{"إنتاجية", "تواصل"}
                    : hour < 22 ? new String[]{"وسائط", "تواصل"} : new String[]{"وسائط"};
            List<Item> sug = new ArrayList<>();
            for (String w : want) {
                List<Item> l = map.get(w);
                if (l == null) continue;
                for (Item i : l) {
                    if (sug.size() >= 4) break;
                    if (!sug.contains(i)) sug.add(i);
                }
            }
            if (!sug.isEmpty()) {
                Cat c = new Cat();
                c.name = "مقترح الآن";
                c.items = sug;
                c.color = 0xFF7FD1A8;
                c.icon = Store.letterIcon("مقترح الآن", c.color);
                cats.add(c);
            }
        }

        for (Cat c : cats) applyManualOrder(c.name, c.items);
        for (List<Item> l : map.values()) applyManualOrder("", l);

        int[] palette = {0xFFD9B46A, 0xFF9FD8F0, 0xFFC9A0FF, 0xFFFF9AE0, 0xFF7FD1A8, 0xFFE8B25E, 0xFFA8B6C4};
        int k = 0;
        for (String key : map.keySet()) {
            Cat c = new Cat();
            c.name = key;
            c.items = map.get(key);
            c.color = palette[k % palette.length];
            c.icon = Store.letterIcon(key, c.color);
            cats.add(c);
            k++;
        }
    }

    void showCategories() {
        turnStart = System.currentTimeMillis();
        turnDir = -1;
        level = 0;
        catIndex = -1;
        page = 0;
        items.clear();
        for (Cat c : cats) {
            Item it = new Item();
            it.label = c.name + " · " + c.items.size();
            it.icon = c.icon;
            it.category = c;
            items.add(it);
        }
        hover = -1;
        invalidate();
    }

    void showCategory(int index) {
        if (index < 0 || index >= cats.size()) return;
        buzz();
        level = 1;
        catIndex = index;
        page = 0;
        refresh();
    }

    void refresh() {
        turnStart = System.currentTimeMillis();
        filtered.clear();
        String f = filter == null ? "" : filter.trim().toLowerCase();
        List<Item> source = level == 1 && catIndex >= 0 ? cats.get(catIndex).items : allItems;
        for (Item i : source) if (f.isEmpty() || i.label.toLowerCase().contains(f)) filtered.add(i);
        int pages = Math.max(1, (filtered.size() + PER_PAGE - 1) / PER_PAGE);
        if (page >= pages) page = pages - 1;
        if (page < 0) page = 0;
        items.clear();
        int from = page * PER_PAGE;
        for (int k = from; k < Math.min(from + PER_PAGE, filtered.size()); k++) items.add(filtered.get(k));
        hover = -1;
        invalidate();
    }

    public void setFilter(String f) {
        filter = f == null ? "" : f;
        page = 0;
        if (filter.trim().isEmpty()) {
            if (level == 1 && catIndex >= 0) refresh(); else showCategories();
        } else {
            level = 1;
            catIndex = -1;
            refresh();
        }
    }

    int pageCount() {
        return Math.max(1, (filtered.size() + PER_PAGE - 1) / PER_PAGE);
    }

    void buzz() {
        lastTouch = System.currentTimeMillis();
        if (!haptics) return;
        try {
            android.os.Vibrator v = (android.os.Vibrator) getContext().getSystemService(Context.VIBRATOR_SERVICE);
            if (v != null) v.vibrate(android.os.VibrationEffect.createOneShot(12, 60));
        } catch (Exception ignored) { }
    }

    void turnPage(int delta) {
        buzz();
        tick();
        turnDir = delta;
        turnStart = System.currentTimeMillis();
        int np = page + delta;
        if (np < 0 || np >= pageCount()) return;
        page = np;
        refresh();
    }

    void back() {
        if (level == 1) {
            if (!filter.trim().isEmpty()) filter = "";
            showCategories();
        } else if (onClose != null) {
            onClose.run();
        }
    }

    // ---------------- drawing ----------------

    String lastError = null;

    @Override
    protected void onDraw(Canvas c) {
        try {
            drawWheel(c);
        } catch (Throwable t) {
            lastError = t.getClass().getSimpleName() + ": " + t.getMessage();
            Log.err(getContext(), "onDraw", t);
            float w = getWidth(), h = getHeight();
            Paint p = Painter.fill(0xCC000000);
            c.drawRect(0, 0, w, h, p);
            c.drawText("خطأ في الرسم: " + lastError, w / 2f, h / 2f, Painter.text(0xFFFF8A8A, 34, false));
        }
        postInvalidateOnAnimation();
    }

    void drawWheel(Canvas c) {
        float w = getWidth(), h = getHeight();
        float min = Math.min(w, h);
        CanvasState s = new CanvasState();
        s.w = w; s.h = h;
        s.cx = w / 2f;
        s.cy = h / 2f;
        s.R = min * 0.40f * (wheelSize == 0 ? 0.82f : wheelSize == 2 ? 1.14f : wheelSize == 3 ? 1.28f : 1f);
        int pg = pageCount();
        if (pg > 1) s.R *= 0.88f;
        s.t = (System.currentTimeMillis() - startedAt) / 1000f;
        long sinceTurn = System.currentTimeMillis() - turnStart;
        float k = Math.min(1f, sinceTurn / 280f);
        s.turn = (1f - k) * (1f - k) * 34f * turnDir;
        s.spin = s.t * 0.22f * s.speed;
        if (oneHand) s.cy = h * 0.62f;
        s.hover = hover;
        s.items = items;
        s.res = getResources();
        s.count = items.size();

        Theme th = Themes.ALL[themeIndex % Themes.ALL.length];
        if (autoDay) {
            int hour = java.util.Calendar.getInstance().get(java.util.Calendar.HOUR_OF_DAY);
            if (hour >= 7 && hour < 18) th = Themes.ALL[1];
        }
        int layer = alphaPct < 100 ? c.saveLayerAlpha(0, 0, w, h, Math.round(255f * alphaPct / 100f)) : -1;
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
        }
        s.shape = shapeOverride >= 0 ? shapeOverride : Themes.shapeFor(th);
        s.iconScale = iconSize == 0 ? 0.86f : iconSize == 2 ? 1.16f : 1f;
        s.wheelScale = wheelSize == 0 ? 0.82f : wheelSize == 2 ? 1.14f : wheelSize == 3 ? 1.28f : 1f;
        s.ringW = ringWidth == 0 ? 2f : ringWidth == 2 ? 5.5f : 3.4f;
        s.ornament = ornament;
        s.accent = accentColor(th.gold);
        s.labelPx = labelSize == 0 ? 14f : labelSize == 2 ? 17f : 15f;
        s.labelShadow = labelShadow;
        s.categoryIcons = categoryIcons;
        s.speed = speed == 0 ? 0.45f : speed == 2 ? 2.1f : 1f;
        // no background: the wheel floats over the app underneath
        Themes.wheel(c, th, s);

        if (items.isEmpty()) {
            Paint tp = Painter.text(0xFFEDE3CF, min * 0.045f, true);
            if (Store.loading) {
                String line = Store.total > 0
                        ? "بقرأ البرامج… " + Store.done + " / " + Store.total
                        : "بقرأ البرامج…";
                c.drawText(line, w / 2f, h / 2f - min * 0.02f, tp);
                if (Store.total > 0) {
                    float bw = min * 0.42f, bh = 6f;
                    float bx = w / 2f - bw / 2f, by = h / 2f + min * 0.03f;
                    c.drawRoundRect(bx, by, bx + bw, by + bh, 3, 3, Painter.fill(0x33FFFFFF));
                    c.drawRoundRect(bx, by, bx + bw * (Store.done / (float) Math.max(1, Store.total)), by + bh, 3, 3,
                            Painter.fill(0xFFD9B46A));
                }
            } else {
                c.drawText(filter.isEmpty() ? "مفيش برامج" : "مفيش برنامج بالاسم ده", w / 2f, h / 2f, tp);
            }
        }

        if (level == 0 && items.size() > 0) {
            Paint tp = Painter.text(0xFFB6A98F, min * 0.032f, false);
            c.drawText("اختار فئة", w / 2f, min * 0.16f, tp);
        }

        if (level == 1) {
            float bx = min * 0.10f, by = min * 0.10f, br = min * 0.055f;
            c.drawCircle(bx, by, br, Painter.fill(0x33000000));
            c.drawCircle(bx, by, br, Painter.stroke(Painter.withAlpha(th.gold, 0.8f), 2f));
            Paint ap = Painter.stroke(0xFFF0D49A, 3.5f);
            c.drawLine(bx + br * 0.35f, by - br * 0.4f, bx - br * 0.3f, by, ap);
            c.drawLine(bx - br * 0.3f, by, bx + br * 0.35f, by + br * 0.4f, ap);

            String title = catIndex >= 0 && catIndex < cats.size() ? cats.get(catIndex).name : "نتيجة البحث";
            Paint hp = Painter.text(0xFFF0D49A, min * 0.040f, true);
            c.drawText(title, w / 2f, min * 0.105f, hp);
        }

        if (sheetIndex >= 0 && sheetIndex < items.size()) {
            Item it = items.get(sheetIndex);
            String[] acts = {"مفضلة", "إخفاء", "إخفاء الفئة", "مخصصة"};
            float bw = min * 0.26f, bh = min * 0.062f;
            float bx = w / 2f - bw / 2f;
            float by = min * 0.34f;
            c.drawRoundRect(new RectF(bx, by, bx + bw, by + acts.length * bh), 22, 22, Painter.fill(0xF20B0A0F));
            c.drawRoundRect(new RectF(bx, by, bx + bw, by + acts.length * bh), 22, 22, Painter.stroke(Painter.withAlpha(th.gold, 0.6f), 2f));
            for (int kk = 0; kk < acts.length; kk++) {
                String label = acts[kk];
                if (kk == 0 && isFav(it.packageName)) label = "شيل من المفضلة";
                c.drawText(label, bx + bw / 2f, by + kk * bh + bh * 0.62f,
                        Painter.text(kk == 1 ? 0xFFFF8A8A : th.goldSoft, min * 0.030f, false));
            }
        }

        // settings gear (bottom-right, opposite the ✕)
        float gx = w - min * 0.235f, gy = min * 0.10f, gr = min * 0.050f;
        c.drawCircle(gx, gy, gr, Painter.fill(0x44000000));
        c.drawCircle(gx, gy, gr, Painter.stroke(Painter.withAlpha(th.gold, 0.9f), 2.5f));
        c.drawCircle(gx, gy, gr * 0.30f, Painter.stroke(0xFFF0D49A, 3f));
        for (int i = 0; i < 8; i++) {
            double a = Math.toRadians(i * 45);
            float x1 = gx + (float) (Math.cos(a) * gr * 0.42f), y1 = gy + (float) (Math.sin(a) * gr * 0.42f);
            float x2 = gx + (float) (Math.cos(a) * gr * 0.72f), y2 = gy + (float) (Math.sin(a) * gr * 0.72f);
            c.drawLine(x1, y1, x2, y2, Painter.stroke(0xFFF0D49A, 3.5f));
        }

        if (settingsOpen) drawSettings(c, th, s, min);

        // close button (top-right) and theme button (bottom-left), inside the wheel window only
        float xr = min * 0.055f;
        float xx = w - min * 0.10f, xy = min * 0.10f;
        c.drawCircle(xx, xy, xr, Painter.fill(0x33000000));
        c.drawCircle(xx, xy, xr, Painter.stroke(Painter.withAlpha(th.gold, 0.85f), 2f));
        Paint xp = Painter.stroke(0xFFF0D49A, 3.5f);
        c.drawLine(xx - xr * 0.38f, xy - xr * 0.38f, xx + xr * 0.38f, xy + xr * 0.38f, xp);
        c.drawLine(xx + xr * 0.38f, xy - xr * 0.38f, xx - xr * 0.38f, xy + xr * 0.38f, xp);

        int pages = pageCount();
        if (pages > 1) {
            float ar = min * 0.040f;
            float ay = h / 2f;
            float lx = w / 2f - min * 0.455f;
            float rx = w / 2f + min * 0.455f;
            for (int side = 0; side < 2; side++) {
                float bx = side == 0 ? lx : rx;
                boolean can = side == 0 ? page > 0 : page < pages - 1;
                c.drawCircle(bx, ay, ar, Painter.fill(can ? 0x66000000 : 0x22000000));
                c.drawCircle(bx, ay, ar, Painter.stroke(Painter.withAlpha(th.gold, can ? 0.9f : 0.35f), 2.5f));
                Paint ap = Painter.stroke(can ? 0xFFF0D49A : 0x55F0D49A, 4f);
                float d = ar * 0.34f;
                if (side == 0) {
                    c.drawLine(bx + d * 0.6f, ay - d, bx - d * 0.5f, ay, ap);
                    c.drawLine(bx - d * 0.5f, ay, bx + d * 0.6f, ay + d, ap);
                } else {
                    c.drawLine(bx - d * 0.6f, ay - d, bx + d * 0.5f, ay, ap);
                    c.drawLine(bx + d * 0.5f, ay, bx - d * 0.6f, ay + d, ap);
                }
            }
            float dotY = h * 0.86f;
            float gap = Math.min(30f, (w * 0.8f) / pages);
            float startX = w / 2f - (pages - 1) * gap / 2f;
            for (int p = 0; p < pages; p++) {
                Paint dp = Painter.fill(p == page ? th.gold : 0x66FFFFFF);
                c.drawCircle(startX + p * gap, dotY, p == page ? 8f : 6f, dp);
            }
            Paint pp = Painter.text(0xFFB6A98F, min * 0.035f, false);
            c.drawText((page + 1) + " / " + pages, w / 2f, dotY + min * 0.055f, pp);
        }

        c.restoreToCount(fx);
        if (layer >= 0) c.restoreToCount(layer);
        if (autoClose && lastTouch > 0 && System.currentTimeMillis() - lastTouch > 5000 && onClose != null) {
            lastTouch = 0;
            onClose.run();
        }
        // keep the frame loop running: rings spin, tiles breathe, background elements move
        postInvalidateOnAnimation();
    }

    int accentColor(int themeGold) {
        switch (accent) {
            case 1: return 0xFFD8DEE6;
            case 2: return 0xFF4FC3F7;
            case 3: return 0xFFFF5C5C;
            default: return themeGold;
        }
    }

    RectF settingsPanelRect(float min, float h, float w) {
        return new RectF(min * 0.06f, min * 0.10f, w - min * 0.06f, h - min * 0.10f);
    }

    float rowY(float min, int row) {
        return min * 0.32f + row * min * 0.125f;
    }

    static final class SRow {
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

    SRow button(int key, String label) {
        SRow r = new SRow();
        r.kind = 3;
        r.key = key;
        r.label = label;
        r.opts = new String[]{""};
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
        r.add(stepper(1, "شكل الأيقونات", SHAPE_NAMES[shapeOverride < 0 ? 10 : shapeOverride]));
        r.add(options(2, "حجم العجلة", new String[]{"صغير", "وسط", "كبير", "ضخم"}, wheelSize));
        r.add(options(3, "سمك الحلقة", new String[]{"رفيع", "عادي", "سميك"}, ringWidth));
        r.add(options(4, "زخرفة الحلقة", new String[]{"بدون", "شرطات", "نقط"}, ornament));
        r.add(options(5, "شفافية العجلة", new String[]{"٢٠٪", "٤٠٪", "٦٠٪", "٨٠٪", "١٠٠٪"}, alphaIndex()));
        r.add(options(6, "لون التمييز", new String[]{"دهبي", "فضّي", "أزرق", "أحمر"}, accent));
        r.add(options(7, "حجم الخط", new String[]{"١٤", "١٥", "١٧"}, labelSize));
        r.add(options(8, "ظل الخط", new String[]{"مفيش", "موجود"}, labelShadow ? 1 : 0));
        r.add(options(9, "الفئات", new String[]{"بالنص", "بأيقونات"}, categoryIcons ? 1 : 0));
        r.add(options(10, "سرعة الحركة", new String[]{"بطيء", "عادي", "سريع"}, speed));
        r.add(options(14, "الخلفية", new String[]{"شفافة", "ضباب", "صلبة"}, bgMode));
        r.add(options(15, "ليلي/نهاري", new String[]{"يدوي", "تلقائي"}, autoDay ? 1 : 0));
        r.add(options(16, "حركة الفتح", new String[]{"دوران", "تكبير", "انزلاق"}, openFx));
        r.add(options(17, "اهتزاز", new String[]{"مقفول", "شغال"}, haptics ? 1 : 0));
        r.add(header("الترتيب والبحث"));
        r.add(options(11, "الترتيب", ORDER_NAMES, order));
        r.add(options(12, "البحث", SEARCH_NAMES, showSearch ? 0 : 1));
        r.add(options(13, "الكورة العائمة", BALL_NAMES, ballOn ? 0 : 1));
        r.add(options(18, "حجم الكورة", new String[]{"صغير", "وسط", "كبير"}, sp().getInt("bsize", 1)));
        r.add(options(19, "مكان الكورة", new String[]{"يمين", "شمال"}, sp().getInt("bside", 0)));
        r.add(options(20, "شفافية الكورة", new String[]{"٦٠٪", "٨٠٪", "١٠٠٪"}, sp().getInt("balpha", 2)));
        r.add(options(21, "ارتفاع الكورة", new String[]{"فوق", "وسط", "تحت"}, sp().getInt("bheight", 1)));
        r.add(button(22, "إظهار البرامج المخفية"));
        r.add(header("السلوك والإضافات"));
        r.add(options(23, "صوت التمرير", new String[]{"مقفول", "شغال"}, tickSound ? 1 : 0));
        r.add(options(24, "قفل تلقائي ٥ ثواني", new String[]{"مقفول", "شغال"}, autoClose ? 1 : 0));
        r.add(options(25, "وضع اليد الواحدة", new String[]{"مقفول", "شغال"}, oneHand ? 1 : 0));
        r.add(options(26, "اقتراح حسب الوقت", new String[]{"مقفول", "شغال"}, smartSuggest ? 1 : 0));
        r.add(button(27, "رجعني لآخر برنامج"));
        r.add(button(28, "صدّر إعداداتك"));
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
                if (r.kind == 3) {
                    RectF br = new RectF(left, cy - min * 0.026f, right, cy + min * 0.026f);
                    c.drawRoundRect(br, 16, 16, Painter.stroke(Painter.withAlpha(th.gold, 0.55f), 2f));
                    c.drawText(r.opts[0], br.centerX(), cy + min * 0.009f, Painter.text(th.goldSoft, min * 0.023f, false));
                } else if (r.kind == 1) {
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
        if (r.kind == 3) {
            if (r.key == 22) unhideAll();
            else if (r.key == 27) backToLast();
            else if (r.key == 28) exportSettings();
        } else if (r.kind == 1) {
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

    // ---------------- touch ----------------

    int hit(float x, float y) {
        float w = getWidth(), h = getHeight();
        float min = Math.min(w, h);
        float cx = w / 2f, cy = h / 2f, R = min * 0.40f;
        float dx = x - cx, dy = y - cy;
        float dist = (float) Math.hypot(dx, dy);
        if (dist < R * 0.55f || dist > R * 1.35f) return -1;
        if (items.isEmpty()) return -1;
        float ang = (float) Math.toDegrees(Math.atan2(dy, dx));
        float seg = 360f / items.size();
        float rel = (ang + 90 + seg / 2f + 720f) % 360f;
        int idx = (int) (rel / seg);
        return idx >= 0 && idx < items.size() ? idx : -1;
    }

    float downX, downY;
    long downTime = 0;
    boolean longFired = false;

    @Override
    public boolean onTouchEvent(MotionEvent e) {
        float x = e.getX(), y = e.getY();
        switch (e.getActionMasked()) {
            case MotionEvent.ACTION_DOWN:
                downX = x;
                downY = y;
                downTime = System.currentTimeMillis();
                longFired = false;
                // fall through
            case MotionEvent.ACTION_MOVE: {
                if (settingsOpen) {
                    float min0 = Math.min(getWidth(), getHeight());
                    settingsScroll = Math.max(0, Math.min(settingsScroll - (y - downY), settingsMaxScroll(min0)));
                    downY = y;
                    invalidate();
                    return true;
                }
                if (longFired && sheetIndex >= 0 && Math.hypot(x - downX, y - downY) > 30) {
                    // dragging a tile: swap it with whatever it is hovering over
                    int hi = hit(x, y);
                    if (hi >= 0 && hi != sheetIndex && level == 1 && catIndex >= 0 && catIndex < cats.size()) {
                        List<Item> list = cats.get(catIndex).items;
                        Item moved = items.get(sheetIndex);
                        Item target = items.get(hi);
                        int from = list.indexOf(moved), to = list.indexOf(target);
                        if (from >= 0 && to >= 0) {
                            list.remove(from);
                            list.add(to, moved);
                            saveManualOrder(cats.get(catIndex).name, list);
                            sheetIndex = hi;
                            refresh();
                            buzz();
                        }
                    }
                    return true;
                }
                if (!longFired && System.currentTimeMillis() - downTime > 480
                        && Math.hypot(x - downX, y - downY) < 24) {
                    int hi = hit(x, y);
                    if (hi >= 0) {
                        longFired = true;
                        sheetIndex = hi;
                        buzz();
                        invalidate();
                        return true;
                    }
                }
                int hh = hit(x, y);
                if (hh != hover) { hover = hh; invalidate(); }
                return true;
            }
            case MotionEvent.ACTION_UP: {
                float sdx = x - downX, sdy = y - downY;
                float min = Math.min(getWidth(), getHeight());

                if (Math.hypot(x - (getWidth() - min * 0.10f), y - (getHeight() - min * 0.10f)) < min * 0.075f) {
                    settingsOpen = !settingsOpen;
                    shapePanel = false;
                    invalidate();
                    return true;
                }
                if (sheetIndex >= 0) {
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
                    SRow row = rowAt(y, min);
                    if (row != null && row.kind != 0) { applyRow(row, x, min); return true; }
                    settingsOpen = false;
                    invalidate();
                    return true;
                }

                float xr = min * 0.075f;
                if (Math.hypot(x - (getWidth() - min * 0.10f), y - min * 0.10f) < xr) {
                    if (onClose != null) onClose.run();
                    return true;
                }
                if (level == 1) {
                    float bx = min * 0.10f, by = min * 0.10f, br = min * 0.075f;
                    if (Math.hypot(x - bx, y - by) < br) { back(); return true; }
                }

                int pages0 = pageCount();
                if (pages0 > 1) {
                    float ay = getHeight() / 2f;
                    float lx = getWidth() / 2f - min * 0.455f;
                    float rx = getWidth() / 2f + min * 0.455f;
                    if (Math.hypot(x - lx, y - ay) < min * 0.085f) { turnPage(-1); return true; }
                    if (Math.hypot(x - rx, y - ay) < min * 0.085f) { turnPage(1); return true; }
                    float gap = Math.min(30f, (getWidth() * 0.8f) / pages0);
                    float startX = getWidth() / 2f - (pages0 - 1) * gap / 2f;
                    float dotY = getHeight() * 0.86f;
                    for (int p = 0; p < pages0; p++) {
                        if (Math.abs(x - (startX + p * gap)) < gap * 0.5f && Math.abs(y - dotY) < min * 0.05f) {
                            page = p; refresh(); return true;
                        }
                    }
                }

                if (Math.abs(sdx) > 90 && Math.abs(sdx) > Math.abs(sdy) * 1.6f) {
                    turnPage(sdx < 0 ? 1 : -1);
                    return true;
                }

                int hh = hit(x, y);
                if (hh >= 0) {
                    Item it = items.get(hh);
                    if (level == 0 && it.category != null) showCategory(cats.indexOf(it.category));
                    else launch(it);
                    return true;
                }

                float dx = x - getWidth() / 2f, dy = y - getHeight() / 2f;
                float dist = (float) Math.hypot(dx, dy);
                float R = min * 0.40f;
                if (dist < R * 0.55f) {
                    // hub = change the shape, exactly like 0.2.0 (level 1: back one step)
                    if (level == 1) back();
                    else {
                        themeIndex = (themeIndex + 1) % Themes.ALL.length;
                        sp().edit().putInt("theme", themeIndex).apply();
                        invalidate();
                    }
                } else if (dist > R * 1.30f) {
                    // clearly outside the ring: close, don't eat the tap for long
                    if (onClose != null) onClose.run();
                }
                return true;
            }
        }
        return super.onTouchEvent(e);
    }

    void tick() {
        if (!tickSound) return;
        try {
            android.media.ToneGenerator tg = new android.media.ToneGenerator(android.media.AudioManager.STREAM_MUSIC, 30);
            tg.startTone(android.media.ToneGenerator.TONE_PROP_BEEP, 35);
        } catch (Exception ignored) { }
    }

    void backToLast() {
        java.util.List<String> r = csv("recent");
        if (r.isEmpty()) return;
        for (Item i : allItems) {
            if (r.get(0).equals(i.packageName)) { launch(i); return; }
        }
    }

    void exportSettings() {
        try {
            StringBuilder sb = new StringBuilder();
            for (java.util.Map.Entry<String, ?> e : sp().getAll().entrySet()) {
                sb.append(e.getKey()).append('=').append(String.valueOf(e.getValue())).append('\n');
            }
            java.io.File f = new java.io.File(getContext().getExternalFilesDir(null), "mihwar-settings.txt");
            java.io.FileWriter w = new java.io.FileWriter(f);
            w.write(sb.toString());
            w.close();
            android.content.Intent send = new android.content.Intent(android.content.Intent.ACTION_SEND);
            send.setType("text/plain");
            send.putExtra(android.content.Intent.EXTRA_STREAM, android.net.Uri.fromFile(f));
            send.putExtra(android.content.Intent.EXTRA_TEXT, "إعدادات مِحور\n" + sb);
            send.addFlags(android.content.Intent.FLAG_ACTIVITY_NEW_TASK | android.content.Intent.FLAG_GRANT_READ_URI_PERMISSION);
            getContext().startActivity(android.content.Intent.createChooser(send, "صدّر الإعدادات"));
        } catch (Exception ignored) { }
    }

    void applyBallPrefs() {
        WheelService svc = WheelService.inst;
        if (svc != null) svc.rebuildBall();
    }

    void stepSetting(int key, int dir) {
        if (key == 0) {
            themeIndex = (themeIndex + dir + Themes.ALL.length) % Themes.ALL.length;
            sp().edit().putInt("theme", themeIndex).apply();
        } else if (key == 1) {
            int cur = shapeOverride < 0 ? 10 : shapeOverride;
            int next = (cur + dir + 11) % 11;
            shapeOverride = next == 10 ? -1 : next;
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
            case 23: tickSound = value == 1; e.putBoolean("tick", tickSound); break;
            case 24: autoClose = value == 1; e.putBoolean("autoclose", autoClose); break;
            case 25: oneHand = value == 1; e.putBoolean("onehand", oneHand); break;
            case 26: smartSuggest = value == 1; e.putBoolean("suggest", smartSuggest); break;
            case 18: e.putInt("bsize", value); applyBallPrefs(); break;
            case 19: e.putInt("bside", value); applyBallPrefs(); break;
            case 20: e.putInt("balpha", value); applyBallPrefs(); break;
            case 21: e.putInt("bheight", value); applyBallPrefs(); break;
            case 14: bgMode = value; e.putInt("bgmode", bgMode); break;
            case 15: autoDay = value == 1; e.putBoolean("autoday", autoDay); break;
            case 16: openFx = value; e.putInt("openfx", openFx); break;
            case 17: haptics = value == 1; e.putBoolean("haptics", haptics); break;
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

    void launch(Item it) {
        if (it.packageName != null) {
            pushRecent(it.packageName);
            String key = "use_" + it.packageName;
            sp().edit().putInt(key, sp().getInt(key, 0) + 1).apply();
        }
        try {
            if (it.action != null) { it.action.run(); return; }
            Intent i = getContext().getPackageManager().getLaunchIntentForPackage(it.packageName);
            if (i != null) {
                i.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
                getContext().startActivity(i);
            }
        } catch (Exception ignored) { }
        if (onClose != null) onClose.run();
    }
}

final class Cat {
    String name;
    int color;
    Bitmap icon;
    List<Item> items;
}

final class CanvasState {
    float w, h, cx, cy, R, t;
    android.content.res.Resources res;
    int hover = -1, count, shape;
    float iconScale = 1f;
    float turn = 0f;      // page/category transition offset, in degrees
    float spin = 0f;      // ring rotation phase, in radians
    float wheelScale = 1f, ringW = 3.4f, labelPx = 15f, speed = 1f;
    int ornament = 1, accent = 0;
    boolean labelShadow = true, categoryIcons = false;
    List<Item> items;
}

final class Item {
    String label = "";
    String packageName;
    String activityName;
    String cat;
    Bitmap icon;
    Runnable action;
    boolean system;
    boolean iconTried;
    int iconRes;
    Cat category;

    static Item system(String label, int iconRes, Runnable r) {
        Item i = new Item();
        i.label = label;
        i.system = true;
        i.cat = "النظام";
        i.action = r;
        i.iconRes = iconRes;
        return i;
    }
}
