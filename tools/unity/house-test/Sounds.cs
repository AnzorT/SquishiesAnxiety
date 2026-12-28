// The house's sounds (House/View/HouseSfx.cs, 2026-12-28) on the real squad's simulation:
//   dotnet run -c Release --project tools/unity/house-test -- sounds
// what a friend's doing starts its loop once and stops it after; a room's ambience follows the room; a game over the house
// silences it all; steps and bites keep their pace; a need falling low or filled is said once; no memory a frame.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.Audio;
using SquishSquad.House;

static partial class Program
{
    sealed class HeardLoop : ISndLoop { public string N; public List<HeardLoop> On; public void SetRate(double r) { } public void SetVolume(double v) { } public void Stop() => On.Remove(this); }

    static int HouseSounds()
    {
        int bad = 0; void Ok(bool ok, string what) { if (!ok) bad++; Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); }
        var on = new List<HeardLoop>(); var played = new List<string>();
        Snd.LoopFn = (n, v, r) => { var h = new HeardLoop { N = n, On = on }; on.Add(h); return h; };
        Snd.PlayFn = (n, d, r, v) => played.Add(n);
        string Loops() => string.Join(" ", on.Select(l => l.N).OrderBy(x => x, StringComparer.Ordinal));
        int Count(string n) => played.Count(p => p == n);

        var hs = new HouseSave(Data()); hs.Load(null, 9, new List<int>(), "bathroom");
        var sim = new HouseCreatures(hs, new HouseWalk(File.ReadAllText(Path.Combine(Res, "walk.json")))); sim.Init(0, "bathroom");
        var c = sim.Cs[0]; sim.Vis = new List<HouseCreature> { c }; sim.Sel = null; c.Moving = false; c.Mode = "free"; c.RoomMove = c.NeedMove = null;
        c.N["h"] = c.N["c"] = c.N["e"] = 80; foreach (var o in sim.Cs) if (o != c) o.N = new Dictionary<string, double>(c.N);
        var s = new HouseSfx(sim); double now = 1000;
        void Run(double ms, bool still = false) { for (double e = now + ms; now < e; now += 16) s.Update(now, still); }

        Run(500); Ok(Loops() == "amb/bathroom", "the bathroom: its ambience alone (" + Loops() + ")");
        Ok(played.Count == 0, "nothing else on opening");
        c.Mode = "shower"; Run(500); Ok(Loops() == "amb/bathroom house/shower", "showering (" + Loops() + ")");
        s.Hush(); Ok(on.Count == 0, "a game over the house: silent");
        Run(100); Ok(Loops() == "amb/bathroom house/shower", "back in the house: again");
        Run(100, still: true); Ok(Loops() == "amb/bathroom", "the Catalog over the room: the shower stops");
        c.Mode = "free"; c.RoomMove = "brush"; Run(100); Ok(Loops() == "amb/bathroom house/brush", "brushing");
        c.RoomMove = null; hs.Cur = "bedroom"; c.Mode = "nap"; Run(100); Ok(Loops() == "amb/bedroom house/snore" && Count("house/roomEnter") == 1, "the bedroom, asleep (" + Loops() + ")");
        c.Mode = "free"; c.NeedMove = "idle_yawn"; Run(3000); Ok(Count("house/yawn") == 1, "one yawn"); c.NeedMove = null; Run(50); c.NeedMove = "idle_yawn"; Run(50); Ok(Count("house/yawn") == 2, "and the next"); c.NeedMove = null;
        c.Mode = "eat"; Run(3000); Ok(Count("house/eat") >= 3 && Count("house/eat") <= 4, "bites, about one a second: " + Count("house/eat")); c.Mode = "free";
        c.Moving = true; Run(1000); Ok(Count("house/step") == 0, "a friend wandering: no steps"); sim.Sel = c.Id; Run(1000); Ok(Count("house/step") >= 3 && Count("house/step") <= 4, "the picked one: " + Count("house/step")); c.Moving = false;
        c.N["h"] = 20; Run(5000); Ok(Count("house/needAlert") == 1, "a need falls low: said once"); c.N["h"] = 100; Run(5000); Ok(Count("house/needFilled") == 1, "filled: said once");
        sim.Vacs["v"] = new HouseVac("v", "v"); Run(2000); Ok(Loops() == "amb/bedroom house/vacLoop" && Count("house/vacOut") == 1, "the vacuum out"); sim.Vacs.Clear(); Run(100); Ok(Loops() == "amb/bedroom" && Count("house/vacDock") == 1, "and docked");
        hs.Cur = "movie"; Run(100); Ok(on.Count == 0, "the movie room: its show only");
        hs.Cur = "bedroom"; Run(2000); long a = GC.GetAllocatedBytesForCurrentThread(); Run(16000); a = GC.GetAllocatedBytesForCurrentThread() - a; Ok(a < 200, "memory over 1,000 frames: " + a + " bytes");
        s.Hush(); Console.WriteLine(bad == 0 ? "house sounds: all ok" : "house sounds: " + bad + " wrong");
        return bad == 0 ? 0 : 1;
    }
}
