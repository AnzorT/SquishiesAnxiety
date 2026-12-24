package com.plushcrush.unity.ads;

import com.google.android.gms.ads.MobileAds;
import com.google.android.gms.ads.RequestConfiguration;

import java.util.Arrays;
import java.util.List;

/**
 * The team's own phones (2026-12-18, the user): AdMob serves them test ads even in a release build, so our own views and
 * taps never count as invalid traffic on the real ad units (which can get the AdMob account closed). Every other phone
 * gets real ads. To add a phone: run the app on it, find "setTestDeviceIds(Arrays.asList("…"))" in `adb logcat | grep Ads`
 * and add that hashed ID here. Applied before MobileAds.initialize (RewardedAds, BannerAds).
 */
final class TestDevices {
    private static final List<String> IDS = Arrays.asList(
            "4AC9D927C41347590371F991FD1972B3"   // Galaxy A16 SM-A165F, serial RF8Y80NPX2A (2026-12-18)
    );

    private static boolean applied;

    static synchronized void apply() {
        if (applied) return;
        applied = true;
        MobileAds.setRequestConfiguration(
                MobileAds.getRequestConfiguration().toBuilder().setTestDeviceIds(IDS).build());
    }

    private TestDevices() { }
}
