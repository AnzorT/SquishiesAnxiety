// Developer mode's test switches (the user, 2026-12-17: the full-screen Developer mode in Settings,
// Screens/Settings/DevDashboardView): every level on the game maps open, god mode (no hearts lost in any game), and
// (2026-12-26, the user: "a cheat that says all the characters have a filled bar") every squishy's needs kept full.
// Pure C#, read by the games: the app (App/AppFlow, Screens/Settings/DevDashboardScreen) sets them, keeps the switches on
// the device (PlayerPrefs) and says who's a tester. (In Anim/ only because every console test project compiles Anim/*.cs.)
//
// (2026-12-28, the user: "a button that lets me purchase the in app purchases items the moment i press them") Free
// purchases: a price in the Shop is paid out at once by the testWallet function, with no Google Play and no money.
//
// Production safety: a switch counts only for a tester: an account whose Firebase ID token carries the `tester` claim
// (set only by tools/admin/tester.mjs with the project's admin key; the token is signed by Google, so the app can't give
// it to itself), or the Unity Editor. Anyone else who opens the page (the version tapped 7 times) can flip the switches
// and nothing changes; the wallet, level and reset go through the testWallet Cloud Function, which checks the same
// claim on the server and refuses everyone else.
namespace SquishSquad
{
    public static class DevTools
    {
        /// <summary>The signed-in account has the tester claim (or this is the Editor): set by the app at each sign-in.</summary>
        public static bool Tester;

        /// <summary>The switches as they're set on this device (they count only for a tester: AllLevels, God, FullNeeds, FreeBuys, EuropeAds).</summary>
        public static bool AllLevelsSwitch, GodSwitch, FullNeedsSwitch, FreeBuysSwitch, EuropeAdsSwitch;

        /// <summary>Every level on the game maps can be played (Squish Sort, Squish Hop, Squish Stack, Squishdoku), the
        /// rooms' star gates open.</summary>
        public static bool AllLevels => Tester && AllLevelsSwitch;

        /// <summary>No hearts lost: a mistake, a miss or a catch costs nothing, so a run only ends by its clock or a win.</summary>
        public static bool God => Tester && GodSwitch;

        /// <summary>Every squishy's food, bath and sleep stay full (House/HouseNeeds.Full): none is ever too worn out to play,
        /// shows a low need or is reminded of.</summary>
        public static bool FullNeeds => Tester && FullNeedsSwitch;

        /// <summary>The Shop's real-money prices pay out at once, free (Backend/Billing.Buy). This only picks which server call
        /// is made: the server gives nothing to an account without the claim, whatever the app says.</summary>
        public static bool FreeBuys => Tester && FreeBuysSwitch;

        /// <summary>The ad permission popup as a player in Europe gets it, each launch (App/Ads.cs; only on the phones listed
        /// in the ads plugin's TestDevices.java, and on emulators).</summary>
        public static bool EuropeAds => Tester && EuropeAdsSwitch;
    }
}
