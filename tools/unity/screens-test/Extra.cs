// The other screens' views for Program.Make.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Screens;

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
            case "scr-tut-all": return TutPreview.All(W, H, t);
            case "scr-tut-hi": case "scr-tut-gift": case "scr-tut-play": case "scr-tut-cards": case "scr-tut-pick": case "scr-tut-goal": case "scr-tut-back":
                return TutPreview.Make(preview, W, H, t);
            case "scr-stats": case "scr-stats-new": return new StatsView(all, profile, W, H, t);
            case "scr-settings": return new SettingsView("Mia", false, W, H, t) { Version = "1.0" };
            // a debug build's (the DEVELOPER section: FPS counter, Test wallet; 2026-11-28)
            case "scr-settings-tester": case "scr-settings-dev": return new SettingsView("Mia", true, W, H, t) { Version = "1.0", Wallet = new TestWalletView(t, 2450, 85, 4) };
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
        public static TutPreview Make(string preview, float w, float h, Ticker t)
        {
            var v = new TutorialView(w, h, t);
            var p = new TutPreview { V = v, W = w, H = h, Bg = preview == "scr-tut-cards" ? "../../Reference/park-a15" : "../../Reference/menu-a15" };
            float k = h / 384f;
            switch (preview)
            {
                case "scr-tut-hi":
                    v.Dim(true); v.ShowGuide(true, false);
                    t.SetTimeout(() => v.Say("Hi, I'm *Mittens*! Welcome to Squish Squad!"), 300);
                    break;
                case "scr-tut-gift":
                    v.Dim(true);
                    v.GiftCounters(521, 12.5f, 626, 12.5f);   // (the menu screenshot's pills, measured on it)
                    v.Gift(250, 200, 0, 600);
                    t.SetTimeout(() => v.Hand(v.GiftBox.Cx + 10, v.GiftBox.Cy + 10), 900);
                    t.SetTimeout(() => { v.Hand(null, null); v.OpenGift(); }, 2200);
                    break;
                case "scr-tut-play":
                {
                    // the menu's PLAY (menu.json: 8, 813, 666 x 259 px of the A15's 2340 x 1080)
                    var b = new TutBox(8 / 2.8125f, 813 / 2.8125f, 666 / 2.8125f, 259 / 2.8125f);
                    v.Dim(true); v.Light(b); v.ShowGuide(true, true); v.Hand(b.Cx, b.Cy);
                    t.SetTimeout(() => v.Say("Tap *PLAY* to go to the Game Park!", false), 300);
                    break;
                }
                case "scr-tut-cards":
                {
                    var b = new TutBox(355, 64, 316, 300);
                    v.Dim(true); v.Light(b); v.ShowGuide(true, false);
                    t.SetTimeout(() => v.Say("These are the *game cards*! Every game earns you *coins* and *XP*."), 300);
                    break;
                }
                case "scr-tut-goal":
                    v.Goal("Earn 100 coins", 0, 100);
                    for (int i = 1; i <= 8; i++) { int n = i * 5; t.SetTimeout(() => v.Goal("Earn 100 coins", n, 100), 300 + i * 150); }
                    break;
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
        // squish-2d-mittens.png.
        public static TutPreview All(float w, float h, Ticker t)
        {
            var v = new TutorialView(w, h, t);
            var p = new TutPreview { V = v, W = w, H = h, Bg = "../../Reference/menu-a15" };
            string shots = Environment.GetEnvironmentVariable("TUT_SHOTS") ?? "";
            void At(double ms, Action a) => t.SetTimeout(a, ms);
            var play = new TutBox(8 / 2.8125f, 813 / 2.8125f, 666 / 2.8125f, 259 / 2.8125f);
            var card = new TutBox(355, 64, 316, 300);
            var twoD = new TutBox(428, 122, 194, 169);
            var back = new TutBox(14, 14, 34, 38);
            v.Dim(true); v.ShowGuide(true, false);
            v.Say("Hi, I'm *Mittens*! Welcome to Squish Squad!");
            At(3000, () => v.Say("I'll show you around. But first... I have a *welcome gift* for you!"));
            At(6200, () => { v.Say(null); v.ShowGuide(false, false); v.GiftCounters(521, 12.5f, 626, 12.5f); v.Gift(250, 200, 0, 600); });
            At(7100, () => v.Hand(v.GiftBox.Cx + 10, v.GiftBox.Cy + 10));
            At(8600, () => { v.Hand(null, null); v.OpenGift(); });
            At(11600, () => { v.EndGift(); v.ShowGuide(true, false); v.Say("*600 gems* and *200 coins*, all yours! Now let's go play!"); });
            At(15000, () => { v.Light(play); v.ShowGuide(true, true); v.Say("Tap *PLAY* to go to the Game Park!", false); v.Hand(play.Cx, play.Cy); });
            At(18200, () => { v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); });
            At(18700, () => p.Bg = "../../Reference/park-a15");
            At(19800, () => { v.Dim(true); v.Light(card); v.ShowGuide(true, false); v.Say("These are the *game cards*! Every game earns you *coins* and *XP*."); });
            At(23300, () => { v.Say("Let's start with *Squish Time*! Tap its card.", false); v.Hand(card.Cx, card.Cy + card.H * 0.2f); });
            At(25800, () => { v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, false); });
            At(26300, () => p.Bg = shots + "/squish-pick");
            At(26700, () => { v.Dim(true); v.Light(twoD); v.ShowGuide(true, false); v.Say("Pick *2D* to squish me!", false); v.Hand(twoD.Cx, twoD.Cy); });
            At(29200, () => { v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, false); });
            At(29700, () => p.Bg = shots + "/squish-2d-mittens");
            At(30400, () => { v.Dim(true); v.ShowGuide(true, true); v.Say("*Tap* me for 1 coin, *hold* me for 2, and *rub* me to earn coins fast!"); });
            At(34600, () => v.Say("Earn *100 coins* to finish!"));
            At(37000, () => { v.Dim(false); v.Say(null); v.ShowGuide(false, true); v.Goal("Earn 100 coins", 0, 100); });
            int earned = 0;
            for (int i = 0; i < 26; i++) { int gain = i % 3 == 2 ? 5 : i % 3 == 1 ? 2 : 1; At(37600 + i * 160, () => { earned = Math.Min(100, earned + gain * 2); v.Goal("Earn 100 coins", earned, 100); }); }
            At(42000, () => v.Goal("Earn 100 coins", 100, 100));
            At(42600, () => { v.Dim(true); v.ShowGuide(true, true); v.Say("You did it, *100 coins*! You're a squishing star!"); });
            At(45600, () => { v.Goal(null, 0, 1); v.Light(back); v.Say("Now tap the *back* button to go back.", false); v.Hand(back.Cx, back.Cy); });
            At(48800, () => { v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); });
            At(49300, () => p.Bg = "../../Reference/park-a15");
            return p;
        }

        public List<SquishSquad.Ui.Screens.ScreenPiece> Pieces()
        {
            var l = new List<SquishSquad.Ui.Screens.ScreenPiece> { new SquishSquad.Ui.Screens.ScreenPiece { Id = "bg", Picture = Bg, W = W, H = H } };
            foreach (var p in V.Pieces())
            {
                if (p.Slot)
                {
                    // the guide's still in his rig's 0-100 box (348 x 445: 70 wide, his feet at 95)
                    var m = p.Transform;
                    l.Add(new SquishSquad.Ui.Screens.ScreenPiece { Id = "guide", Picture = "Menu/hud/creature", W = 70, H = 70 * 445f / 348, Transform = m * SquishSquad.Vector.Affine.Translate(15, 95 - 70 * 445f / 348) });
                    continue;
                }
                l.Add(p);
            }
            return l;
        }
        public void Down(float x, float y) { }
        public void Move(float x, float y) { }
        public void Up(float x, float y) { }
    }
}
