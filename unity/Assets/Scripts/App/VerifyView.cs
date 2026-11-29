// src/screens/VerifyEmailScreen.js in Unity (Ui/Screens/VerifyArt + VerifyModel): "I've verified" asks Firebase again
// (the hopping dots while it does), "Send it again" resends the link, "Log out" is the way back. The gold button moves
// down 3 dp while held.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using UnityEngine;

namespace SquishSquad.App
{
    public sealed class VerifyView : MonoBehaviour
    {
        public readonly VerifyModel Model = new VerifyModel();
        readonly VerifyUi _ui = new VerifyUi();
        IVerifyBackend _backend;
        Action _onVerified, _onLogout;
        VerifyArt _art;
        ScreenHost _host;
        string _down, _shownKey;
        double _busyAt;

        public static VerifyView Create(Transform parent, string email, IVerifyBackend backend, Action onVerified, Action onLogout)
        {
            var go = new GameObject("Verify email");
            go.transform.SetParent(parent, false);
            var v = go.AddComponent<VerifyView>();
            v.Model.Email = email ?? "";
            v._backend = backend;
            v._onVerified = onVerified;
            v._onLogout = onLogout;
            return v;
        }

        double _openedAt, _noteAt = -1e9;
        string _noteSeen = "";

        void Start()
        {
            _openedAt = Time.unscaledTimeAsDouble * 1000;
            UiPiece.PxPerDp = Screen.height / 384f;
            _host = new ScreenHost(transform, "pieces");
        }

        void OnDestroy() => _host?.Dispose();

        void Update()
        {
            double now = Time.unscaledTimeAsDouble * 1000;
            float w = Screen.width / UiPiece.PxPerDp;
            if (_art == null || _art.W != w) { UiPiece.PxPerDp = Screen.height / 384f; _art = new VerifyArt(Screen.width / UiPiece.PxPerDp, 384); }
            // (2026-11-29) laid out (Yoga) again only when what's laid out changes: the card's email, note and busy state
            if (_f == null || _fArt != _art || _fEmail != Model.Email || _fNote != Model.Note || _fBusy != Model.Busy)
            {
                _f = _art.Layout(Model);
                _fArt = _art; _fEmail = Model.Email; _fNote = Model.Note; _fBusy = Model.Busy;
            }
            var f = _f;
            var p = ScreenHost.Read();
            if (p.Down && !AppFlow.InDevPanel(p.Dp)) _down = _art.HitTest(f, p.Dp.x, p.Dp.y) ?? "";
            if (_down != null && p.Held) _ui.Pressed = _down != "" && !(_down == "check" && Model.Busy) && _art.HitTest(f, p.Dp.x, p.Dp.y) == _down ? _down : null;
            if (_down != null && p.Up)
            {
                var hit = _art.HitTest(f, p.Dp.x, p.Dp.y);
                if (hit == _down) Tap(hit);
                _down = null;
                _ui.Pressed = null;
            }
            _ui.DotsMs = Model.Busy ? now - _busyAt : 0;
            _ui.GlintMs = now - _openedAt;
            _ui.CreatureShown = _host.Creature != null && _host.Creature.gameObject.activeSelf;
            // useFadeUp: a new note fades up 6 dp (260 ms, out quad)
            if (Model.Note != _noteSeen) { _noteSeen = Model.Note; _noteAt = now; }
            double nt = Math.Min(1, (now - _noteAt) / 260);
            _ui.NoteT = 1 - (1 - nt) * (1 - nt);
            var key = $"{w}|{Model.Busy}|{Model.Note}|{_ui.Pressed}|{_ui.DotsMs:0}|{_ui.CreatureShown}|{_ui.NoteT:0.000}";
            double glint = Math.Floor(_ui.GlintMs / 16);
            if (key == _shownKey && glint == _shownGlint) return;
            // (2026-11-29) only the button's light moved since the pieces were made (the same key, and the same values
            // exactly, the ones the key rounds too): that piece alone is made again, the others are as a rebuild would
            // make them. Every piece was made again every frame for the glint's clock.
            if (key == _shownKey && _shown != null && _glintAt >= 0 && f == _shownF && _ui.DotsMs == _shownDots && _ui.NoteT == _shownNoteT)
            {
                _shownGlint = glint;
                var g = _shown[_glintAt];
                var m = AuthArt.GlintSvg(g.W, g.H, _ui.GlintMs).Markup;
                if (m != g.Svg) { g.Svg = m; _host.Show(_shown); }
                return;
            }
            _shownKey = key; _shownGlint = glint; _shownF = f; _shownDots = _ui.DotsMs; _shownNoteT = _ui.NoteT;
            _shown = _art.Pieces(Model, _ui, f);
            _glintAt = _shown.FindIndex(p => p.Id == "glint");
            _host.Show(_shown);
        }

        Dictionary<string, Frame> _f, _shownF;
        VerifyArt _fArt;
        string _fEmail, _fNote;
        bool _fBusy;
        List<ScreenPiece> _shown;
        int _glintAt = -1;
        double _shownGlint, _shownDots, _shownNoteT;

        async void Tap(string hit)
        {
            try
            {
                if (hit == "check")
                {
                    if (Model.Busy) return;
                    _busyAt = Time.unscaledTimeAsDouble * 1000;
                    if (await Model.Check(_backend)) _onVerified?.Invoke();
                }
                else if (hit == "resend") await Model.Resend(_backend);
                else if (hit == "logout") _onLogout?.Invoke();
            }
            catch (Exception e) { Debug.LogException(e); }
        }
    }
}
