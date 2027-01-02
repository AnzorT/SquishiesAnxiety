// The games' door to the rewarded ads (src/components/useRewardedAd.js), with no UnityEngine in it so the test
// harnesses compile the game code as it is. On Android, App/Ads.cs fills it at start-up (Google Mobile Ads: one
// rewarded ad kept loaded); elsewhere (the editor, the harnesses) there are no ads and the games behave as with Remove
// Ads (Available false), as before ads were ported.
using System;
using System.Collections.Generic;

namespace SquishSquad.Ui
{
    public static class AdHook
    {
        /// <summary>Whether this build shows ads at all (the ad SDK started).</summary>
        public static bool Available;
        /// <summary>Whether a rewarded ad is loaded right now.</summary>
        public static Func<bool> Ready = () => false;
        /// <summary>No ad and no ad's button anywhere yet (2027-01-02, the user: not "once they are in the tutorial phase": till
        /// level 2, Unlocks.Ads; the menu sets it): no ×2, ×3, ×4, no banner, no ad permission popup.</summary>
        public static Func<bool> Hidden = () => false;
        /// <summary>Plays the ad; `onEarned` runs after it's closed, only if its reward was earned. Without ads: at once.</summary>
        public static Action<Action> Show = onEarned => onEarned();
        /// <summary>A video's reward was earned (a real ad, watched to the end), after its own `onEarned`: the daily
        /// "Watch 1 bonus video" (Screens/Daily/DailyProgress, 2026-12-15). Not raised without ads.</summary>
        public static Action Earned;

        // ---- the banner (2026-12-16, the user: under the end-of-level popups and on the games pages) ----
        /// <summary>The banner's height (AdSize.BANNER, 320 x 50 dp, at the bottom of the screen in the middle) and the
        /// room a screen keeps clear above it, so a tap meant for a button never lands on the ad.</summary>
        public const float BannerH = 50, BannerGap = 10;
        /// <summary>Whether a banner may show (Android with ads, no Remove Ads). App/Ads.cs sets it; elsewhere never.</summary>
        public static Func<bool> BannerAllowed = () => false;
        /// <summary>What a screen that shows the banner keeps clear at its bottom: BannerH + BannerGap, or 0 without one.
        /// Kept whether or not an ad has loaded yet, so nothing moves when it arrives.</summary>
        public static float BannerRoom => BannerAllowed() ? BannerH + BannerGap : 0;
        /// <summary>Set by a screen every frame it wants the banner (AskBanner); App/Ads.cs reads and clears it each frame,
        /// and takes the banner away once no screen has asked for a moment (a screen closed or destroyed just stops asking).</summary>
        public static bool BannerAsked;
        /// <summary>Where the screen asking wants it along the bottom: 0 the middle, -1 the left, 1 the right (a screen whose
        /// card stands at one side: Drop the Beat's result, on the right, has the ad at the left).</summary>
        public static int BannerSide;
        public static void AskBanner(int side = 0) { BannerAsked = true; BannerSide = side; }

        // ---- who the ads are for, and the ad permission popup (2026-12-28) ----
        /// <summary>The ads a player gets, by their birthday (Backend/Birthday; asked at the start, 2027-01-01): `child` under
        /// 13 (Google is told so: only ads made for children), `young` under 16 or not known. Both get
        /// ads that aren't personal and are fit for everyone, and are never asked for permission: they're too young to give
        /// it (Europe's age is 13 to 16, by country). Sixteen and over: asked where the law asks for it.</summary>
        public static (bool child, bool young) AudienceOf(IDictionary<string, object> profile)
        {
            int age = Backend.Birthday.Age(profile);
            return (age >= 0 && age < 13, !(age >= 16));
        }

        /// <summary>The menu, every frame it stands with nothing over it: where the popup may come up (App/Ads.cs), so it
        /// never stops a game.</summary>
        public static Action MenuIdle;
        /// <summary>Whether Settings must offer the ad choices again (Google says so for a player who was asked), and what
        /// opens them.</summary>
        public static Func<bool> HasChoices = () => false;
        public static Action OpenChoices;
        /// <summary>Developer mode's "Ads as in Europe" was switched: the popup is asked for again.</summary>
        public static Action AskAgain;

        /// <summary>The player bought Remove Ads (the profile's adsFree), or this build has no ads.</summary>
        public static bool AdsFree(IDictionary<string, object> profile) =>
            !Available || (profile != null && profile.TryGetValue("adsFree", out var v) && v is bool b && b);
    }
}
