// The creatures that are in the game (2026-12-24, the user: only Snack Shack, Fruits and Pet Shop), for the tools that
// draw pictures the app ships (the new-difficulty cards' screenshots: the twistshots modes): no other group's creature in
// them, as Screens/RosterConfig keeps them out of the games themselves. Another group released: add it here, draw again.
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

static class InGame
{
    static readonly HashSet<string> Groups = new HashSet<string> { "snack", "fruit", "pet" };
    static HashSet<string> _keys, _ids;
    static void Load()
    {
        if (_keys != null) return;
        _keys = new HashSet<string>(); _ids = new HashSet<string>();
        using var j = JsonDocument.Parse(File.ReadAllText(Program.Res("Shop/shop.json")));
        foreach (var c in j.RootElement.GetProperty("roster").EnumerateArray())
        {
            string id = c.GetProperty("id").ToString(), key = c.GetProperty("key").GetString();
            if (!Groups.Contains(c.GetProperty("set").GetString()) || id == "15") continue;   // (15: Prickle, retired)
            _keys.Add(key); _ids.Add(id);
        }
    }
    public static bool Key(string key) { Load(); return _keys.Contains(key); }
    public static bool Id(string id) { Load(); return _ids.Contains(id); }
}
