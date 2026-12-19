p = 'java/com/mihwar/app/WheelView.java'
s = open(p, encoding='utf-8').read()

# ---------- manual order storage ----------
s = s.replace("""    void addCustom(String pkg) {""","""    void applyManualOrder(String catName, List<Item> list) {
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

    void addCustom(String pkg) {""")

# apply the manual order inside every category
s = s.replace("""        int[] palette = {0xFFD9B46A, 0xFF9FD8F0, 0xFFC9A0FF, 0xFFFF9AE0, 0xFF7FD1A8, 0xFFE8B25E, 0xFFA8B6C4};""",
"""        for (Cat c : cats) applyManualOrder(c.name, c.items);
        for (List<Item> l : map.values()) applyManualOrder("", l);

        int[] palette = {0xFFD9B46A, 0xFF9FD8F0, 0xFFC9A0FF, 0xFFFF9AE0, 0xFF7FD1A8, 0xFFE8B25E, 0xFFA8B6C4};""")

# ---------- drag to reorder ----------
s = s.replace("""                if (!longFired && System.currentTimeMillis() - downTime > 480""",
"""                if (longFired && sheetIndex >= 0 && Math.hypot(x - downX, y - downY) > 30) {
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
                if (!longFired && System.currentTimeMillis() - downTime > 480""")
open(p, 'w', encoding='utf-8').write(s)
print("drag order ok")
