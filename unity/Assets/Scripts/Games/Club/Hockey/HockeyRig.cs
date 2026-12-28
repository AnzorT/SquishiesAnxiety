// Air Hockey's rival on its rig (2026-12-11, index.html rigFrame): one trip to the rig's realm a frame, after the rig's
// step (the host hands it to NativeRig.AfterStep, so the frame never waits for it), that
//   - reads where the rig drew its paws and head this frame (the rig's W points, in its 0-100 box): the holding paw is
//     steered onto the mallet's knob from them (the sketch's closed loop on the rig's own paw);
//   - writes the frame's channels into one JS object both copies of the rival share (rive-rig's ctl.ext(o): I.ext = o;
//     the same object every frame, its numbers set in place: nothing new in the realm or here);
//   - points both copies' gaze (I.ptr, one shared {x, y}) where the sketch does.
// The sketch drew Mittens twice: whole behind the table, and in front of it only her arms (the rest of a copy of her
// drawing hidden), so the paw on the mallet is over the table. Here the second copy is a second mount of the same rival
// (the same channels, the same clock, so the same pose) with everything but its arms hidden (StripArms: display none, as
// Bubble Scrub hides a rig's floor shadow), done again now and then for parts the rig adds later (tears).
// Pure C# (the rig's assembly only): tools/unity/club-hockey-test calls it the same way.
using System;
using System.Collections.Generic;
using SquishSquad.Creatures.Js;

namespace SquishSquad.Games.Club.Hockey
{
    public sealed class HockeyRig
    {
        /// <summary>The channels sent every frame (rigFrame's e), in this order.</summary>
        public static readonly string[] Ch = { "armL", "armR", "hLx", "hLy", "hRx", "hRy", "tilt", "lean", "htilt", "sq", "lift", "pitch", "bend", "hap", "smile", "frown", "teary", "earL", "earR", "wag", "open" };
        public const int ArmL = 0, ArmR = 1, HLx = 2, HLy = 3, HRx = 4, HRy = 5, Tilt = 6, Lean = 7, HTilt = 8, Sq = 9, Lift = 10, Pitch = 11, Bend = 12, Hap = 13,
            Smile = 14, Frown = 15, Teary = 16, EarL = 17, EarR = 18, Wag = 19, Open = 20;
        /// <summary>The channels to send (the play fills them).</summary>
        public readonly double[] Ext = new double[Ch.Length];
        /// <summary>The gaze (I.ptr: -1..1 each way).</summary>
        public double Gx, Gy = .8;
        /// <summary>The points read: pawL x, y, pawR x, y, head x, y (rig units; NaN: none yet).</summary>
        public readonly double[] W = { double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN };
        public bool HasW;
        /// <summary>The arms copy's other parts hidden (at least once).</summary>
        public bool Stripped;

        int _a = -1, _b = -1, _frames, _stripAt;
        V _ext, _ptr;
        JsObject _extO, _ptrO;
        readonly Action _call;
        static readonly string[] Pts = { "pawL", "pawR", "head" };

        public HockeyRig() { _call = Here; }

        /// <summary>The frame's trip (after the step): `a` the whole rival's rig id, `b` the arms copy's (-1: none).</summary>
        public void Frame(int a, int b)
        {
            if (a < 0) return;
            if (a != _a || b != _b) { _a = a; _b = b; HasW = false; Stripped = false; _stripAt = 0; }
            try { RigThread.Run(_call); } catch (Exception) { }
        }
        /// <summary>Strip the arms copy again soon (a mood that may add parts: tears, a wide mouth).</summary>
        public void Restrip() => _stripAt = Math.Min(_stripAt, _frames + 2);

        // (2026-12-28) the arm's extension, which the rigs show only in a few moves (rive-rig.js extOn: elsewhere a paw stays within 8 of
        // its shoulder, so it never got to the mallet): on while this game is up, the rigs' own rule again after it (Release)
        void Reach(int on) { var r = Rt.G("RiveRig"); if (!r.IsNullish) Rt.Invoke(r, "setArmExt", on); }
        /// <summary>The game is over: the rigs' own rule for the arms again (on the rig's thread, no step running).</summary>
        public void Release() { try { RigThread.Run(() => Reach(0)); } catch (Exception) { } }

        void Here()
        {
            if (_frames++ % 30 == 0) Reach(1);
            if (_extO == null)
            {
                _extO = Rt.NewObj(Ch.Length); foreach (var k in Ch) _extO.Put(k, 0.0);
                _ext = _extO.V;
                _ptrO = Rt.NewObj(2); _ptrO.Put("x", 0.0); _ptrO.Put("y", .8);
                _ptr = _ptrO.V;
            }
            for (int i = 0; i < Ch.Length; i++) { double v = Ext[i]; Rt.Set(_ext, Ch[i], double.IsNaN(v) || double.IsInfinity(v) ? 0 : v); }
            Rt.Set(_ptr, "x", Gx); Rt.Set(_ptr, "y", Gy);
            var ia = Hook(_a);
            if (!ia.IsNullish) Read(ia);
            if (_b >= 0)
            {
                var ib = Hook(_b);
                if (!ib.IsNullish && _frames >= _stripAt)
                {
                    if (StripArms(_b, ib)) { Stripped = true; _stripAt = _frames + 90; }
                    else _stripAt = _frames + 6;
                }
            }
        }

        // the rig's I, its ext and gaze ours (again if something else gave it its own)
        V Hook(int id)
        {
            var c = Rt.Invoke(Rt.G("__native"), "ctl", id); if (c.IsNullish) return default;
            var I = Rt.Get(c, "_I"); if (I.IsNullish) return default;
            if (!ReferenceEquals(Rt.Get(I, "ext").O, _extO)) Rt.Invoke(c, "ext", _ext);
            if (!ReferenceEquals(Rt.Get(I, "ptr").O, _ptrO)) Rt.Set(I, "ptr", _ptr);
            return I;
        }

        void Read(V I)
        {
            var w = Rt.Get(I, "W"); if (w.IsNullish) return;
            bool any = false;
            for (int i = 0; i < 3; i++)
            {
                var p = Rt.Get(w, Pts[i]);
                if (p.IsNullish) { W[2 * i] = W[2 * i + 1] = double.NaN; continue; }
                W[2 * i] = Rt.ToNum(Rt.GetIdx(p, 0)); W[2 * i + 1] = Rt.ToNum(Rt.GetIdx(p, 1));
                any |= !double.IsNaN(W[2 * i]);
            }
            HasW = any;
        }

        // ---- the arms copy (rigReady + stripTo) ----
        readonly HashSet<object> _arms = new HashSet<object>(), _keep = new HashSet<object>();
        static readonly V Display = "display", None = "none";
        bool StripArms(int id, V I)
        {
            _arms.Clear(); _keep.Clear();
            if (Rt.Truthy(Rt.Get(I, "generic")))
            {
                // (the generic rigs fetch their drawing: their parts come a frame or two after the mount)
                if (!Rt.Truthy(Rt.Get(I, "ready"))) return false;
                if (!(Rt.Get(I, "items").O is JsArray items)) return false;
                for (int i = 0; i < items.Count; i++)
                {
                    var q = items.At(i); if (q.IsNullish) continue;
                    var e = Rt.Get(q, "e"); if (e.IsNullish) continue;
                    var role = Rt.ToStr(Rt.Get(q, "role"));
                    if (role == "arm" || role == "hand") _arms.Add(e.O);
                }
                if (Rt.Get(I, "tubes").O is JsArray tubes) for (int i = 0; i < tubes.Count; i++) { var t = tubes.At(i); if (!t.IsNullish) _arms.Add(t.O); }
            }
            else
            {
                var pg = Rt.Get(I, "pg"); if (pg.IsNullish) return false;
                var l = Rt.Get(pg, "armL"); var r = Rt.Get(pg, "armR");
                if (l.IsNullish || r.IsNullish) return false;
                _arms.Add(l.O); _arms.Add(r.O);
            }
            if (_arms.Count == 0) return false;
            var host = Rt.Invoke(Rt.G("__native"), "host", id); if (host.IsNullish) return false;
            var svg = Dom.FirstSvg(host); if (svg.IsNullish) return false;
            foreach (var n in _arms)
            {
                _keep.Add(n);
                var p = Rt.Get(new JsHandle(n).V, "parentNode");
                for (int g = 0; g < 64 && !p.IsNullish && !ReferenceEquals(p.O, svg.O); g++) { _keep.Add(p.O); p = Rt.Get(p, "parentNode"); }
            }
            _keep.Add(svg.O);
            Strip(svg);
            return true;
        }
        void Strip(V o)
        {
            if (!(Rt.Get(o, "childNodes").O is JsArray kids)) return;
            for (int i = 0; i < kids.Count; i++)
            {
                var c = kids.At(i);
                if (!(c.O is JsObject) || Rt.ToNum(Rt.Get(c, "nodeType")) != 1) continue;
                // (its defs stay: the arms' gradients, clips and grain are there; the sketch's copy used the original's)
                if (IsDefs(c)) continue;
                if (!_keep.Contains(c.O)) Rt.Invoke(c, "setAttribute", Display, None);
                else if (!_arms.Contains(c.O)) Strip(c);
            }
        }

        const string NodeName = "nodeName";
        static bool IsDefs(V c) { var n = Rt.ToStr(Rt.Get(c, NodeName)); return string.Equals(n, "defs", StringComparison.OrdinalIgnoreCase) || string.Equals(n, "style", StringComparison.OrdinalIgnoreCase); }

        // (a JS object back as a value)
        readonly struct JsHandle { readonly object _o; public JsHandle(object o) { _o = o; } public V V => _o is JsObject j ? j.V : default; }
    }
}
