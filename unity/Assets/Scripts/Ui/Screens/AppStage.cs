// The stage before Home, as one rule (App/AppFlow runs it; tools/unity/auth-test checks it): the splash until it has finished
// and it's known who plays, then the start (Screens/Start/StartView) for somebody new, else the menu. Nobody registers, logs in or
// confirms an email (2027-01-01).
using System.Collections.Generic;
using SquishSquad.Backend;

namespace SquishSquad.Ui.Screens
{
    public static class AppStage
    {
        public const string Splash = "splash", Start = "start", Menu = "menu";

        /// <summary>What the start has to ask: everything (nobody yet, a squad never begun, or Developer mode's reset), the birthday
        /// alone (a player from before it was asked), or nothing.</summary>
        public enum Ask { Nothing, Birthday, All }
        public static Ask Asks(AuthUser user, IDictionary<string, object> profile)
        {
            if (user == null || profile == null || profile.TryGetValue("fresh", out var f) && f is bool b && b) return Ask.All;
            return Birthday.Of(profile) == null ? Ask.Birthday : Ask.Nothing;
        }

        /// <summary>`was` the stage so far; `starting`: the start's answers are in, and it isn't over (its party); `playing`: this
        /// player has been in the menu with their squad (nothing takes them back to the start: a profile gone is an account being
        /// deleted).</summary>
        public static string Of(string was, bool splashDone, bool authChecked, AuthUser user, bool profileLoaded, IDictionary<string, object> profile, bool starting, bool playing, bool offline = false)
        {
            if (offline) return Menu;
            if (!(splashDone && authChecked)) return Splash;
            if (starting) return Start;
            if (user != null && playing) return Menu;
            // (signed in, the profile on its way: a new guest's start stays; a player without network has their menu)
            if (user != null && !profileLoaded) return was == Start ? Start : Menu;
            return Asks(user, profile) == Ask.Nothing ? Menu : Start;
        }

        /// <summary>SplashScreen's `ready`: who plays is known and, signed in, the profile loaded.</summary>
        public static bool SplashReady(bool authChecked, AuthUser user, bool profileLoaded) => authChecked && (user == null || profileLoaded);
    }
}
