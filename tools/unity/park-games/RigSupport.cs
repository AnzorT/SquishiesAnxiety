// The squishies' live rigs off Unity, as ScreenHost / SlotCreature give them in the app (tools/unity/bath-test does the
// same): the rig booted from Resources/Rig/files.bytes, each RigSlot piece mounted once, its move and ext channels sent
// when their numbers change, and its frame's markup drawn into the shot.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;
using SquishSquad.Ui.Screens;

public static partial class Program
{
    static bool _rigBooted;
    public static void BootRig()
    {
        if (_rigBooted) return;
        using (var gz = new System.IO.Compression.GZipStream(File.OpenRead(Res("Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress))
        {
            var bundle = System.Text.Json.Nodes.JsonNode.Parse(gz).AsObject();
            if (!RigHost.Boot(p => bundle.TryGetPropertyValue(p, out var v) && v != null ? v.GetValue<string>() : null)) throw new Exception(string.Join("\n", RigHost.BootErrors));
        }
        RigHost.Unguard();
        _rigBooted = true;
    }

    sealed class MountedRig { public int Id; public string Key; public int Move = -1, Ext = -1; }
    static readonly Dictionary<string, MountedRig> _rigs = new Dictionary<string, MountedRig>();
    public static void SyncRigs(List<ScreenPiece> pieces)
    {
        foreach (var p in pieces)
        {
            if (p.Rig == null) continue;
            BootRig();
            if (!_rigs.TryGetValue(p.Id, out var m) || m.Key != p.Rig.Key)
            {
                m = new MountedRig { Id = RigHost.Mount(p.Rig.Key), Key = p.Rig.Key };
                _rigs[p.Id] = m;
                for (int i = 0; i < 10; i++) RigHost.Frame(16);
            }
            p.Rig.Mounted = m.Id;
            if (m.Move != p.Rig.MoveSeq) { m.Move = p.Rig.MoveSeq; RigHost.Native("playMove", m.Id, m.Key, p.Rig.Move); }
            if (m.Ext != p.Rig.ExtSeq) { m.Ext = p.Rig.ExtSeq; RigHost.Ext(m.Id, p.Rig.Ext); }
        }
    }
    public static void RigFrames(double ms) { if (_rigBooted) RigHost.Frame(ms); }

    /// <summary>A rig piece's markup: its frame in its 0-100 box, under the piece's transform.</summary>
    static string RigBody(ScreenPiece p)
    {
        if (!_rigs.TryGetValue(p.Id, out var r)) return null;
        var creature = RigHost.Svg(r.Id);
        int a0 = creature.IndexOf('>') + 1, b0 = creature.LastIndexOf("</svg>", StringComparison.Ordinal);
        var vbm = Regex.Match(creature.Substring(0, a0), "viewBox=\"([^\"]+)\"");
        string vb = vbm.Success ? vbm.Groups[1].Value : "0 0 100 100";
        var grain = Res("Creatures/grain-tile.png");
        var inner = creature.Substring(a0, b0 - a0).Replace("href=\"grain\"", "href=\"file://" + grain + "\"");
        return $"<svg x=\"0\" y=\"0\" width=\"100\" height=\"100\" viewBox=\"{vb}\" overflow=\"visible\">{inner}</svg>";
    }

    // ---- rigprobe <dir> <key>: the rig walking side-on, three-quarter, hugging, sad, in its 0-100 box with a grid
    static void RigProbe(string dir, string key)
    {
        BootRig();
        var walkJson = File.ReadAllText(Res("House/walk.json"));
        var hw = new SquishSquad.House.HouseWalk(walkJson);
        int id = RigHost.Mount(key);
        for (int i = 0; i < 20; i++) RigHost.Frame(16);
        var st = new SquishSquad.House.HouseWalk.State();
        var E = new Dictionary<string, double>();
        var sb = new StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"1200\" height=\"900\" viewBox=\"0 0 600 450\" style=\"background:#fff\">");
        void Cell(int n, string label)
        {
            var creature = RigHost.Svg(id);
            int a0 = creature.IndexOf('>') + 1, b0 = creature.LastIndexOf("</svg>", StringComparison.Ordinal);
            var vbm = Regex.Match(creature.Substring(0, a0), "viewBox=\"([^\"]+)\"");
            double x = (n % 6) * 100, y = (n / 6) * 150;
            sb.Append($"<g transform=\"translate({x} {y})\"><rect width=\"100\" height=\"100\" fill=\"none\" stroke=\"#ccc\" stroke-width=\".3\"/><line x1=\"0\" y1=\"93\" x2=\"100\" y2=\"93\" stroke=\"red\" stroke-width=\".3\"/>");
            sb.Append($"<svg width=\"100\" height=\"100\" viewBox=\"{(vbm.Success ? vbm.Groups[1].Value : "0 0 100 100")}\" overflow=\"visible\">{creature.Substring(a0, b0 - a0)}</svg>");
            sb.Append($"<text x=\"50\" y=\"112\" font-size=\"7\" text-anchor=\"middle\">{label}</text></g>");
        }
        void Walk(double spin, double secs, double dt = 1 / 60.0)
        {
            for (double t = 0; t < secs; t += dt) { foreach (var k in new List<string>(E.Keys)) E[k] = 0; hw.Step(key, st, E, 1, dt, 1, spin); E["spin"] = spin; RigHost.Ext(id, E); RigHost.Frame(dt * 1000); }
        }
        Cell(0, "rest");
        Walk(90, 0.5); Cell(1, "walk right a"); Walk(90, 0.12); Cell(2, "walk right b"); Walk(90, 0.12); Cell(3, "walk right c");
        Walk(-90, 0.5); Cell(4, "walk left"); Walk(45, 0.5); Cell(5, "walk 3/4");
        RigHost.Native("playMove", id, key, "park_hug");
        E.Clear(); E["armR"] = 85; E["armL"] = 30; E["hap"] = 1; E["smile"] = 1; RigHost.Ext(id, E); for (int i = 0; i < 40; i++) RigHost.Frame(16); Cell(6, "armR85 armL30");
        E["armR"] = 110; E["armL"] = 45; RigHost.Ext(id, E); for (int i = 0; i < 40; i++) RigHost.Frame(16); Cell(7, "armR110 armL45");
        E["armR"] = 130; E["armL"] = 60; E["spin"] = 12; RigHost.Ext(id, E); for (int i = 0; i < 40; i++) RigHost.Frame(16); Cell(8, "armR130 armL60 spin12");
        RigHost.Native("playMove", id, key, "idle");
        E.Clear(); E["armL"] = 150; E["armR"] = 150; RigHost.Ext(id, E); for (int i = 0; i < 40; i++) RigHost.Frame(16); Cell(8, "idle arms150");
        RigHost.Native("playMove", id, key, "idle");
        E.Clear(); E["frown"] = 0.6; E["smile"] = -0.6; E["hap"] = -0.4; E["teary"] = 1; RigHost.Ext(id, E); for (int i = 0; i < 20; i++) RigHost.Frame(16); Cell(12, "worried");
        E.Clear(); RigHost.Ext(id, E); RigHost.Native("playMove", id, key, "happy"); for (int i = 0; i < 30; i++) RigHost.Frame(16); Cell(9, "happy move");
        RigHost.Native("playMove", id, key, "sob"); for (int i = 0; i < 40; i++) RigHost.Frame(16); Cell(10, "sob move");
        RigHost.Native("playMove", id, key, "surprised"); for (int i = 0; i < 12; i++) RigHost.Frame(16); Cell(11, "surprised");
        sb.Append("</svg>");
        File.WriteAllText(Path.Combine(dir, "probe-" + key + ".svg"), sb.ToString());
    }

    /// <summary>Each park squishy's body box at rest in its rig's 0-100 box (native-host.js restBox), as a C# table for
    /// Games/Park/ParkRigBoxes.cs.</summary>
    /// <summary>Each creature's head asleep (Seesaw Snooze's nightcaps): the rig's own points with park_sleep played, in its
    /// 0-100 box: the top of its head, its eyes and its ears. Printed as the table Games/Park/ParkRigHeads.cs.</summary>
    static void RigHeads()
    {
        BootRig();
        var sb = new StringBuilder();
        var r = new double[SquishSquad.Games.Bath.BathRigPoints.Count * 2];
        foreach (var k in SquishSquad.Games.Park.ParkRoster.Keys)
        {
            int id = RigHost.Mount(k);
            for (int i = 0; i < 12; i++) RigHost.Frame(16);
            RigHost.Native("playMove", id, k, "park_sleep");
            for (int i = 0; i < 125; i++) RigHost.Frame(16);   // 2 s in: the head down, mid-breath
            if (SquishSquad.Games.Bath.BathRigPoints.Read(id, r))
                sb.Append($"            [\"{k}\"] = ({F(r[10])}, {F(r[11])}, {F(r[0])}, {F(r[1])}, {F(r[2])}, {F(r[3])}, {F(r[6])}, {F(r[7])}, {F(r[8])}, {F(r[9])}),\n");
            else Console.Error.WriteLine("no points: " + k);
            RigHost.Unmount(id);
        }
        Console.Write(sb.ToString());
    }
    static void RigBoxes(string[] args)
    {
        BootRig();
        var sb = new StringBuilder();
        var r = new double[4];
        // (or only the creatures named)
        foreach (var k in args.Length > 1 ? args[1..] : SquishSquad.Games.Park.ParkRoster.Keys)
        {
            int id = RigHost.Mount(k);
            for (int i = 0; i < 12; i++) RigHost.Frame(16);
            if (SquishSquad.Games.Bath.BathRigPoints.Rest(id, r)) sb.Append($"            [\"{k}\"] = ({F(r[0])}, {F(r[1])}, {F(r[2])}, {F(r[3])}),\n");
            else Console.Error.WriteLine("no rest box: " + k);
            RigHost.Unmount(id);
        }
        Console.Write(sb.ToString());
    }
}
