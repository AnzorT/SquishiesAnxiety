// `sprites <km/h> [frames] [keep 0|1]` (2026-12-08): Slide & Splash's world cut into pictures as Unity cuts it, off
// Unity. Games/Yard/View/YardSprites.cs itself runs here, on the realm's stage, each frame; what it hands to Unity is
// counted by stand-ins: UiPiece (a picture drawn: its px), YardWorldPic (YardWorldPic.cs's own logic with no GPU: the
// world's still parts in 512 px tiles, at most Budget drawn a frame, their shapes made on one thread, in turn, at the
// A15's pace (the PC's time × YARD_A15X, default 4)). Every 300 frames: new world pictures, tiles drawn, frames with a
// tile in view still to come, the tiles alive (each 1 MB of texture on the phone), pictures redrawn, and YardSprites' own
// "[yardgap]" line (elements gone from the screen). The user's report on the phone: "items have flashes ... the sled
// itself sort of disappears", freezes, and the app killed for memory before the landing.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;
using SquishSquad.Games.Yard.View;
using SquishSquad.Vector;
using Box = SquishSquad.Vector.Box;

static partial class Program
{
    static readonly string Find = Environment.GetEnvironmentVariable("YARD_FIND");
    static readonly int[] FindAt = (Environment.GetEnvironmentVariable("YARD_FINDAT") ?? "30").Split(',').Select(int.Parse).ToArray();
    // (YARD_FINGER=<file>: a line a layer a frame, what the walk cut it into: its pictures' keys, markup, places, opacity,
    // elements; two builds' files are the same when a change to the walk changed nothing)
    static readonly string Finger = Environment.GetEnvironmentVariable("YARD_FINGER");
    static readonly bool FingerSeen = Environment.GetEnvironmentVariable("YARD_FINGERSEEN") == "1";   // (what's in the pictures only, in order, hidden elements taken out: for a change to how it's cut up)
    static readonly System.Text.StringBuilder _seen = new System.Text.StringBuilder();
    static System.IO.StreamWriter _finger;
    static System.Reflection.FieldInfo[] _segFields;
    static void FingerOf(YardSprites sp, int f, int layer)
    {
        const System.Reflection.BindingFlags bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
        _finger ??= new System.IO.StreamWriter(Finger) { AutoFlush = true };
        var segs = typeof(YardSprites).GetField("_segs", bf).GetValue(sp) as System.Collections.IList;
        ulong h = 14695981039346656037; int n = 0, chars = 0;
        void Mix(string t) { foreach (char c in t) h = (h ^ c) * 1099511628211; h = (h ^ 1) * 1099511628211; chars += t.Length; }
        foreach (var sg in segs)
        {
            _segFields ??= sg.GetType().GetFields(bf); n++;
            if (FingerSeen)
            {
                string mk = (string)sg.GetType().GetField("Markup").GetValue(sg), op = (string)sg.GetType().GetField("Open").GetValue(sg) ?? "", cl = (string)sg.GetType().GetField("Close").GetValue(sg) ?? "";
                _seen.Append(op.Length > 0 && mk.StartsWith(op, StringComparison.Ordinal) ? mk.Substring(op.Length, mk.Length - op.Length - cl.Length) : mk);
                continue;
            }
            foreach (var fi in _segFields)
            {
                var v = fi.GetValue(sg);
                Mix(v is Affine a ? FormattableString.Invariant($"{a.A:R} {a.B:R} {a.C:R} {a.D:R} {a.E:R} {a.F:R}") : v is IFormattable q ? q.ToString(null, System.Globalization.CultureInfo.InvariantCulture) : v?.ToString() ?? "null");
            }
        }
        foreach (var id in (List<int>)typeof(YardSprites).GetField("_segIds", bf).GetValue(sp)) Mix(id.ToString());
        if (FingerSeen)
        {
            // (its hidden elements taken out whole)
            string t = _seen.ToString(); _seen.Clear();
            for (int at; (at = t.IndexOf("display: none")) >= 0;)
            {
                int a = t.LastIndexOf('<', at), e = a, d = 0;
                do { int c = t.IndexOf('<', e); bool end = t[c + 1] == '/'; int g = t.IndexOf('>', c); d += end ? -1 : t[g - 1] == '/' ? 0 : 1; e = g + 1; } while (d > 0);
                t = t.Remove(a, e - a);
            }
            h = 14695981039346656037; Mix(t); _finger.WriteLine($"{f} {layer} {t.Length} {h:x16}");
            return;
        }
        _finger.WriteLine($"{f} {layer} {n} pictures {chars} chars {h:x16}");
    }
    static readonly int SegsAt = int.TryParse(Environment.GetEnvironmentVariable("YARD_SEGS"), out var sa) ? sa : -1;
    static int SpritesSim(double kmh, int frames, bool keep)
    {
        SquishSquad.App.PerfLab.YardKeep = keep;
        // (YARD_ALL=1: every style open, the best picked, as PerfLab yardall=1 on the phone: the Rainbow chute)
        if (Environment.GetEnvironmentVariable("YARD_ALL") == "1") YardJs.Locks("slide", new Dictionary<string, string> { ["rainbow"] = null, ["gold"] = null, ["wood"] = null, ["orange"] = null });
        if (!YardJs.Open("slide", "mittens")) { Console.Error.WriteLine("no slide game"); return 1; }
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        YardJs.Click("play");
        for (int i = 0; i < 30; i++) RigHost.Frame(16);
        var inst = Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "inst");
        var sprites = new YardSprites(new UnityEngine.Transform()) { Scrolls = true };
        var dom = new DomKeep();
        var cut = new YardDefs();
        var rx = new System.Text.RegularExpressions.Regex("<defs>(.*?)</defs>", System.Text.RegularExpressions.RegexOptions.Singleline);
        string defsAll = null, defsKey = null;
        // the A15's frame: the stage's 780 x 360 at ~1 dp a unit, a little in from the screen's corner
        var layer = Affine.Translate(26, 18); double suk = 1.0;
        var clip = new UnityEngine.Vector4(0, 0, 2340, 1080);
        int tilesDrawn = 0, late = 0, newPics = 0, maxLive = 0, picDraws = 0; long picPx = 0; double frameMs = 0, worstMs = 0;
        var sw = new Stopwatch();
        long aStep = 0, aRead = 0, aCut = 0; int landF = 0; int LandFrames = int.TryParse(Environment.GetEnvironmentVariable("YARD_LAND"), out var lf) ? lf : 0;   // bytes allocated: the game's step, the stage read into markup, YardSprites
        for (int f = 1; f <= frames; f++)
        {
            UnityEngine.Time.frameCount = f;
            YardWorldPic.SimNowMs = f * 16.667;
            string ph = Rt.ToStr(Rt.Get(Rt.Invoke(inst, "_state"), "phase"));
            // (kmh 0: it steers itself into the boosts, as PerfLab slidebot=1)
            if (kmh <= 0) { if (f % 30 == 1) Rt.Invoke(inst, "_bot", 1.0); }
            else if (ph == "ride" || ph == "ramp") Rt.Invoke(inst, "_setV", kmh);
            if (kmh > 0 && f % 120 == 0) YardJs.PadPress(f % 240 == 0 ? 0 : 1);
            long b0 = GC.GetAllocatedBytesForCurrentThread();
            RigHost.Frame(16);
            long b1 = GC.GetAllocatedBytesForCurrentThread(); aStep += b1 - b0;
            sw.Restart();
            var stage = YardJs.Stage();
            var layers = new List<(int i, List<V> kids)>();
            var defs = new System.Text.StringBuilder();
            for (int i = 0; i < stage.Count; i++)
            {
                if (YardJs.Tag(stage[i]) != "svg" || YardJs.Has(stage[i], "yg-cam")) continue;
                var cs = YardJs.Children(stage[i]);
                foreach (var c in cs) if (YardJs.Tag(c) == "defs") { var m = dom.Markup(c, f); sprites.Given(c.O, m); foreach (System.Text.RegularExpressions.Match mm in rx.Matches(m)) defs.Append(mm.Groups[1].Value); }
                layers.Add((i, cs));
            }
            string d = defs.ToString();
            if (d != defsKey) { defsKey = d; defsAll = d; }
            long b2 = GC.GetAllocatedBytesForCurrentThread(); aRead += b2 - b1;
            int order = 0;
            int np0 = YardWorldPic.NewCount, pd0 = SquishSquad.Ui.UiPiece.Draws; long px0 = SquishSquad.Ui.UiPiece.DrawPx;
            foreach (var (i, kids) in layers) { sprites.Layer(i, kids, defsAll, cut.For, ref order, layer, suk, clip, 20); if (Finger != null) FingerOf(sprites, f, i); }
            tilesDrawn += YardWorldPic.Drawn; if (YardWorldPic.Missing) late++;
            YardWorldPic.Missing = false;
            sprites.EndFrame();
            aCut += GC.GetAllocatedBytesForCurrentThread() - b2;
            double ms = sw.Elapsed.TotalMilliseconds; frameMs += ms; worstMs = Math.Max(worstMs, ms);
            newPics += YardWorldPic.NewCount - np0; picDraws += SquishSquad.Ui.UiPiece.Draws - pd0; picPx += SquishSquad.Ui.UiPiece.DrawPx - px0;
            maxLive = Math.Max(maxLive, YardWorldPic.TilesLive);
            bool land = ph != "ride" && ph != "ramp" && f > 600;
            if (land) landF++;
            if (land && landF % 15 == 0)
            {
                var fp = typeof(YardSprites).GetField("_pics", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(sprites) as System.Collections.ICollection;
                var fw = typeof(YardSprites).GetField("_worlds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(sprites) as System.Collections.ICollection;
                Console.WriteLine($"        stamps: looks drawn {YardStamps.Looks} ({YardStamps.Px / 1e6:0.0} Mpx), quads {YardStamps.Quads / 15} a frame, {YardStamps.Batches / 15.0:0.0} meshes"); YardStamps.Looks = YardStamps.Quads = YardStamps.Batches = 0; YardStamps.Px = 0;
                Console.WriteLine($"  {f,5} {ph,-6} 15 frames: new world pictures {newPics,3}, tiles drawn {tilesDrawn,3}, late {late,2}, tiles alive {YardWorldPic.TilesLive,4}, pictures made {SquishSquad.Ui.UiPiece.Made,4} so far, redrawn {picDraws,4} ({picPx / 1e6:0.0} Mpx), pictures {fp?.Count}, world pictures {fw?.Count}, allocated {(aStep + aRead + aCut) / 15 / 1024} KB a frame");
                tilesDrawn = late = newPics = maxLive = picDraws = 0; picPx = 0; frameMs = 0; worstMs = 0; aStep = aRead = aCut = 0;
            }
            // (YARD_FIND=<text>: at landing frames YARD_FINDAT (comma list), every picture whose markup holds it: shown or not)
            if (land && Find != null && Array.IndexOf(FindAt, landF) >= 0)
            {
                var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
                var segs = typeof(YardSprites).GetField("_segs", bf)?.GetValue(sprites) as System.Collections.IList;
                int si = 0; if (segs != null) foreach (var sg in segs) { var mk = (string)sg.GetType().GetField("Markup").GetValue(sg); var ky = (string)sg.GetType().GetField("Key").GetValue(sg); if (mk != null && mk.Contains(Find)) Console.WriteLine($"    f{landF} seg {si} {ky} still={sg.GetType().GetField("Still").GetValue(sg)} moving={sg.GetType().GetField("Moving").GetValue(sg)} small={sg.GetType().GetField("Small").GetValue(sg)} own={sg.GetType().GetField("Own").GetValue(sg)} {mk.Length} ch"); si++; }
                Console.WriteLine($"    f{landF} {segs?.Count} segs");
                var pics = typeof(YardSprites).GetField("_pics", bf)?.GetValue(sprites) as System.Collections.IDictionary;
                if (pics != null) foreach (System.Collections.DictionaryEntry e in pics) { var pc = e.Value; var pp = (SquishSquad.Ui.UiPiece)pc.GetType().GetField("P").GetValue(pc); if (pp.M != null && pp.M.Contains(Find)) Console.WriteLine($"    f{landF} pic {e.Key} used={pc.GetType().GetField("Used").GetValue(pc)} vis={pp.Visible} op={pp.Opacity} order={pp.Order} T={pp.Transform.A:0.00},{pp.Transform.E:0},{pp.Transform.F:0} {pp.M.Length} ch {pp.W:0}x{pp.H:0}"); }
                var wl = typeof(YardSprites).GetField("_worlds", bf)?.GetValue(sprites) as System.Collections.IDictionary;
                if (wl != null) foreach (System.Collections.DictionaryEntry e in wl) { var w = e.Value as YardWorldPic; if (w?.Src != null && w.Src.Contains(Find)) { Console.WriteLine($"    f{landF} world {e.Key} used={w.Used} on={w.Visible} blank={w.Blank} {w.Src.Length} ch"); if (Environment.GetEnvironmentVariable("YARD_DUMP") is string dd) System.IO.File.WriteAllText(System.IO.Path.Combine(dd, "f" + landF + "-" + ((string)e.Key).Replace(":", "_").Replace("#", "_") + ".txt"), w.Src + "\n-----DEFS-----\n" + w.SrcDefs); } }
            }
            // (YARD_SEGS=<frame>: every still picture of the world at that frame: its key, elements, chars)
            if (SegsAt == f)
            {
                var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
                var wl = typeof(YardSprites).GetField("_worlds", bf).GetValue(sprites) as System.Collections.IDictionary;
                foreach (System.Collections.DictionaryEntry e in wl) { var w = (YardWorldPic)e.Value; if (w.Used == f) Console.WriteLine($"    world {e.Key}: {w.NowIds?.Length} elements {(w.NowIds == null ? "" : string.Join(",", w.NowIds.Take(12)))}, {w.Src?.Length} ch"); }
            }
            if (!land && f % 300 == 0)
            {
                Console.WriteLine($"        stamps: looks drawn {YardStamps.Looks} ({YardStamps.Px / 1e6:0.0} Mpx), quads {YardStamps.Quads / 300} a frame, {YardStamps.Batches / 300.0:0.0} meshes"); YardStamps.Looks = YardStamps.Quads = YardStamps.Batches = 0; YardStamps.Px = 0;
                Console.WriteLine($"  {f,5} {ph,-6} new world pictures {newPics,4}, tiles drawn {tilesDrawn,4} ({tilesDrawn / 300.0:0.0} a frame), a tile late in {late,3} frames, tiles alive max {maxLive,4} (~{maxLive} MB), pictures made {SquishSquad.Ui.UiPiece.Made,4} so far, redrawn {picDraws,4} ({picPx / 1e6:0.0} Mpx), shapes thread behind {YardWorldPic.QueueMs:0} ms, YardSprites {frameMs / 300:0.0} ms a frame (worst {worstMs:0}) on the PC; allocated a frame: step {aStep / 300 / 1024} KB, stage read {aRead / 300 / 1024} KB, YardSprites {aCut / 300 / 1024} KB");
                lock (SquishSquad.App.PerfLog.Ms) { Console.WriteLine("        parts a frame: " + string.Join(", ", SquishSquad.App.PerfLog.Ms.OrderByDescending(x => x.Value).Select(x => $"{x.Key} {x.Value / 300:0.00} ms"))); SquishSquad.App.PerfLog.Ms.Clear(); }
                aStep = aRead = aCut = 0;
                tilesDrawn = late = newPics = maxLive = picDraws = 0; picPx = 0; frameMs = 0; worstMs = 0;
            }
            if (land && landF > LandFrames) break;
        }
        return 0;
    }
}

namespace UnityEngine
{
    public static class Time { public static int frameCount; }
    public class Transform { }
    public class GameObject { }
    public class Object { public static void Destroy(object o) { } }
    public static class Debug { public static void Log(object o) => Console.WriteLine("  " + o); public static void LogWarning(object o) => Console.WriteLine("  warning: " + o); }
    public struct Vector4
    {
        public float x, y, z, w;
        public Vector4(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; }
        public static bool operator ==(Vector4 a, Vector4 b) => a.x == b.x && a.y == b.y && a.z == b.z && a.w == b.w;
        public static bool operator !=(Vector4 a, Vector4 b) => !(a == b);
        public override bool Equals(object o) => o is Vector4 v && v == this;
        public override int GetHashCode() => x.GetHashCode() ^ y.GetHashCode();
    }
}

namespace SquishSquad.App
{
    public static class PerfLab { public static bool HalfShown = Environment.GetEnvironmentVariable("YARD_HALF") == "1"; public static bool BigTurn = Environment.GetEnvironmentVariable("YARD_BIGTURN") == "1"; public static bool YoungLog = Environment.GetEnvironmentVariable("YARD_YOUNGLOG") == "1"; public static bool GapSay = Environment.GetEnvironmentVariable("YARD_GAPSAY") == "1"; public static bool WorldTiles = true, YardKeep = true, YoungSmall = Environment.GetEnvironmentVariable("YARD_YOUNG") != "0", StillSprites = Environment.GetEnvironmentVariable("YARD_OWN") != "0"; public static int TileKeep = int.TryParse(Environment.GetEnvironmentVariable("YARD_TILEKEEP"), out var k) ? k : 30;
        public static bool Stamps = Environment.GetEnvironmentVariable("YARD_STAMPS") != "0";
        public static bool MoveGrow = Environment.GetEnvironmentVariable("YARD_MOVEGROW") == "1";
        public static bool BornGroup = Environment.GetEnvironmentVariable("YARD_BORN") != "0";
        public static bool HiddenSkip = Environment.GetEnvironmentVariable("YARD_HIDDEN") != "0", RunKeep = Environment.GetEnvironmentVariable("YARD_RUNKEEP") != "0";
        public static float MoveScale = float.TryParse(Environment.GetEnvironmentVariable("YARD_MOVESCALE"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var ms) ? ms : 0.5f; }
    // (round 6: YardSprites times its walk and its drawing; nothing is logged here)
    public static class PerfLog { public static readonly Dictionary<string, double> Ms = new Dictionary<string, double>(); public static long Mark() => System.Diagnostics.Stopwatch.GetTimestamp(); public static void Add(string part, long t0) => AddMs(part, (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency); public static void AddMs(string part, double ms) { lock (Ms) Ms[part] = (Ms.TryGetValue(part, out var x) ? x : 0) + ms; } }
}

namespace SquishSquad.Ui
{
    // a picture on screen: what it would cost to draw
    public sealed class UiPiece
    {
        public static float PxPerDp = 2.8125f;
        public static int Draws, Made; public static long DrawPx;
        public static UiPiece Create(UnityEngine.Transform root, string name, int order) { Made++; return new UiPiece { _name = name }; }
        public static int SayFrom = int.TryParse(Environment.GetEnvironmentVariable("YARD_SAYDRAW"), out var sf) ? sf : int.MaxValue;
        static readonly int SayFor = int.TryParse(Environment.GetEnvironmentVariable("YARD_SAYFOR"), out var sn) ? sn : 3;   // (frames)
        string _name;
        public bool Crop, CropCut, Visible, ToCome, Busy; public Affine Transform; public float Opacity, ClipRadius; public int Order; public UnityEngine.Vector4 ClipRect;
        public UnityEngine.GameObject gameObject = new UnityEngine.GameObject();
        string _m; float _w, _h; public string M => _m; public float W => _w; public float H => _h;
        public void SetSvg(string markup, float w, float h, float margin) { if (markup == _m && w == _w && h == _h) return; _m = markup; _w = w; _h = h; Draws++; DrawPx += (long)(w * PxPerDp * h * PxPerDp);
            if (UnityEngine.Time.frameCount >= SayFrom && UnityEngine.Time.frameCount < SayFrom + SayFor) Console.WriteLine($"    draw f{UnityEngine.Time.frameCount} {_name} {w:0}x{h:0} {markup.Length} ch: {System.Text.RegularExpressions.Regex.Replace(markup.Length > 400 ? markup.Substring(0, 400) : markup, @"\s+", " ")}"); }
    }
}

namespace SquishSquad.Games.Yard.View
{
    // YardStamps.cs with no GPU: the looks (their shapes made as there), how many were drawn, the quads
    sealed class YardStamps
    {
        public sealed class Kind { public string Markup; public bool Url, TooBig, Empty; public Box Units; public readonly List<double> At = new List<double>(); }
        readonly Dictionary<string, Kind> _kinds = new Dictionary<string, Kind>();
        public int Drew; public static int Looks, Quads, Batches; public static long Px;
        static readonly bool Say = Environment.GetEnvironmentVariable("YARD_SAYSTAMP") == "1";
        static string Solid(string m) => System.Text.RegularExpressions.Regex.Replace(System.Text.RegularExpressions.Regex.Replace(m, @"\s(?:clip-path|mask)=""[^""]*""|(?:clip-path|mask)\s*:\s*url\([^)]*\);?", ""), @"url\([^)]*\)", "#000");
        int _n;
        public YardStamps(UnityEngine.Transform root) { }
        public Kind Of(string markup, double s)
        {
            if (_kinds.TryGetValue(markup, out var k)) return k;
            _kinds[markup] = k = new Kind { Markup = markup, Url = markup.Contains("url(") };
            try
            {
                var sc = SvgScene.Compile(SvgMarkup.Parse("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1\" height=\"1\" overflow=\"visible\"><defs></defs>" + (k.Url ? Solid(markup) : markup) + "</svg>"), 1, 1, Affine.ScaleBy(s, s), null);
                var b = Box.Empty; Content(sc.Root.Children, ref b);
                if (b.IsEmpty) k.Empty = true;
                else { k.Units = new Box { X0 = b.X0 / s, Y0 = b.Y0 / s, X1 = b.X1 / s, Y1 = b.Y1 / s }; if ((Math.Max(b.W, b.H) > 2042 || b.W * b.H > 1024 * 1024) && markup.Length > 300) k.TooBig = true; }
            }
            catch (Exception) { k.TooBig = true; }
            return k;
        }
        static void Content(List<RenderNode> nodes, ref Box b) { foreach (var n in nodes) { if (n is FillNode f) b.Add(f.Shape.Bounds); else if (n is LayerNode l) Content(l.Children, ref b); } }
        public void Quad(Kind k, Affine toDp, double px, float op, string defs, ref int order, UnityEngine.Vector4 clip, float clipR)
        {
            Quads++; _n++;
            foreach (var a in k.At) if (px >= a * 0.3 && px <= a * (Math.Max(k.Units.W, k.Units.H) * a <= 60 ? 1.6 : 1.15)) return;
            k.At.Add(px); Drew++; Looks++; Px += (long)(k.Units.W * k.Units.H * px * px);
            if (Say) Console.WriteLine($"    look f{UnityEngine.Time.frameCount} {k.Units.W * px:0}x{k.Units.H * px:0} px {k.Markup.Length} ch: {(k.Markup.Length > 140 ? k.Markup.Substring(0, 140) : k.Markup)}");
        }
        public void End(ref int order, UnityEngine.Vector4 clip, float clipR) { if (_n > 0) { Batches++; order++; } _n = 0; }
        public void EndFrame() { }
        public void HideAll() { }
        public void Clear() { }
    }

    // YardWorldPic.cs's logic with no GPU (keep the two in step): sets of shapes made on one thread in turn, tiles drawn a
    // few a frame as they come near the view, let go when far
    sealed class YardWorldPic
    {
        const int T = 512, Gutter = 2, In = T - 2 * Gutter;
        public static int Drawn; public const int Budget = 3; public static bool Missing;
        public static void DropSpares() { }   // (round 6: the phone keeps 24 tiles for reuse; nothing here)
        public static bool HoldSwap; public static int HeldCount; public static bool Late, LateNow;
        const int HoldMax = 20;
        // (the sim's) the clock, the shapes thread's queue, counts
        public static double SimNowMs;
        public static double QueueMs => Math.Max(0, _threadFreeAt - SimNowMs);
        static double _threadFreeAt;
        static readonly double A15x = double.TryParse(Environment.GetEnvironmentVariable("YARD_A15X"), out var x) ? x : 4;
        public static int NewCount, TilesLive;

        sealed class Set { public string Markup, Defs; public double S0; public SvgScene Scene; public Box Box; public double ReadyAt; public bool Failed; public int[] Ids; public readonly Dictionary<long, Tile> Tiles = new Dictionary<long, Tile>(); public bool Ready => SimNowMs >= ReadyAt; }
        sealed class Tile { public bool Empty; public int Seen; }

        public int Used; public string Src, SrcDefs, DefsUsed; public string Path; public Affine PathM, M; public int KeptAt;
        int _held; bool _complete = true, _on;
        Set _now, _next;
        public bool Blank => (_now == null && _next != null && !_next.Failed) || (_now != null && !_complete);
        public bool Shows(int id) => _now != null && _now.Ids != null && Array.IndexOf(_now.Ids, id) >= 0;
        public int[] NowIds => _now?.Ids;
        public bool Visible => _on;
        public string Why() => _next == null ? "no next set" : !_next.Ready ? "shapes being made" : "tiles to come, " + _next.Tiles.Count + " there, held " + _held;
        static readonly bool Say = Environment.GetEnvironmentVariable("YARD_SAYNEW") == "1";
        public YardWorldPic(UnityEngine.Transform root, string name) { NewCount++; if (Say && UnityEngine.Time.frameCount > 600 && UnityEngine.Time.frameCount < 640) Console.WriteLine($"    new @{UnityEngine.Time.frameCount}: {name}"); }

        static void Make(Set s)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                var root = SvgMarkup.Parse("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1\" height=\"1\" overflow=\"visible\"><defs>" + s.Defs + "</defs>" + s.Markup + "</svg>");
                s.Scene = SvgScene.Compile(root, 1, 1, Affine.ScaleBy(s.S0, s.S0), null);
                var b = Box.Empty; Content(s.Scene.Root.Children, ref b); s.Box = b;
            }
            catch (Exception) { s.Failed = true; }
            double ms = sw.Elapsed.TotalMilliseconds * A15x;
            _threadFreeAt = Math.Max(_threadFreeAt, SimNowMs) + ms;
            s.ReadyAt = _threadFreeAt;
        }
        static void Content(List<RenderNode> nodes, ref Box b) { foreach (var n in nodes) { if (n is FillNode f) b.Add(f.Shape.Bounds); else if (n is LayerNode l) Content(l.Children, ref b); } }

        public void Show(string markup, string defs, double s0, List<int> ids = null, int idA = 0, int idN = 0)
        {
            if (Say && UnityEngine.Time.frameCount > 600 && UnityEngine.Time.frameCount < 640 && (_next ?? _now) != null && !string.Equals((_next ?? _now).Markup, markup, StringComparison.Ordinal)) Console.WriteLine($"    changed @{UnityEngine.Time.frameCount}: {markup.Length} chars, ids {(ids == null ? "" : string.Join(",", ids.GetRange(idA, idN)))}");
            var cur = _next ?? _now;
            if (cur != null && Math.Abs(s0 / cur.S0 - 1) <= 0.1 && string.Equals(cur.Markup, markup, StringComparison.Ordinal) && string.Equals(cur.Defs, defs, StringComparison.Ordinal)) return;
            if (_next != null) { if (!_next.Ready) return; Free(_next); }
            _next = new Set { Markup = markup, Defs = defs, S0 = s0, Ids = ids != null ? ids.GetRange(idA, idN).ToArray() : null };
            Make(_next);
        }

        public void Place(Affine unitsToDp, Box vis, int order, float opacity, UnityEngine.Vector4 clip, float clipR)
        {
            if (_next != null && _next.Ready)
            {
                if (_next.Failed) { Free(_next); _next = null; if (_now == null) return; }
                else
                {
                    bool all = Tiles(_next, vis);
                    if (all && _now != null && HoldSwap && ++_held <= HoldMax) { all = false; HeldCount++; }
                    if (all || _now == null) { Free(_now); _now = _next; _next = null; _held = 0; }
                }
            }
            if (_now == null) { _on = false; if (_next != null) Missing = true; return; }
            _complete = Tiles(_now, vis);
            if (!_complete) Missing = true;
            _on = opacity > 0;
        }
        public void Hide() => _on = false;
        public void Follow(Affine unitsToDp, Box vis) { if (_now != null) Place(unitsToDp, vis, 0, 1, default, 0); }

        static long Key(int x, int y) => ((long)x << 32) | (uint)y;
        static int Floor(double v) => (int)Math.Floor(v);
        bool Tiles(Set s, Box vis)
        {
            if (s.Box.IsEmpty) return true;
            int now = UnityEngine.Time.frameCount;
            double x0 = Math.Max(vis.X0 * s.S0, s.Box.X0 - 2), y0 = Math.Max(vis.Y0 * s.S0, s.Box.Y0 - 2), x1 = Math.Min(vis.X1 * s.S0, s.Box.X1 + 2), y1 = Math.Min(vis.Y1 * s.S0, s.Box.Y1 + 2);
            bool all = true;
            if (x1 > x0 && y1 > y0)
                for (int y = Floor(y0 / In); y <= Floor(y1 / In); y++)
                    for (int x = Floor(x0 / In); x <= Floor(x1 / In); x++)
                        if (!Have(s, x, y, now, Drawn < (SquishSquad.App.PerfLab.HalfShown ? Budget : 2 * Budget))) { all = false; LateNow = true; }
            if (Drawn < Budget && (!Late || SquishSquad.App.PerfLab.HalfShown))
            {
                double ax0 = Math.Max(vis.X0 * s.S0 - In, s.Box.X0 - 2), ay0 = Math.Max(vis.Y0 * s.S0 - In * 0.5, s.Box.Y0 - 2), ax1 = Math.Min(vis.X1 * s.S0 + In, s.Box.X1 + 2), ay1 = Math.Min(vis.Y1 * s.S0 + In * 0.5, s.Box.Y1 + 2);
                for (int y = Floor(ay0 / In); ax1 > ax0 && y <= Floor(ay1 / In) && Drawn < Budget; y++)
                    for (int x = Floor(ax0 / In); x <= Floor(ax1 / In) && Drawn < Budget; x++)
                        Have(s, x, y, now, true);
            }
            if ((now & 7) == 0)
            {
                List<long> gone = null;
                foreach (var kv in s.Tiles) if (now - kv.Value.Seen > SquishSquad.App.PerfLab.TileKeep) (gone ??= new List<long>()).Add(kv.Key);
                if (gone != null) foreach (var k in gone) { if (!s.Tiles[k].Empty) TilesLive--; s.Tiles.Remove(k); }
            }
            return all;
        }
        bool Have(Set s, int x, int y, int now, bool draw)
        {
            if (s.Tiles.TryGetValue(Key(x, y), out var t)) { t.Seen = now; return true; }
            var cell = new Box { X0 = x * In - Gutter, Y0 = y * In - Gutter, X1 = x * In - Gutter + T, Y1 = y * In - Gutter + T };
            if (!Touches(s.Scene.Root.Children, cell)) { s.Tiles[Key(x, y)] = new Tile { Empty = true, Seen = now }; return true; }
            if (!draw) return false;
            Drawn++; TilesLive++;
            s.Tiles[Key(x, y)] = new Tile { Seen = now };
            return true;
        }
        static bool Touches(List<RenderNode> nodes, Box c)
        {
            foreach (var n in nodes)
            {
                if (n is FillNode f) { var b = f.Shape.Bounds; if (!b.IsEmpty && b.X0 - 2 < c.X1 && b.X1 + 2 > c.X0 && b.Y0 - 2 < c.Y1 && b.Y1 + 2 > c.Y0) return true; }
                else if (n is LayerNode l) { if (l.Filter != null || Touches(l.Children, c)) return true; }
            }
            return false;
        }
        void Free(Set s) { if (s == null) return; foreach (var t in s.Tiles.Values) if (!t.Empty) TilesLive--; s.Tiles.Clear(); }
        public void Dispose() { Free(_now); Free(_next); _now = _next = null; }
    }
}
