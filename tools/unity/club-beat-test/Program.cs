using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using SquishSquad.Creatures.Js;
using SquishSquad.Ui;

static partial class Program
{
    public static readonly string Repo = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../.."));
    public static string Res => Path.Combine(Repo, "unity/Assets/Resources");

    static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture; CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var opts = new System.Text.Json.JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Path.Combine(Res, "Fonts", n + ".json"));
        UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<UiFontData>(j, opts);
        string cmd = args.Length > 0 ? args[0] : "probe";
        switch (cmd)
        {
            case "probe": return RigThread.Run(() => Probe());
            case "studio": return RigThread.Run(() => Studio(args.Length > 1 ? args[1] : "out/studio"));
            case "shots": return RigThread.Run(() => Shots(args.Length > 1 ? args[1] : "out/shots"));
            case "video": return RigThread.Run(() => Video(args[1], args.Length > 2 ? double.Parse(args[2]) : 60));
            case "bake": return Bake(args.Length > 1 ? args[1] : "out/art");
            case "cells": return Cells();
            case "rules": return Rules();
            default: Console.WriteLine("probe | studio [dir] | shots [dir] | bake [dir] | cells"); return 2;
        }
    }

    static bool _booted;
    public static void BootRig()
    {
        if (_booted) return;
        using (var gz = new System.IO.Compression.GZipStream(File.OpenRead(Path.Combine(Res, "Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress))
        {
            var bundle = System.Text.Json.Nodes.JsonNode.Parse(gz).AsObject();
            if (!RigHost.Boot(p => bundle.TryGetPropertyValue(p, out var v) && v != null ? v.GetValue<string>() : null)) throw new Exception(string.Join("\n", RigHost.BootErrors));
        }
        RigHost.Unguard();
        _booted = true;
    }

    // a few cells of a few squishies' sheets as the studio makes them (no clock frames: as on the phone), with the feet the
    // scene's shapes give; studio.mjs draws them in Chrome and reads the feet from the pixels (the sketch's footOf)
    static int Studio(string dir)
    {
        BootRig();
        Directory.CreateDirectory(dir);
        var feet = new System.Text.StringBuilder("{");
        foreach (var k in new[] { "mittens", "biscuit", "quill", "nimbo", "frybo", "bao" })
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int id = SquishSquad.Games.Club.Beat.BeatStudio.Mount(k);
            double mount = sw.Elapsed.TotalMilliseconds;
            foreach (var (kind, cells) in new[] { (SquishSquad.Games.Club.Beat.BeatKind.Dance, new[] { 0, 1, 26, 51, 76 }), (SquishSquad.Games.Club.Beat.BeatKind.Cheer, new[] { 0, 1, 7 }) })
                foreach (var i in cells)
                {
                    sw.Restart();
                    var m = SquishSquad.Games.Club.Beat.BeatStudio.Shoot(id, kind, i);
                    double shot = sw.Elapsed.TotalMilliseconds; sw.Restart();
                    int px = SquishSquad.Games.Club.Beat.BeatStudio.CellPx(kind);
                    var scene = SquishSquad.Vector.SvgScene.Compile(SquishSquad.Vector.SvgMarkup.Parse(m), px, px);
                    double foot = SquishSquad.Games.Club.Beat.BeatStudio.Foot(scene, px);
                    string name = $"{k}-{kind}-{i}";
                    File.WriteAllText(Path.Combine(dir, name + ".svg"), m);
                    feet.Append($"\"{name}\":{foot.ToString("0.0000", CultureInfo.InvariantCulture)},");
                    Console.WriteLine($"{name}: shoot {shot:0.0} ms, compile {sw.Elapsed.TotalMilliseconds:0.0} ms, {m.Length / 1024} KB, foot {foot:0.000}");
                }
            Console.WriteLine($"{k}: mount {mount:0} ms");
            SquishSquad.Games.Club.Beat.BeatStudio.Unmount(id);
        }
        File.WriteAllText(Path.Combine(dir, "feet.json"), feet.ToString().TrimEnd(',') + "}");
        return 0;
    }

    static int Probe()
    {
        BootRig();
        var st = Rt.Get(Rt.G("RiveRig"), "STATES");
        foreach (var m in new[] { "dance", "idle", "happy" })
        { var o = st.IsNullish ? default : Rt.Get(st, m); Console.WriteLine("dur " + m + " = " + (o.IsNullish ? "none" : Rt.ToStr(Rt.Get(o, "dur")) + " loop " + Rt.ToStr(Rt.Get(o, "loop")))); }
        foreach (var k in new[] { "mittens", "biscuit", "bao", "nimbo", "frybo", "quill" })
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int id = RigHost.Mount(k); RigHost.Fidgets(id, false); RigHost.Native("look", id, 3);
            for (int i = 0; i < 3; i++) RigHost.Frame(16);
            double mount = sw.Elapsed.TotalMilliseconds; sw.Restart();
            var c = Rt.Invoke(Rt.G("__native"), "ctl", id);
            int len = 0;
            for (int i = 0; i < 40; i++) { Rt.Invoke(c, "_pose", "dance", i * 250.0); len += RigHost.Svg(id).Length; }
            Console.WriteLine($"{k}: mount {mount:0} ms, 40 poses+svg {sw.Elapsed.TotalMilliseconds:0} ms, svg ~{len / 40} chars");
            RigHost.Unmount(id);
        }
        return 0;
    }
}
