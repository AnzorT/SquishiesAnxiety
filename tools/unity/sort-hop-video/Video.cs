// dotnet run -c Release --project tools/unity/sort-hop-video -- <sort|hop> <dir> <seconds> [level]
// Squish Sort or Squish Hop as the Game Park opens it, a new player's (or, Sort, one the bot has
// played off camera up to [level]): HOW TO PLAY over the hub, REGULAR, the level map,
// its level tapped, then a bot playing by touch, the cards' buttons pressed; 30 frames a second, f00000.svg ... (for
// tools/unity/videos/render.mjs). A frame is one or more <svg>s laid over each other: a fridge door and Hop's rug are
// each one of their own, turned in perspective by a CSS matrix (the projection Unity's meshes follow).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using SquishSquad.Anim;
using SquishSquad.Creatures;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Hop;
using SquishSquad.Games.Shared;
using SquishSquad.Games.Sort;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;
using Geo = SquishSquad.Games.Sort.SortGeometry;

static class Program
{
    static string Root => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../"));
    static string Res(string p) => Path.Combine(Root, "unity/Assets/Resources", p);
    static string Text(string p) => File.ReadAllText(Res(p));
    static string F(double v) => v.ToString("0.######", CultureInfo.InvariantCulture);
    const string FULL = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"832\" height=\"384\" viewBox=\"0 0 832 384\">";
    const double PX = 1.875;   // the video's pixels a dp
    const double DT = 1000.0 / 60;

    static int Main(string[] args) => RigThread.Run(() => Go(args[0], args[1], double.Parse(args[2], CultureInfo.InvariantCulture), args.Length > 3 ? int.Parse(args[3]) : 1));

    // ---- the frame being drawn
    static StringBuilder sb;
    static string _wrap = "";   // the group open round everything now (the level's slide and fade)
    static Affine _slot = Affine.Identity; static double _slotOp = 1;
    static void Group(Affine m, double op) { _slot = m; _slotOp = op; _wrap = $"<g transform=\"{VideoKit.M(m)}\"{(op < 1 ? $" opacity=\"{F(op)}\"" : "")}>"; sb.Append(_wrap); }
    static void EndGroup() { sb.Append("</g>"); _wrap = ""; _slot = Affine.Identity; _slotOp = 1; }

    // `inner` (an svg's children in a box x, y, w, h dp) laid flat on a plane: its corners at `map`'s
    static void Plane(string inner, double x, double y, double w, double h, Func<double, double, Vec2> map, double op)
    {
        if (_wrap != "") sb.Append("</g>");
        sb.Append("</svg>");
        Vec2 P(double u, double v) { var q = _slot.Apply(map(u, v)); return new Vec2(q.X * PX, q.Y * PX); }
        var a = P(x, y); var b = P(x + w, y); var c = P(x + w, y + h); var d = P(x, y + h);
        // the projective map of the unit square onto a b c d, then the box's pixels onto the square
        double sx = a.X - b.X + c.X - d.X, sy = a.Y - b.Y + c.Y - d.Y, dx1 = b.X - c.X, dx2 = d.X - c.X, dy1 = b.Y - c.Y, dy2 = d.Y - c.Y;
        double den = dx1 * dy2 - dx2 * dy1;
        if (Math.Abs(den) > 1e-6)
        {
            double g = (sx * dy2 - dx2 * sy) / den, k = (dx1 * sy - sx * dy1) / den, W = w * PX, H = h * PX;
            string m = string.Join(",", new[] { (b.X - a.X + g * b.X) / W, (b.Y - a.Y + g * b.Y) / W, 0, g / W, (d.X - a.X + k * d.X) / H, (d.Y - a.Y + k * d.Y) / H, 0, k / H, 0, 0, 1, 0, a.X, a.Y, 0, 1 }.Select(v => v.ToString("0.##########", CultureInfo.InvariantCulture)));
            sb.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"{F(x)} {F(y)} {F(w)} {F(h)}\" preserveAspectRatio=\"none\" style=\"width:{F(W)}px;height:{F(H)}px;transform-origin:0 0;transform:matrix3d({m});opacity:{F(op * _slotOp)}\">{inner}</svg>");
        }
        sb.Append(FULL).Append(_wrap);
    }

    static string Inner(Action<StringBuilder> draw) { var s = new StringBuilder(); draw(s); return s.ToString(); }
    static readonly Dictionary<string, (int w, int h)> _sizes = new Dictionary<string, (int, int)>();
    // resizeMode contain: a picture's own shape, centred in its box
    static void Contain(string pic, float w, float h, Affine m, double op)
    {
        if (!(VideoKit.Pic(pic) is string url)) return;
        if (!_sizes.TryGetValue(url, out var z))
        {
            var b = new byte[24]; using (var s = File.OpenRead(url.Substring(7))) s.Read(b, 0, 24);
            z = b[0] == 0x89 ? ((b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19], (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23]) : ((int)w, (int)h);
            _sizes[url] = z;
        }
        double k = Math.Min(w / z.w, h / z.h), fw = z.w * k, fh = z.h * k;
        VideoKit.Piece(sb, null, pic, null, (float)fw, (float)fh, 0, m * Affine.Translate((w - fw) / 2, (h - fh) / 2), op, null);
    }

    static void Door(DoorView d, string markup, float w, float h, float mg, double op) =>
        Plane(Inner(s => VideoKit.Piece(s, markup, null, null, w, h, mg, Affine.Identity, 1, null)), -mg, -mg, w + 2 * mg, h + 2 * mg, d.Map, op);

    static void DrawCards(IEnumerable<IEnumerable<CardLayer>> cards)
    {
        foreach (var layers in cards)
            foreach (var l in layers)
            {
                if (!l.Visible || l.Opacity <= 0) continue;
                if (l.Creature != null) { VideoKit.Creature(sb, l.Creature, l.Transform, l.Opacity); continue; }
                VideoKit.Piece(sb, l.Sweep?.Now(l.W, l.H) ?? l.Markup, null, l.Solid, l.W, l.H, l.Margin, l.Transform, l.Opacity, null);
            }
    }

    // ---- the stage page's squishies, as Creatures/StageView stacks them
    static readonly Regex RigShadow = new Regex("<ellipse[^>]*fill=\"#6a1b9a\"[^>]*?(/>|></ellipse>)", RegexOptions.Compiled);
    const string SHADOW = "<svg><defs><radialGradient id=\"sh\" cx=\"50\" cy=\"50\" r=\"50\" gradientUnits=\"userSpaceOnUse\"><stop offset=\"0\" stop-color=\"#6a1b9a\" stop-opacity=\"0.34\"/><stop offset=\"0.55\" stop-color=\"#6a1b9a\" stop-opacity=\"0.2\"/><stop offset=\"1\" stop-color=\"#6a1b9a\" stop-opacity=\"0\"/></radialGradient></defs><circle cx=\"50\" cy=\"50\" r=\"50\" fill=\"url(#sh)\"/></svg>";
    static int _rn;
    static void Rigs(RigStage stage, Affine area)
    {
        var (items, clip) = stage.ReadWithClip();
        var draw = new List<(double z, int dom, RigStage.Item it, bool shadow)>();
        foreach (var it in items) { draw.Add((it.Z, it.Index * 2 + 1, it, false)); if (it.HasShadow) draw.Add((it.ShadowZ, it.Index * 2, it, true)); }
        string end = "";
        if (clip != null)
        {
            double l = area.Apply(new Vec2(clip.Value.left, 0)).X, r = area.Apply(new Vec2(clip.Value.right, 0)).X; string id = "rc" + _rn++;
            sb.Append($"<clipPath id=\"{id}\"><rect x=\"{F(l)}\" y=\"-50\" width=\"{F(Math.Max(0, r - l))}\" height=\"500\"/></clipPath><g clip-path=\"url(#{id})\">"); end = "</g>";
        }
        foreach (var (_, _, it, shadow) in draw.OrderBy(d => d.z).ThenBy(d => d.dom))
        {
            if (shadow) { VideoKit.Piece(sb, SHADOW, null, null, 100, 100, 1, area * it.ShadowBox, it.ShadowOpacity, null); continue; }
            if (it.Opacity <= 0 || !(new StageRig(it.Host, 0).FrameAt(0) is string svg)) continue;
            svg = RigShadow.Replace(svg, "");
            int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal);
            var vb = Regex.Match(svg.Substring(0, a), "viewBox=\"([^\"]+)\"");
            string p = "r" + _rn++ + "-";
            var inner = svg.Substring(a, b - a).Replace("id=\"", "id=\"" + p).Replace("href=\"#", "href=\"#" + p).Replace("url(#", "url(#" + p).Replace("href=\"grain\"", "href=\"file://" + Res("Creatures/grain-tile.png") + "\"");
            sb.Append($"<g transform=\"{VideoKit.M(area * it.Box)}\"{(it.Opacity < 1 ? $" opacity=\"{F(it.Opacity)}\"" : "")}><svg x=\"0\" y=\"0\" width=\"100\" height=\"100\" viewBox=\"{(vb.Success ? vb.Groups[1].Value : "0 0 100 100")}\" overflow=\"visible\">{inner}</svg></g>");
        }
        sb.Append(end);
    }

    // ---- the games' data
    static SortData SortStuff()
    {
        var d = new SortData { BackXml = Text("Sort/back.xml"), BackLipXml = Text("Hop/back-lip.xml"), BackTopXml = Text("Hop/back-top.xml"), PauseTopXml = Text("Hop/pause-top.xml") };
        var props = JsonDocument.Parse(Text("Sort/props.json")).RootElement; var pools = JsonDocument.Parse(Text("Sort/sort.json")).RootElement;
        foreach (var t in new[] { "fridge", "cupboard" })
        {
            d.Props[t] = props.GetProperty(t).EnumerateArray().Select(e => e.GetString()).ToList();
            d.Pools[t] = pools.GetProperty(t).EnumerateArray().Select(e => new PoolEntry(e.GetProperty("id").GetString(), "Stack/art/" + e.GetProperty("file").GetString())).ToList();
        }
        return d;
    }
    static List<HopSquishy> HopCast()
    {
        // (RosterConfig.InGames: no heroes, no season-pass creature)
        var shop = JsonDocument.Parse(Text("Shop/shop.json")).RootElement; 
        bool In(JsonElement c) => new[] { "snack", "fruit", "pet" }.Contains(c.GetProperty("set").GetString()) && c.GetProperty("id").ToString() != "15";   // (the groups in the game: ../shared/InGame.cs)
        // (what isn't released, for Sort's: RosterConfig.IdOut / KeyOut)
        var hiddenOnes = shop.GetProperty("roster").EnumerateArray().Where(c => !In(c)).ToList();
        var hiddenIds = hiddenOnes.Select(c => c.GetProperty("id").GetString()).ToHashSet(); var hiddenKeys = hiddenOnes.Select(c => c.GetProperty("key").GetString()).ToHashSet();
        var outs = shop.GetProperty("roster").EnumerateArray().Where(c => !In(c) || c.GetProperty("pass").GetBoolean()).Select(c => c.GetProperty("key").GetString()).ToHashSet();
        SortLevel.IdIsOut = id => !hiddenIds.Contains(id); SortDef.KeyIsOut = k => !hiddenKeys.Contains(k); HubsData.InGames = k => !hiddenKeys.Contains(k);
        var j = JsonDocument.Parse(Text("Hop/hop.json")).RootElement; var heads = j.GetProperty("heads").EnumerateArray().Select(h => h.GetString()).ToHashSet();
        return j.GetProperty("cast").EnumerateArray().Where(c => !outs.Contains(c.GetProperty("key").GetString())).Select(c =>
        {
            var key = c.GetProperty("key").GetString(); var file = c.GetProperty("file").GetString();
            return new HopSquishy
            {
                Id = c.GetProperty("id").GetString(), Key = key, Ar = (float)c.GetProperty("ar").GetDouble(), Box = c.GetProperty("box").EnumerateArray().Select(v => (float)v.GetDouble()).ToArray(),
                Picture = string.IsNullOrEmpty(file) ? null : "Stack/art/" + file, Happy = heads.Contains(key) ? "Hop/heads/" + key + "-happy" : null, Sad = heads.Contains(key) ? "Hop/heads/" + key + "-sad" : null,
            };
        }).ToList();
    }

    // ---- a finger's move, played over the frames: (ms after its start, x, y); the first is the press, the last the lift
    sealed class Gesture { public double T0; public (double t, float x, float y)[] At; public int I; }

    static int Go(string game, string dir, double seconds, int lv)
    {
        Directory.CreateDirectory(dir);
        UiFont.ReadJson = n => Text("Fonts/" + n + ".json");
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, new JsonSerializerOptions { IncludeFields = true });
        var ars = JsonDocument.Parse(Text("Stack/stack.json")).RootElement.GetProperty("artList").EnumerateArray().ToDictionary(a => a.GetProperty("key").GetString(), a => a.GetProperty("ar").GetSingle());
        TrioItem.ArOf = k => ars.TryGetValue(k, out var v) ? v : 1;
        Card.LoadXml = n => Text("Cards/" + n + ".xml");
        HubsData.LoadXml = n => Text(n + ".xml");
        HubsData.Current = JsonSerializer.Deserialize<HubsData>(Text("Hubs/hubs.json"), new JsonSerializerOptions { IncludeFields = true });
        HopLevel.LoadXml = n => Text("Hop/" + n + ".xml"); HopLevel.PixelSnap = 2.8125f; SquishSquad.Games.Squishdoku.SdArt.BarPx = 2.8125f;
        HopArt.HasStill = k => File.Exists(Res("Characters/still/" + k + ".png.bytes"));
        Fx.LikeWeb = false; Bones.Live = true; MapForest.LiveWalker = _ => true;
        var rng = new Random(11); Fx.Random = rng.NextDouble;
        VideoKit.Boot(Res);
        var lives = (System.Collections.ICollection)typeof(VideoKit).GetField("_live", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
        bool sort = game == "sort";
        var stage = new RigStage(game);
        for (int i = 0; i < 600 && !stage.Ready; i++) RigHost.Frame(16);
        if (!stage.Ready) { Console.WriteLine("the stage page never came up"); return 2; }
        var sortData = SortStuff(); var hopCast = HopCast(); SortHowTo.LoadProps = () => sortData.Props["fridge"];
        var profile = new Dictionary<string, object> { ["coins"] = 100.0, ["gems"] = 20.0, ["ownedIds"] = new List<object> { "1" } };
        if (lv > 1 && !sort)   // (Hop: the levels before it marked as won, not played)
        {
            var best = new Dictionary<string, object>(); for (int i = 1; i < lv; i++) best[i.ToString(CultureInfo.InvariantCulture)] = 3.0;
            profile["hop"] = new Dictionary<string, object> { ["seen"] = true, ["plays"] = (double)(lv - 1), ["wins"] = (double)(lv - 1), ["best"] = best, ["lv"] = (double)lv };
        }
        if (lv > 1 && sort) { profile["sort"] = new Dictionary<string, object> { ["seen"] = true }; Earn(profile, lv, sortData, rng); }
        string hubBg = Text("Stack/bg.xml"), sortBg = Text("Sort/bg.xml");

        var tk = new Ticker(0); Ticker.Default = tk;
        var def = sort ? (GameDef)new SortDef(profile) { Walker = "mittens" } : new HopDef(profile) { Walker = "mittens" };
        var screen = new GameScreen(def, 832, 384) { Season = "sunny" };
        SortLevel S = null; HopLevel L = null;
        screen.OpenLevel = (n, theme) =>
        {
            stage.Messages();
            if (sort)
            {
                S = new SortLevel(theme == "cupboard" ? "cupboard" : "fridge", n, 832, 384, sortData, profile) { Random = rng.NextDouble };
                stage.Size(S.StageW, S.StageH);
                S.Rig = (fn, a) => stage.Call(fn, a); S.OnExit = () => { S = null; stage.Call("cast", new List<object>(), ""); screen.LevelExited(); };
                S.Start(); S.Update();
            }
            else
            {
                stage.Size(832, 384);
                L = new HopLevel(832, 384, n, hopCast, profile, tk, false, null, (fn, a) => stage.Call(fn, a)) { OnExit = () => { L = null; stage.Call("cast", new List<object>(), ""); screen.LevelExited(); } };
                L.Update();
            }
        };
        screen.Start(); screen.Update();

        Gesture hand = null; double next = 1700; string seen = ""; int cards = 0, made = 0;
        void Down(float x, float y) { if (S != null) S.Down(x, y); else if (L != null) L.Down(x, y); else screen.Down(x, y); VideoKit.FingerDown(x, y, tk.Now); }
        void Move(float x, float y) { if (S != null) S.Move(x, y); else if (L != null) L.Move(x, y); else screen.Move(x, y); VideoKit.FingerMove(x, y); }
        void Up(float x, float y) { if (S != null) S.Up(x, y); else if (L != null) L.Up(x, y); else screen.Up(x, y); VideoKit.FingerUp(tk.Now); }
        void Tap(double x, double y) => hand = new Gesture { T0 = tk.Now, At = new[] { (0.0, (float)x, (float)y), (90.0, (float)x, (float)y) } };
        void Drag(double x0, double y0, double x1, double y1, double ms, double hold)
        {
            var at = new List<(double, float, float)> { (0, (float)x0, (float)y0) };
            for (double t = 0; t <= 1.0001; t += DT / ms) { double e = t * t * (3 - 2 * t); at.Add((60 + t * ms, (float)(x0 + (x1 - x0) * e), (float)(y0 + (y1 - y0) * e))); }
            at.Add((60 + ms + hold, (float)x1, (float)y1));
            hand = new Gesture { T0 = tk.Now, At = at.ToArray() };
        }
        // a card up: its button by its words, else its last (HOW TO PLAY's arrow to the next page)
        IEnumerable<CardButton> CardButtons()
        {
            if (S != null) return S.Cards.Where(c => c.Visible).SelectMany(c => c.Buttons).ToList();
            if (L != null) return L.AllCards.Where(c => c.Visible).SelectMany(c => c.Buttons).ToList();
            return screen.Cards.Where(c => c.Visible).SelectMany(c => c.Buttons).ToList();
        }
        bool Press(IEnumerable<CardButton> all, params string[] labels)
        {
            foreach (var want in labels) foreach (var b in all)
                    if (b.Enabled && (want == ">" ? b.Look == null : b.Look?.Label != null && b.Look.Label.StartsWith(want)))
                    { if (want == ">" && b != all.Last(q => q.Look == null)) continue; var p = b.Face.Transform.Apply(new Vec2(b.W / 2, b.H / 2)); Tap(p.X, p.Y); return true; }
            return false;
        }

        int mapLv = sort ? (int)SquishSquad.Games.Sort.Levels.Record(profile).Fridge.Lv : lv;
        int frames = (int)(seconds * 60);
        for (int f = 0; f < frames; f++)
        {
            tk.Tick(f * DT); double now = tk.Now;
            while (hand != null && now >= hand.T0 + hand.At[hand.I].t)
            {
                var (_, x, y) = hand.At[hand.I];
                if (hand.I == 0) Down(x, y); else if (hand.I == hand.At.Length - 1) Up(x, y); else Move(x, y);
                if (++hand.I == hand.At.Length) hand = null;
            }
            foreach (var m in stage.Messages())
            {
                var type = m["type"] as string; string tag = m.TryGetValue("tag", out var tg) ? tg as string : null; bool ok = m.TryGetValue("ok", out var o) && o is bool ob && ob;
                if (type == "error") Console.WriteLine("  stage: " + (m.TryGetValue("message", out var e) ? e : "?"));
                if (type == "ready") { S?.RigReady(); L?.RigReady(); }
                if (type == "cast") { S?.RigCast(tag, ok); L?.RigCast(tag, ok); }
            }
            screen.Update(); S?.Update(); L?.Update();
            var cardLayers = new List<IEnumerable<CardLayer>>();
            foreach (var c in screen.Cards) { c.Update(); cardLayers.Add(c.Layers().ToList()); }
            var gameCards = new List<IEnumerable<CardLayer>>();
            if (S != null) foreach (var c in S.Cards) { c.Update(); gameCards.Add(c.Layers().ToList()); }
            if (L != null) foreach (var c in L.AllCards) { c.Update(); gameCards.Add(c.Layers().ToList()); }

            string phase = S?.Phase ?? L?.Phase, st = $"{screen.View}{(screen.RulesOpen ? " + rules" : "")} {(S != null || L != null ? $"level {S?.Spec.Lv ?? L.Lv} {phase}" : "")}";
            var buttons = CardButtons();
            if (buttons.Any()) st += " [" + string.Join(" ", buttons.Select(b => b.Look?.Label ?? (b.Enabled ? "o" : "-"))) + "]";
            if (st != seen) { seen = st; Console.WriteLine($"  {now / 1000:0.0} s: {st}{(S != null ? $" mistakes {S.Mistakes}" : "")}"); }

            // ---- the bot
            if (hand == null && now >= next)
            {
                if (buttons.Any())
                {
                    // a card: read for a moment, then its button
                    if (cards == 0) { cards = 1; next = now + (phase == "won" ? 5200 : 2000); }
                    else if (Press(buttons, "NEXT", ">", "GOT IT", "START", "RETRY", "OK", "REPLAY")) { cards = buttons.Any(b => b.Look == null && b.Enabled) && phase == null ? 1 : 0; next = now + (cards == 1 ? 1900 : 900); }
                    else next = now + 300;
                }
                else if (screen.View == "hub") { var b = screen.HubView?.Buttons.FirstOrDefault(); if (b != null && screen.Sw.Opacity >= 1) { var r = b.Box; Tap(r.x + r.w / 2, r.y + r.h * .6); } next = now + 1200; cards = 0; made = 1; }
                else if (screen.View == "map")
                {
                    if (made == 1) { made = 2; next = now + 1500; }
                    else if (screen.Map != null) { var p = screen.Map.NodeCenter(mapLv); Tap(p.x, p.y); next = now + 1500; }
                }
                else if (S != null && S.Phase == "place")
                {
                    cards = 0;
                    var todo = Enumerable.Range(0, S.Board.Pieces.Count).Where(k => S.Board.Pieces[k].Home != null && !S.Play.Locked.Contains(k) && !S.Play.Gone.Contains(k)).ToList();
                    if (todo.Count > 0)
                    {
                        int k = todo[rng.Next(todo.Count)]; var at = S.Play.At[k]; int home = S.Board.Pieces[k].Home.Value;
                        var a = Spot(S, at); var b = Spot(S, SquishSquad.Games.Sort.Place.Slot(home));
                        Drag(SortLevel.AreaX + a.x, a.y, SortLevel.AreaX + b.x, b.y + S.Geo.S * 0.42, 620 + rng.Next(250), 90);
                        next = now + 1250 + rng.Next(600);
                    }
                }
                else if (L != null && L.Phase == "play" && L.RigsOn && !L.IntroUp && !L.GateUp)
                {
                    cards = 0;
                    var g = L.GetType().GetField("G", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(L);   // (the board as it stands, read only: the bot thinks from it)
                    T Of<T>(string n) => (T)g.GetType().GetField(n).GetValue(g);
                    if (!Of<bool>("Busy") && !Of<bool>("Over") && Of<List<Action>>("Queue").Count == 0)
                    {
                        var path = SquishSquad.Games.Hop.Engine.Search(L.Spec.Board, Of<HopState>("St"), new SearchOptions { Limit = 400000 }).Path;
                        if (path != null && path.Length > 0)
                        {
                            int d = path[0]; var q = BoardGeometry.StandOn(L.Board, L.HopperCell); var v = SquishSquad.Games.Hop.Engine.DIRS[d];
                            double x = q.X + L.LeftW, y = q.Y - q.S * 0.3, r = Math.Max(24, L.Board.T * 0.45) * 1.35;
                            Drag(x, y, x + v[0] * r, y + v[1] * r, 110, 20);
                            next = now + 480 + rng.Next(330);
                        }
                        else { Console.WriteLine($"  {now / 1000:0.0} s: no way on"); next = now + 2000; }
                    }
                }
            }

            // ---- the creatures a frame on
            bool paused = L?.Paused ?? false;
            var on = screen.Frame.List.Where(l => l.Creature != null).Select(l => l.Creature).Concat(cardLayers.Concat(gameCards).SelectMany(c => c).Where(l => l.Creature != null).Select(l => l.Creature)).ToList();
            VideoKit.Sync(on, now, DT);
            if (lives.Count == 0 && !paused) RigHost.Frame(DT);

            if (f % 2 != 0) continue;
            VideoKit.Begin(); _rn = 0; sb = new StringBuilder(FULL);
            VideoKit.Piece(sb, hubBg, null, null, 832, 384, 0, Affine.Identity, 1, null);
            foreach (var l in screen.Frame.List)
            {
                if (!l.Visible || l.Opacity <= 0) continue;
                if (l.Creature != null) VideoKit.Creature(sb, l.Creature, l.Transform, l.Opacity);
                else if (l.Door != null) Door(l.Door, l.Markup, l.W, l.H, l.Margin, l.Opacity);
                else VideoKit.Piece(sb, l.Markup, l.Picture, null, l.W, l.H, l.Margin, l.Transform, l.Opacity, l.Clip);
            }
            if ((S != null || L != null) && screen.SlotOpacity > 0)
            {
                Group(screen.SlotTransform, screen.SlotOpacity);
                if (S != null) DrawSort(S, stage, sortBg, gameCards); else DrawHop(L, stage, gameCards);
                EndGroup();
            }
            DrawCards(cardLayers);
            sb.Append(VideoKit.Finger(now)).Append("</svg>");
            File.WriteAllText(Path.Combine(dir, $"f{f / 2:00000}.svg"), sb.ToString());
        }
        Console.WriteLine($"{frames / 2} frames; record {JsonSerializer.Serialize(profile[game])}; missing pictures: {string.Join(", ", VideoKit.Missing)}");
        return 0;
    }

    // the levels before `to` really played by the bot, off camera: the player's record as they leave it
    static void Earn(IDictionary<string, object> profile, int to, SortData data, Random rng)
    {
        for (int n = 1; n < to; n++)
        {
            var tk = new Ticker(0); Ticker.Default = tk;
            var s = new SortLevel("fridge", n, 832, 384, data, profile) { Random = rng.NextDouble };
            s.Start(); s.Update();
            void Run(double ms) { for (double end = tk.Now + ms; tk.Now < end;) { tk.Tick(tk.Now + 16); s.Update(); foreach (var c in s.Cards) c.Update(); } }
            void Tap(double x, double y) { s.Down((float)x, (float)y); s.Up((float)x, (float)y); Run(350); }
            while (s.Phase != "won" && tk.Now < 90000)
            {
                Run(100);
                var ok = s.Cards.Where(c => c.Visible).SelectMany(c => c.Buttons).FirstOrDefault(b => b.Look?.Label != null && b.Look.Label.StartsWith("GOT IT"));
                if (ok != null) { Run(600); var q = ok.Face.Transform.Apply(new Vec2(ok.W / 2, ok.H / 2)); Tap(q.X, q.Y); continue; }
                if (s.Phase != "place") continue;
                int k = Enumerable.Range(0, s.Board.Pieces.Count).FirstOrDefault(i => s.Board.Pieces[i].Home != null && !s.Play.Locked.Contains(i) && !s.Play.Gone.Contains(i), -1);
                if (k < 0) continue;
                var a = Spot(s, s.Play.At[k]); var b = Spot(s, SquishSquad.Games.Sort.Place.Slot(s.Board.Pieces[k].Home.Value));
                Tap(SortLevel.AreaX + a.x, a.y); Tap(SortLevel.AreaX + b.x, b.y);
            }
            Console.WriteLine($"  (off camera: level {n} {s.Phase}, {s.Mistakes} mistakes, {tk.Now / 1000:0} s)");
            Run(3000);
        }
    }

    static (float x, float y) Spot(SortLevel s, SquishSquad.Games.Sort.Place at) => at.IsTray ? Geo.TrayCenter(s.TrayGeo, at.I) : s.Geo.IsDoor(at.I) ? Bin(s, at.I) : Geo.SlotCenter(s.Geo, at.I);
    static (float x, float y) Bin(SortLevel s, int i) { var b = s.Geo.Door(i); return ((b.X0 + b.X1) / 2, (b.Y0 + b.Y1) / 2); }

    static void DrawSort(SortLevel s, RigStage stage, string bg, List<IEnumerable<CardLayer>> cards)
    {
        VideoKit.Piece(sb, bg, null, null, 832, 384, 0, Affine.Identity, 1, null);
        foreach (var l in s.Layers)
        {
            if (l.RigsHere) { Rigs(stage, Affine.Translate(SortLevel.AreaX, 0)); continue; }
            if (!l.Visible || l.Opacity <= 0) continue;
            if (l.Door != null) Door(l.Door, l.Markup, l.W, l.H, l.Margin, l.Opacity);
            else if (l.Picture != null) Contain(l.Picture, l.W, l.H, l.Transform, l.Opacity);
            else VideoKit.Piece(sb, l.Markup, null, null, l.W, l.H, l.Margin, l.Transform, l.Opacity, null);
        }
        DrawCards(cards);
    }

    static void DrawHop(HopLevel h, RigStage stage, List<IEnumerable<CardLayer>> cards)
    {
        bool rigs = false, carded = false;
        foreach (var l in h.Layers.Select((l, i) => (l, i)).OrderBy(p => p.l.Order).ThenBy(p => p.i).Select(p => p.l))
        {
            if (!rigs && l.Order >= h.RigOrder) { rigs = true; if (h.RigsShown) Rigs(stage, Affine.Identity); }
            if (!carded && l.Order >= HopLevel.CardOrder) { carded = true; DrawCards(cards); }
            if (!l.Visible || l.Opacity <= 0) continue;
            if (l.Grid != null)
            {
                int n = l.GridN, last = (n + 1) * (n + 1) - 1;
                Vec2 At(int i) => new Vec2(l.Grid[i * 2], l.Grid[i * 2 + 1]);
                Plane($"<image href=\"{VideoKit.Pic(l.Picture)}\" width=\"100\" height=\"100\" preserveAspectRatio=\"none\"/>", 0, 0, 100, 100,
                    (u, v) => At(u < 50 ? (v < 50 ? 0 : last - n) : v < 50 ? n : last), l.Opacity);
            }
            else if (l.TileW > 0)
            {
                string id = "tl" + _rn++;
                sb.Append($"<pattern id=\"{id}\" width=\"{F(l.TileW)}\" height=\"{F(l.TileH)}\" patternUnits=\"userSpaceOnUse\"><image href=\"{VideoKit.Pic(l.Picture)}\" width=\"{F(l.TileW)}\" height=\"{F(l.TileH)}\" preserveAspectRatio=\"none\"/></pattern><g transform=\"{VideoKit.M(l.Transform)}\" opacity=\"{F(l.Opacity)}\"><rect width=\"{F(l.W)}\" height=\"{F(l.H)}\" fill=\"url(#{id})\"/></g>");
            }
            else if (l.Clip != null)
            {
                // (its clip is in its own dp)
                sb.Append($"<g transform=\"{VideoKit.M(l.Transform)}\" opacity=\"{F(l.Opacity)}\">");
                VideoKit.Piece(sb, l.Markup, l.Picture, null, l.W, l.H, l.Margin, Affine.Identity, 1, l.Clip);
                sb.Append("</g>");
            }
            else VideoKit.Piece(sb, l.Markup, l.Picture, null, l.W, l.H, l.Margin, l.Transform, l.Opacity, null);
        }
        if (!rigs && h.RigsShown) Rigs(stage, Affine.Identity);
        if (!carded) DrawCards(cards);
    }
}
