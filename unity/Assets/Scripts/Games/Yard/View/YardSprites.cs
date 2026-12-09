// A yard game's SVG layer drawn as pictures that move (2026-11-28): a game that moves its world under a camera (Slide &
// Splash: every frame a new transform on the world group, and its sled's shadow moving in it; Bounce Up: clouds,
// birds and stars each turned, scaled and slid every frame) redrew the whole world each frame (Slide: ~960 fills, ~95
// ms of the A15's GPU a frame: 9-11 fps; Bounce Up: 60 ms, 17 fps), as YardScreen's LayerRuns only saw its top-level
// children, and the one holding the world changed every frame.
//
// Here the layer is walked down the elements that change (a <g> whose content changes, to a few levels: its children
// each get its transform and the rest of its start tag around them) and cut into pictures in the layer's order:
//   - a run of elements that haven't changed lately (Settle frames): drawn once;
//   - an element whose start tag changes and whose content doesn't (a transform, an opacity: the world under the
//     camera, a cloud drifting, a star wobbling): drawn once at its scale, the picture moved, turned and faded on screen
//     as its transform and opacity say (as a browser moves a layer it has drawn);
//   - a run of elements whose content changes: drawn again each time, cut to what it covers (UiPiece.Crop).
// A picture is drawn in its own units (the element's, under its transforms), over what the frame shows of them and a
// quarter more round it; it's drawn again when its content changes, its scale moves more than 10% off the one it was
// drawn at, or the frame comes to show what it left out. Each picture is cut to the frame's rounded corners on screen
// (UiPiece.ClipRect: it moves, so it can't carry the frame's clip in its SVG). PerfLab yardsprites=0: LayerRuns.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Creatures.Js;
using SquishSquad.Ui;
using SquishSquad.Vector;
using UnityEngine;

namespace SquishSquad.Games.Yard.View
{
    sealed class YardSprites
    {
        const int Settle = 45;          // frames without a change before an element counts as still (LayerRuns' too)
        const int MaxDepth = 4;         // levels walked down under a layer
        const int SpriteMin = 1200;     // chars: a moved element smaller than this is redrawn with its neighbours instead
        const int DescendMin = 2000;    // chars: a changing group smaller than this is redrawn whole
        const int MaxPieces = 16;       // per layer: past this, the rest is one run, redrawn as it changes (each picture
                                        // can be as big as the frame's view and more: 64 took the A15 past 2 GB on Slide)
        const double Grow = 0.2;        // the room drawn round what the frame shows, each side (of its size)
        const int PxStep = 128;         // a picture's px sizes rounded up to this: RenderBaked's MSAA target (4x colour and
                                        // depth, ~30 bytes a px) is a pooled temporary, one per size; sizes that changed
                                        // with every move of the camera left a new one in the pool each frame (2 GB on
                                        // Slide & Splash's sheet: the A15 killed the app)

        sealed class Node { public int Id; public string Full; public int Gt; public int StartAt, ContentAt, Seen; public bool Down; public string St, Rest; public Affine T; public bool SplitOk; }
        sealed class RefEq : IEqualityComparer<object> { public new bool Equals(object a, object b) => ReferenceEquals(a, b); public int GetHashCode(object o) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o); }
        readonly Dictionary<object, Node> _nodes = new Dictionary<object, Node>(new RefEq());
        int _ids;

        struct Seg { public string Key, Markup, Open, Close; public long Sig; public Affine M; public double Opacity; }
        // (Src, Open, Close, Sig: the run as last drawn, before any squash's wrapping: its markup, what was round it, its
        // elements' ids in order)
        sealed class Pic { public UiPiece P; public string Markup, Defs, DefsAll, Src, Open, Close; public long Sig; public double S0; public double Vx, Vy, Vw, Vh; public int Used; public bool Cut; }
        readonly Dictionary<string, Pic> _pics = new Dictionary<string, Pic>();
        readonly Transform _root;
        readonly List<Seg> _segs = new List<Seg>();
        // pictures (re)drawn since made: the loading cover over a move into a game (YardScreen) waits for these to settle
        public int Drew;
        public YardSprites(Transform root) { _root = root; }

        /// <summary>Layer `i`'s pictures this frame (its top-level elements `kids`), from sorting order `order` up.
        /// `defs`: every layer's shared defs; `defsFor` cuts them to what a picture uses; `layer` maps a layer piece's own
        /// dp (stage units × `suk`) to the screen's dp; `clip` the frame's rounded rectangle in world px.</summary>
        public void Layer(int i, List<V> kids, string defs, Func<string, string, string> defsFor, ref int order, Affine layer, double suk, Vector4 clip, float clipR)
        {
            int now = Time.frameCount;
            _segs.Clear(); _nested.Clear();
            Walk(kids, Affine.Identity, "", "", 0, 1, now, "L" + i);
            if (_nested.Length > 0)
            {
                // (2026-11-29) the same defs and nested defs as last time: the same string, seen unchanged by reference
                string nested = _nested.ToString();
                if (!ReferenceEquals(defs, _defsIn) || !string.Equals(nested, _nestedIn, StringComparison.Ordinal)) { _defsIn = defs; _nestedIn = nested; _defsOut = defs + nested; }
                defs = _defsOut;
            }
            foreach (var s in _segs) Draw(s, defs, defsFor, ref order, layer, suk, clip, clipR, now);
        }

        string _defsIn, _nestedIn, _defsOut;

        /// <summary>An element's markup the caller already has this frame (YardScreen's &lt;defs&gt;): the walk takes it
        /// instead of serialising it again (2026-11-29).</summary>
        public void Given(object el, string markup) => _given[el] = markup;
        readonly Dictionary<object, string> _given = new Dictionary<object, string>(new RefEq());

        /// <summary>After every layer this frame: pictures not drawn are hidden, and let go after a few frames.</summary>
        public void EndFrame()
        {
            int now = Time.frameCount;
            _given.Clear();
            List<string> gone = null;
            foreach (var kv in _pics)
            {
                if (kv.Value.Used == now) continue;
                kv.Value.P.Visible = false;
                if (now - kv.Value.Used > 8) (gone ??= new List<string>()).Add(kv.Key);   // (soon: each holds a texture as big as the view)
            }
            if (gone != null) foreach (var k in gone) { UnityEngine.Object.Destroy(_pics[k].P.gameObject); _pics.Remove(k); }
            if (now % 300 == 0)
            {
                List<object> old = null;
                foreach (var kv in _nodes) if (now - kv.Value.Seen > 300) (old ??= new List<object>()).Add(kv.Key);
                if (old != null) foreach (var k in old) _nodes.Remove(k);
            }
        }

        public void Clear()
        {
            foreach (var p in _pics.Values) if (p.P != null) UnityEngine.Object.Destroy(p.P.gameObject);
            _pics.Clear(); _nodes.Clear(); _given.Clear();
            _defsIn = _nestedIn = _defsOut = null;
        }

        // ---- the walk: the layer cut into pictures ----
        readonly StringBuilder _run = new StringBuilder();
        readonly StringBuilder _nested = new StringBuilder();   // <defs> inside the groups walked into, this frame
        // (2026-11-29) a run's elements' markup, kept until its end: a run of the same elements as last frame, none of them
        // changed and the same tags round them, takes its markup as it was drawn instead of being built again (each still
        // run, the whole world of Slide & Splash, was copied twice a frame to be found unchanged)
        readonly List<string> _runParts = new List<string>();
        void Walk(List<V> kids, Affine M, string open, string close, int depth, double opacity, int now, string path)
        {
            int runA = -1, runB = -1; bool runMoving = false, runDirty = false; long sig = 17;
            _runParts.Clear();
            void Flush()
            {
                if (runA < 0) return;
                string key = path + (runMoving ? "m" : "s") + runA + "-" + runB, markup = null;
                if (!runDirty && _pics.TryGetValue(key, out var was) && was.Used == now - 1 && was.Src != null && was.Sig == sig
                    && string.Equals(was.Open, open, StringComparison.Ordinal) && string.Equals(was.Close, close, StringComparison.Ordinal)) markup = was.Src;
                if (markup == null)
                {
                    _run.Clear(); _run.Append(open); foreach (var x in _runParts) _run.Append(x); _run.Append(close);
                    markup = _run.ToString();
                }
                _segs.Add(new Seg { Key = key, Markup = markup, Open = open, Close = close, Sig = sig, M = M, Opacity = opacity });
                runA = -1; runDirty = false; sig = 17; _runParts.Clear();
            }
            for (int k = 0; k < kids.Count; k++)
            {
                var el = kids[k];
                // a group walked into before: only its start tag (its children are read on their own)
                if (_nodes.TryGetValue(el.O, out var dn) && dn.Down && _segs.Count < MaxPieces)
                {
                    string st = Dom.StartTag(el);
                    dn.Seen = now;
                    // (its start tag split as last frame's when it's the same tag)
                    if (!string.Equals(st, dn.St, StringComparison.Ordinal)) { dn.St = st; dn.SplitOk = Split(st, st.Length - 1, out dn.T, out dn.Rest, out _, false); }
                    if (dn.SplitOk)
                    {
                        Flush();
                        Walk(Children(el), M * dn.T, open + "<g" + dn.Rest + ">", "</g>" + close, depth + 1, opacity, now, path + "." + dn.Id + ":");
                        continue;
                    }
                    dn.Down = false;
                }
                if (!_given.TryGetValue(el.O, out var full)) full = Dom.Serialize(el);
                int gt = full.IndexOf('>');
                bool dirty = true;
                if (!_nodes.TryGetValue(el.O, out var n)) _nodes[el.O] = n = new Node { Id = ++_ids, StartAt = now, ContentAt = now, Full = full, Gt = gt };
                else
                {
                    bool startSame = n.Gt == gt && string.CompareOrdinal(full, 0, n.Full, 0, gt) == 0;
                    int cl = full.Length - gt;
                    bool contentSame = cl == n.Full.Length - n.Gt && string.CompareOrdinal(full, gt, n.Full, n.Gt, cl) == 0;
                    if (!startSame) n.StartAt = now;
                    if (!contentSame) n.ContentAt = now;
                    dirty = !startSame || !contentSame || n.Seen != now - 1;
                    n.Full = full; n.Gt = gt;
                }
                n.Seen = now;
                bool cm = now - n.ContentAt < Settle, sm = now - n.StartAt < Settle;
                bool room = _segs.Count < MaxPieces;
                string tag = TagOf(full);
                if (tag == "defs" && depth > 0) _nested.Append(full, gt + 1, Math.Max(0, full.Length - gt - 1 - 7));   // (its inside: "</defs>" off)
                // a changing group: its children each on their own (it stays walked into once it has been)
                if (room && tag == "g" && depth < MaxDepth && (n.Down || (cm && full.Length >= DescendMin)) && Split(full, gt, out var T, out var rest, out double op, false))
                {
                    n.Down = true;
                    Flush();
                    Walk(Children(el), M * T, open + "<g" + rest + ">", "</g>" + close, depth + 1, opacity, now, path + "." + n.Id + ":");
                    continue;
                }
                // moved, not changed: one picture, moved on screen
                if (room && !cm && sm && full.Length >= SpriteMin && Split(full, gt, out T, out rest, out op, true))
                {
                    Flush();
                    _segs.Add(new Seg { Key = path + "e" + n.Id, Markup = open + "<" + tag + rest + ">" + full.Substring(gt + 1) + close, M = M * T, Opacity = opacity * op });
                    continue;
                }
                bool moving = cm || sm || !room;   // (out of room: one run from here on, not one per change of kind)
                if (runA >= 0 && moving != runMoving) Flush();
                if (runA < 0) { runA = n.Id; runMoving = moving; }
                runB = n.Id;
                _runParts.Add(full); runDirty |= dirty; sig = sig * 1000003 + n.Id;
            }
            Flush();
        }

        static string TagOf(string full)
        {
            int i = 1; while (i < full.Length && full[i] != ' ' && full[i] != '>') i++;
            return full.Substring(1, i - 1);
        }

        static List<V> Children(V el)
        {
            var o = new List<V>();
            if (Rt.Get(el, "childNodes").O is JsArray a) for (int i = 0; i < a.Len; i++) if (a.At(i).O is JsObject && Rt.ToNum(Rt.Get(a.At(i), "nodeType")) == 1) o.Add(a.At(i));
            return o;
        }

        // An element's start tag split into its transform (T), its opacity (`lift`: taken out, the picture fades instead;
        // walking into a group: none allowed, nor a filter or a mask, which work on the whole group) and the rest of its
        // attributes (" a=\"..\" ..."), which stay round its content. False: it can't be (a style other than opacity, a
        // transform it doesn't know).
        static readonly System.Text.RegularExpressions.Regex Attr = new System.Text.RegularExpressions.Regex("\\s([\\w:-]+)=\"([^\"]*)\"");
        static bool Split(string full, int gt, out Affine T, out string rest, out double opacity, bool lift)
        {
            T = Affine.Identity; rest = ""; opacity = 1;
            var sb = new StringBuilder();
            string head = full.Substring(0, gt);
            foreach (System.Text.RegularExpressions.Match m in Attr.Matches(head))
            {
                string k = m.Groups[1].Value, v = m.Groups[2].Value;
                if (k == "transform") { if (!TryTransform(v, out T)) return false; continue; }
                if (k == "opacity")
                {
                    if (!double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var o)) return false;
                    if (!lift && o < 1) return false;
                    opacity *= o; continue;
                }
                if (k == "style")
                {
                    // only opacity (the serializer's "opacity: 1;"), or nothing
                    var s = v.Trim();
                    if (s.Length == 0) continue;
                    if (!s.StartsWith("opacity:", StringComparison.Ordinal) || s.IndexOf(';') != s.Length - 1) return false;
                    if (!double.TryParse(s.Substring(8, s.Length - 9).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var o)) return false;
                    if (!lift && o < 1) return false;
                    opacity *= o; continue;
                }
                if (!lift && (k == "filter" || k == "mask" || k == "clip-path")) return false;
                sb.Append(' ').Append(k).Append("=\"").Append(v).Append('"');
            }
            rest = sb.ToString();
            return true;
        }
        static bool TryTransform(string v, out Affine T)
        {
            T = Affine.Identity;
            try { T = Affine.Parse(v); return true; } catch (Exception) { return false; }
        }

        // ---- a picture on screen ----
        void Draw(Seg s, string defs, Func<string, string, string> defsFor, ref int order, Affine layer, double suk, Vector4 clip, float clipR, int now)
        {
            if (!_pics.TryGetValue(s.Key, out var pic))
            {
                pic = new Pic { P = UiPiece.Create(_root, "yard pic " + s.Key, order) };
                pic.P.Crop = true;
                _pics[s.Key] = pic;
            }
            pic.Used = now;
            pic.Src = s.Markup; pic.Open = s.Open; pic.Close = s.Close; pic.Sig = s.Sig;
            var M = s.M;
            double sc = M.Scale;
            if (sc < 1e-6) { pic.P.Visible = false; return; }
            // stretched more one way than the other (a squash), or so small that the frame's view of it is past the biggest
            // texture: drawn as the frame shows it (its transform in its markup, redrawn as that changes, as LayerRuns)
            double ax = Math.Sqrt(M.A * M.A + M.B * M.B), ay = Math.Sqrt(M.C * M.C + M.D * M.D);
            if (Math.Abs(ax / ay - 1) > 0.05 || 780 * (1 + 2 * Grow) * suk * UiPiece.PxPerDp > 4000)
            {
                s.Markup = "<g transform=\"matrix(" + M.A.ToString("R", CultureInfo.InvariantCulture) + " " + M.B.ToString("R", CultureInfo.InvariantCulture) + " " + M.C.ToString("R", CultureInfo.InvariantCulture) + " " + M.D.ToString("R", CultureInfo.InvariantCulture) + " " + M.E.ToString("R", CultureInfo.InvariantCulture) + " " + M.F.ToString("R", CultureInfo.InvariantCulture) + ")\">" + s.Markup + "</g>";
                s.M = M = Affine.Identity; sc = 1;
            }
            // what the frame shows (the stage, 780 x 360) in the picture's units
            var inv = M.Inverse();
            var vis = SquishSquad.Vector.Box.Empty;
            vis.Add(inv.Apply(new Vec2(0, 0))); vis.Add(inv.Apply(new Vec2(780, 0))); vis.Add(inv.Apply(new Vec2(780, 360))); vis.Add(inv.Apply(new Vec2(0, 360)));
            // (the defs it uses: worked out again only when its markup or the layer's defs changed)
            bool same = pic.Markup != null && string.Equals(pic.Markup, s.Markup, StringComparison.Ordinal);
            string used = same && string.Equals(pic.DefsAll, defs, StringComparison.Ordinal) ? pic.Defs : defsFor(defs, s.Markup);
            pic.DefsAll = defs;
            bool redraw = !same || !string.Equals(pic.Defs, used, StringComparison.Ordinal) || Math.Abs(sc / pic.S0 - 1) > 0.1
                || (pic.Cut && (vis.X0 < pic.Vx || vis.Y0 < pic.Vy || vis.X1 > pic.Vx + pic.Vw || vis.Y1 > pic.Vy + pic.Vh));
            if (redraw)
            {
                bool still = M.A == 1 && M.B == 0 && M.C == 0 && M.D == 1 && M.E == 0 && M.F == 0;
                double gx = still ? 0 : vis.W * Grow, gy = still ? 0 : vis.H * Grow;
                pic.Vx = vis.X0 - gx; pic.Vy = vis.Y0 - gy; pic.Vw = vis.W + 2 * gx; pic.Vh = vis.H + 2 * gy;
                pic.S0 = sc; pic.Markup = s.Markup; pic.Defs = used;
                double w = pic.Vw * sc * suk, h = pic.Vh * sc * suk;
                // (its px rounded up to PxStep, the region grown to match: a few sizes, each one pooled MSAA target)
                double k = UiPiece.PxPerDp;
                double pw = Math.Ceiling(w * k / PxStep) * PxStep, ph = Math.Ceiling(h * k / PxStep) * PxStep;
                double w2 = (pw - 0.01) / k, h2 = (ph - 0.01) / k;
                pic.Vw *= w2 / w; pic.Vh *= h2 / h; w = w2; h = h2;
                var svg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"" + UiSvg.F(w) + "\" height=\"" + UiSvg.F(h) + "\" viewBox=\"" + UiSvg.F(pic.Vx) + " " + UiSvg.F(pic.Vy) + " " + UiSvg.F(pic.Vw) + " " + UiSvg.F(pic.Vh)
                    + "\" preserveAspectRatio=\"none\" overflow=\"visible\"><defs>" + used + "</defs>" + s.Markup + "</svg>";
                pic.P.SetSvg(svg, (float)w, (float)h, 0);
                pic.Cut = pic.P.CropCut;
                Drew++;
            }
            // the picture's dp (its units × S0 × suk from its region's corner) → the layer's dp → the screen
            pic.P.Transform = layer * Affine.ScaleBy(suk, suk) * M * Affine.Translate(pic.Vx, pic.Vy) * Affine.ScaleBy(1 / (pic.S0 * suk), 1 / (pic.S0 * suk));
            pic.P.Opacity = (float)s.Opacity;
            pic.P.Visible = s.Opacity > 0;
            pic.P.Order = order++;
            pic.P.ClipRect = clip; pic.P.ClipRadius = clipR;
        }
    }
}
