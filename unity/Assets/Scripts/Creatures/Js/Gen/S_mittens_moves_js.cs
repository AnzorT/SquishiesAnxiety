// mittens-moves.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_mittens_moves_js
    {
        static System.Text.RegularExpressions.Regex RX0;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("y$", "");
_ic = NewIC(315);
_mc = NewMC(519);
_sh = new Shape[411];
_ln = new string[][] {
new string[] { "loop" },
new string[] { "dur" },
new string[] { "k", "ev", "emit" },
new string[] { "arm", "hx", "hy", "hz", "ear", "wink", "foot", "eye", "paw" },
new string[] { "arm", "hx", "hy", "hz", "ear", "wink", "foot", "eye", "paw" },
new string[] { "footL", "sq" },
new string[] { "spin", "turn", "lean", "x", "htilt", "footL", "wag" },
new string[] { "lx" },
new string[] { "sq" },
new string[] { "footR", "sq" },
new string[] { "spin", "turn", "lean", "x", "footR", "htilt", "wag" },
new string[] { "lx" },
new string[] { "sq" },
new string[] { "footL", "sq" },
new string[] { "spin", "turn", "lean", "x", "footL", "htilt", "wag" },
new string[] { "lx" },
new string[] { "hyaw", "pitch", "earL", "earR" },
new string[] { "hyaw", "pitch", "earL", "earR", "htilt" },
new string[] { "hyaw", "pitch", "earL", "earR" },
new string[] { "lx" },
new string[] { "twist", "bend", "wag" },
new string[] { "twist", "turn", "bend", "wag" },
new string[] { "lean" },
new string[] { "soft", "stretch" },
new string[] { "close", "sq", "earL", "earR" },
new string[] { "open", "smile" },
new string[] { "open", "smile" },
new string[] { "sq", "pitch", "open", "mw", "close", "armL", "armR", "hLy", "hRy", "earL", "earR", "tongue", "lift", "tilt" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "sq", "pitch", "open", "mw", "close", "armL", "armR", "hLy", "hRy", "earL", "earR", "tongue", "lift" },
new string[] { "sq", "pitch", "close" },
new string[] { "wag", "sq" },
new string[] { "wag", "sq" },
new string[] { "sq", "hap", "smile" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "x", "lean", "armL", "armR", "htilt", "turn", "hap", "smile" },
new string[] { "footL" },
new string[] { "footL", "lean" },
new string[] { "x", "lean", "armL", "armR", "htilt", "turn" },
new string[] { "footR" },
new string[] { "footR", "lean" },
new string[] { "x", "lean", "htilt", "turn", "pitch", "footL", "footR", "armL", "armR" },
new string[] { "footL" },
new string[] { "footR" },
new string[] { "sq", "tilt" },
new string[] { "sq", "tilt", "lean", "htilt", "armL", "armR", "hLy", "hRy", "wide", "earL", "earR" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq", "armL", "armR", "earL", "earR", "hap", "smile", "open" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "lift" },
new string[] { "lift" },
new string[] { "sq", "armL", "armR", "open", "winkR" },
new string[] { "sq", "pitch", "armL", "armR", "htilt", "turn", "x", "winkR", "open" },
new string[] { "sq", "lift" },
new string[] { "sq", "pitch", "armL", "armR", "htilt", "turn", "x" },
new string[] { "chest", "mouth" },
new string[] { "chest", "mouth" },
new string[] { "two", "R" },
new string[] { "open", "puff", "htilt", "sq", "mw" },
new string[] { "open", "puff", "htilt", "sq", "mw" },
new string[] { "sq", "pitch" },
new string[] { "puff", "sq", "pitch", "open", "htilt" },
new string[] { "open", "sq", "earL", "earR" },
new string[] { "open", "pitch", "ly", "lean", "hap", "wide" },
new string[] { "sq", "earL", "earR", "lean", "pitch", "ly", "puff", "wide" },
new string[] { "pitch", "ly" },
new string[] { "open", "sq", "puff" },
new string[] { "open", "mw", "sq" },
new string[] { "puff", "mw" },
new string[] { "hLx", "hRx", "pitch", "ly", "turn" },
new string[] { "open", "sq" },
new string[] { "open", "hLx", "hRx", "turn" },
new string[] { "wide" },
new string[] { "hLx", "hRx", "turn", "sq", "wide" },
new string[] { "turn", "puff" },
new string[] { "open", "mw", "turn" },
new string[] { "puff", "mw", "open", "turn" },
new string[] { "ly" },
new string[] { "tongue", "pitch", "sq", "open" },
new string[] { "tongue", "pitch", "sq", "open", "hap", "turn" },
new string[] { "tongue", "turn", "hap", "smile" },
new string[] { "sq", "wide", "hap" },
new string[] { "open", "mw", "puff", "sq" },
new string[] { "open", "mw", "pitch", "wide" },
new string[] { "pitch", "ly", "mw", "open" },
new string[] { "sq", "open", "mw" },
new string[] { "sq", "open", "mw" },
new string[] { "open", "mw", "puff", "pitch" },
new string[] { "mw", "open", "puff", "sq", "wide" },
new string[] { "puff", "sq", "wide" },
new string[] { "puff", "sq" },
new string[] { "puff", "sq" },
new string[] { "mw", "open", "puff" },
new string[] { "pitch" },
new string[] { "sq" },
new string[] { "open", "mw", "sq", "puff", "htilt", "wide" },
new string[] { "open", "mw", "pitch", "htilt", "wide", "sq" },
new string[] { "open", "sq", "puff" },
new string[] { "open", "pitch" },
new string[] { "sq" },
new string[] { "hap", "smile", "open", "sq", "pitch" },
new string[] { "hLx", "hLy", "htilt", "lean" },
new string[] { "hLx", "hLy", "htilt", "lean" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "sq", "armL", "armR" },
new string[] { "lift", "sq" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "sq", "hLx", "hLy", "htilt", "lean" },
new string[] { "x", "htilt", "lean" },
new string[] { "htilt", "lean", "x" },
new string[] { "htilt", "lean", "x" },
new string[] { "hap", "smile", "blush", "sq" },
new string[] { "tongue", "open", "sqz" },
new string[] { "red", "wide", "earL", "earR" },
new string[] { "wide", "open", "sq" },
new string[] { "hRx", "tongue" },
new string[] { "hRx", "tongue" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "red", "frown" },
new string[] { "red", "tongue", "sqz", "open", "wide", "earL", "earR", "hRx", "hRy", "sq" },
new string[] { "sqz", "mw", "open", "sq", "earL", "earR", "pitch" },
new string[] { "x" },
new string[] { "x" },
new string[] { "sqz", "mw", "open", "sq", "earL", "earR", "pitch", "turn", "x", "smile", "hap" },
new string[] { "turn" },
new string[] { "turn" },
new string[] { "armL", "armR", "earL", "earR" },
new string[] { "sqz", "sq", "frown" },
new string[] { "x" },
new string[] { "x" },
new string[] { "sqz", "frown", "hLx", "hLy", "hRx", "hRy", "armL", "armR", "earL", "earR", "sq", "x", "hap", "smile" },
new string[] { "length" },
new string[] { "label", "d", "hold", "style", "n", "react", "bm", "svg" },
new string[] { "label", "d", "hold", "style", "n", "react", "rot", "bm", "svg" },
new string[] { "label", "d", "hold", "style", "n", "react", "bm", "svg" },
new string[] { "label", "d", "hold", "style", "n", "react", "bm", "svg" },
new string[] { "winkL", "lx", "wide", "hap" },
new string[] { "hLx", "hRx" },
new string[] { "hLx", "hRx" },
new string[] { "hLx", "hLy", "hRx", "hRy", "lx", "ly", "winkL", "pitch", "wide" },
new string[] { "pitch", "ly", "open", "armR" },
new string[] { "pitch", "ly", "open", "armR" },
new string[] { "label", "d", "hold", "style", "n", "then", "react", "bm", "svg" },
new string[] { "label", "d", "hold", "style", "react", "bm", "svg" },
new string[] { "label", "d", "hold", "style", "react", "svg" },
new string[] { "label", "d", "hold", "style", "n", "seed", "react", "bm", "svg" },
new string[] { "label", "d", "hold", "style", "react", "sc", "svg" },
new string[] { "label", "d", "hold", "style", "n", "then", "react", "bm", "svg" },
new string[] { "label", "d", "hold", "style", "react", "wins", "svg" },
new string[] { "label", "d", "hold", "style", "n", "react", "bm", "svg" },
new string[] { "label", "d", "hold", "style", "n", "swirl", "react", "grip", "svg" },
new string[] { "sq", "wide", "armL", "armR", "open" },
new string[] { "lift", "sq" },
new string[] { "sq", "lift", "wide", "armL", "armR", "open" },
new string[] { "sq" },
new string[] { "label", "d", "hold", "style", "n", "chew", "react", "rot", "bm", "svg" },
new string[] { "label", "d", "hold", "style", "n", "chew", "react", "bm", "svg" },
new string[] { "label", "d", "hold", "style", "react", "mp", "svg" },
new string[] { "label", "d", "hold", "style", "n", "then", "react", "bm", "svg" },
new string[] { "apple", "banana", "carrot", "cookie", "donut", "pizza", "icecream", "burger", "sushi", "watermelon", "strawberry", "cupcake", "noodles", "corn", "lollipop", "fish", "pepper", "lemon", "juice", "popsicle" },
new string[] { "wide", "smile", "hap", "sq", "earL", "earR" },
new string[] { "wide", "ly", "pitch", "sq", "earL", "earR" },
new string[] { "prop" },
new string[] { "FOODS", "foodProp", "HOLD", "REACT" },
new string[] { "pitch", "ly", "smile" },
new string[] { "hRx", "hRy", "lean", "htilt" },
new string[] { "hRx", "hRy", "lean", "htilt" },
new string[] { "sq", "hap" },
new string[] { "sq", "hap" },
new string[] { "sq", "hap", "smile", "open" },
new string[] { "sq", "open" },
new string[] { "pitch", "ly" },
new string[] { "dy" },
new string[] { "prop" },
new string[] { "armL", "armR", "close", "smile", "pitch", "earL", "earR" },
new string[] { "hLy", "hRy", "htilt", "sq" },
new string[] { "hLy", "hRy", "htilt", "sq" },
new string[] { "open", "wag" },
new string[] { "open", "wag" },
new string[] { "close", "turn", "htilt", "hap", "smile" },
new string[] { "turn", "htilt" },
new string[] { "turn", "htilt" },
new string[] { "hLx", "hLy", "hRx", "hRy", "armL", "armR", "earL", "earR", "wag" },
new string[] { "fx" },
new string[] { "sqz", "mw", "open", "puff" },
new string[] { "hLx", "hLy", "hRx", "hRy", "htilt" },
new string[] { "hLx", "hLy", "hRx", "hRy", "htilt" },
new string[] { "turn", "htilt", "hap", "smile" },
new string[] { "turn", "htilt" },
new string[] { "turn", "htilt" },
new string[] { "sqz", "mw", "open", "puff" },
new string[] { "hLx", "hLy", "hRx", "hRy", "sq" },
new string[] { "sq" },
new string[] { "armR", "spin", "lx", "turn", "tongue", "footL" },
new string[] { "armR", "spin", "sq" },
new string[] { "armR", "spin", "sq" },
new string[] { "footL", "footR" },
new string[] { "footL", "footR" },
new string[] { "hRx", "hRy", "hRz", "armR", "spin", "lx", "turn", "tongue", "footL", "footR", "sq", "hap", "smile" },
new string[] { "dy", "rot" },
new string[] { "propZ", "prop" },
new string[] { "hap", "smile", "open" },
new string[] { "armL", "armR", "sq", "lift", "earL", "earR" },
new string[] { "armL", "armR", "sq", "lift", "earL", "earR" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "armL", "armR", "sq", "earL", "earR", "open" },
new string[] { "mw" },
new string[] { "lx", "turn", "pitch", "mw", "blush", "hap", "open" },
new string[] { "hLx", "hRx", "lx", "turn" },
new string[] { "hLx", "hRx", "lx", "turn" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "wide", "earL", "earR", "hap", "smile", "open" },
new string[] { "wide", "sq", "earL", "earR" },
new string[] { "sq" },
new string[] { "ly", "pitch", "smile" },
new string[] { "hold", "squish" },
new string[] { "prop" },
new string[] { "mw", "open", "sq", "lx", "ly", "pitch", "hap", "smile" },
new string[] { "puff", "mw", "open", "sq" },
new string[] { "puff", "pitch", "lx", "ly" },
new string[] { "armL", "hLy", "hap", "open" },
new string[] { "armL", "hLy" },
new string[] { "dx", "dy" },
new string[] { "prop" },
new string[] { "sq", "close", "earL", "earR" },
new string[] { "wide", "lx", "ly", "htilt", "hap", "smile" },
new string[] { "htilt", "lx", "ly" },
new string[] { "htilt", "lx", "ly" },
new string[] { "spin", "htilt", "sqz", "open", "close", "sq", "wide" },
new string[] { "spin", "htilt", "sqz", "open" },
new string[] { "spin", "htilt" },
new string[] { "turn", "htilt", "hap", "smile" },
new string[] { "turn", "htilt" },
new string[] { "turn", "htilt" },
new string[] { "pitch", "lean", "close", "smile", "armL", "armR", "sq", "earL", "earR" },
new string[] { "sq", "pitch" },
new string[] { "sq", "pitch" },
new string[] { "open", "mw" },
new string[] { "open", "mw" },
new string[] { "footL", "footR" },
new string[] { "footL", "footR" },
new string[] { "pitch", "lean", "close", "armL", "armR", "sq", "earL", "earR", "hap" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "hLx", "hLy", "hRx", "hRy", "pitch", "lean", "armL", "armR", "smile", "earL", "earR" },
new string[] { "close" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "close", "smile" },
new string[] { "sq", "pitch" },
new string[] { "sq", "pitch" },
new string[] { "sq" },
new string[] { "lift", "sq" },
new string[] { "sq", "lift" },
new string[] { "hap", "smile", "blush", "sq" },
new string[] { "hLx", "hLy", "hRx", "hRy", "close", "earL", "earR" },
new string[] { "hLx", "hRx", "hLy", "hRy" },
new string[] { "hLx", "hRx", "hLy", "hRy" },
new string[] { "close" },
new string[] { "pitch", "lean", "armL", "armR" },
new string[] { "prop" },
new string[] { "sl", "smile", "close", "sq", "earL", "earR", "armL", "armR", "red" },
new string[] { "sq", "red", "close" },
new string[] { "sq", "red", "close" },
new string[] { "red" },
new string[] { "open", "sq" },
new string[] { "hRx", "hRy", "armR", "open", "sq" },
new string[] { "hRx", "hRy" },
new string[] { "armR", "wide" },
new string[] { "sq", "earL", "earR", "sl", "close", "red" },
new string[] { "wide", "armR", "red" },
new string[] { "armR" },
new string[] { "armR", "sq" },
new string[] { "hRx", "hRy", "tongue", "open" },
new string[] { "hRx" },
new string[] { "hRx" },
new string[] { "red", "tongue", "open", "close", "sl" },
new string[] { "prop" },
new string[] { "belly", "shampoo", "face", "back", "splash", "duck", "bubbles", "shake", "ears", "soak" },
new string[] { "tap" },
new string[] { "hRx", "hRy", "armR", "frown", "puff", "smile", "ly", "htilt" },
new string[] { "hRx", "htilt" },
new string[] { "hRx", "htilt" },
new string[] { "armR" },
new string[] { "sq", "sqz", "frown", "puff", "ly", "earL", "earR" },
new string[] { "sq" },
new string[] { "sq", "pitch" },
new string[] { "sq", "sqz", "earL", "earR", "pitch" },
new string[] { "tap" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "turn", "htilt", "hap", "smile" },
new string[] { "turn", "htilt" },
new string[] { "turn", "htilt" },
new string[] { "tap" },
new string[] { "turn" },
new string[] { "turn" },
new string[] { "hRx", "hRy", "hap", "smile" },
new string[] { "hRx" },
new string[] { "hRx" },
new string[] { "sqz", "open" },
new string[] { "pitch", "open", "sq", "earL", "earR", "lean" },
new string[] { "pitch", "open", "sqz", "close", "sq", "lean", "earL", "earR" },
new string[] { "pitch", "open", "close", "sq" },
new string[] { "pitch", "open", "sq" },
new string[] { "cross", "ly", "wide", "pitch", "open", "close", "sq", "earL", "earR" },
new string[] { "cross", "ly", "pitch", "wide" },
new string[] { "tap" },
new string[] { "frown" },
new string[] { "sq" },
new string[] { "tap" },
new string[] { "sq", "htilt" },
new string[] { "sq", "htilt" },
new string[] { "blush", "hap", "smile", "open", "sq" },
new string[] { "hap", "sqz", "open", "smile" },
new string[] { "sq", "pitch", "sqz" },
new string[] { "sq", "lift", "htilt" },
new string[] { "sq", "lift", "htilt" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "tap" },
new string[] { "sq", "pitch" },
new string[] { "hLx", "hLy", "hRx", "hRy", "sq", "pitch", "open", "lift", "htilt", "wag" },
new string[] { "tap" },
new string[] { "x", "tilt", "lean", "lx", "turn", "wide", "open", "frown" },
new string[] { "x", "tilt", "lean", "lift" },
new string[] { "tap" },
new string[] { "footL", "footR", "tilt" },
new string[] { "sq", "armL", "armR", "open", "wide", "earL", "earR" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq", "armL", "armR", "earL", "earR", "open" },
new string[] { "tap" },
new string[] { "spin", "turn", "lx", "ly", "curl", "wag", "puff", "frown" },
new string[] { "frown", "puff" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "spin", "turn", "lx", "ly", "wide" },
new string[] { "sq", "open" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq", "wag", "open" },
new string[] { "sq", "wide", "curl" },
new string[] { "seq", "k" },
new string[] { "pitch", "ly", "frown", "teary", "earL", "earR", "sl", "sq", "curl", "armL", "armR" },
new string[] { "frown", "open" },
new string[] { "frown", "open" },
new string[] { "sq", "pitch" },
new string[] { "sq", "pitch" },
new string[] { "sq", "pitch" },
new string[] { "sq", "pitch" },
new string[] { "hRx", "hRy", "htilt" },
new string[] { "hRy", "hRx" },
new string[] { "hRy", "hRx" },
new string[] { "htilt" },
new string[] { "sq", "pitch" },
new string[] { "sq", "pitch" },
new string[] { "pitch", "open", "mw", "sqz", "earL", "earR", "sq" },
new string[] { "open" },
new string[] { "open" },
new string[] { "frown", "teary", "pitch", "sq", "earL", "earR" },
new string[] { "sq", "lift", "x" },
new string[] { "sq", "lift", "x" },
new string[] { "armL", "armR", "htilt" },
new string[] { "armL", "armR", "htilt" },
new string[] { "pitch", "open", "mw", "sqz" },
new string[] { "sq" },
new string[] { "open", "mw", "pitch", "sq", "armL", "armR", "htilt", "x", "lift" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "lift", "x" },
new string[] { "lift", "x" },
new string[] { "teary", "sqz", "frown", "earL", "earR" },
new string[] { "sq" },
new string[] { "sq", "pitch" },
new string[] { "hLx", "hLy", "hRx", "hRy", "open", "mw", "sqz", "pitch", "x", "lift" },
new string[] { "lean", "tilt", "wide", "tongue", "open", "sqz", "earL", "earR", "armR", "hRy", "turn", "lx", "ly", "pitch" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "armR", "hRy", "turn", "pitch", "lx", "ly", "lean" },
new string[] { "x" },
new string[] { "x" },
new string[] { "armL", "hLy", "turn", "pitch", "lx", "ly", "earL", "earR", "sl", "frown", "smile" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "armL", "hLy", "turn", "pitch", "lx", "ly" },
new string[] { "hRx", "hRy", "armR", "htilt", "blush" },
new string[] { "hRx" },
new string[] { "hRx" },
new string[] { "armR" },
new string[] { "hRx", "hRy", "puff", "frown", "blush", "smile", "htilt" },
new string[] { "hRx" },
new string[] { "hRx" },
new string[] { "lean", "tilt", "wide", "tongue", "open", "sqz", "frown", "puff", "earL", "earR", "pitch", "turn" },
new string[] { "emit" },
new string[] { "spin" },
new string[] { "sq", "tilt", "htilt", "armL", "armR", "earL", "earR", "wag", "hap" },
new string[] { "whip" },
new string[] { "name", "where", "items" },
new string[] { "name", "where", "items" },
new string[] { "name", "where", "items" },
new string[] { "name", "where", "items" },
new string[] { "name", "where", "items" },
new string[] { "name", "where", "items" },
new string[] { "name", "where", "items" }
};
Call(Named(boot_207 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc249 = _mc;
IC[] _ic206 = _ic;
V R_8 = default;
V REST_9 = default;
V r2_10 = default;
V SM_11 = default;
double TAU_12 = 0;
V TL_13 = default;
V S_14 = default;
V hand_15 = default;
V both_16 = default;
V o_17 = default;
V ST_18 = default;
V wave_19 = default;
V HOLD_20 = default;
V chew_21 = default;
V gulp_22 = default;
V bite_23 = default;
V STYLE_24 = default;
V REACT_25 = default;
V foodProp_26 = default;
V top_27 = default;
V FOODS_28 = default;
V meal_29 = default;
V toolProp_30 = default;
V SPONGE_31 = default;
V BRUSH_32 = default;
V DUCK_33 = default;
V WAND_34 = default;
V FOAM_35 = default;
V foamFx_36 = default;
V B_37 = default;
V fxs_38 = default;
V SOAP_39 = default;
V soapFx_40 = default;
V MINI_41 = default;
V SOAPCFG_42 = default;
V pokeEar_43 = default;
V pokeEye_44 = default;
V pokeCheek_45 = default;
V pokeSide_46 = default;
V pokeFoot_47 = default;
V whip_48 = default;
V F_49 = default;
if (_self1.IsNullish) _self1 = GlobalV;
TL_13 = Fn((V _self50, int _argc51, V _a53, V _a54, V _a55, V _a56, V[] _rest52) => {
V k_57 = default;
V ev_58 = default;
V em_59 = default;
V t_60 = default;
V o_61 = default;
if (_self50.IsNullish) _self50 = GlobalV;
k_57 = NewObj(0).V;
ev_58 = Arr();
em_59 = Arr();
t_60 = ((V)(0D));
o_61 = NewObj(11).Getter("t", Fn((V _self62, int _argc63, V _a65, V _a66, V _a67, V _a68, V[] _rest64) => {
if (_self62.IsNullish) _self62 = GlobalV;
return t_60;
return default;
}, 0, "t", false)).Put("to", Fn((V _self69, int _argc70, V dt_76, V v_77, V ez_78, V _a75, V[] _rest71) => {
MC[] _mc83 = _mc;
if (_self69.IsNullish) _self69 = GlobalV;
{
foreach (V _k79 in ForInKeys(v_77)) {
V p_80 = default;
p_80 = _k79;
V L_81 = default;
L_81 = (GetK(k_57, p_80) is var _t82 && Truthy(_t82) ? _t82 : SetK(k_57, p_80, Arr(Arr(((V)(0D)), GetK(REST_9, p_80)))));
if (Lt(GetI(GetIdx(L_81, (ToNum(GetLen(L_81)) - 1D)), 0), t_60)) {
PushC(L_81, ref _mc83[0], Arr(t_60, GetI(GetIdx(L_81, (ToNum(GetLen(L_81)) - 1D)), 1), ((V)("l"))));
}
}
}
t_60 = Add(t_60, dt_76);
{
foreach (V _k84 in ForInKeys(v_77)) {
V p_85 = default;
p_85 = _k84;
PushC(GetK(k_57, p_85), ref _mc83[1], Arr(t_60, GetK(v_77, p_85), (ez_78 is var _t86 && Truthy(_t86) ? _t86 : ((V)("io")))));
}
}
return o_61;
return default;
}, 3, "to", false)).Put("wait", Fn((V _self87, int _argc88, V dt_94, V _a91, V _a92, V _a93, V[] _rest89) => {
if (_self87.IsNullish) _self87 = GlobalV;
t_60 = Add(t_60, dt_94);
return o_61;
return default;
}, 1, "wait", false)).Put("at", Fn((V _self95, int _argc96, V x_102, V _a99, V _a100, V _a101, V[] _rest97) => {
if (_self95.IsNullish) _self95 = GlobalV;
t_60 = x_102;
return o_61;
return default;
}, 1, "at", false)).Put("e", Fn((V _self103, int _argc104, V _a106, V _a107, V _a108, V _a109, V[] _rest105) => {
MC[] _mc111 = _mc;
V a_110 = default;
if (_self103.IsNullish) _self103 = GlobalV;
a_110 = RestArgs(0, _argc104, _a106, _a107, _a108, _a109, _rest105);
PushC(ev_58, ref _mc111[2], new ArrBuilder().Add(t_60).Spread(a_110).V);
return o_61;
return default;
}, 1, "e", false)).Put("em", Fn((V _self112, int _argc113, V dur_119, V every_120, V preset_121, V where_122, V[] _rest114) => {
MC[] _mc124 = _mc;
V n_123 = default;
if (_self112.IsNullish) _self112 = GlobalV;
n_123 = (_argc113 > 4 ? _rest114[0] : V.Undef);
PushC(em_59, ref _mc124[3], Arr(t_60, Add(t_60, dur_119), every_120, preset_121, where_122, n_123));
return o_61;
return default;
}, 5, "em", false)).Put("osc", Fn((V _self125, int _argc126, V dt_132, V n_133, V A_134, V B_135, V[] _rest127) => {
MC[] _mc142 = _mc;
double h_137 = 0;
V ez_136 = default;
if (_self125.IsNullish) _self125 = GlobalV;
ez_136 = (_argc126 > 4 ? _rest127[0] : V.Undef);
h_137 = ((ToNum(dt_132) / ToNum(n_133)) / 2D);
{
double i_138 = 0;
i_138 = 0D;
while (true) {
if (!(Lt(((V)(i_138)), n_133))) break;
InvokeC(InvokeC(o_61, "to", ref _mc142[4], ((V)(h_137)), A_134, (ez_136 is var _t141 && Truthy(_t141) ? _t141 : ((V)("io")))), "to", ref _mc142[5], ((V)(h_137)), B_135, (ez_136 is var _t140 && Truthy(_t140) ? _t140 : ((V)("io"))));
i_138++;
}
}
return o_61;
return default;
}, 5, "osc", false)).Put("rest", Fn((V _self143, int _argc144, V dt_150, V ez_151, V _a148, V _a149, V[] _rest145) => {
MC[] _mc156 = _mc;
V b_152 = default;
if (_self143.IsNullish) _self143 = GlobalV;
b_152 = NewObj(0).V;
{
foreach (V _k153 in ForInKeys(k_57)) {
V p_154 = default;
p_154 = _k153;
SetK(b_152, p_154, GetK(REST_9, p_154));
}
}
return InvokeC(o_61, "to", ref _mc156[6], (dt_150 is var _t155 && Truthy(_t155) ? _t155 : ((V)(450D))), b_152, ez_151);
return default;
}, 2, "rest", false)).Put("out", Fn((V _self157, int _argc158, V x_164, V loop_165, V _a162, V _a163, V[] _rest159) => {
MC[] _mc177 = _mc;
if (_self157.IsNullish) _self157 = GlobalV;
{
foreach (V _k166 in ForInKeys(k_57)) {
V p_167 = default;
p_167 = _k166;
InvokeC(GetK(k_57, p_167), "sort", ref _mc177[7], Fn((V _arrowThis176, int _argc168, V a_174, V b_175, V _a172, V _a173, V[] _rest169) => {
return ((V)((ToNum(GetI(a_174, 0)) - ToNum(GetI(b_175, 0)))));
}, 2, "", true));
}
}
InvokeC(ev_58, "sort", ref _mc177[8], Fn((V _arrowThis186, int _argc178, V a_184, V b_185, V _a182, V _a183, V[] _rest179) => {
return ((V)((ToNum(GetI(a_184, 0)) - ToNum(GetI(b_185, 0)))));
}, 2, "", true));
return Object_assign((Truthy(loop_165) ? Lit(ref _sh[0], _ln[0], t_60) : Lit(ref _sh[1], _ln[1], t_60)), Lit(ref _sh[2], _ln[2], k_57, ev_58, em_59), (x_164 is var _t187 && Truthy(_t187) ? _t187 : NewObj(0).V));
return default;
}, 2, "out", false)).Put("done", Fn((V _self188, int _argc189, V x_195, V _a192, V _a193, V _a194, V[] _rest190) => {
MC[] _mc196 = _mc;
if (_self188.IsNullish) _self188 = GlobalV;
return InvokeC(o_61, "out", ref _mc196[9], x_195);
return default;
}, 1, "done", false)).Put("loop", Fn((V _self197, int _argc198, V x_204, V _a201, V _a202, V _a203, V[] _rest199) => {
MC[] _mc205 = _mc;
if (_self197.IsNullish) _self197 = GlobalV;
return InvokeC(o_61, "out", ref _mc205[10], x_204, (true ? V.True : V.False));
return default;
}, 1, "loop", false)).V;
return o_61;
return default;
}, 0, "TL", false);
R_8 = GetC(GV("window", ref _ic206[0]), "RiveRig", ref _ic206[1]);
if ((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "REST", ref _ic206[2]))))) {
Call(GV("setTimeout", ref _ic206[3]), V.Undef, boot_207.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_8, "movesV", ref _ic206[4]))) {
return default;
}
SetC(R_8, "movesV", ((V)(1D)), ref _ic206[5]);
REST_9 = GetC(R_8, "REST", ref _ic206[6]);
r2_10 = GetC(R_8, "r2", ref _ic206[7]);
SM_11 = GetC(R_8, "SM", ref _ic206[8]);
TAU_12 = (System.Math.PI * 2D);
S_14 = Fn((V _arrowThis215, int _argc208, V s_214, V _a211, V _a212, V _a213, V[] _rest209) => {
return (LtN(s_214, 0D) ? Lit(ref _sh[3], _ln[3], ((V)("armL")), ((V)("hLx")), ((V)("hLy")), ((V)("hLz")), ((V)("earL")), ((V)("winkL")), ((V)("footL")), ((V)("eyeL")), ((V)("pawL"))) : Lit(ref _sh[4], _ln[4], ((V)("armR")), ((V)("hRx")), ((V)("hRy")), ((V)("hRz")), ((V)("earR")), ((V)("winkR")), ((V)("footR")), ((V)("eyeR")), ((V)("pawR"))));
}, 1, "", true);
hand_15 = Fn((V _arrowThis226, int _argc216, V s_222, V inX_223, V y_224, V z_225, V[] _rest217) => {
IC[] _ic229 = _ic;
V k_227 = default;
V q_228 = default;
k_227 = Call(S_14, V.Undef, s_222);
q_228 = NewObj(2).PutK(GetC(k_227, "hx", ref _ic229[9]), (LtN(s_222, 0D) ? inX_223 : ((V)((-ToNum(inX_223)))))).PutK(GetC(k_227, "hy", ref _ic229[10]), y_224).V;
if (!z_225.IsNullish) {
SetK(q_228, GetC(k_227, "hz", ref _ic229[11]), z_225);
}
return q_228;
return default;
}, 4, "", true);
both_16 = Fn((V _arrowThis239, int _argc230, V inX_236, V y_237, V z_238, V _a235, V[] _rest231) => {
return Object_assign(Call(hand_15, V.Undef, ((V)((-1D))), inX_236, y_237, z_238), Call(hand_15, V.Undef, ((V)(1D)), inX_236, y_237, z_238));
}, 3, "", true);
o_17 = Fn((V _arrowThis247, int _argc240, V _a242, V _a243, V _a244, V _a245, V[] _rest241) => {
IC[] _ic248 = _ic;
V a_246 = default;
a_246 = RestArgs(0, _argc240, _a242, _a243, _a244, _a245, _rest241);
return InvokeSpread(GV("Object", ref _ic248[12]), "assign", new ArrBuilder().Add(NewObj(0).V).Spread(a_246).V);
}, 1, "", true);
ST_18 = NewObj(0).V;
SetC(ST_18, "idle_look", InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc249[11], ((V)(240D)), Lit(ref _sh[15], _ln[15], ((V)((-0.9)))), ((V)("o"))), "to", ref _mc249[12], ((V)(520D)), Lit(ref _sh[14], _ln[14], ((V)((-34D))), ((V)((-0.4))), ((V)((-1.4))), ((V)((-1.2))), ((V)(2.2)), ((V)((-2D))), ((V)(10D))), ((V)("io"))), "to", ref _mc249[13], ((V)(160D)), Lit(ref _sh[13], _ln[13], ((V)(0D)), ((V)(0.035))), ((V)("io"))), "to", ref _mc249[14], ((V)(220D)), Lit(ref _sh[12], _ln[12], ((V)(0D))), ((V)("io"))), "wait", ref _mc249[15], ((V)(800D))), "e", ref _mc249[16], ((V)("blink"))), "to", ref _mc249[17], ((V)(240D)), Lit(ref _sh[11], _ln[11], ((V)(0.9))), ((V)("o"))), "to", ref _mc249[18], ((V)(700D)), Lit(ref _sh[10], _ln[10], ((V)(34D)), ((V)(0.4)), ((V)(1.4)), ((V)(1.2)), ((V)(2.2)), ((V)(2D)), ((V)((-10D)))), ((V)("io"))), "to", ref _mc249[19], ((V)(160D)), Lit(ref _sh[9], _ln[9], ((V)(0D)), ((V)(0.035))), ((V)("io"))), "to", ref _mc249[20], ((V)(220D)), Lit(ref _sh[8], _ln[8], ((V)(0D))), ((V)("io"))), "wait", ref _mc249[21], ((V)(800D))), "to", ref _mc249[22], ((V)(220D)), Lit(ref _sh[7], _ln[7], ((V)(0D))), ((V)("o"))), "to", ref _mc249[23], ((V)(560D)), Lit(ref _sh[6], _ln[6], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1.6)), ((V)(0D))), ((V)("io"))), "to", ref _mc249[24], ((V)(160D)), Lit(ref _sh[5], _ln[5], ((V)(0D)), ((V)(0.03)))), "rest", ref _mc249[25], ((V)(320D))), "done", ref _mc249[26]), ref _ic206[13]);
{
V nat_250 = default;
nat_250 = Fn((V _arrowThis258, int _argc251, V k_257, V _a254, V _a255, V _a256, V[] _rest252) => {
MC[] _mc280 = _mc;
V t_259 = default;
V turn_260 = default;
V e_261 = default;
t_259 = Call(TL_13, V.Undef);
turn_260 = Fn((V _arrowThis273, int _argc262, V T_268, V from_269, V to_270, V d1_271, V[] _rest263) => {
MC[] _mc279 = _mc;
double s_274 = 0;
double dir_275 = 0;
double bendTo_276 = 0;
double twTo_277 = 0;
double wg_278 = 0;
V d2_272 = default;
d2_272 = (_argc262 > 4 ? _rest263[0] : V.Undef);
s_274 = Sign((ToNum(to_270) - ToNum(from_269)));
dir_275 = Sign(ToNum(to_270));
bendTo_276 = ((dir_275 * 4D) * ToNum(k_257));
twTo_277 = ((ToNum(to_270) * 0.36) * ToNum(k_257));
wg_278 = ((-s_274) * 14D);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_259, "at", ref _mc279[27], T_268), "to", ref _mc279[28], ((V)(110D)), Lit(ref _sh[19], _ln[19], ((V)((dir_275 * 0.9)))), ((V)("o"))), "e", ref _mc279[29], ((V)("blink"))), "to", ref _mc279[30], d1_271, Lit(ref _sh[18], _ln[18], ((V)((ToNum(Add(from_269, to_270)) / 2D))), ((V)((-0.24))), ((V)((s_274 * 8D))), ((V)(((-s_274) * 8D)))), ((V)("i"))), "to", ref _mc279[31], d2_272, Lit(ref _sh[17], _ln[17], Add(to_270, ((V)((s_274 * 0.08)))), ((V)(0.05)), ((V)(((-s_274) * 3D))), ((V)((s_274 * 3D))), ((V)(((dir_275 * 3D) - bendTo_276)))), ((V)("o"))), "to", ref _mc279[32], ((V)(320D)), Lit(ref _sh[16], _ln[16], to_270, ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_259, "at", ref _mc279[33], Add(T_268, ((V)(200D)))), "to", ref _mc279[34], Add(d1_271, d2_272), Lit(ref _sh[21], _ln[21], ((V)((twTo_277 + ((s_274 * 0.06) * ToNum(k_257))))), ((V)((ToNum(to_270) * 0.07))), ((V)((bendTo_276 + ((s_274 * 1.2) * ToNum(k_257))))), ((V)(wg_278))), ((V)("io"))), "to", ref _mc279[35], ((V)(360D)), Lit(ref _sh[20], _ln[20], ((V)(twTo_277)), ((V)(bendTo_276)), ((V)((wg_278 * 0.4)))), ((V)("io")));
return Add(Add(Add(Add(T_268, ((V)(110D))), d1_271), d2_272), ((V)(320D)));
return default;
}, 5, "", true);
InvokeC(t_259, "to", ref _mc280[36], ((V)(1D)), Lit(ref _sh[22], _ln[22], ((V)(0D))));
e_261 = Call(turn_260, V.Undef, ((V)(250D)), ((V)(0D)), ((V)((-0.78))), ((V)(150D)), ((V)(190D)));
e_261 = Call(turn_260, V.Undef, Add(e_261, ((V)(1000D))), ((V)((-0.78))), ((V)(0.78)), ((V)(190D)), ((V)(230D)));
e_261 = Call(turn_260, V.Undef, Add(e_261, ((V)(1000D))), ((V)(0.78)), ((V)(0D)), ((V)(150D)), ((V)(190D)));
return InvokeC(InvokeC(InvokeC(t_259, "at", ref _mc280[37], Add(e_261, ((V)(260D)))), "rest", ref _mc280[38], ((V)(300D))), "done", ref _mc280[39], Lit(ref _sh[23], _ln[23], ((V)(0.4)), ((V)(0D))));
return default;
}, 1, "", true);
InvokeC(Arr(((V)("mittens")), ((V)("biscuit")), ((V)("prickle")), ((V)("nibbles")), ((V)("quill")), ((V)("poppy")), ((V)("duchess")), ((V)("mamapaws")), ((V)("waffles")), ((V)("truffle")), ((V)("ribbit"))), "forEach", ref _mc249[40], Fn((V _arrowThis288, int _argc281, V key_287, V _a284, V _a285, V _a286, V[] _rest282) => {
SetK(ST_18, ((V)(JsStrBuf.Begin().S("idle_look@").V(key_287).End())), Call(nat_250, V.Undef, ((V)(1D))));
return default;
}, 1, "", true));
}
SetC(ST_18, "idle_yawn", InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(Invoke(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc249[41], ((V)(300D)), Lit(ref _sh[31], _ln[31], ((V)(0.04)), ((V)((-0.1))), ((V)(0.3))), ((V)("io"))), "to", ref _mc249[42], ((V)(650D)), Lit(ref _sh[30], _ln[30], ((V)((-0.1))), ((V)(0.45)), ((V)(0.95)), ((V)(0.8)), ((V)(0.85)), ((V)(150D)), ((V)(150D)), ((V)((-4D))), ((V)((-4D))), ((V)((-8D))), ((V)((-8D))), ((V)(0.25)), ((V)(1D))), ((V)("io"))), "osc", ((V)(700D)), ((V)(2D)), Lit(ref _sh[28], _ln[28], ((V)(1.5))), Lit(ref _sh[29], _ln[29], ((V)((-1.5)))), ((V)("s"))), "to", ref _mc249[43], ((V)(550D)), Lit(ref _sh[27], _ln[27], ((V)(0.05)), ((V)((-0.05))), ((V)(0D)), ((V)(1D)), ((V)(0.35)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(4D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "osc", ((V)(520D)), ((V)(2D)), Lit(ref _sh[25], _ln[25], ((V)(0.16)), ((V)(0.3))), Lit(ref _sh[26], _ln[26], ((V)(0D)), ((V)(0.2))), ((V)("s"))), "to", ref _mc249[44], ((V)(300D)), Lit(ref _sh[24], _ln[24], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), "e", ref _mc249[45], ((V)("blink2"))), "wait", ref _mc249[46], ((V)(400D))), "rest", ref _mc249[47], ((V)(400D))), "done", ref _mc249[48]), ref _ic206[14]);
wave_19 = Fn((V _arrowThis296, int _argc289, V s_295, V _a292, V _a293, V _a294, V[] _rest290) => {
MC[] _mc302 = _mc;
IC[] _ic301 = _ic;
V k_297 = default;
V t_298 = default;
V a_299 = default;
V b_300 = default;
k_297 = Call(S_14, V.Undef, s_295);
t_298 = Call(TL_13, V.Undef);
InvokeC(InvokeC(t_298, "to", ref _mc302[49], ((V)(220D)), NewObj(3).PutK(GetC(k_297, "arm", ref _ic301[18]), ((V)((-10D)))).Put("sq", ((V)(0.04))).Put("lx", ((V)((ToNum(s_295) * 0.2)))).V, ((V)("io"))), "to", ref _mc302[50], ((V)(380D)), NewObj(10).PutK(GetC(k_297, "arm", ref _ic301[15]), ((V)(150D))).PutK(GetC(k_297, "hy", ref _ic301[16]), ((V)((-3D)))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.35))).Put("lean", ((V)(((-ToNum(s_295)) * 1.4)))).Put("htilt", ((V)((ToNum(s_295) * 5D)))).Put("sq", ((V)((-0.04)))).Put("turn", ((V)((ToNum(s_295) * 0.15)))).PutK(GetC(k_297, "ear", ref _ic301[17]), ((V)((-8D)))).V, ((V)("o")));
a_299 = GetC(t_298, "t", ref _ic301[19]);
Invoke(t_298, "osc", ((V)(1800D)), ((V)(4D)), NewObj(1).PutK(GetC(k_297, "arm", ref _ic301[20]), ((V)(118D))).V, NewObj(1).PutK(GetC(k_297, "arm", ref _ic301[21]), ((V)(165D))).V, ((V)("io")));
b_300 = GetC(t_298, "t", ref _ic301[22]);
InvokeC(Invoke(InvokeC(t_298, "at", ref _mc302[51], a_299), "osc", ((V)(1800D)), ((V)(3D)), Lit(ref _sh[32], _ln[32], ((V)(16D)), ((V)((-0.01)))), Lit(ref _sh[33], _ln[33], ((V)((-16D))), ((V)((-0.05)))), ((V)("s"))), "at", ref _mc302[52], b_300);
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_298, "wait", ref _mc302[53], ((V)(120D))), "to", ref _mc302[54], ((V)(460D)), NewObj(9).PutK(GetC(k_297, "arm", ref _ic301[23]), ((V)(0D))).PutK(GetC(k_297, "hy", ref _ic301[24]), ((V)(0D))).Put("lean", ((V)(0D))).Put("htilt", ((V)(0D))).Put("sq", ((V)(0.035))).Put("open", ((V)(0D))).Put("turn", ((V)(0D))).Put("wag", ((V)(0D))).PutK(GetC(k_297, "ear", ref _ic301[25]), ((V)(0D))).V, ((V)("io"))), "to", ref _mc302[55], ((V)(260D)), Lit(ref _sh[34], _ln[34], ((V)(0D)), ((V)(0.2)), ((V)(0.4)))), "rest", ref _mc302[56], ((V)(420D))), "done", ref _mc302[57]);
return default;
}, 1, "", true);
SetC(ST_18, "idle_waveL", Call(wave_19, V.Undef, ((V)((-1D)))), ref _ic206[26]);
SetC(ST_18, "idle_waveR", Call(wave_19, V.Undef, ((V)(1D))), ref _ic206[27]);
InvokeC(GetC(R_8, "FIDGETS", ref _ic206[28]), "push", ref _mc249[58], ((V)("idle_look")), ((V)("idle_yawn")), ((V)("idle_waveL")), ((V)("idle_waveR")));
SetC(ST_18, "dance", Call(Fn((V _arrowThis309, int _argc303, V _a305, V _a306, V _a307, V _a308, V[] _rest304) => {
MC[] _mc324 = _mc;
IC[] _ic347 = _ic;
V t_310 = default;
double h_311 = 0;
V bt_312 = default;
t_310 = Call(TL_13, V.Undef);
h_311 = 250D;
bt_312 = Fn((V _arrowThis321, int _argc313, V dn_319, V up_320, V _a317, V _a318, V[] _rest314) => {
MC[] _mc323 = _mc;
return InvokeC(InvokeC(t_310, "to", ref _mc323[59], ((V)(h_311)), Call(o_17, V.Undef, Lit(ref _sh[36], _ln[36], ((V)(0.1)), ((V)(0D))), dn_319), ((V)("io"))), "to", ref _mc323[60], ((V)(h_311)), Call(o_17, V.Undef, Lit(ref _sh[35], _ln[35], ((V)((-0.04))), ((V)(1.6))), (up_320 is var _t322 && Truthy(_t322) ? _t322 : NewObj(0).V)), ((V)("o")));
}, 2, "", true);
InvokeC(t_310, "e", ref _mc324[61], ((V)("emit")), ((V)("note")), ((V)("head")));
Call(bt_312, V.Undef, Lit(ref _sh[37], _ln[37], ((V)(4D)), ((V)(2D)), ((V)((-6D))), ((V)(34D)), ((V)(3D)), ((V)(0.2)), ((V)(0.7)), ((V)(0.9))), Lit(ref _sh[38], _ln[38], ((V)(2.5))));
Call(bt_312, V.Undef, Lit(ref _sh[39], _ln[39], ((V)(0D)), ((V)(1D))));
Call(bt_312, V.Undef, Lit(ref _sh[40], _ln[40], ((V)((-4D))), ((V)((-2D))), ((V)(34D)), ((V)((-6D))), ((V)((-3D))), ((V)((-0.2)))), Lit(ref _sh[41], _ln[41], ((V)(2.5))));
Call(bt_312, V.Undef, Lit(ref _sh[42], _ln[42], ((V)(0D)), ((V)((-1D)))));
InvokeC(t_310, "e", ref _mc324[62], ((V)("emit")), ((V)("note")), ((V)("head")));
InvokeC(Arr(((V)((-1D))), ((V)(1D)), ((V)((-1D))), ((V)(1D))), "forEach", ref _mc324[63], Fn((V _arrowThis332, int _argc325, V d_331, V _a328, V _a329, V _a330, V[] _rest326) => {
return Call(bt_312, V.Undef, Lit(ref _sh[43], _ln[43], ((V)(0D)), ((V)(0D)), ((V)((ToNum(d_331) * 2D))), ((V)(0D)), ((V)(0.1)), ((V)((LtN(d_331, 0D) ? 4.5 : 0D))), ((V)((GtN(d_331, 0D) ? 4.5 : 0D))), ((V)((LtN(d_331, 0D) ? 45D : (-12D)))), ((V)((GtN(d_331, 0D) ? 45D : (-12D))))), (LtN(d_331, 0D) ? Lit(ref _sh[44], _ln[44], ((V)(1D))) : Lit(ref _sh[45], _ln[45], ((V)(1D)))));
}, 1, "", true));
InvokeC(t_310, "e", ref _mc324[64], ((V)("emit")), ((V)("note")), ((V)("head")));
InvokeC(Arr(((V)(1D)), ((V)((-1D))), ((V)(1D)), ((V)((-1D)))), "forEach", ref _mc324[67], Fn((V _arrowThis340, int _argc333, V d_339, V _a336, V _a337, V _a338, V[] _rest334) => {
MC[] _mc344 = _mc;
IC[] _ic343 = _ic;
V k_341 = default;
V j_342 = default;
k_341 = Call(S_14, V.Undef, d_339);
j_342 = Call(S_14, V.Undef, ((V)((-ToNum(d_339)))));
InvokeC(InvokeC(t_310, "to", ref _mc344[65], ((V)(130D)), NewObj(14).Put("sq", ((V)(0.17))).Put("lift", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("pitch", ((V)(0D))).Put("tilt", ((V)((ToNum(d_339) * 7D)))).Put("lean", ((V)((ToNum(d_339) * 3D)))).Put("htilt", ((V)(((-ToNum(d_339)) * 4D)))).PutK(GetC(k_341, "arm", ref _ic343[29]), ((V)(150D))).PutK(GetC(k_341, "hy", ref _ic343[30]), ((V)((-4D)))).PutK(GetC(j_342, "arm", ref _ic343[31]), ((V)((-10D)))).PutK(GetC(j_342, "hy", ref _ic343[32]), ((V)(0D))).Put("wide", ((V)(0.3))).Put("hap", ((V)(0D))).V, ((V)("o"))), "to", ref _mc344[66], ((V)(370D)), Lit(ref _sh[46], _ln[46], ((V)(0.12)), ((V)((ToNum(d_339) * 6D)))), ((V)("io")));
return default;
}, 1, "", true));
InvokeC(InvokeC(t_310, "e", ref _mc324[68], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc324[69], ((V)(500D)), Lit(ref _sh[47], _ln[47], ((V)(0.22)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-14D))), ((V)((-14D))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(10D))), ((V)("io")));
{
V a_345 = default;
V b_346 = default;
a_345 = GetC(t_310, "t", ref _ic347[33]);
InvokeC(InvokeC(InvokeC(InvokeC(t_310, "to", ref _mc324[70], ((V)(260D)), Lit(ref _sh[51], _ln[51], ((V)((-0.18))), ((V)(120D)), ((V)(120D)), ((V)((-6D))), ((V)((-6D))), ((V)(1D)), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "to", ref _mc324[71], ((V)(480D)), Lit(ref _sh[50], _ln[50], ((V)((-0.05)))), ((V)("io"))), "to", ref _mc324[72], ((V)(120D)), Lit(ref _sh[49], _ln[49], ((V)(0.28))), ((V)("o"))), "to", ref _mc324[73], ((V)(140D)), Lit(ref _sh[48], _ln[48], ((V)((-0.06)))), ((V)("io")));
b_346 = GetC(t_310, "t", ref _ic347[34]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_310, "at", ref _mc324[74], a_345), "to", ref _mc324[75], ((V)(430D)), Lit(ref _sh[55], _ln[55], ((V)(15D))), ((V)("o"))), "to", ref _mc324[76], ((V)(430D)), Lit(ref _sh[54], _ln[54], ((V)(0D))), ((V)("i"))), "at", ref _mc324[77], Add(a_345, ((V)(60D)))), "to", ref _mc324[78], ((V)(760D)), Lit(ref _sh[53], _ln[53], ((V)(360D))), ((V)("io"))), "to", ref _mc324[79], ((V)(1D)), Lit(ref _sh[52], _ln[52], ((V)(0D))), ((V)("l"))), "at", ref _mc324[80], b_346), "e", ref _mc324[81], ((V)("emit")), ((V)("spark")), ((V)("body")), ((V)(6D)));
}
InvokeC(t_310, "to", ref _mc324[82], ((V)(500D)), Lit(ref _sh[56], _ln[56], ((V)(0.04)), ((V)(75D)), ((V)(75D)), ((V)(0.3)), ((V)(1D))), ((V)("o")));
InvokeC(t_310, "e", ref _mc324[83], ((V)("emit")), ((V)("note")), ((V)("head")));
InvokeC(Arr(((V)(1D)), ((V)((-1D))), ((V)(1D))), "forEach", ref _mc324[84], Fn((V _arrowThis355, int _argc348, V d_354, V _a351, V _a352, V _a353, V[] _rest349) => {
return Call(bt_312, V.Undef, Lit(ref _sh[57], _ln[57], ((V)(0.09)), ((V)((-0.25))), ((V)((GtN(d_354, 0D) ? 22D : 6D))), ((V)((GtN(d_354, 0D) ? 6D : 22D))), ((V)((ToNum(d_354) * 3D))), ((V)((ToNum(d_354) * 0.15))), ((V)((ToNum(d_354) * 1.5))), ((V)(0D)), ((V)(0.15))), Lit(ref _sh[58], _ln[58], ((V)((-0.02))), ((V)(1D))));
}, 1, "", true));
InvokeC(InvokeC(t_310, "to", ref _mc324[85], ((V)(h_311)), Lit(ref _sh[59], _ln[59], ((V)(0.09)), ((V)((-0.25))), ((V)(6D)), ((V)(22D)), ((V)((-3D))), ((V)((-0.15))), ((V)((-1.5)))), ((V)("io"))), "rest", ref _mc324[86], ((V)(h_311)), ((V)("io")));
return InvokeC(t_310, "loop", ref _mc324[87]);
return default;
}, 0, "", true), V.Undef), ref _ic206[35]);
HOLD_20 = Lit(ref _sh[62], _ln[62], Lit(ref _sh[60], _ln[60], Call(both_16, V.Undef, ((V)(7D)), ((V)((-6D)))), Call(both_16, V.Undef, ((V)(10D)), ((V)((-13D))))), Lit(ref _sh[61], _ln[61], Call(hand_15, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-8D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-15D))))));
chew_21 = Fn((V _arrowThis365, int _argc356, V t_362, V n_363, V big_364, V _a361, V[] _rest357) => {
return Invoke(t_362, "osc", ((V)((ToNum(n_363) * 260D))), n_363, Lit(ref _sh[63], _ln[63], ((V)(0.24)), ((V)((Truthy(big_364) ? 1D : 0.65))), ((V)(2.5)), ((V)(0.025)), ((V)(0.85))), Lit(ref _sh[64], _ln[64], ((V)(0.02)), ((V)((Truthy(big_364) ? 0.85 : 0.5))), ((V)((-2.5))), ((V)(0D)), ((V)(1D))), ((V)("s")));
}, 3, "", true);
gulp_22 = Fn((V _arrowThis373, int _argc366, V t_372, V _a369, V _a370, V _a371, V[] _rest367) => {
MC[] _mc374 = _mc;
return InvokeC(InvokeC(InvokeC(t_372, "to", ref _mc374[88], ((V)(150D)), Lit(ref _sh[66], _ln[66], ((V)(0D)), ((V)(0.06)), ((V)(0.18)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "e", ref _mc374[89], ((V)("gulp"))), "to", ref _mc374[90], ((V)(220D)), Lit(ref _sh[65], _ln[65], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "", true);
bite_23 = Fn((V _arrowThis384, int _argc375, V t_381, V H_382, V last_383, V _a380, V[] _rest376) => {
MC[] _mc386 = _mc;
IC[] _ic385 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(t_381, "to", ref _mc386[91], ((V)(300D)), Call(o_17, V.Undef, GetC(H_382, "mouth", ref _ic385[36]), Lit(ref _sh[68], _ln[68], ((V)(0.75)), ((V)((-0.1))), ((V)(0.4)), ((V)(0.4)), ((V)(0D)), ((V)(0.15)))), ((V)("io"))), "to", ref _mc386[92], ((V)(90D)), Lit(ref _sh[67], _ln[67], ((V)(0D)), ((V)(0.07)), ((V)(4D)), ((V)(4D))), ((V)("o"))), "e", ref _mc386[93], ((V)("bite"))), "e", ref _mc386[94], ((V)("emit")), ((V)("crumb")), ((V)("mouth")));
if (Truthy(last_383)) {
InvokeC(t_381, "e", ref _mc386[95], ((V)("done")));
}
return InvokeC(t_381, "to", ref _mc386[96], ((V)(280D)), Call(o_17, V.Undef, GetC(H_382, "chest", ref _ic385[37]), Lit(ref _sh[69], _ln[69], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.2)), ((V)(0.5)), ((V)(0D)))), ((V)("io")));
return default;
}, 3, "", true);
STYLE_24 = NewObj(9).Put("chomp", Fn((V _self387, int _argc388, V t_394, V H_395, V f_396, V _a393, V[] _rest389) => {
IC[] _ic399 = _ic;
if (_self387.IsNullish) _self387 = GlobalV;
{
double i_397 = 0;
i_397 = 0D;
while (true) {
if (!(Lt(((V)(i_397)), GetC(f_396, "n", ref _ic399[38])))) break;
Call(bite_23, V.Undef, t_394, H_395, ((i_397 == (ToNum(GetC(f_396, "n", ref _ic399[39])) - 1D)) ? V.True : V.False));
Call(chew_21, V.Undef, t_394, (GetC(f_396, "chew", ref _ic399[40]) is var _t400 && Truthy(_t400) ? _t400 : ((V)(3D))));
Call(gulp_22, V.Undef, t_394);
i_397++;
}
}
return default;
}, 3, "chomp", false)).Put("nibble", Fn((V _self401, int _argc402, V t_408, V H_409, V f_410, V _a407, V[] _rest403) => {
MC[] _mc412 = _mc;
IC[] _ic411 = _ic;
if (_self401.IsNullish) _self401 = GlobalV;
InvokeC(t_408, "to", ref _mc412[97], ((V)(320D)), Call(o_17, V.Undef, GetC(H_409, "mouth", ref _ic411[41]), Lit(ref _sh[70], _ln[70], ((V)((-0.05))), ((V)(0.5)))), ((V)("io")));
{
double i_413 = 0;
i_413 = 0D;
while (true) {
if (!(Lt(((V)(i_413)), GetC(f_410, "n", ref _ic411[42])))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_408, "to", ref _mc412[98], ((V)(85D)), Lit(ref _sh[72], _ln[72], ((V)(0.3)), ((V)(0.6)), ((V)(0.02))), ((V)("o"))), "to", ref _mc412[99], ((V)(85D)), Lit(ref _sh[71], _ln[71], ((V)(0D)), ((V)(0D)), ((V)(0.45))), ((V)("io"))), "e", ref _mc412[100], ((V)("bite"))), "e", ref _mc412[101], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(1D)));
i_413++;
}
}
InvokeC(InvokeC(t_408, "e", ref _mc412[102], ((V)("done"))), "to", ref _mc412[103], ((V)(260D)), Call(o_17, V.Undef, GetC(H_409, "chest", ref _ic411[43]), Lit(ref _sh[73], _ln[73], ((V)(0.55)), ((V)(1D)))), ((V)("io")));
Call(chew_21, V.Undef, t_408, ((V)(3D)));
Call(gulp_22, V.Undef, t_408);
return default;
}, 3, "nibble", false)).Put("typewriter", Fn((V _self415, int _argc416, V t_422, V H_423, V f_424, V _a421, V[] _rest417) => {
MC[] _mc429 = _mc;
IC[] _ic426 = _ic;
V m_425 = default;
if (_self415.IsNullish) _self415 = GlobalV;
m_425 = GetC(H_423, "mouth", ref _ic426[44]);
{
double row_427 = 0;
row_427 = 0D;
while (true) {
if (!((row_427 < 2D))) break;
InvokeC(t_422, "to", ref _mc429[104], ((V)(300D)), Call(o_17, V.Undef, m_425, Lit(ref _sh[74], _ln[74], Add(GetC(m_425, "hLx", ref _ic426[45]), ((V)(6D))), Add(GetC(m_425, "hRx", ref _ic426[46]), ((V)(6D))), ((V)((-0.05))), ((V)(0.4)), ((V)(0.15)))), ((V)("io")));
{
double i_430 = 0;
i_430 = 0D;
while (true) {
if (!(Lt(((V)(i_430)), GetC(f_424, "n", ref _ic426[47])))) break;
double p_432 = 0;
p_432 = (6D - (((i_430 + 1D) * 12D) / ToNum(GetC(f_424, "n", ref _ic426[48]))));
InvokeC(InvokeC(InvokeC(InvokeC(t_422, "to", ref _mc429[105], ((V)(110D)), Lit(ref _sh[76], _ln[76], ((V)(0.35)), Add(GetC(m_425, "hLx", ref _ic426[49]), ((V)(p_432))), Add(GetC(m_425, "hRx", ref _ic426[50]), ((V)(p_432))), ((V)(((-p_432) / 32D)))), ((V)("io"))), "to", ref _mc429[106], ((V)(90D)), Lit(ref _sh[75], _ln[75], ((V)(0D)), ((V)(0.03))), ((V)("o"))), "e", ref _mc429[107], ((V)("bite"))), "e", ref _mc429[108], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(1D)));
i_430++;
}
}
InvokeC(InvokeC(InvokeC(t_422, "to", ref _mc429[109], ((V)(170D)), Lit(ref _sh[78], _ln[78], Add(GetC(m_425, "hLx", ref _ic426[51]), ((V)(6D))), Add(GetC(m_425, "hRx", ref _ic426[52]), ((V)(6D))), ((V)(0.2)), ((V)(0D)), ((V)(0.4))), ((V)("o"))), "e", ref _mc429[110], ((V)("ding"))), "to", ref _mc429[111], ((V)(120D)), Lit(ref _sh[77], _ln[77], ((V)(0D))));
row_427++;
}
}
InvokeC(InvokeC(t_422, "e", ref _mc429[112], ((V)("done"))), "to", ref _mc429[113], ((V)(300D)), Call(o_17, V.Undef, GetC(H_423, "chest", ref _ic426[53]), Lit(ref _sh[79], _ln[79], ((V)(0D)), ((V)(0.7)))), ((V)("io")));
Call(chew_21, V.Undef, t_422, ((V)(3D)));
if (Truthy(GetC(f_424, "seed", ref _ic426[54]))) {
InvokeC(InvokeC(InvokeC(t_422, "to", ref _mc429[114], ((V)(160D)), Lit(ref _sh[81], _ln[81], ((V)(0.3)), ((V)(0.45)), ((V)(0.2)), ((V)(0.4))), ((V)("o"))), "e", ref _mc429[115], ((V)("emit")), ((V)("seed")), ((V)("mouth"))), "to", ref _mc429[116], ((V)(220D)), Lit(ref _sh[80], _ln[80], ((V)(0D)), ((V)(1D)), ((V)(0D))));
}
Call(gulp_22, V.Undef, t_422);
return default;
}, 3, "typewriter", false)).Put("lick", Fn((V _self433, int _argc434, V t_440, V H_441, V f_442, V _a439, V[] _rest435) => {
MC[] _mc447 = _mc;
IC[] _ic444 = _ic;
V L_443 = default;
if (_self433.IsNullish) _self433 = GlobalV;
L_443 = Call(o_17, V.Undef, GetC(H_441, "mouth", ref _ic444[55]));
{
foreach (V _k445 in ForInKeys(L_443)) {
V q_446 = default;
q_446 = _k445;
if (Truthy(InvokeC(NewRegExp(RX0, "y$", ""), "test", ref _mc447[117], q_446))) {
OpSetK(L_443, q_446, 0, ((V)(3D)));
}
}
}
InvokeC(t_440, "to", ref _mc447[118], ((V)(320D)), Call(o_17, V.Undef, L_443, Lit(ref _sh[82], _ln[82], ((V)(0.5)))), ((V)("io")));
{
double i_448 = 0;
i_448 = 0D;
while (true) {
if (!(Lt(((V)(i_448)), GetC(f_442, "n", ref _ic444[56])))) break;
InvokeC(InvokeC(InvokeC(t_440, "to", ref _mc447[119], ((V)(170D)), Lit(ref _sh[84], _ln[84], ((V)(1D)), ((V)(0.25)), ((V)((-0.04))), ((V)(0.12)), ((V)(0.5)), ((V)((Truthy(GetC(f_442, "swirl", ref _ic444[57])) ? (NumTruthy((i_448 % 2D)) ? 0.25 : (-0.25)) : 0D)))), ((V)("io"))), "e", ref _mc447[120], ((V)("lick"))), "to", ref _mc447[121], ((V)(230D)), Lit(ref _sh[83], _ln[83], ((V)(0.15)), ((V)((-0.05))), ((V)(0.01)), ((V)(0D))), ((V)("io")));
i_448++;
}
}
InvokeC(t_440, "to", ref _mc447[122], ((V)(200D)), Lit(ref _sh[85], _ln[85], ((V)(0D)), ((V)(0D)), ((V)(0.8)), ((V)(0.8))), ((V)("io")));
if (Truthy(GetC(f_442, "then", ref _ic444[58]))) {
Call(bite_23, V.Undef, t_440, H_441, (true ? V.True : V.False));
Call(chew_21, V.Undef, t_440, ((V)(3D)));
Call(gulp_22, V.Undef, t_440);
} else {
InvokeC(InvokeC(t_440, "e", ref _mc447[123], ((V)("done"))), "to", ref _mc447[124], ((V)(300D)), Call(o_17, V.Undef, GetC(H_441, "chest", ref _ic444[59])), ((V)("io")));
}
return default;
}, 3, "lick", false)).Put("whole", Fn((V _self450, int _argc451, V t_457, V H_458, V _a455, V _a456, V[] _rest452) => {
MC[] _mc460 = _mc;
IC[] _ic459 = _ic;
if (_self450.IsNullish) _self450 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_457, "to", ref _mc460[125], ((V)(320D)), Call(o_17, V.Undef, GetC(H_458, "mouth", ref _ic459[61]), Lit(ref _sh[88], _ln[88], ((V)(1D)), ((V)(1.1)), ((V)(0.1)), ((V)(0.3)))), ((V)("io"))), "to", ref _mc460[126], ((V)(110D)), Lit(ref _sh[87], _ln[87], ((V)(0D)), ((V)(1D)), ((V)(1.1)), ((V)(0.08))), ((V)("o"))), "e", ref _mc460[127], ((V)("bite"))), "e", ref _mc460[128], ((V)("done"))), "to", ref _mc460[129], ((V)(300D)), Call(o_17, V.Undef, GetC(H_458, "chest", ref _ic459[60]), Lit(ref _sh[86], _ln[86], ((V)(0D)), ((V)(0D)), ((V)(1D)))), ((V)("io")));
Call(chew_21, V.Undef, t_457, ((V)(5D)), (true ? V.True : V.False));
Call(gulp_22, V.Undef, t_457);
return default;
}, 2, "whole", false)).Put("slurp", Fn((V _self461, int _argc462, V t_468, V H_469, V f_470, V _a467, V[] _rest463) => {
MC[] _mc474 = _mc;
IC[] _ic475 = _ic;
if (_self461.IsNullish) _self461 = GlobalV;
{
double i_471 = 0;
i_471 = 0D;
while (true) {
if (!((i_471 < 3D))) break;
V a_473 = default;
InvokeC(t_468, "to", ref _mc474[130], ((V)(220D)), Lit(ref _sh[89], _ln[89], ((V)((-0.25))), ((V)(0.6)), ((V)(0.5)), ((V)(0.25))), ((V)("io")));
a_473 = GetC(t_468, "t", ref _ic475[62]);
Invoke(t_468, "osc", ((V)(700D)), ((V)(5D)), Lit(ref _sh[90], _ln[90], ((V)(0.04)), ((V)(0.2)), ((V)(0.42))), Lit(ref _sh[91], _ln[91], ((V)((-0.01))), ((V)(0.28)), ((V)(0.5))), ((V)("s")));
PushC(GetC(f_470, "wins", ref _ic475[64]), ref _mc474[131], Arr(a_473, GetC(t_468, "t", ref _ic475[63])));
InvokeC(t_468, "to", ref _mc474[132], ((V)(120D)), Lit(ref _sh[92], _ln[92], ((V)(0D)), ((V)(1D)), ((V)(0.6)), ((V)(0.05))), ((V)("o")));
Call(chew_21, V.Undef, t_468, ((V)(2D)));
Call(gulp_22, V.Undef, t_468);
i_471++;
}
}
InvokeC(t_468, "e", ref _mc474[133], ((V)("done")));
return default;
}, 3, "slurp", false)).Put("sip", Fn((V _self476, int _argc477, V t_483, V H_484, V f_485, V _a482, V[] _rest478) => {
MC[] _mc488 = _mc;
IC[] _ic486 = _ic;
if (_self476.IsNullish) _self476 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(Invoke(InvokeC(InvokeC(t_483, "to", ref _mc488[134], ((V)(320D)), Call(o_17, V.Undef, (GetC(f_485, "mp", ref _ic486[66]) is var _t487 && Truthy(_t487) ? _t487 : GetC(H_484, "mouth", ref _ic486[67])), Lit(ref _sh[98], _ln[98], ((V)((-0.05))))), ((V)("io"))), "to", ref _mc488[135], ((V)(160D)), Lit(ref _sh[97], _ln[97], ((V)(0.42)), ((V)(0.1)), ((V)((-0.4)))), ((V)("o"))), "em", ((V)(1800D)), ((V)(450D)), ((V)("bubble")), ((V)("mouth")), ((V)(1D))), "osc", ((V)(1800D)), ((V)(6D)), Lit(ref _sh[95], _ln[95], ((V)((-0.5))), ((V)(0.03))), Lit(ref _sh[96], _ln[96], ((V)((-0.3))), ((V)(0D))), ((V)("s"))), "to", ref _mc488[136], ((V)(140D)), Lit(ref _sh[94], _ln[94], ((V)((-0.6))), ((V)(0.06)), ((V)(0.4))), ((V)("o"))), "e", ref _mc488[137], ((V)("crumple"))), "to", ref _mc488[138], ((V)(260D)), Call(o_17, V.Undef, GetC(H_484, "chest", ref _ic486[65]), Lit(ref _sh[93], _ln[93], ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "wait", ref _mc488[139], ((V)(300D))), "e", ref _mc488[140], ((V)("done")));
return default;
}, 3, "sip", false)).Put("big", Fn((V _self489, int _argc490, V t_496, V H_497, V _a494, V _a495, V[] _rest491) => {
MC[] _mc499 = _mc;
IC[] _ic498 = _ic;
if (_self489.IsNullish) _self489 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_496, "to", ref _mc499[141], ((V)(380D)), Call(o_17, V.Undef, GetC(H_497, "mouth", ref _ic498[69]), Lit(ref _sh[101], _ln[101], ((V)(1D)), ((V)(1.45)), ((V)(0.15)), ((V)((-6D))), ((V)(0.5)), ((V)((-0.05))))), ((V)("io"))), "wait", ref _mc499[142], ((V)(150D))), "to", ref _mc499[143], ((V)(110D)), Lit(ref _sh[100], _ln[100], ((V)(0D)), ((V)(1D)), ((V)(0.1)), ((V)(1.2)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "e", ref _mc499[144], ((V)("bite"))), "e", ref _mc499[145], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(5D))), "to", ref _mc499[146], ((V)(300D)), Call(o_17, V.Undef, GetC(H_497, "chest", ref _ic498[68]), Lit(ref _sh[99], _ln[99], ((V)(0D)))), ((V)("io")));
Call(chew_21, V.Undef, t_496, ((V)(6D)), (true ? V.True : V.False));
Call(gulp_22, V.Undef, t_496);
Call(bite_23, V.Undef, t_496, H_497, (true ? V.True : V.False));
Call(chew_21, V.Undef, t_496, ((V)(3D)));
Call(gulp_22, V.Undef, t_496);
return default;
}, 2, "big", false)).Put("gobble", Fn((V _self500, int _argc501, V t_507, V H_508, V f_509, V _a506, V[] _rest502) => {
MC[] _mc513 = _mc;
IC[] _ic512 = _ic;
if (_self500.IsNullish) _self500 = GlobalV;
{
double i_510 = 0;
i_510 = 0D;
while (true) {
if (!(Lt(((V)(i_510)), GetC(f_509, "n", ref _ic512[70])))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_507, "to", ref _mc513[147], ((V)(160D)), Call(o_17, V.Undef, GetC(H_508, "mouth", ref _ic512[71]), Lit(ref _sh[103], _ln[103], ((V)(0.85)), ((V)((-0.1))))), ((V)("io"))), "to", ref _mc513[148], ((V)(70D)), Lit(ref _sh[102], _ln[102], ((V)(0D)), ((V)(0.06)), ((V)(0.7))), ((V)("o"))), "e", ref _mc513[149], ((V)("bite"))), "e", ref _mc513[150], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(2D)));
if ((i_510 == (ToNum(GetC(f_509, "n", ref _ic512[72])) - 1D))) {
InvokeC(t_507, "e", ref _mc513[151], ((V)("done")));
}
InvokeC(t_507, "to", ref _mc513[152], ((V)(160D)), Call(o_17, V.Undef, GetC(H_508, "chest", ref _ic512[73]), Lit(ref _sh[104], _ln[104], ((V)(0D)))), ((V)("io")));
Call(chew_21, V.Undef, t_507, ((V)(1D)));
i_510++;
}
}
Call(gulp_22, V.Undef, t_507);
return default;
}, 3, "gobble", false)).V;
REACT_25 = NewObj(5).Put("yum", Fn((V _self514, int _argc515, V t_521, V _a518, V _a519, V _a520, V[] _rest516) => {
MC[] _mc524 = _mc;
IC[] _ic525 = _ic;
V a_522 = default;
V b_523 = default;
if (_self514.IsNullish) _self514 = GlobalV;
InvokeC(t_521, "to", ref _mc524[153], ((V)(320D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(10D)), ((V)(1D))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[105], _ln[105], ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(0.03)), ((V)(0.1)))), ((V)("io")));
a_522 = GetC(t_521, "t", ref _ic525[74]);
Invoke(t_521, "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[106], _ln[106], ((V)(13D)), ((V)(3D)), ((V)(4D)), ((V)(1D))), Lit(ref _sh[107], _ln[107], ((V)(8D)), ((V)((-1D))), ((V)((-4D))), ((V)((-1D)))), ((V)("s")));
b_523 = GetC(t_521, "t", ref _ic525[75]);
InvokeC(Invoke(InvokeC(t_521, "at", ref _mc524[154], a_522), "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[108], _ln[108], ((V)(16D))), Lit(ref _sh[109], _ln[109], ((V)((-16D)))), ((V)("s"))), "at", ref _mc524[155], b_523);
InvokeC(InvokeC(InvokeC(InvokeC(t_521, "to", ref _mc524[156], ((V)(200D)), Lit(ref _sh[113], _ln[113], ((V)(0.12)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc524[157], ((V)(220D)), Lit(ref _sh[112], _ln[112], ((V)((-0.1))), ((V)(7D)), ((V)(40D)), ((V)(40D))), ((V)("o"))), "to", ref _mc524[158], ((V)(240D)), Lit(ref _sh[111], _ln[111], ((V)(0D)), ((V)(0.18))), ((V)("i"))), "to", ref _mc524[159], ((V)(220D)), Lit(ref _sh[110], _ln[110], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", false)).Put("love", Fn((V _self526, int _argc527, V t_533, V _a530, V _a531, V _a532, V[] _rest528) => {
MC[] _mc534 = _mc;
if (_self526.IsNullish) _self526 = GlobalV;
InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_533, "to", ref _mc534[160], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(2D)), ((V)((-18D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-18D)))), Lit(ref _sh[117], _ln[117], ((V)(1D)), ((V)(0.8)), ((V)(1D)), ((V)(0.03)))), ((V)("io"))), "e", ref _mc534[161], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))), "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[115], _ln[115], ((V)(6D)), ((V)(1.4)), ((V)(1D))), Lit(ref _sh[116], _ln[116], ((V)((-6D))), ((V)((-1.4))), ((V)((-1D)))), ((V)("s"))), "e", ref _mc534[162], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))), "to", ref _mc534[163], ((V)(300D)), Lit(ref _sh[114], _ln[114], ((V)(0D)), ((V)(0D)), ((V)(0D))));
return default;
}, 1, "love", false)).Put("spicy", Fn((V _self535, int _argc536, V t_542, V _a539, V _a540, V _a541, V[] _rest537) => {
MC[] _mc545 = _mc;
IC[] _ic546 = _ic;
V a_543 = default;
V b_544 = default;
if (_self535.IsNullish) _self535 = GlobalV;
Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_542, "to", ref _mc545[164], ((V)(150D)), Lit(ref _sh[120], _ln[120], ((V)(1D)), ((V)(0.2)), ((V)((-0.05)))), ((V)("o"))), "wait", ref _mc545[165], ((V)(350D))), "to", ref _mc545[166], ((V)(500D)), Lit(ref _sh[119], _ln[119], ((V)(1D)), ((V)(0.6)), ((V)((-10D))), ((V)((-10D)))), ((V)("io"))), "e", ref _mc545[167], ((V)("emit")), ((V)("steam")), ((V)("earL")), ((V)(3D))), "e", ref _mc545[168], ((V)("emit")), ((V)("steam")), ((V)("earR")), ((V)(3D))), "to", ref _mc545[169], ((V)(200D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(12D)), ((V)((-14D)))), Lit(ref _sh[118], _ln[118], ((V)(1D)), ((V)(0.5)), ((V)(0.8)))), ((V)("io"))), "em", ((V)(1500D)), ((V)(200D)), ((V)("steam")), ((V)("head")), ((V)(1D)));
a_543 = GetC(t_542, "t", ref _ic546[76]);
Invoke(t_542, "osc", ((V)(1500D)), ((V)(6D)), Lit(ref _sh[121], _ln[121], ((V)((-16D))), ((V)(1D))), Lit(ref _sh[122], _ln[122], ((V)((-8D))), ((V)(0.7))), ((V)("io")));
b_544 = GetC(t_542, "t", ref _ic546[77]);
InvokeC(Invoke(InvokeC(t_542, "at", ref _mc545[170], a_543), "osc", ((V)(1500D)), ((V)(3D)), Lit(ref _sh[123], _ln[123], ((V)(4D)), ((V)((-0.06)))), Lit(ref _sh[124], _ln[124], ((V)(0D)), ((V)(0.08))), ((V)("io"))), "at", ref _mc545[171], b_544);
InvokeC(InvokeC(InvokeC(t_542, "to", ref _mc545[172], ((V)(400D)), Lit(ref _sh[126], _ln[126], ((V)(0.4)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc545[173], ((V)(300D)), Lit(ref _sh[125], _ln[125], ((V)(0D)), ((V)(0.3)))), "wait", ref _mc545[174], ((V)(200D)));
return default;
}, 1, "spicy", false)).Put("sour", Fn((V _self547, int _argc548, V t_554, V _a551, V _a552, V _a553, V[] _rest549) => {
MC[] _mc557 = _mc;
IC[] _ic558 = _ic;
V a_555 = default;
V b_556 = default;
if (_self547.IsNullish) _self547 = GlobalV;
InvokeC(t_554, "to", ref _mc557[175], ((V)(130D)), Lit(ref _sh[127], _ln[127], ((V)(1D)), ((V)(0.4)), ((V)(0.15)), ((V)(0.12)), ((V)(14D)), ((V)(14D)), ((V)((-0.2)))), ((V)("o")));
a_555 = GetC(t_554, "t", ref _ic558[78]);
InvokeC(t_554, "wait", ref _mc557[176], ((V)(1000D)));
b_556 = GetC(t_554, "t", ref _ic558[79]);
InvokeC(Invoke(InvokeC(t_554, "at", ref _mc557[177], a_555), "osc", ((V)(1000D)), ((V)(10D)), Lit(ref _sh[128], _ln[128], ((V)(0.8))), Lit(ref _sh[129], _ln[129], ((V)((-0.8)))), ((V)("l"))), "at", ref _mc557[178], b_556);
InvokeC(InvokeC(Invoke(t_554, "osc", ((V)(700D)), ((V)(3D)), Lit(ref _sh[131], _ln[131], ((V)(0.35))), Lit(ref _sh[132], _ln[132], ((V)((-0.35)))), ((V)("io"))), "to", ref _mc557[179], ((V)(300D)), Lit(ref _sh[130], _ln[130], ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.6)), ((V)(0.5))), ((V)("io"))), "wait", ref _mc557[180], ((V)(200D)));
return default;
}, 1, "sour", false)).Put("freeze", Fn((V _self559, int _argc560, V t_566, V _a563, V _a564, V _a565, V[] _rest561) => {
MC[] _mc569 = _mc;
IC[] _ic570 = _ic;
V a_567 = default;
V b_568 = default;
if (_self559.IsNullish) _self559 = GlobalV;
InvokeC(InvokeC(t_566, "to", ref _mc569[181], ((V)(150D)), Lit(ref _sh[134], _ln[134], ((V)(1D)), ((V)(0.08)), ((V)(0.5))), ((V)("o"))), "to", ref _mc569[182], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)((-1D))), ((V)((-22D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)((-1D))), ((V)((-22D)))), Lit(ref _sh[133], _ln[133], ((V)(30D)), ((V)(30D)), ((V)(16D)), ((V)(16D)))), ((V)("io")));
a_567 = GetC(t_566, "t", ref _ic570[80]);
InvokeC(t_566, "wait", ref _mc569[183], ((V)(1100D)));
b_568 = GetC(t_566, "t", ref _ic570[81]);
InvokeC(Invoke(InvokeC(t_566, "at", ref _mc569[184], a_567), "osc", ((V)(1100D)), ((V)(11D)), Lit(ref _sh[135], _ln[135], ((V)(0.7))), Lit(ref _sh[136], _ln[136], ((V)((-0.7)))), ((V)("l"))), "at", ref _mc569[185], b_568);
InvokeC(InvokeC(t_566, "to", ref _mc569[186], ((V)(400D)), Lit(ref _sh[137], _ln[137], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc569[187], ((V)(300D)));
return default;
}, 1, "freeze", false)).V;
foodProp_26 = Fn((V _arrowThis579, int _argc571, V f_577, V key_578, V _a575, V _a576, V[] _rest572) => {
return Fn((V _arrowThis588, int _argc580, V I_586, V t_587, V _a584, V _a585, V[] _rest581) => {
IC[] _ic597 = _ic;
V c_589 = default;
V W_590 = default;
V x_591 = default;
V y_592 = default;
double nb_593 = 0;
V id_594 = default;
JsStrBuf m_595 = null;
V body_596 = default;
c_589 = GetC(I_586, "ctr", ref _ic597[82]);
W_590 = GetC(I_586, "W", ref _ic597[83]);
if (Truthy((GetC(c_589, "done", ref _ic597[84]) is var _t598 && Truthy(_t598) ? _t598 : (!(Truthy(GetC(W_590, "pawR", ref _ic597[85]))) ? V.True : V.False)))) {
return ((V)(""));
}
x_591 = V.Undef;
y_592 = V.Undef;
if (SEqS(GetC(f_577, "hold", ref _ic597[86]), "two")) {
x_591 = ((V)((ToNum(Add(GetI(GetC(W_590, "pawL", ref _ic597[87]), 0), GetI(GetC(W_590, "pawR", ref _ic597[88]), 0))) / 2D)));
y_592 = ((V)(((ToNum(Add(GetI(GetC(W_590, "pawL", ref _ic597[89]), 1), GetI(GetC(W_590, "pawR", ref _ic597[90]), 1))) / 2D) - (5.5 * ToNum((!GetC(I_586, "foodK", ref _ic597[92]).IsNullish ? GetC(I_586, "foodK", ref _ic597[91]) : ((V)(1D))))))));
} else {
if (Truthy((GetC(f_577, "grip", ref _ic597[93]) is var _t599 && !Truthy(_t599) ? _t599 : GetC(I_586, "gripStick", ref _ic597[94])))) {
V s_600 = default;
double a_601 = 0;
V gx_602 = default;
V gy_603 = default;
s_600 = (GetC(f_577, "sc", ref _ic597[95]) is var _t604 && Truthy(_t604) ? _t604 : ((V)(1.15)));
a_601 = ((ToNum((GetI(GetC(f_577, "grip", ref _ic597[96]), 2) is var _t605 && Truthy(_t605) ? _t605 : ((V)(0D)))) * System.Math.PI) / 180D);
gx_602 = GetI(GetC(f_577, "grip", ref _ic597[97]), 0);
gy_603 = GetI(GetC(f_577, "grip", ref _ic597[98]), 1);
x_591 = ((V)((ToNum(GetI(GetC(W_590, "pawR", ref _ic597[99]), 0)) - (((ToNum(gx_602) * FdLibm.Cos(a_601)) - (ToNum(gy_603) * FdLibm.Sin(a_601))) * ToNum(s_600)))));
y_592 = ((V)((ToNum(GetI(GetC(W_590, "pawR", ref _ic597[100]), 1)) - (((ToNum(gx_602) * FdLibm.Sin(a_601)) + (ToNum(gy_603) * FdLibm.Cos(a_601))) * ToNum(s_600)))));
} else {
x_591 = ((V)((ToNum(GetI(GetC(W_590, "pawR", ref _ic597[101]), 0)) - 2.5)));
y_592 = ((V)((ToNum(GetI(GetC(W_590, "pawR", ref _ic597[102]), 1)) - (6D * ToNum((!GetC(I_586, "foodK1", ref _ic597[106]).IsNullish ? GetC(I_586, "foodK1", ref _ic597[103]) : (!GetC(I_586, "foodK", ref _ic597[105]).IsNullish ? GetC(I_586, "foodK", ref _ic597[104]) : ((V)(1D)))))))));
}
}
if (Truthy(((GetC(I_586, "foodMid", ref _ic597[107]) is var _t606 && !Truthy(_t606) ? _t606 : GetC(W_590, "pawL", ref _ic597[108])) is var _t608 && !Truthy(_t608) ? _t608 : (!(Truthy((GetC(f_577, "grip", ref _ic597[109]) is var _t607 && !Truthy(_t607) ? _t607 : GetC(I_586, "gripStick", ref _ic597[110])))) ? V.True : V.False)))) {
x_591 = ((V)((ToNum(Add(GetI(GetC(W_590, "pawL", ref _ic597[111]), 0), GetI(GetC(W_590, "pawR", ref _ic597[112]), 0))) / 2D)));
y_592 = ((V)((ToNum(Add(GetI(GetC(W_590, "pawL", ref _ic597[113]), 1), GetI(GetC(W_590, "pawR", ref _ic597[114]), 1))) / 2D)));
}
if (Truthy((GetC(I_586, "foodDY", ref _ic597[115]) is var _t609 && !Truthy(_t609) ? _t609 : GetK(GetC(I_586, "foodDY", ref _ic597[116]), key_578)))) {
y_592 = Add(y_592, GetK(GetC(I_586, "foodDY", ref _ic597[117]), key_578));
}
nb_593 = Min(ToNum((GetC(c_589, "bite", ref _ic597[118]) is var _t610 && Truthy(_t610) ? _t610 : ((V)(0D)))), ToNum((Truthy(GetC(f_577, "bm", ref _ic597[120])) ? GetLen(GetC(f_577, "bm", ref _ic597[119])) : ((V)(0D)))));
id_594 = ((V)(JsStrBuf.Begin().S("bm").V(GetC(I_586, "u", ref _ic597[121])).V(key_578).End()));
m_595 = JsStrBuf.Local("");
if (NumTruthy(nb_593)) {
m_595.Set(JsStrBuf.Begin().S("<mask id=\"").V(id_594).S("\" maskUnits=\"userSpaceOnUse\" x=\"-30\" y=\"-30\" width=\"60\" height=\"60\"><rect x=\"-30\" y=\"-30\" width=\"60\" height=\"60\" fill=\"#fff\"/>").End());
{
double i_611 = 0;
i_611 = 0D;
while (true) {
if (!((i_611 < nb_593))) break;
V b_613 = default;
b_613 = GetIdx(GetC(f_577, "bm", ref _ic597[122]), i_611);
m_595.S("<circle cx=\"").V(GetI(b_613, 0)).S("\" cy=\"").V(GetI(b_613, 1)).S("\" r=\"").V(GetI(b_613, 2)).S("\" fill=\"#000\"/>");
i_611++;
}
}
m_595.S("</mask>");
}
body_596 = (string.Equals(Typeof(GetC(f_577, "svg", ref _ic597[124])), "function") ? Invoke(f_577, "svg", I_586, t_587, c_589, x_591, y_592, f_577) : GetC(f_577, "svg", ref _ic597[123]));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(r2_10, V.Undef, x_591)).S(" ").V(Call(r2_10, V.Undef, y_592)).S(") rotate(").V((Truthy((GetC(f_577, "grip", ref _ic597[127]) is var _t616 && !Truthy(_t616) ? _t616 : GetC(I_586, "gripStick", ref _ic597[128]))) ? (GetI(GetC(f_577, "grip", ref _ic597[125]), 2) is var _t614 && Truthy(_t614) ? _t614 : ((V)(0D))) : (GetC(f_577, "rot", ref _ic597[126]) is var _t615 && Truthy(_t615) ? _t615 : ((V)(0D))))).S(") scale(").V(Call(r2_10, V.Undef, ((V)((ToNum(Call(SM_11, V.Undef, ((V)((ToNum(t_587) / 220D))))) * ToNum((GetC(f_577, "sc", ref _ic597[129]) is var _t617 && Truthy(_t617) ? _t617 : ((V)(1.15))))))))).S(")\">").S(m_595.Str).S("<g").S((NumTruthy(nb_593) ? JsStrBuf.Begin().S(" mask=\"url(#").V(id_594).S(")\"").End() : "")).S(">").V(body_596).S("</g></g>").End()));
return default;
}, 2, "", true);
}, 2, "", true);
top_27 = Fn((V _arrowThis628, int _argc618, V n_624, V y_625, V w_626, V r_627, V[] _rest619) => {
return Array_from(Lit(ref _sh[138], _ln[138], n_624), FnTup((V _arrowThis637, int _argc629, V __635, V i_636, V _a633, V _a634, V[] _rest630) => {
return new Tup(Call(r2_10, V.Undef, ((V)(((ToNum(w_626) / 2D) - ((ToNum(i_636) * ToNum(w_626)) / ToNum((((V)((ToNum(n_624) - 1D))) is var _t638 && Truthy(_t638) ? _t638 : ((V)(1D))))))))), y_625, r_627);
}, 2, "", true));
}, 4, "", true);
FOODS_28 = Lit(ref _sh[166], _ln[166], Lit(ref _sh[139], _ln[139], ((V)("Apple")), ((V)("Two paws, three crunchy bites.")), ((V)("two")), ((V)("chomp")), ((V)(3D)), ((V)("yum")), Arr(Arr(((V)(1.5)), ((V)((-5D))), ((V)(2.4))), Arr(((V)((-2.4))), ((V)((-4.4))), ((V)(2.4))), Arr(((V)(3.6)), ((V)((-1.2))), ((V)(2.6)))), ((V)("<circle cx=\"0\" cy=\"0.5\" r=\"5.2\" fill=\"#ff5a5f\"/><path d=\"M-2.2 -3.6 Q0 -2.2 2.2 -3.6\" fill=\"none\" stroke=\"#d93a45\" stroke-width=\"0.8\"/><path d=\"M0 -4 L0.6 -6.4\" stroke=\"#7a4a2a\" stroke-width=\"0.9\" stroke-linecap=\"round\"/><path d=\"M0.6 -5.6 Q3 -7.4 4 -5 Q2 -4.4 0.6 -5.6Z\" fill=\"#6fcf5a\"/><ellipse cx=\"-2\" cy=\"-1.4\" rx=\"1.4\" ry=\"0.9\" fill=\"#ffffff\" opacity=\"0.5\"/>"))), Lit(ref _sh[140], _ln[140], ((V)("Banana")), ((V)("One paw, bites from the tip.")), ((V)("R")), ((V)("chomp")), ((V)(3D)), ((V)("yum")), ((V)((-10D))), Arr(Arr(((V)((-1.6))), ((V)((-6.4))), ((V)(2D))), Arr(((V)((-3D))), ((V)((-3.8))), ((V)(2.2))), Arr(((V)((-4D))), ((V)((-0.8))), ((V)(2.4)))), ((V)("<path d=\"M-5 3 Q-6 -3 -2 -6 Q-1 -6.5 -0.6 -5.6 Q-3.6 -2 -2 3 Q0 6 5 5.6 Q5.6 6.4 4.6 7 Q-2 8 -5 3Z\" fill=\"#ffd84a\" stroke=\"#e0b52a\" stroke-width=\"0.5\"/><path d=\"M-2 -6 L-1.2 -7.4\" stroke=\"#7a5a2a\" stroke-width=\"1\" stroke-linecap=\"round\"/>"))), Lit(ref _sh[141], _ln[141], ((V)("Carrot")), ((V)("Fast rabbit nibbles down the carrot.")), ((V)("two")), ((V)("nibble")), ((V)(8D)), ((V)("yum")), Arr(Arr(((V)(0D)), ((V)((-7D))), ((V)(1.6))), Arr(((V)(0D)), ((V)((-5.4))), ((V)(1.8))), Arr(((V)(0D)), ((V)((-3.6))), ((V)(2D))), Arr(((V)(0D)), ((V)((-1.8))), ((V)(2.1))), Arr(((V)(0D)), ((V)(0D)), ((V)(2.3))), Arr(((V)(0D)), ((V)(1.8)), ((V)(2.4))), Arr(((V)(0D)), ((V)(3.4)), ((V)(2.6))), Arr(((V)(0D)), ((V)(5D)), ((V)(3D)))), ((V)("<path d=\"M-2.6 4 Q0 5 2.6 4 L0.4 -7 Q0 -7.8 -0.4 -7 Z\" fill=\"#ff9a3a\"/><path d=\"M-1.6 0.5 L0.4 0.2 M-1 -2.5 L0.8 -2.8\" stroke=\"#e07a1a\" stroke-width=\"0.5\"/><path d=\"M0 4.4 Q-2.4 8 -1.2 9 Q0 7 0 4.4 Q1 8.6 2.6 8.2 Q1.4 6 0 4.4Z\" fill=\"#6fcf5a\"/>"))), Lit(ref _sh[142], _ln[142], ((V)("Cookie")), ((V)("Crumbly bites, crumbs everywhere, love.")), ((V)("R")), ((V)("chomp")), ((V)(3D)), ((V)("love")), Arr(Arr(((V)(1.5)), ((V)((-4.6))), ((V)(2.3))), Arr(((V)((-2D))), ((V)((-4.2))), ((V)(2.3))), Arr(((V)(3.8)), ((V)((-1.6))), ((V)(2.4)))), ((V)("<circle r=\"5\" fill=\"#e0a75e\"/><circle r=\"5\" fill=\"none\" stroke=\"#c48a45\" stroke-width=\"0.6\"/><circle cx=\"-2\" cy=\"-1.5\" r=\"0.8\" fill=\"#5a3420\"/><circle cx=\"1.8\" cy=\"0.6\" r=\"0.9\" fill=\"#5a3420\"/><circle cx=\"-0.6\" cy=\"2.4\" r=\"0.7\" fill=\"#5a3420\"/><circle cx=\"2.2\" cy=\"-2.6\" r=\"0.6\" fill=\"#5a3420\"/>"))), NewObj(9).Put("label", ((V)("Donut"))).Put("d", ((V)("Peeks through the hole first, then bites."))).Put("hold", ((V)("two"))).Put("style", ((V)("chomp"))).Put("n", ((V)(3D))).Put("react", ((V)("yum"))).Put("bm", Arr(Arr(((V)(1.6)), ((V)((-5D))), ((V)(2.4))), Arr(((V)((-2.6))), ((V)((-4.4))), ((V)(2.4))), Arr(((V)(4.2)), ((V)((-1.4))), ((V)(2.4))))).Put("pre", Fn((V _self639, int _argc640, V t_646, V _a643, V _a644, V _a645, V[] _rest641) => {
MC[] _mc647 = _mc;
if (_self639.IsNullish) _self639 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_646, "to", ref _mc647[188], ((V)(420D)), Lit(ref _sh[146], _ln[146], ((V)(23D)), ((V)((-24D))), ((V)((-2D))), ((V)((-24D))), ((V)(0.6)), ((V)((-0.1))), ((V)(1D)), ((V)(0.05)), ((V)(0.3))), ((V)("io"))), "wait", ref _mc647[189], ((V)(500D))), "to", ref _mc647[190], ((V)(240D)), Lit(ref _sh[145], _ln[145], ((V)(18D)), ((V)((-7D)))), ((V)("io"))), "to", ref _mc647[191], ((V)(240D)), Lit(ref _sh[144], _ln[144], ((V)(23D)), ((V)((-2D)))), ((V)("io"))), "to", ref _mc647[192], ((V)(400D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(7D)), ((V)((-6D)))), Lit(ref _sh[143], _ln[143], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)))), ((V)("io")));
return default;
}, 1, "pre", false)).Put("svg", ((V)("<path fill-rule=\"evenodd\" d=\"M5.4 0 A5.4 5.4 0 1 0 -5.4 0 A5.4 5.4 0 1 0 5.4 0Z M1.7 0 A1.7 1.7 0 1 1 -1.7 0 A1.7 1.7 0 1 1 1.7 0Z\" fill=\"#e8b06a\"/><path fill-rule=\"evenodd\" d=\"M4.7 -0.4 Q4.4 -4.6 0 -4.7 Q-4.4 -4.6 -4.7 -0.4 Q-4.2 2.6 -2.6 2 Q-1 3.4 0 2.2 Q1.6 3.6 2.8 2.2 Q4.4 2.6 4.7 -0.4Z M2.3 0 A2.3 2.3 0 1 1 -2.3 0 A2.3 2.3 0 1 1 2.3 0Z\" fill=\"#ff8fc8\"/><path d=\"M-3 -2.6 l0.8 -0.6 M1.6 -3.4 l0.9 0.3 M3.4 -1 l0.2 0.9 M-3.6 0.6 l0.6 0.6 M-0.6 -3.6 l-0.3 0.8\" stroke=\"#ffffff\" stroke-width=\"0.6\" stroke-linecap=\"round\"/>"))).V, NewObj(9).Put("label", ((V)("Pizza slice"))).Put("d", ((V)("Holds it up high, looks up, then bites."))).Put("hold", ((V)("R"))).Put("style", ((V)("chomp"))).Put("n", ((V)(2D))).Put("react", ((V)("yum"))).Put("bm", Arr(Arr(((V)(0D)), ((V)((-6.4))), ((V)(2.6))), Arr(((V)(0D)), ((V)((-3.4))), ((V)(3D))))).Put("pre", Fn((V _self648, int _argc649, V t_655, V _a652, V _a653, V _a654, V[] _rest650) => {
MC[] _mc656 = _mc;
if (_self648.IsNullish) _self648 = GlobalV;
InvokeC(InvokeC(InvokeC(t_655, "to", ref _mc656[193], ((V)(450D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(10D)), ((V)((-30D)))), Lit(ref _sh[148], _ln[148], ((V)(0.5)), ((V)((-0.9))), ((V)(0.6)), ((V)(30D)))), ((V)("io"))), "wait", ref _mc656[194], ((V)(500D))), "to", ref _mc656[195], ((V)(380D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-8D)))), Lit(ref _sh[147], _ln[147], ((V)(0D)), ((V)(0.3)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
return default;
}, 1, "pre", false)).Put("svg", ((V)("<path d=\"M-4.5 4 L4.5 4 L0 -7 Z\" fill=\"#ffd25a\"/><path d=\"M-5 4 Q0 6.2 5 4 L4.6 5.6 Q0 7.6 -4.6 5.6Z\" fill=\"#d9903a\"/><circle cx=\"-1.2\" cy=\"1.4\" r=\"1.1\" fill=\"#e2483a\"/><circle cx=\"1.4\" cy=\"-1.4\" r=\"0.9\" fill=\"#e2483a\"/><circle cx=\"1.6\" cy=\"2.4\" r=\"0.8\" fill=\"#e2483a\"/>"))).V, Lit(ref _sh[149], _ln[149], ((V)("Ice cream")), ((V)("Four long licks, then a bite of cone.")), ((V)("R")), ((V)("lick")), ((V)(4D)), (true ? V.True : V.False), ((V)("yum")), Arr(Arr(((V)(0D)), ((V)((-6D))), ((V)(3.4))), Arr(((V)(0D)), ((V)((-2.4))), ((V)(3.8)))), Fn((V _arrowThis666, int _argc657, V I_663, V t_664, V c_665, V _a662, V[] _rest658) => {
IC[] _ic668 = _ic;
double k_667 = 0;
k_667 = (1D - (0.07 * Min(4D, ToNum((GetC(c_665, "lick", ref _ic668[130]) is var _t669 && Truthy(_t669) ? _t669 : ((V)(0D)))))));
return ((V)(JsStrBuf.Begin().S("<path d=\"M-3.4 0 L3.4 0 L0 9 Z\" fill=\"#e8b06a\"/><path d=\"M-2.4 1.6 L1.6 5.6 M2.4 1.6 L-1.6 5.6\" stroke=\"#c48a45\" stroke-width=\"0.5\"/><circle cx=\"0\" cy=\"-1.6\" r=\"3.8\" fill=\"#ffc0de\"/><circle cx=\"0\" cy=\"").V(Call(r2_10, V.Undef, ((V)(((-5.2) * k_667))))).S("\" r=\"").V(Call(r2_10, V.Undef, ((V)((3D * k_667))))).S("\" fill=\"#fff4c2\"/>").End()));
return default;
}, 3, "svg", true)), Lit(ref _sh[150], _ln[150], ((V)("Burger")), ((V)("Opens super wide for one huge chomp.")), ((V)("two")), ((V)("big")), ((V)("yum")), Arr(Arr(((V)(0D)), ((V)((-6D))), ((V)(3.6))), Arr(((V)(3.6)), ((V)((-4.6))), ((V)(3.6)))), ((V)("<path d=\"M-6 3.6 L6 3.6 Q6 6.4 3 6.4 L-3 6.4 Q-6 6.4 -6 3.6Z\" fill=\"#e8963a\"/><rect x=\"-6.2\" y=\"1.2\" width=\"12.4\" height=\"2.6\" rx=\"1.3\" fill=\"#7a3a24\"/><path d=\"M-5.6 0.6 L5.6 0.6 L4 2.6 L2.4 1.4 L-5.6 1.6Z\" fill=\"#ffd23a\"/><path d=\"M-6.4 -0.6 Q-4.8 1 -3.2 -0.4 Q-1.6 1 0 -0.4 Q1.6 1 3.2 -0.4 Q4.8 1 6.4 -0.6 L6.4 0.8 L-6.4 0.8Z\" fill=\"#7ad36a\"/><path d=\"M-6 -0.6 Q-6 -6.5 0 -6.5 Q6 -6.5 6 -0.6Z\" fill=\"#f0a64a\"/><path d=\"M-2.4 -4.2 l0.8 -0.3 M1 -5 l0.8 0.2 M3 -3.4 l0.6 -0.5 M-4 -2.6 l0.5 -0.6\" stroke=\"#fff4d6\" stroke-width=\"0.6\" stroke-linecap=\"round\"/>"))), Lit(ref _sh[151], _ln[151], ((V)("Sushi")), ((V)("Pops it in whole, cheeks puffed, love.")), ((V)("two")), ((V)("whole")), ((V)("love")), ((V)("<rect x=\"-4.5\" y=\"-1.5\" width=\"9\" height=\"4.5\" rx=\"2.2\" fill=\"#ffffff\" stroke=\"#e8e0d8\" stroke-width=\"0.4\"/><path d=\"M-4.8 -1 Q-5 -4 0 -4 Q5 -4 4.8 -1 Q0 0 -4.8 -1Z\" fill=\"#ff8a65\"/><path d=\"M-2.5 -3.6 L-1.5 -1 M0.5 -3.9 L1.3 -1.1 M3 -3.4 L3.4 -1.2\" stroke=\"#ffd1bf\" stroke-width=\"0.6\"/><rect x=\"-1.2\" y=\"-4\" width=\"2.4\" height=\"7\" fill=\"#2f4a3a\"/>"))), Lit(ref _sh[152], _ln[152], ((V)("Watermelon")), ((V)("Typewriter bites across, spits a seed.")), ((V)("two")), ((V)("typewriter")), ((V)(5D)), (true ? V.True : V.False), ((V)("yum")), InvokeC(Call(top_27, V.Undef, ((V)(5D)), ((V)((-0.2))), ((V)(10D)), ((V)(2D))), "concat", ref _mc249[196], Call(top_27, V.Undef, ((V)(5D)), ((V)(1.8)), ((V)(9D)), ((V)(2.2)))), ((V)("<path d=\"M-7 0 A7 7 0 0 0 7 0 Z\" fill=\"#7ad36a\"/><path d=\"M-6 0 A6 6 0 0 0 6 0 Z\" fill=\"#ff5a6a\"/><ellipse cx=\"-2.6\" cy=\"2\" rx=\"0.4\" ry=\"0.7\" fill=\"#2a1a30\"/><ellipse cx=\"0\" cy=\"3.4\" rx=\"0.4\" ry=\"0.7\" fill=\"#2a1a30\"/><ellipse cx=\"2.6\" cy=\"2\" rx=\"0.4\" ry=\"0.7\" fill=\"#2a1a30\"/>"))), Lit(ref _sh[153], _ln[153], ((V)("Strawberry")), ((V)("One bite, blushes, hearts.")), ((V)("R")), ((V)("whole")), ((V)("love")), ((V)(0.8)), ((V)("<path d=\"M0 6 Q-5.6 2 -4.6 -2.4 Q-3.6 -4.4 0 -3.6 Q3.6 -4.4 4.6 -2.4 Q5.6 2 0 6Z\" fill=\"#ff4b5c\"/><path d=\"M-3 -3.4 L-1 -5.6 L0 -3.8 L1 -5.6 L3 -3.4 Q0 -2.6 -3 -3.4Z\" fill=\"#5fc24a\"/><circle cx=\"-2\" cy=\"-0.6\" r=\"0.35\" fill=\"#ffe08a\"/><circle cx=\"1.4\" cy=\"0.4\" r=\"0.35\" fill=\"#ffe08a\"/><circle cx=\"-0.4\" cy=\"2.6\" r=\"0.35\" fill=\"#ffe08a\"/><circle cx=\"2.4\" cy=\"-1.8\" r=\"0.35\" fill=\"#ffe08a\"/>"))), Lit(ref _sh[154], _ln[154], ((V)("Cupcake")), ((V)("Licks the frosting, then bites.")), ((V)("two")), ((V)("lick")), ((V)(2D)), (true ? V.True : V.False), ((V)("love")), Arr(Arr(((V)(0D)), ((V)((-5.6))), ((V)(3.4))), Arr(((V)(2.4)), ((V)((-2.6))), ((V)(3.4)))), ((V)("<path d=\"M-4.6 0 L4.6 0 L3.4 6 L-3.4 6Z\" fill=\"#7cc8ff\"/><path d=\"M-2.4 0.4 L-1.8 5.6 M0 0.4 L0 5.6 M2.4 0.4 L1.8 5.6\" stroke=\"#5aa8e8\" stroke-width=\"0.5\"/><path d=\"M-5 0.4 Q-6 -2.6 -3 -3 Q-2.6 -6 0 -5.6 Q2.6 -6 3 -3 Q6 -2.6 5 0.4Z\" fill=\"#ffc0de\"/><circle cx=\"0\" cy=\"-6.4\" r=\"1.4\" fill=\"#ff3b4b\"/>"))), Lit(ref _sh[155], _ln[155], ((V)("Noodles")), ((V)("Slurps long noodles from the bowl.")), ((V)("two")), ((V)("slurp")), ((V)("yum")), Arr(), Fn((V _arrowThis682, int _argc670, V I_676, V t_677, V c_678, V x_679, V[] _rest671) => {
MC[] _mc696 = _mc;
IC[] _ic693 = _ic;
JsStrBuf h_683 = null;
V w_684 = default;
V y_680 = default;
V F_681 = default;
y_680 = (_argc670 > 4 ? _rest671[0] : V.Undef);
F_681 = (_argc670 > 5 ? _rest671[1] : V.Undef);
h_683 = JsStrBuf.Local("<path d=\"M-7 -1 L7 -1 Q6.4 6 0 6.4 Q-6.4 6 -7 -1Z\" fill=\"#ff8fa3\"/><path d=\"M-6 3 L6 3\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.7\"/><path d=\"M-6 -1.2 Q-3 -3 0 -1.4 Q3 -3 6 -1.2\" stroke=\"#ffe08a\" stroke-width=\"1.2\" fill=\"none\"/>");
w_684 = InvokeC(((F_681 is var _t694 && !Truthy(_t694) ? _t694 : GetC(F_681, "wins", ref _ic693[131])) is var _t695 && Truthy(_t695) ? _t695 : GetC(GetC(FOODS_28, "noodles", ref _ic693[132]), "wins", ref _ic693[133])), "find", ref _mc696[197], Fn((V _arrowThis692, int _argc685, V q_691, V _a688, V _a689, V _a690, V[] _rest686) => {
return ((Ge(t_677, GetI(q_691, 0)) && Le(t_677, GetI(q_691, 1))) ? V.True : V.False);
}, 1, "", true));
if (Truthy((w_684 is var _t697 && !Truthy(_t697) ? _t697 : GetC(GetC(I_676, "W", ref _ic693[134]), "mouth", ref _ic693[135])))) {
double u_698 = 0;
double mx_699 = 0;
double my_700 = 0;
double by_701 = 0;
u_698 = ((ToNum(t_677) - ToNum(GetI(w_684, 0))) / (ToNum(GetI(w_684, 1)) - ToNum(GetI(w_684, 0))));
mx_699 = (ToNum(GetI(GetC(GetC(I_676, "W", ref _ic693[136]), "mouth", ref _ic693[137]), 0)) - ToNum(x_679));
my_700 = ((ToNum(GetI(GetC(GetC(I_676, "W", ref _ic693[138]), "mouth", ref _ic693[139]), 1)) - ToNum(y_680)) + 0.5);
by_701 = ((-1.5) + (((my_700 + 1.5) * u_698) * 0.92));
h_683.S("<path d=\"M0 ").V(Call(r2_10, V.Undef, ((V)(by_701)))).S(" Q").V(Call(r2_10, V.Undef, ((V)(((mx_699 * 0.5) + (FdLibm.Sin((ToNum(t_677) / 60D)) * 1.4)))))).S(" ").V(Call(r2_10, V.Undef, ((V)(((by_701 + my_700) / 2D))))).S(" ").V(Call(r2_10, V.Undef, ((V)(mx_699)))).S(" ").V(Call(r2_10, V.Undef, ((V)(my_700)))).S("\" stroke=\"#ffe08a\" stroke-width=\"1.1\" fill=\"none\" stroke-linecap=\"round\"/>");
}
return ((V)(h_683.Str));
return default;
}, 6, "svg", true)), Lit(ref _sh[156], _ln[156], ((V)("Corn on the cob")), ((V)("Typewriter-style rows, ding at each end.")), ((V)("two")), ((V)("typewriter")), ((V)(6D)), ((V)("yum")), InvokeC(Call(top_27, V.Undef, ((V)(6D)), ((V)((-2.6))), ((V)(11D)), ((V)(1.6))), "concat", ref _mc249[198], Call(top_27, V.Undef, ((V)(6D)), ((V)((-0.6))), ((V)(11D)), ((V)(1.8)))), ((V)("<path d=\"M-7 0 L-9.6 -2.6 L-9 2.6Z M7 0 L9.6 -2.6 L9 2.6Z\" fill=\"#9be38a\"/><rect x=\"-7\" y=\"-2.8\" width=\"14\" height=\"5.6\" rx=\"2.8\" fill=\"#ffd84a\"/><path d=\"M-5 -2.6 L-5 2.6 M-2.5 -2.8 L-2.5 2.8 M0 -2.8 L0 2.8 M2.5 -2.8 L2.5 2.8 M5 -2.6 L5 2.6 M-7 0 L7 0\" stroke=\"#f0b52a\" stroke-width=\"0.4\"/>"))), Lit(ref _sh[157], _ln[157], ((V)("Lollipop")), ((V)("Five swirly licks.")), ((V)("R")), ((V)("lick")), ((V)(5D)), (true ? V.True : V.False), ((V)("love")), Arr(((V)(0D)), ((V)(10.5)), ((V)((-30D)))), Fn((V _arrowThis711, int _argc702, V I_708, V t_709, V c_710, V _a707, V[] _rest703) => {
IC[] _ic713 = _ic;
double k_712 = 0;
k_712 = (1D - (0.06 * Min(5D, ToNum((GetC(c_710, "lick", ref _ic713[140]) is var _t714 && Truthy(_t714) ? _t714 : ((V)(0D)))))));
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 3 L0 ").N((Truthy(GetC(I_708, "gripStick", ref _ic713[141])) ? 14D : 10D)).S("\" stroke=\"#ffffff\" stroke-width=\"1.2\" stroke-linecap=\"round\"/><g transform=\"scale(").V(Call(r2_10, V.Undef, ((V)(k_712)))).S(")\"><circle cx=\"0\" cy=\"-1\" r=\"4.6\" fill=\"#ff7fc8\"/><path d=\"M0 -1 m-3 0 a3 3 0 1 1 3 3 a2 2 0 1 1 -2 -2 a1 1 0 1 1 1 1\" stroke=\"#fff\" stroke-width=\"0.9\" fill=\"none\"/></g>").End()));
return default;
}, 3, "svg", true)), NewObj(9).Put("label", ((V)("Fish"))).Put("d", ((V)("Jumps with excitement, then gobbles it up."))).Put("hold", ((V)("two"))).Put("style", ((V)("gobble"))).Put("n", ((V)(4D))).Put("react", ((V)("yum"))).Put("bm", Arr(Arr(((V)((-5D))), ((V)(0D)), ((V)(2.6))), Arr(((V)((-2.4))), ((V)((-0.4))), ((V)(2.8))), Arr(((V)(0.6)), ((V)(0D)), ((V)(2.8))), Arr(((V)(3.6)), ((V)(0D)), ((V)(3D))))).Put("pre", Fn((V _self715, int _argc716, V t_722, V _a719, V _a720, V _a721, V[] _rest717) => {
MC[] _mc723 = _mc;
if (_self715.IsNullish) _self715 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_722, "to", ref _mc723[199], ((V)(160D)), Lit(ref _sh[161], _ln[161], ((V)(0.18))), ((V)("io"))), "to", ref _mc723[200], ((V)(260D)), Lit(ref _sh[160], _ln[160], ((V)((-0.15))), ((V)(9D)), ((V)(1D)), ((V)(40D)), ((V)(40D)), ((V)(0.5))), ((V)("o"))), "to", ref _mc723[201], ((V)(260D)), Lit(ref _sh[159], _ln[159], ((V)(0D)), ((V)(0.2))), ((V)("i"))), "to", ref _mc723[202], ((V)(200D)), Lit(ref _sh[158], _ln[158], ((V)(0D)), ((V)(0.3)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "pre", false)).Put("svg", ((V)("<path d=\"M-6 0 Q-2 -4.6 3.6 -0.4 L7 -3.4 L6.4 0 L7 3.4 L3.6 0.4 Q-2 4.6 -6 0Z\" fill=\"#7cc8ff\"/><path d=\"M-1 -2 Q0 0 -1 2\" stroke=\"#5aa8e8\" stroke-width=\"0.6\" fill=\"none\"/><circle cx=\"-3.6\" cy=\"-0.8\" r=\"0.8\" fill=\"#2a1a30\"/>"))).V, Lit(ref _sh[162], _ln[162], ((V)("Hot pepper")), ((V)("One bite, turns red, steam, fans her tongue.")), ((V)("R")), ((V)("chomp")), ((V)(1D)), ((V)(2D)), ((V)("spicy")), ((V)(20D)), Arr(Arr(((V)(0.5)), ((V)((-3.4))), ((V)(2.4)))), ((V)("<path d=\"M-1 -4 Q4 -3 3 3 Q2 7 -2 8 Q1 4 0 0 Q-0.6 -2.6 -1 -4Z\" fill=\"#ff3b30\"/><path d=\"M-1 -4 Q-2 -6 0 -7\" stroke=\"#4caf50\" stroke-width=\"1.2\" fill=\"none\" stroke-linecap=\"round\"/>"))), Lit(ref _sh[163], _ln[163], ((V)("Lemon")), ((V)("One bite, huge sour pucker, shivers.")), ((V)("R")), ((V)("chomp")), ((V)(1D)), ((V)(1D)), ((V)("sour")), Arr(Arr(((V)(0D)), ((V)((-3.6))), ((V)(2.6)))), ((V)("<path d=\"M-5.4 0 Q-5.4 -4 0 -4 Q5.4 -4 5.4 0 Q5.4 4 0 4 Q-5.4 4 -5.4 0Z M5.2 -0.7 L6.8 0 L5.2 0.7Z M-5.2 -0.7 L-6.8 0 L-5.2 0.7Z\" fill=\"#ffe14a\"/><ellipse cx=\"-1.8\" cy=\"-1.6\" rx=\"1.4\" ry=\"0.7\" fill=\"#ffffff\" opacity=\"0.5\"/>"))), Lit(ref _sh[164], _ln[164], ((V)("Juice box")), ((V)("Sips through the straw, squeezes the box.")), ((V)("R")), ((V)("sip")), ((V)("yum")), Call(hand_15, V.Undef, ((V)(1D)), ((V)(17D)), ((V)((-3D)))), Fn((V _arrowThis733, int _argc724, V I_730, V t_731, V c_732, V _a729, V[] _rest725) => {
IC[] _ic735 = _ic;
double k_734 = 0;
k_734 = (Truthy(GetC(c_732, "crumple", ref _ic735[142])) ? 0.75 : 1D);
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").N(k_734).S(" 1)\"><rect x=\"-3.4\" y=\"-3\" width=\"6.8\" height=\"9\" rx=\"0.8\" fill=\"#9be38a\"/><rect x=\"-2.4\" y=\"0\" width=\"4.8\" height=\"3.6\" rx=\"0.6\" fill=\"#ffffff\"/><circle cx=\"0\" cy=\"1.8\" r=\"1.1\" fill=\"#ff9a3a\"/></g><path d=\"M1.4 -3 L2.4 -8.4\" stroke=\"#ff5cc6\" stroke-width=\"0.9\" stroke-linecap=\"round\"/>").End()));
return default;
}, 3, "svg", true)), Lit(ref _sh[165], _ln[165], ((V)("Popsicle")), ((V)("Licks, bites, brain freeze.")), ((V)("R")), ((V)("lick")), ((V)(3D)), (true ? V.True : V.False), ((V)("freeze")), Arr(Arr(((V)(0D)), ((V)((-6D))), ((V)(3.2)))), ((V)("<rect x=\"-0.8\" y=\"3.6\" width=\"1.6\" height=\"5\" rx=\"0.8\" fill=\"#f0c890\"/><rect x=\"-3.4\" y=\"-6\" width=\"6.8\" height=\"10\" rx=\"3.4\" fill=\"#7cc8ff\"/><rect x=\"-3.4\" y=\"-1\" width=\"6.8\" height=\"5\" rx=\"0\" fill=\"#ff8fc8\"/><rect x=\"-3.4\" y=\"-6\" width=\"6.8\" height=\"10\" rx=\"3.4\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.4\"/>"))));
meal_29 = Fn((V _arrowThis744, int _argc736, V key_742, V f_743, V _a740, V _a741, V[] _rest737) => {
MC[] _mc748 = _mc;
IC[] _ic747 = _ic;
V t_745 = default;
V H_746 = default;
t_745 = Call(TL_13, V.Undef);
H_746 = GetK(HOLD_20, GetC(f_743, "hold", ref _ic747[143]));
InvokeC(InvokeC(InvokeC(InvokeC(t_745, "e", ref _mc748[203], ((V)("food"))), "to", ref _mc748[204], ((V)(320D)), Call(o_17, V.Undef, GetC(H_746, "chest", ref _ic747[144]), Lit(ref _sh[168], _ln[168], ((V)(0.5)), ((V)(0.6)), ((V)((-0.25))), ((V)(0.06)), ((V)((-6D))), ((V)((-6D))))), ((V)("o"))), "to", ref _mc748[205], ((V)(300D)), Lit(ref _sh[167], _ln[167], ((V)(0D)), ((V)(0.7)), ((V)(0.6)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc748[206], ((V)(200D)));
if (Truthy(GetC(f_743, "pre", ref _ic747[145]))) {
InvokeC(f_743, "pre", ref _mc748[207], t_745, H_746);
}
InvokeK(STYLE_24, GetC(f_743, "style", ref _ic747[146]), t_745, H_746, f_743);
InvokeK(REACT_25, GetC(f_743, "react", ref _ic747[147]), t_745);
InvokeC(t_745, "rest", ref _mc748[208], ((V)(450D)));
return InvokeC(t_745, "done", ref _mc748[209], Lit(ref _sh[169], _ln[169], Call(foodProp_26, V.Undef, f_743, key_742)));
return default;
}, 2, "", true);
InvokeC(Object_keys(FOODS_28), "forEach", ref _mc249[210], Fn((V _arrowThis756, int _argc749, V k_755, V _a752, V _a753, V _a754, V[] _rest750) => {
SetK(ST_18, ((V)(JsStrBuf.Begin().S("eat_").V(k_755).End())), Call(meal_29, V.Undef, k_755, GetK(FOODS_28, k_755)));
return default;
}, 1, "", true));
SetC(R_8, "FOODHOLD", NewObj(0).V, ref _ic206[148]);
InvokeC(Object_keys(FOODS_28), "forEach", ref _mc249[211], Fn((V _arrowThis764, int _argc757, V k_763, V _a760, V _a761, V _a762, V[] _rest758) => {
IC[] _ic765 = _ic;
SetK(GetC(R_8, "FOODHOLD", ref _ic765[150]), ((V)(JsStrBuf.Begin().S("eat_").V(k_763).End())), GetC(GetK(FOODS_28, k_763), "hold", ref _ic765[149]));
return default;
}, 1, "", true));
SetC(R_8, "EATLIB", Lit(ref _sh[170], _ln[170], FOODS_28, foodProp_26, HOLD_20, REACT_25), ref _ic206[151]);
toolProp_30 = Fn((V _arrowThis774, int _argc766, V svg_772, V opt_773, V _a770, V _a771, V[] _rest767) => {
return Fn((V _arrowThis783, int _argc775, V I_781, V t_782, V _a779, V _a780, V[] _rest776) => {
MC[] _mc790 = _mc;
IC[] _ic788 = _ic;
V c_784 = default;
V W_785 = default;
Tup P_786 = default;
double sq_787 = 0;
c_784 = GetC(I_781, "ctr", ref _ic788[152]);
W_785 = GetC(I_781, "W", ref _ic788[153]);
if (Truthy((GetC(c_784, "toolgone", ref _ic788[154]) is var _t789 && Truthy(_t789) ? _t789 : (!(Truthy(GetC(W_785, "pawR", ref _ic788[155]))) ? V.True : V.False)))) {
return ((V)(""));
}
P_786 = (SEqS(GetC(opt_773, "hold", ref _ic788[156]), "two") ? new Tup(((V)((ToNum(Add(GetI(GetC(W_785, "pawL", ref _ic788[157]), 0), GetI(GetC(W_785, "pawR", ref _ic788[158]), 0))) / 2D))), ((V)(((ToNum(Add(GetI(GetC(W_785, "pawL", ref _ic788[159]), 1), GetI(GetC(W_785, "pawR", ref _ic788[160]), 1))) / 2D) - 3D)))) : Tup.Of(GetK(W_785, ((V)((SEqS(GetC(opt_773, "hold", ref _ic788[161]), "L") ? "pawL" : "pawR"))))));
sq_787 = (Truthy((GetC(opt_773, "squish", ref _ic788[165]) is var _t791 && !Truthy(_t791) ? _t791 : GetC(GetC(I_781, "ctT", ref _ic788[166]), "squeak", ref _ic788[167]))) ? (1D - (0.3 * Max(0D, (1D - ((ToNum(InvokeC(GV("performance", ref _ic788[162]), "now", ref _mc790[212])) - ToNum(GetC(GetC(I_781, "ctT", ref _ic788[163]), "squeak", ref _ic788[164]))) / 260D))))) : 1D);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(r2_10, V.Undef, Add(P_786.Get(0), (GetC(opt_773, "dx", ref _ic788[168]) is var _t792 && Truthy(_t792) ? _t792 : ((V)(0D)))))).S(" ").V(Call(r2_10, V.Undef, Add(P_786.Get(1), (GetC(opt_773, "dy", ref _ic788[169]) is var _t793 && Truthy(_t793) ? _t793 : ((V)(0D)))))).S(") rotate(").V((GetC(opt_773, "rot", ref _ic788[170]) is var _t794 && Truthy(_t794) ? _t794 : ((V)(0D)))).S(") scale(").V(Call(r2_10, V.Undef, Call(SM_11, V.Undef, ((V)((ToNum(t_782) / 220D)))))).S(" ").V(Call(r2_10, V.Undef, ((V)((ToNum(Call(SM_11, V.Undef, ((V)((ToNum(t_782) / 220D))))) * sq_787))))).S(")\">").V((string.Equals(Typeof(svg_772), "function") ? Call(svg_772, V.Undef, I_781, t_782) : svg_772)).S("</g>").End()));
return default;
}, 2, "", true);
}, 2, "", true);
SPONGE_31 = ((V)("<rect x=\"-4\" y=\"-3\" width=\"8\" height=\"6\" rx=\"2\" fill=\"#ffd84a\" stroke=\"#e8b52a\" stroke-width=\"0.5\"/><circle cx=\"-1.6\" cy=\"-0.8\" r=\"0.6\" fill=\"#e8b52a\"/><circle cx=\"1.4\" cy=\"0.9\" r=\"0.5\" fill=\"#e8b52a\"/><circle cx=\"2\" cy=\"-1.4\" r=\"0.4\" fill=\"#e8b52a\"/><circle cx=\"-2.6\" cy=\"-3\" r=\"1.2\" fill=\"#ffffff\"/><circle cx=\"-0.8\" cy=\"-3.4\" r=\"1\" fill=\"#ffffff\"/>"));
BRUSH_32 = ((V)("<rect x=\"-1\" y=\"-14\" width=\"2\" height=\"13\" rx=\"1\" fill=\"#c88a5a\"/><rect x=\"-3.2\" y=\"-17.5\" width=\"6.4\" height=\"4\" rx=\"1.6\" fill=\"#7cc8ff\"/><path d=\"M-2.6 -17.5 L-2.6 -19.4 M-1 -17.5 L-1 -19.6 M0.6 -17.5 L0.6 -19.6 M2.2 -17.5 L2.2 -19.4\" stroke=\"#ffffff\" stroke-width=\"0.7\"/>"));
DUCK_33 = ((V)("<ellipse cx=\"0\" cy=\"1\" rx=\"5\" ry=\"3.6\" fill=\"#ffd23a\"/><path d=\"M-4.6 0 Q-6.4 -1.8 -5 -3 Q-4.2 -1.2 -3 -1Z\" fill=\"#ffd23a\"/><circle cx=\"2.4\" cy=\"-2.6\" r=\"2.8\" fill=\"#ffd23a\"/><path d=\"M4.8 -2.6 L7.4 -2 L4.8 -1.2Z\" fill=\"#ff9a3a\"/><circle cx=\"3.2\" cy=\"-3.2\" r=\"0.6\" fill=\"#2a1a30\"/><path d=\"M-1.6 0.4 Q0 2 1.6 0.4\" stroke=\"#f0b52a\" stroke-width=\"0.6\" fill=\"none\"/>"));
WAND_34 = ((V)("<path d=\"M0 0 L0 9\" stroke=\"#ff5cc6\" stroke-width=\"1\" stroke-linecap=\"round\"/><circle cx=\"0\" cy=\"-2.4\" r=\"2.6\" fill=\"rgba(220,245,255,0.45)\" stroke=\"#ff5cc6\" stroke-width=\"0.9\"/>"));
FOAM_35 = Arr(Arr(((V)((-12D))), ((V)(4D)), ((V)(5D))), Arr(((V)((-4D))), ((V)((-1D))), ((V)(6D))), Arr(((V)(5D)), ((V)(0D)), ((V)(5.5))), Arr(((V)(13D)), ((V)(5D)), ((V)(4.5))), Arr(((V)(0D)), ((V)(6D)), ((V)(5D))), Arr(((V)((-8D))), ((V)(8D)), ((V)(4D))), Arr(((V)(9D)), ((V)(9D)), ((V)(4D))), Arr(((V)((-15D))), ((V)(10D)), ((V)(3.4))), Arr(((V)(16D)), ((V)(11D)), ((V)(3.2))));
foamFx_36 = Fn((V _arrowThis803, int _argc795, V t0_801, V t1_802, V _a799, V _a800, V[] _rest796) => {
return Fn((V _arrowThis812, int _argc804, V I_810, V t_811, V _a808, V _a809, V[] _rest805) => {
IC[] _ic819 = _ic;
double n_813 = 0;
double fade_814 = 0;
V x_815 = default;
V y_816 = default;
JsStrBuf h_817 = null;
if (Lt(t_811, t0_801)) {
return ((V)(""));
}
n_813 = Min(ToNum(GetLen(FOAM_35)), (System.Math.Floor(((ToNum(t_811) - ToNum(t0_801)) / 260D)) + 1D));
fade_814 = (1D - ToNum(Call(SM_11, V.Undef, ((V)(((ToNum(t_811) - ToNum(t1_802)) / 500D))))));
if ((fade_814 <= 0D)) {
return ((V)(""));
}
{ V _t818 = (GetC(GetC(I_810, "W", ref _ic819[171]), "head", ref _ic819[172]) is var _t820 && Truthy(_t820) ? _t820 : Arr(((V)(50D)), ((V)(17D))));
{ V _t821 = ListOf(_t818);
{ V _t822 = GetIdx(_t821, 0D);
x_815 = _t822; }
{ V _t823 = GetIdx(_t821, 1D);
y_816 = _t823; }
} }
h_817 = JsStrBuf.Local(JsStrBuf.Begin().S("<g opacity=\"").V(Call(r2_10, V.Undef, ((V)(fade_814)))).S("\">").End());
{
double i_824 = 0;
i_824 = 0D;
while (true) {
if (!((i_824 < n_813))) break;
V f_826 = default;
V g_827 = default;
double w_828 = 0;
f_826 = GetIdx(FOAM_35, i_824);
g_827 = Call(SM_11, V.Undef, ((V)((((ToNum(t_811) - ToNum(t0_801)) - (i_824 * 260D)) / 300D))));
w_828 = (FdLibm.Sin(((ToNum(t_811) / 300D) + i_824)) * 0.4);
h_817.S("<circle cx=\"").V(Call(r2_10, V.Undef, Add(x_815, GetI(f_826, 0)))).S("\" cy=\"").V(Call(r2_10, V.Undef, ((V)((ToNum(Add(y_816, GetI(f_826, 1))) - 2D))))).S("\" r=\"").V(Call(r2_10, V.Undef, ((V)(((ToNum(GetI(f_826, 2)) * ToNum(g_827)) + w_828))))).S("\" fill=\"#ffffff\" stroke=\"#d6f2fc\" stroke-width=\"0.6\"/>");
i_824++;
}
}
return ((V)(string.Concat(h_817.Str, "</g>")));
return default;
}, 2, "", true);
}, 2, "", true);
B_37 = NewObj(0).V;
SetC(B_37, "belly", Arr(((V)("Scrub the belly")), ((V)("Sponge circles on her tummy, bubbles.")), Call(Fn((V _arrowThis835, int _argc829, V _a831, V _a832, V _a833, V _a834, V[] _rest830) => {
MC[] _mc839 = _mc;
IC[] _ic840 = _ic;
V t_836 = default;
V a_837 = default;
V b_838 = default;
t_836 = Call(TL_13, V.Undef);
InvokeC(t_836, "to", ref _mc839[213], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(9D)), ((V)(0D))), Lit(ref _sh[171], _ln[171], ((V)((-0.4))), ((V)(0.7)), ((V)(0.5)))), ((V)("io")));
a_837 = GetC(t_836, "t", ref _ic840[173]);
Invoke(Invoke(t_836, "em", ((V)(2600D)), ((V)(200D)), ((V)("bubble")), ((V)("belly")), ((V)(1D))), "osc", ((V)(2600D)), ((V)(6D)), Lit(ref _sh[172], _ln[172], ((V)((-13D))), ((V)(3D)), ((V)(0.8)), ((V)(2D))), Lit(ref _sh[173], _ln[173], ((V)((-6D))), ((V)((-3D))), ((V)((-0.8))), ((V)((-2D)))), ((V)("s")));
b_838 = GetC(t_836, "t", ref _ic840[174]);
InvokeC(Invoke(InvokeC(t_836, "at", ref _mc839[214], a_837), "osc", ((V)(2600D)), ((V)(3D)), Lit(ref _sh[174], _ln[174], ((V)(0.04)), ((V)(0.7))), Lit(ref _sh[175], _ln[175], ((V)(0D)), ((V)(0.3))), ((V)("s"))), "at", ref _mc839[215], b_838);
InvokeC(InvokeC(InvokeC(InvokeC(t_836, "to", ref _mc839[216], ((V)(300D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(9D)), ((V)(0D))), Lit(ref _sh[178], _ln[178], ((V)((-0.1))), ((V)(0.2)))), ((V)("io"))), "osc", ref _mc839[217], ((V)(900D)), ((V)(3D)), Lit(ref _sh[176], _ln[176], ((V)(0.06)), ((V)(1D)), ((V)(1D)), ((V)(0.3))), Lit(ref _sh[177], _ln[177], ((V)(0D)), ((V)(0.1)))), "e", ref _mc839[218], ((V)("toolgone"))), "rest", ref _mc839[219], ((V)(450D)));
return InvokeC(t_836, "done", ref _mc839[220], Lit(ref _sh[180], _ln[180], Call(toolProp_30, V.Undef, SPONGE_31, Lit(ref _sh[179], _ln[179], ((V)((-1D)))))));
return default;
}, 0, "", true), V.Undef)), ref _ic206[175]);
SetC(B_37, "shampoo", Arr(((V)("Shampoo")), ((V)("Rubs her head with both paws, foam piles up.")), Call(Fn((V _arrowThis847, int _argc841, V _a843, V _a844, V _a845, V _a846, V[] _rest842) => {
MC[] _mc851 = _mc;
IC[] _ic852 = _ic;
V t_848 = default;
V a_849 = default;
V b_850 = default;
t_848 = Call(TL_13, V.Undef);
InvokeC(t_848, "to", ref _mc851[221], ((V)(450D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(2D)), ((V)((-31D)))), Lit(ref _sh[181], _ln[181], ((V)(25D)), ((V)(25D)), ((V)(1D)), ((V)(0.6)), ((V)((-0.15))), ((V)(10D)), ((V)(10D)))), ((V)("io")));
a_849 = GetC(t_848, "t", ref _ic852[176]);
Invoke(Invoke(t_848, "em", ((V)(3200D)), ((V)(260D)), ((V)("bubble")), ((V)("head")), ((V)(1D))), "osc", ((V)(3200D)), ((V)(7D)), Lit(ref _sh[182], _ln[182], ((V)((-35D))), ((V)((-28D))), ((V)(3D)), ((V)(0.03))), Lit(ref _sh[183], _ln[183], ((V)((-28D))), ((V)((-35D))), ((V)((-3D))), ((V)(0D))), ((V)("s")));
b_850 = GetC(t_848, "t", ref _ic852[177]);
InvokeC(Invoke(InvokeC(t_848, "at", ref _mc851[222], a_849), "osc", ((V)(3200D)), ((V)(4D)), Lit(ref _sh[184], _ln[184], ((V)(0.15)), ((V)(12D))), Lit(ref _sh[185], _ln[185], ((V)(0D)), ((V)((-12D)))), ((V)("s"))), "at", ref _mc851[223], b_850);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_848, "to", ref _mc851[224], ((V)(400D)), Lit(ref _sh[189], _ln[189], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "osc", ((V)(700D)), ((V)(3D)), Lit(ref _sh[187], _ln[187], ((V)(0.4)), ((V)((-5D)))), Lit(ref _sh[188], _ln[188], ((V)((-0.4))), ((V)(5D))), ((V)("io"))), "e", ref _mc851[225], ((V)("emit")), ((V)("drop")), ((V)("head")), ((V)(6D))), "to", ref _mc851[226], ((V)(300D)), Lit(ref _sh[186], _ln[186], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))), "rest", ref _mc851[227], ((V)(450D)));
return InvokeC(t_848, "done", ref _mc851[228], Lit(ref _sh[190], _ln[190], Call(foamFx_36, V.Undef, ((V)(500D)), Add(b_850, ((V)(300D))))));
return default;
}, 0, "", true), V.Undef)), ref _ic206[178]);
SetC(B_37, "face", Arr(((V)("Wash the face")), ((V)("Paws rub her cheeks, then splash and blink.")), Call(Fn((V _arrowThis859, int _argc853, V _a855, V _a856, V _a857, V _a858, V[] _rest854) => {
MC[] _mc861 = _mc;
V t_860 = default;
t_860 = Call(TL_13, V.Undef);
InvokeC(t_860, "to", ref _mc861[229], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(3D)), ((V)((-17D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(3D)), ((V)((-17D)))), Lit(ref _sh[191], _ln[191], ((V)(0.7)), ((V)(0.6)), ((V)(0.08)), ((V)(0.2)))), ((V)("io")));
Invoke(Invoke(t_860, "em", ((V)(2000D)), ((V)(300D)), ((V)("bubble")), ((V)("nose")), ((V)(1D))), "osc", ((V)(2000D)), ((V)(5D)), Lit(ref _sh[192], _ln[192], ((V)(6D)), ((V)((-20D))), ((V)((-2D))), ((V)((-15D))), ((V)(3D))), Lit(ref _sh[193], _ln[193], ((V)(2D)), ((V)((-15D))), ((V)((-6D))), ((V)((-20D))), ((V)((-3D)))), ((V)("s")));
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_860, "to", ref _mc861[230], ((V)(160D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(7D)), ((V)((-25D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(7D)), ((V)((-25D)))), Lit(ref _sh[199], _ln[199], ((V)(0.06)))), ((V)("o"))), "e", ref _mc861[231], ((V)("emit")), ((V)("splash")), ((V)("nose"))), "to", ref _mc861[232], ((V)(300D)), Lit(ref _sh[198], _ln[198], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc861[233], ((V)(200D)), Lit(ref _sh[197], _ln[197], ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)))), "e", ref _mc861[234], ((V)("blink2"))), "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[195], _ln[195], ((V)(0.35)), ((V)((-4D)))), Lit(ref _sh[196], _ln[196], ((V)((-0.35))), ((V)(4D))), ((V)("io"))), "e", ref _mc861[235], ((V)("emit")), ((V)("drop")), ((V)("eyeL")), ((V)(3D))), "e", ref _mc861[236], ((V)("emit")), ((V)("drop")), ((V)("eyeR")), ((V)(3D))), "to", ref _mc861[237], ((V)(300D)), Lit(ref _sh[194], _ln[194], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))), "rest", ref _mc861[238], ((V)(450D)));
return InvokeC(t_860, "done", ref _mc861[239]);
return default;
}, 0, "", true), V.Undef)), ref _ic206[179]);
SetC(B_37, "back", Arr(((V)("Scrub the back")), ((V)("Reaches behind with a brush, twisting.")), Call(Fn((V _arrowThis868, int _argc862, V _a864, V _a865, V _a866, V _a867, V[] _rest863) => {
MC[] _mc872 = _mc;
IC[] _ic873 = _ic;
V t_869 = default;
V a_870 = default;
V b_871 = default;
t_869 = Call(TL_13, V.Undef);
InvokeC(t_869, "to", ref _mc872[240], ((V)(500D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)((-10D))), ((V)((-8D))), ((V)((-10.5)))), Lit(ref _sh[200], _ln[200], ((V)(150D)), ((V)((-18D))), ((V)(0.9)), ((V)(0.45)), ((V)(0.5)), ((V)(2D)))), ((V)("io")));
a_870 = GetC(t_869, "t", ref _ic873[180]);
Invoke(Invoke(t_869, "em", ((V)(2800D)), ((V)(240D)), ((V)("bubble")), ((V)("sideR")), ((V)(1D))), "osc", ((V)(2800D)), ((V)(6D)), Lit(ref _sh[201], _ln[201], ((V)(135D)), ((V)((-24D))), ((V)(0.03))), Lit(ref _sh[202], _ln[202], ((V)(168D)), ((V)((-12D))), ((V)((-0.02)))), ((V)("s")));
b_871 = GetC(t_869, "t", ref _ic873[181]);
InvokeC(Invoke(InvokeC(t_869, "at", ref _mc872[241], a_870), "osc", ((V)(2800D)), ((V)(4D)), Lit(ref _sh[203], _ln[203], ((V)(0D)), ((V)(2D))), Lit(ref _sh[204], _ln[204], ((V)(2D)), ((V)(0D))), ((V)("s"))), "at", ref _mc872[242], b_871);
InvokeC(InvokeC(InvokeC(t_869, "to", ref _mc872[243], ((V)(450D)), Lit(ref _sh[205], _ln[205], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.8))), ((V)("io"))), "e", ref _mc872[244], ((V)("toolgone"))), "rest", ref _mc872[245], ((V)(450D)));
return InvokeC(t_869, "done", ref _mc872[246], Lit(ref _sh[207], _ln[207], ((V)(0.5)), Call(toolProp_30, V.Undef, BRUSH_32, Lit(ref _sh[206], _ln[206], ((V)(1D)), ((V)(25D))))));
return default;
}, 0, "", true), V.Undef)), ref _ic206[182]);
SetC(B_37, "splash", Arr(((V)("Splash around")), ((V)("Slaps the water with both paws, laughing.")), Call(Fn((V _arrowThis880, int _argc874, V _a876, V _a877, V _a878, V _a879, V[] _rest875) => {
MC[] _mc882 = _mc;
V t_881 = default;
t_881 = Call(TL_13, V.Undef);
InvokeC(t_881, "to", ref _mc882[247], ((V)(250D)), Lit(ref _sh[208], _ln[208], ((V)(1D)), ((V)(1D)), ((V)(0.4))));
{
double i_883 = 0;
i_883 = 0D;
while (true) {
if (!((i_883 < 6D))) break;
V two_885 = default;
two_885 = (((i_883 % 3D) != 1D) ? V.True : V.False);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_881, "to", ref _mc882[248], ((V)(200D)), Lit(ref _sh[210], _ln[210], ((V)((Truthy((two_885 is var _t886 && Truthy(_t886) ? _t886 : ((V)((i_883 % 2D))))) ? 70D : 10D))), ((V)((Truthy((two_885 is var _t887 && Truthy(_t887) ? _t887 : (!(NumTruthy((i_883 % 2D))) ? V.True : V.False))) ? 70D : 10D))), ((V)((-0.05))), ((V)(2D)), ((V)((-6D))), ((V)((-6D)))), ((V)("io"))), "to", ref _mc882[249], ((V)(110D)), Lit(ref _sh[209], _ln[209], ((V)((-12D))), ((V)((-12D))), ((V)(0.12)), ((V)(0D)), ((V)(8D)), ((V)(8D))), ((V)("o"))), "e", ref _mc882[250], ((V)("emit")), ((V)("splash")), ((V)("pawL"))), "e", ref _mc882[251], ((V)("emit")), ((V)("splash")), ((V)("pawR"))), "wait", ref _mc882[252], ((V)(120D)));
i_883++;
}
}
InvokeC(InvokeC(InvokeC(t_881, "to", ref _mc882[253], ((V)(300D)), Lit(ref _sh[213], _ln[213], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.2))), ((V)("io"))), "osc", ref _mc882[254], ((V)(600D)), ((V)(2D)), Lit(ref _sh[211], _ln[211], ((V)(0.05))), Lit(ref _sh[212], _ln[212], ((V)(0D)))), "rest", ref _mc882[255], ((V)(450D)));
return InvokeC(t_881, "done", ref _mc882[256]);
return default;
}, 0, "", true), V.Undef)), ref _ic206[183]);
SetC(B_37, "duck", Arr(((V)("Rubber duck")), ((V)("Squeezes it, it squeaks, it swims, she kisses it.")), Call(Fn((V _arrowThis894, int _argc888, V _a890, V _a891, V _a892, V _a893, V[] _rest889) => {
MC[] _mc896 = _mc;
V t_895 = default;
t_895 = Call(TL_13, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_895, "to", ref _mc896[257], ((V)(350D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(7D)), ((V)((-6D)))), Lit(ref _sh[223], _ln[223], ((V)(0.5)), ((V)((-0.2))), ((V)(0.6)))), ((V)("io"))), "wait", ref _mc896[258], ((V)(200D))), "to", ref _mc896[259], ((V)(120D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(10D)), ((V)((-6D)))), Lit(ref _sh[222], _ln[222], ((V)(0.05)))), ((V)("o"))), "e", ref _mc896[260], ((V)("squeak"))), "to", ref _mc896[261], ((V)(150D)), Lit(ref _sh[221], _ln[221], ((V)(1D)), ((V)((-0.03))), ((V)((-8D))), ((V)((-8D)))), ((V)("o"))), "to", ref _mc896[262], ((V)(300D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(7D)), ((V)((-6D)))), Lit(ref _sh[220], _ln[220], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.3)))), ((V)("io"))), "osc", ref _mc896[263], ((V)(400D)), ((V)(2D)), Lit(ref _sh[218], _ln[218], ((V)(0.05))), Lit(ref _sh[219], _ln[219], ((V)(0D)))), "to", ref _mc896[264], ((V)(120D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(10D)), ((V)((-6D))))), ((V)("o"))), "e", ref _mc896[265], ((V)("squeak"))), "to", ref _mc896[266], ((V)(200D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(7D)), ((V)((-6D))))), ((V)("io"))), "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[216], _ln[216], ((V)(13D)), ((V)((-1D))), ((V)(0.6)), ((V)(0.2))), Lit(ref _sh[217], _ln[217], ((V)(1D)), ((V)((-13D))), ((V)((-0.6))), ((V)((-0.2)))), ((V)("s"))), "to", ref _mc896[267], ((V)(400D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(10D)), ((V)((-12D)))), Lit(ref _sh[215], _ln[215], ((V)(0D)), ((V)(0D)), ((V)((-0.15))), ((V)(0.4)), ((V)(1D)), ((V)(0.6)), ((V)(0D)))), ((V)("io"))), "e", ref _mc896[268], ((V)("emit")), ((V)("heart")), ((V)("mouth")), ((V)(2D))), "wait", ref _mc896[269], ((V)(400D))), "to", ref _mc896[270], ((V)(350D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(7D)), ((V)((-6D)))), Lit(ref _sh[214], _ln[214], ((V)(1D)))), ((V)("io"))), "e", ref _mc896[271], ((V)("toolgone"))), "rest", ref _mc896[272], ((V)(450D)));
return InvokeC(t_895, "done", ref _mc896[273], Lit(ref _sh[225], _ln[225], Call(toolProp_30, V.Undef, DUCK_33, Lit(ref _sh[224], _ln[224], ((V)("two")), (true ? V.True : V.False)))));
return default;
}, 0, "", true), V.Undef)), ref _ic206[184]);
SetC(B_37, "bubbles", Arr(((V)("Blow bubbles")), ((V)("Puffs her cheeks, blows big bubbles, pops one.")), Call(Fn((V _arrowThis903, int _argc897, V _a899, V _a900, V _a901, V _a902, V[] _rest898) => {
MC[] _mc905 = _mc;
V t_904 = default;
t_904 = Call(TL_13, V.Undef);
InvokeC(t_904, "to", ref _mc905[274], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-8D))))), ((V)("io")));
{
double i_906 = 0;
i_906 = 0D;
while (true) {
if (!((i_906 < 3D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_904, "to", ref _mc905[275], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(12D)), ((V)((-13D)))), Lit(ref _sh[228], _ln[228], ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "to", ref _mc905[276], ((V)(450D)), Lit(ref _sh[227], _ln[227], ((V)(0D)), ((V)(0.35)), ((V)(0.18)), ((V)(0.04))), ((V)("io"))), "e", ref _mc905[277], ((V)("emit")), ((V)("bigbubble")), ((V)("pawR"))), "e", ref _mc905[278], ((V)("emit")), ((V)("bubble")), ((V)("pawR")), ((V)(2D))), "to", ref _mc905[279], ((V)(500D)), Lit(ref _sh[226], _ln[226], ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0.7)), ((V)((-0.7))), ((V)(0.3)), ((V)(0.6)), ((V)(0.8))), ((V)("io")));
i_906++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_904, "to", ref _mc905[280], ((V)(260D)), Lit(ref _sh[230], _ln[230], ((V)(120D)), ((V)((-6D)))), ((V)("o"))), "e", ref _mc905[281], ((V)("emit")), ((V)("spark")), Arr(((V)(70D)), ((V)(26D))), ((V)(5D))), "to", ref _mc905[282], ((V)(300D)), Lit(ref _sh[229], _ln[229], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.35))), ((V)("io"))), "e", ref _mc905[283], ((V)("toolgone"))), "rest", ref _mc905[284], ((V)(450D)));
return InvokeC(t_904, "done", ref _mc905[285], Lit(ref _sh[232], _ln[232], Call(toolProp_30, V.Undef, WAND_34, Lit(ref _sh[231], _ln[231], ((V)((-1D))), ((V)((-4D)))))));
return default;
}, 0, "", true), V.Undef)), ref _ic206[185]);
SetC(B_37, "shake", Arr(((V)("Shake dry")), ((V)("Wet-dog shake from head to tail, then fluffy.")), Call(Fn((V _arrowThis914, int _argc908, V _a910, V _a911, V _a912, V _a913, V[] _rest909) => {
MC[] _mc916 = _mc;
V t_915 = default;
t_915 = Call(TL_13, V.Undef);
Invoke(InvokeC(t_915, "to", ref _mc916[286], ((V)(400D)), Lit(ref _sh[233], _ln[233], ((V)(0.1)), ((V)(0.6)), ((V)(6D)), ((V)(6D))), ((V)("io"))), "em", ((V)(1300D)), ((V)(70D)), ((V)("splash")), ((V)("body")), ((V)(2D)));
InvokeC(InvokeC(Invoke(InvokeC(Invoke(t_915, "osc", ((V)(1300D)), ((V)(9D)), Lit(ref _sh[238], _ln[238], ((V)(26D)), ((V)((-8D))), ((V)(1D)), ((V)(0.2))), Lit(ref _sh[239], _ln[239], ((V)((-26D))), ((V)(8D))), ((V)("io"))), "to", ref _mc916[287], ((V)(250D)), Lit(ref _sh[237], _ln[237], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-0.06))), ((V)(0.6))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(2D)), Lit(ref _sh[235], _ln[235], ((V)(5D)), ((V)(0.6)), ((V)((-0.3)))), Lit(ref _sh[236], _ln[236], ((V)((-5D))), ((V)((-0.6))), ((V)(0.3))), ((V)("s"))), "to", ref _mc916[288], ((V)(300D)), Lit(ref _sh[234], _ln[234], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))), "rest", ref _mc916[289], ((V)(450D)));
return InvokeC(t_915, "done", ref _mc916[290]);
return default;
}, 0, "", true), V.Undef)), ref _ic206[186]);
SetC(B_37, "ears", Arr(((V)("Clean the ears")), ((V)("Tilts her head, rubs each ear, ear flicks.")), Call(Fn((V _arrowThis923, int _argc917, V _a919, V _a920, V _a921, V _a922, V[] _rest918) => {
MC[] _mc936 = _mc;
V t_924 = default;
t_924 = Call(TL_13, V.Undef);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc936[293], Fn((V _arrowThis932, int _argc925, V s_931, V _a928, V _a929, V _a930, V[] _rest926) => {
MC[] _mc935 = _mc;
IC[] _ic934 = _ic;
V k_933 = default;
k_933 = Call(S_14, V.Undef, s_931);
InvokeC(Invoke(InvokeC(t_924, "to", ref _mc935[291], ((V)(400D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, s_931, ((V)((-6D))), ((V)((-26D)))), NewObj(5).PutK(GetC(k_933, "arm", ref _ic934[196]), ((V)(35D))).Put("htilt", ((V)((ToNum(s_931) * 12D)))).Put("lean", ((V)((ToNum(s_931) * 1.5)))).PutK(GetC(k_933, "wink", ref _ic934[197]), ((V)(1D))).Put("tongue", ((V)(0.3))).V), ((V)("io"))), "osc", ((V)(1400D)), ((V)(4D)), NewObj(2).PutK(GetC(k_933, "hy", ref _ic934[192]), ((V)((-30D)))).PutK(GetC(k_933, "ear", ref _ic934[193]), ((V)(10D))).V, NewObj(2).PutK(GetC(k_933, "hy", ref _ic934[194]), ((V)((-24D)))).PutK(GetC(k_933, "ear", ref _ic934[195]), ((V)((-6D)))).V, ((V)("s"))), "to", ref _mc935[292], ((V)(300D)), NewObj(8).PutK(GetC(k_933, "hx", ref _ic934[187]), ((V)(0D))).PutK(GetC(k_933, "hy", ref _ic934[188]), ((V)(0D))).PutK(GetC(k_933, "arm", ref _ic934[189]), ((V)(0D))).Put("htilt", ((V)(0D))).Put("lean", ((V)(0D))).PutK(GetC(k_933, "wink", ref _ic934[190]), ((V)(0D))).PutK(GetC(k_933, "ear", ref _ic934[191]), ((V)(0D))).Put("tongue", ((V)(0D))).V, ((V)("io")));
return default;
}, 1, "", true));
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(t_924, "osc", ((V)(700D)), ((V)(3D)), Lit(ref _sh[241], _ln[241], ((V)(0.35)), ((V)((-5D)))), Lit(ref _sh[242], _ln[242], ((V)((-0.35))), ((V)(5D))), ((V)("io"))), "e", ref _mc936[294], ((V)("emit")), ((V)("drop")), ((V)("earL")), ((V)(3D))), "e", ref _mc936[295], ((V)("emit")), ((V)("drop")), ((V)("earR")), ((V)(3D))), "to", ref _mc936[296], ((V)(250D)), Lit(ref _sh[240], _ln[240], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.8)))), "rest", ref _mc936[297], ((V)(450D)));
return InvokeC(t_924, "done", ref _mc936[298]);
return default;
}, 0, "", true), V.Undef)), ref _ic206[198]);
SetC(B_37, "soak", Arr(((V)("Relax and soak")), ((V)("Leans back, eyes closed, slow happy breaths.")), Call(Fn((V _arrowThis943, int _argc937, V _a939, V _a940, V _a941, V _a942, V[] _rest938) => {
MC[] _mc947 = _mc;
IC[] _ic948 = _ic;
V t_944 = default;
V a_945 = default;
V b_946 = default;
t_944 = Call(TL_13, V.Undef);
Invoke(InvokeC(t_944, "to", ref _mc947[299], ((V)(700D)), Lit(ref _sh[243], _ln[243], ((V)(0.35)), ((V)((-1.2))), ((V)(1D)), ((V)(0.6)), ((V)(35D)), ((V)(35D)), ((V)(0.05)), ((V)(6D)), ((V)(6D))), ((V)("io"))), "em", ((V)(6000D)), ((V)(420D)), ((V)("steam")), ((V)("body")), ((V)(1D)));
a_945 = GetC(t_944, "t", ref _ic948[199]);
Invoke(t_944, "osc", ((V)(4800D)), ((V)(2D)), Lit(ref _sh[244], _ln[244], ((V)((-0.03))), ((V)(0.42))), Lit(ref _sh[245], _ln[245], ((V)(0.06)), ((V)(0.32))), ((V)("s")));
b_946 = GetC(t_944, "t", ref _ic948[200]);
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_944, "at", ref _mc947[300], Add(a_945, ((V)(1200D)))), "osc", ((V)(1600D)), ((V)(4D)), Lit(ref _sh[248], _ln[248], ((V)(1.5)), ((V)(0D))), Lit(ref _sh[249], _ln[249], ((V)(0D)), ((V)(1.5))), ((V)("s"))), "at", ref _mc947[301], Add(a_945, ((V)(3000D)))), "to", ref _mc947[302], ((V)(400D)), Lit(ref _sh[247], _ln[247], ((V)(0.3)), ((V)(0.7))), ((V)("io"))), "to", ref _mc947[303], ((V)(600D)), Lit(ref _sh[246], _ln[246], ((V)(0D)), ((V)(1D))), ((V)("io"))), "at", ref _mc947[304], b_946);
InvokeC(InvokeC(InvokeC(t_944, "to", ref _mc947[305], ((V)(500D)), Lit(ref _sh[250], _ln[250], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.8))), ((V)("io"))), "e", ref _mc947[306], ((V)("blink"))), "rest", ref _mc947[307], ((V)(450D)));
return InvokeC(t_944, "done", ref _mc947[308]);
return default;
}, 0, "", true), V.Undef)), ref _ic206[201]);
SetC(GetC(R_8, "PRE", ref _ic206[202]), "steamBig", Lit(ref _sh[251], _ln[251], ((V)(1D)), ((V)(16D)), ((V)((-9D))), ((V)((-3D))), ((V)(1700D)), Arr(((V)(3D)), ((V)(5.5))), Arr(((V)("#ffffff"))), ((V)("puff"))), ref _ic206[203]);
fxs_38 = Fn((V _arrowThis956, int _argc949, V _a951, V _a952, V _a953, V _a954, V[] _rest950) => {
V f_955 = default;
f_955 = RestArgs(0, _argc949, _a951, _a952, _a953, _a954, _rest950);
return Fn((V _arrowThis965, int _argc957, V I_963, V t_964, V _a961, V _a962, V[] _rest958) => {
MC[] _mc975 = _mc;
IC[] _ic974 = _ic;
return InvokeC(InvokeC(InvokeC(f_955, "filter", ref _mc975[309], GV("Boolean", ref _ic974[204])), "map", ref _mc975[310], Fn((V _arrowThis973, int _argc966, V g_972, V _a969, V _a970, V _a971, V[] _rest967) => {
return Call(g_972, V.Undef, I_963, t_964);
}, 1, "", true)), "join", ref _mc975[311], ((V)("")));
}, 2, "", true);
}, 1, "", true);
SOAP_39 = Arr(Arr(((V)("head")), ((V)((-13D))), ((V)(7D)), ((V)(4.2))), Arr(((V)("body")), ((V)((-17D))), ((V)((-2D))), ((V)(4.4))), Arr(((V)("belly")), ((V)(4D)), ((V)(1D)), ((V)(3.6))), Arr(((V)("head")), ((V)(6D)), ((V)(1D)), ((V)(4.6))), Arr(((V)("sideR")), ((V)(1D)), ((V)((-3D))), ((V)(3.8))), Arr(((V)("body")), ((V)(12D)), ((V)(6D)), ((V)(3.8))), Arr(((V)("earL")), ((V)(1D)), ((V)(3D)), ((V)(2.6))), Arr(((V)("sideL")), ((V)((-1D))), ((V)(2D)), ((V)(3.6))), Arr(((V)("head")), ((V)((-4D))), ((V)(2D)), ((V)(4D))), Arr(((V)("body")), ((V)((-8D))), ((V)(7D)), ((V)(3.4))), Arr(((V)("earR")), ((V)((-1D))), ((V)(3D)), ((V)(2.6))), Arr(((V)("body")), ((V)(18D)), ((V)((-4D))), ((V)(3.6))), Arr(((V)("head")), ((V)(14D)), ((V)(8D)), ((V)(3.6))), Arr(((V)("belly")), ((V)((-6D))), ((V)(3D)), ((V)(3.2))), Arr(((V)("body")), ((V)(0D)), ((V)((-6D))), ((V)(3D))), Arr(((V)("sideL")), ((V)(2D)), ((V)((-6D))), ((V)(3D))), Arr(((V)("sideR")), ((V)((-2D))), ((V)(4D)), ((V)(3.2))), Arr(((V)("head")), ((V)(0D)), ((V)(8D)), ((V)(3D))), Arr(((V)("footL")), ((V)(0D)), ((V)((-2D))), ((V)(2.6))), Arr(((V)("footR")), ((V)(0D)), ((V)((-2D))), ((V)(2.6))));
soapFx_40 = Fn((V _arrowThis987, int _argc976, V n_982, V a_983, V f_984, V r_985, V[] _rest977) => {
V rd_986 = default;
rd_986 = (_argc976 > 4 ? _rest977[0] : V.Undef);
return Fn((V _arrowThis996, int _argc988, V I_994, V t_995, V _a992, V _a993, V[] _rest989) => {
IC[] _ic999 = _ic;
V W_997 = default;
JsStrBuf h_998 = null;
W_997 = GetC(I_994, "W", ref _ic999[205]);
if (!(Truthy(GetC(W_997, "body", ref _ic999[206])))) {
return ((V)(""));
}
h_998 = JsStrBuf.Local("");
n_982 = ((V)(Min(ToNum(n_982), ToNum(GetLen(SOAP_39)))));
{
double i_1000 = 0;
i_1000 = 0D;
while (true) {
if (!(Lt(((V)(i_1000)), n_982))) break;
V w_1002 = default;
V dx_1003 = default;
V dy_1004 = default;
V rr_1005 = default;
V p_1006 = default;
double g_1007 = 0;
V x_1008 = default;
V y_1009 = default;
double wb_1010 = 0;
double R0_1011 = 0;
{ V _t1012 = GetIdx(SOAP_39, i_1000);
{ V _t1013 = ListOf(_t1012);
{ V _t1014 = GetIdx(_t1013, 0D);
w_1002 = _t1014; }
{ V _t1015 = GetIdx(_t1013, 1D);
dx_1003 = _t1015; }
{ V _t1016 = GetIdx(_t1013, 2D);
dy_1004 = _t1016; }
{ V _t1017 = GetIdx(_t1013, 3D);
rr_1005 = _t1017; }
} }
p_1006 = GetK(W_997, w_1002);
if (!(Truthy(p_1006))) {
goto _cont1001;
}
g_1007 = (ToNum(Call(SM_11, V.Undef, ((V)((((ToNum(t_995) - ToNum(a_983)) - ((i_1000 * (ToNum(f_984) - ToNum(a_983))) / ToNum(n_982))) / 260D))))) * (1D - ToNum(Call(SM_11, V.Undef, ((V)((((ToNum(t_995) - ToNum(r_985)) - ((i_1000 % 5D) * 60D)) / ToNum((rd_986 is var _t1018 && Truthy(_t1018) ? _t1018 : ((V)(450D)))))))))));
if ((g_1007 <= 0.01)) {
goto _cont1001;
}
x_1008 = Add(GetI(p_1006, 0), dx_1003);
y_1009 = Add(GetI(p_1006, 1), dy_1004);
wb_1010 = (FdLibm.Sin(((ToNum(t_995) / 340D) + (i_1000 * 1.7))) * 0.35);
R0_1011 = ((ToNum(rr_1005) * (0.4 + (0.6 * g_1007))) + wb_1010);
h_998.S("<g opacity=\"").V(Call(r2_10, V.Undef, ((V)(g_1007)))).S("\"><circle cx=\"").V(Call(r2_10, V.Undef, x_1008)).S("\" cy=\"").V(Call(r2_10, V.Undef, y_1009)).S("\" r=\"").V(Call(r2_10, V.Undef, ((V)(R0_1011)))).S("\" fill=\"#ffffff\" stroke=\"#cfeefc\" stroke-width=\"0.55\"/><circle cx=\"").V(Call(r2_10, V.Undef, Add(x_1008, ((V)((R0_1011 * 0.85)))))).S("\" cy=\"").V(Call(r2_10, V.Undef, Add(y_1009, ((V)((R0_1011 * 0.35)))))).S("\" r=\"").V(Call(r2_10, V.Undef, ((V)((R0_1011 * 0.55))))).S("\" fill=\"#ffffff\" stroke=\"#cfeefc\" stroke-width=\"0.45\"/><circle cx=\"").V(Call(r2_10, V.Undef, ((V)((ToNum(x_1008) - (R0_1011 * 0.75)))))).S("\" cy=\"").V(Call(r2_10, V.Undef, Add(y_1009, ((V)((R0_1011 * 0.45)))))).S("\" r=\"").V(Call(r2_10, V.Undef, ((V)((R0_1011 * 0.45))))).S("\" fill=\"#ffffff\" stroke=\"#cfeefc\" stroke-width=\"0.45\"/><circle cx=\"").V(Call(r2_10, V.Undef, ((V)((ToNum(x_1008) - (R0_1011 * 0.3)))))).S("\" cy=\"").V(Call(r2_10, V.Undef, ((V)((ToNum(y_1009) - (R0_1011 * 0.35)))))).S("\" r=\"").V(Call(r2_10, V.Undef, ((V)((R0_1011 * 0.22))))).S("\" fill=\"#e6f7ff\"/></g>");
_cont1001: ;
i_1000++;
}
}
return ((V)(h_998.Str));
return default;
}, 2, "", true);
}, 5, "", true);
MINI_41 = Fn((V _arrowThis1027, int _argc1019, V s_1025, V fl_1026, V _a1023, V _a1024, V[] _rest1020) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_10, V.Undef, s_1025)).S(")").S((Truthy(fl_1026) ? " scale(-1 1)" : "")).S("\">").V(DUCK_33).S("</g>").End()));
}, 2, "", true);
SetIdx(GetC(B_37, "duck", ref _ic206[207]), 1D, ((V)("A whole flock of ducks bobs around her; she squeezes one, it squeaks, one hops onto her head.")));
SetC(GetI(GetC(B_37, "duck", ref _ic206[211]), 2), "fx", Fn((V _arrowThis1036, int _argc1028, V I_1034, V t_1035, V _a1032, V _a1033, V[] _rest1029) => {
MC[] _mc1059 = _mc;
IC[] _ic1060 = _ic;
JsStrBuf h_1037 = null;
V hd_1038 = default;
V u_1039 = default;
double up_1040 = 0;
h_1037 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)(16D)), ((V)(0.62)), ((V)(0D))), Arr(((V)(30D)), ((V)(0.5)), ((V)(1D))), Arr(((V)(72D)), ((V)(0.55)), ((V)(1D))), Arr(((V)(86D)), ((V)(0.66)), ((V)(0D))), Arr(((V)(50D)), ((V)(0.45)), ((V)(0D)))), "forEach", ref _mc1059[312], Fn((V _arrowThis1055, int _argc1041, V _a1043, V i_1047, V _a1045, V _a1046, V[] _rest1042) => {
V x_1056 = default;
double y_1057 = 0;
V sp_1058 = default;
V x0_1050 = default;
V sc_1052 = default;
V fl_1054 = default;
{ V _t1048 = ListOf(_a1043);
{ V _t1049 = GetIdx(_t1048, 0D);
x0_1050 = _t1049; }
{ V _t1051 = GetIdx(_t1048, 1D);
sc_1052 = _t1051; }
{ V _t1053 = GetIdx(_t1048, 2D);
fl_1054 = _t1053; }
}
x_1056 = Add(x0_1050, ((V)((FdLibm.Sin(((ToNum(t_1035) / 900D) + (ToNum(i_1047) * 2D))) * 3D))));
y_1057 = ((92D + (FdLibm.Sin(ToNum(Add(((V)((ToNum(t_1035) / 380D))), i_1047))) * 0.8)) - (SEqN(i_1047, 4D) ? 4D : 0D));
sp_1058 = Call(SM_11, V.Undef, ((V)(((ToNum(t_1035) - (ToNum(i_1047) * 160D)) / 300D))));
h_1037.S("<g transform=\"translate(").V(Call(r2_10, V.Undef, x_1056)).S(" ").V(Call(r2_10, V.Undef, ((V)(y_1057)))).S(") rotate(").V(Call(r2_10, V.Undef, ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_1035) / 420D))), i_1047))) * 8D))))).S(") scale(").V(Call(r2_10, V.Undef, sp_1058)).S(")\">").V(Call(MINI_41, V.Undef, sc_1052, fl_1054)).S("</g>");
return default;
}, 2, "", true));
hd_1038 = GetC(GetC(I_1034, "W", ref _ic1060[208]), "head", ref _ic1060[209]);
u_1039 = Call(SM_11, V.Undef, ((V)(((ToNum(t_1035) - 3600D) / 380D))));
up_1040 = (FdLibm.Sin((System.Math.PI * Min(1D, Max(0D, ((ToNum(t_1035) - 3600D) / 380D))))) * 8D);
if (Truthy(((hd_1038 is var _t1061 && !Truthy(_t1061) ? _t1061 : (GtN(t_1035, 3600D) ? V.True : V.False)) is var _t1062 && !Truthy(_t1062) ? _t1062 : (LtN(t_1035, (Truthy(GetC(I_1034, "cur", ref _ic1060[210])) ? 1000000000D : 1000000000D)) ? V.True : V.False)))) {
h_1037.S("<g transform=\"translate(").V(Call(r2_10, V.Undef, Add(Add(GetI(hd_1038, 0), ((V)(2D))), ((V)(((1D - ToNum(u_1039)) * 26D)))))).S(" ").V(Call(r2_10, V.Undef, ((V)((((ToNum(GetI(hd_1038, 1)) - 3D) - up_1040) + ((1D - ToNum(u_1039)) * 60D)))))).S(") rotate(").V(Call(r2_10, V.Undef, ((V)((FdLibm.Sin((ToNum(t_1035) / 300D)) * 6D))))).S(")\">").V(Call(MINI_41, V.Undef, ((V)(0.6)), ((V)(0D)))).S("</g>");
}
return ((V)(h_1037.Str));
return default;
}, 2, "", true), ref _ic206[212]);
SetC(GetI(GetC(B_37, "duck", ref _ic206[215]), 2), "emit", InvokeC((GetC(GetI(GetC(B_37, "duck", ref _ic206[213]), 2), "emit", ref _ic206[214]) is var _t1063 && Truthy(_t1063) ? _t1063 : Arr()), "concat", ref _mc249[313], Arr(Arr(((V)(3700D)), ((V)(4200D)), ((V)(999D)), ((V)("spark")), ((V)("head")), ((V)(3D))))), ref _ic206[216]);
SetC(B_37, "mask", Arr(((V)("Face mask")), ((V)("Pats on a green mask, cucumber slices on her eyes, relaxes, wipes it off fresh.")), Call(Fn((V _arrowThis1070, int _argc1064, V _a1066, V _a1067, V _a1068, V _a1069, V[] _rest1065) => {
MC[] _mc1074 = _mc;
IC[] _ic1075 = _ic;
V t_1071 = default;
V a_1072 = default;
V b_1073 = default;
t_1071 = Call(TL_13, V.Undef);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_1071, "to", ref _mc1074[314], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(3D)), ((V)((-17D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(3D)), ((V)((-17D)))), Lit(ref _sh[256], _ln[256], ((V)(0.5)), ((V)(0.4)))), ((V)("io"))), "e", ref _mc1074[315], ((V)("mask"))), "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[254], _ln[254], ((V)((-19D))), ((V)((-15D))), ((V)(0.03))), Lit(ref _sh[255], _ln[255], ((V)((-15D))), ((V)((-19D))), ((V)(0D))), ((V)("s"))), "to", ref _mc1074[316], ((V)(400D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)((-27D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[253], _ln[253], ((V)(1D)))), ((V)("io"))), "e", ref _mc1074[317], ((V)("cuke"))), "to", ref _mc1074[318], ((V)(350D)), Lit(ref _sh[252], _ln[252], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)((-1D))), ((V)(30D)), ((V)(30D)), ((V)(0.7)), ((V)(6D)), ((V)(6D))), ((V)("io")));
a_1072 = GetC(t_1071, "t", ref _ic1075[217]);
Invoke(t_1071, "osc", ((V)(3000D)), ((V)(2D)), Lit(ref _sh[257], _ln[257], ((V)((-0.02))), ((V)(0.36))), Lit(ref _sh[258], _ln[258], ((V)(0.05)), ((V)(0.28))), ((V)("s")));
b_1073 = GetC(t_1071, "t", ref _ic1075[218]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1071, "at", ref _mc1074[319], Add(a_1072, ((V)(600D)))), "e", ref _mc1074[320], ((V)("emit")), ((V)("note")), ((V)("mouth"))), "at", ref _mc1074[321], Add(a_1072, ((V)(1800D)))), "e", ref _mc1074[322], ((V)("emit")), ((V)("note")), ((V)("mouth"))), "at", ref _mc1074[323], b_1073);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(t_1071, "to", ref _mc1074[324], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)((-27D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[267], _ln[267], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "e", ref _mc1074[325], ((V)("cukeoff"))), "to", ref _mc1074[326], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(3D)), ((V)((-17D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(3D)), ((V)((-17D)))), Lit(ref _sh[266], _ln[266], ((V)(0.6)))), ((V)("io"))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[264], _ln[264], ((V)(6D)), ((V)((-6D))), ((V)((-19D))), ((V)((-19D)))), Lit(ref _sh[265], _ln[265], ((V)(2D)), ((V)((-2D))), ((V)((-15D))), ((V)((-15D)))), ((V)("s"))), "e", ref _mc1074[327], ((V)("maskoff"))), "to", ref _mc1074[328], ((V)(300D)), Lit(ref _sh[263], _ln[263], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc1074[329], ((V)("emit")), ((V)("spark")), ((V)("eyeL")), ((V)(4D))), "e", ref _mc1074[330], ((V)("emit")), ((V)("spark")), ((V)("eyeR")), ((V)(4D))), "to", ref _mc1074[331], ((V)(250D)), Lit(ref _sh[262], _ln[262], ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.1)))), "to", ref _mc1074[332], ((V)(220D)), Lit(ref _sh[261], _ln[261], ((V)((-0.1))), ((V)(6D))), ((V)("o"))), "to", ref _mc1074[333], ((V)(240D)), Lit(ref _sh[260], _ln[260], ((V)(0D)), ((V)(0.15))), ((V)("i"))), "to", ref _mc1074[334], ((V)(200D)), Lit(ref _sh[259], _ln[259], ((V)(0D)))), "rest", ref _mc1074[335], ((V)(450D)));
return InvokeC(t_1071, "done", ref _mc1074[338], Lit(ref _sh[268], _ln[268], Fn((V _arrowThis1084, int _argc1076, V I_1082, V tt_1083, V _a1080, V _a1081, V[] _rest1077) => {
MC[] _mc1099 = _mc;
IC[] _ic1098 = _ic;
V c_1085 = default;
V W_1086 = default;
V now_1087 = default;
double ma_1088 = 0;
V eL_1089 = default;
V eR_1090 = default;
V m_1091 = default;
double cx_1092 = 0;
double cy_1093 = 0;
double w_1094 = 0;
double ang_1095 = 0;
V id_1096 = default;
JsStrBuf h_1097 = null;
c_1085 = GetC(I_1082, "ctT", ref _ic1098[219]);
W_1086 = GetC(I_1082, "W", ref _ic1098[220]);
if ((!(Truthy(GetC(c_1085, "mask", ref _ic1098[221]))) || !(Truthy(GetC(W_1086, "eyeL", ref _ic1098[222]))))) {
return ((V)(""));
}
now_1087 = InvokeC(GV("performance", ref _ic1098[223]), "now", ref _mc1099[336]);
ma_1088 = (ToNum(Call(SM_11, V.Undef, ((V)(((ToNum(now_1087) - ToNum(GetC(c_1085, "mask", ref _ic1098[224]))) / 900D))))) * (Truthy(GetC(c_1085, "maskoff", ref _ic1098[226])) ? (1D - ToNum(Call(SM_11, V.Undef, ((V)(((ToNum(now_1087) - ToNum(GetC(c_1085, "maskoff", ref _ic1098[225]))) / 500D)))))) : 1D));
eL_1089 = GetC(W_1086, "eyeL", ref _ic1098[227]);
eR_1090 = GetC(W_1086, "eyeR", ref _ic1098[228]);
m_1091 = GetC(W_1086, "mouth", ref _ic1098[229]);
cx_1092 = (ToNum(Add(GetI(eL_1089, 0), GetI(eR_1090, 0))) / 2D);
cy_1093 = ((ToNum(Add(GetI(eL_1089, 1), GetI(eR_1090, 1))) / 2D) + 3D);
w_1094 = Max(6D, (ToNum(GetI(eR_1090, 0)) - ToNum(GetI(eL_1089, 0))));
ang_1095 = ((FdLibm.Atan2((ToNum(GetI(eR_1090, 1)) - ToNum(GetI(eL_1089, 1))), (ToNum(GetI(eR_1090, 0)) - ToNum(GetI(eL_1089, 0)))) * 180D) / System.Math.PI);
id_1096 = ((V)(JsStrBuf.Begin().S("mk").V(GetC(I_1082, "u", ref _ic1098[230])).End()));
h_1097 = new JsStrBuf("");
if ((ma_1088 > 0.01)) {
h_1097.S("<mask id=\"").V(id_1096).S("\" maskUnits=\"userSpaceOnUse\" x=\"0\" y=\"0\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"#fff\"/><ellipse cx=\"").V(Call(r2_10, V.Undef, GetI(eL_1089, 0))).S("\" cy=\"").V(Call(r2_10, V.Undef, GetI(eL_1089, 1))).S("\" rx=\"4.6\" ry=\"4.6\" fill=\"#000\"/><ellipse cx=\"").V(Call(r2_10, V.Undef, GetI(eR_1090, 0))).S("\" cy=\"").V(Call(r2_10, V.Undef, GetI(eR_1090, 1))).S("\" rx=\"4.6\" ry=\"4.6\" fill=\"#000\"/><ellipse cx=\"").V(Call(r2_10, V.Undef, GetI(m_1091, 0))).S("\" cy=\"").V(Call(r2_10, V.Undef, Add(GetI(m_1091, 1), ((V)(0.5))))).S("\" rx=\"3.6\" ry=\"2.2\" fill=\"#000\"/></mask>").S("<g mask=\"url(#").V(id_1096).S(")\" opacity=\"").V(Call(r2_10, V.Undef, ((V)((ma_1088 * 0.92))))).S("\"><ellipse cx=\"").V(Call(r2_10, V.Undef, ((V)(cx_1092)))).S("\" cy=\"").V(Call(r2_10, V.Undef, ((V)(cy_1093)))).S("\" rx=\"").V(Call(r2_10, V.Undef, ((V)((w_1094 * 1.12))))).S("\" ry=\"").V(Call(r2_10, V.Undef, ((V)((w_1094 * 0.86))))).S("\" transform=\"rotate(").V(Call(r2_10, V.Undef, ((V)(ang_1095)))).S(" ").V(Call(r2_10, V.Undef, ((V)(cx_1092)))).S(" ").V(Call(r2_10, V.Undef, ((V)(cy_1093)))).S(")\" fill=\"#9fd67a\"/><circle cx=\"").V(Call(r2_10, V.Undef, ((V)((cx_1092 - (w_1094 * 0.6)))))).S("\" cy=\"").V(Call(r2_10, V.Undef, ((V)((cy_1093 + 3D))))).S("\" r=\"1\" fill=\"#c4eaa6\"/><circle cx=\"").V(Call(r2_10, V.Undef, ((V)((cx_1092 + (w_1094 * 0.5)))))).S("\" cy=\"").V(Call(r2_10, V.Undef, ((V)((cy_1093 - 4D))))).S("\" r=\"0.8\" fill=\"#c4eaa6\"/><circle cx=\"").V(Call(r2_10, V.Undef, ((V)((cx_1092 + (w_1094 * 0.2)))))).S("\" cy=\"").V(Call(r2_10, V.Undef, ((V)((cy_1093 + 6D))))).S("\" r=\"0.7\" fill=\"#c4eaa6\"/></g>");
}
if (Truthy((GetC(c_1085, "cuke", ref _ic1098[231]) is var _t1101 && !Truthy(_t1101) ? _t1101 : (!(Truthy((GetC(c_1085, "cukeoff", ref _ic1098[232]) is var _t1100 && !Truthy(_t1100) ? _t1100 : (((ToNum(now_1087) - ToNum(GetC(c_1085, "cukeoff", ref _ic1098[233]))) > 250D) ? V.True : V.False)))) ? V.True : V.False)))) {
double k_1102 = 0;
k_1102 = (ToNum(Call(SM_11, V.Undef, ((V)(((ToNum(now_1087) - ToNum(GetC(c_1085, "cuke", ref _ic1098[234]))) / 200D))))) * (Truthy(GetC(c_1085, "cukeoff", ref _ic1098[236])) ? (1D - ToNum(Call(SM_11, V.Undef, ((V)(((ToNum(now_1087) - ToNum(GetC(c_1085, "cukeoff", ref _ic1098[235]))) / 250D)))))) : 1D));
InvokeC(Arr(eL_1089, eR_1090), "forEach", ref _mc1099[337], Fn((V _arrowThis1110, int _argc1103, V e_1109, V _a1106, V _a1107, V _a1108, V[] _rest1104) => {
h_1097.S("<g transform=\"translate(").V(Call(r2_10, V.Undef, GetI(e_1109, 0))).S(" ").V(Call(r2_10, V.Undef, GetI(e_1109, 1))).S(") scale(").V(Call(r2_10, V.Undef, ((V)(k_1102)))).S(")\"><circle r=\"5\" fill=\"#5fae4a\"/><circle r=\"4.2\" fill=\"#c8ef9a\"/><circle r=\"1.2\" fill=\"#e8ffd0\"/><path d=\"M0 -3.4 L0 -1.6 M0 1.6 L0 3.4 M-3.4 0 L-1.6 0 M1.6 0 L3.4 0\" stroke=\"#a6dc78\" stroke-width=\"0.5\"/></g>");
return default;
}, 1, "", true));
}
return ((V)(h_1097.Str));
return default;
}, 2, "prop", true)));
return default;
}, 0, "", true), V.Undef)), ref _ic206[237]);
SetC(B_37, "sauna", Arr(((V)("Sauna")), ((V)("Towel on her head, steam all around, gets rosy and sweaty, fans herself, phew.")), Call(Fn((V _arrowThis1117, int _argc1111, V _a1113, V _a1114, V _a1115, V _a1116, V[] _rest1112) => {
MC[] _mc1120 = _mc;
IC[] _ic1121 = _ic;
V t_1118 = default;
V a_1119 = default;
t_1118 = Call(TL_13, V.Undef);
Invoke(Invoke(InvokeC(t_1118, "to", ref _mc1120[339], ((V)(600D)), Lit(ref _sh[269], _ln[269], ((V)(1D)), ((V)(0.6)), ((V)(0.4)), ((V)(0.06)), ((V)(10D)), ((V)(10D)), ((V)(20D)), ((V)(20D)), ((V)(0.25))), ((V)("io"))), "em", ((V)(7200D)), ((V)(160D)), ((V)("steamBig")), ((V)("body")), ((V)(1D))), "em", ((V)(7200D)), ((V)(300D)), ((V)("steam")), ((V)("head")), ((V)(1D)));
a_1119 = GetC(t_1118, "t", ref _ic1121[238]);
Invoke(t_1118, "osc", ((V)(2400D)), ((V)(1D)), Lit(ref _sh[270], _ln[270], ((V)(0.02)), ((V)(0.5)), ((V)(0.6))), Lit(ref _sh[271], _ln[271], ((V)(0.08)), ((V)(0.6)), ((V)(0.5))), ((V)("s")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1118, "at", ref _mc1120[340], Add(a_1119, ((V)(900D)))), "e", ref _mc1120[341], ((V)("emit")), ((V)("sweat")), Arr(((V)(37D)), ((V)(30D)))), "at", ref _mc1120[342], Add(a_1119, ((V)(1700D)))), "e", ref _mc1120[343], ((V)("emit")), ((V)("sweat")), Arr(((V)(64D)), ((V)(32D)))), "at", ref _mc1120[344], Add(a_1119, ((V)(2400D))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_1118, "to", ref _mc1120[345], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(12D)), ((V)((-16D)))), Lit(ref _sh[284], _ln[284], ((V)(0.75)), ((V)(0.6)), ((V)(0.3)), ((V)(0.2)), ((V)(0.5)))), ((V)("io"))), "osc", ((V)(1500D)), ((V)(6D)), Lit(ref _sh[282], _ln[282], ((V)((-16D)))), Lit(ref _sh[283], _ln[283], ((V)((-9D)))), ((V)("io"))), "e", ref _mc1120[346], ((V)("emit")), ((V)("sweat")), Arr(((V)(40D)), ((V)(28D)))), "e", ref _mc1120[347], ((V)("emit")), ((V)("sweat")), Arr(((V)(61D)), ((V)(29D)))), "to", ref _mc1120[348], ((V)(300D)), Lit(ref _sh[281], _ln[281], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1120[349], ((V)(300D)), Lit(ref _sh[280], _ln[280], ((V)(60D)), ((V)(0.04))), ((V)("io"))), "to", ref _mc1120[350], ((V)(150D)), Lit(ref _sh[279], _ln[279], ((V)((-10D)))), ((V)("o"))), "e", ref _mc1120[351], ((V)("emit")), ((V)("steamBig")), Arr(((V)(70D)), ((V)(88D))), ((V)(6D))), "e", ref _mc1120[352], ((V)("emit")), ((V)("steamBig")), Arr(((V)(30D)), ((V)(88D))), ((V)(6D))), "to", ref _mc1120[353], ((V)(300D)), Lit(ref _sh[278], _ln[278], ((V)(0.6)), ((V)(0D)), ((V)(0.9))), ((V)("io"))), "wait", ref _mc1120[354], ((V)(500D))), "to", ref _mc1120[355], ((V)(400D)), Lit(ref _sh[277], _ln[277], ((V)(0.12)), ((V)(22D)), ((V)(22D)), ((V)(1D)), ((V)(0.55)), ((V)(0.95))), ((V)("io"))), "to", ref _mc1120[356], ((V)(400D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)((-4D))), ((V)((-30D)))), Lit(ref _sh[276], _ln[276], ((V)(30D)), ((V)(0D)))), ((V)("io"))), "to", ref _mc1120[357], ((V)(450D)), Lit(ref _sh[275], _ln[275], ((V)(6D)), ((V)((-26D)))), ((V)("io"))), "e", ref _mc1120[358], ((V)("emit")), ((V)("sweat")), Arr(((V)(72D)), ((V)(30D)))), "to", ref _mc1120[359], ((V)(300D)), Lit(ref _sh[274], _ln[274], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.35)), ((V)((-0.04)))), ((V)("io"))), "to", ref _mc1120[360], ((V)(300D)), Lit(ref _sh[273], _ln[273], ((V)(0D)), ((V)(0.05)))), "to", ref _mc1120[361], ((V)(500D)), Lit(ref _sh[272], _ln[272], ((V)(0.3)))), "rest", ref _mc1120[362], ((V)(500D)));
return InvokeC(t_1118, "done", ref _mc1120[363], Lit(ref _sh[285], _ln[285], Fn((V _arrowThis1130, int _argc1122, V I_1128, V tt_1129, V _a1126, V _a1127, V[] _rest1123) => {
IC[] _ic1133 = _ic;
V hd_1131 = default;
V k_1132 = default;
hd_1131 = GetC(GetC(I_1128, "W", ref _ic1133[239]), "head", ref _ic1133[240]);
if (!(Truthy(hd_1131))) {
return ((V)(""));
}
k_1132 = Call(SM_11, V.Undef, ((V)((ToNum(tt_1129) / 300D))));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(r2_10, V.Undef, GetI(hd_1131, 0))).S(" ").V(Call(r2_10, V.Undef, Add(GetI(hd_1131, 1), ((V)(3D))))).S(") scale(").V(Call(r2_10, V.Undef, k_1132)).S(")\"><path d=\"M-17 6 Q-18 -6 0 -7 Q18 -6 17 6 Q8 2 0 3 Q-8 2 -17 6Z\" fill=\"#ffffff\" stroke=\"#e3d4f5\" stroke-width=\"0.6\"/><path d=\"M-12 1 Q0 -3 12 1 M-14 4 Q0 0 14 4\" stroke=\"#efe6fb\" stroke-width=\"0.8\" fill=\"none\"/><path d=\"M14 -1 Q22 -6 19 4 Q16 5 14 3Z\" fill=\"#ffffff\" stroke=\"#e3d4f5\" stroke-width=\"0.6\"/></g>").End()));
return default;
}, 2, "prop", true)));
return default;
}, 0, "", true), V.Undef)), ref _ic206[241]);
SOAPCFG_42 = Lit(ref _sh[286], _ln[286], Arr(((V)(18D)), ((V)(300D)), ((V)(2600D)), ((V)((-900D)))), Arr(((V)(14D)), ((V)(300D)), ((V)(3000D)), ((V)((-1500D)))), Arr(((V)(12D)), ((V)(200D)), ((V)(2200D)), ((V)((-1600D)))), Arr(((V)(18D)), ((V)(300D)), ((V)(2800D)), ((V)((-900D)))), Arr(((V)(10D)), ((V)(200D)), ((V)(2000D)), ((V)((-700D)))), Arr(((V)(12D)), ((V)(200D)), ((V)(2600D)), ((V)((-700D)))), Arr(((V)(9D)), ((V)(200D)), ((V)(2600D)), ((V)((-800D)))), Arr(((V)(20D)), ((V)(0D)), ((V)(1D)), ((V)(400D)), ((V)(1100D))), Arr(((V)(14D)), ((V)(200D)), ((V)(2600D)), ((V)((-1100D)))), Arr(((V)(8D)), ((V)(300D)), ((V)(2500D)), ((V)((-1000D)))));
InvokeC(Object_keys(B_37), "forEach", ref _mc249[364], Fn((V _arrowThis1141, int _argc1134, V k_1140, V _a1137, V _a1138, V _a1139, V[] _rest1135) => {
IC[] _ic1145 = _ic;
V st_1142 = default;
V c_1143 = default;
st_1142 = GetI(GetK(B_37, k_1140), 2);
c_1143 = GetK(SOAPCFG_42, k_1140);
if (Truthy(c_1143)) {
V r_1144 = default;
r_1144 = (LtN(GetI(c_1143, 3), 0D) ? Add(GetC(st_1142, "dur", ref _ic1145[242]), GetI(c_1143, 3)) : GetI(c_1143, 3));
SetC(st_1142, "fx", Call(fxs_38, V.Undef, GetC(st_1142, "fx", ref _ic1145[243]), Call(soapFx_40, V.Undef, GetI(c_1143, 0), GetI(c_1143, 1), GetI(c_1143, 2), r_1144, GetI(c_1143, 4))), ref _ic1145[244]);
}
SetK(ST_18, ((V)(JsStrBuf.Begin().S("bath_").V(k_1140).End())), st_1142);
return default;
}, 1, "", true));
SetC(ST_18, "poke_head", InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc249[365], ((V)(80D)), Lit(ref _sh[295], _ln[295], ((V)(0.26)), ((V)(1D)), ((V)(14D)), ((V)(14D)), ((V)((-0.3)))), ((V)("o"))), "to", ref _mc249[366], ((V)(160D)), Lit(ref _sh[294], _ln[294], ((V)((-0.1))), ((V)(0.1))), ((V)("o"))), "to", ref _mc249[367], ((V)(200D)), Lit(ref _sh[293], _ln[293], ((V)(0.04))), ((V)("io"))), "to", ref _mc249[368], ((V)(200D)), Lit(ref _sh[292], _ln[292], ((V)(0D)), ((V)(0D)), ((V)(0.5)), ((V)(0.35)), ((V)((-0.9))), ((V)(4D)), ((V)(4D))), ((V)("io"))), "to", ref _mc249[369], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)((-30D)))), Lit(ref _sh[291], _ln[291], ((V)(25D)))), ((V)("io"))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[289], _ln[289], ((V)((-4D))), ((V)(3D))), Lit(ref _sh[290], _ln[290], ((V)(4D)), ((V)((-3D)))), ((V)("s"))), "to", ref _mc249[370], ((V)(350D)), Lit(ref _sh[288], _ln[288], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.4)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "rest", ref _mc249[371], ((V)(350D))), "done", ref _mc249[372], Lit(ref _sh[287], _ln[287], Arr(((V)(50D)), ((V)(24D))))), ref _ic206[245]);
pokeEar_43 = Fn((V _arrowThis1153, int _argc1146, V s_1152, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
MC[] _mc1156 = _mc;
IC[] _ic1155 = _ic;
V k_1154 = default;
k_1154 = Call(S_14, V.Undef, s_1152);
return InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc1156[373], ((V)(70D)), NewObj(3).PutK(GetC(k_1154, "ear", ref _ic1155[251]), ((V)((-22D)))).PutK(GetC(k_1154, "wink", ref _ic1155[252]), ((V)(1D))).Put("htilt", ((V)((ToNum(s_1152) * 5D)))).V, ((V)("o"))), "to", ref _mc1156[374], ((V)(130D)), NewObj(1).PutK(GetC(k_1154, "ear", ref _ic1155[250]), ((V)(14D))).V, ((V)("o"))), "to", ref _mc1156[375], ((V)(130D)), NewObj(1).PutK(GetC(k_1154, "ear", ref _ic1155[249]), ((V)((-10D)))).V, ((V)("io"))), "to", ref _mc1156[376], ((V)(150D)), NewObj(1).PutK(GetC(k_1154, "ear", ref _ic1155[248]), ((V)(6D))).V, ((V)("io"))), "to", ref _mc1156[377], ((V)(150D)), NewObj(2).PutK(GetC(k_1154, "ear", ref _ic1155[246]), ((V)(0D))).PutK(GetC(k_1154, "wink", ref _ic1155[247]), ((V)(0D))).V, ((V)("io"))), "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[300], _ln[300], ((V)(0.3)), ((V)((-4D)))), Lit(ref _sh[301], _ln[301], ((V)((-0.3))), ((V)(4D))), ((V)("io"))), "to", ref _mc1156[378], ((V)(250D)), Lit(ref _sh[299], _ln[299], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.8))), ((V)("io"))), "osc", ref _mc1156[379], ((V)(500D)), ((V)(3D)), Lit(ref _sh[297], _ln[297], ((V)(0.05))), Lit(ref _sh[298], _ln[298], ((V)(0D)))), "rest", ref _mc1156[380], ((V)(350D))), "done", ref _mc1156[381], Lit(ref _sh[296], _ln[296], Arr(((V)((LtN(s_1152, 0D) ? 28D : 72D))), ((V)(16D)))));
return default;
}, 1, "", true);
SetC(ST_18, "poke_earL", Call(pokeEar_43, V.Undef, ((V)((-1D)))), ref _ic206[253]);
SetC(ST_18, "poke_earR", Call(pokeEar_43, V.Undef, ((V)(1D))), ref _ic206[254]);
SetC(ST_18, "poke_nose", InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc249[382], ((V)(250D)), Lit(ref _sh[314], _ln[314], ((V)(1D)), ((V)(0.7)), ((V)((-0.1))), ((V)(0.2))), ((V)("io"))), "wait", ref _mc249[383], ((V)(450D))), "to", ref _mc249[384], ((V)(300D)), Lit(ref _sh[313], _ln[313], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.35)), ((V)(0.4)), ((V)(0.6)), ((V)((-0.08))), ((V)((-6D))), ((V)((-6D)))), ((V)("io"))), "to", ref _mc249[385], ((V)(150D)), Lit(ref _sh[312], _ln[312], ((V)(0.25)), ((V)(0.3)), ((V)((-0.04))))), "to", ref _mc249[386], ((V)(260D)), Lit(ref _sh[311], _ln[311], ((V)(0.5)), ((V)(0.55)), ((V)(0.8)), ((V)((-0.12)))), ((V)("io"))), "to", ref _mc249[387], ((V)(90D)), Lit(ref _sh[310], _ln[310], ((V)((-0.55))), ((V)(0.9)), ((V)(1D)), ((V)(0D)), ((V)(0.22)), ((V)(0.5)), ((V)(16D)), ((V)(16D))), ((V)("o"))), "e", ref _mc249[388], ((V)("emit")), ((V)("sneeze")), ((V)("nose"))), "to", ref _mc249[389], ((V)(260D)), Lit(ref _sh[309], _ln[309], ((V)((-0.1))), ((V)(0.1)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc249[390], ((V)(250D)), Lit(ref _sh[308], _ln[308], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc249[391], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-18D))))), ((V)("io"))), "osc", ref _mc249[392], ((V)(450D)), ((V)(3D)), Lit(ref _sh[306], _ln[306], ((V)((-15D)))), Lit(ref _sh[307], _ln[307], ((V)((-11D))))), "to", ref _mc249[393], ((V)(300D)), Lit(ref _sh[305], _ln[305], ((V)(0D)), ((V)(0D)), ((V)(0.8)), ((V)(0.6))), ((V)("io"))), "osc", ref _mc249[394], ((V)(400D)), ((V)(2D)), Lit(ref _sh[303], _ln[303], ((V)(0.2))), Lit(ref _sh[304], _ln[304], ((V)((-0.2))))), "rest", ref _mc249[395], ((V)(350D))), "done", ref _mc249[396], Lit(ref _sh[302], _ln[302], Arr(((V)(50D)), ((V)(54D))))), ref _ic206[255]);
pokeEye_44 = Fn((V _arrowThis1164, int _argc1157, V s_1163, V _a1160, V _a1161, V _a1162, V[] _rest1158) => {
MC[] _mc1167 = _mc;
IC[] _ic1166 = _ic;
V k_1165 = default;
k_1165 = Call(S_14, V.Undef, s_1163);
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc1167[397], ((V)(60D)), NewObj(5).PutK(GetC(k_1165, "wink", ref _ic1166[263]), ((V)(1D))).Put("pitch", ((V)(0.2))).Put("lean", ((V)(((-ToNum(s_1163)) * 2.5)))).Put("htilt", ((V)(((-ToNum(s_1163)) * 5D)))).Put("sq", ((V)(0.06))).V, ((V)("o"))), "to", ref _mc1167[398], ((V)(200D)), Lit(ref _sh[317], _ln[317], ((V)(0D))), ((V)("io"))), "to", ref _mc1167[399], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, s_1163, ((V)(6D)), ((V)((-27D))))), ((V)("io"))), "osc", ((V)(700D)), ((V)(3D)), NewObj(2).PutK(GetC(k_1165, "hy", ref _ic1166[259]), ((V)((-29D)))).PutK(GetC(k_1165, "hx", ref _ic1166[260]), ((V)((LtN(s_1163, 0D) ? 4D : (-4D))))).V, NewObj(2).PutK(GetC(k_1165, "hy", ref _ic1166[261]), ((V)((-25D)))).PutK(GetC(k_1165, "hx", ref _ic1166[262]), ((V)((LtN(s_1163, 0D) ? 7D : (-7D))))).V, ((V)("s"))), "to", ref _mc1167[400], ((V)(300D)), NewObj(5).PutK(GetC(k_1165, "hx", ref _ic1166[257]), ((V)(0D))).PutK(GetC(k_1165, "hy", ref _ic1166[258]), ((V)(0D))).Put("pitch", ((V)(0D))).Put("lean", ((V)(0D))).Put("htilt", ((V)(0D))).V, ((V)("io"))), "to", ref _mc1167[401], ((V)(150D)), NewObj(1).PutK(GetC(k_1165, "wink", ref _ic1166[256]), ((V)(0D))).V), "e", ref _mc1167[402], ((V)("blink2"))), "to", ref _mc1167[403], ((V)(300D)), Lit(ref _sh[316], _ln[316], ((V)(0.4)))), "rest", ref _mc1167[404], ((V)(400D))), "done", ref _mc1167[405], Lit(ref _sh[315], _ln[315], Arr(((V)((LtN(s_1163, 0D) ? 38D : 62D))), ((V)(47D)))));
return default;
}, 1, "", true);
SetC(ST_18, "poke_eyeL", Call(pokeEye_44, V.Undef, ((V)((-1D)))), ref _ic206[264]);
SetC(ST_18, "poke_eyeR", Call(pokeEye_44, V.Undef, ((V)(1D))), ref _ic206[265]);
pokeCheek_45 = Fn((V _arrowThis1175, int _argc1168, V s_1174, V _a1171, V _a1172, V _a1173, V[] _rest1169) => {
MC[] _mc1178 = _mc;
IC[] _ic1177 = _ic;
V k_1176 = default;
k_1176 = Call(S_14, V.Undef, s_1174);
return InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc1178[406], ((V)(90D)), NewObj(4).Put("htilt", ((V)(((-ToNum(s_1174)) * 9D)))).Put("lean", ((V)(((-ToNum(s_1174)) * 2D)))).PutK(GetC(k_1176, "wink", ref _ic1177[269]), ((V)(0.8))).Put("sq", ((V)(0.05))).V, ((V)("o"))), "to", ref _mc1178[407], ((V)(250D)), Lit(ref _sh[321], _ln[321], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(0D))), ((V)("io"))), "to", ref _mc1178[408], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, s_1174, ((V)(2D)), ((V)((-18D))))), ((V)("io"))), "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[319], _ln[319], ((V)(0.05)), ((V)(((-ToNum(s_1174)) * 7D)))), Lit(ref _sh[320], _ln[320], ((V)(0D)), ((V)(((-ToNum(s_1174)) * 10D)))), ((V)("s"))), "to", ref _mc1178[409], ((V)(400D)), NewObj(6).PutK(GetC(k_1176, "hx", ref _ic1177[266]), ((V)(0D))).PutK(GetC(k_1176, "hy", ref _ic1177[267]), ((V)(0D))).Put("htilt", ((V)(0D))).Put("lean", ((V)(0D))).PutK(GetC(k_1176, "wink", ref _ic1177[268]), ((V)(0D))).Put("open", ((V)(0D))).V, ((V)("io"))), "rest", ref _mc1178[410], ((V)(500D))), "done", ref _mc1178[411], Lit(ref _sh[318], _ln[318], Arr(((V)((LtN(s_1174, 0D) ? 33D : 67D))), ((V)(58D)))));
return default;
}, 1, "", true);
SetC(ST_18, "poke_cheekL", Call(pokeCheek_45, V.Undef, ((V)((-1D)))), ref _ic206[270]);
SetC(ST_18, "poke_cheekR", Call(pokeCheek_45, V.Undef, ((V)(1D))), ref _ic206[271]);
SetC(ST_18, "poke_belly", Call(Fn((V _arrowThis1185, int _argc1179, V _a1181, V _a1182, V _a1183, V _a1184, V[] _rest1180) => {
MC[] _mc1189 = _mc;
IC[] _ic1190 = _ic;
V t_1186 = default;
V a_1187 = default;
V b_1188 = default;
t_1186 = InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc1189[412], ((V)(90D)), Lit(ref _sh[323], _ln[323], ((V)(0.14)), ((V)((-0.3))), ((V)(0.8))), ((V)("o"))), "to", ref _mc1189[413], ((V)(250D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(9D)), ((V)(0D))), Lit(ref _sh[322], _ln[322], ((V)(1D)), ((V)(0D)), ((V)(0.65)), ((V)(1D)))), ((V)("io")));
a_1187 = GetC(t_1186, "t", ref _ic1190[272]);
Invoke(t_1186, "osc", ((V)(1400D)), ((V)(7D)), Lit(ref _sh[324], _ln[324], ((V)(0.12)), ((V)(0D)), ((V)(4D))), Lit(ref _sh[325], _ln[325], ((V)(0.02)), ((V)(1.5)), ((V)((-4D)))), ((V)("io")));
b_1188 = GetC(t_1186, "t", ref _ic1190[273]);
InvokeC(InvokeC(InvokeC(t_1186, "at", ref _mc1189[414], a_1187), "osc", ref _mc1189[415], ((V)(1400D)), ((V)(5D)), Lit(ref _sh[326], _ln[326], ((V)(22D))), Lit(ref _sh[327], _ln[327], ((V)((-22D))))), "at", ref _mc1189[416], b_1188);
return InvokeC(InvokeC(InvokeC(InvokeC(t_1186, "to", ref _mc1189[417], ((V)(400D)), Lit(ref _sh[330], _ln[330], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.2)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1189[418], ((V)(300D)), Lit(ref _sh[329], _ln[329], ((V)((-0.04))), ((V)(0.15)))), "rest", ref _mc1189[419], ((V)(400D))), "done", ref _mc1189[420], Lit(ref _sh[328], _ln[328], Arr(((V)(50D)), ((V)(82D)))));
return default;
}, 0, "", true), V.Undef), ref _ic206[274]);
pokeSide_46 = Fn((V _arrowThis1198, int _argc1191, V s_1197, V _a1194, V _a1195, V _a1196, V[] _rest1192) => {
MC[] _mc1203 = _mc;
IC[] _ic1202 = _ic;
V k_1199 = default;
V j_1200 = default;
double d_1201 = 0;
k_1199 = Call(S_14, V.Undef, s_1197);
j_1200 = Call(S_14, V.Undef, ((V)((-ToNum(s_1197)))));
d_1201 = (-ToNum(s_1197));
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc1203[421], ((V)(90D)), NewObj(8).Put("x", ((V)((d_1201 * 3D)))).Put("lean", ((V)((d_1201 * 4D)))).Put("tilt", ((V)((d_1201 * 8D)))).Put("sq", ((V)(0.06))).Put("wide", ((V)(0.8))).PutK(GetC(k_1199, "foot", ref _ic1202[279]), ((V)(3D))).PutK(GetC(j_1200, "arm", ref _ic1202[280]), ((V)(60D))).Put("open", ((V)(0.3))).V, ((V)("o"))), "to", ref _mc1203[422], ((V)(250D)), Lit(ref _sh[333], _ln[333], ((V)((d_1201 * 6D))), ((V)((d_1201 * 10D))), ((V)((d_1201 * 3D))), ((V)(2D))), ((V)("o"))), "to", ref _mc1203[423], ((V)(220D)), NewObj(4).Put("lift", ((V)(0D))).Put("tilt", ((V)((d_1201 * 2D)))).Put("sq", ((V)(0.08))).PutK(GetC(k_1199, "foot", ref _ic1202[278]), ((V)(0D))).V, ((V)("i"))), "to", ref _mc1203[424], ((V)(220D)), NewObj(3).Put("tilt", ((V)(((-d_1201) * 2D)))).Put("sq", ((V)(0D))).PutK(GetC(j_1200, "arm", ref _ic1202[277]), ((V)(0D))).V, ((V)("io"))), "to", ref _mc1203[425], ((V)(300D)), Lit(ref _sh[332], _ln[332], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((ToNum(s_1197) * 0.9))), ((V)((ToNum(s_1197) * 0.3))), ((V)(0D)), ((V)(0D)), ((V)(0.4))), ((V)("io"))), "to", ref _mc1203[426], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, s_1197, ((V)((-3D))), ((V)((-2D))))), ((V)("io"))), "osc", ref _mc1203[427], ((V)(500D)), ((V)(2D)), NewObj(1).PutK(GetC(k_1199, "hy", ref _ic1202[275]), ((V)((-4D)))).V, NewObj(1).PutK(GetC(k_1199, "hy", ref _ic1202[276]), ((V)(0D))).V), "rest", ref _mc1203[428], ((V)(400D))), "done", ref _mc1203[429], Lit(ref _sh[331], _ln[331], Arr(((V)((LtN(s_1197, 0D) ? 30D : 70D))), ((V)(78D)))));
return default;
}, 1, "", true);
SetC(ST_18, "poke_sideL", Call(pokeSide_46, V.Undef, ((V)((-1D)))), ref _ic206[281]);
SetC(ST_18, "poke_sideR", Call(pokeSide_46, V.Undef, ((V)(1D))), ref _ic206[282]);
pokeFoot_47 = Fn((V _arrowThis1211, int _argc1204, V s_1210, V _a1207, V _a1208, V _a1209, V[] _rest1205) => {
MC[] _mc1215 = _mc;
IC[] _ic1214 = _ic;
V k_1212 = default;
V j_1213 = default;
k_1212 = Call(S_14, V.Undef, s_1210);
j_1213 = Call(S_14, V.Undef, ((V)((-ToNum(s_1210)))));
return InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc1215[430], ((V)(80D)), NewObj(3).Put("sq", ((V)(0.08))).Put("wide", ((V)(1D))).PutK(GetC(k_1212, "foot", ref _ic1214[287]), ((V)(2D))).V, ((V)("o"))), "to", ref _mc1215[431], ((V)(250D)), Lit(ref _sh[338], _ln[338], ((V)(8D)), ((V)((-0.14))), ((V)(40D)), ((V)(40D)), ((V)((-10D))), ((V)((-10D))), ((V)(0.5))), ((V)("o"))), "to", ref _mc1215[432], ((V)(250D)), Lit(ref _sh[337], _ln[337], ((V)(0D)), ((V)(0.2))), ((V)("i"))), "to", ref _mc1215[433], ((V)(200D)), Lit(ref _sh[336], _ln[336], ((V)(0D)), ((V)(10D)), ((V)(10D)), ((V)(0.2)), ((V)(0.3)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "osc", ((V)(1000D)), ((V)(4D)), NewObj(5).PutK(GetC(k_1212, "foot", ref _ic1214[283]), ((V)(4D))).PutK(GetC(j_1213, "foot", ref _ic1214[284]), ((V)(0D))).Put("tilt", ((V)(((-ToNum(s_1210)) * 3D)))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).V, NewObj(3).PutK(GetC(k_1212, "foot", ref _ic1214[285]), ((V)(0D))).PutK(GetC(j_1213, "foot", ref _ic1214[286]), ((V)(4D))).Put("tilt", ((V)((ToNum(s_1210) * 3D)))).V, ((V)("io"))), "to", ref _mc1215[434], ((V)(250D)), Lit(ref _sh[335], _ln[335], ((V)(0D)), ((V)(0D)), ((V)(0D)))), "rest", ref _mc1215[435], ((V)(400D))), "done", ref _mc1215[436], Lit(ref _sh[334], _ln[334], Arr(((V)((LtN(s_1210, 0D) ? 38D : 62D))), ((V)(91D)))));
return default;
}, 1, "", true);
SetC(ST_18, "poke_footL", Call(pokeFoot_47, V.Undef, ((V)((-1D)))), ref _ic206[288]);
SetC(ST_18, "poke_footR", Call(pokeFoot_47, V.Undef, ((V)(1D))), ref _ic206[289]);
SetC(ST_18, "poke_tail", InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc249[437], ((V)(80D)), Lit(ref _sh[348], _ln[348], ((V)(0.1)), ((V)(1D)), ((V)(0.9))), ((V)("o"))), "to", ref _mc249[438], ((V)(240D)), Lit(ref _sh[347], _ln[347], ((V)(6D)), ((V)((-0.12))), ((V)(30D)), ((V)(0.4))), ((V)("o"))), "to", ref _mc249[439], ((V)(240D)), Lit(ref _sh[346], _ln[346], ((V)(0D)), ((V)(0.15))), ((V)("i"))), "to", ref _mc249[440], ((V)(150D)), Lit(ref _sh[345], _ln[345], ((V)(0D)), ((V)(0D)))), "to", ref _mc249[441], ((V)(500D)), Lit(ref _sh[344], _ln[344], ((V)(50D)), ((V)(0.7)), ((V)(1D)), ((V)(0.4)), ((V)(0.3))), ((V)("io"))), "osc", ((V)(800D)), ((V)(4D)), Lit(ref _sh[342], _ln[342], ((V)(25D))), Lit(ref _sh[343], _ln[343], ((V)((-25D)))), ((V)("io"))), "to", ref _mc249[442], ((V)(250D)), Lit(ref _sh[341], _ln[341], ((V)(0.5)), ((V)(0.4)))), "wait", ref _mc249[443], ((V)(300D))), "to", ref _mc249[444], ((V)(500D)), Lit(ref _sh[340], _ln[340], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "rest", ref _mc249[445], ((V)(400D))), "done", ref _mc249[446], Lit(ref _sh[339], _ln[339], Arr(((V)(86D)), ((V)(70D))))), ref _ic206[290]);
SetC(ST_18, "poke", Lit(ref _sh[349], _ln[349], Arr(((V)("poke_head")), ((V)("poke_earL")), ((V)("poke_nose")), ((V)("poke_cheekR")), ((V)("poke_eyeL")), ((V)("poke_belly")), ((V)("poke_sideL")), ((V)("poke_sideR")), ((V)("poke_footL")), ((V)("poke_tail")), ((V)("poke_earR")), ((V)("poke_cheekL")), ((V)("poke_eyeR")), ((V)("poke_footR"))), NewObj(0).V), ref _ic206[291]);
SetC(ST_18, "cry", Call(Fn((V _arrowThis1222, int _argc1216, V _a1218, V _a1219, V _a1220, V _a1221, V[] _rest1217) => {
MC[] _mc1226 = _mc;
IC[] _ic1227 = _ic;
V t_1223 = default;
V a_1224 = default;
V b_1225 = default;
t_1223 = InvokeC(Call(TL_13, V.Undef), "to", ref _mc1226[447], ((V)(700D)), Lit(ref _sh[350], _ln[350], ((V)((-0.4))), ((V)(0.6)), ((V)(0.85)), ((V)(1D)), ((V)(24D)), ((V)(24D)), ((V)(1D)), ((V)(0.06)), ((V)((-0.6))), ((V)((-6D))), ((V)((-6D)))), ((V)("io")));
a_1224 = GetC(t_1223, "t", ref _ic1227[292]);
Invoke(t_1223, "osc", ((V)(5600D)), ((V)(28D)), Lit(ref _sh[351], _ln[351], ((V)(1D)), ((V)(0.05))), Lit(ref _sh[352], _ln[352], ((V)(0.75)), ((V)(0D))), ((V)("s")));
b_1225 = GetC(t_1223, "t", ref _ic1227[293]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1223, "at", ref _mc1226[448], Add(a_1224, ((V)(600D)))), "e", ref _mc1226[449], ((V)("emit")), ((V)("tear")), ((V)("eyeL"))), "at", ref _mc1226[450], Add(a_1224, ((V)(1500D)))), "e", ref _mc1226[451], ((V)("emit")), ((V)("tear")), ((V)("eyeR"))), "at", ref _mc1226[452], Add(a_1224, ((V)(2900D)))), "e", ref _mc1226[453], ((V)("emit")), ((V)("tear")), ((V)("eyeL"))), "at", ref _mc1226[454], Add(a_1224, ((V)(4000D)))), "e", ref _mc1226[455], ((V)("emit")), ((V)("tear")), ((V)("eyeR"))), "at", ref _mc1226[456], Add(a_1224, ((V)(4900D)))), "e", ref _mc1226[457], ((V)("emit")), ((V)("tear")), ((V)("eyeL")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1223, "at", ref _mc1226[458], Add(a_1224, ((V)(1800D)))), "to", ref _mc1226[459], ((V)(120D)), Lit(ref _sh[356], _ln[356], ((V)(0.02)), ((V)((-0.25)))), ((V)("o"))), "to", ref _mc1226[460], ((V)(160D)), Lit(ref _sh[355], _ln[355], ((V)(0.06)), ((V)((-0.4))))), "to", ref _mc1226[461], ((V)(120D)), Lit(ref _sh[354], _ln[354], ((V)(0.02)), ((V)((-0.27)))), ((V)("o"))), "to", ref _mc1226[462], ((V)(200D)), Lit(ref _sh[353], _ln[353], ((V)(0.06)), ((V)((-0.4)))));
InvokeC(Invoke(InvokeC(InvokeC(t_1223, "at", ref _mc1226[463], Add(a_1224, ((V)(3000D)))), "to", ref _mc1226[464], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[360], _ln[360], ((V)(4D)))), ((V)("io"))), "osc", ((V)(700D)), ((V)(2D)), Lit(ref _sh[358], _ln[358], ((V)((-29D))), ((V)((-4D)))), Lit(ref _sh[359], _ln[359], ((V)((-25D))), ((V)((-7D)))), ((V)("s"))), "to", ref _mc1226[465], ((V)(350D)), Lit(ref _sh[357], _ln[357], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_1223, "at", ref _mc1226[466], Add(a_1224, ((V)(4500D)))), "to", ref _mc1226[467], ((V)(500D)), Lit(ref _sh[362], _ln[362], ((V)((-0.03))), ((V)((-0.2)))), ((V)("io"))), "to", ref _mc1226[468], ((V)(700D)), Lit(ref _sh[361], _ln[361], ((V)(0.08)), ((V)((-0.45)))), ((V)("io"))), "at", ref _mc1226[469], b_1225);
return InvokeC(InvokeC(t_1223, "rest", ref _mc1226[470], ((V)(600D))), "done", ref _mc1226[471]);
return default;
}, 0, "", true), V.Undef), ref _ic206[294]);
SetC(ST_18, "sob", Call(Fn((V _arrowThis1234, int _argc1228, V _a1230, V _a1231, V _a1232, V _a1233, V[] _rest1229) => {
MC[] _mc1240 = _mc;
IC[] _ic1241 = _ic;
V t_1235 = default;
V a_1236 = default;
V b_1237 = default;
V c_1238 = default;
V d_1239 = default;
t_1235 = Invoke(Invoke(InvokeC(Invoke(InvokeC(Call(TL_13, V.Undef), "to", ref _mc1240[472], ((V)(300D)), Lit(ref _sh[366], _ln[366], ((V)(1D)), ((V)(1D)), ((V)((-0.2))), ((V)(0.05)), ((V)(18D)), ((V)(18D))), ((V)("io"))), "osc", ((V)(400D)), ((V)(4D)), Lit(ref _sh[364], _ln[364], ((V)(0.1))), Lit(ref _sh[365], _ln[365], ((V)(0D))), ((V)("l"))), "to", ref _mc1240[473], ((V)(260D)), Lit(ref _sh[363], _ln[363], ((V)(0.5)), ((V)(0.85)), ((V)(1.25)), ((V)(1D)), ((V)(22D)), ((V)(22D)), ((V)((-0.04)))), ((V)("o"))), "em", ((V)(2600D)), ((V)(90D)), ((V)("gush")), ((V)("eyeL")), ((V)(1D))), "em", ((V)(2600D)), ((V)(90D)), ((V)("gush")), ((V)("eyeR")), ((V)(1D)));
a_1236 = GetC(t_1235, "t", ref _ic1241[295]);
Invoke(t_1235, "osc", ((V)(2600D)), ((V)(13D)), Lit(ref _sh[367], _ln[367], ((V)(0.12)), ((V)(0D)), ((V)(0.5))), Lit(ref _sh[368], _ln[368], ((V)(0D)), ((V)(1.2)), ((V)((-0.5)))), ((V)("io")));
b_1237 = GetC(t_1235, "t", ref _ic1241[296]);
InvokeC(Invoke(InvokeC(t_1235, "at", ref _mc1240[474], a_1236), "osc", ((V)(2600D)), ((V)(5D)), Lit(ref _sh[369], _ln[369], ((V)(100D)), ((V)(40D)), ((V)(4D))), Lit(ref _sh[370], _ln[370], ((V)(40D)), ((V)(100D)), ((V)((-4D)))), ((V)("io"))), "at", ref _mc1240[475], b_1237);
Invoke(Invoke(InvokeC(InvokeC(InvokeC(t_1235, "to", ref _mc1240[476], ((V)(400D)), Lit(ref _sh[373], _ln[373], ((V)(0.3)), ((V)(0.9)), ((V)(0.1)), ((V)((-0.08))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1240[477], ((V)(200D)), Lit(ref _sh[372], _ln[372], ((V)(0.02)))), "to", ref _mc1240[478], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)((-27D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[371], _ln[371], ((V)(0.3)), ((V)(0.8)), ((V)(1.1)), ((V)(1D)))), ((V)("io"))), "em", ((V)(2000D)), ((V)(110D)), ((V)("gush")), ((V)("eyeL")), ((V)(1D))), "em", ((V)(2000D)), ((V)(110D)), ((V)("gush")), ((V)("eyeR")), ((V)(1D)));
c_1238 = GetC(t_1235, "t", ref _ic1241[297]);
Invoke(t_1235, "osc", ((V)(2000D)), ((V)(8D)), Lit(ref _sh[374], _ln[374], ((V)((-29D))), ((V)((-25D))), ((V)(0.1))), Lit(ref _sh[375], _ln[375], ((V)((-25D))), ((V)((-29D))), ((V)(0D))), ((V)("s")));
d_1239 = GetC(t_1235, "t", ref _ic1241[298]);
InvokeC(Invoke(InvokeC(t_1235, "at", ref _mc1240[479], c_1238), "osc", ((V)(2000D)), ((V)(10D)), Lit(ref _sh[376], _ln[376], ((V)(1D)), ((V)(0.4))), Lit(ref _sh[377], _ln[377], ((V)(0D)), ((V)((-0.4)))), ((V)("io"))), "at", ref _mc1240[480], d_1239);
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1235, "to", ref _mc1240[481], ((V)(400D)), Lit(ref _sh[381], _ln[381], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.1)), ((V)(1D)), ((V)(0.2)), ((V)((-0.2))), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1240[482], ((V)(150D)), Lit(ref _sh[380], _ln[380], ((V)(0.05)), ((V)((-0.1)))), ((V)("o"))), "to", ref _mc1240[483], ((V)(200D)), Lit(ref _sh[379], _ln[379], ((V)(0D)))), "to", ref _mc1240[484], ((V)(500D)), Lit(ref _sh[378], _ln[378], ((V)(0.6)), ((V)(0D)), ((V)(0.8)), ((V)(20D)), ((V)(20D)))), "rest", ref _mc1240[485], ((V)(600D))), "done", ref _mc1240[486]);
return default;
}, 0, "", true), V.Undef), ref _ic206[299]);
SetC(ST_18, "stinky", Call(Fn((V _arrowThis1248, int _argc1242, V _a1244, V _a1245, V _a1246, V _a1247, V[] _rest1243) => {
MC[] _mc1253 = _mc;
IC[] _ic1254 = _ic;
V t_1249 = default;
V a_1250 = default;
V b_1251 = default;
V L_1252 = default;
t_1249 = Call(TL_13, V.Undef);
InvokeC(Invoke(InvokeC(t_1249, "to", ref _mc1253[487], ((V)(450D)), Lit(ref _sh[385], _ln[385], ((V)(120D)), ((V)((-3D))), ((V)(0.6)), ((V)((-0.25))), ((V)(1D)), ((V)(0.5)), ((V)(0.8))), ((V)("io"))), "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[383], _ln[383], ((V)((-0.03)))), Lit(ref _sh[384], _ln[384], ((V)(0D))), ((V)("o"))), "to", ref _mc1253[488], ((V)(150D)), Lit(ref _sh[382], _ln[382], ((V)((-3D))), ((V)((-4D))), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(0.7)), ((V)(14D)), ((V)(14D)), ((V)(0D)), ((V)(0D)), ((V)((-0.2))), ((V)(0D)), ((V)(0D)), ((V)(0.15))), ((V)("o")));
a_1250 = GetC(t_1249, "t", ref _ic1254[300]);
InvokeC(t_1249, "wait", ref _mc1253[489], ((V)(700D)));
b_1251 = GetC(t_1249, "t", ref _ic1254[301]);
InvokeC(Invoke(InvokeC(t_1249, "at", ref _mc1253[490], a_1250), "osc", ((V)(700D)), ((V)(7D)), Lit(ref _sh[386], _ln[386], ((V)(0.6))), Lit(ref _sh[387], _ln[387], ((V)((-0.6)))), ((V)("l"))), "at", ref _mc1253[491], b_1251);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_1249, "to", ref _mc1253[492], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(12D)), ((V)((-16D)))), Lit(ref _sh[399], _ln[399], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.6)), ((V)(0.3)), ((V)(8D)), ((V)(8D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "osc", ((V)(1300D)), ((V)(5D)), Lit(ref _sh[397], _ln[397], ((V)((-16D)))), Lit(ref _sh[398], _ln[398], ((V)((-9D)))), ((V)("io"))), "to", ref _mc1253[493], ((V)(350D)), Lit(ref _sh[396], _ln[396], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.2)), ((V)(1D)), ((V)(0.35)), ((V)(6D))), ((V)("io"))), "e", ref _mc1253[494], ((V)("emit")), ((V)("sweat")), Arr(((V)(67D)), ((V)(26D)))), "to", ref _mc1253[495], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)((-30D)))), Lit(ref _sh[395], _ln[395], ((V)(25D)))), ((V)("io"))), "osc", ((V)(800D)), ((V)(3D)), Lit(ref _sh[393], _ln[393], ((V)((-4D)))), Lit(ref _sh[394], _ln[394], ((V)(4D))), ((V)("s"))), "to", ref _mc1253[496], ((V)(350D)), Lit(ref _sh[392], _ln[392], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.4))), ((V)("io"))), "to", ref _mc1253[497], ((V)(400D)), Lit(ref _sh[391], _ln[391], ((V)(120D)), ((V)((-3D))), ((V)((-0.6))), ((V)((-0.25))), ((V)((-1D))), ((V)(0.5))), ((V)("io"))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[389], _ln[389], ((V)((-0.03)))), Lit(ref _sh[390], _ln[390], ((V)(0D))), ((V)("o"))), "to", ref _mc1253[498], ((V)(300D)), Lit(ref _sh[388], _ln[388], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-0.15))), ((V)(0D)), ((V)(0.3)), ((V)(22D)), ((V)(22D)), ((V)(1D)), ((V)(0.8)), ((V)(0D))), ((V)("io"))), "wait", ref _mc1253[499], ((V)(500D))), "rest", ref _mc1253[500], ((V)(600D)));
L_1252 = InvokeC(t_1249, "loop", ref _mc1253[501], Lit(ref _sh[400], _ln[400], Arr(Arr(((V)(0D)), ((V)(1000000000D)), ((V)(280D)), ((V)("stink")), ((V)("body")), ((V)(1D))), Arr(((V)(140D)), ((V)(1000000000D)), ((V)(560D)), ((V)("stink")), ((V)("head")), ((V)(1D))), Arr(((V)(0D)), ((V)(1000000000D)), ((V)(900D)), ((V)("stink")), ((V)("sideL")), ((V)(1D))), Arr(((V)(450D)), ((V)(1000000000D)), ((V)(900D)), ((V)("stink")), ((V)("sideR")), ((V)(1D))))));
SetC(GetC(L_1252, "k", ref _ic1254[302]), "green", Arr(Arr(((V)(0D)), ((V)(0.75)))), ref _ic1254[303]);
SetC(L_1252, "fx", Fn((V _arrowThis1263, int _argc1255, V I_1261, V tt_1262, V _a1259, V _a1260, V[] _rest1256) => {
IC[] _ic1266 = _ic;
V c_1264 = default;
JsStrBuf h_1265 = null;
c_1264 = (GetC(GetC(I_1261, "W", ref _ic1266[304]), "body", ref _ic1266[305]) is var _t1267 && Truthy(_t1267) ? _t1267 : Arr(((V)(50D)), ((V)(78D))));
h_1265 = JsStrBuf.Local("");
{
double i_1268 = 0;
i_1268 = 0D;
while (true) {
if (!((i_1268 < 2D))) break;
double a_1270 = 0;
V x_1271 = default;
double y_1272 = 0;
double fl_1273 = 0;
a_1270 = ((ToNum(tt_1262) / (520D + (i_1268 * 140D))) + (i_1268 * System.Math.PI));
x_1271 = Add(GetI(c_1264, 0), ((V)((FdLibm.Cos(a_1270) * (26D - (i_1268 * 4D))))));
y_1272 = ((ToNum(GetI(c_1264, 1)) - 18D) + (FdLibm.Sin((a_1270 * 1.3)) * 12D));
fl_1273 = (FdLibm.Sin(((ToNum(tt_1262) / 18D) + i_1268)) * 0.6);
h_1265.S("<g transform=\"translate(").V(Call(r2_10, V.Undef, x_1271)).S(" ").V(Call(r2_10, V.Undef, ((V)(y_1272)))).S(")\"><ellipse cx=\"-0.8\" cy=\"-1\" rx=\"1.1\" ry=\"").V(Call(r2_10, V.Undef, ((V)((0.5 + (fl_1273 * 0.4)))))).S("\" fill=\"#ffffff\" opacity=\"0.8\"/><ellipse cx=\"0.8\" cy=\"-1\" rx=\"1.1\" ry=\"").V(Call(r2_10, V.Undef, ((V)((0.5 - (fl_1273 * 0.4)))))).S("\" fill=\"#ffffff\" opacity=\"0.8\"/><circle r=\"0.95\" fill=\"#2a1a30\"/></g>");
i_1268++;
}
}
return ((V)(h_1265.Str));
return default;
}, 2, "", true), ref _ic1254[306]);
return L_1252;
return default;
}, 0, "", true), V.Undef), ref _ic206[307]);
whip_48 = Fn((V _arrowThis1283, int _argc1274, V t_1280, V dir_1281, V chain_1282, V _a1279, V[] _rest1275) => {
MC[] _mc1291 = _mc;
IC[] _ic1290 = _ic;
V d_1284 = default;
double ld_1285 = 0;
V A_1286 = default;
V B_1287 = default;
V FT_1288 = default;
d_1284 = (dir_1281 is var _t1289 && Truthy(_t1289) ? _t1289 : ((V)(1D)));
ld_1285 = (GtN(d_1284, 0D) ? 1D : (-1D));
A_1286 = GetC(Call(S_14, V.Undef, ((V)(ld_1285))), "arm", ref _ic1290[308]);
B_1287 = GetC(Call(S_14, V.Undef, ((V)((-ld_1285)))), "arm", ref _ic1290[309]);
FT_1288 = GetC(Call(S_14, V.Undef, ((V)(ld_1285))), "foot", ref _ic1290[310]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1280, "to", ref _mc1291[502], ((V)(75D)), Call(o_17, V.Undef, NewObj(9).Put("lx", ((V)((0.9 * ToNum(d_1284))))).Put("htilt", ((V)((3D * ToNum(d_1284))))).Put("sq", ((V)((-0.03)))).PutK(A_1286, ((V)(6D))).PutK(B_1287, ((V)(6D))).Put("earL", ((V)((-3D)))).Put("earR", ((V)((-3D)))).Put("hap", ((V)(0.2))).Put("open", ((V)(0D))).V), ((V)("io"))), "to", ref _mc1291[503], ((V)(155D)), Call(o_17, V.Undef, NewObj(15).Put("sq", ((V)(0.14))).Put("spin", ((V)(((-32D) * ToNum(d_1284))))).Put("turn", ((V)(((-0.12) * ToNum(d_1284))))).Put("hyaw", ((V)((0.55 * ToNum(d_1284))))).Put("tilt", ((V)(((-3D) * ToNum(d_1284))))).Put("lean", ((V)(((-1D) * ToNum(d_1284))))).Put("htilt", ((V)((7D * ToNum(d_1284))))).Put("lx", d_1284).PutK(B_1287, ((V)(70D))).PutK(A_1286, ((V)((-6D)))).Put("close", ((V)(0.2))).Put("earL", ((V)(10D))).Put("earR", ((V)(10D))).Put("wag", ((V)((14D * ToNum(d_1284))))).Put("hap", ((V)(0.35))).V, Call(hand_15, V.Undef, ((V)(ld_1285)), ((V)(7D)), ((V)((-2D))), ((V)(5D)))), ((V)("o"))), "to", ref _mc1291[504], ((V)(100D)), NewObj(4).Put("sq", ((V)(0.16))).Put("spin", ((V)(((-36D) * ToNum(d_1284))))).Put("htilt", ((V)((8D * ToNum(d_1284))))).PutK(B_1287, ((V)(76D))).V, ((V)("io"))), "to", ref _mc1291[505], ((V)(50D)), Call(o_17, V.Undef, NewObj(15).Put("spin", ((V)((40D * ToNum(d_1284))))).Put("sblur", ((V)(0.5))).Put("sq", ((V)((-0.1)))).Put("turn", ((V)(0D))).Put("hyaw", ((V)((0.35 * ToNum(d_1284))))).Put("tilt", ((V)((4D * ToNum(d_1284))))).Put("lean", ((V)((0.6 * ToNum(d_1284))))).Put("htilt", ((V)((10D * ToNum(d_1284))))).Put("lx", ((V)((0.6 * ToNum(d_1284))))).PutK(B_1287, ((V)(125D))).PutK(A_1286, ((V)(30D))).Put("close", ((V)(0D))).Put("earL", ((V)((-8D)))).Put("earR", ((V)((-8D)))).PutK(FT_1288, ((V)(8D))).V, Call(hand_15, V.Undef, ((V)(ld_1285)), ((V)(0D)), ((V)(2D)), ((V)(3D))), Call(hand_15, V.Undef, ((V)((-ld_1285))), ((V)(0D)), ((V)((-4D))), ((V)(3D)))), ((V)("l"))), "to", ref _mc1291[506], ((V)(180D)), NewObj(7).Put("spin", ((V)((378D * ToNum(d_1284))))).Put("sq", ((V)((-0.12)))).PutK(B_1287, ((V)(128D))).PutK(A_1286, ((V)(32D))).Put("earL", ((V)((-12D)))).Put("earR", ((V)((-12D)))).PutK(FT_1288, ((V)(9D))).V, ((V)("l"))), "to", ref _mc1291[507], ((V)(200D)), Call(o_17, V.Undef, NewObj(17).Put("spin", ((V)((360D * ToNum(d_1284))))).Put("sblur", ((V)(0D))).Put("sq", ((V)(0.12))).PutK(FT_1288, ((V)(0D))).Put("hyaw", ((V)(((-0.12) * ToNum(d_1284))))).Put("tilt", ((V)(((-2D) * ToNum(d_1284))))).Put("lean", ((V)(0D))).Put("htilt", ((V)(((-3D) * ToNum(d_1284))))).Put("lx", ((V)(0D))).PutK(A_1286, ((V)(115D))).PutK(B_1287, ((V)(40D))).Put("earL", ((V)(12D))).Put("earR", ((V)(12D))).Put("wag", ((V)(((-18D) * ToNum(d_1284))))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).V, Call(hand_15, V.Undef, ((V)(ld_1285)), ((V)(0D)), ((V)(0D)), ((V)(0D))), Call(hand_15, V.Undef, ((V)((-ld_1285))), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("o"))), "to", ref _mc1291[508], ((V)(1D)), Lit(ref _sh[401], _ln[401], ((V)(0D))), ((V)("l")));
if (Truthy(chain_1282)) {
return t_1280;
}
InvokeC(InvokeC(InvokeC(t_1280, "to", ref _mc1291[509], ((V)(150D)), NewObj(6).Put("sq", ((V)(0.06))).Put("hyaw", ((V)(0D))).Put("tilt", ((V)(((-0.6) * ToNum(d_1284))))).Put("htilt", ((V)(((-1D) * ToNum(d_1284))))).PutK(A_1286, ((V)(118D))).PutK(B_1287, ((V)(42D))).V, ((V)("io"))), "to", ref _mc1291[510], ((V)(260D)), NewObj(8).Put("sq", ((V)((-0.05)))).Put("tilt", ((V)((0.5 * ToNum(d_1284))))).Put("htilt", ((V)((1D * ToNum(d_1284))))).PutK(A_1286, ((V)(20D))).PutK(B_1287, ((V)(8D))).Put("earL", ((V)((-5D)))).Put("earR", ((V)((-5D)))).Put("wag", ((V)((8D * ToNum(d_1284))))).V, ((V)("io"))), "to", ref _mc1291[511], ((V)(240D)), Lit(ref _sh[402], _ln[402], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.6))), ((V)("io")));
return t_1280;
return default;
}, 3, "", true);
SetC(ST_18, "spin@mittens", Call(Fn((V _arrowThis1298, int _argc1292, V _a1294, V _a1295, V _a1296, V _a1297, V[] _rest1293) => {
MC[] _mc1300 = _mc;
V t_1299 = default;
t_1299 = Call(TL_13, V.Undef);
InvokeC(t_1299, "wait", ref _mc1300[512], ((V)(150D)));
Call(whip_48, V.Undef, t_1299, ((V)(1D)), (true ? V.True : V.False));
Call(whip_48, V.Undef, t_1299, ((V)((-1D))));
return InvokeC(InvokeC(InvokeC(t_1299, "wait", ref _mc1300[513], ((V)(300D))), "rest", ref _mc1300[514], ((V)(450D))), "done", ref _mc1300[515], Lit(ref _sh[403], _ln[403], ((V)(1D))));
return default;
}, 0, "", true), V.Undef), ref _ic206[311]);
InvokeC(R_8, "add", ref _mc249[516], ST_18);
F_49 = Object_keys(FOODS_28);
SetC(R_8, "GROUPS", Arr(Lit(ref _sh[404], _ln[404], ((V)("Idle")), ((V)("Plays by itself")), Arr(Arr(((V)("idle")), ((V)("Idle")), ((V)("Breathes and sways. Every few seconds she looks around, yawns or waves."))), Arr(((V)("idle_look")), ((V)("Look left and right")), ((V)("Eyes first, then the head turns in a small dipping arc with a blink; the chest follows a beat later, the weight shifts onto that side, ears and tail trail behind. Feet stay planted."))), Arr(((V)("idle_yawn")), ((V)("Yawn")), ((V)("Stretches both arms up, big yawn, smacks her lips."))), Arr(((V)("idle_waveL")), ((V)("Wave, left paw")), ((V)("Lifts her left paw and waves with a big smile."))), Arr(((V)("idle_waveR")), ((V)("Wave, right paw")), ((V)("Same with the right paw."))))), Lit(ref _sh[405], _ln[405], ((V)("Dance")), ((V)("10-second loop, repeats non-stop")), Arr(Arr(((V)("dance")), ((V)("Signature dance")), ((V)("Two-step, running man, the Woah, hop-spin, Billy Bounce."))))), Lit(ref _sh[406], _ln[406], ((V)("Poke")), ((V)("Tap anywhere on her")), Arr(Arr(((V)("poke")), ((V)("Every spot in turn")), ((V)("Plays all 14 reactions one after another."))), Arr(((V)("poke_head")), ((V)("Top of head")), ((V)("Bonk: squashes, eyes shut, rubs her head."))), Arr(((V)("poke_earL")), ((V)("Left ear")), ((V)("Ear flicks, head shakes, giggles."))), Arr(((V)("poke_earR")), ((V)("Right ear")), ((V)("Ear flicks, head shakes, giggles."))), Arr(((V)("poke_nose")), ((V)("Nose")), ((V)("Goes cross-eyed, then sneezes."))), Arr(((V)("poke_eyeL")), ((V)("Left eye")), ((V)("Flinches and rubs her eye."))), Arr(((V)("poke_eyeR")), ((V)("Right eye")), ((V)("Flinches and rubs her eye."))), Arr(((V)("poke_cheekL")), ((V)("Left cheek")), ((V)("Tilts away, blushes, giggles."))), Arr(((V)("poke_cheekR")), ((V)("Right cheek")), ((V)("Tilts away, blushes, giggles."))), Arr(((V)("poke_belly")), ((V)("Belly")), ((V)("Ticklish: curls up laughing."))), Arr(((V)("poke_sideL")), ((V)("Left side")), ((V)("Pushed off balance, hops back, rubs the spot."))), Arr(((V)("poke_sideR")), ((V)("Right side")), ((V)("Pushed off balance, hops back, rubs the spot."))), Arr(((V)("poke_footL")), ((V)("Left foot")), ((V)("Jumps, then hops foot to foot."))), Arr(((V)("poke_footR")), ((V)("Right foot")), ((V)("Jumps, then hops foot to foot."))), Arr(((V)("poke_tail")), ((V)("Tail")), ((V)("Jumps, turns to look at her tail, pouts."))))), Lit(ref _sh[407], _ln[407], ((V)("Eating")), ((V)("20 foods")), InvokeC(F_49, "map", ref _mc249[517], FnTup((V _arrowThis1308, int _argc1301, V k_1307, V _a1304, V _a1305, V _a1306, V[] _rest1302) => {
IC[] _ic1309 = _ic;
return new Tup(((V)(JsStrBuf.Begin().S("eat_").V(k_1307).End())), GetC(GetK(FOODS_28, k_1307), "label", ref _ic1309[312]), GetC(GetK(FOODS_28, k_1307), "d", ref _ic1309[313]));
}, 1, "", true))), Lit(ref _sh[408], _ln[408], ((V)("Bathing")), ((V)("12 kinds, no tub drawn")), InvokeC(Object_keys(B_37), "map", ref _mc249[518], FnTup((V _arrowThis1317, int _argc1310, V k_1316, V _a1313, V _a1314, V _a1315, V[] _rest1311) => {
return new Tup(((V)(JsStrBuf.Begin().S("bath_").V(k_1316).End())), GetI(GetK(B_37, k_1316), 0), GetI(GetK(B_37, k_1316), 1));
}, 1, "", true))), Lit(ref _sh[409], _ln[409], ((V)("Feelings")), ((V)("Game, Crib, reveal")), Arr(Arr(((V)("cry")), ((V)("Sad: quiet crying")), ((V)("Ears droop, teary eyes, lip wobbles, a few tears, wipes an eye."))), Arr(((V)("sob")), ((V)("Sad: heavy crying")), ((V)("Wails with tears gushing, sobs shake her body, rubs both eyes."))), Arr(((V)("stinky")), ((V)("Stinky")), ((V)("Needs a bath: stink lines, flies, sniffs herself, fans the smell. Loops."))), Arr(((V)("happy")), ((V)("Happy")), ((V)("Double bounce, arms up, tail wagging."))), Arr(((V)("surprised")), ((V)("Surprised")), ((V)("Jumps back wide-eyed, glances around."))), Arr(((V)("sleep")), ((V)("Sleepy and asleep")), ((V)("Yawns, nods off, breathes, wakes up."))))), Lit(ref _sh[410], _ln[410], ((V)("Moves")), ((V)("Crib and game")), Arr(Arr(((V)("look")), ((V)("Look around")), ((V)("Eyes first, head follows."))), Arr(((V)("squish")), ((V)("Squish")), ((V)("Pressed flat, springs back."))), Arr(((V)("spin")), ((V)("Spin around")), ((V)("Full 360\u00b0 turn."))), Arr(((V)("hop")), ((V)("Hop")), ((V)("Crouch, jump, squash landing.")))))), ref _ic206[314]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
