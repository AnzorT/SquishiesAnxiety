// The buddy beside the board (src/squishdoku/Buddy.js): the creature picked in the Lobby, `size` dp, on a soft floor
// shadow; it hops at a right creature (higher on a streak, highest at a solve), shakes at a mistake or the clock, and
// says a word in a bubble for most moments (1100 ms). (2026-12-12, the user: the characters "are not with the updated
// visuals of the characters + they lack the animations") Its current look (Characters/still, drawn from its rig) first,
// then, where the host can draw it, its live rig in its place, as the app's (which takes over after 700 ms there): it
// idles, cheers at the start, on a streak and at a solve, is surprised by a mistake, looks round when time's short and
// cries when it runs out (its hops and shakes go on round the rig by transform). One rig only (OPTIMIZATION.md: about 7 ms a tick on the A15), held (the still in its
// place) while a card is open. No UnityEngine here.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

namespace SquishSquad.Games.Squishdoku
{
    public sealed class SdBuddy
    {
        public readonly float Size;
        readonly SdCreature _c;
        readonly Ticker _tk;
        readonly SdLayer _floor, _body, _bubbleL;
        readonly AnimatedValue _jump = new AnimatedValue(0), _shake = new AnimatedValue(0), _bubble = new AnimatedValue(0);
        int _hideTimer = -1, _moveTimer = -1;
        bool _bad;
        float _bw, _bh;
        // the still: its body's width and height, and where the picture sits from the body's top-left
        readonly float _bodyW, _bodyH, _dx, _dy;
        const float Feet = 3;
        // the live rig (null: the still alone)
        readonly SdLayer _rigL;
        readonly CardCreature _cc;

        static readonly Dictionary<string, string[]> SAY = new Dictionary<string, string[]>
        {
            ["start"] = new[] { "Let's go!", "You got this!", "Squish time!" },
            ["right"] = new[] { "Yay!", "Nice!", "Squishy!", "Woo!", "Yes!" },
            ["streak"] = new[] { "On fire!", "Unstoppable!", "So good!" },
            ["wrong"] = new[] { "Oops!", "Uh-oh!", "Not there!", "Hmm…" },
            ["hurry"] = new[] { "Hurry!", "Quick quick!" },
            ["solve"] = new[] { "We did it!", "Squishtastic!", "Hooray!" },
            ["timeup"] = new[] { "Aww…", "So close!" },
        };

        public SdBuddy(SdCreature c, float size, Ticker tk)
        {
            _c = c; Size = size; _tk = tk;
            _floor = new SdLayer("buddy floor").Set(new Ui.UiSvg(size * 0.6f, size * 0.09f).Box(0, 0, size * 0.6f, size * 0.09f, new Ui.BoxStyle { Background = "rgba(91,52,24,0.3)", Radius = 999 }).Markup, size * 0.6f, size * 0.09f, 1);
            _body = new SdLayer("buddy");
            if (c != null)
            {
                // as wide as 82% of its box, no taller than 92% of it
                float bw = size * 0.82f;
                var st = c.Stand(bw);
                if (st.bodyH > size * 0.92f) { bw *= size * 0.92f / st.bodyH; st = c.Stand(bw); }
                _bodyW = bw; _bodyH = st.bodyH; _dx = st.dx; _dy = st.dy;
                _body.SetPicture(st.picture, st.w, st.h);
                if (c.Key != null && TrioItem.LiveFor != null && TrioItem.LiveFor(new[] { c.Key }))
                {
                    _cc = new CardCreature { Key = c.Key, Kind = "result", State = "idle", Clip = "wait", GreyAbove = -1, MarginTop = 0.3f, MarginSide = 0.45f };
                    _rigL = new SdLayer("buddy rig") { Creature = _cc };
                    _rigL.Set("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"/>", 100, 100, 0);
                }
            }
            _bubbleL = new SdLayer("bubble");
        }

        // the rig's move for a moment (rive-rig's moves; a recording's clip), and back to idle after `ms` (0: it stays)
        void Move(string move, string clip, double ms)
        {
            if (_cc == null) return;
            _cc.State = move; _cc.Clip = clip; _cc.ClipAt = _tk.Now;
            _tk.ClearTimeout(_moveTimer);
            _moveTimer = ms > 0 ? _tk.SetTimeout(() => { _cc.State = "idle"; _cc.Clip = "wait"; _cc.ClipAt = _tk.Now; }, ms) : -1;
        }

        /// <summary>The live rig's move now (null: none), for the tests.</summary>
        public string RigMove => _cc?.State;

        public void React(string kind, int n = 0)
        {
            var k = kind == "right" && n >= 3 ? "streak" : kind;
            if (k == "wrong" || k == "timeup")
            {
                _shake.SetValue(0);
                var vs = new[] { 1, -1, 0.8, -0.8, 0.4, 0 };
                var a = new CompositeAnimation[vs.Length];
                for (int i = 0; i < vs.Length; i++) a[i] = Animated.Timing(_shake, new TimingConfig { ToValue = vs[i], Duration = 55, UseNativeDriver = true });
                Animated.Sequence(a).Start();
            }
            else
            {
                double height = k == "solve" ? 1 : k == "streak" ? 0.8 : 0.5;
                _jump.SetValue(0);
                Animated.Sequence(
                    Animated.Timing(_jump, new TimingConfig { ToValue = height, Duration = 180, Easing = Easing.Out(Easing.Quad), UseNativeDriver = true }),
                    Animated.Timing(_jump, new TimingConfig { ToValue = 0, Duration = 220, Easing = Easing.Bounce, UseNativeDriver = true })).Start();
            }
            // the rig's own move (the transform's hop and shake go on round it, as the app's)
            switch (k)
            {
                case "start": Move("happy", "happy", 1800); break;
                case "streak": Move("happy", "happy", 2400); break;
                case "wrong": Move("surprised", "miss", 1500); break;
                case "hurry": Move("look", "wait", 2000); break;
                case "solve": Move("happy", "happy", 0); break;
                case "timeup": Move("cry", "miss", 0); break;
            }
            if (k != "right" || SdLevel.Random() < 0.55)
            {
                var list = SAY[k];
                Speak(list[(int)Math.Floor(SdLevel.Random() * list.Length)], k == "wrong" || k == "timeup");
            }
        }

        void Speak(string text, bool bad)
        {
            var (svg, w, h) = SdArt.Bubble(text, bad);
            _bubbleL.Set(svg, w, h + 7, 3);
            _bw = w; _bh = h; _bad = bad;
            _bubble.SetValue(0);
            Animated.Spring(_bubble, Fx.Spring(1, 5, 180)).Start();
            _tk.ClearTimeout(_hideTimer);
            _hideTimer = _tk.SetTimeout(() => Animated.Timing(_bubble, new TimingConfig { ToValue = 0, Duration = 180, UseNativeDriver = true }).Start(), 1100);
        }

        public void Unmount() { _tk.ClearTimeout(_hideTimer); _tk.ClearTimeout(_moveTimer); }

        /// <summary>Back to idle (a new board, or a saved one going on).</summary>
        public void Calm() => Move("idle", "wait", 0);

        /// <summary>Its layers with its box's top-left at (x, y). `hold`: the live rig held (its still in its place), as
        /// while a card is open over it.</summary>
        public void Layers(float x, float y, List<SdLayer> o, float opacity = 1, bool hold = false)
        {
            _floor.Transform = Affine.Translate(x + Size * 0.2f, y + Size - Feet - Size * 0.07f);
            _floor.Opacity = opacity;
            o.Add(_floor);
            if (_c != null)
            {
                double jy = -Size * 0.32 * _jump.GetValue(), sx = Size * 0.08 * _shake.GetValue();
                // the body's feet Feet dp above the box's bottom, centred
                var at = Affine.Translate(x + (Size - _bodyW) / 2 + sx, y + Size - Feet - _bodyH + jy);
                var b = _cc != null && !_cc.Failed ? _cc.Body : null;
                bool live = b != null && b.Bw > 0 && b.Bh > 0;
                if (_rigL != null)
                {
                    if (live)
                    {
                        // as big as the still's body, its feet where the still's stand (Ui/Cards/SadBodyItem's way)
                        double k = Math.Min(_bodyW / b.Bw, _bodyH * 1.05 / b.Bh);
                        _cc.Unit = (float)k;
                        _rigL.Transform = Affine.Translate(x + Size / 2 + sx - b.Cx * k, y + Size - Feet + jy - b.Gy * k) * Affine.ScaleBy(k, k);
                    }
                    _rigL.Opacity = live && !hold ? opacity : 0;
                    o.Add(_rigL);
                }
                _body.Transform = at * Affine.Translate(_dx, _dy);
                _body.Opacity = live && !hold ? 0 : opacity;
                o.Add(_body);
            }
            double bub = _bubble.GetValue();
            if (_bubbleL.Markup != null && bub > 0)
            {
                double k = 0.4 + 0.6 * bub;
                // (never off the screen's left edge: the buddy stands bottom left since 2026-12-08)
                _bubbleL.Transform = Affine.Translate(Math.Max(6, x + Card.Snap((Size - _bw) / 2)), y + Size - Size * 0.86 - _bh)
                    * Fx.About(_bw, _bh, Affine.ScaleBy(k, k) * Affine.Rotate(_bad ? 4 : -4));
                _bubbleL.Opacity = (float)Math.Min(1, bub) * opacity;
                o.Add(_bubbleL);
            }
        }
    }
}
