// The Shop's Gems tab: the gem packs, a small scene each in the Deals cards' gold frame (2026-12-26, the user: "do the same
// design changes to the gems purchase part"), the gems lying in it: a stump in the wood (Handful), a pouch on the beach, a sack
// in a mine, a chest on the sea's floor (Treasure), the vault's open door, a mountain of gems with Jinni behind it.
//   As the Deals cards (ShopScenes.cs): a card is one picture (Resources/Shop/deals/pack-*, tools/shop-cards/bake.cjs) with
//   what can change over it, each drawn once and kept: its name, the amount's sign, the price, the tag, the first buy's 2X.
//   Places are the scene's own 114 x 192 (the card's 124 x 202 less its 5 of frame).
using System;
using System.Collections.Generic;
using System.Linq;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;
using static SquishSquad.Screens.ShopArt;

namespace SquishSquad.Screens
{
    public sealed partial class ShopView
    {
        const float PACK_W = 124, PACK_H = 202, PACK_GAP = 8, PACK_IN = 5;
        // each product's scene (functions/squad.js GEM_PACKS: a pack in config/offers is one of these)
        static readonly Dictionary<string, string> PACK_SCENES = new Dictionary<string, string>
        {
            ["gems_80"] = DealsDir + "pack-handful", ["gems_450"] = DealsDir + "pack-pouch", ["gems_950"] = DealsDir + "pack-bag",
            ["gems_2000"] = DealsDir + "pack-treasure", ["gems_5500"] = DealsDir + "pack-vault", ["gems_12000"] = DealsDir + "pack-mountain",
        };
        static readonly Dictionary<string, string> PACK_INK = new Dictionary<string, string>
        {
            ["gems_80"] = "#0e5a2a", ["gems_450"] = "#0a4a8a", ["gems_950"] = "#5a1a2a", ["gems_2000"] = "#0a2a78", ["gems_5500"] = "#7a3a00", ["gems_12000"] = "#2a0b78",
        };

        /// <summary>What a pack's card shows, made again as the profile or the offers change.</summary>
        sealed class PackOf
        {
            public string Path, Ink, Name, Amount, Was, Tag, Key, ProductKey, PicId, TitleId, SignId, TagId, TwoId, Tw1, Tw2, BtnId;
            public bool Double, Best;
        }
        List<PackOf> _packs;
        bool _packsDouble;

        void ReadPacks()
        {
            var first = Prof.Map(Prof.Get(_profile, "gemFirst"));
            _packs = ShopData.Packs(_offers).Select((p, i) =>
            {
                string product = Prof.Str(p["product"]), id = "pack-" + i, tag = Prof.Str(Prof.Get(p, "tag"));
                if (!PACK_SCENES.ContainsKey(product)) product = PACK_SCENES.Keys.ElementAt(Math.Min(i, PACK_SCENES.Count - 1));
                bool dbl = !Prof.Truthy(Prof.Get(first, Prof.Str(p["product"])));
                double gems = Prof.Num(p["gems"]);
                var v = new PackOf
                {
                    Path = PACK_SCENES[product], Ink = PACK_INK[product], Name = Prof.Str(Prof.Get(p, "name")) ?? "", Double = dbl,
                    Amount = Prof.Fmt(dbl ? gems * 2 : gems), Was = dbl ? Prof.Fmt(gems) : null, Tag = tag == null ? null : $"★ {tag} ★", Best = tag == "BEST VALUE",
                    ProductKey = ShopData.ProductKey(Prof.Str(p["product"])),
                    PicId = id, TitleId = id + "-title", SignId = id + "-sign", TagId = id + "-tag", TwoId = id + "-2x", Tw1 = id + "-tw1", Tw2 = id + "-tw2", BtnId = "pack:" + i,
                };
                v.Key = v.Path + "|" + v.Name + "|" + v.Amount + "|" + v.Was;
                return v;
            }).ToList();
            _packsDouble = _packs.Any(p => p.Double);
        }

        /// <summary>A pack bought (`key`: its product, `r` the server's answer, its gems granted already): to the crystal cave, the
        /// pack itself smashed there, its gems out of it (Screens/Chests, ChestSmashView.StartPack). An answer with no gems in it,
        /// or no opening to show them in: the toast alone.</summary>
        void OpenPack(string key, IDictionary<string, object> r)
        {
            double gems = Prof.Num(Prof.Get(r, "gems"));
            var p = ShopData.Packs(_offers).FirstOrDefault(x => ShopData.ProductKey(Prof.Str(x["product"])) == key);
            string product = p == null ? null : Prof.Str(p["product"]);
            if (gems <= 0) return;
            if (OnOpenChest == null || product == null || !PACK_SCENES.TryGetValue(product, out var scene)) { Collected(r); return; }
            OnOpenChest(new ChestRequest { Group = "gem" + scene.Substring((DealsDir + "pack-").Length), Size = "common", PackName = Prof.Str(Prof.Get(p, "name")), JarGems = gems, Grant = r });
        }

        void Gems(List<ScreenPiece> list)
        {
            if (_packs == null || _dirty) ReadPacks();
            float y = 146;
            if (_packsDouble)
            {
                list.Add(_kept.Piece("gem-ribbon", "", RibbonSvg, (SW - RibbonW()) / 2, 113, 1, null, 4));
                y = 158;
            }
            int n = _packs.Count;
            // (more packs than fit, from config/offers: all of them smaller)
            float rowW = n * PACK_W + (n - 1) * PACK_GAP, k = Math.Min(1, (SW - 24) / Math.Max(1, rowW)), x0 = (SW - rowW * k) / 2;
            int from = list.Count;
            for (int i = 0; i < Math.Min(_shown, n); i++) PackCard(list, _packs[i], i, x0 / k + i * (PACK_W + PACK_GAP), y / k);
            if (k < 1) for (int i = from; i < list.Count; i++) list[i].Transform = Affine.ScaleBy(k, k) * list[i].Transform;
            for (int i = 0; i < Math.Min(_shown, n); i++) _hits.Add(_packs[i].BtnId, x0 + i * (PACK_W + PACK_GAP) * k, y, PACK_W * k, PACK_H * k);   // (the whole card buys)
        }

        void PackCard(List<ScreenPiece> list, PackOf v, int i, float x, float y)
        {
            float sx = x + PACK_IN, sy = y + PACK_IN;
            list.Add(Pic(v.PicId, v.Path, 134, 220, Affine.Translate(x - 5, y - 4)));
            list.Add(_kept.Piece(v.TitleId, v.Key, () =>
            {
                var s = new UiSvg(114, 26);
                Big(s, v.Name, 57, 20, 17, v.Ink, v.Ink, 5.5f);
                Big(s, v.Name, 57, 18, 17, null, v.Ink, 4.8f, 0.5f, Kit.Display, TITLE_FILL, TITLE_STOPS);
                return s;
            }, sx, sy + 3, 1, null, 4));
            list.Add(_kept.Piece(v.SignId, v.Key, () =>
            {
                var s = new UiSvg(120, 40);
                WoodSign(s, 60, 2, v.Amount, 0, 17, v.Was);
                return s;
            }, sx - 3, sy + 126, 1, null, 4));
            Twinkle(list, v.Tw1, sx + 22, sy + 56, 11, "#ffffff", 1.8, i * 0.3, 0, 0);
            Twinkle(list, v.Tw2, sx + 92, sy + 104, 10, "#fff3a0", 2.4, 0.7 + i * 0.2, 0, 0);
            string price = v.ProductKey != null ? PriceLabel(v.ProductKey) : "";
            DealBtn(list, v.BtnId, new Frame(sx + 8, sy + 155, 98, 31), 13, false, (b, w, h) => Big(b, price, w / 2, 22, 18, "#ffffff", GREEN_RIM, 4.6f), price);
            if (v.Tag != null) PackTag(list, v.TagId, v.Tag, v.Best, x + PACK_W / 2, y - 10);
            if (v.Double) Burst(list, v.TwoId, x + PACK_W - 36, y + 25, 42, "2X", null, BURST, "#a3001f");
        }

        /// <summary>The pill over a pack's top edge (SceneTag, smaller: a pack is narrower than a deal).</summary>
        void PackTag(List<ScreenPiece> list, string id, string text, bool green, float cx, float y)
        {
            var t = T(Black, 9.5f, green ? "#ffffff" : "#7a3d00", 0.2f);
            float w = W(text, t) + 20;
            list.Add(_kept.Piece(id, text, () =>
            {
                var s = new UiSvg(w, 21);
                s.Box(0, 0, w, 21, new BoxStyle { Radius = 999, Gradient = green ? new[] { "#7be08a", "#1f9a48" } : new[] { "#ffe14d", "#ffa800" }, BorderWidth = Bw(2.2f), BorderColor = "#ffffff" });
                TxtC(s, text, w / 2, (21 - LH(t)) / 2, t);
                return s;
            }, cx - w / 2, y, 1, null, 4));
        }

        // the first buy's bonus, told over the packs
        const string RIBBON = "FIRST BUY BONUS · every pack gives double gems the first time you buy it";
        static readonly TextStyle Ribbon2 = T(Kit.Display, 15, "#e0123f"), RibbonT = T(Black, 11.5f, "#7a3a00");
        static float _ribbonW;
        static float RibbonW() => _ribbonW > 0 ? _ribbonW : _ribbonW = 14 + W("2X", Ribbon2) + 8 + W(RIBBON, RibbonT) + 14 + 4;
        static UiSvg RibbonSvg()
        {
            float w = RibbonW(), h = 26;
            var s = new UiSvg(w, h);
            s.Box(0, 0, w, h, new BoxStyle { Radius = 999, Gradient = new[] { "#fffbe0", "#ffe27a", "#ffb000" }, GradientAngle = 90, BorderWidth = 2, BorderColor = "#a04a00" });
            s.Text("2X", 16, (h - LH(Ribbon2)) / 2, Ribbon2);
            s.Text(RIBBON, 16 + W("2X", Ribbon2) + 8, (h - LH(RibbonT)) / 2, RibbonT);
            return s;
        }
    }
}
