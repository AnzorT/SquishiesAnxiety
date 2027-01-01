// The Characters page's row of cards and the buttons over it (the user, 2027-01-01: "display all the characters at first,
// above the characters will be a list of the groups / rarities all in a list row that once clicked displays the characters
// relevant to the section", "make the buttons look really cool"; they were plain chips in a block at the page's left,
// 2026-12-31). One line of buttons right over the cards: All, the rarities, the groups. One is lit at a time and the row
// holds its creatures (All: every one that's out, rarity by rarity, within one the groups' own order). Only the rarities
// and the groups with a creature out get a button. How a button looks: CharactersButtons.cs. Plain C#, as CharactersModel
// (tools/unity/pages-test draws it).
//
// Speed (OPTIMIZATION.md, "Many small drawn pieces on a page"): every button is one small SVG made and drawn once, lit and
// not (CharactersPageView keeps them by their "#" keys); a frame only places them, and the lit one's shine is one more
// small picture moved across it.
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

        /// <summary>A rarity's cards in the row: its left edge and width (pu).</summary>
        public sealed class Section
        {
            public int Rar;
            public double X, W;
            public readonly List<Card> Cards = new List<Card>();
        }

        public enum ChipKind { All, Rarity, Group }

        /// <summary>A button: its box (pu) and its two pictures (out, lit) once made.</summary>
        public sealed class Chip
        {
            public ChipKind Kind;
            public int Value;            // the rarity, or the group's index
            public string Key, Name;     // Key: what a tap says (CharactersModel.HitTest)
            public double X, Y, W, H;
            internal string Set;         // a group's key (its emblem and colours)
            internal string Count;       // "5/10": owned, of its creatures
            internal PageDraw? Off, On;
        }

        public readonly List<Chip> Chips = new List<Chip>();
        public readonly List<Section> Sections = new List<Section>();
        /// <summary>The line of buttons dragged sideways, when more groups are out than fit (Max 0: they all fit).</summary>
        public readonly DragScroll Bar = new DragScroll();
        /// <summary>The button that's lit: what the row shows.</summary>
        public Chip Lit { get; private set; }
        /// <summary>The row's content, pu (its room at both ends in it).</summary>
        public double ContentW { get; private set; }

        readonly CharactersLayout _l;
        readonly PageGeom _g;
        readonly double _clientW;
        readonly Func<string, bool> _owns;
        readonly List<Card> _all = new List<Card>();   // every creature out, in the row's order

        // the row as the app's was: the cards 63 apart, 22 between two sections, 54 at both ends (clear of the arrows)
        const double Step = 63, SectionGap = 22, End = 54;
        // the buttons (pu): one line between the rarity under the name and the cards (at 305)
        const double Side = 16, Top = 266, H = 30, Gap = 6, Text = 12.5, MinK = 0.74, MaxK = 1.12;
        static readonly string[] Names = { "Common", "Rare", "Epic", "Legendary", "Rainbow" };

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

        /// <summary>A button tapped: true if the row changed.</summary>
        public bool Tap(string key, double now)
        {
            var c = Chips.Find(q => q.Key == key);
            if (c == null) return false;
            _popAt = now;
            if (c == Lit) return false;
            Lit = c;
            if (Bar.Max > 0) Bar.TweenTo(Math.Max(0, Math.Min(Bar.Max, c.X + c.W / 2 - _g.PgW / 2)), now, 260, t => t * (2 - t));
            Lay();
            return true;
        }
        double _popAt = double.NegativeInfinity;

        /// <summary>The player's creatures changed: the counts said again.</summary>
        public void Recount()
        {
            foreach (var c in Chips) { string t = CountOf(c); if (t != c.Count) { c.Count = t; c.Off = c.On = null; } }
        }

        static bool Has(Chip b, Card c) => b.Kind == ChipKind.All || (b.Kind == ChipKind.Rarity ? c.Rar : c.Group) == b.Value;

        string CountOf(Chip b)
        {
            int have = 0, all = 0;
            foreach (var c in _all) if (Has(b, c)) { all++; if (_owns(c.Who.key)) have++; }
            return have + "/" + all;
        }

        /// <summary>The button under (x, y) pu (the gaps between two are the nearest one's), or null.</summary>
        public string HitTest(double x, double y)
        {
            if (y < Top - 4 || y >= Top + H + 6) return null;
            x += Bar.Value;
            foreach (var c in Chips) if (x >= c.X - Gap / 2 && x < c.X + c.W + Gap / 2) return c.Key;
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
                if (!Has(Lit, c)) continue;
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
            // (a short row stands in the page's middle)
            if (cur != null && ContentW < _clientW)
            {
                double dx = Math.Floor((_clientW - ContentW) / 2);
                foreach (var s in Sections) { s.X += dx; foreach (var c in s.Cards) c.X += dx; }
            }
        }

        // ---- the buttons -------------------------------------------------------------------------------------------------
        void MakeChips()
        {
            Chips.Add(Lit = new Chip { Kind = ChipKind.All, Key = "all", Name = "All" });
            for (int r = 0; r < Names.Length; r++)
                if (_all.Exists(c => c.Rar == r)) Chips.Add(new Chip { Kind = ChipKind.Rarity, Value = r, Key = "r" + r, Name = Names[r] });
            for (int gi = 0; gi < _l.groups.Length; gi++)
                if (_all.Exists(c => c.Group == gi))
                    Chips.Add(new Chip { Kind = ChipKind.Group, Value = gi, Key = "g" + gi, Name = _l.groups[gi].name, Set = Array.Find(_l.sets, q => q.name == _l.groups[gi].name)?.key });
            // the line filled edge to edge: the names as big as fit, what's left over shared out round them (a wide page's
            // names stop at MaxK; with many groups out they stop at MinK and the line is dragged: Bar)
            double room = _g.PgW - 2 * Side - (Chips.Count - 1) * Gap, names = 0, fixedW = Chips.Count * CharactersButtons.Around(H);
            foreach (var c in Chips) { c.Count = CountOf(c); names += CharactersButtons.TextW(c.Name, Text); }
            double k = Math.Max(MinK, Math.Min(MaxK, (room - fixedW) / names)), spare = Math.Max(0, room - fixedW - names * k) / Chips.Count, x = Side;
            _size = Text * k;
            foreach (var c in Chips)
            {
                c.X = x; c.Y = Top; c.H = H;
                c.W = CharactersButtons.Around(H) + CharactersButtons.TextW(c.Name, Text) * k + spare;
                x += c.W + Gap;
            }
            Bar.Max = Math.Max(0, Math.Floor(x - Gap + Side - _g.PgW));   // (floor: a rounding isn't a drag)
        }
        double _size;

        PageDraw Picture(Chip c, bool on)
        {
            var have = on ? c.On : c.Off;
            if (have.HasValue) return have.Value;
            string look = c.Kind == ChipKind.All ? "all" : c.Kind == ChipKind.Rarity ? "r" + c.Value : c.Set;
            var p = _g.Svg(PageDraw.Keyed + "cb" + (on ? "1|" : "0|") + c.Key + "|" + c.Count, 0, 0, c.W, c.H + 8, (sv, ox, oy) =>
                CharactersButtons.Draw(sv, ox, oy, (float)c.W, (float)c.H, look, c.Name, c.Count, (float)_size, on), 6);
            if (on) c.On = p; else c.Off = p;
            return p;
        }

        // ---- drawing -----------------------------------------------------------------------------------------------------
        /// <summary>Adds the buttons to `d`: the one under a finger (`held`, its Key) shrunk, the lit one popped as it's
        /// tapped, with a shine crossing it every few seconds.</summary>
        public void Draw(List<PageDraw> d, string held, double now)
        {
            Bar.Tick(now);
            foreach (var c in Chips) if (c != Lit && c.X + c.W - Bar.Value > -6 && c.X - Bar.Value < _g.PgW + 6) One(d, c, held, now);
            One(d, Lit, held, now);   // (last: its glow over its neighbours)
            double t = (now - _popAt) % ShineEvery;
            if (double.IsInfinity(_popAt) || double.IsNaN(t)) t = now % ShineEvery;
            if (t < 0 || t >= ShineMs || held == Lit.Key) return;
            if (!_shine.HasValue) _shine = _g.Svg(PageDraw.Keyed + "cbshine", 0, 0, ShineW, H, CharactersButtons.Shine, 0);
            int from = d.Count;
            double lx = Lit.X - Bar.Value;
            Put(d, _shine.Value, lx - ShineW + (Lit.W + ShineW) * (t / ShineMs), Lit.Y - CharactersButtons.Up, 1);
            _g.ClipTo(d, from, lx + 3, Lit.Y - CharactersButtons.Up + 2, Lit.W - 6, H - 4);
        }
        const double ShineEvery = 3400, ShineMs = 620, ShineW = 34;
        PageDraw? _shine;

        void One(List<PageDraw> d, Chip c, string held, double now)
        {
            double x = c.X - Bar.Value;
            Put(d, Picture(c, c == Lit), x, c.Y, 1);
            double k = (now - _popAt) / 300;
            if (c.Key == held) _g.Shrink(d, d.Count - 1, x + c.W / 2, c.Y + c.H / 2);
            else if (c == Lit && k >= 0 && k < 1)
            {
                var p = d[d.Count - 1];
                double s = 1 + 0.09 * Math.Sin(k * Math.PI) * (1 - k * 0.4);
                p.M = PageGeom.About((x + c.W / 2) * _g.Pu, (c.Y + c.H / 2) * _g.Pu, Affine.ScaleBy(s, s)) * p.M;
                d[d.Count - 1] = p;
            }
        }

        /// <summary>A picture of this file's at (x, y) pu, on whole pixels.</summary>
        public void Put(List<PageDraw> d, PageDraw p, double x, double y, double opacity)
        {
            p.M = Affine.Translate(Math.Floor(x * _g.Pu + 0.5), Math.Floor(y * _g.Pu + 0.5)) * p.M;
            p.Opacity = opacity;
            d.Add(p);
        }

    }
}
