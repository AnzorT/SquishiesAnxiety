// Dance Machine's picking pages (2026-12-11, the owner): SOLO, a spinning wheel of the squad on the left (who dances) and
// EASY / MEDIUM / HARD on the right; 1 VS 1, the squad's wheel on the left (you) and the ladder's on the right (the rival:
// Air Hockey's five, each harder than the one before). A wheel is a column of rows, the picked one in the middle in a gold
// ring, the others smaller and fainter going away from it; drag it (it flings and settles on a row), or tap a row to bring
// it round. The squad's wheel goes round and round; a short list (the ladder) stops at its ends. Whoever is picked dances on
// the mats behind (the rig swapped when the wheel settles, not while it spins) and leaves the crowd.
using System;
using System.Collections.Generic;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Club.Machine
{
    public sealed partial class MachineFlowView
    {
        sealed class Wheel
        {
            public List<string> Keys; public string[] Sub, SubCol;
            public bool Loop;
            public double Pos, Vel, Target = double.NaN;
            public int Finger = int.MinValue; public double DownY, LastY, LastT, Moved;
            public int Settled = -1, WantedAt = int.MinValue;
            public Action<int> OnPick;
            /// <summary>Its column (dp): the middle's x, the middle row's y, the rows' spacing, its top and bottom.</summary>
            public double Cx, Cy, RowH, Top, Bot;
            public readonly Dictionary<string, Pa> Tiles = new Dictionary<string, Pa>();
            public readonly Dictionary<string, ScreenPiece> Stills = new Dictionary<string, ScreenPiece>();
            public readonly float[][] Clips = { new float[5], new float[5], new float[5], new float[5], new float[5], new float[5], new float[5] };
            public int N => Keys.Count;
            public int Index(double p) { int n = N, i = (int)Math.Round(p); return Loop ? ((i % n) + n) % n : Math.Max(0, Math.Min(n - 1, i)); }
            public int Picked => Index(Pos);
        }
        Wheel _wYou, _wRival;
        Pa _ring, _hSolo, _hVs, _lblYou, _lblRival, _lblDancer, _cPlay, _cDance, _vsRung, _vsWin;
        readonly Pa[] _diff = new Pa[3], _diffOn = new Pa[3];
        readonly Btn[] _bDiff = { new Btn { Grow = 2 }, new Btn { Grow = 2 }, new Btn { Grow = 2 } };
        readonly Btn _bPlay = new Btn { Grow = 2 }, _bDance = new Btn { Grow = 2 };
        int _vsFor = -1;

        void BuildWheels(int dancer)
        {
            _wYou = new Wheel { Keys = _squad, Loop = _squad.Count >= 5, Pos = dancer, Settled = dancer };
            _wYou.OnPick = i => { SetDancer(i); Layout(false); };
            _wRival = new Wheel { Keys = new List<string>(MachineRivals.Keys), Loop = false, Pos = 0, Settled = 0 };
            _wRival.Sub = new string[MachineRivals.Count]; _wRival.SubCol = MachineRivals.RarityCol;
            for (int i = 0; i < MachineRivals.Count; i++) _wRival.Sub[i] = MachineRivals.Rarity[i] + "  ·  LEVEL " + (i + 1);
            _wRival.OnPick = i => { SetTier(i); Layout(false); };
            SetTier(0);
        }

        void BuildPick()
        {
            double k = _Kh;
            _ring ??= Pc("ring", MachineArt.TileRing(k), 0);
            _hSolo ??= Pc("h solo", H1("SOLO PLAY", 34));
            _hVs ??= Pc("h vs", H1("1 VS 1", 38));
            _lblDancer ??= Pc("lbl dancer", MachineArt.Label("DANCER", "#ffd23f", k));
            _lblYou ??= Pc("lbl you", MachineArt.Label("YOU", "#3ff0ff", k));
            _lblRival ??= Pc("lbl rival", MachineArt.Label("RIVAL", "#ff8fd6", k));
            _cPlay ??= Pc("c play", MachineArt.BigButton("PLAY", "green", "play", k));
            _cDance ??= Pc("c dance", MachineArt.BigButton("DANCE!", "green", "play", k));
            for (int c = 0; c < 3; c++) { _diff[c] ??= Pc("diff " + c, MachineArt.DiffButton(c, false, k)); _diffOn[c] ??= Pc("diff on " + c, MachineArt.DiffButton(c, true, k)); int cc = c; _bDiff[c].Do = () => _chart = cc; }
            _bPlay.Do = () => StartSong(false); _bDance.Do = () => StartSong(true);
            _bBack.Do = () => Go(Page.Title);
            // the wheels' columns: yours on the left, the rival's on the right, under their labels
            double top = Ty(40), bot = By(386), rh = 68 * _Kh;
            foreach (var w in new[] { _wYou, _wRival })
            {
                w.Top = top; w.Bot = bot; w.Cy = (top + bot) / 2; w.RowH = rh;
                w.Cx = w == _wYou ? Lx(142) : Rx(710);
            }
        }

        // ---- the wheels' fingers ----------------------------------------------------------------------------------------------
        /// <summary>The wheels on this page (no list made a frame): yours, and the rival's on 1 VS 1.</summary>
        int WheelN => Now == Page.Versus ? 2 : 1;
        Wheel WheelAt(int i) => i == 0 ? _wYou : _wRival;
        bool InWheel(Wheel w, double x, double y) => Math.Abs(x - w.Cx) <= (MachineArt.TileW / 2 + 12) * _Kh && y >= w.Top && y <= w.Bot;
        void WheelDown(int finger, float x, float y)
        {
            for (int wi = 0; wi < WheelN; wi++)
                if (WheelAt(wi) is var w && w.Finger == int.MinValue && InWheel(w, x, y)) { w.Finger = finger; w.DownY = w.LastY = y; w.LastT = _t; w.Moved = 0; w.Vel = 0; w.Target = double.NaN; return; }
        }
        void WheelMove(int finger, float x, float y)
        {
            if (Now != Page.Solo && Now != Page.Versus) return;
            for (int wi = 0; wi < WheelN; wi++)
            {
                var w = WheelAt(wi);
                if (w.Finger != finger) continue;
                double dy = y - w.LastY, dt = Math.Max(1, _t - w.LastT);
                w.Pos -= dy / w.RowH;
                if (!w.Loop) w.Pos = Math.Max(-0.4, Math.Min(w.N - 0.6, w.Pos));
                // (its speed: rows a second, smoothed over the last moves)
                w.Vel = w.Vel * 0.5 + (-dy / w.RowH / (dt / 1000)) * 0.5;
                w.Moved += Math.Abs(dy); w.LastY = y; w.LastT = _t;
            }
        }
        void WheelUp(int finger, float x, float y)
        {
            if (_wYou == null) return;
            for (int wi = 0; wi < 2; wi++)
            {
                var w = WheelAt(wi);
                if (w.Finger != finger) continue;
                w.Finger = int.MinValue;
                if (Now != Page.Solo && Now != Page.Versus) continue;
                if (w.Moved < 8 * _Kh)
                {
                    // a tap: that row brought round to the middle
                    int off = (int)Math.Round((y - w.Cy) / (w.RowH * 0.9));
                    w.Vel = 0; w.Target = Math.Round(w.Pos) + off;
                    if (!w.Loop) w.Target = Math.Max(0, Math.Min(w.N - 1, w.Target));
                }
                else if (_t - w.LastT > 90) w.Vel = 0;   // (held still before letting go: no fling)
            }
        }
        /// <summary>Each frame: a flung wheel slows, then settles on its nearest row (or the tapped one), then its pick is made.</summary>
        void WheelsStep(double dt)
        {
            for (int wi = 0; wi < WheelN; wi++)
            {
                var w = WheelAt(wi);
                if (w.Finger != int.MinValue) continue;
                if (double.IsNaN(w.Target))
                {
                    if (Math.Abs(w.Vel) > 1.5)
                    {
                        w.Pos += w.Vel * dt; w.Vel *= Math.Exp(-dt * 3.2);
                        if (!w.Loop && (w.Pos < 0 || w.Pos > w.N - 1)) { w.Pos = Math.Max(0, Math.Min(w.N - 1, w.Pos)); w.Vel = 0; }
                        continue;
                    }
                    w.Vel = 0; w.Target = Math.Round(w.Pos);
                    if (!w.Loop) w.Target = Math.Max(0, Math.Min(w.N - 1, w.Target));
                }
                double d = w.Target - w.Pos;
                w.Pos += d * (1 - Math.Exp(-dt * 14));
                if (Math.Abs(d) < 0.003)
                {
                    w.Pos = w.Target; w.Target = double.NaN;
                    if (w.Loop) { int n = w.N; w.Pos = ((w.Pos % n) + n) % n; }
                    int i = w.Picked;
                    if (i != w.Settled) { w.Settled = i; w.OnPick?.Invoke(i); }
                }
            }
        }

        // ---- the pieces -----------------------------------------------------------------------------------------------------------
        void PickPieces()
        {
            bool vs = Now == Page.Versus;
            WheelPieces(_wYou, 0);
            Add(vs ? _lblYou : _lblDancer, Hud(_wYou.Cx - (vs ? _lblYou : _lblDancer).A.Bw / 2, Ty(12)));
            if (vs)
            {
                WheelPieces(_wRival, 1);
                Add(_lblRival, Hud(_wRival.Cx - _lblRival.A.Bw / 2, Ty(12)));
                Centred(_hVs, 8);
                // the rival's rung and what a win pays (made again when the rung changes)
                if (_vsFor != _tier)
                {
                    _vsFor = _tier;
                    _vsRung = Pc("vs rung " + _tier, MachineArt.Fact(_rivalUp + "  ·  " + MachineRivals.Rarity[_tier] + "  ·  LEVEL " + (_tier + 1) + " OF " + MachineRivals.Count, MachineRivals.RarityCol[_tier], 16, _Kh));
                    _vsWin = Pc("vs win " + _tier, MachineArt.Fact("WIN: +" + MachineRewards.WinCoins[_tier] + " COINS  +" + MachineRewards.WinXp[_tier] + " XP", "#ffd23f", 15, _Kh));
                }
                Centred(_vsRung, 64);
                Centred(_vsWin, 90);
                CardBtn(_bDance, _cDance, 426, 124);
            }
            else
            {
                Centred(_hSolo, 8);
                // the difficulties, one under another on the right, the picked one ringed; PLAY under them
                double cx = Rx(710);
                for (int c = 0; c < 3; c++) BtnAt(_bDiff[c], c == _chart ? _diffOn[c] : _diff[c], cx - _diff[c].A.Bw / 2, Ty(48 + c * 68));
                BtnAt(_bPlay, _cPlay, cx - _cPlay.A.Bw / 2, Ty(262));
            }
            BackOrb();
        }

        /// <summary>A wheel's rows: each a card (the face, the name), smaller and fainter away from the middle; the gold ring round
        /// the middle one.</summary>
        void WheelPieces(Wheel w, int slot)
        {
            int c0 = (int)Math.Floor(w.Pos) - 3, used = 0;
            bool made = false;   // (one new card's markup a frame: a fast spin never one long frame)
            double k = _Kh;
            for (int r = c0; r <= c0 + 7; r++)
            {
                double off = r - w.Pos;
                if (Math.Abs(off) > 2.6) continue;
                if (!w.Loop && (r < 0 || r >= w.N)) continue;
                int i = w.Index(r); string key = w.Keys[i];
                double a = Math.Abs(off), s = 1 - 0.14 * a, op = Math.Max(0, 1 - 0.32 * a);
                double cy = w.Cy + Math.Sign(off) * (a * w.RowH - 0.05 * a * a * w.RowH);
                if (cy < w.Top - 10 * k || cy > w.Bot + 10 * k) continue;
                if (!w.Tiles.TryGetValue(key, out var tile))
                {
                    if (made) continue;
                    made = true;
                    tile = Pc("tile " + slot + " " + key, MachineArt.Tile(Up(NameOf(key)), w.Sub != null ? w.Sub[i] : null, w.SubCol != null ? w.SubCol[i] : "#fff", k));
                    w.Tiles[key] = tile;
                }
                double tw = MachineArt.TileW * k, th = MachineArt.TileH * k;
                var m = About(w.Cx, cy, s, s) * Hud(w.Cx - tw / 2, cy - th / 2);
                Add(tile, m, op);
                // the face in the card's circle (cut round)
                double fx = w.Cx + (32 - MachineArt.TileW / 2) * k * s, fr = 22 * k * s;
                StillIn(w, slot, key, fx, cy, fr, op, w.Clips[used++ % w.Clips.Length]);
            }
            // (the faces up to three rows round, decoded ahead: asked when the wheel reaches a new row)
            int at = (int)Math.Round(w.Pos);
            if (at != w.WantedAt)
            {
                w.WantedAt = at;
                for (int r = -3; r <= 3; r++) { if (!w.Loop && (at + r < 0 || at + r >= w.N)) continue; Want?.Invoke(StillPath(w.Keys[w.Index(at + r)])); }
            }
            Add(_ring, Hud(w.Cx - MachineArt.TileW / 2 * k, w.Cy - MachineArt.TileH / 2 * k));
        }

        /// <summary>A squishy's still shown in a circle (centre cx, cy; radius r, dp): its top part, the head and the shoulders.</summary>
        void StillIn(Wheel w, int slot, string key, double cx, double cy, double r, double op, float[] clip)
        {
            if (!w.Stills.TryGetValue(key, out var p))
            {
                var (sw, sh) = StillSize != null ? StillSize(key) : (300, 330);
                p = new ScreenPiece { Id = "dm still " + slot + " " + key, Picture = StillPath(key), W = sw, H = sh, Margin = 0 };
                w.Stills[key] = p;
            }
            double sc = 2.3 * r / p.W;
            clip[0] = (float)(cx - r); clip[1] = (float)(cy - r); clip[2] = (float)(2 * r); clip[3] = (float)(2 * r); clip[4] = (float)r;
            // (no Ready check: a still is ScreenHost's own, decoded ahead; it shows once it's in)
            if (op <= 0.004) return;
            p.Transform = Affine.Translate(cx - p.W * sc / 2, cy - r * 1.02) * Affine.ScaleBy(sc, sc); p.Opacity = (float)Math.Min(1, op); p.Clip = clip;
            _list.Add(p);
        }

        readonly Dictionary<string, string> _stillPath = new Dictionary<string, string>();
        string StillPath(string key) { if (!_stillPath.TryGetValue(key, out var p)) _stillPath[key] = p = StillOf(key); return p; }

        // ---- the tug of war's faces ---------------------------------------------------------------------------------------------
        readonly Pa[] _faceRing = new Pa[2], _faceRim = new Pa[2];
        readonly float[][] _faceClip = { new float[5], new float[5] };
        void FaceAt(int slot, string key, double cx, double cy, string col)
        {
            _faceRing[slot] ??= Pc("face ring " + slot, MachineArt.FaceRing(col, _Kh), 0);
            _faceRim[slot] ??= Pc("face rim " + slot, MachineArt.FaceRim(col, _Kh), 0);
            Add(_faceRing[slot], Hud(cx, cy));
            StillIn(slot == 0 ? _wYou : _wRival, slot, key, cx, cy, 21 * _Kh, 1, _faceClip[slot]);
            Add(_faceRim[slot], Hud(cx, cy));
        }
    }
}
