// Into the Shop and out again, as the app plays it (ScreenViewHost's covers: Ui/Screens/LoadingScreens.cs ShopLoading),
// drawn from the Unity code with the reference rasteriser, for a video:
//   dotnet run -c Release --project tools/unity/shop-test -- journey <dir> [pieces a frame]
// The menu (a still: compose it under), SHOP tapped: the storefront alone the first frame, then the Shop (ShopView, its
// made-up player) drawn under it `pieces a frame` (the A15's real rate isn't known here: 3 by default, ~8 ms a frame at
// ~2.7 ms a picture), the cover told the share drawn, the chests popping in; it fades onto the Shop. 1.6 s in the Shop,
// back: the storefront fades in over it, the Shop closes under it, the chests shrink away, OPEN flips to CLOSED, it fades
// onto the menu. <dir>/cover-NNNN.png (the cover drawn whole), shop-NNNN.png (the Shop, where it shows), journey.txt:
// frame, phase, the cover's opacity, what's under it (shop | menu | none), the share of the Shop drawn, chests in;
// sounds.txt: each sound the screens played (Snd.Play): its time in the video (ms), name, rate, for the soundtrack.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Screens;
using SquishSquad.Ui.Screens;

static partial class Program
{
    static int Journey(string dir, int perFrame)
    {
        Directory.CreateDirectory(dir);
        const int PW = 1170, PH = 540;
        const double Dt = 40;   // 25 fps
        var log = new List<string>();
        var sounds = new List<string>();
        int frame = 0;
        SquishSquad.Audio.Snd.PlayFn = (name, delay, rate, vol) => sounds.Add($"{frame * Dt + delay:0} {name} {(rate ?? 1):0.000}");
        void Cover(List<SquishSquad.Ui.Screens.ScreenPiece> pieces) => Png.Write(Path.Combine(dir, $"cover-{frame:0000}.png"), PW, PH, Draw(Pieces.Compose(pieces, W, H), PW, PH));
        void Shop(IScreenView v) => Png.Write(Path.Combine(dir, $"shop-{frame:0000}.png"), PW, PH, Draw(Pieces.Compose(v.Pieces(), W, H), PW, PH));
        void Log(string phase, double alpha, string under, double done, int chests) { log.Add($"{frame} {phase} {alpha:0.000} {under} {done:0.000} {chests}"); frame++; }

        // the menu, before SHOP is tapped
        for (int i = 0; i < 20; i++) Log("menu", 0, "menu", 0, 0);

        // SHOP: the Shop made, the storefront over it (ScreenViewHost.Init: the first frame only the cover)
        var t = new Ticker(0);
        Ticker.Default = t;
        var profile = new Dictionary<string, object> { ["coins"] = 5200.0, ["gems"] = 640.0 };
        var shop = new ShopView(profile, null, "chests", W, H, t, () => T0.AddMilliseconds(t.Now));
        var enter = new ShopLoading(W, H, 0) { FadeInPieces = false };
        int total = shop.Pieces().Count, drawn = 0;
        Console.WriteLine($"the Shop: {total} pieces, {perFrame} drawn a frame");
        double ms = 0;
        Cover(enter.Pieces(0)); Log("enter", 1, "none", 0, 0);
        while (true)
        {
            ms += Dt; t.Tick(ms);
            if (drawn < total) drawn = Math.Min(total, drawn + perFrame);
            enter.Progress((double)drawn / total, ms);
            double a = enter.Shown(ms);
            Cover(enter.Pieces(ms));
            if (a < 1) Shop(shop);
            Log("enter", a, a < 1 ? "shop" : "none", (double)drawn / total, enter.ChestsIn(ms));
            if (enter.Over(ms)) break;
        }

        // in the Shop
        for (int i = 0; i < 40; i++) { ms += Dt; t.Tick(ms); Shop(shop); Log("shop", 0, "shop", 1, 0); }

        // back: the storefront closing (App/CoverRunner: its clock from its first frame)
        var leave = new ShopLoading(W, H, 0, leaving: true) { FadeInPieces = false };
        for (double lt = 0; ; lt += Dt)
        {
            ms += Dt; t.Tick(ms);
            double a = leave.LeaveShown(lt);
            bool shopUnder = !leave.Covered(lt);
            Cover(leave.Pieces(lt));
            if (shopUnder && a < 1) Shop(shop);
            Log("leave", a, shopUnder ? "shop" : "menu", 1, 0);
            if (((IExitCover)leave).Over(lt)) break;
        }
        for (int i = 0; i < 25; i++) Log("menu", 0, "menu", 0, 0);
        File.WriteAllLines(Path.Combine(dir, "journey.txt"), log);
        File.WriteAllLines(Path.Combine(dir, "sounds.txt"), sounds);
        SquishSquad.Audio.Snd.PlayFn = null;
        Console.WriteLine($"{frame} frames");
        return 0;
    }
}
