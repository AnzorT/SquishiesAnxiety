package com.plushcrush.unity.ads;

import android.app.Activity;

import com.google.android.ump.ConsentDebugSettings;
import com.google.android.ump.ConsentForm;
import com.google.android.ump.ConsentInformation;
import com.google.android.ump.ConsentRequestParameters;
import com.google.android.ump.UserMessagingPlatform;

/**
 * The ad permission popup (2026-12-28): Google's User Messaging Platform, whose message is written in AdMob (Privacy &
 * messaging). ask() finds out, once a launch, whether this player has to be asked (Europe, the UK, Switzerland, some US
 * states) and loads the popup if so; show() puts it up, when the game says it's a good moment (App/Ads.cs: the menu,
 * nothing over it). No ad is asked for before `ads` is true. options(): the same choices again, from Settings.
 * Listener is an AndroidJavaProxy; its calls come on the UI thread.
 */
public class AdConsent {
    public interface Listener {
        /** ads: ads may be asked for. due: a popup is loaded and waits for show(). options: Settings must offer the choices again. */
        void changed(boolean ads, boolean due, boolean options);
        /** The answer about this player didn't come (no internet, or no message in AdMob yet): ask() again later. */
        void failed(String why);
    }

    private final Activity activity;
    private final Listener listener;
    private final ConsentInformation info;
    private ConsentForm form;

    public AdConsent(Activity activity, Listener listener) {
        this.activity = activity;
        this.listener = listener;
        this.info = UserMessagingPlatform.getConsentInformation(activity);
    }

    /** young: under the age to agree themselves (they aren't asked; their ads are never personal). europe: a tester sees
     *  the popup as in Europe, from anywhere (only on TestDevices' phones), and is asked again. */
    public void ask(final boolean young, final boolean europe) {
        activity.runOnUiThread(() -> {
            ConsentRequestParameters.Builder params = new ConsentRequestParameters.Builder().setTagForUnderAgeOfConsent(young);
            if (europe) {
                info.reset();
                ConsentDebugSettings.Builder debug = new ConsentDebugSettings.Builder(activity)
                        .setDebugGeography(ConsentDebugSettings.DebugGeography.DEBUG_GEOGRAPHY_EEA);
                for (String id : TestDevices.IDS) debug.addTestDeviceHashedId(id);
                params.setConsentDebugSettings(debug.build());
            }
            form = null;
            info.requestConsentInfoUpdate(activity, params.build(), () -> {
                if (info.getConsentStatus() == ConsentInformation.ConsentStatus.REQUIRED && info.isConsentFormAvailable()) load();
                tell();
            }, error -> {
                // (an answer from an earlier launch still counts)
                tell();
                listener.failed(error.getErrorCode() + " " + error.getMessage());
            });
            // (a player who answered before doesn't wait for the internet: their answer is known already)
            tell();
        });
    }

    private void load() {
        UserMessagingPlatform.loadConsentForm(activity, loaded -> { form = loaded; tell(); },
                error -> listener.failed(error.getErrorCode() + " " + error.getMessage()));
    }

    /** The popup, if one waits. */
    public void show() {
        activity.runOnUiThread(() -> {
            final ConsentForm f = form;
            form = null;
            if (f == null) { tell(); return; }
            f.show(activity, error -> tell());
        });
    }

    /** Settings' "Ad choices". */
    public void options() {
        activity.runOnUiThread(() -> UserMessagingPlatform.showPrivacyOptionsForm(activity, error -> tell()));
    }

    private void tell() {
        listener.changed(info.canRequestAds(), form != null,
                info.getPrivacyOptionsRequirementStatus() == ConsentInformation.PrivacyOptionsRequirementStatus.REQUIRED);
    }
}
