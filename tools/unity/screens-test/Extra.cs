// The other screens' views for Program.Make.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Screens;
using System.IO;
using System.Linq;
using SquishSquad.Menu;

static partial class Program
{
    /// <summary>The shot's spin answer (shots.mjs `spin`: window.__spinAnswer), or null: Preview.js's default.</summary>
    static IDictionary<string, object> SpinAnswer;

    static IScreenView Extra(string preview, IDictionary<string, object> profile, Ticker t, List<Creature> all, Func<DateTime> now)
    {
        switch (preview)
        {
            case "scr-streak": case "scr-streak-zero": case "scr-streak-long": return new StreakView(profile, "Mittens", false, W, H, t, now);
            case "scr-streak-intro": case "scr-streak-done": return new StreakView(profile, "Mittens", true, W, H, t, now);
            case "scr-daily": case "scr-daily-ready": case "scr-daily-done": return new DailySheetView(profile ?? DailyPlayer(preview, now()), W, H, t, now) { ShowBackground = true };
            // (render only, 2026-12-15) the claim's coins flying into the counter: CLAIM pressed at 1200 ms, the write
            // "coming back" 350 ms later (the profile's coins and claimed list, as the feed brings them)
            case "scr-daily-claim": case "scr-daily-chest":
            {
                bool chest = preview == "scr-daily-chest";
                var p = DailyPlayer(chest ? "scr-daily-ready" : "scr-daily", now());
                var v = new DailySheetView(p, W, H, t, now) { ShowBackground = true };
                v.OnClaim = id => t.SetTimeout(() =>
                {
                    var c = Progression.ClaimDaily(p, id, SquishSquad.Screens.Prof.DayKey(now()));
                    if (c == null) return;
                    foreach (var kv in c.Update) p[kv.Key] = kv.Value;
                    p["coins"] = SquishSquad.Screens.Prof.Num(p["coins"]) + c.Coins;
                    v.SetProfile(p);
                }, 350);
                v.OnClaimChest = () => t.SetTimeout(() =>
                {
                    var c = Progression.ClaimChest(p, SquishSquad.Screens.Prof.DayKey(now()));
                    if (c == null) return;
                    foreach (var kv in c.Update) p[kv.Key] = kv.Value;
                    p["coins"] = SquishSquad.Screens.Prof.Num(p["coins"]) + c.Coins + (c.Reward.Kind == "coins" ? c.Reward.Amount : 0);
                    v.SetProfile(p);
                }, 350);
                t.SetTimeout(() =>
                {
                    var at = v.Center(chest ? "open" : "claim-" + Progression.ChallengesFor(SquishSquad.Screens.Prof.DayKey(now()))[1].Id);
                    if (at == null) { Console.WriteLine("nothing to claim"); return; }
                    v.Down(at.Value.x, at.Value.y); v.Up(at.Value.x, at.Value.y);
                }, 1200);
                return v;
            }
            // (render only, 2026-12-15) the "challenge complete" pop-up over a page, shown at 300 ms: one challenge
            // (3 of 6 done), and the last one (all six: CLAIM!)
            case "scr-popup": case "scr-popup-all":
            {
                var pv = new PopupPreview { P = new ChallengePopupView(W, H, t), W = W, H = H };
                if (preview == "scr-popup-all") pv.P.OnClaim = () => Console.WriteLine("claim");
                t.SetTimeout(() => { if (preview == "scr-popup") pv.P.Show("Earn 200 coins squishing", Progression.CHALLENGE_COINS, 3, 6); else pv.P.Show("Squish 80 times", Progression.CHALLENGE_COINS, 6, 6); }, 300);
                return pv;
            }
            // (render only, 2026-12-15) the first-run tutorial (Screens/Tutorial/TutorialView) over the A15's menu / park
            // screenshots, a part each, as App/Tutorial drives it: Mittens's still stands in for his live rig
            case "scr-tut-all": { var tp = TutPreview.All(W, H, t); tp._clockNow = () => t.Now; return tp; }
            case "scr-tut-step3": { var tp = TutPreview.Step3(W, H, t); tp._clockNow = () => t.Now; return tp; }
            case "scr-tut-step4": { var tp = TutPreview.Step4(W, H, t); tp._clockNow = () => t.Now; return tp; }
            case "scr-tut-step5": { var tp = TutPreview.Step5(W, H, t); tp._clockNow = () => t.Now; return tp; }
            case "scr-tut-step6": { var tp = TutPreview.Step6(W, H, t); tp._clockNow = () => t.Now; return tp; }
            case "scr-tut-step7": { var tp = TutPreview.Step7(W, H, t); tp._clockNow = () => t.Now; return tp; }
            case "scr-tut-step8": { var tp = TutPreview.Step8(W, H, t, now); tp._clockNow = () => t.Now; return tp; }
            case "scr-tut-hi": case "scr-tut-gift": case "scr-tut-play": case "scr-tut-cards": case "scr-tut-pick": case "scr-tut-goal": case "scr-tut-back":
            case "scr-tut-xp": case "scr-tut-games": case "scr-tut-gems": case "scr-tut-gemshop": case "scr-tut-house":
                return TutPreview.Make(preview, W, H, t);
            // (2027-01-01) the start of the game (Screens/Start/StartView), each question and its moments, and the cards a friend
            // brings (FriendCardView); a slot's rig is its still here
            case string q when q.StartsWith("scr-start"): return StartPreview(q.Length > 10 ? q.Substring(10) : "", t);
            case string q when q.StartsWith("scr-grown"): return GrownUpPreview(q.Substring(9), t);
            case string q when q.StartsWith("scr-card-"): return CardPreview(q.Substring(9), t);
            case "scr-stats": case "scr-stats-new": return new StatsView(all, profile, W, H, t);
            case "scr-settings": return new SettingsView("Mia", false, W, H, t, saved: false) { Version = "1.0" };
            case "scr-settings-child": return new SettingsView("Mia", false, W, H, t, feedback: false) { Version = "1.0" };
            case "scr-settings-europe": return new SettingsView("Mia", false, W, H, t, adChoices: true) { Version = "1.0" };   // (2026-12-28: Ad choices too)
            // (2026-12-27) Delete account: why, a reason picked, what goes, the word typed, deleting, after a failure, the
            // goodbye, staying; one squishy and two (their sad cut-outs: the rigs are the app's)
            case "scr-leave": case "scr-leave-picked": case "scr-leave-sure": case "scr-leave-typed": case "scr-leave-busy": case "scr-leave-failed": case "scr-leave-bye": case "scr-leave-stay": case "scr-leave-one": case "scr-leave-two":
            {
                string at = preview.Length > 10 ? preview.Substring(10) : "";
                var squad = at == "one" ? new[] { "bao" } : at == "two" ? new[] { "mittens", "bunbun" } : new[] { "mittens", "mallow", "frybo" };
                var lv = new LeaveView("Mia", new LeaveView.Has { Squishies = at == "one" ? 1 : 12, Level = 8, Coins = 12450, Gems = 85 }, squad, W, H, t);
                lv.OnFeedback = () => { };
                lv.OnDelete = r => at == "busy" ? new System.Threading.Tasks.TaskCompletionSource<bool>().Task : at == "bye" ? System.Threading.Tasks.Task.CompletedTask : System.Threading.Tasks.Task.FromException(new Exception("offline"));
                if (at == "" || at == "one" || at == "two") return lv;
                t.SetTimeout(() =>
                {
                    TapPiece(lv, "why-ads");
                    if (at == "picked") return;
                    TapPiece(lv, at == "stay" ? "btn-stay" : "btn-go");
                    if (at == "sure" || at == "stay") return;
                    lv.SetText("delete", "DELETE");
                    if (at != "typed") TapPiece(lv, "btn-go");
                }, 100);
                return lv;
            }
            // a debug build's (the DEVELOPER section: FPS counter, Test wallet; 2026-11-28)
            case "scr-settings-tester": case "scr-settings-dev": return new SettingsView("Mia", true, W, H, t) { Version = "1.0", Wallet = new TestWalletView(t, 2450, 85, 4) };
            // (render only, 2026-12-31) Invite friends: as it opens (no answer yet), a new player (GOT A CODE?, and its sheet),
            // one with friends (a prize to claim, one claimed), all ten here (every prize claimed), how it works, no connection
            case "scr-invite": case "scr-invite-new": case "scr-invite-friends": case "scr-invite-offline": case "scr-invite-code": case "scr-invite-help": case "scr-invite-full":
            {
                var v = new InviteView(W, H, t, "pet", Environment.GetEnvironmentVariable("SEASON") ?? "sunny") { Me = "biscuit" };
                v.OnShare = m => { Console.WriteLine("share: " + m); return true; };
                v.OnCopy = c => Console.WriteLine("copy: " + c);
                v.OnClaim = n => Console.WriteLine("claim: " + n);
                v.OnUse = c => { Console.WriteLine("use: " + c); v.Say(InviteView.Words("invite_bad_code")); };
                if (preview == "scr-invite-offline") v.Failed();
                else if (preview != "scr-invite") v.SetStatus(InviteStatus(preview == "scr-invite-new" || preview == "scr-invite-code", preview == "scr-invite-full"));
                if (preview == "scr-invite-code") { v.Open("code"); v.SetText("mnp-qrs"); }
                if (preview == "scr-invite-help") v.Open("help");
                return v;
            }
            // (2026-12-17) Developer mode, full screen: a tester's (God mode on), and an account without the claim
            case "scr-dev": return new DevDashboardView(W, H, t, true, 2450, 85, 4, false, true, true, true, false);
            case "scr-dev-guest": return new DevDashboardView(W, H, t, false, 2450, 85, 4, false, false, false, false, false);
            case "scr-spin":
            case "scr-spin-gems":   // (render only: the 50 gems jackpot, for Collect's gems flying into their counter)
            {
                // Preview.js's "server": answers 800 ms after the tap (window.__spinAnswer, by default 500 coins, slice 6)
                var v = new SpinView("Mia", 1, true, W, H, t, now) { Coins = 1250, Gems = 85 };
                bool gems = preview == "scr-spin-gems";
                v.OnSpin = bonus =>
                {
                    var tcs = new System.Threading.Tasks.TaskCompletionSource<SpinResult>();
                    var answer = SpinAnswer;
                    t.SetTimeout(() => tcs.SetResult(answer != null ? SpinResult.From(answer)
                        : gems ? new SpinResult { Index = 7, Kind = "gems", Amount = 50, Jackpot = true }
                        : new SpinResult { Index = 6, Kind = "coins", Amount = 500 }), 800);
                    return tcs.Task;
                };
                return v;
            }
        }
        return null;
    }

    static Dictionary<string, object> InviteStatus(bool fresh, bool full = false)
    {
        Dictionary<string, object> St(double n, string k, string size, double x, bool got) => new Dictionary<string, object> { ["n"] = n, ["k"] = k, ["t"] = size, ["x"] = x, ["got"] = got };
        Dictionary<string, object> Pal(string id, double lv) => new Dictionary<string, object> { ["c"] = id, ["lv"] = lv };
        if (full)
        {
            var ten = new List<object>();
            foreach (var id in new[] { "28", "9", "1", "86", "26", "108", "12", "3", "51", "29" }) ten.Add(Pal(id, 8));
            return new Dictionary<string, object>
            {
                ["on"] = true, ["code"] = "BKT4WM", ["link"] = "", ["level"] = 5.0, ["joined"] = 12.0, ["ready"] = 11.0, ["pals"] = ten,
                ["steps"] = new List<object> { St(1, "chest", "epic", 0, true), St(3, "gems", null, 500, true), St(5, "chest", "legendary", 0, true), St(10, "gems", null, 1500, true) },
            };
        }
        return new Dictionary<string, object>
        {
            ["on"] = true, ["code"] = "BKT4WM", ["link"] = "https://play.google.com/store/apps/details?id=com.plushcrush.unity", ["level"] = 5.0,
            ["joined"] = fresh ? 0.0 : 6.0, ["ready"] = fresh ? 0.0 : 4.0, ["invited"] = false, ["canEnter"] = fresh,
            ["pals"] = fresh ? new List<object>() : new List<object> { Pal("28", 9), Pal("9", 7), Pal("1", 6), Pal("86", 5), Pal("26", 3), Pal("108", 2) },
            ["gift"] = new Dictionary<string, object> { ["k"] = "chest", ["t"] = "rare" },
            ["steps"] = new List<object> { St(1, "chest", "epic", 0, !fresh), St(3, "gems", null, 500, false), St(5, "chest", "legendary", 0, false), St(10, "gems", null, 1500, false) },
        };
    }

    /// <summary>A tap on the middle of a view's piece, wherever its layout puts it.</summary>
    public static void TapPiece(IScreenView v, string id)
    {
        var p = v.Pieces().Find(x => x.Id == id) ?? throw new Exception("no piece " + id);
        var c = p.Transform.Apply(new SquishSquad.Vector.Vec2(p.W / 2, p.H / 2));
        v.Down((float)c.X, (float)c.Y); v.Up((float)c.X, (float)c.Y);
    }

    /// <summary>A made-up player for the daily sheet when no shot gives one (render): 12,450 coins; today's first game
    /// challenge claimed, the second done (CLAIM), the third part-way; the Crib's part-way, done, not begun. "ready": all
    /// six claimed (OPEN); "done": the chest opened too.</summary>
    static Dictionary<string, object> DailyPlayer(string preview, DateTime now)
    {
        string date = SquishSquad.Screens.Prof.DayKey(now);
        var ch = Progression.ChallengesFor(date);
        var prog = new Dictionary<string, object>();
        var claimed = new Dictionary<string, object>();
        bool all = preview != "scr-daily";
        for (int i = 0; i < ch.Count; i++)
        {
            var c = ch[i];
            double p = all ? c.Goal : i switch { 0 => c.Goal, 1 => c.Goal, 2 => 0, 3 => Math.Max(1, c.Goal - 1), 4 => c.Goal, _ => 0 };
            if (c.Ev == "squish" && !all && i != 0) p = Math.Floor(c.Goal * 0.6);
            prog[c.Ev] = (double)p;
            if (all || i == 0) claimed[c.Id] = true;
        }
        return new Dictionary<string, object>
        {
            ["coins"] = 12450.0, ["level"] = 5.0, ["pxp"] = 900.0,
            ["daily"] = new Dictionary<string, object> { ["date"] = date, ["prog"] = prog, ["claimed"] = claimed, ["chest"] = preview == "scr-daily-done" },
            ["streak"] = 2.0, ["lastFull"] = preview == "scr-daily-done" ? date : SquishSquad.Screens.Prof.DayKey(now.AddDays(-1)),
        };
    }

    sealed class PopupPreview : IScreenView
    {
        public ChallengePopupView P; public float W, H;
        string _bg;
        public List<SquishSquad.Ui.Screens.ScreenPiece> Pieces()
        {
            var l = new List<SquishSquad.Ui.Screens.ScreenPiece> { Kit.Piece("bg", _bg ??= Kit.PageBg(W, H), W, H, 0, 0, 1, null, 0) };
            l.AddRange(P.Pieces());
            return l;
        }
        public void Down(float x, float y) { }
        public void Move(float x, float y) { }
        public void Up(float x, float y) { if (P.Hit(x, y)) P.Tap(); }
    }

    sealed class TutPreview : IScreenView
    {
        public TutorialView V; public float W, H; public string Bg;
        // the menu screenshot's wallet, drawn over its own pills (0 and 0 till the gift opens, as App/Tutorial shows it)
        public string Coins = "0", Gems = "0";
        static readonly string RigLog = Environment.GetEnvironmentVariable("TUT_RIGLOG"), Layer = Environment.GetEnvironmentVariable("TUT_LAYER");
        // the menu's PLAY (menu.json: its tap box, 49.47, 854.66, 582.6 x 175.88 px of the A15's 2340 x 1080, as
        // MenuView.RectOf gives it) and the park's middle card (ParkModel.CardBounds on the A15, settled)
        static readonly TutBox PlayBox = new TutBox(49.47f / 2.8125f, 854.66f / 2.8125f, 582.6f / 2.8125f, 175.88f / 2.8125f);
        static readonly TutBox CardBox = new TutBox(298.75f, 64, 475.85f, 279.45f);
        const float CoinsX = 511, GemsX = 616, PillY = 12.5f;
        // the menu's gems pill (menu.json pill-gems's tap box, px / 2.8125)
        static readonly TutBox GemsPill = new TutBox(1727.39f / 2.8125f, 35.73f / 2.8125f, 205.89f / 2.8125f, 87.94f / 2.8125f);   // (the menu screenshot's pills, measured on it: MenuView.PillsDp)

        public static TutPreview Make(string preview, float w, float h, Ticker t)
        {
            var v = new TutorialView(w, h, t);
            var p = new TutPreview { V = v, W = w, H = h, Bg = preview == "scr-tut-cards" ? "../../Reference/park-a15" : "../../Reference/menu-a15" };
            switch (preview)
            {
                case "scr-tut-hi":
                    v.Dim(true); v.ShowGuide(true, false);
                    t.SetTimeout(() => v.Say("Hi, I'm *Mittens*! Welcome to Squish Squad!"), 300);
                    break;
                case "scr-tut-gift":
                    v.Dim(true);
                    v.GiftCounters(CoinsX, PillY, GemsX, PillY);
                    v.Gift(200, 600);
                    t.SetTimeout(() => v.Hand(v.GiftBox.Cx + 10, v.GiftBox.Cy + 10), 900);
                    t.SetTimeout(() => { v.Hand(null, null); v.OpenGift(); }, 2200);
                    t.SetTimeout(() => { p.Coins = "200"; p.Gems = "600"; }, 2200 + TutorialView.RevealMs);
                    break;
                case "scr-tut-play":
                    p.Coins = "200"; p.Gems = "600";
                    v.Dim(true); v.Light(PlayBox); v.ShowGuide(true, true); v.Hand(PlayBox.Cx, PlayBox.Cy);
                    t.SetTimeout(() => v.Say("Tap *PLAY* to go to the Game Park!", false), 300);
                    break;
                case "scr-tut-cards":
                    v.Dim(true); v.Light(CardBox); v.ShowGuide(true, false);
                    t.SetTimeout(() => v.Say("These are the *game cards*! Every game earns you *coins* and *XP*."), 300);
                    break;
                case "scr-tut-goal":
                    v.Goal("Earn 100 coins", 0, 100);
                    for (int i = 1; i <= 8; i++) { int n = i * 5; t.SetTimeout(() => v.Goal("Earn 100 coins", n, 100), 300 + i * 150); }
                    break;
                // step 3 (2026-12-16): the level crest, the games collage, CRIBFLUF (menu.json's tap boxes, px / 2.8125)
                case "scr-tut-xp":
                {
                    p.Coins = "100"; p.Gems = "600";
                    var b = new TutBox(1982.75f / 2.8125f, 766.72f / 2.8125f, 324.27f / 2.8125f, 296.79f / 2.8125f);
                    v.Dim(true); v.Light(b); v.ShowGuide(true, false);
                    t.SetTimeout(() => v.Say("This is your *level*. Here's a bonus: *200 XP* to reach *level 2*!"), 300);
                    break;
                }
                case "scr-tut-games":
                    p.Coins = "400"; p.Gems = "600";
                    v.Dim(true); v.ShowGuide(true, true); v.Collage(true);
                    t.SetTimeout(() => v.Say("Earn *XP* and *coins* by playing games!", true, true), 300);
                    break;
                case "scr-tut-gems":
                {
                    p.Coins = "400"; p.Gems = "600";
                    v.Dim(true); v.Light(GemsPill); v.ShowGuide(true, false);
                    t.SetTimeout(() => v.Say("These are your *gems*! Use them to open *Epic* and *Legendary* chests, or swap them for *coins*."), 300);
                    break;
                }
                case "scr-tut-gemshop":
                    p.Coins = "400"; p.Gems = "600";
                    v.Dim(true); v.ShowGuide(true, true); v.Picture(TutorialView.GemsShopPic, 1160, 560);
                    t.SetTimeout(() => v.Say("Need more *gems*? Get them in the *Shop*, on the *Gems* page!", true, true), 300);
                    break;
                case "scr-tut-house":
                {
                    p.Coins = "400"; p.Gems = "600";
                    var b = new TutBox(60.46f / 2.8125f, 38.47f / 2.8125f, 309.76f / 2.8125f, 82.44f / 2.8125f);
                    v.Dim(true); v.Light(b); v.ShowGuide(true, true); v.Hand(b.Cx, b.Cy);
                    t.SetTimeout(() => v.Say("And level 2 opened *Cribfluf*: your very own house!"), 300);
                    break;
                }
                case "scr-tut-back":
                {
                    var b = new TutBox(12, 10, 46, 46);
                    v.Dim(true); v.Light(b); v.ShowGuide(true, true); v.Hand(b.Cx, b.Cy);
                    t.SetTimeout(() => v.Say("Now tap the *back* button to go back.", false), 300);
                    break;
                }
            }
            return p;
        }
        // steps 0 and 1 end to end on one clock, as App/Tutorial drives them (the taps at set moments; the screens under it
        // screenshots: the menu, the park, the 2D / 3D card, Squish Time 2D). TUT_SHOTS: the folder with squish-pick.png and
        // squish-2d-mittens.png. TUT_RIGLOG: a file the guide's place and ext channels are written to, frame by frame
        // (tools: the live rig drawn into the frames after).
        public static TutPreview All(float w, float h, Ticker t)
        {
            var v = new TutorialView(w, h, t);
            var p = new TutPreview { V = v, W = w, H = h, Bg = "../../Reference/menu-a15" };
            string shots = Environment.GetEnvironmentVariable("TUT_SHOTS") ?? "";
            void At(double ms, Action a) => t.SetTimeout(a, ms);
            var play = PlayBox;
            var card = CardBox;
            var twoD = new TutBox(428, 122, 194, 169);
            var back = new TutBox(14, 14, 34, 38);
            v.Dim(true); v.ShowGuide(true, false);
            v.Say("Hi, I'm *Mittens*! Welcome to Squish Squad!");
            At(3000, () => v.Say("I'll show you around. But first... I have a *welcome gift* for you!"));
            At(6200, () => { v.Say(null); v.ShowGuide(false, false); v.GiftCounters(CoinsX, PillY, GemsX, PillY); v.Gift(200, 600); });
            At(7100, () => v.Hand(v.GiftBox.Cx + 10, v.GiftBox.Cy + 10));
            At(8600, () => { v.Hand(null, null); v.OpenGift(); });
            At(8600 + TutorialView.RevealMs, () => { p.Coins = "200"; p.Gems = "600"; });
            At(8600 + TutorialView.GiftMs, () => { v.EndGift(); v.ShowGuide(true, false); v.Say("*600 gems* and *200 coins*, all yours! Now let's go play!"); });
            At(15600, () => { v.Light(play); v.ShowGuide(true, true); v.Say("Tap *PLAY* to go to the Game Park!", false); v.Hand(play.Cx, play.Cy); });
            At(18600, () => { v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); });
            At(19100, () => p.Bg = "../../Reference/park-a15");
            At(20200, () => { v.Dim(true); v.Light(card); v.ShowGuide(true, false); v.Say("These are the *game cards*! Every game earns you *coins* and *XP*."); });
            At(23700, () => { v.Say("Let's start with *Squish Time*! Tap its card.", false); v.Hand(card.Cx, card.Cy + card.H * 0.2f); });
            At(26200, () => { v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, false); });
            At(26700, () => p.Bg = shots + "/squish-pick");
            At(27100, () => { v.Dim(true); v.Light(twoD); v.ShowGuide(true, false); v.Say("Pick *2D* to squish me!", false); v.Hand(twoD.Cx, twoD.Cy); });
            At(29600, () => { v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, false); });
            At(30100, () => p.Bg = shots + "/squish-2d-mittens");
            At(30800, () => { v.Dim(true); v.ShowGuide(true, true); v.Say("*Tap* me for 1 coin, *hold* me for 2, and *rub* me to earn coins fast!"); });
            At(35000, () => v.Say("Earn *100 coins* to finish!"));
            At(37400, () => { v.Dim(false); v.Say(null); v.ShowGuide(false, true); v.Goal("Earn 100 coins", 0, 100); });
            int earned = 0;
            for (int i = 0; i < 26; i++) { int gain = i % 3 == 2 ? 5 : i % 3 == 1 ? 2 : 1; At(38000 + i * 160, () => { earned = Math.Min(100, earned + gain * 2); v.Goal("Earn 100 coins", earned, 100); }); }
            At(42400, () => v.Goal("Earn 100 coins", 100, 100));
            At(43000, () => { v.Dim(true); v.ShowGuide(true, true); v.Say("You did it, *100 coins*! You're a squishing star!"); });
            At(46000, () => { v.Goal(null, 0, 1); v.Light(back); v.Say("Now tap the *back* button to go back.", false); v.Hand(back.Cx, back.Cy); });
            At(49200, () => { v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); });
            At(49700, () => p.Bg = "../../Reference/park-a15");
            return p;
        }

        public List<SquishSquad.Ui.Screens.ScreenPiece> Pieces()
        {
            // TUT_LAYER: "under" (the screen and what's drawn before the guide) or "over" (what's drawn after him, on
            // nothing): the live rig goes between them
            var l = new List<SquishSquad.Ui.Screens.ScreenPiece>();
            if (_seqDir != null && _seqN > 0) SetBg($"{_seqDir}/{_seqPre}{Math.Clamp((int)Math.Round((_clockNow() - _seqT0) / _seqMs), 0, _seqN - 1):0000}");
            if (Layer != "over")
            {
                l.Add(new SquishSquad.Ui.Screens.ScreenPiece { Id = "bg", Picture = Bg, W = W, H = H });
                if (Bg.EndsWith("menu-a15") || Bg.Contains("menu-lv")) Wallet(l);
                if (LU != null) l.AddRange(LU.Pieces());
                if (Sheet != null) { l.Add(new SquishSquad.Ui.Screens.ScreenPiece { Id = "sheet dim", Solid = "#000000", Opacity = 0.45f, W = W, H = H, Margin = 0 }); l.AddRange(Sheet.Pieces()); }
            }
            else
            {
                l.Add(new SquishSquad.Ui.Screens.ScreenPiece { Id = "bg", Solid = Environment.GetEnvironmentVariable("TUT_OVERBG") ?? "#ffffff", W = W, H = H, Margin = 0 });
                Sheet?.Pieces();
                LU?.Pieces();   // (not drawn on this layer, but its clock runs on as the app's: its close, OnDone)
            }
            var pieces = V.Pieces();
            bool after = false;
            foreach (var p in pieces)
            {
                if (!p.Slot && Layer != null && (Layer == "over") != after) continue;
                if (p.Slot)
                {
                    after = true;
                    var m = p.Transform;
                    if (RigLog != null)
                    {
                        // where the guide is (his rig's 0-100 box to dp) and his ext channels: the live rig is drawn after
                        var e = p.Rig?.Ext;
                        var ext = e == null ? "" : string.Join(",", e.Select(kv => $"\"{kv.Key}\":{kv.Value.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture)}"));
                        File.AppendAllText(RigLog, $"{{\"t\":{_clockNow().ToString("0.#", System.Globalization.CultureInfo.InvariantCulture)},\"m\":[{F(m.A)},{F(m.B)},{F(m.C)},{F(m.D)},{F(m.E)},{F(m.F)}],\"o\":{F(p.Opacity)},\"ext\":{{{ext}}}}}\n");
                        continue;
                    }
                    if (Layer != null) continue;   // (the live rig goes between the layers)
                    // (no live rig: his still in the 0-100 box, 348 x 445: 70 wide, his feet at 95)
                    l.Add(new SquishSquad.Ui.Screens.ScreenPiece { Id = "guide", Picture = "Menu/hud/creature", W = 70, H = 70 * 445f / 348, Transform = m * SquishSquad.Vector.Affine.Translate(15, 95 - 70 * 445f / 348) });
                    continue;
                }
                l.Add(p);
            }
            return l;
        }
        public Func<double> _clockNow = () => 0;
        public LevelUpView LU;
        // step 8's: the Daily Challenges sheet over the menu; the wallet one orb further left (the daily orb's, HudArt.PillRow)
        public SquishSquad.Screens.DailySheetView Sheet;
        public float WalletDx;

        // step 8 (2026-12-16): the bedroom's goodbye, the house's back orb, the menu (the A15 screenshot made over as it is
        // now: the daily orb, the trophy and the pills one orb left, the level 5 crest: TUT_MENU), its Daily Challenges orb,
        // the sheet (a new day: nothing done), each of its parts lit with a line, X, the goodbye. TUT_HOUSE: h7c.
        public static TutPreview Step8(float w, float h, Ticker t, Func<DateTime> now)
        {
            var v = new TutorialView(w, h, t);
            string hd = Environment.GetEnvironmentVariable("TUT_HOUSE") ?? "house", menu = Environment.GetEnvironmentVariable("TUT_MENU") ?? "../../Reference/menu-a15";
            var p = new TutPreview { V = v, W = w, H = h, Bg = hd + "/d-bed1g", Coins = "180", Gems = "630", WalletDx = -HudArt.OrbPitch * 0.977099f };
            void At(double ms, Action a) => t.SetTimeout(a, ms);
            var back = new TutBox(12, 328, 44, 44);   // (the house's back orb)
            var orb = new TutBox(1990.99f / 2.8125f, 24.73f / 2.8125f, 109.92f / 2.8125f, 109.92f / 2.8125f);   // (orb-daily: the trophy's place)
            void Off() { v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); }
            void Point(TutBox b, bool right, string say) { v.Dim(true); v.Light(b); v.Hand(b.Cx, b.Cy); v.ShowGuide(true, right); v.Say(say, false, true); }
            void Lit(string part, bool right, string say)
            {
                var b = p.Sheet?.BoxOf(part);
                v.Dim(true); v.Light(b.HasValue ? new TutBox(b.Value.x, b.Value.y, b.Value.w, b.Value.h) : (TutBox?)null); v.Hand(null, null); v.ShowGuide(true, right); v.Say(say, true, true);
            }
            // a new day's sheet: nothing done yet, 180 coins
            string date = SquishSquad.Screens.Prof.DayKey(now());
            var profile = new Dictionary<string, object>
            {
                ["coins"] = 180.0, ["level"] = 5.0, ["pxp"] = 1500.0,
                ["daily"] = new Dictionary<string, object> { ["date"] = date, ["prog"] = new Dictionary<string, object>(), ["claimed"] = new Dictionary<string, object>(), ["chest"] = false },
                ["streak"] = 1.0,
            };
            At(500, () => Point(back, true, "That's your whole house! Let's go back to the *menu*. Tap here."));
            At(3600, Off);
            At(3900, () => p.Bg = menu);
            At(4700, () => Point(orb, true, "One last thing! Tap the *Daily Challenges* button."));
            At(7600, Off);
            At(7800, () => p.Sheet = new SquishSquad.Screens.DailySheetView(profile, w, h, t, now));
            At(8800, () => Lit(null, true, "These are your *Daily Challenges*! There are new ones every day."));
            At(13200, () => Lit("game", true, "Some are done in the *games*: squish, play, watch a video..."));
            At(17600, () => Lit("crib", false, "...and some in your *Crib*, looking after your squad."));
            At(22000, () => Lit("row", true, "Finish one, then tap *CLAIM*: every challenge pays *100 coins*!"));
            At(26400, () => Lit("chest", true, "Claim all *6* to open the *daily chest*: *500 coins* more!"));
            At(30800, () => { var c = p.Sheet.BoxOf("close").Value; Point(new TutBox(c.x, c.y, c.w, c.h), false, "Come back every day for new ones! Tap *X* to close."); });
            At(33800, () => { Off(); p.Sheet = null; });
            At(34400, () => { v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true); v.Say("Have fun exploring! There are hidden secrets in every place... Happy squishing!", true, true); });
            At(39600, Off);
            return p;
        }

        // step 3 end to end on one clock, as App/Tutorial drives it: the crest, the XP, LEVEL UP 1 -> 2 (its COLLECT tapped,
        // paid 600 ms after), the crest at level 2, the games collage, the gems pill, the Shop's Gems page, CRIBFLUF. TUT_BG1 / TUT_BG2: the menu screenshot with
        // the level 1 / 2 crest (default: the screenshot as it is).
        public static TutPreview Step3(float w, float h, Ticker t)
        {
            var v = new TutorialView(w, h, t);
            string bg1 = Environment.GetEnvironmentVariable("TUT_BG1") ?? "../../Reference/menu-a15", bg2 = Environment.GetEnvironmentVariable("TUT_BG2") ?? bg1;
            var p = new TutPreview { V = v, W = w, H = h, Bg = bg1, Coins = "0", Gems = "600" };
            void At(double ms, Action a) => t.SetTimeout(a, ms);
            var crest = new TutBox(1982.75f / 2.8125f, 766.72f / 2.8125f, 324.27f / 2.8125f, 296.79f / 2.8125f);
            var house = new TutBox(60.46f / 2.8125f, 38.47f / 2.8125f, 309.76f / 2.8125f, 82.44f / 2.8125f);
            // LEVEL UP's cards: level 2's road prize and its unlocks (levelpass.json, as LevelUnlocks.Cards)
            var lp = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Program.Res("LevelPass/levelpass.json"))).RootElement;
            var cards = new List<LevelUpView.Card>();
            foreach (var key in new[] { "coins-300", "room-cribfluf" })
                foreach (var c in lp.GetProperty("cards").EnumerateArray())
                    if (c.GetProperty("key").GetString() == key) cards.Add(new LevelUpView.Card { Picture = "LevelPass/" + c.GetProperty("res").GetString() + ".png" });
            v.Dim(true); v.Light(crest); v.ShowGuide(true, false);
            At(300, () => v.Say("This is your *level*. Here's a bonus: *200 XP* to reach *level 2*!"));
            At(4600, () => { v.Dim(false); v.Light(null); v.Say(null); v.ShowGuide(false, false); });
            At(5300, () =>
            {
                var lu = new LevelUpView(1, 2, cards, true, w, h, t) { Coins = 0, Gems = 600, ExpectCoins = 300 };
                lu.OnCollect = () => t.SetTimeout(() => lu.Paid(300, 0, false), 600);
                lu.OnFlown = lu.Close;   // (no chests: as LevelUpFlow)
                lu.OnDone = _ =>
                {
                    p.LU = null; p.Bg = bg2; p.Coins = "300";
                    double d = t.Now;
                    Console.WriteLine("LEVEL UP done at " + d);
                    t.SetTimeout(() => { v.Dim(true); v.Light(crest); v.ShowGuide(true, false); v.Say("Level 2! Every new *level* brings *prizes* and opens new places and games."); }, 500);
                    t.SetTimeout(() => { v.Light(null); v.ShowGuide(true, true); v.Collage(true); v.Say("Earn *XP* and *coins* by playing games!", true, true); }, 5200);
                    t.SetTimeout(() => v.Say("There are over *12 games* to explore in *Squish Squad*!", true, true), 9200);
                    t.SetTimeout(() => { v.Picture(null); v.Light(GemsPill); v.ShowGuide(true, false); v.Say("These are your *gems*! Use them to open *Epic* and *Legendary* chests, or swap them for *coins*."); }, 13700);
                    t.SetTimeout(() => { v.Light(null); v.ShowGuide(true, true); v.Picture(TutorialView.GemsShopPic, 1160, 560); v.Say("Need more *gems*? Get them in the *Shop*, on the *Gems* page!", true, true); }, 19700);
                    t.SetTimeout(() => { v.Picture(null); v.Light(house); v.ShowGuide(true, true); v.Hand(house.Cx, house.Cy); v.Say("And level 2 opened *Cribfluf*: your very own house!"); }, 25700);
                    t.SetTimeout(() => { v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); }, 29800);
                };
                p.LU = lu;
            });
            // COLLECT, once it's up (LEVEL UP's crest, name and cards come in first: ~4 s)
            At(5300 + 5200, () => { if (p.LU == null) return; var (bx, by) = p.LU.ButtonMid; p.LU.Down(bx, by); p.LU.Up(bx, by); });
            return p;
        }
        // step 4 end to end, as App/Tutorial drives it, over the house as tools/unity/house-test tutshots draws it (TUT_HOUSE:
        // the composed screens, b-*.png, 2340 x 1080): Cribfluf's welcome, its rooms, the map and back, the Catalog's
        // wall, floor and ceiling bought and put up, the 300 XP, LEVEL UP 2 -> 3 held (the kitchen and Feed the Squad, no
        // prize: AWESOME!), level 3's line. The boxes: HouseScreen.TutorialRect's, frame px x 2340 / 852 to dp (2.8125).
        public static TutPreview Step4(float w, float h, Ticker t)
        {
            var v = new TutorialView(w, h, t);
            string hd = Environment.GetEnvironmentVariable("TUT_HOUSE") ?? "house";
            var p = new TutPreview { V = v, W = w, H = h, Bg = hd + "/b-room0", Coins = "155", Gems = "600" };
            void At(double ms, Action a) => t.SetTimeout(a, ms);
            const float fk = 2340f / 852 / 2.8125f;
            TutBox Fr(double x, double y, double bw, double bh) => new TutBox((float)x * fk, (float)y * fk, (float)bw * fk, (float)bh * fk);
            var mapBtn = Fr(20, 10, 80, 66);
            var living = Fr(286 * 3 / 2.7465, 134 * 3 / 2.7465, 150 * 3 / 2.7465, 124 * 3 / 2.7465);   // (the map's middle house below its dome: the living room)
            var tab = Fr(390, 299.125 + 72, 72, 22);
            var catalog = Fr(435.094, 328.625 - 16, 55.047, 61.375);
            var tabs = new Dictionary<string, TutBox> { ["Floor"] = Fr(99.94, 347, 57.38, 28), ["Ceiling"] = Fr(163.31, 347, 65.73, 28) };
            var buyCard = new[] { Fr(119.15, 303, 53.53, 26), Fr(118.55, 303, 53.53, 26), Fr(118.84, 303, 53.53, 26) };
            var buy = Fr(414, 281.5, 258, 36);
            void Off() { v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); }
            void Point(TutBox b, bool right, string say) { v.Dim(true); v.Light(b); v.Hand(b.Cx, b.Cy); v.ShowGuide(true, right); v.Say(say, false, true); }
            At(500, () => { v.Dim(true); v.ShowGuide(true, true); v.Say("Welcome to *Cribfluf*, your squad's very own house! This is the *living room*.", true, true); });
            At(4700, () => v.Say("Cribfluf has more *rooms*: the *kitchen*, the *bathroom*, the *bedroom* and more. New *levels* open them!", true, true));
            At(9400, () => Point(mapBtn, true, "Tap the *map* to see all of your house."));
            At(11900, Off); At(12300, () => p.Bg = hd + "/b-map");
            At(12900, () => { v.ShowGuide(true, true); v.Say("This is the *map* of your house. Tap a room to go there. A room with a *lock* opens at a new *level*.", true, true); });
            At(17800, () => Point(living, true, "Let's go back to the *living room*!"));
            At(20300, Off); At(20700, () => p.Bg = hd + "/b-room0");
            At(21300, () => { v.Dim(true); v.ShowGuide(true, true); v.Say("Your living room needs new *walls*, a *floor* and a *ceiling*. Let's buy them in the *Catalog*!", true, true); v.Goal("Fix up the living room", 0, 3); });
            At(26000, () => Point(tab, true, "Tap here to open your house's *tools*."));
            At(28400, Off); At(28700, () => p.Bg = hd + "/b-drawer0");
            double t0 = 29600;
            var what = new[] { ("wallpaper", 30, "Walls"), ("floor", 45, "Floor"), ("ceiling", 70, "Ceiling") };
            for (int i = 0; i < 3; i++)
            {
                int n = i + 1; var (thing, cost, cat) = what[i]; double s = t0;
                At(s, () => Point(catalog, true, n == 1 ? "Tap *Catalog*: everything for your house is in it!" : "Open the *Catalog* again."));
                s += n == 1 ? 2700 : 2100; At(s, Off); At(s + 300, () => p.Bg = hd + $"/b-c{n}open"); s += 900;
                if (cat != "Walls")
                {
                    At(s, () => Point(tabs[cat], true, "Tap *" + cat + "*."));
                    s += 2000; At(s, Off); At(s + 300, () => p.Bg = hd + $"/b-c{n}page"); s += 800;
                }
                At(s, () => Point(buyCard[n - 1], true, $"This {thing} is *{cost} coins*. Tap its *BUY*!"));
                s += 2800; At(s, Off); At(s + 300, () => p.Bg = hd + $"/b-c{n}det"); s += 800;
                At(s, () => Point(buy, false, "Tap *Buy* to get it."));
                s += 2200; At(s, Off); At(s + 300, () => p.Bg = hd + $"/b-c{n}own"); s += 800;
                At(s, () => Point(buy, false, "It's yours! Tap *Put it up* to see it in your room."));
                s += 2700; At(s, Off); At(s + 300, () => { p.Bg = hd + $"/b-drawer{n}"; v.Goal("Fix up the living room", n, 3); }); s += 1900;
                t0 = s;
            }
            Console.WriteLine("the three bought by " + t0);
            At(t0, () => { v.Dim(true); v.ShowGuide(true, true); v.Say("Your living room looks great! Here's *300 XP* to reach *level 3*!", true, true); });
            At(t0 + 4600, () => { Off(); v.Goal(null, 0, 1); });
            // LEVEL UP 2 -> 3, held (MenuScreen.TutorialLevelUp(2, 3, true)): level 3's unlocks only, no road prize
            var lp = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Program.Res("LevelPass/levelpass.json"))).RootElement;
            var cards = new List<LevelUpView.Card>();
            foreach (var key in new[] { "room-kitchen" })
                foreach (var c in lp.GetProperty("cards").EnumerateArray())
                    if (c.GetProperty("key").GetString() == key) cards.Add(new LevelUpView.Card { Picture = "LevelPass/" + c.GetProperty("res").GetString() + ".png" });
            At(t0 + 5300, () =>
            {
                var lu = new LevelUpView(2, 3, cards, false, w, h, t) { Coins = 155, Gems = 600 };
                lu.OnFlown = lu.Close;
                lu.OnDone = _ =>
                {
                    p.LU = null;
                    Console.WriteLine("LEVEL UP done at " + t.Now);
                    t.SetTimeout(() => { v.Dim(true); v.ShowGuide(true, true); v.Say("Level 3 opened your *kitchen*! Let's go and see it.", true, true); }, 500);
                    t.SetTimeout(Off, 5000);
                };
                p.LU = lu;
            });
            At(t0 + 5300 + 5200, () => { if (p.LU == null) return; var (bx, by) = p.LU.ButtonMid; p.LU.Down(bx, by); p.LU.Up(bx, by); });
            return p;
        }
        // a film clip under the guide: <dir>/<pre>NNNN.png from t0, a frame every `ms` (the last held), one kept at a time
        string _seqDir, _seqPre; double _seqT0, _seqMs; int _seqN;
        void Clip(string dir, string pre, double t0, double ms)
        {
            _seqDir = dir; _seqPre = pre; _seqT0 = t0; _seqMs = ms;
            _seqN = Directory.GetFiles(dir, pre + "*.png").Length;
        }
        void Still(string bg) { _seqDir = null; SetBg(bg); }
        void SetBg(string bg) { if (bg == Bg) return; if (Bg != null && _seqWas) Program.Forget(Bg); _seqWas = _seqDir != null; Bg = bg; }
        bool _seqWas;

        // step 5 end to end, as App/Tutorial drives it (TUT_HOUSE: tools/unity/house-test tutshots's screens composed:
        // b-liv3, b-map3, b-kit0, b-kdrawer, b-kopen, b-kpage, b-kdet, b-kown, b-kit1s, b-kit1, b-kit1f, b-kit1g; TUT_FEED: feed-test's
        // tutorial run, f-NNNN.png every 33.3 ms (FEED_TUT=1 FEED_AT=2500,25500 FEED_FISH=23200), and its tutflow
        // pictures (TUT_FEEDFLOW: 1-games, 2-pick); TUT_UNLOCK: unlock-test seq's clips (fridge/, tub/, bed/: u-NNNN.png
        // every 50 ms, LATER pressed at 5400 / 5000 / 5000)): to the kitchen by the map, the fridge bought in the Catalog
        // (NEW GAME UNLOCKED: LATER), placed, the Food bar, the food picture, FEED SQUAD, a carrot (disliked), the fish
        // (loved), the question: Skip, LEVEL UP 3 -> 5 (COLLECT), the tub's and the bed's games, goodbye.
        public static TutPreview Step5(float w, float h, Ticker t)
        {
            var v = new TutorialView(w, h, t);
            string hd = Environment.GetEnvironmentVariable("TUT_HOUSE") ?? "house", fd = Environment.GetEnvironmentVariable("TUT_FEED") ?? "feed",
                ff = Environment.GetEnvironmentVariable("TUT_FEEDFLOW") ?? "feedflow", ud = Environment.GetEnvironmentVariable("TUT_UNLOCK") ?? "unlock";
            var p = new TutPreview { V = v, W = w, H = h, Bg = hd + "/b-liv3", Coins = "155", Gems = "600" };
            void At(double ms, Action a) => t.SetTimeout(a, ms);
            const float fk = 2340f / 852 / 2.8125f;
            TutBox Fr(double x, double y, double bw, double bh) => new TutBox((float)x * fk, (float)y * fk, (float)bw * fk, (float)bh * fk);
            var mapBtn = Fr(20, 10, 80, 66);
            var kitchen = Fr(188, 204, 131, 71);   // (the map at level 3: the left house's ground floor, lit)
            var tab = Fr(390, 299.125 + 72, 72, 22);
            var catalog = Fr(435.094, 328.625 - 16, 55.047, 61.375);
            var elec = Fr(429, 347, 92.7, 28);
            var card = Fr(121.3, 303, 53.53, 26);
            var buy = Fr(414, 281.5, 258, 36);
            var later = new TutBox(279.758f, 318, 107.922f, 54);   // (UnlockView.ButtonBox("later"), dp)
            var needs = Fr(852 - 12 - 172, 393 - 12 - 52, 172, 52);
            var feedBtn = Fr(852 - 22 - 142.672, 14, 142.672, 34);
            var feedCard = new TutBox(25.405f, 80.122f, 475.847f, 279.45f);
            var tile = new TutBox(367.145f, 74.26f, 97.71f, 128.977f);
            var carrot = new TutBox(240, 185.111f, 52, 52);
            var fish = new TutBox(634, 91.778f, 52, 52);
            void Off() { v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); }
            void Point(TutBox b, bool right, string say) { v.Dim(true); v.Light(b); v.Hand(b.Cx, b.Cy); v.ShowGuide(true, right); v.Say(say, false, true); }
            void Talk(string say) { v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true); v.Say(say, true, true); }
            // the kitchen, by the map
            At(500, () => Point(mapBtn, true, "Let's go to your new *kitchen*! Tap the *map*."));
            At(3300, Off); At(3600, () => p.Still(hd + "/b-map3"));
            At(4200, () => Point(kitchen, true, "Tap the *kitchen*!"));
            At(6400, Off); At(6800, () => p.Still(hd + "/b-kit0"));
            At(7400, () => { Talk("This is your *kitchen*! Your squad eats here... but there's no *fridge* yet."); v.Goal("Buy a fridge", 0, 1); });
            At(11800, () => v.Say("A fridge opens a new game: *Feed the Squad*! Let's buy one in the *Catalog*.", true, true));
            // the Catalog: Electronics, the Mini Fridge, Buy
            At(16300, () => Point(tab, true, "Tap here to open your house's *tools*."));
            At(18700, Off); At(19000, () => p.Still(hd + "/b-kdrawer"));
            At(19900, () => Point(catalog, true, "Open the *Catalog* again."));
            At(22000, Off); At(22300, () => p.Still(hd + "/b-kopen"));
            At(23200, () => Point(elec, true, "Tap *Electronics*."));
            At(25200, Off); At(25500, () => p.Still(hd + "/b-kpage"));
            At(26300, () => Point(card, true, "This fridge is *125 coins*. Tap its *BUY*!"));
            At(29100, Off); At(29400, () => p.Still(hd + "/b-kdet"));
            At(30200, () => Point(buy, false, "Tap *Buy* to get it."));
            // NEW GAME UNLOCKED! (the fridge opened Feed the Squad): LATER
            const double U0 = 32700;
            At(32400, Off);
            At(U0, () => { p.Clip(ud + "/fridge", "u-", U0, 50); v.Goal("Buy a fridge", 1, 1); });
            At(U0 + 2400, () => { v.Dim(true); v.Light(later); v.Hand(later.Cx, later.Cy); v.ShowGuide(true, false); v.Say("A new game! We'll play it in a moment: tap *LATER* first.", false, true); });
            At(U0 + 5300, Off);
            At(U0 + 8000, () => p.Still(hd + "/b-kown"));
            At(U0 + 8400, () => Point(buy, false, "It's yours! Tap *Place it* to put it in your kitchen."));
            // the fridge in: the Food bar, the food, FEED SQUAD
            At(U0 + 11100, Off); At(U0 + 11400, () => p.Still(hd + "/b-kit1s"));
            // Mittens came along on the map's trip: tapped, his needs card comes up (b-kit1: picked, the card)
            var squishy = Fr(481, 205, 78, 89);
            At(U0 + 12300, () => { v.Goal(null, 0, 1); Point(squishy, true, "Your squishies live in your house too! Tap *Mittens* to see how Mittens is doing."); });
            At(U0 + 16000, Off); At(U0 + 16100, () => p.Still(hd + "/b-kit1"));
            double k0 = U0 + 16900;
            At(k0, () => { v.Goal(null, 0, 1); v.Dim(true); v.Light(needs); v.ShowGuide(true, false); v.Say("This is *Mittens*'s *Food* bar. It goes down over time, and faster after playing games.", true, true); });
            At(k0 + 4800, () => v.Say("Fill it up by *feeding* Mittens! The *Bath* and *Sleep* bars come later, with their own games.", true, true));
            At(k0 + 9600, () => { v.Light(null); v.ShowGuide(true, true); v.Picture(TutorialView.FoodCatPic, 1160, 560); v.Say("Your kitchen came with *5* of each starter food. For more, buy them in the *Catalog*'s *Food* tab!", true, true); });
            At(k0 + 15600, () => { v.Picture(null); Point(feedBtn, false, "Now let's feed Mittens! Tap *FEED SQUAD*."); });
            // Feed the Squad: its card, Mittens, a carrot, then the fish
            At(k0 + 18200, Off); At(k0 + 18500, () => p.Still(ff + "/1-games"));
            At(k0 + 19400, () => Point(feedCard, true, "Tap *Feed the Squad* to play!"));
            At(k0 + 21600, Off); At(k0 + 21900, () => p.Still(ff + "/2-pick"));
            At(k0 + 22700, () => Point(tile, true, "Who's hungry? Pick *Mittens*!"));
            double F0 = k0 + 25200;
            At(F0 - 300, Off);
            At(F0, () => p.Clip(fd, "f-", F0, 1000 / 30.0));
            At(F0 + 900, () => { v.Dim(false); v.Light(carrot); v.Hand(carrot.Cx, carrot.Cy); v.ShowGuide(true, true); v.Say("Drag the *carrot* onto Mittens!", false, true); });
            At(F0 + 2500, () => { v.Light(null); v.Hand(null, null); });   // (a food in the hand: out of its way)
            At(F0 + 5200, Off);
            At(F0 + 12100, () => Talk("Yuck! Mittens doesn't like *carrots*. Every squishy *loves* some foods and *dislikes* others."));
            At(F0 + 17300, () => v.Say("A *loved* food fills the bar the most. One it dislikes takes a little *off*!", true, true));
            At(F0 + 23200, () => { v.Dim(false); v.Light(fish); v.Hand(fish.Cx, fish.Cy); v.ShowGuide(true, true); v.Say("Here's a *fish*: Mittens's favourite! Give it a try.", false, true); });
            At(F0 + 25500, () => { v.Light(null); v.Hand(null, null); });
            At(F0 + 28200, Off);
            At(F0 + 40200, () => Talk("Mittens *loves* it! See how much the bar went up?"));
            At(F0 + 44700, Off); At(F0 + 45000, () => p.Still(hd + "/b-kit1f"));
            // the question: Skip
            double C0 = F0 + 45500;
            At(C0, () => { v.Dim(true); v.ShowGuide(true, true); v.Say("That's how to look after your squad! Want me to show you more, or skip the rest of the tutorial?", false, true); v.Choice("Show me more", "Skip tutorial"); });
            At(C0 + 5000, () => v.Pick(1));
            At(C0 + 5350, () => { v.Choice(null, null); Talk("No problem! Here's a head start: *level 5*, a free *bathtub* and a free *bed*!"); });
            At(C0 + 9800, Off);
            // LEVEL UP 3 -> 5: the road's prizes (400 coins, 30 gems) and the levels' unlocks (LevelUnlocks.Cards)
            var lp = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Program.Res("LevelPass/levelpass.json"))).RootElement;
            var cards = new List<LevelUpView.Card>();
            foreach (var key in new[] { "coins-400", "room-bathroom", "gems-30", "tier-1", "room-bedroom" })
                foreach (var c in lp.GetProperty("cards").EnumerateArray())
                    if (c.GetProperty("key").GetString() == key) cards.Add(new LevelUpView.Card { Picture = "LevelPass/" + c.GetProperty("res").GetString() + ".png" });
            At(C0 + 10300, () =>
            {
                var lu = new LevelUpView(3, 5, cards, true, w, h, t) { Coins = 30, Gems = 600, ExpectCoins = 400, ExpectGems = 30 };
                lu.OnCollect = () => t.SetTimeout(() => lu.Paid(400, 30, false), 600);
                lu.OnFlown = lu.Close;
                lu.OnDone = _ =>
                {
                    p.LU = null;
                    double r1 = t.Now + 600, r2 = r1 + 7900, e = r2 + 7900;
                    Console.WriteLine("LEVEL UP done at " + t.Now + "; the tub's game at " + r1 + ", the bed's at " + r2 + ", goodbye at " + (e + 400));
                    // NEW GAME UNLOCKED! for each gift's game: Bubble Scrub, Shh! Sleepover (LATER)
                    foreach (var (r, dir) in new[] { (r1, "tub"), (r2, "bed") })
                    {
                        t.SetTimeout(() => p.Clip(ud + "/" + dir, "u-", r, 50), r - t.Now);
                        t.SetTimeout(() => { v.Dim(true); v.Light(later); v.Hand(later.Cx, later.Cy); v.ShowGuide(true, false); v.Say("Tap *LATER*: you can play it any time in its room!", false, true); }, r + 2400 - t.Now);
                        t.SetTimeout(Off, r + 4900 - t.Now);
                    }
                    t.SetTimeout(() => p.Still(hd + "/b-kit1g"), e - t.Now);   // (Bath and Sleep open now: the needs card has three rows)
                    t.SetTimeout(() => Talk("Have fun exploring! There are hidden secrets in every place... Happy squishing!"), e + 400 - t.Now);
                    t.SetTimeout(Off, e + 5600 - t.Now);
                };
                p.LU = lu;
            });
            At(C0 + 10300 + 5200, () => { if (p.LU == null) return; var (bx, by) = p.LU.ButtonMid; p.LU.Down(bx, by); p.LU.Up(bx, by); });
            Console.WriteLine($"the unlock at {U0}, the feeding at {F0}, the question at {C0}");
            return p;
        }

        // step 6 end to end, as App/Tutorial drives it (TUT_HOUSE: house-test tutshots's step 6 screens composed: b-map4,
        // b-bath0, b-bdrawer, b-bopen, b-bpage, b-bdet, b-bown, b-bath1, b-bath1n, b-bath1g; TUT_KITCHEN: step 5's, b-kit1f;
        // TUT_BATH: bath-test tutvideo's bath, f-NNNN.png every 33.3 ms; TUT_BATHFLOW: its stills f-0000 (BATHROOM GAMES) and
        // f-0001 (WHO NEEDS A BATH?); TUT_UNLOCK: unlock-test seq's tubbuy/ (case tub over b-bown, LATER at 5400)): Show me
        // more, the 400 XP, LEVEL UP 3 -> 4 (COLLECT: 400 coins), to the bathroom by the map, the tub bought in the Catalog
        // (NEW GAME UNLOCKED: LATER), placed, Mittens muddy (tapped: Food and Bath), BATHROOM GAMES, the bath, all clean.
        public static TutPreview Step6(float w, float h, Ticker t)
        {
            var v = new TutorialView(w, h, t);
            string hd = Environment.GetEnvironmentVariable("TUT_HOUSE") ?? "house", kd = Environment.GetEnvironmentVariable("TUT_KITCHEN") ?? hd,
                bd = Environment.GetEnvironmentVariable("TUT_BATH") ?? "bath", bf = Environment.GetEnvironmentVariable("TUT_BATHFLOW") ?? "bathflow",
                ud = Environment.GetEnvironmentVariable("TUT_UNLOCK") ?? "unlock";
            var p = new TutPreview { V = v, W = w, H = h, Bg = kd + "/b-kit1f", Coins = "30", Gems = "600" };
            void At(double ms, Action a) => t.SetTimeout(a, ms);
            const float fk = 2340f / 852 / 2.8125f;
            TutBox Fr(double x, double y, double bw, double bh) => new TutBox((float)x * fk, (float)y * fk, (float)bw * fk, (float)bh * fk);
            var mapBtn = Fr(20, 10, 80, 66);
            var bathroom = Fr(466, 172, 124, 64);   // (the map at level 4: the right house's upper floor, lit)
            var tab = Fr(390, 299.125 + 72, 72, 22);
            var catalog = Fr(435.094, 328.625 - 16, 55.047, 61.375);
            var furniture = Fr(235.05, 347, 82.11, 28);
            var card = Fr(121.3, 303, 53.53, 26);
            var buy = Fr(414, 281.5, 258, 36);
            var later = new TutBox(279.758f, 318, 107.922f, 54);   // (UnlockView.ButtonBox("later"), dp)
            var squishy = Fr(481, 205, 78, 89);
            var needs = Fr(852 - 12 - 172, 393 - 12 - 72, 172, 72);   // (two rows: Food and Bath)
            var bathBtn = Fr(852 - 22 - 168.81, 14, 168.81, 34);
            var bathCard = new TutBox(25.405f, 80.122f, 475.847f, 279.45f);   // (BathFlowView.BoxOf: bath-test tutvideo's boxes.txt)
            var bathGo = new TutBox(435.911f, 302.222f, 351.289f, 45.511f);
            void Off() { v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); }
            void Point(TutBox b, bool right, string say) { v.Dim(true); v.Light(b); v.Hand(b.Cx, b.Cy); v.ShowGuide(true, right); v.Say(say, false, true); }
            void Talk(string say) { v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true); v.Say(say, true, true); }
            // the question (step 5's end): Show me more
            At(500, () => { v.Dim(true); v.ShowGuide(true, true); v.Say("That's how to look after your squad! Want me to show you more, or skip the rest of the tutorial?", false, true); v.Choice("Show me more", "Skip tutorial"); });
            At(5500, () => v.Pick(0));
            At(5850, () => { v.Choice(null, null); Talk("Let's keep going! Here's *400 XP* to reach *level 4*!"); });
            At(10300, Off);
            // LEVEL UP 3 -> 4: level 4's road prize (400 coins) and its unlock (the bathroom)
            var lp = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Program.Res("LevelPass/levelpass.json"))).RootElement;
            var cards = new List<LevelUpView.Card>();
            foreach (var key in new[] { "coins-400", "room-bathroom" })
                foreach (var c in lp.GetProperty("cards").EnumerateArray())
                    if (c.GetProperty("key").GetString() == key) cards.Add(new LevelUpView.Card { Picture = "LevelPass/" + c.GetProperty("res").GetString() + ".png" });
            At(10800, () =>
            {
                var lu = new LevelUpView(3, 4, cards, true, w, h, t) { Coins = 30, Gems = 600, ExpectCoins = 400 };
                lu.OnCollect = () => t.SetTimeout(() => lu.Paid(400, 0, false), 600);
                lu.OnFlown = lu.Close;
                lu.OnDone = _ => { p.LU = null; p.Coins = "430"; Rest(t.Now); };
                p.LU = lu;
            });
            At(10800 + 5200, () => { if (p.LU == null) return; var (bx, by) = p.LU.ButtonMid; p.LU.Down(bx, by); p.LU.Up(bx, by); });
            // the rest, from LEVEL UP's end
            void Rest(double r0)
            {
                void A(double ms, Action a) => t.SetTimeout(a, r0 + ms - t.Now);
                Console.WriteLine("LEVEL UP done at " + r0);
                A(500, () => Talk("Level 4 opened your *bathroom*! Let's go and see it."));
                A(4700, () => Point(mapBtn, true, "Let's go to your new *bathroom*! Tap the *map*."));
                A(7500, Off); A(7800, () => p.Still(hd + "/b-map4"));
                A(8400, () => Point(bathroom, true, "Tap the *bathroom*!"));
                A(10600, Off); A(11000, () => p.Still(hd + "/b-bath0"));
                A(11600, () => { Talk("This is your *bathroom*! Squishies get muddy playing... but there's no *tub* yet."); v.Goal("Buy a tub", 0, 1); });
                A(16200, () => v.Say("A tub opens a new game: *Bubble Scrub*! Let's buy one in the *Catalog*.", true, true));
                // the Catalog: Furniture, the Clawfoot Tub, Buy
                A(20700, () => Point(tab, true, "Tap here to open your house's *tools*."));
                A(23100, Off); A(23400, () => p.Still(hd + "/b-bdrawer"));
                A(24300, () => Point(catalog, true, "Open the *Catalog* again."));
                A(26400, Off); A(26700, () => p.Still(hd + "/b-bopen"));
                A(27600, () => Point(furniture, true, "Tap *Furniture*."));
                A(29600, Off); A(29900, () => p.Still(hd + "/b-bpage"));
                A(30700, () => Point(card, true, "This tub is *125 coins*. Tap its *BUY*!"));
                A(33500, Off); A(33800, () => p.Still(hd + "/b-bdet"));
                A(34600, () => Point(buy, false, "Tap *Buy* to get it."));
                // NEW GAME UNLOCKED! (the tub opened Bubble Scrub): LATER
                double U0 = 37100;
                A(36800, Off);
                A(U0, () => { p.Clip(ud + "/tubbuy", "u-", t.Now, 50); v.Goal("Buy a tub", 1, 1); p.Coins = "305"; });
                A(U0 + 2400, () => { v.Dim(true); v.Light(later); v.Hand(later.Cx, later.Cy); v.ShowGuide(true, false); v.Say("A new game! We'll play it in a moment: tap *LATER* first.", false, true); });
                A(U0 + 5300, Off);
                A(U0 + 8000, () => p.Still(hd + "/b-bown"));
                A(U0 + 8400, () => Point(buy, false, "It's yours! Tap *Place it* to put it in your bathroom."));
                // the tub in; Mittens came along, muddy: tapped, his needs card (Food and Bath)
                A(U0 + 11100, Off); A(U0 + 11400, () => p.Still(hd + "/b-bath1"));
                A(U0 + 12300, () => { v.Goal(null, 0, 1); Point(squishy, true, "Uh oh, Mittens got *muddy*! Tap *Mittens* to see."); });
                A(U0 + 15300, Off); A(U0 + 15400, () => p.Still(hd + "/b-bath1n"));
                double k0 = U0 + 16200;
                A(k0, () => { v.Dim(true); v.Light(needs); v.ShowGuide(true, false); v.Say("Now there's a *Bath* bar too! It goes down over time, and Mittens's is low.", true, true); });
                A(k0 + 4800, () => v.Say("A bath in *Bubble Scrub* fills it up. Let's give Mittens a bath!", true, true));
                A(k0 + 9300, () => Point(bathBtn, false, "Tap *BATHROOM GAMES*."));
                // Bubble Scrub: its card, BATH TIME, the bath
                A(k0 + 11800, Off); A(k0 + 12100, () => p.Still(bf + "/f-0000"));
                A(k0 + 13000, () => Point(bathCard, true, "Tap *Bubble Scrub* to play!"));
                A(k0 + 15200, Off); A(k0 + 15500, () => p.Still(bf + "/f-0001"));
                A(k0 + 16300, () => Point(bathGo, false, "The dirty ones are picked for you. Tap *BATH TIME*!"));
                double B0 = k0 + 19100;
                A(B0 - 300, Off);
                A(B0, () => p.Clip(bd, "f-", t.Now, 1000 / 30.0));
                A(B0 + 1900, () => Talk("The line under the tub says which *tool* to pick. Scrub off all the dirt, then rinse with the *water*!"));
                A(B0 + 5600, Off);
                A(B0 + 21500, () => Talk("Mittens is squeaky clean! See the *Bath* bar fill up?"));
                A(B0 + 26000, Off); A(B0 + 26400, () => p.Still(hd + "/b-bath1g"));
                A(B0 + 27000, () => Talk("Give your squad a *bath* whenever they get muddy. They love it!"));
                A(B0 + 31500, Off);
                Console.WriteLine($"the unlock at {r0 + U0}, the bath at {r0 + B0}, the end at {r0 + B0 + 31500}");
            }
            return p;
        }

        // step 7 (2026-12-16): the bath's goodbye, then 500 XP, LEVEL UP 4 -> 5 (30 gems, tier 1, the bedroom), the map to
        // the bedroom, the bed BED-015 bought in the Catalog (125: 305 -> 180; NEW GAME UNLOCKED: LATER), placed, Mittens
        // yawning, the needs card's three rows, BEDROOM GAMES, Shh! Sleepover: its card, LET'S GO, REGULAR, EASY, the
        // night's card (what to do), PLAY, a night played (bedroom-test tutvideo), the result, goodbye.
        // Env: TUT_HOUSE (h7c: the bedroom's shots), TUT_BATH (h6c: the bathroom it starts in), TUT_SLEEP (the night's
        // frames), TUT_SLEEPST (BEDROOM GAMES and WHO'S SLEEPING OVER?), TUT_UNLOCK (bedbuy/).
        public static TutPreview Step7(float w, float h, Ticker t)
        {
            var v = new TutorialView(w, h, t);
            string hd = Environment.GetEnvironmentVariable("TUT_HOUSE") ?? "house", bd = Environment.GetEnvironmentVariable("TUT_BATH") ?? hd,
                zd = Environment.GetEnvironmentVariable("TUT_SLEEP") ?? "sleep", zs = Environment.GetEnvironmentVariable("TUT_SLEEPST") ?? "sleepst",
                ud = Environment.GetEnvironmentVariable("TUT_UNLOCK") ?? "unlock";
            var p = new TutPreview { V = v, W = w, H = h, Bg = bd + "/b-bath1", Coins = "305", Gems = "600" };
            void At(double ms, Action a) => t.SetTimeout(a, ms);
            const float fk = 2340f / 852 / 2.8125f;
            TutBox Fr(double x, double y, double bw, double bh) => new TutBox((float)x * fk, (float)y * fk, (float)bw * fk, (float)bh * fk);
            var mapBtn = Fr(20, 10, 80, 66);
            var bedroom = Fr(190, 156, 126, 50);   // (the map at level 5: the left house's upper floor)
            var tab = Fr(390, 299.125 + 72, 72, 22);
            var catalog = Fr(435.094, 328.625 - 16, 55.047, 61.375);
            var furniture = Fr(235.05, 347, 82.11, 28);
            var card = Fr(121.3, 303, 53.53, 26);
            var buy = Fr(414, 281.5, 258, 36);
            var later = new TutBox(279.758f, 318, 107.922f, 54);   // (UnlockView.ButtonBox("later"), dp)
            var squishy = Fr(481, 205, 78, 89);
            var needs = Fr(852 - 12 - 172, 393 - 12 - 92, 172, 92);   // (three rows: Food, Bath and Sleep)
            var sleepBtn = Fr(852 - 22 - 160.33, 14, 160.33, 34);
            // (SleepFlowView.BoxOf, dp: bedroom-test tutvideo's boxes.txt)
            var sleepCard = new TutBox(25.405f, 80.122f, 475.847f, 279.45f);
            var sleepGo = new TutBox(650.26f, 329.282f, 166.107f, 37.13f);
            var regular = new TutBox(33, 64, 372, 232);
            var easy = new TutBox(205, 81, 132.667f, 196);
            var play = new TutBox(424, 330, 170, 44);
            void Off() { v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); }
            void Point(TutBox b, bool right, string say) { v.Dim(true); v.Light(b); v.Hand(b.Cx, b.Cy); v.ShowGuide(true, right); v.Say(say, false, true); }
            void Talk(string say) { v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true); v.Say(say, true, true); }
            // the bath's goodbye (step 6's end), then the XP
            At(500, () => Talk("Give your squad a *bath* whenever they get muddy. They love it!"));
            At(4800, () => Talk("You're doing great! Here's *500 XP* to reach *level 5*!"));
            At(9100, Off);
            // LEVEL UP 4 -> 5: level 5's road prize (30 gems), tier 1, the bedroom
            var lp = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Program.Res("LevelPass/levelpass.json"))).RootElement;
            var cards = new List<LevelUpView.Card>();
            foreach (var key in new[] { "gems-30", "tier-1", "room-bedroom" })
                foreach (var c in lp.GetProperty("cards").EnumerateArray())
                    if (c.GetProperty("key").GetString() == key) cards.Add(new LevelUpView.Card { Picture = "LevelPass/" + c.GetProperty("res").GetString() + ".png" });
            At(9600, () =>
            {
                var lu = new LevelUpView(4, 5, cards, true, w, h, t) { Coins = 305, Gems = 600, ExpectGems = 30 };
                lu.OnCollect = () => t.SetTimeout(() => lu.Paid(0, 30, false), 600);
                lu.OnFlown = lu.Close;
                lu.OnDone = _ => { p.LU = null; p.Gems = "630"; Rest(t.Now); };
                p.LU = lu;
            });
            At(9600 + 6200, () => { if (p.LU == null) return; var (bx, by) = p.LU.ButtonMid; p.LU.Down(bx, by); p.LU.Up(bx, by); });
            void Rest(double r0)
            {
                void A(double ms, Action a) => t.SetTimeout(a, r0 + ms - t.Now);
                Console.WriteLine("LEVEL UP done at " + r0);
                A(500, () => Talk("Level 5 opened your *bedroom*! Let's go and see it."));
                A(4700, () => Point(mapBtn, true, "Let's go to your new *bedroom*! Tap the *map*."));
                A(7500, Off); A(7800, () => p.Still(hd + "/d-map5"));
                A(8400, () => Point(bedroom, true, "Tap the *bedroom*!"));
                A(10600, Off); A(11000, () => p.Still(hd + "/d-bed0"));
                A(11600, () => { Talk("This is your *bedroom*! Squishies get sleepy after a busy day... but there's no *bed* yet."); v.Goal("Buy a bed", 0, 1); });
                A(16700, () => v.Say("A bed opens a new game: *Shh! Sleepover*! Let's buy one in the *Catalog*.", true, true));
                // the Catalog: Furniture, the Foam Mattress, Buy
                A(21200, () => Point(tab, true, "Tap here to open your house's *tools*."));
                A(23600, Off); A(23900, () => p.Still(hd + "/d-drawer"));
                A(24800, () => Point(catalog, true, "Open the *Catalog* again."));
                A(26900, Off); A(27200, () => p.Still(hd + "/d-open"));
                A(28100, () => Point(furniture, true, "Tap *Furniture*."));
                A(30100, Off); A(30400, () => p.Still(hd + "/d-page"));
                A(31200, () => Point(card, true, "This bed is *125 coins*. Tap its *BUY*!"));
                A(34000, Off); A(34300, () => p.Still(hd + "/d-det"));
                A(35100, () => Point(buy, false, "Tap *Buy* to get it."));
                // NEW GAME UNLOCKED! (the bed opened Shh! Sleepover): LATER
                double U0 = 37600;
                A(37300, Off);
                A(U0, () => { p.Clip(ud + "/bedbuy", "u-", t.Now, 50); v.Goal("Buy a bed", 1, 1); p.Coins = "180"; });
                A(U0 + 2400, () => { v.Dim(true); v.Light(later); v.Hand(later.Cx, later.Cy); v.ShowGuide(true, false); v.Say("A new game! We'll play it in a moment: tap *LATER* first.", false, true); });
                A(U0 + 5300, Off);
                A(U0 + 8000, () => p.Still(hd + "/d-own"));
                A(U0 + 8400, () => Point(buy, false, "It's yours! Tap *Place it* to put it in your bedroom."));
                // the bed in; Mittens came along, sleepy: tapped, his needs card (Food, Bath and Sleep)
                A(U0 + 11100, Off); A(U0 + 11400, () => p.Still(hd + "/d-bed1s"));
                A(U0 + 12300, () => { v.Goal(null, 0, 1); Point(squishy, true, "Mittens is *yawning*! Tap *Mittens* to see."); });
                A(U0 + 15300, Off); A(U0 + 15400, () => p.Still(hd + "/d-bed1n"));
                double k0 = U0 + 16200;
                A(k0, () => { v.Dim(true); v.Light(needs); v.ShowGuide(true, false); v.Say("Now there's a *Sleep* bar too! It goes down over time, and Mittens's is low.", true, true); });
                A(k0 + 4800, () => v.Say("A night in *Shh! Sleepover* fills it up. Let's have a sleepover!", true, true));
                A(k0 + 9300, () => Point(sleepBtn, false, "Tap *BEDROOM GAMES*."));
                // Shh! Sleepover: its card, LET'S GO, then the night's clip (the hub, EASY, the card, the night, the result)
                A(k0 + 11800, Off); A(k0 + 12100, () => p.Still(zs + "/f-0000"));
                A(k0 + 13000, () => Point(sleepCard, true, "Tap *Shh! Sleepover* to play!"));
                A(k0 + 15200, Off); A(k0 + 15500, () => p.Still(zs + "/f-0001"));
                A(k0 + 16300, () => Point(sleepGo, false, "The sleepiest are picked for you. Tap *LET'S GO*!"));
                double G0 = k0 + 19100;
                A(G0 - 300, Off);
                A(G0, () => p.Clip(zd, "f-", t.Now, 1000 / 30.0));
                // (the clip's moments, tutvideo's events.txt: levels 2664, the card 5295, the night 14818, the result 52081)
                A(G0 + 1300, () => Point(regular, true, "Tap *REGULAR MODE*."));
                A(G0 + 2500, Off);
                A(G0 + 2950, () => Point(easy, true, "Let's start *EASY*. Tap it!"));
                A(G0 + 5100, Off);
                A(G0 + 5700, () => Talk("*Hold* anywhere for a pillow fight! When you see *feet* under the door, *let go* and hide before Mama Paws looks in!"));
                A(G0 + 11600, () => Point(play, false, "Tap *PLAY*!"));
                A(G0 + 14600, Off);
                A(G0 + 52700, () => Talk("What a night! A sleepover fills up Mittens's *Sleep* bar."));
                A(G0 + 57300, Off); A(G0 + 57700, () => p.Still(hd + "/d-bed1g"));
                A(G0 + 58300, () => Talk("Have a *sleepover* whenever your squad gets sleepy. Sweet dreams!"));
                A(G0 + 62800, Off);
                Console.WriteLine($"the unlock at {r0 + U0}, the night at {r0 + G0}, the end at {r0 + G0 + 62800}");
            }
            return p;
        }

        static string F(double v) => v.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);

        // the two pills as the menu draws them (HudArt), over the screenshot's own (it shows 100 and 600)
        void Wallet(List<SquishSquad.Ui.Screens.ScreenPiece> l)
        {
            foreach (var (id, x0, text, was, gem) in new[] { ("coins", CoinsX, Coins, "100", false), ("gems", GemsX, Gems, "600", true) })
            {
                float x = x0 + WalletDx;
                float bw = Math.Max(HudArt.PillWidth(was), HudArt.PillWidth(text));
                l.Add(Kit.Piece("w-" + id, HudArt.PillBody(bw), x, PillY, 1, null, 12));
                l.Add(Kit.Piece("w-" + id + "-n", HudArt.PillDigits(text, bw), x, PillY, 1, null, 4));
                var ic = gem ? (x: -11.16f, y: -5.24f, w: 41.24f, h: 46.22f) : (x: -16.09f, y: -8.08f, w: 50.49f, h: 50.84f);
                l.Add(new SquishSquad.Ui.Screens.ScreenPiece { Id = "w-" + id + "-i", Picture = gem ? "Menu/hud/pill-gems" : "Menu/hud/pill-coins", W = ic.w, H = ic.h, Transform = SquishSquad.Vector.Affine.Translate(x + ic.x, PillY + ic.y), Margin = 0 });
            }
        }
        public void Down(float x, float y) { }
        public void Move(float x, float y) { }
        public void Up(float x, float y) { }
    }
}
