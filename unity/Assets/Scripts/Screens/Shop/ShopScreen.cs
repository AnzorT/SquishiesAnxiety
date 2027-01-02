// The Shop in Unity (ShopView on screen, the royal Shop of src/screens/ShopScreen.js): the menu's SHOP, its coin / gem
// pills (tab "gems"), Characters' "Find it in chests" (tab "chests") open it:
//   var s = ShopScreen.Create(parent, profile, fb, uid, "daily"); s.OnExit = ...;
// Its moves are the `squad` Cloud Function's (ShopWrites); a chest opens over it (ChestOpening: the treasure vault and
// the smash) and its COLLECT shows the app's toast. It comes up behind its loading screen (MakeCover: the storefront,
// its chests popping in as the Shop is drawn) and leaves behind it too (MakeExitCover: the chests shrink away, the sign
// flips to CLOSED). The profile feed brings each move's result in.
// Real money: OnBuyProduct is the hook (a PRODUCTS key: 'removeAds', 'gems450',
// 'offer:starter' → the grant { granted: 'bundle' | 'pass' | 'gems', chests, gems, offer }, or null; it may throw: its message is shown);
// the menu sets it to Backend/Billing (Google Play). PriceOf gives the store's price labels (default: the set prices, economy.js).
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SquishSquad.Backend;
using UnityEngine;

namespace SquishSquad.Screens
{
    public sealed class ShopScreen : ScreenViewHost
    {
        IDictionary<string, object> _profile, _offers;
        FirebaseClient _fb;
        string _tab, _uid;
        WithChests _stack;
        Func<string, string, Task<bool>> _asking;
        public ShopView Shop { get; private set; }
        /// <summary>A real-money purchase (null: not possible in Unity yet).</summary>
        public Func<string, Task<IDictionary<string, object>>> OnBuyProduct;
        public Func<string, string> PriceOf;

        static bool _billingStarted;
        /// <summary>Real money: Google Play (Backend/Billing), granted by the verifyPurchase Cloud Function. Every place that
        /// opens the Shop calls it right after Create (2026-12-26: Developer mode's Shop didn't, and every price in it said
        /// purchases weren't in the Unity version). Signed out: nothing, the Shop says so when a price is tapped.</summary>
        public void ConnectBilling()
        {
            if (_fb == null || _uid == null) return;
            Products.DefaultOffers ??= ShopData.DefaultOffers;
            if (!_billingStarted) { _billingStarted = true; _ = Billing.Init(_fb); }
            PriceOf = Billing.PriceLabel;
            OnBuyProduct = key => Billing.Buy(_fb, _uid, key);
        }

        /// <summary>`tab`: daily | chests | deals | gems (the old "special", Special offers, is Deals since 2026-12-08). `offers`: config/offers (null: the design's defaults).</summary>
        public static ShopScreen Create(Transform parent, IDictionary<string, object> profile, FirebaseClient fb, string uid, string tab = "chests", IDictionary<string, object> offers = null, float screenW = 0, float screenH = 0)
        {
            var s = Make<ShopScreen>(parent, "Shop", screenW, screenH);
            _current = s;
            s._profile = profile; s._fb = fb; s._uid = uid; s._tab = tab; s._offers = offers;
            s.Follow(fb?.Data.Feed);
            return s;
        }

        const string JarSeenKey = "shop.jarSeen";

        protected override IScreenView Build(float w, float h)
        {
            var v = new ShopView(_profile, _offers, _tab, w, h, Clock, () => DateTime.Now)
            {
                OnBack = Exit,
                PriceOf = PriceOf,
                OnBuyProduct = OnBuyProduct,
                OnSquad = (move, args) => _fb != null ? ShopWrites.Squad(_fb.Functions, move, args, DateTime.Now) : Task.FromException<IDictionary<string, object>>(new SquadError("offline")),
            };
            // the Rare chest and the gem jar for a video (2026-12-16, -24): the rewarded ad (App/Ads.cs; asking if one's ready starts it loading)
            if (SquishSquad.Ui.AdHook.Available)
            {
                SquishSquad.Ui.AdHook.Ready();
                v.AdReady = () => SquishSquad.Ui.AdHook.Ready();
                v.ShowAd = () =>
                {
                    var done = new TaskCompletionSource<bool>();   // (a video closed early never completes it: nothing given)
                    SquishSquad.Ui.AdHook.Show(() => done.TrySetResult(true));
                    return done.Task;
                };
            }
            // the gem jar fills from what it showed last time (kept on the device)
            v.JarSeen = () => PlayerPrefs.HasKey(JarSeenKey) ? PlayerPrefs.GetFloat(JarSeenKey) : double.NaN;
            v.JarSaw = n => { PlayerPrefs.SetFloat(JarSeenKey, (float)n); PlayerPrefs.Save(); };
            // the Deals cards' scenes: loaded behind the loading screen, let go as the Shop closes (Gone)
            v.Preload = SquishSquad.App.ScreenHost.PreloadPictures;
            v.OnBroke = () => SquishSquad.App.Tutorial.Note("coins");
            v.Decode = SquishSquad.App.ScreenHost.DecodeAhead;   // (who's inside a chest: their stills, as its window opens)
            v.Sells = SquishSquad.Backend.Billing.Sold;
            v.PreloadDeals();
            Shop = v;
            _stack = new WithChests(v);
            // under 16: a parent, before Google Play (Backend/Billing asks; one at a time)
            Billing.AskParent = _asking = (key, price) =>
            {
                if (_stack.Over != null) return Task.FromResult(false);
                var said = new TaskCompletionSource<bool>();
                _stack.Over = new GrownUpFlow(BuddyKey(_profile) ?? "mittens", ShopData.NameOf(key, _offers), price, w, h, Clock) { OnDone = yes => { _stack.Over = null; said.TrySetResult(yes); } };
                return said.Task;
            };
            v.OnOpenChest = req =>
            {
                var o = new ChestOpening(req, w, h, Clock, BuddyKey(_profile));
                o.OnCollected = v.Collected;
                _stack.Opening = o;
            };
            return _stack;
        }

        // (2026-11-30, the user) the Shop comes up behind its storefront loading screen: the chests pop onto the shelves
        // as the Shop's pictures are drawn (Ui/Screens/LoadingScreens.cs ShopLoading)
        protected override SquishSquad.Ui.Screens.ILoadingCover MakeCover(float w, float h) => new SquishSquad.Ui.Screens.ShopLoading(w, h, Tip);
        // (one tip for both ways: the way out's first tip is the way in's, its picture already drawn)
        int _tip = -1;
        int Tip => _tip >= 0 ? _tip : (_tip = UnityEngine.Random.Range(0, SquishSquad.Ui.Screens.LoadingTips.Shop.Length));
        // ... and leaves behind it: the chests shrink away, OPEN flips to CLOSED, it fades onto the menu (the way in's
        // pieces kept for it, so nothing is drawn again)
        protected override SquishSquad.Ui.Screens.IExitCover MakeExitCover(float w, float h) => new SquishSquad.Ui.Screens.ShopLoading(w, h, Tip, leaving: true);
        protected override bool MakeExitCoverKept => true;

        /// <summary>The player's squishy (squad/lobby.js selectedId): its picture key, for the vault's coin.</summary>
        public static string BuddyKey(IDictionary<string, object> p)
        {
            ShopData.Ensure();
            var sel = Prof.Get(Prof.Map(Prof.Get(p, "lobby")), "sel");
            string id = sel == null ? null : Prof.IsNum(sel) ? Prof.JsStr(Prof.D(sel)) : sel.ToString();
            if (id == null || !Prof.Owns(p, id) || !RosterConfig.IdOut(id)) id = "1";   // (Mittens: one that's out, config/roster)
            return ShopData.ById.TryGetValue(id, out var c) ? c.Key : null;
        }

        // (the first-run tutorial reads these: App/Tutorial.cs, step 2)
        static ShopScreen _current;
        /// <summary>The Shop that's open (null: none; Unity's null once it's destroyed).</summary>
        public static ShopScreen Current => _current != null ? _current : null;
        /// <summary>The chest being opened over it (null: none).</summary>
        public ChestOpening Opening => _stack?.Opening;

        /// <summary>Opened again on a tab (a pill, GET SEASON CHEST…): that tab, no sheet up.</summary>
        public void GoTab(string tab) => Shop?.GoTab(tab);

        // (Developer mode's "Fill it up") the jar's pop-up, once the loading screen is gone
        double _fillFrom = -1, _fillTo;
        /// <summary>Shows the gem jar filling from `from` to `to` gems (the server's already) once the Shop is up.</summary>
        public void FillJar(double from, double to) { _fillFrom = from; _fillTo = to; }

        protected override void Frame()
        {
            if (_fillFrom < 0 || Shop == null) return;
            if (!Settled) { Shop.JarWaits(_fillFrom); return; }
            Shop.ShowJarFill(_fillFrom, _fillTo);
            _fillFrom = -1;
        }

        protected override void Gone()
        {
            if (Billing.AskParent == _asking) Billing.AskParent = null;
            SquishSquad.App.ScreenHost.ForgetPictures(ShopView.DealsDir);
            SquishSquad.App.ScreenHost.ForgetPictures(ShopView.StillsDir);
        }

        protected override void Back() { if (_stack?.Over is GrownUpFlow ask) { ask.Back(); return; } if (_stack?.Opening == null) Exit(); }

        protected override void ProfileChanged(IDictionary<string, object> profile)
        {
            _profile = profile;
            Shop?.SetProfile(profile);
        }
    }
}
