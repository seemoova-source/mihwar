package com.mihwar.app;

import android.content.Context;
import android.content.Intent;
import android.content.pm.ApplicationInfo;
import android.content.pm.PackageManager;
import android.content.pm.ResolveInfo;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.Typeface;
import android.graphics.drawable.Drawable;
import android.os.Build;
import android.provider.Settings;

import java.io.BufferedReader;
import java.io.File;
import java.io.FileOutputStream;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Comparator;
import java.util.List;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

/**
 * Everything about "which apps exist" happens here, off the UI thread.
 * Disk cache first (instant open), refresh in the background, icons loaded lazily.
 */
final class Store {

    static final List<Item> items = new ArrayList<>();
    static volatile boolean loading = false;
    static volatile boolean firstRun = true;
    static volatile int done = 0;
    static volatile int total = 0;
    static Runnable onUpdate;

    static Context app;
    static final ExecutorService pool = Executors.newFixedThreadPool(2);
    static final Object lock = new Object();

    static void init(Context c) {
        if (app != null) return;
        app = c.getApplicationContext();
        pool.submit(new Runnable() {
            public void run() {
                readCache();
                if (!items.isEmpty()) firstRun = false;
                notifyUi();
                refresh();
            }
        });
    }

    static File cacheFile() { return new File(app.getFilesDir(), "apps.tsv"); }
    static File iconDir() {
        File d = new File(app.getCacheDir(), "icons");
        if (!d.exists()) d.mkdirs();
        return d;
    }

    static void notifyUi() {
        Runnable r = onUpdate;
        if (r != null) {
            android.os.Handler h = new android.os.Handler(android.os.Looper.getMainLooper());
            h.post(r);
        }
    }

    // ---------------- cache ----------------

    static void readCache() {
        File f = cacheFile();
        if (!f.exists()) return;
        List<Item> loaded = new ArrayList<>();
        try {
            BufferedReader r = new BufferedReader(new InputStreamReader(new java.io.FileInputStream(f), "UTF-8"));
            String line;
            while ((line = r.readLine()) != null) {
                String[] p = line.split("\t");
                if (p.length < 4) continue;
                Item it = new Item();
                it.packageName = p[0];
                it.activityName = p[1];
                it.label = p[2];
                it.cat = p[3];
                loaded.add(it);
            }
            r.close();
        } catch (Exception ignored) { }
        if (!loaded.isEmpty()) {
            synchronized (lock) {
                items.clear();
                items.addAll(systemItems());
                items.addAll(loaded);
            }
        }
    }

    static void writeCache(List<Item> apps) {
        try {
            FileOutputStream fos = new FileOutputStream(cacheFile());
            OutputStreamWriter w = new OutputStreamWriter(fos, "UTF-8");
            for (Item it : apps) {
                w.write(it.packageName + "\t" + it.activityName + "\t" + it.label.replace("\t", " ") + "\t" + it.cat + "\n");
            }
            w.close();
            fos.close();
        } catch (Exception ignored) { }
    }

    // ---------------- refresh ----------------

    static void refresh() {
        loading = true;
        done = 0;
        total = 0;
        notifyUi();
        List<Item> apps = new ArrayList<>();
        try {
            PackageManager pm = app.getPackageManager();
            Intent main = new Intent(Intent.ACTION_MAIN, null);
            main.addCategory(Intent.CATEGORY_LAUNCHER);
            List<ResolveInfo> list = pm.queryIntentActivities(main, 0);
            Collections.sort(list, new Comparator<ResolveInfo>() {
                public int compare(ResolveInfo a, ResolveInfo b) {
                    PackageManager p = app.getPackageManager();
                    return a.loadLabel(p).toString().compareToIgnoreCase(b.loadLabel(p).toString());
                }
            });
            total = list.size();
            notifyUi();
            for (ResolveInfo ri : list) {
                if (ri.activityInfo == null) continue;
                String pkg = ri.activityInfo.packageName;
                if (pkg.equals(app.getPackageName())) continue;
                Item it = new Item();
                it.label = ri.loadLabel(pm).toString();
                it.packageName = pkg;
                it.activityName = ri.activityInfo.name;
                it.cat = categoryOf(pm, pkg);
                apps.add(it);
                done++;
                if (done % 25 == 0) notifyUi();
            }
        } catch (Exception ignored) { }
        writeCache(apps);

        synchronized (lock) {
            items.clear();
            items.addAll(systemItems());
            items.addAll(apps);
        }
        loading = false;
        firstRun = false;
        notifyUi();
    }

    static String categoryOf(PackageManager pm, String pkg) {
        if (Build.VERSION.SDK_INT < 26) return "أخرى";
        try {
            ApplicationInfo ai = pm.getApplicationInfo(pkg, 0);
            switch (ai.category) {
                case ApplicationInfo.CATEGORY_GAME: return "ألعاب";
                case ApplicationInfo.CATEGORY_AUDIO: return "صوتيات";
                case ApplicationInfo.CATEGORY_VIDEO: return "فيديو";
                case ApplicationInfo.CATEGORY_IMAGE: return "تصوير";
                case ApplicationInfo.CATEGORY_SOCIAL: return "تواصل";
                case ApplicationInfo.CATEGORY_NEWS: return "أخبار";
                case ApplicationInfo.CATEGORY_MAPS: return "خرائط";
                case ApplicationInfo.CATEGORY_PRODUCTIVITY: return "إنتاجية";
                case ApplicationInfo.CATEGORY_ACCESSIBILITY: return "وصول";
                default: return "أخرى";
            }
        } catch (Exception e) {
            return "أخرى";
        }
    }

    static List<Item> systemItems() {
        List<Item> out = new ArrayList<>();
        out.add(Item.system("واي فاي", R.drawable.ic_wifi, new Runnable() {
            public void run() { open(Settings.ACTION_WIFI_SETTINGS); }
        }));
        out.add(Item.system("بلوتوث", R.drawable.ic_bt, new Runnable() {
            public void run() { open(Settings.ACTION_BLUETOOTH_SETTINGS); }
        }));
        out.add(Item.system("الصوت", R.drawable.ic_vol, new Runnable() {
            public void run() { Audio.up(app); }
        }));
        out.add(Item.system("كشاف", R.drawable.ic_torch, new Runnable() {
            public void run() { Audio.torch(app); }
        }));
        out.add(Item.system("إعدادات", R.drawable.ic_settings, new Runnable() {
            public void run() { open(Settings.ACTION_SETTINGS); }
        }));
        return out;
    }

    static void open(String action) {
        try {
            Intent i = new Intent(action);
            i.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
            app.startActivity(i);
        } catch (Exception ignored) { }
    }

    // ---------------- icons, only when a ring shows them ----------------

    static File iconFile(String pkg) {
        return new File(iconDir(), pkg.replaceAll("[^a-zA-Z0-9._-]", "_") + ".png");
    }

    static Bitmap icon(final Item it) {
        if (it.icon != null) return it.icon;
        if (it.packageName == null) return null;
        if (it.iconTried) return null;
        it.iconTried = true;
        if (it.system) return null;
        pool.submit(new Runnable() {
            public void run() {
                Bitmap b = null;
                try {
                    File f = iconFile(it.packageName);
                    if (f.exists()) {
                        b = BitmapFactory.decodeFile(f.getAbsolutePath());
                    }
                    if (b == null) {
                        Drawable d = app.getPackageManager().getApplicationIcon(it.packageName);
                        int size = 96;
                        b = Bitmap.createBitmap(size, size, Bitmap.Config.ARGB_8888);
                        Canvas c = new Canvas(b);
                        d.setBounds(0, 0, size, size);
                        d.draw(c);
                        try {
                            FileOutputStream o = new FileOutputStream(f);
                            b.compress(Bitmap.CompressFormat.PNG, 90, o);
                            o.close();
                        } catch (Exception ignored) { }
                    }
                } catch (Exception ignored) { }
                it.icon = b;
                notifyUi();
            }
        });
        return null;
    }

    static Bitmap letterIcon(String name, int color) {
        int size = 96;
        Bitmap b = Bitmap.createBitmap(size, size, Bitmap.Config.ARGB_8888);
        Canvas c = new Canvas(b);
        Paint ring = new Paint(Paint.ANTI_ALIAS_FLAG);
        ring.setStyle(Paint.Style.STROKE);
        ring.setStrokeWidth(5);
        ring.setColor(color);
        c.drawCircle(size / 2f, size / 2f, size * 0.42f, ring);
        Paint t = new Paint(Paint.ANTI_ALIAS_FLAG);
        t.setColor(color);
        t.setTextSize(size * 0.46f);
        t.setTextAlign(Paint.Align.CENTER);
        t.setTypeface(Typeface.create("sans-serif", Typeface.BOLD));
        c.drawText(name.substring(0, 1), size / 2f, size / 2f + size * 0.16f, t);
        return b;
    }
}
