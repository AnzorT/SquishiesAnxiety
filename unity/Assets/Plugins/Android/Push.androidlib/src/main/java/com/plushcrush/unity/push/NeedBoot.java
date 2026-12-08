package com.plushcrush.unity.push;

import android.app.AlarmManager;
import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;

/**
 * The phone restarted (2026-12-08): a restart drops every alarm, so the squad's needs still to come (the plan Needs kept
 * when the app was last left, if it hasn't been opened since) are armed again. Ones whose time passed while the phone
 * was off are left out.
 */
public class NeedBoot extends BroadcastReceiver {
    @Override
    public void onReceive(Context context, Intent intent) {
        if (intent == null || !Intent.ACTION_BOOT_COMPLETED.equals(intent.getAction())) return;
        String plan = Needs.prefs(context).getString("plan", "");
        if (plan == null || plan.isEmpty()) return;
        AlarmManager am = context.getSystemService(AlarmManager.class);
        if (am != null) Needs.arm(context, am, plan, System.currentTimeMillis());
    }
}
