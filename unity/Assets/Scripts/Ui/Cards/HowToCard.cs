// HOW TO PLAY as pictures (the user, 2026-12-05: each game's HOW TO PLAY as three pictures instead of text, arrows to
// the next three when there are more, the lines short and to the point). A wide card: the title, three pictures in a
// row (each with its number on its corner, a room's or a twist's name when it has one, and one short line under it),
// the page dots, GOT IT!. More than three: pages, turned by the round arrows on the card's sides or a swipe. Each
// game draws its pictures from its own pieces (Games/<game>/*HowTo.cs).
// Drawing (OPTIMIZATION.md): each picture is a layer of its own, drawn once, the frame its page starts to come in
// (they come in 60 ms apart: one a frame), then only moved and faded; a page that's gone is dropped, its textures with
// it. No UnityEngine here.
using System;
using System.Collections.Generic;
using System.Globalization;
using SquishSquad.Anim;
using SquishSquad.Audio;
using SquishSquad.Vector;

namespace SquishSquad.Ui.Cards
{
    /// <summary>One picture of HOW TO PLAY: what it shows (`Picture`: an SVG of the w x h it's given), its line, and the
    /// name over the line (a room's twist), if any.</summary>
    public sealed class HowToStep
    {
        public readonly string Text, Label, LabelColor;
        public readonly Func<float, float, string> Picture;

        public HowToStep(string text, Func<float, float, string> picture, string label = null, string labelColor = "#e01e4a")
        {
            Text = text; Picture = picture; Label = label; LabelColor = labelColor;
        }
    }

    public static class HowToCard
    {
        /// <summary>The card for `pages` (three steps each, the last may have fewer) over a screen w x h dp.</summary>
        public static Card Build(float screenW, float screenH, IList<HowToStep[]> pages, Action onClose)
        {
            // (the arrows straddle its sides: half of one, and a little, kept on the screen)
            var c = new Card(screenW, screenH) { Wide = true, WideSides = pages.Count > 1 ? HowToSteps.Orb / 2 + 2 : 0 };
            var title = new CardArt.Title("HOW TO PLAY", 22, "gold");
            var btn = new CardButton(new CardArt.ButtonLook("gold", "GOT IT!", 17, 30, 8), onClose);
            // what's left for the pictures: the screen less the overlay's padding (10 + 10), the card's rim (17) and its
            // fill's padding (12 + 12), the title, GOT IT! (2 dp above it) and the two gaps between the three
            float room = screenH - 20 - 17 - 24 - title.H - btn.H - 2 - 2 * Card.Gap;
            var steps = new HowToSteps(pages, room) { Owner = c };
            c.Left.Add(new TitleItem(title));
            c.Left.Add(steps);
            c.Left.Add(new ButtonsItem(false, btn) { MarginTop = 2 });
            c.OnSwipe = d => steps.Turn(d, true);
            return c;
        }
    }

    /// <summary>The pictures, a page at a time, with the dots under them and the arrows on the card's sides.</summary>
    public sealed class HowToSteps : CardItem
    {
        public const float Gap = 12, Pad = 6, Orb = 40, Lip = 3;
        /// <summary>The card it's on (its height: the arrows level with its middle).</summary>
        public Card Owner;
        const double InMs = 320, OutMs = 170, Stagger = 60, OpenDelay = 140;

        static readonly TextStyle LineStyle = new TextStyle { Font = CardArt.Heavy, Size = 12.5f, LineHeight = 15, Color = CardArt.INK };
        static readonly TextStyle NumberStyle = CardArt.Style(CardArt.Display, 13, "#ffffff");
        static TextStyle LabelStyle(string color) => CardArt.Style(CardArt.Display, 12, color, 0.6f);

        readonly IList<HowToStep[]> _pages;
        readonly float _room;
        readonly CardLayer[][] _tiles;
        readonly bool[][] _drawn;
        readonly CardLayer _dots = new CardLayer("howto dots");
        readonly CardButton _prev, _next;
        int _page, _from = -1, _dir, _dotsFor = -1;
        double _t0 = double.NaN;
        float _tileW, _tileH, _picW, _picH, _capH;

        public int Page => _page;
        public int Pages => _pages.Count;
        public float PictureW => _picW;
        public float PictureH => _picH;

        public HowToSteps(IList<HowToStep[]> pages, float room)
        {
            _pages = pages; _room = room;
            _tiles = new CardLayer[pages.Count][];
            _drawn = new bool[pages.Count][];
            for (int k = 0; k < pages.Count; k++)
            {
                _tiles[k] = new CardLayer[pages[k].Length];
                _drawn[k] = new bool[pages[k].Length];
                for (int i = 0; i < pages[k].Length; i++) _tiles[k][i] = new CardLayer($"howto {k} {i}");
            }
            _prev = new CardButton(OrbFace(-1), OrbLip(), Orb, Orb, () => Turn(-1, false));
            _next = new CardButton(OrbFace(1), OrbLip(), Orb, Orb, () => Turn(1, false));
        }

        public override bool IsStatic => false;
        public override IEnumerable<CardButton> Buttons { get { if (_pages.Count > 1) { yield return _prev; yield return _next; } } }

        // ---- layout ---------------------------------------------------------------------------------------------------
        public override void Measure(float colW)
        {
            W = colW;
            _tileW = (float)Math.Floor((colW - 2 * Gap) / 3);
            _picW = _tileW - 2 * Pad;
            float capW = _tileW - 2 * Pad;
            _capH = 0;
            foreach (var p in _pages) foreach (var st in p) _capH = Math.Max(_capH, CaptionH(st, capW));
            float dotsH = _pages.Count > 1 ? 9 + 7 : 0;
            float maxPic = _room - dotsH - (Pad + 6 + _capH + Pad + Lip);
            _picH = (float)Math.Floor(Math.Min(_picW * 0.68f, maxPic));
            _tileH = Pad + _picH + 6 + _capH + Pad + Lip;
            H = _tileH + dotsH;
            _prev.Build(); _next.Build();
            foreach (var d in _drawn) Array.Clear(d, 0, d.Length);
            _dotsFor = -1;
        }

        static float CaptionH(HowToStep st, float w)
        {
            float h = Lines(st.Text, w).Count * LineStyle.LineHeight;
            if (st.Label != null) h += UiSvg.LineBox(LabelStyle(st.LabelColor));
            return h;
        }

        /// <summary>The line wrapped into `w`; two lines are balanced (no word left alone on the second).</summary>
        static List<string> Lines(string text, float w)
        {
            var lines = CardArt.Wrap(text, LineStyle, w);
            if (lines.Count != 2) return lines;
            var words = text.Split(' ');
            float best = float.MaxValue;
            List<string> pick = lines;
            for (int i = 1; i < words.Length; i++)
            {
                string a = string.Join(" ", words, 0, i), b = string.Join(" ", words, i, words.Length - i);
                float wa = UiSvg.BoxWidth(a, LineStyle), wb = UiSvg.BoxWidth(b, LineStyle);
                if (wa > w || wb > w) continue;
                float m = Math.Max(wa, wb);
                if (m < best) { best = m; pick = new List<string> { a, b }; }
            }
            return pick;
        }

        float TileX(int page, int i)
        {
            int n = _pages[page].Length;
            float row = n * _tileW + (n - 1) * Gap;
            return Card.Snap((W - row) / 2 + i * (_tileW + Gap));
        }

        int Number(int page, int i)
        {
            int n = 1;
            for (int k = 0; k < page; k++) n += _pages[k].Length;
            return n + i;
        }

        // ---- a picture's tile: the white card with its lip, the picture, its number, its name and line ------------------
        string TileSvg(int page, int i)
        {
            var st = _pages[page][i];
            var s = new UiSvg(_tileW, _tileH);
            float h = _tileH - Lip;
            s.Box(0, Lip, _tileW, h, new BoxStyle { Background = "#e3c296", Radius = 16 });
            s.Box(0, 0, _tileW, h, new BoxStyle { Background = "#ffffff", Radius = 16, BorderWidth = 2, BorderColor = "#efd7b3" });
            var clip = s.NewId("hp");
            s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(Pad, Pad, _picW, _picH, new[] { 11f, 11, 11, 11 })}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{clip})\"");
            s.Raw(HowToArt.Nest(st.Picture(_picW, _picH), $"p{page}s{i}-", Pad, Pad));
            s.Close();
            s.Box(Pad, Pad, _picW, _picH, new BoxStyle { Radius = 11, BorderWidth = 1.5f, BorderColor = "rgba(107,68,38,0.16)" });
            // its number, on the picture's corner
            float nb = 22;
            s.Box(Pad + 4, Pad + 4, nb, nb, new BoxStyle { Background = "#ff8a3d", Radius = nb, BorderWidth = 2, BorderColor = "#ffffff" });
            string num = Number(page, i).ToString(CultureInfo.InvariantCulture);
            s.Text(num, Pad + 4, Pad + 4 + (nb - UiSvg.LineBox(NumberStyle)) / 2, NumberStyle, nb, 0.5f);
            // the name and the line, centred under the picture
            float capW = _tileW - 2 * Pad, top = Pad + _picH + 6;
            float used = CaptionH(st, capW);
            float y = top + (_capH - used) / 2;
            if (st.Label != null)
            {
                var ls = LabelStyle(st.LabelColor);
                s.Text(st.Label, Pad, y, ls, capW, 0.5f);
                y += UiSvg.LineBox(ls);
            }
            var lines = Lines(st.Text, capW);
            for (int k = 0; k < lines.Count; k++) s.Text(lines[k], Pad, y + k * LineStyle.LineHeight, LineStyle, capW, 0.5f);
            return s.Markup;
        }

        string DotsSvg(int page)
        {
            int n = _pages.Count;
            float on = 18, off = 7, gap = 6, total = on + (n - 1) * (off + gap);
            var s = new UiSvg(W, 7);
            float x = (W - total) / 2;
            for (int k = 0; k < n; k++)
            {
                float w = k == page ? on : off;
                s.Box(x, 0, w, 7, new BoxStyle { Background = k == page ? "#ff8a3d" : "rgba(107,68,38,0.25)", Radius = 999 });
                x += w + gap;
            }
            return s.Markup;
        }

        // the round arrows (the app's orange, CardArt.BTN "pink"), the face and its lip
        static string OrbFace(int dir)
        {
            var (ring, colors) = CardArt.BTN["pink"];
            var s = new UiSvg(Orb, Orb);
            var id = s.NewId("og");
            s.Def($"<linearGradient id=\"{id}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"{colors[0]}\"/><stop offset=\"0.5\" stop-color=\"{colors[1]}\"/><stop offset=\"1\" stop-color=\"{colors[2]}\"/></linearGradient>");
            s.Raw($"<circle cx=\"20\" cy=\"20\" r=\"20\" fill=\"{ring}\"/><circle cx=\"20\" cy=\"20\" r=\"17.5\" fill=\"#ffffff\"/><circle cx=\"20\" cy=\"20\" r=\"14.5\" fill=\"url(#{id})\"/>");
            s.Raw("<ellipse cx=\"20\" cy=\"12.5\" rx=\"9\" ry=\"4.2\" fill=\"rgba(255,255,255,0.45)\"/>");
            string d = dir < 0 ? "M22.5 12.5 L15 20 L22.5 27.5" : "M17.5 12.5 L25 20 L17.5 27.5";
            s.Raw($"<path d=\"{d}\" transform=\"translate(0 1.6)\" fill=\"none\" stroke=\"{ring}\" stroke-width=\"4.4\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
            s.Raw($"<path d=\"{d}\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"4.4\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
            return s.Markup;
        }

        static string OrbLip() => new UiSvg(Orb, Orb).Raw($"<circle cx=\"20\" cy=\"20\" r=\"20\" fill=\"{CardArt.BTN["pink"].ring}\"/>").Markup;

        // ---- turning the pages ----------------------------------------------------------------------------------------
        public override void Trigger()
        {
            _page = 0; _from = -1; _dir = 0;
            _t0 = Ticker.Default.Now + OpenDelay;
        }

        /// <summary>The next page (`d` +1) or the one before (-1); a swipe plays the tap the arrows play.</summary>
        public void Turn(int d, bool swipe)
        {
            int to = _page + d;
            if (to < 0 || to >= _pages.Count) return;
            if (swipe) Snd.Play("tap");
            _from = _page; _page = to; _dir = d;
            _t0 = Ticker.Default.Now;
        }

        static double Clamp01(double v) => v < 0 ? 0 : v > 1 ? 1 : v;
        static double EaseOut(double p) => 1 - (1 - p) * (1 - p) * (1 - p);

        public override void Place(Affine card, float opacity)
        {
            double now = Ticker.Default.Now;
            if (double.IsNaN(_t0)) _t0 = now;
            Layers.Clear();
            var m = card * Affine.Translate(X, Y);
            // the page going out: slides away from the one coming in, fading
            if (_from >= 0)
            {
                bool any = false;
                for (int i = 0; i < _tiles[_from].Length; i++)
                {
                    var l = _tiles[_from][i];
                    double p = Clamp01((now - _t0 - i * 25) / OutMs);
                    if (p >= 1 || l.Markup == null || !_drawn[_from][i]) continue;
                    any = true;
                    l.Transform = m * Affine.Translate(TileX(_from, i) - _dir * 40 * p * p, 0);
                    l.Opacity = opacity * (float)(1 - p);
                    Layers.Add(l);
                }
                if (!any) _from = -1;
            }
            // the page coming in: each picture drawn the frame it starts, sliding in (sideways on a turn, up as the card opens)
            for (int i = 0; i < _tiles[_page].Length; i++)
            {
                double t = now - _t0 - i * Stagger;
                if (t < 0) continue;
                var l = _tiles[_page][i];
                if (!_drawn[_page][i]) { l.Set(TileSvg(_page, i), _tileW, _tileH, 4); _drawn[_page][i] = true; }
                double e = EaseOut(Clamp01(t / InMs));
                float dx = _dir != 0 ? (float)(_dir * 48 * (1 - e)) : 0, dy = _dir == 0 ? (float)(16 * (1 - e)) : 0;
                l.Transform = m * Affine.Translate(TileX(_page, i) + dx, dy);
                l.Opacity = opacity * (float)Clamp01(t / (InMs * 0.55));
                Layers.Add(l);
            }
            if (_pages.Count < 2) return;
            if (_dotsFor != _page) { _dots.Set(DotsSvg(_page), W, 7, 2); _dotsFor = _page; }
            _dots.Transform = m * Affine.Translate(0, _tileH + 9);
            _dots.Opacity = opacity;
            Layers.Add(_dots);
            // the arrows straddle the card's sides (its edges are X to the left of the column and X past its right),
            // level with the card's middle (2026-12-19, the user: "the arrows are not vertically centred": they were level
            // with the pictures' middle, well above it); the first page's ‹ and the last page's › are faded and off
            _prev.Off = _page == 0;
            _next.Off = _page == _pages.Count - 1;
            float oy = Owner != null && Owner.CardH > 0 ? Owner.CardH / 2 - Y - (Orb + Lip) / 2 : Pad + _picH / 2 - Orb / 2;
            _prev.Place(m * Affine.Translate(-X - Orb / 2, oy), opacity * (_prev.Off ? 0.35f : 1));
            _next.Place(m * Affine.Translate(W + X - Orb / 2, oy), opacity * (_next.Off ? 0.35f : 1));
            Layers.Add(_prev.Lip); Layers.Add(_prev.Face);
            Layers.Add(_next.Lip); Layers.Add(_next.Face);
        }
    }

    /// <summary>What the pictures are drawn with besides the games' own pieces: the finger, the hop arcs, the ✓ and ✗
    /// badges, a puff of smoke, sparkles, a picture's background. Markup in the picture's dp.</summary>
    public static class HowToArt
    {
        public const string Brown = "#6b4426", Green = "#26a94e", Red = "#e5394d", Gold = "#ffd23a", Orange = "#ff8a3d";
        static string F(double v) => UiSvg.F(v);

        // the cut-outs the pictures use: height / width (Resources/Stack/stack.json artList); drawn "meet", so a new
        // cut-out of another shape only changes its box
        static readonly Dictionary<string, float> Ars = new Dictionary<string, float>
        {
            ["mittens"] = 1.152f, ["peachy"] = 1.005f, ["bao"] = 0.817f, ["pip"] = 0.957f, ["mallow"] = 0.718f, ["choco"] = 1f,
            ["melo"] = 0.719f, ["berri"] = 1.003f, ["kiwi"] = 0.918f, ["puff"] = 0.957f, ["bunbun"] = 0.724f, ["nimbo"] = 0.722f,
            ["jelli"] = 1.012f, ["lemmy"] = 0.992f, ["prickle"] = 0.992f, ["sealy"] = 0.814f, ["biscuit"] = 0.945f,
            ["tutti"] = 0.976f, ["pitaya"] = 0.817f, ["dunkie"] = 0.952f, ["frybo"] = 1.116f,
        };
        public static float ArOf(string key) => Ars.TryGetValue(key, out var v) ? v : 1;

        /// <summary>An &lt;svg&gt;'s content moved to (x, y) (and `transform` after that), its ids prefixed.</summary>
        public static string Nest(string svg, string prefix, double x, double y, string transform = null)
        {
            int a = svg.IndexOf('>') + 1;
            var inner = svg.Substring(a, svg.LastIndexOf("</svg>", StringComparison.Ordinal) - a);
            inner = inner.Replace("id=\"", "id=\"" + prefix).Replace("href=\"#", "href=\"#" + prefix).Replace("url(#", "url(#" + prefix);
            return $"<g transform=\"translate({F(x)} {F(y)}){(transform != null ? " " + transform : "")}\">{inner}</g>";
        }

        /// <summary>A picture w x h whose drawing is made in a `dw` x `dh` design box, scaled to fit and centred
        /// (`bg` paints the whole w x h first: the design box's edges don't show).</summary>
        public static string Fit(float w, float h, float dw, float dh, Action<UiSvg> bg, Action<UiSvg> draw)
        {
            var s = new UiSvg(w, h);
            bg?.Invoke(s);
            var d = new UiSvg(dw, dh);
            draw(d);
            float k = Math.Min(w / dw, h / dh);
            s.Raw(Nest(d.Markup, "d", (w - dw * k) / 2, (h - dh * k) / 2, $"scale({F(k)})"));
            return s.Markup;
        }

        /// <summary>A soft top-to-bottom fill over the whole picture.</summary>
        public static void Bg(UiSvg s, string top, string bottom) =>
            s.Box(0, 0, s.W, s.H, new BoxStyle { Gradient = new[] { top, bottom } });

        // Material Icons' touch_app hand (Apache 2.0), its fingertip at (11.5, 6) of a 24 box
        const string HAND = "M18.84 15.87l-4.54-2.26c-.17-.07-.35-.11-.54-.11H13v-6c0-.83-.67-1.5-1.5-1.5S10 6.67 10 7.5v10.74l-3.43-.72c-.08-.01-.15-.03-.24-.03-.31 0-.59.13-.79.33l-.79.8 4.94 4.94c.27.27.65.44 1.06.44h6.79c.75 0 1.33-.55 1.44-1.28l.75-5.27c.01-.07.02-.14.02-.2 0-.62-.38-1.16-.91-1.38z";

        /// <summary>A pointing finger, its tip at (x, y), `size` tall-ish, turned `deg`; `tap`: rings round the tip.</summary>
        public static void Hand(UiSvg s, float x, float y, float size = 30, float deg = -12, bool tap = false)
        {
            float k = size / 24;
            if (tap)
            {
                s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(size * 0.36)}\" fill=\"rgba(255,255,255,0.35)\" stroke=\"#ffffff\" stroke-width=\"2\"/>");
                s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(size * 0.56)}\" fill=\"none\" stroke=\"rgba(255,255,255,0.7)\" stroke-width=\"1.5\"/>");
            }
            string tr = $"translate({F(x)} {F(y)}) rotate({F(deg)}) scale({F(k)}) translate(-11.5 -6)";
            s.Raw($"<path d=\"{HAND}\" transform=\"{tr}\" fill=\"{Brown}\" stroke=\"{Brown}\" stroke-width=\"3.2\" stroke-linejoin=\"round\"/>");
            s.Raw($"<path d=\"{HAND}\" transform=\"{tr}\" fill=\"#ffffff\"/>");
        }

        /// <summary>A hop's arc from (x0, y0) to (x1, y1), bowed up by `lift`, with its arrowhead: white under a
        /// `color` line, dashed or not.</summary>
        public static void Arc(UiSvg s, float x0, float y0, float x1, float y1, float lift, string color = Orange, bool dashed = true, float width = 3) =>
            Curve(s, x0, y0, (x0 + x1) / 2, Math.Min(y0, y1) - lift, x1, y1, color, dashed, width);

        /// <summary>A straight arrow from (x0, y0) to (x1, y1).</summary>
        public static void Arrow(UiSvg s, float x0, float y0, float x1, float y1, string color = Orange, bool dashed = false, float width = 3) =>
            Curve(s, x0, y0, (x0 + x1) / 2, (y0 + y1) / 2, x1, y1, color, dashed, width);

        static void Curve(UiSvg s, float x0, float y0, float cx, float cy, float x1, float y1, string color, bool dashed, float width)
        {
            // stop short of the end, where the head goes
            float tx = x1 - cx, ty = y1 - cy, tl = (float)Math.Sqrt(tx * tx + ty * ty);
            float ux = tx / tl, uy = ty / tl, head = width * 3.2f;
            float ex = x1 - ux * head * 0.6f, ey = y1 - uy * head * 0.6f;
            string d = $"M{F(x0)} {F(y0)} Q{F(cx)} {F(cy)} {F(ex)} {F(ey)}";
            string dash = dashed ? $" stroke-dasharray=\"{F(width * 2.2)} {F(width * 1.5)}\"" : "";
            s.Raw($"<path d=\"{d}\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"{F(width + 3)}\" stroke-linecap=\"round\"/>");
            s.Raw($"<path d=\"{d}\" fill=\"none\" stroke=\"{color}\" stroke-width=\"{F(width)}\" stroke-linecap=\"round\"{dash}/>");
            // the head: a triangle along the arc's last direction
            float px = -uy, py = ux;
            string tri = $"M{F(x1)} {F(y1)} L{F(x1 - ux * head + px * head * 0.62f)} {F(y1 - uy * head + py * head * 0.62f)} L{F(x1 - ux * head - px * head * 0.62f)} {F(y1 - uy * head - py * head * 0.62f)} Z";
            s.Raw($"<path d=\"{tri}\" fill=\"{color}\" stroke=\"#ffffff\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/>");
        }

        /// <summary>A round badge `r` across at (x, y) (its centre): a white tick on green, or a white ✗ on red.</summary>
        public static void Badge(UiSvg s, float x, float y, bool ok, float r = 9)
        {
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y + 1.2)}\" r=\"{F(r)}\" fill=\"{(ok ? "#167a36" : "#9e1a2c")}\"/>");
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r)}\" fill=\"{(ok ? Green : Red)}\" stroke=\"#ffffff\" stroke-width=\"2\"/>");
            float k = r / 9;
            string d = ok ? $"M{F(x - 4 * k)} {F(y + 0.2 * k)} L{F(x - 1.2 * k)} {F(y + 3 * k)} L{F(x + 4.2 * k)} {F(y - 3.2 * k)}"
                          : $"M{F(x - 3.4 * k)} {F(y - 3.4 * k)} L{F(x + 3.4 * k)} {F(y + 3.4 * k)} M{F(x + 3.4 * k)} {F(y - 3.4 * k)} L{F(x - 3.4 * k)} {F(y + 3.4 * k)}";
            s.Raw($"<path d=\"{d}\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"{F(2.6 * k)}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
        }

        /// <summary>A puff of smoke `r` round at (x, y). (Opaque: a group's opacity would cost the picture a layer, a
        /// target of its own: OPTIMIZATION.md.)</summary>
        public static void Puff(UiSvg s, float x, float y, float r)
        {
            var blobs = new (float dx, float dy, float k)[] { (-0.55f, 0.15f, 0.55f), (0.5f, 0.2f, 0.58f), (0, -0.2f, 0.7f), (-0.2f, 0.35f, 0.5f), (0.25f, 0.35f, 0.5f) };
            foreach (var b in blobs) s.Raw($"<circle cx=\"{F(x + b.dx * r)}\" cy=\"{F(y + b.dy * r + 1.2)}\" r=\"{F(b.k * r)}\" fill=\"#d9c6e8\"/>");
            foreach (var b in blobs) s.Raw($"<circle cx=\"{F(x + b.dx * r)}\" cy=\"{F(y + b.dy * r)}\" r=\"{F(b.k * r)}\" fill=\"#ffffff\"/>");
        }

        /// <summary>A four-pointed sparkle `r` round at (x, y).</summary>
        public static void Sparkle(UiSvg s, float x, float y, float r, string color = Gold)
        {
            float q = r * 0.28f;
            s.Raw($"<path d=\"M{F(x)} {F(y - r)} Q{F(x + q)} {F(y - q)} {F(x + r)} {F(y)} Q{F(x + q)} {F(y + q)} {F(x)} {F(y + r)} Q{F(x - q)} {F(y + q)} {F(x - r)} {F(y)} Q{F(x - q)} {F(y - q)} {F(x)} {F(y - r)} Z\" fill=\"{color}\" stroke=\"#ffffff\" stroke-width=\"1.2\" stroke-linejoin=\"round\"/>");
        }

        /// <summary>Speed lines: `n` short strokes at (x, y), going `deg`, `len` long.</summary>
        public static void Lines(UiSvg s, float x, float y, float deg, float len, int n = 3, string color = "#ffffff", float gap = 6)
        {
            double a = deg * Math.PI / 180;
            float ux = (float)Math.Cos(a), uy = (float)Math.Sin(a), px = -uy, py = ux;
            for (int i = 0; i < n; i++)
            {
                float o = (i - (n - 1) / 2f) * gap, l = len * (i == (n - 1) / 2 ? 1 : 0.7f);
                float sx = x + px * o, sy = y + py * o;
                s.Raw($"<path d=\"M{F(sx)} {F(sy)} L{F(sx + ux * l)} {F(sy + uy * l)}\" stroke=\"{Brown}\" stroke-opacity=\"0.35\" stroke-width=\"4\" stroke-linecap=\"round\"/>");
                s.Raw($"<path d=\"M{F(sx)} {F(sy)} L{F(sx + ux * l)} {F(sy + uy * l)}\" stroke=\"{color}\" stroke-width=\"2.4\" stroke-linecap=\"round\"/>");
            }
        }

        /// <summary>A creature's cut-out standing with its feet at (cx, bottom), `w` wide (its height `ar` x that), on a
        /// soft shadow; turned `deg` about its feet.</summary>
        public static void Creature(UiSvg s, string picture, float cx, float bottom, float w, float ar, float deg = 0, bool shadow = true, float opacity = 1)
        {
            float h = w * ar;
            if (shadow) s.Raw($"<ellipse cx=\"{F(cx)}\" cy=\"{F(bottom - 1)}\" rx=\"{F(w * 0.38)}\" ry=\"{F(w * 0.1)}\" fill=\"rgba(69,16,122,0.22)\"/>");
            if (deg != 0) s.Open($"transform=\"rotate({F(deg)} {F(cx)} {F(bottom)})\"");
            s.Image(picture, cx - w / 2, bottom - h, w, h, "xMidYMax meet", opacity);
            if (deg != 0) s.Close();
        }

        /// <summary>A creature in the middle of a move (Resources/HowTo/poses/&lt;pose&gt;.png, HowToPoses: a dance step, a hop
        /// in the air, a bite, a cheer), stood where its standing cut-out would stand: its body's middle on `cx`, its rest
        /// ground on `bottom` (a hop floats above it), `w` the width it has at rest. `flip` mirrors it (a step the other
        /// way). The shadow stays on the ground, smaller the higher it is. Returns the top of the picture.</summary>
        public static float Pose(UiSvg s, string pose, float cx, float bottom, float w, float deg = 0, bool shadow = true, float opacity = 1, bool flip = false)
        {
            var p = HowToPoses.All[pose];
            float rh = w * (HowToPoses.RestAr.TryGetValue(p.Key, out var ar) ? ar : 1), pw = p.W * rh, ph = p.H * rh;
            float ax = flip ? 1 - p.Ax : p.Ax, x = cx - ax * pw, y = bottom - p.Gy * ph;
            if (shadow)
            {
                float up = Math.Max(0, bottom - (y + ph)), k = Math.Max(0.55f, 1 - up / rh);
                s.Raw($"<ellipse cx=\"{F(cx)}\" cy=\"{F(bottom - 1)}\" rx=\"{F(w * 0.38 * k)}\" ry=\"{F(w * 0.1 * k)}\" fill=\"rgba(69,16,122,{F(0.22 * k)})\"/>");
            }
            string tf = (deg != 0 ? $"rotate({F(deg)} {F(cx)} {F(bottom)}) " : "") + (flip ? $"translate({F(2 * cx)} 0) scale(-1 1)" : "");
            if (tf.Length > 0) s.Open($"transform=\"{tf.Trim()}\"");
            s.Image(Picture(pose), x, y, pw, ph, "none", opacity);
            if (tf.Length > 0) s.Close();
            return y;
        }

        /// <summary>A pose's picture, for Resources.Load (and UiPiece.ForgetPicture).</summary>
        public static string Picture(string pose) => "HowTo/poses/" + pose;

        /// <summary>Lets the poses' pictures go (a card that drew them is gone: they're in its own texture).</summary>
        public static void ForgetPoses() { if (TwistShotCard.Forget != null) foreach (var k in HowToPoses.All.Keys) TwistShotCard.Forget(Picture(k)); }

        /// <summary>A pill with white text (Fredoka), centred on (x, y): a chip like the games' ("×2", "0:05").</summary>
        public static void Chip(UiSvg s, float x, float y, string text, float size = 11, string bg = Orange)
        {
            var t = CardArt.Style(CardArt.Display, size, "#ffffff");
            float tw = UiSvg.BoxWidth(text, t), lh = UiSvg.LineBox(t), w = tw + 12, h = lh + 4;
            s.Box(x - w / 2, y - h / 2, w, h, new BoxStyle { Background = bg, Radius = 999, BorderWidth = 2, BorderColor = "#ffffff" });
            s.Text(text, x - w / 2, y - lh / 2, t, w, 0.5f);
        }

        /// <summary>The games' ★ (a gold star with a white rim on its brown shadow), `size` across, centred on (x, y).</summary>
        public static void Star(UiSvg s, float x, float y, float size, bool earned = true) =>
            s.Raw(HowToArt.Nest(CardArt.Star(size, earned), s.NewId("st") + "-", x - size / 2, y - size / 2));
    }
}
