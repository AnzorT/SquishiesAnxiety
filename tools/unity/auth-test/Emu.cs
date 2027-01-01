// The start-up screens' logic against the Firebase Local Emulator Suite (tools/unity/backend/start-emulators.sh:
// auth 9099, firestore 8080, functions 5001, project demo-squish). Every request goes through LocalOnly, which refuses
// anything but 127.0.0.1 / localhost: this can never reach the live project.
//
//   A guest made, the start's answers refused and taken (functions/start.js), the squad they get, what the player can't change
//   themselves, a second start; Google Play Games: what's sent, a guest kept with it, an account that has a squad already
//   (Google itself is played by a stand-in here); HudValues: the new profile as the menu shows it.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SquishSquad.Backend;
using SquishSquad.Menu;
using SquishSquad.Screens;
using SquishSquad.Ui.Screens;

static class Emu
{
    sealed class LocalOnly : IHttp
    {
        readonly IHttp inner = new HttpClientHttp(TimeSpan.FromSeconds(30));
        public int Requests;
        public Task<HttpResult> Send(HttpRequest r, CancellationToken cancel = default)
        {
            var u = new Uri(r.Url);
            if (!(u.Host == "127.0.0.1" || u.Host == "localhost") || u.Scheme != "http") throw new InvalidOperationException("refusing a non-emulator request: " + r.Url);
            Interlocked.Increment(ref Requests);
            return inner.Send(r, cancel);
        }
    }

    static int pass, fail;
    static readonly List<string> Failures = new List<string>();
    static void Check(bool ok, string what)
    {
        if (ok) pass++; else { fail++; Failures.Add(what); }
        Console.WriteLine($"  {(ok ? "ok  " : "FAIL")} {what}");
    }

    static string Host => Environment.GetEnvironmentVariable("EMULATOR_HOST") ?? "127.0.0.1";

    public static async Task<int> Run()
    {
        SynchronizationContext.SetSynchronizationContext(null);
        Roster.ReadText = n => System.IO.File.Exists(Program.Res(n + ".json")) ? System.IO.File.ReadAllText(Program.Res(n + ".json")) : null;
        var http = new LocalOnly();
        var cfg = FirebaseConfig.Emulator("demo-squish", Host);
        var store = new MemoryAuthStore();
        var fb = new FirebaseClient(cfg, store, http);
        var states = new List<AuthUser>();
        fb.Auth.AuthStateChanged += u => states.Add(u);
        await fb.Auth.Start();
        Console.WriteLine("a guest starts:");
        Check(states.Count == 1 && states[0] == null, "nobody yet");
        var u = await fb.Auth.SignInAnonymously();
        Check(!string.IsNullOrEmpty(u.Uid) && u.Email == null && !u.Saved && states.Last()?.Uid == u.Uid, "a guest's account, no email, not saved");
        Check(await fb.Data.GetProfile(u.Uid) == null, "no squad yet");
        int y = DateTime.UtcNow.Year;
        async Task<string> Try(string b, string n, string f) => await fb.Data.StartGame(b, n, f);
        Check(await Try("2015-02-30", "Mia", "3") == "birthday" && await Try($"{y + 2}-01-01", "Mia", "3") == "birthday" && await Try("1850-01-01", "Mia", "3") == "birthday", "days nobody was born on: refused");
        Check(await Try("2015-06-14", "sh1t", "3") == "nickname" && await Try("2015-06-14", "x", "3") == "nickname", "a rude name, a short one: refused");
        var firsts = Roster.All.Where(c => Buddy.Firsts.Contains(c.Key)).ToList();
        Check(firsts.Count == 9, "nine first friends");
        string legend = Roster.All.First(c => c.Key == "bunbun").Id;
        Check(await Try("2015-06-14", "Mia", legend) == "friend" && await Try("2015-06-14", "Mia", "nope") == "friend", "a Legendary, or nobody, as a first friend: refused");
        Check(await fb.Data.GetProfile(u.Uid) == null, "still nothing made");
        // every one of the nine, each by a guest of their own
        foreach (var c in firsts)
        {
            var g = new FirebaseClient(cfg, new MemoryAuthStore(), http);
            var gu = await g.Auth.SignInAnonymously();
            var err = await g.Data.StartGame("2000-01-31", "LuckyJam", c.Id);
            var q = await g.Data.GetProfile(gu.Uid);
            var owned = (q?["ownedIds"] as IEnumerable<object>)?.Select(o => o.ToString()).ToList();
            Check(err == null && owned != null && owned.Contains(c.Id) && owned.Count == 2 && (q["lobby"] as IDictionary<string, object>)?["sel"]?.ToString() == c.Id, c.Name + ": in the squad and in use, err " + (err ?? "none"));
        }
        var dog = firsts.First(c => c.Key == "biscuit");
        Check(await Try("2015-06-14", " Zoomy ", dog.Id) == null, "Biscuit, and Zoomy: in");
        var prof = await fb.Data.GetProfile(u.Uid);
        Check((string)prof["birthday"] == "2015-06-14" && (string)prof["nickname"] == "Zoomy" && !prof.ContainsKey("email"), "the profile: birthday, nickname, no email");
        Check(AppStage.Asks(u, prof) == AppStage.Ask.Nothing && Birthday.Of(prof).HasValue, "nothing more is asked");
        var hud = HudValues.FromProfile(prof);
        Console.WriteLine($"       the menu: level {hud.Level}, {hud.Coins} coins, {hud.Gems} gems");
        Check(hud.Level == 1 && hud.Gems > 0, "the menu's numbers");
        Check(await Try("1990-01-01", "Other", legend) == null && (string)(await fb.Data.GetProfile(u.Uid))["birthday"] == "2015-06-14", "started again: nothing changes");
        bool held = false;
        try { await fb.Firestore.Update("users/" + u.Uid, new Dictionary<string, object> { { "birthday", "1990-01-01" } }); } catch (Exception) { held = true; }
        Check(held, "the birthday can't be changed by the player");
        bool sale = false;
        try { await fb.Firestore.Update("users/" + u.Uid, new Dictionary<string, object> { { "bday", new Dictionary<string, object> { { "until", 9e15 } } } }); } catch (Exception) { sale = true; }
        Check(sale, "nor the half price switched on");
        var gift = await fb.Functions.Call("squad", new Dictionary<string, object> { { "move", "birthday" }, { "tzOffsetMinutes", 0.0 } });
        Check(Json.Str(gift, "error") == "no_present", "no present on a squad's first day: " + Json.Str(gift, "error"));

        // their birthday, a month on (the squad's first day and the birthday moved back by the emulator's admin)
        Console.WriteLine("the birthday present:");
        string born = "2015-" + DateTime.Now.ToString("MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var moved = await http.Send(new HttpRequest
        {
            Method = "PATCH",
            Url = $"http://{Host}:8080/v1/projects/demo-squish/databases/(default)/documents/users/{u.Uid}?updateMask.fieldPaths=createdAt&updateMask.fieldPaths=birthday&updateMask.fieldPaths=coins",
            Headers = { ["Authorization"] = "Bearer owner" },
            Body = "{\"fields\":{\"createdAt\":{\"timestampValue\":\"" + DateTime.UtcNow.AddDays(-30).ToString("yyyy-MM-ddTHH:mm:ssZ") + "\"},\"birthday\":{\"stringValue\":\"" + born + "\"},\"coins\":{\"integerValue\":\"1000\"}}}",
        });
        prof = await fb.Data.GetProfile(u.Uid);
        Check(moved.Ok && Birthday.Due(prof) && !Birthday.OnSale(prof), "today's the day: the card is due");
        double Of(string k) => Convert.ToDouble(prof.TryGetValue(k, out var n) && n != null ? n : 0);
        var tz = new Dictionary<string, object> { { "move", "birthday" }, { "tzOffsetMinutes", TimeZoneInfo.Local.GetUtcOffset(DateTime.Now).TotalMinutes } };
        // (the server counts a squad's days by its own clock, which nothing here can turn back: functions/start.test.js has
        // the present itself; the half price is set by the admin)
        gift = await fb.Functions.Call("squad", tz);
        Check(Json.Str(gift, "error") == "no_present", "a squad made today, whatever its profile says: no present");
        async Task Sale(double until) => await http.Send(new HttpRequest
        {
            Method = "PATCH",
            Url = $"http://{Host}:8080/v1/projects/demo-squish/databases/(default)/documents/users/{u.Uid}?updateMask.fieldPaths=bday",
            Headers = { ["Authorization"] = "Bearer owner" },
            Body = "{\"fields\":{\"bday\":{\"mapValue\":{\"fields\":{\"y\":{\"integerValue\":\"" + DateTime.Now.Year + "\"},\"until\":{\"doubleValue\":" + until.ToString("0", System.Globalization.CultureInfo.InvariantCulture) + "}}}}}}",
        });
        double nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var swap = new Dictionary<string, object> { { "move", "swap" }, { "i", 0.0 }, { "tzOffsetMinutes", 0.0 } };
        foreach (var (until, price) in new[] { (nowMs + 3600e3, 25.0), (nowMs - 1000, 50.0) })
        {
            await Sale(until);
            prof = await fb.Data.GetProfile(u.Uid);
            double g1 = prof.ContainsKey("gems") ? Of("gems") : 600, c1 = Of("coins");
            bool on = Birthday.OnSale(prof); int shown = Birthday.Price(50, prof);
            await fb.Functions.Call("squad", swap);
            prof = await fb.Data.GetProfile(u.Uid);
            Check(!Birthday.Due(prof) && on == (price == 25) && shown == price && g1 - Of("gems") == price && Of("coins") - c1 == 500, $"half price {(on ? "on" : "over")}: 500 coins for {g1 - Of("gems")} gems, shown {shown}");
        }

        Console.WriteLine("a player from before:");
        var was = new FirebaseClient(cfg, new MemoryAuthStore(), http);
        var wu = await was.Auth.RegisterWithEmail($"unity-old-{DateTime.UtcNow.Ticks:x}@example.com", "secret12");
        await was.Data.CreateUserProfile(wu.Uid, wu.Email, 14, "Old");
        prof = await was.Data.GetProfile(wu.Uid);
        Check(AppStage.Asks(wu, prof) == AppStage.Ask.Birthday, "asked for the birthday alone");
        Check(await was.Data.StartGame("2012-03-04", null, null) == null, "taken");
        prof = await was.Data.GetProfile(wu.Uid);
        Check((string)prof["birthday"] == "2012-03-04" && (string)prof["nickname"] == "Old" && AppStage.Asks(wu, prof) == AppStage.Ask.Nothing, "only that is new");

        Console.WriteLine("Google Play Games (a stand-in for Google):");
        var google = new Google { Inner = http };
        var pg = new FirebaseClient(cfg, new MemoryAuthStore(), google);
        var me = await pg.Auth.SignInAnonymously();
        google.Answer = new Dictionary<string, object> { { "errorMessage", "FEDERATED_USER_ID_ALREADY_LINKED" } };
        string code = null;
        try { await pg.Auth.LinkPlayGames("a/b+c"); } catch (FirebaseAuthException e) { code = e.Code; }
        Check(code == "auth/credential-already-in-use" && pg.Auth.CurrentUser.Uid == me.Uid && !pg.Auth.CurrentUser.Saved, "that account has a squad already: " + code + ", and the guest stays");
        Check(google.Sent["postBody"].ToString() == "providerId=playgames.google.com&code=a%2Fb%2Bc" && google.Sent.ContainsKey("idToken"), "sent: " + google.Sent["postBody"] + ", with the guest's token");
        google.Answer = null;
        code = null;
        try { await pg.Auth.SignInWithPlayGames("x"); } catch (Exception e) { code = e.GetType().Name; }
        Check(code != null && !google.Sent.ContainsKey("idToken") && pg.Auth.CurrentUser.Uid == me.Uid, "a code Google doesn't know: an error, nobody signed out");
        await fb.Auth.SignOut();
        Check(states.Last() == null, "signed out (developers)");

        // The tester gate (Backend/AppVersion.cs): config/version's `latest`, read signed out by the loading screen.
        Console.WriteLine("version gate:");
        Check(AppVersion.Compare("1.0", "1.0.0", out var vok) == 0 && vok, "1.0 == 1.0.0");
        Check(AppVersion.Compare("1.10.0", "1.9.9", out _) == 1 && AppVersion.Compare("1.0.0", "1.0.1", out _) == -1 && AppVersion.Compare("2.0.0", "10.0.0", out _) == -1, "1.10.0 > 1.9.9, 1.0.0 < 1.0.1, 2 < 10 (as numbers)");
        Check(AppVersion.IsOutdated("1.0.0", "1.0.1") && !AppVersion.IsOutdated("1.0.1", "1.0.1") && !AppVersion.IsOutdated("1.1.0", "1.0.9"), "out of date only when older than latest");
        Check(!AppVersion.IsOutdated("1.0.0", null) && !AppVersion.IsOutdated("1.0.0", "") && !AppVersion.IsOutdated("1.0.0", "soon"), "no latest, or one that isn't a version: nobody stopped");
        await fb.Auth.SignOut();
        var anon = new FirebaseClient(cfg, new MemoryAuthStore(), http);
        await anon.Auth.Start();
        Check(await AppVersion.FetchLatest(anon) == null, "no config/version yet: null (nobody stopped)");
        var put = await http.Send(new HttpRequest
        {
            Method = "PATCH",
            Url = $"http://{Host}:8080/v1/projects/demo-squish/databases/(default)/documents/config/version",
            Headers = { ["Authorization"] = "Bearer owner" },   // (the emulator's admin: the console's edit)
            Body = Json.Write(new Dictionary<string, object> { { "fields", new Dictionary<string, object> { { "latest", new Dictionary<string, object> { { "stringValue", "1.0.1" } } } } } }),
        });
        Check(put.Ok, "config/version set to 1.0.1 (as in the console)");
        var latest = await AppVersion.FetchLatest(anon);
        Check(latest == "1.0.1", $"signed out, the loading screen reads it: {latest}");
        Check(AppVersion.IsOutdated("1.0.0", latest), "an app at 1.0.0: the Update needed pop-up");
        bool refused = false;
        try { await anon.Data.ReadConfig("levels"); } catch (Exception) { refused = true; }
        Check(refused, "the other config docs are still refused signed out");
        var tamper = await http.Send(new HttpRequest
        {
            Method = "PATCH",
            Url = $"http://{Host}:8080/v1/projects/demo-squish/databases/(default)/documents/config/version",
            Body = Json.Write(new Dictionary<string, object> { { "fields", new Dictionary<string, object> { { "latest", new Dictionary<string, object> { { "stringValue", "0.0.1" } } } } } }),
        });
        Check(!tamper.Ok, $"nobody can change it from an app ({tamper.Status})");

        Console.WriteLine($"\n{pass} passed, {fail} failed; {http.Requests} requests, all to {Host}");
        foreach (var f in Failures) Console.WriteLine("  failed: " + f);
        return fail == 0 ? 0 : 1;
    }

    // what Google's servers would say to accounts:signInWithIdp; everything else goes to the emulators
    sealed class Google : IHttp
    {
        public IHttp Inner; public IDictionary<string, object> Answer, Sent;
        public Task<HttpResult> Send(HttpRequest r, CancellationToken cancel = default)
        {
            if (!r.Url.Contains("signInWithIdp")) return Inner.Send(r, cancel);
            Sent = (IDictionary<string, object>)Json.Parse(r.Body);
            return Answer == null ? Inner.Send(r, cancel) : Task.FromResult(new HttpResult { Status = 200, Body = Json.Write(Answer) });
        }
    }
}
