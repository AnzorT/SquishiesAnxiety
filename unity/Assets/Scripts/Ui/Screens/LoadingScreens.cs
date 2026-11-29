// Two loading screens of the Unity app's own (2026-11-29, the user's request; the React Native app has neither):
//
//   LaunchLoading  the start-up, instead of the plain launch colour (App/SplashView): the Squish Squad picture
//                  (Resources/Launch/squad.png, the user's art, its edges soft) on its own purple, drawn here as a
//                  vector (the glow, the rays, the dots carry on past the picture), breathing a little; a tip at the
//                  bottom, a new one every 3 s.
//   ShopLoading    going into the Shop: the wood, a warm glow, the Legendary chest bobbing with coins, a gem and
//                  twinkles floating round it, the gold "Opening the Shop" with three hopping dots, and a tip.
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
        public static void Add(List<ScreenPiece> list, string[] tips, int start, double ms, float w, float h, string shade, Dictionary<int, (string, float, float)> cache, string id)
        {
            int n = (int)(ms / Every);
            double into = ms - n * Every;
            for (int k = n; k >= Math.Max(0, n - 1); k--)
            {
                double op = k == n ? (n == 0 ? 1 : Math.Min(1, into / Fade)) : 1 - Math.Min(1, into / Fade);
                if (op <= 0) continue;
                int i = (start + k) % tips.Length;
                if (!cache.TryGetValue(i, out var t)) cache[i] = t = Draw(tips[i], shade);
                var (svg, tw, th) = t;
                list.Add(new ScreenPiece { Id = id + i, Svg = svg, W = tw, H = th, Margin = 4, Opacity = (float)op }.At((float)Math.Round(w / 2 - tw / 2), h - 14 - th));
            }
        }
    }

    public sealed class LaunchLoading
    {
        public const string Picture = "Launch/squad";
        // the picture's own background, by distance (picture px) from its middle (512, 480): sampled from its edges,
        // carried on darker past them
        static readonly (float r, string c)[] Glow = { (0, "#f68ed9"), (360, "#ed73d0"), (480, "#d256d4"), (560, "#c84ad8"), (620, "#a531c6"), (700, "#7c32b1"), (1000, "#561c8c"), (1500, "#3a1066") };
        public const string Shade = "#3a0d5a";

        readonly float _w, _h;
        readonly int _tipStart;
        string _bg, _squad;
        readonly Dictionary<int, (string, float, float)> _tips = new Dictionary<int, (string, float, float)>();

        public LaunchLoading(float w, float h, int tipStart) { _w = w; _h = h; _tipStart = tipStart; }

        float Size => (float)Math.Round(_h * 0.84f);
        float Top => (float)Math.Round(_h * 0.02f);

        public List<ScreenPiece> Pieces(double ms)
        {
            float a = Size, x0 = (float)Math.Round(_w / 2 - a / 2), y0 = Top, k = a / 1024f;
            float cx = x0 + 512 * k, cy = y0 + 480 * k;
            var list = new List<ScreenPiece>();
            _bg ??= Background(_w, _h, cx, cy, k);
            list.Add(new ScreenPiece { Id = "launch-bg", Svg = _bg, W = _w, H = _h, Margin = 0 });
            if (_squad == null)
            {
                var s = new UiSvg(a, a);
                s.Image(Picture, 0, 0, a, a);
                _squad = s.Markup;
            }
            // breathing: 1 -> 1.015 -> 1 every 3.2 s, about the picture's middle
            double b = 1 + 0.0075 * (1 - Math.Cos(2 * Math.PI * ms / 3200));
            var m = Affine.Translate(x0 + a / 2, y0 + a / 2) * Affine.ScaleBy(b, b) * Affine.Translate(-a / 2, -a / 2);
            list.Add(new ScreenPiece { Id = "launch-squad", Svg = _squad, W = a, H = a, Margin = 2, Transform = m });
            LoadingTips.Add(list, LoadingTips.Launch, _tipStart, ms, _w, _h, Shade, _tips, "launch-tip");
            return list;
        }

        // the glow (a radial gradient from the picture's middle), faint rays from it, and the dot grid
        static string Background(float w, float h, float cx, float cy, float k)
        {
            string F(double v) => UiSvg.F(v);
            var s = new UiSvg(w, h);
            float R = Glow[Glow.Length - 1].r;
            var g = new System.Text.StringBuilder($"<radialGradient id=\"lg\" gradientUnits=\"userSpaceOnUse\" cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{F(R * k)}\">");
            foreach (var (r, c) in Glow) g.Append($"<stop offset=\"{F(r / R)}\" stop-color=\"{c}\"/>");
            s.Def(g.Append("</radialGradient>").ToString());
            s.Raw($"<rect x=\"0\" y=\"0\" width=\"{F(w)}\" height=\"{F(h)}\" fill=\"url(#lg)\"/>");
            // 28 rays, every other one a little lighter
            double L = Math.Sqrt(w * w + h * h);
            var rays = new System.Text.StringBuilder("<path fill=\"#ffffff\" fill-opacity=\"0.05\" d=\"");
            for (int i = 0; i < 28; i += 2)
            {
                double a0 = 2 * Math.PI * i / 28, a1 = 2 * Math.PI * (i + 1) / 28;
                rays.Append($"M{F(cx)} {F(cy)}L{F(cx + L * Math.Cos(a0))} {F(cy + L * Math.Sin(a0))}L{F(cx + L * Math.Cos(a1))} {F(cy + L * Math.Sin(a1))}Z");
            }
            s.Raw(rays.Append("\"/>").ToString());
            // the dots: every 40 picture px, as the picture's
            float step = 40 * k, r0 = 2.2f * k * 2;
            var dots = new System.Text.StringBuilder("<g fill=\"#ffffff\" fill-opacity=\"0.13\">");
            for (float y = cy % step; y < h; y += step)
                for (float x = cx % step; x < w; x += step)
                    dots.Append($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r0)}\"/>");
            s.Raw(dots.Append("</g>").ToString());
            return s.Markup;
        }
    }

    public sealed class ShopLoading
    {
        public const string Chest = "Shop/img/gc/forest-legendary-grow";   // 480 x 400
        const string Coin = "Shop/img/coin-0", Gem = "Shop/img/gem-0";      // 160 x 160
        static readonly string[] Twinkles = { "Shop/img/twinkle-0", "Shop/img/twinkle-1", "Shop/img/twinkle-2" };
        public const string Shade = "#3a2210";

        readonly float _w, _h;
        readonly int _tipStart;
        string _wood, _glow, _chest, _coin, _gem, _title, _dot;
        readonly string[] _tw = new string[3];
        float _titleW, _titleH;
        readonly Dictionary<int, (string, float, float)> _tips = new Dictionary<int, (string, float, float)>();

        public ShopLoading(float w, float h, int tipStart) { _w = w; _h = h; _tipStart = tipStart; }

        static string Pic(string href, float w, float h)
        {
            var s = new UiSvg(w, h);
            s.Image(href, 0, 0, w, h, "xMidYMid meet");
            return s.Markup;
        }

        public List<ScreenPiece> Pieces(double ms)
        {
            var list = new List<ScreenPiece>();
            _wood ??= Kit.WoodBg(_w, _h);
            list.Add(new ScreenPiece { Id = "shop-load-wood", Svg = _wood, W = _w, H = _h, Margin = 0 });

            // the column: the title, the chest, the dots; centred, a little above the middle
            if (_title == null) (_title, _titleW, _titleH) = RoyalLettering.Draw("Opening the Shop", 30, "gold");
            const float CW = 216, CH = 180, DOTS = 20, GAP = 6;
            float colH = _titleH + GAP + CH + GAP + DOTS, top = (_h - 30 - colH) / 2;
            float cx = _w / 2, chestY = top + _titleH + GAP, chestMid = chestY + CH / 2;

            // the warm glow behind the chest
            const float G = 320;
            _glow ??= $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{G}\" height=\"{G}\"><defs><radialGradient id=\"sg\"><stop offset=\"0\" stop-color=\"#fff3c4\" stop-opacity=\"0.75\"/><stop offset=\"0.45\" stop-color=\"#ffd66e\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#ffd66e\" stop-opacity=\"0\"/></radialGradient></defs><circle cx=\"{G / 2}\" cy=\"{G / 2}\" r=\"{G / 2}\" fill=\"url(#sg)\"/></svg>";
            double glowK = 1 + 0.04 * Math.Sin(2 * Math.PI * ms / 2400);
            list.Add(new ScreenPiece { Id = "shop-load-glow", Svg = _glow, W = G, H = G, Margin = 0, Transform = Affine.Translate(cx, chestMid) * Affine.ScaleBy(glowK, glowK) * Affine.Translate(-G / 2, -G / 2) });

            // coins, a gem and twinkles round it, floating (each on its own beat)
            _coin ??= Pic(Coin, 44, 44);
            _gem ??= Pic(Gem, 46, 46);
            void Float(string id, string svg, float size, float x, float y, double period, double phase, double turn)
            {
                double p = 2 * Math.PI * (ms / period + phase);
                var m = Affine.Translate(x, y + 6 * Math.Sin(p)) * Affine.Rotate(turn * Math.Sin(p * 0.5)) * Affine.Translate(-size / 2, -size / 2);
                list.Add(new ScreenPiece { Id = id, Svg = svg, W = size, H = size, Margin = 2, Transform = m });
            }
            Float("shop-load-coin0", _coin, 44, cx - 150, chestMid - 34, 1900, 0, 10);
            Float("shop-load-coin1", _coin, 44, cx + 152, chestMid + 30, 2100, 0.35, -10);
            Float("shop-load-coin2", _coin, 34, cx - 128, chestMid + 52, 1700, 0.6, 8);
            Float("shop-load-gem", _gem, 46, cx + 136, chestMid - 46, 2300, 0.15, -8);

            // the chest: a slow bob, and a little squash at the bottom of it
            _chest ??= Pic(Chest, CW, CH);
            double bob = Math.Sin(2 * Math.PI * ms / 1600);
            double sq = 1 - 0.025 * Math.Max(0, -bob);
            var cm = Affine.Translate(cx, chestY + CH - 4 * bob) * Affine.ScaleBy(1 / Math.Sqrt(sq), sq) * Affine.Translate(-CW / 2, -CH);
            list.Add(new ScreenPiece { Id = "shop-load-chest", Svg = _chest, W = CW, H = CH, Margin = 2, Transform = cm });

            // twinkles: grow and fade, one after another
            var spots = new[] { (cx - 92, chestY + 18), (cx + 98, chestY + 6), (cx + 64, chestY + CH - 24) };
            for (int i = 0; i < 3; i++)
            {
                _tw[i] ??= Pic(Twinkles[i], 24, 26);
                double p = ((ms + i * 466) % 1400) / 1400;
                double k = Math.Sin(Math.PI * p);
                if (k <= 0.01) continue;
                var (tx, ty) = spots[i];
                list.Add(new ScreenPiece { Id = "shop-load-tw" + i, Svg = _tw[i], W = 24, H = 26, Margin = 2, Opacity = (float)k, Transform = Affine.Translate(tx, ty) * Affine.ScaleBy(0.5 + 0.6 * k, 0.5 + 0.6 * k) * Affine.Translate(-12, -13) });
            }

            list.Add(new ScreenPiece { Id = "shop-load-title", Svg = _title, W = _titleW, H = _titleH }.At((float)Math.Round(cx - _titleW / 2), top));

            // the dots, as Squish Time's "Getting ready"
            _dot ??= "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"10\" height=\"10\"><circle cx=\"5\" cy=\"5\" r=\"5\" fill=\"#6b4426\"/><circle cx=\"5\" cy=\"5\" r=\"3\" fill=\"#ffd24a\"/></svg>";
            float dy = chestY + CH + GAP + 10, dx = cx - (3 * 10 + 2 * 6) / 2f;
            for (int i = 0; i < 3; i++)
            {
                double d = ms - i * 160, y = 0;
                if (d > 0) { double p = d % 640 / 640; y = -7 * (1 - Math.Cos(2 * Math.PI * p)) / 2; }
                list.Add(new ScreenPiece { Id = "shop-load-dot" + i, Svg = _dot, W = 10, H = 10, Margin = 1 }.At(dx + i * 16, dy + (float)y));
            }

            LoadingTips.Add(list, LoadingTips.Shop, _tipStart, ms, _w, _h, Shade, _tips, "shop-load-tip");
            return list;
        }
    }
}
