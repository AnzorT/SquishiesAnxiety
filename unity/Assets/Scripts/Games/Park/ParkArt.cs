// What the park quick games draw alike (the prototypes' kit.css): the glass chips (brown glass, a white ring, white
// Fredoka words), a face bubble (a squishy's body in a white round with a coloured ring), a soft floor shadow. In world
// units; plain C#.
using System;
using SquishSquad.Ui;

namespace SquishSquad.Games.Park
{
    public static class ParkArt
    {
        public const string Glass = "rgba(91,58,41,0.82)", Ink = "#45107a", Brown = "#5b3a29";
        public const string Fred = "Fredoka_700Bold", Nun = "Nunito_800ExtraBold";

        public static TextStyle Text(double size, string color, string font = Fred) => new TextStyle { Font = font, Size = (float)size, Color = color, LineHeight = (float)size };

        /// <summary>A text's width at `size` (Fredoka).</summary>
        public static double Width(string text, double size, string font = Fred) => UiSvg.BoxWidth(text, Text(size, "#000", font));

        /// <summary>A glass chip w x h: a small label over a big value (the prototypes' .chip), or one line.</summary>
        public static UiSvg Chip(UiSvg s, double w, double h, string label, string value, string bg = Glass, string fg = "#ffffff", string labelColor = null)
        {
            s.Box(0, 0, (float)w, (float)h, new BoxStyle { Background = bg, Radius = 999, BorderWidth = 3, BorderColor = "rgba(255,255,255,0.92)" });
            if (string.IsNullOrEmpty(label)) { var t = Text(h * 0.46, fg); s.Text(value, 0, (float)((h - h * 0.46) / 2), t, (float)w, 0.5f); return s; }
            var lt = Text(h * 0.22, labelColor ?? fg, Nun); lt.LetterSpacing = 0.6f; lt.Opacity = 0.9f;
            s.Text(label, 0, (float)(h * 0.17), lt, (float)w, 0.5f);
            s.Text(value, 0, (float)(h * 0.42), Text(h * 0.42, fg), (float)w, 0.5f);
            return s;
        }

        /// <summary>A soft oval shadow, w x h (its box), the colour at its middle.</summary>
        public static string Shadow(double w, double h, string color = "rgba(91,58,41,0.30)", string id = "sh") =>
            $"<defs><radialGradient id=\"{id}\"><stop offset=\"0.55\" stop-color=\"{color}\"/><stop offset=\"1\" stop-color=\"{color}\" stop-opacity=\"0\"/></radialGradient></defs><ellipse cx=\"{UiSvg.F(w / 2)}\" cy=\"{UiSvg.F(h / 2)}\" rx=\"{UiSvg.F(w / 2)}\" ry=\"{UiSvg.F(h / 2)}\" fill=\"url(#{id})\"/>";

        /// <summary>A round bubble's ring (86 x 86 units, with a little tail under it): white inside, `ring` round it.</summary>
        public static string Bubble(string ring) =>
            $"<path d=\"M35 84 L43 98 L51 84 Z\" fill=\"{ring}\"/><circle cx=\"43\" cy=\"45\" r=\"41\" fill=\"#fff\" stroke=\"{ring}\" stroke-width=\"5\"/><circle cx=\"43\" cy=\"45\" r=\"36\" fill=\"#fff6fb\"/>";

        public static double EaseOut(double t) => 1 - Math.Pow(1 - Math.Max(0, Math.Min(1, t)), 3);
        public static double Back(double t) { t = Math.Max(0, Math.Min(1, t)); double c = 1.70158 + 1; return 1 + c * Math.Pow(t - 1, 3) + 1.70158 * Math.Pow(t - 1, 2); }
    }
}
