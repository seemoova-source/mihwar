p = 'java/com/mihwar/app/WheelView.java'
s = open(p, encoding='utf-8').read()

# ---------- fields ----------
s = s.replace("""    long openStart = System.currentTimeMillis();""","""    int sheetIndex = -1;          // long-press action sheet target
    int dragIndex = -1;           // tile being dragged
    long openStart = System.currentTimeMillis();""")

# ---------- hidden + custom helpers ----------
s = s.replace("""    boolean isFav(String pkg) { return pkg != null && csv("fav").contains(pkg); }""",
"""    boolean isFav(String pkg) { return pkg != null && csv("fav").contains(pkg); }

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

    void addCustom(String pkg) {
        if (pkg == null) return;
        java.util.List<String> c = csv("custom");
        if (!c.contains(pkg)) c.add(pkg);
        saveCsv("custom", c);
        buzz();
        buildCategories();
        showCategories();
    }""")

# ---------- filter hidden apps and hidden categories ----------
s = s.replace("""    void buildCategories() {
        cats.clear();
        LinkedHashMap<String, List<Item>> map = new LinkedHashMap<>();
        for (Item i : allItems) {
            String key = i.cat == null ? "أخرى" : i.cat;
            List<Item> l = map.get(key);
            if (l == null) { l = new ArrayList<>(); map.put(key, l); }
            l.add(i);
        }""","""    void buildCategories() {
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
        }""")

open(p, 'w', encoding='utf-8').write(s)
print("hidden + custom ok")
