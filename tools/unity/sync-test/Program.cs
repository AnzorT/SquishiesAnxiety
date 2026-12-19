// dotnet run -c Release --project tools/unity/sync-test
// Two players on one phone (2026-12-19, the user: "make sure that characters, money, achievements, stats, daily
// challenges, furnitures, renovations and minigames data is saved on database for each player separately").
// Backend/SaveSync's merge run as App/SaveSyncHost runs it, the device's PlayerPrefs a dictionary here:
//   leak     before: player B signing in on A's phone took A's achievement counters and game records, and B's first
//            pass sent them to B's account
//   switch   now: the device knows whose its copies are (SaveSync.OthersOnDevice): B's sign-in lets A's go, B's first
//            pass brings B's from B's account and sends none of A's; A back later gets A's again
//   adopt    a device from before owners were kept: its first player keeps what's on it
using System;
using System.Collections.Generic;
using System.Linq;
using SquishSquad.Backend;

static class Program
{
    static int _bad;
    static void Check(bool ok, string what) { if (!ok) _bad++; Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); }

    // the phone (PlayerPrefs) and the accounts (users/{uid}/crib/saves data)
    sealed class Phone { public readonly Dictionary<string, string> Prefs = new Dictionary<string, string>(); }
    static readonly Dictionary<string, Dictionary<string, object>> Accounts = new Dictionary<string, Dictionary<string, object>>();

    const string OwnerKey = "sync.owner", BaseKey = "sync.base.";

    // SaveSyncHost.Own: whose the device's shared copies are; another player's let go (`owners`: false, as before)
    static void SignIn(Phone ph, string uid, bool owners)
    {
        if (!owners) return;
        ph.Prefs.TryGetValue(OwnerKey, out var owner);
        if (SaveSync.OthersOnDevice(owner, uid)) foreach (var k in SaveSync.SharedKeys) ph.Prefs.Remove(k);
        ph.Prefs[OwnerKey] = uid;
    }

    // SaveSyncHost's pass (Merge, Wrote): the account read, the plan, both sides written
    static SaveSync.Plan Pass(Phone ph, string uid, bool first)
    {
        var local = SaveSync.Items.ToDictionary(i => i.Name, i => ph.Prefs.TryGetValue(i.KeyFor(uid), out var v) ? v : "");
        var bases = SaveSync.Items.ToDictionary(i => i.Name, i => ph.Prefs.TryGetValue(BaseKey + uid + "." + i.Name, out var v) ? v : "");
        Accounts.TryGetValue(uid, out var acc);
        var plan = SaveSync.Make(uid, local, bases, acc, first);
        foreach (var kv in plan.ToDevice) ph.Prefs[kv.Key] = kv.Value;
        if (plan.ToAccount.Count > 0) { if (acc == null) Accounts[uid] = acc = new Dictionary<string, object>(); foreach (var kv in plan.ToAccount) acc[kv.Key] = kv.Value; }
        foreach (var kv in plan.Agreed) ph.Prefs[BaseKey + uid + "." + kv.Key] = kv.Value;
        return plan;
    }

    static string Acc(string uid, string name) => Accounts.TryGetValue(uid, out var a) && a.TryGetValue(name, out var v) ? v as string : null;

    static void Run(bool owners)
    {
        Accounts.Clear();
        var ph = new Phone();
        // A plays: 40 squishes, 3 meals counted, a park best, a sleepover record
        SignIn(ph, "A", owners); Pass(ph, "A", true);
        ph.Prefs["ach.counts.v1"] = "feed.meals=3;squish.n=40;";
        ph.Prefs["parkgames.v1.hug"] = "120|4";
        ph.Prefs["sleepover.v1"] = "{\"best\":900}";
        Pass(ph, "A", false);
        Check(Acc("A", "achCounts") == "feed.meals=3;squish.n=40;" && Acc("A", "park_hug") == "120|4", "A's counters and records are on A's account");
        // A signs out, B registers on the same phone
        SignIn(ph, "B", owners);
        var b = Pass(ph, "B", true);
        string bc = Acc("B", "achCounts"), bh = Acc("B", "park_hug"), bs = Acc("B", "sleepover");
        if (!owners)
        {
            Check(bc != null && bc.Contains("squish.n=40"), $"before: B's new account got A's counters ({bc ?? "none"}): the leak");
            return;
        }
        Check(bc == null && bh == null && bs == null, $"B's new account has none of A's ({bc ?? "-"} / {bh ?? "-"} / {bs ?? "-"})");
        Check(!ph.Prefs.ContainsKey("ach.counts.v1") && !ph.Prefs.ContainsKey("parkgames.v1.hug") && !ph.Prefs.ContainsKey("sleepover.v1"), "the phone holds none of A's for B");
        // B plays
        ph.Prefs["ach.counts.v1"] = "squish.n=5;";
        Pass(ph, "B", false);
        Check(Acc("B", "achCounts") == "squish.n=5;", $"B's own counters on B's account ({Acc("B", "achCounts")})");
        Check(Acc("A", "achCounts") == "feed.meals=3;squish.n=40;", "A's account untouched by B");
        // A back on the phone: A's own again, none of B's
        SignIn(ph, "A", owners);
        Pass(ph, "A", true);
        ph.Prefs.TryGetValue("ach.counts.v1", out var ac); ph.Prefs.TryGetValue("parkgames.v1.hug", out var ah); ph.Prefs.TryGetValue("sleepover.v1", out var asl);
        Check(ac == "feed.meals=3;squish.n=40;" && ah == "120|4" && asl == "{\"best\":900}", $"A back: A's counters and records from A's account ({ac} / {ah} / {asl})");
        Check(Acc("A", "achCounts") == "feed.meals=3;squish.n=40;", $"A's account got none of B's ({Acc("A", "achCounts")})");
        // B again on another phone: B's from B's account
        var ph2 = new Phone();
        SignIn(ph2, "B", owners); Pass(ph2, "B", true);
        ph2.Prefs.TryGetValue("ach.counts.v1", out var b2);
        Check(b2 == "squish.n=5;", $"B on a second phone: B's counters ({b2})");
    }

    static int Main()
    {
        Console.WriteLine("leak (before: no owner kept):"); Run(false);
        Console.WriteLine("switch (now):"); Run(true);
        Console.WriteLine("adopt:");
        {
            Accounts.Clear();
            var ph = new Phone();
            ph.Prefs["ach.counts.v1"] = "squish.n=7;";   // (an install from before: no owner)
            SignIn(ph, "A", true); Pass(ph, "A", true);
            Check(Acc("A", "achCounts") == "squish.n=7;" && ph.Prefs[OwnerKey] == "A", "a device from before: its first player keeps what's on it");
            Check(!SaveSync.OthersOnDevice(null, "A") && !SaveSync.OthersOnDevice("A", "A") && SaveSync.OthersOnDevice("A", "B"), "OthersOnDevice: none yet / the same / another");
            Check(!SaveSync.SharedKeys.Any(k => k.Contains("{uid}")) && SaveSync.SharedKeys.Count() == SaveSync.Items.Length - 1, $"SharedKeys: all but the per-player one ({SaveSync.SharedKeys.Count()} of {SaveSync.Items.Length})");
        }
        // (the leak run's own check is the "before" demonstration; it isn't counted as a failure of the fix)
        Console.WriteLine(_bad == 0 ? "sync: all ok" : $"sync: {_bad} failed");
        return _bad;
    }
}
