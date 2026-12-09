// The Yard Games (develop: the menu's games page in yard mode, opened from the backyard's YARD GAMES button): the page
// of the seven games (YardPageModel.cs: wide poster cards dragged sideways, a game locked until one of its toys is
// bought in the Backyard's catalog) and a game across the page as the app plays it. The games are the app's own
// (yard-games.js v6, yg-intros.js, yg-*.js, landscape, compiled with the rig: YardJs), on the rig's one clock: their
// own layers and creatures are drawn straight from them; the top bar, the hint, their pills and buttons, the toasts,
// the intro's how-to sheet and the results card in the app's look (YardGameArt.cs); their synth sounds as the old
// port's clips (Resources/Yard/sfx). The bests are kept on the device as the page keeps them (yardgames.v1).
//   var y = YardScreen.Create(parent, rosterKeys, nameOf, player, open, need);   y.OnExit = ...;
using System;
using System.Collections.Generic;
using SquishSquad.Creatures;
using SquishSquad.Creatures.Js;
using SquishSquad.Menu;
using SquishSquad.Ui;
using SquishSquad.Vector;
using UnityEngine;

namespace SquishSquad.Games.Yard.View
{
    public sealed class YardScreen : MonoBehaviour
    {
        public Action OnExit;
        IList<string> _roster; Func<string, string> _nameOf;
        const float Off = 20000;
        const string SaveKey = "yardgames.v1";
        static float pk => UiPiece.PxPerDp;
        static readonly Dictionary<string, string> NAMES = new Dictionary<string, string>
        {
            ["hoop"] = "Hoop Shot", ["soccer"] = "Penalty Kick", ["hop"] = "Hopscotch", ["tramp"] = "Bounce Up", ["slide"] = "Slide & Splash", ["corn"] = "Cornhole", ["pong"] = "Ping-Pong",
        };

        Camera _cam; Transform _root;
        float _w, _h;
        YardSave _save = new YardSave();
        bool _muted;

        // pieces
        readonly Dictionary<string, UiPiece> _p = new Dictionary<string, UiPiece>();
        readonly HashSet<string> _used = new HashSet<string>();
        const int O = 200;
        AudioSource _au; readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();

        /// <summary>player: the menu's creature (it plays every game, as the app's page picks it); open: is a game open
        /// (HouseYard.Locked: a toy of it bought); need: what a locked game's tap says (HouseYard.NeedText).</summary>
        public static YardScreen Create(Transform parent, IList<string> roster, Func<string, string> nameOf, string player = null, Func<string, bool> open = null, Func<string, string> need = null)
        {
            var go = new GameObject("yard games"); go.transform.SetParent(parent, false);
            var s = go.AddComponent<YardScreen>();
            s._player = player; s._open = open; s._need = need;
            s._roster = roster != null && roster.Count > 0 ? roster : new[] { "biscuit", "pip", "mallow", "nimbo", "ribbit", "bao", "mittens", "sealy", "frybo", "poppy" };
            s._nameOf = nameOf ?? (k => string.IsNullOrEmpty(k) ? k : char.ToUpperInvariant(k[0]) + k.Substring(1));
            return s;
        }

        double Now => Time.unscaledTimeAsDouble * 1000;
        string PlayerKey => _player != null && _roster.Contains(_player) ? _player : _roster.Contains("mittens") ? "mittens" : _roster[0];

        void Start() { using (SquishSquad.App.PerfLog.Span("open: yard start")) StartHere(); }
        void StartHere()
        {
            _w = Screen.width; _h = Screen.height;
            _cam = gameObject.AddComponent<Camera>();
            _cam.orthographic = true; _cam.orthographicSize = _h / 2f; _cam.depth = 20;
            _cam.clearFlags = CameraClearFlags.SolidColor; _cam.backgroundColor = new Color32(0x6b, 0x44, 0x26, 0xff);
            _cam.nearClipPlane = -10; _cam.farClipPlane = 10;
            _cam.allowHDR = false; _cam.allowMSAA = false;   // (as the menu's: no float or multisampled screen to draw into and copy out)
            transform.localPosition = new Vector3(Off + _w / 2f, -_h / 2f, -5f);
            _root = new GameObject("yard world").transform; _root.SetParent(transform.parent, false); _root.localPosition = new Vector3(Off, 0, 0);
            _au = gameObject.AddComponent<AudioSource>(); _au.playOnAwake = false;
            SvgText.Install();
            Load();
            // the loading cover's squishy frames, loading in the background as the page opens (the launch screen's:
            // ~30 MB once all 280 are in, let go in OnDestroy; without it each pop's first frame waits for its file)
            SquishSquad.App.ScreenHost.PreloadPictures(SquishSquad.Ui.Screens.LaunchLoading.AllPictures());
        }

        void OnDestroy()
        {
            EndGame(); ClosePage();
            _loadHost?.Dispose();
            SquishSquad.App.ScreenHost.ForgetPictures(SquishSquad.Ui.Screens.LaunchLoading.Dir);   // (their part is over: ~30 MB)
            if (_root != null) Destroy(_root.gameObject);
        }

        // ---------- saving (the page's yardgames.v1, as it is) ----------
        void Load()
        {
            try { _save = YardSave.Parse(PlayerPrefs.GetString(SaveKey, "{}")); } catch (Exception) { _save = new YardSave(); }
            _muted = PlayerPrefs.GetString(SaveKey + ".mute", "0") == "1";
        }
        // after a game: the realm's copy (its bests and plays) kept on the device
        void SyncSave()
        {
            string s = null;
            try { s = YardJs.Saved(); } catch (Exception) { }
            if (string.IsNullOrEmpty(s)) return;
            _save = YardSave.Parse(s);
            PlayerPrefs.SetString(SaveKey, s);
            PlayerPrefs.Save();
        }

        void Sfx(string n)
        {
            if (_muted || !SquishSquad.Audio.Sfx.EffectsOn) return;
            if (!_clips.TryGetValue(n, out var c)) { c = Resources.Load<AudioClip>("Yard/sfx/" + n); _clips[n] = c; }
            if (c != null) _au.PlayOneShot(c, 0.8f);
        }

        // ---------- pieces ----------
        UiPiece P(string id, int order)
        {
            if (!_p.TryGetValue(id, out var p)) { p = UiPiece.Create(_root, "yard " + id, order); _p[id] = p; }
            p.Visible = true; p.Opacity = 1; p.Order = order; _used.Add(id); return p;
        }
        // (a toast's piece goes with it: each toast has its own)
        void HideUnused()
        {
            List<string> gone = null;
            foreach (var kv in _p)
            {
                if (_used.Contains(kv.Key)) continue;
                if (kv.Key.StartsWith("toast", StringComparison.Ordinal)) (gone ??= new List<string>()).Add(kv.Key); else kv.Value.Visible = false;
            }
            if (gone != null) foreach (var k in gone) { Destroy(_p[k].gameObject); _p.Remove(k); }
        }
        void Show(string id, YardDraw d, int order)
        {
            var p = P(id, order);
            p.SetSvg(d.Svg, (float)(d.W * _gm.G.K), (float)(d.H * _gm.G.K), (float)(d.Margin * _gm.G.K));
            p.Transform = d.M;
            p.Opacity = (float)d.Opacity;
        }

        // ---------- a game ----------
        string _game, _lastPhase; YardGameModel _gm;
        readonly Dictionary<object, Cr> _crs = new Dictionary<object, Cr>();
        readonly Dictionary<string, string> _layerMarkup = new Dictionary<string, string>();
        UiPiece _bg; Texture2D _bgTex;

        sealed class Cr { public GameObject Root, Inner; public CreatureView V; public double S0; public bool Seen; }
        // a rig a game mounted (its host's <svg> on the stand-in), for CreatureView
        sealed class HostRig : IRigFrames, IRigTree
        {
            readonly V _host; readonly RigTreeRing _trees = new RigTreeRing();
            public HostRig(V host) { _host = host; }
            public string FrameAt(float s) => RigThread.Run(() => { var svg = Dom.FirstSvg(_host); return svg.IsNullish ? null : Dom.Serialize(svg); });
            public SvgNode TreeAt(float s) => RigThread.Run(() => { var svg = Dom.FirstSvg(_host); return svg.IsNullish ? null : _trees.Next().Build(svg); });
            public void Play(string move) { }
        }

        void Play(string id)
        {
            EndGame(); ClosePage();
            // the loading cover up first, the game opened under it once it's opaque (UpdateHere's OpenPending): its
            // first tick and draws (Slide & Splash's whole run at once) no longer freeze the page after the tap
            _pendingGame = id;
            ArmCover();
        }
        string _pendingGame;
        void OpenPending()
        {
            string id = _pendingGame; _pendingGame = null;
            bool ok = false;
            try { ok = NativeRig.Tick() && YardJs.Available && YardJs.Open(id, PlayerKey); }
            catch (Exception e) { Debug.LogWarning("[YardScreen] " + id + ": " + e.Message); }
            if (!ok) { Debug.LogWarning("[YardScreen] the yard games can't run"); ClearCover(); OpenPage(); return; }
            _game = id;
            _gm = new YardGameModel(_w / pk, _h / pk);
        }

        void EndGame()
        {
            ClearCover();
            if (_game == null) return;
            try { YardJs.Close(); } catch (Exception) { }
            SyncSave();
            foreach (var c in _crs.Values) if (c.Root != null) Destroy(c.Root);
            _crs.Clear(); _layerMarkup.Clear(); _sprites?.Clear();
            // (2026-11-29) the game's pieces go with it (the layers' runs, the poster, the frame, the HUD and cards): they
            // stayed hidden with their textures, some as big as the frame (~30-60 MB), until the screen closed; the next
            // game makes its own (P)
            foreach (var p in _p.Values) if (p != null) Destroy(p.gameObject);
            _p.Clear(); _runs.Clear(); _defsSeen.Clear(); _defsAll = null; _posterEl = null; _posterInner = null;
            _game = null; _gm = null; _lastPhase = null;
            _down = false; _press = null;
        }

        void DrawGame(double now)
        {
            var g = _gm.G;
            long p0 = SquishSquad.App.PerfLog.Mark();
            var u = YardJs.Ui();
            SquishSquad.App.PerfLog.Add("yard: ui state", p0);
            // a move into the play without a tap seen (a game restarting itself): the cover over it as well (taps on
            // PLAY and the results' buttons arm it in GameInput, earlier)
            if (u.Phase == "play" && (_lastPhase == "intro" || _lastPhase == "result") && !_loadOn) ArmCover();
            // the page's wood behind the frame, the frame and its ring
            Backdrop();
            Show("frame", _gm.Frame(u.Phase == "intro" ? "#24103e" : "#eaf7ff"), O - 5);
            // the intro's poster (its creature a still in it: posterRig)
            var poster = V.Null;
            if (u.Phase == "intro") { var art = YardJs.Art(); poster = art.IsNullish ? V.Null : YardJs.FirstSvg(art); }
            int order = O;
            // (2026-11-29) while the poster is up it covers the stage: every poster's own sky reaches far past the frame (and
            // .yg-ov.yg-intro is opaque under it), and the creatures stand inside the frame. The layers and creatures under it
            // were walked, serialised and drawn every frame unseen; now the layers aren't, and the creatures are switched off
            // (a CreatureView draws nothing while off). The game's own loop runs on as before (NativeRig.Tick).
            if (!poster.IsNullish)
            {
                foreach (var c in _crs.Values) if (c.Root != null) c.Root.SetActive(false);
                _sprites?.EndFrame();
            }
            else DrawStage(g, ref order);
            if (!poster.IsNullish)
            {
                // (2026-11-29) serialised again only while a slot's creature is still being posed: once posterRig has kept its
                // stills nothing changes the poster (it was ~60 KB of markup made and compared every frame of the intro)
                if (!ReferenceEquals(poster.O, _posterEl) || !_posterStill)
                {
                    _posterStill = !YardJs.PosterRigsRunning();
                    _posterInner = Inner(YardJs.Markup(poster)); _posterEl = poster.O;
                }
                var inner = _posterInner;
                var p = P("poster", order++);
                if (!_layerMarkup.TryGetValue("poster", out var last) || !ReferenceEquals(last, inner) && last != inner)
                {
                    _layerMarkup["poster"] = inner;
                    // (the rig's fabric tile: left out, as the poster's still is drawn here as one picture)
                    p.SetSvg(StageSvg("", Grain.Replace(inner, "data-grain=\"")), (float)(780 * g.Su * g.K), (float)(360 * g.Su * g.K), 2);
                    _drewTotal++;
                }
                p.Transform = g.Page * Affine.Translate(g.FX, g.FY);
            }
            // what Unity draws itself: the top bar, the hint, the games' own pills and buttons, the toasts, the cards
            _gm.Held = Held();
            int n = 0;
            long p3 = SquishSquad.App.PerfLog.Mark();
            foreach (var d in _gm.Draw(u, now)) Show(Head(d.Key), d, O + 1000 + n++);
            SquishSquad.App.PerfLog.Add("yard: hud", p3);
            // (the bests kept as soon as the results are up)
            if (u.Phase == "result" && _lastPhase != "result") SyncSave();
            _lastPhase = u.Phase;
        }
        object _posterEl; string _posterInner; bool _posterStill;

        // the game's layers bottom to top: its <svg>s (each cut to the frame, every layer's shared defs in each) and its
        // creature layers (each creature by its depth)
        readonly List<(string markup, string inner)> _defsSeen = new List<(string, string)>(), _defsNow = new List<(string, string)>();
        string _defsAll;
        readonly List<string> _wholeInner = new List<string>();
        readonly Dictionary<int, string[]> _kidsOf = new Dictionary<int, string[]>();
        readonly Dictionary<int, List<V>> _spriteKids = new Dictionary<int, List<V>>();
        readonly HashSet<object> _seen = new HashSet<object>();
        readonly List<object> _gone = new List<object>();
        void DrawStage(YardGeom g, ref int order)
        {
            long p1 = SquishSquad.App.PerfLog.Mark();
            var stage = YardJs.Stage();
            // (pictures that move only where the world moves under a camera: Bounce Up, Slide & Splash; the other games
            // change in place, and walking their layers cost more than it saved)
            bool runs = SquishSquad.App.PerfLab.YardRuns, sprites = runs && SquishSquad.App.PerfLab.YardSprites && (_game == "tramp" || _game == "slide");
            _kidsOf.Clear(); _spriteKids.Clear(); _defsNow.Clear();
            var whole = new Dictionary<int, string>();
            for (int i = 0; i < stage.Count; i++)
            {
                if (YardJs.Tag(stage[i]) != "svg") continue;
                if (sprites)
                {
                    // (the layer's elements, walked by YardSprites; their defs from the <defs> ones, serialised once: the
                    // walk takes the same markup)
                    var cs = YardJs.Children(stage[i]);
                    foreach (var c in cs) if (YardJs.Tag(c) == "defs") { var m = YardJs.Markup(c); (_sprites ??= new YardSprites(_root)).Given(c.O, m); AddDefs(m); }
                    _spriteKids[i] = cs;
                    continue;
                }
                if (runs)
                {
                    // (each top-level child's markup on its own: what changed, LayerRuns; their defs from the <defs> ones)
                    var cs = YardJs.Children(stage[i]); var kids = new string[cs.Count];
                    for (int k = 0; k < cs.Count; k++)
                    {
                        kids[k] = YardJs.Markup(cs[k]);
                        if (kids[k].StartsWith("<defs", StringComparison.Ordinal)) AddDefs(kids[k]);
                    }
                    _kidsOf[i] = kids;
                    continue;
                }
                var inner = Inner(YardJs.Markup(stage[i])); whole[i] = inner; foreach (System.Text.RegularExpressions.Match m in Defs.Matches(inner)) _defsNow.Add((null, m.Groups[1].Value));
            }
            // (2026-11-29) every layer's defs as one string, made again only when one of them changed: the same string as last
            // frame lets YardDefs and YardSprites see it unchanged by reference instead of comparing it each time
            bool same = _defsAll != null && _defsNow.Count == _defsSeen.Count;
            for (int k = 0; same && k < _defsNow.Count; k++) same = ReferenceEquals(_defsNow[k].inner, _defsSeen[k].inner);
            if (!same)
            {
                var defs = new System.Text.StringBuilder();
                foreach (var d in _defsNow) defs.Append(d.inner);
                _defsAll = defs.ToString();
            }
            _defsSeen.Clear(); _defsSeen.AddRange(_defsNow);
            string defsAll = _defsAll;
            SquishSquad.App.PerfLog.Add("yard: layers' markup", p1);
            _seen.Clear();
            long p2 = SquishSquad.App.PerfLog.Mark();
            for (int i = 0; i < stage.Count; i++)
            {
                var el = stage[i];
                if (YardJs.Tag(el) == "svg")
                {
                    if (_spriteKids.TryGetValue(i, out var sk)) { SpriteLayer(i, sk, defsAll, ref order, g); continue; }
                    if (_kidsOf.TryGetValue(i, out var kids)) { LayerRuns(i, kids, defsAll, ref order, g); continue; }
                    if (!whole.TryGetValue(i, out var inner)) continue;
                    string id = "layer" + i, key = inner;
                    var p = P(id, order++);
                    if (!_layerMarkup.TryGetValue(id, out var last) || last != key)
                    {
                        _layerMarkup[id] = key;
                        p.SetSvg(StageSvg(defsAll, inner), (float)(780 * g.Su * g.K), (float)(360 * g.Su * g.K), 2);
                        _drewTotal++;
                    }
                    p.Transform = g.Page * Affine.Translate(g.FX, g.FY);
                    continue;
                }
                if (!YardJs.Has(el, "yg-crl")) continue;
                long pb = SquishSquad.App.PerfLog.Mark();
                var hosts = YardJs.Children(el);
                var byZ = new List<(double z, int k, double[] box)>();
                for (int k = 0; k < hosts.Count; k++) { var b = YardJs.Box(hosts[k]); byZ.Add((b[7], k, b)); }
                byZ.Sort((a, b) => a.z != b.z ? a.z.CompareTo(b.z) : a.k.CompareTo(b.k));
                SquishSquad.App.PerfLog.Add("yard: creature boxes", pb);
                long pp = SquishSquad.App.PerfLog.Mark();
                foreach (var (_, k, box) in byZ) { _seen.Add(hosts[k].O); PlaceCr(hosts[k], box, order++); }
                SquishSquad.App.PerfLog.Add("yard: creatures placed", pp);
            }
            SquishSquad.App.PerfLog.Add("yard: layers + creatures", p2);
            _sprites?.EndFrame();
            _gone.Clear();
            foreach (var key in _crs.Keys) if (!_seen.Contains(key)) _gone.Add(key);
            foreach (var key in _gone) { if (_crs[key].Root != null) Destroy(_crs[key].Root); _crs.Remove(key); }
        }

        // a <defs> child's own defs (its inside): taken again only when its markup changed from the one seen at its place
        // last frame
        void AddDefs(string markup)
        {
            int at = _defsNow.Count;
            if (at < _defsSeen.Count && _defsSeen[at].markup != null && string.Equals(_defsSeen[at].markup, markup, StringComparison.Ordinal)) { _defsNow.Add((markup, _defsSeen[at].inner)); return; }
            var sb = new System.Text.StringBuilder();
            foreach (System.Text.RegularExpressions.Match m in Defs.Matches(markup)) sb.Append(m.Groups[1].Value);
            _defsNow.Add((markup, sb.ToString()));
        }

        static readonly System.Text.RegularExpressions.Regex Defs = new System.Text.RegularExpressions.Regex("<defs>(.*?)</defs>", System.Text.RegularExpressions.RegexOptions.Singleline);
        static readonly System.Text.RegularExpressions.Regex Grain = new System.Text.RegularExpressions.Regex("href=\"shim-canvas:");
        static string Head(string key) { int i = key.IndexOf('|'); return i < 0 ? key : key.Substring(0, i); }
        static string Inner(string svg) { int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal); return a > 0 && b > a ? svg.Substring(a, b - a) : ""; }
        // a stage layer as a piece: 780 x 360 stage units over the frame, cut to its rounded corners
        string StageSvg(string defs, string inner)
        {
            var g = _gm.G;
            return $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{UiSvg.F(780 * g.Su * g.K)}\" height=\"{UiSvg.F(360 * g.Su * g.K)}\" viewBox=\"0 0 780 360\" preserveAspectRatio=\"none\" overflow=\"visible\"><defs>{defs}{_gm.ClipPath("ygFrameClip")}</defs><g clip-path=\"url(#ygFrameClip)\">{inner}</g></svg>";
        }

        // ---- a layer in runs (2026-11-28): a yard game redrew a whole layer every frame for what moved in it (Slide &
        // Splash: 2 of its 1,841 tags, the sled and its shadow; Penalty Kick: a shadow; Hoop Shot: the ball), each time a
        // whole-stage 4x vector render (Slide: ~960 fills, 73-90 ms of the A15's GPU a frame: 11 fps). Its top-level children
        // in order, cut into runs of still ones and moving ones (changed in the last Settle frames), each run a piece of
        // its own over the stage cut to what it draws (UiPiece.Crop), in the layer's order: the still runs are drawn once,
        // a moving run only where its content is. A new list of children (one added, one gone): the whole layer one
        // piece until it settles. PerfLab yardruns=0: one piece a layer, as before.
        // (2026-11-29) a run's piece follows its children, not its place in the list: the pieces were named by position
        // (layer i, run j), so a run starting or stopping (a throw) moved every later, unchanged run onto its neighbour's
        // piece and redrew it. Now a run keeps the piece that showed the same children last frame (unchanged: its markup as
        // it was, not built again); the others take the pieces left over (a new one past them): as many pieces as before.
        sealed class Runs { public string[] Prev; public int[] Changed; public bool[] Now; public readonly List<RunPiece> Pieces = new List<RunPiece>(); }
        sealed class RunPiece { public string Id, Markup; public int A = -1, B = -1, Frame = -1, Was = -1; }
        readonly Dictionary<int, Runs> _runs = new Dictionary<int, Runs>();
        const int Settle = 45, MaxRuns = 9;
        readonly List<(int a, int b, bool moving)> _runList = new List<(int, int, bool)>();
        readonly List<RunPiece> _runPiece = new List<RunPiece>();
        void LayerRuns(int i, string[] kids, string defs, ref int order, YardGeom g)
        {
            int now = Time.frameCount;
            if (!_runs.TryGetValue(i, out var r)) _runs[i] = r = new Runs();
            bool fresh = r.Prev == null || r.Prev.Length != kids.Length;
            if (r.Now == null || r.Now.Length < kids.Length) r.Now = new bool[kids.Length];
            var changed = r.Now; Array.Clear(changed, 0, kids.Length);
            if (fresh)
            {
                r.Changed = new int[kids.Length]; for (int k = 0; k < kids.Length; k++) r.Changed[k] = int.MinValue / 2;
                foreach (var q in r.Pieces) q.A = q.B = -1;   // (other children at those places now)
            }
            else for (int k = 0; k < kids.Length; k++) if (!string.Equals(kids[k], r.Prev[k], StringComparison.Ordinal)) { r.Changed[k] = now; changed[k] = true; }
            r.Prev = kids;
            // the runs: consecutive children all moving or all still (too many: one run)
            var runs = _runList; runs.Clear();
            for (int k = 0; k < kids.Length; k++)
            {
                bool mv = now - r.Changed[k] < Settle;
                if (runs.Count > 0 && runs[runs.Count - 1].moving == mv) runs[runs.Count - 1] = (runs[runs.Count - 1].a, k, mv);
                else runs.Add((k, k, mv));
            }
            if (runs.Count > MaxRuns || fresh) { bool any = false; foreach (var x in runs) any |= x.moving; runs.Clear(); runs.Add((0, kids.Length - 1, any)); }
            // each run's piece: the one that had its children, else one left over
            _runPiece.Clear();
            foreach (var (a, b, _) in runs)
            {
                RunPiece got = null;
                foreach (var q in r.Pieces) if (q.A == a && q.B == b && q.Frame != now) { got = q; break; }
                if (got != null) { got.Was = got.Frame; got.Frame = now; }
                _runPiece.Add(got);
            }
            for (int j = 0; j < runs.Count; j++)
            {
                if (_runPiece[j] != null) continue;
                RunPiece got = null;
                foreach (var q in r.Pieces) if (q.Frame != now) { got = q; break; }
                if (got == null) { got = new RunPiece { Id = "layer" + i + "." + r.Pieces.Count }; r.Pieces.Add(got); }
                got.Was = got.Frame; got.Frame = now; got.A = got.B = -2;   // (its children change: built below)
                _runPiece[j] = got;
            }
            float W = (float)(780 * g.Su * g.K), H = (float)(360 * g.Su * g.K);
            for (int j = 0; j < runs.Count; j++)
            {
                var (a, b, _) = runs[j];
                var q = _runPiece[j];
                // (the same children as last frame and none changed: its markup as it was)
                string markup = null;
                if (q.A == a && q.B == b && q.Was == now - 1 && q.Markup != null)
                {
                    bool any = false; for (int k = a; k <= b; k++) any |= changed[k];
                    if (!any) markup = q.Markup;
                }
                if (markup == null) { var sb = new System.Text.StringBuilder(); for (int k = a; k <= b; k++) sb.Append(kids[k]); markup = sb.ToString(); }
                q.A = a; q.B = b;
                var p = P(q.Id, order++);
                p.Crop = true;
                if (!ReferenceEquals(q.Markup, markup) && q.Markup != markup)
                {
                    q.Markup = markup;
                    p.SetSvg(StageSvg(DefsFor(defs, markup), markup), W, H, 2);
                    _drewTotal++;
                }
                p.Transform = g.Page * Affine.Translate(g.FX, g.FY);
            }
        }

        // ---- a layer as pictures that move (YardSprites, 2026-11-28): Slide & Splash's world under its camera, Bounce Up's
        // clouds and stars; each picture cut to the frame's rounded corners on screen ----
        YardSprites _sprites;
        void SpriteLayer(int i, List<V> kids, string defs, ref int order, YardGeom g)
        {
            _sprites ??= new YardSprites(_root);
            double suk = 780 * g.Su * g.K / 780;
            var layer = g.Page * Affine.Translate(g.FX, g.FY);
            // the frame (the stage's 780 x 360, its corners 26 page px round) in world px
            float k = UiPiece.PxPerDp;
            Vector3 W(Vec2 p) => _root.TransformPoint(new Vector3((float)p.X * k, -(float)p.Y * k, 0));
            var a = W(layer.Apply(new Vec2(0, 0))); var b = W(layer.Apply(new Vec2(780 * suk, 360 * suk)));
            var r = W(layer.Apply(new Vec2(26 / g.Su * suk, 0)));
            var clip = new Vector4(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
            _sprites.Layer(i, kids, defs, DefsFor, ref order, layer, suk, clip, Mathf.Abs(r.x - a.x));
        }

        readonly SquishSquad.Games.Yard.YardDefs _defsCut = new SquishSquad.Games.Yard.YardDefs();
        string DefsFor(string defs, string markup) => _defsCut.For(defs, markup);

        void Backdrop()
        {
            if (_bgTex == null)
            {
                var b = Resources.Load<TextAsset>(YardPageLayout.Root + "bg.jpg");
                if (b != null) { _bgTex = new Texture2D(2, 2, TextureFormat.RGB24, false) { name = "yard bg", hideFlags = HideFlags.HideAndDontSave }; _bgTex.LoadImage(b.bytes, true); Resources.UnloadAsset(b); }
            }
            if (_bg == null) _bg = UiPiece.Create(_root, "yard bg", O - 10);
            _bg.Visible = _bgTex != null;
            if (_bgTex != null) { _bg.SetPicture(_bgTex, _w / pk, _h / pk); _bg.Transform = Affine.Identity; }
        }

        // a creature the game mounted: its host's box (% of the stage), its turn about (ox, oy) % of its box, drawn by
        // CreatureView from its rig's own tree on the stand-in
        void PlaceCr(V host, double[] b, int order)
        {
            var g = _gm.G;
            double unitPx = g.Su * g.K * pk;
            double S = 780 * b[2] / 100, L = 780 * b[0] / 100, T = 360 * b[1] / 100, px = L + b[5] / 100 * S, py = T + b[6] / 100 * S;
            if (!_crs.TryGetValue(host.O, out var o))
            {
                o = new Cr { S0 = Math.Max(10, S) };
                o.Root = new GameObject("yard creature"); o.Root.transform.SetParent(_root, false);
                o.Inner = new GameObject("inner"); o.Inner.transform.SetParent(o.Root.transform, false);
                float s = (float)(o.S0 * unitPx);
                o.V = CreatureView.Create(o.Inner.transform, new HostRig(host), new Rect(0, 0, s, s), order);
                _crs[host.O] = o;
            }
            bool show = b[8] == 0 && b[9] == 0 && S > 0;
            o.Root.SetActive(show); if (!show) return;
            var at = g.Stage.Apply(new Vec2(px, py));
            o.Root.transform.localPosition = new Vector3((float)(at.X * pk), (float)-(at.Y * pk), 0);
            o.Root.transform.localRotation = Quaternion.Euler(0, 0, (float)-b[4]);
            float k = (float)(S / o.S0); o.Root.transform.localScale = new Vector3(k, k, 1);
            o.Inner.transform.localPosition = new Vector3((float)((L - px) / k * unitPx), (float)(-(T - py) / k * unitPx), 0);
            o.V.Order = order;
        }

        // ---------- the loading cover (2026-12-09, the user's request): the launch's loading screen over every move
        // into a game (a card on the page, PLAY on the intro's poster, the results' Play again), until the game under it
        // is really ready: its world's pictures all drawn, and its clock held until then (play begins as the cover
        // fades, not under it). The tap on Slide & Splash's PLAY froze ~1 s on the whole sled run drawn at once, its
        // first moments half-drawn. Driven by that drawing, not a timer: a squishy pops per 10 % on its own ramp, and
        // once the drawing has settled (a few frames with next to no new picture) and it's been up a moment, it fades
        // away. The 6 s cap is the backstop (a world that never stops redrawing still opens, its later draws landing
        // under the fade). Its frames are the launch screen's, preloaded as the page opens (StartHere).
        SquishSquad.App.ScreenHost _loadHost;
        SquishSquad.Ui.Screens.LaunchLoading _load;
        bool _loadOn, _loadLeaving, _ticked;
        double _loadMs, _shown;
        int _drewTotal, _lastDraws, _armDraws, _calm;
        const double CoverMinMs = 700, CoverMaxMs = 6000, CoverRampMs = 1500;

        void ArmCover()
        {
            // a new run of it each time (its pops are scheduled from its own clock); the host and its drawn pieces (the
            // background, the name: Keep) stay, so a second showing draws nothing again
            _load = new SquishSquad.Ui.Screens.LaunchLoading(_w / pk, _h / pk, UnityEngine.Random.Range(0, SquishSquad.Ui.Screens.LoadingTips.Launch.Length));
            _loadOn = true; _loadLeaving = false; _ticked = false; _loadMs = 0; _shown = 0;
            _armDraws = _lastDraws = _drewTotal + (_sprites != null ? _sprites.Drew : 0);
            _calm = 0;
            if (_loadHost == null) _loadHost = new SquishSquad.App.ScreenHost(_root, "yard loading") { BaseOrder = 30000 };   // (over the HUD's O + 1000 + n)
            _loadHost.Shown = true;
        }

        void DriveCover()
        {
            if (!_loadOn) return;
            double ms = _loadMs += Time.unscaledDeltaTime * 1000;
            int draws = _drewTotal + (_sprites != null ? _sprites.Drew : 0);
            // calm: a couple of small redraws a frame still count (an animated detail settling); in the play the
            // realm's clock is held while the cover is up, so the drawn world is still and this always comes
            _calm = draws - _lastDraws <= 2 ? _calm + 1 : 0;
            _lastDraws = draws;
            // ready: the game has run under it, it drew something and has been still a few frames (or nothing was going
            // to be drawn: the poster's alone, drawn on its first frame), and it's been seen a moment; the cap is the backstop
            bool settling = !_ticked ? false : draws != _armDraws ? _calm >= 5 : ms > 900;
            bool ready = (ms >= CoverMinMs && settling) || ms >= CoverMaxMs;
            if (ready) _shown = 1;   // (the rest of the squad pops as it fades)
            else _shown = Math.Max(_shown, Math.Min(0.95, ms / CoverRampMs));
            if (!_loadLeaving) _load.Progress(_shown, ms);   // (scheduled once it's going: the last pops come during the fade, not after)
            if (ready) { _loadLeaving = true; _load.LeaveAt(ms); }   // (fading: the game's touches and its clock go again under it)
            // the realm's clock held while the cover hides the play: the world pre-draws under it, still, and play
            // begins as it fades; the intro and the results run on (the poster's rig poses, the card's buttons live)
            NativeRig.ClockHeld = !_loadLeaving && _lastPhase == "play";
            _loadHost.Show(_load.Pieces(ms));
            if (ready && _load.Over(ms)) { _loadOn = false; _load = null; _loadHost.Shown = false; }
        }

        void ClearCover()
        {
            _loadOn = false; _load = null; _pendingGame = null;
            NativeRig.ClockHeld = false;
            if (_loadHost != null) _loadHost.Shown = false;
        }

        // ---------- the loop ----------
        // (the time it takes, in the [Perf] log: App/PerfLog)
        void Update()
        {
            long perf = SquishSquad.App.PerfLog.Mark();
            try { UpdateHere(); } finally { SquishSquad.App.PerfLog.Add("yard game update", perf); }
        }
        void UpdateHere()
        {
            if (_root == null) return;
            double now = Now;
            _used.Clear();
            if (Input.GetKeyDown(KeyCode.Escape)) { if (_game != null) { Sfx("tap"); EndGame(); OpenPage(); } else { Exit(); return; } }
            if (_game == null)
            {
                PageInput(now);
                if (_game == null && _pendingGame == null) { if (_bg != null) _bg.Visible = false; HideUnused(); DrawPage(now); return; }
            }
            else GameInput();
            // the loading cover just went up (a card's tap, PLAY): its fade-in finishes before the game's first,
            // heaviest tick and draws happen under it
            if (_loadOn && !_ticked && _loadMs < SquishSquad.Ui.Screens.LaunchLoading.FadeInMs) { DriveCover(); return; }
            if (_pendingGame != null) OpenPending();
            if (_game == null) { HideUnused(); DrawPage(now); return; }   // (the game couldn't run: back on the page)
            // the one clock (the game's loop and its creatures), then what it says; while the loading cover hides the
            // play its steps are held (DriveCover's NativeRig.ClockHeld: the world pre-draws behind it, play begins as it fades)
            long pc = SquishSquad.App.PerfLog.Mark();
            if (!NativeRig.Tick()) { EndGame(); OpenPage(); return; }
            _ticked = true;
            foreach (var s in YardJs.Sfx()) Sfx(s);
            if (YardJs.Closed) { EndGame(); OpenPage(); HideUnused(); DrawPage(now); return; }
            SquishSquad.App.PerfLog.Add("yard: tick, sfx, closed", pc);
            DrawGame(now);
            HideUnused();
            DriveCover();
        }
        void Exit() { OnExit?.Invoke(); Destroy(gameObject); }

        // ---------- the game's touches ----------
        // a press on one of Unity's controls (the back orbs, PLAY, the options, the results' buttons, a game's own
        // button) or on the game itself (its input layer, in stage units)
        bool _down; string _press; Vector2 _downAt; double _lx, _ly; bool _moved;
        string Held()
        {
            if (!_down || _press == null || _press == "game") return null;
            if (_press.StartsWith("btn:", StringComparison.Ordinal)) return _press;   // (a game's own button fired on the press: held while the finger stays)
            return !_moved && _gm.Hit(_lx, _ly) == _press ? _press : null;
        }
        void GameInput()
        {
            if (_loadOn && !_loadLeaving) return;   // (the loading cover is up: the game and its buttons wait for it; Escape still works)
            bool down = Input.GetMouseButtonDown(0), up = Input.GetMouseButtonUp(0), held = Input.GetMouseButton(0);
            Vector2 pos = Input.mousePosition;
            if (Input.touchCount > 0) { var t = Input.GetTouch(0); pos = t.position; down = t.phase == TouchPhase.Began; up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled; held = !up; }
            double xdp = pos.x / pk, ydp = (_h - pos.y) / pk;
            var (sx, sy) = _gm.G.ToStage(xdp, ydp);
            if (down)
            {
                _down = true; _moved = false; _downAt = pos; _lx = xdp; _ly = ydp;
                _press = _gm.Hit(xdp, ydp);
                if (_press != null && _press.StartsWith("btn:")) { YardJs.Press(int.Parse(_press.Substring(4))); return; }
                if (_press == null) { _press = "game"; YardJs.Pointer("pointerdown", sx, sy); }
                return;
            }
            if (!_down) return;
            _lx = xdp; _ly = ydp;
            if ((pos - _downAt).magnitude > 10 * pk) _moved = true;
            if (held && !up) { if (_press == "game") YardJs.Pointer("pointermove", sx, sy); return; }
            _down = false;
            var pr = _press; _press = null;
            if (pr == "game") { YardJs.Pointer("pointerup", sx, sy); return; }
            if (pr == null || pr.StartsWith("btn:") || _moved || _gm.Hit(xdp, ydp) != pr) return;
            if (pr == "back") YardJs.Click("back");
            else if (pr == "iback") YardJs.Click("iback");
            else if (pr == "play") { YardJs.Click("play"); ArmCover(); }
            else if (pr.StartsWith("opt:")) YardJs.Click("opt", int.Parse(pr.Substring(4)));
            else if (pr.StartsWith("res:")) YardJs.Click("res", int.Parse(pr.Substring(4)));   // (no cover here: "Yard games" would flash it over the card; a restart's arm is DrawGame's)
        }

        // ---------- the page of the games ----------
        string _player; Func<string, bool> _open; Func<string, string> _need;
        static YardPageLayout _layout;
        YardPageModel _page; CharactersPageView _pv;
        readonly Dictionary<string, string> _crSvg = new Dictionary<string, string>();
        readonly Dictionary<string, string> _opp = new Dictionary<string, string>();
        void OpenPage()
        {
            if (_page != null) return;
            if (_layout == null) { var t = Resources.Load<TextAsset>(YardPageLayout.Root + "yardpage"); if (t == null) return; _layout = JsonUtility.FromJson<YardPageLayout>(t.text); Resources.UnloadAsset(t); }
            UiFont.ReadJson ??= n => Resources.Load<TextAsset>("Fonts/" + n)?.text;
            UiFont.ParseJson ??= j => JsonUtility.FromJson<UiFontData>(j);
            _page = new YardPageModel(_layout, _w, _h)
            {
                Open = id => SquishSquad.App.PerfLab.YardAll || _open == null || _open(id),   // (PerfLab yardall=1: all open, to measure)
                Best = id => _save.Best.TryGetValue(id, out var b) ? b : 0,
                Creature = PosterCreature,
                Scroll = _pageScroll,
            };
            _pv = new CharactersPageView(YardPageLayout.Root, _root, O);
        }
        double _pageScroll;
        void ClosePage() { if (_page != null) _pageScroll = _page.Scroll; _page = null; _pv?.Dispose(); _pv = null; }
        void DrawPage(double now)
        {
            if (_page == null) OpenPage();
            if (_page == null) { Exit(); return; }   // (not exported: tools/unity/house/export-yardpage.mjs)
            _pv.Show(_page.Draw(now));
        }

        // a creature in a poster (yg-intros.js posterRig): the player's rig (the opponent's: one of the yard's pool) posed
        // as the poster says (its ext channels, its yaw), let settle ~0.9 s and kept as a still, in the rig's look 3 (the
        // bold ink line) whatever config/roster's look, as develop draws it. Not the ping-pong paddle on its paw.
        string PosterCreature(string game, int i, bool grey)
        {
            string ck = game + "|" + i + "|" + grey;
            if (_crSvg.TryGetValue(ck, out var done)) return done;
            var g = Array.Find(_layout.games, x => x.id == game); var sl = g.slots[i];
            string key = PlayerKey;
            if (sl.who == "opp")
            {
                if (!_opp.TryGetValue(game, out key)) { var pool = new List<string>(_roster); pool.Remove(PlayerKey); key = pool.Count > 0 ? pool[UnityEngine.Random.Range(0, pool.Count)] : null; _opp[game] = key; }
            }
            string svg = null;
            var rig = key != null ? Rigs.For(key) : null;
            if (rig != null)
            {
                try
                {
                    (rig as NativeRig)?.Look(3);
                    if (rig is IHouseRig hr)
                    {
                        hr.Fidgets(false);
                        var e = new Dictionary<string, double>(); for (int k = 0; k < (sl.poseK?.Length ?? 0); k++) e[sl.poseK[k]] = sl.poseV[k];
                        hr.Ext(e); if (sl.yaw != 0) hr.Yaw(sl.yaw);
                    }
                    for (int f = 0; f <= 9; f++) svg = rig.FrameAt(f * 0.1f);
                }
                catch (Exception) { svg = null; }
                (rig as IDisposable)?.Dispose();
            }
            if (svg != null)
            {
                // the rig's own svg in the slot's box: (-w/2, -0.93 w), w x w
                int a = svg.IndexOf("<svg", StringComparison.Ordinal), b = a >= 0 ? svg.IndexOf('>', a) : -1;
                if (b > a)
                {
                    var head = System.Text.RegularExpressions.Regex.Replace(svg.Substring(a, b - a), "\\s(x|y|width|height|overflow)=\"[^\"]*\"", "");
                    svg = head + $" x=\"{UiSvg.F(-sl.w / 2)}\" y=\"{UiSvg.F(-sl.w * 0.93)}\" width=\"{UiSvg.F(sl.w)}\" height=\"{UiSvg.F(sl.w)}\" overflow=\"visible\"" + svg.Substring(b);
                    if (grey) svg = YardPageModel.Greyed(svg);
                }
                else svg = null;
            }
            _crSvg[ck] = svg;
            return svg;
        }

        // the page's touches: the back orb leaves, a card plays its game (a locked one says what to buy), the row drags
        bool _pDown; string _pHit; YardPageModel.Hit _pKind;
        void PageInput(double now)
        {
            if (_page == null || _loadOn) return;
            bool down = Input.GetMouseButtonDown(0), up = Input.GetMouseButtonUp(0), held = Input.GetMouseButton(0);
            Vector2 pos = Input.mousePosition;
            if (Input.touchCount > 0) { var t = Input.GetTouch(0); pos = t.position; down = t.phase == TouchPhase.Began; up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled; held = !up; }
            double px = pos.x, py = _h - pos.y;
            float wh = Input.mouseScrollDelta.y; if (wh != 0) _page.Wheel(-wh * 100);
            if (down) { _pDown = true; _pKind = _page.HitTest(px, py, out _pHit); _page.Down(px, now); PageHeld(px, py); return; }
            if (!_pDown) return;
            if (held && !up) { _page.Move(px, now); PageHeld(px, py); return; }
            _pDown = false;
            _page.Held = YardPageModel.Hit.None; _page.HeldGame = null;
            if (_page.Up(now)) return;   // (a drag isn't a tap)
            var k = _page.HitTest(px, py, out var id);
            if (k != _pKind || id != _pHit) return;
            if (k == YardPageModel.Hit.Back) { Sfx("tap"); Exit(); return; }
            if (k != YardPageModel.Hit.Card || !NAMES.ContainsKey(id)) return;
            if (!_page.Open(id)) { _page.Toast(_need?.Invoke(id) ?? NAMES[id] + " opens with the Backyard", now); return; }
            Sfx("pop"); Play(id);
        }

        // what's held shrinks while the finger stays on it (not once the row is dragged)
        void PageHeld(double px, double py)
        {
            var on = _page.HitTest(px, py, out var id);
            bool still = _pKind != YardPageModel.Hit.None && on == _pKind && id == _pHit && !_page.Dragged;
            _page.Held = still ? on : YardPageModel.Hit.None; _page.HeldGame = still ? id : null;
        }
    }
}
