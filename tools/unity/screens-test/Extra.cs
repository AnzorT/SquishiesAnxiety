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
            case "scr-tut-hi": case "scr-tut-gift": case "scr-tut-play": case "scr-tut-cards": case "scr-tut-pick": case "scr-tut-goal": case "scr-tut-back":
            case "scr-tut-xp": case "scr-tut-games": case "scr-tut-gems": case "scr-tut-gemshop": case "scr-tut-house":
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
            if (Layer != "over")
            {
                l.Add(new SquishSquad.Ui.Screens.ScreenPiece { Id = "bg", Picture = Bg, W = W, H = H });
                if (Bg.EndsWith("menu-a15") || Bg.Contains("menu-lv")) Wallet(l);
                if (LU != null) l.AddRange(LU.Pieces());
            }
            else
            {
                l.Add(new SquishSquad.Ui.Screens.ScreenPiece { Id = "bg", Solid = Environment.GetEnvironmentVariable("TUT_OVERBG") ?? "#ffffff", W = W, H = H, Margin = 0 });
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
            foreach (var key in new[] { "room-kitchen", "game-feed" })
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
                    t.SetTimeout(() => { v.Dim(true); v.ShowGuide(true, true); v.Say("Level 3 opened the *kitchen* and a new game: *Feed the Squad*!", true, true); }, 500);
                    t.SetTimeout(Off, 5000);
                };
                p.LU = lu;
            });
            At(t0 + 5300 + 5200, () => { if (p.LU == null) return; var (bx, by) = p.LU.ButtonMid; p.LU.Down(bx, by); p.LU.Up(bx, by); });
            return p;
        }
        static string F(double v) => v.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);

        // the two pills as the menu draws them (HudArt), over the screenshot's own (it shows 100 and 600)
        void Wallet(List<SquishSquad.Ui.Screens.ScreenPiece> l)
        {
            foreach (var (id, x, text, was, gem) in new[] { ("coins", CoinsX, Coins, "100", false), ("gems", GemsX, Gems, "600", true) })
            {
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
