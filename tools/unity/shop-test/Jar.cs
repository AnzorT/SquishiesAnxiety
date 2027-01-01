// The gem jar broken (2026-12-08) on a virtual clock, frames 16 ms apart:
//
//   dotnet run -c Release --project tools/unity/shop-test -- jarframes [dir] [gems]
//
// ChestOpening as the Shop opens it for a jar bought (ChestRequest { Group "jar", JarGems, Grant }): "To the crystal cave"
// until it's done, then the jar tapped 16 times round its middle 150 ms apart (the last tap shatters it), the reveal
// (1.7 s after the KO), COLLECT tapped. Pictures at set moments in `dir` (default shop-jar; `-`: none, the numbers only):
// jar-<ms>-<what>.png, 1664 x 768 (2 px a dp; JAR_PX: that wide). Then what each frame draws again (the pieces whose markup changed: how many, their markup's size,
// their area on the screen) from the first tap to the reveal, the jar's against a Common chest's smash on the same
// taps: the work the phone's frame does besides what's already drawn.
//
// JAR_SHOTS=<start of a name>[,...]: only those moments' pictures (vault, jar, crack, shatter, reveal), so the parts can
// be drawn side by side.
//
// For a moving picture (2026-12-08, the web page that plays the opening): JAR_EVERY=<ms> writes a frame every <ms>
// (frame-<n>.png) instead of the set moments, JAR_TAP=<ms> spaces the taps (default 150), and
// frames.json says which frame each tap, the vault's end and the reveal fall on.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Screens;
using SquishSquad.Ui.Screens;

static partial class Program
{
    static int JarFrames(string dir, double gems)
    {
        if (dir == "-") dir = null; else Directory.CreateDirectory(dir);
        ChestSmashView.LiveHero = _ => false;
        int fail = 0;
        var jar = Smash(dir, true, gems, out var jarCost, ref fail);
        // (CHEST_DIR=<dir>: the chest's pictures too; CHEST_WHOLE=1: drawn as one picture a frame, as before 2026-12-10;
        // CHEST_SIZE / CHEST_FINAL: its rarity and what its first tap upgrades it to, default common)
        string chestDir = Environment.GetEnvironmentVariable("CHEST_DIR");
        if (!string.IsNullOrEmpty(chestDir)) Directory.CreateDirectory(chestDir); else chestDir = null;
        var chest = Smash(chestDir, false, gems, out var chestCost, ref fail);
        Console.WriteLine();
        Console.WriteLine("drawn again a frame, first tap to the reveal (16 ms frames):");
        Console.WriteLine("                frames  redrawing  pieces/frame (max)  markup KB/frame (max)  area/frame (max, screens)");
        foreach (var (name, c) in new[] { ("gem jar", jarCost), ("Common chest", chestCost) })
        {
            Console.WriteLine($"  {name,-13} {c.Frames,6}  {c.Busy,9}  {c.Pieces / Math.Max(1, c.Frames),8:0.0} ({c.MaxPieces,3})  {c.Kb / Math.Max(1, c.Frames),11:0.0} ({c.MaxKb,6:0.0})  {c.Area / Math.Max(1, c.Frames),10:0.00} ({c.MaxArea:0.00})");
            Console.WriteLine("                by piece, KB a frame: " + string.Join(", ", c.ByPiece.OrderByDescending(kv => kv.Value).Take(6).Select(kv => $"{kv.Key} {kv.Value / Math.Max(1, c.Frames):0.0}")));
            Console.WriteLine("                particles a frame: " + string.Join(", ", c.Particles.OrderByDescending(kv => kv.Value).Select(kv => $"{kv.Key} {kv.Value / Math.Max(1, c.Frames):0.0}")));
        }
        Console.WriteLine(fail == 0 ? "gem jar: ok" : $"gem jar: {fail} failed");
        return fail == 0 ? 0 : 1;
    }

    //   dotnet run -c Release --project tools/unity/shop-test -- packframes [dir] [pack,...]
    // The same for the gem packs (2026-12-26): each smashed in the crystal cave with as many taps as it has HP, its pictures
    // in `dir`/<pack> (`-`: none), what it draws again against the gem jar's.
    static readonly (string group, string name, double gems, bool twice)[] PACKS6 =
    {
        ("gemhandful", "Handful", 160, true), ("gempouch", "Pouch", 500, false), ("gembag", "Bag", 1300, false),
        ("gemtreasure", "Treasure", 6000, true), ("gemvault", "Vault", 8000, false), ("gemmountain", "Mountain", 36000, true),
        // the Coins tab's (2026-12-27)
        ("coinpot", "Pot of Gold", 500, false), ("coinbarrel", "Pirate Barrel", 2250, false), ("coinvault", "Gold Vault", 6250, false),
    };
    // (its name on the command line and its folder: "handful" … , "coinpot" …)
    static string PackKey(string group) => group.StartsWith("gem") ? group.Substring(3) : group;
    static int PackFrames(string dir, string only)
    {
        if (dir == "-") dir = null;
        ChestSmashView.LiveHero = _ => false;
        int fail = 0;
        var rows = new List<(string, Cost)>();
        if (only == null) { Smash(null, true, 1500, out var jar, ref fail); rows.Add(("gem jar", jar)); }
        foreach (var p in PACKS6)
        {
            if (only != null && !only.Split(',').Contains(PackKey(p.group))) continue;
            string d = dir == null ? null : Path.Combine(dir, PackKey(p.group));
            if (d != null) Directory.CreateDirectory(d);
            var o = Smash(d, true, p.gems, out var c, ref fail, p.group, p.name, p.twice);
            rows.Add((p.name, c));
        }
        Console.WriteLine("drawn again a frame, first tap to the reveal (16 ms frames):");
        foreach (var (name, c) in rows)
            Console.WriteLine($"  {name,-9} {c.Frames,4} frames, {c.Pieces / Math.Max(1, c.Frames),4:0.0} pieces ({c.MaxPieces,2} at most), {c.Kb / Math.Max(1, c.Frames),5:0.0} KB ({c.MaxKb,5:0.0}), {c.Area / Math.Max(1, c.Frames),5:0.00} screens ({c.MaxArea:0.00}), {c.Up,3} pieces up at most");
        Console.WriteLine(fail == 0 ? "packframes: all right" : $"packframes: {fail} failed");
        return fail == 0 ? 0 : 1;
    }

    //   dotnet run -c Release --project tools/unity/shop-test -- chestsmash [group,...]
    // Every group's five chests (2026-12-28), each smashed to its reveal: its parts all come off, nothing throws.
    static int ChestSmash(string only)
    {
        ChestSmashView.LiveHero = _ => false;
        int fail = 0, n = 0;
        foreach (var g in new[] { "snack", "fruit", "ocean", "pet", "forest", "sky", "dream", "bakery", "heroes", "elemental", "spooky" })
            foreach (var size in new[] { "common", "rare", "epic", "legendary", "set" })
            {
                if (only != null && !only.Split(',').Contains(g)) continue;
                ChestGroup = g; Environment.SetEnvironmentVariable("CHEST_SIZE", size);
                Smash(null, false, 0, out _, ref fail); n++;
            }
        Console.WriteLine(fail == 0 ? $"chestsmash: {n} chests, all right" : $"chestsmash: {fail} failed");
        return fail == 0 ? 0 : 1;
    }

    static string ChestGroup = "pet";
    static string ChestSize => Environment.GetEnvironmentVariable("CHEST_SIZE") ?? "common";

    sealed class Cost { public int Frames, Busy, Pieces, MaxPieces, Up; public double Kb, MaxKb, Area, MaxArea; public readonly Dictionary<string, double> ByPiece = new Dictionary<string, double>(), Particles = new Dictionary<string, double>(); }

    // One opening, tapped through. `dir` null: no pictures (the chest, for the costs only).
    static ChestOpening Smash(string dir, bool isJar, double gems, out Cost cost, ref int fail, string pack = null, string packName = null, bool twice = false)
    {
        var t = new Ticker(0);
        Ticker.Default = t;
        var grant = new Dictionary<string, object> { ["granted"] = "gems", ["gems"] = gems, ["offer"] = "jar" };
        if (pack != null) { grant.Remove("offer"); if (pack.StartsWith("coin")) grant = new Dictionary<string, object> { ["granted"] = "coins", ["coins"] = gems }; else grant["doubled"] = twice; }
        var req = pack != null ? new ChestRequest { Group = pack, Size = "common", PackName = packName, JarGems = gems, Grant = grant } : isJar
            ? new ChestRequest { Group = "jar", Size = "common", JarGems = gems, Grant = grant }
            : new ChestRequest { Group = ChestGroup, Size = ChestSize, Rolled = new List<IDictionary<string, object>> { new Dictionary<string, object> { ["group"] = ChestGroup, ["size"] = ChestSize, ["final"] = Environment.GetEnvironmentVariable("CHEST_FINAL") ?? ChestSize, ["id"] = "1", ["rar"] = 0.0, ["isNew"] = false, ["copies"] = 3.0, ["need"] = 5.0, ["coins"] = 0.0, ["dupeCoins"] = 0.0 } } };
        var o = new ChestOpening(req, W, H, t, null, new XorShift(7).Next);
        if (!isJar && Environment.GetEnvironmentVariable("CHEST_WHOLE") == "1") o.Smash.S.Split = false;
        IDictionary<string, object> collected = null;
        o.OnCollected = r => collected = r;
        var c = cost = new Cost();
        var last = new Dictionary<string, string>();
        var shots = new List<(double at, string what)>();
        var only = Environment.GetEnvironmentVariable("JAR_SHOTS")?.Split(',');
        void Shot(double at, string what) { if (only == null || only.Any(o1 => what.StartsWith(o1))) shots.Add((at, what)); }
        Shot(200, "vault");
        Shot(1000, "vault");
        Shot(2200, "vault");   // (the coin at the X: the vault is done ~2.5 s in)
        double now = 0, vaultGone = -1, firstTap = -1, lastTap = -1, revealAt = -1, collectAt = -1;
        int taps = 0;
        // (a chest: its HP by rarity, ChestSmashView.cs rarityHp)
        int TAPS = pack != null ? (int)ChestSmashView.PackHp(pack) : isJar ? 16 : new Dictionary<string, int> { ["common"] = 16, ["rare"] = 20, ["epic"] = 30, ["legendary"] = 40, ["set"] = 50 }[ChestSize];
        double every = double.TryParse(Environment.GetEnvironmentVariable("JAR_EVERY"), out var ev) ? ev : 0;
        double tapGap = double.TryParse(Environment.GetEnvironmentVariable("JAR_TAP"), out var tg) ? tg : 150;
        int px = int.TryParse(Environment.GetEnvironmentVariable("JAR_PX"), out var pw) ? pw : 1664, py = (int)Math.Round(px * (double)H / W);
        int frame = 0; double nextFrame = 0;
        var tapFrames = new List<int>(); int vaultFrame = -1, revealFrame = -1;
        while (now < 30000 && !o.Finished)
        {
            now += 16;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            t.Tick(now);
            double tickMs = sw.Elapsed.TotalMilliseconds;
            var pieces = o.Pieces();
            if (Environment.GetEnvironmentVariable("CHEST_TIMING") == "1" && sw.Elapsed.TotalMilliseconds > 4) Console.WriteLine($"  slow frame at {now} ms: tick {tickMs:0.0} ms, pieces {sw.Elapsed.TotalMilliseconds - tickMs:0.0} ms");
            // what this frame draws again
            if (firstTap >= 0 && revealAt < 0)
            {
                int n = 0; double kb = 0, area = 0;
                foreach (var p in pieces)
                {
                    if (p.Slot || p.Opacity <= 0) continue;
                    var m = p.Svg ?? p.Picture ?? "";
                    if (last.TryGetValue(p.Id, out var was) && was == m) continue;
                    last[p.Id] = m;
                    if (p.Picture != null) continue;   // (a picture: shown, not drawn)
                    n++; kb += m.Length / 1024.0;
                    // (by kind: the shards' ids without their numbers)
                    var kind = new string(p.Id.Where(ch => !char.IsDigit(ch)).ToArray());
                    c.ByPiece[kind] = (c.ByPiece.TryGetValue(kind, out var k0) ? k0 : 0) + m.Length / 1024.0;
                    var tr = p.Transform;
                    area += Math.Abs(tr.A * tr.D - tr.B * tr.C) * p.W * p.H / (W * H);
                }
                foreach (var q in o.Smash.S.Pt) c.Particles[q.Type] = (c.Particles.TryGetValue(q.Type, out var q0) ? q0 : 0) + 1;
                c.Frames++; if (n > 0) c.Busy++;
                c.Pieces += n; c.MaxPieces = Math.Max(c.MaxPieces, n); c.Up = Math.Max(c.Up, pieces.Count);
                c.Kb += kb; c.MaxKb = Math.Max(c.MaxKb, kb);
                c.Area += area; c.MaxArea = Math.Max(c.MaxArea, area);
            }
            else foreach (var p in pieces) last[p.Id] = p.Svg ?? p.Picture ?? "";

            if (vaultGone < 0 && !o.VaultUp)
            {
                vaultGone = now; vaultFrame = frame;
                Shot(now + 300, "jar");
                firstTap = now + 500;
            }
            if (firstTap >= 0 && taps < TAPS && now >= firstTap + taps * tapGap)
            {
                // round the jar's middle (as the page's hits): its foot at (Gx, Gy), its middle ~90 model units up
                var e = o.Smash.S;
                float x = (float)(e.Gx + new[] { 0, -16, 14, -8, 10 }[taps % 5]), y = (float)(e.Gy - 90 * e.S + new[] { 0, -10, 8, 4, -6 }[taps % 5]);
                var tw = System.Diagnostics.Stopwatch.StartNew();
                o.Down(x, y); o.Up(x, y);
                if (Environment.GetEnvironmentVariable("CHEST_TIMING") == "1") Console.WriteLine($"  tap {taps + 1} at {now} ms: {tw.Elapsed.TotalMilliseconds:0.0} ms");
                taps++; tapFrames.Add(frame);
                if (pack != null ? taps == TAPS / 3 || taps == TAPS * 2 / 3 || taps == TAPS - 1 : taps == 5 || taps == 10 || taps == 15) Shot(now + 64, $"crack{taps:00}");
                if (taps == TAPS)
                {
                    lastTap = now;
                    foreach (var d in pack == "gemmountain" ? new[] { 100, 500, 900, 1250, 1400, 1700, 2200 } : pack == "coinvault" ? new[] { 350, 1200, 2200, 3200, 4200, 5200, 6200, 7000 } : new[] { 32, 100, 200, 350, 600, 1000 }) Shot(now + d, $"shatter+{d}");
                }
            }
            if (revealAt < 0 && o.Smash.Revealed)
            {
                revealAt = now; revealFrame = frame;
                foreach (var d in new[] { 120, 350, 550, 750, 1200, 2200 }) Shot(now + d, $"reveal+{d}");
                collectAt = now + 2600;
            }
            if (collectAt > 0 && now >= collectAt)
            {
                var b = o.Smash.CollectBox;
                o.Down(b.X + b.W / 2, b.Y + b.H / 2); o.Up(b.X + b.W / 2, b.Y + b.H / 2);
                collectAt = -1;
            }
            if (dir != null && every > 0)
            {
                if (now >= nextFrame)
                {
                    Png.Write(Path.Combine(dir, $"frame-{frame:0000}.png"), px, py, Draw(Pieces.Compose(pieces, W, H), px, py));
                    frame++; nextFrame += every;
                }
            }
            else if (dir != null)
                foreach (var s in shots.Where(s => s.at > now - 16 && s.at <= now).ToList())
                {
                    var f = Path.Combine(dir, $"jar-{now:00000}-{s.what}.png");
                    Png.Write(f, px, py, Draw(Pieces.Compose(pieces, W, H), px, py));
                    Console.WriteLine(Path.GetFullPath(f));
                }
        }
        if (dir != null && every > 0)
            File.WriteAllText(Path.Combine(dir, "frames.json"), $"{{\"every\": {every}, \"frames\": {frame}, \"w\": {px}, \"h\": {py}, \"vault\": {vaultFrame}, \"taps\": [{string.Join(", ", tapFrames)}], \"reveal\": {revealFrame}}}");
        string name = pack != null ? packName : isJar ? "gem jar" : $"{ChestGroup} {ChestSize} chest";
        Console.WriteLine($"{name}: vault done {vaultGone:0} ms, last tap {lastTap:0} ms, reveal {revealAt:0} ms ({revealAt - lastTap:0} ms after), finished {(o.Finished ? now.ToString("0") + " ms" : "no")}");
        if (vaultGone < 0 || revealAt < 0 || !o.Finished) { Console.WriteLine($"  {name}: didn't get through"); fail++; }
        if (pack != null && (!ReferenceEquals(collected, grant) || taps != TAPS)) { Console.WriteLine($"  {packName}: {taps} taps, collected {(collected == null ? "nothing" : "another answer")}"); fail++; }
        if (isJar && (collected == null || Prof.Str(Prof.Get(collected, "granted")) != (pack != null && pack.StartsWith("coin") ? "coins" : "gems"))) { Console.WriteLine($"  {name}: COLLECT didn't hand on the purchase's answer"); fail++; }
        return o;
    }
}
