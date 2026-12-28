// A yard game as the app's menu page shows it (develop: main-menu.js playGame in the Yard Games page, .mm-gp.land):
// the game's frame across the page (780 x 360, its height the page's less 6 px a side, a gold ring and a brown one),
// and what Unity draws itself over the game's own layers (those come straight from the compiled game, YardJs): the
// top bar (the app's orange back orb, the name, the score and time pills), the hint, the games' own pills and
// buttons, the toasts, the intro's how-to sheet and the results card in the app's look (webgame/app/games.js YPOP:
// cream card, outlined titles, numbered rules, gold / cream buttons), with their CSS animations (ygPop, ygToast,
// ygBump, ygStar). Every size is the page's CSS: yard-games.js's landscape rules (cqh = a hundredth of the frame's
// height) over the menu page's base ones, games.js's on top.
// Units: pu, the menu page's own px (main-menu.js puts the page at scale H / 393: K dp a pu). Plain C# (no UnityEngine):
// Games/Yard/View/YardScreen.cs shows the draws, tools/unity/yard-test draws them with the reference rasteriser.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Ui;
using SquishSquad.Vector;

namespace SquishSquad.Games.Yard.View
{
    /// <summary>Where the game's frame is: the page at K dp a pu (screen height / 393), the frame (the game's 780 x 360 stage)
    /// full screen (2026-12-19, the user: "the mini games are all inside a yellow border, not full screen", every game):
    /// no padding, no ring, no rounded corners. A screen a little wider than the stage (20:9) is filled by the stage made
    /// a little bigger (at most Cover more: its top and bottom just past the screen's edges), one further off has the
    /// stage as big as it holds, centred, on the frame's colour. On the A16 (19.5:9) the stage is the screen.</summary>
    public sealed class YardGeom
    {
        public readonly double K, SW, SH, PW, FX, FY, FW, FH;
        /// <summary>The frame's corners (page px): square, full screen.</summary>
        public const double Round = 0;
        /// <summary>How much bigger than "as big as the screen holds" the stage may be made to leave no bars.</summary>
        public const double Cover = 1.05;
        public YardGeom(double screenWdp, double screenHdp)
        {
            SW = screenWdp; SH = screenHdp; K = screenHdp / 393.0; PW = screenWdp / K;
            double fit = Math.Min(393.0 / 360, PW / 780), fill = Math.Max(393.0 / 360, PW / 780);
            double s = fill <= fit * Cover ? fill : fit;
            FW = 780 * s; FH = 360 * s; FX = (PW - FW) / 2; FY = (393 - FH) / 2;
        }
        /// <summary>1cqh: a hundredth of the frame's height (pu).</summary>
        public double Cq => FH / 100;
        /// <summary>One unit of the game's 780 x 360 stage (pu).</summary>
        public double Su => FH / 360;
        /// <summary>Page pu to screen dp.</summary>
        public Affine Page => Affine.ScaleBy(K, K);
        /// <summary>The frame's corner, for a picture already in dp (780 Su K across). (2026-12-20: these were placed by Page too,
        /// K twice: on a 384 dp high phone the games' scenery was 2.3 % small under the creatures, a bare strip at the right
        /// and the bottom.)</summary>
        public Affine Over => Affine.Translate(FX * K, FY * K);
        /// <summary>Stage units to screen dp.</summary>
        public Affine Stage => Affine.ScaleBy(K, K) * Affine.Translate(FX, FY) * Affine.ScaleBy(Su, Su);
        /// <summary>A screen point (dp) in stage units.</summary>
        public (double x, double y) ToStage(double xdp, double ydp) => ((xdp / K - FX) / Su, (ydp / K - FY) / Su);
    }

    /// <summary>One SVG to show: drawn in its own W x H pu box (Margin pu round it for what spills out), placed by M (its
    /// box's pu to screen dp), faded by Opacity. Key: the same key, the same picture (no redraw).</summary>
    public struct YardDraw
    {
        public string Key, Svg;
        public double W, H, Margin, Opacity;
        public Affine M;
        public Sweep Sweep;   // (a countdown border: Ui/Sweep)
    }

    public sealed class YardGameModel
    {
        public readonly YardGeom G;
        public YardGameModel(double screenWdp, double screenHdp) { G = new YardGeom(screenWdp, screenHdp); }

        /// <summary>The control under a held finger (drawn shrunk to 0.92 about its middle, as every button in the app).</summary>
        public string Held;
        /// <summary>The tap regions drawn this frame, in page pu: (id, x, y, w, h).</summary>
        public readonly List<(string id, double x, double y, double w, double h)> Hits = new List<(string, double, double, double, double)>();

        /// <summary>(YardScreen.Prepare) drawing the game behind the intro's sheet, as if it were playing: not a phase or a
        /// score of its own, so the clocks below stay the sheet's. (2026-12-08: that draw, each frame while the game behind
        /// was prepared, set the phase to play and back, so the sheet's pop started over every frame: it stayed see-through
        /// and small, PLAY drawn above where its tap is, and Bounce Dunk's PLAY didn't answer a tap on it.)</summary>
        public bool Behind;
        // the animations' clocks (ms): the score's bump, each toast, the cards' pops
        string _score, _phase;
        double _bumpAt = -1e9, _cardAt = -1e9, _heartAt = -1e9; int _hearts = -1;
        readonly Dictionary<int, double> _toastAt = new Dictionary<int, double>();
        // (2026-12-13) the intro's note: what a locked style's tap says (the toy to buy), 2.4 s
        string _note; double _noteAt = -1e9;
        /// <summary>(2026-12-13, the user: the style and distance choices go on a screen of their own, not the how-to sheet)
        /// PLAY on a sheet with choices opens the choosing screen (Picker) instead; its GO starts the game, its back orb
        /// returns to the sheet. Set by YardScreen; cleared as the intro ends.</summary>
        public bool Picking;
        /// <summary>(2026-12-21, the user: the yard games open as the Game Park's do, no "let's play" screen) the intro is the
        /// game itself behind a HOW TO PLAY card in the middle (dimmed under it), its GOT IT! starting the game (or opening
        /// the choosing screen, on a game with choices): no poster (YardScreen leaves it out), the top bar shown.</summary>
        public bool Popup = true;
        /// <summary>(2026-12-21) HOW TO PLAY is the park's picture pages (YardHowTo, drawn by the screen): no text sheet.</summary>
        public bool Pictures;
        /// <summary>The choosing screen's headings: the style row's ("Slide") and the length row's ("Run length").</summary>
        public string PickWhat = "Style", PickLen = "Run length";
        double _pickAt = -1e9;
        /// <summary>Opens (true) or closes the choosing screen at `now` ms.</summary>
        public void Pick(bool on, double now) { Picking = on; _pickAt = now; }
        /// <summary>Whether the intro has choices (styles or lengths) for the choosing screen.</summary>
        public static bool HasChoices(YardUi u) => u?.IntroSheet != null && (u.IntroSheet.Opts.Count > 0 || u.IntroSheet.Lens.Count > 0);
        /// <summary>Shows `text` over the intro for 2.4 s (a locked style tapped: what to buy).</summary>
        public void Note(string text, double now) { _note = text; _noteAt = now; }

        const string Fred = "Fredoka_700Bold", Nun8 = "Nunito_800ExtraBold";
        const string INK = "#5b3418", BROWN = "#6b4426";
        static string F(double v) => UiSvg.F(v);
        static readonly Func<double, double> EaseOut = SquishSquad.Anim.Easing.Bezier(0, 0, 0.58, 1), Pop = SquishSquad.Anim.Easing.Bezier(0.2, 1.4, 0.4, 1), StarPop = SquishSquad.Anim.Easing.Bezier(0.2, 1.6, 0.4, 1), Ease = SquishSquad.Anim.Easing.Bezier(0.25, 0.1, 0.25, 1);

        double Cq => G.Cq;
        // a border width as Chrome lays it out: whole px from 1 up (0.85cqh = 3.24 -> 3; Ui/Screens/Flex.cs Bw), so the box's
        // inside is as wide as the page's (a how-to line that just fits there fits here)
        static double Bw(double w) => w >= 1 ? Math.Floor(w) : w;
        double B85 => Bw(0.85 * Cq);
        TextStyle T(string font, double cq, string color, double lh = 0, double ls = 0) => new TextStyle { Font = font, Size = (float)(cq * Cq), Color = color, LineHeight = lh > 0 ? (float)(cq * Cq * lh) : 0, LetterSpacing = (float)ls };
        static float Lh(TextStyle t) => t.LineHeight > 0 ? t.LineHeight : UiSvg.LineBox(t);

        // an SVG W x H pu at (x, y) pu on the page
        // (2026-11-28) a piece's markup kept by its key (which carries everything its drawing shows) and its size: the
        // HUD built every piece's markup again each frame (boxes, shadows, text laid out into glyphs), ~11 ms of the A15's
        // main thread a frame, for UiPiece to find it unchanged
        readonly Dictionary<string, string> _svgs = new Dictionary<string, string>();
        // (2026-12-27) the same size as this key's last time: its markup with no text made (the key with its sizes written out,
        // six strings a piece a frame)
        readonly Dictionary<string, (double w, double h, string svg)> _last = new Dictionary<string, (double, double, string)>();
        YardDraw Svg(string key, double x, double y, double w, double h, Func<UiSvg, UiSvg> draw, double margin = 8, double opacity = 1, Affine? around = null)
        {
            double K = G.K;
            string svg;
            if (_last.TryGetValue(key, out var at) && at.w == w && at.h == h) svg = at.svg;
            else
            {
                svg = Made(key, w, h, K, draw);
                if (_last.Count >= 256) _last.Clear();
                _last[key] = (w, h, svg);
            }
            return new YardDraw { Key = key, Svg = svg, W = w, H = h, Margin = margin, Opacity = opacity, M = G.Page * (around ?? Affine.Identity) * Affine.Translate(x, y) * Affine.ScaleBy(1 / K, 1 / K) };
        }
        string Made(string key, double w, double h, double K, Func<UiSvg, UiSvg> draw)
        {
            string ck = key + "|" + F(w) + "|" + F(h) + "|" + F(K);
            if (!_svgs.TryGetValue(ck, out var svg))
            {
                var s = draw(new UiSvg((float)w, (float)h));
                svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(w * K)}\" height=\"{F(h * K)}\" viewBox=\"0 0 {F(w)} {F(h)}\" overflow=\"visible\">{Inner(s.Markup)}</svg>";
                if (_svgs.Count >= 256) _svgs.Clear();
                _svgs[ck] = svg;
            }
            return svg;
        }

        // (2026-12-27) what the HUD works out from its texts, kept while they're the same (the game's state is read anew each
        // frame: new strings of the same letters): the pieces' keys and the widths of their words
        string _timeS, _timeIc, _timeKey, _scoreS, _scoreKey, _ttlS, _ttlKey, _chipT, _chipS, _chipCol, _chipKey; bool _timeH; double _timeW, _scoreW, _ttlW, _chipW;
        static readonly string[] HeartKeys = { "hearts|0", "hearts|1", "hearts|2", "hearts|3" };
        static readonly TextStyle TitleText = new TextStyle { Font = "Fredoka_700Bold", Size = 26, LetterSpacing = 0.5f }, ChipText = new TextStyle { Font = "Fredoka_700Bold", Size = 9.5f, LetterSpacing = 0.6f, Color = "#ffffff" };
        static string Inner(string svg) { int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal); return svg.Substring(a, b - a); }
        static Affine About(double cx, double cy, double s) => Affine.Translate(cx, cy) * Affine.ScaleBy(s, s) * Affine.Translate(-cx, -cy);
        Affine Press(string id, double cx, double cy) => Held == id ? About(cx, cy, 0.92) : Affine.Identity;

        // ---- the frame ----------------------------------------------------------------------------------------------
        /// <summary>The frame's own background (#eaf7ff) over the whole screen (2026-12-19: full screen, no gold and brown
        /// ring, no drop: was .mm-gp .mid .yg-frame).</summary>
        public YardDraw Frame(string inside = "#eaf7ff")
        {
            double x = Math.Min(0, G.FX), y = Math.Min(0, G.FY), w = Math.Max(G.PW, G.FW), h = Math.Max(393, G.FH);
            return Svg("frame|" + inside, x, y, w, h, u => u.Box(0, 0, (float)w, (float)h, new BoxStyle { Background = inside }), 0);
        }
        /// <summary>The frame's clip (YardGeom.Round corners), in stage units: what the game's layers are cut to.</summary>
        public string ClipPath(string id) => $"<clipPath id=\"{id}\"><path d=\"{UiSvg.RRect(0, 0, 780, 360, Rx(YardGeom.Round / G.Su))}\"/></clipPath>";
        static float[] Rx(double r) => new[] { (float)r, (float)r, (float)r, (float)r };

        // ---- the HUD -------------------------------------------------------------------------------------------------
        /// <summary>What Unity draws over the game's layers this frame (bottom to top): the top bar, the hint, the games'
        /// own pills and buttons, the toasts, the intro's sheet or the results card. `now` ms.</summary>
        public List<YardDraw> Draw(YardUi u, double now)
        {
            var o = new List<YardDraw>();
            Hits.Clear();
            if (!Behind && u.Phase != _phase) { _phase = u.Phase; _cardAt = now; }
            if (!Behind && u.Score != _score) { if (_score != null && u.Phase == "play") _bumpAt = now; _score = u.Score; }
            // (the intro's poster covers the HUD and the toasts: .yg-ov sits over both)
            bool intro = u.Phase == "intro";
            if (!Behind && !intro) Picking = false;
            if (!intro) { TopBar(o, u, now); Hint(o, u); Extras(o, u); Pad(o, u); Toasts(o, u, now); }
            else if (Popup) TopBar(o, u, now);
            if (intro) { if (Picking && HasChoices(u)) Picker(o, u, now); else if (!(Popup && Pictures)) Sheet(o, u, now); NoteOn(o, now); }
            else if (u.Phase == "result") Result(o, u, now);
            return o;
        }

        /// <summary>The results' card alone (u.Phase "result", u.Res), over a game that draws itself (Stress Squish: SquishLeave).</summary>
        public List<YardDraw> ResultAlone(YardUi u, double now)
        {
            var o = new List<YardDraw>();
            Hits.Clear();
            if (u.Phase != _phase) { _phase = u.Phase; _cardAt = now; }
            if (u.Phase == "result") Result(o, u, now);
            return o;
        }

        // the app's orange back orb (games.js BACK), 10cqh, its ‹ glyph
        void Orb(UiSvg s, double x, double y)
        {
            double d = 10 * Cq, b = Bw(0.7 * Cq);
            s.Box((float)x, (float)y, (float)d, (float)d, new BoxStyle
            {
                Gradient = new[] { "#ffc58a", "#ff9a4a", "#e0601c" }, GradientStops = new[] { 0f, 0.55f, 1f }, Radius = 999,
                BorderWidth = (float)b, BorderColor = "#ffffff",
                Shadows = new[] { new Shadow("#8a3a0e", 0, 0, 0, (float)(0.6 * Cq)), new Shadow("#8a3a0e", 0, (float)(1.1 * Cq), 0, (float)(0.6 * Cq)) },
            });
            // the glyph: Fredoka 700 8cqh, line-height 1, centred in the content box (padding-bottom 1cqh)
            var t = T(Fred, 8, "#ffffff", 1); t.Shadows = new[] { new Shadow("#8a3a0e", 0, (float)(0.3 * Cq), 0) };
            double ch = d - 2 * b - 1 * Cq;
            s.Text("‹", (float)(x + b), (float)(y + b + (ch - Lh(t)) / 2), t, (float)(d - 2 * b), 0.5f);
        }

        // ---- the top bar (2026-12-14, the user: the backyard HUDs "match the style and texture of the HUDs like in
        // squishdoku, squish sort and squish hop"): the crib back button (Squishdoku's crib-back lip and face), the name in
        // the crib's RoomTitle lettering (SdArt.RoomTitle) and the score and time on the hub's wooden plaques (SdArt.Plaque),
        // all drawn in the crib's dp (the button 48 x 52, the title 26, a plaque 40 + its 3 dp lip) scaled to the frame:
        // the button 10cqh
        const string WOOD_INK = "#5b3418", WOOD_EDGE = "#6b4426", CRIB_INK = "#5b3a29", HURRY_INK = "#e01e4a";

        // SdArt.Plaque (the hub's wooden plaque: a 3 dp lip, a rim, the board's face with its grain, shade and shine), kept
        // here as the off-device yard tests build the yard alone
        static void Plaque(UiSvg s, float x, float y, float w, float h, float r)
        {
            s.Box(x, y + 3, w, h, new BoxStyle { Background = WOOD_EDGE, Radius = r });
            s.Box(x, y, w, h, new BoxStyle { Gradient = new[] { "rgb(248,220,174)", "rgb(217,160,102)", "rgb(168,110,58)" }, Radius = r, BorderWidth = 1.5f, BorderColor = WOOD_EDGE });
            float fx = x + 3.5f, fy = y + 3.5f, fw = w - 7, fh = h - 7, fr = Math.Max(2, r - 3.5f);
            s.Box(fx, fy, fw, fh, new BoxStyle { Gradient = new[] { "rgb(242,204,152)", "rgb(222,170,112)", "rgb(196,140,82)" }, Radius = fr });
            var clip = s.NewId("pq");
            s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(fx, fy, fw, fh, new[] { fr, fr, fr, fr })}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{clip})\"");
            for (float px = fx + 34; px < fx + fw - 8; px += 46) s.Box(px, fy, 1.5f, fh, new BoxStyle { Background = "rgba(107,68,38,0.1)" });
            s.Box(fx, fy + fh * 0.84f, fw, fh * 0.16f, new BoxStyle { Gradient = new[] { "rgba(60,30,10,0)", "rgba(60,30,10,0.22)" } });
            s.Box(fx, fy, fw, 1.5f, new BoxStyle { Background = "rgba(255,255,255,0.55)" });
            s.Close();
        }

        /// <summary>The hub's wooden plaque (SdArt.Plaque), for other screens' widgets (the park games' meters).</summary>
        public static void WoodPlaque(UiSvg s, float x, float y, float w, float h, float r) => Plaque(s, x, y, w, h, r);

        // SdArt.RoomTitle (crib/Hud.js): Fredoka 26 in a cream-to-peach gradient inside a brown outline with a deeper drop
        static void RoomTitle(UiSvg s, string title, float x, float y)
        {
            const float size = 26, pad = 4;
            var font = UiFont.Get("Fredoka_700Bold");
            double k = size / (double)font.UnitsPerEm;
            float baseline = pad + size * 0.92f;
            double asc = Math.Round(font.Ascender * k), desc = Math.Round(-font.Descender * k);
            var id = s.NewId("rt");
            s.Def($"<linearGradient id=\"{id}\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"{F(asc / k)}\" x2=\"0\" y2=\"{F(-desc / k)}\"><stop offset=\"0\" stop-color=\"#fffaf0\"/><stop offset=\"0.6\" stop-color=\"#ffe6b8\"/><stop offset=\"1\" stop-color=\"#ffcf80\"/></linearGradient>");
            string stroke = $"stroke=\"{CRIB_INK}\" stroke-width=\"{F(5 / k)}\" stroke-linejoin=\"round\"";
            s.Glyphs(title, x + pad, y + baseline + 3, "Fredoka_700Bold", size, 0.5f, CRIB_INK, stroke);
            s.Glyphs(title, x + pad, y + baseline, "Fredoka_700Bold", size, 0.5f, CRIB_INK, stroke);
            s.Glyphs(title, x + pad, y + baseline, "Fredoka_700Bold", size, 0.5f, $"url(#{id})");
        }

        /// <summary>An &lt;svg&gt;'s content at (0, 0) under `transform`, its ids prefixed (HowToArt.Nest).</summary>
        static string Nest(string svg, string prefix, string transform)
        {
            int a = svg.IndexOf('>') + 1;
            var inner = svg.Substring(a, svg.LastIndexOf("</svg>", StringComparison.Ordinal) - a);
            inner = inner.Replace("id=\"", "id=\"" + prefix).Replace("href=\"#", "href=\"#" + prefix).Replace("url(#", "url(#" + prefix);
            return $"<g transform=\"{transform}\">{inner}</g>";
        }
        static readonly TextStyle WoodText = new TextStyle { Font = "Fredoka_700Bold", Size = 20, LetterSpacing = 0.5f, Color = WOOD_INK };
        const string CRIB_FACE = "<path d=\"M24 0 C37.255 0 48 10.745 48 24 C48 37.255 37.255 48 24 48 C10.745 48 0 37.255 0 24 C0 10.745 10.745 0 24 0 Z\" fill=\"rgb(91,58,41)\"/>"
            + "<path d=\"M24 2 C36.15 2 46 11.85 46 24 C46 36.15 36.15 46 24 46 C11.85 46 2 36.15 2 24 C2 11.85 11.85 2 24 2 Z M24 4 C35.046 4 44 12.954 44 24 C44 35.046 35.046 44 24 44 C12.954 44 4 35.046 4 24 C4 12.954 12.954 4 24 4 Z\" fill-rule=\"evenodd\" fill=\"#ffffff\"/>"
            + "<path d=\"M24 4 C35.046 4 44 12.954 44 24 C44 35.046 35.046 44 24 44 C12.954 44 4 35.046 4 24 C4 12.954 12.954 4 24 4 Z\" fill=\"url(#cribg)\"/>"
            + "<path d=\"M27 16.5 L19 24.5 L27 32.5\" stroke=\"#9c5a12\" stroke-width=\"3.6\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>"
            + "<path d=\"M27 15 L19 23 L27 31\" stroke=\"#ffffff\" stroke-width=\"3.6\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>";

        /// <summary>The crib back button (48 x 52 design dp: its dark lip 4 down, the orange face) at (x, y), `k` dp a unit.</summary>
        static void CribBack(UiSvg s, double x, double y, double k)
        {
            var id = s.NewId("cb");
            s.Def($"<linearGradient id=\"{id}\" gradientUnits=\"userSpaceOnUse\" x1=\"24\" y1=\"4\" x2=\"24\" y2=\"44\"><stop offset=\"0\" stop-color=\"rgb(255,224,184)\"/><stop offset=\"0.55\" stop-color=\"rgb(255,171,92)\"/><stop offset=\"1\" stop-color=\"rgb(232,134,42)\"/></linearGradient>");
            s.Raw($"<g transform=\"translate({F(x)} {F(y)}) scale({F(k)})\"><circle cx=\"24\" cy=\"28\" r=\"24\" fill=\"rgb(91,58,41)\"/>{CRIB_FACE.Replace("url(#cribg)", "url(#" + id + ")")}</g>");
        }

        /// <summary>A wooden plaque (the hub's, SdArt.Plaque) w x h (its lip in the last 3/43 of h) with `parts` centred on
        /// it; drawn in design dp, 43 tall.</summary>
        static void WoodPill(UiSvg s, double w, double h, IList<(string text, string col)> parts, double gap = 0, double lead = 0, string icon = null)
        {
            double k = h / 43, dw = w / k;
            var d = new UiSvg((float)dw, 43);
            Plaque(d, 0, 0, (float)dw, 40, 20);
            double tw = -gap; foreach (var p in parts) tw += UiSvg.BoxWidth(p.text, WoodText) + gap;
            // (lead: dp kept on the left for an icon, the words centred in the rest; icon: a counter's, drawn there)
            double x = lead + (dw - lead - tw) / 2 - (lead > 0 ? 4 : 0), ty = (40 - UiSvg.LineBox(WoodText)) / 2;
            if (icon != null && CounterIcons.TryGetValue(icon, out var ic)) d.Raw($"<g transform=\"translate(12 6) scale({F(28 / 24.0)})\">{ic}</g>");
            foreach (var p in parts)
            {
                d.Text(p.text, (float)x, (float)ty, new TextStyle { Font = WoodText.Font, Size = WoodText.Size, LetterSpacing = WoodText.LetterSpacing, Color = p.col });
                x += UiSvg.BoxWidth(p.text, WoodText) + gap;
            }
            s.Raw(Nest(d.Markup, s.NewId("wp") + "-", $"scale({F(k)})"));
        }
        static double WoodPillW(IList<(string text, string col)> parts, double h, double gap = 0, double minText = 34, double lead = 0)
        {
            double tw = -gap; foreach (var p in parts) tw += UiSvg.BoxWidth(p.text, WoodText) + gap;
            return (Math.Max(minText, tw) + 2 * 16 + lead) * h / 43;
        }
        /// <summary>The counters' icons (ctx.timer(text, icon), the user 2026-12-15), 24 x 24, outlined dark brown as the
        /// yard's drawings (YARD_SCENERY.md): a gold hoop, a goal with its ball, a hopscotch court, a trampoline.</summary>
        static readonly Dictionary<string, string> CounterIcons = new Dictionary<string, string>
        {
            ["hoop"] = "<rect x=\"3\" y=\"1.5\" width=\"18\" height=\"12\" rx=\"1.6\" fill=\"#fffdf5\" stroke=\"#4b3b22\" stroke-width=\"1.6\"/><rect x=\"8.5\" y=\"5\" width=\"7\" height=\"5\" fill=\"none\" stroke=\"#e0a21c\" stroke-width=\"1.3\"/>"
                + "<path d=\"M6 13.5 L8.4 21.5 M10 14 L11 21.8 M14 14 L13 21.8 M18 13.5 L15.6 21.5 M7.4 18 H16.6\" stroke=\"#ffffff\" stroke-width=\"1.3\" stroke-linecap=\"round\" fill=\"none\"/><path d=\"M8.2 21.5 H15.8\" stroke=\"#b9c4cf\" stroke-width=\"1\" stroke-linecap=\"round\"/>"
                + "<ellipse cx=\"12\" cy=\"13.5\" rx=\"6.6\" ry=\"1.9\" fill=\"none\" stroke=\"#4b3b22\" stroke-width=\"3.4\"/><ellipse cx=\"12\" cy=\"13.5\" rx=\"6.6\" ry=\"1.9\" fill=\"none\" stroke=\"#ffcf33\" stroke-width=\"1.8\"/>",
            ["goal"] = "<path d=\"M2.5 20 V5 H21.5 V20\" fill=\"none\" stroke=\"#4b3b22\" stroke-width=\"3.6\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/><path d=\"M5 7.5 H19 M5 11 H19 M5 14.5 H19 M8.5 6 V19 M12 6 V19 M15.5 6 V19\" stroke=\"#c9d6e2\" stroke-width=\"0.9\"/>"
                + "<path d=\"M2.5 20 V5 H21.5 V20\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.8\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/><circle cx=\"16.5\" cy=\"17.5\" r=\"4.6\" fill=\"#ffffff\" stroke=\"#4b3b22\" stroke-width=\"1.4\"/>"
                + "<path d=\"M16.5 15.4 L18.3 16.7 L17.6 18.8 H15.4 L14.7 16.7 Z\" fill=\"#3a3a46\"/>",
            ["hop"] = "<g stroke=\"#4b3b22\" stroke-width=\"1.3\" stroke-linejoin=\"round\"><rect x=\"8\" y=\"15.5\" width=\"8\" height=\"7\" rx=\"1\" fill=\"#ffb3d1\"/><rect x=\"3.5\" y=\"8.5\" width=\"8.5\" height=\"7\" rx=\"1\" fill=\"#9fe0a8\"/>"
                + "<rect x=\"12\" y=\"8.5\" width=\"8.5\" height=\"7\" rx=\"1\" fill=\"#ffe07a\"/><rect x=\"8\" y=\"1.5\" width=\"8\" height=\"7\" rx=\"1\" fill=\"#a9d4ff\"/></g>"
                + "<path d=\"M10.4 6.2 L12 3.6 L13.6 6.2\" fill=\"none\" stroke=\"#4b3b22\" stroke-width=\"1.3\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>",
            ["bounce"] = "<path d=\"M5 16.5 L3.5 22 M19 16.5 L20.5 22 M12 17.5 V22\" stroke=\"#4b3b22\" stroke-width=\"1.8\" stroke-linecap=\"round\"/><ellipse cx=\"12\" cy=\"15.5\" rx=\"10\" ry=\"3.4\" fill=\"#3d4a8f\" stroke=\"#4b3b22\" stroke-width=\"1.4\"/>"
                + "<ellipse cx=\"12\" cy=\"15.2\" rx=\"7.4\" ry=\"2.1\" fill=\"#5a6fd6\"/><path d=\"M12 11 V2.8 M8.6 6 L12 2.6 L15.4 6\" fill=\"none\" stroke=\"#4b3b22\" stroke-width=\"3.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>"
                + "<path d=\"M12 11 V2.8 M8.6 6 L12 2.6 L15.4 6\" fill=\"none\" stroke=\"#ffcf33\" stroke-width=\"1.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>",
            // the park's counters: a squish guessed right (a green tick badge), a friend helped (a plush face and its heart),
            // a friend put to sleep (a moon and its z's)
            ["right"] = "<circle cx=\"12\" cy=\"12\" r=\"10\" fill=\"#5cc96b\" stroke=\"#4b3b22\" stroke-width=\"1.5\"/><circle cx=\"12\" cy=\"10.6\" r=\"7.6\" fill=\"#7fdc8c\"/>"
                + "<path d=\"M7 12.4 L10.6 16 L17.2 8.2\" fill=\"none\" stroke=\"#4b3b22\" stroke-width=\"4\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M7 12.4 L10.6 16 L17.2 8.2\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>",
            ["helped"] = "<path d=\"M4.6 9.5 L4 3 L9.4 6.4 Z M19.4 9.5 L20 3 L14.6 6.4 Z\" fill=\"#ffc98a\" stroke=\"#4b3b22\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/><ellipse cx=\"12\" cy=\"13\" rx=\"9\" ry=\"8\" fill=\"#ffc98a\" stroke=\"#4b3b22\" stroke-width=\"1.5\"/>"
                + "<circle cx=\"8.8\" cy=\"12.6\" r=\"1.3\" fill=\"#4b3b22\"/><circle cx=\"15.2\" cy=\"12.6\" r=\"1.3\" fill=\"#4b3b22\"/><path d=\"M10.6 15.4 Q12 16.8 13.4 15.4\" fill=\"none\" stroke=\"#4b3b22\" stroke-width=\"1.1\" stroke-linecap=\"round\"/>"
                + "<circle cx=\"6.6\" cy=\"15.2\" r=\"1.3\" fill=\"#ff9bb5\"/><circle cx=\"17.4\" cy=\"15.2\" r=\"1.3\" fill=\"#ff9bb5\"/>"
                + "<path d=\"M19.5 23.2 C16.6 21 15.4 19.6 15.4 18 C15.4 16.8 16.3 16 17.4 16 C18.3 16 19 16.5 19.5 17.3 C20 16.5 20.7 16 21.6 16 C22.7 16 23.6 16.8 23.6 18 C23.6 19.6 22.4 21 19.5 23.2 Z\" fill=\"#ff5a8a\" stroke=\"#4b3b22\" stroke-width=\"1.2\" stroke-linejoin=\"round\"/>",
            // a hug (two plush arms round a heart) and a gate squeezed through (the game's own quilted arch, an arrow through it)
            ["hug"] = "<path d=\"M12 21 C6 16.8 3 13.6 3 9.8 C3 7 5 5 7.6 5 C9.4 5 11 6 12 7.6 C13 6 14.6 5 16.4 5 C19 5 21 7 21 9.8 C21 13.6 18 16.8 12 21 Z\" fill=\"#ff6f9a\" stroke=\"#4b3b22\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>"
                + "<path d=\"M7.6 7.6 C6.4 8 5.8 9 6 10\" stroke=\"#ffd0de\" stroke-width=\"1.4\" stroke-linecap=\"round\" fill=\"none\"/>"
                + "<path d=\"M1.6 12.4 C3.6 17.6 8 19.2 11 17.6 M22.4 12.4 C20.4 17.6 16 19.2 13 17.6\" fill=\"none\" stroke=\"#4b3b22\" stroke-width=\"4.2\" stroke-linecap=\"round\"/>"
                + "<path d=\"M1.6 12.4 C3.6 17.6 8 19.2 11 17.6 M22.4 12.4 C20.4 17.6 16 19.2 13 17.6\" fill=\"none\" stroke=\"#ffc98a\" stroke-width=\"2.4\" stroke-linecap=\"round\"/>",
            ["gate"] = "<path d=\"M2.5 22 V7 A4.5 4.5 0 0 1 7 2.5 H17 A4.5 4.5 0 0 1 21.5 7 V22 Z\" fill=\"#f7c6e4\" stroke=\"#4b3b22\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>"
                + "<path d=\"M3.4 8.5 H20.6 M3.4 14 H20.6 M8 3 V22 M16 3 V22\" stroke=\"#c98ab8\" stroke-width=\"0.9\"/>"
                + "<path d=\"M7.6 22 V15 A4.4 4.4 0 0 1 16.4 15 V22 Z\" fill=\"#a8e6a0\" stroke=\"#4b3b22\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/>"
                + "<path d=\"M9.4 18.6 H14.4 M12.4 16.4 L14.6 18.6 L12.4 20.8\" fill=\"none\" stroke=\"#4b3b22\" stroke-width=\"1.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>",
            ["snooze"] = "<path d=\"M13.5 3.5 A9 9 0 1 0 20.5 16.5 A7.2 7.2 0 0 1 13.5 3.5 Z\" fill=\"#ffd84a\" stroke=\"#4b3b22\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>"
                + "<path d=\"M15 2.5 H19.5 L15 7.5 H19.5 M19.6 9 H22.6 L19.6 12.4 H22.6\" fill=\"none\" stroke=\"#4b3b22\" stroke-width=\"3\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>"
                + "<path d=\"M15 2.5 H19.5 L15 7.5 H19.5 M19.6 9 H22.6 L19.6 12.4 H22.6\" fill=\"none\" stroke=\"#8fb8ff\" stroke-width=\"1.4\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>",
        };
        static string Ink(string col) => string.IsNullOrEmpty(col) || col == "#4a1a73" ? WOOD_INK : col;

        // ---- Squishdoku's top pill (SdArt.Pill / TopHeartX / TopBarX / Bar, in its dp): the wooden plaque with its hearts
        // (the plaque's hearts, 20 dp, 2 apart) and its plush bar (176 wide), for the park games (2026-12-14, the user: their
        // widgets where Squishdoku has them) -------------------------------------------------------------------------------
        public const double PillDW = 2 + 8 + (3 * 20 + 2 * 2 + 10) + 176 + 8 + 2, PillDH = 46;
        /// <summary>The pill's width with its bar, or with the hearts alone (2026-12-14, the user: Hug It Out, Squish
        /// Elevator and Squeeze Through "don't need the progress bar").</summary>
        public static double PillDWFor(bool bar) => bar ? PillDW : 2 + 8 + (3 * 20 + 2 * 2) + 8 + 2;
        const string HEART_D = "M12 21 C5 15.5 2 12 2 7.8 C2 4.6 4.4 2.5 7.2 2.5 C9.2 2.5 11 3.6 12 5.4 C13 3.6 14.8 2.5 16.8 2.5 C19.6 2.5 22 4.6 22 7.8 C22 12 19 15.5 12 21 Z";
        /// <summary>The crib's dp a frame unit (its back button 48 dp is 10cqh).</summary>
        public double CribK => 10 * Cq / 48;
        /// <summary>The pill's top in the frame: its middle level with the back button's face.</summary>
        public double PillY => G.FY + 2.6 * Cq + (24 - PillDH / 2) * CribK;
        /// <summary>Squishdoku's top pill (PillDW x PillDH design dp) drawn into `s` at `k` units a dp: `hearts` of 3 left, the
        /// bar `frac` full.</summary>
        public static void TopPill(UiSvg s, double k, int hearts, double frac, bool bar = true, bool low = false, string[] plush = null, string lip = null)
        {
            double pw = PillDWFor(bar);
            var d = new UiSvg((float)pw, (float)PillDH);
            // (`plush`, `lip`: a game's own colours in place of the wood, a white ring round it: Who's Squished?'s machine)
            if (plush == null) Plaque(d, 0, 0, (float)pw, 43, 21.5f);
            else
            {
                d.Box(0, 3, (float)pw, 40, new BoxStyle { Background = lip, Radius = 20 });
                d.Box(0, 0, (float)pw, 40, new BoxStyle { Gradient = plush, GradientStops = new[] { 0f, 0.55f, 1f }, Radius = 20, BorderWidth = 2.5f, BorderColor = "#ffffff" });
                d.Box(16, 4, (float)pw - 32, 3, new BoxStyle { Background = "rgba(255,255,255,0.45)", Radius = 2 });
            }
            string ring = lip ?? WOOD_EDGE, slot = plush == null ? "rgba(107,68,38,0.3)" : "rgba(255,255,255,0.3)";
            for (int i = 0; i < 3; i++)
            {
                float hx = 10 + i * 22, hy = (43 - 20) / 2f, sc = 20 / 24f;
                d.Raw(i < hearts
                    ? $"<g transform=\"translate({F(hx)} {F(hy)}) scale({F(sc)})\"><path d=\"{HEART_D}\" fill=\"#ff4d7d\" stroke=\"#a3123f\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M6.5 7 C7 5.6 8.2 5 9.2 5.2\" stroke=\"#ffd6e4\" stroke-width=\"1.8\" stroke-linecap=\"round\" fill=\"none\"/></g>"
                    : $"<g transform=\"translate({F(hx)} {F(hy)}) scale({F(sc)})\"><path d=\"{HEART_D}\" fill=\"{slot}\" stroke=\"#ffffff\" stroke-width=\"2\"/></g>");
            }
            if (!bar) { s.Raw(Nest(d.Markup, s.NewId("tp") + "-", $"scale({F(k)})")); return; }
            // SdArt.Bar: its drop, the ring, the piping, the groove and the plush fill (green), its stitching and shine
            float bx = 10 + 74, by = 43 / 2f - 17 - 1, w = 176;
            const float gy = 9, gh = 16; float gx = 4.5f, gw = w - 9;
            d.Open($"transform=\"translate({F(bx)} {F(by)})\"");
            d.Box(0, 6.5f, w, 24, new BoxStyle { Background = "rgba(60,30,10,0.35)", Radius = 999 });
            d.Box(0, 4, w, 26, new BoxStyle { Background = ring, Radius = 999 });
            d.Box(2.25f, 6.25f, w - 4.5f, 21.5f, new BoxStyle { Background = "#ffffff", Radius = 999 });
            d.Box(gx - 0.75f, gy - 0.75f, gw + 1.5f, gh + 1.5f, new BoxStyle { Background = ring, Radius = 999 });
            d.Box(gx, gy, gw, gh, new BoxStyle { Gradient = new[] { "rgb(84,50,26)", "rgb(122,78,44)" }, Radius = 999 });
            double f = Math.Max(0, Math.Min(1, frac));
            if (f > 0.001)
            {
                float fw = (float)Math.Max(gh, gw * f);
                d.Box(gx, gy, fw, gh, new BoxStyle { Gradient = low ? new[] { "#f5a2ad", "#dc5a6c", "#a12d45" } : new[] { "#8ad8ae", "#3aa774", "#1f7650" }, Radius = 999 });   // (low: a clock's last 30 %, Squishdoku's ruby)
                if (fw > 16) d.Raw($"<path d=\"M{F(gx + 7)} {F(gy + gh * 0.66f)} H{F(gx + fw - 7)}\" stroke=\"rgba(255,255,255,0.75)\" stroke-width=\"1.2\" stroke-dasharray=\"3 2.4\" stroke-linecap=\"round\" fill=\"none\"/>");
                if (fw > 14) d.Box(gx + 6, gy + 2, fw - 12, 4.5f, new BoxStyle { Background = "rgba(255,255,255,0.5)", Radius = 9 });
            }
            d.Close();
            s.Raw(Nest(d.Markup, s.NewId("tp") + "-", $"scale({F(k)})"));
        }

        void TopBar(List<YardDraw> o, YardUi u, double now)
        {
            double pad = 2.6 * Cq, padX = 3 * Cq, gap = 2 * Cq, W = G.FW, d = 10 * Cq, k = d / 48;
            double bx = G.FX + padX, by = G.FY + pad;
            o.Add(Svg("back", bx, by, d, 52 * k, s => { CribBack(s, 0, 0, k); return s; }, 12, 1, Press("back", bx + d / 2, by + 26 * k)));
            Hits.Add(("back", bx, by, d, 52 * k));
            // the plaques, right to left: the time, then the score (43 design dp: the crib's pill)
            double ph = 43 * k * 0.92, pr = G.FX + W - padX, cy = by + 24 * k;
            if (!string.IsNullOrEmpty(u.Time))
            {
                var parts = new[] { (u.Time, u.Hurry ? HURRY_INK : WOOD_INK) };
                string ic = string.IsNullOrEmpty(u.TimeIcon) || !CounterIcons.ContainsKey(u.TimeIcon) ? null : u.TimeIcon;
                double lead = ic != null ? 32 : 0;
                if (_timeKey == null || _timeS != u.Time || _timeH != u.Hurry || _timeIc != ic) { _timeS = u.Time; _timeH = u.Hurry; _timeIc = ic; _timeKey = "time|" + u.Time + u.Hurry + "|" + ic; _timeW = WoodPillW(parts, ph, 0, ic != null ? 20 : 34, lead); }
                double w = _timeW;
                o.Add(Svg(_timeKey, pr - w, cy - ph * 20 / 43, w, ph, s => { WoodPill(s, w, ph, parts, 0, lead, ic); return s; }));
                pr -= w + 1.6 * Cq;
            }
            if (u.ComboN >= 0) pr = Combo(o, u, now, pr, cy - ph * 20 / 43, ph);
            if (!string.IsNullOrEmpty(u.Score))   // (none: Ping-Pong, its score its own plank; the user, 2026-12-15)
            {
                string sc = u.Score;
                var parts = new[] { (sc, WOOD_INK) };
                // the coins the game will pay, a coin on the left (the user, 2026-12-15): the coin zooms in and out as coins come in
                // (ygBump's .35 s ease-out, 1 -> 1.35 (40 %) -> 1), the plaque stays still
                const double CL = 32;
                if (_scoreKey == null || _scoreS != sc) { _scoreS = sc; _scoreKey = "score|" + sc; _scoreW = WoodPillW(parts, ph, 0, 20, CL); }
                double w = _scoreW, x = pr - w, kd = ph / 43, cs = 30 * kd;
                double bu = (now - _bumpAt) / 350, kk = 1;
                if (bu >= 0 && bu < 1) { double e = EaseOut(bu); kk = e < 0.4 ? 1 + 0.35 * (e / 0.4) : 1.35 - 0.35 * ((e - 0.4) / 0.6); }
                o.Add(Svg(_scoreKey, x, cy - ph * 20 / 43, w, ph, s => { WoodPill(s, w, ph, parts, 0, CL); return s; }));
                double ccx = x + (11 + 15) * kd, ccy = cy - ph * 20 / 43 + 20 * kd;
                o.Add(Svg("score-coin", ccx - cs / 2, ccy - cs / 2, cs, cs, s => { s.Raw(CoinSvg(0, 0, cs)); return s; }, 8, 1, About(ccx, ccy, kk)));
                pr = x - gap;
            }
            // 3 hearts top middle (ctx.hearts: Hoop Shot, Penalty Kick, Hopscotch, Bounce Up; the user, 2026-12-15): Squishdoku's
            // pill without its bar, shaking as one is lost, as the park games'
            if (u.Hearts >= 0)
            {
                if (_hearts >= 0 && u.Hearts < _hearts && !Behind) _heartAt = now;
                _hearts = u.Hearts;
                double hk = CribK, hw = PillDWFor(false) * hk, hh = PillDH * hk, hx = G.FX + (G.FW - hw) / 2, hy = PillY;
                double ht = now - _heartAt, sh = ht < 500 ? Math.Sin(ht / 28) * 1.2 * Cq * (1 - ht / 500) : 0;
                int n = Math.Max(0, Math.Min(3, u.Hearts));
                o.Add(Svg(HeartKeys[n], hx, hy, hw, hh, s => { TopPill(s, hk, n, 0, false); return s; }, 8, 1, Affine.Translate(sh, 0)));
            }
            else _hearts = -1;
            // the name: the crib's RoomTitle (26 design dp, its box 40.9 tall), after the button, centred on its face; a
            // long name shrinks to end before the plaques
            const float TH = 40.890625f;
            string title = u.Title ?? "";
            if (_ttlKey == null || _ttlS != title) { _ttlS = title; _ttlKey = "ttl|" + title; _ttlW = UiSvg.BoxWidth(title, TitleText) + 12; }
            double tx = bx + d + gap * 0.6, dwT = _ttlW;
            double kt = Math.Min(k, Math.Max(1, pr - tx) / dwT), tw = dwT * kt, th = TH * kt;
            if (!string.IsNullOrEmpty(u.Chip))
            {
                // the crib games' title box (Stack's / Sort's / Squishdoku's): the title, the chip's row (15 tall) 2 up into it
                var ct = ChipText;
                if (_chipKey == null || _chipT != title || _chipS != u.Chip || _chipCol != u.ChipColor) { _chipT = title; _chipS = u.Chip; _chipCol = u.ChipColor; _chipKey = "ttl|" + title + "|" + u.Chip + u.ChipColor; _chipW = UiSvg.BoxWidth(u.Chip, ct) + 2 * 6 + 2 * 2; }
                double uw = _chipW, bw = Math.Max(dwT, uw) + 4, bh = TH - 2 + 15;
                kt = Math.Min(k, Math.Max(1, pr - tx) / bw); tw = bw * kt; th = bh * kt;
                o.Add(Svg(_chipKey, tx, by + 26 * k - th / 2, tw, th, s =>
                {
                    var t = new UiSvg((float)bw, (float)bh);
                    RoomTitle(t, title, 0, 0);
                    t.Box(0, TH - 2, (float)uw, 15, new BoxStyle { Background = u.ChipColor, Radius = 999, BorderWidth = 2, BorderColor = "#ffffff" });
                    t.Text(u.Chip, 2 + 6, TH - 2 + 2, ct);
                    s.Raw(Nest(t.Markup, "ttl-", $"scale({F(kt)})"));
                    return s;
                }, 6));
                return;
            }
            o.Add(Svg(_ttlKey, tx, cy - th / 2, tw, th, s =>
            {
                var t = new UiSvg((float)dwT, TH);
                RoomTitle(t, title, 0, 0);
                s.Raw(Nest(t.Markup, "ttl-", $"scale({F(kt)})"));
                return s;
            }, 6));
        }

        // ---- the combo's counter (2026-12-22, the user: "a separate counter for them next to the regular counter"): left of
        // the counter, a wooden plaque with a flame, how many in a row and a bar filling towards the next coins; once it has won
        // some, a coin and how many. Up from 2 in a row (or once it has coins). A win's coins fly to it from the hoop. Each
        // part drawn once per change (a basket, a miss, coins landing) and only moved or faded between (OPTIMIZATION.md)
        const double FlyMs = 620, FlyGap = 70; const int FlyMax = 8;
        int _cbN, _cbId, _cbHad, _cbKN = -1, _cbKC, _cbKF; bool _cbUp; double _cbAt = -1e9, _cbHit = -1e9, _cbWon = -1e9, _cbLand = -1e9, _cbCut = -1e9; string _cbKey, _cbS; int _cbSN = -1; double _cbSW;
        static readonly string[] FlyKeys = { "cbfly0", "cbfly1", "cbfly2", "cbfly3", "cbfly4", "cbfly5", "cbfly6", "cbfly7" };
        double Combo(List<YardDraw> o, YardUi u, double now, double pr, double y, double ph)
        {
            if (!Behind)
            {
                if (u.ComboN > _cbN) _cbHit = now; else if (u.ComboN < _cbN && _cbN >= 2) _cbCut = now;
                _cbN = u.ComboN;
                if (u.ComboId < _cbId) { _cbHad = 0; _cbWon = -1e9; }   // (a new round)
                else if (u.ComboId > _cbId) { _cbHad = u.ComboCoins - u.ComboWon; _cbWon = now; }
                _cbId = u.ComboId;
                bool up = u.ComboN >= 2 || u.ComboCoins > 0;
                if (up != _cbUp) { _cbUp = up; _cbAt = now; }
            }
            double since = now - _cbAt, show = _cbUp ? Math.Min(1, since / 220) : 1 - Math.Min(1, since / 220);
            if (show <= 0) return pr;
            // the coins counted as the first of a win's lands
            bool flying = now - _cbWon < FlyMs; int coins = flying ? _cbHad : u.ComboCoins;
            if (coins > 0 && coins != _cbHad && !flying) { _cbLand = now; _cbHad = coins; }
            double kd = ph / 43, frac = u.ComboTo > u.ComboFrom ? Math.Max(0, Math.Min(1, (u.ComboN - u.ComboFrom) / (double)(u.ComboTo - u.ComboFrom))) : 0;
            bool on = u.ComboN > 0, money = u.ComboCoins > 0;
            if (_cbKey == null || _cbKN != u.ComboN || _cbKC != (money ? coins : -1) || _cbKF != u.ComboFrom) { _cbKN = u.ComboN; _cbKC = money ? coins : -1; _cbKF = u.ComboFrom; _cbKey = "combo|" + _cbKN + "|" + _cbKC + "|" + _cbKF; }
            const double TX = 44, TW = 44, CX = TX + TW + 8, CS = 24;   // dp: the words' left and width, the coin's left and size
            // (its number and width made once a change, not every frame)
            if (money && _cbSN != coins) { _cbSN = coins; _cbS = coins.ToString(CultureInfo.InvariantCulture); _cbSW = UiSvg.BoxWidth(_cbS, WoodText); }
            string cs = money ? _cbS : null;
            double cw = money ? CS + 4 + Math.Max(12, _cbSW) + 14 : 6, dw = CX + cw, w = dw * kd, x = pr - w;
            // (a miss: a little shake as the streak goes)
            double ct = now - _cbCut, sh = ct < 400 ? Math.Sin(ct / 26) * 0.9 * Cq * (1 - ct / 400) : 0;
            var M = Affine.Translate(sh, 0) * About(x + w / 2, y + ph / 2, 0.7 + 0.3 * EaseOut(show));
            int n = u.ComboN;
            o.Add(Svg(_cbKey, x, y, w, ph, s =>
            {
                var d = new UiSvg((float)dw, 43);
                Plaque(d, 0, 0, (float)dw, 40, 20);
                var t = new TextStyle { Font = WoodText.Font, Size = WoodText.Size, LetterSpacing = WoodText.LetterSpacing, Color = on ? "#c23a00" : "#a07a55" };
                float lb = UiSvg.LineBox(t);
                d.Text("×" + n, (float)TX, (float)(16 - lb / 2), t, (float)TW, 0.5f);
                d.Box((float)TX, 27.5f, (float)TW, 6.5f, new BoxStyle { Background = "#7a4e2c", Radius = 999 });
                if (frac > 0) d.Box((float)TX + 1, 28.5f, (float)Math.Max(4.5, (TW - 2) * frac), 4.5f, new BoxStyle { Gradient = new[] { "#ffd84a", "#ff8a1e" }, Radius = 999 });
                if (money) d.Text(cs, (float)(CX + CS + 4), (float)(20 - lb / 2), new TextStyle { Font = WoodText.Font, Size = WoodText.Size, LetterSpacing = WoodText.LetterSpacing, Color = WOOD_INK });
                s.Raw(Nest(d.Markup, s.NewId("cb") + "-", $"scale({F(kd)})"));
                return s;
            }, 8, show, M));
            // the flame: bumped by each one in a row, grey with none
            double fs = 30 * kd, fx = x + 11 * kd, fy = y + 5 * kd;
            o.Add(Svg(on ? "cbflame|1" : "cbflame|0", fx, fy, fs, fs, s => { s.Raw($"<g transform=\"scale({F(fs / 24)})\">{(on ? FLAME : FLAME_OUT)}</g>"); return s; }, 8, show, M * About(fx + fs / 2, fy + fs * 0.8, Bump(now - _cbHit, 0.4))));
            double ccx = x + (CX + CS / 2) * kd, ccy = y + 20 * kd, cz = CS * kd;
            if (money) o.Add(Svg("cbcoin", ccx - cz / 2, ccy - cz / 2, cz, cz, s => { s.Raw(CoinSvg(0, 0, cz)); return s; }, 8, show, M * About(ccx, ccy, Bump(now - _cbLand, 0.45))));
            // a win's coins: out of the hoop one after another, up and over into the counter's coin
            double ft = now - _cbWon;
            if (ft < FlyMs + FlyGap * FlyMax && _cbId > 0)
            {
                double x0 = G.FX + G.FW * u.ComboX / 780, y0 = G.FY + G.FH * u.ComboY / 360, big = 7 * Cq;
                for (int i = 0; i < Math.Min(FlyMax, u.ComboWon); i++)
                {
                    double p = (ft - i * FlyGap) / FlyMs; if (p <= 0 || p >= 1) continue;
                    double e = p * p * (3 - 2 * p), px = x0 + (ccx - x0) * e, py = y0 + (ccy - y0) * e - Math.Sin(p * Math.PI) * 13 * Cq, z = Math.Min(1, p / 0.15) * (1 + (cz / big - 1) * e);
                    o.Add(Svg(FlyKeys[i], 0, 0, big, big, s => { s.Raw(CoinSvg(0, 0, big)); return s; }, 8, 1, Affine.Translate(px, py) * Affine.ScaleBy(z, z) * Affine.Translate(-big / 2, -big / 2)));
                }
            }
            return x - 1.6 * Cq;
        }
        // ygBump's shape: 1 -> 1 + a (40 %) -> 1 in .35 s
        static double Bump(double ms, double a) { double b = ms / 350; if (b < 0 || b >= 1) return 1; double e = EaseOut(b); return e < 0.4 ? 1 + a * (e / 0.4) : 1 + a * (1 - (e - 0.4) / 0.6); }
        const string FLAME_D = "M12.4 1.6 C13.2 5.4 19.6 8.6 19.6 15 C19.6 19.6 16.2 22.6 12 22.6 C7.8 22.6 4.4 19.6 4.4 15 C4.4 11.8 6 9.6 7.6 8 C7.8 9.8 8.6 10.8 9.6 11 C9.2 7.4 10.2 4 12.4 1.6 Z",
            FLAME_IN = "M12.2 11.4 C12.8 13.4 15.6 14.6 15.6 17.6 C15.6 19.8 14 21.2 12 21.2 C10 21.2 8.4 19.8 8.4 17.6 C8.4 15.8 9.4 14.8 10.2 14 C10.4 14.8 10.8 15.2 11.2 15.2 C11 13.8 11.4 12.4 12.2 11.4 Z";
        const string FLAME = "<path d=\"" + FLAME_D + "\" fill=\"#ff7a1a\" stroke=\"#4b3b22\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/><path d=\"" + FLAME_IN + "\" fill=\"#ffe36e\"/>",
            FLAME_OUT = "<path d=\"" + FLAME_D + "\" fill=\"#d8c3a5\" stroke=\"#8d7658\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/><path d=\"" + FLAME_IN + "\" fill=\"#efe2cc\"/>";

        // the hint: bottom right (right 3cqh, bottom 2.6cqh, at most 44 % wide), Nunito 800 3.6cqh / 1.25, white with
        // its shadows, right-aligned lines
        void Hint(List<YardDraw> o, YardUi u)
        {
            if (string.IsNullOrEmpty(u.Hint)) return;
            // (2026-12-27: its lines and their widths worked out once a hint)
            if (_hintKey == null || _hintS != u.Hint) HintLines(u.Hint);
            var t = _hintT; var lines = _hintL; double w = _hintW, lh = Lh(t), h = lines.Count * lh, x = G.FX + G.FW - 3 * Cq - w, y = G.FY + G.FH - 2.6 * Cq - h;
            o.Add(Svg(_hintKey, x, y, w, h, s => { for (int i = 0; i < lines.Count; i++) s.Text(lines[i], 0, (float)(i * lh), t, (float)w, 1); return s; }, 10));
        }
        string _hintS, _hintKey; TextStyle _hintT; List<string> _hintL; double _hintW;
        void HintLines(string hint)
        {
            var t = T(Nun8, 3.6, "#ffffff", 1.25);
            t.Shadows = new[] { new Shadow("rgba(40,60,20,0.6)", 0, 1, 0), new Shadow("rgba(40,60,20,0.45)", 0, 0, 6) };
            double maxW = G.FW * 0.44;
            var lines = Wrap(hint, t, maxW);
            double w = 0; foreach (var l in lines) w = Math.Max(w, UiSvg.BoxWidth(l, t));
            _hintS = hint; _hintKey = "hint|" + hint; _hintT = t; _hintL = lines; _hintW = w;
        }

        // (2026-11-28) the lines kept by text, font, size, spacing and width: the intro's sheet wrapped its rules again every
        // frame, measuring each word: ~14 % of the A15's main thread while the sheet was up
        static readonly Dictionary<string, List<string>> _wraps = new Dictionary<string, List<string>>();
        static List<string> Wrap(string text, TextStyle t, double maxW)
        {
            string key = t.Font + "|" + t.Size.ToString("R", CultureInfo.InvariantCulture) + "|" + t.LetterSpacing.ToString("R", CultureInfo.InvariantCulture) + "|" + maxW.ToString("R", CultureInfo.InvariantCulture) + "|" + text;
            if (_wraps.TryGetValue(key, out var had)) return new List<string>(had);
            var made = WrapNew(text, t, maxW);
            if (_wraps.Count >= 256) _wraps.Clear();
            _wraps[key] = made;
            return new List<string>(made);
        }
        static List<string> WrapNew(string text, TextStyle t, double maxW)
        {
            var lines = new List<string>(); string cur = "";
            foreach (var w in (text ?? "").Split(' '))
            {
                var tr = cur.Length == 0 ? w : cur + " " + w;
                if (cur.Length > 0 && UiSvg.Width(tr, t) > maxW + 0.01) { lines.Add(cur); cur = w; } else cur = tr;
            }
            if (cur.Length > 0) lines.Add(cur);
            return lines;
        }

        // ---- the games' own: pills (inline styles in page px) and Hopscotch's buttons ------------------------------------
        static Dictionary<string, string> Css(string css)
        {
            var d = new Dictionary<string, string>();
            foreach (var part in (css ?? "").Split(';'))
            {
                int i = part.IndexOf(':'); if (i < 0) continue;
                d[part.Substring(0, i).Trim()] = part.Substring(i + 1).Trim();
            }
            return d;
        }
        static double Num(string v, double d = 0) { if (v == null) return d; var s = v.Replace("px", "").Replace("%", "").Trim(); return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var n) ? n : d; }

        // (2026-12-27) a pill's place, size and words, worked out again only when it changes (its style was taken apart and its
        // words measured every frame). Its key has its marks' colours too: two pills of the same text with other colours were
        // one picture.
        sealed class PillAt
        {
            public string Css, Text, Key; public List<(string text, string color)> Spans; public Func<UiSvg, UiSvg> Draw; public double X, Y, W, H;
            public bool Is(YardUi.Pill p)
            {
                if (Css != p.Css || Text != p.Text || Spans.Count != p.Spans.Count) return false;
                for (int i = 0; i < Spans.Count; i++) if (Spans[i].text != p.Spans[i].text || Spans[i].color != p.Spans[i].color) return false;
                return true;
            }
        }
        readonly List<PillAt> _pills = new List<PillAt>();
        void Extras(List<YardDraw> o, YardUi u)
        {
            for (int i = 0; i < u.Pills.Count; i++)
            {
                if (i == _pills.Count) _pills.Add(null);
                var at = _pills[i];
                if (at == null || !at.Is(u.Pills[i])) _pills[i] = at = PlacePill(i, u.Pills[i]);
                o.Add(Svg(at.Key, at.X, at.Y, at.W, at.H, at.Draw));
            }
            Bar(o, u);
        }
        PillAt PlacePill(int i, YardUi.Pill p)
        {
            {
                var c = Css(p.Css);
                double size = Num(c.TryGetValue("font-size", out var fs) ? fs : null, 4.4 * Cq);
                var pad = (c.TryGetValue("padding", out var pd) ? pd : "").Split(' ');
                double py = pad.Length > 0 ? Num(pad[0], 1.4 * Cq) : 1.4 * Cq, px = pad.Length > 1 ? Num(pad[1], 2.8 * Cq) : py;
                double gap = c.TryGetValue("gap", out var gp) ? Num(gp) : 0;
                var t = new TextStyle { Font = Fred, Size = (float)size, Color = "#4a1a73", LineHeight = (float)size };
                // its words: the spans (each its colour, `gap` apart) or the text
                var parts = new List<(string text, string col)>();
                if (p.Spans.Count > 0) foreach (var sp in p.Spans) parts.Add((sp.text, string.IsNullOrEmpty(sp.color) ? "#4a1a73" : sp.color)); else parts.Add((p.Text, "#4a1a73"));
                double tw = -gap; foreach (var pp in parts) tw += UiSvg.BoxWidth(pp.text, t) + gap;
                double cw = c.ContainsKey("display") ? tw : Math.Max(11 * Cq, tw);   // (min-width 11cqh: a block pill; the flex one is as wide as its marks)
                double h = (size + 2 * py) * 1.15, w = Math.Max(cw + 2 * px, WoodPillW(parts, h, gap * 43 / h, c.ContainsKey("display") ? 0 : 34));
                double x = c.TryGetValue("right", out var rt) && rt != "auto" ? G.FX + G.FW - G.FW * Num(rt) / 100 - w : G.FX + G.FW * Num(c.TryGetValue("left", out var lf) ? lf : "50") / 100 - (c.ContainsKey("transform") ? w / 2 : 0);
                double y = G.FY + G.FH * Num(c.TryGetValue("top", out var tp) ? tp : "12.5") / 100;
                var key = "pill" + i + "|" + p.Css + "|" + p.Text;
                foreach (var sp in p.Spans) key += "|" + sp.text + sp.color;
                return new PillAt
                {
                    Css = p.Css, Text = p.Text, Spans = new List<(string, string)>(p.Spans), Key = key, X = x, Y = y, W = w, H = h,
                    Draw = s =>
                    {
                        // (2026-12-14: the hub's wooden plaque, as the top bar's)
                        var wp = new List<(string text, string col)>(); foreach (var pp in parts) wp.Add((pp.text, Ink(pp.col)));
                        WoodPill(s, w, h, wp, gap * 43 / h);
                        return s;
                    },
                };
            }
        }
        void Bar(List<YardDraw> o, YardUi u)
        {
            if (u.Bar != null && u.Bar.List.Count > 0)
            {
                // Hopscotch's bar: right 2.5 %, 40 % wide, bottom 4 %, gap 3 %; each button flex 1 (at most 30 %), 1.65 : 1,
                // 22 % corners, white, its colour's lip (1.2cqw), its icon (46 %) over its word (clamp(12px, 4.6cqw, 20px))
                var bar = u.Bar; int n = bar.List.Count;
                double bw = G.FW * 0.40, gap = bw * 0.03, cqw = G.FW / 100;
                double each = Math.Min(bw * 0.30, (bw - gap * (n - 1)) / n), bh = each / 1.65;
                double x0 = G.FX + G.FW - G.FW * 0.025 - bw + (bw - (each * n + gap * (n - 1))) / 2, y0 = G.FY + G.FH - G.FH * 0.04 - bh;
                double fs = Math.Max(12, Math.Min(20, 4.6 * cqw));
                for (int i = 0; i < n; i++)
                {
                    var b = bar.List[i]; double x = x0 + i * (each + gap); string id = "btn:" + i;
                    double ic = bh * 0.46, lineH = fs, gapV = bh * 0.04, total = ic + gapV + lineH, top = (bh - total) / 2;
                    o.Add(Svg("btn" + i + "|" + b.Label + b.Color + "|" + b.Icon, x, y0, each, bh, s =>
                    {
                        s.Box(0, 0, (float)each, (float)bh, new BoxStyle { Background = "#ffffff", Radius = (float)(Math.Min(each, bh) * 0.22), Radii = new[] { (float)(each * 0.22), (float)(each * 0.22), (float)(each * 0.22), (float)(each * 0.22) }, Shadows = new[] { new Shadow(b.Color, 0, (float)(1.2 * cqw), 0) } });
                        if (!string.IsNullOrEmpty(b.Icon)) s.Raw(Icon(b.Icon.Replace("currentColor", b.Color), (each - ic) / 2, top, ic, ic));
                        s.Text(b.Label, 0, (float)(top + ic + gapV), new TextStyle { Font = Fred, Size = (float)fs, Color = b.Color, LineHeight = (float)fs }, (float)each, 0.5f);
                        return s;
                    }, 8, 1, Press(id, x + each / 2, y0 + bh / 2)));
                    Hits.Add((id, x, y0, each, bh));
                }
            }
        }

        // Slide & Splash's lane arrows (yg-slide.js .ygs-btn: 18cqh rounds 3.5 % in from the stage's left and right edges,
        // halfway up), since 2026-12-14 (the user: the sled's arrow keys "match the style and texture") the crib's round
        // button, as the back button: its dark lip 4/48 down, the white ring, the orange face and a white chevron with its
        // brown drop; pressed (held) at 0.92
        void Pad(List<YardDraw> o, YardUi u)
        {
            double d = 18 * Cq, k = d / 48;
            for (int i = 0; i < u.Pad.Count; i++)
            {
                var (right, _) = u.Pad[i]; string id = "pad:" + i;
                double x = right ? G.FX + G.FW * (1 - 0.035) - d : G.FX + G.FW * 0.035, y = G.FY + G.FH * 0.5 - 9 * Cq;
                o.Add(Svg("pad" + i + "|" + right, x, y, d, 52 * k, s => { CribRound(s, 0, 0, k, right ? 1 : -1); return s; }, 8, 1, Press(id, x + d / 2, y + 26 * k)));
                Hits.Add((id, x, y, d, d));
            }
        }

        /// <summary>The crib's round button (48 x 52 design dp) with a chevron pointing `dir` (-1 left, 1 right).</summary>
        static void CribRound(UiSvg s, double x, double y, double k, int dir)
        {
            var id = s.NewId("cr");
            s.Def($"<linearGradient id=\"{id}\" gradientUnits=\"userSpaceOnUse\" x1=\"24\" y1=\"4\" x2=\"24\" y2=\"44\"><stop offset=\"0\" stop-color=\"rgb(255,224,184)\"/><stop offset=\"0.55\" stop-color=\"rgb(255,171,92)\"/><stop offset=\"1\" stop-color=\"rgb(232,134,42)\"/></linearGradient>");
            string face = CRIB_FACE.Replace("url(#cribg)", "url(#" + id + ")");
            int c = face.IndexOf("<path d=\"M27 16.5", StringComparison.Ordinal);
            face = face.Substring(0, c);
            string chev = dir < 0 ? "M27 {0} L19 {1} L27 {2}" : "M21 {0} L29 {1} L21 {2}";
            string a = string.Format(chev, 16.5, 24.5, 32.5), b = string.Format(chev, 15, 23, 31);
            s.Raw($"<g transform=\"translate({F(x)} {F(y)}) scale({F(k)})\"><circle cx=\"24\" cy=\"28\" r=\"24\" fill=\"rgb(91,58,41)\"/>{face}"
                + $"<path d=\"{a}\" stroke=\"#9c5a12\" stroke-width=\"3.6\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>"
                + $"<path d=\"{b}\" stroke=\"#ffffff\" stroke-width=\"3.6\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
        }

        static string Icon(string svg, double x, double y, double w, double h)
        {
            int a = svg.IndexOf("<svg", StringComparison.Ordinal); if (a < 0) return "";
            int b = svg.IndexOf('>', a);
            return $"<svg x=\"{F(x)}\" y=\"{F(y)}\" width=\"{F(w)}\" height=\"{F(h)}\"" + svg.Substring(a + 4, b - a - 4) + svg.Substring(b);
        }

        // ---- the toasts (ygToast: 1 s, 1.4 s when big, ease-out between keys) -------------------------------------------
        void Toasts(List<YardDraw> o, YardUi u, double now)
        {
            if (u.Toasts.Count == 0 && _toastAt.Count == 0) return;
            var seen = new HashSet<int>();
            foreach (var t in u.Toasts)
            {
                seen.Add(t.Id);
                if (!_toastAt.TryGetValue(t.Id, out var t0)) _toastAt[t.Id] = t0 = now;
                double dur = t.Big ? 1400 : 1000, p = Math.Min(1, (now - t0) / dur);
                double size = (t.Big ? 12 : 6) * Cq;
                var f = UiFont.Get(Fred);
                double w = f.BoxWidth(t.Text, (float)size, 0), h = size;   // (line-height 1)
                // the keys: opacity 0 / 18 % 1 / 75 % 1 / 100 % 0; transform 0 (-30 %, 0.6) / 18 % (-50 %, 1.12) / 30 %
                // (-50 %, 1) / 100 % (-110 %, 1)
                double op = Seg(p, new[] { 0, 0.18, 0.75, 1 }, new[] { 0.0, 1, 1, 0 });
                double ty = Seg(p, new[] { 0, 0.18, 0.30, 1 }, new[] { -0.3, -0.5, -0.5, -1.1 }), sc = Seg(p, new[] { 0, 0.18, 0.30, 1 }, new[] { 0.6, 1.12, 1, 1 });
                double cx = G.FX + G.FW * t.X / 100, cy = G.FY + G.FH * t.Y / 100;
                double sw = 0.5 * Cq;
                var M = Affine.Translate(cx, cy) * Affine.Translate(-w / 2, ty * h) * About(w / 2, h / 2, sc);
                o.Add(Svg("toast" + t.Id + "|" + t.Text + t.Color + t.Big, 0, 0, w, h, s =>
                {
                    float base_ = UiSvg.Baseline(new TextStyle { Font = Fred, Size = (float)size, LineHeight = (float)size }, 0);
                    s.Glyphs(t.Text, 0, base_, Fred, (float)size, 0, "#4a1a73", $"stroke=\"#4a1a73\" stroke-width=\"{F(sw * f.UnitsPerEm / size)}\" stroke-linejoin=\"round\"");
                    s.Glyphs(t.Text, 0, base_, Fred, (float)size, 0, t.Color);
                    return s;
                }, 12, op, M));
            }
            foreach (var id in new List<int>(_toastAt.Keys)) if (!seen.Contains(id)) _toastAt.Remove(id);
        }
        static double Seg(double p, double[] at, double[] v)
        {
            int i = 1; while (i < at.Length - 1 && p > at[i]) i++;
            double u = Math.Max(0, Math.Min(1, (p - at[i - 1]) / (at[i] - at[i - 1])));
            return v[i - 1] + (v[i] - v[i - 1]) * EaseOut(u);
        }

        // ---- the app's lettering (games.js sqTitle: OutlinedTitle) ---------------------------------------------------------
        static readonly Dictionary<string, string[]> FILLS = new Dictionary<string, string[]> { ["gold"] = new[] { "#fff09a", "#ffd21e", "#ff8a00" }, ["orange"] = new[] { "#ffc98a", "#ff9a3c", "#e05a10" } };   // (2026-12-15, the user: the titles read white on the cream card: the tops were near-white)
        // `text` upper case at `size` cqh, centred in a `w` wide box (its height 1.42 x size), its baseline at 1.06 x size:
        // a deep drop, a brown halo, a white outline, the gradient letters (letter-spacing .03em)
        void Title(UiSvg s, string text, string fill, double size, double x, double y, double w, string id)
        {
            var T0 = (text ?? "").ToUpperInvariant();
            double px = size * Cq, ls = 0.03 * px;
            var f = UiFont.Get(Fred);
            double tw = f.BoxWidth(T0, (float)px, (float)ls) - ls;   // (text-anchor middle: the advance less the last spacing)
            double x0 = x + w / 2 - tw / 2, base_ = y + size * 1.06 * Cq;
            var cols = FILLS.TryGetValue(fill, out var c) ? c : FILLS["gold"];
            string St(string col, double k) => $"stroke=\"{col}\" stroke-width=\"{F(k * f.UnitsPerEm)}\" stroke-linejoin=\"round\"";
            s.Open($"transform=\"translate(0 {F(size * 0.15 * Cq)})\"");
            s.Glyphs(T0, (float)x0, (float)base_, Fred, (float)px, (float)ls, "#3f2412", St("#3f2412", 0.34));
            s.Close();
            s.Glyphs(T0, (float)x0, (float)base_, Fred, (float)px, (float)ls, BROWN, St(BROWN, 0.34));
            s.Glyphs(T0, (float)x0, (float)base_, Fred, (float)px, (float)ls, "#ffffff", St("#ffffff", 0.2));
            Gradient(s, T0, x0, base_, px, ls, cols, id);
        }

        // letters with a top-to-bottom gradient of three colours, from x0 on the line `base_`
        static void Gradient(UiSvg s, string T0, double x0, double base_, double px, double ls, string[] cols, string id)
        {
            var f = UiFont.Get(Fred); double tw = f.BoxWidth(T0, (float)px, (float)ls) - ls;
            // (the gradient spans the text's box, its advance by the font's ascent and descent, as Chrome maps a text's
            // objectBoundingBox paint)
            double asc = f.Ascender * px / f.UnitsPerEm, desc = -f.Descender * px / f.UnitsPerEm;
            s.Def($"<linearGradient id=\"{id}\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"{F(base_ - asc)}\" x2=\"0\" y2=\"{F(base_ + desc)}\"><stop offset=\"0\" stop-color=\"{cols[0]}\"/><stop offset=\"0.5\" stop-color=\"{cols[1]}\"/><stop offset=\"1\" stop-color=\"{cols[2]}\"/></linearGradient>");
            // the gradient letters: a box painted with it, cut to the glyphs (a fill on the glyphs themselves would map the
            // gradient in each glyph's own flipped units)
            var clip = new UiSvg(1, 1); clip.Glyphs(T0, (float)x0, (float)base_, Fred, (float)px, (float)ls, "#000");
            var cm = clip.Markup; int ca = cm.IndexOf("<defs>", StringComparison.Ordinal) + 6, cb = cm.IndexOf("</defs>", StringComparison.Ordinal);
            string glyphDefs = cm.Substring(ca, cb - ca).Replace("id=\"gl", "id=\"" + id + "gl"), glyphs = cm.Substring(cb + 7, cm.LastIndexOf("</svg>", StringComparison.Ordinal) - cb - 7).Replace("href=\"#gl", "href=\"#" + id + "gl");
            s.Def(glyphDefs + $"<clipPath id=\"{id}c\">{glyphs}</clipPath>");
            s.Raw($"<rect x=\"{F(x0 - px)}\" y=\"{F(base_ - asc - px)}\" width=\"{F(tw + 2 * px)}\" height=\"{F(asc + desc + 2 * px)}\" fill=\"url(#{id})\" clip-path=\"url(#{id}c)\"/>");
        }

        // (2026-12-23, the user: "the same color and style as the coin itself") a line in the coin's gold: its dark rim round the letters,
        // a thin light edge inside it, then its gold top to bottom; `x` the left edge, `mid` the line's middle
        static readonly string[] COIN_GOLD = { "#ffe79a", "#fdc33f", "#e8921a" };
        const string COIN_RIM = "#8a4b0c", COIN_EDGE = "#fff3bf";
        static double CoinTextW(string text, double px) => UiFont.Get(Fred).BoxWidth(text, (float)px, (float)(0.03 * px));
        static void CoinText(UiSvg s, string text, double x, double mid, double px, string id)
        {
            var f = UiFont.Get(Fred); double ls = 0.03 * px, base_ = mid + 0.35 * px;
            string St(string col, double k) => $"stroke=\"{col}\" stroke-width=\"{F(k * f.UnitsPerEm)}\" stroke-linejoin=\"round\"";
            s.Open($"transform=\"translate(0 {F(0.07 * px)})\""); s.Glyphs(text, (float)x, (float)base_, Fred, (float)px, (float)ls, COIN_RIM, St(COIN_RIM, 0.2)); s.Close();
            s.Glyphs(text, (float)x, (float)base_, Fred, (float)px, (float)ls, COIN_RIM, St(COIN_RIM, 0.2));
            s.Glyphs(text, (float)x, (float)base_, Fred, (float)px, (float)ls, COIN_EDGE, St(COIN_EDGE, 0.06));
            Gradient(s, text, x, base_, px, ls, COIN_GOLD, id);
        }

        /// <summary>(2026-12-12, the park's quick games: Games/Park) a name in the app's lettering (Title) on its own, `size`
        /// cqh, centred in a `w` pu wide box at (x, y) pu; fill "gold" or "orange".</summary>
        public YardDraw Lettering(string key, string text, string fill, double size, double x, double y, double w, double opacity = 1) =>
            Svg("let|" + key + "|" + text + fill + F(size), x, y, w, size * 1.42 * Cq, s => { Title(s, text, fill, size, 0, 0, w, "let" + key); return s; }, 20, opacity);

        /// <summary>(Games/Park) the app's cream card, as the sheet's and the results' (games.js CARD).</summary>
        public BoxStyle CardStyle() => Card();

        // the app's card (games.js CARD: cream, a white edge, the brown ring and lip, a soft shadow; 8cqh corners)
        BoxStyle Card(bool soft = true) => new BoxStyle
        {
            Gradient = new[] { "#fffaf0", "#fff1dc", "#f6e2c4" }, GradientStops = new[] { 0f, 0.55f, 1f }, Radius = (float)(8 * Cq),
            BorderWidth = (float)B85, BorderColor = "#ffffff",
            Shadows = soft ? new[] { new Shadow(BROWN, 0, 0, 0, (float)(0.85 * Cq)), new Shadow(BROWN, 0, (float)(2.2 * Cq), 0, (float)(0.85 * Cq)), new Shadow("rgba(40,16,4,0.35)", 0, (float)(5 * Cq), (float)(12 * Cq)) }
                : new[] { new Shadow(BROWN, 0, 0, 0, (float)(0.85 * Cq)), new Shadow(BROWN, 0, (float)(2.2 * Cq), 0, (float)(0.85 * Cq)) },
        };
        /// <summary>(round 6) Card()'s soft shadow alone, drawn a quarter of the size `w` x `h` (to be scaled up 4x).</summary>
        BoxStyle CardSoftQuarter() => new BoxStyle
        {
            Background = "#f6e2c4", Radius = (float)(8 * Cq / 4),
            Shadows = new[] { new Shadow("rgba(40,16,4,0.35)", 0, (float)(5 * Cq / 4), (float)(12 * Cq / 4)) },
        };

        // the app's SdButton (games.js .yg-btn: gold, or cream with brown words): a white edge, a darker ring and lip, the
        // shine (::before) over the top, the words in capitals (Fredoka 700, letter-spacing .03em)
        void Btn(UiSvg s, string label, double x, double y, double w, double h, double fontCq, bool gold)
        {
            string ring = gold ? "#9c4d06" : BROWN;
            s.Box((float)x, (float)y, (float)w, (float)h, new BoxStyle
            {
                Gradient = gold ? new[] { "#fff7b0", "#ffd23a", "#ff9c0a" } : new[] { "#ffffff", "#fff6e8", "#f3dfbd" }, GradientStops = new[] { 0f, 0.5f, 1f },
                Radius = 999, BorderWidth = (float)B85, BorderColor = "#ffffff",
                Shadows = new[] { new Shadow(ring, 0, 0, 0, (float)(0.75 * Cq)), new Shadow(ring, 0, (float)(1.5 * Cq), 0, (float)(0.75 * Cq)) },
            });
            double b = B85, iw = w - 2 * b, ih = h - 2 * b;
            s.Box((float)(x + b + iw * 0.08), (float)(y + b + 0.5 * Cq), (float)(iw * 0.84), (float)(ih * 0.42), new BoxStyle { Background = "rgba(255,255,255,0.45)", Radius = 999 });
            var t = T(Fred, fontCq, gold ? "#ffffff" : BROWN, 1, 0.03 * fontCq * Cq);
            if (gold)
            {
                double a = 0.45 * Cq, c = 0.32 * Cq;
                t.Shadows = new[] { new Shadow("#9c4d06", (float)-a, 0, 0), new Shadow("#9c4d06", (float)a, 0, 0), new Shadow("#9c4d06", 0, (float)-a, 0), new Shadow("#9c4d06", 0, (float)a, 0),
                    new Shadow("#9c4d06", (float)-c, (float)-c, 0), new Shadow("#9c4d06", (float)c, (float)-c, 0), new Shadow("#9c4d06", (float)-c, (float)c, 0), new Shadow("#9c4d06", (float)c, (float)c, 0) };
            }
            string L = (label ?? "").ToUpperInvariant();
            s.Text(L, (float)(x + b), (float)(y + b + (ih - Lh(t)) / 2), t, (float)iw, 0.5f);
        }
        double BtnW(string label, double fontCq, double padX) { var t = T(Fred, fontCq, "#fff", 1, 0.03 * fontCq * Cq); return UiSvg.BoxWidth((label ?? "").ToUpperInvariant(), t) + 2 * padX * Cq + 2 * B85; }

        // ygPop .35s cubic-bezier(.2,1.4,.4,1): scale 0.7 -> 1, opacity 0 -> 1
        (double k, double op) PopAt(double now) { double p = Math.Min(1, Math.Max(0, (now - _cardAt) / 350)), e = Pop(p); return (0.7 + 0.3 * e, Math.Min(1, e)); }

        // ---- the intro's how-to sheet (down the right: right / top / bottom 3cqh, 43 % wide, a flex column centred) ------
        void Sheet(List<YardDraw> o, YardUi u, double now)
        {
            var I = u.IntroSheet ?? new YardUi.Intro();
            // (Popup: the game dimmed under the card, the whole frame: the park cards' dim)
            if (Popup) o.Add(Svg("idim", G.FX, G.FY, G.FW, G.FH, s => s.Box(0, 0, (float)G.FW, (float)G.FH, new BoxStyle { Background = "rgba(50,24,6,0.45)", Radius = (float)YardGeom.Round }), 0, PopAt(now).op));
            double d = 10 * Cq, bx = G.FX + 3 * Cq, by = G.FY + 3 * Cq;
            o.Add(Svg("iback", bx, by, d, d, s => { Orb(s, 0, 0); return s; }, 12, 1, Press("iback", bx + d / 2, by + d / 2)));
            Hits.Add(("iback", bx, by, d, d));
            double w = G.FW * (Popup ? 0.5 : 0.43), x = Popup ? G.FX + (G.FW - w) / 2 : G.FX + G.FW - 3 * Cq - w, y = G.FY + 3 * Cq, h = G.FH - 6 * Cq;
            double b = B85, padT = 3 * Cq, padB = 4 * Cq, padX = 5 * Cq, cw = w - 2 * b - 2 * padX;
            // the column's parts and their heights
            double titleH = 6.4 * 1.42 * Cq;
            // (2026-12-13) the rules' size: 3.4cqh, smaller (down to 2.6cqh, the gaps with it) when the column is taller than
            // the card (two option rows under a long how-to: the Best line ran off the card's foot)
            double inner = h - 2 * b - padT - padB, hs = 3.4, gk = 1;
            TextStyle ht; double disc, textW, lh, listH, total; List<List<string>> rules;
            var ot = T(Nun8, 3.2, BROWN, 1);
            // the option rows: the styles ("opt:i") and (2026-12-13) a game's run lengths ("len:i"), each its own row
            var rowsOf = new List<(string pre, List<(string label, bool on, string need)> L)>();
            // (2026-12-13: moved to the choosing screen, Picker: the sheet keeps only the how-to and PLAY)
            double optH1 = 3.2 * Cq + 2 * 1.6 * Cq + 2 * Bw(0.6 * Cq), rowGap = 1.2 * Cq;
            double optH = rowsOf.Count > 0 ? rowsOf.Count * optH1 + (rowsOf.Count - 1) * rowGap : 0;
            double goH = 5.6 * Cq + 2 * 2.8 * Cq + 2 * b;
            // (2026-12-19) the park games: HOW TO PLAY (the pictures) over PLAY, the rules not written out
            double howH = I.HowBtn ? 4.4 * Cq + 2 * 2.2 * Cq + 2 * b : 0, howGap = I.HowBtn ? 2.4 * Cq : 0;
            var bt = T(Nun8, 3.2, "#9a6a3a", 1);
            while (true)
            {
                ht = T(Nun8, hs, INK, 1.32); disc = 7 * Cq * hs / 3.4; textW = cw - disc - 2.2 * Cq; lh = Lh(ht);
                rules = new List<List<string>>(); listH = 0;
                foreach (var r in I.How) { var l = Wrap(r, ht, textW); rules.Add(l); listH += Math.Max(l.Count * lh, disc - 0.4 * Cq); }
                if (rules.Count > 1) listH += (rules.Count - 1) * 1.6 * Cq * gk;
                total = titleH + 2.2 * Cq * gk + listH + 0.6 * Cq + (optH > 0 ? 1.4 * Cq * gk + optH + 0.2 * Cq : 0) + 3 * Cq * gk + howH + howGap * gk + goH + 1.8 * Cq * gk + Lh(bt);
                if (total <= inner || hs <= 2.6) break;
                hs = Math.Round(hs - 0.1, 2); gk = Math.Max(0.6, gk - 0.08);
            }
            // (Popup: the card as tall as what's on it, in the middle)
            if (Popup && total < inner) { h = total + 2 * b + padT + padB; y = G.FY + (G.FH - h) / 2; inner = total; }
            double y0 = b + padT + Math.Max(0, (inner - total) / 2);
            // the hits (page pu)
            double yy = y0 + titleH + 2.2 * Cq * gk + listH + 0.6 * Cq;
            var opts = new List<(string key, (string label, bool on, string need) op, double x, double y, double w)>();
            if (optH > 0)
            {
                yy += 1.4 * Cq * gk;
                for (int r = 0; r < rowsOf.Count; r++)
                {
                    var (pre, L) = rowsOf[r]; double ry = yy + r * (optH1 + rowGap);
                    double tot = -2 * Cq; foreach (var op in L) tot += OptW(op, ot) + 2 * Cq;
                    double ox = b + padX + (cw - tot) / 2;
                    for (int i = 0; i < L.Count; i++) { double ow = OptW(L[i], ot); opts.Add((pre + i, L[i], ox, ry, ow)); Hits.Add((pre + i, x + ox, y + ry, ow, optH1)); ox += ow + 2 * Cq; }
                }
                yy += optH + 0.2 * Cq;
            }
            double howY = yy + 3 * Cq * gk, goY = howY + (I.HowBtn ? howH + howGap * gk : 0), goX = b + padX;
            if (I.HowBtn) Hits.Add(("howto", x + goX, y + howY, cw, howH));
            Hits.Add(("play", x + goX, y + goY, cw, goH));
            var (k, op_) = PopAt(now);
            string held = Held != null && (Held == "play" || Held == "howto" || Held.StartsWith("opt:") || Held.StartsWith("len:")) ? Held : "";
            o.Add(Svg("sheet|" + Popup + I.Heading + I.HowBtn + string.Join("|", I.How) + I.Best + string.Join(",", I.Opts) + string.Join(",", I.Lens) + held, x, y, w, h, s =>
            {
                s.Box(0, 0, (float)w, (float)h, Card());
                Title(s, I.Heading ?? "How to play", "gold", 6.4, b + padX, y0, cw, "sht");
                double ly = y0 + titleH + 2.2 * Cq * gk;
                for (int i = 0; i < rules.Count; i++)
                {
                    double dx = b + padX, dy = ly - 0.4 * Cq;
                    s.Box((float)dx, (float)dy, (float)disc, (float)disc, new BoxStyle { Background = "#ff8a3d", Radius = 999, BorderWidth = (float)Bw(0.7 * Cq), BorderColor = "#ffffff", Shadows = new[] { new Shadow("#e0601c", 0, 0, 0, (float)(0.35 * Cq)) } });
                    var nt = T(Fred, 3.6 * hs / 3.4, "#ffffff", 1);
                    s.Text((i + 1).ToString(CultureInfo.InvariantCulture), (float)dx, (float)(dy + (disc - Lh(nt)) / 2), nt, (float)disc, 0.5f);
                    for (int j = 0; j < rules[i].Count; j++) s.Text(rules[i][j], (float)(dx + disc + 2.2 * Cq), (float)(ly + j * lh), ht);
                    ly += Math.Max(rules[i].Count * lh, disc - 0.4 * Cq) + 1.6 * Cq * gk;
                }
                foreach (var (key, op, ox, oy, ow) in opts)
                {
                    bool lck = !string.IsNullOrEmpty(op.need), on = op.on && !lck;
                    if (held == key) s.Open($"transform=\"translate({F(ox + ow / 2)} {F(oy + optH1 / 2)}) scale(0.92) translate({F(-(ox + ow / 2))} {F(-(oy + optH1 / 2))})\"");
                    s.Box((float)ox, (float)oy, (float)ow, (float)optH1, new BoxStyle
                    {
                        Background = on ? null : lck ? "#e6ded3" : "#fff6e8", Gradient = on ? new[] { "#fff7b0", "#ffd23a", "#ff9c0a" } : null, GradientStops = on ? new[] { 0f, 0.5f, 1f } : null,
                        Radius = 999, BorderWidth = (float)Bw(0.6 * Cq), BorderColor = "#ffffff", Shadows = new[] { new Shadow(on ? "#9c4d06" : lck ? "#a8998a" : BROWN, 0, 0, 0, (float)(0.4 * Cq)) },
                    });
                    if (lck)
                    {
                        // (2026-12-13) a style not owned: greyed, a padlock before its name (MapArt's padlock, smaller)
                        double pw = LockW, px = ox + Bw(0.6 * Cq) + 2.4 * Cq, py = oy + (optH1 - 3.4 * Cq) / 2;
                        float sw = (float)Math.Max(1, 0.5 * Cq);
                        s.Box((float)(px + 0.55 * Cq), (float)py, (float)(1.7 * Cq), (float)(1.9 * Cq), new BoxStyle { Radius = (float)(0.85 * Cq), Borders = new[] { sw, sw, 0, sw }, BorderColor = "#8a7a6a" });
                        s.Box((float)px, (float)(py + 1.4 * Cq), (float)pw, (float)(2 * Cq), new BoxStyle { Background = "#8a7a6a", Radius = (float)(0.5 * Cq) });
                        s.Text(op.label, (float)(px + pw + 1 * Cq), (float)(oy + (optH1 - Lh(ot)) / 2), T(Nun8, 3.2, "#9a8b7c", 1));
                    }
                    else s.Text(op.label, (float)ox, (float)(oy + (optH1 - Lh(ot)) / 2), T(Nun8, 3.2, on ? "#7a3a04" : BROWN, 1), (float)ow, 0.5f);
                    if (held == key) s.Close();
                }
                if (I.HowBtn)
                {
                    if (held == "howto") s.Open($"transform=\"translate({F(goX + cw / 2)} {F(howY + howH / 2)}) scale(0.92) translate({F(-(goX + cw / 2))} {F(-(howY + howH / 2))})\"");
                    Btn(s, "How to play", goX, howY, cw, howH, 4.4, false);
                    if (held == "howto") s.Close();
                }
                if (held == "play") s.Open($"transform=\"translate({F(goX + cw / 2)} {F(goY + goH / 2)}) scale(0.92) translate({F(-(goX + cw / 2))} {F(-(goY + goH / 2))})\"");
                Btn(s, Popup ? "Got it!" : "Play", goX, goY, cw, goH, 5.6, true);
                if (held == "play") s.Close();
                s.Text(I.Best, (float)goX, (float)(goY + goH + 1.8 * Cq * gk), bt, (float)cw, 0.5f);
                return s;
            }, 40, op_, About(x + w / 2, y + h / 2, k)));
        }


        // ---- the choosing screen (2026-12-13): the how-to's PLAY on a game with styles or lengths opens it -------------
        // The poster dimmed, a card in the middle: the heading, a row of big tiles for the styles (a swatch of the slide /
        // trampoline and its name) and one for the lengths (the distance, short / medium / long), GO at the foot. A tile
        // not owned is greyed with a padlock (a tap says what to buy); the picked one gold. The back orb returns to the sheet.
        static readonly Dictionary<string, string[]> Swatch = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["Rainbow"] = new[] { "#ff6b6b", "#ffb84d", "#ffe45c", "#6bd66b", "#5cb8ff", "#a57bff" },
            ["Gold"] = new[] { "#fff4a8", "#ffd23a", "#e09a12" },
            ["Wooden"] = new[] { "#d9a066", "#b07038", "#7d4a22" },
            ["Orange"] = new[] { "#ffc58a", "#ff9a4a", "#e0601c" },
            ["Sport Trampoline"] = new[] { "#8fd3ff", "#3b8fe8", "#2a5fb8" },
            ["Old Trampoline"] = new[] { "#c9d6a3", "#8fa36a", "#5f6e43" },
        };
        static readonly string[] LenWord = { "Short", "Medium", "Long" };
        // (2026-12-14, the user: "show the genuine trampolines images instead of just a color") a style's own picture: the
        // toy as the Catalog draws it (tools/unity/yard-test/tramp-pics.mjs; 360 x 257), in place of the swatch
        // (and the slides' too, the user the same day: the Orange, no catalog toy, the Gold slide tinted orange); with
        // each picture's width / height
        static readonly Dictionary<string, (string href, double aspect)> StylePic = new Dictionary<string, (string, double)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Sport Trampoline"] = ("Yard/game/tramp-sport", 360.0 / 255), ["Old Trampoline"] = ("Yard/game/tramp-old", 360.0 / 252),
            ["Wooden"] = ("Yard/game/slide-wood", 360.0 / 344), ["Gold"] = ("Yard/game/slide-gold", 360.0 / 353),
            ["Rainbow"] = ("Yard/game/slide-rainbow", 360.0 / 348), ["Orange"] = ("Yard/game/slide-orange", 360.0 / 353),
        };

        void Picker(List<YardDraw> o, YardUi u, double now)
        {
            var I = u.IntroSheet;
            o.Add(Svg("pdim", G.FX, G.FY, G.FW, G.FH, s => s.Box(0, 0, (float)G.FW, (float)G.FH, new BoxStyle { Background = "rgba(50,24,6,0.55)", Radius = (float)YardGeom.Round }), 0));
            double d = 10 * Cq, bx = G.FX + 3 * Cq, by = G.FY + 3 * Cq;
            o.Add(Svg("pback", bx, by, d, d, s => { Orb(s, 0, 0); return s; }, 12, 1, Press("pback", bx + d / 2, by + d / 2)));
            Hits.Add(("pback", bx, by, d, d));
            double b = B85, padT = 3.4 * Cq, padB = 4 * Cq, padX = 5 * Cq, gap = 2.2 * Cq;
            var rows = new List<(string pre, string head, List<(string label, bool on, string need)> L, bool len)>();
            if (I.Opts.Count > 0) rows.Add(("opt:", PickWhat, I.Opts, false));
            if (I.Lens.Count > 0) rows.Add(("len:", PickLen, I.Lens, true));
            var nameT = T(Fred, 3.6, BROWN, 1); var bigT = T(Fred, 5, BROWN, 1); var subT = T(Nun8, 2.8, "#9a6a3a", 1); var headT = T(Fred, 3.4, "#9a6a3a", 1, 0.08 * 3.4 * Cq);
            bool pics = I.Opts.Exists(op => StylePic.ContainsKey(op.label));
            double sw = 8 * Cq, picH = 15 * Cq, tileH = 1.8 * Cq + sw + 1.6 * Cq + Lh(nameT) + 1.8 * Cq, tileHP = 1.8 * Cq + picH + 1.6 * Cq + Lh(nameT) + 1.8 * Cq;
            double RowH(bool len) => !len && pics ? tileHP : tileH;
            double TileW(string label, bool len) => Math.Max(22 * Cq, (len ? UiSvg.BoxWidth(label, bigT) : UiSvg.BoxWidth(label, nameT)) + 7 * Cq);
            double rowMax = 0;
            foreach (var r in rows) { double t = -gap; foreach (var op in r.L) t += TileW(op.label, r.len) + gap; rowMax = Math.Max(rowMax, t); }
            double w = Math.Min(G.FW * 0.9, Math.Max(G.FW * 0.56, rowMax + 2 * padX + 2 * b)), cw = w - 2 * b - 2 * padX;
            // if the tiles don't fit across, all of them narrower
            double squeeze = rowMax > cw ? cw / rowMax : 1;
            double titleH = 6.4 * 1.42 * Cq, goH = 5.6 * Cq + 2 * 2.8 * Cq + 2 * b, headH = Lh(headT);
            double h = b + padT + titleH + 3.2 * Cq + goH + padB + b;
            foreach (var r in rows) h += 1.8 * Cq + headH + 1.2 * Cq + RowH(r.len);
            double x = G.FX + (G.FW - w) / 2, y = G.FY + (G.FH - h) / 2;
            double p = Math.Min(1, Math.Max(0, (now - _pickAt) / 350)), e = Pop(p), k = 0.7 + 0.3 * e, op_ = Math.Min(1, e);
            // the tiles' places (card pu) and hits (page pu)
            var tiles = new List<(string key, (string label, bool on, string need) op, bool len, int i, int n, double x, double y, double w, double th)>();
            double yy = b + padT + titleH;
            var heads = new List<(string text, double y)>();
            foreach (var r in rows)
            {
                yy += 1.8 * Cq; heads.Add((r.head, yy)); yy += headH + 1.2 * Cq;
                double tot = -gap * squeeze; foreach (var o2 in r.L) tot += (TileW(o2.label, r.len) + gap) * squeeze;
                double tx = b + padX + (cw - tot) / 2;
                for (int i = 0; i < r.L.Count; i++)
                {
                    double tw = TileW(r.L[i].label, r.len) * squeeze;
                    tiles.Add((r.pre + i, r.L[i], r.len, i, r.L.Count, tx, yy, tw, RowH(r.len))); Hits.Add((r.pre + i, x + tx, y + yy, tw, RowH(r.len)));
                    tx += tw + gap * squeeze;
                }
                yy += RowH(r.len);
            }
            double goY = yy + 3.2 * Cq, goX = b + padX + cw * 0.15, goW = cw * 0.7;
            Hits.Add(("go", x + goX, y + goY, goW, goH));
            string held = Held != null && (Held == "go" || Held.StartsWith("opt:") || Held.StartsWith("len:")) ? Held : "";
            string key = "pick|" + PickWhat + PickLen + string.Join(",", I.Opts) + "|" + string.Join(",", I.Lens) + held;
            o.Add(Svg(key, x, y, w, h, s =>
            {
                s.Box(0, 0, (float)w, (float)h, Card());
                Title(s, "Choose & go!", "gold", 6.4, b + padX, b + padT, cw, "pck");
                foreach (var (text, hy) in heads) s.Text(text.ToUpperInvariant(), (float)(b + padX), (float)hy, headT, (float)cw, 0.5f);
                foreach (var t in tiles)
                {
                    bool lck = !string.IsNullOrEmpty(t.op.need), on = t.op.on && !lck;
                    double cx = t.x + t.w / 2, cy = t.y + t.th / 2;
                    if (held == t.key) s.Open($"transform=\"translate({F(cx)} {F(cy)}) scale(0.94) translate({F(-cx)} {F(-cy)})\"");
                    double rw = on ? Bw(0.9 * Cq) : Bw(0.6 * Cq);
                    s.Box((float)t.x, (float)t.y, (float)t.w, (float)t.th, new BoxStyle
                    {
                        Background = on ? null : lck ? "#e6ded3" : "#fffaf2", Gradient = on ? new[] { "#fff7b0", "#ffd23a", "#ff9c0a" } : null, GradientStops = on ? new[] { 0f, 0.5f, 1f } : null,
                        Radius = (float)(3.4 * Cq), BorderWidth = (float)rw, BorderColor = "#ffffff",
                        Shadows = new[] { new Shadow(on ? "#9c4d06" : lck ? "#a8998a" : BROWN, 0, 0, 0, (float)(0.45 * Cq)), new Shadow(on ? "#9c4d06" : lck ? "#a8998a" : BROWN, 0, (float)(1 * Cq), 0, (float)(0.45 * Cq)) },
                    });
                    double top = t.y + 1.8 * Cq;
                    string ink = lck ? "#9a8b7c" : on ? "#7a3a04" : BROWN;
                    if (t.len)
                    {
                        // the distance, big, and short / medium / long under it
                        var bt = T(Fred, 5, ink, 1);
                        s.Text(t.op.label, (float)t.x, (float)(top + (sw - Lh(bt)) / 2), bt, (float)t.w, 0.5f);
                        string word = t.n == 3 ? LenWord[t.i] : t.n == 2 ? (t.i == 0 ? "Short" : "Long") : "";
                        // (2026-12-14, the user: these "match the style and texture" of the crib games' tier chips: the word
                        // upper case on its colour in a white-ringed pill, as Squishdoku's EASY / MEDIUM / HARD)
                        if (word.Length > 0)
                        {
                            string up = word.ToUpperInvariant(), col = lck ? "#b3a596" : up == "SHORT" ? "#3ddc97" : up == "MEDIUM" ? "#5fb8ff" : "#ff8a4a";
                            var ct = T(Fred, 2.6, "#ffffff", 1); ct.LetterSpacing = (float)(0.16 * Cq);
                            double cbw = Bw(0.55 * Cq), cpx = 1.6 * Cq, cpy = 0.55 * Cq;
                            double chw = UiSvg.BoxWidth(up, ct) + 2 * cpx + 2 * cbw, chh = Lh(ct) + 2 * cpy + 2 * cbw;
                            double chy = top + sw + 1.6 * Cq + (Lh(nameT) - chh) / 2;
                            s.Box((float)(cx - chw / 2), (float)chy, (float)chw, (float)chh, new BoxStyle { Background = col, Radius = 999, BorderWidth = (float)cbw, BorderColor = "#ffffff",
                                Shadows = new[] { new Shadow("rgba(91,52,24,0.35)", 0, (float)(0.35 * Cq), 0) } });
                            s.Text(up, (float)(cx - chw / 2 + cbw + cpx), (float)(chy + cbw + cpy), ct);
                        }
                    }
                    else if (StylePic.TryGetValue(t.op.label, out var pic))
                        {
                        // the toy's own picture (greyed when it's not owned), its name under it
                        double ph = picH, pw = Math.Min(t.w - 4 * Cq, ph * pic.aspect); ph = pw / pic.aspect;
                        double py = top + (picH - ph) / 2;
                        s.Raw($"<image href=\"{pic.href}\" x=\"{F(cx - pw / 2)}\" y=\"{F(py)}\" width=\"{F(pw)}\" height=\"{F(ph)}\" preserveAspectRatio=\"xMidYMid meet\"{(lck ? " opacity=\"0.5\"" : "")}/>");
                        s.Text(t.op.label, (float)t.x, (float)(top + picH + 1.6 * Cq), T(Fred, 3.6, ink, 1), (float)t.w, 0.5f);
                        }
                    else
                    {
                        // the swatch: a rounded bar in the toy's colours (the rainbow's across)
                        Swatch.TryGetValue(t.op.label, out var cols); cols ??= new[] { "#ffffff", "#e8d6bd" };
                        double swW = Math.Min(t.w - 5 * Cq, 16 * Cq), swX = cx - swW / 2;
                        s.Box((float)swX, (float)top, (float)swW, (float)sw, new BoxStyle
                        {
                            Gradient = cols, GradientAngle = cols.Length > 3 ? 90 : 180, Radius = (float)(2.2 * Cq), BorderWidth = (float)Bw(0.5 * Cq), BorderColor = "#ffffff",
                            Shadows = new[] { new Shadow("rgba(60,30,10,0.35)", 0, 0, 0, (float)(0.3 * Cq)) }, Opacity = lck ? 0.45f : 1,
                        });
                        s.Text(t.op.label, (float)t.x, (float)(top + sw + 1.6 * Cq), T(Fred, 3.6, ink, 1), (float)t.w, 0.5f);
                    }
                    if (lck)
                    {
                        // the padlock on a grey badge over the tile's top right corner
                        double cd = 5 * Cq, bxx = t.x + t.w - cd * 0.7, byy = t.y - cd * 0.3;
                        s.Box((float)bxx, (float)byy, (float)cd, (float)cd, new BoxStyle { Background = "#b3a596", Radius = 999, BorderWidth = (float)Bw(0.5 * Cq), BorderColor = "#ffffff" });
                        double pw = LockW * 0.9, lx = bxx + (cd - pw) / 2, ly = byy + 0.9 * Cq;
                        float lw = (float)Math.Max(1, 0.6 * Cq);
                        s.Box((float)(lx + pw / 2 - 0.8 * Cq), (float)ly, (float)(1.6 * Cq), (float)(1.8 * Cq), new BoxStyle { Radius = (float)(0.8 * Cq), Borders = new[] { lw, lw, 0, lw }, BorderColor = "#ffffff" });
                        s.Box((float)lx, (float)(ly + 1.3 * Cq), (float)pw, (float)(1.9 * Cq), new BoxStyle { Background = "#ffffff", Radius = (float)(0.5 * Cq) });
                    }
                    else if (on)
                    {
                        // a tick on the picked one
                        double cd = 5 * Cq, kx = t.x + t.w - cd * 0.7, ky = t.y - cd * 0.3;
                        s.Box((float)kx, (float)ky, (float)cd, (float)cd, new BoxStyle { Background = "#3fbf5a", Radius = 999, BorderWidth = (float)Bw(0.5 * Cq), BorderColor = "#ffffff" });
                        s.Raw($"<path d=\"M{F(kx + cd * 0.27)} {F(ky + cd * 0.52)} L{F(kx + cd * 0.44)} {F(ky + cd * 0.7)} L{F(kx + cd * 0.74)} {F(ky + cd * 0.33)}\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"{F(0.75 * Cq)}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
                    }
                    if (held == t.key) s.Close();
                }
                if (held == "go") s.Open($"transform=\"translate({F(goX + goW / 2)} {F(goY + goH / 2)}) scale(0.92) translate({F(-(goX + goW / 2))} {F(-(goY + goH / 2))})\"");
                Btn(s, "Go!", goX, goY, goW, goH, 5.6, true);
                if (held == "go") s.Close();
                return s;
            }, 40, op_, About(x + w / 2, y + h / 2, k)));
        }

        // (2026-12-13) an option's width: its name, the padding and ring, and a padlock's room when it's locked
        double LockW => 2.8 * Cq;
        double OptW((string label, bool on, string need) op, TextStyle ot) => UiSvg.BoxWidth(op.label, ot) + 2 * 3.4 * Cq + 2 * Bw(0.6 * Cq) + (string.IsNullOrEmpty(op.need) ? 0 : LockW + 1 * Cq);

        // the intro's note (a locked style's tap): a brown pill with a gold ring at the frame's foot (clear of the title), in for 10 %, out for
        // the last 15 % of 2.4 s (the page's toast)
        void NoteOn(List<YardDraw> o, double now)
        {
            if (_note == null || now - _noteAt >= 2400) return;
            double t = (now - _noteAt) / 2400, op = t < 0.1 ? t / 0.1 : t > 0.85 ? (1 - t) / 0.15 : 1;
            var nt = T(Nun8, 3.4, "#ffffff", 1);
            // (2026-12-13) in the room left of the how-to sheet (43 % wide, 3cqh in), so it doesn't cover PLAY
            // (on the choosing screen: centred at the foot, under its card)
            double room = Picking ? G.FW - 6 * Cq : G.FW * 0.57 - 6 * Cq;
            double w = Math.Min(room, UiSvg.BoxWidth(_note, nt) + 6 * Cq), h = Lh(nt) + 2.6 * Cq, x = G.FX + 3 * Cq + (room - w) / 2, y = G.FY + G.FH - (Picking ? 2.2 : 4) * Cq - h;
            o.Add(Svg("note|" + _note, x, y, w, h, s =>
            {
                s.Box(0, 0, (float)w, (float)h, new BoxStyle { Background = "#6b4426", Radius = 999, BorderWidth = (float)Bw(0.6 * Cq), BorderColor = "#ffd76a", Shadows = new[] { new Shadow("rgba(0,0,0,0.35)", 0, (float)(0.6 * Cq), (float)(1.6 * Cq)) } });
                s.Text(_note, 0, (float)((h - Lh(nt)) / 2), nt, (float)w, 0.5f);
                return s;
            }, 50, op));
        }

        // ---- the results card (in the middle: the dim, the card at least 46 % and at most 60 % of the ov's width) --------
        void Result(List<YardDraw> o, YardUi u, double now)
        {
            var R = u.Res ?? new YardUi.Result();
            o.Add(Svg("dim", G.FX, G.FY, G.FW, G.FH, s => s.Box(0, 0, (float)G.FW, (float)G.FH, new BoxStyle { Background = "rgba(50,24,6,0.55)", Radius = (float)YardGeom.Round }), 0));
            double b = B85, padT = 3.6 * Cq, padB = 4.6 * Cq, padX = 6 * Cq;
            // the parts: the title (8.4cqh lettering, 1.42 high), the stars (11cqh, gap 2cqh; margin 2 / 1cqh), the score
            // (12cqh / 1), the sub (3.6cqh / 1.3, margin-top 1cqh), the coins (4.6cqh, the coin 6.6cqh; margin 2.4 / 3.6cqh),
            // the buttons (5cqh, padding 2.6 / 6cqh, gap 3cqh)
            // (no stars row on a game that pays coins only: Bounce Dunk, Hoop Climb; the score right under the title)
            bool stars = R.Stars >= 0;
            double titleH = 8.4 * 1.42 * Cq, starsH = 11 * Cq, starsRow = stars ? 2 * Cq + starsH + 1 * Cq : 0;
            var sub = T(Nun8, 3.6, "#9a6a3a", 1.3); // (2026-12-23, the user: "make the popup detailed and very simple to understand in terms of the amount of coins I get") a receipt:
            // a line for each thing that paid ("11 hugs × 2", 22; the combo's), then the one big number, "You got 36 coins" (its ×2 in it
            // once the ad is watched). What was done is a line now, not a big number of its own beside the coins
            int all = R.Own + R.Bonus, total = R.Doubled ? 2 * all : all;
            string subT = R.Lines.Count == 1 && R.Lines[0].label.StartsWith(R.Score + " ×", StringComparison.Ordinal) || R.Score.Length == 0 ? R.Sub : R.Sub.Length == 0 ? R.Score : R.Score + " · " + R.Sub;
            var rows = new List<(string label, string coins)>();
            if (R.Lines.Count == 0) rows.Add(("Coins", F(R.Own))); else foreach (var l in R.Lines) rows.Add((l.label, F(l.coins)));
            if (R.Bonus > 0) rows.Add((R.Best + " in a row: bonus", F(R.Bonus)));
            var rl = T(Nun8, 4.3, "#7a4a1e", 1.2); var rv = T(Fred, 4.6, "#b86200", 1); double tp = 7.6 * Cq;   // (the line in one size and colour, its number too, the coin's own gold: CoinText)
            string gotL = R.Doubled ? "You got " + all + " × 2 =" : "You got", gotR = total == 1 ? "coin" : "coins";
            // (the ×2 button in the buttons' row, before the last (Play again): "×2" and a rocking TV, in the coin's gold, the
            //  three one size, their words a little smaller so the row fits the card; the user, 2026-12-14. Its border is a
            //  countdown (AdMs); when it runs out, or the coins are doubled, the button fades away and the card narrows)
            if (_adCard != _cardAt) { _adCard = _cardAt; _adShown = false; _adGoneAt = -1; _resFrames = 0; }
            // (2026-12-19, round 6) the card's first draws spread over its first frames, while it still fades in from nothing:
            // the box (and the dim) first, what's on it next, the buttons after. All three on its first frame, with the realm's
            // ui read and the banner's start, made it 67-100 ms on the Galaxy A16
            if (now != _resNow) { _resNow = now; _resFrames++; }
            bool drawIn = _resFrames >= 2, drawBtns = _resFrames >= 3;
            if (R.Ad == 1 || R.Ad == 2) _adShown = true;
            double left = 1 - Math.Max(0, now - _cardAt - 400) / AdMs;
            if (_adShown && _adGoneAt < 0 && (R.Ad == 3 || R.Ad == 0 || left <= 0)) _adGoneAt = now;
            double gone = _adGoneAt < 0 ? 0 : Math.Min(1, (now - _adGoneAt) / 500), ge = gone * gone * (3 - 2 * gone);
            double gq = Math.Round(ge * 14) / 14;   // (the card drawn again in 14 steps while it narrows, as the stars pop in)
            bool slot = _adShown && gq < 1, adLive = slot && _adGoneAt < 0;
            double lineH = 6 * Cq, lineI = 4.8 * Cq, rowsH = rows.Count * lineH + 2 * Cq, rowsN = 0, valW = 0, coinS = 8.4 * Cq, coinsH = 9.6 * Cq;
            foreach (var r in rows) valW = Math.Max(valW, UiSvg.BoxWidth(r.coins, rv));
            for (int i = 0; i < rows.Count; i++) rowsN = Math.Max(rowsN, UiSvg.BoxWidth(rows[i].label, rl) + (i == R.Lines.Count && R.Bonus > 0 ? lineI + 1 * Cq : 0) + 5 * Cq + lineI + 1 * Cq + valW + 5 * Cq);
            gotR = F(total) + " " + gotR; double gotLW = CoinTextW(gotL, tp), coinsW = gotLW + 1.8 * Cq + coinS + 1.6 * Cq + CoinTextW(gotR, tp);
            var given = R.Buttons.Count > 0 ? R.Buttons : new List<string> { "Yard games", "Play again" };
            var labels = new List<string>(); var ids = new List<string>();
            for (int i = 0; i < given.Count; i++) { if (slot && i == given.Count - 1) { labels.Add(null); ids.Add("res:ad"); } labels.Add(given[i]); ids.Add("res:" + i); }
            double ovW = G.FW - 8 * Cq, widest = ovW * 0.60 - 2 * padX - 2 * b;
            var A = RowLayout(labels, true, widest);    // with the ×2
            var B = RowLayout(labels, false, widest);   // without it (the ×2's slot left out)
            double L(double p0, double p1) => p0 + (p1 - p0) * (slot ? gq : 1);
            double fz = L(A.fz, B.fz), gap = L(A.gap, B.gap), bh = fz * Cq + 2 * 2.6 * Cq + 2 * b, adIcon = A.icon; var at = A.at;
            var bws = new List<double>(); double rowW = 0;
            for (int i = 0; i < labels.Count; i++)
            {
                double bw = labels[i] == null ? A.w[i] * (1 - gq) : L(A.w[i], B.w[i]);
                bws.Add(bw); rowW += bw + (i < labels.Count - 1 ? (labels[i] == null ? gap * (1 - gq) : gap) : 0);
            }
            double contentW = Math.Max(rowW, Math.Max(UiSvg.BoxWidth(subT, sub), Math.Max(coinsW, rowsN)));
            double w = Math.Min(ovW * 0.60, Math.Max(ovW * 0.46, contentW + 2 * padX + 2 * b)), cw = w - 2 * padX - 2 * b;
            double h = 2 * b + padT + titleH + starsRow + 1 * Cq + Lh(sub) + 1.8 * Cq + rowsH + 2.4 * Cq + coinsH + 3.4 * Cq + bh + padB;
            double x = G.FX + (G.FW - w) / 2, y = G.FY + (G.FH - h) / 2;
            // the banner ad under it while it's up (2026-12-16, the user: the park and yard games' end screens; App/Ads.cs):
            // the card kept above the ad's room (AdHook.BannerRoom, dp: page units are G.K dp)
            // (round 6: the banner once the card has popped in, 0.45 s on: its start, ~16 ms of the main thread, off the card's first frame)
            if (now - _cardAt > 450) AdHook.AskBanner();
            double clear = G.SH / G.K - AdHook.BannerRoom / G.K;
            if (y + h > clear) y = Math.Max(G.FY + 1 * Cq, clear - h);
            double yStars = b + padT + titleH + 2 * Cq, ySub = b + padT + titleH + starsRow + 1 * Cq, yRows = ySub + Lh(sub) + 1.8 * Cq, yCoins = yRows + rowsH + 2.4 * Cq, yRow = yCoins + coinsH + 3.4 * Cq;
            double rx = b + padX + (cw - rowW) / 2;
            var hitX = new List<double>(); { double xx = rx; for (int i = 0; i < bws.Count; i++) { hitX.Add(xx); xx += bws[i] + (labels[i] == null ? gap * (1 - gq) : gap); } }
            for (int i = 0; i < labels.Count; i++) if (labels[i] != null || adLive && now - _cardAt >= AdTapMs) Hits.Add((ids[i], x + hitX[i], y + yRow, bws[i], bh));
            var (k, op_) = PopAt(now);
            // the stars pop in one by one (.45s, delays 0.1 / 0.25 / 0.4 s): the card is drawn again until they're in
            double since = (now - _cardAt) / 1000;
            string held = Held != null && Held.StartsWith("res:") ? Held : "";
            string fill = R.Stars >= 3 ? "gold" : "orange";
            var card = About(x + w / 2, y + h / 2, k);
            // (round 5, 2026-12-18) three pieces: the card's box, what's on it (centred: the same place whatever its width) and the
            // buttons' row. As the ×2 goes the card narrows in 14 steps, and the card was drawn again whole each time with its
            // lettering, 15-43 ms of the A16's main thread a step at the end of every yard game; now the box and the row are
            double wi = ovW * 0.60 - 2 * padX - 2 * b, xi = x + w / 2 - wi / 2;
            // (round 6, 2026-12-19) the box's soft shadow (a 12cqh blur over the whole card: 122 ms of the Galaxy A16's GPU, and
            // again at each of the narrowing's 14 steps, 63-299 ms frames) is a picture of its own, drawn once at a quarter of
            // the widest card's size and stretched to the card (a blur has no detail to lose); the box keeps its hard edges
            double wS = ovW * 0.60, qw = wS / 4, qh = h / 4;
            o.Add(Svg("ressoft|" + F(wS) + "x" + F(h), x, y, qw, qh, s => { s.Box(0, 0, (float)qw, (float)qh, CardSoftQuarter()); return s; }, 12, op_,
                card * Affine.Translate(x, y) * Affine.ScaleBy(4 * w / wS, 4) * Affine.Translate(-x, -y)));
            o.Add(Svg("res|" + F(w) + "x" + F(h), x, y, w, h, s => { s.Box(0, 0, (float)w, (float)h, Card(false)); return s; }, 16, op_, card));
            // the stars: ★ (11cqh), gold with a brown edge when won, pale with a sandy one when not
            TextStyle StarText(bool on)
            {
                var t = T(Fred, 11, on ? "#ffd23a" : "#eadbc6", 1);
                double a = (on ? 0.45 : 0.4) * Cq;
                string edge = on ? "#9c4d06" : "#c9b293";
                t.Shadows = new[] { new Shadow(edge, (float)-a, 0, 0), new Shadow(edge, (float)a, 0, 0), new Shadow(edge, 0, (float)-a, 0), new Shadow(edge, 0, (float)((on ? 0.9 : 0.6) * Cq), 0) };
                return t;
            }
            double sw = UiSvg.BoxWidth("★", T(Fred, 11, "#eadbc6", 1)), sx = (wi - (3 * sw + 4 * Cq)) / 2;
            // (2026-12-19, round 6) what's on the card is drawn once: the won stars pop in as pictures of their own, each drawn
            // once and turned and scaled on screen. The card's whole content was drawn again for each of the pop's ~20 steps
            // (its title lettering, score and coins: 8-20 ms of the Galaxy A16's main thread a step, Hoop's result 100 ms)
            if (drawIn) o.Add(Svg("resin|" + R.Title + R.Stars + subT + string.Join("/", rows) + "=" + gotL + total, xi, y, wi, yRow, s =>
            {
                Title(s, R.Title, fill, 8.4, 0, b + padT, wi, "rst");
                for (int i = 0; i < (stars ? 3 : 0); i++) if (i >= R.Stars) s.Text("★", (float)(sx + i * (sw + 2 * Cq)), (float)yStars, StarText(false));
                s.Text(subT, 0, (float)ySub, sub, (float)wi, 0.5f);
                // the lines on a panel as wide as the narrowest card's inside (the same place as the card narrows): what, then its coins
                double lw = Math.Max(rowsN, ovW * 0.46 - 2 * padX - 2 * b), lx = (wi - lw) / 2;
                s.Box((float)lx, (float)yRows, (float)lw, (float)rowsH, new BoxStyle { Background = "#fdeccb", Radius = (float)(2.6 * Cq) });
                for (int i = 0; i < rows.Count; i++)
                {
                    double ry = yRows + 1 * Cq + i * lineH, tx = lx + 2.5 * Cq, vx = lx + lw - 2.5 * Cq - valW;
                    if (R.Bonus > 0 && i == rows.Count - 1) { s.Raw($"<g transform=\"translate({F(tx)} {F(ry + (lineH - lineI) / 2)}) scale({F(lineI / 24)})\">{FLAME}</g>"); tx += lineI + 1 * Cq; }
                    s.Text(rows[i].label, (float)tx, (float)(ry + (lineH - Lh(rl)) / 2), rl);
                    s.Raw(CoinSvg(vx - 1 * Cq - lineI, ry + (lineH - lineI) / 2, lineI));
                    s.Text(rows[i].coins, (float)vx, (float)(ry + (lineH - Lh(rv)) / 2), rv, (float)valW, 1f);
                }
                // all of it, the one big number
                double cx0 = (wi - coinsW) / 2, mid = yCoins + coinsH / 2;
                CoinText(s, gotL, cx0, mid, tp, "gotl"); cx0 += gotLW + 1.8 * Cq;
                s.Raw(CoinSvg(cx0, mid - coinS / 2, coinS)); cx0 += coinS + 1.6 * Cq;
                CoinText(s, gotR, cx0, mid, tp, "gotr");
                return s;
            }, 40, op_, card));
            // the won stars (.45s each, delays 0.1 / 0.25 / 0.4 s): each turned from -40 deg and scaled up about its middle
            for (int i = 0; i < (stars && drawIn ? Math.Min(3, R.Stars) : 0); i++)
            {
                double su = Math.Max(0, Math.Min(1, (since - (i * 0.15 + 0.1)) / 0.45)), kk = StarPop(su);
                if (kk <= 0.001) continue;
                double cx = xi + sx + i * (sw + 2 * Cq), mx = cx + sw / 2, my = y + yStars + starsH / 2;
                var spin = Affine.Translate(mx, my) * Affine.Rotate(-40 * (1 - kk)) * Affine.ScaleBy(kk, kk) * Affine.Translate(-mx, -my);
                o.Add(Svg("resstar" + i, cx, y + yStars, sw, starsH, s => { s.Text("★", 0, 0, StarText(true)); return s; }, 12, op_, card * spin));
            }
            if (drawBtns) o.Add(Svg("resbtn|" + string.Join("/", labels) + "|" + (slot ? "a" + gq : "") + "|" + held + "|" + F(w), x, y + yRow, w, bh, s =>
            {
                for (int i = 0; i < labels.Count; i++)
                {
                    bool pr = held == ids[i]; double bx = hitX[i];
                    if (pr) s.Open($"transform=\"translate({F(bx + bws[i] / 2)} {F(bh / 2)}) scale(0.92) translate({F(-(bx + bws[i] / 2))} {F(-(bh / 2))})\"");
                    if (labels[i] == null) { if (pr) s.Close(); continue; }   // (the ×2: a piece of its own, below)
                    Btn(s, labels[i], bx, 0, bws[i], bh, fz, i == labels.Count - 1);
                    if (pr) s.Close();
                }
                return s;
            }, 40, op_, card));
            // the ×2 on top, a piece of its own (the card isn't drawn again for it): the button, its countdown border (drawn
            // once, its spent part the shader's: Ui/Sweep, 2026-12-23), and its TV rocking slowly side to side (±9°, 2.6 s: only turned); as it
            // goes, faded and shrunk into its slot's middle
            for (int i = 0; i < labels.Count; i++)
            {
                if (labels[i] != null || !drawBtns) continue;   // (the ×2 with the buttons, round 6)
                double aw = A.w[i], ah = A.fz * Cq + 2 * 2.6 * Cq + 2 * b, cxb = x + hitX[i] + bws[i] / 2, cyb = y + yRow + bh / 2;
                double ax = cxb - aw / 2, ay = cyb - ah / 2, fade = op_ * (1 - ge) * (R.Ad == 2 ? 0.55 : 1);
                var around = card * Press("res:ad", cxb, cyb) * About(cxb, cyb, 1 - 0.4 * ge);
                o.Add(Svg("resad|" + F(aw), ax, ay, aw, ah, s => { AdBtn(s, 0, 0, aw, ah, at, adIcon); return s; }, 8, fade, around));
                // (the border in its picture's dp, as Svg draws it: K times the card's units)
                double bw2 = Math.Max(B85, 0.9 * Cq), dk = G.K;
                _adSweep.Set((float)(aw * dk), (float)(ah * dk), (float)(bw2 / 2 * dk), (float)(bw2 * dk));
                _adSweep.Left = (float)Math.Max(0, Math.Min(1, left));
                var ring = Svg("resring|" + F(aw), ax, ay, aw, ah, s => s.Raw($"<g transform=\"scale({F(1 / dk)})\">{Inner(_adSweep.Ring((float)(aw * dk), (float)(ah * dk)))}</g>"), 2, fade, around);
                ring.Sweep = _adSweep; o.Add(ring);
                var (tvx, tvy) = AdTvAt(0, 0, aw, ah, at, adIcon);
                double tx0 = ax + tvx, ty0 = ay + tvy, icon = adIcon;
                double ang = 9 * Math.Sin(now / 1000 * 2 * Math.PI / 2.6);
                var rock = Affine.Translate(tx0 + icon / 2, ty0 + icon * 0.6) * Affine.Rotate(ang) * Affine.Translate(-(tx0 + icon / 2), -(ty0 + icon * 0.6));
                o.Add(Svg("restv", tx0, ty0, icon, icon, s => { AdTv(s, icon); return s; }, 8, fade, around * rock));
            }
        }
        /// <summary>How long the ×2 waits (its border's countdown), ms.</summary>
        public const double AdMs = 6000;
        /// <summary>The ×2 takes no tap till the card has been up this long, ms (2026-12-22, the user: "the user already has double
        /// coins even before he watched the ad"): it was live from the card's first frame, still unseen, low in the middle where
        /// a game is played, so a tap meant for the game took it: doubled at once where there are no ads (Remove Ads, the editor).</summary>
        public const double AdTapMs = 800;
        readonly Sweep _adSweep = new Sweep();
        double _adCard = double.NaN, _adGoneAt = -1, _resNow = double.NaN; bool _adShown; int _resFrames;
        // the buttons' row: one size each (the widest's; with the ×2 the words smaller till it fits `widest`)
        (double fz, double gap, double icon, TextStyle at, List<double> w) RowLayout(List<string> labels, bool ad, double widest)
        {
            double fz = 5, gap = ad ? 2.4 * Cq : 3 * Cq, icon = 0; var at = AdT(5); var ws = new List<double>();
            while (true)
            {
                at = AdT(fz); icon = 1.6 * fz * Cq;
                double adW = 2 * B85 + 2 * 3.2 * Cq + UiSvg.BoxWidth("×2", at) + 1.2 * Cq + icon, most = 0, row = 0;
                ws.Clear();
                foreach (var l in labels) { double bw = l == null ? (ad ? adW : 0) : BtnW(l, fz, ad ? 3.6 : 6); ws.Add(bw); most = Math.Max(most, bw); }
                for (int i = 0; i < ws.Count; i++) if (ws[i] > 0) ws[i] = most;   // (one size, with the ×2 or without: the user, 2026-12-14)
                int n = 0; foreach (var bw in ws) if (bw > 0) { row += bw; n++; }
                row += gap * Math.Max(0, n - 1);
                if (!ad || fz <= 3.6 || row <= widest) break;
                fz -= 0.2;
            }
            return (fz, gap, icon, at, ws);
        }
        TextStyle AdT(double fz)
        {
            var t = T(Fred, 1.16 * fz, "#ffffff", 1);
            double a = 0.42 * Cq; const string e = "#8a4a00";
            t.Shadows = new[] { new Shadow(e, (float)-a, 0, 0), new Shadow(e, (float)a, 0, 0), new Shadow(e, 0, (float)-a, 0), new Shadow(e, 0, (float)a, 0), new Shadow(e, 0, (float)(0.9 * Cq), 0) };
            return t;
        }
        // the ×2 button: a pill in the coin's gold (the user, 2026-12-14; green and purple weren't liked) (the results' button shape) with "×2" and a little TV with a play mark: watch an ad
        void AdBtn(UiSvg s, double x, double y, double w, double h, TextStyle t, double icon)
        {
            const string ring = "#8a4a00";
            s.Box((float)x, (float)y, (float)w, (float)h, new BoxStyle
            {
                Gradient = new[] { "#fff0b5", "#eeb42e", "#d88b29" }, GradientStops = new[] { 0f, 0.5f, 1f },
                Radius = 999,
                Shadows = new[] { new Shadow(ring, 0, 0, 0, (float)(0.75 * Cq)), new Shadow(ring, 0, (float)(1.3 * Cq), 0, (float)(0.75 * Cq)) },
            });
            double b = B85, iw = w - 2 * b, ih = h - 2 * b;
            // (its border is the countdown, a piece of its own over it: Result)
            s.Box((float)(x + b + iw * 0.1), (float)(y + b + 0.5 * Cq), (float)(iw * 0.8), (float)(ih * 0.4), new BoxStyle { Background = "rgba(255,255,255,0.4)", Radius = 999 });
            double tw = UiSvg.BoxWidth("×2", t), tx = x + (w - (tw + 1.2 * Cq + icon)) / 2 + icon + 1.2 * Cq;   // (the TV, then "×2", in the middle)
            s.Text("×2", (float)tx, (float)(y + b + (ih - Lh(t)) / 2), t);
        }
        // the ×2's TV, where it sits in its button (the card's units): drawn as a piece of its own that rocks side to side
        (double x, double y) AdTvAt(double x, double y, double w, double h, TextStyle t, double icon)
        {
            // (on the left of the "×2" (the user, 2026-12-14), its screen's middle level with the digits': a little above the
            //  button's middle, as the digits sit high in their line)
            double tw = UiSvg.BoxWidth("×2", t);
            return (x + (w - (tw + 1.2 * Cq + icon)) / 2, y + h / 2 + 0.03 * icon - 0.63 * icon);
        }
        // the TV: a white screen with a play mark in the coin's gold, an aerial
        static void AdTv(UiSvg s, double icon)
        {
            const string ring = "#8a4a00"; double k = icon / 64;
            s.Raw($"<g transform=\"translate(0 {F(0.13 * icon)}) scale({F(k)})\"><path d=\"M22 6 L32 14 L42 4\" fill=\"none\" stroke=\"{ring}\" stroke-width=\"5\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>" +
                $"<rect x=\"3\" y=\"13\" width=\"58\" height=\"38\" rx=\"9\" fill=\"#ffffff\" stroke=\"{ring}\" stroke-width=\"5\"/><path d=\"M26 22 L42 32 L26 42 Z\" fill=\"#d88b29\" stroke=\"#d88b29\" stroke-width=\"3\" stroke-linejoin=\"round\"/></g>");
        }

        /// <summary>The coin on the results' reward row (the app's SquishCoin.coin(0), exported by
        /// tools/unity/house/export-yardgames.mjs): a picture href the caller resolves.</summary>
        public static string CoinHref = "Yard/game/coin";
        static string CoinSvg(double x, double y, double s) => $"<image href=\"{CoinHref}\" x=\"{F(x)}\" y=\"{F(y)}\" width=\"{F(s)}\" height=\"{F(s)}\" preserveAspectRatio=\"xMidYMid meet\"/>";

        /// <summary>The control at a screen point (dp), or null.</summary>
        public string Hit(double xdp, double ydp)
        {
            double x = xdp / G.K, y = ydp / G.K;
            for (int i = Hits.Count - 1; i >= 0; i--) { var h = Hits[i]; if (x >= h.x && x <= h.x + h.w && y >= h.y && y <= h.y + h.h) return h.id; }
            return null;
        }
    }
}
