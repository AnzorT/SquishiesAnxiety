// `minute <dir> [seconds]`: Feed the Squad from the press on its card, a frame every 1/30 s (f00000.svg...): KITCHEN GAMES at
// rest 1 s, the press, WHO'S HUNGRY?, the hungriest tapped, HOW TO PLAY as on its first time, then its liked foods
// dragged to it (FeedFlowView.Down / Move / Up; the platter turned by its arrows) till it's full, and the next squishy.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Feed;
using SquishSquad.Games.Shared;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static partial class Program
{
    static readonly Dictionary<string, string> _dataFile = new Dictionary<string, string>();
    // (pictures given as data: URIs written out once: read again every frame they were slow to decode)
    static string Files(string svg) => System.Text.RegularExpressions.Regex.Replace(
        // (pictures named inside markup, HOW TO PLAY's: their Resources files)
        System.Text.RegularExpressions.Regex.Replace(svg, "href=\"([A-Z][A-Za-z]+/[^\"#:]+)\"", mm => PicUri(mm.Groups[1].Value) is string u ? "href=\"" + u + "\"" : mm.Value), "data:image/(png|jpeg);base64,([^\"]{3000,})", mm =>
    {
        string key = mm.Length + mm.Value.Substring(0, 400) + mm.Value.Substring(mm.Length - 400);
        if (!_dataFile.TryGetValue(key, out var f))
        {
            f = Path.Combine(Path.GetTempPath(), "feed-minute-" + _dataFile.Count + (mm.Groups[1].Value == "png" ? ".png" : ".jpg"));
            File.WriteAllBytes(f, Convert.FromBase64String(mm.Groups[2].Value)); _dataFile[key] = f;
        }
        return new Uri(f).AbsoluteUri;
    });

    static int Minute(string dir, double seconds)
    {
        Clear(dir);
        using (var gz = new System.IO.Compression.GZipStream(File.OpenRead(Path.Combine(Res, "Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress))
        {
            var bundle = System.Text.Json.Nodes.JsonNode.Parse(gz).AsObject();
            if (!RigHost.Boot(p => bundle.TryGetPropertyValue(p, out var b) && b != null ? b.GetValue<string>() : null)) { Console.WriteLine(string.Join("\n", RigHost.BootErrors)); return 2; }
        }
        RigHost.Unguard();
        FeedHowTo.ReadText = ReadText;
        var seen = new HashSet<string>(); HowToOverlay.WasSeen = k => seen.Contains(k); HowToOverlay.MarkSeen = k => seen.Add(k);
        var m = new Film { Dir = dir, Max = (int)(seconds * 30) }; m.Tk = new Ticker(m.Now); Ticker.Default = m.Tk;
        var squad = new[] { "mittens", "frybo", "bao", "mallow", "peachy", "poppy" };
        var food = new Dictionary<string, double> { ["mittens"] = 34, ["frybo"] = 48, ["bao"] = 66, ["mallow"] = 71, ["peachy"] = 83, ["poppy"] = 92 };
        var stock = new Dictionary<string, int>(); foreach (var f in FoodLists.Foods) stock[f] = 3 + f.Length % 3; int ver = 0;
        var rig = new Live();
        var game = new FeedView(W0, H0, squad, squad[0], null, ReadText, () => m.Now)
        {
            Rig = rig, CountOf = f => stock[f], OpenOf = f => true, Used = f => { stock[f]--; ver++; }, StockVersion = () => ver,
            MeterLoad = k => food[k], MeterSave = (k, x) => food[k] = x,
        };
        var v = new FeedFlowView(W0, H0, squad, game, () => m.Now) { Hunger = k => food[k], NameOf = k => char.ToUpperInvariant(k[0]) + k.Substring(1) };
        m.V = v; v.Open(FeedFlowView.Page.Games);
        string kitchen = new Uri(Path.Combine(Res, "Feed/kitchen.png")).AbsoluteUri;
        m.Draw = () =>
        {
            var ps = v.Pieces(); string cr = null;
            foreach (var p in ps) if (p.Slot)
            {
                if (rig.Key != p.SlotKey) { rig.Key = p.SlotKey; rig.Id = RigHost.Mount(p.SlotKey); for (int i = 0; i < 20; i++) RigHost.Frame(16); rig.Play("idle"); }
                cr = "";
            }
            if (rig.Id >= 0) RigHost.Frame(Film.Dt);
            if (cr != null) cr = RigHost.Svg(rig.Id);
            return Files(Compose(Solids(ps), W0, H0, cr, kitchen, "grain1024.png", null));
        };
        void Free() { while (game.Busy || game.Held >= 0 || game.Spinning) m.Step(); }
        try
        {
            m.FirstTap(v.BoxOf("card").Value);
            while (true)
            {
                m.Run(1300);
                var key = squad.OrderBy(k => food[k]).First();
                m.Say($"WHO'S HUNGRY?: {key} ({food[key]:0})"); m.Tap(v.BoxOf("tile:" + key));
                m.HowTo(v.HowTo); m.Run(500);
                var given = new HashSet<string>();
                while (food[key] < 96)
                {
                    Free();
                    // its best-liked food in view it hasn't had; none it likes there: the platter turned a plate or two on
                    string best = null; int lv = 0;
                    for (int s = 0; s < FeedView.Slots; s++)
                    {
                        if (!game.InView(s) || given.Contains(FoodLists.Foods[s])) continue;
                        var (sx, sy) = game.SlotAt(s); if (sy < 50 || sy > H0 - 30) continue;
                        int l = FoodLists.Level(key, FoodLists.Foods[s]); if (l > lv) { lv = l; best = FoodLists.Foods[s]; }
                    }
                    if (lv < 4) { var a = game.ArrowBox(false); for (int i = 0; i < 2; i++) { m.Tap(a); m.Run(180); } Free(); m.Run(150); continue; }
                    int slot = Array.IndexOf(FoodLists.Foods, best); given.Add(best);
                    var (x0, y0) = game.SlotAt(slot); m.Go(x0, y0, 9); m.Down(x0, y0); m.Run(120);
                    double cx = game.BoxX + game.BoxS / 2, cy = game.BoxY + game.BoxS * 0.45;
                    for (int i = 1; i <= 26; i++) { double u = i / 26.0, e = u * u * (3 - 2 * u); m.Move(x0 + (cx - x0) * e, y0 + (cy - y0) * e - Math.Sin(u * Math.PI) * 30); m.Step(); }
                    for (int i = 0; i < 14; i++) { m.Move(cx + Math.Sin(i * 0.2) * 14, cy + Math.Sin(i * 0.13) * 6); m.Step(); }
                    m.Up(); m.Off(); double was = food[key]; m.Step(); Free(); m.Run(300);
                    m.Say($"{best} (level {lv}): {was:0} -> {food[key]:0}");
                }
                m.Run(1200); m.Tap(36, 34); m.Say(key + " is full, back to WHO'S HUNGRY?");
            }
        }
        catch (FilmOver) { }
        Console.WriteLine($"minute: {m.N} frames, {game.Given} meals; Food: {string.Join(", ", food.Select(k => k.Key + " " + k.Value.ToString("0")))}");
        return 0;
    }
    const float W0 = 832, H0 = 384;

    // ---- the film: 30 frames a second, <dir>/f00000.svg..., the finger drawn where it touches (a white circle)
    sealed class FilmOver : Exception { }
    sealed class Film
    {
        public const double Dt = 1000.0 / 30;
        public string Dir; public int N, Max; public double Now = 1000; public Ticker Tk;
        public IScreenView V; public Func<string> Draw;   // (steps the view and the rig, gives the frame's SVG)
        public double Fx, Fy; double _o, _r = 26; bool _down, _near;
        public List<string> Log = new List<string>();
        public void Say(string s) { var t = $"{N / 30.0 - 1:0.0} s  {s}"; Log.Add(t); Console.WriteLine("  " + t); }
        public void Step()
        {
            if (N >= Max) throw new FilmOver();
            Now += Dt; Tk.Tick(Now);
            var svg = Draw();
            _o += ((_near || _down ? 1 : 0) - _o) * 0.35; _r += ((_down ? 18 : 26) - _r) * 0.5;
            if (_o > 0.03)
            {
                string I(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
                int e = svg.LastIndexOf("</svg>", StringComparison.Ordinal);
                svg = svg.Substring(0, e) + $"<circle cx=\"{I(Fx)}\" cy=\"{I(Fy)}\" r=\"{I(_r)}\" fill=\"#ffffff\" fill-opacity=\"{I(0.5 * _o)}\" stroke=\"#3a2a4a\" stroke-opacity=\"{I(0.55 * _o)}\" stroke-width=\"2\"/></svg>";
            }
            File.WriteAllText(Path.Combine(Dir, $"f{N:00000}.svg"), svg); N++;
        }
        public void Run(double ms) { for (double t = 0; t < ms - 1; t += Dt) Step(); }
        public void Near(double x, double y) { if (_o < 0.1) { Fx = x; Fy = y; } _near = true; }
        // the finger to a point in the air, eased
        public void Go(double x, double y, int frames)
        {
            if (_o < 0.1) { Fx = x; Fy = y; _near = true; for (int i = 0; i < 5; i++) Step(); return; }
            double x0 = Fx, y0 = Fy; _near = true;
            for (int i = 1; i <= frames; i++) { double u = (double)i / frames, e = u * u * (3 - 2 * u); Fx = x0 + (x - x0) * e; Fy = y0 + (y - y0) * e; Step(); }
        }
        public void Down(double x, double y) { Fx = x; Fy = y; _down = _near = true; V.Down((float)x, (float)y); }
        public void Move(double x, double y) { Fx = x; Fy = y; V.Move((float)x, (float)y); }
        public void Up() { V.Up((float)Fx, (float)Fy); _down = false; }
        public void Off() { _near = false; }
        public void Tap(double x, double y, int go = 7) { Go(x, y, go); Down(x, y); for (int i = 0; i < 4; i++) Step(); Up(); Off(); Step(); }
        public void Tap((float x, float y, float w, float h)? b) { if (!b.HasValue) throw new Exception("nothing to tap at " + N); var c = b.Value; Tap(c.x + c.w / 2, c.y + c.h / 2); }
        /// <summary>The first press, exactly 1 s in: the finger comes down from 0.82 s.</summary>
        public void FirstTap((float x, float y, float w, float h) c)
        {
            double x = c.x + c.w / 2, y = c.y + c.h * 0.62;
            while (N < 24) Step();
            Near(x, y); while (N < 28) Step();
            Down(x, y); while (N < 31) Step();
            Up(); Off(); Say("the card pressed");
        }
        // HOW TO PLAY up by itself: read, its pages turned, GOT IT!
        public void HowTo(HowToOverlay h, double read = 2300)
        {
            for (int i = 0; i < 12 && !h.Open; i++) Step();
            if (!h.Open) return;
            Say("HOW TO PLAY"); Run(read);
            var st = System.Linq.Enumerable.FirstOrDefault(System.Linq.Enumerable.OfType<HowToSteps>(h.Card.Items));
            void Btn(CardButton b) { var p = b.Face.Transform.Apply(new Vec2(b.W / 2, b.H / 2)); Tap(p.X, p.Y); }
            for (int k = 1; st != null && k < st.Pages; k++) { Btn(System.Linq.Enumerable.ToList(st.Buttons)[1]); Run(1700); }
            foreach (var b in h.Card.Buttons) if (b.Look != null && b.Look.Label == "GOT IT!") { Btn(b); break; }
            Say("GOT IT!"); Run(350);
        }
    }
    // (a solid piece, HOW TO PLAY's dim: this harness's Compose draws only markup and pictures)
    static List<ScreenPiece> Solids(List<ScreenPiece> l)
    {
        var o = new List<ScreenPiece>(l.Count);
        foreach (var p in l) o.Add(p.Solid == null || p.Svg != null ? p : new ScreenPiece { Id = p.Id, Svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\"><rect width=\"{p.W.ToString(CultureInfo.InvariantCulture)}\" height=\"{p.H.ToString(CultureInfo.InvariantCulture)}\" fill=\"{p.Solid}\"/></svg>", W = p.W, H = p.H, Transform = p.Transform, Opacity = p.Opacity, Clip = p.Clip });
        return o;
    }
    static void Clear(string dir) { Directory.CreateDirectory(dir); foreach (var f in Directory.GetFiles(dir, "f*.svg")) File.Delete(f); }
    static readonly System.Reflection.BindingFlags Any = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;
    static double Num(object o, string f) => Convert.ToDouble(o.GetType().GetField(f, Any).GetValue(o));
}
