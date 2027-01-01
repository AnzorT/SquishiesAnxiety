// The saves that wait (Backend/UserDataLater.cs) and the coins' daily limit (firestore.rules coinsOk) against the Firebase
// Local Emulator Suite (auth, firestore, functions; local only):
//   dotnet run -c Release --project tools/unity/shop-test -- lateremu        the rules as they are (coinLimitOn: false)
//   dotnet run -c Release --project tools/unity/shop-test -- lateremu on     the emulators' copy with coinLimitOn: true
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SquishSquad.Backend;
using SquishSquad.Screens;

static class LaterEmu
{
    static int pass, fail;
    static void Check(bool ok, string what) { if (ok) pass++; else fail++; Console.WriteLine($"  {(ok ? "ok  " : "FAIL")} {what}"); }

    // counts the writes and reads, and can lose the network
    sealed class Wire : IHttp
    {
        public IHttp To; public int Writes, Reads; public bool Off;
        public Task<HttpResult> Send(HttpRequest r, CancellationToken c = default)
        {
            if (Off) throw new Exception("no network");
            if (r.Url.EndsWith(":commit")) Interlocked.Increment(ref Writes);
            else if (r.Method == "GET" && r.Url.Contains("/documents/")) Interlocked.Increment(ref Reads);
            return To.Send(r, c);
        }
    }

    static async Task<bool> Refused(Func<Task> f) { try { await f(); return false; } catch (FirestoreException e) { return e.Code == "permission-denied"; } }
    static Dictionary<string, object> F(params (string k, object v)[] kv) => kv.ToDictionary(x => x.k, x => x.v);
    static FieldValue Inc(double n) => FieldValue.Increment(n);

    public static async Task<int> Run(IHttp http, bool on)
    {
        SynchronizationContext.SetSynchronizationContext(null);
        string run = DateTime.UtcNow.Ticks.ToString("x");
        var wire = new Wire { To = http };
        var fb = new FirebaseClient(FirebaseConfig.Emulator("demo-squish", "127.0.0.1"), new MemoryAuthStore(), wire);
        fb.Data.Log = s => Console.WriteLine("       log: " + s);
        await fb.Auth.Start();
        var u = await fb.Auth.RegisterWithEmail($"unity-later-{run}@example.com", "secret12");
        string uid = u.Uid, path = "users/" + uid;
        await fb.Data.CreateUserProfile(uid, $"unity-later-{run}@example.com", 20, "Ana");
        var feed = fb.Data.SubscribeToUserProfile(uid, TimeSpan.FromMinutes(10));
        for (int i = 0; i < 50 && !feed.Loaded; i++) await Task.Delay(100);
        async Task<IDictionary<string, object>> Server() => await fb.Data.GetProfile(uid);
        double N(IDictionary<string, object> p, params string[] ks) { object o = p; foreach (var k in ks) o = Prof.Get(Prof.Map(o), k); return Prof.Num(o); }
        // (the server's own hand: what the rules don't let the app write)
        async Task Admin(string json, string mask) => await http.Send(new HttpRequest { Method = "PATCH", Url = $"http://127.0.0.1:8080/v1/projects/demo-squish/databases/(default)/documents/{path}?updateMask.fieldPaths={mask}", Headers = { ["Authorization"] = "Bearer owner" }, Body = json });
        Task Counted(DateTime at, double n) => Admin("{\"fields\":{\"earn\":{\"mapValue\":{\"fields\":{\"at\":{\"timestampValue\":\"" + at.ToString("yyyy-MM-ddTHH:mm:ssZ") + "\"},\"n\":{\"doubleValue\":" + n + "}}}}}}", "earn");

        Console.WriteLine("  -- squishing");
        wire.Writes = wire.Reads = 0;
        for (int i = 1; i <= 200; i++)
        {
            fb.Data.RecordPress(uid, "1", i == 50 ? 9000 : 400);
            fb.Data.Later(uid, F(("daily", F(("squish", (double)i))), ("pxp", Inc(1))));
            fb.Data.AddCoinsLater(uid, 3);
        }
        fb.Data.AddCoinsLater(uid, -100);   // (he got angry)
        Check(N(feed.Current, "coins") == 500 && N(feed.Current, "stats", "presses") == 200, "200 squishes: the player sees their 500 coins at once");
        Check(wire.Writes == 0 && N(await Server(), "coins") == 0, "  nothing sent yet");
        await fb.Data.SendLater();
        var p = await Server();
        Check(wire.Writes == 1, $"  then one write ({wire.Writes}; 600 before)");
        Check(N(p, "coins") == 500 && N(p, "totalEarned") == 500, "  the coins and the total earned");
        Check(N(p, "stats", "presses") == 200 && N(p, "stats", "longestHoldMs") == 9000 && N(p, "stats", "playTime", "1") == 199 * 400 + 9000 && N(p, "xp", "1") == 200, "  the presses, the longest hold, the play time, his XP");
        Check(N(p, "daily", "squish") == 200 && N(p, "pxp") == 200, "  the daily goals and the player's XP");
        Check(N(p, "earn", "n") == 500, "  counted toward the day");
        await Task.Delay(400);
        Check(N(feed.Current, "coins") == 500 && feed.Current.ContainsKey("earn"), "  the profile re-read after it");

        Console.WriteLine("  -- when it's sent");
        fb.Data.LaterMs = 600;
        fb.Data.AddCoinsLater(uid, 5);
        await Task.Delay(1500);
        Check(N(await Server(), "coins") == 505, "by itself, after the wait");
        fb.Data.LaterMs = 600000;
        fb.Data.AddCoinsLater(uid, 5);
        fb.Data.Later(uid, F(("daily", F(("squish", 201.0)))));
        await fb.Data.UpdateProfile(uid, F(("daily", F(("squish", 300.0))), ("coins", Inc(-10))));
        p = await Server();
        Check(N(p, "coins") == 500 && N(p, "daily", "squish") == 300, "before any other write, in the order they were made");
        fb.Data.AddCoinsLater(uid, 7);
        try { await fb.Functions.Call("squad", F(("move", "nothing"))); } catch (FunctionsException) { }
        Check(N(await Server(), "coins") == 507, "before a call to the server (a chest bought with coins just earned)");

        Console.WriteLine("  -- no network");
        wire.Off = true;
        fb.Data.AddCoinsLater(uid, 20); fb.Data.RecordPress(uid, "1", 12000);
        await fb.Data.SendLater();
        fb.Data.AddCoinsLater(uid, 3);
        Check(N(feed.Current, "coins") == 530, "the coins stay on screen");
        wire.Off = false; wire.Writes = 0;
        await fb.Data.SendLater();
        p = await Server();
        Check(N(p, "coins") == 530 && N(p, "stats", "longestHoldMs") == 12000 && wire.Writes == 1, "back: all of it in one write, nothing lost");

        Console.WriteLine("  -- the day's count");
        await Counted(DateTime.UtcNow.AddHours(-23), 99990);
        await feed.Refresh();
        await fb.Data.SaveStack(uid, F(("stack.lv", 2.0)), 90, 0, feed.Current);
        p = await Server();
        Check(N(p, "stack", "lv") == 2 && N(p, "coins") == 530, "past the day's limit: the level is kept, its coins aren't");
        await Counted(DateTime.UtcNow.AddHours(-25), 99990);
        await feed.Refresh();
        await fb.Data.AddCoins(uid, 90);
        p = await Server();
        Check(N(p, "coins") == 620 && N(p, "earn", "n") == 90, "the next day: counted from nothing again");
        await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => fb.Data.AddCoins(uid, 1)));
        p = await Server();
        Check(N(p, "coins") == 630 && N(p, "earn", "n") == 100, "ten at the same moment: all ten");

        Console.WriteLine("  -- a cheat, writing to the database itself");
        var fs = fb.Firestore;
        Check(await Refused(() => fs.Update(path, F(("coins", 1000000.0)))), "a million coins: refused");
        Check(await Refused(() => fs.Update(path, F(("coins", Inc(1000000)), ("earn.n", Inc(1000000))))), "a million, counted: refused");
        Check(await Refused(() => fs.Update(path, F(("coins", Inc(50000)), ("earn.n", Inc(10))))), "more than they counted: refused");
        Check(await Refused(() => fs.Update(path, F(("earn.n", 0.0)))), "the count put back to 0: refused");
        Check(await Refused(() => fs.Update(path, F(("earn", FieldValue.Delete)))), "the count taken out: refused");
        Check(await Refused(() => fs.Update(path, F(("earn", F(("at", FieldValue.ServerTimestamp), ("n", 0.0)))))), "a new day begun early: refused");
        Check(await Refused(() => fs.Update(path, F(("earn.at", DateTime.UtcNow.AddYears(-1))))), "its start moved to last year: refused");
        Check(await Refused(() => fs.Update(path, F(("coins", double.NaN)))), "not a number: refused");
        Check(await Refused(() => fs.Update(path, F(("coins", "lots")))), "a word: refused");
        bool old = await Refused(() => fs.Update(path, F(("coins", Inc(90)), ("totalEarned", Inc(90)))));
        Check(old == on, on ? "the limit on: coins without the count (an old version's): refused" : "the limit off: an old version's coins still go in");
        Check(!await Refused(() => fs.Update(path, F(("coins", Inc(-50))))), "spending is free");
        Check(!await Refused(() => fs.Update(path, F(("nickname", "Ana B")))), "other writes too");

        Console.WriteLine("  -- new accounts, and another one on the phone");
        var c0 = await fb.Auth.GetIdToken();
        fb.Data.AddCoinsLater(uid, 40);
        fb.Auth.SignOut();
        var v = await fb.Auth.RegisterWithEmail($"unity-later2-{run}@example.com", "secret12");
        Check(await Refused(() => fs.Set("users/" + v.Uid, F(("coins", 1000000.0)))), "an account made with a million coins: refused");
        await fb.Data.CreateUserProfile(v.Uid, $"unity-later2-{run}@example.com", 20, "Ben");
        await fb.Data.SendLater();
        Check(N(await fb.Data.GetProfile(v.Uid), "coins") == 0, "the last player's waiting coins don't go to this one");
        Console.WriteLine($"  {pass} ok, {fail} failed");
        return fail == 0 ? 0 : 1;
    }
}
