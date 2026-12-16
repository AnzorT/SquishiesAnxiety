// A need's meter and icon (2026-12-16, the user: "the food status bar for mittens doesnt match the one in the minigame"):
// drawn the same by the house's needs card (House/HouseNeedsCard) and Feed the Squad's meter (Games/Feed/FeedView), so
// Food looks one way everywhere: a dark track, filled green from 60, yellow from LowAt, red under (SleepArt.Meter's
// look), and its icon (Food an apple, Bath bubbles, Sleep a moon with a z).
using System;

namespace SquishSquad.Ui
{
    public static class NeedArt
    {
        /// <summary>Under this a meter is red (HouseNeeds.Low).</summary>
        public const int LowAt = 30;

        /// <summary>A meter at v (0..100) in the box (x, y, w, h), into `s`.</summary>
        public static void Meter(UiSvg s, float x, float y, float w, float h, int v)
        {
            v = Math.Max(0, Math.Min(100, v));
            string[] c = v >= 60 ? new[] { "#b6f08a", "#4cae5c" } : v >= LowAt ? new[] { "#ffe27a", "#f0a52c" } : new[] { "#ffb0a0", "#e0533d" };
            float b = Math.Max(1.5f, h * 0.14f);   // (the track's edge round the fill: 1.5 at the card's 11 px)
            s.Box(x, y, w, h, new BoxStyle { Background = "#4a2a18", Radius = h / 2 });
            float fw = (w - 2 * b) * v / 100f;
            if (fw <= 0.5f) return;
            float ih = h - 2 * b, iw = Math.Max(ih, fw);
            s.Box(x + b, y + b, iw, ih, new BoxStyle { Gradient = c, Radius = ih / 2 });
            if (iw >= 8) s.Box(x + b + 2.5f, y + b + ih * 0.14f, iw - 6, Math.Max(1.8f, ih * 0.22f), new BoxStyle { Background = "rgba(255,255,255,0.5)", Radius = 999 });
        }

        /// <summary>A need's icon ("h" Food, "c" Bath, "e" Sleep), 16 x 16 at (x, y), `k` times that size.</summary>
        public static string Icon(string need, float x, float y, float k = 1)
        {
            string body = need == "h"
                ? "<path d=\"M8 4.6C6.2 3.2 2.3 3.4 2.1 7.7C1.9 11.5 4.6 14.8 6.4 14.8C7.2 14.8 7.4 14.3 8 14.3C8.6 14.3 8.8 14.8 9.6 14.8C11.4 14.8 14.1 11.5 13.9 7.7C13.7 3.4 9.8 3.2 8 4.6Z\" fill=\"#ff5c5c\" stroke=\"#a8282f\" stroke-width=\"1.2\" stroke-linejoin=\"round\"/>"
                  + "<path d=\"M8 4.6C8 3.3 8.4 2.1 9.2 1.2\" fill=\"none\" stroke=\"#6b4426\" stroke-width=\"1.2\" stroke-linecap=\"round\"/>"
                  + "<path d=\"M9.1 2.9C9.9 1.5 11.7 1.1 12.9 1.7C12.3 3.1 10.7 3.7 9.1 2.9Z\" fill=\"#6cc04a\" stroke=\"#3d7a2a\" stroke-width=\"0.8\" stroke-linejoin=\"round\"/>"
                  + "<ellipse cx=\"5.1\" cy=\"7.6\" rx=\"1.1\" ry=\"1.8\" fill=\"rgba(255,255,255,0.6)\"/>"
                : need == "c"
                ? "<circle cx=\"6.2\" cy=\"9.6\" r=\"4.7\" fill=\"#c4ecff\" stroke=\"#2b8fc4\" stroke-width=\"1.2\"/>"
                  + "<circle cx=\"11.7\" cy=\"5\" r=\"3\" fill=\"#c4ecff\" stroke=\"#2b8fc4\" stroke-width=\"1.1\"/>"
                  + "<circle cx=\"12.6\" cy=\"12.2\" r=\"1.9\" fill=\"#c4ecff\" stroke=\"#2b8fc4\" stroke-width=\"1\"/>"
                  + "<path d=\"M3.6 8.6A2.9 2.9 0 0 1 5.8 6.7\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.3\" stroke-linecap=\"round\"/>"
                  + "<path d=\"M10.3 4.3A1.6 1.6 0 0 1 11.5 3.5\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1\" stroke-linecap=\"round\"/>"
                : "<path d=\"M7.74 2.2A6.4 6.4 0 1 0 14.29 9.76A5 5 0 0 1 7.74 2.2Z\" fill=\"#ffd650\" stroke=\"#b5730f\" stroke-width=\"1.2\" stroke-linejoin=\"round\"/>"
                  + "<path d=\"M11.4 1.3H14.4L11.4 4.7H14.4\" fill=\"none\" stroke=\"#5b6fb8\" stroke-width=\"1.2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>";
            return "<g transform=\"translate(" + UiSvg.F(x) + " " + UiSvg.F(y) + ")" + (k != 1 ? " scale(" + UiSvg.F(k) + ")" : "") + "\">" + body + "</g>";
        }
    }
}
