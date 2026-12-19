import os

# ---- tiny crash log helper ----
open('java/com/mihwar/app/Log.java', 'w', encoding='utf-8').write('''package com.mihwar.app;

import android.content.Context;
import java.io.File;
import java.io.FileWriter;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.Locale;

/** Writes failures to a file so a broken screen can be diagnosed instead of showing nothing. */
final class Log {
    static void err(Context c, String where, Throwable t) {
        try {
            File f = new File(c.getExternalFilesDir(null), "mihwar-errors.log");
            FileWriter w = new FileWriter(f, true);
            String time = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss", Locale.US).format(new Date());
            w.write(time + "  " + where + "  " + t.getClass().getSimpleName() + ": " + t.getMessage() + "\\n");
            for (StackTraceElement e : t.getStackTrace()) w.write("    at " + e + "\\n");
            w.write("\\n");
            w.close();
        } catch (Exception ignored) { }
    }
}
''')

p = 'java/com/mihwar/app/WheelService.java'
s = open(p, encoding='utf-8').read()

# whole overlay build inside a guard: the ball must survive any failure
s = s.replace("""    void showOverlay() {
        if (overlay != null) return;""","""    void showOverlay() {
        if (overlay != null) return;
        try {
            buildOverlay();
        } catch (Throwable t) {
            Log.err(this, "showOverlay", t);
            try {
                if (overlay != null) { wm.removeView(overlay); overlay = null; }
            } catch (Exception ignored) { }
            if (ball != null) ball.setVisibility(View.VISIBLE);
            android.widget.Toast.makeText(this, "مش قادر يفتح العجلة: " + t.getClass().getSimpleName(), android.widget.Toast.LENGTH_LONG).show();
        }
    }

    void buildOverlay() {""")

# only hide the ball once the wheel window is really on screen
s = s.replace("""            wm.addView(root, lp);
            overlay = root;
            if (ball != null) ball.setVisibility(View.GONE);""","""            wm.addView(root, lp);
            overlay = root;
            root.post(new Runnable() {
                public void run() {
                    if (overlay != null && ball != null) ball.setVisibility(View.GONE);
                }
            });""")

# keep the ball if drawing fails after the window is up
s = s.replace("""    void hideOverlay() {""","""    void ballBack() {
        if (ball != null) ball.setVisibility(View.VISIBLE);
    }

    void hideOverlay() {""")

# never let the service die silently
s = s.replace("""    @Override
    public void onStartCommand(Intent intent, int flags, int startId) {""","""    @Override
    public void onStartCommand(Intent intent, int flags, int startId) {""")
s = s.replace("""        if (ball == null) addBall();
        return START_STICKY;""","""        try {
            if (ball == null) addBall();
        } catch (Throwable t) {
            Log.err(this, "onStartCommand", t);
        }
        return START_STICKY;""")
open(p, 'w', encoding='utf-8').write(s)
print("service guard ok")
