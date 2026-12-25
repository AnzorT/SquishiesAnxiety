// dotnet run -c Release --project tools/unity/squish-test -- video <dir> <seconds> <park.png> [part parts]
// Stress Squish as the park opens it, a new player's: the 3D / 2D card over the park (SquishPick), 3D tapped, the loading
// squishies (LaunchLoading), HOW TO PLAY by itself the first time, then a hand squishing Mittens: taps, holds, rubs and a
// two-finger turn, paid by the game's own rules (SquishRules). Unity's screen code (SquishPick, SquishTime) needs the
// engine, so what it does with its models is done here line for line; the toy is SquishToy, drawn by SquishShade.Render
// (the CPU reference of the stage's shader). 30 frames a second, f00000.svg ... (tools/unity/videos/render.mjs); `part
// parts`: only every parts-th frame's files (run side by side).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using SquishSquad.Anim;
using SquishSquad.Backend;
using SquishSquad.Games.Shared;
using SquishSquad.Games.Squish;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static class VideoTest
{
    const float W = 832, H = 384;
    static string X(string n) => File.ReadAllText(Program.Res("Squish/hud/" + n + ".xml"));
    static double Lerp(double t, double[] i, double[] o)
    {
        if (t <= i[0]) return o[0];
        for (int k = 1; k < i.Length; k++) if (t <= i[k]) return o[k - 1] + (o[k] - o[k - 1]) * (t - i[k - 1]) / (i[k] - i[k - 1]);
        return o[o.Length - 1];
    }
    static Affine About(HudBox b, Affine inner) => Affine.Translate(b.X + b.W / 2, b.Y + b.H / 2) * inner * Affine.Translate(-b.W / 2, -b.H / 2);

    // a stroke of the hand: from `At` (ms of play) for `Ms`, where it is at u 0..1 (stage dp); two fingers: turning
    sealed class Stroke { public double At, Ms; public Func<double, (double x, double y)> Path; public bool Two; }

    static List<Stroke> Strokes(double S, double until)
    {
        var r = new Random(5); var l = new List<Stroke>(); double t = 500;
        (double x, double y) P(double nx, double ny) => (S / 2 * (1 + nx), S / 2 * (1 - ny));
        void Tap(double nx, double ny, double ms) { l.Add(new Stroke { At = t, Ms = ms, Path = _ => P(nx, ny) }); t += ms + 330 + r.Next(220); }
        void Rub(double nx, double ny, double rx, double ry, double turns, double ms) { l.Add(new Stroke { At = t, Ms = ms, Path = u => { double a = u * turns * 2 * Math.PI, k = Math.Min(1, u * 6); return P(nx + rx * k * Math.Cos(a), ny + ry * k * Math.Sin(a)); } }); t += ms + 500; }
        void Drag(double x0, double y0, double x1, double y1, double ms) { l.Add(new Stroke { At = t, Ms = ms, Path = u => { double e = u < .8 ? .5 - .5 * Math.Cos(u / .8 * Math.PI) : 1; return P(x0 + (x1 - x0) * e, y0 + (y1 - y0) * e); } }); t += ms + 450; }
        void Turn(double dx, double ms) { l.Add(new Stroke { At = t, Ms = ms, Two = true, Path = u => { double e = .5 - .5 * Math.Cos(u * Math.PI); return P(-dx / 2 + dx * e, 0); } }); t += ms + 900; }
        while (t < until)
        {
            Tap(0, -.12, 520); Tap(-.16, .12, 470); Tap(.17, .13, 470); Tap(.02, .3, 560);
            Rub(0, -.05, .16, .12, 3, 4300);
            Drag(-.2, .05, .22, -.05, 1500); Drag(.05, .3, 0, -.25, 1500);
            Turn(.75, 1500);
            Tap(.1, -.2, 900); Rub(0, .14, .2, .06, 4, 3800);
            Turn(-.6, 1300);
            Tap(-.1, -.25, 480); Tap(.12, -.05, 480); Drag(.22, .16, -.2, .1, 1300);
        }
        return l;
    }

    public static int Run(string dir, double seconds, string park, int part, int parts)
    {
        dir = Path.GetFullPath(dir); Directory.CreateDirectory(dir);
        UiFont.ReadJson = n => File.ReadAllText(Program.Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, new JsonSerializerOptions { IncludeFields = true });
        SquishHudArt.Xml = X;
        Card.LoadXml = n => File.ReadAllText(Program.Res("Cards/" + n + ".xml"));
        SquishPlayArt.PlayroomSvg = (w, h) => SquishSquad.Games.Squishdoku.Rooms.Svg("living", "day", w, h, true);
        VideoKit.Res = Program.Res;
        const string key = "mittens", id = "1";
        var profile = new Dictionary<string, object> { ["coins"] = 100.0, ["gems"] = 20.0, ["ownedIds"] = new List<object> { id } };
        var L = new SquishLayout(W, H, (IDictionary<string, object>)Json.Parse(File.ReadAllText(Program.Res("Squish/hud.json"))));
        var tk = new Ticker(0); Ticker.Default = tk;
        var rnd = new Random(3);

        // the card's pictures
        string pic = "Chests/look/" + key; (float, float, float, float) frame = (0, 0, 1, 1);   // (Roster.Picture, PictureFrame of a creature with a look)
        string dim = SquishHudArt.Dim(W, H, "rgba(40,20,6,0.55)"), panel = SquishPlayArt.PickPanel(), close = SquishPlayArt.Close();
        string[] tiles = { SquishPlayArt.Tile(false, pic, frame), SquishPlayArt.Tile(true, pic, frame) };
        float cardX = (float)Math.Round((W - SquishPlayArt.PickW) / 2), cardY = (float)Math.Round((H - SquishPlayArt.PickH) / 2);
        const double InMs = 260, OutMs = 160, PickDown = 1700, PickUp = 1810;

        // Squish Time's
        double open = PickUp + OutMs, coverOver = -1, playT0 = -1;
        var load = new LaunchLoading(W, H, 2); double shown = 0; bool leaving = false;
        var seen = new HashSet<string>(); HowToOverlay.WasSeen = seen.Contains; HowToOverlay.MarkSeen = k => seen.Add(k);
        var how = new HowToOverlay("squish", W, H, () => SquishHowTo.Pages(false)); double howNext = -1; int howStep = 0; Action howUp = null; double howUpAt = 0;
        var toy = SquishToy.MakeCard(ToyTest.Moves().TryGetValue(id, out var cd) ? cd : null, SquishRules.StageOf(profile, id), rnd.NextDouble() * 10000, rnd.NextDouble() * 10);
        toy.Random = rnd.NextDouble;
        toy.SetPoke(SquishRules.PokeStrengthScales[2], false);
        var (tw, th, trgba) = Png.Read(Program.Res("Squish/cards/mittens.png.bytes"));
        var tex = new SquishShade.Tex { W = tw, H = th, Rgba = trgba };
        double mult = SquishRules.CoinMultiplier(profile, DateTime.Now), balance = 0, earned = 0, bumpAt = -1e9;
        string sky = SquishSky.Svg(W, H), coin = SquishPlayArt.Coin(SquishPlayArt.CoinSize), ring = SquishHudArt.Ring((float)SquishRules.RippleMax, 3, "rgba(255,111,189,0.7)");
        var hud = new List<(string svg, HudBox b, float margin)> { (X("back"), L.Back, 6), (X("gear"), L.Gear, 6), (X("gear-glyph"), L.GearGlyph, 6), (SquishHowTo.Orb(L.Help.W, L.Help.H), L.Help, 6) };
        string strip = SquishPlayArt.Strip(L.AdStrip.W, L.AdStrip.H, false), tv = SquishPlayArt.Tv(SquishPlayArt.AdTv);
        var ads = Enumerable.Range(0, 3).Select(i => SquishPlayArt.AdLook(SquishPlayArt.AdLabel(i, -1), L.AdButtonW)).ToArray();
        // ripples, +N stickers, flying coins (SquishTime's Grant2D / Banked / SpawnCoins / PlaceCoins)
        var ripT = new double[] { -1e9, -1e9, -1e9 }; var ripAt = new (double x, double y)[3]; int nextRip = 0;
        var stT = new double[] { -1e9, -1e9, -1e9 }; var stAt = new (double x, double y)[3]; var stN = new int[3]; int nextSt = 0;
        const int FlyN = 14; const double FlyMs = 760, FlyPopMs = 170, FlyStaggerMs = 60;
        var flyOn = new bool[FlyN]; var flyAt = new double[FlyN]; var flyFrom = new (double x, double y)[FlyN]; var flyV = new int[FlyN]; int nextFly = 0;
        Func<double, double> coinEase = Easing.Bezier(0.25, 0.6, 0.35, 1), ripEase = Easing.Out(Easing.Quad);
        var earner = new SquishRules.Earner(); var taps = new SquishRules.TapPay(); var abuse = new SquishRules.AbuseGuard();
        List<Stroke> strokes = null; int at = 0; Stroke on = null; double holdStart = 0; (double x, double y) last = default, anchor = default; int presses = 0, punished = 0;
        void Land(int i, double now) { flyOn[i] = false; balance += flyV[i]; bumpAt = now; }
        void Banked(int gain, double now)
        {
            earned += gain;
            int c = nextSt++ % 3; stAt[c] = last; stN[c] = gain; stT[c] = now;
            int k = Math.Max(1, Math.Min(gain, 8)), each = gain / k, extra = gain - each * k;
            for (int j = 0; j < k; j++)
            {
                int i = nextFly++ % FlyN;
                if (flyOn[i]) Land(i, now);
                flyOn[i] = true; flyAt[i] = now + j * FlyStaggerMs;
                flyFrom[i] = (L.Stage.X + last.x + rnd.NextDouble() * 24 - 12, L.Stage.Y + last.y + rnd.NextDouble() * 16 - 10);
                flyV[i] = each + (j < extra ? 1 : 0);
            }
        }
        (double, double) Ndc((double x, double y) p) => (p.x / L.StageSize * 2 - 1, -(p.y / L.StageSize * 2 - 1));

        int frames = (int)(seconds * 60), n = 0, done = 0; var sw = Stopwatch.StartNew(); double shadeMs = 0;
        for (int f = 0; f < frames; f++)
        {
            double now = f * 1000.0 / 60;
            tk.Tick(now);
            bool game = now >= open;
            double ms = now - open;
            if (now >= PickDown && now < PickDown + 17) { var (x, y) = SquishPlayArt.TileAt(0); VideoKit.FingerDown(cardX + x + SquishPlayArt.TileW / 2, cardY + y + SquishPlayArt.TileH * .55, now); }
            if (now >= PickUp && now < PickUp + 17) VideoKit.FingerUp(now);

            // ---- HOW TO PLAY: looked at, its second page turned to if it has one, GOT IT!
            if (coverOver >= 0 && playT0 < 0)
            {
                if (howUp != null && now >= howUpAt) { howUp(); howUp = null; VideoKit.FingerUp(now); }
                if (!how.Open && howStep == 0) { how.FirstTime(); howStep = 1; howNext = now + 3600; }
                else if (howStep == 1 && now >= howNext)
                {
                    var b = how.Card.Buttons.First(q => q.Look?.Label != null && q.Look.Label.StartsWith("GOT IT"));
                    var p = b.Face.Transform.Apply(new Vec2(b.W / 2, b.H / 2)); float px = (float)p.X, py = (float)p.Y;
                    how.Down(px, py); VideoKit.FingerDown(px, py, now); howUpAt = now + 90; howUp = () => how.Up(px, py); howStep = 2;
                }
                else if (howStep == 2 && !how.Open) { playT0 = now; strokes = Strokes(L.StageSize, seconds * 1000); }
            }

            // ---- the hand (SquishTime.HandleInput: Grant, Move, PayHold, Release)
            if (playT0 >= 0)
            {
                double t = now - playT0;
                if (on == null && at < strokes.Count && t >= strokes[at].At)
                {
                    on = strokes[at++]; last = anchor = on.Path(0); holdStart = now;
                    VideoKit.FingerDown(L.Stage.X + last.x, L.Stage.Y + last.y, now);
                    if (!on.Two)
                    {
                        var (nx, ny) = Ndc(last); toy.PointerDown(nx, ny); taps.Down(); presses++;
                        int r = nextRip++ % 3; ripAt[r] = last; ripT[r] = now;
                        earner.Start(now);
                    }
                }
                else if (on != null)
                {
                    double u = (t - on.At) / on.Ms;
                    if (u < 1)
                    {
                        if (!on.Two) { int g = taps.Held(now - holdStart); if (g > 0) { g = SquishRules.Scaled(g, false, 1, mult); earner.Accum += g; Banked(g, now); } }
                        var p = on.Path(u);
                        VideoKit.FingerMove(L.Stage.X + p.x, L.Stage.Y + p.y);
                        if (on.Two) { toy.Orbit(p.x - last.x, p.y - last.y); last = p; }
                        else if (p != last)
                        {
                            last = p; var (nx, ny) = Ndc(p); toy.PointerMove(nx, ny);
                            double ax = p.x - anchor.x, ay = p.y - anchor.y;
                            if (ax * ax + ay * ay >= SquishRules.SoundMotionDp * SquishRules.SoundMotionDp)
                            { anchor = p; foreach (int g in earner.NoteMotion(now, false, 1, mult)) Banked(g, now); }
                        }
                    }
                    else
                    {
                        if (on.Two) { toy.EndOrbit(); toy.PointerUp(now); }
                        else
                        {
                            var res = toy.PointerUp(now); double hold = now - holdStart;
                            if (res.wasPoke)
                            {
                                int g = taps.Up(now, hold); if (g > 0) { g = SquishRules.Scaled(g, false, 1, mult); earner.Accum += g; Banked(g, now); }
                                if (hold < SquishRules.HoldAbuseMs && abuse.Register(now)) punished++;
                            }
                            earner.Stop();
                        }
                        VideoKit.FingerUp(now); on = null;
                    }
                }
            }
            if (game) toy.Tick(1 / 60.0, now);

            // ---- the cover (SquishTime.Cover)
            List<ScreenPiece> cover = null;
            if (game && coverOver < 0)
            {
                bool ready = ms >= 1500;
                shown = ready ? 1 : Math.Max(shown, Math.Min(0.95, ms / 1500));
                if (!leaving) load.Progress(shown, ms);
                if (ready && !leaving) { leaving = true; load.LeaveAt(ms); }
                cover = load.Pieces(ms);
                if (leaving && load.Over(ms)) { coverOver = now; cover = null; }
            }
            // (the coins land by the clock, drawn or not)
            for (int i = 0; i < FlyN; i++) if (flyOn[i] && now - flyAt[i] >= FlyMs) Land(i, now);
            how.Card?.Update();
            if (how.Card != null && !how.Card.Shown) how.AddPieces(new List<ScreenPiece>());

            if (f % 2 != 0) continue;
            int k0 = n++;
            string finger = VideoKit.Finger(now);
            if (k0 % parts != part) continue;

            var sb = VideoKit.Begin();
            if (!game)
            {
                // ---- the park, the card over it (SquishPick.Place)
                sb.Append($"<image href=\"file://{park}\" width=\"832\" height=\"384\"/>");
                double k, op;
                if (now >= PickUp) { double u = Math.Min(1, (now - PickUp) / OutMs); k = 1 - 0.1 * u; op = 1 - u; }
                else { double u = Math.Min(1, now / InMs), c = 1.70158; k = 0.8 + 0.2 * (1 + (c + 1) * Math.Pow(u - 1, 3) + c * Math.Pow(u - 1, 2)); op = Math.Min(1, now / (InMs * 0.6)); }
                var card = Affine.Translate(cardX + SquishPlayArt.PickW / 2, cardY + SquishPlayArt.PickH / 2) * Affine.ScaleBy(k, k) * Affine.Translate(-SquishPlayArt.PickW / 2, -SquishPlayArt.PickH / 2);
                VideoKit.Piece(sb, dim, null, null, W, H, 0, Affine.Identity, op, null);
                VideoKit.Piece(sb, panel, null, null, SquishPlayArt.PickW, SquishPlayArt.PickH, 8, card, op, null);
                for (int i = 0; i < 2; i++)
                {
                    var (x, y) = SquishPlayArt.TileAt(i);
                    VideoKit.Piece(sb, tiles[i], null, null, SquishPlayArt.TileW, SquishPlayArt.TileH + 5, 6, card * Affine.Translate(x, y) * Fx.Pressed(SquishPlayArt.TileW, SquishPlayArt.TileH, i == 0 && now >= PickDown && now < PickUp ? 1 : 0), op, null);
                }
                var (cx, cy) = SquishPlayArt.CloseAt;
                VideoKit.Piece(sb, close, null, null, SquishPlayArt.CloseSize, SquishPlayArt.CloseSize + 3, 4, card * Affine.Translate(cx, cy), op, null);
            }
            else
            {
                sb.Append("<rect width=\"832\" height=\"384\" fill=\"#000\"/>");
                if (cover == null || leaving)
                {
                    void Put(string svg, HudBox b, float margin, Affine? m = null, double op = 1) => VideoKit.Piece(sb, svg, null, null, b.W, b.H, margin, m ?? Affine.Translate(b.X, b.Y), op, null);
                    Put(sky, new HudBox(0, 0, W, H), 0);
                    // the toy, over black and over white for its coverage (PlayShot)
                    double s0 = sw.Elapsed.TotalMilliseconds;
                    int sp = (int)Math.Round(L.Stage.W * 1560 / W);
                    var bk = SquishShade.Render(toy, tex, sp, 2, new byte[] { 0, 0, 0 }); var wh = SquishShade.Render(toy, tex, sp, 2, new byte[] { 255, 255, 255 });
                    var px = new byte[sp * sp * 4];
                    for (int i = 0; i < px.Length; i += 4)
                    {
                        double a = Math.Max(0, Math.Min(1, 1 - ((wh[i] - bk[i]) + (wh[i + 1] - bk[i + 1]) + (wh[i + 2] - bk[i + 2])) / 765.0));
                        if (a <= 0.002) continue;
                        for (int c = 0; c < 3; c++) px[i + c] = (byte)Math.Max(0, Math.Min(255, Math.Round(bk[i + c] / a)));
                        px[i + 3] = (byte)Math.Round(a * 255);
                    }
                    string toyPng = Path.Combine(dir, $"toy{k0:00000}.png"); Png.Write(toyPng, sp, sp, px);
                    shadeMs += sw.Elapsed.TotalMilliseconds - s0;
                    sb.Append($"<image href=\"file://{toyPng}\" x=\"{UiSvg.F(L.Stage.X)}\" y=\"{UiSvg.F(L.Stage.Y)}\" width=\"{UiSvg.F(L.Stage.W)}\" height=\"{UiSvg.F(L.Stage.H)}\"/>");
                    for (int i = 0; i < 3; i++)
                    {
                        double q = Math.Min(1, (now - ripT[i]) / SquishRules.RippleLifetimeMs); if (q >= 1) continue;
                        double t = ripEase(q), s = 0.25 + 0.75 * t;
                        Put(ring, new HudBox(0, 0, 180, 180), 6, About(new HudBox((float)(L.Stage.X + ripAt[i].x - 90), (float)(L.Stage.Y + ripAt[i].y - 90), 180, 180), Affine.ScaleBy(s, s)), Lerp(t, new double[] { 0, 0.15, 1 }, new[] { 0, 0.5, 0 }));
                    }
                    for (int i = 0; i < 3; i++)
                    {
                        double q = Math.Min(1, (now - stT[i]) / SquishRules.FloatingCoinMs); if (q >= 1) continue;
                        double t = coinEase(q), ty = 8 + (-SquishRules.FloatingCoinRise - 8) * t;
                        var st = SquishHudArt.Sticker(Math.Max(1, stN[i])); SquishHudArt.FloatRow(st, out _, out var sx, out var sy, out _, out _);
                        VideoKit.Piece(sb, st.Markup(), null, null, st.W, st.H, 8, Affine.Translate(L.Stage.X + stAt[i].x - 40 + sx, L.Stage.Y + stAt[i].y - 60 + ty + sy), Lerp(t, new[] { 0, 0.15, 0.75, 1 }, new double[] { 0, 1, 1, 0 }), null);
                    }
                    Put(strip, L.AdStrip, 6);
                    foreach (var (svg, b, margin) in hud) Put(svg, b, margin);
                    var pill = SquishPlayArt.Pill(Math.Floor(balance + 0.5), out var pw); Put(pill, new HudBox(L.Pill.X, L.Pill.Y, pw, SquishPlayArt.PillH), 6);
                    double bump = Math.Max(0, 1 - (now - bumpAt) / 220);
                    Put(coin, new HudBox(0, 0, SquishPlayArt.CoinSize, SquishPlayArt.CoinSize), 4, About(L.PillCoin, Affine.ScaleBy(1 + 0.32 * bump, 1 + 0.32 * bump)));
                    for (int i = 0; i < 3; i++)
                    {
                        Put(SquishPlayArt.AdButton(ads[i]), new HudBox(L.Ads[i].X, L.Ads[i].Y, ads[i].RingW, ads[i].H), 4);
                        Put(tv, L.AdTvs[i], 4, About(L.AdTvs[i], Affine.Rotate(9 * Math.Sin((now + i * 700) / 2600 * 2 * Math.PI))));
                    }
                    float cs = SquishPlayArt.CoinSize;
                    for (int i = 0; i < FlyN; i++)
                    {
                        double t = now - flyAt[i]; if (!flyOn[i] || t < 0) continue;
                        double x, y, sc; var fr = flyFrom[i];
                        if (t < FlyPopMs) { double u = t / FlyPopMs, e = 1 - (1 - u) * (1 - u); x = fr.x; y = fr.y - 26 * e; sc = 0.35 + 0.8 * e; }
                        else
                        {
                            double u = (t - FlyPopMs) / (FlyMs - FlyPopMs), e = u * u * (3 - 2 * u);
                            double x0 = fr.x, y0 = fr.y - 26, x2 = L.PillCoin.X + cs / 2, y2 = L.PillCoin.Y + cs / 2, x1 = (x0 + x2) / 2, y1 = Math.Min(y0, y2) - 50;
                            x = (1 - e) * (1 - e) * x0 + 2 * (1 - e) * e * x1 + e * e * x2; y = (1 - e) * (1 - e) * y0 + 2 * (1 - e) * e * y1 + e * e * y2; sc = 1.15 - 0.2 * e;
                        }
                        Put(coin, new HudBox(0, 0, cs, cs), 4, About(new HudBox((float)(x - cs / 2), (float)(y - cs / 2), cs, cs), Affine.ScaleBy(sc, sc)));
                    }
                    if (how.Card != null && how.Card.Shown) foreach (var l in how.Card.Layers()) if (l.Visible && l.Creature == null) VideoKit.Piece(sb, l.Sweep?.Now(l.W, l.H) ?? l.Markup, null, l.Solid, l.W, l.H, l.Margin, l.Transform, l.Opacity, null);
                }
                if (cover != null) foreach (var p in cover) VideoKit.Piece(sb, p.Svg, p.Picture, p.Solid, p.W, p.H, p.Margin, p.Transform, p.Opacity, p.Clip);
            }
            // the second finger of a turn, beside the first
            if (on != null && on.Two && finger != "") finger = $"<g transform=\"translate(-26 0)\">{finger}</g><g transform=\"translate(26 0)\">{finger}</g>";
            File.WriteAllText(Path.Combine(dir, $"f{k0:00000}.svg"), sb.Append(finger).Append("</svg>").ToString());
            if (++done % 100 == 0) Console.WriteLine($"  part {part}: frame {k0}, {now / 1000:0.0} s, {balance} coins, toy {shadeMs / done:0} ms a frame");
        }
        Console.WriteLine($"{n} frames ({done} written); play from {playT0 / 1000:0.0} s, {presses} presses, {earned} coins earned, {balance} counted, punished {punished}; missing pictures: {string.Join(", ", VideoKit.Missing)}");
        return 0;
    }
}

// (LoadingScreens.cs is `using` it)
namespace SquishSquad.Screens { }
