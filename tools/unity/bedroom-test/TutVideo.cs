// `tutvideo <dir>` (2026-12-16): Shh! Sleepover as the first-run tutorial's step 7 plays it (App/Tutorial.cs), for its
// film: Mittens alone (Sleep 25, the 1-player bed), BEDROOM GAMES and WHO'S SLEEPING OVER? as stills (games.svg,
// pick.svg), then from the hub on every frame (play/NNNNN.svg, 30 a second): the hub, PICK A DIFFICULTY, EASY's card
// (held while the guide talks), the night played by the careful player, its result. events.txt: when each came (ms
// into play/); boxes.txt: where the tutorial points (SleepFlowView.BoxOf, dp).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using SquishSquad.Anim;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Sleep;

static partial class Program
{
    static int TutVideo(string dir)
    {
        BootRig();
        Directory.CreateDirectory(Path.Combine(dir, "play"));
        foreach (var f in Directory.GetFiles(Path.Combine(dir, "play"), "*.svg")) File.Delete(f);
        double now = 1000; var tk = new Ticker(now); Ticker.Default = tk;
        string rec = "";
        var en = new Dictionary<string, double> { ["mittens"] = 25 };
        ResetRigs();
        var v = new SleepFlowView(W, H, new[] { "mittens" }, () => now)
        {
            Energy = k => en.TryGetValue(k, out var e) ? e : 70, Unlocked = true, Cap = 1, LoadRecord = () => rec, SaveRecord = s => rec = s,
            Rested = (keys, gain) => { foreach (var k in keys) en[k] = Math.Min(100, en[k] + gain); },
        };
        v.Open(SleepFlowView.Page.Games);
        var boxes = new List<string>(); var events = new List<string>();
        string F(double x) => x.ToString("0.###", CultureInfo.InvariantCulture);
        void Box(string what) { var b = v.BoxOf(what); if (b.HasValue) boxes.Add(what + " " + F(b.Value.x) + " " + F(b.Value.y) + " " + F(b.Value.w) + " " + F(b.Value.h)); else Console.WriteLine("  no box " + what); }
        int frame = 0; bool rec0 = false;
        void Step()
        {
            now += 33.3; tk.Tick(now);
            var p = v.Pieces(); SyncRigs(p); RigHost.Frame(33.3);
            if (rec0) { File.WriteAllText(Path.Combine(dir, "play", frame.ToString("00000") + ".svg"), Compose(p, W, H)); frame++; }
        }
        void Run(double ms) { for (double t = 0; t < ms; t += 33.3) Step(); }
        void Ev(string what) { events.Add(F(frame * 33.3) + " " + what); Console.WriteLine("  " + F(frame * 33.3) + " ms: " + what); }
        void Still(string name) { now += 16; tk.Tick(now); var p = v.Pieces(); SyncRigs(p); RigHost.Frame(16); File.WriteAllText(Path.Combine(dir, name + ".svg"), Compose(p, W, H)); }

        Run(300); Still("games"); Box("card");
        v.TestGo(SleepFlowView.Page.Pick); Run(1200); Still("pick"); Box("tile:mittens"); Box("go");
        Console.WriteLine("picked: " + string.Join(",", v.Picked));
        rec0 = true;
        v.TestGo(SleepFlowView.Page.Hub); Ev("hub");
        Run(1500); Box("regular"); Run(1100);
        v.TestGo(SleepFlowView.Page.Levels); Ev("levels"); Box("easy"); Run(2600);
        v.TestRegular(SleepDiff.Easy); Ev("intro"); Box("play"); Run(9500);
        v.TestPlay(); Ev("play");
        var g = v.Game;
        // the careful player, a person: a moment before the first hold
        double p0 = now;
        for (int f = 0; f < 30 * 90 && v.Now == SleepFlowView.Page.Play; f++) { g.Hold = now - p0 > 1200 && Careful(g); Step(); }
        Ev("result: " + g.G.Over + ", " + v.Stars + " stars"); Box("again"); Box("harder");
        Run(7000); Ev("end");
        File.WriteAllText(Path.Combine(dir, "boxes.txt"), string.Join("\n", boxes) + "\n");
        File.WriteAllText(Path.Combine(dir, "events.txt"), string.Join("\n", events) + "\n");
        Console.WriteLine(frame + " frames; boxes: " + string.Join(" | ", boxes) + "; mittens' sleep " + F(en["mittens"]));
        return v.Now == SleepFlowView.Page.Result && v.Stars > 0 ? 0 : 1;
    }
}
