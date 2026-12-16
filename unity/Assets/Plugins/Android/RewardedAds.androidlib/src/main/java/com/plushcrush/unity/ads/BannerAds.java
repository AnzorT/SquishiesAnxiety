package com.plushcrush.unity.ads;

import android.app.Activity;
import android.view.Gravity;
import android.view.ViewGroup;
import android.widget.FrameLayout;

import com.google.android.gms.ads.AdRequest;
import com.google.android.gms.ads.AdSize;
import com.google.android.gms.ads.AdView;
import com.google.android.gms.ads.MobileAds;

/**
 * The banner (2026-12-16): a 320 x 50 dp AdView at the bottom of the screen, in the middle, over the game. For
 * App/Ads.cs: show() makes it and loads an ad, hide() takes it away and destroys it, so nothing of it (its WebView)
 * stays in memory while no screen shows it. Both may be called from any thread.
 */
public class BannerAds {
    private final Activity activity;
    private final String unitId;
    private AdView view;

    public BannerAds(Activity activity, String unitId) {
        this.activity = activity;
        this.unitId = unitId;
    }

    public void show() {
        activity.runOnUiThread(() -> {
            if (view != null) return;
            MobileAds.initialize(activity, status -> { });   // (a second call does nothing; a load before it's done waits)
            view = new AdView(activity);
            view.setAdUnitId(unitId);
            view.setAdSize(AdSize.BANNER);
            FrameLayout.LayoutParams lp = new FrameLayout.LayoutParams(ViewGroup.LayoutParams.WRAP_CONTENT,
                    ViewGroup.LayoutParams.WRAP_CONTENT, Gravity.BOTTOM | Gravity.CENTER_HORIZONTAL);
            activity.addContentView(view, lp);
            view.loadAd(new AdRequest.Builder().build());
        });
    }

    public void hide() {
        activity.runOnUiThread(() -> {
            if (view == null) return;
            ViewGroup parent = (ViewGroup) view.getParent();
            if (parent != null) parent.removeView(view);
            view.destroy();
            view = null;
        });
    }
}
