p = 'java/com/mihwar/app/Themes.java'
s = open(p, encoding='utf-8').read()

# BUG: Theme's constructor read THEME_RING/THEME_MOTION/THEME_SHAPE while the class was still
# initialising (those arrays are declared after ALL), so they were null -> NPE inside class init
# -> Themes.ALL blew up on first draw -> blank window. Set the fields in a static block instead.
s = s.replace("""        this.light = light;
        this.ring = Themes.THEME_RING[id % Themes.THEME_RING.length];
        this.motion = Themes.THEME_MOTION[id % Themes.THEME_MOTION.length];
        this.shape = Themes.THEME_SHAPE[id % Themes.THEME_SHAPE.length];""",
"""        this.light = light;""")

s = s.replace("""    static int shapeFor(Theme th) {
        return THEME_SHAPE[th.id % THEME_SHAPE.length];
    }""","""    static {
        // runs after the tables above exist
        for (Theme t : ALL) {
            t.ring = THEME_RING[t.id % THEME_RING.length];
            t.motion = THEME_MOTION[t.id % THEME_MOTION.length];
            t.shape = THEME_SHAPE[t.id % THEME_SHAPE.length];
        }
    }

    static int shapeFor(Theme th) {
        return THEME_SHAPE[th.id % THEME_SHAPE.length];
    }""")
open(p, 'w', encoding='utf-8').write(s)

# ---- make a draw failure visible instead of a blank window ----
p = 'java/com/mihwar/app/WheelView.java'
s = open(p, encoding='utf-8').read()
s = s.replace("""    @Override
    protected void onDraw(Canvas c) {
        float w = getWidth(), h = getHeight();""","""    String lastError = null;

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
        float w = getWidth(), h = getHeight();""")
s = s.replace("""        if (layer >= 0) c.restoreToCount(layer);
        if (autoClose""","""        if (layer >= 0) c.restoreToCount(layer);
        if (autoClose""")
s = s.replace("""        if (layer >= 0) c.restoreToCount(layer);
        // keep the frame loop running: rings spin, tiles breathe, background elements move
        postInvalidateOnAnimation();""","""        if (layer >= 0) c.restoreToCount(layer);""")
open(p, 'w', encoding='utf-8').write(s)
print("themes init + draw guard ok")
