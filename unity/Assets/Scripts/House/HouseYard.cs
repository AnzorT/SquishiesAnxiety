// The yard games' toys in the house (webgame/app/games.js, 2026-11-18, the user: "in the yard, the games, they will not
// be placable, they will be purchasable and each game that is purchased will unlock in the yard games icon on the top
// right corner"): a yard game opens once one of its toys is bought in the Backyard's catalog (owned['R:<id>'] > 0);
// a toy is bought once (any one of a game's toys unlocks it, so the others aren't for sale after it), never placed
// (not in Renovate's tray; one standing in the yard from before is taken out on load, and stays bought), and buying
// it puts a NEW badge on the YARD GAMES button until the Yard Games are opened. The house's catalog asks these as the
// page asks SquishApp.yardGameOf / yardStrip / yardNew (webgame/patches.mjs, Squad House v6).
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace SquishSquad.House
{
    public static class HouseYard
    {
        // games.js YARD_ITEMS: the catalog's toys today; rows whose name matches YARD_RE count too (a new hoop or slide).
        // The hoops (2026-12-13, the user: "hoop shot - unlocked by purchasing the gold basketball item; bounce dunk, hoop
        // climb - regular hoop need to purchase"): the Gold Hoop (YRD-126) opens Hoop Shot, the Driveway Basketball Hoop
        // (YRD-102) Bounce Dunk and Hoop Climb.
        public static readonly Dictionary<string, string[]> Items = new Dictionary<string, string[]>
        {
            ["hoop"] = new[] { "YRD-126" }, ["dunk"] = new[] { "YRD-102" }, ["climb"] = new[] { "YRD-102" }, ["soccer"] = new[] { "YRD-104" }, ["hop"] = new[] { "YRD-101" }, ["tramp"] = new[] { "YRD-120", "YRD-121" },
            ["slide"] = new[] { "YRD-123", "YRD-124", "YRD-125" }, ["corn"] = new[] { "YRD-037" }, ["pong"] = new[] { "YRD-057" },
        };
        static readonly (string id, Regex re)[] Re =
        {
            // (a gold hoop's name has gilded / gold in it: Hoop Shot's; any other hoop: Bounce Dunk's and Hoop Climb's)
            ("hoop", new Regex(@"\b(gilded|golden|gold)\b.*basketball hoop", RegexOptions.IgnoreCase)), ("dunk", new Regex(@"^(?!.*\b(gilded|golden|gold)\b).*basketball hoop", RegexOptions.IgnoreCase)),
            ("climb", new Regex(@"^(?!.*\b(gilded|golden|gold)\b).*basketball hoop", RegexOptions.IgnoreCase)), ("soccer", new Regex("soccer goal", RegexOptions.IgnoreCase)),
            ("hop", new Regex("hopscotch", RegexOptions.IgnoreCase)), ("tramp", new Regex("trampoline", RegexOptions.IgnoreCase)),
            ("slide", new Regex(@"\bslide\b", RegexOptions.IgnoreCase)), ("corn", new Regex("cornhole", RegexOptions.IgnoreCase)),
            ("pong", new Regex("ping-?pong|table tennis", RegexOptions.IgnoreCase)),
        };
        public static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            ["hoop"] = "Hoop Shot", ["dunk"] = "Bounce Dunk", ["climb"] = "Hoop Climb", ["soccer"] = "Penalty Kick", ["hop"] = "Hopscotch", ["tramp"] = "Bounce Up", ["slide"] = "Slide & Splash", ["corn"] = "Cornhole", ["pong"] = "Ping-Pong",
        };
        static readonly Dictionary<string, string> ItemGame = new Dictionary<string, string>();
        // (a toy's first game: the hoop's is Hoop Shot)
        static HouseYard() { foreach (var kv in Items) foreach (var i in kv.Value) if (!ItemGame.ContainsKey(i)) ItemGame[i] = kv.Key; }

        /// <summary>games.js sibs: the games a game's toy opens with it (the hoop's three), itself first.</summary>
        public static List<string> Sibs(string game)
        {
            var o = new List<string> { game };
            if (!Items.TryGetValue(game, out var mine)) return o;
            foreach (var kv in Items) if (kv.Key != game && Array.Exists(kv.Value, i => Array.IndexOf(mine, i) >= 0)) o.Add(kv.Key);
            return o;
        }

        /// <summary>Sibs without the games config/hiddenGames hides (HouseGames): the ones buying the toy names and marks NEW.</summary>
        public static List<string> ShownSibs(string game) => Sibs(game).FindAll(k => !HouseGames.Hidden("backyard", k));

        /// <summary>A catalog row that's a yard game's toy whose every game is hidden (HouseGames): off the catalog.</summary>
        public static bool ToyHidden(JObj row)
        {
            if (row == null || !HouseGames.AnyHidden("backyard")) return false;
            var g = GameKey(row.Str("id"), row);
            return g != null && ShownSibs(g).Count == 0;
        }

        /// <summary>gameKey: the yard game an item id ('R:YRD-102' or 'YRD-102') opens, or null; row (optional): its catalog
        /// row, so a new toy counts by its name.</summary>
        public static string GameKey(string id, JObj row = null)
        {
            var k = (id ?? "").StartsWith("R:") ? id.Substring(2) : id ?? "";
            if (ItemGame.TryGetValue(k, out var g)) return g;
            if (row != null && (row.Str("room") == "YRD" || row.Str("room") == "backyard"))
            {
                var nm = row.Str("name") ?? row.Str("n") ?? "";
                foreach (var (gid, re) in Re) if (re.IsMatch(nm)) return gid;
            }
            return null;
        }

        /// <summary>yardIds: a game's toys (the catalog's rows by name included).</summary>
        public static List<string> Ids(string game, HouseData d)
        {
            var ids = new List<string>(Items.TryGetValue(game, out var a) ? a : new string[0]);
            Regex re = null; foreach (var (gid, r) in Re) if (gid == game) re = r;
            if (d != null && re != null) foreach (var r in d.Rows) if (r.Str("room") == "YRD" && re.IsMatch(r.Str("name") ?? "") && !ids.Contains(r.Str("id"))) ids.Add(r.Str("id"));
            return ids;
        }

        /// <summary>yardLocked: none of the game's toys is owned.</summary>
        public static bool Locked(string game, JObj owned, HouseData d)
        {
            if (!Items.ContainsKey(game)) return false;
            foreach (var i in Ids(game, d)) if ((owned?.Num("R:" + i) ?? 0) > 0) return false;
            return true;
        }

        public sealed class Game { public string Id, Name; public bool Open, Many; }

        /// <summary>yardGameOf: { id, name, open, many } for a house item that opens a yard game, else null; many: the toy
        /// opens several games (the hoop's three), and name says them all ("Hoop Shot, Bounce Dunk & Hoop Climb").</summary>
        public static Game Of(string id, JObj row, JObj owned, HouseData d)
        {
            var g = GameKey(id, row); if (g == null) return null;
            var shown = ShownSibs(g); var all = (shown.Count > 0 ? shown : Sibs(g)).ConvertAll(k => Names[k]);   // (hidden games aren't named: HouseGames)
            var name = all.Count > 1 ? string.Join(", ", all.GetRange(0, all.Count - 1)) + " & " + all[all.Count - 1] : all[0];
            return new Game { Id = g, Name = name, Open = !Locked(g, owned, d), Many = all.Count > 1 };
        }

        /// <summary>yardStrip: the rooms without the yard games' toys (one placed before this rule is taken out).</summary>
        public static void Strip(JObj rooms)
        {
            if (rooms == null) return;
            foreach (var rk in new List<string>(rooms.Keys))
                if (rooms[rk] is List<object> L) L.RemoveAll(o => o is JObj it && GameKey(it.Str("t")) != null);
        }

        // ---- the games' styles (2026-12-13, the user: the style picked in a game is one you own: "slides you haven't bought
        // show greyed with a padlock and what to buy; the best slide you own is picked by default ... same for all the other
        // yard games that you can choose the style in the game"). A game's options (yard-games.js G.options), listed
        // here best first (this order, not the game's, picks the default), each belong to one toy of the catalog (null: free);
        // a game is open with any of its toys, and a style with its own. Hoop Shot (always the gold hoop: only the Gold Hoop opens it), Bounce Dunk, Hoop Climb, Penalty Kick, Hopscotch,
        // Cornhole and Ping-Pong have no options.
        public static readonly Dictionary<string, (string opt, string item)[]> Styles = new Dictionary<string, (string, string)[]>
        {
            // (Orange, the slide the user shaped, is no catalog toy: free to anyone with a slide,
            // last so a bought slide is picked first)
            ["slide"] = new[] { ("rainbow", "YRD-125"), ("gold", "YRD-124"), ("wood", "YRD-123"), ("orange", (string)null) },
            ["tramp"] = new[] { ("sport", "YRD-121"), ("old", "YRD-120") },
        };

        /// <summary>Whether an item ('R:YRD-124' or 'YRD-124') is one of a game's styles (then each is bought on its own).</summary>
        public static bool IsStyle(string id)
        {
            var k = (id ?? "").StartsWith("R:") ? id.Substring(2) : id ?? "";
            foreach (var kv in Styles) foreach (var (_, item) in kv.Value) if (item != null && item == k) return true;
            return false;
        }

        /// <summary>A game's styles: option id -> null when its toy is owned, else what its tap says (the toy to buy and its
        /// price). Null for a game without styles.</summary>
        public static Dictionary<string, string> StyleLocks(string game, JObj owned, HouseData d)
        {
            if (game == null || !Styles.TryGetValue(game, out var st)) return null;
            var o = new Dictionary<string, string>();
            foreach (var (opt, item) in st)
            {
                if (item == null || (owned?.Num("R:" + item) ?? 0) > 0) { o[opt] = null; continue; }
                var r = d?.Row(item); var c = r?.Num("cost") ?? 0;
                o[opt] = "Buy the " + (r?.Str("name") ?? item) + " in the Backyard catalog" + (c > 0 ? " (" + c.ToString("#,0", System.Globalization.CultureInfo.InvariantCulture) + " coins)" : "");
            }
            return o;
        }

        // ---- Slide & Splash's run lengths (2026-12-13, the user: "orange 1,500 m; wooden 2,300 m; gold or rainbow 3,100 m;
        // owning a slide also opens every shorter run", picked in the game apart from the slide's look). The game's units:
        // 14.4 a metre (its timer). Shortest first; the game starts with the longest open one.
        public static readonly (int m, string[] items)[] SlideRuns =
        {
            (1500, null),                              // (Orange's: anyone with a slide)
            (2300, new[] { "YRD-123", "YRD-124", "YRD-125" }),
            (3100, new[] { "YRD-124", "YRD-125" }),
        };

        /// <summary>A game's run lengths for its sheet: (label, length in the game's units, null when open else what its tap
        /// says). Null for a game without them (all but Slide & Splash).</summary>
        public static List<(string label, double len, string need)> Lens(string game, JObj owned, HouseData d)
        {
            if (game != "slide") return null;
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var o = new List<(string, double, string)>();
            foreach (var (m, items) in SlideRuns)
            {
                string need = null;
                if (items != null && !Array.Exists(items, i => (owned?.Num("R:" + i) ?? 0) > 0))
                {
                    // the cheapest slide that opens it, and its price
                    JObj best = null;
                    foreach (var i in items) { var r = d?.Row(i); if (r != null && (best == null || r.Num("cost") < best.Num("cost"))) best = r; }
                    var c = best?.Num("cost") ?? 0;
                    need = "Buy the " + (best?.Str("name") ?? items[0]) + (c > 0 ? " (" + c.ToString("#,0", inv) + " coins)" : "") + " for a " + m.ToString("#,0", inv) + " m run";
                }
                o.Add((m.ToString("#,0", inv) + " m", m * 14.4, need));
            }
            return o;
        }

        /// <summary>The cheapest toy that opens a game (yardToy) and the words for buying it (yardNeedText).</summary>
        public static string NeedText(string game, HouseData d)
        {
            int lv = Screens.Unlocks.YardLevel(game);
            if (!Screens.Unlocks.Open(lv)) return Screens.Unlocks.Words("This game", lv);
            JObj best = null;
            foreach (var i in Ids(game, d)) { var r = d?.Row(i); if (r != null && (best == null || r.Num("cost") < best.Num("cost"))) best = r; }
            if (best == null) return "Buy it in the Backyard catalog to play";
            var c = best.Num("cost");
            return "Buy " + d.ShortName(best) + " in the Backyard catalog" + (c > 0 ? " (" + c.ToString("#,0", System.Globalization.CultureInfo.InvariantCulture) + " coins)" : "");
        }
    }
}
