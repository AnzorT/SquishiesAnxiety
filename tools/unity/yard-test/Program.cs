// The yard games off Unity (Games/Yard/YardJs.cs on the compiled realm, tools/unity/rig/jsc.mjs):
//   dotnet run -c Release --project tools/unity/yard-test -- smoke [game] [ms]      a game opened, played `ms`, what Unity
//                                                                                   reads back printed
//   dotnet run -c Release --project tools/unity/yard-test -- slideend <km/h> [dir]  Slide & Splash's ending at that speed
//                                                                                   (SlideEnd.cs)
//   dotnet run -c Release --project tools/unity/yard-test -- styles                 the games' styles: locks, the pick, the slide's lengths
//   dotnet run -c Release --project tools/unity/yard-test -- shots <capture dir>    (capture.mjs's states) drawn as Unity
//                                                                                   draws them and compared with the app's
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static string Here([System.Runtime.CompilerServices.CallerFilePath] string f = "") => Path.GetDirectoryName(f);
    public static readonly string Repo = Path.GetFullPath(Path.Combine(Here(), "../../.."));
    static readonly string Work = Path.Combine(Repo, "webgame/test/out/unity-webgame");
    public static string Res(string p) => Path.Combine(Repo, "unity/Assets/Resources", p);

    static readonly List<string> HostErrors = new List<string>();
    public static string SaveJson;

    public static bool Boot()
    {
        Rt.OnHostError = e => { if (HostErrors.Count < 20) HostErrors.Add(e.ToString()); };
        if (Environment.GetEnvironmentVariable("YARD_CONSOLE") == "1") Rt.OnConsole = s => Console.Error.WriteLine("[console] " + (s.Length > 600 ? s.Substring(0, 600) : s));
        // the app's page draws its rigs (but the posters' own look 3) without a border look (Unity draws config/roster's: Creatures/Js/RigLooks), so they're
        // compared without one too (the look itself: tools/unity/rig/dump-frames.mjs --look and vector-test)
        RigLooks.Set(0, null);
        var sw = Stopwatch.StartNew();
        bool ok = RigHost.Boot(p =>
        {
            if (p == "local/yardgames.v1") return SaveJson;
            var f = Path.Combine(Work, p); return File.Exists(f) ? File.ReadAllText(f) : null;
        });
        Console.Error.WriteLine($"booted in {sw.ElapsedMilliseconds} ms" + (RigHost.BootErrors.Count > 0 ? "; script errors: " + string.Join("; ", RigHost.BootErrors) : ""));
        return ok && YardJs.Available;
    }

    // on the rig thread, as Unity calls the realm (Creatures/Js/RigThread: the compiled functions' frames need its stack)
    static int Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "bootheap") return BootHeap();
        // raster <in.svg> <out.png> [scale]: an SVG (a park tool's frame) drawn by the app's own renderer, as on the phone
        if (args.Length > 2 && args[0] == "raster") return Raster(args[1], args[2], args.Length > 3 ? double.Parse(args[3], System.Globalization.CultureInfo.InvariantCulture) : 2);
        if (args.Length > 0 && args[0] == "time2") return Time2(args.Length > 1 ? args[1] : "hoop");
        return SquishSquad.Creatures.Js.RigThread.Run(() => MainHere(args));
    }
    // as on the phone: this thread is Unity's main one, the realm on the rig thread (YardJs hands its calls over)
    static int Time2(string game)
    {
        if (!SquishSquad.Creatures.Js.RigThread.Run(() => Boot())) return 2;
        if (!YardJs.Open(game, "mittens")) return 1;
        SquishSquad.Creatures.Js.RigThread.Run(() => { for (int i = 0; i < 60; i++) RigHost.Frame(16); });
        YardJs.Click("play");
        SquishSquad.Creatures.Js.RigThread.Run(() => { for (int i = 0; i < 120; i++) RigHost.Frame(16); });
        void T(string what, Action a) { a(); var sw = Stopwatch.StartNew(); for (int i = 0; i < 200; i++) a(); Console.WriteLine($"  {what}: {sw.Elapsed.TotalMilliseconds / 200:0.000} ms"); }
        T("ui from the main thread", () => YardJs.Ui());
        T("ui JS call only", () => YardJs.UiJson());
        T("sfx + closed", () => { YardJs.Sfx(); var c = YardJs.Closed; });
        T("layers' markup", () => { foreach (var el in YardJs.Stage()) if (YardJs.Tag(el) == "svg") YardJs.Markup(el); });
        return 0;
    }

    static int MainHere(string[] args)
    {
        string mode = args.Length > 0 ? args[0] : "smoke";
        if (!Boot()) { Console.Error.WriteLine("the yard games aren't in the realm"); return 2; }
        int rc = mode switch
        {
            "smoke" => Smoke(args.Length > 1 ? args[1] : "hoop", args.Length > 2 ? double.Parse(args[2]) : 2000),
            "walk" => Walk(),
            "camtime" => CamTime(args.Length < 2 || args[1] != "full"),
            "tgtime" => TgTime(),
            "shots" => Shots(args[1], args.Length > 2 ? args[2] : "hoop"),
            "stills" => Stills(args[1], args.Length > 2 ? args[2] : "hoop", args.Length > 3 ? double.Parse(args[3], System.Globalization.CultureInfo.InvariantCulture) : 25),
            "combo" => Combo(args[1], args.Length > 2 ? int.Parse(args[2]) : 8),
            "flow" => Flow(args[1], args.Length > 2 ? args[2] : "hoop", args.Length > 3 ? double.Parse(args[3], System.Globalization.CultureInfo.InvariantCulture) : 5),
            "time" => Time(args.Length > 1 ? args[1] : "hoop"),
            "layerdiff" => LayerDiff(args.Length > 1 ? args[1] : "slide"),
            "layers" => SaveLayers(args[1], args.Length > 2 ? args[2..] : new[] { "hoop", "dunk", "climb", "soccer", "hop", "tramp", "slide", "corn", "pong" }),
            "defs" => DefsCheck(args.Length > 1 ? args[1] : "hoop"),
            "kids" => Kids(args.Length > 1 ? args[1] : "slide"),
            "openparts" => OpenParts(args.Length > 1 ? args[1] : "soccer", args.Length > 2 ? int.Parse(args[2]) : 4),
            "open" => OpenTime(args.Length > 1 ? args[1..] : new[] { "hoop", "dunk", "climb", "soccer", "hop", "tramp", "slide", "corn", "pong" }),
            "rafprof" => RafProf(args.Length > 1 ? args[1] : "pong", args.Length > 2 ? int.Parse(args[2]) : 300),
            "crshapes" => CrShapes(args.Length > 1 ? args[1] : "pong", args.Length > 2 ? double.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture) : 2.6),
            "heap" => Heap(args.Length > 1 ? args[1] : "pong"),
            "cntalloc" => YardCntAlloc(args),
            "partloop" => PartLoop(args.Length > 1 ? args[1] : "pong", args.Length > 2 ? args[2] : "hud"),
            "hudcheck" => HudCheck(args.Length > 1 ? args[1] : "made", args.Length > 2 ? int.Parse(args[2]) : 1800, args.Length > 3 ? args[3] : null),
            "domcheck" => DomCheck(args.Length > 1 ? args[1] : "hoop", args.Length > 2 ? args[2] : "600", args.Length > 3 ? args[3] : null),
            "readalloc" => ReadAlloc(args.Length > 1 ? args[1] : "pong", args.Length > 2 ? int.Parse(args[2]) : 300),
            "alloc" => AllocProf(args.Length > 1 ? args[1] : "pong", args.Length > 2 ? int.Parse(args[2]) : 300),
            "jsprof" => JsProfMode(args.Length > 1 ? args[1] : "pong", args.Length > 2 ? int.Parse(args[2]) : 300),
            "turbo" => Turbo(),
            "turborides" => TurboRides(args.Length > 1 ? int.Parse(args[1]) : 4, args.Length > 2 ? double.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture) : 0),
            "slideend" => SlideEnd(args.Length > 1 ? double.Parse(args[1], System.Globalization.CultureInfo.InvariantCulture) : 105, args.Length > 2 ? args[2] : null),
            "sprites" => SpritesSim(args.Length > 1 ? double.Parse(args[1], System.Globalization.CultureInfo.InvariantCulture) : 85, args.Length > 2 ? int.Parse(args[2]) : 2400, args.Length <= 3 || args[3] != "0"),
            "god" => God(args.Length > 1 ? args[1..] : new[] { "hoop", "soccer", "hop" }),
            "pays" => Pays(args[1]),
            "counts" => Counts(args.Length > 1 ? args[1] : null),
            "plays" => Plays(args.Length > 1 ? args[1..] : new[] { "hoop", "dunk", "climb", "soccer", "hop", "tramp", "slide", "corn", "pong" }),
            "styles" => Styles(),
            "climbshots" => ClimbShots(args[1]),
            "soccershots" => SoccerShots(args[1], args[2..]),
            "hopshots" => HopShots(args[1], args[2..]),
            "hudshots" => HudShots(args[1], args.Length > 2 ? args[2..] : new[] { "hoop", "dunk", "climb", "soccer", "hop", "tramp", "slide", "corn", "pong" }),
            "styleshots" => StyleShots(args.Length > 1 ? args[1] : "out/styles"),
            "mount" => MountTime(args.Length > 1 ? args[1..] : new[] { "mittens", "poppy", "bao" }),
            _ => 1,
        };
        foreach (var e in HostErrors) Console.Error.WriteLine("[host error] " + e);
        return rc;
    }

    // `time [game]`: what Unity's per-frame calls cost (YardScreen.DrawGame): the ui state (the JS call and the parse),
    // the stage's layers' markup, the creatures' boxes; 200 rounds each, in play
    static int Time(string game)
    {
        if (!YardJs.Open(game, "mittens")) { Console.Error.WriteLine("no game " + game); return 1; }
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        YardJs.Click("play");
        for (int i = 0; i < 120; i++) RigHost.Frame(16);
        void T(string what, Action a) { a(); var sw = Stopwatch.StartNew(); for (int i = 0; i < 200; i++) a(); Console.WriteLine($"  {what}: {sw.Elapsed.TotalMilliseconds / 200:0.000} ms"); }
        T("ui (JS call + parse)", () => YardJs.Ui());
        T("ui JS call only", () => YardJs.UiJson());
        T("stage", () => YardJs.Stage());
        T("layers' markup", () => { foreach (var el in YardJs.Stage()) if (YardJs.Tag(el) == "svg") YardJs.Markup(el); });
        T("one frame", () => RigHost.Frame(16));
        foreach (var el in YardJs.Stage())
            if (YardJs.Has(el, "yg-crl")) foreach (var h in YardJs.Children(el))
            {
                var I = Rt.Get(h, "__I"); if (I.IsNullish) { Console.WriteLine("  creature: no instance"); continue; }
                var cur = Rt.Get(I, "cur"); string nm = cur.IsNullish ? "-" : Rt.ToStr(Rt.Get(cur, "name"));
                var ext = Rt.Get(I, "ext"); string ex = ""; if (ext.O is JsObject eo) foreach (var k in eo.OwnKeys(true)) { var v = eo.Get(k, ext); if (Rt.Truthy(v)) ex += k + "=" + Rt.ToStr(v) + " "; }
                Console.WriteLine($"  creature: cur {nm}, prev {(Rt.Truthy(Rt.Get(I, "prev")) ? "yes" : "no")}, press {Rt.Truthy(Rt.Get(I, "press"))}, down {Rt.Truthy(Rt.Get(I, "down"))}, ext [{ex}], hold {Rt.Truthy(Rt.Get(I, "sqHold"))}");
            }
        T("stage + one frame (turns on)", () => { YardJs.Stage(); RigHost.Frame(16); });
        Rt.GSet("__yardTurns", (V)false);
        T("stage + one frame (turns off)", () => { YardJs.Stage(); RigHost.Frame(16); });
        return 0;
    }

    // `layerdiff [game]`: in play, each SVG layer's markup two frames apart: how much of it changed (where Unity redraws it)
    static int LayerDiff(string game)
    {
        if (!YardJs.Open(game, "mittens")) return 1;
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        YardJs.Click("play");
        for (int i = 0; i < 150; i++) RigHost.Frame(16);
        string[] Snap() { var o = new List<string>(); foreach (var el in YardJs.Stage()) if (YardJs.Tag(el) == "svg") o.Add(YardJs.Markup(el)); return o.ToArray(); }
        var a = Snap(); RigHost.Frame(16); var b = Snap();
        for (int i = 0; i < Math.Min(a.Length, b.Length); i++)
        {
            if (a[i] == b[i]) { Console.WriteLine($"  layer {i}: {a[i].Length} chars, same"); continue; }
            var ta = System.Text.RegularExpressions.Regex.Split(a[i], "(?=<)"); var tb = System.Text.RegularExpressions.Regex.Split(b[i], "(?=<)");
            int diff = 0; var ex = new List<string>();
            for (int k = 0; k < Math.Min(ta.Length, tb.Length); k++) if (ta[k] != tb[k]) { diff++; if (ex.Count < 4) ex.Add(ta[k].Substring(0, Math.Min(140, ta[k].Length)) + "  ->  " + tb[k].Substring(0, Math.Min(140, tb[k].Length))); }
            Console.WriteLine($"  layer {i}: {a[i].Length} chars, {ta.Length} tags, {diff} tags differ{(ta.Length != tb.Length ? $" (count {ta.Length} -> {tb.Length})" : "")}");
            foreach (var e in ex) Console.WriteLine("      " + e);
        }
        return 0;
    }

    // Hoop Shot's walk to the next spot (yg-hoop.js _walk), every 100 ms: each SVG layer's own CSS place and fade as Unity reads
    // them (YardJs.Layer: translateX %, translateY %, scale, origin x %, origin y %, opacity), "-" for none, and (v5) "cam N" for a
    // layer drawn again from the camera this frame (class yg-cam, YardScreen.CamLayer) with its N elements; the spot after
    static int Walk()
    {
        if (!YardJs.Open("hoop", "mittens")) return 1;
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        YardJs.Click("play");
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        Rt.Invoke(Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "inst"), "_walk");
        for (int f = 0; f <= 84; f++)
        {
            if (f % 6 == 0)
            {
                var row = new List<string>();
                foreach (var el in YardJs.Stage())
                {
                    if (YardJs.Tag(el) != "svg") continue;
                    var s = YardJs.Layer(el);
                    string cam = YardJs.Has(el, "yg-cam") ? "cam " + YardJs.Children(el).Count + " " : "";
                    row.Add(cam + (s == null ? "-" : "[" + string.Join(" ", Array.ConvertAll(s, v => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture))) + "]"));
                }
                Console.WriteLine($"{f * 16,5} ms  " + string.Join("  ", row));
            }
            RigHost.Frame(16);
        }
        Console.WriteLine("after: " + Rt.ToStr(Rt.Invoke(Rt.G("JSON"), "stringify", Rt.Invoke(Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "inst"), "_spot"))));
        return 0;
    }

    static int Smoke(string game, double ms)
    {
        if (!YardJs.Open(game, "mittens")) { Console.Error.WriteLine("no game " + game); return 1; }
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        Console.WriteLine("intro: " + YardJs.UiJson());
        YardJs.Click("play");
        var sw = Stopwatch.StartNew();
        int frames = (int)(ms / 16);
        for (int i = 0; i < frames; i++) RigHost.Frame(16);
        Console.WriteLine($"{frames} frames in {sw.ElapsedMilliseconds} ms");
        Console.WriteLine("play: " + YardJs.UiJson());
        foreach (var el in YardJs.Stage())
        {
            string tag = YardJs.Tag(el), cls = YardJs.Class(el);
            if (tag == "svg") Console.WriteLine($"  svg {cls}: {YardJs.Markup(el).Length} chars");
            else if (YardJs.Has(el, "yg-crl")) foreach (var h in YardJs.Children(el)) Console.WriteLine($"  creature [{string.Join(", ", YardJs.Box(h))}] svg {(YardJs.FirstSvg(h).IsNullish ? "none" : YardJs.Markup(YardJs.FirstSvg(h)).Length + " chars")}");
            else Console.WriteLine($"  {tag} .{cls}");
        }
        Console.WriteLine("sfx: " + string.Join(",", YardJs.Sfx()));
        return 0;
    }
}
