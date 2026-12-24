// Bubble Scrub's washing (2026-12-24, the user: "instead of the players needing to scrub themselves and pour the soap,
// simply pick the character in the tub, he will be highlighted and then he chooses either scrub or shampoo and then we
// play the animation ... they need to be good so that the user can enjoy and actually feel like they are giving a bath,
// and then with the shower at the end, that item they will need to use themselves"):
//   1. an arrow bobs over each squishy in the tub; a tap picks one: it comes to the middle, glows, the others dim, the
//      camera moves in;
//   2. SCRUB and SHAMPOO, two big buttons, in either order, each once; the player's own hands do it (Wash below):
//      SCRUB: the sponge is dunked, scrubs each patch of mud off in its suds, tickles under each arm, boops the nose;
//      SHAMPOO: the bottle's squeezed over the head, two hands lather it up into a dome, then pull it up into a swirl;
//   3. both done, the shower's in your hand: the rinse is the player's (BathPlay.RinseStep).
// Every picture is drawn once (Resources/Bath: tools/unity/bath-test/wash-art.mjs) and only moved here; the camera moving
// in is in At (each piece's transform), nothing drawn again (OPTIMIZATION.md). The squishy leans, laughs and lifts its
// arms by its rig's own channels (Cr.F, Cr.B). Pure C#.
using System;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Bath
{
    public sealed partial class BathPlay
    {
        public const int Scrub = 0, Shampoo = 1;
        static readonly double[] WashLen = { 7.0, 7.4 };

        // the one in the middle picked; the next one to land there picked as it lands (tapped at the side); what's being
        // done to it (-1: nothing) and for how long (s)
        bool _picked, _pickNext; int _wash = -1; double _wt, _wp, _bounce, _halo;
        // your right hand (or the sponge, the bottle) and your left, stage px, turned, how big; the arms' targets
        double _hx, _hy, _hr, _hs = 1, _gx, _gy, _gr, _armL, _armR, _emit, _beat, _bubAt; int _foamN, _spotAt = -1;
        readonly double[] _look = new double[6];   // its face's targets (frown, smile, close, hap, wide, open)
        double _z = 1, _zx = 585; const double ZoomY = 326;

        bool Begun => _wash >= 0 || _rinseNeed || (_cur != null && (_cur.Did[Scrub] || _cur.Did[Shampoo]));
        /// <summary>SCRUB and SHAMPOO are up.</summary>
        public bool Choosing => Mode == "play" && _picked && _cur != null && _cur.H == null && _wash < 0 && !_rinseNeed && _finishing == 0 && _endAt <= 0;
        bool Cold => Mode == "play" && _tempK > 0 && _temp < 35;

        void Look(double frown = 0, double smile = 0, double close = 0, double hap = 0, double wide = 0, double open = 0)
        { _look[0] = frown; _look[1] = smile; _look[2] = close; _look[3] = hap; _look[4] = wide; _look[5] = open; }

        // ---- picking one ---------------------------------------------------------------------------------------------------
        void PickCur()
        {
            if (_cur == null || _picked || _finishing > 0) return;
            _picked = true; _pickNext = false; PlayMv(_cur, "idle"); _quietAt = _now; _bounce = 0.6;
            Face(_cur, smile: 0.9, hap: 0.5); Snd(BathSounds.PickF); Haptic?.Invoke("light");
            Sparkle(_cur.X, _cur.Y - 0.8 * _cur.S, 7); Ripple(_cur.X, 0.8, true);
        }
        static bool OnBody(Cr c, double x, double y) => Hyp(x - c.X, (y - (c.Y - 0.55 * c.S)) * 1.2) < c.S * 0.45;
        /// <summary>A tap (stage px) on a squishy in the tub: picks it (one at the side comes to the middle for it).</summary>
        bool TapSquishy(double x, double y)
        {
            if (_cur == null || _finishing > 0 || _endAt > 0 || _wash >= 0) return false;
            if (_cur.H == null && OnBody(_cur, x, y))
            {
                if (_rinseNeed) return false;   // (the shower's: your finger on it washes it)
                if (!_picked) PickCur(); else { _bounce = 0.5; Snd(BathSounds.GiggleF); Ripple(_cur.X, 0.6); }
                return true;
            }
            for (int i = 0; i < NSoak; i++)
            {
                var c = _soak[i]; if (c == null || c.H != null || !OnBody(c, x, y)) continue;
                if (Begun) { if (!_rinseNeed) { Pop("Finish " + NameOf(_cur.Key) + " first!", c.X, 170, 24, "#ffe27a"); Snd(BathSounds.TapF); return true; } return false; }
                SwapIn(i); _pickNext = true; return true;
            }
            return false;
        }

        // ---- SCRUB, SHAMPOO --------------------------------------------------------------------------------------------------
        // the two buttons under the squishy, over the tub's front (stage px from the screen's middle and bottom)
        const double BtnY = 424, BtnW = 232, BtnH = 88;
        static double BtnX(int i) => i == Scrub ? 585 - 126 : 585 + 126;
        /// <summary>A button's box (screen dp), while it's up.</summary>
        public (float x, float y, float w, float h)? ButtonBox(int i)
        {
            if (!Choosing) return null;
            var a = Hud(BtnX(i), BtnY, true);
            return ((float)(a.E - BtnW / 2 * _kh), (float)(a.F - BtnH / 2 * _kh), (float)(BtnW * _kh), (float)(BtnH * _kh));
        }
        int OnButton(float x, float y)
        {
            for (int i = 0; i < 2; i++) { var b = ButtonBox(i); if (b != null && x >= b.Value.x && x <= b.Value.x + b.Value.w && y >= b.Value.y && y <= b.Value.y + b.Value.h) return i; }
            return -1;
        }
        void SayCold()
        {
            if (_t <= _coldSay || _cur == null) return;
            _coldSay = _t + 1.2; Snd(BathSounds.ShiverF); Face(_cur, wide: 0.6, frown: 0.5); Pop("Too cold! Warm it up first!", _cur.X, 172, 26, "#bfe9fa");
        }
        void StartWash(int kind)
        {
            if (!Choosing || _cur.Did[kind]) return;
            if (Cold) { SayCold(); return; }
            _wash = kind; _wt = _wp = 0; _emit = _beat = 0; _bubAt = 1; _foamN = 0; _spotAt = -1; _down = false; _armL = _armR = 0; _hs = 1;
            PlayMv(_cur, "idle"); Look(smile: 0.6); Snd(BathSounds.WhooshF); Haptic?.Invoke("light");
            if (kind == Scrub) { _hx = _cur.X + 210; _hy = 500; _hr = 20; }
            else { _hx = _cur.X + 230; _hy = 90; _hr = 60; _gx = _cur.X - 210; _gy = 500; _gr = 40; }
        }
        // this step passes the time `at`
        bool Hit(double at) => _wp < at && _wt >= at;
        static double Seg(double t, double a, double b) => Clamp((t - a) / (b - a), 0, 1);
        // your hand goes to (x, y), turning to deg: quick, never a jump
        void HandTo(double x, double y, double deg, double dt, double quick = 13) { double k = 1 - Math.Exp(-dt * quick); _hx = Lerp(_hx, x, k); _hy = Lerp(_hy, y, k); _hr = Lerp(_hr, deg, k); }
        void LeftTo(double x, double y, double deg, double dt, double quick = 13) { double k = 1 - Math.Exp(-dt * quick); _gx = Lerp(_gx, x, k); _gy = Lerp(_gy, y, k); _gr = Lerp(_gr, deg, k); }

        // its nose, the top of its head and half its width (stage px)
        void Head(Cr c, out double nx, out double ny, out double top, out double hw)
        {
            if (!Pt(c, BathRigPoints.Nose, out var bx, out var by)) { bx = 50; by = 52; }
            nx = SxOf(c, bx); ny = SyOf(c, by); top = ny - 0.78 * c.D * c.S / 100; hw = Clamp(WaistW(c), 44, 74);
        }
        // suds at (x, y): never over its face, eyes to mouth (you see it enjoy it): pushed out to its edge
        void Suds(Cr c, double x, double y, double r, bool pink)
        {
            if (Pt(c, BathRigPoints.Nose, out var bx, out var by))
            {
                double cx = SxOf(c, bx), ey = SyOf(c, c.Foy), my = SyOf(c, by) + 15, cy = (ey + my) / 2;
                double a = Math.Abs(c.Fax) * c.S / 200 + 14 + r * 0.8, b = (my - ey) / 2 + 15 + r * 0.8;   // (a box with round corners)
                double dx = (x - cx) / a, dy = (y - cy) / b, d = Math.Sqrt(Math.Sqrt(dx * dx * dx * dx + dy * dy * dy * dy));
                if (d < 1) { if (d < 0.05) { dx = 0; dy = d = 1; } x = cx + dx / d * a; y = cy + dy / d * b; }
            }
            double w = Clamp(WaistW(c), 44, 74) * (y < c.Y - 0.6 * c.S ? 0.8 : 1);   // (on its body, not in the air beside it)
            FoamAt(Clamp(x, c.X - w, c.X + w), y, r, pink);
        }

        void StepWash(double dt)
        {
            var c = _cur; if (_wash < 0 || c == null) return;
            _wp = _wt; _wt += dt; _emit -= dt; _beat -= dt; _bubAt -= dt;
            Head(c, out var nx, out var ny, out var top, out var hw);
            if (_wash == Scrub) ScrubStep(c, dt, nx, ny, hw); else ShampooStep(c, dt, nx, top, hw);
            // soap bubbles float up off the suds
            if (_bubAt <= 0 && _wt < WashLen[_wash] - 0.8) { _bubAt = 0.24 + Rnd() * 0.3; AddPart(PBub, c.X + (Rnd() - 0.5) * 2.3 * hw, (_wash == Scrub ? 315 : top) - Rnd() * 24, (Rnd() - 0.5) * 24, -46 - Rnd() * 34, 1.9 + Rnd() * 1.3, 5 + Rnd() * 9); }
            if (_wt >= WashLen[_wash]) EndWash(c);
        }

        void EndWash(Cr c)
        {
            int kind = _wash; _wash = -1; c.Did[kind] = true; _armL = _armR = 0; _quietAt = _now;
            foreach (var s in c.Spots) if ((s.Kind == "head") == (kind == Shampoo)) s.Hp = 0;
            Look(smile: 0.8, hap: 0.35); Haptic?.Invoke("success");
            if (!c.Did[Scrub] || !c.Did[Shampoo]) return;
            // the shower, into your hand
            _rinseNeed = true; _rinse0 = Math.Max(1, FoamLeft()); _tool = "rinse"; _touched = false;
            _px = c.X + 10; _py = c.Y - c.S * 1.02; Snd(BathSounds.RinseF);
            Pop("Now rinse!", c.X - 128, 188, 32, "#9fe0f8");
        }

        // ---- the scrub ----
        const double ScDunk = 1.0, ScMud = 3.8, ScArm = 5.4;
        void ScrubStep(Cr c, double dt, double nx, double ny, double hw)
        {
            double t = _wt, ph = t * 13;
            bool rub = false;
            if (t < ScDunk)
            {
                // into the water beside it, and out again dripping
                double x = c.X + hw + 48;
                if (t < 0.35) HandTo(x, 262, 6, dt, 12); else if (t < 0.64) HandTo(x - 4, 346, -4, dt, 17); else HandTo(x - 18, 262, -14, dt, 11);
                Look(smile: 0.5, wide: 0.45, open: 0.15);
                if (Hit(0.5)) { Snd(BathSounds.SplashF); Splash(x, 334, 12); Ripple(x, 1, true); _bounce = 0.35; }
                if (t > 0.66 && Rnd() < 0.5) Drip(_hx - 30 + Rnd() * 60, _hy + 26);
                if (Hit(0.7)) { Snd(BathSounds.FizzF); Pop("Scrub-a-dub-dub!", c.X - 128, 184, 28, "#ffe27a"); }
            }
            else if (t < ScMud)
            {
                // each patch of mud, one after the other, in circles till it's gone
                int n = 0; foreach (var s in c.Spots) if (s.Kind == "mud") n++;
                double each = (ScMud - ScDunk) / Math.Max(1, n), u = (t - ScDunk) / each; int at = Math.Min(n - 1, (int)u), i = 0; u -= at;
                foreach (var s in c.Spots)
                {
                    if (s.Kind != "mud") continue;
                    if (i < at || (i == at && u > 0.86)) { if (s.Hp > 0) { s.Hp = 0; Snd(BathSounds.CleanF); Sparkle(s.X, s.Y, 5); Haptic?.Invoke("light"); } }
                    if (i == at)
                    {
                        if (u > 0.16) s.Hp = Math.Min(s.Hp, 100 * (1 - 0.92 * Seg(u, 0.16, 0.86)));
                        HandTo(s.X + Math.Cos(ph) * 21, s.Y + 4 + Math.Sin(ph) * 13, -12 + 15 * Math.Cos(ph), dt, 17); rub = true;
                    }
                    i++;
                }
                Look(smile: 0.85, close: 0.72, hap: 0.35);
            }
            else if (t < ScArm)
            {
                // paws up by its cheeks, waving: under one arm, where it tickles; then the other
                bool left = t < (ScMud + ScArm) / 2; double side = left ? -1 : 1;
                _armL = 142 + 24 * Math.Sin(t * 19); _armR = 142 + 24 * Math.Sin(t * 19 + 2);
                if (Hit(ScMud) || Hit((ScMud + ScArm) / 2)) { Snd(BathSounds.GiggleF); _bounce = 0.5; if (left) Pop("Hee hee!", c.X - 120, 190, 24, "#ffd6e4"); }
                if (Hit(ScMud + 0.45) || Hit(ScArm - 0.35)) { Snd(BathSounds.GiggleF); Snd(BathSounds.SplashF); Splash(c.X + side * 40, 334, Ticklish(c.Key) ? 16 : 8); Ripple(c.X, 0.9, true); }
                HandTo(c.X + side * (hw * 0.98 + 8 + 9 * Math.Cos(ph * 1.2)), 318 + 11 * Math.Sin(ph * 1.2), side * 16, dt, 16); rub = true;
                _wobble = Math.Max(_wobble, 0.34); Look(smile: 1, hap: 0.95, close: 0.2, open: 0.55);
            }
            else
            {
                // and a boop on the nose; then the sponge goes
                _armL = _armR = 0;
                if (t < 5.82) { HandTo(c.X + hw + 52, ny - 34, 14, dt, 12); Look(smile: 0.5, wide: 0.5); }
                else if (t < 6.0) { HandTo(nx + 32, ny - 5, -10, dt, 34); Look(wide: 1, open: 0.35); }
                else if (t < 6.3) { HandTo(c.X + hw + 60, ny - 26, 12, dt, 11); Look(wide: 1, open: 0.45); }
                else { HandTo(c.X + 260, 560, 40, dt, 6); Look(smile: 1, hap: 0.9, open: 0.3); }
                if (Hit(5.98)) { Snd(BathSounds.BoopF); Haptic?.Invoke("light"); FoamAt(nx, ny - 1, 7.5, false); _bounce = 0.45; Pop("Boop!", nx + 74, ny - 44, 28, "#fff0c4"); }
                if (Hit(6.32)) { Snd(BathSounds.GiggleF); _bounce = 0.6; Sparkle(c.X, ny - 40, 8); }
            }
            if (!rub) return;
            if (_emit <= 0 && _foamN < 26) { _emit = 0.115; _foamN++; Suds(c, _hx + (Rnd() - 0.5) * 62, _hy + (Rnd() - 0.5) * 40, 6.5 + Rnd() * 6.5, false); }
            if (_beat <= 0) { _beat = 0.24; Snd(Rnd() < 0.45 ? BathSounds.SqueakF : BathSounds.ScrubF); if (Rnd() < 0.6) Ripple(c.X + (_hx - c.X) * 0.5, 0.45); }
            if (Rnd() < 0.12) Drip(_hx + (Rnd() - 0.5) * 60, _hy + 26);
        }

        // ---- the shampoo ----
        const double ShPour = 0.65, ShHands = 1.95, ShRub = 2.45, ShPull = 5.0, ShDone = 6.35;
        const int Dome = 24, Swirl = 15;
        void ShampooStep(Cr c, double dt, double nx, double top, double hw)
        {
            double t = _wt;
            if (t < ShHands)
            {
                // the bottle over its head, squeezed side to side
                double u = Seg(t, ShPour, ShHands - 0.1), x = nx + 34 * Math.Sin(u * Math.PI * 2.6 - 1.2);
                if (t < ShHands - 0.1) HandTo(x, top - 26, 8 * Math.Sin(t * 9), dt, 13); else HandTo(c.X + 260, 60, 60, dt, 8);
                bool pour = t > ShPour && t < ShHands - 0.15;
                _hs = pour ? 1 + 0.07 * Math.Sin(t * 26) : 1;
                Look(smile: 0.4, wide: pour ? 0.15 : 0.6, close: pour ? 0.6 : 0, open: 0.1);
                if (pour && _emit <= 0) { _emit = 0.125; Pour(c, _hx + (Rnd() - 0.5) * 8, _hy + 6, top + 6 + Rnd() * 14); }
                return;
            }
            double ph = t * 8.5;
            if (t < ShRub)
            {
                // the bottle's away, your two hands come up
                _hs = 1;
                if (_wp < ShHands) { _hx = c.X + 210; _hy = 500; _hr = -40; }
                Look(smile: 0.6, wide: 0.2);
            }
            if (t < ShPull)
            {
                // round and round, one hand up as the other's down; the head goes with them
                double q = Seg(t, ShHands, ShRub), r = 11 * q;
                HandTo(nx + 47 + r * Math.Cos(ph), top + 6 + 1.2 * r * Math.Sin(ph), -52 + 9 * Math.Sin(ph), dt, 15);
                LeftTo(nx - 47 - r * Math.Cos(ph + 2.6), top + 6 + 1.2 * r * Math.Sin(ph + 2.6), 52 + 9 * Math.Sin(ph), dt, 15);
                if (t >= ShRub)
                {
                    double u = Seg(t, ShRub, ShPull - 0.15);
                    Look(smile: 1, close: 1, hap: 0.1); _rock = Math.Sin(ph) * 5;
                    int want = (int)(u * Dome); while (_foamN < want) DomeSud(c, nx, top, hw, _foamN++);
                    foreach (var s in c.Spots) if (s.Kind == "head") s.Hp = Math.Min(s.Hp, 100 * (1 - u));
                    foreach (var g in _gel) if (g.Landed && g.Gone <= 0 && Rnd() < dt * 2.4) Lather(g);
                    if (_beat <= 0) { _beat = 0.27; Snd(Rnd() < 0.5 ? BathSounds.FizzF : BathSounds.ScrubF); }
                    if (Hit(ShRub + 0.25) || Hit(ShRub + 1.4)) Snd(BathSounds.HumF);
                }
                if (Hit(ShRub + 0.1)) Pop("Mmm, bubbles!", c.X + 132, 186, 28, "#ffc9e2");
            }
            else if (t < ShDone)
            {
                // the lather pulled up into a swirl: three pulls
                double u = Seg(t, ShPull, ShDone - 0.15), pull = u * 3 - Math.Floor(Math.Min(2.999, u * 3)), h = 66 * (Math.Min(2, Math.Floor(u * 3)) + Ease(Math.Min(1, pull * 1.4))) / 3, w = Lerp(44, 20, u);
                HandTo(nx + w + 8, top + 2 - h, -44, dt, 15); LeftTo(nx - w - 8, top + 2 - h, 44, dt, 15);
                Look(smile: 0.9, close: 0.35, wide: 0.1); _rock = 0;
                int want = Dome + (int)(u * Swirl + 0.5); while (_foamN < want) SwirlSud(nx, top, _foamN++ - Dome);
                if (Hit(ShPull + 0.05) || Hit(ShPull + 0.45) || Hit(ShPull + 0.85)) Snd(BathSounds.SqueakF);
            }
            else
            {
                HandTo(c.X + 250, 540, -10, dt, 6); LeftTo(c.X - 250, 540, 10, dt, 6);
                Look(smile: 1, hap: t < 6.6 ? 0 : 0.85, wide: t < 6.6 ? 0.9 : 0, open: t < 6.6 ? 0.4 : 0.25);
                if (Hit(ShDone)) { Snd(BathSounds.CleanF); _bounce = 0.6; Sparkle(nx, top - 60, 10); Pop("Ooh, fluffy!", c.X + 116, top - 6, 28, "#ffc9e2"); Haptic?.Invoke("light"); }
                _armL = _armR = t < 7.1 ? 156 : 0;   // (paws to its cheeks)
            }
        }
        double _rock;
        // a blob from the bottle's spout onto its head
        void Pour(Cr c, double x, double y0, double y1)
        {
            var g = FreeGel(); if (g == null || _gel.Count > 11) return;
            _gel.Add(new Gel { C = c, X = x, Y = y0, X0 = x, Y0 = y0, Y1 = y1, R = 8 + Rnd() * 4, DripL = 5 + Rnd() * 9, G = g });
            if (_squeezeN++ % 2 == 0) Snd(BathSounds.SquirtF);
        }
        // the lather's dome over its head, from the sides in and the bottom up
        void DomeSud(Cr c, double nx, double top, double hw, int i)
        {
            int row = i < 10 ? 0 : i < 18 ? 1 : 2, n = row == 0 ? 10 : row == 1 ? 8 : 6, j = row == 0 ? i : row == 1 ? i - 10 : i - 18;
            j = (j % 2 == 0) ? j / 2 : n - 1 - j / 2;
            double a = (j / (double)(n - 1) - 0.5) * (row == 0 ? 2.5 : row == 1 ? 1.9 : 1.2) + (Rnd() - 0.5) * 0.12, w = Math.Min(54, hw * 0.86);
            Suds(c, nx + Math.Sin(a) * w * (row == 2 ? 0.8 : 1), top + 24 - Math.Cos(a) * 25 - row * 11, 11.5 + Rnd() * 4 - row, true);
        }
        // and the swirl on top: five rounds, each narrower, its tip bent over
        static readonly int[] SwirlRow = { 5, 4, 3, 2, 1 };
        void SwirlSud(double nx, double top, int i)
        {
            int row = 0; while (row < 4 && i >= SwirlRow[row]) i -= SwirlRow[row++];
            int n = SwirlRow[row]; double w = 25 - row * 5.2, u = n == 1 ? 0.75 : i / (double)(n - 1) * 2 - 1;
            FoamAt(nx + u * w + (row == 4 ? 2 : 0), top - 20 - row * 13.5 - u * 2.5, 13.2 - row * 1.7, true);
        }

        // ---- each frame: the camera, the glow, how it holds itself ---------------------------------------------------------
        void StepLook(double dt)
        {
            bool near = _picked && _cur != null && _finishing == 0 && Mode == "play";
            _z += ((near ? _wash >= 0 ? 1.27 : 1.17 : 1) - _z) * (1 - Math.Exp(-dt * 4)); if (Math.Abs(_z - 1) < 0.0005) _z = 1;
            if (near) _zx += (_cur.X - _zx) * (1 - Math.Exp(-dt * 6));
            _halo += ((near ? _wash >= 0 || _rinseNeed ? 0.5 : 1 : 0) - _halo) * (1 - Math.Exp(-dt * 7));
            _bounce = Math.Max(0, _bounce - dt);
            foreach (var c in _all) { float to = near && c != _cur ? 0.8f : 1; if (c.Rig.Tint != to) { c.Rig.Tint += (to - c.Rig.Tint) * (float)(1 - Math.Exp(-dt * 7)); if (Math.Abs(c.Rig.Tint - to) < 0.01f) c.Rig.Tint = to; } }
        }
        // the one in the middle: its face to what it feels, leaning into your hand, its arms, a bounce
        void WashPose(Cr c, double dt)
        {
            bool on = _wash >= 0 && c == _cur; double k = 1 - Math.Exp(-dt * (on ? 9 : 6)), side = 0, press = 0;
            if (on)
            {
                for (int i = 0; i < 6; i++) c.F[i] = Lerp(c.F[i], _look[i], 1 - Math.Exp(-dt * 14));
                if (_wash == Scrub && _wt > ScDunk && _wt < ScArm) { side = Clamp((_hx - c.X) / (c.S * 0.3), -1, 1); press = 0.03 + 0.04 * Math.Abs(Math.Sin(_wt * 13)); }
                if (_wash == Shampoo && _wt > ShRub && _wt < ShPull) press = 0.03 + 0.03 * Math.Sin(_wt * 17);
            }
            else if (_spraying) press = 0.03;
            if (c.H != null) return;   // (a jump's: StepHop)
            double rock = on && _wash == Shampoo ? _rock : 0;
            c.B[CTilt] = Lerp(c.B[CTilt], side * 7 + rock, k); c.B[CLean] = Lerp(c.B[CLean], side * 1.5 + rock * 0.2, k); c.B[CSq] = Lerp(c.B[CSq], press, k);
            c.B[CArmL] = Lerp(c.B[CArmL], on ? _armL : 0, k); c.B[CArmR] = Lerp(c.B[CArmR], on ? _armR : 0, k);
            double b = _bounce > 0 && c == _cur ? Math.Sin(_bounce * 21) * Math.Min(1, _bounce * 2.4) * 0.055 : 0;
            c.Sx = 1 + b; c.Sy = 1 - b;
        }

        // ---- drawing -----------------------------------------------------------------------------------------------------------
        Pc _haloPc, _glowPc, _spongeH, _bottleH, _handR, _handL;
        readonly Pc[] _marks = new Pc[6];
        readonly ScreenPiece[] _btn = new ScreenPiece[2]; readonly int[] _btnFor = { -1, -1 };
        double _btnIn;
        void BuildWash()
        {
            _haloPc = NewPc("halo"); Use(_haloPc, "halo"); _glowPc = NewPc("glow"); Use(_glowPc, "glow");
            _spongeH = NewPc("wash sponge"); Use(_spongeH, "wash-sponge"); _bottleH = NewPc("wash bottle"); Use(_bottleH, "wash-bottle");
            _handR = NewPc("wash hand r"); Use(_handR, "wash-hand"); _handL = NewPc("wash hand l"); Use(_handL, "wash-hand");
            for (int i = 0; i < _marks.Length; i++) { _marks[i] = NewPc("tap mark " + i); Use(_marks[i], "tapmark"); }
            for (int i = 0; i < 2; i++) _btn[i] = Hp("wash button " + i);
        }
        // behind the one picked
        void PlaceGlow()
        {
            if (_halo < 0.01 || _cur == null) return;
            double p = 1 + 0.04 * Math.Sin(_now * 3.4), y = _cur.Y - 0.5 * _cur.S;
            Place(_glowPc, _cur.X, y, 0, p, p, _halo); Place(_haloPc, _cur.X, y, _now * 14 % 360, p, p, _halo * 0.8);
        }
        // your hands over it
        void PlaceHands()
        {
            if (_wash == Scrub) Place(_spongeH, _hx, _hy, _hr, 1, 1);
            else if (_wash == Shampoo && _wt < ShHands) Place(_bottleH, _hx, _hy, _hr, 2 - _hs, _hs);
            else if (_wash == Shampoo) { Place(_handL, _gx, _gy, _gr, -1, 1); Place(_handR, _hx, _hy, _hr, 1, 1); }
        }
        // an arrow over each one to tap
        void PlaceMarks()
        {
            if (_cur == null || _picked || _finishing > 0 || _endAt > 0 || Cold) return;
            int n = 0;
            for (int i = -1; i < NSoak; i++)
            {
                var c = i < 0 ? _cur : _soak[i]; if (c == null || !c.Shown || c.H != null) continue;
                Place(_marks[n], c.X, c.Y - 0.9 * c.S - 5 - 9 * Math.Abs(Math.Sin(_now * 3.6 + n * 0.7))); n++;
            }
        }
        void PlaceButtons(double dt)
        {
            if (!Choosing) { _btnIn = 0; return; }
            _btnIn = Math.Min(1, _btnIn + dt / 0.34);
            for (int i = 0; i < 2; i++)
            {
                bool done = _cur.Did[i]; int st = done ? 1 : 0;
                if (_btnFor[i] != st) { _btnFor[i] = st; SetSvg(_btn[i], BathArt.WashButton(i, done)); }
                double u = BackOut(Clamp(_btnIn * 1.25 - i * 0.25, 0, 1)), k = u * (_pressBtn == i ? 0.92 : done ? 0.94 : 1 + 0.025 * Math.Sin(_now * 5 + i * 1.6));
                if (u <= 0.01) continue;
                _btn[i].Transform = Hud(BtnX(i), BtnY, true) * S(_kh * k) * Affine.Translate(-_btn[i].W / 2, -_btn[i].H / 2 + 4); _btn[i].Opacity = done ? 0.75f : 1; _list.Add(_btn[i]);
            }
        }

        // the line under the tub (made once for what it says)
        string _lineFor, _lineText, _lineIcon; int _lineSt = -1;
        void GuideLine(out string text, out string icon)
        {
            text = icon = null;
            var w = _cur ?? _seated; if (w == null || _finishing > 0 || _endAt > 0 || _wash >= 0) return;
            bool more = false; for (int i = 0; i < NSoak; i++) if (_soak[i] != null) more = true;
            int st = Cold ? 0 : _rinseNeed ? 1 : _cur == null ? -1 : !_picked ? (more ? 2 : 3) : _cur.Did[Scrub] ? 5 : _cur.Did[Shampoo] ? 6 : 4;
            if (st < 0) return;
            if (st != _lineSt || _lineFor != w.Key)
            {
                _lineSt = st; _lineFor = w.Key; string name = NameOf(w.Key).ToUpperInvariant();
                _lineText = st == 0 ? "Brrr! The water is too cold. Tap the HOT tap to warm it up!" : st == 1 ? "Hold the SHOWER to rinse off the suds!" : st == 2 ? "Who's first? Tap a SQUISHY in the tub!"
                    : st == 3 ? "Tap " + name + " to start the bath!" : st == 4 ? "SCRUB or SHAMPOO? You choose!" : st == 5 ? "Lovely! Now the SHAMPOO!" : "Lovely! Now a good SCRUB!";
                _lineIcon = st == 0 ? BathArt.Thermo : st == 1 ? BathArt.Icon["rinse"] : st == 5 ? BathArt.Icon["shampoo"] : st == 6 || st == 4 ? BathArt.Icon["sponge"] : BathArt.TubIcon;
            }
            text = _lineText; icon = _lineIcon;
        }

        // ---- for the tests (tools/unity/bath-test) and the videos ---------------------------------------------------------
        public (bool picked, int wash, double t) TestWash => (_picked, _wash, _wt);
        /// <summary>A stage point on the screen now (dp), the camera moved in or not.</summary>
        public (double x, double y) TestScreen(double x, double y) { var a = At(x, y); return (a.E, a.F); }
        /// <summary>Where to tap one in the tub (stage px): -1 the one in the middle, else its seat; null: nobody there yet.</summary>
        public (double x, double y)? TestSeat(int i) { var c = i < 0 ? _cur : i < NSoak ? _soak[i] : null; return c != null && c.H == null ? (c.X, c.Y - 0.55 * c.S) : ((double, double)?)null; }
        /// <summary>The dirt on the one in the middle (stage px, 100 .. 0 left of it).</summary>
        public System.Collections.Generic.List<(string kind, double x, double y, double hp)> TestSpots()
        {
            var o = new System.Collections.Generic.List<(string, double, double, double)>();
            if (_cur != null) foreach (var s in _cur.Spots) o.Add((s.Kind, s.X, s.Y, s.Hp));
            return o;
        }
        public bool TestDone(int kind) => _cur != null && _cur.Did[kind];
        public string TestKey => _cur?.Key;
        /// <summary>The hot tap (screen dp).</summary>
        public (double x, double y) TestTap() => TestScreen(TapX, TapP[1]);
        public int TestSuds => FoamLeft();
    }
}
