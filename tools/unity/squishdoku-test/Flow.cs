// dotnet run -c Release --project tools/unity/squishdoku-test -- flow
// The level's rules of touch and its flow, played through SdLevel as a player would (no pictures): a hold marks ✕ (and
// drags on to paint), a tap on a ✕ clears it, a tap on a placed creature, a mistake's ✕ 950 ms later and its heart, pause
// and back, the solve and NEXT (held at a star gate), hearts running out: the save card (NO THANKS, gems, an ad) then
// RETRY, the clock running out (the save: 30 s more), HEAD START. (2026-12-12: no ✕ tool; hearts on every level.)
using System;
using System.Collections.Generic;
using System.IO;
using SquishSquad.Anim;
using SquishSquad.Games.Squishdoku;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

static class FlowTest
{
    static bool _ok = true;
    static void Check(bool c, string what) { Console.WriteLine($"  {(c ? "ok  " : "FAIL")} {what}"); _ok &= c; }

    sealed class Game
    {
        public Ticker Tk = new Ticker(0);
        public SdLevel L;
        public int? Exited; public bool Left;
        public Game(int lv, bool head = false)
        {
            SdLevel.Profile = new Dictionary<string, object>();
            SdCreature m = null;
            foreach (var c in PlayTest.Art()) if (c.Key == "mittens") m = c;
            L = new SdLevel(832, 384, lv, head, new[] { m }, m, n => File.ReadAllText(Program.Res("Squishdoku/" + n + ".xml")), Tk);
            L.OnExit = u => { Left = true; Exited = u; };
        }
        public void Run(double ms) { double end = Tk.Now + ms; while (Tk.Now < end) Tk.Tick(Math.Min(Tk.Now + 16, end)); L.Layers(); }
        public (float x, float y) Cell(int r, int c) { var q = L.BoardGeo.Project(c + 0.5, r + 0.5); return ((float)(L.AreaX + q.X), (float)q.Y); }
        public int Sol(int r) => L.Spec.Puzzle.Solution[r];
        public int Wrong(int r) => (Sol(r) + 1) % L.Spec.N;
        public void Tap(int r, int c) { var (x, y) = Cell(r, c); L.Down(x, y); L.Up(x, y); }
        public bool Press(string label)
        {
            L.Layers();
            // (the top card first: it takes the taps)
            var cards = new List<SquishSquad.Ui.Blitz.ICardView>(L.Cards);
            cards.Reverse();
            foreach (var card in cards)
                foreach (var b in card.Buttons)
                    if (b.Look.Label.StartsWith(label))
                    {
                        var p = b.Face.Transform.Apply(new Vec2(b.W / 2, b.H / 2));
                        L.Down((float)p.X, (float)p.Y); L.Up((float)p.X, (float)p.Y);
                        return true;
                    }
            return false;
        }
        public int CardCount() { int n = 0; foreach (var c in L.Cards) if (c.Visible) n++; return n; }
    }

    public static int Run()
    {
        var g = new Game(12);
        int n = g.L.Spec.N;
        Check(g.L.Phase == "intro", "a level starts with its intro");
        g.Run(900);
        Check(g.L.Phase == "play", "and is played from 816 ms (60 + (2n-1)·34 + 450)");
        // a hold: a ✕ (and no tap after it)
        var (x, y) = g.Cell(2, g.Wrong(2));
        g.L.Down(x, y); g.Run(400); g.L.Up(x, y);
        Check(g.L.IsMarked(2 * n + g.Wrong(2)) && !g.L.Perfect, "a hold marks ✕, and ends the PERFECT run");
        Check(!g.L.IsPlaced(2 * n + g.Wrong(2)) && g.L.HeartsLost == 0, "no tap follows the hold (no creature, no heart lost)");
        // a hold, then a drag: paints across
        var (ax, ay) = g.Cell(3, 0); var (bx, by) = g.Cell(3, 1);
        g.L.Down(ax, ay); g.Run(400); g.L.Move(ax + 5, ay); g.L.Move(bx, by); g.L.Up(bx, by);
        Check(g.L.IsMarked(3 * n) && g.L.IsMarked(3 * n + 1), "a hold then a drag paints ✕ on every cell it crosses");
        g.Tap(3, 0);
        Check(!g.L.IsMarked(3 * n) && !g.L.IsPlaced(3 * n) && g.L.HeartsLost == 0, "a tap on a ✕ clears it (no creature, no heart)");
        g.L.Down(bx, by); g.Run(400); g.L.Up(bx, by);
        Check(!g.L.IsMarked(3 * n + 1), "a hold on a ✕ takes it off");
        g.Run(100);
        g.Tap(0, g.Sol(0));
        Check(g.L.IsPlaced(g.Sol(0)), "a tap on the right cell places its creature");
        g.Run(800);
        g.Tap(0, g.Sol(0));
        Check(g.L.IsPlaced(g.Sol(0)) && g.L.Phase == "play", "a tap on a placed creature wiggles it (nothing else)");
        g.Tap(1, g.Wrong(1));
        Check(g.L.HeartsLost == 1, "a wrong creature costs a heart (every level has three)");
        g.Run(500);
        Check(!g.L.IsMarked(n + g.Wrong(1)), "a wrong creature: no ✕ yet...");
        g.Run(500);
        Check(g.L.IsMarked(n + g.Wrong(1)) && !g.L.IsPlaced(n + g.Wrong(1)), "... the cell gets its ✕ 950 ms later, and stays empty");
        g.Run(300);
        Check(g.L.ScoreLeft == 1, "a mistake leaves one star on offer");
        // pause: the board hidden, the clock frozen
        g.L.Pause();
        g.Run(400);
        bool cushions = false; foreach (var l in g.L.Layers()) if (l.Name.StartsWith("cushion")) cushions = true;
        Check(g.L.Phase == "paused" && !cushions && g.CardCount() == 1, "pause hides the board and opens the pause card");
        g.Press("RESUME"); g.Run(300);
        Check(g.L.Phase == "play" && g.CardCount() == 0, "RESUME");
        // solve the rest
        for (int r = 1; r < n; r++) { g.Tap(r, g.Sol(r)); g.Run(100); }
        Check(g.L.Phase == "solved", "the last creature solves it");
        g.Run(1800);
        Check(g.L.Phase == "result" && g.CardCount() == 1, "the result card 1700 ms later");
        g.Run(4000);
        g.Press("NEXT");
        Check(g.L.Lv == 13 && g.L.Phase == "intro", "NEXT: the next level");
        g.Run(1000);
        g.L.Back();
        Check(g.L.Phase == "paused", "back while playing pauses");
        g.L.Back();
        Check(g.Left, "back while paused leaves");

        // the star gate: NEXT on a room's last level, without the stars, opens the gate's card instead
        var gt = new Game(20);
        gt.L.GateMessage = lv => lv == 21 ? "Collect 30 more ★ to open the next room (10/40)" : null;
        gt.Run(1600);
        int gn = gt.L.Spec.N;
        for (int r = 0; r < gn; r++) { gt.Tap(r, gt.Sol(r)); gt.Run(100); }
        gt.Run(6000);
        gt.Press("NEXT");
        Check(gt.L.Lv == 20 && gt.CardCount() == 2, "NEXT held at the gate: the gate's card over the result");
        gt.Run(800);
        gt.Press("REPLAY");
        Check(gt.L.Lv == 20 && gt.L.Phase == "intro" && gt.CardCount() == 0, "its REPLAY: the same level again");

        // hearts, on any level: the third mistake, the save card, NO THANKS, the fail card (the loss recorded then)
        var h = new Game(12);
        h.Run(1600);
        Check(h.L.Spec.Hearts == 3, "level 12 has three hearts");
        h.Tap(0, h.Wrong(0)); h.Run(300); h.Tap(1, h.Wrong(1)); h.Run(300);
        Check(h.L.HeartsLost == 2 && h.L.Phase == "play", "two mistakes, two hearts gone");
        double plays = Levels.Record(SdLevel.Profile).Plays;
        h.Tap(2, h.Wrong(2));
        Check(h.L.Phase == "out", "the third: the board locks");
        h.Run(1600);
        Check(h.L.Phase == "save" && h.CardCount() == 1, "the save card before the fail card");
        Check(Levels.Record(SdLevel.Profile).Plays == plays, "the loss isn't recorded while it can be saved");
        h.Run(600);
        h.Press("NO THANKS"); h.Run(600);
        Check(h.L.Phase == "nohearts" && h.CardCount() == 1 && Levels.Record(SdLevel.Profile).Plays == plays + 1, "NO THANKS: OUT OF HEARTS, the loss recorded");
        h.Run(2000);
        h.Press("RETRY");
        Check(h.L.Lv == 12 && h.L.Phase == "intro" && h.L.HeartsLost == 0, "RETRY: the same level again, hearts back");

        // saved by gems (twice: the price doubles), then by the ad (once a level)
        var v = new Game(12);
        SdLevel.Profile["gems"] = 100.0;
        v.L.AdReady = () => true;
        bool adShown = false;
        v.L.ShowAd = back => { adShown = true; back(); };
        v.Run(1600);
        void Lose3() { for (int r = 0; r < 3 && v.L.Phase == "play"; r++) { v.Tap(r, v.Wrong(r)); v.Run(1100); } v.Run(1600); }
        Lose3();
        Check(v.L.Phase == "save", "out of hearts: the save card");
        v.Run(600);
        v.Press("SAVE FOR"); v.Run(600);
        Check(v.L.Phase == "play" && v.L.HeartsLost == 2 && v.L.GemSaves == 1 && (double)SdLevel.Profile["gems"] == 90, "SAVE FOR 10 gems: one heart back, on it goes");
        v.Run(200);
        for (int c = 0; c < v.L.Spec.N && v.L.Phase == "play"; c++) if (!v.L.IsMarked(3 * v.L.Spec.N + c) && c != v.Sol(3)) { v.Tap(3, c); v.Run(1100); }
        v.Run(1600);
        Check(v.L.Phase == "save", "the last heart again: the save card again");
        v.Run(600);
        v.Press("SAVE FOR"); v.Run(600);
        Check(v.L.Phase == "play" && (double)SdLevel.Profile["gems"] == 70, "the second gem save costs 20");
        for (int c = 0; c < v.L.Spec.N && v.L.Phase == "play"; c++) if (!v.L.IsMarked(4 * v.L.Spec.N + c) && c != v.Sol(4)) { v.Tap(4, c); v.Run(1100); }
        v.Run(1600);
        v.Run(600);
        v.Press("▶ WATCH AD"); v.Run(600);
        Check(adShown && v.L.Phase == "play" && v.L.AdUsed, "the ad saves it");

        // the clock: the save card, 30 s more; then NO THANKS
        var t = new Game(12);
        t.Run(900 + t.L.Spec.LimitMs + 300);
        Check(t.L.Phase == "out" && t.CardCount() == 0, "the clock runs out: the board locks, everyone droops");
        t.Run(500);
        Check(t.L.Phase == "save" && t.CardCount() == 1, "the save card once they have");
        SdLevel.Profile["gems"] = 50.0;
        t.Run(600);
        t.Press("SAVE FOR"); t.Run(300);
        Check(t.L.Phase == "play", "saved by gems: on it goes");
        t.Run(25000);
        Check(t.L.Phase == "play", "with 30 s more on the clock");
        t.Run(6000);
        Check(t.L.Phase == "out" || t.L.Phase == "save", "then it runs out again");
        t.Run(1500);
        t.Press("NO THANKS"); t.Run(600);
        Check(t.L.Phase == "timeup" && t.CardCount() == 1, "NO THANKS: TIME'S UP");
        t.Run(1500);
        t.Press("MAP");
        Check(t.Left, "MAP leaves");

        // HEAD START: row 0's creature dropped in for you, the clock 450 ms later
        var s = new Game(12, true);
        s.Run(820);
        Check(s.L.IsPlaced(s.Sol(0)) && s.L.Phase == "intro", "HEAD START places row 0's creature");
        s.Run(500);
        Check(s.L.Phase == "play" && s.L.Spec.LimitMs < Levels.SpecOf(12).LimitMs, $"then the clock starts ({s.L.Spec.LimitMs / 1000} s, not {Levels.SpecOf(12).LimitMs / 1000})");

        // a bigger board's card (2026-12-16, Ui/Cards/TwistShotCard): the first time level 5 (5 x 5) is played, over the
        // board, the clock waiting; GOT IT! saves it (sdk.news.size5) and the level plays; once only
        var b = new Game(5);
        b.Run(3000);   // (900 ms after the board has settled)
        Check(b.L.NewsUp && b.CardCount() == 1 && b.L.Phase != "play", $"level 5: its NEW AT LEVEL 5! card, the clock waiting ({b.L.Phase})");
        b.Run(4000);
        Check(b.L.NewsUp && b.L.Phase != "play", "still waiting while it's up");
        Check(b.Press("GOT IT"), "GOT IT!");
        b.Run(1200);
        Check(!b.L.NewsUp && b.L.Phase == "play" && Levels.NewsMet(SdLevel.Profile, "size5", 5), "it goes, it's saved (sdk.news.size5), the level plays");
        var tk2 = new Ticker(0);
        SdCreature mm = null;
        foreach (var c in PlayTest.Art()) if (c.Key == "mittens") mm = c;
        var again = new SdLevel(832, 384, 5, false, new[] { mm }, mm, n => File.ReadAllText(Program.Res("Squishdoku/" + n + ".xml")), tk2);
        { double end = 2500; while (tk2.Now < end) tk2.Tick(Math.Min(tk2.Now + 16, end)); again.Layers(); }
        Check(!again.NewsUp && again.Phase == "play", "level 5 again: no card (once)");
        Check(Levels.NewsMet(new Dictionary<string, object> { ["sdk"] = new Dictionary<string, object> { ["lv"] = 30.0 } }, "size6", 23), "an older save past level 23 has met 6 x 6 (no card)");
        Console.WriteLine(_ok ? "flow: all ok" : "flow: FAILED");
        return _ok ? 0 : 1;
    }
}
