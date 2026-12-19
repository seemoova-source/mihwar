package com.mihwar.app;

import android.content.Context;
import android.hardware.camera2.CameraManager;
import android.media.AudioManager;

final class Audio {
    static void up(Context c) {
        try {
            AudioManager am = (AudioManager) c.getSystemService(Context.AUDIO_SERVICE);
            if (am != null) am.adjustStreamVolume(AudioManager.STREAM_MUSIC, AudioManager.ADJUST_RAISE, AudioManager.FLAG_SHOW_UI);
        } catch (Exception ignored) { }
    }

    static boolean torchOn;

    static void torch(Context c) {
        try {
            CameraManager cm = (CameraManager) c.getSystemService(Context.CAMERA_SERVICE);
            String id = cm.getCameraIdList()[0];
            torchOn = !torchOn;
            cm.setTorchMode(id, torchOn);
        } catch (Exception ignored) { }
    }
}
