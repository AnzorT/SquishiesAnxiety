// The house's exported tables (tools/unity/house/export-house.mjs -> Resources/House): the renovation catalog, the
// piece table (what rnReg registers for each piece), rooms, slots, defaults, the roster order, and the drawings the
// rooms use (RenoDraw variants, house4 renders, room shells, renovated surfaces). Plain C#: the caller hands in the
// files' text (Unity: Resources.Load<TextAsset>("House/<name>").text).
using System;
using System.Collections.Generic;

namespace SquishSquad.House
{
    public sealed class HouseData
    {
        public readonly List<JObj> Rows = new List<JObj>();
        readonly Dictionary<string, List<string>> _idsOf = new Dictionary<string, List<string>>();
        /// <summary>The ids of the rows that pass `test`, worked out once under `key` (the catalog doesn't change).</summary>
        public List<string> IdsOf(string key, Func<JObj, bool> test)
        {
            if (_idsOf.TryGetValue(key, out var l)) return l;
            l = new List<string>(); foreach (var r in Rows) if (test(r)) l.Add(r.Str("id"));
            return _idsOf[key] = l;
        }
        public readonly Dictionary<string, JObj> ById = new Dictionary<string, JObj>();
        public JObj Cat, Pieces, Rooms, Def, Surf, Consts, Legacy;
        public List<string> RKeys = new List<string>(), SlotsIn = new List<string>(), SlotsOut = new List<string>();
        public HashSet<string> WinIr = new HashSet<string>();
        public List<JObj> Roster = new List<JObj>();
        public List<JObj> Bands = new List<JObj>();
        // drawings (only what's been exported: the fixtures' rooms for now)
        public List<object> Foods = new List<object>();
        public JObj Gls = new JObj(), Variants = new JObj(), Renders = new JObj(), Grads = new JObj(), Pics = new JObj(), Shells = new JObj(), Tex = new JObj();
        public double FS, SA, CA, VW, FY0, FY1;

        /// <summary>load(name) returns the text of Resources/House/&lt;name&gt;.json (or null when it isn't there).</summary>
        public static HouseData Load(Func<string, string> load)
        {
            var d = new HouseData();
            foreach (var r in (List<object>)HouseJson.Parse(load("catalog"))) { var o = (JObj)r; d.Rows.Add(o); d.ById[o.Str("id")] = o; }
            d.Cat = (JObj)HouseJson.Parse(load("house-cat"));
            d.Pieces = d.Cat.Obj("pieces"); d.Rooms = d.Cat.Obj("rooms"); d.Def = d.Cat.Obj("def"); d.Surf = d.Cat.Obj("surf"); d.Consts = d.Cat.Obj("consts"); d.Legacy = d.Cat.Obj("legacy") ?? new JObj();
            foreach (var k in d.Cat.Arr("rkeys")) d.RKeys.Add((string)k);
            foreach (var k in d.Cat.Arr("slotsIn")) d.SlotsIn.Add((string)k);
            foreach (var k in d.Cat.Arr("slotsOut")) d.SlotsOut.Add((string)k);
            foreach (var k in d.Cat.Arr("winIr")) d.WinIr.Add((string)k);
            foreach (var k in d.Cat.Arr("roster")) d.Roster.Add((JObj)k);
            foreach (var k in d.Cat.Arr("bands")) d.Bands.Add((JObj)k);
            d.FS = d.Consts.Num("FS"); d.SA = d.Consts.Num("SA"); d.CA = d.Consts.Num("CA"); d.VW = d.Consts.Num("VW"); d.FY0 = d.Consts.Num("FY0"); d.FY1 = d.Consts.Num("FY1");
            var p = load("house-pieces");
            if (p != null) { var o = (JObj)HouseJson.Parse(p); d.Variants = o.Obj("variants"); d.Renders = o.Obj("renders"); d.Grads = o.Obj("grads"); d.Pics = o.Obj("pics"); d.Gls = o.Obj("gls") ?? new JObj(); d.Foods = o.Arr("foods") ?? new List<object>(); }
            var s = load("shells"); if (s != null) d.Shells = (JObj)HouseJson.Parse(s);
            var t = load("tex"); if (t != null) d.Tex = (JObj)HouseJson.Parse(t);
            var e = load("edit"); if (e != null) d.Edit = (JObj)HouseJson.Parse(e);
            var sp = load("shop"); if (sp != null) d.Shop = (JObj)HouseJson.Parse(sp);
            // (2026-12-12, the user: food, sleep and clean rise only from their games) a piece's lines in the Catalog no
            // longer promise them (HouseCreatures.NeedsByGamesOnly): its secret ("Restores energy", "Restores hunger",
            // "Gets them clean": needs-text.mjs's words since 2026-12-11) goes, and the same sentence at its note's end
            if (d.Shop.Obj("rows") is JObj rows)
                foreach (var id in rows.Keys)
                    if (rows[id] is List<object> a && a.Count > 3)
                    {
                        if (a[2] is string sec && NeedLine(sec) >= 0) a[2] = "";
                        if (a[3] is string note) a[3] = NoNeedLine(note);
                    }
            foreach (var r in d.Rows) if (r["note"] is string note) r["note"] = NoNeedLine(note);
            if (!PageLevels) d.AppLevels();
            return d;
        }

        /// <summary>A test against the page's own rooms: the exported levels are left as they are.</summary>
        public static bool PageLevels;

        // (2027-01-01) the levels the app opens things at (Screens/Common/Unlocks.cs, the one table) over the exported ones:
        // the rooms', and the yard's and the club's games' (the level their toys are sold from)
        void AppLevels()
        {
            foreach (var rk in RKeys) if (Room(rk) is JObj R) R["unlock"] = (double)Screens.Unlocks.RoomLevel(rk);
            foreach (var r in Rows)
            {
                string yard = r.Str("room") == "YRD" ? HouseYard.GameKey(r.Str("id"), r) : null, club = HouseClub.GameOf(r);
                int at = yard != null ? Screens.Unlocks.YardLevel(yard) : club != null ? Screens.Unlocks.ClubLevel(club) : 0;
                if (at > 0 && r.Num("lv") < at) r["lv"] = (double)at;
            }
        }

        // the Catalog's sentences about a need a piece restores (export-catalog.mjs / needs-text.mjs)
        static readonly string[] NeedLines = { "Restores energy", "Restores hunger", "Gets them clean" };
        static int NeedLine(string s) { foreach (var l in NeedLines) if (s.StartsWith(l, StringComparison.Ordinal)) return 0; return -1; }
        /// <summary>A note without its last sentence when that's one of NeedLines ("... soak up the sun. Restores energy.").</summary>
        static string NoNeedLine(string s)
        {
            foreach (var l in NeedLines)
            {
                int i = s.LastIndexOf(l, StringComparison.Ordinal);
                if (i < 0 || s.Substring(i + l.Length).TrimEnd('.', ' ').Length > 0) continue;
                return s.Substring(0, i).TrimEnd(' ');
            }
            return s;
        }

        public JObj Room(string rk) => Rooms.Obj(rk);
        public JObj Row(string id) => id != null && ById.TryGetValue(id, out var r) ? r : null;
        /// <summary>X.CAT[t]: a renovation piece ('R:&lt;id&gt;') as rnReg registered it, or a legacy house4 piece.</summary>
        public JObj CatOf(string t) => t == null ? null : Pieces.Obj(t) ?? Legacy.Obj(t);
        // Renovate's tables (stage 6, edit.json): RMAP, the short names, the surfaces' names, the lights SPEC knows, the
        // rows' toolbox tabs (rnSlot), the edit UI's pieces
        public JObj Edit = new JObj();
        /// <summary>The Catalog's rows as the page shows them (stage 7, shop.json): [tag, what, sec, note, surf, reg].</summary>
        public JObj Shop = new JObj();
        public string RMap(string code) => Edit.Obj("rmap")?.Str(code);
        /// <summary>SN: a row's short name (RenoShort), else its name.</summary>
        public string ShortName(JObj r) => r == null ? "" : Edit.Obj("short")?.Str(r.Str("id")) ?? r.Str("name") ?? "";
        public string SurfName(string id) => Edit.Obj("surfN")?.Str(id);
        public bool Spec(string id) => Edit.Arr("spec")?.Contains(id) == true;
        public string SlotOf(JObj r) => r == null ? null : Edit.Obj("slot")?.Str(r.Str("id"));

        public List<string> SlotsOf(string rk) => Room(rk).Truthy("out") ? SlotsOut : SlotsIn;
    }
}
