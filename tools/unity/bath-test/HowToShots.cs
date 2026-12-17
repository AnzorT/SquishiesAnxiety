// Bubble Scrub's HOW TO PLAY (Games/Bath/BathHowTo.cs over the screen: Games/Shared/HowToOverlay) at the Galaxy A15's
// 796 x 367 dp, as a player meets it: it opens by itself the first time WHO NEEDS A BATH? does (each page drawn:
// howto-pick-N.svg), GOT IT! closes it, it doesn't open by itself again, the "?" orb opens it and Android's back closes
// it; in the game the "?" orb shows (howto-play-orb.svg), opens it over the bath (howto-play-N.svg), it takes the
// touches, and the bath's clock (the water cooling) stops while it's up. Checks the card fits (10 dp from the screen's
// top and bottom) and each page's pictures were drawn.
//   dotnet run -c Release --project tools/unity/bath-test -- howto <dir>
//   node tools/unity/bath-test/shots.mjs <dir> 2.94 <playwright's node_modules>       draws them at the phone's px
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Bath;
using SquishSquad.Games.Shared;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

static partial class Program
{
    static int HowToShots(string dir)
    {
        const float HW = 796, HH = 367;
        BootRig();
        Card.LoadXml = n => File.ReadAllText(Path.Combine(Res, "Cards", n + ".xml"));
        Directory.CreateDirectory(dir);
        double now = 1000; string rec = "";
        var tk = new Ticker(now); Ticker.Default = tk;
        var seen = new HashSet<string>();
        HowToOverlay.WasSeen = k => seen.Contains(k);
        HowToOverlay.MarkSeen = k => seen.Add(k);
        var cl = new Dictionary<string, double>(Cl);
        var v = new BathFlowView(HW, HH, Owned, () => now)
        {
            Clean = k => cl.TryGetValue(k, out var c) ? c : 50, SetClean = (k, c) => cl[k] = c, StillSize = StillSizeOf,
            LoadRecord = () => rec, SaveRecord = s => rec = s, Tier = 2, Tub = 3,
        };
        v.Open(BathFlowView.Page.Games);
        var g = v.Play;
        void Step(double ms = 33.3)
        {
            now += ms; tk.Tick(now);
            var p = v.Pieces(); SyncRigs(p); RigHost.Frame(ms);
            g.ReadPoints(BathRigPoints.Read, BathRigPoints.Rest, BathRigPoints.HideShadow);
        }
        void Run(double ms) { for (double t = 0; t < ms; t += 33.3) Step(); }
        void Tap(double x, double y) { v.Down((float)x, (float)y); Step(16); v.Up((float)x, (float)y); Step(16); }
        void TapBox((float x, float y, float w, float h)? b) { if (b.HasValue) Tap(b.Value.x + b.Value.w / 2, b.Value.y + b.Value.h / 2); }
        void TapButton(CardButton b) { var p = b.Face.Transform.Apply(new Vec2(b.W / 2, b.H / 2)); Tap(p.X, p.Y); }
        int bad = 0;
        void Check(bool ok, string what) { Console.WriteLine((ok ? "  ok   " : "  FAIL ") + what); if (!ok) bad++; }
        void Shot(string name)
        {
            now += 16; tk.Tick(now);
            var pieces = v.Pieces(); SyncRigs(pieces); RigHost.Frame(16); g.ReadPoints(BathRigPoints.Read, BathRigPoints.Rest, BathRigPoints.HideShadow);
            File.WriteAllText(Path.Combine(dir, name + ".svg"), Compose(pieces, HW, HH));
        }
        HowToSteps Steps() => v.Help.Card.Items.OfType<HowToSteps>().First();
        CardButton GotIt() => v.Help.Card.Buttons.First(b => b.Look != null && b.Look.Label == "GOT IT!");
        // the card as it stands: fits the screen, its page's pictures drawn
        void Page(string name, int page)
        {
            Run(900);
            Shot(name);
            var c = v.Help.Card; var st = Steps();
            int drawn = c.Layers().Count(l => l.Visible && l.Markup != null && l.Name.StartsWith("howto " + page + " "));
            int want = BathHowTo.Pages()[page].Length;
            bool fits = c.CardY >= 10 - 0.01 && c.CardY + c.CardH <= HH - 10 + 0.01;
            Check(fits && drawn == want && st.Page == page, $"{name}: page {st.Page + 1}/{st.Pages}, card {c.CardW:0} x {c.CardH:0} at y {c.CardY:0.#} (fits: {c.CardY:0.#} >= 10, {c.CardY + c.CardH:0.#} <= {HH - 10}), pictures {st.PictureW:0.#} x {st.PictureH:0.#}, {drawn} of {want} drawn");
        }

        // 1. the first time WHO NEEDS A BATH? opens: HOW TO PLAY by itself, its pages, GOT IT!
        Run(300);
        TapBox(v.BoxOf("card"));
        Check(v.Now == BathFlowView.Page.Pick && v.Help.Open, "the first WHO NEEDS A BATH? opens HOW TO PLAY by itself");
        Check(seen.Contains("bath"), "and it's marked seen on this device");
        int pages = BathHowTo.Pages().Length;
        Page("howto-pick-1", 0);
        for (int k = 1; k < pages; k++) { TapButton(Steps().Buttons.ToList()[1]); Page("howto-pick-" + (k + 1), k); }
        TapButton(GotIt()); Run(500);
        Check(!v.Help.Open && v.Now == BathFlowView.Page.Pick, "GOT IT! closes it (still on WHO NEEDS A BATH?)");
        Shot("howto-pick-closed");
        Check(v.HelpBox.HasValue, "the \"?\" orb is on WHO NEEDS A BATH? at " + Box(v.HelpBox));
        // 2. not by itself again; the "?" opens it, Android's back closes it
        v.Back(); Run(300); TapBox(v.BoxOf("card")); Run(300);
        Check(v.Now == BathFlowView.Page.Pick && !v.Help.Open, "the next WHO NEEDS A BATH? doesn't open it by itself");
        TapBox(v.HelpBox); Run(300);
        Check(v.Help.Open, "the \"?\" opens it");
        v.Back(); Run(500);
        Check(!v.Help.Open && v.Now == BathFlowView.Page.Pick, "Android's back closes it (and stays on the page)");
        // 3. in the game: the "?" there, HOW TO PLAY over the bath, the bath's clock stopped
        TapBox(v.BoxOf("go"));
        Check(v.Now == BathFlowView.Page.Play, "BATH TIME starts the bath (" + g.Squad.Count + " in it)");
        for (int f = 0; f < 300 && !(g.TestCur().Item3 > 0 && g.TestJob().kind != null); f++) Step();
        Run(800);
        Shot("howto-play-orb");
        Check(v.HelpBox.HasValue, "the \"?\" orb is in the game at " + Box(v.HelpBox));
        var c0 = g.TestClock;
        TapBox(v.HelpBox);
        Check(v.Help.Open, "the \"?\" in the game opens it");
        var c1 = g.TestClock;
        Run(3000);
        var c2 = g.TestClock;
        Check(c2.t == c1.t && c2.temp == c1.temp, $"the bath's clock stops while it's up (t {c1.t:0.00} -> {c2.t:0.00} s, water {c1.temp:0.0} -> {c2.temp:0.0} in 3 s)");
        Page("howto-play-1", 0);
        // a touch on the game's back orb while it's up: HOW TO PLAY's, not the game's
        Tap(50 * HH / 540.0, 50 * HH / 540.0);
        Check(v.Now == BathFlowView.Page.Play && v.Help.Open, "a touch on the game under it doesn't reach the game");
        for (int k = 1; k < pages; k++) { TapButton(Steps().Buttons.ToList()[1]); Page("howto-play-" + (k + 1), k); }
        v.Back(); Run(500);
        Check(!v.Help.Open && v.Now == BathFlowView.Page.Play, "Android's back closes it, the bath goes on");
        var c3 = g.TestClock;
        Run(3000);
        var c4 = g.TestClock;
        Check(c4.t > c3.t + 2.5 && c4.temp < c3.temp, $"the bath's clock runs again (t {c3.t:0.00} -> {c4.t:0.00} s, water {c3.temp:0.0} -> {c4.temp:0.0})");
        Console.WriteLine(bad == 0 ? "howto: all ok" : "howto: " + bad + " failed");
        Console.WriteLine("draw them: node tools/unity/bath-test/shots.mjs " + dir + " 2.94 <playwright's node_modules>");
        return bad;
    }
    static string Box((float x, float y, float w, float h)? b) => b.HasValue ? $"{b.Value.x:0.#}, {b.Value.y:0.#} ({b.Value.w:0.#} x {b.Value.h:0.#} dp)" : "none";
}
