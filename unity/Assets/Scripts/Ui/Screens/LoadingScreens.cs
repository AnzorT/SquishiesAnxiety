// Two loading screens of the Unity app's own (2026-11-29, the user's request; the React Native app has neither):
//
//   LaunchLoading  the start-up, instead of the plain launch colour (App/SplashView): the Squish Squad picture
//                  (Resources/Launch/squad.png, the user's art, its edges soft) on its own purple, drawn here as a
//                  vector (the glow, the rays, the dots carry on past the picture), breathing a little; a tip at the
//                  bottom, a new one every 3 s.
//   ShopLoading    going into the Shop: a storefront drawn from the game's own art (the wood front, a striped awning
//                  under a gold SHOP sign, windows with the real chests (Pet Shop, Fruit, Snack Shack) and squishies sitting on their shelves, a door with a
//                  swinging OPEN sign and warm light, flower boxes, the pavement), twinkles on the glass, and a tip.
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
        // what the windows show (the user, 2026-11-29): only Pet Shop's, Fruit's and Snack Shack's chests (480 x 400),
        // every rarity, and squishies of those groups sitting (Resources/Shop/img/sit: the rig's 'sit' move, posed
        // off Unity by tools/unity/loading-test/sit.mjs; 240 tall, these widths)
        static readonly string[] Chests =
        {
            "pet-common", "fruit-rare", "snack-epic", "pet-legendary",
            "fruit-common", "snack-rare", "pet-epic", "fruit-legendary",
            "snack-common", "pet-rare", "fruit-epic", "snack-legendary",
        };
        static readonly (string key, float w)[] Sitters =
        {
            ("mittens", 240), ("peachy", 278), ("boba", 231), ("biscuit", 271), ("kiwi", 292),
            ("frybo", 242), ("poppy", 293), ("berri", 272), ("scoop", 190),
        };
        static readonly string[] Twinkles = { "Shop/img/twinkle-0", "Shop/img/twinkle-1", "Shop/img/twinkle-2" };
        public const string Shade = "#3a2210";

        // the storefront's lines (dp; the screen's width varies, its height is 384)
        const float SkyH = 56, BeamH = 12, AwnTop = SkyH + BeamH, AwnH = 46, Scallop = 16, Ground = 334;
        const float DoorW = 118, DoorTop = 156, WinTop = 154, WinBottom = 300;

        readonly float _w, _h;
        readonly int _tipStart;
        string _front, _open, _glow;
        readonly string[] _tw = new string[3];
        readonly Dictionary<int, (string, float, float)> _tips = new Dictionary<int, (string, float, float)>();

        public ShopLoading(float w, float h, int tipStart) { _w = w; _h = h; _tipStart = tipStart; }

        static string F(double v) => UiSvg.F(v);

        public List<ScreenPiece> Pieces(double ms)
        {
            var list = new List<ScreenPiece>();
            _front ??= Front(_w, _h);
            list.Add(new ScreenPiece { Id = "shop-load-front", Svg = _front, W = _w, H = _h, Margin = 0 });

            // the warm light through the door's window, breathing
            float cx = _w / 2;
            const float GW = 150, GH = 110;
            _glow ??= $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{GW}\" height=\"{GH}\"><defs><radialGradient id=\"dg\"><stop offset=\"0\" stop-color=\"#fff3c4\" stop-opacity=\"0.85\"/><stop offset=\"0.5\" stop-color=\"#ffd66e\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#ffd66e\" stop-opacity=\"0\"/></radialGradient></defs><ellipse cx=\"{GW / 2}\" cy=\"{GH / 2}\" rx=\"{GW / 2}\" ry=\"{GH / 2}\" fill=\"url(#dg)\"/></svg>";
            list.Add(new ScreenPiece { Id = "shop-load-glow", Svg = _glow, W = GW, H = GH, Margin = 0, Opacity = (float)(0.75 + 0.25 * Math.Sin(2 * Math.PI * ms / 2200)) }.At(cx - GW / 2, DoorTop + 30 - GH / 2));

            // the OPEN sign on the door, swinging on its nail
            const float OW = 70, OH = 44;
            if (_open == null)
            {
                var s = new UiSvg(OW, OH);
                s.Raw($"<path d=\"M{F(OW / 2)} 2L10 16M{F(OW / 2)} 2L{F(OW - 10)} 16\" stroke=\"#5b3418\" stroke-width=\"2\" fill=\"none\" stroke-linecap=\"round\"/>");
                s.Raw($"<circle cx=\"{F(OW / 2)}\" cy=\"2.5\" r=\"2.5\" fill=\"#ffd24a\" stroke=\"#5b3418\" stroke-width=\"1\"/>");
                s.Box(3, 14, OW - 6, OH - 17, new BoxStyle { Background = "#fff6e2", BorderColor = "#5b3418", BorderWidth = 2.5f, Radius = 7 });
                var t = new TextStyle { Font = "Fredoka_700Bold", Size = 15, Color = "#2f9a4a", LetterSpacing = 1 };
                s.Text("OPEN", 0, 14 + (OH - 17) / 2 - UiSvg.LineBox(t) / 2 + 1, t, OW, 0.5f);
                _open = s.Markup;
            }
            double swing = 6 * Math.Sin(2 * Math.PI * ms / 2600);
            list.Add(new ScreenPiece { Id = "shop-load-open", Svg = _open, W = OW, H = OH, Margin = 2, Transform = Affine.Translate(cx, DoorTop + 66) * Affine.Rotate(swing) * Affine.Translate(-OW / 2, -2.5) });

            // twinkles on the windows' glass, one after another
            var (lx, rx, ww) = Windows(_w);
            var spots = new[] { (lx + ww * 0.78f, WinTop + 22f), (rx + ww * 0.2f, WinTop + 40f), (rx + ww * 0.85f, WinTop + 96f) };
            for (int i = 0; i < 3; i++)
            {
                _tw[i] ??= Pic(Twinkles[i], 24, 26);
                double p = ((ms + i * 520) % 1560) / 1560, k = Math.Sin(Math.PI * p);
                if (k <= 0.01) continue;
                var (tx, ty) = spots[i];
                list.Add(new ScreenPiece { Id = "shop-load-tw" + i, Svg = _tw[i], W = 24, H = 26, Margin = 2, Opacity = (float)k, Transform = Affine.Translate(tx, ty) * Affine.ScaleBy(0.5 + 0.6 * k, 0.5 + 0.6 * k) * Affine.Translate(-12, -13) });
            }

            LoadingTips.Add(list, LoadingTips.Shop, _tipStart, ms, _w, _h, Shade, _tips, "shop-load-tip");
            return list;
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

        // one window: a dark frame, the glass, two shelves of chests and sitting squishies, the shine, a flower box
        static void Window(UiSvg s, float x, float w, int side)
        {
            float y = WinTop, h = WinBottom - WinTop, f = 9;
            s.Box(x - 2, y - 2, w + 4, h + 4, new BoxStyle { Background = "rgba(40,20,5,0.3)", Radius = 10 });
            s.Box(x, y, w, h, new BoxStyle { Background = "#5b3418", Radius = 9 });
            float gx = x + f, gy = y + f, gw = w - 2 * f, gh = h - 2 * f;
            s.Box(gx, gy, gw, gh, new BoxStyle { Gradient = new[] { "#fff4dc", "#ffe2b0" }, GradientStops = new[] { 0f, 1 }, Radius = 3 });
            // the shelves, and what's on them (chests and squishies taking turns)
            float shelf1 = gy + gh * 0.5f, shelf2 = gy + gh - 4;
            int slots = Math.Max(2, (int)(gw / 64));
            float step = gw / slots;
            int ci = side * slots, pi = side * slots;
            foreach (var (sy, row) in new[] { (shelf1, 0), (shelf2, 1) })
            {
                for (int i = 0; i < slots; i++)
                {
                    float cx = gx + step * (i + 0.5f);
                    if ((i + row + side) % 2 == 0)
                    {
                        float iw = Math.Min(step * 0.98f, 64), ih = iw * 400 / 480;
                        s.Image("Shop/img/gc/" + Chests[ci++ % Chests.Length] + "-grow", cx - iw / 2, sy - ih + 4, iw, ih, "xMidYMid meet");
                    }
                    else
                    {
                        var (key, kw) = Sitters[pi++ % Sitters.Length];
                        float ih = Math.Min(gh * 0.4f, 48), iw = ih * kw / 240;
                        s.Image("Shop/img/sit/" + key, cx - iw / 2, sy - ih + 2, iw, ih, "xMidYMid meet");
                    }
                }
                s.Box(gx - 2, sy, gw + 4, 7, new BoxStyle { Background = "#9a5e2c", BorderColor = "#5b3418", BorderWidth = 1.5f, Radius = 2 });
            }
            // the bars across the glass, and its shine
            s.Box(gx + gw / 2 - 2, gy, 4, shelf1 - gy, new BoxStyle { Background = "#5b3418" });
            var c = s.NewId("wg");
            s.Def($"<clipPath id=\"{c}\"><rect x=\"{F(gx)}\" y=\"{F(gy)}\" width=\"{F(gw)}\" height=\"{F(gh)}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{c})\"");
            s.Raw($"<path fill=\"#ffffff\" fill-opacity=\"0.28\" d=\"M{F(gx + gw * 0.1)} {F(gy)}h26l-{F(gh * 0.6)} {F(gh)}h-26zM{F(gx + gw * 0.1 + 40)} {F(gy)}h10l-{F(gh * 0.6)} {F(gh)}h-10z\"/>");
            s.Close();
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
