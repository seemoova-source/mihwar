import re, os
base = 'java/com/mihwar/app/'

# ---------- Rings: rotating ring phase ----------
p = base + 'Rings.java'
s = open(p, encoding='utf-8').read()
s = s.replace("""    static void ring(Canvas c, int kind, float cx, float cy, float R, Paint paint) {
        if (kind == DASHED) {
            Paint p = new Paint(paint);
            p.setStyle(Paint.Style.STROKE);
            p.setPathEffect(new DashPathEffect(new float[]{R * 0.10f, R * 0.055f}, 0));
            c.drawCircle(cx, cy, R, p);
            return;
        }
        Path path = new Path();
        int steps = 220;
        for (int i = 0; i <= steps; i++) {
            float t = (float) (i * 2 * Math.PI / steps) - (float) Math.PI;""",
"""    static void ring(Canvas c, int kind, float cx, float cy, float R, Paint paint, float phase) {
        if (kind == DASHED) {
            Paint p = new Paint(paint);
            p.setStyle(Paint.Style.STROKE);
            p.setPathEffect(new DashPathEffect(new float[]{R * 0.10f, R * 0.055f}, phase * R * 0.4f));
            c.drawCircle(cx, cy, R, p);
            return;
        }
        Path path = new Path();
        int steps = 220;
        for (int i = 0; i <= steps; i++) {
            float t = (float) (i * 2 * Math.PI / steps) - (float) Math.PI + phase;""")
open(p, 'w', encoding='utf-8').write(s)

# ---------- CanvasState fields ----------
p = base + 'WheelView.java'
s = open(p, encoding='utf-8').read()
s = s.replace("""    int hover = -1, count, shape;
    float iconScale = 1f;""","""    int hover = -1, count, shape;
    float iconScale = 1f;
    float turn = 0f;      // page/category transition offset, in degrees
    float spin = 0f;      // ring rotation phase, in radians""")

# continuous animation + turn/spin values
s = s.replace("""        s.t = (System.currentTimeMillis() - startedAt) / 1000f;""",
"""        s.t = (System.currentTimeMillis() - startedAt) / 1000f;
        long sinceTurn = System.currentTimeMillis() - turnStart;
        float k = Math.min(1f, sinceTurn / 280f);
        s.turn = (1f - k) * (1f - k) * 34f * turnDir;
        s.spin = s.t * 0.22f;""")
s = s.replace("""        if (items.isEmpty() && Store.loading) postInvalidateOnAnimation();""",
"""        // keep the frame loop running: rings spin, tiles breathe, background elements move
        postInvalidateOnAnimation();""")

# transition bookkeeping
s = s.replace("""    int shapeOverride = -1;      // -1 = follow the theme""","""    long turnStart = 0;
    int turnDir = 1;
    int shapeOverride = -1;      // -1 = follow the theme""")
s = s.replace("""    void refresh() {
        filtered.clear();""","""    void refresh() {
        turnStart = System.currentTimeMillis();
        filtered.clear();""")
s = s.replace("""    void showCategories() {
        level = 0;""","""    void showCategories() {
        turnStart = System.currentTimeMillis();
        turnDir = -1;
        level = 0;""")
s = s.replace("""    void turnPage(int delta) {
        int np = page + delta;""","""    void turnPage(int delta) {
        turnDir = delta;
        turnStart = System.currentTimeMillis();
        int np = page + delta;""")
open(p, 'w', encoding='utf-8').write(s)

# ---------- Themes: breathing tiles, turning items, spinning ring ----------
p = base + 'Themes.java'
s = open(p, encoding='utf-8').read()
s = s.replace("""            float tile = s.R * sizeFactor * (hov ? 1.45f : 1f) * s.iconScale;""",
"""            float breathe = 1f + 0.022f * (float) Math.sin(s.t * 2f + i * 0.7f);
            float tile = s.R * sizeFactor * (hov ? 1.45f : 1f) * s.iconScale * (hov ? 1f : breathe);""")
s = s.replace("""            float a = -90 + i * seg;
            float rr = radius * Rings.mult(th.ring, (float) Math.toRadians(a));""",
"""            float a = -90 + i * seg + s.turn;
            float rr = radius * Rings.mult(th.ring, (float) Math.toRadians(a));""")
s = s.replace("""        Rings.ring(c, th.ring, s.cx, s.cy, R * 1.10f, Painter.stroke(Painter.withAlpha(th.gold, 0.16f), 1.6f));""",
"""        Rings.ring(c, th.ring, s.cx, s.cy, R * 1.10f, Painter.stroke(Painter.withAlpha(th.gold, 0.16f), 1.6f), -s.spin * 0.6f);""")
s = s.replace("""        Rings.ring(c, th.ring, s.cx, s.cy, R * 0.96f, Painter.stroke(Painter.withAlpha(th.gold, 0.55f), 3f));""",
"""        Rings.ring(c, th.ring, s.cx, s.cy, R * 0.96f, Painter.stroke(Painter.withAlpha(th.gold, 0.55f), 3f), s.spin);""")
s = s.replace("""            float rr = R * 0.96f * Rings.mult(th.ring, (float) Math.toRadians(-90 + i * seg));""",
"""            float rr = R * 0.96f * Rings.mult(th.ring, (float) Math.toRadians(-90 + i * seg + s.turn));""")
s = s.replace("""            float a = -90 + i * seg + 3;
            float rr = R * 0.96f""","""            float a = -90 + i * seg + 3 + s.turn;
            float rr = R * 0.96f""")
open(p, 'w', encoding='utf-8').write(s)
print("android animation patch done")
