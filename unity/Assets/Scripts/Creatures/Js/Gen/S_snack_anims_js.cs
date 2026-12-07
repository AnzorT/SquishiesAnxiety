// snack-anims.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_snack_anims_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(37);
_mc = NewMC(526);
_sh = new Shape[467];
_ln = new string[][] {
new string[] { "hyaw" },
new string[] { "hyaw" },
new string[] { "lx" },
new string[] { "turn", "sq", "tilt" },
new string[] { "turn", "sq", "tilt" },
new string[] { "turn", "sq", "tilt" },
new string[] { "bend", "armL", "armR" },
new string[] { "bend", "armL", "armR" },
new string[] { "lean" },
new string[] { "lx", "hyaw" },
new string[] { "soft", "stretch", "pawF" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s", "e" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "mallow", "bao", "dunkie", "frybo", "bunbun", "choco", "scoop", "boba", "chefbun" },
new string[] { "dur" },
new string[] { "hap", "smile", "open" },
new string[] { "sq", "lift", "armL", "armR", "wide" },
new string[] { "sq", "lift", "armL", "armR", "wide" },
new string[] { "wide", "hap", "smile" },
new string[] { "sq", "armL", "armR" },
new string[] { "sq", "lift", "armL", "armR", "wide", "open", "mw" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "wide", "open", "mw" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "smile" },
new string[] { "sq", "hap", "smile", "armL", "armR" },
new string[] { "sq", "armL", "armR", "close", "hap" },
new string[] { "open", "mw" },
new string[] { "sq", "armL", "armR", "close", "open", "mw" },
new string[] { "sq", "close", "hap", "smile" },
new string[] { "sq", "close" },
new string[] { "sq", "close" },
new string[] { "hap" },
new string[] { "sq", "smile" },
new string[] { "dur", "k" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "h", "ant", "up", "c", "arm", "chain", "ev" },
new string[] { "h", "ant", "up", "c", "arm", "ev" },
new string[] { "sq" },
new string[] { "lift", "sq" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "wide", "sq", "open" },
new string[] { "lx", "wide", "open", "hap", "smile", "armL", "armR" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "armL", "armR", "hap", "smile", "open" },
new string[] { "armL", "armR", "smile", "open" },
new string[] { "pitch", "ly", "lx" },
new string[] { "pitch", "ly", "lx", "hap", "smile" },
new string[] { "puff", "open", "mw", "sq" },
new string[] { "puff", "open", "mw", "sq" },
new string[] { "sq", "puff" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "puff" },
new string[] { "sq", "smile" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "tilt", "x", "lean" },
new string[] { "h", "ant", "up", "c", "arm", "ev" },
new string[] { "wide", "sq", "open", "mw" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "h", "ant", "up", "c", "arm", "x", "air", "fall", "ev" },
new string[] { "htilt" },
new string[] { "lx", "ly", "htilt" },
new string[] { "x", "lx", "ly", "htilt", "wide", "open", "mw", "hap", "smile" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "armL", "armR", "hap", "smile", "open" },
new string[] { "armL", "armR", "smile", "open" },
new string[] { "lx", "ly", "htilt", "hyaw" },
new string[] { "armR", "bend", "frown", "puff", "lx", "ly", "htilt", "hyaw" },
new string[] { "armR" },
new string[] { "armR" },
new string[] { "armR", "bend" },
new string[] { "frown", "puff" },
new string[] { "armL", "armR", "sq" },
new string[] { "armL", "armR", "sq", "hap", "smile" },
new string[] { "hap" },
new string[] { "sq", "lift", "smile" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "h", "ant", "up", "c", "arm", "chain", "air", "fall" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall", "ev" },
new string[] { "fw" },
new string[] { "fw" },
new string[] { "sq" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "wide", "sq", "earL", "earR", "open", "mw" },
new string[] { "earL", "earR", "wide" },
new string[] { "earL", "earR", "open", "mw" },
new string[] { "lx", "wide", "hap", "smile" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "sq", "hap", "armL", "armR", "earL", "earR", "fw" },
new string[] { "sq" },
new string[] { "sq", "earL", "earR", "armL", "armR", "fw", "smile", "open" },
new string[] { "sq", "earL", "earR" },
new string[] { "sq", "earL", "earR" },
new string[] { "sq", "earL", "earR", "armL", "armR", "hap", "smile", "open" },
new string[] { "sq", "close" },
new string[] { "P", "env", "head", "roll", "ear", "chest", "body" },
new string[] { "sq", "close" },
new string[] { "armL", "armR", "ly", "sq", "earL", "earR", "fw", "hap", "smile" },
new string[] { "armL", "armR", "earL", "earR", "fw" },
new string[] { "armL", "armR", "earL", "earR", "fw" },
new string[] { "armL", "armR", "ly", "sq" },
new string[] { "earL", "earR", "fw" },
new string[] { "sq", "earL", "earR" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "split" },
new string[] { "split" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall" },
new string[] { "fan", "tilt" },
new string[] { "sq" },
new string[] { "split", "lift", "sq" },
new string[] { "split", "lift", "sq" },
new string[] { "wide", "open", "mw", "sq" },
new string[] { "lx", "wide", "open", "mw", "hap", "smile" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "sq", "hap", "armL", "armR", "fan" },
new string[] { "sq" },
new string[] { "sq", "fan", "armL", "armR", "hap", "smile", "open" },
new string[] { "fan", "armL", "armR", "smile", "open" },
new string[] { "ly", "pitch" },
new string[] { "shuf" },
new string[] { "shuf" },
new string[] { "shuf" },
new string[] { "shuf" },
new string[] { "armL", "armR", "ly", "pitch", "hap", "smile" },
new string[] { "hLy", "hRy" },
new string[] { "hLy", "hRy" },
new string[] { "armL", "armR" },
new string[] { "fan" },
new string[] { "sq", "split", "smile" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "tw" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "tw" },
new string[] { "lift", "tw" },
new string[] { "wide", "open", "mw", "sq", "tw", "lift" },
new string[] { "melt", "sq", "frown", "wide", "open", "mw", "hap", "smile" },
new string[] { "melt", "sq", "wide", "frown" },
new string[] { "sq", "melt", "hap" },
new string[] { "sq" },
new string[] { "sq", "tw", "smile", "open" },
new string[] { "sq" },
new string[] { "sq", "melt", "tw", "hap", "smile", "open" },
new string[] { "melt", "sq", "close", "hap" },
new string[] { "wide", "close" },
new string[] { "P", "env", "head", "roll", "ear", "body" },
new string[] { "sq", "tw", "wide", "hap", "smile" },
new string[] { "melt", "sq", "tw" },
new string[] { "melt" },
new string[] { "melt", "sq", "tw" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "tilt", "x", "bend" },
new string[] { "chb" },
new string[] { "chb" },
new string[] { "chy" },
new string[] { "chy" },
new string[] { "sq" },
new string[] { "chy", "sq" },
new string[] { "chy", "sq" },
new string[] { "wide", "open", "mw", "sq" },
new string[] { "close" },
new string[] { "P", "env", "head", "roll", "ear", "body" },
new string[] { "close", "wide", "open", "mw", "hap", "smile" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "chy" },
new string[] { "sq", "chy", "armL", "armR", "hap", "smile", "open" },
new string[] { "armL", "armR", "smile", "open" },
new string[] { "lx", "ly", "pitch" },
new string[] { "chb", "htilt" },
new string[] { "chb", "htilt" },
new string[] { "pitch", "ly", "lx", "htilt", "hap", "smile" },
new string[] { "chy" },
new string[] { "chy" },
new string[] { "chb" },
new string[] { "sq", "chy" },
new string[] { "dur", "k" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "h", "ant", "up", "c", "arm", "chain" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "pop" },
new string[] { "pop", "swirl", "stw" },
new string[] { "pop", "swirl", "stw" },
new string[] { "sq", "pop" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "wide", "open", "mw", "sq", "sup", "pop" },
new string[] { "lx", "wide", "open", "mw", "hap", "smile" },
new string[] { "lx" },
new string[] { "sup", "pop", "wide" },
new string[] { "sq", "hap", "armL", "armR", "slurp" },
new string[] { "sq" },
new string[] { "sq", "pop", "armL", "armR", "smile", "open" },
new string[] { "sup", "sq" },
new string[] { "sq", "slurp", "sup", "pop", "hap", "smile", "open" },
new string[] { "puff", "sq" },
new string[] { "slurp", "mw", "open", "puff" },
new string[] { "slurp", "mw", "open" },
new string[] { "lx", "ly", "pitch" },
new string[] { "swirl" },
new string[] { "sq", "pitch", "ly", "lx", "hap", "smile", "swirl" },
new string[] { "slurp", "pop" },
new string[] { "sq", "sup", "pop" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "armR", "close" },
new string[] { "armR", "open", "mw", "puff" },
new string[] { "open", "mw", "puff" },
new string[] { "armR", "close" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq", "armL", "armR" },
new string[] { "wide", "open", "mw", "sq" },
new string[] { "armL", "armR", "htilt", "wide", "open", "mw", "hap", "smile" },
new string[] { "htilt", "armL", "armR" },
new string[] { "htilt", "armL", "armR" },
new string[] { "sq", "armL", "armR", "htilt" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "hap", "smile" },
new string[] { "sq", "hap", "smile" },
new string[] { "open", "tongue" },
new string[] { "open", "tongue" },
new string[] { "armR", "pitch", "ly" },
new string[] { "close", "htilt", "pitch" },
new string[] { "armR", "hap", "smile", "ly" },
new string[] { "armR", "open", "mw", "puff", "close", "htilt", "pitch" },
new string[] { "open", "mw", "puff" },
new string[] { "hap" },
new string[] { "sq", "smile" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "mallow", "bao", "dunkie", "frybo", "bunbun", "choco", "scoop", "boba", "chefbun" },
new string[] { "lx" },
new string[] { "smile", "hap" },
new string[] { "sq", "armL", "armR", "close" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq", "lift", "armL", "armR", "close", "wide" },
new string[] { "bend", "x", "htilt", "armL", "armR" },
new string[] { "sq", "lift", "armL", "armR", "wide" },
new string[] { "spin" },
new string[] { "spin", "armL", "armR" },
new string[] { "armL", "armR", "lx" },
new string[] { "sq", "lift", "armL", "armR", "close" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "sq", "armL", "armR", "close" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "sq", "armL", "armR", "close" },
new string[] { "sq", "wide" },
new string[] { "sq", "lift", "armL", "armR", "close", "wide" },
new string[] { "sq", "armL", "armR" },
new string[] { "tilt", "htilt" },
new string[] { "tilt", "htilt" },
new string[] { "h", "ant", "up", "c", "arm", "chain", "air", "fall", "ev" },
new string[] { "twist", "htilt", "bend", "armL", "armR" },
new string[] { "puff", "open", "mw", "close", "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "puff", "open", "mw", "close" },
new string[] { "puff", "sq", "lift", "close" },
new string[] { "sq", "bend", "x", "armL", "armR" },
new string[] { "bend", "x", "armL", "armR" },
new string[] { "h", "ant", "up", "c", "arm", "ev" },
new string[] { "stretch" },
new string[] { "smile" },
new string[] { "tilt", "footL" },
new string[] { "x", "tilt", "footL" },
new string[] { "tilt", "sq" },
new string[] { "tilt" },
new string[] { "x", "tilt", "lx" },
new string[] { "tilt", "footR" },
new string[] { "x", "tilt", "footR" },
new string[] { "twist", "sq", "armL", "armR" },
new string[] { "spin" },
new string[] { "spin", "lift", "twist", "sq" },
new string[] { "tilt", "lift", "cross" },
new string[] { "sq", "armL", "armR" },
new string[] { "x", "bend", "htilt", "armL", "armR" },
new string[] { "x", "bend", "htilt", "armL", "armR" },
new string[] { "sq", "pitch", "lift" },
new string[] { "sq", "pitch", "lift" },
new string[] { "P", "env", "head", "roll", "body", "chest" },
new string[] { "winkR" },
new string[] { "winkR", "smile" },
new string[] { "sq", "pitch", "lift" },
new string[] { "stretch" },
new string[] { "smile" },
new string[] { "earL", "earR", "sq", "lift", "armL", "armR" },
new string[] { "earL", "earR", "sq", "lift", "armL", "armR" },
new string[] { "earL", "earR", "sq" },
new string[] { "earL", "earR", "htilt", "tilt" },
new string[] { "earL", "earR", "htilt", "tilt", "armL", "armR" },
new string[] { "earL", "earR", "htilt", "tilt" },
new string[] { "earL", "earR", "htilt", "tilt", "lx", "armL", "armR" },
new string[] { "armL", "armR", "fw", "earL", "earR", "hap" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR", "fw", "earL", "earR", "hap" },
new string[] { "tilt", "earL", "earR", "lx", "sq" },
new string[] { "tilt", "x", "earL", "earR", "lift" },
new string[] { "tilt", "x", "earL", "earR", "lift" },
new string[] { "tilt", "sq" },
new string[] { "sq" },
new string[] { "P", "env", "head", "roll", "ear", "body", "chest" },
new string[] { "earL", "earR", "sq" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall", "ev" },
new string[] { "earL", "earR" },
new string[] { "stretch" },
new string[] { "smile" },
new string[] { "split", "sq", "tilt", "armL", "armR", "open" },
new string[] { "split", "sq", "tilt", "armL", "armR", "open", "hap" },
new string[] { "sq", "hap" },
new string[] { "fan", "htilt", "tilt" },
new string[] { "fan", "htilt", "tilt", "lx" },
new string[] { "fan", "htilt", "tilt" },
new string[] { "shuf", "sq" },
new string[] { "shuf", "sq" },
new string[] { "split" },
new string[] { "split" },
new string[] { "h", "ant", "up", "c", "arm", "spin", "air", "fall" },
new string[] { "sq", "lx" },
new string[] { "split", "sq" },
new string[] { "fan" },
new string[] { "fan" },
new string[] { "fan" },
new string[] { "winkR" },
new string[] { "winkR", "smile" },
new string[] { "stretch" },
new string[] { "smile" },
new string[] { "tilt", "armL", "armR" },
new string[] { "tilt", "armL", "armR" },
new string[] { "tilt", "armL", "armR", "lift" },
new string[] { "tilt", "armL", "armR", "lift" },
new string[] { "tw", "sq" },
new string[] { "tw", "sq" },
new string[] { "sq" },
new string[] { "tw", "sq" },
new string[] { "tw", "sq" },
new string[] { "melt", "sq", "close", "armL", "armR" },
new string[] { "bend", "x", "htilt" },
new string[] { "sq", "tw", "wide", "armL", "armR" },
new string[] { "sq", "tw" },
new string[] { "melt", "sq", "tw", "close", "wide", "armL", "armR" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "wrap" },
new string[] { "armL", "armR", "wide" },
new string[] { "wrap", "armL", "armR" },
new string[] { "blush", "wide", "lx" },
new string[] { "tilt", "armR", "winkR", "blush" },
new string[] { "tw", "winkR" },
new string[] { "tw", "tilt", "armR" },
new string[] { "stretch" },
new string[] { "smile" },
new string[] { "tilt", "armL", "armR", "chb", "htilt" },
new string[] { "tilt", "armL", "armR", "chb", "htilt", "lx" },
new string[] { "twist", "sq" },
new string[] { "spin" },
new string[] { "spin", "twist", "sq", "armL", "armR" },
new string[] { "tilt", "chb" },
new string[] { "tilt", "chb" },
new string[] { "tilt" },
new string[] { "armL", "armR" },
new string[] { "sq", "armL", "armR", "hap" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "spin" },
new string[] { "sq", "lift", "spin", "armL", "armR", "hap" },
new string[] { "chy", "ly", "pitch", "sq" },
new string[] { "chy", "ly", "pitch", "sq" },
new string[] { "ly", "close" },
new string[] { "P", "env", "head", "roll", "body" },
new string[] { "winkR" },
new string[] { "close", "winkR" },
new string[] { "stretch" },
new string[] { "smile" },
new string[] { "sq", "armL", "armR", "hap" },
new string[] { "lift", "sq", "pop", "swirl" },
new string[] { "lift", "sq", "pop", "swirl" },
new string[] { "lift", "sq", "pop", "swirl", "armL", "armR", "hap" },
new string[] { "sup", "ly" },
new string[] { "stw", "hyaw" },
new string[] { "sup", "stw", "hyaw", "lx", "ly" },
new string[] { "stw", "hyaw" },
new string[] { "sup", "pop", "sq", "open" },
new string[] { "slurp", "sup", "pop", "sq", "mw", "open" },
new string[] { "slurp", "mw", "sq" },
new string[] { "swirl", "lx" },
new string[] { "spin" },
new string[] { "spin", "swirl" },
new string[] { "pop", "sq", "tilt" },
new string[] { "pop", "sq", "tilt", "armL", "armR" },
new string[] { "armL", "armR", "pop" },
new string[] { "pop", "stw" },
new string[] { "pop", "stw" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall", "ev" },
new string[] { "stretch" },
new string[] { "smile" },
new string[] { "armL", "armR", "sq", "close" },
new string[] { "armL", "armR", "sq", "hap" },
new string[] { "sq", "close", "hap" },
new string[] { "sq", "pitch", "armL", "armR", "lx" },
new string[] { "lift" },
new string[] { "lift" },
new string[] { "sq", "armL", "armR" },
new string[] { "sq", "armL", "armR", "wide" },
new string[] { "sq" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "sq", "pitch", "wide", "armL", "armR" },
new string[] { "sq", "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR", "htilt", "lx", "ly" },
new string[] { "earL", "earR", "htilt", "lx", "ly" },
new string[] { "armR", "armL" },
new string[] { "armR", "twist" },
new string[] { "armR", "twist" },
new string[] { "armR", "armL", "twist" },
new string[] { "armR", "close", "open" },
new string[] { "armR", "open", "mw", "puff" },
new string[] { "open", "mw", "puff" },
new string[] { "armR", "close" },
new string[] { "pitch", "sq", "earL", "earR", "armL" },
new string[] { "pitch", "sq", "earL", "earR", "armL" },
new string[] { "stretch" },
new string[] { "mallow", "bao", "dunkie", "frybo", "bunbun", "choco", "scoop", "boba", "chefbun" },
new string[] { "natF", "KEYS" }
};
Call(Named(boot_32 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc57 = _mc;
IC[] _ic31 = _ic;
V R_8 = default;
V TL_9 = default;
V S_10 = default;
V hand_11 = default;
V both_12 = default;
V o_13 = default;
V NOHANDS_14 = default;
V jump_15 = default;
V shake_16 = default;
V swing_17 = default;
V steps_18 = default;
V jelly_19 = default;
V land_20 = default;
V install_21 = default;
V KEYS_22 = default;
V natF_23 = default;
V CARDS_24 = default;
V para_25 = default;
V loopN_26 = default;
V blink2_27 = default;
V MOVES_28 = default;
V eyes_29 = default;
V DANCES_30 = default;
if (_self1.IsNullish) _self1 = GlobalV;
R_8 = GetC(GV("window", ref _ic31[0]), "RiveRig", ref _ic31[1]);
if ((((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "PETLIB", ref _ic31[2])))) || !(Truthy(GetC(GetC(R_8, "PETLIB", ref _ic31[3]), "install", ref _ic31[4])))) || !(Truthy(GetC(R_8, "SOFT", ref _ic31[5]))))) {
Call(GV("setTimeout", ref _ic31[6]), V.Undef, boot_32.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_8, "snackV", ref _ic31[7]))) {
return default;
}
SetC(R_8, "snackV", ((V)(1D)), ref _ic31[8]);
{ V _t33 = GetC(R_8, "PETLIB", ref _ic31[9]);
if (_t33.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t33));
{ V _t34 = Get(_t33, "TL");
TL_9 = _t34; }
{ V _t35 = Get(_t33, "S");
S_10 = _t35; }
{ V _t36 = Get(_t33, "hand");
hand_11 = _t36; }
{ V _t37 = Get(_t33, "both");
both_12 = _t37; }
{ V _t38 = Get(_t33, "o");
o_13 = _t38; }
{ V _t39 = Get(_t33, "NOHANDS");
NOHANDS_14 = _t39; }
{ V _t40 = Get(_t33, "jump");
jump_15 = _t40; }
{ V _t41 = Get(_t33, "shake");
shake_16 = _t41; }
{ V _t42 = Get(_t33, "swing");
swing_17 = _t42; }
{ V _t43 = Get(_t33, "steps");
steps_18 = _t43; }
{ V _t44 = Get(_t33, "jelly");
jelly_19 = _t44; }
{ V _t45 = Get(_t33, "land");
land_20 = _t45; }
{ V _t46 = Get(_t33, "install");
install_21 = _t46; } }
KEYS_22 = Arr(((V)("mallow")), ((V)("bao")), ((V)("dunkie")), ((V)("frybo")), ((V)("bunbun")), ((V)("choco")), ((V)("scoop")), ((V)("boba")), ((V)("chefbun")));
InvokeC(KEYS_22, "forEach", ref _mc57[1], Fn((V _arrowThis54, int _argc47, V k_53, V _a50, V _a51, V _a52, V[] _rest48) => {
MC[] _mc56 = _mc;
IC[] _ic55 = _ic;
return InvokeC(GetC(R_8, "SOFT", ref _ic55[10]), "add", ref _mc56[0], k_53);
}, 1, "", true));
natF_23 = Fn((V _arrowThis66, int _argc58, V k_64, V J_65, V _a62, V _a63, V[] _rest59) => {
MC[] _mc95 = _mc;
IC[] _ic74 = _ic;
V t_67 = default;
V dip_68 = default;
V bw_69 = default;
double lead_70 = 0;
V turn_71 = default;
V e_72 = default;
J_65 = (J_65 is var _t73 && Truthy(_t73) ? _t73 : NewObj(0).V);
t_67 = Call(TL_9, V.Undef);
dip_68 = (GetC(J_65, "dip", ref _ic74[12]).IsNullish ? ((V)(0.045)) : GetC(J_65, "dip", ref _ic74[11]));
bw_69 = (GetC(J_65, "bend", ref _ic74[14]).IsNullish ? ((V)(5D)) : GetC(J_65, "bend", ref _ic74[13]));
lead_70 = (0.18 * ToNum(k_64));
turn_71 = Fn((V _arrowThis86, int _argc75, V T_81, V from_82, V to_83, V d1_84, V[] _rest76) => {
MC[] _mc93 = _mc;
IC[] _ic94 = _ic;
V s_87 = default;
double dir_88 = 0;
double bendTo_89 = 0;
V e1_90 = default;
V e2_91 = default;
V d2_85 = default;
d2_85 = (_argc75 > 4 ? _rest76[0] : V.Undef);
s_87 = (((V)(Sign((ToNum(to_83) - ToNum(from_82))))) is var _t92 && Truthy(_t92) ? _t92 : ((V)(1D)));
dir_88 = Sign(ToNum(to_83));
bendTo_89 = (((dir_88 * ToNum(bw_69)) * System.Math.Abs(ToNum(to_83))) / 0.6);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_67, "at", ref _mc93[2], T_81), "to", ref _mc93[3], ((V)(110D)), Lit(ref _sh[2], _ln[2], ((V)((dir_88 * 0.9)))), ((V)("o"))), "e", ref _mc93[4], ((V)("blink"))), "to", ref _mc93[5], Add(d1_84, d2_85), Lit(ref _sh[1], _ln[1], ((V)(((dir_88 * lead_70) + (ToNum(s_87) * 0.04))))), ((V)("o"))), "to", ref _mc93[6], ((V)(420D)), Lit(ref _sh[0], _ln[0], ((V)(((dir_88 * lead_70) * 0.35)))), ((V)("io")));
e1_90 = GetC(t_67, "t", ref _ic94[15]);
InvokeC(InvokeC(InvokeC(InvokeC(t_67, "at", ref _mc93[7], Add(T_81, ((V)(150D)))), "to", ref _mc93[8], d1_84, Lit(ref _sh[5], _ln[5], ((V)((ToNum(Add(from_82, to_83)) / 2D))), dip_68, ((V)((ToNum(s_87) * 1.5)))), ((V)("i"))), "to", ref _mc93[9], d2_85, Lit(ref _sh[4], _ln[4], Add(to_83, ((V)((ToNum(s_87) * 0.07)))), ((V)(((-ToNum(dip_68)) * 0.5))), ((V)(((-ToNum(s_87)) * 0.8)))), ((V)("o"))), "to", ref _mc93[10], ((V)(330D)), Lit(ref _sh[3], _ln[3], to_83, ((V)(0D)), ((V)(0D))), ((V)("io")));
e2_91 = GetC(t_67, "t", ref _ic94[16]);
InvokeC(InvokeC(InvokeC(t_67, "at", ref _mc93[11], Add(T_81, ((V)(260D)))), "to", ref _mc93[12], Add(d1_84, d2_85), Lit(ref _sh[7], _ln[7], ((V)((bendTo_89 + (ToNum(s_87) * 1.5)))), ((V)((ToNum(s_87) * 8D))), ((V)(((-ToNum(s_87)) * 8D)))), ((V)("io"))), "to", ref _mc93[13], ((V)(380D)), Lit(ref _sh[6], _ln[6], ((V)(bendTo_89)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return ((V)(Max(ToNum(e1_90), ToNum(e2_91), ToNum(GetC(t_67, "t", ref _ic94[17])))));
return default;
}, 5, "", true);
InvokeC(t_67, "to", ref _mc95[14], ((V)(1D)), Lit(ref _sh[8], _ln[8], ((V)(0D))));
e_72 = Call(turn_71, V.Undef, ((V)(250D)), ((V)(0D)), ((V)(((-0.6) * ToNum(k_64)))), ((V)(170D)), ((V)(220D)));
e_72 = Call(turn_71, V.Undef, Add(e_72, ((V)(900D))), ((V)(((-0.6) * ToNum(k_64)))), ((V)((0.6 * ToNum(k_64)))), ((V)(210D)), ((V)(250D)));
e_72 = Call(turn_71, V.Undef, Add(e_72, ((V)(900D))), ((V)((0.6 * ToNum(k_64)))), ((V)(0D)), ((V)(170D)), ((V)(210D)));
InvokeC(InvokeC(t_67, "at", ref _mc95[15], Add(e_72, ((V)(200D)))), "to", ref _mc95[16], ((V)(300D)), Lit(ref _sh[9], _ln[9], ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_67, "rest", ref _mc95[17], ((V)(300D))), "done", ref _mc95[18], Lit(ref _sh[10], _ln[10], ((V)(0.6)), ((V)(0D)), ((V)(1D))));
return default;
}, 2, "", true);
CARDS_24 = Lit(ref _sh[20], _ln[20], Lit(ref _sh[11], _ln[11], ((V)(1.15)), ((V)(1.4)), ((V)(1.1))), Lit(ref _sh[12], _ln[12], ((V)(1D)), ((V)(1.25)), ((V)(1D))), Lit(ref _sh[13], _ln[13], ((V)(0.92)), ((V)(1.1)), ((V)(1.25))), Lit(ref _sh[14], _ln[14], ((V)(0.85)), ((V)(1D)), ((V)(1D)), ((V)(1.3))), Lit(ref _sh[15], _ln[15], ((V)(0.95)), ((V)(1.15)), ((V)(1.05))), Lit(ref _sh[16], _ln[16], ((V)(1D)), ((V)(0.85)), ((V)(0.9))), Lit(ref _sh[17], _ln[17], ((V)(1.05)), ((V)(1.15)), ((V)(1.1))), Lit(ref _sh[18], _ln[18], ((V)(0.95)), ((V)(1.05)), ((V)(1D))), Lit(ref _sh[19], _ln[19], ((V)(1D)), ((V)(1.1)), ((V)(1D))));
para_25 = Fn((V _arrowThis105, int _argc96, V t_102, V from_103, V fn_104, V _a101, V[] _rest97) => {
MC[] _mc108 = _mc;
IC[] _ic107 = _ic;
V e_106 = default;
e_106 = GetC(t_102, "t", ref _ic107[18]);
InvokeC(t_102, "at", ref _mc108[19], from_103);
Call(fn_104, V.Undef, t_102);
return InvokeC(t_102, "at", ref _mc108[20], ((V)(Max(ToNum(e_106), ToNum(GetC(t_102, "t", ref _ic107[19]))))));
return default;
}, 3, "", true);
loopN_26 = Fn((V _arrowThis117, int _argc109, V t_115, V n_116, V _a113, V _a114, V[] _rest110) => {
MC[] _mc118 = _mc;
IC[] _ic119 = _ic;
return Object_assign(InvokeC(t_115, "loop", ref _mc118[21]), Lit(ref _sh[21], _ln[21], ((V)((ToNum(GetC(t_115, "t", ref _ic119[20])) * ToNum((n_116 is var _t120 && Truthy(_t120) ? _t120 : ((V)(3D)))))))));
}, 2, "", true);
blink2_27 = Fn((V _arrowThis128, int _argc121, V t_127, V _a124, V _a125, V _a126, V[] _rest122) => {
MC[] _mc129 = _mc;
return InvokeC(t_127, "e", ref _mc129[22], ((V)("blink2")));
}, 1, "", true);
MOVES_28 = Lit(ref _sh[268], _ln[268], Lit(ref _sh[43], _ln[43], Arr(Call(Fn((V _arrowThis136, int _argc130, V _a132, V _a133, V _a134, V _a135, V[] _rest131) => {
MC[] _mc138 = _mc;
V t_137 = default;
t_137 = Call(TL_9, V.Undef, Lit(ref _sh[22], _ln[22], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(InvokeC(t_137, "to", ref _mc138[23], ((V)(420D)), Lit(ref _sh[23], _ln[23], ((V)((-0.16))), ((V)(2D)), ((V)(70D)), ((V)(70D)), ((V)(0.3))), ((V)("o"))), "e", ref _mc138[24], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "wait", ref _mc138[25], ((V)(200D)));
InvokeC(t_137, "to", ref _mc138[26], ((V)(260D)), Lit(ref _sh[24], _ln[24], ((V)(0.2)), ((V)(0D)), ((V)(10D)), ((V)(10D)), ((V)(0D))), ((V)("i")));
Call(land_20, V.Undef, t_137, ((V)(0.12)), ((V)(4D)), ((V)(300D)));
return Call(loopN_26, V.Undef, t_137);
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Puffs up tall and fluffy with sparkles, then sinks back into a soft wobble."))), Arr(Call(Fn((V _arrowThis145, int _argc139, V _a141, V _a142, V _a143, V _a144, V[] _rest140) => {
MC[] _mc147 = _mc;
V t_146 = default;
t_146 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_146, "wait", ref _mc147[27], ((V)(150D))), "to", ref _mc147[28], ((V)(100D)), Lit(ref _sh[29], _ln[29], ((V)(1D)), ((V)(0.5)), ((V)(0.7))), ((V)("o"))), "to", ref _mc147[29], ((V)(220D)), Lit(ref _sh[28], _ln[28], ((V)((-0.24))), ((V)(4D)), ((V)(60D)), ((V)(60D))), ((V)("o"))), "wait", ref _mc147[30], ((V)(500D))), "to", ref _mc147[31], ((V)(1400D)), Lit(ref _sh[27], _ln[27], ((V)(0.04)), ((V)(0D)), ((V)(10D)), ((V)(10D)), ((V)(0.3)), ((V)(0.1)), ((V)(1D))), ((V)("io"))), "to", ref _mc147[32], ((V)(300D)), Lit(ref _sh[26], _ln[26], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc147[33], ((V)("blink"))), "to", ref _mc147[34], ((V)(300D)), Lit(ref _sh[25], _ln[25], ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc147[35], ((V)(300D)));
return InvokeC(InvokeC(t_146, "rest", ref _mc147[36], ((V)(400D))), "done", ref _mc147[37]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Puffs up big in surprise, then slowly deflates like memory foam."))), Arr(Call(Fn((V _arrowThis154, int _argc148, V _a150, V _a151, V _a152, V _a153, V[] _rest149) => {
MC[] _mc156 = _mc;
V t_155 = default;
t_155 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(t_155, "to", ref _mc156[38], ((V)(150D)), Lit(ref _sh[31], _ln[31], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc156[39], ((V)(320D)), Lit(ref _sh[30], _ln[30], ((V)(0.44)), ((V)(0.9)), ((V)(24D)), ((V)(24D))), ((V)("io"))), "wait", ref _mc156[40], ((V)(300D)));
InvokeC(InvokeC(t_155, "to", ref _mc156[41], ((V)(1500D)), Lit(ref _sh[33], _ln[33], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "to", ref _mc156[42], ((V)(300D)), Lit(ref _sh[32], _ln[32], ((V)(0D))), ((V)("io")));
return Call(loopN_26, V.Undef, t_155);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed flat, then rises back slowly like memory foam."))), Arr(Call(Fn((V _arrowThis163, int _argc157, V _a159, V _a160, V _a161, V _a162, V[] _rest158) => {
MC[] _mc165 = _mc;
V t_164 = default;
t_164 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_164, "to", ref _mc165[43], ((V)(500D)), Lit(ref _sh[36], _ln[36], ((V)((-0.12))), ((V)(150D)), ((V)(150D)), ((V)(0.8)), ((V)(0.6)), ((V)(0.9))), ((V)("io"))), "wait", ref _mc165[44], ((V)(400D))), "to", ref _mc165[45], ((V)(300D)), Lit(ref _sh[35], _ln[35], ((V)(0D)), ((V)(1D))), ((V)("io"))), "to", ref _mc165[46], ((V)(900D)), Lit(ref _sh[34], _ln[34], ((V)(0.08)), ((V)(0D)), ((V)(0D)), ((V)(0.4)), ((V)(0D))), ((V)("io")));
InvokeC(Invoke(t_164, "osc", ((V)(1200D)), ((V)(2D)), Lit(ref _sh[38], _ln[38], ((V)(0.1)), ((V)(0.6))), Lit(ref _sh[39], _ln[39], ((V)(0.07)), ((V)(0.4))), ((V)("s"))), "to", ref _mc165[47], ((V)(400D)), Lit(ref _sh[37], _ln[37], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_164, "wait", ref _mc165[48], ((V)(300D))), "rest", ref _mc165[49], ((V)(450D))), "done", ref _mc165[50]);
return default;
}, 0, "", true), V.Undef), ((V)("Cosy stretch")), ((V)("A big tall stretch and yawn, then sinks down cosy and breathes slowly."))), Lit(ref _sh[40], _ln[40], ((V)(0.5))), Lit(ref _sh[42], _ln[42], ((V)(1700D)), Lit(ref _sh[41], _ln[41], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(0.22)), ((V)("o"))), Arr(((V)(1500D)), ((V)(0.02)), ((V)("o"))), Arr(((V)(1700D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1300D)), ((V)(1D))), Arr(((V)(1700D)), ((V)(0D)), ((V)("io"))))))), Lit(ref _sh[68], _ln[68], Arr(Call(Fn((V _arrowThis172, int _argc166, V _a168, V _a169, V _a170, V _a171, V[] _rest167) => {
V t_173 = default;
t_173 = Call(TL_9, V.Undef, Lit(ref _sh[44], _ln[44], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
Call(jump_15, V.Undef, t_173, Lit(ref _sh[45], _ln[45], ((V)(7D)), ((V)(180D)), ((V)(220D)), ((V)(0.2)), ((V)(40D)), (true ? V.True : V.False), Arr(Arr(((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(2D))))));
Call(land_20, V.Undef, t_173, ((V)(0.08)), ((V)(2D)), ((V)(240D)));
Call(jump_15, V.Undef, t_173, Lit(ref _sh[46], _ln[46], ((V)(8D)), ((V)(160D)), ((V)(230D)), ((V)(0.2)), ((V)(46D)), Arr(Arr(((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(2D))))));
return Call(loopN_26, V.Undef, t_173);
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Pillowy hops with little puffs of steam from his knot."))), Arr(Call(Fn((V _arrowThis180, int _argc174, V _a176, V _a177, V _a178, V _a179, V[] _rest175) => {
MC[] _mc182 = _mc;
V t_181 = default;
t_181 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_181, "wait", ref _mc182[51], ((V)(150D))), "to", ref _mc182[52], ((V)(80D)), Lit(ref _sh[50], _ln[50], ((V)(1D)), ((V)(0.1)), ((V)(0.4))), ((V)("o"))), "to", ref _mc182[53], ((V)(160D)), Lit(ref _sh[49], _ln[49], ((V)((-0.18))), ((V)(6D)), ((V)(50D)), ((V)(50D))), ((V)("o"))), "e", ref _mc182[54], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(6D))), "to", ref _mc182[55], ((V)(220D)), Lit(ref _sh[48], _ln[48], ((V)(0D)), ((V)(0.14))), ((V)("i"))), "to", ref _mc182[56], ((V)(200D)), Lit(ref _sh[47], _ln[47], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_181, "wait", ref _mc182[57], ((V)(300D))), "to", ref _mc182[58], ((V)(300D)), Lit(ref _sh[53], _ln[53], ((V)((-0.8)))), ((V)("o"))), "wait", ref _mc182[59], ((V)(300D))), "to", ref _mc182[60], ((V)(300D)), Lit(ref _sh[52], _ln[52], ((V)(0.8))), ((V)("o"))), "wait", ref _mc182[61], ((V)(300D))), "to", ref _mc182[62], ((V)(300D)), Lit(ref _sh[51], _ln[51], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_181, "rest", ref _mc182[63], ((V)(450D))), "done", ref _mc182[64]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Steam bursts out of his knot like a kettle, a little hop, then he looks around."))), Arr(Call(Fn((V _arrowThis189, int _argc183, V _a185, V _a186, V _a187, V _a188, V[] _rest184) => {
MC[] _mc191 = _mc;
V t_190 = default;
t_190 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_190, "to", ref _mc191[65], ((V)(150D)), Lit(ref _sh[55], _ln[55], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc191[66], ((V)(320D)), Lit(ref _sh[54], _ln[54], ((V)(0.4)), ((V)(0.9)), ((V)(20D)), ((V)(20D))), ((V)("io"))), "e", ref _mc191[67], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(4D))), "wait", ref _mc191[68], ((V)(300D)));
InvokeC(t_190, "to", ref _mc191[69], ((V)(120D)), Lit(ref _sh[56], _ln[56], ((V)((-0.18))), ((V)((-4D))), ((V)((-4D))), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
Call(jelly_19, V.Undef, t_190, ((V)(0.1)), ((V)(3D)), ((V)(260D)));
InvokeC(t_190, "to", ref _mc191[70], ((V)(200D)), Lit(ref _sh[57], _ln[57], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_26, V.Undef, t_190);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("A pillowy squash that puffs steam out of his knot, then a soft bounce back."))), Arr(Call(Fn((V _arrowThis198, int _argc192, V _a194, V _a195, V _a196, V _a197, V[] _rest193) => {
MC[] _mc200 = _mc;
V t_199 = default;
t_199 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(t_199, "to", ref _mc200[71], ((V)(300D)), Lit(ref _sh[58], _ln[58], ((V)(0.1)), ((V)((-0.9))), ((V)(0.1))), ((V)("io"))), "e", ref _mc200[72], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(2D))), "wait", ref _mc200[73], ((V)(500D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_199, "to", ref _mc200[74], ((V)(250D)), Lit(ref _sh[62], _ln[62], ((V)(0.05)), ((V)(0.5))), ((V)("io"))), "to", ref _mc200[75], ((V)(140D)), Lit(ref _sh[61], _ln[61], ((V)((-0.3))), ((V)(0.4)), ((V)(0.5)), ((V)((-0.03)))), ((V)("o"))), "e", ref _mc200[76], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(3D))), "to", ref _mc200[77], ((V)(300D)), Lit(ref _sh[60], _ln[60], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io"))), "to", ref _mc200[78], ((V)(400D)), Lit(ref _sh[59], _ln[59], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
Invoke(t_199, "osc", ((V)(800D)), ((V)(2D)), Lit(ref _sh[63], _ln[63], ((V)(3D))), Lit(ref _sh[64], _ln[64], ((V)((-3D)))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_199, "wait", ref _mc200[79], ((V)(300D))), "rest", ref _mc200[80], ((V)(450D))), "done", ref _mc200[81]);
return default;
}, 0, "", true), V.Undef), ((V)("Steam puff")), ((V)("Looks up at the steam rising from his knot and blows a little puff, pleased with himself."))), Lit(ref _sh[65], _ln[65], ((V)(0.3))), Lit(ref _sh[67], _ln[67], ((V)(1100D)), Lit(ref _sh[66], _ln[66], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.09)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(1D)), ((V)("o"))), Arr(((V)(800D)), ((V)(1D))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("steam")), ((V)("head")), ((V)(4D)))))), Lit(ref _sh[94], _ln[94], Arr(Call(Fn((V _arrowThis207, int _argc201, V _a203, V _a204, V _a205, V _a206, V[] _rest202) => {
V t_208 = default;
t_208 = Call(TL_9, V.Undef, Lit(ref _sh[69], _ln[69], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
Call(swing_17, V.Undef, t_208, ((V)(1400D)), ((V)(3D)), Lit(ref _sh[70], _ln[70], ((V)(12D)), ((V)(3D)), ((V)(2D))), ((V)("io")));
Call(jump_15, V.Undef, t_208, Lit(ref _sh[71], _ln[71], ((V)(7D)), ((V)(150D)), ((V)(210D)), ((V)(0.16)), ((V)(40D)), Arr(Arr(((V)("emit")), ((V)("sprinkle")), ((V)("head")), ((V)(3D))))));
return Call(loopN_26, V.Undef, t_208);
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Rocks side to side like a rolling wheel, then hops with sprinkles flying."))), Arr(Call(Fn((V _arrowThis215, int _argc209, V _a211, V _a212, V _a213, V _a214, V[] _rest210) => {
MC[] _mc217 = _mc;
V t_216 = default;
t_216 = Call(TL_9, V.Undef);
InvokeC(InvokeC(t_216, "wait", ref _mc217[82], ((V)(150D))), "to", ref _mc217[83], ((V)(80D)), Lit(ref _sh[72], _ln[72], ((V)(1D)), ((V)(0.1)), ((V)(0.45)), ((V)(0.7))), ((V)("o")));
Call(jump_15, V.Undef, t_216, Lit(ref _sh[75], _ln[75], ((V)(8D)), ((V)(60D)), ((V)(210D)), ((V)(0.08)), ((V)(50D)), ((V)((-5D))), Lit(ref _sh[73], _ln[73], ((V)((-10D)))), Lit(ref _sh[74], _ln[74], ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("sprinkle")), ((V)("head")), ((V)(5D))))));
InvokeC(InvokeC(InvokeC(InvokeC(t_216, "wait", ref _mc217[84], ((V)(200D))), "to", ref _mc217[85], ((V)(400D)), Lit(ref _sh[77], _ln[77], ((V)(0.7)), ((V)((-0.6))), ((V)(6D))), ((V)("io"))), "wait", ref _mc217[86], ((V)(400D))), "to", ref _mc217[87], ((V)(400D)), Lit(ref _sh[76], _ln[76], ((V)((-4D)))), ((V)("io")));
InvokeC(t_216, "to", ref _mc217[88], ((V)(500D)), Lit(ref _sh[78], _ln[78], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_216, "rest", ref _mc217[89], ((V)(450D))), "done", ref _mc217[90]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Jumps back with sprinkles flying off, then checks his bite mark."))), Arr(Call(Fn((V _arrowThis224, int _argc218, V _a220, V _a221, V _a222, V _a223, V[] _rest219) => {
MC[] _mc226 = _mc;
V t_225 = default;
t_225 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_225, "to", ref _mc226[91], ((V)(150D)), Lit(ref _sh[80], _ln[80], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc226[92], ((V)(300D)), Lit(ref _sh[79], _ln[79], ((V)(0.38)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc226[93], ((V)("emit")), ((V)("crumb")), ((V)("body")), ((V)(4D))), "wait", ref _mc226[94], ((V)(300D)));
InvokeC(InvokeC(t_225, "to", ref _mc226[95], ((V)(120D)), Lit(ref _sh[81], _ln[81], ((V)((-0.18))), ((V)((-4D))), ((V)((-4D))), ((V)(0D)), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "e", ref _mc226[96], ((V)("emit")), ((V)("sprinkle")), ((V)("head")), ((V)(4D)));
Call(jelly_19, V.Undef, t_225, ((V)(0.08)), ((V)(3D)), ((V)(230D)));
InvokeC(t_225, "to", ref _mc226[97], ((V)(200D)), Lit(ref _sh[82], _ln[82], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_26, V.Undef, t_225);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("A crunchy squash with crumbs, springs back and sprinkles fly."))), Arr(Call(Fn((V _arrowThis233, int _argc227, V _a229, V _a230, V _a231, V _a232, V[] _rest228) => {
MC[] _mc235 = _mc;
V t_234 = default;
t_234 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(t_234, "to", ref _mc235[98], ((V)(400D)), Lit(ref _sh[83], _ln[83], ((V)(0.8)), ((V)((-0.7))), ((V)(8D)), ((V)(0.2))), ((V)("io"))), "wait", ref _mc235[99], ((V)(400D))), "e", ref _mc235[100], ((V)("blink")));
InvokeC(Invoke(InvokeC(InvokeC(t_234, "to", ref _mc235[101], ((V)(300D)), Lit(ref _sh[88], _ln[88], ((V)(0.3)), ((V)(0.3))), ((V)("io"))), "to", ref _mc235[102], ((V)(320D)), Lit(ref _sh[87], _ln[87], ((V)(138D)), ((V)((-2D)))), ((V)("io"))), "osc", ((V)(560D)), ((V)(2D)), Lit(ref _sh[85], _ln[85], ((V)(122D))), Lit(ref _sh[86], _ln[86], ((V)(138D))), ((V)("io"))), "to", ref _mc235[103], ((V)(320D)), Lit(ref _sh[84], _ln[84], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_234, "to", ref _mc235[104], ((V)(250D)), Lit(ref _sh[90], _ln[90], ((V)(30D)), ((V)(30D)), ((V)(0.04)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc235[105], ((V)(300D)), Lit(ref _sh[89], _ln[89], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_234, "wait", ref _mc235[106], ((V)(300D))), "rest", ref _mc235[107], ((V)(450D))), "done", ref _mc235[108]);
return default;
}, 0, "", true), V.Undef), ((V)("Bite check")), ((V)("Looks up at his bite mark, pats it, then shrugs and smiles."))), Lit(ref _sh[91], _ln[91], ((V)(0.4))), Lit(ref _sh[93], _ln[93], ((V)(1000D)), Lit(ref _sh[92], _ln[92], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(3D)), ((V)("o"))), Arr(((V)(270D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(1D)), ((V)("o"))), Arr(((V)(700D)), ((V)(1D))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("sprinkle")), ((V)("head")), ((V)(4D)))))), Lit(ref _sh[129], _ln[129], Arr(Call(Fn((V _arrowThis242, int _argc236, V _a238, V _a239, V _a240, V _a241, V[] _rest237) => {
MC[] _mc256 = _mc;
IC[] _ic245 = _ic;
V t_243 = default;
V a_244 = default;
t_243 = Call(TL_9, V.Undef, Lit(ref _sh[95], _ln[95], ((V)(1D)), ((V)(1D)), ((V)(0.35))));
a_244 = GetC(t_243, "t", ref _ic245[21]);
Call(jump_15, V.Undef, t_243, Lit(ref _sh[98], _ln[98], ((V)(8D)), ((V)(130D)), ((V)(180D)), ((V)(0.14)), ((V)(50D)), (true ? V.True : V.False), Lit(ref _sh[96], _ln[96], ((V)((-14D))), ((V)((-14D)))), Lit(ref _sh[97], _ln[97], ((V)(6D)), ((V)(6D)))));
Call(jump_15, V.Undef, t_243, Lit(ref _sh[101], _ln[101], ((V)(8D)), ((V)(110D)), ((V)(180D)), ((V)(0.14)), ((V)(50D)), Lit(ref _sh[99], _ln[99], ((V)((-14D))), ((V)((-14D)))), Lit(ref _sh[100], _ln[100], ((V)(0D)), ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("salt")), ((V)("head")), ((V)(4D))))));
Call(para_25, V.Undef, t_243, a_244, Fn((V _arrowThis253, int _argc246, V u_252, V _a249, V _a250, V _a251, V[] _rest247) => {
MC[] _mc255 = _mc;
IC[] _ic254 = _ic;
return InvokeC(u_252, "to", ref _mc255[109], ((V)((ToNum(GetC(t_243, "t", ref _ic254[22])) - ToNum(a_244)))), Lit(ref _sh[102], _ln[102], ((V)(1.2))), ((V)("io")));
}, 1, "", true));
InvokeC(t_243, "to", ref _mc256[110], ((V)(300D)), Lit(ref _sh[103], _ln[103], ((V)(0D))), ((V)("io")));
return Call(loopN_26, V.Undef, t_243);
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Two quick hops with his fries fanning up and waving, a sprinkle of salt."))), Arr(Call(Fn((V _arrowThis263, int _argc257, V _a259, V _a260, V _a261, V _a262, V[] _rest258) => {
MC[] _mc265 = _mc;
V t_264 = default;
t_264 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_264, "wait", ref _mc265[111], ((V)(150D))), "to", ref _mc265[112], ((V)(70D)), Lit(ref _sh[107], _ln[107], ((V)(1D)), ((V)(0.08)), ((V)((-22D))), ((V)((-22D))), ((V)(0.5)), ((V)(0.7))), ((V)("o"))), "to", ref _mc265[113], ((V)(200D)), Lit(ref _sh[106], _ln[106], ((V)(5D)), ((V)((-0.12)))), ((V)("o"))), "to", ref _mc265[114], ((V)(200D)), Lit(ref _sh[105], _ln[105], ((V)(0D)), ((V)(0.08))), ((V)("i"))), "to", ref _mc265[115], ((V)(150D)), Lit(ref _sh[104], _ln[104], ((V)(0D))), ((V)("io"))), "wait", ref _mc265[116], ((V)(600D)));
InvokeC(InvokeC(t_264, "to", ref _mc265[117], ((V)(500D)), Lit(ref _sh[109], _ln[109], ((V)(8D)), ((V)(8D)), ((V)(0.1)), ((V)(1D))), ((V)("io"))), "to", ref _mc265[118], ((V)(300D)), Lit(ref _sh[108], _ln[108], ((V)(0D)), ((V)(0D)), ((V)(0.3))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_264, "to", ref _mc265[119], ((V)(400D)), Lit(ref _sh[112], _ln[112], ((V)((-0.7)))), ((V)("o"))), "wait", ref _mc265[120], ((V)(250D))), "to", ref _mc265[121], ((V)(400D)), Lit(ref _sh[111], _ln[111], ((V)(0.7))), ((V)("o"))), "wait", ref _mc265[122], ((V)(250D))), "to", ref _mc265[123], ((V)(300D)), Lit(ref _sh[110], _ln[110], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_264, "rest", ref _mc265[124], ((V)(450D))), "done", ref _mc265[125]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("His fries shoot straight up like hair standing on end, then flop back down."))), Arr(Call(Fn((V _arrowThis272, int _argc266, V _a268, V _a269, V _a270, V _a271, V[] _rest267) => {
MC[] _mc274 = _mc;
V t_273 = default;
t_273 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(t_273, "to", ref _mc274[126], ((V)(150D)), Lit(ref _sh[114], _ln[114], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc274[127], ((V)(300D)), Lit(ref _sh[113], _ln[113], ((V)(0.36)), ((V)(0.9)), ((V)(22D)), ((V)(22D)), ((V)(12D)), ((V)(12D)), ((V)(0.8))), ((V)("io"))), "wait", ref _mc274[128], ((V)(300D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_273, "to", ref _mc274[129], ((V)(110D)), Lit(ref _sh[118], _ln[118], ((V)((-0.2))), ((V)((-16D))), ((V)((-16D))), ((V)((-4D))), ((V)((-4D))), ((V)(0D)), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "e", ref _mc274[130], ((V)("emit")), ((V)("salt")), ((V)("head")), ((V)(4D))), "to", ref _mc274[131], ((V)(160D)), Lit(ref _sh[117], _ln[117], ((V)(0.07)), ((V)(4D)), ((V)(4D))), ((V)("io"))), "to", ref _mc274[132], ((V)(160D)), Lit(ref _sh[116], _ln[116], ((V)((-0.02))), ((V)((-2D))), ((V)((-2D)))), ((V)("io"))), "to", ref _mc274[133], ((V)(200D)), Lit(ref _sh[115], _ln[115], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_26, V.Undef, t_273);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("His fries squeeze together with a crispy rustle, then pop back up with a sprinkle of salt."))), Arr(Call(Fn((V _arrowThis281, int _argc275, V _a277, V _a278, V _a279, V _a280, V[] _rest276) => {
MC[] _mc283 = _mc;
V t_282 = default;
t_282 = Call(TL_9, V.Undef);
InvokeC(t_282, "to", ref _mc283[134], ((V)(200D)), Lit(ref _sh[119], _ln[119], ((V)(0.06)), ((V)(0.6))), ((V)("io")));
Call(shake_16, V.Undef, t_282, Lit(ref _sh[120], _ln[120], ((V)(85D)), Arr(((V)(0.6)), ((V)(1D)), ((V)(0.9)), ((V)(0.6)), ((V)(0.3))), ((V)(0.1)), ((V)(3D)), ((V)(16D)), ((V)(0.05)), ((V)(0.8))));
InvokeC(InvokeC(t_282, "e", ref _mc283[135], ((V)("emit")), ((V)("salt")), ((V)("head")), ((V)(3D))), "to", ref _mc283[136], ((V)(300D)), Lit(ref _sh[121], _ln[121], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(Invoke(InvokeC(t_282, "to", ref _mc283[137], ((V)(400D)), Lit(ref _sh[125], _ln[125], ((V)(142D)), ((V)(142D)), ((V)((-0.8))), ((V)((-0.04)))), ((V)("io"))), "osc", ((V)(640D)), ((V)(2D)), Lit(ref _sh[123], _ln[123], ((V)(124D)), ((V)(124D)), ((V)((-7D))), ((V)((-7D))), ((V)(0.8))), Lit(ref _sh[124], _ln[124], ((V)(142D)), ((V)(142D)), ((V)(2D)), ((V)(2D)), ((V)(0.3))), ((V)("io"))), "to", ref _mc283[138], ((V)(380D)), Lit(ref _sh[122], _ln[122], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_282, "wait", ref _mc283[139], ((V)(300D))), "rest", ref _mc283[140], ((V)(450D))), "done", ref _mc283[141]);
return default;
}, 0, "", true), V.Undef), ((V)("Fry fluff")), ((V)("Shakes his box so the fries rustle and settle, a sprinkle of salt, then fluffs his fries with both paws."))), Lit(ref _sh[126], _ln[126], ((V)(10D)), ((V)(10D)), ((V)(0.6))), Lit(ref _sh[128], _ln[128], ((V)(1000D)), Lit(ref _sh[127], _ln[127], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(240D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(380D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(520D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)((-16D))), ((V)("o"))), Arr(((V)(280D)), ((V)(6D)), ((V)("io"))), Arr(((V)(460D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(620D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)((-16D))), ((V)("o"))), Arr(((V)(280D)), ((V)(6D)), ((V)("io"))), Arr(((V)(460D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(620D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("salt")), ((V)("head")), ((V)(3D)))))), Lit(ref _sh[158], _ln[158], Arr(Call(Fn((V _arrowThis290, int _argc284, V _a286, V _a287, V _a288, V _a289, V[] _rest285) => {
V t_291 = default;
t_291 = Call(TL_9, V.Undef, Lit(ref _sh[130], _ln[130], ((V)(1D)), ((V)(1D)), ((V)(0.35))));
Call(jump_15, V.Undef, t_291, Lit(ref _sh[133], _ln[133], ((V)(9D)), ((V)(150D)), ((V)(220D)), ((V)(0.16)), ((V)(45D)), Lit(ref _sh[131], _ln[131], ((V)(0.5))), Lit(ref _sh[132], _ln[132], ((V)(0D)))));
Call(swing_17, V.Undef, t_291, ((V)(1000D)), ((V)(3D)), Lit(ref _sh[134], _ln[134], ((V)(0.6)), ((V)(4D))), ((V)("io")));
return Call(loopN_26, V.Undef, t_291);
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("A hop where his layers lift apart in the air and stack back, then a happy fan sway."))), Arr(Call(Fn((V _arrowThis298, int _argc292, V _a294, V _a295, V _a296, V _a297, V[] _rest293) => {
MC[] _mc300 = _mc;
V t_299 = default;
t_299 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_299, "wait", ref _mc300[142], ((V)(150D))), "to", ref _mc300[143], ((V)(70D)), Lit(ref _sh[138], _ln[138], ((V)(1D)), ((V)(0.45)), ((V)(0.7)), ((V)(0.06))), ((V)("o"))), "to", ref _mc300[144], ((V)(180D)), Lit(ref _sh[137], _ln[137], ((V)(1.1)), ((V)(4D)), ((V)((-0.08)))), ((V)("o"))), "wait", ref _mc300[145], ((V)(350D))), "to", ref _mc300[146], ((V)(140D)), Lit(ref _sh[136], _ln[136], ((V)(0D)), ((V)(0D)), ((V)(0.16))), ((V)("i"))), "e", ref _mc300[147], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(3D))), "to", ref _mc300[148], ((V)(200D)), Lit(ref _sh[135], _ln[135], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_299, "wait", ref _mc300[149], ((V)(200D))), "to", ref _mc300[150], ((V)(300D)), Lit(ref _sh[141], _ln[141], ((V)((-0.7)))), ((V)("o"))), "wait", ref _mc300[151], ((V)(250D))), "to", ref _mc300[152], ((V)(300D)), Lit(ref _sh[140], _ln[140], ((V)(0.7))), ((V)("o"))), "wait", ref _mc300[153], ((V)(250D))), "to", ref _mc300[154], ((V)(300D)), Lit(ref _sh[139], _ln[139], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_299, "rest", ref _mc300[155], ((V)(450D))), "done", ref _mc300[156]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("His layers jump apart in fright and slam back together into a stack."))), Arr(Call(Fn((V _arrowThis307, int _argc301, V _a303, V _a304, V _a305, V _a306, V[] _rest302) => {
MC[] _mc309 = _mc;
V t_308 = default;
t_308 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_308, "to", ref _mc309[157], ((V)(150D)), Lit(ref _sh[143], _ln[143], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc309[158], ((V)(320D)), Lit(ref _sh[142], _ln[142], ((V)(0.4)), ((V)(0.9)), ((V)(22D)), ((V)(22D)), ((V)(0.4))), ((V)("io"))), "e", ref _mc309[159], ((V)("emit")), ((V)("note")), ((V)("head")), ((V)(1D))), "wait", ref _mc309[160], ((V)(300D)));
InvokeC(t_308, "to", ref _mc309[161], ((V)(120D)), Lit(ref _sh[144], _ln[144], ((V)((-0.18))), ((V)((-0.3))), ((V)((-4D))), ((V)((-4D))), ((V)(0D)), ((V)(1D)), ((V)(0.4))), ((V)("o")));
Call(jelly_19, V.Undef, t_308, ((V)(0.1)), ((V)(3D)), ((V)(230D)));
InvokeC(t_308, "to", ref _mc309[162], ((V)(220D)), Lit(ref _sh[145], _ln[145], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_26, V.Undef, t_308);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("His stack squashes with a squeaky-cheese squeak, the layers fan out and wobble back."))), Arr(Call(Fn((V _arrowThis316, int _argc310, V _a312, V _a313, V _a314, V _a315, V[] _rest311) => {
MC[] _mc318 = _mc;
V t_317 = default;
t_317 = Call(TL_9, V.Undef);
InvokeC(t_317, "to", ref _mc318[163], ((V)(400D)), Lit(ref _sh[146], _ln[146], ((V)(0.8)), ((V)((-0.2)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_317, "to", ref _mc318[164], ((V)(300D)), Lit(ref _sh[150], _ln[150], ((V)(0.8))), ((V)("io"))), "to", ref _mc318[165], ((V)(300D)), Lit(ref _sh[149], _ln[149], ((V)((-0.8)))), ((V)("io"))), "to", ref _mc318[166], ((V)(300D)), Lit(ref _sh[148], _ln[148], ((V)(0.5))), ((V)("io"))), "to", ref _mc318[167], ((V)(300D)), Lit(ref _sh[147], _ln[147], ((V)(0D))), ((V)("io")));
InvokeC(Invoke(InvokeC(t_317, "to", ref _mc318[168], ((V)(260D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(10D)), ((V)(2D))), Lit(ref _sh[154], _ln[154], ((V)(10D)), ((V)(10D)))), ((V)("io"))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[152], _ln[152], ((V)(0D)), ((V)(0D))), Lit(ref _sh[153], _ln[153], ((V)(3D)), ((V)(3D))), ((V)("io"))), "to", ref _mc318[169], ((V)(300D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[151], _ln[151], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_317, "wait", ref _mc318[170], ((V)(300D))), "rest", ref _mc318[171], ((V)(450D))), "done", ref _mc318[172]);
return default;
}, 0, "", true), V.Undef), ((V)("Restack")), ((V)("Looks down at his stack, the layers shuffle like cards, and he pats them back into a neat burger."))), Lit(ref _sh[155], _ln[155], ((V)(0.3))), Lit(ref _sh[157], _ln[157], ((V)(1100D)), Lit(ref _sh[156], _ln[156], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.5)), ((V)("o"))), Arr(((V)(400D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(1D)), ((V)("o"))), Arr(((V)(800D)), ((V)(1D))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("note")), ((V)("head")), ((V)(1D)))))), Lit(ref _sh[180], _ln[180], Arr(Call(Fn((V _arrowThis325, int _argc319, V _a321, V _a322, V _a323, V _a324, V[] _rest320) => {
MC[] _mc327 = _mc;
V t_326 = default;
t_326 = Call(TL_9, V.Undef, Lit(ref _sh[159], _ln[159], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(t_326, "to", ref _mc327[173], ((V)(200D)), Lit(ref _sh[160], _ln[160], ((V)(1.2))), ((V)("o"))), "e", ref _mc327[174], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D)));
Call(jump_15, V.Undef, t_326, Lit(ref _sh[161], _ln[161], ((V)(7D)), ((V)(140D)), ((V)(200D)), ((V)(0.1)), ((V)(50D))));
InvokeC(t_326, "to", ref _mc327[175], ((V)(400D)), Lit(ref _sh[162], _ln[162], ((V)(0D))), ((V)("io")));
return Call(loopN_26, V.Undef, t_326);
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("His segments twinkle and he does a crisp little hop."))), Arr(Call(Fn((V _arrowThis334, int _argc328, V _a330, V _a331, V _a332, V _a333, V[] _rest329) => {
MC[] _mc336 = _mc;
V t_335 = default;
t_335 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_335, "wait", ref _mc336[176], ((V)(150D))), "to", ref _mc336[177], ((V)(60D)), Lit(ref _sh[164], _ln[164], ((V)(1D)), ((V)(0.45)), ((V)(0.7)), ((V)((-0.06))), ((V)(1.4)), ((V)(2D))), ((V)("o"))), "e", ref _mc336[178], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))), "wait", ref _mc336[179], ((V)(500D))), "to", ref _mc336[180], ((V)(200D)), Lit(ref _sh[163], _ln[163], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_335, "to", ref _mc336[181], ((V)(900D)), Lit(ref _sh[166], _ln[166], ((V)(0.5)), ((V)(0.08)), ((V)(0.4)), ((V)(0.3))), ((V)("io"))), "wait", ref _mc336[182], ((V)(300D))), "to", ref _mc336[183], ((V)(300D)), Lit(ref _sh[165], _ln[165], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("o")));
return InvokeC(InvokeC(t_335, "rest", ref _mc336[184], ((V)(450D))), "done", ref _mc336[185]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Snaps stiff with his segments flashing, goes a little gooey, then pulls himself together."))), Arr(Call(Fn((V _arrowThis343, int _argc337, V _a339, V _a340, V _a341, V _a342, V[] _rest338) => {
MC[] _mc345 = _mc;
V t_344 = default;
t_344 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(t_344, "to", ref _mc345[186], ((V)(150D)), Lit(ref _sh[168], _ln[168], ((V)((-0.04)))), ((V)("o"))), "to", ref _mc345[187], ((V)(400D)), Lit(ref _sh[167], _ln[167], ((V)(0.3)), ((V)(0.8)), ((V)(0.9))), ((V)("io"))), "wait", ref _mc345[188], ((V)(350D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_344, "to", ref _mc345[189], ((V)(120D)), Lit(ref _sh[171], _ln[171], ((V)((-0.12))), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "e", ref _mc345[190], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _mc345[191], ((V)(200D)), Lit(ref _sh[170], _ln[170], ((V)(0.04))), ((V)("io"))), "to", ref _mc345[192], ((V)(260D)), Lit(ref _sh[169], _ln[169], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_26, V.Undef, t_344);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Melts into a gooey puddle when squashed, then snaps back into shape."))), Arr(Call(Fn((V _arrowThis352, int _argc346, V _a348, V _a349, V _a350, V _a351, V[] _rest347) => {
MC[] _mc354 = _mc;
V t_353 = default;
t_353 = Call(TL_9, V.Undef);
InvokeC(InvokeC(t_353, "to", ref _mc354[193], ((V)(1200D)), Lit(ref _sh[172], _ln[172], ((V)(0.45)), ((V)(0.06)), ((V)(0.5)), ((V)(0D))), ((V)("io"))), "wait", ref _mc354[194], ((V)(300D)));
InvokeC(t_353, "to", ref _mc354[195], ((V)(150D)), Lit(ref _sh[173], _ln[173], ((V)(0.8)), ((V)(0D))), ((V)("o")));
Call(shake_16, V.Undef, t_353, Lit(ref _sh[174], _ln[174], ((V)(80D)), Arr(((V)(0.5)), ((V)(1D)), ((V)(0.8)), ((V)(0.4))), ((V)(0.12)), ((V)(3D)), ((V)(0D)), ((V)(0.6))));
InvokeC(InvokeC(t_353, "to", ref _mc354[196], ((V)(200D)), Lit(ref _sh[176], _ln[176], ((V)(0D)), ((V)((-0.04))), ((V)(1D))), ((V)("o"))), "to", ref _mc354[197], ((V)(300D)), Lit(ref _sh[175], _ln[175], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_353, "wait", ref _mc354[198], ((V)(300D))), "rest", ref _mc354[199], ((V)(450D))), "done", ref _mc354[200]);
return default;
}, 0, "", true), V.Undef), ((V)("Melty moment")), ((V)("Slowly starts to melt in the warmth, notices, shakes it off and firms back up."))), Lit(ref _sh[177], _ln[177], ((V)(0.6))), Lit(ref _sh[179], _ln[179], ((V)(900D)), Lit(ref _sh[178], _ln[178], Arr(Arr(((V)(0D)), ((V)(0.4))), Arr(((V)(180D)), ((V)(0D)), ((V)("o")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)((-0.14))), ((V)("o"))), Arr(((V)(240D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(380D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)(1.1)), ((V)("o"))), Arr(((V)(600D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("spark")), ((V)("head")), ((V)(2D)))))), Lit(ref _sh[208], _ln[208], Arr(Call(Fn((V _arrowThis361, int _argc355, V _a357, V _a358, V _a359, V _a360, V[] _rest356) => {
MC[] _mc373 = _mc;
IC[] _ic364 = _ic;
V t_362 = default;
V a_363 = default;
t_362 = Call(TL_9, V.Undef, Lit(ref _sh[181], _ln[181], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
a_363 = GetC(t_362, "t", ref _ic364[23]);
Call(swing_17, V.Undef, t_362, ((V)(1400D)), ((V)(3D)), Lit(ref _sh[182], _ln[182], ((V)(6D)), ((V)(1.5)), ((V)(3D))), ((V)("io")));
Call(para_25, V.Undef, t_362, a_363, Fn((V _arrowThis372, int _argc365, V u_371, V _a368, V _a369, V _a370, V[] _rest366) => {
return Invoke(u_371, "osc", ((V)(1400D)), ((V)(4D)), Lit(ref _sh[183], _ln[183], ((V)(1D))), Lit(ref _sh[184], _ln[184], ((V)(0D))), ((V)("io")));
}, 1, "", true));
InvokeC(InvokeC(InvokeC(t_362, "to", ref _mc373[201], ((V)(150D)), Lit(ref _sh[186], _ln[186], ((V)(1D))), ((V)("o"))), "to", ref _mc373[202], ((V)(260D)), Lit(ref _sh[185], _ln[185], ((V)(0D))), ((V)("i"))), "e", ref _mc373[203], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
return Call(loopN_26, V.Undef, t_362);
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Sways side to side with his cherry bopping, then the cherry pops up and lands with a heart."))), Arr(Call(Fn((V _arrowThis380, int _argc374, V _a376, V _a377, V _a378, V _a379, V[] _rest375) => {
MC[] _mc382 = _mc;
V t_381 = default;
t_381 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_381, "wait", ref _mc382[204], ((V)(150D))), "to", ref _mc382[205], ((V)(80D)), Lit(ref _sh[190], _ln[190], ((V)(1D)), ((V)(0.45)), ((V)(0.7)), ((V)(0.08))), ((V)("o"))), "to", ref _mc382[206], ((V)(180D)), Lit(ref _sh[189], _ln[189], ((V)(1.2)), ((V)((-0.1)))), ((V)("o"))), "wait", ref _mc382[207], ((V)(150D))), "to", ref _mc382[208], ((V)(300D)), Lit(ref _sh[188], _ln[188], ((V)(0D)), ((V)(0.06))), ((V)("i"))), "to", ref _mc382[209], ((V)(200D)), Lit(ref _sh[187], _ln[187], ((V)(0D))), ((V)("io")));
InvokeC(t_381, "to", ref _mc382[210], ((V)(200D)), Lit(ref _sh[191], _ln[191], ((V)(0.4))), ((V)("io")));
Call(shake_16, V.Undef, t_381, Lit(ref _sh[192], _ln[192], ((V)(70D)), Arr(((V)(0.4)), ((V)(0.8)), ((V)(1D)), ((V)(0.8)), ((V)(0.5)), ((V)(0.25))), ((V)(0.1)), ((V)(2D)), ((V)(0D)), ((V)(0.6))));
InvokeC(t_381, "to", ref _mc382[211], ((V)(400D)), Lit(ref _sh[193], _ln[193], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_381, "rest", ref _mc382[212], ((V)(450D))), "done", ref _mc382[213]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("His cherry jumps up off his head and lands back, then a cold little shiver."))), Arr(Call(Fn((V _arrowThis389, int _argc383, V _a385, V _a386, V _a387, V _a388, V[] _rest384) => {
MC[] _mc391 = _mc;
V t_390 = default;
t_390 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(t_390, "to", ref _mc391[214], ((V)(150D)), Lit(ref _sh[195], _ln[195], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc391[215], ((V)(320D)), Lit(ref _sh[194], _ln[194], ((V)(0.4)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "wait", ref _mc391[216], ((V)(300D)));
InvokeC(InvokeC(t_390, "to", ref _mc391[217], ((V)(110D)), Lit(ref _sh[197], _ln[197], ((V)((-0.18))), ((V)(0.8)), ((V)((-4D))), ((V)((-4D))), ((V)(0D)), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "to", ref _mc391[218], ((V)(240D)), Lit(ref _sh[196], _ln[196], ((V)(0D))), ((V)("i")));
Call(jelly_19, V.Undef, t_390, ((V)(0.1)), ((V)(3D)), ((V)(240D)));
InvokeC(t_390, "to", ref _mc391[219], ((V)(200D)), Lit(ref _sh[198], _ln[198], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_26, V.Undef, t_390);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("His soft scoop squishes on the cone, then springs back and the cherry pops up."))), Arr(Call(Fn((V _arrowThis398, int _argc392, V _a394, V _a395, V _a396, V _a397, V[] _rest393) => {
MC[] _mc400 = _mc;
V t_399 = default;
t_399 = Call(TL_9, V.Undef);
InvokeC(InvokeC(t_399, "to", ref _mc400[220], ((V)(400D)), Lit(ref _sh[199], _ln[199], ((V)(0.2)), ((V)((-0.9))), ((V)(0.15))), ((V)("io"))), "wait", ref _mc400[221], ((V)(200D)));
Invoke(t_399, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[200], _ln[200], ((V)(1.2)), ((V)(3D))), Lit(ref _sh[201], _ln[201], ((V)(0D)), ((V)((-3D)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_399, "to", ref _mc400[222], ((V)(150D)), Lit(ref _sh[204], _ln[204], ((V)(1D))), ((V)("o"))), "to", ref _mc400[223], ((V)(300D)), Lit(ref _sh[203], _ln[203], ((V)(0D))), ((V)("i"))), "to", ref _mc400[224], ((V)(300D)), Lit(ref _sh[202], _ln[202], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_399, "wait", ref _mc400[225], ((V)(300D))), "rest", ref _mc400[226], ((V)(450D))), "done", ref _mc400[227]);
return default;
}, 0, "", true), V.Undef), ((V)("Cherry flip")), ((V)("Looks up at his cherry, wiggles it, then flips it up and catches it."))), Lit(ref _sh[205], _ln[205], ((V)(0.6))), Lit(ref _sh[207], _ln[207], ((V)(1000D)), Lit(ref _sh[206], _ln[206], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.09)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.9)), ((V)("o"))), Arr(((V)(380D)), ((V)(0D)), ((V)("i"))))))), Lit(ref _sh[236], _ln[236], Arr(Call(Fn((V _arrowThis407, int _argc401, V _a403, V _a404, V _a405, V _a406, V[] _rest402) => {
MC[] _mc421 = _mc;
IC[] _ic410 = _ic;
V t_408 = default;
V a_409 = default;
t_408 = Call(TL_9, V.Undef, Lit(ref _sh[209], _ln[209], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
a_409 = GetC(t_408, "t", ref _ic410[24]);
Call(jump_15, V.Undef, t_408, Lit(ref _sh[210], _ln[210], ((V)(8D)), ((V)(140D)), ((V)(200D)), ((V)(0.14)), ((V)(45D)), (true ? V.True : V.False)));
Call(jump_15, V.Undef, t_408, Lit(ref _sh[211], _ln[211], ((V)(8D)), ((V)(120D)), ((V)(200D)), ((V)(0.14)), ((V)(45D))));
Call(para_25, V.Undef, t_408, a_409, Fn((V _arrowThis418, int _argc411, V u_417, V _a414, V _a415, V _a416, V[] _rest412) => {
MC[] _mc420 = _mc;
IC[] _ic419 = _ic;
return InvokeC(InvokeC(u_417, "to", ref _mc420[228], ((V)(300D)), Lit(ref _sh[213], _ln[213], ((V)(1.5)), ((V)(1.5)), ((V)(1D))), ((V)("o"))), "to", ref _mc420[229], ((V)(((ToNum(GetC(t_408, "t", ref _ic419[25])) - ToNum(a_409)) - 300D))), Lit(ref _sh[212], _ln[212], ((V)(0.4))), ((V)("io")));
}, 1, "", true));
InvokeC(t_408, "to", ref _mc421[230], ((V)(400D)), Lit(ref _sh[214], _ln[214], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_26, V.Undef, t_408);
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Bouncy hops with his pearls popping and swirling and his straw wiggling."))), Arr(Call(Fn((V _arrowThis428, int _argc422, V _a424, V _a425, V _a426, V _a427, V[] _rest423) => {
MC[] _mc430 = _mc;
V t_429 = default;
t_429 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_429, "wait", ref _mc430[231], ((V)(150D))), "to", ref _mc430[232], ((V)(70D)), Lit(ref _sh[218], _ln[218], ((V)(1D)), ((V)(0.45)), ((V)(0.7)), ((V)(0.08)), ((V)(1.4)), ((V)(2D))), ((V)("o"))), "to", ref _mc430[233], ((V)(200D)), Lit(ref _sh[217], _ln[217], ((V)(4D)), ((V)((-0.1)))), ((V)("o"))), "to", ref _mc430[234], ((V)(200D)), Lit(ref _sh[216], _ln[216], ((V)(0D)), ((V)(0.06))), ((V)("i"))), "to", ref _mc430[235], ((V)(200D)), Lit(ref _sh[215], _ln[215], ((V)(0D)), ((V)(0.3))), ((V)("io"))), "wait", ref _mc430[236], ((V)(400D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_429, "to", ref _mc430[237], ((V)(500D)), Lit(ref _sh[221], _ln[221], ((V)(0D)), ((V)(0D)), ((V)(0.3))), ((V)("io"))), "to", ref _mc430[238], ((V)(300D)), Lit(ref _sh[220], _ln[220], ((V)((-0.7)))), ((V)("o"))), "wait", ref _mc430[239], ((V)(250D))), "to", ref _mc430[240], ((V)(300D)), Lit(ref _sh[219], _ln[219], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_429, "rest", ref _mc430[241], ((V)(450D))), "done", ref _mc430[242]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("His straw shoots up and the pearls jump, then everything settles back down."))), Arr(Call(Fn((V _arrowThis437, int _argc431, V _a433, V _a434, V _a435, V _a436, V[] _rest432) => {
MC[] _mc439 = _mc;
V t_438 = default;
t_438 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(t_438, "to", ref _mc439[243], ((V)(150D)), Lit(ref _sh[223], _ln[223], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc439[244], ((V)(320D)), Lit(ref _sh[222], _ln[222], ((V)(0.36)), ((V)(0.9)), ((V)(22D)), ((V)(22D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc439[245], ((V)(400D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_438, "to", ref _mc439[246], ((V)(110D)), Lit(ref _sh[226], _ln[226], ((V)((-0.16))), ((V)(0D)), ((V)(0.8)), ((V)(1.5)), ((V)(0D)), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "e", ref _mc439[247], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(3D))), "to", ref _mc439[248], ((V)(300D)), Lit(ref _sh[225], _ln[225], ((V)(0D)), ((V)(0.05))), ((V)("io"))), "to", ref _mc439[249], ((V)(300D)), Lit(ref _sh[224], _ln[224], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_26, V.Undef, t_438);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed, a pearl rides up his straw and pops out the top with bubbles."))), Arr(Call(Fn((V _arrowThis446, int _argc440, V _a442, V _a443, V _a444, V _a445, V[] _rest441) => {
MC[] _mc448 = _mc;
V t_447 = default;
t_447 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_447, "to", ref _mc448[250], ((V)(350D)), Lit(ref _sh[230], _ln[230], ((V)(0.3)), ((V)((-0.8))), ((V)(0.1))), ((V)("io"))), "to", ref _mc448[251], ((V)(300D)), Lit(ref _sh[229], _ln[229], ((V)(1D)), ((V)(0.5)), ((V)(0.1))), ((V)("io"))), "wait", ref _mc448[252], ((V)(900D))), "to", ref _mc448[253], ((V)(200D)), Lit(ref _sh[228], _ln[228], ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0.6))), ((V)("io"))), "to", ref _mc448[254], ((V)(300D)), Lit(ref _sh[227], _ln[227], ((V)(0D)), ((V)(0.05))), ((V)("io"))), "e", ref _mc448[255], ((V)("gulp")));
InvokeC(InvokeC(InvokeC(t_447, "to", ref _mc448[256], ((V)(300D)), Lit(ref _sh[232], _ln[232], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1.5))), ((V)("io"))), "wait", ref _mc448[257], ((V)(600D))), "to", ref _mc448[258], ((V)(400D)), Lit(ref _sh[231], _ln[231], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_447, "wait", ref _mc448[259], ((V)(200D))), "rest", ref _mc448[260], ((V)(450D))), "done", ref _mc448[261]);
return default;
}, 0, "", true), V.Undef), ((V)("Slurp")), ((V)("Sips from his own straw (a pearl rides up), gulps, and his pearls swirl happily."))), Lit(ref _sh[233], _ln[233], ((V)(0.8)), ((V)(0.6))), Lit(ref _sh[235], _ln[235], ((V)(1000D)), Lit(ref _sh[234], _ln[234], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.07)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)(1.5)), ((V)("o"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("bubble")), ((V)("head")), ((V)(2D)))))), Lit(ref _sh[267], _ln[267], Arr(Call(Fn((V _arrowThis455, int _argc449, V _a451, V _a452, V _a453, V _a454, V[] _rest450) => {
MC[] _mc457 = _mc;
V t_456 = default;
t_456 = Call(TL_9, V.Undef, Lit(ref _sh[237], _ln[237], ((V)(1D)), ((V)(1D)), ((V)(0.25))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_456, "to", ref _mc457[262], ((V)(300D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-15D)))), Lit(ref _sh[241], _ln[241], ((V)(20D)), ((V)(0.9)))), ((V)("io"))), "to", ref _mc457[263], ((V)(140D)), Lit(ref _sh[240], _ln[240], ((V)(0.3)), ((V)(0.5)), ((V)((-0.2)))), ((V)("o"))), "to", ref _mc457[264], ((V)(220D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)((-4D))), ((V)((-10D)))), Lit(ref _sh[239], _ln[239], ((V)(80D)), ((V)(0.25)), ((V)(1D)), ((V)(0D)))), ((V)("o"))), "e", ref _mc457[265], ((V)("emit")), ((V)("spark")), ((V)("pawR")), ((V)(3D))), "e", ref _mc457[266], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc457[267], ((V)(300D))), "to", ref _mc457[268], ((V)(300D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[238], _ln[238], ((V)(0D)), ((V)(0D)))), ((V)("io")));
Call(jump_15, V.Undef, t_456, Lit(ref _sh[242], _ln[242], ((V)(5D)), ((V)(140D)), ((V)(180D)), ((V)(0.12)), ((V)(30D))));
return Call(loopN_26, V.Undef, t_456);
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("A chef's kiss - fingers to his lips and flung open with sparkles - then a proud little hop."))), Arr(Call(Fn((V _arrowThis464, int _argc458, V _a460, V _a461, V _a462, V _a463, V[] _rest459) => {
MC[] _mc466 = _mc;
V t_465 = default;
t_465 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_465, "wait", ref _mc466[269], ((V)(150D))), "to", ref _mc466[270], ((V)(80D)), Lit(ref _sh[245], _ln[245], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(0.08))), ((V)("o"))), "to", ref _mc466[271], ((V)(180D)), Lit(ref _sh[244], _ln[244], ((V)(5D)), ((V)((-0.12))), ((V)(60D)), ((V)(60D))), ((V)("o"))), "to", ref _mc466[272], ((V)(200D)), Lit(ref _sh[243], _ln[243], ((V)(0D)), ((V)(0.06))), ((V)("i")));
InvokeC(Invoke(InvokeC(t_465, "to", ref _mc466[273], ((V)(300D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)((-4D))), ((V)((-30D)))), Lit(ref _sh[249], _ln[249], ((V)(0D)), ((V)(150D)), ((V)(150D)), ((V)(4D)))), ((V)("io"))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[247], _ln[247], ((V)(6D)), ((V)(142D)), ((V)(142D))), Lit(ref _sh[248], _ln[248], ((V)(2D)), ((V)(150D)), ((V)(150D))), ((V)("io"))), "to", ref _mc466[274], ((V)(350D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[246], _ln[246], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D)))), ((V)("io")));
return InvokeC(InvokeC(t_465, "rest", ref _mc466[275], ((V)(450D))), "done", ref _mc466[276]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Jumps and grabs his chef hat with both paws to keep it on, then straightens it."))), Arr(Call(Fn((V _arrowThis473, int _argc467, V _a469, V _a470, V _a471, V _a472, V[] _rest468) => {
MC[] _mc475 = _mc;
V t_474 = default;
t_474 = Call(TL_9, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_474, "to", ref _mc475[277], ((V)(150D)), Lit(ref _sh[251], _ln[251], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc475[278], ((V)(320D)), Lit(ref _sh[250], _ln[250], ((V)(0.42)), ((V)(0.9)), ((V)(24D)), ((V)(24D))), ((V)("io"))), "e", ref _mc475[279], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(3D))), "wait", ref _mc475[280], ((V)(300D)));
InvokeC(t_474, "to", ref _mc475[281], ((V)(300D)), Lit(ref _sh[252], _ln[252], ((V)(0.1)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_476 = 0;
i_476 = 0D;
while (true) {
if (!((i_476 < 2D))) break;
InvokeC(InvokeC(t_474, "to", ref _mc475[282], ((V)(150D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(8D)), ((V)(4D))), Lit(ref _sh[254], _ln[254], ((V)(0.12)))), ((V)("io"))), "to", ref _mc475[283], ((V)(180D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[253], _ln[253], ((V)((0.04 * (1D - i_476)))))), ((V)("io")));
i_476++;
}
}
InvokeC(InvokeC(t_474, "to", ref _mc475[284], ((V)(200D)), Lit(ref _sh[256], _ln[256], ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc475[285], ((V)(200D)), Lit(ref _sh[255], _ln[255], ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_26, V.Undef, t_474);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Flattened like dough with a puff of flour, then pats himself back into shape."))), Arr(Call(Fn((V _arrowThis484, int _argc478, V _a480, V _a481, V _a482, V _a483, V[] _rest479) => {
MC[] _mc486 = _mc;
V t_485 = default;
t_485 = Call(TL_9, V.Undef);
Invoke(InvokeC(t_485, "to", ref _mc486[286], ((V)(350D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-15D)))), Lit(ref _sh[259], _ln[259], ((V)(20D)), ((V)((-0.05))), ((V)(0.4)))), ((V)("io"))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[257], _ln[257], ((V)(0.2)), ((V)(0.6))), Lit(ref _sh[258], _ln[258], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_485, "to", ref _mc486[287], ((V)(400D)), Lit(ref _sh[260], _ln[260], ((V)(0.85)), ((V)(6D)), ((V)(0.1))), ((V)("io"))), "wait", ref _mc486[288], ((V)(400D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_485, "to", ref _mc486[289], ((V)(140D)), Lit(ref _sh[263], _ln[263], ((V)(0.3)), ((V)(0.5)), ((V)((-0.2)))), ((V)("o"))), "to", ref _mc486[290], ((V)(220D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)((-4D))), ((V)((-10D)))), Lit(ref _sh[262], _ln[262], ((V)(80D)), ((V)(0.25)), ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("o"))), "e", ref _mc486[291], ((V)("emit")), ((V)("spark")), ((V)("pawR")), ((V)(3D))), "wait", ref _mc486[292], ((V)(300D))), "to", ref _mc486[293], ((V)(300D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[261], _ln[261], ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0D)))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_485, "wait", ref _mc486[294], ((V)(200D))), "rest", ref _mc486[295], ((V)(450D))), "done", ref _mc486[296]);
return default;
}, 0, "", true), V.Undef), ((V)("Taste test")), ((V)("Tastes something from his paw, thinks about it, then a proud chef's kiss."))), Lit(ref _sh[264], _ln[264], ((V)(0.4))), Lit(ref _sh[266], _ln[266], ((V)(1100D)), Lit(ref _sh[265], _ln[265], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(1D)), ((V)("o"))), Arr(((V)(800D)), ((V)(1D))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("dust")), ((V)("body")), ((V)(2D)))))));
eyes_29 = Fn((V _arrowThis495, int _argc487, V t_493, V d_494, V _a491, V _a492, V[] _rest488) => {
MC[] _mc496 = _mc;
return InvokeC(InvokeC(t_493, "to", ref _mc496[297], ((V)(110D)), Lit(ref _sh[269], _ln[269], ((V)((ToNum(d_494) * 0.9)))), ((V)("o"))), "e", ref _mc496[298], ((V)("blink")));
}, 2, "", true);
DANCES_30 = Lit(ref _sh[465], _ln[465], Arr(Call(Fn((V _arrowThis503, int _argc497, V _a499, V _a500, V _a501, V _a502, V[] _rest498) => {
MC[] _mc517 = _mc;
IC[] _ic518 = _ic;
V t_504 = default;
double B_505 = 0;
V a_506 = default;
t_504 = Call(TL_9, V.Undef, Lit(ref _sh[270], _ln[270], ((V)(0.9)), ((V)(1D))));
B_505 = 520D;
InvokeC(Arr(((V)(0.12)), ((V)(0.24)), ((V)(0.36))), "forEach", ref _mc517[301], Fn((V _arrowThis515, int _argc507, V v_513, V i_514, V _a511, V _a512, V[] _rest508) => {
MC[] _mc516 = _mc;
return InvokeC(InvokeC(t_504, "to", ref _mc516[299], ((V)(200D)), Lit(ref _sh[271], _ln[271], v_513, ((V)((20D - (ToNum(i_514) * 10D)))), ((V)((20D - (ToNum(i_514) * 10D)))), ((V)((SEqN(i_514, 2D) ? 0.6 : 0D)))), ((V)("o"))), "wait", ref _mc516[300], ((V)((B_505 - 200D))));
}, 2, "", true));
InvokeC(InvokeC(InvokeC(InvokeC(t_504, "to", ref _mc517[302], ((V)(1400D)), Lit(ref _sh[274], _ln[274], ((V)((-0.2))), ((V)(2D)), ((V)(150D)), ((V)(150D)), ((V)(0D)), ((V)(0.3))), ((V)("o"))), "e", ref _mc517[303], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "to", ref _mc517[304], ((V)(240D)), Lit(ref _sh[273], _ln[273], ((V)((-0.24)))), ((V)("io"))), "to", ref _mc517[305], ((V)(300D)), Lit(ref _sh[272], _ln[272], ((V)((-0.19)))), ((V)("io")));
Call(swing_17, V.Undef, t_504, ((V)(2000D)), ((V)(3D)), Lit(ref _sh[275], _ln[275], ((V)(7D)), ((V)(1.4)), ((V)((-3D))), ((V)(12D)), ((V)((-12D)))), ((V)("io")));
InvokeC(t_504, "to", ref _mc517[306], ((V)(320D)), Lit(ref _sh[276], _ln[276], ((V)(0.14)), ((V)(0D)), ((V)(30D)), ((V)(30D)), ((V)(0D))), ((V)("i")));
Call(land_20, V.Undef, t_504, ((V)(0.16)), ((V)(4D)), ((V)(360D)));
Call(eyes_29, V.Undef, t_504, ((V)(1D)));
a_506 = GetC(t_504, "t", ref _ic518[26]);
InvokeC(InvokeC(t_504, "to", ref _mc517[307], ((V)(1800D)), Lit(ref _sh[278], _ln[278], ((V)(360D)), ((V)(60D)), ((V)(60D))), ((V)("io"))), "to", ref _mc517[308], ((V)(1D)), Lit(ref _sh[277], _ln[277], ((V)(0D))), ((V)("l")));
InvokeC(t_504, "at", ref _mc517[309], a_506);
Call(steps_18, V.Undef, t_504, ((V)(1800D)), ((V)(4D)), ((V)(2D)));
InvokeC(Arr(((V)(0D)), ((V)(600D)), ((V)(1200D))), "forEach", ref _mc517[312], Fn((V _arrowThis526, int _argc519, V d_525, V _a522, V _a523, V _a524, V[] _rest520) => {
MC[] _mc527 = _mc;
return InvokeC(InvokeC(t_504, "at", ref _mc527[310], Add(a_506, d_525)), "e", ref _mc527[311], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(2D)));
}, 1, "", true));
InvokeC(InvokeC(t_504, "at", ref _mc517[313], Add(a_506, ((V)(1801D)))), "to", ref _mc517[314], ((V)(250D)), Lit(ref _sh[279], _ln[279], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_504, "to", ref _mc517[315], ((V)(300D)), Lit(ref _sh[281], _ln[281], ((V)((-0.1))), ((V)(2D)), ((V)(165D)), ((V)(165D))), ((V)("o"))), "to", ref _mc517[316], ((V)(160D)), Lit(ref _sh[280], _ln[280], ((V)(0.45)), ((V)(0D)), ((V)(10D)), ((V)(10D)), ((V)(1D))), ((V)("i"))), "e", ref _mc517[317], ((V)("emit")), ((V)("dust")), ((V)("footL")), ((V)(3D))), "e", ref _mc517[318], ((V)("emit")), ((V)("dust")), ((V)("footR")), ((V)(3D))), "wait", ref _mc517[319], ((V)(400D)));
InvokeC(InvokeC(InvokeC(t_504, "to", ref _mc517[320], ((V)(1500D)), Lit(ref _sh[282], _ln[282], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "e", ref _mc517[321], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))), "wait", ref _mc517[322], ((V)(250D)));
return InvokeC(InvokeC(t_504, "rest", ref _mc517[323], ((V)(300D))), "loop", ref _mc517[324], Lit(ref _sh[283], _ln[283], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Marshmallow Mellow")), ((V)("Memory-foam steps down, one long slow rise to tall, a taffy stretch sway, a pillow flop, turns on the roasting stick in a puff of steam, gets squashed into a s'more and slowly rises again."))), Arr(Call(Fn((V _arrowThis534, int _argc528, V _a530, V _a531, V _a532, V _a533, V[] _rest529) => {
MC[] _mc537 = _mc;
V t_535 = default;
double B_536 = 0;
t_535 = Call(TL_9, V.Undef, Lit(ref _sh[284], _ln[284], ((V)(0.9)), ((V)(1D))));
B_536 = 500D;
InvokeC(InvokeC(t_535, "to", ref _mc537[325], ((V)(300D)), Lit(ref _sh[285], _ln[285], ((V)(0.22)), ((V)((-6D))), ((V)((-6D))), ((V)(0.5))), ((V)("io"))), "wait", ref _mc537[326], ((V)(200D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_535, "to", ref _mc537[327], ((V)(700D)), Lit(ref _sh[288], _ln[288], ((V)(0.08)), ((V)(20D)), ((V)(20D))), ((V)("o"))), "e", ref _mc537[328], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(2D))), "wait", ref _mc537[329], ((V)(150D))), "to", ref _mc537[330], ((V)(800D)), Lit(ref _sh[287], _ln[287], ((V)((-0.12))), ((V)(1D)), ((V)(60D)), ((V)(60D)), ((V)(0D)), ((V)(0.3))), ((V)("o"))), "e", ref _mc537[331], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(3D))), "to", ref _mc537[332], ((V)(300D)), Lit(ref _sh[286], _ln[286], ((V)((-0.08))), ((V)(0D))), ((V)("io")));
{
double i_538 = 0;
i_538 = 0D;
while (true) {
if (!((i_538 < 4D))) break;
double d_540 = 0;
d_540 = (NumTruthy((i_538 % 2D)) ? 1D : (-1D));
Call(jump_15, V.Undef, t_535, Lit(ref _sh[291], _ln[291], ((V)(5D)), ((V)(120D)), ((V)(170D)), ((V)(0.14)), ((V)(50D)), ((i_538 < 3D) ? V.True : V.False), Lit(ref _sh[289], _ln[289], ((V)((d_540 * 5D))), ((V)(((-d_540) * 3D)))), Lit(ref _sh[290], _ln[290], ((V)(0D)), ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(2D))))));
i_538++;
}
}
Call(swing_17, V.Undef, t_535, ((V)(2000D)), ((V)(3D)), Lit(ref _sh[292], _ln[292], ((V)(0.55)), ((V)(5D)), ((V)((-2D))), ((V)(25D)), ((V)((-25D)))), ((V)("io")));
InvokeC(InvokeC(Invoke(InvokeC(Invoke(InvokeC(InvokeC(t_535, "to", ref _mc537[333], ((V)(500D)), Lit(ref _sh[297], _ln[297], ((V)(1D)), ((V)((-0.05))), ((V)(1D)), ((V)(0.4))), ((V)("io"))), "to", ref _mc537[334], ((V)(150D)), Lit(ref _sh[296], _ln[296], ((V)((-0.2))), ((V)(0.3)), ((V)(0.45)), ((V)(0.8))), ((V)("o"))), "em", ((V)(1000D)), ((V)(140D)), ((V)("steam")), ((V)("head")), ((V)(1D))), "e", ref _mc537[335], ((V)("emit")), ((V)("note")), ((V)("head"))), "osc", ((V)(1000D)), ((V)(5D)), Lit(ref _sh[294], _ln[294], ((V)(2.2)), ((V)((-0.08)))), Lit(ref _sh[295], _ln[295], ((V)(1D)), ((V)((-0.04)))), ((V)("io"))), "e", ref _mc537[336], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc537[337], ((V)(300D)), Lit(ref _sh[293], _ln[293], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_535, "to", ref _mc537[338], ((V)(260D)), Lit(ref _sh[298], _ln[298], ((V)(0.18)), ((V)((-6D))), ((V)((-1.5))), ((V)(30D)), ((V)(30D))), ((V)("i")));
Call(jelly_19, V.Undef, t_535, ((V)(0.12)), ((V)(3D)), ((V)(320D)));
InvokeC(t_535, "to", ref _mc537[339], ((V)(300D)), Lit(ref _sh[299], _ln[299], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_15, V.Undef, t_535, Lit(ref _sh[300], _ln[300], ((V)(8D)), ((V)(200D)), ((V)(240D)), ((V)(0.2)), ((V)(70D)), Arr(Arr(((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))), Arr(((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(3D))))));
return InvokeC(InvokeC(t_535, "rest", ref _mc537[340], ((V)(300D))), "loop", ref _mc537[341], Lit(ref _sh[301], _ln[301], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Steamer Proof")), ((V)("Rises like proofing dough in two steamy breaths, bounces in the steamer basket, wrings his pleats in a pinch-and-twist, whistles like a kettle with steam streaming out, a pillowy plop and a proud hop."))), Arr(Call(Fn((V _arrowThis547, int _argc541, V _a543, V _a544, V _a545, V _a546, V[] _rest542) => {
MC[] _mc551 = _mc;
IC[] _ic552 = _ic;
V t_548 = default;
double B_549 = 0;
V a_550 = default;
t_548 = Call(TL_9, V.Undef, Lit(ref _sh[302], _ln[302], ((V)(0.9))));
B_549 = 500D;
Call(eyes_29, V.Undef, t_548, ((V)((-1D))));
InvokeC(InvokeC(InvokeC(t_548, "to", ref _mc551[342], ((V)(200D)), Lit(ref _sh[305], _ln[305], ((V)(6D)), ((V)(0.06))), ((V)("io"))), "to", ref _mc551[343], ((V)(900D)), Lit(ref _sh[304], _ln[304], ((V)((-6D))), ((V)((-32D))), ((V)(2D))), ((V)("io"))), "to", ref _mc551[344], ((V)(250D)), Lit(ref _sh[303], _ln[303], ((V)((-28D))), ((V)(0D))), ((V)("io")));
Call(eyes_29, V.Undef, t_548, ((V)(1D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_548, "to", ref _mc551[345], ((V)(1200D)), Lit(ref _sh[309], _ln[309], ((V)(6D)), ((V)(32D)), ((V)(2D))), ((V)("io"))), "to", ref _mc551[346], ((V)(250D)), Lit(ref _sh[308], _ln[308], ((V)(28D)), ((V)(0D))), ((V)("io"))), "to", ref _mc551[347], ((V)(800D)), Lit(ref _sh[307], _ln[307], ((V)(0D)), ((V)((-4D))), ((V)(0D))), ((V)("io"))), "to", ref _mc551[348], ((V)(250D)), Lit(ref _sh[306], _ln[306], ((V)(0D))), ((V)("io")));
InvokeC(t_548, "to", ref _mc551[349], ((V)(260D)), Lit(ref _sh[310], _ln[310], ((V)((-0.4))), ((V)(0.1)), ((V)(40D)), ((V)(40D))), ((V)("io")));
a_550 = GetC(t_548, "t", ref _ic552[27]);
InvokeC(InvokeC(t_548, "to", ref _mc551[350], ((V)(1500D)), Lit(ref _sh[312], _ln[312], ((V)(1080D)), ((V)(2D)), ((V)(0D)), ((V)((-0.04)))), ((V)("o"))), "to", ref _mc551[351], ((V)(1D)), Lit(ref _sh[311], _ln[311], ((V)(0D))), ((V)("l")));
InvokeC(t_548, "at", ref _mc551[352], Add(a_550, ((V)(1300D))));
InvokeC(Arr(((V)(10D)), ((V)((-8D))), ((V)(6D)), ((V)((-4D))), ((V)(2D)), ((V)(0D))), "forEach", ref _mc551[354], Fn((V _arrowThis560, int _argc553, V v_559, V _a556, V _a557, V _a558, V[] _rest554) => {
MC[] _mc561 = _mc;
return InvokeC(t_548, "to", ref _mc561[353], ((V)(140D)), Lit(ref _sh[313], _ln[313], v_559, ((V)((Truthy(v_559) ? 1D : 0D))), ((V)((Truthy(v_559) ? 0.6 : 0D)))), ((V)("io")));
}, 1, "", true));
InvokeC(InvokeC(t_548, "to", ref _mc551[355], ((V)(200D)), Lit(ref _sh[314], _ln[314], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc551[356], ((V)("emit")), ((V)("sprinkle")), ((V)("head")), ((V)(3D)));
{
double i_562 = 0;
i_562 = 0D;
while (true) {
if (!((i_562 < 8D))) break;
double an_564 = 0;
an_564 = (((i_562 + 1D) * System.Math.PI) / 2D);
InvokeC(t_548, "to", ref _mc551[357], ((V)((B_549 / 2D))), Lit(ref _sh[315], _ln[315], ((V)((3D * FdLibm.Sin(an_564)))), ((V)((5D * FdLibm.Cos(an_564)))), ((V)(((-2D) * FdLibm.Sin(an_564)))), ((V)(50D)), ((V)(50D))), ((V)("io")));
i_562++;
}
}
InvokeC(t_548, "to", ref _mc551[358], ((V)(250D)), Lit(ref _sh[316], _ln[316], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_548, "to", ref _mc551[359], ((V)(300D)), Lit(ref _sh[318], _ln[318], ((V)(0.28)), ((V)((-0.25))), ((V)((-1D)))), ((V)("io"))), "e", ref _mc551[360], ((V)("emit")), ((V)("coffee")), ((V)("body")), ((V)(4D))), "wait", ref _mc551[361], ((V)(200D))), "to", ref _mc551[362], ((V)(240D)), Lit(ref _sh[317], _ln[317], ((V)((-0.08))), ((V)(0.05)), ((V)(1D))), ((V)("o")));
Call(shake_16, V.Undef, t_548, Lit(ref _sh[319], _ln[319], ((V)(85D)), Arr(((V)(0.6)), ((V)(1D)), ((V)(0.8)), ((V)(0.5)), ((V)(0.25))), ((V)(0.2)), ((V)(4D)), ((V)(1D)), ((V)(0.1))));
InvokeC(InvokeC(t_548, "e", ref _mc551[363], ((V)("emit")), ((V)("coffee")), ((V)("body")), ((V)(3D))), "e", ref _mc551[364], ((V)("emit")), ((V)("sprinkle")), ((V)("head")), ((V)(3D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_548, "to", ref _mc551[365], ((V)(200D)), Lit(ref _sh[322], _ln[322], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc551[366], ((V)(160D)), Lit(ref _sh[321], _ln[321], ((V)(1D)), ((V)(1D))), ((V)("io"))), "e", ref _mc551[367], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc551[368], ((V)(300D))), "to", ref _mc551[369], ((V)(200D)), Lit(ref _sh[320], _ln[320], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_548, "rest", ref _mc551[370], ((V)(300D))), "loop", ref _mc551[371], Lit(ref _sh[323], _ln[323], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Coin Spin Roll")), ((V)("Rolls away like a wheel and back, spins like a coin on a table (front, thin edge, back) and wobbles down like one, a bit dizzy, hula-hoops with his whole ring, dunks in coffee, shakes it off and winks."))), Arr(Call(Fn((V _arrowThis571, int _argc565, V _a567, V _a568, V _a569, V _a570, V[] _rest566) => {
MC[] _mc576 = _mc;
V t_572 = default;
double B_573 = 0;
t_572 = Call(TL_9, V.Undef, Lit(ref _sh[324], _ln[324], ((V)(0.9))));
B_573 = 480D;
{
double i_574 = 0;
i_574 = 0D;
while (true) {
if (!((i_574 < 4D))) break;
InvokeC(InvokeC(t_572, "to", ref _mc576[372], ((V)(150D)), Lit(ref _sh[326], _ln[326], ((V)(22D)), ((V)(22D)), ((V)((-0.06))), ((V)(1.2)), ((V)(50D)), ((V)(50D))), ((V)("o"))), "to", ref _mc576[373], ((V)((B_573 - 150D))), Lit(ref _sh[325], _ln[325], ((V)((-14D))), ((V)((-14D))), ((V)(0.08)), ((V)(0D)), ((V)(10D)), ((V)(10D))), ((V)("io")));
i_574++;
}
}
InvokeC(t_572, "to", ref _mc576[374], ((V)(200D)), Lit(ref _sh[327], _ln[327], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(Arr(((V)(1D)), ((V)((-1D)))), "forEach", ref _mc576[379], Fn((V _arrowThis584, int _argc577, V d_583, V _a580, V _a581, V _a582, V[] _rest578) => {
MC[] _mc585 = _mc;
Call(eyes_29, V.Undef, t_572, d_583);
InvokeC(InvokeC(InvokeC(InvokeC(t_572, "to", ref _mc585[375], ((V)(200D)), Lit(ref _sh[330], _ln[330], ((V)((ToNum(d_583) * 8D))), ((V)(((-ToNum(d_583)) * 8D))), ((V)(((-ToNum(d_583)) * 3D))), ((V)(((-ToNum(d_583)) * 2D)))), ((V)("io"))), "to", ref _mc585[376], ((V)(220D)), Lit(ref _sh[329], _ln[329], ((V)(((-ToNum(d_583)) * 24D))), ((V)((ToNum(d_583) * 24D))), ((V)((ToNum(d_583) * 7D))), ((V)((ToNum(d_583) * 4D))), ((V)((LtN(d_583, 0D) ? 70D : 10D))), ((V)((GtN(d_583, 0D) ? 70D : 10D)))), ((V)("o"))), "to", ref _mc585[377], ((V)(300D)), Lit(ref _sh[328], _ln[328], ((V)(((-ToNum(d_583)) * 18D))), ((V)((ToNum(d_583) * 18D))), ((V)((ToNum(d_583) * 5D))), ((V)((ToNum(d_583) * 3D)))), ((V)("io"))), "wait", ref _mc585[378], ((V)(200D)));
return default;
}, 1, "", true));
InvokeC(t_572, "to", ref _mc576[380], ((V)(300D)), Lit(ref _sh[331], _ln[331], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(Invoke(InvokeC(t_572, "to", ref _mc576[381], ((V)(300D)), Lit(ref _sh[335], _ln[335], ((V)(140D)), ((V)(140D)), ((V)(1.5)), ((V)(8D)), ((V)(8D)), ((V)(1D))), ((V)("o"))), "osc", ((V)(1400D)), ((V)(7D)), Lit(ref _sh[333], _ln[333], ((V)(128D)), ((V)(152D))), Lit(ref _sh[334], _ln[334], ((V)(152D)), ((V)(128D))), ((V)("io"))), "to", ref _mc576[382], ((V)(300D)), Lit(ref _sh[332], _ln[332], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(eyes_29, V.Undef, t_572, ((V)(1D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_572, "to", ref _mc576[383], ((V)(260D)), Lit(ref _sh[339], _ln[339], ((V)((-4D))), ((V)(0.06))), ((V)("io"))), "to", ref _mc576[384], ((V)(400D)), Lit(ref _sh[338], _ln[338], ((V)(28D)), ((V)(3D)), ((V)((-20D))), ((V)(20D)), ((V)(1D))), ((V)("o"))), "e", ref _mc576[385], ((V)("emit")), ((V)("salt")), ((V)("head")), ((V)(4D))), "wait", ref _mc576[386], ((V)(250D))), "to", ref _mc576[387], ((V)(380D)), Lit(ref _sh[337], _ln[337], ((V)((-5D))), ((V)(0D)), ((V)(8D)), ((V)((-8D))), ((V)(0D))), ((V)("io"))), "to", ref _mc576[388], ((V)(280D)), Lit(ref _sh[336], _ln[336], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_572, "to", ref _mc576[389], ((V)(150D)), Lit(ref _sh[340], _ln[340], ((V)(0.05))), ((V)("io")));
Call(shake_16, V.Undef, t_572, Lit(ref _sh[341], _ln[341], ((V)(80D)), Arr(((V)(0.5)), ((V)(0.9)), ((V)(1D)), ((V)(0.9)), ((V)(0.6)), ((V)(0.3))), ((V)(0.12)), ((V)(3D)), ((V)(14D)), ((V)(1D)), ((V)(0.06))));
InvokeC(t_572, "e", ref _mc576[390], ((V)("emit")), ((V)("salt")), ((V)("head")), ((V)(5D)));
InvokeC(t_572, "to", ref _mc576[391], ((V)(200D)), Lit(ref _sh[342], _ln[342], ((V)((-16D))), ((V)((-16D))), ((V)(0.12))), ((V)("io")));
Call(jump_15, V.Undef, t_572, Lit(ref _sh[345], _ln[345], ((V)(8D)), ((V)(140D)), ((V)(220D)), ((V)(0.16)), ((V)(80D)), Lit(ref _sh[343], _ln[343], ((V)(24D)), ((V)(24D))), Lit(ref _sh[344], _ln[344], ((V)(10D)), ((V)(10D))), Arr(Arr(((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))))));
InvokeC(t_572, "to", ref _mc576[392], ((V)(300D)), Lit(ref _sh[346], _ln[346], ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_572, "rest", ref _mc576[393], ((V)(300D))), "loop", ref _mc576[394], Lit(ref _sh[347], _ln[347], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Fry Fan Flip")), ((V)("His fries fan open and bunch shut on the beat, a hair flip one way then the other, a fry wave with jazz hands, he tips his box to pour and rights it, a salt-shaker shimmy and a fan-open ta-da."))), Arr(Call(Fn((V _arrowThis592, int _argc586, V _a588, V _a589, V _a590, V _a591, V[] _rest587) => {
MC[] _mc598 = _mc;
V t_593 = default;
double B_594 = 0;
t_593 = Call(TL_9, V.Undef, Lit(ref _sh[348], _ln[348], ((V)(0.9))));
B_594 = 500D;
{
double i_595 = 0;
i_595 = 0D;
while (true) {
if (!((i_595 < 4D))) break;
double d_597 = 0;
d_597 = (NumTruthy((i_595 % 2D)) ? 1D : (-1D));
InvokeC(InvokeC(InvokeC(t_593, "to", ref _mc598[395], ((V)((B_594 / 2D))), Lit(ref _sh[350], _ln[350], ((V)(0.8)), ((V)((-0.08))), ((V)((d_597 * 4D))), ((V)(55D)), ((V)(55D)), ((V)(0.4)), ((V)(1D))), ((V)("o"))), "e", ref _mc598[396], ((V)("emit")), ((V)("note")), ((V)("head")), ((V)(1D))), "to", ref _mc598[397], ((V)((B_594 / 2D))), Lit(ref _sh[349], _ln[349], ((V)(0D)), ((V)(0.1)), ((V)(0D)), ((V)(5D)), ((V)(5D)), ((V)(0D))), ((V)("io")));
i_595++;
}
}
InvokeC(t_593, "to", ref _mc598[398], ((V)(200D)), Lit(ref _sh[351], _ln[351], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(eyes_29, V.Undef, t_593, ((V)((-1D))));
InvokeC(InvokeC(t_593, "to", ref _mc598[399], ((V)(500D)), Lit(ref _sh[352], _ln[352], ((V)((-1.2))), ((V)((-5D))), ((V)((-3D)))), ((V)("io"))), "wait", ref _mc598[400], ((V)(150D)));
Call(eyes_29, V.Undef, t_593, ((V)(1D)));
InvokeC(InvokeC(InvokeC(t_593, "to", ref _mc598[401], ((V)(700D)), Lit(ref _sh[354], _ln[354], ((V)(1.2)), ((V)(5D)), ((V)(3D))), ((V)("io"))), "wait", ref _mc598[402], ((V)(150D))), "to", ref _mc598[403], ((V)(450D)), Lit(ref _sh[353], _ln[353], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_599 = 0;
i_599 = 0D;
while (true) {
if (!((i_599 < 4D))) break;
InvokeC(InvokeC(t_593, "to", ref _mc598[404], ((V)(110D)), Lit(ref _sh[356], _ln[356], ((V)((NumTruthy((i_599 % 2D)) ? (-0.9) : 0.9))), ((V)(0.03))), ((V)("o"))), "to", ref _mc598[405], ((V)(110D)), Lit(ref _sh[355], _ln[355], ((V)(0D)), ((V)(0D))), ((V)("io")));
i_599++;
}
}
InvokeC(t_593, "e", ref _mc598[406], ((V)("emit")), ((V)("crumb")), ((V)("body")), ((V)(2D)));
Call(eyes_29, V.Undef, t_593, ((V)(1D)));
Call(jump_15, V.Undef, t_593, Lit(ref _sh[359], _ln[359], ((V)(14D)), ((V)(240D)), ((V)(330D)), ((V)(0.24)), ((V)(90D)), ((V)(360D)), Lit(ref _sh[357], _ln[357], ((V)(1.2))), Lit(ref _sh[358], _ln[358], ((V)(0.3)))));
InvokeC(InvokeC(InvokeC(InvokeC(t_593, "to", ref _mc598[407], ((V)(80D)), Lit(ref _sh[361], _ln[361], ((V)(0D)), ((V)(0.25))), ((V)("o"))), "e", ref _mc598[408], ((V)("emit")), ((V)("crumb")), ((V)("body")), ((V)(4D))), "e", ref _mc598[409], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(3D))), "to", ref _mc598[410], ((V)(160D)), Lit(ref _sh[360], _ln[360], ((V)((-0.06))), ((V)(0D))), ((V)("io")));
Call(jelly_19, V.Undef, t_593, ((V)(0.08)), ((V)(3D)), ((V)(260D)));
InvokeC(InvokeC(InvokeC(t_593, "to", ref _mc598[411], ((V)(220D)), Lit(ref _sh[364], _ln[364], ((V)(0.35))), ((V)("io"))), "to", ref _mc598[412], ((V)(300D)), Lit(ref _sh[363], _ln[363], ((V)((-0.2)))), ((V)("io"))), "to", ref _mc598[413], ((V)(250D)), Lit(ref _sh[362], _ln[362], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_593, "to", ref _mc598[414], ((V)(160D)), Lit(ref _sh[366], _ln[366], ((V)(1D)), ((V)(1D))), ((V)("io"))), "e", ref _mc598[415], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc598[416], ((V)(300D))), "to", ref _mc598[417], ((V)(200D)), Lit(ref _sh[365], _ln[365], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_593, "rest", ref _mc598[418], ((V)(300D))), "loop", ref _mc598[419], Lit(ref _sh[367], _ln[367], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Burger Accordion")), ((V)("Squeezes his stack like an accordion (the layers open and shut, notes fly), fans his layers like a hand of cards, riffles them, flips like a patty with his layers spinning apart, slams the stack back and winks."))), Arr(Call(Fn((V _arrowThis607, int _argc601, V _a603, V _a604, V _a605, V _a606, V[] _rest602) => {
MC[] _mc623 = _mc;
IC[] _ic624 = _ic;
V t_608 = default;
double B_609 = 0;
V pops_610 = default;
V a_611 = default;
t_608 = Call(TL_9, V.Undef, Lit(ref _sh[368], _ln[368], ((V)(0.85))));
B_609 = 450D;
pops_610 = Arr(Lit(ref _sh[369], _ln[369], ((V)(6D)), ((V)(90D)), ((V)(0D))), Lit(ref _sh[370], _ln[370], ((V)((-6D))), ((V)(0D)), ((V)(90D))), Lit(ref _sh[371], _ln[371], ((V)(0D)), ((V)(90D)), ((V)(90D)), ((V)(1D))), Lit(ref _sh[372], _ln[372], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
{
double r_612 = 0;
r_612 = 0D;
while (true) {
if (!((r_612 < 2D))) break;
InvokeC(pops_610, "forEach", ref _mc623[423], Fn((V _arrowThis621, int _argc614, V p_620, V _a617, V _a618, V _a619, V[] _rest615) => {
MC[] _mc622 = _mc;
return InvokeC(InvokeC(InvokeC(t_608, "to", ref _mc622[420], ((V)(70D)), Call(o_13, V.Undef, p_620, Lit(ref _sh[374], _ln[374], ((V)(1.3)), ((V)((-0.03))))), ((V)("l"))), "e", ref _mc622[421], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(1D))), "to", ref _mc622[422], ((V)((B_609 - 70D))), Lit(ref _sh[373], _ln[373], ((V)(0.2)), ((V)(0D))), ((V)("o")));
}, 1, "", true));
r_612++;
}
}
InvokeC(Invoke(t_608, "osc", ((V)(1800D)), ((V)(6D)), Lit(ref _sh[376], _ln[376], ((V)(1.5)), ((V)((-0.02)))), Lit(ref _sh[377], _ln[377], ((V)(0D)), ((V)(0.02))), ((V)("io"))), "to", ref _mc623[424], ((V)(150D)), Lit(ref _sh[375], _ln[375], ((V)(0D))), ((V)("io")));
InvokeC(t_608, "to", ref _mc623[425], ((V)(1400D)), Lit(ref _sh[378], _ln[378], ((V)(1D)), ((V)(0.2)), ((V)(0.6)), ((V)(20D)), ((V)(20D))), ((V)("io")));
Call(swing_17, V.Undef, t_608, ((V)(1600D)), ((V)(3D)), Lit(ref _sh[379], _ln[379], ((V)(8D)), ((V)(1.5)), ((V)((-4D)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_608, "to", ref _mc623[426], ((V)(90D)), Lit(ref _sh[382], _ln[382], ((V)(0D)), ((V)((-0.1))), ((V)(1.5)), ((V)(0D)), ((V)(0.6)), ((V)(80D)), ((V)(80D))), ((V)("o"))), "e", ref _mc623[427], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "to", ref _mc623[428], ((V)(180D)), Lit(ref _sh[381], _ln[381], ((V)(0.04)), ((V)(0.5))), ((V)("io"))), "to", ref _mc623[429], ((V)(200D)), Lit(ref _sh[380], _ln[380], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(eyes_29, V.Undef, t_608, ((V)(1D)));
a_611 = GetC(t_608, "t", ref _ic624[28]);
InvokeC(InvokeC(t_608, "to", ref _mc623[430], ((V)(1600D)), Lit(ref _sh[384], _ln[384], ((V)(360D))), ((V)("io"))), "to", ref _mc623[431], ((V)(1D)), Lit(ref _sh[383], _ln[383], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(t_608, "at", ref _mc623[432], a_611), "to", ref _mc623[433], ((V)(700D)), Lit(ref _sh[385], _ln[385], ((V)(0.7))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_608, "at", ref _mc623[434], Add(a_611, ((V)(1601D)))), "to", ref _mc623[435], ((V)(250D)), Lit(ref _sh[388], _ln[388], ((V)(0.9)), ((V)(0.5)), ((V)(0D))), ((V)("o"))), "to", ref _mc623[436], ((V)(500D)), Lit(ref _sh[387], _ln[387], ((V)(0D)), ((V)(30D)), ((V)(30D))), ((V)("io"))), "to", ref _mc623[437], ((V)(300D)), Lit(ref _sh[386], _ln[386], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_608, "to", ref _mc623[438], ((V)(70D)), Lit(ref _sh[391], _ln[391], ((V)(1.2)), ((V)(4D)), ((V)(90D))), ((V)("l"))), "to", ref _mc623[439], ((V)(200D)), Lit(ref _sh[390], _ln[390], ((V)(0D)), ((V)(1D))), ((V)("o"))), "wait", ref _mc623[440], ((V)(300D))), "to", ref _mc623[441], ((V)(250D)), Lit(ref _sh[389], _ln[389], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_608, "rest", ref _mc623[442], ((V)(300D))), "loop", ref _mc623[443], Lit(ref _sh[392], _ln[392], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Snap and Melt")), ((V)("Stiff robot snaps with his segments flashing (a bar can't bend), a segment light show, melts into a gooey sway, SNAPS back into a bar, a foil twirl where his wrapper slips and he tugs it back up blushing, then a snap pose and a wink."))), Arr(Call(Fn((V _arrowThis631, int _argc625, V _a627, V _a628, V _a629, V _a630, V[] _rest626) => {
MC[] _mc638 = _mc;
IC[] _ic639 = _ic;
V t_632 = default;
double B_633 = 0;
V a_634 = default;
t_632 = Call(TL_9, V.Undef, Lit(ref _sh[393], _ln[393], ((V)(0.9))));
B_633 = 500D;
{
double i_635 = 0;
i_635 = 0D;
while (true) {
if (!((i_635 < 4D))) break;
double d_637 = 0;
d_637 = (NumTruthy((i_635 % 2D)) ? 1D : (-1D));
Call(eyes_29, V.Undef, t_632, ((V)(d_637)));
InvokeC(t_632, "to", ref _mc638[444], ((V)((B_633 - 110D))), Lit(ref _sh[394], _ln[394], ((V)((d_637 * 13D))), ((V)(((d_637 > 0D) ? 70D : 10D))), ((V)(((d_637 < 0D) ? 70D : 10D))), ((V)(1D)), ((V)(((-d_637) * 4D)))), ((V)("io")));
i_635++;
}
}
InvokeC(t_632, "to", ref _mc638[445], ((V)(350D)), Lit(ref _sh[395], _ln[395], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_632, "to", ref _mc638[446], ((V)(260D)), Lit(ref _sh[396], _ln[396], ((V)((-0.4))), ((V)(0.08))), ((V)("io")));
a_634 = GetC(t_632, "t", ref _ic639[29]);
InvokeC(InvokeC(t_632, "to", ref _mc638[447], ((V)(1800D)), Lit(ref _sh[398], _ln[398], ((V)(1080D)), ((V)(0D)), ((V)(0D)), ((V)(60D)), ((V)(60D))), ((V)("o"))), "to", ref _mc638[448], ((V)(1D)), Lit(ref _sh[397], _ln[397], ((V)(0D))), ((V)("l")));
Invoke(InvokeC(t_632, "at", ref _mc638[449], a_634), "osc", ((V)(1800D)), ((V)(6D)), Lit(ref _sh[399], _ln[399], ((V)(5D)), ((V)(1D))), Lit(ref _sh[400], _ln[400], ((V)((-5D))), ((V)(0D))), ((V)("io")));
InvokeC(t_632, "at", ref _mc638[450], Add(a_634, ((V)(1801D))));
InvokeC(Arr(((V)(8D)), ((V)((-6D))), ((V)(4D)), ((V)((-2D))), ((V)(0D))), "forEach", ref _mc638[452], Fn((V _arrowThis647, int _argc640, V v_646, V _a643, V _a644, V _a645, V[] _rest641) => {
MC[] _mc648 = _mc;
return InvokeC(t_632, "to", ref _mc648[451], ((V)(150D)), Lit(ref _sh[401], _ln[401], v_646), ((V)("io")));
}, 1, "", true));
InvokeC(t_632, "to", ref _mc638[453], ((V)(200D)), Lit(ref _sh[402], _ln[402], ((V)(0D)), ((V)(0D))), ((V)("io")));
a_634 = GetC(t_632, "t", ref _ic639[30]);
InvokeC(InvokeC(InvokeC(InvokeC(t_632, "to", ref _mc638[454], ((V)(1400D)), Lit(ref _sh[406], _ln[406], ((V)((-0.16))), ((V)(3D)), ((V)(360D)), ((V)(140D)), ((V)(140D)), ((V)(1D))), ((V)("io"))), "to", ref _mc638[455], ((V)(1D)), Lit(ref _sh[405], _ln[405], ((V)(0D))), ((V)("l"))), "to", ref _mc638[456], ((V)(400D)), Lit(ref _sh[404], _ln[404], ((V)(0.06)), ((V)(0D)), ((V)(20D)), ((V)(20D))), ((V)("i"))), "to", ref _mc638[457], ((V)(250D)), Lit(ref _sh[403], _ln[403], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_649 = 0;
i_649 = 0D;
while (true) {
if (!((i_649 < 3D))) break;
InvokeC(InvokeC(t_632, "to", ref _mc638[458], ((V)(140D)), Lit(ref _sh[408], _ln[408], ((V)(1.1)), ((V)((-0.9))), ((V)(0.12)), ((V)(0.04))), ((V)("o"))), "to", ref _mc638[459], ((V)(300D)), Lit(ref _sh[407], _ln[407], ((V)(0D)), ((V)((-0.2))), ((V)(0D)), ((V)(0D))), ((V)("i")));
i_649++;
}
}
InvokeC(t_632, "to", ref _mc638[460], ((V)(150D)), Lit(ref _sh[409], _ln[409], ((V)(0D)), ((V)(0.4))), ((V)("io")));
Call(shake_16, V.Undef, t_632, Lit(ref _sh[410], _ln[410], ((V)(70D)), Arr(((V)(0.4)), ((V)(0.8)), ((V)(1D)), ((V)(0.7)), ((V)(0.4)), ((V)(0.2))), ((V)(0.1)), ((V)(2D)), ((V)(0.5))));
InvokeC(InvokeC(InvokeC(InvokeC(t_632, "to", ref _mc638[461], ((V)(160D)), Lit(ref _sh[412], _ln[412], ((V)(0D)), ((V)(1D))), ((V)("io"))), "e", ref _mc638[462], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc638[463], ((V)(300D))), "to", ref _mc638[464], ((V)(200D)), Lit(ref _sh[411], _ln[411], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_632, "rest", ref _mc638[465], ((V)(300D))), "loop", ref _mc638[466], Lit(ref _sh[413], _ln[413], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Spinning Top Swirl")), ((V)("Rocks on the point of his cone with his arms out for balance, spins like a spinning top and wobbles down, swirls up tall like soft-serve, juggles his cherry, a cold shiver and a wink."))), Arr(Call(Fn((V _arrowThis657, int _argc651, V _a653, V _a654, V _a655, V _a656, V[] _rest652) => {
MC[] _mc661 = _mc;
IC[] _ic662 = _ic;
V t_658 = default;
double B_659 = 0;
V a_660 = default;
t_658 = Call(TL_9, V.Undef, Lit(ref _sh[414], _ln[414], ((V)(0.9))));
B_659 = 500D;
InvokeC(t_658, "to", ref _mc661[467], ((V)(200D)), Lit(ref _sh[415], _ln[415], ((V)(0.1)), ((V)(120D)), ((V)(120D)), ((V)(1D))), ((V)("io")));
Invoke(t_658, "osc", ((V)(1600D)), ((V)(8D)), Lit(ref _sh[416], _ln[416], ((V)(4D)), ((V)((-0.08))), ((V)(2D)), ((V)(1.5))), Lit(ref _sh[417], _ln[417], ((V)(0D)), ((V)(0.06)), ((V)(0.5)), ((V)((-1.5)))), ((V)("io")));
InvokeC(t_658, "to", ref _mc661[468], ((V)(250D)), Lit(ref _sh[418], _ln[418], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_658, "to", ref _mc661[469], ((V)(300D)), Lit(ref _sh[419], _ln[419], ((V)(1.4)), ((V)((-0.6)))), ((V)("o")));
Call(eyes_29, V.Undef, t_658, ((V)((-1D))));
InvokeC(InvokeC(t_658, "to", ref _mc661[470], ((V)(400D)), Lit(ref _sh[420], _ln[420], ((V)(1D)), ((V)((-0.15)))), ((V)("io"))), "wait", ref _mc661[471], ((V)(300D)));
Call(eyes_29, V.Undef, t_658, ((V)(1D)));
InvokeC(InvokeC(InvokeC(t_658, "to", ref _mc661[472], ((V)(500D)), Lit(ref _sh[422], _ln[422], ((V)((-1D))), ((V)(0.15))), ((V)("io"))), "wait", ref _mc661[473], ((V)(300D))), "to", ref _mc661[474], ((V)(400D)), Lit(ref _sh[421], _ln[421], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_658, "to", ref _mc661[475], ((V)(300D)), Lit(ref _sh[425], _ln[425], ((V)(1D)), ((V)(0.5)), ((V)(0.06))), ((V)("io"))), "wait", ref _mc661[476], ((V)(500D))), "to", ref _mc661[477], ((V)(100D)), Lit(ref _sh[424], _ln[424], ((V)(0D)), ((V)(0.9)), ((V)(1.5)), ((V)((-0.08))), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "e", ref _mc661[478], ((V)("emit")), ((V)("bubble")), ((V)("head")), ((V)(4D))), "to", ref _mc661[479], ((V)(350D)), Lit(ref _sh[423], _ln[423], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(eyes_29, V.Undef, t_658, ((V)(1D)));
a_660 = GetC(t_658, "t", ref _ic662[31]);
InvokeC(InvokeC(InvokeC(t_658, "to", ref _mc661[480], ((V)(1500D)), Lit(ref _sh[428], _ln[428], ((V)(360D)), ((V)(3D))), ((V)("io"))), "to", ref _mc661[481], ((V)(1D)), Lit(ref _sh[427], _ln[427], ((V)(0D))), ((V)("l"))), "to", ref _mc661[482], ((V)(500D)), Lit(ref _sh[426], _ln[426], ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_663 = 0;
i_663 = 0D;
while (true) {
if (!((i_663 < 4D))) break;
double d_665 = 0;
d_665 = (NumTruthy((i_663 % 2D)) ? 1D : (-1D));
InvokeC(InvokeC(t_658, "to", ref _mc661[483], ((V)(120D)), Lit(ref _sh[430], _ln[430], ((V)(2D)), ((V)(0.08)), ((V)((d_665 * 3D))), ((V)(((d_665 < 0D) ? 60D : 0D))), ((V)(((d_665 > 0D) ? 60D : 0D)))), ((V)("o"))), "to", ref _mc661[484], ((V)((B_659 - 120D))), Lit(ref _sh[429], _ln[429], ((V)(0.2)), ((V)(0D)), ((V)(0D))), ((V)("io")));
i_663++;
}
}
InvokeC(t_658, "to", ref _mc661[485], ((V)(200D)), Lit(ref _sh[431], _ln[431], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_15, V.Undef, t_658, Lit(ref _sh[434], _ln[434], ((V)(7D)), ((V)(150D)), ((V)(200D)), ((V)(0.14)), ((V)(70D)), Lit(ref _sh[432], _ln[432], ((V)(1.6)), ((V)(1D))), Lit(ref _sh[433], _ln[433], ((V)(0D)), ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))))));
return InvokeC(InvokeC(t_658, "rest", ref _mc661[486], ((V)(300D))), "loop", ref _mc661[487], Lit(ref _sh[435], _ln[435], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Bubble Tea Shaker")), ((V)("Shakes himself like a cocktail shaker with his pearls flying, his straw rises like a periscope and looks around, slurps a pearl up the straw and pops it out, a whirlpool twirl with the pearls swirling, pearl drums and a hop."))), Arr(Call(Fn((V _arrowThis672, int _argc666, V _a668, V _a669, V _a670, V _a671, V[] _rest667) => {
MC[] _mc678 = _mc;
IC[] _ic679 = _ic;
V t_673 = default;
double B_674 = 0;
V a_675 = default;
t_673 = Call(TL_9, V.Undef, Lit(ref _sh[436], _ln[436], ((V)(0.9))));
B_674 = 500D;
{
double i_676 = 0;
i_676 = 0D;
while (true) {
if (!((i_676 < 4D))) break;
InvokeC(InvokeC(InvokeC(t_673, "to", ref _mc678[488], ((V)(180D)), Lit(ref _sh[438], _ln[438], ((V)(120D)), ((V)(120D)), ((V)((-0.04))), ((V)(1D))), ((V)("io"))), "to", ref _mc678[489], ((V)((B_674 - 180D))), Lit(ref _sh[437], _ln[437], ((V)(15D)), ((V)(15D)), ((V)(0.24)), ((V)(0.5))), ((V)("i"))), "e", ref _mc678[490], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(1D)));
i_676++;
}
}
InvokeC(t_673, "to", ref _mc678[491], ((V)(250D)), Lit(ref _sh[439], _ln[439], ((V)(0.1)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(eyes_29, V.Undef, t_673, ((V)(1D)));
InvokeC(t_673, "to", ref _mc678[492], ((V)(260D)), Lit(ref _sh[440], _ln[440], ((V)(0.26)), ((V)((-0.1))), ((V)((-8D))), ((V)((-8D))), ((V)(0D))), ((V)("io")));
a_675 = GetC(t_673, "t", ref _ic679[32]);
InvokeC(InvokeC(t_673, "to", ref _mc678[493], ((V)(380D)), Lit(ref _sh[442], _ln[442], ((V)(10D))), ((V)("o"))), "to", ref _mc678[494], ((V)(380D)), Lit(ref _sh[441], _ln[441], ((V)(0D))), ((V)("i")));
InvokeC(InvokeC(InvokeC(InvokeC(t_673, "at", ref _mc678[495], a_675), "to", ref _mc678[496], ((V)(70D)), Lit(ref _sh[445], _ln[445], ((V)((-0.14)))), ((V)("o"))), "to", ref _mc678[497], ((V)(230D)), Lit(ref _sh[444], _ln[444], ((V)(0.32)), ((V)(165D)), ((V)(165D)), ((V)(0.5))), ((V)("io"))), "to", ref _mc678[498], ((V)(460D)), Lit(ref _sh[443], _ln[443], ((V)(0.26)), ((V)(120D)), ((V)(120D))), ((V)("io")));
InvokeC(InvokeC(t_673, "at", ref _mc678[499], a_675), "to", ref _mc678[500], ((V)(760D)), Lit(ref _sh[446], _ln[446], ((V)(720D))), ((V)("io")));
InvokeC(InvokeC(t_673, "at", ref _mc678[501], Add(a_675, ((V)(760D)))), "to", ref _mc678[502], ((V)(1D)), Lit(ref _sh[447], _ln[447], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(InvokeC(t_673, "to", ref _mc678[503], ((V)(80D)), Lit(ref _sh[449], _ln[449], ((V)(0.36)), ((V)(10D)), ((V)(10D))), ((V)("o"))), "e", ref _mc678[504], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(4D))), "to", ref _mc678[505], ((V)(150D)), Lit(ref _sh[448], _ln[448], ((V)((-0.12))), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(30D))), ((V)("o")));
Call(jelly_19, V.Undef, t_673, ((V)(0.09)), ((V)(3D)), ((V)(260D)));
InvokeC(t_673, "to", ref _mc678[506], ((V)(200D)), Lit(ref _sh[450], _ln[450], ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_680 = 0;
i_680 = 0D;
while (true) {
if (!((i_680 < 4D))) break;
double d_682 = 0;
d_682 = (NumTruthy((i_680 % 2D)) ? 1D : (-1D));
InvokeC(InvokeC(t_673, "to", ref _mc678[507], ((V)(140D)), Lit(ref _sh[452], _ln[452], ((V)(((-d_682) * 26D))), ((V)((d_682 * 26D))), ((V)((d_682 * 4D))), ((V)((d_682 * 0.7))), ((V)((-0.6)))), ((V)("o"))), "to", ref _mc678[508], ((V)((B_674 - 140D))), Lit(ref _sh[451], _ln[451], ((V)(((-d_682) * 18D))), ((V)((d_682 * 18D)))), ((V)("io")));
i_680++;
}
}
InvokeC(t_673, "to", ref _mc678[509], ((V)(250D)), Lit(ref _sh[453], _ln[453], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_673, "to", ref _mc678[510], ((V)(250D)), Lit(ref _sh[454], _ln[454], ((V)(70D)), ((V)(40D))), ((V)("io")));
a_675 = GetC(t_673, "t", ref _ic679[33]);
Invoke(t_673, "osc", ((V)(1400D)), ((V)(7D)), Lit(ref _sh[455], _ln[455], ((V)(100D)), ((V)(0.12))), Lit(ref _sh[456], _ln[456], ((V)(45D)), ((V)((-0.12)))), ((V)("io")));
InvokeC(t_673, "at", ref _mc678[511], a_675);
Call(steps_18, V.Undef, t_673, ((V)(1400D)), ((V)(4D)), ((V)(1.8)));
InvokeC(t_673, "to", ref _mc678[512], ((V)(250D)), Lit(ref _sh[457], _ln[457], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_673, "to", ref _mc678[513], ((V)(300D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-15D)))), Lit(ref _sh[461], _ln[461], ((V)(20D)), ((V)(0.9)))), ((V)("io"))), "to", ref _mc678[514], ((V)(140D)), Lit(ref _sh[460], _ln[460], ((V)(0.3)), ((V)(0.5)), ((V)((-0.2)))), ((V)("o"))), "to", ref _mc678[515], ((V)(220D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)((-4D))), ((V)((-10D)))), Lit(ref _sh[459], _ln[459], ((V)(80D)), ((V)(0.2)), ((V)(1D)), ((V)(0D)))), ((V)("o"))), "e", ref _mc678[516], ((V)("emit")), ((V)("spark")), ((V)("pawR")), ((V)(3D))), "wait", ref _mc678[517], ((V)(250D))), "to", ref _mc678[518], ((V)(300D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[458], _ln[458], ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_673, "to", ref _mc678[519], ((V)(400D)), Lit(ref _sh[463], _ln[463], ((V)((-0.25))), ((V)(0.06)), ((V)(20D)), ((V)((-20D))), ((V)(40D))), ((V)("io"))), "wait", ref _mc678[520], ((V)(300D))), "to", ref _mc678[521], ((V)(400D)), Lit(ref _sh[462], _ln[462], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_673, "rest", ref _mc678[522], ((V)(300D))), "loop", ref _mc678[523], Lit(ref _sh[464], _ln[464], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Pizza Dough Twirl")), ((V)("Kneads himself, gets tossed and spins flat like pizza dough in the air, pops back into a bun, his chef hat tips side to side on the beat, whisks and stirs, a chef's kiss and a hat-tip bow."))));
InvokeC(KEYS_22, "forEach", ref _mc57[524], Fn((V _arrowThis690, int _argc683, V k_689, V _a686, V _a687, V _a688, V[] _rest684) => {
IC[] _ic691 = _ic;
SetC(GetK(MOVES_28, k_689), "dance", GetK(DANCES_30, k_689), ref _ic691[34]);
return default;
}, 1, "", true));
InvokeC(KEYS_22, "forEach", ref _mc57[525], Fn((V _arrowThis699, int _argc692, V k_698, V _a695, V _a696, V _a697, V[] _rest693) => {
IC[] _ic700 = _ic;
SetC(GetK(MOVES_28, k_698), "look", Call(natF_23, V.Undef, ((V)(1D))), ref _ic700[35]);
return default;
}, 1, "", true));
SetC(R_8, "SNACKLIB", Lit(ref _sh[466], _ln[466], natF_23, KEYS_22), ref _ic31[36]);
Call(install_21, V.Undef, MOVES_28, CARDS_24);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
