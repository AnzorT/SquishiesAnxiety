// The house map (HOUSE_PORT_PLAN.md stage 8): the page's openMap / mapPick / pickRoom / closeMap, and the map's
// picture: the page's own <svg> template (Resources/House/map-template.html, tools/unity/house/export-map.mjs) filled
// with the page's own mapVals, run by the draw host (__house.map: the house's look by level, the season's colours and
// weather, the rooms' tiles, locks and labels, the trees and bushes natMap draws into the two groups the page fills by
// ref). export-map.mjs checks the host's values against the page's; house-test `map` the picture's markup.
using System;
using System.Collections.Generic;
using System.Text;

namespace SquishSquad.House
{
    public sealed partial class HouseCreatures
    {
        // the page's map state: map, mapGo (the room being zoomed into), mapHov, mapIn (shown: scale 0.92 -> 1)
        public bool Map, MapIn;
        public string MapGo, MapHov;
        public HouseCreature Carry;   // the friend coming along (the selected one when the map opened)
        double _mapInAt = -1, _mapGoAt = -1;
        /// <summary>Goes to a room with a friend (the screen's enterRoom).</summary>
        public Action<string, HouseCreature> GoRoomWith;
        /// <summary>A squishy that goes along on a trip by the map when none is picked (the tutorial's: it shows the
        /// player's squishy in the kitchen); null: none.</summary>
        public string CarryKey;
        /// <summary>The month (0-11) the season is read from (the page's new Date().getMonth()).</summary>
        public Func<int> Month = () => DateTime.Now.Month - 1;

        public void OpenMap(double now)
        {
            Carry = SelC; Map = true; MapGo = null; MapHov = null; MapIn = false; Edit = false; ESel = null; Shop = false;
            _mapInAt = now + 40; _mapGoAt = -1; _mapOpen = null; _mapB0 = null; Bump();
        }
        public void CloseMap() { Carry = null; Map = false; Bump(); }

        public void MapPick(string rk, double now)
        {
            if (MapGo != null) return;
            if (!S.IsOpen(rk) || rk == S.Cur) { PickRoom(rk); return; }
            MapGo = rk; MapHov = rk; _mapGoAt = now + 650; Bump();
        }

        void PickRoom(string r)
        {
            if (!S.IsOpen(r)) { Sound("house/roomLocked"); Toast(Screens.Unlocks.Words("The " + (HouseFrame.RLAB.TryGetValue(r, out var n) ? n : r), (int)(S.D.Room(r)?.Num("unlock") ?? 1))); return; }
            var c = Carry; Carry = null;
            // (the tutorial's squishy comes along when none is picked: it walks in with the player, not picked)
            bool quiet = false;
            if (c == null && CarryKey != null) { c = Cs.Find(x => x.Key == CarryKey); quiet = c != null; }
            if (r == S.Cur) { Map = false; Bump(); }
            else { Map = false; MapGo = null; GoRoomWith?.Invoke(r, c); if (quiet) Sel = null; }
        }

        /// <summary>The map's timers: shown 40 ms after it opens; the room entered 650 ms after a pick.</summary>
        public void MapTick(double now)
        {
            if (!Map) return;
            if (_mapInAt >= 0 && now >= _mapInAt) { _mapInAt = -1; MapIn = true; Bump(); }
            if (_mapGoAt >= 0 && now >= _mapGoAt) { _mapGoAt = -1; var r = MapGo; PickRoom(r); }
        }

        /// <summary>Today's weather as the app picks it (Firestore config/weather: Menu/Weather.cs via MenuState.Season),
        /// or null: the page's SquishWeatherNow (webgame/app/bridge.js).</summary>
        public Func<string> WeatherNow;

        /// <summary>seasonNow: (2026-11-21, webgame/patches.mjs) the app's weather first; else Dec-Feb snowy, May-Sep
        /// sunny, else rainy.</summary>
        public string SeasonNow()
        {
            var w = WeatherNow?.Invoke(); if (w == "sunny" || w == "rainy" || w == "snowy") return w;
            int mo = Month(); return mo == 11 || mo <= 1 ? "snowy" : mo >= 4 && mo <= 8 ? "sunny" : "rainy";
        }

        public string MapHint => Carry != null ? Carry.Name + " is coming with you" : "Tap a place to go there";

        string _mapKey; JObj _mapVals; List<object> _mapOpen; JObj _mapB0;
        /// <summary>mapVals, from the draw host (null: no engine).</summary>
        public JObj MapVals()
        {
            var key = MapState();
            if (key == _mapKey) return _mapVals;
            _mapKey = key;
            _mapVals = MapEval(key);
            return _mapVals;
        }
        // ---- (2026-11-30) the map's values without waiting for them: the rooms' shells (their walls' colours, drawn by the
        // engine the first time) and the engine's own ~30-90 ms, on another thread while the frames go on
        /// <summary>The open rooms and their colours are read (MapRooms).</summary>
        public bool MapRoomsKnown => !Map || (_mapOpen != null && _mapB0 != null);
        /// <summary>Reads them: on another thread while nothing touches the save or the simulation (HouseScreen).</summary>
        public void MapRooms()
        {
            var open = new List<object>(); var b0 = new JObj(); var rm = new RoomModel(S);
            foreach (var rk in S.D.RKeys) if (S.IsOpen(rk)) { open.Add(rk); var sh = rm.ShellOf(rk); b0[rk] = sh?.Obj("P")?["b0"]; }
            _mapOpen = open; _mapB0 = b0;
        }
        sealed class MapGot { public string Key; public JObj Vals; }
        volatile MapGot _mapGot; string _mapAsked;
        /// <summary>The newest values there are (null: none yet), the newer ones asked for `elsewhere` when they differ.</summary>
        public JObj MapValsSoon(Action<Action> elsewhere)
        {
            var key = MapState();
            var got = _mapGot;
            if (got != null) { _mapGot = null; _mapAsked = null; _mapKey = got.Key; _mapVals = got.Vals; }
            if (key != _mapKey && _mapAsked == null)
            {
                _mapAsked = key;
                elsewhere(() => { JObj v = null; try { v = MapEval(key); } catch (Exception) { } _mapGot = new MapGot { Key = key, Vals = v }; });
            }
            return _mapVals;
        }
        /// <summary>The engine gave none for the map as it stands.</summary>
        public bool MapFailed => _mapVals == null && _mapKey != null && _mapAsked == null && _mapGot == null;

        string MapState()
        {
            var st = new JObj { ["lvl"] = (double)S.Level, ["cur"] = S.Cur, ["season"] = SeasonNow(), ["mapHov"] = MapHov, ["mapGo"] = MapGo, ["mapIn"] = MapIn };
            // (2026-11-29) the open rooms and their walls' colours read once while the map is up (each room's shell key
            // made every frame before): nothing can open a room or renovate one under the map, the house stands still
            var open = Map ? _mapOpen : null; var b0 = Map ? _mapB0 : null;
            if (open == null || b0 == null)
            {
                open = new List<object>(); b0 = new JObj(); var rm = new RoomModel(S);
                foreach (var rk in S.D.RKeys) if (S.IsOpen(rk)) { open.Add(rk); var sh = rm.ShellOf(rk); b0[rk] = sh?.Obj("P")?["b0"]; }
                if (Map) { _mapOpen = open; _mapB0 = b0; }
            }
            st["open"] = open; st["b0"] = b0;
            var cs = new List<object>();
            foreach (var c in Cs) { var N = new JObj(); foreach (var k in NeedKeys) N[k] = c.N.TryGetValue(k, out var v) ? v : 0; cs.Add(new JObj { ["key"] = c.Key, ["name"] = c.Name, ["room"] = c.Room, ["N"] = N, ["id"] = (double)c.Id }); }
            st["cs"] = cs;
            return HouseJson.Stringify(st);
        }
        JObj MapEval(string key)
        {
            JObj vals;
            try { var s = HouseDraw.Eval?.Invoke("__house.map(" + HouseJson.Stringify(key) + ")"); vals = s == null ? null : HouseJson.Parse(s) as JObj; }
            catch (Exception) { vals = null; }
            // PERF 2026-11-20 (webgame/patches.mjs mapVals hv): on a touch screen a room on the map doesn't light up when
            // touched or picked (no glow, its label not grown, its pill cream); a mouse hovering still lights it
            if (HoverNone && vals?.Arr("mapTiles") is List<object> tl)
                foreach (var o in tl) if (o is JObj t) { t["glow"] = 0.0; t["sc"] = 1.0; t["sbg"] = "#fff6e2"; }
            // (2027-01-01) a locked room's label says the app's level, or "Coming soon" (the page's script has its own levels)
            if (!HouseData.PageLevels && vals?.Arr("mapTiles") is List<object> tls)
                foreach (var o in tls) if (o is JObj t && t.Truthy("locked") && S.D.Room(t.Str("id")) is JObj R) t["lockTxt"] = Screens.Unlocks.Label((int)R.Num("unlock"));
            return vals;
        }
        /// <summary>The screen has no hover (a phone: CSS (hover: none)); set by the house screen.</summary>
        public static bool HoverNone;

        // ---- the picture: the template filled in, as SVG text ----
        static HouseTemplate _mapTpl;
        /// <summary>The map's &lt;svg&gt; for these values (the trees and bushes in their groups; events and hints dropped).</summary>
        public static string MapSvg(string template, JObj vals) => MapSvg(template, vals, FrozenAt);
        /// <summary>The map's markup with its SMIL at `at` s (null: as the template writes it, the animations left in).</summary>
        public static string MapSvg(string template, JObj vals, double? at)
        {
            if (_mapTpl == null)
            {
                var t = template.Replace("ref=\"{{ natBRef }}\"", "data-nat=\"B\"").Replace("ref=\"{{ natFRef }}\"", "data-nat=\"F\"");
                int i = t.IndexOf("<svg", StringComparison.Ordinal); _mapTpl = new HouseTemplate(i > 0 ? t.Substring(i) : t);
            }
            var nat = vals.Obj("mx")?.Obj("nat");
            var sb = new StringBuilder();
            foreach (var d in _mapTpl.Render(vals)) Write(sb, d, nat);
            var svg = sb.ToString();
            if (at == null || svg.IndexOf("<animate", StringComparison.Ordinal) < 0) return svg;
            // the app's map stands still: menu.js pauses its SMIL (pauseAnimations) at the first 120 ms tick after it
            // opens, and bakes that frame into a picture. Its animated values at that moment (the clouds and the rain
            // cloud where their translate puts them, the snow, the waves), not the bare attributes the animations move
            var outSb = new StringBuilder();
            foreach (var n in Smil.Parse(svg)) Smil.Write(n, outSb, at.Value);
            return outSb.ToString();
        }
        /// <summary>The moment the map is frozen at (s after it opens: the pause comes within 120 ms).</summary>
        public const double FrozenAt = 0.06;

        static readonly HashSet<string> Void = new HashSet<string> { "stop", "path", "rect", "circle", "ellipse", "line", "polyline", "polygon", "use", "image", "animate", "animateTransform", "animateMotion", "set", "feGaussianBlur", "feOffset", "feBlend", "feColorMatrix", "feFlood", "feComposite", "feMerge", "feMergeNode" };
        static void Write(StringBuilder sb, Dom d, JObj nat)
        {
            if (d.Tag == "#text") { sb.Append(Esc(d.Text)); return; }
            if (d.Tag.StartsWith("#") || d.Tag == "!--") return;
            sb.Append('<').Append(d.Tag);
            foreach (var a in d.Attrs)
            {
                if (a.Key.StartsWith("on") || a.Key.StartsWith("hint-") || a.Key == "data-nat" || a.Key == "ref") continue;
                sb.Append(' ').Append(a.Key).Append("=\"").Append(Esc(a.Value ?? "")).Append('"');
            }
            var nk = d["data-nat"];
            if (d.Children.Count == 0 && nk == null && Void.Contains(d.Tag)) { sb.Append("/>"); return; }
            sb.Append('>');
            if (nk != null && nat != null) sb.Append(nat.Str(nk) ?? "");
            foreach (var c in d.Children) Write(sb, c, nat);
            sb.Append("</").Append(d.Tag).Append('>');
        }
        static string Esc(string s) => s.Replace("&", "&amp;").Replace("<", "&lt;").Replace("\"", "&quot;");
    }
}
