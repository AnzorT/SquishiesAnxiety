// The level road's cards for what opens at each level (unity/Assets/Scripts/Screens/Common/Unlocks.cs), drawn in the
// Level Pass's own card look (its .sq-it: the panel, the orange tag, the framed picture, the lettering, the line) from the
// app's pictures, and the road's `rows` checked against the table.
//   dotnet .../LevelUpTest.dll cards       draws Resources/LevelPass/card/<key>.png.bytes and writes levelpass.json's
//                                          rows and cards (run it after tools/unity/export-pages.mjs, which cuts the page's own)
//   dotnet .../LevelUpTest.dll check       every level's row says what the table opens there, every card has its picture
//   dotnet .../LevelUpTest.dll parklock <out.png>   a locked Game Park card for each level, as the park draws it
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using SquishSquad.Menu;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Vector;

static partial class Program
{
    sealed class NewCard { public string Key, Tag, Name, Line; public string[] Pics; public Action<UiSvg, float, float, float, float> Art; }
    const double CardK = 540 / 196.3;   // the cards' px a page unit (the exporter's)

    static string ParkPic(string id) => "Park/cards/" + id;
    static string YardPic(string id) => "Yard/page/posters/" + id + ".png";
    static string ClubPic(string id) => "Posters/club-" + id + ".png";

    static readonly NewCard[] NewCards =
    {
        new NewCard { Key = "park-3", Tag = "3 NEW GAMES", Name = "Game Park", Line = "Squish Sort, Squish Stack and Hug It Out", Pics = new[] { ParkPic("sort"), ParkPic("stack"), ParkPic("hug") } },
        new NewCard { Key = "spin", Tag = "EVERY DAY", Name = "Daily Spin", Line = "A free spin a day, and free Rare chests for a video", Art = Wheel },
        new NewCard { Key = "park-squishdoku", Tag = "NEW GAME", Name = "Squishdoku", Line = "A new game in the Game Park", Pics = new[] { ParkPic("squishdoku") } },
        new NewCard { Key = "gifts", Tag = "SHOP", Name = "Daily Gifts", Line = "A gift every day, and a gem jar that fills as you play", Art = Gems },
        new NewCard { Key = "daily", Tag = "EVERY DAY", Name = "Daily Challenges", Line = "Six a day, and a chest when they're all done", Art = DailyArt },
        new NewCard { Key = "squad", Tag = "HOUSE", Name = "Full House", Line = "Gather up to 30 friends, and the house gets its next look", Art = TierPic },
        new NewCard { Key = "park-hop", Tag = "NEW GAME", Name = "Squish Hop", Line = "A new game in the Game Park", Pics = new[] { ParkPic("hop") } },
        new NewCard { Key = "park-guess", Tag = "NEW GAME", Name = "Who's Squished?", Line = "A new game in the Game Park", Pics = new[] { ParkPic("guess") } },
        new NewCard { Key = "blitz", Tag = "NEW MODE", Name = "Blitz Mode", Line = "Race the clock in Squishdoku, Sort, Stack and Hop", Pics = new[] { "Stack/mode-blitz" } },
        new NewCard { Key = "park-seesaw", Tag = "NEW GAME", Name = "Seesaw Snooze", Line = "A new game in the Game Park", Pics = new[] { ParkPic("seesaw") } },
        new NewCard { Key = "yard-11", Tag = "YARD GAMES", Name = "2 Yard Games", Line = "Hopscotch and Bounce Up: buy their toys in the Backyard", Pics = new[] { YardPic("hop"), YardPic("tramp") } },
        new NewCard { Key = "park-lift", Tag = "NEW GAME", Name = "Squish Elevator", Line = "A new game in the Game Park", Pics = new[] { ParkPic("lift") } },
        new NewCard { Key = "yard-13", Tag = "YARD GAMES", Name = "2 Yard Games", Line = "Cornhole and Slide & Splash: buy their toys in the Backyard", Pics = new[] { YardPic("corn"), YardPic("slide") } },
        new NewCard { Key = "park-squeeze", Tag = "NEW GAME", Name = "Squeeze Through", Line = "A new game in the Game Park", Pics = new[] { ParkPic("squeeze") } },
        new NewCard { Key = "yard-16", Tag = "YARD GAMES", Name = "2 Yard Games", Line = "Bounce Dunk and Hoop Climb: buy the hoop in the Backyard", Pics = new[] { YardPic("dunk"), YardPic("climb") } },
        new NewCard { Key = "yard-17", Tag = "YARD GAME", Name = "Ping-Pong", Line = "Buy its table in the Backyard to play", Pics = new[] { YardPic("pong") } },
        new NewCard { Key = "yard-23", Tag = "YARD GAMES", Name = "2 Yard Games", Line = "Penalty Kick and Hoop Shot: buy their toys in the Backyard", Pics = new[] { YardPic("soccer"), YardPic("hoop") } },
        new NewCard { Key = "club-30", Tag = "CLUB GAMES", Name = "2 Club Games", Line = "Air Hockey and Dance Machine: buy them in the Dance Club", Pics = new[] { ClubPic("hockey"), ClubPic("machine") } },
        new NewCard { Key = "club-31", Tag = "CLUB GAME", Name = "Drop the Beat", Line = "Buy DJ decks in the Dance Club to play", Pics = new[] { ClubPic("beat") } },
    };

    /// <summary>What each level's row shows, in order (the page's own room and house-look cards, and the ones above).</summary>
    static readonly Dictionary<int, string[]> RoadRows = new Dictionary<int, string[]>
    {
        [2] = new[] { "room-cribfluf", "park-3", "spin" }, [3] = new[] { "room-kitchen" }, [4] = new[] { "park-squishdoku", "gifts" },
        [5] = new[] { "room-bathroom", "daily", "squad" }, [6] = new[] { "park-hop" }, [7] = new[] { "room-bedroom" }, [8] = new[] { "park-guess" },
        [9] = new[] { "blitz" }, [10] = new[] { "park-seesaw" }, [11] = new[] { "room-backyard", "yard-11" }, [12] = new[] { "park-lift" },
        [13] = new[] { "yard-13" }, [14] = new[] { "park-squeeze" }, [15] = new[] { "tier-2" }, [16] = new[] { "yard-16" }, [17] = new[] { "yard-17" },
        [20] = new[] { "room-movie" }, [23] = new[] { "yard-23" }, [25] = new[] { "tier-3" }, [30] = new[] { "room-dance", "club-30" }, [31] = new[] { "club-31" },
    };

    static string LevelPassJson => Res("LevelPass/levelpass.json");

    static int Cards()
    {
        var root = JsonNode.Parse(File.ReadAllText(LevelPassJson)).AsObject();
        var cards = root["cards"].AsArray();
        // (the page's cards cut for a row of three serve every row: the page scales a card to its place)
        foreach (var key in new[] { "room-beach", "yard-w3", "tier-1" }) { var c = cards.FirstOrDefault(x => (string)x["key"] == key); if (c != null) cards.Remove(c); }
        foreach (var old in cards.Where(x => NewCards.Any(n => n.Key == (string)x["key"])).ToList()) cards.Remove(old);
        foreach (var n in NewCards)
        {
            File.WriteAllBytes(Res("LevelPass/card/" + n.Key + ".png.bytes"), PngBytes(CardSvg(n), 540, 497));
            cards.Add(JsonNode.Parse($"{{\"key\":\"{n.Key}\",\"count\":1,\"res\":\"card/{n.Key}\",\"at\":[-0.0229,-26.3741],\"size\":[540,497],\"box\":[413.75,197,196,171]}}"));
        }
        foreach (var r in root["rows"].AsArray())
        {
            int lv = (int)r["L"];
            r["unlocks"] = new JsonArray((RoadRows.TryGetValue(lv, out var u) ? u : new string[0]).Select(k => (JsonNode)k).ToArray());
        }
        File.WriteAllText(LevelPassJson, root.ToJsonString(new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
        Console.WriteLine(NewCards.Length + " cards drawn, the rows written");
        return Check();
    }

    static byte[] PngBytes(string svg, int w, int h)
    {
        var tmp = Path.GetTempFileName();
        ReferenceRaster.LoadImage = LoadImage;
        var b0 = ReferenceRaster.Render(SvgScene.Compile(SvgMarkup.Parse(svg), w, h, Affine.Identity, href => { var i = LoadImage(href); return i.Item3 == null ? ((int, int)?)null : (i.Item1, i.Item2); }), w, h, 2);
        // (seen through: straight alpha, its four samples a pixel averaged)
        var px = new byte[w * h * 4];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float r = 0, g = 0, bl = 0, a = 0;
                foreach (int i in new[] { (y * 2 * b0.W + x * 2) * 4, (y * 2 * b0.W + x * 2 + 1) * 4, ((y * 2 + 1) * b0.W + x * 2) * 4, ((y * 2 + 1) * b0.W + x * 2 + 1) * 4 }) { r += b0.P[i]; g += b0.P[i + 1]; bl += b0.P[i + 2]; a += b0.P[i + 3]; }
                int j = (y * w + x) * 4; byte V(float v) => (byte)Math.Round(Math.Min(1, a <= 0 ? 0 : v / a) * 255);
                px[j] = V(r); px[j + 1] = V(g); px[j + 2] = V(bl); px[j + 3] = (byte)Math.Round(Math.Min(1, a / 4) * 255);
            }
        Png.Write(tmp, w, h, px);
        var b = File.ReadAllBytes(tmp); File.Delete(tmp); return b;
    }

    // ---- a card (.sq-it: 196 x 171 pu, its tag 8 up over its top edge), drawn at the cards' px --------------------------
    static string CardSvg(NewCard n)
    {
        const float W = 540, H = 497; float k = (float)CardK, top = 26.4f;
        var s = new UiSvg(W, H);
        s.Box(1, top, W - 2, H - top - 2, new BoxStyle { Background = "rgba(255,247,226,0.24)", Radius = 16 * k, BorderWidth = 2 * k, BorderColor = "rgba(255,244,224,0.5)" });
        // the picture: framed (4:3, 86 pu tall), a soft glow behind what isn't a picture
        float ph = 86 * k, pw = ph * 4 / 3, px = (W - pw) / 2, py = top + 12 * k;
        if (n.Pics != null || n.Art == TierPic)
        {
            s.Box(px - 2.5f * k, py - 2.5f * k, pw + 5 * k, ph + 8 * k, new BoxStyle { Background = "#6b4426", Radius = 14.5f * k });
            if (n.Pics != null)
            {
                var clip = s.NewId("pc");
                s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(px, py, pw, ph, new[] { 12 * k, 12 * k, 12 * k, 12 * k })}\"/></clipPath>");
                s.Open($"clip-path=\"url(#{clip})\"");
                int c = n.Pics.Length; float gap = c > 1 ? 2.5f * k : 0, each = (pw - gap * (c - 1)) / c;
                if (c > 1) s.Box(px, py, pw, ph, new BoxStyle { Background = "#6b4426" });
                for (int i = 0; i < c; i++) Window(s, n.Pics[i], px + i * (each + gap), py, each, ph, c > 1);
                s.Close();
            }
            else n.Art(s, px, py, pw, ph);
        }
        else
        {
            var g = s.NewId("halo");
            s.Def($"<radialGradient id=\"{g}\"><stop offset=\"0\" stop-color=\"#fff6d6\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#fff6d6\" stop-opacity=\"0\"/></radialGradient>");
            s.Raw($"<ellipse cx=\"{UiSvg.F(W / 2)}\" cy=\"{UiSvg.F(py + ph / 2)}\" rx=\"{UiSvg.F(60 * k)}\" ry=\"{UiSvg.F(50 * k)}\" fill=\"url(#{g})\"/>");
            n.Art(s, px, py, pw, ph);
        }
        // the name's lettering, the line under it
        float size = 15 * k; var (lw, lh) = Kit.LetteringSize(n.Name, size);
        while (lw > W - 24 * k) { size -= 1; (lw, lh) = Kit.LetteringSize(n.Name, size); }
        float cy = py + ph + 15 * k;
        Kit.Lettering(s, n.Name, "white", size, (W - lw) / 2, cy - lh / 2);
        var ds = new TextStyle { Font = "Nunito_700Bold", Size = 11 * k, Color = "#fff6e2", LineHeight = 11 * 1.25f * k, LetterSpacing = 0.3f * k, Shadows = new[] { new Shadow("#6b4426", 0, k, 0) } };
        var lines = Wrap(n.Line, ds, W - 2 * 12 * k);
        for (int i = 0; i < lines.Count; i++) s.Text(lines[i], 0, cy + 13.5f * k + i * 11 * 1.25f * k, ds, W, 0.5f);
        // the tag
        var ts = new TextStyle { Font = "Nunito_900Black", Size = 8.5f * k, Color = "#ffffff", LetterSpacing = 0.8f * k };
        float tw = UiSvg.BoxWidth(n.Tag, ts) + 16 * k, th = UiSvg.LineBox(ts) + 2 * k, tx = (W - tw) / 2, ty = top - 8 * k;
        s.Box(tx - 1.5f * k, ty - 1.5f * k, tw + 3 * k, th + 3 * k, new BoxStyle { Background = "#6b4426", Radius = 999 });
        s.Box(tx, ty, tw, th, new BoxStyle { Background = "#ff8a3d", Radius = 999 });
        s.Text(n.Tag, 0.4f * k, ty + k, ts, W, 0.5f);
        return s.Markup;
    }

    static List<string> Wrap(string text, TextStyle st, float w)
    {
        var l = new List<string>(); string cur = "";
        foreach (var word in text.Split(' '))
        {
            var t = cur.Length == 0 ? word : cur + " " + word;
            if (cur.Length > 0 && UiSvg.BoxWidth(t, st) > w) { l.Add(cur); cur = word; } else cur = t;
        }
        if (cur.Length > 0) l.Add(cur);
        return l;
    }

    // a game's card or poster picture (1508 x 946, its window at 120, 82, 1267 x 714), its window's middle filling the box
    static void Window(UiSvg s, string href, float x, float y, float w, float h, bool part)
    {
        var (iw, ih, _) = LoadImage(href);
        if (iw == 0) throw new Exception("no picture " + href);
        float wx = 124, wy = 86, ww = 1259, wh = 706;
        if (iw != 1508) { wx = 0; wy = 0; ww = iw; wh = ih; }
        // (one of several: without the part its own title is on, a slice can't show it whole)
        else if (part) { wh -= 170; if (!href.EndsWith("club-hockey.png")) wy += 170; }
        float sc = Math.Max(w / ww, h / wh), cx = wx + ww / 2, cy = wy + wh / 2;
        var clip = s.NewId("w");
        s.Def($"<clipPath id=\"{clip}\"><rect x=\"{UiSvg.F(x)}\" y=\"{UiSvg.F(y)}\" width=\"{UiSvg.F(w)}\" height=\"{UiSvg.F(h)}\"/></clipPath>");
        s.Open($"clip-path=\"url(#{clip})\"");
        s.Raw($"<image href=\"{href}\" x=\"{UiSvg.F(x + w / 2 - cx * sc)}\" y=\"{UiSvg.F(y + h / 2 - cy * sc)}\" width=\"{UiSvg.F(iw * sc)}\" height=\"{UiSvg.F(ih * sc)}\" preserveAspectRatio=\"none\"/>");
        s.Close();
    }

    // the house's first look: the page's own card's picture (kept next to this file)
    static void TierPic(UiSvg s, float x, float y, float w, float h)
    {
        var clip = s.NewId("t");
        s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(x, y, w, h, new[] { 33f, 33, 33, 33 })}\"/></clipPath>");
        s.Open($"clip-path=\"url(#{clip})\"");
        s.Raw("<image href=\"../../../tools/unity/levelup-test/tier-1\" x=\"0\" y=\"0\" width=\"540\" height=\"497\" preserveAspectRatio=\"none\"/>");
        s.Close();
    }

    static void Gems(UiSvg s, float x, float y, float w, float h)
    {
        var (iw, ih, _) = LoadImage("Shop/img/gem-3"); float sc = Math.Min(w / iw, h / ih) * 1.05f;
        s.Raw($"<image href=\"Shop/img/gem-3\" x=\"{UiSvg.F(x + w / 2 - iw * sc / 2)}\" y=\"{UiSvg.F(y + h / 2 - ih * sc / 2)}\" width=\"{UiSvg.F(iw * sc)}\" height=\"{UiSvg.F(ih * sc)}\"/>");
    }

    static void DailyArt(UiSvg s, float x, float y, float w, float h) =>
        s.Raw($"<g transform=\"translate({UiSvg.F(x + w / 2)} {UiSvg.F(y + h / 2)}) scale({UiSvg.F(h / 30)}) translate(-16 -16)\">{HudArt.OrbIcons.Daily("dc")}</g>");

    // the daily spin's wheel: eight wedges, a gold rim with its bulbs, the hub's star, the pointer
    static void Wheel(UiSvg s, float x, float y, float w, float h)
    {
        string[] col = { "#ff6f91", "#ffc53a", "#5ecbf2", "#8fdb6a", "#b78bff", "#ff9a4d", "#49c8b4", "#ff7ac0" };
        var b = new System.Text.StringBuilder(); string F(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
        double r = 100;
        b.Append("<circle r=\"122\" cy=\"5\" fill=\"#6b4426\"/><circle r=\"120\" fill=\"#6b4426\"/><circle r=\"114\" fill=\"#f2b632\"/><circle r=\"105\" fill=\"#6b4426\"/>");
        for (int i = 0; i < 8; i++)
        {
            double a = i * Math.PI / 4 - Math.PI / 8, c = a + Math.PI / 4;
            b.Append($"<path d=\"M0 0 L{F(r * Math.Cos(a))} {F(r * Math.Sin(a))} A{F(r)} {F(r)} 0 0 1 {F(r * Math.Cos(c))} {F(r * Math.Sin(c))} Z\" fill=\"{col[i]}\" stroke=\"#fff6e2\" stroke-width=\"4\"/>");
            double m = a + Math.PI / 8;
            b.Append($"<circle cx=\"{F(66 * Math.Cos(m))}\" cy=\"{F(66 * Math.Sin(m))}\" r=\"13\" fill=\"#fff6e2\" fill-opacity=\"0.85\"/>");
        }
        for (int i = 0; i < 16; i++) b.Append($"<circle cx=\"{F(109.5 * Math.Cos(i * Math.PI / 8))}\" cy=\"{F(109.5 * Math.Sin(i * Math.PI / 8))}\" r=\"4\" fill=\"#fffdf0\"/>");
        b.Append("<circle r=\"27\" fill=\"#6b4426\"/><circle r=\"22\" fill=\"#ffd650\"/>");
        b.Append("<path d=\"M-20 -128 H20 L0 -88 Z\" fill=\"#ff5a4d\" stroke=\"#6b4426\" stroke-width=\"7\" stroke-linejoin=\"round\"/>");
        s.Raw($"<g transform=\"translate({UiSvg.F(x + w / 2)} {UiSvg.F(y + h / 2 + 6)}) scale({UiSvg.F(h / 258)})\">{b}</g>");
    }

    // ---- the rows against the table ------------------------------------------------------------------------------------
    static int Check()
    {
        int bad = 0; void Say(string t) { bad++; Console.WriteLine("NO  " + t); }
        var l = JsonSerializer.Deserialize<LevelPassLayout>(File.ReadAllText(LevelPassJson), new JsonSerializerOptions { IncludeFields = true });
        int LevelOf(string key) { foreach (var r in l.rows) if (r.unlocks != null && r.unlocks.Contains(key)) return r.L; return -1; }
        void At(string key, int level, string what) { if (LevelOf(key) != (level >= Unlocks.Soon ? -1 : level)) Say($"{what}: opens at {level}, its card {key} is on level {LevelOf(key)}"); }
        At("room-cribfluf", Unlocks.House, "the house");
        foreach (var kv in Unlocks.Rooms) if (kv.Key != "living") At("room-" + kv.Key, kv.Value, kv.Key);
        foreach (var kv in Unlocks.Park) if (kv.Value == 2) At("park-3", kv.Value, kv.Key); else if (kv.Value > 2) At("park-" + kv.Key, kv.Value, kv.Key);
        foreach (var kv in Unlocks.Yard) At("yard-" + kv.Value, kv.Value, kv.Key);
        foreach (var kv in Unlocks.Club) At("club-" + kv.Value, kv.Value, kv.Key);
        At("spin", Unlocks.Spin, "the Daily Spin"); At("spin", Unlocks.AdChest, "the video chest"); At("gifts", Unlocks.Jar, "the gem jar"); At("gifts", Unlocks.Streak, "the gifts");
        At("daily", Unlocks.Daily, "the daily challenges"); At("squad", Unlocks.Gather, "gathering"); At("blitz", Unlocks.Blitz, "Blitz");
        foreach (var r in l.rows) foreach (var k in r.unlocks ?? new string[0])
            {
                var c = l.CardOf(k);
                if (c == null) Say("level " + r.L + ": no card " + k); else if (!File.Exists(Res("LevelPass/" + c.res + ".png.bytes"))) Say(k + ": no picture");
            }
        var park = Park(); var order = park.games.Select(g => g.id).ToArray();
        for (int i = 1; i < order.Length; i++) if (Unlocks.ParkLevel(order[i]) < Unlocks.ParkLevel(order[i - 1])) Say("the park: " + order[i] + " after " + order[i - 1]);
        if (order[0] != "squish" || !park.games.Select(g => g.id).SequenceEqual(park.cards.Select(c => c.id)) || !Unlocks.Park.Keys.All(order.Contains)) Say("the park's cards: " + string.Join(" ", order));
        Console.WriteLine(bad == 0 ? "ok: the level road shows what Unlocks opens, every card has its picture" : bad + " wrong");
        return bad == 0 ? 0 : 1;
    }

    // ---- the park's locked cards ---------------------------------------------------------------------------------------
    static int ParkLocks(string outPng)
    {
        var ids = Unlocks.Park.Where(k => k.Value > 1).OrderBy(k => k.Value).ToList();
        const int cw = 754, ch = 473, cols = 3; int rows = (ids.Count + cols - 1) / cols;
        var s = new UiSvg(cw * cols, ch * rows); s.Box(0, 0, s.W, s.H, new BoxStyle { Background = "#9fd3a0" });
        for (int i = 0; i < ids.Count; i++)
        {
            var clip = s.NewId("wl");
            s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(120, 82, 1267, 714.5f, new[] { 44f, 44, 44, 44 })}\"/></clipPath>");
            string boards = ParkLock.Markup(ParkLock.Boards, out _, out _), sign = ParkLock.Markup(ParkLock.SignOf(ids[i].Value), out int sw, out int sh);
            s.Raw($"<g transform=\"translate({i % cols * cw} {i / cols * ch}) scale(0.5)\"><image href=\"{ParkPic(ids[i].Key)}\" x=\"0\" y=\"0\" width=\"1508\" height=\"946\"/>" +
                  $"<g clip-path=\"url(#{clip})\"><g transform=\"translate(120 82) scale({UiSvg.F(1267f / ParkLock.W)} {UiSvg.F(714.5f / ParkLock.H)})\">{Inner(boards)}</g></g>" +
                  $"<g transform=\"translate({UiSvg.F(120 + (1267 - sw) / 2f)} {UiSvg.F(82 + (714.5f - sh) / 2f)})\">{Inner(sign).Replace("id=\"", "id=\"p" + i).Replace("url(#", "url(#p" + i).Replace("href=\"#", "href=\"#p" + i)}</g></g>");
        }
        Png.Write(outPng, (int)s.W, (int)s.H, Draw(s.Markup, (int)s.W, (int)s.H));
        Console.WriteLine(outPng);
        return 0;
    }
    static ParkLayout Park()
    {
        var l = JsonSerializer.Deserialize<ParkLayout>(File.ReadAllText(Res("Park/park.json")), new JsonSerializerOptions { IncludeFields = true });
        l.ByLevel(); return l;
    }

    /// <summary>The park's row as its own code draws it (ParkModel), for a player at `level` with game `id` in the middle.</summary>
    static int ParkRow(string outPng, int level, string id)
    {
        Unlocks.Level = () => level;
        var l = Park(); int W = l.reference.px[0], H = l.reference.px[1];
        var m = new ParkModel(l, W, H, Array.FindIndex(l.games, g => g.id == id), 0, true) { Locks = l.cards.Select(c => Unlocks.Open(Unlocks.ParkLevel(c.id)) ? null : ParkLock.SignOf(Unlocks.ParkLevel(c.id))).ToArray() };
        var s = new UiSvg(W, H); s.Box(0, 0, W, H, new BoxStyle { Background = "#8cc98e" }); int n = 0;
        string N(double v) => v.ToString("0.#####", CultureInfo.InvariantCulture);
        void Put(List<ParkModel.Draw> ds)
        {
            foreach (var d in ds)
            {
                if (d.Res.StartsWith("clip:")) continue;
                s.Raw($"<g transform=\"matrix({N(d.M.A)} {N(d.M.B)} {N(d.M.C)} {N(d.M.D)} {N(d.M.E)} {N(d.M.F)})\" opacity=\"{N(d.Opacity)}\">");
                if (d.Children != null) Put(d.Children);
                else if (d.Res.StartsWith("lock:")) { string q = "q" + n++; s.Raw(Inner(ParkLock.Markup(d.Res, out _, out _)).Replace("id=\"", "id=\"" + q).Replace("url(#", "url(#" + q).Replace("href=\"#", "href=\"#" + q)); }
                else s.Raw($"<image href=\"Park/{d.Res}\" x=\"0\" y=\"0\" width=\"{d.W}\" height=\"{d.H}\" preserveAspectRatio=\"none\"/>");
                s.Raw("</g>");
            }
        }
        Put(m.Draws(11400));
        Png.Write(outPng, W / 2, H / 2, Draw($"<svg viewBox=\"0 0 {W} {H}\" width=\"{W / 2}\" height=\"{H / 2}\">" + Inner(s.Markup) + "</svg>", W / 2, H / 2));
        Console.WriteLine(outPng); return 0;
    }
    static string Inner(string svg) { int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal); return svg.Substring(a, b - a); }
}
