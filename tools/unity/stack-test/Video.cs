// dotnet run -c Release --project tools/unity/stack-test -- video <dir> <seconds> [level]
// Squish Stack as the menu opens it, a new player's: the hub (HOW TO PLAY up by itself), REGULAR, the forest map, its
// level tapped, then a bot playing by StackGame's own pick up and drop, the cards' buttons pressed; the screens put
// together as Games/Shared/GameScreenHost.cs does it. 30 frames a second, f00000.svg ... (tools/unity/videos/render.mjs).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using SquishSquad.Anim;
using SquishSquad.Games.Shared;
using SquishSquad.Games.Stack;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;
using UnityEngine;

static class VideoTest
{
    // a card's live creature, drawn among the pieces by its order
    sealed class Rig : CardPieces.ILive
    {
        public static readonly List<Rig> All = new List<Rig>();
        public CardCreature C; public Affine At; public float Opacity; public int Order;
        public void Sync(Affine t, float o, int order) { At = t; Opacity = o; Order = order; }
        public void Destroy() => All.Remove(this);
    }

    const BindingFlags Any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
    static T Get<T>(object o, string f) => (T)o.GetType().GetField(f, Any).GetValue(o);
    static object Call(object o, string m, params object[] a) => o.GetType().GetMethod(m, Any).Invoke(o, a);

    public static int Run(string dir, double seconds, int lv, Func<string, string> res)
    {
        Directory.CreateDirectory(dir);
        Fx.LikeWeb = false;
        var rng = new System.Random(7); Fx.Random = rng.NextDouble;
        Card.LoadXml = n => File.ReadAllText(res("Cards/" + n + ".xml"));
        Resources.Loader = (p, t) =>
        {
            if (t == typeof(TextAsset))
            {
                if (p.EndsWith(".jpg")) return File.Exists(res(p + ".bytes")) ? new TextAsset { name = p, bytes = File.ReadAllBytes(res(p + ".bytes")) } : null;
                foreach (var ext in new[] { ".xml", ".json", ".txt" }) if (File.Exists(res(p + ext))) return new TextAsset { name = p, text = File.ReadAllText(res(p + ext)) };
                return null;
            }
            return (t == typeof(Texture2D) || t == typeof(Texture)) && File.Exists(res(p + ".png")) ? new Texture2D { name = p } : null;
        };
        HubsData.LoadXml = n => File.ReadAllText(res(n + ".xml"));
        HubsData.Current = JsonSerializer.Deserialize<HubsData>(File.ReadAllText(res("Hubs/hubs.json")), new JsonSerializerOptions { IncludeFields = true });
        VideoKit.Boot(res);
        MapForest.LiveWalker = _ => true;
        Bones.Live = true;
        CardPieces.CanLive = _ => true;
        CardPieces.MakeLive = (_, c) => { var r = new Rig { C = c }; Rig.All.Add(r); return r; };
        StackGame.InGames = HubsData.InGames = InGame.Key;   // (only the creatures in the game, as RosterConfig has it in the app)
        StackGame.Profile = new Dictionary<string, object>
        {
            ["coins"] = 100.0, ["gems"] = 20.0, ["ownedIds"] = new List<object> { "1" },
            ["stack"] = new Dictionary<string, object> { ["lv"] = (double)lv },
        };
        var tk = new Ticker(0); Ticker.Default = tk;
        var root = new GameObject("root").transform;
        var cards = new CardPieces(root, 20000);   // (reads the cut-outs' proportions the walker needs)
        StackGame g = null;
        var screen = new GameScreen(new StackDef(StackGame.Profile) { Walker = "mittens" }, 832, 384) { Season = "sunny" };
        screen.OpenLevel = (n, _) =>
        {
            g = StackGame.Create(root, n, 2340, 1080);
            g.OnExit = () => { UnityEngine.Object.Destroy(g.gameObject); g = null; screen.LevelExited(); };
            g.Init(tk.Now);
            Ticker.Default = tk;
        };
        screen.Start(); screen.Update();

        string page = File.ReadAllText(res("Stack/bg.xml"));
        double next = 2300; Action up = null; double upAt = -1; string seen = ""; bool ruled = false, card = false; int written = 0, moves = 0, wins = 0, frames = (int)(seconds * 60);
        (int from, int to)? half = null;
        void Tap(double x, double y, double now, Action down, Action lift) { VideoKit.FingerDown(x, y, now); down?.Invoke(); up = lift; upAt = now + 80; }
        bool Button(IEnumerable<Card> on, double now, params string[] labels)
        {
            foreach (var want in labels) foreach (var c in on) if (c.Visible) foreach (var b in c.Buttons) if (b.Look?.Label != null && b.Look.Label.StartsWith(want))
            {
                var p = b.Face.Transform.Apply(new Vec2(b.W / 2, b.H / 2)); float x = (float)p.X, y = (float)p.Y;
                Tap(x, y, now, () => c.Down(x, y), () => c.Up(x, y));
                return true;
            }
            return false;
        }
        void ScreenTap(double x, double y, double now) => Tap(x, y, now, () => screen.Down((float)x, (float)y), () => screen.Up((float)x, (float)y));

        for (int f = 0; f < frames; f++)
        {
            double now = f * 1000.0 / 60;
            Ticker.Default = tk; tk.Tick(now);
            if (up != null && now >= upAt) { var u = up; up = null; if (g != null) Ticker.Default = Get<Ticker>(g, "_anim"); u(); Ticker.Default = tk; VideoKit.FingerUp(now); }
            screen.Update();
            cards.Sync(screen.Cards);
            if (g != null) { g.Advance(now); Ticker.Default = tk; }
            string phase = g == null ? "" : Get<string>(g, "_phase");
            string st = screen.View + "/" + phase + "/" + (g == null ? 0 : Get<int>(g, "_lv"));
            if (st != seen) { seen = st; Console.WriteLine($"  {now / 1000:0.0} s: {st}"); if (screen.View == "map" || phase == "play") next = now + (g == null ? 2300 : 900); if (phase == "won") wins++; card = false; }
            if (screen.RulesOpen && !ruled) { ruled = true; next = now + 3300; }

            if (up == null && now >= next)
            {
                if (screen.RulesOpen) { Button(screen.Cards, now, "GOT IT"); next = now + 1300; }
                else if (screen.View == "hub") { var b = screen.HubView.Buttons.First(); for (double y = 60; y < 384; y += 4) if (b.Hit(210, (float)y)) { ScreenTap(210, y + 120, now); break; } next = now + 1500; }
                else if (screen.View == "map") { var p = screen.Map.NodeCenter((int)Levels.Record(StackGame.Profile).Lv); ScreenTap(p.x, p.y, now); next = now + 1500; }
                else if (g != null)
                {
                    Ticker.Default = Get<Ticker>(g, "_anim");
                    var on = Get<List<(Card card, int rank)>>(g, "_cards").Select(c => c.card).Where(c => c.Visible).ToList();
                    if (on.Count > 0)
                    {
                        if (!card) { card = true; next = now + (phase == "won" ? 6000 : 2200); }
                        else if (Button(on, now, "NEXT", "GOT IT", "RETRY")) { card = false; next = now + 700; }
                    }
                    else if (phase == "play")
                    {
                        // a move by its two taps: the stack's top one lifted, then where it goes
                        var geo = Get<object>(g, "_g");
                        double X(int p) => (float)Call(g, "Cx", p) + StackArt.SideW;
                        double y = Get<float>(g, "_areaY") + Get<float>(geo, "Surface") - 34;
                        if (half is { } h) { half = null; moves++; Tap(X(h.to), y, now, () => Call(g, "Drop", h.to, false), () => { }); next = now + 900 + rng.Next(500); }
                        else
                        {
                            var pos = Get<int[]>(g, "_pos");
                            var m = Engine.BestMove(Get<Puzzle>(g, "_puzzle").Sol, pos);
                            if (m != null) { half = (m[1], m[2]); Tap(X(m[1]), y, now, () => Call(g, "PickUp", m[0], m[1]), () => { }); next = now + 480 + rng.Next(250); }
                        }
                    }
                    Ticker.Default = tk;
                }
            }

            VideoKit.Sync(screen.Frame.List.Where(l => l.Creature != null).Select(l => l.Creature).Concat(Rig.All.Select(r => r.C)), now, 1000.0 / 60);
            if (f % 2 != 0) continue;
            var sb = VideoKit.Begin();
            VideoKit.Piece(sb, page, null, null, 832, 384, 0, Affine.Identity, 1, null);
            // what the host sorts: the views' layers (over a level: its bones), the level's pieces in its slot, the cards
            var draw = new List<(double order, long seq, Action go)>();
            int o = screen.View == "game" ? 9000 : 10;
            foreach (var l in screen.Frame.List)
            {
                o++;
                if (!l.Visible || l.Opacity <= 0) continue;
                draw.Add((o, 0, () =>
                {
                    if (l.Creature != null) VideoKit.Creature(sb, l.Creature, l.Transform, l.Opacity);
                    else VideoKit.Piece(sb, l.Markup, l.Picture, null, l.W, l.H, l.Margin, l.Transform, l.Opacity, l.Clip, l.Picture != null && !l.Picture.EndsWith(".jpg"));
                }));
            }
            bool InLevel(UiPiece p) { for (var t = p.gameObject.transform; t != null; t = t.parent) if (g != null && t == g.gameObject.transform) return true; return false; }
            foreach (var p in UiPiece.All)
            {
                if (p.Destroyed || !p.Visible || p.Opacity <= 0 || (p.Markup == null && p.Picture == null)) continue;
                bool level = InLevel(p);
                var at = level ? screen.SlotTransform * p.Transform : p.Transform; double op = p.Opacity * (level ? screen.SlotOpacity : 1);
                draw.Add((p.Order, p.Seq, () => VideoKit.Piece(sb, p.Sweep?.Now(p.W, p.H) ?? p.Markup, p.Picture, null, p.W, p.H, p.Margin, at, op, null)));
            }
            foreach (var r in Rig.All) draw.Add((r.Order, long.MaxValue, () => VideoKit.Creature(sb, r.C, r.At, r.Opacity)));
            foreach (var d in draw.OrderBy(d => d.order).ThenBy(d => d.seq)) d.go();
            UiPiece.All.RemoveAll(p => p.Destroyed);
            File.WriteAllText(Path.Combine(dir, $"f{written++:00000}.svg"), sb.Append(VideoKit.Finger(now)).Append("</svg>").ToString());
        }
        Console.WriteLine($"{written} frames; {moves} moves, {wins} levels won, level now {Levels.Record(StackGame.Profile).Lv}, coins {StackGame.Profile["coins"]}; missing pictures: {string.Join(", ", VideoKit.Missing)}");
        return 0;
    }
}
