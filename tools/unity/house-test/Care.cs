// care: the Crib's daily challenges from the house (2026-12-15, House/HouseActions OnCare). In the lv12 and decorated
// fixtures, a friend sent by the quick-action wheel to each room (Bath, Kitchen, Sleep, Dance, Club, Movies, Yard) and
// to the living room's TV raises its event once, when it gets there and starts; the squad's own wandering raises
// nothing; dancing again while dancing counts once. (Not here: a film in a home theater, MvStep: no fixture has one.)
//   dotnet run -c Release --project tools/unity/house-test -- care
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.House;

static class CareCheck
{
    static int _bad;
    static string FX = "lv12";
    static void Check(bool ok, string what) { if (!ok) _bad++; Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); }

    public static int Run()
    {
        _bad = 0;
        var nowWas = HouseNeeds.NowMs;
        try
        {
            foreach (var fx in new[] { "lv12", "decorated" }) { FX = fx; Console.WriteLine(fx + ":"); Wheel(); }
            FX = "decorated"; Tv(); Wander();
        }
        finally { HouseNeeds.NowMs = nowWas; }
        Console.WriteLine(_bad == 0 ? "care: all ok" : $"care: {_bad} failed");
        return _bad;
    }

    sealed class Rig
    {
        public HouseCreatures Sim;
        public readonly List<string> Events = new List<string>(), Toasts = new List<string>();
        public double Now = 1000;
        public void Run(double ms) { for (double t = 0; t < ms; t += 50) { Now += 50; Sim.Tick(Now); } }
    }

    static Rig Make(string room)
    {
        const double T0 = 1.7e12;
        HouseNeeds.NowMs = () => T0;
        var d = Program.Data();
        var fx = (JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Program.Repo, "tools/unity/house/fixtures", FX + ".json")));
        var hs = new HouseSave(d); hs.Load(fx["house"] as string, (int)fx.Obj("profile").Num("level"), new List<int> { 0, 1, 2 }, room);
        var walkJson = File.ReadAllText(Path.Combine(Program.Res, "walk.json"));
        var r = new Rig { Sim = new HouseCreatures(hs, new HouseWalk(walkJson)) };
        var sim = r.Sim;
        sim.SetMoves(walkJson);
        sim.Play = (c, n) => { };
        sim.PlayIdle = c => { };
        sim.Saved = () => { };
        sim.Toast = t => r.Toasts.Add(t);
        var rnd = new Random(11); sim.Rand = () => rnd.NextDouble();
        sim.NeedRate = 0;
        sim.OnCare = (ev, c) => r.Events.Add(ev);
        // (the Movie Room's films: a show starts once its friends are seated)
        sim.Movies = ((JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Program.Res, "movies.json")))).Arr("list").ConvertAll(o => (JObj)o);
        sim.Init(0, room);
        return r;
    }

    // the wheel's rooms, as HouseScreen sends them (QaGo, the room entered with the friend, its act once there)
    static void Wheel()
    {
        var want = new (string qa, string ev)[] { ("bath", "bath"), ("kitchen", "feed"), ("sleep", "sleep"), ("dance", "dance"), ("club", "dance"), ("movie", "tv"), ("yard", "play") };
        foreach (var (qa, ev) in want)
        {
            var r = Make("living");
            var sim = r.Sim;
            if (sim.Vis.Count == 0) { Check(false, "a friend in the living room"); return; }
            sim.Sel = 0;
            var q = HouseCreatures.QA.First(x => x.Id == qa);
            bool went = sim.QaGo(q, r.Now, (room, c) => sim.Enter(room, c, null, r.Now));
            r.Run(500);   // (sent: not counted until it gets there)
            int early = r.Events.Count(e => e == ev);
            r.Run(15000);
            int n = r.Events.Count(e => e == ev);
            // (lv12 is a new house: its Movie Room is empty, nothing to watch, and since 2026-12-19 (HouseSave.StartEmpty, the
            // user: "we are supposed to start with nothing") so are its bathroom, kitchen and backyard: nothing to wash at,
            // eat at or play on. The friend only goes there, and nothing counts)
            if (FX == "lv12" && (qa == "movie" || qa == "bath" || qa == "kitchen" || qa == "yard")) { Check(went && r.Events.Count == 0, $"wheel {qa}, an empty room: nothing counted ({string.Join(", ", r.Events)})"); continue; }
            Check(went && n == 1 && r.Events.Count == 1, $"wheel {qa}: \"{ev}\" once when it starts ({string.Join(", ", r.Events)}{(r.Toasts.Count > 0 ? "; toasts: " + string.Join(" / ", r.Toasts) : "")}){(early > 0 && qa != "dance" && qa != "club" && qa != "sleep" ? " (counted before it got there)" : "")}");
        }
        // dancing again while it dances: once
        {
            var r = Make("living");
            r.Sim.Sel = 0;
            r.Sim.Act("dance", null, r.Now); r.Run(300); r.Sim.Act("dance", null, r.Now); r.Run(300);
            Check(r.Events.Count(e => e == "dance") == 1, $"Dance twice in a row: counted once ({string.Join(", ", r.Events)})");
        }
    }

    // a TV in the living room: Watch (a seat by it, or the use spot): "tv" once
    static void Tv()
    {
        var r = Make("living");
        r.Sim.Sel = 0;
        r.Sim.Act("watch", null, r.Now);
        r.Run(15000);
        Check(r.Events.Count(e => e == "tv") == 1, $"living room TV, Watch: \"tv\" once ({string.Join(", ", r.Events)}{(r.Toasts.Count > 0 ? "; toasts: " + string.Join(" / ", r.Toasts) : "")})");
    }

    // nobody sent: a minute of the squad wandering, nothing counted
    static void Wander()
    {
        foreach (var room in new[] { "living", "kitchen", "backyard" })
        {
            var r = Make(room);
            r.Sim.Sel = null;
            r.Run(60000);
            Check(r.Events.Count == 0, $"{room}: a minute of wandering, nothing counted ({string.Join(", ", r.Events)})");
        }
    }
}
