// Bubble Scrub's water going cold (2026-12-24, the user: "make it that the meter of the hot water reduces a little bit
// faster, and i need to see a really clear animation that the characters are freezing and we need to heat up the water with
// a hint (with an arm that points towards it)"), a part of BathPlay. On a bath of three or more the water cools all the
// time, while they're washed too (then no further than just warm enough: a wash is never cut off). Cold (under 35):
//   everyone in the tub freezes: blue (RigSlot.Cold), ice on the head, paws up, shaking, teeth chattering, its breath
//   showing; ice on the water, snowflakes, frost in the screen's corners; BRRR!
//   an arm reaches in from under the screen and points at the hot tap; nothing else can be done till it's tapped (SCRUB
//   and SHAMPOO away, a tap on a squishy says so);
//   warm again: the ice drops off as water, steam, and they cheer.
// Every picture is drawn once (wash-art.mjs) and only moved (OPTIMIZATION.md); off when it's warm.
// No UnityEngine here.
using System;
using SquishSquad.Vector;

namespace SquishSquad.Games.Bath
{
    public sealed partial class BathPlay
    {
        double _frz, _brrAt, _breathAt, _flakeAt, _armX, _armY; bool _wasCold; int _brrN;

        // the shaking comes in fits, each one's its own
        double Shake(Cr c) => 0.62 + 0.38 * Math.Sin(_t * 2.6 + c.X * 0.05);

        void StepCold(double dt)
        {
            if (Mode == "play" && _tempK > 0 && _endAt <= 0)
            {
                double t = Math.Max(0, _temp - dt * 2.6 * _tempK);
                _temp = Washing() ? Math.Max(t, Math.Min(_temp, 37)) : t;
            }
            bool cold = Cold && _endAt <= 0;
            if (cold != _wasCold)
            {
                _wasCold = cold;
                if (cold)
                {
                    Big("BRRR!", 1.5, "#9fe0f8"); Snd(BathSounds.ShiverF); Haptic?.Invoke("light"); _brrAt = _t + 1.6; _breathAt = _flakeAt = 0;
                    foreach (var c in _seat) if (c != null && c.Mv != null) PlayMv(c, "idle");
                }
                else if (Mode == "play") Thaw();
            }
            _frz += ((cold ? 1 : 0) - _frz) * (1 - Math.Exp(-dt * (cold ? 3 : 7))); if (Math.Abs(_frz - (cold ? 1 : 0)) < 0.01) _frz = cold ? 1 : 0;
            foreach (var c in _all)
            {
                c.Frz = c.Seat >= 0 && c.InTub && c.Wet && c.H == null && !c.Fin ? _frz : 0;
                c.Rig.Cold = (float)(Math.Round(c.Frz * 25) / 25);   // (in steps: its colour set only when it changes)
            }
            if (!cold) return;
            if (_t > _brrAt)
            {
                _brrAt = _t + 1.9; Snd(BathSounds.ShiverF); var c = Frozen(_brrN++); if (c != null) Pop("Brrr!", c.X, c.Seat % 2 == 1 ? 196 : 166, 24, "#bfe9fa");
            }
            // their breath, one after the other
            if (_t > _breathAt)
            {
                _breathAt = _t + 0.42; var c = Frozen((int)(_t / 0.42));
                if (c != null) { Head(c, out var nx, out var ny, out _, out _); int d = c.Seat % 2 == 1 ? -1 : 1; for (int i = 0; i < 2; i++) AddPart(PSteam, nx + d * 30, ny + 16, d * (34 + i * 16), -12 - i * 8, 1.1, 8 + i * 3); }
            }
            if (_t > _flakeAt) { _flakeAt = _t + 0.16; AddPart(PFlake, 585 + (Rnd() - 0.5) * 2 * (Hw + 90), 70 + Rnd() * 60, (Rnd() - 0.5) * 20, 62 + Rnd() * 40, 2.6, 8 + Rnd() * 7); }
        }
        // the n-th of the ones freezing, round and round
        Cr Frozen(int n)
        {
            int all = 0; foreach (var c in _seat) if (c != null && c.Frz > 0) all++;
            if (all == 0) return null;
            n %= all; foreach (var c in _seat) if (c != null && c.Frz > 0 && n-- == 0) return c;
            return null;
        }
        // warm again: the ice runs off them, the water steams, they cheer
        void Thaw()
        {
            foreach (var p in _partPool) if (p.On && p.Kind == PFlake) p.Life = Math.Min(p.Life, p.T + 0.35);
            Pop("Ahhh, warm!", 585, 150, 32, "#ffd08a"); Haptic?.Invoke("success");
            foreach (var c in _seat)
            {
                if (c == null || c.Frz <= 0) continue;
                Face(c, smile: 0.9, hap: 0.7); c.Bounce = 0.6; Head(c, out var nx, out _, out var top, out var hw);
                for (int i = 0; i < 4; i++) AddPart(PDrop, nx + (i - 1.5) * hw * 0.5, top + 14, (i - 1.5) * 40, -40 - Rnd() * 60, 0.9, 4, true);
                for (int i = 0; i < 2; i++) AddPart(PSteam, c.X + (i * 2 - 1) * 34, 330, (Rnd() - 0.5) * 20, -46 - Rnd() * 24, 1.6, 15 + Rnd() * 6);
            }
        }

        // a freezing one's face and pose now: worried, wide eyes, the teeth chattering, the paws up at its cheeks, shaking
        void Freeze(Cr c, out double tilt, out double arm)
        {
            double z = c.Frz, sh = Shake(c), chat = Math.Sin(_t * 40 + c.X) > 0 ? 1 : 0;
            c.F[CFrown] = z; c.F[CSmile] = -0.8 * z; c.F[CHap] = 0; c.F[CClose] = 0.2 * z; c.F[CWide] = 0.35 * z; c.F[COpen] = z * (0.1 + 0.22 * chat * sh);
            tilt = Math.Sin(_t * 46 + c.X) * 2.6 * z * sh; arm = z * (140 + 9 * Math.Sin(_t * 52 + c.X));
        }

        // ---- drawing -------------------------------------------------------------------------------------------------------
        readonly Pc[] _ice = new Pc[MaxBath], _floe = new Pc[5], _frost = new Pc[4]; Pc _arm;
        void BuildCold()
        {
            for (int i = 0; i < _ice.Length; i++) { _ice[i] = NewPc("ice " + i); Use(_ice[i], "ice-cap"); }
            for (int i = 0; i < _floe.Length; i++) { _floe[i] = NewPc("floe " + i); Use(_floe[i], "ice-floe"); }
            for (int i = 0; i < _frost.Length; i++) { _frost[i] = NewPc("frost " + i); Use(_frost[i], "frost"); }
            _arm = NewPc("point arm"); Use(_arm, "point-arm");
        }
        // the ice on its head (under the lather: its icicles show below it)
        void PlaceIce(Cr c, double deg)
        {
            if (c.Frz < 0.02) return;
            Head(c, out var nx, out _, out var top, out var hw);
            double k = hw * 1.5 / 100 * (0.3 + 0.7 * BackOut(c.Frz));
            Place(_ice[c.Seat], nx, top + 10, deg, k, k, Math.Min(1, c.Frz * 2));
        }
        static readonly double[] FloeX = { -0.8, -0.38, 0.03, 0.44, 0.82 };
        void PlaceFloes()
        {
            if (_frz < 0.02) return;
            for (int i = 0; i < _floe.Length; i++)
            {
                double k = (0.72 + 0.14 * (i % 3)) * BackOut(_frz);
                Place(_floe[i], 585 + FloeX[i] * Wr, WL + 9 * (1 - FloeX[i] * FloeX[i]) + 2 * Math.Sin(_now * 1.9 + i * 2), 3 * Math.Sin(_now * 1.4 + i), k, k, Math.Min(1, _frz * 2));
            }
        }
        // the frost in the four corners of the screen itself (the camera moved in or not)
        void PlaceFrost()
        {
            if (_frz < 0.02) return;
            double g = 1.05 + 0.03 * Math.Sin(_now * 2);
            for (int i = 0; i < 4; i++)
            {
                var p = _frost[i]; bool rt = (i & 1) == 1, bt = i > 1; double sx = rt ? -g : g, sy = bt ? -g : g;
                p.P.Transform = Affine.Translate(rt ? _w : 0, bt ? _h : 0) * Affine.ScaleBy(sx, sy) * Affine.Translate(p.X0 * _k, p.Y0 * _k);
                p.P.Opacity = (float)(0.95 * _frz); _list.Add(p.P);
            }
        }
        // the arm from under the screen, its finger poking at the hot tap
        void PlaceArm()
        {
            if (_frz < 0.02) return;
            const double Deg = -33; double a = -Deg * Math.PI / 180, back = 8 + 15 * Math.Abs(Math.Sin(_t * 4.2)) + (1 - _frz) * 330;
            _armX = TapX + Math.Sin(a) * back; _armY = TapP[1] + 4 + Math.Cos(a) * back;
            Place(_arm, _armX, _armY, Deg, 1.15, 1.15);
        }
    }
}
