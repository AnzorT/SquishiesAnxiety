// HOUSE DESIGN (2026-12-29, the user: "when we get all the characters of a group, i want to give a player a new design option
// for their island map and the house that we see in the main screen and game park as well. The design will need to fit the
// group"): the main house, the Game Park and the island map in a group's own look (Snack Shack, Fruit Patch, Pet Shop),
// one choice changes all three.
//   whose it is     who has the group's rainbow character (the user, 2026-12-29: "unlocked once they get the rainbow
//                   character"): its chest is earned with every other one of the group, so it means they have them all; or
//                   shown as unlocked before
//   where it's kept the profile's lobby.look (the choice, "" the classic one) and lobby.looks (the ones shown as unlocked:
//                   UserData.SetIslandLook, MarkIslandLook); offline: this device. Looks only: nothing is paid with them
//   the pictures    Resources/Menu/looks (tools/unity/looks/export.mjs): gzip SVGs drawn on the device. A look is always at
//                   its best; only its locked rooms are boarded up, so there's a drawing for each level a room opens at
//                   (Step), not for every level
// Plain C#: MenuView.Looks.cs and House/View/HouseMapView.cs show them, Screens/Looks/LookPickerView.cs chooses.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using SquishSquad.Backend;

namespace SquishSquad.Screens
{
    public static class IslandLook
    {
        public static readonly string[] Ids = { "snack", "fruit", "pet" };
        public const string Root = "Menu/looks/";

        /// <summary>A look's name as the player reads it (null: the classic house's).</summary>
        public static string Name(string id) => id == "snack" ? "Snack Shack" : id == "fruit" ? "Fruit Patch" : id == "pet" ? "Pet Shop" : "Classic";
        /// <summary>The picture of its house (a .jpg.bytes under Resources).</summary>
        public static string Card(string id) => Root + (id ?? "classic") + ".jpg";

        /// <summary>The look the game shows now (null: the classic one). Set by Refresh and Pick.</summary>
        public static string Current { get; private set; }

        /// <summary>This device's own keeping (Unity: PlayerPrefs), for a player with no account.</summary>
        public static Func<string, string> LocalGet;
        public static Action<string, string> LocalSet;
        const string LocalLook = "squish.island.look", LocalShown = "squish.island.looks";

        // what was chosen and shown since the player signed in, before the profile's own copy comes back with it
        static string _picked;
        static readonly HashSet<string> _shown = new HashSet<string>();

        /// <summary>Another player (or none): what the last one chose isn't theirs.</summary>
        public static void NewPlayer() { _picked = null; _shown.Clear(); Current = null; }

        /// <summary>The group's rainbow character, or null (none, or not out).</summary>
        public static SquadCreature Rainbow(string id)
        {
            ShopData.Ensure(); var hidden = RosterConfig.Hidden;
            foreach (var c in ShopData.All) if (c.Set == id && c.Reward && ShopData.IsOut(c, hidden)) return c;
            return null;
        }
        /// <summary>How many of the group's characters the player has, of how many: the Shop's count and the rainbow one.</summary>
        public static (int have, int total) Count(IDictionary<string, object> p, string id)
        {
            var (have, total) = ShopData.GroupCollected(id, p, ShopData.ArtIds(RosterConfig.Hidden));
            var r = Rainbow(id);
            return r == null ? (have, total) : (have + (Prof.Owns(p, r.Id) ? 1 : 0), total + 1);
        }
        static bool Whole(IDictionary<string, object> p, string id)
        {
            var r = Rainbow(id);
            if (r != null) return Prof.Owns(p, r.Id);
            var (have, total) = Count(p, id);   // (Pet Shop has no rainbow character: all of its characters)
            return total > 0 && have >= total;
        }

        /// <summary>It was shown to them as unlocked.</summary>
        public static bool Shown(IDictionary<string, object> p, string id)
        {
            if (_shown.Contains(id)) return true;
            if (p == null) { var l = LocalGet?.Invoke(LocalShown); return !string.IsNullOrEmpty(l) && Array.IndexOf(l.Split(','), id) >= 0; }
            if (Prof.At(p, "lobby.looks") is IList<object> all) foreach (var x in all) if (x as string == id) return true;
            return false;
        }
        /// <summary>The player may put it on.</summary>
        public static bool Mine(IDictionary<string, object> p, string id) => id == null || Shown(p, id) || (p != null && Whole(p, id));

        /// <summary>Reads the player's choice again (their profile came or changed; null: no account).</summary>
        public static void Refresh(IDictionary<string, object> p)
        {
            var c = _picked ?? (p == null ? LocalGet?.Invoke(LocalLook) : Prof.At(p, "lobby.look") as string);
            Current = Array.IndexOf(Ids, c) >= 0 && Mine(p, c) ? c : null;
        }

        /// <summary>A look the player has just got (its group's rainbow character) and hasn't been shown yet, or null.</summary>
        public static string Due(IDictionary<string, object> p)
        {
            if (p == null) return null;
            foreach (var id in Ids) if (!Shown(p, id) && Whole(p, id)) return id;
            return null;
        }

        /// <summary>Puts a look on (null: the classic house). `save` writes it to the account (null: no account).</summary>
        public static void Pick(string id, Action<string> save)
        {
            Current = id; _picked = id ?? "";
            if (save != null) save(_picked); else LocalSet?.Invoke(LocalLook, _picked);
        }

        /// <summary>It has been shown as unlocked: theirs from now on.</summary>
        public static void MarkShown(string id, Action<string> save)
        {
            if (!_shown.Add(id)) return;
            if (save != null) { save(id); return; }
            var l = LocalGet?.Invoke(LocalShown);
            LocalSet?.Invoke(LocalShown, string.IsNullOrEmpty(l) ? id : l + "," + id);
        }

        // ---- the pictures ---------------------------------------------------------------------------------------------
        static int[] _steps;
        static readonly Dictionary<string, (string leaf, string front)> _doors = new Dictionary<string, (string, string)>();
        static void Load()
        {
            if (_steps != null) return;
            var j = Prof.Map(Json.Parse(Roster.ReadText?.Invoke(Root + "looks") ?? throw new InvalidOperationException("Resources/" + Root + "looks.json is missing: run node tools/unity/looks/export.mjs")));
            foreach (var o in Prof.List(j["looks"])) { var m = Prof.Map(o); _doors[(string)m["id"]] = ((string)m["leaf"], (string)m["front"]); }
            var l = Prof.List(j["steps"]); var s = new int[l.Count];
            for (int i = 0; i < s.Length; i++) s[i] = (int)Prof.D(l[i]);
            _steps = s;
        }
        /// <summary>The level whose drawing shows the rooms open at `level`: the last one a room opens at.</summary>
        public static int Step(int level) { Load(); int s = _steps[0]; foreach (var x in _steps) if (x <= level) s = x; return s; }
        /// <summary>The front door's own drawing and what stands before its foot (scene units; the door that swings open is
        /// drawn apart: MenuView.Home.cs).</summary>
        public static (string leaf, string front) Door(string look) { Load(); return _doors[look]; }

        /// <summary>A drawing's Resources path (gzip SVG): "house", "map" (by weather and level) or "park" (by weather).</summary>
        public static string Res(string look, string what, string season, int level) => Root + look + "/" + what + "-" + season + (what == "park" ? "" : "-" + Step(level)) + ".svg";

        public static string Unzip(byte[] zip)
        {
            using (var gz = new GZipStream(new MemoryStream(zip), CompressionMode.Decompress))
            using (var r = new StreamReader(gz)) return r.ReadToEnd();
        }
    }
}
