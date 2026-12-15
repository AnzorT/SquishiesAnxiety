// The "Challenge Complete!" pop-up over whatever screen is up (2026-12-15): Squish Time, the house and its games, a
// game's revive or hint video, the spin, the Shop. One for the app, under the menu's top-left (as every screen), its
// pieces over the screens' and the menu's (its bones: 20000) and under the loading covers (24000). It listens to
// DailyProgress.Completed and plays ChallengePopupView on its own clock; its pieces are listed only while it shows.
// Its taps: the screens that read touches through App/ScreenHost.Read get none on it (ScreenHost.OverlayHit: a tap on
// it closes it); Squish Time and the house, which read their own, ask Hit and pass the tap on (Tap). The all-done
// banner's CLAIM! shows only while a screen says where it goes (Claim: out to the menu, which opens Daily Challenges).
using System;
using SquishSquad.Anim;
using SquishSquad.Screens;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.App
{
    public sealed class DailyPopup : MonoBehaviour
    {
        /// <summary>The pop-up's sorting order: over the screens and the menu, under the loading covers.</summary>
        public const int Order = 23000;
        static DailyPopup _on;

        /// <summary>The screen that's up and can take the player to Daily Challenges (Squish Time, the house): the
        /// all-done banner's CLAIM! calls it. Null: no CLAIM!, the banner says where to go (the menu opens the sheet the
        /// next time it's up all the same: DailyNotice.ClaimAsked).</summary>
        public static Action Claim;

        /// <summary>Once, with the screens' parent (the menu's transform: the screen's top-left, dp → px by
        /// UiPiece.PxPerDp).</summary>
        public static void Install(Transform screenTopLeft)
        {
            if (_on != null) return;
            var go = new GameObject("Daily challenge popup");
            go.transform.SetParent(screenTopLeft, false);
            _on = go.AddComponent<DailyPopup>();
        }

        public static bool Showing => _on != null && _on._view != null && _on._view.Showing;
        /// <summary>Whether a point (dp, the screen's top-left) is on the banner.</summary>
        public static bool Hit(float xDp, float yDp) => Showing && _on._view.Hit(xDp, yDp);
        /// <summary>A tap on the banner: it goes (all done with a CLAIM!: to the claim).</summary>
        public static void Tap() { if (Showing) _on._view.Tap(); }

        ChallengePopupView _view;
        ScreenHost _host;
        Ticker _clock;
        float _w, _h;
        static readonly Action ClaimNow = () => { DailyNotice.ClaimAsked = true; Claim?.Invoke(); };
        static double NowMs => Time.unscaledTimeAsDouble * 1000;

        void OnEnable()
        {
            DailyProgress.Completed += OnDone;
            ScreenHost.OverlayHit = p => Hit(p.x, p.y);
            ScreenHost.OverlayTap = Tap;
        }

        void OnDisable()
        {
            DailyProgress.Completed -= OnDone;
            ScreenHost.OverlayHit = null; ScreenHost.OverlayTap = null;
        }

        void OnDestroy()
        {
            _host?.Dispose();
            if (_on == this) _on = null;
        }

        void OnDone(DailyProgress.Done d)
        {
            Ensure();
            _host ??= new ScreenHost(transform, "Challenge popup pieces") { BaseOrder = Order };
            _clock.Tick(NowMs);
            // (CLAIM! only where a tap on it can take the player there)
            _view.OnClaim = Claim != null ? ClaimNow : null;
            for (int i = 0; i < d.Titles.Count; i++)
                _view.Show(d.Titles[i], Progression.CHALLENGE_COINS, d.Count - (d.Titles.Count - 1 - i), d.Total);
        }

        void Ensure()
        {
            float w = Screen.width / UiPiece.PxPerDp, h = Screen.height / UiPiece.PxPerDp;
            if (_view != null && w == _w && h == _h) return;
            ScreenViewHost.EnsureLoaders();
            _clock ??= new Ticker(NowMs);
            _view = new ChallengePopupView(w, h, _clock);
            _w = w; _h = h;
        }

        // (after the screens' Update: their taps on it are in; nothing at all while it's not showing)
        void LateUpdate()
        {
            if (_view == null || _host == null) return;
            _clock.Tick(NowMs);
            if (_view.Showing) { _host.Show(_view.Pieces()); return; }
            // gone: its pieces go with their pictures (a few MB, OPTIMIZATION.md: not kept hidden until the next one, a
            // few a day); the next is drawn again, its confetti ahead of its burst as before
            _host.Dispose(); _host = null;
        }
    }
}
