// src/screens/ShopScreen.js, its royal branch (REDESIGN_V7-V9, landscape), as pure C#: on the wood, in the Stage's
// 393-tall units, the header (the back orb, "Shop", the coin and gem pills: tap one for its page), the five tabs across the
// top (Daily, Chests, Deals, Gems, Coins; their red badges: the free / ad chests waiting, today's streak gift, 2X) and the tab:
//   Daily   (royal/ShopChestsRoyal.js ShopDailyRoyal): today's free chest (or its countdown), the Rare chest for a video
//           (FREE with Remove Ads; a rewarded video otherwise, ShopScreen.ShowAd) and the daily deal (no Lucky meter since 2026-11-16)
//   Chests  (ShopChestsRoyal): a page per group (today's HOT ones, the season while it's out, the rest; headed by its name alone since 2026-12-12), the chests it can fill (each holds only its own rarity), OPEN for the
//           price; the arrows, a swipe (no dots); the Rainbow line
//   Deals, Gems, Coins: ShopDeals.cs, the gem jar's card and its videos: ShopJar.cs. (Special offers, the bundles' own tab since 2026-11-16, is one row with Deals again since
//           2026-12-08, the owner: "maybe we should merge them together because they are the same thing?": a tab
//           "special" from an older caller opens Deals.)
// and over it the sheets (ShopSheets.cs: a chest's, the odds, not enough coins / gems) and the toasts. Every move goes
// to the server (OnSquad: the `squad` Cloud Function, ShopWrites); a chest's move hands the host the chest to open
// (OnOpenChest: the treasure vault and the smash, Screens/Chests). The profile listener brings the result in
// (SetProfile). The tab contents' timers and countdowns follow the clock (`now`).
// Not ported: the tutorial's targets, the rewards flying into the pills (the pills count up instead).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;
using static SquishSquad.Screens.ShopArt;

namespace SquishSquad.Screens
{
    /// <summary>A chest on its way: the move (its server call) and the chest the smash shows while it answers.</summary>
    public sealed class ChestRequest
    {
        public string Group, Size;
        public Task<IDictionary<string, object>> Result;
        /// <summary>Chests already rolled (a bundle, a claim): the smash opens them one after the other.</summary>
        public List<IDictionary<string, object>> Rolled;
        /// <summary>The gem jar unlocked (Group "jar", 2026-12-08): its gems the server granted (the crystal cave, the glass jar
        /// smashed, +N on the reveal), and the claim's answer, handed to OnCollected when it's collected.</summary>
        public double JarGems;
        public IDictionary<string, object> Grant;
        public bool IsJar => Group == "jar";
        /// <summary>A gem pack bought (Group "gemhandful" ... "gemmountain", 2026-12-26): JarGems and Grant as the jar's, its name.
        /// Or a coin pack ("coinpot", "coinbarrel", "coinvault", 2026-12-27): JarGems its coins.</summary>
        public string PackName;
        public bool IsPack => ChestSmashView.IsPack(Group);
    }

    /// <summary>A rule error from the server ('not_enough_gems', 'deal_used' …): the message is its code.</summary>
    public sealed class SquadError : Exception { public SquadError(string code) : base(code) { } }

    public sealed partial class ShopView : IScreenView, IWheel
    {
        public readonly float W, H;
        readonly float K, SW;
        const float SH = 393;
        readonly Ticker _t;
        readonly Func<DateTime> _now;
        IDictionary<string, object> _profile;
        readonly IDictionary<string, object> _offers;
        readonly string[] _hidden;
        readonly List<string> _artIds;
        public string Tab { get; private set; }

        /// <summary>A squad move → its result, or a SquadError with the rule's code.</summary>
        public Func<string, Dictionary<string, object>, Task<IDictionary<string, object>>> OnSquad;
        /// <summary>A chest to open (the host shows the treasure vault and the smash; their COLLECT calls Collected).</summary>
        public Action<ChestRequest> OnOpenChest;
        /// <summary>A real-money product ('removeAds', 'gems450', 'offer:starter'): its grant, or null (not bought).</summary>
        public Func<string, Task<IDictionary<string, object>>> OnBuyProduct;
        /// <summary>The store's price label for a product (default: the set price, economy.js fallbackPriceLabel).</summary>
        public Func<string, string> PriceOf;
        public Action OnBack;
        /// <summary>A one-time offer seen for the first time (its window starts): id, ms.</summary>
        public Action<string, double> OnSeenOffer;
        /// <summary>Not enough coins (the guide that says where to earn more: App/TutorialGuides).</summary>
        public Action OnBroke;
        /// <summary>A rewarded video before the ad chest: true once it's watched to the end (null: no ads in this build).
        /// ShopScreen sets it to App/Ads' rewarded video (2026-12-16; it was never set before, so WATCH only said "no video").</summary>
        public Func<Task<bool>> ShowAd;
        /// <summary>Whether a video is loaded right now (null: don't ask).</summary>
        public Func<bool> AdReady;

        public ShopView(IDictionary<string, object> profile, IDictionary<string, object> offers, string tab, float w, float h, Ticker ticker, Func<DateTime> now, string[] hidden = null)
        {
            ShopData.Ensure();
            _profile = profile ?? new Dictionary<string, object>();
            _offers = offers;
            W = w; H = h; _t = ticker; _now = now;
            K = StageK(w, h); SW = Math.Max(w, h) / K;
            _hidden = hidden ?? ShopData.Hidden;
            _artIds = ShopData.ArtIds(_hidden);
            Tab = TabKey(tab ?? "chests");
            _day = Prof.DayKey(_now());
            Motion.Phase(_glow, 2400).Start();
            // the tab is built a couple of frames after the Shop opens (useAfterFirstFrame)
            _t.RequestAnimationFrame(() => _t.RequestAnimationFrame(() => BuildTab()));
        }

        public void SetProfile(IDictionary<string, object> p) { _profile = p ?? new Dictionary<string, object>(); _dirty = true; }
        public IDictionary<string, object> Profile => _profile;

        string _day;
        bool _built, _dirty = true;
        readonly AnimatedValue _glow = new AnimatedValue(0);
        readonly Hits _hits = new Hits();
        string _pressed;

        string PriceLabel(string key) => PriceOf?.Invoke(key) ?? ShopData.FallbackPrice(key, _offers);
        (double coins, double gems) Wallet => ShopData.Wallet(_profile);

        // ---- the tabs ------------------------------------------------------------------------------------------------------
        static readonly (string k, string label, string d)[] R_TABS =
        {
            ("daily", "Daily", "M4 6h16v14H4Z M4 10h16 M8 3v4 M16 3v4 M9 15l2 2 4-4"),
            ("chests", "Chests", "M4 10h16v9H4Z M4 10l2-5h12l2 5 M12 10v4"),
            // (the offers and the bundles in one row: Special offers, their tab of 2026-11-16, merged back in on 2026-12-08)
            ("deals", "Deals", "M3 12V4h8l10 10-8 8Z M7.5 7.5h.01"),
            ("gems", "Gems", null),   // (its picture, not a drawn icon: the user, 2026-12-26)
            // (the gem → coin swaps: a page of their own, not a row under the gem packs; the user, 2026-12-25)
            ("coins", "Coins", "M12 3a9 9 0 1 0 0 18a9 9 0 1 0 0-18Z M12 7.5a4.5 4.5 0 1 0 0 9a4.5 4.5 0 1 0 0-9Z"),
        };

        /// <summary>A tab's key as the Shop has it now: "special" (the Special offers tab, gone since 2026-12-08) is
        /// Deals, where its bundles are.</summary>
        static string TabKey(string k) => k == "special" ? "deals" : k;

        // the loops of the tab's pieces (made again when the tab is: React mounts it again)
        Loop[] _bob;
        Loop _dealBob;
        double _tabAt;

        void BuildTab()
        {
            _built = true;
            _tabAt = _t.Now;
            // the last build's bobs stop before they're dropped: every tab switch built 5 more loops that never stopped
            if (_bob != null) foreach (var b in _bob) b?.Stop();
            _dealBob?.Stop();
            _bob = new Loop[4];
            for (int i = 0; i < 4; i++) _bob[i] = new Loop(_t, 2800, Tab == "chests" ? (i * 0.7 % 2.8) * 1000 : 0);
            _dealBob = new Loop(_t, 2600);
            _page = Math.Max(0, Math.Min(_page, Pages.Count - 1)); if (!_sliding && !_dragging) _pageX = _page;
            BuildDealsLoops();
            _dirty = true;
        }

        public void GoTab(string k)
        {
            k = TabKey(k);
            if (k == Tab) { CloseSheet(); return; }
            Tab = k;
            CloseSheet();
            _scrollX = 0;
            if (_built) BuildTab();
        }

        // ---- what the first-run tutorial reads (App/Tutorial.cs, step 2) ----------------------------------------------------
        /// <summary>A hit's box ("buy:snack:common", "art:snack:rare", "back", ...) in dp, as last drawn, or null.</summary>
        public TutBox? BoxOf(string hit)
        {
            var b = _hits.Box(hit);
            return b.HasValue ? new TutBox(b.Value.x * K, b.Value.y * K, b.Value.w * K, b.Value.h * K) : (TutBox?)null;
        }
        /// <summary>The Chests tab on a group's page, at once (no slide).</summary>
        public void ShowGroup(string gk)
        {
            GoTab("chests");
            int i = Pages.FindIndex(g => g.K == gk);
            if (i < 0) return;
            StopPaging();
            _page = _at = _lastAt = i; _pageX = i;
        }
        /// <summary>The chests' pages are still (not sliding, not dragged) and the tab is built.</summary>
        public bool Still => _built && !_sliding && !_dragging && _sheet == null;

        // ---- the pointer -----------------------------------------------------------------------------------------------------
        float _downX, _downY;
        bool _down, _dragging;
        float _drag0;
        public void Down(float x, float y)
        {
            x /= K; y /= K;
            _down = true; _dragging = false; _downX = x; _downY = y;
            _pressed = _hits.At(x, y);
            _drag0 = Tab == "chests" ? _pageX : _scrollX;
        }

        public void Move(float x, float y)
        {
            if (!_down) return;
            x /= K; y /= K;
            if (WhoDrag(x, y)) return;
            if (_sheet != null || _pour != null) return;
            if (!_dragging && Math.Abs(x - _downX) > 8 && _downY > 108 && (Tab == "chests" || Tab == "deals")) { _dragging = true; _pressed = null; StopPaging(); }
            if (!_dragging) return;
            if (Tab == "chests") _pageX = Math.Max(0, Math.Min(Pages.Count - 1, _drag0 - (x - _downX) / SW));
            else ScrollDeals(_drag0 - (x - _downX));
        }

        public void Up(float x, float y)
        {
            if (!_down) return;
            _down = false;
            x /= K; y /= K;
            _whoDrag = false;
            if (_dragging)
            {
                _dragging = false;
                if (Tab == "chests") GoPage((int)Math.Round(_pageX + (x < _downX ? 0.3 : x > _downX ? -0.3 : 0)));
                return;
            }
            var h = _hits.At(x, y);
            var p = _pressed;
            _pressed = null;
            if (h == null || h != p) return;
            Audio.Snd.Play(h == "back" || h == "scrim" || h == "sheet-close" ? "sfx/back" : h.StartsWith("tab-") || h.StartsWith("pill-") || h.StartsWith("arrow-") ? "sfx/tab" : "tap");
            Tap(h);
        }

        public void Wheel(float x, float y, float dy)
        {
            if (_pour != null) return;
            if (Tab == "deals" && _sheet == null) ScrollDeals(_scrollX + dy);
            else if (_sheet != null) SheetWheel(dy);
        }

        void Tap(string h)
        {
            if (h == "scrim" || h == "sheet-close") { CloseSheet(); return; }
            if (h == "sheet") return;
            if (h == "back") { OnBack?.Invoke(); return; }
            if (h == "pill-coins" || h == "pill-gems") { GoTab(h.Substring(5)); return; }
            if (h.StartsWith("tab-")) { GoTab(h.Substring(4)); return; }
            if (h == "free") { FreeChest(); return; }
            if (h == "ad") { AdChest(); return; }
            if (h == "deal") { DealChest(); return; }
            if (h == "odds") { OpenSheet(new Sheet { Type = "odds" }); return; }
            if (h == "arrow-left") { GoPage(_at - 1); return; }
            if (h == "arrow-right") { GoPage(_at + 1); return; }
            if (h.StartsWith("who:") || h.StartsWith("art:") && CHEST_SCENES.ContainsKey(h.Split(':')[1])) { var a = h.Split(':'); OpenWho(a[1], a[2]); return; }
            if (h.StartsWith("art:")) { var a = h.Split(':'); OpenSheet(new Sheet { Type = "gchest", Gk = a[1], Size = a[2] }); return; }
            if (h.StartsWith("buy:")) { var a = h.Split(':'); BuyGroup(a[1], a[2]); return; }
            if (h == "sheet-buy" && _sheet != null) { BuyGroup(_sheet.Gk, _sheet.Size); return; }
            if (h == "broke-go") { GoTab(_sheet?.Cur == "coins" ? "coins" : "gems"); return; }
            if (TapDeals(h)) return;
        }

        // ---- the moves ---------------------------------------------------------------------------------------------------------
        bool _busy;
        // the last failed move's code
        string _runError;
        static readonly Dictionary<string, string> ERRORS = new Dictionary<string, string>
        {
            ["deal_used"] = "You already got today's deal", ["no_videos_left"] = "No more free chests today", ["no_chest"] = "That chest is already open",
            ["empty_chest"] = "Nothing in that chest yet. Coming soon!", ["owned"] = "Already in your squad", ["not_for_sale"] = "Not for sale",
            ["not_yet"] = "Your free chest isn't ready yet", ["unknown_chest"] = "That chest isn't in the shop any more", ["claimed"] = "Already claimed",
            ["need_xp"] = "Open more chests to earn pass XP first", ["need_pass"] = "This reward needs the season pass", ["season_over"] = "The season is over",
            ["unknown_reward"] = "That reward isn't there any more", ["rainbow_locked"] = "Unlock the rest of the group first", ["rainbow_opened"] = "That Rainbow chest is already open",
            ["jar_wait"] = "No videos left right now. More soon!", ["jar_full"] = "The jar is full. Unlock it first!", ["jar_not_full"] = "The jar isn't full yet",
            ["jar_off"] = "The gem jar isn't here any more",
        };

        /// <summary>A squad move; a rule error becomes the broke sheet (`broke`: how many more) or a toast.</summary>
        async Task<IDictionary<string, object>> Run(string move, Dictionary<string, object> args, Func<string, double> broke = null)
        {
            if (_busy) return null;
            _busy = true;
            try
            {
                if (OnSquad == null) throw new SquadError("offline");
                return await OnSquad(move, args ?? new Dictionary<string, object>());
            }
            catch (Exception e)
            {
                string code = _runError = e is SquadError ? e.Message : e.InnerException is SquadError ? e.InnerException.Message : e.Message;
                if ((code == "not_enough_gems" || code == "not_enough_coins") && broke != null) OpenSheet(new Sheet { Type = "broke", Cur = code == "not_enough_gems" ? "gems" : "coins", Need = broke(code) });
                else Flash(ERRORS.TryGetValue(code, out var m) ? m : "Something went wrong. Try again!");
                return null;
            }
            finally { _busy = false; }
        }

        /// <summary>openGroup: the smash comes up at once on `group`/`size` and plays the server's answer when it lands.</summary>
        void OpenGroup(string move, Dictionary<string, object> args, Func<string, double> broke, string group, string size)
        {
            if (_busy) return;
            CloseSheet();
            var task = Run(move, args, broke);
            OnOpenChest?.Invoke(new ChestRequest { Group = group, Size = size, Result = task });
        }

        void BuyGroup(string gk, string size)
        {
            if (size == "set" && ShopData.RainbowMode == "chest") { OpenRainbow(gk); return; }
            var T = ShopData.Sizes[ShopData.SizeI(size)];
            var w = Wallet;
            double have = T.Cur == "gems" ? w.gems : w.coins;
            double cost = Costs(T.Price);
            if (have < cost && !(have >= 300 && TutorialChest(gk, size))) { OpenSheet(new Sheet { Type = "broke", Cur = T.Cur, Need = cost - have }); return; }
            Audio.Snd.Play("sfx/purchase");
            OpenGroup("groupChest", new Dictionary<string, object> { ["group"] = gk, ["size"] = size }, _ => cost - have, gk, size);
        }

        /// <summary>The first-run tutorial's chest, not bought yet: from 300 coins up the server takes what there is
        /// (functions/squad.js TUT_CHEST: a player who had the tutorial's coins from when a Common was 300).</summary>
        bool TutorialChest(string gk, string size) =>
            gk == "snack" && size == "common" && Prof.Str(Prof.Get(_profile, "tut")) == "2" && !Prof.Truthy(Prof.Get(Prof.Map(Prof.Get(_profile, "tutPaid")), "chest"));

        void OpenRainbow(string gk)
        {
            if (!Unlocks.Rainbow) return;
            var r = ShopData.RainbowProgress(_profile, gk, _artIds);
            if (r.reward == null || !_artIds.Contains(r.reward)) { Flash($"{ShopData.GroupName(gk)} has no Rainbow chest"); return; }
            if (Prof.Owns(_profile, r.reward)) { Flash($"{ShopData.ById[r.reward].Name} is already in your squad"); return; }
            if (!ShopData.RainbowReady(_profile, gk, _artIds)) { Flash($"Unlock every {ShopData.GroupName(gk)} pal to earn it: {r.have} / {r.need}"); return; }
            Audio.Snd.Play("sfx/purchase");
            OpenGroup("rainbowChest", new Dictionary<string, object> { ["group"] = gk }, null, gk, "set");
        }

        /// <summary>Date.now(): the clock in ms since 1970 UTC.</summary>
        double NowMs => (_now().ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;

        /// <summary>The free chest is the welcome one, with Mittens (functions/squad.js isWelcome): not for a player who chose their
        /// first friend at the start.</summary>
        bool Welcome => !Prof.Truthy(Prof.Get(_profile, "friend")) && !Prof.Owns(_profile, "1") && !Prof.Truthy(Prof.Get(_profile, "chestOpens"));

        /// <summary>The birthday present's half price (functions/birthday.js salePrice): what costs `n` gems or coins costs now.</summary>
        bool Sale => Backend.Birthday.SaleUntil(_profile) > NowMs;
        double Costs(double n) => Sale ? Math.Ceiling(n / 2) : n;

        void FreeChest()
        {
            if (Prof.Num(Prof.Get(_profile, "freeAt")) > NowMs && !Prof.Truthy(Prof.Get(_profile, "freeBonus"))) { Flash(ERRORS["not_yet"]); return; }
            bool welcome = Welcome;
            OpenGroup("freeChest", null, null, welcome ? ShopData.ById["1"].Set : ShopData.Lineup(_day, _hidden)[0], "common");
        }

        int AdsUsed { get { var a = Prof.Map(Prof.Get(_profile, "adChests")); return a != null && Prof.Str(Prof.Get(a, "day")) == _day ? (int)Prof.Num(Prof.Get(a, "n")) : 0; } }

        async void AdChest()
        {
            if (!Unlocks.Open(Unlocks.AdChest)) { Flash(Unlocks.Words("This chest", Unlocks.AdChest)); return; }
            if (AdsUsed >= ShopData.AdChests) { Flash("No more ad chests today. Back tomorrow!"); return; }
            void Claim() => OpenGroup("adChest", null, null, ShopData.Lineup(_day, _hidden)[1], "rare");
            if (Prof.Truthy(Prof.Get(_profile, "adsFree"))) { Claim(); return; }
            if (ShowAd == null || AdReady != null && !AdReady()) { Flash("No video right now. Try again in a moment"); return; }
            if (await ShowAd()) Claim();
        }

        void DealChest()
        {
            if (Prof.Str(Prof.Get(_profile, "dealDay")) == _day) { Flash(ERRORS["deal_used"]); return; }
            var w = Wallet;
            double cost = Costs(ShopData.DealGems);
            if (w.gems < cost) { OpenSheet(new Sheet { Type = "broke", Cur = "gems", Need = cost - w.gems }); return; }
            OpenGroup("dealChest", null, _ => cost - w.gems, ShopData.Lineup(_day, _hidden)[0], ShopData.DealSize);
        }

        /// <summary>The smash's COLLECT on a chest (its server result): the toast the app shows.</summary>
        public void Collected(IDictionary<string, object> r)
        {
            // (the gem jar's: its gems are in already, the counter shows them from the profile)
            if (Prof.Str(Prof.Get(r, "granted")) == "gems") { Flash($"{(Prof.Get(r, "offer") != null ? "Gem jar unlocked: " : "")}+{Prof.Fmt(Prof.Num(Prof.Get(r, "gems")))} gems!"); return; }
            if (Prof.Str(Prof.Get(r, "granted")) == "coins") { Flash($"+{Prof.Fmt(Prof.Num(Prof.Get(r, "coins")))} coins!"); return; }
            var id = Prof.Get(r, "id");
            if (id == null) return;
            var c = ShopData.ById.TryGetValue(Prof.IsNum(id) ? Prof.JsStr(Prof.D(id)) : id.ToString(), out var cc) ? cc : null;
            if (c == null) return;
            var rb = Prof.Str(Prof.Get(r, "rainbow"));
            if (rb != null) Flash($"{c.Name} joined! The {ShopData.GroupName(rb)} Rainbow chest is yours to open");
            else if (Prof.Truthy(Prof.Get(r, "isNew"))) Flash($"{c.Name} joined your squad!");
            else if (Prof.Truthy(Prof.Get(r, "copies"))) Flash($"{c.Name}: {Prof.JsStr(Prof.Num(Prof.Get(r, "copies")))} / {Prof.JsStr(Prof.Num(Prof.Get(r, "need")))} found");
            else Flash($"{c.Name} again: +{Prof.Fmt(Prof.Num(Prof.Get(r, "dupeCoins")))} coins");
        }

        // ---- the toast (ShopScreen.js Toast: in 260 ms, 1.6 s, out 340 ms) -------------------------------------------------
        string _toast;
        readonly AnimatedValue _toastT = new AnimatedValue(0);
        int _toastKey;
        public string ToastText => _toast;

        public void Flash(string text)
        {
            _toast = text;
            int key = ++_toastKey;
            _toastT.StopAnimation();
            _toastT.SetValue(0);
            Animated.Sequence(Motion.Timing(_toastT, 1, 260, Motion.OutQuad), Animated.Delay(1600), Motion.Timing(_toastT, 2, 340))
                .Start(r => { if (key == _toastKey) _toast = null; });
        }

        // ---- pieces ------------------------------------------------------------------------------------------------------------
        public List<ScreenPiece> Pieces()
        {
            var today = Prof.DayKey(_now());
            if (today != _day) { _day = today; _dirty = true; }
            TickPaging();
            _hits.Clear();
            var list = new List<ScreenPiece>();
            list.Add(Piece("bg", WoodBg(SW, SH), SW, SH, 0, 0, 1, null, 0));
            Header(list);
            Tabs(list);
            if (_built)
            {
                if (Tab == "daily") Daily(list);
                else if (Tab == "chests") Chests(list);
                else if (Tab == "deals") Deals(list);
                else if (Tab == "gems") Gems(list);
                else if (Tab == "coins") Coins(list);
            }
            SheetPieces(list);
            PourPieces(list);
            var staged = Staged(list, K, _staged);
            if (_toast != null) ToastPiece(staged);
            _dirty = false;
            return staged;
        }

        // each piece's markup kept by what it shows (Kit.Kept) and the stage-scaled markup by piece (2026-11-29: the whole
        // Shop was made again every frame, OPTIMIZATION.md); what bobs, slides or glows only moves and fades its piece
        readonly Kept _kept = new Kept();
        readonly Dictionary<string, (string src, string svg)> _staged = new Dictionary<string, (string, string)>();

        static readonly TextStyle PurseT = Ink(13.5f);

        /// <summary>A held button shrinks to 92 % about its middle, (cx, cy) in the piece's own units, as the menu's Level
        /// crest does (every piece of one button about the same point, so it stays one piece).</summary>
        static Affine Shrink(bool held, double cx, double cy) =>
            held ? Affine.Translate(cx, cy) * Affine.ScaleBy(0.92, 0.92) * Affine.Translate(-cx, -cy) : Affine.Identity;
        /// <summary>The same inside a drawing: the transform for a held button's group about (cx, cy).</summary>
        static string ShrinkAttr(double cx, double cy) => $"transform=\"translate({F(cx)} {F(cy)}) scale(0.92) translate({F(-cx)} {F(-cy)})\"";

        void Header(List<ScreenPiece> list)
        {
            list.Add(Piece("orb-back", Xml("orb-back"), 40, 40, 16, 15, 1, Shrink(_pressed == "back", 20, 20)));
            _hits.Add("back", 16, 15, 40, 40, 8);
            var (lw, lh) = LetteringSize("Shop", 30);
            list.Add(_kept.Piece("title", "", () =>
            {
                var s = new UiSvg(lw, lh);
                Lettering(s, "Shop", "gold", 30, 0, 0);
                return s;
            }, 16 + 40 + 12, 12 + (46 - lh) / 2));
            // the pills, right to left
            var w = Wallet;
            float x = SW - 16;
            foreach (var (cur, n) in new[] { ("gems", w.gems), ("coins", w.coins) })
            {
                string text = Prof.Fmt(n);
                var (psvg, pw, ph) = _kept.Get("pill-" + cur, text, () =>
                {
                    float w0 = 32 + W(text, PurseT) + 14;
                    var p = new UiSvg(w0, 32);
                    Plaque(p, 0, 0, w0, 32, "vel");
                    Contain(p, cur == "gems" ? Gem(0) : Coin(0), -15, -6, 44, 44);
                    p.Text(text, 32, (32 - LH(PurseT)) / 2, PurseT);
                    return p;
                });
                x -= pw;
                list.Add(Piece("pill-" + cur, psvg, pw, ph, x, 19, 1, Shrink(_pressed == "pill-" + cur, pw / 2, (32 + 3) / 2f), 20));
                _hits.Add("pill-" + cur, x, 19, pw, 32);
                x -= 14 + 9;
            }
        }

        static readonly TextStyle TabOn = T(Kit.Display, 16, INK), TabOff = Ink(16), BadgeT = T(Black, 10, "#ffffff");

        Dictionary<string, string> Badges()
        {
            int ads = AdsUsed;
            int chest = (Prof.Num(Prof.Get(_profile, "freeAt")) <= NowMs ? 1 : 0) + (ads < ShopData.AdChests && Unlocks.Open(Unlocks.AdChest) ? 1 : 0);
            bool streakWaiting = Unlocks.Open(Unlocks.Streak) && Prof.Str(Prof.Get(Prof.Map(Prof.Get(_profile, "shopStreak")), "last")) != _day;
            var first = Prof.Map(Prof.Get(_profile, "gemFirst"));
            bool doubleLeft = ShopData.Packs(_offers).Any(p => !Prof.Truthy(Prof.Get(first, Prof.Str(Prof.Get(p, "product")))));
            return new Dictionary<string, string> { ["daily"] = chest > 0 ? chest.ToString() : "", ["chests"] = "", ["deals"] = streakWaiting ? "1" : "", ["gems"] = doubleLeft ? "2X" : "", ["coins"] = "" };
        }

        // rTabs / rTab: a row centred under the title, gap 12; each tab its icon and name (gap 7) in paddingHorizontal 12,
        // at least 124 wide (five of them, 668, fit a 16:9 phone's 699)
        void Tabs(List<ScreenPiece> list)
        {
            var badges = Badges();
            var widths = R_TABS.Select(t => Math.Max(124, 12 + 18 + 7 + W(t.label, t.k == Tab ? TabOn : TabOff) + 12)).ToArray();
            float total = widths.Sum() + 12 * (widths.Length - 1), x = (SW - total) / 2;
            for (int i = 0; i < R_TABS.Length; i++)
            {
                var (k, label, d) = R_TABS[i];
                float tw = widths[i];
                bool on = k == Tab;
                string badge = badges[k];
                // (its width follows from `on`)
                var (tsvg, _, _) = _kept.Get("tab-" + k, (on ? "on|" : "off|") + badge, () =>
                {
                    var s = new UiSvg(tw, 36);
                    Plaque(s, 0, 0, tw, 36, on ? "gold" : "vel", 16);
                    var lt = on ? TabOn : TabOff;
                    float lw = W(label, lt), cw = 18 + 7 + lw, cx = (tw - cw) / 2;
                    if (d == null) Contain(s, Gem(0), cx - 6, 4, 26, 28);   // (Gems: the gem itself, as on its counter)
                    else Icon(s, d, cx, 9, 18, on ? INK : CREAM, 2.4f, !on);
                    s.Text(label, cx + 25, (36 - LH(lt)) / 2, lt);
                    if (badge != "")
                    {
                        float bw = Math.Max(20, W(badge, BadgeT) + 14);
                        s.Box(tw + 8 - bw, -8, bw, 20, new BoxStyle { Radius = 10, Background = "#ff5a2a", BorderWidth = 2, BorderColor = "#ffffff" });
                        s.Text(badge, tw + 8 - bw / 2 - W(badge, BadgeT) / 2, -8 + (20 - LH(BadgeT)) / 2, BadgeT);
                    }
                    return s;
                });
                list.Add(Piece("tab-" + k, tsvg, tw, 36, x, 62, 1, Shrink(_pressed == "tab-" + k, tw / 2, (36 + 3) / 2f), 12));
                _hits.Add("tab-" + k, x, 62, tw, 36);
                x += tw + 12;
            }
        }

        void ToastPiece(List<ScreenPiece> list)
        {
            double t = _toastT.GetValue();
            float op = (float)Motion.Lerp(t, new[] { 0.0, 1, 2 }, new[] { 0.0, 1, 0 }), dy = (float)Motion.Lerp(t, new[] { 0.0, 1, 2 }, new[] { 12.0, 0, -6 });
            var (tsvg, ow, oh) = _kept.Get("toast", _toast, () =>
            {
                var tt = T(Kit.Display, 14, "#8a3a0e");
                float tw = W(_toast, tt), th = LH(tt);
                float iw = tw + 32, ih = th + 16, w0 = iw + 5, h0 = ih + 5 + 4;
                var s = new UiSvg(w0, h0);
                s.Box(0, 0, w0, h0, new BoxStyle { Radius = 999, Background = "#8a3a0e" });
                s.Box(2.5f, 2.5f, iw, ih, new BoxStyle { Radius = 999, Background = "#ffffff" });
                s.Text(_toast, 2.5f + 16, 2.5f + 8, tt);
                return s;
            });
            // (bottom: the window's height - 70, so its bottom edge is 70 dp from the top)
            list.Add(Piece("toast", tsvg, ow, oh, (W - ow) / 2, 70 - oh + dy, op, null, 4));
        }

        // ---- Daily ----------------------------------------------------------------------------------------------------------
        static readonly TextStyle HeadTimer = T(Heavy, 11, CREAM);
        static TextStyle Note(float size, string color = CREAM) => T(Body, size, color);
        const float CARD_H = 206, CARDS_Y = 108 + 2 + 32 + 2 + 3;

        /// <summary>A column laid out with justifyContent: space-between in (y0, h) with its padding.</summary>
        static float[] Between(float y0, float h, float padT, float padB, params float[] hs)
        {
            // (with no room left it packs them from the top, as CSS does: no negative gaps)
            float sum = hs.Sum(), gap = hs.Length > 1 ? Math.Max(0, (h - padT - padB - sum) / (hs.Length - 1)) : 0;
            var ys = new float[hs.Length];
            float y = y0 + padT;
            for (int i = 0; i < hs.Length; i++) { ys[i] = y; y += hs[i] + gap; }
            return ys;
        }

        /// <summary>A page's head row, centred: its tag (null: none), its title, and the line right of it (null: none).</summary>
        void PageHead(List<ScreenPiece> list, string id, float y, string tag, string[] tagBg, string title, string right, TextStyle rightT, bool chip)
        {
            var tagT = T(Black, 9, "#ffffff", 0.8f);
            float tagW = tag != null ? W(tag, tagT) + 16 + 3 : 0, tagH = LH(tagT) + 6 + 3;
            var (lw, lh) = LetteringSize(title, 24);
            float rw = right != null ? W(right, rightT) : 0, rh = right != null ? LH(rightT) : 0;
            float chipW = chip ? rw + 18 : rw, chipH = chip ? rh + 4 : rh;
            float total = (tag != null ? tagW + 10 : 0) + lw + (right != null ? 10 + chipW : 0), x = (SW - total) / 2;
            // (id, tagBg, rightT and chip are the same for a head; the rest is in the key)
            list.Add(_kept.Piece(id, tag + "|" + title + "|" + right, () => PageHeadSvg(tag, tagBg, title, right, rightT, chip, tagT, tagW, tagH, lw, lh, rw, rh, chipW, chipH, total), x, y, 1, null, 8));
        }

        static UiSvg PageHeadSvg(string tag, string[] tagBg, string title, string right, TextStyle rightT, bool chip, TextStyle tagT, float tagW, float tagH, float lw, float lh, float rw, float rh, float chipW, float chipH, float total)
        {
            var s = new UiSvg(total, 32);
            float cx = 0;
            if (tag != null)
            {
                s.Box(0, (32 - tagH) / 2, tagW, tagH, new BoxStyle { Radius = 999, Gradient = tagBg, GradientAngle = 90, BorderWidth = Bw(1.5f), BorderColor = "#ffffff" });
                s.Text(tag, Bw(1.5f) + 8, (32 - tagH) / 2 + Bw(1.5f) + 3, tagT);
                cx = tagW + 10;
            }
            Lettering(s, title, "gold", 24, cx, (32 - lh) / 2);
            if (right == null) return s;
            cx += lw + 10;
            if (chip) s.Box(cx, (32 - chipH) / 2, chipW, chipH, new BoxStyle { Radius = 999, Background = "rgba(107,68,38,0.55)" });
            s.Text(right, cx + (chip ? 9 : 0), (32 - rh) / 2, rightT);
            return s;
        }

        void Daily(List<ScreenPiece> list)
        {
            var now = _now();
            var hot = ShopData.Lineup(_day, _hidden);
            bool welcome = Welcome;
            int adsLeft = (int)Math.Max(0, ShopData.AdChests - AdsUsed);
            PageHead(list, "head", 110, null, null, "Today", $"Hot picks change in {ShopData.Hms(ShopData.UntilMidnight(now))}", HeadTimer, false);
            float x = (SW - (156 * 2 + 200 + 24)) / 2, y = CARDS_Y;   // (the Lucky meter was the fourth until 2026-11-16)
            // Free chest
            string freeGk = welcome ? ShopData.ById["1"].Set : hot[0];
            double freeAt = Prof.Num(Prof.Get(_profile, "freeAt"));
            int n = (freeAt <= NowMs ? 1 : 0) + (int)Prof.Num(Prof.Get(_profile, "freeBonus"));
            Tile(list, "free", x, y, "Free chest", "Every 4 hours", Chest(freeGk, "common-tile"), _bob[0]);
            if (n > 0) GoldBtn(list, "free", n > 1 ? $"OPEN FREE · {n}" : "OPEN FREE", x + (156 - 136) / 2, TileBtnY(y, 38), 136, 38, 15, true, "gold");
            else WaitPlaque(list, "free-wait", $"Next in {ShopData.Hms(freeAt - NowMs)}", 12.5f, x + 78, TileBtnY(y, 34));
            x += 156 + 12;
            // Rare chest for a video
            Tile(list, "ad", x, y, "Rare chest", "Watch and open", Chest(hot[1], "rare-tile"), _bob[1]);
            string adLabel = adsLeft > 0 ? $"{(Prof.Truthy(Prof.Get(_profile, "adsFree")) ? "FREE" : "WATCH")} · {adsLeft}" : "TOMORROW";
            bool adOpen = Unlocks.Open(Unlocks.AdChest);
            if (!adOpen) adLabel = "LEVEL " + Unlocks.AdChest;
            GoldBtn(list, adsLeft > 0 ? "ad" : "ad-off", adLabel, x + 10, TileBtnY(y, 38), 136, 38, 15, false, adsLeft > 0 && adOpen ? "gold" : "vel", adsLeft > 0 && adOpen ? 1 : 0.55f);
            x += 156 + 12;
            Deal(list, hot[0], Prof.Str(Prof.Get(_profile, "dealDay")) == _day, x, y, now);
        }

        static readonly float TILE_LETTER = LetteringSize("Free chest", 17).h;
        static float NoteH(float size) => LH(Note(size));
        static float TileBtnY(float y, float bh) => Between(y, CARD_H, 10, 10, TILE_LETTER, NoteH(11), 112, bh)[3];

        void Tile(List<ScreenPiece> list, string id, float x, float y, string title, string sub, string art, Loop bob)
        {
            var ys = Between(0, CARD_H, 10, 10, TILE_LETTER, NoteH(11), 112, 38);
            list.Add(_kept.Piece("tile-" + id, title + "|" + sub, () =>
            {
                var s = new UiSvg(156, CARD_H);
                Plaque(s, 0, 0, 156, CARD_H, "vel", 18, 3, 2, 4);
                var (lw, _) = LetteringSize(title, 17);
                Lettering(s, title, "white", 17, (156 - lw) / 2, ys[0]);
                TxtC(s, sub, 78, ys[1], Note(11));
                return s;
            }, x, y, 1, null, 8));
            list.Add(_kept.Piece("tile-art-" + id, art, () =>
            {
                var a = new UiSvg(112, 112);
                Contain(a, art, 0, 0, 112, 112);
                return a;
            }, x + 22, y + ys[2] + bob.PingPong(0, -6), 1, null, 0));
        }

        /// <summary>The royal Btn with a Lettering label (or `content` drawn into its face).</summary>
        /// <summary>`key`: what `content` draws with (its markup is kept while that, the label and the look stay the same).</summary>
        void GoldBtn(List<ScreenPiece> list, string id, string label, float x, float y, float w, float h, float size, bool glow, string variant = "gold", float opacity = 1, float radius = 14, Action<UiSvg> content = null, string key = null)
        {
            // held: the button (its 3 dp lip in) and the glow round it shrink to 92 % about its middle
            bool down = _pressed == id && opacity >= 1;
            if (glow)
            {
                BtnGlow(list, id, x, y, w, h, radius, _glow.GetValue());
                var g = list[list.Count - 1];
                g.Transform = g.Transform * Shrink(down, 10 + w / 2, 10 + (h + 3) / 2);
            }
            list.Add(_kept.Piece("btn-" + id, $"{label}|{variant}|{w}|{h}|{size}|{radius}|{key}", () =>
            {
                var s = new UiSvg(w, h);
                Plaque(s, 0, 0, w, h, variant, radius);
                if (content != null) content(s);
                else
                {
                    var (lw, lh) = LetteringSize(label, size);
                    Lettering(s, label, variant == "gold" ? "whiteB" : "white", size, (w - lw) / 2, (h - lh) / 2);
                }
                return s;
            }, x, y, opacity, Shrink(down, w / 2, (h + 3) / 2), 8));
            if (opacity >= 1) _hits.Add(id, x, y, w, h);
        }

        /// <summary>A wood plaque with an InkText line (the countdowns, "Bought!"), centred on cx.</summary>
        void WaitPlaque(List<ScreenPiece> list, string id, string text, float size, float cx, float y)
        {
            var (svg, w, h) = _kept.Get(id, text + "|" + size, () =>
            {
                var it = Ink(size);
                float w0 = W(text, it) + 24;
                var s = new UiSvg(w0, 34);
                Plaque(s, 0, 0, w0, 34, "vel", 14);
                s.Text(text, 12, (34 - LH(it)) / 2, it);
                return s;
            });
            list.Add(Piece(id, svg, w, h, cx - w / 2, y, 1, null, 8));
        }

        void Deal(List<ScreenPiece> list, string gk, bool done, float x, float y, DateTime now)
        {
            var chipT = T(Kit.Display, 9.5f, INK, 0.8f);
            var timerT = T(Heavy, 9.5f, "#fff6c8");
            string name = ShopData.ChestName(gk, 3);
            var (nw, nh) = LetteringSize(name, 14);
            var noteT = Note(11, "#ffffff");
            float topH = Math.Max(20, LH(timerT)), rowH = Math.Max(16, LH(noteT)), bh = done ? 34 : 38;
            var ys = Between(0, CARD_H, 9, 9, topH, 96, nh, rowH, bh);
            string timer = $"Ends in {ShopData.Hms(ShopData.UntilMidnight(now))}";
            list.Add(_kept.Piece("deal", $"{gk}|{timer}|{done}|{ShopData.DealCoins}", () =>
            {
                var s = new UiSvg(200, CARD_H);
                Plaque(s, 0, 0, 200, CARD_H, "vel", 18, 3, 2, 4);
                float chipW = W("DAILY DEAL", chipT) + 14, tw = chipW + 6 + W(timer, timerT), tx = (200 - tw) / 2;
                float cy = ys[0] + (topH - 20) / 2;
                Plaque(s, tx, cy, chipW, 20, "gold", 8);
                s.Text("DAILY DEAL", tx + 7, cy + (20 - LH(chipT)) / 2, chipT);
                s.Text(timer, tx + chipW + 6, ys[0] + (topH - LH(timerT)) / 2, timerT);
                Lettering(s, name, "gold", 14, (200 - nw) / 2, ys[2]);
                string line = $"+{Prof.Fmt(ShopData.DealCoins)} · {(ShopData.GROUP_LABEL.TryGetValue(gk, out var gl) ? gl : "")}";
                float rw = 16 + 4 + W(line, noteT), rx = (200 - rw) / 2;
                Contain(s, Coin(1), rx, ys[3] + (rowH - 16) / 2, 16, 16);
                s.Text(line, rx + 20, ys[3] + (rowH - LH(noteT)) / 2, noteT);
                return s;
            }, x, y, 1, null, 8));
            // the art, bobbing
            list.Add(_kept.Piece("deal-art", gk, () =>
            {
                var a = new UiSvg(130, 96);
                Contain(a, Chest(gk, "legendary-deal"), 0, 0, 130, 96);
                return a;
            }, x + 35, y + ys[1] + _dealBob.PingPong(0, -7), 1, null, 0));
            // its -50% badge, on the card: standing still in the card's top-right corner, beside the chest and over it
            // (the user, 2026-12-12: "remove the '- x %' from the daily deal chest and instead display it on the card
            // instead of on the chest itself because currently it 'levitates' with the chest"); drawn once
            string off = Sale ? "-75%" : "-50%";   // (a birthday's half price comes on top)
            var (badge, dw, dh) = _kept.Get("deal-badge", off, () =>
            {
                var badgeT = T(Kit.Display, 13, "#a3001f");
                float bw = W(off, badgeT) + 14 + 4, bhh = LH(badgeT) + 6 + 4;
                var a = new UiSvg(bw, bhh);
                a.Open($"transform=\"translate({F(bw / 2)} {F(bhh / 2)}) rotate(12) translate({F(-bw / 2)} {F(-bhh / 2)})\"");
                a.Box(0, 0, bw, bhh, new BoxStyle { Radius = 10, Gradient = new[] { "#fff3b0", "#ffd83a", "#ffb000" }, BorderWidth = 2, BorderColor = INK });
                a.Text(off, 9, 5, badgeT);
                a.Close();
                return a;
            });
            list.Add(Piece("deal-badge", badge, dw, dh, x + 200 - 9 - dw, y + ys[1] + 5, 1, null, 8));
            if (done) WaitPlaque(list, "deal-wait", "Bought! New deal tomorrow", 12, x + 100, y + ys[4]);
            else
                GoldBtn(list, "deal", null, x + 12, y + ys[4], 176, 38, 0, true, "gold", 1, 14, b =>
                {
                    var wasT = T(Heavy, 12, "#8a4a06");
                    string was = Prof.Fmt(ShopData.DealWas), price = Prof.Fmt(Costs(ShopData.DealGems));
                    var (pw, ph) = LetteringSize(price, 19);
                    float rw2 = W(was, wasT) + 2 + 5 + 24 + 5 + pw, x0 = (176 - rw2) / 2;
                    Strike(b, was, x0, (38 - LH(wasT)) / 2, wasT);
                    x0 += W(was, wasT) + 2 + 5;
                    Contain(b, Gem(0), x0, 7, 24, 24);
                    Lettering(b, price, "whiteB", 19, x0 + 29, (38 - ph) / 2);
                }, $"{ShopData.DealWas}|{Costs(ShopData.DealGems)}");
        }

        // ---- Chests: a page per group ----------------------------------------------------------------------------------------
        List<ShopData.GroupPageInfo> _pages;
        string _pagesDay;
        List<ShopData.GroupPageInfo> Pages
        {
            get { if (_pages == null || _pagesDay != _day) { _pages = ShopData.AllChests(_day, _hidden); _pagesDay = _day; } return _pages; }
        }
        // the page last shown, kept while the app runs: the Shop comes back on the group you were on (2026-11-20, the
        // user: back from opening chests it went to the first one)
        static int _lastAt;
        int _page = _lastAt, _at = _lastAt;
        float _pageX;   // the list's offset in pages (moves while it slides)
        CompositeAnimation _slide;
        readonly AnimatedValue _slideV = new AnimatedValue(0);
        bool _sliding;

        void StopPaging() { _slide?.Stop(); _sliding = false; }

        /// <summary>FlatList scrollToIndex({ animated: true }): the browser's smooth scroll, ~a third of a second.</summary>
        void GoPage(int i)
        {
            int n = Math.Max(0, Math.Min(Pages.Count - 1, i));
            _at = n;
            _page = n;
            float from = _pageX;
            _slideV.StopAnimation();
            _slideV.SetValue(0);
            _sliding = true;
            _slide = Motion.Timing(_slideV, 1, 350, Easing.InOut(Easing.Ease));
            _slide.Start(r => _sliding = false);
            _slideFrom = from;
        }
        float _slideFrom;

        void TickPaging()
        {
            if (_sliding) _pageX = _slideFrom + (_page - _slideFrom) * (float)_slideV.GetValue();
            else if (!_dragging && Tab == "chests") _pageX = _page;
            if (Tab == "chests") { _at = Math.Max(0, Math.Min(Pages.Count - 1, (int)Math.Round(_pageX))); _lastAt = _at; }
        }

        static readonly string[] SIZE_INK = { "#8a5a34", "#1f6fd6", "#8a2ad8", "#c46a00" };
        static readonly string[][] SIZE_DOT = { new[] { "#f5e6d3", "#b08a68" }, new[] { "#d4ecff", "#2f8cff" }, new[] { "#ecd8ff", "#a24bf0" }, new[] { "#fff3b8", "#f08c00" }, new[] { "#ff8fd8", "#ffe38a", "#9ff7c8", "#9fd8ff", "#d6b3ff" } };

        void Chests(List<ScreenPiece> list)
        {
            var pages = Pages;
            int first = (int)Math.Floor(_pageX), last = (int)Math.Ceiling(_pageX);
            for (int i = Math.Max(0, first); i <= Math.Min(pages.Count - 1, last); i++)
                GroupPage(list, pages[i], (i - _pageX) * SW, i == 0);
            // the arrows
            bool lOff = _at == 0, rOff = _at >= pages.Count - 1;
            float ay = 108 + 285 / 2f - 36;
            list.Add(Piece("orb-left", Xml("orb-left"), 40, 40, 16, ay, lOff ? 0.35f : 1, Shrink(_pressed == "arrow-left" && !lOff, 20, 20)));
            list.Add(Piece("orb-right", Xml("orb-right"), 40, 40, SW - 56, ay, rOff ? 0.35f : 1, Shrink(_pressed == "arrow-right" && !rOff, 20, 20)));
            if (!lOff) _hits.Add("arrow-left", 16, ay, 40, 40, 8);
            if (!rOff) _hits.Add("arrow-right", SW - 56, ay, 40, 40, 8);
            // (no page dots: the user had them removed, 2026-11-20)
        }

        static readonly string[] SOLD = { "common", "rare", "epic", "legendary" };

        void GroupPage(List<ScreenPiece> list, ShopData.GroupPageInfo g, float ox, bool first)
        {
            if (CHEST_SCENES.ContainsKey(g.K))
            {
                PageHead(list, "head-" + g.K, 110, null, null, ShopData.GROUP_LABEL.TryGetValue(g.K, out var name) ? name : g.K, null, null, false);
                Shift(list, ox);
                ChestScenes(list, g.K, ox);   // (ShopChestCards.cs)
                RainbowLine(list, g.K, ox);
                return;
            }
            // each chest holds only its own rarity, so a group shows only the chests it can fill
            var sold = new List<(int ti, ChestInfo info)>();
            for (int ti = 0; ti < 4; ti++) { var info = ShopData.Chest(g.K, SOLD[ti], _profile, _artIds); if (info.Pool.Count > 0) sold.Add((ti, info)); }
            // the group's name alone, centred: no HOT TODAY / SEASON tag and no "x / y collected" chip (the user,
            // 2026-12-12: "remove the 'hot today' from the chests section and remove the widget next to it that says
            // how many we unlocked out of how many because we have it below": the Rainbow line under the chests)
            string label = ShopData.GROUP_LABEL.TryGetValue(g.K, out var gl) ? gl : g.K;
            PageHead(list, "head-" + g.K, 110, null, null, label, null, null, false);
            Shift(list, ox);
            float x = (SW - (160 * sold.Count + 12 * Math.Max(0, sold.Count - 1))) / 2 + ox, y = CARDS_Y;
            foreach (var (ti, info) in sold)
            {
                ChestCard(list, g.K, SOLD[ti], ti, info, x, y);
                x += 160 + 12;
            }
            RainbowLine(list, g.K, ox);
        }

        /// <summary>Moves the last piece by dx (a page's head as the list slides).</summary>
        static void Shift(List<ScreenPiece> list, float dx)
        {
            var p = list[list.Count - 1];
            p.Transform = Affine.Translate(dx, 0) * p.Transform;
        }

        static readonly TextStyle SizeChipT0 = T(Black, 9, "#000", 0.8f);

        void ChestCard(List<ScreenPiece> list, string gk, string size, int ti, ChestInfo C, float x, float y)
        {
            var (nw, nh) = LetteringSize(C.Name, 13);
            var oddsT = Note(10);
            float bh = 38;
            var ys = Between(0, CARD_H, 8, 10, 112, nh, LH(oddsT), bh);
            // held, the window (the app's Pressable: its backdrop and gold border, the art and the chip over it) shrinks
            // to 92 % about its middle, as the buttons do
            bool held = _pressed == $"art:{gk}:{size}";
            float wcx = 8 + 144 / 2f, wcy = ys[0] + 112 / 2f;   // the window's middle (in the card)
            list.Add(_kept.Piece($"card-{gk}-{size}", $"{held}|{C.Name}|{C.Odds}", () =>
            {
                var s = new UiSvg(160, CARD_H);
                Plaque(s, 0, 0, 160, CARD_H, "vel", 18, 3, 2, 4);
                if (held) s.Open(ShrinkAttr(wcx, wcy));
                // the backdrop (cover, inside the gold border)
                var clip = s.NewId("ct");
                s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(10, ys[0] + 2, 140, 108, new[] { 10f, 10, 10, 10 })}\"/></clipPath>");
                s.Open($"clip-path=\"url(#{clip})\"");
                Cover(s, Backdrop(gk), 10, ys[0] + 2, 140, 108);
                s.Close();
                s.Box(8, ys[0], 144, 112, new BoxStyle { Radius = 12, BorderWidth = 2, BorderColor = "#ffd76a" });
                if (held) s.Close();
                Lettering(s, C.Name, "white", 13, (160 - nw) / 2, ys[1]);
                string odds = Ellipsize(C.Odds, oddsT, 144);
                TxtC(s, odds, 80, ys[2], oddsT);
                return s;
            }, x, y, 1, null, 8));
            _hits.Add($"art:{gk}:{size}", x + 8, y + ys[0], 144, 112);
            // the art, bobbing, and the size chip over it
            float bob = _bob[ti].PingPong(0, -7);
            list.Add(_kept.Piece($"art-{gk}-{size}", "", () =>
            {
                var a = new UiSvg(116, 100);
                Contain(a, Chest(gk, size + "-grow"), 0, 0, 116, 100);
                return a;
            }, x + 22, y + ys[0] + 6 + bob, 1, Shrink(held, wcx - 22, wcy - ys[0] - 6 - bob), 0));
            list.Add(_kept.Piece($"chip-{gk}-{size}", "", () =>
            {
                var chipT = T(Black, 9, SIZE_INK[ti], 0.8f);
                string chip = ShopData.SIZE_NAME[ti].ToUpperInvariant();
                float cw = W(chip, chipT) + 14 + 2 * Bw(1.5f), ch = LH(chipT) + 4 + 2 * Bw(1.5f);
                var cs = new UiSvg(cw, ch);
                cs.Box(0, 0, cw, ch, new BoxStyle { Radius = 999, Gradient = SIZE_DOT[ti], GradientAngle = 135, BorderWidth = Bw(1.5f), BorderColor = "#ffffff" });
                cs.Text(chip, 7 + Bw(1.5f), 2 + Bw(1.5f), chipT);
                return cs;
            }, x + 8 + 2 + 5, y + ys[0] + 2 + 5, 1, Shrink(held, wcx - (8 + 2 + 5), wcy - ys[0] - (2 + 5)), 2));
            // OPEN · price
            bool gems = C.T.Cur == "gems";
            string price = Prof.Fmt(Costs(C.T.Price));
            bool sale = Sale;   // (its birthday price: the usual one crossed out where OPEN is)
            GoldBtn(list, $"buy:{gk}:{size}", null, x + 10, y + ys[3], 140, 38, 0, false, "gold", 1, 14, b =>
            {
                var wasT = T(Heavy, 13, "#8a4a06");
                string was = Prof.Fmt(C.T.Price);
                var (ow, oh) = sale ? (W(was, wasT), LH(wasT)) : LetteringSize("OPEN", 15);
                var (pw, ph) = LetteringSize(price, 15);
                float rw = ow + 5 + 22 + 5 + pw, x0 = (140 - rw) / 2;
                if (sale) Strike(b, was, x0, (38 - oh) / 2, wasT); else Lettering(b, "OPEN", "whiteB", 15, x0, (38 - oh) / 2);
                Contain(b, gems ? Gem(0) : Coin(0), x0 + ow + 5, 8, 22, 22);
                Lettering(b, price, "whiteB", 15, x0 + ow + 32, (38 - ph) / 2);
            }, price + "|" + gems + (sale ? "|sale" : ""));
        }

        void RainbowLine(List<ScreenPiece> list, string gk, float ox)
        {
            // (2027-01-01, the user: the Rainbow squishies can't be had yet, so nothing in the Shop says how)
            if (!Unlocks.Rainbow || ShopData.RainbowMode != "chest") return;
            var C = ShopData.Chest(gk, "set", _profile, _artIds);
            var rb = C.Earned;
            float y = CARDS_Y - 3 + 212;
            if (rb == null || rb.Reward == null) return;
            if (rb.Ready && !rb.Opened)
            {
                GoldBtn(list, $"buy:{gk}:set", "RAINBOW CHEST READY · OPEN", (SW - 300) / 2 + ox, y - 3, 300, 32, 14, true);
                return;
            }
            var nt = Note(11);
            int left = Math.Max(0, rb.Need - rb.Have);
            string text = rb.Opened ? $"{rb.Reward.Name}, this group's Rainbow, is in your squad." : $"Unlock {left} more {(ShopData.GROUP_LABEL.TryGetValue(gk, out var gl) ? gl : "group")} {(left == 1 ? "pal" : "pals")} to earn the Rainbow chest with {rb.Reward.Name} inside · {rb.Have} / {rb.Need}";
            var (svg, tw, th) = _kept.Get("rb-" + gk, text, () =>
            {
                float w0 = 14 + 7 + W(text, nt);
                var s = new UiSvg(w0, 26);
                s.Box(0, 6, 14, 14, new BoxStyle { Radius = 7, Gradient = SIZE_DOT[4], GradientAngle = 90, BorderWidth = Bw(1.5f), BorderColor = "#ffffff" });
                s.Text(text, 21, (26 - LH(nt)) / 2, nt);
                return s;
            });
            list.Add(Piece("rb-" + gk, svg, tw, th, (SW - tw) / 2 + ox, y, 1, null, 4));
        }
    }
}
