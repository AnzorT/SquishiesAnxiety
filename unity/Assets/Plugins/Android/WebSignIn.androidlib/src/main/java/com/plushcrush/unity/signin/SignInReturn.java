package com.plushcrush.unity.signin;

import android.app.Activity;
import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;

/**
 * Sign-in in the browser (App/WebSignIn.cs): open() shows the page over the game, as a Custom Tab where the browser has
 * them (the extras below, no library needed), else in the browser. The page ends on com.plushcrush.unity://auth?…, which
 * starts this activity: it draws nothing, keeps that address for the game (take()) and brings the game back to the front,
 * closing the tab over it. If the game was closed meanwhile this starts it, and it finds the address waiting.
 */
public class SignInReturn extends Activity {
    private static String returned;

    /** The address the browser came back with, once (null: none). */
    public static synchronized String take() {
        String r = returned;
        returned = null;
        return r;
    }

    private static synchronized void keep(Intent intent) {
        Uri u = intent == null ? null : intent.getData();
        if (u != null) returned = u.toString();
    }

    /** False: no browser on this phone. */
    public static boolean open(Activity activity, String url) {
        synchronized (SignInReturn.class) {
            returned = null;
        }
        Intent i = new Intent(Intent.ACTION_VIEW, Uri.parse(url));
        Bundle extras = new Bundle();
        extras.putBinder("android.support.customtabs.extra.SESSION", null);   // (what makes it a Custom Tab)
        i.putExtras(extras);
        i.putExtra("android.support.customtabs.extra.TOOLBAR_COLOR", 0xFF6B4426);
        try {
            activity.startActivity(i);
            return true;
        } catch (RuntimeException e) {
            return false;
        }
    }

    @Override
    protected void onCreate(Bundle state) {
        super.onCreate(state);
        keep(getIntent());
        Intent game = getPackageManager().getLaunchIntentForPackage(getPackageName());
        if (game != null) {
            game.addFlags(Intent.FLAG_ACTIVITY_CLEAR_TOP | Intent.FLAG_ACTIVITY_SINGLE_TOP);
            startActivity(game);
        }
        finish();
    }
}
