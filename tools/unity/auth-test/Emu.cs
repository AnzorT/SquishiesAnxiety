// The start-up screens' logic against the Firebase Local Emulator Suite (tools/unity/backend/start-emulators.sh:
// auth 9099, firestore 8080, functions 5001, project demo-squish). Every request goes through LocalOnly, which refuses
// anything but 127.0.0.1 / localhost: this can never reach the live project.
//
//   AuthModel: the form's checks (no request is made for any of them), register (profile, verification mail, "Keep me
//   signed in"), the server's errors in the app's words, log in; VerifyModel: not yet, send again, verified after the
//   link; AppStage: which screen each account gets; HudValues: the new profile as the menu shows it.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SquishSquad.Backend;
using SquishSquad.Menu;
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
        var http = new LocalOnly();
        var cfg = FirebaseConfig.Emulator("demo-squish", Host);
        var store = new MemoryAuthStore();
        var fb = new FirebaseClient(cfg, store, http);
        var states = new List<AuthUser>();
        fb.Auth.AuthStateChanged += u => states.Add(u);
        await fb.Auth.Start();
        string run = DateTime.UtcNow.Ticks.ToString("x");
        string email = $"unity-auth-{run}@example.com", pwd = "secret12";
        var backend = new FirebaseAuthBackend(fb);

        Console.WriteLine("the form's checks (nothing sent):");
        int before = http.Requests;
        var m = new AuthModel();
        await m.Submit(backend);
        Check(m.Error == "Enter your email and password." && !m.Submitting, "log in, empty: " + m.Error);
        m.SwitchMode(true);
        await m.Submit(backend);
        Check(m.Error == "Enter your age.", "register, no age: " + m.Error);
        foreach (var bad in new[] { "abc", "0", "121", "-5" }) { m.Age = bad; await m.Submit(backend); Check(m.Error == "Enter your age." && !m.Blocked, $"register, age \"{bad}\": {m.Error}"); }
        m.Age = "9"; m.Nickname = "Mia"; m.Email = email; m.Password = pwd;
        await m.Submit(backend);
        Check(m.Blocked && m.Error == "", "register, age 9: blocked (the parent line), nothing else looked at");
        m.SwitchMode(false); m.SwitchMode(true);
        Check(!m.Blocked && m.Age == "", "switching back to Register asks the age again");
        m.Age = "13"; m.Nickname = " M ";
        await m.Submit(backend);
        Check(m.Error == "Pick a squad name of at least 2 letters.", "register, squad name \" M \": " + m.Error);
        m.Nickname = " Mia "; m.Email = "  "; m.Password = pwd;
        await m.Submit(backend);
        Check(m.Error == "Enter your email and password.", "register, no email: " + m.Error);
        m.Email = email; m.Password = "12345";
        await m.Submit(backend);
        Check(m.Error == "Password needs at least 6 characters.", "register, 5-letter password: " + m.Error);
        m.Age = "13abc"; m.Password = pwd;   // parseInt reads 13, as the app's
        Check(AuthModel.ParseIntJs("13abc", out var okp) == 13 && okp, "parseInt(\"13abc\") = 13, as the JS");
        Check(http.Requests == before, $"no request for any of them ({http.Requests - before})");

        Console.WriteLine("register:");
        var bad1 = new AuthModel { Register = true, Age = "14", Nickname = "Mia", Email = "not-an-email", Password = pwd };
        await bad1.Submit(backend);
        Check(bad1.Error == "That email address doesn't look right." && !bad1.Submitting, "a malformed email: " + bad1.Error);
        m.Age = "14"; m.Keep = false;
        await m.Submit(backend);
        var user = fb.Auth.CurrentUser;
        Check(m.Error == "" && m.Submitting && user != null && user.Email == email, "signed up and in (the button stays on its dots until the screen goes)");
        Check(states.Count >= 2 && states.Last()?.Uid == user?.Uid, "AuthStateChanged told the app");
        Check(user != null && user.NeedsVerification, "a new email account needs verifying");
        // (c88e276: the box is on the log in tab only; a new account always stays signed in, whatever it was before)
        Check(store.Read("squish.auth.keepSignedIn") == "1", "a new account stays signed in (the box is the log in tab's)");
        var profile = await fb.Data.GetProfile(user.Uid);
        Check(profile != null && (string)profile["nickname"] == "Mia" && (double)profile["age"] == 14 && (string)profile["email"] == email && (double)profile["coins"] == 0 && (string)profile["tut"] == "0",
            "createUserProfile: nickname \"Mia\" (trimmed), age 14, no coins (the tutorial's gift gives them), the tutorial's start");
        var codes = await OobCodes(http);
        Check(codes.Any(c => (string)c["email"] == email && (string)c["requestType"] == "VERIFY_EMAIL"), "the verification mail was sent");
        Check(AppStage.Of(true, true, user, false) == AppStage.Verify, "AppStage: the verify screen");
        Check(!AppStage.SplashReady(true, user, false) && AppStage.SplashReady(true, user, true) && AppStage.SplashReady(true, null, false), "AppStage: the splash waits for the profile when signed in");
        var hud = HudValues.FromProfile(profile);
        Check(hud.Coins == 0 && hud.Gems == 600 && hud.Level == 1 && hud.Into == 0 && hud.Need == 200 && hud.HasXp,
            $"the menu shows {HudValues.Fmt(hud.Coins)} coins, {HudValues.Fmt(hud.Gems)} gems (no gems yet: 600), level {hud.Level}, {hud.Into}/{hud.Need} XP");

        Console.WriteLine("the same email again:");
        var dup = new AuthModel { Register = true, Age = "20", Nickname = "Again", Email = email, Password = pwd };
        var other = new FirebaseClient(cfg, new MemoryAuthStore(), http);
        await dup.Submit(new FirebaseAuthBackend(other));
        Check(dup.Error == "That email is already registered — try logging in instead." && !dup.Submitting, dup.Error);

        Console.WriteLine("verify:");
        var vb = new FirebaseVerifyBackend(fb);
        var v = new VerifyModel { Email = email };
        Check(!await v.Check(vb) && v.Note == "Not yet — tap the link in the email first. Check your spam folder too." && !v.Busy, "I've verified, too early: " + v.Note);
        await v.Resend(vb);
        Check(v.Note == $"Sent again to {email}.", "Send it again: " + v.Note);
        codes = await OobCodes(http);
        var code = codes.Last(c => (string)c["email"] == email && (string)c["requestType"] == "VERIFY_EMAIL");
        var apply = await http.Send(new HttpRequest
        {
            Method = "POST",
            Url = $"http://{Host}:9099/identitytoolkit.googleapis.com/v1/accounts:update?key=fake-api-key",
            Body = Json.Write(new Dictionary<string, object> { { "oobCode", code["oobCode"] } }),
        });
        Check(apply.Ok, "the link tapped (the emulator's oobCode applied)");
        Check(await v.Check(vb) && !fb.Auth.CurrentUser.NeedsVerification, "I've verified: verified");
        Check(AppStage.Of(true, true, fb.Auth.CurrentUser, false) == AppStage.Menu, "AppStage: the menu");

        Console.WriteLine("keep me signed in, sign out, log in:");
        Check((await new FirebaseAuth(cfg, http, store).Start())?.Email == email, "a new account: the next start is still signed in");
        await fb.Auth.SignOut();
        Check(fb.Auth.CurrentUser == null && states.Last() == null && AppStage.Of(true, true, null, false) == AppStage.Auth, "signed out: the log in screen");
        var wrong = new AuthModel { Email = email, Password = "nope-nope" };
        await wrong.Submit(backend);
        Check((wrong.Error == "Incorrect email or password." || wrong.Error == "Incorrect password.") && !wrong.Submitting, "a wrong password: " + wrong.Error);
        var nobody = new AuthModel { Email = $"nobody-{run}@example.com", Password = pwd };
        await nobody.Submit(backend);
        Check((nobody.Error == "No account found with that email." || nobody.Error == "Incorrect email or password.") && !nobody.Submitting, "no such account: " + nobody.Error);
        var unticked = new AuthModel { Email = email, Password = pwd, Keep = false };
        await unticked.Submit(backend);
        Check(unticked.Error == "" && store.Read("squish.auth.keepSignedIn") == "0", "logged in, \"Keep me signed in\" unticked: saved");
        Check(await new FirebaseAuth(cfg, http, store).Start() == null, "unticked: the next start begins signed out");
        await fb.Auth.SignOut();
        var login = new AuthModel { Email = "  " + email + " ", Password = pwd, Keep = true };
        await login.Submit(backend);
        Check(login.Error == "" && fb.Auth.CurrentUser?.Email == email && !fb.Auth.CurrentUser.NeedsVerification, "logged in (the email trimmed), verified");
        Check(store.Read("squish.auth.keepSignedIn") == "1" && (await new FirebaseAuth(cfg, http, store).Start())?.Email == email, "ticked: the next start is still signed in");
        Check(AppStage.Of(true, true, fb.Auth.CurrentUser, false) == AppStage.Menu, "AppStage: straight to the menu");

        // "Forgot password?" (2026-12-28)
        Console.WriteLine("forgot password:");
        int sentNow = http.Requests;
        var fg = new AuthModel { Password = "old" };
        await fg.SendLink(backend);
        Check(http.Requests == sentNow && !fg.LinkSent, "the panel not open: nothing sent");
        fg.OpenForgot();
        Check(fg.Forgot && fg.ButtonLabel == "SEND THE LINK", "the link opens the panel");
        await fg.SendLink(backend);
        Check(fg.Error == "Type your email first." && http.Requests == sentNow && !fg.Submitting, "no email: " + fg.Error);
        fg.Email = "not-an-email";
        await fg.SendLink(backend);
        Check(!fg.LinkSent && fg.Error.Length > 0 && !fg.Submitting, "a malformed email: " + fg.Error);
        fg.Email = $"nobody-{run}@example.com";
        await fg.SendLink(backend);
        Check(fg.LinkSent ? fg.Error == "" : fg.Error == "No account found with that email.", "no such account: " + (fg.LinkSent ? "says \"if it has a squad\" (the project hides which emails exist)" : fg.Error));
        fg.OpenForgot();
        fg.Email = " " + email + " ";
        await fg.SendLink(backend);
        Check(fg.LinkSent && !fg.SentAgain && fg.SentTo == email && fg.Error == "" && !fg.Submitting && fg.ButtonLabel == "BACK TO LOG IN", "the link sent to " + fg.SentTo);
        await fg.SendLink(backend);
        Check(fg.LinkSent && fg.SentAgain, "Send it again: sent again");
        codes = await OobCodes(http);
        var resets = codes.Where(c => (string)c["email"] == email && (string)c["requestType"] == "PASSWORD_RESET").ToList();
        Check(resets.Count == 2, "two mails with a link (" + resets.Count + ")");
        var chosen = await http.Send(new HttpRequest
        {
            Method = "POST",
            Url = $"http://{Host}:9099/identitytoolkit.googleapis.com/v1/accounts:resetPassword?key=fake-api-key",
            Body = Json.Write(new Dictionary<string, object> { { "oobCode", resets.Last()["oobCode"] }, { "newPassword", "brand-new-1" } }),
        });
        Check(chosen.Ok, "a new password chosen on the link's page");
        fg.CloseForgot();
        Check(!fg.Forgot && !fg.LinkSent && fg.Password == "" && fg.Email.Trim() == email && fg.ButtonLabel == "LOG IN", "back to log in: the email is still there, the old password gone");
        await fb.Auth.SignOut();
        fg.Password = pwd;
        await fg.Submit(backend);
        Check(fg.Error.Length > 0 && fb.Auth.CurrentUser == null, "the old password no longer works: " + fg.Error);
        fg.Password = "brand-new-1";
        await fg.Submit(backend);
        Check(fg.Error == "" && fb.Auth.CurrentUser?.Email == email, "the new password logs in");
        var onReg = new AuthModel { Register = true }; onReg.OpenForgot();
        Check(!onReg.Forgot, "not from the Register tab");

        // Google (App/WebSignIn opens the page; what it comes back with is given here by hand)
        Console.WriteLine("Google:");
        var ver = GoogleSignIn.NewVerifier();
        Check(System.Text.RegularExpressions.Regex.IsMatch(ver, "^[A-Za-z0-9_-]{43}$") && ver != GoogleSignIn.NewVerifier(), "a new key each time, 43 letters");
        Check(GoogleSignIn.Challenge("dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk") == "E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM", "the key's fingerprint (RFC 7636's example)");
        Check(GoogleSignIn.StartUrl(cfg, ver).EndsWith("/oauth/start?provider=google&to=unity&c=" + GoogleSignIn.Challenge(ver)) && !GoogleSignIn.StartUrl(cfg, ver).Contains(ver), "the page's address carries the fingerprint, not the key");
        Check(GoogleSignIn.Read("com.plushcrush.unity://auth?code=a%2Eb#x") == ("a.b", null) && GoogleSignIn.Read("com.plushcrush.unity://auth?error=off") == (null, "off") && GoogleSignIn.Read("https://example.com/?code=x") == (null, null), "the address it comes back to");
        var kid = new AuthModel { Register = true, Age = "9" };
        Check(!kid.StartGoogle() && kid.Blocked, "register, age 9: Google's page doesn't open");
        var gs = new AuthModel();
        Check(gs.StartGoogle() && gs.Submitting && !gs.StartGoogle(), "opened once; the buttons wait");
        gs.CancelGoogle();
        Check(!gs.Submitting && gs.Error == "", "the page closed: the buttons are back, no error");
        await gs.FinishGoogle(backend, "com.plushcrush.unity://auth?error=off", ver, true);
        Check(gs.Error == "Google sign-in isn't ready yet. Use your email for now." && !gs.Submitting, "not set up on the server: " + gs.Error);
        await gs.FinishGoogle(backend, "com.plushcrush.unity://auth?error=cancelled", ver, true);
        Check(gs.Error == "" && !gs.Submitting, "cancelled there: nothing said");
        await gs.FinishGoogle(backend, "com.plushcrush.unity://auth?code=somebody-elses", ver, true);
        Check(gs.Error == "Google sign-in didn't work. Please try again." && !gs.Submitting && fb.Auth.CurrentUser?.Email == email, "a code that isn't ours: " + gs.Error);

        // A debug build (the editor, a Development Build: AppFlow sets SkipEmailVerify from Debug.isDebugBuild): a new
        // account plays at once, no email is sent, no verify screen. A release build is everything above.
        Console.WriteLine("debug build (no email verification):");
        await fb.Auth.SignOut();
        var devEmail = $"unity-dev-{run}@example.com";
        AuthModel.SkipEmailVerify = true;
        try
        {
            var dev = new AuthModel { Register = true, Age = "14", Nickname = "Dev", Email = devEmail, Password = pwd };
            await dev.Submit(backend);
            var du = fb.Auth.CurrentUser;
            Check(dev.Error == "" && du?.Email == devEmail, "registered and signed in");
            codes = await OobCodes(http);
            Check(!codes.Any(c => (string)c["email"] == devEmail), "no verification mail sent");
            Check(AppStage.Of(true, true, du, AuthModel.SkipEmailVerify) == AppStage.Menu, "AppStage: straight to the menu, no verify screen");
        }
        finally { AuthModel.SkipEmailVerify = false; }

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

    static async Task<List<IDictionary<string, object>>> OobCodes(IHttp http)
    {
        var res = await http.Send(new HttpRequest { Url = $"http://{Host}:9099/emulator/v1/projects/demo-squish/oobCodes" });
        return ((List<object>)Json.Get(Json.Parse(res.Body), "oobCodes")).Cast<IDictionary<string, object>>().ToList();
    }
}
