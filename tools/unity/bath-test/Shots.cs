// Bubble Scrub's pages and the game's moments, each one SVG (<dir>/<name>.svg), as Unity draws them (832 x 384 dp: the
// A15): the Bathroom Games page, WHO NEEDS A BATH? (the room aside, the demo squishy under its foam cap, the squad's
// tiles), BATH TIME (everyone on the mat), the tub with its arrows, one picked, the scrub's moments, the shampoo's, the
// rinse, squeaky clean, the towel, the cold water, and the whole bath played to its result ("All clean!"), all by touches.
//   dotnet run -c Release --project tools/unity/bath-test -- shots <dir>
//   node tools/unity/bath-test/shots.mjs <dir> [scale]          draws them (PNG)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Bath;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;

static partial class Program
{
    public const float W = 832, H = 384;

    // a squad of eight owned, their clean meters as the house would have them (0..100)
    static readonly string[] Owned = { "mittens", "nibbles", "biscuit", "duchess", "bao", "pip", "mallow", "nimbo" };
    static readonly Dictionary<string, double> Cl = new Dictionary<string, double> { ["mittens"] = 22, ["nibbles"] = 64, ["biscuit"] = 18, ["duchess"] = 45, ["bao"] = 30, ["pip"] = 96, ["mallow"] = 70, ["nimbo"] = 80 };

    // the rigs the pieces ask for (by the piece's id), as ScreenHost does in Unity: mounted once, their move and ext given
    // whenever the piece's numbers change; the id handed back (RigSlot.Mounted) for the game's reads
    sealed class Mounted { public int Id; public string Key; public int Move = -1, Ext = -1; }
    static readonly Dictionary<string, Mounted> Rigs = new Dictionary<string, Mounted>();
    static void SyncRigs(List<ScreenPiece> pieces)
    {
        foreach (var p in pieces)
        {
            if (p.Rig == null) continue;
            if (!Rigs.TryGetValue(p.Id, out var m) || m.Key != p.Rig.Key)
            {
                m = new Mounted { Id = RigHost.Mount(p.Rig.Key), Key = p.Rig.Key };
                Rigs[p.Id] = m; RigHost.Fidgets(m.Id, false);   // (as SlotCreature: no looking about by itself)
                for (int i = 0; i < 10; i++) RigHost.Frame(16);
            }
            p.Rig.Mounted = m.Id;
            if (m.Move != p.Rig.MoveSeq) { m.Move = p.Rig.MoveSeq; RigHost.Native("playMove", m.Id, m.Key, p.Rig.Move); }
            if (m.Ext != p.Rig.ExtSeq) { m.Ext = p.Rig.ExtSeq; RigHost.Ext(m.Id, p.Rig.Ext); }
        }
    }

    // ---- one SVG a frame -----------------------------------------------------------------------------------------------
    // (as SlotCreature colours a cold one in Unity: VectorShow.shader's _Sat, then _Tint)
    static string ColdMatrix(double c)
    {
        double sat = 1 - 0.68 * c; double[] tint = { 1 - 0.28 * c, 1 + 0.02 * c, 1 + 0.3 * c }, l = { 0.2126, 0.7152, 0.0722 }; var m = new System.Text.StringBuilder();
        for (int i = 0; i < 3; i++) { for (int j = 0; j < 3; j++) m.Append(F(tint[i] * ((1 - sat) * l[j] + (i == j ? sat : 0)))).Append(' '); m.Append("0 0 "); }
        return "<feColorMatrix values=\"" + m + "0 0 0 1 0\"/>";
    }
    static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    static string PicFile(string res)
    {
        foreach (var ext in new[] { ".png", ".jpg", ".png.bytes", ".jpg.bytes", ".bytes", "" })
        {
            var f = Path.Combine(Res, res + ext);
            if (!File.Exists(f)) continue;
            if (f.EndsWith(".bytes"))
            {
                // (Chrome needs the real extension)
                var tmp = Path.Combine(Path.GetTempPath(), "bath-test-" + res.Replace('/', '_').Replace(".png", "").Replace(".jpg", "") + (f.Contains(".jpg") ? ".jpg" : ".png"));
                if (!File.Exists(tmp)) File.Copy(f, tmp);
                return new Uri(tmp).AbsoluteUri;
            }
            return new Uri(f).AbsoluteUri;
        }
        return null;
    }
    static int _n;
    static string Compose(List<ScreenPiece> pieces, float w, float h, string bg = "#cfeee8")
    {
        var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"0 0 {F(w)} {F(h)}\" style=\"background:{bg}\">");
        foreach (var p in pieces)
        {
            if (p.Opacity <= 0) continue;
            var m = p.Transform;
            string mat = $"matrix({F(m.A)} {F(m.B)} {F(m.C)} {F(m.D)} {F(m.E)} {F(m.F)})";
            string clip = "";
            if (p.Clip != null)
            {
                string id = "clip" + (_n++);
                sb.Append($"<clipPath id=\"{id}\"><rect x=\"{F(p.Clip[0])}\" y=\"{F(p.Clip[1])}\" width=\"{F(p.Clip[2])}\" height=\"{F(p.Clip[3])}\" rx=\"{F(p.Clip[4])}\"/></clipPath>");
                clip = $"<g clip-path=\"url(#{id})\">";
            }
            if (p.Rig != null)
            {
                if (!Rigs.TryGetValue(p.Id, out var r)) continue;
                var creature = RigHost.Svg(r.Id);
                int a0 = creature.IndexOf('>') + 1, b0 = creature.LastIndexOf("</svg>", StringComparison.Ordinal);
                var head = creature.Substring(0, a0);
                var vbm = Regex.Match(head, "viewBox=\"([^\"]+)\"");
                string vb = vbm.Success ? vbm.Groups[1].Value : "0 0 100 100";
                var inner = Uniq(creature.Substring(a0, b0 - a0)).Replace("href=\"grain\"", "href=\"grain1024.png\"");
                if (p.Rig.Cold > 0.005f) sb.Append($"<filter id=\"cold{(int)(p.Rig.Cold * 100)}\" color-interpolation-filters=\"sRGB\">{ColdMatrix(p.Rig.Cold)}</filter>");
                sb.Append(clip).Append($"<g transform=\"{mat}\"{(p.Opacity < 1 ? $" opacity=\"{F(p.Opacity)}\"" : "")}{(p.Rig.Cold > 0.005f ? $" filter=\"url(#cold{(int)(p.Rig.Cold * 100)})\"" : p.Rig.Tint < 0.995f ? $" style=\"filter:brightness({F(p.Rig.Tint)})\"" : "")}><svg x=\"0\" y=\"0\" width=\"100\" height=\"100\" viewBox=\"{vb}\" overflow=\"visible\">{inner}</svg></g>");
                if (clip.Length > 0) sb.Append("</g>");
                continue;
            }
            string svg = p.Picture != null
                ? $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(p.W)}\" height=\"{F(p.H)}\"><image href=\"{PicFile(p.Picture)}\" x=\"0\" y=\"0\" width=\"{F(p.W)}\" height=\"{F(p.H)}\" preserveAspectRatio=\"none\"/></svg>"
                : p.Svg;
            if (string.IsNullOrEmpty(svg)) continue;
            int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal);
            var body = Uniq(svg.Substring(a, b - a));
            sb.Append(clip).Append($"<g transform=\"{mat}\"");
            if (p.Opacity < 1) sb.Append($" opacity=\"{F(p.Opacity)}\"");
            sb.Append('>').Append(body).Append("</g>");
            if (clip.Length > 0) sb.Append("</g>");
        }
        sb.Append("</svg>");
        return sb.ToString();
    }
    static string Uniq(string body)
    {
        var pre = "q" + (_n++) + "-";
        body = body.Replace("id=\"", "id=\"" + pre).Replace("href=\"#", "href=\"#" + pre).Replace("url(#", "url(#" + pre);
        return Regex.Replace(body, "href=\"([A-Z][A-Za-z]+/[^\"#:]+)\"", m => { var f = PicFile(m.Groups[1].Value); return f != null ? "href=\"" + f + "\"" : m.Value; });
    }

    static (int, int) StillSizeOf(string key)
    {
        var f = Path.Combine(Res, "Characters/still/" + key + ".png.bytes");
        if (!File.Exists(f)) return (300, 330);
        var b = new byte[24]; using (var s = File.OpenRead(f)) s.Read(b, 0, 24);
        return ((b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19], (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23]);
    }

    // ---- the six tubs (2026-12-13): each one full (as many as it holds, all dirty), a moment into the bath -------------
    static int TubShots(string dir, int tier)
    {
        BootRig();
        Card.LoadXml = n => File.ReadAllText(Path.Combine(Res, "Cards", n + ".xml"));
        Directory.CreateDirectory(dir);
        int bad = 0;
        for (int t = 1; t <= 6; t++)
        {
            double now = 1000; string rec = "";
            var cl = new Dictionary<string, double>(); for (int i = 0; i < Owned.Length; i++) cl[Owned[i]] = 15 + i * 5;
            var v = new BathFlowView(W, H, Owned, () => now)
            {
                Clean = k => cl.TryGetValue(k, out var c) ? c : 50, SetClean = (k, c) => cl[k] = c, StillSize = StillSizeOf,
                LoadRecord = () => rec, SaveRecord = s => rec = s, Tier = tier, Tub = t,
            };
            v.Open(BathFlowView.Page.Games);
            var g = v.Play;
            void Step(double ms = 33.3) { now += ms; var p = v.Pieces(); SyncRigs(p); RigHost.Frame(ms); g.ReadPoints(BathRigPoints.Read, BathRigPoints.Rest, BathRigPoints.HideShadow); }
            v.TestGo(BathFlowView.Page.Pick); for (int f = 0; f < 45; f++) Step();
            int picks = g.Picks.Count;
            v.TestBath(); for (int f = 0; f < 150; f++) Step();
            now += 16; var pieces = v.Pieces(); SyncRigs(pieces); RigHost.Frame(16); g.ReadPoints(BathRigPoints.Read, BathRigPoints.Rest, BathRigPoints.HideShadow);
            File.WriteAllText(Path.Combine(dir, "tub-" + t + ".svg"), Compose(pieces, W, H));
            bool ok = picks == t && g.Squad.Count == t;
            if (!ok) bad++;
            Console.WriteLine((ok ? "  ok  " : "  BAD ") + "tub " + t + ": " + picks + " picked, " + g.Squad.Count + " in the bath");
        }
        Console.WriteLine(bad == 0 ? "tubs: all ok" : "tubs: " + bad + " failed");
        return bad;
    }

    // ---- the shots -------------------------------------------------------------------------------------------------------
    static int Shots(string dir, int tier)
    {
        BootRig();
        Card.LoadXml = n => File.ReadAllText(Path.Combine(Res, "Cards", n + ".xml"));
        Directory.CreateDirectory(dir);
        double now = 1000;
        string rec = "";
        var cl = new Dictionary<string, double>(Cl);
        var v = new BathFlowView(W, H, Owned, () => now)
        {
            Clean = k => cl.TryGetValue(k, out var c) ? c : 50, SetClean = (k, c) => cl[k] = c, StillSize = StillSizeOf,
            LoadRecord = () => rec, SaveRecord = s => rec = s, Tier = tier,
        };
        v.Open(BathFlowView.Page.Games);
        var g = v.Play;
        void Step(double ms = 33.3)
        {
            now += ms;
            var p = v.Pieces(); SyncRigs(p); RigHost.Frame(ms);
            g.ReadPoints(BathRigPoints.Read, BathRigPoints.Rest, BathRigPoints.HideShadow);
        }
        void Run(double ms) { for (double t = 0; t < ms; t += 33.3) Step(); }
        void Shot(string name, double ms = 0)
        {
            Run(ms);
            now += 16;
            var pieces = v.Pieces(); SyncRigs(pieces); RigHost.Frame(16); g.ReadPoints(BathRigPoints.Read, BathRigPoints.Rest, BathRigPoints.HideShadow);
            File.WriteAllText(Path.Combine(dir, name + ".svg"), Compose(pieces, W, H));
            Console.WriteLine("shot " + name + ": " + pieces.Count + " pieces, mode " + g.Mode + ", meter " + g.TestMeter().ToString("0.00"));
        }
        // the games page's poster scene (since 2026-12-11 the window of its poster card, Resources/Posters/bath.png.bytes:
        // tools/unity/game-posters, which widens this to the window's shape and draws it x4):
        // the tub at the shampoo, no HUD, cut to the tub and its three
        void Poster()
        {
            g.ShowHud = false;
            var pieces = v.Pieces(); SyncRigs(pieces);
            g.ShowHud = true;
            var full = Compose(pieces, W, H);
            double k = Math.Max(W / 1170.0, H / 540.0), x0 = 296 * k, y0 = 150 * k, cw = 604 * k, ch = 300 * k;
            int a = full.IndexOf('>') + 1;
            var crop = $"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"404\" height=\"200.5\" viewBox=\"{F(x0)} {F(y0)} {F(cw)} {F(ch)}\" preserveAspectRatio=\"xMidYMid slice\">" + full.Substring(a);
            Directory.CreateDirectory(Path.Combine(dir, "poster"));
            File.WriteAllText(Path.Combine(dir, "poster", "poster.svg"), crop);
            Console.WriteLine("poster");
        }
        // one in the tub tapped (seat -1: the middle), a button pressed, the wash played to `till` s of it (or its end)
        void Tap(double x, double y) { v.Down((float)x, (float)y); Step(); Step(); v.Up((float)x, (float)y); Step(); }
        bool Wait(Func<bool> f, int frames = 400) { for (int i = 0; i < frames; i++) { if (f()) return true; Step(); } return f(); }
        void PickOne(int seat = -1) { if (!Wait(() => g.TestSeat(seat) != null)) return; var s = g.TestSeat(seat).Value; var q = g.TestScreen(s.x, s.y); Tap(q.x, q.y); Wait(() => g.Choosing, 90); }
        void Press(int kind) { if (!Wait(() => g.Choosing, 90)) return; var b = g.ButtonBox(kind).Value; Tap(b.x + b.w / 2, b.y + b.h / 2); }
        void At(double s) { Wait(() => g.TestWash.wash < 0 || g.TestWash.t >= s); }
        // the rinse: the shower swept over the squishy until the suds are gone (or `frames`)
        void Rinse(int frames, string shotAt = null, int shotFrame = -1)
        {
            double lx = 600, ly = 200;
            for (int f = 0; f < frames && g.TestRinse; f++)
            {
                var (cx, cy, cs) = g.TestCur();
                if (cs <= 0) break;
                double x = cx + Math.Sin(f * 0.12) * cs * 0.35, y = cy - cs * (0.98 + 0.2 * Math.Sin(f * 0.07));
                g.TestTouch(x, y, true); Step(); lx = x; ly = y;
                if (shotAt != null && f == shotFrame) Shot(shotAt);
            }
            g.TestTouch(lx, ly, false); Step();
        }

        // 1. the games' page
        Shot("01-games");
        // 2. who needs a bath (the room aside: the demo squishy in the tub under its cap)
        v.TestGo(BathFlowView.Page.Pick); Shot("02-pick", 1500);
        // 3. BATH TIME: everyone onto the mat, the first ones hopping into the tub
        v.TestBath(); Shot("03-bath-time", 250);
        Shot("04-in-tub", 2600);
        // picked: it glows, SCRUB or SHAMPOO; each one's moments; the shower
        PickOne(); Shot("05-picked", 700);
        Press(0); At(0.55); Shot("06-dunk"); At(2.4); Shot("07-scrub"); At(4.3); Shot("08-tickle"); At(6.05); Shot("09-boop"); At(99);
        Shot("10-one-done", 700);
        Press(1); At(1.4); Shot("11-shampoo"); At(4.2); Shot("12-lather"); Poster(); At(6.1); Shot("13-swirl"); At(7.0); Shot("14-fluffy"); At(99);
        Shot("15-rinse-time", 500); Rinse(400, "16-rinse", 26);
        Shot("17-squeaky-clean", 600);
        Shot("18-shine", 900);
        Shot("19-towel", 1500);
        // the next one: the water's gone cold (the thermometer, the hot tap glowing)
        PickOne();
        g.TestTemp(20); Shot("20-cold", 1500); Shot("20-cold-2", 700);
        { var tp = g.TestTap(); Tap(tp.x, tp.y); } Shot("21-warmed", 300);
        // the rest of the bath, then the result
        for (int guard = 0; guard < 12 && g.Mode == "play"; guard++)
        {
            if (!Wait(() => g.TestSeat(-1) != null, 260)) { Run(500); continue; }
            g.TestTemp(80);
            if (!g.TestWash.picked) PickOne();
            Press(1); At(99); Press(0); At(99); Rinse(400);
            Run(400);
        }
        Run(3000);
        Shot("22-result", 200);
        Shot("23-result-filled", 1600);
        // back to the squad: their meters now
        v.TestGo(BathFlowView.Page.Pick); Shot("24-pick-after", 1500);
        Console.WriteLine("record: " + rec);
        foreach (var kv in cl) Console.WriteLine("  clean " + kv.Key + " = " + kv.Value);
        return 0;
    }

    // ---- the first-run tutorial's bath (2026-12-16, App/Tutorial.cs step 6): a new player's squad, Mittens alone, Bath
    // at the tutorial's 30, the starter tub (1) in a bare bathroom (tier 1). Writes <dir>/games.svg, pick.svg (stills) and
    // play/NNNNN.svg (every frame, 33.3 ms, from BATH TIME to "All clean!" filled), boxes.txt (BoxOf's, dp) and
    // events.txt (ms into play/: picked, the scrub, the shampoo, the rinse, the result) for screens-test's step 6 film.
    static int TutVideo(string dir)
    {
        BootRig();
        Card.LoadXml = n => File.ReadAllText(Path.Combine(Res, "Cards", n + ".xml"));
        Directory.CreateDirectory(Path.Combine(dir, "play"));
        double now = 1000; string rec = "";
        var cl = new Dictionary<string, double> { ["mittens"] = 30 };
        var v = new BathFlowView(W, H, new[] { "mittens" }, () => now)
        {
            Clean = k => cl.TryGetValue(k, out var c) ? c : 50, SetClean = (k, c) => cl[k] = c, StillSize = StillSizeOf,
            LoadRecord = () => rec, SaveRecord = s => rec = s, Tier = 1, Tub = 1,
        };
        v.Open(BathFlowView.Page.Games);
        var g = v.Play;
        var boxes = new List<string>(); var events = new List<string>();
        void Box(string what) { var b = v.BoxOf(what); if (b.HasValue) boxes.Add(what + " " + F(b.Value.x) + " " + F(b.Value.y) + " " + F(b.Value.w) + " " + F(b.Value.h)); }
        int frame = 0; double t0 = 0; bool rec0 = false;
        void Step(double ms = 33.3)
        {
            now += ms;
            var p = v.Pieces(); SyncRigs(p); RigHost.Frame(ms);
            g.ReadPoints(BathRigPoints.Read, BathRigPoints.Rest, BathRigPoints.HideShadow);
            if (rec0) { File.WriteAllText(Path.Combine(dir, "play", frame.ToString("00000") + ".svg"), Compose(p, W, H)); frame++; }
        }
        void Run(double ms) { for (double t = 0; t < ms; t += 33.3) Step(); }
        void Ev(string what) { events.Add(F(frame * 33.3) + " " + what); Console.WriteLine("  " + F(frame * 33.3) + " ms: " + what); }
        void Still(string name) { now += 16; var p = v.Pieces(); SyncRigs(p); RigHost.Frame(16); g.ReadPoints(BathRigPoints.Read, BathRigPoints.Rest, BathRigPoints.HideShadow); File.WriteAllText(Path.Combine(dir, name + ".svg"), Compose(p, W, H)); }

        Run(300); Still("games"); Box("card");
        v.TestGo(BathFlowView.Page.Pick); Run(1500); Still("pick"); Box("tile:mittens"); Box("go");
        Console.WriteLine("picked: " + string.Join(",", g.Picks));
        rec0 = true;
        v.TestBath(); Ev("bath time");
        // a player's own pace: taps the squishy, chooses SCRUB, then SHAMPOO, then rinses
        void Tap(double x, double y) { v.Down((float)x, (float)y); Step(); Step(); v.Up((float)x, (float)y); Step(); }
        for (int f = 0; f < 400 && g.TestSeat(-1) == null; f++) Step();
        Ev("in the tub");
        Run(4000);   // (the guide's line: "Tap ... in the tub")
        Ev("play");
        { var s = g.TestSeat(-1).Value; var q = g.TestScreen(s.x, s.y); Tap(q.x, q.y); Ev("picked"); }
        for (int k = 0; k < 2; k++)
        {
            for (int f = 0; f < 90 && !g.Choosing; f++) Step();
            Run(1100); var b = g.ButtonBox(k).Value; Tap(b.x + b.w / 2, b.y + b.h / 2); Ev(k == 0 ? "scrub" : "shampoo");
            for (int f = 0; f < 400 && g.TestWash.wash >= 0; f++) Step();
            Ev((k == 0 ? "scrub" : "shampoo") + " done");
        }
        if (g.TestRinse)
        {
            Run(1000); Ev("rinse");
            for (int f = 0; f < 500 && g.TestRinse; f++)
            {
                var (cx, cy, cs) = g.TestCur(); if (cs <= 0) break;
                g.TestTouch(cx + Math.Sin(f * 0.1) * cs * 0.35, cy - cs * (0.98 + 0.2 * Math.Sin(f * 0.06)), true); Step();
            }
            g.TestTouch(600, 200, false); Step(); Ev("rinsed");
        }
        for (int f = 0; f < 600 && v.Now != BathFlowView.Page.Result; f++) Step();
        Ev("result"); Box("done");
        Run(2600); Ev("end");
        File.WriteAllText(Path.Combine(dir, "boxes.txt"), string.Join("\n", boxes) + "\n");
        File.WriteAllText(Path.Combine(dir, "events.txt"), string.Join("\n", events) + "\n");
        Console.WriteLine(frame + " frames; boxes: " + string.Join(" | ", boxes) + "; clean mittens " + F(cl["mittens"]));
        return v.Now == BathFlowView.Page.Result ? 0 : 1;
    }
}
