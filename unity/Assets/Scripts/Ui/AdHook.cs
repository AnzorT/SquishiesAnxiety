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
        /// <summary>Plays the ad; `onEarned` runs after it's closed, only if its reward was earned. Without ads: at once.</summary>
        public static Action<Action> Show = onEarned => onEarned();
        /// <summary>A video's reward was earned (a real ad, watched to the end), after its own `onEarned`: the daily
        /// "Watch 1 bonus video" (Screens/Daily/DailyProgress, 2026-12-15). Not raised without ads.</summary>
        public static Action Earned;

        /// <summary>The player bought Remove Ads (the profile's adsFree), or this build has no ads.</summary>
        public static bool AdsFree(IDictionary<string, object> profile) =>
            !Available || (profile != null && profile.TryGetValue("adsFree", out var v) && v is bool b && b);
    }
}
