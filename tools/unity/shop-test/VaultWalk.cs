// The treasure vault's walk (VaultView, 2026-12-05) on a virtual clock, frames 16 ms apart:
//
//   dotnet run -c Release --project tools/unity/shop-test -- vaultwalk [dir] [every ms]
//
// the coin's way along the trail for a smash ready fast, ready late, ready fast with one slow frame (300 ms), and never
// ready; for each, the coin's biggest step in a frame (no jump: at most a 34 ms step, as fast as the walk goes), when it
// reaches the X and when the vault is done. With `dir`: the frames as pictures too (vault-<case>-<ms>.png).
using System;
using System.Collections.Generic;
using System.IO;
using SquishSquad.Anim;
using SquishSquad.Screens;
using SquishSquad.Ui.Screens;

static partial class Program
{
    static int VaultWalk(string dir, double every)
    {
        if (dir != null) Directory.CreateDirectory(dir);
        int fail = 0;
        // (the walk's fastest step a 16 ms frame: its even pace, 1 / (1 - 0.15) of the way per WALK_MS)
        double pace = 16 / VaultView.WALK_MS / 0.85;
        var cases = new (string name, double partAt, double readyAt, double slowAt)[]
        {
            ("fast", 40, 300, -1),        // drawn at once, the answer in 0.3 s
            ("late", 40, 3200, -1),       // the answer in 3.2 s
            ("hitch", 40, 300, 700),      // a 300 ms frame mid-walk
            ("never", 40, 1e9, -1),       // no answer (ChestOpening stops waiting at 10 s)
        };
        foreach (var (name, partAt, readyAt, slowAt) in cases)
        {
            var t = new Ticker(0);
            Ticker.Default = t;
            var v = new VaultView(W, H, t, null, 1);
            double now = 0, prev = 0, maxStep = 0, maxAt = 0, atX = -1, done = -1, nextShot = 0;
            bool part = false, ready = false, back = false;
            var marks = new List<string>();
            while (now < 8000 && done < 0)
            {
                now += slowAt > 0 && now < slowAt && now + 16 >= slowAt ? 300 : 16;
                t.Tick(now);
                if (!part && now >= partAt) { v.Loading(0.5); part = true; }
                if (!ready && now >= readyAt) { v.Loading(1); v.Ready(); ready = true; }
                var pieces = v.Pieces();
                double p = v.Progress, step = p - prev;
                if (step < -1e-9) back = true;
                if (step > maxStep) { maxStep = step; maxAt = now; }
                prev = p;
                if (atX < 0 && p >= 1) atX = now;
                if (v.Done) done = now;
                if (now >= nextShot)
                {
                    marks.Add($"{now:0}:{p:0.00}");
                    if (dir != null) Png.Write(Path.Combine(dir, $"vault-{name}-{now:0000}.png"), (int)W, (int)H, Draw(Pieces.Compose(pieces, W, H), (int)W, (int)H));
                    nextShot += every;
                }
            }
            bool jump = maxStep > pace * 34 / 16 + 1e-6;
            Console.WriteLine($"{name,-6} at the X {(atX < 0 ? "never" : atX.ToString("0") + " ms")}, done {(done < 0 ? "no" : done.ToString("0") + " ms")}; biggest step {maxStep * 100:0.00} % of the way (at {maxAt:0} ms; the walk's pace {pace * 100:0.00} % a frame){(jump ? "  JUMP" : "")}{(back ? "  BACKWARDS" : "")}");
            Console.WriteLine("       " + string.Join(" ", marks));
            if (jump || back) fail++;
            if (name == "fast" && (atX < 0 || atX > VaultView.WALK_MS + 100)) { Console.WriteLine("       fast: not the regular walk"); fail++; }
            if (name == "never" && atX >= 0) { Console.WriteLine("       never: reached the X without the smash"); fail++; }
            if (name == "late" && atX < readyAt) { Console.WriteLine("       late: at the X before the smash was ready"); fail++; }
        }
        Console.WriteLine(fail == 0 ? "vault walk: ok" : $"vault walk: {fail} failed");
        return fail == 0 ? 0 : 1;
    }
}
