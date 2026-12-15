// The first-run tutorial's steps as the profile keeps them (`tut`, TUTORIAL_PLAN.md): "0".."8" the step reached (a new
// account starts at "0"), "start" (Settings' Replay: step 0 again), "done" or none (over, or an account from before it).
// Pure C#: the screens' rules read it (ScreenWrites.StreakIntroDue) as well as App/Tutorial.cs.
using System.Collections.Generic;

namespace SquishSquad.Screens
{
    public static class TutorialSteps
    {
        /// <summary>The last step this build runs (0 hi and the gift, 1 Squish Time; the rest are TUTORIAL_PLAN's next phases).</summary>
        public const int LastBuilt = 1;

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
    }
}
