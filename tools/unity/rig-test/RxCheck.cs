// `rxcheck`: JsRegExp's hand path tokenizer and its test() against the plain .NET regex, over random strings and every
// path in the rig scripts (round 6)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;

static partial class Program
{
    static int RxCheck(string[] args)
    {
        var rnd = new Random(7);
        var lines = new List<string>();
        const string abc = "0123456789..--eeEMLQCZz ,+x\n";
        for (int i = 0; i < 400000; i++) { var c = new char[rnd.Next(0, 14)]; for (int k = 0; k < c.Length; k++) c[k] = abc[rnd.Next(abc.Length)]; lines.Add(new string(c)); }
        int random = lines.Count;
        foreach (var f in Directory.GetFiles(Path.Combine(Directory.GetCurrentDirectory(), "../../../webgame/test/out/unity-webgame"), "rive*.js"))
            foreach (Match m in Regex.Matches(File.ReadAllText(f), "'([Mm][^']{4,})'")) lines.Add(m.Groups[1].Value);
        var tok = JsRegExp.Compile("[a-zA-Z]|-?\\d*\\.?\\d+(?:e-?\\d+)?", "g");
        long tokens = 0; int bad = 0;
        foreach (var s in lines)
        {
            var want = tok.Matches(s).Select(m => m.Value).ToArray();
            var got = JsRegExp.PathTokenArray(s).O as JsArray;
            int n = got?.Len ?? 0; tokens += want.Length;
            bool ok = n == want.Length; for (int i = 0; ok && i < n; i++) ok = Rt.ToStr(got.Get(i.ToString())) == want[i];
            if (!ok && bad++ < 5) Console.WriteLine("tokens differ: " + s);
        }
        var names = new List<string> { "", "poke", "poke_1", "pokey", "hold", "holds", "hold_a", "bath_duck", "bath_", "hf3", "hf12", "hf3x", "dance", "dance2", "sleep", "é", "1 2", "M" };
        names.AddRange(lines.Take(3000)); names.AddRange(names.Take(500));
        int tests = 0;
        foreach (var src in new[] { "[a-zA-Z]", "^(poke|hold)(_|$)", "^bath_", "^hf\\d+$", "dance", "^eat_" })
            foreach (var flags in new[] { "", "i" })
                foreach (var s in names) { tests++; var rx = JsRegExp.Compile(src, flags); if (new JsRegExp(rx, src, flags).Test(s) != rx.Match(s).Success && bad++ < 10) Console.WriteLine($"test differs: /{src}/{flags} on {s}"); }
        Console.WriteLine($"{random} random strings + {lines.Count - random} paths of the rigs, {tokens} tokens, {tests} tests: {bad} differ");
        return bad == 0 ? 0 : 1;
    }
}
