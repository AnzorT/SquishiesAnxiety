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
        internal const int Settle = 45; // frames without a change before an element counts as still (LayerRuns' too)
        const int MaxDepth = 4;         // levels walked down under a layer
        const int SpriteMin = 1200;     // chars: a moved element smaller than this is redrawn with its neighbours instead
        const int DescendMin = 2000;    // chars: a changing group smaller than this is redrawn whole
        const int DescendScroll = 500;  // ... in a scrolling world (its HUD: the speed dial, the progress bar, each on its own)
        const int MaxPieces = 16;       // per layer: past this, the rest is one run, redrawn as it changes (each picture
                                        // can be as big as the frame's view and more: 64 took the A15 past 2 GB on Slide)
        const double Grow = 0.2;        // the room drawn round what the frame shows, each side (of its size)
        const int PxStep = 128;         // a picture's px sizes rounded up to this: RenderBaked's MSAA target (4x colour and
                                        // depth, ~30 bytes a px) is a pooled temporary, one per size; sizes that changed
                                        // with every move of the camera left a new one in the pool each frame (2 GB on
                                        // Slide & Splash's sheet: the A15 killed the app)

        sealed class Node { public int Id; public string Full, Tag; public int Gt; public int StartAt, ContentAt, Seen; public bool Down; public string Moved, MovedRest, MovedOpen, MovedClose, MovedKey, MovedPath; public int MovedAt; public string St, Rest; public Affine T; public bool SplitOk; }
        sealed class RefEq : IEqualityComparer<object> { public new bool Equals(object a, object b) => ReferenceEquals(a, b); public int GetHashCode(object o) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o); }
        readonly Dictionary<object, Node> _nodes = new Dictionary<object, Node>(new RefEq());
        int _ids;

        struct Seg { public string Key, Markup, Open, Close; public long Sig; public Affine M; public double Opacity; public bool Still, Small; }
        // (Src, Open, Close, Sig: the run as last drawn, before any squash's wrapping: its markup, what was round it, its
        // elements' ids in order)
        sealed class Pic { public UiPiece P; public string Markup, Defs, DefsAll, Src, Open, Close; public long Sig; public double S0; public double Vx, Vy, Vw, Vh; public int Used; public bool Cut, Big; }
        readonly Dictionary<string, Pic> _pics = new Dictionary<string, Pic>();
        // (2026-11-30) the still parts of a world moved under a camera (Slide & Splash): drawn in tiles as they come into view
        readonly Dictionary<string, YardWorldPic> _worlds = new Dictionary<string, YardWorldPic>();
        /// <summary>The game's world scrolls (Slide & Splash): its still parts are YardWorldPics, a big element its own, the
        /// small ones in groups of a few that stay the same groups as elements come and go.</summary>
        public bool Scrolls;
        const int BigElement = 4000;    // chars: an element of a scrolling world as big as this is a picture of its own
        const int OwnMoving = 800;      // chars: a changing one this big, one of its own
        const int GroupIds = 8;         // the small ones: a group ends at every 8th id (an element in or out changes one group)
        /// <summary>The game moves many small things each on its own (Bounce Up: 22 clouds, ~30 stars, each turned, scaled and slid
        /// every frame): each is a picture of its own, drawn once round its own middle and moved on screen, not a run of them all
        /// drawn again every frame (2026-11-30: ~5 ms of the A15's main thread, 30-57 at the worst).</summary>
        public bool Smalls;
        const int SmallMin = 100;       // chars
        const double SmallBox = 130;    // its units round its middle (past that: drawn as the others are)
        int MaxSegs => Scrolls ? 160 : Smalls ? 120 : MaxPieces;
        /// <summary>The elements' markup, written again as they change.</summary>
        public readonly DomKeep Keep = new DomKeep();
        readonly Transform _root;
        readonly List<Seg> _segs = new List<Seg>();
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
        /// <summary>`keep` (the intro's sheet up): what wasn't drawn this frame is hidden, not let go. (2026-12-08: the
        /// pictures drawn behind the sheet were let go 8 frames after, so PLAY drew them all again: Hoop Climb's 8, as big as
        /// the frame, 0.5-0.6 s of the A15's)</summary>
        public void EndFrame(bool keep = false)
        {
            int now = Time.frameCount;
            _given.Clear();
            List<string> gone = null;
            foreach (var kv in _worlds)
            {
                if (kv.Value.Used == now) continue;
                kv.Value.Hide();
                if (!keep && now - kv.Value.Used > 8) (gone ??= new List<string>()).Add(kv.Key);
            }
            if (gone != null) { foreach (var k in gone) { _worlds[k].Dispose(); _worlds.Remove(k); } gone = null; }
            YardWorldPic.Drawn = 0;
            foreach (var kv in _pics)
            {
                if (kv.Value.Used == now) continue;
                kv.Value.P.Visible = false;
                if (!keep && now - kv.Value.Used > 8) (gone ??= new List<string>()).Add(kv.Key);   // (soon: each holds a texture as big as the view)
            }
            if (gone != null) foreach (var k in gone) { UnityEngine.Object.Destroy(_pics[k].P.gameObject); _pics.Remove(k); }
            if (now % 300 == 0 && _runMarkup.Count > 0)
            {
                List<string> oldRuns = null;
                foreach (var kv in _runMarkup) if (now - kv.Value.frame > 300) (oldRuns ??= new List<string>()).Add(kv.Key);
                if (oldRuns != null) foreach (var k in oldRuns) _runMarkup.Remove(k);
            }
            if (now % 300 == 0)
            {
                Keep.Trim(now, 300);
                List<object> old = null;
                foreach (var kv in _nodes) if (now - kv.Value.Seen > 300) (old ??= new List<object>()).Add(kv.Key);
                if (old != null) foreach (var k in old) _nodes.Remove(k);
            }
        }

        /// <summary>(YardScreen.Prepare: drawn behind the sheet) a picture a frame: one that has to wait says so (Pending) and
        /// isn't shown.</summary>
        public static bool Held, Pending;
        /// <summary>Everything drawn this frame hidden again (drawn behind the sheet: YardScreen.Prepare).</summary>
        public void HideAll()
        {
            foreach (var p in _pics.Values) p.P.Visible = false;
            foreach (var w in _worlds.Values) w.Hide();
        }

        public void Clear()
        {
            foreach (var p in _pics.Values) if (p.P != null) UnityEngine.Object.Destroy(p.P.gameObject);
            foreach (var w in _worlds.Values) w.Dispose();
            _worlds.Clear();
            _pics.Clear(); _nodes.Clear(); _given.Clear(); Keep.Clear();
            _defsIn = _nestedIn = _defsOut = null;
        }

        // ---- the walk: the layer cut into pictures ----
        readonly StringBuilder _run = new StringBuilder();
        readonly StringBuilder _nested = new StringBuilder();   // <defs> inside the groups walked into, this frame
        // (2026-11-29) a run's elements' markup, kept until its end: a run of the same elements as last frame, none of them
        // changed and the same tags round them, takes its markup as it was drawn instead of being built again (each still
        // run, the whole world of Slide & Splash, was copied twice a frame to be found unchanged)
        readonly List<string> _runParts = new List<string>();
        readonly Dictionary<string, (string markup, string open, string close, long sig, int frame)> _runMarkup = new Dictionary<string, (string, string, string, long, int)>();
        void Walk(List<V> kids, Affine M, string open, string close, int depth, double opacity, int now, string path)
        {
            int runA = -1, runB = -1; bool runMoving = false, runDirty = false; long sig = 17;
            _runParts.Clear();
            void Flush()
            {
                if (runA < 0) return;
                string key = path + (runMoving ? "m" : "s") + runA + "-" + runB, markup = null;
                if (!runDirty && Scrolls && _runMarkup.TryGetValue(key, out var rm) && rm.sig == sig && rm.frame >= now - 1 && string.Equals(rm.open, open, StringComparison.Ordinal) && string.Equals(rm.close, close, StringComparison.Ordinal)) markup = rm.markup;
                else if (!runDirty && _pics.TryGetValue(key, out var was) && was.Used == now - 1 && was.Src != null && was.Sig == sig
                    && string.Equals(was.Open, open, StringComparison.Ordinal) && string.Equals(was.Close, close, StringComparison.Ordinal)) markup = was.Src;
                if (markup == null)
                {
                    _run.Clear(); _run.Append(open); foreach (var x in _runParts) _run.Append(x); _run.Append(close);
                    markup = _run.ToString();
                }
                if (Scrolls) _runMarkup[key] = (markup, open, close, sig, now);
                _segs.Add(new Seg { Key = key, Markup = markup, Open = open, Close = close, Sig = sig, M = M, Opacity = opacity, Still = !runMoving });
                runA = -1; runDirty = false; sig = 17; _runParts.Clear();
            }
            for (int k = 0; k < kids.Count; k++)
            {
                var el = kids[k];
                // a group walked into before: only its start tag (its children are read on their own)
                if (_nodes.TryGetValue(el.O, out var dn) && dn.Down && _segs.Count < MaxSegs)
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
                if (!_given.TryGetValue(el.O, out var full)) full = Keep.Markup(el, now);
                // (a still element of the same markup: where its start tag ends, its tag, as they were)
                int gt = dn != null && ReferenceEquals(dn.Full, full) ? dn.Gt : full.IndexOf('>');
                bool dirty = true;
                var n = dn; bool as1 = n != null && ReferenceEquals(full, n.Full);
                if (n == null) _nodes[el.O] = n = new Node { Id = ++_ids, StartAt = Scrolls ? now - Settle : now, ContentAt = Scrolls ? now - Settle : now, Full = full, Gt = gt };
                else
                {
                    bool as0 = ReferenceEquals(full, n.Full);   // (DomKeep: nothing in it changed)
                    bool startSame = as0 || (n.Gt == gt && string.CompareOrdinal(full, 0, n.Full, 0, gt) == 0);
                    int cl = full.Length - gt;
                    bool contentSame = as0 || (cl == n.Full.Length - n.Gt && string.CompareOrdinal(full, gt, n.Full, n.Gt, cl) == 0);
                    if (!startSame) n.StartAt = now;
                    if (!contentSame) n.ContentAt = now;
                    dirty = !startSame || !contentSame || n.Seen != now - 1;
                    n.Full = full; n.Gt = gt;
                }
                n.Seen = now;
                bool cm = now - n.ContentAt < Settle, sm = now - n.StartAt < Settle;
                bool room = _segs.Count < MaxSegs;
                string tag = as1 && n.Tag != null ? n.Tag : (n.Tag = TagOf(full));
                if (tag == "defs" && depth > 0) _nested.Append(full, gt + 1, Math.Max(0, full.Length - gt - 1 - 7));   // (its inside: "</defs>" off)
                // a changing group: its children each on their own (it stays walked into once it has been)
                if (room && tag == "g" && depth < MaxDepth && (n.Down || (cm && full.Length >= (Scrolls ? DescendScroll : DescendMin))) && Split(full, gt, out var T, out var rest, out double op, false))
                {
                    n.Down = true;
                    Flush();
                    Walk(Children(el), M * T, open + "<g" + rest + ">", "</g>" + close, depth + 1, opacity, now, path + "." + n.Id + ":");
                    continue;
                }
                // moved, not changed: one picture, moved on screen
                if (room && !cm && sm && full.Length >= (Smalls ? SmallMin : SpriteMin) && Split(full, gt, out T, out rest, out op, true))
                {
                    Flush();
                    // (2026-11-30: the same content in the same tags: the text as it was built)
                    if (n.Moved == null || n.ContentAt > n.MovedAt || n.MovedRest != rest || n.MovedOpen != open || n.MovedClose != close)
                    {
                        n.Moved = open + "<" + tag + rest + ">" + full.Substring(gt + 1) + close;
                        n.MovedAt = now; n.MovedRest = rest; n.MovedOpen = open; n.MovedClose = close;
                    }
                    if (n.MovedKey == null || n.MovedPath != path) { n.MovedPath = path; n.MovedKey = path + "e" + n.Id; }
                    _segs.Add(new Seg { Key = n.MovedKey, Markup = n.Moved, M = M * T, Opacity = opacity * op, Small = full.Length < SpriteMin });
                    continue;
                }
                bool moving = cm || sm || !room;   // (out of room: one run from here on, not one per change of kind)
                // (a changing one of some size too: the HUD drawn again each frame shouldn't take the drops round the rider with it)
                bool big = Scrolls && full.Length >= (moving ? OwnMoving : BigElement);
                if (runA >= 0 && (moving != runMoving || big)) Flush();
                if (runA < 0) { runA = n.Id; runMoving = moving; }
                runB = n.Id;
                _runParts.Add(full); runDirty |= dirty; sig = sig * 1000003 + n.Id;
                if (big || (Scrolls && !moving && n.Id % GroupIds == 0)) Flush();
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
        static bool Split(string full, int gt, out Affine T, out string rest, out double opacity, bool lift)
        {
            T = Affine.Identity; rest = ""; opacity = 1;
            // (2026-11-30: read in place; a regular expression's matches over each moved element's start tag each frame)
            var sb = _rest; sb.Clear();
            for (int at = 0; at < gt;)
            {
                if (!char.IsWhiteSpace(full[at])) { at++; continue; }
                int ka = at + 1, kb = ka;
                while (kb < gt && (char.IsLetterOrDigit(full[kb]) || full[kb] == '_' || full[kb] == ':' || full[kb] == '-')) kb++;
                if (kb == ka || kb + 1 >= gt || full[kb] != '=' || full[kb + 1] != '"') { at++; continue; }
                int vb = full.IndexOf('"', kb + 2, gt - kb - 2);
                if (vb < 0) { at++; continue; }
                at = vb + 1;
                string k = SvgMarkup.Part(full, ka, kb - ka), v = SvgMarkup.Part(full, kb + 2, vb - kb - 2);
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
            rest = sb.Length == 0 ? "" : sb.Length <= 64 ? Small(sb) : sb.ToString();
            return true;
        }
        static readonly StringBuilder _rest = new StringBuilder();
        static readonly string[] _smalls = new string[256];
        // (the rest of a tag's attributes, the same text each frame)
        static string Small(StringBuilder sb)
        {
            uint h = 2166136261; for (int i = 0; i < sb.Length; i++) h = (h ^ sb[i]) * 16777619;
            int at = (int)((h ^ (h >> 15)) & 255);
            var was = _smalls[at];
            bool same = was != null && was.Length == sb.Length;
            for (int i = 0; same && i < was.Length; i++) same = was[i] == sb[i];
            return same ? was : _smalls[at] = sb.ToString();
        }
        static bool TryTransform(string v, out Affine T)
        {
            T = Affine.Identity;
            try { T = Affine.Parse(v); return true; } catch (Exception) { return false; }
        }

        // ---- a picture on screen ----
        void Draw(Seg s, string defs, Func<string, string, string> defsFor, ref int order, Affine layer, double suk, Vector4 clip, float clipR, int now)
        {
            // (2026-11-30) a still part of a scrolling world: its tiles
            if (Scrolls && s.Still && SquishSquad.App.PerfLab.WorldTiles)
            {
                double wx = Math.Sqrt(s.M.A * s.M.A + s.M.B * s.M.B), wy = Math.Sqrt(s.M.C * s.M.C + s.M.D * s.M.D);
                if (wx > 1e-6 && Math.Abs(wx / wy - 1) < 0.02)
                {
                    if (!_worlds.TryGetValue(s.Key, out var w)) _worlds[s.Key] = w = new YardWorldPic(_root, "yard world " + s.Key);
                    w.Used = now;
                    if (!ReferenceEquals(w.Src, s.Markup) || !ReferenceEquals(w.SrcDefs, defs)) { w.Src = s.Markup; w.SrcDefs = defs; w.DefsUsed = defsFor(defs, s.Markup); }
                    w.Show(s.Markup, w.DefsUsed, wx * suk * UiPiece.PxPerDp);
                    var winv = s.M.Inverse();
                    var wv = SquishSquad.Vector.Box.Empty;
                    wv.Add(winv.Apply(new Vec2(0, 0))); wv.Add(winv.Apply(new Vec2(780, 0))); wv.Add(winv.Apply(new Vec2(780, 360))); wv.Add(winv.Apply(new Vec2(0, 360)));
                    w.Place(layer * Affine.ScaleBy(suk, suk) * s.M, wv, order++, (float)s.Opacity, clip, clipR);
                    return;
                }
            }
            if (!_pics.TryGetValue(s.Key, out var pic))
            {
                pic = new Pic { P = UiPiece.Create(_root, "yard pic " + s.Key, order) };
                pic.P.Crop = true;
                _pics[s.Key] = pic;
            }
            pic.Used = now;
            pic.Cut = pic.P.CropCut;   // (of its last drawing)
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
            bool small = s.Small && Smalls && !pic.Big;
            if (small && pic.Cut && same) { pic.Big = true; small = false; }   // (it's bigger than that)
            bool redraw = !same || !string.Equals(pic.Defs, used, StringComparison.Ordinal) || Math.Abs(sc / pic.S0 - 1) > 0.1
                || (pic.Cut && !small && (vis.X0 < pic.Vx || vis.Y0 < pic.Vy || vis.X1 > pic.Vx + pic.Vw || vis.Y1 > pic.Vy + pic.Vh));
            if (redraw)
            {
                bool still = M.A == 1 && M.B == 0 && M.C == 0 && M.D == 1 && M.E == 0 && M.F == 0;
                double gx = still ? 0 : vis.W * Grow, gy = still ? 0 : vis.H * Grow;
                pic.Vx = vis.X0 - gx; pic.Vy = vis.Y0 - gy; pic.Vw = vis.W + 2 * gx; pic.Vh = vis.H + 2 * gy;
                if (small) { pic.Vx = pic.Vy = -SmallBox; pic.Vw = pic.Vh = 2 * SmallBox; }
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
            }
            if (Held && pic.P.ToCome) Pending = true;   // (behind the sheet: PieceStage)
            // the picture's dp (its units × S0 × suk from its region's corner) → the layer's dp → the screen
            pic.P.Transform = layer * Affine.ScaleBy(suk, suk) * M * Affine.Translate(pic.Vx, pic.Vy) * Affine.ScaleBy(1 / (pic.S0 * suk), 1 / (pic.S0 * suk));
            pic.P.Opacity = (float)s.Opacity;
            pic.P.Visible = s.Opacity > 0;
            pic.P.Order = order++;
            pic.P.ClipRect = clip; pic.P.ClipRadius = clipR;
        }
    }
}
