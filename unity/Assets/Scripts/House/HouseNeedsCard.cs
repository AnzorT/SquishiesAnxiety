// The picked squishy's needs card (2026-12-08, the user: "when i press the character i dont see his food, bath and sleep
// meter"): his name, then three meters, Food (h), Bath (c) and Sleep (e) of HouseNeeds, green / yellow / red as the
// Sleepover's energy meters (Games/Sleep/SleepArt.Meter); a meter under HouseNeeds.Low has its label red too.
// HouseScreen.DrawNeeds shows it at the frame's bottom right while a squishy is picked, drawn again only when his name or
// a meter's whole number changes (a need drops ~1 a 20 s while the house is open: HouseCreatures DECAY).
// Plain C# (tools/unity/house-test `needscard` draws it to a PNG).
using System;
using SquishSquad.Ui;

namespace SquishSquad.House
{
    public static class HouseNeedsCard
    {
        /// <summary>The card's size (the 852 x 393 frame's px) and the margin its ring and drop need round it.</summary>
        public const float W = 172, H = 92, Margin = 8;
        /// <summary>The meters top to bottom: the need (HouseNeeds) and its label.</summary>
        public static readonly (string need, string label)[] Rows = { ("h", "Food"), ("c", "Bath"), ("e", "Sleep") };

        const float Pad = 12, RowTop = 31, RowStep = 20, BarX = 70, BarH = 11;
        static readonly TextStyle LabelSt = new TextStyle { Font = "Fredoka_600SemiBold", Size = 11.5f, Color = "#8a5a36" };
        static readonly TextStyle LabelLowSt = new TextStyle { Font = "Fredoka_600SemiBold", Size = 11.5f, Color = "#d8402f" };

        /// <summary>A meter as shown: a whole number 0..100.</summary>
        public static int Shown(double v) => double.IsNaN(v) ? 0 : (int)Math.Round(Math.Max(0, Math.Min(HouseNeeds.Max, v)));

        /// <summary>The card's height with this many meters (H: all three).</summary>
        public static float HeightFor(int rows) => RowTop + Math.Max(1, rows) * RowStep + 1;
        /// <summary>How many meters it shows: the open needs' (HouseNeeds.Open; none: the card isn't shown).</summary>
        public static int RowsOpen() { int n = 0; foreach (var r in Rows) if (HouseNeeds.Open(r.need)) n++; return n; }

        /// <summary>The card's SVG (W x HeightFor(RowsOpen())): `name` and the three meters' values (0..100, Rows' order).
        /// A locked need's meter is left out (2026-12-16: its game not open yet, HouseNeeds.Open): a new player's card
        /// shows Food alone once the fridge is bought.</summary>
        public static string Svg(string name, int food, int bath, int sleep)
        {
            float H = HeightFor(RowsOpen());
            var s = new UiSvg(W, H).Box(0, 0, W, H, new BoxStyle
            {
                Background = "#fff6e2", Radius = 16,
                // (the name tag's ring and drop: HouseSquadView.Bubble)
                Shadows = new[] { new Shadow("#6b4426", 0, 0, 0, 2.5f), new Shadow("rgba(107,68,38,0.35)", 0, 3, 0, 2.5f) },
            });
            // his name: smaller for a long one, down to 11 px, then cut
            var st = new TextStyle { Font = "Fredoka_700Bold", Size = 15, Color = "#5b3418" };
            float room = W - 2 * Pad;
            while (st.Size > 11 && UiSvg.BoxWidth(name, st) > room) st.Size -= 0.5f;
            string shown = name;
            while (shown.Length > 1 && UiSvg.BoxWidth(shown, st) > room) shown = shown.Substring(0, shown.Length - 1);
            if (shown != name) shown = shown.Substring(0, Math.Max(1, shown.Length - 2)).TrimEnd() + "...";
            s.Text(shown, Pad, 6 + (15 - st.Size) / 2, st);
            int[] v = { food, bath, sleep };
            for (int i = 0, row = 0; i < Rows.Length; i++)
            {
                if (!HouseNeeds.Open(Rows[i].need)) continue;
                float y = RowTop + row++ * RowStep;
                s.Raw(Icon(Rows[i].need, Pad, y));
                bool low = v[i] < HouseNeeds.Low;
                s.Text(Rows[i].label, Pad + 20, y, low ? LabelLowSt : LabelSt);
                Meter(s, BarX, y + 2.5f, W - BarX - Pad, BarH, v[i]);
            }
            return s.Markup;
        }

        // a meter (SleepArt.Meter's look): a dark track, filled green from 60, yellow from 30, red under; a light line on
        // the fill's top
        static void Meter(UiSvg s, float x, float y, float w, float h, int v)
        {
            v = Math.Max(0, Math.Min(100, v));
            string[] c = v >= 60 ? new[] { "#b6f08a", "#4cae5c" } : v >= HouseNeeds.Low ? new[] { "#ffe27a", "#f0a52c" } : new[] { "#ffb0a0", "#e0533d" };
            s.Box(x, y, w, h, new BoxStyle { Background = "#4a2a18", Radius = h / 2 });
            float fw = (w - 3) * v / 100f;
            if (fw <= 0.5f) return;
            float iw = Math.Max(h - 3, fw);
            s.Box(x + 1.5f, y + 1.5f, iw, h - 3, new BoxStyle { Gradient = c, Radius = (h - 3) / 2 });
            if (iw >= 8) s.Box(x + 4, y + 2.6f, iw - 6, 1.8f, new BoxStyle { Background = "rgba(255,255,255,0.5)", Radius = 0.9f });
        }

        // the rows' icons, 16 x 16 at (x, y): an apple, bubbles, a moon with a z
        static string Icon(string need, float x, float y)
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
            return "<g transform=\"translate(" + UiSvg.F(x) + " " + UiSvg.F(y) + ")\">" + body + "</g>";
        }
    }
}
