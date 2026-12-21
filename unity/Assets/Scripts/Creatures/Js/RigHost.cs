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

        /// <summary>(round 6, 2026-12-19) How far the boot moves the clock once the scripts have run. Some wait for others with a
        /// 25-30 ms timer: pet-holds.js then makes every creature's held-food moves, 1.2-1.4 s and ~140 MB on the A16, all in the
        /// first step that reached its timer, and the menu's opening waited for that step (one frame of 1.1-1.4 s under the launch
        /// loading screen). Unity sets it (NativeRig: the boot has its own thread); 0: as the page (the tests' comparisons).</summary>
        public static double SettleMs;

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
                // (before anybody can ask for a creature: the clock on, so what the scripts left for a moment later is done here)
                for (double t = 0; t < SettleMs; t += 16) { JsStrBuf.ResetCat(); Rt.Invoke(_live, "frame", 16.0); Rt.RunMicrotasks(); }
                // (2026-12-21: every move's tracks as packed numbers, the collector's ~1.4 million keyframe arrays gone; Natives.PackTracks)
                try { Natives.PackTracks(); } catch (Exception e) { BootErrors.Add("pack: " + e.Message); }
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
        /// <summary>A move's length in ms (RiveRig.STATES[move@key], else STATES[move]: its `dur`), -1 if the creature has no
        /// such move or it loops. Read once, not per frame (the intro's look: its prompt comes as the move ends).</summary>
        public static double MoveMs(string move, string key) => RigThread.Run(() =>
        {
            var rr = Rt.G("RiveRig");
            if (rr.IsNullish) return -1.0;
            var st = Rt.Get(rr, "STATES");
            if (st.IsNullish) return -1.0;
            var m = key != null ? Rt.Get(st, move + "@" + key) : default;
            if (m.IsNullish) m = Rt.Get(st, move);
            if (m.IsNullish) return -1.0;
            var d = Rt.Get(m, "dur");
            if (d.IsNullish) return -1.0;
            double ms = Rt.ToNum(d);
            return double.IsNaN(ms) || ms <= 0 ? -1.0 : ms;
        });
        // ---- Squish 2D's anger (2026-12-19, the user: "he should only get angry if I hold at the same spot for too long,
        // sliding while touching resets the angry meter"). rive-rig.js: a hold move (hold_*) held past its hold[2] ms
        // breaks free as <move>_mad (the angry face, the shove), I.holdBroke till the finger lifts; its clock runs from
        // the press, and a move to another spot (I.follow) keeps it running. Read and set here on the rig's own instance
        // (native-host.js ctl(id)._I), after the step (NativeRig.AfterStep).
        static V Inst(int id)
        {
            var c = Rt.Invoke(Rt.G("__native"), "ctl", id);
            return c.IsNullish ? V.Null : Rt.Get(c, "_I");
        }
        static V HoldMove(V I)
        {
            var cur = Rt.Get(I, "cur");
            if (cur.IsNullish) return V.Null;
            var st = Rt.Get(Rt.G("RiveRig"), "STATES");
            if (st.IsNullish) return V.Null;
            string name = Rt.ToStr(Rt.Get(cur, "name"));
            var key = Rt.Get(I, "key");
            var s = key.IsNullish ? V.Null : Rt.Get(st, name + "@" + Rt.ToStr(key));
            if (s.IsNullish) s = Rt.Get(st, name);
            return s.IsNullish ? V.Null : Rt.Get(s, "hold");
        }
        /// <summary>0: no hold, 1: a finger holding a spot (its hold move), 2: held too long, broken free (angry).</summary>
        public static int HoldState(int id) => RigThread.Run(() =>
        {
            var I = Inst(id);
            if (I.IsNullish) return 0;
            if (Rt.Truthy(Rt.Get(I, "holdBroke"))) return 2;
            return Rt.Truthy(Rt.Get(I, "holdOn")) ? 1 : 0;
        });
        /// <summary>The finger moved on: the held-too-long clock starts over. The hold move's clock is put back into the
        /// first round of its protest loop at the same point of the loop (no jump in the pose, no events again), and the
        /// press's time is moved up with it, so a move onto another spot (the follow) starts that spot's clock afresh too.</summary>
        public static void Calm(int id) => RigThread.Run(() =>
        {
            var I = Inst(id);
            if (I.IsNullish || !Rt.Truthy(Rt.Get(I, "holdOn")) || Rt.Truthy(Rt.Get(I, "holdBroke"))) return;
            var hold = HoldMove(I);
            if (hold.IsNullish) return;
            double A = Rt.ToNum(Rt.Get(hold, "0")), B = Rt.ToNum(Rt.Get(hold, "1")), L = B - A;
            if (!(L > 0)) return;
            double now = Rt.ToNum(Rt.Invoke(_live, "now"));
            Rt.Set(I, "pressT", now - A);
            var cur = Rt.Get(I, "cur");
            double t = now - Rt.ToNum(Rt.Get(cur, "t0"));
            if (!(t > B)) return;
            Rt.Set(cur, "t0", now - (A + (t - A) % L));
            Rt.Set(I, "hcy", 0);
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

        /// <summary>Something hugged in the creature's paws (2026-12-03, Shh! Sleepover's pillow held to the mouth when
        /// somebody's at the door, as the prototype's squad.js does it: rigProp / pillows). `body`: its markup in the
        /// creature's own 0-100 box, centred on 0, 0, lying along x; the rig draws it in its prop part every frame
        /// (rive-rig's I.propFn) where the paws are in that very frame: at their middle, 6 below (its top kept under the
        /// eyes), tilted with them, as long as they're apart (x 0.9-1.75), over the body and the face and under the
        /// front paw (propArm, propK -1.5).
        /// Any creature: the rig's own W.pawL / pawR. null: put away.</summary>
        public static void Hug(int id, string body) => RigThread.Run(() =>
        {
            var c = Rt.Invoke(Rt.G("__native"), "ctl", id); if (c.IsNullish) return;
            var I = Rt.Get(c, "_I"); if (I.IsNullish) return;
            if (body == null) { Rt.Set(I, "propFn", V.Null); Rt.Set(I, "propArm", V.Null); return; }
            var sb = new System.Text.StringBuilder(body.Length + 96);
            Rt.Set(I, "propK", -1.5); Rt.Set(I, "propArm", "armL");
            Rt.Set(I, "propFn", Rt.Fn((self, argc, a0, a1, a2, a3, rest) => HugAt(a0, body, sb), 2, "hug", false));
        });

        static V HugAt(V I, string body, System.Text.StringBuilder sb)
        {
            var W = Rt.Get(I, "W"); if (W.IsNullish) return "";
            V pl = Rt.Get(W, "pawL"), pr = Rt.Get(W, "pawR"); if (pl.IsNullish || pr.IsNullish) return "";
            double ax = Rt.ToNum(Rt.GetIdx(pl, 0)), ay = Rt.ToNum(Rt.GetIdx(pl, 1)), bx = Rt.ToNum(Rt.GetIdx(pr, 0)), by = Rt.ToNum(Rt.GetIdx(pr, 1));
            if (double.IsNaN(ax + ay + bx + by)) return "";
            // under the front paw: the arm drawn first of those over the head (the prototype's propArm getter; the
            // rig's order is last frame's, so a swap shows a frame late)
            string o = Rt.ToStr(Rt.Get(I, "order"));
            int l = o.IndexOf("armL", StringComparison.Ordinal), r = o.IndexOf("armR", StringComparison.Ordinal), h = o.IndexOf("head", StringComparison.Ordinal);
            bool nl = l > h, nr = r > h;
            Rt.Set(I, "propArm", nl == nr ? (l < r ? "armL" : "armR") : nl ? "armL" : "armR");
            // an upper arm is there or it isn't (the rig fades it in as the paw moves off the body: half faded, it
            // left a see-through smudge across the pillow; the prototype's pillows() does the same)
            var E = Rt.Get(I, "E"); var arms = E.IsNullish ? default : Rt.Get(E, "armT");
            if (arms.O is JsArray at)
                for (int i = 0; i < at.Count; i++)
                {
                    var e = at.At(i); if (e.IsNullish) continue;
                    string on = Rt.ToNum(Rt.Invoke(e, "getAttribute", "opacity")) > 0.4 ? "1" : "0";
                    Rt.Invoke(e, "setAttribute", "opacity", on);
                    if (Rt.Get(I, "olTubes").O is JsArray tl)
                        for (int j = 0; j < tl.Count; j++) { var t = tl.At(j); if (ReferenceEquals(Rt.Get(t, "e").O, e.O)) { var tp = Rt.Get(t, "p"); if (!tp.IsNullish) Rt.Invoke(tp, "setAttribute", "opacity", on); } }
                }
            double dx = bx - ax, dy = by - ay; if (dx < 0) { dx = -dx; dy = -dy; }
            double mx = (ax + bx) / 2, my = (ay + by) / 2 + 6, len = Math.Max(0.9, Math.Min(1.75, (dx + 12) / 43));
            // its top just under the eyes (a short creature's paws are level with them: it peeks over, not hides)
            V el = Rt.Get(W, "eyeL"), er = Rt.Get(W, "eyeR");
            if (!el.IsNullish && !er.IsNullish) { double ey = Math.Max(Rt.ToNum(Rt.GetIdx(el, 1)), Rt.ToNum(Rt.GetIdx(er, 1))); if (!double.IsNaN(ey)) my = Math.Max(my, ey + 17); }
            double ang = Math.Max(-25, Math.Min(25, Math.Atan2(dy, Math.Max(1, dx)) * 180 / Math.PI));
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            sb.Clear().Append("<g transform=\"translate(").Append(mx.ToString("0.##", ci)).Append(' ').Append(my.ToString("0.##", ci))
                .Append(") rotate(").Append(ang.ToString("0.#", ci)).Append(") scale(").Append(len.ToString("0.###", ci)).Append(" 1)\">").Append(body).Append("</g>");
            return sb.ToString();
        }
    }
}
