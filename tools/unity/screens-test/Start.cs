// The start of the game and a friend's cards (unity/Assets/Scripts/Screens/Start): their previews for `render`, and `start`,
// what they do, tapped through with no server:
//   dotnet run -c Release --project tools/unity/screens-test -- start
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Backend;
using SquishSquad.Screens;
using SquishSquad.Ui.Screens;

static partial class Program
{
    static void TypeBirthday(StartView v, string day, int month, string year)
    {
        foreach (var c in day) TapPiece(v, "key-" + (c == '0' ? 10 : c - '1'));
        TapPiece(v, "key-" + (month - 1));
        foreach (var c in year) TapPiece(v, "key-" + (c == '0' ? 10 : c - '1'));
    }

    static IScreenView StartPreview(string at, Ticker t)
    {
        var v = new StartView(at == "birthdayonly", W, H, t, 7) { OnFind = at == "find" || at == "wrong" ? () => Task.FromResult<string>(null) : (Func<Task<string>>)null };
        if (at == "" || at == "find" || at == "birthdayonly") return v;
        if (at == "film")   // the whole of it, tapped as a player would:  -- movie <dir> scr-start-film 17500 33 1
        {
            double ms = 1300;
            void Do(double wait, Action a) { t.SetTimeout(a, ms); ms += wait; }
            Do(260, () => TapPiece(v, "key-0")); Do(450, () => TapPiece(v, "key-3"));
            Do(600, () => TapPiece(v, "key-5"));
            foreach (var k in new[] { 1, 10, 0, 4 }) Do(260, () => TapPiece(v, "key-" + k));
            ms += 400; Do(1500, () => TapPiece(v, "key-11")); Do(1600, () => TapPiece(v, "yes"));
            foreach (var n in new[] { "B", "Bu", "Bub", "Bubb", "Bubbl", "Bubble", "BubbleZ", "BubbleZo", "BubbleZoo" }) Do(130, () => v.SetText("nick", n));
            ms += 500; Do(1700, () => TapPiece(v, "me"));
            for (int i = 0; i < 3; i++) Do(900, () => TapPiece(v, "next"));
            ms += 500; Do(0, () => TapPiece(v, "choose"));
            return v;
        }
        t.SetTimeout(() =>
        {
            if (at == "month") { TapPiece(v, "key-0"); TapPiece(v, "key-3"); return; }
            if (at == "wrong") { TypeBirthday(v, "31", 2, "2015"); TapPiece(v, "key-11"); return; }
            TypeBirthday(v, "14", 6, "2015");
            if (at == "typed") return;
            TapPiece(v, "key-11");
            if (at == "sure") return;
            TapPiece(v, "yes");
            if (at == "name") return;
            if (at == "typing") { TapPiece(v, "nick"); v.SetText("nick", "Zoomy"); return; }
            if (at == "rude") { v.SetText("nick", "sh1t"); TapPiece(v, "me"); return; }
            TapPiece(v, "me");
            int steps = at == "friend2" || at == "moving" ? 1 : at.StartsWith("friend-") ? Array.IndexOf(Buddy.Firsts, at.Substring(7)) : 0;
            if (at == "party-biscuit") steps = 1;
            for (int i = 0; i < steps; i++) t.SetTimeout(() => TapPiece(v, "next"), 400 + 500 * i);
            if (at.StartsWith("party")) t.SetTimeout(() => TapPiece(v, "choose"), 1800);
        }, 100);
        return v;
    }

    static IScreenView CardPreview(string at, Ticker t)
    {
        FriendCardView.Page page = at == "birthday" ? new FriendCardView.Page { Say = "We have a present for you!", Title = "Happy birthday, FluffyPop!", Gold = "OPEN IT!", Prizes = new[] { ("gem", "500 gems"), ("coin", "1,000 coins"), ("sale", "off the Shop") }, Lines = new[] { "From your whole squad!" } }
            : at == "opened" ? new FriendCardView.Page { Party = true, Say = "Hooray for you!", Title = "It's all yours!", Gold = "THANK YOU!", Prizes = new[] { ("gem", "+500"), ("coin", "+1,000"), ("sale", "off") }, Lines = new[] { "Everything in the Shop is half price for 7 days!" } }
            : at == "saved" ? new FriendCardView.Page { Party = true, Say = "We're safe now!", Title = "Your squad is saved!", Gold = "YAY!", Lines = new[] { "On a new phone, just open the game", "with the same Google account." } }
            : at == "taken" ? new FriendCardView.Page { Say = "Two squads? Wow!", Title = "You have another squad", Gold = "KEEP THIS ONE", Pearl = "PLAY THAT ONE", Lines = new[] { "This Google account already has a squad.", "If you play that one, this one is gone for good." } }
            : new FriendCardView.Page { Say = "Keep us safe!", Title = "Save your squad", Gold = "SAVE IT!", Pearl = "LATER", Lines = new[] { "Your squad lives only on this phone.", "Save it with Google Play, and we'll", "be there on your next phone too!" }, Yes = at == "failed" ? () => throw new FriendCardView.CardError("Google Play didn't answer.\nTry again a bit later!") : null };
        var v = new FriendCardView("biscuit", page, W, H, t);
        if (at == "failed") t.SetTimeout(() => TapPiece(v, "gold"), 400);
        return v;
    }

    // the parent's form of the Shop: scr-grown (the friend's card), -form, -filled, -wrong, -wait; -film for `movie`
    static IScreenView GrownUpPreview(string at, Ticker t)
    {
        GrownUpFlow.Now = () => at == "-wait" ? DateTime.UtcNow : DateTime.UtcNow.AddDays(1);
        if (at == "-wait") { var w = new GrownUpFlow("biscuit", "", "", W, H, t); w.Pieces(); Refuse(w, t); }
        var v = new GrownUpFlow("biscuit", "Pouch of gems", "$4.99", W, H, t);
        if (at == "" || at == "-wait") return v;
        bool film = at == "-film";
        double ms = film ? 2600 : 400;
        void Do(double wait, string id) { t.SetTimeout(() => TapPiece(v, id), ms); ms += wait; }
        Do(film ? 1800 : 400, "gold");
        if (at == "-form") return v;
        foreach (var k in at == "-wrong" ? new[] { 1, 10, 0, 4 } : new[] { 0, 8, 7, 7 }) Do(film ? 350 : 20, "gu-key-" + k);
        if (film) ms += 400;
        Do(film ? 700 : 20, "gu-tick-0"); Do(film ? 1000 : 20, "gu-tick-1");
        if (at == "-wrong") Do(0, "gu-go");
        return v;
    }
    static void Refuse(GrownUpFlow v, Ticker t)
    {
        void Wait(double ms) { for (double to = t.Now + ms; t.Now < to;) { t.Tick(t.Now + 16); v.Pieces(); } }
        Wait(400); TapPiece(v, "gold"); Wait(400); TapPiece(v, "gu-tick-0"); TapPiece(v, "gu-tick-1");
        for (int n = 0; n < 2; n++) { foreach (var k in new[] { 1, 10, 0, 4 }) TapPiece(v, "gu-key-" + k); TapPiece(v, "gu-go"); }
    }

    static int StartCheck()
    {
        int bad = 0;
        void Check(bool ok, string what) { if (!ok) bad++; Console.WriteLine((ok ? "ok   " : "BAD  ") + what); }
        var t = new Ticker(0); Ticker.Default = t;
        void Wait(IScreenView v, double ms) { for (double to = t.Now + ms; t.Now < to;) { t.Tick(t.Now + 16); v.Pieces(); } }
        bool Shows(IScreenView v, string id) => v.Pieces().Exists(p => p.Id == id);

        Console.WriteLine("The start:");
        var sent = new List<(string b, string n, string f)>();
        string answer = "Let's pick\na kinder name!"; int done = 0;
        var v = new StartView(false, W, H, t, 7) { OnBegin = (b, n, f) => { sent.Add((b, n, f)); return Task.FromResult(answer); }, OnDone = () => done++ };
        v.Pieces();
        Check(!Shows(v, "find") && !Shows(v, "back") && !v.Back(), "the first question: no way back, no I HAVE A SQUAD without Google Play");
        TapPiece(v, "key-11"); Wait(v, 50);
        Check(v.Now == StartView.Step.Birthday && !Shows(v, "yes"), "OK with nothing filled in does nothing");
        TypeBirthday(v, "31", 2, "2015"); TapPiece(v, "key-11"); Wait(v, 50);
        Check(!Shows(v, "yes") && Shows(v, "bubble"), "31 February isn't a day");
        v = new StartView(false, W, H, t, 7) { OnBegin = v.OnBegin, OnDone = v.OnDone };
        TypeBirthday(v, "3", 1, "2099"); TapPiece(v, "key-11"); Wait(v, 50);
        Check(!Shows(v, "yes"), "nor one to come");
        v = new StartView(false, W, H, t, 7) { OnBegin = v.OnBegin, OnDone = v.OnDone };
        TypeBirthday(v, "14", 6, "2015"); TapPiece(v, "key-11"); Wait(v, 50);
        Check(Shows(v, "yes") && v.Now == StartView.Step.Birthday, "a real one: is that right?");
        TapPiece(v, "no"); Check(!Shows(v, "yes"), "CHANGE IT goes back to it");
        TapPiece(v, "key-11"); TapPiece(v, "yes"); Wait(v, 50);
        Check(v.Now == StartView.Step.Name, "then the name");
        Check(Names.Clean(v.TextOf("nick").Length == 0 ? "x" : "x", out _) == null, "one letter is no name");
        TapPiece(v, "nick"); Check(v.Focused == "nick", "a tap opens the keyboard");
        v.SetText("nick", "sh1t"); TapPiece(v, "me"); Wait(v, 20);
        Check(v.Now == StartView.Step.Name && Shows(v, "bubble"), "a rude one stays");
        v.SetText("nick", " Zoomy "); TapPiece(v, "me"); Wait(v, 600);
        Check(v.Now == StartView.Step.Friend, "a good one goes on");
        TapPiece(v, "next"); Wait(v, 500); TapPiece(v, "next"); Wait(v, 500); TapPiece(v, "prev"); Wait(v, 500);
        TapPiece(v, "choose"); Wait(v, 50);
        Check(sent.Count == 1 && sent[0].b == "2015-06-14" && sent[0].n.Trim() == "Zoomy" && sent[0].f == Roster.All.First(c => c.Key == Buddy.Firsts[1]).Id, "the answers: " + sent.LastOrDefault());
        Check(v.Now == StartView.Step.Friend && Shows(v, "bubble"), "refused: said, and nothing lost");
        answer = null; TapPiece(v, "choose"); Wait(v, 700);
        Check(v.Now == StartView.Step.Party && done == 0, "taken: the party");
        TapPiece(v, "go"); TapPiece(v, "go"); Check(done == 1, "LET'S GO!, once");
        // a swipe: one on, and round past the last
        v = new StartView(false, W, H, t, 7) { OnBegin = (b, n, f) => { sent.Add((b, n, f)); return Task.FromResult<string>(null); } };
        TapPiece(v, "key-0"); TapPiece(v, "key-11"); TypeBirthday(v, "", 1, "2000"); TapPiece(v, "key-11"); TapPiece(v, "yes"); TapPiece(v, "me"); Wait(v, 600);
        v.Down(300, 200); for (int i = 1; i <= 10; i++) { t.Tick(t.Now + 16); v.Move(300 + i * 17, 200); v.Pieces(); } v.Up(470, 200); Wait(v, 600);
        TapPiece(v, "choose"); Wait(v, 50);
        Check(sent.Last().f == Roster.All.First(c => c.Key == Buddy.Firsts[^1]).Id, "a swipe to the right from the first: the last, " + sent.Last().f);
        Check(Names.Clean(sent.Last().n, out _) != null, "the rolled name is fine: " + sent.Last().n);
        var rnd = new Random(5); string was = null; bool fine = true;
        for (int i = 0; i < 3000; i++) { var n = Names.Roll(rnd, was); fine &= n != was && Names.Clean(n, out _) == n; was = n; }
        Check(fine, "3,000 rolled names: all allowed, never the same twice running");
        // a player from before: the birthday alone
        done = 0; (string, string, string) got = default;
        v = new StartView(true, W, H, t, 7) { OnBegin = (b, n, f) => { got = (b, n, f); return Task.FromResult<string>(null); }, OnDone = () => done++ };
        TypeBirthday(v, "24", 12, "1999"); TapPiece(v, "key-11"); TapPiece(v, "yes"); Wait(v, 20);
        Check(got == ("1999-12-24", null, null) && done == 1, "from before: only the birthday, then on");

        Console.WriteLine("Which stage:");
        var user = new AuthUser { Uid = "u" };
        IDictionary<string, object> good = new Dictionary<string, object> { ["birthday"] = "2015-06-14" }, old = new Dictionary<string, object> { ["nickname"] = "Mia" }, fresh = new Dictionary<string, object> { ["birthday"] = "2015-06-14", ["fresh"] = true };
        void Is(string want, string got2, string what) => Check(want == got2, $"{what}: {got2}");
        Is("splash", AppStage.Of("splash", false, true, null, false, null, false, false), "the splash plays");
        Is("splash", AppStage.Of("splash", true, false, null, false, null, false, false), "nobody known yet");
        Is("start", AppStage.Of("splash", true, true, null, false, null, false, false), "somebody new");
        Is("menu", AppStage.Of("splash", true, true, user, true, good, false, false), "a player");
        Is("menu", AppStage.Of("splash", true, true, user, false, null, false, false), "a player without network");
        Is("start", AppStage.Of("start", true, true, user, false, null, false, false), "a guest just made");
        Is("start", AppStage.Of("start", true, true, user, true, good, true, false), "the party");
        Is("start", AppStage.Of("menu", true, true, user, true, old, false, false), "no birthday yet");
        Check(AppStage.Asks(user, old) == AppStage.Ask.Birthday && AppStage.Asks(user, fresh) == AppStage.Ask.All && AppStage.Asks(user, null) == AppStage.Ask.All, "what it asks");
        Is("menu", AppStage.Of("menu", true, true, user, true, null, false, true), "playing, the squad just deleted");
        Is("start", AppStage.Of("menu", true, true, null, false, null, false, false), "signed out (developers)");
        Is("menu", AppStage.Of("start", true, true, null, false, null, false, false, true), "offline (developers)");

        Console.WriteLine("A friend's card:");
        int closed = 0, no = 0;
        var next = new FriendCardView.Page { Say = "b", Title = "B", Gold = "YAY!", Party = true };
        int tries = 0;
        var c = new FriendCardView("biscuit", new FriendCardView.Page { Say = "a", Title = "A", Gold = "SAVE IT!", Pearl = "LATER", No = () => no++, Yes = () => ++tries == 1 ? throw new FriendCardView.CardError("Nope") : Task.FromResult(next) }, W, H, t) { OnClose = () => closed++ };
        Wait(c, 400); TapPiece(c, "gold"); Wait(c, 400);
        Check(c.Now.Title == "A" && closed == 0 && !c.Busy, "a failure is said, and it can be tried again");
        TapPiece(c, "gold"); Wait(c, 400);
        Check(c.Now == next && !Shows(c, "pearl"), "then the next page");
        TapPiece(c, "gold"); c.Back(); Check(closed == 1 && no == 0, "closed, once");

        Console.WriteLine("A parent, before a purchase:");
        bool? said = null; int saidN = 0;
        var clock = new DateTime(2027, 1, 3, 12, 0, 0, DateTimeKind.Utc);
        GrownUpFlow.Now = () => clock;
        GrownUpFlow Ask() { said = null; saidN = 0; var f = new GrownUpFlow("biscuit", "Pouch of gems", "$4.99", W, H, t) { OnDone = y => { said = y; saidN++; } }; Wait(f, 400); return f; }
        void Year(GrownUpFlow f, string y) { foreach (var ch in y) TapPiece(f, "gu-key-" + (ch == '0' ? 10 : ch - '1')); }
        var g = Ask(); TapPiece(g, "pearl"); Check(said == false && saidN == 1, "NOT NOW: nothing bought");
        g = Ask(); g.Back(); Check(said == false && saidN == 1, "back: nothing bought");
        g = Ask(); TapPiece(g, "gold"); Wait(g, 400); Check(g.Form != null && said == null, "THEY'RE HERE!: the form");
        TapPiece(g, "gu-go"); Check(said == null, "nothing filled in: it stays");
        Year(g, "1988"); TapPiece(g, "gu-go"); Check(said == null, "a year, no ticks: it stays");
        TapPiece(g, "gu-tick-0"); TapPiece(g, "gu-go"); Check(said == null, "one tick: it stays");
        TapPiece(g, "gu-tick-1"); TapPiece(g, "gu-tick-0"); TapPiece(g, "gu-go"); Check(said == null, "a tick taken off: it stays");
        TapPiece(g, "gu-tick-0"); TapPiece(g, "gu-go"); Check(said == true && saidN == 1, "all of it: on to Google Play, once");
        g = Ask(); TapPiece(g, "gold"); Wait(g, 400); g.Back(); Check(said == false && saidN == 1, "back on the form: nothing bought");
        int yr = Birthday.Now().Year;
        foreach (var (y, ok) in new[] { (yr - 18, false), (yr - 19, true), (yr - 121, false), (yr + 1, false) })
        {
            clock = clock.AddHours(1); g = Ask(); TapPiece(g, "gold"); Wait(g, 400); TapPiece(g, "gu-tick-0"); TapPiece(g, "gu-tick-1"); Year(g, y.ToString()); TapPiece(g, "gu-go");
            Check((said == true) == ok, $"born in {y}: {(ok ? "a grown-up" : "no")}");
        }
        clock = clock.AddHours(1); g = Ask(); Refuse(g, t); Check(said == false && saidN == 1, "two wrong years: closed");
        clock = clock.AddMinutes(4); g = Ask(); Check(!Shows(g, "pearl"), "four minutes on: come back later"); TapPiece(g, "gold"); Check(said == false && g.Form == null, "  and no form");
        clock = clock.AddMinutes(2); g = Ask(); Check(Shows(g, "pearl"), "six minutes on: it asks again");
        // the same in Backend/Billing: who's asked, and what a no does (Developer mode's free purchase: no Google Play here)
        string Code(Func<Task> work) { try { work().GetAwaiter().GetResult(); return "ok"; } catch (BillingException e) { return e.Code; } catch (Exception) { return "went on"; } }
        var kid = new Dictionary<string, object> { ["birthday"] = (yr - 8) + "-01-01" }; var teen = new Dictionary<string, object> { ["birthday"] = (yr - 15) + "-01-01" }; var big = new Dictionary<string, object> { ["birthday"] = (yr - 20) + "-01-01" };
        int asked = 0; bool tester = SquishSquad.DevTools.Tester, free = SquishSquad.DevTools.FreeBuysSwitch; SquishSquad.DevTools.Tester = SquishSquad.DevTools.FreeBuysSwitch = true;
        Billing.Profile = () => kid; Billing.AskParent = null;
        Check(Code(() => Billing.Buy(null, "u", "gems450")) == "age", "a child and nobody to ask: not sold");
        Billing.AskParent = (k, p) => { asked++; return Task.FromResult(false); };
        Check(Code(() => Billing.Buy(null, "u", "gems450")) == "cancelled" && asked == 1, "a child, the parent says no: not sold");
        Billing.AskParent = (k, p) => { asked++; return Task.FromResult(true); };
        Check(Code(() => Billing.Buy(null, "u", "gems450")) == "went on" && asked == 2, "a child, the parent says yes: on it goes");
        Billing.Profile = () => teen; asked = 1;
        Check(Code(() => Billing.Buy(null, "u", "gems450")) == "went on" && asked == 2, "15: a parent is asked too");
        Billing.Profile = () => big;
        Check(Code(() => Billing.Buy(null, "u", "gems450")) == "went on" && asked == 2, "a grown player: nobody's asked");
        SquishSquad.DevTools.Tester = tester; SquishSquad.DevTools.FreeBuysSwitch = free; Billing.Profile = () => null; Billing.AskParent = null;

        Console.WriteLine("The birthday:");
        Birthday.Now = () => new DateTime(2027, 6, 16, 12, 0, 0, DateTimeKind.Local);
        var made = new DateTime(2027, 1, 2, 0, 0, 0, DateTimeKind.Utc);
        Dictionary<string, object> Born(string b, DateTime? at = null, object bday = null) { var p = new Dictionary<string, object> { ["birthday"] = b, ["createdAt"] = at ?? made }; if (bday != null) p["bday"] = bday; return p; }
        Check(Birthday.Due(Born("2015-06-14")) && !Birthday.Due(Born("2015-06-17")) && !Birthday.Due(Born("2015-06-01")), "its week, not before or after");
        Check(!Birthday.Due(Born("2015-06-14", new DateTime(2027, 6, 13, 0, 0, 0, DateTimeKind.Utc))), "a squad three days old: not yet");
        Check(!Birthday.Due(Born("2015-06-14", null, new Dictionary<string, object> { ["y"] = 2027.0 })) && Birthday.Due(Born("2015-06-14", null, new Dictionary<string, object> { ["y"] = 2026.0 })), "once a year");
        double ms = (Birthday.Now().ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
        Check(Birthday.Price(225, Born("2015-06-14", null, new Dictionary<string, object> { ["until"] = ms + 1000 })) == 113 && Birthday.Price(225, Born("2015-06-14", null, new Dictionary<string, object> { ["until"] = ms - 1 })) == 225, "half price, rounded up, till it ends");
        foreach (var (b, child, parent) in new[] { ("2014-06-17", true, true), ("2014-06-16", false, true), ("2011-06-17", false, true), ("2011-06-16", false, false) })
            Check(Birthday.Child(Born(b)) == child && Birthday.WithParent(Born(b)) == parent, $"{b}: a parent for real money {(parent ? "yes" : "no")}, notes to us {(child ? "no" : "yes")}");
        foreach (var (b, child, young) in new[] { ("2015-06-14", true, true), ("2014-06-17", true, true), ("2014-06-16", false, true), ("2011-06-17", false, true), ("2011-06-16", false, false) })
            Check(SquishSquad.Ui.AdHook.AudienceOf(Born(b)) == (child, young), $"ads for {b}: child {child}, young {young}");
        Console.WriteLine(bad == 0 ? "all ok" : bad + " bad");
        return bad;
    }
}
