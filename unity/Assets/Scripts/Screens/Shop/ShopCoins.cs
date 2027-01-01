// The Shop's Coins tab: the gem → coin swaps, a scene each in the gem packs' gold frame (2026-12-27, the user: "I wanna do the
// same for coins", "they also need gold vault or something"), wider, as there are three: the pot at the rainbow's end, a barrel on
// a pirate ship's deck, the gold vault. (A page of their own since 2026-12-25, a card with a heap of coins each until now.)
//   As the gem packs (ShopPacks.cs): a card is one picture (Resources/Shop/deals/coin-*, tools/shop-cards/bake.cjs) with what can
//   change over it, each drawn once and kept: its name, the amount's sign, the price in gems, the tag. A tap anywhere on it
//   swaps; the coins come out of the thing itself, smashed in the treasury (Screens/Chests, ChestSmashView.StartPack).
//   Places are the scene's own 180 x 192 (the card's 190 x 202 less its 5 of frame).
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;
using static SquishSquad.Screens.ShopArt;

namespace SquishSquad.Screens
{
    public sealed partial class ShopView
    {
        const float COIN_W = 190, COIN_H = 202, COIN_GAP = 18;
        // each swap's scene, name, its ink and what's smashed (chest-coins.js), cheapest first (functions/squad.js SWAPS)
        static readonly (string pic, string name, string ink, string group)[] COIN_SCENES =
        {
            (DealsDir + "coin-pot", "Pot of Gold", "#0e5a2a", "coinpot"), (DealsDir + "coin-barrel", "Pirate Barrel", "#5a1a2a", "coinbarrel"), (DealsDir + "coin-vault", "Gold Vault", "#7a1a00", "coinvault"),
        };
        static readonly string[] SwapIds = { "swap:0", "swap:1", "swap:2" };
        static string SwapId(int i) => i < SwapIds.Length ? SwapIds[i] : "swap:" + i;

        /// <summary>What a swap's card shows, made once (the swaps are the game's own, Resources/Shop/shop.json).</summary>
        sealed class SwapOf { public string Path, Ink, Name, Amount, Price, Was, Tag, Key, PicId, TitleId, SignId, TagId, Tw1, Tw2, BtnId; public bool Best; }
        List<SwapOf> _swaps;
        bool _swapSale;   // (made at the birthday's half price)

        void ReadSwaps()
        {
            _swaps = new List<SwapOf>();
            _swapSale = Sale;
            var (c0, g0) = ShopData.Swaps[0];
            for (int i = 0; i < ShopData.Swaps.Count; i++)
            {
                var (coins, gems) = ShopData.Swaps[i];
                var look = COIN_SCENES[Math.Min(i, COIN_SCENES.Length - 1)];
                // how many more coins a gem buys than on the first card
                int more = (int)Math.Floor((coins / gems / (c0 / g0) - 1) * 100 + 1e-6);
                string id = "swap-" + i;
                _swaps.Add(new SwapOf
                {
                    Path = look.pic, Ink = look.ink, Name = look.name, Amount = Prof.Fmt(coins), Price = Prof.Fmt(Costs(gems)), Was = _swapSale ? Prof.Fmt(gems) : null, Tag = more > 0 ? $"★ +{more}% COINS ★" : null, Best = i == ShopData.Swaps.Count - 1,
                    Key = look.pic + "|" + coins, PicId = id, TitleId = id + "-title", SignId = id + "-sign", TagId = id + "-tag", Tw1 = id + "-tw1", Tw2 = id + "-tw2", BtnId = SwapId(i),
                });
            }
        }

        void Coins(List<ScreenPiece> list)
        {
            if (_swaps == null || _swapSale != Sale) ReadSwaps();
            PageHead(list, "coins-head", 108 + 2, null, null, "Swap gems for coins", null, HeadTimer, false);
            int n = _swaps.Count;
            float rowW = n * COIN_W + (n - 1) * COIN_GAP, k = Math.Min(1, (SW - 24) / Math.Max(1, rowW)), x0 = (SW - rowW * k) / 2, y = 160;
            int from = list.Count;
            for (int i = 0; i < Math.Min(_shown, n); i++) CoinCard(list, _swaps[i], i, x0 / k + i * (COIN_W + COIN_GAP), y / k);
            if (k < 1) for (int i = from; i < list.Count; i++) list[i].Transform = Affine.ScaleBy(k, k) * list[i].Transform;
            for (int i = 0; i < Math.Min(_shown, n); i++) _hits.Add(_swaps[i].BtnId, x0 + i * (COIN_W + COIN_GAP) * k, y, COIN_W * k, COIN_H * k);   // (the whole card swaps)
        }

        void CoinCard(List<ScreenPiece> list, SwapOf v, int i, float x, float y)
        {
            float sx = x + PACK_IN, sy = y + PACK_IN;
            list.Add(Pic(v.PicId, v.Path, 200, 220, Affine.Translate(x - 5, y - 4)));
            list.Add(_kept.Piece(v.TitleId, v.Key, () =>
            {
                var s = new UiSvg(180, 30);
                Big(s, v.Name, 90, 23.5f, 20, v.Ink, v.Ink, 6.2f);
                Big(s, v.Name, 90, 21, 20, null, v.Ink, 5.4f, 0.5f, Kit.Display, TITLE_FILL, TITLE_STOPS);
                return s;
            }, sx, sy + 3, 1, null, 4));
            list.Add(_kept.Piece(v.SignId, v.Key, () =>
            {
                var s = new UiSvg(120, 42);
                WoodSign(s, 60, 2, v.Amount, 0, 19);
                return s;
            }, sx + 30, sy + 122, 1, null, 4));
            Twinkle(list, v.Tw1, sx + 46, sy + 54, 12, "#ffffff", 1.8, i * 0.3, 0, 0);
            Twinkle(list, v.Tw2, sx + 136, sy + 92, 11, "#fff3a0", 2.4, 0.7 + i * 0.2, 0, 0);
            DealBtn(list, v.BtnId, new Frame(sx + 28, sy + 153, 124, 33), 14, false, (b, w, h) =>
            {
                var wt = T(Heavy, 13, "#8a4a06");
                float ww = v.Was != null ? W(v.Was, wt) + 8 : 0, pw = BigW(v.Price, 20), px = (w - (ww + 26 + 5 + pw)) / 2;
                if (v.Was != null) { Strike(b, v.Was, px, (h - LH(wt)) / 2, wt); px += ww; }
                Contain(b, Gem(0), px, (h - 26) / 2, 26, 26);
                Big(b, v.Price, px + 31 + pw / 2, 23.5f, 20, "#ffffff", GOLD_RIM, 4.8f);
            }, v.Price);
            if (v.Tag != null) PackTag(list, v.TagId, v.Tag, v.Best, x + COIN_W / 2, y - 11);
        }

        /// <summary>The swap, then what was swapped for to the treasury to smash (its coins granted already); with no opening to show
        /// them in, the toast alone.</summary>
        async void Swap(int i)
        {
            var w = Wallet;
            var r = await Run("swap", new Dictionary<string, object> { ["i"] = (double)i }, _ => Costs(ShopData.Swaps[i].gems) - w.gems);
            if (r == null) return;
            double coins = Prof.Num(Prof.Get(r, "coins"));
            if (coins <= 0) return;
            var grant = new Dictionary<string, object> { ["granted"] = "coins", ["coins"] = coins };
            var look = COIN_SCENES[Math.Min(i, COIN_SCENES.Length - 1)];
            if (OnOpenChest == null) { Collected(grant); return; }
            OnOpenChest(new ChestRequest { Group = look.group, Size = "common", PackName = look.name, JarGems = coins, Grant = grant });
        }
    }
}
