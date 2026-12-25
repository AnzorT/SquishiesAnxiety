// The kitchen feeding game off Unity (Games/Feed/FoodLists.cs, FeedView.cs):
//   dotnet run -c Release --project tools/unity/feed-test -- check          the food lists and the game's rules, on a
//                                                                          stand-in rig that writes down what it's told
//   dotnet run -c Release --project tools/unity/feed-test -- alloc          the bytes a frame allocates (holding a food,
//                                                                          moving it; OPTIMIZATION.md: 0)
//   dotnet run -c Release --project tools/unity/feed-test -- video <dir> [key] [food,food]   a played session on the compiled rig (Creatures/Js:
//                                                                          the creature as Unity draws it): <dir>/f-NNNN.svg, a frame
//                                                                          every 33 ms; tools/unity/feed-test/frames.mjs draws them
//   dotnet run -c Release --project tools/unity/feed-test -- scene <dir> [key] [food] [ms,ms]   the card's scene: the game's
//                                                                          world only, on the card's shape (Scene.cs)
//   dotnet run -c Release --project tools/unity/feed-test -- howto <dir>    HOW TO PLAY over WHO'S HUNGRY? and the game, at the
//                                                                          A15's 796 x 367 dp: <dir>/*.png, and its checks (HowTo.cs)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Feed;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static partial class Program
{
    static readonly string Repo = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../.."));
    static string Res => Path.Combine(Repo, "unity/Assets/Resources");
    static int _fail;
    static void Ok(bool c, string what) { if (!c) { _fail++; Console.WriteLine("FAIL " + what); } }

    static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture; CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var opts = new System.Text.Json.JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Path.Combine(Res, "Fonts", n + ".json"));
        UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<UiFontData>(j, opts);
        FoodLists.ReadDefaults = () => File.ReadAllText(Path.Combine(Res, "Feed/food-lists.json"));
        string cmd = args.Length > 0 ? args[0] : "check";
        switch (cmd)
        {
            case "check": Check(); break;
            case "minute": return RigThread.Run(() => Minute(args[1], args.Length > 2 ? double.Parse(args[2], CultureInfo.InvariantCulture) : 60));   // (Video.cs)
            case "alloc": Alloc(); break;
            case "video": return RigThread.Run(() => Video(args[1], args.Length > 2 ? args[2] : "mittens", args.Length > 3 ? args[3].Split(',') : null));
            case "scene": return RigThread.Run(() => Scene(args[1], args.Length > 2 ? args[2] : "mittens", args.Length > 3 ? args[3] : "sushi",
                args.Length > 4 ? Array.ConvertAll(args[4].Split(','), s => double.Parse(s, CultureInfo.InvariantCulture)) : new[] { 10000.0 }));
            case "flow": Flow(args[1]); break;
            case "tutflow": TutFlow(args[1]); break;
            case "howto": HowTo(args[1]); break;
            default: Console.WriteLine("check | alloc | video <dir> [key] | flow <dir> | howto <dir>"); return 2;
        }
        Console.WriteLine(_fail == 0 ? "feed: all passed" : $"feed: {_fail} failed");
        return _fail == 0 ? 0 : 1;
    }

    static string ReadText(string path) { var f = Path.Combine(Res, path + ".xml"); return File.Exists(f) ? File.ReadAllText(f) : null; }

    // ---- the stand-in rig: what it was told ----
    sealed class Fake : IFeedRig
    {
        public readonly List<string> Played = new List<string>();
        public string Now = "idle"; public bool GazeOn; public double GX, GY; public int Gazes;
        public void Play(string m) { Played.Add(m); Now = m; }
        public void Gaze(bool on, double x, double y) { GazeOn = on; GX = x; GY = y; Gazes++; }
        public string MoveNow() => Now;
        public int Marked; public readonly List<int> Marks = new List<int>();
        public void Mark(int level) { Marked = level; Marks.Add(level); }
        public string Last => Played.Count > 0 ? Played[^1] : null;
    }

    static void Check()
    {
        // the lists: the design's file, every creature 2 / 4 / 5 / 5 / 4
        FoodLists.Reset();
        var json = (IDictionary<string, object>)SquishSquad.Backend.Json.Parse(File.ReadAllText(Path.Combine(Res, "Feed/food-lists.json")));
        Ok(json.Count == 118, "118 creatures in the design's lists (" + json.Count + ")");
        foreach (var k in json.Keys)
        {
            var c = FoodLists.Clean(json[k]);
            int[] n = new int[6]; foreach (var lv in c.Values) n[lv]++;
            if (n[5] != 2 || n[4] != 4 || n[3] != 5 || n[2] != 5 || n[1] != 4) { Ok(false, k + " levels " + string.Join("/", n.Skip(1).Reverse())); break; }
        }
        Ok(File.ReadAllText(Path.Combine(Res, "Feed/food-lists.json")) == File.ReadAllText(Path.Combine(Repo, "functions/food-lists.json")), "the app's lists are the server's (node tools/unity/export-feed.mjs)");
        Ok(FoodLists.Level("mittens", "fish") == 5 && FoodLists.Level("mittens", "lemon") == 1 && FoodLists.Level("mittens", "cookie") == 3, "mittens: fish 5, lemon 1, cookie 3");
        Ok(FoodLists.Level("dunkie", "donut") == 1 && FoodLists.Level("finn", "fish") == 1, "nobody eats its own kind");
        Ok(FoodLists.Level("nobody", "fish") == 3 && FoodLists.Level("mittens", "sock") == 3, "unknown: fine");
        // config/foods over the design's; a mistyped list mended (functions/foods.js clean)
        FoodLists.Set(new Dictionary<string, object> { ["v"] = 1.0, ["lists"] = new Dictionary<string, object>
        {
            ["mittens"] = new Dictionary<string, object> { ["5"] = new List<object> { "Lemon", " pepper " }, ["4"] = new List<object> { "fish", "sock" }, ["1"] = new List<object> { "lemon", "carrot" } },
            ["nimbo"] = "oops",
        } });
        Ok(FoodLists.FromServer, "config/foods read");
        Ok(FoodLists.Level("mittens", "lemon") == 5 && FoodLists.Level("mittens", "pepper") == 5, "the server's list wins, names matched loosely");
        Ok(FoodLists.Level("mittens", "fish") == 4 && FoodLists.Level("mittens", "carrot") == 1 && FoodLists.Level("mittens", "cookie") == 3, "listed twice: the first level; missing: fine");
        Ok(FoodLists.Level("nimbo", "popsicle") == 5, "a broken list: the design's");
        FoodLists.Set(null); Ok(!FoodLists.FromServer && FoodLists.Level("mittens", "lemon") == 1, "no document: the design's");

        // the game, on the stand-in rig (Mittens: sushi 5, pizza 4, cookie 3, apple 2, carrot 1; all on the first page)
        double now = 0; var rig = new Fake();
        var v = new FeedView(832, 384, new[] { "mittens", "mochi" }, "mittens", null, ReadText, () => now) { Rig = rig };
        var sfx = new List<string>(); v.Sfx = s => sfx.Add(s);
        var kept = new Dictionary<string, double> { ["mochi"] = 99 }; v.MeterLoad = k => kept.TryGetValue(k, out var m) ? m : (double?)null; v.MeterSave = (k, m) => kept[k] = m;
        v.Pieces();
        Ok(v.Meter == FeedView.MeterStart && !v.Pieces().Any(p => p.Id == "feed title"), "the meter in place of the title, at its start");
        Ok(v.Key == "mittens", "starts with the first creature");
        Ok(v.BoxS > 200 && v.BoxY > 0 && v.BoxY + v.BoxS <= 384 + 1, "the creature's box on screen: " + v.BoxX + ", " + v.BoxY + ", " + v.BoxS);
        // (2026-12-19) the platter: every food once round its ring, the fridges' order; at rest six whole plates on the
        // screen (the first six of the ring, top to bottom), clear of the creature, the back button and each other
        Ok(FeedView.RingFoods.Length == 20 && FeedView.RingFoods.Distinct().Count() == 20 && FeedView.RingFoods.All(f => FoodLists.Foods.Contains(f)), "every food once round the platter");
        var whole = new List<int>();
        for (int s = 0; s < FeedView.Slots; s++)
        {
            var (x, y) = v.SlotAt(s);
            if (x - 26 >= 0 && y - 26 >= 0 && y + 26 <= 384) whole.Add(s);
            for (int t = 0; t < s; t++) { var (x2, y2) = v.SlotAt(t); Ok(Math.Sqrt((x - x2) * (x - x2) + (y - y2) * (y - y2)) >= 56, "plates " + t + " and " + s + " apart"); }
        }
        Ok(whole.Count == 6, "six whole plates at rest (" + whole.Count + ")");
        Ok(whole.OrderBy(s => v.SlotAt(s).y).Select(s => FoodLists.Foods[s]).SequenceEqual(FeedView.RingFoods.Take(6)), "the first six of the ring, top to bottom: " + string.Join(",", whole.OrderBy(s => v.SlotAt(s).y).Select(s => FoodLists.Foods[s])));
        foreach (int s in whole) { var (x, y) = v.SlotAt(s); Ok(x + 26 < v.BoxX + v.BoxS * 0.18 && !v.OverCreature(x, y) && !(x - 26 < 58 && y - 26 < 56), "plate " + FoodLists.Foods[s] + " clear of the creature and the back button: " + x + ", " + y); }
        Ok(v.Pieces().Count(p => p.Id.StartsWith("feed food ")) <= 10 && v.Pieces().Any(p => p.Id == "feed platter") && v.Pieces().Any(p => p.Id == "feed spin up") && v.Pieces().Any(p => p.Id == "feed spin down"), "the platter, its arrows, only the plates on the screen");
        var (cx, cy) = (v.BoxX + v.BoxS / 2, v.BoxY + v.BoxS * 0.5);
        Ok(v.OverCreature(cx, cy), "the creature's middle is over it");
        // a food turned into view (Bring: the nearer way) and its plate's box then
        void Show(string food) { v.Bring(food); for (int i = 0; i < 60 && v.Spinning; i++) { now += 33; v.Pieces(); } }
        int Of(string food) => Array.IndexOf(FoodLists.Foods, food);
        // a press on a food's plate and a little move towards the creature: picked up
        void Grab(string food) { Show(food); var (x, y) = v.SlotAt(Of(food)); v.Down((float)x, (float)y); v.Move((float)x + 14, (float)y - 2); }

        void Drag(int slot, double tx, double ty)
        {
            Show(FoodLists.Foods[slot]);
            var (x, y) = v.SlotAt(slot);
            v.Down((float)x, (float)y); now += 100; v.Pieces();
            for (int i = 1; i <= 10; i++) { now += 33; v.Move((float)(x + (tx - x) * i / 10), (float)(y + (ty - y) * i / 10)); v.Pieces(); }
            v.Up((float)tx, (float)ty); v.Pieces();
        }
        void Finish(string move) { now += 200; v.Pieces(); rig.Now = move; now += 200; v.Pieces(); rig.Now = "idle"; now += 200; v.Pieces(); }

        // the platter turned: a finger up its ring (from a plate, upwards: turned, not picked up), let go: it coasts and
        // settles with six whole plates in view; each plate going by clicks
        {
            double r0 = v.Turn; int ticks0 = sfx.Count(x => x == "tick");
            var (px, py) = v.SlotAt(Of("carrot"));
            v.Down((float)px, (float)py); now += 30;
            for (int i = 1; i <= 8; i++) { now += 33; v.Move((float)px + i, (float)(py - i * 22)); v.Pieces(); }
            Ok(v.Held < 0 && v.Spinning && v.Turn < r0 - 20, "up from a plate turns the platter (foods going up), nothing picked up: " + v.Turn);
            v.Up((float)px + 8, (float)(py - 8 * 22)); for (int i = 0; i < 60; i++) { now += 33; v.Pieces(); }
            double k = (v.Turn - FeedView.RestTop) / FeedView.Gap;
            Ok(!v.Spinning && Math.Abs(k - Math.Round(k)) < 1e-6 && v.Turn <= r0 - 3 * FeedView.Gap, "let go: it coasts on and settles at a rest: " + v.Turn);
            Ok(Enumerable.Range(0, 20).Count(s => { var (x, y) = v.SlotAt(s); return x - 26 >= 0 && y - 26 >= 0 && y + 26 <= 384; }) == 6, "six whole plates again");
            Ok(sfx.Count(x => x == "tick") - ticks0 >= 3, "it clicks as the plates go by");
            // the arrows: a plate at a time, up and down; the platter elsewhere turns it too
            double r1 = v.Turn; var up = v.ArrowBox(true); var dn = v.ArrowBox(false);
            v.Down(dn.x + dn.w / 2, dn.y + dn.h / 2); v.Up(dn.x + dn.w / 2, dn.y + dn.h / 2);
            for (int i = 0; i < 30; i++) { now += 33; v.Pieces(); }
            Ok(Math.Abs(v.Turn - (r1 + FeedView.Gap)) < 1e-6, "the down arrow: one plate down (" + v.Turn + ")");
            v.Down(up.x + up.w / 2, up.y + up.h / 2); v.Up(up.x + up.w / 2, up.y + up.h / 2);
            v.Down(up.x + up.w / 2, up.y + up.h / 2); v.Up(up.x + up.w / 2, up.y + up.h / 2);
            for (int i = 0; i < 30; i++) { now += 33; v.Pieces(); }
            Ok(Math.Abs(v.Turn - (r1 - FeedView.Gap)) < 1e-6, "the up arrow twice: two plates up (" + v.Turn + ")");
            var pl = v.Platter;
            double ex = pl.cx + (pl.ring - 70) * Math.Cos(0.3), ey = pl.cy + (pl.ring - 70) * Math.Sin(0.3);   // (the platter between its arrows and its plates)
            v.Down((float)ex, (float)ey); for (int i = 1; i <= 6; i++) { now += 33; v.Move((float)ex, (float)(ey + i * 15)); v.Pieces(); }
            Ok(v.Spinning && v.Turn > r1 - FeedView.Gap + 10, "down on the platter: turned down (" + v.Turn + ")");
            now += 200; v.Up((float)ex, (float)(ey + 90)); for (int i = 0; i < 60; i++) { now += 33; v.Pieces(); }
            k = (v.Turn - FeedView.RestTop) / FeedView.Gap;
            Ok(!v.Spinning && Math.Abs(k - Math.Round(k)) < 1e-6, "held still before letting go: settles where it is (" + v.Turn + ")");
            // a food out of view turned in by Bring (the tutorial's lit plate), its box then on the screen
            Show("lollipop");
            var lb = v.PlateBox("lollipop");
            Ok(lb.HasValue && lb.Value.y >= 0 && lb.Value.y + lb.Value.h <= 384 && lb.Value.x >= 0, "Bring: lollipop turned into view: " + lb);
            Show("apple");
            // held still on a plate: picked up (no move needed)
            var (hx, hy) = v.SlotAt(Of("apple")); v.Down((float)hx, (float)hy); now += 100; v.Pieces();
            Ok(v.Held < 0, "not picked up at once");
            now += 150; v.Pieces();
            Ok(v.Held == Of("apple") && rig.Last == "feed_want2", "held still: picked up");
            v.Up((float)hx, (float)hy); now += 400; v.Pieces();
            Ok(v.Held < 0 && rig.Last == "idle", "let go on the platter: home");
            sfx.Clear();
        }

        // a favourite: can't wait, follows the food, then the meal and the happy dance
        Grab("sushi");
        Ok(v.Held == Array.IndexOf(FoodLists.Foods, "sushi") && rig.Last == "feed_want5" && rig.GazeOn, "sushi picked up (a move towards the creature): feed_want5, looking at it");
        Ok(sfx.Contains("pick"), "a pop on picking up");
        v.Move((float)cx, (float)cy);
        Ok(Math.Abs(rig.GX - 50) < 1 && Math.Abs(rig.GY - 50) < 1, "the gaze follows the finger on the 0-100 box (" + rig.GX + ", " + rig.GY + ")");
        v.Up((float)cx, (float)cy);
        Ok(rig.Last == "eat_sushi" && rig.Marked == 5 && !rig.GazeOn && v.Busy, "given: eat_sushi marked 5 (its joy after), the gaze let go");
        int before = rig.Played.Count; Show("cookie"); var (sx3, sy3) = v.SlotAt(3); v.Down((float)sx3, (float)sy3); v.Move((float)sx3 + 20, (float)sy3); now += 300; v.Pieces();
        Ok(v.Held < 0 && rig.Played.Count == before, "no new food while it eats (a move from a plate turns the platter)");
        v.Up((float)sx3 + 20, (float)sy3); for (int i = 0; i < 40; i++) { now += 16; v.Pieces(); }
        Finish("eat_sushi");
        now += 16; v.Pieces(); now += 1000; v.Pieces();   // (the gain on the next frame, then the fill)
        Ok(v.Meter == FeedView.MeterStart + 22 && kept["mittens"] == v.Meter && v.MeterShown == (int)v.Meter, "a favourite: +22, kept, shown (" + v.Meter + ", shown " + v.MeterShown + ")");
        Ok(!v.Busy, "the meal over once the rig is back in its idle");
        // likes it, then let go away from the creature: back to its plate, the rig to idle
        Show("pizza"); var (sx5, sy5) = v.SlotAt(5);
        Drag(5, sx5 + 40, sy5 - 20);
        Ok(rig.Played.Contains("feed_want4") && rig.Last == "idle" && !v.Busy && v.Held < 0, "pizza: feed_want4, dropped away: idle, home");
        // fine: eaten
        Drag(3, cx, cy);
        Ok(rig.Played.Contains("feed_want3") && rig.Last == "eat_cookie", "cookie: feed_want3, then eat_cookie");
        Finish("eat_cookie");
        // not keen / doesn't want it: eaten all the same, marked (the reluctant face, then "meh" / "yuck"), the mark
        // cleared once the meal is over
        Drag(0, cx, cy);
        Ok(rig.Played.Contains("feed_want2") && rig.Last == "eat_apple" && rig.Marked == 2 && v.Busy, "apple: feed_want2, then eat_apple marked 2");
        Finish("eat_apple");
        Ok(rig.Marked == 0 && !v.Busy, "the mark cleared after the meal");
        Drag(2, cx, cy);
        Ok(rig.Played.Contains("feed_want1") && rig.Last == "eat_carrot" && rig.Marked == 1, "carrot: feed_want1, then eat_carrot marked 1");
        Ok(!rig.Played.Any(m => m.StartsWith("feed_no")), "nothing turned down");
        Ok(sfx.Contains("no") && sfx.Contains("love") && sfx.Contains("give") && sfx.Contains("back"), "the sounds: " + string.Join(",", sfx.Distinct()));
        Finish("eat_carrot");
        now += 16; v.Pieces(); now += 1000; v.Pieces();
        Ok(v.Meter == FeedView.MeterStart + 22 + 8 + 3 - 5, "cookie +8, apple +3, carrot -5 (" + v.Meter + ")");
        Ok(rig.Marks.SequenceEqual(new[] { 5, 0, 3, 0, 2, 0, 1, 0 }), "each meal marked with its level, cleared after: " + string.Join(",", rig.Marks));
        // strawberry (plate 10); the next creature
        Grab("strawberry");
        Ok(v.Held == Array.IndexOf(FoodLists.Foods, "strawberry"), "plate 10: strawberry");
        var (sx0, sy0) = v.SlotAt(10); v.Up((float)sx0, (float)sy0); now += 400; v.Pieces();
        // (2026-12-08: no arrows: WHO'S HUNGRY? picks the next one, FeedFlowView -> Feed)
        Ok(!v.Pieces().Any(p => p.Id == "feed next" || p.Id == "feed prev"), "no arrows over the meter");
        v.Feed("mochi");
        Ok(v.Key == "mochi", "the next creature: mochi");
        Ok(v.Pieces().Any(p => p.Slot && p.SlotKey == "mochi"), "the slot mounts mochi");
        Ok(v.Meter == 99, "mochi's own meter (" + v.Meter + ")");
        // the meter stays within 0..100
        Grab(FoodLists.Level("mochi", "icecream") == 5 ? "icecream" : "juice");
        v.Up((float)cx, (float)cy); now += 2000; v.Pieces(); now += 1000; v.Pieces();
        Ok(v.Meter == 100, "full at 100 (" + v.Meter + ")");
        bool back = false; v.OnBack = () => back = true; v.Down(30, 30); v.Up(30, 30);
        Ok(back, "the back button");
        // every piece has something to draw
        foreach (var p in v.Pieces()) Ok(p.Slot || p.Picture != null || !string.IsNullOrEmpty(p.Svg), "piece " + p.Id + " has a picture");
    }

    static void Alloc()
    {
        double now = 0; var rig = new Fake();
        var v = new FeedView(832, 384, new[] { "mittens" }, "mittens", null, ReadText, () => now) { Rig = rig };
        for (int i = 0; i < 50; i++) { now += 16; v.Pieces(); }
        var (x, y) = v.SlotAt(4);
        v.Down((float)x, (float)y);
        for (int i = 0; i < 300; i++) { now += 16; v.Move((float)(x - i * 0.5), (float)(y - i * 0.2)); v.Pieces(); }   // (warm up)
        long a0 = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1000; i++) { now += 16; v.Move((float)(x - (i % 300) * 0.5), (float)(y - (i % 300) * 0.2)); v.Pieces(); }
        long held = GC.GetAllocatedBytesForCurrentThread() - a0;
        v.Up((float)x, (float)y);
        for (int i = 0; i < 100; i++) { now += 16; v.Pieces(); }
        a0 = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1000; i++) { now += 16; v.Pieces(); }
        long idle = GC.GetAllocatedBytesForCurrentThread() - a0;
        // (2026-12-19) the platter turned by a finger, and coasting
        var pl = v.Platter; double px = pl.cx + pl.ring * 0.75, py = pl.cy;
        void Turning(int frames) { v.Down((float)px, (float)(py + 100)); for (int i = 0; i < frames; i++) { now += 16; v.Move((float)px, (float)(py + 100 - (i % 50) * 4)); v.Pieces(); } v.Up((float)px, (float)(py - 96)); for (int i = 0; i < 100; i++) { now += 16; v.Pieces(); } }
        Turning(200);   // (warm up)
        a0 = GC.GetAllocatedBytesForCurrentThread();
        for (int n = 0; n < 5; n++) Turning(200);
        long spun = GC.GetAllocatedBytesForCurrentThread() - a0;
        Console.WriteLine($"alloc: holding a food {held / 1000.0:0.#} bytes a frame, idle {idle / 1000.0:0.#} bytes a frame, turning the platter {spun / 1500.0:0.#} bytes a frame");
        Ok(held == 0 && idle == 0 && spun == 0, "no garbage a frame");
    }

    // ---- the video: the compiled rig, the pieces composed as one SVG a frame ----
    sealed class Live : IFeedRig
    {
        public int Id = -1; public string Key;
        public void Play(string m) { if (Id >= 0) RigHost.Native("playMove", Id, Key, m); }
        public void Gaze(bool on, double x, double y) { if (Id >= 0) RigHost.Gaze(Id, on, x, y); }
        public string MoveNow() => Id < 0 ? "idle" : Rt.ToStr(RigHost.Native("moveNow", Id));
        public void Mark(int level)
        {
            if (Id < 0) return;
            var e = new Dictionary<string, double>();
            if (level == 2) { e["feedAfter"] = 2; e["frown"] = 0.3; e["smile"] = -0.45; e["hap"] = -0.35; }
            if (level == 1) { e["feedAfter"] = 1; e["frown"] = 0.75; e["smile"] = -0.8; e["hap"] = -0.6; e["green"] = 0.12; }
            if (level >= 3) e["feedAfter"] = level;
            RigHost.Ext(Id, e);
        }
    }

    static int Video(string dir, string key, string[] foods)
    {
        Directory.CreateDirectory(dir);
        foreach (var f in Directory.GetFiles(dir, "f-*.svg")) File.Delete(f);
        using (var gz = new System.IO.Compression.GZipStream(File.OpenRead(Path.Combine(Res, "Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress))
        {
            var bundle = System.Text.Json.Nodes.JsonNode.Parse(gz).AsObject();
            if (!RigHost.Boot(p => bundle.TryGetPropertyValue(p, out var v) && v != null ? v.GetValue<string>() : null)) { Console.WriteLine(string.Join("\n", RigHost.BootErrors)); return 2; }
        }
        RigHost.Unguard();
        const float W = 832, H = 384; const double Dt = 33.3;
        double now = 0; var rig = new Live();
        var v = new FeedView(W, H, new[] { key }, key, null, ReadText, () => now) { Rig = rig };
        // FEED_TUT: as the tutorial's step 5 plays it: 5 of each starter food, the rest locked, no fish till it's given
        // (FEED_FISH ms in), Food at 40; FEED_AT: the steps' start times (ms, comma separated) in place of "once free"
        bool tut = Environment.GetEnvironmentVariable("FEED_TUT") == "1";
        var stock = new Dictionary<string, int> { ["apple"] = 5, ["banana"] = 5, ["carrot"] = 5, ["corn"] = 5, ["fish"] = 0 };
        int ver = 0; double meter = 40;
        double fishAt = double.TryParse(Environment.GetEnvironmentVariable("FEED_FISH"), NumberStyles.Float, CultureInfo.InvariantCulture, out var fa) ? fa : -1;
        var at = (Environment.GetEnvironmentVariable("FEED_AT") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => double.Parse(s, CultureInfo.InvariantCulture)).ToList();
        bool timed = at.Count > 0, wasBusy = false;
        if (tut)
        {
            v.CountOf = f => stock.TryGetValue(f, out var n) ? n : 0;
            v.OpenOf = f => stock.TryGetValue(f, out var n) && (n > 0 || f != "fish");
            v.Used = f => { stock[f]--; ver++; }; v.StockVersion = () => ver;
            v.LockText = f => f + ": buy the next fridge to unlock";
            v.MeterLoad = _ => meter; v.MeterSave = (_, m) => meter = m;
        }
        // the script: steps, each starting once the game is free again (a meal over) and a pause; a step is
        // a press on a plate, a drag to a point, a sway there, a release
        double fx = -100, fy = -100; bool fingerOn = false;
        var plan = new List<(double t, Action a)>();
        var steps = new Queue<Func<double, double>>();   // (start time -> its end)
        // (2026-12-19: the platter turned to the food first, if it's not among the six in view)
        void Hold(int slot, double tx, double ty, double holdMs, double dragMs = 1100) => steps.Enqueue(t00 =>
        {
            double t0 = t00 + (v.Bring(FoodLists.Foods[slot]) ? 1100 : 0), x = 0, y = 0;
            plan.Add((t0, () => { (x, y) = v.SlotAt(slot); fx = x; fy = y; fingerOn = true; v.Down((float)x, (float)y); }));
            int n = (int)(dragMs / Dt);
            for (int i = 1; i <= n; i++)
            {
                double u = (double)i / n, e = u < 0.5 ? 2 * u * u : 1 - Math.Pow(-2 * u + 2, 2) / 2;
                plan.Add((t0 + 250 + i * Dt, () => { double px = x + (tx - x) * e, py = y + (ty - y) * e - Math.Sin(u * Math.PI) * 30; fx = px; fy = py; v.Move((float)px, (float)py); }));
            }
            int m = (int)(holdMs / Dt);   // (a little sway while it's held there)
            for (int i = 1; i <= m; i++) { double px = tx + Math.Sin(i * 0.18) * 26, py = ty + Math.Cos(i * 0.13) * 14; plan.Add((t0 + 250 + dragMs + i * Dt, () => { fx = px; fy = py; v.Move((float)px, (float)py); })); }
            double tu = t0 + 250 + dragMs + holdMs + 60;
            plan.Add((tu, () => { v.Up((float)fx, (float)fy); fingerOn = false; }));
            return tu;
        });
        // a finger on the platter from one point to another (eased), let go there: it coasts and settles
        void Swipe(double x0, double y0, double x1, double y1, double ms) => steps.Enqueue(t0 =>
        {
            plan.Add((t0, () => { fx = x0; fy = y0; fingerOn = true; v.Down((float)x0, (float)y0); }));
            int n = (int)(ms / Dt);
            for (int i = 1; i <= n; i++)
            {
                double u = (double)i / n, e = u * u * (3 - 2 * u), px = x0 + (x1 - x0) * e, py = y0 + (y1 - y0) * e;
                plan.Add((t0 + 120 + i * Dt, () => { fx = px; fy = py; v.Move((float)px, (float)py); }));
            }
            double tu = t0 + 120 + ms + 20;
            plan.Add((tu, () => { v.Up((float)x1, (float)y1); fingerOn = false; }));
            return tu + 1200;
        });
        void TapArrow(bool up) => steps.Enqueue(t0 =>
        {
            var b = v.ArrowBox(up); double x = b.x + b.w / 2, y = b.y + b.h / 2;
            plan.Add((t0, () => { fx = x; fy = y; fingerOn = true; v.Down((float)x, (float)y); }));
            plan.Add((t0 + 160, () => { v.Up((float)x, (float)y); fingerOn = false; }));
            return t0 + 900;
        });
        double cx = v.BoxX + v.BoxS / 2, cy = v.BoxY + v.BoxS * 0.45;
        if (foods != null)   // (only these foods, each given in turn)
            foreach (var f in foods) { int i = Array.IndexOf(FoodLists.Foods, f); if (i >= 0) Hold(i, cx, cy, 1200); }
        else if (Environment.GetEnvironmentVariable("FEED_SPIN") == "1") {   // (the platter: a swipe up, a coast, the arrows)
        var pl = v.Platter;
        double sx = pl.cx + pl.ring * 0.78;
        Swipe(sx + 20, pl.cy + 120, sx + 10, pl.cy - 110, 520);
        TapArrow(false); TapArrow(false); TapArrow(true);
        Hold(Array.IndexOf(FoodLists.Foods, "carrot"), cx, cy, 900);
        }
        else {
        Hold(8, cx, cy, 1200);              // sushi: favourite: eaten, then the happy dance
        Hold(5, cx + 150, cy - 30, 1400);   // pizza: likes it: held, let go away: home
        Hold(3, cx, cy, 900);               // cookie: fine: eaten
        Hold(0, cx, cy, 1300);              // apple: not excited: eaten reluctantly, "meh"
        Hold(2, cx, cy, 1500);              // carrot: doesn't want it: eaten with a grimace, "yuck"
        Hold(14, cx, cy, 900);              // lollipop (from the right): likes it: eaten
        }
        double T = double.MaxValue, stepEnd = 0, freeAt = -1;
        string grain = "grain1024.png";   // (the rig's fabric grain: frames.mjs makes it next to the frames)
        string kitchen = new Uri(Path.Combine(Res, "Feed/kitchen.png")).AbsoluteUri;
        int pi = 0, frame = 0; var moves = new List<string>();
        for (now = 0; now <= T; now += Dt, frame++)
        {
            // the next step once the last is done and the game is free (a pause of 800 ms after it frees up)
            if (v.Busy != wasBusy) { wasBusy = v.Busy; Console.WriteLine($"{(wasBusy ? "meal" : "free")} at {now:0} (meter {meter:0})"); }
            if (tut && fishAt >= 0 && now >= fishAt) { fishAt = -1; stock["fish"] = 1; ver++; Console.WriteLine($"fish given at {now:0}"); }
            if (timed)
            {
                if (steps.Count > 0 && at.Count > 0 && now >= at[0]) { at.RemoveAt(0); stepEnd = steps.Dequeue()(now); plan.Sort((p1, p2) => p1.t.CompareTo(p2.t)); }
                else if (steps.Count == 0 && T == double.MaxValue && now >= stepEnd && pi >= plan.Count && !v.Busy && v.Held < 0) T = now + (double.TryParse(Environment.GetEnvironmentVariable("FEED_TAIL"), out var tl) ? tl : 3000);
            }
            else if (now >= stepEnd && pi >= plan.Count)
            {
                if (v.Busy || v.Held >= 0) freeAt = -1;
                else if (freeAt < 0) freeAt = now;
                else if (now - freeAt >= (frame < 40 ? 1000 : 800))
                {
                    if (steps.Count == 0) { if (T == double.MaxValue) T = now; }
                    else { stepEnd = steps.Dequeue()(now); plan.Sort((p1, p2) => p1.t.CompareTo(p2.t)); freeAt = -1; }
                }
            }
            if (now > 120000) break;
            while (pi < plan.Count && plan[pi].t <= now) plan[pi++].a();
            var pieces = v.Pieces();
            if (tut && frame == 1) foreach (var f in new[] { "carrot", "fish" }) { var b = v.PlateBox(f); Console.WriteLine($"plate {f} {(b.HasValue ? $"{F(b.Value.x)},{F(b.Value.y)},{F(b.Value.w)},{F(b.Value.h)}" : "-")}"); }
            foreach (var p in pieces) if (p.Slot && rig.Id < 0) { rig.Key = p.SlotKey; rig.Id = RigHost.Mount(p.SlotKey); for (int i = 0; i < 20; i++) RigHost.Frame(16); rig.Play("idle"); }
            RigHost.Frame(Dt);
            var svg = Compose(pieces, W, H, rig.Id >= 0 ? RigHost.Svg(rig.Id) : null, kitchen, grain, fingerOn ? (fx, fy) : ((double, double)?)null);
            moves.Add(rig.Id >= 0 ? rig.MoveNow() : "-");
            File.WriteAllText(Path.Combine(dir, $"f-{frame:0000}.svg"), svg);
        }
        File.WriteAllLines(Path.Combine(dir, "moves.txt"), moves);   // (the rig's move at each frame)
        Console.WriteLine($"video: {frame} frames ({T / 1000:0.0} s) -> {dir}");
        return 0;
    }

    static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    // a picture piece's Resources path -> its file (its own extension, else .png / .jpg)
    static string PicUri(string path)
    {
        foreach (var f in new[] { path, path + ".png", path + ".jpg" })
        {
            var full = Path.Combine(Res, f);
            if (File.Exists(full)) return new Uri(full).AbsoluteUri;
        }
        // (a picture kept as bytes, decoded by the app: Yard/page/bg.jpg.bytes, Characters/still/<key>.png.bytes)
        var bytes = Path.Combine(Res, path + ".bytes");
        if (File.Exists(bytes)) return "data:image/" + (path.EndsWith(".jpg") ? "jpeg" : "png") + ";base64," + Convert.ToBase64String(File.ReadAllBytes(bytes));
        return null;
    }

    // ---- (2026-12-08) KITCHEN GAMES -> WHO'S HUNGRY? -> the game (FeedFlowView): its pages as SVGs, and its rules ----
    // the tutorial's (step 5) KITCHEN GAMES and WHO'S HUNGRY? with its one squishy: 1-games.svg, 2-pick.svg and their boxes
    static void TutFlow(string dir)
    {
        Directory.CreateDirectory(dir);
        double now = 0;
        var squad = new[] { "mittens" };
        var game = new FeedView(832, 384, squad, squad[0], null, ReadText, () => now) { Rig = new Fake() };
        var flow = new FeedFlowView(832, 384, squad, game, () => now) { Hunger = _ => 40, NameOf = k => char.ToUpperInvariant(k[0]) + k.Substring(1) };
        flow.Open(FeedFlowView.Page.Games);
        string kitchen = new Uri(Path.Combine(Res, "Feed/kitchen.png")).AbsoluteUri;
        void Shot(string name, string box) { File.WriteAllText(Path.Combine(dir, name + ".svg"), Compose(flow.Pieces(), 832, 384, null, kitchen, "grain1024.png", null)); var b = flow.BoxOf(box); Console.WriteLine($"{name} {box} {(b.HasValue ? $"{F(b.Value.x)},{F(b.Value.y)},{F(b.Value.w)},{F(b.Value.h)}" : "-")}"); }
        Shot("1-games", "card");
        var c = flow.BoxOf("card").Value; flow.Down(c.x + c.w / 2, c.y + c.h / 2); flow.Up(c.x + c.w / 2, c.y + c.h / 2);
        Shot("2-pick", "tile:mittens");
    }

    static void Flow(string dir)
    {
        Directory.CreateDirectory(dir);
        double now = 0; var rig = new Fake();
        var squad = new[] { "mittens", "dunkie", "frybo", "bao", "mallow", "poppy", "quill", "biscuit", "pina", "melo", "peachy" };
        var hunger = new Dictionary<string, double>();
        for (int i = 0; i < squad.Length; i++) hunger[squad[i]] = (i * 37) % 100;
        var stock = new Dictionary<string, int> { ["apple"] = 5, ["banana"] = 0, ["carrot"] = 2, ["corn"] = 12, ["strawberry"] = 1, ["watermelon"] = 3, ["lemon"] = 0, ["pepper"] = 4 };
        int ver = 0;
        var game = new FeedView(832, 384, squad, squad[0], null, ReadText, () => now)
        {
            Rig = rig,
            CountOf = f => stock.TryGetValue(f, out var n) ? n : 0,
            OpenOf = f => Array.IndexOf(new[] { "apple", "banana", "carrot", "corn", "strawberry", "watermelon", "lemon", "pepper" }, f) >= 0,
            Used = f => { stock[f]--; ver++; }, StockVersion = () => ver,
            LockText = f => f + ": buy the next fridge to unlock",
            MeterLoad = k => hunger[k], MeterSave = (k, v) => hunger[k] = v,
        };
        bool out_ = false;
        var flow = new FeedFlowView(832, 384, squad, game, () => now) { Hunger = k => hunger[k], OnBack = () => out_ = true, NameOf = k => char.ToUpperInvariant(k[0]) + k.Substring(1) };
        flow.Open(FeedFlowView.Page.Games);
        string kitchen = new Uri(Path.Combine(Res, "Feed/kitchen.png")).AbsoluteUri;
        void Shot(string name) { File.WriteAllText(Path.Combine(dir, name + ".svg"), Compose(flow.Pieces(), 832, 384, null, kitchen, "grain1024.png", null)); }
        Shot("1-games");
        Ok(flow.Pieces().Any(p => p.Picture == FeedFlowView.Poster), "the card shows the game's poster");
        // PLAY (the card) -> WHO'S HUNGRY?, the hungriest first
        flow.Down(180, 260); flow.Up(180, 260);
        Ok(flow.Now == FeedFlowView.Page.Pick, "the card opens WHO'S HUNGRY?");
        Shot("2-pick");
        var tiles = flow.Pieces().Where(p => p.Id.StartsWith("fdf tile ")).ToList();
        Ok(tiles.Count >= 8, "the squad's cards (" + tiles.Count + " in view)");
        string first = tiles.Count > 0 ? tiles[0].Id.Substring("fdf tile ".Length) : null;
        Ok(first == squad.OrderBy(k => hunger[k]).First(), "the hungriest first: " + first);
        Ok(!flow.Pieces().Any(p => p.Slot), "no creature on the picker");
        // (2026-12-19) under the picker every plate and food is drawn ahead, the platter's off-screen ones too; the game's
        // page lists only the ones on the screen
        Ok(flow.Pieces().Count(p => p.Id.StartsWith("feed food ")) == 20 && flow.Pieces().Count(p => p.Id.StartsWith("feed plate ")) == 20, "WHO'S HUNGRY? draws all 20 plates and foods ahead");
        // a card -> the game for that one
        var t0 = tiles[1]; float tx = (float)t0.Transform.E + 30, ty = (float)t0.Transform.F + 30;
        string who = t0.Id.Substring("fdf tile ".Length);
        flow.Down(tx, ty); flow.Up(tx, ty);
        Ok(flow.Now == FeedFlowView.Page.Play && game.Key == who, "a card feeds that one: " + game.Key);
        Ok(flow.Pieces().Any(p => p.Slot && p.SlotKey == who), "the game's slot mounts " + who);
        Shot("3-game");
        Ok(flow.Pieces().Count(p => p.Id.StartsWith("feed plate ")) <= 10, "the game lists only the plates on the screen");
        // the counts: banana is out (0), lemon out, sushi locked: not picked up, said why
        int banana = Array.IndexOf(FoodLists.Foods, "banana"), sushi = Array.IndexOf(FoodLists.Foods, "sushi"), apple = Array.IndexOf(FoodLists.Foods, "apple");
        var (bx, by) = game.SlotAt(banana); flow.Down((float)bx, (float)by); now += 400; flow.Pieces();
        Ok(game.Held < 0, "an empty food isn't picked up, held");
        flow.Up((float)bx, (float)by);
        Ok(game.Held < 0 && flow.Pieces().Any(p => p.Id == "feed note"), "an empty food tapped: the note says why");
        now += 3000;
        for (int i = 0; i < 60; i++) { now += 33; flow.BoxOf("plate:sushi"); flow.Pieces(); }   // (the tutorial's: turned into view)
        Ok(flow.BoxOf("plate:sushi").HasValue, "the tutorial's plate box: sushi turned into view");
        var (lx, ly) = game.SlotAt(sushi); flow.Down((float)lx, (float)ly); flow.Move((float)lx + 20, (float)ly);
        Ok(game.Held < 0, "a locked food isn't picked up");
        flow.Up((float)lx + 20, (float)ly); for (int i = 0; i < 40; i++) { now += 33; flow.Pieces(); }
        (lx, ly) = game.SlotAt(sushi); flow.Down((float)lx, (float)ly); flow.Up((float)lx, (float)ly); now += 100;
        Shot("4-locked-note");
        now += 3000;
        // an apple eaten: 5 -> 4, its badge redrawn
        for (int i = 0; i < 60; i++) { now += 33; flow.BoxOf("plate:apple"); flow.Pieces(); }
        string appleWas = flow.Pieces().First(p => p.Id == "feed count " + apple).Svg;
        var (ax, ay) = game.SlotAt(apple); flow.Down((float)ax, (float)ay); flow.Move((float)ax + 15, (float)ay);
        Ok(game.Held == apple, "an apple picked up");
        double cx = game.BoxX + game.BoxS / 2, cy = game.BoxY + game.BoxS * 0.45;
        flow.Move((float)cx, (float)cy); flow.Up((float)cx, (float)cy);
        Ok(stock["apple"] == 4, "a meal uses one apple (" + stock["apple"] + " left)");
        Ok(flow.Pieces().Any(p => p.Id == "feed count " + apple && p.Svg != null && p.Svg != appleWas), "the apple's count drawn again");
        // back: the picker, then the games page, then out
        rig.Now = "idle"; now += 3000; flow.Pieces();
        flow.Back(); Ok(flow.Now == FeedFlowView.Page.Pick, "back from the game: WHO'S HUNGRY?");
        flow.Down(30, 30); flow.Up(30, 30); Ok(flow.Now == FeedFlowView.Page.Games, "its back orb: KITCHEN GAMES");
        flow.Down(30, 30); flow.Up(30, 30); Ok(out_, "the games page's back: out");
        // every piece has something to draw, on every page
        foreach (var pg in new[] { FeedFlowView.Page.Games, FeedFlowView.Page.Pick, FeedFlowView.Page.Play })
        {
            flow.Open(pg);
            foreach (var p in flow.Pieces()) Ok(p.Slot || p.Picture != null || !string.IsNullOrEmpty(p.Svg), pg + ": piece " + p.Id + " has a picture");
        }
        // nothing allocated a frame on the picker (OPTIMIZATION.md) once its cards are drawn
        flow.Open(FeedFlowView.Page.Pick); for (int i = 0; i < 5; i++) flow.Pieces();
        long b0 = GC.GetAllocatedBytesForCurrentThread(); for (int i = 0; i < 100; i++) flow.Pieces(); long b1 = GC.GetAllocatedBytesForCurrentThread();
        Ok((b1 - b0) / 100 < 64, "the picker allocates " + (b1 - b0) / 100 + " bytes a frame");
        Console.WriteLine("flow: pages -> " + dir);
    }
    static string Compose(List<ScreenPiece> pieces, float w, float h, string creature, string kitchen, string grain, (double x, double y)? finger)
    {
        var sb = new System.Text.StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"0 0 {F(w)} {F(h)}\" style=\"background:#a8b896\">");
        int n = 0;
        foreach (var p in pieces)
        {
            if (p.Opacity <= 0) continue;
            var m = p.Transform;
            if (p.Slot)
            {
                if (creature == null) continue;
                int a0 = creature.IndexOf('>') + 1, b0 = creature.LastIndexOf("</svg>", StringComparison.Ordinal);
                var head = creature.Substring(0, a0);
                var vbm = System.Text.RegularExpressions.Regex.Match(head, "viewBox=\"([^\"]+)\"");
                string vb = vbm.Success ? vbm.Groups[1].Value : "0 0 100 100";
                var inner = creature.Substring(a0, b0 - a0).Replace("href=\"grain\"", "href=\"" + grain + "\"");
                sb.Append($"<svg x=\"{F(m.E)}\" y=\"{F(m.F)}\" width=\"{F(p.W)}\" height=\"{F(p.H)}\" viewBox=\"{vb}\" overflow=\"visible\">{inner}</svg>");
                continue;
            }
            string pic = p.Picture == null ? null : p.Picture == "Feed/kitchen" ? kitchen : PicUri(p.Picture);
            string svg = p.Picture != null
                ? (pic == null ? null : $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(p.W)}\" height=\"{F(p.H)}\"><image href=\"{pic}\" x=\"0\" y=\"0\" width=\"{F(p.W)}\" height=\"{F(p.H)}\" preserveAspectRatio=\"none\"/></svg>")
                : p.Svg;
            if (string.IsNullOrEmpty(svg)) continue;
            var pre = "q" + (n++) + "-";
            int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal);
            var body = svg.Substring(a, b - a).Replace("id=\"", "id=\"" + pre).Replace("href=\"#", "href=\"#" + pre).Replace("url(#", "url(#" + pre);
            sb.Append($"<g transform=\"matrix({F(m.A)} {F(m.B)} {F(m.C)} {F(m.D)} {F(m.E)} {F(m.F)})\"");
            if (p.Opacity < 1) sb.Append($" opacity=\"{F(p.Opacity)}\"");
            sb.Append('>').Append(body).Append("</g>");
        }
        // (the video only: where the finger is)
        if (finger is (double fx, double fy)) sb.Append($"<circle cx=\"{F(fx)}\" cy=\"{F(fy)}\" r=\"15\" fill=\"rgba(255,255,255,0.35)\" stroke=\"rgba(60,40,30,0.55)\" stroke-width=\"2\"/>");
        sb.Append("</svg>");
        return sb.ToString();
    }
}
