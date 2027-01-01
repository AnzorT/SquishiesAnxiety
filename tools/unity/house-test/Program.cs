// dotnet run -c Release --project tools/unity/house-test -- <command>
//   save     every fixture's save loaded by the C# port (HouseSave) vs the page's save after load (exact JSON)
//   markup   every fixture x open room x day / night: the C# room's markup (items in order, boxes, scales, z, pictures,
//            the shell's svg) vs the page's DOM
//   starters Unity's new rooms (HouseSave.StartEmpty, 2026-12-19): a new player's rooms open with no furniture, only
//            their windows; the squad is only the player's own (OwnedOnly). The page-exact checks above load with these
//            and SeedStarters off
//   needs    the squad's needs in real time (House/HouseNeeds.cs): the away rates, the save's time, the crib's moves
//   gather   who lives in the house and sending them to a room (House/HouseGather.cs): 30 at most, the save, a crowd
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
        HouseData.PageLevels = true;   // (the page's own levels: the fixtures are its answers; `levels` checks the app's)
        switch (cmd)
        {
            case "levels": return LevelsCheck.Run();
            case "save": return Save(only);
            case "markup": return Markup(only);
            case "starters": return Starters();
            case "needs": return NeedsCheck.Run();
            case "gather": return GatherCheck.Run();
            case "outs": return OutsCheck.Run();
            case "care": return CareCheck.Run();
            case "sounds": return HouseSounds();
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
            case "mapsvg": return MapShot.Run(args);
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
        // (the page's load exactly: Unity's own rooms and squad off, the page's answers are compared with these)
        var hs = new HouseSave(d) { SeedStarters = false, StartEmpty = false, OwnedOnly = false };
        hs.Load(meta["input"] as string, (int)meta.Num("level"), owned, meta.Str("startRoom"));
        return hs;
    }

    // starters: Unity's changes to the page's load for a new player. 2026-11-27 seeded the living room's couch, table and
    // TV (SeedStarters); 2026-12-19 the user overruled it: "we are supposed to start with nothing" (StartEmpty): every
    // room opens with no furniture, only its window, and the squad is only the player's own creatures (OwnedOnly). A
    // saved house loads back as it was.
    static int Starters()
    {
        var d = Data(); int bad = 0;
        void Check(bool ok, string what) { if (!ok) bad++; Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); }
        List<string> Kinds(HouseSave h, string rk) => h.H.Obj("rooms")[rk] is List<object> L ? L.OfType<JObj>().Select(j => j.Str("t")).ToList() : new List<string>();
        bool Window(string t) => t.StartsWith("R:") && d.ById.TryGetValue(t.Substring(2), out var row) && row.Str("cat").StartsWith("Structural");
        foreach (var name in new[] { "fresh-lv1", "lv12" })
        {
            var fx = (JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Repo, "tools/unity/house/fixtures", name + ".json")));
            int level = (int)fx.Obj("profile").Num("level"); var owned = new List<int> { 0 };
            var page = new HouseSave(d) { SeedStarters = false, StartEmpty = false, OwnedOnly = false }; page.Load(fx["house"] as string, level, owned, "living");
            var unity = new HouseSave(d); unity.Load(fx["house"] as string, level, owned, "living");
            bool fresh = fx["house"] == null || fx["house"] is string hj && hj.Length == 0;
            Console.WriteLine($"{name}{(fresh ? " (a new house)" : "")}: the page's living room {string.Join(", ", Kinds(page, "living"))}; Unity's {string.Join(", ", Kinds(unity, "living"))}");
            foreach (var rk in unity.H.Obj("rooms").Keys)
            {
                var uk = Kinds(unity, rk); var pk = Kinds(page, rk);
                if (fresh) Check(uk.All(Window), $"{name}: {rk} has no furniture, only its window ({string.Join(", ", uk)})");
                else Check(pk.Where(t => !Window(t)).All(uk.Contains), $"{name}: {rk} keeps what the save had");
            }
            foreach (var t in unity.H.Obj("owned").Keys.Where(t => t.StartsWith("R:")))
                if (fresh) Check(Window(t), $"{name}: only windows owned ({t})");
            var squad = string.Join(", ", unity.Cs.Select(c => c.Key));
            Check(unity.Cs.Count == 1 && unity.Cs[0].Key == d.Roster[0].Str("key"), $"{name}: the squad is the player's own only ({squad}; the page's {string.Join(", ", page.Cs.Select(c => c.Key))})");
            var none = new HouseSave(d); none.Load(fx["house"] as string, level, new List<int>(), "living");
            Check(none.Cs.Count == 1 && none.Cs[0].Key == "mittens", $"{name}: none owned: Mittens alone ({string.Join(", ", none.Cs.Select(c => c.Key))})");
            // (the rooms and what's owned: the page itself drops its one-shot migration flags on the next load, so the
            // whole save isn't the same text the second time)
            var again = new HouseSave(d); again.Load(unity.ToJson(), level, owned, "living");
            string Kept(HouseSave h) => HouseJson.Stringify(h.H["rooms"]) + HouseJson.Stringify(h.H["owned"]);
            Check(Kept(again) == Kept(unity), $"{name}: saved and loaded back: the same rooms and owned pieces");
            // a room opening later (the kitchen at level 3, the bathroom at 4, the bedroom at 5) opens empty too
            var up = new HouseSave(d); up.Load(unity.ToJson(), 5, owned, "living");
            foreach (var rk in new[] { "kitchen", "bathroom", "bedroom" }) Check(up.IsOpen(rk) && Kinds(up, rk).All(Window), $"{name}: {rk} opened at level 5 with no furniture ({string.Join(", ", Kinds(up, rk))})");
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
