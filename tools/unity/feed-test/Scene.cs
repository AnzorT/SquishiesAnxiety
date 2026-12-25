// scene <dir> [key] [food] [ms,ms...]: Feed the Squad's card scene (2026-12-19, the user: "the kitchen minigame also needs
// its card image updated", from the actual in-game look, no HUD), the game played on the compiled rig as `video` plays
// it, on a screen of the card's shape (FEED_W x 384 dp, default 681: the card window's 1268 x 715) so the game lays
// itself out for it (FeedView.Layout). The script: the platter turned FEED_TURN plates by its arrows (a tap each; up:
// the foods go up; negative: down), then `food` pressed on its plate, held there (picked up) and carried to FEED_TO (x, y
// on the creature's 0-100 box), the finger kept there (it wants it: its feed_want<n>, its eyes on the food); FEED_GIVE
// ms: let go there then (it eats). <dir>/feed-<ms>.svg for each `ms` (from the start): the game's world only, as the
// game draws it: the kitchen, the platter with its plates and foods, the creature, the food in the hand. No back orb,
// meter, hint, note, counts or the platter's arrows, and no finger mark.
// The card (its defaults: mittens, sushi, a favourite, the platter turned 12 to pizza .. cupcake, held by the left
// cheek, 10 s in), cut a little closer than the screen (the creature bigger, the platter's left edge off):
//   dotnet run -c Release --project tools/unity/feed-test -- scene <dir>
//   node tools/unity/card-scenes/render.mjs <dir>/feed-10000.svg feed.png --box 60,33.8,621,350.2 --size 2536,1430
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Feed;
using SquishSquad.Ui.Screens;

static partial class Program
{
    // the pieces that are the game's world (FeedView's ids): the rest is its HUD
    static bool World(ScreenPiece p) =>
        p.Slot || p.Id == "feed bg" || p.Id == "feed platter" || p.Id.StartsWith("feed plate ", StringComparison.Ordinal) || p.Id.StartsWith("feed food ", StringComparison.Ordinal);

    static double EnvNum(string name, double dflt) => double.TryParse(Environment.GetEnvironmentVariable(name), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : dflt;

    static int Scene(string dir, string key, string food, double[] shots)
    {
        Directory.CreateDirectory(dir);
        using (var gz = new System.IO.Compression.GZipStream(File.OpenRead(Path.Combine(Res, "Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress))
        {
            var bundle = System.Text.Json.Nodes.JsonNode.Parse(gz).AsObject();
            if (!RigHost.Boot(p => bundle.TryGetPropertyValue(p, out var v) && v != null ? v.GetValue<string>() : null)) { Console.WriteLine(string.Join("\n", RigHost.BootErrors)); return 2; }
        }
        RigHost.Unguard();
        float W = (float)EnvNum("FEED_W", Math.Round(384 * 1268.0 / 715)), H = 384; const double Dt = 1000.0 / 60;
        double now = 0; var rig = new Live();
        var v = new FeedView(W, H, new[] { key }, key, null, ReadText, () => now) { Rig = rig };
        int f = Array.IndexOf(FoodLists.Foods, food);
        if (f < 0) { Console.WriteLine("no food " + food); return 2; }
        var to = (Environment.GetEnvironmentVariable("FEED_TO") ?? "26,56").Split(',').Select(s => double.Parse(s, CultureInfo.InvariantCulture)).ToArray();
        double tx = v.BoxX + to[0] / 100 * v.BoxS, ty = v.BoxY + to[1] / 100 * v.BoxS;
        int turn = (int)EnvNum("FEED_TURN", 12);
        double give = EnvNum("FEED_GIVE", -1);
        // the script (ms from the start): a moment standing, the arrow taps, the press, the carry, the hold
        var plan = new List<(double t, Action a)>();
        double t0 = 1500;
        for (int i = 0; i < Math.Abs(turn); i++, t0 += 480)
        {
            bool up = turn > 0; double ta = t0;
            plan.Add((ta, () => { var b = v.ArrowBox(up); v.Down(b.x + b.w / 2, b.y + b.h / 2); }));
            plan.Add((ta + 120, () => { var b = v.ArrowBox(up); v.Up(b.x + b.w / 2, b.y + b.h / 2); }));
        }
        t0 += 900;
        double sx = 0, sy = 0, fx = 0, fy = 0;
        plan.Add((t0, () => { (sx, sy) = v.SlotAt(f); fx = sx; fy = sy; v.Down((float)sx, (float)sy); }));
        const double CarryMs = 900; int n = (int)(CarryMs / Dt);
        for (int i = 1; i <= n; i++)
        {
            double u = (double)i / n, e = u < 0.5 ? 2 * u * u : 1 - Math.Pow(-2 * u + 2, 2) / 2;
            plan.Add((t0 + 300 + i * Dt, () => { fx = sx + (tx - sx) * e; fy = sy + (ty - sy) * e - Math.Sin(u * Math.PI) * 30; v.Move((float)fx, (float)fy); }));
        }
        if (give >= 0) plan.Add((give, () => v.Up((float)fx, (float)fy)));
        plan.Sort((p1, p2) => p1.t.CompareTo(p2.t));
        Console.WriteLine($"screen {W} x {H} dp; the creature's box {F(v.BoxX)},{F(v.BoxY)} {F(v.BoxS)}; {food} picked up at {t0:0} ms, carried to {F(tx)},{F(ty)} by {t0 + 300 + CarryMs:0} ms");
        string grain = "grain1024.png";   // (made next to the frames by render.mjs / frames.mjs)
        string kitchen = new Uri(Path.Combine(Res, "Feed/kitchen.png")).AbsoluteUri;
        Array.Sort(shots);
        int pi = 0, si = 0;
        for (now = 0; si < shots.Length; now += Dt)
        {
            while (pi < plan.Count && plan[pi].t <= now) plan[pi++].a();
            var pieces = v.Pieces();
            foreach (var p in pieces) if (p.Slot && rig.Id < 0) { rig.Key = p.SlotKey; rig.Id = RigHost.Mount(p.SlotKey); for (int i = 0; i < 20; i++) RigHost.Frame(16); rig.Play("idle"); }
            RigHost.Frame(Dt);
            if (now + Dt / 2 < shots[si]) continue;
            var svg = Compose(pieces.Where(World).ToList(), W, H, rig.Id >= 0 ? RigHost.Svg(rig.Id) : null, kitchen, grain, null);
            var file = Path.Combine(dir, $"feed-{shots[si]:0}.svg");
            File.WriteAllText(file, svg);
            Console.WriteLine($"{shots[si],6:0} ms: {rig.MoveNow()}{(v.Held >= 0 ? ", " + FoodLists.Foods[v.Held] + " held" : "")}{(v.Busy ? ", eating" : "")} -> {file}");
            si++;
        }
        return 0;
    }
}
