package com.plushcrush.unity.ads;

import java.util.Arrays;
import java.util.List;

/**
 * The team's own phones (2026-12-18, the user): AdMob serves them test ads even in a release build, so our own views and
 * taps never count as invalid traffic on the real ad units (which can get the AdMob account closed). Every other phone
 * gets real ads. To add a phone: run the app on it, find "setTestDeviceIds(Arrays.asList("…"))" in `adb logcat | grep Ads`
 * and add that hashed ID here. Told to the ads SDK by AdAudience, and to the ad permission popup by AdConsent.
 */
final class TestDevices {
    static final List<String> IDS = Arrays.asList(
            "4AC9D927C41347590371F991FD1972B3"   // Galaxy A16 SM-A165F, serial RF8Y80NPX2A (2026-12-18)
    );

    private TestDevices() { }
}
