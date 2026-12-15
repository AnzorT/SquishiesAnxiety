// Bubble Scrub's reads of a squishy's own points (2026-12-08): where its eyes, nose, ears, head and paws are drawn this
// frame (the rig's W points, rive-rig.js: worked out again every frame, with the move's tilt, squash and turn, in its
// 0-100 box), so the dirt, the suds and the shampoo ride its face through every wiggle and shake (the prototype read
// its drawn eyes' boxes). One trip to the rig's realm per read, its arguments in fields and its call cached (no garbage:
// OPTIMIZATION.md "few trips to the rig's realm"); the game asks for them after the rig's step (NativeRig.AfterStep), so
// it never waits for one. Pure C# (the rig's assembly only): tools/unity/bath-test reads them the same way.
using System;
using SquishSquad.Creatures.Js;

namespace SquishSquad.Games.Bath
{
    public static class BathRigPoints
    {
        /// <summary>The points read, in this order, x and y each (NaN: the rig has none).</summary>
        public static readonly string[] Names = { "eyeL", "eyeR", "nose", "earL", "earR", "head", "pawL", "pawR", "mouth" };
        public const int EyeL = 0, EyeR = 1, Nose = 2, EarL = 3, EarR = 4, Head = 5, PawL = 6, PawR = 7, Mouth = 8, Count = 9;

        static int _id; static double[] _into; static bool _ok;
        static readonly Action ReadCall = ReadHere;
        static readonly Action RestCall = RestHere;
        static readonly Action ShadowCall = ShadowHere;

        /// <summary>Reads the creature `id`'s points into `into` (Count x 2 numbers): false when it has none yet.</summary>
        public static bool Read(int id, double[] into)
        {
            if (into == null || into.Length < Count * 2 || id < 0) return false;
            _id = id; _into = into; _ok = false;
            try { RigThread.Run(ReadCall); } catch (Exception) { _ok = false; }
            _into = null;
            return _ok;
        }

        /// <summary>Its body's box at rest [x, y, w, h] in its 0-100 box (native-host.js restBox), into `into`: false
        /// until it's drawn.</summary>
        public static bool Rest(int id, double[] into)
        {
            if (into == null || into.Length < 4 || id < 0) return false;
            _id = id; _into = into; _ok = false;
            try { RigThread.Run(RestCall); } catch (Exception) { _ok = false; }
            _into = null;
            return _ok;
        }

        /// <summary>Its floor shadow off (the sketch: .cr ellipse[fill="#6a1b9a"] { display: none }: in the tub it would
        /// lie on the water, on the mat under the mat's own): the rig sets its place and opacity each frame, never its
        /// display, so once is enough. False until it's mounted.</summary>
        public static bool HideShadow(int id)
        {
            if (id < 0) return false;
            _id = id; _ok = false;
            try { RigThread.Run(ShadowCall); } catch (Exception) { _ok = false; }
            return _ok;
        }

        static void ShadowHere()
        {
            var c = Rt.Invoke(Rt.G("__native"), "ctl", _id); if (c.IsNullish) return;
            var I = Rt.Get(c, "_I"); if (I.IsNullish) return;
            var sh = Rt.Get(I, "shadow"); if (sh.IsNullish) return;
            Rt.Invoke(sh, "setAttribute", "display", "none");
            _ok = true;
        }

        static void ReadHere()
        {
            var c = Rt.Invoke(Rt.G("__native"), "ctl", _id); if (c.IsNullish) return;
            var I = Rt.Get(c, "_I"); if (I.IsNullish) return;
            var W = Rt.Get(I, "W"); if (W.IsNullish) return;
            int got = 0;
            for (int i = 0; i < Count; i++)
            {
                var p = Rt.Get(W, Names[i]);
                if (p.IsNullish) { _into[2 * i] = double.NaN; _into[2 * i + 1] = double.NaN; continue; }
                double x = Rt.ToNum(Rt.GetIdx(p, 0)), y = Rt.ToNum(Rt.GetIdx(p, 1));
                _into[2 * i] = x; _into[2 * i + 1] = y;
                if (!double.IsNaN(x) && !double.IsNaN(y)) got++;
            }
            _ok = got > 0;
        }

        static void RestHere()
        {
            var b = Rt.Invoke(Rt.G("__native"), "restBox", _id).O as JsArray;
            if (b == null || b.Count < 4) return;
            for (int i = 0; i < 4; i++) _into[i] = Rt.ToNum(b.At(i));
            _ok = _into[2] > 1 && _into[3] > 1;
        }
    }
}
