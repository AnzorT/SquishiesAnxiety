// fruit-anims.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_fruit_anims_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(99);
_mc = NewMC(1090);
_sh = new Shape[1090];
_ln = new string[][] {
new string[] { "lf", "stw", "crf", "jig", "pol", "cv", "fz", "rl", "rig" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "kind", "r" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "pinjuice", "guac", "banjuice", "chjuice", "pljuice", "zest", "apjuice", "bljuice", "cocomilk", "fibre", "pearjuice", "arils", "mjuice", "rzjuice", "knock" },
new string[] { "pina", "avo", "berri", "lemmy", "kiwi", "melo", "peachy", "pitaya", "tutti", "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" },
new string[] { "KEYS", "OLD", "NEW", "JUICE" },
new string[] { "dur" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "__rel" },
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
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "T", "b", "s" },
new string[] { "pina", "avo", "berri", "lemmy", "kiwi", "melo", "peachy", "pitaya", "tutti", "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" },
new string[] { "hap", "smile", "open" },
new string[] { "tilt", "x", "armL", "armR" },
new string[] { "crw", "sq" },
new string[] { "crw", "sq" },
new string[] { "crs" },
new string[] { "crs" },
new string[] { "air", "fall" },
new string[] { "lx", "ly" },
new string[] { "crw", "sq" },
new string[] { "lift", "sq", "x" },
new string[] { "wide", "open", "mw", "crw", "sq", "lift" },
new string[] { "armL", "armR", "lx", "ly", "x", "wide", "open", "mw", "hap", "smile" },
new string[] { "crw", "crs" },
new string[] { "armL", "armR", "crs" },
new string[] { "sq", "crw", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "crw", "hap", "smile", "open" },
new string[] { "sq", "armL", "armR", "smile", "open" },
new string[] { "armL", "armR", "ly", "hap", "smile" },
new string[] { "crs", "crw" },
new string[] { "crs", "crw" },
new string[] { "crs", "crw" },
new string[] { "armL", "armR", "ly" },
new string[] { "tilt", "x" },
new string[] { "crw" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "prw" },
new string[] { "prw", "lfl" },
new string[] { "prw", "lfl" },
new string[] { "pp", "lfl" },
new string[] { "pp", "lfl" },
new string[] { "chain", "air", "fall" },
new string[] { "lsp" },
new string[] { "lsp" },
new string[] { "air", "fall" },
new string[] { "lsp" },
new string[] { "sq" },
new string[] { "wide", "open", "mw", "pp", "sq" },
new string[] { "prw" },
new string[] { "prw" },
new string[] { "armL", "armR", "ly", "pitch", "wide", "open", "mw", "hap", "smile" },
new string[] { "pp" },
new string[] { "armL", "armR" },
new string[] { "ly", "pitch" },
new string[] { "sq", "pp", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "pp", "hap", "smile", "open" },
new string[] { "sq", "armL", "armR", "smile", "open" },
new string[] { "pr" },
new string[] { "pr" },
new string[] { "armL", "armR", "ly", "pitch" },
new string[] { "lfl" },
new string[] { "lfl" },
new string[] { "armL", "armR", "ly", "pitch", "hap", "smile" },
new string[] { "pp" },
new string[] { "sq", "pp", "prw" },
new string[] { "k" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "lfl", "stw" },
new string[] { "lfl", "stw" },
new string[] { "chain", "air", "fall" },
new string[] { "lsp", "lfl" },
new string[] { "lsp", "lfl" },
new string[] { "air", "fall" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "lsp" },
new string[] { "lift", "sq" },
new string[] { "wide", "open", "mw", "lfl", "stw", "sq", "lift" },
new string[] { "ly", "wide", "open", "mw", "hap", "smile" },
new string[] { "ly" },
new string[] { "lfl", "stw", "sq" },
new string[] { "sq", "lfl", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "lfl", "stw", "hap", "smile", "open" },
new string[] { "sq", "lfl", "armL", "armR", "smile", "open" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "lsp" },
new string[] { "lsp", "hap", "smile" },
new string[] { "armL", "armR", "ly" },
new string[] { "lfl" },
new string[] { "lfl" },
new string[] { "lfl" },
new string[] { "armL", "armR", "ly" },
new string[] { "lfl" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "tilt" },
new string[] { "tilt", "lfl" },
new string[] { "tilt", "lfl" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "air", "fall", "ev" },
new string[] { "close", "mw", "puff", "sq" },
new string[] { "P", "head", "roll", "body", "env" },
new string[] { "lfl", "stw", "wide", "open", "mw", "hap", "smile" },
new string[] { "lift", "sq" },
new string[] { "close", "wide", "open", "mw", "puff", "lift", "sq", "lfl", "stw" },
new string[] { "sq", "close", "mw", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "close", "mw", "smile", "open" },
new string[] { "sq", "armL", "armR", "smile", "open" },
new string[] { "close", "mw", "puff" },
new string[] { "lx", "hyaw" },
new string[] { "P", "head", "roll", "env" },
new string[] { "lfl" },
new string[] { "lfl" },
new string[] { "close", "mw", "puff", "lx", "hyaw", "hap", "smile" },
new string[] { "mw", "close" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "pitch", "footL", "footR" },
new string[] { "fzz" },
new string[] { "fzz" },
new string[] { "x", "pitch" },
new string[] { "wide", "open", "mw", "fzz", "sq" },
new string[] { "lx", "hyaw", "fzz", "wide", "open", "mw", "sq", "hap", "smile" },
new string[] { "lx", "hyaw" },
new string[] { "lx", "hyaw" },
new string[] { "sq", "fzz", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "fzz", "hap", "smile", "open" },
new string[] { "sq", "fzz", "armL", "armR", "smile", "open" },
new string[] { "fzz" },
new string[] { "fzz" },
new string[] { "hyaw", "pitch", "ly", "lx" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "hyaw", "pitch", "ly", "lx", "fzz", "hap", "smile" },
new string[] { "fzz" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "tilt", "x", "armL", "armR", "sdj" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "air", "fall", "ev" },
new string[] { "lift", "sq" },
new string[] { "wide", "open", "mw", "sdj", "sq", "lift" },
new string[] { "ly", "wide", "open", "mw", "hap", "smile" },
new string[] { "ly" },
new string[] { "sdj", "sq" },
new string[] { "sq", "sdj", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "sdj", "hap", "smile", "open" },
new string[] { "sq", "sdj", "armL", "armR", "smile", "open" },
new string[] { "puff", "open", "mw", "sq" },
new string[] { "puff", "open", "mw", "sq" },
new string[] { "puff", "sq" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "lx", "hyaw", "hap", "smile" },
new string[] { "lx", "hyaw" },
new string[] { "sdj" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "blush", "close" },
new string[] { "tilt", "x", "lfl" },
new string[] { "close" },
new string[] { "lfl" },
new string[] { "lfl" },
new string[] { "air", "fall" },
new string[] { "blush" },
new string[] { "blush" },
new string[] { "armL", "armR", "lfl", "sq", "wide", "open", "mw", "hap", "smile" },
new string[] { "armL", "armR", "blush" },
new string[] { "wide", "open", "mw", "lfl", "sq" },
new string[] { "sq", "blush", "close", "armL", "armR" },
new string[] { "sq" },
new string[] { "lfl", "blush", "armL", "armR", "smile" },
new string[] { "lfl" },
new string[] { "sq", "close", "smile" },
new string[] { "blush" },
new string[] { "lsp" },
new string[] { "lsp", "hap", "smile" },
new string[] { "armL", "close" },
new string[] { "hLy" },
new string[] { "hLy" },
new string[] { "armL", "close", "blush" },
new string[] { "blush", "close" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "wsp", "wfl" },
new string[] { "brf", "crw" },
new string[] { "brf", "crw" },
new string[] { "air", "fall" },
new string[] { "wsp", "wfl", "spk" },
new string[] { "spk" },
new string[] { "wide", "open", "mw", "brf", "crw", "wsp", "sq", "x" },
new string[] { "wide", "open", "mw", "hap", "smile" },
new string[] { "brf", "crw", "wsp", "sq", "x" },
new string[] { "sq", "brf", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "brf", "crw", "hap", "smile", "open" },
new string[] { "sq", "brf", "crw", "armL", "armR", "smile", "open" },
new string[] { "wsp", "wfl", "armL", "armR", "pitch", "close" },
new string[] { "wfl" },
new string[] { "wfl" },
new string[] { "wsp", "armL", "armR", "pitch", "close" },
new string[] { "spk" },
new string[] { "spk", "hap", "smile" },
new string[] { "brf", "wsp" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "lift", "wfl", "sq" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "wfl", "lift", "sq" },
new string[] { "cb" },
new string[] { "cb" },
new string[] { "fR" },
new string[] { "fR" },
new string[] { "wide", "open", "mw", "sq" },
new string[] { "armR", "wfl", "wide", "open", "mw", "sq", "hap", "smile" },
new string[] { "armR", "wfl" },
new string[] { "sq", "cb", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "cb", "hap", "smile", "open" },
new string[] { "sq", "armL", "armR", "smile", "open" },
new string[] { "wfl" },
new string[] { "wfl" },
new string[] { "ly", "pitch", "hap", "smile" },
new string[] { "fL" },
new string[] { "fL" },
new string[] { "ly", "pitch" },
new string[] { "cb", "wfl" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "cv", "tilt", "x", "armL", "armR" },
new string[] { "cv", "tilt", "x", "armL", "armR" },
new string[] { "cv", "tilt", "x", "armL", "armR" },
new string[] { "cv" },
new string[] { "cv" },
new string[] { "air", "fall" },
new string[] { "cv", "wide", "open", "mw", "hap", "smile" },
new string[] { "cv", "armL", "armR" },
new string[] { "lift", "sq" },
new string[] { "wide", "open", "mw", "cv", "lift", "sq", "armL", "armR" },
new string[] { "sq", "cv", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "cv", "hap", "smile", "open" },
new string[] { "sq", "armL", "armR", "smile", "open" },
new string[] { "cv", "sq", "tilt", "hap", "smile" },
new string[] { "cv", "lift", "sq", "armL", "armR", "close", "tilt" },
new string[] { "cv", "lift", "sq", "armL", "armR", "close" },
new string[] { "cv" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "stw", "lf" },
new string[] { "stw", "lf" },
new string[] { "chain", "air", "fall" },
new string[] { "stw", "lf" },
new string[] { "stw", "lf" },
new string[] { "air", "fall" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "lift", "sq" },
new string[] { "wide", "open", "mw", "lf", "sq", "lift" },
new string[] { "stw", "lf", "ly", "wide", "open", "mw", "hap", "smile" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "ly" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "lf", "hap", "smile", "open" },
new string[] { "sq", "lf", "armL", "armR", "smile", "open" },
new string[] { "armR", "ly", "pitch", "hap", "smile" },
new string[] { "stw", "lf" },
new string[] { "stw" },
new string[] { "stw", "lf" },
new string[] { "armR", "ly", "pitch" },
new string[] { "lf" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "lift", "sq", "armL", "armR" },
new string[] { "lf", "footR" },
new string[] { "sq" },
new string[] { "lift", "sq", "armL", "armR", "footR", "lf" },
new string[] { "pitch", "ly", "armL", "armR", "close" },
new string[] { "pitch", "ly", "armL", "armR", "close" },
new string[] { "sq" },
new string[] { "lift", "sq", "footL", "footR" },
new string[] { "wide", "open", "mw", "lf", "sq", "lift", "armL", "armR", "footL", "footR" },
new string[] { "armL", "armR", "ly", "pitch" },
new string[] { "hLx", "hRx", "pol" },
new string[] { "hLx", "hRx", "pol" },
new string[] { "armL", "armR", "ly", "pitch", "lf", "pol", "wide", "open", "mw", "hap", "smile" },
new string[] { "sq", "pol", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "lf", "hap", "smile", "open" },
new string[] { "pol" },
new string[] { "sq", "lf", "armL", "armR", "smile", "open" },
new string[] { "armR", "ly", "pitch" },
new string[] { "hRx", "hRy" },
new string[] { "hRx", "hRy", "pol" },
new string[] { "pol" },
new string[] { "armL", "armR", "tilt", "winkR" },
new string[] { "armL", "armR", "tilt", "winkR" },
new string[] { "armR", "ly", "pitch", "pol", "hap", "smile" },
new string[] { "lf", "pol" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "armL", "armR", "lf" },
new string[] { "armL", "armR", "lf" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "air", "fall", "ev" },
new string[] { "lift", "sq" },
new string[] { "wide", "open", "mw", "sq", "lift", "lf" },
new string[] { "lx", "lf", "wide", "open", "mw", "hap", "smile" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "sq" },
new string[] { "sq", "hap", "armL", "armR", "close" },
new string[] { "sq" },
new string[] { "sq", "lf", "close", "hap", "smile", "open" },
new string[] { "sq", "lf", "armL", "armR", "smile", "open" },
new string[] { "stw", "lf" },
new string[] { "stw" },
new string[] { "stw", "lf" },
new string[] { "pitch", "close", "puff", "hap", "smile" },
new string[] { "pitch", "close", "puff" },
new string[] { "lf", "close" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "chain", "air", "fall" },
new string[] { "tilt", "lf" },
new string[] { "wide", "open", "mw", "lf", "sq" },
new string[] { "ly", "pitch", "lf", "sq", "wide", "open", "mw", "hap", "smile" },
new string[] { "lx", "hyaw", "ly", "pitch" },
new string[] { "lx", "hyaw" },
new string[] { "lx", "hyaw" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "lf", "hap", "smile", "open" },
new string[] { "sq", "lf", "armL", "armR", "smile", "open" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "armL", "armR", "ly", "pitch", "hap", "smile" },
new string[] { "hLy", "hRy" },
new string[] { "hLy", "hRy" },
new string[] { "armL", "armR", "ly", "pitch" },
new string[] { "lf" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "rl", "x", "armL" },
new string[] { "rl", "x", "armR", "armL" },
new string[] { "rl", "x", "armR" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "air", "fall" },
new string[] { "wide", "open", "mw", "hap", "smile" },
new string[] { "x", "sq" },
new string[] { "sq" },
new string[] { "rl" },
new string[] { "rl", "x" },
new string[] { "wide", "open", "mw", "sq" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "crf", "hap", "smile", "open" },
new string[] { "sq", "crf", "armL", "armR", "smile", "open" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "lx", "hap", "smile" },
new string[] { "rl" },
new string[] { "rl", "x", "lx" },
new string[] { "rl" },
new string[] { "rl", "x", "lx" },
new string[] { "crf" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "armL", "armR" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "armL", "armR" },
new string[] { "tilt", "x", "lf" },
new string[] { "wide", "open", "mw", "fz", "lf", "sq" },
new string[] { "wide", "open", "mw", "hap", "smile" },
new string[] { "fz", "lf", "sq" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "fz", "hap", "smile", "open" },
new string[] { "sq", "fz", "armL", "armR", "smile", "open" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "armR", "hyaw" },
new string[] { "armR", "sq" },
new string[] { "armR", "sq" },
new string[] { "armR", "lx", "hyaw", "close", "hap", "smile" },
new string[] { "lx", "hyaw", "close" },
new string[] { "fz" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "tilt", "x", "armL" },
new string[] { "armL", "x" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "air", "fall" },
new string[] { "armL", "armR", "wide", "open", "mw", "hap", "smile" },
new string[] { "tilt" },
new string[] { "tilt", "x" },
new string[] { "tilt", "x" },
new string[] { "tilt", "x" },
new string[] { "tilt", "x" },
new string[] { "wide", "open", "mw", "armL", "armR" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "hap", "smile", "open", "lf" },
new string[] { "sq", "lf", "armL", "armR", "smile", "open" },
new string[] { "tilt", "x", "close", "wide" },
new string[] { "tilt", "x", "close" },
new string[] { "x", "wide", "hap", "smile" },
new string[] { "lf" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "pitch", "close", "armL", "armR" },
new string[] { "pitch", "close", "armL", "armR" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "crf" },
new string[] { "crf" },
new string[] { "wide", "open", "mw", "crf", "sq" },
new string[] { "armL", "armR", "ly", "sq", "wide", "open", "mw", "hap", "smile" },
new string[] { "stw" },
new string[] { "crf", "stw" },
new string[] { "armL", "armR", "ly" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "crf", "hap", "smile", "open" },
new string[] { "sq", "crf", "armL", "armR", "smile", "open" },
new string[] { "pitch", "close" },
new string[] { "pitch", "close", "hap", "smile" },
new string[] { "armL", "armR", "ly" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "armL", "armR", "ly" },
new string[] { "crf" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "tilt", "lean", "armL", "armR", "lf" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "tilt", "lean", "armL", "armR", "lf" },
new string[] { "ev" },
new string[] { "armR", "lean", "tilt", "lf", "wide", "open", "mw", "hap", "smile" },
new string[] { "armR", "lean", "tilt" },
new string[] { "wide", "open", "mw", "lf" },
new string[] { "sq", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "lf", "hap", "smile", "open" },
new string[] { "sq", "lf", "armL", "armR", "smile", "open" },
new string[] { "blush" },
new string[] { "lean", "tilt", "pitch", "close", "armL", "armR", "lf", "hap", "smile" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "lean", "tilt", "pitch", "close", "armL", "armR", "blush" },
new string[] { "lf", "blush" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "hap", "smile", "open" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "jig" },
new string[] { "armL", "armR", "stw" },
new string[] { "armL", "armR", "stw", "jig" },
new string[] { "lift", "sq" },
new string[] { "wide", "open", "mw", "jig", "sq", "lift" },
new string[] { "wide", "open", "mw", "hap", "smile" },
new string[] { "jig", "sq" },
new string[] { "sq", "jig", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "jig" },
new string[] { "sq", "jig", "hap", "smile", "open" },
new string[] { "sq", "armL", "armR", "smile", "open" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "armL", "armR", "close", "jig", "hap", "smile" },
new string[] { "hLx", "hRx", "jig" },
new string[] { "hLx", "hRx", "jig" },
new string[] { "armL", "armR", "close" },
new string[] { "jig" },
new string[] { "sq", "jig", "smile" },
new string[] { "k" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel" },
new string[] { "pina", "avo", "berri", "lemmy", "kiwi", "melo", "peachy", "pitaya", "tutti", "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" },
new string[] { "sq", "smile" },
new string[] { "dur", "k", "em" },
new string[] { "smile", "hap" },
new string[] { "cv", "tilt", "x", "armL", "armR", "footL", "footR" },
new string[] { "cv", "x", "lean" },
new string[] { "cv", "x", "lean" },
new string[] { "cv", "x", "lean" },
new string[] { "cv", "lift", "sq", "armL", "armR" },
new string[] { "cv", "lift", "sq", "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "cv" },
new string[] { "cv" },
new string[] { "cv", "sq", "armL", "armR", "footL", "footR" },
new string[] { "cv", "sq", "armL", "armR", "footL", "footR" },
new string[] { "cv", "tilt", "armR", "winkR" },
new string[] { "cv", "tilt", "armR", "winkR" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "stw", "lf" },
new string[] { "stw", "lf" },
new string[] { "chain", "air", "fall" },
new string[] { "sq" },
new string[] { "stw", "lift", "sq", "armL", "armR", "lf" },
new string[] { "stw" },
new string[] { "stw", "lift" },
new string[] { "stw" },
new string[] { "stw", "lift", "sq" },
new string[] { "stw" },
new string[] { "stw", "lf", "armL", "armR" },
new string[] { "lift", "sq" },
new string[] { "sq", "lift" },
new string[] { "sq", "x" },
new string[] { "armL", "armR" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "x", "armL", "armR" },
new string[] { "armL", "armR", "sq" },
new string[] { "lift", "sq" },
new string[] { "armL", "armR", "sq", "lift" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "armL", "armR", "lift", "sq", "close" },
new string[] { "armL", "armR", "lift", "sq", "close" },
new string[] { "sq", "lift", "armL", "armR", "pitch" },
new string[] { "sq", "armL", "armR", "pitch" },
new string[] { "sq", "lift", "armL", "armR", "pitch" },
new string[] { "armL", "armR", "footR", "lift", "lf" },
new string[] { "footR", "lift", "lf", "armL", "armR" },
new string[] { "pitch", "lean", "tilt", "armL", "armR", "footL", "stw" },
new string[] { "pitch", "lean", "tilt", "armL", "armR", "footL", "stw" },
new string[] { "lift" },
new string[] { "x", "footL", "footR" },
new string[] { "footL", "footR", "lift", "x" },
new string[] { "footL", "footR", "armL", "armR", "lf" },
new string[] { "footL", "footR", "armL", "armR", "lf" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall" },
new string[] { "pol", "armL", "armR" },
new string[] { "pol" },
new string[] { "pitch", "ly", "armR", "armL", "sq", "close" },
new string[] { "pitch", "ly", "armR", "armL", "sq", "close" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "sq", "footL", "footR" },
new string[] { "x", "armL", "armR" },
new string[] { "lf" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "tilt", "lf", "armL", "armR" },
new string[] { "stw", "lf" },
new string[] { "stw" },
new string[] { "stw", "lf" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "chain", "air", "fall", "ev" },
new string[] { "armL", "armR", "sq" },
new string[] { "lift", "sq" },
new string[] { "armL", "armR", "sq", "lift" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "lift", "tilt", "sq", "lf" },
new string[] { "sq" },
new string[] { "lift", "sq", "wide", "pitch" },
new string[] { "lift", "sq", "close", "wide", "pitch" },
new string[] { "lift", "sq" },
new string[] { "sq", "pitch", "close" },
new string[] { "lift", "tilt", "sq" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "sq", "footL", "footR" },
new string[] { "armR", "tilt", "winkR", "lf" },
new string[] { "armR", "tilt", "winkR", "lf" },
new string[] { "armL", "armR" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "rl", "x", "armL", "armR" },
new string[] { "rl" },
new string[] { "rl", "x" },
new string[] { "rl" },
new string[] { "rl", "x" },
new string[] { "rl", "stw" },
new string[] { "stw" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall" },
new string[] { "rl" },
new string[] { "stw", "crf", "armL", "armR" },
new string[] { "stw" },
new string[] { "stw", "crf", "armL", "armR" },
new string[] { "rl", "x", "pitch", "close" },
new string[] { "rl", "x", "pitch", "close" },
new string[] { "stretch" },
new string[] { "smile", "hap", "rig" },
new string[] { "armL", "armR" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "armL", "armR", "tilt" },
new string[] { "tilt", "x", "armL", "armR", "lf" },
new string[] { "fz", "wide" },
new string[] { "P", "head", "roll", "body", "env" },
new string[] { "fz", "wide" },
new string[] { "h", "ant", "up", "dn", "c", "arm", "st" },
new string[] { "armL", "armR" },
new string[] { "rl" },
new string[] { "rl", "x" },
new string[] { "rl" },
new string[] { "rl", "x", "armL", "armR" },
new string[] { "armR", "hyaw" },
new string[] { "armR", "sq" },
new string[] { "armR", "sq" },
new string[] { "lean", "close", "armL", "armR" },
new string[] { "lean", "close", "armL", "armR" },
new string[] { "armR", "hyaw" },
new string[] { "stretch", "soft" },
new string[] { "smile", "hap" },
new string[] { "tilt", "x", "armL", "armR" },
new string[] { "tilt", "x", "armL", "armR" },
new string[] { "tilt", "lean" },
new string[] { "tilt", "lean" },
new string[] { "tilt" },
new string[] { "tilt", "x", "wide", "armL", "armR" },
new string[] { "x", "wide", "armL", "armR" },
new string[] { "armL", "armR", "lf" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "tilt", "armL", "armR", "lf" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "tilt", "armR", "winkR" },
new string[] { "armR", "winkR" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "x", "tilt", "sq", "lift" },
new string[] { "armL", "armR" },
new string[] { "pitch", "close", "armL", "armR" },
new string[] { "pitch", "close", "armL", "armR" },
new string[] { "x", "tilt", "armL", "armR" },
new string[] { "stw", "crf" },
new string[] { "stw" },
new string[] { "stw", "crf" },
new string[] { "crf", "sq" },
new string[] { "crf", "sq" },
new string[] { "armR" },
new string[] { "armR" },
new string[] { "armR" },
new string[] { "armR" },
new string[] { "pitch", "close", "armL", "armR" },
new string[] { "pitch", "close", "armL", "armR" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "hyaw" },
new string[] { "x", "footL", "hyaw" },
new string[] { "x", "footR", "footL" },
new string[] { "x", "footL", "footR" },
new string[] { "x", "lean", "armL", "armR", "footL", "hyaw" },
new string[] { "x", "lean", "hyaw", "armL", "armR" },
new string[] { "lean", "tilt", "pitch", "armL", "armR", "close", "lf" },
new string[] { "lean", "tilt", "pitch", "armL", "armR", "close", "lf" },
new string[] { "stw", "lf" },
new string[] { "stw", "lf" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "armR", "armL", "tilt", "winkL" },
new string[] { "armR", "armL", "tilt", "winkL" },
new string[] { "stretch" },
new string[] { "smile", "hap", "jig" },
new string[] { "tilt", "x", "jig" },
new string[] { "tilt", "jig", "x" },
new string[] { "tilt", "jig", "x" },
new string[] { "armL", "armR" },
new string[] { "hLx", "hRx", "jig" },
new string[] { "hLx", "hRx", "jig" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR", "jig", "stw" },
new string[] { "armL", "armR", "jig", "stw" },
new string[] { "lift", "sq" },
new string[] { "sq", "lift", "jig" },
new string[] { "sq", "jig" },
new string[] { "jig" },
new string[] { "P", "head", "roll", "body", "env" },
new string[] { "jig" },
new string[] { "armL", "armR", "sq", "winkR" },
new string[] { "armL", "armR", "sq", "winkR" },
new string[] { "stretch" },
new string[] { "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" },
new string[] { "h", "ant", "up", "c", "arm", "ev" },
new string[] { "hap", "smile" },
new string[] { "hap", "smile" },
new string[] { "hap", "smile" },
new string[] { "cross", "ly" },
new string[] { "ly" },
new string[] { "crw" },
new string[] { "crs" },
new string[] { "crs", "crw" },
new string[] { "crs", "crw" },
new string[] { "tilt", "x" },
new string[] { "tilt", "crs" },
new string[] { "tilt", "x", "crs" },
new string[] { "part", "tick", "side" },
new string[] { "pp" },
new string[] { "prw" },
new string[] { "prw" },
new string[] { "pr" },
new string[] { "pr" },
new string[] { "lsp" },
new string[] { "lsp" },
new string[] { "lfl", "sq" },
new string[] { "lfl", "sq" },
new string[] { "part", "tick", "head" },
new string[] { "lfl", "stw" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "lfl", "sq" },
new string[] { "lfl", "stw", "sq" },
new string[] { "part", "tick", "head" },
new string[] { "close", "mw", "puff" },
new string[] { "close", "mw", "puff" },
new string[] { "close", "mw" },
new string[] { "P", "head", "roll", "env" },
new string[] { "hap", "smile" },
new string[] { "close", "mw", "hap", "smile" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "part", "nose", "belly" },
new string[] { "fzz" },
new string[] { "fzz" },
new string[] { "fzz" },
new string[] { "fzz" },
new string[] { "pitch" },
new string[] { "pitch" },
new string[] { "stw" },
new string[] { "pitch", "stw" },
new string[] { "part", "tick", "head" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "air", "fall" },
new string[] { "part", "tick", "foot" },
new string[] { "blush" },
new string[] { "lfl" },
new string[] { "blush", "lfl" },
new string[] { "blush", "lfl" },
new string[] { "blush" },
new string[] { "blush" },
new string[] { "part", "cheekX", "tick" },
new string[] { "brf", "wsp" },
new string[] { "wfl" },
new string[] { "wfl" },
new string[] { "wfl" },
new string[] { "wsp", "wfl" },
new string[] { "wsp", "wfl" },
new string[] { "crw", "spk", "sq" },
new string[] { "crw", "spk", "sq" },
new string[] { "part", "tick", "ear", "head" },
new string[] { "cb", "wfl" },
new string[] { "wfl" },
new string[] { "wfl" },
new string[] { "wfl" },
new string[] { "wfl" },
new string[] { "wfl" },
new string[] { "fL", "fR" },
new string[] { "part", "tick", "ear", "belly" },
new string[] { "cv" },
new string[] { "cv" },
new string[] { "cv" },
new string[] { "cv", "tilt" },
new string[] { "cv", "tilt" },
new string[] { "part", "tick", "side" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "stw", "lf" },
new string[] { "stw", "lf" },
new string[] { "stw", "lf" },
new string[] { "stw", "lf" },
new string[] { "stw" },
new string[] { "stw", "lf" },
new string[] { "part", "tick", "head" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "pol", "lf" },
new string[] { "pol", "lf" },
new string[] { "pol", "lf" },
new string[] { "stw", "lf" },
new string[] { "stw" },
new string[] { "stw", "lf" },
new string[] { "lift", "sq", "armL", "armR", "lf" },
new string[] { "spin" },
new string[] { "spin", "lf" },
new string[] { "lift", "sq", "armL", "armR" },
new string[] { "blush" },
new string[] { "part", "tick", "head", "foot", "cheekX" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "stw", "lf" },
new string[] { "stw" },
new string[] { "stw", "lf" },
new string[] { "part", "tick", "head" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "sq", "lf" },
new string[] { "sq", "lf" },
new string[] { "part", "tick", "head" },
new string[] { "crf" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "x" },
new string[] { "rl" },
new string[] { "rl", "x" },
new string[] { "part", "tick", "side", "foot" },
new string[] { "fz" },
new string[] { "fz" },
new string[] { "x" },
new string[] { "rl" },
new string[] { "rl", "x" },
new string[] { "lx", "hyaw", "close" },
new string[] { "lx", "hyaw", "close" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "fz" },
new string[] { "fz" },
new string[] { "fz" },
new string[] { "part", "foot", "head", "belly" },
new string[] { "tilt" },
new string[] { "tilt", "x", "armL", "armR" },
new string[] { "x", "armL", "armR" },
new string[] { "tilt" },
new string[] { "part", "side", "foot" },
new string[] { "crf" },
new string[] { "crf" },
new string[] { "stw", "crf" },
new string[] { "stw" },
new string[] { "stw", "crf" },
new string[] { "pitch", "close", "hap", "smile" },
new string[] { "pitch", "close", "hap", "smile" },
new string[] { "close" },
new string[] { "part", "head", "cheekX" },
new string[] { "lf", "stw" },
new string[] { "lf", "stw" },
new string[] { "lf", "tilt" },
new string[] { "lf", "tilt" },
new string[] { "lf", "tilt" },
new string[] { "blush" },
new string[] { "part", "tick", "cheekX" },
new string[] { "jig" },
new string[] { "jig" },
new string[] { "jig" },
new string[] { "jig" },
new string[] { "part", "tick" },
new string[] { "pina", "avo", "berri", "lemmy", "kiwi", "melo", "peachy", "pitaya", "tutti", "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "foot", "tail" },
new string[] { "ear", "hopBack", "lbl" },
new string[] { "ear", "head", "nose", "belly", "foot", "tail" },
new string[] { "ear", "hopBack", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "head", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "pina", "avo", "berri", "lemmy", "kiwi", "melo", "peachy", "pitaya", "tutti", "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" },
new string[] { "pina", "avo", "berri", "lemmy", "kiwi", "melo", "pitaya", "plummy", "coco", "perry", "grana" },
new string[] { "nose", "eye", "cheek", "side", "A", "b" },
new string[] { "head", "ear", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "belly", "foot", "tail" },
new string[] { "head", "ear", "belly", "foot", "tail" },
new string[] { "head", "ear", "nose", "belly", "foot", "tail" },
new string[] { "head", "ear", "belly", "foot", "tail" },
new string[] { "head", "ear", "belly", "foot", "tail" },
new string[] { "head", "ear", "cheek", "belly", "foot", "tail" },
new string[] { "head", "ear", "belly", "foot", "tail" },
new string[] { "head", "ear", "belly", "foot", "tail" },
new string[] { "head", "ear", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "belly", "foot", "tail" },
new string[] { "head", "ear", "cheek", "belly", "foot", "tail" },
new string[] { "head", "ear", "belly", "foot", "tail" },
new string[] { "head", "ear", "belly", "foot", "tail" },
new string[] { "head", "ear", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "belly", "foot", "tail" },
new string[] { "head", "ear", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "cheek", "belly", "foot", "tail" },
new string[] { "head", "ear", "cheek", "belly", "foot", "tail" },
new string[] { "head", "ear", "belly", "foot", "tail" },
new string[] { "pina", "avo", "berri", "lemmy", "kiwi", "melo", "peachy", "pitaya", "tutti", "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" },
new string[] { "nose", "eye", "cheek", "side" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "hap", "smile" },
new string[] { "tilt", "x" },
new string[] { "crw" },
new string[] { "crw" },
new string[] { "tilt", "x" },
new string[] { "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "armL", "armR" },
new string[] { "prw" },
new string[] { "prw" },
new string[] { "armL", "armR" },
new string[] { "lfl", "pp" },
new string[] { "lfl", "pp" },
new string[] { "savor", "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "lfl" },
new string[] { "lfl", "stw" },
new string[] { "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "close", "mw" },
new string[] { "close", "mw" },
new string[] { "close", "mw" },
new string[] { "P", "head", "roll", "env" },
new string[] { "close", "mw" },
new string[] { "lfl" },
new string[] { "lfl" },
new string[] { "chewMs", "chewN", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "pitch" },
new string[] { "pitch" },
new string[] { "fzz" },
new string[] { "fzz" },
new string[] { "fzz" },
new string[] { "fzz" },
new string[] { "chewMs", "chewN", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "puff", "open", "mw" },
new string[] { "puff", "open", "mw" },
new string[] { "puff" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "savor", "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "blush" },
new string[] { "close", "blush" },
new string[] { "close", "smile" },
new string[] { "blush" },
new string[] { "lsp" },
new string[] { "lsp", "blush" },
new string[] { "savor", "chewMs", "chewN", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "brf", "wsp" },
new string[] { "brf", "wsp" },
new string[] { "wsp", "wfl", "spk" },
new string[] { "wsp", "wfl", "spk" },
new string[] { "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "wfl", "lift" },
new string[] { "wfl", "lift" },
new string[] { "cb", "wfl" },
new string[] { "cb", "wfl" },
new string[] { "savor", "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "cv", "pitch" },
new string[] { "cv", "pitch" },
new string[] { "cv" },
new string[] { "cv" },
new string[] { "cv" },
new string[] { "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "stw", "lf" },
new string[] { "stw" },
new string[] { "stw", "lf" },
new string[] { "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "lift", "armL", "armR", "lf" },
new string[] { "spin" },
new string[] { "spin", "lf" },
new string[] { "lift", "armL", "armR" },
new string[] { "savor", "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "lf" },
new string[] { "spin" },
new string[] { "spin", "lf" },
new string[] { "chewMs", "chewN", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "armR" },
new string[] { "hRx" },
new string[] { "armR" },
new string[] { "lf", "sq" },
new string[] { "lf", "sq" },
new string[] { "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "armL", "armR" },
new string[] { "hLy", "hRy" },
new string[] { "armL", "armR" },
new string[] { "fz", "lf" },
new string[] { "fz", "lf" },
new string[] { "tilt", "x" },
new string[] { "savor", "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "savor", "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "pitch", "close", "htilt" },
new string[] { "pitch", "close", "htilt" },
new string[] { "crf" },
new string[] { "crf" },
new string[] { "savor", "chewMs", "chewN", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "close", "pitch" },
new string[] { "close", "pitch" },
new string[] { "close", "blush" },
new string[] { "close", "smile", "blush" },
new string[] { "lf", "stw", "tilt" },
new string[] { "lf", "stw", "tilt" },
new string[] { "savor", "chewMs", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "jig" },
new string[] { "jig" },
new string[] { "chewMs", "chewN", "crumbs", "open", "armsUp", "txt", "pre", "post", "yum" },
new string[] { "pina", "avo", "berri", "lemmy", "kiwi", "melo", "peachy", "pitaya", "tutti", "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc15 = _mc;
V CH_8 = default;
V OLD_9 = default;
V NEW_10 = default;
V KEYS_11 = default;
V drop_12 = default;
V preset_13 = default;
V JUICE_14 = default;
if (_self1.IsNullish) _self1 = GlobalV;
CH_8 = Lit(ref _sh[0], _ln[0], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
OLD_9 = Arr(((V)("pina")), ((V)("avo")), ((V)("berri")), ((V)("lemmy")), ((V)("kiwi")), ((V)("melo")), ((V)("peachy")), ((V)("pitaya")), ((V)("tutti")));
NEW_10 = Arr(((V)("nana")), ((V)("bing")), ((V)("plummy")), ((V)("clemmy")), ((V)("appy")), ((V)("blueby")), ((V)("coco")), ((V)("perry")), ((V)("grana")), ((V)("mangie")), ((V)("razzy")));
KEYS_11 = InvokeC(OLD_9, "concat", ref _mc15[0], NEW_10);
drop_12 = Fn((V _arrowThis24, int _argc16, V c_22, V x_23, V _a20, V _a21, V[] _rest17) => {
return Object_assign(Lit(ref _sh[1], _ln[1], ((V)(5D)), ((V)(22D)), ((V)((-20D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.8)), ((V)(1.3))), c_22, ((V)("drop"))), (x_23 is var _t25 && Truthy(_t25) ? _t25 : NewObj(0).V));
}, 2, "", true);
preset_13 = Fn((V _arrowThis33, int _argc26, V R_32, V _a29, V _a30, V _a31, V[] _rest27) => {
IC[] _ic35 = _ic;
V P_34 = default;
P_34 = GetC(R_32, "PRE", ref _ic35[0]);
if (Truthy(((!(Truthy(P_34)) ? V.True : V.False) is var _t36 && Truthy(_t36) ? _t36 : GetC(P_34, "zest", ref _ic35[1])))) {
return default;
}
Object_assign(P_34, Lit(ref _sh[7], _ln[7], Call(drop_12, V.Undef, Arr(((V)("#ffd84a")), ((V)("#fff3a0")), ((V)("#f2b81c")))), Call(drop_12, V.Undef, Arr(((V)("#a8d86a")), ((V)("#d6f0a0")), ((V)("#6aa83a"))), Lit(ref _sh[2], _ln[2], ((V)("dot")), Arr(((V)(0.7)), ((V)(1.2))))), Call(drop_12, V.Undef, Arr(((V)("#fff3a0")), ((V)("#ffe14a")), ((V)("#f2c41c")))), Call(drop_12, V.Undef, Arr(((V)("#e3263a")), ((V)("#ff6a7a")), ((V)("#9c0f26")))), Call(drop_12, V.Undef, Arr(((V)("#8e2a6e")), ((V)("#d070b0")), ((V)("#5a1050")))), Lit(ref _sh[3], _ln[3], ((V)(6D)), ((V)(28D)), ((V)((-18D))), ((V)(50D)), ((V)(700D)), Arr(((V)(0.45)), ((V)(0.8))), Arr(((V)("#ff9a26")), ((V)("#ffd9a0")), ((V)("#ffb84a")), ((V)("#ffffff"))), ((V)("dot"))), Call(drop_12, V.Undef, Arr(((V)("#b8f070")), ((V)("#e8ffb0")), ((V)("#8ed84a")))), Call(drop_12, V.Undef, Arr(((V)("#5866d6")), ((V)("#9aa6ff")), ((V)("#2a3482")))), Call(drop_12, V.Undef, Arr(((V)("#ffffff")), ((V)("#f4efe6")), ((V)("#fffaf0")))), Lit(ref _sh[4], _ln[4], ((V)(4D)), ((V)(18D)), ((V)((-14D))), ((V)(70D)), ((V)(900D)), Arr(((V)(0.5)), ((V)(0.8))), Arr(((V)("#5a3820")), ((V)("#8a5a30")), ((V)("#3e2614"))), ((V)("seed"))), Call(drop_12, V.Undef, Arr(((V)("#e8f59a")), ((V)("#c6de4a")), ((V)("#fffbd0")))), Lit(ref _sh[5], _ln[5], ((V)(6D)), ((V)(24D)), ((V)((-24D))), ((V)(90D)), ((V)(900D)), Arr(((V)(0.8)), ((V)(1.1))), Arr(((V)("#d42a3a")), ((V)("#ff6a7a")), ((V)("#a8102a"))), ((V)("seed"))), Call(drop_12, V.Undef, Arr(((V)("#ffa83a")), ((V)("#ffd27a")), ((V)("#e45a2a")))), Call(drop_12, V.Undef, Arr(((V)("#ec3a6c")), ((V)("#ff8fb0")), ((V)("#a81846")))), Lit(ref _sh[6], _ln[6], ((V)(1D)), ((V)(6D)), ((V)((-12D))), ((V)((-2D))), ((V)(1100D)), Arr(((V)(1D)), ((V)(1D))), Arr(((V)("#8a5a30")), ((V)("#5a3820"))), ((V)("note")))));
return default;
}, 1, "", true);
JUICE_14 = Lit(ref _sh[8], _ln[8], ((V)("pinjuice")), ((V)("guac")), ((V)("juice")), ((V)("lemjuice")), ((V)("kiwijuice")), ((V)("melojuice")), ((V)("peachjuice")), ((V)("pitjuice")), ((V)("fruitjuice")), ((V)("banjuice")), ((V)("chjuice")), ((V)("pljuice")), ((V)("zest")), ((V)("apjuice")), ((V)("bljuice")), ((V)("cocomilk")), ((V)("pearjuice")), ((V)("arils")), ((V)("mjuice")), ((V)("rzjuice")));
Call(Named(boot_68 => Fn((V _self37, int _argc38, V _a40, V _a41, V _a42, V _a43, V[] _rest39) => {
MC[] _mc78 = _mc;
IC[] _ic67 = _ic;
V R_44 = default;
V TL_45 = default;
V hand_46 = default;
V both_47 = default;
V o_48 = default;
V NOHANDS_49 = default;
V jump_50 = default;
V shake_51 = default;
V swing_52 = default;
V steps_53 = default;
V jelly_54 = default;
V land_55 = default;
V install_56 = default;
V natF_57 = default;
V loopN_58 = default;
V hopC_59 = default;
V J_60 = default;
V sparkle_61 = default;
V relK_62 = default;
V spinR_63 = default;
V CARDS_64 = default;
V MOVES_65 = default;
V DANCES_66 = default;
if (_self37.IsNullish) _self37 = GlobalV;
R_44 = GetC(GV("window", ref _ic67[2]), "RiveRig", ref _ic67[3]);
if (((((!(Truthy(R_44)) || !(Truthy(GetC(R_44, "PETLIB", ref _ic67[4])))) || !(Truthy(GetC(GetC(R_44, "PETLIB", ref _ic67[5]), "install", ref _ic67[6])))) || !(Truthy(GetC(R_44, "SOFT", ref _ic67[7])))) || !(Truthy(GetC(R_44, "SNACKLIB", ref _ic67[8]))))) {
Call(GV("setTimeout", ref _ic67[9]), V.Undef, boot_68.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_44, "fruitV", ref _ic67[10]))) {
return default;
}
SetC(R_44, "fruitV", ((V)(1D)), ref _ic67[11]);
InvokeC(Object_keys(CH_8), "forEach", ref _mc78[1], Fn((V _arrowThis76, int _argc69, V k_75, V _a72, V _a73, V _a74, V[] _rest70) => {
IC[] _ic77 = _ic;
if (GetK(GetC(R_44, "REST", ref _ic77[12]), k_75).IsNullish) {
SetK(GetC(R_44, "REST", ref _ic77[13]), k_75, ((V)(0D)));
}
return default;
}, 1, "", true));
Call(preset_13, V.Undef, R_44);
SetC(R_44, "FRUITLIB", Lit(ref _sh[9], _ln[9], KEYS_11, OLD_9, NEW_10, JUICE_14), ref _ic67[14]);
{ V _t79 = GetC(R_44, "PETLIB", ref _ic67[15]);
if (_t79.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t79));
{ V _t80 = Get(_t79, "TL");
TL_45 = _t80; }
{ V _t81 = Get(_t79, "hand");
hand_46 = _t81; }
{ V _t82 = Get(_t79, "both");
both_47 = _t82; }
{ V _t83 = Get(_t79, "o");
o_48 = _t83; }
{ V _t84 = Get(_t79, "NOHANDS");
NOHANDS_49 = _t84; }
{ V _t85 = Get(_t79, "jump");
jump_50 = _t85; }
{ V _t86 = Get(_t79, "shake");
shake_51 = _t86; }
{ V _t87 = Get(_t79, "swing");
swing_52 = _t87; }
{ V _t88 = Get(_t79, "steps");
steps_53 = _t88; }
{ V _t89 = Get(_t79, "jelly");
jelly_54 = _t89; }
{ V _t90 = Get(_t79, "land");
land_55 = _t90; }
{ V _t91 = Get(_t79, "install");
install_56 = _t91; } }
natF_57 = GetC(GetC(R_44, "SNACKLIB", ref _ic67[16]), "natF", ref _ic67[17]);
InvokeC(KEYS_11, "forEach", ref _mc78[3], Fn((V _arrowThis99, int _argc92, V k_98, V _a95, V _a96, V _a97, V[] _rest93) => {
MC[] _mc101 = _mc;
IC[] _ic100 = _ic;
return InvokeC(GetC(R_44, "SOFT", ref _ic100[18]), "add", ref _mc101[2], k_98);
}, 1, "", true));
if (Truthy(GetC(GetC(R_44, "SNACKLIB", ref _ic67[19]), "KEYS", ref _ic67[20]))) {
InvokeC(KEYS_11, "forEach", ref _mc78[6], Fn((V _arrowThis109, int _argc102, V k_108, V _a105, V _a106, V _a107, V[] _rest103) => {
MC[] _mc111 = _mc;
IC[] _ic110 = _ic;
if (!(Truthy(InvokeC(GetC(GetC(R_44, "SNACKLIB", ref _ic110[21]), "KEYS", ref _ic110[22]), "includes", ref _mc111[4], k_108)))) {
PushC(GetC(GetC(R_44, "SNACKLIB", ref _ic110[23]), "KEYS", ref _ic110[24]), ref _mc111[5], k_108);
}
return default;
}, 1, "", true));
}
loopN_58 = Fn((V _arrowThis120, int _argc112, V t_118, V n_119, V _a116, V _a117, V[] _rest113) => {
MC[] _mc121 = _mc;
IC[] _ic122 = _ic;
return Object_assign(InvokeC(t_118, "loop", ref _mc121[7]), Lit(ref _sh[10], _ln[10], ((V)((ToNum(GetC(t_118, "t", ref _ic122[25])) * ToNum((n_119 is var _t123 && Truthy(_t123) ? _t123 : ((V)(3D)))))))));
}, 2, "", true);
hopC_59 = Fn((V _arrowThis133, int _argc124, V t_130, V h_131, V x_132, V _a129, V[] _rest125) => {
return Call(jump_50, V.Undef, t_130, Call(o_48, V.Undef, Lit(ref _sh[11], _ln[11], (h_131 is var _t134 && Truthy(_t134) ? _t134 : ((V)(7D))), ((V)(150D)), ((V)(210D)), ((V)(0.16)), ((V)(46D))), (x_132 is var _t135 && Truthy(_t135) ? _t135 : NewObj(0).V)));
}, 3, "", true);
J_60 = Fn((V _arrowThis146, int _argc136, V t_142, V k_143, V w_144, V n_145, V[] _rest137) => {
MC[] _mc149 = _mc;
return InvokeC(t_142, "e", ref _mc149[8], ((V)("emit")), GetK(JUICE_14, k_143), (w_144 is var _t147 && Truthy(_t147) ? _t147 : ((V)("head"))), (n_145 is var _t148 && Truthy(_t148) ? _t148 : ((V)(3D))));
}, 4, "", true);
sparkle_61 = Fn((V _arrowThis158, int _argc150, V t_156, V n_157, V _a154, V _a155, V[] _rest151) => {
MC[] _mc160 = _mc;
return InvokeC(t_156, "e", ref _mc160[9], ((V)("emit")), ((V)("spark")), ((V)("head")), (n_157 is var _t159 && Truthy(_t159) ? _t159 : ((V)(2D))));
}, 2, "", true);
relK_62 = Fn((V _arrowThis171, int _argc161, V ch_167, V a_168, V em_169, V x_170, V[] _rest162) => {
return Lit(ref _sh[12], _ln[12], Arr(ch_167, a_168, em_169, x_170));
}, 4, "", true);
spinR_63 = Fn((V _arrowThis182, int _argc172, V t_178, V dur_179, V deg_180, V x_181, V[] _rest173) => {
MC[] _mc186 = _mc;
IC[] _ic184 = _ic;
V a_183 = default;
a_183 = GetC(t_178, "t", ref _ic184[26]);
InvokeC(InvokeC(t_178, "to", ref _mc186[10], dur_179, Call(o_48, V.Undef, Lit(ref _sh[14], _ln[14], deg_180), (x_181 is var _t185 && Truthy(_t185) ? _t185 : NewObj(0).V)), ((V)("io"))), "to", ref _mc186[11], ((V)(1D)), Lit(ref _sh[13], _ln[13], ((V)(0D))), ((V)("l")));
return a_183;
return default;
}, 4, "", true);
CARDS_64 = Lit(ref _sh[35], _ln[35], Lit(ref _sh[15], _ln[15], ((V)(0.95)), ((V)(1.1)), ((V)(1.25))), Lit(ref _sh[16], _ln[16], ((V)(1.05)), ((V)(1.1)), ((V)(1D))), Lit(ref _sh[17], _ln[17], ((V)(0.9)), ((V)(1.2)), ((V)(1.05))), Lit(ref _sh[18], _ln[18], ((V)(0.85)), ((V)(0.95)), ((V)(1D))), Lit(ref _sh[19], _ln[19], ((V)(0.85)), ((V)(1.05)), ((V)(0.95))), Lit(ref _sh[20], _ln[20], ((V)(1.1)), ((V)(1.15)), ((V)(1.15))), Lit(ref _sh[21], _ln[21], ((V)(1.1)), ((V)(1.15)), ((V)(1.1))), Lit(ref _sh[22], _ln[22], ((V)(0.9)), ((V)(1.05)), ((V)(1.1))), Lit(ref _sh[23], _ln[23], ((V)(1.05)), ((V)(1D)), ((V)(1.15))), Lit(ref _sh[24], _ln[24], ((V)(1.05)), ((V)(1D)), ((V)(1.3))), Lit(ref _sh[25], _ln[25], ((V)(0.9)), ((V)(1.25)), ((V)(1D))), Lit(ref _sh[26], _ln[26], ((V)(1.1)), ((V)(0.95)), ((V)(1.15))), Lit(ref _sh[27], _ln[27], ((V)(0.85)), ((V)(1.1)), ((V)(1D))), Lit(ref _sh[28], _ln[28], ((V)(1D)), ((V)(1.05)), ((V)(1D))), Lit(ref _sh[29], _ln[29], ((V)(0.95)), ((V)(1.2)), ((V)(1.05))), Lit(ref _sh[30], _ln[30], ((V)(1.1)), ((V)(0.85)), ((V)(1.1))), Lit(ref _sh[31], _ln[31], ((V)(1.1)), ((V)(1D)), ((V)(1.25))), Lit(ref _sh[32], _ln[32], ((V)(1.15)), ((V)(0.95)), ((V)(0.95))), Lit(ref _sh[33], _ln[33], ((V)(1.05)), ((V)(1.1)), ((V)(1.2))), Lit(ref _sh[34], _ln[34], ((V)(0.9)), ((V)(1.2)), ((V)(1.05))));
MOVES_65 = Lit(ref _sh[528], _ln[528], Lit(ref _sh[61], _ln[61], Arr(Call(Fn((V _arrowThis193, int _argc187, V _a189, V _a190, V _a191, V _a192, V[] _rest188) => {
MC[] _mc195 = _mc;
V t_194 = default;
t_194 = Call(TL_45, V.Undef, Lit(ref _sh[36], _ln[36], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
Call(swing_52, V.Undef, t_194, ((V)(1400D)), ((V)(3D)), Lit(ref _sh[37], _ln[37], ((V)(6D)), ((V)(2D)), ((V)(30D)), ((V)((-20D)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_194, "to", ref _mc195[12], ((V)(160D)), Lit(ref _sh[39], _ln[39], ((V)(1D)), ((V)((-0.05)))), ((V)("o"))), "e", ref _mc195[13], ((V)("emit")), ((V)("pinjuice")), ((V)("head")), ((V)(2D))), "to", ref _mc195[14], ((V)(360D)), Lit(ref _sh[38], _ln[38], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(hopC_59, V.Undef, t_194, ((V)(7D)), Lit(ref _sh[42], _ln[42], Lit(ref _sh[40], _ln[40], ((V)(0.5))), Lit(ref _sh[41], _ln[41], ((V)(0D)))));
return Call(loopN_58, V.Undef, InvokeC(t_194, "rest", ref _mc195[15], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("A happy hula sway, his crown pops open, then a hop that whirls his crown."))), Arr(Call(Fn((V _arrowThis202, int _argc196, V _a198, V _a199, V _a200, V _a201, V[] _rest197) => {
MC[] _mc204 = _mc;
V t_203 = default;
t_203 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_203, "wait", ref _mc204[16], ((V)(150D))), "to", ref _mc204[17], ((V)(80D)), Lit(ref _sh[46], _ln[46], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(1.3)), ((V)((-0.08))), ((V)(2D))), ((V)("o"))), "to", ref _mc204[18], ((V)(300D)), Lit(ref _sh[45], _ln[45], ((V)(0D)), ((V)(0.04)), ((V)((-2D)))), ((V)("i"))), "to", ref _mc204[19], ((V)(500D)), Lit(ref _sh[44], _ln[44], ((V)(0.6)), ((V)(0D))), ((V)("io"))), "to", ref _mc204[20], ((V)(320D)), Lit(ref _sh[43], _ln[43], ((V)(0.8)), ((V)((-0.8)))), ((V)("io"))), "wait", ref _mc204[21], ((V)(200D)));
InvokeC(InvokeC(InvokeC(t_203, "to", ref _mc204[22], ((V)(320D)), Lit(ref _sh[49], _ln[49], ((V)(150D)), ((V)(150D)), ((V)(0.4))), ((V)("io"))), "to", ref _mc204[23], ((V)(300D)), Lit(ref _sh[48], _ln[48], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc204[24], ((V)(300D)), Call(o_48, V.Undef, NOHANDS_49, Lit(ref _sh[47], _ln[47], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D)))), ((V)("io")));
return InvokeC(InvokeC(t_203, "rest", ref _mc204[25], ((V)(400D))), "done", ref _mc204[26]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("His crown leaves shoot up like hair standing on end - he looks up and pats them back down."))), Arr(Call(Fn((V _arrowThis211, int _argc205, V _a207, V _a208, V _a209, V _a210, V[] _rest206) => {
MC[] _mc213 = _mc;
V t_212 = default;
t_212 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_212, "to", ref _mc213[27], ((V)(150D)), Lit(ref _sh[51], _ln[51], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc213[28], ((V)(375D)), Lit(ref _sh[50], _ln[50], ((V)(0.26)), ((V)(0.9)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc213[29], ((V)("emit")), ((V)("pinjuice")), ((V)("head")), ((V)(3D))), "wait", ref _mc213[30], ((V)(220D)));
InvokeC(t_212, "to", ref _mc213[31], ((V)(130D)), Lit(ref _sh[52], _ln[52], ((V)((-0.15))), ((V)((-0.3))), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
Call(jelly_54, V.Undef, t_212, ((V)(0.6)), ((V)(3D)), ((V)(280D)), ((V)("crw")));
Call(jelly_54, V.Undef, t_212, ((V)(0.07)), ((V)(2D)), ((V)(240D)));
InvokeC(t_212, "to", ref _mc213[32], ((V)(220D)), Lit(ref _sh[53], _ln[53], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_212);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed, his crown flares out with a squirt of juice, then he springs back and it wobbles."))), Arr(Call(Fn((V _arrowThis220, int _argc214, V _a216, V _a217, V _a218, V _a219, V[] _rest215) => {
MC[] _mc222 = _mc;
V t_221 = default;
t_221 = Call(TL_45, V.Undef);
InvokeC(InvokeC(Invoke(InvokeC(t_221, "to", ref _mc222[33], ((V)(320D)), Lit(ref _sh[58], _ln[58], ((V)(150D)), ((V)(150D)), ((V)((-0.8)))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[56], _ln[56], ((V)(0.4)), ((V)(0.4))), Lit(ref _sh[57], _ln[57], ((V)((-0.2))), ((V)(0.1))), ((V)("io"))), "to", ref _mc222[34], ((V)(300D)), Lit(ref _sh[55], _ln[55], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc222[35], ((V)(300D)), Lit(ref _sh[54], _ln[54], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(swing_52, V.Undef, t_221, ((V)(1200D)), ((V)(3D)), Lit(ref _sh[59], _ln[59], ((V)(5D)), ((V)(1.5))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_221, "wait", ref _mc222[36], ((V)(200D))), "rest", ref _mc222[37], ((V)(450D))), "done", ref _mc222[38]);
return default;
}, 0, "", true), V.Undef), ((V)("Crown fluff")), ((V)("Reaches up and fluffs his crown leaves like a hairdo, then a little hula sway."))), Lit(ref _sh[60], _ln[60], ((V)(0.6))), Call(relK_62, V.Undef, ((V)("crw")), ((V)(0.6)), Arr(((V)("pinjuice")), ((V)("head")), ((V)(3D))))), Lit(ref _sh[94], _ln[94], Arr(Call(Fn((V _arrowThis229, int _argc223, V _a225, V _a226, V _a227, V _a228, V[] _rest224) => {
MC[] _mc231 = _mc;
V t_230 = default;
t_230 = Call(TL_45, V.Undef, Lit(ref _sh[62], _ln[62], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(InvokeC(t_230, "to", ref _mc231[39], ((V)(240D)), Lit(ref _sh[65], _ln[65], ((V)(1D)), ((V)(0.6))), ((V)("io"))), "to", ref _mc231[40], ((V)(240D)), Lit(ref _sh[64], _ln[64], ((V)((-0.6))), ((V)(0D))), ((V)("io"))), "to", ref _mc231[41], ((V)(200D)), Lit(ref _sh[63], _ln[63], ((V)(0D))), ((V)("io")));
Call(hopC_59, V.Undef, t_230, ((V)(7D)), Lit(ref _sh[68], _ln[68], (true ? V.True : V.False), Lit(ref _sh[66], _ln[66], ((V)(0.4)), ((V)(0.8))), Lit(ref _sh[67], _ln[67], ((V)(0D)), ((V)(0D)))));
Call(land_55, V.Undef, t_230, ((V)(0.06)), ((V)(2D)), ((V)(220D)));
Call(hopC_59, V.Undef, t_230, ((V)(8D)), Lit(ref _sh[71], _ln[71], Lit(ref _sh[69], _ln[69], ((V)(0.5))), Lit(ref _sh[70], _ln[70], ((V)(1D)))));
InvokeC(t_230, "to", ref _mc231[42], ((V)(1D)), Lit(ref _sh[72], _ln[72], ((V)(0D))), ((V)("l")));
return Call(loopN_58, V.Undef, InvokeC(t_230, "rest", ref _mc231[43], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("His pit wiggles in his belly, two hops - the pit bobs out and his leaves spin."))), Arr(Call(Fn((V _arrowThis238, int _argc232, V _a234, V _a235, V _a236, V _a237, V[] _rest233) => {
MC[] _mc240 = _mc;
V t_239 = default;
t_239 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(t_239, "wait", ref _mc240[44], ((V)(150D))), "to", ref _mc240[45], ((V)(80D)), Lit(ref _sh[74], _ln[74], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(1D)), ((V)((-0.08)))), ((V)("o"))), "to", ref _mc240[46], ((V)(250D)), Lit(ref _sh[73], _ln[73], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_239, "to", ref _mc240[47], ((V)(300D)), Lit(ref _sh[80], _ln[80], ((V)(0.9)), ((V)((-0.12)))), ((V)("io"))), "wait", ref _mc240[48], ((V)(250D))), "to", ref _mc240[49], ((V)(340D)), Call(o_48, V.Undef, Call(both_47, V.Undef, ((V)(6D)), ((V)(8D))), Lit(ref _sh[79], _ln[79], ((V)(22D)), ((V)(22D)))), ((V)("io"))), "to", ref _mc240[50], ((V)(260D)), Lit(ref _sh[78], _ln[78], ((V)(0D))), ((V)("i"))), "e", ref _mc240[51], ((V)("emit")), ((V)("guac")), ((V)("body")), ((V)(2D))), "to", ref _mc240[52], ((V)(320D)), Call(o_48, V.Undef, NOHANDS_49, Lit(ref _sh[77], _ln[77], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D)))), ((V)("io"))), "to", ref _mc240[53], ((V)(200D)), Lit(ref _sh[76], _ln[76], ((V)(0.6))), ((V)("io"))), "to", ref _mc240[54], ((V)(200D)), Lit(ref _sh[75], _ln[75], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_239, "rest", ref _mc240[55], ((V)(400D))), "done", ref _mc240[56]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("His pit pops out of his belly - he stares at it and pushes it back in with both paws."))), Arr(Call(Fn((V _arrowThis247, int _argc241, V _a243, V _a244, V _a245, V _a246, V[] _rest242) => {
MC[] _mc249 = _mc;
V t_248 = default;
t_248 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(t_248, "to", ref _mc249[57], ((V)(150D)), Lit(ref _sh[82], _ln[82], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc249[58], ((V)(375D)), Lit(ref _sh[81], _ln[81], ((V)(0.26)), ((V)(0.7)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "wait", ref _mc249[59], ((V)(220D)));
InvokeC(InvokeC(t_248, "to", ref _mc249[60], ((V)(130D)), Lit(ref _sh[83], _ln[83], ((V)((-0.15))), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "e", ref _mc249[61], ((V)("emit")), ((V)("guac")), ((V)("body")), ((V)(3D)));
Call(jelly_54, V.Undef, t_248, ((V)(0.8)), ((V)(3D)), ((V)(300D)), ((V)("prw")));
InvokeC(t_248, "to", ref _mc249[62], ((V)(220D)), Lit(ref _sh[84], _ln[84], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_248);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed, his pit squeezes out a little - he springs back and it wobbles in its socket."))), Arr(Call(Fn((V _arrowThis256, int _argc250, V _a252, V _a253, V _a254, V _a255, V[] _rest251) => {
MC[] _mc258 = _mc;
V t_257 = default;
t_257 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(t_257, "to", ref _mc258[63], ((V)(320D)), Call(o_48, V.Undef, Call(both_47, V.Undef, ((V)(6D)), ((V)(8D))), Lit(ref _sh[87], _ln[87], ((V)(22D)), ((V)(22D)), ((V)(0.8)), ((V)((-0.1))))), ((V)("io"))), "to", ref _mc258[64], ((V)(1400D)), Lit(ref _sh[86], _ln[86], ((V)(1D))), ((V)("io"))), "to", ref _mc258[65], ((V)(1D)), Lit(ref _sh[85], _ln[85], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(InvokeC(InvokeC(t_257, "to", ref _mc258[66], ((V)(300D)), Call(o_48, V.Undef, NOHANDS_49, Lit(ref _sh[90], _ln[90], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))), ((V)("io"))), "e", ref _mc258[67], ((V)("emit")), ((V)("spark")), ((V)("body")), ((V)(2D))), "to", ref _mc258[68], ((V)(300D)), Lit(ref _sh[89], _ln[89], ((V)(0.7))), ((V)("io"))), "to", ref _mc258[69], ((V)(300D)), Lit(ref _sh[88], _ln[88], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_257, "wait", ref _mc258[70], ((V)(200D))), "rest", ref _mc258[71], ((V)(450D))), "done", ref _mc258[72]);
return default;
}, 0, "", true), V.Undef), ((V)("Pit polish")), ((V)("Rubs his pit with both paws so it rolls round and shines, then a proud leaf flap."))), Lit(ref _sh[91], _ln[91], ((V)(0.4))), Call(relK_62, V.Undef, ((V)("prw")), ((V)(1D)), Arr(((V)("guac")), ((V)("body")), ((V)(2D))), Lit(ref _sh[93], _ln[93], Lit(ref _sh[92], _ln[92], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.07)), ((V)("io"))), Arr(((V)(410D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.4))), Arr(((V)(150D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(1D)), ((V)("o"))), Arr(((V)(450D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io")))))))), Lit(ref _sh[124], _ln[124], Arr(Call(Fn((V _arrowThis265, int _argc259, V _a261, V _a262, V _a263, V _a264, V[] _rest260) => {
MC[] _mc267 = _mc;
V t_266 = default;
t_266 = Call(TL_45, V.Undef, Lit(ref _sh[95], _ln[95], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
Call(hopC_59, V.Undef, t_266, ((V)(7D)), Lit(ref _sh[98], _ln[98], (true ? V.True : V.False), Lit(ref _sh[96], _ln[96], ((V)(0.8)), ((V)(0.6))), Lit(ref _sh[97], _ln[97], ((V)(0D)), ((V)(0D)))));
Call(land_55, V.Undef, t_266, ((V)(0.06)), ((V)(2D)), ((V)(220D)));
Call(hopC_59, V.Undef, t_266, ((V)(8D)), Lit(ref _sh[101], _ln[101], Lit(ref _sh[99], _ln[99], ((V)(0.5)), ((V)(0.6))), Lit(ref _sh[100], _ln[100], ((V)(1D)), ((V)(0D)))));
InvokeC(InvokeC(InvokeC(InvokeC(t_266, "to", ref _mc267[73], ((V)(1D)), Lit(ref _sh[104], _ln[104], ((V)(0D))), ((V)("l"))), "to", ref _mc267[74], ((V)(160D)), Lit(ref _sh[103], _ln[103], ((V)((-0.05)))), ((V)("o"))), "e", ref _mc267[75], ((V)("emit")), ((V)("juice")), ((V)("head")), ((V)(2D))), "to", ref _mc267[76], ((V)(220D)), Lit(ref _sh[102], _ln[102], ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, InvokeC(t_266, "rest", ref _mc267[77], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Juicy bounces - his leafy top flaps and twirls, a happy squirt of juice."))), Arr(Call(Fn((V _arrowThis274, int _argc268, V _a270, V _a271, V _a272, V _a273, V[] _rest269) => {
MC[] _mc276 = _mc;
V t_275 = default;
t_275 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_275, "wait", ref _mc276[78], ((V)(150D))), "to", ref _mc276[79], ((V)(80D)), Lit(ref _sh[106], _ln[106], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(1.3)), ((V)(1D)), ((V)((-0.08))), ((V)(2D))), ((V)("o"))), "to", ref _mc276[80], ((V)(300D)), Lit(ref _sh[105], _ln[105], ((V)(0D)), ((V)(0.03))), ((V)("i"))), "e", ref _mc276[81], ((V)("emit")), ((V)("juice")), ((V)("head")), ((V)(2D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_275, "to", ref _mc276[82], ((V)(500D)), Lit(ref _sh[109], _ln[109], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc276[83], ((V)(300D)), Lit(ref _sh[108], _ln[108], ((V)((-0.8)))), ((V)("io"))), "wait", ref _mc276[84], ((V)(300D))), "to", ref _mc276[85], ((V)(300D)), Lit(ref _sh[107], _ln[107], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_275, "rest", ref _mc276[86], ((V)(400D))), "done", ref _mc276[87]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("His leaves fly up and his stem boings, a drop of juice - he looks up at them settling."))), Arr(Call(Fn((V _arrowThis283, int _argc277, V _a279, V _a280, V _a281, V _a282, V[] _rest278) => {
MC[] _mc285 = _mc;
V t_284 = default;
t_284 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_284, "to", ref _mc285[88], ((V)(150D)), Lit(ref _sh[111], _ln[111], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc285[89], ((V)(375D)), Lit(ref _sh[110], _ln[110], ((V)(0.27)), ((V)((-0.4))), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc285[90], ((V)("emit")), ((V)("juice")), ((V)("body")), ((V)(4D))), "wait", ref _mc285[91], ((V)(220D)));
InvokeC(t_284, "to", ref _mc285[92], ((V)(130D)), Lit(ref _sh[112], _ln[112], ((V)((-0.15))), ((V)(1D)), ((V)(0.8)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
Call(jelly_54, V.Undef, t_284, ((V)(0.8)), ((V)(3D)), ((V)(280D)), ((V)("stw")));
InvokeC(t_284, "to", ref _mc285[93], ((V)(260D)), Lit(ref _sh[113], _ln[113], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_284);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed so the juice runs, then he springs back - leaves up, stem boinging."))), Arr(Call(Fn((V _arrowThis292, int _argc286, V _a288, V _a289, V _a290, V _a291, V[] _rest287) => {
MC[] _mc294 = _mc;
V t_293 = default;
t_293 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_293, "to", ref _mc294[94], ((V)(320D)), Lit(ref _sh[122], _ln[122], ((V)(150D)), ((V)(150D)), ((V)((-0.8)))), ((V)("io"))), "osc", ((V)(1000D)), ((V)(3D)), Lit(ref _sh[120], _ln[120], ((V)(0.7))), Lit(ref _sh[121], _ln[121], ((V)(0.1))), ((V)("io"))), "to", ref _mc294[95], ((V)(200D)), Lit(ref _sh[119], _ln[119], ((V)(0D))), ((V)("io"))), "to", ref _mc294[96], ((V)(300D)), Lit(ref _sh[118], _ln[118], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc294[97], ((V)(700D)), Lit(ref _sh[117], _ln[117], ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc294[98], ((V)(1D)), Lit(ref _sh[116], _ln[116], ((V)(0D))), ((V)("l"))), "to", ref _mc294[99], ((V)(200D)), Lit(ref _sh[115], _ln[115], ((V)(0.6))), ((V)("o"))), "to", ref _mc294[100], ((V)(300D)), Lit(ref _sh[114], _ln[114], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_293, "wait", ref _mc294[101], ((V)(200D))), "rest", ref _mc294[102], ((V)(450D))), "done", ref _mc294[103]);
return default;
}, 0, "", true), V.Undef), ((V)("Leaf fluff")), ((V)("Fluffs up his leafy top with both paws, gives it a twirl and a stem boing."))), Lit(ref _sh[123], _ln[123], ((V)(0.6))), Call(relK_62, V.Undef, ((V)("stw")), ((V)(0.9)), Arr(((V)("juice")), ((V)("head")), ((V)(3D))))), Lit(ref _sh[148], _ln[148], Arr(Call(Fn((V _arrowThis301, int _argc295, V _a297, V _a298, V _a299, V _a300, V[] _rest296) => {
MC[] _mc303 = _mc;
V t_302 = default;
t_302 = Call(TL_45, V.Undef, Lit(ref _sh[125], _ln[125], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(Invoke(t_302, "osc", ((V)(900D)), ((V)(6D)), Lit(ref _sh[127], _ln[127], ((V)(4D)), ((V)(0.5))), Lit(ref _sh[128], _ln[128], ((V)((-4D))), ((V)(0D))), ((V)("io"))), "to", ref _mc303[104], ((V)(150D)), Lit(ref _sh[126], _ln[126], ((V)(0D))), ((V)("io")));
Call(hopC_59, V.Undef, t_302, ((V)(8D)), Lit(ref _sh[131], _ln[131], Lit(ref _sh[129], _ln[129], ((V)(0.8))), Lit(ref _sh[130], _ln[130], ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("lemjuice")), ((V)("head")), ((V)(2D))))));
return Call(loopN_58, V.Undef, InvokeC(t_302, "rest", ref _mc303[105], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("A quick zesty shimmy with his leaf flapping, then a hop that sprays a little lemon juice."))), Arr(Call(Fn((V _arrowThis310, int _argc304, V _a306, V _a307, V _a308, V _a309, V[] _rest305) => {
MC[] _mc312 = _mc;
V t_311 = default;
t_311 = Call(TL_45, V.Undef);
InvokeC(InvokeC(t_311, "wait", ref _mc312[106], ((V)(150D))), "to", ref _mc312[107], ((V)(90D)), Lit(ref _sh[132], _ln[132], ((V)(0.85)), ((V)(0.35)), ((V)((-0.3))), ((V)(0.05))), ((V)("o")));
Call(shake_51, V.Undef, t_311, Lit(ref _sh[133], _ln[133], ((V)(70D)), ((V)(0.2)), ((V)(3D)), ((V)(0.6)), Arr(((V)(0.5)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.5)), ((V)(0.25)))));
InvokeC(InvokeC(InvokeC(InvokeC(t_311, "to", ref _mc312[108], ((V)(80D)), Lit(ref _sh[136], _ln[136], ((V)(0D)), ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(0D)), ((V)(3D)), ((V)((-0.08))), ((V)(1D)), ((V)(1D))), ((V)("o"))), "e", ref _mc312[109], ((V)("emit")), ((V)("lemjuice")), ((V)("head")), ((V)(3D))), "to", ref _mc312[110], ((V)(320D)), Lit(ref _sh[135], _ln[135], ((V)(0D)), ((V)(0D))), ((V)("i"))), "to", ref _mc312[111], ((V)(400D)), Lit(ref _sh[134], _ln[134], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_311, "rest", ref _mc312[112], ((V)(400D))), "done", ref _mc312[113]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("A sour pucker shiver, then a wide-eyed zing that pops him up and sprays juice."))), Arr(Call(Fn((V _arrowThis319, int _argc313, V _a315, V _a316, V _a317, V _a318, V[] _rest314) => {
MC[] _mc321 = _mc;
V t_320 = default;
t_320 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_320, "to", ref _mc321[114], ((V)(150D)), Lit(ref _sh[138], _ln[138], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc321[115], ((V)(375D)), Lit(ref _sh[137], _ln[137], ((V)(0.18)), ((V)(0.8)), ((V)(0.4)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc321[116], ((V)("emit")), ((V)("lemjuice")), ((V)("head")), ((V)(5D))), "wait", ref _mc321[117], ((V)(250D)));
InvokeC(t_320, "to", ref _mc321[118], ((V)(120D)), Lit(ref _sh[139], _ln[139], ((V)((-0.1))), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
Call(jelly_54, V.Undef, t_320, ((V)(0.05)), ((V)(2D)), ((V)(220D)));
InvokeC(t_320, "to", ref _mc321[119], ((V)(220D)), Lit(ref _sh[140], _ln[140], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_320);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed like a real lemon - juice sprays, he puckers, then springs back."))), Arr(Call(Fn((V _arrowThis328, int _argc322, V _a324, V _a325, V _a326, V _a327, V[] _rest323) => {
MC[] _mc330 = _mc;
V t_329 = default;
t_329 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(t_329, "to", ref _mc330[120], ((V)(300D)), Lit(ref _sh[142], _ln[142], ((V)(0.8)), ((V)(0.15))), ((V)("io"))), "wait", ref _mc330[121], ((V)(300D))), "to", ref _mc330[122], ((V)(120D)), Lit(ref _sh[141], _ln[141], ((V)(0.85)), ((V)(0.35)), ((V)((-0.3)))), ((V)("o")));
Call(shake_51, V.Undef, t_329, Lit(ref _sh[143], _ln[143], ((V)(75D)), ((V)(0.15)), ((V)(2D)), Arr(((V)(0.6)), ((V)(1D)), ((V)(0.7)), ((V)(0.3)))));
InvokeC(InvokeC(InvokeC(t_329, "to", ref _mc330[123], ((V)(300D)), Lit(ref _sh[146], _ln[146], ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc330[124], ((V)(300D)), Lit(ref _sh[145], _ln[145], ((V)(0.6))), ((V)("io"))), "to", ref _mc330[125], ((V)(300D)), Lit(ref _sh[144], _ln[144], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_329, "wait", ref _mc330[126], ((V)(200D))), "rest", ref _mc330[127], ((V)(450D))), "done", ref _mc330[128]);
return default;
}, 0, "", true), V.Undef), ((V)("Sour face")), ((V)("Catches a whiff of something sour, puckers up and shivers, then grins and flaps his leaf."))), Lit(ref _sh[147], _ln[147], ((V)(0.5)), ((V)(0.4))), Call(relK_62, V.Undef, ((V)("stw")), ((V)(0.9)), Arr(((V)("lemjuice")), ((V)("head")), ((V)(4D))))), Lit(ref _sh[169], _ln[169], Arr(Call(Fn((V _arrowThis337, int _argc331, V _a333, V _a334, V _a335, V _a336, V[] _rest332) => {
MC[] _mc341 = _mc;
V t_338 = default;
t_338 = Call(TL_45, V.Undef, Lit(ref _sh[149], _ln[149], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
{
double i_339 = 0;
i_339 = 0D;
while (true) {
if (!((i_339 < 4D))) break;
InvokeC(InvokeC(t_338, "to", ref _mc341[129], ((V)(170D)), NewObj(3).Put("pitch", ((V)(0.12))).Put("x", ((V)(((NumTruthy((i_339 % 2D)) ? 1D : (-1D)) * 1.5)))).PutK(((V)((NumTruthy((i_339 % 2D)) ? "footR" : "footL"))), ((V)(2.2))).V, ((V)("o"))), "to", ref _mc341[130], ((V)(170D)), Lit(ref _sh[150], _ln[150], ((V)((-0.05))), ((V)(0D)), ((V)(0D))), ((V)("i")));
i_339++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(t_338, "to", ref _mc341[131], ((V)(200D)), Lit(ref _sh[153], _ln[153], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc341[132], ((V)(220D)), Lit(ref _sh[152], _ln[152], ((V)(1D))), ((V)("o"))), "e", ref _mc341[133], ((V)("emit")), ((V)("kiwifuzz")), ((V)("head")), ((V)(3D))), "to", ref _mc341[134], ((V)(400D)), Lit(ref _sh[151], _ln[151], ((V)(0D))), ((V)("io")));
Call(hopC_59, V.Undef, t_338, ((V)(6D)));
return Call(loopN_58, V.Undef, InvokeC(t_338, "rest", ref _mc341[135], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("A bird-like strut with head bobs, a fluff-up of his fuzz, then a little hop."))), Arr(Call(Fn((V _arrowThis348, int _argc342, V _a344, V _a345, V _a346, V _a347, V[] _rest343) => {
MC[] _mc350 = _mc;
V t_349 = default;
t_349 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_349, "wait", ref _mc350[136], ((V)(150D))), "to", ref _mc350[137], ((V)(70D)), Lit(ref _sh[154], _ln[154], ((V)(1D)), ((V)(0.4)), ((V)(0.6)), ((V)(1.3)), ((V)((-0.06)))), ((V)("o"))), "e", ref _mc350[138], ((V)("emit")), ((V)("kiwifuzz")), ((V)("head")), ((V)(4D))), "wait", ref _mc350[139], ((V)(500D)));
InvokeC(InvokeC(InvokeC(t_349, "to", ref _mc350[140], ((V)(200D)), Lit(ref _sh[157], _ln[157], ((V)((-0.9))), ((V)((-0.2)))), ((V)("o"))), "to", ref _mc350[141], ((V)(200D)), Lit(ref _sh[156], _ln[156], ((V)(0.9)), ((V)(0.2))), ((V)("o"))), "to", ref _mc350[142], ((V)(240D)), Lit(ref _sh[155], _ln[155], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_349, "rest", ref _mc350[143], ((V)(400D))), "done", ref _mc350[144]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("His fuzz bristles all over and he freezes like a startled bird, then darts a look both ways."))), Arr(Call(Fn((V _arrowThis357, int _argc351, V _a353, V _a354, V _a355, V _a356, V[] _rest352) => {
MC[] _mc359 = _mc;
V t_358 = default;
t_358 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(t_358, "to", ref _mc359[145], ((V)(150D)), Lit(ref _sh[159], _ln[159], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc359[146], ((V)(375D)), Lit(ref _sh[158], _ln[158], ((V)(0.24)), ((V)(0.6)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "wait", ref _mc359[147], ((V)(220D)));
InvokeC(InvokeC(InvokeC(t_358, "to", ref _mc359[148], ((V)(120D)), Lit(ref _sh[160], _ln[160], ((V)((-0.14))), ((V)(1.1)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "e", ref _mc359[149], ((V)("emit")), ((V)("kiwifuzz")), ((V)("head")), ((V)(4D))), "e", ref _mc359[150], ((V)("emit")), ((V)("kiwijuice")), ((V)("body")), ((V)(2D)));
Call(jelly_54, V.Undef, t_358, ((V)(0.07)), ((V)(3D)), ((V)(240D)));
InvokeC(t_358, "to", ref _mc359[151], ((V)(300D)), Lit(ref _sh[161], _ln[161], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_358);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed, then he springs back with his fuzz puffed up and bits of fuzz floating."))), Arr(Call(Fn((V _arrowThis366, int _argc360, V _a362, V _a363, V _a364, V _a365, V[] _rest361) => {
MC[] _mc371 = _mc;
V t_367 = default;
t_367 = Call(TL_45, V.Undef);
{
double i_368 = 0;
i_368 = 0D;
while (true) {
if (!((i_368 < 3D))) break;
double d_370 = 0;
d_370 = (NumTruthy((i_368 % 2D)) ? 1D : (-1D));
InvokeC(InvokeC(InvokeC(t_367, "to", ref _mc371[152], ((V)(220D)), Lit(ref _sh[164], _ln[164], ((V)((d_370 * 0.3))), ((V)((-0.22))), ((V)(0.8)), ((V)((d_370 * 0.6)))), ((V)("io"))), "to", ref _mc371[153], ((V)(120D)), Lit(ref _sh[163], _ln[163], ((V)(0.5))), ((V)("o"))), "to", ref _mc371[154], ((V)(160D)), Lit(ref _sh[162], _ln[162], ((V)(0.1))), ((V)("io")));
i_368++;
}
}
InvokeC(InvokeC(InvokeC(t_367, "to", ref _mc371[155], ((V)(300D)), Lit(ref _sh[167], _ln[167], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc371[156], ((V)(200D)), Lit(ref _sh[166], _ln[166], ((V)(0.6))), ((V)("o"))), "to", ref _mc371[157], ((V)(300D)), Lit(ref _sh[165], _ln[165], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_367, "wait", ref _mc371[158], ((V)(200D))), "rest", ref _mc371[159], ((V)(450D))), "done", ref _mc371[160]);
return default;
}, 0, "", true), V.Undef), ((V)("Preen")), ((V)("Preens his fuzz like a little bird - left, right, left - then a proud stem bob."))), Lit(ref _sh[168], _ln[168], ((V)(0.6))), Call(relK_62, V.Undef, ((V)("fzz")), ((V)(0.8)), Arr(((V)("kiwifuzz")), ((V)("head")), ((V)(3D))))), Lit(ref _sh[192], _ln[192], Arr(Call(Fn((V _arrowThis378, int _argc372, V _a374, V _a375, V _a376, V _a377, V[] _rest373) => {
MC[] _mc380 = _mc;
V t_379 = default;
t_379 = Call(TL_45, V.Undef, Lit(ref _sh[170], _ln[170], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
Call(swing_52, V.Undef, t_379, ((V)(1500D)), ((V)(3D)), Lit(ref _sh[171], _ln[171], ((V)(7D)), ((V)(2.5)), ((V)(40D)), ((V)((-10D))), ((V)(0.6))), ((V)("io")));
Call(hopC_59, V.Undef, t_379, ((V)(8D)), Lit(ref _sh[174], _ln[174], Lit(ref _sh[172], _ln[172], ((V)(1D))), Lit(ref _sh[173], _ln[173], ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("melojuice")), ((V)("head")), ((V)(3D))))));
return Call(loopN_58, V.Undef, InvokeC(t_379, "rest", ref _mc380[161], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Surfs a little swell with his arms out, then a juicy hop that jiggles all his seeds."))), Arr(Call(Fn((V _arrowThis387, int _argc381, V _a383, V _a384, V _a385, V _a386, V[] _rest382) => {
MC[] _mc389 = _mc;
V t_388 = default;
t_388 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_388, "wait", ref _mc389[162], ((V)(150D))), "to", ref _mc389[163], ((V)(80D)), Lit(ref _sh[176], _ln[176], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(1.4)), ((V)((-0.08))), ((V)(2D))), ((V)("o"))), "e", ref _mc389[164], ((V)("emit")), ((V)("meloseed")), ((V)("head")), ((V)(2D))), "to", ref _mc389[165], ((V)(320D)), Lit(ref _sh[175], _ln[175], ((V)(0D)), ((V)(0.04))), ((V)("i")));
InvokeC(InvokeC(InvokeC(InvokeC(t_388, "to", ref _mc389[166], ((V)(500D)), Lit(ref _sh[179], _ln[179], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc389[167], ((V)(300D)), Lit(ref _sh[178], _ln[178], ((V)(0.8))), ((V)("io"))), "wait", ref _mc389[168], ((V)(250D))), "to", ref _mc389[169], ((V)(300D)), Lit(ref _sh[177], _ln[177], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_388, "rest", ref _mc389[170], ((V)(400D))), "done", ref _mc389[171]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("His seeds jump in his flesh (two pop out!) - he checks the rest are still there."))), Arr(Call(Fn((V _arrowThis396, int _argc390, V _a392, V _a393, V _a394, V _a395, V[] _rest391) => {
MC[] _mc398 = _mc;
V t_397 = default;
t_397 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_397, "to", ref _mc398[172], ((V)(150D)), Lit(ref _sh[181], _ln[181], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc398[173], ((V)(375D)), Lit(ref _sh[180], _ln[180], ((V)(0.24)), ((V)(0.8)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc398[174], ((V)("emit")), ((V)("melojuice")), ((V)("body")), ((V)(5D))), "wait", ref _mc398[175], ((V)(220D)));
InvokeC(t_397, "to", ref _mc398[176], ((V)(130D)), Lit(ref _sh[182], _ln[182], ((V)((-0.14))), ((V)(1.2)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
Call(jelly_54, V.Undef, t_397, ((V)(0.07)), ((V)(3D)), ((V)(260D)));
InvokeC(t_397, "to", ref _mc398[177], ((V)(300D)), Lit(ref _sh[183], _ln[183], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_397);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed so the juice splashes, then he springs back and his seeds jiggle."))), Arr(Call(Fn((V _arrowThis405, int _argc399, V _a401, V _a402, V _a403, V _a404, V[] _rest400) => {
MC[] _mc407 = _mc;
V t_406 = default;
t_406 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_406, "to", ref _mc407[178], ((V)(300D)), Lit(ref _sh[186], _ln[186], ((V)(0.7)), ((V)(0.03))), ((V)("io"))), "wait", ref _mc407[179], ((V)(250D))), "to", ref _mc407[180], ((V)(80D)), Lit(ref _sh[185], _ln[185], ((V)((-0.2))), ((V)(0.3)), ((V)(0.4)), ((V)((-0.04)))), ((V)("o"))), "e", ref _mc407[181], ((V)("emit")), ((V)("seed")), ((V)("mouth")), ((V)(1D))), "to", ref _mc407[182], ((V)(200D)), Lit(ref _sh[184], _ln[184], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
Invoke(InvokeC(InvokeC(InvokeC(t_406, "to", ref _mc407[183], ((V)(400D)), Lit(ref _sh[190], _ln[190], ((V)(0.9)), ((V)(0.2))), ((V)("io"))), "wait", ref _mc407[184], ((V)(400D))), "to", ref _mc407[185], ((V)(300D)), Lit(ref _sh[189], _ln[189], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "osc", ((V)(600D)), ((V)(2D)), Lit(ref _sh[187], _ln[187], ((V)(0.5))), Lit(ref _sh[188], _ln[188], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_406, "wait", ref _mc407[186], ((V)(200D))), "rest", ref _mc407[187], ((V)(450D))), "done", ref _mc407[188]);
return default;
}, 0, "", true), V.Undef), ((V)("Seed spit")), ((V)("Puffs his cheeks and spits a seed - watches how far it went, very proud."))), Lit(ref _sh[191], _ln[191], ((V)(0.6))), Call(relK_62, V.Undef, ((V)("sdj")), ((V)(1D)), Arr(((V)("melojuice")), ((V)("head")), ((V)(3D))))), Lit(ref _sh[218], _ln[218], Arr(Call(Fn((V _arrowThis414, int _argc408, V _a410, V _a411, V _a412, V _a413, V[] _rest409) => {
MC[] _mc416 = _mc;
V t_415 = default;
t_415 = Call(TL_45, V.Undef, Lit(ref _sh[193], _ln[193], ((V)(1D)), ((V)(1D)), ((V)(0.2))));
InvokeC(t_415, "to", ref _mc416[189], ((V)(400D)), Lit(ref _sh[194], _ln[194], ((V)(1D)), ((V)(0.5))), ((V)("io")));
Call(swing_52, V.Undef, t_415, ((V)(1600D)), ((V)(3D)), Lit(ref _sh[195], _ln[195], ((V)(5D)), ((V)(1.5)), ((V)(0.5))), ((V)("io")));
InvokeC(t_415, "to", ref _mc416[190], ((V)(300D)), Lit(ref _sh[196], _ln[196], ((V)(0D))), ((V)("io")));
Call(hopC_59, V.Undef, t_415, ((V)(5D)), Lit(ref _sh[199], _ln[199], Lit(ref _sh[197], _ln[197], ((V)(0.8))), Lit(ref _sh[198], _ln[198], ((V)(0D)))));
InvokeC(t_415, "to", ref _mc416[191], ((V)(300D)), Lit(ref _sh[200], _ln[200], ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, InvokeC(t_415, "rest", ref _mc416[192], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Blushes with her eyes half shut, a soft sway, then a gentle hop that lifts her leaf."))), Arr(Call(Fn((V _arrowThis423, int _argc417, V _a419, V _a420, V _a421, V _a422, V[] _rest418) => {
MC[] _mc425 = _mc;
V t_424 = default;
t_424 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_424, "wait", ref _mc425[193], ((V)(150D))), "to", ref _mc425[194], ((V)(100D)), Lit(ref _sh[204], _ln[204], ((V)(1D)), ((V)(0.5)), ((V)(0.6)), ((V)(1D)), ((V)((-0.05)))), ((V)("o"))), "to", ref _mc425[195], ((V)(320D)), Call(o_48, V.Undef, Call(both_47, V.Undef, ((V)(10D)), ((V)((-12D)))), Lit(ref _sh[203], _ln[203], ((V)(30D)), ((V)(30D)), ((V)(1D)))), ((V)("io"))), "wait", ref _mc425[196], ((V)(400D))), "to", ref _mc425[197], ((V)(400D)), Call(o_48, V.Undef, NOHANDS_49, Lit(ref _sh[202], _ln[202], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D)))), ((V)("io"))), "to", ref _mc425[198], ((V)(400D)), Lit(ref _sh[201], _ln[201], ((V)(0.3))), ((V)("io")));
return InvokeC(InvokeC(t_424, "rest", ref _mc425[199], ((V)(400D))), "done", ref _mc425[200]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("A little gasp with her paws to her cheeks, blushing pink all over."))), Arr(Call(Fn((V _arrowThis432, int _argc426, V _a428, V _a429, V _a430, V _a431, V[] _rest427) => {
MC[] _mc434 = _mc;
V t_433 = default;
t_433 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_433, "to", ref _mc434[201], ((V)(200D)), Lit(ref _sh[206], _ln[206], ((V)((-0.03)))), ((V)("o"))), "to", ref _mc434[202], ((V)(625D)), Lit(ref _sh[205], _ln[205], ((V)(0.27)), ((V)(0.8)), ((V)(0.7)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc434[203], ((V)("emit")), ((V)("peachjuice")), ((V)("body")), ((V)(3D))), "wait", ref _mc434[204], ((V)(300D)));
InvokeC(InvokeC(InvokeC(t_433, "to", ref _mc434[205], ((V)(900D)), Lit(ref _sh[209], _ln[209], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("o"))), "to", ref _mc434[206], ((V)(300D)), Lit(ref _sh[208], _ln[208], ((V)(0.6))), ((V)("io"))), "to", ref _mc434[207], ((V)(300D)), Lit(ref _sh[207], _ln[207], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_433);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Sinks down soft and slow like a ripe peach (a little juice), blushing, and slowly rises."))), Arr(Call(Fn((V _arrowThis441, int _argc435, V _a437, V _a438, V _a439, V _a440, V[] _rest436) => {
MC[] _mc443 = _mc;
V t_442 = default;
t_442 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_442, "to", ref _mc443[208], ((V)(320D)), Call(o_48, V.Undef, Call(hand_46, V.Undef, ((V)((-1D))), ((V)(10D)), ((V)((-12D)))), Lit(ref _sh[216], _ln[216], ((V)(30D)), ((V)(0.5)), ((V)(0.6)))), ((V)("io"))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[214], _ln[214], ((V)((-10D)))), Lit(ref _sh[215], _ln[215], ((V)((-13D)))), ((V)("io"))), "to", ref _mc443[209], ((V)(300D)), Call(o_48, V.Undef, NOHANDS_49, Lit(ref _sh[213], _ln[213], ((V)(0D)), ((V)(0D)))), ((V)("io"))), "to", ref _mc443[210], ((V)(800D)), Lit(ref _sh[212], _ln[212], ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc443[211], ((V)(1D)), Lit(ref _sh[211], _ln[211], ((V)(0D))), ((V)("l"))), "to", ref _mc443[212], ((V)(400D)), Lit(ref _sh[210], _ln[210], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_442, "wait", ref _mc443[213], ((V)(200D))), "rest", ref _mc443[214], ((V)(450D))), "done", ref _mc443[215]);
return default;
}, 0, "", true), V.Undef), ((V)("Fuzzy cheek")), ((V)("Rubs her fuzzy cheek, blushes, and her leaf gives a happy whirl."))), Lit(ref _sh[217], _ln[217], ((V)(0.8)), ((V)(0.4))), Call(relK_62, V.Undef, ((V)("lfl")), ((V)(0.8)), Arr(((V)("peachjuice")), ((V)("head")), ((V)(2D))))), Lit(ref _sh[240], _ln[240], Arr(Call(Fn((V _arrowThis450, int _argc444, V _a446, V _a447, V _a448, V _a449, V[] _rest445) => {
MC[] _mc452 = _mc;
V t_451 = default;
t_451 = Call(TL_45, V.Undef, Lit(ref _sh[219], _ln[219], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(t_451, "to", ref _mc452[216], ((V)(240D)), Lit(ref _sh[220], _ln[220], ((V)(1D)), ((V)(1.2))), ((V)("o")));
Call(hopC_59, V.Undef, t_451, ((V)(9D)), Lit(ref _sh[223], _ln[223], Lit(ref _sh[221], _ln[221], ((V)(0.8)), ((V)(0.8))), Lit(ref _sh[222], _ln[222], ((V)(0D)), ((V)(0D)))));
InvokeC(InvokeC(InvokeC(t_451, "to", ref _mc452[217], ((V)(260D)), Lit(ref _sh[225], _ln[225], ((V)(1D))), ((V)("io"))), "e", ref _mc452[218], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _mc452[219], ((V)(300D)), Lit(ref _sh[224], _ln[224], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, InvokeC(t_451, "rest", ref _mc452[220], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Spreads his leafy wings and flaps up in a little hop, bracts flaring, sparkling."))), Arr(Call(Fn((V _arrowThis459, int _argc453, V _a455, V _a456, V _a457, V _a458, V[] _rest454) => {
MC[] _mc461 = _mc;
V t_460 = default;
t_460 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_460, "wait", ref _mc461[221], ((V)(150D))), "to", ref _mc461[222], ((V)(80D)), Lit(ref _sh[226], _ln[226], ((V)(1D)), ((V)(0.6)), ((V)(0.6)), ((V)(1.2)), ((V)(1.2)), ((V)(1.3)), ((V)((-0.1))), ((V)((-2D)))), ((V)("o"))), "e", ref _mc461[223], ((V)("emit")), ((V)("pitseed")), ((V)("head")), ((V)(4D))), "wait", ref _mc461[224], ((V)(400D)));
InvokeC(InvokeC(t_460, "to", ref _mc461[225], ((V)(400D)), Lit(ref _sh[228], _ln[228], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc461[226], ((V)(300D)), Lit(ref _sh[227], _ln[227], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_460, "rest", ref _mc461[227], ((V)(400D))), "done", ref _mc461[228]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Every bract, his crown and both wings flare out at once like a startled dragon, then fold back."))), Arr(Call(Fn((V _arrowThis468, int _argc462, V _a464, V _a465, V _a466, V _a467, V[] _rest463) => {
MC[] _mc470 = _mc;
V t_469 = default;
t_469 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(t_469, "to", ref _mc470[229], ((V)(150D)), Lit(ref _sh[230], _ln[230], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc470[230], ((V)(375D)), Lit(ref _sh[229], _ln[229], ((V)(0.24)), ((V)(0.6)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "wait", ref _mc470[231], ((V)(220D)));
InvokeC(InvokeC(t_469, "to", ref _mc470[232], ((V)(120D)), Lit(ref _sh[231], _ln[231], ((V)((-0.14))), ((V)(1.1)), ((V)(0.8)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "e", ref _mc470[233], ((V)("emit")), ((V)("pitseed")), ((V)("body")), ((V)(5D)));
Call(jelly_54, V.Undef, t_469, ((V)(0.07)), ((V)(3D)), ((V)(240D)));
InvokeC(t_469, "to", ref _mc470[234], ((V)(300D)), Lit(ref _sh[232], _ln[232], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_469);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed, then his bracts burst open and a shower of little seeds flies out."))), Arr(Call(Fn((V _arrowThis477, int _argc471, V _a473, V _a474, V _a475, V _a476, V[] _rest472) => {
MC[] _mc479 = _mc;
V t_478 = default;
t_478 = Call(TL_45, V.Undef);
InvokeC(Invoke(InvokeC(t_478, "to", ref _mc479[235], ((V)(500D)), Lit(ref _sh[236], _ln[236], ((V)(1.2)), ((V)(60D)), ((V)(60D)), ((V)(0.08)), ((V)(0.4))), ((V)("io"))), "osc", ((V)(700D)), ((V)(2D)), Lit(ref _sh[234], _ln[234], ((V)(1.4))), Lit(ref _sh[235], _ln[235], ((V)(0.3))), ((V)("io"))), "to", ref _mc479[236], ((V)(400D)), Lit(ref _sh[233], _ln[233], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_478, "to", ref _mc479[237], ((V)(300D)), Lit(ref _sh[238], _ln[238], ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "e", ref _mc479[238], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _mc479[239], ((V)(300D)), Lit(ref _sh[237], _ln[237], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_478, "wait", ref _mc479[240], ((V)(200D))), "rest", ref _mc479[241], ((V)(450D))), "done", ref _mc479[242]);
return default;
}, 0, "", true), V.Undef), ((V)("Wing stretch")), ((V)("Stretches his leafy wings out wide, two big flaps, folds them and sparkles."))), Lit(ref _sh[239], _ln[239], ((V)(0.6)), ((V)(0.4))), Call(relK_62, V.Undef, ((V)("brf")), ((V)(0.9)), Arr(((V)("pitseed")), ((V)("head")), ((V)(3D))))), Lit(ref _sh[264], _ln[264], Arr(Call(Fn((V _arrowThis486, int _argc480, V _a482, V _a483, V _a484, V _a485, V[] _rest481) => {
MC[] _mc488 = _mc;
V t_487 = default;
t_487 = Call(TL_45, V.Undef, Lit(ref _sh[241], _ln[241], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_487, "to", ref _mc488[243], ((V)(400D)), Lit(ref _sh[245], _ln[245], ((V)(1.4)), ((V)(4D)), ((V)((-0.04)))), ((V)("o"))), "e", ref _mc488[244], ((V)("emit")), ((V)("fairydust")), ((V)("head")), ((V)(3D))), "to", ref _mc488[245], ((V)(1000D)), Lit(ref _sh[244], _ln[244], ((V)(360D))), ((V)("io"))), "to", ref _mc488[246], ((V)(1D)), Lit(ref _sh[243], _ln[243], ((V)(0D))), ((V)("l"))), "to", ref _mc488[247], ((V)(400D)), Lit(ref _sh[242], _ln[242], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
InvokeC(InvokeC(t_487, "to", ref _mc488[248], ((V)(160D)), Lit(ref _sh[247], _ln[247], ((V)(1D))), ((V)("o"))), "to", ref _mc488[249], ((V)(300D)), Lit(ref _sh[246], _ln[246], ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, InvokeC(t_487, "rest", ref _mc488[250], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Flutters up off the ground in a sparkly fairy twirl, lands and her fruit crown bounces."))), Arr(Call(Fn((V _arrowThis495, int _argc489, V _a491, V _a492, V _a493, V _a494, V[] _rest490) => {
MC[] _mc497 = _mc;
V t_496 = default;
t_496 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_496, "wait", ref _mc497[251], ((V)(150D))), "to", ref _mc497[252], ((V)(80D)), Lit(ref _sh[250], _ln[250], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)((-0.08)))), ((V)("o"))), "to", ref _mc497[253], ((V)(520D)), Lit(ref _sh[249], _ln[249], ((V)(1D))), ((V)("l"))), "to", ref _mc497[254], ((V)(1D)), Lit(ref _sh[248], _ln[248], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(InvokeC(t_496, "to", ref _mc497[255], ((V)(160D)), Lit(ref _sh[252], _ln[252], ((V)(60D)), ((V)(1.2))), ((V)("o"))), "to", ref _mc497[256], ((V)(300D)), Lit(ref _sh[251], _ln[251], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "e", ref _mc497[257], ((V)("emit")), ((V)("fairydust")), ((V)("body")), ((V)(2D)));
return InvokeC(InvokeC(t_496, "rest", ref _mc497[258], ((V)(400D))), "done", ref _mc497[259]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Her pear jumps out of the basket in fright - she catches it with a flutter of her wings."))), Arr(Call(Fn((V _arrowThis504, int _argc498, V _a500, V _a501, V _a502, V _a503, V[] _rest499) => {
MC[] _mc506 = _mc;
V t_505 = default;
t_505 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(t_505, "to", ref _mc506[260], ((V)(150D)), Lit(ref _sh[254], _ln[254], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc506[261], ((V)(375D)), Lit(ref _sh[253], _ln[253], ((V)(0.24)), ((V)((-0.6))), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "wait", ref _mc506[262], ((V)(220D)));
InvokeC(InvokeC(t_505, "to", ref _mc506[263], ((V)(130D)), Lit(ref _sh[255], _ln[255], ((V)((-0.14))), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "e", ref _mc506[264], ((V)("emit")), ((V)("fairydust")), ((V)("head")), ((V)(3D)));
Call(jelly_54, V.Undef, t_505, ((V)(0.7)), ((V)(3D)), ((V)(260D)), ((V)("cb")));
InvokeC(t_505, "to", ref _mc506[265], ((V)(220D)), Lit(ref _sh[256], _ln[256], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_505);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed into her basket, then she springs back up in a puff of fairy dust, crown bouncing."))), Arr(Call(Fn((V _arrowThis513, int _argc507, V _a509, V _a510, V _a511, V _a512, V[] _rest508) => {
MC[] _mc515 = _mc;
V t_514 = default;
t_514 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_514, "to", ref _mc515[266], ((V)(300D)), Lit(ref _sh[262], _ln[262], ((V)(0.9)), ((V)((-0.12)))), ((V)("io"))), "wait", ref _mc515[267], ((V)(300D))), "to", ref _mc515[268], ((V)(700D)), Lit(ref _sh[261], _ln[261], ((V)(1D))), ((V)("l"))), "to", ref _mc515[269], ((V)(1D)), Lit(ref _sh[260], _ln[260], ((V)(0D))), ((V)("l"))), "to", ref _mc515[270], ((V)(300D)), Lit(ref _sh[259], _ln[259], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc515[271], ((V)(250D)), Lit(ref _sh[258], _ln[258], ((V)(1D))), ((V)("io"))), "e", ref _mc515[272], ((V)("emit")), ((V)("fairydust")), ((V)("head")), ((V)(2D))), "to", ref _mc515[273], ((V)(300D)), Lit(ref _sh[257], _ln[257], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_514, "wait", ref _mc515[274], ((V)(200D))), "rest", ref _mc515[275], ((V)(450D))), "done", ref _mc515[276]);
return default;
}, 0, "", true), V.Undef), ((V)("Basket check")), ((V)("Peeks into her basket, tosses her cherry up and catches it, then a happy flutter."))), Lit(ref _sh[263], _ln[263], ((V)((-0.4))), ((V)(0.6))), Call(relK_62, V.Undef, ((V)("cb")), ((V)(1D)), Arr(((V)("fairydust")), ((V)("head")), ((V)(3D))))), Lit(ref _sh[284], _ln[284], Arr(Call(Fn((V _arrowThis522, int _argc516, V _a518, V _a519, V _a520, V _a521, V[] _rest517) => {
MC[] _mc526 = _mc;
V t_523 = default;
t_523 = Call(TL_45, V.Undef, Lit(ref _sh[265], _ln[265], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
{
double i_524 = 0;
i_524 = 0D;
while (true) {
if (!((i_524 < 2D))) break;
InvokeC(InvokeC(t_523, "to", ref _mc526[277], ((V)(380D)), Lit(ref _sh[267], _ln[267], ((V)(0.8)), ((V)((-4D))), ((V)((-1.5))), ((V)(40D)), ((V)((-6D)))), ((V)("io"))), "to", ref _mc526[278], ((V)(380D)), Lit(ref _sh[266], _ln[266], ((V)((-0.6))), ((V)(4D)), ((V)(1.5)), ((V)((-6D))), ((V)(40D))), ((V)("io")));
i_524++;
}
}
InvokeC(t_523, "to", ref _mc526[279], ((V)(300D)), Lit(ref _sh[268], _ln[268], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(hopC_59, V.Undef, t_523, ((V)(7D)), Lit(ref _sh[271], _ln[271], Lit(ref _sh[269], _ln[269], ((V)((-0.5)))), Lit(ref _sh[270], _ln[270], ((V)(0.3)))));
Call(jelly_54, V.Undef, t_523, ((V)(0.4)), ((V)(2D)), ((V)(260D)), ((V)("cv")));
return Call(loopN_58, V.Undef, InvokeC(t_523, "rest", ref _mc526[280], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Flips her curve from side to side like a wiggly smile, then a hop that straightens her out."))), Arr(Call(Fn((V _arrowThis533, int _argc527, V _a529, V _a530, V _a531, V _a532, V[] _rest528) => {
MC[] _mc535 = _mc;
V t_534 = default;
t_534 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_534, "wait", ref _mc535[281], ((V)(150D))), "to", ref _mc535[282], ((V)(80D)), Lit(ref _sh[275], _ln[275], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)((-1D))), ((V)(3D)), ((V)((-0.08))), ((V)(40D)), ((V)(40D))), ((V)("o"))), "to", ref _mc535[283], ((V)(300D)), Lit(ref _sh[274], _ln[274], ((V)(0D)), ((V)(0D))), ((V)("i"))), "wait", ref _mc535[284], ((V)(400D))), "to", ref _mc535[285], ((V)(500D)), Lit(ref _sh[273], _ln[273], ((V)(0.3)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc535[286], ((V)(300D)), Lit(ref _sh[272], _ln[272], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_534, "rest", ref _mc535[287], ((V)(400D))), "done", ref _mc535[288]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("She goes stiff and straight as a stick in fright, then slowly curves back into her smile."))), Arr(Call(Fn((V _arrowThis542, int _argc536, V _a538, V _a539, V _a540, V _a541, V[] _rest537) => {
MC[] _mc544 = _mc;
V t_543 = default;
t_543 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_543, "to", ref _mc544[289], ((V)(150D)), Lit(ref _sh[277], _ln[277], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc544[290], ((V)(375D)), Lit(ref _sh[276], _ln[276], ((V)(0.22)), ((V)(0.9)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc544[291], ((V)("emit")), ((V)("banjuice")), ((V)("body")), ((V)(2D))), "wait", ref _mc544[292], ((V)(220D)));
InvokeC(t_543, "to", ref _mc544[293], ((V)(130D)), Lit(ref _sh[278], _ln[278], ((V)((-0.14))), ((V)((-0.6))), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
Call(jelly_54, V.Undef, t_543, ((V)(0.5)), ((V)(3D)), ((V)(300D)), ((V)("cv")));
InvokeC(t_543, "to", ref _mc544[294], ((V)(220D)), Lit(ref _sh[279], _ln[279], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_543);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed, she folds into a deep C, then springs back and her curve wobbles."))), Arr(Call(Fn((V _arrowThis551, int _argc545, V _a547, V _a548, V _a549, V _a550, V[] _rest546) => {
MC[] _mc553 = _mc;
V t_552 = default;
t_552 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_552, "to", ref _mc553[295], ((V)(600D)), Lit(ref _sh[282], _ln[282], ((V)((-0.9))), ((V)(2D)), ((V)((-0.05))), ((V)(150D)), ((V)(150D)), ((V)(0.6))), ((V)("io"))), "wait", ref _mc553[296], ((V)(400D))), "to", ref _mc553[297], ((V)(600D)), Lit(ref _sh[281], _ln[281], ((V)(1D)), ((V)(0D)), ((V)(0.04)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-3D)))), ((V)("io"))), "wait", ref _mc553[298], ((V)(300D))), "to", ref _mc553[299], ((V)(500D)), Lit(ref _sh[280], _ln[280], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_552, "wait", ref _mc553[300], ((V)(200D))), "rest", ref _mc553[301], ((V)(450D))), "done", ref _mc553[302]);
return default;
}, 0, "", true), V.Undef), ((V)("Banana stretch")), ((V)("Stretches up tall and straight, then curls into a big lazy C and back."))), Lit(ref _sh[283], _ln[283], ((V)(0.5))), Call(relK_62, V.Undef, ((V)("cv")), ((V)(0.8)), Arr(((V)("banjuice")), ((V)("head")), ((V)(2D))))), Lit(ref _sh[311], _ln[311], Arr(Call(Fn((V _arrowThis560, int _argc554, V _a556, V _a557, V _a558, V _a559, V[] _rest555) => {
MC[] _mc562 = _mc;
V t_561 = default;
t_561 = Call(TL_45, V.Undef, Lit(ref _sh[285], _ln[285], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
Call(hopC_59, V.Undef, t_561, ((V)(8D)), Lit(ref _sh[288], _ln[288], (true ? V.True : V.False), Lit(ref _sh[286], _ln[286], ((V)(0.5)), ((V)(1D))), Lit(ref _sh[287], _ln[287], ((V)(0D)), ((V)(0.3)))));
Call(land_55, V.Undef, t_561, ((V)(0.07)), ((V)(2D)), ((V)(220D)));
Call(hopC_59, V.Undef, t_561, ((V)(9D)), Lit(ref _sh[291], _ln[291], Lit(ref _sh[289], _ln[289], ((V)((-0.5))), ((V)(1D))), Lit(ref _sh[290], _ln[290], ((V)(0D)), ((V)(0D)))));
InvokeC(InvokeC(InvokeC(t_561, "to", ref _mc562[303], ((V)(160D)), Lit(ref _sh[293], _ln[293], ((V)((-0.05)))), ((V)("o"))), "e", ref _mc562[304], ((V)("emit")), ((V)("chjuice")), ((V)("head")), ((V)(2D))), "to", ref _mc562[305], ((V)(200D)), Lit(ref _sh[292], _ln[292], ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, InvokeC(t_561, "rest", ref _mc562[306], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Two bouncy hops - her stem twirls one way, then the other, the leaf fluttering."))), Arr(Call(Fn((V _arrowThis569, int _argc563, V _a565, V _a566, V _a567, V _a568, V[] _rest564) => {
MC[] _mc571 = _mc;
V t_570 = default;
t_570 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_570, "wait", ref _mc571[307], ((V)(150D))), "to", ref _mc571[308], ((V)(80D)), Lit(ref _sh[296], _ln[296], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(1.2)), ((V)((-0.1))), ((V)(4D))), ((V)("o"))), "to", ref _mc571[309], ((V)(340D)), Lit(ref _sh[295], _ln[295], ((V)(0D)), ((V)(0.05))), ((V)("i"))), "to", ref _mc571[310], ((V)(220D)), Lit(ref _sh[294], _ln[294], ((V)(0D))), ((V)("io")));
InvokeC(Invoke(InvokeC(t_570, "to", ref _mc571[311], ((V)(300D)), Lit(ref _sh[300], _ln[300], ((V)((-0.9)))), ((V)("io"))), "osc", ((V)(700D)), ((V)(2D)), Lit(ref _sh[298], _ln[298], ((V)(0.4))), Lit(ref _sh[299], _ln[299], ((V)((-0.4)))), ((V)("io"))), "to", ref _mc571[312], ((V)(300D)), Lit(ref _sh[297], _ln[297], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_570, "rest", ref _mc571[313], ((V)(400D))), "done", ref _mc571[314]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Bounces straight up in fright, then looks up as her stem sways to a stop."))), Arr(Call(Fn((V _arrowThis578, int _argc572, V _a574, V _a575, V _a576, V _a577, V[] _rest573) => {
MC[] _mc580 = _mc;
V t_579 = default;
t_579 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_579, "to", ref _mc580[315], ((V)(150D)), Lit(ref _sh[302], _ln[302], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc580[316], ((V)(375D)), Lit(ref _sh[301], _ln[301], ((V)(0.27)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc580[317], ((V)("emit")), ((V)("chjuice")), ((V)("body")), ((V)(4D))), "wait", ref _mc580[318], ((V)(220D)));
InvokeC(t_579, "to", ref _mc580[319], ((V)(120D)), Lit(ref _sh[303], _ln[303], ((V)((-0.16))), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
Call(jelly_54, V.Undef, t_579, ((V)(0.4)), ((V)(3D)), ((V)(260D)), ((V)("stw")));
Call(jelly_54, V.Undef, t_579, ((V)(0.07)), ((V)(2D)), ((V)(240D)));
InvokeC(t_579, "to", ref _mc580[320], ((V)(240D)), Lit(ref _sh[304], _ln[304], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_579);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed so the cherry juice runs, then she bounces back and her stem wobbles."))), Arr(Call(Fn((V _arrowThis587, int _argc581, V _a583, V _a584, V _a585, V _a586, V[] _rest582) => {
MC[] _mc589 = _mc;
V t_588 = default;
t_588 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_588, "to", ref _mc589[321], ((V)(340D)), Lit(ref _sh[309], _ln[309], ((V)(160D)), ((V)((-0.9))), ((V)(0.06))), ((V)("io"))), "to", ref _mc589[322], ((V)(1400D)), Lit(ref _sh[308], _ln[308], ((V)(1D)), ((V)(0.6))), ((V)("io"))), "to", ref _mc589[323], ((V)(1D)), Lit(ref _sh[307], _ln[307], ((V)((-1D)))), ((V)("l"))), "to", ref _mc589[324], ((V)(600D)), Lit(ref _sh[306], _ln[306], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc589[325], ((V)(300D)), Lit(ref _sh[305], _ln[305], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(hopC_59, V.Undef, t_588, ((V)(5D)));
return InvokeC(InvokeC(InvokeC(t_588, "wait", ref _mc589[326], ((V)(200D))), "rest", ref _mc589[327], ((V)(450D))), "done", ref _mc589[328]);
return default;
}, 0, "", true), V.Undef), ((V)("Stem twirl")), ((V)("Reaches up and twirls her stem all the way round, then a happy little hop."))), Lit(ref _sh[310], _ln[310], ((V)(0.6))), Call(relK_62, V.Undef, ((V)("stw")), ((V)(0.5)), Arr(((V)("chjuice")), ((V)("head")), ((V)(3D))))), Lit(ref _sh[339], _ln[339], Arr(Call(Fn((V _arrowThis596, int _argc590, V _a592, V _a593, V _a594, V _a595, V[] _rest591) => {
MC[] _mc598 = _mc;
V t_597 = default;
t_597 = Call(TL_45, V.Undef, Lit(ref _sh[312], _ln[312], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(t_597, "to", ref _mc598[329], ((V)(320D)), Lit(ref _sh[313], _ln[313], ((V)(2D)), ((V)((-0.05))), ((V)(150D)), ((V)(150D))), ((V)("io")));
Call(spinR_63, V.Undef, t_597, ((V)(1100D)), ((V)(360D)), Lit(ref _sh[314], _ln[314], ((V)(1D)), ((V)(1.6))));
InvokeC(InvokeC(t_597, "to", ref _mc598[330], ((V)(300D)), Lit(ref _sh[316], _ln[316], ((V)(0D)), ((V)(0.04)), ((V)(60D)), ((V)(60D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc598[331], ((V)(200D)), Lit(ref _sh[315], _ln[315], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_597, "to", ref _mc598[332], ((V)(320D)), Lit(ref _sh[318], _ln[318], ((V)((-0.12))), ((V)(0.4)), ((V)(20D)), ((V)(90D)), ((V)(0.5))), ((V)("io"))), "e", ref _mc598[333], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc598[334], ((V)(260D))), "to", ref _mc598[335], ((V)(320D)), Lit(ref _sh[317], _ln[317], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, InvokeC(t_597, "rest", ref _mc598[336], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Rises on tiptoe with his arms over his head, a pirouette and a little bow."))), Arr(Call(Fn((V _arrowThis605, int _argc599, V _a601, V _a602, V _a603, V _a604, V[] _rest600) => {
MC[] _mc607 = _mc;
V t_606 = default;
t_606 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_606, "wait", ref _mc607[337], ((V)(150D))), "to", ref _mc607[338], ((V)(80D)), Lit(ref _sh[321], _ln[321], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(1.2)), ((V)((-0.1))), ((V)(4D)), ((V)(140D)), ((V)(140D)), ((V)(1.2)), ((V)(1.2))), ((V)("o"))), "to", ref _mc607[339], ((V)(340D)), Lit(ref _sh[320], _ln[320], ((V)(0D)), ((V)(0.05)), ((V)(0D)), ((V)(0D))), ((V)("i"))), "to", ref _mc607[340], ((V)(220D)), Lit(ref _sh[319], _ln[319], ((V)(0D))), ((V)("io")));
InvokeC(t_606, "to", ref _mc607[341], ((V)(320D)), Call(o_48, V.Undef, Call(both_47, V.Undef, ((V)(7D)), ((V)(8D))), Lit(ref _sh[322], _ln[322], ((V)(24D)), ((V)(24D)), ((V)(0.5)), ((V)((-0.08))))), ((V)("io")));
Invoke(t_606, "osc", ((V)(700D)), ((V)(2D)), Lit(ref _sh[323], _ln[323], ((V)(9D)), ((V)((-9D))), ((V)(0.4))), Lit(ref _sh[324], _ln[324], ((V)(5D)), ((V)((-5D))), ((V)(0.15))), ((V)("io")));
InvokeC(t_606, "to", ref _mc607[342], ((V)(320D)), Call(o_48, V.Undef, NOHANDS_49, Lit(ref _sh[325], _ln[325], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D)))), ((V)("io")));
return InvokeC(InvokeC(t_606, "rest", ref _mc607[343], ((V)(400D))), "done", ref _mc607[344]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Leaps up with his arms over his head like a startled ballerina, then smooths his tummy and smiles."))), Arr(Call(Fn((V _arrowThis614, int _argc608, V _a610, V _a611, V _a612, V _a613, V[] _rest609) => {
MC[] _mc616 = _mc;
V t_615 = default;
t_615 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_615, "to", ref _mc616[345], ((V)(150D)), Lit(ref _sh[327], _ln[327], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc616[346], ((V)(375D)), Lit(ref _sh[326], _ln[326], ((V)(0.26)), ((V)(0.5)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc616[347], ((V)("emit")), ((V)("pljuice")), ((V)("body")), ((V)(4D))), "wait", ref _mc616[348], ((V)(220D)));
InvokeC(t_615, "to", ref _mc616[349], ((V)(120D)), Lit(ref _sh[328], _ln[328], ((V)((-0.15))), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
Call(jelly_54, V.Undef, t_615, ((V)(0.4)), ((V)(3D)), ((V)(260D)), ((V)("stw")));
Call(jelly_54, V.Undef, t_615, ((V)(0.07)), ((V)(2D)), ((V)(240D)));
InvokeC(InvokeC(t_615, "to", ref _mc616[350], ((V)(260D)), Lit(ref _sh[330], _ln[330], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc616[351], ((V)(700D)), Lit(ref _sh[329], _ln[329], ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_615);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed so the plum juice runs and his dusty bloom rubs shiny, then he springs back and his stem wobbles."))), Arr(Call(Fn((V _arrowThis623, int _argc617, V _a619, V _a620, V _a621, V _a622, V[] _rest618) => {
MC[] _mc625 = _mc;
V t_624 = default;
t_624 = Call(TL_45, V.Undef);
InvokeC(t_624, "to", ref _mc625[352], ((V)(320D)), Call(o_48, V.Undef, Call(hand_46, V.Undef, ((V)(1D)), ((V)(7D)), ((V)(8D))), Lit(ref _sh[331], _ln[331], ((V)(26D)), ((V)(0.6)), ((V)((-0.1))))), ((V)("io")));
{
double i_626 = 0;
i_626 = 0D;
while (true) {
if (!((i_626 < 3D))) break;
InvokeC(InvokeC(t_624, "to", ref _mc625[353], ((V)(230D)), Lit(ref _sh[333], _ln[333], ((V)((-10D))), ((V)(10D)), ((V)((0.3 + (i_626 * 0.25))))), ((V)("io"))), "to", ref _mc625[354], ((V)(230D)), Lit(ref _sh[332], _ln[332], ((V)((-5D))), ((V)(6D))), ((V)("io")));
i_626++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_624, "to", ref _mc625[355], ((V)(320D)), Call(o_48, V.Undef, NOHANDS_49, Lit(ref _sh[337], _ln[337], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D)))), ((V)("io"))), "e", ref _mc625[356], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "wait", ref _mc625[357], ((V)(300D))), "to", ref _mc625[358], ((V)(340D)), Lit(ref _sh[336], _ln[336], ((V)(60D)), ((V)(150D)), ((V)((-4D))), ((V)(1D))), ((V)("io"))), "wait", ref _mc625[359], ((V)(450D))), "to", ref _mc625[360], ((V)(320D)), Lit(ref _sh[335], _ln[335], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc625[361], ((V)(1500D)), Lit(ref _sh[334], _ln[334], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_624, "wait", ref _mc625[362], ((V)(200D))), "rest", ref _mc625[363], ((V)(450D))), "done", ref _mc625[364]);
return default;
}, 0, "", true), V.Undef), ((V)("Polish")), ((V)("Rubs the dusty bloom off his tummy in little circles until he shines, strikes a pose, and the bloom slowly comes back."))), Lit(ref _sh[338], _ln[338], ((V)(0.6)), ((V)(0.3))), Call(relK_62, V.Undef, ((V)("stw")), ((V)(0.5)), Arr(((V)("pljuice")), ((V)("head")), ((V)(3D))))), Lit(ref _sh[362], _ln[362], Arr(Call(Fn((V _arrowThis634, int _argc628, V _a630, V _a631, V _a632, V _a633, V[] _rest629) => {
MC[] _mc637 = _mc;
V t_635 = default;
V a_636 = default;
t_635 = Call(TL_45, V.Undef, Lit(ref _sh[340], _ln[340], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
a_636 = Call(spinR_63, V.Undef, t_635, ((V)(700D)), ((V)(360D)), Lit(ref _sh[341], _ln[341], ((V)(50D)), ((V)(50D)), ((V)(1D))));
InvokeC(InvokeC(InvokeC(t_635, "at", ref _mc637[365], Add(a_636, ((V)(701D)))), "e", ref _mc637[366], ((V)("emit")), ((V)("zest")), ((V)("head")), ((V)(4D))), "to", ref _mc637[367], ((V)(200D)), Lit(ref _sh[342], _ln[342], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(hopC_59, V.Undef, t_635, ((V)(8D)), Lit(ref _sh[345], _ln[345], Lit(ref _sh[343], _ln[343], ((V)(0.4))), Lit(ref _sh[344], _ln[344], ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("zest")), ((V)("head")), ((V)(3D))))));
return Call(loopN_58, V.Undef, InvokeC(t_635, "rest", ref _mc637[368], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("A zippy spin that sprays zesty mist, then a quick hop."))), Arr(Call(Fn((V _arrowThis644, int _argc638, V _a640, V _a641, V _a642, V _a643, V[] _rest639) => {
MC[] _mc646 = _mc;
V t_645 = default;
t_645 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_645, "wait", ref _mc646[369], ((V)(150D))), "to", ref _mc646[370], ((V)(70D)), Lit(ref _sh[347], _ln[347], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)((-0.1))), ((V)(3D)), ((V)(1.2))), ((V)("o"))), "e", ref _mc646[371], ((V)("emit")), ((V)("zest")), ((V)("head")), ((V)(6D))), "to", ref _mc646[372], ((V)(300D)), Lit(ref _sh[346], _ln[346], ((V)(0D)), ((V)(0.04))), ((V)("i")));
InvokeC(InvokeC(InvokeC(InvokeC(t_645, "to", ref _mc646[373], ((V)(240D)), Lit(ref _sh[351], _ln[351], ((V)(0D))), ((V)("io"))), "to", ref _mc646[374], ((V)(300D)), Lit(ref _sh[350], _ln[350], ((V)((-0.8)))), ((V)("io"))), "to", ref _mc646[375], ((V)(300D)), Lit(ref _sh[349], _ln[349], ((V)(0.8))), ((V)("io"))), "to", ref _mc646[376], ((V)(300D)), Lit(ref _sh[348], _ln[348], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_645, "rest", ref _mc646[377], ((V)(400D))), "done", ref _mc646[378]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Jumps with a burst of zesty spray, her leaves flapping, and looks around."))), Arr(Call(Fn((V _arrowThis653, int _argc647, V _a649, V _a650, V _a651, V _a652, V[] _rest648) => {
MC[] _mc655 = _mc;
V t_654 = default;
t_654 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_654, "to", ref _mc655[379], ((V)(150D)), Lit(ref _sh[353], _ln[353], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc655[380], ((V)(375D)), Lit(ref _sh[352], _ln[352], ((V)(0.24)), ((V)(0.9)), ((V)(22D)), ((V)(22D)), ((V)(0.4))), ((V)("io"))), "e", ref _mc655[381], ((V)("emit")), ((V)("zest")), ((V)("head")), ((V)(6D))), "wait", ref _mc655[382], ((V)(220D)));
InvokeC(t_654, "to", ref _mc655[383], ((V)(120D)), Lit(ref _sh[354], _ln[354], ((V)((-0.15))), ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
Call(jelly_54, V.Undef, t_654, ((V)(0.08)), ((V)(3D)), ((V)(240D)));
InvokeC(t_654, "to", ref _mc655[384], ((V)(240D)), Lit(ref _sh[355], _ln[355], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_654);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed so her peel spritzes zesty mist, then she pops back."))), Arr(Call(Fn((V _arrowThis662, int _argc656, V _a658, V _a659, V _a660, V _a661, V[] _rest657) => {
MC[] _mc664 = _mc;
V t_663 = default;
t_663 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(t_663, "to", ref _mc664[385], ((V)(1200D)), Lit(ref _sh[358], _ln[358], ((V)(1D)), ((V)(0.8))), ((V)("io"))), "to", ref _mc664[386], ((V)(1D)), Lit(ref _sh[357], _ln[357], ((V)((-1D)))), ((V)("l"))), "to", ref _mc664[387], ((V)(400D)), Lit(ref _sh[356], _ln[356], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_663, "to", ref _mc664[388], ((V)(300D)), Lit(ref _sh[360], _ln[360], ((V)(0.08)), ((V)(0.6)), ((V)(0.3))), ((V)("io"))), "e", ref _mc664[389], ((V)("emit")), ((V)("zest")), ((V)("head")), ((V)(2D))), "wait", ref _mc664[390], ((V)(300D))), "to", ref _mc664[391], ((V)(300D)), Lit(ref _sh[359], _ln[359], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_663, "wait", ref _mc664[392], ((V)(200D))), "rest", ref _mc664[393], ((V)(450D))), "done", ref _mc664[394]);
return default;
}, 0, "", true), V.Undef), ((V)("Zesty sniff")), ((V)("Twirls her leaves round, then breathes in her own zesty smell with a happy sigh."))), Lit(ref _sh[361], _ln[361], ((V)(0.6)), ((V)(0.3))), Call(relK_62, V.Undef, ((V)("lf")), ((V)(1D)), Arr(((V)("zest")), ((V)("head")), ((V)(5D))))), Lit(ref _sh[387], _ln[387], Arr(Call(Fn((V _arrowThis671, int _argc665, V _a667, V _a668, V _a669, V _a670, V[] _rest666) => {
MC[] _mc673 = _mc;
V t_672 = default;
t_672 = Call(TL_45, V.Undef, Lit(ref _sh[363], _ln[363], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(InvokeC(InvokeC(t_672, "to", ref _mc673[395], ((V)(140D)), Lit(ref _sh[366], _ln[366], ((V)(0.06))), ((V)("o"))), "to", ref _mc673[396], ((V)(160D)), Lit(ref _sh[365], _ln[365], ((V)((-0.04)))), ((V)("o"))), "e", ref _mc673[397], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _mc673[398], ((V)(200D)), Lit(ref _sh[364], _ln[364], ((V)(0D))), ((V)("io")));
Call(hopC_59, V.Undef, t_672, ((V)(8D)), Lit(ref _sh[369], _ln[369], (true ? V.True : V.False), Lit(ref _sh[367], _ln[367], ((V)(1D))), Lit(ref _sh[368], _ln[368], ((V)(0D)))));
Call(land_55, V.Undef, t_672, ((V)(0.06)), ((V)(2D)), ((V)(220D)));
Call(swing_52, V.Undef, t_672, ((V)(900D)), ((V)(2D)), Lit(ref _sh[370], _ln[370], ((V)(4D)), ((V)(0.6))), ((V)("io")));
return Call(loopN_58, V.Undef, InvokeC(t_672, "rest", ref _mc673[399], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("A crisp little bounce with a sparkle, a hop and a cheerful sway of her leaf."))), Arr(Call(Fn((V _arrowThis680, int _argc674, V _a676, V _a677, V _a678, V _a679, V[] _rest675) => {
MC[] _mc682 = _mc;
V t_681 = default;
t_681 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(t_681, "wait", ref _mc682[400], ((V)(150D))), "to", ref _mc682[401], ((V)(80D)), Lit(ref _sh[371], _ln[371], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(1D)), ((V)((-0.06)))), ((V)("o"))), "wait", ref _mc682[402], ((V)(300D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_681, "to", ref _mc682[403], ((V)(260D)), Lit(ref _sh[375], _ln[375], ((V)((-0.9))), ((V)((-0.2)))), ((V)("io"))), "wait", ref _mc682[404], ((V)(200D))), "to", ref _mc682[405], ((V)(260D)), Lit(ref _sh[374], _ln[374], ((V)(0.9)), ((V)(0.2))), ((V)("io"))), "wait", ref _mc682[406], ((V)(200D))), "to", ref _mc682[407], ((V)(300D)), Lit(ref _sh[373], _ln[373], ((V)(0D)), ((V)(0D)), ((V)(0.8)), ((V)((-0.12)))), ((V)("io"))), "wait", ref _mc682[408], ((V)(250D))), "to", ref _mc682[409], ((V)(300D)), Lit(ref _sh[372], _ln[372], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_681, "rest", ref _mc682[410], ((V)(400D))), "done", ref _mc682[411]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Freezes, then checks herself all over for worms - none, phew."))), Arr(Call(Fn((V _arrowThis689, int _argc683, V _a685, V _a686, V _a687, V _a688, V[] _rest684) => {
MC[] _mc691 = _mc;
V t_690 = default;
t_690 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_690, "to", ref _mc691[412], ((V)(150D)), Lit(ref _sh[377], _ln[377], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc691[413], ((V)(375D)), Lit(ref _sh[376], _ln[376], ((V)(0.2)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc691[414], ((V)("emit")), ((V)("apjuice")), ((V)("body")), ((V)(3D))), "wait", ref _mc691[415], ((V)(200D)));
InvokeC(t_690, "to", ref _mc691[416], ((V)(110D)), Lit(ref _sh[378], _ln[378], ((V)((-0.12))), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
Call(jelly_54, V.Undef, t_690, ((V)(0.05)), ((V)(2D)), ((V)(220D)));
InvokeC(t_690, "to", ref _mc691[417], ((V)(240D)), Lit(ref _sh[379], _ln[379], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_690);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("A crisp apple squashes less - a little juice and a quick bounce back."))), Arr(Call(Fn((V _arrowThis698, int _argc692, V _a694, V _a695, V _a696, V _a697, V[] _rest693) => {
MC[] _mc700 = _mc;
V t_699 = default;
t_699 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_699, "to", ref _mc700[418], ((V)(320D)), Call(o_48, V.Undef, Call(both_47, V.Undef, ((V)(6D)), ((V)(8D))), Lit(ref _sh[385], _ln[385], ((V)(22D)), ((V)(22D)), ((V)(0.6)), ((V)((-0.08))))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[383], _ln[383], ((V)(6D)), ((V)(10D))), Lit(ref _sh[384], _ln[384], ((V)(10D)), ((V)(6D))), ((V)("io"))), "to", ref _mc700[419], ((V)(300D)), Call(o_48, V.Undef, NOHANDS_49, Lit(ref _sh[382], _ln[382], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))), ((V)("io"))), "e", ref _mc700[420], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "to", ref _mc700[421], ((V)(200D)), Lit(ref _sh[381], _ln[381], ((V)(0.6))), ((V)("io"))), "to", ref _mc700[422], ((V)(300D)), Lit(ref _sh[380], _ln[380], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_699, "wait", ref _mc700[423], ((V)(200D))), "rest", ref _mc700[424], ((V)(450D))), "done", ref _mc700[425]);
return default;
}, 0, "", true), V.Undef), ((V)("Polish")), ((V)("Polishes herself with both paws until she shines and sparkles."))), Lit(ref _sh[386], _ln[386], ((V)(0.5))), Call(relK_62, V.Undef, ((V)("lf")), ((V)(1D)), Arr(((V)("apjuice")), ((V)("head")), ((V)(2D))))), Lit(ref _sh[413], _ln[413], Arr(Call(Fn((V _arrowThis707, int _argc701, V _a703, V _a704, V _a705, V _a706, V[] _rest702) => {
MC[] _mc709 = _mc;
V t_708 = default;
t_708 = Call(TL_45, V.Undef, Lit(ref _sh[388], _ln[388], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(InvokeC(t_708, "to", ref _mc709[426], ((V)(400D)), Lit(ref _sh[391], _ln[391], ((V)((-28D))), ((V)((-4D))), ((V)(40D))), ((V)("io"))), "to", ref _mc709[427], ((V)(500D)), Lit(ref _sh[390], _ln[390], ((V)(28D)), ((V)(4D)), ((V)(0D)), ((V)(40D))), ((V)("io"))), "to", ref _mc709[428], ((V)(400D)), Lit(ref _sh[389], _ln[389], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(hopC_59, V.Undef, t_708, ((V)(7D)), Lit(ref _sh[394], _ln[394], Lit(ref _sh[392], _ln[392], ((V)(0.6))), Lit(ref _sh[393], _ln[393], ((V)(0D)))));
return Call(loopN_58, V.Undef, InvokeC(t_708, "rest", ref _mc709[429], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Rocks and rolls on her round tummy from side to side, then a hop that spins her crown."))), Arr(Call(Fn((V _arrowThis716, int _argc710, V _a712, V _a713, V _a714, V _a715, V[] _rest711) => {
MC[] _mc718 = _mc;
V t_717 = default;
t_717 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_717, "wait", ref _mc718[430], ((V)(150D))), "to", ref _mc718[431], ((V)(80D)), Lit(ref _sh[400], _ln[400], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)((-0.06)))), ((V)("o"))), "to", ref _mc718[432], ((V)(700D)), Lit(ref _sh[399], _ln[399], ((V)((-360D))), ((V)((-10D)))), ((V)("io"))), "to", ref _mc718[433], ((V)(1D)), Lit(ref _sh[398], _ln[398], ((V)(0D))), ((V)("l"))), "to", ref _mc718[434], ((V)(300D)), Lit(ref _sh[397], _ln[397], ((V)(0.05))), ((V)("o"))), "to", ref _mc718[435], ((V)(400D)), Lit(ref _sh[396], _ln[396], ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc718[436], ((V)("blink"))), "to", ref _mc718[437], ((V)(300D)), Lit(ref _sh[395], _ln[395], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_717, "rest", ref _mc718[438], ((V)(400D))), "done", ref _mc718[439]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Startled, she rolls right over and back onto her feet, blinking."))), Arr(Call(Fn((V _arrowThis725, int _argc719, V _a721, V _a722, V _a723, V _a724, V[] _rest720) => {
MC[] _mc727 = _mc;
V t_726 = default;
t_726 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_726, "to", ref _mc727[440], ((V)(150D)), Lit(ref _sh[402], _ln[402], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc727[441], ((V)(375D)), Lit(ref _sh[401], _ln[401], ((V)(0.27)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc727[442], ((V)("emit")), ((V)("bljuice")), ((V)("body")), ((V)(3D))), "wait", ref _mc727[443], ((V)(220D)));
InvokeC(t_726, "to", ref _mc727[444], ((V)(120D)), Lit(ref _sh[403], _ln[403], ((V)((-0.16))), ((V)(0.8)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
Call(jelly_54, V.Undef, t_726, ((V)(0.08)), ((V)(3D)), ((V)(240D)));
InvokeC(t_726, "to", ref _mc727[445], ((V)(260D)), Lit(ref _sh[404], _ln[404], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_726);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed like a squishy berry, then she pops back and her crown flares."))), Arr(Call(Fn((V _arrowThis734, int _argc728, V _a730, V _a731, V _a732, V _a733, V[] _rest729) => {
MC[] _mc736 = _mc;
V t_735 = default;
t_735 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_735, "to", ref _mc736[446], ((V)(900D)), Lit(ref _sh[411], _ln[411], ((V)(360D)), ((V)(10D)), ((V)(0.6))), ((V)("io"))), "to", ref _mc736[447], ((V)(1D)), Lit(ref _sh[410], _ln[410], ((V)(0D))), ((V)("l"))), "wait", ref _mc736[448], ((V)(300D))), "to", ref _mc736[449], ((V)(900D)), Lit(ref _sh[409], _ln[409], ((V)((-360D))), ((V)(0D)), ((V)((-0.4)))), ((V)("io"))), "to", ref _mc736[450], ((V)(1D)), Lit(ref _sh[408], _ln[408], ((V)(0D))), ((V)("l"))), "to", ref _mc736[451], ((V)(300D)), Lit(ref _sh[407], _ln[407], ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc736[452], ((V)(500D)), Lit(ref _sh[406], _ln[406], ((V)(0.8))), ((V)("io"))), "to", ref _mc736[453], ((V)(400D)), Lit(ref _sh[405], _ln[405], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_735, "wait", ref _mc736[454], ((V)(200D))), "rest", ref _mc736[455], ((V)(450D))), "done", ref _mc736[456]);
return default;
}, 0, "", true), V.Undef), ((V)("Roll about")), ((V)("Rolls away a little, rolls back again and spins her crown."))), Lit(ref _sh[412], _ln[412], ((V)(0.5))), Call(relK_62, V.Undef, ((V)("crf")), ((V)(0.8)), Arr(((V)("bljuice")), ((V)("head")), ((V)(2D))))), Lit(ref _sh[434], _ln[434], Arr(Call(Fn((V _arrowThis743, int _argc737, V _a739, V _a740, V _a741, V _a742, V[] _rest738) => {
MC[] _mc745 = _mc;
V t_744 = default;
t_744 = Call(TL_45, V.Undef, Lit(ref _sh[414], _ln[414], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(t_744, "to", ref _mc745[457], ((V)(300D)), Call(o_48, V.Undef, Call(both_47, V.Undef, ((V)(6D)), ((V)(8D))), Lit(ref _sh[415], _ln[415], ((V)(22D)), ((V)(22D)))), ((V)("io")));
{
double i_746 = 0;
i_746 = 0D;
while (true) {
if (!((i_746 < 4D))) break;
InvokeC(InvokeC(InvokeC(t_744, "to", ref _mc745[458], ((V)(120D)), NewObj(2).PutK(((V)((NumTruthy((i_746 % 2D)) ? "hRy" : "hLy"))), ((V)(12D))).Put("sq", ((V)(0.03))).V, ((V)("o"))), "e", ref _mc745[459], ((V)("emit")), ((V)("knock")), ((V)("body")), ((V)(1D))), "to", ref _mc745[460], ((V)(160D)), Lit(ref _sh[416], _ln[416], ((V)(8D)), ((V)(8D)), ((V)(0D))), ((V)("io")));
i_746++;
}
}
InvokeC(t_744, "to", ref _mc745[461], ((V)(300D)), Call(o_48, V.Undef, NOHANDS_49, Lit(ref _sh[417], _ln[417], ((V)(0D)), ((V)(0D)))), ((V)("io")));
Call(swing_52, V.Undef, t_744, ((V)(1200D)), ((V)(3D)), Lit(ref _sh[418], _ln[418], ((V)(5D)), ((V)(1.5)), ((V)(0.6))), ((V)("io")));
return Call(loopN_58, V.Undef, InvokeC(t_744, "rest", ref _mc745[462], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Drums a little bongo beat on his hollow belly, then sways like a palm tree."))), Arr(Call(Fn((V _arrowThis754, int _argc748, V _a750, V _a751, V _a752, V _a753, V[] _rest749) => {
MC[] _mc756 = _mc;
V t_755 = default;
t_755 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_755, "wait", ref _mc756[463], ((V)(150D))), "to", ref _mc756[464], ((V)(70D)), Lit(ref _sh[419], _ln[419], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(1.2)), ((V)(1D)), ((V)((-0.06)))), ((V)("o"))), "e", ref _mc756[465], ((V)("emit")), ((V)("fibre")), ((V)("head")), ((V)(4D))), "wait", ref _mc756[466], ((V)(500D)));
InvokeC(InvokeC(t_755, "to", ref _mc756[467], ((V)(400D)), Lit(ref _sh[421], _ln[421], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc756[468], ((V)(300D)), Lit(ref _sh[420], _ln[420], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_755, "rest", ref _mc756[469], ((V)(400D))), "done", ref _mc756[470]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Every hair on him stands on end and a few fibres fly, then it all lies back down."))), Arr(Call(Fn((V _arrowThis763, int _argc757, V _a759, V _a760, V _a761, V _a762, V[] _rest758) => {
MC[] _mc765 = _mc;
V t_764 = default;
t_764 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_764, "to", ref _mc765[471], ((V)(150D)), Lit(ref _sh[423], _ln[423], ((V)((-0.04)))), ((V)("o"))), "to", ref _mc765[472], ((V)(325D)), Lit(ref _sh[422], _ln[422], ((V)(0.14)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc765[473], ((V)("emit")), ((V)("knock")), ((V)("head")), ((V)(1D))), "wait", ref _mc765[474], ((V)(200D)));
InvokeC(InvokeC(t_764, "to", ref _mc765[475], ((V)(110D)), Lit(ref _sh[424], _ln[424], ((V)((-0.08))), ((V)(0.8)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "e", ref _mc765[476], ((V)("emit")), ((V)("cocomilk")), ((V)("head")), ((V)(2D)));
Call(jelly_54, V.Undef, t_764, ((V)(0.04)), ((V)(2D)), ((V)(200D)));
InvokeC(t_764, "to", ref _mc765[477], ((V)(300D)), Lit(ref _sh[425], _ln[425], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_764);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("A hard nut hardly squashes - knock! - his hair puffs and a drop of coconut milk splashes."))), Arr(Call(Fn((V _arrowThis772, int _argc766, V _a768, V _a769, V _a770, V _a771, V[] _rest767) => {
MC[] _mc774 = _mc;
V t_773 = default;
t_773 = Call(TL_45, V.Undef);
InvokeC(InvokeC(t_773, "to", ref _mc774[478], ((V)(500D)), Lit(ref _sh[427], _ln[427], ((V)(24D)), ((V)(3D))), ((V)("io"))), "to", ref _mc774[479], ((V)(400D)), Lit(ref _sh[426], _ln[426], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_773, "to", ref _mc774[480], ((V)(320D)), Lit(ref _sh[428], _ln[428], ((V)(150D)), ((V)(0.15))), ((V)("io")));
{
double i_775 = 0;
i_775 = 0D;
while (true) {
if (!((i_775 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_773, "to", ref _mc774[481], ((V)(110D)), Lit(ref _sh[430], _ln[430], ((V)(138D)), ((V)(0.03))), ((V)("o"))), "e", ref _mc774[482], ((V)("emit")), ((V)("knock")), ((V)("head")), ((V)(1D))), "to", ref _mc774[483], ((V)(180D)), Lit(ref _sh[429], _ln[429], ((V)(150D)), ((V)(0D))), ((V)("io")));
i_775++;
}
}
InvokeC(InvokeC(InvokeC(t_773, "to", ref _mc774[484], ((V)(400D)), Lit(ref _sh[432], _ln[432], ((V)(0.9)), ((V)(0.25)), ((V)(0.3))), ((V)("io"))), "wait", ref _mc774[485], ((V)(300D))), "to", ref _mc774[486], ((V)(300D)), Lit(ref _sh[431], _ln[431], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_773, "wait", ref _mc774[487], ((V)(200D))), "rest", ref _mc774[488], ((V)(450D))), "done", ref _mc774[489]);
return default;
}, 0, "", true), V.Undef), ((V)("Knock knock")), ((V)("Knocks on his own head three times and listens - hollow! He grins."))), Lit(ref _sh[433], _ln[433], ((V)(0.6))), Call(relK_62, V.Undef, ((V)("fz")), ((V)(0.9)), Arr(((V)("fibre")), ((V)("head")), ((V)(3D))))), Lit(ref _sh[456], _ln[456], Arr(Call(Fn((V _arrowThis783, int _argc777, V _a779, V _a780, V _a781, V _a782, V[] _rest778) => {
MC[] _mc785 = _mc;
V t_784 = default;
t_784 = Call(TL_45, V.Undef, Lit(ref _sh[435], _ln[435], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(t_784, "to", ref _mc785[490], ((V)(300D)), Lit(ref _sh[436], _ln[436], ((V)(9D)), ((V)(1.2)), ((V)(40D))), ((V)("o")));
Call(jelly_54, V.Undef, t_784, ((V)(9D)), ((V)(4D)), ((V)(420D)), ((V)("tilt")));
InvokeC(t_784, "to", ref _mc785[491], ((V)(200D)), Lit(ref _sh[437], _ln[437], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(hopC_59, V.Undef, t_784, ((V)(6D)), Lit(ref _sh[440], _ln[440], Lit(ref _sh[438], _ln[438], ((V)(1D))), Lit(ref _sh[439], _ln[439], ((V)(0D)))));
return Call(loopN_58, V.Undef, InvokeC(t_784, "rest", ref _mc785[492], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Tips over on his round bottom and wobbles back like a roly-poly, then a happy hop."))), Arr(Call(Fn((V _arrowThis792, int _argc786, V _a788, V _a789, V _a790, V _a791, V[] _rest787) => {
MC[] _mc794 = _mc;
V t_793 = default;
t_793 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_793, "wait", ref _mc794[493], ((V)(150D))), "to", ref _mc794[494], ((V)(80D)), Lit(ref _sh[447], _ln[447], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(60D)), ((V)(60D))), ((V)("o"))), "to", ref _mc794[495], ((V)(260D)), Lit(ref _sh[446], _ln[446], ((V)((-16D))), ((V)((-2D)))), ((V)("o"))), "to", ref _mc794[496], ((V)(300D)), Lit(ref _sh[445], _ln[445], ((V)(14D)), ((V)(2D))), ((V)("io"))), "to", ref _mc794[497], ((V)(260D)), Lit(ref _sh[444], _ln[444], ((V)((-8D))), ((V)((-1D)))), ((V)("io"))), "to", ref _mc794[498], ((V)(240D)), Lit(ref _sh[443], _ln[443], ((V)(4D)), ((V)(0D))), ((V)("io"))), "to", ref _mc794[499], ((V)(200D)), Lit(ref _sh[442], _ln[442], ((V)(0D))), ((V)("io"))), "to", ref _mc794[500], ((V)(300D)), Lit(ref _sh[441], _ln[441], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_793, "rest", ref _mc794[501], ((V)(400D))), "done", ref _mc794[502]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Wobbles wildly, arms out, nearly topples over - and rights himself."))), Arr(Call(Fn((V _arrowThis801, int _argc795, V _a797, V _a798, V _a799, V _a800, V[] _rest796) => {
MC[] _mc803 = _mc;
V t_802 = default;
t_802 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_802, "to", ref _mc803[503], ((V)(150D)), Lit(ref _sh[449], _ln[449], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc803[504], ((V)(400D)), Lit(ref _sh[448], _ln[448], ((V)(0.24)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc803[505], ((V)("emit")), ((V)("pearjuice")), ((V)("body")), ((V)(3D))), "wait", ref _mc803[506], ((V)(220D)));
InvokeC(t_802, "to", ref _mc803[507], ((V)(120D)), Lit(ref _sh[450], _ln[450], ((V)((-0.14))), ((V)(0D)), ((V)(1D)), ((V)(0.3)), ((V)(1D))), ((V)("o")));
Call(jelly_54, V.Undef, t_802, ((V)(6D)), ((V)(3D)), ((V)(360D)), ((V)("tilt")));
InvokeC(t_802, "to", ref _mc803[508], ((V)(240D)), Lit(ref _sh[451], _ln[451], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_802);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed (a little pear juice), then he springs back and wobbles on his bottom."))), Arr(Call(Fn((V _arrowThis810, int _argc804, V _a806, V _a807, V _a808, V _a809, V[] _rest805) => {
MC[] _mc812 = _mc;
V t_811 = default;
t_811 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(t_811, "to", ref _mc812[509], ((V)(700D)), Lit(ref _sh[453], _ln[453], ((V)(15D)), ((V)(2D)), ((V)(0.4))), ((V)("io"))), "wait", ref _mc812[510], ((V)(200D))), "to", ref _mc812[511], ((V)(200D)), Lit(ref _sh[452], _ln[452], ((V)((-6D))), ((V)((-1D))), ((V)(0D)), ((V)(0.5))), ((V)("o")));
Call(jelly_54, V.Undef, t_811, ((V)(6D)), ((V)(3D)), ((V)(400D)), ((V)("tilt")));
InvokeC(t_811, "to", ref _mc812[512], ((V)(300D)), Lit(ref _sh[454], _ln[454], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_811, "wait", ref _mc812[513], ((V)(200D))), "rest", ref _mc812[514], ((V)(450D))), "done", ref _mc812[515]);
return default;
}, 0, "", true), V.Undef), ((V)("Wobble")), ((V)("Leans further and further over... and springs back upright with a wobble."))), Lit(ref _sh[455], _ln[455], ((V)(0.5))), Call(relK_62, V.Undef, ((V)("tilt")), ((V)(8D)), Arr(((V)("pearjuice")), ((V)("head")), ((V)(2D))))), Lit(ref _sh[481], _ln[481], Arr(Call(Fn((V _arrowThis819, int _argc813, V _a815, V _a816, V _a817, V _a818, V[] _rest814) => {
MC[] _mc821 = _mc;
V t_820 = default;
t_820 = Call(TL_45, V.Undef, Lit(ref _sh[457], _ln[457], ((V)(1D)), ((V)(1D)), ((V)(0.2))));
InvokeC(InvokeC(InvokeC(t_820, "to", ref _mc821[516], ((V)(400D)), Lit(ref _sh[459], _ln[459], ((V)((-0.16))), ((V)(0.6)), ((V)(40D)), ((V)((-10D)))), ((V)("io"))), "wait", ref _mc821[517], ((V)(200D))), "to", ref _mc821[518], ((V)(400D)), Lit(ref _sh[458], _ln[458], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_820, "to", ref _mc821[519], ((V)(200D)), Lit(ref _sh[463], _ln[463], ((V)(1D))), ((V)("o"))), "e", ref _mc821[520], ((V)("emit")), ((V)("arils")), ((V)("head")), ((V)(4D))), "to", ref _mc821[521], ((V)(400D)), Lit(ref _sh[462], _ln[462], ((V)(0D))), ((V)("io"))), "to", ref _mc821[522], ((V)(800D)), Lit(ref _sh[461], _ln[461], ((V)(0.8))), ((V)("io"))), "to", ref _mc821[523], ((V)(500D)), Lit(ref _sh[460], _ln[460], ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, InvokeC(t_820, "rest", ref _mc821[524], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("A dignified royal nod, then his crown flares and a shower of ruby seeds sparkles out."))), Arr(Call(Fn((V _arrowThis828, int _argc822, V _a824, V _a825, V _a826, V _a827, V[] _rest823) => {
MC[] _mc830 = _mc;
V t_829 = default;
t_829 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_829, "wait", ref _mc830[525], ((V)(150D))), "to", ref _mc830[526], ((V)(80D)), Lit(ref _sh[464], _ln[464], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(1.1)), ((V)((-0.06)))), ((V)("o"))), "e", ref _mc830[527], ((V)("emit")), ((V)("arils")), ((V)("head")), ((V)(5D))), "wait", ref _mc830[528], ((V)(300D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_829, "to", ref _mc830[529], ((V)(320D)), Lit(ref _sh[468], _ln[468], ((V)(150D)), ((V)(150D)), ((V)((-0.8)))), ((V)("io"))), "to", ref _mc830[530], ((V)(400D)), Lit(ref _sh[467], _ln[467], ((V)(0D)), ((V)(0.3))), ((V)("io"))), "to", ref _mc830[531], ((V)(300D)), Lit(ref _sh[466], _ln[466], ((V)(0D))), ((V)("io"))), "to", ref _mc830[532], ((V)(300D)), Lit(ref _sh[465], _ln[465], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_829, "rest", ref _mc830[533], ((V)(400D))), "done", ref _mc830[534]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("His crown flares and seeds burst out - he composes himself and straightens his crown."))), Arr(Call(Fn((V _arrowThis837, int _argc831, V _a833, V _a834, V _a835, V _a836, V[] _rest832) => {
MC[] _mc839 = _mc;
V t_838 = default;
t_838 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(t_838, "to", ref _mc839[535], ((V)(150D)), Lit(ref _sh[470], _ln[470], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc839[536], ((V)(400D)), Lit(ref _sh[469], _ln[469], ((V)(0.23)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "wait", ref _mc839[537], ((V)(220D)));
InvokeC(InvokeC(t_838, "to", ref _mc839[538], ((V)(120D)), Lit(ref _sh[471], _ln[471], ((V)((-0.13))), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "e", ref _mc839[539], ((V)("emit")), ((V)("arils")), ((V)("head")), ((V)(6D)));
Call(jelly_54, V.Undef, t_838, ((V)(0.06)), ((V)(2D)), ((V)(260D)));
InvokeC(t_838, "to", ref _mc839[540], ((V)(300D)), Lit(ref _sh[472], _ln[472], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_838);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed, then he springs back and his crown sprays ruby seeds."))), Arr(Call(Fn((V _arrowThis846, int _argc840, V _a842, V _a843, V _a844, V _a845, V[] _rest841) => {
MC[] _mc848 = _mc;
V t_847 = default;
t_847 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_847, "to", ref _mc848[541], ((V)(340D)), Lit(ref _sh[479], _ln[479], ((V)(150D)), ((V)(150D)), ((V)((-0.9)))), ((V)("io"))), "osc", ((V)(900D)), ((V)(2D)), Lit(ref _sh[477], _ln[477], ((V)(0.3))), Lit(ref _sh[478], _ln[478], ((V)((-0.2)))), ((V)("io"))), "to", ref _mc848[542], ((V)(300D)), Lit(ref _sh[476], _ln[476], ((V)(0D))), ((V)("io"))), "to", ref _mc848[543], ((V)(300D)), Lit(ref _sh[475], _ln[475], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc848[544], ((V)(400D)), Lit(ref _sh[474], _ln[474], ((V)(0.08)), ((V)(0.6)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc848[545], ((V)(400D))), "to", ref _mc848[546], ((V)(300D)), Lit(ref _sh[473], _ln[473], ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_847, "wait", ref _mc848[547], ((V)(200D))), "rest", ref _mc848[548], ((V)(450D))), "done", ref _mc848[549]);
return default;
}, 0, "", true), V.Undef), ((V)("Crown adjust")), ((V)("Straightens his crown just so with both paws, then lifts his chin like a king."))), Lit(ref _sh[480], _ln[480], ((V)(0.5))), Call(relK_62, V.Undef, ((V)("crf")), ((V)(1D)), Arr(((V)("arils")), ((V)("head")), ((V)(4D))))), Lit(ref _sh[501], _ln[501], Arr(Call(Fn((V _arrowThis855, int _argc849, V _a851, V _a852, V _a853, V _a854, V[] _rest850) => {
MC[] _mc857 = _mc;
V t_856 = default;
t_856 = Call(TL_45, V.Undef, Lit(ref _sh[482], _ln[482], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(InvokeC(InvokeC(InvokeC(t_856, "to", ref _mc857[550], ((V)(300D)), Lit(ref _sh[486], _ln[486], ((V)((-6D))), ((V)((-3D))), ((V)(150D)), ((V)(20D)), ((V)(1D))), ((V)("io"))), "to", ref _mc857[551], ((V)(240D)), Lit(ref _sh[485], _ln[485], ((V)(0.5))), ((V)("o"))), "to", ref _mc857[552], ((V)(300D)), Lit(ref _sh[484], _ln[484], ((V)(0D))), ((V)("io"))), "to", ref _mc857[553], ((V)(300D)), Lit(ref _sh[483], _ln[483], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(hopC_59, V.Undef, t_856, ((V)(7D)), Lit(ref _sh[487], _ln[487], Arr(Arr(((V)("emit")), ((V)("mjuice")), ((V)("head")), ((V)(2D))))));
return Call(loopN_58, V.Undef, InvokeC(t_856, "rest", ref _mc857[554], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("A dramatic leaf flip like tossing her hair, then a sunny hop."))), Arr(Call(Fn((V _arrowThis864, int _argc858, V _a860, V _a861, V _a862, V _a863, V[] _rest859) => {
MC[] _mc866 = _mc;
V t_865 = default;
t_865 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_865, "wait", ref _mc866[555], ((V)(150D))), "to", ref _mc866[556], ((V)(100D)), Lit(ref _sh[490], _ln[490], ((V)(1D)), ((V)(0.6)), ((V)(0.6)), ((V)(1D))), ((V)("o"))), "to", ref _mc866[557], ((V)(320D)), Call(o_48, V.Undef, Call(hand_46, V.Undef, ((V)(1D)), ((V)(10D)), ((V)((-12D)))), Lit(ref _sh[489], _ln[489], ((V)(30D)), ((V)(3D)), ((V)(3D)))), ((V)("io"))), "wait", ref _mc866[558], ((V)(500D))), "to", ref _mc866[559], ((V)(400D)), Call(o_48, V.Undef, NOHANDS_49, Lit(ref _sh[488], _ln[488], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D)))), ((V)("io")));
return InvokeC(InvokeC(t_865, "rest", ref _mc866[560], ((V)(400D))), "done", ref _mc866[561]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("A big dramatic gasp with a paw to her cheek - then she smiles as if nothing happened."))), Arr(Call(Fn((V _arrowThis873, int _argc867, V _a869, V _a870, V _a871, V _a872, V[] _rest868) => {
MC[] _mc875 = _mc;
V t_874 = default;
t_874 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_874, "to", ref _mc875[562], ((V)(150D)), Lit(ref _sh[492], _ln[492], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc875[563], ((V)(400D)), Lit(ref _sh[491], _ln[491], ((V)(0.27)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc875[564], ((V)("emit")), ((V)("mjuice")), ((V)("body")), ((V)(4D))), "wait", ref _mc875[565], ((V)(220D)));
InvokeC(t_874, "to", ref _mc875[566], ((V)(130D)), Lit(ref _sh[493], _ln[493], ((V)((-0.15))), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
Call(jelly_54, V.Undef, t_874, ((V)(0.08)), ((V)(3D)), ((V)(260D)));
InvokeC(t_874, "to", ref _mc875[567], ((V)(240D)), Lit(ref _sh[494], _ln[494], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_874);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed so the mango juice runs, then she bounces back."))), Arr(Call(Fn((V _arrowThis882, int _argc876, V _a878, V _a879, V _a880, V _a881, V[] _rest877) => {
MC[] _mc884 = _mc;
V t_883 = default;
t_883 = Call(TL_45, V.Undef);
InvokeC(InvokeC(Invoke(InvokeC(t_883, "to", ref _mc884[568], ((V)(600D)), Lit(ref _sh[499], _ln[499], ((V)((-4D))), ((V)((-4D))), ((V)(0.1)), ((V)(1D)), ((V)(120D)), ((V)(120D)), ((V)(0.8))), ((V)("io"))), "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[497], _ln[497], ((V)(0.6))), Lit(ref _sh[498], _ln[498], ((V)(0.1))), ((V)("io"))), "to", ref _mc884[569], ((V)(500D)), Lit(ref _sh[496], _ln[496], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc884[570], ((V)(400D)), Lit(ref _sh[495], _ln[495], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_883, "wait", ref _mc884[571], ((V)(200D))), "rest", ref _mc884[572], ((V)(450D))), "done", ref _mc884[573]);
return default;
}, 0, "", true), V.Undef), ((V)("Sunbathe")), ((V)("Leans back with her paws behind her head and sunbathes, ripening to a blush."))), Lit(ref _sh[500], _ln[500], ((V)(0.6)), ((V)(0.5))), Call(relK_62, V.Undef, ((V)("lf")), ((V)(1D)), Arr(((V)("mjuice")), ((V)("head")), ((V)(3D))))), Lit(ref _sh[527], _ln[527], Arr(Call(Fn((V _arrowThis891, int _argc885, V _a887, V _a888, V _a889, V _a890, V[] _rest886) => {
MC[] _mc894 = _mc;
V t_892 = default;
V a_893 = default;
t_892 = Call(TL_45, V.Undef, Lit(ref _sh[502], _ln[502], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
InvokeC(Invoke(InvokeC(t_892, "to", ref _mc894[574], ((V)(200D)), Lit(ref _sh[506], _ln[506], ((V)(1D))), ((V)("io"))), "osc", ((V)(800D)), ((V)(4D)), Lit(ref _sh[504], _ln[504], ((V)(4D))), Lit(ref _sh[505], _ln[505], ((V)((-4D)))), ((V)("io"))), "to", ref _mc894[575], ((V)(150D)), Lit(ref _sh[503], _ln[503], ((V)(0D))), ((V)("io")));
a_893 = Call(spinR_63, V.Undef, t_892, ((V)(800D)), ((V)(360D)), Lit(ref _sh[507], _ln[507], ((V)(120D)), ((V)(120D)), ((V)(0.6))));
InvokeC(InvokeC(InvokeC(t_892, "at", ref _mc894[576], Add(a_893, ((V)(801D)))), "e", ref _mc894[577], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "to", ref _mc894[578], ((V)(260D)), Lit(ref _sh[508], _ln[508], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, InvokeC(t_892, "rest", ref _mc894[579], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("A jiggly shimmy (every bead wobbles), then a jazz-hands spin with sparkles."))), Arr(Call(Fn((V _arrowThis901, int _argc895, V _a897, V _a898, V _a899, V _a900, V[] _rest896) => {
MC[] _mc903 = _mc;
V t_902 = default;
t_902 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_902, "wait", ref _mc903[580], ((V)(150D))), "to", ref _mc903[581], ((V)(70D)), Lit(ref _sh[510], _ln[510], ((V)(1D)), ((V)(0.5)), ((V)(0.7)), ((V)(1.5)), ((V)((-0.1))), ((V)(4D))), ((V)("o"))), "e", ref _mc903[582], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "to", ref _mc903[583], ((V)(320D)), Lit(ref _sh[509], _ln[509], ((V)(0D)), ((V)(0.05))), ((V)("i")));
InvokeC(InvokeC(t_902, "to", ref _mc903[584], ((V)(700D)), Lit(ref _sh[512], _ln[512], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc903[585], ((V)(300D)), Lit(ref _sh[511], _ln[511], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(t_902, "rest", ref _mc903[586], ((V)(400D))), "done", ref _mc903[587]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Jumps with every bead on her jiggling and a burst of sparkles."))), Arr(Call(Fn((V _arrowThis910, int _argc904, V _a906, V _a907, V _a908, V _a909, V[] _rest905) => {
MC[] _mc912 = _mc;
V t_911 = default;
t_911 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_911, "to", ref _mc912[588], ((V)(150D)), Lit(ref _sh[514], _ln[514], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc912[589], ((V)(375D)), Lit(ref _sh[513], _ln[513], ((V)(0.27)), ((V)(0.6)), ((V)(0.9)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "e", ref _mc912[590], ((V)("emit")), ((V)("rzjuice")), ((V)("body")), ((V)(4D))), "wait", ref _mc912[591], ((V)(220D)));
InvokeC(InvokeC(t_911, "to", ref _mc912[592], ((V)(130D)), Lit(ref _sh[516], _ln[516], ((V)((-0.15))), ((V)(1.4)), ((V)(0D)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "to", ref _mc912[593], ((V)(800D)), Lit(ref _sh[515], _ln[515], ((V)(0D))), ((V)("io")));
InvokeC(t_911, "to", ref _mc912[594], ((V)(240D)), Lit(ref _sh[517], _ln[517], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_58, V.Undef, t_911);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed so the raspberry juice runs, then all her beads wobble back."))), Arr(Call(Fn((V _arrowThis919, int _argc913, V _a915, V _a916, V _a917, V _a918, V[] _rest914) => {
MC[] _mc921 = _mc;
V t_920 = default;
t_920 = Call(TL_45, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_920, "to", ref _mc921[595], ((V)(300D)), Lit(ref _sh[523], _ln[523], ((V)(120D)), ((V)(120D)), ((V)(0.5))), ((V)("io"))), "osc", ((V)(800D)), ((V)(4D)), Lit(ref _sh[521], _ln[521], ((V)(2D)), ((V)((-2D))), ((V)(0.6))), Lit(ref _sh[522], _ln[522], ((V)((-1D))), ((V)(1D)), ((V)(0.2))), ((V)("io"))), "to", ref _mc921[596], ((V)(300D)), Call(o_48, V.Undef, NOHANDS_49, Lit(ref _sh[520], _ln[520], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))), ((V)("io"))), "e", ref _mc921[597], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "to", ref _mc921[598], ((V)(600D)), Lit(ref _sh[519], _ln[519], ((V)(0.8))), ((V)("io"))), "to", ref _mc921[599], ((V)(400D)), Lit(ref _sh[518], _ln[518], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_920, "wait", ref _mc921[600], ((V)(200D))), "rest", ref _mc921[601], ((V)(450D))), "done", ref _mc921[602]);
return default;
}, 0, "", true), V.Undef), ((V)("Sparkle")), ((V)("Jazz hands with a jiggle, a burst of sparkles and a twirl of her leafy top."))), Lit(ref _sh[524], _ln[524], ((V)(0.6))), Call(relK_62, V.Undef, ((V)("jig")), ((V)(1.2)), Arr(((V)("rzjuice")), ((V)("head")), ((V)(3D))), Lit(ref _sh[526], _ln[526], Lit(ref _sh[525], _ln[525], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.07)), ((V)("io"))), Arr(((V)(410D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(150D)), ((V)(1.4)), ((V)("o"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(1D)), ((V)("o"))), Arr(((V)(800D)), ((V)(1D))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io")))))))));
InvokeC(KEYS_11, "forEach", ref _mc78[603], Fn((V _arrowThis929, int _argc922, V k_928, V _a925, V _a926, V _a927, V[] _rest923) => {
IC[] _ic938 = _ic;
V M_930 = default;
V r_931 = default;
V ch_932 = default;
V a_933 = default;
V em_934 = default;
V x_935 = default;
V from_936 = default;
V kk_937 = default;
M_930 = GetK(MOVES_65, k_928);
r_931 = GetC(M_930, "rel", ref _ic938[27]);
if ((!(Truthy(r_931)) || !(Truthy(GetC(r_931, "__rel", ref _ic938[28]))))) {
return default;
}
{ V _t939 = GetC(r_931, "__rel", ref _ic938[29]);
{ V _t940 = ListOf(_t939);
{ V _t941 = GetIdx(_t940, 0D);
ch_932 = _t941; }
{ V _t942 = GetIdx(_t940, 1D);
a_933 = _t942; }
{ V _t943 = GetIdx(_t940, 2D);
em_934 = _t943; }
{ V _t944 = GetIdx(_t940, 3D);
x_935 = _t944; }
} }
from_936 = (GetK((GetC(M_930, "press", ref _ic938[30]) is var _t945 && Truthy(_t945) ? _t945 : NewObj(0).V), ch_932) is var _t946 && Truthy(_t946) ? _t946 : ((V)(0D)));
kk_937 = Lit(ref _sh[529], _ln[529], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.07)), ((V)("io"))), Arr(((V)(410D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(560D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(1D)), ((V)("o"))), Arr(((V)(800D)), ((V)(1D))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io")))));
SetK(kk_937, ch_932, (Truthy(from_936) ? Arr(Arr(((V)(0D)), from_936), Arr(((V)(160D)), ((V)(((-ToNum(from_936)) * 0.7))), ((V)("o"))), Arr(((V)(380D)), ((V)((ToNum(from_936) * 0.35))), ((V)("io"))), Arr(((V)(600D)), ((V)(((-ToNum(from_936)) * 0.12))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io")))) : Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), a_933, ((V)("o"))), Arr(((V)(380D)), ((V)(((-ToNum(a_933)) * 0.4))), ((V)("io"))), Arr(((V)(600D)), ((V)((ToNum(a_933) * 0.15))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))))));
SetC(M_930, "rel", Object_assign(Lit(ref _sh[530], _ln[530], ((V)(1100D)), kk_937, (Truthy(em_934) ? Arr(em_934) : Arr())), (x_935 is var _t947 && Truthy(_t947) ? _t947 : NewObj(0).V)), ref _ic938[31]);
return default;
}, 1, "", true));
DANCES_66 = Lit(ref _sh[730], _ln[730], Arr(Call(Fn((V _arrowThis954, int _argc948, V _a950, V _a951, V _a952, V _a953, V[] _rest949) => {
MC[] _mc961 = _mc;
V t_955 = default;
double B_956 = 0;
V a_957 = default;
t_955 = Call(TL_45, V.Undef, Lit(ref _sh[531], _ln[531], ((V)(0.9)), ((V)(1D))));
B_956 = 460D;
{
double i_958 = 0;
i_958 = 0D;
while (true) {
if (!((i_958 < 4D))) break;
double d_960 = 0;
d_960 = (NumTruthy((i_958 % 2D)) ? 1D : (-1D));
InvokeC(t_955, "to", ref _mc961[604], ((V)(B_956)), NewObj(7).Put("cv", ((V)((d_960 * 0.9)))).Put("tilt", ((V)(((-d_960) * 4D)))).Put("x", ((V)(((-d_960) * 1.5)))).PutK(((V)(((d_960 < 0D) ? "armL" : "armR"))), ((V)(60D))).PutK(((V)(((d_960 < 0D) ? "armR" : "armL"))), ((V)((-6D)))).Put("footL", ((V)(((d_960 < 0D) ? 2D : 0D)))).Put("footR", ((V)(((d_960 > 0D) ? 2D : 0D)))).V, ((V)("io")));
i_958++;
}
}
InvokeC(t_955, "to", ref _mc961[605], ((V)(300D)), Lit(ref _sh[532], _ln[532], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(Invoke(t_955, "osc", ((V)(1600D)), ((V)(4D)), Lit(ref _sh[534], _ln[534], ((V)(0.6)), ((V)(2.5)), ((V)(2D))), Lit(ref _sh[535], _ln[535], ((V)((-0.4))), ((V)((-2.5))), ((V)((-2D)))), ((V)("io"))), "to", ref _mc961[606], ((V)(250D)), Lit(ref _sh[533], _ln[533], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_955, "to", ref _mc961[607], ((V)(500D)), Lit(ref _sh[537], _ln[537], ((V)((-1D))), ((V)(3D)), ((V)((-0.06))), ((V)(165D)), ((V)(165D))), ((V)("io"))), "wait", ref _mc961[608], ((V)(250D))), "to", ref _mc961[609], ((V)(400D)), Lit(ref _sh[536], _ln[536], ((V)(0.3)), ((V)(0D)), ((V)(0.03)), ((V)(60D)), ((V)(60D))), ((V)("io")));
a_957 = Call(spinR_63, V.Undef, t_955, ((V)(1100D)), ((V)(360D)), Lit(ref _sh[538], _ln[538], ((V)(80D)), ((V)(80D))));
InvokeC(InvokeC(InvokeC(t_955, "at", ref _mc961[610], a_957), "to", ref _mc961[611], ((V)(500D)), Lit(ref _sh[540], _ln[540], ((V)(0.8))), ((V)("o"))), "to", ref _mc961[612], ((V)(600D)), Lit(ref _sh[539], _ln[539], ((V)(0D))), ((V)("io")));
InvokeC(t_955, "at", ref _mc961[613], Add(a_957, ((V)(1101D))));
InvokeC(InvokeC(InvokeC(InvokeC(t_955, "to", ref _mc961[614], ((V)(400D)), Lit(ref _sh[542], _ln[542], ((V)(1D)), ((V)(0.1)), ((V)(100D)), ((V)(100D)), ((V)(1.5)), ((V)(1.5))), ((V)("io"))), "e", ref _mc961[615], ((V)("emit")), ((V)("banjuice")), ((V)("head")), ((V)(2D))), "wait", ref _mc961[616], ((V)(300D))), "to", ref _mc961[617], ((V)(400D)), Lit(ref _sh[541], _ln[541], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_955, "to", ref _mc961[618], ((V)(300D)), Lit(ref _sh[544], _ln[544], ((V)(0.6)), ((V)((-5D))), ((V)(150D)), ((V)(1D))), ((V)("io"))), "e", ref _mc961[619], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc961[620], ((V)(500D))), "to", ref _mc961[621], ((V)(300D)), Lit(ref _sh[543], _ln[543], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_955, "rest", ref _mc961[622], ((V)(300D))), "loop", ref _mc961[623], Lit(ref _sh[545], _ln[545], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Banana Boogie")), ((V)("Her curve flips from side to side on the beat, a hip hula, stretches straight up to the sky, a spin that whips her curve round, a banana-split squat and a curvy pose with a wink."))), Arr(Call(Fn((V _arrowThis968, int _argc962, V _a964, V _a965, V _a966, V _a967, V[] _rest963) => {
MC[] _mc974 = _mc;
V t_969 = default;
double B_970 = 0;
V a_971 = default;
t_969 = Call(TL_45, V.Undef, Lit(ref _sh[546], _ln[546], ((V)(0.9)), ((V)(1D))));
B_970 = 420D;
{
double i_972 = 0;
i_972 = 0D;
while (true) {
if (!((i_972 < 3D))) break;
Call(hopC_59, V.Undef, t_969, ((V)(7D)), Lit(ref _sh[549], _ln[549], ((i_972 < 2D) ? V.True : V.False), Lit(ref _sh[547], _ln[547], ((V)(((NumTruthy((i_972 % 2D)) ? (-1D) : 1D) * 0.5))), ((V)(1D))), Lit(ref _sh[548], _ln[548], ((V)(0D)), ((V)(0.3)))));
i_972++;
}
}
Call(land_55, V.Undef, t_969, ((V)(0.07)), ((V)(2D)), ((V)(220D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_969, "to", ref _mc974[624], ((V)(600D)), Lit(ref _sh[557], _ln[557], ((V)(1D)), ((V)(1D)), ((V)(80D)), ((V)(80D))), ((V)("i"))), "to", ref _mc974[625], ((V)(1D)), Lit(ref _sh[556], _ln[556], ((V)((-1D)))), ((V)("l"))), "to", ref _mc974[626], ((V)(700D)), Lit(ref _sh[555], _ln[555], ((V)(1D)), ((V)(9D)), ((V)((-0.06)))), ((V)("l"))), "to", ref _mc974[627], ((V)(1D)), Lit(ref _sh[554], _ln[554], ((V)((-1D)))), ((V)("l"))), "to", ref _mc974[628], ((V)(700D)), Lit(ref _sh[553], _ln[553], ((V)(1D)), ((V)(9D))), ((V)("l"))), "to", ref _mc974[629], ((V)(1D)), Lit(ref _sh[552], _ln[552], ((V)((-1D)))), ((V)("l"))), "to", ref _mc974[630], ((V)(800D)), Lit(ref _sh[551], _ln[551], ((V)(0D)), ((V)(0D)), ((V)(0.05)), ((V)(20D)), ((V)(20D)), ((V)(0D))), ((V)("io"))), "to", ref _mc974[631], ((V)(200D)), Lit(ref _sh[550], _ln[550], ((V)(0D))), ((V)("io")));
{
double i_975 = 0;
i_975 = 0D;
while (true) {
if (!((i_975 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_969, "to", ref _mc974[632], ((V)((B_970 / 2D))), Lit(ref _sh[560], _ln[560], ((V)(0.1)), ((V)(((i_975 - 1D) * 2D)))), ((V)("o"))), "to", ref _mc974[633], ((V)((B_970 / 2D))), Lit(ref _sh[559], _ln[559], ((V)((-0.04))), ((V)(2.5))), ((V)("o"))), "to", ref _mc974[634], ((V)((B_970 / 3D))), Lit(ref _sh[558], _ln[558], ((V)(0D)), ((V)(0D))), ((V)("i")));
i_975++;
}
}
a_971 = Call(spinR_63, V.Undef, t_969, ((V)(1200D)), ((V)(720D)), Lit(ref _sh[561], _ln[561], ((V)(90D)), ((V)(90D))));
InvokeC(InvokeC(InvokeC(t_969, "at", ref _mc974[635], a_971), "to", ref _mc974[636], ((V)(600D)), Lit(ref _sh[563], _ln[563], ((V)(0.6))), ((V)("io"))), "to", ref _mc974[637], ((V)(600D)), Lit(ref _sh[562], _ln[562], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_969, "at", ref _mc974[638], Add(a_971, ((V)(1201D)))), "to", ref _mc974[639], ((V)(200D)), Lit(ref _sh[564], _ln[564], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_969, "to", ref _mc974[640], ((V)(300D)), Lit(ref _sh[567], _ln[567], ((V)(150D)), ((V)(150D)), ((V)((-0.06))), ((V)(2D))), ((V)("o"))), "e", ref _mc974[641], ((V)("emit")), ((V)("chjuice")), ((V)("head")), ((V)(4D))), "to", ref _mc974[642], ((V)(200D)), Lit(ref _sh[566], _ln[566], ((V)(0D)), ((V)(0.06))), ((V)("i"))), "to", ref _mc974[643], ((V)(300D)), Lit(ref _sh[565], _ln[565], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc974[644], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc974[645], ((V)(300D)));
return InvokeC(InvokeC(t_969, "rest", ref _mc974[646], ((V)(300D))), "loop", ref _mc974[647], Lit(ref _sh[568], _ln[568], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Stem Twirl")), ((V)("Hops with her stem twirling, then spins it up like a propeller for a helicopter lift-off, three bouncy bounces, a double pirouette and a juicy finale."))), Arr(Call(Fn((V _arrowThis983, int _argc977, V _a979, V _a980, V _a981, V _a982, V[] _rest978) => {
MC[] _mc986 = _mc;
V t_984 = default;
double B_985 = 0;
t_984 = Call(TL_45, V.Undef, Lit(ref _sh[569], _ln[569], ((V)(0.9)), ((V)(1D))));
B_985 = 480D;
InvokeC(InvokeC(InvokeC(t_984, "to", ref _mc986[648], ((V)(B_985)), Lit(ref _sh[571], _ln[571], ((V)(150D)), ((V)(150D)), ((V)(2D)), ((V)((-0.05))), ((V)(0.4))), ((V)("io"))), "wait", ref _mc986[649], ((V)(200D))), "to", ref _mc986[650], ((V)(B_985)), Lit(ref _sh[570], _ln[570], ((V)(60D)), ((V)(60D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_987 = 0;
i_987 = 0D;
while (true) {
if (!((i_987 < 2D))) break;
InvokeC(InvokeC(t_984, "to", ref _mc986[651], ((V)(B_985)), Lit(ref _sh[573], _ln[573], ((V)(0.12)), ((V)(90D)), ((V)(90D)), ((V)((-0.05)))), ((V)("io"))), "to", ref _mc986[652], ((V)(B_985)), Lit(ref _sh[572], _ln[572], ((V)((-0.05))), ((V)(2D)), ((V)(150D)), ((V)(150D)), ((V)(0.04))), ((V)("io")));
i_987++;
}
}
InvokeC(t_984, "to", ref _mc986[653], ((V)(260D)), Lit(ref _sh[574], _ln[574], ((V)(0D)), ((V)(0D)), ((V)(90D)), ((V)(90D)), ((V)(0D))), ((V)("io")));
Call(spinR_63, V.Undef, t_984, ((V)(1300D)), ((V)(720D)), Lit(ref _sh[575], _ln[575], ((V)(150D)), ((V)(150D)), ((V)(2D)), ((V)(1.5)), ((V)(1D))));
InvokeC(t_984, "to", ref _mc986[654], ((V)(300D)), Lit(ref _sh[576], _ln[576], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(60D)), ((V)(60D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_984, "to", ref _mc986[655], ((V)(600D)), Lit(ref _sh[578], _ln[578], ((V)(0.08)), ((V)(3D)), ((V)((-6D))), ((V)(40D)), ((V)(140D)), ((V)(2.4)), ((V)(0.4))), ((V)("io"))), "wait", ref _mc986[656], ((V)(500D))), "to", ref _mc986[657], ((V)(500D)), Lit(ref _sh[577], _ln[577], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(60D)), ((V)(60D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_984, "to", ref _mc986[658], ((V)(200D)), Lit(ref _sh[579], _ln[579], ((V)(1.5))), ((V)("io")));
{
double i_989 = 0;
i_989 = 0D;
while (true) {
if (!((i_989 < 8D))) break;
InvokeC(t_984, "to", ref _mc986[659], ((V)(115D)), Lit(ref _sh[580], _ln[580], ((V)((((i_989 < 4D) ? (i_989 + 1D) : (7D - i_989)) * 1.4))), ((V)((NumTruthy((i_989 % 2D)) ? 0.9 : 0D))), ((V)((NumTruthy((i_989 % 2D)) ? 0D : 0.9)))), ((V)("io")));
i_989++;
}
}
InvokeC(t_984, "to", ref _mc986[660], ((V)(160D)), Lit(ref _sh[581], _ln[581], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_50, V.Undef, t_984, Lit(ref _sh[584], _ln[584], ((V)(9D)), ((V)(170D)), ((V)(240D)), ((V)(0.12)), ((V)(30D)), Lit(ref _sh[582], _ln[582], ((V)(2.2)), ((V)(2.2)), ((V)(150D)), ((V)(70D)), ((V)(1D))), Lit(ref _sh[583], _ln[583], ((V)(0D)), ((V)(0D)), ((V)(60D)), ((V)(60D)), ((V)(0D)))));
Call(land_55, V.Undef, t_984, ((V)(0.06)), ((V)(2D)), ((V)(220D)));
InvokeC(InvokeC(InvokeC(t_984, "to", ref _mc986[661], ((V)(300D)), Lit(ref _sh[585], _ln[585], ((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc986[662], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "wait", ref _mc986[663], ((V)(300D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_984, "to", ref _mc986[664], ((V)(600D)), Lit(ref _sh[588], _ln[588], ((V)((-0.2))), ((V)(0.6)), ((V)(100D)), ((V)(20D)), ((V)(0.06)), ((V)(0.6))), ((V)("io"))), "e", ref _mc986[665], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc986[666], ((V)(400D))), "to", ref _mc986[667], ((V)(500D)), Lit(ref _sh[587], _ln[587], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc986[668], ((V)(700D)), Lit(ref _sh[586], _ln[586], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_984, "rest", ref _mc986[669], ((V)(300D))), "loop", ref _mc986[670], Lit(ref _sh[589], _ln[589], ((V)(0.5))));
return default;
}, 0, "", true), V.Undef), ((V)("Sugar Plum Twirl")), ((V)("A little ballet: up on tiptoe with his arms over his head, two plies, a double pirouette, an arabesque, tiny tiptoe steps there and back, a grand leap, a shiny polish and a deep bow."))), Arr(Call(Fn((V _arrowThis997, int _argc991, V _a993, V _a994, V _a995, V _a996, V[] _rest992) => {
MC[] _mc1003 = _mc;
V t_998 = default;
double B_999 = 0;
V a_1000 = default;
t_998 = Call(TL_45, V.Undef, Lit(ref _sh[590], _ln[590], ((V)(0.9)), ((V)(1D))));
B_999 = 380D;
{
double i_1001 = 0;
i_1001 = 0D;
while (true) {
if (!((i_1001 < 4D))) break;
InvokeC(InvokeC(InvokeC(t_998, "to", ref _mc1003[671], ((V)((B_999 / 2D))), NewObj(3).Put("sq", ((V)(0.06))).PutK(((V)((NumTruthy((i_1001 % 2D)) ? "footR" : "footL"))), ((V)(2.2))).Put("x", ((V)(((NumTruthy((i_1001 % 2D)) ? 1D : (-1D)) * 1.2)))).V, ((V)("o"))), "e", ref _mc1003[672], ((V)("emit")), ((V)("zest")), ((V)("head")), ((V)(2D))), "to", ref _mc1003[673], ((V)((B_999 / 2D))), Lit(ref _sh[591], _ln[591], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
i_1001++;
}
}
InvokeC(t_998, "to", ref _mc1003[674], ((V)(200D)), Lit(ref _sh[592], _ln[592], ((V)(0D)), ((V)(60D)), ((V)(60D))), ((V)("io")));
a_1000 = Call(spinR_63, V.Undef, t_998, ((V)(2200D)), ((V)(1440D)), Lit(ref _sh[593], _ln[593], ((V)(1D))));
Invoke(InvokeC(t_998, "at", ref _mc1003[675], Add(a_1000, ((V)(1500D)))), "osc", ((V)(700D)), ((V)(3D)), Lit(ref _sh[594], _ln[594], ((V)(4D))), Lit(ref _sh[595], _ln[595], ((V)((-4D)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_998, "at", ref _mc1003[676], Add(a_1000, ((V)(2201D)))), "to", ref _mc1003[677], ((V)(200D)), Lit(ref _sh[596], _ln[596], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc1003[678], ((V)("emit")), ((V)("zest")), ((V)("head")), ((V)(5D)));
InvokeC(InvokeC(InvokeC(t_998, "to", ref _mc1003[679], ((V)(1000D)), Lit(ref _sh[599], _ln[599], ((V)(1D)), ((V)(0.8))), ((V)("io"))), "to", ref _mc1003[680], ((V)(1D)), Lit(ref _sh[598], _ln[598], ((V)((-1D)))), ((V)("l"))), "to", ref _mc1003[681], ((V)(400D)), Lit(ref _sh[597], _ln[597], ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_1004 = 0;
i_1004 = 0D;
while (true) {
if (!((i_1004 < 2D))) break;
Call(hopC_59, V.Undef, t_998, ((V)(8D)), Lit(ref _sh[602], _ln[602], ((i_1004 < 1D) ? V.True : V.False), Lit(ref _sh[600], _ln[600], ((V)(1D))), Lit(ref _sh[601], _ln[601], ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("zest")), ((V)("head")), ((V)(2D))))));
i_1004++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_998, "to", ref _mc1003[682], ((V)(240D)), Lit(ref _sh[605], _ln[605], ((V)(150D)), ((V)(150D)), ((V)((-0.08))), ((V)(2D))), ((V)("o"))), "e", ref _mc1003[683], ((V)("emit")), ((V)("zest")), ((V)("head")), ((V)(6D))), "to", ref _mc1003[684], ((V)(200D)), Lit(ref _sh[604], _ln[604], ((V)(0D)), ((V)(0.05))), ((V)("i"))), "to", ref _mc1003[685], ((V)(300D)), Lit(ref _sh[603], _ln[603], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc1003[686], ((V)(300D)));
return InvokeC(InvokeC(t_998, "rest", ref _mc1003[687], ((V)(300D))), "loop", ref _mc1003[688], Lit(ref _sh[606], _ln[606], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Peel Spin")), ((V)("Zippy steps that spritz zest, then she spins like a top (wobbling as she slows), twirls her leaves, two quick hops and a zesty finale."))), Arr(Call(Fn((V _arrowThis1012, int _argc1006, V _a1008, V _a1009, V _a1010, V _a1011, V[] _rest1007) => {
MC[] _mc1018 = _mc;
V t_1013 = default;
double B_1014 = 0;
V a_1015 = default;
t_1013 = Call(TL_45, V.Undef, Lit(ref _sh[607], _ln[607], ((V)(0.9)), ((V)(1D))));
B_1014 = 520D;
{
double i_1016 = 0;
i_1016 = 0D;
while (true) {
if (!((i_1016 < 4D))) break;
InvokeC(t_1013, "to", ref _mc1018[689], ((V)(B_1014)), Lit(ref _sh[608], _ln[608], ((V)((NumTruthy((i_1016 % 2D)) ? 1D : (-2.5)))), ((V)((NumTruthy((i_1016 % 2D)) ? (-4D) : 4D))), ((V)((NumTruthy((i_1016 % 2D)) ? (-0.02) : 0.04))), ((V)((NumTruthy((i_1016 % 2D)) ? 0.2 : 0.6)))), ((V)("io")));
i_1016++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1013, "to", ref _mc1018[690], ((V)(300D)), Lit(ref _sh[614], _ln[614], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1018[691], ((V)(260D)), Lit(ref _sh[613], _ln[613], ((V)(0.14)), ((V)((-0.1))), ((V)(1D))), ((V)("io"))), "to", ref _mc1018[692], ((V)(140D)), Lit(ref _sh[612], _ln[612], ((V)((-4D))), ((V)(0.06))), ((V)("i"))), "e", ref _mc1018[693], ((V)("emit")), ((V)("drop")), ((V)("body")), ((V)(5D))), "to", ref _mc1018[694], ((V)(260D)), Lit(ref _sh[611], _ln[611], ((V)(6D)), ((V)((-0.08))), ((V)(0D)), ((V)(0.6)), ((V)(0.08))), ((V)("o"))), "to", ref _mc1018[695], ((V)(300D)), Lit(ref _sh[610], _ln[610], ((V)(0D)), ((V)(0.04)), ((V)(0D)), ((V)(0D))), ((V)("i"))), "e", ref _mc1018[696], ((V)("emit")), ((V)("splash")), ((V)("body")), ((V)(1D))), "to", ref _mc1018[697], ((V)(200D)), Lit(ref _sh[609], _ln[609], ((V)(0D))), ((V)("io")));
a_1015 = Call(spinR_63, V.Undef, t_1013, ((V)(1000D)), ((V)(360D)), Lit(ref _sh[615], _ln[615], ((V)(30D)), ((V)(30D))));
InvokeC(InvokeC(InvokeC(t_1013, "at", ref _mc1018[698], Add(a_1015, ((V)(1001D)))), "e", ref _mc1018[699], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "to", ref _mc1018[700], ((V)(200D)), Lit(ref _sh[616], _ln[616], ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_1019 = 0;
i_1019 = 0D;
while (true) {
if (!((i_1019 < 4D))) break;
InvokeC(InvokeC(t_1013, "to", ref _mc1018[701], ((V)((B_1014 / 2D))), NewObj(4).Put("sq", ((V)(0.08))).PutK(((V)((NumTruthy((i_1019 % 2D)) ? "footR" : "footL"))), ((V)(2.4))).Put("armL", ((V)((NumTruthy((i_1019 % 2D)) ? 40D : 10D)))).Put("armR", ((V)((NumTruthy((i_1019 % 2D)) ? 10D : 40D)))).V, ((V)("o"))), "to", ref _mc1018[702], ((V)((B_1014 / 2D))), Lit(ref _sh[617], _ln[617], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
i_1019++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1013, "to", ref _mc1018[703], ((V)(300D)), Lit(ref _sh[620], _ln[620], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1018[704], ((V)(300D)), Lit(ref _sh[619], _ln[619], ((V)(150D)), ((V)((-4D))), ((V)(1D)), ((V)(1D))), ((V)("io"))), "e", ref _mc1018[705], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))), "wait", ref _mc1018[706], ((V)(450D))), "to", ref _mc1018[707], ((V)(300D)), Lit(ref _sh[618], _ln[618], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_1013, "rest", ref _mc1018[708], ((V)(300D))), "loop", ref _mc1018[709], Lit(ref _sh[621], _ln[621], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Apple Bob")), ((V)("Bobs like an apple floating in a tub, dunks under and pops back up with a splash, a polishing spin, crunchy stomps and a shiny wink."))), Arr(Call(Fn((V _arrowThis1027, int _argc1021, V _a1023, V _a1024, V _a1025, V _a1026, V[] _rest1022) => {
MC[] _mc1033 = _mc;
V t_1028 = default;
double B_1029 = 0;
t_1028 = Call(TL_45, V.Undef, Lit(ref _sh[622], _ln[622], ((V)(0.9)), ((V)(1D))));
B_1029 = 480D;
{
double i_1030 = 0;
i_1030 = 0D;
while (true) {
if (!((i_1030 < 4D))) break;
double d_1032 = 0;
d_1032 = (NumTruthy((i_1030 % 2D)) ? 1D : (-1D));
InvokeC(t_1028, "to", ref _mc1033[710], ((V)(B_1029)), NewObj(4).Put("rl", ((V)((d_1032 * 26D)))).Put("x", ((V)((d_1032 * 4D)))).PutK(((V)(((d_1032 < 0D) ? "armR" : "armL"))), ((V)(60D))).PutK(((V)(((d_1032 < 0D) ? "armL" : "armR"))), ((V)(0D))).V, ((V)("io")));
i_1030++;
}
}
InvokeC(t_1028, "to", ref _mc1033[711], ((V)(300D)), Lit(ref _sh[623], _ln[623], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1028, "to", ref _mc1033[712], ((V)(1000D)), Lit(ref _sh[627], _ln[627], ((V)(360D)), ((V)(14D))), ((V)("io"))), "to", ref _mc1033[713], ((V)(1D)), Lit(ref _sh[626], _ln[626], ((V)(0D))), ((V)("l"))), "wait", ref _mc1033[714], ((V)(150D))), "to", ref _mc1033[715], ((V)(1000D)), Lit(ref _sh[625], _ln[625], ((V)((-360D))), ((V)(0D))), ((V)("io"))), "to", ref _mc1033[716], ((V)(1D)), Lit(ref _sh[624], _ln[624], ((V)(0D))), ((V)("l")));
Call(jump_50, V.Undef, t_1028, Lit(ref _sh[630], _ln[630], ((V)(12D)), ((V)(180D)), ((V)(280D)), ((V)(0.2)), ((V)(90D)), Lit(ref _sh[628], _ln[628], ((V)((-360D))), ((V)(0.6))), Lit(ref _sh[629], _ln[629], ((V)(0D)))));
InvokeC(t_1028, "to", ref _mc1033[717], ((V)(1D)), Lit(ref _sh[631], _ln[631], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(InvokeC(t_1028, "to", ref _mc1033[718], ((V)(900D)), Lit(ref _sh[634], _ln[634], ((V)(1D)), ((V)(0.6)), ((V)(120D)), ((V)(120D))), ((V)("io"))), "to", ref _mc1033[719], ((V)(1D)), Lit(ref _sh[633], _ln[633], ((V)((-1D)))), ((V)("l"))), "to", ref _mc1033[720], ((V)(500D)), Lit(ref _sh[632], _ln[632], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1028, "to", ref _mc1033[721], ((V)(500D)), Lit(ref _sh[636], _ln[636], ((V)((-20D))), ((V)((-3D))), ((V)((-0.12))), ((V)(0.6))), ((V)("io"))), "wait", ref _mc1033[722], ((V)(300D))), "to", ref _mc1033[723], ((V)(400D)), Lit(ref _sh[635], _ln[635], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc1033[724], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc1033[725], ((V)(200D)));
return InvokeC(InvokeC(t_1028, "rest", ref _mc1033[726], ((V)(300D))), "loop", ref _mc1033[727], Lit(ref _sh[637], _ln[637], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Blueberry Roll")), ((V)("Rock and roll on her round tummy, a full roll away and back, a roly-poly somersault, her star crown spinning and a rolling bow."))), Arr(Call(Fn((V _arrowThis1040, int _argc1034, V _a1036, V _a1037, V _a1038, V _a1039, V[] _rest1035) => {
MC[] _mc1043 = _mc;
V t_1041 = default;
double B_1042 = 0;
t_1041 = Call(TL_45, V.Undef, Lit(ref _sh[638], _ln[638], ((V)(0.9)), ((V)(1D)), ((V)(1D))));
B_1042 = 400D;
InvokeC(t_1041, "to", ref _mc1043[728], ((V)(250D)), Call(o_48, V.Undef, Call(both_47, V.Undef, ((V)(6D)), ((V)(8D))), Lit(ref _sh[639], _ln[639], ((V)(22D)), ((V)(22D)))), ((V)("io")));
{
double i_1044 = 0;
i_1044 = 0D;
while (true) {
if (!((i_1044 < 8D))) break;
InvokeC(InvokeC(InvokeC(t_1041, "to", ref _mc1043[729], ((V)((B_1042 / 2D))), NewObj(3).PutK(((V)((NumTruthy((i_1044 % 2D)) ? "hRy" : "hLy"))), ((V)(12D))).Put("sq", ((V)(0.03))).Put("tilt", ((V)((NumTruthy((i_1044 % 2D)) ? 2D : (-2D))))).V, ((V)("o"))), "e", ref _mc1043[730], ((V)("emit")), ((V)("knock")), ((V)("body")), ((V)(1D))), "to", ref _mc1043[731], ((V)((B_1042 / 2D))), Lit(ref _sh[640], _ln[640], ((V)(8D)), ((V)(8D)), ((V)(0D))), ((V)("io")));
i_1044++;
}
}
InvokeC(t_1041, "to", ref _mc1043[732], ((V)(250D)), Call(o_48, V.Undef, NOHANDS_49, Lit(ref _sh[641], _ln[641], ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
Call(swing_52, V.Undef, t_1041, ((V)(2000D)), ((V)(3D)), Lit(ref _sh[642], _ln[642], ((V)(7D)), ((V)(2D)), ((V)(50D)), ((V)((-20D))), ((V)(0.8))), ((V)("io")));
InvokeC(t_1041, "to", ref _mc1043[733], ((V)(200D)), Lit(ref _sh[643], _ln[643], ((V)(1.2)), ((V)(0.5))), ((V)("o")));
Call(shake_51, V.Undef, t_1041, Lit(ref _sh[644], _ln[644], ((V)(85D)), ((V)(0.25)), ((V)(3D)), ((V)(0.8)), Arr(((V)(0.5)), ((V)(0.9)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.5)), ((V)(0.25)))));
InvokeC(InvokeC(t_1041, "to", ref _mc1043[734], ((V)(300D)), Lit(ref _sh[645], _ln[645], ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc1043[735], ((V)("emit")), ((V)("fibre")), ((V)("head")), ((V)(4D)));
Call(jump_50, V.Undef, t_1041, Lit(ref _sh[646], _ln[646], ((V)(14D)), ((V)(200D)), ((V)(300D)), ((V)(220D)), ((V)(0.2)), ((V)(100D)), ((V)(0.4))));
InvokeC(InvokeC(t_1041, "e", ref _mc1043[736], ((V)("emit")), ((V)("knock")), ((V)("body")), ((V)(1D))), "e", ref _mc1043[737], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(4D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1041, "to", ref _mc1043[738], ((V)(900D)), Lit(ref _sh[651], _ln[651], ((V)(360D)), ((V)(12D)), ((V)(30D)), ((V)(30D))), ((V)("io"))), "to", ref _mc1043[739], ((V)(1D)), Lit(ref _sh[650], _ln[650], ((V)(0D))), ((V)("l"))), "wait", ref _mc1043[740], ((V)(150D))), "to", ref _mc1043[741], ((V)(900D)), Lit(ref _sh[649], _ln[649], ((V)((-360D))), ((V)(0D))), ((V)("io"))), "to", ref _mc1043[742], ((V)(1D)), Lit(ref _sh[648], _ln[648], ((V)(0D))), ((V)("l"))), "to", ref _mc1043[743], ((V)(200D)), Lit(ref _sh[647], _ln[647], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_1041, "to", ref _mc1043[744], ((V)(300D)), Lit(ref _sh[652], _ln[652], ((V)(150D)), ((V)(0.15))), ((V)("io")));
{
double i_1046 = 0;
i_1046 = 0D;
while (true) {
if (!((i_1046 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_1041, "to", ref _mc1043[745], ((V)(110D)), Lit(ref _sh[654], _ln[654], ((V)(138D)), ((V)(0.03))), ((V)("o"))), "e", ref _mc1043[746], ((V)("emit")), ((V)("knock")), ((V)("head")), ((V)(1D))), "to", ref _mc1043[747], ((V)(170D)), Lit(ref _sh[653], _ln[653], ((V)(150D)), ((V)(0D))), ((V)("io")));
i_1046++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(t_1041, "to", ref _mc1043[748], ((V)(300D)), Lit(ref _sh[657], _ln[657], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1043[749], ((V)(400D)), Lit(ref _sh[656], _ln[656], ((V)((-3D))), ((V)(0.6)), ((V)(120D)), ((V)(120D))), ((V)("io"))), "wait", ref _mc1043[750], ((V)(500D))), "to", ref _mc1043[751], ((V)(400D)), Lit(ref _sh[655], _ln[655], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_1041, "rest", ref _mc1043[752], ((V)(300D))), "loop", ref _mc1043[753], Lit(ref _sh[658], _ln[658], ((V)(0D)), ((V)(0D))));
return default;
}, 0, "", true), V.Undef), ((V)("Coconut Knock")), ((V)("Bongo beats on his hollow belly, a palm-tree sway, a hair-raising shake, a coconut drop that lands with a thud, a roll away and back, knock-knock on his head and a chill pose."))), Arr(Call(Fn((V _arrowThis1054, int _argc1048, V _a1050, V _a1051, V _a1052, V _a1053, V[] _rest1049) => {
MC[] _mc1061 = _mc;
V t_1055 = default;
double B_1056 = 0;
V a_1057 = default;
t_1055 = Call(TL_45, V.Undef, Lit(ref _sh[659], _ln[659], ((V)(0.9)), ((V)(1D))));
B_1056 = 520D;
{
double i_1058 = 0;
i_1058 = 0D;
while (true) {
if (!((i_1058 < 4D))) break;
double d_1060 = 0;
d_1060 = (NumTruthy((i_1058 % 2D)) ? 1D : (-1D));
InvokeC(t_1055, "to", ref _mc1061[754], ((V)(B_1056)), Lit(ref _sh[660], _ln[660], ((V)((d_1060 * 14D))), ((V)((d_1060 * 1.5))), ((V)(((d_1060 > 0D) ? 70D : 10D))), ((V)(((d_1060 < 0D) ? 70D : 10D)))), ((V)("io")));
i_1058++;
}
}
InvokeC(t_1055, "to", ref _mc1061[755], ((V)(300D)), Lit(ref _sh[661], _ln[661], ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(30D))), ((V)("io")));
{
double i_1062 = 0;
i_1062 = 0D;
while (true) {
if (!((i_1062 < 8D))) break;
double a_1064 = 0;
a_1064 = (((i_1062 / 8D) * System.Math.PI) * 2D);
InvokeC(t_1055, "to", ref _mc1061[756], ((V)(200D)), Lit(ref _sh[662], _ln[662], ((V)((8D * FdLibm.Cos(a_1064)))), ((V)((3D * FdLibm.Sin(a_1064))))), ((V)("l")));
i_1062++;
}
}
InvokeC(t_1055, "to", ref _mc1061[757], ((V)(200D)), Lit(ref _sh[663], _ln[663], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_1055, "to", ref _mc1061[758], ((V)(600D)), Lit(ref _sh[665], _ln[665], ((V)((-20D))), ((V)((-2D))), ((V)(0.6)), ((V)(80D)), ((V)(80D))), ((V)("i"))), "to", ref _mc1061[759], ((V)(160D)), Lit(ref _sh[664], _ln[664], ((V)((-14D)))), ((V)("o")));
Call(jelly_54, V.Undef, t_1055, ((V)(8D)), ((V)(3D)), ((V)(380D)), ((V)("tilt")));
InvokeC(t_1055, "to", ref _mc1061[760], ((V)(300D)), Lit(ref _sh[666], _ln[666], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
a_1057 = Call(spinR_63, V.Undef, t_1055, ((V)(1300D)), ((V)(360D)), Lit(ref _sh[667], _ln[667], ((V)(60D)), ((V)(60D)), ((V)(1D))));
Invoke(InvokeC(t_1055, "at", ref _mc1061[761], a_1057), "osc", ((V)(1300D)), ((V)(3D)), Lit(ref _sh[668], _ln[668], ((V)(4D))), Lit(ref _sh[669], _ln[669], ((V)((-4D)))), ((V)("io")));
InvokeC(InvokeC(t_1055, "at", ref _mc1061[762], Add(a_1057, ((V)(1301D)))), "to", ref _mc1061[763], ((V)(200D)), Lit(ref _sh[670], _ln[670], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_50, V.Undef, t_1055, Lit(ref _sh[671], _ln[671], ((V)(6D)), ((V)(200D)), ((V)(220D)), ((V)(0.2)), ((V)(40D))));
InvokeC(t_1055, "e", ref _mc1061[764], ((V)("emit")), ((V)("pearjuice")), ((V)("head")), ((V)(2D)));
InvokeC(t_1055, "to", ref _mc1061[765], ((V)(300D)), Lit(ref _sh[672], _ln[672], ((V)(8D)), ((V)(150D)), ((V)(1D))), ((V)("io")));
Call(jelly_54, V.Undef, t_1055, ((V)(6D)), ((V)(3D)), ((V)(400D)), ((V)("tilt")));
InvokeC(t_1055, "to", ref _mc1061[766], ((V)(300D)), Lit(ref _sh[673], _ln[673], ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_1055, "rest", ref _mc1061[767], ((V)(300D))), "loop", ref _mc1061[768], Lit(ref _sh[674], _ln[674], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Pear Wobble")), ((V)("Tips side to side on his round bottom like a roly-poly toy, wobbles round in a circle, nearly falls over, spins on his bottom, a heavy little hop and a wobbly wink."))), Arr(Call(Fn((V _arrowThis1071, int _argc1065, V _a1067, V _a1068, V _a1069, V _a1070, V[] _rest1066) => {
MC[] _mc1078 = _mc;
V t_1072 = default;
double B_1073 = 0;
t_1072 = Call(TL_45, V.Undef, Lit(ref _sh[675], _ln[675], ((V)(0.8)), ((V)(1D))));
B_1073 = 520D;
{
double i_1074 = 0;
i_1074 = 0D;
while (true) {
if (!((i_1074 < 2D))) break;
double d_1076 = 0;
V a_1077 = default;
d_1076 = (NumTruthy((i_1074 % 2D)) ? (-1D) : 1D);
InvokeC(InvokeC(InvokeC(t_1072, "to", ref _mc1078[769], ((V)(B_1073)), Lit(ref _sh[678], _ln[678], ((V)((d_1076 * 3D))), ((V)((d_1076 * 3D))), ((V)(0.04)), ((V)(0D))), ((V)("io"))), "to", ref _mc1078[770], ((V)((B_1073 * 0.7))), Lit(ref _sh[677], _ln[677], ((V)(2D)), ((V)((-0.03)))), ((V)("o"))), "to", ref _mc1078[771], ((V)((B_1073 * 0.7))), Lit(ref _sh[676], _ln[676], ((V)(0D)), ((V)(0D))), ((V)("i")));
a_1077 = Call(spinR_63, V.Undef, t_1072, ((V)(1100D)), ((V)((d_1076 * 360D))), Lit(ref _sh[679], _ln[679], ((V)(40D)), ((V)(40D))));
InvokeC(t_1072, "at", ref _mc1078[772], Add(a_1077, ((V)(1101D))));
i_1074++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(t_1072, "to", ref _mc1078[773], ((V)(300D)), Lit(ref _sh[682], _ln[682], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1078[774], ((V)(600D)), Lit(ref _sh[681], _ln[681], ((V)((-0.25))), ((V)(0.7)), ((V)(60D)), ((V)((-10D)))), ((V)("io"))), "wait", ref _mc1078[775], ((V)(300D))), "to", ref _mc1078[776], ((V)(500D)), Lit(ref _sh[680], _ln[680], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_1072, "to", ref _mc1078[777], ((V)(1200D)), Lit(ref _sh[685], _ln[685], ((V)(1D)), ((V)(0.7))), ((V)("io"))), "to", ref _mc1078[778], ((V)(1D)), Lit(ref _sh[684], _ln[684], ((V)((-1D)))), ((V)("l"))), "to", ref _mc1078[779], ((V)(500D)), Lit(ref _sh[683], _ln[683], ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_1079 = 0;
i_1079 = 0D;
while (true) {
if (!((i_1079 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_1072, "to", ref _mc1078[780], ((V)(140D)), Lit(ref _sh[687], _ln[687], ((V)(1D)), ((V)((-0.05)))), ((V)("o"))), "e", ref _mc1078[781], ((V)("emit")), ((V)("arils")), ((V)("head")), ((V)(4D))), "to", ref _mc1078[782], ((V)(300D)), Lit(ref _sh[686], _ln[686], ((V)(0D)), ((V)(0D))), ((V)("io")));
i_1079++;
}
}
InvokeC(Invoke(InvokeC(t_1072, "to", ref _mc1078[783], ((V)(300D)), Lit(ref _sh[691], _ln[691], ((V)(150D))), ((V)("io"))), "osc", ((V)(1000D)), ((V)(3D)), Lit(ref _sh[689], _ln[689], ((V)(135D))), Lit(ref _sh[690], _ln[690], ((V)(155D))), ((V)("io"))), "to", ref _mc1078[784], ((V)(300D)), Lit(ref _sh[688], _ln[688], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_1072, "to", ref _mc1078[785], ((V)(400D)), Lit(ref _sh[693], _ln[693], ((V)(0.1)), ((V)(0.5)), ((V)(30D)), ((V)(30D))), ((V)("io"))), "e", ref _mc1078[786], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "wait", ref _mc1078[787], ((V)(500D))), "to", ref _mc1078[788], ((V)(400D)), Lit(ref _sh[692], _ln[692], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_1072, "rest", ref _mc1078[789], ((V)(300D))), "loop", ref _mc1078[790], Lit(ref _sh[694], _ln[694], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Seed Shower")), ((V)("A royal waltz with turns, a slow regal bow, his crown spins and flares, ruby seeds burst out like confetti, a royal wave and a proud chin-up pose."))), Arr(Call(Fn((V _arrowThis1087, int _argc1081, V _a1083, V _a1084, V _a1085, V _a1086, V[] _rest1082) => {
MC[] _mc1101 = _mc;
V t_1088 = default;
double B_1089 = 0;
V tango_1090 = default;
V a_1091 = default;
t_1088 = Call(TL_45, V.Undef, Lit(ref _sh[695], _ln[695], ((V)(0.9)), ((V)(1D))));
B_1089 = 500D;
tango_1090 = Fn((V _arrowThis1099, int _argc1092, V d_1098, V _a1095, V _a1096, V _a1097, V[] _rest1093) => {
MC[] _mc1100 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1088, "to", ref _mc1100[791], ((V)(B_1089)), Lit(ref _sh[700], _ln[700], ((V)((ToNum(d_1098) * 2.5))), ((V)((ToNum(d_1098) * 2D))), ((V)(90D)), ((V)(40D)), ((V)(2D)), ((V)((ToNum(d_1098) * 0.2)))), ((V)("io"))), "to", ref _mc1100[792], ((V)(B_1089)), Lit(ref _sh[699], _ln[699], ((V)((ToNum(d_1098) * 5D))), ((V)(0D)), ((V)(2D))), ((V)("io"))), "to", ref _mc1100[793], ((V)((B_1089 / 2D))), Lit(ref _sh[698], _ln[698], ((V)((ToNum(d_1098) * 6D))), ((V)(0D)), ((V)(1.5))), ((V)("o"))), "to", ref _mc1100[794], ((V)((B_1089 / 2D))), Lit(ref _sh[697], _ln[697], ((V)((ToNum(d_1098) * 6.5))), ((V)(0D)), ((V)(((-ToNum(d_1098)) * 0.25)))), ((V)("o"))), "to", ref _mc1100[795], ((V)(160D)), Lit(ref _sh[696], _ln[696], ((V)((ToNum(d_1098) * 0.15)))), ((V)("o")));
return default;
}, 1, "", true);
Call(tango_1090, V.Undef, ((V)(1D)));
Call(tango_1090, V.Undef, ((V)((-1D))));
InvokeC(t_1088, "to", ref _mc1101[796], ((V)(400D)), Lit(ref _sh[701], _ln[701], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_1088, "to", ref _mc1101[797], ((V)(700D)), Lit(ref _sh[703], _ln[703], ((V)((-5D))), ((V)((-10D))), ((V)(0.15)), ((V)(150D)), ((V)(60D)), ((V)(0.6)), ((V)(1D))), ((V)("io"))), "wait", ref _mc1101[798], ((V)(400D))), "to", ref _mc1101[799], ((V)(500D)), Lit(ref _sh[702], _ln[702], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_1088, "to", ref _mc1101[800], ((V)(200D)), Lit(ref _sh[705], _ln[705], ((V)(0.6)), ((V)(1D))), ((V)("o"))), "to", ref _mc1101[801], ((V)(300D)), Lit(ref _sh[704], _ln[704], ((V)(0D)), ((V)(0D))), ((V)("io")));
a_1091 = Call(spinR_63, V.Undef, t_1088, ((V)(1300D)), ((V)(360D)), Lit(ref _sh[706], _ln[706], ((V)(150D)), ((V)(20D))));
InvokeC(InvokeC(t_1088, "at", ref _mc1101[802], Add(a_1091, ((V)(1301D)))), "to", ref _mc1101[803], ((V)(200D)), Lit(ref _sh[707], _ln[707], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1088, "to", ref _mc1101[804], ((V)(300D)), Lit(ref _sh[709], _ln[709], ((V)(40D)), ((V)(120D)), ((V)((-4D))), ((V)(1D))), ((V)("io"))), "e", ref _mc1101[805], ((V)("emit")), ((V)("heart")), ((V)("mouth")), ((V)(1D))), "wait", ref _mc1101[806], ((V)(500D))), "to", ref _mc1101[807], ((V)(300D)), Lit(ref _sh[708], _ln[708], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc1101[808], ((V)("emit")), ((V)("mjuice")), ((V)("head")), ((V)(2D)));
return InvokeC(InvokeC(t_1088, "rest", ref _mc1101[809], ((V)(300D))), "loop", ref _mc1101[810], Lit(ref _sh[710], _ln[710], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Mango Tango")), ((V)("A tango both ways - slow, slow, quick-quick with sharp head snaps - a dramatic dip, a leaf flick, a promenade spin and a heart-on-the-lips wink."))), Arr(Call(Fn((V _arrowThis1108, int _argc1102, V _a1104, V _a1105, V _a1106, V _a1107, V[] _rest1103) => {
MC[] _mc1112 = _mc;
V t_1109 = default;
double B_1110 = 0;
V a_1111 = default;
t_1109 = Call(TL_45, V.Undef, Lit(ref _sh[711], _ln[711], ((V)(0.9)), ((V)(1D)), ((V)(0.2))));
B_1110 = 400D;
InvokeC(Invoke(t_1109, "osc", ((V)(1600D)), ((V)(8D)), Lit(ref _sh[713], _ln[713], ((V)(4D)), ((V)(1.2)), ((V)(1D))), Lit(ref _sh[714], _ln[714], ((V)((-4D))), ((V)(0.5)), ((V)((-1D)))), ((V)("io"))), "to", ref _mc1112[811], ((V)(200D)), Lit(ref _sh[712], _ln[712], ((V)(0D)), ((V)(0D)), ((V)(0.2))), ((V)("io")));
InvokeC(Invoke(InvokeC(t_1109, "to", ref _mc1112[812], ((V)(300D)), Lit(ref _sh[718], _ln[718], ((V)(130D)), ((V)(130D))), ((V)("io"))), "osc", ((V)(1000D)), ((V)(5D)), Lit(ref _sh[716], _ln[716], ((V)(2D)), ((V)((-2D))), ((V)(0.8))), Lit(ref _sh[717], _ln[717], ((V)((-1D))), ((V)(1D)), ((V)(0.3))), ((V)("io"))), "to", ref _mc1112[813], ((V)(200D)), Call(o_48, V.Undef, NOHANDS_49, Lit(ref _sh[715], _ln[715], ((V)(0D)), ((V)(0D)))), ((V)("io")));
a_1111 = Call(spinR_63, V.Undef, t_1109, ((V)(1200D)), ((V)(720D)), Lit(ref _sh[719], _ln[719], ((V)(100D)), ((V)(100D)), ((V)(1.2)), ((V)(0.6))));
InvokeC(InvokeC(InvokeC(t_1109, "at", ref _mc1112[814], Add(a_1111, ((V)(1201D)))), "e", ref _mc1112[815], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(4D))), "to", ref _mc1112[816], ((V)(250D)), Lit(ref _sh[720], _ln[720], ((V)(0D)), ((V)(0D)), ((V)(0.2)), ((V)(0D))), ((V)("io")));
{
double i_1113 = 0;
i_1113 = 0D;
while (true) {
if (!((i_1113 < 4D))) break;
InvokeC(InvokeC(InvokeC(t_1109, "to", ref _mc1112[817], ((V)((B_1110 / 2D))), Lit(ref _sh[723], _ln[723], ((V)(0.1)), ((V)(1D))), ((V)("o"))), "to", ref _mc1112[818], ((V)((B_1110 / 2D))), Lit(ref _sh[722], _ln[722], ((V)((-0.03))), ((V)(2D)), ((V)(0.4))), ((V)("o"))), "to", ref _mc1112[819], ((V)((B_1110 / 3D))), Lit(ref _sh[721], _ln[721], ((V)(0D)), ((V)(0D))), ((V)("i")));
i_1113++;
}
}
InvokeC(t_1109, "to", ref _mc1112[820], ((V)(200D)), Lit(ref _sh[724], _ln[724], ((V)(1.4))), ((V)("o")));
Call(shake_51, V.Undef, t_1109, Lit(ref _sh[725], _ln[725], ((V)(80D)), ((V)(0.2)), ((V)(3D)), ((V)(0.7)), Arr(((V)(0.5)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.5)), ((V)(0.2)))));
InvokeC(InvokeC(t_1109, "to", ref _mc1112[821], ((V)(300D)), Lit(ref _sh[726], _ln[726], ((V)(0.2))), ((V)("io"))), "e", ref _mc1112[822], ((V)("emit")), ((V)("rzjuice")), ((V)("head")), ((V)(2D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_1109, "to", ref _mc1112[823], ((V)(300D)), Lit(ref _sh[728], _ln[728], ((V)(150D)), ((V)(150D)), ((V)((-0.06))), ((V)(1D))), ((V)("o"))), "e", ref _mc1112[824], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "wait", ref _mc1112[825], ((V)(450D))), "to", ref _mc1112[826], ((V)(300D)), Lit(ref _sh[727], _ln[727], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_1109, "rest", ref _mc1112[827], ((V)(300D))), "loop", ref _mc1112[828], Lit(ref _sh[729], _ln[729], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Razzle Dazzle")), ((V)("A jiggle shimmy that wobbles every bead, jazz hands, a sparkling double spin, bead-bouncing beats, a shimmy-shake and a starry wink."))));
InvokeC(KEYS_11, "forEach", ref _mc78[829], Fn((V _arrowThis1122, int _argc1115, V k_1121, V _a1118, V _a1119, V _a1120, V[] _rest1116) => {
IC[] _ic1123 = _ic;
if (Truthy(GetK(DANCES_66, k_1121))) {
SetC(GetK(MOVES_65, k_1121), "dance", GetK(DANCES_66, k_1121), ref _ic1123[32]);
}
SetC(GetK(MOVES_65, k_1121), "look", Call(natF_57, V.Undef, ((V)(1D))), ref _ic1123[33]);
return default;
}, 1, "", true));
Call(install_56, V.Undef, MOVES_65, CARDS_64);
return default;
}, 0, "boot", false)), V.Undef);
Call(Named(boot_1167 => Fn((V _self1124, int _argc1125, V _a1127, V _a1128, V _a1129, V _a1130, V[] _rest1126) => {
MC[] _mc2041 = _mc;
IC[] _ic1166 = _ic;
V R_1131 = default;
V S_1132 = default;
V hand_1133 = default;
V both_1134 = default;
V o_1135 = default;
V NOHANDS_1136 = default;
V jump_1137 = default;
V shake_1138 = default;
V jelly_1139 = default;
V see_1140 = default;
V unsee_1141 = default;
V giggle_1142 = default;
V sniff_1143 = default;
V lick_1144 = default;
V para_1145 = default;
V leanIn_1146 = default;
V happy_1147 = default;
V build_1148 = default;
V eyeRub_1149 = default;
V lookBack_1150 = default;
V hop_1151 = default;
V tickle_1152 = default;
V tasteHeart_1153 = default;
V nose_1154 = default;
V pulse_1155 = default;
V JU_1156 = default;
V J_1157 = default;
V P_1158 = default;
V RE_1159 = default;
V BODY_1160 = default;
V he_1161 = default;
V pr_1162 = default;
V T0_1163 = default;
V TX_1164 = default;
V TXT_1165 = default;
if (_self1124.IsNullish) _self1124 = GlobalV;
R_1131 = GetC(GV("window", ref _ic1166[34]), "RiveRig", ref _ic1166[35]);
if ((((!(Truthy(R_1131)) || !(Truthy(GetC(R_1131, "POKELIB", ref _ic1166[36])))) || !(Truthy(GetC(R_1131, "fruitV", ref _ic1166[37])))) || !(Truthy(GetC(GetC(R_1131, "STATES", ref _ic1166[38]), "poke_head", ref _ic1166[39]))))) {
Call(GV("setTimeout", ref _ic1166[40]), V.Undef, boot_1167.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_1131, "fruitPokeV", ref _ic1166[41]))) {
return default;
}
SetC(R_1131, "fruitPokeV", ((V)(1D)), ref _ic1166[42]);
{ V _t1168 = GetC(R_1131, "PETLIB", ref _ic1166[43]);
if (_t1168.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1168));
{ V _t1169 = Get(_t1168, "S");
S_1132 = _t1169; }
{ V _t1170 = Get(_t1168, "hand");
hand_1133 = _t1170; }
{ V _t1171 = Get(_t1168, "both");
both_1134 = _t1171; }
{ V _t1172 = Get(_t1168, "o");
o_1135 = _t1172; }
{ V _t1173 = Get(_t1168, "NOHANDS");
NOHANDS_1136 = _t1173; }
{ V _t1174 = Get(_t1168, "jump");
jump_1137 = _t1174; }
{ V _t1175 = Get(_t1168, "shake");
shake_1138 = _t1175; }
{ V _t1176 = Get(_t1168, "jelly");
jelly_1139 = _t1176; } }
{ V _t1177 = GetC(R_1131, "POKELIB", ref _ic1166[44]);
if (_t1177.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1177));
{ V _t1178 = Get(_t1177, "see");
see_1140 = _t1178; }
{ V _t1179 = Get(_t1177, "unsee");
unsee_1141 = _t1179; }
{ V _t1180 = Get(_t1177, "giggle");
giggle_1142 = _t1180; }
{ V _t1181 = Get(_t1177, "sniff");
sniff_1143 = _t1181; }
{ V _t1182 = Get(_t1177, "lick");
lick_1144 = _t1182; }
{ V _t1183 = Get(_t1177, "para");
para_1145 = _t1183; }
{ V _t1184 = Get(_t1177, "leanIn");
leanIn_1146 = _t1184; }
{ V _t1185 = Get(_t1177, "happy");
happy_1147 = _t1185; }
{ V _t1186 = Get(_t1177, "build");
build_1148 = _t1186; } }
eyeRub_1149 = Fn((V _arrowThis1195, int _argc1187, V t_1193, V s_1194, V _a1191, V _a1192, V[] _rest1188) => {
MC[] _mc1199 = _mc;
IC[] _ic1198 = _ic;
V k_1196 = default;
V h_1197 = default;
k_1196 = Call(S_1132, V.Undef, s_1194);
h_1197 = Call(hand_1133, V.Undef, s_1194, ((V)(12D)), ((V)((-20D))));
InvokeC(InvokeC(t_1193, "e", ref _mc1199[830], ((V)("blink2"))), "to", ref _mc1199[831], ((V)(300D)), Call(o_1135, V.Undef, h_1197, NewObj(2).PutK(GetC(k_1196, "arm", ref _ic1198[45]), ((V)(20D))).PutK(GetC(k_1196, "wink", ref _ic1198[46]), ((V)(1D))).V), ((V)("io")));
{
double i_1200 = 0;
i_1200 = 0D;
while (true) {
if (!((i_1200 < 2D))) break;
InvokeC(InvokeC(t_1193, "to", ref _mc1199[832], ((V)(170D)), NewObj(2).PutK(GetC(k_1196, "hx", ref _ic1198[52]), Add(GetK(h_1197, GetC(k_1196, "hx", ref _ic1198[51])), ((V)((LtN(s_1194, 0D) ? 3D : (-3D)))))).PutK(GetC(k_1196, "hy", ref _ic1198[54]), ((V)((ToNum(GetK(h_1197, GetC(k_1196, "hy", ref _ic1198[53]))) - 1.5)))).V, ((V)("io"))), "to", ref _mc1199[833], ((V)(170D)), NewObj(2).PutK(GetC(k_1196, "hx", ref _ic1198[48]), GetK(h_1197, GetC(k_1196, "hx", ref _ic1198[47]))).PutK(GetC(k_1196, "hy", ref _ic1198[50]), GetK(h_1197, GetC(k_1196, "hy", ref _ic1198[49]))).V, ((V)("io")));
i_1200++;
}
}
return InvokeC(InvokeC(t_1193, "to", ref _mc1199[834], ((V)(300D)), NewObj(4).PutK(GetC(k_1196, "hx", ref _ic1198[55]), ((V)(0D))).PutK(GetC(k_1196, "hy", ref _ic1198[56]), ((V)(0D))).PutK(GetC(k_1196, "arm", ref _ic1198[57]), ((V)(0D))).PutK(GetC(k_1196, "wink", ref _ic1198[58]), ((V)(0D))).V, ((V)("io"))), "e", ref _mc1199[835], ((V)("blink")));
return default;
}, 2, "", true);
lookBack_1150 = Fn((V _arrowThis1210, int _argc1202, V t_1208, V hold_1209, V _a1206, V _a1207, V[] _rest1203) => {
Call(see_1140, V.Undef, t_1208, ((V)("tail")), ((V)(1D)), (hold_1209 is var _t1211 && Truthy(_t1211) ? _t1211 : ((V)(350D))));
return Call(unsee_1141, V.Undef, t_1208, ((V)(380D)));
return default;
}, 2, "", true);
hop_1151 = Fn((V _arrowThis1222, int _argc1212, V t_1218, V h_1219, V ev_1220, V x_1221, V[] _rest1213) => {
return Call(jump_1137, V.Undef, t_1218, Call(o_1135, V.Undef, Lit(ref _sh[731], _ln[731], (h_1219 is var _t1223 && Truthy(_t1223) ? _t1223 : ((V)(6D))), ((V)(140D)), ((V)(190D)), ((V)(0.14)), ((V)(40D)), ev_1220), (x_1221 is var _t1224 && Truthy(_t1224) ? _t1224 : NewObj(0).V)));
}, 4, "", true);
tickle_1152 = Fn((V _arrowThis1233, int _argc1225, V t_1231, V extra_1232, V _a1229, V _a1230, V[] _rest1226) => {
MC[] _mc1235 = _mc;
IC[] _ic1236 = _ic;
V a_1234 = default;
InvokeC(t_1231, "to", ref _mc1235[836], ((V)(220D)), Call(o_1135, V.Undef, Call(both_1134, V.Undef, ((V)(8D)), ((V)((-4D)))), Lit(ref _sh[732], _ln[732], ((V)(1D)), ((V)(1D)))), ((V)("io")));
a_1234 = GetC(t_1231, "t", ref _ic1236[59]);
Call(giggle_1142, V.Undef, t_1231, ((V)(3D)), ((V)(0.9)));
if (Truthy(extra_1232)) {
Call(para_1145, V.Undef, t_1231, a_1234, extra_1232);
}
return InvokeC(t_1231, "to", ref _mc1235[837], ((V)(260D)), NOHANDS_1136, ((V)("io")));
return default;
}, 2, "", true);
tasteHeart_1153 = Fn((V _arrowThis1244, int _argc1237, V t_1243, V _a1240, V _a1241, V _a1242, V[] _rest1238) => {
MC[] _mc1245 = _mc;
Call(lick_1144, V.Undef, t_1243, ((V)(2D)));
return InvokeC(InvokeC(InvokeC(InvokeC(t_1243, "to", ref _mc1245[838], ((V)(220D)), Lit(ref _sh[734], _ln[734], ((V)(1D)), ((V)(1D))), ((V)("io"))), "e", ref _mc1245[839], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc1245[840], ((V)(320D))), "to", ref _mc1245[841], ((V)(220D)), Lit(ref _sh[733], _ln[733], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true);
nose_1154 = Fn((V _arrowThis1254, int _argc1246, V t_1252, V k_1253, V _a1250, V _a1251, V[] _rest1247) => {
MC[] _mc1255 = _mc;
InvokeC(t_1252, "to", ref _mc1255[842], ((V)(150D)), Lit(ref _sh[735], _ln[735], ((V)(0D)), ((V)(0.2))), ((V)("io")));
if (Truthy(k_1253)) {
Call(k_1253, V.Undef, t_1252);
}
return InvokeC(t_1252, "to", ref _mc1255[843], ((V)(200D)), Lit(ref _sh[736], _ln[736], ((V)(0D))), ((V)("io")));
return default;
}, 2, "", true);
pulse_1155 = Fn((V _arrowThis1266, int _argc1256, V t_1262, V v_1263, V d1_1264, V d2_1265, V[] _rest1257) => {
MC[] _mc1272 = _mc;
V z_1267 = default;
z_1267 = NewObj(0).V;
{
foreach (V _k1268 in ForInKeys(v_1263)) {
V p_1269 = default;
p_1269 = _k1268;
SetK(z_1267, p_1269, ((V)(0D)));
}
}
return InvokeC(InvokeC(t_1262, "to", ref _mc1272[844], (d1_1264 is var _t1271 && Truthy(_t1271) ? _t1271 : ((V)(140D))), v_1263, ((V)("o"))), "to", ref _mc1272[845], (d2_1265 is var _t1270 && Truthy(_t1270) ? _t1270 : ((V)(340D))), z_1267, ((V)("io")));
return default;
}, 4, "", true);
JU_1156 = GetC(GetC(R_1131, "FRUITLIB", ref _ic1166[60]), "JUICE", ref _ic1166[61]);
J_1157 = Fn((V _arrowThis1283, int _argc1273, V t_1279, V k_1280, V w_1281, V n_1282, V[] _rest1274) => {
MC[] _mc1286 = _mc;
return InvokeC(t_1279, "e", ref _mc1286[846], ((V)("emit")), GetK(JU_1156, k_1280), (w_1281 is var _t1284 && Truthy(_t1284) ? _t1284 : ((V)("head"))), (n_1282 is var _t1285 && Truthy(_t1285) ? _t1285 : ((V)(2D))));
}, 4, "", true);
P_1158 = Lit(ref _sh[909], _ln[909], Lit(ref _sh[744], _ln[744], Fn((V _arrowThis1295, int _argc1287, V t_1293, V a_1294, V _a1291, V _a1292, V[] _rest1288) => {
return Call(pulse_1155, V.Undef, t_1293, Lit(ref _sh[737], _ln[737], a_1294));
}, 2, "part", true), Fn((V _arrowThis1303, int _argc1296, V u_1302, V _a1299, V _a1300, V _a1301, V[] _rest1297) => {
MC[] _mc1304 = _mc;
return InvokeC(Invoke(u_1302, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[739], _ln[739], ((V)(0.3)), ((V)(0.4))), Lit(ref _sh[740], _ln[740], ((V)((-0.2))), ((V)(0D))), ((V)("io"))), "to", ref _mc1304[847], ((V)(150D)), Lit(ref _sh[738], _ln[738], ((V)(0D))), ((V)("io")));
}, 1, "tick", true), Fn((V _arrowThis1313, int _argc1305, V t_1311, V s_1312, V _a1309, V _a1310, V[] _rest1306) => {
MC[] _mc1314 = _mc;
InvokeC(InvokeC(InvokeC(t_1311, "to", ref _mc1314[848], ((V)(300D)), Lit(ref _sh[743], _ln[743], ((V)(((-ToNum(s_1312)) * 7D))), ((V)(((-ToNum(s_1312)) * 2D))), ((V)((ToNum(s_1312) * 0.3)))), ((V)("o"))), "to", ref _mc1314[849], ((V)(400D)), Lit(ref _sh[742], _ln[742], ((V)((ToNum(s_1312) * 2D))), ((V)(0D))), ((V)("io"))), "to", ref _mc1314[850], ((V)(300D)), Lit(ref _sh[741], _ln[741], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "side", true)), Lit(ref _sh[754], _ln[754], Fn((V _arrowThis1323, int _argc1315, V t_1321, V a_1322, V _a1319, V _a1320, V[] _rest1316) => {
MC[] _mc1324 = _mc;
Call(pulse_1155, V.Undef, t_1321, Lit(ref _sh[745], _ln[745], ((V)((0.6 * ToNum(a_1322))))));
InvokeC(InvokeC(t_1321, "to", ref _mc1324[851], ((V)(200D)), Lit(ref _sh[747], _ln[747], a_1322), ((V)("io"))), "to", ref _mc1324[852], ((V)(300D)), Lit(ref _sh[746], _ln[746], ((V)(0D))), ((V)("io")));
return default;
}, 2, "part", true), Fn((V _arrowThis1332, int _argc1325, V u_1331, V _a1328, V _a1329, V _a1330, V[] _rest1326) => {
MC[] _mc1333 = _mc;
return InvokeC(InvokeC(u_1331, "to", ref _mc1333[853], ((V)(800D)), Lit(ref _sh[749], _ln[749], ((V)(1D))), ((V)("io"))), "to", ref _mc1333[854], ((V)(1D)), Lit(ref _sh[748], _ln[748], ((V)(0D))), ((V)("l")));
}, 1, "tick", true), Fn((V _arrowThis1342, int _argc1334, V t_1340, V s_1341, V _a1338, V _a1339, V[] _rest1335) => {
MC[] _mc1343 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_1340, "to", ref _mc1343[855], ((V)(150D)), Lit(ref _sh[753], _ln[753], ((V)(1D)), ((V)(0.06))), ((V)("o"))), "to", ref _mc1343[856], ((V)(400D)), Lit(ref _sh[752], _ln[752], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1343[857], ((V)(600D)), Lit(ref _sh[751], _ln[751], ((V)(1D))), ((V)("io"))), "to", ref _mc1343[858], ((V)(1D)), Lit(ref _sh[750], _ln[750], ((V)(0D))), ((V)("l")));
Call(giggle_1142, V.Undef, t_1340, ((V)(2D)));
return default;
}, 2, "head", true)), Lit(ref _sh[761], _ln[761], Fn((V _arrowThis1352, int _argc1344, V t_1350, V a_1351, V _a1348, V _a1349, V[] _rest1345) => {
return Call(pulse_1155, V.Undef, t_1350, Lit(ref _sh[755], _ln[755], a_1351, ((V)((0.7 * ToNum(a_1351))))));
}, 2, "part", true), Fn((V _arrowThis1360, int _argc1353, V u_1359, V _a1356, V _a1357, V _a1358, V[] _rest1354) => {
MC[] _mc1361 = _mc;
return InvokeC(Invoke(u_1359, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[757], _ln[757], ((V)(0.6))), Lit(ref _sh[758], _ln[758], ((V)((-0.3)))), ((V)("io"))), "to", ref _mc1361[859], ((V)(150D)), Lit(ref _sh[756], _ln[756], ((V)(0D))), ((V)("io")));
}, 1, "tick", true), Fn((V _arrowThis1370, int _argc1362, V t_1368, V s_1369, V _a1366, V _a1367, V[] _rest1363) => {
MC[] _mc1371 = _mc;
InvokeC(InvokeC(InvokeC(t_1368, "to", ref _mc1371[860], ((V)(140D)), Lit(ref _sh[760], _ln[760], ((V)(1D)), ((V)(1D)), ((V)(0.06))), ((V)("o"))), "e", ref _mc1371[861], ((V)("emit")), ((V)("juice")), ((V)("head")), ((V)(2D))), "to", ref _mc1371[862], ((V)(300D)), Lit(ref _sh[759], _ln[759], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jelly_1139, V.Undef, t_1368, ((V)(0.7)), ((V)(3D)), ((V)(260D)), ((V)("stw")));
Call(giggle_1142, V.Undef, t_1368, ((V)(2D)));
return default;
}, 2, "head", true)), Lit(ref _sh[771], _ln[771], Fn((V _arrowThis1380, int _argc1372, V t_1378, V a_1379, V _a1376, V _a1377, V[] _rest1373) => {
MC[] _mc1381 = _mc;
InvokeC(InvokeC(InvokeC(t_1378, "to", ref _mc1381[863], ((V)(110D)), Lit(ref _sh[763], _ln[763], ((V)((0.85 * ToNum(a_1379)))), ((V)((1D - (0.6 * ToNum(a_1379))))), ((V)(((-0.3) * ToNum(a_1379))))), ((V)("o"))), "wait", ref _mc1381[864], ((V)(250D))), "to", ref _mc1381[865], ((V)(260D)), Lit(ref _sh[762], _ln[762], ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "part", true), Fn((V _arrowThis1389, int _argc1382, V u_1388, V _a1385, V _a1386, V _a1387, V[] _rest1383) => {
MC[] _mc1390 = _mc;
Call(sniff_1143, V.Undef, u_1388, ((V)(2D)));
InvokeC(u_1388, "to", ref _mc1390[866], ((V)(110D)), Lit(ref _sh[764], _ln[764], ((V)(0.85)), ((V)(0.35))), ((V)("o")));
Call(shake_1138, V.Undef, u_1388, Lit(ref _sh[765], _ln[765], ((V)(70D)), ((V)(0.14)), ((V)(2D)), Arr(((V)(0.6)), ((V)(1D)), ((V)(0.6)), ((V)(0.3)))));
InvokeC(InvokeC(InvokeC(u_1388, "to", ref _mc1390[867], ((V)(250D)), Lit(ref _sh[767], _ln[767], ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc1390[868], ((V)(250D))), "to", ref _mc1390[869], ((V)(200D)), Lit(ref _sh[766], _ln[766], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "nose", true), Fn((V _arrowThis1399, int _argc1391, V t_1397, V s_1398, V _a1395, V _a1396, V[] _rest1392) => {
Call(tickle_1152, V.Undef, t_1397, Fn((V _arrowThis1407, int _argc1400, V u_1406, V _a1403, V _a1404, V _a1405, V[] _rest1401) => {
MC[] _mc1408 = _mc;
return InvokeC(Invoke(u_1406, "osc", ((V)(900D)), ((V)(6D)), Lit(ref _sh[769], _ln[769], ((V)(3D))), Lit(ref _sh[770], _ln[770], ((V)((-3D)))), ((V)("io"))), "to", ref _mc1408[870], ((V)(100D)), Lit(ref _sh[768], _ln[768], ((V)(0D))), ((V)("io")));
}, 1, "", true));
Call(J_1157, V.Undef, t_1397, ((V)("lemmy")), ((V)("head")), ((V)(2D)));
return default;
}, 2, "belly", true)), Lit(ref _sh[780], _ln[780], Fn((V _arrowThis1417, int _argc1409, V t_1415, V a_1416, V _a1413, V _a1414, V[] _rest1410) => {
return Call(pulse_1155, V.Undef, t_1415, Lit(ref _sh[772], _ln[772], a_1416), ((V)(120D)), ((V)(420D)));
}, 2, "part", true), Fn((V _arrowThis1425, int _argc1418, V u_1424, V _a1421, V _a1422, V _a1423, V[] _rest1419) => {
MC[] _mc1426 = _mc;
return InvokeC(InvokeC(Invoke(u_1424, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[774], _ln[774], ((V)(0.7))), Lit(ref _sh[775], _ln[775], ((V)(0.2))), ((V)("io"))), "to", ref _mc1426[871], ((V)(150D)), Lit(ref _sh[773], _ln[773], ((V)(0D))), ((V)("io"))), "e", ref _mc1426[872], ((V)("emit")), ((V)("kiwifuzz")), ((V)("head")), ((V)(2D)));
}, 1, "tick", true), Fn((V _arrowThis1435, int _argc1427, V t_1433, V s_1434, V _a1431, V _a1432, V[] _rest1428) => {
MC[] _mc1438 = _mc;
{
double i_1436 = 0;
i_1436 = 0D;
while (true) {
if (!((i_1436 < 3D))) break;
InvokeC(InvokeC(t_1433, "to", ref _mc1438[873], ((V)(130D)), Lit(ref _sh[777], _ln[777], ((V)(0.12))), ((V)("o"))), "to", ref _mc1438[874], ((V)(130D)), Lit(ref _sh[776], _ln[776], ((V)((-0.05)))), ((V)("i")));
i_1436++;
}
}
InvokeC(InvokeC(t_1433, "to", ref _mc1438[875], ((V)(150D)), Lit(ref _sh[779], _ln[779], ((V)(0D)), ((V)(0.7))), ((V)("o"))), "to", ref _mc1438[876], ((V)(300D)), Lit(ref _sh[778], _ln[778], ((V)(0D))), ((V)("io")));
Call(giggle_1142, V.Undef, t_1433, ((V)(2D)));
return default;
}, 2, "head", true)), Lit(ref _sh[788], _ln[788], Fn((V _arrowThis1447, int _argc1439, V t_1445, V a_1446, V _a1443, V _a1444, V[] _rest1440) => {
return Call(pulse_1155, V.Undef, t_1445, Lit(ref _sh[781], _ln[781], a_1446), ((V)(120D)), ((V)(500D)));
}, 2, "part", true), Fn((V _arrowThis1455, int _argc1448, V u_1454, V _a1451, V _a1452, V _a1453, V[] _rest1449) => {
MC[] _mc1456 = _mc;
return InvokeC(Invoke(u_1454, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[783], _ln[783], ((V)(0.9))), Lit(ref _sh[784], _ln[784], ((V)(0.2))), ((V)("io"))), "to", ref _mc1456[877], ((V)(150D)), Lit(ref _sh[782], _ln[782], ((V)(0D))), ((V)("io")));
}, 1, "tick", true), Fn((V _arrowThis1465, int _argc1457, V t_1463, V s_1464, V _a1461, V _a1462, V[] _rest1458) => {
Call(hop_1151, V.Undef, t_1463, ((V)(6D)), Arr(Arr(((V)("emit")), ((V)("melojuice")), ((V)("head")), ((V)(3D)))), Lit(ref _sh[787], _ln[787], Lit(ref _sh[785], _ln[785], ((V)(1D))), Lit(ref _sh[786], _ln[786], ((V)(0D)))));
return default;
}, 2, "foot", true)), Lit(ref _sh[795], _ln[795], Fn((V _arrowThis1474, int _argc1466, V t_1472, V a_1473, V _a1470, V _a1471, V[] _rest1467) => {
MC[] _mc1475 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_1472, "to", ref _mc1475[878], ((V)(200D)), Lit(ref _sh[791], _ln[791], a_1473, ((V)((0.6 * ToNum(a_1473))))), ((V)("io"))), "wait", ref _mc1475[879], ((V)(200D))), "to", ref _mc1475[880], ((V)(400D)), Lit(ref _sh[790], _ln[790], ((V)(0D))), ((V)("io"))), "to", ref _mc1475[881], ((V)(300D)), Lit(ref _sh[789], _ln[789], ((V)(0D))), ((V)("io")));
return default;
}, 2, "part", true), Lit(ref _sh[792], _ln[792], ((V)(1D)), ((V)(0.4))), Fn((V _arrowThis1483, int _argc1476, V u_1482, V _a1479, V _a1480, V _a1481, V[] _rest1477) => {
MC[] _mc1484 = _mc;
return InvokeC(InvokeC(InvokeC(u_1482, "to", ref _mc1484[882], ((V)(300D)), Lit(ref _sh[794], _ln[794], ((V)(1D))), ((V)("io"))), "wait", ref _mc1484[883], ((V)(500D))), "to", ref _mc1484[884], ((V)(300D)), Lit(ref _sh[793], _ln[793], ((V)(0D))), ((V)("io")));
}, 1, "tick", true)), Lit(ref _sh[804], _ln[804], Fn((V _arrowThis1493, int _argc1485, V t_1491, V a_1492, V _a1489, V _a1490, V[] _rest1486) => {
return Call(pulse_1155, V.Undef, t_1491, Lit(ref _sh[796], _ln[796], a_1492, ((V)((0.6 * ToNum(a_1492))))));
}, 2, "part", true), Fn((V _arrowThis1501, int _argc1494, V u_1500, V _a1497, V _a1498, V _a1499, V[] _rest1495) => {
MC[] _mc1502 = _mc;
return InvokeC(Invoke(u_1500, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[798], _ln[798], ((V)(1.2))), Lit(ref _sh[799], _ln[799], ((V)(0.2))), ((V)("io"))), "to", ref _mc1502[885], ((V)(150D)), Lit(ref _sh[797], _ln[797], ((V)(0D))), ((V)("io")));
}, 1, "tick", true), Fn((V _arrowThis1511, int _argc1503, V t_1509, V s_1510, V _a1507, V _a1508, V[] _rest1504) => {
MC[] _mc1512 = _mc;
InvokeC(InvokeC(InvokeC(t_1509, "to", ref _mc1512[886], ((V)(150D)), Lit(ref _sh[801], _ln[801], ((V)(1D)), ((V)(1.4))), ((V)("o"))), "wait", ref _mc1512[887], ((V)(300D))), "to", ref _mc1512[888], ((V)(300D)), Lit(ref _sh[800], _ln[800], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "ear", true), Fn((V _arrowThis1521, int _argc1513, V t_1519, V s_1520, V _a1517, V _a1518, V[] _rest1514) => {
MC[] _mc1522 = _mc;
InvokeC(InvokeC(InvokeC(t_1519, "to", ref _mc1522[889], ((V)(130D)), Lit(ref _sh[803], _ln[803], ((V)(1D)), ((V)(1D)), ((V)(0.06))), ((V)("o"))), "e", ref _mc1522[890], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _mc1522[891], ((V)(400D)), Lit(ref _sh[802], _ln[802], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_1142, V.Undef, t_1519, ((V)(2D)));
return default;
}, 2, "head", true)), Lit(ref _sh[812], _ln[812], Fn((V _arrowThis1531, int _argc1523, V t_1529, V a_1530, V _a1527, V _a1528, V[] _rest1524) => {
return Call(pulse_1155, V.Undef, t_1529, Lit(ref _sh[805], _ln[805], a_1530, a_1530), ((V)(140D)), ((V)(400D)));
}, 2, "part", true), Fn((V _arrowThis1539, int _argc1532, V u_1538, V _a1535, V _a1536, V _a1537, V[] _rest1533) => {
MC[] _mc1540 = _mc;
return InvokeC(InvokeC(Invoke(u_1538, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[807], _ln[807], ((V)(1.4))), Lit(ref _sh[808], _ln[808], ((V)(0.4))), ((V)("io"))), "to", ref _mc1540[892], ((V)(150D)), Lit(ref _sh[806], _ln[806], ((V)(0D))), ((V)("io"))), "e", ref _mc1540[893], ((V)("emit")), ((V)("fairydust")), ((V)("head")), ((V)(2D)));
}, 1, "tick", true), Fn((V _arrowThis1549, int _argc1541, V t_1547, V s_1548, V _a1545, V _a1546, V[] _rest1542) => {
MC[] _mc1550 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_1547, "to", ref _mc1550[894], ((V)(150D)), Lit(ref _sh[810], _ln[810], ((V)(1.5))), ((V)("o"))), "e", ref _mc1550[895], ((V)("emit")), ((V)("fairydust")), ((V)("head")), ((V)(2D))), "wait", ref _mc1550[896], ((V)(300D))), "to", ref _mc1550[897], ((V)(300D)), Lit(ref _sh[809], _ln[809], ((V)(0D))), ((V)("io")));
return default;
}, 2, "ear", true), Fn((V _arrowThis1559, int _argc1551, V t_1557, V s_1558, V _a1555, V _a1556, V[] _rest1552) => {
Call(tickle_1152, V.Undef, t_1557, Fn((V _arrowThis1567, int _argc1560, V u_1566, V _a1563, V _a1564, V _a1565, V[] _rest1561) => {
MC[] _mc1568 = _mc;
return InvokeC(InvokeC(u_1566, "to", ref _mc1568[898], ((V)(600D)), NewObj(1).PutK(((V)((LtN(s_1558, 0D) ? "fL" : "fR"))), ((V)(1D))).V, ((V)("l"))), "to", ref _mc1568[899], ((V)(1D)), Lit(ref _sh[811], _ln[811], ((V)(0D)), ((V)(0D))), ((V)("l")));
}, 1, "", true));
return default;
}, 2, "belly", true)), Lit(ref _sh[818], _ln[818], Fn((V _arrowThis1577, int _argc1569, V t_1575, V a_1576, V _a1573, V _a1574, V[] _rest1570) => {
Call(jelly_1139, V.Undef, t_1575, ((V)((0.6 * ToNum(a_1576)))), ((V)(3D)), ((V)(280D)), ((V)("cv")));
return default;
}, 2, "part", true), Fn((V _arrowThis1585, int _argc1578, V u_1584, V _a1581, V _a1582, V _a1583, V[] _rest1579) => {
MC[] _mc1586 = _mc;
return InvokeC(Invoke(u_1584, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[814], _ln[814], ((V)(0.7))), Lit(ref _sh[815], _ln[815], ((V)((-0.4)))), ((V)("io"))), "to", ref _mc1586[900], ((V)(150D)), Lit(ref _sh[813], _ln[813], ((V)(0D))), ((V)("io")));
}, 1, "tick", true), Fn((V _arrowThis1595, int _argc1587, V t_1593, V s_1594, V _a1591, V _a1592, V[] _rest1588) => {
MC[] _mc1596 = _mc;
InvokeC(InvokeC(t_1593, "to", ref _mc1596[901], ((V)(200D)), Lit(ref _sh[817], _ln[817], ((V)((ToNum(s_1594) * 0.9))), ((V)(((-ToNum(s_1594)) * 3D)))), ((V)("o"))), "to", ref _mc1596[902], ((V)(300D)), Lit(ref _sh[816], _ln[816], ((V)(((-ToNum(s_1594)) * 0.4))), ((V)(0D))), ((V)("io")));
Call(jelly_1139, V.Undef, t_1593, ((V)(0.3)), ((V)(2D)), ((V)(260D)), ((V)("cv")));
return default;
}, 2, "side", true)), Lit(ref _sh[827], _ln[827], Fn((V _arrowThis1605, int _argc1597, V t_1603, V a_1604, V _a1601, V _a1602, V[] _rest1598) => {
MC[] _mc1606 = _mc;
InvokeC(t_1603, "to", ref _mc1606[903], ((V)(120D)), Lit(ref _sh[819], _ln[819], a_1604), ((V)("o")));
Call(jelly_1139, V.Undef, t_1603, ((V)((0.5 * ToNum(a_1604)))), ((V)(3D)), ((V)(260D)), ((V)("stw")));
InvokeC(t_1603, "to", ref _mc1606[904], ((V)(200D)), Lit(ref _sh[820], _ln[820], ((V)(0D))), ((V)("io")));
return default;
}, 2, "part", true), Fn((V _arrowThis1614, int _argc1607, V u_1613, V _a1610, V _a1611, V _a1612, V[] _rest1608) => {
MC[] _mc1615 = _mc;
return InvokeC(Invoke(u_1613, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[822], _ln[822], ((V)(0.4)), ((V)(0.8))), Lit(ref _sh[823], _ln[823], ((V)((-0.4))), ((V)(0.2))), ((V)("io"))), "to", ref _mc1615[905], ((V)(150D)), Lit(ref _sh[821], _ln[821], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "tick", true), Fn((V _arrowThis1624, int _argc1616, V t_1622, V s_1623, V _a1620, V _a1621, V[] _rest1617) => {
MC[] _mc1625 = _mc;
InvokeC(InvokeC(InvokeC(t_1622, "to", ref _mc1625[906], ((V)(600D)), Lit(ref _sh[826], _ln[826], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc1625[907], ((V)(1D)), Lit(ref _sh[825], _ln[825], ((V)((-1D)))), ((V)("l"))), "to", ref _mc1625[908], ((V)(500D)), Lit(ref _sh[824], _ln[824], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_1142, V.Undef, t_1622, ((V)(2D)));
return default;
}, 2, "head", true)), Lit(ref _sh[841], _ln[841], Fn((V _arrowThis1634, int _argc1626, V t_1632, V a_1633, V _a1630, V _a1631, V[] _rest1627) => {
MC[] _mc1635 = _mc;
InvokeC(t_1632, "to", ref _mc1635[909], ((V)(120D)), Lit(ref _sh[828], _ln[828], a_1633), ((V)("o")));
Call(jelly_1139, V.Undef, t_1632, ((V)((0.4 * ToNum(a_1633)))), ((V)(3D)), ((V)(260D)), ((V)("stw")));
InvokeC(t_1632, "to", ref _mc1635[910], ((V)(200D)), Lit(ref _sh[829], _ln[829], ((V)(0D))), ((V)("io")));
return default;
}, 2, "part", true), Fn((V _arrowThis1643, int _argc1636, V u_1642, V _a1639, V _a1640, V _a1641, V[] _rest1637) => {
MC[] _mc1644 = _mc;
return InvokeC(Invoke(u_1642, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[831], _ln[831], ((V)(0.7)), ((V)(0.8))), Lit(ref _sh[832], _ln[832], ((V)(0.3)), ((V)(0.2))), ((V)("io"))), "to", ref _mc1644[911], ((V)(400D)), Lit(ref _sh[830], _ln[830], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "tick", true), Fn((V _arrowThis1653, int _argc1645, V t_1651, V s_1652, V _a1649, V _a1650, V[] _rest1646) => {
MC[] _mc1654 = _mc;
InvokeC(InvokeC(InvokeC(t_1651, "to", ref _mc1654[912], ((V)(600D)), Lit(ref _sh[835], _ln[835], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc1654[913], ((V)(1D)), Lit(ref _sh[834], _ln[834], ((V)((-1D)))), ((V)("l"))), "to", ref _mc1654[914], ((V)(500D)), Lit(ref _sh[833], _ln[833], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_1142, V.Undef, t_1651, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis1663, int _argc1655, V t_1661, V s_1662, V _a1659, V _a1660, V[] _rest1656) => {
MC[] _mc1664 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_1661, "to", ref _mc1664[915], ((V)(260D)), Lit(ref _sh[839], _ln[839], ((V)(1.5)), ((V)((-0.04))), ((V)(150D)), ((V)(150D))), ((V)("io"))), "to", ref _mc1664[916], ((V)(750D)), Lit(ref _sh[838], _ln[838], ((V)(360D)), ((V)(1D))), ((V)("io"))), "to", ref _mc1664[917], ((V)(1D)), Lit(ref _sh[837], _ln[837], ((V)(0D))), ((V)("l"))), "to", ref _mc1664[918], ((V)(260D)), Lit(ref _sh[836], _ln[836], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_1142, V.Undef, t_1661, ((V)(2D)));
return default;
}, 2, "foot", true), Lit(ref _sh[840], _ln[840], ((V)(0.7)))), Lit(ref _sh[850], _ln[850], Fn((V _arrowThis1673, int _argc1665, V t_1671, V a_1672, V _a1669, V _a1670, V[] _rest1666) => {
MC[] _mc1674 = _mc;
InvokeC(InvokeC(InvokeC(t_1671, "to", ref _mc1674[919], ((V)(120D)), Lit(ref _sh[843], _ln[843], a_1672), ((V)("o"))), "e", ref _mc1674[920], ((V)("emit")), ((V)("zest")), ((V)("head")), ((V)(Round((2D + (3D * ToNum(a_1672))))))), "to", ref _mc1674[921], ((V)(300D)), Lit(ref _sh[842], _ln[842], ((V)(0D))), ((V)("io")));
return default;
}, 2, "part", true), Fn((V _arrowThis1682, int _argc1675, V u_1681, V _a1678, V _a1679, V _a1680, V[] _rest1676) => {
MC[] _mc1683 = _mc;
return InvokeC(InvokeC(Invoke(u_1681, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[845], _ln[845], ((V)(0.9))), Lit(ref _sh[846], _ln[846], ((V)(0.2))), ((V)("io"))), "to", ref _mc1683[922], ((V)(150D)), Lit(ref _sh[844], _ln[844], ((V)(0D))), ((V)("io"))), "e", ref _mc1683[923], ((V)("emit")), ((V)("zest")), ((V)("head")), ((V)(3D)));
}, 1, "tick", true), Fn((V _arrowThis1692, int _argc1684, V t_1690, V s_1691, V _a1688, V _a1689, V[] _rest1685) => {
MC[] _mc1693 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_1690, "to", ref _mc1693[924], ((V)(700D)), Lit(ref _sh[849], _ln[849], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc1693[925], ((V)(1D)), Lit(ref _sh[848], _ln[848], ((V)((-1D)))), ((V)("l"))), "to", ref _mc1693[926], ((V)(400D)), Lit(ref _sh[847], _ln[847], ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc1693[927], ((V)("emit")), ((V)("zest")), ((V)("head")), ((V)(3D)));
Call(giggle_1142, V.Undef, t_1690, ((V)(2D)));
return default;
}, 2, "head", true)), Lit(ref _sh[858], _ln[858], Fn((V _arrowThis1702, int _argc1694, V t_1700, V a_1701, V _a1698, V _a1699, V[] _rest1695) => {
MC[] _mc1703 = _mc;
InvokeC(InvokeC(t_1700, "to", ref _mc1703[928], ((V)(120D)), Lit(ref _sh[852], _ln[852], a_1701), ((V)("o"))), "to", ref _mc1703[929], ((V)(300D)), Lit(ref _sh[851], _ln[851], ((V)(0D))), ((V)("io")));
return default;
}, 2, "part", true), Fn((V _arrowThis1711, int _argc1704, V u_1710, V _a1707, V _a1708, V _a1709, V[] _rest1705) => {
MC[] _mc1712 = _mc;
return InvokeC(Invoke(u_1710, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[854], _ln[854], ((V)(0.8))), Lit(ref _sh[855], _ln[855], ((V)(0.2))), ((V)("io"))), "to", ref _mc1712[930], ((V)(150D)), Lit(ref _sh[853], _ln[853], ((V)(0D))), ((V)("io")));
}, 1, "tick", true), Fn((V _arrowThis1721, int _argc1713, V t_1719, V s_1720, V _a1717, V _a1718, V[] _rest1714) => {
MC[] _mc1722 = _mc;
InvokeC(InvokeC(InvokeC(t_1719, "to", ref _mc1722[931], ((V)(120D)), Lit(ref _sh[857], _ln[857], ((V)(0.05)), ((V)(1D))), ((V)("o"))), "e", ref _mc1722[932], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _mc1722[933], ((V)(300D)), Lit(ref _sh[856], _ln[856], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_1142, V.Undef, t_1719, ((V)(2D)));
return default;
}, 2, "head", true)), Lit(ref _sh[869], _ln[869], Fn((V _arrowThis1731, int _argc1723, V t_1729, V a_1730, V _a1727, V _a1728, V[] _rest1724) => {
return Call(pulse_1155, V.Undef, t_1729, Lit(ref _sh[859], _ln[859], a_1730));
}, 2, "part", true), Fn((V _arrowThis1739, int _argc1732, V u_1738, V _a1735, V _a1736, V _a1737, V[] _rest1733) => {
MC[] _mc1740 = _mc;
return InvokeC(Invoke(u_1738, "osc", ((V)(1000D)), ((V)(3D)), Lit(ref _sh[861], _ln[861], ((V)(14D)), ((V)(2D))), Lit(ref _sh[862], _ln[862], ((V)((-14D))), ((V)((-2D)))), ((V)("io"))), "to", ref _mc1740[934], ((V)(150D)), Lit(ref _sh[860], _ln[860], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "tick", true), Fn((V _arrowThis1749, int _argc1741, V t_1747, V s_1748, V _a1745, V _a1746, V[] _rest1742) => {
MC[] _mc1750 = _mc;
InvokeC(InvokeC(InvokeC(t_1747, "to", ref _mc1750[935], ((V)(300D)), Lit(ref _sh[865], _ln[865], ((V)(((-ToNum(s_1748)) * 40D))), ((V)(((-ToNum(s_1748)) * 5D)))), ((V)("o"))), "to", ref _mc1750[936], ((V)(400D)), Lit(ref _sh[864], _ln[864], ((V)((ToNum(s_1748) * 8D))), ((V)(((-ToNum(s_1748)) * 2D)))), ((V)("io"))), "to", ref _mc1750[937], ((V)(300D)), Lit(ref _sh[863], _ln[863], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "side", true), Fn((V _arrowThis1759, int _argc1751, V t_1757, V s_1758, V _a1755, V _a1756, V[] _rest1752) => {
MC[] _mc1760 = _mc;
InvokeC(InvokeC(InvokeC(t_1757, "to", ref _mc1760[938], ((V)(700D)), Lit(ref _sh[868], _ln[868], ((V)(((-ToNum(s_1758)) * 360D))), ((V)(((-ToNum(s_1758)) * 6D)))), ((V)("io"))), "to", ref _mc1760[939], ((V)(1D)), Lit(ref _sh[867], _ln[867], ((V)(0D))), ((V)("l"))), "to", ref _mc1760[940], ((V)(400D)), Lit(ref _sh[866], _ln[866], ((V)(0D))), ((V)("io")));
Call(giggle_1142, V.Undef, t_1757, ((V)(2D)));
return default;
}, 2, "foot", true)), Lit(ref _sh[882], _ln[882], Fn((V _arrowThis1769, int _argc1761, V t_1767, V a_1768, V _a1765, V _a1766, V[] _rest1762) => {
MC[] _mc1770 = _mc;
InvokeC(InvokeC(t_1767, "to", ref _mc1770[941], ((V)(120D)), Lit(ref _sh[871], _ln[871], a_1768), ((V)("o"))), "to", ref _mc1770[942], ((V)(500D)), Lit(ref _sh[870], _ln[870], ((V)(0D))), ((V)("io")));
return default;
}, 2, "part", true), Fn((V _arrowThis1779, int _argc1771, V t_1777, V s_1778, V _a1775, V _a1776, V[] _rest1772) => {
MC[] _mc1780 = _mc;
InvokeC(InvokeC(InvokeC(t_1777, "to", ref _mc1780[943], ((V)(800D)), Lit(ref _sh[874], _ln[874], ((V)(((-ToNum(s_1778)) * 360D))), ((V)(((-ToNum(s_1778)) * 7D)))), ((V)("io"))), "to", ref _mc1780[944], ((V)(1D)), Lit(ref _sh[873], _ln[873], ((V)(0D))), ((V)("l"))), "to", ref _mc1780[945], ((V)(400D)), Lit(ref _sh[872], _ln[872], ((V)(0D))), ((V)("io")));
Call(giggle_1142, V.Undef, t_1777, ((V)(2D)));
return default;
}, 2, "foot", true), Fn((V _arrowThis1789, int _argc1781, V t_1787, V s_1788, V _a1785, V _a1786, V[] _rest1782) => {
MC[] _mc1790 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1787, "to", ref _mc1790[946], ((V)(80D)), Lit(ref _sh[878], _ln[878], ((V)(0.03))), ((V)("o"))), "e", ref _mc1790[947], ((V)("emit")), ((V)("knock")), ((V)("head")), ((V)(1D))), "to", ref _mc1790[948], ((V)(200D)), Lit(ref _sh[877], _ln[877], ((V)(0D))), ((V)("io"))), "to", ref _mc1790[949], ((V)(300D)), Lit(ref _sh[876], _ln[876], ((V)(0.8)), ((V)(0.2)), ((V)(0.3))), ((V)("io"))), "wait", ref _mc1790[950], ((V)(250D))), "to", ref _mc1790[951], ((V)(300D)), Lit(ref _sh[875], _ln[875], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_1142, V.Undef, t_1787, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis1799, int _argc1791, V t_1797, V s_1798, V _a1795, V _a1796, V[] _rest1792) => {
Call(tickle_1152, V.Undef, t_1797, Fn((V _arrowThis1807, int _argc1800, V u_1806, V _a1803, V _a1804, V _a1805, V[] _rest1801) => {
MC[] _mc1810 = _mc;
{
double i_1808 = 0;
i_1808 = 0D;
while (true) {
if (!((i_1808 < 3D))) break;
InvokeC(InvokeC(InvokeC(u_1806, "to", ref _mc1810[952], ((V)(120D)), Lit(ref _sh[880], _ln[880], ((V)(0.8))), ((V)("o"))), "e", ref _mc1810[953], ((V)("emit")), ((V)("knock")), ((V)("body")), ((V)(1D))), "to", ref _mc1810[954], ((V)(200D)), Lit(ref _sh[879], _ln[879], ((V)(0.2))), ((V)("io")));
i_1808++;
}
}
InvokeC(u_1806, "to", ref _mc1810[955], ((V)(150D)), Lit(ref _sh[881], _ln[881], ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true));
return default;
}, 2, "belly", true)), Lit(ref _sh[887], _ln[887], Fn((V _arrowThis1819, int _argc1811, V t_1817, V a_1818, V _a1815, V _a1816, V[] _rest1812) => {
MC[] _mc1820 = _mc;
InvokeC(t_1817, "to", ref _mc1820[956], ((V)(200D)), Lit(ref _sh[883], _ln[883], ((V)((7D * ToNum(a_1818))))), ((V)("o")));
Call(jelly_1139, V.Undef, t_1817, ((V)((6D * ToNum(a_1818)))), ((V)(3D)), ((V)(380D)), ((V)("tilt")));
return default;
}, 2, "part", true), Fn((V _arrowThis1829, int _argc1821, V t_1827, V s_1828, V _a1825, V _a1826, V[] _rest1822) => {
MC[] _mc1830 = _mc;
InvokeC(t_1827, "to", ref _mc1830[957], ((V)(260D)), Lit(ref _sh[884], _ln[884], ((V)(((-ToNum(s_1828)) * 15D))), ((V)(((-ToNum(s_1828)) * 1.5))), ((V)(50D)), ((V)(50D))), ((V)("o")));
Call(jelly_1139, V.Undef, t_1827, ((V)(((-ToNum(s_1828)) * 10D))), ((V)(4D)), ((V)(420D)), ((V)("tilt")));
InvokeC(t_1827, "to", ref _mc1830[958], ((V)(260D)), Lit(ref _sh[885], _ln[885], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "side", true), Fn((V _arrowThis1839, int _argc1831, V t_1837, V s_1838, V _a1835, V _a1836, V[] _rest1832) => {
MC[] _mc1840 = _mc;
InvokeC(t_1837, "to", ref _mc1840[959], ((V)(220D)), Lit(ref _sh[886], _ln[886], ((V)((ToNum(s_1838) * 10D)))), ((V)("o")));
Call(jelly_1139, V.Undef, t_1837, ((V)((ToNum(s_1838) * 8D))), ((V)(4D)), ((V)(400D)), ((V)("tilt")));
Call(giggle_1142, V.Undef, t_1837, ((V)(2D)));
return default;
}, 2, "foot", true)), Lit(ref _sh[896], _ln[896], Fn((V _arrowThis1849, int _argc1841, V t_1847, V a_1848, V _a1845, V _a1846, V[] _rest1842) => {
MC[] _mc1850 = _mc;
InvokeC(InvokeC(InvokeC(t_1847, "to", ref _mc1850[960], ((V)(120D)), Lit(ref _sh[889], _ln[889], a_1848), ((V)("o"))), "e", ref _mc1850[961], ((V)("emit")), ((V)("arils")), ((V)("head")), ((V)(Round((1D + (3D * ToNum(a_1848))))))), "to", ref _mc1850[962], ((V)(400D)), Lit(ref _sh[888], _ln[888], ((V)(0D))), ((V)("io")));
return default;
}, 2, "part", true), Fn((V _arrowThis1859, int _argc1851, V t_1857, V s_1858, V _a1855, V _a1856, V[] _rest1852) => {
MC[] _mc1860 = _mc;
InvokeC(InvokeC(InvokeC(t_1857, "to", ref _mc1860[963], ((V)(800D)), Lit(ref _sh[892], _ln[892], ((V)(1D)), ((V)(0.6))), ((V)("io"))), "to", ref _mc1860[964], ((V)(1D)), Lit(ref _sh[891], _ln[891], ((V)((-1D)))), ((V)("l"))), "to", ref _mc1860[965], ((V)(400D)), Lit(ref _sh[890], _ln[890], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_1857, "to", ref _mc1860[966], ((V)(300D)), Lit(ref _sh[894], _ln[894], ((V)(0.08)), ((V)(0.5)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc1860[967], ((V)(300D))), "to", ref _mc1860[968], ((V)(300D)), Lit(ref _sh[893], _ln[893], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "head", true), Lit(ref _sh[895], _ln[895], ((V)(0.6)))), Lit(ref _sh[903], _ln[903], Fn((V _arrowThis1869, int _argc1861, V t_1867, V a_1868, V _a1865, V _a1866, V[] _rest1862) => {
MC[] _mc1870 = _mc;
InvokeC(InvokeC(t_1867, "to", ref _mc1870[969], ((V)(150D)), Lit(ref _sh[898], _ln[898], a_1868, ((V)((0.4 * ToNum(a_1868))))), ((V)("o"))), "to", ref _mc1870[970], ((V)(400D)), Lit(ref _sh[897], _ln[897], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "part", true), Fn((V _arrowThis1878, int _argc1871, V u_1877, V _a1874, V _a1875, V _a1876, V[] _rest1872) => {
MC[] _mc1879 = _mc;
return InvokeC(Invoke(u_1877, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[900], _ln[900], ((V)(0.9)), ((V)(3D))), Lit(ref _sh[901], _ln[901], ((V)(0.2)), ((V)((-3D)))), ((V)("io"))), "to", ref _mc1879[971], ((V)(150D)), Lit(ref _sh[899], _ln[899], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "tick", true), Lit(ref _sh[902], _ln[902], ((V)(0.9)))), Lit(ref _sh[908], _ln[908], Fn((V _arrowThis1888, int _argc1880, V t_1886, V a_1887, V _a1884, V _a1885, V[] _rest1881) => {
MC[] _mc1889 = _mc;
InvokeC(InvokeC(InvokeC(t_1886, "to", ref _mc1889[972], ((V)(120D)), Lit(ref _sh[905], _ln[905], ((V)((1.3 * ToNum(a_1887))))), ((V)("o"))), "e", ref _mc1889[973], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(1D))), "to", ref _mc1889[974], ((V)(700D)), Lit(ref _sh[904], _ln[904], ((V)(0D))), ((V)("io")));
return default;
}, 2, "part", true), Fn((V _arrowThis1897, int _argc1890, V u_1896, V _a1893, V _a1894, V _a1895, V[] _rest1891) => {
MC[] _mc1898 = _mc;
return InvokeC(InvokeC(InvokeC(u_1896, "to", ref _mc1898[975], ((V)(200D)), Lit(ref _sh[907], _ln[907], ((V)(1.4))), ((V)("o"))), "wait", ref _mc1898[976], ((V)(500D))), "to", ref _mc1898[977], ((V)(400D)), Lit(ref _sh[906], _ln[906], ((V)(0D))), ((V)("io")));
}, 1, "tick", true)));
RE_1159 = NewObj(0).V;
InvokeC(GetC(GetC(R_1131, "FRUITLIB", ref _ic1166[73]), "KEYS", ref _ic1166[74]), "forEach", ref _mc2041[979], Fn((V _arrowThis1906, int _argc1899, V k_1905, V _a1902, V _a1903, V _a1904, V[] _rest1900) => {
IC[] _ic1909 = _ic;
V F_1907 = default;
V part_1908 = default;
F_1907 = GetK(P_1158, k_1905);
part_1908 = GetC(F_1907, "part", ref _ic1909[62]);
SetK(RE_1159, k_1905, Lit(ref _sh[910], _ln[910], (GetC(F_1907, "head", ref _ic1909[63]) is var _t1919 && Truthy(_t1919) ? _t1919 : Fn((V _arrowThis1918, int _argc1910, V t_1916, V s_1917, V _a1914, V _a1915, V[] _rest1911) => {
Call(part_1908, V.Undef, t_1916, ((V)(1D)));
Call(giggle_1142, V.Undef, t_1916, ((V)(2D)));
return default;
}, 2, "", true)), Fn((V _arrowThis1928, int _argc1920, V t_1926, V s_1927, V _a1924, V _a1925, V[] _rest1921) => {
IC[] _ic1929 = _ic;
Call(see_1140, V.Undef, t_1926, ((V)("ear")), s_1927, ((V)(120D)));
Call((GetC(F_1907, "ear", ref _ic1929[64]) is var _t1939 && Truthy(_t1939) ? _t1939 : Fn((V _arrowThis1938, int _argc1930, V u_1936, V s_1937, V _a1934, V _a1935, V[] _rest1931) => {
return Call(part_1908, V.Undef, u_1936, ((V)(0.7)));
}, 2, "", true)), V.Undef, t_1926, s_1927);
Call(unsee_1141, V.Undef, t_1926);
return default;
}, 2, "ear", true), Fn((V _arrowThis1948, int _argc1940, V t_1946, V s_1947, V _a1944, V _a1945, V[] _rest1941) => {
IC[] _ic1949 = _ic;
return Call(nose_1154, V.Undef, t_1946, (GetC(F_1907, "nose", ref _ic1949[65]) is var _t1958 && Truthy(_t1958) ? _t1958 : Fn((V _arrowThis1957, int _argc1950, V u_1956, V _a1953, V _a1954, V _a1955, V[] _rest1951) => {
Call(sniff_1143, V.Undef, u_1956, ((V)(2D)));
Call(tasteHeart_1153, V.Undef, u_1956);
return default;
}, 1, "", true)));
}, 2, "nose", true), Fn((V _arrowThis1967, int _argc1959, V t_1965, V s_1966, V _a1963, V _a1964, V[] _rest1960) => {
Call(eyeRub_1149, V.Undef, t_1965, s_1966);
return default;
}, 2, "eye", true), Fn((V _arrowThis1976, int _argc1968, V t_1974, V s_1975, V _a1972, V _a1973, V[] _rest1969) => {
MC[] _mc1981 = _mc;
IC[] _ic1977 = _ic;
Call(leanIn_1146, V.Undef, t_1974, s_1975, GetC(F_1907, "cheekX", ref _ic1977[66]));
if (Truthy(GetC(F_1907, "cheekX", ref _ic1977[67]))) {
V z_1978 = default;
z_1978 = NewObj(0).V;
{
foreach (V _k1979 in ForInKeys(GetC(F_1907, "cheekX", ref _ic1977[68]))) {
V p_1980 = default;
p_1980 = _k1979;
SetK(z_1978, p_1980, ((V)(0D)));
}
}
InvokeC(t_1974, "to", ref _mc1981[978], ((V)(220D)), z_1978, ((V)("io")));
}
return default;
}, 2, "cheek", true), (GetC(F_1907, "belly", ref _ic1909[69]) is var _t2001 && Truthy(_t2001) ? _t2001 : Fn((V _arrowThis1990, int _argc1982, V t_1988, V s_1989, V _a1986, V _a1987, V[] _rest1983) => {
IC[] _ic1991 = _ic;
Call(tickle_1152, V.Undef, t_1988, (GetC(F_1907, "tick", ref _ic1991[70]) is var _t2000 && Truthy(_t2000) ? _t2000 : Fn((V _arrowThis1999, int _argc1992, V u_1998, V _a1995, V _a1996, V _a1997, V[] _rest1993) => {
return Call(part_1908, V.Undef, u_1998, ((V)(0.7)));
}, 1, "", true)));
return default;
}, 2, "", true)), Fn((V _arrowThis2010, int _argc2002, V t_2008, V s_2009, V _a2006, V _a2007, V[] _rest2003) => {
IC[] _ic2011 = _ic;
Call((GetC(F_1907, "side", ref _ic2011[71]) is var _t2021 && Truthy(_t2021) ? _t2021 : Fn((V _arrowThis2020, int _argc2012, V u_2018, V s_2019, V _a2016, V _a2017, V[] _rest2013) => {
return Call(jelly_1139, V.Undef, u_2018, ((V)(3D)), ((V)(3D)), ((V)(320D)), ((V)("bend")));
}, 2, "", true)), V.Undef, t_2008, s_2009);
Call(see_1140, V.Undef, t_2008, ((V)("side")), s_2009, ((V)(200D)));
Call(unsee_1141, V.Undef, t_2008, ((V)(300D)));
return default;
}, 2, "side", true), (GetC(F_1907, "foot", ref _ic1909[72]) is var _t2031 && Truthy(_t2031) ? _t2031 : Fn((V _arrowThis2030, int _argc2022, V t_2028, V s_2029, V _a2026, V _a2027, V[] _rest2023) => {
Call(hop_1151, V.Undef, t_2028, ((V)(6D)), Arr(Arr(((V)("emit")), GetK(JU_1156, k_1905), ((V)("head")), ((V)(2D)))));
return default;
}, 2, "", true)), Fn((V _arrowThis2040, int _argc2032, V t_2038, V s_2039, V _a2036, V _a2037, V[] _rest2033) => {
Call(part_1908, V.Undef, t_2038, ((V)(0.5)));
Call(lookBack_1150, V.Undef, t_2038);
return default;
}, 2, "tail", true)));
return default;
}, 1, "", true));
BODY_1160 = Lit(ref _sh[951], _ln[951], Lit(ref _sh[912], _ln[912], ((V)(0.6)), Lit(ref _sh[911], _ln[911], ((V)("crown")), ((V)("Crown")), ((V)("Mouth")), ((V)("Tummy")), ((V)("Back")))), Lit(ref _sh[914], _ln[914], ((V)(0.6)), Lit(ref _sh[913], _ln[913], ((V)("leaf")), ((V)("Sprout leaves")), ((V)("Mouth")), ((V)("Pit")), ((V)("Back")))), Lit(ref _sh[916], _ln[916], ((V)(0.6)), Lit(ref _sh[915], _ln[915], ((V)("leaf")), ((V)("Leafy top")), ((V)("Mouth")), ((V)("Seeds")), ((V)("Back")))), Lit(ref _sh[918], _ln[918], ((V)(0.6)), Lit(ref _sh[917], _ln[917], Fn((V _arrowThis2049, int _argc2042, V s_2048, V _a2045, V _a2046, V _a2047, V[] _rest2043) => {
return ((V)((GtN(s_2048, 0D) ? "Right tip" : "Left tip")));
}, 1, "ear", true), ((V)("Stem")), ((V)("Mouth")), ((V)("Tummy")), ((V)("Back")))), Lit(ref _sh[920], _ln[920], ((V)(0.6)), Lit(ref _sh[919], _ln[919], ((V)("fuzz")), ((V)("Stem")), ((V)("Mouth")), ((V)("Kiwi slice")), ((V)("Back")))), Lit(ref _sh[922], _ln[922], ((V)(0.6)), Lit(ref _sh[921], _ln[921], ((V)("rind corner")), ((V)("Top")), ((V)("Mouth")), ((V)("Seeds")), ((V)("Rind (back)")))), Lit(ref _sh[924], _ln[924], ((V)(0.6)), Lit(ref _sh[923], _ln[923], ((V)("leaf")), ((V)("Stem")), ((V)("Mouth")), ((V)("Tummy")), ((V)("Back")))), Lit(ref _sh[926], _ln[926], ((V)(0.6)), Lit(ref _sh[925], _ln[925], Fn((V _arrowThis2057, int _argc2050, V s_2056, V _a2053, V _a2054, V _a2055, V[] _rest2051) => {
return ((V)((GtN(s_2056, 0D) ? "Right wing" : "Left wing")));
}, 1, "ear", true), ((V)("Crown")), ((V)("Mouth")), ((V)("Bracts")), ((V)("Back")))), Lit(ref _sh[928], _ln[928], ((V)(0.6)), Lit(ref _sh[927], _ln[927], Fn((V _arrowThis2065, int _argc2058, V s_2064, V _a2061, V _a2062, V _a2063, V[] _rest2059) => {
return ((V)((GtN(s_2064, 0D) ? "Right wing" : "Left wing")));
}, 1, "ear", true), ((V)("Fruit crown")), ((V)("Mouth")), ((V)("Basket")), ((V)("Basket (back)")))), Lit(ref _sh[930], _ln[930], ((V)(0.6)), Lit(ref _sh[929], _ln[929], Fn((V _arrowThis2073, int _argc2066, V s_2072, V _a2069, V _a2070, V _a2071, V[] _rest2067) => {
return ((V)((GtN(s_2072, 0D) ? "Stalk" : "Peel (top left)")));
}, 1, "ear", true), ((V)("Stalk")), ((V)("Mouth")), ((V)("Tummy")), ((V)("Back")))), Lit(ref _sh[932], _ln[932], ((V)(0.6)), Lit(ref _sh[931], _ln[931], Fn((V _arrowThis2081, int _argc2074, V s_2080, V _a2077, V _a2078, V _a2079, V[] _rest2075) => {
return ((V)((GtN(s_2080, 0D) ? "Leaf" : "Top left")));
}, 1, "ear", true), ((V)("Stem")), ((V)("Mouth")), ((V)("Tummy")), ((V)("Back")))), Lit(ref _sh[934], _ln[934], ((V)(0.6)), Lit(ref _sh[933], _ln[933], Fn((V _arrowThis2089, int _argc2082, V s_2088, V _a2085, V _a2086, V _a2087, V[] _rest2083) => {
return ((V)((GtN(s_2088, 0D) ? "Leaf" : "Top left")));
}, 1, "ear", true), ((V)("Stem")), ((V)("Mouth")), ((V)("Tummy")), ((V)("Back")))), Lit(ref _sh[936], _ln[936], ((V)(0.6)), Lit(ref _sh[935], _ln[935], ((V)("leaf")), ((V)("Leaves")), ((V)("Mouth")), ((V)("Peel")), ((V)("Back")))), Lit(ref _sh[938], _ln[938], ((V)(0.6)), Lit(ref _sh[937], _ln[937], Fn((V _arrowThis2097, int _argc2090, V s_2096, V _a2093, V _a2094, V _a2095, V[] _rest2091) => {
return ((V)((GtN(s_2096, 0D) ? "Leaf" : "Top left")));
}, 1, "ear", true), ((V)("Stem")), ((V)("Mouth")), ((V)("Tummy")), ((V)("Back")))), Lit(ref _sh[940], _ln[940], ((V)(0.6)), Lit(ref _sh[939], _ln[939], ((V)("crown")), ((V)("Star crown")), ((V)("Mouth")), ((V)("Tummy")), ((V)("Back")))), Lit(ref _sh[942], _ln[942], ((V)(0.6)), ((V)(1D)), Lit(ref _sh[941], _ln[941], ((V)("top")), ((V)("Coconut eyes")), ((V)("Mouth")), ((V)("Hairy tummy")), ((V)("bottom")), ((V)("Back")))), Lit(ref _sh[944], _ln[944], ((V)(0.6)), ((V)(1D)), Lit(ref _sh[943], _ln[943], ((V)("neck")), ((V)("Stem")), ((V)("Mouth")), ((V)("Tummy")), ((V)("bottom")), ((V)("Back")))), Lit(ref _sh[946], _ln[946], ((V)(0.6)), Lit(ref _sh[945], _ln[945], ((V)("crown")), ((V)("Crown")), ((V)("Mouth")), ((V)("Tummy")), ((V)("Back")))), Lit(ref _sh[948], _ln[948], ((V)(0.6)), Lit(ref _sh[947], _ln[947], Fn((V _arrowThis2105, int _argc2098, V s_2104, V _a2101, V _a2102, V _a2103, V[] _rest2099) => {
return ((V)((GtN(s_2104, 0D) ? "Leaf" : "Top left")));
}, 1, "ear", true), ((V)("Stem")), ((V)("Mouth")), ((V)("Tummy")), ((V)("Back")))), Lit(ref _sh[950], _ln[950], ((V)(0.6)), Lit(ref _sh[949], _ln[949], ((V)("leafy top")), ((V)("Leafy top")), ((V)("Mouth")), ((V)("Beads")), ((V)("Back")))));
he_1161 = Lit(ref _sh[952], _ln[952], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)));
pr_1162 = FnTup((V _arrowThis2113, int _argc2106, V k_2112, V _a2109, V _a2110, V _a2111, V[] _rest2107) => {
return (Truthy(GetK(he_1161, k_2112)) ? new Tup(((V)("he")), ((V)("his")), ((V)("him"))) : new Tup(((V)("she")), ((V)("her")), ((V)("her"))));
}, 1, "", true);
T0_1163 = Fn((V _arrowThis2121, int _argc2114, V k_2120, V _a2117, V _a2118, V _a2119, V[] _rest2115) => {
MC[] _mc2126 = _mc;
V a_2122 = default;
V b_2123 = default;
V A_2124 = default;
{ Tup _t2125 = CallT(pr_1162, V.Undef, k_2120).Listed();
a_2122 = _t2125.Get(0);
b_2123 = _t2125.Get(1);
}
A_2124 = Add(InvokeC(GetI(a_2122, 0), "toUpperCase", ref _mc2126[980]), InvokeC(a_2122, "slice", ref _mc2126[981], ((V)(1D))));
return Lit(ref _sh[953], _ln[953], ((V)("Sniffs your finger and licks it: a heart.")), ((V)(JsStrBuf.Begin().S("Blinks hard and rubs ").V(b_2123).S(" eye.").End())), ((V)("Leans into your finger, eyes closed.")), ((V)("Wobbles away from the poke and looks at the spot.")), A_2124, b_2123);
return default;
}, 1, "", true);
TX_1164 = Lit(ref _sh[974], _ln[974], Lit(ref _sh[954], _ln[954], ((V)("His crown pops open, he giggles.")), ((V)("His crown leaves flare at the touch.")), ((V)("Ticklish tummy: giggles while his crown whirls.")), ((V)("Sways away like a palm tree and back, crown whirling.")), ((V)("A hop with a squirt of pineapple juice.")), ((V)("His crown flares, he looks back."))), Lit(ref _sh[955], _ln[955], ((V)("His sprout leaves flap and spin like a propeller, he giggles.")), ((V)("His pit pops out a little and wobbles back in.")), ((V)("Ticklish pit: it rolls round in its socket while he giggles.")), ((V)("A hop - a bit of guac flies.")), ((V)("His pit bobs, he looks back."))), Lit(ref _sh[956], _ln[956], ((V)("His leaves fly up and his stem boings, a drop of juice, a giggle.")), ((V)("His leafy top flaps at the touch.")), ((V)("Ticklish seeds: giggles while his stem boings.")), ((V)("A juicy hop.")), ((V)("His leaves flap, he looks back."))), Lit(ref _sh[957], _ln[957], ((V)("Puckers up sour, then grins.")), ((V)("A sour little pucker at the touch.")), ((V)("Sniffs your finger - so sour! - shivers, then grins.")), ((V)("Ticklish: a zesty shimmy and a spray of juice.")), ((V)("A hop with a squirt of lemon juice.")), ((V)("Puckers, looks back."))), Lit(ref _sh[958], _ln[958], ((V)("Bobs his head like a little bird, his stem bobs, a giggle.")), ((V)("His fuzz bristles at the touch.")), ((V)("Ticklish slice: giggles, fuzz puffing up.")), ((V)("A hop - kiwi juice drips.")), ((V)("His fuzz ruffles, he looks back."))), Lit(ref _sh[959], _ln[959], ((V)("All his seeds jiggle, he giggles.")), ((V)("His seeds jiggle at the touch.")), ((V)("Ticklish seeds: giggles while they jiggle.")), ((V)("A hop - his seeds jump and juice splashes.")), ((V)("His seeds wobble, he looks back."))), Lit(ref _sh[960], _ln[960], ((V)("Blushes pink and her leaf flaps, she giggles.")), ((V)("Blushes at the touch, her leaf fluttering.")), ((V)("Leans her fuzzy cheek into your finger and blushes.")), ((V)("Ticklish: giggles and blushes all over.")), ((V)("A gentle hop - a drop of peach juice.")), ((V)("Blushes, looks back."))), Lit(ref _sh[961], _ln[961], ((V)("His crown flares and he sparkles, a giggle.")), Fn((V _arrowThis2134, int _argc2127, V s_2133, V _a2130, V _a2131, V _a2132, V[] _rest2128) => {
return ((V)(string.Concat("His ", (GtN(s_2133, 0D) ? "right" : "left"), " wing spreads and flaps.")));
}, 1, "ear", true), ((V)("Ticklish bracts: giggles, wings flapping.")), ((V)("A hop - dragonfruit juice drips.")), ((V)("His bracts flare, he looks back."))), Lit(ref _sh[962], _ln[962], ((V)("Her fruit crown bounces and her wings flutter, a giggle.")), Fn((V _arrowThis2142, int _argc2135, V s_2141, V _a2138, V _a2139, V _a2140, V[] _rest2136) => {
return ((V)(string.Concat("Her ", (GtN(s_2141, 0D) ? "right" : "left"), " wing flutters fast, fairy dust falls.")));
}, 1, "ear", true), Fn((V _arrowThis2150, int _argc2143, V s_2149, V _a2146, V _a2147, V _a2148, V[] _rest2144) => {
return ((V)(string.Concat("Ticklish basket: giggles - her ", (LtN(s_2149, 0D) ? "cherry" : "pear"), " hops out and back in.")));
}, 1, "belly", true), ((V)("A hop - fairy juice drips.")), ((V)("Her crown bounces, she looks back."))), Lit(ref _sh[963], _ln[963], ((V)("Her curve wobbles like jelly, she giggles.")), Fn((V _arrowThis2158, int _argc2151, V s_2157, V _a2154, V _a2155, V _a2156, V[] _rest2152) => {
return ((V)((GtN(s_2157, 0D) ? "Her stalk gets a tap - her curve wobbles." : "Her peel gets a tap - her curve wobbles.")));
}, 1, "ear", true), ((V)("Ticklish: her curve flips side to side while she giggles.")), ((V)("Bends away from the poke like a reed and springs back.")), ((V)("A hop - a drop of banana.")), ((V)("Her curve wobbles, she looks back."))), Lit(ref _sh[964], _ln[964], ((V)("Her stem spins right round, she giggles.")), Fn((V _arrowThis2166, int _argc2159, V s_2165, V _a2162, V _a2163, V _a2164, V[] _rest2160) => {
return ((V)((GtN(s_2165, 0D) ? "Her leaf flutters and the stem wobbles." : "Her stem wobbles at the touch.")));
}, 1, "ear", true), ((V)("Ticklish: giggles while her stem sways.")), ((V)("A bouncy hop - cherry juice drips.")), ((V)("Her stem wobbles, she looks back."))), Lit(ref _sh[965], _ln[965], ((V)("His stem spins right round, he giggles.")), Fn((V _arrowThis2174, int _argc2167, V s_2173, V _a2170, V _a2171, V _a2172, V[] _rest2168) => {
return ((V)((GtN(s_2173, 0D) ? "His leaf flutters at the touch." : "His stem wobbles at the touch.")));
}, 1, "ear", true), ((V)("Leans into your finger and blushes.")), ((V)("Ticklish: giggles - the tickle rubs a shiny spot in his dusty bloom.")), ((V)("Rises on tiptoe and does a little pirouette, giggling.")), ((V)("His leaf flutters, he looks back."))), Lit(ref _sh[966], _ln[966], ((V)("Her leaves twirl round and she spritzes zest, a giggle.")), ((V)("Her leaf flaps and a little zest sprays.")), ((V)("Ticklish peel: giggles, spritzing zest.")), ((V)("A zippy hop - zest sprays.")), ((V)("A spritz of zest, she looks back."))), Lit(ref _sh[967], _ln[967], ((V)("A crisp little bounce with a sparkle, she giggles.")), Fn((V _arrowThis2182, int _argc2175, V s_2181, V _a2178, V _a2179, V _a2180, V[] _rest2176) => {
return ((V)((GtN(s_2181, 0D) ? "Her leaf flutters at the touch." : "Looks up at the touch, her leaf flutters.")));
}, 1, "ear", true), ((V)("Ticklish: giggles, leaf fluttering.")), ((V)("A crisp hop - apple juice drips.")), ((V)("Her leaf flutters, she looks back."))), Lit(ref _sh[968], _ln[968], ((V)("Her star crown flares, she giggles.")), ((V)("Her crown flares at the touch.")), ((V)("Ticklish tummy: rocks and rolls with giggles.")), Fn((V _arrowThis2190, int _argc2183, V s_2189, V _a2186, V _a2187, V _a2188, V[] _rest2184) => {
return ((V)("Rolls away from the poke and rocks back onto her feet."));
}, 1, "side", true), Fn((V _arrowThis2198, int _argc2191, V s_2197, V _a2194, V _a2195, V _a2196, V[] _rest2192) => {
return ((V)(string.Concat("Rolls right over ", (LtN(s_2197, 0D) ? "to the right" : "to the left"), " and back up, giggling.")));
}, 1, "foot", true), ((V)("Her crown flares, she looks back."))), Lit(ref _sh[969], _ln[969], ((V)("Knock! Hollow - he listens, then grins.")), ((V)("His hair stands up at the touch.")), ((V)("Ticklish hairy tummy: knock, knock, knock - giggles.")), Fn((V _arrowThis2206, int _argc2199, V s_2205, V _a2202, V _a2203, V _a2204, V[] _rest2200) => {
return ((V)(string.Concat("Rolls right over ", (LtN(s_2205, 0D) ? "to the right" : "to the left"), " and back, giggling.")));
}, 1, "foot", true), ((V)("His hair bristles, he looks back."))), Lit(ref _sh[970], _ln[970], ((V)("Wobbles on his round bottom, he giggles.")), ((V)("Wobbles at the touch on his neck.")), ((V)("Ticklish tummy: giggles, wobbling.")), ((V)("Tips far over away from the poke and wobbles back like a roly-poly.")), ((V)("Tips over on his round bottom and wobbles back up, giggling.")), ((V)("A wobble, he looks back."))), Lit(ref _sh[971], _ln[971], ((V)("His crown spins and flares - he lifts his chin proudly.")), ((V)("His crown flares and a few ruby seeds fall.")), ((V)("Leans into your finger with royal dignity.")), ((V)("Ticklish: giggles, ruby seeds falling.")), ((V)("A royal hop - ruby seeds bounce.")), ((V)("His crown flares, he looks back."))), Lit(ref _sh[972], _ln[972], ((V)("Her leaf flicks like a hair toss, she giggles.")), Fn((V _arrowThis2214, int _argc2207, V s_2213, V _a2210, V _a2211, V _a2212, V[] _rest2208) => {
return ((V)((GtN(s_2213, 0D) ? "Her leaf flicks at the touch." : "Her leaf flicks from the touch.")));
}, 1, "ear", true), ((V)("Leans into your finger, blushing like a sunset.")), ((V)("Ticklish: giggles, leaf flicking.")), ((V)("A sunny hop - mango juice drips.")), ((V)("Her leaf flicks, she looks back."))), Lit(ref _sh[973], _ln[973], ((V)("Every bead on her jiggles and sparkles, she giggles.")), ((V)("Her beads jiggle at the touch.")), ((V)("Ticklish beads: giggles, wobbling all over.")), ((V)("A hop - raspberry juice drips.")), ((V)("Her beads jiggle, she looks back."))));
TXT_1165 = NewObj(0).V;
InvokeC(GetC(GetC(R_1131, "FRUITLIB", ref _ic1166[79]), "KEYS", ref _ic1166[80]), "forEach", ref _mc2041[982], Fn((V _arrowThis2222, int _argc2215, V k_2221, V _a2218, V _a2219, V _a2220, V[] _rest2216) => {
IC[] _ic2224 = _ic;
V d_2223 = default;
d_2223 = Call(T0_1163, V.Undef, k_2221);
SetK(TXT_1165, k_2221, Object_assign(Lit(ref _sh[975], _ln[975], GetC(d_2223, "nose", ref _ic2224[75]), GetC(d_2223, "eye", ref _ic2224[76]), GetC(d_2223, "cheek", ref _ic2224[77]), GetC(d_2223, "side", ref _ic2224[78])), GetK(TX_1164, k_2221)));
return default;
}, 1, "", true));
Call(build_1148, V.Undef, RE_1159, TXT_1165, BODY_1160);
return default;
}, 0, "boot", false)), V.Undef);
Call(Named(boot_2252 => Fn((V _self2225, int _argc2226, V _a2228, V _a2229, V _a2230, V _a2231, V[] _rest2227) => {
MC[] _mc2277 = _mc;
IC[] _ic2251 = _ic;
V R_2232 = default;
V hand_2233 = default;
V both_2234 = default;
V o_2235 = default;
V NOHANDS_2236 = default;
V jump_2237 = default;
V swing_2238 = default;
V jelly_2239 = default;
V shake_2240 = default;
V EAR_2241 = default;
V sniffF_2242 = default;
V lipLick_2243 = default;
V hearts_2244 = default;
V pat_2245 = default;
V buildAll_2246 = default;
V JU_2247 = default;
V hop_2248 = default;
V yay_2249 = default;
V C_2250 = default;
if (_self2225.IsNullish) _self2225 = GlobalV;
R_2232 = GetC(GV("window", ref _ic2251[81]), "RiveRig", ref _ic2251[82]);
if ((((!(Truthy(R_2232)) || !(Truthy(GetC(R_2232, "EATKIT", ref _ic2251[83])))) || !(Truthy(GetC(R_2232, "fruitV", ref _ic2251[84])))) || !(Truthy(GetC(R_2232, "EATLIB", ref _ic2251[85]))))) {
Call(GV("setTimeout", ref _ic2251[86]), V.Undef, boot_2252.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_2232, "fruitEatV", ref _ic2251[87]))) {
return default;
}
SetC(R_2232, "fruitEatV", ((V)(1D)), ref _ic2251[88]);
{ V _t2253 = GetC(R_2232, "PETLIB", ref _ic2251[89]);
if (_t2253.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2253));
{ V _t2254 = Get(_t2253, "hand");
hand_2233 = _t2254; }
{ V _t2255 = Get(_t2253, "both");
both_2234 = _t2255; }
{ V _t2256 = Get(_t2253, "o");
o_2235 = _t2256; }
{ V _t2257 = Get(_t2253, "NOHANDS");
NOHANDS_2236 = _t2257; }
{ V _t2258 = Get(_t2253, "jump");
jump_2237 = _t2258; }
{ V _t2259 = Get(_t2253, "swing");
swing_2238 = _t2259; }
{ V _t2260 = Get(_t2253, "jelly");
jelly_2239 = _t2260; }
{ V _t2261 = Get(_t2253, "shake");
shake_2240 = _t2261; } }
{ V _t2262 = GetC(R_2232, "EATKIT", ref _ic2251[90]);
if (_t2262.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2262));
{ V _t2263 = Get(_t2262, "EAR");
EAR_2241 = _t2263; }
{ V _t2264 = Get(_t2262, "sniffF");
sniffF_2242 = _t2264; }
{ V _t2265 = Get(_t2262, "lipLick");
lipLick_2243 = _t2265; }
{ V _t2266 = Get(_t2262, "hearts");
hearts_2244 = _t2266; }
{ V _t2267 = Get(_t2262, "pat");
pat_2245 = _t2267; }
{ V _t2268 = Get(_t2262, "buildAll");
buildAll_2246 = _t2268; } }
JU_2247 = GetC(GetC(R_2232, "FRUITLIB", ref _ic2251[91]), "JUICE", ref _ic2251[92]);
InvokeC(GetC(GetC(R_2232, "FRUITLIB", ref _ic2251[93]), "KEYS", ref _ic2251[94]), "forEach", ref _mc2277[983], Fn((V _arrowThis2276, int _argc2269, V k_2275, V _a2272, V _a2273, V _a2274, V[] _rest2270) => {
if (GetK(EAR_2241, k_2275).IsNullish) {
SetK(EAR_2241, k_2275, ((V)(0.6)));
}
return default;
}, 1, "", true));
hop_2248 = Fn((V _arrowThis2287, int _argc2278, V t_2284, V h_2285, V x_2286, V _a2283, V[] _rest2279) => {
return Call(jump_2237, V.Undef, t_2284, Call(o_2235, V.Undef, Lit(ref _sh[976], _ln[976], (h_2285 is var _t2288 && Truthy(_t2288) ? _t2288 : ((V)(6D))), ((V)(140D)), ((V)(190D)), ((V)(0.14)), ((V)(40D))), (x_2286 is var _t2289 && Truthy(_t2289) ? _t2289 : NewObj(0).V)));
}, 3, "", true);
yay_2249 = Fn((V _arrowThis2297, int _argc2290, V t_2296, V _a2293, V _a2294, V _a2295, V[] _rest2291) => {
MC[] _mc2298 = _mc;
return InvokeC(t_2296, "to", ref _mc2298[984], ((V)(160D)), Lit(ref _sh[977], _ln[977], ((V)(1D)), ((V)(1D))), ((V)("io")));
}, 1, "", true);
C_2250 = Lit(ref _sh[1089], _ln[1089], Lit(ref _sh[982], _ln[982], ((V)(125D)), ((V)(2D)), ((V)(0.8)), ((V)(1D)), ((V)("A happy hula wiggle first, big tropical bites, his crown pops open when he likes it.")), Fn((V _arrowThis2306, int _argc2299, V t_2305, V _a2302, V _a2303, V _a2304, V[] _rest2300) => {
return Call(swing_2238, V.Undef, t_2305, ((V)(700D)), ((V)(2D)), Lit(ref _sh[978], _ln[978], ((V)(4D)), ((V)(1D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis2314, int _argc2307, V t_2313, V _a2310, V _a2311, V _a2312, V[] _rest2308) => {
return Call(lipLick_2243, V.Undef, t_2313);
}, 1, "post", true), Fn((V _arrowThis2322, int _argc2315, V t_2321, V _a2318, V _a2319, V _a2320, V[] _rest2316) => {
MC[] _mc2323 = _mc;
Call(yay_2249, V.Undef, t_2321);
InvokeC(InvokeC(InvokeC(t_2321, "to", ref _mc2323[985], ((V)(140D)), Lit(ref _sh[980], _ln[980], ((V)(1D))), ((V)("o"))), "e", ref _mc2323[986], ((V)("emit")), ((V)("pinjuice")), ((V)("head")), ((V)(2D))), "to", ref _mc2323[987], ((V)(360D)), Lit(ref _sh[979], _ln[979], ((V)(0D))), ((V)("io")));
Call(swing_2238, V.Undef, t_2321, ((V)(900D)), ((V)(2D)), Lit(ref _sh[981], _ln[981], ((V)(5D)), ((V)(1.5))), ((V)("io")));
return default;
}, 1, "yum", true)), Lit(ref _sh[989], _ln[989], ((V)(0.5)), ((V)(140D)), ((V)(1D)), ((V)(0.7)), ((V)(1D)), ((V)("Calm, buttery bites, pats his pit when he is full, his leaves flap when he likes it.")), Fn((V _arrowThis2331, int _argc2324, V t_2330, V _a2327, V _a2328, V _a2329, V[] _rest2325) => {
return Call(sniffF_2242, V.Undef, t_2330, ((V)(1D)));
}, 1, "pre", true), Fn((V _arrowThis2339, int _argc2332, V t_2338, V _a2335, V _a2336, V _a2337, V[] _rest2333) => {
MC[] _mc2340 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_2338, "to", ref _mc2340[988], ((V)(300D)), Call(o_2235, V.Undef, Call(both_2234, V.Undef, ((V)(6D)), ((V)(8D))), Lit(ref _sh[986], _ln[986], ((V)(22D)), ((V)(22D)))), ((V)("io"))), "to", ref _mc2340[989], ((V)(200D)), Lit(ref _sh[985], _ln[985], ((V)(0.6))), ((V)("io"))), "to", ref _mc2340[990], ((V)(200D)), Lit(ref _sh[984], _ln[984], ((V)(0D))), ((V)("io"))), "to", ref _mc2340[991], ((V)(260D)), Call(o_2235, V.Undef, NOHANDS_2236, Lit(ref _sh[983], _ln[983], ((V)(0D)), ((V)(0D)))), ((V)("io")));
return default;
}, 1, "post", true), Fn((V _arrowThis2348, int _argc2341, V t_2347, V _a2344, V _a2345, V _a2346, V[] _rest2342) => {
MC[] _mc2349 = _mc;
Call(yay_2249, V.Undef, t_2347);
InvokeC(InvokeC(t_2347, "to", ref _mc2349[992], ((V)(200D)), Lit(ref _sh[988], _ln[988], ((V)(0.9)), ((V)(0.4))), ((V)("o"))), "to", ref _mc2349[993], ((V)(400D)), Lit(ref _sh[987], _ln[987], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true)), Lit(ref _sh[992], _ln[992], ((V)(120D)), ((V)(1D)), ((V)(0.7)), ((V)(1D)), ((V)("Quick sweet bites, a happy squirt of juice, his leaves flap and his stem boings when he likes it.")), Fn((V _arrowThis2357, int _argc2350, V t_2356, V _a2353, V _a2354, V _a2355, V[] _rest2351) => {
return Call(sniffF_2242, V.Undef, t_2356, ((V)(1D)));
}, 1, "pre", true), Fn((V _arrowThis2365, int _argc2358, V t_2364, V _a2361, V _a2362, V _a2363, V[] _rest2359) => {
return Call(lipLick_2243, V.Undef, t_2364);
}, 1, "post", true), Fn((V _arrowThis2373, int _argc2366, V t_2372, V _a2369, V _a2370, V _a2371, V[] _rest2367) => {
MC[] _mc2374 = _mc;
Call(yay_2249, V.Undef, t_2372);
InvokeC(InvokeC(InvokeC(t_2372, "to", ref _mc2374[994], ((V)(140D)), Lit(ref _sh[991], _ln[991], ((V)(1D)), ((V)(0.8))), ((V)("o"))), "e", ref _mc2374[995], ((V)("emit")), ((V)("juice")), ((V)("head")), ((V)(2D))), "to", ref _mc2374[996], ((V)(300D)), Lit(ref _sh[990], _ln[990], ((V)(0D))), ((V)("io")));
Call(jelly_2239, V.Undef, t_2372, ((V)(0.6)), ((V)(3D)), ((V)(240D)), ((V)("stw")));
return default;
}, 1, "yum", true)), Lit(ref _sh[1000], _ln[1000], ((V)(110D)), ((V)(0.9)), ((V)(1D)), ((V)(0.6)), ((V)(1D)), ((V)("Sniffs it suspiciously, quick zesty bites - a sour pucker shiver - then he grins and flaps his leaf.")), Fn((V _arrowThis2382, int _argc2375, V t_2381, V _a2378, V _a2379, V _a2380, V[] _rest2376) => {
MC[] _mc2383 = _mc;
Call(sniffF_2242, V.Undef, t_2381, ((V)(1D)));
InvokeC(InvokeC(t_2381, "to", ref _mc2383[997], ((V)(120D)), Lit(ref _sh[994], _ln[994], ((V)(0.6)), ((V)(0.5))), ((V)("io"))), "to", ref _mc2383[998], ((V)(200D)), Lit(ref _sh[993], _ln[993], ((V)(0D)), ((V)(1D))), ((V)("io")));
return default;
}, 1, "pre", true), Fn((V _arrowThis2391, int _argc2384, V t_2390, V _a2387, V _a2388, V _a2389, V[] _rest2385) => {
MC[] _mc2392 = _mc;
InvokeC(t_2390, "to", ref _mc2392[999], ((V)(110D)), Lit(ref _sh[995], _ln[995], ((V)(0.85)), ((V)(0.35))), ((V)("o")));
Call(shake_2240, V.Undef, t_2390, Lit(ref _sh[996], _ln[996], ((V)(70D)), ((V)(0.14)), ((V)(2D)), Arr(((V)(0.6)), ((V)(1D)), ((V)(0.6)), ((V)(0.3)))));
InvokeC(t_2390, "to", ref _mc2392[1000], ((V)(200D)), Lit(ref _sh[997], _ln[997], ((V)(0D)), ((V)(1D))), ((V)("io")));
return default;
}, 1, "post", true), Fn((V _arrowThis2400, int _argc2393, V t_2399, V _a2396, V _a2397, V _a2398, V[] _rest2394) => {
MC[] _mc2401 = _mc;
Call(yay_2249, V.Undef, t_2399);
InvokeC(InvokeC(InvokeC(t_2399, "to", ref _mc2401[1001], ((V)(200D)), Lit(ref _sh[999], _ln[999], ((V)(1D))), ((V)("o"))), "to", ref _mc2401[1002], ((V)(300D)), Lit(ref _sh[998], _ln[998], ((V)(0D))), ((V)("io"))), "e", ref _mc2401[1003], ((V)("emit")), ((V)("lemjuice")), ((V)("head")), ((V)(2D)));
return default;
}, 1, "yum", true)), Lit(ref _sh[1007], _ln[1007], ((V)(100D)), ((V)(1.2)), ((V)(2D)), ((V)(0.55)), ((V)(1D)), ((V)("Pecks at it like a little bird - lots of quick small bites - and fluffs his fuzz when he likes it.")), Fn((V _arrowThis2409, int _argc2402, V t_2408, V _a2405, V _a2406, V _a2407, V[] _rest2403) => {
MC[] _mc2412 = _mc;
{
double i_2410 = 0;
i_2410 = 0D;
while (true) {
if (!((i_2410 < 2D))) break;
InvokeC(InvokeC(t_2408, "to", ref _mc2412[1004], ((V)(130D)), Lit(ref _sh[1002], _ln[1002], ((V)((-0.12)))), ((V)("o"))), "to", ref _mc2412[1005], ((V)(130D)), Lit(ref _sh[1001], _ln[1001], ((V)(0D))), ((V)("i")));
i_2410++;
}
}
return default;
}, 1, "pre", true), Fn((V _arrowThis2420, int _argc2413, V t_2419, V _a2416, V _a2417, V _a2418, V[] _rest2414) => {
MC[] _mc2421 = _mc;
return InvokeC(InvokeC(t_2419, "to", ref _mc2421[1006], ((V)(200D)), Lit(ref _sh[1004], _ln[1004], ((V)(0.5))), ((V)("o"))), "to", ref _mc2421[1007], ((V)(300D)), Lit(ref _sh[1003], _ln[1003], ((V)(0D))), ((V)("io")));
}, 1, "post", true), Fn((V _arrowThis2429, int _argc2422, V t_2428, V _a2425, V _a2426, V _a2427, V[] _rest2423) => {
MC[] _mc2430 = _mc;
Call(yay_2249, V.Undef, t_2428);
InvokeC(InvokeC(InvokeC(t_2428, "to", ref _mc2430[1008], ((V)(200D)), Lit(ref _sh[1006], _ln[1006], ((V)(1D))), ((V)("o"))), "e", ref _mc2430[1009], ((V)("emit")), ((V)("kiwifuzz")), ((V)("head")), ((V)(2D))), "to", ref _mc2430[1010], ((V)(400D)), Lit(ref _sh[1005], _ln[1005], ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true)), Lit(ref _sh[1013], _ln[1013], ((V)(0.4)), ((V)(135D)), ((V)(2D)), ((V)(0.85)), ((V)(1D)), ((V)("Big juicy summer bites, spits a seed after, his seeds jiggle when he likes it.")), Fn((V _arrowThis2438, int _argc2431, V t_2437, V _a2434, V _a2435, V _a2436, V[] _rest2432) => {
return Call(sniffF_2242, V.Undef, t_2437, ((V)(1D)));
}, 1, "pre", true), Fn((V _arrowThis2446, int _argc2439, V t_2445, V _a2442, V _a2443, V _a2444, V[] _rest2440) => {
MC[] _mc2447 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_2445, "to", ref _mc2447[1011], ((V)(250D)), Lit(ref _sh[1010], _ln[1010], ((V)(0.6))), ((V)("io"))), "to", ref _mc2447[1012], ((V)(80D)), Lit(ref _sh[1009], _ln[1009], ((V)((-0.2))), ((V)(0.3)), ((V)(0.4))), ((V)("o"))), "e", ref _mc2447[1013], ((V)("emit")), ((V)("seed")), ((V)("mouth")), ((V)(1D))), "to", ref _mc2447[1014], ((V)(200D)), Lit(ref _sh[1008], _ln[1008], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io")));
return default;
}, 1, "post", true), Fn((V _arrowThis2455, int _argc2448, V t_2454, V _a2451, V _a2452, V _a2453, V[] _rest2449) => {
MC[] _mc2456 = _mc;
Call(yay_2249, V.Undef, t_2454);
InvokeC(InvokeC(InvokeC(t_2454, "to", ref _mc2456[1015], ((V)(150D)), Lit(ref _sh[1012], _ln[1012], ((V)(1D))), ((V)("o"))), "e", ref _mc2456[1016], ((V)("emit")), ((V)("melojuice")), ((V)("head")), ((V)(2D))), "to", ref _mc2456[1017], ((V)(500D)), Lit(ref _sh[1011], _ln[1011], ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true)), Lit(ref _sh[1020], _ln[1020], ((V)(0.7)), ((V)(150D)), ((V)(1D)), ((V)(1D)), ((V)(0.55)), ((V)(1D)), ((V)("Dainty little bites with her eyes closed, blushing - her leaf whirls when she likes it.")), Fn((V _arrowThis2464, int _argc2457, V t_2463, V _a2460, V _a2461, V _a2462, V[] _rest2458) => {
MC[] _mc2465 = _mc;
return InvokeC(t_2463, "to", ref _mc2465[1018], ((V)(260D)), Lit(ref _sh[1014], _ln[1014], ((V)(0.6))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis2473, int _argc2466, V t_2472, V _a2469, V _a2470, V _a2471, V[] _rest2467) => {
MC[] _mc2474 = _mc;
return InvokeC(InvokeC(InvokeC(t_2472, "to", ref _mc2474[1019], ((V)(300D)), Lit(ref _sh[1016], _ln[1016], ((V)(0.6)), ((V)(0.8))), ((V)("io"))), "wait", ref _mc2474[1020], ((V)(250D))), "to", ref _mc2474[1021], ((V)(250D)), Lit(ref _sh[1015], _ln[1015], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "post", true), Fn((V _arrowThis2482, int _argc2475, V t_2481, V _a2478, V _a2479, V _a2480, V[] _rest2476) => {
MC[] _mc2483 = _mc;
Call(yay_2249, V.Undef, t_2481);
InvokeC(InvokeC(InvokeC(t_2481, "to", ref _mc2483[1022], ((V)(700D)), Lit(ref _sh[1019], _ln[1019], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc2483[1023], ((V)(1D)), Lit(ref _sh[1018], _ln[1018], ((V)(0D))), ((V)("l"))), "to", ref _mc2483[1024], ((V)(300D)), Lit(ref _sh[1017], _ln[1017], ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true)), Lit(ref _sh[1025], _ln[1025], ((V)(115D)), ((V)(2D)), ((V)(0.9)), ((V)(1D)), ((V)("Fierce dragon chomps, bracts bristling, then his wings flap and he sparkles when he likes it.")), Fn((V _arrowThis2491, int _argc2484, V t_2490, V _a2487, V _a2488, V _a2489, V[] _rest2485) => {
MC[] _mc2492 = _mc;
return InvokeC(InvokeC(t_2490, "to", ref _mc2492[1025], ((V)(200D)), Lit(ref _sh[1022], _ln[1022], ((V)(0.6)), ((V)(0.5))), ((V)("o"))), "to", ref _mc2492[1026], ((V)(300D)), Lit(ref _sh[1021], _ln[1021], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis2500, int _argc2493, V t_2499, V _a2496, V _a2497, V _a2498, V[] _rest2494) => {
return Call(lipLick_2243, V.Undef, t_2499, (true ? V.True : V.False));
}, 1, "post", true), Fn((V _arrowThis2508, int _argc2501, V t_2507, V _a2504, V _a2505, V _a2506, V[] _rest2502) => {
MC[] _mc2509 = _mc;
Call(yay_2249, V.Undef, t_2507);
InvokeC(InvokeC(InvokeC(t_2507, "to", ref _mc2509[1027], ((V)(200D)), Lit(ref _sh[1024], _ln[1024], ((V)(1D)), ((V)(1.3)), ((V)(1D))), ((V)("o"))), "e", ref _mc2509[1028], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _mc2509[1029], ((V)(400D)), Lit(ref _sh[1023], _ln[1023], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true)), Lit(ref _sh[1030], _ln[1030], ((V)(0.6)), ((V)(140D)), ((V)(1D)), ((V)(0.55)), ((V)(1D)), ((V)("Flutters up to it, dainty fairy bites, her crown bounces and fairy dust falls when she likes it.")), Fn((V _arrowThis2517, int _argc2510, V t_2516, V _a2513, V _a2514, V _a2515, V[] _rest2511) => {
MC[] _mc2518 = _mc;
return InvokeC(InvokeC(t_2516, "to", ref _mc2518[1030], ((V)(260D)), Lit(ref _sh[1027], _ln[1027], ((V)(1D)), ((V)(2D))), ((V)("io"))), "to", ref _mc2518[1031], ((V)(260D)), Lit(ref _sh[1026], _ln[1026], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis2526, int _argc2519, V t_2525, V _a2522, V _a2523, V _a2524, V[] _rest2520) => {
return Call(lipLick_2243, V.Undef, t_2525);
}, 1, "post", true), Fn((V _arrowThis2534, int _argc2527, V t_2533, V _a2530, V _a2531, V _a2532, V[] _rest2528) => {
MC[] _mc2535 = _mc;
Call(yay_2249, V.Undef, t_2533);
InvokeC(InvokeC(InvokeC(t_2533, "to", ref _mc2535[1032], ((V)(150D)), Lit(ref _sh[1029], _ln[1029], ((V)(1D)), ((V)(1.2))), ((V)("o"))), "e", ref _mc2535[1033], ((V)("emit")), ((V)("fairydust")), ((V)("head")), ((V)(3D))), "to", ref _mc2535[1034], ((V)(400D)), Lit(ref _sh[1028], _ln[1028], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true)), Lit(ref _sh[1036], _ln[1036], ((V)(130D)), ((V)(1D)), ((V)(0.7)), ((V)(1D)), ((V)("Curls round the food to look at it, happy bites, and her curve wiggles when she likes it.")), Fn((V _arrowThis2543, int _argc2536, V t_2542, V _a2539, V _a2540, V _a2541, V[] _rest2537) => {
MC[] _mc2544 = _mc;
return InvokeC(InvokeC(t_2542, "to", ref _mc2544[1035], ((V)(320D)), Lit(ref _sh[1032], _ln[1032], ((V)(0.7)), ((V)((-0.1)))), ((V)("io"))), "to", ref _mc2544[1036], ((V)(300D)), Lit(ref _sh[1031], _ln[1031], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis2552, int _argc2545, V t_2551, V _a2548, V _a2549, V _a2550, V[] _rest2546) => {
return Call(lipLick_2243, V.Undef, t_2551);
}, 1, "post", true), Fn((V _arrowThis2560, int _argc2553, V t_2559, V _a2556, V _a2557, V _a2558, V[] _rest2554) => {
MC[] _mc2561 = _mc;
Call(yay_2249, V.Undef, t_2559);
InvokeC(Invoke(t_2559, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[1034], _ln[1034], ((V)(0.7))), Lit(ref _sh[1035], _ln[1035], ((V)((-0.4)))), ((V)("io"))), "to", ref _mc2561[1037], ((V)(200D)), Lit(ref _sh[1033], _ln[1033], ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true)), Lit(ref _sh[1040], _ln[1040], ((V)(115D)), ((V)(1D)), ((V)(0.65)), ((V)(1D)), ((V)("Bouncy little bites, a squirt of cherry juice, her stem twirls when she likes it.")), Fn((V _arrowThis2569, int _argc2562, V t_2568, V _a2565, V _a2566, V _a2567, V[] _rest2563) => {
return Call(sniffF_2242, V.Undef, t_2568, ((V)(1D)));
}, 1, "pre", true), Fn((V _arrowThis2577, int _argc2570, V t_2576, V _a2573, V _a2574, V _a2575, V[] _rest2571) => {
return Call(lipLick_2243, V.Undef, t_2576);
}, 1, "post", true), Fn((V _arrowThis2585, int _argc2578, V t_2584, V _a2581, V _a2582, V _a2583, V[] _rest2579) => {
MC[] _mc2586 = _mc;
Call(yay_2249, V.Undef, t_2584);
InvokeC(InvokeC(InvokeC(t_2584, "to", ref _mc2586[1038], ((V)(600D)), Lit(ref _sh[1039], _ln[1039], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc2586[1039], ((V)(1D)), Lit(ref _sh[1038], _ln[1038], ((V)((-1D)))), ((V)("l"))), "to", ref _mc2586[1040], ((V)(400D)), Lit(ref _sh[1037], _ln[1037], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(hop_2248, V.Undef, t_2584, ((V)(5D)));
return default;
}, 1, "yum", true)), Lit(ref _sh[1045], _ln[1045], ((V)(0.6)), ((V)(135D)), ((V)(1D)), ((V)(0.6)), ((V)(1D)), ((V)("Dainty ballet bites with his eyes closed, then a twirl on tiptoe when he likes it.")), Fn((V _arrowThis2594, int _argc2587, V t_2593, V _a2590, V _a2591, V _a2592, V[] _rest2588) => {
return Call(sniffF_2242, V.Undef, t_2593, ((V)(1D)));
}, 1, "pre", true), Fn((V _arrowThis2602, int _argc2595, V t_2601, V _a2598, V _a2599, V _a2600, V[] _rest2596) => {
return Call(lipLick_2243, V.Undef, t_2601);
}, 1, "post", true), Fn((V _arrowThis2610, int _argc2603, V t_2609, V _a2606, V _a2607, V _a2608, V[] _rest2604) => {
MC[] _mc2611 = _mc;
Call(yay_2249, V.Undef, t_2609);
InvokeC(InvokeC(InvokeC(InvokeC(t_2609, "to", ref _mc2611[1041], ((V)(260D)), Lit(ref _sh[1044], _ln[1044], ((V)(1.5)), ((V)(150D)), ((V)(150D))), ((V)("io"))), "to", ref _mc2611[1042], ((V)(750D)), Lit(ref _sh[1043], _ln[1043], ((V)(360D)), ((V)(1D))), ((V)("io"))), "to", ref _mc2611[1043], ((V)(1D)), Lit(ref _sh[1042], _ln[1042], ((V)(0D))), ((V)("l"))), "to", ref _mc2611[1044], ((V)(260D)), Lit(ref _sh[1041], _ln[1041], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true)), Lit(ref _sh[1049], _ln[1049], ((V)(105D)), ((V)(1.1)), ((V)(2D)), ((V)(0.65)), ((V)(1D)), ((V)("Zippy quick bites, a spritz of zest after every few, a spin when she likes it.")), Fn((V _arrowThis2619, int _argc2612, V t_2618, V _a2615, V _a2616, V _a2617, V[] _rest2613) => {
return Call(sniffF_2242, V.Undef, t_2618, ((V)(1D)));
}, 1, "pre", true), Fn((V _arrowThis2627, int _argc2620, V t_2626, V _a2623, V _a2624, V _a2625, V[] _rest2621) => {
MC[] _mc2628 = _mc;
return InvokeC(t_2626, "e", ref _mc2628[1045], ((V)("emit")), ((V)("zest")), ((V)("head")), ((V)(3D)));
}, 1, "post", true), Fn((V _arrowThis2636, int _argc2629, V t_2635, V _a2632, V _a2633, V _a2634, V[] _rest2630) => {
MC[] _mc2637 = _mc;
Call(yay_2249, V.Undef, t_2635);
InvokeC(InvokeC(InvokeC(InvokeC(t_2635, "to", ref _mc2637[1046], ((V)(600D)), Lit(ref _sh[1048], _ln[1048], ((V)(360D)), ((V)(1D))), ((V)("io"))), "to", ref _mc2637[1047], ((V)(1D)), Lit(ref _sh[1047], _ln[1047], ((V)(0D))), ((V)("l"))), "e", ref _mc2637[1048], ((V)("emit")), ((V)("zest")), ((V)("head")), ((V)(4D))), "to", ref _mc2637[1049], ((V)(200D)), Lit(ref _sh[1046], _ln[1046], ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true)), Lit(ref _sh[1055], _ln[1055], ((V)(120D)), ((V)(2D)), ((V)(0.7)), ((V)(1D)), ((V)("Crisp crunchy bites, wipes her mouth neatly, a shiny sparkle when she likes it.")), Fn((V _arrowThis2645, int _argc2638, V t_2644, V _a2641, V _a2642, V _a2643, V[] _rest2639) => {
return Call(sniffF_2242, V.Undef, t_2644, ((V)(1D)));
}, 1, "pre", true), Fn((V _arrowThis2653, int _argc2646, V t_2652, V _a2649, V _a2650, V _a2651, V[] _rest2647) => {
MC[] _mc2654 = _mc;
InvokeC(InvokeC(InvokeC(t_2652, "to", ref _mc2654[1050], ((V)(260D)), Call(o_2235, V.Undef, Call(hand_2233, V.Undef, ((V)(1D)), ((V)(10D)), ((V)((-14D)))), Lit(ref _sh[1052], _ln[1052], ((V)(30D)))), ((V)("io"))), "to", ref _mc2654[1051], ((V)(200D)), Lit(ref _sh[1051], _ln[1051], ((V)((-14D)))), ((V)("io"))), "to", ref _mc2654[1052], ((V)(260D)), Call(o_2235, V.Undef, NOHANDS_2236, Lit(ref _sh[1050], _ln[1050], ((V)(0D)))), ((V)("io")));
return default;
}, 1, "post", true), Fn((V _arrowThis2662, int _argc2655, V t_2661, V _a2658, V _a2659, V _a2660, V[] _rest2656) => {
MC[] _mc2663 = _mc;
Call(yay_2249, V.Undef, t_2661);
InvokeC(InvokeC(InvokeC(t_2661, "to", ref _mc2663[1053], ((V)(150D)), Lit(ref _sh[1054], _ln[1054], ((V)(1D)), ((V)((-0.04)))), ((V)("o"))), "e", ref _mc2663[1054], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "to", ref _mc2663[1055], ((V)(300D)), Lit(ref _sh[1053], _ln[1053], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true)), Lit(ref _sh[1063], _ln[1063], ((V)(120D)), ((V)(1D)), ((V)(0.6)), ((V)(1D)), ((V)("Rolls up to it, small round bites, rocks and rolls happily when she likes it.")), Fn((V _arrowThis2671, int _argc2664, V t_2670, V _a2667, V _a2668, V _a2669, V[] _rest2665) => {
MC[] _mc2672 = _mc;
return InvokeC(InvokeC(t_2670, "to", ref _mc2672[1056], ((V)(400D)), Lit(ref _sh[1057], _ln[1057], ((V)(20D)), ((V)(3D))), ((V)("io"))), "to", ref _mc2672[1057], ((V)(300D)), Lit(ref _sh[1056], _ln[1056], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis2680, int _argc2673, V t_2679, V _a2676, V _a2677, V _a2678, V[] _rest2674) => {
return Call(lipLick_2243, V.Undef, t_2679);
}, 1, "post", true), Fn((V _arrowThis2688, int _argc2681, V t_2687, V _a2684, V _a2685, V _a2686, V[] _rest2682) => {
MC[] _mc2689 = _mc;
Call(yay_2249, V.Undef, t_2687);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2687, "to", ref _mc2689[1058], ((V)(350D)), Lit(ref _sh[1062], _ln[1062], ((V)((-24D))), ((V)((-3D)))), ((V)("io"))), "to", ref _mc2689[1059], ((V)(400D)), Lit(ref _sh[1061], _ln[1061], ((V)(24D)), ((V)(3D))), ((V)("io"))), "to", ref _mc2689[1060], ((V)(300D)), Lit(ref _sh[1060], _ln[1060], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc2689[1061], ((V)(300D)), Lit(ref _sh[1059], _ln[1059], ((V)(0.6))), ((V)("io"))), "to", ref _mc2689[1062], ((V)(300D)), Lit(ref _sh[1058], _ln[1058], ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true)), Lit(ref _sh[1070], _ln[1070], ((V)(0.5)), ((V)(145D)), ((V)(2D)), ((V)(0.8)), ((V)(1D)), ((V)("Chill, slow island bites, knocks on his belly when he is full, his hair fluffs when he likes it.")), Fn((V _arrowThis2697, int _argc2690, V t_2696, V _a2693, V _a2694, V _a2695, V[] _rest2691) => {
return Call(sniffF_2242, V.Undef, t_2696, ((V)(1D)));
}, 1, "pre", true), Fn((V _arrowThis2705, int _argc2698, V t_2704, V _a2701, V _a2702, V _a2703, V[] _rest2699) => {
MC[] _mc2706 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_2704, "to", ref _mc2706[1063], ((V)(250D)), Call(o_2235, V.Undef, Call(both_2234, V.Undef, ((V)(6D)), ((V)(8D))), Lit(ref _sh[1066], _ln[1066], ((V)(22D)), ((V)(22D)))), ((V)("io"))), "to", ref _mc2706[1064], ((V)(110D)), Lit(ref _sh[1065], _ln[1065], ((V)(12D)), ((V)(12D))), ((V)("o"))), "e", ref _mc2706[1065], ((V)("emit")), ((V)("knock")), ((V)("body")), ((V)(1D))), "to", ref _mc2706[1066], ((V)(200D)), Call(o_2235, V.Undef, NOHANDS_2236, Lit(ref _sh[1064], _ln[1064], ((V)(0D)), ((V)(0D)))), ((V)("io")));
return default;
}, 1, "post", true), Fn((V _arrowThis2714, int _argc2707, V t_2713, V _a2710, V _a2711, V _a2712, V[] _rest2708) => {
MC[] _mc2715 = _mc;
Call(yay_2249, V.Undef, t_2713);
InvokeC(InvokeC(t_2713, "to", ref _mc2715[1067], ((V)(150D)), Lit(ref _sh[1068], _ln[1068], ((V)(0.9)), ((V)(1D))), ((V)("o"))), "to", ref _mc2715[1068], ((V)(500D)), Lit(ref _sh[1067], _ln[1067], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(swing_2238, V.Undef, t_2713, ((V)(900D)), ((V)(2D)), Lit(ref _sh[1069], _ln[1069], ((V)(4D)), ((V)(1D))), ((V)("io")));
return default;
}, 1, "yum", true)), Lit(ref _sh[1073], _ln[1073], ((V)(0.5)), ((V)(140D)), ((V)(1D)), ((V)(0.65)), ((V)(1D)), ((V)("Leans forward to each bite and wobbles back, juicy bites, a happy roly-poly wobble when he likes it.")), Fn((V _arrowThis2723, int _argc2716, V t_2722, V _a2719, V _a2720, V _a2721, V[] _rest2717) => {
MC[] _mc2724 = _mc;
InvokeC(t_2722, "to", ref _mc2724[1069], ((V)(300D)), Lit(ref _sh[1071], _ln[1071], ((V)(5D))), ((V)("io")));
Call(jelly_2239, V.Undef, t_2722, ((V)(4D)), ((V)(2D)), ((V)(360D)), ((V)("tilt")));
return default;
}, 1, "pre", true), Fn((V _arrowThis2732, int _argc2725, V t_2731, V _a2728, V _a2729, V _a2730, V[] _rest2726) => {
return Call(lipLick_2243, V.Undef, t_2731);
}, 1, "post", true), Fn((V _arrowThis2740, int _argc2733, V t_2739, V _a2736, V _a2737, V _a2738, V[] _rest2734) => {
MC[] _mc2741 = _mc;
Call(yay_2249, V.Undef, t_2739);
InvokeC(t_2739, "to", ref _mc2741[1070], ((V)(200D)), Lit(ref _sh[1072], _ln[1072], ((V)(8D))), ((V)("o")));
Call(jelly_2239, V.Undef, t_2739, ((V)(7D)), ((V)(3D)), ((V)(380D)), ((V)("tilt")));
return default;
}, 1, "yum", true)), Lit(ref _sh[1078], _ln[1078], ((V)(0.6)), ((V)(150D)), ((V)(1D)), ((V)(1D)), ((V)(0.55)), ((V)(1D)), ((V)("Inspects it like a king, small royal bites, his crown flares and ruby seeds sparkle when he likes it.")), Fn((V _arrowThis2749, int _argc2742, V t_2748, V _a2745, V _a2746, V _a2747, V[] _rest2743) => {
MC[] _mc2750 = _mc;
return InvokeC(InvokeC(InvokeC(t_2748, "to", ref _mc2750[1071], ((V)(300D)), Lit(ref _sh[1075], _ln[1075], ((V)(0.08)), ((V)(0.5)), ((V)(4D))), ((V)("io"))), "wait", ref _mc2750[1072], ((V)(250D))), "to", ref _mc2750[1073], ((V)(260D)), Lit(ref _sh[1074], _ln[1074], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis2758, int _argc2751, V t_2757, V _a2754, V _a2755, V _a2756, V[] _rest2752) => {
return Call(lipLick_2243, V.Undef, t_2757);
}, 1, "post", true), Fn((V _arrowThis2766, int _argc2759, V t_2765, V _a2762, V _a2763, V _a2764, V[] _rest2760) => {
MC[] _mc2767 = _mc;
Call(yay_2249, V.Undef, t_2765);
InvokeC(InvokeC(InvokeC(t_2765, "to", ref _mc2767[1074], ((V)(150D)), Lit(ref _sh[1077], _ln[1077], ((V)(1D))), ((V)("o"))), "e", ref _mc2767[1075], ((V)("emit")), ((V)("arils")), ((V)("head")), ((V)(4D))), "to", ref _mc2767[1076], ((V)(400D)), Lit(ref _sh[1076], _ln[1076], ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true)), Lit(ref _sh[1085], _ln[1085], ((V)(0.6)), ((V)(135D)), ((V)(1D)), ((V)(0.7)), ((V)(1D)), ((V)("Dramatic first bite with her eyes closed - mmm! - her leaf flicks and she blushes when she likes it.")), Fn((V _arrowThis2775, int _argc2768, V t_2774, V _a2771, V _a2772, V _a2773, V[] _rest2769) => {
MC[] _mc2776 = _mc;
return InvokeC(InvokeC(t_2774, "to", ref _mc2776[1077], ((V)(260D)), Lit(ref _sh[1080], _ln[1080], ((V)(0.6)), ((V)(0.06))), ((V)("io"))), "to", ref _mc2776[1078], ((V)(200D)), Lit(ref _sh[1079], _ln[1079], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "pre", true), Fn((V _arrowThis2784, int _argc2777, V t_2783, V _a2780, V _a2781, V _a2782, V[] _rest2778) => {
MC[] _mc2785 = _mc;
return InvokeC(InvokeC(InvokeC(t_2783, "to", ref _mc2785[1079], ((V)(300D)), Lit(ref _sh[1082], _ln[1082], ((V)(0.7)), ((V)(1D)), ((V)(0.6))), ((V)("io"))), "wait", ref _mc2785[1080], ((V)(300D))), "to", ref _mc2785[1081], ((V)(300D)), Lit(ref _sh[1081], _ln[1081], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "post", true), Fn((V _arrowThis2793, int _argc2786, V t_2792, V _a2789, V _a2790, V _a2791, V[] _rest2787) => {
MC[] _mc2794 = _mc;
Call(yay_2249, V.Undef, t_2792);
InvokeC(InvokeC(InvokeC(t_2792, "to", ref _mc2794[1082], ((V)(200D)), Lit(ref _sh[1084], _ln[1084], ((V)(1D)), ((V)(0.5)), ((V)((-4D)))), ((V)("o"))), "e", ref _mc2794[1083], ((V)("emit")), ((V)("mjuice")), ((V)("head")), ((V)(2D))), "to", ref _mc2794[1084], ((V)(400D)), Lit(ref _sh[1083], _ln[1083], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true)), Lit(ref _sh[1088], _ln[1088], ((V)(110D)), ((V)(1.1)), ((V)(1D)), ((V)(0.6)), ((V)(1D)), ((V)("Bubbly quick bites with her beads jiggling, then a sparkly jiggle when she likes it.")), Fn((V _arrowThis2802, int _argc2795, V t_2801, V _a2798, V _a2799, V _a2800, V[] _rest2796) => {
return Call(sniffF_2242, V.Undef, t_2801, ((V)(1D)));
}, 1, "pre", true), Fn((V _arrowThis2810, int _argc2803, V t_2809, V _a2806, V _a2807, V _a2808, V[] _rest2804) => {
return Call(lipLick_2243, V.Undef, t_2809);
}, 1, "post", true), Fn((V _arrowThis2818, int _argc2811, V t_2817, V _a2814, V _a2815, V _a2816, V[] _rest2812) => {
MC[] _mc2819 = _mc;
Call(yay_2249, V.Undef, t_2817);
InvokeC(InvokeC(InvokeC(t_2817, "to", ref _mc2819[1085], ((V)(150D)), Lit(ref _sh[1087], _ln[1087], ((V)(1.4))), ((V)("o"))), "e", ref _mc2819[1086], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "to", ref _mc2819[1087], ((V)(600D)), Lit(ref _sh[1086], _ln[1086], ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true)));
InvokeC(GetC(GetC(R_2232, "FRUITLIB", ref _ic2251[97]), "KEYS", ref _ic2251[98]), "forEach", ref _mc2277[1089], Fn((V _arrowThis2827, int _argc2820, V k_2826, V _a2823, V _a2824, V _a2825, V[] _rest2821) => {
IC[] _ic2829 = _ic;
V c_2828 = default;
c_2828 = GetK(C_2250, k_2826);
if (!(Truthy(GetC(c_2828, "love", ref _ic2829[95])))) {
SetC(c_2828, "love", Fn((V _arrowThis2837, int _argc2830, V t_2836, V _a2833, V _a2834, V _a2835, V[] _rest2831) => {
MC[] _mc2838 = _mc;
Call(hearts_2244, V.Undef, t_2836, ((V)(2D)));
InvokeC(c_2828, "yum", ref _mc2838[1088], t_2836);
return default;
}, 1, "", true), ref _ic2829[96]);
}
return default;
}, 1, "", true));
Call(buildAll_2246, V.Undef, C_2250);
return default;
}, 0, "boot", false)), V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
