package com.mihwar.app;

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
            w.write(time + "  " + where + "  " + t.getClass().getSimpleName() + ": " + t.getMessage() + "\n");
            for (StackTraceElement e : t.getStackTrace()) w.write("    at " + e + "\n");
            w.write("\n");
            w.close();
        } catch (Exception ignored) { }
    }
}
