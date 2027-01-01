package com.plushcrush.unity.games;

import android.app.Activity;

import com.google.android.gms.games.GamesSignInClient;
import com.google.android.gms.games.PlayGames;
import com.google.android.gms.games.PlayGamesSdk;

/**
 * The phone's Google Play Games account, for the Unity app (App/PlayGames.cs implements Callback with AndroidJavaProxy).
 * Google signs a player in by itself as the game opens; `code` gives a one-time code for it, which Firebase turns into the
 * player's own account (Backend/FirebaseAuth SignInWithPlayGames). Nothing else of theirs is asked for: no email, no name.
 */
public final class PlayGamesSignIn {
    /** One answer: `code` (null: not signed in to Google Play Games), or `error`. */
    public interface Callback {
        void done(String code, String error);
    }

    private static boolean started;

    private PlayGamesSignIn() { }

    /** Whether both ids are in res/values/ids.xml. */
    public static boolean ready(Activity activity) {
        return !activity.getString(R.string.play_games_project_id).isEmpty() && !activity.getString(R.string.play_games_web_client_id).isEmpty();
    }

    /** `ask`: the player tapped for it, so Google's own window may come up; else only if they're signed in already. */
    public static void code(Activity activity, boolean ask, Callback cb) {
        activity.runOnUiThread(() -> {
            try {
                if (!started) {
                    PlayGamesSdk.initialize(activity.getApplicationContext());
                    started = true;
                }
                GamesSignInClient client = PlayGames.getGamesSignInClient(activity);
                client.isAuthenticated().addOnCompleteListener(is -> {
                    if (is.isSuccessful() && is.getResult().isAuthenticated()) give(activity, client, cb);
                    else if (!ask) cb.done(null, null);
                    else client.signIn().addOnCompleteListener(in -> {
                        if (in.isSuccessful() && in.getResult().isAuthenticated()) give(activity, client, cb);
                        else cb.done(null, in.isSuccessful() ? null : message(in.getException()));
                    });
                });
            } catch (Exception e) {
                cb.done(null, message(e));
            }
        });
    }

    private static void give(Activity activity, GamesSignInClient client, Callback cb) {
        client.requestServerSideAccess(activity.getString(R.string.play_games_web_client_id), false).addOnCompleteListener(got -> {
            if (got.isSuccessful()) cb.done(got.getResult(), null);
            else cb.done(null, message(got.getException()));
        });
    }

    private static String message(Exception e) {
        return e == null || e.getMessage() == null ? "failed" : e.getMessage();
    }
}
