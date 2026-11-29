package com.plushcrush.unity.push;

import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.content.Context;
import android.content.pm.PackageManager;
import android.os.Build;

import com.google.firebase.messaging.FirebaseMessaging;

/**
 * The phone's Firebase Cloud Messaging token, for App/Reminders.cs (2026-11-29). Firebase itself starts with the app's
 * process from res/values/squish_firebase.xml; notifications that arrive while the app is in the background are shown
 * by the SDK (the icon, colour and channel are in AndroidManifest.xml). Callback is an AndroidJavaProxy; its calls come
 * on a Firebase thread.
 */
public final class Push {
    public interface Callback {
        /** token: the token (or "" after forget); error: null, or why it failed. */
        void done(String token, String error);
    }

    public static final String CHANNEL = "reminders";

    private Push() {}

    /** The "Reminders" channel the server's messages name (Android 8+; making it again changes nothing). */
    public static void start(Context context) {
        if (Build.VERSION.SDK_INT < 26) return;
        NotificationManager nm = context.getSystemService(NotificationManager.class);
        if (nm == null) return;
        NotificationChannel ch = new NotificationChannel(CHANNEL, "Reminders", NotificationManager.IMPORTANCE_DEFAULT);
        ch.setDescription("Your daily streak, before it ends at midnight");
        nm.createNotificationChannel(ch);
    }

    /** Whether Android 13+ still has to ask the player before showing notifications. */
    public static boolean needsAsk(Context context) {
        return Build.VERSION.SDK_INT >= 33
            && context.checkSelfPermission("android.permission.POST_NOTIFICATIONS") != PackageManager.PERMISSION_GRANTED;
    }

    /** The current token (made on first use). */
    public static void token(Callback cb) {
        try {
            FirebaseMessaging.getInstance().getToken().addOnCompleteListener(t -> {
                if (t.isSuccessful() && t.getResult() != null) cb.done(t.getResult(), null);
                else cb.done(null, t.getException() != null ? String.valueOf(t.getException().getMessage()) : "no token");
            });
        } catch (Exception e) {
            cb.done(null, String.valueOf(e.getMessage()));
        }
    }

    /** Deletes the token (signed out): the server's next send to it fails and drops it; the next token() is new. */
    public static void forget(Callback cb) {
        try {
            FirebaseMessaging.getInstance().deleteToken().addOnCompleteListener(t ->
                cb.done("", t.isSuccessful() ? null : t.getException() != null ? String.valueOf(t.getException().getMessage()) : "failed"));
        } catch (Exception e) {
            cb.done(null, String.valueOf(e.getMessage()));
        }
    }
}
