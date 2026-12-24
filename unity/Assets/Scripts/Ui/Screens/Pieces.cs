// What a ported screen draws, as a list of pieces: each an SVG in its own dp box (UiSvg), where it goes (any 2D
// transform, in screen dp) and its opacity, in drawing order. The Unity host (App/ScreenHost.cs) shows each one as a
// UiPiece (redrawn only when its SVG changes, so a piece that only moves costs nothing); the checks
// (tools/unity/auth-test) put them all into one SVG and draw that next to the app's screenshot.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Vector;

namespace SquishSquad.Ui.Screens
{
    public sealed class ScreenPiece
    {
        public string Id;
        public string Svg;          // UiSvg markup, W x H dp, (0, 0) its top-left
        /// <summary>Instead of Svg: a picture shown as it is (a Resources texture's path), W x H dp: nothing drawn, so a
        /// run of them is a frame-by-frame animation (the start-up screen's squishies, 2026-11-30).</summary>
        public string Picture;
        /// <summary>Instead of Svg: one CSS colour over the W x H box (a dim, a veil): a 1 x 1 texture stretched
        /// (UiPiece.SetColor), nothing drawn (OPTIMIZATION.md: a whole-screen solid as an SVG goes through a
        /// screen-sized 4x MSAA target; 2026-12-15, the daily challenges' dim).</summary>
        public string Solid;
        /// <summary>Kept on the device after its first drawing (UiPiece.KeepOnDevice): a big picture drawn from the same
        /// markup every time.</summary>
        public bool Keep;
        public float W, H;
        public float Margin = 6;    // dp drawn round the box (shadows, outlines that reach out)
        public Affine Transform = Affine.Identity;   // piece dp -> screen dp
        public float Opacity = 1;
        /// <summary>Cut to a rounded box (screen dp: x, y, w, h, its corners' radius); null: not.</summary>
        public float[] Clip;
        /// <summary>Not null: a countdown border (Ui/Sweep): Svg is the whole border, its spent part the shader's.</summary>
        public Sweep Sweep;
        /// <summary>Not an SVG: a slot the host fills (the live creature), at Transform, W x H.</summary>
        public bool Slot;
        /// <summary>With Slot: whose rig (null: Mittens, the slot's first use). A new key mounts that creature.</summary>
        public string SlotKey;
        /// <summary>A live creature the host draws on its rig (with Slot): the chest unlock's hero.</summary>
        public LiveCreature Live;
        /// <summary>A live creature the screen drives itself (with Slot; Shh! Sleepover's squad and Mama Paws): any number
        /// of them, each by its piece's Id. Transform maps its rig's 0-100 box to the screen (dp); W (dp) sizes its
        /// texture.</summary>
        public RigSlot Rig;

        public ScreenPiece At(float x, float y) { Transform = Affine.Translate(x, y); return this; }
    }

    /// <summary>The chest unlock's creature on its rig (tools/chest/host.html rigLive / popAt): which one, how long since
    /// the BAM brought it out, its place (feet at Fx, Fy, its body as big as fits W x H, screen dp) and the burst's
    /// middle (Cy), which it grows out of.</summary>
    public sealed class LiveCreature
    {
        public string Key;
        public double Ms;
        public float Fx, Fy, W, H, Cy;
    }

    /// <summary>A creature on its own rig that a screen drives (2026-12-01, Shh! Sleepover): which one, the move it plays
    /// (played again whenever MoveSeq changes), its ext channels on top of the move (applied whenever ExtSeq changes:
    /// the screen bumps the numbers, the host calls the rig only then), and a colour to multiply it by (1: as drawn).</summary>
    public sealed class RigSlot
    {
        public string Key;
        public string Move = "idle";
        public int MoveSeq;
        public Dictionary<string, double> Ext = new Dictionary<string, double>();
        public int ExtSeq;
        public float Tint = 1;
        /// <summary>0 .. 1: gone blue with cold (its colour faded and multiplied: nothing drawn again; Bubble Scrub's cold water).</summary>
        public float Cold;
        public void Play(string move) { Move = move; MoveSeq++; }
        public void SetExt(Dictionary<string, double> e) { Ext = e; ExtSeq++; }
        /// <summary>Something hugged in its paws (RigHost.Hug: markup in its own box, centred, along x; null: none).</summary>
        public string Hug;
        public int HugSeq;
        public void SetHug(string body) { if (body == Hug) return; Hug = body; HugSeq++; }
        /// <summary>Mounted on the rig's thread while the frames go on (NativeRig.CreateLater), not in the frame it's first
        /// shown, and drawn once it's there (2026-12-08, Bubble Scrub: a squad mounted in one frame froze the screen).</summary>
        public bool Later;
        /// <summary>Its rig's id once mounted (the host sets it; -1 till then): for a screen that reads the rig's own points
        /// (Bubble Scrub's faces: Games/Bath/BathRigPoints).</summary>
        public int Mounted = -1;
    }

    public static class Pieces
    {
        /// <summary>Device pixels per dp to snap the pieces' positions to (0, the default: not snapped; snapping to
        /// 2.8125 made the comparison with Chrome slightly worse, tools/unity/auth-test).</summary>
        public static float SnapScale = 0;
        public static float Snap(float dp) => SnapScale > 0 ? (float)(Math.Round(dp * SnapScale) / SnapScale) : dp;

        static string F(double v) => v.ToString("0.####", CultureInfo.InvariantCulture);

        /// <summary>All the pieces as one SVG (w x h dp): each nested with its transform and opacity, its ids prefixed
        /// so they don't clash.</summary>
        public static string Compose(IEnumerable<ScreenPiece> pieces, float w, float h)
        {
            var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"0 0 {F(w)} {F(h)}\">");
            int n = 0;
            foreach (var p in pieces)
            {
                if (p.Slot || (string.IsNullOrEmpty(p.Svg) && p.Picture == null && p.Solid == null) || p.Opacity <= 0) continue;
                var pre = "q" + (n++) + "-";
                var svg = p.Solid != null ? $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(p.W)}\" height=\"{F(p.H)}\"><rect x=\"0\" y=\"0\" width=\"{F(p.W)}\" height=\"{F(p.H)}\" fill=\"{p.Solid}\"/></svg>"
                    : p.Picture != null ? $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(p.W)}\" height=\"{F(p.H)}\"><image href=\"{p.Picture}\" x=\"0\" y=\"0\" width=\"{F(p.W)}\" height=\"{F(p.H)}\" preserveAspectRatio=\"none\"/></svg>" : p.Svg;
                int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>");
                var inner = svg.Substring(a, b - a).Replace("id=\"", "id=\"" + pre).Replace("href=\"#", "href=\"#" + pre).Replace("url(#", "url(#" + pre);
                var m = p.Transform;
                // (a piece cut to a box: its clip, in screen dp, round it)
                if (p.Clip != null) sb.Append($"<clipPath id=\"{pre}clip\"><rect x=\"{F(p.Clip[0])}\" y=\"{F(p.Clip[1])}\" width=\"{F(p.Clip[2])}\" height=\"{F(p.Clip[3])}\" rx=\"{F(p.Clip[4])}\"/></clipPath><g clip-path=\"url(#{pre}clip)\">");
                sb.Append($"<g transform=\"matrix({F(m.A)} {F(m.B)} {F(m.C)} {F(m.D)} {F(m.E)} {F(m.F)})\"");
                if (p.Opacity < 1) sb.Append($" opacity=\"{F(p.Opacity)}\"");
                sb.Append('>').Append(inner).Append("</g>");
                if (p.Clip != null) sb.Append("</g>");
            }
            sb.Append("</svg>");
            return sb.ToString();
        }
    }
}
