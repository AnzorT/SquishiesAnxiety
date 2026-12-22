// `gather` (2026-12-22): who lives in the house and sending them to a room (House/HouseGather.cs), off Unity.
//   dotnet run -c Release --project tools/unity/house-test -- gather
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.House;

static class GatherCheck
{
    static int _bad;
    static void Check(bool ok, string what) { if (!ok) _bad++; Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); }

    public static int Run()
    {
        _bad = 0;
        var d = Program.Data(); var walk = File.ReadAllText(Path.Combine(Program.Res, "walk.json"));
        var fx = (JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Program.Repo, "tools/unity/house/fixtures", "lv12.json")));
        var keys = d.Roster.Where(c => c.Truthy("art")).Select(c => c.Str("key")).ToList(); var owned = Enumerable.Range(0, 40).ToList();
        HouseCreatures Open(string json, List<int> own, int level)
        {
            var hs = new HouseSave(d); hs.Load(json, level, own, "living");
            var sim = new HouseCreatures(hs, new HouseWalk(walk)); sim.SetMoves(walk);
            var rnd = new Random(7); sim.Rand = () => rnd.NextDouble(); sim.Init(0, "living"); return sim;
        }
        int lv = (int)fx.Obj("profile").Num("level"); double now = 0;
        void Tick(HouseCreatures m, double ms) { for (double t = 0; t < ms; t += 50) { now += 50; m.Tick(now); } }

        var s = Open(fx["house"] as string, owned, lv);
        Check(s.Cs.Count == 4, "never gathered: 4 live here, as before");
        s.SyncSave(); Check(!s.S.ToJson().Contains("\"crew\""), "  and the save has no crew");
        string best = s.S.IsOpen("dance") ? "dance" : "kitchen";
        var pick = s.Cs.Select(c => c.Key).Concat(keys).Distinct().Take(30).ToList();
        Check(s.Gather(new List<string>(), best) == HouseCreatures.GatherResult.Nobody, "nobody picked: nothing");
        Check(s.Gather(pick, "beach") == HouseCreatures.GatherResult.Locked && s.Cs.Count == 4, "the beach at level " + lv + ": locked, nobody moved");
        Check(s.Gather(pick, best) == HouseCreatures.GatherResult.Ok && s.Cs.Count == 30, "30 sent to the " + best);
        s.Enter(best, null, null, now);
        Check(s.Vis.Count == 30 && s.Vis.All(c => c.Room == best), "  all 30 are there");
        double near = double.MaxValue; for (int i = 0; i < 30; i++) for (int j = 0; j < i; j++) near = Math.Min(near, Math.Sqrt(Math.Pow(s.Vis[i].X - s.Vis[j].X, 2) + Math.Pow(s.Vis[i].Y - s.Vis[j].Y, 2)));
        Check(near > 3, $"  nobody on top of another (nearest two {near:0.0} px)");
        Check(s.Gather(new List<string> { keys.First(k => !pick.Contains(k)) }, "living") == HouseCreatures.GatherResult.Full && s.Cs.Count == 30, "a 31st: full, nobody moved");

        var live = new List<HouseCreature>(); var none = new List<HouseCreature>();
        s.LiveOnes(4, none, live); Check(live.Count == 4 && live.Distinct().Count() == 4, "a crowd: 4 on live rigs");
        var was = live.ToList(); s.LiveOnes(4, was, live); Check(live.All(was.Contains), "  the same 4 while nothing changes");
        int still = Enumerable.Range(0, 30).First(i => !was.Contains(s.Vis[i])); s.TapCreature(still, now); s.LiveOnes(4, was, live);
        Check(live.Contains(s.Vis[still]) && live.Count == 4 && live.Count(was.Contains) == 3, "  one tapped: live, in place of one of them");
        s.TapCreature(still, now);
        var busy = s.Vis.First(c => !was.Contains(c)); busy.Mode = "eat"; busy.EatEnd = 0; s.LiveOnes(4, was, live); Check(live.Contains(busy), "  one eating: live");
        s.OnRig(busy, "idle", now); Check(busy.Mode == "free", "  a meal ends on the move's end");
        s.Act("party", null, now); Check(s.Vis.All(c => c.Mode == "dance"), "a party: all 30 dance");
        s.LiveOnes(4, was, live); Check(live.All(was.Contains), "  with the same 4 live"); s.EndParty(now);

        s.Enter(best, null, null, now); s.NeedRate = 0;
        var last = s.Vis.ToDictionary(c => c, c => c.SayAt); foreach (var c in s.Vis) c.N["h"] = 5;
        int says = 0, most = 0; var at = new List<double>();
        for (int k = 0; k < 4800; k++) { now += 50; s.Tick(now); foreach (var c in s.Vis) if (c.SayAt != last[c]) { last[c] = c.SayAt; says++; at.Add(now); } most = Math.Max(most, at.Count(t => t > now - 10000)); }
        Check(says >= 30 && most <= 8, $"30 hungry ones: {says} bubbles in 4 minutes, at most {most} in any 10 s");
        Check(s.Vis.All(c => !double.IsNaN(c.X) && c.X > 0 && c.X < 852), "  and all still on the floor");

        s.SyncSave(); var json = s.S.ToJsonKeepingUnknown();
        var r = Open(json, owned, lv);
        Check(r.Cs.Select(c => c.Key).SequenceEqual(s.Cs.Select(c => c.Key)) && r.Cs.All(c => c.Room == best), "saved and opened again: the same 30, still in the " + best);
        Check(r.S.ToJsonKeepingUnknown().Contains("\"crew\""), "  the list kept");
        string gone = r.Cs[0].Key; r.Cs[0].N["h"] = 12;
        Check(r.MoveOut(new List<string> { gone, "nobody" }) == 1 && r.Cs.Count == 29, "one moves out");
        r.Enter(best, null, null, now); Check(r.Vis.Count == 29, "  gone from the room"); r.SyncSave();
        var q = Open(r.S.ToJsonKeepingUnknown(), owned, lv); Check(q.Cs.Count == 29 && q.Cs.All(c => c.Key != gone), "  still out when opened again");
        Check(Math.Abs(q.NeedOf(gone, "h") - 12) < 0.2, "  its needs kept");
        Check(q.MoveOut(q.Cs.Select(c => c.Key).ToList()) == 28 && q.Cs.Count == 1, "everyone moves out: one stays");

        // the beach: a visit, everyone back where they came from
        var H = (JObj)HouseJson.Parse(json); H.Ensure("open")["beach"] = 1.0; var b = Open(HouseJson.Stringify(H), owned, 30);
        Check(b.Gather(pick, "beach") == HouseCreatures.GatherResult.Ok, "all 30 to the beach"); b.Enter("beach", null, null, now); Check(b.Vis.Count == 30, "  all there"); Tick(b, 20000);
        b.Enter(best, null, null, now); Check(b.Vis.Count == 30, "  back to the " + best + ": all 30 come home");
        var few = pick.Take(12).ToList(); b.Gather(few, best); b.Gather(few, "living"); b.Enter("living", null, null, now); Check(b.Vis.Count == 12 && b.Cs.Count(c => c.Room == best) == 18, "12 sent to the living room, 18 stay");
        Console.WriteLine(_bad == 0 ? "gather: all ok" : $"gather: {_bad} failed");
        return _bad;
    }
}
