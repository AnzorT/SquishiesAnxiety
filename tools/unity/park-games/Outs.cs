// `outs` (2026-12-24, the user: only Snack Shack, Fruits and Pet Shop are in the game): each park game opened and played by
// the bot for 60 s at level 1 and at level 40 (Hug It Out's room is full there: 20 squishies), a few seeds, without
// drawing: no exception, and every creature its keys and pictures name is one that's out (ParkRoster.InGames, which
// Screens/RosterConfig sets in Unity).
//   RIGS=0 dotnet run -c Release --project tools/unity/park-games -- outs [game ...]
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SquishSquad.Games.Park;

static partial class Program
{
    static int Outs(string[] games)
    {
        Environment.SetEnvironmentVariable("RIGS", "0");
        int bad = 0;
        // every creature's key, before the hook leaves any out
        var hook = ParkRoster.InGames; ParkRoster.InGames = null; var all = new HashSet<string>(ParkRoster.Keys); ParkRoster.InGames = hook;
        foreach (var id in games.Length > 0 ? games : ParkGames.Ids)
        {
            var seen = new HashSet<string>(); int most = 0; string err = null;
            foreach (int level in new[] { 1, 40 }) for (int seed = 1; seed <= 3 && err == null; seed++)
            {
                try
                {
                    _now = 1000; _next = 0; int sd = seed;
                    var g = ParkGames.Make(id);
                    foreach (var p in g.Pictures) See(p.Split('/').Last().Split('-')[0], all, seen);
                    var v = new ParkGameView(g, W, H, () => _now) { Seed = () => sd };
                    v.Open(); Now(g, all, seen);
                    v.Play(); v.Run.Level = level;
                    var rng = new Random(seed);
                    for (int f = 0; f < 3600 && !v.Run.Over; f++) { Frames(v, 1); Bot(id, g, v, rng, f, true); v.Run.Hearts = Math.Max(v.Run.Hearts, 3); if (f % 20 == 0) most = Math.Max(most, Now(g, all, seen)); }
                }
                catch (Exception e) { err = $"level {level} seed {seed}: {e.GetType().Name} {e.Message} {e.StackTrace?.Split('\n')[0].Trim()}"; }
            }
            var not = seen.Where(k => !InGame.Key(k)).ToList();
            if (err != null || not.Count > 0 || seen.Count == 0) bad++;
            Console.WriteLine($"{(err == null && not.Count == 0 && seen.Count > 0 ? "ok  " : "BAD ")} {id}: {seen.Count} squishies, up to {most} at once{(not.Count > 0 ? ", not out: " + string.Join(" ", not) : "")}{(err != null ? ", " + err : "")}");
        }
        Console.WriteLine(bad == 0 ? "outs: all ok" : $"outs: {bad} failed");
        return bad == 0 ? 0 : 1;
    }

    static void See(string k, HashSet<string> all, HashSet<string> seen) { if (k != null && all.Contains(k)) seen.Add(k); }

    // the creatures' keys in the game's own fields (a Key, or a list of things with one); how many at once
    static int Now(object g, HashSet<string> all, HashSet<string> seen)
    {
        const BindingFlags F = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int most = 0;
        void One(object o) { if (o is string s) See(s, all, seen); else if (o != null) foreach (var n in new[] { "Key", "Opts" }) { var x = o.GetType().GetField(n, F)?.GetValue(o); if (x is string k) See(k, all, seen); else if (x is string[] ks) foreach (var q in ks) See(q, all, seen); } }
        foreach (var f in g.GetType().GetFields(F))
        {
            var o = f.GetValue(g);
            if (o is IList l) { foreach (var x in l) One(x); if (l.Count > 0 && !(l[0] is string)) if (l[0]?.GetType().GetField("Key", F) != null) most = Math.Max(most, l.Count); }
            else One(o);
        }
        return most;
    }
}
