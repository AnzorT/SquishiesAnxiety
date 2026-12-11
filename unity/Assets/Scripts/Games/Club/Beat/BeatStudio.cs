// Drop the Beat's photo studio (2026-12-11, the sketch's game.js studio / sheet / armSheet): each squishy on the floor is
// drawn from its own rig, posed at exact moments (`_pose(state, ms)`), never played: a dancer's sheet is its rest pose
// (cell 0, a little smile) and 100 moments of its own `dance`, 0.1 s apart over the 10 s loop (the sketch: 200, 1/20 s
// apart; half as many to keep the photos' memory down); a crowd member's is its rest pose (held still: no blink, the gaze
// ahead) and 12 of its arms up in the air at the sketch's angles, nothing else moving. These run on the rig's thread
// (RigThread: BeatScreen posts them as long calls, a few poses each, so the frames go on); each pose's markup is made
// into a cell's drawing (the rig's 0-100 box with a margin: viewBox -15 -20 130 130, its purple floor shadow taken out)
// and drawn into the squishy's sheet off the main thread's way (BeatScreen.Photos). Also where its feet are in the cell
// (Foot: the lowest painted row in the middle half, the sketch's footOf, from the drawing's shapes). Pure C# (the rig's
// realm, no UnityEngine): tools/unity/club-beat-test runs it on the compiled rig.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;
using SquishSquad.Vector;

namespace SquishSquad.Games.Club.Beat
{
    public enum BeatKind { Dance, Cheer }

    public static class BeatStudio
    {
        public const int DanceN = 100;
        public const double DanceMs = 10000, DanceFps = DanceN / (DanceMs / 1000);
        public static readonly double[] CheerA = { 128, 133, 138, 143, 148, 153, 158, 153, 148, 143, 138, 133 };
        public static int Cells(BeatKind k) => k == BeatKind.Dance ? DanceN + 1 : CheerA.Length + 1;
        /// <summary>A cell's side in px (the sketch's 150 for the squad; the crowd's 128, smaller on the screen than the sketch's 160).</summary>
        public static int CellPx(BeatKind k) => k == BeatKind.Dance ? 150 : 128;
        /// <summary>The sheet's grid: cells across.</summary>
        public static int Cols(BeatKind k) => k == BeatKind.Dance ? 13 : 4;
        public static int Rows(BeatKind k) { int n = Cells(k), c = Cols(k); return (n + c - 1) / c; }
        public const double FootDefault = 113.0 / 130;

        // ---- on the rig's thread ----
        /// <summary>Mounts a squishy for the studio (no fidgets, looking ahead, not ticked by the clock): its rig's id.</summary>
        public static int Mount(string key)
        {
            int id = RigHost.Mount(key);
            try { RigHost.Fidgets(id, false); RigHost.Native("look", id, 3); RigHost.Hold(id, true); } catch (Exception) { /* (an older rig: as it is) */ }
            return id;
        }
        public static void Unmount(int id) { try { RigHost.Unmount(id); } catch (Exception) { } }

        static V Ctl(int id) => Rt.Invoke(Rt.G("__native"), "ctl", id);
        static void Pose(V c, string state, double ms) { try { Rt.Invoke(c, "_pose", state, ms); } catch (Exception) { /* none */ } }
        // (the controller's own ext, as the sketch's rig.ext: __native.ext is the next frame's, which a pose doesn't take)
        static void Ext(int id, Dictionary<string, double> e)
        {
            try
            {
                var o = Rt.NewObj(e.Count);
                foreach (var kv in e) o.Put(kv.Key, kv.Value);
                Rt.Invoke(Ctl(id), "ext", o.V);
            }
            catch (Exception) { }
        }
        // (the arm sheet: the gaze ahead, no blink, no double blink)
        static void Still(V c)
        {
            try
            {
                var I = Rt.Get(c, "_I"); if (I.IsNullish) return;
                var p = Rt.NewObj(2); p.Put("x", 0); p.Put("y", 0);
                Rt.Set(I, "ptr", p.V); Rt.Set(I, "blinkAt", 1e15); Rt.Set(I, "blinkT", -1e9); Rt.Set(I, "dbl", false);
            }
            catch (Exception) { }
        }
        static readonly Dictionary<string, double> Smile3 = new Dictionary<string, double> { { "smile", 0.3 } }, Smile45 = new Dictionary<string, double> { { "smile", 0.45 } };

        /// <summary>Cell `i` of a squishy's sheet of `kind` (0 the rest pose), as the rig draws it: a cell's markup (null: it
        /// can't). `id` mounted by Mount.</summary>
        public static string Shoot(int id, BeatKind kind, int i)
        {
            var c = Ctl(id);
            if (kind == BeatKind.Dance)
            {
                if (i == 0) { Ext(id, Smile3); Pose(c, "idle", 0); }
                else { Ext(id, Smile45); Pose(c, "dance", (i - 1) * DanceMs / DanceN); }
            }
            else
            {
                Still(c);
                if (i == 0) { Ext(id, Smile3); for (int k = 0; k < 30; k++) Pose(c, "idle", 0); }
                else { double a = CheerA[i - 1]; Ext(id, new Dictionary<string, double> { { "smile", 1 }, { "hap", 1 }, { "armL", a }, { "armR", a } }); Pose(c, "idle", 0); }
            }
            var svg = RigHost.Svg(id);
            return svg == null ? null : CellMarkup(svg, CellPx(kind));
        }

        // ---- the cell's drawing ----
        static readonly Regex Shadow = new Regex("<ellipse[^>]*fill=\"#6a1b9a\"[^>]*?(/>|>\\s*</ellipse>)", RegexOptions.Compiled);
        static readonly Regex RootAttr = new Regex("\\s(viewBox|width|height)=\"[^\"]*\"", RegexOptions.Compiled);
        /// <summary>A rig's markup as a cell: its 0-100 box with the sketch's margin (viewBox -15 -20 130 130), px square, its
        /// purple floor shadow taken out (the club's own shadows are under the photos).</summary>
        public static string CellMarkup(string svg, int px)
        {
            int a = svg.IndexOf("<svg", StringComparison.Ordinal); if (a < 0) return null;
            int b = svg.IndexOf('>', a); if (b < 0) return null;
            string head = RootAttr.Replace(svg.Substring(a, b - a), "");
            if (head.EndsWith("/")) head = head.Substring(0, head.Length - 1);
            string ns = head.Contains("xmlns=") ? "" : " xmlns=\"http://www.w3.org/2000/svg\"";
            if (!head.Contains("xmlns:xlink") && svg.IndexOf("xlink:", b, StringComparison.Ordinal) >= 0) ns += " xmlns:xlink=\"http://www.w3.org/1999/xlink\"";
            return head + ns + $" width=\"{px}\" height=\"{px}\" viewBox=\"-15 -20 130 130\">" + Shadow.Replace(svg.Substring(b + 1), "");
        }

        /// <summary>Where the feet are, 0..1 down a cell: the lowest edge of what's painted (an opacity of 0.43 and more: the
        /// sketch's alpha 110) across the middle half of the cell, from the drawing's shapes' boxes (the sketch read the
        /// picture's pixels; this doesn't read the GPU back).</summary>
        public static double Foot(SvgScene scene, int px)
        {
            double lo = 0; bool any = false;
            Walk(scene.Root.Children, 1, px, ref lo, ref any);
            return any ? Math.Min(1, (lo) / px) : FootDefault;
        }
        static void Walk(List<RenderNode> nodes, double op, int px, ref double lo, ref bool any)
        {
            foreach (var n in nodes)
            {
                if (n is FillNode f)
                {
                    double o = op * f.Opacity * Alpha(f.Paint);
                    if (o < 0.43 || f.Shape == null) continue;
                    double x0 = px * 0.25, x1 = px * 0.75;
                    foreach (var poly in f.Shape.Polygons)
                        foreach (var p in poly)
                            if (p.X >= x0 && p.X <= x1 && p.Y > lo && p.Y <= px) { lo = p.Y; any = true; }
                }
                else if (n is LayerNode l) Walk(l.Children, op * l.Opacity, px, ref lo, ref any);
            }
        }
        static double Alpha(Paint p)
        {
            if (p == null) return 0;
            if (p.Kind == PaintKind.Solid) return p.Color.A;
            if (p.Kind == PaintKind.Image) return 1;
            double a = 0; foreach (var s in p.Stops) a = Math.Max(a, s.color.A);
            return a;
        }
    }
}
