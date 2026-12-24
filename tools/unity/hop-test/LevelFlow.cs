// Squish Hop's regular level, what came in on 2026-12-12 (the user), played through from the Unity code
// (Games/Hop/HopLevel.Intro.cs): no RESTART; stuck → the rescue offer (Blitz's save card) → NO THANKS → STUCK! → RETRY;
// stuck again → SAVE IT (the hops back to where a full clear was possible, on to win with one star less); NEXT held at a
// room's star gate (the gate card) and let through with the stars; a twist's intro card the first time (once); HOW TO
// PLAY drawn with the twists met. HOP_SHOTS=<dir>: pictures of each moment.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SquishSquad.Anim;
using SquishSquad.Games.Hop;
using SquishSquad.Ui.Cards;

static class HopLevelFlow
{
    static int _fails;
    static void Check(bool ok, string what) { Console.WriteLine($"  {(ok ? "ok  " : "FAIL")} {what}"); if (!ok) _fails++; }

    // the shortest hops (directions) from `st` that leave the hopper stuck, not on the ★
    static List<int> StuckPath(Level b, HopState st)
    {
        var q = new Queue<(HopState st, List<int> path)>();
        q.Enqueue((st, new List<int>()));
        while (q.Count > 0)
        {
            var (s, path) = q.Dequeue();
            var ms = Engine.Moves(b, s);
            if (ms.Count == 0 && !s.Done && path.Count > 0) return path;
            if (path.Count < 12) foreach (var m in ms) if (!m.St.Done) q.Enqueue((m.St, new List<int>(path) { m.D }));
        }
        return null;
    }

    public static int Run(List<HopSquishy> cast)
    {
        var shots = Environment.GetEnvironmentVariable("HOP_SHOTS");
        Console.WriteLine("Squish Hop: a level's rescue, gate and twist intro");

        // ---- the stars and the hints (the user, 2026-12-17: "take a star away after 3 hints") -----------------------------
        Check(Engine.StarsFor(0, 3) == 3, "no RETRY, 3 hints: 3 stars");
        Check(Engine.StarsFor(0, 4) == 2, "no RETRY, a 4th hint: 2 stars");
        Check(Engine.StarsFor(2, 3) == 2 && Engine.StarsFor(2, 4) == 1, "a RETRY: 2 stars, with a 4th hint 1");
        Check(Engine.StarsFor(5, 9) == 1, "never below 1");
        Check(Levels.AfterLevel(Program.Player(), Levels.LevelSpec(3), new HopResult { Hinted = true, Hints = 4 }).Stars == 2, "a win with 4 hints pays 2 stars");
        Check(Levels.AfterLevel(Program.Player(), Levels.LevelSpec(3), new HopResult { Hinted = true }).Stars == 3, "a win with a hint (not counted): 3 stars");

        // ---- level 3: stuck, the rescue, NO THANKS, STUCK!, RETRY; stuck again, SAVE IT, the win ----------------------------
        {
            var tk = new Ticker(0);
            var profile = Program.Player();
            var g = new HopLevel(832, 384, 3, cast, profile, tk);
            void Run(double ms) { double to = tk.Now + ms; while (tk.Now < to) { tk.Tick(Math.Min(tk.Now + 16, to)); g.Update(); } }
            void Shot(string name) { if (shots == null) return; g.Update(); System.IO.Directory.CreateDirectory(shots); Program.Render(Program.Screen(g), System.IO.Path.Combine(shots, $"hop-level-{name}.png")); }
            Run(1500);
            Check(g.Phase == "play" && !g.Layers.Any(l => l.Name.IndexOf("restart", StringComparison.OrdinalIgnoreCase) >= 0), "level 3: no RESTART button (2026-12-12)");
            var path = StuckPath(g.Spec.Board, g.State);
            Check(path != null, "level 3 has a way to get stuck");
            foreach (var d in path) { g.HopDir(d); Run(420); }
            Run(300);
            Check(g.Phase == "stuck" && g.BlitzCard == null, "stuck: no card yet");
            Run(1400);
            Check(g.BlitzCard == "save" && !g.Cards.Any(c => c.Visible), "1400 ms later: the rescue offer, not STUCK!");
            Run(500); Shot("rescue");
            Check(g.PressCard("NO THANKS"), "NO THANKS");
            Run(600);
            Check(g.BlitzCard == null && g.Cards.Any(c => c.Visible), "STUCK! comes up");
            Shot("stuck");
            Check(g.PressCard("RETRY"), "RETRY");
            Run(1500);
            Check(g.Phase == "play" && g.MovesMade == 0, "a new go");
            foreach (var d in path) { g.HopDir(d); Run(420); }
            Run(1800);
            Check(g.BlitzCard == "save", "stuck again: the rescue offer again");
            Check(g.PressCard("SAVE IT"), "SAVE IT (FREE: no ads in this build)");
            Run(500);
            Check(g.Phase == "play" && g.AdUsed && g.MovesMade < path.Count && g.BlitzCard == null, $"saved: hops taken back ({path.Count} → {g.MovesMade}), playing on");
            var rest = Engine.Search(g.Spec.Board, g.State, new SearchOptions { Limit = 300000 }).Path;
            Check(rest != null, "a full clear from there");
            foreach (var d in rest ?? new int[0]) { g.HopDir(d); Run(420); }
            Run(2000); Shot("won");
            var best = Levels.Record(profile).Best;
            Check(g.Phase == "won" && best.TryGetValue("3", out var b3) && Js.ToNumber(b3) == 2, $"won after a RETRY and a save (2 take-backs): ★★ (best {(best.TryGetValue("3", out var bb) ? Js.ToNumber(bb) : 0)})");
        }

        // ---- level 14, the living room's last: NEXT held at the kitchen's gate ----------------------------------------------
        foreach (int each in new[] { 1, 3 })
        {
            var tk = new Ticker(0);
            var profile = Program.Player();
            var bestMap = new Dictionary<string, object>();
            for (int lv = 1; lv <= 13; lv++) bestMap[lv.ToString()] = (double)each;
            profile["hop"] = new Dictionary<string, object> { ["seen"] = true, ["lv"] = 14.0, ["best"] = bestMap };
            var g = new HopLevel(832, 384, 14, cast, profile, tk);
            void Run(double ms) { double to = tk.Now + ms; while (tk.Now < to) { tk.Tick(Math.Min(tk.Now + 16, to)); g.Update(); } }
            void Shot(string name) { if (shots == null) return; g.Update(); System.IO.Directory.CreateDirectory(shots); Program.Render(Program.Screen(g), System.IO.Path.Combine(shots, $"hop-level-{name}.png")); }
            Run(1500);
            if (each == 1) Shot("hud");
            foreach (var d in g.Spec.Sol) { g.HopDir(d); Run(420); }
            Run(2600);
            int have = (int)Levels.StarsOf(Levels.Record(profile));
            Check(g.Phase == "won" && Levels.Record(profile).Lv == 15, $"level 14 won ({have} ★ in all, the kitchen asks {HopLevel.RoomGates(15)})");
            Check(g.PressCard("NEXT"), "NEXT");
            Run(700);
            if (each == 1)
            {
                Check(g.GateUp && g.Lv == 14, "too few ★: the gate card, still on level 14");
                Shot("gate");
                Check(g.PressCard("OK"), "OK");
                Run(400);
                Check(!g.GateUp && g.Lv == 14, "the gate card goes; the result card under it");
            }
            else
            {
                Check(!g.GateUp && g.Lv == 15, "enough ★: on to level 15 (the kitchen)");
                Run(900);
                Check(g.IntroUp && g.Cards.Any(c => c.Visible), "level 15 brings in ARROWS: its intro card 900 ms after LEVEL 15 (the board waiting)");
                Shot("intro");
                g.HopDir(1); Run(300);
                Check(g.MovesMade == 0, "no hops while it's up");
                Check(g.PressCard("GOT IT"), "GOT IT!");
                Run(400);
                Check(!g.IntroUp && HopHowTo.Introduced(profile, "arrows"), "it goes, and it's saved (hop.intro.arrows)");
                var again = new HopLevel(832, 384, 15, cast, profile, tk);
                Run(1500);
                Check(!again.IntroUp, "level 15 again: no intro card (once)");

                // HOW TO PLAY with the twists met (friends: past level 8; arrows: its intro shown), every twist's intro card,
                // and Blitz's card, each alone
                if (shots != null)
                {
                    Ticker.Default = tk;
                    void CardShot(Card c, string name)
                    {
                        c.Show();
                        double to = tk.Now + 900; while (tk.Now < to) tk.Tick(Math.Min(tk.Now + 16, to));
                        var sb = new StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"832\" height=\"384\" viewBox=\"0 0 832 384\"><rect width=\"832\" height=\"384\" fill=\"#c89060\"/>");
                        int n = 0;
                        c.Update();
                        foreach (var l in c.Layers()) Program.Card(sb, l, ref n);
                        sb.Append("</svg>");
                        Program.Render(sb.ToString(), System.IO.Path.Combine(shots, name + ".png"));
                    }
                    CardShot(SquishSquad.Ui.Cards.HowToCard.Build(832, 384, HopHowTo.Pages(profile), () => { }), "hop-rules");
                    foreach (var tw in Levels.TWIST_LIST) CardShot(HopHowTo.TwistCard(832, 384, tw, "Kitchen", () => { }), "hop-twist-" + tw.Key);
                    CardShot(HopHowTo.Blitz(832, 384, 7, () => { }, () => { }), "hop-blitz-card");
                }
            }
        }
        Console.WriteLine(_fails == 0 ? "levelflow: all ok" : $"levelflow: {_fails} FAILED");
        return _fails == 0 ? 0 : 1;
    }
}
