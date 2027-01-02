// The first-run tutorial's steps as the profile keeps them (`tut`, TUTORIAL_PLAN.md): "0".."2" the step reached (a new
// account starts at "0"), "start" (Settings' Replay: step 0 again), "3" the start done: the player plays freely and the
// little guides come up (Guides.cs, `guides`); "4".."8", "done" or none: an account from before them, no guides.
// Pure C#: the screens' rules read it (ScreenWrites.StreakIntroDue) as well as App/Tutorial.cs.
using System.Collections.Generic;

namespace SquishSquad.Screens
{
    public static class TutorialSteps
    {
        /// <summary>The start's last step (0 hi and the gift, 1 Squish Time, 2 the Shop); what opens later has its guide.</summary>
        public const int LastBuilt = 2;
        /// <summary>The start done: the guides from here on.</summary>
        public const string Free = "3";
        public static bool GuidesOn(IDictionary<string, object> profile) => profile != null && profile.TryGetValue("tut", out var o) && o is string s && s == Free;

        /// <summary>What the profile keeps of a guide: null (not offered), "later" (put off once), "seen".</summary>
        public static string GuideState(IDictionary<string, object> profile, string id)
        {
            if (profile == null || !profile.TryGetValue("guides", out var o) || !(o is IDictionary<string, object> d) || !d.TryGetValue(id, out var g) || g == null) return null;
            return g is string s && s == "later" ? "later" : "seen";
        }

        /// <summary>The step a profile is at that this build runs (0 .. LastBuilt), else -1 (none, done, or a step to come:
        /// the app runs as before).</summary>
        public static int StepOf(IDictionary<string, object> profile)
        {
            if (profile == null || !profile.TryGetValue("tut", out var o) || !(o is string s)) return -1;
            if (s == "start") return 0;
            return int.TryParse(s, out int n) && n >= 0 && n <= LastBuilt ? n : -1;
        }

        /// <summary>Settings' Replay was asked for.</summary>
        public static bool ReplayAsked(IDictionary<string, object> profile) => profile != null && profile.TryGetValue("tut", out var o) && o is string s && s == "start";

        /// <summary>Whether the tutorial is over for this profile as far as the rest of the app is concerned (not at a step
        /// this build runs).</summary>
        public static bool Over(IDictionary<string, object> profile) => StepOf(profile) < 0;

        /// <summary>The welcome gift has been paid (`tutPaid.gift`).</summary>
        public static bool GiftPaid(IDictionary<string, object> profile) =>
            profile != null && profile.TryGetValue("tutPaid", out var o) && o is IDictionary<string, object> d && d.TryGetValue("gift", out var g) && g is bool b && b;

        /// <summary>Step 2's Snack Shack chest has been bought (`tutPaid.chest`, written by the squad function with it).</summary>
        public static bool ChestPaid(IDictionary<string, object> profile) =>
            profile != null && profile.TryGetValue("tutPaid", out var o) && o is IDictionary<string, object> d && d.TryGetValue("chest", out var g) && g is bool b && b;

        /// <summary>The level road's prize for `level` has been claimed (`levelGot.<level>`, the squad function's levelClaim).</summary>
        public static bool LevelClaimed(IDictionary<string, object> profile, int level) =>
            profile != null && profile.TryGetValue("levelGot", out var o) && o is IDictionary<string, object> d
            && d.TryGetValue(level.ToString(System.Globalization.CultureInfo.InvariantCulture), out var g) && g is bool b && b;

        public static bool Paid(IDictionary<string, object> profile, string what) =>
            profile != null && profile.TryGetValue("tutPaid", out var o) && o is IDictionary<string, object> d && d.TryGetValue(what, out var g) && g is bool b && b;

        /// <summary>The welcome gift is still to be opened: the menu's wallet shows 0 coins and 0 gems till then (the user,
        /// 2026-12-15: "the game should show in the background that the user has 0 gems and coins and only after he opens
        /// the gift they will be added").</summary>
        public static bool GiftWaiting(IDictionary<string, object> profile) => StepOf(profile) == 0 && !GiftPaid(profile);
    }
}
