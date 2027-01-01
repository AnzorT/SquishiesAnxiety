// A friend standing on the grass of the start's screens: its still (Characters/still, shown as it is: nothing drawn) and, for
// the one in front, its live rig in the very same place, so the still goes as the rig comes without a jump.
// Box: where its body is in its rig's 0-100 box at rest, measured from its rig's picture (the floor shadow left out). The
// stills are those same pictures, 4 pixels to a rig unit, cut 2 pixels round the body.
using System;
using System.Collections.Generic;
using SquishSquad.Games.Park;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Screens
{
    public static class Buddy
    {
        /// <summary>The Commons of the launch, the first friends to choose from, in the row's order (functions/start.js friends is
        /// what the server takes: change them together).</summary>
        public static readonly string[] Firsts = { "mittens", "biscuit", "bean", "dunkie", "frybo", "sunny", "nana", "appy", "blueby" };

        static readonly Dictionary<string, float[]> Box = new Dictionary<string, float[]>
        {
            ["mittens"] = new[] { 17.6f, 8.7f, 94.6f, 96.5f }, ["biscuit"] = new[] { 6.9f, 14.8f, 93f, 96.5f }, ["bean"] = new[] { 16.7f, 18.9f, 83.3f, 95.5f },
            ["dunkie"] = new[] { 8.6f, 15.8f, 91.3f, 96.5f }, ["frybo"] = new[] { 9.8f, 4.8f, 90.1f, 96.5f }, ["sunny"] = new[] { 13f, 11.1f, 86.9f, 92.8f },
            ["nana"] = new[] { 25.5f, 1.9f, 74.4f, 94.2f }, ["appy"] = new[] { 10.1f, 16.4f, 89.8f, 94.5f }, ["blueby"] = new[] { 10.1f, 30f, 89.8f, 94.5f },
        };
        const float EDGE = 0.5f;

        /// <summary>Left, top, right, feet in its rig's box. (One not measured here: about there.)</summary>
        public static float[] BoxOf(string key)
        {
            if (Box.TryGetValue(key, out var b)) return b;
            if (!ParkRigBoxes.Box.TryGetValue(key, out var p)) return Other;
            return new[] { (float)p.x, (float)p.y, (float)(p.x + p.w), Math.Min((float)(p.y + p.h) - 3.6f, 96.1f) };
        }
        static readonly float[] Other = { 10, 8, 90, 96 };

        /// <summary>Its still, `s` dp to a rig unit.</summary>
        public static ScreenPiece Still(string id, string key, float s)
        {
            var b = BoxOf(key);
            return new ScreenPiece { Id = id, Picture = "Characters/still/" + key + ".png", W = (b[2] - b[0] + 2 * EDGE) * s, H = (b[3] - b[1] + 2 * EDGE) * s, Margin = 0 };
        }
        /// <summary>It stands on (x, feet), `scale` times its size (from its feet).</summary>
        public static void Stand(ScreenPiece still, float x, float feet, double scale) =>
            still.Transform = Affine.Translate(x, feet) * Affine.ScaleBy(scale, scale) * Affine.Translate(-still.W / 2, -still.H);

        /// <summary>Its live rig, standing where a still of that size would.</summary>
        public static ScreenPiece Live(string id, RigSlot rig, float s) => new ScreenPiece { Id = id, Slot = true, Rig = rig, W = 100 * s, H = 100 * s };
        public static void Stand(ScreenPiece live, float x, float feet)
        {
            var b = BoxOf(live.Rig.Key);
            float s = live.W / 100;
            live.Transform = Affine.Translate(x, feet) * Affine.ScaleBy(s, s) * Affine.Translate(-(b[0] + b[2]) / 2, -b[3] - EDGE);
        }
    }
}
