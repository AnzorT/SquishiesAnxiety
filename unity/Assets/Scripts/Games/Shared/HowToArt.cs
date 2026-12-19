// The yard games' popups in the app's look (webgame/app/games.js YPOP: the app's cream card, its outlined titles, its
// gold / cream buttons, the rules numbered in orange discs), shared: the yard games' how-to sheet and results card
// (Games/Yard/View/YardGameArt.cs) draw with these, and so does the HOW TO PLAY card the other mini games show before
// they start (HowToArt.Card; 2026-12-19, the user: "all the mini games need to have a how to play like the yard mini
// games do": Squish Time and the kitchen feeding game, Games/Shared/HowToOverlay.cs).
// Every size is in `cq` units: the yard games' 1cqh (a hundredth of the game's frame height); a card of its own takes
// cq = 0.97 % of the screen's height, as the yard frame's on a phone. Plain C# (no UnityEngine).
using System;
using System.Collections.Generic;
using System.Globalization;
using SquishSquad.Ui;

namespace SquishSquad.Games.Shared
{
    public static class HowToArt
    {
        public const string Fred = "Fredoka_700Bold", Nun8 = "Nunito_800ExtraBold";
        public const string INK = "#5b3418", BROWN = "#6b4426";
        static string F(double v) => UiSvg.F(v);

        /// <summary>A border width as Chrome lays it out: whole px from 1 up (0.85cqh = 3.24 -> 3; Ui/Screens/Flex.cs Bw).</summary>
        public static double Bw(double w) => w >= 1 ? Math.Floor(w) : w;
        public static TextStyle T(string font, double size, double cq, string color, double lh = 0, double ls = 0) =>
            new TextStyle { Font = font, Size = (float)(size * cq), Color = color, LineHeight = lh > 0 ? (float)(size * cq * lh) : 0, LetterSpacing = (float)ls };
        public static float Lh(TextStyle t) => t.LineHeight > 0 ? t.LineHeight : UiSvg.LineBox(t);

        // ---- the app's lettering (games.js sqTitle: OutlinedTitle) ---------------------------------------------------------
        static readonly Dictionary<string, string[]> FILLS = new Dictionary<string, string[]> { ["gold"] = new[] { "#fffbd6", "#ffe045", "#ff9500" }, ["orange"] = new[] { "#fff0d6", "#ffb05a", "#e8681c" } };
        /// <summary>`text` upper case at `size` cq, centred in a `w` wide box (its height 1.42 x size), its baseline at 1.06 x
        /// size: a deep drop, a brown halo, a white outline, the gradient letters (letter-spacing .03em).</summary>
        public static void Title(UiSvg s, string text, string fill, double size, double x, double y, double w, string id, double cq)
        {
            var T0 = (text ?? "").ToUpperInvariant();
            double px = size * cq, ls = 0.03 * px;
            var f = UiFont.Get(Fred);
            double tw = f.BoxWidth(T0, (float)px, (float)ls) - ls;   // (text-anchor middle: the advance less the last spacing)
            double x0 = x + w / 2 - tw / 2, base_ = y + size * 1.06 * cq;
            var cols = FILLS.TryGetValue(fill, out var c) ? c : FILLS["gold"];
            // (the gradient spans the text's box, its advance by the font's ascent and descent, as Chrome maps a text's
            // objectBoundingBox paint)
            double asc = f.Ascender * px / f.UnitsPerEm, desc = -f.Descender * px / f.UnitsPerEm;
            s.Def($"<linearGradient id=\"{id}\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"{F(base_ - asc)}\" x2=\"0\" y2=\"{F(base_ + desc)}\"><stop offset=\"0\" stop-color=\"{cols[0]}\"/><stop offset=\"0.5\" stop-color=\"{cols[1]}\"/><stop offset=\"1\" stop-color=\"{cols[2]}\"/></linearGradient>");
            string St(string col, double k) => $"stroke=\"{col}\" stroke-width=\"{F(k * f.UnitsPerEm)}\" stroke-linejoin=\"round\"";
            s.Open($"transform=\"translate(0 {F(size * 0.15 * cq)})\"");
            s.Glyphs(T0, (float)x0, (float)base_, Fred, (float)px, (float)ls, "#3f2412", St("#3f2412", 0.34));
            s.Close();
            s.Glyphs(T0, (float)x0, (float)base_, Fred, (float)px, (float)ls, BROWN, St(BROWN, 0.34));
            s.Glyphs(T0, (float)x0, (float)base_, Fred, (float)px, (float)ls, "#ffffff", St("#ffffff", 0.2));
            // the gradient letters: a box painted with it, cut to the glyphs (a fill on the glyphs themselves would map the
            // gradient in each glyph's own flipped units)
            var clip = new UiSvg(1, 1); clip.Glyphs(T0, (float)x0, (float)base_, Fred, (float)px, (float)ls, "#000");
            var cm = clip.Markup; int ca = cm.IndexOf("<defs>", StringComparison.Ordinal) + 6, cb = cm.IndexOf("</defs>", StringComparison.Ordinal);
            string glyphDefs = cm.Substring(ca, cb - ca).Replace("id=\"gl", "id=\"" + id + "gl"), glyphs = cm.Substring(cb + 7, cm.LastIndexOf("</svg>", StringComparison.Ordinal) - cb - 7).Replace("href=\"#gl", "href=\"#" + id + "gl");
            s.Def(glyphDefs + $"<clipPath id=\"{id}c\">{glyphs}</clipPath>");
            s.Raw($"<rect x=\"{F(x0 - px)}\" y=\"{F(base_ - asc - px)}\" width=\"{F(tw + 2 * px)}\" height=\"{F(asc + desc + 2 * px)}\" fill=\"url(#{id})\" clip-path=\"url(#{id}c)\"/>");
        }

        /// <summary>The app's card (games.js CARD: cream, a white edge, the brown ring and lip, a soft shadow; 8cq corners).</summary>
        public static BoxStyle CardStyle(double cq) => new BoxStyle
        {
            Gradient = new[] { "#fffaf0", "#fff1dc", "#f6e2c4" }, GradientStops = new[] { 0f, 0.55f, 1f }, Radius = (float)(8 * cq),
            BorderWidth = (float)Bw(0.85 * cq), BorderColor = "#ffffff",
            Shadows = new[] { new Shadow(BROWN, 0, 0, 0, (float)(0.85 * cq)), new Shadow(BROWN, 0, (float)(2.2 * cq), 0, (float)(0.85 * cq)), new Shadow("rgba(40,16,4,0.35)", 0, (float)(5 * cq), (float)(12 * cq)) },
        };

        /// <summary>The app's SdButton (games.js .yg-btn: gold, or cream with brown words): a white edge, a darker ring and
        /// lip, the shine (::before) over the top, the words in capitals (Fredoka 700, letter-spacing .03em).</summary>
        public static void Btn(UiSvg s, string label, double x, double y, double w, double h, double fontCq, bool gold, double cq)
        {
            string ring = gold ? "#9c4d06" : BROWN;
            double b = Bw(0.85 * cq);
            s.Box((float)x, (float)y, (float)w, (float)h, new BoxStyle
            {
                Gradient = gold ? new[] { "#fff7b0", "#ffd23a", "#ff9c0a" } : new[] { "#ffffff", "#fff6e8", "#f3dfbd" }, GradientStops = new[] { 0f, 0.5f, 1f },
                Radius = 999, BorderWidth = (float)b, BorderColor = "#ffffff",
                Shadows = new[] { new Shadow(ring, 0, 0, 0, (float)(0.75 * cq)), new Shadow(ring, 0, (float)(1.5 * cq), 0, (float)(0.75 * cq)) },
            });
            double iw = w - 2 * b, ih = h - 2 * b;
            s.Box((float)(x + b + iw * 0.08), (float)(y + b + 0.5 * cq), (float)(iw * 0.84), (float)(ih * 0.42), new BoxStyle { Background = "rgba(255,255,255,0.45)", Radius = 999 });
            var t = T(Fred, fontCq, cq, gold ? "#ffffff" : BROWN, 1, 0.03 * fontCq * cq);
            if (gold)
            {
                double a = 0.45 * cq, c = 0.32 * cq;
                t.Shadows = new[] { new Shadow("#9c4d06", (float)-a, 0, 0), new Shadow("#9c4d06", (float)a, 0, 0), new Shadow("#9c4d06", 0, (float)-a, 0), new Shadow("#9c4d06", 0, (float)a, 0),
                    new Shadow("#9c4d06", (float)-c, (float)-c, 0), new Shadow("#9c4d06", (float)c, (float)-c, 0), new Shadow("#9c4d06", (float)-c, (float)c, 0), new Shadow("#9c4d06", (float)c, (float)c, 0) };
            }
            string L = (label ?? "").ToUpperInvariant();
            s.Text(L, (float)(x + b), (float)(y + b + (ih - Lh(t)) / 2), t, (float)iw, 0.5f);
        }
        public static double BtnW(string label, double fontCq, double padX, double cq)
        {
            var t = T(Fred, fontCq, cq, "#fff", 1, 0.03 * fontCq * cq);
            return UiSvg.BoxWidth((label ?? "").ToUpperInvariant(), t) + 2 * padX * cq + 2 * Bw(0.85 * cq);
        }

        /// <summary>Words broken into lines no wider than maxW.</summary>
        public static List<string> Wrap(string text, TextStyle t, double maxW)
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

        /// <summary>The rules, numbered in orange discs (Squish Hop's how-to: a 7cq disc, a white edge, the words in brown
        /// Nunito 800 3.4cq) from (x, y), `cw` wide. Returns their height; draws them only when `s` is given.</summary>
        public static double Rules(UiSvg s, IList<string> rules, double x, double y, double cw, double cq)
        {
            var ht = T(Nun8, 3.4, cq, INK, 1.32);
            double disc = 7 * cq, textW = cw - disc - 2.2 * cq, lh = Lh(ht), ly = y;
            for (int i = 0; i < rules.Count; i++)
            {
                var l = Wrap(rules[i], ht, textW);
                if (s != null)
                {
                    double dx = x, dy = ly - 0.4 * cq;
                    s.Box((float)dx, (float)dy, (float)disc, (float)disc, new BoxStyle { Background = "#ff8a3d", Radius = 999, BorderWidth = (float)Bw(0.7 * cq), BorderColor = "#ffffff", Shadows = new[] { new Shadow("#e0601c", 0, 0, 0, (float)(0.35 * cq)) } });
                    var nt = T(Fred, 3.6, cq, "#ffffff", 1);
                    s.Text((i + 1).ToString(CultureInfo.InvariantCulture), (float)dx, (float)(dy + (disc - Lh(nt)) / 2), nt, (float)disc, 0.5f);
                    for (int j = 0; j < l.Count; j++) s.Text(l[j], (float)(dx + disc + 2.2 * cq), (float)(ly + j * lh), ht);
                }
                ly += Math.Max(l.Count * lh, disc - 0.4 * cq) + (i < rules.Count - 1 ? 1.6 * cq : 0);
            }
            return ly - y;
        }

        /// <summary>A HOW TO PLAY card of its own, as the yard games' sheet: the title, the numbered rules, GOT IT! (gold).
        /// `w` wide (units as `cq`'s); its height fits. `pressed`: the button drawn shrunk to 0.92 (held).</summary>
        public sealed class Card
        {
            public double W, H;
            /// <summary>GOT IT! in the card's own units, from its top-left.</summary>
            public double BtnX, BtnY, BtnW, BtnH;
            public string Svg(bool pressed) => pressed ? (_pressed ??= Draw(true)) : (_plain ??= Draw(false));
            string _plain, _pressed;
            readonly IList<string> _rules; readonly string _title, _button; readonly double _cq, _padX, _padT, _padB, _titleH, _rulesH;

            public Card(IList<string> rules, double w, double cq, string title = "How to play", string button = "Got it!")
            {
                _rules = rules; _title = title; _button = button; _cq = cq; W = w;
                double b = Bw(0.85 * cq);
                _padT = 3.4 * cq; _padB = 4.4 * cq; _padX = 5 * cq;
                double cw = w - 2 * b - 2 * _padX;
                _titleH = 6.4 * 1.42 * cq;
                _rulesH = Rules(null, rules, 0, 0, cw, cq);
                BtnH = 5.6 * cq + 2 * 2.8 * cq + 2 * b;
                BtnW = Math.Min(cw, Math.Max(cw * 0.7, HowToArt.BtnW(button, 5.6, 12, cq)));
                BtnX = (w - BtnW) / 2;
                BtnY = b + _padT + _titleH + 2.2 * cq + _rulesH + 3.6 * cq;
                H = BtnY + BtnH + 1.5 * cq + _padB + b;   // (+ the button's lip)
            }

            string Draw(bool pressed)
            {
                double cq = _cq, b = Bw(0.85 * cq), cw = W - 2 * b - 2 * _padX;
                var s = new UiSvg((float)W, (float)H);
                s.Box(0, 0, (float)W, (float)H, CardStyle(cq));
                Title(s, _title, "gold", 6.4, b + _padX, b + _padT, cw, "hwt", cq);
                Rules(s, _rules, b + _padX, b + _padT + _titleH + 2.2 * cq, cw, cq);
                double cx = BtnX + BtnW / 2, cy = BtnY + BtnH / 2;
                if (pressed) s.Open($"transform=\"translate({F(cx)} {F(cy)}) scale(0.92) translate({F(-cx)} {F(-cy)})\"");
                Btn(s, _button, BtnX, BtnY, BtnW, BtnH, 5.6, true, cq);
                if (pressed) s.Close();
                return s.Markup;
            }
        }
    }
}
