// Bubble Scrub's washing (2026-12-24, the user: "instead of the players needing to scrub themselves and pour the soap,
// simply pick the character in the tub, he will be highlighted and then he chooses either scrub or shampoo and then we
// play the animation ... they need to be good so that the user can enjoy and actually feel like they are giving a bath,
// and then with the shower at the end, that item they will need to use themselves"):
//   1. an arrow bobs over each squishy in the tub waiting for something; a tap picks one: it glows, the others dim;
//   2. SCRUB and SHAMPOO, two big buttons, in either order, each once; the player's own hands do it (Wash below):
//      SCRUB: the sponge is dunked, scrubs each patch of mud off in its suds, tickles under each arm, boops the nose;
//      SHAMPOO: the bottle's squeezed over the head, two hands lather it up into a dome, then pull it up into a swirl;
//      once it's going the others can be picked: every one in the tub can be washed at once (the user, the same day: "i
//      dont want them to swap places ... multiple animations can be played at once"), each in its own seat;
//   3. one with both done waits for the shower, in your hand: the rinse is the player's (BathPlay.Rinse).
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

        double _glow, _z = 1; bool _near; int _zN; Cr _glowC; const double ZoomX = 600, ZoomY = 326;
        // the camera moved in once washing starts (steady, as several are washed at once): the smaller the tub the closer
        static readonly double[] ZoomIn = { 1.17, 1.12, 1.12, 1.08, 1.04, 1 };
        // the more in the tub the fewer and bigger each one's suds (each is a piece: OPTIMIZATION.md)
        bool Many => TubN > 2;
        double SudK => Many ? 1.24 : 1;

        static bool Begun(Cr c) => c.Wash >= 0 || c.Rinse || c.Did[Scrub] || c.Did[Shampoo];
        bool Washing() { foreach (var c in _seat) if (c != null && c.Wash >= 0) return true; return false; }
        // in its seat with nothing being done to it: it can be picked
        static bool Free(Cr c) => c != null && c.Seat >= 0 && c.InTub && c.H == null && c.Wash < 0 && !c.Rinse && !c.Fin;
        // whose name and meter the HUD shows: the last one picked, else one begun
        Cr Focus()
        {
            if (_cur != null && _cur.Seat >= 0) return _cur;
            foreach (var c in _seat) if (c != null && Begun(c)) return c;
            return TubN == 1 && _seat[0] != null && _seat[0].H == null ? _seat[0] : null;
        }
        /// <summary>SCRUB and SHAMPOO are up.</summary>
        public bool Choosing => Mode == "play" && Free(_pick) && _endAt <= 0 && !Cold;   // (cold: only the hot tap)
        bool Cold => Mode == "play" && _tempK > 0 && _temp < 35;

        static void Look(Cr c, double frown = 0, double smile = 0, double close = 0, double hap = 0, double wide = 0, double open = 0)
        { var l = c.Look; l[0] = frown; l[1] = smile; l[2] = close; l[3] = hap; l[4] = wide; l[5] = open; }

        // ---- picking one ---------------------------------------------------------------------------------------------------
        void Pick(Cr c)
        {
            if (!Free(c) || _pick == c) return;
            if (_pick != null) _pick.NextMv = _now + 3;
            _pick = _cur = _glowC = c; _glow = 0; _near = true; c.Z = ++_zN; _btnIn = 0;
            PlayMv(c, "idle"); c.Bounce = 0.6; Face(c, smile: 0.9, hap: 0.5); Snd(BathSounds.PickF); Haptic?.Invoke("light");
            Sparkle(c.X, c.Y - 0.8 * c.S, 7); Ripple(c.X, 0.8, true);
        }
        /// <summary>A tap (stage px) on a squishy in the tub: picks it where it sits, whatever's being done to the others.</summary>
        bool TapSquishy(double x, double y)
        {
            if (_endAt > 0) return false;
            Cr hit = null; double best = 1e9;
            foreach (var c in _seat)
            {
                if (c == null || !c.InTub || c.H != null) continue;
                double d = Hyp(x - c.X, (y - (c.Y - 0.55 * c.S)) * 0.8);
                if (d < c.S * 0.45 && d < best) { best = d; hit = c; }
            }
            if (hit != null && Cold) { SayCold(hit); return true; }
            if (hit == null || hit.Rinse) return false;   // (ready for the shower: your finger on it washes it)
            if (Free(hit) && hit != _pick) Pick(hit); else { hit.Bounce = 0.5; Snd(BathSounds.GiggleF); Ripple(hit.X, 0.6); }
            return true;
        }

        // ---- SCRUB, SHAMPOO --------------------------------------------------------------------------------------------------
        // the two buttons over the tub's front (stage px from the screen's middle and bottom)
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
        void SayCold(Cr c)
        {
            if (_t <= _coldSay || c == null) return;
            _coldSay = _t + 1.2; Snd(BathSounds.ShiverF); Face(c, wide: 0.6, frown: 0.5); Pop("Too cold! Tap the HOT tap!", 585, 150, 28, "#bfe9fa");
        }
        void StartWash(int kind)
        {
            var c = _pick; if (!Choosing || c.Did[kind]) return;
            _pick = null;   // (the others can be picked while it's washed)
            c.Wash = kind; c.Wt = c.Wp = 0; c.Emit = c.Beat = 0; c.BubAt = 1; c.FoamN = 0; c.ArmL = c.ArmR = 0; c.Hs = 1;
            PlayMv(c, "idle"); Look(c, smile: 0.6); Snd(BathSounds.WhooshF); Haptic?.Invoke("light");
            if (kind == Scrub) { c.Hx = c.X + 210; c.Hy = 500; c.Hr = 20; }
            else { c.Hx = c.X + 230; c.Hy = 90; c.Hr = 60; c.Gx = c.X - 210; c.Gy = 500; c.Gr = 40; }
        }
        // this step passes the time `at`
        static bool Hit(Cr c, double at) => c.Wp < at && c.Wt >= at;
        static double Seg(double t, double a, double b) => Clamp((t - a) / (b - a), 0, 1);
        // your hand goes to (x, y), turning to deg: quick, never a jump
        static void HandTo(Cr c, double x, double y, double deg, double dt, double quick = 13) { double k = 1 - Math.Exp(-dt * quick); c.Hx = Lerp(c.Hx, x, k); c.Hy = Lerp(c.Hy, y, k); c.Hr = Lerp(c.Hr, deg, k); }
        static void LeftTo(Cr c, double x, double y, double deg, double dt, double quick = 13) { double k = 1 - Math.Exp(-dt * quick); c.Gx = Lerp(c.Gx, x, k); c.Gy = Lerp(c.Gy, y, k); c.Gr = Lerp(c.Gr, deg, k); }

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
            FoamAt(c, Clamp(x, c.X - w, c.X + w), y, r, pink);
        }

        void StepWash(Cr c, double dt)
        {
            if (c.Wash < 0) return;
            c.Wp = c.Wt; c.Wt += dt; c.Emit -= dt; c.Beat -= dt; c.BubAt -= dt;
            Head(c, out var nx, out var ny, out var top, out var hw);
            if (c.Wash == Scrub) ScrubStep(c, dt, nx, ny, hw); else ShampooStep(c, dt, nx, top, hw);
            // soap bubbles float up off the suds
            if (c.BubAt <= 0 && c.Wt < WashLen[c.Wash] - 0.8) { c.BubAt = (0.24 + Rnd() * 0.3) * (Many ? 1.6 : 1); AddPart(PBub, c.X + (Rnd() - 0.5) * 2.3 * hw, (c.Wash == Scrub ? 315 : top) - Rnd() * 24, (Rnd() - 0.5) * 24, -46 - Rnd() * 34, 1.9 + Rnd() * 1.3, 5 + Rnd() * 9); }
            if (c.Wt >= WashLen[c.Wash]) EndWash(c);
        }

        // its words: beside it alone in the tub; with others in it, over its own head, smaller, neighbours' at two heights
        void Say(Cr c, string text, double dx, double y, double size, string col)
        {
            if (TubN == 1) Pop(text, c.X + dx, y, size, col); else Pop(text, c.X, c.Seat == 1 || c.Seat == 2 || c.Seat == 5 ? 190 : 150, size * 0.8, col);
        }

        void EndWash(Cr c)
        {
            int kind = c.Wash; c.Wash = -1; c.Did[kind] = true; c.ArmL = c.ArmR = c.Rock = 0; c.NextMv = _now + 4;
            foreach (var s in c.Spots) if ((s.Kind == "head") == (kind == Shampoo)) s.Hp = 0;
            Face(c, smile: 0.8, hap: 0.35); Haptic?.Invoke("success");
            // the other one still to do: picked again by itself if you've nobody else picked
            if (!c.Did[Scrub] || !c.Did[Shampoo]) { if (_pick == null) Pick(c); return; }
            c.Rinse = true; c.Rinse0 = Math.Max(1, FoamLeft(c));
            if (TubN == 1) Say(c, "Now rinse!", -128, 188, 32, "#9fe0f8");   // (with others in the tub the shower and the line under it say so)
        }

        // ---- the scrub ----
        const double ScDunk = 1.0, ScMud = 3.8, ScArm = 5.4;
        void ScrubStep(Cr c, double dt, double nx, double ny, double hw)
        {
            double t = c.Wt, ph = t * 13;
            bool rub = false;
            if (t < ScDunk)
            {
                // into the water beside it, and out again dripping
                double x = c.X + hw + 48;
                if (t < 0.35) HandTo(c, x, 262, 6, dt, 12); else if (t < 0.64) HandTo(c, x - 4, 346, -4, dt, 17); else HandTo(c, x - 18, 262, -14, dt, 11);
                Look(c, smile: 0.5, wide: 0.45, open: 0.15);
                if (Hit(c, 0.5)) { Snd(BathSounds.SplashF); Splash(x, 334, 12); Ripple(x, 1, true); c.Bounce = 0.35; }
                if (t > 0.66 && Rnd() < 0.5) Drip(c.Hx - 30 + Rnd() * 60, c.Hy + 26);
                if (Hit(c, 0.7)) { Snd(BathSounds.FizzF); Say(c, "Scrub-a-dub-dub!", -128, 184, 28, "#ffe27a"); }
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
                        HandTo(c, s.X + Math.Cos(ph) * 21, s.Y + 4 + Math.Sin(ph) * 13, -12 + 15 * Math.Cos(ph), dt, 17); rub = true;
                    }
                    i++;
                }
                Look(c, smile: 0.85, close: 0.72, hap: 0.35);
            }
            else if (t < ScArm)
            {
                // paws up by its cheeks, waving: under one arm, where it tickles; then the other
                bool left = t < (ScMud + ScArm) / 2; double side = left ? -1 : 1;
                c.ArmL = 142 + 24 * Math.Sin(t * 19); c.ArmR = 142 + 24 * Math.Sin(t * 19 + 2);
                if (Hit(c, ScMud) || Hit(c, (ScMud + ScArm) / 2)) { Snd(BathSounds.GiggleF); c.Bounce = 0.5; if (left) Say(c, "Hee hee!", -120, 190, 24, "#ffd6e4"); }
                if (Hit(c, ScMud + 0.45) || Hit(c, ScArm - 0.35)) { Snd(BathSounds.GiggleF); Snd(BathSounds.SplashF); Splash(c.X + side * 40, 334, Ticklish(c.Key) ? 16 : 8); Ripple(c.X, 0.9, true); }
                HandTo(c, c.X + side * (hw * 0.98 + 8 + 9 * Math.Cos(ph * 1.2)), 318 + 11 * Math.Sin(ph * 1.2), side * 16, dt, 16); rub = true;
                c.Wobble = Math.Max(c.Wobble, 0.34); Look(c, smile: 1, hap: 0.95, close: 0.2, open: 0.55);
            }
            else
            {
                // and a boop on the nose; then the sponge goes
                c.ArmL = c.ArmR = 0;
                if (t < 5.82) { HandTo(c, c.X + hw + 52, ny - 34, 14, dt, 12); Look(c, smile: 0.5, wide: 0.5); }
                else if (t < 6.0) { HandTo(c, nx + 32, ny - 5, -10, dt, 34); Look(c, wide: 1, open: 0.35); }
                else if (t < 6.3) { HandTo(c, c.X + hw + 60, ny - 26, 12, dt, 11); Look(c, wide: 1, open: 0.45); }
                else { HandTo(c, c.X + 260, 560, 40, dt, 6); Look(c, smile: 1, hap: 0.9, open: 0.3); }
                if (Hit(c, 5.98)) { Snd(BathSounds.BoopF); Haptic?.Invoke("light"); FoamAt(c, nx, ny - 1, 7.5, false); c.Bounce = 0.45; Pop("Boop!", nx + 74, ny - 44, 28, "#fff0c4"); }
                if (Hit(c, 6.32)) { Snd(BathSounds.GiggleF); c.Bounce = 0.6; Sparkle(c.X, ny - 40, 8); }
            }
            if (!rub) return;
            if (c.Emit <= 0 && c.FoamN < (Many ? TubN > 4 ? 14 : 19 : 26)) { c.Emit = Many ? 0.165 : 0.115; c.FoamN++; Suds(c, c.Hx + (Rnd() - 0.5) * 62, c.Hy + (Rnd() - 0.5) * 40, (6.5 + Rnd() * 6.5) * SudK, false); }
            if (c.Beat <= 0) { c.Beat = 0.24; Snd(Rnd() < 0.45 ? BathSounds.SqueakF : BathSounds.ScrubF); if (Rnd() < 0.6) Ripple(c.X + (c.Hx - c.X) * 0.5, 0.45); }
            if (Rnd() < 0.12) Drip(c.Hx + (Rnd() - 0.5) * 60, c.Hy + 26);
        }

        // ---- the shampoo ----
        const double ShPour = 0.65, ShHands = 1.95, ShRub = 2.45, ShPull = 5.0, ShDone = 6.35;
        int Dome => Many ? 16 : 24; int Swirl => Many ? 10 : 15;
        void ShampooStep(Cr c, double dt, double nx, double top, double hw)
        {
            double t = c.Wt;
            if (t < ShHands)
            {
                // the bottle over its head, squeezed side to side
                double u = Seg(t, ShPour, ShHands - 0.1), x = nx + 34 * Math.Sin(u * Math.PI * 2.6 - 1.2);
                if (t < ShHands - 0.1) HandTo(c, x, top - 26, 8 * Math.Sin(t * 9), dt, 13); else HandTo(c, c.X + 260, 60, 60, dt, 8);
                bool pour = t > ShPour && t < ShHands - 0.15;
                c.Hs = pour ? 1 + 0.07 * Math.Sin(t * 26) : 1;
                Look(c, smile: 0.4, wide: pour ? 0.15 : 0.6, close: pour ? 0.6 : 0, open: 0.1);
                if (pour && c.Emit <= 0) { c.Emit = Many ? 0.2 : 0.125; Pour(c, c.Hx + (Rnd() - 0.5) * 8, c.Hy + 6, top + 6 + Rnd() * 14); }
                return;
            }
            double ph = t * 8.5;
            if (t < ShRub)
            {
                // the bottle's away, your two hands come up
                c.Hs = 1;
                if (c.Wp < ShHands) { c.Hx = c.X + 210; c.Hy = 500; c.Hr = -40; }
                Look(c, smile: 0.6, wide: 0.2);
            }
            if (t < ShPull)
            {
                // round and round, one hand up as the other's down; the head goes with them
                double q = Seg(t, ShHands, ShRub), r = 11 * q;
                HandTo(c, nx + 47 + r * Math.Cos(ph), top + 6 + 1.2 * r * Math.Sin(ph), -52 + 9 * Math.Sin(ph), dt, 15);
                LeftTo(c, nx - 47 - r * Math.Cos(ph + 2.6), top + 6 + 1.2 * r * Math.Sin(ph + 2.6), 52 + 9 * Math.Sin(ph), dt, 15);
                if (t >= ShRub)
                {
                    double u = Seg(t, ShRub, ShPull - 0.15);
                    Look(c, smile: 1, close: 1, hap: 0.1); c.Rock = Math.Sin(ph) * 5;
                    int want = (int)(u * Dome); while (c.FoamN < want) DomeSud(c, nx, top, hw, c.FoamN++);
                    foreach (var s in c.Spots) if (s.Kind == "head") s.Hp = Math.Min(s.Hp, 100 * (1 - u));
                    foreach (var g in _gel) if (g.Landed && g.Gone <= 0 && Rnd() < dt * 2.4) Lather(g);
                    if (c.Beat <= 0) { c.Beat = 0.27; Snd(Rnd() < 0.5 ? BathSounds.FizzF : BathSounds.ScrubF); }
                    if (Hit(c, ShRub + 0.25) || Hit(c, ShRub + 1.4)) Snd(BathSounds.HumF);
                }
                if (Hit(c, ShRub + 0.1)) Say(c, "Mmm, bubbles!", 132, 186, 28, "#ffc9e2");
            }
            else if (t < ShDone)
            {
                // the lather pulled up into a swirl: three pulls
                double u = Seg(t, ShPull, ShDone - 0.15), pull = u * 3 - Math.Floor(Math.Min(2.999, u * 3)), h = 66 * (Math.Min(2, Math.Floor(u * 3)) + Ease(Math.Min(1, pull * 1.4))) / 3, w = Lerp(44, 20, u);
                HandTo(c, nx + w + 8, top + 2 - h, -44, dt, 15); LeftTo(c, nx - w - 8, top + 2 - h, 44, dt, 15);
                Look(c, smile: 0.9, close: 0.35, wide: 0.1); c.Rock = 0;
                int want = Dome + (int)(u * Swirl + 0.5); while (c.FoamN < want) SwirlSud(c, nx, top, c.FoamN++ - Dome);
                if (Hit(c, ShPull + 0.05) || Hit(c, ShPull + 0.45) || Hit(c, ShPull + 0.85)) Snd(BathSounds.SqueakF);
            }
            else
            {
                HandTo(c, c.X + 250, 540, -10, dt, 6); LeftTo(c, c.X - 250, 540, 10, dt, 6);
                Look(c, smile: 1, hap: t < 6.6 ? 0 : 0.85, wide: t < 6.6 ? 0.9 : 0, open: t < 6.6 ? 0.4 : 0.25);
                if (Hit(c, ShDone)) { Snd(BathSounds.CleanF); c.Bounce = 0.6; Sparkle(nx, top - 60, 10); Say(c, "Ooh, fluffy!", 116, top - 6, 28, "#ffc9e2"); Haptic?.Invoke("light"); }
                c.ArmL = c.ArmR = t < 7.1 ? 156 : 0;   // (paws to its cheeks)
            }
        }
        // a blob from the bottle's spout onto its head
        void Pour(Cr c, double x, double y0, double y1)
        {
            int n = 0; foreach (var q in _gel) if (q.C == c) n++;
            var g = FreeGel(); if (g == null || n > 11) return;
            _gel.Add(new Gel { C = c, X = x, Y = y0, X0 = x, Y0 = y0, Y1 = y1, R = 8 + Rnd() * 4, DripL = 5 + Rnd() * 9, G = g });
            if (_squeezeN++ % 2 == 0) Snd(BathSounds.SquirtF);
        }
        // the lather's dome over its head, from the sides in and the bottom up
        void DomeSud(Cr c, double nx, double top, double hw, int i)
        {
            int n0 = Many ? 7 : 10, n1 = Many ? 5 : 8, row = i < n0 ? 0 : i < n0 + n1 ? 1 : 2, n = row == 0 ? n0 : row == 1 ? n1 : Many ? 4 : 6, j = row == 0 ? i : row == 1 ? i - n0 : i - n0 - n1;
            j = (j % 2 == 0) ? j / 2 : n - 1 - j / 2;
            double a = (j / (double)(n - 1) - 0.5) * (row == 0 ? 2.5 : row == 1 ? 1.9 : 1.2) + (Rnd() - 0.5) * 0.12, w = Math.Min(54, hw * 0.86);
            Suds(c, nx + Math.Sin(a) * w * (row == 2 ? 0.8 : 1), top + 24 - Math.Cos(a) * 25 - row * 11, (11.5 + Rnd() * 4 - row) * SudK, true);
        }
        // and the swirl on top: four or five rounds, each narrower, its tip bent over
        static readonly int[] SwirlFew = { 4, 3, 2, 1 }, SwirlFull = { 5, 4, 3, 2, 1 };
        void SwirlSud(Cr c, double nx, double top, int i)
        {
            var rows = Many ? SwirlFew : SwirlFull; int last = rows.Length - 1; double s = Many ? 1.25 : 1;
            int row = 0; while (row < last && i >= rows[row]) i -= rows[row++];
            int n = rows[row]; double w = 25 - row * 5.2 * s, u = n == 1 ? 0.75 : i / (double)(n - 1) * 2 - 1;
            FoamAt(c, nx + u * w + (row == last ? 2 : 0), top - 20 - row * 13.5 * s - u * 2.5, (13.2 - row * 1.7 * s) * (Many ? 1.2 : 1), true);
        }

        // ---- each frame: the camera, the glow, how it holds itself ---------------------------------------------------------
        void StepLook(double dt)
        {
            double to = !_near || Mode != "play" ? 1 : TubN == 1 && _seat[0] != null ? (_seat[0].Fin ? 1 : _seat[0].Wash >= 0 ? 1.27 : 1.17) : ZoomIn[TubN - 1];
            _z += (to - _z) * (1 - Math.Exp(-dt * 4)); if (Math.Abs(_z - 1) < 0.0005) _z = 1;
            bool choose = Choosing;
            _glow += ((choose ? 1 : 0) - _glow) * (1 - Math.Exp(-dt * 8));
            // (the others waiting dim while you choose; the ones being washed don't)
            foreach (var c in _all) { c.Bounce = Math.Max(0, c.Bounce - dt); float d = choose && c != _pick && Free(c) ? 0.8f : 1; if (c.Rig.Tint != d) { c.Rig.Tint += (d - c.Rig.Tint) * (float)(1 - Math.Exp(-dt * 7)); if (Math.Abs(c.Rig.Tint - d) < 0.01f) c.Rig.Tint = d; } }
        }
        // one in the tub: its face to what it feels, leaning into your hand, its arms, a bounce
        void WashPose(Cr c, double dt)
        {
            bool on = c.Wash >= 0; double k = 1 - Math.Exp(-dt * (on ? 9 : 6)), side = 0, press = 0;
            if (on)
            {
                for (int i = 0; i < 6; i++) c.F[i] = Lerp(c.F[i], c.Look[i], 1 - Math.Exp(-dt * 14));
                if (c.Wash == Scrub && c.Wt > ScDunk && c.Wt < ScArm) { side = Clamp((c.Hx - c.X) / (c.S * 0.3), -1, 1); press = 0.03 + 0.04 * Math.Abs(Math.Sin(c.Wt * 13)); }
                if (c.Wash == Shampoo && c.Wt > ShRub && c.Wt < ShPull) press = 0.03 + 0.03 * Math.Sin(c.Wt * 17);
            }
            else if (c.Spray) press = 0.03;
            if (c.Frz > 0 && !on && _wasCold) { Freeze(c, out double tilt, out double arm); double kf = 1 - Math.Exp(-dt * 16); c.B[CTilt] = Lerp(c.B[CTilt], tilt, kf); c.B[CLean] = Lerp(c.B[CLean], 0, k); c.B[CSq] = Lerp(c.B[CSq], 0.07 * c.Frz, k); c.B[CArmL] = Lerp(c.B[CArmL], arm, kf); c.B[CArmR] = Lerp(c.B[CArmR], arm, kf); if (c.H == null) c.Sx = c.Sy = 1; return; }
            if (c.H != null) return;   // (a jump's: StepHop)
            double rock = on && c.Wash == Shampoo ? c.Rock : 0;
            c.B[CTilt] = Lerp(c.B[CTilt], side * 7 + rock, k); c.B[CLean] = Lerp(c.B[CLean], side * 1.5 + rock * 0.2, k); c.B[CSq] = Lerp(c.B[CSq], press, k);
            c.B[CArmL] = Lerp(c.B[CArmL], on ? c.ArmL : 0, k); c.B[CArmR] = Lerp(c.B[CArmR], on ? c.ArmR : 0, k);
            double b = c.Bounce > 0 ? Math.Sin(c.Bounce * 21) * Math.Min(1, c.Bounce * 2.4) * 0.055 : 0;
            c.Sx = 1 + b; c.Sy = 1 - b;
        }

        // ---- drawing -----------------------------------------------------------------------------------------------------------
        Pc _glowPc; readonly Pc[] _spongeH = new Pc[MaxBath], _bottleH = new Pc[MaxBath], _handR = new Pc[MaxBath], _handL = new Pc[MaxBath];   // (a seat's own)
        readonly Pc[] _marks = new Pc[6];
        readonly ScreenPiece[] _btn = new ScreenPiece[2]; readonly int[] _btnFor = { -1, -1 };
        double _btnIn;
        void BuildWash()
        {
            _glowPc = NewPc("glow"); Use(_glowPc, "glow");
            for (int i = 0; i < MaxBath; i++)
            {
                _spongeH[i] = NewPc("wash sponge " + i); Use(_spongeH[i], "wash-sponge"); _bottleH[i] = NewPc("wash bottle " + i); Use(_bottleH[i], "wash-bottle");
                _handR[i] = NewPc("wash hand r" + i); Use(_handR[i], "wash-hand"); _handL[i] = NewPc("wash hand l" + i); Use(_handL[i], "wash-hand");
            }
            for (int i = 0; i < _marks.Length; i++) { _marks[i] = NewPc("tap mark " + i); Use(_marks[i], "tapmark"); }
            for (int i = 0; i < 2; i++) _btn[i] = Hp("wash button " + i);
        }
        // a soft still glow behind the one picked (2026-12-24, the user: "no need for the rotating lights")
        void PlaceGlow()
        {
            if (_glow < 0.01 || _glowC == null) return;
            Place(_glowPc, _glowC.X, _glowC.Y - 0.5 * _glowC.S, 0, 1, 1, _glow);
        }
        // your hands over each one being washed
        void PlaceHands()
        {
            for (int i = 0; i < MaxBath; i++)
            {
                var c = _seat[i]; if (c == null || c.Wash < 0) continue;
                if (c.Wash == Scrub) Place(_spongeH[i], c.Hx, c.Hy, c.Hr, 1, 1);
                else if (c.Wt < ShHands) Place(_bottleH[i], c.Hx, c.Hy, c.Hr, 2 - c.Hs, c.Hs);
                else { Place(_handL[i], c.Gx, c.Gy, c.Gr, -1, 1); Place(_handR[i], c.Hx, c.Hy, c.Hr, 1, 1); }
            }
        }
        // an arrow over each one to tap
        void PlaceMarks()
        {
            if (_endAt > 0 || Cold || Choosing) return;
            for (int i = 0; i < MaxBath; i++)
            {
                var c = _seat[i]; if (!Free(c) || !c.Shown) continue;
                // (one with a head of lather: over it)
                Place(_marks[i], c.X, c.Y - (c.Did[Shampoo] ? 1.2 : 0.9) * c.S - 5 - 9 * Math.Abs(Math.Sin(_now * 3.6 + i * 0.7)));
            }
        }
        void PlaceButtons(double dt)
        {
            if (!Choosing) { _btnIn = 0; return; }
            _btnIn = Math.Min(1, _btnIn + dt / 0.34);
            for (int i = 0; i < 2; i++)
            {
                bool done = _pick.Did[i]; int st = done ? 1 : 0;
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
            text = icon = null; if (_endAt > 0) return;
            Cr ready = null; int free = 0, busy = 0, all = 0, wet = 0;
            foreach (var c in _seat) { if (c == null) continue; all++; if (Free(c)) free++; if (c.Rinse) { ready = ready ?? c; wet++; } if (c.Wash >= 0) busy++; }
            var w = Choosing ? _pick : ready;
            int st = all == 0 ? -1 : Cold ? 0 : Choosing ? (_pick.Did[Scrub] ? 5 : _pick.Did[Shampoo] ? 6 : 4) : ready != null ? (wet > 1 ? 7 : 1) : free == 0 ? -1 : busy > 0 ? 3 : 2;
            if (st < 0) return;
            string key = w?.Key;
            if (st != _lineSt || _lineFor != key)
            {
                _lineSt = st; _lineFor = key; string name = w != null ? NameOf(key).ToUpperInvariant() : "";
                _lineText = st == 0 ? "Brrr! Tap the HOT tap to warm them up!" : st == 7 ? "Hold the SHOWER to rinse them all!" : st == 1 ? "Hold the SHOWER over " + name + " to rinse!" : st == 2 ? "Tap a SQUISHY in the tub!"
                    : st == 3 ? "Tap another SQUISHY to wash it too!" : st == 4 ? "SCRUB or SHAMPOO? You choose!" : st == 5 ? "Lovely! Now the SHAMPOO!" : "Lovely! Now a good SCRUB!";
                _lineIcon = st == 0 ? BathArt.Thermo : st == 1 || st == 7 ? BathArt.Icon["rinse"] : st == 5 ? BathArt.Icon["shampoo"] : st == 6 || st == 4 ? BathArt.Icon["sponge"] : BathArt.TubIcon;
            }
            text = _lineText; icon = _lineIcon;
        }

        // ---- for the tests (tools/unity/bath-test) and the videos: the one the HUD shows ------------------------------------
        public (bool picked, int wash, double t) TestWash { get { var c = Focus(); return (_pick != null, c?.Wash ?? -1, c?.Wt ?? 0); } }
        /// <summary>A stage point on the screen now (dp), the camera moved in or not.</summary>
        public (double x, double y) TestScreen(double x, double y) { var a = At(x, y); return (a.E, a.F); }
        /// <summary>Where to tap one that can be picked (stage px): -1 the first of them, else the one in that seat; null: none.</summary>
        public (double x, double y)? TestSeat(int i)
        {
            for (int k = 0; k < MaxBath; k++) if ((i < 0 || k == i) && Free(_seat[k])) return (_seat[k].X, _seat[k].Y - 0.55 * _seat[k].S);
            return null;
        }
        /// <summary>Everyone in the tub: seat, who, where, what's being done (-1 nothing), the meter, ready to rinse.</summary>
        public System.Collections.Generic.List<(int seat, string key, double x, int wash, double meter, bool rinse)> TestAll()
        {
            var o = new System.Collections.Generic.List<(int, string, double, int, double, bool)>();
            foreach (var c in _seat) if (c != null && c.InTub && c.H == null) o.Add((c.Seat, c.Key, c.X, c.Wash, MeterOf(c), c.Rinse));
            return o;
        }
        /// <summary>The dirt on it (stage px, 100 .. 0 left of it).</summary>
        public System.Collections.Generic.List<(string kind, double x, double y, double hp)> TestSpots()
        {
            var o = new System.Collections.Generic.List<(string, double, double, double)>(); var c = Focus();
            if (c != null) foreach (var s in c.Spots) o.Add((s.Kind, s.X, s.Y, s.Hp));
            return o;
        }
        public bool TestDone(int kind) { var c = Focus(); return c != null && c.Did[kind]; }
        public string TestKey => Focus()?.Key;
        /// <summary>The hot tap (screen dp).</summary>
        public (double x, double y) TestTap() => TestScreen(TapX, TapP[1]);
        public int TestSuds { get { var c = Focus(); return c != null ? FoamLeft(c) : 0; } }
        public int TestPieces => _foam.Count;
    }
}
