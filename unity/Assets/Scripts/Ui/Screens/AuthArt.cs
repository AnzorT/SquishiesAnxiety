// The start-up screens' shared pieces (from the older app's src/screens/auth/kit.js): the Main Menu's house softened behind
// ("cover"), the header with Mittens (the live creature in its slot; a still until it's drawn) and the SQUISH SQUAD logo, a
// wood or gold plaque, a gold button's light sweep, and the sizes for the phone's height. The "Update needed" pop-up
// (UpdateArt), leaving (Screens/Settings/LeaveView) and the start (Screens/Start) use them. The log in and register screen
// they were made for is gone (2027-01-01, the user: nobody registers or logs in any more).
using System;
using System.Collections.Generic;
using SquishSquad.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Ui.Screens
{
    /// <summary>kit.js useAuthSizes: the screen's sizes for its height (360, 384, 412 dp: small, the test phone, tall).</summary>
    public sealed class AuthSizes
    {
        public float W, H, Top, Head, LogoW, CardW, PadH, PadT, PadB, Gap, Track, Input, Font, Btn, BtnFont, Social;
        public static AuthSizes For(float w, float h)
        {
            float W = Math.Max(w, h), H = Math.Min(w, h);
            int t = H < 376 ? 0 : H < 400 ? 1 : 2;
            float P(float a, float b, float c) => t == 0 ? a : t == 1 ? b : c;
            return new AuthSizes
            {
                W = W, H = H, Top = P(6, 9, 10), Head = P(52, 58, 64), LogoW = P(262, 296, 324), CardW = Math.Min(P(450, 470, 490), W - 28),
                PadH = P(14, 16, 18), PadT = P(10, 12, 14), PadB = P(12, 14, 16), Gap = P(7, 9, 11), Track = P(30, 34, 36), Input = P(36, 40, 42),
                Font = P(14, 15, 15), Btn = P(38, 42, 46), BtnFont = P(17, 19, 20), Social = P(32, 36, 38),
            };
        }
    }

    public static class AuthArt
    {
        public const string Display = "Fredoka_700Bold", Black = "Nunito_900Black", Heavy = "Nunito_800ExtraBold";
        public const string INK = "#6b4426", CREAM = "#fff6e2", GOLD_TXT = "#ffd650", ROOT_BG = "#94a280";
        public const string HOUSE = "Auth/house-bg", LOGO = "Auth/logo", MITTENS = "Auth/mittens";

        /// <summary>kit.js AuthBg: the house, "cover", over its average colour (the sign-in screens' one full-screen picture).</summary>
        public static void Backdrop(List<ScreenPiece> list, float w, float h)
        {
            var s = new UiSvg(w, h);
            s.Box(0, 0, w, h, new BoxStyle { Background = ROOT_BG });
            s.Image(HOUSE, 0, 0, w, h, "xMidYMid slice");
            list.Add(new ScreenPiece { Id = "bg", Svg = s.Markup, W = w, H = h, Margin = 0 });
        }

        /// <summary>kit.js AuthHeader: Mittens on a soft floor shadow (the app's still until the live creature is drawn in its
        /// slot), the SQUISH SQUAD logo beside it.</summary>
        public static void Header(List<ScreenPiece> list, Frame mf, Frame lf, bool creatureShown)
        {
            var s = new UiSvg(mf.W, mf.H);
            float hf = mf.H * 0.12f;
            s.Box(mf.W * 0.2f, mf.H - 1 - hf, mf.W * 0.6f, hf, new BoxStyle { Radius = 999, Background = "rgba(40,20,6,0.28)" });
            if (!creatureShown) s.Image(MITTENS, 0, 0, mf.W, mf.H, "xMidYMid meet");
            list.Add(new ScreenPiece { Id = "mittens-still", Svg = s.Markup, W = mf.W, H = mf.H, Margin = 0, Transform = Affine.Translate(Screens.Pieces.Snap(mf.X), Screens.Pieces.Snap(mf.Y)) });
            list.Add(new ScreenPiece { Id = "mittens", Slot = true, W = mf.W, H = mf.H, Transform = Affine.Translate(mf.X, mf.Y) });
            list.Add(new ScreenPiece { Id = "logo", Svg = new UiSvg(lf.W, lf.H).Image(LOGO, 0, 0, lf.W, lf.H).Markup, W = lf.W, H = lf.H, Margin = 0, Transform = Affine.Translate(Screens.Pieces.Snap(lf.X), Screens.Pieces.Snap(lf.Y)) });
        }

        /// <summary>A royal plaque as a piece: its box `at` (the ring and the lip drawn round it).</summary>
        public static UiSvg PlaqueSvg(float w, float h, string variant, float radius, float rim = 2.5f, float ring = 1.6f, float lip = 3)
        {
            var s = new UiSvg(w + 2 * ring, h + 2 * ring + lip);
            Kit.Plaque(s, ring, ring, w, h, variant, radius, rim, ring, lip);
            return s;
        }

        /// <summary>A gold button's light sweep (see Glint).</summary>
        public static UiSvg GlintSvg(float w, float h, double ms) => Glint(w, h, ms);

        // royal/parts.js Glint: a soft white band (26 % of the button's width, skewed -18°) sweeping across between 1.9 and
        // 2.9 s of a 3.4 s loop (ease-in-out in 8 steps), clipped to the button (radius 18)
        const double GLINT_MS = 3400, GLINT_A = 1900 / GLINT_MS, GLINT_B = 2900 / GLINT_MS;
        static readonly double[] GLINT_AT, GLINT_K;
        static AuthArt()
        {
            GLINT_AT = new double[11]; GLINT_K = new double[11];
            GLINT_AT[0] = 0; GLINT_K[0] = 0; GLINT_AT[10] = 1; GLINT_K[10] = 1;
            for (int i = 0; i <= 8; i++)
            {
                double s = i / 8.0;
                GLINT_AT[i + 1] = GLINT_A + (GLINT_B - GLINT_A) * s;
                GLINT_K[i + 1] = s < 0.5 ? 2 * s * s : 1 - 2 * (1 - s) * (1 - s);
            }
        }
        static UiSvg Glint(float w, float h, double ms)
        {
            double p = (ms % GLINT_MS) / GLINT_MS, k = Interp(p, GLINT_AT, GLINT_K);
            float x = (float)(-w * 0.5 + w * 1.8 * k), bw = w * 0.26f;
            var s = new UiSvg(w, h);
            var clip = s.NewId("gc");
            s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(0, 0, w, h, new[] { 18f, 18, 18, 18 })}\"/></clipPath>");
            var g = s.NewId("gg");
            s.Def($"<linearGradient id=\"{g}\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.8\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>");
            // skewX(-18°) about the band's centre (RN's default origin), the band 10 dp past the top and bottom
            float cx = x + bw / 2, cy = h / 2;
            s.Raw($"<g clip-path=\"url(#{clip})\"><rect x=\"{UiSvg.F(x)}\" y=\"-10\" width=\"{UiSvg.F(bw)}\" height=\"{UiSvg.F(h + 20)}\" fill=\"url(#{g})\" transform=\"translate({UiSvg.F(cx)} {UiSvg.F(cy)}) skewX(-18) translate({UiSvg.F(-cx)} {UiSvg.F(-cy)})\"/></g>");
            return s;
        }

        static double Interp(double p, double[] xs, double[] ys)
        {
            for (int i = 0; i < xs.Length - 1; i++) if (p <= xs[i + 1]) return xs[i + 1] == xs[i] ? ys[i + 1] : ys[i] + (ys[i + 1] - ys[i]) * (p - xs[i]) / (xs[i + 1] - xs[i]);
            return ys[ys.Length - 1];
        }
    }
}
