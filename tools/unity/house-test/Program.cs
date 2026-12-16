// dotnet run -c Release --project tools/unity/house-test -- <command>
//   save     every fixture's save loaded by the C# port (HouseSave) vs the page's save after load (exact JSON)
//   markup   every fixture x open room x day / night: the C# room's markup (items in order, boxes, scales, z, pictures,
//            the shell's svg) vs the page's DOM
//   starters Unity's starter seeding (HouseSave.SeedStarters): a new player's living room gets its couch, table and TV;
//            the page-exact checks above load with it off
//   needs    the squad's needs in real time (House/HouseNeeds.cs): the away rates, the save's time, the crib's moves
//   games    config/hiddenGames (House/HouseGames.cs): the doc's shapes, the rooms' buttons, the backyard's toys
//   notify   the squad's needs as the phone's own reminders (House/NeedsPlan.cs): sample squads' plans, the words, what
//            goes to Java (Needs.java) and back, the squad from the house's save hook
//   dancecat the Dance Club catalog's Games section (pinball, dance arcade, hockey table) and config/hiddenGames dance
//   foodcat  the Kitchen catalog's Food section (HouseShop + HouseFood): tabs, locks, BUY, detail, paging; the spread
//            to PNGs (FoodCat.cs) [outDir]
//   emu      house6 load / save (UserData.LoadHouse / SaveHouse) against the Firebase emulators
//            (tools/unity/backend/start-emulators.sh; demo-squish; requests to 127.0.0.1 only)
//   pixels   the same rooms drawn from the C# room (RoomSvg, pictures from Resources/House/pics) by the reference
//            rasteriser vs Chrome's screenshot (creatures and HUD hidden); writes out/<fixture>-<room>-<day|night>-*.png
//   chrome   the stage-2 pieces (camera, doors, drawer, toast) against the page's numbers
//   signframes <dir>  a sign written in Renovate, frame by frame, for a video (Signs.cs)
//   mapframe          the house map frozen as the app shows it, against the page (MapFrame.cs; map-frozen.mjs first)
//   vacframes <dir>   the robot vacuum cleaning and a kicked toy rolling, frame by frame, for a video (Vac.cs)
// The page's answers: node tools/unity/house/fixtures.mjs && node tools/unity/house/export-house.mjs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.House;

static partial class Program
{
    public static string PixRoom;
    public static int DiscoK = -1;   // pixels --disco k: the light-up floor at moment k
    public static readonly string Repo = FindRepo();
    public static readonly string Res = Path.Combine(Repo, "unity/Assets/Resources/House");
    public static readonly string Cap = Path.Combine(Repo, "tools/unity/house/captures");

    static string FindRepo() { var d = AppContext.BaseDirectory; while (d != null && !File.Exists(Path.Combine(d, "HOUSE_PORT_PLAN.md"))) d = Path.GetDirectoryName(d); return d ?? Directory.GetCurrentDirectory(); }

    public static HouseData Data() => HouseData.Load(n => { var f = Path.Combine(Res, n + ".json"); return File.Exists(f) ? File.ReadAllText(f) : null; });

    // on the rig thread, as Unity calls the realm (Creatures/Js/RigThread: the compiled functions' frames need its stack)
    static int Main(string[] args) => SquishSquad.Creatures.Js.RigThread.Run(() => MainHere(args));

    static int MainHere(string[] args)
    {
        var cmd = args.Length > 0 ? args[0] : "save";
        var only = args.Length > 1 ? args[1] : null;
        switch (cmd)
        {
            case "save": return Save(only);
            case "markup": return Markup(only);
            case "starters": return Starters();
            case "needs": return NeedsCheck.Run();
            case "care": return CareCheck.Run();
            case "games": return GamesCheck.Run();
            case "dancecat": return DanceCat.Run();
            case "foodcat": return FoodCat.Run(args.Length > 1 ? args[1] : Path.Combine(Repo, "tools/unity/house-test/out/foodcat"));
            case "needscard": return NeedsCardShots(args.Length > 1 ? args[1] : Path.Combine(Repo, "tools/unity/house-test/out/needscard"));
            case "notify": return NotifyCheck.Run();
            case "emu": return Emu.Run().GetAwaiter().GetResult();
            case "chrome": return Chrome.Run();
            case "camera": return CameraLayers.Run(args[1], args[2]);
            case "walk": return WalkCheck.Run();
            case "creatures": return CreatureCheck.Run();
            case "acts": return ActCheck.Run();
            case "map": return MapCheck.Run();
            case "layers": return LayerCheck.Run(args[1], args[2]);
            case "roomtime": return RoomTimeRun(args[1], args.Skip(2).ToArray());
            case "layerscan": return LayerScan.Run(args[1], double.Parse(args[2]), double.Parse(args[3]));
            case "foldcheck": return FoldCheck.Run(args);
            case "compose": return ComposeOnly(args[1], args[2]);
            case "kitchenbg": return KitchenBg(args[1], args[2]);
            case "rt": return DebugRt(args[1], args[2]);
            case "pieceid": return PieceId(args[1], args.Length > 2 ? args[2] : "backyard", args.Length > 3 ? args[3] : null);
            case "tutshots": return TutShots(args[1]);
            case "roompics": return RoomPics(args[1], args.Length > 2 ? args[2] : "fresh-lv1", args.Skip(3).ToArray());
            case "housepics": return HousePics(args.Length > 1 ? args[1] : Path.Combine(Repo, "tools/unity/house-test/out/pics"));
            case "mapframe": return MapFrame();
            case "baselayer": return BaseLayer(args[1], args.Skip(2).ToArray());
            case "vacframes": return VacFrames(args.Length > 1 ? args[1] : Path.Combine(Repo, "tools/unity/house-test/out/vac"));
            case "signframes": return SignFrames(args.Length > 1 ? args[1] : Path.Combine(Repo, "tools/unity/house-test/out/signs"));
            case "pixels": PixRoom = args.Length > 2 && !args[2].StartsWith("--") ? args[2] : null; { int di = Array.IndexOf(args, "--disco"); if (di > 0 && di + 1 < args.Length) DiscoK = int.Parse(args[di + 1]); } return Pixels(only, args.Contains("--keep"));
            default: Console.WriteLine("commands: save | markup | pixels [fixture]"); return 2;
        }
    }

    public static string[] Fixtures(string only) => Directory.GetDirectories(Cap).Select(Path.GetFileName).Where(n => only == null || n == only).OrderBy(n => n).ToArray();

    public static HouseSave LoadFixture(HouseData d, string fx)
    {
        var meta = (JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Cap, fx, "meta.json")));
        var owned = meta.Arr("owned").Select(o => (int)(double)o).ToList();
        // (the page's load exactly: Unity's starter seeding off, the page's answers are compared with these)
        var hs = new HouseSave(d) { SeedStarters = false };
        hs.Load(meta["input"] as string, (int)meta.Num("level"), owned, meta.Str("startRoom"));
        return hs;
    }

    // starters: Unity's one change to the page's load (HouseSave.SeedStarters, the user's ruling 2026-11-27). A new
    // player's living room gets its couch, centre table and TV; nothing else changes, and a saved house loads back as it
    // was (no second set).
    static int Starters()
    {
        var d = Data(); int bad = 0;
        void Check(bool ok, string what) { if (!ok) bad++; Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); }
        List<string> Kinds(HouseSave h, string rk) => h.H.Obj("rooms")[rk] is List<object> L ? L.OfType<JObj>().Select(j => j.Str("t")).ToList() : new List<string>();
        bool Floor(string t) => t.StartsWith("R:") && d.Pieces.Obj(t) is JObj A && A.Str("rL") == "floor";
        foreach (var name in new[] { "fresh-lv1", "lv12" })
        {
            var fx = (JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Repo, "tools/unity/house/fixtures", name + ".json")));
            int level = (int)fx.Obj("profile").Num("level"); var owned = new List<int> { 0 };
            var page = new HouseSave(d) { SeedStarters = false }; page.Load(fx["house"] as string, level, owned, "living");
            var unity = new HouseSave(d); unity.Load(fx["house"] as string, level, owned, "living");
            var pl = Kinds(page, "living"); var ul = Kinds(unity, "living");
            Console.WriteLine($"{name}: the page's living room {string.Join(", ", pl)}; Unity's {string.Join(", ", ul)}");
            Check(!pl.Any(Floor), $"{name}: the page's living room has no floor piece (the bug, as the app has it)");
            var names = ul.Where(Floor).Select(t => d.ById.TryGetValue(t.Substring(2), out var row) ? row.Str("slotName") : t).ToList();
            Check(names.Contains("Primary Couch") && names.Contains("Center Table") && names.Contains("Media Center"), $"{name}: Unity's living room has its starters ({string.Join(", ", names)})");
            Check(pl.All(ul.Contains), $"{name}: the page's pieces are all still there");
            foreach (var t in ul.Where(Floor)) Check(unity.H.Obj("owned").Num(t) >= 1, $"{name}: {t} owned");
            // (2026-12-16, TUTORIAL_PLAN: the fridge, the tub and the bed aren't starters in Unity: HouseSave.Bought)
            bool Bought(string t) => t.StartsWith("R:") && d.ById.TryGetValue(t.Substring(2), out var br) && Array.IndexOf(HouseSave.Bought, br.Str("slotName")) >= 0;
            foreach (var rk in unity.H.Obj("rooms").Keys.Where(k => k != "living"))
            {
                var pk = Kinds(page, rk); var less = pk.Where(t => !Bought(t)).ToList();
                Check(string.Join(",", Kinds(unity, rk)) == string.Join(",", less), $"{name}: {rk} as the page's" + (less.Count < pk.Count ? " less its " + string.Join(", ", pk.Where(Bought)) : ""));
            }
            // (the rooms and what's owned: the page itself drops its one-shot migration flags on the next load, so the
            // whole save isn't the same text the second time, seeded or not)
            var again = new HouseSave(d); again.Load(unity.ToJson(), level, owned, "living");
            string Kept(HouseSave h) => HouseJson.Stringify(h.H["rooms"]) + HouseJson.Stringify(h.H["owned"]);
            Check(Kept(again) == Kept(unity), $"{name}: the seeded house saved and loaded back: the same rooms and owned pieces, no second set");
        }
        Console.WriteLine(bad == 0 ? "starters: all ok" : $"starters: {bad} failed");
        return bad;
    }

    static int Save(string only)
    {
        var d = Data(); int bad = 0;
        foreach (var fx in Fixtures(only))
        {
            var want = File.ReadAllText(Path.Combine(Cap, fx, "saved.json"));
            var hs = LoadFixture(d, fx);
            var got = hs.ToJson();
            if (got == want) { Console.WriteLine($"{fx}: identical ({want.Length} chars)"); continue; }
            bad++;
            int i = 0; while (i < got.Length && i < want.Length && got[i] == want[i]) i++;
            Console.WriteLine($"{fx}: DIFFERENT at {i}\n  page: ...{Cut(want, i)}\n  C#:   ...{Cut(got, i)}");
        }
        return bad;
    }
    static string Cut(string s, int i) => s.Substring(Math.Max(0, i - 80), Math.Min(200, s.Length - Math.Max(0, i - 80)));
}
