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

        // (the meter and the icons: Ui/NeedArt, as Feed the Squad draws its Food meter)
        static void Meter(UiSvg s, float x, float y, float w, float h, int v) => NeedArt.Meter(s, x, y, w, h, v);
        static string Icon(string need, float x, float y) => NeedArt.Icon(need, x, y);
    }
}
