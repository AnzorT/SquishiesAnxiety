// The backyard games' videos off Unity (2026-12-24): BACKYARD GAMES' page (YardPageModel), a finger on the game's poster,
// the loading cover (LaunchLoading, as YardScreen.ArmCover / DriveCover), HOW TO PLAY (YardHowTo, HowToOverlay), GOT IT!
// (CHOOSE & GO where the game has choices), then a bot playing with the finger only (YardJs.Pointer, the HUD's own
// buttons, as YardScreen.GameInput hands touches over), the results and PLAY AGAIN. The game is the compiled realm, the
// frames one SVG each, 832 x 384 dp, 30 a second (the clock steps 1/60 s).
//   dotnet run -c Release --project tools/unity/yard-test/video -- <game> <out dir> [seconds 61]   -> <out>/f00000.svg ...
//   node tools/unity/videos/render.mjs --game <out dir> --out <file.mp4>
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Shared;
using SquishSquad.Games.Yard;
using SquishSquad.Games.Yard.View;
using SquishSquad.Menu;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using V = SquishSquad.Creatures.Js.V;

static class Program
{
    static string Here([System.Runtime.CompilerServices.CallerFilePath] string f = "") => Path.GetDirectoryName(f);
    static readonly string Repo = Path.GetFullPath(Path.Combine(Here(), "../../../.."));
    static string Res(string p) => Path.Combine(Repo, "unity/Assets/Resources", p);
    static readonly CultureInfo IC = CultureInfo.InvariantCulture;
    const double W = 832, H = 384, Dt = 1000.0 / 60;
    static string F(double v) => UiSvg.F(v);
    static string M(Affine m) => $"matrix({m.A.ToString("0.######", IC)} {m.B.ToString("0.######", IC)} {m.C.ToString("0.######", IC)} {m.D.ToString("0.######", IC)} {F(m.E)} {F(m.F)})";

    static int Main(string[] a) => RigThread.Run(() => Go(a[0], a[1], a.Length > 2 ? double.Parse(a[2], IC) : 61));

    static double now; static YardUi u; static YardGameModel gm; static HowToOverlay howTo; static SquishSquad.Anim.Ticker htClock;
    static string game, pics; static int n; static readonly bool Dry = Environment.GetEnvironmentVariable("VDRY") == "1";
    static V Inst => Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "inst");
    static V St(string f = "_state") => Rt.Invoke(Inst, f);
    static double Num(V o, string k) => Rt.ToNum(Rt.Get(o, k));
    static string Str(V o, string k) => Rt.ToStr(Rt.Get(o, k));
    static string Json(V o) => Rt.ToStr(Rt.Invoke(Rt.G("JSON"), "stringify", o));

    // ---- the finger (YardScreen.GameInput) ----
    static bool fDown; static double fx, fy, fAt = -1e9, fUpAt = -1e9, fRelease = -1; static string press;
    static bool Covered => coverOn && !coverLeaving;
    static void FDown(double x, double y)
    {
        if (fDown) FUp();
        fDown = true; fx = x; fy = y; fAt = now; fRelease = -1; press = null;
        if (gm == null || Covered) return;
        if (howTo != null && howTo.Open) { Clocked(() => howTo.Down((float)x, (float)y)); press = "howto"; return; }
        press = gm.Hit(x, y);
        if (press != null && press.StartsWith("btn:")) { YardJs.Press(int.Parse(press.Substring(4))); return; }
        if (press != null && press.StartsWith("pad:")) { YardJs.PadPress(int.Parse(press.Substring(4))); return; }
        if (press == null) { press = "game"; var (sx, sy) = gm.G.ToStage(x, y); YardJs.Pointer("pointerdown", sx, sy); }
    }
    static void FMove(double x, double y)
    {
        if (!fDown) return; fx = x; fy = y;
        if (press == "game") { var (sx, sy) = gm.G.ToStage(x, y); YardJs.Pointer("pointermove", sx, sy); }
    }
    static void FUp()
    {
        if (!fDown) return;
        fDown = false; fUpAt = now; fRelease = -1; var pr = press; press = null;
        if (pr == null || gm == null) return;
        if (pr == "howto") { Clocked(() => howTo.Up((float)fx, (float)fy)); return; }
        if (pr == "game") { var (sx, sy) = gm.G.ToStage(fx, fy); YardJs.Pointer("pointerup", sx, sy); return; }
        if (pr.StartsWith("btn:") || pr.StartsWith("pad:") || gm.Hit(fx, fy) != pr) return;
        if (pr == "play" || pr == "go") YardJs.Click("play");
        else if (pr.StartsWith("opt:")) YardJs.Click("opt", int.Parse(pr.Substring(4)));
        else if (pr.StartsWith("len:")) YardJs.PickLen(int.Parse(pr.Substring(4)));
        else if (pr.StartsWith("res:") && pr != "res:ad") YardJs.Click("res", int.Parse(pr.Substring(4)));
    }
    static void Tap(double x, double y, double hold = 90) { FDown(x, y); fRelease = now + hold; }
    static bool TapHit(string id)
    {
        foreach (var h in gm.Hits) if (h.id == id) { Tap((h.x + h.w / 2) * gm.G.K, (h.y + h.h / 2) * gm.G.K, 110); return true; }
        return false;
    }
    static (double x, double y) Dp(double sx, double sy) => ((sx * gm.G.Su + gm.G.FX) * gm.G.K, (sy * gm.G.Su + gm.G.FY) * gm.G.K);
    static void Clocked(Action act) { var was = SquishSquad.Anim.Ticker.Default; SquishSquad.Anim.Ticker.Default = htClock; try { act(); } finally { SquishSquad.Anim.Ticker.Default = was; } }

    // ---- the loading cover (ArmCover / DriveCover; ready CoverReadyMs in: the phone's own time to draw the game under it) ----
    static LaunchLoading cover; static bool coverOn, coverLeaving; static double coverMs, coverShown, coverReady; static int tip;
    static void Arm(double readyMs) { cover = new LaunchLoading((float)W, (float)H, tip); tip += 3; coverOn = true; coverLeaving = false; coverMs = coverShown = 0; coverReady = readyMs; }
    static void DriveCover()
    {
        if (!coverOn) return;
        coverMs += Dt; bool ready = coverMs >= coverReady;
        coverShown = ready ? 1 : Math.Max(coverShown, Math.Min(0.95, coverMs / 1500));
        if (!coverLeaving) cover.Progress(coverShown, coverMs);
        if (ready && !coverLeaving) { coverLeaving = true; cover.LeaveAt(coverMs); }
        if (ready && cover.Over(coverMs)) { coverOn = false; cover = null; }
    }

    static List<V> Kids(V el) => YardJs.Children(el).ToList();
    static int Go(string id, string dir, double seconds)
    {
        game = id; Directory.CreateDirectory(dir); dir = Path.GetFullPath(dir); pics = Path.Combine(dir, "pics"); Directory.CreateDirectory(pics);
        UiFont.ReadJson = f => File.ReadAllText(Res("Fonts/" + f + ".json"));
        var opts = new JsonSerializerOptions { IncludeFields = true };
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, opts);
        SvgText.Install();
        var errs = new List<string>();
        Rt.OnHostError = e => { if (errs.Count < 10) errs.Add(e.ToString()); };
        // (the creatures' art the rig fetches, as NativeRig.ReadFile gives it)
        var bundle = new Dictionary<string, string>(); using (var gz = new System.IO.Compression.GZipStream(File.OpenRead(Res("Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress)) foreach (var f in JsonDocument.Parse(gz).RootElement.EnumerateObject()) if (f.Value.ValueKind == JsonValueKind.String) bundle[f.Name] = f.Value.GetString();
        RigLooks.Set(RigLooks.Default, null);   // (as the app without config/roster's own look: RosterConfig)
        if (!RigHost.Boot(p => bundle.TryGetValue(p, out var file) ? file : null) || !YardJs.Available) { Console.Error.WriteLine("the yard games aren't in the realm"); return 2; }
        rng = new Random(int.TryParse(Environment.GetEnvironmentVariable("VSEED"), out int sd) ? sd : 7);

        if (id == "keys")   // (every creature a game may pick as the other player, mounted by the games' own function: which draw nothing?)
        {
            YardJs.Open("soccer", "mittens"); YardJs.Ui(); for (int i = 0; i < 10; i++) RigHost.Frame(Dt); YardJs.Click("play"); for (int i = 0; i < 30; i++) RigHost.Frame(Dt);
            var ctx = Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "ctx"); var keys = Rt.Invoke(ctx, "opponent", 500).O as JsArray;
            Console.WriteLine($"{keys.Len} opponents");
            var crl = Rt.Get(ctx, "crl");
            for (int i = 0; i < keys.Len; i++)
            {
                string key = Rt.ToStr(keys.At(i)); int before = Kids(crl).Count; var c = Rt.Invoke(ctx, "creature", key, Rt.Invoke(Rt.G("JSON"), "parse", "{\"yaw\":0}")); for (int k = 0; k < 4; k++) RigHost.Frame(Dt);
                var kids = Kids(crl); var svg = kids.Count > before ? YardJs.FirstSvg(kids[kids.Count - 1]) : V.Null; int len = svg.IsNullish ? -1 : YardJs.Markup(svg).Length;
                if (len < 3000) Console.WriteLine($"  EMPTY {key}: {len}");
                if (kids.Count > before) Rt.Invoke(crl, "removeChild", kids[kids.Count - 1]);
            }
            foreach (var e in errs) Console.WriteLine("[host error] " + e.Substring(0, Math.Min(300, e.Length)));
            return 0;
        }
        var layout = JsonSerializer.Deserialize<YardPageLayout>(File.ReadAllText(Res("Yard/page/yardpage.json")), opts);
        var page = new YardPageModel(layout, 2340, 1080);
        int gi = Array.FindIndex(layout.games, g => g.id == id);
        // the row dragged so the card stands in the middle (as far as the row goes)
        page.Scroll = Math.Max(0, Math.Min(page.ScrollMax, layout.list.padL + gi * (PosterCard.W + (double)layout.list.gap) - (page.G.PgW - PosterCard.W) / 2));
        double cardX = (layout.list.padL + gi * (PosterCard.W + (double)layout.list.gap) - page.Scroll + PosterCard.W / 2) * page.G.Pu * W / 2340, cardY = (layout.list.top + layout.list.padT + PosterCard.H * 0.6) * page.G.Pu * W / 2340;
        cardX = Math.Max(60, Math.Min(W - 60, cardX));

        string last = null; double phaseAt = 0, readyAt = 0, openAt = -1; int rounds = 0; int resCoins = 0, resBonus = 0; bool held = false;
        double logAt = 0; int total = (int)Math.Round(seconds * 60);
        for (int f = 0; f < total; f++, now += Dt)
        {
            if (fRelease >= 0 && now >= fRelease) FUp();
            if (gm == null)
            {
                // the page: down at 850 ms, let go at 1000 (YardScreen.PageInput)
                if (openAt < 0)
                {
                    if (now >= 850 && !fDown && fUpAt < 0) { fDown = true; fx = cardX; fy = cardY; page.Held = YardPageModel.Hit.Card; page.HeldGame = id; }
                    if (now >= 1000 && fDown) { fDown = false; fUpAt = now; page.Held = YardPageModel.Hit.None; page.HeldGame = null; Arm(1150); openAt = now; }
                }
                else if (coverMs > LaunchLoading.FadeInMs + 50)
                {
                    YardJs.Locks(id, null);
                    YardJs.Lens(id, id == "slide" ? new List<(string, double, string)> { ("1,500 m", 1500 * 14.4, null), ("2,300 m", 2300 * 14.4, null), ("3,100 m", 3100 * 14.4, null) } : null);   // (HouseYard.SlideRuns, every slide owned)
                    for (int i = int.TryParse(Environment.GetEnvironmentVariable("VOTHER"), out int vo) ? vo : 0; i > 0; i--) Rt.Invoke(Rt.G("Math"), "random");   // (VOTHER=n: another other player)
                    if (!YardJs.Open(id, "mittens")) { Console.Error.WriteLine("didn't open"); return 1; }
                    gm = new YardGameModel(W, H); htClock = new SquishSquad.Anim.Ticker(now);
                    if (gm.Popup && YardHowTo.Pages(id) != null) howTo = new HowToOverlay("yard." + id, (float)gm.G.SW, (float)gm.G.SH, () => YardHowTo.Pages(id)) { OnClose = HowToClosed };
                    gm.Pictures = howTo != null;
                }
            }
            if (gm != null)
            {
                if (!(coverOn && !coverLeaving && last == "play")) RigHost.Frame(Dt);   // (the realm's clock is held while the cover hides the play)
                YardJs.Sfx();
                u = YardJs.Ui();
                if (u.Phase != last)
                {
                    if (u.Phase == "play" && last == "result" && !coverOn) Arm(900);
                    if (u.Phase == "play") rounds++;
                    if (u.Phase == "result" && u.Res != null) { resCoins = YardUi.Result.CoinsOf(u.Res.Coins); resBonus = Math.Max(0, u.ComboCoins); Console.WriteLine($"  {now / 1000:0.0}s result: {u.Res.Title} | {u.Res.Score} | {u.Res.Sub} | {resCoins} coins + {resBonus}; buttons {string.Join(", ", u.Res.Buttons)}"); }
                    if (fDown && u.Phase != "play") FUp();
                    phaseAt = now; nextTap = now + 700; botAt = 0;
                }
                if (u.Phase == "result" && u.Res != null) u.Res.Paid(resCoins, false, true, resBonus);
                Clocked(() => { htClock.Tick(now); if (howTo != null && u.Phase == "intro" && last != "intro" && !gm.Picking) { if (htSeen) HowToClosed(); else { htSeen = true; howTo.Show(); } } });   // (YardScreen.HowToFrame: once, not after PLAY AGAIN)
                last = u.Phase;
                gm.Held = fDown && press != null && press != "game" && press != "howto" ? press : null;
                _hud = gm.Draw(u, now).ToList();
                if (coverOn && !coverLeaving) readyAt = now;
                else if (u.Phase == "intro") Intro(now - Math.Max(readyAt, phaseAt));
                else if (u.Phase == "result") { if (now - phaseAt > 3600 && !fDown && now - fUpAt > 1500) { int k = u.Res.Buttons.FindIndex(b => Regex.IsMatch(b, "again|retry|play", RegexOptions.IgnoreCase)); if (k >= 0) TapHit("res:" + k); } }
                else if (u.Phase == "play") Bot(now - Math.Max(readyAt, phaseAt));
                if (now >= logAt && u.Phase == "play" && Environment.GetEnvironmentVariable("VLOG") == "1") { logAt = now + 1000; Console.WriteLine($"  {now / 1000:0.0}s {u.Score} {u.Time} hearts {u.Hearts} combo {u.ComboN} {Json(St(Rt.Get(Inst, "_state").IsNullish ? Rt.Get(Inst, "_st").IsNullish ? "_tg" : "_st" : "_state"))}"); }
            }
            DriveCover();
            if (f % 2 != 0) continue;
            if (Dry || now < Env("VFROM", 0) * 1000) { if (howTo != null && howTo.Open) Clocked(() => howTo.AddPieces(new List<ScreenPiece>())); continue; }
            File.WriteAllText(Path.Combine(dir, $"f{n++:00000}.svg"), Frame(page));
        }
        if (id == "soccer") Console.WriteLine("the keeper's sides " + Json(St("_sides")));
        Console.WriteLine($"{id}: {n} frames, {rounds} round(s), ends in {last}, score {u?.Score}, time {u?.Time}, hearts {u?.Hearts}, best combo {u?.ComboBest}, combo coins {u?.ComboCoins}");
        foreach (var e in errs) Console.Error.WriteLine("[host error] " + e);
        return 0;
    }

    static void HowToClosed()
    {
        if (u == null || u.Phase != "intro") return;
        if (YardGameModel.HasChoices(u))
        {
            gm.PickWhat = game == "slide" ? "Slide" : game == "tramp" ? "Trampoline" : "Style"; gm.PickLen = "Run length";
            gm.Pick(true, now); _pickAt = now;
        }
        else YardJs.Click("play");
    }
    static double _pickAt; static int _introStep; static bool htSeen;
    static void Intro(double t)
    {
        if (fDown || now - fUpAt < 500) return;
        if (gm.Picking)
        {
            double p = now - _pickAt;
            if (p > 1000) TapHit("go");   // (Slide & Splash: 3,100 m, as it opens; yg-slide.js runs that length whichever is picked)
            return;
        }
        if (howTo == null || !howTo.Open) { if (t > 2500) TapHit("play"); return; }
        if (_introStep == 0 && t > (game == "slide" ? 1200 : 1900)) { _introStep = 1; Tap(752, 199.0); return; }   // (the arrow on the card's right side, if there's a second page)
        if (t > (game == "slide" ? 2500 : 3700) && _introStep < 12) { Tap(W / 2, 309 + (_introStep / 2) * (_introStep % 2 == 0 ? 6 : -6)); _introStep++; }
    }

    // ---- the bots: they read the game's state to decide, and play with the finger ----
    static Random rng; static double nextTap, botAt;
    static double Jit(double a) => (rng.NextDouble() * 2 - 1) * a;
    static double thumbX, thumbY;
    static void ThumbTap(double hold = 80) { Tap(655 + Jit(7), 262 + Jit(7), hold); }
    static void Bot(double t)
    {
        switch (game)
        {
            case "hoop":
                if (now > nextTap && Rt.Truthy(St("_ready")) && Rt.Truthy(Rt.Get(St("_tg"), "ok"))) { ThumbTap(); nextTap = now + 350; }
                break;
            case "climb":
            {
                var st = St("_st"); var o = Rt.Get(st, "o"); var mk = Rt.Get(st, "mk");
                if (Rt.Truthy(o) && now > nextTap && !Rt.Truthy(Rt.Get(mk, "stop")) && !Rt.Truthy(Rt.Get(st, "fly")) && !Rt.Truthy(Rt.Get(st, "dead")) && Math.Abs(Num(mk, "x") - Num(o, "x")) < 4) { ThumbTap(); nextTap = now + 500; }
                break;
            }
            case "dunk": Dunk(t); break;
            case "soccer": Soccer(); break;
            case "hop": Hop(); break;
            case "tramp": Tramp(); break;
            case "slide": Slide(); break;
            case "corn": Corn(); break;
            case "pong": Pong(); break;
        }
    }

    static void Dunk(double t)
    {
        if (now < nextTap) return;
        var st = St("_st"); if (!Rt.Truthy(st)) return;
        if (Str(st, "phase") == "dribble") { if (t > 900) { ThumbTap(60); nextTap = now + 700; } return; }
        var bb = Rt.Get(st, "b"); double made = Num(st, "made"); if (made != dunkMade) { dunkMade = made; dunkPlan.Clear(); }
        double Try(List<double> ts) => Rt.ToNum(Rt.Invoke(Inst, "_plan", Rt.Invoke(Rt.G("JSON"), "parse", "[" + string.Join(",", ts.Select(q => Math.Max(0, (q - now) / 1000).ToString("0.000", IC))) + "]"), 3.2));
        dunkPlan.RemoveAll(q => q < now - 40);
        double score = Try(dunkPlan);
        for (int k0 = 0; k0 < 12 && score < 2; k0++)
        {
            double tt = now; var ts = new List<double>(); int k = rng.Next(1, 6);
            for (int i = 0; i < k; i++) { tt += (i == 0 ? 600 : 550) * rng.NextDouble() + (i == 0 ? 0 : 90); ts.Add(tt); }
            double r = Try(ts); if (r > score) { score = r; dunkPlan = ts; }
        }
        if (score > 0) { if (dunkPlan.Count > 0 && dunkPlan[0] - now < Dt * 0.6) { dunkPlan.RemoveAt(0); ThumbTap(60); } }
        else { dunkPlan.Clear(); if (Num(bb, "vy") > 0 && Num(bb, "y") > 40 + 90 * dunkLow) { ThumbTap(60); nextTap = now + 140; dunkLow = rng.NextDouble(); } }
    }
    static double dunkMade = -1, dunkLow; static List<double> dunkPlan = new List<double>();

    // a pull back from the middle, a moment's aim, let go
    static double dx0, dy0, dx1, dy1, dragT = -1, dragMs;
    static void DragTo(double sx, double sy, double px, double py, double ms) { (dx0, dy0) = Dp(sx, sy); (dx1, dy1) = Dp(sx + px, sy + py); dragT = now; dragMs = ms; FDown(dx0, dy0); }
    static bool Dragging()
    {
        if (dragT < 0) return false;
        double q = Math.Min(1, (now - dragT) / dragMs), e = q * q * (3 - 2 * q), wob = (1 - e) * 0.12 * Math.Sin(q * 9);
        FMove(dx0 + (dx1 - dx0) * (e + wob), dy0 + (dy1 - dy0) * e);
        if (now - dragT > dragMs + 320) { FMove(dx1, dy1); FUp(); dragT = -1; nextTap = now + 700; }
        return true;
    }
    static void Soccer()
    {
        if (Dragging()) return;
        if (now < nextTap || !Rt.Truthy(St("_ready"))) return;
        if (botAt == 0) { botAt = now; return; }
        if (now - botAt < 450) return;
        botAt = 0;
        for (int i = 0; i < 60; i++)
        {
            double k = 0.3 + 0.4 * rng.NextDouble(), a = (rng.Next(2) == 0 ? -1 : 1) * (0.62 + 0.2 * rng.NextDouble()), len = 16 + 150 * k, dy = len, dx = 0;
            for (int q = 0; q < 30; q++) { dx = -a / 0.9 * Math.Max(60, dy); dy = Math.Sqrt(Math.Max(0, len * len - dx * dx)); }
            if (dy < 8 || Math.Abs(Math.Sqrt(dx * dx + dy * dy) - len) > 2) continue;
            if (Str(Rt.Invoke(Inst, "_sim", k, a), "res") != "goal") continue;
            DragTo(300, 130, dx, dy, 650); return;
        }
    }

    static void Corn()
    {
        if (Dragging()) return;
        var st = St();
        if (now < nextTap || Str(st, "phase") != "aim") { botAt = 0; return; }
        if (botAt == 0) { botAt = now; return; }
        if (now - botAt < 600) return;
        botAt = 0;
        double wind = Num(st, "wind"), best = 1e9, bp = 0.5, ba = 0;
        // the bag's flight and slide (yg-corn.js' numbers) tried ahead, the pull that ends nearest the hole taken
        for (double p = 0.2; p < 1.2; p += 0.01) for (double a = -0.8; a <= 0.8; a += 0.02)
        {
            double x = -0.22, y = 0.72, z = 0.6, v = 3.6 + p * 4.2, th = 38 * Math.PI / 180, ph = Math.Atan2(0.22, 4.3 - 0.6) + a * 0.42, vx = Math.Sin(ph) * v * Math.Cos(th), vz = Math.Cos(ph) * v * Math.Cos(th), vy = v * Math.Sin(th), h = 1.0 / 240, miss = 1e9; bool slide = false; double sp = 0, d0 = 0, d1 = 0;
            for (int i = 0; i < 900; i++)
            {
                bool on = Math.Abs(x) <= 0.43 && z >= 3 && z <= 4.6; double yb = 0.08 + (0.34 - 0.08) * (z - 3) / 1.6;
                if (!slide)
                {
                    vy -= 9.8 * h; vx += wind * h; x += vx * h; y += vy * h; z += vz * h;
                    if (on && y <= yb + 0.02) { slide = true; double hy = Math.Sqrt(vx * vx + vz * vz); sp = hy * 0.5; d0 = vx / hy; d1 = vz / hy; miss = Math.Min(miss, Math.Sqrt(x * x + (z - 4.3) * (z - 4.3)) - 0.02); }
                    else if (y < 0.03) break;
                }
                else { if (!on) break; sp = Math.Max(0, sp - 3.2 * h); x += d0 * sp * h; z += d1 * sp * h; miss = Math.Min(miss, Math.Sqrt(x * x + (z - 4.3) * (z - 4.3))); if (sp <= 0) break; }
            }
            if (miss < best) { best = miss; bp = p; ba = a; }
        }
        // (a hand, not a machine: a little off each time)
        bp += Jit(0.022); ba += Jit(0.05);
        double len = bp * 160; DragTo(400, 150, -len * Math.Sin(ba), len * Math.Cos(ba), 700);
    }

    static int hopMi = -1; static double hopOff;
    static void Hop()
    {
        var st = St(); if (Str(st, "phase") != "run" || !Rt.Truthy(Rt.Get(st, "act")) || u.Bar == null) return;
        int mi = (int)Num(st, "mi") + 100 * (int)Num(st, "lap"); if (mi != hopMi) { hopMi = mi; hopOff = 10 + Jit(55); }
        if (Num(st, "due") > hopOff || now < nextTap - 600) return;
        int k = u.Bar.List.FindIndex(b => b.Label.StartsWith(Str(st, "act"), StringComparison.OrdinalIgnoreCase));
        if (k >= 0) { TapHit("btn:" + k); hopMi = -1; nextTap = now + 700; }
    }

    static bool low, air; static int bn;
    static void Tramp()
    {
        var st = St(); double c = Num(st, "contact"); bool lo = c >= 0.08, ai = c < 0 && Num(st, "vy") > (Env("VTWIRL", 0) > 0 ? 0 : 3) && Num(st, "vy") < Env("VTWIRL", 99);   // (VTWIRL=2: the twirl near the top, where it is in the picture)
        if (lo && !low) ThumbTap(70);
        if (ai && !air && ++bn % 3 == 0) ThumbTap(70);
        low = lo; air = ai;
    }

    static double Env(string k, double d) => double.TryParse(Environment.GetEnvironmentVariable(k), NumberStyles.Float, IC, out var v) ? v : d;
    static int lane = 1; static double laneL = double.NaN;
    static readonly double[] Lanes = { -0.6, 0, 0.6 };
    static void Slide()
    {
        var st = St(); if (Str(st, "phase") != "ride") return;
        double s = Num(st, "s"), l = Num(st, "l"), v = Num(st, "v");
        if (now < nextTap || u.Pad.Count < 2) return;
        // where it is now (once it has slid across)
        if (now - fUpAt > 260) { int at = 0; for (int i = 1; i < 3; i++) if (Math.Abs(Lanes[i] - l) < Math.Abs(Lanes[at] - l)) at = i; lane = at; }
        var items = Rt.Invoke(Inst, "_items").O as JsArray; if (items == null) return;
        // the best way through what's ahead (3,000 px of slide in steps of 30, three lanes, a lane's change takes its time)
        const int N = 100; const double Cell = 30; var pay = new double[N, 3]; int m = Math.Max(2, (int)Math.Ceiling(Env("VMOVE", 0.2) * v * 10 / Cell));
        for (int i = 0; i < items.Len; i++)
        {
            var qa = items.At(i).O as JsArray; string t = Rt.ToStr(qa.At(0)); double ds = Rt.ToNum(qa.At(1)) - s, ql = Rt.ToNum(qa.At(2));
            if (ds < -60 || ds > N * Cell + 60) continue;
            double hw = t == "log" ? 0.95 : t == "ramp" ? 0.87 : t is "slick" or "gold" ? 0.3 : 0.24, worth = t is "rock" or "gnome" or "hay" ? -24 : t == "log" ? -6 : t is "bucket" or "sand" or "leaves" ? -14 : t == "mud" ? -18 : t == "gold" ? 12 : t == "slick" ? 9 : t == "ramp" ? 7 : 0, half = worth > 0 ? 0 : t == "mud" ? 60 : 36;
            int c0 = Math.Max(0, (int)((ds - half) / Cell)), c1 = Math.Min(N - 1, (int)((ds + half) / Cell)); if (ds + half < 0 || c1 < c0) continue;
            for (int c = 0; c < 3; c++) if (Math.Abs(Lanes[c] - ql) < hw + 0.13) for (int k = c0; k <= c1; k++) pay[k, c] += worth / (c1 - c0 + 1);
        }
        var val = new double[N + 1, 3]; int best = lane;
        for (int k = N - 1; k >= 0; k--) for (int c = 0; c < 3; c++)
        {
            double top = pay[k, c] + val[k + 1, c]; int to = c;
            for (int d = -1; d <= 1; d += 2)
            {
                int e = c + d; if (e < 0 || e > 2) continue; double w = -0.25; int end = Math.Min(N, k + m);
                for (int q = k; q < end; q++) w += q - k < m * 0.35 ? pay[q, c] : q - k > m * 0.65 ? pay[q, e] : Math.Min(0, pay[q, c]) + Math.Min(0, pay[q, e]);
                w += val[end, e]; if (w > top + 1e-6) { top = w; to = e; }
            }
            val[k, c] = top; if (k == 0 && c == lane) best = to;
        }
        if (best == lane) return;
        bool right = best > lane; int pk = u.Pad.FindIndex(p => p.right == right);
        lane += right ? 1 : -1; TapHit("pad:" + pk); nextTap = now + 190;
    }

    static double kp = 0, bx, bz, bvx, bvz, aimOff, fs = 390; static bool toward;
    static void Pong()
    {
        var st = St(); string ph = Str(st, "phase"); double px = Num(st, "px");
        if (botAt == 0) { botAt = 1; Console.WriteLine("  pong state: " + Json(st)); }
        if (ph == "serve")
        {
            if (Json(st).Contains("\"serve\":1")) return;
            if (now > nextTap + 500) { var (x, y) = Dp(kp == 0 ? 430 : fs, 300); FDown(x, y); fs = kp == 0 ? 430 : fs; nextTap = now + 1500; }
            return;
        }
        if (ph != "play") return;
        nextTap = Math.Max(nextTap, now);
        if (kp == 0) { if (now > nextTap - 1500 + 0 && Math.Abs(px) > 0.02 && fDown && now - fAt > 350) { kp = (430 - 390) / px; Console.WriteLine($"  KP {kp:0}"); } else return; }
        if (!fDown) { var (x, y) = Dp(fs, 300); FDown(x, y); }
        var b = Rt.Get(st, "ball"); if (b.IsNullish) b = Rt.Get(st, "b"); if (!(b.O is JsArray ba)) return;
        double x1 = Rt.ToNum(ba.At(0)), z1 = Rt.ToNum(ba.At(2)); bvx = bvx * 0.6 + 0.4 * (x1 - bx) / (Dt / 1000); bvz = bvz * 0.6 + 0.4 * (z1 - bz) / (Dt / 1000); bx = x1; bz = z1;
        bool tw = bvz < -0.3; if (tw && !toward) aimOff = (rng.Next(2) == 0 ? -1 : 1) * (0.02 + 0.06 * rng.NextDouble()); toward = tw;
        double want = tw ? x1 + bvx * Math.Max(0, (0.45 - z1) / bvz) + aimOff : x1 * 0.2;
        want = Math.Max(-1, Math.Min(1, want));
        double to = 390 + want * kp, step = Math.Max(-9, Math.Min(9, (to - fs) * 0.22)); fs += step;
        var (mx, my) = Dp(fs, 300 + 3 * Math.Sin(now / 300)); FMove(mx, my);
    }

    // ---- a frame ----
    static List<YardDraw> _hud; static int _nest;
    static string Nest(string svg, string extra, bool own = true)
    {
        string p = "n" + (++_nest) + "-";
        if (own) svg = Own(svg, p);
        int a = svg.IndexOf("<svg", StringComparison.Ordinal); if (a < 0) return "";
        int b = svg.IndexOf('>', a);
        return Regex.Replace(svg.Substring(a, b - a), "\\s(x|y|width|height|style|class)=\"[^\"]*\"", "") + " " + extra + svg.Substring(b);
    }
    // what the app's renderer draws and a browser doesn't: a <g> in a <clipPath>; and <text> in the app's fonts, as SvgText
    static string Browser(string s)
    {
        if (s.Contains("<clipPath")) s = Regex.Replace(s, "(<clipPath[^>]*>)<g[^>]*>((?:(?!</?g[ >]|</clipPath>).)*)</g></clipPath>", "$1$2</clipPath>", RegexOptions.Singleline);
        if (s.Contains("<text")) s = Regex.Replace(s, "<text\\b([^>]*)>(.*?)</text>", m =>
        {
            if (_texts.TryGetValue(m.Value, out var o)) return o;
            var run = SvgText.Glyphs(TextIn(SvgMarkup.Parse("<svg xmlns=\"http://www.w3.org/2000/svg\">" + m.Value + "</svg>")));
            var g = new StringBuilder("<g" + Regex.Replace(m.Groups[1].Value, "\\s(x|y|dx|dy|font-[a-z]+|text-anchor|letter-spacing|textLength|lengthAdjust|dominant-baseline)=\"[^\"]*\"", "") + ">");
            if (run != null) foreach (var (d, x, y, k) in run.Glyphs) g.Append($"<path d=\"{d}\" transform=\"translate({F(x)} {F(y)}) scale({(k * run.XScale).ToString("0.######", IC)} {(-k).ToString("0.######", IC)})\"/>");
            if (_texts.Count > 4000) _texts.Clear();
            return _texts[m.Value] = g.Append("</g>").ToString();
        }, RegexOptions.Singleline);
        return s;
    }
    static SvgNode TextIn(SvgNode n) { if (n.Tag == "text") return n; foreach (var c in n.Children) { var t = TextIn(c); if (t != null) return t; } return null; }
    static readonly Dictionary<string, string> _texts = new Dictionary<string, string>();
    static string Own(string s, string p) => s.Replace("id=\"", "id=\"" + p).Replace("href=\"#", "href=\"#" + p).Replace("url(#", "url(#" + p).Replace("url(&quot;#", "url(&quot;#" + p);
    static readonly Dictionary<string, string> _pics = new Dictionary<string, string>();
    static readonly HashSet<string> _missing = new HashSet<string>();
    static string Pic(string res)
    {
        if (_pics.TryGetValue(res, out var o)) return o;
        foreach (var e in new[] { ".png", ".jpg" })
        {
            if (File.Exists(Res(res + e))) return _pics[res] = "file://" + Res(res + e);
            if (File.Exists(Res(res + e + ".bytes"))) { var t = Path.Combine(pics, res.Replace('/', '_') + e); File.Copy(Res(res + e + ".bytes"), t, true); return _pics[res] = "file://" + t; }
        }
        if (_missing.Add(res)) Console.WriteLine("  missing picture " + res);
        return _pics[res] = null;
    }
    static string Pictured(string s) => Regex.Replace(s, "href=\"(?!#|file:|data:|http)([^\"]+)\"", m => m.Groups[1].Value.StartsWith("shim-canvas:") ? "data-x=\"\"" : Pic(m.Groups[1].Value) is string q ? $"href=\"{q}\"" : m.Value);

    static void PageOf(StringBuilder sb, PageDraw d)
    {
        if (d.Opacity <= 0) return;
        string c0 = "", c1 = "";
        if (d.Clip) { string id = "pg" + (++_nest); c0 = $"<clipPath id=\"{id}\"><rect x=\"{F(d.CX0)}\" y=\"{F(d.CY0)}\" width=\"{F(d.CX1 - d.CX0)}\" height=\"{F(d.CY1 - d.CY0)}\"/></clipPath><g clip-path=\"url(#{id})\">"; c1 = "</g>"; }
        sb.Append(c0).Append($"<g transform=\"{M(d.M)}\" opacity=\"{F(d.Opacity)}\">");
        if (d.Layer != null) foreach (var q in d.Layer) PageOf(sb, q);
        else if (d.Svg != null) sb.Append(Nest(d.Svg, $"width=\"{d.W}\" height=\"{d.H}\" overflow=\"visible\""));
        else if (d.Res != null)
        {
            string r = Pic("Yard/page/" + d.Res), id = "uv" + (++_nest);
            string img = $"<image href=\"{r}\" width=\"{d.W}\" height=\"{d.H}\" preserveAspectRatio=\"none\"/>";
            if (d.U0 > 0 || d.U1 < 1 || d.V0 > 0 || d.V1 < 1) sb.Append($"<clipPath id=\"{id}\"><rect x=\"{F(d.U0 * d.W)}\" y=\"{F(d.V0 * d.H)}\" width=\"{F((d.U1 - d.U0) * d.W)}\" height=\"{F((d.V1 - d.V0) * d.H)}\"/></clipPath><g clip-path=\"url(#{id})\">{img}</g>"); else sb.Append(img);
        }
        sb.Append("</g>").Append(c1);
    }
    static void Piece(StringBuilder sb, ScreenPiece p)
    {
        if (p.Opacity <= 0 || p.Slot) return;
        string body = p.Solid != null ? $"<rect width=\"{F(p.W)}\" height=\"{F(p.H)}\" fill=\"{p.Solid}\"/>" : p.Picture != null ? $"<image href=\"{Pic(p.Picture)}\" width=\"{F(p.W)}\" height=\"{F(p.H)}\" preserveAspectRatio=\"none\"/>" : p.Svg == null ? null : Pictured(Own(p.Svg, "h" + (++_nest) + "-"));
        if (string.IsNullOrEmpty(body)) return;
        string c0 = "", c1 = "";
        if (p.Clip != null) { var c = p.Clip; string id = "hc" + (++_nest); c0 = $"<clipPath id=\"{id}\"><rect x=\"{F(c[0])}\" y=\"{F(c[1])}\" width=\"{F(c[2])}\" height=\"{F(c[3])}\" rx=\"{F(c[4])}\"/></clipPath><g clip-path=\"url(#{id})\">"; c1 = "</g>"; }
        sb.Append(c0).Append($"<g transform=\"{M(p.Transform)}\"{(p.Opacity < 1 ? $" opacity=\"{F(p.Opacity)}\"" : "")}>{body}</g>").Append(c1);
    }

    static string Frame(YardPageModel page)
    {
        _nest = 0;
        var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"{W}\" height=\"{H}\" viewBox=\"0 0 {W} {H}\">");
        if (gm == null) { sb.Append($"<g transform=\"scale({(W / 2340).ToString("0.######", IC)})\">"); PageOf(sb, page.Draw(now)); sb.Append("</g>"); }
        else Game(sb);
        if (gm != null && howTo != null) { var list = new List<ScreenPiece>(); Clocked(() => howTo.AddPieces(list)); foreach (var p in list) Piece(sb, p); }
        if (coverOn) foreach (var p in cover.Pieces(coverMs)) Piece(sb, p);
        double o = fDown ? 1 : 1 - (now - fUpAt) / 160;
        if (o > 0) { double r = fDown ? 18 : 18 + 14 * (1 - o); sb.Append($"<circle cx=\"{F(fx)}\" cy=\"{F(fy)}\" r=\"{F(r)}\" fill=\"#ffffff\" fill-opacity=\"{F(0.55 * o)}\" stroke=\"#3a2a4a\" stroke-opacity=\"{F(0.55 * o)}\" stroke-width=\"2\"/>"); }
        return Browser(sb.Append("</svg>").ToString());
    }

    // the game's stage and HUD (YardScreen.DrawGame / DrawStage; yard-test's Compose)
    static void Game(StringBuilder sb)
    {
        var g = gm.G;
        void Draw(YardDraw d) { if (d.Opacity > 0) sb.Append($"<g transform=\"{M(d.M)}\" opacity=\"{F(d.Opacity)}\">{Pictured(Nest(d.Sweep?.Now((float)(d.W * g.K), (float)(d.H * g.K)) ?? d.Svg, $"width=\"{F(d.W * g.K)}\" height=\"{F(d.H * g.K)}\" overflow=\"visible\""))}</g>"); }
        Draw(gm.Frame("#eaf7ff"));
        sb.Append($"<defs>{gm.ClipPath("frame")}</defs><g transform=\"{M(g.Stage)}\" clip-path=\"url(#frame)\">");
        foreach (var el in YardJs.Stage())
        {
            if (YardJs.Tag(el) == "svg")
            {
                var s = YardJs.Layer(el); string inner = Pictured(Nest(YardJs.Markup(el), "x=\"0\" y=\"0\" width=\"780\" height=\"360\" preserveAspectRatio=\"none\" overflow=\"visible\"", false));
                if (s == null) { sb.Append(inner); continue; }
                if (s[5] <= 0) continue;
                double ox = 780 * s[3] / 100, oy = 360 * s[4] / 100;
                sb.Append($"<g opacity=\"{F(s[5])}\" transform=\"{M(Affine.Translate(ox + 780 * s[0] / 100, oy + 360 * s[1] / 100) * Affine.ScaleBy(s[2], s[2]) * Affine.Translate(-ox, -oy))}\">{inner}</g>");
                continue;
            }
            if (!YardJs.Has(el, "yg-crl")) continue;
            var hosts = YardJs.Children(el);
            foreach (var (b, i) in hosts.Select((q, i) => (YardJs.Box(q), i)).OrderBy(q => q.Item1[7]).ThenBy(q => q.i))
            {
                if (b[8] > 0 || b[9] > 0) continue;
                var svg = YardJs.FirstSvg(hosts[i]); if (svg.IsNullish) continue;
                double x = 780 * b[0] / 100, y = 360 * b[1] / 100, w = 780 * b[2] / 100, h = 360 * b[3] / 100, ox = x + w * b[5] / 100, oy = y + h * b[6] / 100;
                sb.Append($"<g transform=\"rotate({F(b[4])} {F(ox)} {F(oy)})\">{Pictured(Nest(YardJs.Markup(svg), $"x=\"{F(x)}\" y=\"{F(y)}\" width=\"{F(w)}\" height=\"{F(h)}\" overflow=\"visible\""))}</g>");
            }
        }
        sb.Append("</g>");
        foreach (var d in _hud) Draw(d);
    }
}
