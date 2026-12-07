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
_ic = NewIC(327);
_mc = NewMC(587);
_sh = new Shape[448];
_ln = new string[][] {
new string[] { "loop" },
new string[] { "dur" },
new string[] { "k", "ev", "emit" },
new string[] { "arm", "hx", "hy", "hz", "ear", "wink", "foot", "eye", "paw" },
new string[] { "arm", "hx", "hy", "hz", "ear", "wink", "foot", "eye", "paw" },
new string[] { "pawF" },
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
new string[] { "ly" },
new string[] { "lx", "ly" },
new string[] { "lx", "ly" },
new string[] { "lx", "ly" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "htilt", "earL", "earR" },
new string[] { "pitch", "htilt", "earL", "earR", "smile" },
new string[] { "hyaw", "pitch", "earL", "earR" },
new string[] { "hyaw", "pitch" },
new string[] { "hyaw", "pitch" },
new string[] { "htilt", "hyaw", "pitch", "earL", "earR" },
new string[] { "htilt", "earL", "earR" },
new string[] { "twist", "turn", "wag" },
new string[] { "twist", "turn", "wag" },
new string[] { "twist", "turn", "wag" },
new string[] { "bend" },
new string[] { "bend" },
new string[] { "bend" },
new string[] { "bend" },
new string[] { "bend" },
new string[] { "bend" },
new string[] { "hLz", "hRz" },
new string[] { "hLz", "hRz" },
new string[] { "hLz", "hRz" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "soft", "stretch", "pawF" },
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
new string[] { "sq", "tilt", "lean", "htilt", "armL", "armR", "hLy", "hRy", "wide", "hap", "smile" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "hap", "smile", "open" },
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
Call(Named(boot_208 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc250 = _mc;
IC[] _ic207 = _ic;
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
V danceB_20 = default;
V HOLD_21 = default;
V chew_22 = default;
V gulp_23 = default;
V bite_24 = default;
V STYLE_25 = default;
V REACT_26 = default;
V foodProp_27 = default;
V top_28 = default;
V FOODS_29 = default;
V meal_30 = default;
V toolProp_31 = default;
V SPONGE_32 = default;
V BRUSH_33 = default;
V DUCK_34 = default;
V WAND_35 = default;
V FOAM_36 = default;
V foamFx_37 = default;
V B_38 = default;
V fxs_39 = default;
V SOAP_40 = default;
V soapFx_41 = default;
V MINI_42 = default;
V SOAPCFG_43 = default;
V pokeEar_44 = default;
V pokeEye_45 = default;
V pokeCheek_46 = default;
V pokeSide_47 = default;
V pokeFoot_48 = default;
V whip_49 = default;
V F_50 = default;
if (_self1.IsNullish) _self1 = GlobalV;
TL_13 = Fn((V _self51, int _argc52, V _a54, V _a55, V _a56, V _a57, V[] _rest53) => {
V k_58 = default;
V ev_59 = default;
V em_60 = default;
V t_61 = default;
V o_62 = default;
if (_self51.IsNullish) _self51 = GlobalV;
k_58 = NewObj(0).V;
ev_59 = Arr();
em_60 = Arr();
t_61 = ((V)(0D));
o_62 = NewObj(11).Getter("t", Fn((V _self63, int _argc64, V _a66, V _a67, V _a68, V _a69, V[] _rest65) => {
if (_self63.IsNullish) _self63 = GlobalV;
return t_61;
return default;
}, 0, "t", false)).Put("to", Fn((V _self70, int _argc71, V dt_77, V v_78, V ez_79, V _a76, V[] _rest72) => {
MC[] _mc84 = _mc;
if (_self70.IsNullish) _self70 = GlobalV;
{
foreach (V _k80 in ForInKeys(v_78)) {
V p_81 = default;
p_81 = _k80;
V L_82 = default;
L_82 = (GetK(k_58, p_81) is var _t83 && Truthy(_t83) ? _t83 : SetK(k_58, p_81, Arr(Arr(((V)(0D)), GetK(REST_9, p_81)))));
if (Lt(GetI(GetIdx(L_82, (ToNum(GetLen(L_82)) - 1D)), 0), t_61)) {
PushC(L_82, ref _mc84[0], Arr(t_61, GetI(GetIdx(L_82, (ToNum(GetLen(L_82)) - 1D)), 1), ((V)("l"))));
}
}
}
t_61 = Add(t_61, dt_77);
{
foreach (V _k85 in ForInKeys(v_78)) {
V p_86 = default;
p_86 = _k85;
PushC(GetK(k_58, p_86), ref _mc84[1], Arr(t_61, GetK(v_78, p_86), (ez_79 is var _t87 && Truthy(_t87) ? _t87 : ((V)("io")))));
}
}
return o_62;
return default;
}, 3, "to", false)).Put("wait", Fn((V _self88, int _argc89, V dt_95, V _a92, V _a93, V _a94, V[] _rest90) => {
if (_self88.IsNullish) _self88 = GlobalV;
t_61 = Add(t_61, dt_95);
return o_62;
return default;
}, 1, "wait", false)).Put("at", Fn((V _self96, int _argc97, V x_103, V _a100, V _a101, V _a102, V[] _rest98) => {
if (_self96.IsNullish) _self96 = GlobalV;
t_61 = x_103;
return o_62;
return default;
}, 1, "at", false)).Put("e", Fn((V _self104, int _argc105, V _a107, V _a108, V _a109, V _a110, V[] _rest106) => {
MC[] _mc112 = _mc;
V a_111 = default;
if (_self104.IsNullish) _self104 = GlobalV;
a_111 = RestArgs(0, _argc105, _a107, _a108, _a109, _a110, _rest106);
PushC(ev_59, ref _mc112[2], new ArrBuilder().Add(t_61).Spread(a_111).V);
return o_62;
return default;
}, 1, "e", false)).Put("em", Fn((V _self113, int _argc114, V dur_120, V every_121, V preset_122, V where_123, V[] _rest115) => {
MC[] _mc125 = _mc;
V n_124 = default;
if (_self113.IsNullish) _self113 = GlobalV;
n_124 = (_argc114 > 4 ? _rest115[0] : V.Undef);
PushC(em_60, ref _mc125[3], Arr(t_61, Add(t_61, dur_120), every_121, preset_122, where_123, n_124));
return o_62;
return default;
}, 5, "em", false)).Put("osc", Fn((V _self126, int _argc127, V dt_133, V n_134, V A_135, V B_136, V[] _rest128) => {
MC[] _mc143 = _mc;
double h_138 = 0;
V ez_137 = default;
if (_self126.IsNullish) _self126 = GlobalV;
ez_137 = (_argc127 > 4 ? _rest128[0] : V.Undef);
h_138 = ((ToNum(dt_133) / ToNum(n_134)) / 2D);
{
double i_139 = 0;
i_139 = 0D;
while (true) {
if (!(Lt(((V)(i_139)), n_134))) break;
InvokeC(InvokeC(o_62, "to", ref _mc143[4], ((V)(h_138)), A_135, (ez_137 is var _t142 && Truthy(_t142) ? _t142 : ((V)("io")))), "to", ref _mc143[5], ((V)(h_138)), B_136, (ez_137 is var _t141 && Truthy(_t141) ? _t141 : ((V)("io"))));
i_139++;
}
}
return o_62;
return default;
}, 5, "osc", false)).Put("rest", Fn((V _self144, int _argc145, V dt_151, V ez_152, V _a149, V _a150, V[] _rest146) => {
MC[] _mc157 = _mc;
V b_153 = default;
if (_self144.IsNullish) _self144 = GlobalV;
b_153 = NewObj(0).V;
{
foreach (V _k154 in ForInKeys(k_58)) {
V p_155 = default;
p_155 = _k154;
SetK(b_153, p_155, GetK(REST_9, p_155));
}
}
return InvokeC(o_62, "to", ref _mc157[6], (dt_151 is var _t156 && Truthy(_t156) ? _t156 : ((V)(450D))), b_153, ez_152);
return default;
}, 2, "rest", false)).Put("out", Fn((V _self158, int _argc159, V x_165, V loop_166, V _a163, V _a164, V[] _rest160) => {
MC[] _mc178 = _mc;
if (_self158.IsNullish) _self158 = GlobalV;
{
foreach (V _k167 in ForInKeys(k_58)) {
V p_168 = default;
p_168 = _k167;
InvokeC(GetK(k_58, p_168), "sort", ref _mc178[7], Fn((V _arrowThis177, int _argc169, V a_175, V b_176, V _a173, V _a174, V[] _rest170) => {
return ((V)((ToNum(GetI(a_175, 0)) - ToNum(GetI(b_176, 0)))));
}, 2, "", true));
}
}
InvokeC(ev_59, "sort", ref _mc178[8], Fn((V _arrowThis187, int _argc179, V a_185, V b_186, V _a183, V _a184, V[] _rest180) => {
return ((V)((ToNum(GetI(a_185, 0)) - ToNum(GetI(b_186, 0)))));
}, 2, "", true));
return Object_assign((Truthy(loop_166) ? Lit(ref _sh[0], _ln[0], t_61) : Lit(ref _sh[1], _ln[1], t_61)), Lit(ref _sh[2], _ln[2], k_58, ev_59, em_60), (x_165 is var _t188 && Truthy(_t188) ? _t188 : NewObj(0).V));
return default;
}, 2, "out", false)).Put("done", Fn((V _self189, int _argc190, V x_196, V _a193, V _a194, V _a195, V[] _rest191) => {
MC[] _mc197 = _mc;
if (_self189.IsNullish) _self189 = GlobalV;
return InvokeC(o_62, "out", ref _mc197[9], x_196);
return default;
}, 1, "done", false)).Put("loop", Fn((V _self198, int _argc199, V x_205, V _a202, V _a203, V _a204, V[] _rest200) => {
MC[] _mc206 = _mc;
if (_self198.IsNullish) _self198 = GlobalV;
return InvokeC(o_62, "out", ref _mc206[10], x_205, (true ? V.True : V.False));
return default;
}, 1, "loop", false)).V;
return o_62;
return default;
}, 0, "TL", false);
R_8 = GetC(GV("window", ref _ic207[0]), "RiveRig", ref _ic207[1]);
if ((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "REST", ref _ic207[2]))))) {
Call(GV("setTimeout", ref _ic207[3]), V.Undef, boot_208.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_8, "movesV", ref _ic207[4]))) {
return default;
}
SetC(R_8, "movesV", ((V)(1D)), ref _ic207[5]);
REST_9 = GetC(R_8, "REST", ref _ic207[6]);
r2_10 = GetC(R_8, "r2", ref _ic207[7]);
SM_11 = GetC(R_8, "SM", ref _ic207[8]);
TAU_12 = (System.Math.PI * 2D);
S_14 = Fn((V _arrowThis216, int _argc209, V s_215, V _a212, V _a213, V _a214, V[] _rest210) => {
return (LtN(s_215, 0D) ? Lit(ref _sh[3], _ln[3], ((V)("armL")), ((V)("hLx")), ((V)("hLy")), ((V)("hLz")), ((V)("earL")), ((V)("winkL")), ((V)("footL")), ((V)("eyeL")), ((V)("pawL"))) : Lit(ref _sh[4], _ln[4], ((V)("armR")), ((V)("hRx")), ((V)("hRy")), ((V)("hRz")), ((V)("earR")), ((V)("winkR")), ((V)("footR")), ((V)("eyeR")), ((V)("pawR"))));
}, 1, "", true);
hand_15 = Fn((V _arrowThis227, int _argc217, V s_223, V inX_224, V y_225, V z_226, V[] _rest218) => {
IC[] _ic230 = _ic;
V k_228 = default;
V q_229 = default;
k_228 = Call(S_14, V.Undef, s_223);
q_229 = NewObj(2).PutK(GetC(k_228, "hx", ref _ic230[9]), (LtN(s_223, 0D) ? inX_224 : ((V)((-ToNum(inX_224)))))).PutK(GetC(k_228, "hy", ref _ic230[10]), y_225).V;
if (!z_226.IsNullish) {
SetK(q_229, GetC(k_228, "hz", ref _ic230[11]), z_226);
}
return q_229;
return default;
}, 4, "", true);
both_16 = Fn((V _arrowThis240, int _argc231, V inX_237, V y_238, V z_239, V _a236, V[] _rest232) => {
return Object_assign(Call(hand_15, V.Undef, ((V)((-1D))), inX_237, y_238, z_239), Call(hand_15, V.Undef, ((V)(1D)), inX_237, y_238, z_239));
}, 3, "", true);
o_17 = Fn((V _arrowThis248, int _argc241, V _a243, V _a244, V _a245, V _a246, V[] _rest242) => {
IC[] _ic249 = _ic;
V a_247 = default;
a_247 = RestArgs(0, _argc241, _a243, _a244, _a245, _a246, _rest242);
return InvokeSpread(GV("Object", ref _ic249[12]), "assign", new ArrBuilder().Add(NewObj(0).V).Spread(a_247).V);
}, 1, "", true);
ST_18 = NewObj(0).V;
SetC(ST_18, "idle_look", InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc250[11], ((V)(240D)), Lit(ref _sh[16], _ln[16], ((V)((-0.9)))), ((V)("o"))), "to", ref _mc250[12], ((V)(520D)), Lit(ref _sh[15], _ln[15], ((V)((-34D))), ((V)((-0.4))), ((V)((-1.4))), ((V)((-1.2))), ((V)(2.2)), ((V)((-2D))), ((V)(10D))), ((V)("io"))), "to", ref _mc250[13], ((V)(160D)), Lit(ref _sh[14], _ln[14], ((V)(0D)), ((V)(0.035))), ((V)("io"))), "to", ref _mc250[14], ((V)(220D)), Lit(ref _sh[13], _ln[13], ((V)(0D))), ((V)("io"))), "wait", ref _mc250[15], ((V)(800D))), "e", ref _mc250[16], ((V)("blink"))), "to", ref _mc250[17], ((V)(240D)), Lit(ref _sh[12], _ln[12], ((V)(0.9))), ((V)("o"))), "to", ref _mc250[18], ((V)(700D)), Lit(ref _sh[11], _ln[11], ((V)(34D)), ((V)(0.4)), ((V)(1.4)), ((V)(1.2)), ((V)(2.2)), ((V)(2D)), ((V)((-10D)))), ((V)("io"))), "to", ref _mc250[19], ((V)(160D)), Lit(ref _sh[10], _ln[10], ((V)(0D)), ((V)(0.035))), ((V)("io"))), "to", ref _mc250[20], ((V)(220D)), Lit(ref _sh[9], _ln[9], ((V)(0D))), ((V)("io"))), "wait", ref _mc250[21], ((V)(800D))), "to", ref _mc250[22], ((V)(220D)), Lit(ref _sh[8], _ln[8], ((V)(0D))), ((V)("o"))), "to", ref _mc250[23], ((V)(560D)), Lit(ref _sh[7], _ln[7], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1.6)), ((V)(0D))), ((V)("io"))), "to", ref _mc250[24], ((V)(160D)), Lit(ref _sh[6], _ln[6], ((V)(0D)), ((V)(0.03)))), "rest", ref _mc250[25], ((V)(320D))), "done", ref _mc250[26], Lit(ref _sh[5], _ln[5], ((V)(1D)))), ref _ic207[13]);
{
double BACK_251 = 0;
V nat_252 = default;
V around_253 = default;
BACK_251 = (-16D);
nat_252 = Fn((V _arrowThis261, int _argc254, V k_260, V _a257, V _a258, V _a259, V[] _rest255) => {
MC[] _mc290 = _mc;
V t_262 = default;
V turn_263 = default;
V e_264 = default;
t_262 = Call(TL_13, V.Undef);
turn_263 = Fn((V _arrowThis276, int _argc265, V T_271, V from_272, V to_273, V d1_274, V[] _rest266) => {
MC[] _mc282 = _mc;
IC[] _ic289 = _ic;
double s_277 = 0;
double dir_278 = 0;
double bendTo_279 = 0;
double twTo_280 = 0;
double wg_281 = 0;
V d2_275 = default;
d2_275 = (_argc265 > 4 ? _rest266[0] : V.Undef);
s_277 = Sign((ToNum(to_273) - ToNum(from_272)));
dir_278 = Sign(ToNum(to_273));
bendTo_279 = ((dir_278 * 4D) * ToNum(k_260));
twTo_280 = ((ToNum(to_273) * 0.36) * ToNum(k_260));
wg_281 = ((-s_277) * 14D);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_262, "at", ref _mc282[27], T_271), "to", ref _mc282[28], ((V)(110D)), Lit(ref _sh[20], _ln[20], ((V)((dir_278 * 0.9)))), ((V)("o"))), "e", ref _mc282[29], ((V)("blink"))), "to", ref _mc282[30], d1_274, Lit(ref _sh[19], _ln[19], ((V)((ToNum(Add(from_272, to_273)) / 2D))), ((V)((-0.24))), ((V)((s_277 * 8D))), ((V)(((-s_277) * 8D)))), ((V)("i"))), "to", ref _mc282[31], d2_275, Lit(ref _sh[18], _ln[18], Add(to_273, ((V)((s_277 * 0.08)))), ((V)(0.05)), ((V)(((-s_277) * 3D))), ((V)((s_277 * 3D))), ((V)(((dir_278 * 3D) - bendTo_279)))), ((V)("o"))), "to", ref _mc282[32], ((V)(320D)), Lit(ref _sh[17], _ln[17], to_273, ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_262, "at", ref _mc282[33], Add(T_271, ((V)(200D)))), "to", ref _mc282[34], Add(d1_274, d2_275), Lit(ref _sh[22], _ln[22], ((V)((twTo_280 + ((s_277 * 0.06) * ToNum(k_260))))), ((V)((ToNum(to_273) * 0.07))), ((V)((bendTo_279 + ((s_277 * 1.2) * ToNum(k_260))))), ((V)(wg_281))), ((V)("io"))), "to", ref _mc282[35], ((V)(360D)), Lit(ref _sh[21], _ln[21], ((V)(twTo_280)), ((V)(bendTo_279)), ((V)((wg_281 * 0.4)))), ((V)("io")));
{
V n_283 = default;
V f_284 = default;
double zn_285 = 0;
double zf_286 = 0;
n_283 = Call(S_14, V.Undef, (((V)(dir_278)) is var _t287 && Truthy(_t287) ? _t287 : ((V)(1D))));
f_284 = Call(S_14, V.Undef, ((V)((-ToNum((((V)(dir_278)) is var _t288 && Truthy(_t288) ? _t288 : ((V)(1D))))))));
zn_285 = (NumTruthy(dir_278) ? (BACK_251 * ToNum(k_260)) : 0D);
zf_286 = (NumTruthy(dir_278) ? (2D * ToNum(k_260)) : 0D);
InvokeC(InvokeC(InvokeC(t_262, "at", ref _mc282[36], Add(T_271, ((V)(280D)))), "to", ref _mc282[37], Add(d1_274, d2_275), NewObj(2).PutK(GetC(n_283, "hz", ref _ic289[16]), ((V)((zn_285 * 1.12)))).PutK(GetC(f_284, "hz", ref _ic289[17]), ((V)((zf_286 * 1.3)))).V, ((V)("io"))), "to", ref _mc282[38], ((V)(420D)), NewObj(2).PutK(GetC(n_283, "hz", ref _ic289[14]), ((V)(zn_285))).PutK(GetC(f_284, "hz", ref _ic289[15]), ((V)(zf_286))).V, ((V)("io")));
}
return Add(Add(Add(Add(T_271, ((V)(110D))), d1_274), d2_275), ((V)(320D)));
return default;
}, 5, "", true);
InvokeC(t_262, "to", ref _mc290[39], ((V)(1D)), Lit(ref _sh[23], _ln[23], ((V)(0D))));
e_264 = Call(turn_263, V.Undef, ((V)(250D)), ((V)(0D)), ((V)((-0.78))), ((V)(150D)), ((V)(190D)));
e_264 = Call(turn_263, V.Undef, Add(e_264, ((V)(1000D))), ((V)((-0.78))), ((V)(0.78)), ((V)(190D)), ((V)(230D)));
e_264 = Call(turn_263, V.Undef, Add(e_264, ((V)(1000D))), ((V)(0.78)), ((V)(0D)), ((V)(150D)), ((V)(190D)));
return InvokeC(InvokeC(InvokeC(t_262, "at", ref _mc290[40], Add(e_264, ((V)(260D)))), "rest", ref _mc290[41], ((V)(300D))), "done", ref _mc290[42], Lit(ref _sh[24], _ln[24], ((V)(0.4)), ((V)(0D))));
return default;
}, 1, "", true);
InvokeC(Arr(((V)("mittens")), ((V)("biscuit")), ((V)("prickle")), ((V)("nibbles")), ((V)("quill")), ((V)("poppy")), ((V)("duchess")), ((V)("mamapaws")), ((V)("waffles")), ((V)("truffle")), ((V)("ribbit"))), "forEach", ref _mc250[43], Fn((V _arrowThis298, int _argc291, V key_297, V _a294, V _a295, V _a296, V[] _rest292) => {
SetK(ST_18, ((V)(JsStrBuf.Begin().S("idle_look@").V(key_297).End())), Call(nat_252, V.Undef, ((V)(1D))));
return default;
}, 1, "", true));
around_253 = Fn((V _arrowThis305, int _argc299, V _a301, V _a302, V _a303, V _a304, V[] _rest300) => {
MC[] _mc307 = _mc;
V t_306 = default;
t_306 = Call(TL_13, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_306, "to", ref _mc307[44], ((V)(160D)), Lit(ref _sh[31], _ln[31], ((V)((-0.85)))), ((V)("o"))), "wait", ref _mc307[45], ((V)(260D))), "to", ref _mc307[46], ((V)(160D)), Lit(ref _sh[30], _ln[30], ((V)(0.85))), ((V)("o"))), "wait", ref _mc307[47], ((V)(300D))), "to", ref _mc307[48], ((V)(200D)), Lit(ref _sh[29], _ln[29], ((V)(0D))), ((V)("io"))), "e", ref _mc307[49], ((V)("blink"))), "wait", ref _mc307[50], ((V)(700D))), "to", ref _mc307[51], ((V)(160D)), Lit(ref _sh[28], _ln[28], ((V)((-0.8))), ((V)((-0.6)))), ((V)("o"))), "wait", ref _mc307[52], ((V)(300D))), "to", ref _mc307[53], ((V)(1500D)), Lit(ref _sh[27], _ln[27], ((V)(0.8)), ((V)((-0.55)))), ((V)("io"))), "e", ref _mc307[54], ((V)("blink"))), "wait", ref _mc307[55], ((V)(250D))), "to", ref _mc307[56], ((V)(200D)), Lit(ref _sh[26], _ln[26], ((V)(0D)), ((V)(0.8))), ((V)("io"))), "wait", ref _mc307[57], ((V)(700D))), "to", ref _mc307[58], ((V)(200D)), Lit(ref _sh[25], _ln[25], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_306, "at", ref _mc307[59], ((V)(1080D))), "to", ref _mc307[60], ((V)(380D)), Lit(ref _sh[38], _ln[38], ((V)(9D)), ((V)((-6D))), ((V)(4D))), ((V)("io"))), "wait", ref _mc307[61], ((V)(420D))), "to", ref _mc307[62], ((V)(420D)), Lit(ref _sh[37], _ln[37], ((V)(0D)), ((V)((-0.5))), ((V)(0.06)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc307[63], ((V)(750D)), Lit(ref _sh[36], _ln[36], ((V)(0D)), ((V)(0.12))), ((V)("i"))), "to", ref _mc307[64], ((V)(750D)), Lit(ref _sh[35], _ln[35], ((V)(0.5)), ((V)(0.06))), ((V)("o"))), "wait", ref _mc307[65], ((V)(250D))), "to", ref _mc307[66], ((V)(450D)), Lit(ref _sh[34], _ln[34], ((V)(0D)), ((V)((-0.2))), ((V)(3D)), ((V)(3D))), ((V)("io"))), "wait", ref _mc307[67], ((V)(450D))), "to", ref _mc307[68], ((V)(400D)), Lit(ref _sh[33], _ln[33], ((V)(0D)), ((V)((-8D))), ((V)(4D)), ((V)((-6D))), ((V)(0.6))), ((V)("io"))), "e", ref _mc307[69], ((V)("blink"))), "wait", ref _mc307[70], ((V)(500D))), "to", ref _mc307[71], ((V)(420D)), Lit(ref _sh[32], _ln[32], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_306, "at", ref _mc307[72], ((V)(2000D))), "to", ref _mc307[73], ((V)(500D)), Lit(ref _sh[41], _ln[41], ((V)((-0.22))), ((V)((-0.2))), ((V)(10D))), ((V)("io"))), "to", ref _mc307[74], ((V)(1500D)), Lit(ref _sh[40], _ln[40], ((V)(0.22)), ((V)(0.2)), ((V)((-10D)))), ((V)("io"))), "to", ref _mc307[75], ((V)(600D)), Lit(ref _sh[39], _ln[39], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_306, "at", ref _mc307[76], ((V)(1150D))), "to", ref _mc307[77], ((V)(400D)), Lit(ref _sh[47], _ln[47], ((V)(1.5))), ((V)("io"))), "wait", ref _mc307[78], ((V)(400D))), "to", ref _mc307[79], ((V)(550D)), Lit(ref _sh[46], _ln[46], ((V)((-3.3)))), ((V)("io"))), "to", ref _mc307[80], ((V)(1500D)), Lit(ref _sh[45], _ln[45], ((V)(3.3))), ((V)("io"))), "to", ref _mc307[81], ((V)(600D)), Lit(ref _sh[44], _ln[44], ((V)(0D))), ((V)("io"))), "wait", ref _mc307[82], ((V)(400D))), "to", ref _mc307[83], ((V)(450D)), Lit(ref _sh[43], _ln[43], ((V)((-1.5)))), ((V)("io"))), "wait", ref _mc307[84], ((V)(500D))), "to", ref _mc307[85], ((V)(400D)), Lit(ref _sh[42], _ln[42], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_306, "at", ref _mc307[86], ((V)(2080D))), "to", ref _mc307[87], ((V)(480D)), Lit(ref _sh[50], _ln[50], ((V)((-12D))), ((V)(2D))), ((V)("io"))), "to", ref _mc307[88], ((V)(1500D)), Lit(ref _sh[49], _ln[49], ((V)(2D)), ((V)((-12D)))), ((V)("io"))), "to", ref _mc307[89], ((V)(600D)), Lit(ref _sh[48], _ln[48], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_306, "at", ref _mc307[90], ((V)(2060D))), "to", ref _mc307[91], ((V)(440D)), Lit(ref _sh[53], _ln[53], ((V)((-6D))), ((V)(6D))), ((V)("io"))), "to", ref _mc307[92], ((V)(1500D)), Lit(ref _sh[52], _ln[52], ((V)(6D)), ((V)((-6D)))), ((V)("io"))), "to", ref _mc307[93], ((V)(600D)), Lit(ref _sh[51], _ln[51], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_306, "at", ref _mc307[94], ((V)(4100D))), "to", ref _mc307[95], ((V)(450D)), Lit(ref _sh[55], _ln[55], ((V)(0.025))), ((V)("io"))), "wait", ref _mc307[96], ((V)(450D))), "to", ref _mc307[97], ((V)(400D)), Lit(ref _sh[54], _ln[54], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_306, "at", ref _mc307[98], ((V)(6270D))), "rest", ref _mc307[99], ((V)(320D))), "done", ref _mc307[100], Lit(ref _sh[56], _ln[56], ((V)(0.4)), ((V)(0D)), ((V)(1D))));
return default;
}, 0, "", true);
InvokeC(Arr(((V)("mittens")), ((V)("biscuit")), ((V)("prickle")), ((V)("nibbles")), ((V)("quill")), ((V)("poppy")), ((V)("duchess")), ((V)("mamapaws")), ((V)("waffles")), ((V)("truffle")), ((V)("ribbit"))), "forEach", ref _mc250[101], Fn((V _arrowThis315, int _argc308, V key_314, V _a311, V _a312, V _a313, V[] _rest309) => {
SetK(ST_18, ((V)(JsStrBuf.Begin().S("look@").V(key_314).End())), Call(around_253, V.Undef));
return default;
}, 1, "", true));
SetC(ST_18, "look", Call(around_253, V.Undef), ref _ic207[18]);
}
SetC(ST_18, "idle_yawn", InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(Invoke(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc250[102], ((V)(300D)), Lit(ref _sh[64], _ln[64], ((V)(0.04)), ((V)((-0.1))), ((V)(0.3))), ((V)("io"))), "to", ref _mc250[103], ((V)(650D)), Lit(ref _sh[63], _ln[63], ((V)((-0.1))), ((V)(0.45)), ((V)(0.95)), ((V)(0.8)), ((V)(0.85)), ((V)(100D)), ((V)(100D)), ((V)((-2.7))), ((V)((-2.7))), ((V)((-8D))), ((V)((-8D))), ((V)(0.25)), ((V)(1D))), ((V)("io"))), "osc", ((V)(700D)), ((V)(2D)), Lit(ref _sh[61], _ln[61], ((V)(1.5))), Lit(ref _sh[62], _ln[62], ((V)((-1.5)))), ((V)("s"))), "to", ref _mc250[104], ((V)(550D)), Lit(ref _sh[60], _ln[60], ((V)(0.05)), ((V)((-0.05))), ((V)(0D)), ((V)(1D)), ((V)(0.35)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(4D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "osc", ((V)(520D)), ((V)(2D)), Lit(ref _sh[58], _ln[58], ((V)(0.16)), ((V)(0.3))), Lit(ref _sh[59], _ln[59], ((V)(0D)), ((V)(0.2))), ((V)("s"))), "to", ref _mc250[105], ((V)(300D)), Lit(ref _sh[57], _ln[57], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), "e", ref _mc250[106], ((V)("blink2"))), "wait", ref _mc250[107], ((V)(400D))), "rest", ref _mc250[108], ((V)(400D))), "done", ref _mc250[109]), ref _ic207[19]);
wave_19 = Fn((V _arrowThis323, int _argc316, V s_322, V _a319, V _a320, V _a321, V[] _rest317) => {
MC[] _mc329 = _mc;
IC[] _ic328 = _ic;
V k_324 = default;
V t_325 = default;
V a_326 = default;
V b_327 = default;
k_324 = Call(S_14, V.Undef, s_322);
t_325 = Call(TL_13, V.Undef);
InvokeC(InvokeC(t_325, "to", ref _mc329[110], ((V)(220D)), NewObj(3).PutK(GetC(k_324, "arm", ref _ic328[23]), ((V)((-10D)))).Put("sq", ((V)(0.04))).Put("lx", ((V)((ToNum(s_322) * 0.2)))).V, ((V)("io"))), "to", ref _mc329[111], ((V)(380D)), NewObj(10).PutK(GetC(k_324, "arm", ref _ic328[20]), ((V)(150D))).PutK(GetC(k_324, "hy", ref _ic328[21]), ((V)((-3D)))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.35))).Put("lean", ((V)(((-ToNum(s_322)) * 1.4)))).Put("htilt", ((V)((ToNum(s_322) * 5D)))).Put("sq", ((V)((-0.04)))).Put("turn", ((V)((ToNum(s_322) * 0.15)))).PutK(GetC(k_324, "ear", ref _ic328[22]), ((V)((-8D)))).V, ((V)("o")));
a_326 = GetC(t_325, "t", ref _ic328[24]);
Invoke(t_325, "osc", ((V)(1800D)), ((V)(4D)), NewObj(1).PutK(GetC(k_324, "arm", ref _ic328[25]), ((V)(118D))).V, NewObj(1).PutK(GetC(k_324, "arm", ref _ic328[26]), ((V)(165D))).V, ((V)("io")));
b_327 = GetC(t_325, "t", ref _ic328[27]);
InvokeC(Invoke(InvokeC(t_325, "at", ref _mc329[112], a_326), "osc", ((V)(1800D)), ((V)(3D)), Lit(ref _sh[65], _ln[65], ((V)(16D)), ((V)((-0.01)))), Lit(ref _sh[66], _ln[66], ((V)((-16D))), ((V)((-0.05)))), ((V)("s"))), "at", ref _mc329[113], b_327);
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_325, "wait", ref _mc329[114], ((V)(120D))), "to", ref _mc329[115], ((V)(460D)), NewObj(9).PutK(GetC(k_324, "arm", ref _ic328[28]), ((V)(0D))).PutK(GetC(k_324, "hy", ref _ic328[29]), ((V)(0D))).Put("lean", ((V)(0D))).Put("htilt", ((V)(0D))).Put("sq", ((V)(0.035))).Put("open", ((V)(0D))).Put("turn", ((V)(0D))).Put("wag", ((V)(0D))).PutK(GetC(k_324, "ear", ref _ic328[30]), ((V)(0D))).V, ((V)("io"))), "to", ref _mc329[116], ((V)(260D)), Lit(ref _sh[67], _ln[67], ((V)(0D)), ((V)(0.2)), ((V)(0.4)))), "rest", ref _mc329[117], ((V)(420D))), "done", ref _mc329[118]);
return default;
}, 1, "", true);
SetC(ST_18, "idle_waveL", Call(wave_19, V.Undef, ((V)((-1D)))), ref _ic207[31]);
SetC(ST_18, "idle_waveR", Call(wave_19, V.Undef, ((V)(1D))), ref _ic207[32]);
InvokeC(GetC(R_8, "FIDGETS", ref _ic207[33]), "push", ref _mc250[119], ((V)("idle_look")), ((V)("idle_yawn")), ((V)("idle_waveL")), ((V)("idle_waveR")));
danceB_20 = Fn((V _arrowThis337, int _argc330, V noJump_336, V _a333, V _a334, V _a335, V[] _rest331) => {
MC[] _mc352 = _mc;
IC[] _ic374 = _ic;
V t_338 = default;
double h_339 = 0;
V bt_340 = default;
t_338 = Call(TL_13, V.Undef);
h_339 = 250D;
bt_340 = Fn((V _arrowThis349, int _argc341, V dn_347, V up_348, V _a345, V _a346, V[] _rest342) => {
MC[] _mc351 = _mc;
return InvokeC(InvokeC(t_338, "to", ref _mc351[120], ((V)(h_339)), Call(o_17, V.Undef, Lit(ref _sh[69], _ln[69], ((V)(0.1)), ((V)(0D))), dn_347), ((V)("io"))), "to", ref _mc351[121], ((V)(h_339)), Call(o_17, V.Undef, Lit(ref _sh[68], _ln[68], ((V)((-0.04))), ((V)(1.6))), (up_348 is var _t350 && Truthy(_t350) ? _t350 : NewObj(0).V)), ((V)("o")));
}, 2, "", true);
InvokeC(t_338, "e", ref _mc352[122], ((V)("emit")), ((V)("note")), ((V)("head")));
Call(bt_340, V.Undef, Lit(ref _sh[70], _ln[70], ((V)(4D)), ((V)(2D)), ((V)((-6D))), ((V)(34D)), ((V)(3D)), ((V)(0.2)), ((V)(0.7)), ((V)(0.9))), Lit(ref _sh[71], _ln[71], ((V)(2.5))));
Call(bt_340, V.Undef, Lit(ref _sh[72], _ln[72], ((V)(0D)), ((V)(1D))));
Call(bt_340, V.Undef, Lit(ref _sh[73], _ln[73], ((V)((-4D))), ((V)((-2D))), ((V)(34D)), ((V)((-6D))), ((V)((-3D))), ((V)((-0.2)))), Lit(ref _sh[74], _ln[74], ((V)(2.5))));
Call(bt_340, V.Undef, Lit(ref _sh[75], _ln[75], ((V)(0D)), ((V)((-1D)))));
InvokeC(t_338, "e", ref _mc352[123], ((V)("emit")), ((V)("note")), ((V)("head")));
InvokeC(Arr(((V)((-1D))), ((V)(1D)), ((V)((-1D))), ((V)(1D))), "forEach", ref _mc352[124], Fn((V _arrowThis360, int _argc353, V d_359, V _a356, V _a357, V _a358, V[] _rest354) => {
return Call(bt_340, V.Undef, Lit(ref _sh[76], _ln[76], ((V)(0D)), ((V)(0D)), ((V)((ToNum(d_359) * 2D))), ((V)(0D)), ((V)(0.1)), ((V)((LtN(d_359, 0D) ? 4.5 : 0D))), ((V)((GtN(d_359, 0D) ? 4.5 : 0D))), ((V)((LtN(d_359, 0D) ? 45D : (-12D)))), ((V)((GtN(d_359, 0D) ? 45D : (-12D))))), (LtN(d_359, 0D) ? Lit(ref _sh[77], _ln[77], ((V)(1D))) : Lit(ref _sh[78], _ln[78], ((V)(1D)))));
}, 1, "", true));
InvokeC(t_338, "e", ref _mc352[125], ((V)("emit")), ((V)("note")), ((V)("head")));
InvokeC(Arr(((V)(1D)), ((V)((-1D))), ((V)(1D)), ((V)((-1D)))), "forEach", ref _mc352[128], Fn((V _arrowThis368, int _argc361, V d_367, V _a364, V _a365, V _a366, V[] _rest362) => {
MC[] _mc372 = _mc;
IC[] _ic371 = _ic;
V k_369 = default;
V j_370 = default;
k_369 = Call(S_14, V.Undef, d_367);
j_370 = Call(S_14, V.Undef, ((V)((-ToNum(d_367)))));
InvokeC(InvokeC(t_338, "to", ref _mc372[126], ((V)(130D)), NewObj(14).Put("sq", ((V)(0.17))).Put("lift", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("pitch", ((V)(0D))).Put("tilt", ((V)((ToNum(d_367) * 7D)))).Put("lean", ((V)((ToNum(d_367) * 3D)))).Put("htilt", ((V)(((-ToNum(d_367)) * 4D)))).PutK(GetC(k_369, "arm", ref _ic371[34]), ((V)(150D))).PutK(GetC(k_369, "hy", ref _ic371[35]), ((V)((-4D)))).PutK(GetC(j_370, "arm", ref _ic371[36]), ((V)((-10D)))).PutK(GetC(j_370, "hy", ref _ic371[37]), ((V)(0D))).Put("wide", ((V)(0.3))).Put("hap", ((V)(0D))).V, ((V)("o"))), "to", ref _mc372[127], ((V)(370D)), Lit(ref _sh[79], _ln[79], ((V)(0.12)), ((V)((ToNum(d_367) * 6D)))), ((V)("io")));
return default;
}, 1, "", true));
if (Truthy(noJump_336)) {
V a_373 = default;
InvokeC(InvokeC(t_338, "e", ref _mc352[129], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc352[130], ((V)(250D)), Lit(ref _sh[80], _ln[80], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(6D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.6)), ((V)(0.9))), ((V)("io")));
a_373 = GetC(t_338, "t", ref _ic374[38]);
InvokeC(InvokeC(InvokeC(t_338, "to", ref _mc352[131], ((V)(749D)), Lit(ref _sh[82], _ln[82], ((V)(360D))), ((V)("io"))), "to", ref _mc352[132], ((V)(1D)), Lit(ref _sh[81], _ln[81], ((V)(0D))), ((V)("l"))), "e", ref _mc352[133], ((V)("emit")), ((V)("spark")), ((V)("body")), ((V)(6D)));
InvokeC(InvokeC(t_338, "at", ref _mc352[134], a_373), "to", ref _mc352[135], ((V)(750D)), Lit(ref _sh[83], _ln[83], ((V)(1D)), ((V)(1D)), ((V)(0.4))), ((V)("io")));
} else {
InvokeC(InvokeC(t_338, "e", ref _mc352[136], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc352[137], ((V)(500D)), Lit(ref _sh[84], _ln[84], ((V)(0.22)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-14D))), ((V)((-14D))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(10D))), ((V)("io")));
{
V a_375 = default;
V b_376 = default;
a_375 = GetC(t_338, "t", ref _ic374[39]);
InvokeC(InvokeC(InvokeC(InvokeC(t_338, "to", ref _mc352[138], ((V)(260D)), Lit(ref _sh[88], _ln[88], ((V)((-0.18))), ((V)(120D)), ((V)(120D)), ((V)((-6D))), ((V)((-6D))), ((V)(1D)), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "to", ref _mc352[139], ((V)(480D)), Lit(ref _sh[87], _ln[87], ((V)((-0.05)))), ((V)("io"))), "to", ref _mc352[140], ((V)(120D)), Lit(ref _sh[86], _ln[86], ((V)(0.28))), ((V)("o"))), "to", ref _mc352[141], ((V)(140D)), Lit(ref _sh[85], _ln[85], ((V)((-0.06)))), ((V)("io")));
b_376 = GetC(t_338, "t", ref _ic374[40]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_338, "at", ref _mc352[142], a_375), "to", ref _mc352[143], ((V)(430D)), Lit(ref _sh[92], _ln[92], ((V)(15D))), ((V)("o"))), "to", ref _mc352[144], ((V)(430D)), Lit(ref _sh[91], _ln[91], ((V)(0D))), ((V)("i"))), "at", ref _mc352[145], Add(a_375, ((V)(60D)))), "to", ref _mc352[146], ((V)(760D)), Lit(ref _sh[90], _ln[90], ((V)(360D))), ((V)("io"))), "to", ref _mc352[147], ((V)(1D)), Lit(ref _sh[89], _ln[89], ((V)(0D))), ((V)("l"))), "at", ref _mc352[148], b_376), "e", ref _mc352[149], ((V)("emit")), ((V)("spark")), ((V)("body")), ((V)(6D)));
}
}
InvokeC(t_338, "to", ref _mc352[150], ((V)(500D)), Lit(ref _sh[93], _ln[93], ((V)(0.04)), ((V)(75D)), ((V)(75D)), ((V)(0.3)), ((V)(1D))), ((V)("o")));
InvokeC(t_338, "e", ref _mc352[151], ((V)("emit")), ((V)("note")), ((V)("head")));
InvokeC(Arr(((V)(1D)), ((V)((-1D))), ((V)(1D))), "forEach", ref _mc352[152], Fn((V _arrowThis384, int _argc377, V d_383, V _a380, V _a381, V _a382, V[] _rest378) => {
return Call(bt_340, V.Undef, Lit(ref _sh[94], _ln[94], ((V)(0.09)), ((V)((-0.25))), ((V)((GtN(d_383, 0D) ? 22D : 6D))), ((V)((GtN(d_383, 0D) ? 6D : 22D))), ((V)((ToNum(d_383) * 3D))), ((V)((ToNum(d_383) * 0.15))), ((V)((ToNum(d_383) * 1.5))), ((V)(0D)), ((V)(0.15))), Lit(ref _sh[95], _ln[95], ((V)((-0.02))), ((V)(1D))));
}, 1, "", true));
InvokeC(InvokeC(t_338, "to", ref _mc352[153], ((V)(h_339)), Lit(ref _sh[96], _ln[96], ((V)(0.09)), ((V)((-0.25))), ((V)(6D)), ((V)(22D)), ((V)((-3D))), ((V)((-0.15))), ((V)((-1.5)))), ((V)("io"))), "rest", ref _mc352[154], ((V)(h_339)), ((V)("io")));
return InvokeC(t_338, "loop", ref _mc352[155]);
return default;
}, 1, "", true);
SetC(ST_18, "dance", Call(danceB_20, V.Undef, (false ? V.True : V.False)), ref _ic207[41]);
SetC(ST_18, "dance@mittens", Call(danceB_20, V.Undef, (true ? V.True : V.False)), ref _ic207[42]);
{
V DS_385 = default;
DS_385 = SetC(R_8, "DESC", (GetC(R_8, "DESC", ref _ic207[43]) is var _t386 && Truthy(_t386) ? _t386 : NewObj(0).V), ref _ic207[44]);
SetC(SetC(DS_385, "mittens", (GetC(DS_385, "mittens", ref _ic207[45]) is var _t387 && Truthy(_t387) ? _t387 : NewObj(0).V), ref _ic207[46]), "dance", Arr(((V)("Signature dance")), ((V)("Two-step, running man, the Woah, a whip spin right then one back to the left, Billy Bounce."))), ref _ic207[47]);
}
HOLD_21 = Lit(ref _sh[99], _ln[99], Lit(ref _sh[97], _ln[97], Call(both_16, V.Undef, ((V)(7D)), ((V)((-6D)))), Call(both_16, V.Undef, ((V)(10D)), ((V)((-13D))))), Lit(ref _sh[98], _ln[98], Call(hand_15, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-8D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-15D))))));
chew_22 = Fn((V _arrowThis397, int _argc388, V t_394, V n_395, V big_396, V _a393, V[] _rest389) => {
return Invoke(t_394, "osc", ((V)((ToNum(n_395) * 260D))), n_395, Lit(ref _sh[100], _ln[100], ((V)(0.24)), ((V)((Truthy(big_396) ? 1D : 0.65))), ((V)(2.5)), ((V)(0.025)), ((V)(0.85))), Lit(ref _sh[101], _ln[101], ((V)(0.02)), ((V)((Truthy(big_396) ? 0.85 : 0.5))), ((V)((-2.5))), ((V)(0D)), ((V)(1D))), ((V)("s")));
}, 3, "", true);
gulp_23 = Fn((V _arrowThis405, int _argc398, V t_404, V _a401, V _a402, V _a403, V[] _rest399) => {
MC[] _mc406 = _mc;
return InvokeC(InvokeC(InvokeC(t_404, "to", ref _mc406[156], ((V)(150D)), Lit(ref _sh[103], _ln[103], ((V)(0D)), ((V)(0.06)), ((V)(0.18)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "e", ref _mc406[157], ((V)("gulp"))), "to", ref _mc406[158], ((V)(220D)), Lit(ref _sh[102], _ln[102], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "", true);
bite_24 = Fn((V _arrowThis416, int _argc407, V t_413, V H_414, V last_415, V _a412, V[] _rest408) => {
MC[] _mc418 = _mc;
IC[] _ic417 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(t_413, "to", ref _mc418[159], ((V)(300D)), Call(o_17, V.Undef, GetC(H_414, "mouth", ref _ic417[48]), Lit(ref _sh[105], _ln[105], ((V)(0.75)), ((V)((-0.1))), ((V)(0.4)), ((V)(0.4)), ((V)(0D)), ((V)(0.15)))), ((V)("io"))), "to", ref _mc418[160], ((V)(90D)), Lit(ref _sh[104], _ln[104], ((V)(0D)), ((V)(0.07)), ((V)(4D)), ((V)(4D))), ((V)("o"))), "e", ref _mc418[161], ((V)("bite"))), "e", ref _mc418[162], ((V)("emit")), ((V)("crumb")), ((V)("mouth")));
if (Truthy(last_415)) {
InvokeC(t_413, "e", ref _mc418[163], ((V)("done")));
}
return InvokeC(t_413, "to", ref _mc418[164], ((V)(280D)), Call(o_17, V.Undef, GetC(H_414, "chest", ref _ic417[49]), Lit(ref _sh[106], _ln[106], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.2)), ((V)(0.5)), ((V)(0D)))), ((V)("io")));
return default;
}, 3, "", true);
STYLE_25 = NewObj(9).Put("chomp", Fn((V _self419, int _argc420, V t_426, V H_427, V f_428, V _a425, V[] _rest421) => {
IC[] _ic431 = _ic;
if (_self419.IsNullish) _self419 = GlobalV;
{
double i_429 = 0;
i_429 = 0D;
while (true) {
if (!(Lt(((V)(i_429)), GetC(f_428, "n", ref _ic431[50])))) break;
Call(bite_24, V.Undef, t_426, H_427, ((i_429 == (ToNum(GetC(f_428, "n", ref _ic431[51])) - 1D)) ? V.True : V.False));
Call(chew_22, V.Undef, t_426, (GetC(f_428, "chew", ref _ic431[52]) is var _t432 && Truthy(_t432) ? _t432 : ((V)(3D))));
Call(gulp_23, V.Undef, t_426);
i_429++;
}
}
return default;
}, 3, "chomp", false)).Put("nibble", Fn((V _self433, int _argc434, V t_440, V H_441, V f_442, V _a439, V[] _rest435) => {
MC[] _mc444 = _mc;
IC[] _ic443 = _ic;
if (_self433.IsNullish) _self433 = GlobalV;
InvokeC(t_440, "to", ref _mc444[165], ((V)(320D)), Call(o_17, V.Undef, GetC(H_441, "mouth", ref _ic443[53]), Lit(ref _sh[107], _ln[107], ((V)((-0.05))), ((V)(0.5)))), ((V)("io")));
{
double i_445 = 0;
i_445 = 0D;
while (true) {
if (!(Lt(((V)(i_445)), GetC(f_442, "n", ref _ic443[54])))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_440, "to", ref _mc444[166], ((V)(85D)), Lit(ref _sh[109], _ln[109], ((V)(0.3)), ((V)(0.6)), ((V)(0.02))), ((V)("o"))), "to", ref _mc444[167], ((V)(85D)), Lit(ref _sh[108], _ln[108], ((V)(0D)), ((V)(0D)), ((V)(0.45))), ((V)("io"))), "e", ref _mc444[168], ((V)("bite"))), "e", ref _mc444[169], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(1D)));
i_445++;
}
}
InvokeC(InvokeC(t_440, "e", ref _mc444[170], ((V)("done"))), "to", ref _mc444[171], ((V)(260D)), Call(o_17, V.Undef, GetC(H_441, "chest", ref _ic443[55]), Lit(ref _sh[110], _ln[110], ((V)(0.55)), ((V)(1D)))), ((V)("io")));
Call(chew_22, V.Undef, t_440, ((V)(3D)));
Call(gulp_23, V.Undef, t_440);
return default;
}, 3, "nibble", false)).Put("typewriter", Fn((V _self447, int _argc448, V t_454, V H_455, V f_456, V _a453, V[] _rest449) => {
MC[] _mc461 = _mc;
IC[] _ic458 = _ic;
V m_457 = default;
if (_self447.IsNullish) _self447 = GlobalV;
m_457 = GetC(H_455, "mouth", ref _ic458[56]);
{
double row_459 = 0;
row_459 = 0D;
while (true) {
if (!((row_459 < 2D))) break;
InvokeC(t_454, "to", ref _mc461[172], ((V)(300D)), Call(o_17, V.Undef, m_457, Lit(ref _sh[111], _ln[111], Add(GetC(m_457, "hLx", ref _ic458[57]), ((V)(6D))), Add(GetC(m_457, "hRx", ref _ic458[58]), ((V)(6D))), ((V)((-0.05))), ((V)(0.4)), ((V)(0.15)))), ((V)("io")));
{
double i_462 = 0;
i_462 = 0D;
while (true) {
if (!(Lt(((V)(i_462)), GetC(f_456, "n", ref _ic458[59])))) break;
double p_464 = 0;
p_464 = (6D - (((i_462 + 1D) * 12D) / ToNum(GetC(f_456, "n", ref _ic458[60]))));
InvokeC(InvokeC(InvokeC(InvokeC(t_454, "to", ref _mc461[173], ((V)(110D)), Lit(ref _sh[113], _ln[113], ((V)(0.35)), Add(GetC(m_457, "hLx", ref _ic458[61]), ((V)(p_464))), Add(GetC(m_457, "hRx", ref _ic458[62]), ((V)(p_464))), ((V)(((-p_464) / 32D)))), ((V)("io"))), "to", ref _mc461[174], ((V)(90D)), Lit(ref _sh[112], _ln[112], ((V)(0D)), ((V)(0.03))), ((V)("o"))), "e", ref _mc461[175], ((V)("bite"))), "e", ref _mc461[176], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(1D)));
i_462++;
}
}
InvokeC(InvokeC(InvokeC(t_454, "to", ref _mc461[177], ((V)(170D)), Lit(ref _sh[115], _ln[115], Add(GetC(m_457, "hLx", ref _ic458[63]), ((V)(6D))), Add(GetC(m_457, "hRx", ref _ic458[64]), ((V)(6D))), ((V)(0.2)), ((V)(0D)), ((V)(0.4))), ((V)("o"))), "e", ref _mc461[178], ((V)("ding"))), "to", ref _mc461[179], ((V)(120D)), Lit(ref _sh[114], _ln[114], ((V)(0D))));
row_459++;
}
}
InvokeC(InvokeC(t_454, "e", ref _mc461[180], ((V)("done"))), "to", ref _mc461[181], ((V)(300D)), Call(o_17, V.Undef, GetC(H_455, "chest", ref _ic458[65]), Lit(ref _sh[116], _ln[116], ((V)(0D)), ((V)(0.7)))), ((V)("io")));
Call(chew_22, V.Undef, t_454, ((V)(3D)));
if (Truthy(GetC(f_456, "seed", ref _ic458[66]))) {
InvokeC(InvokeC(InvokeC(t_454, "to", ref _mc461[182], ((V)(160D)), Lit(ref _sh[118], _ln[118], ((V)(0.3)), ((V)(0.45)), ((V)(0.2)), ((V)(0.4))), ((V)("o"))), "e", ref _mc461[183], ((V)("emit")), ((V)("seed")), ((V)("mouth"))), "to", ref _mc461[184], ((V)(220D)), Lit(ref _sh[117], _ln[117], ((V)(0D)), ((V)(1D)), ((V)(0D))));
}
Call(gulp_23, V.Undef, t_454);
return default;
}, 3, "typewriter", false)).Put("lick", Fn((V _self465, int _argc466, V t_472, V H_473, V f_474, V _a471, V[] _rest467) => {
MC[] _mc479 = _mc;
IC[] _ic476 = _ic;
V L_475 = default;
if (_self465.IsNullish) _self465 = GlobalV;
L_475 = Call(o_17, V.Undef, GetC(H_473, "mouth", ref _ic476[67]));
{
foreach (V _k477 in ForInKeys(L_475)) {
V q_478 = default;
q_478 = _k477;
if (Truthy(InvokeC(NewRegExp(RX0, "y$", ""), "test", ref _mc479[185], q_478))) {
OpSetK(L_475, q_478, 0, ((V)(3D)));
}
}
}
InvokeC(t_472, "to", ref _mc479[186], ((V)(320D)), Call(o_17, V.Undef, L_475, Lit(ref _sh[119], _ln[119], ((V)(0.5)))), ((V)("io")));
{
double i_480 = 0;
i_480 = 0D;
while (true) {
if (!(Lt(((V)(i_480)), GetC(f_474, "n", ref _ic476[68])))) break;
InvokeC(InvokeC(InvokeC(t_472, "to", ref _mc479[187], ((V)(170D)), Lit(ref _sh[121], _ln[121], ((V)(1D)), ((V)(0.25)), ((V)((-0.04))), ((V)(0.12)), ((V)(0.5)), ((V)((Truthy(GetC(f_474, "swirl", ref _ic476[69])) ? (NumTruthy((i_480 % 2D)) ? 0.25 : (-0.25)) : 0D)))), ((V)("io"))), "e", ref _mc479[188], ((V)("lick"))), "to", ref _mc479[189], ((V)(230D)), Lit(ref _sh[120], _ln[120], ((V)(0.15)), ((V)((-0.05))), ((V)(0.01)), ((V)(0D))), ((V)("io")));
i_480++;
}
}
InvokeC(t_472, "to", ref _mc479[190], ((V)(200D)), Lit(ref _sh[122], _ln[122], ((V)(0D)), ((V)(0D)), ((V)(0.8)), ((V)(0.8))), ((V)("io")));
if (Truthy(GetC(f_474, "then", ref _ic476[70]))) {
Call(bite_24, V.Undef, t_472, H_473, (true ? V.True : V.False));
Call(chew_22, V.Undef, t_472, ((V)(3D)));
Call(gulp_23, V.Undef, t_472);
} else {
InvokeC(InvokeC(t_472, "e", ref _mc479[191], ((V)("done"))), "to", ref _mc479[192], ((V)(300D)), Call(o_17, V.Undef, GetC(H_473, "chest", ref _ic476[71])), ((V)("io")));
}
return default;
}, 3, "lick", false)).Put("whole", Fn((V _self482, int _argc483, V t_489, V H_490, V _a487, V _a488, V[] _rest484) => {
MC[] _mc492 = _mc;
IC[] _ic491 = _ic;
if (_self482.IsNullish) _self482 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_489, "to", ref _mc492[193], ((V)(320D)), Call(o_17, V.Undef, GetC(H_490, "mouth", ref _ic491[73]), Lit(ref _sh[125], _ln[125], ((V)(1D)), ((V)(1.1)), ((V)(0.1)), ((V)(0.3)))), ((V)("io"))), "to", ref _mc492[194], ((V)(110D)), Lit(ref _sh[124], _ln[124], ((V)(0D)), ((V)(1D)), ((V)(1.1)), ((V)(0.08))), ((V)("o"))), "e", ref _mc492[195], ((V)("bite"))), "e", ref _mc492[196], ((V)("done"))), "to", ref _mc492[197], ((V)(300D)), Call(o_17, V.Undef, GetC(H_490, "chest", ref _ic491[72]), Lit(ref _sh[123], _ln[123], ((V)(0D)), ((V)(0D)), ((V)(1D)))), ((V)("io")));
Call(chew_22, V.Undef, t_489, ((V)(5D)), (true ? V.True : V.False));
Call(gulp_23, V.Undef, t_489);
return default;
}, 2, "whole", false)).Put("slurp", Fn((V _self493, int _argc494, V t_500, V H_501, V f_502, V _a499, V[] _rest495) => {
MC[] _mc506 = _mc;
IC[] _ic507 = _ic;
if (_self493.IsNullish) _self493 = GlobalV;
{
double i_503 = 0;
i_503 = 0D;
while (true) {
if (!((i_503 < 3D))) break;
V a_505 = default;
InvokeC(t_500, "to", ref _mc506[198], ((V)(220D)), Lit(ref _sh[126], _ln[126], ((V)((-0.25))), ((V)(0.6)), ((V)(0.5)), ((V)(0.25))), ((V)("io")));
a_505 = GetC(t_500, "t", ref _ic507[74]);
Invoke(t_500, "osc", ((V)(700D)), ((V)(5D)), Lit(ref _sh[127], _ln[127], ((V)(0.04)), ((V)(0.2)), ((V)(0.42))), Lit(ref _sh[128], _ln[128], ((V)((-0.01))), ((V)(0.28)), ((V)(0.5))), ((V)("s")));
PushC(GetC(f_502, "wins", ref _ic507[76]), ref _mc506[199], Arr(a_505, GetC(t_500, "t", ref _ic507[75])));
InvokeC(t_500, "to", ref _mc506[200], ((V)(120D)), Lit(ref _sh[129], _ln[129], ((V)(0D)), ((V)(1D)), ((V)(0.6)), ((V)(0.05))), ((V)("o")));
Call(chew_22, V.Undef, t_500, ((V)(2D)));
Call(gulp_23, V.Undef, t_500);
i_503++;
}
}
InvokeC(t_500, "e", ref _mc506[201], ((V)("done")));
return default;
}, 3, "slurp", false)).Put("sip", Fn((V _self508, int _argc509, V t_515, V H_516, V f_517, V _a514, V[] _rest510) => {
MC[] _mc520 = _mc;
IC[] _ic518 = _ic;
if (_self508.IsNullish) _self508 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(Invoke(InvokeC(InvokeC(t_515, "to", ref _mc520[202], ((V)(320D)), Call(o_17, V.Undef, (GetC(f_517, "mp", ref _ic518[78]) is var _t519 && Truthy(_t519) ? _t519 : GetC(H_516, "mouth", ref _ic518[79])), Lit(ref _sh[135], _ln[135], ((V)((-0.05))))), ((V)("io"))), "to", ref _mc520[203], ((V)(160D)), Lit(ref _sh[134], _ln[134], ((V)(0.42)), ((V)(0.1)), ((V)((-0.4)))), ((V)("o"))), "em", ((V)(1800D)), ((V)(450D)), ((V)("bubble")), ((V)("mouth")), ((V)(1D))), "osc", ((V)(1800D)), ((V)(6D)), Lit(ref _sh[132], _ln[132], ((V)((-0.5))), ((V)(0.03))), Lit(ref _sh[133], _ln[133], ((V)((-0.3))), ((V)(0D))), ((V)("s"))), "to", ref _mc520[204], ((V)(140D)), Lit(ref _sh[131], _ln[131], ((V)((-0.6))), ((V)(0.06)), ((V)(0.4))), ((V)("o"))), "e", ref _mc520[205], ((V)("crumple"))), "to", ref _mc520[206], ((V)(260D)), Call(o_17, V.Undef, GetC(H_516, "chest", ref _ic518[77]), Lit(ref _sh[130], _ln[130], ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "wait", ref _mc520[207], ((V)(300D))), "e", ref _mc520[208], ((V)("done")));
return default;
}, 3, "sip", false)).Put("big", Fn((V _self521, int _argc522, V t_528, V H_529, V _a526, V _a527, V[] _rest523) => {
MC[] _mc531 = _mc;
IC[] _ic530 = _ic;
if (_self521.IsNullish) _self521 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_528, "to", ref _mc531[209], ((V)(380D)), Call(o_17, V.Undef, GetC(H_529, "mouth", ref _ic530[81]), Lit(ref _sh[138], _ln[138], ((V)(1D)), ((V)(1.45)), ((V)(0.15)), ((V)((-6D))), ((V)(0.5)), ((V)((-0.05))))), ((V)("io"))), "wait", ref _mc531[210], ((V)(150D))), "to", ref _mc531[211], ((V)(110D)), Lit(ref _sh[137], _ln[137], ((V)(0D)), ((V)(1D)), ((V)(0.1)), ((V)(1.2)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "e", ref _mc531[212], ((V)("bite"))), "e", ref _mc531[213], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(5D))), "to", ref _mc531[214], ((V)(300D)), Call(o_17, V.Undef, GetC(H_529, "chest", ref _ic530[80]), Lit(ref _sh[136], _ln[136], ((V)(0D)))), ((V)("io")));
Call(chew_22, V.Undef, t_528, ((V)(6D)), (true ? V.True : V.False));
Call(gulp_23, V.Undef, t_528);
Call(bite_24, V.Undef, t_528, H_529, (true ? V.True : V.False));
Call(chew_22, V.Undef, t_528, ((V)(3D)));
Call(gulp_23, V.Undef, t_528);
return default;
}, 2, "big", false)).Put("gobble", Fn((V _self532, int _argc533, V t_539, V H_540, V f_541, V _a538, V[] _rest534) => {
MC[] _mc545 = _mc;
IC[] _ic544 = _ic;
if (_self532.IsNullish) _self532 = GlobalV;
{
double i_542 = 0;
i_542 = 0D;
while (true) {
if (!(Lt(((V)(i_542)), GetC(f_541, "n", ref _ic544[82])))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_539, "to", ref _mc545[215], ((V)(160D)), Call(o_17, V.Undef, GetC(H_540, "mouth", ref _ic544[83]), Lit(ref _sh[140], _ln[140], ((V)(0.85)), ((V)((-0.1))))), ((V)("io"))), "to", ref _mc545[216], ((V)(70D)), Lit(ref _sh[139], _ln[139], ((V)(0D)), ((V)(0.06)), ((V)(0.7))), ((V)("o"))), "e", ref _mc545[217], ((V)("bite"))), "e", ref _mc545[218], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(2D)));
if ((i_542 == (ToNum(GetC(f_541, "n", ref _ic544[84])) - 1D))) {
InvokeC(t_539, "e", ref _mc545[219], ((V)("done")));
}
InvokeC(t_539, "to", ref _mc545[220], ((V)(160D)), Call(o_17, V.Undef, GetC(H_540, "chest", ref _ic544[85]), Lit(ref _sh[141], _ln[141], ((V)(0D)))), ((V)("io")));
Call(chew_22, V.Undef, t_539, ((V)(1D)));
i_542++;
}
}
Call(gulp_23, V.Undef, t_539);
return default;
}, 3, "gobble", false)).V;
REACT_26 = NewObj(5).Put("yum", Fn((V _self546, int _argc547, V t_553, V _a550, V _a551, V _a552, V[] _rest548) => {
MC[] _mc556 = _mc;
IC[] _ic557 = _ic;
V a_554 = default;
V b_555 = default;
if (_self546.IsNullish) _self546 = GlobalV;
InvokeC(t_553, "to", ref _mc556[221], ((V)(320D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(10D)), ((V)(1D))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[142], _ln[142], ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(0.03)), ((V)(0.1)))), ((V)("io")));
a_554 = GetC(t_553, "t", ref _ic557[86]);
Invoke(t_553, "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[143], _ln[143], ((V)(13D)), ((V)(3D)), ((V)(4D)), ((V)(1D))), Lit(ref _sh[144], _ln[144], ((V)(8D)), ((V)((-1D))), ((V)((-4D))), ((V)((-1D)))), ((V)("s")));
b_555 = GetC(t_553, "t", ref _ic557[87]);
InvokeC(Invoke(InvokeC(t_553, "at", ref _mc556[222], a_554), "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[145], _ln[145], ((V)(16D))), Lit(ref _sh[146], _ln[146], ((V)((-16D)))), ((V)("s"))), "at", ref _mc556[223], b_555);
InvokeC(InvokeC(InvokeC(InvokeC(t_553, "to", ref _mc556[224], ((V)(200D)), Lit(ref _sh[150], _ln[150], ((V)(0.12)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc556[225], ((V)(220D)), Lit(ref _sh[149], _ln[149], ((V)((-0.1))), ((V)(7D)), ((V)(40D)), ((V)(40D))), ((V)("o"))), "to", ref _mc556[226], ((V)(240D)), Lit(ref _sh[148], _ln[148], ((V)(0D)), ((V)(0.18))), ((V)("i"))), "to", ref _mc556[227], ((V)(220D)), Lit(ref _sh[147], _ln[147], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", false)).Put("love", Fn((V _self558, int _argc559, V t_565, V _a562, V _a563, V _a564, V[] _rest560) => {
MC[] _mc566 = _mc;
if (_self558.IsNullish) _self558 = GlobalV;
InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_565, "to", ref _mc566[228], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(2D)), ((V)((-18D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-18D)))), Lit(ref _sh[154], _ln[154], ((V)(1D)), ((V)(0.8)), ((V)(1D)), ((V)(0.03)))), ((V)("io"))), "e", ref _mc566[229], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))), "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[152], _ln[152], ((V)(6D)), ((V)(1.4)), ((V)(1D))), Lit(ref _sh[153], _ln[153], ((V)((-6D))), ((V)((-1.4))), ((V)((-1D)))), ((V)("s"))), "e", ref _mc566[230], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))), "to", ref _mc566[231], ((V)(300D)), Lit(ref _sh[151], _ln[151], ((V)(0D)), ((V)(0D)), ((V)(0D))));
return default;
}, 1, "love", false)).Put("spicy", Fn((V _self567, int _argc568, V t_574, V _a571, V _a572, V _a573, V[] _rest569) => {
MC[] _mc577 = _mc;
IC[] _ic578 = _ic;
V a_575 = default;
V b_576 = default;
if (_self567.IsNullish) _self567 = GlobalV;
Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_574, "to", ref _mc577[232], ((V)(150D)), Lit(ref _sh[157], _ln[157], ((V)(1D)), ((V)(0.2)), ((V)((-0.05)))), ((V)("o"))), "wait", ref _mc577[233], ((V)(350D))), "to", ref _mc577[234], ((V)(500D)), Lit(ref _sh[156], _ln[156], ((V)(1D)), ((V)(0.6)), ((V)((-10D))), ((V)((-10D)))), ((V)("io"))), "e", ref _mc577[235], ((V)("emit")), ((V)("steam")), ((V)("earL")), ((V)(3D))), "e", ref _mc577[236], ((V)("emit")), ((V)("steam")), ((V)("earR")), ((V)(3D))), "to", ref _mc577[237], ((V)(200D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(12D)), ((V)((-14D)))), Lit(ref _sh[155], _ln[155], ((V)(1D)), ((V)(0.5)), ((V)(0.8)))), ((V)("io"))), "em", ((V)(1500D)), ((V)(200D)), ((V)("steam")), ((V)("head")), ((V)(1D)));
a_575 = GetC(t_574, "t", ref _ic578[88]);
Invoke(t_574, "osc", ((V)(1500D)), ((V)(6D)), Lit(ref _sh[158], _ln[158], ((V)((-16D))), ((V)(1D))), Lit(ref _sh[159], _ln[159], ((V)((-8D))), ((V)(0.7))), ((V)("io")));
b_576 = GetC(t_574, "t", ref _ic578[89]);
InvokeC(Invoke(InvokeC(t_574, "at", ref _mc577[238], a_575), "osc", ((V)(1500D)), ((V)(3D)), Lit(ref _sh[160], _ln[160], ((V)(4D)), ((V)((-0.06)))), Lit(ref _sh[161], _ln[161], ((V)(0D)), ((V)(0.08))), ((V)("io"))), "at", ref _mc577[239], b_576);
InvokeC(InvokeC(InvokeC(t_574, "to", ref _mc577[240], ((V)(400D)), Lit(ref _sh[163], _ln[163], ((V)(0.4)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc577[241], ((V)(300D)), Lit(ref _sh[162], _ln[162], ((V)(0D)), ((V)(0.3)))), "wait", ref _mc577[242], ((V)(200D)));
return default;
}, 1, "spicy", false)).Put("sour", Fn((V _self579, int _argc580, V t_586, V _a583, V _a584, V _a585, V[] _rest581) => {
MC[] _mc589 = _mc;
IC[] _ic590 = _ic;
V a_587 = default;
V b_588 = default;
if (_self579.IsNullish) _self579 = GlobalV;
InvokeC(t_586, "to", ref _mc589[243], ((V)(130D)), Lit(ref _sh[164], _ln[164], ((V)(1D)), ((V)(0.4)), ((V)(0.15)), ((V)(0.12)), ((V)(14D)), ((V)(14D)), ((V)((-0.2)))), ((V)("o")));
a_587 = GetC(t_586, "t", ref _ic590[90]);
InvokeC(t_586, "wait", ref _mc589[244], ((V)(1000D)));
b_588 = GetC(t_586, "t", ref _ic590[91]);
InvokeC(Invoke(InvokeC(t_586, "at", ref _mc589[245], a_587), "osc", ((V)(1000D)), ((V)(10D)), Lit(ref _sh[165], _ln[165], ((V)(0.8))), Lit(ref _sh[166], _ln[166], ((V)((-0.8)))), ((V)("l"))), "at", ref _mc589[246], b_588);
InvokeC(InvokeC(Invoke(t_586, "osc", ((V)(700D)), ((V)(3D)), Lit(ref _sh[168], _ln[168], ((V)(0.35))), Lit(ref _sh[169], _ln[169], ((V)((-0.35)))), ((V)("io"))), "to", ref _mc589[247], ((V)(300D)), Lit(ref _sh[167], _ln[167], ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.6)), ((V)(0.5))), ((V)("io"))), "wait", ref _mc589[248], ((V)(200D)));
return default;
}, 1, "sour", false)).Put("freeze", Fn((V _self591, int _argc592, V t_598, V _a595, V _a596, V _a597, V[] _rest593) => {
MC[] _mc601 = _mc;
IC[] _ic602 = _ic;
V a_599 = default;
V b_600 = default;
if (_self591.IsNullish) _self591 = GlobalV;
InvokeC(InvokeC(t_598, "to", ref _mc601[249], ((V)(150D)), Lit(ref _sh[171], _ln[171], ((V)(1D)), ((V)(0.08)), ((V)(0.5))), ((V)("o"))), "to", ref _mc601[250], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)((-1D))), ((V)((-22D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)((-1D))), ((V)((-22D)))), Lit(ref _sh[170], _ln[170], ((V)(30D)), ((V)(30D)), ((V)(16D)), ((V)(16D)))), ((V)("io")));
a_599 = GetC(t_598, "t", ref _ic602[92]);
InvokeC(t_598, "wait", ref _mc601[251], ((V)(1100D)));
b_600 = GetC(t_598, "t", ref _ic602[93]);
InvokeC(Invoke(InvokeC(t_598, "at", ref _mc601[252], a_599), "osc", ((V)(1100D)), ((V)(11D)), Lit(ref _sh[172], _ln[172], ((V)(0.7))), Lit(ref _sh[173], _ln[173], ((V)((-0.7)))), ((V)("l"))), "at", ref _mc601[253], b_600);
InvokeC(InvokeC(t_598, "to", ref _mc601[254], ((V)(400D)), Lit(ref _sh[174], _ln[174], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc601[255], ((V)(300D)));
return default;
}, 1, "freeze", false)).V;
foodProp_27 = Fn((V _arrowThis611, int _argc603, V f_609, V key_610, V _a607, V _a608, V[] _rest604) => {
return Fn((V _arrowThis620, int _argc612, V I_618, V t_619, V _a616, V _a617, V[] _rest613) => {
IC[] _ic629 = _ic;
V c_621 = default;
V W_622 = default;
V x_623 = default;
V y_624 = default;
double nb_625 = 0;
V id_626 = default;
JsStrBuf m_627 = null;
V body_628 = default;
c_621 = GetC(I_618, "ctr", ref _ic629[94]);
W_622 = GetC(I_618, "W", ref _ic629[95]);
if (Truthy((GetC(c_621, "done", ref _ic629[96]) is var _t630 && Truthy(_t630) ? _t630 : (!(Truthy(GetC(W_622, "pawR", ref _ic629[97]))) ? V.True : V.False)))) {
return ((V)(""));
}
x_623 = V.Undef;
y_624 = V.Undef;
if (SEqS(GetC(f_609, "hold", ref _ic629[98]), "two")) {
x_623 = ((V)((ToNum(Add(GetI(GetC(W_622, "pawL", ref _ic629[99]), 0), GetI(GetC(W_622, "pawR", ref _ic629[100]), 0))) / 2D)));
y_624 = ((V)(((ToNum(Add(GetI(GetC(W_622, "pawL", ref _ic629[101]), 1), GetI(GetC(W_622, "pawR", ref _ic629[102]), 1))) / 2D) - (5.5 * ToNum((!GetC(I_618, "foodK", ref _ic629[104]).IsNullish ? GetC(I_618, "foodK", ref _ic629[103]) : ((V)(1D))))))));
} else {
if (Truthy((GetC(f_609, "grip", ref _ic629[105]) is var _t631 && !Truthy(_t631) ? _t631 : GetC(I_618, "gripStick", ref _ic629[106])))) {
V s_632 = default;
double a_633 = 0;
V gx_634 = default;
V gy_635 = default;
s_632 = (GetC(f_609, "sc", ref _ic629[107]) is var _t636 && Truthy(_t636) ? _t636 : ((V)(1.15)));
a_633 = ((ToNum((GetI(GetC(f_609, "grip", ref _ic629[108]), 2) is var _t637 && Truthy(_t637) ? _t637 : ((V)(0D)))) * System.Math.PI) / 180D);
gx_634 = GetI(GetC(f_609, "grip", ref _ic629[109]), 0);
gy_635 = GetI(GetC(f_609, "grip", ref _ic629[110]), 1);
x_623 = ((V)((ToNum(GetI(GetC(W_622, "pawR", ref _ic629[111]), 0)) - (((ToNum(gx_634) * FdLibm.Cos(a_633)) - (ToNum(gy_635) * FdLibm.Sin(a_633))) * ToNum(s_632)))));
y_624 = ((V)((ToNum(GetI(GetC(W_622, "pawR", ref _ic629[112]), 1)) - (((ToNum(gx_634) * FdLibm.Sin(a_633)) + (ToNum(gy_635) * FdLibm.Cos(a_633))) * ToNum(s_632)))));
} else {
x_623 = ((V)((ToNum(GetI(GetC(W_622, "pawR", ref _ic629[113]), 0)) - 2.5)));
y_624 = ((V)((ToNum(GetI(GetC(W_622, "pawR", ref _ic629[114]), 1)) - (6D * ToNum((!GetC(I_618, "foodK1", ref _ic629[118]).IsNullish ? GetC(I_618, "foodK1", ref _ic629[115]) : (!GetC(I_618, "foodK", ref _ic629[117]).IsNullish ? GetC(I_618, "foodK", ref _ic629[116]) : ((V)(1D)))))))));
}
}
if (Truthy(((GetC(I_618, "foodMid", ref _ic629[119]) is var _t638 && !Truthy(_t638) ? _t638 : GetC(W_622, "pawL", ref _ic629[120])) is var _t640 && !Truthy(_t640) ? _t640 : (!(Truthy((GetC(f_609, "grip", ref _ic629[121]) is var _t639 && !Truthy(_t639) ? _t639 : GetC(I_618, "gripStick", ref _ic629[122])))) ? V.True : V.False)))) {
x_623 = ((V)((ToNum(Add(GetI(GetC(W_622, "pawL", ref _ic629[123]), 0), GetI(GetC(W_622, "pawR", ref _ic629[124]), 0))) / 2D)));
y_624 = ((V)((ToNum(Add(GetI(GetC(W_622, "pawL", ref _ic629[125]), 1), GetI(GetC(W_622, "pawR", ref _ic629[126]), 1))) / 2D)));
}
if (Truthy((GetC(I_618, "foodDY", ref _ic629[127]) is var _t641 && !Truthy(_t641) ? _t641 : GetK(GetC(I_618, "foodDY", ref _ic629[128]), key_610)))) {
y_624 = Add(y_624, GetK(GetC(I_618, "foodDY", ref _ic629[129]), key_610));
}
nb_625 = Min(ToNum((GetC(c_621, "bite", ref _ic629[130]) is var _t642 && Truthy(_t642) ? _t642 : ((V)(0D)))), ToNum((Truthy(GetC(f_609, "bm", ref _ic629[132])) ? GetLen(GetC(f_609, "bm", ref _ic629[131])) : ((V)(0D)))));
id_626 = ((V)(JsStrBuf.Begin().S("bm").V(GetC(I_618, "u", ref _ic629[133])).V(key_610).End()));
m_627 = JsStrBuf.Local("");
if (NumTruthy(nb_625)) {
m_627.Set(JsStrBuf.Begin().S("<mask id=\"").V(id_626).S("\" maskUnits=\"userSpaceOnUse\" x=\"-30\" y=\"-30\" width=\"60\" height=\"60\"><rect x=\"-30\" y=\"-30\" width=\"60\" height=\"60\" fill=\"#fff\"/>").End());
{
double i_643 = 0;
i_643 = 0D;
while (true) {
if (!((i_643 < nb_625))) break;
V b_645 = default;
b_645 = GetIdx(GetC(f_609, "bm", ref _ic629[134]), i_643);
m_627.S("<circle cx=\"").V(GetI(b_645, 0)).S("\" cy=\"").V(GetI(b_645, 1)).S("\" r=\"").V(GetI(b_645, 2)).S("\" fill=\"#000\"/>");
i_643++;
}
}
m_627.S("</mask>");
}
body_628 = (string.Equals(Typeof(GetC(f_609, "svg", ref _ic629[136])), "function") ? Invoke(f_609, "svg", I_618, t_619, c_621, x_623, y_624, f_609) : GetC(f_609, "svg", ref _ic629[135]));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(r2_10, V.Undef, x_623)).S(" ").V(Call(r2_10, V.Undef, y_624)).S(") rotate(").V((Truthy((GetC(f_609, "grip", ref _ic629[139]) is var _t648 && !Truthy(_t648) ? _t648 : GetC(I_618, "gripStick", ref _ic629[140]))) ? (GetI(GetC(f_609, "grip", ref _ic629[137]), 2) is var _t646 && Truthy(_t646) ? _t646 : ((V)(0D))) : (GetC(f_609, "rot", ref _ic629[138]) is var _t647 && Truthy(_t647) ? _t647 : ((V)(0D))))).S(") scale(").V(Call(r2_10, V.Undef, ((V)((ToNum(Call(SM_11, V.Undef, ((V)((ToNum(t_619) / 220D))))) * ToNum((GetC(f_609, "sc", ref _ic629[141]) is var _t649 && Truthy(_t649) ? _t649 : ((V)(1.15))))))))).S(")\">").S(m_627.Str).S("<g").S((NumTruthy(nb_625) ? JsStrBuf.Begin().S(" mask=\"url(#").V(id_626).S(")\"").End() : "")).S(">").V(body_628).S("</g></g>").End()));
return default;
}, 2, "", true);
}, 2, "", true);
top_28 = Fn((V _arrowThis660, int _argc650, V n_656, V y_657, V w_658, V r_659, V[] _rest651) => {
return Array_from(Lit(ref _sh[175], _ln[175], n_656), FnTup((V _arrowThis669, int _argc661, V __667, V i_668, V _a665, V _a666, V[] _rest662) => {
return new Tup(Call(r2_10, V.Undef, ((V)(((ToNum(w_658) / 2D) - ((ToNum(i_668) * ToNum(w_658)) / ToNum((((V)((ToNum(n_656) - 1D))) is var _t670 && Truthy(_t670) ? _t670 : ((V)(1D))))))))), y_657, r_659);
}, 2, "", true));
}, 4, "", true);
FOODS_29 = Lit(ref _sh[203], _ln[203], Lit(ref _sh[176], _ln[176], ((V)("Apple")), ((V)("Two paws, three crunchy bites.")), ((V)("two")), ((V)("chomp")), ((V)(3D)), ((V)("yum")), Arr(Arr(((V)(1.5)), ((V)((-5D))), ((V)(2.4))), Arr(((V)((-2.4))), ((V)((-4.4))), ((V)(2.4))), Arr(((V)(3.6)), ((V)((-1.2))), ((V)(2.6)))), ((V)("<circle cx=\"0\" cy=\"0.5\" r=\"5.2\" fill=\"#ff5a5f\"/><path d=\"M-2.2 -3.6 Q0 -2.2 2.2 -3.6\" fill=\"none\" stroke=\"#d93a45\" stroke-width=\"0.8\"/><path d=\"M0 -4 L0.6 -6.4\" stroke=\"#7a4a2a\" stroke-width=\"0.9\" stroke-linecap=\"round\"/><path d=\"M0.6 -5.6 Q3 -7.4 4 -5 Q2 -4.4 0.6 -5.6Z\" fill=\"#6fcf5a\"/><ellipse cx=\"-2\" cy=\"-1.4\" rx=\"1.4\" ry=\"0.9\" fill=\"#ffffff\" opacity=\"0.5\"/>"))), Lit(ref _sh[177], _ln[177], ((V)("Banana")), ((V)("One paw, bites from the tip.")), ((V)("R")), ((V)("chomp")), ((V)(3D)), ((V)("yum")), ((V)((-10D))), Arr(Arr(((V)((-1.6))), ((V)((-6.4))), ((V)(2D))), Arr(((V)((-3D))), ((V)((-3.8))), ((V)(2.2))), Arr(((V)((-4D))), ((V)((-0.8))), ((V)(2.4)))), ((V)("<path d=\"M-5 3 Q-6 -3 -2 -6 Q-1 -6.5 -0.6 -5.6 Q-3.6 -2 -2 3 Q0 6 5 5.6 Q5.6 6.4 4.6 7 Q-2 8 -5 3Z\" fill=\"#ffd84a\" stroke=\"#e0b52a\" stroke-width=\"0.5\"/><path d=\"M-2 -6 L-1.2 -7.4\" stroke=\"#7a5a2a\" stroke-width=\"1\" stroke-linecap=\"round\"/>"))), Lit(ref _sh[178], _ln[178], ((V)("Carrot")), ((V)("Fast rabbit nibbles down the carrot.")), ((V)("two")), ((V)("nibble")), ((V)(8D)), ((V)("yum")), Arr(Arr(((V)(0D)), ((V)((-7D))), ((V)(1.6))), Arr(((V)(0D)), ((V)((-5.4))), ((V)(1.8))), Arr(((V)(0D)), ((V)((-3.6))), ((V)(2D))), Arr(((V)(0D)), ((V)((-1.8))), ((V)(2.1))), Arr(((V)(0D)), ((V)(0D)), ((V)(2.3))), Arr(((V)(0D)), ((V)(1.8)), ((V)(2.4))), Arr(((V)(0D)), ((V)(3.4)), ((V)(2.6))), Arr(((V)(0D)), ((V)(5D)), ((V)(3D)))), ((V)("<path d=\"M-2.6 4 Q0 5 2.6 4 L0.4 -7 Q0 -7.8 -0.4 -7 Z\" fill=\"#ff9a3a\"/><path d=\"M-1.6 0.5 L0.4 0.2 M-1 -2.5 L0.8 -2.8\" stroke=\"#e07a1a\" stroke-width=\"0.5\"/><path d=\"M0 4.4 Q-2.4 8 -1.2 9 Q0 7 0 4.4 Q1 8.6 2.6 8.2 Q1.4 6 0 4.4Z\" fill=\"#6fcf5a\"/>"))), Lit(ref _sh[179], _ln[179], ((V)("Cookie")), ((V)("Crumbly bites, crumbs everywhere, love.")), ((V)("R")), ((V)("chomp")), ((V)(3D)), ((V)("love")), Arr(Arr(((V)(1.5)), ((V)((-4.6))), ((V)(2.3))), Arr(((V)((-2D))), ((V)((-4.2))), ((V)(2.3))), Arr(((V)(3.8)), ((V)((-1.6))), ((V)(2.4)))), ((V)("<circle r=\"5\" fill=\"#e0a75e\"/><circle r=\"5\" fill=\"none\" stroke=\"#c48a45\" stroke-width=\"0.6\"/><circle cx=\"-2\" cy=\"-1.5\" r=\"0.8\" fill=\"#5a3420\"/><circle cx=\"1.8\" cy=\"0.6\" r=\"0.9\" fill=\"#5a3420\"/><circle cx=\"-0.6\" cy=\"2.4\" r=\"0.7\" fill=\"#5a3420\"/><circle cx=\"2.2\" cy=\"-2.6\" r=\"0.6\" fill=\"#5a3420\"/>"))), NewObj(9).Put("label", ((V)("Donut"))).Put("d", ((V)("Peeks through the hole first, then bites."))).Put("hold", ((V)("two"))).Put("style", ((V)("chomp"))).Put("n", ((V)(3D))).Put("react", ((V)("yum"))).Put("bm", Arr(Arr(((V)(1.6)), ((V)((-5D))), ((V)(2.4))), Arr(((V)((-2.6))), ((V)((-4.4))), ((V)(2.4))), Arr(((V)(4.2)), ((V)((-1.4))), ((V)(2.4))))).Put("pre", Fn((V _self671, int _argc672, V t_678, V _a675, V _a676, V _a677, V[] _rest673) => {
MC[] _mc679 = _mc;
if (_self671.IsNullish) _self671 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_678, "to", ref _mc679[256], ((V)(420D)), Lit(ref _sh[183], _ln[183], ((V)(23D)), ((V)((-24D))), ((V)((-2D))), ((V)((-24D))), ((V)(0.6)), ((V)((-0.1))), ((V)(1D)), ((V)(0.05)), ((V)(0.3))), ((V)("io"))), "wait", ref _mc679[257], ((V)(500D))), "to", ref _mc679[258], ((V)(240D)), Lit(ref _sh[182], _ln[182], ((V)(18D)), ((V)((-7D)))), ((V)("io"))), "to", ref _mc679[259], ((V)(240D)), Lit(ref _sh[181], _ln[181], ((V)(23D)), ((V)((-2D)))), ((V)("io"))), "to", ref _mc679[260], ((V)(400D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(7D)), ((V)((-6D)))), Lit(ref _sh[180], _ln[180], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)))), ((V)("io")));
return default;
}, 1, "pre", false)).Put("svg", ((V)("<path fill-rule=\"evenodd\" d=\"M5.4 0 A5.4 5.4 0 1 0 -5.4 0 A5.4 5.4 0 1 0 5.4 0Z M1.7 0 A1.7 1.7 0 1 1 -1.7 0 A1.7 1.7 0 1 1 1.7 0Z\" fill=\"#e8b06a\"/><path fill-rule=\"evenodd\" d=\"M4.7 -0.4 Q4.4 -4.6 0 -4.7 Q-4.4 -4.6 -4.7 -0.4 Q-4.2 2.6 -2.6 2 Q-1 3.4 0 2.2 Q1.6 3.6 2.8 2.2 Q4.4 2.6 4.7 -0.4Z M2.3 0 A2.3 2.3 0 1 1 -2.3 0 A2.3 2.3 0 1 1 2.3 0Z\" fill=\"#ff8fc8\"/><path d=\"M-3 -2.6 l0.8 -0.6 M1.6 -3.4 l0.9 0.3 M3.4 -1 l0.2 0.9 M-3.6 0.6 l0.6 0.6 M-0.6 -3.6 l-0.3 0.8\" stroke=\"#ffffff\" stroke-width=\"0.6\" stroke-linecap=\"round\"/>"))).V, NewObj(9).Put("label", ((V)("Pizza slice"))).Put("d", ((V)("Holds it up high, looks up, then bites."))).Put("hold", ((V)("R"))).Put("style", ((V)("chomp"))).Put("n", ((V)(2D))).Put("react", ((V)("yum"))).Put("bm", Arr(Arr(((V)(0D)), ((V)((-6.4))), ((V)(2.6))), Arr(((V)(0D)), ((V)((-3.4))), ((V)(3D))))).Put("pre", Fn((V _self680, int _argc681, V t_687, V _a684, V _a685, V _a686, V[] _rest682) => {
MC[] _mc688 = _mc;
if (_self680.IsNullish) _self680 = GlobalV;
InvokeC(InvokeC(InvokeC(t_687, "to", ref _mc688[261], ((V)(450D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(10D)), ((V)((-30D)))), Lit(ref _sh[185], _ln[185], ((V)(0.5)), ((V)((-0.9))), ((V)(0.6)), ((V)(30D)))), ((V)("io"))), "wait", ref _mc688[262], ((V)(500D))), "to", ref _mc688[263], ((V)(380D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-8D)))), Lit(ref _sh[184], _ln[184], ((V)(0D)), ((V)(0.3)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
return default;
}, 1, "pre", false)).Put("svg", ((V)("<path d=\"M-4.5 4 L4.5 4 L0 -7 Z\" fill=\"#ffd25a\"/><path d=\"M-5 4 Q0 6.2 5 4 L4.6 5.6 Q0 7.6 -4.6 5.6Z\" fill=\"#d9903a\"/><circle cx=\"-1.2\" cy=\"1.4\" r=\"1.1\" fill=\"#e2483a\"/><circle cx=\"1.4\" cy=\"-1.4\" r=\"0.9\" fill=\"#e2483a\"/><circle cx=\"1.6\" cy=\"2.4\" r=\"0.8\" fill=\"#e2483a\"/>"))).V, Lit(ref _sh[186], _ln[186], ((V)("Ice cream")), ((V)("Four long licks, then a bite of cone.")), ((V)("R")), ((V)("lick")), ((V)(4D)), (true ? V.True : V.False), ((V)("yum")), Arr(Arr(((V)(0D)), ((V)((-6D))), ((V)(3.4))), Arr(((V)(0D)), ((V)((-2.4))), ((V)(3.8)))), Fn((V _arrowThis698, int _argc689, V I_695, V t_696, V c_697, V _a694, V[] _rest690) => {
IC[] _ic700 = _ic;
double k_699 = 0;
k_699 = (1D - (0.07 * Min(4D, ToNum((GetC(c_697, "lick", ref _ic700[142]) is var _t701 && Truthy(_t701) ? _t701 : ((V)(0D)))))));
return ((V)(JsStrBuf.Begin().S("<path d=\"M-3.4 0 L3.4 0 L0 9 Z\" fill=\"#e8b06a\"/><path d=\"M-2.4 1.6 L1.6 5.6 M2.4 1.6 L-1.6 5.6\" stroke=\"#c48a45\" stroke-width=\"0.5\"/><circle cx=\"0\" cy=\"-1.6\" r=\"3.8\" fill=\"#ffc0de\"/><circle cx=\"0\" cy=\"").V(Call(r2_10, V.Undef, ((V)(((-5.2) * k_699))))).S("\" r=\"").V(Call(r2_10, V.Undef, ((V)((3D * k_699))))).S("\" fill=\"#fff4c2\"/>").End()));
return default;
}, 3, "svg", true)), Lit(ref _sh[187], _ln[187], ((V)("Burger")), ((V)("Opens super wide for one huge chomp.")), ((V)("two")), ((V)("big")), ((V)("yum")), Arr(Arr(((V)(0D)), ((V)((-6D))), ((V)(3.6))), Arr(((V)(3.6)), ((V)((-4.6))), ((V)(3.6)))), ((V)("<path d=\"M-6 3.6 L6 3.6 Q6 6.4 3 6.4 L-3 6.4 Q-6 6.4 -6 3.6Z\" fill=\"#e8963a\"/><rect x=\"-6.2\" y=\"1.2\" width=\"12.4\" height=\"2.6\" rx=\"1.3\" fill=\"#7a3a24\"/><path d=\"M-5.6 0.6 L5.6 0.6 L4 2.6 L2.4 1.4 L-5.6 1.6Z\" fill=\"#ffd23a\"/><path d=\"M-6.4 -0.6 Q-4.8 1 -3.2 -0.4 Q-1.6 1 0 -0.4 Q1.6 1 3.2 -0.4 Q4.8 1 6.4 -0.6 L6.4 0.8 L-6.4 0.8Z\" fill=\"#7ad36a\"/><path d=\"M-6 -0.6 Q-6 -6.5 0 -6.5 Q6 -6.5 6 -0.6Z\" fill=\"#f0a64a\"/><path d=\"M-2.4 -4.2 l0.8 -0.3 M1 -5 l0.8 0.2 M3 -3.4 l0.6 -0.5 M-4 -2.6 l0.5 -0.6\" stroke=\"#fff4d6\" stroke-width=\"0.6\" stroke-linecap=\"round\"/>"))), Lit(ref _sh[188], _ln[188], ((V)("Sushi")), ((V)("Pops it in whole, cheeks puffed, love.")), ((V)("two")), ((V)("whole")), ((V)("love")), ((V)("<rect x=\"-4.5\" y=\"-1.5\" width=\"9\" height=\"4.5\" rx=\"2.2\" fill=\"#ffffff\" stroke=\"#e8e0d8\" stroke-width=\"0.4\"/><path d=\"M-4.8 -1 Q-5 -4 0 -4 Q5 -4 4.8 -1 Q0 0 -4.8 -1Z\" fill=\"#ff8a65\"/><path d=\"M-2.5 -3.6 L-1.5 -1 M0.5 -3.9 L1.3 -1.1 M3 -3.4 L3.4 -1.2\" stroke=\"#ffd1bf\" stroke-width=\"0.6\"/><rect x=\"-1.2\" y=\"-4\" width=\"2.4\" height=\"7\" fill=\"#2f4a3a\"/>"))), Lit(ref _sh[189], _ln[189], ((V)("Watermelon")), ((V)("Typewriter bites across, spits a seed.")), ((V)("two")), ((V)("typewriter")), ((V)(5D)), (true ? V.True : V.False), ((V)("yum")), InvokeC(Call(top_28, V.Undef, ((V)(5D)), ((V)((-0.2))), ((V)(10D)), ((V)(2D))), "concat", ref _mc250[264], Call(top_28, V.Undef, ((V)(5D)), ((V)(1.8)), ((V)(9D)), ((V)(2.2)))), ((V)("<path d=\"M-7 0 A7 7 0 0 0 7 0 Z\" fill=\"#7ad36a\"/><path d=\"M-6 0 A6 6 0 0 0 6 0 Z\" fill=\"#ff5a6a\"/><ellipse cx=\"-2.6\" cy=\"2\" rx=\"0.4\" ry=\"0.7\" fill=\"#2a1a30\"/><ellipse cx=\"0\" cy=\"3.4\" rx=\"0.4\" ry=\"0.7\" fill=\"#2a1a30\"/><ellipse cx=\"2.6\" cy=\"2\" rx=\"0.4\" ry=\"0.7\" fill=\"#2a1a30\"/>"))), Lit(ref _sh[190], _ln[190], ((V)("Strawberry")), ((V)("One bite, blushes, hearts.")), ((V)("R")), ((V)("whole")), ((V)("love")), ((V)(0.8)), ((V)("<path d=\"M0 6 Q-5.6 2 -4.6 -2.4 Q-3.6 -4.4 0 -3.6 Q3.6 -4.4 4.6 -2.4 Q5.6 2 0 6Z\" fill=\"#ff4b5c\"/><path d=\"M-3 -3.4 L-1 -5.6 L0 -3.8 L1 -5.6 L3 -3.4 Q0 -2.6 -3 -3.4Z\" fill=\"#5fc24a\"/><circle cx=\"-2\" cy=\"-0.6\" r=\"0.35\" fill=\"#ffe08a\"/><circle cx=\"1.4\" cy=\"0.4\" r=\"0.35\" fill=\"#ffe08a\"/><circle cx=\"-0.4\" cy=\"2.6\" r=\"0.35\" fill=\"#ffe08a\"/><circle cx=\"2.4\" cy=\"-1.8\" r=\"0.35\" fill=\"#ffe08a\"/>"))), Lit(ref _sh[191], _ln[191], ((V)("Cupcake")), ((V)("Licks the frosting, then bites.")), ((V)("two")), ((V)("lick")), ((V)(2D)), (true ? V.True : V.False), ((V)("love")), Arr(Arr(((V)(0D)), ((V)((-5.6))), ((V)(3.4))), Arr(((V)(2.4)), ((V)((-2.6))), ((V)(3.4)))), ((V)("<path d=\"M-4.6 0 L4.6 0 L3.4 6 L-3.4 6Z\" fill=\"#7cc8ff\"/><path d=\"M-2.4 0.4 L-1.8 5.6 M0 0.4 L0 5.6 M2.4 0.4 L1.8 5.6\" stroke=\"#5aa8e8\" stroke-width=\"0.5\"/><path d=\"M-5 0.4 Q-6 -2.6 -3 -3 Q-2.6 -6 0 -5.6 Q2.6 -6 3 -3 Q6 -2.6 5 0.4Z\" fill=\"#ffc0de\"/><circle cx=\"0\" cy=\"-6.4\" r=\"1.4\" fill=\"#ff3b4b\"/>"))), Lit(ref _sh[192], _ln[192], ((V)("Noodles")), ((V)("Slurps long noodles from the bowl.")), ((V)("two")), ((V)("slurp")), ((V)("yum")), Arr(), Fn((V _arrowThis714, int _argc702, V I_708, V t_709, V c_710, V x_711, V[] _rest703) => {
MC[] _mc728 = _mc;
IC[] _ic725 = _ic;
JsStrBuf h_715 = null;
V w_716 = default;
V y_712 = default;
V F_713 = default;
y_712 = (_argc702 > 4 ? _rest703[0] : V.Undef);
F_713 = (_argc702 > 5 ? _rest703[1] : V.Undef);
h_715 = JsStrBuf.Local("<path d=\"M-7 -1 L7 -1 Q6.4 6 0 6.4 Q-6.4 6 -7 -1Z\" fill=\"#ff8fa3\"/><path d=\"M-6 3 L6 3\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.7\"/><path d=\"M-6 -1.2 Q-3 -3 0 -1.4 Q3 -3 6 -1.2\" stroke=\"#ffe08a\" stroke-width=\"1.2\" fill=\"none\"/>");
w_716 = InvokeC(((F_713 is var _t726 && !Truthy(_t726) ? _t726 : GetC(F_713, "wins", ref _ic725[143])) is var _t727 && Truthy(_t727) ? _t727 : GetC(GetC(FOODS_29, "noodles", ref _ic725[144]), "wins", ref _ic725[145])), "find", ref _mc728[265], Fn((V _arrowThis724, int _argc717, V q_723, V _a720, V _a721, V _a722, V[] _rest718) => {
return ((Ge(t_709, GetI(q_723, 0)) && Le(t_709, GetI(q_723, 1))) ? V.True : V.False);
}, 1, "", true));
if (Truthy((w_716 is var _t729 && !Truthy(_t729) ? _t729 : GetC(GetC(I_708, "W", ref _ic725[146]), "mouth", ref _ic725[147])))) {
double u_730 = 0;
double mx_731 = 0;
double my_732 = 0;
double by_733 = 0;
u_730 = ((ToNum(t_709) - ToNum(GetI(w_716, 0))) / (ToNum(GetI(w_716, 1)) - ToNum(GetI(w_716, 0))));
mx_731 = (ToNum(GetI(GetC(GetC(I_708, "W", ref _ic725[148]), "mouth", ref _ic725[149]), 0)) - ToNum(x_711));
my_732 = ((ToNum(GetI(GetC(GetC(I_708, "W", ref _ic725[150]), "mouth", ref _ic725[151]), 1)) - ToNum(y_712)) + 0.5);
by_733 = ((-1.5) + (((my_732 + 1.5) * u_730) * 0.92));
h_715.S("<path d=\"M0 ").V(Call(r2_10, V.Undef, ((V)(by_733)))).S(" Q").V(Call(r2_10, V.Undef, ((V)(((mx_731 * 0.5) + (FdLibm.Sin((ToNum(t_709) / 60D)) * 1.4)))))).S(" ").V(Call(r2_10, V.Undef, ((V)(((by_733 + my_732) / 2D))))).S(" ").V(Call(r2_10, V.Undef, ((V)(mx_731)))).S(" ").V(Call(r2_10, V.Undef, ((V)(my_732)))).S("\" stroke=\"#ffe08a\" stroke-width=\"1.1\" fill=\"none\" stroke-linecap=\"round\"/>");
}
return ((V)(h_715.Str));
return default;
}, 6, "svg", true)), Lit(ref _sh[193], _ln[193], ((V)("Corn on the cob")), ((V)("Typewriter-style rows, ding at each end.")), ((V)("two")), ((V)("typewriter")), ((V)(6D)), ((V)("yum")), InvokeC(Call(top_28, V.Undef, ((V)(6D)), ((V)((-2.6))), ((V)(11D)), ((V)(1.6))), "concat", ref _mc250[266], Call(top_28, V.Undef, ((V)(6D)), ((V)((-0.6))), ((V)(11D)), ((V)(1.8)))), ((V)("<path d=\"M-7 0 L-9.6 -2.6 L-9 2.6Z M7 0 L9.6 -2.6 L9 2.6Z\" fill=\"#9be38a\"/><rect x=\"-7\" y=\"-2.8\" width=\"14\" height=\"5.6\" rx=\"2.8\" fill=\"#ffd84a\"/><path d=\"M-5 -2.6 L-5 2.6 M-2.5 -2.8 L-2.5 2.8 M0 -2.8 L0 2.8 M2.5 -2.8 L2.5 2.8 M5 -2.6 L5 2.6 M-7 0 L7 0\" stroke=\"#f0b52a\" stroke-width=\"0.4\"/>"))), Lit(ref _sh[194], _ln[194], ((V)("Lollipop")), ((V)("Five swirly licks.")), ((V)("R")), ((V)("lick")), ((V)(5D)), (true ? V.True : V.False), ((V)("love")), Arr(((V)(0D)), ((V)(10.5)), ((V)((-30D)))), Fn((V _arrowThis743, int _argc734, V I_740, V t_741, V c_742, V _a739, V[] _rest735) => {
IC[] _ic745 = _ic;
double k_744 = 0;
k_744 = (1D - (0.06 * Min(5D, ToNum((GetC(c_742, "lick", ref _ic745[152]) is var _t746 && Truthy(_t746) ? _t746 : ((V)(0D)))))));
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 3 L0 ").N((Truthy(GetC(I_740, "gripStick", ref _ic745[153])) ? 14D : 10D)).S("\" stroke=\"#ffffff\" stroke-width=\"1.2\" stroke-linecap=\"round\"/><g transform=\"scale(").V(Call(r2_10, V.Undef, ((V)(k_744)))).S(")\"><circle cx=\"0\" cy=\"-1\" r=\"4.6\" fill=\"#ff7fc8\"/><path d=\"M0 -1 m-3 0 a3 3 0 1 1 3 3 a2 2 0 1 1 -2 -2 a1 1 0 1 1 1 1\" stroke=\"#fff\" stroke-width=\"0.9\" fill=\"none\"/></g>").End()));
return default;
}, 3, "svg", true)), NewObj(9).Put("label", ((V)("Fish"))).Put("d", ((V)("Jumps with excitement, then gobbles it up."))).Put("hold", ((V)("two"))).Put("style", ((V)("gobble"))).Put("n", ((V)(4D))).Put("react", ((V)("yum"))).Put("bm", Arr(Arr(((V)((-5D))), ((V)(0D)), ((V)(2.6))), Arr(((V)((-2.4))), ((V)((-0.4))), ((V)(2.8))), Arr(((V)(0.6)), ((V)(0D)), ((V)(2.8))), Arr(((V)(3.6)), ((V)(0D)), ((V)(3D))))).Put("pre", Fn((V _self747, int _argc748, V t_754, V _a751, V _a752, V _a753, V[] _rest749) => {
MC[] _mc755 = _mc;
if (_self747.IsNullish) _self747 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_754, "to", ref _mc755[267], ((V)(160D)), Lit(ref _sh[198], _ln[198], ((V)(0.18))), ((V)("io"))), "to", ref _mc755[268], ((V)(260D)), Lit(ref _sh[197], _ln[197], ((V)((-0.15))), ((V)(9D)), ((V)(1D)), ((V)(40D)), ((V)(40D)), ((V)(0.5))), ((V)("o"))), "to", ref _mc755[269], ((V)(260D)), Lit(ref _sh[196], _ln[196], ((V)(0D)), ((V)(0.2))), ((V)("i"))), "to", ref _mc755[270], ((V)(200D)), Lit(ref _sh[195], _ln[195], ((V)(0D)), ((V)(0.3)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "pre", false)).Put("svg", ((V)("<path d=\"M-6 0 Q-2 -4.6 3.6 -0.4 L7 -3.4 L6.4 0 L7 3.4 L3.6 0.4 Q-2 4.6 -6 0Z\" fill=\"#7cc8ff\"/><path d=\"M-1 -2 Q0 0 -1 2\" stroke=\"#5aa8e8\" stroke-width=\"0.6\" fill=\"none\"/><circle cx=\"-3.6\" cy=\"-0.8\" r=\"0.8\" fill=\"#2a1a30\"/>"))).V, Lit(ref _sh[199], _ln[199], ((V)("Hot pepper")), ((V)("One bite, turns red, steam, fans her tongue.")), ((V)("R")), ((V)("chomp")), ((V)(1D)), ((V)(2D)), ((V)("spicy")), ((V)(20D)), Arr(Arr(((V)(0.5)), ((V)((-3.4))), ((V)(2.4)))), ((V)("<path d=\"M-1 -4 Q4 -3 3 3 Q2 7 -2 8 Q1 4 0 0 Q-0.6 -2.6 -1 -4Z\" fill=\"#ff3b30\"/><path d=\"M-1 -4 Q-2 -6 0 -7\" stroke=\"#4caf50\" stroke-width=\"1.2\" fill=\"none\" stroke-linecap=\"round\"/>"))), Lit(ref _sh[200], _ln[200], ((V)("Lemon")), ((V)("One bite, huge sour pucker, shivers.")), ((V)("R")), ((V)("chomp")), ((V)(1D)), ((V)(1D)), ((V)("sour")), Arr(Arr(((V)(0D)), ((V)((-3.6))), ((V)(2.6)))), ((V)("<path d=\"M-5.4 0 Q-5.4 -4 0 -4 Q5.4 -4 5.4 0 Q5.4 4 0 4 Q-5.4 4 -5.4 0Z M5.2 -0.7 L6.8 0 L5.2 0.7Z M-5.2 -0.7 L-6.8 0 L-5.2 0.7Z\" fill=\"#ffe14a\"/><ellipse cx=\"-1.8\" cy=\"-1.6\" rx=\"1.4\" ry=\"0.7\" fill=\"#ffffff\" opacity=\"0.5\"/>"))), Lit(ref _sh[201], _ln[201], ((V)("Juice box")), ((V)("Sips through the straw, squeezes the box.")), ((V)("R")), ((V)("sip")), ((V)("yum")), Call(hand_15, V.Undef, ((V)(1D)), ((V)(17D)), ((V)((-3D)))), Fn((V _arrowThis765, int _argc756, V I_762, V t_763, V c_764, V _a761, V[] _rest757) => {
IC[] _ic767 = _ic;
double k_766 = 0;
k_766 = (Truthy(GetC(c_764, "crumple", ref _ic767[154])) ? 0.75 : 1D);
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").N(k_766).S(" 1)\"><rect x=\"-3.4\" y=\"-3\" width=\"6.8\" height=\"9\" rx=\"0.8\" fill=\"#9be38a\"/><rect x=\"-2.4\" y=\"0\" width=\"4.8\" height=\"3.6\" rx=\"0.6\" fill=\"#ffffff\"/><circle cx=\"0\" cy=\"1.8\" r=\"1.1\" fill=\"#ff9a3a\"/></g><path d=\"M1.4 -3 L2.4 -8.4\" stroke=\"#ff5cc6\" stroke-width=\"0.9\" stroke-linecap=\"round\"/>").End()));
return default;
}, 3, "svg", true)), Lit(ref _sh[202], _ln[202], ((V)("Popsicle")), ((V)("Licks, bites, brain freeze.")), ((V)("R")), ((V)("lick")), ((V)(3D)), (true ? V.True : V.False), ((V)("freeze")), Arr(Arr(((V)(0D)), ((V)((-6D))), ((V)(3.2)))), ((V)("<rect x=\"-0.8\" y=\"3.6\" width=\"1.6\" height=\"5\" rx=\"0.8\" fill=\"#f0c890\"/><rect x=\"-3.4\" y=\"-6\" width=\"6.8\" height=\"10\" rx=\"3.4\" fill=\"#7cc8ff\"/><rect x=\"-3.4\" y=\"-1\" width=\"6.8\" height=\"5\" rx=\"0\" fill=\"#ff8fc8\"/><rect x=\"-3.4\" y=\"-6\" width=\"6.8\" height=\"10\" rx=\"3.4\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.4\"/>"))));
meal_30 = Fn((V _arrowThis776, int _argc768, V key_774, V f_775, V _a772, V _a773, V[] _rest769) => {
MC[] _mc780 = _mc;
IC[] _ic779 = _ic;
V t_777 = default;
V H_778 = default;
t_777 = Call(TL_13, V.Undef);
H_778 = GetK(HOLD_21, GetC(f_775, "hold", ref _ic779[155]));
InvokeC(InvokeC(InvokeC(InvokeC(t_777, "e", ref _mc780[271], ((V)("food"))), "to", ref _mc780[272], ((V)(320D)), Call(o_17, V.Undef, GetC(H_778, "chest", ref _ic779[156]), Lit(ref _sh[205], _ln[205], ((V)(0.5)), ((V)(0.6)), ((V)((-0.25))), ((V)(0.06)), ((V)((-6D))), ((V)((-6D))))), ((V)("o"))), "to", ref _mc780[273], ((V)(300D)), Lit(ref _sh[204], _ln[204], ((V)(0D)), ((V)(0.7)), ((V)(0.6)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc780[274], ((V)(200D)));
if (Truthy(GetC(f_775, "pre", ref _ic779[157]))) {
InvokeC(f_775, "pre", ref _mc780[275], t_777, H_778);
}
InvokeK(STYLE_25, GetC(f_775, "style", ref _ic779[158]), t_777, H_778, f_775);
InvokeK(REACT_26, GetC(f_775, "react", ref _ic779[159]), t_777);
InvokeC(t_777, "rest", ref _mc780[276], ((V)(450D)));
return InvokeC(t_777, "done", ref _mc780[277], Lit(ref _sh[206], _ln[206], Call(foodProp_27, V.Undef, f_775, key_774)));
return default;
}, 2, "", true);
InvokeC(Object_keys(FOODS_29), "forEach", ref _mc250[278], Fn((V _arrowThis788, int _argc781, V k_787, V _a784, V _a785, V _a786, V[] _rest782) => {
SetK(ST_18, ((V)(JsStrBuf.Begin().S("eat_").V(k_787).End())), Call(meal_30, V.Undef, k_787, GetK(FOODS_29, k_787)));
return default;
}, 1, "", true));
SetC(R_8, "FOODHOLD", NewObj(0).V, ref _ic207[160]);
InvokeC(Object_keys(FOODS_29), "forEach", ref _mc250[279], Fn((V _arrowThis796, int _argc789, V k_795, V _a792, V _a793, V _a794, V[] _rest790) => {
IC[] _ic797 = _ic;
SetK(GetC(R_8, "FOODHOLD", ref _ic797[162]), ((V)(JsStrBuf.Begin().S("eat_").V(k_795).End())), GetC(GetK(FOODS_29, k_795), "hold", ref _ic797[161]));
return default;
}, 1, "", true));
SetC(R_8, "EATLIB", Lit(ref _sh[207], _ln[207], FOODS_29, foodProp_27, HOLD_21, REACT_26), ref _ic207[163]);
toolProp_31 = Fn((V _arrowThis806, int _argc798, V svg_804, V opt_805, V _a802, V _a803, V[] _rest799) => {
return Fn((V _arrowThis815, int _argc807, V I_813, V t_814, V _a811, V _a812, V[] _rest808) => {
MC[] _mc822 = _mc;
IC[] _ic820 = _ic;
V c_816 = default;
V W_817 = default;
Tup P_818 = default;
double sq_819 = 0;
c_816 = GetC(I_813, "ctr", ref _ic820[164]);
W_817 = GetC(I_813, "W", ref _ic820[165]);
if (Truthy((GetC(c_816, "toolgone", ref _ic820[166]) is var _t821 && Truthy(_t821) ? _t821 : (!(Truthy(GetC(W_817, "pawR", ref _ic820[167]))) ? V.True : V.False)))) {
return ((V)(""));
}
P_818 = (SEqS(GetC(opt_805, "hold", ref _ic820[168]), "two") ? new Tup(((V)((ToNum(Add(GetI(GetC(W_817, "pawL", ref _ic820[169]), 0), GetI(GetC(W_817, "pawR", ref _ic820[170]), 0))) / 2D))), ((V)(((ToNum(Add(GetI(GetC(W_817, "pawL", ref _ic820[171]), 1), GetI(GetC(W_817, "pawR", ref _ic820[172]), 1))) / 2D) - 3D)))) : Tup.Of(GetK(W_817, ((V)((SEqS(GetC(opt_805, "hold", ref _ic820[173]), "L") ? "pawL" : "pawR"))))));
sq_819 = (Truthy((GetC(opt_805, "squish", ref _ic820[177]) is var _t823 && !Truthy(_t823) ? _t823 : GetC(GetC(I_813, "ctT", ref _ic820[178]), "squeak", ref _ic820[179]))) ? (1D - (0.3 * Max(0D, (1D - ((ToNum(InvokeC(GV("performance", ref _ic820[174]), "now", ref _mc822[280])) - ToNum(GetC(GetC(I_813, "ctT", ref _ic820[175]), "squeak", ref _ic820[176]))) / 260D))))) : 1D);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(r2_10, V.Undef, Add(P_818.Get(0), (GetC(opt_805, "dx", ref _ic820[180]) is var _t824 && Truthy(_t824) ? _t824 : ((V)(0D)))))).S(" ").V(Call(r2_10, V.Undef, Add(P_818.Get(1), (GetC(opt_805, "dy", ref _ic820[181]) is var _t825 && Truthy(_t825) ? _t825 : ((V)(0D)))))).S(") rotate(").V((GetC(opt_805, "rot", ref _ic820[182]) is var _t826 && Truthy(_t826) ? _t826 : ((V)(0D)))).S(") scale(").V(Call(r2_10, V.Undef, Call(SM_11, V.Undef, ((V)((ToNum(t_814) / 220D)))))).S(" ").V(Call(r2_10, V.Undef, ((V)((ToNum(Call(SM_11, V.Undef, ((V)((ToNum(t_814) / 220D))))) * sq_819))))).S(")\">").V((string.Equals(Typeof(svg_804), "function") ? Call(svg_804, V.Undef, I_813, t_814) : svg_804)).S("</g>").End()));
return default;
}, 2, "", true);
}, 2, "", true);
SPONGE_32 = ((V)("<rect x=\"-4\" y=\"-3\" width=\"8\" height=\"6\" rx=\"2\" fill=\"#ffd84a\" stroke=\"#e8b52a\" stroke-width=\"0.5\"/><circle cx=\"-1.6\" cy=\"-0.8\" r=\"0.6\" fill=\"#e8b52a\"/><circle cx=\"1.4\" cy=\"0.9\" r=\"0.5\" fill=\"#e8b52a\"/><circle cx=\"2\" cy=\"-1.4\" r=\"0.4\" fill=\"#e8b52a\"/><circle cx=\"-2.6\" cy=\"-3\" r=\"1.2\" fill=\"#ffffff\"/><circle cx=\"-0.8\" cy=\"-3.4\" r=\"1\" fill=\"#ffffff\"/>"));
BRUSH_33 = ((V)("<rect x=\"-1\" y=\"-14\" width=\"2\" height=\"13\" rx=\"1\" fill=\"#c88a5a\"/><rect x=\"-3.2\" y=\"-17.5\" width=\"6.4\" height=\"4\" rx=\"1.6\" fill=\"#7cc8ff\"/><path d=\"M-2.6 -17.5 L-2.6 -19.4 M-1 -17.5 L-1 -19.6 M0.6 -17.5 L0.6 -19.6 M2.2 -17.5 L2.2 -19.4\" stroke=\"#ffffff\" stroke-width=\"0.7\"/>"));
DUCK_34 = ((V)("<ellipse cx=\"0\" cy=\"1\" rx=\"5\" ry=\"3.6\" fill=\"#ffd23a\"/><path d=\"M-4.6 0 Q-6.4 -1.8 -5 -3 Q-4.2 -1.2 -3 -1Z\" fill=\"#ffd23a\"/><circle cx=\"2.4\" cy=\"-2.6\" r=\"2.8\" fill=\"#ffd23a\"/><path d=\"M4.8 -2.6 L7.4 -2 L4.8 -1.2Z\" fill=\"#ff9a3a\"/><circle cx=\"3.2\" cy=\"-3.2\" r=\"0.6\" fill=\"#2a1a30\"/><path d=\"M-1.6 0.4 Q0 2 1.6 0.4\" stroke=\"#f0b52a\" stroke-width=\"0.6\" fill=\"none\"/>"));
WAND_35 = ((V)("<path d=\"M0 0 L0 9\" stroke=\"#ff5cc6\" stroke-width=\"1\" stroke-linecap=\"round\"/><circle cx=\"0\" cy=\"-2.4\" r=\"2.6\" fill=\"rgba(220,245,255,0.45)\" stroke=\"#ff5cc6\" stroke-width=\"0.9\"/>"));
FOAM_36 = Arr(Arr(((V)((-12D))), ((V)(4D)), ((V)(5D))), Arr(((V)((-4D))), ((V)((-1D))), ((V)(6D))), Arr(((V)(5D)), ((V)(0D)), ((V)(5.5))), Arr(((V)(13D)), ((V)(5D)), ((V)(4.5))), Arr(((V)(0D)), ((V)(6D)), ((V)(5D))), Arr(((V)((-8D))), ((V)(8D)), ((V)(4D))), Arr(((V)(9D)), ((V)(9D)), ((V)(4D))), Arr(((V)((-15D))), ((V)(10D)), ((V)(3.4))), Arr(((V)(16D)), ((V)(11D)), ((V)(3.2))));
foamFx_37 = Fn((V _arrowThis835, int _argc827, V t0_833, V t1_834, V _a831, V _a832, V[] _rest828) => {
return Fn((V _arrowThis844, int _argc836, V I_842, V t_843, V _a840, V _a841, V[] _rest837) => {
IC[] _ic851 = _ic;
double n_845 = 0;
double fade_846 = 0;
V x_847 = default;
V y_848 = default;
JsStrBuf h_849 = null;
if (Lt(t_843, t0_833)) {
return ((V)(""));
}
n_845 = Min(ToNum(GetLen(FOAM_36)), (System.Math.Floor(((ToNum(t_843) - ToNum(t0_833)) / 260D)) + 1D));
fade_846 = (1D - ToNum(Call(SM_11, V.Undef, ((V)(((ToNum(t_843) - ToNum(t1_834)) / 500D))))));
if ((fade_846 <= 0D)) {
return ((V)(""));
}
{ V _t850 = (GetC(GetC(I_842, "W", ref _ic851[183]), "head", ref _ic851[184]) is var _t852 && Truthy(_t852) ? _t852 : Arr(((V)(50D)), ((V)(17D))));
{ V _t853 = ListOf(_t850);
{ V _t854 = GetIdx(_t853, 0D);
x_847 = _t854; }
{ V _t855 = GetIdx(_t853, 1D);
y_848 = _t855; }
} }
h_849 = JsStrBuf.Local(JsStrBuf.Begin().S("<g opacity=\"").V(Call(r2_10, V.Undef, ((V)(fade_846)))).S("\">").End());
{
double i_856 = 0;
i_856 = 0D;
while (true) {
if (!((i_856 < n_845))) break;
V f_858 = default;
V g_859 = default;
double w_860 = 0;
f_858 = GetIdx(FOAM_36, i_856);
g_859 = Call(SM_11, V.Undef, ((V)((((ToNum(t_843) - ToNum(t0_833)) - (i_856 * 260D)) / 300D))));
w_860 = (FdLibm.Sin(((ToNum(t_843) / 300D) + i_856)) * 0.4);
h_849.S("<circle cx=\"").V(Call(r2_10, V.Undef, Add(x_847, GetI(f_858, 0)))).S("\" cy=\"").V(Call(r2_10, V.Undef, ((V)((ToNum(Add(y_848, GetI(f_858, 1))) - 2D))))).S("\" r=\"").V(Call(r2_10, V.Undef, ((V)(((ToNum(GetI(f_858, 2)) * ToNum(g_859)) + w_860))))).S("\" fill=\"#ffffff\" stroke=\"#d6f2fc\" stroke-width=\"0.6\"/>");
i_856++;
}
}
return ((V)(string.Concat(h_849.Str, "</g>")));
return default;
}, 2, "", true);
}, 2, "", true);
B_38 = NewObj(0).V;
SetC(B_38, "belly", Arr(((V)("Scrub the belly")), ((V)("Sponge circles on her tummy, bubbles.")), Call(Fn((V _arrowThis867, int _argc861, V _a863, V _a864, V _a865, V _a866, V[] _rest862) => {
MC[] _mc871 = _mc;
IC[] _ic872 = _ic;
V t_868 = default;
V a_869 = default;
V b_870 = default;
t_868 = Call(TL_13, V.Undef);
InvokeC(t_868, "to", ref _mc871[281], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(9D)), ((V)(0D))), Lit(ref _sh[208], _ln[208], ((V)((-0.4))), ((V)(0.7)), ((V)(0.5)))), ((V)("io")));
a_869 = GetC(t_868, "t", ref _ic872[185]);
Invoke(Invoke(t_868, "em", ((V)(2600D)), ((V)(200D)), ((V)("bubble")), ((V)("belly")), ((V)(1D))), "osc", ((V)(2600D)), ((V)(6D)), Lit(ref _sh[209], _ln[209], ((V)((-13D))), ((V)(3D)), ((V)(0.8)), ((V)(2D))), Lit(ref _sh[210], _ln[210], ((V)((-6D))), ((V)((-3D))), ((V)((-0.8))), ((V)((-2D)))), ((V)("s")));
b_870 = GetC(t_868, "t", ref _ic872[186]);
InvokeC(Invoke(InvokeC(t_868, "at", ref _mc871[282], a_869), "osc", ((V)(2600D)), ((V)(3D)), Lit(ref _sh[211], _ln[211], ((V)(0.04)), ((V)(0.7))), Lit(ref _sh[212], _ln[212], ((V)(0D)), ((V)(0.3))), ((V)("s"))), "at", ref _mc871[283], b_870);
InvokeC(InvokeC(InvokeC(InvokeC(t_868, "to", ref _mc871[284], ((V)(300D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(9D)), ((V)(0D))), Lit(ref _sh[215], _ln[215], ((V)((-0.1))), ((V)(0.2)))), ((V)("io"))), "osc", ref _mc871[285], ((V)(900D)), ((V)(3D)), Lit(ref _sh[213], _ln[213], ((V)(0.06)), ((V)(1D)), ((V)(1D)), ((V)(0.3))), Lit(ref _sh[214], _ln[214], ((V)(0D)), ((V)(0.1)))), "e", ref _mc871[286], ((V)("toolgone"))), "rest", ref _mc871[287], ((V)(450D)));
return InvokeC(t_868, "done", ref _mc871[288], Lit(ref _sh[217], _ln[217], Call(toolProp_31, V.Undef, SPONGE_32, Lit(ref _sh[216], _ln[216], ((V)((-1D)))))));
return default;
}, 0, "", true), V.Undef)), ref _ic207[187]);
SetC(B_38, "shampoo", Arr(((V)("Shampoo")), ((V)("Rubs her head with both paws, foam piles up.")), Call(Fn((V _arrowThis879, int _argc873, V _a875, V _a876, V _a877, V _a878, V[] _rest874) => {
MC[] _mc883 = _mc;
IC[] _ic884 = _ic;
V t_880 = default;
V a_881 = default;
V b_882 = default;
t_880 = Call(TL_13, V.Undef);
InvokeC(t_880, "to", ref _mc883[289], ((V)(450D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(2D)), ((V)((-31D)))), Lit(ref _sh[218], _ln[218], ((V)(25D)), ((V)(25D)), ((V)(1D)), ((V)(0.6)), ((V)((-0.15))), ((V)(10D)), ((V)(10D)))), ((V)("io")));
a_881 = GetC(t_880, "t", ref _ic884[188]);
Invoke(Invoke(t_880, "em", ((V)(3200D)), ((V)(260D)), ((V)("bubble")), ((V)("head")), ((V)(1D))), "osc", ((V)(3200D)), ((V)(7D)), Lit(ref _sh[219], _ln[219], ((V)((-35D))), ((V)((-28D))), ((V)(3D)), ((V)(0.03))), Lit(ref _sh[220], _ln[220], ((V)((-28D))), ((V)((-35D))), ((V)((-3D))), ((V)(0D))), ((V)("s")));
b_882 = GetC(t_880, "t", ref _ic884[189]);
InvokeC(Invoke(InvokeC(t_880, "at", ref _mc883[290], a_881), "osc", ((V)(3200D)), ((V)(4D)), Lit(ref _sh[221], _ln[221], ((V)(0.15)), ((V)(12D))), Lit(ref _sh[222], _ln[222], ((V)(0D)), ((V)((-12D)))), ((V)("s"))), "at", ref _mc883[291], b_882);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_880, "to", ref _mc883[292], ((V)(400D)), Lit(ref _sh[226], _ln[226], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "osc", ((V)(700D)), ((V)(3D)), Lit(ref _sh[224], _ln[224], ((V)(0.4)), ((V)((-5D)))), Lit(ref _sh[225], _ln[225], ((V)((-0.4))), ((V)(5D))), ((V)("io"))), "e", ref _mc883[293], ((V)("emit")), ((V)("drop")), ((V)("head")), ((V)(6D))), "to", ref _mc883[294], ((V)(300D)), Lit(ref _sh[223], _ln[223], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))), "rest", ref _mc883[295], ((V)(450D)));
return InvokeC(t_880, "done", ref _mc883[296], Lit(ref _sh[227], _ln[227], Call(foamFx_37, V.Undef, ((V)(500D)), Add(b_882, ((V)(300D))))));
return default;
}, 0, "", true), V.Undef)), ref _ic207[190]);
SetC(B_38, "face", Arr(((V)("Wash the face")), ((V)("Paws rub her cheeks, then splash and blink.")), Call(Fn((V _arrowThis891, int _argc885, V _a887, V _a888, V _a889, V _a890, V[] _rest886) => {
MC[] _mc893 = _mc;
V t_892 = default;
t_892 = Call(TL_13, V.Undef);
InvokeC(t_892, "to", ref _mc893[297], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(3D)), ((V)((-17D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(3D)), ((V)((-17D)))), Lit(ref _sh[228], _ln[228], ((V)(0.7)), ((V)(0.6)), ((V)(0.08)), ((V)(0.2)))), ((V)("io")));
Invoke(Invoke(t_892, "em", ((V)(2000D)), ((V)(300D)), ((V)("bubble")), ((V)("nose")), ((V)(1D))), "osc", ((V)(2000D)), ((V)(5D)), Lit(ref _sh[229], _ln[229], ((V)(6D)), ((V)((-20D))), ((V)((-2D))), ((V)((-15D))), ((V)(3D))), Lit(ref _sh[230], _ln[230], ((V)(2D)), ((V)((-15D))), ((V)((-6D))), ((V)((-20D))), ((V)((-3D)))), ((V)("s")));
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_892, "to", ref _mc893[298], ((V)(160D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(7D)), ((V)((-25D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(7D)), ((V)((-25D)))), Lit(ref _sh[236], _ln[236], ((V)(0.06)))), ((V)("o"))), "e", ref _mc893[299], ((V)("emit")), ((V)("splash")), ((V)("nose"))), "to", ref _mc893[300], ((V)(300D)), Lit(ref _sh[235], _ln[235], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc893[301], ((V)(200D)), Lit(ref _sh[234], _ln[234], ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)))), "e", ref _mc893[302], ((V)("blink2"))), "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[232], _ln[232], ((V)(0.35)), ((V)((-4D)))), Lit(ref _sh[233], _ln[233], ((V)((-0.35))), ((V)(4D))), ((V)("io"))), "e", ref _mc893[303], ((V)("emit")), ((V)("drop")), ((V)("eyeL")), ((V)(3D))), "e", ref _mc893[304], ((V)("emit")), ((V)("drop")), ((V)("eyeR")), ((V)(3D))), "to", ref _mc893[305], ((V)(300D)), Lit(ref _sh[231], _ln[231], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))), "rest", ref _mc893[306], ((V)(450D)));
return InvokeC(t_892, "done", ref _mc893[307]);
return default;
}, 0, "", true), V.Undef)), ref _ic207[191]);
SetC(B_38, "back", Arr(((V)("Scrub the back")), ((V)("Reaches behind with a brush, twisting.")), Call(Fn((V _arrowThis900, int _argc894, V _a896, V _a897, V _a898, V _a899, V[] _rest895) => {
MC[] _mc904 = _mc;
IC[] _ic905 = _ic;
V t_901 = default;
V a_902 = default;
V b_903 = default;
t_901 = Call(TL_13, V.Undef);
InvokeC(t_901, "to", ref _mc904[308], ((V)(500D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)((-10D))), ((V)((-8D))), ((V)((-10.5)))), Lit(ref _sh[237], _ln[237], ((V)(150D)), ((V)((-18D))), ((V)(0.9)), ((V)(0.45)), ((V)(0.5)), ((V)(2D)))), ((V)("io")));
a_902 = GetC(t_901, "t", ref _ic905[192]);
Invoke(Invoke(t_901, "em", ((V)(2800D)), ((V)(240D)), ((V)("bubble")), ((V)("sideR")), ((V)(1D))), "osc", ((V)(2800D)), ((V)(6D)), Lit(ref _sh[238], _ln[238], ((V)(135D)), ((V)((-24D))), ((V)(0.03))), Lit(ref _sh[239], _ln[239], ((V)(168D)), ((V)((-12D))), ((V)((-0.02)))), ((V)("s")));
b_903 = GetC(t_901, "t", ref _ic905[193]);
InvokeC(Invoke(InvokeC(t_901, "at", ref _mc904[309], a_902), "osc", ((V)(2800D)), ((V)(4D)), Lit(ref _sh[240], _ln[240], ((V)(0D)), ((V)(2D))), Lit(ref _sh[241], _ln[241], ((V)(2D)), ((V)(0D))), ((V)("s"))), "at", ref _mc904[310], b_903);
InvokeC(InvokeC(InvokeC(t_901, "to", ref _mc904[311], ((V)(450D)), Lit(ref _sh[242], _ln[242], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.8))), ((V)("io"))), "e", ref _mc904[312], ((V)("toolgone"))), "rest", ref _mc904[313], ((V)(450D)));
return InvokeC(t_901, "done", ref _mc904[314], Lit(ref _sh[244], _ln[244], ((V)(0.5)), Call(toolProp_31, V.Undef, BRUSH_33, Lit(ref _sh[243], _ln[243], ((V)(1D)), ((V)(25D))))));
return default;
}, 0, "", true), V.Undef)), ref _ic207[194]);
SetC(B_38, "splash", Arr(((V)("Splash around")), ((V)("Slaps the water with both paws, laughing.")), Call(Fn((V _arrowThis912, int _argc906, V _a908, V _a909, V _a910, V _a911, V[] _rest907) => {
MC[] _mc914 = _mc;
V t_913 = default;
t_913 = Call(TL_13, V.Undef);
InvokeC(t_913, "to", ref _mc914[315], ((V)(250D)), Lit(ref _sh[245], _ln[245], ((V)(1D)), ((V)(1D)), ((V)(0.4))));
{
double i_915 = 0;
i_915 = 0D;
while (true) {
if (!((i_915 < 6D))) break;
V two_917 = default;
two_917 = (((i_915 % 3D) != 1D) ? V.True : V.False);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_913, "to", ref _mc914[316], ((V)(200D)), Lit(ref _sh[247], _ln[247], ((V)((Truthy((two_917 is var _t918 && Truthy(_t918) ? _t918 : ((V)((i_915 % 2D))))) ? 70D : 10D))), ((V)((Truthy((two_917 is var _t919 && Truthy(_t919) ? _t919 : (!(NumTruthy((i_915 % 2D))) ? V.True : V.False))) ? 70D : 10D))), ((V)((-0.05))), ((V)(2D)), ((V)((-6D))), ((V)((-6D)))), ((V)("io"))), "to", ref _mc914[317], ((V)(110D)), Lit(ref _sh[246], _ln[246], ((V)((-12D))), ((V)((-12D))), ((V)(0.12)), ((V)(0D)), ((V)(8D)), ((V)(8D))), ((V)("o"))), "e", ref _mc914[318], ((V)("emit")), ((V)("splash")), ((V)("pawL"))), "e", ref _mc914[319], ((V)("emit")), ((V)("splash")), ((V)("pawR"))), "wait", ref _mc914[320], ((V)(120D)));
i_915++;
}
}
InvokeC(InvokeC(InvokeC(t_913, "to", ref _mc914[321], ((V)(300D)), Lit(ref _sh[250], _ln[250], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.2))), ((V)("io"))), "osc", ref _mc914[322], ((V)(600D)), ((V)(2D)), Lit(ref _sh[248], _ln[248], ((V)(0.05))), Lit(ref _sh[249], _ln[249], ((V)(0D)))), "rest", ref _mc914[323], ((V)(450D)));
return InvokeC(t_913, "done", ref _mc914[324]);
return default;
}, 0, "", true), V.Undef)), ref _ic207[195]);
SetC(B_38, "duck", Arr(((V)("Rubber duck")), ((V)("Squeezes it, it squeaks, it swims, she kisses it.")), Call(Fn((V _arrowThis926, int _argc920, V _a922, V _a923, V _a924, V _a925, V[] _rest921) => {
MC[] _mc928 = _mc;
V t_927 = default;
t_927 = Call(TL_13, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_927, "to", ref _mc928[325], ((V)(350D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(7D)), ((V)((-6D)))), Lit(ref _sh[260], _ln[260], ((V)(0.5)), ((V)((-0.2))), ((V)(0.6)))), ((V)("io"))), "wait", ref _mc928[326], ((V)(200D))), "to", ref _mc928[327], ((V)(120D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(10D)), ((V)((-6D)))), Lit(ref _sh[259], _ln[259], ((V)(0.05)))), ((V)("o"))), "e", ref _mc928[328], ((V)("squeak"))), "to", ref _mc928[329], ((V)(150D)), Lit(ref _sh[258], _ln[258], ((V)(1D)), ((V)((-0.03))), ((V)((-8D))), ((V)((-8D)))), ((V)("o"))), "to", ref _mc928[330], ((V)(300D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(7D)), ((V)((-6D)))), Lit(ref _sh[257], _ln[257], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.3)))), ((V)("io"))), "osc", ref _mc928[331], ((V)(400D)), ((V)(2D)), Lit(ref _sh[255], _ln[255], ((V)(0.05))), Lit(ref _sh[256], _ln[256], ((V)(0D)))), "to", ref _mc928[332], ((V)(120D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(10D)), ((V)((-6D))))), ((V)("o"))), "e", ref _mc928[333], ((V)("squeak"))), "to", ref _mc928[334], ((V)(200D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(7D)), ((V)((-6D))))), ((V)("io"))), "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[253], _ln[253], ((V)(13D)), ((V)((-1D))), ((V)(0.6)), ((V)(0.2))), Lit(ref _sh[254], _ln[254], ((V)(1D)), ((V)((-13D))), ((V)((-0.6))), ((V)((-0.2)))), ((V)("s"))), "to", ref _mc928[335], ((V)(400D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(10D)), ((V)((-12D)))), Lit(ref _sh[252], _ln[252], ((V)(0D)), ((V)(0D)), ((V)((-0.15))), ((V)(0.4)), ((V)(1D)), ((V)(0.6)), ((V)(0D)))), ((V)("io"))), "e", ref _mc928[336], ((V)("emit")), ((V)("heart")), ((V)("mouth")), ((V)(2D))), "wait", ref _mc928[337], ((V)(400D))), "to", ref _mc928[338], ((V)(350D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(7D)), ((V)((-6D)))), Lit(ref _sh[251], _ln[251], ((V)(1D)))), ((V)("io"))), "e", ref _mc928[339], ((V)("toolgone"))), "rest", ref _mc928[340], ((V)(450D)));
return InvokeC(t_927, "done", ref _mc928[341], Lit(ref _sh[262], _ln[262], Call(toolProp_31, V.Undef, DUCK_34, Lit(ref _sh[261], _ln[261], ((V)("two")), (true ? V.True : V.False)))));
return default;
}, 0, "", true), V.Undef)), ref _ic207[196]);
SetC(B_38, "bubbles", Arr(((V)("Blow bubbles")), ((V)("Puffs her cheeks, blows big bubbles, pops one.")), Call(Fn((V _arrowThis935, int _argc929, V _a931, V _a932, V _a933, V _a934, V[] _rest930) => {
MC[] _mc937 = _mc;
V t_936 = default;
t_936 = Call(TL_13, V.Undef);
InvokeC(t_936, "to", ref _mc937[342], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-8D))))), ((V)("io")));
{
double i_938 = 0;
i_938 = 0D;
while (true) {
if (!((i_938 < 3D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_936, "to", ref _mc937[343], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(12D)), ((V)((-13D)))), Lit(ref _sh[265], _ln[265], ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "to", ref _mc937[344], ((V)(450D)), Lit(ref _sh[264], _ln[264], ((V)(0D)), ((V)(0.35)), ((V)(0.18)), ((V)(0.04))), ((V)("io"))), "e", ref _mc937[345], ((V)("emit")), ((V)("bigbubble")), ((V)("pawR"))), "e", ref _mc937[346], ((V)("emit")), ((V)("bubble")), ((V)("pawR")), ((V)(2D))), "to", ref _mc937[347], ((V)(500D)), Lit(ref _sh[263], _ln[263], ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0.7)), ((V)((-0.7))), ((V)(0.3)), ((V)(0.6)), ((V)(0.8))), ((V)("io")));
i_938++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_936, "to", ref _mc937[348], ((V)(260D)), Lit(ref _sh[267], _ln[267], ((V)(120D)), ((V)((-6D)))), ((V)("o"))), "e", ref _mc937[349], ((V)("emit")), ((V)("spark")), Arr(((V)(70D)), ((V)(26D))), ((V)(5D))), "to", ref _mc937[350], ((V)(300D)), Lit(ref _sh[266], _ln[266], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.35))), ((V)("io"))), "e", ref _mc937[351], ((V)("toolgone"))), "rest", ref _mc937[352], ((V)(450D)));
return InvokeC(t_936, "done", ref _mc937[353], Lit(ref _sh[269], _ln[269], Call(toolProp_31, V.Undef, WAND_35, Lit(ref _sh[268], _ln[268], ((V)((-1D))), ((V)((-4D)))))));
return default;
}, 0, "", true), V.Undef)), ref _ic207[197]);
SetC(B_38, "shake", Arr(((V)("Shake dry")), ((V)("Wet-dog shake from head to tail, then fluffy.")), Call(Fn((V _arrowThis946, int _argc940, V _a942, V _a943, V _a944, V _a945, V[] _rest941) => {
MC[] _mc948 = _mc;
V t_947 = default;
t_947 = Call(TL_13, V.Undef);
Invoke(InvokeC(t_947, "to", ref _mc948[354], ((V)(400D)), Lit(ref _sh[270], _ln[270], ((V)(0.1)), ((V)(0.6)), ((V)(6D)), ((V)(6D))), ((V)("io"))), "em", ((V)(1300D)), ((V)(70D)), ((V)("splash")), ((V)("body")), ((V)(2D)));
InvokeC(InvokeC(Invoke(InvokeC(Invoke(t_947, "osc", ((V)(1300D)), ((V)(9D)), Lit(ref _sh[275], _ln[275], ((V)(26D)), ((V)((-8D))), ((V)(1D)), ((V)(0.2))), Lit(ref _sh[276], _ln[276], ((V)((-26D))), ((V)(8D))), ((V)("io"))), "to", ref _mc948[355], ((V)(250D)), Lit(ref _sh[274], _ln[274], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-0.06))), ((V)(0.6))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(2D)), Lit(ref _sh[272], _ln[272], ((V)(5D)), ((V)(0.6)), ((V)((-0.3)))), Lit(ref _sh[273], _ln[273], ((V)((-5D))), ((V)((-0.6))), ((V)(0.3))), ((V)("s"))), "to", ref _mc948[356], ((V)(300D)), Lit(ref _sh[271], _ln[271], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))), "rest", ref _mc948[357], ((V)(450D)));
return InvokeC(t_947, "done", ref _mc948[358]);
return default;
}, 0, "", true), V.Undef)), ref _ic207[198]);
SetC(B_38, "ears", Arr(((V)("Clean the ears")), ((V)("Tilts her head, rubs each ear, ear flicks.")), Call(Fn((V _arrowThis955, int _argc949, V _a951, V _a952, V _a953, V _a954, V[] _rest950) => {
MC[] _mc968 = _mc;
V t_956 = default;
t_956 = Call(TL_13, V.Undef);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc968[361], Fn((V _arrowThis964, int _argc957, V s_963, V _a960, V _a961, V _a962, V[] _rest958) => {
MC[] _mc967 = _mc;
IC[] _ic966 = _ic;
V k_965 = default;
k_965 = Call(S_14, V.Undef, s_963);
InvokeC(Invoke(InvokeC(t_956, "to", ref _mc967[359], ((V)(400D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, s_963, ((V)((-6D))), ((V)((-26D)))), NewObj(5).PutK(GetC(k_965, "arm", ref _ic966[208]), ((V)(35D))).Put("htilt", ((V)((ToNum(s_963) * 12D)))).Put("lean", ((V)((ToNum(s_963) * 1.5)))).PutK(GetC(k_965, "wink", ref _ic966[209]), ((V)(1D))).Put("tongue", ((V)(0.3))).V), ((V)("io"))), "osc", ((V)(1400D)), ((V)(4D)), NewObj(2).PutK(GetC(k_965, "hy", ref _ic966[204]), ((V)((-30D)))).PutK(GetC(k_965, "ear", ref _ic966[205]), ((V)(10D))).V, NewObj(2).PutK(GetC(k_965, "hy", ref _ic966[206]), ((V)((-24D)))).PutK(GetC(k_965, "ear", ref _ic966[207]), ((V)((-6D)))).V, ((V)("s"))), "to", ref _mc967[360], ((V)(300D)), NewObj(8).PutK(GetC(k_965, "hx", ref _ic966[199]), ((V)(0D))).PutK(GetC(k_965, "hy", ref _ic966[200]), ((V)(0D))).PutK(GetC(k_965, "arm", ref _ic966[201]), ((V)(0D))).Put("htilt", ((V)(0D))).Put("lean", ((V)(0D))).PutK(GetC(k_965, "wink", ref _ic966[202]), ((V)(0D))).PutK(GetC(k_965, "ear", ref _ic966[203]), ((V)(0D))).Put("tongue", ((V)(0D))).V, ((V)("io")));
return default;
}, 1, "", true));
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(t_956, "osc", ((V)(700D)), ((V)(3D)), Lit(ref _sh[278], _ln[278], ((V)(0.35)), ((V)((-5D)))), Lit(ref _sh[279], _ln[279], ((V)((-0.35))), ((V)(5D))), ((V)("io"))), "e", ref _mc968[362], ((V)("emit")), ((V)("drop")), ((V)("earL")), ((V)(3D))), "e", ref _mc968[363], ((V)("emit")), ((V)("drop")), ((V)("earR")), ((V)(3D))), "to", ref _mc968[364], ((V)(250D)), Lit(ref _sh[277], _ln[277], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.8)))), "rest", ref _mc968[365], ((V)(450D)));
return InvokeC(t_956, "done", ref _mc968[366]);
return default;
}, 0, "", true), V.Undef)), ref _ic207[210]);
SetC(B_38, "soak", Arr(((V)("Relax and soak")), ((V)("Leans back, eyes closed, slow happy breaths.")), Call(Fn((V _arrowThis975, int _argc969, V _a971, V _a972, V _a973, V _a974, V[] _rest970) => {
MC[] _mc979 = _mc;
IC[] _ic980 = _ic;
V t_976 = default;
V a_977 = default;
V b_978 = default;
t_976 = Call(TL_13, V.Undef);
Invoke(InvokeC(t_976, "to", ref _mc979[367], ((V)(700D)), Lit(ref _sh[280], _ln[280], ((V)(0.35)), ((V)((-1.2))), ((V)(1D)), ((V)(0.6)), ((V)(35D)), ((V)(35D)), ((V)(0.05)), ((V)(6D)), ((V)(6D))), ((V)("io"))), "em", ((V)(6000D)), ((V)(420D)), ((V)("steam")), ((V)("body")), ((V)(1D)));
a_977 = GetC(t_976, "t", ref _ic980[211]);
Invoke(t_976, "osc", ((V)(4800D)), ((V)(2D)), Lit(ref _sh[281], _ln[281], ((V)((-0.03))), ((V)(0.42))), Lit(ref _sh[282], _ln[282], ((V)(0.06)), ((V)(0.32))), ((V)("s")));
b_978 = GetC(t_976, "t", ref _ic980[212]);
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_976, "at", ref _mc979[368], Add(a_977, ((V)(1200D)))), "osc", ((V)(1600D)), ((V)(4D)), Lit(ref _sh[285], _ln[285], ((V)(1.5)), ((V)(0D))), Lit(ref _sh[286], _ln[286], ((V)(0D)), ((V)(1.5))), ((V)("s"))), "at", ref _mc979[369], Add(a_977, ((V)(3000D)))), "to", ref _mc979[370], ((V)(400D)), Lit(ref _sh[284], _ln[284], ((V)(0.3)), ((V)(0.7))), ((V)("io"))), "to", ref _mc979[371], ((V)(600D)), Lit(ref _sh[283], _ln[283], ((V)(0D)), ((V)(1D))), ((V)("io"))), "at", ref _mc979[372], b_978);
InvokeC(InvokeC(InvokeC(t_976, "to", ref _mc979[373], ((V)(500D)), Lit(ref _sh[287], _ln[287], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.8))), ((V)("io"))), "e", ref _mc979[374], ((V)("blink"))), "rest", ref _mc979[375], ((V)(450D)));
return InvokeC(t_976, "done", ref _mc979[376]);
return default;
}, 0, "", true), V.Undef)), ref _ic207[213]);
SetC(GetC(R_8, "PRE", ref _ic207[214]), "steamBig", Lit(ref _sh[288], _ln[288], ((V)(1D)), ((V)(16D)), ((V)((-9D))), ((V)((-3D))), ((V)(1700D)), Arr(((V)(3D)), ((V)(5.5))), Arr(((V)("#ffffff"))), ((V)("puff"))), ref _ic207[215]);
fxs_39 = Fn((V _arrowThis988, int _argc981, V _a983, V _a984, V _a985, V _a986, V[] _rest982) => {
V f_987 = default;
f_987 = RestArgs(0, _argc981, _a983, _a984, _a985, _a986, _rest982);
return Fn((V _arrowThis997, int _argc989, V I_995, V t_996, V _a993, V _a994, V[] _rest990) => {
MC[] _mc1007 = _mc;
IC[] _ic1006 = _ic;
return InvokeC(InvokeC(InvokeC(f_987, "filter", ref _mc1007[377], GV("Boolean", ref _ic1006[216])), "map", ref _mc1007[378], Fn((V _arrowThis1005, int _argc998, V g_1004, V _a1001, V _a1002, V _a1003, V[] _rest999) => {
return Call(g_1004, V.Undef, I_995, t_996);
}, 1, "", true)), "join", ref _mc1007[379], ((V)("")));
}, 2, "", true);
}, 1, "", true);
SOAP_40 = Arr(Arr(((V)("head")), ((V)((-13D))), ((V)(7D)), ((V)(4.2))), Arr(((V)("body")), ((V)((-17D))), ((V)((-2D))), ((V)(4.4))), Arr(((V)("belly")), ((V)(4D)), ((V)(1D)), ((V)(3.6))), Arr(((V)("head")), ((V)(6D)), ((V)(1D)), ((V)(4.6))), Arr(((V)("sideR")), ((V)(1D)), ((V)((-3D))), ((V)(3.8))), Arr(((V)("body")), ((V)(12D)), ((V)(6D)), ((V)(3.8))), Arr(((V)("earL")), ((V)(1D)), ((V)(3D)), ((V)(2.6))), Arr(((V)("sideL")), ((V)((-1D))), ((V)(2D)), ((V)(3.6))), Arr(((V)("head")), ((V)((-4D))), ((V)(2D)), ((V)(4D))), Arr(((V)("body")), ((V)((-8D))), ((V)(7D)), ((V)(3.4))), Arr(((V)("earR")), ((V)((-1D))), ((V)(3D)), ((V)(2.6))), Arr(((V)("body")), ((V)(18D)), ((V)((-4D))), ((V)(3.6))), Arr(((V)("head")), ((V)(14D)), ((V)(8D)), ((V)(3.6))), Arr(((V)("belly")), ((V)((-6D))), ((V)(3D)), ((V)(3.2))), Arr(((V)("body")), ((V)(0D)), ((V)((-6D))), ((V)(3D))), Arr(((V)("sideL")), ((V)(2D)), ((V)((-6D))), ((V)(3D))), Arr(((V)("sideR")), ((V)((-2D))), ((V)(4D)), ((V)(3.2))), Arr(((V)("head")), ((V)(0D)), ((V)(8D)), ((V)(3D))), Arr(((V)("footL")), ((V)(0D)), ((V)((-2D))), ((V)(2.6))), Arr(((V)("footR")), ((V)(0D)), ((V)((-2D))), ((V)(2.6))));
soapFx_41 = Fn((V _arrowThis1019, int _argc1008, V n_1014, V a_1015, V f_1016, V r_1017, V[] _rest1009) => {
V rd_1018 = default;
rd_1018 = (_argc1008 > 4 ? _rest1009[0] : V.Undef);
return Fn((V _arrowThis1028, int _argc1020, V I_1026, V t_1027, V _a1024, V _a1025, V[] _rest1021) => {
IC[] _ic1031 = _ic;
V W_1029 = default;
JsStrBuf h_1030 = null;
W_1029 = GetC(I_1026, "W", ref _ic1031[217]);
if (!(Truthy(GetC(W_1029, "body", ref _ic1031[218])))) {
return ((V)(""));
}
h_1030 = JsStrBuf.Local("");
n_1014 = ((V)(Min(ToNum(n_1014), ToNum(GetLen(SOAP_40)))));
{
double i_1032 = 0;
i_1032 = 0D;
while (true) {
if (!(Lt(((V)(i_1032)), n_1014))) break;
V w_1034 = default;
V dx_1035 = default;
V dy_1036 = default;
V rr_1037 = default;
V p_1038 = default;
double g_1039 = 0;
V x_1040 = default;
V y_1041 = default;
double wb_1042 = 0;
double R0_1043 = 0;
{ V _t1044 = GetIdx(SOAP_40, i_1032);
{ V _t1045 = ListOf(_t1044);
{ V _t1046 = GetIdx(_t1045, 0D);
w_1034 = _t1046; }
{ V _t1047 = GetIdx(_t1045, 1D);
dx_1035 = _t1047; }
{ V _t1048 = GetIdx(_t1045, 2D);
dy_1036 = _t1048; }
{ V _t1049 = GetIdx(_t1045, 3D);
rr_1037 = _t1049; }
} }
p_1038 = GetK(W_1029, w_1034);
if (!(Truthy(p_1038))) {
goto _cont1033;
}
g_1039 = (ToNum(Call(SM_11, V.Undef, ((V)((((ToNum(t_1027) - ToNum(a_1015)) - ((i_1032 * (ToNum(f_1016) - ToNum(a_1015))) / ToNum(n_1014))) / 260D))))) * (1D - ToNum(Call(SM_11, V.Undef, ((V)((((ToNum(t_1027) - ToNum(r_1017)) - ((i_1032 % 5D) * 60D)) / ToNum((rd_1018 is var _t1050 && Truthy(_t1050) ? _t1050 : ((V)(450D)))))))))));
if ((g_1039 <= 0.01)) {
goto _cont1033;
}
x_1040 = Add(GetI(p_1038, 0), dx_1035);
y_1041 = Add(GetI(p_1038, 1), dy_1036);
wb_1042 = (FdLibm.Sin(((ToNum(t_1027) / 340D) + (i_1032 * 1.7))) * 0.35);
R0_1043 = ((ToNum(rr_1037) * (0.4 + (0.6 * g_1039))) + wb_1042);
h_1030.S("<g opacity=\"").V(Call(r2_10, V.Undef, ((V)(g_1039)))).S("\"><circle cx=\"").V(Call(r2_10, V.Undef, x_1040)).S("\" cy=\"").V(Call(r2_10, V.Undef, y_1041)).S("\" r=\"").V(Call(r2_10, V.Undef, ((V)(R0_1043)))).S("\" fill=\"#ffffff\" stroke=\"#cfeefc\" stroke-width=\"0.55\"/><circle cx=\"").V(Call(r2_10, V.Undef, Add(x_1040, ((V)((R0_1043 * 0.85)))))).S("\" cy=\"").V(Call(r2_10, V.Undef, Add(y_1041, ((V)((R0_1043 * 0.35)))))).S("\" r=\"").V(Call(r2_10, V.Undef, ((V)((R0_1043 * 0.55))))).S("\" fill=\"#ffffff\" stroke=\"#cfeefc\" stroke-width=\"0.45\"/><circle cx=\"").V(Call(r2_10, V.Undef, ((V)((ToNum(x_1040) - (R0_1043 * 0.75)))))).S("\" cy=\"").V(Call(r2_10, V.Undef, Add(y_1041, ((V)((R0_1043 * 0.45)))))).S("\" r=\"").V(Call(r2_10, V.Undef, ((V)((R0_1043 * 0.45))))).S("\" fill=\"#ffffff\" stroke=\"#cfeefc\" stroke-width=\"0.45\"/><circle cx=\"").V(Call(r2_10, V.Undef, ((V)((ToNum(x_1040) - (R0_1043 * 0.3)))))).S("\" cy=\"").V(Call(r2_10, V.Undef, ((V)((ToNum(y_1041) - (R0_1043 * 0.35)))))).S("\" r=\"").V(Call(r2_10, V.Undef, ((V)((R0_1043 * 0.22))))).S("\" fill=\"#e6f7ff\"/></g>");
_cont1033: ;
i_1032++;
}
}
return ((V)(h_1030.Str));
return default;
}, 2, "", true);
}, 5, "", true);
MINI_42 = Fn((V _arrowThis1059, int _argc1051, V s_1057, V fl_1058, V _a1055, V _a1056, V[] _rest1052) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_10, V.Undef, s_1057)).S(")").S((Truthy(fl_1058) ? " scale(-1 1)" : "")).S("\">").V(DUCK_34).S("</g>").End()));
}, 2, "", true);
SetIdx(GetC(B_38, "duck", ref _ic207[219]), 1D, ((V)("A whole flock of ducks bobs around her; she squeezes one, it squeaks, one hops onto her head.")));
SetC(GetI(GetC(B_38, "duck", ref _ic207[223]), 2), "fx", Fn((V _arrowThis1068, int _argc1060, V I_1066, V t_1067, V _a1064, V _a1065, V[] _rest1061) => {
MC[] _mc1091 = _mc;
IC[] _ic1092 = _ic;
JsStrBuf h_1069 = null;
V hd_1070 = default;
V u_1071 = default;
double up_1072 = 0;
h_1069 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)(16D)), ((V)(0.62)), ((V)(0D))), Arr(((V)(30D)), ((V)(0.5)), ((V)(1D))), Arr(((V)(72D)), ((V)(0.55)), ((V)(1D))), Arr(((V)(86D)), ((V)(0.66)), ((V)(0D))), Arr(((V)(50D)), ((V)(0.45)), ((V)(0D)))), "forEach", ref _mc1091[380], Fn((V _arrowThis1087, int _argc1073, V _a1075, V i_1079, V _a1077, V _a1078, V[] _rest1074) => {
V x_1088 = default;
double y_1089 = 0;
V sp_1090 = default;
V x0_1082 = default;
V sc_1084 = default;
V fl_1086 = default;
{ V _t1080 = ListOf(_a1075);
{ V _t1081 = GetIdx(_t1080, 0D);
x0_1082 = _t1081; }
{ V _t1083 = GetIdx(_t1080, 1D);
sc_1084 = _t1083; }
{ V _t1085 = GetIdx(_t1080, 2D);
fl_1086 = _t1085; }
}
x_1088 = Add(x0_1082, ((V)((FdLibm.Sin(((ToNum(t_1067) / 900D) + (ToNum(i_1079) * 2D))) * 3D))));
y_1089 = ((92D + (FdLibm.Sin(ToNum(Add(((V)((ToNum(t_1067) / 380D))), i_1079))) * 0.8)) - (SEqN(i_1079, 4D) ? 4D : 0D));
sp_1090 = Call(SM_11, V.Undef, ((V)(((ToNum(t_1067) - (ToNum(i_1079) * 160D)) / 300D))));
h_1069.S("<g transform=\"translate(").V(Call(r2_10, V.Undef, x_1088)).S(" ").V(Call(r2_10, V.Undef, ((V)(y_1089)))).S(") rotate(").V(Call(r2_10, V.Undef, ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_1067) / 420D))), i_1079))) * 8D))))).S(") scale(").V(Call(r2_10, V.Undef, sp_1090)).S(")\">").V(Call(MINI_42, V.Undef, sc_1084, fl_1086)).S("</g>");
return default;
}, 2, "", true));
hd_1070 = GetC(GetC(I_1066, "W", ref _ic1092[220]), "head", ref _ic1092[221]);
u_1071 = Call(SM_11, V.Undef, ((V)(((ToNum(t_1067) - 3600D) / 380D))));
up_1072 = (FdLibm.Sin((System.Math.PI * Min(1D, Max(0D, ((ToNum(t_1067) - 3600D) / 380D))))) * 8D);
if (Truthy(((hd_1070 is var _t1093 && !Truthy(_t1093) ? _t1093 : (GtN(t_1067, 3600D) ? V.True : V.False)) is var _t1094 && !Truthy(_t1094) ? _t1094 : (LtN(t_1067, (Truthy(GetC(I_1066, "cur", ref _ic1092[222])) ? 1000000000D : 1000000000D)) ? V.True : V.False)))) {
h_1069.S("<g transform=\"translate(").V(Call(r2_10, V.Undef, Add(Add(GetI(hd_1070, 0), ((V)(2D))), ((V)(((1D - ToNum(u_1071)) * 26D)))))).S(" ").V(Call(r2_10, V.Undef, ((V)((((ToNum(GetI(hd_1070, 1)) - 3D) - up_1072) + ((1D - ToNum(u_1071)) * 60D)))))).S(") rotate(").V(Call(r2_10, V.Undef, ((V)((FdLibm.Sin((ToNum(t_1067) / 300D)) * 6D))))).S(")\">").V(Call(MINI_42, V.Undef, ((V)(0.6)), ((V)(0D)))).S("</g>");
}
return ((V)(h_1069.Str));
return default;
}, 2, "", true), ref _ic207[224]);
SetC(GetI(GetC(B_38, "duck", ref _ic207[227]), 2), "emit", InvokeC((GetC(GetI(GetC(B_38, "duck", ref _ic207[225]), 2), "emit", ref _ic207[226]) is var _t1095 && Truthy(_t1095) ? _t1095 : Arr()), "concat", ref _mc250[381], Arr(Arr(((V)(3700D)), ((V)(4200D)), ((V)(999D)), ((V)("spark")), ((V)("head")), ((V)(3D))))), ref _ic207[228]);
SetC(B_38, "mask", Arr(((V)("Face mask")), ((V)("Pats on a green mask, cucumber slices on her eyes, relaxes, wipes it off fresh.")), Call(Fn((V _arrowThis1102, int _argc1096, V _a1098, V _a1099, V _a1100, V _a1101, V[] _rest1097) => {
MC[] _mc1106 = _mc;
IC[] _ic1107 = _ic;
V t_1103 = default;
V a_1104 = default;
V b_1105 = default;
t_1103 = Call(TL_13, V.Undef);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_1103, "to", ref _mc1106[382], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(3D)), ((V)((-17D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(3D)), ((V)((-17D)))), Lit(ref _sh[293], _ln[293], ((V)(0.5)), ((V)(0.4)))), ((V)("io"))), "e", ref _mc1106[383], ((V)("mask"))), "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[291], _ln[291], ((V)((-19D))), ((V)((-15D))), ((V)(0.03))), Lit(ref _sh[292], _ln[292], ((V)((-15D))), ((V)((-19D))), ((V)(0D))), ((V)("s"))), "to", ref _mc1106[384], ((V)(400D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)((-27D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[290], _ln[290], ((V)(1D)))), ((V)("io"))), "e", ref _mc1106[385], ((V)("cuke"))), "to", ref _mc1106[386], ((V)(350D)), Lit(ref _sh[289], _ln[289], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)((-1D))), ((V)(30D)), ((V)(30D)), ((V)(0.7)), ((V)(6D)), ((V)(6D))), ((V)("io")));
a_1104 = GetC(t_1103, "t", ref _ic1107[229]);
Invoke(t_1103, "osc", ((V)(3000D)), ((V)(2D)), Lit(ref _sh[294], _ln[294], ((V)((-0.02))), ((V)(0.36))), Lit(ref _sh[295], _ln[295], ((V)(0.05)), ((V)(0.28))), ((V)("s")));
b_1105 = GetC(t_1103, "t", ref _ic1107[230]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1103, "at", ref _mc1106[387], Add(a_1104, ((V)(600D)))), "e", ref _mc1106[388], ((V)("emit")), ((V)("note")), ((V)("mouth"))), "at", ref _mc1106[389], Add(a_1104, ((V)(1800D)))), "e", ref _mc1106[390], ((V)("emit")), ((V)("note")), ((V)("mouth"))), "at", ref _mc1106[391], b_1105);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(t_1103, "to", ref _mc1106[392], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)((-27D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[304], _ln[304], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "e", ref _mc1106[393], ((V)("cukeoff"))), "to", ref _mc1106[394], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(3D)), ((V)((-17D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(3D)), ((V)((-17D)))), Lit(ref _sh[303], _ln[303], ((V)(0.6)))), ((V)("io"))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[301], _ln[301], ((V)(6D)), ((V)((-6D))), ((V)((-19D))), ((V)((-19D)))), Lit(ref _sh[302], _ln[302], ((V)(2D)), ((V)((-2D))), ((V)((-15D))), ((V)((-15D)))), ((V)("s"))), "e", ref _mc1106[395], ((V)("maskoff"))), "to", ref _mc1106[396], ((V)(300D)), Lit(ref _sh[300], _ln[300], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc1106[397], ((V)("emit")), ((V)("spark")), ((V)("eyeL")), ((V)(4D))), "e", ref _mc1106[398], ((V)("emit")), ((V)("spark")), ((V)("eyeR")), ((V)(4D))), "to", ref _mc1106[399], ((V)(250D)), Lit(ref _sh[299], _ln[299], ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.1)))), "to", ref _mc1106[400], ((V)(220D)), Lit(ref _sh[298], _ln[298], ((V)((-0.1))), ((V)(6D))), ((V)("o"))), "to", ref _mc1106[401], ((V)(240D)), Lit(ref _sh[297], _ln[297], ((V)(0D)), ((V)(0.15))), ((V)("i"))), "to", ref _mc1106[402], ((V)(200D)), Lit(ref _sh[296], _ln[296], ((V)(0D)))), "rest", ref _mc1106[403], ((V)(450D)));
return InvokeC(t_1103, "done", ref _mc1106[406], Lit(ref _sh[305], _ln[305], Fn((V _arrowThis1116, int _argc1108, V I_1114, V tt_1115, V _a1112, V _a1113, V[] _rest1109) => {
MC[] _mc1131 = _mc;
IC[] _ic1130 = _ic;
V c_1117 = default;
V W_1118 = default;
V now_1119 = default;
double ma_1120 = 0;
V eL_1121 = default;
V eR_1122 = default;
V m_1123 = default;
double cx_1124 = 0;
double cy_1125 = 0;
double w_1126 = 0;
double ang_1127 = 0;
V id_1128 = default;
JsStrBuf h_1129 = null;
c_1117 = GetC(I_1114, "ctT", ref _ic1130[231]);
W_1118 = GetC(I_1114, "W", ref _ic1130[232]);
if ((!(Truthy(GetC(c_1117, "mask", ref _ic1130[233]))) || !(Truthy(GetC(W_1118, "eyeL", ref _ic1130[234]))))) {
return ((V)(""));
}
now_1119 = InvokeC(GV("performance", ref _ic1130[235]), "now", ref _mc1131[404]);
ma_1120 = (ToNum(Call(SM_11, V.Undef, ((V)(((ToNum(now_1119) - ToNum(GetC(c_1117, "mask", ref _ic1130[236]))) / 900D))))) * (Truthy(GetC(c_1117, "maskoff", ref _ic1130[238])) ? (1D - ToNum(Call(SM_11, V.Undef, ((V)(((ToNum(now_1119) - ToNum(GetC(c_1117, "maskoff", ref _ic1130[237]))) / 500D)))))) : 1D));
eL_1121 = GetC(W_1118, "eyeL", ref _ic1130[239]);
eR_1122 = GetC(W_1118, "eyeR", ref _ic1130[240]);
m_1123 = GetC(W_1118, "mouth", ref _ic1130[241]);
cx_1124 = (ToNum(Add(GetI(eL_1121, 0), GetI(eR_1122, 0))) / 2D);
cy_1125 = ((ToNum(Add(GetI(eL_1121, 1), GetI(eR_1122, 1))) / 2D) + 3D);
w_1126 = Max(6D, (ToNum(GetI(eR_1122, 0)) - ToNum(GetI(eL_1121, 0))));
ang_1127 = ((FdLibm.Atan2((ToNum(GetI(eR_1122, 1)) - ToNum(GetI(eL_1121, 1))), (ToNum(GetI(eR_1122, 0)) - ToNum(GetI(eL_1121, 0)))) * 180D) / System.Math.PI);
id_1128 = ((V)(JsStrBuf.Begin().S("mk").V(GetC(I_1114, "u", ref _ic1130[242])).End()));
h_1129 = new JsStrBuf("");
if ((ma_1120 > 0.01)) {
h_1129.S("<mask id=\"").V(id_1128).S("\" maskUnits=\"userSpaceOnUse\" x=\"0\" y=\"0\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"#fff\"/><ellipse cx=\"").V(Call(r2_10, V.Undef, GetI(eL_1121, 0))).S("\" cy=\"").V(Call(r2_10, V.Undef, GetI(eL_1121, 1))).S("\" rx=\"4.6\" ry=\"4.6\" fill=\"#000\"/><ellipse cx=\"").V(Call(r2_10, V.Undef, GetI(eR_1122, 0))).S("\" cy=\"").V(Call(r2_10, V.Undef, GetI(eR_1122, 1))).S("\" rx=\"4.6\" ry=\"4.6\" fill=\"#000\"/><ellipse cx=\"").V(Call(r2_10, V.Undef, GetI(m_1123, 0))).S("\" cy=\"").V(Call(r2_10, V.Undef, Add(GetI(m_1123, 1), ((V)(0.5))))).S("\" rx=\"3.6\" ry=\"2.2\" fill=\"#000\"/></mask>").S("<g mask=\"url(#").V(id_1128).S(")\" opacity=\"").V(Call(r2_10, V.Undef, ((V)((ma_1120 * 0.92))))).S("\"><ellipse cx=\"").V(Call(r2_10, V.Undef, ((V)(cx_1124)))).S("\" cy=\"").V(Call(r2_10, V.Undef, ((V)(cy_1125)))).S("\" rx=\"").V(Call(r2_10, V.Undef, ((V)((w_1126 * 1.12))))).S("\" ry=\"").V(Call(r2_10, V.Undef, ((V)((w_1126 * 0.86))))).S("\" transform=\"rotate(").V(Call(r2_10, V.Undef, ((V)(ang_1127)))).S(" ").V(Call(r2_10, V.Undef, ((V)(cx_1124)))).S(" ").V(Call(r2_10, V.Undef, ((V)(cy_1125)))).S(")\" fill=\"#9fd67a\"/><circle cx=\"").V(Call(r2_10, V.Undef, ((V)((cx_1124 - (w_1126 * 0.6)))))).S("\" cy=\"").V(Call(r2_10, V.Undef, ((V)((cy_1125 + 3D))))).S("\" r=\"1\" fill=\"#c4eaa6\"/><circle cx=\"").V(Call(r2_10, V.Undef, ((V)((cx_1124 + (w_1126 * 0.5)))))).S("\" cy=\"").V(Call(r2_10, V.Undef, ((V)((cy_1125 - 4D))))).S("\" r=\"0.8\" fill=\"#c4eaa6\"/><circle cx=\"").V(Call(r2_10, V.Undef, ((V)((cx_1124 + (w_1126 * 0.2)))))).S("\" cy=\"").V(Call(r2_10, V.Undef, ((V)((cy_1125 + 6D))))).S("\" r=\"0.7\" fill=\"#c4eaa6\"/></g>");
}
if (Truthy((GetC(c_1117, "cuke", ref _ic1130[243]) is var _t1133 && !Truthy(_t1133) ? _t1133 : (!(Truthy((GetC(c_1117, "cukeoff", ref _ic1130[244]) is var _t1132 && !Truthy(_t1132) ? _t1132 : (((ToNum(now_1119) - ToNum(GetC(c_1117, "cukeoff", ref _ic1130[245]))) > 250D) ? V.True : V.False)))) ? V.True : V.False)))) {
double k_1134 = 0;
k_1134 = (ToNum(Call(SM_11, V.Undef, ((V)(((ToNum(now_1119) - ToNum(GetC(c_1117, "cuke", ref _ic1130[246]))) / 200D))))) * (Truthy(GetC(c_1117, "cukeoff", ref _ic1130[248])) ? (1D - ToNum(Call(SM_11, V.Undef, ((V)(((ToNum(now_1119) - ToNum(GetC(c_1117, "cukeoff", ref _ic1130[247]))) / 250D)))))) : 1D));
InvokeC(Arr(eL_1121, eR_1122), "forEach", ref _mc1131[405], Fn((V _arrowThis1142, int _argc1135, V e_1141, V _a1138, V _a1139, V _a1140, V[] _rest1136) => {
h_1129.S("<g transform=\"translate(").V(Call(r2_10, V.Undef, GetI(e_1141, 0))).S(" ").V(Call(r2_10, V.Undef, GetI(e_1141, 1))).S(") scale(").V(Call(r2_10, V.Undef, ((V)(k_1134)))).S(")\"><circle r=\"5\" fill=\"#5fae4a\"/><circle r=\"4.2\" fill=\"#c8ef9a\"/><circle r=\"1.2\" fill=\"#e8ffd0\"/><path d=\"M0 -3.4 L0 -1.6 M0 1.6 L0 3.4 M-3.4 0 L-1.6 0 M1.6 0 L3.4 0\" stroke=\"#a6dc78\" stroke-width=\"0.5\"/></g>");
return default;
}, 1, "", true));
}
return ((V)(h_1129.Str));
return default;
}, 2, "prop", true)));
return default;
}, 0, "", true), V.Undef)), ref _ic207[249]);
SetC(B_38, "sauna", Arr(((V)("Sauna")), ((V)("Towel on her head, steam all around, gets rosy and sweaty, fans herself, phew.")), Call(Fn((V _arrowThis1149, int _argc1143, V _a1145, V _a1146, V _a1147, V _a1148, V[] _rest1144) => {
MC[] _mc1152 = _mc;
IC[] _ic1153 = _ic;
V t_1150 = default;
V a_1151 = default;
t_1150 = Call(TL_13, V.Undef);
Invoke(Invoke(InvokeC(t_1150, "to", ref _mc1152[407], ((V)(600D)), Lit(ref _sh[306], _ln[306], ((V)(1D)), ((V)(0.6)), ((V)(0.4)), ((V)(0.06)), ((V)(10D)), ((V)(10D)), ((V)(20D)), ((V)(20D)), ((V)(0.25))), ((V)("io"))), "em", ((V)(7200D)), ((V)(160D)), ((V)("steamBig")), ((V)("body")), ((V)(1D))), "em", ((V)(7200D)), ((V)(300D)), ((V)("steam")), ((V)("head")), ((V)(1D)));
a_1151 = GetC(t_1150, "t", ref _ic1153[250]);
Invoke(t_1150, "osc", ((V)(2400D)), ((V)(1D)), Lit(ref _sh[307], _ln[307], ((V)(0.02)), ((V)(0.5)), ((V)(0.6))), Lit(ref _sh[308], _ln[308], ((V)(0.08)), ((V)(0.6)), ((V)(0.5))), ((V)("s")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1150, "at", ref _mc1152[408], Add(a_1151, ((V)(900D)))), "e", ref _mc1152[409], ((V)("emit")), ((V)("sweat")), Arr(((V)(37D)), ((V)(30D)))), "at", ref _mc1152[410], Add(a_1151, ((V)(1700D)))), "e", ref _mc1152[411], ((V)("emit")), ((V)("sweat")), Arr(((V)(64D)), ((V)(32D)))), "at", ref _mc1152[412], Add(a_1151, ((V)(2400D))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_1150, "to", ref _mc1152[413], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(12D)), ((V)((-16D)))), Lit(ref _sh[321], _ln[321], ((V)(0.75)), ((V)(0.6)), ((V)(0.3)), ((V)(0.2)), ((V)(0.5)))), ((V)("io"))), "osc", ((V)(1500D)), ((V)(6D)), Lit(ref _sh[319], _ln[319], ((V)((-16D)))), Lit(ref _sh[320], _ln[320], ((V)((-9D)))), ((V)("io"))), "e", ref _mc1152[414], ((V)("emit")), ((V)("sweat")), Arr(((V)(40D)), ((V)(28D)))), "e", ref _mc1152[415], ((V)("emit")), ((V)("sweat")), Arr(((V)(61D)), ((V)(29D)))), "to", ref _mc1152[416], ((V)(300D)), Lit(ref _sh[318], _ln[318], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1152[417], ((V)(300D)), Lit(ref _sh[317], _ln[317], ((V)(60D)), ((V)(0.04))), ((V)("io"))), "to", ref _mc1152[418], ((V)(150D)), Lit(ref _sh[316], _ln[316], ((V)((-10D)))), ((V)("o"))), "e", ref _mc1152[419], ((V)("emit")), ((V)("steamBig")), Arr(((V)(70D)), ((V)(88D))), ((V)(6D))), "e", ref _mc1152[420], ((V)("emit")), ((V)("steamBig")), Arr(((V)(30D)), ((V)(88D))), ((V)(6D))), "to", ref _mc1152[421], ((V)(300D)), Lit(ref _sh[315], _ln[315], ((V)(0.6)), ((V)(0D)), ((V)(0.9))), ((V)("io"))), "wait", ref _mc1152[422], ((V)(500D))), "to", ref _mc1152[423], ((V)(400D)), Lit(ref _sh[314], _ln[314], ((V)(0.12)), ((V)(22D)), ((V)(22D)), ((V)(1D)), ((V)(0.55)), ((V)(0.95))), ((V)("io"))), "to", ref _mc1152[424], ((V)(400D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)((-4D))), ((V)((-30D)))), Lit(ref _sh[313], _ln[313], ((V)(30D)), ((V)(0D)))), ((V)("io"))), "to", ref _mc1152[425], ((V)(450D)), Lit(ref _sh[312], _ln[312], ((V)(6D)), ((V)((-26D)))), ((V)("io"))), "e", ref _mc1152[426], ((V)("emit")), ((V)("sweat")), Arr(((V)(72D)), ((V)(30D)))), "to", ref _mc1152[427], ((V)(300D)), Lit(ref _sh[311], _ln[311], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.35)), ((V)((-0.04)))), ((V)("io"))), "to", ref _mc1152[428], ((V)(300D)), Lit(ref _sh[310], _ln[310], ((V)(0D)), ((V)(0.05)))), "to", ref _mc1152[429], ((V)(500D)), Lit(ref _sh[309], _ln[309], ((V)(0.3)))), "rest", ref _mc1152[430], ((V)(500D)));
return InvokeC(t_1150, "done", ref _mc1152[431], Lit(ref _sh[322], _ln[322], Fn((V _arrowThis1162, int _argc1154, V I_1160, V tt_1161, V _a1158, V _a1159, V[] _rest1155) => {
IC[] _ic1165 = _ic;
V hd_1163 = default;
V k_1164 = default;
hd_1163 = GetC(GetC(I_1160, "W", ref _ic1165[251]), "head", ref _ic1165[252]);
if (!(Truthy(hd_1163))) {
return ((V)(""));
}
k_1164 = Call(SM_11, V.Undef, ((V)((ToNum(tt_1161) / 300D))));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(r2_10, V.Undef, GetI(hd_1163, 0))).S(" ").V(Call(r2_10, V.Undef, Add(GetI(hd_1163, 1), ((V)(3D))))).S(") scale(").V(Call(r2_10, V.Undef, k_1164)).S(")\"><path d=\"M-17 6 Q-18 -6 0 -7 Q18 -6 17 6 Q8 2 0 3 Q-8 2 -17 6Z\" fill=\"#ffffff\" stroke=\"#e3d4f5\" stroke-width=\"0.6\"/><path d=\"M-12 1 Q0 -3 12 1 M-14 4 Q0 0 14 4\" stroke=\"#efe6fb\" stroke-width=\"0.8\" fill=\"none\"/><path d=\"M14 -1 Q22 -6 19 4 Q16 5 14 3Z\" fill=\"#ffffff\" stroke=\"#e3d4f5\" stroke-width=\"0.6\"/></g>").End()));
return default;
}, 2, "prop", true)));
return default;
}, 0, "", true), V.Undef)), ref _ic207[253]);
SOAPCFG_43 = Lit(ref _sh[323], _ln[323], Arr(((V)(18D)), ((V)(300D)), ((V)(2600D)), ((V)((-900D)))), Arr(((V)(14D)), ((V)(300D)), ((V)(3000D)), ((V)((-1500D)))), Arr(((V)(12D)), ((V)(200D)), ((V)(2200D)), ((V)((-1600D)))), Arr(((V)(18D)), ((V)(300D)), ((V)(2800D)), ((V)((-900D)))), Arr(((V)(10D)), ((V)(200D)), ((V)(2000D)), ((V)((-700D)))), Arr(((V)(12D)), ((V)(200D)), ((V)(2600D)), ((V)((-700D)))), Arr(((V)(9D)), ((V)(200D)), ((V)(2600D)), ((V)((-800D)))), Arr(((V)(20D)), ((V)(0D)), ((V)(1D)), ((V)(400D)), ((V)(1100D))), Arr(((V)(14D)), ((V)(200D)), ((V)(2600D)), ((V)((-1100D)))), Arr(((V)(8D)), ((V)(300D)), ((V)(2500D)), ((V)((-1000D)))));
InvokeC(Object_keys(B_38), "forEach", ref _mc250[432], Fn((V _arrowThis1173, int _argc1166, V k_1172, V _a1169, V _a1170, V _a1171, V[] _rest1167) => {
IC[] _ic1177 = _ic;
V st_1174 = default;
V c_1175 = default;
st_1174 = GetI(GetK(B_38, k_1172), 2);
c_1175 = GetK(SOAPCFG_43, k_1172);
if (Truthy(c_1175)) {
V r_1176 = default;
r_1176 = (LtN(GetI(c_1175, 3), 0D) ? Add(GetC(st_1174, "dur", ref _ic1177[254]), GetI(c_1175, 3)) : GetI(c_1175, 3));
SetC(st_1174, "fx", Call(fxs_39, V.Undef, GetC(st_1174, "fx", ref _ic1177[255]), Call(soapFx_41, V.Undef, GetI(c_1175, 0), GetI(c_1175, 1), GetI(c_1175, 2), r_1176, GetI(c_1175, 4))), ref _ic1177[256]);
}
SetK(ST_18, ((V)(JsStrBuf.Begin().S("bath_").V(k_1172).End())), st_1174);
return default;
}, 1, "", true));
SetC(ST_18, "poke_head", InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc250[433], ((V)(80D)), Lit(ref _sh[332], _ln[332], ((V)(0.26)), ((V)(1D)), ((V)(14D)), ((V)(14D)), ((V)((-0.3)))), ((V)("o"))), "to", ref _mc250[434], ((V)(160D)), Lit(ref _sh[331], _ln[331], ((V)((-0.1))), ((V)(0.1))), ((V)("o"))), "to", ref _mc250[435], ((V)(200D)), Lit(ref _sh[330], _ln[330], ((V)(0.04))), ((V)("io"))), "to", ref _mc250[436], ((V)(200D)), Lit(ref _sh[329], _ln[329], ((V)(0D)), ((V)(0D)), ((V)(0.5)), ((V)(0.35)), ((V)((-0.9))), ((V)(4D)), ((V)(4D))), ((V)("io"))), "to", ref _mc250[437], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)((-30D)))), Lit(ref _sh[328], _ln[328], ((V)(25D)))), ((V)("io"))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[326], _ln[326], ((V)((-4D))), ((V)(3D))), Lit(ref _sh[327], _ln[327], ((V)(4D)), ((V)((-3D)))), ((V)("s"))), "to", ref _mc250[438], ((V)(350D)), Lit(ref _sh[325], _ln[325], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.4)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "rest", ref _mc250[439], ((V)(350D))), "done", ref _mc250[440], Lit(ref _sh[324], _ln[324], Arr(((V)(50D)), ((V)(24D))))), ref _ic207[257]);
pokeEar_44 = Fn((V _arrowThis1185, int _argc1178, V s_1184, V _a1181, V _a1182, V _a1183, V[] _rest1179) => {
MC[] _mc1188 = _mc;
IC[] _ic1187 = _ic;
V k_1186 = default;
k_1186 = Call(S_14, V.Undef, s_1184);
return InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc1188[441], ((V)(70D)), NewObj(3).PutK(GetC(k_1186, "ear", ref _ic1187[263]), ((V)((-22D)))).PutK(GetC(k_1186, "wink", ref _ic1187[264]), ((V)(1D))).Put("htilt", ((V)((ToNum(s_1184) * 5D)))).V, ((V)("o"))), "to", ref _mc1188[442], ((V)(130D)), NewObj(1).PutK(GetC(k_1186, "ear", ref _ic1187[262]), ((V)(14D))).V, ((V)("o"))), "to", ref _mc1188[443], ((V)(130D)), NewObj(1).PutK(GetC(k_1186, "ear", ref _ic1187[261]), ((V)((-10D)))).V, ((V)("io"))), "to", ref _mc1188[444], ((V)(150D)), NewObj(1).PutK(GetC(k_1186, "ear", ref _ic1187[260]), ((V)(6D))).V, ((V)("io"))), "to", ref _mc1188[445], ((V)(150D)), NewObj(2).PutK(GetC(k_1186, "ear", ref _ic1187[258]), ((V)(0D))).PutK(GetC(k_1186, "wink", ref _ic1187[259]), ((V)(0D))).V, ((V)("io"))), "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[337], _ln[337], ((V)(0.3)), ((V)((-4D)))), Lit(ref _sh[338], _ln[338], ((V)((-0.3))), ((V)(4D))), ((V)("io"))), "to", ref _mc1188[446], ((V)(250D)), Lit(ref _sh[336], _ln[336], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.8))), ((V)("io"))), "osc", ref _mc1188[447], ((V)(500D)), ((V)(3D)), Lit(ref _sh[334], _ln[334], ((V)(0.05))), Lit(ref _sh[335], _ln[335], ((V)(0D)))), "rest", ref _mc1188[448], ((V)(350D))), "done", ref _mc1188[449], Lit(ref _sh[333], _ln[333], Arr(((V)((LtN(s_1184, 0D) ? 28D : 72D))), ((V)(16D)))));
return default;
}, 1, "", true);
SetC(ST_18, "poke_earL", Call(pokeEar_44, V.Undef, ((V)((-1D)))), ref _ic207[265]);
SetC(ST_18, "poke_earR", Call(pokeEar_44, V.Undef, ((V)(1D))), ref _ic207[266]);
SetC(ST_18, "poke_nose", InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc250[450], ((V)(250D)), Lit(ref _sh[351], _ln[351], ((V)(1D)), ((V)(0.7)), ((V)((-0.1))), ((V)(0.2))), ((V)("io"))), "wait", ref _mc250[451], ((V)(450D))), "to", ref _mc250[452], ((V)(300D)), Lit(ref _sh[350], _ln[350], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.35)), ((V)(0.4)), ((V)(0.6)), ((V)((-0.08))), ((V)((-6D))), ((V)((-6D)))), ((V)("io"))), "to", ref _mc250[453], ((V)(150D)), Lit(ref _sh[349], _ln[349], ((V)(0.25)), ((V)(0.3)), ((V)((-0.04))))), "to", ref _mc250[454], ((V)(260D)), Lit(ref _sh[348], _ln[348], ((V)(0.5)), ((V)(0.55)), ((V)(0.8)), ((V)((-0.12)))), ((V)("io"))), "to", ref _mc250[455], ((V)(90D)), Lit(ref _sh[347], _ln[347], ((V)((-0.55))), ((V)(0.9)), ((V)(1D)), ((V)(0D)), ((V)(0.22)), ((V)(0.5)), ((V)(16D)), ((V)(16D))), ((V)("o"))), "e", ref _mc250[456], ((V)("emit")), ((V)("sneeze")), ((V)("nose"))), "to", ref _mc250[457], ((V)(260D)), Lit(ref _sh[346], _ln[346], ((V)((-0.1))), ((V)(0.1)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc250[458], ((V)(250D)), Lit(ref _sh[345], _ln[345], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc250[459], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-18D))))), ((V)("io"))), "osc", ref _mc250[460], ((V)(450D)), ((V)(3D)), Lit(ref _sh[343], _ln[343], ((V)((-15D)))), Lit(ref _sh[344], _ln[344], ((V)((-11D))))), "to", ref _mc250[461], ((V)(300D)), Lit(ref _sh[342], _ln[342], ((V)(0D)), ((V)(0D)), ((V)(0.8)), ((V)(0.6))), ((V)("io"))), "osc", ref _mc250[462], ((V)(400D)), ((V)(2D)), Lit(ref _sh[340], _ln[340], ((V)(0.2))), Lit(ref _sh[341], _ln[341], ((V)((-0.2))))), "rest", ref _mc250[463], ((V)(350D))), "done", ref _mc250[464], Lit(ref _sh[339], _ln[339], Arr(((V)(50D)), ((V)(54D))))), ref _ic207[267]);
pokeEye_45 = Fn((V _arrowThis1196, int _argc1189, V s_1195, V _a1192, V _a1193, V _a1194, V[] _rest1190) => {
MC[] _mc1199 = _mc;
IC[] _ic1198 = _ic;
V k_1197 = default;
k_1197 = Call(S_14, V.Undef, s_1195);
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc1199[465], ((V)(60D)), NewObj(5).PutK(GetC(k_1197, "wink", ref _ic1198[275]), ((V)(1D))).Put("pitch", ((V)(0.2))).Put("lean", ((V)(((-ToNum(s_1195)) * 2.5)))).Put("htilt", ((V)(((-ToNum(s_1195)) * 5D)))).Put("sq", ((V)(0.06))).V, ((V)("o"))), "to", ref _mc1199[466], ((V)(200D)), Lit(ref _sh[354], _ln[354], ((V)(0D))), ((V)("io"))), "to", ref _mc1199[467], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, s_1195, ((V)(6D)), ((V)((-27D))))), ((V)("io"))), "osc", ((V)(700D)), ((V)(3D)), NewObj(2).PutK(GetC(k_1197, "hy", ref _ic1198[271]), ((V)((-29D)))).PutK(GetC(k_1197, "hx", ref _ic1198[272]), ((V)((LtN(s_1195, 0D) ? 4D : (-4D))))).V, NewObj(2).PutK(GetC(k_1197, "hy", ref _ic1198[273]), ((V)((-25D)))).PutK(GetC(k_1197, "hx", ref _ic1198[274]), ((V)((LtN(s_1195, 0D) ? 7D : (-7D))))).V, ((V)("s"))), "to", ref _mc1199[468], ((V)(300D)), NewObj(5).PutK(GetC(k_1197, "hx", ref _ic1198[269]), ((V)(0D))).PutK(GetC(k_1197, "hy", ref _ic1198[270]), ((V)(0D))).Put("pitch", ((V)(0D))).Put("lean", ((V)(0D))).Put("htilt", ((V)(0D))).V, ((V)("io"))), "to", ref _mc1199[469], ((V)(150D)), NewObj(1).PutK(GetC(k_1197, "wink", ref _ic1198[268]), ((V)(0D))).V), "e", ref _mc1199[470], ((V)("blink2"))), "to", ref _mc1199[471], ((V)(300D)), Lit(ref _sh[353], _ln[353], ((V)(0.4)))), "rest", ref _mc1199[472], ((V)(400D))), "done", ref _mc1199[473], Lit(ref _sh[352], _ln[352], Arr(((V)((LtN(s_1195, 0D) ? 38D : 62D))), ((V)(47D)))));
return default;
}, 1, "", true);
SetC(ST_18, "poke_eyeL", Call(pokeEye_45, V.Undef, ((V)((-1D)))), ref _ic207[276]);
SetC(ST_18, "poke_eyeR", Call(pokeEye_45, V.Undef, ((V)(1D))), ref _ic207[277]);
pokeCheek_46 = Fn((V _arrowThis1207, int _argc1200, V s_1206, V _a1203, V _a1204, V _a1205, V[] _rest1201) => {
MC[] _mc1210 = _mc;
IC[] _ic1209 = _ic;
V k_1208 = default;
k_1208 = Call(S_14, V.Undef, s_1206);
return InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc1210[474], ((V)(90D)), NewObj(4).Put("htilt", ((V)(((-ToNum(s_1206)) * 9D)))).Put("lean", ((V)(((-ToNum(s_1206)) * 2D)))).PutK(GetC(k_1208, "wink", ref _ic1209[281]), ((V)(0.8))).Put("sq", ((V)(0.05))).V, ((V)("o"))), "to", ref _mc1210[475], ((V)(250D)), Lit(ref _sh[358], _ln[358], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(0D))), ((V)("io"))), "to", ref _mc1210[476], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, s_1206, ((V)(2D)), ((V)((-18D))))), ((V)("io"))), "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[356], _ln[356], ((V)(0.05)), ((V)(((-ToNum(s_1206)) * 7D)))), Lit(ref _sh[357], _ln[357], ((V)(0D)), ((V)(((-ToNum(s_1206)) * 10D)))), ((V)("s"))), "to", ref _mc1210[477], ((V)(400D)), NewObj(6).PutK(GetC(k_1208, "hx", ref _ic1209[278]), ((V)(0D))).PutK(GetC(k_1208, "hy", ref _ic1209[279]), ((V)(0D))).Put("htilt", ((V)(0D))).Put("lean", ((V)(0D))).PutK(GetC(k_1208, "wink", ref _ic1209[280]), ((V)(0D))).Put("open", ((V)(0D))).V, ((V)("io"))), "rest", ref _mc1210[478], ((V)(500D))), "done", ref _mc1210[479], Lit(ref _sh[355], _ln[355], Arr(((V)((LtN(s_1206, 0D) ? 33D : 67D))), ((V)(58D)))));
return default;
}, 1, "", true);
SetC(ST_18, "poke_cheekL", Call(pokeCheek_46, V.Undef, ((V)((-1D)))), ref _ic207[282]);
SetC(ST_18, "poke_cheekR", Call(pokeCheek_46, V.Undef, ((V)(1D))), ref _ic207[283]);
SetC(ST_18, "poke_belly", Call(Fn((V _arrowThis1217, int _argc1211, V _a1213, V _a1214, V _a1215, V _a1216, V[] _rest1212) => {
MC[] _mc1221 = _mc;
IC[] _ic1222 = _ic;
V t_1218 = default;
V a_1219 = default;
V b_1220 = default;
t_1218 = InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc1221[480], ((V)(90D)), Lit(ref _sh[360], _ln[360], ((V)(0.14)), ((V)((-0.3))), ((V)(0.8))), ((V)("o"))), "to", ref _mc1221[481], ((V)(250D)), Call(o_17, V.Undef, Call(both_16, V.Undef, ((V)(9D)), ((V)(0D))), Lit(ref _sh[359], _ln[359], ((V)(1D)), ((V)(0D)), ((V)(0.65)), ((V)(1D)))), ((V)("io")));
a_1219 = GetC(t_1218, "t", ref _ic1222[284]);
Invoke(t_1218, "osc", ((V)(1400D)), ((V)(7D)), Lit(ref _sh[361], _ln[361], ((V)(0.12)), ((V)(0D)), ((V)(4D))), Lit(ref _sh[362], _ln[362], ((V)(0.02)), ((V)(1.5)), ((V)((-4D)))), ((V)("io")));
b_1220 = GetC(t_1218, "t", ref _ic1222[285]);
InvokeC(InvokeC(InvokeC(t_1218, "at", ref _mc1221[482], a_1219), "osc", ref _mc1221[483], ((V)(1400D)), ((V)(5D)), Lit(ref _sh[363], _ln[363], ((V)(22D))), Lit(ref _sh[364], _ln[364], ((V)((-22D))))), "at", ref _mc1221[484], b_1220);
return InvokeC(InvokeC(InvokeC(InvokeC(t_1218, "to", ref _mc1221[485], ((V)(400D)), Lit(ref _sh[367], _ln[367], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.2)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1221[486], ((V)(300D)), Lit(ref _sh[366], _ln[366], ((V)((-0.04))), ((V)(0.15)))), "rest", ref _mc1221[487], ((V)(400D))), "done", ref _mc1221[488], Lit(ref _sh[365], _ln[365], Arr(((V)(50D)), ((V)(82D)))));
return default;
}, 0, "", true), V.Undef), ref _ic207[286]);
pokeSide_47 = Fn((V _arrowThis1230, int _argc1223, V s_1229, V _a1226, V _a1227, V _a1228, V[] _rest1224) => {
MC[] _mc1235 = _mc;
IC[] _ic1234 = _ic;
V k_1231 = default;
V j_1232 = default;
double d_1233 = 0;
k_1231 = Call(S_14, V.Undef, s_1229);
j_1232 = Call(S_14, V.Undef, ((V)((-ToNum(s_1229)))));
d_1233 = (-ToNum(s_1229));
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc1235[489], ((V)(90D)), NewObj(8).Put("x", ((V)((d_1233 * 3D)))).Put("lean", ((V)((d_1233 * 4D)))).Put("tilt", ((V)((d_1233 * 8D)))).Put("sq", ((V)(0.06))).Put("wide", ((V)(0.8))).PutK(GetC(k_1231, "foot", ref _ic1234[291]), ((V)(3D))).PutK(GetC(j_1232, "arm", ref _ic1234[292]), ((V)(60D))).Put("open", ((V)(0.3))).V, ((V)("o"))), "to", ref _mc1235[490], ((V)(250D)), Lit(ref _sh[370], _ln[370], ((V)((d_1233 * 6D))), ((V)((d_1233 * 10D))), ((V)((d_1233 * 3D))), ((V)(2D))), ((V)("o"))), "to", ref _mc1235[491], ((V)(220D)), NewObj(4).Put("lift", ((V)(0D))).Put("tilt", ((V)((d_1233 * 2D)))).Put("sq", ((V)(0.08))).PutK(GetC(k_1231, "foot", ref _ic1234[290]), ((V)(0D))).V, ((V)("i"))), "to", ref _mc1235[492], ((V)(220D)), NewObj(3).Put("tilt", ((V)(((-d_1233) * 2D)))).Put("sq", ((V)(0D))).PutK(GetC(j_1232, "arm", ref _ic1234[289]), ((V)(0D))).V, ((V)("io"))), "to", ref _mc1235[493], ((V)(300D)), Lit(ref _sh[369], _ln[369], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((ToNum(s_1229) * 0.9))), ((V)((ToNum(s_1229) * 0.3))), ((V)(0D)), ((V)(0D)), ((V)(0.4))), ((V)("io"))), "to", ref _mc1235[494], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, s_1229, ((V)((-3D))), ((V)((-2D))))), ((V)("io"))), "osc", ref _mc1235[495], ((V)(500D)), ((V)(2D)), NewObj(1).PutK(GetC(k_1231, "hy", ref _ic1234[287]), ((V)((-4D)))).V, NewObj(1).PutK(GetC(k_1231, "hy", ref _ic1234[288]), ((V)(0D))).V), "rest", ref _mc1235[496], ((V)(400D))), "done", ref _mc1235[497], Lit(ref _sh[368], _ln[368], Arr(((V)((LtN(s_1229, 0D) ? 30D : 70D))), ((V)(78D)))));
return default;
}, 1, "", true);
SetC(ST_18, "poke_sideL", Call(pokeSide_47, V.Undef, ((V)((-1D)))), ref _ic207[293]);
SetC(ST_18, "poke_sideR", Call(pokeSide_47, V.Undef, ((V)(1D))), ref _ic207[294]);
pokeFoot_48 = Fn((V _arrowThis1243, int _argc1236, V s_1242, V _a1239, V _a1240, V _a1241, V[] _rest1237) => {
MC[] _mc1247 = _mc;
IC[] _ic1246 = _ic;
V k_1244 = default;
V j_1245 = default;
k_1244 = Call(S_14, V.Undef, s_1242);
j_1245 = Call(S_14, V.Undef, ((V)((-ToNum(s_1242)))));
return InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc1247[498], ((V)(80D)), NewObj(3).Put("sq", ((V)(0.08))).Put("wide", ((V)(1D))).PutK(GetC(k_1244, "foot", ref _ic1246[299]), ((V)(2D))).V, ((V)("o"))), "to", ref _mc1247[499], ((V)(250D)), Lit(ref _sh[375], _ln[375], ((V)(8D)), ((V)((-0.14))), ((V)(40D)), ((V)(40D)), ((V)((-10D))), ((V)((-10D))), ((V)(0.5))), ((V)("o"))), "to", ref _mc1247[500], ((V)(250D)), Lit(ref _sh[374], _ln[374], ((V)(0D)), ((V)(0.2))), ((V)("i"))), "to", ref _mc1247[501], ((V)(200D)), Lit(ref _sh[373], _ln[373], ((V)(0D)), ((V)(10D)), ((V)(10D)), ((V)(0.2)), ((V)(0.3)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "osc", ((V)(1000D)), ((V)(4D)), NewObj(5).PutK(GetC(k_1244, "foot", ref _ic1246[295]), ((V)(4D))).PutK(GetC(j_1245, "foot", ref _ic1246[296]), ((V)(0D))).Put("tilt", ((V)(((-ToNum(s_1242)) * 3D)))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).V, NewObj(3).PutK(GetC(k_1244, "foot", ref _ic1246[297]), ((V)(0D))).PutK(GetC(j_1245, "foot", ref _ic1246[298]), ((V)(4D))).Put("tilt", ((V)((ToNum(s_1242) * 3D)))).V, ((V)("io"))), "to", ref _mc1247[502], ((V)(250D)), Lit(ref _sh[372], _ln[372], ((V)(0D)), ((V)(0D)), ((V)(0D)))), "rest", ref _mc1247[503], ((V)(400D))), "done", ref _mc1247[504], Lit(ref _sh[371], _ln[371], Arr(((V)((LtN(s_1242, 0D) ? 38D : 62D))), ((V)(91D)))));
return default;
}, 1, "", true);
SetC(ST_18, "poke_footL", Call(pokeFoot_48, V.Undef, ((V)((-1D)))), ref _ic207[300]);
SetC(ST_18, "poke_footR", Call(pokeFoot_48, V.Undef, ((V)(1D))), ref _ic207[301]);
SetC(ST_18, "poke_tail", InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Call(TL_13, V.Undef), "to", ref _mc250[505], ((V)(80D)), Lit(ref _sh[385], _ln[385], ((V)(0.1)), ((V)(1D)), ((V)(0.9))), ((V)("o"))), "to", ref _mc250[506], ((V)(240D)), Lit(ref _sh[384], _ln[384], ((V)(6D)), ((V)((-0.12))), ((V)(30D)), ((V)(0.4))), ((V)("o"))), "to", ref _mc250[507], ((V)(240D)), Lit(ref _sh[383], _ln[383], ((V)(0D)), ((V)(0.15))), ((V)("i"))), "to", ref _mc250[508], ((V)(150D)), Lit(ref _sh[382], _ln[382], ((V)(0D)), ((V)(0D)))), "to", ref _mc250[509], ((V)(500D)), Lit(ref _sh[381], _ln[381], ((V)(50D)), ((V)(0.7)), ((V)(1D)), ((V)(0.4)), ((V)(0.3))), ((V)("io"))), "osc", ((V)(800D)), ((V)(4D)), Lit(ref _sh[379], _ln[379], ((V)(25D))), Lit(ref _sh[380], _ln[380], ((V)((-25D)))), ((V)("io"))), "to", ref _mc250[510], ((V)(250D)), Lit(ref _sh[378], _ln[378], ((V)(0.5)), ((V)(0.4)))), "wait", ref _mc250[511], ((V)(300D))), "to", ref _mc250[512], ((V)(500D)), Lit(ref _sh[377], _ln[377], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "rest", ref _mc250[513], ((V)(400D))), "done", ref _mc250[514], Lit(ref _sh[376], _ln[376], Arr(((V)(86D)), ((V)(70D))))), ref _ic207[302]);
SetC(ST_18, "poke", Lit(ref _sh[386], _ln[386], Arr(((V)("poke_head")), ((V)("poke_earL")), ((V)("poke_nose")), ((V)("poke_cheekR")), ((V)("poke_eyeL")), ((V)("poke_belly")), ((V)("poke_sideL")), ((V)("poke_sideR")), ((V)("poke_footL")), ((V)("poke_tail")), ((V)("poke_earR")), ((V)("poke_cheekL")), ((V)("poke_eyeR")), ((V)("poke_footR"))), NewObj(0).V), ref _ic207[303]);
SetC(ST_18, "cry", Call(Fn((V _arrowThis1254, int _argc1248, V _a1250, V _a1251, V _a1252, V _a1253, V[] _rest1249) => {
MC[] _mc1258 = _mc;
IC[] _ic1259 = _ic;
V t_1255 = default;
V a_1256 = default;
V b_1257 = default;
t_1255 = InvokeC(Call(TL_13, V.Undef), "to", ref _mc1258[515], ((V)(700D)), Lit(ref _sh[387], _ln[387], ((V)((-0.4))), ((V)(0.6)), ((V)(0.85)), ((V)(1D)), ((V)(24D)), ((V)(24D)), ((V)(1D)), ((V)(0.06)), ((V)((-0.6))), ((V)((-6D))), ((V)((-6D)))), ((V)("io")));
a_1256 = GetC(t_1255, "t", ref _ic1259[304]);
Invoke(t_1255, "osc", ((V)(5600D)), ((V)(28D)), Lit(ref _sh[388], _ln[388], ((V)(1D)), ((V)(0.05))), Lit(ref _sh[389], _ln[389], ((V)(0.75)), ((V)(0D))), ((V)("s")));
b_1257 = GetC(t_1255, "t", ref _ic1259[305]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1255, "at", ref _mc1258[516], Add(a_1256, ((V)(600D)))), "e", ref _mc1258[517], ((V)("emit")), ((V)("tear")), ((V)("eyeL"))), "at", ref _mc1258[518], Add(a_1256, ((V)(1500D)))), "e", ref _mc1258[519], ((V)("emit")), ((V)("tear")), ((V)("eyeR"))), "at", ref _mc1258[520], Add(a_1256, ((V)(2900D)))), "e", ref _mc1258[521], ((V)("emit")), ((V)("tear")), ((V)("eyeL"))), "at", ref _mc1258[522], Add(a_1256, ((V)(4000D)))), "e", ref _mc1258[523], ((V)("emit")), ((V)("tear")), ((V)("eyeR"))), "at", ref _mc1258[524], Add(a_1256, ((V)(4900D)))), "e", ref _mc1258[525], ((V)("emit")), ((V)("tear")), ((V)("eyeL")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1255, "at", ref _mc1258[526], Add(a_1256, ((V)(1800D)))), "to", ref _mc1258[527], ((V)(120D)), Lit(ref _sh[393], _ln[393], ((V)(0.02)), ((V)((-0.25)))), ((V)("o"))), "to", ref _mc1258[528], ((V)(160D)), Lit(ref _sh[392], _ln[392], ((V)(0.06)), ((V)((-0.4))))), "to", ref _mc1258[529], ((V)(120D)), Lit(ref _sh[391], _ln[391], ((V)(0.02)), ((V)((-0.27)))), ((V)("o"))), "to", ref _mc1258[530], ((V)(200D)), Lit(ref _sh[390], _ln[390], ((V)(0.06)), ((V)((-0.4)))));
InvokeC(Invoke(InvokeC(InvokeC(t_1255, "at", ref _mc1258[531], Add(a_1256, ((V)(3000D)))), "to", ref _mc1258[532], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[397], _ln[397], ((V)(4D)))), ((V)("io"))), "osc", ((V)(700D)), ((V)(2D)), Lit(ref _sh[395], _ln[395], ((V)((-29D))), ((V)((-4D)))), Lit(ref _sh[396], _ln[396], ((V)((-25D))), ((V)((-7D)))), ((V)("s"))), "to", ref _mc1258[533], ((V)(350D)), Lit(ref _sh[394], _ln[394], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_1255, "at", ref _mc1258[534], Add(a_1256, ((V)(4500D)))), "to", ref _mc1258[535], ((V)(500D)), Lit(ref _sh[399], _ln[399], ((V)((-0.03))), ((V)((-0.2)))), ((V)("io"))), "to", ref _mc1258[536], ((V)(700D)), Lit(ref _sh[398], _ln[398], ((V)(0.08)), ((V)((-0.45)))), ((V)("io"))), "at", ref _mc1258[537], b_1257);
return InvokeC(InvokeC(t_1255, "rest", ref _mc1258[538], ((V)(600D))), "done", ref _mc1258[539]);
return default;
}, 0, "", true), V.Undef), ref _ic207[306]);
SetC(ST_18, "sob", Call(Fn((V _arrowThis1266, int _argc1260, V _a1262, V _a1263, V _a1264, V _a1265, V[] _rest1261) => {
MC[] _mc1272 = _mc;
IC[] _ic1273 = _ic;
V t_1267 = default;
V a_1268 = default;
V b_1269 = default;
V c_1270 = default;
V d_1271 = default;
t_1267 = Invoke(Invoke(InvokeC(Invoke(InvokeC(Call(TL_13, V.Undef), "to", ref _mc1272[540], ((V)(300D)), Lit(ref _sh[403], _ln[403], ((V)(1D)), ((V)(1D)), ((V)((-0.2))), ((V)(0.05)), ((V)(18D)), ((V)(18D))), ((V)("io"))), "osc", ((V)(400D)), ((V)(4D)), Lit(ref _sh[401], _ln[401], ((V)(0.1))), Lit(ref _sh[402], _ln[402], ((V)(0D))), ((V)("l"))), "to", ref _mc1272[541], ((V)(260D)), Lit(ref _sh[400], _ln[400], ((V)(0.5)), ((V)(0.85)), ((V)(1.25)), ((V)(1D)), ((V)(22D)), ((V)(22D)), ((V)((-0.04)))), ((V)("o"))), "em", ((V)(2600D)), ((V)(90D)), ((V)("gush")), ((V)("eyeL")), ((V)(1D))), "em", ((V)(2600D)), ((V)(90D)), ((V)("gush")), ((V)("eyeR")), ((V)(1D)));
a_1268 = GetC(t_1267, "t", ref _ic1273[307]);
Invoke(t_1267, "osc", ((V)(2600D)), ((V)(13D)), Lit(ref _sh[404], _ln[404], ((V)(0.12)), ((V)(0D)), ((V)(0.5))), Lit(ref _sh[405], _ln[405], ((V)(0D)), ((V)(1.2)), ((V)((-0.5)))), ((V)("io")));
b_1269 = GetC(t_1267, "t", ref _ic1273[308]);
InvokeC(Invoke(InvokeC(t_1267, "at", ref _mc1272[542], a_1268), "osc", ((V)(2600D)), ((V)(5D)), Lit(ref _sh[406], _ln[406], ((V)(100D)), ((V)(40D)), ((V)(4D))), Lit(ref _sh[407], _ln[407], ((V)(40D)), ((V)(100D)), ((V)((-4D)))), ((V)("io"))), "at", ref _mc1272[543], b_1269);
Invoke(Invoke(InvokeC(InvokeC(InvokeC(t_1267, "to", ref _mc1272[544], ((V)(400D)), Lit(ref _sh[410], _ln[410], ((V)(0.3)), ((V)(0.9)), ((V)(0.1)), ((V)((-0.08))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1272[545], ((V)(200D)), Lit(ref _sh[409], _ln[409], ((V)(0.02)))), "to", ref _mc1272[546], ((V)(300D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)((-27D)))), Call(hand_15, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[408], _ln[408], ((V)(0.3)), ((V)(0.8)), ((V)(1.1)), ((V)(1D)))), ((V)("io"))), "em", ((V)(2000D)), ((V)(110D)), ((V)("gush")), ((V)("eyeL")), ((V)(1D))), "em", ((V)(2000D)), ((V)(110D)), ((V)("gush")), ((V)("eyeR")), ((V)(1D)));
c_1270 = GetC(t_1267, "t", ref _ic1273[309]);
Invoke(t_1267, "osc", ((V)(2000D)), ((V)(8D)), Lit(ref _sh[411], _ln[411], ((V)((-29D))), ((V)((-25D))), ((V)(0.1))), Lit(ref _sh[412], _ln[412], ((V)((-25D))), ((V)((-29D))), ((V)(0D))), ((V)("s")));
d_1271 = GetC(t_1267, "t", ref _ic1273[310]);
InvokeC(Invoke(InvokeC(t_1267, "at", ref _mc1272[547], c_1270), "osc", ((V)(2000D)), ((V)(10D)), Lit(ref _sh[413], _ln[413], ((V)(1D)), ((V)(0.4))), Lit(ref _sh[414], _ln[414], ((V)(0D)), ((V)((-0.4)))), ((V)("io"))), "at", ref _mc1272[548], d_1271);
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1267, "to", ref _mc1272[549], ((V)(400D)), Lit(ref _sh[418], _ln[418], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.1)), ((V)(1D)), ((V)(0.2)), ((V)((-0.2))), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1272[550], ((V)(150D)), Lit(ref _sh[417], _ln[417], ((V)(0.05)), ((V)((-0.1)))), ((V)("o"))), "to", ref _mc1272[551], ((V)(200D)), Lit(ref _sh[416], _ln[416], ((V)(0D)))), "to", ref _mc1272[552], ((V)(500D)), Lit(ref _sh[415], _ln[415], ((V)(0.6)), ((V)(0D)), ((V)(0.8)), ((V)(20D)), ((V)(20D)))), "rest", ref _mc1272[553], ((V)(600D))), "done", ref _mc1272[554]);
return default;
}, 0, "", true), V.Undef), ref _ic207[311]);
SetC(ST_18, "stinky", Call(Fn((V _arrowThis1280, int _argc1274, V _a1276, V _a1277, V _a1278, V _a1279, V[] _rest1275) => {
MC[] _mc1285 = _mc;
IC[] _ic1286 = _ic;
V t_1281 = default;
V a_1282 = default;
V b_1283 = default;
V L_1284 = default;
t_1281 = Call(TL_13, V.Undef);
InvokeC(Invoke(InvokeC(t_1281, "to", ref _mc1285[555], ((V)(450D)), Lit(ref _sh[422], _ln[422], ((V)(120D)), ((V)((-3D))), ((V)(0.6)), ((V)((-0.25))), ((V)(1D)), ((V)(0.5)), ((V)(0.8))), ((V)("io"))), "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[420], _ln[420], ((V)((-0.03)))), Lit(ref _sh[421], _ln[421], ((V)(0D))), ((V)("o"))), "to", ref _mc1285[556], ((V)(150D)), Lit(ref _sh[419], _ln[419], ((V)((-3D))), ((V)((-4D))), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(0.7)), ((V)(14D)), ((V)(14D)), ((V)(0D)), ((V)(0D)), ((V)((-0.2))), ((V)(0D)), ((V)(0D)), ((V)(0.15))), ((V)("o")));
a_1282 = GetC(t_1281, "t", ref _ic1286[312]);
InvokeC(t_1281, "wait", ref _mc1285[557], ((V)(700D)));
b_1283 = GetC(t_1281, "t", ref _ic1286[313]);
InvokeC(Invoke(InvokeC(t_1281, "at", ref _mc1285[558], a_1282), "osc", ((V)(700D)), ((V)(7D)), Lit(ref _sh[423], _ln[423], ((V)(0.6))), Lit(ref _sh[424], _ln[424], ((V)((-0.6)))), ((V)("l"))), "at", ref _mc1285[559], b_1283);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_1281, "to", ref _mc1285[560], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)(12D)), ((V)((-16D)))), Lit(ref _sh[436], _ln[436], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.6)), ((V)(0.3)), ((V)(8D)), ((V)(8D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "osc", ((V)(1300D)), ((V)(5D)), Lit(ref _sh[434], _ln[434], ((V)((-16D)))), Lit(ref _sh[435], _ln[435], ((V)((-9D)))), ((V)("io"))), "to", ref _mc1285[561], ((V)(350D)), Lit(ref _sh[433], _ln[433], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.2)), ((V)(1D)), ((V)(0.35)), ((V)(6D))), ((V)("io"))), "e", ref _mc1285[562], ((V)("emit")), ((V)("sweat")), Arr(((V)(67D)), ((V)(26D)))), "to", ref _mc1285[563], ((V)(350D)), Call(o_17, V.Undef, Call(hand_15, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)((-30D)))), Lit(ref _sh[432], _ln[432], ((V)(25D)))), ((V)("io"))), "osc", ((V)(800D)), ((V)(3D)), Lit(ref _sh[430], _ln[430], ((V)((-4D)))), Lit(ref _sh[431], _ln[431], ((V)(4D))), ((V)("s"))), "to", ref _mc1285[564], ((V)(350D)), Lit(ref _sh[429], _ln[429], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.4))), ((V)("io"))), "to", ref _mc1285[565], ((V)(400D)), Lit(ref _sh[428], _ln[428], ((V)(120D)), ((V)((-3D))), ((V)((-0.6))), ((V)((-0.25))), ((V)((-1D))), ((V)(0.5))), ((V)("io"))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[426], _ln[426], ((V)((-0.03)))), Lit(ref _sh[427], _ln[427], ((V)(0D))), ((V)("o"))), "to", ref _mc1285[566], ((V)(300D)), Lit(ref _sh[425], _ln[425], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-0.15))), ((V)(0D)), ((V)(0.3)), ((V)(22D)), ((V)(22D)), ((V)(1D)), ((V)(0.8)), ((V)(0D))), ((V)("io"))), "wait", ref _mc1285[567], ((V)(500D))), "rest", ref _mc1285[568], ((V)(600D)));
L_1284 = InvokeC(t_1281, "loop", ref _mc1285[569], Lit(ref _sh[437], _ln[437], Arr(Arr(((V)(0D)), ((V)(1000000000D)), ((V)(280D)), ((V)("stink")), ((V)("body")), ((V)(1D))), Arr(((V)(140D)), ((V)(1000000000D)), ((V)(560D)), ((V)("stink")), ((V)("head")), ((V)(1D))), Arr(((V)(0D)), ((V)(1000000000D)), ((V)(900D)), ((V)("stink")), ((V)("sideL")), ((V)(1D))), Arr(((V)(450D)), ((V)(1000000000D)), ((V)(900D)), ((V)("stink")), ((V)("sideR")), ((V)(1D))))));
SetC(GetC(L_1284, "k", ref _ic1286[314]), "green", Arr(Arr(((V)(0D)), ((V)(0.75)))), ref _ic1286[315]);
SetC(L_1284, "fx", Fn((V _arrowThis1295, int _argc1287, V I_1293, V tt_1294, V _a1291, V _a1292, V[] _rest1288) => {
IC[] _ic1298 = _ic;
V c_1296 = default;
JsStrBuf h_1297 = null;
c_1296 = (GetC(GetC(I_1293, "W", ref _ic1298[316]), "body", ref _ic1298[317]) is var _t1299 && Truthy(_t1299) ? _t1299 : Arr(((V)(50D)), ((V)(78D))));
h_1297 = JsStrBuf.Local("");
{
double i_1300 = 0;
i_1300 = 0D;
while (true) {
if (!((i_1300 < 2D))) break;
double a_1302 = 0;
V x_1303 = default;
double y_1304 = 0;
double fl_1305 = 0;
a_1302 = ((ToNum(tt_1294) / (520D + (i_1300 * 140D))) + (i_1300 * System.Math.PI));
x_1303 = Add(GetI(c_1296, 0), ((V)((FdLibm.Cos(a_1302) * (26D - (i_1300 * 4D))))));
y_1304 = ((ToNum(GetI(c_1296, 1)) - 18D) + (FdLibm.Sin((a_1302 * 1.3)) * 12D));
fl_1305 = (FdLibm.Sin(((ToNum(tt_1294) / 18D) + i_1300)) * 0.6);
h_1297.S("<g transform=\"translate(").V(Call(r2_10, V.Undef, x_1303)).S(" ").V(Call(r2_10, V.Undef, ((V)(y_1304)))).S(")\"><ellipse cx=\"-0.8\" cy=\"-1\" rx=\"1.1\" ry=\"").V(Call(r2_10, V.Undef, ((V)((0.5 + (fl_1305 * 0.4)))))).S("\" fill=\"#ffffff\" opacity=\"0.8\"/><ellipse cx=\"0.8\" cy=\"-1\" rx=\"1.1\" ry=\"").V(Call(r2_10, V.Undef, ((V)((0.5 - (fl_1305 * 0.4)))))).S("\" fill=\"#ffffff\" opacity=\"0.8\"/><circle r=\"0.95\" fill=\"#2a1a30\"/></g>");
i_1300++;
}
}
return ((V)(h_1297.Str));
return default;
}, 2, "", true), ref _ic1286[318]);
return L_1284;
return default;
}, 0, "", true), V.Undef), ref _ic207[319]);
whip_49 = Fn((V _arrowThis1315, int _argc1306, V t_1312, V dir_1313, V chain_1314, V _a1311, V[] _rest1307) => {
MC[] _mc1323 = _mc;
IC[] _ic1322 = _ic;
V d_1316 = default;
double ld_1317 = 0;
V A_1318 = default;
V B_1319 = default;
V FT_1320 = default;
d_1316 = (dir_1313 is var _t1321 && Truthy(_t1321) ? _t1321 : ((V)(1D)));
ld_1317 = (GtN(d_1316, 0D) ? 1D : (-1D));
A_1318 = GetC(Call(S_14, V.Undef, ((V)(ld_1317))), "arm", ref _ic1322[320]);
B_1319 = GetC(Call(S_14, V.Undef, ((V)((-ld_1317)))), "arm", ref _ic1322[321]);
FT_1320 = GetC(Call(S_14, V.Undef, ((V)(ld_1317))), "foot", ref _ic1322[322]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1312, "to", ref _mc1323[570], ((V)(75D)), Call(o_17, V.Undef, NewObj(9).Put("lx", ((V)((0.9 * ToNum(d_1316))))).Put("htilt", ((V)((3D * ToNum(d_1316))))).Put("sq", ((V)((-0.03)))).PutK(A_1318, ((V)(6D))).PutK(B_1319, ((V)(6D))).Put("earL", ((V)((-3D)))).Put("earR", ((V)((-3D)))).Put("hap", ((V)(0.2))).Put("open", ((V)(0D))).V), ((V)("io"))), "to", ref _mc1323[571], ((V)(155D)), Call(o_17, V.Undef, NewObj(15).Put("sq", ((V)(0.14))).Put("spin", ((V)(((-32D) * ToNum(d_1316))))).Put("turn", ((V)(((-0.12) * ToNum(d_1316))))).Put("hyaw", ((V)((0.55 * ToNum(d_1316))))).Put("tilt", ((V)(((-3D) * ToNum(d_1316))))).Put("lean", ((V)(((-1D) * ToNum(d_1316))))).Put("htilt", ((V)((7D * ToNum(d_1316))))).Put("lx", d_1316).PutK(B_1319, ((V)(70D))).PutK(A_1318, ((V)((-6D)))).Put("close", ((V)(0.2))).Put("earL", ((V)(10D))).Put("earR", ((V)(10D))).Put("wag", ((V)((14D * ToNum(d_1316))))).Put("hap", ((V)(0.35))).V, Call(hand_15, V.Undef, ((V)(ld_1317)), ((V)(7D)), ((V)((-2D))), ((V)(5D)))), ((V)("o"))), "to", ref _mc1323[572], ((V)(100D)), NewObj(4).Put("sq", ((V)(0.16))).Put("spin", ((V)(((-36D) * ToNum(d_1316))))).Put("htilt", ((V)((8D * ToNum(d_1316))))).PutK(B_1319, ((V)(76D))).V, ((V)("io"))), "to", ref _mc1323[573], ((V)(50D)), Call(o_17, V.Undef, NewObj(15).Put("spin", ((V)((40D * ToNum(d_1316))))).Put("sblur", ((V)(0.5))).Put("sq", ((V)((-0.1)))).Put("turn", ((V)(0D))).Put("hyaw", ((V)((0.35 * ToNum(d_1316))))).Put("tilt", ((V)((4D * ToNum(d_1316))))).Put("lean", ((V)((0.6 * ToNum(d_1316))))).Put("htilt", ((V)((10D * ToNum(d_1316))))).Put("lx", ((V)((0.6 * ToNum(d_1316))))).PutK(B_1319, ((V)(125D))).PutK(A_1318, ((V)(30D))).Put("close", ((V)(0D))).Put("earL", ((V)((-8D)))).Put("earR", ((V)((-8D)))).PutK(FT_1320, ((V)(8D))).V, Call(hand_15, V.Undef, ((V)(ld_1317)), ((V)(0D)), ((V)(2D)), ((V)(3D))), Call(hand_15, V.Undef, ((V)((-ld_1317))), ((V)(0D)), ((V)((-4D))), ((V)(3D)))), ((V)("l"))), "to", ref _mc1323[574], ((V)(180D)), NewObj(7).Put("spin", ((V)((378D * ToNum(d_1316))))).Put("sq", ((V)((-0.12)))).PutK(B_1319, ((V)(128D))).PutK(A_1318, ((V)(32D))).Put("earL", ((V)((-12D)))).Put("earR", ((V)((-12D)))).PutK(FT_1320, ((V)(9D))).V, ((V)("l"))), "to", ref _mc1323[575], ((V)(200D)), Call(o_17, V.Undef, NewObj(17).Put("spin", ((V)((360D * ToNum(d_1316))))).Put("sblur", ((V)(0D))).Put("sq", ((V)(0.12))).PutK(FT_1320, ((V)(0D))).Put("hyaw", ((V)(((-0.12) * ToNum(d_1316))))).Put("tilt", ((V)(((-2D) * ToNum(d_1316))))).Put("lean", ((V)(0D))).Put("htilt", ((V)(((-3D) * ToNum(d_1316))))).Put("lx", ((V)(0D))).PutK(A_1318, ((V)(115D))).PutK(B_1319, ((V)(40D))).Put("earL", ((V)(12D))).Put("earR", ((V)(12D))).Put("wag", ((V)(((-18D) * ToNum(d_1316))))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).V, Call(hand_15, V.Undef, ((V)(ld_1317)), ((V)(0D)), ((V)(0D)), ((V)(0D))), Call(hand_15, V.Undef, ((V)((-ld_1317))), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("o"))), "to", ref _mc1323[576], ((V)(1D)), Lit(ref _sh[438], _ln[438], ((V)(0D))), ((V)("l")));
if (Truthy(chain_1314)) {
return t_1312;
}
InvokeC(InvokeC(InvokeC(t_1312, "to", ref _mc1323[577], ((V)(150D)), NewObj(6).Put("sq", ((V)(0.06))).Put("hyaw", ((V)(0D))).Put("tilt", ((V)(((-0.6) * ToNum(d_1316))))).Put("htilt", ((V)(((-1D) * ToNum(d_1316))))).PutK(A_1318, ((V)(118D))).PutK(B_1319, ((V)(42D))).V, ((V)("io"))), "to", ref _mc1323[578], ((V)(260D)), NewObj(8).Put("sq", ((V)((-0.05)))).Put("tilt", ((V)((0.5 * ToNum(d_1316))))).Put("htilt", ((V)((1D * ToNum(d_1316))))).PutK(A_1318, ((V)(20D))).PutK(B_1319, ((V)(8D))).Put("earL", ((V)((-5D)))).Put("earR", ((V)((-5D)))).Put("wag", ((V)((8D * ToNum(d_1316))))).V, ((V)("io"))), "to", ref _mc1323[579], ((V)(240D)), Lit(ref _sh[439], _ln[439], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.6))), ((V)("io")));
return t_1312;
return default;
}, 3, "", true);
SetC(ST_18, "spin@mittens", Call(Fn((V _arrowThis1330, int _argc1324, V _a1326, V _a1327, V _a1328, V _a1329, V[] _rest1325) => {
MC[] _mc1332 = _mc;
V t_1331 = default;
t_1331 = Call(TL_13, V.Undef);
InvokeC(t_1331, "wait", ref _mc1332[580], ((V)(150D)));
Call(whip_49, V.Undef, t_1331, ((V)(1D)), (true ? V.True : V.False));
Call(whip_49, V.Undef, t_1331, ((V)((-1D))));
return InvokeC(InvokeC(InvokeC(t_1331, "wait", ref _mc1332[581], ((V)(300D))), "rest", ref _mc1332[582], ((V)(450D))), "done", ref _mc1332[583], Lit(ref _sh[440], _ln[440], ((V)(1D))));
return default;
}, 0, "", true), V.Undef), ref _ic207[323]);
InvokeC(R_8, "add", ref _mc250[584], ST_18);
F_50 = Object_keys(FOODS_29);
SetC(R_8, "GROUPS", Arr(Lit(ref _sh[441], _ln[441], ((V)("Idle")), ((V)("Plays by itself")), Arr(Arr(((V)("idle")), ((V)("Idle")), ((V)("Breathes and sways. Every few seconds she looks around, yawns or waves."))), Arr(((V)("idle_look")), ((V)("Look left and right")), ((V)("Eyes first, then the head turns in a small dipping arc with a blink; the chest follows a beat later, the weight shifts onto that side, ears and tail trail behind. Feet stay planted."))), Arr(((V)("idle_yawn")), ((V)("Yawn")), ((V)("Stretches both arms out and a little up, big yawn, smacks her lips."))), Arr(((V)("idle_waveL")), ((V)("Wave, left paw")), ((V)("Lifts her left paw and waves with a big smile."))), Arr(((V)("idle_waveR")), ((V)("Wave, right paw")), ((V)("Same with the right paw."))))), Lit(ref _sh[442], _ln[442], ((V)("Dance")), ((V)("10-second loop, repeats non-stop")), Arr(Arr(((V)("dance")), ((V)("Signature dance")), ((V)("Two-step, running man, the Woah, hop-spin, Billy Bounce."))))), Lit(ref _sh[443], _ln[443], ((V)("Poke")), ((V)("Tap anywhere on her")), Arr(Arr(((V)("poke")), ((V)("Every spot in turn")), ((V)("Plays all 14 reactions one after another."))), Arr(((V)("poke_head")), ((V)("Top of head")), ((V)("Bonk: squashes, eyes shut, rubs her head."))), Arr(((V)("poke_earL")), ((V)("Left ear")), ((V)("Ear flicks, head shakes, giggles."))), Arr(((V)("poke_earR")), ((V)("Right ear")), ((V)("Ear flicks, head shakes, giggles."))), Arr(((V)("poke_nose")), ((V)("Nose")), ((V)("Goes cross-eyed, then sneezes."))), Arr(((V)("poke_eyeL")), ((V)("Left eye")), ((V)("Flinches and rubs her eye."))), Arr(((V)("poke_eyeR")), ((V)("Right eye")), ((V)("Flinches and rubs her eye."))), Arr(((V)("poke_cheekL")), ((V)("Left cheek")), ((V)("Tilts away, blushes, giggles."))), Arr(((V)("poke_cheekR")), ((V)("Right cheek")), ((V)("Tilts away, blushes, giggles."))), Arr(((V)("poke_belly")), ((V)("Belly")), ((V)("Ticklish: curls up laughing."))), Arr(((V)("poke_sideL")), ((V)("Left side")), ((V)("Pushed off balance, hops back, rubs the spot."))), Arr(((V)("poke_sideR")), ((V)("Right side")), ((V)("Pushed off balance, hops back, rubs the spot."))), Arr(((V)("poke_footL")), ((V)("Left foot")), ((V)("Jumps, then hops foot to foot."))), Arr(((V)("poke_footR")), ((V)("Right foot")), ((V)("Jumps, then hops foot to foot."))), Arr(((V)("poke_tail")), ((V)("Tail")), ((V)("Jumps, turns to look at her tail, pouts."))))), Lit(ref _sh[444], _ln[444], ((V)("Eating")), ((V)("20 foods")), InvokeC(F_50, "map", ref _mc250[585], FnTup((V _arrowThis1340, int _argc1333, V k_1339, V _a1336, V _a1337, V _a1338, V[] _rest1334) => {
IC[] _ic1341 = _ic;
return new Tup(((V)(JsStrBuf.Begin().S("eat_").V(k_1339).End())), GetC(GetK(FOODS_29, k_1339), "label", ref _ic1341[324]), GetC(GetK(FOODS_29, k_1339), "d", ref _ic1341[325]));
}, 1, "", true))), Lit(ref _sh[445], _ln[445], ((V)("Bathing")), ((V)("12 kinds, no tub drawn")), InvokeC(Object_keys(B_38), "map", ref _mc250[586], FnTup((V _arrowThis1349, int _argc1342, V k_1348, V _a1345, V _a1346, V _a1347, V[] _rest1343) => {
return new Tup(((V)(JsStrBuf.Begin().S("bath_").V(k_1348).End())), GetI(GetK(B_38, k_1348), 0), GetI(GetK(B_38, k_1348), 1));
}, 1, "", true))), Lit(ref _sh[446], _ln[446], ((V)("Feelings")), ((V)("Game, Crib, reveal")), Arr(Arr(((V)("cry")), ((V)("Sad: quiet crying")), ((V)("Ears droop, teary eyes, lip wobbles, a few tears, wipes an eye."))), Arr(((V)("sob")), ((V)("Sad: heavy crying")), ((V)("Wails with tears gushing, sobs shake her body, rubs both eyes."))), Arr(((V)("stinky")), ((V)("Stinky")), ((V)("Needs a bath: stink lines, flies, sniffs herself, fans the smell. Loops."))), Arr(((V)("happy")), ((V)("Happy")), ((V)("Double bounce, arms up, tail wagging."))), Arr(((V)("surprised")), ((V)("Surprised")), ((V)("Jumps back wide-eyed, glances around."))), Arr(((V)("sleep")), ((V)("Sleepy and asleep")), ((V)("Yawns, nods off, breathes, wakes up."))))), Lit(ref _sh[447], _ln[447], ((V)("Moves")), ((V)("Crib and game")), Arr(Arr(((V)("look")), ((V)("Look around")), ((V)("A curious look round: eyes dart left and right, a puppy head tilt, follows something across the air in front - his body and paws turn with his head - a glance at the ground, a tilt the other way."))), Arr(((V)("squish")), ((V)("Squish")), ((V)("Pressed flat, springs back."))), Arr(((V)("spin")), ((V)("Spin around")), ((V)("Full 360\u00b0 turn."))), Arr(((V)("hop")), ((V)("Hop")), ((V)("Crouch, jump, squash landing.")))))), ref _ic207[326]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
