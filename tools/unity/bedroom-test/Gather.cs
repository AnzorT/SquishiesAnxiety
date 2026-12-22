// The house's GATHER THE SQUAD page (House/View/HouseGatherView.cs) off Unity: its taps checked, its moments drawn as
// SVGs (<dir>/f-NNNN.svg, for frames.mjs) at the A15's size and at a 16:9 phone's.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SquishSquad.House.View;

static partial class Program
{
    static int GatherShots(string dir)
    {
        Directory.CreateDirectory(dir);
        var chars = JsonDocument.Parse(File.ReadAllText(Path.Combine(Res, "Characters/characters.json"))).RootElement;
        var aspect = chars.GetProperty("stills").EnumerateArray().ToDictionary(q => q.GetProperty("key").GetString(), q => q.GetProperty("still").GetProperty("size")[0].GetSingle() / q.GetProperty("still").GetProperty("size")[1].GetSingle());
        var names = chars.GetProperty("roster").EnumerateArray().ToDictionary(q => q.GetProperty("key").GetString(), q => q.GetProperty("name").GetString());
        var keys = names.Keys.Take(44).ToList();
        string[] ids = { "living", "kitchen", "bathroom", "bedroom", "backyard", "dance", "movie", "beach" }, nm = { "Living Room", "Kitchen", "Bathroom", "Bedroom", "Backyard", "Dance Room", "Movie Room", "Beach" }; int[] lv = { 1, 2, 4, 6, 8, 11, 12, 30 };
        int bad = 0, n = 0; void Check(bool ok, string what) { if (!ok) bad++; Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); }
        foreach (float w in new[] { 832f, 683f })
        {
            const float h = 384; double now = 1000; string sent = null; bool back = false;
            var rooms = new Dictionary<string, string> { [keys[0]] = "living", [keys[1]] = "living", [keys[2]] = "kitchen", [keys[3]] = "bedroom" };
            var v = new HouseGatherView(w, h, keys, ids.Select((id, i) => new HouseGatherView.Place { Id = id, Name = nm[i], Level = lv[i], Open = lv[i] <= 12 }).ToList(), "living", () => now)
            {
                NameOf = k => names[k], AspectOf = k => aspect[k], RoomOf = k => rooms.TryGetValue(k, out var r) ? r : null, OnBack = () => back = true,
                Send = (p, to) => { sent = p.Count + " " + to; foreach (var k in p) rooms[k] = to; return null; }, MoveOut = (p, to) => { foreach (var k in p) rooms.Remove(k); return null; },
            };
            void Run(int f) { for (int i = 0; i < f; i++) { now += 16.7; v.Pieces(); } }
            void Shot() { File.WriteAllText(Path.Combine(dir, $"f-{n++:0000}.svg"), Compose(v.Pieces(), w, h, "#c27c40")); }
            void Tap(float x, float y) { v.Down(x, y); Run(3); v.Up(x, y); Run(2); }
            float pu = Math.Min(w / 683f, h / 384f), bar = h - 92 * pu;
            int first = v.Pieces().Count(p => p.Id.StartsWith("gth tile")); Check(first <= 2, $"{w}: {first} cards drawn in the first frame"); Run(20);
            Tap(60 * pu, 110 * pu); Tap(160 * pu, 110 * pu); Check(v.Picked.Count == 2, "two cards tapped: picked"); Shot();
            v.Down(400, 150); v.Move(300, 150); v.Move(200, 150); v.Up(200, 150); Run(40); Check(v.Picked.Count == 2, "dragged: nothing picked"); Shot();
            Tap(w - 50 * pu, 29 * pu); Check(v.Picked.Count == 0, "NONE"); Tap(w - 50 * pu, 29 * pu); Check(v.Picked.Count == 30 && rooms.Keys.All(v.Picked.Contains), "ALL: 30, those living here among them");
            float pw = (w - 172 * pu - 26 * pu - 21 * pu) / 4;
            Tap(14 * pu + 3.5f * pw + 21 * pu, bar + 60 * pu); Check(v.To == "living", "the locked beach: not picked"); Shot();
            Tap(14 * pu + 1.5f * pw + 7 * pu, bar + 60 * pu); Check(v.To == "dance", "the Dance Room picked");
            Tap(w - 90 * pu, bar + 60 * pu); Check(sent == "30 dance", "SEND: " + sent); now += 3000; Shot();
            Tap(w - 90 * pu, bar + 20 * pu); Check(rooms.Count == 0, "MOVE OUT"); Tap(30 * pu, 30 * pu); Check(back, "back");
        }
        Console.WriteLine(bad == 0 ? "gather page: all ok" : $"gather page: {bad} failed"); return bad;
    }
}
