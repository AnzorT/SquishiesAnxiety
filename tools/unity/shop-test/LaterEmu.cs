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
        public IHttp To; public int Writes, Reads; public bool Off, LoseAnswer;
        public Task<HttpResult> Send(HttpRequest r, CancellationToken c = default)
        {
            if (Off) throw new Exception("no network");
            if (r.Url.EndsWith(":commit")) Interlocked.Increment(ref Writes);
            else if (r.Method == "GET" && r.Url.Contains("/documents/")) Interlocked.Increment(ref Reads);
            return LoseAnswer && r.Url.Contains("squishEnd") ? Lost(r, c) : To.Send(r, c);
        }
        async Task<HttpResult> Lost(HttpRequest r, CancellationToken c) { await To.Send(r, c); throw new Exception("the answer got lost"); }
    }

    static async Task<bool> Refused(Func<Task> f) { try { await f(); return false; } catch (FirestoreException e) { return e.Code == "permission-denied"; } }
    static Dictionary<string, object> F(params (string k, object v)[] kv) => kv.ToDictionary(x => x.k, x => x.v);
    static FieldValue Inc(double n) => FieldValue.Increment(n);

    public static async Task<int> Run(IHttp http, bool on)
    {
        SynchronizationContext.SetSynchronizationContext(null);
        string run = DateTime.UtcNow.Ticks.ToString("x");
        var wire = new Wire { To = http };
        var store = new MemoryAuthStore();
        var fb = new FirebaseClient(FirebaseConfig.Emulator("demo-squish", "127.0.0.1"), store, wire);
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
        async Task Admin(string json, string mask, string doc = null) => await http.Send(new HttpRequest { Method = "PATCH", Url = $"http://127.0.0.1:8080/v1/projects/demo-squish/databases/(default)/documents/{doc ?? path}?updateMask.fieldPaths={mask}", Headers = { ["Authorization"] = "Bearer owner" }, Body = json });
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
        Check(N(feed.Current, "coins") == 500 && wire.Reads == 2, $"  the profile not read again: the server's answer agrees ({wire.Reads - 2} reads)");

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

        feed.Paused = true;
        fb.Data.AddCoinsLater(uid, 1);
        await Task.Delay(500);
        Check(N(await Server(), "coins") == 508, "the app in the background: at once");
        feed.Paused = false;
        await fb.Data.UpdateProfile(uid, F(("coins", Inc(-1))));

        Console.WriteLine("  -- fewer reads");
        await Task.Delay(300);
        await feed.Refresh();
        wire.Writes = wire.Reads = 0;
        fb.Data.AddCoinsLater(uid, 3); _ = fb.Data.MarkSquadSeen(uid, new[] { "1" }); _ = fb.Data.MarkSquadSeen(uid, new[] { "2" }); _ = fb.Data.SetLobbySelected(uid, "1");
        await fb.Data.SaveStack(uid, F(("stack.lv", 1.0)), 90, 20, feed.Current);
        await Task.Delay(300);
        Check(wire.Writes == 1 && wire.Reads == 0, $"a level won takes what waits with it: {wire.Writes} write, {wire.Reads} reads");
        p = await Server();
        Check(N(p, "coins") == 600 && N(feed.Current, "coins") == 600 && N(p, "stack", "lv") == 1 && Prof.List(Prof.At(p, "lobby.seen")).Count == 2 && Prof.Str(Prof.At(p, "lobby.sel")) == "1", "  all of it there");
        // another device's 1,000 coins: the next write's answer doesn't agree, so the profile is read
        await Admin("{\"fields\":{\"coins\":{\"doubleValue\":1600}}}", "coins");
        await fb.Data.AddCoins(uid, 10);
        await Task.Delay(300);
        Check(N(feed.Current, "coins") == 1610, "another device played too: seen with the next write");
        // the server changes something by a call nobody reads after
        ((PollingProfileFeed)feed).SoonMs = 300;
        await Admin("{\"fields\":{\"gems\":{\"integerValue\":\"77\"}}}", "gems");
        wire.Reads = 0;
        try { await fb.Functions.Call("squad", F(("move", "nothing"))); } catch (FunctionsException) { }
        try { await fb.Functions.Call("squad", F(("move", "nothing"))); } catch (FunctionsException) { }
        await Task.Delay(900);
        Check(N(feed.Current, "gems") == 77 && wire.Reads == 1, $"a prize from the server: seen a little after, in {wire.Reads} read");
        wire.Reads = 0;
        try { await fb.Data.CallAndRefresh("squad", F(("move", "nothing"))); } catch (FunctionsException) { }
        await Task.Delay(700);
        Check(wire.Reads == 1, "  read at once by the caller: not a second time");
        // a call while coins wait: read once they're saved
        await Admin("{\"fields\":{\"gems\":{\"integerValue\":\"78\"}}}", "gems");
        fb.Data.AddCoinsLater(uid, 1);
        await feed.Refresh();
        Check(N(feed.Current, "gems") == 77 && N(feed.Current, "coins") == 1611, "coins waiting: an older copy isn't shown over them");
        await fb.Data.SendLater(); await Task.Delay(400);
        Check(N(feed.Current, "gems") == 78 && N(feed.Current, "coins") == 1611, "  saved: then it's read");
        // a write refused together with what waits: what waits still goes
        fb.Data.AddCoinsLater(uid, 5);
        Check(await Refused(() => fb.Data.UpdateProfile(uid, F(("gems", 9999.0)))), "a refused write says so");
        await fb.Data.SendLater(); await Task.Delay(400);
        p = await Server();
        Check(N(p, "coins") == 1616 && N(p, "gems") == 78 && N(feed.Current, "gems") == 78, "  the coins that waited are saved, the phone shows the real gems");
        await fb.Data.UpdateProfile(uid, F(("coins", Inc(-1109)))); await Task.Delay(300);

        Console.WriteLine("  -- the config kept on the phone");
        string[] names = { "foods", "hiddenGames", "levels", "offers", "pricing", "roster", "weather" };
        await Admin("{\"fields\":{\"n\":{\"integerValue\":\"1\"}}}", "n", "config/rev");
        await Admin("{\"fields\":{\"hidden\":{\"arrayValue\":{\"values\":[{\"stringValue\":\"pet\"}]}},\"at\":{\"timestampValue\":\"2027-01-01T00:00:00Z\"},\"x\":{\"doubleValue\":1.5}}}", "hidden", "config/roster");
        await Task.Delay(2500);   // (the function that moves config/rev)
        async Task<(int reads, IDictionary<string, object> roster)> Start()
        {
            var next = new FirebaseClient(FirebaseConfig.Emulator("demo-squish", "127.0.0.1"), store, wire);
            await next.Auth.Start();
            wire.Reads = 0;
            var all = await Task.WhenAll(names.Select(n => next.Data.ReadConfig(n)));
            return (wire.Reads, all[5]);
        }
        var s1 = await Start(); var s2 = await Start();
        Check(s1.reads == 8 && s2.reads == 1, $"the first start reads {s1.reads}, the next {s2.reads}");
        Check(Prof.Str(Prof.List(Prof.Get(s2.roster, "hidden"))[0]) == "pet", "  the same config");
        await Admin("{\"fields\":{\"hidden\":{\"arrayValue\":{\"values\":[{\"stringValue\":\"fruit\"}]}}}}", "hidden", "config/roster");
        await Task.Delay(2500);
        var s3 = await Start();
        Check(s3.reads == 8 && Prof.Str(Prof.List(Prof.Get(s3.roster, "hidden"))[0]) == "fruit", "changed in the console: the next start has it");
        // (as it was: the other emulator tests open chests)
        foreach (var d in new[] { "roster", "rev" }) await http.Send(new HttpRequest { Method = "DELETE", Url = "http://127.0.0.1:8080/v1/projects/demo-squish/databases/(default)/documents/config/" + d, Headers = { ["Authorization"] = "Bearer owner" } });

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

        Console.WriteLine("  -- Squish Time's coins, checked by the server");
        string dir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "squish-" + run);
        System.IO.Directory.CreateDirectory(dir);
        string file = System.IO.Path.Combine(dir, "squish-" + uid + ".json");
        var data = fb.Data;
        int errors = 0;
        data.VisitsDir = dir; data.RetryMs = 500; data.CoinsRefused = () => errors++;
        SquishVisit Play(double seconds, double coins, int boost = 1) { var z = data.BeginVisit(uid); for (double t = 0; t < seconds * 1000; t += 20) z.Tick(20, boost); z.Coins = coins; return z; }
        double had = N(await Server(), "coins");
        var ended = data.EndVisit(Play(4, 20));
        Check(N(feed.Current, "coins") == had + 20, "20 coins in 4 s: shown at once");
        await ended; await Task.Delay(400);
        p = await Server();
        Check(N(p, "coins") == had + 20 && N(feed.Current, "coins") == had + 20 && errors == 0, "  added by the server");
        await data.EndVisit(Play(4, 90, 4)); await Task.Delay(300);
        Check(N(await Server(), "coins") == had + 110 && errors == 0, "90 in 4 s with x4: added");
        await data.EndVisit(Play(4, 90)); await Task.Delay(400);
        Check(N(await Server(), "coins") == had + 110 && N(feed.Current, "coins") == had + 110 && errors == 1, "90 in 4 s without it: none of them, an error, the phone shows the real coins");
        await data.EndVisit(Play(1, 50000)); await Task.Delay(300);
        await data.EndVisit(Play(1, 300, 9)); await Task.Delay(300);
        await data.EndVisit(Play(1800, 9000)); await Task.Delay(300);
        Check(N(await Server(), "coins") == had + 110 && errors == 4, "50,000 in a second, a x9, half an hour on an account a minute old: refused");
        errors = 0;
        // the server has it, the phone doesn't know
        wire.LoseAnswer = true;
        await data.EndVisit(Play(1, 10)); wire.LoseAnswer = false;
        Check(System.IO.File.Exists(file), "the answer lost: kept in the file");
        await Task.Delay(1800);
        Check(N(await Server(), "coins") == had + 120 && errors == 0 && !System.IO.File.Exists(file), "  sent again: paid once");
        // no network, and the app closed
        wire.Off = true;
        await data.EndVisit(Play(1, 10)); data.RetryMs = 600000;
        var playing = Play(1, 7); data.KeepVisit(playing); await Task.Delay(300);
        wire.Off = false;
        var later = new FirebaseClient(FirebaseConfig.Emulator("demo-squish", "127.0.0.1"), store, wire);
        await later.Auth.Start();
        later.Data.VisitsDir = dir;
        await later.Data.SendVisits(uid);
        Check(N(await Server(), "coins") == had + 137 && !System.IO.File.Exists(file), "no network, then the app killed in the middle of another: both there at the next start");
        // a chest bought at once
        data.RetryMs = 500;
        await Task.Delay(2000);
        had = N(await Server(), "coins");
        _ = data.EndVisit(Play(1, 9));
        try { await fb.Functions.Call("squad", F(("move", "nothing"))); } catch (FunctionsException) { }
        Check(N(await Server(), "coins") == had + 9, "a call right after: waits for the coins");
        // he took back more than there was
        await data.EndVisit(Play(1, -4)); await data.SendLater();
        Check(N(await Server(), "coins") == had + 5, "less than nothing (he got angry in the next part): taken");
        Check(await Refused(() => fb.Firestore.Update(path, F(("squishPaid", FieldValue.Delete)))), "the app can't touch what's been paid");
        await Task.Delay(400);
        await fb.Data.UpdateProfile(uid, F(("coins", Inc(530 - N(await Server(), "coins"))))); await feed.Refresh();
        System.IO.Directory.Delete(dir, true);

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
