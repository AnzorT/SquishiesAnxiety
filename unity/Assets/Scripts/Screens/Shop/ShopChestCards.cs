// The Chests tab's cards for Snack Shack, Fruit Patch and Pet Shop (2027-01-02, the user picked them from mockups: "i wanna change
// the chests card appearance, like we did for the gems cards"): a scene a chest in the gem packs' gold frame, the rarer the chest
// the fancier its place; and the window of who's inside ("i want there to be an icon that shows that characters this chest
// contains", at the card's top right; "later we will have many players", so it's an icon and not the faces themselves).
//   As the gem packs (ShopPacks.cs): a card is one picture (Resources/Shop/deals/card-*, tools/shop-cards/bake.cjs, its rarity's tag
//   on it) with what can change over it, each drawn once and kept: its name, OPEN and the price. The icon is a picture too.
//   Places are the scene's own 150 x 192 (the card's 160 x 202 less its 5 of frame).
//   The other groups' cards are ShopView.ChestCard's, as before.
// The window (the sheet "who"): a tap on the icon or on the card's picture. Everybody in the chest, a card each (the still, its name,
// how many of its copies are found), six a row from five up, scrolled by a drag or the wheel past two rows; what the first smash
// can turn it into and what one you have already pays. Every part is drawn once; it opens, scrolls and closes by moving.
using System;
using System.Collections.Generic;
using System.Linq;
using SquishSquad.Games.Squishdoku;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;
using static SquishSquad.Screens.ShopArt;

namespace SquishSquad.Screens
{
    public sealed partial class ShopView
    {
        const float CHEST_W = 160, CHEST_GAP = 12;
        // a group's chests, Common first: the name on the card (short enough for it) and its ink
        static readonly Dictionary<string, (string name, string ink)[]> CHEST_SCENES = new Dictionary<string, (string, string)[]>
        {
            ["snack"] = new[] { ("Paper Snack Bag", "#7a2a0a"), ("Takeout Snack Box", "#7a0a24"), ("Snack Crate", "#3a0a78"), ("Heavy-Duty Vault", "#7a1404") },
            ["fruit"] = new[] { ("Berry Punnet", "#0e5a2a"), ("Orchard Crate", "#0e5a2a"), ("Picnic Hamper", "#5a0a6a"), ("Golden Harvest", "#7a3a00") },
            ["pet"] = new[] { ("Pet Carrier", "#8a1458"), ("Doghouse Chest", "#0a4a8a"), ("Velvet Trunk", "#3a0a78"), ("Golden Pet Palace", "#0a2a88") },
        };
        const string WhoIcon = DealsDir + "who";
        static IEnumerable<string> ChestScenePics => CHEST_SCENES.Keys.SelectMany(g => SOLD.Select(z => DealsDir + "card-" + g + "-" + z)).Concat(new[] { WhoIcon });

        /// <summary>What a chest's card shows, made again as the roster, the day or the birthday's half price changes.</summary>
        sealed class ChestOf { public string Path, Name, Ink, Price, Was, PriceKey, PicId, TitleId, IconId, ArtId, WhoId, BtnId, Tw1, Tw2; public bool Gems; public float NameSize; }
        readonly Dictionary<string, List<ChestOf>> _chests = new Dictionary<string, List<ChestOf>>();
        bool _chestSale;

        List<ChestOf> ChestsOf(string gk)
        {
            bool sale = Sale;
            if (_dirty || sale != _chestSale) { _chests.Clear(); _chestSale = sale; }
            if (_chests.TryGetValue(gk, out var l)) return l;
            l = new List<ChestOf>();
            for (int ti = 0; ti < SOLD.Length; ti++)
            {
                string size = SOLD[ti], id = "ch-" + gk + "-" + size;
                var info = ShopData.Chest(gk, size, _profile, _artIds);
                if (info.Pool.Count == 0) continue;   // (each chest holds only its own rarity: none of it out yet, no chest)
                var (name, ink) = CHEST_SCENES[gk][ti];
                string price = Prof.Fmt(Costs(info.T.Price)), was = sale ? Prof.Fmt(info.T.Price) : null;
                l.Add(new ChestOf
                {
                    Path = DealsDir + "card-" + gk + "-" + size, Name = name, Ink = ink, Price = price, Was = was, PriceKey = price + "|" + was, Gems = info.T.Cur == "gems",
                    NameSize = name.Length > 16 ? 14 : name.Length > 14 ? 15 : 17,
                    PicId = id, TitleId = id + "-title", IconId = id + "-who", Tw1 = id + "-tw1", Tw2 = id + "-tw2",
                    ArtId = "art:" + gk + ":" + size, WhoId = "who:" + gk + ":" + size, BtnId = "buy:" + gk + ":" + size,
                });
            }
            return _chests[gk] = l;
        }

        void ChestScenes(List<ScreenPiece> list, string gk, float ox)
        {
            var l = ChestsOf(gk);
            float x = (SW - (CHEST_W * l.Count + CHEST_GAP * Math.Max(0, l.Count - 1))) / 2 + ox;
            for (int i = 0; i < l.Count; i++, x += CHEST_W + CHEST_GAP) ChestScene(list, l[i], i, x, CARDS_Y + 1);
        }

        void ChestScene(List<ScreenPiece> list, ChestOf v, int i, float x, float y)
        {
            float sx = x + PACK_IN, sy = y + PACK_IN;
            list.Add(Pic(v.PicId, v.Path, 170, 228, Affine.Translate(x - 5, y - 12)));
            list.Add(_kept.Piece(v.TitleId, v.Name, () =>
            {
                var s = new UiSvg(150, 27);
                Big(s, v.Name, 75, 20.5f, v.NameSize, v.Ink, v.Ink, 5.6f);
                Big(s, v.Name, 75, 18.5f, v.NameSize, null, v.Ink, 4.8f, 0.5f, Kit.Display, TITLE_FILL, TITLE_STOPS);
                return s;
            }, sx, sy + 9, 1, null, 4));
            Twinkle(list, v.Tw1, sx + 30, sy + 56, 11, "#ffffff", 1.8, i * 0.3, 0, 0);
            Twinkle(list, v.Tw2, sx + 116, sy + 92, 10, "#fff3a0", 2.4, 0.7 + i * 0.2, 0, 0);
            DealBtn(list, v.BtnId, new Frame(sx + 9, sy + 153, 132, 33), 14, false, (b, w, h) =>
            {
                // OPEN · price (on the birthday: the usual price crossed out where OPEN is)
                var wt = T(Heavy, 13, "#8a4a06");
                float ow = v.Was != null ? W(v.Was, wt) : BigW("OPEN", 15.5f), pw = BigW(v.Price, 15.5f), px = (w - (ow + 5 + 23 + 5 + pw)) / 2;
                if (v.Was != null) Strike(b, v.Was, px, (h - LH(wt)) / 2, wt); else Big(b, "OPEN", px, 22, 15.5f, "#ffffff", GOLD_RIM, 4.2f, 0);
                Contain(b, v.Gems ? Gem(0) : Coin(0), px + ow + 5, (h - 23) / 2, 23, 23);
                Big(b, v.Price, px + ow + 33, 22, 15.5f, "#ffffff", GOLD_RIM, 4.2f, 0);
            }, v.PriceKey);
            // (the card's picture opens the window too: its icon answers the finger)
            bool held = _pressed != null && (_pressed == v.WhoId || _pressed == v.ArtId);
            list.Add(Pic(v.IconId, WhoIcon, 34, 37, Affine.Translate(x + 150 - 17, y + 9 - 17) * Shrink(held, 17, 17)));
            _hits.Add(v.ArtId, x, y - 9, CHEST_W, 166);
            _hits.Add(v.WhoId, x + 150 - 16, y + 9 - 16, 32, 32, 7);
            _hits.Add(v.BtnId, sx + 9, sy + 153, 132, 33);
        }

        // ---- the window: who's inside ------------------------------------------------------------------------------------------
        /// <summary>Decodes pictures kept as bytes off the main thread (the screen sets it to ScreenHost.DecodeAhead; null: as they show).</summary>
        public Action<IEnumerable<string>> Decode;
        /// <summary>The characters' stills (the screen lets go of them as it closes).</summary>
        public const string StillsDir = "Characters/still/";

        static readonly string[][] RAR_TILE = { new[] { "#e6c8a4", "#a8744a", "#7a4a24" }, new[] { "#8ad0ff", "#1a72e8", "#0a3a8a" }, new[] { "#e0a4ff", "#9a2ae8", "#4a0a88" }, new[] { "#ffe27a", "#f09010", "#8a4200" } };
        static readonly TextStyle WhoSub = T(Heavy, 13, "#6b4020"), WhoNote = T(Heavy, 12, "#8a5210");

        sealed class WhoTile { public string Key, TileId, PicId, Svg, Path; public float X, Y, Pw, Ph; }
        sealed class WhoOf
        {
            public string Gk, Size, Svg;
            public float Pw, Ph, Gx, Gy, Tw, Th, ViewH, GridH;
            public List<WhoTile> Tiles;
            public bool Scrolls => GridH > ViewH + 0.5f;
        }
        WhoOf _who;
        float _whoScroll, _whoScroll0;
        bool _whoDrag;
        readonly float[] _whoClip = new float[5];

        void OpenWho(string gk, string size)
        {
            _whoScroll = 0; _whoDrag = false;
            _who = MakeWho(gk, size);
            OpenSheet(new Sheet { Type = "who", Gk = gk, Size = size });
            Decode?.Invoke(_who.Tiles.Select(t => t.Path));
        }

        /// <summary>The window of one chest, every part drawn (made again when the profile changes under it).</summary>
        WhoOf MakeWho(string gk, string size)
        {
            var C = ShopData.Chest(gk, size, _profile, _artIds);
            var look = RAR_TILE[C.Ti];
            int n = C.Pool.Count;
            bool big = n <= 4;
            float tw = big ? 106 : 84, th = big ? 136 : 106, gap = big ? 12 : 7;
            int cols = big ? Math.Max(1, n) : 6, rows = (n + cols - 1) / cols;
            float gridW = cols * (tw + gap) - gap, gridH = rows * (th + gap) - gap, viewH = Math.Min(gridH, big ? th : 2 * (th + gap) + 4);
            string sub = C.Name + ": you get one of these", up = ShopData.Upgrade.ContainsKey(size) ? "Lucky first smash: " + ShopData.UpgradeOdds(size) : "Always " + ShopData.SIZE_NAME[C.Ti] + "!", dupe = "Already unlocked? You get " + C.DupeCoins.TrimStart('+') + " coins";
            var v = new WhoOf { Gk = gk, Size = size, Tw = tw, Th = th, ViewH = viewH, GridH = gridH };
            v.Pw = Math.Max(gridW + 48, Math.Max(W(sub, WhoSub), Math.Max(W(up, WhoNote), W(dupe, WhoNote))) + 48);
            v.Gx = (v.Pw - gridW) / 2; v.Gy = 52;
            v.Ph = v.Gy + viewH + 12 + 2 * LH(WhoNote) + 3 + 14;
            // the panel, its name over its edge, the lines
            var s = new UiSvg(v.Pw, v.Ph);
            Plaque(s, 0, 0, v.Pw, v.Ph, "pearl", 24, 3.5f, 2, 4);
            s.Box(v.Pw / 2 - 94, -19, 188, 38, new BoxStyle { Radius = 999, Background = "#5b3418" });
            s.Box(v.Pw / 2 - 92, -20, 184, 36, new BoxStyle { Radius = 999, Gradient = new[] { look[0], look[1] }, BorderWidth = 2.4f, BorderColor = "#ffffff" });
            Big(s, "Who's inside?", v.Pw / 2, 4.5f, 19, "#ffffff", look[2], 4.6f);
            TxtC(s, sub, v.Pw / 2, 26, WhoSub);
            float y = v.Gy + viewH + 12;
            TxtC(s, up, v.Pw / 2, y, WhoNote); y += LH(WhoNote) + 3;
            TxtC(s, dupe, v.Pw / 2, y, WhoNote);
            v.Svg = s.Markup;
            // who's in it
            v.Tiles = new List<WhoTile>();
            for (int i = 0; i < n; i++)
            {
                var c = C.Pool[i];
                float ar = SdStills.All.TryGetValue(c.Key, out var st) ? st[0] : 1.05f;   // (its still's height to its width)
                float bw = big ? 90 : 66, bh = big ? 84 : 62, pw = Math.Min(bw, bh / ar);
                v.Tiles.Add(new WhoTile
                {
                    Key = c.Key, TileId = "who-tile-" + i, PicId = "who-pic-" + c.Key, Path = StillsDir + c.Key + ".png",
                    X = i % cols * (tw + gap), Y = i / cols * (th + gap), Pw = pw, Ph = pw * ar, Svg = TileSvg(c, look, tw, th, big),
                });
            }
            return v;
        }

        string TileSvg(SquadCreature c, string[] look, float tw, float th, bool big)
        {
            bool mine = Prof.Owns(_profile, c.Id);
            string found = mine ? "In your squad" : $"{Prof.JsStr(ShopData.CopiesHad(_profile, c.Id))} / {Prof.JsStr(ShopData.NeedOf(c))} found";
            var ft = T(Black, big ? 10.5f : 9.5f, mine ? "#17803a" : look[2]);
            float ns = big ? 15 : 12.5f, nw = BigW(c.Name, ns);
            if (nw > tw - 12) ns *= (tw - 12) / nw;
            var s = new UiSvg(tw, th);
            s.Box(0, 0, tw, th, new BoxStyle { Radius = 16, Gradient = new[] { "#ffffff", look[0] }, BorderWidth = 2.4f, BorderColor = mine ? "#26a94e" : look[1] });
            float feet = WhoFeet(th, big);
            s.Raw($"<ellipse cx=\"{F(tw / 2)}\" cy=\"{F(feet - 2)}\" rx=\"{F(tw * 0.28f)}\" ry=\"{F(big ? 5 : 4)}\" fill=\"#3a1500\" opacity=\"0.18\"/>");
            Big(s, c.Name, tw / 2, feet + ns + 3, ns, "#ffffff", look[2], 3.8f);
            TxtC(s, found, tw / 2, th - LH(ft) - 5, ft);
            return s.Markup;
        }
        static float WhoFeet(float th, bool big) => th - (big ? 40 : 35);

        void WhoPieces(List<ScreenPiece> list, double up)
        {
            if (_who == null || _dirty) _who = MakeWho(_sheet.Gk, _sheet.Size);   // (a copy found, a friend unlocked)
            var v = _who;
            float px = (SW - v.Pw) / 2, py = (SH - v.Ph) / 2 + 8, op = (float)Math.Min(1, Math.Max(0, up));
            var m = Affine.Translate(px, py) * About(v.Pw, v.Ph, Affine.ScaleBy(0.92 + 0.08 * up, 0.92 + 0.08 * up));
            list.Add(Piece("who-panel", v.Svg, v.Pw, v.Ph, 0, 0, op, m, 24));
            // the cards in view, cut to the window's own box while it scrolls
            float max = Math.Max(0, v.GridH - v.ViewH);
            _whoScroll = Math.Max(0, Math.Min(max, _whoScroll));
            float[] clip = null;
            if (v.Scrolls) { clip = _whoClip; clip[0] = px * K; clip[1] = (py + v.Gy - 3) * K; clip[2] = v.Pw * K; clip[3] = (v.ViewH + 3) * K; clip[4] = 0; }
            bool big = v.Tiles.Count <= 4;
            float feet = WhoFeet(v.Th, big);
            for (int i = 0; i < v.Tiles.Count; i++)
            {
                var t = v.Tiles[i];
                float ty = t.Y - _whoScroll;
                if (v.Scrolls && (ty + v.Th < -4 || ty > v.ViewH + 4)) continue;
                var at = m * Affine.Translate(v.Gx + t.X, v.Gy + ty);
                var tile = Piece(t.TileId, t.Svg, v.Tw, v.Th, 0, 0, op, at, 4); tile.Clip = clip; list.Add(tile);
                var pic = Pic(t.PicId, t.Path, t.Pw, t.Ph, at * Affine.Translate((v.Tw - t.Pw) / 2, feet - t.Ph), op); pic.Clip = clip; list.Add(pic);
            }
            if (v.Scrolls)
            {
                float bh = v.ViewH * v.ViewH / v.GridH;
                list.Add(_kept.Piece("who-bar", bh.ToString("0"), () => new UiSvg(5, bh).Box(0, 0, 5, bh, new BoxStyle { Radius = 2.5f, Background = "#b0702a" }), 0, 0, op, m * Affine.Translate(v.Pw - 14, v.Gy + (v.ViewH - bh) * _whoScroll / max), 1));
            }
            list.Add(Piece("orb-close", ShopXml("orb-close36"), 36, 36, 0, 0, op, m * Affine.Translate(v.Pw - 36 + 12, -14) * Shrink(_pressed == "sheet-close", 18, 18)));
            _hits.Add("sheet", px, py - 20, v.Pw, v.Ph + 20);
            _hits.Add("sheet-close", px + v.Pw - 36 + 12, py - 14, 36, 36, 8);
        }

        /// <summary>A finger on the window: it scrolls what doesn't fit. True: the window is up and the drag is its own.</summary>
        bool WhoDrag(float x, float y)
        {
            if (_sheet?.Type != "who" || _who == null || !_who.Scrolls) return false;
            if (!_whoDrag && Math.Abs(y - _downY) > 6) { _whoDrag = true; _whoScroll0 = _whoScroll + y - _downY; _pressed = null; }
            if (_whoDrag) _whoScroll = _whoScroll0 - (y - _downY);
            return true;
        }
    }
}
