// The kitchen feeding game's food lists (2026-11-30): each creature ranks the rig's 20 foods (its eat_ moves) in five
// levels, 5 favourite · 4 likes it · 3 fine · 2 not excited · 1 doesn't want it. The admin edits them in the Firebase
// console (gameCreatures/{key}.foods); functions/gameConfig.js boils them into config/foods, read once at sign-in
// (App/AppFlow, like config/roster). Until it's read, or without it, the design's lists (Resources/Feed/food-lists.json,
// tools/unity/export-feed.mjs from functions/food-lists.json). A list is mended as functions/foods.js clean() mends it.
// Unity-free (tools/unity/feed-test checks it).
using System;
using System.Collections.Generic;
#if UNITY_5_3_OR_NEWER
using System.Threading.Tasks;
using SquishSquad.Backend;
using UnityEngine;
#endif

namespace SquishSquad.Games.Feed
{
    public static class FoodLists
    {
        /// <summary>The 20 foods, in the rig's order (mittens-moves.js FOODS: eat_&lt;food&gt;).</summary>
        public static readonly string[] Foods = { "apple", "banana", "carrot", "cookie", "donut", "pizza", "icecream", "burger", "sushi", "watermelon",
            "strawberry", "cupcake", "noodles", "corn", "lollipop", "fish", "pepper", "lemon", "juice", "popsicle" };
        public const int Fine = 3;

        /// <summary>The design's lists' JSON (Resources/Feed/food-lists.json; the tests read the file).</summary>
        public static Func<string> ReadDefaults =
#if UNITY_5_3_OR_NEWER
            () => Resources.Load<TextAsset>("Feed/food-lists")?.text;
#else
            () => null;
#endif

        static Dictionary<string, Dictionary<string, int>> _design, _live;

        /// <summary>A food's level for a creature (1..5): config/foods' list, else the design's, else fine.</summary>
        public static int Level(string key, string food)
        {
            if (key == null || food == null) return Fine;
            if (_live != null && _live.TryGetValue(key, out var l) && l.TryGetValue(food, out var v)) return v;
            Design();
            if (_design.TryGetValue(key, out var d) && d.TryGetValue(food, out var w)) return w;
            return Fine;
        }

        /// <summary>Whether config/foods has been read (and had lists).</summary>
        public static bool FromServer => _live != null;

        /// <summary>Applies a config/foods document ({ v, lists: { key: { "5": [...], ... } } }; null: the design's).</summary>
        public static void Set(IDictionary<string, object> doc)
        {
            if (doc == null || !doc.TryGetValue("lists", out var o) || !(o is IDictionary<string, object> lists)) { _live = null; return; }
            var live = new Dictionary<string, Dictionary<string, int>>();
            foreach (var kv in lists) { var c = Clean(kv.Value); if (c != null) live[kv.Key] = c; }
            _live = live.Count > 0 ? live : null;
        }

        static void Design()
        {
            if (_design != null) return;
            _design = new Dictionary<string, Dictionary<string, int>>();
            string json = null;
            try { json = ReadDefaults?.Invoke(); } catch (Exception) { }
            if (string.IsNullOrEmpty(json)) return;
            if (!(SquishSquad.Backend.Json.Parse(json) is IDictionary<string, object> all)) return;
            foreach (var kv in all) { var c = Clean(kv.Value); if (c != null) _design[kv.Key] = c; }
        }

        /// <summary>One creature's list as food -> level, every food once (functions/foods.js clean): names matched loosely
        /// ("Ice Cream"), unknown ones dropped, a food listed twice at its first (highest) level, one missing fine (3).
        /// Not a list (or nothing usable in it): null.</summary>
        public static Dictionary<string, int> Clean(object raw)
        {
            if (!(raw is IDictionary<string, object> m)) return null;
            var o = new Dictionary<string, int>();
            for (int lv = 5; lv >= 1; lv--)
            {
                if (!m.TryGetValue(lv.ToString(System.Globalization.CultureInfo.InvariantCulture), out var arr) || !(arr is IList<object> list)) continue;
                foreach (var v in list)
                {
                    if (!(v is string s)) continue;
                    var f = Name(s);
                    if (Array.IndexOf(Foods, f) >= 0 && !o.ContainsKey(f)) o[f] = lv;
                }
            }
            if (o.Count == 0) return null;
            foreach (var f in Foods) if (!o.ContainsKey(f)) o[f] = Fine;
            return o;
        }

        static string Name(string s)
        {
            var b = new System.Text.StringBuilder(s.Length);
            foreach (var ch in s.ToLowerInvariant()) if (ch >= 'a' && ch <= 'z') b.Append(ch);
            return b.ToString();
        }

        /// <summary>For the tests: the design's lists read again (ReadDefaults changed), the server's forgotten.</summary>
        public static void Reset() { _design = null; _live = null; }

#if UNITY_5_3_OR_NEWER
        static bool _loading;
        /// <summary>Reads config/foods once (signed in) and applies it; a failure leaves the design's lists.</summary>
        public static async Task Load(FirebaseClient fb)
        {
            if (fb == null || _loading) return;
            _loading = true;
            try { Set(await fb.Data.ReadConfig("foods")); }
            catch (Exception e) { Debug.LogWarning("[FoodLists] " + e.Message); _loading = false; }
        }
#endif
    }
}
