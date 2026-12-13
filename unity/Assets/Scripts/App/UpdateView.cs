// The "Update needed" pop-up in Unity (Ui/Screens/UpdateArt): shown by AppFlow after the loading screen when this app
// is older than config/version's `latest` (Backend/AppVersion.cs), instead of the log in screen or the menu. Nothing
// gets past it: the X and the CLOSE APP button both close the app (AppQuit.Kill). Held buttons shrink, as the verify
// screen's. Only the button's light changes from frame to frame: that piece alone is made again then.
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using UnityEngine;

namespace SquishSquad.App
{
    public sealed class UpdateView : MonoBehaviour
    {
        readonly UpdateUi _ui = new UpdateUi();
        string _current, _latest;
        UpdateArt _art;
        ScreenHost _host;
        Dictionary<string, Frame> _f;
        List<ScreenPiece> _shown;
        string _down, _shownKey;
        int _glintAt = -1;
        double _openedAt, _shownGlint;
        bool _closing;

        public static UpdateView Create(Transform parent, string current, string latest)
        {
            var go = new GameObject("Update needed");
            go.transform.SetParent(parent, false);
            var v = go.AddComponent<UpdateView>();
            v._current = current;
            v._latest = latest;
            return v;
        }

        void Start()
        {
            _openedAt = Time.unscaledTimeAsDouble * 1000;
            UiPiece.PxPerDp = Screen.height / 384f;
            _host = new ScreenHost(transform, "pieces");
        }

        void OnDestroy() => _host?.Dispose();

        void Update()
        {
            if (_closing) return;
            double now = Time.unscaledTimeAsDouble * 1000;
            float w = Screen.width / UiPiece.PxPerDp;
            if (_art == null || _art.W != w)
            {
                UiPiece.PxPerDp = Screen.height / 384f;
                _art = new UpdateArt(Screen.width / UiPiece.PxPerDp, 384);
                _f = _art.Layout(_current, _latest);
            }
            var p = ScreenHost.Read();
            if (p.Down) _down = _art.HitTest(_f, p.Dp.x, p.Dp.y) ?? "";
            if (_down != null && p.Held) _ui.Pressed = _down != "" && _art.HitTest(_f, p.Dp.x, p.Dp.y) == _down ? _down : null;
            if (_down != null && p.Up)
            {
                var hit = _art.HitTest(_f, p.Dp.x, p.Dp.y);
                _down = null;
                _ui.Pressed = null;
                if (hit == "x" || hit == "close") { _closing = true; AppQuit.Kill(); return; }
            }
            _ui.GlintMs = now - _openedAt;
            _ui.CreatureShown = _host.Creature != null && _host.Creature.gameObject.activeSelf;
            var key = $"{w}|{_ui.Pressed}|{_ui.CreatureShown}";
            double glint = System.Math.Floor(_ui.GlintMs / 16);
            if (key == _shownKey && glint == _shownGlint) return;
            _shownGlint = glint;
            if (key == _shownKey && _shown != null && _glintAt >= 0)
            {
                var g = _shown[_glintAt];
                var m = AuthArt.GlintSvg(g.W, g.H, _ui.GlintMs).Markup;
                if (m != g.Svg) { g.Svg = m; _host.Show(_shown); }
                return;
            }
            _shownKey = key;
            _shown = _art.Pieces(_current, _latest, _ui, _f);
            _glintAt = _shown.FindIndex(x => x.Id == "glint");
            _host.Show(_shown);
        }
    }
}
