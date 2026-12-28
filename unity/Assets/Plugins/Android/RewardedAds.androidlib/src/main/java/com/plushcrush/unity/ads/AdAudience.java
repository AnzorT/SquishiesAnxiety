package com.plushcrush.unity.ads;

import com.google.android.gms.ads.MobileAds;
import com.google.android.gms.ads.RequestConfiguration;

/**
 * Who the ads are for (2026-12-28; the rule: Ui/AdHook.AudienceOf): `child` (under 13) and `young` (under 16, or an age
 * we don't know) get ads that aren't personal and are fit for everyone (rated G), the others rated PG at most. With it,
 * the team's own phones (TestDevices). Set by App/Ads.cs before anything is asked of the ads SDK, and again when another
 * player signs in.
 */
public final class AdAudience {
    // (young until told: an ad is never asked for as a grown-up's by mistake)
    private static boolean child, young = true;

    public static synchronized void set(boolean child, boolean young) {
        AdAudience.child = child;
        AdAudience.young = young;
        apply();
    }

    static synchronized void apply() {
        // (only one of the two tags may be set)
        MobileAds.setRequestConfiguration(new RequestConfiguration.Builder()
                .setTestDeviceIds(TestDevices.IDS)
                .setTagForChildDirectedTreatment(child
                        ? RequestConfiguration.TAG_FOR_CHILD_DIRECTED_TREATMENT_TRUE
                        : RequestConfiguration.TAG_FOR_CHILD_DIRECTED_TREATMENT_UNSPECIFIED)
                .setTagForUnderAgeOfConsent(young && !child
                        ? RequestConfiguration.TAG_FOR_UNDER_AGE_OF_CONSENT_TRUE
                        : RequestConfiguration.TAG_FOR_UNDER_AGE_OF_CONSENT_UNSPECIFIED)
                .setMaxAdContentRating(child || young
                        ? RequestConfiguration.MAX_AD_CONTENT_RATING_G
                        : RequestConfiguration.MAX_AD_CONTENT_RATING_PG)
                .build());
    }

    private AdAudience() { }
}
