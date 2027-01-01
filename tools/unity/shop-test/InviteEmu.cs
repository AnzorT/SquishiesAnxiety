// Invite friends (the `invite` Cloud Function) against the Firebase Local Emulator Suite, through the Unity Backend
// client and InviteWrites, as Emu.cs runs the Shop's moves (local only: LocalOnly refuses anything else):
//   dotnet run -c Release --project tools/unity/shop-test -- inviteemu
//   two players: their codes, a wrong code, their own, a friend's (the welcome chest), a second time, each other's;
//   the friend counted from level 5; the prize claimed, twice, and one not reached; what the rules refuse a client.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SquishSquad.Backend;
using SquishSquad.Screens;

static partial class InviteEmu
{
    static int pass, fail;
    static void Check(bool ok, string what) { if (ok) pass++; else fail++; Console.WriteLine($"  {(ok ? "ok  " : "FAIL")} {what}"); }
    static object St(IDictionary<string, object> r, string k) => Prof.Get(Prof.Map(Prof.Get(r, "status")), k);
    static string Er(IDictionary<string, object> r) => Prof.Str(Prof.Get(r, "error"));
    static string Kind(IDictionary<string, object> r) => Prof.Str(Prof.Get(Prof.Map(Prof.Get(r, "prize")), "kind"));

    public static async Task<int> Run(IHttp http)
    {
        SynchronizationContext.SetSynchronizationContext(null);
        ShopData.Ensure();
        string run = DateTime.UtcNow.Ticks.ToString("x");
        var writes = ShopData.All.Select(c => (object)new Dictionary<string, object> { ["update"] = new Dictionary<string, object> { ["name"] = $"projects/demo-squish/databases/(default)/documents/creatures/{c.Id}", ["fields"] = new Dictionary<string, object> { ["name"] = new Dictionary<string, object> { ["stringValue"] = c.Name } } } }).ToList();
        await http.Send(new HttpRequest { Method = "POST", Url = "http://127.0.0.1:8080/v1/projects/demo-squish/databases/(default)/documents:commit", Headers = { ["Authorization"] = "Bearer owner" }, Body = Json.Write(new Dictionary<string, object> { ["writes"] = writes }) });
        async Task<(FirebaseClient fb, string uid)> Player(string name)
        {
            var fb = new FirebaseClient(FirebaseConfig.Emulator("demo-squish", "127.0.0.1"), new MemoryAuthStore(), http);
            await fb.Auth.Start();
            var u = await fb.Auth.RegisterWithEmail($"unity-invite-{name}-{run}@example.com", "secret12");
            await fb.Data.CreateUserProfile(u.Uid, $"unity-invite-{name}-{run}@example.com", 20, name);
            return (fb, u.Uid);
        }
        async Task<bool> Refused(Func<Task> f) { try { await f(); return false; } catch (Exception) { return true; } }
        var now = DateTime.Now;
        var a = await Player("Ana"); var b = await Player("Ben");

        var sa = await InviteWrites.Status(a.fb.Functions, now);
        string codeA = Prof.Str(St(sa, "code"));
        Check(codeA != null && codeA.Length == 6, "a code of their own: " + codeA);
        Check(Prof.Str(St(await InviteWrites.Status(a.fb.Functions, now), "code")) == codeA, "the same code the next time");
        Check(St(sa, "canEnter") is bool c0 && c0, "a new player may type a friend's code");
        Check((Prof.List(St(sa, "steps"))?.Count ?? 0) == 4 && Prof.Num(St(sa, "ready")) == 0, "four prizes, no friends");
        Check(Er(await InviteWrites.Claim(a.fb.Functions, 1, now)) == "need_friends", "a prize with no friends: need_friends");
        Check(Er(await InviteWrites.Use(a.fb.Functions, codeA, now)) == "invite_own_code", "their own code: invite_own_code");
        Check(Er(await InviteWrites.Use(b.fb.Functions, "ZZZZZZ", now)) == "invite_bad_code", "no such code: invite_bad_code");

        var used = await InviteWrites.Use(b.fb.Functions, codeA.ToLowerInvariant(), now);
        Check(Er(used) == null && Kind(used) == "chest", "Ben types Ana's code: a chest");
        Check(Prof.Str(Prof.Get(Prof.Map(Prof.Get(Prof.Map(Prof.Get(used, "prize")), "chest")), "size")) == "rare", "  a Rare one");
        Check(St(used, "canEnter") is bool c1 && !c1 && St(used, "invited") is bool i1 && i1, "  and the field goes");
        Check(Er(await InviteWrites.Use(b.fb.Functions, codeA, now)) == "invite_used", "a second time: invite_used");
        string codeB = Prof.Str(St(used, "code"));
        Check(Er(await InviteWrites.Use(a.fb.Functions, codeB, now)) == "invite_each_other", "Ana types Ben's: invite_each_other");
        var pb = await b.fb.Data.GetProfile(b.uid);
        Check(Prof.Num(Prof.Get(pb, "chestOpens")) == 1, "Ben's profile has the chest's creature or copy");

        sa = await InviteWrites.Status(a.fb.Functions, now);
        Check(Prof.Num(St(sa, "joined")) == 1 && Prof.Num(St(sa, "ready")) == 0, "Ana: 1 joined, 0 at level 5");
        Check(Er(await InviteWrites.Claim(a.fb.Functions, 1, now)) == "need_friends", "  no prize yet");
        // who stands at Ana's party: Ben as the character they've picked on the Characters page, one they own only
        string Pal() => Prof.Str(Prof.Get(Prof.Map(Prof.List(St(sa, "pals"))?.FirstOrDefault()), "c"));
        Check(Pal() == "1" && Prof.List(St(sa, "pals")).Count == 1, "Ben stands at Ana's party as Mittens");
        await b.fb.Data.UpdateProfile(b.uid, new Dictionary<string, object> { ["ownedIds"] = new List<object> { "1", "28" } });
        await b.fb.Data.SetLobbySelected(b.uid, "28");
        await b.fb.Data.SendLater();   // (as Ben's phone does within a minute, or as they leave the app)
        sa = await InviteWrites.Status(a.fb.Functions, now);
        Check(Pal() == "28", "  they pick Boba: Boba stands there");
        await b.fb.Data.SetLobbySelected(b.uid, "29"); await b.fb.Data.SendLater();
        sa = await InviteWrites.Status(a.fb.Functions, now);
        Check(Pal() == "1", "  one they don't have: Mittens");
        await b.fb.Data.UpdateProfile(b.uid, new Dictionary<string, object> { ["pxp"] = 1400.0 });
        sa = await InviteWrites.Status(a.fb.Functions, now);
        Check(Prof.Num(St(sa, "ready")) == 1, "Ben at level 5: 1 counts");
        // both at once: only one may pay
        var two = await Task.WhenAll(InviteWrites.Claim(a.fb.Functions, 1, now), InviteWrites.Claim(a.fb.Functions, 1, now));
        Check(two.Count(r => Er(r) == null && Kind(r) == "chest") == 1 && two.Count(r => Er(r) == "claimed") == 1, "claimed twice at once: one Epic chest, one 'claimed'");
        Check(two.Any(r => Prof.Str(Prof.Get(Prof.Map(Prof.Get(Prof.Map(Prof.Get(r, "prize")), "chest")), "size")) == "epic"), "  an Epic one");
        Check(Er(await InviteWrites.Claim(a.fb.Functions, 3, now)) == "need_friends", "three friends: not yet");

        Check(await Refused(() => a.fb.Data.UpdateProfile(a.uid, new Dictionary<string, object> { ["invite"] = new Dictionary<string, object> { ["code"] = codeA } })), "a client can't write `invite`");
        string token = await a.fb.Auth.GetIdToken(false);
        var read = await http.Send(new HttpRequest { Method = "GET", Url = "http://127.0.0.1:8080/v1/projects/demo-squish/databases/(default)/documents/inviteCodes/" + codeB, Headers = { ["Authorization"] = "Bearer " + token } });
        Check(read.Status == 403, "a client can't read whose code is whose: " + read.Status);
        Console.WriteLine($"{pass} ok, {fail} failed");
        return fail == 0 ? 0 : 1;
    }
}
