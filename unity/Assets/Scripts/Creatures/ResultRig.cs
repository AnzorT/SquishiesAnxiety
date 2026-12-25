// A result card's character (Ui/Cards/TrioItem.cs, src/squishdoku/Trio.js): the creature's rig with the result page's
// own states (tools/rig/result.html addStates: resWait, resWow → resHappy, resMiss → resSad, and its bigger particles),
// without its floor shadow (the card draws its own). Two ways, as Rigs.For:
//   native    the rig itself (Creatures/NativeRig.cs), the page's states compiled in with it (tools/unity/rig/jsc.mjs
//             takes them from result.html), each one played as the card asks, the card's arms and turns handed over
//             every frame (ext), its particle bursts: every creature
//   recorded  four clips per creature from the same code (record.mjs <key> --clip result): <key>-res-wait (a loop),
//             -res-fill (the fill and the jump, arms and bursts in it), -res-happy (a loop of its happy moves), -res-miss
//             (the sigh, then held): the fallback if the native rig can't run.
// Can(key) says whether a creature can be drawn either way; the card shows the stars when one of its three can't.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;
using UnityEngine;

namespace SquishSquad.Creatures
{
    public sealed class ResultRig : IRigFrames, IRigTree, IRigHold, IDisposable
    {
        static readonly string[] Clips = { "wait", "fill", "happy", "miss" };
        // the rig's own floor shadow (result.html hides it: .ch ellipse[fill="#6a1b9a"])
        static readonly Regex Shadow = new Regex("<ellipse[^>]*fill=\"#6a1b9a\"[^>]*?(/>|></ellipse>)", RegexOptions.Compiled);

        IRigFrames _live;
        readonly Dictionary<string, RecordedRig> _rec;
        RecordedRig _clip;
        float _clipT0;
        string _last;

        ResultRig(IRigFrames live, Dictionary<string, RecordedRig> rec) { _live = live; _rec = rec; }

        internal static bool LiveReady() => NativeRig.Ready();

        /// <summary>Whether `key` can be drawn as a result character (native, or its four clips recorded).</summary>
        public static bool Can(string key)
        {
            if (NativeRig.Ready()) return true;
            foreach (var c in Clips) if (Resources.Load<TextAsset>("Creatures/" + key + "-res-" + c) == null) return false;
            return true;
        }

        /// <summary>Squish Stack's forest walker (src/stack/ForestMap.js, rig/walk.html): the plain rig, native (turned,
        /// walking its gait: Yaw, Gait) or its idle recording (standing; it slides along the road).</summary>
        public static ResultRig ForWalk(string key)
        {
            var live = NativeRig.Create(key);
            if (live != null) { live.Fidgets(false); return new ResultRig(live, null) { _key = key }; }
            var r = RecordedRig.Load(key);
            if (r == null) return null;
            var rr = new ResultRig(null, new Dictionary<string, RecordedRig> { ["idle"] = r }) { _key = key };
            rr.Clip("idle");
            return rr;
        }
        string _key;

        /// <summary>The walker's turn (native: the rig's spinOff).</summary>
        public void Yaw(double deg) { (_live as IHouseRig)?.Yaw(deg); }
        public void Hold(bool on) { (_live as IRigHold)?.Hold(on); }

        /// <summary>The walker's gait this frame (native: walk.html step(), the Squad House's HouseWalk.step on the rig's
        /// ext): weight 0..1, `dt` seconds, the way it walks (±90).</summary>
        public void Gait(double w, double dt, double spin) { (_live as NativeRig)?.WalkStep(w, dt, spin); }

        /// <summary>For / ForWalk with the native rig mounted on the rig's thread while the frames go on
        /// (NativeRig.CreateLater: a mount is 20-60 ms; a Squishdoku level's board made its creatures in one frame, 220 ms on
        /// the A16, round 5): `done` gets it (null: neither the rig nor a recording) at a later frame's LateUpdate.</summary>
        public static void ForLater(string key, bool walk, Action<ResultRig> done)
        {
            if (string.IsNullOrEmpty(key) || !NativeRig.Ready()) { done(walk ? ForWalk(key) : For(key)); return; }
            NativeRig.CreateLater(key, live =>
            {
                if (live == null) { done(walk ? Recorded(key, true) : Recorded(key, false)); return; }
                live.Fidgets(false);
                if (!walk) live.Play("resWait");
                done(new ResultRig(live, null) { _key = key });
            });
        }
        static ResultRig Recorded(string key, bool walk)
        {
            if (walk)
            {
                var w = RecordedRig.Load(key);
                if (w == null) return null;
                var rw = new ResultRig(null, new Dictionary<string, RecordedRig> { ["idle"] = w }) { _key = key };
                rw.Clip("idle");
                return rw;
            }
            var rec = new Dictionary<string, RecordedRig>();
            foreach (var c in Clips)
            {
                var r = RecordedRig.Load(key + "-res-" + c);
                if (r == null) return null;
                r.Loop = c == "wait" || c == "happy";
                rec[c] = r;
            }
            var rr = new ResultRig(null, rec);
            rr.Clip("wait");
            return rr;
        }

        public static ResultRig For(string key)
        {
            var live = NativeRig.Create(key);
            if (live != null)
            {
                live.Fidgets(false); live.Play("resWait");
                return new ResultRig(live, null);
            }
            var rec = new Dictionary<string, RecordedRig>();
            foreach (var c in Clips)
            {
                var r = RecordedRig.Load(key + "-res-" + c);
                if (r == null) return null;
                r.Loop = c == "wait" || c == "happy";
                rec[c] = r;
            }
            var rr = new ResultRig(null, rec);
            rr.Clip("wait");
            return rr;
        }

        /// <summary>The rig's state now (live), as TrioItem's CardCreature.State.</summary>
        public void State(string s) { if (_live != null) _live.Play(s); }

        /// <summary>The recorded stretch now, from its start (recorded), as CardCreature.Clip.</summary>
        public void Clip(string c)
        {
            if (_rec == null || !_rec.TryGetValue(c, out var r)) return;
            _clip = r; _clipT0 = Time.realtimeSinceStartup;
        }

        /// <summary>The card's moves on the rig this frame (live: rive-rig's ext).</summary>
        public void Ext(IDictionary<string, double> e) { (_live as IHouseRig)?.Ext(e); }

        /// <summary>A particle burst (native): result.html burst(): RiveRig.emit at x, y (rig units) or the rig's own spot.</summary>
        public void Emit(string kind, string at, double x, double y, int n) { (_live as NativeRig)?.Emit(kind, at, x, y, n); }

        public void Play(string move) => State(move);

        /// <summary>The states the rig went into since the last call (live; none for a recording).</summary>
        public string[] Events() => (_live as NativeRig)?.Events() ?? Array.Empty<string>();

        /// <summary>The native rig's frame as a node tree, its floor shadow taken out (as Shadow does to the markup:
        /// an ellipse filled #6a1b9a with nothing in it); null for a recording (CreatureView reads its markup).</summary>
        public SquishSquad.Vector.SvgNode TreeAt(float seconds)
        {
            if (!(_live is IRigTree rt)) return null;
            var t = rt.TreeAt(seconds);
            if (t != null) DropShadow(t);
            return t;
        }
        static void DropShadow(SquishSquad.Vector.SvgNode n)
        {
            var k = n.Children;
            for (int i = k.Count - 1; i >= 0; i--)
            {
                var c = k[i];
                if (c.Tag == "ellipse" && c.Children.Count == 0 && c["fill"] == "#6a1b9a") k.RemoveAt(i);
                else if (c.Children.Count > 0) DropShadow(c);
            }
        }
        /// <summary>Whether frames come as trees (the native rig) rather than markup (a recording).</summary>
        public bool Trees => _live is IRigTree;

        public string FrameAt(float seconds)
        {
            string m = _live != null ? _live.FrameAt(seconds) : _clip?.FrameAt(Time.realtimeSinceStartup - _clipT0);
            if (m == null) return _last;
            if (!ReferenceEquals(m, _lastRaw)) { _lastRaw = m; _last = Shadow.Replace(m, ""); }
            return _last;
        }
        string _lastRaw;

        /// <summary>The body's box at rest in its 0-100 units (result.html measure()), from a frame: the union of what it
        /// fills (its floor shadow and particles left out); null while it hasn't drawn.</summary>
        public static RigBody BodyOf(string markup)
        {
            if (string.IsNullOrEmpty(markup)) return null;
            try
            {
                // (its particles left out: the rig draws them in its last group, rive-rig.js drawParts)
                int g = markup.LastIndexOf("<g>", StringComparison.Ordinal);
                if (g >= 0 && markup.IndexOf("<g", g + 3, StringComparison.Ordinal) < 0) markup = markup.Substring(0, g) + "</svg>";
                var scene = SvgScene.Compile(SvgMarkup.Parse(markup), 100, 100);
                var b = Box.Empty;
                void Walk(LayerNode l) { foreach (var n in l.Children) { if (n is LayerNode k) Walk(k); else if (n is FillNode f && f.Opacity > 0) b.Add(f.Shape.Bounds); } }
                Walk(scene.Root);
                if (b.IsEmpty || b.X1 - b.X0 < 1) return null;
                return new RigBody { Cx = (b.X0 + b.X1) / 2, Gy = b.Y1, Bw = b.X1 - b.X0, Bh = b.Y1 - b.Y0, Top = b.Y0, Left = b.X0 };
            }
            catch (Exception) { return null; }
        }

        public void Dispose() { (_live as IDisposable)?.Dispose(); _live = null; }
    }

    /// <summary>A result card's live character on screen (Ui/Cards/CardPieces.cs ILive): its rig made once, its body
    /// measured from its first frame (the card waits for it), then a CreatureView placed where the layer's transform puts
    /// its 0-100 box, faded, greyed above the colour's edge, playing what the card asks.</summary>
    public sealed class CardCreatureView : CardPieces.ILive, CardPieces.ILiveLater
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Wire()
        {
            CardPieces.CanLive = ResultRig.Can;
            CardPieces.MakeLive = (parent, c) => new CardCreatureView(parent, c);
            CardPieces.MakeLiveLater = (parent, c) => new CardCreatureView(parent, c, true);
            // Squish Stack's walker: native, or a recorded idle
            SquishSquad.Games.Shared.MapForest.LiveWalker = key => CardPieces.LiveCharacters && (ResultRig.LiveReady() || Resources.Load<TextAsset>("Creatures/" + key) != null);
        }

        readonly Transform _parent;
        readonly CardCreature _c;
        ResultRig _rig;
        bool _pending, _gone;
        /// <summary>Its rig still being mounted (made later: CardPieces.MakeLiveLater).</summary>
        public bool Pending => _pending;
        GameObject _holder;
        CreatureView _view;
        string _state, _clip;
        double _clipAt = -1;
        int _size;

        CardCreatureView(Transform parent, CardCreature c)
        {
            _parent = parent; _c = c;
            _walk = c.Kind == "walk";
            _rig = _walk ? ResultRig.ForWalk(c.Key) : ResultRig.For(c.Key);
            if (_rig == null) c.Failed = true;
        }
        CardCreatureView(Transform parent, CardCreature c, bool later)
        {
            _parent = parent; _c = c;
            _walk = c.Kind == "walk";
            _pending = true;
            ResultRig.ForLater(c.Key, _walk, r =>
            {
                _pending = false;
                if (_gone) { r?.Dispose(); return; }
                _rig = r;
                if (r == null) c.Failed = true;
            });
        }
        readonly bool _walk;
        float _lastT = -1, _againAsk;
        // what was last handed to the rig (Sync)
        readonly Dictionary<string, double> _extSent = new Dictionary<string, double>();
        bool _hasExt, _yawSent, _gaitSent;
        double _yaw, _gaitW;
        bool SameExt(Dictionary<string, double> e)
        {
            if (!_hasExt || e.Count != _extSent.Count) return false;
            foreach (var kv in e) if (!_extSent.TryGetValue(kv.Key, out var v) || !v.Equals(kv.Value)) return false;
            return true;
        }

        public void Sync(Affine transform, float opacity, int order)
        {
            var cc = _c;
            if (_rig == null) return;
            if (cc.Body == null) { cc.Body = ResultRig.BodyOf(_rig.FrameAt(0)); return; }
            if (_view == null)
            {
                // (its texture as big as the box shows on screen at rest: the owner sets Unit once the body is known)
                if (cc.Unit <= 0) return;
                _size = Mathf.Clamp(Mathf.RoundToInt(100 * cc.Unit * UiPiece.PxPerDp), 32, 1024);
                _holder = new GameObject("card creature " + cc.Key);
                _holder.transform.SetParent(_parent, false);
                _view = CreatureView.Create(_holder.transform, _rig, new Rect(0, 0, _size, _size), order, cc.MarginTop, cc.MarginSide);
                _view.Failed = _ => cc.Failed = true;
            }
            if (cc.State != _state) { _state = cc.State; _rig.State(cc.State); }
            // a move played again once the rig is back at idle (asked ~10 times a second, each ask a trip to the rig's
            // thread: at twice a second the fail card showed up to half a second of a content idle face between sobs)
            if (cc.Again != null && _state == cc.Again && Time.realtimeSinceStartup >= _againAsk)
            {
                _againAsk = Time.realtimeSinceStartup + 0.1f;
                if (Array.IndexOf(_rig.Events(), "idle") >= 0) _rig.State(cc.Again);
            }
            // (2026-11-29) each of these is a trip to the rig's thread, made every frame: now only when it changes something.
            // The turn (spinOff) is only set by it, and the ext channels only read by the rig (rive-rig.js tick), so the
            // same values again do nothing. A gait at weight 0 only zeroes the walk's channels (native-host.js walkStep),
            // so after one, more do nothing; walking, every frame's goes (its dt moves the walk on).
            if (_walk)
            {
                float now = Time.realtimeSinceStartup, dt = _lastT < 0 ? 0.016f : Mathf.Min(0.05f, now - _lastT);
                _lastT = now;
                if (!_yawSent || cc.Yaw != _yaw) { _yawSent = true; _yaw = cc.Yaw; _rig.Yaw(cc.Yaw); }
                if (!_gaitSent || cc.Walk > 0 || _gaitW > 0) { _gaitSent = true; _gaitW = cc.Walk; _rig.Gait(cc.Walk, dt, cc.WalkSpin); }
            }
            else
            {
                if (cc.Clip != _clip || cc.ClipAt != _clipAt) { _clip = cc.Clip; _clipAt = cc.ClipAt; _rig.Clip(cc.Clip); }
                if (!SameExt(cc.Ext))
                {
                    _extSent.Clear(); foreach (var kv in cc.Ext) _extSent[kv.Key] = kv.Value;
                    _hasExt = true;
                    _rig.Ext(cc.Ext);
                }
            }
            foreach (var b in cc.Bursts) _rig.Emit(b.kind, b.at, b.x, b.y, b.n);
            cc.Bursts.Clear();
            _view.Order = order;
            _view.SetOpacity(opacity);
            _view.GreyAbove(_walk ? -1 : cc.GreyAbove);
            Place(_holder.transform, transform, _size);
        }

        // the layer's transform (rig units → screen dp, y down) as the holder's position, turn and scale (world units are
        // screen pixels, y up; the view's box is `size` px for the 100 units). A squash and a turn, never a skew.
        internal static void Place(Transform t, Affine m, int size)
        {
            float k = UiPiece.PxPerDp, q = k * 100f / size;
            double a = m.A * q, b = -m.B * q, c = -m.C * q, d = m.D * q;   // the 2 x 2 on (px right, px up)
            double sx = Math.Sqrt(a * a + b * b), rot = Math.Atan2(b, a), sy = sx > 1e-9 ? (a * d - b * c) / sx : 0;
            t.localPosition = new Vector3((float)(m.E * k), (float)(-m.F * k), 0);
            t.localRotation = Quaternion.Euler(0, 0, (float)(rot * 180 / Math.PI));
            t.localScale = new Vector3((float)sx, (float)sy, 1);
        }

        public void Destroy()
        {
            _gone = true;
            _rig?.Dispose(); _rig = null;
            if (_holder != null) { if (Application.isPlaying) UnityEngine.Object.Destroy(_holder); else UnityEngine.Object.DestroyImmediate(_holder); }
        }
    }
}
