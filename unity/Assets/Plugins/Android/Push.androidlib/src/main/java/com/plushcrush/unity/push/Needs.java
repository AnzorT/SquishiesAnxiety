package com.plushcrush.unity.push;

import android.app.AlarmManager;
import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.app.PendingIntent;
import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.os.Build;
import android.util.Log;

import java.util.TimeZone;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

/**
 * The squad's needs as the phone's own notifications (2026-12-08; App/LocalReminders.cs, the plan: House/NeedsPlan.cs):
 * "Mittens is hungry!", "Mittens needs a bath", "Mittens is so sleepy" (functions/reminders.js NEEDS' words, emoji and
 * all), with no internet and with the app closed. As the app goes to the background schedule() arms an alarm for each
 * reminder of the plan: AlarmManager, inexact and allowed while the phone dozes (no exact-alarm permission, so Android
 * 12+ may hold one up to an hour past its time; before 12 an exact one needed no permission, and is used). NeedAlarm
 * shows it then on the "Squad needs" channel with the game's picture (Push.show); a tap opens the game. As the app comes
 * back, cancel() takes them all back and clears the needs' notifications on show. The plan and the squad are kept in
 * this class's preferences: NeedBoot arms the plan's future ones again after the phone restarts, and a later run's first
 * pause reads the squad back (state()). Everything from Unity is ASCII (NeedsPlan.Esc: the emoji and any other letter
 * as a backslash-u escape, undone by unesc() here). Unity calls on its main thread: the alarms are set on a thread of
 * this class's own.
 */
public final class Needs {
    public static final String CHANNEL = "needs";
    static final String PREFS = "squish_needs";
    static final String ACTION = "com.plushcrush.unity.push.NEED";
    /** Alarm slots, a PendingIntent each (request code BASE + slot): the plan's (at most 3) and needsoon's. */
    static final int SLOTS = 8, BASE = 7300;
    /** The needs' notification tags (the server's message kinds, NeedsPlan.Tag), cleared when the app comes back. */
    static final String[] TAGS = { "hungry", "smelly", "sleepy" };
    static final long DAY_MS = 86400000L;
    private static final ExecutorService WORK = Executors.newSingleThreadExecutor();

    private Needs() {}

    static SharedPreferences prefs(Context c) {
        return c.getSharedPreferences(PREFS, Context.MODE_PRIVATE);
    }

    /** The phone's day of a moment: days since 1970 in its time zone (NeedsPlan.Day the same way). */
    static long day(long ms) {
        return (ms + TimeZone.getDefault().getOffset(ms)) / DAY_MS;
    }

    static boolean isNeed(String kind) {
        for (String t : TAGS) if (t.equals(kind)) return true;
        return false;
    }

    /** The "Squad needs" channel (Android 8+; making it again changes nothing). */
    static void channel(Context context) {
        if (Build.VERSION.SDK_INT < 26) return;
        NotificationManager nm = context.getSystemService(NotificationManager.class);
        if (nm == null) return;
        NotificationChannel ch = new NotificationChannel(CHANNEL, "Squad needs", NotificationManager.IMPORTANCE_DEFAULT);
        ch.setDescription("When your squishies get hungry, smelly or sleepy");
        nm.createNotificationChannel(ch);
    }

    /**
     * Unity at a pause: "day \t shown", the phone's day the last of them was shown and how many were that day (the plan
     * counts them in its two a day); with `squad`, a line break and the squad kept at an earlier pause ("" for none).
     */
    public static String state(Context context, boolean squad) {
        SharedPreferences p = prefs(context);
        String head = p.getLong("day", 0) + "\t" + p.getInt("shown", 0);
        return squad ? head + "\n" + p.getString("squad", "") : head;
    }

    /**
     * Unity as the app goes to the background: the last plan's alarms taken back, this one's armed and kept (a line each,
     * "at \t tag \t title \t body \t test": NeedsPlan.Encode); `squad` kept when not "" (NeedsPlan.Write). What the alarms
     * check when they go off: at most `maxADay` shown a day, and only from `wakeFrom`:00 to `wakeTo`:59.
     */
    public static void schedule(Context context, final String plan, final String squad, final int maxADay, final int wakeFrom, final int wakeTo) {
        final Context app = context.getApplicationContext();
        WORK.execute(() -> {
            try {
                AlarmManager am = app.getSystemService(AlarmManager.class);
                if (am == null) return;
                cancelAlarms(app, am);
                SharedPreferences.Editor e = prefs(app).edit()
                    .putString("plan", plan == null ? "" : plan).putInt("max", maxADay).putInt("from", wakeFrom).putInt("to", wakeTo);
                if (squad != null && !squad.isEmpty()) e.putString("squad", squad);
                e.apply();
                arm(app, am, plan, 0);
            } catch (Exception ex) {
                Log.w("Needs", "schedule: " + ex);
            }
        });
    }

    /** Unity as the app comes back (and at its start): every alarm taken back, the needs' notifications on show cleared. */
    public static void cancel(Context context) {
        final Context app = context.getApplicationContext();
        WORK.execute(() -> {
            try {
                AlarmManager am = app.getSystemService(AlarmManager.class);
                if (am != null) cancelAlarms(app, am);
                prefs(app).edit().remove("plan").apply();
                NotificationManager nm = app.getSystemService(NotificationManager.class);
                if (nm != null) for (String t : TAGS) nm.cancel(t, 1);   // (Push.show's id)
            } catch (Exception ex) {
                Log.w("Needs", "cancel: " + ex);
            }
        });
    }

    /**
     * The account is deleted: the kept squad, plan and counts dropped (cancel() took the alarms back as the app opened).
     * Written before it returns: Unity ends the process right after (App/DevReset.cs Restart).
     */
    public static void forget(Context context) {
        prefs(context).edit().clear().commit();
    }

    /** The plan's alarms after `after` (ms; 0: all) armed, a slot each in its order. */
    static void arm(Context c, AlarmManager am, String plan, long after) {
        if (plan == null || plan.isEmpty()) return;
        String[] lines = plan.split("\n");
        for (int slot = 0; slot < lines.length && slot < SLOTS; slot++) {
            String[] f = lines[slot].split("\t", -1);
            if (f.length < 5) continue;
            long at;
            try { at = Long.parseLong(f[0]); } catch (NumberFormatException ex) { continue; }
            if (at <= after) continue;
            set(c, am, slot, at, unesc(f[1]), unesc(f[2]), unesc(f[3]), "1".equals(f[4]));
        }
    }

    static PendingIntent intent(Context c, int slot, String tag, String title, String body, boolean test, int flags) {
        Intent i = new Intent(c, NeedAlarm.class).setAction(ACTION);
        if (title != null) i.putExtra("slot", slot).putExtra("tag", tag).putExtra("title", title).putExtra("body", body).putExtra("test", test);
        return PendingIntent.getBroadcast(c, BASE + slot, i, flags | PendingIntent.FLAG_IMMUTABLE);
    }

    /** One alarm at `at` (ms since 1970): inexact while idle on Android 12+ (within an hour, no permission), exact before. */
    static void set(Context c, AlarmManager am, int slot, long at, String tag, String title, String body, boolean test) {
        PendingIntent pi = intent(c, slot, tag, title, body, test, PendingIntent.FLAG_UPDATE_CURRENT);
        if (Build.VERSION.SDK_INT < 31) {
            try { am.setExactAndAllowWhileIdle(AlarmManager.RTC_WAKEUP, at, pi); return; }
            catch (SecurityException ex) { /* (inexact below) */ }
        }
        am.setAndAllowWhileIdle(AlarmManager.RTC_WAKEUP, at, pi);
    }

    static void cancelAlarms(Context c, AlarmManager am) {
        for (int slot = 0; slot < SLOTS; slot++) {
            PendingIntent pi = intent(c, slot, null, null, null, false, PendingIntent.FLAG_NO_CREATE);
            if (pi != null) { am.cancel(pi); pi.cancel(); }
        }
    }

    /** NeedsPlan.Esc undone: each backslash-u escape (four hex digits) back to its character. */
    static String unesc(String s) {
        if (s == null || s.indexOf('\\') < 0) return s;
        StringBuilder b = new StringBuilder(s.length());
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            if (ch == '\\' && i + 5 < s.length() && s.charAt(i + 1) == 'u') {
                try { b.append((char) Integer.parseInt(s.substring(i + 2, i + 6), 16)); i += 5; continue; }
                catch (NumberFormatException ex) { /* (kept as it is) */ }
            }
            b.append(ch);
        }
        return b.toString();
    }
}
