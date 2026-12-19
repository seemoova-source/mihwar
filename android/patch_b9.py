p = 'java/com/mihwar/app/WheelView.java'
s = open(p, encoding='utf-8').read()
s = s.replace("""            for (int k = 0; k < acts.length; k++) {
                String label = acts[k];
                if (k == 0 && isFav(it.packageName)) label = "شيل من المفضلة";
                c.drawText(label, bx + bw / 2f, by + k * bh + bh * 0.62f,
                        Painter.text(k == 1 ? 0xFFFF8A8A : th.goldSoft, min * 0.030f, false));
            }""","""            for (int kk = 0; kk < acts.length; kk++) {
                String label = acts[kk];
                if (kk == 0 && isFav(it.packageName)) label = "شيل من المفضلة";
                c.drawText(label, bx + bw / 2f, by + kk * bh + bh * 0.62f,
                        Painter.text(kk == 1 ? 0xFFFF8A8A : th.goldSoft, min * 0.030f, false));
            }""")
open(p, 'w', encoding='utf-8').write(s)

p = 'java/com/mihwar/app/WheelService.java'
s = open(p, encoding='utf-8').read()
s = s.replace("""    void addBall() {
        final int size = (int) (64 * getResources().getDisplayMetrics().density);""",
"""    void rebuildBall() {
        if (ball != null) {
            try { wm.removeView(ball); } catch (Exception ignored) { }
            ball = null;
        }
        addBall();
    }

    void addBall() {
        android.content.SharedPreferences prefs = getSharedPreferences("mihwar", 0);
        int bsize = prefs.getInt("bsize", 1);
        int balpha = prefs.getInt("balpha", 2);
        int bside = prefs.getInt("bside", 0);
        int bheight = prefs.getInt("bheight", 1);
        final int size = (int) ((bsize == 0 ? 48 : bsize == 2 ? 80 : 64) * getResources().getDisplayMetrics().density);""")
s = s.replace("""        ballParams.x = getResources().getDisplayMetrics().widthPixels - size - 24;
        ballParams.y = getResources().getDisplayMetrics().heightPixels / 2;""",
"""        int screenW = getResources().getDisplayMetrics().widthPixels;
        int screenH = getResources().getDisplayMetrics().heightPixels;
        ballParams.x = bside == 0 ? screenW - size - 24 : 24;
        ballParams.y = bheight == 0 ? (int) (screenH * 0.18f) : bheight == 2 ? (int) (screenH * 0.72f) : screenH / 2;
        ball.setAlpha(balpha == 0 ? 0.6f : balpha == 1 ? 0.8f : 1f);""")
open(p, 'w', encoding='utf-8').write(s)
print("ball settings ok")
