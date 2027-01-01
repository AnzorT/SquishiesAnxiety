// "To the treasure vault" (src/components/VaultLoader.js, REDESIGN_V9 step 7), as pure C#: over a chest smash while it
// gets ready. The treasure map on the wood table (pictures: Resources/Chests/vault-*, tools/unity/export-shop.mjs); a
// red dotted trail shows dot by dot from Home towards the X behind the player's squishy, hopping along it in a gold coin
// (a paw with no picture), the candle's light flickering, a tip changing every 2.8 s; no progress bar (develop,
// 2026-11-16). Once the coin is at the X and the smash is ready, the whole screen zooms into the X in a golden glow
// (620 ms, ease in cubic) and fades off the chest (from 430 ms, 240 ms); then OnDone. Laid out in the recording's frame
// (639 x 295), scaled to fit the screen. Its layout: Resources/Chests/vault.json (src/components/vaultArt.js).
//
// The walk (2026-12-05, the user: the coin's progress follows the screen's loading, the regular animation when it's
// ready fast; it used to creep to 90 % over 5.2 s, ease out, and so reached only ~60 % by the 1.6 s the smash was ready
// at the earliest, then dashed the last 40 % in 260 ms): Home to the X in WALK_MS (speeding up over its first 15 % and
// slowing into the X over its last 15 %, an even pace between), when the smash is ready in time. Until it's ready the
// coin may only walk to a point that moves on with the loading (Loading: half the way with nothing in, ~80 % with all
// but the last part, creeping on a little while it waits), slowing smoothly into it; once ready it walks on to the X at
// its own pace. It walks on the frames (a frame's step at most 34 ms: a slow frame, as the smash's first, doesn't
// jump it), from the screen's first frame.
//
// "To the crystal cave" (2026-12-08, named so 2026-12-26, the gem jar broken in the Shop: `gems`): the same walk on the same table in the gem
// jar's colours: a gem (the Shop's picture) hopping along a purple trail in place of the coin, the X's glow purple, a
// lilac light over the table and gems lying on it (drawn once with it), the gem jar's tips.
using System;
using System.Collections.Generic;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Backend;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    public sealed class VaultView : IScreenView
    {
        public readonly float W, H;
        public Action OnDone;
        readonly Ticker _t;
        readonly string _buddy;   // the squishy's picture key (Stack art), or null: the paw
        readonly bool _gems;      // the crystal cave (the gem jar's): a gem walks to the X
        string[] TipList => _gems ? GEM_TIPS : TIPS;
        public static readonly string[] GEM_TIPS =
        {
            "Every video adds 100 gems to your jar",
            "Every gem in the jar is yours when it breaks",
            "Gems buy the Shop's chest deal",
            "Swap gems for coins in the Shop",
        };
        public static readonly string[] TIPS =
        {
            "Each chest holds only pals of its own rarity",
            "Rarities: Common, Rare, Epic, Legendary, Rainbow",
            "Smash a Common or Rare chest hard: its first hit can upgrade it",
            "Collect a whole group to earn its Rainbow chest",
        };
        // the walk: Home to the X (the old fastest: 1.6 s on screen + the 260 ms run); its ramps' share of it at each end
        public const double WALK_MS = 1860;
        const double RAMP = 0.15;
        // while loading, how far it may go (its share of WALK_MS): GATE0 with nothing in, GATE1 with all but the last
        // part, plus up to CREEP more over the wait (CREEP_MS a step of e); slowing into that point over ~SLOW_MS, its
        // speed changing over ~ACCEL_MS (a frame's step at most STEP_MAX)
        const double GATE0 = 0.5, GATE1 = 0.8, CREEP = 0.12, CREEP_MS = 3000, SLOW_MS = 300, ACCEL_MS = 120, STEP_MAX = 34;
        const float ZOOM = 2.6f, COIN = 30;

        static float FW, FH, MX, MY, MW, MH, PAD, XX, XY;
        static float[][] TRAIL;
        static double[] AT;

        readonly AnimatedValue _zoom = new AnimatedValue(0), _out = new AnimatedValue(0), _hop = new AnimatedValue(0), _flick = new AnimatedValue(0), _tipFade = new AnimatedValue(1);
        double _t0 = -1, _last, _walk, _speed = 1, _part;
        readonly Action _frame;
        CompositeAnimation _hopLoop, _flickLoop;
        int _tip;
        bool _ready, _leaving, _closed;
        public bool Done { get; private set; }

        /// <summary>`tip`: the first tip (the app's is random: Math.floor(Math.random() * 4)).</summary>
        public VaultView(float w, float h, Ticker ticker, string buddyKey, int tip, bool gems = false)
        {
            W = w; H = h; _t = ticker; _buddy = buddyKey; _gems = gems; _tip = tip % TipList.Length;
            Load();
            Motion.Timing(_out, 1, 180, Easing.InOut(Easing.Ease)).Start();
            _frame = Frame;
            _t.RequestAnimationFrame(_frame);
            _hopLoop = Animated.Loop(Animated.Sequence(Motion.Timing(_hop, 1, 170, Easing.Out(Easing.Quad)), Motion.Timing(_hop, 0, 170, Easing.In(Easing.Quad)))); _hopLoop.Start();
            _flickLoop = Animated.Loop(Animated.Sequence(Motion.Timing(_flick, 1, 420, Easing.InOut(Easing.Sin)), Motion.Timing(_flick, 0, 560, Easing.InOut(Easing.Sin)))); _flickLoop.Start();
            void Tips()
            {
                Motion.Timing(_tipFade, 0, 220, Easing.InOut(Easing.Ease)).Start(r =>
                {
                    _tip = (_tip + 1) % TipList.Length;
                    Motion.Timing(_tipFade, 1, 260, Easing.InOut(Easing.Ease)).Start();
                });
            }
            _tipTimer = Every(Tips, 2800);
        }

        readonly Action _tipTimer;

        /// <summary>Everything the view keeps running on the ticker (the walk's frames, the coin's hop, the candle's
        /// flicker, the tips) stops: called when the zoom finishes and when the chest opening ends with the vault still up
        /// (ChestOpening.Finish), so no loop of a dropped vault goes on re-registering forever.</summary>
        public void Close()
        {
            if (_closed) return;
            _closed = true;
            _tipTimer();
            _hopLoop.Stop();
            _flickLoop.Stop();
        }
        Action Every(Action a, double ms)
        {
            bool on = true;
            void Next() => _t.SetTimeout(() => { if (!on) return; a(); Next(); }, ms);
            Next();
            return () => on = false;
        }

        static void Load()
        {
            if (TRAIL != null) return;
            var j = Prof.Map(Json.Parse(Roster.ReadText?.Invoke("Chests/vault") ?? throw new InvalidOperationException("Resources/Chests/vault.json is missing: run node tools/unity/export-shop.mjs")));
            float N(object o, string k) => (float)Prof.Num(Prof.Get(Prof.Map(o), k));
            FW = N(j["FRAME"], "w"); FH = N(j["FRAME"], "h");
            MX = N(j["MAP"], "x"); MY = N(j["MAP"], "y"); MW = N(j["MAP"], "w"); MH = N(j["MAP"], "h");
            PAD = (float)Prof.Num(j["MAP_PAD"]);
            var x = Prof.List(j["X"]); XX = (float)Prof.D(x[0]); XY = (float)Prof.D(x[1]);
            TRAIL = Prof.List(j["TRAIL"]).Select(p => Prof.List(p).Select(v => (float)Prof.D(v)).ToArray()).ToArray();
            int n = TRAIL.Length;
            AT = Enumerable.Range(0, n).Select(i => (double)i / (n - 1) * 0.985).ToArray();
        }

        /// <summary>The smash is ready (painted, its answer in): the coin walks on to the X, and the screen zooms in once
        /// it's there.</summary>
        public void Ready() => _ready = true;

        /// <summary>How much of the smash's loading is done (0 to 1; it only goes up): how far the coin may walk
        /// meanwhile.</summary>
        public void Loading(double part) => _part = Math.Max(_part, Math.Max(0, Math.Min(1, part)));

        /// <summary>How far along the trail the coin is (0 Home, 1 the X).</summary>
        public double Progress => Walked(_walk / WALK_MS);

        // the walk's share of the way at `u`, its share of WALK_MS: speeding up over RAMP, an even pace, slowing over RAMP
        static double Walked(double u)
        {
            double v = 1 / (1 - RAMP);
            if (u <= 0) return 0;
            if (u >= 1) return 1;
            if (u < RAMP) return v * u * u / (2 * RAMP);
            if (u > 1 - RAMP) return 1 - v * (1 - u) * (1 - u) / (2 * RAMP);
            return v * (u - RAMP / 2);
        }

        // a frame of the walk (from the screen's first frame; the step at most STEP_MAX)
        void Frame()
        {
            if (Done || _closed) return;
            _t.RequestAnimationFrame(_frame);
            double now = _t.Now;
            if (_t0 < 0) { _t0 = _last = now; return; }
            double dt = Math.Min(STEP_MAX, now - _last);
            _last = now;
            if (_leaving) return;
            double u = _walk / WALK_MS, to = 1, want = 1;
            if (!_ready)
            {
                to = Math.Min(GATE1 + CREEP, GATE0 + (GATE1 - GATE0) * _part + CREEP * (1 - Math.Exp(-(now - _t0) / CREEP_MS)));
                want = Math.Max(0, Math.Min(1, (to - u) * WALK_MS / SLOW_MS));
            }
            _speed += (want - _speed) * Math.Min(1, dt / ACCEL_MS);
            _walk = Math.Max(_walk, Math.Min(to * WALK_MS, _walk + _speed * dt));
            if (_ready && _walk >= WALK_MS) Leave();
        }

        // at the X: the whole screen zooms into it and fades off the chest
        void Leave()
        {
            _leaving = true;
            Animated.Parallel(
                Motion.Timing(_zoom, 1, 620, Easing.In(Easing.Cubic)),
                Animated.Sequence(Animated.Delay(430), Motion.Timing(_out, 0, 240, Easing.InOut(Easing.Ease)))
            ).Start(e => { Done = true; Close(); OnDone?.Invoke(); });
        }

        public void Down(float x, float y) { }
        public void Move(float x, float y) { }
        public void Up(float x, float y) { }

        // What's made once (2026-11-29, OPTIMIZATION.md): the table, the candle's glow, the title, the coin (a piece of its
        // own, moved along the trail: it was drawn into the map, which was drawn again every frame for it) and its path;
        // the tip when it changes. The map is drawn again only while its trail grows or its glow comes up.
        string _table, _candle, _title, _coin, _tipSvg, _mapSvg;
        float _tw, _th, _tipW, _tipH;
        int _tipFor = -1, _mapDots = -1;
        double _mapGlow = -1;
        static readonly double[] GlowAt = { 0, 0.35, 1 }, GlowOp = { 0, 0.85, 1 };
        double[] _coinX, _coinY;

        public List<ScreenPiece> Pieces()
        {
            float s = Math.Min(W / FW, H / FH), ox = (W - FW * s) / 2, oy = (H - FH * s) / 2;
            float Fx(float u) => ox + u * s;
            float Fy(float u) => oy + u * s;
            double prog = Progress, zoom = _zoom.GetValue(), op = _out.GetValue(), hop = _hop.GetValue(), flick = _flick.GetValue();
            // the whole screen fades as one (an Animated.View's opacity): drawn as one picture when it isn't whole
            var list = new List<ScreenPiece>();
            if (_table == null)
            {
                var bg = new UiSvg(W, H);
                bg.Box(0, 0, W, H, new BoxStyle { Background = "#8a5a32" });
                bg.Image("Chests/vault-table", 0, 0, W, H, "xMidYMid slice");
                if (_gems) GemTable(bg, s, Fx, Fy);
                _table = bg.Markup;
                var glow = new UiSvg(68 * s, 68 * s);
                glow.Image("Chests/vault-glow", 0, 0, 68 * s, 68 * s);
                _candle = glow.Markup;
            }
            list.Add(Piece("table", _table, W, H, 0, 0, 1, null, 0));
            list.Add(Piece("candle", _candle, 68 * s, 68 * s, Fx(48) - 34 * s, Fy(22) - 34 * s, (float)(0.28 + 0.22 * flick), null, 0));
            // the map, its trail, the glow at the X and the coin, zooming as one about the X
            float mw = (MW + PAD * 2) * s, mh = (MH + PAD * 2) * s;
            float Mx(float u) => (PAD + u) * s;
            float xX = Mx(XX), xY = Mx(XY);
            // (a dot shows whole as the coin comes to it, under the coin: the map is drawn again only when one does, not
            // every frame of the walk; it faded in over the last 1.2 % of the way before it)
            int dots = 0;
            while (dots < TRAIL.Length && prog > 0 && prog > AT[dots] - 0.006) dots++;
            double glowOp = Motion.Lerp(zoom, GlowAt, GlowOp);
            if (_mapSvg == null || dots != _mapDots || glowOp != _mapGlow)
            {
                _mapDots = dots; _mapGlow = glowOp;
                var map = new UiSvg(mw, mh);
                map.Image("Chests/vault-map", 0, 0, mw, mh);
                for (int i = 0; i < dots; i++)
                    map.Box(Mx(TRAIL[i][0]) - 1.8f * s, Mx(TRAIL[i][1]) - 1.8f * s, 3.6f * s, 3.6f * s, new BoxStyle { Radius = 1.8f * s, Background = _gems ? "#7a2ee0" : "#d0402e" });
                float gs = 150 * s;
                if (glowOp > 0 && _gems)
                {
                    // the crystal cave's X glows purple (a soft disc as the gold glow's picture is)
                    var gg = map.NewId("xg");
                    map.Def($"<radialGradient id=\"{gg}\" cx=\"0.5\" cy=\"0.5\" r=\"0.5\"><stop offset=\"0\" stop-color=\"rgba(255,250,255,0.95)\"/><stop offset=\"0.3\" stop-color=\"rgba(214,179,255,0.75)\"/><stop offset=\"0.65\" stop-color=\"rgba(160,100,255,0.3)\"/><stop offset=\"1\" stop-color=\"rgba(160,100,255,0)\"/></radialGradient>");
                    map.Raw($"<circle cx=\"{F(xX)}\" cy=\"{F(xY)}\" r=\"{F(gs / 2)}\" fill=\"url(#{gg})\" opacity=\"{F((float)glowOp)}\"/>");
                }
                else if (glowOp > 0) map.Image("Chests/vault-glow", xX - gs / 2, xY - gs / 2, gs, gs, "none", (float)glowOp);
                _mapSvg = map.Markup;
            }
            // the coin along the trail, hopping
            float cs = (_gems ? COIN * 1.3f : COIN) * s;
            if (_coinX == null)
            {
                _coinX = new double[TRAIL.Length]; _coinY = new double[TRAIL.Length];
                for (int i = 0; i < TRAIL.Length; i++) { _coinX[i] = Mx(TRAIL[i][0]) - cs / 2; _coinY[i] = Mx(TRAIL[i][1]) - cs * 0.62f; }
            }
            double tx = Motion.Lerp(prog, AT, _coinX);
            double ty = Motion.Lerp(prog, AT, _coinY) - 5 * s * hop;
            float z = (float)(1 + (ZOOM - 1) * zoom);
            var mapAt = Affine.Translate(Fx(MX - PAD), Fy(MY - PAD));
            list.Add(new ScreenPiece { Id = "map", Svg = _mapSvg, W = mw, H = mh, Margin = 8, Transform = mapAt });
            if (_coin == null)
            {
                var c = new UiSvg(cs, cs);
                if (_gems) GemCoin(c, cs); else Coin(c, 0, 0, cs);
                _coin = c.Markup;
            }
            list.Add(new ScreenPiece { Id = "coin", Svg = _coin, W = cs, H = cs, Margin = 8, Transform = mapAt * Affine.Translate((float)tx, (float)ty) });
            // the title
            if (_title == null)
            {
                float ls = (float)Math.Round(25 * s);
                string words = _gems ? "To the crystal cave" : "To the treasure vault";
                (_tw, _th) = LetteringSize(words, ls);
                var title = new UiSvg(_tw, _th);
                Lettering(title, words, "gold", ls, 0, 0);
                _title = title.Markup;
            }
            list.Add(Piece("title", _title, _tw, _th, (W - _tw) / 2, Fy(10)));
            // the tip, in the gap under the map (no progress bar since 2026-11-16: "remove the progress bars")
            if (_tipFor != _tip)
            {
                _tipFor = _tip;
                var tipT = T(Heavy, 9.6f * s, CREAM, 0, 0, new[] { new Shadow("#3a1e08", 0, 1, 1) });
                var headT = T(Heavy, 9.6f * s, "#ffd56b", 0, 0, new[] { new Shadow("#3a1e08", 0, 1, 1) });
                string tip = TipList[_tip];
                float hw = W("Tip: ", headT), tw = hw + W(tip, tipT);
                var tsv = new UiSvg(tw, LH(tipT));
                tsv.Text("Tip: ", 0, 0, headT);
                tsv.Text(tip, hw, 0, tipT);
                _tipSvg = tsv.Markup; _tipW = tsv.W; _tipH = tsv.H;
            }
            list.Add(Piece("tip", _tipSvg, _tipW, _tipH, (W - _tipW) / 2, Fy(262), (float)_tipFade.GetValue(), null, 4));
            // the way out zooms the whole screen into the X, as a camera would (2026-11-17): a scale about the screen's
            // middle, moved back so the X stays where it is
            if (zoom > 0)
            {
                float sx = Fx(MX - PAD) + xX, sy = Fy(MY - PAD) + xY;
                var cam = Affine.Translate((1 - ZOOM) * (sx - W / 2) * zoom, (1 - ZOOM) * (sy - H / 2) * zoom) * About(W, H, Affine.ScaleBy(z, z));
                foreach (var piece in list) piece.Transform = cam * piece.Transform;
            }
            if (op >= 0.999) return list;
            return new List<ScreenPiece> { Piece("vault", Pieces2(list), W, H, 0, 0, (float)op, null, 0) };
        }

        /// <summary>Whole and opaque this frame: its table covers the screen (the opening needn't draw what's under it).</summary>
        public bool Opaque => _out.GetValue() >= 0.999;

        string Pieces2(List<ScreenPiece> l) => SquishSquad.Ui.Screens.Pieces.Compose(l, W, H);

        static IDictionary<string, object> _paw;

        /// <summary>The crystal cave's table (drawn once, over the table's picture): a cool lilac light over the wood, brighter
        /// in the middle, and the Shop's gems lying about it (by the candle, the coins and the compass: the frame's units).</summary>
        void GemTable(UiSvg s, float k, Func<float, float> Fx, Func<float, float> Fy)
        {
            var g = s.NewId("gl");
            s.Def($"<radialGradient id=\"{g}\" gradientUnits=\"userSpaceOnUse\" cx=\"{F(W / 2)}\" cy=\"{F(H * 0.45f)}\" r=\"{F(Math.Max(W, H) * 0.62f)}\"><stop offset=\"0\" stop-color=\"rgba(214,179,255,0.10)\"/><stop offset=\"0.6\" stop-color=\"rgba(120,70,220,0.20)\"/><stop offset=\"1\" stop-color=\"rgba(60,20,120,0.42)\"/></radialGradient>");
            s.Raw($"<rect x=\"0\" y=\"0\" width=\"{F(W)}\" height=\"{F(H)}\" fill=\"url(#{g})\"/>");
            // (x, y: the gem's middle in the frame; its size, turn, which)
            foreach (var (x, y, z, r, i) in new (float, float, float, float, int)[] { (40, 252, 30, -18, 1), (66, 262, 26, 12, 4), (95, 268, 22, -6, 6), (548, 258, 28, 14, 3), (520, 270, 22, -12, 7), (604, 52, 24, 20, 5), (600, 196, 20, -8, 2) })
            {
                float d = z * k, cx = Fx(x), cy = Fy(y);
                s.Raw($"<ellipse cx=\"{F(cx)}\" cy=\"{F(cy + d * 0.4f)}\" rx=\"{F(d * 0.34f)}\" ry=\"{F(d * 0.08f)}\" fill=\"rgba(40,15,5,0.35)\"/>");
                s.Open($"transform=\"translate({F(cx)} {F(cy)}) rotate({F(r)})\"");
                s.Image(ShopArt.Gem(i), -d / 2, -d / 2, d, d);
                s.Close();
            }
        }

        /// <summary>The gem walking to the X (in place of the coin): the Shop's gem picture over a soft shadow.</summary>
        static void GemCoin(UiSvg s, float size)
        {
            s.Raw($"<ellipse cx=\"{F(size / 2)}\" cy=\"{F(size * 0.88f)}\" rx=\"{F(size * 0.3f)}\" ry=\"{F(size * 0.07f)}\" fill=\"rgba(58,30,8,0.4)\"/>");
            s.Image(ShopArt.Gem(0), 0, 0, size, size);
        }

        /// <summary>The squishy in its gold coin (VaultLoader.js Coin): the gold ring (9 % padding), the cream face with
        /// the picture (96 %) or a paw.</summary>
        void Coin(UiSvg s, float x, float y, float size)
        {
            var g = s.NewId("cg");
            s.Def($"<filter id=\"{g}\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur in=\"SourceAlpha\" stdDeviation=\"1.5\"/><feOffset dy=\"2\" result=\"b\"/><feFlood flood-color=\"#3a1e08\" flood-opacity=\"0.45\"/><feComposite in2=\"b\" operator=\"in\"/></filter>");
            s.Raw($"<circle cx=\"{F(x + size / 2)}\" cy=\"{F(y + size / 2)}\" r=\"{F(size / 2)}\" fill=\"#000\" filter=\"url(#{g})\"/>");
            s.Box(x, y, size, size, new BoxStyle { Radius = size / 2, Gradient = new[] { "#fff1b0", "#f2c24a", "#c98a1c" }, BorderWidth = 1, BorderColor = "#8a5a1a" });
            float p = size * 0.09f + 1, fw = size - 2 * p;
            s.Box(x + p, y + p, fw, fw, new BoxStyle { Radius = size / 2, Background = "#fff6e2", BorderWidth = 1, BorderColor = "#b8801c" });
            var clip = s.NewId("cc");
            s.Def($"<clipPath id=\"{clip}\"><circle cx=\"{F(x + size / 2)}\" cy=\"{F(y + size / 2)}\" r=\"{F(fw / 2 - 1)}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{clip})\"");
            float iw = (fw - 2) * 0.96f;
            if (_buddy != null && Roster.Ar(_buddy) > 0) ShopView.CreaturePicPublic(s, _buddy, x + size / 2 - iw / 2, y + size / 2 - iw / 2, iw);
            else
            {
                // 🐾 as Chrome draws it (Resources/Chests/paw.png at 48 px, its box in paw.json), its box centred
                var pj = _paw ??= Prof.Map(Json.Parse(Roster.ReadText?.Invoke("Chests/paw") ?? "{}"));
                float k = size * 0.42f / 48f, bw = (float)Prof.Num(Prof.Get(pj, "w")) * k, bh = (float)Prof.Num(Prof.Get(pj, "h")) * k;
                float px = (float)Prof.Num(Prof.Get(pj, "px")) * k, py = (float)Prof.Num(Prof.Get(pj, "py")) * k, pw = (float)Prof.Num(Prof.Get(pj, "pw")) * k, ph = (float)Prof.Num(Prof.Get(pj, "ph")) * k;
                s.Image("Chests/paw", x + size / 2 - bw / 2 + px, y + size / 2 - bh / 2 + py, pw, ph);
            }
            s.Close();
        }
    }
}
