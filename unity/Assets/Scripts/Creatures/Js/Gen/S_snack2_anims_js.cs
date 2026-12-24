// snack2-anims.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_snack2_anims_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(83);
_mc = NewMC(799);
_sh = new Shape[802];
_ln = new string[][] {
new string[] { "slip", "hug", "pop", "cfz", "pull", "flop", "ume", "nwr", "wob", "cap", "rl", "snap", "cork", "kt", "knot", "veg", "slurp", "lid", "fluff", "swirl" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "mustard", "popk", "cheese", "rice", "floss", "broth", "pepper", "lettuce" },
new string[] { "dur" },
new string[] { "lx" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "hap", "smile", "open" },
new string[] { "hap", "smile", "open", "wide", "mw", "lx", "ly", "pitch", "hyaw" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" },
new string[] { "hap", "smile", "open" },
new string[] { "hug" },
new string[] { "hug", "sq" },
new string[] { "hug", "sq", "armL", "armR" },
new string[] { "slip" },
new string[] { "slip" },
new string[] { "chain", "air", "fall" },
new string[] { "slip" },
new string[] { "slip" },
new string[] { "air", "fall" },
new string[] { "lx", "hyaw" },
new string[] { "slip", "x", "tilt", "sq", "armL", "armR" },
new string[] { "wide", "open", "mw", "sq" },
new string[] { "lx", "hyaw", "wide", "open", "mw", "hap", "smile", "armL", "armR" },
new string[] { "slip", "x", "tilt" },
new string[] { "armR", "slip", "sq" },
new string[] { "sq", "hug", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "hug", "slip", "hap", "smile", "open" },
new string[] { "hug", "armL", "armR", "smile", "open" },
new string[] { "hug", "pitch", "ly" },
new string[] { "hug", "sq", "close", "pitch", "ly", "x", "slip", "armL", "armR", "hap" },
new string[] { "x", "slip" },
new string[] { "x", "slip" },
new string[] { "hug", "sq", "close", "smile", "armL", "armR" },
new string[] { "hug" },
new string[] { "sq", "slip", "smile" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "pop", "sq", "cfz" },
new string[] { "pop", "sq", "cfz" },
new string[] { "cfz" },
new string[] { "pop" },
new string[] { "pop" },
new string[] { "chain", "air", "fall" },
new string[] { "pop" },
new string[] { "pop" },
new string[] { "air", "fall", "ev" },
new string[] { "sq" },
new string[] { "pop", "lift", "sq" },
new string[] { "wide", "open", "mw", "pop", "sq", "lift", "armL", "armR" },
new string[] { "pitch", "ly", "wide", "open", "mw", "hap", "smile", "armL", "armR" },
new string[] { "pitch", "ly" },
new string[] { "sq", "pop", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "pop" },
new string[] { "sq", "pop", "hap", "smile", "open" },
new string[] { "armL", "armR", "smile", "open" },
new string[] { "pop" },
new string[] { "armR", "pop" },
new string[] { "armR", "ly", "pitch" },
new string[] { "cfz" },
new string[] { "armR", "ly", "hap", "smile", "cfz" },
new string[] { "puff" },
new string[] { "puff" },
new string[] { "open" },
new string[] { "armR", "ly", "pitch", "open" },
new string[] { "pop", "cfz" },
new string[] { "sq", "pop", "cfz" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "sq" },
new string[] { "pull", "lift", "sq", "armL", "armR" },
new string[] { "pull", "lift", "sq", "armL", "armR" },
new string[] { "tilt", "flop", "x" },
new string[] { "flop", "sq" },
new string[] { "flop" },
new string[] { "flop", "lift", "sq" },
new string[] { "flop", "sq", "lift", "armL", "armR" },
new string[] { "wide", "open", "mw" },
new string[] { "ly", "pitch", "wide", "open", "mw", "hap", "smile", "armL", "armR" },
new string[] { "ly", "pitch" },
new string[] { "sq", "flop", "hap", "armL", "armR", "pull" },
new string[] { "sq" },
new string[] { "sq", "flop", "pull", "hap", "smile", "open" },
new string[] { "sq", "armL", "armR", "smile", "open" },
new string[] { "wide", "close" },
new string[] { "flop", "sq", "close" },
new string[] { "flop", "armL", "armR", "wide", "ly", "pitch", "sq", "hap", "smile" },
new string[] { "flop" },
new string[] { "armL", "armR", "flop" },
new string[] { "ly", "pitch" },
new string[] { "flop", "pull" },
new string[] { "sq", "flop", "pull" },
new string[] { "dur", "k" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile" },
new string[] { "pitch", "sq" },
new string[] { "pitch", "sq", "close" },
new string[] { "pitch", "sq", "close" },
new string[] { "ume" },
new string[] { "ume", "open" },
new string[] { "lift", "sq" },
new string[] { "nwr", "sq", "lift" },
new string[] { "wide", "open", "mw" },
new string[] { "armL", "armR", "ly", "pitch", "wide", "open", "mw", "blush", "smile" },
new string[] { "nwr", "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "ly", "pitch", "blush" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "ume" },
new string[] { "sq", "ume", "hap", "smile", "open" },
new string[] { "armL", "armR", "smile", "open" },
new string[] { "hap", "smile" },
new string[] { "pitch" },
new string[] { "pitch" },
new string[] { "armL", "armR", "ly", "pitch" },
new string[] { "nwr" },
new string[] { "nwr" },
new string[] { "nwr" },
new string[] { "armL", "armR", "ly", "pitch" },
new string[] { "nwr" },
new string[] { "sq", "ume", "nwr", "smile" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "wob" },
new string[] { "cap", "armR" },
new string[] { "wob" },
new string[] { "cap", "armR" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "rl" },
new string[] { "rl" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall", "ev" },
new string[] { "rl" },
new string[] { "sq", "wob" },
new string[] { "sq" },
new string[] { "cap", "sq" },
new string[] { "wob", "lift", "sq" },
new string[] { "wide", "open", "mw", "cap", "sq", "lift" },
new string[] { "lx", "wide", "open", "mw", "hap", "smile" },
new string[] { "lx" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "cap" },
new string[] { "sq", "cap", "wob", "hap", "smile", "open" },
new string[] { "wob", "armL", "armR", "smile", "open" },
new string[] { "cap", "armR", "htilt", "close", "wob", "hap" },
new string[] { "pitch" },
new string[] { "pitch" },
new string[] { "wob" },
new string[] { "cap", "armR", "htilt", "close", "smile" },
new string[] { "cap" },
new string[] { "sq", "cap", "wob" },
new string[] { "dur", "k" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "snap", "sq" },
new string[] { "snap", "sq" },
new string[] { "snap", "sq" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "air", "fall" },
new string[] { "snap", "sq" },
new string[] { "snap", "sq" },
new string[] { "snap", "wide", "open", "sq" },
new string[] { "lx", "wide", "open", "hap", "smile" },
new string[] { "lx" },
new string[] { "sq", "snap", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "snap" },
new string[] { "sq", "snap", "hap", "smile", "open" },
new string[] { "armL", "armR", "smile", "open" },
new string[] { "armR" },
new string[] { "armR" },
new string[] { "armR" },
new string[] { "armR", "ly", "pitch" },
new string[] { "snap" },
new string[] { "snap", "ly", "pitch", "hap", "smile" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "sq", "snap" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "cork", "lift", "sq" },
new string[] { "cork" },
new string[] { "cork", "lift", "sq" },
new string[] { "sq" },
new string[] { "lift", "sq" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "wide", "open", "mw" },
new string[] { "lx", "wide", "open", "mw", "hap", "smile", "armL", "armR" },
new string[] { "lx" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "hap", "smile", "open" },
new string[] { "sq", "armL", "armR", "smile", "open" },
new string[] { "P", "env", "head", "roll", "ear", "body" },
new string[] { "cork", "close", "hap" },
new string[] { "cork", "close", "smile" },
new string[] { "cork" },
new string[] { "sq", "cork" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "knot", "kt" },
new string[] { "knot", "kt" },
new string[] { "knot", "kt" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "chain", "air", "fall" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "air", "fall" },
new string[] { "sq", "kt" },
new string[] { "lift", "sq", "kt" },
new string[] { "wide", "open", "mw", "sq", "lift", "kt" },
new string[] { "lx", "wide", "open", "mw", "hap", "smile" },
new string[] { "lx" },
new string[] { "sq", "kt", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "kt", "hap", "smile", "open" },
new string[] { "kt", "armL", "armR", "smile", "open" },
new string[] { "ly", "pitch", "hap", "smile" },
new string[] { "kt", "knot", "armR" },
new string[] { "kt", "knot" },
new string[] { "kt", "knot" },
new string[] { "armR", "ly", "pitch" },
new string[] { "kt" },
new string[] { "sq", "knot", "kt" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "veg", "sq" },
new string[] { "veg", "sq" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "wide", "open", "mw", "veg" },
new string[] { "ant" },
new string[] { "veg" },
new string[] { "lx", "wide", "open", "mw", "hap", "smile" },
new string[] { "lx" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "veg" },
new string[] { "sq", "veg", "hap", "smile", "open" },
new string[] { "armL", "armR", "smile", "open" },
new string[] { "close", "smile" },
new string[] { "veg" },
new string[] { "veg", "close", "hap", "smile" },
new string[] { "sq", "veg" },
new string[] { "sq", "veg" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "slurp", "puff", "open", "mw" },
new string[] { "slurp", "puff", "open", "mw" },
new string[] { "lid" },
new string[] { "lid" },
new string[] { "air", "fall" },
new string[] { "lid", "sq" },
new string[] { "lid", "lift", "sq" },
new string[] { "wide", "open", "mw", "lid", "sq", "lift" },
new string[] { "lx", "wide", "open", "mw", "hap", "smile" },
new string[] { "lx" },
new string[] { "sq", "lid", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "lid" },
new string[] { "sq", "lid", "hap", "smile", "open" },
new string[] { "armL", "armR", "smile", "open" },
new string[] { "lid", "close", "sq", "hap" },
new string[] { "lid" },
new string[] { "lid" },
new string[] { "close", "smile", "sq" },
new string[] { "lid" },
new string[] { "sq", "lid" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "fluff", "sq", "lift" },
new string[] { "fluff", "sq", "lift" },
new string[] { "swirl" },
new string[] { "swirl" },
new string[] { "sq" },
new string[] { "fluff", "sq" },
new string[] { "wide", "open", "mw", "fluff", "sq" },
new string[] { "lx", "wide", "open", "mw", "hap", "smile" },
new string[] { "lx" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "fluff" },
new string[] { "sq", "fluff", "hap", "smile", "open" },
new string[] { "armL", "armR", "smile", "open" },
new string[] { "lift", "close", "smile", "armL", "armR" },
new string[] { "lift" },
new string[] { "lift" },
new string[] { "swirl" },
new string[] { "swirl" },
new string[] { "sq", "hap" },
new string[] { "sq" },
new string[] { "lift", "close", "armL", "armR" },
new string[] { "fluff" },
new string[] { "sq", "fluff" },
new string[] { "dur", "k", "em" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" },
new string[] { "smile", "hap" },
new string[] { "slip", "x", "tilt", "armL", "armR" },
new string[] { "slip", "x", "tilt", "armL", "armR" },
new string[] { "slip", "x", "tilt", "armL", "armR", "lx" },
new string[] { "hug", "sq" },
new string[] { "hug", "sq" },
new string[] { "hug", "sq" },
new string[] { "slip" },
new string[] { "slip" },
new string[] { "chain", "air", "fall" },
new string[] { "armL", "armR" },
new string[] { "slip" },
new string[] { "slip" },
new string[] { "armL", "armR" },
new string[] { "hug", "sq", "armL", "armR" },
new string[] { "hug", "sq", "lift" },
new string[] { "armL", "armR", "sq", "lift" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "pop", "footL", "footR" },
new string[] { "pop", "footL", "footR", "x", "tilt" },
new string[] { "cfz", "tilt", "armL", "armR" },
new string[] { "tilt", "armL", "armR" },
new string[] { "tilt", "armL", "armR" },
new string[] { "x", "tilt", "cfz" },
new string[] { "pop" },
new string[] { "pop" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall", "ev" },
new string[] { "armL", "armR" },
new string[] { "pop" },
new string[] { "pop" },
new string[] { "armL", "armR", "cfz" },
new string[] { "armL", "armR", "cfz" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "tilt", "x", "flop", "armL", "armR" },
new string[] { "pull", "lift", "armL", "armR" },
new string[] { "pull", "lift", "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "flop" },
new string[] { "flop" },
new string[] { "h", "ant", "up", "c", "arm", "spin", "air", "fall" },
new string[] { "flop", "tilt" },
new string[] { "flop", "tilt" },
new string[] { "flop", "tilt" },
new string[] { "pitch", "flop", "armL", "armR", "close" },
new string[] { "pitch", "flop", "armL", "armR", "close" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "pitch", "close" },
new string[] { "pitch", "close" },
new string[] { "footL", "footR", "ume" },
new string[] { "x", "footL", "footR", "ume", "tilt" },
new string[] { "nwr", "armL", "armR" },
new string[] { "nwr", "sq" },
new string[] { "nwr", "sq" },
new string[] { "armL", "armR" },
new string[] { "x", "tilt" },
new string[] { "ume" },
new string[] { "ume" },
new string[] { "h", "ant", "up", "c", "arm", "spin", "air", "fall", "ev" },
new string[] { "pitch", "close" },
new string[] { "pitch", "close" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR", "hap" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "cap", "sq" },
new string[] { "rl", "x", "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "rl" },
new string[] { "rl", "x" },
new string[] { "rl" },
new string[] { "rl", "x", "armL", "armR" },
new string[] { "sq", "wob", "wide", "open" },
new string[] { "cap", "sq" },
new string[] { "cap", "sq", "wob", "wide", "open" },
new string[] { "sq" },
new string[] { "rl" },
new string[] { "rl" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall" },
new string[] { "rl" },
new string[] { "rl", "wob" },
new string[] { "rl", "wob" },
new string[] { "rl", "wob" },
new string[] { "cap", "pitch", "close", "armR" },
new string[] { "cap", "pitch", "close", "armR" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "snap", "footL", "footR" },
new string[] { "snap", "armL", "armR", "tilt" },
new string[] { "armL", "armR" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "snap", "armL", "armR" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall", "ev" },
new string[] { "armR", "armL", "tilt", "snap" },
new string[] { "armR", "armL", "tilt", "snap" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "footL", "footR" },
new string[] { "x", "lean", "armL", "armR" },
new string[] { "armL", "armR", "lift" },
new string[] { "cork" },
new string[] { "cork" },
new string[] { "cork" },
new string[] { "cork", "lift", "armL", "armR" },
new string[] { "bend", "lean", "armL", "armR", "close" },
new string[] { "bend", "lean", "armL", "armR", "close" },
new string[] { "armR", "htilt" },
new string[] { "armR", "htilt" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "kt", "knot", "tilt", "armL", "armR" },
new string[] { "kt", "knot", "tilt", "armL", "armR" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "chain", "air", "fall" },
new string[] { "armL", "armR" },
new string[] { "kt", "knot" },
new string[] { "kt", "knot" },
new string[] { "armL", "armR" },
new string[] { "P", "env", "head", "roll", "ear", "body" },
new string[] { "sq", "lift", "armL", "armR", "kt", "wide", "open" },
new string[] { "sq", "lift", "armL", "armR", "kt", "wide", "open" },
new string[] { "sq", "kt" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "veg", "footL", "footR" },
new string[] { "veg", "x", "tilt", "footL", "footR" },
new string[] { "x", "tilt", "veg" },
new string[] { "armL", "armR", "lift" },
new string[] { "veg" },
new string[] { "veg" },
new string[] { "armL", "armR", "lift", "veg" },
new string[] { "veg" },
new string[] { "veg" },
new string[] { "chain", "air", "fall", "ev" },
new string[] { "close" },
new string[] { "close" },
new string[] { "pitch", "close", "armL", "armR" },
new string[] { "pitch", "close", "armL", "armR" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "slurp", "puff", "mw" },
new string[] { "slurp", "x", "tilt", "puff", "mw" },
new string[] { "x", "tilt" },
new string[] { "lid", "armR" },
new string[] { "lid", "armR" },
new string[] { "lid", "armR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "slurp", "puff", "open", "mw", "close" },
new string[] { "slurp", "puff", "open", "mw", "close" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "lift", "armL", "armR" },
new string[] { "lift" },
new string[] { "lift" },
new string[] { "swirl" },
new string[] { "swirl" },
new string[] { "lift", "armL", "armR" },
new string[] { "fluff", "sq" },
new string[] { "fluff", "sq" },
new string[] { "fluff" },
new string[] { "armL", "armR", "lift" },
new string[] { "swirl" },
new string[] { "swirl" },
new string[] { "armL", "armR", "lift" },
new string[] { "fluff", "armL", "armR" },
new string[] { "fluff", "armL", "armR" },
new string[] { "stretch" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" },
new string[] { "h", "ant", "up", "c", "arm", "ev" },
new string[] { "hap", "smile" },
new string[] { "hap", "smile" },
new string[] { "hap", "smile" },
new string[] { "cross", "ly" },
new string[] { "ly" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "foot", "tail" },
new string[] { "ear", "hopBack", "lbl" },
new string[] { "ear", "head", "nose", "belly", "foot", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "foot", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "side", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "foot", "tail" },
new string[] { "ear", "hopBack", "lbl" },
new string[] { "ear", "head", "nose", "belly", "foot", "tail" },
new string[] { "ear", "lbl" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" },
new string[] { "hug", "sq" },
new string[] { "hug", "sq" },
new string[] { "slip", "wide" },
new string[] { "hug" },
new string[] { "hug" },
new string[] { "slip" },
new string[] { "slip" },
new string[] { "slip" },
new string[] { "slip" },
new string[] { "slip", "tilt" },
new string[] { "slip", "tilt" },
new string[] { "slip" },
new string[] { "slip" },
new string[] { "air", "fall" },
new string[] { "hug" },
new string[] { "hug" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "pop", "sq" },
new string[] { "pop", "sq" },
new string[] { "pop" },
new string[] { "pop" },
new string[] { "hap", "smile", "cfz" },
new string[] { "hap", "smile", "cfz" },
new string[] { "cfz" },
new string[] { "cfz" },
new string[] { "pop" },
new string[] { "pop" },
new string[] { "tilt", "x" },
new string[] { "tilt", "pop" },
new string[] { "tilt", "x", "pop" },
new string[] { "pop" },
new string[] { "pop" },
new string[] { "air", "fall" },
new string[] { "pop" },
new string[] { "pop" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "pull", "lift" },
new string[] { "pull", "lift" },
new string[] { "htilt", "tilt" },
new string[] { "htilt", "tilt" },
new string[] { "flop" },
new string[] { "flop" },
new string[] { "flop" },
new string[] { "flop" },
new string[] { "flop" },
new string[] { "flop" },
new string[] { "flop" },
new string[] { "flop" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "ume", "sq" },
new string[] { "ume", "sq" },
new string[] { "blush" },
new string[] { "pitch", "blush" },
new string[] { "pitch" },
new string[] { "blush" },
new string[] { "blush" },
new string[] { "nwr", "armL", "armR", "wide" },
new string[] { "armL", "armR" },
new string[] { "nwr", "wide", "blush" },
new string[] { "blush" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "wob" },
new string[] { "cap", "sq" },
new string[] { "wob" },
new string[] { "cap", "sq" },
new string[] { "cap" },
new string[] { "cap" },
new string[] { "rl", "x" },
new string[] { "rl", "x", "cap" },
new string[] { "rl", "x", "cap" },
new string[] { "rl" },
new string[] { "rl", "x" },
new string[] { "rl", "x", "cap" },
new string[] { "rl", "x", "cap" },
new string[] { "rl" },
new string[] { "rl", "x" },
new string[] { "rl", "x", "cap" },
new string[] { "rl", "x", "cap" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "snap" },
new string[] { "snap", "sq" },
new string[] { "snap", "sq" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "air", "fall" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "cork" },
new string[] { "cork" },
new string[] { "hap", "smile" },
new string[] { "hap", "smile" },
new string[] { "cork" },
new string[] { "cork" },
new string[] { "cork" },
new string[] { "cork" },
new string[] { "cork" },
new string[] { "cork" },
new string[] { "cork", "spin" },
new string[] { "cork", "spin" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "knot", "sq" },
new string[] { "knot" },
new string[] { "knot", "sq" },
new string[] { "kt" },
new string[] { "kt" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "air", "fall" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "veg", "sq", "close" },
new string[] { "veg", "sq", "close" },
new string[] { "veg" },
new string[] { "veg" },
new string[] { "tilt" },
new string[] { "tilt", "veg" },
new string[] { "tilt", "veg" },
new string[] { "spin", "veg" },
new string[] { "spin", "veg" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "slurp", "sq" },
new string[] { "slurp", "sq" },
new string[] { "lid" },
new string[] { "lid" },
new string[] { "lid" },
new string[] { "slurp" },
new string[] { "slurp" },
new string[] { "lid" },
new string[] { "lid" },
new string[] { "lid" },
new string[] { "lid" },
new string[] { "lid" },
new string[] { "lid" },
new string[] { "lid" },
new string[] { "air", "fall" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "fluff", "sq" },
new string[] { "fluff", "sq" },
new string[] { "swirl" },
new string[] { "swirl" },
new string[] { "fluff" },
new string[] { "fluff" },
new string[] { "fluff" },
new string[] { "fluff" },
new string[] { "swirl", "x" },
new string[] { "swirl", "x" },
new string[] { "fluff" },
new string[] { "fluff" },
new string[] { "air", "fall" },
new string[] { "fluff" },
new string[] { "fluff" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "hug" },
new string[] { "hug" },
new string[] { "hug", "sq" },
new string[] { "hug", "sq" },
new string[] { "hap", "smile" },
new string[] { "slip" },
new string[] { "slip" },
new string[] { "air", "fall" },
new string[] { "crumbs", "open", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "cfz" },
new string[] { "cfz" },
new string[] { "pop" },
new string[] { "pop" },
new string[] { "hap", "smile" },
new string[] { "pop" },
new string[] { "pop" },
new string[] { "air", "fall" },
new string[] { "chewMs", "chewN", "crumbs", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "pull" },
new string[] { "pull" },
new string[] { "hap", "smile" },
new string[] { "tilt", "flop" },
new string[] { "pull", "lift" },
new string[] { "pull", "lift" },
new string[] { "savor", "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "pitch", "close" },
new string[] { "pitch", "close" },
new string[] { "ume" },
new string[] { "ume" },
new string[] { "hap", "smile" },
new string[] { "blush" },
new string[] { "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "cap" },
new string[] { "cap" },
new string[] { "cap", "wob" },
new string[] { "hap", "smile", "cap", "wob" },
new string[] { "savor", "chewMs", "crumbs", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "hap", "smile" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "chewMs", "chewN", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "pitch", "ly", "sq" },
new string[] { "sq" },
new string[] { "pitch", "ly", "sq" },
new string[] { "cork" },
new string[] { "cork" },
new string[] { "hap", "smile" },
new string[] { "chewMs", "crumbs", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "open", "mw", "puff" },
new string[] { "open", "mw", "puff" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "hap", "smile" },
new string[] { "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "close" },
new string[] { "close" },
new string[] { "veg" },
new string[] { "veg" },
new string[] { "hap", "smile" },
new string[] { "tilt" },
new string[] { "savor", "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "puff", "open", "mw", "pitch" },
new string[] { "puff", "open", "mw" },
new string[] { "puff", "pitch", "ly" },
new string[] { "slurp" },
new string[] { "slurp" },
new string[] { "lid" },
new string[] { "lid" },
new string[] { "lid" },
new string[] { "hap", "smile" },
new string[] { "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "close" },
new string[] { "close", "smile" },
new string[] { "fluff" },
new string[] { "hap", "smile", "fluff" },
new string[] { "blush" },
new string[] { "savor", "chewMs", "chewN", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum", "love" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V CH_8 = default;
V KEYS_9 = default;
V preset_10 = default;
if (_self1.IsNullish) _self1 = GlobalV;
CH_8 = Lit(ref _sh[0], _ln[0], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
KEYS_9 = Arr(((V)("frankie")), ((V)("corny")), ((V)("peppi")), ((V)("nori")), ((V)("sunny")), ((V)("toco")), ((V)("churro")), ((V)("khinki")), ((V)("maki")), ((V)("noodle")), ((V)("flossie")));
preset_10 = Fn((V _arrowThis18, int _argc11, V R_17, V _a14, V _a15, V _a16, V[] _rest12) => {
IC[] _ic20 = _ic;
V P_19 = default;
P_19 = GetC(R_17, "PRE", ref _ic20[0]);
if (Truthy(((!(Truthy(P_19)) ? V.True : V.False) is var _t21 && Truthy(_t21) ? _t21 : GetC(P_19, "mustard", ref _ic20[1])))) {
return default;
}
Object_assign(P_19, Lit(ref _sh[9], _ln[9], Lit(ref _sh[1], _ln[1], ((V)(5D)), ((V)(18D)), ((V)((-16D))), ((V)(70D)), ((V)(900D)), Arr(((V)(0.7)), ((V)(1.2))), Arr(((V)("#ffd43b")), ((V)("#ffc21a")), ((V)("#ffe27a"))), ((V)("drop"))), Lit(ref _sh[2], _ln[2], ((V)(4D)), ((V)(26D)), ((V)((-30D))), ((V)(90D)), ((V)(1100D)), Arr(((V)(1.5)), ((V)(2.3))), Arr(((V)("#fffdf0")), ((V)("#ffeaa8")), ((V)("#fff3c4"))), ((V)("puff"))), Lit(ref _sh[3], _ln[3], ((V)(5D)), ((V)(16D)), ((V)((-10D))), ((V)(80D)), ((V)(900D)), Arr(((V)(0.8)), ((V)(1.3))), Arr(((V)("#ffd45c")), ((V)("#ffc63a")), ((V)("#ffe27a"))), ((V)("drop"))), Lit(ref _sh[4], _ln[4], ((V)(6D)), ((V)(18D)), ((V)((-14D))), ((V)(80D)), ((V)(900D)), Arr(((V)(0.5)), ((V)(0.9))), Arr(((V)("#ffffff")), ((V)("#f6f2e8"))), ((V)("dot"))), Lit(ref _sh[5], _ln[5], ((V)(5D)), ((V)(14D)), ((V)((-10D))), ((V)(10D)), ((V)(1500D)), Arr(((V)(1.2)), ((V)(2.2))), Arr(((V)("#ffc6e2")), ((V)("#c4e6ff")), ((V)("#fff0f7"))), ((V)("puff"))), Lit(ref _sh[6], _ln[6], ((V)(5D)), ((V)(18D)), ((V)((-18D))), ((V)(80D)), ((V)(800D)), Arr(((V)(0.6)), ((V)(1.1))), Arr(((V)("#f0b25a")), ((V)("#ffd79a"))), ((V)("drop"))), Lit(ref _sh[7], _ln[7], ((V)(6D)), ((V)(16D)), ((V)((-14D))), ((V)(70D)), ((V)(900D)), Arr(((V)(0.4)), ((V)(0.7))), Arr(((V)("#3e3028")), ((V)("#5a4a3e"))), ((V)("dot"))), Lit(ref _sh[8], _ln[8], ((V)(4D)), ((V)(16D)), ((V)((-12D))), ((V)(60D)), ((V)(1100D)), Arr(((V)(1D)), ((V)(1.6))), Arr(((V)("#86d24e")), ((V)("#a8e870"))), ((V)("leaf")))));
return default;
}, 1, "", true);
Call(Named(boot_53 => Fn((V _self22, int _argc23, V _a25, V _a26, V _a27, V _a28, V[] _rest24) => {
MC[] _mc63 = _mc;
IC[] _ic52 = _ic;
V R_29 = default;
V TL_30 = default;
V hand_31 = default;
V both_32 = default;
V o_33 = default;
V NOHANDS_34 = default;
V jump_35 = default;
V shake_36 = default;
V swing_37 = default;
V steps_38 = default;
V jelly_39 = default;
V land_40 = default;
V install_41 = default;
V natF_42 = default;
V loopN_43 = default;
V eyes_44 = default;
V hopC_45 = default;
V yay_46 = default;
V calm_47 = default;
V spinR_48 = default;
V CARDS_49 = default;
V MOVES_50 = default;
V DANCES_51 = default;
if (_self22.IsNullish) _self22 = GlobalV;
R_29 = GetC(GV("window", ref _ic52[2]), "RiveRig", ref _ic52[3]);
if (((((!(Truthy(R_29)) || !(Truthy(GetC(R_29, "PETLIB", ref _ic52[4])))) || !(Truthy(GetC(GetC(R_29, "PETLIB", ref _ic52[5]), "install", ref _ic52[6])))) || !(Truthy(GetC(R_29, "SOFT", ref _ic52[7])))) || !(Truthy(GetC(R_29, "SNACKLIB", ref _ic52[8]))))) {
Call(GV("setTimeout", ref _ic52[9]), V.Undef, boot_53.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_29, "snack2V", ref _ic52[10]))) {
return default;
}
SetC(R_29, "snack2V", ((V)(1D)), ref _ic52[11]);
InvokeC(Object_keys(CH_8), "forEach", ref _mc63[0], Fn((V _arrowThis61, int _argc54, V k_60, V _a57, V _a58, V _a59, V[] _rest55) => {
IC[] _ic62 = _ic;
if (GetK(GetC(R_29, "REST", ref _ic62[12]), k_60).IsNullish) {
SetK(GetC(R_29, "REST", ref _ic62[13]), k_60, ((V)(0D)));
}
return default;
}, 1, "", true));
Call(preset_10, V.Undef, R_29);
{ V _t64 = GetC(R_29, "PETLIB", ref _ic52[14]);
if (_t64.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t64));
{ V _t65 = Get(_t64, "TL");
TL_30 = _t65; }
{ V _t66 = Get(_t64, "hand");
hand_31 = _t66; }
{ V _t67 = Get(_t64, "both");
both_32 = _t67; }
{ V _t68 = Get(_t64, "o");
o_33 = _t68; }
{ V _t69 = Get(_t64, "NOHANDS");
NOHANDS_34 = _t69; }
{ V _t70 = Get(_t64, "jump");
jump_35 = _t70; }
{ V _t71 = Get(_t64, "shake");
shake_36 = _t71; }
{ V _t72 = Get(_t64, "swing");
swing_37 = _t72; }
{ V _t73 = Get(_t64, "steps");
steps_38 = _t73; }
{ V _t74 = Get(_t64, "jelly");
jelly_39 = _t74; }
{ V _t75 = Get(_t64, "land");
land_40 = _t75; }
{ V _t76 = Get(_t64, "install");
install_41 = _t76; } }
natF_42 = GetC(GetC(R_29, "SNACKLIB", ref _ic52[15]), "natF", ref _ic52[16]);
InvokeC(KEYS_9, "forEach", ref _mc63[2], Fn((V _arrowThis84, int _argc77, V k_83, V _a80, V _a81, V _a82, V[] _rest78) => {
MC[] _mc86 = _mc;
IC[] _ic85 = _ic;
return InvokeC(GetC(R_29, "SOFT", ref _ic85[17]), "add", ref _mc86[1], k_83);
}, 1, "", true));
if (Truthy(GetC(GetC(R_29, "SNACKLIB", ref _ic52[18]), "KEYS", ref _ic52[19]))) {
InvokeC(KEYS_9, "forEach", ref _mc63[5], Fn((V _arrowThis94, int _argc87, V k_93, V _a90, V _a91, V _a92, V[] _rest88) => {
MC[] _mc96 = _mc;
IC[] _ic95 = _ic;
if (!(Truthy(InvokeC(GetC(GetC(R_29, "SNACKLIB", ref _ic95[20]), "KEYS", ref _ic95[21]), "includes", ref _mc96[3], k_93)))) {
PushC(GetC(GetC(R_29, "SNACKLIB", ref _ic95[22]), "KEYS", ref _ic95[23]), ref _mc96[4], k_93);
}
return default;
}, 1, "", true));
}
loopN_43 = Fn((V _arrowThis105, int _argc97, V t_103, V n_104, V _a101, V _a102, V[] _rest98) => {
MC[] _mc106 = _mc;
IC[] _ic107 = _ic;
return Object_assign(InvokeC(t_103, "loop", ref _mc106[6]), Lit(ref _sh[10], _ln[10], ((V)((ToNum(GetC(t_103, "t", ref _ic107[24])) * ToNum((n_104 is var _t108 && Truthy(_t108) ? _t108 : ((V)(3D)))))))));
}, 2, "", true);
eyes_44 = Fn((V _arrowThis117, int _argc109, V t_115, V d_116, V _a113, V _a114, V[] _rest110) => {
MC[] _mc118 = _mc;
return InvokeC(InvokeC(t_115, "to", ref _mc118[7], ((V)(110D)), Lit(ref _sh[11], _ln[11], ((V)((ToNum(d_116) * 0.9)))), ((V)("o"))), "e", ref _mc118[8], ((V)("blink")));
}, 2, "", true);
hopC_45 = Fn((V _arrowThis128, int _argc119, V t_125, V h_126, V x_127, V _a124, V[] _rest120) => {
return Call(jump_35, V.Undef, t_125, Call(o_33, V.Undef, Lit(ref _sh[12], _ln[12], (h_126 is var _t129 && Truthy(_t129) ? _t129 : ((V)(7D))), ((V)(150D)), ((V)(210D)), ((V)(0.16)), ((V)(46D))), (x_127 is var _t130 && Truthy(_t130) ? _t130 : NewObj(0).V)));
}, 3, "", true);
yay_46 = Fn((V _arrowThis139, int _argc131, V t_137, V d_138, V _a135, V _a136, V[] _rest132) => {
MC[] _mc141 = _mc;
return InvokeC(t_137, "to", ref _mc141[9], (d_138 is var _t140 && Truthy(_t140) ? _t140 : ((V)(260D))), Lit(ref _sh[13], _ln[13], ((V)(1D)), ((V)(1D)), ((V)(0.3))), ((V)("io")));
}, 2, "", true);
calm_47 = Fn((V _arrowThis149, int _argc142, V t_148, V _a145, V _a146, V _a147, V[] _rest143) => {
MC[] _mc150 = _mc;
return InvokeC(t_148, "to", ref _mc150[10], ((V)(300D)), Lit(ref _sh[14], _ln[14], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "", true);
spinR_48 = Fn((V _arrowThis161, int _argc151, V t_157, V dur_158, V deg_159, V x_160, V[] _rest152) => {
MC[] _mc165 = _mc;
IC[] _ic163 = _ic;
V a_162 = default;
a_162 = GetC(t_157, "t", ref _ic163[25]);
InvokeC(InvokeC(t_157, "to", ref _mc165[11], dur_158, Call(o_33, V.Undef, Lit(ref _sh[16], _ln[16], deg_159), (x_160 is var _t164 && Truthy(_t164) ? _t164 : NewObj(0).V)), ((V)("io"))), "to", ref _mc165[12], ((V)(1D)), Lit(ref _sh[15], _ln[15], ((V)(0D))), ((V)("l")));
return a_162;
return default;
}, 4, "", true);
CARDS_49 = Lit(ref _sh[28], _ln[28], Lit(ref _sh[17], _ln[17], ((V)(0.95)), ((V)(1.1)), ((V)(1.05))), Lit(ref _sh[18], _ln[18], ((V)(0.9)), ((V)(1.15)), ((V)(1D))), Lit(ref _sh[19], _ln[19], ((V)(1.05)), ((V)(1D)), ((V)(1.15))), Lit(ref _sh[20], _ln[20], ((V)(1.05)), ((V)(1.05)), ((V)(0.95))), Lit(ref _sh[21], _ln[21], ((V)(1.05)), ((V)(1.3)), ((V)(1.05))), Lit(ref _sh[22], _ln[22], ((V)(0.9)), ((V)(1.15)), ((V)(1D))), Lit(ref _sh[23], _ln[23], ((V)(1D)), ((V)(0.95)), ((V)(1.1))), Lit(ref _sh[24], _ln[24], ((V)(1D)), ((V)(1.15)), ((V)(1D))), Lit(ref _sh[25], _ln[25], ((V)(0.95)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[26], _ln[26], ((V)(1D)), ((V)(1.05)), ((V)(1.05))), Lit(ref _sh[27], _ln[27], ((V)(1.1)), ((V)(1.25)), ((V)(1.2))));
MOVES_50 = Lit(ref _sh[330], _ln[330], Lit(ref _sh[57], _ln[57], Arr(Call(Fn((V _arrowThis172, int _argc166, V _a168, V _a169, V _a170, V _a171, V[] _rest167) => {
MC[] _mc174 = _mc;
V t_173 = default;
t_173 = Call(TL_30, V.Undef, Lit(ref _sh[29], _ln[29], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(InvokeC(InvokeC(t_173, "to", ref _mc174[13], ((V)(260D)), Lit(ref _sh[32], _ln[32], ((V)((-0.7))), ((V)(0.06)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "to", ref _mc174[14], ((V)(220D)), Lit(ref _sh[31], _ln[31], ((V)(0.4)), ((V)((-0.04)))), ((V)("o"))), "e", ref _mc174[15], ((V)("emit")), ((V)("mustard")), ((V)("head")), ((V)(3D))), "to", ref _mc174[16], ((V)(200D)), Lit(ref _sh[30], _ln[30], ((V)(0D))), ((V)("io")));
Call(hopC_45, V.Undef, t_173, ((V)(7D)), Lit(ref _sh[35], _ln[35], (true ? V.True : V.False), Lit(ref _sh[33], _ln[33], ((V)(0.35))), Lit(ref _sh[34], _ln[34], ((V)(0D)))));
Call(land_40, V.Undef, t_173, ((V)(0.06)), ((V)(2D)), ((V)(220D)));
Call(hopC_45, V.Undef, t_173, ((V)(8D)), Lit(ref _sh[38], _ln[38], Lit(ref _sh[36], _ln[36], ((V)((-0.35)))), Lit(ref _sh[37], _ln[37], ((V)(0D)))));
return Call(loopN_43, V.Undef, InvokeC(t_173, "rest", ref _mc174[17], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Gives his sausage a big bun hug (a squirt of mustard), then hops so it slides back and forth."))), Arr(Call(Fn((V _arrowThis181, int _argc175, V _a177, V _a178, V _a179, V _a180, V[] _rest176) => {
MC[] _mc183 = _mc;
V t_182 = default;
t_182 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_182, "wait", ref _mc183[18], ((V)(150D))), "to", ref _mc183[19], ((V)(80D)), Lit(ref _sh[41], _ln[41], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(0.08))), ((V)("o"))), "to", ref _mc183[20], ((V)(220D)), Lit(ref _sh[40], _ln[40], ((V)(1.1)), ((V)((-2D))), ((V)((-4D))), ((V)((-0.06))), ((V)(40D)), ((V)(60D))), ((V)("o"))), "wait", ref _mc183[21], ((V)(300D))), "to", ref _mc183[22], ((V)(300D)), Lit(ref _sh[39], _ln[39], ((V)(0.9)), ((V)(0.22))), ((V)("io"))), "wait", ref _mc183[23], ((V)(250D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_182, "to", ref _mc183[24], ((V)(320D)), Call(o_33, V.Undef, Call(hand_31, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-6D)))), Lit(ref _sh[44], _ln[44], ((V)(60D)), ((V)(0.25)), ((V)(0D)))), ((V)("io"))), "to", ref _mc183[25], ((V)(200D)), Lit(ref _sh[43], _ln[43], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "e", ref _mc183[26], ((V)("emit")), ((V)("mustard")), ((V)("head")), ((V)(2D))), "to", ref _mc183[27], ((V)(320D)), Call(o_33, V.Undef, NOHANDS_34, Lit(ref _sh[42], _ln[42], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "wait", ref _mc183[28], ((V)(250D)));
return InvokeC(InvokeC(t_182, "rest", ref _mc183[29], ((V)(400D))), "done", ref _mc183[30]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("His sausage shoots out of the bun - he stares at it, pushes it back in with a paw, phew."))), Arr(Call(Fn((V _arrowThis190, int _argc184, V _a186, V _a187, V _a188, V _a189, V[] _rest185) => {
MC[] _mc192 = _mc;
V t_191 = default;
t_191 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(t_191, "to", ref _mc192[31], ((V)(150D)), Lit(ref _sh[46], _ln[46], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc192[32], ((V)(320D)), Lit(ref _sh[45], _ln[45], ((V)(0.42)), ((V)((-1D))), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "wait", ref _mc192[33], ((V)(250D)));
InvokeC(InvokeC(t_191, "to", ref _mc192[34], ((V)(140D)), Lit(ref _sh[47], _ln[47], ((V)((-0.16))), ((V)(0.6)), ((V)(0.4)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "e", ref _mc192[35], ((V)("emit")), ((V)("mustard")), ((V)("head")), ((V)(3D)));
Call(jelly_39, V.Undef, t_191, ((V)(0.5)), ((V)(3D)), ((V)(260D)), ((V)("slip")));
Call(jelly_39, V.Undef, t_191, ((V)(0.06)), ((V)(2D)), ((V)(240D)));
InvokeC(t_191, "to", ref _mc192[36], ((V)(260D)), Lit(ref _sh[48], _ln[48], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_43, V.Undef, t_191);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("The bun squeezes the sausage, then it springs back and the sausage wobbles."))), Arr(Call(Fn((V _arrowThis199, int _argc193, V _a195, V _a196, V _a197, V _a198, V[] _rest194) => {
MC[] _mc201 = _mc;
V t_200 = default;
t_200 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(t_200, "to", ref _mc201[37], ((V)(300D)), Lit(ref _sh[49], _ln[49], ((V)(1D)), ((V)((-0.12))), ((V)(0.7))), ((V)("io"))), "wait", ref _mc201[38], ((V)(450D))), "e", ref _mc201[39], ((V)("blink")));
InvokeC(Invoke(InvokeC(t_200, "to", ref _mc201[40], ((V)(260D)), Lit(ref _sh[53], _ln[53], ((V)((-0.7))), ((V)(0.06)), ((V)(0.7)), ((V)(1D)), ((V)(30D)), ((V)(30D))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[51], _ln[51], ((V)(0.6)), ((V)(0.12))), Lit(ref _sh[52], _ln[52], ((V)((-0.6))), ((V)((-0.12)))), ((V)("s"))), "to", ref _mc201[41], ((V)(400D)), Lit(ref _sh[50], _ln[50], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_200, "wait", ref _mc201[42], ((V)(300D))), "rest", ref _mc201[43], ((V)(450D))), "done", ref _mc201[44]);
return default;
}, 0, "", true), V.Undef), ((V)("Snug check")), ((V)("Opens his bun to check on his sausage, then hugs it snug and rocks it."))), Lit(ref _sh[54], _ln[54], ((V)((-0.6)))), Lit(ref _sh[56], _ln[56], ((V)(1100D)), Lit(ref _sh[55], _ln[55], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(400D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(560D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(130D)), ((V)(0.5)), ((V)("o"))), Arr(((V)(420D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(1D)), ((V)("o"))), Arr(((V)(800D)), ((V)(1D))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("mustard")), ((V)("head")), ((V)(3D)))))), Lit(ref _sh[90], _ln[90], Arr(Call(Fn((V _arrowThis208, int _argc202, V _a204, V _a205, V _a206, V _a207, V[] _rest203) => {
MC[] _mc210 = _mc;
V t_209 = default;
t_209 = Call(TL_30, V.Undef, Lit(ref _sh[58], _ln[58], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_209, "to", ref _mc210[45], ((V)(200D)), Lit(ref _sh[61], _ln[61], ((V)(1D))), ((V)("io"))), "wait", ref _mc210[46], ((V)(350D))), "to", ref _mc210[47], ((V)(150D)), Lit(ref _sh[60], _ln[60], ((V)(1.1)), ((V)((-0.08))), ((V)(0.4))), ((V)("o"))), "e", ref _mc210[48], ((V)("emit")), ((V)("popk")), ((V)("head")), ((V)(3D))), "to", ref _mc210[49], ((V)(420D)), Lit(ref _sh[59], _ln[59], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
Call(hopC_45, V.Undef, t_209, ((V)(7D)), Lit(ref _sh[64], _ln[64], (true ? V.True : V.False), Lit(ref _sh[62], _ln[62], ((V)(0.6))), Lit(ref _sh[63], _ln[63], ((V)(0D)))));
Call(land_40, V.Undef, t_209, ((V)(0.06)), ((V)(2D)), ((V)(220D)));
Call(hopC_45, V.Undef, t_209, ((V)(8D)), Lit(ref _sh[67], _ln[67], Lit(ref _sh[65], _ln[65], ((V)(0.9))), Lit(ref _sh[66], _ln[66], ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("popk")), ((V)("head")), ((V)(2D))))));
return Call(loopN_43, V.Undef, InvokeC(t_209, "rest", ref _mc210[50], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Fizzes with excitement, her popcorn pops up, then bouncy hops that toss the kernels."))), Arr(Call(Fn((V _arrowThis217, int _argc211, V _a213, V _a214, V _a215, V _a216, V[] _rest212) => {
MC[] _mc219 = _mc;
V t_218 = default;
t_218 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_218, "wait", ref _mc219[51], ((V)(150D))), "to", ref _mc219[52], ((V)(70D)), Lit(ref _sh[70], _ln[70], ((V)(1D)), ((V)(0.6)), ((V)(0.6)), ((V)(1.5)), ((V)((-0.12))), ((V)(3D)), ((V)(60D)), ((V)(60D))), ((V)("o"))), "e", ref _mc219[53], ((V)("emit")), ((V)("popk")), ((V)("head")), ((V)(6D))), "to", ref _mc219[54], ((V)(520D)), Lit(ref _sh[69], _ln[69], ((V)(0D)), ((V)(0D)), ((V)(0.06))), ((V)("i"))), "to", ref _mc219[55], ((V)(200D)), Lit(ref _sh[68], _ln[68], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_218, "to", ref _mc219[56], ((V)(300D)), Lit(ref _sh[72], _ln[72], ((V)((-0.14))), ((V)(0.8))), ((V)("io"))), "wait", ref _mc219[57], ((V)(500D))), "to", ref _mc219[58], ((V)(300D)), Lit(ref _sh[71], _ln[71], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc219[59], ((V)(200D)));
return InvokeC(InvokeC(t_218, "rest", ref _mc219[60], ((V)(400D))), "done", ref _mc219[61]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Every kernel pops at once - then she peeks into her bucket to check they all came back."))), Arr(Call(Fn((V _arrowThis226, int _argc220, V _a222, V _a223, V _a224, V _a225, V[] _rest221) => {
MC[] _mc228 = _mc;
V t_227 = default;
t_227 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(t_227, "to", ref _mc228[62], ((V)(150D)), Lit(ref _sh[74], _ln[74], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc228[63], ((V)(300D)), Lit(ref _sh[73], _ln[73], ((V)(0.4)), ((V)(0.4)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "wait", ref _mc228[64], ((V)(250D)));
InvokeC(InvokeC(InvokeC(t_227, "to", ref _mc228[65], ((V)(120D)), Lit(ref _sh[76], _ln[76], ((V)((-0.16))), ((V)(1.2)), ((V)(0D)), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "e", ref _mc228[66], ((V)("emit")), ((V)("popk")), ((V)("head")), ((V)(3D))), "to", ref _mc228[67], ((V)(420D)), Lit(ref _sh[75], _ln[75], ((V)(0D))), ((V)("i")));
Call(jelly_39, V.Undef, t_227, ((V)(0.08)), ((V)(3D)), ((V)(240D)));
InvokeC(t_227, "to", ref _mc228[68], ((V)(200D)), Lit(ref _sh[77], _ln[77], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_43, V.Undef, t_227);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed down, then she springs back and her popcorn pops up and rains back in."))), Arr(Call(Fn((V _arrowThis235, int _argc229, V _a231, V _a232, V _a233, V _a234, V[] _rest230) => {
MC[] _mc237 = _mc;
V t_236 = default;
t_236 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_236, "to", ref _mc237[69], ((V)(320D)), Lit(ref _sh[80], _ln[80], ((V)(150D)), ((V)((-0.8))), ((V)(0.06))), ((V)("io"))), "wait", ref _mc237[70], ((V)(200D))), "to", ref _mc237[71], ((V)(160D)), Lit(ref _sh[79], _ln[79], ((V)(140D)), ((V)(0.3))), ((V)("o"))), "to", ref _mc237[72], ((V)(160D)), Lit(ref _sh[78], _ln[78], ((V)(0D))), ((V)("i")));
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_236, "to", ref _mc237[73], ((V)(300D)), Call(o_33, V.Undef, Call(hand_31, V.Undef, ((V)(1D)), ((V)(12D)), ((V)((-15D)))), Lit(ref _sh[86], _ln[86], ((V)(22D)), ((V)(0.2)), ((V)(0D)), ((V)(0.4)))), ((V)("io"))), "to", ref _mc237[74], ((V)(140D)), Lit(ref _sh[85], _ln[85], ((V)(0D))), ((V)("o"))), "osc", ((V)(900D)), ((V)(4D)), Lit(ref _sh[83], _ln[83], ((V)(0.35))), Lit(ref _sh[84], _ln[84], ((V)(0D))), ((V)("l"))), "e", ref _mc237[75], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(2D))), "to", ref _mc237[76], ((V)(300D)), Call(o_33, V.Undef, NOHANDS_34, Lit(ref _sh[82], _ln[82], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)))), ((V)("io"))), "wait", ref _mc237[77], ((V)(300D))), "to", ref _mc237[78], ((V)(200D)), Lit(ref _sh[81], _ln[81], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_236, "rest", ref _mc237[79], ((V)(450D))), "done", ref _mc237[80]);
return default;
}, 0, "", true), V.Undef), ((V)("Snack break")), ((V)("Reaches up, takes one of her own kernels and munches it, fizzing with joy."))), Lit(ref _sh[87], _ln[87], ((V)(0.4)), ((V)(0.6))), Lit(ref _sh[89], _ln[89], ((V)(1000D)), Lit(ref _sh[88], _ln[88], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(240D)), ((V)(0.07)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(520D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)(1.1)), ((V)("o"))), Arr(((V)(560D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(400D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("popk")), ((V)("head")), ((V)(4D)))))), Lit(ref _sh[116], _ln[116], Arr(Call(Fn((V _arrowThis244, int _argc238, V _a240, V _a241, V _a242, V _a243, V[] _rest239) => {
MC[] _mc246 = _mc;
V t_245 = default;
t_245 = Call(TL_30, V.Undef, Lit(ref _sh[91], _ln[91], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_245, "to", ref _mc246[81], ((V)(420D)), Lit(ref _sh[94], _ln[94], ((V)(1D)), ((V)(2.5)), ((V)((-0.06))), ((V)(40D)), ((V)(40D))), ((V)("o"))), "wait", ref _mc246[82], ((V)(250D))), "to", ref _mc246[83], ((V)(220D)), Lit(ref _sh[93], _ln[93], ((V)(0D)), ((V)(0D)), ((V)(0.06)), ((V)(10D)), ((V)(10D))), ((V)("i"))), "e", ref _mc246[84], ((V)("emit")), ((V)("cheese")), ((V)("head")), ((V)(2D))), "to", ref _mc246[85], ((V)(200D)), Lit(ref _sh[92], _ln[92], ((V)(0D))), ((V)("io")));
Call(swing_37, V.Undef, t_245, ((V)(1300D)), ((V)(3D)), Lit(ref _sh[95], _ln[95], ((V)(6D)), ((V)(0.6)), ((V)(1.2))), ((V)("io")));
return Call(loopN_43, V.Undef, InvokeC(t_245, "rest", ref _mc246[86], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("A big cheesy stretch (the strings pull from his crust), then a lazy sway that flops his tip."))), Arr(Call(Fn((V _arrowThis253, int _argc247, V _a249, V _a250, V _a251, V _a252, V[] _rest248) => {
MC[] _mc255 = _mc;
V t_254 = default;
t_254 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_254, "wait", ref _mc255[87], ((V)(150D))), "to", ref _mc255[88], ((V)(80D)), Lit(ref _sh[100], _ln[100], ((V)(1D)), ((V)(0.5)), ((V)(0.7))), ((V)("o"))), "to", ref _mc255[89], ((V)(200D)), Lit(ref _sh[99], _ln[99], ((V)((-1D))), ((V)((-0.1))), ((V)(3D)), ((V)(55D)), ((V)(55D))), ((V)("o"))), "to", ref _mc255[90], ((V)(300D)), Lit(ref _sh[98], _ln[98], ((V)(0.8)), ((V)(0D)), ((V)(0.05))), ((V)("io"))), "to", ref _mc255[91], ((V)(260D)), Lit(ref _sh[97], _ln[97], ((V)((-0.3)))), ((V)("io"))), "to", ref _mc255[92], ((V)(240D)), Lit(ref _sh[96], _ln[96], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_254, "to", ref _mc255[93], ((V)(300D)), Lit(ref _sh[102], _ln[102], ((V)(0.8)), ((V)((-0.1)))), ((V)("io"))), "wait", ref _mc255[94], ((V)(300D))), "to", ref _mc255[95], ((V)(300D)), Lit(ref _sh[101], _ln[101], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_254, "rest", ref _mc255[96], ((V)(400D))), "done", ref _mc255[97]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Jumps - his tip flaps back and forth like a floppy slice - then checks it."))), Arr(Call(Fn((V _arrowThis262, int _argc256, V _a258, V _a259, V _a260, V _a261, V[] _rest257) => {
MC[] _mc264 = _mc;
V t_263 = default;
t_263 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_263, "to", ref _mc264[98], ((V)(150D)), Lit(ref _sh[104], _ln[104], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc264[99], ((V)(320D)), Lit(ref _sh[103], _ln[103], ((V)(0.4)), ((V)(0.9)), ((V)(0.9)), ((V)(20D)), ((V)(20D)), ((V)(0.5))), ((V)("io"))), "e", ref _mc264[100], ((V)("emit")), ((V)("cheese")), ((V)("body")), ((V)(3D))), "wait", ref _mc264[101], ((V)(250D)));
InvokeC(t_263, "to", ref _mc264[102], ((V)(120D)), Lit(ref _sh[105], _ln[105], ((V)((-0.15))), ((V)((-0.5))), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
Call(jelly_39, V.Undef, t_263, ((V)(0.7)), ((V)(3D)), ((V)(280D)), ((V)("flop")));
InvokeC(t_263, "to", ref _mc264[103], ((V)(220D)), Lit(ref _sh[106], _ln[106], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_43, V.Undef, t_263);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed, his tip flops and the cheese stretches; it all wobbles back."))), Arr(Call(Fn((V _arrowThis271, int _argc265, V _a267, V _a268, V _a269, V _a270, V[] _rest266) => {
MC[] _mc273 = _mc;
V t_272 = default;
t_272 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_272, "to", ref _mc273[104], ((V)(900D)), Lit(ref _sh[108], _ln[108], ((V)(1D)), ((V)(0.03)), ((V)(0.4))), ((V)("i"))), "wait", ref _mc273[105], ((V)(300D))), "e", ref _mc273[106], ((V)("blink"))), "to", ref _mc273[107], ((V)(200D)), Lit(ref _sh[107], _ln[107], ((V)(0.6)), ((V)(0D))), ((V)("o")));
InvokeC(InvokeC(InvokeC(InvokeC(t_272, "to", ref _mc273[108], ((V)(200D)), Lit(ref _sh[112], _ln[112], ((V)((-0.9))), ((V)(0.06))), ((V)("io"))), "to", ref _mc273[109], ((V)(360D)), Lit(ref _sh[111], _ln[111], ((V)(145D)), ((V)(145D)), ((V)(0.2))), ((V)("io"))), "to", ref _mc273[110], ((V)(260D)), Lit(ref _sh[110], _ln[110], ((V)((-0.15)))), ((V)("o"))), "to", ref _mc273[111], ((V)(320D)), Lit(ref _sh[109], _ln[109], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_272, "wait", ref _mc273[112], ((V)(250D))), "rest", ref _mc273[113], ((V)(450D))), "done", ref _mc273[114]);
return default;
}, 0, "", true), V.Undef), ((V)("Floppy tip")), ((V)("His tip slowly droops over his head - he looks up and props it back up with both paws."))), Lit(ref _sh[113], _ln[113], ((V)(0.5)), ((V)(0.3))), Lit(ref _sh[115], _ln[115], ((V)(1100D)), Lit(ref _sh[114], _ln[114], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.14))), ((V)("o"))), Arr(((V)(260D)), ((V)(0.06)), ((V)("io"))), Arr(((V)(420D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(160D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(380D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(600D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.3))), Arr(((V)(300D)), ((V)(0D)), ((V)("io"))))))), Lit(ref _sh[146], _ln[146], Arr(Call(Fn((V _arrowThis280, int _argc274, V _a276, V _a277, V _a278, V _a279, V[] _rest275) => {
MC[] _mc282 = _mc;
V t_281 = default;
t_281 = Call(TL_30, V.Undef, Lit(ref _sh[117], _ln[117], ((V)(1D)), ((V)(1D))));
InvokeC(InvokeC(InvokeC(InvokeC(t_281, "to", ref _mc282[115], ((V)(320D)), Lit(ref _sh[120], _ln[120], ((V)((-0.2))), ((V)(0.04)), ((V)(0.6))), ((V)("io"))), "wait", ref _mc282[116], ((V)(200D))), "to", ref _mc282[117], ((V)(300D)), Lit(ref _sh[119], _ln[119], ((V)(0.04)), ((V)((-0.04))), ((V)(0D))), ((V)("o"))), "to", ref _mc282[118], ((V)(200D)), Lit(ref _sh[118], _ln[118], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_281, "to", ref _mc282[119], ((V)(150D)), Lit(ref _sh[122], _ln[122], ((V)(1D)), ((V)(0.3))), ((V)("o"))), "e", ref _mc282[120], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _mc282[121], ((V)(300D)), Lit(ref _sh[121], _ln[121], ((V)(0D))), ((V)("i")));
Call(hopC_45, V.Undef, t_281, ((V)(6D)));
return Call(loopN_43, V.Undef, InvokeC(t_281, "rest", ref _mc282[122], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("A polite little bow, the salmon flakes on his head hop up, then a neat little hop."))), Arr(Call(Fn((V _arrowThis289, int _argc283, V _a285, V _a286, V _a287, V _a288, V[] _rest284) => {
MC[] _mc291 = _mc;
V t_290 = default;
t_290 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_290, "wait", ref _mc291[123], ((V)(150D))), "to", ref _mc291[124], ((V)(80D)), Lit(ref _sh[125], _ln[125], ((V)(1D)), ((V)(0.5)), ((V)(0.7))), ((V)("o"))), "to", ref _mc291[125], ((V)(200D)), Lit(ref _sh[124], _ln[124], ((V)(1D)), ((V)((-0.08))), ((V)(2D))), ((V)("o"))), "to", ref _mc291[126], ((V)(200D)), Lit(ref _sh[123], _ln[123], ((V)(0D)), ((V)(0D))), ((V)("i")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_290, "to", ref _mc291[127], ((V)(250D)), Lit(ref _sh[129], _ln[129], ((V)(0.9)), ((V)((-0.12))), ((V)(0.8))), ((V)("io"))), "to", ref _mc291[128], ((V)(320D)), Call(o_33, V.Undef, Call(both_32, V.Undef, ((V)(4D)), ((V)(4D))), Lit(ref _sh[128], _ln[128], ((V)(20D)), ((V)(20D)))), ((V)("io"))), "to", ref _mc291[129], ((V)(300D)), Call(o_33, V.Undef, Call(both_32, V.Undef, ((V)(4D)), ((V)((-2D)))), Lit(ref _sh[127], _ln[127], ((V)(0D)), ((V)(35D)), ((V)(35D)))), ((V)("io"))), "to", ref _mc291[130], ((V)(300D)), Call(o_33, V.Undef, NOHANDS_34, Lit(ref _sh[126], _ln[126], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.3)), ((V)(1D)))), ((V)("io"))), "wait", ref _mc291[131], ((V)(200D)));
return InvokeC(InvokeC(t_290, "rest", ref _mc291[132], ((V)(400D))), "done", ref _mc291[133]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("His seaweed jacket slips down - he blushes and tugs it back up neatly."))), Arr(Call(Fn((V _arrowThis298, int _argc292, V _a294, V _a295, V _a296, V _a297, V[] _rest293) => {
MC[] _mc300 = _mc;
V t_299 = default;
t_299 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_299, "to", ref _mc300[134], ((V)(150D)), Lit(ref _sh[131], _ln[131], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc300[135], ((V)(320D)), Lit(ref _sh[130], _ln[130], ((V)(0.4)), ((V)(0.9)), ((V)(20D)), ((V)(20D))), ((V)("io"))), "e", ref _mc300[136], ((V)("emit")), ((V)("rice")), ((V)("body")), ((V)(4D))), "wait", ref _mc300[137], ((V)(250D)));
InvokeC(InvokeC(t_299, "to", ref _mc300[138], ((V)(120D)), Lit(ref _sh[133], _ln[133], ((V)((-0.15))), ((V)(0.7)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "to", ref _mc300[139], ((V)(260D)), Lit(ref _sh[132], _ln[132], ((V)(0D))), ((V)("i")));
Call(jelly_39, V.Undef, t_299, ((V)(0.08)), ((V)(3D)), ((V)(240D)));
InvokeC(t_299, "to", ref _mc300[140], ((V)(200D)), Lit(ref _sh[134], _ln[134], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_43, V.Undef, t_299);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed, a few rice grains fly, he springs back and his salmon flakes bob."))), Arr(Call(Fn((V _arrowThis307, int _argc301, V _a303, V _a304, V _a305, V _a306, V[] _rest302) => {
MC[] _mc309 = _mc;
V t_308 = default;
t_308 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_308, "to", ref _mc309[141], ((V)(300D)), Call(o_33, V.Undef, Call(both_32, V.Undef, ((V)(3D)), ((V)(6D))), Lit(ref _sh[142], _ln[142], ((V)(18D)), ((V)(18D)), ((V)(0.7)), ((V)((-0.08))))), ((V)("io"))), "osc", ((V)(800D)), ((V)(2D)), Lit(ref _sh[140], _ln[140], ((V)(0.6))), Lit(ref _sh[141], _ln[141], ((V)((-0.3)))), ((V)("io"))), "to", ref _mc309[142], ((V)(200D)), Lit(ref _sh[139], _ln[139], ((V)(0D))), ((V)("io"))), "to", ref _mc309[143], ((V)(300D)), Call(o_33, V.Undef, NOHANDS_34, Lit(ref _sh[138], _ln[138], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "to", ref _mc309[144], ((V)(200D)), Lit(ref _sh[137], _ln[137], ((V)((-0.1)))), ((V)("io"))), "to", ref _mc309[145], ((V)(200D)), Lit(ref _sh[136], _ln[136], ((V)(0D))), ((V)("io"))), "to", ref _mc309[146], ((V)(300D)), Lit(ref _sh[135], _ln[135], ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_308, "wait", ref _mc309[147], ((V)(300D))), "rest", ref _mc309[148], ((V)(450D))), "done", ref _mc309[149]);
return default;
}, 0, "", true), V.Undef), ((V)("Jacket tug")), ((V)("Straightens his seaweed jacket with both paws, smooths it and gives a neat nod."))), Lit(ref _sh[143], _ln[143], ((V)(0.3))), Lit(ref _sh[145], _ln[145], ((V)(1100D)), Lit(ref _sh[144], _ln[144], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.07)), ((V)("io"))), Arr(((V)(400D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(400D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0.3))), Arr(((V)(300D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(1D)), ((V)("o"))), Arr(((V)(800D)), ((V)(1D))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("rice")), ((V)("body")), ((V)(3D)))))), Lit(ref _sh[179], _ln[179], Arr(Call(Fn((V _arrowThis316, int _argc310, V _a312, V _a313, V _a314, V _a315, V[] _rest311) => {
MC[] _mc318 = _mc;
V t_317 = default;
t_317 = Call(TL_30, V.Undef, Lit(ref _sh[147], _ln[147], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_317, "to", ref _mc318[150], ((V)(320D)), Lit(ref _sh[151], _ln[151], ((V)(0.8)), ((V)(120D))), ((V)("o"))), "to", ref _mc318[151], ((V)(200D)), Lit(ref _sh[150], _ln[150], ((V)(1D))), ((V)("io"))), "wait", ref _mc318[152], ((V)(250D))), "to", ref _mc318[153], ((V)(260D)), Lit(ref _sh[149], _ln[149], ((V)(0D)), ((V)(0D))), ((V)("i"))), "to", ref _mc318[154], ((V)(200D)), Lit(ref _sh[148], _ln[148], ((V)(0D))), ((V)("io")));
InvokeC(Invoke(t_317, "osc", ((V)(900D)), ((V)(2D)), Lit(ref _sh[153], _ln[153], ((V)((-14D))), ((V)((-4D)))), Lit(ref _sh[154], _ln[154], ((V)(14D)), ((V)(4D))), ((V)("io"))), "to", ref _mc318[155], ((V)(240D)), Lit(ref _sh[152], _ln[152], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_35, V.Undef, t_317, Lit(ref _sh[157], _ln[157], ((V)(10D)), ((V)(160D)), ((V)(250D)), ((V)(0.16)), ((V)(50D)), Lit(ref _sh[155], _ln[155], ((V)(180D))), Lit(ref _sh[156], _ln[156], ((V)(360D))), Arr(Arr(((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))))));
InvokeC(t_317, "to", ref _mc318[156], ((V)(1D)), Lit(ref _sh[158], _ln[158], ((V)(0D))), ((V)("l")));
Call(land_40, V.Undef, t_317, ((V)(0.06)), ((V)(2D)), ((V)(220D)));
return Call(loopN_43, V.Undef, InvokeC(t_317, "rest", ref _mc318[157], ((V)(300D))), ((V)(2D)));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Tips her shell cap like a hat (her runny yolk wobbles), rocks on her round bottom, then a happy little somersault."))), Arr(Call(Fn((V _arrowThis325, int _argc319, V _a321, V _a322, V _a323, V _a324, V[] _rest320) => {
MC[] _mc327 = _mc;
V t_326 = default;
t_326 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_326, "wait", ref _mc327[158], ((V)(150D))), "to", ref _mc327[159], ((V)(70D)), Lit(ref _sh[163], _ln[163], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(1.1)), ((V)((-0.08))), ((V)(2D))), ((V)("o"))), "to", ref _mc327[160], ((V)(200D)), Lit(ref _sh[162], _ln[162], ((V)(1.3)), ((V)(0D)), ((V)(0.04))), ((V)("io"))), "wait", ref _mc327[161], ((V)(350D))), "to", ref _mc327[162], ((V)(320D)), Lit(ref _sh[161], _ln[161], ((V)(0D)), ((V)(0D))), ((V)("i"))), "to", ref _mc327[163], ((V)(160D)), Lit(ref _sh[160], _ln[160], ((V)(0.05))), ((V)("o"))), "to", ref _mc327[164], ((V)(200D)), Lit(ref _sh[159], _ln[159], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_326, "to", ref _mc327[165], ((V)(300D)), Lit(ref _sh[165], _ln[165], ((V)((-0.8)))), ((V)("o"))), "wait", ref _mc327[166], ((V)(250D))), "to", ref _mc327[167], ((V)(300D)), Lit(ref _sh[164], _ln[164], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_326, "rest", ref _mc327[168], ((V)(400D))), "done", ref _mc327[169]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Her shell cap pops right off in surprise, the yolk jiggles, and it drops back on."))), Arr(Call(Fn((V _arrowThis334, int _argc328, V _a330, V _a331, V _a332, V _a333, V[] _rest329) => {
MC[] _mc336 = _mc;
V t_335 = default;
t_335 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(t_335, "to", ref _mc336[170], ((V)(150D)), Lit(ref _sh[167], _ln[167], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc336[171], ((V)(320D)), Lit(ref _sh[166], _ln[166], ((V)(0.36)), ((V)(0.9)), ((V)(20D)), ((V)(20D))), ((V)("io"))), "wait", ref _mc336[172], ((V)(250D)));
InvokeC(InvokeC(t_335, "to", ref _mc336[173], ((V)(140D)), Lit(ref _sh[169], _ln[169], ((V)((-0.12))), ((V)(0.7)), ((V)(1.5)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "to", ref _mc336[174], ((V)(300D)), Lit(ref _sh[168], _ln[168], ((V)(0D))), ((V)("i")));
Call(jelly_39, V.Undef, t_335, ((V)(0.08)), ((V)(3D)), ((V)(240D)));
InvokeC(t_335, "to", ref _mc336[175], ((V)(400D)), Lit(ref _sh[170], _ln[170], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_43, V.Undef, t_335);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed down flat - her cap pops up and the yolk wobbles - then she springs back."))), Arr(Call(Fn((V _arrowThis343, int _argc337, V _a339, V _a340, V _a341, V _a342, V[] _rest338) => {
MC[] _mc345 = _mc;
V t_344 = default;
t_344 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_344, "to", ref _mc345[176], ((V)(400D)), Lit(ref _sh[175], _ln[175], ((V)(0.75)), ((V)(140D)), ((V)((-4D))), ((V)(0.4)), ((V)(1D))), ((V)("io"))), "wait", ref _mc345[177], ((V)(150D))), "to", ref _mc345[178], ((V)(250D)), Lit(ref _sh[174], _ln[174], ((V)(0.8))), ((V)("io"))), "to", ref _mc345[179], ((V)(300D)), Lit(ref _sh[173], _ln[173], ((V)((-0.12)))), ((V)("io"))), "wait", ref _mc345[180], ((V)(300D))), "to", ref _mc345[181], ((V)(300D)), Lit(ref _sh[172], _ln[172], ((V)(0D))), ((V)("io"))), "to", ref _mc345[182], ((V)(360D)), Lit(ref _sh[171], _ln[171], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_344, "wait", ref _mc345[183], ((V)(300D))), "rest", ref _mc345[184], ((V)(450D))), "done", ref _mc345[185]);
return default;
}, 0, "", true), V.Undef), ((V)("Hat tip")), ((V)("Lifts her shell cap like a hat and gives a little bow, her runny yolk peeking out."))), Lit(ref _sh[176], _ln[176], ((V)(0.3))), Lit(ref _sh[178], _ln[178], ((V)(1100D)), Lit(ref _sh[177], _ln[177], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.14))), ((V)("o"))), Arr(((V)(260D)), ((V)(0.06)), ((V)("io"))), Arr(((V)(420D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.3))), Arr(((V)(120D)), ((V)(0.9)), ((V)("o"))), Arr(((V)(600D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(1.2)), ((V)("o"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))))), Lit(ref _sh[207], _ln[207], Arr(Call(Fn((V _arrowThis352, int _argc346, V _a348, V _a349, V _a350, V _a351, V[] _rest347) => {
MC[] _mc356 = _mc;
V t_353 = default;
t_353 = Call(TL_30, V.Undef, Lit(ref _sh[180], _ln[180], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
{
double i_354 = 0;
i_354 = 0D;
while (true) {
if (!((i_354 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_353, "to", ref _mc356[186], ((V)(120D)), Lit(ref _sh[182], _ln[182], ((V)((-0.7))), ((V)(0.04))), ((V)("o"))), "to", ref _mc356[187], ((V)(200D)), Lit(ref _sh[181], _ln[181], ((V)(0.6)), ((V)((-0.03)))), ((V)("o"))), "e", ref _mc356[188], ((V)("emit")), ((V)("lettuce")), ((V)("head")), ((V)(1D)));
i_354++;
}
}
InvokeC(t_353, "to", ref _mc356[189], ((V)(200D)), Lit(ref _sh[183], _ln[183], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(hopC_45, V.Undef, t_353, ((V)(7D)), Lit(ref _sh[186], _ln[186], Lit(ref _sh[184], _ln[184], ((V)(0.5))), Lit(ref _sh[185], _ln[185], ((V)(0D)))));
return Call(loopN_43, V.Undef, InvokeC(t_353, "rest", ref _mc356[190], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Snaps his shell open and shut like happy chomps, lettuce flies, then a hop."))), Arr(Call(Fn((V _arrowThis363, int _argc357, V _a359, V _a360, V _a361, V _a362, V[] _rest358) => {
MC[] _mc365 = _mc;
V t_364 = default;
t_364 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_364, "wait", ref _mc365[191], ((V)(150D))), "to", ref _mc365[192], ((V)(70D)), Lit(ref _sh[189], _ln[189], ((V)((-0.8))), ((V)(1D)), ((V)(0.4)), ((V)(0.06))), ((V)("o"))), "wait", ref _mc365[193], ((V)(300D))), "to", ref _mc365[194], ((V)(260D)), Lit(ref _sh[188], _ln[188], ((V)(0.8)), ((V)((-0.05)))), ((V)("o"))), "e", ref _mc365[195], ((V)("emit")), ((V)("lettuce")), ((V)("head")), ((V)(3D))), "to", ref _mc365[196], ((V)(300D)), Lit(ref _sh[187], _ln[187], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_364, "to", ref _mc365[197], ((V)(300D)), Lit(ref _sh[191], _ln[191], ((V)((-0.8)))), ((V)("o"))), "wait", ref _mc365[198], ((V)(250D))), "to", ref _mc365[199], ((V)(300D)), Lit(ref _sh[190], _ln[190], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_364, "rest", ref _mc365[200], ((V)(400D))), "done", ref _mc365[201]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Snaps shut with a crunch, then pops back open and lettuce flies."))), Arr(Call(Fn((V _arrowThis372, int _argc366, V _a368, V _a369, V _a370, V _a371, V[] _rest367) => {
MC[] _mc374 = _mc;
V t_373 = default;
t_373 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_373, "to", ref _mc374[202], ((V)(150D)), Lit(ref _sh[193], _ln[193], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc374[203], ((V)(320D)), Lit(ref _sh[192], _ln[192], ((V)(0.4)), ((V)(1.2)), ((V)(0.9)), ((V)(20D)), ((V)(20D))), ((V)("io"))), "e", ref _mc374[204], ((V)("emit")), ((V)("lettuce")), ((V)("head")), ((V)(3D))), "wait", ref _mc374[205], ((V)(250D)));
InvokeC(InvokeC(t_373, "to", ref _mc374[206], ((V)(120D)), Lit(ref _sh[195], _ln[195], ((V)((-0.15))), ((V)((-0.5))), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "to", ref _mc374[207], ((V)(260D)), Lit(ref _sh[194], _ln[194], ((V)(0D))), ((V)("io")));
Call(jelly_39, V.Undef, t_373, ((V)(0.08)), ((V)(3D)), ((V)(240D)));
InvokeC(t_373, "to", ref _mc374[208], ((V)(200D)), Lit(ref _sh[196], _ln[196], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_43, V.Undef, t_373);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Pressed down, his shell bursts open (lettuce flies), then snaps back."))), Arr(Call(Fn((V _arrowThis381, int _argc375, V _a377, V _a378, V _a379, V _a380, V[] _rest376) => {
MC[] _mc383 = _mc;
V t_382 = default;
t_382 = Call(TL_30, V.Undef);
InvokeC(Invoke(InvokeC(InvokeC(t_382, "to", ref _mc383[209], ((V)(260D)), Lit(ref _sh[201], _ln[201], ((V)(0.8))), ((V)("o"))), "to", ref _mc383[210], ((V)(300D)), Lit(ref _sh[200], _ln[200], ((V)(140D)), ((V)((-0.7))), ((V)(0.05))), ((V)("io"))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[198], _ln[198], ((V)(126D))), Lit(ref _sh[199], _ln[199], ((V)(140D))), ((V)("io"))), "to", ref _mc383[211], ((V)(260D)), Lit(ref _sh[197], _ln[197], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_382, "to", ref _mc383[212], ((V)(160D)), Lit(ref _sh[203], _ln[203], ((V)((-0.3)))), ((V)("o"))), "to", ref _mc383[213], ((V)(240D)), Lit(ref _sh[202], _ln[202], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_382, "wait", ref _mc383[214], ((V)(300D))), "rest", ref _mc383[215], ((V)(450D))), "done", ref _mc383[216]);
return default;
}, 0, "", true), V.Undef), ((V)("Filling fix")), ((V)("Opens up, tucks a stray lettuce leaf back in, snaps shut - perfect."))), Lit(ref _sh[204], _ln[204], ((V)((-0.5)))), Lit(ref _sh[206], _ln[206], ((V)(1000D)), Lit(ref _sh[205], _ln[205], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(240D)), ((V)(0.06)), ((V)("io"))), Arr(((V)(400D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)((-0.5)))), Arr(((V)(120D)), ((V)(0.9)), ((V)("o"))), Arr(((V)(360D)), ((V)((-0.25))), ((V)("io"))), Arr(((V)(600D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("lettuce")), ((V)("head")), ((V)(2D)))))), Lit(ref _sh[228], _ln[228], Arr(Call(Fn((V _arrowThis390, int _argc384, V _a386, V _a387, V _a388, V _a389, V[] _rest385) => {
MC[] _mc392 = _mc;
V t_391 = default;
t_391 = Call(TL_30, V.Undef, Lit(ref _sh[208], _ln[208], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(InvokeC(InvokeC(t_391, "to", ref _mc392[217], ((V)(400D)), Lit(ref _sh[211], _ln[211], ((V)(1D)), ((V)(1D)), ((V)((-0.06)))), ((V)("io"))), "to", ref _mc392[218], ((V)(420D)), Lit(ref _sh[210], _ln[210], ((V)((-1D)))), ((V)("io"))), "to", ref _mc392[219], ((V)(300D)), Lit(ref _sh[209], _ln[209], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc392[220], ((V)("emit")), ((V)("sugar")), ((V)("head")), ((V)(3D)));
Call(hopC_45, V.Undef, t_391, ((V)(7D)));
return Call(loopN_43, V.Undef, InvokeC(t_391, "rest", ref _mc392[221], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Twists like a corkscrew one way then the other, sugar sparkles, then a hop."))), Arr(Call(Fn((V _arrowThis399, int _argc393, V _a395, V _a396, V _a397, V _a398, V[] _rest394) => {
MC[] _mc401 = _mc;
V t_400 = default;
t_400 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_400, "wait", ref _mc401[222], ((V)(150D))), "to", ref _mc401[223], ((V)(80D)), Lit(ref _sh[215], _ln[215], ((V)(1D)), ((V)(0.5)), ((V)(0.7))), ((V)("o"))), "to", ref _mc401[224], ((V)(200D)), Lit(ref _sh[214], _ln[214], ((V)((-0.16))), ((V)(3D)), ((V)(30D)), ((V)(30D))), ((V)("o"))), "e", ref _mc401[225], ((V)("emit")), ((V)("sugar")), ((V)("body")), ((V)(5D))), "to", ref _mc401[226], ((V)(250D)), Lit(ref _sh[213], _ln[213], ((V)(0D)), ((V)(0.05))), ((V)("i"))), "to", ref _mc401[227], ((V)(200D)), Lit(ref _sh[212], _ln[212], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_400, "to", ref _mc401[228], ((V)(300D)), Lit(ref _sh[217], _ln[217], ((V)(0.8))), ((V)("o"))), "wait", ref _mc401[229], ((V)(250D))), "to", ref _mc401[230], ((V)(300D)), Lit(ref _sh[216], _ln[216], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_400, "rest", ref _mc401[231], ((V)(400D))), "done", ref _mc401[232]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Stands up straight in surprise and sugar puffs off him."))), Arr(Call(Fn((V _arrowThis408, int _argc402, V _a404, V _a405, V _a406, V _a407, V[] _rest403) => {
MC[] _mc410 = _mc;
V t_409 = default;
t_409 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_409, "to", ref _mc410[233], ((V)(150D)), Lit(ref _sh[219], _ln[219], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc410[234], ((V)(320D)), Lit(ref _sh[218], _ln[218], ((V)(0.36)), ((V)(0.9)), ((V)(20D)), ((V)(20D))), ((V)("io"))), "e", ref _mc410[235], ((V)("emit")), ((V)("sugar")), ((V)("body")), ((V)(4D))), "wait", ref _mc410[236], ((V)(250D)));
InvokeC(t_409, "to", ref _mc410[237], ((V)(120D)), Lit(ref _sh[220], _ln[220], ((V)((-0.14))), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
Call(jelly_39, V.Undef, t_409, ((V)(0.6)), ((V)(3D)), ((V)(280D)), ((V)("cork")));
InvokeC(t_409, "to", ref _mc410[238], ((V)(220D)), Lit(ref _sh[221], _ln[221], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_43, V.Undef, t_409);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("A crunchy squash, a puff of sugar, his ridges twist as he springs back."))), Arr(Call(Fn((V _arrowThis417, int _argc411, V _a413, V _a414, V _a415, V _a416, V[] _rest412) => {
MC[] _mc419 = _mc;
V t_418 = default;
t_418 = Call(TL_30, V.Undef);
Call(shake_36, V.Undef, t_418, Lit(ref _sh[222], _ln[222], ((V)(90D)), Arr(((V)(0.5)), ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(0.35))), ((V)(0.08)), ((V)(3D)), ((V)(0D)), ((V)(0.6))));
InvokeC(t_418, "e", ref _mc419[239], ((V)("emit")), ((V)("sugar")), ((V)("body")), ((V)(5D)));
InvokeC(InvokeC(t_418, "to", ref _mc419[240], ((V)(300D)), Lit(ref _sh[224], _ln[224], ((V)(0.4)), ((V)(0.6)), ((V)(1D))), ((V)("io"))), "to", ref _mc419[241], ((V)(300D)), Lit(ref _sh[223], _ln[223], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_418, "wait", ref _mc419[242], ((V)(300D))), "rest", ref _mc419[243], ((V)(450D))), "done", ref _mc419[244]);
return default;
}, 0, "", true), V.Undef), ((V)("Sugar shake")), ((V)("Shakes off the extra sugar like a dog after a bath, then a smug little twist."))), Lit(ref _sh[225], _ln[225], ((V)(0.4))), Lit(ref _sh[227], _ln[227], ((V)(1000D)), Lit(ref _sh[226], _ln[226], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)((-0.14))), ((V)("o"))), Arr(((V)(240D)), ((V)(0.06)), ((V)("io"))), Arr(((V)(400D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.4))), Arr(((V)(150D)), ((V)((-0.8))), ((V)("o"))), Arr(((V)(400D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(650D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("sugar")), ((V)("head")), ((V)(3D)))))), Lit(ref _sh[256], _ln[256], Arr(Call(Fn((V _arrowThis426, int _argc420, V _a422, V _a423, V _a424, V _a425, V[] _rest421) => {
MC[] _mc428 = _mc;
V t_427 = default;
t_427 = Call(TL_30, V.Undef, Lit(ref _sh[229], _ln[229], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(InvokeC(t_427, "to", ref _mc428[245], ((V)(220D)), Lit(ref _sh[232], _ln[232], ((V)(0.8)), ((V)(0.4))), ((V)("o"))), "to", ref _mc428[246], ((V)(260D)), Lit(ref _sh[231], _ln[231], ((V)((-0.7))), ((V)((-0.3)))), ((V)("io"))), "to", ref _mc428[247], ((V)(220D)), Lit(ref _sh[230], _ln[230], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(hopC_45, V.Undef, t_427, ((V)(7D)), Lit(ref _sh[235], _ln[235], (true ? V.True : V.False), Lit(ref _sh[233], _ln[233], ((V)(0.4))), Lit(ref _sh[234], _ln[234], ((V)(0D)))));
Call(land_40, V.Undef, t_427, ((V)(0.08)), ((V)(2D)), ((V)(240D)));
Call(hopC_45, V.Undef, t_427, ((V)(7D)), Lit(ref _sh[238], _ln[238], Lit(ref _sh[236], _ln[236], ((V)((-0.4)))), Lit(ref _sh[237], _ln[237], ((V)(0D)))));
return Call(loopN_43, V.Undef, InvokeC(t_427, "rest", ref _mc428[248], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Flicks his knot like a ponytail, then juicy little hops that make it bounce."))), Arr(Call(Fn((V _arrowThis435, int _argc429, V _a431, V _a432, V _a433, V _a434, V[] _rest430) => {
MC[] _mc437 = _mc;
V t_436 = default;
t_436 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_436, "wait", ref _mc437[249], ((V)(150D))), "to", ref _mc437[250], ((V)(70D)), Lit(ref _sh[241], _ln[241], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)((-0.12))), ((V)(3D)), ((V)(0.8))), ((V)("o"))), "e", ref _mc437[251], ((V)("emit")), ((V)("broth")), ((V)("head")), ((V)(4D))), "to", ref _mc437[252], ((V)(240D)), Lit(ref _sh[240], _ln[240], ((V)(0D)), ((V)(0.06)), ((V)((-0.3)))), ((V)("i"))), "to", ref _mc437[253], ((V)(260D)), Lit(ref _sh[239], _ln[239], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_436, "to", ref _mc437[254], ((V)(300D)), Lit(ref _sh[243], _ln[243], ((V)(0.8))), ((V)("o"))), "wait", ref _mc437[255], ((V)(250D))), "to", ref _mc437[256], ((V)(300D)), Lit(ref _sh[242], _ln[242], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_436, "rest", ref _mc437[257], ((V)(400D))), "done", ref _mc437[258]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Jumps - his pleats twist tight and a squirt of broth shoots out of his knot."))), Arr(Call(Fn((V _arrowThis444, int _argc438, V _a440, V _a441, V _a442, V _a443, V[] _rest439) => {
MC[] _mc446 = _mc;
V t_445 = default;
t_445 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_445, "to", ref _mc446[259], ((V)(150D)), Lit(ref _sh[245], _ln[245], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc446[260], ((V)(320D)), Lit(ref _sh[244], _ln[244], ((V)(0.42)), ((V)(0.6)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc446[261], ((V)("emit")), ((V)("broth")), ((V)("head")), ((V)(5D))), "wait", ref _mc446[262], ((V)(250D)));
InvokeC(t_445, "to", ref _mc446[263], ((V)(120D)), Lit(ref _sh[246], _ln[246], ((V)((-0.15))), ((V)((-0.3))), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
Call(jelly_39, V.Undef, t_445, ((V)(0.09)), ((V)(3D)), ((V)(260D)));
InvokeC(t_445, "to", ref _mc446[264], ((V)(220D)), Lit(ref _sh[247], _ln[247], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_43, V.Undef, t_445);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed, a juicy squirt of broth shoots out of his knot; a doughy wobble back."))), Arr(Call(Fn((V _arrowThis453, int _argc447, V _a449, V _a450, V _a451, V _a452, V[] _rest448) => {
MC[] _mc455 = _mc;
V t_454 = default;
t_454 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_454, "to", ref _mc455[265], ((V)(320D)), Lit(ref _sh[252], _ln[252], ((V)(150D)), ((V)((-0.8))), ((V)(0.06))), ((V)("io"))), "to", ref _mc455[266], ((V)(700D)), Lit(ref _sh[251], _ln[251], ((V)(1D)), ((V)(0.3))), ((V)("io"))), "to", ref _mc455[267], ((V)(500D)), Lit(ref _sh[250], _ln[250], ((V)((-0.3))), ((V)((-0.2)))), ((V)("io"))), "to", ref _mc455[268], ((V)(300D)), Lit(ref _sh[249], _ln[249], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc455[269], ((V)("emit")), ((V)("pepper")), ((V)("head")), ((V)(3D))), "to", ref _mc455[270], ((V)(300D)), Lit(ref _sh[248], _ln[248], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_454, "wait", ref _mc455[271], ((V)(300D))), "rest", ref _mc455[272], ((V)(450D))), "done", ref _mc455[273]);
return default;
}, 0, "", true), V.Undef), ((V)("Knot twirl")), ((V)("Reaches up and twirls his top knot neat (the pleats twist with it), a sprinkle of pepper falls."))), Lit(ref _sh[253], _ln[253], ((V)(0.4))), Lit(ref _sh[255], _ln[255], ((V)(1100D)), Lit(ref _sh[254], _ln[254], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(420D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(400D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.4))), Arr(((V)(400D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("broth")), ((V)("head")), ((V)(3D)))))), Lit(ref _sh[278], _ln[278], Arr(Call(Fn((V _arrowThis462, int _argc456, V _a458, V _a459, V _a460, V _a461, V[] _rest457) => {
MC[] _mc464 = _mc;
V t_463 = default;
t_463 = Call(TL_30, V.Undef, Lit(ref _sh[257], _ln[257], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(InvokeC(t_463, "to", ref _mc464[274], ((V)(160D)), Lit(ref _sh[259], _ln[259], ((V)(1D)), ((V)((-0.05)))), ((V)("o"))), "e", ref _mc464[275], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _mc464[276], ((V)(360D)), Lit(ref _sh[258], _ln[258], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(spinR_48, V.Undef, t_463, ((V)(900D)), ((V)(360D)), Lit(ref _sh[260], _ln[260], ((V)(50D)), ((V)(50D))));
InvokeC(t_463, "to", ref _mc464[277], ((V)(200D)), Lit(ref _sh[261], _ln[261], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(hopC_45, V.Undef, t_463, ((V)(6D)));
return Call(loopN_43, V.Undef, InvokeC(t_463, "rest", ref _mc464[278], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("His salmon and veggies pop up out of the rice, a quick spin like a top, then a hop."))), Arr(Call(Fn((V _arrowThis471, int _argc465, V _a467, V _a468, V _a469, V _a470, V[] _rest466) => {
MC[] _mc473 = _mc;
V t_472 = default;
t_472 = Call(TL_30, V.Undef);
InvokeC(InvokeC(t_472, "wait", ref _mc473[279], ((V)(150D))), "to", ref _mc473[280], ((V)(70D)), Lit(ref _sh[262], _ln[262], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(1.3))), ((V)("o")));
Call(hopC_45, V.Undef, t_472, ((V)(8D)), Lit(ref _sh[263], _ln[263], ((V)(60D))));
InvokeC(t_472, "to", ref _mc473[281], ((V)(400D)), Lit(ref _sh[264], _ln[264], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_472, "to", ref _mc473[282], ((V)(300D)), Lit(ref _sh[266], _ln[266], ((V)(0.8))), ((V)("o"))), "wait", ref _mc473[283], ((V)(250D))), "to", ref _mc473[284], ((V)(300D)), Lit(ref _sh[265], _ln[265], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_472, "rest", ref _mc473[285], ((V)(400D))), "done", ref _mc473[286]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("His salmon and veggies shoot up out of the rice and he jumps."))), Arr(Call(Fn((V _arrowThis480, int _argc474, V _a476, V _a477, V _a478, V _a479, V[] _rest475) => {
MC[] _mc482 = _mc;
V t_481 = default;
t_481 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_481, "to", ref _mc482[287], ((V)(150D)), Lit(ref _sh[268], _ln[268], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc482[288], ((V)(320D)), Lit(ref _sh[267], _ln[267], ((V)(0.38)), ((V)(0.9)), ((V)(20D)), ((V)(20D))), ((V)("io"))), "e", ref _mc482[289], ((V)("emit")), ((V)("rice")), ((V)("head")), ((V)(4D))), "wait", ref _mc482[290], ((V)(250D)));
InvokeC(InvokeC(t_481, "to", ref _mc482[291], ((V)(120D)), Lit(ref _sh[270], _ln[270], ((V)((-0.14))), ((V)(0.9)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "to", ref _mc482[292], ((V)(300D)), Lit(ref _sh[269], _ln[269], ((V)(0D))), ((V)("io")));
Call(jelly_39, V.Undef, t_481, ((V)(0.08)), ((V)(3D)), ((V)(240D)));
InvokeC(t_481, "to", ref _mc482[293], ((V)(200D)), Lit(ref _sh[271], _ln[271], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_43, V.Undef, t_481);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Pressed like rolling a mat, rice grains fly, his salmon and veggies pop up."))), Arr(Call(Fn((V _arrowThis489, int _argc483, V _a485, V _a486, V _a487, V _a488, V[] _rest484) => {
MC[] _mc491 = _mc;
V t_490 = default;
t_490 = Call(TL_30, V.Undef);
InvokeC(InvokeC(t_490, "to", ref _mc491[294], ((V)(400D)), Lit(ref _sh[272], _ln[272], ((V)(1D)), ((V)(0.8))), ((V)("io"))), "wait", ref _mc491[295], ((V)(200D)));
Call(spinR_48, V.Undef, t_490, ((V)(2600D)), ((V)(360D)), Lit(ref _sh[273], _ln[273], ((V)(0.3))));
InvokeC(t_490, "to", ref _mc491[296], ((V)(300D)), Lit(ref _sh[274], _ln[274], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_490, "wait", ref _mc491[297], ((V)(300D))), "rest", ref _mc491[298], ((V)(450D))), "done", ref _mc491[299]);
return default;
}, 0, "", true), V.Undef), ((V)("Zen spin")), ((V)("Closes his eyes and turns slowly round like a spinning top, perfectly calm."))), Lit(ref _sh[275], _ln[275], ((V)(0.05)), ((V)(0.3))), Lit(ref _sh[277], _ln[277], ((V)(900D)), Lit(ref _sh[276], _ln[276], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)((-0.14))), ((V)("o"))), Arr(((V)(240D)), ((V)(0.06)), ((V)("io"))), Arr(((V)(400D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.3))), Arr(((V)(120D)), ((V)(1D)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("rice")), ((V)("head")), ((V)(3D)))))), Lit(ref _sh[302], _ln[302], Arr(Call(Fn((V _arrowThis498, int _argc492, V _a494, V _a495, V _a496, V _a497, V[] _rest493) => {
MC[] _mc500 = _mc;
V t_499 = default;
t_499 = Call(TL_30, V.Undef, Lit(ref _sh[279], _ln[279], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(InvokeC(InvokeC(t_499, "to", ref _mc500[300], ((V)(300D)), Lit(ref _sh[281], _ln[281], ((V)(1D)), ((V)((-0.3))), ((V)(0.2)), ((V)(0.5))), ((V)("io"))), "wait", ref _mc500[301], ((V)(300D))), "to", ref _mc500[302], ((V)(250D)), Lit(ref _sh[280], _ln[280], ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)(1D))), ((V)("o"))), "e", ref _mc500[303], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(3D)));
Call(hopC_45, V.Undef, t_499, ((V)(7D)), Lit(ref _sh[284], _ln[284], Lit(ref _sh[282], _ln[282], ((V)(0.8))), Lit(ref _sh[283], _ln[283], ((V)(0D)))));
return Call(loopN_43, V.Undef, InvokeC(t_499, "rest", ref _mc500[304], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Slurps up his noodles, a happy puff of steam, then a hop that lifts a pinch of noodles with his chopsticks."))), Arr(Call(Fn((V _arrowThis507, int _argc501, V _a503, V _a504, V _a505, V _a506, V[] _rest502) => {
MC[] _mc509 = _mc;
V t_508 = default;
t_508 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_508, "wait", ref _mc509[305], ((V)(150D))), "to", ref _mc509[306], ((V)(70D)), Lit(ref _sh[287], _ln[287], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)((-1D))), ((V)((-0.08))), ((V)(3D))), ((V)("o"))), "e", ref _mc509[307], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(5D))), "to", ref _mc509[308], ((V)(250D)), Lit(ref _sh[286], _ln[286], ((V)(1D)), ((V)(0D)), ((V)(0.04))), ((V)("io"))), "to", ref _mc509[309], ((V)(250D)), Lit(ref _sh[285], _ln[285], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_508, "to", ref _mc509[310], ((V)(300D)), Lit(ref _sh[289], _ln[289], ((V)((-0.8)))), ((V)("o"))), "wait", ref _mc509[311], ((V)(250D))), "to", ref _mc509[312], ((V)(300D)), Lit(ref _sh[288], _ln[288], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_508, "rest", ref _mc509[313], ((V)(400D))), "done", ref _mc509[314]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("His chopsticks jump up out of the noodles and a burst of steam puffs out like a whistle."))), Arr(Call(Fn((V _arrowThis516, int _argc510, V _a512, V _a513, V _a514, V _a515, V[] _rest511) => {
MC[] _mc518 = _mc;
V t_517 = default;
t_517 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_517, "to", ref _mc518[315], ((V)(150D)), Lit(ref _sh[291], _ln[291], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc518[316], ((V)(320D)), Lit(ref _sh[290], _ln[290], ((V)(0.38)), ((V)(0.8)), ((V)(0.9)), ((V)(20D)), ((V)(20D))), ((V)("io"))), "e", ref _mc518[317], ((V)("emit")), ((V)("broth")), ((V)("head")), ((V)(4D))), "wait", ref _mc518[318], ((V)(250D)));
InvokeC(InvokeC(t_517, "to", ref _mc518[319], ((V)(120D)), Lit(ref _sh[293], _ln[293], ((V)((-0.14))), ((V)((-0.4))), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "to", ref _mc518[320], ((V)(260D)), Lit(ref _sh[292], _ln[292], ((V)(0D))), ((V)("io")));
Call(jelly_39, V.Undef, t_517, ((V)(0.08)), ((V)(3D)), ((V)(240D)));
InvokeC(t_517, "to", ref _mc518[321], ((V)(200D)), Lit(ref _sh[294], _ln[294], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_43, V.Undef, t_517);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed, a splash of broth and his chopsticks bob, then he springs back."))), Arr(Call(Fn((V _arrowThis525, int _argc519, V _a521, V _a522, V _a523, V _a524, V[] _rest520) => {
MC[] _mc527 = _mc;
V t_526 = default;
t_526 = Call(TL_30, V.Undef);
InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_526, "to", ref _mc527[322], ((V)(400D)), Lit(ref _sh[298], _ln[298], ((V)(1D)), ((V)(1D)), ((V)(0.03))), ((V)("io"))), "e", ref _mc527[323], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(3D))), "osc", ((V)(1600D)), ((V)(4D)), Lit(ref _sh[296], _ln[296], ((V)(0.7))), Lit(ref _sh[297], _ln[297], ((V)((-0.2)))), ((V)("io"))), "e", ref _mc527[324], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(3D))), "to", ref _mc527[325], ((V)(300D)), Lit(ref _sh[295], _ln[295], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_526, "wait", ref _mc527[326], ((V)(300D))), "rest", ref _mc527[327], ((V)(450D))), "done", ref _mc527[328]);
return default;
}, 0, "", true), V.Undef), ((V)("Steam sigh")), ((V)("Closes his eyes in a cosy cloud of steam while his chopsticks twirl up noodles."))), Lit(ref _sh[299], _ln[299], ((V)(0.5))), Lit(ref _sh[301], _ln[301], ((V)(1000D)), Lit(ref _sh[300], _ln[300], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.06)), ((V)("io"))), Arr(((V)(400D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(150D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(400D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(650D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("steam")), ((V)("head")), ((V)(4D)))))), Lit(ref _sh[329], _ln[329], Arr(Call(Fn((V _arrowThis534, int _argc528, V _a530, V _a531, V _a532, V _a533, V[] _rest529) => {
MC[] _mc536 = _mc;
V t_535 = default;
t_535 = Call(TL_30, V.Undef, Lit(ref _sh[303], _ln[303], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(InvokeC(t_535, "to", ref _mc536[329], ((V)(300D)), Lit(ref _sh[305], _ln[305], ((V)(1.2)), ((V)((-0.06))), ((V)(2D))), ((V)("o"))), "e", ref _mc536[330], ((V)("emit")), ((V)("floss")), ((V)("head")), ((V)(3D))), "to", ref _mc536[331], ((V)(500D)), Lit(ref _sh[304], _ln[304], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_535, "to", ref _mc536[332], ((V)(1100D)), Lit(ref _sh[307], _ln[307], ((V)(1D))), ((V)("io"))), "to", ref _mc536[333], ((V)(1D)), Lit(ref _sh[306], _ln[306], ((V)(0D))), ((V)("l")));
Call(hopC_45, V.Undef, t_535, ((V)(6D)));
return Call(loopN_43, V.Undef, InvokeC(t_535, "rest", ref _mc536[334], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Poofs up big and fluffy, her floss swirls round her, then a soft hop."))), Arr(Call(Fn((V _arrowThis543, int _argc537, V _a539, V _a540, V _a541, V _a542, V[] _rest538) => {
MC[] _mc545 = _mc;
V t_544 = default;
t_544 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_544, "wait", ref _mc545[335], ((V)(150D))), "to", ref _mc545[336], ((V)(80D)), Lit(ref _sh[310], _ln[310], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(1.6)), ((V)((-0.1)))), ((V)("o"))), "e", ref _mc545[337], ((V)("emit")), ((V)("floss")), ((V)("head")), ((V)(4D))), "wait", ref _mc545[338], ((V)(300D))), "to", ref _mc545[339], ((V)(900D)), Lit(ref _sh[309], _ln[309], ((V)(0D)), ((V)(0.03))), ((V)("io"))), "to", ref _mc545[340], ((V)(200D)), Lit(ref _sh[308], _ln[308], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_544, "to", ref _mc545[341], ((V)(300D)), Lit(ref _sh[312], _ln[312], ((V)(0.8))), ((V)("o"))), "wait", ref _mc545[342], ((V)(250D))), "to", ref _mc545[343], ((V)(300D)), Lit(ref _sh[311], _ln[311], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_544, "rest", ref _mc545[344], ((V)(400D))), "done", ref _mc545[345]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Poofs out huge in surprise, then slowly fluffs back down."))), Arr(Call(Fn((V _arrowThis552, int _argc546, V _a548, V _a549, V _a550, V _a551, V[] _rest547) => {
MC[] _mc554 = _mc;
V t_553 = default;
t_553 = Call(TL_30, V.Undef);
InvokeC(InvokeC(InvokeC(t_553, "to", ref _mc554[346], ((V)(150D)), Lit(ref _sh[314], _ln[314], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc554[347], ((V)(320D)), Lit(ref _sh[313], _ln[313], ((V)(0.42)), ((V)(0.9)), ((V)(20D)), ((V)(20D))), ((V)("io"))), "wait", ref _mc554[348], ((V)(250D)));
InvokeC(InvokeC(InvokeC(t_553, "to", ref _mc554[349], ((V)(160D)), Lit(ref _sh[316], _ln[316], ((V)((-0.16))), ((V)(1.3)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "e", ref _mc554[350], ((V)("emit")), ((V)("floss")), ((V)("head")), ((V)(4D))), "to", ref _mc554[351], ((V)(500D)), Lit(ref _sh[315], _ln[315], ((V)(0D))), ((V)("io")));
Call(jelly_39, V.Undef, t_553, ((V)(0.08)), ((V)(3D)), ((V)(260D)));
InvokeC(t_553, "to", ref _mc554[352], ((V)(200D)), Lit(ref _sh[317], _ln[317], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_43, V.Undef, t_553);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squished down, then she poofs back out fluffier than before."))), Arr(Call(Fn((V _arrowThis561, int _argc555, V _a557, V _a558, V _a559, V _a560, V[] _rest556) => {
MC[] _mc564 = _mc;
IC[] _ic565 = _ic;
V t_562 = default;
V a_563 = default;
t_562 = Call(TL_30, V.Undef);
InvokeC(t_562, "to", ref _mc564[353], ((V)(700D)), Lit(ref _sh[318], _ln[318], ((V)(6D)), ((V)(1D)), ((V)(1D)), ((V)(40D)), ((V)(40D))), ((V)("io")));
a_563 = GetC(t_562, "t", ref _ic565[26]);
Invoke(t_562, "osc", ((V)(1800D)), ((V)(2D)), Lit(ref _sh[319], _ln[319], ((V)(7.5))), Lit(ref _sh[320], _ln[320], ((V)(5.5))), ((V)("s")));
InvokeC(InvokeC(InvokeC(t_562, "at", ref _mc564[354], a_563), "to", ref _mc564[355], ((V)(1800D)), Lit(ref _sh[322], _ln[322], ((V)(1D))), ((V)("io"))), "to", ref _mc564[356], ((V)(1D)), Lit(ref _sh[321], _ln[321], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(InvokeC(t_562, "to", ref _mc564[357], ((V)(800D)), Lit(ref _sh[325], _ln[325], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc564[358], ((V)(200D)), Lit(ref _sh[324], _ln[324], ((V)(0.05))), ((V)("o"))), "to", ref _mc564[359], ((V)(200D)), Lit(ref _sh[323], _ln[323], ((V)(0D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_562, "wait", ref _mc564[360], ((V)(300D))), "rest", ref _mc564[361], ((V)(450D))), "done", ref _mc564[362]);
return default;
}, 0, "", true), V.Undef), ((V)("Cloud float")), ((V)("Closes her eyes and floats up like a little cloud, her floss drifting round, then sinks softly down."))), Lit(ref _sh[326], _ln[326], ((V)(0.5))), Lit(ref _sh[328], _ln[328], ((V)(1200D)), Lit(ref _sh[327], _ln[327], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.07)), ((V)("io"))), Arr(((V)(420D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(160D)), ((V)(1.3)), ((V)("o"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("floss")), ((V)("head")), ((V)(3D)))))));
DANCES_51 = Lit(ref _sh[505], _ln[505], Arr(Call(Fn((V _arrowThis572, int _argc566, V _a568, V _a569, V _a570, V _a571, V[] _rest567) => {
MC[] _mc578 = _mc;
V t_573 = default;
double B_574 = 0;
V a_575 = default;
t_573 = Call(TL_30, V.Undef, Lit(ref _sh[331], _ln[331], ((V)(0.9)), ((V)(1D))));
B_574 = 500D;
Call(eyes_44, V.Undef, t_573, ((V)(1D)));
{
double i_576 = 0;
i_576 = 0D;
while (true) {
if (!((i_576 < 2D))) break;
InvokeC(InvokeC(t_573, "to", ref _mc578[363], ((V)(B_574)), Lit(ref _sh[333], _ln[333], ((V)(0.9)), ((V)((-1.6))), ((V)((-3D))), ((V)(30D)), ((V)((-6D)))), ((V)("io"))), "to", ref _mc578[364], ((V)(B_574)), Lit(ref _sh[332], _ln[332], ((V)((-0.9))), ((V)(1.6)), ((V)(3D)), ((V)((-6D))), ((V)(30D))), ((V)("io")));
i_576++;
}
}
InvokeC(t_573, "to", ref _mc578[365], ((V)((B_574 * 0.6))), Lit(ref _sh[334], _ln[334], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_579 = 0;
i_579 = 0D;
while (true) {
if (!((i_579 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_573, "to", ref _mc578[366], ((V)(150D)), Lit(ref _sh[336], _ln[336], ((V)((-0.9))), ((V)(0.08))), ((V)("o"))), "e", ref _mc578[367], ((V)("emit")), ((V)("mustard")), ((V)("head")), ((V)(2D))), "to", ref _mc578[368], ((V)((B_574 - 150D))), Lit(ref _sh[335], _ln[335], ((V)(0.3)), ((V)((-0.03)))), ((V)("io")));
i_579++;
}
}
InvokeC(t_573, "to", ref _mc578[369], ((V)(200D)), Lit(ref _sh[337], _ln[337], ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_581 = 0;
i_581 = 0D;
while (true) {
if (!((i_581 < 2D))) break;
Call(hopC_45, V.Undef, t_573, ((V)(8D)), Lit(ref _sh[340], _ln[340], ((i_581 < 1D) ? V.True : V.False), Lit(ref _sh[338], _ln[338], ((V)((NumTruthy(i_581) ? (-0.5) : 0.5)))), Lit(ref _sh[339], _ln[339], ((V)(0D)))));
i_581++;
}
}
a_575 = Call(spinR_48, V.Undef, t_573, ((V)(1300D)), ((V)(360D)), Lit(ref _sh[341], _ln[341], ((V)(70D)), ((V)(70D))));
InvokeC(InvokeC(InvokeC(t_573, "at", ref _mc578[370], a_575), "to", ref _mc578[371], ((V)(500D)), Lit(ref _sh[343], _ln[343], ((V)((-0.7)))), ((V)("o"))), "to", ref _mc578[372], ((V)(800D)), Lit(ref _sh[342], _ln[342], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_573, "at", ref _mc578[373], Add(a_575, ((V)(1301D)))), "to", ref _mc578[374], ((V)(250D)), Lit(ref _sh[344], _ln[344], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_573, "to", ref _mc578[375], ((V)(300D)), Lit(ref _sh[347], _ln[347], ((V)(150D)), ((V)(150D)), ((V)((-0.08))), ((V)(2D))), ((V)("o"))), "e", ref _mc578[376], ((V)("emit")), ((V)("mustard")), ((V)("head")), ((V)(4D))), "to", ref _mc578[377], ((V)(160D)), Lit(ref _sh[346], _ln[346], ((V)((-0.8))), ((V)(0.1)), ((V)(0D))), ((V)("i"))), "e", ref _mc578[378], ((V)("emit")), ((V)("mustard")), ((V)("head")), ((V)(3D))), "to", ref _mc578[379], ((V)(400D)), Lit(ref _sh[345], _ln[345], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc578[380], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc578[381], ((V)(300D)));
return InvokeC(InvokeC(t_573, "rest", ref _mc578[382], ((V)(300D))), "loop", ref _mc578[383], Lit(ref _sh[348], _ln[348], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Bun Hug Wiggle")), ((V)("His sausage slides side to side in the bun while he sways the other way, bun-hug beats squirt mustard, two hops it rides, a spin it trails behind, and a big mustard finale."))), Arr(Call(Fn((V _arrowThis589, int _argc583, V _a585, V _a586, V _a587, V _a588, V[] _rest584) => {
MC[] _mc595 = _mc;
V t_590 = default;
double B_591 = 0;
V a_592 = default;
t_590 = Call(TL_30, V.Undef, Lit(ref _sh[349], _ln[349], ((V)(0.9)), ((V)(1D))));
B_591 = 460D;
{
double i_593 = 0;
i_593 = 0D;
while (true) {
if (!((i_593 < 4D))) break;
InvokeC(InvokeC(InvokeC(t_590, "to", ref _mc595[384], ((V)((B_591 / 2D))), Lit(ref _sh[351], _ln[351], ((V)(0.9)), ((V)((NumTruthy((i_593 % 2D)) ? 0D : 2.4))), ((V)((NumTruthy((i_593 % 2D)) ? 2.4 : 0D))), ((V)((NumTruthy((i_593 % 2D)) ? 1D : (-1D)))), ((V)((NumTruthy((i_593 % 2D)) ? 3D : (-3D))))), ((V)("o"))), "e", ref _mc595[385], ((V)("emit")), ((V)("popk")), ((V)("head")), ((V)(1D))), "to", ref _mc595[386], ((V)((B_591 / 2D))), Lit(ref _sh[350], _ln[350], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
i_593++;
}
}
InvokeC(Invoke(InvokeC(t_590, "to", ref _mc595[387], ((V)(200D)), Lit(ref _sh[355], _ln[355], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io"))), "osc", ((V)(1300D)), ((V)(6D)), Lit(ref _sh[353], _ln[353], ((V)(4D)), ((V)(40D)), ((V)(10D))), Lit(ref _sh[354], _ln[354], ((V)((-4D))), ((V)(10D)), ((V)(40D))), ((V)("io"))), "to", ref _mc595[388], ((V)(200D)), Lit(ref _sh[352], _ln[352], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_35, V.Undef, t_590, Lit(ref _sh[358], _ln[358], ((V)(13D)), ((V)(200D)), ((V)(280D)), ((V)(0.2)), ((V)(120D)), Lit(ref _sh[356], _ln[356], ((V)(1.5))), Lit(ref _sh[357], _ln[357], ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("popk")), ((V)("head")), ((V)(6D))))));
a_592 = Call(spinR_48, V.Undef, t_590, ((V)(1200D)), ((V)(360D)), Lit(ref _sh[359], _ln[359], ((V)(60D)), ((V)(60D))));
InvokeC(t_590, "at", ref _mc595[389], a_592);
{
double i_596 = 0;
i_596 = 0D;
while (true) {
if (!((i_596 < 3D))) break;
InvokeC(InvokeC(t_590, "to", ref _mc595[390], ((V)(200D)), Lit(ref _sh[361], _ln[361], ((V)(0.7))), ((V)("o"))), "to", ref _mc595[391], ((V)(200D)), Lit(ref _sh[360], _ln[360], ((V)(0D))), ((V)("i")));
i_596++;
}
}
InvokeC(t_590, "at", ref _mc595[392], Add(a_592, ((V)(1201D))));
InvokeC(InvokeC(InvokeC(InvokeC(t_590, "to", ref _mc595[393], ((V)(300D)), Lit(ref _sh[363], _ln[363], ((V)(150D)), ((V)(150D)), ((V)(1D))), ((V)("o"))), "wait", ref _mc595[394], ((V)(400D))), "to", ref _mc595[395], ((V)(300D)), Lit(ref _sh[362], _ln[362], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc595[396], ((V)(200D)));
return InvokeC(InvokeC(t_590, "rest", ref _mc595[397], ((V)(300D))), "loop", ref _mc595[398], Lit(ref _sh[364], _ln[364], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Popcorn Pop")), ((V)("Her kernels pop on every step, a fizzing shimmy, a big jump that pops them all at once, a spin with popcorn bouncing and a fizzy cheer."))), Arr(Call(Fn((V _arrowThis604, int _argc598, V _a600, V _a601, V _a602, V _a603, V[] _rest599) => {
MC[] _mc609 = _mc;
V t_605 = default;
double B_606 = 0;
t_605 = Call(TL_30, V.Undef, Lit(ref _sh[365], _ln[365], ((V)(0.9)), ((V)(1D))));
B_606 = 520D;
Call(swing_37, V.Undef, t_605, ((V)(2400D)), ((V)(4D)), Lit(ref _sh[366], _ln[366], ((V)(5D)), ((V)(1.5)), ((V)(0.7)), ((V)(20D)), ((V)((-20D)))), ((V)("io")));
{
double i_607 = 0;
i_607 = 0D;
while (true) {
if (!((i_607 < 2D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_605, "to", ref _mc609[399], ((V)(320D)), Lit(ref _sh[368], _ln[368], ((V)(1D)), ((V)(3D)), ((V)(120D)), ((V)(120D))), ((V)("o"))), "e", ref _mc609[400], ((V)("emit")), ((V)("cheese")), ((V)("head")), ((V)(2D))), "wait", ref _mc609[401], ((V)(160D))), "to", ref _mc609[402], ((V)(260D)), Lit(ref _sh[367], _ln[367], ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(20D))), ((V)("i"))), "wait", ref _mc609[403], ((V)((B_606 - 260D))));
i_607++;
}
}
InvokeC(t_605, "to", ref _mc609[404], ((V)(200D)), Lit(ref _sh[369], _ln[369], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_35, V.Undef, t_605, Lit(ref _sh[372], _ln[372], ((V)(11D)), ((V)(180D)), ((V)(260D)), ((V)(0.18)), ((V)(90D)), ((V)(360D)), Lit(ref _sh[370], _ln[370], ((V)((-0.7)))), Lit(ref _sh[371], _ln[371], ((V)(0D)))));
InvokeC(Invoke(t_605, "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[374], _ln[374], ((V)(1D)), ((V)(3D))), Lit(ref _sh[375], _ln[375], ((V)((-0.6))), ((V)((-3D)))), ((V)("io"))), "to", ref _mc609[405], ((V)(200D)), Lit(ref _sh[373], _ln[373], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_605, "to", ref _mc609[406], ((V)(400D)), Lit(ref _sh[377], _ln[377], ((V)((-0.18))), ((V)(0.6)), ((V)(60D)), ((V)(60D)), ((V)(0.6))), ((V)("io"))), "e", ref _mc609[407], ((V)("emit")), ((V)("cheese")), ((V)("head")), ((V)(2D))), "wait", ref _mc609[408], ((V)(300D))), "to", ref _mc609[409], ((V)(400D)), Lit(ref _sh[376], _ln[376], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc609[410], ((V)(200D)));
return InvokeC(InvokeC(t_605, "rest", ref _mc609[411], ((V)(300D))), "loop", ref _mc609[412], Lit(ref _sh[378], _ln[378], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Cheese Pull Sway")), ((V)("A lazy floppy sway, two big cheese pulls with his crust lifting, a slice spin in the air, a floppy-tip shimmy and a cheesy bow."))), Arr(Call(Fn((V _arrowThis616, int _argc610, V _a612, V _a613, V _a614, V _a615, V[] _rest611) => {
MC[] _mc619 = _mc;
V t_617 = default;
double B_618 = 0;
t_617 = Call(TL_30, V.Undef, Lit(ref _sh[379], _ln[379], ((V)(0.9)), ((V)(1D))));
B_618 = 500D;
InvokeC(InvokeC(InvokeC(t_617, "to", ref _mc619[413], ((V)(400D)), Lit(ref _sh[381], _ln[381], ((V)((-0.2))), ((V)(0.6))), ((V)("io"))), "wait", ref _mc619[414], ((V)(200D))), "to", ref _mc619[415], ((V)(300D)), Lit(ref _sh[380], _ln[380], ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_620 = 0;
i_620 = 0D;
while (true) {
if (!((i_620 < 4D))) break;
double d_622 = 0;
d_622 = (NumTruthy((i_620 % 2D)) ? 1D : (-1D));
InvokeC(InvokeC(t_617, "to", ref _mc619[416], ((V)((B_618 / 2D))), Lit(ref _sh[383], _ln[383], ((V)((d_622 * 3D))), ((V)(((d_622 < 0D) ? 2.4 : 0D))), ((V)(((d_622 > 0D) ? 2.4 : 0D))), ((V)(0.6)), ((V)((d_622 * 2D)))), ((V)("o"))), "to", ref _mc619[417], ((V)((B_618 / 2D))), Lit(ref _sh[382], _ln[382], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
i_620++;
}
}
InvokeC(Invoke(InvokeC(InvokeC(t_617, "to", ref _mc619[418], ((V)(300D)), Lit(ref _sh[388], _ln[388], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc619[419], ((V)(200D)), Call(o_33, V.Undef, Call(both_32, V.Undef, ((V)(3D)), ((V)(6D))), Lit(ref _sh[387], _ln[387], ((V)(18D)), ((V)(18D)))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[385], _ln[385], ((V)(0.7)), ((V)(0.03))), Lit(ref _sh[386], _ln[386], ((V)((-0.3))), ((V)(0D))), ((V)("io"))), "to", ref _mc619[420], ((V)(240D)), Call(o_33, V.Undef, NOHANDS_34, Lit(ref _sh[384], _ln[384], ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
Call(jump_35, V.Undef, t_617, Lit(ref _sh[391], _ln[391], ((V)(11D)), ((V)(180D)), ((V)(260D)), ((V)(0.18)), ((V)(80D)), ((V)(360D)), Lit(ref _sh[389], _ln[389], ((V)(1D))), Lit(ref _sh[390], _ln[390], ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("rice")), ((V)("body")), ((V)(6D))))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_617, "to", ref _mc619[421], ((V)(300D)), Lit(ref _sh[395], _ln[395], ((V)(150D)), ((V)(150D)), ((V)(1D))), ((V)("o"))), "e", ref _mc619[422], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "wait", ref _mc619[423], ((V)(300D))), "to", ref _mc619[424], ((V)(300D)), Lit(ref _sh[394], _ln[394], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc619[425], ((V)(400D)), Lit(ref _sh[393], _ln[393], ((V)((-0.2))), ((V)(0.6))), ((V)("io"))), "wait", ref _mc619[426], ((V)(300D))), "to", ref _mc619[427], ((V)(300D)), Lit(ref _sh[392], _ln[392], ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_617, "rest", ref _mc619[428], ((V)(300D))), "loop", ref _mc619[429], Lit(ref _sh[396], _ln[396], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Rice Ball Roll")), ((V)("A polite bow, neat side steps with his salmon flakes bobbing, a seaweed-jacket shimmy, a spinning hop that scatters rice, a cheer and another bow."))), Arr(Call(Fn((V _arrowThis629, int _argc623, V _a625, V _a626, V _a627, V _a628, V[] _rest624) => {
MC[] _mc635 = _mc;
V t_630 = default;
double B_631 = 0;
t_630 = Call(TL_30, V.Undef, Lit(ref _sh[397], _ln[397], ((V)(0.9)), ((V)(1D))));
B_631 = 480D;
{
double i_632 = 0;
i_632 = 0D;
while (true) {
if (!((i_632 < 4D))) break;
double d_634 = 0;
d_634 = (NumTruthy((i_632 % 2D)) ? 1D : (-1D));
InvokeC(InvokeC(t_630, "to", ref _mc635[430], ((V)((B_631 * 0.55))), NewObj(6).Put("rl", ((V)((d_634 * 22D)))).Put("x", ((V)((d_634 * 6D)))).Put("cap", ((V)(0.5))).PutK(((V)(((d_634 < 0D) ? "armL" : "armR"))), ((V)(120D))).PutK(((V)(((d_634 < 0D) ? "armR" : "armL"))), ((V)(20D))).Put("sq", ((V)(0.03))).V, ((V)("io"))), "to", ref _mc635[431], ((V)((B_631 * 0.45))), Lit(ref _sh[398], _ln[398], ((V)(0D)), ((V)(0D))), ((V)("i")));
i_632++;
}
}
InvokeC(t_630, "to", ref _mc635[432], ((V)(260D)), Lit(ref _sh[399], _ln[399], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_630, "to", ref _mc635[433], ((V)(1000D)), Lit(ref _sh[404], _ln[404], ((V)(360D)), ((V)(22D)), ((V)(40D)), ((V)(40D))), ((V)("io"))), "to", ref _mc635[434], ((V)(1D)), Lit(ref _sh[403], _ln[403], ((V)(0D))), ((V)("l"))), "wait", ref _mc635[435], ((V)(150D))), "to", ref _mc635[436], ((V)(1000D)), Lit(ref _sh[402], _ln[402], ((V)((-360D))), ((V)(0D))), ((V)("io"))), "to", ref _mc635[437], ((V)(1D)), Lit(ref _sh[401], _ln[401], ((V)(0D))), ((V)("l"))), "to", ref _mc635[438], ((V)(200D)), Lit(ref _sh[400], _ln[400], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_630, "to", ref _mc635[439], ((V)(200D)), Lit(ref _sh[408], _ln[408], ((V)(0.14))), ((V)("io"))), "to", ref _mc635[440], ((V)(120D)), Lit(ref _sh[407], _ln[407], ((V)(1.2)), ((V)((-0.1))), ((V)(1.4)), ((V)(0.6)), ((V)(0.5))), ((V)("o"))), "wait", ref _mc635[441], ((V)(500D))), "to", ref _mc635[442], ((V)(360D)), Lit(ref _sh[406], _ln[406], ((V)(0D)), ((V)(0.06))), ((V)("i"))), "to", ref _mc635[443], ((V)(200D)), Lit(ref _sh[405], _ln[405], ((V)(0D)), ((V)(0.6)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_35, V.Undef, t_630, Lit(ref _sh[411], _ln[411], ((V)(12D)), ((V)(180D)), ((V)(280D)), ((V)(0.18)), ((V)(80D)), Lit(ref _sh[409], _ln[409], ((V)((-180D)))), Lit(ref _sh[410], _ln[410], ((V)((-360D))))));
InvokeC(t_630, "to", ref _mc635[444], ((V)(1D)), Lit(ref _sh[412], _ln[412], ((V)(0D))), ((V)("l")));
InvokeC(Invoke(t_630, "osc", ((V)(1000D)), ((V)(4D)), Lit(ref _sh[414], _ln[414], ((V)(10D)), ((V)(0.8))), Lit(ref _sh[415], _ln[415], ((V)((-10D))), ((V)(0.3))), ((V)("io"))), "to", ref _mc635[445], ((V)(200D)), Lit(ref _sh[413], _ln[413], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_630, "to", ref _mc635[446], ((V)(400D)), Lit(ref _sh[417], _ln[417], ((V)(0.6)), ((V)((-0.14))), ((V)(0.6)), ((V)(120D))), ((V)("io"))), "wait", ref _mc635[447], ((V)(300D))), "to", ref _mc635[448], ((V)(400D)), Lit(ref _sh[416], _ln[416], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc635[449], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc635[450], ((V)(200D)));
return InvokeC(InvokeC(t_630, "rest", ref _mc635[451], ((V)(300D))), "loop", ref _mc635[452], Lit(ref _sh[418], _ln[418], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Roly-Poly Rock")), ((V)("Rocks side to side on her round bottom tipping her shell cap on every beat, rolls right over and back, the cap pops off and lands back while her yolk wobbles, a somersault, a wobble and a hat-tip bow."))), Arr(Call(Fn((V _arrowThis642, int _argc636, V _a638, V _a639, V _a640, V _a641, V[] _rest637) => {
MC[] _mc649 = _mc;
V t_643 = default;
double B_644 = 0;
V a_645 = default;
t_643 = Call(TL_30, V.Undef, Lit(ref _sh[419], _ln[419], ((V)(0.9)), ((V)(1D))));
B_644 = 420D;
{
double i_646 = 0;
i_646 = 0D;
while (true) {
if (!((i_646 < 6D))) break;
double d_648 = 0;
d_648 = (NumTruthy((i_646 % 2D)) ? 1D : (-1D));
InvokeC(InvokeC(t_643, "to", ref _mc649[453], ((V)((B_644 * 0.3))), NewObj(5).Put("snap", ((V)((-0.6)))).PutK(((V)(((d_648 < 0D) ? "armL" : "armR"))), ((V)(150D))).PutK(((V)(((d_648 < 0D) ? "armR" : "armL"))), ((V)(30D))).PutK(((V)(((d_648 < 0D) ? "footL" : "footR"))), ((V)(2.2))).Put("tilt", ((V)((d_648 * 3D)))).V, ((V)("o"))), "to", ref _mc649[454], ((V)((B_644 * 0.7))), Lit(ref _sh[420], _ln[420], ((V)(0.5)), ((V)(0D)), ((V)(0D))), ((V)("io")));
i_646++;
}
}
InvokeC(t_643, "to", ref _mc649[455], ((V)(200D)), Lit(ref _sh[421], _ln[421], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
a_645 = Call(spinR_48, V.Undef, t_643, ((V)(1200D)), ((V)(360D)), Lit(ref _sh[422], _ln[422], ((V)(60D)), ((V)(150D))));
InvokeC(t_643, "at", ref _mc649[456], a_645);
{
double i_650 = 0;
i_650 = 0D;
while (true) {
if (!((i_650 < 3D))) break;
InvokeC(InvokeC(t_643, "to", ref _mc649[457], ((V)(150D)), Lit(ref _sh[424], _ln[424], ((V)((-0.5)))), ((V)("o"))), "to", ref _mc649[458], ((V)(250D)), Lit(ref _sh[423], _ln[423], ((V)(0.4))), ((V)("io")));
i_650++;
}
}
InvokeC(InvokeC(t_643, "at", ref _mc649[459], Add(a_645, ((V)(1201D)))), "to", ref _mc649[460], ((V)(200D)), Lit(ref _sh[425], _ln[425], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_35, V.Undef, t_643, Lit(ref _sh[428], _ln[428], ((V)(10D)), ((V)(160D)), ((V)(240D)), ((V)(0.18)), ((V)(120D)), Lit(ref _sh[426], _ln[426], ((V)(1.2))), Lit(ref _sh[427], _ln[427], ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("lettuce")), ((V)("head")), ((V)(5D))))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_643, "to", ref _mc649[461], ((V)(300D)), Lit(ref _sh[430], _ln[430], ((V)(160D)), ((V)(20D)), ((V)((-4D))), ((V)((-0.4)))), ((V)("o"))), "e", ref _mc649[462], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "wait", ref _mc649[463], ((V)(500D))), "to", ref _mc649[464], ((V)(300D)), Lit(ref _sh[429], _ln[429], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc649[465], ((V)(200D)));
return InvokeC(InvokeC(t_643, "rest", ref _mc649[466], ((V)(300D))), "loop", ref _mc649[467], Lit(ref _sh[431], _ln[431], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Taco Snap")), ((V)("Snaps his shell like castanets on every beat with flamenco arms and stamps, a spin, a jump that showers lettuce, and an ole."))), Arr(Call(Fn((V _arrowThis658, int _argc652, V _a654, V _a655, V _a656, V _a657, V[] _rest653) => {
MC[] _mc665 = _mc;
V t_659 = default;
double B_660 = 0;
V a_661 = default;
t_659 = Call(TL_30, V.Undef, Lit(ref _sh[432], _ln[432], ((V)(0.9)), ((V)(1D))));
B_660 = 520D;
{
double i_662 = 0;
i_662 = 0D;
while (true) {
if (!((i_662 < 4D))) break;
double d_664 = 0;
d_664 = ((i_662 < 2D) ? 1D : (-1D));
InvokeC(InvokeC(t_659, "to", ref _mc665[468], ((V)((B_660 * 0.4))), NewObj(5).Put("x", ((V)((d_664 * (NumTruthy((i_662 % 2D)) ? 4D : 2D))))).PutK(((V)((NumTruthy((i_662 % 2D)) ? "footR" : "footL"))), ((V)(2.5))).Put("armL", ((V)(60D))).Put("armR", ((V)(20D))).Put("lean", ((V)((d_664 * 1.2)))).V, ((V)("o"))), "to", ref _mc665[469], ((V)((B_660 * 0.6))), Lit(ref _sh[433], _ln[433], ((V)(0D)), ((V)(0D))), ((V)("i")));
i_662++;
}
}
InvokeC(t_659, "to", ref _mc665[470], ((V)(300D)), Lit(ref _sh[434], _ln[434], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
a_661 = Call(spinR_48, V.Undef, t_659, ((V)(1500D)), ((V)(720D)), Lit(ref _sh[435], _ln[435], ((V)(120D)), ((V)(120D)), ((V)(2D))));
InvokeC(InvokeC(InvokeC(InvokeC(t_659, "at", ref _mc665[471], a_661), "to", ref _mc665[472], ((V)(600D)), Lit(ref _sh[438], _ln[438], ((V)(1.2))), ((V)("io"))), "to", ref _mc665[473], ((V)(900D)), Lit(ref _sh[437], _ln[437], ((V)((-0.4)))), ((V)("io"))), "to", ref _mc665[474], ((V)(1D)), Lit(ref _sh[436], _ln[436], ((V)((-0.4)))), ((V)("l")));
InvokeC(InvokeC(InvokeC(t_659, "at", ref _mc665[475], Add(a_661, ((V)(1501D)))), "to", ref _mc665[476], ((V)(300D)), Lit(ref _sh[439], _ln[439], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc665[477], ((V)("emit")), ((V)("sugar")), ((V)("head")), ((V)(4D)));
InvokeC(InvokeC(InvokeC(t_659, "to", ref _mc665[478], ((V)(600D)), Lit(ref _sh[441], _ln[441], ((V)((-14D))), ((V)((-2D))), ((V)(150D)), ((V)(40D)), ((V)(0.5))), ((V)("io"))), "wait", ref _mc665[479], ((V)(500D))), "to", ref _mc665[480], ((V)(500D)), Lit(ref _sh[440], _ln[440], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_659, "to", ref _mc665[481], ((V)(300D)), Lit(ref _sh[443], _ln[443], ((V)(150D)), ((V)(6D))), ((V)("o"))), "e", ref _mc665[482], ((V)("emit")), ((V)("sugar")), ((V)("body")), ((V)(5D))), "wait", ref _mc665[483], ((V)(500D))), "to", ref _mc665[484], ((V)(300D)), Lit(ref _sh[442], _ln[442], ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc665[485], ((V)(200D)));
return InvokeC(InvokeC(t_659, "rest", ref _mc665[486], ((V)(300D))), "loop", ref _mc665[487], Lit(ref _sh[444], _ln[444], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Churro Corkscrew")), ((V)("Suave tango steps, a double spin that twists his ridges into a corkscrew, a deep tango dip and a sugar-dusted pose."))), Arr(Call(Fn((V _arrowThis672, int _argc666, V _a668, V _a669, V _a670, V _a671, V[] _rest667) => {
MC[] _mc679 = _mc;
V t_673 = default;
double B_674 = 0;
V a_675 = default;
t_673 = Call(TL_30, V.Undef, Lit(ref _sh[445], _ln[445], ((V)(0.9)), ((V)(1D))));
B_674 = 500D;
{
double i_676 = 0;
i_676 = 0D;
while (true) {
if (!((i_676 < 4D))) break;
double d_678 = 0;
d_678 = (NumTruthy((i_676 % 2D)) ? 1D : (-1D));
InvokeC(t_673, "to", ref _mc679[488], ((V)(B_674)), Lit(ref _sh[446], _ln[446], ((V)((d_678 * 1D))), ((V)(((-d_678) * 0.8))), ((V)((d_678 * 3D))), ((V)(((d_678 < 0D) ? 60D : 10D))), ((V)(((d_678 > 0D) ? 60D : 10D)))), ((V)("io")));
i_676++;
}
}
InvokeC(t_673, "to", ref _mc679[489], ((V)(300D)), Lit(ref _sh[447], _ln[447], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_680 = 0;
i_680 = 0D;
while (true) {
if (!((i_680 < 3D))) break;
Call(hopC_45, V.Undef, t_673, ((V)(7D)), Lit(ref _sh[450], _ln[450], ((i_680 < 2D) ? V.True : V.False), Lit(ref _sh[448], _ln[448], ((V)((NumTruthy((i_680 % 2D)) ? 0.6 : (-0.6))))), Lit(ref _sh[449], _ln[449], ((V)(0D)))));
i_680++;
}
}
a_675 = Call(spinR_48, V.Undef, t_673, ((V)(1400D)), ((V)(360D)), Lit(ref _sh[451], _ln[451], ((V)(70D)), ((V)(70D))));
InvokeC(InvokeC(InvokeC(t_673, "at", ref _mc679[490], a_675), "to", ref _mc679[491], ((V)(700D)), Lit(ref _sh[453], _ln[453], ((V)(1.1)), ((V)((-0.8)))), ((V)("io"))), "to", ref _mc679[492], ((V)(700D)), Lit(ref _sh[452], _ln[452], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_673, "at", ref _mc679[493], Add(a_675, ((V)(1401D)))), "to", ref _mc679[494], ((V)(200D)), Lit(ref _sh[454], _ln[454], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(shake_36, V.Undef, t_673, Lit(ref _sh[455], _ln[455], ((V)(90D)), Arr(((V)(0.4)), ((V)(0.9)), ((V)(1D)), ((V)(0.6)), ((V)(0.3))), ((V)(0.06)), ((V)(3D)), ((V)(0D)), ((V)(0.5))));
InvokeC(t_673, "e", ref _mc679[495], ((V)("emit")), ((V)("pepper")), ((V)("head")), ((V)(5D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_673, "to", ref _mc679[496], ((V)(200D)), Lit(ref _sh[458], _ln[458], ((V)(0.18)), ((V)(0.5))), ((V)("io"))), "to", ref _mc679[497], ((V)(120D)), Lit(ref _sh[457], _ln[457], ((V)((-0.1))), ((V)(3D)), ((V)(150D)), ((V)(150D)), ((V)((-0.3))), ((V)(0.5)), ((V)(0.5))), ((V)("o"))), "e", ref _mc679[498], ((V)("emit")), ((V)("broth")), ((V)("head")), ((V)(6D))), "to", ref _mc679[499], ((V)(300D)), Lit(ref _sh[456], _ln[456], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc679[500], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc679[501], ((V)(200D)));
return InvokeC(InvokeC(t_673, "rest", ref _mc679[502], ((V)(300D))), "loop", ref _mc679[503], Lit(ref _sh[459], _ln[459], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Topknot Twist")), ((V)("Twists his pleats one way and the other with his knot whipping round, juicy bounces, a twirling spin, a pepper shake and a big juicy squirt."))), Arr(Call(Fn((V _arrowThis688, int _argc682, V _a684, V _a685, V _a686, V _a687, V[] _rest683) => {
MC[] _mc694 = _mc;
V t_689 = default;
double B_690 = 0;
V a_691 = default;
t_689 = Call(TL_30, V.Undef, Lit(ref _sh[460], _ln[460], ((V)(0.9)), ((V)(1D))));
B_690 = 500D;
{
double i_692 = 0;
i_692 = 0D;
while (true) {
if (!((i_692 < 4D))) break;
InvokeC(InvokeC(t_689, "to", ref _mc694[504], ((V)((B_690 / 2D))), Lit(ref _sh[462], _ln[462], ((V)(0.9)), ((V)((NumTruthy((i_692 % 2D)) ? 1.5 : (-1.5)))), ((V)((NumTruthy((i_692 % 2D)) ? 3D : (-3D)))), ((V)((NumTruthy((i_692 % 2D)) ? 0D : 2D))), ((V)((NumTruthy((i_692 % 2D)) ? 2D : 0D)))), ((V)("o"))), "to", ref _mc694[505], ((V)((B_690 / 2D))), Lit(ref _sh[461], _ln[461], ((V)(0.1)), ((V)(0D)), ((V)(0D))), ((V)("io")));
i_692++;
}
}
InvokeC(t_689, "to", ref _mc694[506], ((V)(200D)), Lit(ref _sh[463], _ln[463], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
a_691 = Call(spinR_48, V.Undef, t_689, ((V)(1600D)), ((V)(720D)), Lit(ref _sh[464], _ln[464], ((V)(90D)), ((V)(90D)), ((V)(2D))));
Invoke(InvokeC(t_689, "at", ref _mc694[507], a_691), "osc", ((V)(1600D)), ((V)(4D)), Lit(ref _sh[465], _ln[465], ((V)(1D))), Lit(ref _sh[466], _ln[466], ((V)(0.2))), ((V)("io")));
InvokeC(InvokeC(t_689, "at", ref _mc694[508], Add(a_691, ((V)(1601D)))), "to", ref _mc694[509], ((V)(300D)), Lit(ref _sh[467], _ln[467], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_695 = 0;
i_695 = 0D;
while (true) {
if (!((i_695 < 3D))) break;
Call(hopC_45, V.Undef, t_689, ((V)(6D)), Lit(ref _sh[470], _ln[470], ((i_695 < 2D) ? V.True : V.False), Lit(ref _sh[468], _ln[468], ((V)(0.8))), Lit(ref _sh[469], _ln[469], ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("rice")), ((V)("head")), ((V)(2D))))));
i_695++;
}
}
InvokeC(t_689, "to", ref _mc694[510], ((V)(300D)), Lit(ref _sh[471], _ln[471], ((V)(0.7))), ((V)("io")));
a_691 = Call(spinR_48, V.Undef, t_689, ((V)(2000D)), ((V)(360D)), NewObj(0).V);
InvokeC(t_689, "to", ref _mc694[511], ((V)(200D)), Lit(ref _sh[472], _ln[472], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_689, "to", ref _mc694[512], ((V)(400D)), Lit(ref _sh[474], _ln[474], ((V)((-0.2))), ((V)(0.6)), ((V)(40D)), ((V)(40D))), ((V)("io"))), "wait", ref _mc694[513], ((V)(300D))), "to", ref _mc694[514], ((V)(300D)), Lit(ref _sh[473], _ln[473], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc694[515], ((V)(200D)));
return InvokeC(InvokeC(t_689, "rest", ref _mc694[516], ((V)(300D))), "loop", ref _mc694[517], Lit(ref _sh[475], _ln[475], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Sushi Spin")), ((V)("Sways with his salmon and veggies wiggling, spins like a top twice, three hops that toss rice, a slow calm turn and a bow."))), Arr(Call(Fn((V _arrowThis703, int _argc697, V _a699, V _a700, V _a701, V _a702, V[] _rest698) => {
MC[] _mc709 = _mc;
V t_704 = default;
double B_705 = 0;
V a_706 = default;
t_704 = Call(TL_30, V.Undef, Lit(ref _sh[476], _ln[476], ((V)(0.9)), ((V)(1D))));
B_705 = 480D;
{
double i_707 = 0;
i_707 = 0D;
while (true) {
if (!((i_707 < 4D))) break;
InvokeC(InvokeC(t_704, "to", ref _mc709[518], ((V)((B_705 / 2D))), Lit(ref _sh[478], _ln[478], ((V)(0.8)), ((V)((NumTruthy((i_707 % 2D)) ? 1D : (-1D)))), ((V)((NumTruthy((i_707 % 2D)) ? 3D : (-3D)))), ((V)((-0.2))), ((V)(0.6))), ((V)("o"))), "to", ref _mc709[519], ((V)((B_705 / 2D))), Lit(ref _sh[477], _ln[477], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io")));
i_707++;
}
}
InvokeC(t_704, "to", ref _mc709[520], ((V)(200D)), Lit(ref _sh[479], _ln[479], ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_710 = 0;
i_710 = 0D;
while (true) {
if (!((i_710 < 3D))) break;
InvokeC(InvokeC(t_704, "to", ref _mc709[521], ((V)(150D)), Lit(ref _sh[481], _ln[481], ((V)((-0.8))), ((V)(120D))), ((V)("o"))), "to", ref _mc709[522], ((V)((B_705 - 150D))), Lit(ref _sh[480], _ln[480], ((V)(0.6)), ((V)(30D))), ((V)("io")));
i_710++;
}
}
InvokeC(t_704, "to", ref _mc709[523], ((V)(200D)), Lit(ref _sh[482], _ln[482], ((V)(0D)), ((V)(0D))), ((V)("io")));
a_706 = Call(spinR_48, V.Undef, t_704, ((V)(1300D)), ((V)(360D)), Lit(ref _sh[483], _ln[483], ((V)(60D)), ((V)(60D))));
InvokeC(t_704, "at", ref _mc709[524], a_706);
InvokeC(Arr(((V)(0D)), ((V)(400D)), ((V)(800D))), "forEach", ref _mc709[527], Fn((V _arrowThis719, int _argc712, V d_718, V _a715, V _a716, V _a717, V[] _rest713) => {
MC[] _mc720 = _mc;
return InvokeC(InvokeC(t_704, "at", ref _mc720[525], Add(a_706, d_718)), "e", ref _mc720[526], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(2D)));
}, 1, "", true));
InvokeC(InvokeC(t_704, "at", ref _mc709[528], Add(a_706, ((V)(1301D)))), "to", ref _mc709[529], ((V)(200D)), Lit(ref _sh[484], _ln[484], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_704, "to", ref _mc709[530], ((V)(400D)), Lit(ref _sh[486], _ln[486], ((V)(1.2)), ((V)((-0.3))), ((V)(0.2)), ((V)(0.5)), ((V)(0.6))), ((V)("io"))), "wait", ref _mc709[531], ((V)(300D))), "to", ref _mc709[532], ((V)(300D)), Lit(ref _sh[485], _ln[485], ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)(1D)), ((V)(0D))), ((V)("o"))), "e", ref _mc709[533], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(4D))), "wait", ref _mc709[534], ((V)(300D)));
return InvokeC(InvokeC(t_704, "rest", ref _mc709[535], ((V)(300D))), "loop", ref _mc709[536], Lit(ref _sh[487], _ln[487], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Noodle Slurp")), ((V)("A slurpy shimmy, lifts noodles with his chopsticks on the beat, a steamy spin and one big slurp."))), Arr(Call(Fn((V _arrowThis727, int _argc721, V _a723, V _a724, V _a725, V _a726, V[] _rest722) => {
MC[] _mc731 = _mc;
IC[] _ic732 = _ic;
V t_728 = default;
double B_729 = 0;
V a_730 = default;
t_728 = Call(TL_30, V.Undef, Lit(ref _sh[488], _ln[488], ((V)(0.9)), ((V)(1D))));
B_729 = 560D;
InvokeC(t_728, "to", ref _mc731[537], ((V)(800D)), Lit(ref _sh[489], _ln[489], ((V)(6D)), ((V)(50D)), ((V)(50D))), ((V)("io")));
a_730 = GetC(t_728, "t", ref _ic732[27]);
Invoke(t_728, "osc", ((V)(2200D)), ((V)(2D)), Lit(ref _sh[490], _ln[490], ((V)(8D))), Lit(ref _sh[491], _ln[491], ((V)(5D))), ((V)("s")));
InvokeC(InvokeC(InvokeC(t_728, "at", ref _mc731[538], a_730), "to", ref _mc731[539], ((V)(2200D)), Lit(ref _sh[493], _ln[493], ((V)(1D))), ((V)("io"))), "to", ref _mc731[540], ((V)(1D)), Lit(ref _sh[492], _ln[492], ((V)(0D))), ((V)("l")));
InvokeC(t_728, "to", ref _mc731[541], ((V)(600D)), Lit(ref _sh[494], _ln[494], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_733 = 0;
i_733 = 0D;
while (true) {
if (!((i_733 < 4D))) break;
InvokeC(InvokeC(InvokeC(t_728, "to", ref _mc731[542], ((V)(150D)), Lit(ref _sh[496], _ln[496], ((V)(1D)), ((V)((-0.05)))), ((V)("o"))), "e", ref _mc731[543], ((V)("emit")), ((V)("floss")), ((V)("head")), ((V)(1D))), "to", ref _mc731[544], ((V)((B_729 - 150D))), Lit(ref _sh[495], _ln[495], ((V)(0.1)), ((V)(0D))), ((V)("io")));
i_733++;
}
}
InvokeC(t_728, "to", ref _mc731[545], ((V)(200D)), Lit(ref _sh[497], _ln[497], ((V)(0D))), ((V)("io")));
a_730 = Call(spinR_48, V.Undef, t_728, ((V)(1500D)), ((V)(360D)), Lit(ref _sh[498], _ln[498], ((V)(120D)), ((V)(120D)), ((V)(3D))));
InvokeC(InvokeC(InvokeC(t_728, "at", ref _mc731[546], a_730), "to", ref _mc731[547], ((V)(1500D)), Lit(ref _sh[500], _ln[500], ((V)(1D))), ((V)("io"))), "to", ref _mc731[548], ((V)(1D)), Lit(ref _sh[499], _ln[499], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(t_728, "at", ref _mc731[549], Add(a_730, ((V)(1501D)))), "to", ref _mc731[550], ((V)(400D)), Lit(ref _sh[501], _ln[501], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_728, "to", ref _mc731[551], ((V)(300D)), Lit(ref _sh[503], _ln[503], ((V)(1.4)), ((V)(150D)), ((V)(150D))), ((V)("o"))), "e", ref _mc731[552], ((V)("emit")), ((V)("floss")), ((V)("head")), ((V)(4D))), "e", ref _mc731[553], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "wait", ref _mc731[554], ((V)(300D))), "to", ref _mc731[555], ((V)(700D)), Lit(ref _sh[502], _ln[502], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc731[556], ((V)(200D)));
return InvokeC(InvokeC(t_728, "rest", ref _mc731[557], ((V)(300D))), "loop", ref _mc731[558], Lit(ref _sh[504], _ln[504], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Candy Cloud Float")), ((V)("Floats up and down with her floss swirling round her, poofs on the beat, a twirling spin and a big sparkly poof."))));
InvokeC(KEYS_9, "forEach", ref _mc63[559], Fn((V _arrowThis742, int _argc735, V k_741, V _a738, V _a739, V _a740, V[] _rest736) => {
IC[] _ic743 = _ic;
SetC(GetK(MOVES_50, k_741), "dance", GetK(DANCES_51, k_741), ref _ic743[28]);
SetC(GetK(MOVES_50, k_741), "look", Call(natF_42, V.Undef, ((V)(1D))), ref _ic743[29]);
return default;
}, 1, "", true));
Call(install_41, V.Undef, MOVES_50, CARDS_49);
return default;
}, 0, "boot", false)), V.Undef);
Call(Named(boot_783 => Fn((V _self744, int _argc745, V _a747, V _a748, V _a749, V _a750, V[] _rest746) => {
IC[] _ic782 = _ic;
V R_751 = default;
V S_752 = default;
V hand_753 = default;
V both_754 = default;
V o_755 = default;
V NOHANDS_756 = default;
V jump_757 = default;
V shake_758 = default;
V swing_759 = default;
V jelly_760 = default;
V see_761 = default;
V unsee_762 = default;
V giggle_763 = default;
V sniff_764 = default;
V lick_765 = default;
V para_766 = default;
V leanIn_767 = default;
V happy_768 = default;
V build_769 = default;
V armUp_770 = default;
V eyeRub_771 = default;
V wobble_772 = default;
V lookBack_773 = default;
V hop_774 = default;
V tickle_775 = default;
V tasteHeart_776 = default;
V fizz_777 = default;
V nose_778 = default;
V BODY_779 = default;
V RE_780 = default;
V TXT_781 = default;
if (_self744.IsNullish) _self744 = GlobalV;
R_751 = GetC(GV("window", ref _ic782[30]), "RiveRig", ref _ic782[31]);
if ((((!(Truthy(R_751)) || !(Truthy(GetC(R_751, "POKELIB", ref _ic782[32])))) || !(Truthy(GetC(R_751, "snack2V", ref _ic782[33])))) || !(Truthy(GetC(GetC(R_751, "STATES", ref _ic782[34]), "poke_head", ref _ic782[35]))))) {
Call(GV("setTimeout", ref _ic782[36]), V.Undef, boot_783.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_751, "snack2PokeV", ref _ic782[37]))) {
return default;
}
SetC(R_751, "snack2PokeV", ((V)(1D)), ref _ic782[38]);
{ V _t784 = GetC(R_751, "PETLIB", ref _ic782[39]);
if (_t784.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t784));
{ V _t785 = Get(_t784, "S");
S_752 = _t785; }
{ V _t786 = Get(_t784, "hand");
hand_753 = _t786; }
{ V _t787 = Get(_t784, "both");
both_754 = _t787; }
{ V _t788 = Get(_t784, "o");
o_755 = _t788; }
{ V _t789 = Get(_t784, "NOHANDS");
NOHANDS_756 = _t789; }
{ V _t790 = Get(_t784, "jump");
jump_757 = _t790; }
{ V _t791 = Get(_t784, "shake");
shake_758 = _t791; }
{ V _t792 = Get(_t784, "swing");
swing_759 = _t792; }
{ V _t793 = Get(_t784, "jelly");
jelly_760 = _t793; } }
{ V _t794 = GetC(R_751, "POKELIB", ref _ic782[40]);
if (_t794.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t794));
{ V _t795 = Get(_t794, "see");
see_761 = _t795; }
{ V _t796 = Get(_t794, "unsee");
unsee_762 = _t796; }
{ V _t797 = Get(_t794, "giggle");
giggle_763 = _t797; }
{ V _t798 = Get(_t794, "sniff");
sniff_764 = _t798; }
{ V _t799 = Get(_t794, "lick");
lick_765 = _t799; }
{ V _t800 = Get(_t794, "para");
para_766 = _t800; }
{ V _t801 = Get(_t794, "leanIn");
leanIn_767 = _t801; }
{ V _t802 = Get(_t794, "happy");
happy_768 = _t802; }
{ V _t803 = Get(_t794, "build");
build_769 = _t803; } }
armUp_770 = Fn((V _arrowThis815, int _argc804, V t_810, V s_811, V n_812, V a_813, V[] _rest805) => {
MC[] _mc820 = _mc;
IC[] _ic818 = _ic;
V k_816 = default;
V x_814 = default;
x_814 = (_argc804 > 4 ? _rest805[0] : V.Undef);
k_816 = Call(S_752, V.Undef, s_811);
a_813 = (a_813 is var _t817 && Truthy(_t817) ? _t817 : ((V)(150D)));
InvokeC(t_810, "to", ref _mc820[560], ((V)(300D)), Call(o_755, V.Undef, NewObj(1).PutK(GetC(k_816, "arm", ref _ic818[41]), a_813).V, (x_814 is var _t819 && Truthy(_t819) ? _t819 : NewObj(0).V)), ((V)("io")));
{
double i_821 = 0;
i_821 = 0D;
while (true) {
if (!(Lt(((V)(i_821)), (n_812 is var _t823 && Truthy(_t823) ? _t823 : ((V)(2D)))))) break;
InvokeC(InvokeC(t_810, "to", ref _mc820[561], ((V)(170D)), NewObj(1).PutK(GetC(k_816, "arm", ref _ic818[43]), ((V)((ToNum(a_813) - 16D)))).V, ((V)("io"))), "to", ref _mc820[562], ((V)(170D)), NewObj(1).PutK(GetC(k_816, "arm", ref _ic818[42]), a_813).V, ((V)("io")));
i_821++;
}
}
return InvokeC(t_810, "to", ref _mc820[563], ((V)(300D)), NewObj(3).PutK(GetC(k_816, "arm", ref _ic818[44]), ((V)(0D))).Put("winkL", ((V)(0D))).Put("winkR", ((V)(0D))).V, ((V)("io")));
return default;
}, 5, "", true);
eyeRub_771 = Fn((V _arrowThis832, int _argc824, V t_830, V s_831, V _a828, V _a829, V[] _rest825) => {
MC[] _mc836 = _mc;
IC[] _ic835 = _ic;
V k_833 = default;
V h_834 = default;
k_833 = Call(S_752, V.Undef, s_831);
h_834 = Call(hand_753, V.Undef, s_831, ((V)(12D)), ((V)((-20D))));
InvokeC(InvokeC(t_830, "e", ref _mc836[564], ((V)("blink2"))), "to", ref _mc836[565], ((V)(300D)), Call(o_755, V.Undef, h_834, NewObj(2).PutK(GetC(k_833, "arm", ref _ic835[45]), ((V)(20D))).PutK(GetC(k_833, "wink", ref _ic835[46]), ((V)(1D))).V), ((V)("io")));
{
double i_837 = 0;
i_837 = 0D;
while (true) {
if (!((i_837 < 2D))) break;
InvokeC(InvokeC(t_830, "to", ref _mc836[566], ((V)(170D)), NewObj(2).PutK(GetC(k_833, "hx", ref _ic835[52]), Add(GetK(h_834, GetC(k_833, "hx", ref _ic835[51])), ((V)((LtN(s_831, 0D) ? 3D : (-3D)))))).PutK(GetC(k_833, "hy", ref _ic835[54]), ((V)((ToNum(GetK(h_834, GetC(k_833, "hy", ref _ic835[53]))) - 1.5)))).V, ((V)("io"))), "to", ref _mc836[567], ((V)(170D)), NewObj(2).PutK(GetC(k_833, "hx", ref _ic835[48]), GetK(h_834, GetC(k_833, "hx", ref _ic835[47]))).PutK(GetC(k_833, "hy", ref _ic835[50]), GetK(h_834, GetC(k_833, "hy", ref _ic835[49]))).V, ((V)("io")));
i_837++;
}
}
return InvokeC(InvokeC(t_830, "to", ref _mc836[568], ((V)(300D)), NewObj(4).PutK(GetC(k_833, "hx", ref _ic835[55]), ((V)(0D))).PutK(GetC(k_833, "hy", ref _ic835[56]), ((V)(0D))).PutK(GetC(k_833, "arm", ref _ic835[57]), ((V)(0D))).PutK(GetC(k_833, "wink", ref _ic835[58]), ((V)(0D))).V, ((V)("io"))), "e", ref _mc836[569], ((V)("blink")));
return default;
}, 2, "", true);
wobble_772 = Fn((V _arrowThis848, int _argc839, V t_845, V a_846, V ch_847, V _a844, V[] _rest840) => {
return Call(jelly_760, V.Undef, t_845, (a_846 is var _t849 && Truthy(_t849) ? _t849 : ((V)(0.12))), ((V)(3D)), ((V)(300D)), ch_847);
}, 3, "", true);
lookBack_773 = Fn((V _arrowThis858, int _argc850, V t_856, V hold_857, V _a854, V _a855, V[] _rest851) => {
Call(see_761, V.Undef, t_856, ((V)("tail")), ((V)(1D)), (hold_857 is var _t859 && Truthy(_t859) ? _t859 : ((V)(350D))));
return Call(unsee_762, V.Undef, t_856, ((V)(380D)));
return default;
}, 2, "", true);
hop_774 = Fn((V _arrowThis870, int _argc860, V t_866, V h_867, V ev_868, V x_869, V[] _rest861) => {
return Call(jump_757, V.Undef, t_866, Call(o_755, V.Undef, Lit(ref _sh[506], _ln[506], (h_867 is var _t871 && Truthy(_t871) ? _t871 : ((V)(6D))), ((V)(140D)), ((V)(190D)), ((V)(0.14)), ((V)(40D)), ev_868), (x_869 is var _t872 && Truthy(_t872) ? _t872 : NewObj(0).V)));
}, 4, "", true);
tickle_775 = Fn((V _arrowThis881, int _argc873, V t_879, V extra_880, V _a877, V _a878, V[] _rest874) => {
MC[] _mc883 = _mc;
IC[] _ic884 = _ic;
V a_882 = default;
InvokeC(t_879, "to", ref _mc883[570], ((V)(220D)), Call(o_755, V.Undef, Call(both_754, V.Undef, ((V)(8D)), ((V)((-4D)))), Lit(ref _sh[507], _ln[507], ((V)(1D)), ((V)(1D)))), ((V)("io")));
a_882 = GetC(t_879, "t", ref _ic884[59]);
Call(giggle_763, V.Undef, t_879, ((V)(3D)), ((V)(0.9)));
if (Truthy(extra_880)) {
Call(para_766, V.Undef, t_879, a_882, extra_880);
}
return InvokeC(t_879, "to", ref _mc883[571], ((V)(260D)), NOHANDS_756, ((V)("io")));
return default;
}, 2, "", true);
tasteHeart_776 = Fn((V _arrowThis892, int _argc885, V t_891, V _a888, V _a889, V _a890, V[] _rest886) => {
MC[] _mc893 = _mc;
Call(lick_765, V.Undef, t_891, ((V)(2D)));
return InvokeC(InvokeC(InvokeC(InvokeC(t_891, "to", ref _mc893[572], ((V)(220D)), Lit(ref _sh[509], _ln[509], ((V)(1D)), ((V)(1D))), ((V)("io"))), "e", ref _mc893[573], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc893[574], ((V)(320D))), "to", ref _mc893[575], ((V)(220D)), Lit(ref _sh[508], _ln[508], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true);
fizz_777 = Fn((V _arrowThis904, int _argc894, V t_900, V ch_901, V a_902, V n_903, V[] _rest895) => {
return Invoke(t_900, "osc", ((V)((ToNum(n_903) * 160D))), n_903, NewObj(1).PutK(ch_901, a_902).V, NewObj(1).PutK(ch_901, ((V)(0D))).V, ((V)("io")));
}, 4, "", true);
nose_778 = Fn((V _arrowThis913, int _argc905, V t_911, V k_912, V _a909, V _a910, V[] _rest906) => {
MC[] _mc914 = _mc;
InvokeC(t_911, "to", ref _mc914[576], ((V)(150D)), Lit(ref _sh[510], _ln[510], ((V)(0D)), ((V)(0.2))), ((V)("io")));
if (Truthy(k_912)) {
Call(k_912, V.Undef, t_911);
}
return InvokeC(t_911, "to", ref _mc914[577], ((V)(200D)), Lit(ref _sh[511], _ln[511], ((V)(0D))), ((V)("io")));
return default;
}, 2, "", true);
BODY_779 = Lit(ref _sh[534], _ln[534], Lit(ref _sh[513], _ln[513], ((V)(0.6)), Lit(ref _sh[512], _ln[512], Fn((V _arrowThis922, int _argc915, V s_921, V _a918, V _a919, V _a920, V[] _rest916) => {
return ((V)((GtN(s_921, 0D) ? "Sausage end (right)" : "Sausage end (left)")));
}, 1, "ear", true), ((V)("Sausage")), ((V)("Mouth")), ((V)("Bun")), ((V)("Back of the bun")))), Lit(ref _sh[515], _ln[515], ((V)(0.6)), ((V)(1D)), Lit(ref _sh[514], _ln[514], ((V)("popcorn")), ((V)("Popcorn")), ((V)("Mouth")), ((V)("Stripes")), ((V)("bucket bottom")), ((V)("Back of the bucket")))), Lit(ref _sh[517], _ln[517], ((V)(0.6)), Lit(ref _sh[516], _ln[516], ((V)("crust corner")), ((V)("Crust")), ((V)("Mouth")), ((V)("Pepperoni")), ((V)("tip")), ((V)("Underside")))), Lit(ref _sh[519], _ln[519], ((V)(0.6)), Lit(ref _sh[518], _ln[518], ((V)("rice corner")), ((V)("Salmon")), ((V)("Mouth")), ((V)("Seaweed jacket")), ((V)("Back")))), Lit(ref _sh[521], _ln[521], ((V)(0.6)), Lit(ref _sh[520], _ln[520], ((V)("shell")), ((V)("Shell cap")), ((V)("Mouth")), ((V)("Tummy")), ((V)("Round bottom")), ((V)("Back")))), Lit(ref _sh[523], _ln[523], ((V)(0.6)), Lit(ref _sh[522], _ln[522], ((V)("lettuce")), ((V)("Fillings")), ((V)("Mouth")), ((V)("Shell")), ((V)("Back of the shell")))), Lit(ref _sh[525], _ln[525], ((V)(0.6)), Lit(ref _sh[524], _ln[524], ((V)("chocolate")), ((V)("Chocolate top")), ((V)("Mouth")), ((V)("Ridges")), ((V)("Back")))), Lit(ref _sh[527], _ln[527], ((V)(0.6)), Lit(ref _sh[526], _ln[526], ((V)("pleats")), ((V)("Top knot")), ((V)("Mouth")), ((V)("Dough belly")), ((V)("Back")))), Lit(ref _sh[529], _ln[529], ((V)(0.6)), Lit(ref _sh[528], _ln[528], ((V)("rice rim")), ((V)("Filling")), ((V)("Mouth")), ((V)("Rice belly")), ((V)("rice")), ((V)("Back")))), Lit(ref _sh[531], _ln[531], ((V)(0.6)), ((V)(1D)), Lit(ref _sh[530], _ln[530], Fn((V _arrowThis930, int _argc923, V s_929, V _a926, V _a927, V _a928, V[] _rest924) => {
return ((V)((GtN(s_929, 0D) ? "Chopsticks" : "Noodles")));
}, 1, "ear", true), ((V)("Toppings")), ((V)("Mouth")), ((V)("Red band")), ((V)("bowl bottom")), ((V)("Bowl (back)")))), Lit(ref _sh[533], _ln[533], ((V)(0.6)), Lit(ref _sh[532], _ln[532], ((V)("floss")), ((V)("Floss top")), ((V)("Mouth")), ((V)("Floss")), ((V)("stick")), ((V)("Back")))));
RE_780 = Lit(ref _sh[705], _ln[705], Lit(ref _sh[551], _ln[551], Fn((V _arrowThis939, int _argc931, V t_937, V s_938, V _a935, V _a936, V[] _rest932) => {
MC[] _mc940 = _mc;
InvokeC(InvokeC(InvokeC(t_937, "to", ref _mc940[578], ((V)(140D)), Lit(ref _sh[536], _ln[536], ((V)((-0.6))), ((V)(0.08))), ((V)("o"))), "e", ref _mc940[579], ((V)("emit")), ((V)("mustard")), ((V)("head")), ((V)(3D))), "to", ref _mc940[580], ((V)(260D)), Lit(ref _sh[535], _ln[535], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_763, V.Undef, t_937, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis949, int _argc941, V t_947, V s_948, V _a945, V _a946, V[] _rest942) => {
MC[] _mc950 = _mc;
IC[] _ic951 = _ic;
InvokeC(t_947, "to", ref _mc950[581], ((V)(220D)), Lit(ref _sh[537], _ln[537], ((V)(((-ToNum(s_948)) * 0.8))), ((V)(0.5))), ((V)("o")));
Call(see_761, V.Undef, t_947, ((V)("ear")), s_948, ((V)(150D)));
InvokeC(InvokeC(t_947, "to", ref _mc950[582], ((V)(320D)), Call(o_755, V.Undef, Call(hand_753, V.Undef, s_948, ((V)(6D)), ((V)((-6D)))), NewObj(2).PutK(GetC(Call(S_752, V.Undef, s_948), "arm", ref _ic951[61]), ((V)(60D))).Put("slip", ((V)(0D))).V), ((V)("io"))), "to", ref _mc950[583], ((V)(260D)), Call(o_755, V.Undef, NOHANDS_756, NewObj(2).PutK(GetC(Call(S_752, V.Undef, s_948), "arm", ref _ic951[60]), ((V)(0D))).Put("wide", ((V)(0D))).V), ((V)("io")));
Call(unsee_762, V.Undef, t_947);
return default;
}, 2, "ear", true), Fn((V _arrowThis960, int _argc952, V t_958, V s_959, V _a956, V _a957, V[] _rest953) => {
return Call(nose_778, V.Undef, t_958, Fn((V _arrowThis968, int _argc961, V u_967, V _a964, V _a965, V _a966, V[] _rest962) => {
Call(sniff_764, V.Undef, u_967, ((V)(2D)));
Call(tasteHeart_776, V.Undef, u_967);
return default;
}, 1, "", true));
}, 2, "nose", true), Fn((V _arrowThis977, int _argc969, V t_975, V s_976, V _a973, V _a974, V[] _rest970) => {
Call(eyeRub_771, V.Undef, t_975, s_976);
return default;
}, 2, "eye", true), Fn((V _arrowThis986, int _argc978, V t_984, V s_985, V _a982, V _a983, V[] _rest979) => {
MC[] _mc987 = _mc;
Call(leanIn_767, V.Undef, t_984, s_985, Lit(ref _sh[538], _ln[538], ((V)((-0.3)))));
InvokeC(t_984, "to", ref _mc987[584], ((V)(200D)), Lit(ref _sh[539], _ln[539], ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis996, int _argc988, V t_994, V s_995, V _a992, V _a993, V[] _rest989) => {
Call(tickle_775, V.Undef, t_994, Fn((V _arrowThis1004, int _argc997, V u_1003, V _a1000, V _a1001, V _a1002, V[] _rest998) => {
MC[] _mc1005 = _mc;
return InvokeC(Invoke(u_1003, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[541], _ln[541], ((V)(0.5))), Lit(ref _sh[542], _ln[542], ((V)((-0.5)))), ((V)("io"))), "to", ref _mc1005[585], ((V)(150D)), Lit(ref _sh[540], _ln[540], ((V)(0D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis1014, int _argc1006, V t_1012, V s_1013, V _a1010, V _a1011, V[] _rest1007) => {
MC[] _mc1015 = _mc;
InvokeC(InvokeC(InvokeC(t_1012, "to", ref _mc1015[586], ((V)(200D)), Lit(ref _sh[545], _ln[545], ((V)(((-ToNum(s_1013)) * 1D))), ((V)(((-ToNum(s_1013)) * 4D)))), ((V)("o"))), "to", ref _mc1015[587], ((V)(400D)), Lit(ref _sh[544], _ln[544], ((V)(((-ToNum(s_1013)) * 0.3))), ((V)(0D))), ((V)("io"))), "to", ref _mc1015[588], ((V)(300D)), Lit(ref _sh[543], _ln[543], ((V)(0D))), ((V)("io")));
Call(see_761, V.Undef, t_1012, ((V)("side")), s_1013, ((V)(200D)));
Call(unsee_762, V.Undef, t_1012, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis1024, int _argc1016, V t_1022, V s_1023, V _a1020, V _a1021, V[] _rest1017) => {
Call(hop_774, V.Undef, t_1022, ((V)(6D)), Arr(Arr(((V)("emit")), ((V)("mustard")), ((V)("head")), ((V)(2D)))), Lit(ref _sh[548], _ln[548], Lit(ref _sh[546], _ln[546], ((V)(0.4))), Lit(ref _sh[547], _ln[547], ((V)(0D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis1033, int _argc1025, V t_1031, V s_1032, V _a1029, V _a1030, V[] _rest1026) => {
MC[] _mc1034 = _mc;
InvokeC(InvokeC(t_1031, "to", ref _mc1034[589], ((V)(160D)), Lit(ref _sh[550], _ln[550], ((V)(0.6))), ((V)("o"))), "to", ref _mc1034[590], ((V)(260D)), Lit(ref _sh[549], _ln[549], ((V)(0D))), ((V)("io")));
Call(lookBack_773, V.Undef, t_1031);
return default;
}, 2, "tail", true)), Lit(ref _sh[570], _ln[570], Fn((V _arrowThis1043, int _argc1035, V t_1041, V s_1042, V _a1039, V _a1040, V[] _rest1036) => {
MC[] _mc1044 = _mc;
InvokeC(InvokeC(InvokeC(t_1041, "to", ref _mc1044[591], ((V)(100D)), Lit(ref _sh[553], _ln[553], ((V)(1D)), ((V)(0.06))), ((V)("o"))), "e", ref _mc1044[592], ((V)("emit")), ((V)("popk")), ((V)("head")), ((V)(3D))), "to", ref _mc1044[593], ((V)(380D)), Lit(ref _sh[552], _ln[552], ((V)(0D)), ((V)(0D))), ((V)("i")));
Call(giggle_763, V.Undef, t_1041, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis1053, int _argc1045, V t_1051, V s_1052, V _a1049, V _a1050, V[] _rest1046) => {
MC[] _mc1054 = _mc;
Call(see_761, V.Undef, t_1051, ((V)("ear")), s_1052, ((V)(100D)));
InvokeC(InvokeC(t_1051, "to", ref _mc1054[594], ((V)(100D)), Lit(ref _sh[555], _ln[555], ((V)(0.7))), ((V)("o"))), "to", ref _mc1054[595], ((V)(300D)), Lit(ref _sh[554], _ln[554], ((V)(0D))), ((V)("i")));
Call(fizz_777, V.Undef, t_1051, ((V)("cfz")), ((V)(0.8)), ((V)(3D)));
Call(unsee_762, V.Undef, t_1051);
return default;
}, 2, "ear", true), Fn((V _arrowThis1063, int _argc1055, V t_1061, V s_1062, V _a1059, V _a1060, V[] _rest1056) => {
return Call(nose_778, V.Undef, t_1061, Fn((V _arrowThis1071, int _argc1064, V u_1070, V _a1067, V _a1068, V _a1069, V[] _rest1065) => {
MC[] _mc1072 = _mc;
Call(sniff_764, V.Undef, u_1070, ((V)(3D)));
InvokeC(InvokeC(InvokeC(u_1070, "to", ref _mc1072[596], ((V)(200D)), Lit(ref _sh[557], _ln[557], ((V)(1D)), ((V)(1D)), ((V)(0.7))), ((V)("io"))), "wait", ref _mc1072[597], ((V)(400D))), "to", ref _mc1072[598], ((V)(200D)), Lit(ref _sh[556], _ln[556], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true));
}, 2, "nose", true), Fn((V _arrowThis1081, int _argc1073, V t_1079, V s_1080, V _a1077, V _a1078, V[] _rest1074) => {
Call(eyeRub_771, V.Undef, t_1079, s_1080);
return default;
}, 2, "eye", true), Fn((V _arrowThis1090, int _argc1082, V t_1088, V s_1089, V _a1086, V _a1087, V[] _rest1083) => {
MC[] _mc1091 = _mc;
Call(leanIn_767, V.Undef, t_1088, s_1089, Lit(ref _sh[558], _ln[558], ((V)(0.5))));
InvokeC(t_1088, "to", ref _mc1091[599], ((V)(200D)), Lit(ref _sh[559], _ln[559], ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1100, int _argc1092, V t_1098, V s_1099, V _a1096, V _a1097, V[] _rest1093) => {
Call(tickle_775, V.Undef, t_1098, Fn((V _arrowThis1108, int _argc1101, V u_1107, V _a1104, V _a1105, V _a1106, V[] _rest1102) => {
MC[] _mc1111 = _mc;
{
double i_1109 = 0;
i_1109 = 0D;
while (true) {
if (!((i_1109 < 3D))) break;
InvokeC(InvokeC(u_1107, "to", ref _mc1111[600], ((V)(120D)), Lit(ref _sh[561], _ln[561], ((V)(0.8))), ((V)("o"))), "to", ref _mc1111[601], ((V)(200D)), Lit(ref _sh[560], _ln[560], ((V)(0D))), ((V)("i")));
i_1109++;
}
}
return default;
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis1120, int _argc1112, V t_1118, V s_1119, V _a1116, V _a1117, V[] _rest1113) => {
MC[] _mc1122 = _mc;
double d_1121 = 0;
d_1121 = (-ToNum(s_1119));
InvokeC(InvokeC(InvokeC(t_1118, "to", ref _mc1122[602], ((V)(260D)), Lit(ref _sh[564], _ln[564], ((V)((d_1121 * 8D))), ((V)((d_1121 * 2D))), ((V)(0.5))), ((V)("o"))), "to", ref _mc1122[603], ((V)(320D)), Lit(ref _sh[563], _ln[563], ((V)(((-d_1121) * 3D))), ((V)(0D))), ((V)("io"))), "to", ref _mc1122[604], ((V)(260D)), Lit(ref _sh[562], _ln[562], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(see_761, V.Undef, t_1118, ((V)("side")), s_1119, ((V)(200D)));
Call(unsee_762, V.Undef, t_1118, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis1131, int _argc1123, V t_1129, V s_1130, V _a1127, V _a1128, V[] _rest1124) => {
Call(hop_774, V.Undef, t_1129, ((V)(7D)), Arr(Arr(((V)("emit")), ((V)("popk")), ((V)("head")), ((V)(3D)))), Lit(ref _sh[567], _ln[567], Lit(ref _sh[565], _ln[565], ((V)(1D))), Lit(ref _sh[566], _ln[566], ((V)(0D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis1140, int _argc1132, V t_1138, V s_1139, V _a1136, V _a1137, V[] _rest1133) => {
MC[] _mc1141 = _mc;
InvokeC(InvokeC(t_1138, "to", ref _mc1141[605], ((V)(100D)), Lit(ref _sh[569], _ln[569], ((V)(0.6))), ((V)("o"))), "to", ref _mc1141[606], ((V)(300D)), Lit(ref _sh[568], _ln[568], ((V)(0D))), ((V)("i")));
Call(lookBack_773, V.Undef, t_1138);
return default;
}, 2, "tail", true)), Lit(ref _sh[583], _ln[583], Fn((V _arrowThis1150, int _argc1142, V t_1148, V s_1149, V _a1146, V _a1147, V[] _rest1143) => {
MC[] _mc1151 = _mc;
InvokeC(InvokeC(InvokeC(t_1148, "to", ref _mc1151[607], ((V)(200D)), Lit(ref _sh[572], _ln[572], ((V)(0.8)), ((V)(1.5))), ((V)("o"))), "to", ref _mc1151[608], ((V)(260D)), Lit(ref _sh[571], _ln[571], ((V)(0D)), ((V)(0D))), ((V)("i"))), "e", ref _mc1151[609], ((V)("emit")), ((V)("cheese")), ((V)("head")), ((V)(2D)));
Call(giggle_763, V.Undef, t_1148, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis1160, int _argc1152, V t_1158, V s_1159, V _a1156, V _a1157, V[] _rest1153) => {
Call(see_761, V.Undef, t_1158, ((V)("ear")), s_1159, ((V)(100D)));
Invoke(t_1158, "osc", ((V)(520D)), ((V)(2D)), Lit(ref _sh[573], _ln[573], ((V)((ToNum(s_1159) * 5D))), ((V)((ToNum(s_1159) * 2D)))), Lit(ref _sh[574], _ln[574], s_1159, ((V)(0D))), ((V)("io")));
Call(unsee_762, V.Undef, t_1158);
return default;
}, 2, "ear", true), Fn((V _arrowThis1169, int _argc1161, V t_1167, V s_1168, V _a1165, V _a1166, V[] _rest1162) => {
return Call(nose_778, V.Undef, t_1167, Fn((V _arrowThis1177, int _argc1170, V u_1176, V _a1173, V _a1174, V _a1175, V[] _rest1171) => {
Call(sniff_764, V.Undef, u_1176, ((V)(2D)));
Call(tasteHeart_776, V.Undef, u_1176);
return default;
}, 1, "", true));
}, 2, "nose", true), Fn((V _arrowThis1186, int _argc1178, V t_1184, V s_1185, V _a1182, V _a1183, V[] _rest1179) => {
Call(eyeRub_771, V.Undef, t_1184, s_1185);
return default;
}, 2, "eye", true), Fn((V _arrowThis1195, int _argc1187, V t_1193, V s_1194, V _a1191, V _a1192, V[] _rest1188) => {
MC[] _mc1196 = _mc;
Call(leanIn_767, V.Undef, t_1193, s_1194, Lit(ref _sh[575], _ln[575], ((V)(0.3))));
InvokeC(t_1193, "to", ref _mc1196[610], ((V)(200D)), Lit(ref _sh[576], _ln[576], ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1205, int _argc1197, V t_1203, V s_1204, V _a1201, V _a1202, V[] _rest1198) => {
Call(tickle_775, V.Undef, t_1203, Fn((V _arrowThis1213, int _argc1206, V u_1212, V _a1209, V _a1210, V _a1211, V[] _rest1207) => {
MC[] _mc1214 = _mc;
return InvokeC(Invoke(u_1212, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[578], _ln[578], ((V)(0.8))), Lit(ref _sh[579], _ln[579], ((V)((-0.4)))), ((V)("io"))), "to", ref _mc1214[611], ((V)(150D)), Lit(ref _sh[577], _ln[577], ((V)(0D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis1223, int _argc1215, V t_1221, V s_1222, V _a1219, V _a1220, V[] _rest1216) => {
Call(jelly_760, V.Undef, t_1221, ((V)(4D)), ((V)(3D)), ((V)(320D)), ((V)("bend")));
Call(see_761, V.Undef, t_1221, ((V)("side")), s_1222, ((V)(200D)));
Call(unsee_762, V.Undef, t_1221, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis1232, int _argc1224, V t_1230, V s_1231, V _a1228, V _a1229, V[] _rest1225) => {
MC[] _mc1233 = _mc;
InvokeC(t_1230, "to", ref _mc1233[612], ((V)(160D)), Lit(ref _sh[580], _ln[580], ((V)(1D))), ((V)("o")));
Call(jelly_760, V.Undef, t_1230, ((V)(0.7)), ((V)(3D)), ((V)(300D)), ((V)("flop")));
Call(see_761, V.Undef, t_1230, ((V)("foot")), s_1231, ((V)(200D)));
Call(unsee_762, V.Undef, t_1230, ((V)(300D)));
return default;
}, 2, "foot", true), Fn((V _arrowThis1242, int _argc1234, V t_1240, V s_1241, V _a1238, V _a1239, V[] _rest1235) => {
MC[] _mc1243 = _mc;
InvokeC(InvokeC(t_1240, "to", ref _mc1243[613], ((V)(200D)), Lit(ref _sh[582], _ln[582], ((V)((-0.8)))), ((V)("o"))), "to", ref _mc1243[614], ((V)(300D)), Lit(ref _sh[581], _ln[581], ((V)(0D))), ((V)("io")));
Call(lookBack_773, V.Undef, t_1240);
return default;
}, 2, "tail", true)), Lit(ref _sh[595], _ln[595], Fn((V _arrowThis1252, int _argc1244, V t_1250, V s_1251, V _a1248, V _a1249, V[] _rest1245) => {
MC[] _mc1253 = _mc;
InvokeC(InvokeC(InvokeC(t_1250, "to", ref _mc1253[615], ((V)(120D)), Lit(ref _sh[585], _ln[585], ((V)(1D)), ((V)(0.06))), ((V)("o"))), "e", ref _mc1253[616], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _mc1253[617], ((V)(320D)), Lit(ref _sh[584], _ln[584], ((V)(0D)), ((V)(0D))), ((V)("i")));
Call(giggle_763, V.Undef, t_1250, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis1262, int _argc1254, V t_1260, V s_1261, V _a1258, V _a1259, V[] _rest1255) => {
MC[] _mc1263 = _mc;
Call(see_761, V.Undef, t_1260, ((V)("ear")), s_1261, ((V)(150D)));
InvokeC(t_1260, "to", ref _mc1263[618], ((V)(200D)), Lit(ref _sh[586], _ln[586], ((V)(0.6))), ((V)("io")));
Call(unsee_762, V.Undef, t_1260);
InvokeC(InvokeC(t_1260, "to", ref _mc1263[619], ((V)(200D)), Lit(ref _sh[588], _ln[588], ((V)((-0.1)))), ((V)("io"))), "to", ref _mc1263[620], ((V)(200D)), Lit(ref _sh[587], _ln[587], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "ear", true), Fn((V _arrowThis1272, int _argc1264, V t_1270, V s_1271, V _a1268, V _a1269, V[] _rest1265) => {
return Call(nose_778, V.Undef, t_1270, Fn((V _arrowThis1280, int _argc1273, V u_1279, V _a1276, V _a1277, V _a1278, V[] _rest1274) => {
Call(sniff_764, V.Undef, u_1279, ((V)(2D)));
Call(tasteHeart_776, V.Undef, u_1279);
return default;
}, 1, "", true));
}, 2, "nose", true), Fn((V _arrowThis1289, int _argc1281, V t_1287, V s_1288, V _a1285, V _a1286, V[] _rest1282) => {
Call(eyeRub_771, V.Undef, t_1287, s_1288);
return default;
}, 2, "eye", true), Fn((V _arrowThis1298, int _argc1290, V t_1296, V s_1297, V _a1294, V _a1295, V[] _rest1291) => {
MC[] _mc1299 = _mc;
Call(leanIn_767, V.Undef, t_1296, s_1297, Lit(ref _sh[589], _ln[589], ((V)(0.5))));
InvokeC(t_1296, "to", ref _mc1299[621], ((V)(200D)), Lit(ref _sh[590], _ln[590], ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1308, int _argc1300, V t_1306, V s_1307, V _a1304, V _a1305, V[] _rest1301) => {
MC[] _mc1309 = _mc;
InvokeC(InvokeC(InvokeC(t_1306, "to", ref _mc1309[622], ((V)(200D)), Lit(ref _sh[593], _ln[593], ((V)(0.8)), ((V)(0.6)), ((V)(0.8))), ((V)("o"))), "to", ref _mc1309[623], ((V)(320D)), Call(o_755, V.Undef, Call(both_754, V.Undef, ((V)(4D)), ((V)(4D))), Lit(ref _sh[592], _ln[592], ((V)(20D)), ((V)(20D)))), ((V)("io"))), "to", ref _mc1309[624], ((V)(300D)), Call(o_755, V.Undef, NOHANDS_756, Lit(ref _sh[591], _ln[591], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
Call(giggle_763, V.Undef, t_1306, ((V)(2D)));
InvokeC(t_1306, "to", ref _mc1309[625], ((V)(200D)), Lit(ref _sh[594], _ln[594], ((V)(0D))), ((V)("io")));
return default;
}, 2, "belly", true), Fn((V _arrowThis1318, int _argc1310, V t_1316, V s_1317, V _a1314, V _a1315, V[] _rest1311) => {
MC[] _mc1319 = _mc;
Call(jelly_760, V.Undef, t_1316, ((V)(3D)), ((V)(3D)), ((V)(320D)), ((V)("bend")));
InvokeC(t_1316, "e", ref _mc1319[626], ((V)("emit")), ((V)("rice")), ((V)("body")), ((V)(2D)));
Call(see_761, V.Undef, t_1316, ((V)("side")), s_1317, ((V)(200D)));
Call(unsee_762, V.Undef, t_1316, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis1328, int _argc1320, V t_1326, V s_1327, V _a1324, V _a1325, V[] _rest1321) => {
Call(hop_774, V.Undef, t_1326, ((V)(5D)), Arr(Arr(((V)("emit")), ((V)("rice")), ((V)("body")), ((V)(2D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis1337, int _argc1329, V t_1335, V s_1336, V _a1333, V _a1334, V[] _rest1330) => {
MC[] _mc1338 = _mc;
InvokeC(t_1335, "e", ref _mc1338[627], ((V)("emit")), ((V)("rice")), ((V)("body")), ((V)(2D)));
Call(lookBack_773, V.Undef, t_1335);
return default;
}, 2, "tail", true)), Lit(ref _sh[613], _ln[613], Fn((V _arrowThis1347, int _argc1339, V t_1345, V s_1346, V _a1343, V _a1344, V[] _rest1340) => {
MC[] _mc1348 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_1345, "to", ref _mc1348[628], ((V)(100D)), Lit(ref _sh[599], _ln[599], ((V)(0.9)), ((V)(0.06))), ((V)("o"))), "to", ref _mc1348[629], ((V)(200D)), Lit(ref _sh[598], _ln[598], ((V)(1D))), ((V)("io"))), "to", ref _mc1348[630], ((V)(320D)), Lit(ref _sh[597], _ln[597], ((V)(0D)), ((V)(0D))), ((V)("i"))), "to", ref _mc1348[631], ((V)(300D)), Lit(ref _sh[596], _ln[596], ((V)(0D))), ((V)("io")));
Call(giggle_763, V.Undef, t_1345, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis1357, int _argc1349, V t_1355, V s_1356, V _a1353, V _a1354, V[] _rest1350) => {
MC[] _mc1358 = _mc;
Call(see_761, V.Undef, t_1355, ((V)("ear")), s_1356, ((V)(150D)));
InvokeC(InvokeC(t_1355, "to", ref _mc1358[632], ((V)(140D)), NewObj(1).PutK(((V)((LtN(s_1356, 0D) ? "armL" : "armR"))), ((V)(60D))).V, ((V)("o"))), "to", ref _mc1358[633], ((V)(260D)), NewObj(1).PutK(((V)((LtN(s_1356, 0D) ? "armL" : "armR"))), ((V)(0D))).V, ((V)("io")));
Call(unsee_762, V.Undef, t_1355);
return default;
}, 2, "ear", true), Fn((V _arrowThis1367, int _argc1359, V t_1365, V s_1366, V _a1363, V _a1364, V[] _rest1360) => {
return Call(nose_778, V.Undef, t_1365, Fn((V _arrowThis1375, int _argc1368, V u_1374, V _a1371, V _a1372, V _a1373, V[] _rest1369) => {
Call(sniff_764, V.Undef, u_1374, ((V)(2D)));
Call(tasteHeart_776, V.Undef, u_1374);
return default;
}, 1, "", true));
}, 2, "nose", true), Fn((V _arrowThis1384, int _argc1376, V t_1382, V s_1383, V _a1380, V _a1381, V[] _rest1377) => {
Call(eyeRub_771, V.Undef, t_1382, s_1383);
return default;
}, 2, "eye", true), Fn((V _arrowThis1393, int _argc1385, V t_1391, V s_1392, V _a1389, V _a1390, V[] _rest1386) => {
MC[] _mc1394 = _mc;
Call(leanIn_767, V.Undef, t_1391, s_1392, Lit(ref _sh[600], _ln[600], ((V)(0.2))));
InvokeC(t_1391, "to", ref _mc1394[634], ((V)(200D)), Lit(ref _sh[601], _ln[601], ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1403, int _argc1395, V t_1401, V s_1402, V _a1399, V _a1400, V[] _rest1396) => {
Call(tickle_775, V.Undef, t_1401, Fn((V _arrowThis1411, int _argc1404, V u_1410, V _a1407, V _a1408, V _a1409, V[] _rest1405) => {
MC[] _mc1412 = _mc;
return InvokeC(Invoke(u_1410, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[603], _ln[603], ((V)(10D)), ((V)(2D)), ((V)(0.3))), Lit(ref _sh[604], _ln[604], ((V)((-10D))), ((V)((-2D))), ((V)(0D))), ((V)("io"))), "to", ref _mc1412[635], ((V)(180D)), Lit(ref _sh[602], _ln[602], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis1421, int _argc1413, V t_1419, V s_1420, V _a1417, V _a1418, V[] _rest1414) => {
MC[] _mc1423 = _mc;
double d_1422 = 0;
d_1422 = (-ToNum(s_1420));
InvokeC(InvokeC(InvokeC(InvokeC(t_1419, "to", ref _mc1423[636], ((V)(240D)), Lit(ref _sh[608], _ln[608], ((V)((d_1422 * 28D))), ((V)((d_1422 * 6D))), ((V)(0.4))), ((V)("o"))), "to", ref _mc1423[637], ((V)(380D)), Lit(ref _sh[607], _ln[607], ((V)(((-d_1422) * 10D))), ((V)(((-d_1422) * 1.5))), ((V)(0D))), ((V)("io"))), "to", ref _mc1423[638], ((V)(300D)), Lit(ref _sh[606], _ln[606], ((V)((d_1422 * 3D))), ((V)(0D))), ((V)("io"))), "to", ref _mc1423[639], ((V)(200D)), Lit(ref _sh[605], _ln[605], ((V)(0D))), ((V)("io")));
Call(see_761, V.Undef, t_1419, ((V)("side")), s_1420, ((V)(200D)));
Call(unsee_762, V.Undef, t_1419, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis1432, int _argc1424, V t_1430, V s_1431, V _a1428, V _a1429, V[] _rest1425) => {
MC[] _mc1435 = _mc;
V d_1433 = default;
d_1433 = (s_1431 is var _t1434 && Truthy(_t1434) ? _t1434 : ((V)(1D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_1430, "to", ref _mc1435[640], ((V)(260D)), Lit(ref _sh[612], _ln[612], ((V)((ToNum(d_1433) * 38D))), ((V)((ToNum(d_1433) * 8D))), ((V)(0.5))), ((V)("o"))), "to", ref _mc1435[641], ((V)(400D)), Lit(ref _sh[611], _ln[611], ((V)(((-ToNum(d_1433)) * 14D))), ((V)(((-ToNum(d_1433)) * 2D))), ((V)(0D))), ((V)("io"))), "to", ref _mc1435[642], ((V)(320D)), Lit(ref _sh[610], _ln[610], ((V)((ToNum(d_1433) * 5D))), ((V)(0D))), ((V)("io"))), "to", ref _mc1435[643], ((V)(240D)), Lit(ref _sh[609], _ln[609], ((V)(0D))), ((V)("io")));
Call(giggle_763, V.Undef, t_1430, ((V)(1D)));
return default;
}, 2, "foot", true), Fn((V _arrowThis1444, int _argc1436, V t_1442, V s_1443, V _a1440, V _a1441, V[] _rest1437) => {
Call(wobble_772, V.Undef, t_1442, ((V)(0.1)));
Call(lookBack_773, V.Undef, t_1442);
return default;
}, 2, "tail", true)), Lit(ref _sh[631], _ln[631], Fn((V _arrowThis1453, int _argc1445, V t_1451, V s_1452, V _a1449, V _a1450, V[] _rest1446) => {
MC[] _mc1454 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_1451, "to", ref _mc1454[644], ((V)(80D)), Lit(ref _sh[616], _ln[616], ((V)((-0.7))), ((V)(0.06))), ((V)("o"))), "to", ref _mc1454[645], ((V)(240D)), Lit(ref _sh[615], _ln[615], ((V)(0.5)), ((V)(0D))), ((V)("o"))), "e", ref _mc1454[646], ((V)("emit")), ((V)("lettuce")), ((V)("head")), ((V)(2D))), "to", ref _mc1454[647], ((V)(200D)), Lit(ref _sh[614], _ln[614], ((V)(0D))), ((V)("io")));
Call(giggle_763, V.Undef, t_1451, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis1463, int _argc1455, V t_1461, V s_1462, V _a1459, V _a1460, V[] _rest1456) => {
MC[] _mc1464 = _mc;
Call(see_761, V.Undef, t_1461, ((V)("ear")), s_1462, ((V)(100D)));
InvokeC(t_1461, "to", ref _mc1464[648], ((V)(240D)), Lit(ref _sh[617], _ln[617], ((V)(0.6))), ((V)("o")));
Call(armUp_770, V.Undef, t_1461, s_1462, ((V)(1D)), ((V)(138D)));
InvokeC(t_1461, "to", ref _mc1464[649], ((V)(200D)), Lit(ref _sh[618], _ln[618], ((V)(0D))), ((V)("io")));
Call(unsee_762, V.Undef, t_1461);
return default;
}, 2, "ear", true), Fn((V _arrowThis1473, int _argc1465, V t_1471, V s_1472, V _a1469, V _a1470, V[] _rest1466) => {
return Call(nose_778, V.Undef, t_1471, Fn((V _arrowThis1481, int _argc1474, V u_1480, V _a1477, V _a1478, V _a1479, V[] _rest1475) => {
MC[] _mc1482 = _mc;
Call(sniff_764, V.Undef, u_1480, ((V)(2D)));
InvokeC(InvokeC(u_1480, "to", ref _mc1482[650], ((V)(100D)), Lit(ref _sh[620], _ln[620], ((V)((-0.5)))), ((V)("o"))), "to", ref _mc1482[651], ((V)(200D)), Lit(ref _sh[619], _ln[619], ((V)(0D))), ((V)("io")));
Call(tasteHeart_776, V.Undef, u_1480);
return default;
}, 1, "", true));
}, 2, "nose", true), Fn((V _arrowThis1491, int _argc1483, V t_1489, V s_1490, V _a1487, V _a1488, V[] _rest1484) => {
Call(eyeRub_771, V.Undef, t_1489, s_1490);
return default;
}, 2, "eye", true), Fn((V _arrowThis1500, int _argc1492, V t_1498, V s_1499, V _a1496, V _a1497, V[] _rest1493) => {
MC[] _mc1501 = _mc;
Call(leanIn_767, V.Undef, t_1498, s_1499, Lit(ref _sh[621], _ln[621], ((V)((-0.3)))));
InvokeC(t_1498, "to", ref _mc1501[652], ((V)(200D)), Lit(ref _sh[622], _ln[622], ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1510, int _argc1502, V t_1508, V s_1509, V _a1506, V _a1507, V[] _rest1503) => {
Call(tickle_775, V.Undef, t_1508, Fn((V _arrowThis1518, int _argc1511, V u_1517, V _a1514, V _a1515, V _a1516, V[] _rest1512) => {
MC[] _mc1521 = _mc;
{
double i_1519 = 0;
i_1519 = 0D;
while (true) {
if (!((i_1519 < 3D))) break;
InvokeC(InvokeC(u_1517, "to", ref _mc1521[653], ((V)(100D)), Lit(ref _sh[624], _ln[624], ((V)((-0.5)))), ((V)("o"))), "to", ref _mc1521[654], ((V)(200D)), Lit(ref _sh[623], _ln[623], ((V)(0.4))), ((V)("io")));
i_1519++;
}
}
InvokeC(u_1517, "to", ref _mc1521[655], ((V)(100D)), Lit(ref _sh[625], _ln[625], ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis1530, int _argc1522, V t_1528, V s_1529, V _a1526, V _a1527, V[] _rest1523) => {
MC[] _mc1531 = _mc;
Call(jelly_760, V.Undef, t_1528, ((V)(3D)), ((V)(3D)), ((V)(300D)), ((V)("bend")));
InvokeC(t_1528, "e", ref _mc1531[656], ((V)("emit")), ((V)("lettuce")), ((V)("head")), ((V)(1D)));
Call(see_761, V.Undef, t_1528, ((V)("side")), s_1529, ((V)(200D)));
Call(unsee_762, V.Undef, t_1528, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis1540, int _argc1532, V t_1538, V s_1539, V _a1536, V _a1537, V[] _rest1533) => {
Call(hop_774, V.Undef, t_1538, ((V)(6D)), Arr(Arr(((V)("emit")), ((V)("lettuce")), ((V)("head")), ((V)(2D)))), Lit(ref _sh[628], _ln[628], Lit(ref _sh[626], _ln[626], ((V)(0.6))), Lit(ref _sh[627], _ln[627], ((V)(0D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis1549, int _argc1541, V t_1547, V s_1548, V _a1545, V _a1546, V[] _rest1542) => {
MC[] _mc1550 = _mc;
InvokeC(InvokeC(t_1547, "to", ref _mc1550[657], ((V)(100D)), Lit(ref _sh[630], _ln[630], ((V)((-0.6)))), ((V)("o"))), "to", ref _mc1550[658], ((V)(260D)), Lit(ref _sh[629], _ln[629], ((V)(0D))), ((V)("io")));
Call(lookBack_773, V.Undef, t_1547);
return default;
}, 2, "tail", true)), Lit(ref _sh[644], _ln[644], Fn((V _arrowThis1559, int _argc1551, V t_1557, V s_1558, V _a1555, V _a1556, V[] _rest1552) => {
MC[] _mc1560 = _mc;
InvokeC(InvokeC(InvokeC(t_1557, "e", ref _mc1560[659], ((V)("emit")), ((V)("sugar")), ((V)("head")), ((V)(4D))), "to", ref _mc1560[660], ((V)(300D)), Lit(ref _sh[633], _ln[633], ((V)(0.6))), ((V)("io"))), "to", ref _mc1560[661], ((V)(300D)), Lit(ref _sh[632], _ln[632], ((V)(0D))), ((V)("io")));
Call(giggle_763, V.Undef, t_1557, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis1569, int _argc1561, V t_1567, V s_1568, V _a1565, V _a1566, V[] _rest1562) => {
MC[] _mc1570 = _mc;
Call(see_761, V.Undef, t_1567, ((V)("ear")), s_1568, ((V)(100D)));
Call(armUp_770, V.Undef, t_1567, s_1568, ((V)(2D)), ((V)(140D)));
InvokeC(InvokeC(InvokeC(t_1567, "to", ref _mc1570[662], ((V)(200D)), Lit(ref _sh[635], _ln[635], ((V)(1D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc1570[663], ((V)(200D))), "to", ref _mc1570[664], ((V)(200D)), Lit(ref _sh[634], _ln[634], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(unsee_762, V.Undef, t_1567);
return default;
}, 2, "ear", true), Fn((V _arrowThis1579, int _argc1571, V t_1577, V s_1578, V _a1575, V _a1576, V[] _rest1572) => {
return Call(nose_778, V.Undef, t_1577, Fn((V _arrowThis1587, int _argc1580, V u_1586, V _a1583, V _a1584, V _a1585, V[] _rest1581) => {
Call(sniff_764, V.Undef, u_1586, ((V)(2D)));
Call(tasteHeart_776, V.Undef, u_1586);
return default;
}, 1, "", true));
}, 2, "nose", true), Fn((V _arrowThis1596, int _argc1588, V t_1594, V s_1595, V _a1592, V _a1593, V[] _rest1589) => {
Call(eyeRub_771, V.Undef, t_1594, s_1595);
return default;
}, 2, "eye", true), Fn((V _arrowThis1605, int _argc1597, V t_1603, V s_1604, V _a1601, V _a1602, V[] _rest1598) => {
MC[] _mc1606 = _mc;
Call(leanIn_767, V.Undef, t_1603, s_1604, Lit(ref _sh[636], _ln[636], ((V)(0.3))));
InvokeC(t_1603, "to", ref _mc1606[665], ((V)(200D)), Lit(ref _sh[637], _ln[637], ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1615, int _argc1607, V t_1613, V s_1614, V _a1611, V _a1612, V[] _rest1608) => {
Call(tickle_775, V.Undef, t_1613, Fn((V _arrowThis1623, int _argc1616, V u_1622, V _a1619, V _a1620, V _a1621, V[] _rest1617) => {
MC[] _mc1624 = _mc;
return InvokeC(Invoke(u_1622, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[639], _ln[639], ((V)(0.7))), Lit(ref _sh[640], _ln[640], ((V)((-0.7)))), ((V)("io"))), "to", ref _mc1624[666], ((V)(150D)), Lit(ref _sh[638], _ln[638], ((V)(0D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis1633, int _argc1625, V t_1631, V s_1632, V _a1629, V _a1630, V[] _rest1626) => {
MC[] _mc1634 = _mc;
InvokeC(InvokeC(InvokeC(t_1631, "to", ref _mc1634[667], ((V)(400D)), Lit(ref _sh[643], _ln[643], ((V)(((-ToNum(s_1632)) * 0.9))), ((V)(((-ToNum(s_1632)) * 18D)))), ((V)("io"))), "to", ref _mc1634[668], ((V)(450D)), Lit(ref _sh[642], _ln[642], ((V)((ToNum(s_1632) * 0.2))), ((V)(0D))), ((V)("io"))), "to", ref _mc1634[669], ((V)(300D)), Lit(ref _sh[641], _ln[641], ((V)(0D))), ((V)("io")));
Call(see_761, V.Undef, t_1631, ((V)("side")), s_1632, ((V)(200D)));
Call(unsee_762, V.Undef, t_1631, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis1643, int _argc1635, V t_1641, V s_1642, V _a1639, V _a1640, V[] _rest1636) => {
Call(hop_774, V.Undef, t_1641, ((V)(6D)), Arr(Arr(((V)("emit")), ((V)("sugar")), ((V)("body")), ((V)(3D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis1652, int _argc1644, V t_1650, V s_1651, V _a1648, V _a1649, V[] _rest1645) => {
MC[] _mc1653 = _mc;
InvokeC(t_1650, "e", ref _mc1653[670], ((V)("emit")), ((V)("sugar")), ((V)("body")), ((V)(3D)));
Call(lookBack_773, V.Undef, t_1650);
return default;
}, 2, "tail", true)), Lit(ref _sh[662], _ln[662], Fn((V _arrowThis1662, int _argc1654, V t_1660, V s_1661, V _a1658, V _a1659, V[] _rest1655) => {
MC[] _mc1663 = _mc;
InvokeC(InvokeC(InvokeC(t_1660, "to", ref _mc1663[671], ((V)(120D)), Lit(ref _sh[647], _ln[647], ((V)(0.9)), ((V)(0.06))), ((V)("o"))), "to", ref _mc1663[672], ((V)(260D)), Lit(ref _sh[646], _ln[646], ((V)((-0.4)))), ((V)("io"))), "to", ref _mc1663[673], ((V)(220D)), Lit(ref _sh[645], _ln[645], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_763, V.Undef, t_1660, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis1672, int _argc1664, V t_1670, V s_1671, V _a1668, V _a1669, V[] _rest1665) => {
MC[] _mc1673 = _mc;
Call(see_761, V.Undef, t_1670, ((V)("ear")), s_1671, ((V)(100D)));
InvokeC(InvokeC(t_1670, "to", ref _mc1673[674], ((V)(300D)), Lit(ref _sh[649], _ln[649], ((V)((ToNum(s_1671) * 0.7)))), ((V)("io"))), "to", ref _mc1673[675], ((V)(300D)), Lit(ref _sh[648], _ln[648], ((V)(0D))), ((V)("io")));
Call(unsee_762, V.Undef, t_1670);
return default;
}, 2, "ear", true), Fn((V _arrowThis1682, int _argc1674, V t_1680, V s_1681, V _a1678, V _a1679, V[] _rest1675) => {
return Call(nose_778, V.Undef, t_1680, Fn((V _arrowThis1690, int _argc1683, V u_1689, V _a1686, V _a1687, V _a1688, V[] _rest1684) => {
Call(sniff_764, V.Undef, u_1689, ((V)(2D)));
Call(tasteHeart_776, V.Undef, u_1689);
return default;
}, 1, "", true));
}, 2, "nose", true), Fn((V _arrowThis1699, int _argc1691, V t_1697, V s_1698, V _a1695, V _a1696, V[] _rest1692) => {
Call(eyeRub_771, V.Undef, t_1697, s_1698);
return default;
}, 2, "eye", true), Fn((V _arrowThis1708, int _argc1700, V t_1706, V s_1707, V _a1704, V _a1705, V[] _rest1701) => {
MC[] _mc1709 = _mc;
Call(leanIn_767, V.Undef, t_1706, s_1707, Lit(ref _sh[650], _ln[650], ((V)(((-ToNum(s_1707)) * 0.3)))));
InvokeC(t_1706, "to", ref _mc1709[676], ((V)(200D)), Lit(ref _sh[651], _ln[651], ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1718, int _argc1710, V t_1716, V s_1717, V _a1714, V _a1715, V[] _rest1711) => {
MC[] _mc1719 = _mc;
InvokeC(InvokeC(InvokeC(t_1716, "to", ref _mc1719[677], ((V)(200D)), Lit(ref _sh[653], _ln[653], ((V)(0.12))), ((V)("o"))), "e", ref _mc1719[678], ((V)("emit")), ((V)("broth")), ((V)("head")), ((V)(3D))), "to", ref _mc1719[679], ((V)(300D)), Lit(ref _sh[652], _ln[652], ((V)(0D))), ((V)("io")));
Call(tickle_775, V.Undef, t_1716, Fn((V _arrowThis1727, int _argc1720, V u_1726, V _a1723, V _a1724, V _a1725, V[] _rest1721) => {
MC[] _mc1728 = _mc;
return InvokeC(Invoke(u_1726, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[655], _ln[655], ((V)(0.5))), Lit(ref _sh[656], _ln[656], ((V)((-0.5)))), ((V)("io"))), "to", ref _mc1728[680], ((V)(150D)), Lit(ref _sh[654], _ln[654], ((V)(0D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis1737, int _argc1729, V t_1735, V s_1736, V _a1733, V _a1734, V[] _rest1730) => {
MC[] _mc1738 = _mc;
Call(jelly_760, V.Undef, t_1735, ((V)(4D)), ((V)(3D)), ((V)(320D)), ((V)("bend")));
InvokeC(InvokeC(t_1735, "to", ref _mc1738[681], ((V)(200D)), Lit(ref _sh[658], _ln[658], ((V)(((-ToNum(s_1736)) * 0.6)))), ((V)("o"))), "to", ref _mc1738[682], ((V)(300D)), Lit(ref _sh[657], _ln[657], ((V)(0D))), ((V)("io")));
Call(see_761, V.Undef, t_1735, ((V)("side")), s_1736, ((V)(200D)));
Call(unsee_762, V.Undef, t_1735, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis1747, int _argc1739, V t_1745, V s_1746, V _a1743, V _a1744, V[] _rest1740) => {
Call(hop_774, V.Undef, t_1745, ((V)(6D)), V.Null, Lit(ref _sh[661], _ln[661], Lit(ref _sh[659], _ln[659], ((V)(0.5))), Lit(ref _sh[660], _ln[660], ((V)(0D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis1756, int _argc1748, V t_1754, V s_1755, V _a1752, V _a1753, V[] _rest1749) => {
MC[] _mc1757 = _mc;
InvokeC(t_1754, "e", ref _mc1757[683], ((V)("emit")), ((V)("pepper")), ((V)("head")), ((V)(2D)));
Call(lookBack_773, V.Undef, t_1754);
return default;
}, 2, "tail", true)), Lit(ref _sh[672], _ln[672], Fn((V _arrowThis1766, int _argc1758, V t_1764, V s_1765, V _a1762, V _a1763, V[] _rest1759) => {
MC[] _mc1767 = _mc;
InvokeC(InvokeC(t_1764, "to", ref _mc1767[684], ((V)(120D)), Lit(ref _sh[664], _ln[664], ((V)(1D)), ((V)(0.06)), ((V)(0.8))), ((V)("o"))), "to", ref _mc1767[685], ((V)(320D)), Lit(ref _sh[663], _ln[663], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_763, V.Undef, t_1764, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis1776, int _argc1768, V t_1774, V s_1775, V _a1772, V _a1773, V[] _rest1769) => {
MC[] _mc1777 = _mc;
Call(see_761, V.Undef, t_1774, ((V)("ear")), s_1775, ((V)(150D)));
InvokeC(InvokeC(t_1774, "to", ref _mc1777[686], ((V)(120D)), Lit(ref _sh[666], _ln[666], ((V)(0.5))), ((V)("o"))), "to", ref _mc1777[687], ((V)(300D)), Lit(ref _sh[665], _ln[665], ((V)(0D))), ((V)("io")));
Call(unsee_762, V.Undef, t_1774);
Call(giggle_763, V.Undef, t_1774, ((V)(1D)));
return default;
}, 2, "ear", true), Fn((V _arrowThis1786, int _argc1778, V t_1784, V s_1785, V _a1782, V _a1783, V[] _rest1779) => {
return Call(nose_778, V.Undef, t_1784, Fn((V _arrowThis1794, int _argc1787, V u_1793, V _a1790, V _a1791, V _a1792, V[] _rest1788) => {
Call(sniff_764, V.Undef, u_1793, ((V)(2D)));
Call(tasteHeart_776, V.Undef, u_1793);
return default;
}, 1, "", true));
}, 2, "nose", true), Fn((V _arrowThis1803, int _argc1795, V t_1801, V s_1802, V _a1799, V _a1800, V[] _rest1796) => {
Call(eyeRub_771, V.Undef, t_1801, s_1802);
return default;
}, 2, "eye", true), Fn((V _arrowThis1812, int _argc1804, V t_1810, V s_1811, V _a1808, V _a1809, V[] _rest1805) => {
Call(leanIn_767, V.Undef, t_1810, s_1811);
return default;
}, 2, "cheek", true), Fn((V _arrowThis1821, int _argc1813, V t_1819, V s_1820, V _a1817, V _a1818, V[] _rest1814) => {
Call(tickle_775, V.Undef, t_1819, Fn((V _arrowThis1829, int _argc1822, V u_1828, V _a1825, V _a1826, V _a1827, V[] _rest1823) => {
MC[] _mc1830 = _mc;
return InvokeC(Invoke(u_1828, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[668], _ln[668], ((V)(6D)), ((V)(0.5))), Lit(ref _sh[669], _ln[669], ((V)((-6D))), ((V)(0D))), ((V)("io"))), "to", ref _mc1830[688], ((V)(150D)), Lit(ref _sh[667], _ln[667], ((V)(0D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis1839, int _argc1831, V t_1837, V s_1838, V _a1835, V _a1836, V[] _rest1832) => {
MC[] _mc1840 = _mc;
InvokeC(InvokeC(t_1837, "to", ref _mc1840[689], ((V)(420D)), Lit(ref _sh[671], _ln[671], ((V)(((-ToNum(s_1838)) * 50D))), ((V)(0.6))), ((V)("io"))), "to", ref _mc1840[690], ((V)(420D)), Lit(ref _sh[670], _ln[670], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(see_761, V.Undef, t_1837, ((V)("side")), s_1838, ((V)(200D)));
Call(unsee_762, V.Undef, t_1837, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis1849, int _argc1841, V t_1847, V s_1848, V _a1845, V _a1846, V[] _rest1842) => {
Call(hop_774, V.Undef, t_1847, ((V)(6D)), Arr(Arr(((V)("emit")), ((V)("rice")), ((V)("body")), ((V)(2D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis1858, int _argc1850, V t_1856, V s_1857, V _a1854, V _a1855, V[] _rest1851) => {
MC[] _mc1859 = _mc;
InvokeC(t_1856, "e", ref _mc1859[691], ((V)("emit")), ((V)("rice")), ((V)("body")), ((V)(2D)));
Call(lookBack_773, V.Undef, t_1856);
return default;
}, 2, "tail", true)), Lit(ref _sh[688], _ln[688], Fn((V _arrowThis1868, int _argc1860, V t_1866, V s_1867, V _a1864, V _a1865, V[] _rest1861) => {
MC[] _mc1869 = _mc;
InvokeC(InvokeC(InvokeC(t_1866, "e", ref _mc1869[692], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(4D))), "to", ref _mc1869[693], ((V)(150D)), Lit(ref _sh[674], _ln[674], ((V)(0.6)), ((V)(0.05))), ((V)("o"))), "to", ref _mc1869[694], ((V)(300D)), Lit(ref _sh[673], _ln[673], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_763, V.Undef, t_1866, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis1878, int _argc1870, V t_1876, V s_1877, V _a1874, V _a1875, V[] _rest1871) => {
MC[] _mc1879 = _mc;
Call(see_761, V.Undef, t_1876, ((V)("ear")), s_1877, ((V)(100D)));
if (GtN(s_1877, 0D)) {
InvokeC(Invoke(t_1876, "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[676], _ln[676], ((V)((-0.7)))), Lit(ref _sh[677], _ln[677], ((V)(0.5))), ((V)("io"))), "to", ref _mc1879[695], ((V)(150D)), Lit(ref _sh[675], _ln[675], ((V)(0D))), ((V)("io")));
} else {
InvokeC(InvokeC(t_1876, "to", ref _mc1879[696], ((V)(300D)), Lit(ref _sh[679], _ln[679], ((V)(0.8))), ((V)("io"))), "to", ref _mc1879[697], ((V)(300D)), Lit(ref _sh[678], _ln[678], ((V)(0D))), ((V)("io")));
}
Call(unsee_762, V.Undef, t_1876);
return default;
}, 2, "ear", true), Fn((V _arrowThis1888, int _argc1880, V t_1886, V s_1887, V _a1884, V _a1885, V[] _rest1881) => {
return Call(nose_778, V.Undef, t_1886, Fn((V _arrowThis1896, int _argc1889, V u_1895, V _a1892, V _a1893, V _a1894, V[] _rest1890) => {
MC[] _mc1897 = _mc;
Call(sniff_764, V.Undef, u_1895, ((V)(3D)));
InvokeC(u_1895, "e", ref _mc1897[698], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(2D)));
Call(tasteHeart_776, V.Undef, u_1895);
return default;
}, 1, "", true));
}, 2, "nose", true), Fn((V _arrowThis1906, int _argc1898, V t_1904, V s_1905, V _a1902, V _a1903, V[] _rest1899) => {
Call(eyeRub_771, V.Undef, t_1904, s_1905);
return default;
}, 2, "eye", true), Fn((V _arrowThis1915, int _argc1907, V t_1913, V s_1914, V _a1911, V _a1912, V[] _rest1908) => {
MC[] _mc1916 = _mc;
Call(leanIn_767, V.Undef, t_1913, s_1914, Lit(ref _sh[680], _ln[680], ((V)(0.3))));
InvokeC(t_1913, "to", ref _mc1916[699], ((V)(200D)), Lit(ref _sh[681], _ln[681], ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1925, int _argc1917, V t_1923, V s_1924, V _a1921, V _a1922, V[] _rest1918) => {
Call(tickle_775, V.Undef, t_1923, Fn((V _arrowThis1933, int _argc1926, V u_1932, V _a1929, V _a1930, V _a1931, V[] _rest1927) => {
MC[] _mc1934 = _mc;
return InvokeC(Invoke(u_1932, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[683], _ln[683], ((V)(0.6))), Lit(ref _sh[684], _ln[684], ((V)((-0.3)))), ((V)("io"))), "to", ref _mc1934[700], ((V)(150D)), Lit(ref _sh[682], _ln[682], ((V)(0D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis1943, int _argc1935, V t_1941, V s_1942, V _a1939, V _a1940, V[] _rest1936) => {
MC[] _mc1944 = _mc;
Call(jelly_760, V.Undef, t_1941, ((V)(3D)), ((V)(3D)), ((V)(300D)), ((V)("bend")));
InvokeC(t_1941, "e", ref _mc1944[701], ((V)("emit")), ((V)("broth")), ((V)("head")), ((V)(2D)));
Call(see_761, V.Undef, t_1941, ((V)("side")), s_1942, ((V)(200D)));
Call(unsee_762, V.Undef, t_1941, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis1953, int _argc1945, V t_1951, V s_1952, V _a1949, V _a1950, V[] _rest1946) => {
Call(hop_774, V.Undef, t_1951, ((V)(6D)), Arr(Arr(((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(2D)))), Lit(ref _sh[687], _ln[687], Lit(ref _sh[685], _ln[685], ((V)(0.7))), Lit(ref _sh[686], _ln[686], ((V)(0D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis1962, int _argc1954, V t_1960, V s_1961, V _a1958, V _a1959, V[] _rest1955) => {
MC[] _mc1963 = _mc;
InvokeC(t_1960, "e", ref _mc1963[702], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(2D)));
Call(lookBack_773, V.Undef, t_1960);
return default;
}, 2, "tail", true)), Lit(ref _sh[704], _ln[704], Fn((V _arrowThis1972, int _argc1964, V t_1970, V s_1971, V _a1968, V _a1969, V[] _rest1965) => {
MC[] _mc1973 = _mc;
InvokeC(InvokeC(InvokeC(t_1970, "to", ref _mc1973[703], ((V)(150D)), Lit(ref _sh[690], _ln[690], ((V)(1D)), ((V)(0.06))), ((V)("o"))), "e", ref _mc1973[704], ((V)("emit")), ((V)("floss")), ((V)("head")), ((V)(2D))), "to", ref _mc1973[705], ((V)(500D)), Lit(ref _sh[689], _ln[689], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_763, V.Undef, t_1970, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis1982, int _argc1974, V t_1980, V s_1981, V _a1978, V _a1979, V[] _rest1975) => {
MC[] _mc1983 = _mc;
Call(see_761, V.Undef, t_1980, ((V)("ear")), s_1981, ((V)(150D)));
InvokeC(InvokeC(t_1980, "to", ref _mc1983[706], ((V)(600D)), Lit(ref _sh[692], _ln[692], ((V)((ToNum(s_1981) * 0.3)))), ((V)("io"))), "to", ref _mc1983[707], ((V)(500D)), Lit(ref _sh[691], _ln[691], ((V)(0D))), ((V)("io")));
Call(unsee_762, V.Undef, t_1980);
return default;
}, 2, "ear", true), Fn((V _arrowThis1992, int _argc1984, V t_1990, V s_1991, V _a1988, V _a1989, V[] _rest1985) => {
return Call(nose_778, V.Undef, t_1990, Fn((V _arrowThis2000, int _argc1993, V u_1999, V _a1996, V _a1997, V _a1998, V[] _rest1994) => {
Call(sniff_764, V.Undef, u_1999, ((V)(2D)));
Call(tasteHeart_776, V.Undef, u_1999);
return default;
}, 1, "", true));
}, 2, "nose", true), Fn((V _arrowThis2009, int _argc2001, V t_2007, V s_2008, V _a2005, V _a2006, V[] _rest2002) => {
Call(eyeRub_771, V.Undef, t_2007, s_2008);
return default;
}, 2, "eye", true), Fn((V _arrowThis2018, int _argc2010, V t_2016, V s_2017, V _a2014, V _a2015, V[] _rest2011) => {
MC[] _mc2019 = _mc;
Call(leanIn_767, V.Undef, t_2016, s_2017, Lit(ref _sh[693], _ln[693], ((V)(0.4))));
InvokeC(t_2016, "to", ref _mc2019[708], ((V)(200D)), Lit(ref _sh[694], _ln[694], ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis2028, int _argc2020, V t_2026, V s_2027, V _a2024, V _a2025, V[] _rest2021) => {
Call(tickle_775, V.Undef, t_2026, Fn((V _arrowThis2036, int _argc2029, V u_2035, V _a2032, V _a2033, V _a2034, V[] _rest2030) => {
MC[] _mc2037 = _mc;
return InvokeC(InvokeC(u_2035, "to", ref _mc2037[709], ((V)(300D)), Lit(ref _sh[696], _ln[696], ((V)(1D))), ((V)("io"))), "to", ref _mc2037[710], ((V)(500D)), Lit(ref _sh[695], _ln[695], ((V)(0D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis2046, int _argc2038, V t_2044, V s_2045, V _a2042, V _a2043, V[] _rest2039) => {
MC[] _mc2047 = _mc;
InvokeC(InvokeC(t_2044, "to", ref _mc2047[711], ((V)(500D)), Lit(ref _sh[698], _ln[698], ((V)(((-ToNum(s_2045)) * 0.4))), ((V)(((-ToNum(s_2045)) * 2D)))), ((V)("io"))), "to", ref _mc2047[712], ((V)(500D)), Lit(ref _sh[697], _ln[697], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(see_761, V.Undef, t_2044, ((V)("side")), s_2045, ((V)(200D)));
Call(unsee_762, V.Undef, t_2044, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis2056, int _argc2048, V t_2054, V s_2055, V _a2052, V _a2053, V[] _rest2049) => {
Call(hop_774, V.Undef, t_2054, ((V)(6D)), Arr(Arr(((V)("emit")), ((V)("floss")), ((V)("head")), ((V)(2D)))), Lit(ref _sh[701], _ln[701], Lit(ref _sh[699], _ln[699], ((V)(0.8))), Lit(ref _sh[700], _ln[700], ((V)(0D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis2065, int _argc2057, V t_2063, V s_2064, V _a2061, V _a2062, V[] _rest2058) => {
MC[] _mc2066 = _mc;
InvokeC(InvokeC(t_2063, "to", ref _mc2066[713], ((V)(200D)), Lit(ref _sh[703], _ln[703], ((V)(0.6))), ((V)("io"))), "to", ref _mc2066[714], ((V)(300D)), Lit(ref _sh[702], _ln[702], ((V)(0D))), ((V)("io")));
Call(lookBack_773, V.Undef, t_2063);
return default;
}, 2, "tail", true)));
TXT_781 = Lit(ref _sh[717], _ln[717], Lit(ref _sh[706], _ln[706], ((V)("His bun hugs the sausage tight, a squirt of mustard, a giggle.")), ((V)("The sausage slides out the other end - he pushes it back with a paw.")), ((V)("Sniffs your finger and licks it: a heart.")), ((V)("Blinks hard and rubs the eye.")), ((V)("Leans into your finger, his bun squeezes a little.")), ((V)("Ticklish bun: giggles while the sausage slides back and forth.")), ((V)("The sausage slides away from the poke and back, he looks.")), ((V)("A hop - the sausage slides as he lands.")), ((V)("The bun opens a little, he looks back."))), Lit(ref _sh[707], _ln[707], ((V)("Pop! Kernels jump up and fall back in, she giggles.")), ((V)("A few kernels pop and she fizzes.")), ((V)("Sniffs your finger, fizzes with happiness.")), ((V)("Blinks and rubs her eye.")), ((V)("Leans in, fizzing a little.")), ((V)("Ticklish stripes: giggles, popcorn popping.")), ((V)("Rocks away, popcorn bouncing, looks at the spot.")), ((V)("Hops - all the popcorn jumps.")), ((V)("A few kernels hop, she looks back."))), Lit(ref _sh[708], _ln[708], ((V)("His crust lifts and the cheese stretches, he giggles.")), ((V)("Tilts at the poke on his crust corner.")), ((V)("Sniffs your finger and licks it: a cheesy heart.")), ((V)("Blinks and rubs his eye.")), ((V)("Leans in, his tip flopping.")), ((V)("Ticklish pepperoni: giggles, tip flapping.")), ((V)("Wobbles like a soft slice, looks at the spot.")), ((V)("His tip flops and wobbles, he looks down.")), ((V)("His tip flips back, he looks behind."))), Lit(ref _sh[709], _ln[709], ((V)("His salmon flakes hop up with a sparkle, he giggles.")), ((V)("Looks up at his rice corner, blushes, a little bow.")), ((V)("Sniffs your finger politely, then a lick: a heart.")), ((V)("Blinks and rubs his eye.")), ((V)("Leans in, blushing.")), ((V)("Oh no, his seaweed jacket slips - he blushes and tugs it back.")), ((V)("Wobbles, a few rice grains fall, he looks.")), ((V)("A neat little hop, rice grains fly.")), ((V)("A grain of rice drops, he looks back."))), Lit(ref _sh[710], _ln[710], ((V)("Her shell cap pops up and drops back on, the yolk wobbles, she giggles.")), ((V)("Looks at the tap on her shell and pats it.")), ((V)("Sniffs your finger and licks it: a heart.")), ((V)("Blinks and rubs her eye.")), ((V)("Leans into your finger, her cap lifting a little.")), ((V)("Ticklish tummy: giggles, rocking on her round bottom.")), ((V)("Rolls a little away from the poke and wobbles back upright.")), ((V)("Tap her round bottom: she rocks right over and wobbles back, giggling.")), ((V)("A soft wobble, she looks back."))), Lit(ref _sh[711], _ln[711], ((V)("His shell snaps shut and pops open, lettuce flies.")), ((V)("Opens his shell and pats his lettuce back in.")), ((V)("Sniffs, a crunchy little chomp, then licks your finger.")), ((V)("Blinks and rubs his eye.")), ((V)("Leans in, his shell closing a little.")), ((V)("Ticklish shell: giggles, snapping like castanets.")), ((V)("Wobbles, a lettuce leaf falls, he looks.")), ((V)("Hops, his shell opens in the air.")), ((V)("Snaps his shell, looks back."))), Lit(ref _sh[712], _ln[712], ((V)("Sugar puffs off him and his ridges twist, he giggles.")), ((V)("Reaches up and dabs his chocolate top.")), ((V)("Sniffs your finger and licks it: a sweet heart.")), ((V)("Blinks and rubs his eye.")), ((V)("Leans in, a little twist.")), ((V)("Ticklish ridges: giggles, twisting like a corkscrew.")), ((V)("Twists away from the poke and back, looks.")), ((V)("A hop, sugar falls.")), ((V)("Sugar sprinkles off, he looks back."))), Lit(ref _sh[713], _ln[713], ((V)("His top knot flicks like a ponytail, he giggles.")), ((V)("His pleats twist round from the poke.")), ((V)("Sniffs your finger and licks it: a heart.")), ((V)("Blinks and rubs his eye.")), ((V)("Leans into your finger, his knot tipping.")), ((V)("So juicy: a squirt of broth, then he giggles, knot wagging.")), ((V)("A doughy wobble, his knot flicks, he looks.")), ((V)("A hop, his knot bounces.")), ((V)("A sprinkle of pepper, he looks back."))), Lit(ref _sh[714], _ln[714], ((V)("His salmon and veggies pop up out of the rice, he giggles.")), ((V)("Looks at his rice rim, the veggies bob.")), ((V)("Sniffs your finger and licks it: a heart.")), ((V)("Blinks and rubs his eye.")), ((V)("Leans into your finger.")), ((V)("Ticklish rice: rocks with giggles, veggies wiggling.")), ((V)("Turns away like a spinning top and back.")), ((V)("A hop, rice grains fly.")), ((V)("A grain of rice falls, he looks back."))), Lit(ref _sh[715], _ln[715], ((V)("Steam puffs out, his noodles slurp, he giggles.")), Fn((V _arrowThis2074, int _argc2067, V s_2073, V _a2070, V _a2071, V _a2072, V[] _rest2068) => {
return ((V)((GtN(s_2073, 0D) ? "His chopsticks bob up and down with noodles." : "His noodles slurp up out of reach.")));
}, 1, "ear", true), ((V)("Sniffs your finger, steam, then a lick: a heart.")), ((V)("Blinks and rubs his eye.")), ((V)("Leans in, his chopsticks lifting a few noodles.")), ((V)("Ticklish band: giggles, chopsticks bobbing.")), ((V)("Wobbles, a splash of broth, he looks.")), ((V)("A hop that lifts his chopsticks.")), ((V)("A puff of steam, he looks back."))), Lit(ref _sh[716], _ln[716], ((V)("Her floss poofs up big, she giggles.")), ((V)("Her floss swirls round from the poke.")), ((V)("Sniffs your finger and licks it: a sugary heart.")), ((V)("Blinks and rubs her eye.")), ((V)("Leans into your finger, fluffing up.")), ((V)("Ticklish floss: giggles and poofs.")), ((V)("Her floss swirls away from the poke and back.")), ((V)("A hop, her floss poofs.")), ((V)("A soft poof, she looks back."))));
Call(build_769, V.Undef, RE_780, TXT_781, BODY_779);
return default;
}, 0, "boot", false)), V.Undef);
Call(Named(boot_2099 => Fn((V _self2075, int _argc2076, V _a2078, V _a2079, V _a2080, V _a2081, V[] _rest2077) => {
IC[] _ic2098 = _ic;
V R_2082 = default;
V hand_2083 = default;
V both_2084 = default;
V o_2085 = default;
V NOHANDS_2086 = default;
V jump_2087 = default;
V swing_2088 = default;
V jelly_2089 = default;
V EAR_2090 = default;
V sniffF_2091 = default;
V lipLick_2092 = default;
V hearts_2093 = default;
V pat_2094 = default;
V buildAll_2095 = default;
V hop_2096 = default;
V CARDS_2097 = default;
if (_self2075.IsNullish) _self2075 = GlobalV;
R_2082 = GetC(GV("window", ref _ic2098[62]), "RiveRig", ref _ic2098[63]);
if ((((!(Truthy(R_2082)) || !(Truthy(GetC(R_2082, "EATKIT", ref _ic2098[64])))) || !(Truthy(GetC(R_2082, "snack2V", ref _ic2098[65])))) || !(Truthy(GetC(R_2082, "EATLIB", ref _ic2098[66]))))) {
Call(GV("setTimeout", ref _ic2098[67]), V.Undef, boot_2099.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_2082, "snack2EatV", ref _ic2098[68]))) {
return default;
}
SetC(R_2082, "snack2EatV", ((V)(1D)), ref _ic2098[69]);
{ V _t2100 = GetC(R_2082, "PETLIB", ref _ic2098[70]);
if (_t2100.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2100));
{ V _t2101 = Get(_t2100, "hand");
hand_2083 = _t2101; }
{ V _t2102 = Get(_t2100, "both");
both_2084 = _t2102; }
{ V _t2103 = Get(_t2100, "o");
o_2085 = _t2103; }
{ V _t2104 = Get(_t2100, "NOHANDS");
NOHANDS_2086 = _t2104; }
{ V _t2105 = Get(_t2100, "jump");
jump_2087 = _t2105; }
{ V _t2106 = Get(_t2100, "swing");
swing_2088 = _t2106; }
{ V _t2107 = Get(_t2100, "jelly");
jelly_2089 = _t2107; } }
{ V _t2108 = GetC(R_2082, "EATKIT", ref _ic2098[71]);
if (_t2108.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2108));
{ V _t2109 = Get(_t2108, "EAR");
EAR_2090 = _t2109; }
{ V _t2110 = Get(_t2108, "sniffF");
sniffF_2091 = _t2110; }
{ V _t2111 = Get(_t2108, "lipLick");
lipLick_2092 = _t2111; }
{ V _t2112 = Get(_t2108, "hearts");
hearts_2093 = _t2112; }
{ V _t2113 = Get(_t2108, "pat");
pat_2094 = _t2113; }
{ V _t2114 = Get(_t2108, "buildAll");
buildAll_2095 = _t2114; } }
Object_assign(EAR_2090, Lit(ref _sh[718], _ln[718], ((V)(0.6)), ((V)(0.6)), ((V)(0.6)), ((V)(0.6)), ((V)(0.6)), ((V)(0.6)), ((V)(0.6)), ((V)(0.6)), ((V)(0.6)), ((V)(0.6)), ((V)(0.6))));
hop_2096 = Fn((V _arrowThis2124, int _argc2115, V t_2121, V h_2122, V x_2123, V _a2120, V[] _rest2116) => {
return Call(jump_2087, V.Undef, t_2121, Call(o_2085, V.Undef, Lit(ref _sh[719], _ln[719], (h_2122 is var _t2125 && Truthy(_t2125) ? _t2125 : ((V)(6D))), ((V)(140D)), ((V)(190D)), ((V)(0.14)), ((V)(40D))), (x_2123 is var _t2126 && Truthy(_t2126) ? _t2126 : NewObj(0).V)));
}, 3, "", true);
CARDS_2097 = Lit(ref _sh[801], _ln[801], Lit(ref _sh[728], _ln[728], ((V)(2D)), ((V)(0.8)), ((V)(1D)), ((V)("A squirt of mustard first, big happy bites, then hugs his sausage in his bun when he likes it.")), Fn((V _arrowThis2134, int _argc2127, V t_2133, V _a2130, V _a2131, V _a2132, V[] _rest2128) => {
MC[] _mc2135 = _mc;
return InvokeC(InvokeC(InvokeC(t_2133, "to", ref _mc2135[715], ((V)(200D)), Lit(ref _sh[721], _ln[721], ((V)((-0.5)))), ((V)("o"))), "e", ref _mc2135[716], ((V)("emit")), ((V)("mustard")), ((V)("head")), ((V)(2D))), "to", ref _mc2135[717], ((V)(220D)), Lit(ref _sh[720], _ln[720], ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis2143, int _argc2136, V t_2142, V _a2139, V _a2140, V _a2141, V[] _rest2137) => {
return Call(lipLick_2092, V.Undef, t_2142);
}, 1, "post", true), Fn((V _arrowThis2151, int _argc2144, V t_2150, V _a2147, V _a2148, V _a2149, V[] _rest2145) => {
MC[] _mc2152 = _mc;
InvokeC(InvokeC(InvokeC(t_2150, "to", ref _mc2152[718], ((V)(160D)), Lit(ref _sh[724], _ln[724], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc2152[719], ((V)(200D)), Lit(ref _sh[723], _ln[723], ((V)((-0.7))), ((V)(0.05))), ((V)("o"))), "to", ref _mc2152[720], ((V)(300D)), Lit(ref _sh[722], _ln[722], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(hop_2096, V.Undef, t_2150, ((V)(6D)), Lit(ref _sh[727], _ln[727], Lit(ref _sh[725], _ln[725], ((V)(0.4))), Lit(ref _sh[726], _ln[726], ((V)(0D)))));
return default;
}, 1, "yum", true), Fn((V _arrowThis2160, int _argc2153, V t_2159, V _a2156, V _a2157, V _a2158, V[] _rest2154) => {
MC[] _mc2162 = _mc;
IC[] _ic2161 = _ic;
Call(hearts_2093, V.Undef, t_2159, ((V)(2D)));
InvokeC(GetC(CARDS_2097, "frankie", ref _ic2161[72]), "yum", ref _mc2162[721], t_2159);
return default;
}, 1, "love", true)), Lit(ref _sh[737], _ln[737], ((V)(115D)), ((V)(0.9)), ((V)(2D)), ((V)(1D)), ((V)("Quick crunchy nibbles, fizzing with excitement; her popcorn pops when she likes it.")), Fn((V _arrowThis2170, int _argc2163, V t_2169, V _a2166, V _a2167, V _a2168, V[] _rest2164) => {
MC[] _mc2171 = _mc;
Call(sniffF_2091, V.Undef, t_2169, ((V)(1D)));
InvokeC(t_2169, "to", ref _mc2171[722], ((V)(150D)), Lit(ref _sh[729], _ln[729], ((V)(0.6))), ((V)("io")));
return default;
}, 1, "pre", true), Fn((V _arrowThis2179, int _argc2172, V t_2178, V _a2175, V _a2176, V _a2177, V[] _rest2173) => {
MC[] _mc2180 = _mc;
return InvokeC(t_2178, "to", ref _mc2180[723], ((V)(200D)), Lit(ref _sh[730], _ln[730], ((V)(0D))), ((V)("io")));
}, 1, "post", true), Fn((V _arrowThis2188, int _argc2181, V t_2187, V _a2184, V _a2185, V _a2186, V[] _rest2182) => {
MC[] _mc2189 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_2187, "to", ref _mc2189[724], ((V)(140D)), Lit(ref _sh[733], _ln[733], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc2189[725], ((V)(100D)), Lit(ref _sh[732], _ln[732], ((V)(1D))), ((V)("o"))), "e", ref _mc2189[726], ((V)("emit")), ((V)("popk")), ((V)("head")), ((V)(3D))), "to", ref _mc2189[727], ((V)(380D)), Lit(ref _sh[731], _ln[731], ((V)(0D))), ((V)("i")));
return default;
}, 1, "yum", true), Fn((V _arrowThis2197, int _argc2190, V t_2196, V _a2193, V _a2194, V _a2195, V[] _rest2191) => {
MC[] _mc2199 = _mc;
IC[] _ic2198 = _ic;
Call(hearts_2093, V.Undef, t_2196, ((V)(2D)));
InvokeC(GetC(CARDS_2097, "corny", ref _ic2198[73]), "yum", ref _mc2199[728], t_2196);
Call(hop_2096, V.Undef, t_2196, ((V)(6D)), Lit(ref _sh[736], _ln[736], Lit(ref _sh[734], _ln[734], ((V)(0.8))), Lit(ref _sh[735], _ln[735], ((V)(0D)))));
return default;
}, 1, "love", true)), Lit(ref _sh[744], _ln[744], ((V)(0.5)), ((V)(140D)), ((V)(1D)), ((V)(0.7)), ((V)(1D)), ((V)("Lazy, cheesy bites (a string of cheese stretches), then a floppy happy sway.")), Fn((V _arrowThis2207, int _argc2200, V t_2206, V _a2203, V _a2204, V _a2205, V[] _rest2201) => {
return Call(sniffF_2091, V.Undef, t_2206, ((V)(1D)));
}, 1, "pre", true), Fn((V _arrowThis2215, int _argc2208, V t_2214, V _a2211, V _a2212, V _a2213, V[] _rest2209) => {
MC[] _mc2216 = _mc;
return InvokeC(InvokeC(t_2214, "to", ref _mc2216[729], ((V)(200D)), Lit(ref _sh[739], _ln[739], ((V)(0.6))), ((V)("o"))), "to", ref _mc2216[730], ((V)(300D)), Lit(ref _sh[738], _ln[738], ((V)(0D))), ((V)("i")));
}, 1, "post", true), Fn((V _arrowThis2224, int _argc2217, V t_2223, V _a2220, V _a2221, V _a2222, V[] _rest2218) => {
MC[] _mc2225 = _mc;
InvokeC(t_2223, "to", ref _mc2225[731], ((V)(160D)), Lit(ref _sh[740], _ln[740], ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(swing_2088, V.Undef, t_2223, ((V)(1100D)), ((V)(3D)), Lit(ref _sh[741], _ln[741], ((V)(5D)), ((V)(0.6))), ((V)("io")));
return default;
}, 1, "yum", true), Fn((V _arrowThis2233, int _argc2226, V t_2232, V _a2229, V _a2230, V _a2231, V[] _rest2227) => {
MC[] _mc2234 = _mc;
IC[] _ic2235 = _ic;
Call(hearts_2093, V.Undef, t_2232, ((V)(2D)));
InvokeC(InvokeC(t_2232, "to", ref _mc2234[732], ((V)(300D)), Lit(ref _sh[743], _ln[743], ((V)(1D)), ((V)(2D))), ((V)("o"))), "to", ref _mc2234[733], ((V)(260D)), Lit(ref _sh[742], _ln[742], ((V)(0D)), ((V)(0D))), ((V)("i")));
InvokeC(GetC(CARDS_2097, "peppi", ref _ic2235[74]), "yum", ref _mc2234[734], t_2232);
return default;
}, 1, "love", true)), Lit(ref _sh[751], _ln[751], ((V)(135D)), ((V)(1D)), ((V)(0.55)), ((V)(1D)), ((V)("A polite little bow first, small neat bites, his salmon flakes hop when he likes it.")), Fn((V _arrowThis2243, int _argc2236, V t_2242, V _a2239, V _a2240, V _a2241, V[] _rest2237) => {
MC[] _mc2244 = _mc;
return InvokeC(InvokeC(t_2242, "to", ref _mc2244[735], ((V)(300D)), Lit(ref _sh[746], _ln[746], ((V)((-0.16))), ((V)(0.5))), ((V)("io"))), "to", ref _mc2244[736], ((V)(260D)), Lit(ref _sh[745], _ln[745], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis2252, int _argc2245, V t_2251, V _a2248, V _a2249, V _a2250, V[] _rest2246) => {
return Call(lipLick_2092, V.Undef, t_2251);
}, 1, "post", true), Fn((V _arrowThis2260, int _argc2253, V t_2259, V _a2256, V _a2257, V _a2258, V[] _rest2254) => {
MC[] _mc2261 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_2259, "to", ref _mc2261[737], ((V)(160D)), Lit(ref _sh[749], _ln[749], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc2261[738], ((V)(140D)), Lit(ref _sh[748], _ln[748], ((V)(1D))), ((V)("o"))), "e", ref _mc2261[739], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _mc2261[740], ((V)(300D)), Lit(ref _sh[747], _ln[747], ((V)(0D))), ((V)("i")));
return default;
}, 1, "yum", true), Fn((V _arrowThis2269, int _argc2262, V t_2268, V _a2265, V _a2266, V _a2267, V[] _rest2263) => {
MC[] _mc2270 = _mc;
IC[] _ic2271 = _ic;
Call(hearts_2093, V.Undef, t_2268, ((V)(2D)));
InvokeC(t_2268, "to", ref _mc2270[741], ((V)(250D)), Lit(ref _sh[750], _ln[750], ((V)(1D))), ((V)("io")));
InvokeC(GetC(CARDS_2097, "nori", ref _ic2271[75]), "yum", ref _mc2270[742], t_2268);
return default;
}, 1, "love", true)), Lit(ref _sh[756], _ln[756], ((V)(0.6)), ((V)(130D)), ((V)(1D)), ((V)(1D)), ((V)("Lifts her shell cap first (manners!), soft bites, her yolk wobbles when she likes it.")), Fn((V _arrowThis2279, int _argc2272, V t_2278, V _a2275, V _a2276, V _a2277, V[] _rest2273) => {
MC[] _mc2280 = _mc;
return InvokeC(InvokeC(InvokeC(t_2278, "to", ref _mc2280[743], ((V)(260D)), Lit(ref _sh[753], _ln[753], ((V)(0.6))), ((V)("io"))), "wait", ref _mc2280[744], ((V)(150D))), "to", ref _mc2280[745], ((V)(260D)), Lit(ref _sh[752], _ln[752], ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis2288, int _argc2281, V t_2287, V _a2284, V _a2285, V _a2286, V[] _rest2282) => {
return Call(lipLick_2092, V.Undef, t_2287);
}, 1, "post", true), Fn((V _arrowThis2296, int _argc2289, V t_2295, V _a2292, V _a2293, V _a2294, V[] _rest2290) => {
MC[] _mc2297 = _mc;
InvokeC(InvokeC(InvokeC(t_2295, "to", ref _mc2297[746], ((V)(300D)), Lit(ref _sh[755], _ln[755], ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(1.2))), ((V)("io"))), "wait", ref _mc2297[747], ((V)(300D))), "to", ref _mc2297[748], ((V)(400D)), Lit(ref _sh[754], _ln[754], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true), Fn((V _arrowThis2305, int _argc2298, V t_2304, V _a2301, V _a2302, V _a2303, V[] _rest2299) => {
MC[] _mc2307 = _mc;
IC[] _ic2306 = _ic;
Call(hearts_2093, V.Undef, t_2304, ((V)(2D)));
Call(hop_2096, V.Undef, t_2304, ((V)(6D)));
InvokeC(GetC(CARDS_2097, "sunny", ref _ic2306[76]), "yum", ref _mc2307[749], t_2304);
return default;
}, 1, "love", true)), Lit(ref _sh[763], _ln[763], ((V)(110D)), ((V)(0.9)), ((V)(3D)), ((V)(0.9)), ((V)(1D)), ((V)("Opens his shell wide, big crunchy chomps (bits of lettuce fly), castanet snaps when he likes it.")), Fn((V _arrowThis2315, int _argc2308, V t_2314, V _a2311, V _a2312, V _a2313, V[] _rest2309) => {
MC[] _mc2316 = _mc;
return InvokeC(InvokeC(InvokeC(t_2314, "to", ref _mc2316[750], ((V)(200D)), Lit(ref _sh[758], _ln[758], ((V)(0.8))), ((V)("o"))), "wait", ref _mc2316[751], ((V)(150D))), "to", ref _mc2316[752], ((V)(200D)), Lit(ref _sh[757], _ln[757], ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis2324, int _argc2317, V t_2323, V _a2320, V _a2321, V _a2322, V[] _rest2318) => {
return Call(pat_2094, V.Undef, t_2323, ((V)(1D)));
}, 1, "post", true), Fn((V _arrowThis2332, int _argc2325, V t_2331, V _a2328, V _a2329, V _a2330, V[] _rest2326) => {
MC[] _mc2333 = _mc;
InvokeC(t_2331, "to", ref _mc2333[753], ((V)(140D)), Lit(ref _sh[759], _ln[759], ((V)(1D)), ((V)(1D))), ((V)("io")));
{
double i_2334 = 0;
i_2334 = 0D;
while (true) {
if (!((i_2334 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_2331, "to", ref _mc2333[754], ((V)(100D)), Lit(ref _sh[761], _ln[761], ((V)((-0.5)))), ((V)("o"))), "to", ref _mc2333[755], ((V)(180D)), Lit(ref _sh[760], _ln[760], ((V)(0.5))), ((V)("io"))), "e", ref _mc2333[756], ((V)("emit")), ((V)("lettuce")), ((V)("head")), ((V)(1D)));
i_2334++;
}
}
InvokeC(t_2331, "to", ref _mc2333[757], ((V)(150D)), Lit(ref _sh[762], _ln[762], ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true), Fn((V _arrowThis2343, int _argc2336, V t_2342, V _a2339, V _a2340, V _a2341, V[] _rest2337) => {
MC[] _mc2345 = _mc;
IC[] _ic2344 = _ic;
Call(hearts_2093, V.Undef, t_2342, ((V)(2D)));
InvokeC(GetC(CARDS_2097, "toco", ref _ic2344[77]), "yum", ref _mc2345[758], t_2342);
return default;
}, 1, "love", true)), Lit(ref _sh[770], _ln[770], ((V)(120D)), ((V)(2D)), ((V)(1D)), ((V)("Dips it first like a churro in chocolate, crunchy bites, twists happily when he likes it.")), Fn((V _arrowThis2353, int _argc2346, V t_2352, V _a2349, V _a2350, V _a2351, V[] _rest2347) => {
MC[] _mc2354 = _mc;
return InvokeC(InvokeC(InvokeC(t_2352, "to", ref _mc2354[759], ((V)(320D)), Lit(ref _sh[766], _ln[766], ((V)((-0.2))), ((V)(0.9)), ((V)(0.04))), ((V)("io"))), "to", ref _mc2354[760], ((V)(140D)), Lit(ref _sh[765], _ln[765], ((V)(0.07))), ((V)("o"))), "to", ref _mc2354[761], ((V)(300D)), Lit(ref _sh[764], _ln[764], ((V)(0D)), ((V)(0.3)), ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis2362, int _argc2355, V t_2361, V _a2358, V _a2359, V _a2360, V[] _rest2356) => {
return Call(lipLick_2092, V.Undef, t_2361, (true ? V.True : V.False));
}, 1, "post", true), Fn((V _arrowThis2370, int _argc2363, V t_2369, V _a2366, V _a2367, V _a2368, V[] _rest2364) => {
MC[] _mc2371 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_2369, "to", ref _mc2371[762], ((V)(160D)), Lit(ref _sh[769], _ln[769], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc2371[763], ((V)(400D)), Lit(ref _sh[768], _ln[768], ((V)(0.8))), ((V)("io"))), "to", ref _mc2371[764], ((V)(400D)), Lit(ref _sh[767], _ln[767], ((V)(0D))), ((V)("io"))), "e", ref _mc2371[765], ((V)("emit")), ((V)("sugar")), ((V)("head")), ((V)(3D)));
return default;
}, 1, "yum", true), Fn((V _arrowThis2379, int _argc2372, V t_2378, V _a2375, V _a2376, V _a2377, V[] _rest2373) => {
MC[] _mc2381 = _mc;
IC[] _ic2380 = _ic;
Call(hearts_2093, V.Undef, t_2378, ((V)(2D)));
InvokeC(GetC(CARDS_2097, "churro", ref _ic2380[78]), "yum", ref _mc2381[766], t_2378);
return default;
}, 1, "love", true)), Lit(ref _sh[777], _ln[777], ((V)(130D)), ((V)(1D)), ((V)(0.75)), ((V)(1D)), ((V)("A careful first nibble and a slurp of the juice (the khinkali way), then big bites; his knot wags when he likes it.")), Fn((V _arrowThis2389, int _argc2382, V t_2388, V _a2385, V _a2386, V _a2387, V[] _rest2383) => {
MC[] _mc2390 = _mc;
Call(sniffF_2091, V.Undef, t_2388, ((V)(1D)));
InvokeC(InvokeC(InvokeC(t_2388, "to", ref _mc2390[767], ((V)(200D)), Lit(ref _sh[772], _ln[772], ((V)(0.25)), ((V)(0.5)), ((V)((-0.3)))), ((V)("io"))), "wait", ref _mc2390[768], ((V)(200D))), "to", ref _mc2390[769], ((V)(200D)), Lit(ref _sh[771], _ln[771], ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "pre", true), Fn((V _arrowThis2398, int _argc2391, V t_2397, V _a2394, V _a2395, V _a2396, V[] _rest2392) => {
return Call(lipLick_2092, V.Undef, t_2397);
}, 1, "post", true), Fn((V _arrowThis2406, int _argc2399, V t_2405, V _a2402, V _a2403, V _a2404, V[] _rest2400) => {
MC[] _mc2407 = _mc;
InvokeC(Invoke(InvokeC(t_2405, "to", ref _mc2407[770], ((V)(160D)), Lit(ref _sh[776], _ln[776], ((V)(1D)), ((V)(1D))), ((V)("io"))), "osc", ((V)(800D)), ((V)(3D)), Lit(ref _sh[774], _ln[774], ((V)(0.6))), Lit(ref _sh[775], _ln[775], ((V)((-0.6)))), ((V)("io"))), "to", ref _mc2407[771], ((V)(150D)), Lit(ref _sh[773], _ln[773], ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true), Fn((V _arrowThis2415, int _argc2408, V t_2414, V _a2411, V _a2412, V _a2413, V[] _rest2409) => {
MC[] _mc2416 = _mc;
IC[] _ic2417 = _ic;
Call(hearts_2093, V.Undef, t_2414, ((V)(2D)));
InvokeC(t_2414, "e", ref _mc2416[772], ((V)("emit")), ((V)("broth")), ((V)("head")), ((V)(2D)));
InvokeC(GetC(CARDS_2097, "khinki", ref _ic2417[79]), "yum", ref _mc2416[773], t_2414);
return default;
}, 1, "love", true)), Lit(ref _sh[784], _ln[784], ((V)(0.6)), ((V)(140D)), ((V)(1D)), ((V)(0.55)), ((V)(1D)), ((V)("Calm, careful bites with his eyes closed; his salmon and veggies pop up when he likes it.")), Fn((V _arrowThis2425, int _argc2418, V t_2424, V _a2421, V _a2422, V _a2423, V[] _rest2419) => {
MC[] _mc2426 = _mc;
return InvokeC(InvokeC(InvokeC(t_2424, "to", ref _mc2426[774], ((V)(260D)), Lit(ref _sh[779], _ln[779], ((V)(0.7))), ((V)("io"))), "wait", ref _mc2426[775], ((V)(200D))), "to", ref _mc2426[776], ((V)(200D)), Lit(ref _sh[778], _ln[778], ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis2434, int _argc2427, V t_2433, V _a2430, V _a2431, V _a2432, V[] _rest2428) => {
return Call(lipLick_2092, V.Undef, t_2433);
}, 1, "post", true), Fn((V _arrowThis2442, int _argc2435, V t_2441, V _a2438, V _a2439, V _a2440, V[] _rest2436) => {
MC[] _mc2443 = _mc;
InvokeC(InvokeC(InvokeC(t_2441, "to", ref _mc2443[777], ((V)(160D)), Lit(ref _sh[782], _ln[782], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc2443[778], ((V)(140D)), Lit(ref _sh[781], _ln[781], ((V)(1D))), ((V)("o"))), "to", ref _mc2443[779], ((V)(300D)), Lit(ref _sh[780], _ln[780], ((V)(0D))), ((V)("io")));
Call(swing_2088, V.Undef, t_2441, ((V)(1000D)), ((V)(3D)), Lit(ref _sh[783], _ln[783], ((V)(6D))), ((V)("io")));
return default;
}, 1, "yum", true), Fn((V _arrowThis2451, int _argc2444, V t_2450, V _a2447, V _a2448, V _a2449, V[] _rest2445) => {
MC[] _mc2453 = _mc;
IC[] _ic2452 = _ic;
Call(hearts_2093, V.Undef, t_2450, ((V)(2D)));
InvokeC(GetC(CARDS_2097, "maki", ref _ic2452[80]), "yum", ref _mc2453[780], t_2450);
return default;
}, 1, "love", true)), Lit(ref _sh[794], _ln[794], ((V)(125D)), ((V)(1D)), ((V)(0.7)), ((V)(1D)), ((V)("Blows on it (steam), slurps it up, his chopsticks bob happily.")), Fn((V _arrowThis2461, int _argc2454, V t_2460, V _a2457, V _a2458, V _a2459, V[] _rest2455) => {
MC[] _mc2462 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(t_2460, "to", ref _mc2462[781], ((V)(250D)), Lit(ref _sh[787], _ln[787], ((V)(0.6)), ((V)((-0.08))), ((V)(0.6))), ((V)("io"))), "to", ref _mc2462[782], ((V)(160D)), Lit(ref _sh[786], _ln[786], ((V)((-0.3))), ((V)(0.3)), ((V)(0.5))), ((V)("o"))), "e", ref _mc2462[783], ((V)("emit")), ((V)("steam")), ((V)("mouth")), ((V)(2D))), "to", ref _mc2462[784], ((V)(260D)), Lit(ref _sh[785], _ln[785], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis2470, int _argc2463, V t_2469, V _a2466, V _a2467, V _a2468, V[] _rest2464) => {
MC[] _mc2471 = _mc;
return InvokeC(InvokeC(t_2469, "to", ref _mc2471[785], ((V)(260D)), Lit(ref _sh[789], _ln[789], ((V)(1D))), ((V)("io"))), "to", ref _mc2471[786], ((V)(300D)), Lit(ref _sh[788], _ln[788], ((V)(0D))), ((V)("io")));
}, 1, "post", true), Fn((V _arrowThis2479, int _argc2472, V t_2478, V _a2475, V _a2476, V _a2477, V[] _rest2473) => {
MC[] _mc2480 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_2478, "to", ref _mc2480[787], ((V)(160D)), Lit(ref _sh[793], _ln[793], ((V)(1D)), ((V)(1D))), ((V)("io"))), "osc", ((V)(800D)), ((V)(3D)), Lit(ref _sh[791], _ln[791], ((V)(0.7))), Lit(ref _sh[792], _ln[792], ((V)((-0.2)))), ((V)("io"))), "to", ref _mc2480[788], ((V)(150D)), Lit(ref _sh[790], _ln[790], ((V)(0D))), ((V)("io"))), "e", ref _mc2480[789], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(2D)));
return default;
}, 1, "yum", true), Fn((V _arrowThis2488, int _argc2481, V t_2487, V _a2484, V _a2485, V _a2486, V[] _rest2482) => {
MC[] _mc2490 = _mc;
IC[] _ic2489 = _ic;
Call(hearts_2093, V.Undef, t_2487, ((V)(2D)));
InvokeC(GetC(CARDS_2097, "noodle", ref _ic2489[81]), "yum", ref _mc2490[790], t_2487);
return default;
}, 1, "love", true)), Lit(ref _sh[800], _ln[800], ((V)(0.7)), ((V)(150D)), ((V)(1D)), ((V)(1D)), ((V)(0.55)), ((V)(1D)), ((V)("Dainty little bites, savours it dreamily, poofs up fluffy when she likes it.")), Fn((V _arrowThis2498, int _argc2491, V t_2497, V _a2494, V _a2495, V _a2496, V[] _rest2492) => {
return Call(sniffF_2091, V.Undef, t_2497, ((V)(1D)));
}, 1, "pre", true), Fn((V _arrowThis2506, int _argc2499, V t_2505, V _a2502, V _a2503, V _a2504, V[] _rest2500) => {
MC[] _mc2507 = _mc;
return InvokeC(InvokeC(InvokeC(t_2505, "to", ref _mc2507[791], ((V)(300D)), Lit(ref _sh[796], _ln[796], ((V)(0.6)), ((V)(0.8))), ((V)("io"))), "wait", ref _mc2507[792], ((V)(250D))), "to", ref _mc2507[793], ((V)(250D)), Lit(ref _sh[795], _ln[795], ((V)(0D))), ((V)("io")));
}, 1, "post", true), Fn((V _arrowThis2515, int _argc2508, V t_2514, V _a2511, V _a2512, V _a2513, V[] _rest2509) => {
MC[] _mc2516 = _mc;
InvokeC(InvokeC(InvokeC(t_2514, "to", ref _mc2516[794], ((V)(300D)), Lit(ref _sh[798], _ln[798], ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("o"))), "e", ref _mc2516[795], ((V)("emit")), ((V)("floss")), ((V)("head")), ((V)(2D))), "to", ref _mc2516[796], ((V)(600D)), Lit(ref _sh[797], _ln[797], ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true), Fn((V _arrowThis2524, int _argc2517, V t_2523, V _a2520, V _a2521, V _a2522, V[] _rest2518) => {
MC[] _mc2525 = _mc;
IC[] _ic2526 = _ic;
Call(hearts_2093, V.Undef, t_2523, ((V)(2D)));
InvokeC(t_2523, "to", ref _mc2525[797], ((V)(300D)), Lit(ref _sh[799], _ln[799], ((V)(1D))), ((V)("io")));
InvokeC(GetC(CARDS_2097, "flossie", ref _ic2526[82]), "yum", ref _mc2525[798], t_2523);
return default;
}, 1, "love", true)));
Call(buildAll_2095, V.Undef, CARDS_2097);
return default;
}, 0, "boot", false)), V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
