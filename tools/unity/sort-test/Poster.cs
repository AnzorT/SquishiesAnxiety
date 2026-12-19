// dotnet run -c Release --project tools/unity/sort-test -- poster <out.png> [lv=10 seed=1 top=1 home=2 fresh=1 drag=0.7 after=260 keys=a,b view=x,y,w]
// The Game Park card's scene for Squish Sort (2026-12-19, the user: the park cards remade from the real game, "the updated
// fridge look", no HUD at all): a real level (Games/Sort/SortLevel on the 832 x 384 screen) played to a moment mid-sort,
// `home` squishies already home and one more dragged from the tray toward its spot, drawn as Unity draws it (Render) with
// none of the HUD (PosterScene.Hud: the title column, back button, hearts, clock bar, HINT, banners, the ? and ✓ marks),
// cut to the part of the screen at x, y, w dp (the card's 1.773 : 1) and scaled to 2536 x 1430 px. Its squishies come only
// from the fruit and snack groups of the fridge's pool (PosterScene.Allowed). The stills stand in for the app's live rigs
// here; stage-test's `sortposter` draws the rigs over the same scene.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Games.Sort;

static class PosterScene
{
    public const int OutW = 2536, OutH = 1430;

    /// <summary>The characters a park card may show: the fruit, pet-shop and snack-shack groups.</summary>
    public static readonly HashSet<string> Allowed = new HashSet<string>
    {
        "pina", "avo", "berri", "lemmy", "kiwi", "melo", "peachy", "pitaya", "tutti", "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy",
        "mittens", "biscuit", "prickle", "nibbles", "quill", "waffles", "poppy", "duchess", "mamapaws", "truffle", "ribbit", "shelly", "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy",
        "mallow", "bao", "dunkie", "frybo", "bunbun", "choco", "scoop", "boba", "chefbun", "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie",
    };

    /// <summary>The level's HUD layers (SortLevel.Update's names): left out of the scene.</summary>
    public static bool Hud(string name) =>
        name == "left column" || name == "back lip" || name == "back top" || name.StartsWith("hint ") || name == "top glass" ||
        name.StartsWith("heart") || name == "bar" || name == "bar label" || name == "banner" || name.StartsWith("huh ") || name.StartsWith("tick ") ||
        name.StartsWith("selected ") || name == "hover";

    /// <summary>What the level draws from (Program.Data's: Resources/Sort's clutter and pools).</summary>
    public static SortData Data()
    {
        var d = new SortData
        {
            BackXml = File.ReadAllText(Program.Res("Sort/back.xml")), BackLipXml = File.ReadAllText(Program.Res("Hop/back-lip.xml")),
            BackTopXml = File.ReadAllText(Program.Res("Hop/back-top.xml")), PauseTopXml = File.ReadAllText(Program.Res("Hop/pause-top.xml")),
        };
        var props = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Program.Res("Sort/props.json"))).RootElement;
        foreach (var t in new[] { "fridge", "cupboard" }) d.Props[t] = props.GetProperty(t).EnumerateArray().Select(e => e.GetString()).ToList();
        var pools = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Program.Res("Sort/sort.json"))).RootElement;
        foreach (var t in new[] { "fridge", "cupboard" }) d.Pools[t] = pools.GetProperty(t).EnumerateArray().Select(e => new PoolEntry(e.GetProperty("id").GetString(), "Stack/art/" + e.GetProperty("file").GetString())).ToList();
        return d;
    }

    /// <summary>The fridge's pool cut to the allowed characters (the squishy's key: its cut-out's name).</summary>
    public static SortData Only(SortData d, IEnumerable<string> keys = null)
    {
        var want = keys != null ? new HashSet<string>(keys) : Allowed;
        foreach (var t in d.Pools.Keys.ToList())
        {
            var pool = d.Pools[t].Where(p => want.Contains(p.Uri.Substring(p.Uri.LastIndexOf('/') + 1))).ToList();
            if (pool.Count > 0) d.Pools[t] = pool;
        }
        return d;
    }

    /// <summary>The level, made on a fresh clock (no cards: a twist's first card, Blitz's rules, the rescue), its deals the
    /// game's own (Board.MakeBoard on the seeded random) but for those with a squishy (at home or mixed up) on a shelf
    /// above row `o.Top`: the title covers the picture's top.</summary>
    public static (SortLevel level, Ticker tk) Make(Opts o, SortData data)
    {
        var profile = new Dictionary<string, object> { ["coins"] = 100.0, ["gems"] = 600.0, ["sort"] = new Dictionary<string, object> { ["seen"] = true, ["lv"] = (double)o.Lv } };
        var tk = new Ticker(0);
        Ticker.Default = tk;
        var rnd = new Random(o.Seed);
        var level = new SortLevel("fridge", o.Lv, 832, 384, data, profile) { Random = rnd.NextDouble, ShowTwists = false, ShowBlitzRules = false, Rescue = false, AdsFree = true };
        level.MakeBoardHook = spec =>
        {
            int shelf = spec.Rows * spec.Cols;
            bool High(int i) => i < shelf && i / spec.Cols < o.Top;
            for (int tries = 0; ; tries++)
            {
                var b = Board.MakeBoard(spec, data.Pools["fridge"], level.Random, Props.Kinds);
                if (tries > 5000 || (!b.Pieces.Any(p => p.Home != null && High(p.Home.Value)) && !b.After.Values.Any(p => p.IsSlot && High(p.I)))) return b;
            }
        };
        return (level, tk);
    }

    /// <summary>The poster's options, `key=value` words after the output path: lv, seed, top (no squishy's home on the
    /// shelves above this row), home (squishies taken home first),
    /// fresh (1: one more taken home just before the shot, mid-hop for joy; freshms: how long before), drag (how far the next one is dragged from the
    /// tray toward its spot, 0-1; 0: none), after (ms from the drag to the shot), keys (the squishies to draw from,
    /// a,b,c), view (x,y,w dp: the part of the screen shown; default the whole height round the fridge and its door).</summary>
    public sealed class Opts
    {
        public int Lv = 10, Seed = 1, Home = 2, Top = 1;
        public bool Fresh = true, Probe;
        public double Drag = 0.7, After = 260, FreshMs = 380;
        public string[] Keys;
        public (double x, double y, double w)? View;

        public static Opts Parse(IEnumerable<string> words)
        {
            var o = new Opts();
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            foreach (var w in words)
            {
                int e = w.IndexOf('=');
                if (e < 0) continue;
                string k = w.Substring(0, e), v = w.Substring(e + 1);
                switch (k)
                {
                    case "lv": o.Lv = int.Parse(v); break;
                    case "seed": o.Seed = int.Parse(v); break;
                    case "home": o.Home = int.Parse(v); break;
                    case "top": o.Top = int.Parse(v); break;
                    case "fresh": o.Fresh = v == "1"; break;
                    case "drag": o.Drag = double.Parse(v, inv); break;
                    case "after": o.After = double.Parse(v, inv); break;
                    case "freshms": o.FreshMs = double.Parse(v, inv); break;
                    case "keys": o.Keys = v.Split(','); break;
                    case "probe": o.Probe = v == "1"; break;
                    case "view": { var p = v.Split(',').Select(x => double.Parse(x, inv)).ToArray(); o.View = (p[0], p[1], p[2]); break; }
                    default: throw new ArgumentException("unknown option " + k);
                }
            }
            return o;
        }
    }

    /// <summary>Plays the level to the poster's moment: the sorting; `Home` squishies taken home from the tray (a tap on
    /// each, a tap on its spot), shelves before door bins, top shelves first; with `Fresh` one more a moment before the
    /// shot (it hops for joy as it's shot); then one picked up from the tray and dragged `Drag` of the way to its spot (one
    /// whose home is on a shelf). `step` runs the clock (and the rigs, in stage-test) to a time.</summary>
    public static bool Play(SortLevel level, Ticker tk, Opts o, Action<double> step)
    {
        double end = tk.Now + 60000;
        while (level.Phase != "place" && tk.Now < end) step(tk.Now + 16);
        if (level.Phase != "place") { Console.WriteLine($"never got to the sorting ({level.Phase})"); return false; }
        step(tk.Now + 1500);
        var g = level.Geo; float ax = SortLevel.AreaX;
        var B = level.Board;
        List<int> InTray()
        {
            var play = level.Play;
            return Enumerable.Range(0, B.Pieces.Count).Where(i => B.Pieces[i].Home != null && !play.Locked.Contains(i) && !play.Gone.Contains(i) && play.At[i].IsTray)
                .OrderBy(i => g.IsDoor(B.Pieces[i].Home.Value) ? 0 : 1).ThenBy(i => B.Pieces[i].Home.Value).ToList();
        }
        Dragged = -1;
        // (the one dragged at the end, kept back: the one whose spot is nearest the fridge's middle)
        int cols = level.Spec.Cols, rows = level.Spec.Rows;
        double Off(int i) { int h = B.Pieces[i].Home.Value; return Math.Abs(h / cols - (rows - 1) / 2.0) + Math.Abs(h % cols - (cols - 1) / 2.0); }
        int keep = o.Drag > 0 ? InTray().Where(i => !g.IsDoor(B.Pieces[i].Home.Value)).OrderBy(Off).DefaultIfEmpty(-1).First() : -1;
        void Take(int k, double wait)
        {
            var from = SortGeometry.TrayCenter(level.TrayGeo, level.Play.At[k].I);
            var to = SortGeometry.SlotCenter(g, B.Pieces[k].Home.Value);
            level.Down(ax + from.x, from.y); level.Update(); level.Up(ax + from.x, from.y); level.Update();
            step(tk.Now + 200);
            level.Down(ax + to.x, to.y); level.Update(); level.Up(ax + to.x, to.y); level.Update();
            step(tk.Now + wait);
        }
        int taken = 0;
        foreach (var k in InTray()) { if (taken >= o.Home) break; if (k == keep) continue; Take(k, 1400); taken++; }
        step(tk.Now + 1200);
        double dragMs = o.Drag > 0 && keep >= 0 ? 12 * 16 + o.After : o.After;
        if (o.Fresh) { var k = InTray().FirstOrDefault(i => i != keep, -1); if (k >= 0) Take(k, Math.Max(0, o.FreshMs - dragMs)); }
        if (keep >= 0)
        {
            Dragged = keep;
            var tc = SortGeometry.TrayCenter(level.TrayGeo, level.Play.At[keep].I);
            var sc = SortGeometry.SlotCenter(g, B.Pieces[keep].Home.Value);
            level.Down(ax + tc.x, tc.y); level.Update();
            for (int i = 1; i <= 12; i++)
            {
                float f = (float)(o.Drag * i / 12);
                level.Move(ax + tc.x + (sc.x - tc.x) * f, tc.y + (sc.y + g.S * 0.42f - tc.y) * f);
                step(tk.Now + 16);
            }
        }
        step(tk.Now + o.After);
        level.Update();
        var at = level.Play.At;
        Console.WriteLine("  " + string.Join("  ", Enumerable.Range(0, B.Pieces.Count).Select(i => $"{Path.GetFileName(B.Pieces[i].Uri ?? "-")} {(level.Play.Gone.Contains(i) ? "gone" : at[i].IsTray ? "tray" + at[i].I : "spot" + at[i].I)}{(level.Play.Locked.Contains(i) ? " home" : "")}{(i == keep ? " dragged" : "")} (home {B.Pieces[i].Home?.ToString() ?? "-"})")));
        return true;
    }

    /// <summary>The squishy Play left dragged (-1: none).</summary>
    public static int Dragged = -1;

    /// <summary>The scene's layers: the level's, without its HUD (and the tray, once it's empty: a squishy's waiting place
    /// the card has no need of).</summary>
    public static List<SortLayer> Scene(SortLevel level)
    {
        bool trayEmpty = !Enumerable.Range(0, level.Board.Pieces.Count).Any(i => i != Dragged && !level.Play.Gone.Contains(i) && level.Play.At[i].IsTray);
        return level.Layers.Where(l => !Hud(l.Name) && !(trayEmpty && l.Name == "tray")).ToList();
    }

    /// <summary>The part of the screen shown (x, y, w dp; its height w / the card's aspect): the options', else the whole
    /// height round the fridge and its open door.</summary>
    public static (double x, double y, double w) View(Opts o, SortLevel level)
    {
        if (o.View != null) return o.View.Value;
        double w = 384.0 * OutW / OutH;
        var g = level.Geo;
        double cx = SortLevel.AreaX + g.Bx + g.BodyW / 2.0;
        return (Math.Max(0, Math.Min(832 - w, cx - w / 2)), 0, w);
    }

    public static int Run(string[] a)
    {
        string outPng = a[1];
        var o = Opts.Parse(a.Skip(2));
        var (level, tk) = Make(o, Only(Data(), o.Keys));
        level.Start();
        level.Update();
        if (!Play(level, tk, o, to => { while (tk.Now < to) { tk.Tick(Math.Min(tk.Now + 16, to)); level.Update(); } })) return 1;
        Console.WriteLine($"lv {o.Lv}: {level.Spec.Rows}x{level.Spec.Cols}, phase {level.Phase} at {tk.Now:0} ms");
        if (o.Probe) return 0;
        { var g = level.Geo; var t = level.TrayGeo; Console.WriteLine($"  fridge {SortLevel.AreaX + g.Bx:0.#},{g.By:0.#} {g.BodyW:0.#} x {g.BodyH + g.Feet:0.#} dp, tray {SortLevel.AreaX + t.Tx:0.#},{t.Ty:0.#} {t.Tw:0.#} x {t.Th:0.#}"); }
        var view = View(o, level);
        string bg = File.ReadAllText(Program.Res("Sort/bg.xml"));
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outPng)));
        Png.Write(outPng, OutW, OutH, Render.Draw(bg, Scene(level), new SquishSquad.Ui.Blitz.ICardView[0], OutW, OutH, view: view));
        Console.WriteLine($"  view {view.x:0.#},{view.y:0.#} {view.w:0.#} dp -> {outPng}");
        return 0;
    }
}
