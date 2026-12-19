package com.mihwar.app;

import android.app.Notification;
import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.app.Service;
import android.content.Context;
import android.content.Intent;
import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.PixelFormat;
import android.graphics.Typeface;
import android.os.Build;
import android.os.IBinder;
import android.view.Gravity;
import android.view.MotionEvent;
import android.view.View;
import android.view.WindowManager;
import android.widget.EditText;
import android.widget.FrameLayout;
import android.text.Editable;
import android.text.TextWatcher;
import android.graphics.Color;

/** Floating ball + full screen wheel overlay. */
public class WheelService extends Service {

    static WheelService inst;

    static final String CHANNEL = "mihwar";
    WindowManager wm;
    View ball;
    View overlay;
    View dimLayer;
    WindowManager.LayoutParams ballParams;

    @Override
    public void onCreate() {
        super.onCreate();
        inst = this;
        wm = (WindowManager) getSystemService(Context.WINDOW_SERVICE);
        startForeground(1, notification());
        Store.init(this);      // read the app list once, in the background, at start-up
    }

    Notification notification() {
        NotificationManager nm = (NotificationManager) getSystemService(Context.NOTIFICATION_SERVICE);
        if (Build.VERSION.SDK_INT >= 26) {
            NotificationChannel ch = new NotificationChannel(CHANNEL, "مِحور", NotificationManager.IMPORTANCE_MIN);
            ch.setShowBadge(false);
            nm.createNotificationChannel(ch);
        }
        Notification.Builder b = Build.VERSION.SDK_INT >= 26 ? new Notification.Builder(this, CHANNEL) : new Notification.Builder(this);
        return b.setContentTitle("مِحور شغّال")
                .setContentText("الكورة العايمة موجودة على الشاشة")
                .setSmallIcon(android.R.drawable.ic_menu_compass)
                .setOngoing(true)
                .build();
    }

    @Override
    public int onStartCommand(Intent intent, int flags, int startId) {
        try {
            if (ball == null) addBall();
        } catch (Throwable t) {
            Log.err(this, "onStartCommand", t);
        }
        return START_STICKY;
    }

    void rebuildBall() {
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
        final int size = (int) ((bsize == 0 ? 48 : bsize == 2 ? 80 : 64) * getResources().getDisplayMetrics().density);
        ball = new View(this) {
            @Override
            protected void onDraw(Canvas c) {
                float cx = getWidth() / 2f, cy = getHeight() / 2f, r = Math.min(cx, cy) - 3;
                Paint glow = Painter.fill(0x33D9B46A);
                c.drawCircle(cx, cy, r + 3, glow);
                c.drawCircle(cx, cy, r, Painter.fill(0xE60B0A0E));
                c.drawCircle(cx, cy, r, Painter.stroke(0xFFD9B46A, 2.5f));
                Paint t = Painter.text(0xFFF6E4B4, r * 0.95f, true);
                t.setTypeface(Typeface.create("sans-serif", Typeface.BOLD));
                c.drawText("م", cx, cy + r * 0.34f, t);
            }
        };

        int type = Build.VERSION.SDK_INT >= 26
                ? WindowManager.LayoutParams.TYPE_APPLICATION_OVERLAY
                : WindowManager.LayoutParams.TYPE_PHONE;
        ballParams = new WindowManager.LayoutParams(size, size, type,
                WindowManager.LayoutParams.FLAG_NOT_FOCUSABLE | WindowManager.LayoutParams.FLAG_LAYOUT_NO_LIMITS,
                PixelFormat.TRANSLUCENT);
        ballParams.gravity = Gravity.TOP | Gravity.START;
        int screenW = getResources().getDisplayMetrics().widthPixels;
        int screenH = getResources().getDisplayMetrics().heightPixels;
        ballParams.x = bside == 0 ? screenW - size - 24 : 24;
        ballParams.y = bheight == 0 ? (int) (screenH * 0.18f) : bheight == 2 ? (int) (screenH * 0.72f) : screenH / 2;
        ball.setAlpha(balpha == 0 ? 0.6f : balpha == 1 ? 0.8f : 1f);

        ball.setOnTouchListener(new View.OnTouchListener() {
            float downX, downY;
            int startX, startY;
            boolean moved;

            @Override
            public boolean onTouch(View v, MotionEvent e) {
                switch (e.getActionMasked()) {
                    case MotionEvent.ACTION_DOWN:
                        downX = e.getRawX();
                        downY = e.getRawY();
                        startX = ballParams.x;
                        startY = ballParams.y;
                        moved = false;
                        return true;
                    case MotionEvent.ACTION_MOVE:
                        float dx = e.getRawX() - downX, dy = e.getRawY() - downY;
                        if (Math.abs(dx) > 12 || Math.abs(dy) > 12) moved = true;
                        ballParams.x = startX + (int) dx;
                        ballParams.y = startY + (int) dy;
                        try { wm.updateViewLayout(ball, ballParams); } catch (Exception ignored) { }
                        return true;
                    case MotionEvent.ACTION_UP:
                        if (!moved) showOverlay();
                        return true;
                }
                return false;
            }
        });

        try {
            wm.addView(ball, ballParams);
        } catch (Exception ignored) { }
    }

    void showOverlay() {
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

    void buildOverlay() {
        final FrameLayout root = new FrameLayout(this);
        root.setBackgroundColor(0x00000000);

        final WheelView wheel = new WheelView(this);
        wheel.onClose = new Runnable() {
            public void run() { hideOverlay(); }
        };
        root.addView(wheel, new FrameLayout.LayoutParams(
                FrameLayout.LayoutParams.MATCH_PARENT, FrameLayout.LayoutParams.MATCH_PARENT));

        boolean showSearch = getSharedPreferences("mihwar", 0).getBoolean("search", true);
        final EditText search = new EditText(this);
        search.setHint("ابحث عن برنامج…");
        search.setHintTextColor(0xFF8A7F6B);
        search.setTextColor(0xFFF3EADA);
        search.setTextSize(16);
        search.setSingleLine(true);
        search.setBackgroundColor(0x33000000);
        int pad = (int) (14 * getResources().getDisplayMetrics().density);
        search.setPadding(pad, pad / 2, pad, pad / 2);
        FrameLayout.LayoutParams slp = new FrameLayout.LayoutParams(
                FrameLayout.LayoutParams.MATCH_PARENT, FrameLayout.LayoutParams.WRAP_CONTENT);
        slp.gravity = Gravity.BOTTOM;
        slp.setMargins(pad, 0, pad, (int) (34 * getResources().getDisplayMetrics().density));
        if (showSearch) root.addView(search, slp);

        if (showSearch) {
            final android.widget.TextView mic = new android.widget.TextView(this);
            mic.setText("🎤");
            mic.setTextSize(20);
            mic.setGravity(Gravity.CENTER);
            FrameLayout.LayoutParams mlp = new FrameLayout.LayoutParams(
                    (int) (56 * getResources().getDisplayMetrics().density),
                    (int) (48 * getResources().getDisplayMetrics().density));
            mlp.gravity = Gravity.BOTTOM | Gravity.START;
            mlp.setMargins(pad, 0, 0, (int) (34 * getResources().getDisplayMetrics().density));
            root.addView(mic, mlp);
            mic.setOnClickListener(new View.OnClickListener() {
                public void onClick(View v) {
                    listen(search);
                }
            });
        }
        search.addTextChangedListener(new TextWatcher() {
            public void beforeTextChanged(CharSequence c, int a, int b, int d) { }
            public void onTextChanged(CharSequence c, int a, int b, int d) { wheel.setFilter(c.toString()); }
            public void afterTextChanged(Editable e) { }
        });

        if (showSearch) wheel.load();

        int type = Build.VERSION.SDK_INT >= 26
                ? WindowManager.LayoutParams.TYPE_APPLICATION_OVERLAY
                : WindowManager.LayoutParams.TYPE_PHONE;
        // no dim layer at all: the wheel floats straight over the app behind it
        // wheel window: a band in the middle of the screen only. Touches above/below it
        // are NOT_MODAL, so they go straight to the app underneath instead of being eaten.
        int minSide = Math.min(getResources().getDisplayMetrics().widthPixels,
                getResources().getDisplayMetrics().heightPixels);
        WindowManager.LayoutParams lp = new WindowManager.LayoutParams(
                WindowManager.LayoutParams.MATCH_PARENT, (int) (minSide * 1.35f), type,
                WindowManager.LayoutParams.FLAG_LAYOUT_IN_SCREEN
                        | WindowManager.LayoutParams.FLAG_NOT_TOUCH_MODAL,
                PixelFormat.TRANSLUCENT);
        lp.softInputMode = WindowManager.LayoutParams.SOFT_INPUT_ADJUST_PAN;
        lp.gravity = Gravity.CENTER_VERTICAL;

        try {
            wm.addView(root, lp);
            overlay = root;
            root.post(new Runnable() {
                public void run() {
                    if (overlay != null && ball != null) ball.setVisibility(View.GONE);
                }
            });
        } catch (Exception ignored) { }
    }

    void applyBall(boolean on) {
        if (ball != null) ball.setVisibility(on ? View.VISIBLE : View.GONE);
    }

    android.speech.SpeechRecognizer recognizer;

    void listen(final EditText search) {
        if (checkSelfPermission(android.Manifest.permission.RECORD_AUDIO) != android.content.pm.PackageManager.PERMISSION_GRANTED) {
            android.widget.Toast.makeText(this, "البحث بالصوت محتاج إذن المايك — افتح التطبيق ووافق عليه", android.widget.Toast.LENGTH_LONG).show();
            return;
        }
        try {
            if (recognizer != null) { recognizer.destroy(); recognizer = null; }
            recognizer = android.speech.SpeechRecognizer.createSpeechRecognizer(this);
            recognizer.setRecognitionListener(new android.speech.RecognitionListener() {
                public void onReadyForSpeech(android.os.Bundle b) { }
                public void onBeginningOfSpeech() { }
                public void onRmsChanged(float v) { }
                public void onBufferReceived(byte[] b) { }
                public void onEndOfSpeech() { }
                public void onError(int e) { }
                public void onEvent(int t, android.os.Bundle b) { }
                public void onPartialResults(android.os.Bundle b) { }
                public void onResults(android.os.Bundle b) {
                    java.util.ArrayList<String> r = b.getStringArrayList(android.speech.SpeechRecognizer.RESULTS_RECOGNITION);
                    if (r != null && !r.isEmpty()) {
                        final String text = r.get(0);
                        search.post(new Runnable() {
                            public void run() { search.setText(text); }
                        });
                    }
                }
            });
            Intent ri = new Intent(android.speech.RecognizerIntent.ACTION_RECOGNIZE_SPEECH);
            ri.putExtra(android.speech.RecognizerIntent.EXTRA_LANGUAGE_MODEL,
                    android.speech.RecognizerIntent.LANGUAGE_MODEL_FREE_FORM);
            ri.putExtra(android.speech.RecognizerIntent.EXTRA_LANGUAGE, "ar-EG");
            recognizer.startListening(ri);
        } catch (Exception ignored) { }
    }

    void ballBack() {
        if (ball != null) ball.setVisibility(View.VISIBLE);
    }

    void hideOverlay() {
        if (overlay == null) return;
        try { wm.removeView(overlay); } catch (Exception ignored) { }
        try { if (dimLayer != null) wm.removeView(dimLayer); } catch (Exception ignored) { }
        dimLayer = null;
        overlay = null;
        if (ball != null) ball.setVisibility(View.VISIBLE);
    }

    @Override
    public void onDestroy() {
        hideOverlay();
        if (ball != null) {
            try { wm.removeView(ball); } catch (Exception ignored) { }
            ball = null;
        }
        super.onDestroy();
    }

    @Override
    public IBinder onBind(Intent intent) { return null; }
}
