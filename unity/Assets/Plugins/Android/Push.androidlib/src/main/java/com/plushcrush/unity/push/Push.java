package com.plushcrush.unity.push;

import android.app.Activity;
import android.app.Application;
import android.app.Notification;
import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.app.PendingIntent;
import android.content.Context;
import android.content.Intent;
import android.content.pm.PackageManager;
import android.graphics.BitmapFactory;
import android.os.Build;
import android.os.Bundle;

import com.google.firebase.messaging.FirebaseMessaging;

/**
 * The phone's Firebase Cloud Messaging token, for App/Reminders.cs (2026-11-29), and the notifications themselves.
 * Firebase starts with the app's process from res/values/squish_firebase.xml. The reminders (functions/reminders.js)
 * are data messages: SquishMessaging shows them with show(), the game's picture beside the text, and drops them while
 * the game is on screen. A message from the Firebase console (a notification message) is shown by the SDK itself while
 * the app is in the background (the icon, colour and channel in AndroidManifest.xml), and by show() while it's open.
 * Callback is an AndroidJavaProxy; its calls come on a Firebase thread. (2026-12-08) The squad's needs are the phone's
 * own notifications now (Needs: alarms, no server), shown by show() too, on their own "Squad needs" channel.
 */
public final class Push {
    public interface Callback {
        /** token: the token (or "" after forget); error: null, or why it failed. */
        void done(String token, String error);
    }

    public static final String CHANNEL = "reminders";

    /** Whether the game is on screen (set from its activity's resume / pause, once start() has run). */
    static volatile boolean foreground;
    private static boolean watching;

    private Push() {}

    /** From App/Reminders.cs at launch (the game is on screen): the channel, and follows the game's activity. */
    public static void start(Activity activity) {
        channel(activity);
        Needs.channel(activity);   // (2026-12-08: there from the start, so the phone's settings list it)
        foreground = true;
        if (watching) return;
        watching = true;
        activity.getApplication().registerActivityLifecycleCallbacks(new Application.ActivityLifecycleCallbacks() {
            @Override public void onActivityResumed(Activity a) { foreground = true; }
            @Override public void onActivityPaused(Activity a) { foreground = false; }
            @Override public void onActivityCreated(Activity a, Bundle b) {}
            @Override public void onActivityStarted(Activity a) {}
            @Override public void onActivityStopped(Activity a) {}
            @Override public void onActivitySaveInstanceState(Activity a, Bundle b) {}
            @Override public void onActivityDestroyed(Activity a) {}
        });
    }

    /** The "Reminders" channel (Android 8+; making it again changes nothing). */
    static void channel(Context context) {
        if (Build.VERSION.SDK_INT < 26) return;
        NotificationManager nm = context.getSystemService(NotificationManager.class);
        if (nm == null) return;
        NotificationChannel ch = new NotificationChannel(CHANNEL, "Reminders", NotificationManager.IMPORTANCE_DEFAULT);
        ch.setDescription("Your streaks, free chests and the Daily Spin");
        nm.createNotificationChannel(ch);
    }

    /**
     * Shows one notification: the small white icon (the cat, or the flame for a streak), the game's picture, the text;
     * a tap opens the game. `tag`: the same kind replaces the one already shown.
     */
    static void show(Context context, String tag, String title, String body, boolean flame) {
        show(context, CHANNEL, tag, title, body, flame);
    }

    /** The same on a channel of its own (2026-12-08: the squad's needs, Needs.CHANNEL, "Squad needs"). */
    static void show(Context context, String channelId, String tag, String title, String body, boolean flame) {
        NotificationManager nm = context.getSystemService(NotificationManager.class);
        if (nm == null) return;
        if (Needs.CHANNEL.equals(channelId)) Needs.channel(context); else { channel(context); channelId = CHANNEL; }
        Notification.Builder b = Build.VERSION.SDK_INT >= 26 ? new Notification.Builder(context, channelId) : new Notification.Builder(context);
        b.setSmallIcon(flame ? R.drawable.squish_notify_streak : R.drawable.squish_notify)
            .setLargeIcon(BitmapFactory.decodeResource(context.getResources(), R.drawable.squish_large))
            .setColor(context.getColor(R.color.squish_notify))
            .setContentTitle(title)
            .setAutoCancel(true);
        if (body != null && !body.isEmpty()) b.setContentText(body).setStyle(new Notification.BigTextStyle().bigText(body));
        Intent open = context.getPackageManager().getLaunchIntentForPackage(context.getPackageName());
        if (open != null) {
            open.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK | Intent.FLAG_ACTIVITY_RESET_TASK_IF_NEEDED);
            b.setContentIntent(PendingIntent.getActivity(context, 0, open, PendingIntent.FLAG_IMMUTABLE | PendingIntent.FLAG_UPDATE_CURRENT));
        }
        nm.notify(tag == null ? "news" : tag, 1, b.build());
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
