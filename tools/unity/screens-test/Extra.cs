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
            // (render only, 2026-12-15) the "challenge complete" moment over a page (App/DailyPopup's, as achievements'),
            // from 300 ms: one challenge (3 of 6 done), and the day's last (all six)
            case "scr-popup": case "scr-popup-all":
            {
                bool last = preview == "scr-popup-all";
                return new PopupPreview { T = t, W = W, H = H, P = new ChallengeDoneView(last ? "Squish 80 times" : "Earn 200 coins squishing", Progression.CHALLENGE_COINS, last ? 6 : 3, 6, W, H) };
            }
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
        public ChallengeDoneView P; public Ticker T; public float W, H;
        string _bg;
        readonly List<SquishSquad.Ui.Screens.ScreenPiece> _l = new List<SquishSquad.Ui.Screens.ScreenPiece>();
        public List<SquishSquad.Ui.Screens.ScreenPiece> Pieces()
        {
            double t = T.Now - 300;
            _l.Clear();
            _l.Add(Kit.Piece("bg", _bg ??= Kit.PageBg(W, H), W, H, 0, 0, 1, null, 0));
            if (t < 0 || P.Over(t)) return _l;
            // (the host's dim: one colour over the whole screen)
            _l.Add(new SquishSquad.Ui.Screens.ScreenPiece { Id = "scrim", Solid = ChallengeDoneView.SCRIM, W = W, H = H, Opacity = P.Scrim(t) });
            _l.AddRange(P.Pieces(t));
            return _l;
        }
        public void Down(float x, float y) { }
        public void Move(float x, float y) { }
        public void Up(float x, float y) { }
    }
}
