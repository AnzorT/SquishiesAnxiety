// The Deals cards' scenes (2026-12-26, the user picked every one from mockups): No More Ads (the squad at the cinema), the
// Daily Streak (a campfire under the days' lanterns; the fire out in the rain while the streak is 0), the Starter pack (the
// house), the three Collector bundles (Snack Shack, Fruit Patch, Pet Shop) and the Mega bundle (a vault of treasure). The
// gem jar's cave: ShopJar.cs.
//   A card is one picture (Resources/Shop/deals/, made by tools/shop-cards/bake.cjs: the frame and everything in it that never
//   changes) with what can change over it, each drawn once and kept: the name, the amounts on wood signs, today's chest, the
//   tag and the one-time timer; the lanterns, the count on the fire; the button. A frame of a card draws nothing.
//   Places are the scene's own 318 x 250 (the card's 330 x 262 less its 6 of frame): At() puts them on the screen.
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
        /// <summary>The Deals cards' pictures (the screen lets go of them all as it closes).</summary>
        public const string DealsDir = "Shop/deals/";
        /// <summary>Loads pictures in the background (the screen sets it to ScreenHost.PreloadPictures; null: as they show).</summary>
        public Action<IEnumerable<string>> Preload;
        /// <summary>Whether the store sells a product now (null: don't ask). An offer added after an app's release (the Fruit
        /// Patch and Pet Shop bundles) shows only once it's in the store.</summary>
        public Func<string, bool> Sells;

        static readonly string[] SceneNames = { "noads", "streak", "streak0", "starter", "snack", "fruit", "pet", "mega" };
        /// <summary>The cards' scenes (and the gem packs', ShopPacks.cs, and the coin packs', ShopCoins.cs, and the chests', ShopChestCards.cs), loaded behind the Shop's loading screen.</summary>
        public void PreloadDeals() => Preload?.Invoke(SceneNames.Select(n => DealsDir + n).Concat(new[] { "mega-front", "jar", "jar-front", "jar-arc" }.Select(n => DealsDir + n)).Concat(PACK_SCENES.Values).Concat(COIN_SCENES.Select(c => c.pic)).Concat(ChestScenePics));

        // the scene's place in its card
        const float SX = 6, SY = 6, SCENE_W = 318, SCENE_H = 250;

        /// <summary>A picture of w x h Stage units, `m` taking its box to the Stage (Staged leaves a picture's size alone).</summary>
        ScreenPiece Pic(string id, string path, float w, float h, Affine m, float opacity = 1) =>
            new ScreenPiece { Id = id, Picture = path, W = w * K, H = h * K, Margin = 0, Opacity = opacity, Transform = m };

        void Scene(List<ScreenPiece> list, string id, string path, float x, float y) => list.Add(Pic(id, path, 356, 300, Affine.Translate(x - 13, y - 19)));

        /// <summary>A drawing in the scene's own places, its box (bx, by, w, h) there; kept while `key` stays.</summary>
        void OnScene(List<ScreenPiece> list, string id, string key, float x, float y, float bx, float by, float w, float h, Action<UiSvg> draw) =>
            list.Add(_kept.Piece(id, key, () =>
            {
                var s = new UiSvg(w, h);
                s.Open($"transform=\"translate({F(-bx)} {F(-by)})\"");
                draw(s);
                s.Close();
                return s;
            }, x + SX + bx, y + SY + by, 1, null, 4));

        static void SceneTitle(UiSvg s, string text, string ink)
        {
            Big(s, text, 15, 35.5f, 24, ink, ink, 7, 0);
            Big(s, text, 15, 33, 24, null, ink, 6, 0, Kit.Display, TITLE_FILL, TITLE_STOPS);
        }
        static readonly string[] TITLE_FILL = { "#ffffff", "#fff6cf", "#ffd65a" };
        static readonly float[] TITLE_STOPS = { 0, 0.55f, 1 };

        /// <summary>A wood sign with an amount on it, its middle at cx, its top at y, turned `rot`.</summary>
        static void WoodSign(UiSvg s, float cx, float y, string text, float rot, float size = 14, string was = null)
        {
            const string O = "#4a2208";
            // (`was`: what it was, struck through before it)
            var wt = T(Black, size * 0.66f, "#ffd79a");
            float ww = was == null ? 0 : W(was, wt) + 5, tw = was == null ? 0 : BigW(text, size);
            float w = was == null ? text.Length * size * 0.56f + 18 : ww + tw + 16, h = size + 7, x = cx - w / 2;
            var g = s.NewId("ws");
            s.Def($"<linearGradient id=\"{g}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#d9914a\"/><stop offset=\"0.5\" stop-color=\"#b06a2c\"/><stop offset=\"1\" stop-color=\"#8a4a1a\"/></linearGradient>");
            s.Open($"transform=\"rotate({F(rot)} {F(cx)} {F(y + h)})\"");
            s.Raw($"<rect x=\"{F(cx - 4)}\" y=\"{F(y + h - 3)}\" width=\"8\" height=\"15\" fill=\"#7a4218\" stroke=\"{O}\" stroke-width=\"1.6\"/>"
                + $"<path d=\"M{F(x + 3)} {F(y + 1)}L{F(x + w * 0.4f)} {F(y)}L{F(x + w - 2)} {F(y + 1.5f)}L{F(x + w)} {F(y + h * 0.45f)}L{F(x + w - 2.5f)} {F(y + h)}L{F(x + w * 0.55f)} {F(y + h - 1)}L{F(x + 2)} {F(y + h)}L{F(x)} {F(y + h * 0.5f)}Z\" fill=\"url(#{g})\" stroke=\"{O}\" stroke-width=\"2\" stroke-linejoin=\"round\"/>"
                + $"<path d=\"M{F(x + 5)} {F(y + 3)}H{F(x + w - 6)}\" stroke=\"#ffd79a\" stroke-width=\"1.5\" stroke-linecap=\"round\" opacity=\"0.8\"/>");
            if (was != null) Strike(s, was, cx - (ww + tw) / 2, y + (h - LH(wt)) / 2, wt);
            Big(s, text, cx + ww / 2, y + size + 1.2f, size, "#fff6dc", O, 3.4f);
            s.Close();
        }

        /// <summary>The pill over a card's top edge.</summary>
        void SceneTag(List<ScreenPiece> list, string id, string text, bool green, float x, float y)
        {
            var t = T(Black, 11, green ? "#ffffff" : "#7a3d00", 0.3f);
            float w = W(text, t) + 26;
            list.Add(_kept.Piece(id, text, () =>
            {
                var s = new UiSvg(w, 23);
                s.Box(0, 0, w, 23, new BoxStyle { Radius = 999, Gradient = green ? new[] { "#7be08a", "#1f9a48" } : new[] { "#ffe14d", "#ffa800" }, BorderWidth = Bw(2.4f), BorderColor = "#ffffff" });
                TxtC(s, text, w / 2, (23 - LH(t)) / 2, t);
                return s;
            }, x + (COL_W - w) / 2, y - 11, 1, null, 4));
        }

        // the buttons: wide (one word), and the ones between the signs (a price and what it was, a word and a small line)
        static Frame WideBtn(float x, float y) => new Frame(x + SX + 55, y + SY + 202, 208, 44);
        static Frame MidBtn(float x, float y) => new Frame(x + SX + 80, y + SY + 202, 158, 44);

        void TwoLineBtn(List<ScreenPiece> list, string id, string main, string sub, bool green, Frame at, string key) =>
            DealBtn(list, id, at, 17, false, (b, w, h) =>
            {
                Big(b, main, w / 2, 22.5f, 19, "#ffffff", green ? GREEN_RIM : GOLD_RIM, 5);
                Big(b, sub, w / 2, 34, 8.6f, green ? GREEN_RIM : "#8a4a00", null, 0, 0.5f, Black);
            }, key);

        // ---- No More Ads -----------------------------------------------------------------------------------------------------
        void NoAds(List<ScreenPiece> list, IDictionary<string, object> o, float x, float y)
        {
            Scene(list, "noads", DealsDir + "noads", x, y);
            Twinkle(list, "noads-tw1", x + 74, y + 34, 12, "#fff3a0", 1.8, 0, 0, 0);
            Twinkle(list, "noads-tw2", x + 248, y + 58, 10, "#ffffff", 2.4, 0.7, 0, 0);
            string price = PriceLabel("removeAds");
            TwoLineBtn(list, "noads", price, "ONE-TIME PURCHASE", false, MidBtn(x, y), price);
            string tag = Prof.Str(Prof.Get(o, "tag"));
            if (tag != null) SceneTag(list, "noads-tag", _kept.Markup("noads-tagtext", tag, () => $"★ {tag} ★"), false, x, y);
        }

        // ---- the daily streak ------------------------------------------------------------------------------------------------
        static readonly string[] DayIds = Enumerable.Range(0, 14).Select(i => "streak-day" + i).ToArray(), DayHits = Enumerable.Range(0, 14).Select(i => "day:" + i).ToArray();
        string _streakKey, _streakSub, _streakMain, _streakWait;
        double _streakWaitS = -1;
        string[] _dayKeys;

        static string RewardText(IDictionary<string, object> r) => Prof.Str(r["k"]) == "coins" ? Prof.Fmt(Prof.Num(r["n"])) : Prof.Str(r["k"]) == "gems" ? Prof.JsStr(Prof.Num(r["n"])) : ShopData.SIZE_NAME[ShopData.SizeI(ShopData.ShownSize(Prof.Str(r["t"])))];
        static string RewardLong(IDictionary<string, object> r) => Prof.Str(r["k"]) == "coins" ? $"{Prof.Fmt(Prof.Num(r["n"]))} coins" : Prof.Str(r["k"]) == "gems" ? $"{Prof.JsStr(Prof.Num(r["n"]))} gems" : $"{ShopData.SIZE_NAME[ShopData.SizeI(ShopData.ShownSize(Prof.Str(r["t"])))]} chest";

        (int cnt, int idx, bool doneToday) StreakState(List<IDictionary<string, object>> streak)
        {
            var st = Prof.Map(Prof.Get(_profile, "shopStreak"));
            string last = Prof.Str(Prof.Get(st, "last"));
            bool doneToday = last == _day;
            bool alive = doneToday || last == Prof.DayBefore(_day);
            int cnt = alive ? (int)Prof.Num(Prof.Get(st, "count")) : 0;
            int idx = doneToday ? ((cnt - 1) % streak.Count + streak.Count) % streak.Count : cnt % streak.Count;
            return (cnt, idx, doneToday);
        }

        void Streak(List<ScreenPiece> list, float x, float y)
        {
            var streak = ShopData.Streak(_offers);
            var (cnt, idx, doneToday) = StreakState(streak);
            bool cold = cnt == 0;
            int n = Math.Min(streak.Count, DayIds.Length);
            // (the words and the lanterns' keys: made again only when the day, the count or the config changes)
            if (_streakKey == null || _dirty)
            {
                var hot2 = ShopData.Lineup(_day, _hidden)[2];
                _dayKeys = new string[n];
                var all = new System.Text.StringBuilder().Append(cnt).Append(doneToday);
                for (int i = 0; i < n; i++) all.Append(_dayKeys[i] = DayLook(i, n, idx, doneToday, cold) + "|" + RewardText(streak[i]) + "|" + DayPic(streak[i], i, hot2));
                _streakKey = all.ToString();
                _streakMain = $"CLAIM DAY {idx + 1}";
                _streakSub = $"FREE · {RewardLong(streak[idx]).ToUpperInvariant()}";
            }
            Scene(list, "streak", cold ? DealsDir + "streak0" : DealsDir + "streak", x, y);
            // the count on the fire
            OnScene(list, "streak-count", _streakKey, x, y, 119, 148, 80, 40, s =>
                Big(s, cnt.ToString(), 159, cold ? 180 : 175, cnt >= 100 ? 21 : 27, "#ffffff", cold ? "#1a2a6a" : "#b02a04", 6));
            // the lanterns, a day each: today's swinging, a little bigger
            float step = 296.8f / n;
            for (int i = 0; i < n; i++)
            {
                float lx = 32 - 21.2f + step * (i + 0.5f), ly = 46 + 13 * (float)Math.Sin(Math.PI * (i + 0.5) / n);
                int look = DayLook(i, n, idx, doneToday, cold), day = i;
                var r = streak[i];
                var pc = _kept.Piece(DayIds[i], _dayKeys[i], () => Lantern(look, look == 2 ? "TODAY" : "DAY " + (day + 1), RewardText(r), DayPic(r, day, ShopData.Lineup(_day, _hidden)[2])), 0, 0, 1, null, 0);
                double sway = look == 2 ? Swing("streak-today", 900, 900) : 0.5, sc = (look == 2 ? 1.12 + 0.05 * sway : 0.95) * (_pressed == DayHits[i] ? 0.92 : 1);
                pc.Transform = Affine.Translate(x + SX + lx, y + SY + ly) * Affine.Rotate(look == 2 ? -3 + 6 * sway : 0) * Affine.ScaleBy(sc, sc) * Affine.Translate(-LANT_X, -LANT_Y);
                list.Add(pc);
                _hits.Add(DayHits[i], x + SX + lx - step / 2, y + SY + ly, step, 60);
            }
            if (!cold)
            {
                Twinkle(list, "streak-tw1", x + 140, y + 122, 10, "#fff3a0", 1.8, 0, 0, 0);
                Twinkle(list, "streak-tw2", x + 186, y + 138, 8, "#ffffff", 2.4, 0.7, 0, 0);
            }
            SceneTag(list, "streak-tag", cold ? "LIGHT THE FIRE!" : "FREE GIFT EVERY DAY", true, x, y);
            if (!doneToday) { TwoLineBtn(list, "streak-claim", _streakMain, _streakSub, true, MidBtn(x, y), _streakSub); return; }
            // claimed: the days in a row and the time to the next gift (its seconds a small piece of their own)
            OnScene(list, "streak-wait", _streakKey, x, y, 68, 199, 182, 48, s =>
            {
                s.Box(70, 201, 178, 44, new BoxStyle { Radius = 16, Background = "rgba(42,10,60,0.78)", BorderWidth = Bw(2.2f), BorderColor = "#ffd66a" });
                Big(s, $"{cnt} DAY{(cnt == 1 ? "" : "S")} IN A ROW!", 159, 221, 16, "#ffffff", "#b02a04", 4);
            });
            double sec = Math.Floor(ShopData.UntilMidnight(_now()) / 1000);
            if (sec != _streakWaitS) { _streakWaitS = sec; _streakWait = "Next gift in " + ShopData.Hms(sec * 1000); }
            OnScene(list, "streak-next", _streakWait, x, y, 72, 224, 174, 18, s => TxtC(s, _streakWait, 159, 225, NextT));
        }
        static readonly TextStyle NextT = T(Black, 11, "#ffe9a8", 0.3f);

        // 0 a day to come, 1 claimed, 2 today, 3 the last day's big one, 4 out in the cold (no streak yet)
        static int DayLook(int i, int n, int idx, bool doneToday, bool cold) => (doneToday ? i <= idx : i < idx) ? 1 : !doneToday && i == idx ? 2 : i == n - 1 ? 3 : cold ? 4 : 0;
        static string DayPic(IDictionary<string, object> r, int i, string group) =>
            Prof.Str(r["k"]) == "chest" ? Chest(group, ShopData.ShownSize(Prof.Str(r["t"])) + "-grow") : Prof.Str(r["k"]) == "gems" ? Gem(i) : Coin(i);

        const float LANT_X = 46, LANT_Y = 18;
        static readonly string[][] LANT_GLASS =
        {
            new[] { "#fff8e0", "#ffcf7a", "#c8702a" }, new[] { "#f0d0a0", "#c08a5a", "#6a3a3a" }, new[] { "#ffffff", "#ffe67a", "#f09a1a" },
            new[] { "#ffffff", "#d8b0ff", "#7a3ae0" }, new[] { "#cfdcf6", "#8a9cc8", "#3a4a80" },
        };
        /// <summary>A paper lantern (its string's end at LANT_X, LANT_Y): its light, the day, its gift, what it is.</summary>
        static UiSvg Lantern(int look, string day, string amount, string pic)
        {
            const string O = "#14041e";
            var s = new UiSvg(92, 92);
            var c = LANT_GLASS[look];
            string g = s.NewId("lg"), m = s.NewId("lm"), l = s.NewId("ll");
            if (look != 1 && look != 4)
            {
                float r = look == 2 ? 44 : look == 3 ? 34 : 24;
                s.Def($"<radialGradient id=\"{l}\"><stop offset=\"0\" stop-color=\"{(look == 3 ? "#b88aff" : "#ffc04a")}\" stop-opacity=\"{(look == 2 ? "0.95" : "0.6")}\"/><stop offset=\"0.5\" stop-color=\"{(look == 3 ? "#b88aff" : "#ffc04a")}\" stop-opacity=\"{(look == 2 ? "0.42" : "0.26")}\"/><stop offset=\"1\" stop-color=\"{(look == 3 ? "#b88aff" : "#ffc04a")}\" stop-opacity=\"0\"/></radialGradient>");
                s.Raw($"<circle cx=\"{F(LANT_X)}\" cy=\"{F(LANT_Y + 28)}\" r=\"{F(r)}\" fill=\"url(#{l})\"/>");
            }
            s.Def($"<radialGradient id=\"{g}\" cx=\"0.5\" cy=\"0.45\" r=\"0.7\"><stop offset=\"0\" stop-color=\"{c[0]}\"/><stop offset=\"0.5\" stop-color=\"{c[1]}\"/><stop offset=\"1\" stop-color=\"{c[2]}\"/></radialGradient>");
            var rim = look == 3 ? new[] { "#4a1a9a", "#b07aff", "#3a1080" } : new[] { "#4a200c", "#d08a3a", "#3a160a" };
            s.Def($"<linearGradient id=\"{m}\"><stop offset=\"0\" stop-color=\"{rim[0]}\"/><stop offset=\"0.35\" stop-color=\"{rim[1]}\"/><stop offset=\"1\" stop-color=\"{rim[2]}\"/></linearGradient>");
            s.Open($"transform=\"translate({F(LANT_X)} {F(LANT_Y)})\"");
            s.Raw($"<path d=\"M-9 9Q0 -5 9 9\" fill=\"none\" stroke=\"{O}\" stroke-width=\"2.4\"/><path d=\"M-17 16H17Q21 32 16 49H-16Q-21 32 -17 16Z\" fill=\"url(#{g})\" stroke=\"{O}\" stroke-width=\"1.7\"/>"
                + $"<path d=\"M-14 8Q0 5 14 8L19 18.5H-19Z\" fill=\"url(#{m})\" stroke=\"{O}\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-16 48.5Q0 52.5 16 48.5V53Q0 57.5 -16 53Z\" fill=\"url(#{m})\" stroke=\"{O}\" stroke-width=\"1.5\"/>"
                + "<path d=\"M-14.6 21Q-16.6 32 -13.6 44\" stroke=\"#ffffff\" stroke-width=\"2.2\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.75\"/>");
            float ph = look == 1 ? 16 : 18.5f;
            if (look == 1) s.Open("opacity=\"0.35\"");
            Contain(s, pic, -12, 28.5f - ph / 2, 24, ph);
            if (look == 1) s.Close();
            Big(s, day, 0, 16.4f, look == 2 ? 7 : 6.5f, "#ffffff", "#2a0c10", 1.8f, 0.5f, Black);
            Big(s, amount, 0, 47.6f, amount.Length > 5 ? 7.8f : 9.6f, look == 3 ? "#4a14a8" : look == 4 ? "#1a2858" : "#5a1e00", null, 0);
            if (look == 1) s.Raw("<circle cx=\"0\" cy=\"29\" r=\"7\" fill=\"#1fb85a\" stroke=\"#ffffff\" stroke-width=\"1.6\"/><path d=\"M-3.3 29l2.5 2.7 4.2-5.2\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
            s.Close();
            return s;
        }

        // ---- the bundles -----------------------------------------------------------------------------------------------------
        static readonly Dictionary<string, string> SCENE_INK = new Dictionary<string, string>
        {
            ["starter"] = "#0e4a98", ["snack"] = "#8a0a3a", ["fruit"] = "#0e5a4a", ["pet"] = "#8a1458", ["mega"] = "#5a0a78",
        };

        /// <summary>What a bundle's card shows, made once an offer (and a day: today's chest) and kept.</summary>
        sealed class SceneOf
        {
            public string Day, Scene, Path, Ink, Name, Gems, Coins, Chests, Was, Tag, Off1, Off2, Key;
            public string[] ChestPics;
            public string PicId, LootId, TitleId, TimerId, TagId, BurstId, BtnId, FrontId, Tw1, Tw2, ProductKey;
            public string[] ChestIds;
            public double TimerS = -1;
            public string TimerText, BtnKey, BtnPrice;
        }
        readonly Dictionary<string, SceneOf> _scenes = new Dictionary<string, SceneOf>();

        /// <summary>The bundle's scene; null: none made for it (an offer added in config/offers, or a Collector bundle with no
        /// `group` on a day whose HOT group has none), so it shows as a plain card (Bundle).</summary>
        SceneOf SceneFor(IDictionary<string, object> o)
        {
            string id = Prof.Str(o["id"]);
            if (_scenes.TryGetValue(id, out var v) && v?.Day == _day && !_dirty) return v.Scene == null ? null : v;
            v = _scenes[id] = new SceneOf { Day = _day };
            var chests = (Prof.List(Prof.Get(o, "chests")) ?? new List<object>()).Select(c => ShopData.ShownSize((string)c)).ToList();
            double gems = Prof.Num(Prof.Get(o, "gems")), coins = Prof.Num(Prof.Get(o, "coins"));
            var hot = ShopData.Lineup(_day, _hidden);
            string own = Prof.Str(Prof.Get(o, "group"));
            if (own != null && _hidden != null && _hidden.Contains(own)) own = null;   // (the server's fallback: functions/purchases.js offerGrant)
            // (the scenes have a heap of gems, a heap of coins and a chest)
            if (chests.Count == 0 || gems <= 0 || coins <= 0 || chests.Any(c => c != "epic" && c != "legendary")) return null;
            string scene = id == "starter" || id == "mega" ? id : own ?? hot[0];
            if (!SCENE_INK.TryGetValue(scene, out v.Ink)) return null;
            if (id != "starter" && id != "mega" && (chests.Count != 1 || chests[0] != "legendary")) return null;   // (their chest is in the picture)
            v.Scene = scene; v.Path = DealsDir + scene;
            v.Name = Prof.Str(Prof.Get(o, "name")) ?? "";
            v.Gems = Prof.Fmt(gems); v.Coins = Prof.Fmt(coins);
            string size = ShopData.SIZE_NAME[ShopData.SizeI(chests[0])];
            v.Chests = chests.Count > 1 ? $"{chests.Count}× {size}" : size + " chest";
            v.Was = Prof.Str(Prof.Get(o, "was"));
            string tag = Prof.Str(Prof.Get(o, "tag"));
            v.Tag = tag == null ? null : $"★ {tag} ★";
            var off = (Prof.Str(Prof.Get(o, "off")) ?? "").Split(' ');
            v.Off1 = off[0]; v.Off2 = off.Length > 1 ? off[1] : null;
            if (scene == id) v.ChestPics = Enumerable.Range(0, Math.Min(id == "mega" ? 2 : 1, chests.Count)).Select(i => $"{DealsDir}chest-{own ?? hot[i % hot.Count]}-{chests[i]}").ToArray();
            v.Key = string.Join("|", v.Name, v.Gems, v.Coins, v.Chests);
            v.PicId = "deal-" + id; v.LootId = v.PicId + "-loot"; v.TitleId = v.PicId + "-title"; v.TimerId = v.PicId + "-timer"; v.TagId = v.PicId + "-tag"; v.BurstId = v.PicId + "-burst";
            v.BtnId = "bundle:" + id; v.FrontId = v.PicId + "-front"; v.Tw1 = v.PicId + "-tw1"; v.Tw2 = v.PicId + "-tw2"; v.ProductKey = "offer:" + id;
            v.ChestIds = new[] { v.PicId + "-chest0", v.PicId + "-chest1" };
            return v;
        }

        // a chest's picture (120 x 108, 100 wide, standing at 60, 100), `w` wide, its foot's middle at (cx, foot)
        void SceneChest(List<ScreenPiece> list, string id, string pic, float x, float y, float cx, float foot, float w, float rot) =>
            list.Add(Pic(id, pic, 120, 108, Affine.Translate(x + SX + cx, y + SY + foot) * Affine.Rotate(rot) * Affine.ScaleBy(w / 100, w / 100) * Affine.Translate(-60, -100)));

        void SceneBundle(List<ScreenPiece> list, SceneOf v, IDictionary<string, object> o, float x, float y, double seenAt)
        {
            bool mega = v.Scene == "mega";
            Scene(list, v.PicId, v.Path, x, y);
            if (mega)
            {
                if (v.ChestPics.Length > 1) SceneChest(list, v.ChestIds[1], v.ChestPics[1], x, y, 200, 184, 80, 7);
                SceneChest(list, v.ChestIds[0], v.ChestPics[0], x, y, 150, 200, 98, -4);
                list.Add(Pic(v.FrontId, DealsDir + "mega-front", 318, 106, Affine.Translate(x + SX, y + 150)));
            }
            else if (v.ChestPics != null) SceneChest(list, v.ChestIds[0], v.ChestPics[0], x, y, 159, 186, 106, 0);
            OnScene(list, v.TitleId, v.Key, x, y, 8, 6, 250, 40, s => SceneTitle(s, v.Name, v.Ink));
            float ly = mega ? 203 : 210, lr = mega ? 5 : 4;
            OnScene(list, v.LootId, v.Key, x, y, 2, 172, 314, 76, s =>
            {
                WoodSign(s, 43, ly, v.Gems, -lr);
                WoodSign(s, 275, ly, v.Coins, lr);
                WoodSign(s, 159, 178, v.Chests, 0, 13);
            });
            Twinkle(list, v.Tw1, x + 30, y + 178, 11, "#ffffff", 1.8, 0, 0, 0);
            Twinkle(list, v.Tw2, x + 292, y + 184, 10, "#fff3a0", 2.4, 0.7, 0, 0);
            // the one-time window: its seconds, a small piece
            if (Prof.Truthy(Prof.Get(o, "once")) && Prof.Truthy(Prof.Get(o, "windowHours")))
            {
                double sec = Math.Floor(Math.Max(0, seenAt + Prof.Num(Prof.Get(o, "windowHours")) * 3600e3 - CountdownNow) / 1000);
                if (sec != v.TimerS) { v.TimerS = sec; v.TimerText = "One time only · " + ShopData.Hms(sec * 1000); }
                OnScene(list, v.TimerId, v.TimerText, x, y, 11, 41, 152, 20, s =>
                {
                    s.Box(13, 42, 148, 17, new BoxStyle { Radius = 999, Background = "#ffffff", BorderWidth = Bw(1.6f), BorderColor = v.Ink });
                    TxtC(s, v.TimerText, 87, 42 + (17 - 10 * 1.36f) / 2, T(Black, 10, v.Ink, 0, 10 * 1.36f));
                });
            }
            string price = PriceLabel(v.ProductKey);
            if (v.BtnKey == null || !ReferenceEquals(v.BtnPrice, price) && v.BtnPrice != price) { v.BtnPrice = price; v.BtnKey = v.Was + "|" + price; }
            DealBtn(list, v.BtnId, MidBtn(x, y), 17, false, (b, w, h) =>
            {
                var wt = T(Black, 12.5f, "#8a4a00");
                float pw = BigW(price, 21), rw = (v.Was != null ? W(v.Was, wt) + 10 : 0) + pw, bx = (w - rw) / 2;
                if (v.Was != null) { Strike(b, v.Was, bx, (h - 3 - LH(wt)) / 2, wt); bx += W(v.Was, wt) + 10; }
                Big(b, price, bx, 28, 21, "#ffffff", GREEN_RIM, 5, 0);
            }, v.BtnKey);
            if (v.Tag != null) SceneTag(list, v.TagId, v.Tag, false, x, y);
            if (v.Off1 != "") Burst(list, v.BurstId, x + 296 - 37, y + 20 - 37, 74, v.Off1, v.Off2, BURST, "#a3001f");
        }
        static readonly string[] BURST = { "#fff36b", "#ffb000" };
    }
}
