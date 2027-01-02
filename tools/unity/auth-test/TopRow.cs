// The menu's top row before and after its re-spacing (2026-12-19, the user: "put the settings button more to the right
// side and the cribfluf button more to the left side top both, and then also move the rest so that the padding between
// each buttons are the same"): the tabs, the pills and the orbs placed as MenuView.Hud.cs (HudPieces) places them, then
// (before) and now, drawn from the Unity code (HudArt's pills and orbs; the tabs and the trophy are the exported
// pictures) over the reference menu (unity/Reference/menu-a15.png) with its own top row painted out (<dir>/bare.png,
// made by the python lines printed when it's missing).
//   dotnet run -c Release --project tools/unity/auth-test -- toprow <dir>   -> <dir>/toprow-before.png, toprow-after.png,
//   toprow-level1.png (2027-01-02: Cribfluf locked, the daily orb not there yet)
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using SquishSquad.Menu;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;

static class TopRow
{
    const float Dpr = 2.8125f;
    static string F(double v) => UiSvg.F(v);

    public static int Run(string dir)
    {
        Directory.CreateDirectory(dir);
        var bare = Path.Combine(dir, "bare.png");
        if (!File.Exists(bare)) { Console.WriteLine($"no {bare}: the reference menu with its top row painted out"); return 1; }
        var layout = JsonDocument.Parse(File.ReadAllText(Program.Res("Menu/menu.json"))).RootElement;
        var ht = layout.GetProperty("hudText");
        float hudW = (float)ht.GetProperty("hudWidth").GetDouble(), k = (float)ht.GetProperty("k").GetDouble(), u = k * Dpr;
        float[] R(JsonElement e) { var a = new float[e.GetArrayLength()]; for (int i = 0; i < a.Length; i++) a[i] = (float)e[i].GetDouble(); return a; }
        var hud = new Dictionary<string, (float[] rect, float[] hit, string res)>();
        foreach (var p in layout.GetProperty("hud").EnumerateArray())
            hud[p.GetProperty("id").GetString()] = (R(p.GetProperty("rect")), R(p.GetProperty("hit")), p.TryGetProperty("res", out var r) && r.ValueKind == JsonValueKind.String ? r.GetString() : null);
        var refPills = new Dictionary<string, float[]>();
        foreach (var p in ht.GetProperty("pills").EnumerateArray()) refPills[p.GetProperty("id").GetString()] = R(p.GetProperty("pill"));
        string coins = "100", gems = "600";
        foreach (int shot in new[] { 0, 1, 2 })
        {
            bool after = shot > 0, first = shot == 2;
            // where each goes (reference px: its dx; the pills' x in HUD px)
            var dx = new Dictionary<string, float>();
            float cx, gx, cw, gw, py;
            if (after)
            {
                // MenuView.HudPieces now: the gear RowEdge from the right, the daily orb and the trophy RowGap apart, the tabs
                // from RowEdge on the left RowGap apart; the pills: HudArt.PillRow
                float pitch = HudArt.OrbPitch * u, gearX = (hudW - HudArt.RowEdge - HudArt.OrbD) * u;
                dx["orb-settings"] = gearX - hud["orb-settings"].hit[0];
                dx["orb-daily"] = gearX - pitch - hud["orb-trophy"].hit[0];
                dx["orb-trophy"] = gearX - 2 * pitch - hud["orb-trophy"].hit[0];
                float x = HudArt.RowEdge * u;
                foreach (var t in new[] { "tab-home", "tab-characters", "tab-shop" }) { dx[t] = x - hud[t].hit[0]; x += hud[t].hit[2] + HudArt.RowGap * u; }
                (cx, cw, gx, gw, py) = HudArt.PillRow(hudW, coins, gems);
            }
            else
            {
                // before (2026-12-12 to 12-19): the gear where the export had it, the daily orb at the trophy's place and the
                // trophy one orb (40 + 10 + 7) left of it; the tabs where they were; the pills .mm-top's right 30 and its gaps
                // 7 plus the margins 10, 14, 26 (HudArt.PillRow then)
                float oldPitch = (40 + 10 + 7) * u;
                dx["orb-settings"] = 0; dx["orb-daily"] = 0; dx["orb-trophy"] = -oldPitch;
                foreach (var t in new[] { "tab-home", "tab-characters", "tab-shop" }) dx[t] = 0;
                var (_, cw0, _, gw0, y0) = HudArt.PillRow(hudW, coins, gems);
                float right = hudW - 30 - 40 - (10 + 7) - (40 + 10 + 7) - 40 - (14 + 7);
                gw = gw0; cw = cw0; py = y0; gx = right - gw; cx = gx - (26 + 7) - cw;
            }
            var pieces = new List<ScreenPiece>();
            void Pic(string id, string res, float rdx)
            {
                var (rect, _, _) = hud[id];
                var img = new UiSvg(rect[2] / Dpr, rect[3] / Dpr).Image("Menu/" + res, 0, 0, rect[2] / Dpr, rect[3] / Dpr);
                pieces.Add(new ScreenPiece { Id = id + (after ? "a" : "b"), Svg = img.Markup, W = img.W, H = img.H, Margin = 0 }.At((rect[0] + (float)Math.Round(rdx)) / Dpr, rect[1] / Dpr));
            }
            foreach (var t in new[] { "tab-home", "tab-characters", "tab-shop" }) if (!first || t != "tab-home") Pic(t, hud[t].res, dx[t]);
            if (first)
            {
                // MenuView.Hud.BuildLockedHome, and the trophy at the daily orb's place
                var hit = hud["tab-home"].hit;
                var tab = HudArt.LockedTab("CRIBFLUF", SquishSquad.Screens.Unlocks.House, hit[2] / u, hit[3] / u, k);
                pieces.Add(new ScreenPiece { Id = "locked", Svg = tab.Markup, W = tab.W, H = tab.H, Margin = HudArt.OrbPad * k }.At((hit[0] + dx["tab-home"]) / Dpr, hit[1] / Dpr));
                dx["orb-trophy"] = dx["orb-daily"];
            }
            Pic("orb-trophy", hud["orb-trophy"].res, dx["orb-trophy"]);
            // the gear and the daily orb: drawn (HudArt.Orb), their 40 x 40 box the piece's tap box
            foreach (var (id, icon, from) in new[] { ("orb-settings", HudArt.OrbIcons.Gear("og"), "orb-settings"), ("orb-daily", HudArt.OrbIcons.Daily("od"), "orb-trophy") })
            {
                if (first && id == "orb-daily") continue;
                var orb = HudArt.Orb(icon, k);
                var hit = hud[from].hit;
                pieces.Add(new ScreenPiece { Id = id, Svg = orb.Markup, W = orb.W, H = orb.H, Margin = HudArt.OrbPad * k }.At((hit[0] + dx[id]) / Dpr, hit[1] / Dpr));
            }
            // (2026-12-31) Invite friends' orb, one pitch under the gear; HOUSE DESIGN's beside it, under the daily challenges'
            if (after) foreach (var (id, icon, over) in new[] { ("orb-invite", HudArt.OrbIcons.Gift("oi"), "orb-settings"), ("orb-design", HudArt.OrbIcons.Design("oh"), "orb-daily") })
            {
                var orb = HudArt.Orb(icon, k);
                var hit = hud["orb-settings"].hit;
                float ox = hit[0] + dx["orb-settings"] - (over == "orb-daily" ? HudArt.OrbPitch * u : 0), oy = hit[1] + HudArt.OrbPitch * u;
                pieces.Add(new ScreenPiece { Id = id, Svg = orb.Markup, W = orb.W, H = orb.H, Margin = HudArt.OrbPad * k }.At(ox / Dpr, oy / Dpr));
                Console.WriteLine($"{id}: centre {F(ox + hit[2] / 2)}, {F(oy + hit[3] / 2)} (reference px)");
            }
            foreach (var (id, text, x) in new[] { ("pill-coins", coins, cx), ("pill-gems", gems, gx) })
            {
                var pill = HudArt.Pill(text);
                pieces.Add(new ScreenPiece { Id = id, Svg = pill.Markup, W = pill.W, H = pill.H }.At(x * HudArt.K, py * HudArt.K));
                var (rect, _, res) = hud[id];
                float ix = x * HudArt.K * Dpr + (rect[0] - refPills[id][0]), iy = py * HudArt.K * Dpr + (rect[1] - refPills[id][1]);
                var img = new UiSvg(rect[2] / Dpr, rect[3] / Dpr).Image("Menu/" + res, 0, 0, rect[2] / Dpr, rect[3] / Dpr);
                pieces.Add(new ScreenPiece { Id = id + "-icon", Svg = img.Markup, W = img.W, H = img.H }.At(ix / Dpr, iy / Dpr));
            }
            var svg = new StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"832\" height=\"384\" viewBox=\"0 0 832 384\">");
            svg.Append($"<image href=\"{bare.Substring(0, bare.Length - 4)}\" x=\"0\" y=\"0\" width=\"832\" height=\"384\"/>");
            var composed = Pieces.Compose(pieces, 832, 384);
            svg.Append(composed.Substring(composed.IndexOf('>') + 1).Replace("</svg>", ""));
            svg.Append("</svg>");
            var name = first ? "toprow-level1" : after ? "toprow-after" : "toprow-before";
            Png.Write(Path.Combine(dir, name + ".png"), 2340, 1080, Program.Draw(svg.ToString().Replace("width=\"832\" height=\"384\" viewBox", "width=\"2340\" height=\"1080\" viewBox"), 2340, 1080));
            Console.WriteLine($"{name}.png: tabs {F(hud["tab-home"].hit[0] + dx["tab-home"])} ... gear {F(hud["orb-settings"].hit[0] + dx["orb-settings"])} (reference px); pills at {F(cx)}, {F(gx)} HUD px");
        }
        return 0;
    }
}
