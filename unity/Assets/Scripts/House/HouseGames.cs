// Which games each room of the house shows (2026-12-08, the user: "in firebase add an option to hide games in each room
// (each room will have its own list of games that you can decide to hide or not to hide)").
//
// Firestore config/hiddenGames, edited by hand in the Firebase console (or tools/admin/house-games.mjs); its switches are
// named by the games (the user, 2026-12-08: "give them their full names"):
//   { backyard: { "Hoop Shot": false, "Bounce Dunk": false, "Hoop Climb": false, "Penalty Kick": false, "Hopscotch": false,
//                 "Bounce Up": false, "Slide & Splash": false, "Cornhole": false, "Ping-Pong": false },
//     kitchen:  { "Feed Squad": false },
//     bedroom:  { "Shh! Sleepover": false } }
// true = hidden. A game may also be named by its id (dunk); a room may be a list of the hidden ones (backyard:
// ['Bounce Dunk', 'climb']); "yard" counts as the backyard. No doc, or a room or game left out: shown.
//
// What hidden means:
// - backyard: the game's card is off the Yard Games page (the cards after it move up; "n of m ready" counts the shown
//   ones), its toy is off the Backyard catalog once every game the toy opens is hidden (the hoop opens three), buying a
//   toy names and marks NEW only its shown games; all nine hidden: no YARD GAMES button (and no Games tab).
// - kitchen: no FEED SQUAD button.  - bedroom: no BEDROOM GAMES button, and buying the first bed says nothing of it.
// The last doc read is kept on the device (PlayerPrefs), so the rule holds offline and before the doc arrives. Read once
// when the menu opens, signed in (App/AppFlow.cs, like config/weather). Plain C# outside Unity (tools/unity/house-test).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using SquishSquad.Backend;
#if UNITY_5_3_OR_NEWER
using UnityEngine;
#endif

namespace SquishSquad.House
{
    public static class HouseGames
    {
        public const string Doc = "hiddenGames";
        /// <summary>The rooms that have games and their games' ids, in the order their pages show them.</summary>
        public static readonly (string room, string[] games)[] Rooms =
        {
            ("backyard", new[] { "hoop", "dunk", "climb", "soccer", "hop", "tramp", "slide", "corn", "pong" }),
            ("kitchen", new[] { "feed" }),
            ("bedroom", new[] { HouseBedroom.Game }),
        };
        /// <summary>The names a game may be given in the doc too (and the admin tool shows).</summary>
        public static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            ["feed"] = "Feed Squad", [HouseBedroom.Game] = HouseBedroom.GameName,
        };
        static HouseGames() { foreach (var kv in HouseYard.Names) Names[kv.Key] = kv.Value; }

        static HashSet<string> _hidden = new HashSet<string>();   // ("room:game")
        /// <summary>Goes up each time the rule changes (a view that keeps what it worked out asks again).</summary>
        public static int Version { get; private set; }

        public static bool Hidden(string room, string game) { Cached(); return _hidden.Count > 0 && _hidden.Contains(room + ":" + game); }
        public static bool AnyHidden(string room)
        {
            Cached(); if (_hidden.Count == 0) return false;
            foreach (var h in _hidden) if (h.StartsWith(room + ":", StringComparison.Ordinal)) return true;
            return false;
        }
        /// <summary>Every game of the room is hidden (its button goes). A room without games: false.</summary>
        public static bool AllHidden(string room)
        {
            var g = GamesOf(room); if (g == null || g.Length == 0) return false;
            foreach (var id in g) if (!Hidden(room, id)) return false;
            return true;
        }
        public static string[] GamesOf(string room) { foreach (var (r, g) in Rooms) if (r == room) return g; return null; }

        /// <summary>Applies a config/hiddenGames document (null: everything shown).</summary>
        public static void Set(IDictionary<string, object> cfg)
        {
            var next = new HashSet<string>();
            if (cfg != null)
                foreach (var kv in cfg)
                {
                    var room = RoomOf(kv.Key); if (room == null) continue;
                    if (kv.Value is IDictionary<string, object> map) { foreach (var g in map) if (On(g.Value) && GameOf(room, g.Key) is string id) next.Add(room + ":" + id); }
                    else if (kv.Value is string one) { foreach (var p in one.Split(',')) if (GameOf(room, p) is string id) next.Add(room + ":" + id); }
                    else if (kv.Value is IEnumerable list) { foreach (var o in list) if (o != null && GameOf(room, o.ToString()) is string id) next.Add(room + ":" + id); }
                    else if (On(kv.Value)) foreach (var id in GamesOf(room)) next.Add(room + ":" + id);   // (backyard: true: all of the room's)
                }
            Use(next);
#if UNITY_5_3_OR_NEWER
            try { PlayerPrefs.SetString(Pref, string.Join("|", next)); } catch (Exception) { }
#endif
        }

        static void Use(HashSet<string> next)
        {
            if (next.SetEquals(_hidden)) return;
            _hidden = next; Version++;
        }

        /// <summary>The rule as the admin tool and the tests show it: "backyard:dunk backyard:climb", or "none".</summary>
        public static string Describe() { Cached(); var l = new List<string>(_hidden); l.Sort(StringComparer.Ordinal); return l.Count == 0 ? "none" : string.Join(" ", l); }

        static string RoomOf(string k)
        {
            var n = Key(k);
            if (n == "yard" || n == "backyard") return "backyard";
            if (n == "kitchen") return "kitchen";
            if (n == "bedroom") return "bedroom";
            return null;
        }
        static string GameOf(string room, string k)
        {
            var n = Key(k); var games = GamesOf(room); if (games == null || n.Length == 0) return null;
            foreach (var id in games) if (n == id || (Names.TryGetValue(id, out var nm) && n == Key(nm))) return id;
            return null;
        }
        // lower-case letters and digits only ("Shh! Sleepover" → "shhsleepover")
        static string Key(string s)
        {
            var b = new StringBuilder((s ?? "").Length);
            foreach (var ch in (s ?? "").ToLowerInvariant()) if ((ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9')) b.Append(ch);
            return b.ToString();
        }
        // a switch as typed in the console: true, "true" / "hide" / "hidden" / "yes", a number not 0
        static bool On(object v)
        {
            if (v is bool b) return b;
            if (v is double d) return d != 0;
            if (v is long l) return l != 0;
            if (v is int i) return i != 0;
            if (v is string s) { var n = Key(s); return n == "true" || n == "hide" || n == "hidden" || n == "yes" || n == "1"; }
            return false;
        }

        // ---- kept on the device, and read from Firestore ----
        const string Pref = "squishsquad.hiddenGames.v1";
        static bool _cacheRead, _loading;
        /// <summary>The last rule read, from the device (once; Unity's main thread: HouseScreen's start and the menu's
        /// Load call it first).</summary>
        public static void Cached()
        {
            if (_cacheRead) return;
            _cacheRead = true;
#if UNITY_5_3_OR_NEWER
            try
            {
                var s = PlayerPrefs.GetString(Pref, "");
                if (s.Length > 0) Use(new HashSet<string>(s.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries)));
            }
            catch (Exception) { }
#endif
        }

        /// <summary>Reads config/hiddenGames once (signed in) and applies it; a failure leaves the last rule read.</summary>
        public static async Task Load(FirebaseClient fb)
        {
            Cached();
            if (fb == null || _loading) return;
            _loading = true;
            try { Set(await fb.Data.ReadConfig(Doc)); }
            catch (Exception e)
            {
#if UNITY_5_3_OR_NEWER
                Debug.LogWarning("[HouseGames] " + e.Message);
#endif
                _loading = false;
            }
        }

        /// <summary>A rule for this run only (PerfLab hidegames=backyard:dunk,kitchen:feed): not kept on the device.</summary>
        public static void Test(string rule)
        {
            Cached();
            var next = new HashSet<string>();
            foreach (var p in (rule ?? "").Split(',', ';', ' '))
            {
                int c = p.IndexOf(':'); if (c <= 0) continue;
                var room = RoomOf(p.Substring(0, c)); if (room == null) continue;
                if (GameOf(room, p.Substring(c + 1)) is string id) next.Add(room + ":" + id);
            }
            Use(next);
        }

        /// <summary>For the tests: back to nothing hidden, no device copy.</summary>
        public static void Reset() { _hidden = new HashSet<string>(); _cacheRead = true; Version++; }
    }
}
