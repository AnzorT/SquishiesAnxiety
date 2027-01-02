// The little guides (unity/Assets/Scripts/Screens/Tutorial/Guides.cs, 2027-01-02):
//   dotnet run -c Release --project tools/unity/screens-test -- guides
//       every guide: its level as Unlocks has it, words App/TutorialGuides knows (where it points, what it waits for), its
//       pictures there; each of its lines laid out on four screen widths: the bubble on the screen, off what's lit and off
//       SHOW ME / LATER
//   ... -- render <dir> scr-tut-g:<id>:<n> <ms>      its question (n = -1) or step n over the A15's menu / park (TUT_GUIDE:
//       another still of the player's squishy; TUT_BGS: a folder with house.png, map.png, shop.png for the steps there)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Menu;
using SquishSquad.Screens;
using SquishSquad.Ui.Screens;

static partial class Program
{
    static readonly HashSet<string> MenuTaps = new HashSet<string> { "menu:play", "menu:home", "menu:characters", "menu:shop", "menu:daily", "menu:trophies", "menu:level", "piece:pill-gems" };
    static readonly HashSet<string> Spots = new HashSet<string> { "park:card", "mapbtn", "tab", "catalog", "gather", "yardbtn", "clubbtn", "shop:find", "daily:row", "daily:chest" };
    static readonly HashSet<string> Dones = new HashSet<string> { "left", "park", "game", "shop", "find", "daily", "page", "house", "map", "drawer", "catalog" };

    // where the menu's things are, dp (MenuView.Hud's places: HudArt's edges and gaps; menu.json's tap boxes, px / 2.8125)
    static TutBox? SpotOf(string at, float w)
    {
        const float d = 2.8125f, K = 0.977099f;
        float top = 38.47f / d, h = 82.44f / d, e = HudArt.RowEdge * K, g = HudArt.RowGap * K, home = 309.76f / d, chars = 371f / d, shop = 234f / d, orb = HudArt.OrbD * K;
        switch (at)
        {
            case "menu:home": return new TutBox(e, top, home, h);
            case "menu:characters": return new TutBox(e + home + g, top, chars, h);
            case "menu:shop": return new TutBox(e + home + chars + 2 * g, top, shop, h);
            case "menu:daily": return new TutBox(w - e - 2 * orb - g, 8.8f, orb, orb);
            case "menu:trophies": return new TutBox(w - e - 3 * orb - 2 * g, 8.8f, orb, orb);
            case "piece:pill-gems": return new TutBox(w - e - 3 * orb - 3 * g - 73, 12.7f, 73, 31);
            case "menu:play": return new TutBox(49.47f / d, 854.66f / d, 582.6f / d, 175.88f / d);
            case "menu:level": return new TutBox(w - 832 + 1982.75f / d, 766.72f / d, 324.27f / d, 296.79f / d);
            case "park:card": return new TutBox(298.75f + (w - 832) / 2, 64, 475.85f, 279.45f);
            default: return null;
        }
    }

    static void ShowStep(TutorialView v, Guide g, int n, float w)
    {
        // (as App/TutorialGuides' "g-ask" and "g")
        v.Dim(true);
        if (n < 0) { v.ShowGuide(true, true); v.Say(g.Ask, false, true); v.Choice("Show me", "Later"); return; }
        var s = g.Steps[n]; var b = s.At == null ? null : SpotOf(s.At, w);
        v.Light(b); if (s.Kind == "tap" && b.HasValue) v.Hand(b.Value.Cx, b.Value.Cy);
        v.ShowGuide(true, s.Pic != null || !b.HasValue || b.Value.Cx < w / 2);
        if (s.Pic != null) v.Picture(s.Pic, 1160, 560);
        v.Say(s.Say, s.Kind == "tell", s.Pic != null);
    }

    static TutBox? BoxOfPiece(List<ScreenPiece> l, string id)
    {
        foreach (var p in l) if (p.Id == id) return new TutBox((float)p.Transform.E, (float)p.Transform.F, p.W, p.H);
        return null;
    }
    static bool Over(TutBox a, TutBox b) => a.X < b.X + b.W && b.X < a.X + a.W && a.Y < b.Y + b.H && b.Y < a.Y + a.H;

    static int GuidesCheck()
    {
        int bad = 0; void Say(string t) { bad++; Console.WriteLine("NO  " + t); }
        if (Guides.All.Select(g => g.Id).Distinct().Count() != Guides.All.Count) Say("two guides with one name");
        foreach (var kv in Unlocks.Park) if (kv.Value > 2 && Guides.Of(kv.Key)?.Level != kv.Value) Say("the park's " + kv.Key + ": no guide at its level");
        foreach (var kv in Unlocks.Rooms) if (kv.Value > 1 && kv.Value < Unlocks.Soon && !Guides.All.Any(g => g.Level == kv.Value && (g.Own == kv.Key || g.Steps.Any(s => s.At == "map:" + kv.Key)))) Say("the " + kv.Key + ": no guide at its level");
        foreach (var l in Unlocks.Yard.Values.Concat(Unlocks.Club.Values).Distinct()) if (!Guides.All.Any(g => g.Level == l)) Say("level " + l + "'s toys: no guide");
        for (int i = 1, last = 0; i < Guides.All.Count; i++) { var g = Guides.All[i]; if (g.When != null && g.Id != "spin" || g.Id == "house") continue; if (g.Level < last) Say(g.Id + " comes after a higher level's"); last = g.Level; }
        int lines = 0;
        foreach (var g in Guides.All)
        {
            if (g.Own == null && g.Steps.Length == 0) Say(g.Id + ": nothing to do");
            foreach (var s in g.Steps)
            {
                if (s.Kind == "do") { if (s.At != "spin" && !s.At.StartsWith("deals:") && !(s.At.StartsWith("card:") && Unlocks.Park.ContainsKey(s.At.Substring(5)))) Say(g.Id + ": does " + s.At + "?"); continue; }
                if (s.At != null && !MenuTaps.Contains(s.At) && !Spots.Contains(s.At) && !(s.At.StartsWith("map:") && Unlocks.Rooms.ContainsKey(s.At.Substring(4)))) Say(g.Id + ": points at " + s.At + "?");
                if (s.Done != null && !Dones.Contains(s.Done) && !(s.Done.StartsWith("room:") && Unlocks.Rooms.ContainsKey(s.Done.Substring(5))) && !(s.Done.StartsWith("card:") && Unlocks.Park.ContainsKey(s.Done.Substring(5)))) Say(g.Id + ": waits for " + s.Done + "?");
                if (s.Pic != null && !File.Exists(Res(s.Pic + ".bytes"))) Say(g.Id + ": no picture " + s.Pic);
                if (s.Kind != "wait" && string.IsNullOrEmpty(s.Say)) Say(g.Id + ": a step without words");
            }
            // laid out: 4:3 tablets, 16:9, the A15, the longest phones
            foreach (float w in new[] { 512f, 683f, 832f, 900f })
                for (int n = g.Ask != null ? -1 : 0; n < g.Steps.Length; n++)
                {
                    if (n >= 0 && (g.Steps[n].Kind == "do" || g.Steps[n].Kind == "wait")) continue;
                    var t = new Ticker(0); var v = new TutorialView(w, H, t);
                    ShowStep(v, g, n, w); lines++;
                    List<ScreenPiece> l = null;
                    for (int f = 0; f < 40; f++) { t.Tick(t.Now + 100); l = v.Pieces(); }
                    string at = $"{g.Id} {n} at {w}";
                    var bb = BoxOfPiece(l, "tut-bubble");
                    if (!bb.HasValue) { Say(at + ": no bubble"); continue; }
                    var b = bb.Value;
                    if (b.X < 0 || b.Y < 0 || b.X + b.W > w || b.Y + b.H > H) Say($"{at}: the bubble off the screen ({b.X:0},{b.Y:0} {b.W:0}x{b.H:0})");
                    if (n < 0) for (int i = 0; i < 2; i++) if (Over(b, v.ChoiceBox(i))) Say($"{at}: the bubble over a button ({b.X:0}..{b.X + b.W:0}, {v.ChoiceBox(i).X:0}..{v.ChoiceBox(i).X + v.ChoiceBox(i).W:0}, y {b.Y:0}..{b.Y + b.H:0})");
                    // (a wide card may have the bubble over its edge: a quarter of it at most, and never where the hand points)
                    if (n >= 0 && v.Lit is TutBox lit && Over(b, lit))
                    {
                        float ox = Math.Min(b.X + b.W, lit.X + lit.W) - Math.Max(b.X, lit.X), oy = Math.Min(b.Y + b.H, lit.Y + lit.H) - Math.Max(b.Y, lit.Y);
                        bool hand = g.Steps[n].Kind == "tap" && b.Contains(lit.Cx, lit.Cy);
                        if (hand || ox * oy > 0.25f * lit.W * lit.H) Say($"{at}: the bubble over what's lit ({ox * oy / (lit.W * lit.H):P0}{(hand ? ", the hand's spot too" : "")})");
                    }
                }
        }
        Console.WriteLine(bad == 0 ? $"ok: {Guides.All.Count} guides, {lines} lines laid out" : bad + " wrong");
        return bad == 0 ? 0 : 1;
    }

    // "scr-tut-g:<id>:<n>"; "scr-tut-own:<which>": the start's and the house's own lines (App/TutorialGuides)
    static IScreenView GuidePreview(string preview, Ticker t)
    {
        var q = preview.Split(':');
        var v = new TutorialView(W, H, t);
        string bgs = Environment.GetEnvironmentVariable("TUT_BGS") ?? "", menu = Environment.GetEnvironmentVariable("TUT_MENU") ?? "../../Reference/menu-a15", park = Environment.GetEnvironmentVariable("TUT_PARK") ?? "../../Reference/park-a15";
        var p = new TutPreview { V = v, W = W, H = H, Bg = menu, Coins = "320", Gems = "600" };
        if (q[0] == "scr-tut-g")
        {
            var g = Guides.Of(q[1]); int n = int.Parse(q[2]);
            if (n >= 0) { var at = g.Steps[n].At ?? ""; if (at.StartsWith("park:")) p.Bg = park; }
            ShowStep(v, g, n, W);
            return p;
        }
        const string Decor = "Decorate your living room";
        switch (q[1])
        {
            case "more": p.Bg = park; v.ShowGuide(true, false); v.Say("There are *many games* here! *Level up* to open more."); break;
            case "task": v.Goal("Reach level 2", 76, 200, true, 58); break;
            case "task3": v.Goal("Reach level 3", 120, 300, true, 58); break;
            case "lv2": p.Bg = bgs + "/squish"; v.Dim(true); v.ShowGuide(true, true); v.Say("Hooray, *level 2*! Now *Cribfluf* is open. Let's go and see it!"); break;
            case "squish": p.Bg = bgs + "/squish"; v.Goal("Reach level 2", 76, 200, true); break;
            case "hi": p.Bg = bgs + "/house"; v.Dim(true); v.ShowGuide(true, true); v.Say("Welcome to *Cribfluf*, your squad's very own house! This is the *living room*.", true, true); break;
            case "arrow": p.Bg = bgs + "/house"; v.Dim(true); v.ShowGuide(true, true); v.Picture(TutorialView.ArrowPic, 1160, 560); v.Say("See this *arrow*? Tap it and your *tools* slide up!", true, true); break;
            case "tools": p.Bg = bgs + "/house"; v.Dim(true); v.ShowGuide(true, true); v.Picture(TutorialView.ToolsPic, 1160, 560); v.Say("The *Catalog* has new things to buy. *Renovate* lets you move and change them!", true, true); break;
            case "decorate": p.Bg = bgs + "/house"; v.Dim(true); v.ShowGuide(true, true); v.Goal(Decor, 0, 3, true); v.Say("Your turn! *Decorate* your living room with *3 new things*.", true, true); break;
            case "done": p.Bg = bgs + "/house3"; v.Dim(true); v.ShowGuide(true, true); v.Goal(Decor, 3, 3, true); v.Say("Wow, it looks *amazing*! Next task: *reach level 3* and your *kitchen* opens. Play games to earn *XP*!", true, true); break;
        }
        return p;
    }
}
