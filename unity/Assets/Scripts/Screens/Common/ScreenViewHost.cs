// A screen of this folder in Unity: its view (pure C#, IScreenView) on its own clock (Anim's Ticker: the app's
// Animated), its pieces on screen through App/ScreenHost (one UiPiece each, redrawn only when its SVG changes), the
// player's touches handed to it in dp, Escape (Android's back) to Back(). Every screen here derives from this:
//   var s = AchievementsScreen.Create(parent, profile, ...); s.OnExit = ...;   then Init(nowMs) (Unity's Start does
//   it) and, outside play mode (CI screenshots), Advance(nowMs).
// A screen may come up behind a loading screen (MakeCover, 2026-11-30: the Shop's): the first frame shows only that,
// then the screen's pictures are drawn a few at a time (BuildBudgetMs a frame) and the cover is told how far along it
// is, until it's done and has gone. And it may be left behind one (MakeExitCover: the Shop's storefront, closing): it
// comes up over the screen, the screen closes under it once it's opaque, and it plays on over the menu (CoverRunner).
// The two share the cover's pieces: kept (hidden) after the way in, the way out draws nothing again.
// `parent` is the screen's top-left (dp → px by UiPiece.PxPerDp, y down), as the games' screens are placed.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.App;
using SquishSquad.Backend;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.Screens
{
    [DefaultExecutionOrder(-40)]
    public abstract class ScreenViewHost : MonoBehaviour
    {
        /// <summary>Back out of the screen (its back orb, Android's back, its last button): the host removes it.</summary>
        public Action OnExit;

        protected IScreenView View;
        protected Ticker Clock;
        protected float ScreenW, ScreenH;   // px (0: Screen)
        protected float Wdp, Hdp;
        ScreenHost _host;
        /// <summary>The screen's pieces on screen (its live creature: Host.Creature, Host.CreatureRig).</summary>
        protected ScreenHost Host => _host;
        bool _started, _wasDown;
        IDictionary<string, object> _pendingProfile;
        IProfileFeed _feed;

        protected static T Make<T>(Transform parent, string name, float screenW, float screenH) where T : ScreenViewHost
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var s = go.AddComponent<T>();
            s.ScreenW = screenW; s.ScreenH = screenH;
            return s;
        }

        protected abstract IScreenView Build(float wDp, float hDp);
        /// <summary>A loading screen over this one while its pictures are first drawn (default: none).</summary>
        protected virtual SquishSquad.Ui.Screens.ILoadingCover MakeCover(float wDp, float hDp) => null;
        /// <summary>A loading screen played as this one is left (default: none: it closes at once).</summary>
        protected virtual SquishSquad.Ui.Screens.IExitCover MakeExitCover(float wDp, float hDp) => null;
        /// <summary>How long a frame may spend drawing the screen's pictures while its cover is up.</summary>
        public const double BuildBudgetMs = 8;
        /// <summary>The covers' sorting order: over the screens' pieces and the menu's (its top: the bones' 20000), well
        /// inside the 16 bits a sortingOrder has (UiPiece.SafeOrder: 100000, as it was, put every piece of the cover at
        /// 32767, in no order among themselves).</summary>
        public const int CoverOrder = 24000;
        bool _leaving;

        SquishSquad.Ui.Screens.ILoadingCover _cover;
        ScreenHost _coverHost;
        double _coverT0, _now;
        bool _building;
        /// <summary>The profile changed (the feed): the screen shows it (default: nothing).</summary>
        protected virtual void ProfileChanged(IDictionary<string, object> profile) { }
        /// <summary>Touches reach the screen (not while it's made behind what was up).</summary>
        protected virtual bool TakesTouches => true;
        /// <summary>Android's back (default: out).</summary>
        protected virtual void Back() => Exit();
        /// <summary>Each frame before the pieces are taken (text entry, the caret...).</summary>
        protected virtual void Frame() { }
        /// <summary>The phone's fullscreen text editor covers the screen (App/TextEntry): nothing is taken or drawn under it
        /// until it closes.</summary>
        protected virtual bool Covered => false;

        protected void Exit()
        {
            if (_leaving) return;
            var cover = SquishSquad.App.PerfLab.Covers && _started ? MakeExitCover(Wdp, Hdp) : null;
            if (cover == null) { OnExit?.Invoke(); return; }
            _leaving = true;
            // the way in's cover, if it's still there, is over; its pieces (kept, hidden) are the way out's
            _cover = null; _building = false;
            if (_host != null) _host.Hold = false;
            var host = _coverHost ?? new ScreenHost(transform.parent != null ? transform.parent : transform, name + " loading") { BaseOrder = CoverOrder };
            _coverHost = null;
            host.Shown = true;
            CoverRunner.Run(transform.parent != null ? transform.parent : transform, cover, host, () => OnExit?.Invoke());
        }
        protected static DateTime Now => DateTime.Now;
        /// <summary>Up and still: built, its loading screen gone, not leaving (the first-run tutorial waits for it).</summary>
        public bool Settled => _started && _cover == null && !_building && !_leaving;

        /// <summary>The profile feed to follow (UserData.Feed), if any: changes reach ProfileChanged on the main thread.</summary>
        protected void Follow(IProfileFeed feed)
        {
            if (feed == null) return;
            _feed = feed;
            _feed.Changed += OnFeed;
        }
        void OnFeed(IDictionary<string, object> p) { lock (this) _pendingProfile = p; }

        public static void EnsureLoaders()
        {
            UiFont.ReadJson ??= name => Resources.Load<TextAsset>("Fonts/" + name)?.text;
            UiFont.ParseJson ??= json => JsonUtility.FromJson<UiFontData>(json);
            Roster.ReadText ??= path => Resources.Load<TextAsset>(path)?.text;
            ChestSmashView.Forget ??= ScreenHost.ForgetPictures;
            ChestSmashView.Preload ??= ScreenHost.PreloadPictures;
            ChestSmashView.Decode ??= ScreenHost.DecodeAhead;
            // (HOW TO PLAY's first visit, once per device: Games/Shared/HowToOverlay)
            SquishSquad.Games.Shared.HowToOverlay.WasSeen ??= k => PlayerPrefs.GetInt("howto." + k, 0) == 1;
            SquishSquad.Games.Shared.HowToOverlay.MarkSeen ??= k => { if (PlayerPrefs.GetInt("howto." + k, 0) == 1) return; PlayerPrefs.SetInt("howto." + k, 1); PlayerPrefs.Save(); };
        }

        void Start() => Init(Time.unscaledTimeAsDouble * 1000);

        /// <summary>Builds the screen with the clock at `nowMs` (Unity calls it; CI screenshots call it outside play mode).</summary>
        public void Init(double nowMs)
        {
            if (_started) return;
            _started = true;
            EnsureLoaders();
            Clock = new Ticker(nowMs);
            Ticker.Default = Clock;
            Wdp = (ScreenW > 0 ? ScreenW : Screen.width) / UiPiece.PxPerDp;
            Hdp = (ScreenH > 0 ? ScreenH : Screen.height) / UiPiece.PxPerDp;
            _host = new ScreenHost(transform, name + " pieces");
            View = Build(Wdp, Hdp);
            _now = nowMs;
            _cover = SquishSquad.App.PerfLab.Covers ? MakeCover(Wdp, Hdp) : null;
            if (_cover != null)
            {
                // the first frame: only the cover (the screen's pictures from the next one on)
                _coverT0 = nowMs;
                _building = true;
                // (under the screen's parent, not the screen: the way out plays on after the screen is gone)
                _coverHost = new ScreenHost(transform.parent != null ? transform.parent : transform, name + " loading") { BaseOrder = CoverOrder };
                _coverHost.Show(_cover.Pieces(0));
                return;
            }
            Show();
        }

        /// <summary>Makes the view again (Build) and shows it: for a change Build reads that the view can't take in place
        /// (Settings' developer mode switched on).</summary>
        protected void Rebuild()
        {
            if (!_started) return;
            View = Build(Wdp, Hdp);
            Show();
        }

        /// <summary>Moves the clock to `nowMs` and shows that frame (CI screenshots).</summary>
        public void Advance(double nowMs)
        {
            if (!_started) Init(nowMs);
            Ticker.Default = Clock;
            Clock.Tick(nowMs);
            _now = nowMs;
            Show();
        }

        void Update()
        {
            if (!_started) return;
            Ticker.Default = Clock;
            _now = Time.unscaledTimeAsDouble * 1000;
            Clock.Tick(_now);
            IDictionary<string, object> p;
            lock (this) { p = _pendingProfile; _pendingProfile = null; }
            if (p != null) ProfileChanged(p);
            var ptr = ScreenHost.Read();
            if (_cover != null || _leaving || !TakesTouches) ptr = default;   // (no touches reach the screen under its loading screen)
            if (SquishSquad.App.Tutorial.Blocks) ptr = default;   // (the first-run tutorial's press: off what it lights)
            if (ptr.Down) View.Down(ptr.Dp.x, ptr.Dp.y);
            else if (ptr.Held && _wasDown) View.Move(ptr.Dp.x, ptr.Dp.y);
            if (ptr.Up && _wasDown) View.Up(ptr.Dp.x, ptr.Dp.y);
            _wasDown = ptr.Down || (ptr.Held && _wasDown);
            if (ptr.Up) _wasDown = false;
            if (Input.GetKeyDown(KeyCode.Escape) && !_leaving && !SquishSquad.App.Tutorial.BlocksBack) Back();
            if (this == null || !isActiveAndEnabled) return;
            Show();
        }

        void Show()
        {
            Frame();
            if (Covered) return;
            if (_cover == null) { _host.ShowSome(View.Pieces(), DrawBudgetMs); return; }
            double t = _now - _coverT0;
            if (_building)
            {
                // (drawn, but switched off under the opaque cover until it's all drawn: the cover fades only after that)
                _host.Hold = true;
                var (ready, total) = _host.ShowSome(View.Pieces(), BuildBudgetMs);
                if (ready >= total) { _building = false; _host.Hold = false; }
                _cover.Progress(total == 0 ? 1 : (double)ready / total, t);
            }
            else _host.Show(View.Pieces());
            _coverHost.Show(_cover.Pieces(t));
            if (!_building && _cover.Over(t))
            {
                _cover = null;
                // kept, hidden, for the way out when there is one (its pictures drawn: nothing drawn again then)
                if (MakeExitCoverKept) _coverHost.Shown = false;
                else { _coverHost.Dispose(); _coverHost = null; }
            }
        }

        /// <summary>(2026-12-08) the ms a frame may spend drawing new or changed pictures (no cover up): the rest next frame, a
        /// new one hidden till it's drawn, a changed one keeping its old picture (ScreenHost.ShowSome). Unlimited unless a
        /// screen says so for a page that would otherwise come in one long frame (Feed's WHO'S HUNGRY? tiles).</summary>
        protected virtual double DrawBudgetMs => double.MaxValue;

        /// <summary>Whether the way in's cover is kept for the way out (a screen that has an exit cover says so).</summary>
        protected virtual bool MakeExitCoverKept => false;

        void OnDestroy()
        {
            if (_feed != null) _feed.Changed -= OnFeed;
            _host?.Dispose();
            _coverHost?.Dispose();
            Gone();
        }
        /// <summary>The screen is gone (its pieces with it): a screen lets go of the pictures only it shows.</summary>
        protected virtual void Gone() { }
    }
}
