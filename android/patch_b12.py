p = 'java/com/mihwar/app/WheelView.java'
s = open(p, encoding='utf-8').read()

# ---------- new settings ----------
s = s.replace("""    boolean haptics = true;""","""    boolean haptics = true;
    boolean tickSound = false;
    boolean autoClose = false;
    boolean oneHand = false;
    boolean smartSuggest = true;
    long lastTouch = 0;""")
s = s.replace("""        haptics = p.getBoolean("haptics", true);""","""        haptics = p.getBoolean("haptics", true);
        tickSound = p.getBoolean("tick", false);
        autoClose = p.getBoolean("autoclose", false);
        oneHand = p.getBoolean("onehand", false);
        smartSuggest = p.getBoolean("suggest", true);""")

s = s.replace("""        r.add(button(22, "إظهار البرامج المخفية"));""","""        r.add(button(22, "إظهار البرامج المخفية"));
        r.add(header("السلوك والإضافات"));
        r.add(options(23, "صوت التمرير", new String[]{"مقفول", "شغال"}, tickSound ? 1 : 0));
        r.add(options(24, "قفل تلقائي ٥ ثواني", new String[]{"مقفول", "شغال"}, autoClose ? 1 : 0));
        r.add(options(25, "وضع اليد الواحدة", new String[]{"مقفول", "شغال"}, oneHand ? 1 : 0));
        r.add(options(26, "اقتراح حسب الوقت", new String[]{"مقفول", "شغال"}, smartSuggest ? 1 : 0));
        r.add(button(27, "رجعني لآخر برنامج"));
        r.add(button(28, "صدّر إعداداتك"));""")

s = s.replace("""            case 18: e.putInt("bsize", value);""","""            case 23: tickSound = value == 1; e.putBoolean("tick", tickSound); break;
            case 24: autoClose = value == 1; e.putBoolean("autoclose", autoClose); break;
            case 25: oneHand = value == 1; e.putBoolean("onehand", oneHand); break;
            case 26: smartSuggest = value == 1; e.putBoolean("suggest", smartSuggest); break;
            case 18: e.putInt("bsize", value);""")

s = s.replace("""        if (r.kind == 3) {
            if (r.key == 22) unhideAll();
        } else if (r.kind == 1) {""","""        if (r.kind == 3) {
            if (r.key == 22) unhideAll();
            else if (r.key == 27) backToLast();
            else if (r.key == 28) exportSettings();
        } else if (r.kind == 1) {""")

# ---------- behaviour helpers ----------
s = s.replace("""    void applyBallPrefs() {""","""    void tick() {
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
                sb.append(e.getKey()).append('=').append(String.valueOf(e.getValue())).append('\\n');
            }
            java.io.File f = new java.io.File(getContext().getExternalFilesDir(null), "mihwar-settings.txt");
            java.io.FileWriter w = new java.io.FileWriter(f);
            w.write(sb.toString());
            w.close();
            android.content.Intent send = new android.content.Intent(android.content.Intent.ACTION_SEND);
            send.setType("text/plain");
            send.putExtra(android.content.Intent.EXTRA_STREAM, android.net.Uri.fromFile(f));
            send.putExtra(android.content.Intent.EXTRA_TEXT, "إعدادات مِحور\\n" + sb);
            send.addFlags(android.content.Intent.FLAG_ACTIVITY_NEW_TASK | android.content.Intent.FLAG_GRANT_READ_URI_PERMISSION);
            getContext().startActivity(android.content.Intent.createChooser(send, "صدّر الإعدادات"));
        } catch (Exception ignored) { }
    }

    void applyBallPrefs() {""")

# ---------- suggestions + last-used badge + one-hand + auto close ----------
s = s.replace("""        for (Cat c : cats) applyManualOrder(c.name, c.items);""","""        if (smartSuggest) {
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

        for (Cat c : cats) applyManualOrder(c.name, c.items);""")

s = s.replace("""        s.spin = s.t * 0.22f * s.speed;""","""        s.spin = s.t * 0.22f * s.speed;
        if (oneHand) s.cy = h * 0.62f;""")

s = s.replace("""        if (layer >= 0) c.restoreToCount(layer);""","""        if (layer >= 0) c.restoreToCount(layer);
        if (autoClose && lastTouch > 0 && System.currentTimeMillis() - lastTouch > 5000 && onClose != null) {
            lastTouch = 0;
            onClose.run();
        }""")

s = s.replace("""    void buzz() {""","""    void buzz() {
        lastTouch = System.currentTimeMillis();""")

s = s.replace("""    void turnPage(int delta) {
        buzz();""","""    void turnPage(int delta) {
        buzz();
        tick();""")
open(p, 'w', encoding='utf-8').write(s)
print("batch 3 partial ok")
