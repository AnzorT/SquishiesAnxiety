// The Characters page's MOVES (2026-11-27, the user: "in the characters screen i want to have an option to let the player
// play the animations in the zip file ASMR Creature Squash Game-project-1-of-2"): the zip's All Creatures Animations page
// (its groups and moves, as the rig lists them for this creature: tools/unity/rig/native-host.js moves) in the card row's
// place, with the card row's own ways: a sideways row dragged with the finger, a group's label sticking to the row's left
// edge while its moves pass under it, a line between groups, the arrows at its ends jumping a group. Each move is a chip
// in two rows; a tap plays it on the creature on the platform (NativeRig.PlayMove), the one it's in shows gold with a
// play mark, a chip held shrinks to 92 %. Plain C#, as CharactersModel (tools/unity/pages-test draws it too).
//
// Speed (OPTIMIZATION.md): every chip, label and line is one small SVG drawn once (CharactersPageView keeps it by its key,
// SvgKeyed, and lets the least recently drawn go past its cap); per frame only the visible ones are placed, with no
// markup or strings made. The row's draws are reused lists.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Vector;

namespace SquishSquad.Menu
{
    public sealed class CharactersMoves
    {
        public sealed class Move { public string Key, Name; public int Group; public double X, Y, W; }
        public sealed class Group { public string Name; public double X, W, LabelW; }

        public readonly List<Group> Groups = new List<Group>();
        public readonly List<Move> Moves = new List<Move>();
        public readonly DragScroll Row = new DragScroll();
        public readonly double OpenedAt;
        readonly PageGeom _g;
        readonly Dictionary<string, Move> _byKey = new Dictionary<string, Move>();

        /// <summary>The move playing now (the rig's, CharactersPage asks it a few times a second).</summary>
        public string Now;
        /// <summary>The chip tapped last: it stays lit while the rig is in a state of its own the list doesn't name (a
        /// poke going through its spots).</summary>
        public string Tapped;
        /// <summary>The chip under a finger that's down (it shrinks).</summary>
        public string Held;

        // the row (pu): its top, the labels, the two lines of chips; content from Pad to Pad short of its end
        public const double Top = 284, LabelY = 290, LabelH = 22, ChipH = 30, Row1 = 317, Row2 = 352, Pad = 54, Gap = 8, GroupGap = 30;
        static readonly TextStyle ChipText = new TextStyle { Font = "Nunito_800ExtraBold", Size = 12.5f, LetterSpacing = 0.2f, Color = PageText.Ink };
        static readonly TextStyle LabelText = new TextStyle { Font = "Fredoka_700Bold", Size = 12.5f, LetterSpacing = 0.4f, Color = PageText.Ink };

        public CharactersMoves(string list, PageGeom g, double now)
        {
            _g = g;
            OpenedAt = now;
            Group cur = null;
            foreach (var line in (list ?? "").Split('\n'))
            {
                var f = line.Split('\t');
                if (f.Length >= 2 && f[0] == "G") { cur = new Group { Name = f[1] }; Groups.Add(cur); }
                else if (f.Length >= 3 && f[0] == "M" && cur != null && !_byKey.ContainsKey(f[1]))
                {
                    var m = new Move { Key = f[1], Name = f[2], Group = Groups.Count - 1 };
                    Moves.Add(m); _byKey[m.Key] = m;
                }
            }
            // (the rig lists no empty group)
            Layout();
        }

        public int Count => Moves.Count;
        public bool Has(string key) => key != null && _byKey.ContainsKey(key);

        static double ChipW(string name) => Math.Ceiling(PageText.Width(name, ChipText)) + 42;
        static double LabelWidth(string name) => Math.Ceiling(PageText.Width(name, LabelText)) + 26;

        // the moves of a group in two lines, each move on the line that ends sooner (the top one when they're even): the
        // lines stay packed, without the holes of columns, and read nearly in the list's order
        void Layout()
        {
            double x = Pad;
            for (int gi = 0; gi < Groups.Count; gi++)
            {
                var gr = Groups[gi];
                gr.X = x;
                gr.LabelW = LabelWidth(gr.Name);
                double top = x, bottom = x;
                foreach (var m in Moves)
                {
                    if (m.Group != gi) continue;
                    m.W = ChipW(m.Name);
                    if (top <= bottom) { m.X = top; m.Y = Row1; top += m.W + Gap; }
                    else { m.X = bottom; m.Y = Row2; bottom += m.W + Gap; }
                }
                x = Math.Max(top, bottom) - Gap;
                gr.W = Math.Max(x - gr.X, gr.LabelW);
                x = gr.X + gr.W + GroupGap;
            }
            double content = x - GroupGap + Pad;
            Row.Max = Math.Max(0, content - Math.Floor(_g.PgW + 0.5));
        }

        // ---- taps --------------------------------------------------------------------------------------------------------
        /// <summary>The move under (x, y) pu, or null.</summary>
        public string HitTest(double x, double y)
        {
            if (y < Row1 - 2 || y > Row2 + ChipH + 2) return null;
            double cx = x + Row.Value;
            foreach (var m in Moves) if (cx >= m.X && cx < m.X + m.W && y >= m.Y - 2 && y < m.Y + ChipH + 2) return m.Key;
            return null;
        }

        /// <summary>The chip lit: the move playing if it's one of the list's, else the one tapped while the rig is busy.</summary>
        public string Lit => Has(Now) ? Now : Now == "idle" ? (Has("idle") ? "idle" : null) : Tapped;

        // the arrows: the previous / next group (as the card row's, 380 ms ease-in-out)
        int GroupAt() { double x0 = Row.Value + 8; int i = 0; for (int j = 0; j < Groups.Count; j++) if (Groups[j].X - Pad <= x0) i = j; return i; }
        public bool PrevOff => GroupAt() == 0 && Row.Value < 8;
        public bool NextOff => GroupAt() >= Groups.Count - 1 || Row.Value >= Row.Max - 4;
        static readonly Func<double, double> EIO = t => t < 0.5 ? 2 * t * t : 1 - Math.Pow(-2 * t + 2, 2) / 2;

        public void Jump(int dir, double now)
        {
            if (Groups.Count == 0) return;
            int at = GroupAt();
            if (dir < 0) dir = Row.Value > Groups[at].X - Pad + 8 ? 0 : -1;
            int i = Math.Max(0, Math.Min(Groups.Count - 1, at + dir));
            Row.TweenTo(Math.Max(0, Math.Min(Row.Max, Groups[i].X - Pad)), now, 380, EIO);
        }

        /// <summary>Scrolls so the lit chip shows (when MOVES opens).</summary>
        public void Reveal(string key)
        {
            if (!_byKey.TryGetValue(key ?? "", out var m)) return;
            double vw = Math.Floor(_g.PgW + 0.5);
            if (m.X - Row.Value < Pad || m.X + m.W - Row.Value > vw - Pad) { Row.Value = m.X - Pad - 40; Row.Clamp(); }
        }

        // ---- drawing -------------------------------------------------------------------------------------------------------
        readonly Dictionary<string, PageDraw> _pics = new Dictionary<string, PageDraw>();
        static readonly Func<double, double> Ease = CssEase.Ease;

        /// <summary>Adds the row's draws (clipped to the row) to `d`.</summary>
        public void Draw(List<PageDraw> d, double now)
        {
            Row.Tick(now);
            var g = _g;
            double k = Ease(Math.Min(1, Math.Max(0, now - OpenedAt) / 260)), rise = 14 * (1 - k);
            double sx = -Row.Value, vw = g.PgW;
            int from = d.Count;
            string lit = Lit;
            for (int gi = 0; gi < Groups.Count; gi++)
            {
                var gr = Groups[gi];
                if (gr.X + gr.W + sx < -20 || gr.X + sx > vw + 20) continue;
                if (gi > 0) Put(d, Sep(), gr.X - GroupGap / 2 - 1 + sx, Row1 - 2 + rise, k, 1);
            }
            foreach (var m in Moves)
            {
                double x = m.X + sx;
                if (x + m.W < -20 || x > vw + 20) continue;
                bool on = m.Key == lit;
                double s = m.Key == Held ? PageGeom.HeldScale : 1;
                Put(d, Chip(m, on), x, m.Y + rise, k, s, m.W, ChipH);
            }
            // the labels (sticky: at the row's left edge while their group passes, within their group)
            for (int gi = 0; gi < Groups.Count; gi++)
            {
                var gr = Groups[gi];
                double lx = Math.Max(gr.X, Math.Min(Row.Value + Pad, gr.X + gr.W - gr.LabelW));
                if (lx + gr.LabelW + sx < -20 || lx + sx > vw + 20) continue;
                Put(d, Label(gr), lx + sx, LabelY + rise, k, 1);
            }
            g.ClipTo(d, from, 0, Top, g.PgW, 393 - Top);
        }

        // a cached piece at (x, y) pu, on whole pixels; `s` its scale about its middle (w x h pu)
        void Put(List<PageDraw> d, PageDraw p, double x, double y, double opacity, double s, double w = 0, double h = 0)
        {
            double pu = _g.Pu;
            var m = Affine.Translate(Math.Floor(x * pu + 0.5), Math.Floor(y * pu + 0.5)) * p.M;
            if (s != 1)
            {
                double cx = (x + w / 2) * pu, cy = (y + h / 2) * pu;
                m = Affine.Translate(cx, cy) * Affine.ScaleBy(s, s) * Affine.Translate(-cx, -cy) * m;
            }
            p.M = m;
            p.Opacity = opacity;
            d.Add(p);
        }

        // the pieces, each made once (its markup) and drawn once (CharactersPageView, by its key)
        PageDraw Chip(Move m, bool on)
        {
            string key = PageDraw.Keyed + "mv" + (on ? "1|" : "0|") + m.Name;
            if (_pics.TryGetValue(key, out var p)) return p;
            double w = m.W;
            string name = m.Name;
            p = _g.Svg(key, 0, 0, w, ChipH + 3, (sv, ox, oy) =>
            {
                float W = (float)w, H = (float)ChipH;
                sv.Box(ox, oy, W, H, new BoxStyle
                {
                    Gradient = on ? new[] { "#fff3a8", "#ffd34d", "#f6a723" } : new[] { "#fffdf6", "#fff1dc" },
                    Radius = H / 2, BorderWidth = 2, BorderColor = on ? "#6b4426" : "#9a6a3e",
                    Shadows = new[] { new Shadow(on ? "#6b4426" : "#9a6a3e", 0, 3, 0) },
                });
                if (!on) sv.Raw($"<path d=\"M{UiSvg.F(ox + 4)} {UiSvg.F(oy + 6)}h{UiSvg.F(W - 8)}\" stroke=\"#ffffff\" stroke-opacity=\"0.85\" stroke-width=\"2\" stroke-linecap=\"round\" fill=\"none\"/>");
                else sv.Raw($"<path d=\"M{UiSvg.F(ox + 6)} {UiSvg.F(oy + 5.5)}h{UiSvg.F(W - 12)}\" stroke=\"#ffffff\" stroke-opacity=\"0.6\" stroke-width=\"2.5\" stroke-linecap=\"round\" fill=\"none\"/>");
                // the play mark
                float px = ox + 13, py = oy + H / 2;
                sv.Raw($"<path d=\"M{UiSvg.F(px)} {UiSvg.F(py - 5)}L{UiSvg.F(px + 8)} {UiSvg.F(py)}L{UiSvg.F(px)} {UiSvg.F(py + 5)}Z\" fill=\"{(on ? "#6b4426" : "#e2a35c")}\" stroke=\"{(on ? "#6b4426" : "#e2a35c")}\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/>");
                sv.Text(name, ox + 28, oy + (H - (float)PageText.Line(ChipText)) / 2, ChipText);
            });
            _pics[key] = p;
            return p;
        }

        PageDraw Label(Group gr)
        {
            string key = PageDraw.Keyed + "mg|" + gr.Name;
            if (_pics.TryGetValue(key, out var p)) return p;
            double w = gr.LabelW;
            string name = gr.Name;
            p = _g.Svg(key, 0, 0, w, LabelH + 2, (sv, ox, oy) =>
            {
                float W = (float)w, H = (float)LabelH;
                sv.Box(ox, oy, W, H, new BoxStyle { Background = "#fff6e2", Radius = H / 2, BorderWidth = 2, BorderColor = "#8a5a32", Shadows = new[] { new Shadow("#8a5a32", 0, 2, 0) } });
                sv.Text(name, ox, oy + (H - (float)PageText.Line(LabelText)) / 2, LabelText, W, 0.5f);
            });
            _pics[key] = p;
            return p;
        }

        PageDraw Sep()
        {
            string key = PageDraw.Keyed + "msep";
            if (_pics.TryGetValue(key, out var p)) return p;
            p = _g.Svg(key, 0, 0, 2, Row2 + ChipH - Row1 + 4, (sv, ox, oy) =>
                sv.Raw($"<rect x=\"{UiSvg.F(ox)}\" y=\"{UiSvg.F(oy)}\" width=\"2\" height=\"{UiSvg.F(Row2 + ChipH - Row1 + 4)}\" rx=\"1\" fill=\"#6b4426\" fill-opacity=\"0.28\"/>"));
            _pics[key] = p;
            return p;
        }
    }
}
