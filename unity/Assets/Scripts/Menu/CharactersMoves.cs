// The Characters page's MOVES (2026-11-27, the user: "in the characters screen i want to have an option to let the player
// play the animations in the zip file ASMR Creature Squash Game-project-1-of-2"): the zip's All Creatures Animations page
// (its groups and moves, as the rig lists them for this creature: tools/unity/rig/native-host.js moves) as a list down
// the page's right side, under the MOVES button at the top right (2026-12-12, the user: "put it at the top right of the
// screen and make the list appear in a list that goes from up and down"; it was a sideways row in the card row's
// place): a wood panel, one move a row, dragged up and down with the finger (gliding on after a flick, the wheel too),
// each group's label sticking to the list's top while its moves pass under it. A tap on a move plays it on the creature
// on the platform (NativeRig.PlayMove), the one it's in shows gold with a play mark, a row held shrinks to 92 %. Plain
// C#, as CharactersModel (tools/unity/pages-test draws it too).
//
// Speed (OPTIMIZATION.md): the panel and every row and label are one small SVG each, made and drawn once
// (CharactersPageView keeps them by their keys, SvgKeyed, and lets the least recently drawn go past its cap); per frame
// only the visible ones are placed, with no markup or strings made.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Vector;

namespace SquishSquad.Menu
{
    public sealed class CharactersMoves
    {
        /// <summary>A move: its row's top in the list (pu, from the list's top at scroll 0); its pictures once made.</summary>
        public sealed class Move { public string Key, Name; public int Group; public double Y; internal PageDraw? Off, On; }
        /// <summary>A group: its label's top in the list and the group's height (its label and its moves), pu.</summary>
        public sealed class Group { public string Name; public double Y, H, LabelW; internal PageDraw? Pic; }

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

        // the panel (pu): Edge from the page's right edge, from `top` (under the button) down to Bottom (clear of the card
        // row's labels); the list in its well (Frame in from the panel's edge), the rows Pad in from the well's sides
        public const double Edge = 16, PanelW = 214, Bottom = 270, Frame = 8, Pad = 6, LabelH = 22, LabelGap = 5, ChipH = 30, Gap = 5, GroupGap = 10;
        const string Well = "#b9793f";
        static readonly TextStyle ChipText = new TextStyle { Font = "Nunito_800ExtraBold", Size = 12.5f, LetterSpacing = 0.2f, Color = PageText.Ink };
        static readonly TextStyle LabelText = new TextStyle { Font = "Fredoka_700Bold", Size = 12.5f, LetterSpacing = 0.4f, Color = PageText.Ink };

        /// <summary>The panel's box and the list's (its well's inside, where the rows show), pu.</summary>
        public readonly double PanelX, PanelY, PanelH, ViewX, ViewY, ViewW, ViewH;
        double ChipX => ViewX + Pad;
        double ChipW => ViewW - 2 * Pad;

        public CharactersMoves(string list, PageGeom g, double now, double top)
        {
            _g = g;
            OpenedAt = now;
            PanelX = g.PgW - Edge - PanelW; PanelY = top; PanelH = Math.Max(80, Bottom - top);
            ViewX = PanelX + Frame; ViewY = PanelY + Frame; ViewW = PanelW - 2 * Frame; ViewH = PanelH - 2 * Frame;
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

        static double LabelWidth(string name) => Math.Ceiling(PageText.Width(name, LabelText)) + 26;

        // one move a row, the rows of a group under its label; Row (the drag) holds how far the list is scrolled down
        void Layout()
        {
            double y = Pad;
            for (int gi = 0; gi < Groups.Count; gi++)
            {
                var gr = Groups[gi];
                gr.Y = y;
                gr.LabelW = Math.Min(ChipW, LabelWidth(gr.Name));
                y += LabelH + LabelGap;
                foreach (var m in Moves)
                {
                    if (m.Group != gi) continue;
                    m.Y = y;
                    y += ChipH + Gap;
                }
                gr.H = y - Gap - gr.Y;
                y = gr.Y + gr.H + GroupGap;
            }
            double content = y - GroupGap + Pad;
            Row.Max = Math.Max(0, content - ViewH);
        }

        // ---- taps --------------------------------------------------------------------------------------------------------
        /// <summary>Whether (x, y) pu is on the panel (it takes the touches there, the page's under it none).</summary>
        public bool In(double x, double y) => x >= PanelX && x < PanelX + PanelW && y >= PanelY && y < PanelY + PanelH + 5;

        /// <summary>The move under (x, y) pu, or null (not on a row, or on a label stuck over the rows).</summary>
        public string HitTest(double x, double y)
        {
            if (x < ChipX || x >= ChipX + ChipW || y < ViewY || y >= ViewY + ViewH) return null;
            double cy = y - ViewY + Row.Value;
            foreach (var gr in Groups)
            {
                double ly = StuckAt(gr);   // (stuck: its band covers the list's top down to under it)
                if (ly > gr.Y && cy < ly + LabelH + LabelGap && cy >= gr.Y && cy < gr.Y + gr.H) return null;
            }
            foreach (var m in Moves) if (cy >= m.Y - Gap / 2 && cy < m.Y + ChipH + Gap / 2) return m.Key;
            return null;
        }

        /// <summary>The chip lit: the move playing if it's one of the list's, else the one tapped while the rig is busy.</summary>
        public string Lit => Has(Now) ? Now : Now == "idle" ? (Has("idle") ? "idle" : null) : Tapped;

        // a group's label: at its place, or stuck at the list's top while its moves pass under it (within its group)
        double StuckAt(Group gr) => Math.Max(gr.Y, Math.Min(Row.Value + 3, gr.Y + gr.H - LabelH));

        /// <summary>Scrolls so the lit row shows (when MOVES opens), under its group's label.</summary>
        public void Reveal(string key)
        {
            if (!_byKey.TryGetValue(key ?? "", out var m)) return;
            if (m.Y - Row.Value < LabelH + LabelGap + 3 || m.Y + ChipH - Row.Value > ViewH - Pad) { Row.Value = m.Y - LabelH - LabelGap - 3 - (ChipH + Gap); Row.Clamp(); }
        }

        // ---- drawing -------------------------------------------------------------------------------------------------------
        static readonly Func<double, double> Ease = CssEase.Ease;

        /// <summary>Adds the panel's draws to `d`: it fades in and drops into place under the button (.26s ease).</summary>
        public void Draw(List<PageDraw> d, double now)
        {
            Row.Tick(now);
            var g = _g;
            double k = Ease(Math.Min(1, Math.Max(0, now - OpenedAt) / 260)), drop = -10 * (1 - k);
            Put(d, Panel(), PanelX, PanelY + drop, k, 1);
            int from = d.Count;
            double top = ViewY + drop - Row.Value;   // (the list's top at this scroll)
            string lit = Lit;
            foreach (var m in Moves)
            {
                double y = top + m.Y;
                if (y + ChipH < ViewY + drop - 4 || y > ViewY + drop + ViewH + 4) continue;
                bool on = m.Key == lit;
                double s = m.Key == Held ? PageGeom.HeldScale : 1;
                Put(d, Chip(m, on), ChipX, y, k, s, ChipW, ChipH);
            }
            // the labels (sticky: at the list's top while their group passes under, on a band of the well's colour)
            foreach (var gr in Groups)
            {
                double ly = StuckAt(gr), y = top + ly;
                if (y + LabelH < ViewY + drop - 4 || y > ViewY + drop + ViewH + 4) continue;
                if (ly > gr.Y) Put(d, Band(), ViewX, ViewY + drop, k, 1, 0, 0, (ly - Row.Value + LabelH + LabelGap) / BandH);
                Put(d, Label(gr), ChipX, y, k, 1);
            }
            g.ClipTo(d, from, ViewX, ViewY + drop, ViewW, ViewH);
        }

        // a cached piece at (x, y) pu, on whole pixels; `s` its scale about its middle (w x h pu); `sy` its height
        // stretched from its top (the band)
        void Put(List<PageDraw> d, PageDraw p, double x, double y, double opacity, double s, double w = 0, double h = 0, double sy = 1)
        {
            double pu = _g.Pu;
            var m = Affine.Translate(Math.Floor(x * pu + 0.5), Math.Floor(y * pu + 0.5)) * p.M;
            if (sy != 1) m = Affine.Translate(Math.Floor(x * pu + 0.5), Math.Floor(y * pu + 0.5)) * Affine.ScaleBy(1, sy) * Affine.Translate(-Math.Floor(x * pu + 0.5), -Math.Floor(y * pu + 0.5)) * m;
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
            var have = on ? m.On : m.Off;
            if (have.HasValue) return have.Value;
            string key = PageDraw.Keyed + "mv" + (on ? "1|" : "0|") + m.Name;
            double w = ChipW;
            string name = m.Name;
            // (a long name in a smaller size, to fit the row)
            double room = w - 28 - 10, tw = PageText.Width(name, ChipText);
            var ts = tw <= room ? ChipText : new TextStyle { Font = ChipText.Font, Size = (float)Math.Max(9, ChipText.Size * room / tw), LetterSpacing = ChipText.LetterSpacing, Color = ChipText.Color };
            var p = _g.Svg(key, 0, 0, w, ChipH + 3, (sv, ox, oy) =>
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
                sv.Text(name, ox + 28, oy + (H - (float)PageText.Line(ts)) / 2, ts);
            });
            if (on) m.On = p; else m.Off = p;
            return p;
        }

        PageDraw Label(Group gr)
        {
            if (gr.Pic.HasValue) return gr.Pic.Value;
            string key = PageDraw.Keyed + "mg|" + gr.Name;
            double w = gr.LabelW;
            string name = gr.Name;
            var p = _g.Svg(key, 0, 0, w, LabelH + 2, (sv, ox, oy) =>
            {
                float W = (float)w, H = (float)LabelH;
                sv.Box(ox, oy, W, H, new BoxStyle { Background = "#fff6e2", Radius = H / 2, BorderWidth = 2, BorderColor = "#6b4426", Shadows = new[] { new Shadow("#6b4426", 0, 2, 0) } });
                sv.Text(name, ox, oy + (H - (float)PageText.Line(LabelText)) / 2, LabelText, W, 0.5f);
            });
            gr.Pic = p;
            return p;
        }

        // the panel: wood as the MOVES button's (its frame), the list's well inside it, a darker wood
        PageDraw? _panel, _band;
        PageDraw Panel()
        {
            if (_panel.HasValue) return _panel.Value;
            double w = PanelW, h = PanelH;
            _panel = _g.Svg(PageDraw.Keyed + "mgpanel", 0, 0, w, h + 5, (sv, ox, oy) =>
            {
                float W = (float)w, H = (float)h, F = (float)Frame;
                sv.Box(ox, oy, W, H, new BoxStyle
                {
                    Gradient = new[] { "#f2c28c", "#dc9a5c", "#c27c40" }, Radius = 16, BorderWidth = 3, BorderColor = "#5e3a1e",
                    Shadows = new[] { new Shadow("#5e3a1e", 0, 5, 0) },
                });
                sv.Raw($"<path d=\"M{UiSvg.F(ox + 14)} {UiSvg.F(oy + 4.5f)}h{UiSvg.F(W - 28)}\" stroke=\"#ffffff\" stroke-opacity=\"0.5\" stroke-width=\"2.5\" stroke-linecap=\"round\" fill=\"none\"/>");
                sv.Box(ox + F - 2, oy + F - 2, W - 2 * F + 4, H - 2 * F + 4, new BoxStyle { Background = Well, Radius = 11, BorderWidth = 2, BorderColor = "#7a4a24" });
            });
            return _panel.Value;
        }

        // the band under a stuck label (the well's colour, the list's width): BandH pu tall, stretched to cover down to
        // under the label
        const double BandH = 40;
        PageDraw Band()
        {
            if (_band.HasValue) return _band.Value;
            double w = ViewW;
            _band = _g.Svg(PageDraw.Keyed + "mgband", 0, 0, w, BandH, (sv, ox, oy) =>
                sv.Raw($"<rect x=\"{UiSvg.F(ox)}\" y=\"{UiSvg.F(oy)}\" width=\"{UiSvg.F((float)w)}\" height=\"{UiSvg.F((float)BandH)}\" fill=\"{Well}\"/>"), 0);
            return _band.Value;
        }
    }
}
