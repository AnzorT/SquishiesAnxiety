// designs: HOUSE DESIGN (unity/Assets/Scripts/Screens/Looks/LookPickerView.cs) and its unlock from the Unity code, as SVGs
// (their pictures are JPEGs, which only a browser draws here: tools/unity/looks/screens.mjs shows them over the menu's house).
//   dotnet run -c Release --project tools/unity/unlock-test -- designs <dir>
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
    static void Same(bool ok, string what) { Console.WriteLine((ok ? "ok    " : "WRONG ") + what); if (!ok) Environment.ExitCode = 1; }

    static int Designs(string dir)
    {
        Directory.CreateDirectory(dir);
        Roster.ReadText = p => new[] { ".json", ".xml", ".txt" }.Select(x => Res(p + x)).Where(File.Exists).Select(File.ReadAllText).FirstOrDefault();
        // (2027-01-01) the launch's 30 have no rainbow character: a group's design comes with all its characters. ALL=1: with
        // the ones kept for later out too (Snack Shack's and Fruit Patch's rainbow ones with them)
        bool later = Environment.GetEnvironmentVariable("ALL") == "1";
        ShopData.Ensure();
        if (later) RosterConfig.Set(new Dictionary<string, object> { ["groups"] = new Dictionary<string, object> { ["snack"] = true, ["fruit"] = true, ["pet"] = true }, ["shown"] = ShopData.All.Select(c => (object)c.Id).ToList() });
        // a player with every Snack Shack character and its rainbow one, some of Fruit Patch's and 3 of the Pet Shop's
        var art = ShopData.ArtIds(RosterConfig.Hidden);
        var pool = IslandLook.Ids.ToDictionary(id => id, id => ShopData.All.Where(c => ShopData.InGroupChest(c, id, false, "chest") && art.Contains(c.Id)).Select(c => c.Id).ToList());
        IDictionary<string, object> With(int snack, int fruit, int pet, Dictionary<string, object> lobby = null, bool rainbow = true) => new Dictionary<string, object>
        {
            ["col"] = pool["snack"].Take(snack).Concat(pool["fruit"].Take(fruit)).Concat(pool["pet"].Take(pet)).Concat(rainbow && IslandLook.Rainbow("snack") != null ? new[] { IslandLook.Rainbow("snack").Id } : new string[0]).ToDictionary(id => id, id => (object)1.0),
            ["lobby"] = lobby ?? new Dictionary<string, object>(),
        };
        int all = pool["snack"].Count;
        var p = With(all, 7, 3);
        foreach (var id in IslandLook.Ids) Console.WriteLine(id + ": " + IslandLook.Count(p, id));

        foreach (var id in IslandLook.Ids) Console.WriteLine(id + "'s rainbow character: " + (IslandLook.Rainbow(id)?.Name ?? "none"));

        // whose they are
        IslandLook.NewPlayer(); var but = later ? With(all, 0, 0, null, false) : With(all - 1, 0, 0);
        Same(IslandLook.Due(but) == null && !IslandLook.Mine(but, "snack") && IslandLook.Count(but, "snack") == (later ? (all, all + 1) : (all - 1, all)), "all but one (the rainbow one, where there is one): not yet");
        IslandLook.NewPlayer(); IslandLook.Refresh(p);
        Same(IslandLook.Current == null, "nothing chosen: the classic house");
        Same(IslandLook.Mine(p, "snack") && !IslandLook.Mine(p, "fruit") && IslandLook.Mine(p, null), "only the whole group's is theirs");
        Same(IslandLook.Due(p) == "snack", "the whole group's is due its unlock");
        string shown = null, saved = null;
        IslandLook.MarkShown("snack", s => shown = s);
        Same(shown == "snack" && IslandLook.Due(p) == null, "shown once");
        IslandLook.Pick("snack", s => saved = s); IslandLook.Refresh(p);
        Same(saved == "snack" && IslandLook.Current == "snack", "chosen (before the profile has it)");
        IslandLook.Pick(null, s => saved = s); IslandLook.Refresh(p);
        Same(saved == "" && IslandLook.Current == null, "the classic one again");
        IslandLook.NewPlayer();
        var kept = With(all - 1, 0, 0, new Dictionary<string, object> { ["look"] = "snack", ["looks"] = new List<object> { "snack" } });
        IslandLook.Refresh(kept);
        Same(IslandLook.Current == "snack", "a character added to the group later: the look stays");
        IslandLook.NewPlayer();
        IslandLook.Refresh(With(all, 0, 0, new Dictionary<string, object> { ["look"] = "fruit" }));
        Same(IslandLook.Current == null, "a look that isn't theirs isn't shown");
        Same(IslandLook.Step(1) == 1 && IslandLook.Step(2) == 1 && Unlocks.Rooms.Values.All(l => l >= Unlocks.Soon ? IslandLook.Step(99) < l : IslandLook.Step(l) == l && (l == 1 || IslandLook.Step(l - 1) < l)), "the levels' drawings");
        foreach (var id in IslandLook.Ids)
        {
            foreach (var se in new[] { "sunny", "rainy", "snowy" }) for (int lv = 1; lv <= 30; lv++) foreach (var w in new[] { "house", "map", "park" })
                if (!File.Exists(Res(IslandLook.Res(id, w, se, lv) + ".bytes"))) { Same(false, IslandLook.Res(id, w, se, lv)); }
            Same(IslandLook.Door(id).leaf.Length > 50 && File.Exists(Res(IslandLook.Card(id) + ".bytes")), id + ": its door, its card, a drawing for every weather and level");
        }

        // the screen
        void Shot(string name, List<ScreenPiece> l) => File.WriteAllText(Path.Combine(dir, name + ".svg"), Pieces.Compose(l, SW, SH));
        var t = new Ticker(0); Ticker.Default = t;
        IslandLook.NewPlayer(); IslandLook.Refresh(p); IslandLook.MarkShown("snack", _ => { });
        string picked = null, locked = null; bool gone = false, painted = false;
        var v = new LookPickerView(p, IslandLook.Current, SW, SH, t) { OnClose = () => gone = true, OnPick = id => picked = id, OnLocked = id => locked = id, Painted = () => painted };
        void Run(double ms) { double to = t.Now + ms; while (t.Now < to) { t.Tick(Math.Min(t.Now + 16, to)); v.Pieces(); } }
        void Tap(int i) { var (x, y) = v.CardMid(i); v.Down(x, y); Run(32); ((IScreenView)v).Up(x, y); }
        Run(120); Shot("designs-coming", v.Pieces());
        Run(1400); Shot("designs", v.Pieces());
        Tap(2); Run(60); Same(locked == "fruit" && picked == null, "a locked card only rattles"); Shot("designs-locked", v.Pieces());
        Run(600);
        long b0 = GC.GetAllocatedBytesForCurrentThread(); for (int i = 0; i < 100; i++) v.Pieces();
        Same(GC.GetAllocatedBytesForCurrentThread() - b0 < 100, "up, a frame allocates nothing (" + (GC.GetAllocatedBytesForCurrentThread() - b0) / 100 + " bytes)");
        Tap(1); Run(400); Same(picked == "snack", "USE picks it"); Shot("designs-picked", v.Pieces());
        Run(1000); Same(!gone, "it waits for the house"); painted = true; Run(400); Same(gone, "and goes once it's painted");

        // its unlock, flying to the orb
        var u = new UnlockView(LookUnlock.Info("snack", SW - 40, 76), SW, SH, t);
        double t0 = t.Now;
        foreach (var ms in new[] { 900.0, 1560, 3200 }) { while (t.Now - t0 < ms) { t.Tick(t.Now + 16); u.Pieces(); } Shot("unlock-" + ms, u.Pieces()); }

        // the orb beside the gear's and the challenges'
        foreach (var (n, s) in new[] { ("gear", HudArt.OrbIcons.Gear("a")), ("daily", HudArt.OrbIcons.Daily("b")), ("design", HudArt.OrbIcons.Design("c")) })
            File.WriteAllText(Path.Combine(dir, "orb-" + n + ".svg"), HudArt.Orb(s, 1).Markup);
        return Environment.ExitCode;
    }
}
