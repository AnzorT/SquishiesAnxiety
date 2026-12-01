// The compiled rig's host side (Unity-free: Creatures/NativeRig.cs uses it in the app, tools/unity/rig-test off it):
// runs the compiled scripts once in the page's order (Gen/Scripts.cs), the browser stand-in installed after
// live-host.js with the creature art it fetches, then drives creatures through live-host.js's __live (mount, play,
// ext, frame, svg...), as Creatures/LiveRig.cs drove the JS engine. One clock for every creature. Every call runs on
// the rig thread (RigThread: the compiled functions' frames need a bigger stack than Unity's main thread has).
using System;
using System.Collections.Generic;

namespace SquishSquad.Creatures.Js
{
    public static class RigHost
    {
        static bool _booted, _failed;
        static V _live;
        /// <summary>Script errors at boot (the app goes on without a script that throws, as the page does).</summary>
        public static readonly List<string> BootErrors = new List<string>();

        /// <summary>Runs the scripts (once). readFile: the files the rig fetch()es (a creature's art), null when missing.</summary>
        public static bool Boot(Func<string, string> readFile) => RigThread.Run(() => BootHere(readFile));
        static bool BootHere(Func<string, string> readFile)
        {
            if (_booted) return true;
            if (_failed) return false;
            try
            {
                foreach (var (name, run) in Gen.Scripts.All)
                {
                    bool core = name == "dom-shim.js" || name == "live-host.js" || name == "virtual-clock.js" || name == "native-host.js";
                    try { run(); }
                    catch (Exception e)
                    {
                        if (core) throw;
                        BootErrors.Add(name + ": " + e.Message);
                    }
                    Rt.RunMicrotasks();
                    if (name == "live-host.js")
                    {
                        _live = Rt.G("__live");
                        var rf = Rt.Fn((s, n, a, b, c, d, r) => { string t = null; try { t = readFile?.Invoke(Rt.ToStr(a)); } catch (Exception) { } return t; }, 1, "readFile", false);
                        Rt.Invoke(_live, "install", rf);
                    }
                }
                _booted = true;
                // the creatures' border looks as known now (RigLooks: config/roster's, or the last one read)
                RigLooks.Push();
                return true;
            }
            catch (Exception e)
            {
                BootErrors.Add("boot: " + e);
                _failed = true;
                return false;
            }
        }
        public static bool Booted => _booted;

        /// <summary>House/HouseDraw.cs's Eval on the compiled realm (the house's drawing scripts and
        /// tools/unity/house/draw-host.js are in it, after the rig's): the calls it makes, `__house.f(args)` or
        /// `String(__house.f(args))`, args JSON literals (strings, numbers, null). Its value as a string (JS String()),
        /// null on an error or an expression of another shape. (The realm's one clock is NativeRig's.)</summary>
        /// <summary>A house call that threw (the call, the error): Unity logs it.</summary>
        public static Action<string, Exception> HouseError;

        public static string HouseEval(string js) => RigThread.Run(() => HouseEvalHere(js));
        static string HouseEvalHere(string js)
        {
            if (!_booted || js == null) return null;
            string e = js.Trim();
            if (e.StartsWith("String(") && e.EndsWith(")")) e = e.Substring(7, e.Length - 8).Trim();
            const string pre = "__house.";
            if (!e.StartsWith(pre) || !e.EndsWith(")")) return null;
            int open = e.IndexOf('(');
            if (open < 0) return null;
            string name = e.Substring(pre.Length, open - pre.Length), args = e.Substring(open + 1, e.Length - open - 2);
            foreach (var ch in name) if (!char.IsLetterOrDigit(ch) && ch != '_') return null;
            try
            {
                var host = Rt.G("__house");
                if (host.IsNullish) return null;
                var list = Rt.Invoke(Rt.G("JSON"), "parse", "[" + args + "]");
                var r = Rt.InvokeSpread(host, name, list);
                Rt.RunMicrotasks();
                return Rt.ToStr(r);
            }
            catch (Exception ex) { HouseError?.Invoke(name, ex); return null; }
        }

        public static V Live => _live;
        public static int Mount(string key) => RigThread.Run(() => { var id = Rt.Invoke(_live, "mount", key); Rt.RunMicrotasks(); return (int)Rt.ToNum(id); });
        public static void Play(int id, string move) => RigThread.Run(() => { Rt.Invoke(_live, "play", id, move); Rt.RunMicrotasks(); });
        /// <summary>The one clock: `ms` on (timers due fire in order, then the frame's callbacks), then the promise jobs.</summary>
        public static void Frame(double ms) => RigThread.Run(() => { JsStrBuf.ResetCat(); Rt.Invoke(_live, "frame", ms); Rt.RunMicrotasks(); });
        public static double Now => RigThread.Run(() => Rt.ToNum(Rt.Invoke(_live, "now")));
        /// <summary>The creature's &lt;svg&gt; element on the stand-in (RigTree reads it), or null.</summary>
        public static V SvgElement(int id) => RigThread.Run(() =>
        {
            var el = Rt.Invoke(Rt.G("__native"), "host", id);
            return el.IsNullish ? V.Null : Dom.FirstSvg(el);
        });

        /// <summary>The creature's &lt;svg&gt; markup now, as live-host.js's svg(id) gives it (the fabric tile as
        /// href="grain", one line), written natively (run.mjs checks it against the JS).</summary>
        public static string Svg(int id) => RigThread.Run(() => SvgHere(id));
        static string SvgHere(int id)
        {
            var el = Rt.Invoke(Rt.G("__native"), "host", id);
            if (el.IsNullish) return null;
            var svg = Dom.FirstSvg(el);
            if (svg.IsNullish) return null;
            var s = Dom.Serialize(svg);
            if (s.IndexOf("shim-canvas:", StringComparison.Ordinal) >= 0) s = Canvas.Replace(s, "href=\"grain\"");
            return s.Replace('\n', ' ');
        }
        static readonly System.Text.RegularExpressions.Regex Canvas = new System.Text.RegularExpressions.Regex("href=\"shim-canvas:[^\"]*\"");
        public static void Unmount(int id) => RigThread.Run(() => { Rt.Invoke(_live, "unmount", id); Rt.RunMicrotasks(); });
        /// <summary>The creature skips its ticks (its view hidden) or ticks again (live-host.js hold).</summary>
        public static void Hold(int id, bool on) => RigThread.Run(() => { Rt.Invoke(_live, "hold", id, on); });
        /// <summary>app/perf.js's frame-rate guard off (live-host.js unguard: Unity holds rigs itself).</summary>
        public static void Unguard() => RigThread.Run(() => { Rt.Invoke(_live, "unguard"); });
        public static void Yaw(int id, double deg) => RigThread.Run(() => { Rt.Invoke(_live, "yaw", id, deg); });
        public static void Fidgets(int id, bool on) => RigThread.Run(() => { Rt.Invoke(_live, "fidgets", id, on); });
        public static bool InFidget(int id) => RigThread.Run(() => Rt.Truthy(Rt.Invoke(_live, "fidg", id)));
        /// <summary>The walk's / card's ext channels for this frame (the last ones zeroed first).</summary>
        public static void Ext(int id, IDictionary<string, double> e) => RigThread.Run(() =>
        {
            var o = Rt.NewObj(e.Count);
            foreach (var kv in e) o.Put(kv.Key, double.IsNaN(kv.Value) || double.IsInfinity(kv.Value) ? 0 : kv.Value);
            Rt.Invoke(Rt.G("__native"), "ext", id, o.V);
        });
        public static string[] Events(int id) => RigThread.Run(() =>
        {
            var l = Rt.Invoke(Rt.G("__native"), "events", id).O as JsArray;
            if (l == null || l.Count == 0) return Array.Empty<string>();
            var o = new string[l.Count]; for (int i = 0; i < l.Count; i++) o[i] = Rt.ToStr(l.At(i)); return o;
        });
        /// <summary>The creature's body box at rest [x, y, w, h] (native-host.js restBox), null until it's drawn.</summary>
        public static double[] RestBox(int id) => RigThread.Run(() =>
        {
            var b = Rt.Invoke(Rt.G("__native"), "restBox", id).O as JsArray;
            if (b == null) return null;
            return new[] { Rt.ToNum(b.At(0)), Rt.ToNum(b.At(1)), Rt.ToNum(b.At(2)), Rt.ToNum(b.At(3)) };
        });

        /// <summary>The point a creature looks at (the kitchen feeding game's held food, Games/Feed): native-host.js
        /// pointer, a pointermove at x, y on its 0-100 box (the rig's gaze layer: eyes first, the head after, in a move
        /// with look on), or a pointerleave (on false: it looks about on its own again). Called each frame while a food
        /// is held, so it makes no garbage: one cached call, its arguments in fields.</summary>
        public static void Gaze(int id, bool on, double x, double y) { _gzId = id; _gzOn = on; _gzX = x; _gzY = y; RigThread.Run(GazeCall); }
        static int _gzId; static bool _gzOn; static double _gzX, _gzY;
        static readonly V GzMove = "pointermove", GzLeave = "pointerleave";
        static readonly Action GazeCall = () => Rt.Invoke(Rt.G("__native"), "pointer", _gzId, _gzOn ? GzMove : GzLeave, _gzX, _gzY);

        /// <summary>Calls one of native-host.js's helpers (__native.name(args)).</summary>
        public static V Native(string name, params V[] args) => RigThread.Run(() => Rt.InvokeSpread(Rt.G("__native"), name, new JsArray(args).V));
    }
}
