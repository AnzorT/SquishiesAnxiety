// dotnet run -c Release --project tools/unity/squishdoku-test -- video <dir> <seconds> [level]
// Squishdoku as the menu opens it, a new player's: the hub, REGULAR, the level map, its level tapped, then a bot solving
// boards by touch, the cards' buttons pressed; 30 frames a second, f00000.svg ... (tools/unity/videos/render.mjs).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SquishSquad.Anim;
using SquishSquad.Games.Shared;
using SquishSquad.Games.Squishdoku;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

static class VideoTest
{
    public static int Run(string dir, double seconds, int lv)
    {
        Directory.CreateDirectory(dir);
        Fx.LikeWeb = false;
        var rng = new Random(11); Fx.Random = SdLevel.Random = rng.NextDouble;
        VideoKit.Boot(Program.Res);
        MapForest.LiveWalker = _ => true;
        Bones.Live = true;
        HubsData.LoadXml = p => File.Exists(Program.Res(p + ".xml")) ? File.ReadAllText(Program.Res(p + ".xml")) : null;
        HubsData.Current = JsonSerializer.Deserialize<HubsData>(File.ReadAllText(Program.Res("Hubs/hubs.json")), new JsonSerializerOptions { IncludeFields = true });
        HubsData.InGames = InGame.Key;   // (only the creatures in the game, as RosterConfig has it in the app)
        SdLevel.Profile = new Dictionary<string, object> { ["coins"] = 100.0, ["gems"] = 20.0, ["ownedIds"] = new List<object> { "1" }, ["sdk"] = new Dictionary<string, object> { ["lv"] = (double)lv } };
        var cast = PlayTest.Art().Where(c => InGame.Key(c.Key)).OrderBy(c => c.Key == "mittens" ? 0 : 1).ToArray(); cast[0].Mine = true;
        var tk = new Ticker(0);
        SdScreen.PxPerDp = 2.8125f;
        var s = new SdScreen(832, 384, cast, cast[0], n => File.ReadAllText(Program.Res("Squishdoku/" + n + ".xml")), ScreenTest.HeadOf, tk) { Save = false, Walker = "mittens", AdReady = () => false };
        int n = 0, frames = (int)(seconds * 60); double next = 2300, upAt = -1; float ux = 0, uy = 0; string seen = "";
        var todo = new List<int>(); int cards = 0; bool ruled = false; SdLevel on = null; int lvOn = -1; var log = new List<string>();
        void Tap(float x, float y, double hold = 80) { s.Down(x, y); VideoKit.FingerDown(x, y, tk.Now); ux = x; uy = y; upAt = tk.Now + hold; }
        bool Button(params string[] labels)
        {
            var all = new List<CardButton>(s.RulesButtons());
            if (s.Level != null) foreach (var c in s.Level.Cards) if (c.Visible) all.AddRange(c.Buttons);
            foreach (var want in labels) foreach (var b in all) if (b.Look?.Label != null && b.Look.Label.StartsWith(want))
            { var p = b.Face.Transform.Apply(new Vec2(b.W / 2, b.H / 2)); Tap((float)p.X, (float)p.Y); return true; }
            return false;
        }
        for (int f = 0; f < frames; f++)
        {
            tk.Tick(f * 1000.0 / 60);
            double now = tk.Now;
            if (upAt >= 0 && now >= upAt) { s.Up(ux, uy); VideoKit.FingerUp(now); upAt = -1; }
            var layers = s.Layers();
            string st = s.View + "/" + s.Level?.Phase + "/" + s.Level?.Lv;
            if (st != seen) { seen = st; Console.WriteLine($"  {now / 1000:0.0} s: {st}"); if (s.View == "map") next = now + 2300; }
            if (s.RulesOpen && !ruled) { ruled = true; next = now + 3300; }   // (HOW TO PLAY, by itself the first time)
            if (upAt < 0 && now >= next && s.Ready)
            {
                if (s.RulesOpen) { Button("GOT IT"); next = now + 1300; }
                else if (s.View == "hub") { var r = s.Hub.Regular; Tap(r.x + r.w / 2, r.y + r.h * .6f); next = now + 1500; }
                else if (s.View == "map") { var p = s.Map.NodeCenter((int)Levels.Record(SdLevel.Profile).Lv); Tap(p.x, p.y); next = now + 1500; }
                else if (s.Level != null)
                {
                    var L = s.Level;
                    if (L.Phase == "result" || L.NewsUp || L.Phase == "nohearts" || L.Phase == "timeup")
                    {
                        // a card up: read for a moment, then its button
                        if (cards == 0) { cards = 1; next = now + (L.Phase == "result" ? 6300 : 2200); }
                        else if (Button("NEXT", "GOT IT", "RETRY")) { cards = 0; next = now + 700; }
                    }
                    else if (L.Phase == "play")
                    {
                        cards = 0; int N = L.Spec.N;
                        if (on != L || lvOn != L.Lv) { on = L; lvOn = L.Lv; todo = Enumerable.Range(0, N).OrderBy(_ => rng.Next()).ToList(); next = now + 900; }
                        else
                        {
                            todo.RemoveAll(r => L.IsPlaced(r * N + L.Spec.Puzzle.Solution[r]));
                            if (todo.Count > 0)
                            {
                                int r = todo[0]; var q = L.BoardGeo.Project(L.Spec.Puzzle.Solution[r] + .5, r + .5);
                                Tap((float)(L.AreaX + q.X), (float)q.Y); next = now + 850 + rng.Next(750);
                            }
                        }
                    }
                }
            }
            VideoKit.Sync(layers.Where(l => l.Creature != null).Select(l => l.Creature), now, 1000.0 / 60);
            if (f % 2 != 0) continue;
            var sb = VideoKit.Begin();
            foreach (var l in layers)
            {
                if (!l.Visible || l.Opacity <= 0) continue;
                if (l.Creature != null) { VideoKit.Creature(sb, l.Creature, l.Transform, l.Opacity); continue; }
                VideoKit.Piece(sb, l.Sweep?.Now(l.W, l.H) ?? l.Markup, l.Picture, l.Solid, l.W, l.H, l.Margin, l.Transform, l.Opacity, l.Clip);
            }
            File.WriteAllText(Path.Combine(dir, $"f{n++:00000}.svg"), sb.Append(VideoKit.Finger(now)).Append("</svg>").ToString());
        }
        Console.WriteLine($"{n} frames; level now {Levels.Record(SdLevel.Profile).Lv}; missing pictures: {string.Join(", ", VideoKit.Missing)}");
        return 0;
    }
}
