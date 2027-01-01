// dotnet run -c Release --project tools/unity/sort-test -- <capture dir> ["ms:x,y ..." taps]   (capture.mjs's output)
// dotnet run -c Release --project tools/unity/sort-test -- cards <capture dir>                   (cards.mjs: Cards.cs)
// dotnet run -c Release --project tools/unity/sort-test -- blitz <capture dir>                   (blitz.mjs: Blitz.cs)
// dotnet run -c Release --project tools/unity/sort-test -- geo                                    (every level's container)
// dotnet run -c Release --project tools/unity/sort-test -- doors <dir> [lv ...]                   (the doors' bins in play)
// dotnet run -c Release --project tools/unity/sort-test -- poster <out.png> [lv seed home [x y w]] (the park card's scene, Poster.cs)
// Plays the captured Squish Sort level with the Unity code (Games/Sort/SortLevel on the app's board, the clock stepped
// 16 ms a frame as capture.mjs stepped the page's, the same taps at the same moments), draws each moment's layers as
// Unity shows them (the exported page, every SVG / picture layer transformed and faded, each door projected with its
// perspective) with the reference rasteriser, and compares it with the app's screenshot of that moment.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using SquishSquad.Anim;
using SquishSquad.Games.Sort;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

static class Program
{
    public static string Root => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../"));
    public static string Res(string p) => Path.Combine(Root, "unity/Assets/Resources", p);

    static int Main(string[] args)
    {
        UiFont.ReadJson = n => File.ReadAllText(Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, new JsonSerializerOptions { IncludeFields = true });
        Card.LoadXml = n => File.ReadAllText(Res("Cards/" + n + ".xml"));
        Fx.LikeWeb = true;
        if (args[0] == "cards") return CardsTest.Run(args[1]);
        if (args[0] == "adcards") return AdCards.Run(args[1]);
        if (args[0] == "blitz") return BlitzTest.Run(args[1]);
        if (args[0] == "shots") return Shots(args[1]);
        if (args[0] == "hud") return HudShot.Run(args[1]);
        if (args[0] == "poster") return PosterScene.Run(args);
        if (args[0] == "newsflow") return NewsFlow.Run();
        if (args[0] == "twistshots") return TwistShots.Run(args.Length > 1 && !args[1].StartsWith("--") ? args[1] : null, args.Contains("--full"));
        if (args[0] == "geo") return Geo();
        if (args[0] == "launch") return LaunchTest.Run();
        if (args[0] == "doors") return Doors(args[1], args.Skip(2).Select(int.Parse).ToArray());
        return Level(args[0], args.Length > 1 ? args[1] : "");
    }

    // dotnet run ... -- shots <dir>: the Unity side alone at a few moments (a level, a Blitz run's countdown and first
    // round), to look at while the captures still follow the old page
    static int Shots(string dir)
    {
        Directory.CreateDirectory(dir);
        string bg = File.ReadAllText(Res("Sort/bg.xml"));
        var profile = new Dictionary<string, object> { ["coins"] = 100.0, ["gems"] = 600.0, ["sort"] = new Dictionary<string, object> { ["seen"] = true, ["lv"] = 12.0 } };
        foreach (var (name, blitz, at) in new[] { ("level", false, 2500.0), ("blitz-count", true, 1000.0), ("blitz-deal", true, 3200.0) })
        {
            var tk = new Ticker(0);
            Ticker.Default = tk;
            var level = blitz ? SortLevel.Blitz(832, 384, Data(), profile) : new SortLevel("fridge", 12, 832, 384, Data(), profile);
            // (the Unity-only cards of 2026-12-12 off: a twist's first card, Blitz's rules, the rescue)
            level.ShowTwists = false; level.ShowBlitzRules = false; level.Rescue = false;
            level.Start();
            level.Update();
            while (tk.Now < at) { tk.Tick(Math.Min(tk.Now + 16, at)); level.Update(); }
            var px = Render.Draw(bg, level.Layers, new SquishSquad.Ui.Blitz.ICardView[0], 2340, 1080);
            Png.Write(Path.Combine(dir, $"sort-{name}.png"), 2340, 1080, px);
        }
        return 0;
    }

    // dotnet run ... -- geo: every level's container on the 832 x 384 screen (and the A15's 796 x 360): its size, its
    // doors and how wide an open door's inside shows
    static int Geo()
    {
        foreach (var (sw, sh) in new[] { (832f, 384f), (796f, 360f) })
        {
            Console.WriteLine($"screen {sw} x {sh}");
            for (int lv = 1; lv <= Levels.LEVELS; lv++)
            {
                var tk = new Ticker(0);
                Ticker.Default = tk;
                var level = new SortLevel("fridge", lv, sw, sh, Data(), new Dictionary<string, object>());
                level.Start();
                level.Update();
                var g = level.Geo; var s = level.Spec;
                var m = SortModels.ModelOf("fridge", s.Model);
                var (dx, dy, dw, dh, hinge) = SortArt.DoorBox(m, g, 0);
                var v = new DoorView { W = dw, H = dh, Sign = hinge == "left" ? -1 : 1, Persp = g.Persp, Deg = (hinge == "left" ? -1 : 1) * g.Deg, T = g.T, Depth = g.T };
                var a = v.Map(0, dh / 2); var b = v.Map(dw, dh / 2);
                var bins = string.Join(" ", g.DoorSpots.Where(d => d.Door == 0).Select(d => $"{d.Scale:0.00}/{d.LipW:0}"));
                Console.WriteLine($"  lv {lv,2} {m.Key,-13} {s.Rows}x{s.Cols} spots {s.Rows * s.Cols,2}+{s.DoorSpots} count {s.Count,2} foods {s.Foods,2}+{s.DoorFoods}  S {g.S,3} dw {dw,4} dh {dh,4:0} T {g.T} Bd {g.Bd} deg {g.Deg}  inside shows {Math.Abs(b.X - a.X),5:0.0} dp  bins (scale/lip dp) {bins}  bx {g.Bx} area {sw - SortLevel.AreaX - level.TrayGeo.Tw - 20}");
            }
        }
        return 0;
    }

    // dotnet run ... -- doors <dir> [lv ...]: the doors' bins in play at a level of a one-door and a two-door fridge (or the
    // levels given), on a deal with squishies in door bins: the peek (and its sneaky swaps), the doors shutting, the
    // doors flying open, sorting with a squishy dragged over a door bin, a wrong one in a bin, and the win's doors shutting
    static int Doors(string dir, int[] lvs)
    {
        Directory.CreateDirectory(dir);
        string bg = File.ReadAllText(Res("Sort/bg.xml"));
        if (lvs.Length == 0) lvs = new[] { 12, 36 };
        foreach (int lv in lvs)
        {
            var profile = new Dictionary<string, object> { ["sort"] = new Dictionary<string, object> { ["seen"] = true, ["lv"] = (double)lv } };
            var data = Data();
            // a deal (seeded) with a squishy in a bin of every door, and one in the tray to drag
            BoardData board = null;
            var spec0 = Levels.LevelSpec(lv);
            var m = SortModels.ModelOf("fridge", spec0.Model);
            int shelf = spec0.Rows * spec0.Cols, per = Levels.BinsPerDoor(spec0.Rows);
            for (int seed = 1; seed < 5000 && board == null; seed++)
            {
                var rng = new System.Random(seed);
                var b = Board.MakeBoard(spec0, data.Pools["fridge"], rng.NextDouble, Props.Kinds);
                bool ok = true;
                for (int d = 0; d < m.Doors; d++) if (!b.Start.Keys.Any(i => i >= shelf + d * per && i < shelf + (d + 1) * per)) ok = false;
                if (!b.After.Values.Any(p => p.IsTray)) ok = false;
                if (spec0.Swaps > 0 && seed < 4000 && !b.Swaps.Any(p => (p[0] != null && p[0] >= shelf) || p[1] >= shelf)) ok = false;
                if (spec0.Mixed > 0 && seed < 3000 && !b.After.Values.Any(p => p.IsSlot && p.I >= shelf)) ok = false;
                if (ok) board = b;
            }
            if (board == null) { Console.WriteLine($"lv {lv}: no deal with a squishy in every door"); continue; }
            var tk = new Ticker(0);
            Ticker.Default = tk;
            var level = new SortLevel("fridge", lv, 832, 384, data, profile) { MakeBoardHook = _ => board };
            var rq = new System.Random(7);
            level.Random = rq.NextDouble;
            level.Start();
            level.Update();
            var g = level.Geo;
            Console.WriteLine($"lv {lv} {m.Key}: {level.Spec.Rows}x{level.Spec.Cols} + {g.DoorSpots.Length} door spots, swaps {level.Spec.Swaps} mixed {level.Spec.Mixed} decoys {level.Spec.Decoys}, start {string.Join(",", board.Start.Select(kv => kv.Key + ":" + kv.Value))}  swaps {string.Join(" ", board.Swaps.Select(p => p[0] + "-" + p[1]))}  after {string.Join(",", board.After.Select(kv => kv.Key + ":" + kv.Value.Kind + kv.Value.I))}  foods {string.Join(",", board.FoodBefore.Keys)} -> {string.Join(",", board.FoodAfter.Keys)}");
            void Step(double to) { while (tk.Now < to) { tk.Tick(Math.Min(tk.Now + 16, to)); level.Update(); } }
            void Until(string phase) { double end = tk.Now + 30000; while (level.Phase != phase && tk.Now < end) Step(tk.Now + 16); }
            void Shot(string name)
            {
                level.Update();
                var px = Render.Draw(bg, level.Layers, level.Cards, 2340, 1080);
                var f = Path.Combine(dir, $"lv{lv}-{name}.png");
                Png.Write(f, 2340, 1080, px);
                Console.WriteLine($"  {level.Phase,-6} {tk.Now,6:0} ms  {f}");
            }
            Until("peek");
            double peekAt = tk.Now;
            Step(tk.Now + 1200); Shot("a-peek");
            // a sneaky swap to or from a door bin, mid-hop
            for (int i = 0; i < board.Swaps.Count; i++)
            {
                var sw = board.Swaps[i];
                if (!((sw[0] != null && g.IsDoor(sw[0].Value)) || g.IsDoor(sw[1].Value))) continue;
                double at = peekAt + level.Spec.PeekMs - 450 - (board.Swaps.Count - i) * 820;
                if (at < tk.Now) continue;
                Step(at + 260); Shot($"a-swap-{sw[0]}-{sw[1]}");
                Step(at + 700); Shot($"a-swapped-{sw[0]}-{sw[1]}");
                break;
            }
            Until("close"); Step(tk.Now + 180); Shot("b-close-1"); Step(tk.Now + 90); Shot("b-close-2");
            Until("open"); Step(tk.Now + 120); Shot("c-open");
            Until("place"); Step(tk.Now + 900); Shot("d-place");
            // drag a squishy from the tray over its bin (one whose home is a door bin; else any, over an empty bin), then
            // let it go there
            var play = level.Play;
            var inTray = Enumerable.Range(0, board.Pieces.Count).Where(i => play.At[i].IsTray && board.Pieces[i].Home != null).ToList();
            int k = inTray.FirstOrDefault(i => g.IsDoor(board.Pieces[i].Home.Value), inTray[0]);
            int home = board.Pieces[k].Home.Value;
            int target = g.IsDoor(home) ? home : Enumerable.Range(g.Shelf, g.DoorSpots.Length).FirstOrDefault(i => !play.At.Values.Any(p => p.IsSlot && p.I == i) && !board.FoodAfter.ContainsKey(i), g.Shelf);
            var tc = SortGeometry.TrayCenter(level.TrayGeo, play.At[k].I);
            var sc = SortGeometry.SlotCenter(g, target);
            float ax = SortLevel.AreaX;
            level.Down(ax + tc.x, tc.y); level.Update();
            for (int i = 1; i <= 12; i++) { level.Move(ax + tc.x + (sc.x - tc.x) * i / 12f, tc.y + (sc.y + g.S * 0.42f - tc.y) * i / 12f); Step(tk.Now + 16); }
            Step(tk.Now + 120);
            Shot($"e-hover-spot{target}" + (target == home ? "-home" : "-wrong"));
            level.Up(ax + sc.x, sc.y + g.S * 0.42f); level.Update();
            Step(tk.Now + 260); Shot("f-dropped");
            Step(tk.Now + 1700); Shot("g-settled");
            // sort the rest (taps: the squishy, then its home), to the win's doors shutting
            for (int guard = 0; guard < 40 && level.Phase == "place"; guard++)
            {
                play = level.Play;
                var left = Enumerable.Range(0, board.Pieces.Count).Where(i => board.Pieces[i].Home != null && !play.Locked.Contains(i) && !play.Gone.Contains(i)).ToList();
                if (left.Count == 0) break;
                int kk = left[0];
                var at = play.At[kk];
                var from = at.IsTray ? SortGeometry.TrayCenter(level.TrayGeo, at.I) : SortGeometry.SlotCenter(g, at.I);
                var to = SortGeometry.SlotCenter(g, board.Pieces[kk].Home.Value);
                level.Down(ax + from.x, from.y); level.Update(); level.Up(ax + from.x, from.y); level.Update();
                Step(tk.Now + 200);
                level.Down(ax + to.x, to.y); level.Update(); level.Up(ax + to.x, to.y); level.Update();
                Step(tk.Now + 900);
            }
            Until("won"); Step(tk.Now + 600); Shot("h-win-1"); Step(tk.Now + 260); Shot("h-win-2");
            Console.WriteLine($"  mistakes {level.Mistakes}");
        }
        return 0;
    }

    public static SortData Data()
    {
        var d = new SortData
        {
            BackXml = File.ReadAllText(Res("Sort/back.xml")), BackLipXml = File.ReadAllText(Res("Hop/back-lip.xml")),
            BackTopXml = File.ReadAllText(Res("Hop/back-top.xml")), PauseTopXml = File.ReadAllText(Res("Hop/pause-top.xml")),
        };
        var props = JsonDocument.Parse(File.ReadAllText(Res("Sort/props.json"))).RootElement;
        foreach (var t in new[] { "fridge", "cupboard" }) d.Props[t] = props.GetProperty(t).EnumerateArray().Select(e => e.GetString()).ToList();
        var pools = JsonDocument.Parse(File.ReadAllText(Res("Sort/sort.json"))).RootElement;
        foreach (var t in new[] { "fridge", "cupboard" }) d.Pools[t] = pools.GetProperty(t).EnumerateArray().Select(e => new PoolEntry(e.GetProperty("id").GetString(), "Stack/art/" + e.GetProperty("file").GetString())).ToList();
        return d;
    }

    // the app's picture of a squishy: its bundled Stack cut-out (Preview.js), or none (about:blank)
    public static string Uri(string u)
    {
        var m = System.Text.RegularExpressions.Regex.Match(Uri2(u), @"assets/stack/(\w+)\.webp");
        return m.Success ? "Stack/art/" + m.Groups[1].Value : null;
    }
    static string Uri2(string u) => System.Net.WebUtility.UrlDecode(u ?? "");

    public static BoardData BoardOf(JsonElement b)
    {
        var d = new BoardData { Rows = b.GetProperty("rows").GetInt32(), Cols = b.GetProperty("cols").GetInt32(), Slots = b.GetProperty("slots").GetInt32(), TrayCap = b.GetProperty("trayCap").GetInt32() };
        foreach (var p in b.GetProperty("pieces").EnumerateArray())
            d.Pieces.Add(new Piece { Id = p.GetProperty("id").GetString(), Uri = Uri(p.GetProperty("uri").GetString()), Home = p.TryGetProperty("home", out var h) && h.ValueKind == JsonValueKind.Number ? h.GetInt32() : (int?)null });
        foreach (var kv in b.GetProperty("start").EnumerateObject()) d.Start[int.Parse(kv.Name)] = kv.Value.GetInt32();
        foreach (var s in b.GetProperty("swaps").EnumerateArray()) d.Swaps.Add(s.EnumerateArray().Select(v => v.ValueKind == JsonValueKind.Number ? v.GetInt32() : (int?)null).ToArray());
        foreach (var kv in b.GetProperty("after").EnumerateObject()) d.After[int.Parse(kv.Name)] = new Place(kv.Value.GetProperty("kind").GetString(), kv.Value.GetProperty("i").GetInt32());
        foreach (var kv in b.GetProperty("foodBefore").EnumerateObject()) d.FoodBefore[int.Parse(kv.Name)] = kv.Value.GetInt32();
        foreach (var kv in b.GetProperty("foodAfter").EnumerateObject()) d.FoodAfter[int.Parse(kv.Name)] = kv.Value.GetInt32();
        return d;
    }

    static int Level(string dir, string tapsArg)
    {
        var st = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "state.json"))).RootElement;
        var tk = new Ticker(0);
        Ticker.Default = tk;
        // Preview.js's player: sort { seen, lv: 12 } (the fridge's record starts at level 1, skill 0)
        var profile = new Dictionary<string, object> { ["sort"] = new Dictionary<string, object> { ["seen"] = true, ["lv"] = 12.0 } };
        // the boards the app dealt, in order (capture.mjs boards.json; the first one only in state.json)
        var boards = new List<BoardData> { BoardOf(st.GetProperty("board")) };
        var bf = Path.Combine(dir, "boards.json");
        if (File.Exists(bf)) boards = JsonDocument.Parse(File.ReadAllText(bf)).RootElement.EnumerateArray().Select(BoardOf).ToList();
        int dealt = 0;
        var level = new SortLevel(st.GetProperty("theme").GetString(), st.GetProperty("lv").GetInt32(), 832, 384, Data(), profile) { MakeBoardHook = _ => boards[Math.Min(dealt++, boards.Count - 1)], ShowTwists = false, Rescue = false };   // (the app has no twist or rescue cards)
        var rf = Path.Combine(dir, "randoms.json");
        if (File.Exists(rf))
        {
            var q = new Queue<double>(JsonDocument.Parse(File.ReadAllText(rf)).RootElement.EnumerateArray().Select(e => e.GetDouble()));
            level.Random = () => q.Count > 0 ? q.Dequeue() : 0.5;
        }
        level.Start();
        level.Update();
        // the sizes the app worked out
        var g = st.GetProperty("g"); var tg = st.GetProperty("tg");
        var ours = level.Geo;
        Console.WriteLine($"S {ours.S}/{g.GetProperty("S").GetDouble()}  bx {ours.Bx}/{g.GetProperty("bx").GetDouble()}  by {ours.By}/{g.GetProperty("by").GetDouble()}  deg {ours.Deg}/{g.GetProperty("deg").GetDouble()}  tray {level.TrayGeo.Tx},{level.TrayGeo.Ty} {level.TrayGeo.Cell}/{tg.GetProperty("tx").GetDouble()},{tg.GetProperty("ty").GetDouble()} {tg.GetProperty("cell").GetDouble()}  peek {level.Spec.PeekMs}/{st.GetProperty("spec").GetProperty("peekMs").GetDouble()}");
        // the taps, as capture.mjs plays them (a tap: down, up 60 ms later; a drag: 8 moves 20 ms apart, up at 200)
        var events = new List<(double ms, int order, Action act)>();
        foreach (var s in tapsArg.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = s.Split(':'); double ms = double.Parse(parts[0]);
            var ab = parts[1].Split('>');
            float[] P(string q) => q.Split(',').Select(float.Parse).ToArray();
            var a = P(ab[0]); var b = ab.Length > 1 ? P(ab[1]) : null;
            events.Add((ms, 0, () => level.Down(a[0], a[1])));
            if (b != null) for (int k = 1; k <= 8; k++) { int kk = k; events.Add((ms + k * 20, 0, () => level.Move(a[0] + (b[0] - a[0]) * kk / 8, a[1] + (b[1] - a[1]) * kk / 8))); }
            var end = b ?? a;
            events.Add((ms + (b != null ? 200 : 60), 0, () => { if (b == null) level.Move(end[0], end[1]); level.Up(end[0], end[1]); }));
        }
        foreach (var f in Directory.GetFiles(dir, "app-*.png"))
        {
            var ms = double.Parse(Path.GetFileNameWithoutExtension(f).Substring(4));
            events.Add((ms, 1, null));
        }
        events.Sort((x, y) => x.ms != y.ms ? x.ms.CompareTo(y.ms) : x.order.CompareTo(y.order));
        string bg = File.ReadAllText(Res("Sort/bg.xml"));
        foreach (var e in events)
        {
            while (tk.Now < e.ms) { tk.Tick(Math.Min(tk.Now + 16, e.ms)); level.Update(); }
            if (e.act != null) { e.act(); level.Update(); continue; }
            level.Update();
            var name = Path.Combine(dir, $"unity-{e.ms}");
            var app = Path.Combine(dir, $"app-{e.ms}.png");
            var (visible, total) = Render.Compare(bg, level.Layers, level.Cards, app, name + ".png", Path.Combine(dir, $"diff-{e.ms}.png"));
            Console.WriteLine($"{level.Phase,-7} {e.ms,6} ms: {visible,6} of {total} px differ visibly ({100.0 * visible / total:0.00} %)");
            // (where the open cards' buttons are, to tap them in a capture)
            foreach (var c in level.Cards) foreach (var b in c.Buttons) { var p = b.Face.Transform.Apply(new Vec2(b.W / 2, b.H / 2)); Console.WriteLine($"    {b.Look.Label} at {p.X:0},{p.Y:0}"); }
        }
        return 0;
    }
}
