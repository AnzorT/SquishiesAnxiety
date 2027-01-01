// The coin vault's door (2026-12-27, the user: "you punch the door and then the door doesn't crack, it punches open to the side and
// then the entire gold drops down (slides) like it's raining money"). Opens: the thing on the stage never breaks (no dents,
// cracks, holes or shards: its layer is drawn once). It's the vault in the treasury's own wall (the user: "I want the already
// vault inside the gold room to be the one to open"): it stands where the room's picture has it (InRoom), never drops in, sways nor
// casts a shadow, and a punch shakes the room with it (RoomShake). A punch knocks the door in and off its latch for a moment, more as its HP
// goes, and spins its wheel; the last one swings it open about its hinge, past square, to the side. Behind it the vault is
// full of coins: they slide down and out over the ring, some thrown up to rain down all round, and heap up in front.
//   What stays in it (more than half full still) is in the room's picture: the rest slides out over it.
//   Pieces only (DrawSplit): the door, its thickness and its wheel are their own (chest-coins.js `door`), narrowed about the
//   hinge as they turn; the ring (`own`) is over the gold, so nothing is clipped; a coin is the Shop's picture, moved.
using System;
using System.Collections.Generic;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Screens
{
    public sealed partial class ChestEngine
    {
        /// <summary>The vault: its door swings open at the last hit, nothing breaks.</summary>
        public bool Opens;
        /// <summary>The coins heaped in front of it once they're out (Resources/Chests/gemcard/vault-spill, bake.cjs).</summary>
        const string SPILL = "Chests/gemcard/vault-spill";
        const double SPILL_W = 262, SPILL_H = SPILL_W * 57 / 140;

        const double OPEN_AT = 1.9;      // the door, open: radians (past square, to the side)
        const double COIN = 40, STEP_X = 25, STEP_Y = 17;   // a coin in the vault, how they're packed (chest units)
        const int ROWS_UP = 58;           // rows more than the hole shows, above it: they slide in as the rest go
        const double GOLD_FROM = 0.2;    // s after the last hit: the gold starts to slide

        sealed class Gold { public double X, Y, R, Vr, Fast; public int N = -1; }
        readonly List<Gold> _gold = new List<Gold>();
        double _door, _doorV, _punch, _punchV, _goldV, _spill, _openedAt;
        bool _open;
        int _goldAll;
        double[] _hole;                  // the ring's hole: its middle and radius

        /// <summary>Where the room's picture has the vault (tools/chest/vault-room.mjs VAULT, chest-coins.js vault()): the engine's
        /// ground (0, 0) in the picture's units (1000 x 460), and how many of them one chest unit is.</summary>
        const double ROOM_X = 500, ROOM_Y = 400, ROOM_K = 1.4;
        /// <summary>The stage put where the picture's vault is: `x`, `bottom` its left and its foot (dp), `k` its units' size.</summary>
        public void InRoom(double x, double bottom, double k)
        {
            Gx = x + ROOM_X * k; Gy = bottom - (460 - ROOM_Y) * k; S = ROOM_K * k; _layerKey = null;
        }
        /// <summary>How far the room can be shaken (dp): its picture's that much larger than the screen all round.</summary>
        public const float ROOM_M = 8;
        (double x, double y) _roomShake;
        /// <summary>This frame's shake, the room's and the vault's alike (before DrawSplit).</summary>
        public Affine RoomShake()
        {
            double a = Math.Min(ROOM_M, _shake);
            _roomShake = a > 0.3 ? (Rnd(-a, a), Rnd(-a, a) * 0.6) : (0, 0);
            return Affine.Translate(_roomShake.x, _roomShake.y);
        }

        void ShutDoor()
        {
            _door = _doorV = _punch = _punchV = _goldV = _spill = 0; _open = false; _gold.Clear(); _hole = null;
            foreach (var p in Ch.M.Parts) if (p.Own != null) _hole = p.Own;
            if (_hole == null) return;
            // full: rows from the hole's foot up past its top, as wide as the hole is there
            double r = _hole[2]; int row = 0;
            for (double y = r - 4; y > -r - ROWS_UP * STEP_Y; y -= STEP_Y, row++)
            {
                double w = y < -r * 0.3 ? r * 0.95 : Math.Sqrt(Math.Max(0, r * r - y * y));
                for (double x = -w + (row % 2) * STEP_X / 2; x <= w; x += STEP_X)
                    _gold.Add(new Gold { X = _hole[0] + x + Rnd(-3, 3), Y = _hole[1] + y + Rnd(-3, 3), R = Rnd(-0.6, 0.6), Vr = Rnd(-1.5, 1.5), Fast = Rnd(0.92, 1.12) });
            }
            _gold.Reverse();   // (drawn from the top down: each row over the one above it, as a heap)
            _goldAll = _gold.Count; _poured = false; Array.Clear(_inHole, 0, _inHole.Length);
        }

        // the pieces' numbers, the lowest free one each: hundreds of coins come out of the vault, a piece is used again for the next
        // as soon as its coin's gone (in the hole: a coin has one from when it's first seen)
        readonly bool[] _inHole = new bool[256], _out = new bool[256];
        bool _poured;
        static int Free(bool[] used) { int i = Array.IndexOf(used, false); if (i < 0) return used.Length - 1; used[i] = true; return i; }

        // a hit that isn't the last: the door knocked in, and it jumps on its latch, more the nearer it is to giving
        void PunchDoor(double d) { _punchV += 16; _doorV += 1.2 + 4.2 * d; }

        void OpenDoor()
        {
            var c = Ch; var m = c.M; Busy = true; On?.Invoke("koStart", new Dictionary<string, object>());
            _stop = 0.1; _shake = 18; _sflash = 0.55; _flash = 0; _open = true; _openedAt = Time; _doorV = 11; _punchV = 0; _punch = 0;
            foreach (var p in m.Parts) if (p.Spin) c.Av[p.Id] = 16;
            double cx = _hole[0], cy = _hole[1];
            { var p = Np("ring"); p.X = cx; p.Y = cy; p.R0 = 20; p.R1 = m.W * 0.8; p.C = GlowC ?? "#ffffff"; p.Life = 0.55; p.G = 0; p.Bounce = -1; Add(p); }
            if (m.M.Spark != null) for (int i = 0; i < 18; i++) Spark(cx, cy, 260, 560, 0.3, 0.55, 140, m.M.Spark);
            for (int i = 0; i < 4; i++) At(Time + GOLD_FROM + i * 1.5, () => Sfx(() => Audio.ChestSounds.Money(2.4)));
            // (the smash's own order from here: "ko", then "poured" once the last of the gold is out, then its reveal: ChestSmashView)
            At(Time + 0.35, () =>
            {
                if (Ch != c) return;
                Open = new object(); Busy = false;
                On?.Invoke("ko", new Dictionary<string, object> { ["tier"] = Tier });
            });
        }

        void DoorTick(double dt)
        {
            if (_hole == null) return;
            // the knock (in and back), and the door: a spring to where it should be, shut or open, that can't go through its ring
            _punchV += (-900 * _punch - 34 * _punchV) * dt; _punch += _punchV * dt;
            double to = _open ? OPEN_AT : 0;
            _doorV += ((_open ? -62 : -240) * (_door - to) - (_open ? 8.5 : 13) * _doorV) * dt; _door += _doorV * dt;
            if (_door < 0) { _door = 0; _doorV = Math.Abs(_doorV) * 0.25; }
            if (!_open || Time < _openedAt + GOLD_FROM) return;
            // the gold slides, faster and faster; a coin past the hole's lower edge is out over the ring
            _goldV = Math.Min(200, _goldV + 240 * dt);
            double r = _hole[2];
            for (int i = _gold.Count - 1; i >= 0; i--)
            {
                var g = _gold[i];
                g.Y += _goldV * g.Fast * dt; g.R += g.Vr * dt;
                double x = g.X - _hole[0], y = g.Y - _hole[1];
                if (y < 0 || x * x + y * y < (r - 5) * (r - 5)) continue;
                if (g.N >= 0) _inHole[g.N] = false;
                _gold.RemoveAt(i);
                Pour(g.X, g.Y, x / r);
            }
            double full = _goldAll > 0 ? 1 - (double)_gold.Count / _goldAll : 1;
            _spill += (Math.Max(0, (full - 0.08) / 0.92) - _spill) * Math.Min(1, dt * 6);   // (once the first are down)
            if (_gold.Count == 0 && !_poured) { _poured = true; On?.Invoke("poured", new Dictionary<string, object>()); }
        }

        // a coin out of the vault, `side` -1 to 1 from its middle: most run down over the ring, one in three is thrown up and
        // comes down all round
        void Pour(double x, double y, double side)
        {
            bool rain = Random() < 0.3;
            var (wx, wy) = Tw(x, y);
            var p = Np("loot"); p.K = "coin"; p.X = wx; p.Y = wy; p.S = COIN * Rnd(0.9, 1.1);
            if (rain) { p.Vx = side * 160 + Rnd(-260, 260); p.Vy = -Rnd(430, 640); p.Life = Rnd(1.6, 2.2); }
            else { p.Vx = side * 150 + Rnd(-110, 110); p.Vy = -Rnd(60, 210); p.Life = Rnd(0.9, 1.3); }
            // (what lands goes into the heaps, so there are never many more up at once than the hole lets out)
            Array.Clear(_out, 0, _out.Length); foreach (var q in Pt) if (q.Type == "loot") _out[q.N] = true;
            p.N = Free(_out);
            p.R = Rnd(-0.5, 0.5); p.Vr = Rnd(-7, 7); p.G = 1150; p.Bounce = 0.4; p.C = "#ffd84a";
            Add(p); p.Gz = Rnd(-10, 24);   // (deep on the stage in front)
            if (_shake < 1.5) _shake = 1.5;
        }

        /// <summary>The door's place now (chest units): narrowed about its hinge as it turns, a little taller as it comes nearer;
        /// `part`: the hinge's x, how far behind the door it is.</summary>
        Affine DoorAt(double[] part)
        {
            double c = Math.Cos(_door), s = Math.Sin(_door), k = 1 - 0.055 * _punch, cx = _hole[0], cy = _hole[1];
            if (Math.Abs(c) < 0.05) c = c < 0 ? -0.05 : 0.05;
            var m = Affine.Translate(part[0] - part[1] * s, cy) * Affine.ScaleBy(c, 1 + 0.07 * s) * Affine.Translate(-part[0], -cy);
            return Math.Abs(k - 1) < 1e-4 ? m : m * Affine.Translate(cx, cy) * Affine.ScaleBy(k, k) * Affine.Translate(-cx, -cy);
        }

        // the coins in the vault, while the door lets them be seen: those in its hole, smaller at its edge (under the ring, not
        // past it)
        void GoldPieces(List<ScreenPiece> list, Affine at)
        {
            if (_door < 0.02 || LootPics == null) return;
            double r = _hole[2];
            foreach (var g in _gold)
            {
                double x = g.X - _hole[0], y = g.Y - _hole[1], d = Math.Sqrt(x * x + y * y), z = Math.Min(COIN, (r + 14 - d) * 2);
                if (z < 3) continue;
                if (g.N < 0) g.N = Free(_inHole);
                float w = (float)z;
                list.Add(new ScreenPiece { Id = "jg" + g.N, Picture = LootPics[g.N % LootPics.Length], W = w, H = w, Margin = 0, Transform = at * Affine.Translate(g.X, g.Y) * Affine.Rotate(g.R * 180 / Math.PI) * Affine.Translate(-w / 2, -w / 2) });
            }
        }

        // the heaps in front, growing one after another as the coins land, till the stage is under them: where each stands, how big it
        // gets, from when to when in the pour (0-1) it grows; the back ones first
        static readonly (double x, double y, double k, double from, double to)[] HEAPS =
        {
            (0, 6, 1.12, 0, 0.5), (-128, 16, 0.86, 0.14, 0.62), (130, 18, 0.9, 0.2, 0.7), (-58, 34, 0.94, 0.4, 0.9), (66, 38, 0.98, 0.48, 1),
        };
        void SpillPiece(List<ScreenPiece> list, Affine at)
        {
            for (int i = 0; i < HEAPS.Length; i++)
            {
                var h = HEAPS[i]; double g = Clamp((_spill - h.from) / (h.to - h.from), 0, 1);
                if (g < 0.01) continue;
                double k = h.k * (0.45 + 0.55 * g);
                list.Add(new ScreenPiece { Id = "jspill" + i, Picture = SPILL, W = (float)SPILL_W, H = (float)SPILL_H, Margin = 0, Opacity = (float)Math.Min(1, g * 9),
                    Transform = at * Affine.Translate(_hole[0] + h.x, h.y + 6) * Affine.ScaleBy(i % 2 == 1 ? -k : k, k) * Affine.Translate(-SPILL_W / 2, -SPILL_H) });
            }
        }
    }
}
