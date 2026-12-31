// The Characters page's filters and its row's sections (2026-12-31, the user: "don't show like Snack Shack, fruits, and
// etc. I want to show everyone together, like first the common, then the rare, then epic, then legendary, and then have
// filters ... common, rare, legendary, epic, and then like the groups themselves"): the row holds every creature that's
// out, a section a rarity (within one, the groups' own order), and the chips at the page's left, under its title, show
// ALL, one rarity, one group, or one rarity of one group (a lit chip tapped again goes out; ALL puts both out). Only the
// rarities and the groups with a creature out get a chip. Plain C#, as CharactersModel (tools/unity/pages-test draws it).
//
// Speed (OPTIMIZATION.md, "Many small drawn pieces on a page"): every chip, label and the empty row's line is one small
// SVG made and drawn once (CharactersPageView keeps them by their "#" keys); a frame only places them.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Vector;

namespace SquishSquad.Menu
{
    public sealed class CharactersFilter
    {
        /// <summary>A creature of the row: its place (pu: x in the row's content, y from the row's top), its group (index
        /// in the layout's groups) and its pictures, found once.</summary>
        public sealed class Card
        {
            public CharactersLayout.Creature Who;
            public CharactersLayout.CardSet Set;
            public string DrawKey;
            public int Rar, Group;
            public double X, Y, W, H;
        }

        /// <summary>A rarity's cards in the row: its left edge and width (pu), and its label.</summary>
        public sealed class Section
        {
            public int Rar;
            public double X, W, LabelW;
            public readonly List<Card> Cards = new List<Card>();
            internal string LabelText;
            internal PageDraw Label;
        }

        public enum ChipKind { All, Rarity, Group }

        /// <summary>A chip: its box (pu) and its two pictures (out, lit) once made.</summary>
        public sealed class Chip
        {
            public ChipKind Kind;
            public int Value;            // the rarity, or the group's index
            public string Key, Name;     // Key: what a tap says (CharactersModel.HitTest)
            public double X, Y, W, H;
            internal string Text;        // what its pictures say (ALL's count changes)
            internal PageDraw? Off, On;
        }

        public readonly List<Chip> Chips = new List<Chip>();
        public readonly List<Section> Sections = new List<Section>();
        /// <summary>The rarity and the group shown (-1: every one).</summary>
        public int Rarity { get; private set; } = -1;
        public int Group { get; private set; } = -1;
        /// <summary>The row's content, pu (its room at both ends in it).</summary>
        public double ContentW { get; private set; }

        readonly CharactersLayout _l;
        readonly PageGeom _g;
        readonly double _clientW;
        readonly Func<string, bool> _owns;
        readonly List<Card> _all = new List<Card>();   // every creature out, in the row's order

        // the row as the app's was: the cards 63 apart, 22 between two sections, 54 at both ends (clear of the arrows)
        const double Step = 63, SectionGap = 22, End = 54;
        // the chips (pu): from the back orb's edge, under the title, down to over the row's labels, two side by side
        const double Left = 16, Top = 72, Bottom = 268, MaxW = 262, MaxH = 28, ChipGap = 6, BlockGap = 5;
        /// <summary>A section's label, pu high.</summary>
        public const double LabelH = 18;
        static readonly string[] Names = { "Common", "Rare", "Epic", "Legendary", "Rainbow" };
        const string Ink = PageText.Ink;
        static readonly TextStyle ChipStyle = new TextStyle { Font = "Fredoka_700Bold", Size = 13, LetterSpacing = 0.3f, Color = Ink };
        static readonly TextStyle LabelStyle = new TextStyle { Font = "Nunito_800ExtraBold", Size = 10.5f, LetterSpacing = 0.2f, Color = Ink };

        public CharactersFilter(CharactersLayout l, PageGeom g, double clientW, Func<string, bool> owns)
        {
            _l = l; _g = g; _clientW = clientW; _owns = owns;
            for (int gi = 0; gi < l.groups.Length; gi++)
            {
                var gr = l.groups[gi];
                for (int i = 0; i < gr.ids.Length; i++)
                {
                    int id = gr.ids[i];
                    var c = Array.Find(l.roster, x => x.id == id);
                    if (c == null) continue;
                    _all.Add(new Card
                    {
                        Who = c, Set = Array.Find(l.cards, x => x.key == c.key), DrawKey = "card-" + c.key,
                        Rar = Math.Max(0, Math.Min(Names.Length - 1, c.rar)), Group = gi,
                        Y = gr.cards[i * 4 + 1], W = gr.cards[i * 4 + 2], H = gr.cards[i * 4 + 3],
                    });
                }
            }
            // (the rarities one after another; List.Sort isn't stable, so by hand)
            var byRar = new List<Card>(_all.Count);
            for (int r = 0; r < Names.Length; r++) foreach (var c in _all) if (c.Rar == r) byRar.Add(c);
            _all = byRar;
            MakeChips();
            Lay();
        }

        /// <summary>Every creature out, in the row's order when nothing is filtered.</summary>
        public IReadOnlyList<Card> All => _all;

        /// <summary>A chip tapped: true if the row changed.</summary>
        public bool Tap(string key)
        {
            var c = Chips.Find(q => q.Key == key);
            if (c == null) return false;
            int r = Rarity, g = Group;
            if (c.Kind == ChipKind.All) r = g = -1;
            else if (c.Kind == ChipKind.Rarity) r = r == c.Value ? -1 : c.Value;
            else g = g == c.Value ? -1 : c.Value;
            if (r == Rarity && g == Group) return false;
            Rarity = r; Group = g;
            Lay();
            return true;
        }

        /// <summary>The player's creatures changed: the counts said again.</summary>
        public void Recount()
        {
            foreach (var s in Sections) MakeLabel(s);
            foreach (var c in Chips) if (c.Kind == ChipKind.All) { string t = AllText(); if (t != c.Text) { c.Text = t; c.Off = c.On = null; } }
        }

        public bool Lit(Chip c) => c.Kind == ChipKind.All ? Rarity < 0 && Group < 0 : c.Kind == ChipKind.Rarity ? Rarity == c.Value : Group == c.Value;

        /// <summary>The chip under (x, y) pu (the gaps between chips are the nearest one's), or null.</summary>
        public string HitTest(double x, double y)
        {
            const double m = ChipGap / 2;
            foreach (var c in Chips) if (x >= c.X - m && y >= c.Y - m && x < c.X + c.W + m && y < c.Y + c.H + m) return c.Key;
            return null;
        }

        // ---- the row -----------------------------------------------------------------------------------------------------
        void Lay()
        {
            Sections.Clear();
            Section cur = null;
            double x = End;
            foreach (var c in _all)
            {
                if (Rarity >= 0 && c.Rar != Rarity || Group >= 0 && c.Group != Group) continue;
                if (cur == null || cur.Rar != c.Rar)
                {
                    if (cur != null) x += SectionGap - (Step - cur.Cards[0].W);
                    Sections.Add(cur = new Section { Rar = c.Rar, X = x });
                }
                c.X = x;
                cur.Cards.Add(c);
                cur.W = x + c.W - cur.X;
                x += Step;
            }
            ContentW = cur == null ? 0 : cur.X + cur.W + End;
            foreach (var s in Sections) MakeLabel(s);
            // (a short row stands in the page's middle; its label can be wider than one card)
            if (cur != null && ContentW < _clientW)
            {
                double dx = Math.Floor((_clientW - ContentW) / 2);
                foreach (var s in Sections) { s.X += dx; foreach (var c in s.Cards) c.X += dx; }
            }
        }

        void MakeLabel(Section s)
        {
            int have = 0;
            foreach (var c in s.Cards) if (_owns(c.Who.key)) have++;
            string name = Names[s.Rar], count = have + "/" + s.Cards.Count, all = name + "  " + count;
            if (s.LabelText == all) return;
            s.LabelText = all;
            double tw = PageText.Width(name, LabelStyle), w = Math.Ceiling(tw + PageText.Width(count, LabelStyle) + 32);
            s.LabelW = w;
            string dot = _l.rar[s.Rar].dot;
            s.Label = _g.Svg(PageDraw.Keyed + "cs|" + all, 0, 0, w, LabelH, (sv, ox, oy) =>
            {
                float W = (float)w, H = (float)LabelH, ty = oy + (H - (float)PageText.Line(LabelStyle)) / 2;
                sv.Box(ox, oy, W, H, new BoxStyle { Background = "#fff6e2", Radius = H / 2, BorderWidth = 1.5f, BorderColor = Ink });
                Dot(sv, ox + 11, oy + H / 2, 3.6f, dot);
                sv.Text(name, ox + 18, ty, LabelStyle);
                sv.Text(count, ox + 18 + (float)tw + 5, ty, new TextStyle { Font = LabelStyle.Font, Size = LabelStyle.Size, LetterSpacing = LabelStyle.LetterSpacing, Color = "#a0713f" });
            });
        }

        static void Dot(UiSvg sv, float cx, float cy, float r, string colour) =>
            sv.Raw($"<circle cx=\"{UiSvg.F(cx)}\" cy=\"{UiSvg.F(cy)}\" r=\"{UiSvg.F(r)}\" fill=\"{colour}\" stroke=\"{Ink}\" stroke-width=\"1.4\"/>");

        // ---- the chips ---------------------------------------------------------------------------------------------------
        string AllText()
        {
            int have = 0;
            foreach (var c in _all) if (_owns(c.Who.key)) have++;
            return "All  " + have + "/" + _all.Count;
        }

        void MakeChips()
        {
            var rars = new List<Chip>();
            var groups = new List<Chip>();
            for (int r = 0; r < Names.Length; r++)
                if (_all.Exists(c => c.Rar == r)) rars.Add(new Chip { Kind = ChipKind.Rarity, Value = r, Key = "r" + r, Name = Names[r], Text = Names[r] });
            for (int gi = 0; gi < _l.groups.Length; gi++)
                if (_all.Exists(c => c.Group == gi)) groups.Add(new Chip { Kind = ChipKind.Group, Value = gi, Key = "g" + gi, Name = _l.groups[gi].name, Text = _l.groups[gi].name });
            // the room left of the platform (its rim 112 from the page's middle, its glow round it)
            double w = Math.Max(96, Math.Min(MaxW, _g.PgW / 2 - 112 - 20 - Left));
            int cols = w >= 180 ? 2 : 1;
            if (cols == 1 && 1 + rars.Count + groups.Count > 9) cols = 2;   // (too many for one column: small ones)
            int rows = 1 + (rars.Count + cols - 1) / cols + (groups.Count + cols - 1) / cols;
            double h = Math.Min(MaxH, (Bottom - Top - 2 * BlockGap - (rows - 1) * ChipGap) / rows), cw = (w - (cols - 1) * ChipGap) / cols, y = Top;
            Chips.Add(new Chip { Kind = ChipKind.All, Key = "all", Name = "All", Text = AllText(), X = Left, Y = y, W = w, H = h });
            y += h + ChipGap + BlockGap;
            foreach (var block in new[] { rars, groups })
            {
                if (block.Count == 0) continue;
                for (int i = 0; i < block.Count; i++)
                {
                    var c = block[i];
                    c.X = Left + i % cols * (cw + ChipGap); c.Y = y + i / cols * (h + ChipGap); c.W = cw; c.H = h;
                    Chips.Add(c);
                }
                y += (block.Count + cols - 1) / cols * (h + ChipGap) + BlockGap;
            }
        }

        PageDraw Picture(Chip c, bool on)
        {
            var have = on ? c.On : c.Off;
            if (have.HasValue) return have.Value;
            string dot = c.Kind == ChipKind.Rarity ? _l.rar[c.Value].dot : null, text = c.Text;
            double w = c.W, h = c.H, pad = dot != null ? 34 : 20, fit = PageText.Width(text, ChipStyle);
            double size = Math.Min(ChipStyle.Size, h * 0.5);
            size = Math.Max(6, Math.Min(size, ChipStyle.Size * (w - pad) / Math.Max(1, fit)));
            var ts = new TextStyle { Font = ChipStyle.Font, Size = (float)size, LetterSpacing = ChipStyle.LetterSpacing, Color = Ink };
            var p = _g.Svg(PageDraw.Keyed + "cf" + (on ? "1|" : "0|") + text, 0, 0, w, h + 3, (sv, ox, oy) =>
            {
                float W = (float)w, H = (float)h;
                sv.Box(ox, oy, W, H, new BoxStyle
                {
                    Gradient = on ? new[] { "#fff3a8", "#ffd34d", "#f6a723" } : new[] { "#fffdf6", "#fff1dc" },
                    Radius = H / 2, BorderWidth = 2, BorderColor = on ? Ink : "#9a6a3e",
                    Shadows = new[] { new Shadow(on ? Ink : "#9a6a3e", 0, 3, 0) },
                });
                sv.Raw($"<path d=\"M{UiSvg.F(ox + H / 2)} {UiSvg.F(oy + 5)}h{UiSvg.F(W - H)}\" stroke=\"#ffffff\" stroke-opacity=\"{(on ? "0.6" : "0.85")}\" stroke-width=\"2\" stroke-linecap=\"round\" fill=\"none\"/>");
                float tw = (float)PageText.Width(text, ts), r = (float)(size * 0.36), x = ox + (W - tw - (dot != null ? 2 * r + 6 : 0)) / 2;
                if (dot != null) { Dot(sv, x + r, oy + H / 2, r, dot); x += 2 * r + 6; }
                sv.Text(text, x, oy + (H - (float)PageText.Line(ts)) / 2, ts);
            });
            if (on) c.On = p; else c.Off = p;
            return p;
        }

        // ---- drawing -----------------------------------------------------------------------------------------------------
        /// <summary>Adds the chips to `d`, the one under a finger (`held`, its Key) shrunk.</summary>
        public void Draw(List<PageDraw> d, string held)
        {
            foreach (var c in Chips)
            {
                Put(d, Picture(c, Lit(c)), c.X, c.Y, 1);
                if (c.Key == held) _g.Shrink(d, d.Count - 1, c.X + c.W / 2, c.Y + c.H / 2);
            }
        }

        /// <summary>A picture of this file's at (x, y) pu, on whole pixels.</summary>
        public void Put(List<PageDraw> d, PageDraw p, double x, double y, double opacity)
        {
            p.M = Affine.Translate(Math.Floor(x * _g.Pu + 0.5), Math.Floor(y * _g.Pu + 0.5)) * p.M;
            p.Opacity = opacity;
            d.Add(p);
        }

        PageDraw _none; string _noneText;
        /// <summary>The row's line when no creature is of the rarity and the group both, in the row's middle.</summary>
        public void DrawNone(List<PageDraw> d, double y, double opacity)
        {
            var ts = PageText.White(15);
            string text = "No " + Names[Math.Max(0, Rarity)] + " in " + _l.groups[Math.Max(0, Group)].name + " yet";
            double w = PageText.Width(text, ts);
            if (_noneText != text)
            {
                _noneText = text;
                _none = _g.Svg(PageDraw.Keyed + "cn|" + text, 0, 0, w, PageText.Line(ts), (sv, ox, oy) => sv.Text(text, ox, oy, ts));
            }
            Put(d, _none, (_g.PgW - w) / 2, y, opacity);
        }
    }
}
