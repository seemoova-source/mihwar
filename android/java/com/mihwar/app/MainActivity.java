package com.mihwar.app;

import android.Manifest;
import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.content.pm.PackageManager;
import android.graphics.Color;
import android.graphics.Typeface;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.provider.Settings;
import android.view.Gravity;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.LinearLayout;
import android.widget.TextView;

public class MainActivity extends Activity {

    @Override
    protected void onCreate(Bundle b) {
        super.onCreate(b);

        LinearLayout root = new LinearLayout(this);
        root.setOrientation(LinearLayout.VERTICAL);
        root.setBackgroundColor(0xFF0A0A0C);
        root.setGravity(Gravity.CENTER);
        int pad = dp(28);
        root.setPadding(pad, pad, pad, pad);

        TextView title = new TextView(this);
        title.setText("مِحور");
        title.setTextColor(0xFFF6E4B4);
        title.setTextSize(42);
        title.setTypeface(Typeface.create("sans-serif", Typeface.BOLD));
        title.setGravity(Gravity.CENTER);
        root.addView(title);

        TextView sub = new TextView(this);
        sub.setText("كورة عايمة على الشاشة، تدوس عليها تفتح عجلة برامجك.");
        sub.setTextColor(0xFFA89A83);
        sub.setTextSize(16);
        sub.setGravity(Gravity.CENTER);
        LinearLayout.LayoutParams sp = new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.WRAP_CONTENT, ViewGroup.LayoutParams.WRAP_CONTENT);
        sp.topMargin = dp(10);
        root.addView(sub, sp);

        final TextView status = new TextView(this);
        status.setTextColor(0xFFD9B46A);
        status.setTextSize(14);
        status.setGravity(Gravity.CENTER);
        LinearLayout.LayoutParams stp = new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.WRAP_CONTENT, ViewGroup.LayoutParams.WRAP_CONTENT);
        stp.topMargin = dp(22);
        root.addView(status, stp);

        Button grant = new Button(this);
        grant.setText("١) اسمح للكورة تظهر فوق التطبيقات");
        grant.setAllCaps(false);
        grant.setOnClickListener(new View.OnClickListener() {
            public void onClick(View v) {
                if (Build.VERSION.SDK_INT >= 23 && !Settings.canDrawOverlays(MainActivity.this)) {
                    Intent i = new Intent(Settings.ACTION_MANAGE_OVERLAY_PERMISSION,
                            Uri.parse("package:" + getPackageName()));
                    startActivity(i);
                } else {
                    status.setText("الإذن موجود");
                }
            }
        });
        LinearLayout.LayoutParams bp = new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MATCH_PARENT, ViewGroup.LayoutParams.WRAP_CONTENT);
        bp.topMargin = dp(26);
        root.addView(grant, bp);

        Button start = new Button(this);
        start.setText("٢) شغّل الكورة");
        start.setAllCaps(false);
        start.setOnClickListener(new View.OnClickListener() {
            public void onClick(View v) {
                if (Build.VERSION.SDK_INT >= 23 && !Settings.canDrawOverlays(MainActivity.this)) {
                    status.setText("لسه محتاج إذن الظهور فوق التطبيقات");
                    return;
                }
                Intent svc = new Intent(MainActivity.this, WheelService.class);
                if (Build.VERSION.SDK_INT >= 26) startForegroundService(svc); else startService(svc);
                status.setText("الكورة ظهرت — دوّر عليها على جنب الشاشة");
                moveTaskToBack(true);
            }
        });
        root.addView(start, bp);

        TextView hint = new TextView(this);
        hint.setText("اسحب الكورة لتحريكها · دوس عليها تفتح العجلة · دوس في نص العجلة تغيّر الشكل");
        hint.setTextColor(0xFF6E6455);
        hint.setTextSize(12);
        hint.setGravity(Gravity.CENTER);
        LinearLayout.LayoutParams hp = new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.WRAP_CONTENT, ViewGroup.LayoutParams.WRAP_CONTENT);
        hp.topMargin = dp(26);
        root.addView(hint, hp);

        setContentView(root);

        if (Build.VERSION.SDK_INT >= 33) {
            if (checkSelfPermission(Manifest.permission.POST_NOTIFICATIONS) != PackageManager.PERMISSION_GRANTED)
                requestPermissions(new String[]{Manifest.permission.POST_NOTIFICATIONS,
                        Manifest.permission.RECORD_AUDIO}, 7);
        }
    }

    @Override
    protected void onResume() {
        super.onResume();
    }

    int dp(int v) {
        return (int) (v * getResources().getDisplayMetrics().density);
    }
}
