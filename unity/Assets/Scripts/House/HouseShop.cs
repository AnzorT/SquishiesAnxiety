// The Catalog (HOUSE_PORT_PLAN.md stage 7): the page's renovation catalog (openCat, rcList, rcVals, rdVals, buyR,
// placeR). One room's book (the room you're in): its categories (Walls, Floor, Ceiling, Furniture, Electronics, All;
// the yard's Fences / Ground / Canopies and Games; the Dance Club's Games; the Kitchen's Food), 4 cards a spread (2 a
// page; the page's 12, the user's ask of 2026-12-12) sorted by level and slot, paging that runs on into the next category;
// a card's BUY opens its detail, whose Buy spends coins (the app's wallet: Coins / Spend; the user, 2026-12-12: the
// purchase only there; a food's Buy a pack, again and again), and whose Place
// it / Put it up takes you to its room and puts it out (placeNew, in Renovate) or up (useRSurf). What the page works
// out with code not ported (the tag line, what it does, its secret, the short note, surface or piece) comes from
// tools/unity/house/export-catalog.mjs (shop.json). tools/unity/house-test `acts` replays the page's trace.
using System;
using System.Collections.Generic;

namespace SquishSquad.House
{
    public sealed class ShopCard
    {
        public string Id, Name, Tier, Price, Cnt, BTxt, Look;   // Look: "lock", "own", "buy" (the button's colours)
        public bool HasCnt, Locked, On, NoPrice;   // NoPrice: a yard game's toy once its game is unlocked (patches.mjs pD)
        /// <summary>The Kitchen's Food section (2026-12-08): the food's key (HouseFood; null: a catalog row), how many the
        /// player has, and, locked, which fridge opens it ("Needs the Fridge (Lv 11)").</summary>
        public string Food, Need; public int Have;
        string _act, _det, _held;
        /// <summary>The Catalog view's hit and press keys for it, made once (not every frame).</summary>
        public string ActKey => _act ??= "act:" + Id;
        public string DetKey => _det ??= "det:" + Id;
        public string HeldKey => _held ??= "card-btn|act:" + Id;
    }

    public sealed partial class HouseCreatures
    {
        public static readonly string[] RCATS = { "Walls", "Floor", "Ceiling", "Furniture", "Electronics" };
        public static readonly (string code, string name)[] RROOMS = { ("MOV", "Movie Room"), ("LIV", "Living Room"), ("KIT", "Kitchen"), ("BTH", "Bath House"), ("BED", "Bedroom"), ("YRD", "Yard"), ("CLB", "Dance Club"), ("BCH", "Beach") };
        public static readonly Dictionary<string, string> RCODE = new Dictionary<string, string> { ["living"] = "LIV", ["kitchen"] = "KIT", ["bathroom"] = "BTH", ["bedroom"] = "BED", ["backyard"] = "YRD", ["dance"] = "CLB", ["movie"] = "MOV", ["beach"] = "BCH" };
        public static string CATL(string rm, string c) => rm == "YRD" ? (c == "Ceiling" ? "Canopies" : c == "Walls" ? "Fences" : c == "Floor" ? "Ground" : c) : c;
        /// <summary>Cards a spread, 2 a page (the page's 12; the user, 2026-12-12: "we are showing too many items in 1 page
        /// in the catalog, please reduce it so that we can also see each item bigger").</summary>
        public const int PerSpread = 4;

        // the page's catalog state: shop, cRm, cCt, cPg, det, detCol
        public bool Shop;
        public string CRm, CCt = "", Det;   // (cRm null until the Catalog first opens: the living room's)
        string Rm => CRm ?? "LIV";
        public int CPg, DetCol;
        /// <summary>The app's wallet: coins now, and spending (false: not enough). FreeShop: the page's freeShop prop.</summary>
        public Func<double> Coins = () => 0;
        public Func<double, bool> Spend = n => false;
        public bool FreeShop;
        /// <summary>Takes the squad to a room (the screen's enterRoom: drawn, saved).</summary>
        public Action<string> GoRoom;

        int Lvl => S.Level;
        JObj ShopRow(string id) => S.D.Shop.Obj("rows")?.Arr(id) is List<object> a ? new JObj { ["tag"] = a[0], ["what"] = a[1], ["sec"] = a[2], ["note"] = a[3], ["surf"] = a[4], ["reg"] = a[5] } : null;
        bool IsSurf(JObj r) => HouseJson.Truthy(ShopRow(r.Str("id"))?["surf"]);

        /// <summary>openCat: the Catalog on the room you're in (lv: at the page with that level's first piece).</summary>
        public void OpenCat(int lv = 0)
        {
            string rm = RCODE.TryGetValue(S.Cur, out var c) ? c : "LIV"; int pg = 0; string ct = "";
            if (lv > 0)
            {
                var hit = RcList(rm, "All").Find(r => r.Num("lv") == lv);
                if (hit != null) { ct = HouseSave.CatOfRow(hit); int i = RcList(rm, ct).IndexOf(hit); if (i >= 0) pg = i / PerSpread; }
            }
            Shop = true; Det = null; CRm = rm; CCt = ct; CPg = pg; Bump();
        }
        public void CloseShop() { Shop = false; Det = null; Bump(); }

        // (2026-12-08: a yard toy whose games config/hiddenGames all hides isn't in the catalog: HouseGames)
        // (2026-12-11: the Dance Club's game machines likewise: config/hiddenGames dance)
        List<JObj> RoomRows(string rm) =>
            rm == "YRD" && HouseGames.AnyHidden("backyard") ? S.D.Rows.FindAll(r => r.Str("room") == rm && !HouseYard.ToyHidden(r)) :
            rm == "CLB" && HouseGames.AnyHidden("dance") ? S.D.Rows.FindAll(r => r.Str("room") == rm && !HouseGames.ClubRowHidden(r.Str("id"))) :
            S.D.Rows.FindAll(r => r.Str("room") == rm);

        public List<JObj> RcList(string rm, string ct)
        {
            var RA = RoomRows(rm); var l = ct == "All" ? new List<JObj>(RA) : RA.FindAll(r => HouseSave.CatOfRow(r) == ct);
            StableSort(l, (a, b) => { int d = a.Num("lv").CompareTo(b.Num("lv")); return d != 0 ? d : a.Num("slot").CompareTo(b.Num("slot")); });
            return l;
        }

        // (2026-12-08) the Kitchen's Food section: HouseFood's foods, not catalog rows, so not in All, Renovate or storage
        // (hidden with its game: config/hiddenGames kitchen feed, as the yard's Games with its games)
        // (2026-12-11, the user: the Dance Club's pinball, dance arcade and hockey table in their own Games section, after
        // Electronics: catalog.json catO; gone with all three hidden, as the yard's)
        string[] CatsOf(string rm)
        {
            var l = new List<string>(); foreach (var c in RCATS) if (!(rm == "YRD" && c == "Electronics")) l.Add(c);
            if ((rm == "YRD" && !HouseGames.AllHidden("backyard")) || (rm == "CLB" && !HouseGames.ClubMachinesHidden())) l.Add("Games");
            if (HasFood(rm)) l.Add(FoodCat); return l.ToArray();
        }
        public const string FoodCat = "Food", FoodPre = "food:";
        static readonly string[] FoodList = new List<string>(HouseFood.All()).ToArray();
        static bool HasFood(string rm) => rm == "KIT" && !HouseGames.Hidden("kitchen", "feed");
        /// <summary>A card id that's a food's ("food:apple"), and its food.</summary>
        public static bool IsFood(string id) => id != null && id.StartsWith(FoodPre, StringComparison.Ordinal);
        public static string FoodOf(string id) => IsFood(id) ? id.Substring(FoodPre.Length) : null;
        // a category with anything in it (the Food section: its foods)
        bool CatAny(string rm, List<JObj> RA, string c) => c == FoodCat ? HasFood(rm) : RA.Exists(r => HouseSave.CatOfRow(r) == c);
        int CatCount(string rm, string c) => c == FoodCat ? (HasFood(rm) ? FoodList.Length : 0) : RcList(rm, c).Count;

        /// <summary>The category shown (cCt if it has rows, else the first that does, else All).</summary>
        public string CurCat()
        {
            var RA = RoomRows(Rm); var CS = CatsOf(Rm);
            if (CCt == "All" || (Array.IndexOf(CS, CCt) >= 0 && CatAny(Rm, RA, CCt))) return CCt;
            foreach (var c in CS) if (CatAny(Rm, RA, c)) return c;
            return "All";
        }

        static int Pages(int n) => Math.Max(1, (n + PerSpread - 1) / PerSpread);
        static List<JObj> Spread(List<JObj> list, int pi) => list.GetRange(Math.Min(list.Count, pi * PerSpread), Math.Min(PerSpread, Math.Max(0, list.Count - pi * PerSpread)));
        /// <summary>The Food section's spread pi: its foods' cards.</summary>
        List<ShopCard> FoodCards(int pi)
        {
            int at = pi * PerSpread, cnt = Math.Min(PerSpread, Math.Max(0, FoodList.Length - at));
            var l = new List<ShopCard>(cnt); for (int i = 0; i < cnt; i++) l.Add(FoodCard(FoodList[at + i])); return l;
        }

        /// <summary>rcVals' numbers: the spread's cards (left 2, right 2), page i of n, the category buttons and the tier line.</summary>
        public (List<ShopCard> cards, int pi, int np, List<(string id, string label, bool on, bool any)> cats, string tierTxt, bool open, string prevC, string nextC) Rc()
        {
            string rm = Rm, ct = CurCat(); var RA = RoomRows(rm); var CS = CatsOf(rm);
            bool food = ct == FoodCat; var list = food ? null : RcList(rm, ct);
            int np = Pages(food ? FoodList.Length : list.Count), pi = Math.Max(0, Math.Min(np - 1, CPg));
            List<ShopCard> cards; string tierTxt = "";
            if (food)
            {
                cards = FoodCards(pi);
                tierTxt = "Packs of " + HouseFood.Pack + " \u00b7 a bigger fridge opens more food";
            }
            else
            {
                var pg = Spread(list, pi);
                cards = pg.ConvertAll(Card);
                if (pg.Count > 0) { double a = pg[0].Num("lv"), b = pg[pg.Count - 1].Num("lv"); tierTxt = a == b ? "Level " + HouseJson.JsString(a) : "Levels " + HouseJson.JsString(a) + "\u2013" + HouseJson.JsString(b); }
            }
            var cats = new List<(string, string, bool, bool)>();
            foreach (var c in CS) cats.Add((c, CATL(rm, c), c == ct, CatAny(rm, RA, c)));
            cats.Add(("All", "All", ct == "All", RA.Count > 0));
            var ORD = new List<string>(); foreach (var c in CS) if (CatAny(rm, RA, c)) ORD.Add(c); if (RA.Count > 0) ORD.Add("All");
            int oi = ORD.IndexOf(ct); string prevC = oi > 0 ? ORD[oi - 1] : null, nextC = oi >= 0 && oi < ORD.Count - 1 ? ORD[oi + 1] : null;
            return (cards, pi, np, cats, tierTxt, S.IsOpen(S.D.RMap(rm)), prevC, nextC);
        }

        // ---- the Food section's cards, detail and BUY (consumables: bought again and again, a pack each time; never owned,
        // placed or stored) ----
        // (the biggest fridge owned and each tier's fridge row, found again only after a change (Bump: a buy, an edit): each
        // is a walk over the catalog's rows, and the detail asks every frame)
        int _ftBumps = -1, _ft; JObj _ftH; readonly JObj[] _frs = new JObj[HouseFood.ByTier.Length + 1];
        int FridgeTierNow()
        {
            if (_ftBumps != Bumps || !ReferenceEquals(_ftH, S.H)) { _ftBumps = Bumps; _ftH = S.H; _ft = HouseFood.FridgeTier(S); Array.Clear(_frs, 0, _frs.Length); }
            return _ft;
        }
        bool FoodOpen(string food) { int t = HouseFood.TierOf(food); return t > 0 && t <= FridgeTierNow(); }
        JObj FoodFridge(string food) { int t = HouseFood.TierOf(food); FridgeTierNow(); return t > 0 && t < _frs.Length ? _frs[t] ??= HouseFood.FridgeFor(S, t) : null; }
        string FridgeTxt(JObj fr) => fr == null ? "a bigger fridge" : "the " + S.D.ShortName(fr) + " (Lv " + HouseJson.JsString(fr["lv"]) + ")";
        ShopCard FoodCard(string food)
        {
            bool open = FoodOpen(food); int have = HouseFood.Count(S, food);
            return new ShopCard { Id = FoodPre + food, Food = food, Name = HouseFood.NameOf(food), Tier = "Pack of " + HouseFood.Pack, Price = HouseJson.JsString((double)HouseFood.Cost(food)),
                Have = have, HasCnt = true, Cnt = "x" + have, Locked = !open, Look = open ? "buy" : "lock", BTxt = open ? "BUY" : "LOCKED", Need = open ? null : "Needs " + FridgeTxt(FoodFridge(food)) };
        }
        // (Rd runs every frame while the detail is up: a food's is made again only when something it shows changed)
        ShopDet _fd; string _fdFood; int _fdBumps, _fdVer; bool _fdCan; JObj _fdH;
        ShopDet FoodDet(string food)
        {
            int cost = HouseFood.Cost(food); bool can = FreeShop || Coins() >= cost;
            if (_fd != null && _fdFood == food && _fdBumps == Bumps && _fdVer == HouseFood.Version && _fdCan == can && ReferenceEquals(_fdH, S.H)) return _fd;
            _fdFood = food; _fdBumps = Bumps; _fdVer = HouseFood.Version; _fdCan = can; _fdH = S.H;
            return _fd = FoodDetNew(food, cost, can);
        }
        ShopDet FoodDetNew(string food, int cost, bool can)
        {
            bool open = FoodOpen(food); int have = HouseFood.Count(S, food); var fr = FoodFridge(food);
            string where = fr == null ? "" : ", in " + CATL("KIT", HouseSave.CatOfRow(fr));
            return new ShopDet { Id = FoodPre + food, Name = HouseFood.NameOf(food), LvTxt = "Pack of " + HouseFood.Pack, LvLock = !open, Room = "Kitchen \u00b7 Food",
                Desc = "A pack of " + HouseFood.Pack + " for the squad's meals: every meal in Feed Squad (the kitchen's game) uses one." + (open ? "" : " Opens with " + FridgeTxt(fr) + where + "."),
                Own = "You have " + have, Locked = !open, LockTxt = fr == null ? "Needs a bigger fridge" : "Needs the " + S.D.ShortName(fr), CanBuy = open, Price = HouseJson.JsString((double)cost),
                CanAfford = can, HasPlace = false, PlaceTxt = "", What = "", Sec = "" };
        }
        /// <summary>A food's pack bought (the card's BUY, the detail's Buy): the coins as BuyR spends them, then Pack more.</summary>
        public bool BuyFood(string food)
        {
            if (HouseFood.TierOf(food) == 0) return false;
            if (!FoodOpen(food)) { Toast("Buy " + FridgeTxt(FoodFridge(food)) + " to unlock this"); return false; }
            double cost = HouseFood.Cost(food);
            if (!FreeShop && cost > 0) { bool ok = false; try { ok = Spend(cost); } catch (Exception) { } if (!ok) { Toast("Not enough coins"); return false; } }
            HouseFood.Add(S, food, HouseFood.Pack);
            Sound("sfx/purchase");
            SaveNow(); CoinsChanged?.Invoke(); Bump();
            Toast("+" + HouseFood.Pack + " " + HouseFood.NameOf(food));
            return true;
        }

        ShopCard Card(JObj r)
        {
            var H = S.H; string id = r.Str("id"); bool surf = IsSurf(r), lk = r.Num("lv") > Lvl;
            double own = surf ? (HouseJson.Truthy(H.Obj("rOwn")?[id]) ? 1 : 0) : H.Obj("owned")?.Num("R:" + id) ?? 0;
            // (patches.mjs, 2026-11-18: a yard game's toy shows as owned once its game is unlocked, UNLOCKED, no price, no x1)
            // (2026-12-13: a game's style, e.g. one of the slides, is bought on its own: owned once it's bought, whatever else is)
            var YGo = Yard(r); bool ygOwn = YGo != null && (HouseYard.IsStyle(id) ? own > 0 : YGo.Open);
            bool on = surf && own > 0 && RnIsOn(r); string st = lk ? "lock" : (surf && own > 0) || ygOwn ? "own" : "buy";
            return new ShopCard { Id = id, Name = S.D.ShortName(r), Tier = "Lv " + HouseJson.JsString(r["lv"]), Price = HouseJson.JsString(r["cost"]), HasCnt = !surf && own > 0 && YGo == null, NoPrice = ygOwn, Cnt = "x" + HouseJson.JsString(own), Locked = lk, On = on, Look = st,
                BTxt = lk ? "LV " + HouseJson.JsString(r["lv"]) : st == "own" ? (YGo != null ? "UNLOCKED" : on ? "IN USE" : "OWNED") : "BUY" };
        }

        /// <summary>A card's button: locked says so; BUY, OWNED, IN USE open its detail. (The page's BUY bought it first and
        /// then opened the detail; the user, 2026-12-12: "the buy action only happens when you press buy in the popup and
        /// not when you press buy that opens the popup": the detail's Buy buys, closing it buys nothing.)</summary>
        public void CardAct(string id)
        {
            // (a food: its detail too, whose Buy buys a pack and stays up, so another can be bought; develop's BUY bought a
            // pack at once, the user's ask of 2026-12-12 holds for every card. Locked: which fridge opens it, as BuyFood says)
            if (IsFood(id)) { var f = FoodOf(id); if (HouseFood.TierOf(f) == 0) return; if (!FoodOpen(f)) { Toast("Buy " + FridgeTxt(FoodFridge(f)) + " to unlock this"); return; } OpenDet(id); return; }
            var r = S.D.Row(id); if (r == null) return; var c = Card(r);
            if (c.Locked) { Toast("Reach level " + HouseJson.JsString(r["lv"]) + " to buy this"); return; }
            OpenDet(id);
        }
        /// <summary>The yard game a catalog row's toy opens (SquishApp.yardGameOf), or null.</summary>
        HouseYard.Game Yard(JObj r) => HouseYard.Of("R:" + r.Str("id"), r, S.H.Obj("owned"), S.D);
        /// <summary>A yard game was just bought (SquishApp.yardNew: the YARD GAMES button's NEW badge).</summary>
        public Action<string> YardNew;
        /// <summary>The first bed bought: Shh! Sleepover opens (HouseBedroom), the bedroom's button shows NEW.</summary>
        public Action BedroomNew;
        /// <summary>A Dance Club game was just opened (HouseClub): its card and the CLUB GAMES button show NEW.</summary>
        public Action<string> ClubNew;

        public void OpenDet(string id) { Det = id; DetCol = 0; Bump(); }
        public void CloseDet() { Det = null; Bump(); }
        public void SetCat(string c) { var RA = RoomRows(Rm); if (c == "All" ? RA.Count > 0 : CatAny(Rm, RA, c)) { CCt = c; CPg = 0; Det = null; Bump(); } }
        public void PrevPage() { var v = Rc(); if (v.pi > 0) { CPg = v.pi - 1; Det = null; Bump(); } else if (v.prevC != null) { CCt = v.prevC; CPg = Pages(CatCount(Rm, v.prevC)) - 1; Det = null; Bump(); } }
        public void NextPage() { var v = Rc(); if (v.pi < v.np - 1) { CPg = v.pi + 1; Det = null; Bump(); } else if (v.nextC != null) { CCt = v.nextC; CPg = 0; Det = null; Bump(); } }
        /// <summary>The cards of the spread a page turn would show (dir 1: NextPage's, -1: PrevPage's), or null at either
        /// end: the Catalog draws them ahead, so the page turns with its cards already drawn.</summary>
        public List<ShopCard> TurnCards(int dir)
        {
            var v = Rc(); string ct = CurCat(); int pg;
            if (dir > 0) { if (v.pi < v.np - 1) pg = v.pi + 1; else if (v.nextC != null) { ct = v.nextC; pg = 0; } else return null; }
            else { if (v.pi > 0) pg = v.pi - 1; else if (v.prevC != null) { ct = v.prevC; pg = Pages(CatCount(Rm, ct)) - 1; } else return null; }
            return ct == FoodCat ? FoodCards(pg) : Spread(RcList(Rm, ct), pg).ConvertAll(Card);
        }

        public sealed class ShopDet { public string Id, Name, LvTxt, Room, Desc, Own, LockTxt, Price, PlaceTxt, What, Sec; public bool Locked, CanBuy, CanAfford, HasPlace, LvLock; }

        /// <summary>rdVals: the detail card.</summary>
        public ShopDet Rd()
        {
            if (IsFood(Det)) return HouseFood.TierOf(FoodOf(Det)) > 0 ? FoodDet(FoodOf(Det)) : null;
            var r = Det != null ? S.D.Row(Det) : null; if (r == null) return null; var H = S.H; string id = r.Str("id");
            bool surf = IsSurf(r), lk = r.Num("lv") > Lvl; string hr = S.D.RMap(r.Str("room"));
            double own = surf ? (HouseJson.Truthy(H.Obj("rOwn")?[id]) ? 1 : 0) : H.Obj("owned")?.Num("R:" + id) ?? 0;
            bool can = FreeShop || Coins() >= r.Num("cost"), on = surf && own > 0 && RnIsOn(r); var T = ShopRow(id);
            // (patches.mjs: a yard game's toy: what buying it does, Unlocked! once bought, no second copy, no Place it, no tag line)
            var YGd = Yard(r); if (YGd != null) T = null;
            string clubOwn = HouseClub.OwnLine(r, own);   // (2026-12-11: a Dance Club game's piece says what it opens)
            // (2026-12-13: a game's style: what buying it adds to the game (the style's own game: the hoop's is Hoop Shot), owned once it is bought)
            bool sty = YGd != null && HouseYard.IsStyle(id), ygOwn = YGd != null && (sty ? own > 0 : YGd.Open);
            string styG = sty ? HouseYard.Names[YGd.Id] : null;
            string rl = HouseFrame.RLAB.TryGetValue(hr ?? "", out var n) ? n : hr;
            return new ShopDet { Id = id, Name = S.D.ShortName(r), LvTxt = (lk ? "Unlocks at Lv " : "Lv ") + HouseJson.JsString(r["lv"]), LvLock = lk,
                Room = (r.Str("room") == "MOV" ? "Movie Room · " : "") + rl + " · " + r.Str("slotName"),
                Desc = sty ? "A yard game: buying it unlocks " + (YGd.Open ? "this style in " + styG : YGd.Name + ", with this style in " + styG + ",") + " in YARD GAMES (the button top right in the Backyard). It isn't placed in the yard." : YGd != null ? "A yard game: buying it unlocks " + YGd.Name + " in YARD GAMES (the button top right in the Backyard). It isn't placed in the yard." : T?.Str("note") ?? r.Str("note") ?? "",
                Own = YGd != null ? (ygOwn ? (sty ? "Unlocked! Pick it in " + styG + " in YARD GAMES" : "Unlocked! Play " + YGd.Name + " in YARD GAMES") : "") : clubOwn != null ? clubOwn : surf ? (own > 0 ? (on ? "Up in the " + rl : "You own this") : "") : (own > 0 ? "You own " + HouseJson.JsString(own) : ""),
                Locked = lk, LockTxt = "Unlocks at level " + HouseJson.JsString(r["lv"]), CanBuy = !lk && !(surf && own > 0) && !ygOwn, Price = HouseJson.JsString(r["cost"]), CanAfford = can,
                HasPlace = !lk && own > 0 && !on && YGd == null, PlaceTxt = surf ? "Put it up" : "Place it", What = T?.Str("what") ?? "", Sec = T?.Str("sec") ?? "" };
        }

        /// <summary>buyR: a row bought with coins (a surface once; a piece into storage).</summary>
        public bool BuyR(string id)
        {
            if (IsFood(id)) return BuyFood(FoodOf(id));   // (the detail's Buy on a food: a pack, the detail stays)
            var r = S.D.Row(id); if (r == null) return false; var H = S.H;
            if (r.Num("lv") > Lvl) { Toast("Reach level " + HouseJson.JsString(r["lv"]) + " to buy this"); return false; }
            bool surf = IsSurf(r); if (surf && HouseJson.Truthy(H.Obj("rOwn")?[id])) return true;
            // (patches.mjs: a yard game's toy is bought once; any one of its toys unlocks the game, the others aren't sold after it)
            // (2026-12-13: a game's style is bought once on its own, the game's other styles still for sale)
            var YGb = Yard(r); bool styB = YGb != null && HouseYard.IsStyle(id), gameWasOpen = YGb != null && YGb.Open;
            if (styB && (H.Obj("owned")?.Num("R:" + id) ?? 0) > 0) { Toast("You already have it: pick it in " + HouseYard.Names[YGb.Id] + " in YARD GAMES"); return false; }
            if (!styB && YGb != null && YGb.Open) { Toast(YGb.Name + (YGb.Many ? " are already unlocked: play them" : " is already unlocked: play it") + " in YARD GAMES"); return false; }
            bool bedWasOpen = HouseBedroom.IsBed(r) && HouseBedroom.SleepoverOpen(S); int bedWas = HouseBedroom.IsBed(r) ? HouseBedroom.MaxPlayers(S) : 0; int tubWas = HouseBath.IsTub(r) ? HouseBath.TubOf(S) : 0;
            bool feedWasOpen = HouseFood.IsFridge(r) && HouseFood.FeedOpen(S), bathWasOpen = HouseBath.IsTub(r) && HouseBath.Open(S);
            bool gates = HouseFood.IsFridge(r) || HouseBath.IsTub(r) || HouseBedroom.IsBed(r);
            string clubGame = HouseClub.GameOf(r); bool clubWasOpen = clubGame != null && HouseClub.Open(S, clubGame);
            if (!FreeShop && r.Num("cost") > 0) { bool ok = false; try { ok = Spend(r.Num("cost")); } catch (Exception) { } if (!ok) { Toast("Not enough coins"); return false; } }
            if (surf) H.Ensure("rOwn")[id] = 1.0;
            else { if (S.RnReg(id) == null) { Toast("That piece is not ready yet"); return false; } var o = H.Ensure("owned"); o["R:" + id] = o.Num("R:" + id) + 1; }
            if (gates) HouseNeeds.Gate(S);   // (its need opens: on the card, dropping, reminded of)
            SaveNow(); CoinsChanged?.Invoke(); Bump();
            Sound("sfx/purchase");
            Did?.Invoke("buy." + r.Str("room") + "." + (int)r.Num("tier"));
            // (2026-12-08) a game opened: "NEW GAME UNLOCKED!" over the Catalog (GameUnlocked: the screen's reveal), else
            // the toast says so
            GameUnlock opened = null;
            // (2026-12-13) a style of a game already open: the toast says where to pick it (no reveal: no game opened)
            if (YGb != null && styB && gameWasOpen) { Toast(S.D.ShortName(r) + " unlocked! Pick it in " + HouseYard.Names[YGb.Id] + " in YARD GAMES"); YardNew?.Invoke(YGb.Id); }
            else if (YGb != null) { opened = new GameUnlock { Room = "backyard", Item = S.D.ShortName(r), Games = HouseYard.ShownSibs(YGb.Id) }; foreach (var k in opened.Games) YardNew?.Invoke(k); }
            else if (HouseBedroom.IsBed(r) && !bedWasOpen && HouseBedroom.SleepoverOpen(S) && !HouseGames.Hidden("bedroom", HouseBedroom.Game)) { opened = new GameUnlock { Room = "bedroom", Item = S.D.ShortName(r), Games = { HouseBedroom.Game } }; BedroomNew?.Invoke(); }
            // (2026-12-16) the first fridge opens Feed the Squad, the first tub Bubble Scrub (a new room no longer has them)
            else if (HouseFood.IsFridge(r) && !feedWasOpen && HouseFood.FeedOpen(S) && !HouseGames.Hidden("kitchen", HouseFood.Game)) opened = new GameUnlock { Room = "kitchen", Item = S.D.ShortName(r), Games = { HouseFood.Game } };
            else if (HouseBath.IsTub(r) && !bathWasOpen && HouseBath.Open(S)) opened = new GameUnlock { Room = "bathroom", Item = S.D.ShortName(r), Games = { HouseBath.Game } };
            // (2026-12-11) the Dance Club's: the first DJ decks open Drop the Beat, the arcade Dance Machine, the table Air Hockey
            else if (clubGame != null && !clubWasOpen && HouseClub.Open(S, clubGame) && !HouseGames.Hidden(HouseClub.Room, clubGame)) { opened = new GameUnlock { Room = HouseClub.Room, Item = S.D.ShortName(r), Games = { clubGame } }; ClubNew?.Invoke(clubGame); }
            if (opened != null) { if (GameUnlocked != null) GameUnlocked(opened); else Toast(HouseUnlocks.ToastOf(opened)); }
            // (2026-12-13) a bigger bed: Shh! Sleepover fits one more
            else if (bedWas > 0 && HouseBedroom.MaxPlayers(S) > bedWas && !HouseGames.Hidden("bedroom", HouseBedroom.Game)) Toast(S.D.ShortName(r) + " is yours! " + HouseBedroom.GameName + " now fits " + HouseBedroom.MaxPlayers(S) + " in BEDROOM GAMES");
            else if (tubWas > 0 && HouseBath.TubOf(S) > tubWas) Toast(S.D.ShortName(r) + " is yours! Bubble Scrub now fits " + HouseBath.TubOf(S) + " in the tub");
            else Toast(S.D.ShortName(r) + " is yours!");
            return true;
        }
        /// <summary>A bought item opened games (the first bed, a yard game's toy, a Dance Club game's piece): the screen shows "NEW GAME UNLOCKED!"
        /// (null: a toast says it).</summary>
        public Action<GameUnlock> GameUnlocked;
        /// <summary>The coins changed (the header's pill).</summary>
        public Action CoinsChanged;

        /// <summary>placeR: to its room (if it isn't this one), then out of storage in Renovate, or up on the walls.</summary>
        public void PlaceR(string id)
        {
            if (IsFood(id)) return;   // (a food isn't placed: it waits in the fridge for Feed Squad)
            var r = S.D.Row(id); if (r == null) return; string hr = S.D.RMap(r.Str("room"));
            if (!S.IsOpen(hr)) { Toast("The " + (HouseFrame.RLAB.TryGetValue(hr ?? "", out var n) ? n : hr) + " is still boarded up"); return; }
            bool surf = IsSurf(r); int col = DetCol;
            if (hr != S.Cur) GoRoom?.Invoke(hr);
            if (surf) { Shop = false; Det = null; UseRSurf(id); }
            // (2026-12-16) a first fridge, tub or bed goes to the room's own spot for it (the starters' place), the Catalog
            // closed: the tutorial's fridge; anything else is put down to be moved (Edit)
            else if (hr == S.Cur && Array.IndexOf(HouseSave.Bought, r.Str("slotName")) >= 0 && S.PlaceStart(hr, id)) { Shop = false; Det = null; SaveNow(); Bump(); }
            else PlaceNew("R:" + id, col);
        }
    }
}
