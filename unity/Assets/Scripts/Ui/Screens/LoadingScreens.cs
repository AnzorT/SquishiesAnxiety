// Two loading screens of the Unity app's own (2026-11-29, the user's request; the React Native app has neither):
//
//   LaunchLoading  the start-up, instead of the plain launch colour (App/SplashView): the game's own (the background of
//                  the user's picture, SQUISH SQUAD lettered here, ten squishies popping in with a jump and a squishy
//                  landing: see the class); a tip at the bottom, a new one every 3 s.
//   ShopLoading    going into the Shop: a storefront drawn from the game's own art (the wood front, a striped awning
//                  under a gold SHOP sign, two windows, a door with a swinging sign (CLOSED, flipped to OPEN once the
//                  Shop is ready) and warm light, flower boxes,
//                  the pavement); the windows start empty and the real chests (Pet Shop, Fruit, Snack Shack; bigger the
//                  rarer) pop onto their shelves one by one; twinkles on the glass, and a tip.
//
// Each piece is drawn once; the motion is only their transforms and opacities (OPTIMIZATION.md: nothing redrawn per
// frame). Pieces(ms): the screen at `ms` after it came up, w x h dp. No UnityEngine: tools/unity/loading-test draws them.
using System;
using System.Collections.Generic;
using SquishSquad.Screens;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

namespace SquishSquad.Ui.Screens
{
    /// <summary>A loading screen over a screen while that one's pictures are first drawn (Screens/Common/ScreenViewHost
    /// MakeCover): told how far the drawing is, it says when it's done and gone (its own fade-out included).</summary>
    public interface ILoadingCover
    {
        /// <summary>How much of the screen under it is drawn (0..1), at `ms` after it came up.</summary>
        void Progress(double done, double ms);
        List<ScreenPiece> Pieces(double ms);
        /// <summary>Gone (faded out): the host takes it away.</summary>
        bool Over(double ms);
    }

    /// <summary>A loading screen while a screen is left (ScreenViewHost.MakeExitCover): it comes up over the screen; once
    /// it's opaque (Covered) the screen is closed under it, and it plays on over what's under (the menu) until Over.</summary>
    public interface IExitCover
    {
        List<ScreenPiece> Pieces(double ms);
        bool Covered(double ms);
        bool Over(double ms);
    }

    public static class LoadingTips
    {
        public static readonly string[] Launch =
        {
            "Open the daily chest every day to grow your streak",
            "Spin the Daily Spin once a day for coins, gems or a chest",
            "A free chest waits in the Shop every 4 hours",
            "Unlock every pal in a group to open its rainbow chest",
            "Level up to open more rooms in your house",
            "The Backyard unlocks the mini games",
        };

        public static readonly string[] Shop =
        {
            "A free chest waits here every 4 hours",
            "Legendary chests hold only Legendary pals",
            "A pal you already have turns into coins",
            "Claim the Deals streak every day for bigger rewards",
            "Unlock every pal in a group to open its rainbow chest",
        };

        public const double Every = 3000, Fade = 300;

        // "Tip:" in gold and the tip in cream, as Heading home's (MenuView.Heading ShowTip); `shade`: the shadow under it
        public static (string svg, float w, float h) Draw(string tip, string shade)
        {
            var em = new TextStyle { Font = "Nunito_800ExtraBold", Size = 12.5f, Color = "#ffd24a", Shadows = new[] { new Shadow(shade, 0, 1.5f, 0) } };
            var tx = new TextStyle { Font = "Nunito_800ExtraBold", Size = 12.5f, Color = "#fff6e2", Shadows = new[] { new Shadow(shade, 0, 1.5f, 0) } };
            float a = UiSvg.BoxWidth("Tip:", em), sp = UiSvg.BoxWidth(" ", tx), b = UiSvg.BoxWidth(tip, tx), w = a + sp + b, h = UiSvg.LineBox(tx);
            var s = new UiSvg(w, h);
            s.Text("Tip:", 0, 0, em);
            s.Text(tip, a + sp, 0, tx);
            return (s.Markup, w, h);
        }

        /// <summary>The tip pieces at `ms` (the one showing, and the one before it while it fades out), centred, 14 dp
        /// off the bottom; `cache` keeps each tip's markup.</summary>
        public static void Add(List<ScreenPiece> list, string[] tips, int start, double ms, float w, float h, string shade, Dictionary<int, (string, float, float)> cache, Dictionary<int, ScreenPiece> pieces, string id)
        {
            int n = (int)(ms / Every);
            double into = ms - n * Every;
            for (int k = n; k >= Math.Max(0, n - 1); k--)
            {
                // (the old one fades out first, then the new one in: never both at once)
                double half = Fade / 2;
                double op = k == n ? (n == 0 ? 1 : Math.Max(0, Math.Min(1, (into - half) / half))) : 1 - Math.Min(1, into / half);
                if (op <= 0) continue;
                int i = (start + k) % tips.Length;
                if (!cache.TryGetValue(i, out var t)) cache[i] = t = Draw(tips[i], shade);
                var (svg, tw, th) = t;
                // (each tip's piece made once and kept: nothing new each frame, OPTIMIZATION.md)
                if (!pieces.TryGetValue(i, out var piece)) pieces[i] = piece = new ScreenPiece { Id = id + i, Svg = svg, W = tw, H = th, Margin = 4 };
                piece.Opacity = (float)op;
                list.Add(piece.At((float)Math.Round(w / 2 - tw / 2), h - 14 - th));
            }
        }
    }

    public sealed class LaunchLoading
    {
        // The start-up loading screen, the game's own (2026-11-30, the user: not a remake of the picture): its background
        // (the picture's purple glow as a wide oval, rays, dots, twinkling sparkles), the game intro's plush SQUISH SQUAD
        // dropping in letter by letter as it does there (PutLogo), and ten squishies, all facing you, popping in one by
        // one, the middle first: each jumps in frame by frame, the rig's own drawings (Resources/Launch/squad/<key>/<nn>
        // .png, a frame every 48 ms: tools/unity/loading-test sit.mjs POPJUMP=1 LIFT=4 + frames.py): the crouch, the
        // take-off, hands and face up, the fall, the squashed landing, the rebound, stood (the user: three pictures read
        // as pictures put together, the landing most). Each frame is shown as it is (ScreenPiece.Picture: a texture,
        // nothing drawn); the screen moves it as it goes (grown out of a speck, lifted and landed). A shadow under each
        // stays on the ground and shrinks as it rises.
        public const string Dir = "Launch/squad/";
        // each squishy's box (px; its frames share it, feet on its bottom, its first frame standing StandPx tall) and the
        // x of its middle in the box; left to right (tools/unity/loading-test frames.py prints these)
        const float StandPx = 380;
        static readonly (string key, float w, float h, float mid)[] Squad =
        {
            ("boba", 383, 482, 192), ("scoop", 306, 440, 152), ("frybo", 424, 485, 212), ("peachy", 493, 498, 247), ("mittens", 405, 475, 183),
            ("berri", 492, 485, 247), ("biscuit", 518, 490, 259), ("kiwi", 532, 483, 267), ("pina", 367, 479, 184), ("mochi", 499, 474, 249),
        };
        // each frame's Resources path, made once
        static readonly string[][] FramePath = MakePaths();
        static string[][] MakePaths()
        {
            var a = new string[10][];
            for (int i = 0; i < 10; i++) { a[i] = new string[Frames]; for (int f = 0; f < Frames; f++) a[i][f] = Dir + Squad[i].key + "/" + f.ToString("00"); }
            return a;
        }
        /// <summary>Every frame's Resources path (App/SplashView loads them all in the background as it starts).</summary>
        public static IEnumerable<string> AllPictures() { foreach (var p in FramePath) foreach (var f in p) yield return f; }
        // the order they pop in: from the middle out, a side at a time
        static readonly int[] PopOrder = { 4, 5, 3, 6, 2, 7, 1, 8, 0, 9 };
        // the pop (ms from its start): the rig's frames, one every FrameMs (Frames of them: sit.mjs's snapshots every 3
        // of its 16 ms steps) from its take-off (Skip: its crouch left out, the user: the jump starts as it pops up, not
        // once it has grown), all done by Done; the screen's own motion on them, from the first moment: grown out of a
        // speck over GrowMs while it rises, lifted from LiftFrom, the top at LiftTop, landed at LiftEnd (the rig's squash
        // keyframe, 760 ms of its time, comes just after). One starts every Every.
        public const double First = 900, Every = 170, FrameMs = 48, Skip = 144, GrowMs = 260, LiftFrom = 0, LiftTop = 300, LiftEnd = 600;
        public const int Frames = 28;
        public const double Done = FrameMs * Frames - Skip;
        static readonly (float at, string c)[] Glow = { (0, "#f68ed9"), (0.24f, "#ed73d0"), (0.42f, "#d256d4"), (0.56f, "#c84ad8"), (0.68f, "#a531c6"), (0.82f, "#7c32b1"), (1, "#4a1580") };
        public const string Shade = "#3a0d5a";

        readonly float _w, _h;
        readonly int _tipStart;
        string _bg, _spark, _shadow;
        readonly List<ScreenPiece> _list = new List<ScreenPiece>();
        readonly Dictionary<string, ScreenPiece> _pool = new Dictionary<string, ScreenPiece>();
        readonly Dictionary<int, (string, float, float)> _tips = new Dictionary<int, (string, float, float)>();
        readonly Dictionary<int, ScreenPiece> _tipPieces = new Dictionary<int, ScreenPiece>();
        static readonly string[] SparkIds = { "launch-spark0", "launch-spark1", "launch-spark2", "launch-spark3", "launch-spark4", "launch-spark5", "launch-spark6" };
        readonly string[][] _ids = new string[10][];

        public LaunchLoading(float w, float h, int tipStart)
        {
            _w = w; _h = h; _tipStart = tipStart;
            SquishSquad.Audio.Snd.Preload(SoundNames);
            for (int i = 0; i < Squad.Length; i++) _ids[i] = new[] { "launch-" + Squad[i].key, null, null, "launch-" + Squad[i].key + "-shadow" };
        }

        static string F(double v) => UiSvg.F(v);
        static double Clamp01(double x) => x < 0 ? 0 : x > 1 ? 1 : x;
        static double EaseOut(double t) => 1 - (1 - t) * (1 - t);
        static double EaseIn(double t) => t * t;
        static double EaseOutBack(double t) { const double c1 = 2.2, c3 = c1 + 1; return 1 + c3 * Math.Pow(t - 1, 3) + c1 * Math.Pow(t - 1, 2); }

        ScreenPiece Put(string id, string svg, float w, float h, float margin, float opacity, Affine m)
        {
            if (!_pool.TryGetValue(id, out var p)) _pool[id] = p = new ScreenPiece { Id = id };
            p.Svg = svg; p.W = w; p.H = h; p.Margin = margin; p.Opacity = opacity; p.Transform = m; p.Picture = null; p.Keep = false;
            _list.Add(p);
            return p;
        }

        // ---- driven by the loading (the user, 2026-11-30): the k-th squishy to come (PopOrder) pops in once k/10 of the
        // loading is done (Progress; the user: each its 10 %), at least Every after the one before (one at a time); once
        // all ten have landed and the loading is done, it holds for Hold and fades to black over FadeMs (Over). Not
        // driven (loading-test's stills and videos): First, then one every Every.
        public const double Earliest = 0, Hold = 300, FadeMs = 600, FadeInMs = 300;
        readonly double[] _at = new double[10];
        bool _driven;
        int _next;
        double _last = double.NegativeInfinity;
        int _frame;
        /// <summary>Whether Pieces fades its own pieces (false: loading-test lays the whole picture over black itself).</summary>
        public bool FadeInPieces = true;

        public void Progress(double done, double ms)
        {
            if (!_driven) { _driven = true; for (int i = 0; i < _at.Length; i++) _at[i] = double.NaN; }
            while (_next < PopOrder.Length && done + 1e-9 >= (_next + 1.0) / PopOrder.Length)
            {
                double at = Math.Max(Math.Max(ms, Earliest), _last + Every);
                _at[PopOrder[_next++]] = at;
                _last = at;
            }
        }

        bool AllIn => _driven && _next >= PopOrder.Length;
        // the end (the user, 2026-11-30: not through black, the game itself under it, as the Shop's): once all ten have
        // landed and the loading is done, and Hold after, it's time to go (ReadyToGo: the app puts the next screen up,
        // under it); it fades away over that from LeaveAt's moment (Leave) and is Over when gone
        double _leaveAt = double.NaN;
        public bool ReadyToGo(double ms) => AllIn && ms >= _last + Done + Hold;
        /// <summary>The next screen is up under it: fades away from `ms`.</summary>
        public void LeaveAt(double ms) { if (double.IsNaN(_leaveAt)) _leaveAt = ms; }
        double FadeFrom => double.IsNaN(_leaveAt) ? double.PositiveInfinity : _leaveAt;
        public bool Over(double ms) => !double.IsNaN(_leaveAt) && ms >= _leaveAt + FadeMs;
        /// <summary>How much of the screen shows at `ms`: 1, then down to 0 (eased) once it's over.</summary>
        public double Shown(double ms)
        {
            // in from black over FadeInMs (the app opens on black: the user, 2026-11-30), out to it once it's over
            double a = Clamp01(ms / FadeInMs); a = a * a * (3 - 2 * a);
            if (ms <= FadeFrom) return a;
            double x = Clamp01((ms - FadeFrom) / FadeMs);
            return a * (1 - x * x * (3 - 2 * x));
        }
        /// <summary>How many squishies have started popping in by `ms` (loading-test's videos).</summary>
        public int In(double ms) { int n = 0; for (int i = 0; i < Squad.Length; i++) if (!double.IsNaN(StartAt(i)) && StartAt(i) <= ms) n++; return n; }

        /// <summary>When squishy `i` (left to right) starts popping in (NaN: not yet known).</summary>
        double StartAt(int i) => _driven ? _at[i] : StartOf(i);
        public static double StartOf(int i) { for (int r = 0; r < PopOrder.Length; r++) if (PopOrder[r] == i) return First + r * Every; return First; }

        public List<ScreenPiece> Pieces(double ms)
        {
            _list.Clear();
            _frame++;
            _bg ??= Background(_w, _h);
            // (the same markup every launch for a screen width: kept on the device after the first, OPTIMIZATION.md)
            Put("launch-bg", _bg, _w, _h, 0, 1, Affine.Identity).Keep = true;

            // sparkles (the picture's four-pointed stars), each twinkling on its own beat
            _spark ??= "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"20\" height=\"20\"><path fill=\"#fffbe8\" d=\"M10 0Q11.2 8.8 20 10Q11.2 11.2 10 20Q8.8 11.2 0 10Q8.8 8.8 10 0Z\"/></svg>";
            for (int i = 0; i < Sparks.Length; i++)
            {
                var (fx, fy, k) = Sparks[i];
                double p = ((ms + i * 370) % 1800) / 1800, tw = 0.55 + 0.45 * Math.Sin(2 * Math.PI * p);
                Put(SparkIds[i], _spark, 20, 20, 1, (float)(0.5 + 0.5 * tw), Affine.Translate(_w * fx, _h * fy) * Affine.ScaleBy(k * tw, k * tw) * Affine.Translate(-10, -10));
            }

            // the layout: the name and the squad centred together over the tip
            float margin = 12, slot = (_w - 2 * margin) / Squad.Length;
            float baseH = Math.Min(136, slot * 1.7f), gap = Math.Max(30, _h * 0.12f);
            float tk = Math.Min(_w * 0.84f / LogoW, _h * 0.27f / LogoH), tw0 = LogoW * tk, th = LogoH * tk;
            float group = th + gap + baseH, ty = Math.Max(8, (_h - 36 - group) / 2), feet = ty + group;
            PutLogo(ms, _w / 2 - tw0 / 2, ty, tk);

            // the squad: shadows first, then the squishies (the middle ones over their neighbours)
            _shadow ??= "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"20\"><defs><radialGradient id=\"sh\"><stop offset=\"0\" stop-color=\"#2a0a45\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#2a0a45\" stop-opacity=\"0\"/></radialGradient></defs><ellipse cx=\"50\" cy=\"10\" rx=\"50\" ry=\"10\" fill=\"url(#sh)\"/></svg>";
            float pk = baseH / StandPx;
            // (a jump that stays under the name; the pictures were posed with next to none of the rig's own lift)
            float jump = baseH * 0.3f;
            for (int pass = 0; pass < 2; pass++)
                for (int o = 0; o < Squad.Length; o++)
                {
                    int i = pass == 0 ? o : DrawOrder[o];
                    var (key, pw, ph, mid) = Squad[i];
                    float x = margin + slot * (i + 0.5f), W = pw * pk, H = ph * pk, cx = mid * pk;
                    double start = StartAt(i);
                    double t = double.IsNaN(start) ? -1e9 : ms - start;
                    if (t <= 0) continue;
                    if (pass == 1) Sounds(i, t);
                    // the jump, frame by frame (the rig's own drawings, a frame every FrameMs from its take-off: hands and face
                    // up, the fall, the squashed landing, the rebound, stood), the screen moving it as it goes, from the
                    // moment it pops up: grown out of a speck while it rises, lifted from LiftFrom to the top at LiftTop and
                    // down by LiftEnd (the rig's landing squash just after), then breathing a little once stood
                    int fi = Math.Min(Frames - 1, (int)((t + Skip) / FrameMs));
                    double scale = Math.Max(0.03, EaseOutBack(Math.Pow(Clamp01(t / GrowMs), 1.4)));
                    double lift = t < LiftFrom ? 0 : t < LiftTop ? jump * EaseOut((t - LiftFrom) / (LiftTop - LiftFrom)) : t < LiftEnd ? jump * (1 - EaseIn((t - LiftTop) / (LiftEnd - LiftTop))) : 0;
                    double sx = 1, sy = 1;
                    if (t > Done) { double br = Math.Sin(2 * Math.PI * ((t - Done) / 2600 + i * 0.13)); sy = 1 + 0.012 * br; sx = 1 - 0.008 * br; }
                    if (pass == 0)
                    {
                        // the shadow on the ground: smaller and fainter the higher it is
                        double hgt = jump > 0 ? lift / jump : 0, sw = W * 0.62 * (1 - 0.45 * hgt) * Math.Min(1, scale);
                        Put(_ids[i][3], _shadow, 100, 20, 0, (float)(0.9 - 0.5 * hgt), Affine.Translate(x, feet) * Affine.ScaleBy(sw / 100, sw / 100 * 0.9) * Affine.Translate(-50, -10));
                        continue;
                    }
                    // (a picture shown as it is: Picture, not an SVG; grown about its feet)
                    var m = Affine.Translate(x, feet - lift) * Affine.ScaleBy(scale * sx, scale * sy) * Affine.Translate(-cx, -H);
                    var pc = Put(_ids[i][0], null, W, H, 0, 1, m);
                    pc.Picture = FramePath[i][fi];
                }

            LoadingTips.Add(_list, LoadingTips.Launch, _tipStart, ms, _w, _h, Shade, _tips, _tipPieces, "launch-tip");
            if (FadeInPieces && (ms < FadeInMs || ms > FadeFrom))
            {
                float f = (float)Shown(ms);
                foreach (var p in _list) p.Opacity *= f;
            }
            return _list;
        }

        // ---- the sound (the user, 2026-11-30): each squishy pops in with Squish Sort's deal pop (fs_pop); its pitch moves
        // gradually, the first ones nearly the same and a little more towards the end, only slightly higher by the last
        // (PopRate: 1.0 to 1.18). No sound for the landing (the user: the pop is enough). Loaded when the screen is made,
        // so the first doesn't wait for its file.
        public const string PopSound = "fs_pop";
        static readonly string[] SoundNames = { PopSound };
        readonly bool[] _popped = new bool[10];

        /// <summary>The k-th pop's pitch (0..9): 1.0, easing up to 1.18 by the last.</summary>
        public static double PopRate(int k) => 1.0 + 0.18 * Math.Pow(k / 9.0, 1.6);

        void Sounds(int i, double t)
        {
            int rank = Array.IndexOf(PopOrder, i);
            if (!_popped[i]) { _popped[i] = true; SquishSquad.Audio.Snd.Play(PopSound, 0, PopRate(rank)); }
        }

        static readonly (float, float, float)[] Sparks = { (0.06f, 0.1f, 1.1f), (0.94f, 0.12f, 1.2f), (0.17f, 0.42f, 0.7f), (0.83f, 0.4f, 0.8f), (0.03f, 0.5f, 0.6f), (0.97f, 0.55f, 0.65f), (0.5f, 0.03f, 0.6f) };
        // the squishies drawn outside in, so the middle ones are on top
        static readonly int[] DrawOrder = { 0, 9, 1, 8, 2, 7, 3, 6, 4, 5 };

        // ---- SQUISH SQUAD: the game intro's plush logo (the user, 2026-11-30: its style), its letters and their drop --
        // Resources/Intro/logo/<i>.png, placed as Resources/Intro/intro.json's "logo" has them (`at`: the top-left in
        // the intro's overlay units, 852 x 393; `size` in px, LogoPx a unit), dropping in as the intro drops them
        // (MenuView.Intro DrawLogo: each 80 ms after the one before, bounceOut over 720 ms from 190 units up, squashed as
        // it lands, then bobbing and rocking a little).
        static readonly (float x, float y, float w, float h)[] Logo =
        {
            (121.175f, 41.1194f, 156, 217), (167.025f, 41.1194f, 209, 217), (233.9806f, 42.2111f, 180, 214), (292.2028f, 42.2111f, 83, 212),
            (312.9444f, 41.1194f, 156, 217), (360.25f, 42.2111f, 173, 212), (434.8472f, 41.1194f, 156, 217), (481.0611f, 41.1194f, 209, 217),
            (548.0167f, 42.2111f, 180, 214), (604.4194f, 42.2111f, 197, 214), (665.9167f, 42.2111f, 178, 212),
        };
        const float LogoPx = 1080f / 393f;
        public const double LogoAt = 150, LetterEvery = 80, LetterMs = 720;
        static readonly string[] LetterIds = { "launch-l0", "launch-l1", "launch-l2", "launch-l3", "launch-l4", "launch-l5", "launch-l6", "launch-l7", "launch-l8", "launch-l9", "launch-l10" };
        readonly string[] _letters = new string[11];
        static float LogoW => Logo[Logo.Length - 1].x + Logo[Logo.Length - 1].w / LogoPx - Logo[0].x;
        static float LogoH { get { float h = 0; foreach (var l in Logo) h = Math.Max(h, l.y - Logo[0].y + l.h / LogoPx); return h; } }

        static double BounceOut(double t)
        {
            const double n = 7.5625, d = 2.75;
            if (t < 1 / d) return n * t * t;
            if (t < 2 / d) { t -= 1.5 / d; return n * t * t + 0.75; }
            if (t < 2.5 / d) { t -= 2.25 / d; return n * t * t + 0.9375; }
            t -= 2.625 / d; return n * t * t + 0.984375;
        }

        // the letters at `ms`: logo units * `k` dp, its top-left at (x0, y0)
        void PutLogo(double ms, float x0, float y0, float k)
        {
            double now = ms - LogoAt;
            for (int j = 0; j < Logo.Length; j++)
            {
                var (lx, ly, pw, ph) = Logo[j];
                float W = pw / LogoPx * k, H = ph / LogoPx * k;
                if (_letters[j] == null) { var sv = new UiSvg(W, H); sv.Image("Intro/logo/" + j, 0, 0, W, H); _letters[j] = sv.Markup; }
                double u = Clamp01((now - j * LetterEvery) / LetterMs);
                double y = -190 * (1 - BounceOut(u)), land = u > 0.36 && u < 0.62 ? Math.Sin((u - 0.36) / 0.26 * Math.PI) : 0;
                double idle = u >= 1 ? Math.Sin(now / 380 + j * 0.7) * 2.2 : 0, rot = u >= 1 ? Math.Sin(now / 520 + j) * 2 : 0;
                // (pivoting at its bottom middle; drawn ahead from its first frame, off until its drop starts)
                var m = Affine.Translate(x0 + (lx - Logo[0].x) * k + W / 2, y0 + (ly - Logo[0].y) * k + H + (y + idle) * k)
                    * Affine.Rotate(rot) * Affine.ScaleBy(1 + 0.16 * land, 1 - 0.2 * land) * Affine.Translate(-W / 2, -H);
                if (now - j * LetterEvery < -300) continue;   // (drawn ahead, off, from 300 ms before its drop)
                Put(LetterIds[j], _letters[j], W, H, 2, now - j * LetterEvery >= 0 ? 1 : 0, m);
            }
        }

        // the glow (an oval radial gradient over the whole screen: objectBoundingBox units stretch it with the box),
        // faint rays from its middle, the dot grid
        static string Background(float w, float h)
        {
            var s = new UiSvg(w, h);
            float cx = w / 2, cy = h * 0.46f;
            var g = new System.Text.StringBuilder("<radialGradient id=\"lg\" cx=\"50%\" cy=\"46%\" r=\"62%\">");
            foreach (var (at, c) in Glow) g.Append($"<stop offset=\"{F(at)}\" stop-color=\"{c}\"/>");
            s.Def(g.Append("</radialGradient>").ToString());
            s.Raw($"<rect x=\"0\" y=\"0\" width=\"{F(w)}\" height=\"{F(h)}\" fill=\"url(#lg)\"/>");
            double L = Math.Sqrt(w * w + h * h);
            var rays = new System.Text.StringBuilder("<path fill=\"#ffffff\" fill-opacity=\"0.05\" d=\"");
            for (int i = 0; i < 32; i += 2)
            {
                double a0 = 2 * Math.PI * i / 32, a1 = 2 * Math.PI * (i + 1) / 32;
                rays.Append($"M{F(cx)} {F(cy)}L{F(cx + L * Math.Cos(a0))} {F(cy + L * Math.Sin(a0))}L{F(cx + L * Math.Cos(a1))} {F(cy + L * Math.Sin(a1))}Z");
            }
            s.Raw(rays.Append("\"/>").ToString());
            float step = 13;
            var dots = new System.Text.StringBuilder("<g fill=\"#ffffff\" fill-opacity=\"0.12\">");
            for (float y = step / 2; y < h; y += step)
                for (float x = step / 2; x < w; x += step)
                    dots.Append($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"1.4\"/>");
            s.Raw(dots.Append("</g>").ToString());
            return s.Markup;
        }
    }

    public sealed class ShopLoading : ILoadingCover, IExitCover
    {
        // what the windows show (the user, 2026-11-29): only chests (no squishies for now), only Pet Shop's, Fruit's and
        // Snack Shack's (480 x 400), every rarity; per window, per shelf, left to right (null: none, the top shelf's middle,
        // behind the window's bar). They start out empty and pop in one by one (Pop).
        static readonly string[][][] Shelves =
        {
            new[] { new[] { "pet-common", "fruit-legendary", null, "snack-rare", "pet-epic" }, new[] { "fruit-common", "snack-epic", "pet-legendary", "fruit-rare", "snack-common" } },
            new[] { new[] { "pet-rare", "snack-legendary", null, "fruit-epic", "snack-common" }, new[] { "fruit-common", "pet-epic", "fruit-legendary", "snack-rare", "pet-common" } },
        };
        // a common chest at its own size (as it was) times Bigger (the user, 2026-12-05: "increase the chests sizes by
        // 7%"), the others bigger by rarity. (Their pictures are imported at their own size, trilinear, RGBA32 / ASTC 4x4,
        // as the chest-art-quality branch imports the Shop's: on Unity's defaults, squeezed to 512 x 512 and compressed,
        // they looked low in detail, the user, 2026-12-05.)
        const float Bigger = 1.07f;
        static float SizeOf(string chest) => Bigger * (chest.EndsWith("legendary") ? 1.4f : chest.EndsWith("epic") ? 1.26f : chest.EndsWith("rare") ? 1.13f : 1);
        // the pop: each chest grows from a speck over PopMs with a little overshoot (easeOutBack). Not told (loading-test's
        // videos): FirstPop, then one every PopEvery. Over the Shop (the user, 2026-11-30): chest k of n pops in once k/n
        // of the Shop is drawn (Progress), and (the user, 2026-12-05, as the treasure vault's coin: a fast load plays the
        // regular animation as it is, and the last ones never rush in) no sooner than FirstPop nor PopEvery after the one
        // before it (it was 60 ms after: a Shop drawn fast, or a slow start then a fast end, sent the rest in at twice the
        // pace); once all are in and the Shop is drawn, it holds for Hold, then fades away over FadeMs, eased (the user,
        // 2026-11-30: a gentle fade, 0.3 s read as a flash).
        public const double FirstPop = 250, PopEvery = 110, PopMs = 420, Hold = 250, FadeMs = 600;
        /// <summary>Whether Pieces fades its own pieces out (false: loading-test fades the whole picture itself).</summary>
        public bool FadeInPieces = true;
        bool _driven;
        double _lastAt = FirstPop - PopEvery;
        static readonly string[] Twinkles = { "Shop/img/twinkle-0", "Shop/img/twinkle-1", "Shop/img/twinkle-2" };
        public const string Shade = "#3a2210";

        // the storefront's lines (dp; the screen's width varies, its height is 384)
        const float SkyH = 56, BeamH = 12, AwnTop = SkyH + BeamH, AwnH = 46, Scallop = 16, Ground = 334;
        const float DoorW = 118, DoorTop = 156, WinTop = 154, WinBottom = 300;

        readonly float _w, _h;
        readonly int _tipStart;
        string _front, _open, _glow;
        readonly string[] _glass = new string[2];
        List<Chest> _chests;
        Chest[] _byRank;
        int _next, _frame;
        float _lx, _rx, _ww;
        (float x, float y)[] _spots;
        // the pieces, made once and kept; the list handed out each frame, reused (OPTIMIZATION.md: nothing new a frame)
        readonly List<ScreenPiece> _list = new List<ScreenPiece>();
        readonly Dictionary<string, ScreenPiece> _pool = new Dictionary<string, ScreenPiece>();
        readonly Dictionary<int, ScreenPiece> _tipPieces = new Dictionary<int, ScreenPiece>();
        static readonly string[] TwinkleIds = { "shop-load-tw0", "shop-load-tw1", "shop-load-tw2" }, GlassIds = { "shop-load-glass0", "shop-load-glass1" };
        // chests not popped yet are drawn ahead, PreDraw a frame (at opacity 0: switched off), so a pop never draws
        const int PreDraw = 2;

        void Ensure()
        {
            if (_chests != null) return;
            _chests = Layout(_w);
            _byRank = new Chest[_chests.Count];
            foreach (var c in _chests) _byRank[c.Rank] = c;
            (_lx, _rx, _ww) = Windows(_w);
            _spots = new[] { (_lx + _ww * 0.78f, WinTop + 22f), (_rx + _ww * 0.2f, WinTop + 40f), (_rx + _ww * 0.85f, WinTop + 96f) };
        }

        ScreenPiece Put(string id, string svg, float w, float h, float margin, float opacity, Affine m)
        {
            if (!_pool.TryGetValue(id, out var p)) _pool[id] = p = new ScreenPiece { Id = id };
            p.Svg = svg; p.W = w; p.H = h; p.Margin = margin; p.Opacity = opacity; p.Transform = m;
            _list.Add(p);
            return p;
        }
        sealed class Chest { public string Id, Svg; public float X, Bottom, W, H; public double At; public int Rank; public bool In, Out; }

        // ---- the sounds (the user, 2026-11-30): each chest popping in plays Squish Sort's deal pop (fs_pop), a little
        // higher each time, as Sort's deal does (SfxRates.SortDeal); each shrinking away the game's closing pop
        // (popClose), a little lower each time. Loaded when the cover is made, so the first doesn't wait for its file.
        public const string PopIn = "fs_pop", PopOut = "popClose";
        static readonly string[] Sounds = { PopIn, PopOut, "swoosh" };
        public static double PopInRate(int k, int n) => 0.9 + 0.6 * k / Math.Max(1, n - 1);     // 0.9 .. 1.5
        public static double PopOutRate(int k, int n) => 1.3 - 0.55 * k / Math.Max(1, n - 1);   // 1.3 .. 0.75

        public void Progress(double done, double ms)
        {
            Ensure();
            if (!_driven)
            {
                _driven = true;
                foreach (var c in _chests) c.At = double.NaN;
                _next = 0;
            }
            // (in pop order, the next one waiting: no sorting, nothing made, OPTIMIZATION.md)
            int n = _byRank.Length;
            while (_next < n && done + 1e-9 >= (_next + 1.0) / n)
            {
                var c = _byRank[_next++];
                c.At = Math.Max(ms, _lastAt + PopEvery);
                _lastAt = c.At;
            }
        }

        /// <summary>How many chests have started popping in by `ms` (loading-test's videos).</summary>
        public int ChestsIn(double ms) { int n = 0; if (_chests != null) foreach (var c in _chests) if (!double.IsNaN(c.At) && c.At <= ms) n++; return n; }

        bool AllIn => _driven ? _next >= _byRank.Length : _chests != null;
        // the way in: once the last chest has landed (the Shop drawn), the sign flips from CLOSED to OPEN, then the hold
        double LastIn => _driven ? _lastAt : _byRank[_byRank.Length - 1].At;
        double EnterFlipAt => AllIn ? LastIn + PopMs + 80 : double.NaN;
        double FadeFrom => EnterFlipAt + FlipMs + Hold;
        public bool Over(double ms) => _driven && AllIn && ms >= FadeFrom + FadeMs;

        /// <summary>How much of the cover shows at `ms`: 1 until it fades, then down to 0 (ease in and out).</summary>
        public double Shown(double ms)
        {
            if (!_driven || !AllIn || ms <= FadeFrom) return 1;
            double x = Math.Min(1, (ms - FadeFrom) / FadeMs);
            return 1 - x * x * (3 - 2 * x);
        }

        static double EaseOutBack(double t) { const double c1 = 1.70158, c3 = c1 + 1; return 1 + c3 * Math.Pow(t - 1, 3) + c1 * Math.Pow(t - 1, 2); }

        // where each chest stands (centre x, its bottom on the shelf, its size) and when it pops in: the windows' slots in
        // a mixed order (left and right taking turns, never two neighbours one after the other)
        static List<Chest> Layout(float w)
        {
            var list = new List<Chest>();
            var (lx, rx, ww) = Windows(w);
            foreach (var (x, side) in new[] { (lx, 0), (rx, 1) })
            {
                var (gx, gy, gw, gh, shelf1, shelf2) = Glass(x, ww);
                int slots = Math.Max(3, Math.Min(5, (int)(gw / 50)));
                float step = gw / slots, baseW = Math.Min(step * 0.96f, 52);
                foreach (var (sy, row) in new[] { (shelf1, 0), (shelf2, 1) })
                    for (int i = 0; i < slots; i++)
                    {
                        string name = Shelves[side][row][slots == 5 ? i : (int)Math.Round(i * 4.0 / (slots - 1))];
                        if (name == null) continue;
                        float cw = baseW * SizeOf(name), ch = cw * 400 / 480;
                        var sv = new UiSvg(cw, ch);
                        sv.Image("Shop/img/gc/" + name + "-grow", 0, 0, cw, ch, "xMidYMid meet");
                        list.Add(new Chest { Id = $"shop-load-chest{side}{row}{i}", Svg = sv.Markup, X = gx + step * (i + 0.5f), Bottom = sy + 4, W = cw, H = ch });
                    }
            }
            // the order: a fixed shuffle, so no two neighbours come one after the other
            var order = new List<int>();
            for (int i = 0; i < list.Count; i++) order.Add(i);
            order.Sort((a, b) => ((a * 7 + 3) % 11).CompareTo((b * 7 + 3) % 11) != 0 ? ((a * 7 + 3) % 11).CompareTo((b * 7 + 3) % 11) : a.CompareTo(b));
            for (int k = 0; k < order.Count; k++) { list[order[k]].Rank = k; list[order[k]].At = FirstPop + k * PopEvery; }
            return list;
        }

        // a window's glass (inside its frame) and its two shelves' tops
        static (float gx, float gy, float gw, float gh, float shelf1, float shelf2) Glass(float x, float ww)
        {
            const float f = 9;
            float gx = x + f, gy = WinTop + f, gw = ww - 2 * f, gh = WinBottom - WinTop - 2 * f;
            return (gx, gy, gw, gh, gy + gh * 0.5f, gy + gh - 4);
        }

        // a window's glass shine, over the chests: a piece the glass's size (not the screen's: OPTIMIZATION.md, a picture
        // as small as its content), at (gx, gy)
        static string Shine(float gw, float gh)
        {
            var s = new UiSvg(gw, gh);
            var c = s.NewId("wg");
            s.Def($"<clipPath id=\"{c}\"><rect x=\"0\" y=\"0\" width=\"{F(gw)}\" height=\"{F(gh)}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{c})\"");
            s.Raw($"<path fill=\"#ffffff\" fill-opacity=\"0.28\" d=\"M{F(gw * 0.1)} 0h26l-{F(gh * 0.6)} {F(gh)}h-26zM{F(gw * 0.1 + 40)} 0h10l-{F(gh * 0.6)} {F(gh)}h-10z\"/>");
            s.Close();
            return s.Markup;
        }
        readonly string[] _tw = new string[3];
        readonly Dictionary<int, (string, float, float)> _tips = new Dictionary<int, (string, float, float)>();

        public ShopLoading(float w, float h, int tipStart, bool leaving = false)
        {
            _w = w; _h = h; _tipStart = tipStart; _leaving = leaving;
            SquishSquad.Audio.Snd.Preload(Sounds);
        }

        // ---- leaving the Shop (the user, 2026-11-30): the storefront fades in over the Shop with every chest on its
        // shelf (InMs; the Shop closes under it then); the chests shrink away one by one, the last to come in the first to
        // go (from ShrinkFrom, one every ShrinkEvery, each over ShrinkMs: a little swell, then down to nothing); the OPEN
        // sign flips over to CLOSED (FlipMs, SignPieces); a moment (FlipHold), and it fades away over FadeMs onto the menu.
        public const double InMs = 250, ShrinkFrom = 320, ShrinkEvery = 45, ShrinkMs = 260, FlipHold = 300;
        // the sign's flip (both ways): lifted a little as if taken in a hand (FlipLift), turned over (FlipTurn: the
        // board narrows to its edge, tilting as it turns, and the other side widens out of it; a swoosh), set back down
        // (FlipLand), then swinging on its nail and settling (FlipSwing: a swing that dies away)
        public const double FlipLift = 90, FlipTurn = 360, FlipLand = 110, FlipMs = FlipLift + FlipTurn + FlipLand, FlipSwing = 320;
        public const string FlipSound = "swoosh";
        bool _swooshed;
        readonly bool _leaving;
        string _closed;
        double FlipAt { get { Ensure(); return ShrinkFrom + (_byRank.Length - 1) * ShrinkEvery + ShrinkMs + 60; } }
        double LeaveFade => FlipAt + FlipMs + FlipHold;
        public bool Covered(double ms) => ms >= InMs;
        bool IExitCover.Over(double ms) => ms >= LeaveFade + FadeMs;

        static double EaseInBack(double t) { const double c1 = 1.70158, c3 = c1 + 1; return c3 * t * t * t - c1 * t * t; }

        /// <summary>The leaving's opacity at `ms`: in over InMs, out (eased) from LeaveFade.</summary>
        public double LeaveShown(double ms)
        {
            if (ms < InMs) { double x = Math.Max(0, ms / InMs); return x * x * (3 - 2 * x); }
            if (ms <= LeaveFade) return 1;
            double y = Math.Min(1, (ms - LeaveFade) / FadeMs);
            return 1 - y * y * (3 - 2 * y);
        }

        static string F(double v) => UiSvg.F(v);

        public List<ScreenPiece> Pieces(double ms)
        {
            Ensure();
            _list.Clear();
            _frame++;
            _front ??= Front(_w, _h);
            Put("shop-load-front", _front, _w, _h, 0, 1, Affine.Identity);

            // the warm light through the door's window, breathing
            float cx = _w / 2;
            const float GW = 150, GH = 110;
            _glow ??= $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{GW}\" height=\"{GH}\"><defs><radialGradient id=\"dg\"><stop offset=\"0\" stop-color=\"#fff3c4\" stop-opacity=\"0.85\"/><stop offset=\"0.5\" stop-color=\"#ffd66e\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#ffd66e\" stop-opacity=\"0\"/></radialGradient></defs><ellipse cx=\"{GW / 2}\" cy=\"{GH / 2}\" rx=\"{GW / 2}\" ry=\"{GH / 2}\" fill=\"url(#dg)\"/></svg>";
            Put("shop-load-glow", _glow, GW, GH, 0, (float)(0.75 + 0.25 * Math.Sin(2 * Math.PI * ms / 2200)), Affine.Translate(cx - GW / 2, DoorTop + 30 - GH / 2));

            // the sign on the door, swinging on its nail: CLOSED on the way in until the Shop is ready, then flipped to
            // OPEN; OPEN on the way out, flipped to CLOSED (both sides drawn from the start, the hidden one at opacity 0)
            _open ??= Sign("OPEN", "#2f9a4a", 15);
            _closed ??= Sign("CLOSED", "#d6453b", 13.5f);
            SignPieces(ms, _leaving ? FlipAt : EnterFlipAt, _leaving, cx);

            // the chests: popping in; those still to come drawn ahead a few a frame, at opacity 0 (switched off)
            for (int i = 0; i < _byRank.Length; i++)
            {
                var c = _byRank[i];
                if (_leaving)
                {
                    // (the last in, the first out)
                    double u = (ms - ShrinkFrom - (_byRank.Length - 1 - i) * ShrinkEvery) / ShrinkMs;
                    if (u > 0 && !c.Out) { c.Out = true; SquishSquad.Audio.Snd.Play(PopOut, 0, PopOutRate(_byRank.Length - 1 - i, _byRank.Length)); }
                    if (u >= 1) continue;
                    double sk = u <= 0 ? 1 : Math.Max(0.01, 1 - EaseInBack(u));
                    Put(c.Id, c.Svg, c.W, c.H, 2, 1, Affine.Translate(c.X, c.Bottom) * Affine.ScaleBy(sk, sk) * Affine.Translate(-c.W / 2, -c.H));
                    continue;
                }
                double t = double.IsNaN(c.At) ? -1 : (ms - c.At) / PopMs;
                if (t <= 0)
                {
                    if (i < _frame * PreDraw) Put(c.Id, c.Svg, c.W, c.H, 2, 0, Affine.Translate(c.X - c.W / 2, c.Bottom - c.H));
                    continue;
                }
                if (!c.In) { c.In = true; SquishSquad.Audio.Snd.Play(PopIn, 0, PopInRate(i, _byRank.Length)); }
                double k = t >= 1 ? 1 : Math.Max(0.01, EaseOutBack(t));
                Put(c.Id, c.Svg, c.W, c.H, 2, (float)Math.Min(1, t * 5), Affine.Translate(c.X, c.Bottom) * Affine.ScaleBy(k, k) * Affine.Translate(-c.W / 2, -c.H));
            }
            // the glass's shine over them, a piece each window
            for (int i = 0; i < 2; i++)
            {
                var (gx, gy, gw, gh, _, _) = Glass(i == 0 ? _lx : _rx, _ww);
                _glass[i] ??= Shine(gw, gh);
                Put(GlassIds[i], _glass[i], gw, gh, 0, 1, Affine.Translate(gx, gy));
            }

            // twinkles on the windows' glass, one after another
            for (int i = 0; i < 3; i++)
            {
                _tw[i] ??= Pic(Twinkles[i], 24, 26);
                double p = ((ms + i * 520) % 1560) / 1560, k = Math.Sin(Math.PI * p);
                if (k <= 0.01) continue;
                var (tx, ty) = _spots[i];
                Put(TwinkleIds[i], _tw[i], 24, 26, 2, (float)k, Affine.Translate(tx, ty) * Affine.ScaleBy(0.5 + 0.6 * k, 0.5 + 0.6 * k) * Affine.Translate(-12, -13));
            }

            LoadingTips.Add(_list, LoadingTips.Shop, _tipStart, ms, _w, _h, Shade, _tips, _tipPieces, "shop-load-tip");
            if (_leaving)
            {
                float lf = FadeInPieces ? (float)LeaveShown(ms) : 1;
                if (lf < 1) foreach (var p in _list) p.Opacity *= lf;
                return _list;
            }
            // the fade-out, once every chest is in (over the Shop)
            if (FadeInPieces && _driven && AllIn && ms > FadeFrom)
            {
                float f = (float)Shown(ms);
                foreach (var p in _list) p.Opacity *= f;
            }
            return _list;
        }

        const float OW = 70, OH = 44;

        static double Smooth(double x) { x = Math.Max(0, Math.Min(1, x)); return x * x * (3 - 2 * x); }

        // the sign at `ms`, flipping over at `flipAt` (NaN: not yet) from OPEN (fromOpen) or from CLOSED
        void SignPieces(double ms, double flipAt, bool fromOpen, float cx)
        {
            double f = double.IsNaN(flipAt) ? -1 : ms - flipAt;
            double swing = 6 * Math.Sin(2 * Math.PI * ms / 2600);
            if (f > FlipLift + FlipTurn)
            {
                // knocked into a swing by the turn, dying away
                double a = f - FlipLift - FlipTurn;
                swing += 14 * Math.Exp(-a / FlipSwing) * Math.Sin(2 * Math.PI * a / 420);
            }
            double lift = f <= 0 ? 1 : f < FlipLift ? 1 + 0.1 * Smooth(f / FlipLift) : f < FlipLift + FlipTurn ? 1.1 : 1.1 - 0.1 * Smooth((f - FlipLift - FlipTurn) / FlipLand);
            double p = Smooth((f - FlipLift) / FlipTurn);
            if (f >= FlipLift && !_swooshed) { _swooshed = true; SquishSquad.Audio.Snd.Play(FlipSound, 0, 1.1); }
            // turned: its width the cosine of the turn, and a tilt (the near edge dips, the far one rises) for depth
            double sx = Math.Max(0.02, Math.Abs(Math.Cos(Math.PI * p)));
            double tilt = 0.16 * Math.Sin(Math.PI * p) * (p < 0.5 ? 1 : -1);
            var m = Affine.Translate(cx, DoorTop + 66) * Affine.Rotate(swing) * Affine.ScaleBy(lift, lift) * new Affine(sx, tilt, 0, 1, 0, 0) * Affine.Translate(-OW / 2, -2.5);
            bool turned = p >= 0.5;
            bool openShows = fromOpen ? !turned : turned;
            Put("shop-load-open", _open, OW, OH, 2, openShows ? 1 : 0, m);
            Put("shop-load-closed", _closed, OW, OH, 2, openShows ? 0 : 1, m);
        }

        // the door's sign: hanging on its string from a gold nail, a cream board, the word
        static string Sign(string word, string color, float size)
        {
            var s = new UiSvg(OW, OH);
            s.Raw($"<path d=\"M{F(OW / 2)} 2L10 16M{F(OW / 2)} 2L{F(OW - 10)} 16\" stroke=\"#5b3418\" stroke-width=\"2\" fill=\"none\" stroke-linecap=\"round\"/>");
            s.Raw($"<circle cx=\"{F(OW / 2)}\" cy=\"2.5\" r=\"2.5\" fill=\"#ffd24a\" stroke=\"#5b3418\" stroke-width=\"1\"/>");
            s.Box(3, 14, OW - 6, OH - 17, new BoxStyle { Background = "#fff6e2", BorderColor = "#5b3418", BorderWidth = 2.5f, Radius = 7 });
            var t = new TextStyle { Font = "Fredoka_700Bold", Size = size, Color = color, LetterSpacing = 1 };
            s.Text(word, 0, 14 + (OH - 17) / 2 - UiSvg.LineBox(t) / 2 + 1, t, OW, 0.5f);
            return s.Markup;
        }

        static string Pic(string href, float w, float h)
        {
            var s = new UiSvg(w, h);
            s.Image(href, 0, 0, w, h, "xMidYMid meet");
            return s.Markup;
        }

        // the two windows' left edges and their width
        static (float l, float r, float w) Windows(float w)
        {
            float side = Math.Max(20, w * 0.045f), gap = 30;
            float ww = w / 2 - DoorW / 2 - gap - side;
            return (side, w / 2 + DoorW / 2 + gap, ww);
        }

        // everything that doesn't move, drawn once: the sky, the wood front, the beam, the sign, the awning, the windows
        // with their shelves, the door, the flower boxes, the pavement
        static string Front(float w, float h)
        {
            var s = new UiSvg(w, h);
            // the sky
            s.Box(0, 0, w, SkyH + 4, new BoxStyle { Gradient = new[] { "#8fd3ff", "#d6f1ff" }, GradientStops = new[] { 0f, 1 } });
            foreach (var (x, y, cr) in new[] { (w * 0.12f, 26f, 13f), (w * 0.16f, 22f, 16f), (w * 0.2f, 28f, 11f), (w * 0.8f, 20f, 12f), (w * 0.84f, 16f, 15f), (w * 0.88f, 22f, 11f) })
                s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(cr)}\" fill=\"#ffffff\" fill-opacity=\"0.9\"/>");
            // the front: the game's wood
            var c = s.NewId("fc");
            s.Def($"<clipPath id=\"{c}\"><rect x=\"0\" y=\"{F(SkyH)}\" width=\"{F(w)}\" height=\"{F(Ground - SkyH)}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{c})\"");
            s.Box(0, SkyH, w, Ground - SkyH, new BoxStyle { Background = "#cf955a" });
            s.Image("Screens/img/wood-bg", 0, SkyH, w, Ground - SkyH, "xMidYMid slice");
            s.Close();
            // the beam under the roof
            s.Box(0, SkyH, w, BeamH, new BoxStyle { Background = "#5b3418" });
            s.Box(0, SkyH, w, 3, new BoxStyle { Background = "#8a5a32" });

            // the awning: pink and cream stripes, scalloped, its shadow on the wall
            s.Box(0, AwnTop + AwnH, w, 26, new BoxStyle { Gradient = new[] { "rgba(60,30,10,0.35)", "rgba(60,30,10,0)" }, GradientStops = new[] { 0f, 1 } });
            const float stripe = 32;
            int n = (int)Math.Ceiling(w / stripe) + 1;
            float x0 = w / 2 - n * stripe / 2;
            var aw = new System.Text.StringBuilder();
            for (int i = 0; i < n; i++)
            {
                float x = x0 + i * stripe;
                string col = i % 2 == 0 ? "#ff6fa3" : "#fff3f7";
                aw.Append($"<path fill=\"{col}\" stroke=\"#b8436f\" stroke-width=\"1.5\" d=\"M{F(x)} {F(AwnTop)}H{F(x + stripe)}V{F(AwnTop + AwnH)}A{F(stripe / 2)} {F(Scallop)} 0 0 1 {F(x)} {F(AwnTop + AwnH)}Z\"/>");
            }
            s.Raw(aw.ToString());
            // its fold: a darker band at the top, a shine under it
            s.Box(0, AwnTop, w, 7, new BoxStyle { Background = "rgba(120,30,60,0.25)" });
            s.Box(0, AwnTop + 7, w, 3, new BoxStyle { Background = "rgba(255,255,255,0.35)" });

            // the windows
            var (lx, rx, ww) = Windows(w);
            Window(s, lx, ww, 0);
            Window(s, rx, ww, 1);

            // the door: an arch in a dark frame, planks, the warm window at the top, a gold knob, a step
            float dx = w / 2 - DoorW / 2, r = DoorW / 2, bottom = Ground - 8;
            s.Raw($"<path fill=\"#5b3418\" d=\"M{F(dx - 9)} {F(bottom)}V{F(DoorTop + r)}A{F(r + 9)} {F(r + 9)} 0 0 1 {F(dx + DoorW + 9)} {F(DoorTop + r)}V{F(bottom)}Z\"/>");
            s.Raw($"<path fill=\"#9a5e2c\" d=\"M{F(dx)} {F(bottom)}V{F(DoorTop + r)}A{F(r)} {F(r)} 0 0 1 {F(dx + DoorW)} {F(DoorTop + r)}V{F(bottom)}Z\"/>");
            for (int i = 1; i < 4; i++) s.Box(dx + DoorW * i / 4 - 1, DoorTop + r, 2, bottom - DoorTop - r, new BoxStyle { Background = "rgba(60,30,10,0.35)" });
            s.Raw($"<path fill=\"#ffe39a\" stroke=\"#5b3418\" stroke-width=\"4\" d=\"M{F(dx + 14)} {F(DoorTop + r + 4)}A{F(r - 14)} {F(r - 14)} 0 0 1 {F(dx + DoorW - 14)} {F(DoorTop + r + 4)}Z\"/>");
            s.Raw($"<path fill=\"none\" stroke=\"#5b3418\" stroke-width=\"3\" d=\"M{F(w / 2)} {F(DoorTop + 14)}V{F(DoorTop + r + 4)}M{F(dx + 26)} {F(DoorTop + 34)}L{F(w / 2)} {F(DoorTop + r + 4)}L{F(dx + DoorW - 26)} {F(DoorTop + 34)}\"/>");
            s.Raw($"<circle cx=\"{F(dx + DoorW - 18)}\" cy=\"{F(DoorTop + r + 70)}\" r=\"5.5\" fill=\"#ffd24a\" stroke=\"#8a5a1e\" stroke-width=\"1.5\"/>");
            s.Box(w / 2 - 78, bottom, 156, Ground - bottom + 2, new BoxStyle { Background = "#a5754a", Radius = 2 });
            s.Box(w / 2 - 78, bottom, 156, 2.5f, new BoxStyle { Background = "#c99a6a" });

            // the pavement
            s.Box(0, Ground, w, h - Ground, new BoxStyle { Background = "#b48a62" });
            s.Box(0, Ground, w, 4, new BoxStyle { Background = "#7d5634" });
            var pv = new System.Text.StringBuilder("<path stroke=\"#9c7550\" stroke-width=\"1.5\" fill=\"none\" d=\"");
            for (float y = Ground + 18; y < h; y += 16) pv.Append($"M0 {F(y)}H{F(w)}");
            for (int row = 0; Ground + 4 + row * 16 < h; row++)
                for (float x = (row % 2) * 24; x < w; x += 48) pv.Append($"M{F(x)} {F(Ground + 4 + row * 16)}v{F(14 - (row == 0 ? 0 : 2))}");
            s.Raw(pv.Append("\"/>").ToString());

            // the SHOP sign: a wooden plank on the beam, the game's gold lettering on it
            var (lt, ltw, lth) = RoyalLettering.Draw("SHOP", 34, "gold");
            float pw = ltw + 56, ph = 52, px = w / 2 - pw / 2, py = 6;
            s.Box(px + 2, py + 4, pw, ph, new BoxStyle { Background = "rgba(40,20,5,0.35)", Radius = 12 });
            s.Box(px, py, pw, ph, new BoxStyle { Gradient = new[] { "#c58a4e", "#8a5a32" }, GradientStops = new[] { 0f, 1 }, BorderColor = "#5b3418", BorderWidth = 3, Radius = 12 });
            s.Box(px + 6, py + 5, pw - 12, 3, new BoxStyle { Background = "rgba(255,240,210,0.35)", Radius = 2 });
            foreach (var nx in new[] { px + 12, px + pw - 12 }) s.Raw($"<circle cx=\"{F(nx)}\" cy=\"{F(py + ph / 2)}\" r=\"3\" fill=\"#ffd24a\" stroke=\"#5b3418\" stroke-width=\"1\"/>");
            s.Drawing(Inner(lt), w / 2 - ltw / 2, py + ph / 2 - lth / 2 + 1, ltw, lth, $"0 0 {F(ltw)} {F(lth)}");
            return s.Markup;
        }

        // an <svg>'s inside, to draw it into another
        static string Inner(string svg)
        {
            int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>");
            return svg.Substring(a, b - a);
        }

        // one window: a dark frame, the glass, two shelves, the bar, a flower box under it
        static void Window(UiSvg s, float x, float w, int side)
        {
            float y = WinTop, h = WinBottom - WinTop, f = 9;
            s.Box(x - 2, y - 2, w + 4, h + 4, new BoxStyle { Background = "rgba(40,20,5,0.3)", Radius = 10 });
            s.Box(x, y, w, h, new BoxStyle { Background = "#5b3418", Radius = 9 });
            float gx = x + f, gy = y + f, gw = w - 2 * f, gh = h - 2 * f;
            s.Box(gx, gy, gw, gh, new BoxStyle { Gradient = new[] { "#fff4dc", "#ffe2b0" }, GradientStops = new[] { 0f, 1 }, Radius = 3 });
            // the shelves (the chests are pieces of their own: they pop in), the bar across the top half
            float shelf1 = gy + gh * 0.5f, shelf2 = gy + gh - 4;
            foreach (var sy in new[] { shelf1, shelf2 })
                s.Box(gx - 2, sy, gw + 4, 7, new BoxStyle { Background = "#9a5e2c", BorderColor = "#5b3418", BorderWidth = 1.5f, Radius = 2 });
            s.Box(gx + gw / 2 - 2, gy, 4, shelf1 - gy, new BoxStyle { Background = "#5b3418" });
            // the flower box
            float by = WinBottom + 4, bh = 18;
            var flowers = new[] { "#ff6fa3", "#ffd24a", "#ffffff", "#b07cff", "#ff8a5c" };
            int nf = (int)(w / 22);
            for (int i = 0; i < nf; i++)
            {
                float fx = x + 10 + (w - 20) * (i + 0.5f) / nf, fy = by - 4 - (i % 2) * 4;
                s.Raw($"<circle cx=\"{F(fx)}\" cy=\"{F(fy + 6)}\" r=\"7\" fill=\"#4caf50\"/><circle cx=\"{F(fx)}\" cy=\"{F(fy)}\" r=\"6\" fill=\"{flowers[(i + side) % flowers.Length]}\" stroke=\"rgba(0,0,0,0.15)\" stroke-width=\"1\"/><circle cx=\"{F(fx)}\" cy=\"{F(fy)}\" r=\"2.2\" fill=\"#ffe082\"/>");
            }
            s.Box(x - 4, by, w + 8, bh, new BoxStyle { Gradient = new[] { "#a5683a", "#7a4a26" }, GradientStops = new[] { 0f, 1 }, BorderColor = "#5b3418", BorderWidth = 2, Radius = 4 });
        }
    }
}
