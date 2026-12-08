package com.plushcrush.unity.push;

import com.google.firebase.messaging.FirebaseMessagingService;
import com.google.firebase.messaging.RemoteMessage;

import java.util.Map;

/**
 * Receives the messages (2026-11-29). The reminders (functions/reminders.js) are data only, { kind, title, body, icon },
 * and come here whether the app is open, in the background or closed: shown with Push.show, except while the game is on
 * screen (the player is already playing). A Firebase console message comes here only while the app is open, and is
 * shown then too. A new token needs nothing here: App/Reminders.cs saves the current one at each start.
 */
public class SquishMessaging extends FirebaseMessagingService {
    @Override
    public void onMessageReceived(RemoteMessage m) {
        Map<String, String> d = m.getData();
        RemoteMessage.Notification n = m.getNotification();
        if (n != null) {
            Push.show(this, "news", n.getTitle() != null ? n.getTitle() : "Squish Squad", n.getBody(), false);
            return;
        }
        String title = d.get("title");
        if (title == null || Push.foreground) return;
        // (a squad's need, from an older build's push.need: on the "Squad needs" channel, as the phone's own ones)
        String kind = d.get("kind");
        Push.show(this, Needs.isNeed(kind) ? Needs.CHANNEL : Push.CHANNEL, kind, title, d.get("body"), "streak".equals(d.get("icon")));
    }

    @Override
    public void onNewToken(String token) {}
}
