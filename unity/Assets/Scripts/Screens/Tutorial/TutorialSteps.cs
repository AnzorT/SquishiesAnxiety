// The first-run tutorial's steps as the profile keeps them (`tut`, TUTORIAL_PLAN.md): "0".."8" the step reached (a new
// account starts at "0"), "start" (Settings' Replay: step 0 again), "done" or none (over, or an account from before it).
// Pure C#: the screens' rules read it (ScreenWrites.StreakIntroDue) as well as App/Tutorial.cs.
using System.Collections.Generic;

namespace SquishSquad.Screens
{
    public static class TutorialSteps
    {
        /// <summary>(2027-01-01, the user: "i dont want to have way too long tutorial": it ends at level 2; what opens after that is
        /// shown by its LEVEL UP card. A profile left at "4".."8" counts as over; those steps run in the lab only.)
        /// The last step this build runs (0 hi and the gift, 1 Squish Time, 2 the Shop, 3 level 2, 4 Cribfluf and level 3,
        /// 5 the kitchen's fridge and Feed the Squad, then go on or skip ("done"), 6 level 4, the bathroom's tub and Bubble Scrub, 7 level 5, the bedroom's bed and Shh! Sleepover, 8 the Daily Challenges and the goodbye ("done");
        /// the rest are TUTORIAL_PLAN's next phases).</summary>
        public const int LastBuilt = 3;

        /// <summary>The step a profile is at that this build runs (0 .. LastBuilt), else -1 (none, done, or a step to come:
        /// the app runs as before).</summary>
        public static int StepOf(IDictionary<string, object> profile)
        {
            if (profile == null || !profile.TryGetValue("tut", out var o) || !(o is string s)) return -1;
            if (s == "start") return 0;
            return int.TryParse(s, out int n) && n >= 0 && n <= LastBuilt ? n : -1;
        }

        /// <summary>Whether the tutorial is over for this profile as far as the rest of the app is concerned (not at a step
        /// this build runs).</summary>
        public static bool Over(IDictionary<string, object> profile) => StepOf(profile) < 0;

        /// <summary>The welcome gift has been paid (`tutPaid.gift`).</summary>
        public static bool GiftPaid(IDictionary<string, object> profile) =>
            profile != null && profile.TryGetValue("tutPaid", out var o) && o is IDictionary<string, object> d && d.TryGetValue("gift", out var g) && g is bool b && b;

        /// <summary>Step 2's Snack Shack chest has been bought (`tutPaid.chest`, written by the squad function with it).</summary>
        public static bool ChestPaid(IDictionary<string, object> profile) =>
            profile != null && profile.TryGetValue("tutPaid", out var o) && o is IDictionary<string, object> d && d.TryGetValue("chest", out var g) && g is bool b && b;

        /// <summary>Step 3's XP for level 2 has been given (`tutPaid.xp2`, written with it).</summary>
        public static bool XpPaid(IDictionary<string, object> profile) => Paid(profile, "xp2");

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
