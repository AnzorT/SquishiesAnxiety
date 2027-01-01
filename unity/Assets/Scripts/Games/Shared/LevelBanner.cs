// The gold banner a level up brings while the game goes on (2026-12-28, the user: a level's pop-up that stops the run every
// few seconds is bad): the level (and its new thing's name) in the lettering over what's new in one short line. It slides
// in, stays a moment, slides out by itself; touches go through it. The park games (ParkGameView) and Shh! Sleepover's Blitz
// (SleepFlowView) show it.
//   Drawn once a Show, as small as its words; then only moved and faded, and not in the list when it's out
//   (OPTIMIZATION.md). Plain C#: no UnityEngine.
using System;
using SquishSquad.Ui.Screens;
using SquishSquad.Ui;
using SquishSquad.Vector;

namespace SquishSquad.Games.Shared
{
    public sealed class LevelBanner
    {
        /// <summary>How long it stays: a level alone, one that brings something new to read.</summary>
        public const double ShortMs = 2800, LongMs = 4600;
        const double SlideMs = 260;
        readonly double _u, _cx, _top, _max;   // dp: a hundredth of the screen's height, its middle, its top, its widest words
        ScreenPiece _p; string _svg; float _w, _h; double _at, _ms;

        /// <summary>It's up (or on its way in or out).</summary>
        public bool Up { get; private set; }
        /// <summary>It's up with something new to read.</summary>
        public bool UpLong => Up && _ms == LongMs;

        public LevelBanner(double unit, double centreX, double top, double maxText) { _u = unit; _cx = centreX; _top = top; _max = maxText; }

        public void Show(string title, string line, bool isNew, double now)
        {
            Up = true; _at = now; _ms = isNew ? LongMs : ShortMs;
            var nm = new TextStyle { Font = "Fredoka_700Bold", Size = (float)(6.6 * _u), Color = "#ffffff" };
            var tx = new TextStyle { Font = "Nunito_800ExtraBold", Size = (float)(4.1 * _u), Color = "#5b2c0c" };
            // (as wide as its words, shrunk to fit if too long)
            double w = Math.Max(Fit(title, ref nm), Fit(line, ref tx)) + 12 * _u, h = 14.6 * _u;
            nm.LineHeight = nm.Size; tx.LineHeight = tx.Size;
            float r = (float)(4.6 * _u), a = (float)(0.45 * _u);
            nm.Shadows = new[] { new Shadow("#8a3f0a", -a, 0, 0), new Shadow("#8a3f0a", a, 0, 0), new Shadow("#8a3f0a", 0, -a, 0), new Shadow("#8a3f0a", 0, a * 2.2f, 0) };
            var s = new UiSvg((float)w, (float)h);
            s.Box(0, (float)(1.1 * _u), (float)w, (float)h, new BoxStyle { Background = "#8a3f0a", Radius = r });
            s.Box(0, 0, (float)w, (float)h, new BoxStyle { Gradient = new[] { "#ffe88c", "#ffc92e", "#ffa51a" }, GradientStops = new[] { 0f, 0.5f, 1f }, Radius = r, BorderWidth = (float)(0.6 * _u), BorderColor = "#fff6d6" });
            s.Text(title, 0, (float)(1.7 * _u), nm, (float)w, 0.5f);
            s.Text(line, 0, (float)(9 * _u), tx, (float)w, 0.5f);
            _svg = s.Markup; _w = (float)w; _h = (float)h;
        }
        double Fit(string text, ref TextStyle st) { double w = UiSvg.Width(text, st); if (w <= _max) return w; st.Size *= (float)(_max / w); return _max; }

        public void Hide() => Up = false;

        /// <summary>Its piece at `now` (ms, Show's clock), null when it's out.</summary>
        public ScreenPiece Piece(double now)
        {
            if (!Up) return null;
            double t = now - _at, left = _ms - t;
            if (left <= 0) { Up = false; return null; }
            double u = Math.Min(1, Math.Max(0, t / SlideMs)), v = Math.Min(1, left / SlideMs), m = Math.Min(u, v), q = u - 1;
            // (in with a little overshoot, out the way it came)
            double dy = (u < 1 ? 2.7 * q * q * q + 1.7 * q * q : v - 1) * 14 * _u;
            _p ??= new ScreenPiece { Id = "level banner", Margin = (float)(2 * _u) };
            _p.Svg = _svg; _p.W = _w; _p.H = _h; _p.Opacity = (float)(m * (2 - m));
            _p.Transform = Affine.Translate((float)(_cx - _w / 2), (float)(_top + dy));
            return _p;
        }
    }
}
