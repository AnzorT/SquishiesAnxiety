package com.plushcrush.unity.push;

import android.app.AlarmManager;
import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;

import java.util.Calendar;

/**
 * One of the squad's needs, its alarm gone off (2026-12-08; armed by Needs.schedule): shown on the "Squad needs"
 * channel, unless the game is on screen, it's night there (Android may hold an inexact alarm up to an hour, so one for
 * 21:30 can come at 22:20: it's armed again for 9 the next morning), or two have already been shown today. needsoon's
 * test one ("test") is shown whatever the hour and the count.
 */
public class NeedAlarm extends BroadcastReceiver {
    @Override
    public void onReceive(Context context, Intent intent) {
        if (intent == null || !Needs.ACTION.equals(intent.getAction())) return;
        String title = intent.getStringExtra("title");
        if (title == null || Push.foreground) return;   // (the game on screen: the player's already with the squad)
        String tag = intent.getStringExtra("tag"), body = intent.getStringExtra("body");
        if (!intent.getBooleanExtra("test", false)) {
            SharedPreferences p = Needs.prefs(context);
            int from = p.getInt("from", 9), to = p.getInt("to", 21);
            Calendar now = Calendar.getInstance();
            int hour = now.get(Calendar.HOUR_OF_DAY);
            if (hour < from || hour > to) {
                // (night: at `from` o'clock, this morning's or the next)
                Calendar at = (Calendar) now.clone();
                if (hour > to) at.add(Calendar.DAY_OF_YEAR, 1);
                at.set(Calendar.HOUR_OF_DAY, from);
                at.set(Calendar.MINUTE, 0);
                at.set(Calendar.SECOND, 0);
                at.set(Calendar.MILLISECOND, 0);
                AlarmManager am = context.getSystemService(AlarmManager.class);
                if (am != null) Needs.set(context, am, intent.getIntExtra("slot", 0), at.getTimeInMillis(), tag, title, body, false);
                return;
            }
            long day = Needs.day(System.currentTimeMillis());
            int shown = p.getLong("day", 0) == day ? p.getInt("shown", 0) : 0;
            if (shown >= p.getInt("max", 2)) return;   // (today's have gone out)
            p.edit().putLong("day", day).putInt("shown", shown + 1).apply();
        }
        Push.show(context, Needs.CHANNEL, tag, title, body, false);
    }
}
