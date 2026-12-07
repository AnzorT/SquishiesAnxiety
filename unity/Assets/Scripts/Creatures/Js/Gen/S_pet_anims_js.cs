// pet-anims.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_pet_anims_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(219);
_mc = NewMC(685);
_sh = new Shape[599];
_ln = new string[][] {
new string[] { "loop" },
new string[] { "dur" },
new string[] { "k", "ev", "emit" },
new string[] { "arm", "hx", "hy", "ear", "wink", "foot", "paw" },
new string[] { "arm", "hx", "hy", "ear", "wink", "foot", "paw" },
new string[] { "sq", "pitch", "armL", "armR" },
new string[] { "lift" },
new string[] { "lift" },
new string[] { "x" },
new string[] { "spin" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "armL", "armR", "pitch" },
new string[] { "armL", "armR", "pitch" },
new string[] { "spin" },
new string[] { "sq", "pitch", "armL", "armR" },
new string[] { "sq", "pitch", "armL", "armR" },
new string[] { "sq", "pitch", "armL", "armR" },
new string[] { "sq", "pitch", "armL", "armR" },
new string[] { "hyaw", "pitch", "earL", "earR" },
new string[] { "hyaw", "pitch", "earL", "earR", "htilt" },
new string[] { "hyaw", "pitch", "earL", "earR" },
new string[] { "lx" },
new string[] { "twist", "bend" },
new string[] { "twist", "bend" },
new string[] { "hyaw", "htilt", "earL", "earR" },
new string[] { "twist" },
new string[] { "x", "tilt" },
new string[] { "wag" },
new string[] { "armL", "armR", "pitch" },
new string[] { "T", "b", "s", "w", "e" },
new string[] { "T", "b", "s", "w", "e", "c" },
new string[] { "T", "b", "s", "e" },
new string[] { "T", "b", "s", "e" },
new string[] { "T", "b", "s", "w", "e" },
new string[] { "T", "b", "s", "e" },
new string[] { "T", "b", "s", "w", "c" },
new string[] { "T", "b", "s", "w" },
new string[] { "T", "b", "s", "e" },
new string[] { "biscuit", "truffle", "nibbles", "quill", "waffles", "poppy", "duchess", "mamapaws", "ribbit" },
new string[] { "sq", "lift", "lean", "tilt", "x", "bend", "wag", "earL", "earR", "curl" },
new string[] { "k" },
new string[] { "armR", "pitch", "htilt", "ly" },
new string[] { "tongue", "open", "pitch", "sq" },
new string[] { "tongue", "open", "pitch", "sq" },
new string[] { "tongue", "close" },
new string[] { "htilt", "earR", "sq" },
new string[] { "htilt", "earR", "sq" },
new string[] { "htilt", "pitch", "earR" },
new string[] { "armR", "pitch", "earR", "close" },
new string[] { "P", "env", "head", "roll", "ear", "chest" },
new string[] { "hap", "smile" },
new string[] { "close", "pitch" },
new string[] { "quirk" },
new string[] { "smile" },
new string[] { "lx" },
new string[] { "armR", "hyaw", "sq", "wag", "htilt" },
new string[] { "armR", "hyaw", "sq", "wag", "htilt" },
new string[] { "lx" },
new string[] { "armL", "hyaw", "sq", "wag", "htilt" },
new string[] { "armL", "hyaw", "sq", "wag", "htilt" },
new string[] { "lx" },
new string[] { "hyaw", "htilt", "wag", "sq" },
new string[] { "hyaw", "htilt", "wag", "sq" },
new string[] { "htilt", "wag", "sq" },
new string[] { "htilt", "wag", "sq" },
new string[] { "armR", "armL", "x", "htilt", "wag", "sq" },
new string[] { "armR", "armL", "x", "htilt", "wag", "sq" },
new string[] { "armR", "armL", "x", "wag", "sq" },
new string[] { "armR", "armL", "x", "wag", "sq" },
new string[] { "armR", "armL", "x", "wag", "sq" },
new string[] { "armR", "armL", "x", "wag", "sq" },
new string[] { "armR", "armL", "sq" },
new string[] { "armR", "armL", "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq", "pitch", "armL", "armR", "earL", "earR", "close", "smile", "ly", "htilt" },
new string[] { "turn", "x", "sq", "armL", "armR", "wag" },
new string[] { "sq" },
new string[] { "sq", "lift", "pitch" },
new string[] { "sq", "lift", "pitch", "armL", "armR", "earL", "earR", "htilt" },
new string[] { "close", "wide", "ly" },
new string[] { "wide", "ly", "hap", "smile", "tongue", "open", "armL", "armR", "earL", "earR", "pitch" },
new string[] { "tilt", "x", "bend", "htilt" },
new string[] { "tilt", "x", "bend", "htilt" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "sq" },
new string[] { "tilt", "x", "bend", "htilt", "hap", "smile", "tongue", "open", "wag", "armL", "armR", "sq" },
new string[] { "stretch" },
new string[] { "hap", "smile", "open", "tongue" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "tilt", "x", "bend", "htilt" },
new string[] { "tilt", "x", "bend", "htilt" },
new string[] { "tilt", "x", "bend", "htilt" },
new string[] { "wag" },
new string[] { "dur" },
new string[] { "sq", "wide", "earL", "earR", "open", "mw" },
new string[] { "lean" },
new string[] { "lean" },
new string[] { "h", "ant", "up", "c", "arm", "x", "air", "fall" },
new string[] { "lx", "earL", "earR", "open", "mw" },
new string[] { "htilt", "pitch", "earL", "earR", "ly" },
new string[] { "htilt", "earL", "earR", "lx" },
new string[] { "htilt", "earL", "earR", "lx", "wide", "open", "mw", "hap", "smile", "tongue" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "x", "lean" },
new string[] { "stretch" },
new string[] { "k" },
new string[] { "sq", "wide" },
new string[] { "spin" },
new string[] { "spin", "lean", "tilt", "hyaw", "twist", "bend", "x", "tongue", "open", "sq" },
new string[] { "hyaw", "twist", "bend", "lean", "tilt", "x", "sq", "cross", "wide" },
new string[] { "htilt", "lean", "cross", "sq", "hap", "smile" },
new string[] { "htilt", "lean" },
new string[] { "htilt", "lean" },
new string[] { "sq", "hap", "tongue", "open", "armL", "armR", "earL", "earR" },
new string[] { "sq" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "sq", "earL", "earR", "armL", "armR", "tongue", "open", "smile", "wag" },
new string[] { "sq", "tongue" },
new string[] { "sq" },
new string[] { "sq", "earL", "earR", "armL", "armR", "hap", "smile", "open" },
new string[] { "dur" },
new string[] { "tongue", "open" },
new string[] { "sq", "lift", "earL", "earR", "wag", "tongue", "smile" },
new string[] { "dur", "k", "em" },
new string[] { "dance", "happy", "surprised", "quirk", "squish", "press", "rel" },
new string[] { "smile", "hap" },
new string[] { "tilt", "x", "bend", "wag", "htilt" },
new string[] { "pitch", "sq" },
new string[] { "pitch", "sq" },
new string[] { "pitch", "hap", "sq" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "open", "mw", "pitch", "sq" },
new string[] { "open", "mw", "pitch", "sq" },
new string[] { "spin" },
new string[] { "spin", "hap" },
new string[] { "spin", "hap" },
new string[] { "tilt", "x", "wag", "curl" },
new string[] { "sq" },
new string[] { "bend", "x", "htilt" },
new string[] { "open", "mw", "hap" },
new string[] { "open" },
new string[] { "h", "ant", "up", "c", "arm", "chain", "air", "fall", "ev" },
new string[] { "open", "mw" },
new string[] { "stretch" },
new string[] { "hap", "smile", "open" },
new string[] { "h", "ant", "up", "c", "arm", "chain" },
new string[] { "curl" },
new string[] { "curl" },
new string[] { "h", "ant", "up", "c", "arm", "chain", "air", "fall", "ev" },
new string[] { "wag" },
new string[] { "dur" },
new string[] { "sq", "wide", "earL", "earR", "open" },
new string[] { "lean" },
new string[] { "lean" },
new string[] { "h", "ant", "up", "c", "arm", "x", "chain", "air", "fall" },
new string[] { "sq", "pitch", "mw" },
new string[] { "sq", "pitch", "mw" },
new string[] { "earL", "earR", "open", "wide", "pitch", "ly" },
new string[] { "sq", "pitch" },
new string[] { "sq", "pitch" },
new string[] { "x", "lean" },
new string[] { "pitch", "ly", "wide", "hap", "smile" },
new string[] { "pitch", "ly", "sq" },
new string[] { "hyaw", "x", "bend", "twist" },
new string[] { "hyaw", "x", "bend", "twist" },
new string[] { "hyaw", "x", "bend", "twist" },
new string[] { "sq", "pitch", "mw" },
new string[] { "sq", "pitch", "mw" },
new string[] { "wag", "curl" },
new string[] { "wag", "curl" },
new string[] { "pitch", "ly", "sq", "hap", "smile", "open", "hyaw", "x" },
new string[] { "sq", "hap", "puff", "armL", "armR", "earL", "earR" },
new string[] { "sq" },
new string[] { "sq", "puff", "armL", "armR", "earL", "earR", "hap", "smile", "open", "mw" },
new string[] { "earL", "earR", "armL", "armR", "smile", "open", "mw" },
new string[] { "dur" },
new string[] { "puff" },
new string[] { "sq", "open", "smile", "wag" },
new string[] { "dur", "k", "em" },
new string[] { "dance", "happy", "surprised", "quirk", "squish", "press", "rel" },
new string[] { "smile" },
new string[] { "puff", "htilt" },
new string[] { "htilt", "puff", "pitch", "lean", "wide" },
new string[] { "armL", "armR", "x", "tilt" },
new string[] { "armL", "armR", "x", "tilt" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "footL", "footR", "armL", "armR", "sq", "lift", "x", "tilt", "pitch", "lean", "wide" },
new string[] { "open" },
new string[] { "open" },
new string[] { "puff", "sq" },
new string[] { "pitch", "sq" },
new string[] { "sq", "wide" },
new string[] { "lift", "sq", "open" },
new string[] { "puff", "sq", "open", "lift" },
new string[] { "sq", "wide", "puff" },
new string[] { "sq" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "h", "ant", "up", "c", "arm", "chain" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "armL", "armR", "hap", "smile" },
new string[] { "armL", "armR", "turn", "htilt" },
new string[] { "armL", "armR", "turn", "htilt" },
new string[] { "sq", "pitch" },
new string[] { "sq", "pitch" },
new string[] { "armL", "armR", "turn", "htilt", "hap", "smile" },
new string[] { "stretch" },
new string[] { "hap", "smile" },
new string[] { "puff" },
new string[] { "puff" },
new string[] { "h", "ant", "up", "c", "arm", "chain", "air", "fall" },
new string[] { "puff" },
new string[] { "puff" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall", "ev" },
new string[] { "pitch", "sq" },
new string[] { "pitch", "sq" },
new string[] { "dur" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "sq", "wide", "earL", "earR", "open" },
new string[] { "sq", "open" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "earL", "earR" },
new string[] { "wide" },
new string[] { "puff", "sq" },
new string[] { "puff", "sq" },
new string[] { "noBlink" },
new string[] { "pitch", "ly", "sq", "lean" },
new string[] { "puff" },
new string[] { "open" },
new string[] { "open" },
new string[] { "pitch", "ly", "sq", "lean" },
new string[] { "hLy", "hRy", "puff" },
new string[] { "hLy", "hRy", "puff" },
new string[] { "htilt" },
new string[] { "pitch", "sq" },
new string[] { "pitch", "sq" },
new string[] { "htilt", "hap", "smile" },
new string[] { "sq", "puff", "sqz", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "open", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq", "open" },
new string[] { "sq", "puff", "sqz", "open", "armL", "armR" },
new string[] { "dur" },
new string[] { "puff", "sqz" },
new string[] { "sq", "lift", "open", "puff" },
new string[] { "dur", "k", "em" },
new string[] { "dance", "happy", "surprised", "quirk", "squish", "press", "rel" },
new string[] { "pitch", "blush", "smile", "ly" },
new string[] { "x", "bend", "htilt", "ly", "pitch" },
new string[] { "lx", "htilt", "hap" },
new string[] { "sq", "htilt" },
new string[] { "sq", "htilt" },
new string[] { "lx", "htilt" },
new string[] { "armL", "armR", "open", "sq", "pitch", "blush", "ly" },
new string[] { "sq", "lift" },
new string[] { "armL", "armR", "smile", "open", "blush", "pitch", "sq", "lift" },
new string[] { "x", "bend", "htilt", "armL", "armR", "sq", "pitch", "close", "smile", "ly" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "lift" },
new string[] { "lift" },
new string[] { "sq", "armL", "armR", "wide" },
new string[] { "lift", "sq", "pitch" },
new string[] { "sq", "pitch", "close", "armL", "armR", "lift", "wide", "smile", "open" },
new string[] { "armR" },
new string[] { "armR" },
new string[] { "armR", "hRy", "htilt", "blush", "open" },
new string[] { "armR", "armL", "htilt", "blush", "smile", "ly", "pitch" },
new string[] { "stretch", "soft" },
new string[] { "hap", "smile", "blush" },
new string[] { "x", "bend", "tilt", "htilt" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "dur" },
new string[] { "sq", "pitch", "close", "armL", "armR" },
new string[] { "wide", "sq" },
new string[] { "x" },
new string[] { "x" },
new string[] { "x" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "close", "sq", "pitch", "lx", "ly", "wide" },
new string[] { "sq", "pitch", "close", "armL", "armR", "wide", "ly", "blush", "smile" },
new string[] { "pitch", "blush" },
new string[] { "hyaw", "lx", "htilt" },
new string[] { "hyaw", "lx", "htilt" },
new string[] { "hyaw", "lx", "htilt" },
new string[] { "hyaw", "lx", "htilt" },
new string[] { "blush", "smile", "pitch" },
new string[] { "sq", "pitch", "close", "armL", "armR" },
new string[] { "sq" },
new string[] { "smile", "blush" },
new string[] { "sq", "armL", "armR" },
new string[] { "sq", "pitch" },
new string[] { "sq", "pitch", "close", "armL", "armR", "smile", "blush" },
new string[] { "dur" },
new string[] { "pitch", "sqz", "bristle" },
new string[] { "sq", "lift", "blush", "smile" },
new string[] { "dur", "k" },
new string[] { "dance", "happy", "surprised", "quirk", "squish", "press", "rel" },
new string[] { "smile", "hap", "open", "tongue" },
new string[] { "tilt", "x", "bend", "htilt", "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "h", "ant", "up", "dn", "c", "arm", "chain", "air", "fall" },
new string[] { "sq" },
new string[] { "sq", "armL", "armR", "pitch", "open" },
new string[] { "wag" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "sq" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "lean", "tilt", "sq", "earL", "earR", "tongue", "open" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "x", "tilt", "lean" },
new string[] { "x", "tilt", "lean" },
new string[] { "x", "tilt", "lean" },
new string[] { "sq", "earL", "earR", "tongue", "open" },
new string[] { "pitch", "sq", "armL", "armR", "ly" },
new string[] { "tilt", "wag" },
new string[] { "open", "mw", "sq", "earL", "earR" },
new string[] { "pitch", "open", "mw", "sq", "earL", "earR" },
new string[] { "pitch", "sq", "armL", "armR", "ly", "open", "tongue" },
new string[] { "stretch" },
new string[] { "hap", "smile", "open", "tongue" },
new string[] { "sq", "lean" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "sq", "lean", "tilt", "x" },
new string[] { "sq", "lean", "tilt", "x" },
new string[] { "h", "ant", "up", "c", "arm", "ev" },
new string[] { "wag" },
new string[] { "dur" },
new string[] { "sq", "wide", "earL", "earR" },
new string[] { "lean", "tilt", "sq" },
new string[] { "x", "lean", "tilt", "sq" },
new string[] { "open", "mw", "sq", "pitch" },
new string[] { "open", "mw", "sq", "pitch" },
new string[] { "htilt", "earL", "earR", "open", "lx" },
new string[] { "htilt", "earL", "earR", "lx", "wide", "hap", "smile", "open" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "x", "lean" },
new string[] { "pitch", "sq", "lean", "open", "mw" },
new string[] { "pitch", "sq", "armL", "armR", "close" },
new string[] { "pitch", "sq", "armL", "armR", "lean", "open", "mw", "close" },
new string[] { "sq", "pitch", "close" },
new string[] { "P", "head", "roll", "ear", "chest", "body", "tail" },
new string[] { "earL", "hap", "smile", "open", "tongue" },
new string[] { "earL" },
new string[] { "sq", "pitch", "close" },
new string[] { "stretch", "soft" },
new string[] { "sq", "hap", "armL", "armR", "earL", "earR" },
new string[] { "sq" },
new string[] { "sq", "armL", "armR", "earL", "earR", "hap", "smile", "open", "tongue" },
new string[] { "earL", "earR", "armL", "armR", "smile", "open", "tongue" },
new string[] { "dur" },
new string[] { "tongue", "open" },
new string[] { "sq", "lift", "wag", "smile" },
new string[] { "dur", "k" },
new string[] { "dance", "happy", "surprised", "quirk", "squish", "press", "rel" },
new string[] { "lift", "tilt", "turn" },
new string[] { "lift", "tilt", "turn" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "smile" },
new string[] { "x", "pitch" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "pitch", "open", "mw", "sq" },
new string[] { "pitch", "open" },
new string[] { "pitch", "open", "mw", "sq" },
new string[] { "wide" },
new string[] { "wide", "hap" },
new string[] { "pitch", "open", "mw", "sq", "lift" },
new string[] { "pitch", "open", "mw", "sq", "lift" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "lean", "tilt", "pitch" },
new string[] { "lean", "tilt", "pitch" },
new string[] { "tilt", "x", "bend", "htilt" },
new string[] { "winkR" },
new string[] { "winkR" },
new string[] { "hap", "smile" },
new string[] { "stretch" },
new string[] { "hap", "smile" },
new string[] { "pitch", "open", "mw" },
new string[] { "pitch", "open", "mw" },
new string[] { "dur" },
new string[] { "wide", "sq", "earL", "earR" },
new string[] { "x", "lean" },
new string[] { "pitch", "open", "mw" },
new string[] { "lean", "pitch", "open", "mw" },
new string[] { "lx", "earL", "earR", "wide", "open" },
new string[] { "lx", "ly" },
new string[] { "x" },
new string[] { "pitch", "ly", "sq" },
new string[] { "open", "mw", "sq", "pitch", "htilt" },
new string[] { "open", "mw", "sq", "pitch", "htilt" },
new string[] { "earR" },
new string[] { "earR" },
new string[] { "pitch", "ly", "sq", "htilt", "open", "mw" },
new string[] { "sq", "pitch", "hap", "smile" },
new string[] { "sq", "pitch" },
new string[] { "pitch", "sq" },
new string[] { "pitch", "sq" },
new string[] { "sq", "open", "mw", "wide" },
new string[] { "sq" },
new string[] { "open", "mw", "wide" },
new string[] { "dur" },
new string[] { "open", "mw" },
new string[] { "lift", "tilt", "turn", "sq" },
new string[] { "dur", "k", "em" },
new string[] { "dance", "happy", "surprised", "quirk", "squish", "press", "rel" },
new string[] { "pitch", "close", "smile" },
new string[] { "sq", "lift", "bend", "tilt" },
new string[] { "sq", "x", "bend", "tilt", "htilt", "lift", "wag", "armR", "hRy" },
new string[] { "x", "bend", "tilt", "htilt", "sq", "lift", "wag", "armL", "armR", "hRy", "close" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "lift", "sq", "curl" },
new string[] { "lift", "sq", "curl" },
new string[] { "armL", "armR", "close" },
new string[] { "armR", "hRx", "hRy" },
new string[] { "armR", "hRx", "hRy" },
new string[] { "armR", "hRx", "hRy" },
new string[] { "k", "d1", "d2" },
new string[] { "close" },
new string[] { "close" },
new string[] { "hyaw", "twist", "bend", "htilt", "lx", "armR", "hRx", "hRy" },
new string[] { "footL", "sq", "pitch", "armL", "armR", "x", "close" },
new string[] { "footL", "sq", "pitch", "armL", "armR", "x", "close" },
new string[] { "stretch", "soft" },
new string[] { "pitch", "smile", "close" },
new string[] { "x", "bend", "tilt", "wag", "curl" },
new string[] { "x", "bend", "tilt", "wag", "curl" },
new string[] { "close" },
new string[] { "close", "x", "bend", "tilt", "wag", "curl" },
new string[] { "dur" },
new string[] { "wide", "open", "mw" },
new string[] { "lean", "x", "pitch", "open", "mw", "armR", "sq" },
new string[] { "wide", "sq" },
new string[] { "armR", "close", "pitch", "hyaw", "lx", "htilt" },
new string[] { "close", "pitch", "hyaw", "lx", "htilt", "lean", "x" },
new string[] { "armR", "pitch", "ly", "htilt" },
new string[] { "hRx", "hRy" },
new string[] { "hRx", "hRy" },
new string[] { "hRx", "hRy" },
new string[] { "tongue", "open" },
new string[] { "tongue", "open" },
new string[] { "armR", "ly", "pitch" },
new string[] { "armR", "tongue", "pitch", "close", "smile", "ly" },
new string[] { "sqz", "close", "frown", "smile" },
new string[] { "sq", "sqz", "frown", "armL", "armR" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq", "close", "armL", "armR" },
new string[] { "P", "env", "head", "roll", "ear", "body" },
new string[] { "sq", "smile" },
new string[] { "dur" },
new string[] { "close", "pitch" },
new string[] { "sq", "x", "pitch", "close" },
new string[] { "dur", "k", "em" },
new string[] { "dance", "happy", "surprised", "quirk", "squish", "press", "rel" },
new string[] { "smile" },
new string[] { "x", "tilt", "bend", "htilt", "sq" },
new string[] { "hap" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "wag" },
new string[] { "twist", "turn", "pitch", "htilt", "ly", "lx", "hap" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "twist", "turn", "htilt", "lx" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "twist", "turn", "pitch", "htilt", "ly", "lx", "hap" },
new string[] { "h", "ant", "up", "c", "arm", "chain" },
new string[] { "armR" },
new string[] { "armR" },
new string[] { "armR", "hRy" },
new string[] { "x", "tilt", "bend" },
new string[] { "armR", "hap" },
new string[] { "stretch" },
new string[] { "hap", "smile" },
new string[] { "sq" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "sq" },
new string[] { "pitch", "htilt", "ly" },
new string[] { "pitch", "htilt", "ly" },
new string[] { "wag" },
new string[] { "dur" },
new string[] { "wide", "earL", "earR", "sq" },
new string[] { "twist", "turn", "sq", "lean", "x" },
new string[] { "k" },
new string[] { "hyaw", "lx" },
new string[] { "hyaw", "lx" },
new string[] { "sq" },
new string[] { "sq", "close", "smile" },
new string[] { "twist", "turn", "bend", "htilt", "sq", "lean", "x", "close", "earL", "earR", "wide" },
new string[] { "pitch", "ly", "htilt", "smile" },
new string[] { "htilt", "x", "tilt", "close" },
new string[] { "htilt", "x", "tilt", "close" },
new string[] { "pitch", "ly", "htilt", "x", "tilt", "close", "hap" },
new string[] { "sq", "hap", "earL", "earR" },
new string[] { "sq" },
new string[] { "sq", "hap", "smile", "earL", "earR" },
new string[] { "smile", "earL", "earR" },
new string[] { "dur" },
new string[] { "hap" },
new string[] { "sq", "smile" },
new string[] { "dur", "k", "em" },
new string[] { "dance", "happy", "surprised", "quirk", "squish", "press", "rel" },
new string[] { "puff", "pitch" },
new string[] { "puff", "pitch" },
new string[] { "smile" },
new string[] { "sq", "lift", "pitch" },
new string[] { "sq", "lift", "armL", "armR", "pitch" },
new string[] { "sq", "armL", "armR", "pitch" },
new string[] { "armL", "armR" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "h", "ant", "up", "dn", "c", "arm", "x", "st", "air", "fall" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "h", "ant", "up", "dn", "c", "arm", "x", "st", "air", "fall" },
new string[] { "h", "ant", "up", "dn", "c", "arm", "x", "st" },
new string[] { "close", "hap" },
new string[] { "tilt", "bend", "x" },
new string[] { "close", "hap" },
new string[] { "lx", "hyaw" },
new string[] { "lx", "ly", "pitch" },
new string[] { "lx", "ly", "hyaw", "pitch", "sq", "hap" },
new string[] { "tongue", "open", "sq", "pitch" },
new string[] { "tongue", "open", "pitch", "sq" },
new string[] { "sq", "armL", "armR" },
new string[] { "h", "ant", "up", "dn", "c", "arm", "spin", "st", "land", "ev" },
new string[] { "hap" },
new string[] { "stretch" },
new string[] { "hap", "smile" },
new string[] { "h", "ant", "up", "c", "arm", "st" },
new string[] { "h", "ant", "up", "c", "arm", "st", "ev" },
new string[] { "dur" },
new string[] { "wide", "sq" },
new string[] { "sq" },
new string[] { "h", "ant", "up", "c", "arm", "st", "land" },
new string[] { "sq" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "sq", "wide", "smile" },
new string[] { "lx", "ly", "hyaw" },
new string[] { "lx", "ly", "hyaw" },
new string[] { "lx", "ly" },
new string[] { "tongue", "open", "sq", "pitch" },
new string[] { "tongue", "open", "sq", "pitch" },
new string[] { "sq", "pitch" },
new string[] { "sq", "puff", "hap", "smile" },
new string[] { "sq", "puff" },
new string[] { "sq", "pitch", "lx", "ly" },
new string[] { "hLy", "hRy" },
new string[] { "hLy", "hRy" },
new string[] { "sq", "puff", "armL", "armR", "wide" },
new string[] { "sq" },
new string[] { "puff" },
new string[] { "h", "ant", "up", "c", "arm", "st" },
new string[] { "wide" },
new string[] { "dur" },
new string[] { "puff", "wide" },
new string[] { "lift", "sq", "armL", "armR" },
new string[] { "dur", "k" },
new string[] { "dance", "happy", "surprised", "quirk", "squish", "press", "rel" },
new string[] { "next" },
new string[] { "next" },
new string[] { "idle_quirk" },
new string[] { "TL", "S", "hand", "both", "o", "NOHANDS", "jump", "look", "shake", "swing", "steps", "jelly", "land", "popcorn", "croak", "CARD", "DESC", "install", "flavor" }
};
Call(Named(boot_214 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc1227 = _mc;
IC[] _ic213 = _ic;
V R_8 = default;
V REST_9 = default;
V ST_10 = default;
V DESC_11 = default;
V TL_12 = default;
V S_13 = default;
V hand_14 = default;
V both_15 = default;
V o_16 = default;
V NOHANDS_17 = default;
V jump_18 = default;
V steps_19 = default;
V swing_20 = default;
V look_21 = default;
V shake_22 = default;
V jelly_23 = default;
V land_24 = default;
V CARD_25 = default;
V GRP_26 = default;
V flavor_27 = default;
V SHARED_28 = default;
V MOVES_29 = default;
V popcorn_30 = default;
V croak_31 = default;
V PRESS_32 = default;
V REL_33 = default;
V install_34 = default;
V G_35 = default;
if (_self1.IsNullish) _self1 = GlobalV;
TL_12 = Fn((V _self36, int _argc37, V @base_43, V T_44, V _a41, V _a42, V[] _rest38) => {
V B0_45 = default;
V k_46 = default;
V ev_47 = default;
V em_48 = default;
V t_49 = default;
V o_50 = default;
if (_self36.IsNullish) _self36 = GlobalV;
@base_43 = (@base_43 is var _t51 && Truthy(_t51) ? _t51 : NewObj(0).V);
T_44 = (T_44 is var _t52 && Truthy(_t52) ? _t52 : ((V)(1D)));
B0_45 = Fn((V _arrowThis60, int _argc53, V p_59, V _a56, V _a57, V _a58, V[] _rest54) => {
return (HasProperty(@base_43, p_59) ? GetK(@base_43, p_59) : GetK(REST_9, p_59));
}, 1, "", true);
k_46 = NewObj(0).V;
ev_47 = Arr();
em_48 = Arr();
t_49 = ((V)(0D));
o_50 = NewObj(12).Getter("t", Fn((V _self61, int _argc62, V _a64, V _a65, V _a66, V _a67, V[] _rest63) => {
if (_self61.IsNullish) _self61 = GlobalV;
return t_49;
return default;
}, 0, "t", false)).Put("b", B0_45).Put("to", Fn((V _self68, int _argc69, V dt_75, V v_76, V ez_77, V _a74, V[] _rest70) => {
MC[] _mc82 = _mc;
if (_self68.IsNullish) _self68 = GlobalV;
dt_75 = ((V)((ToNum(dt_75) * ToNum(T_44))));
{
foreach (V _k78 in ForInKeys(v_76)) {
V p_79 = default;
p_79 = _k78;
V L_80 = default;
L_80 = (GetK(k_46, p_79) is var _t81 && Truthy(_t81) ? _t81 : SetK(k_46, p_79, Arr(Arr(((V)(0D)), Call(B0_45, V.Undef, p_79)))));
if (Lt(GetI(GetIdx(L_80, (ToNum(GetLen(L_80)) - 1D)), 0), t_49)) {
PushC(L_80, ref _mc82[0], Arr(t_49, GetI(GetIdx(L_80, (ToNum(GetLen(L_80)) - 1D)), 1), ((V)("l"))));
}
}
}
t_49 = Add(t_49, dt_75);
{
foreach (V _k83 in ForInKeys(v_76)) {
V p_84 = default;
p_84 = _k83;
PushC(GetK(k_46, p_84), ref _mc82[1], Arr(t_49, GetK(v_76, p_84), (ez_77 is var _t85 && Truthy(_t85) ? _t85 : ((V)("io")))));
}
}
return o_50;
return default;
}, 3, "to", false)).Put("wait", Fn((V _self86, int _argc87, V dt_93, V _a90, V _a91, V _a92, V[] _rest88) => {
if (_self86.IsNullish) _self86 = GlobalV;
t_49 = Add(t_49, ((V)((ToNum(dt_93) * ToNum(T_44)))));
return o_50;
return default;
}, 1, "wait", false)).Put("at", Fn((V _self94, int _argc95, V x_101, V _a98, V _a99, V _a100, V[] _rest96) => {
if (_self94.IsNullish) _self94 = GlobalV;
t_49 = x_101;
return o_50;
return default;
}, 1, "at", false)).Put("e", Fn((V _self102, int _argc103, V _a105, V _a106, V _a107, V _a108, V[] _rest104) => {
MC[] _mc110 = _mc;
V a_109 = default;
if (_self102.IsNullish) _self102 = GlobalV;
a_109 = RestArgs(0, _argc103, _a105, _a106, _a107, _a108, _rest104);
PushC(ev_47, ref _mc110[2], new ArrBuilder().Add(t_49).Spread(a_109).V);
return o_50;
return default;
}, 1, "e", false)).Put("em", Fn((V _self111, int _argc112, V dur_118, V every_119, V preset_120, V where_121, V[] _rest113) => {
MC[] _mc123 = _mc;
V n_122 = default;
if (_self111.IsNullish) _self111 = GlobalV;
n_122 = (_argc112 > 4 ? _rest113[0] : V.Undef);
PushC(em_48, ref _mc123[3], Arr(t_49, Add(t_49, dur_118), every_119, preset_120, where_121, n_122));
return o_50;
return default;
}, 5, "em", false)).Put("osc", Fn((V _self124, int _argc125, V dt_131, V n_132, V A_133, V B_134, V[] _rest126) => {
MC[] _mc141 = _mc;
double h_136 = 0;
V ez_135 = default;
if (_self124.IsNullish) _self124 = GlobalV;
ez_135 = (_argc125 > 4 ? _rest126[0] : V.Undef);
h_136 = ((ToNum(dt_131) / ToNum(n_132)) / 2D);
{
double i_137 = 0;
i_137 = 0D;
while (true) {
if (!(Lt(((V)(i_137)), n_132))) break;
InvokeC(InvokeC(o_50, "to", ref _mc141[4], ((V)(h_136)), A_133, (ez_135 is var _t140 && Truthy(_t140) ? _t140 : ((V)("io")))), "to", ref _mc141[5], ((V)(h_136)), B_134, (ez_135 is var _t139 && Truthy(_t139) ? _t139 : ((V)("io"))));
i_137++;
}
}
return o_50;
return default;
}, 5, "osc", false)).Put("rest", Fn((V _self142, int _argc143, V dt_149, V ez_150, V _a147, V _a148, V[] _rest144) => {
MC[] _mc155 = _mc;
V b_151 = default;
if (_self142.IsNullish) _self142 = GlobalV;
b_151 = NewObj(0).V;
{
foreach (V _k152 in ForInKeys(k_46)) {
V p_153 = default;
p_153 = _k152;
SetK(b_151, p_153, Call(B0_45, V.Undef, p_153));
}
}
return InvokeC(o_50, "to", ref _mc155[6], (dt_149 is var _t154 && Truthy(_t154) ? _t154 : ((V)(450D))), b_151, ez_150);
return default;
}, 2, "rest", false)).Put("out", Fn((V _self156, int _argc157, V x_163, V loop_164, V _a161, V _a162, V[] _rest158) => {
MC[] _mc179 = _mc;
IC[] _ic183 = _ic;
if (_self156.IsNullish) _self156 = GlobalV;
{
foreach (V _k165 in ForInKeys(@base_43)) {
V p_166 = default;
p_166 = _k165;
if (!(Truthy(GetK(k_46, p_166)))) {
SetK(k_46, p_166, Arr(Arr(((V)(0D)), GetK(@base_43, p_166))));
}
}
}
{
foreach (V _k167 in ForInKeys(k_46)) {
V p_168 = default;
p_168 = _k167;
V L_169 = default;
L_169 = InvokeC(GetK(k_46, p_168), "sort", ref _mc179[7], Fn((V _arrowThis178, int _argc170, V a_176, V b_177, V _a174, V _a175, V[] _rest171) => {
return ((V)((ToNum(GetI(a_176, 0)) - ToNum(GetI(b_177, 0)))));
}, 2, "", true));
if ((GtN(GetLen(L_169), 1D) && Lt(GetI(GetIdx(L_169, (ToNum(GetLen(L_169)) - 1D)), 0), t_49))) {
PushC(L_169, ref _mc179[8], Arr(t_49, GetI(GetIdx(L_169, (ToNum(GetLen(L_169)) - 1D)), 1), ((V)("l"))));
}
if (Truthy((loop_164 is var _t180 && !Truthy(_t180) ? _t180 : (GtN(GetLen(L_169), 1D) ? V.True : V.False)))) {
V a_181 = default;
V b_182 = default;
a_181 = GetI(GetI(L_169, 0), 1);
b_182 = GetI(GetIdx(L_169, (ToNum(GetLen(L_169)) - 1D)), 1);
if ((SEqS(p_168, "spin") ? (System.Math.Abs((((((ToNum(b_182) - ToNum(a_181)) % 360D) + 540D) % 360D) - 180D)) > 0.5) : (System.Math.Abs((ToNum(b_182) - ToNum(a_181))) > 0.000001))) {
PushC(SetC(R_8, "LOOPWARN", (GetC(R_8, "LOOPWARN", ref _ic183[0]) is var _t184 && Truthy(_t184) ? _t184 : Arr()), ref _ic183[1]), ref _mc179[9], ((V)(JsStrBuf.Begin().V(p_168).S(" ").V(a_181).S("->").V(b_182).End())));
}
}
}
}
InvokeC(ev_47, "sort", ref _mc179[10], Fn((V _arrowThis193, int _argc185, V a_191, V b_192, V _a189, V _a190, V[] _rest186) => {
return ((V)((ToNum(GetI(a_191, 0)) - ToNum(GetI(b_192, 0)))));
}, 2, "", true));
return Object_assign((Truthy(loop_164) ? Lit(ref _sh[0], _ln[0], t_49) : Lit(ref _sh[1], _ln[1], t_49)), Lit(ref _sh[2], _ln[2], k_46, ev_47, em_48), (x_163 is var _t194 && Truthy(_t194) ? _t194 : NewObj(0).V));
return default;
}, 2, "out", false)).Put("done", Fn((V _self195, int _argc196, V x_202, V _a199, V _a200, V _a201, V[] _rest197) => {
MC[] _mc203 = _mc;
if (_self195.IsNullish) _self195 = GlobalV;
return InvokeC(o_50, "out", ref _mc203[11], x_202);
return default;
}, 1, "done", false)).Put("loop", Fn((V _self204, int _argc205, V x_211, V _a208, V _a209, V _a210, V[] _rest206) => {
MC[] _mc212 = _mc;
if (_self204.IsNullish) _self204 = GlobalV;
return InvokeC(o_50, "out", ref _mc212[12], x_211, (true ? V.True : V.False));
return default;
}, 1, "loop", false)).V;
return o_50;
return default;
}, 2, "TL", false);
R_8 = GetC(GV("window", ref _ic213[2]), "RiveRig", ref _ic213[3]);
if (((((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "REST", ref _ic213[4])))) || !(Truthy(GetC(R_8, "GROUPS", ref _ic213[5])))) || !(Truthy(GetC(GetC(R_8, "STATES", ref _ic213[6]), "dance", ref _ic213[7])))) || !(Truthy(GetC(GetC(R_8, "STATES", ref _ic213[8]), "poke_head", ref _ic213[9]))))) {
Call(GV("setTimeout", ref _ic213[10]), V.Undef, boot_214.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_8, "petV", ref _ic213[11]))) {
return default;
}
SetC(R_8, "petV", ((V)(1D)), ref _ic213[12]);
REST_9 = GetC(R_8, "REST", ref _ic213[13]);
ST_10 = NewObj(0).V;
DESC_11 = SetC(R_8, "DESC", (GetC(R_8, "DESC", ref _ic213[14]) is var _t215 && Truthy(_t215) ? _t215 : NewObj(0).V), ref _ic213[15]);
S_13 = Fn((V _arrowThis223, int _argc216, V s_222, V _a219, V _a220, V _a221, V[] _rest217) => {
return (LtN(s_222, 0D) ? Lit(ref _sh[3], _ln[3], ((V)("armL")), ((V)("hLx")), ((V)("hLy")), ((V)("earL")), ((V)("winkL")), ((V)("footL")), ((V)("pawL"))) : Lit(ref _sh[4], _ln[4], ((V)("armR")), ((V)("hRx")), ((V)("hRy")), ((V)("earR")), ((V)("winkR")), ((V)("footR")), ((V)("pawR"))));
}, 1, "", true);
hand_14 = Fn((V _arrowThis233, int _argc224, V s_230, V inX_231, V y_232, V _a229, V[] _rest225) => {
IC[] _ic235 = _ic;
V k_234 = default;
k_234 = Call(S_13, V.Undef, s_230);
return NewObj(2).PutK(GetC(k_234, "hx", ref _ic235[16]), (LtN(s_230, 0D) ? inX_231 : ((V)((-ToNum(inX_231)))))).PutK(GetC(k_234, "hy", ref _ic235[17]), y_232).V;
return default;
}, 3, "", true);
both_15 = Fn((V _arrowThis244, int _argc236, V inX_242, V y_243, V _a240, V _a241, V[] _rest237) => {
return Object_assign(Call(hand_14, V.Undef, ((V)((-1D))), inX_242, y_243), Call(hand_14, V.Undef, ((V)(1D)), inX_242, y_243));
}, 2, "", true);
o_16 = Fn((V _arrowThis252, int _argc245, V _a247, V _a248, V _a249, V _a250, V[] _rest246) => {
IC[] _ic253 = _ic;
V a_251 = default;
a_251 = RestArgs(0, _argc245, _a247, _a248, _a249, _a250, _rest246);
return InvokeSpread(GV("Object", ref _ic253[18]), "assign", new ArrBuilder().Add(NewObj(0).V).Spread(a_251).V);
}, 1, "", true);
NOHANDS_17 = Call(both_15, V.Undef, ((V)(0D)), ((V)(0D)));
jump_18 = Fn((V _arrowThis262, int _argc254, V t_260, V J_261, V _a258, V _a259, V[] _rest255) => {
MC[] _mc279 = _mc;
IC[] _ic273 = _ic;
V h_263 = default;
V up_264 = default;
V dn_265 = default;
V c_266 = default;
V ant_267 = default;
V arm_268 = default;
V st_269 = default;
V a_270 = default;
V b_271 = default;
J_261 = (J_261 is var _t272 && Truthy(_t272) ? _t272 : NewObj(0).V);
h_263 = (GetC(J_261, "h", ref _ic273[19]) is var _t274 && Truthy(_t274) ? _t274 : ((V)(12D)));
up_264 = (GetC(J_261, "up", ref _ic273[20]) is var _t275 && Truthy(_t275) ? _t275 : ((V)(260D)));
dn_265 = (GetC(J_261, "dn", ref _ic273[21]) is var _t276 && Truthy(_t276) ? _t276 : ((V)(Round((ToNum(up_264) * 0.92)))));
c_266 = (GetC(J_261, "c", ref _ic273[23]).IsNullish ? ((V)(0.18)) : GetC(J_261, "c", ref _ic273[22]));
ant_267 = (GetC(J_261, "ant", ref _ic273[24]) is var _t277 && Truthy(_t277) ? _t277 : ((V)(170D)));
arm_268 = (GetC(J_261, "arm", ref _ic273[26]).IsNullish ? ((V)(40D)) : GetC(J_261, "arm", ref _ic273[25]));
st_269 = (GetC(J_261, "st", ref _ic273[27]) is var _t278 && Truthy(_t278) ? _t278 : ((V)(1D)));
InvokeC(t_260, "to", ref _mc279[13], ant_267, Call(o_16, V.Undef, Lit(ref _sh[5], _ln[5], c_266, ((V)((-0.1))), ((V)((-8D))), ((V)((-8D)))), GetC(J_261, "pre", ref _ic273[28])), ((V)("io")));
a_270 = GetC(t_260, "t", ref _ic273[29]);
InvokeC(InvokeC(t_260, "to", ref _mc279[14], up_264, Call(o_16, V.Undef, Lit(ref _sh[7], _ln[7], h_263), GetC(J_261, "air", ref _ic273[31])), ((V)("o"))), "to", ref _mc279[15], dn_265, Call(o_16, V.Undef, Lit(ref _sh[6], _ln[6], ((V)(0D))), GetC(J_261, "fall", ref _ic273[30])), ((V)("i")));
b_271 = GetC(t_260, "t", ref _ic273[32]);
if (!GetC(J_261, "x", ref _ic273[33]).IsNullish) {
InvokeC(InvokeC(t_260, "at", ref _mc279[16], ((V)((ToNum(a_270) - 30D)))), "to", ref _mc279[17], Add(Add(up_264, dn_265), ((V)(30D))), Lit(ref _sh[8], _ln[8], GetC(J_261, "x", ref _ic273[34])), ((V)("io")));
}
if (Truthy(GetC(J_261, "spin", ref _ic273[35]))) {
InvokeC(InvokeC(t_260, "at", ref _mc279[18], a_270), "to", ref _mc279[19], Add(up_264, dn_265), Lit(ref _sh[9], _ln[9], GetC(J_261, "spin", ref _ic273[36])), ((V)("io")));
}
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_260, "at", ref _mc279[20], a_270), "to", ref _mc279[21], ((V)(80D)), Lit(ref _sh[13], _ln[13], ((V)(((-0.16) * ToNum(st_269))))), ((V)("o"))), "to", ref _mc279[22], ((V)((ToNum(up_264) - 80D))), Lit(ref _sh[12], _ln[12], ((V)((-0.03)))), ((V)("io"))), "to", ref _mc279[23], ((V)((ToNum(dn_265) * 0.6))), Lit(ref _sh[11], _ln[11], ((V)((-0.02)))), ((V)("io"))), "to", ref _mc279[24], ((V)((ToNum(dn_265) * 0.4))), Lit(ref _sh[10], _ln[10], ((V)(((-0.09) * ToNum(st_269))))), ((V)("i")));
InvokeC(InvokeC(InvokeC(t_260, "at", ref _mc279[25], Add(a_270, ((V)(40D)))), "to", ref _mc279[26], ((V)((ToNum(up_264) - 40D))), Lit(ref _sh[15], _ln[15], arm_268, arm_268, ((V)(0.12))), ((V)("o"))), "to", ref _mc279[27], dn_265, Lit(ref _sh[14], _ln[14], ((V)((ToNum(arm_268) * 0.6))), ((V)((ToNum(arm_268) * 0.6))), ((V)((-0.04)))), ((V)("io")));
InvokeC(t_260, "at", ref _mc279[28], b_271);
if (Truthy(GetC(J_261, "spin", ref _ic273[37]))) {
InvokeC(t_260, "to", ref _mc279[29], ((V)(1D)), Lit(ref _sh[16], _ln[16], ((V)(0D))), ((V)("l")));
}
InvokeC((GetC(J_261, "ev", ref _ic273[38]) is var _t288 && Truthy(_t288) ? _t288 : Arr()), "forEach", ref _mc279[30], Fn((V _arrowThis287, int _argc280, V e_286, V _a283, V _a284, V _a285, V[] _rest281) => {
return InvokeSpread(t_260, "e", new ArrBuilder().Spread(e_286).V);
}, 1, "", true));
if (Truthy(GetC(J_261, "chain", ref _ic273[39]))) {
return InvokeC(t_260, "to", ref _mc279[31], ((V)(80D)), Call(o_16, V.Undef, Lit(ref _sh[17], _ln[17], ((V)((ToNum(c_266) * 1.1))), ((V)((-0.08))), ((V)((-6D))), ((V)((-6D)))), GetC(J_261, "land", ref _ic273[40])), ((V)("o")));
}
return InvokeC(InvokeC(InvokeC(t_260, "to", ref _mc279[32], ((V)(80D)), Call(o_16, V.Undef, Lit(ref _sh[20], _ln[20], ((V)((ToNum(c_266) * 1.2))), ((V)((-0.12))), ((V)((-6D))), ((V)((-6D)))), GetC(J_261, "land", ref _ic273[41])), ((V)("o"))), "to", ref _mc279[33], ((V)(150D)), Lit(ref _sh[19], _ln[19], ((V)((-0.05))), ((V)(0.03)), ((V)(4D)), ((V)(4D))), ((V)("io"))), "to", ref _mc279[34], ((V)(140D)), Lit(ref _sh[18], _ln[18], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "", true);
steps_19 = Fn((V _arrowThis299, int _argc289, V t_295, V dur_296, V n_297, V h_298, V[] _rest290) => {
MC[] _mc304 = _mc;
double q_300 = 0;
q_300 = ((ToNum(dur_296) / ToNum(n_297)) / 2D);
{
double i_301 = 0;
i_301 = 0D;
while (true) {
if (!(Lt(((V)(i_301)), n_297))) break;
V f_303 = default;
f_303 = ((V)((NumTruthy((i_301 % 2D)) ? "footR" : "footL")));
InvokeC(InvokeC(t_295, "to", ref _mc304[35], ((V)(q_300)), NewObj(1).PutK(f_303, h_298).V, ((V)("o"))), "to", ref _mc304[36], ((V)(q_300)), NewObj(1).PutK(f_303, ((V)(0D))).V, ((V)("i")));
i_301++;
}
}
return t_295;
return default;
}, 4, "", true);
swing_20 = Fn((V _arrowThis316, int _argc305, V t_311, V dur_312, V n_313, V A_314, V[] _rest306) => {
MC[] _mc324 = _mc;
double h_317 = 0;
V z_318 = default;
V ez_315 = default;
ez_315 = (_argc305 > 4 ? _rest306[0] : V.Undef);
h_317 = (ToNum(dur_312) / ToNum(Add(n_313, ((V)(1D)))));
{
double i_319 = 0;
i_319 = 0D;
while (true) {
if (!(Lt(((V)(i_319)), n_313))) break;
V v_321 = default;
v_321 = NewObj(0).V;
{
foreach (V _k322 in ForInKeys(A_314)) {
V p_323 = default;
p_323 = _k322;
SetK(v_321, p_323, Add(InvokeC(t_311, "b", ref _mc324[37], p_323), ((V)((ToNum(GetK(A_314, p_323)) * (NumTruthy((i_319 % 2D)) ? (-1D) : 1D))))));
}
}
InvokeC(t_311, "to", ref _mc324[38], ((V)(h_317)), v_321, (ez_315 is var _t325 && Truthy(_t325) ? _t325 : ((V)("io"))));
i_319++;
}
}
z_318 = NewObj(0).V;
{
foreach (V _k326 in ForInKeys(A_314)) {
V p_327 = default;
p_327 = _k326;
SetK(z_318, p_327, InvokeC(t_311, "b", ref _mc324[39], p_327));
}
}
return InvokeC(t_311, "to", ref _mc324[40], ((V)(h_317)), z_318, (ez_315 is var _t328 && Truthy(_t328) ? _t328 : ((V)("io"))));
return default;
}, 5, "", true);
look_21 = Fn((V _arrowThis339, int _argc329, V t_335, V from_336, V to_337, V J_338, V[] _rest330) => {
MC[] _mc354 = _mc;
IC[] _ic351 = _ic;
V s_340 = default;
double dir_341 = 0;
V k_342 = default;
V d1_343 = default;
V d2_344 = default;
V T_345 = default;
double bendTo_346 = 0;
double twTo_347 = 0;
V e1_348 = default;
J_338 = (J_338 is var _t349 && Truthy(_t349) ? _t349 : NewObj(0).V);
s_340 = (((V)(Sign((ToNum(to_337) - ToNum(from_336))))) is var _t350 && Truthy(_t350) ? _t350 : ((V)(1D)));
dir_341 = Sign(ToNum(to_337));
k_342 = (GetC(J_338, "k", ref _ic351[43]).IsNullish ? ((V)(1D)) : GetC(J_338, "k", ref _ic351[42]));
d1_343 = (GetC(J_338, "d1", ref _ic351[44]) is var _t352 && Truthy(_t352) ? _t352 : ((V)(170D)));
d2_344 = (GetC(J_338, "d2", ref _ic351[45]) is var _t353 && Truthy(_t353) ? _t353 : ((V)(210D)));
T_345 = GetC(t_335, "t", ref _ic351[46]);
bendTo_346 = ((dir_341 * 4D) * ToNum(k_342));
twTo_347 = ((ToNum(to_337) * 0.36) * ToNum(k_342));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_335, "to", ref _mc354[41], ((V)(110D)), Lit(ref _sh[24], _ln[24], ((V)((dir_341 * 0.9)))), ((V)("o"))), "e", ref _mc354[42], ((V)("blink"))), "to", ref _mc354[43], d1_343, Lit(ref _sh[23], _ln[23], ((V)((ToNum(Add(from_336, to_337)) / 2D))), ((V)((-0.2))), ((V)((ToNum(s_340) * 7D))), ((V)(((-ToNum(s_340)) * 7D)))), ((V)("i"))), "to", ref _mc354[44], d2_344, Lit(ref _sh[22], _ln[22], Add(to_337, ((V)((ToNum(s_340) * 0.08)))), ((V)(0.05)), ((V)(((-ToNum(s_340)) * 3D))), ((V)((ToNum(s_340) * 3D))), ((V)(((dir_341 * 3D) - bendTo_346)))), ((V)("o"))), "to", ref _mc354[45], ((V)(320D)), Lit(ref _sh[21], _ln[21], to_337, ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
e1_348 = GetC(t_335, "t", ref _ic351[47]);
InvokeC(InvokeC(InvokeC(t_335, "at", ref _mc354[46], Add(T_345, ((V)(200D)))), "to", ref _mc354[47], Add(d1_343, d2_344), Lit(ref _sh[26], _ln[26], ((V)((twTo_347 + ((ToNum(s_340) * 0.06) * ToNum(k_342))))), ((V)((bendTo_346 + ((ToNum(s_340) * 1.2) * ToNum(k_342)))))), ((V)("io"))), "to", ref _mc354[48], ((V)(360D)), Lit(ref _sh[25], _ln[25], ((V)(twTo_347)), ((V)(bendTo_346))), ((V)("io")));
return InvokeC(t_335, "at", ref _mc354[49], ((V)(Max(ToNum(e1_348), ToNum(GetC(t_335, "t", ref _ic351[48]))))));
return default;
}, 4, "", true);
shake_22 = Fn((V _arrowThis363, int _argc355, V t_361, V J_362, V _a359, V _a360, V[] _rest356) => {
MC[] _mc435 = _mc;
IC[] _ic370 = _ic;
V env_364 = default;
V P_365 = default;
V a_366 = default;
V lag_367 = default;
V tr_368 = default;
V e_369 = default;
env_364 = (GetC(J_362, "env", ref _ic370[49]) is var _t371 && Truthy(_t371) ? _t371 : Arr(((V)(0.45)), ((V)(0.85)), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.6)), ((V)(0.35)), ((V)(0.15))));
P_365 = (GetC(J_362, "P", ref _ic370[50]) is var _t372 && Truthy(_t372) ? _t372 : ((V)(110D)));
a_366 = GetC(t_361, "t", ref _ic370[51]);
lag_367 = (GetC(J_362, "lag", ref _ic370[52]) is var _t373 && Truthy(_t373) ? _t373 : ((V)((ToNum(P_365) * 0.4))));
tr_368 = Fn((V _arrowThis382, int _argc374, V off_380, V f_381, V _a378, V _a379, V[] _rest375) => {
MC[] _mc383 = _mc;
IC[] _ic394 = _ic;
InvokeC(t_361, "at", ref _mc383[50], Add(a_366, off_380));
InvokeC(env_364, "forEach", ref _mc383[52], Fn((V _arrowThis392, int _argc384, V m_390, V i_391, V _a388, V _a389, V[] _rest385) => {
MC[] _mc393 = _mc;
InvokeC(t_361, "to", ref _mc393[51], P_365, Call(f_381, V.Undef, ((V)(((NumTruthy((ToNum(i_391) % 2D)) ? (-1D) : 1D) * ToNum(m_390))))), ((V)("io")));
return default;
}, 2, "", true));
InvokeC(t_361, "to", ref _mc383[53], P_365, Call(f_381, V.Undef, ((V)(0D))), ((V)("io")));
return GetC(t_361, "t", ref _ic394[53]);
return default;
}, 2, "", true);
e_369 = Call(tr_368, V.Undef, ((V)(0D)), Fn((V _arrowThis402, int _argc395, V s_401, V _a398, V _a399, V _a400, V[] _rest396) => {
IC[] _ic403 = _ic;
return Lit(ref _sh[27], _ln[27], ((V)((ToNum(s_401) * ToNum((GetC(J_362, "head", ref _ic403[54]) is var _t404 && Truthy(_t404) ? _t404 : ((V)(0.38))))))), ((V)((ToNum(s_401) * ToNum((GetC(J_362, "roll", ref _ic403[55]) is var _t405 && Truthy(_t405) ? _t405 : ((V)(4D))))))), ((V)(((-ToNum(s_401)) * ToNum((GetC(J_362, "ear", ref _ic403[56]) is var _t406 && Truthy(_t406) ? _t406 : ((V)(12D))))))), ((V)((ToNum(s_401) * ToNum((GetC(J_362, "ear", ref _ic403[57]) is var _t407 && Truthy(_t407) ? _t407 : ((V)(12D))))))));
}, 1, "", true));
if (Truthy(GetC(J_362, "chest", ref _ic370[58]))) {
e_369 = ((V)(Max(ToNum(e_369), ToNum(Call(tr_368, V.Undef, lag_367, Fn((V _arrowThis415, int _argc408, V s_414, V _a411, V _a412, V _a413, V[] _rest409) => {
IC[] _ic416 = _ic;
return Lit(ref _sh[28], _ln[28], ((V)((ToNum(s_414) * ToNum(GetC(J_362, "chest", ref _ic416[59]))))));
}, 1, "", true))))));
}
if (Truthy(GetC(J_362, "body", ref _ic370[60]))) {
e_369 = ((V)(Max(ToNum(e_369), ToNum(Call(tr_368, V.Undef, ((V)((ToNum(lag_367) * 1.6))), Fn((V _arrowThis424, int _argc417, V s_423, V _a420, V _a421, V _a422, V[] _rest418) => {
IC[] _ic425 = _ic;
return Lit(ref _sh[29], _ln[29], ((V)((ToNum(s_423) * ToNum(GetC(J_362, "body", ref _ic425[61]))))), ((V)(((ToNum(s_423) * ToNum(GetC(J_362, "body", ref _ic425[62]))) * 2.4))));
}, 1, "", true))))));
}
if (Truthy(GetC(J_362, "tail", ref _ic370[63]))) {
e_369 = ((V)(Max(ToNum(e_369), ToNum(Call(tr_368, V.Undef, ((V)((ToNum(lag_367) * 2.2))), Fn((V _arrowThis433, int _argc426, V s_432, V _a429, V _a430, V _a431, V[] _rest427) => {
IC[] _ic434 = _ic;
return Lit(ref _sh[30], _ln[30], ((V)((ToNum(s_432) * ToNum(GetC(J_362, "tail", ref _ic434[64]))))));
}, 1, "", true))))));
}
return InvokeC(t_361, "at", ref _mc435[54], e_369);
return default;
}, 2, "", true);
jelly_23 = Fn((V _arrowThis447, int _argc436, V t_442, V a_443, V n_444, V per_445, V[] _rest437) => {
MC[] _mc451 = _mc;
V ch_446 = default;
ch_446 = (_argc436 > 4 ? _rest437[0] : V.Undef);
ch_446 = (ch_446 is var _t448 && Truthy(_t448) ? _t448 : ((V)("sq")));
{
double i_449 = 0;
i_449 = 0D;
while (true) {
if (!(Lt(((V)(i_449)), n_444))) break;
InvokeC(t_442, "to", ref _mc451[55], ((V)((ToNum(per_445) / 2D))), NewObj(1).PutK(ch_446, ((V)((((NumTruthy((i_449 % 2D)) ? 1D : (-1D)) * ToNum(a_443)) * Pow(0.55, i_449))))).V, ((V)("io")));
i_449++;
}
}
return InvokeC(t_442, "to", ref _mc451[56], ((V)((ToNum(per_445) / 2D))), NewObj(1).PutK(ch_446, ((V)(0D))).V, ((V)("io")));
return default;
}, 5, "", true);
land_24 = Fn((V _arrowThis462, int _argc452, V t_458, V a_459, V n_460, V per_461, V[] _rest453) => {
MC[] _mc466 = _mc;
IC[] _ic465 = _ic;
V q_463 = default;
V e_464 = default;
q_463 = GetC(t_458, "t", ref _ic465[65]);
Call(jelly_23, V.Undef, t_458, a_459, n_460, per_461);
e_464 = GetC(t_458, "t", ref _ic465[66]);
return InvokeC(InvokeC(InvokeC(t_458, "at", ref _mc466[57], q_463), "to", ref _mc466[58], ((V)(Min(320D, (ToNum(e_464) - ToNum(q_463))))), Lit(ref _sh[31], _ln[31], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "at", ref _mc466[59], e_464);
return default;
}, 4, "", true);
CARD_25 = Lit(ref _sh[41], _ln[41], Lit(ref _sh[32], _ln[32], ((V)(0.86)), ((V)(1.2)), ((V)(1.1)), ((V)(1.6)), ((V)(1.3))), Lit(ref _sh[33], _ln[33], ((V)(1.06)), ((V)(1.3)), ((V)(1.15)), ((V)(1D)), ((V)(1D)), ((V)(1.3))), Lit(ref _sh[34], _ln[34], ((V)(0.78)), ((V)(0.9)), ((V)(0.85)), ((V)(1.2))), Lit(ref _sh[35], _ln[35], ((V)(1.18)), ((V)(0.75)), ((V)(0.8)), ((V)(0.8))), Lit(ref _sh[36], _ln[36], ((V)(0.94)), ((V)(1.25)), ((V)(1.1)), ((V)(1.8)), ((V)(1.1))), Lit(ref _sh[37], _ln[37], ((V)(0.86)), ((V)(1.15)), ((V)(0.9)), ((V)(1.4))), Lit(ref _sh[38], _ln[38], ((V)(1.25)), ((V)(0.7)), ((V)(0.9)), ((V)(0.7)), ((V)(1.3))), Lit(ref _sh[39], _ln[39], ((V)(1.2)), ((V)(0.85)), ((V)(0.9)), ((V)(1.3))), Lit(ref _sh[40], _ln[40], ((V)(0.9)), ((V)(1.3)), ((V)(1D)), ((V)(1D))));
GRP_26 = Lit(ref _sh[42], _ln[42], ((V)("b")), ((V)("b")), ((V)("s")), ((V)("s")), ((V)("s")), ((V)("s")), ((V)("w")), ((V)("e")), ((V)("e")), ((V)("c")));
flavor_27 = Fn((V _arrowThis475, int _argc467, V st_473, V c_474, V _a471, V _a472, V[] _rest468) => {
MC[] _mc501 = _mc;
IC[] _ic478 = _ic;
V T_476 = default;
V @out_477 = default;
if (Truthy((((((!(Truthy(st_473)) ? V.True : V.False) is var _t479 && Truthy(_t479) ? _t479 : GetC(st_473, "seq", ref _ic478[67])) is var _t480 && Truthy(_t480) ? _t480 : GetC(st_473, "fx", ref _ic478[68])) is var _t481 && Truthy(_t481) ? _t481 : GetC(st_473, "prop", ref _ic478[69])) is var _t482 && Truthy(_t482) ? _t482 : (!(Truthy(GetC(st_473, "k", ref _ic478[70]))) ? V.True : V.False)))) {
return V.Null;
}
T_476 = (GetC(c_474, "T", ref _ic478[71]) is var _t483 && Truthy(_t483) ? _t483 : ((V)(1D)));
@out_477 = Object_assign(NewObj(0).V, st_473, Lit(ref _sh[43], _ln[43], NewObj(0).V));
{
foreach (V _k484 in ForInKeys(GetC(st_473, "k", ref _ic478[72]))) {
V p_485 = default;
p_485 = _k484;
V a_486 = default;
V r_487 = default;
a_486 = (Truthy(GetK(GRP_26, p_485)) ? (GetK(c_474, GetK(GRP_26, p_485)) is var _t488 && Truthy(_t488) ? _t488 : ((V)(1D))) : ((V)(1D)));
r_487 = (GetK(REST_9, p_485) is var _t489 && Truthy(_t489) ? _t489 : ((V)(0D)));
SetK(GetC(@out_477, "k", ref _ic478[74]), p_485, InvokeC(GetK(GetC(st_473, "k", ref _ic478[73]), p_485), "map", ref _mc501[61], Fn((V _arrowThis497, int _argc490, V q_496, V _a493, V _a494, V _a495, V[] _rest491) => {
MC[] _mc500 = _mc;
V v_498 = default;
V n_499 = default;
v_498 = Add(r_487, ((V)(((ToNum(GetI(q_496, 1)) - ToNum(r_487)) * ToNum(a_486)))));
if (SEqS(p_485, "sq")) {
v_498 = ((V)(Max((-0.26), Min(0.36, ToNum(v_498)))));
}
n_499 = Arr(((V)((ToNum(GetI(q_496, 0)) * ToNum(T_476)))), v_498);
if (Truthy(GetI(q_496, 2))) {
PushC(n_499, ref _mc500[60], GetI(q_496, 2));
}
return n_499;
return default;
}, 1, "", true)));
}
}
if (Truthy(GetC(st_473, "dur", ref _ic478[75]))) {
SetC(@out_477, "dur", ((V)((ToNum(GetC(st_473, "dur", ref _ic478[76])) * ToNum(T_476)))), ref _ic478[77]);
}
if (Truthy(GetC(st_473, "loop", ref _ic478[78]))) {
SetC(@out_477, "loop", ((V)((ToNum(GetC(st_473, "loop", ref _ic478[79])) * ToNum(T_476)))), ref _ic478[80]);
}
if (Truthy(GetC(st_473, "ev", ref _ic478[81]))) {
SetC(@out_477, "ev", InvokeC(GetC(st_473, "ev", ref _ic478[82]), "map", ref _mc501[64], Fn((V _arrowThis509, int _argc502, V e_508, V _a505, V _a506, V _a507, V[] _rest503) => {
MC[] _mc510 = _mc;
return InvokeC(Arr(((V)((ToNum(GetI(e_508, 0)) * ToNum(T_476))))), "concat", ref _mc510[63], InvokeC(e_508, "slice", ref _mc510[62], ((V)(1D))));
}, 1, "", true)), ref _ic478[83]);
}
if (Truthy(GetC(st_473, "emit", ref _ic478[84]))) {
SetC(@out_477, "emit", InvokeC(GetC(st_473, "emit", ref _ic478[85]), "map", ref _mc501[67], Fn((V _arrowThis518, int _argc511, V m_517, V _a514, V _a515, V _a516, V[] _rest512) => {
MC[] _mc519 = _mc;
return InvokeC(Arr(((V)((ToNum(GetI(m_517, 0)) * ToNum(T_476)))), ((V)((ToNum(GetI(m_517, 1)) * ToNum(T_476)))), ((V)((ToNum(GetI(m_517, 2)) * ToNum(T_476))))), "concat", ref _mc519[66], InvokeC(m_517, "slice", ref _mc519[65], ((V)(3D))));
}, 1, "", true)), ref _ic478[86]);
}
return @out_477;
return default;
}, 2, "", true);
SHARED_28 = Arr(((V)("idle")), ((V)("look")), ((V)("squish")), ((V)("spin")), ((V)("hop")), ((V)("idle_yawn")), ((V)("idle_waveL")), ((V)("idle_waveR")), ((V)("cry")), ((V)("sob")), ((V)("sleep")), ((V)("poke_head")), ((V)("poke_earL")), ((V)("poke_earR")), ((V)("poke_nose")), ((V)("poke_cheekL")), ((V)("poke_cheekR")), ((V)("poke_eyeL")), ((V)("poke_eyeR")), ((V)("poke_belly")), ((V)("poke_sideL")), ((V)("poke_sideR")), ((V)("poke_footL")), ((V)("poke_footR")), ((V)("poke_tail")));
MOVES_29 = NewObj(0).V;
SetC(MOVES_29, "mittens", Lit(ref _sh[55], _ln[55], Arr(Call(Fn((V _arrowThis526, int _argc520, V _a522, V _a523, V _a524, V _a525, V[] _rest521) => {
MC[] _mc531 = _mc;
V t_527 = default;
V R1_528 = default;
V R2_529 = default;
V R3_530 = default;
t_527 = Call(TL_12, V.Undef);
R1_528 = Call(hand_14, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-15D))));
R2_529 = Call(hand_14, V.Undef, ((V)(1D)), ((V)(7D)), ((V)((-27D))));
R3_530 = Call(hand_14, V.Undef, ((V)(1D)), ((V)((-1D))), ((V)((-33D))));
InvokeC(InvokeC(t_527, "to", ref _mc531[68], ((V)(320D)), Call(o_16, V.Undef, R1_528, Lit(ref _sh[44], _ln[44], ((V)(20D)), ((V)((-0.12))), ((V)(4D)), ((V)(0.4)))), ((V)("io"))), "e", ref _mc531[69], ((V)("blink")));
Invoke(t_527, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[45], _ln[45], ((V)(0.9)), ((V)(0.15)), ((V)((-0.16))), ((V)(0.015))), Lit(ref _sh[46], _ln[46], ((V)(0.1)), ((V)(0D)), ((V)((-0.1))), ((V)(0D))), ((V)("io")));
InvokeC(t_527, "to", ref _mc531[70], ((V)(160D)), Lit(ref _sh[47], _ln[47], ((V)(0D)), ((V)(0.9))), ((V)("io")));
{
double i_532 = 0;
i_532 = 0D;
while (true) {
if (!((i_532 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_527, "to", ref _mc531[71], ((V)(260D)), Call(o_16, V.Undef, R2_529, Lit(ref _sh[50], _ln[50], ((V)(9D)), ((V)((-0.18))), ((V)(10D)))), ((V)("io"))), "to", ref _mc531[72], ((V)(260D)), Call(o_16, V.Undef, R3_530, Lit(ref _sh[49], _ln[49], ((V)(12D)), ((V)(18D)), ((V)(0.02)))), ((V)("o"))), "to", ref _mc531[73], ((V)(240D)), Call(o_16, V.Undef, R1_528, Lit(ref _sh[48], _ln[48], ((V)(5D)), ((V)(2D)), ((V)(0D)))), ((V)("io")));
i_532++;
}
}
InvokeC(t_527, "to", ref _mc531[74], ((V)(240D)), Call(o_16, V.Undef, NOHANDS_17, Lit(ref _sh[51], _ln[51], ((V)(0D)), ((V)((-0.05))), ((V)(0D)), ((V)(0.9)))), ((V)("io")));
Call(shake_22, V.Undef, t_527, Lit(ref _sh[52], _ln[52], ((V)(85D)), Arr(((V)(0.6)), ((V)(1D)), ((V)(0.85)), ((V)(0.55)), ((V)(0.25))), ((V)(0.36)), ((V)(4D)), ((V)(13D)), ((V)(0.08))));
InvokeC(InvokeC(InvokeC(InvokeC(t_527, "to", ref _mc531[75], ((V)(160D)), Lit(ref _sh[54], _ln[54], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc531[76], ((V)(200D)), Lit(ref _sh[53], _ln[53], ((V)(1D)), ((V)(0.8))), ((V)("io"))), "wait", ref _mc531[77], ((V)(450D))), "rest", ref _mc531[78], ((V)(420D)));
return InvokeC(t_527, "done", ref _mc531[79]);
return default;
}, 0, "", true), V.Undef), ((V)("Face wash")), ((V)("Licks a paw three times and wipes it over his ear (head leaning into it), then a quick cat head shake that dies away.")))), ref _ic213[87]);
SetC(MOVES_29, "biscuit", Lit(ref _sh[132], _ln[132], Arr(Call(Fn((V _arrowThis540, int _argc534, V _a536, V _a537, V _a538, V _a539, V[] _rest535) => {
MC[] _mc558 = _mc;
IC[] _ic564 = _ic;
V t_541 = default;
double B_542 = 0;
V snap_543 = default;
V a_544 = default;
V b_545 = default;
t_541 = Call(TL_12, V.Undef, Lit(ref _sh[56], _ln[56], ((V)(0.5))));
B_542 = 500D;
snap_543 = Fn((V _arrowThis555, int _argc546, V v_552, V over_553, V len_554, V _a551, V[] _rest547) => {
MC[] _mc556 = _mc;
InvokeC(InvokeC(t_541, "to", ref _mc556[80], ((V)(90D)), over_553, ((V)("o"))), "to", ref _mc556[81], ((V)(80D)), v_552, ((V)("io")));
return InvokeC(t_541, "wait", ref _mc556[82], ((V)((ToNum((len_554 is var _t557 && Truthy(_t557) ? _t557 : ((V)(B_542)))) - 170D))));
return default;
}, 3, "", true);
InvokeC(InvokeC(t_541, "e", ref _mc558[83], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc558[84], ((V)(60D)), Lit(ref _sh[57], _ln[57], ((V)(0.7))), ((V)("o")));
Call(snap_543, V.Undef, Lit(ref _sh[58], _ln[58], ((V)(88D)), ((V)(0.32)), ((V)(0D)), ((V)(14D)), ((V)((-2D)))), Lit(ref _sh[59], _ln[59], ((V)(97D)), ((V)(0.38)), ((V)(0.05)), ((V)(18D)), ((V)((-3D)))), ((V)((B_542 - 60D))));
InvokeC(t_541, "to", ref _mc558[85], ((V)(60D)), Lit(ref _sh[60], _ln[60], ((V)((-0.7)))), ((V)("o")));
Call(snap_543, V.Undef, Lit(ref _sh[61], _ln[61], ((V)(88D)), ((V)((-0.32))), ((V)(0D)), ((V)((-14D))), ((V)(2D))), Lit(ref _sh[62], _ln[62], ((V)(97D)), ((V)((-0.38))), ((V)(0.05)), ((V)((-18D))), ((V)(3D))), ((V)((B_542 - 60D))));
InvokeC(t_541, "to", ref _mc558[86], ((V)(60D)), Lit(ref _sh[63], _ln[63], ((V)(0D))), ((V)("o")));
Call(snap_543, V.Undef, Lit(ref _sh[64], _ln[64], ((V)(0D)), ((V)(9D)), ((V)(14D)), ((V)(0D))), Lit(ref _sh[65], _ln[65], ((V)(0.05)), ((V)(11D)), ((V)(18D)), ((V)(0.04))), ((V)((B_542 - 60D))));
Call(snap_543, V.Undef, Lit(ref _sh[66], _ln[66], ((V)((-9D))), ((V)((-14D))), ((V)(0D))), Lit(ref _sh[67], _ln[67], ((V)((-11D))), ((V)((-18D))), ((V)(0.04))));
Call(snap_543, V.Undef, Lit(ref _sh[68], _ln[68], ((V)(150D)), ((V)(0D)), ((V)(2D)), ((V)(0D)), ((V)(14D)), ((V)(0D))), Lit(ref _sh[69], _ln[69], ((V)(158D)), ((V)((-6D))), ((V)(2.6)), ((V)(1D)), ((V)(18D)), ((V)(0.05))));
Call(snap_543, V.Undef, Lit(ref _sh[70], _ln[70], ((V)(0D)), ((V)(150D)), ((V)((-2D))), ((V)((-14D))), ((V)(0D))), Lit(ref _sh[71], _ln[71], ((V)((-6D))), ((V)(158D)), ((V)((-2.6))), ((V)((-18D))), ((V)(0.05))));
Call(snap_543, V.Undef, Lit(ref _sh[72], _ln[72], ((V)(62D)), ((V)(62D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[73], _ln[73], ((V)(68D)), ((V)(68D)), ((V)(0.4)), ((V)(4D)), ((V)(0.06))));
Call(snap_543, V.Undef, Lit(ref _sh[74], _ln[74], ((V)(122D)), ((V)(28D)), ((V)(0D))), Lit(ref _sh[75], _ln[75], ((V)(128D)), ((V)(22D)), ((V)(0.05))));
InvokeC(t_541, "e", ref _mc558[87], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_559 = 0;
i_559 = 0D;
while (true) {
if (!((i_559 < 4D))) break;
double d_561 = 0;
V k_562 = default;
V j_563 = default;
d_561 = (NumTruthy((i_559 % 2D)) ? 1D : (-1D));
k_562 = Call(S_13, V.Undef, ((V)(d_561)));
j_563 = Call(S_13, V.Undef, ((V)((-d_561))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_541, "to", ref _mc558[88], ((V)(90D)), NewObj(9).PutK(GetC(k_562, "foot", ref _ic564[90]), ((V)(4.5))).PutK(GetC(j_563, "foot", ref _ic564[91]), ((V)(0D))).PutK(GetC(k_562, "arm", ref _ic564[92]), ((V)((-14D)))).PutK(GetC(j_563, "arm", ref _ic564[93]), ((V)(46D))).Put("turn", ((V)((d_561 * 0.12)))).Put("sq", ((V)((-0.03)))).Put("lift", ((V)(1D))).Put("x", ((V)((d_561 * 0.8)))).Put("wag", ((V)((d_561 * 12D)))).V, ((V)("o"))), "to", ref _mc558[89], ((V)(80D)), NewObj(2).PutK(GetC(k_562, "foot", ref _ic564[89]), ((V)(3.6))).Put("sq", ((V)((-0.01)))).V, ((V)("io"))), "wait", ref _mc558[90], ((V)(80D))), "to", ref _mc558[91], ((V)(90D)), NewObj(3).PutK(GetC(k_562, "foot", ref _ic564[88]), ((V)(0D))).Put("sq", ((V)(0.07))).Put("lift", ((V)(0D))).V, ((V)("i"))), "to", ref _mc558[92], ((V)(80D)), Lit(ref _sh[76], _ln[76], ((V)(0.02))), ((V)("io"))), "wait", ref _mc558[93], ((V)(80D)));
i_559++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(t_541, "to", ref _mc558[94], ((V)(120D)), Lit(ref _sh[80], _ln[80], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(30D)), ((V)(0D))), ((V)("io"))), "to", ref _mc558[95], ((V)(700D)), Lit(ref _sh[79], _ln[79], ((V)(0.17)), ((V)((-0.38))), ((V)((-8D))), ((V)((-8D))), ((V)(4D)), ((V)(4D)), ((V)(0.8)), ((V)(0D)), ((V)(0.6)), ((V)(6D))), ((V)("i"))), "to", ref _mc558[96], ((V)(90D)), Lit(ref _sh[78], _ln[78], ((V)(0.21))), ((V)("o"))), "to", ref _mc558[97], ((V)(90D)), Lit(ref _sh[77], _ln[77], ((V)(0.19))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_541, "e", ref _mc558[98], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(4D))), "to", ref _mc558[99], ((V)(70D)), Lit(ref _sh[84], _ln[84], ((V)(0D)), ((V)(1D)), ((V)((-0.2)))), ((V)("o"))), "to", ref _mc558[100], ((V)(160D)), Lit(ref _sh[83], _ln[83], ((V)((-0.09))), ((V)(5D)), ((V)(0.12)), ((V)(40D)), ((V)(40D)), ((V)((-8D))), ((V)((-8D))), ((V)(0D))), ((V)("o"))), "to", ref _mc558[101], ((V)(170D)), Lit(ref _sh[82], _ln[82], ((V)(0.1)), ((V)(0D)), ((V)((-0.02)))), ((V)("i"))), "to", ref _mc558[102], ((V)(100D)), Lit(ref _sh[81], _ln[81], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_541, "to", ref _mc558[103], ((V)(200D)), Lit(ref _sh[85], _ln[85], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.9)), ((V)(0.35)), ((V)(10D)), ((V)(10D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "e", ref _mc558[104], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))), "wait", ref _mc558[105], ((V)(300D)));
a_544 = GetC(t_541, "t", ref _ic564[94]);
Invoke(t_541, "osc", ((V)(1500D)), ((V)(3D)), Lit(ref _sh[86], _ln[86], ((V)(6D)), ((V)(1.6)), ((V)(3D)), ((V)((-3D)))), Lit(ref _sh[87], _ln[87], ((V)((-6D))), ((V)((-1.6))), ((V)((-3D))), ((V)(3D))), ((V)("io")));
b_545 = GetC(t_541, "t", ref _ic564[95]);
InvokeC(Invoke(InvokeC(t_541, "at", ref _mc558[106], ((V)((ToNum(a_544) - 300D)))), "osc", ((V)(1800D)), ((V)(6D)), Lit(ref _sh[88], _ln[88], ((V)(32D))), Lit(ref _sh[89], _ln[89], ((V)((-32D)))), ((V)("io"))), "at", ref _mc558[107], b_545);
InvokeC(InvokeC(t_541, "to", ref _mc558[108], ((V)(350D)), Lit(ref _sh[91], _ln[91], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.04))), ((V)("io"))), "to", ref _mc558[109], ((V)(150D)), Lit(ref _sh[90], _ln[90], ((V)(0D))), ((V)("io")));
return InvokeC(t_541, "loop", ref _mc558[110], Lit(ref _sh[92], _ln[92], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Biscuit Bot")), ((V)("Robot head ticks, pop-lock arms and a stiff march while his floppy ears and tail keep swinging; powers down, reboots, and breaks into a happy puppy wiggle."))), Arr(Call(Fn((V _arrowThis571, int _argc565, V _a567, V _a568, V _a569, V _a570, V[] _rest566) => {
MC[] _mc576 = _mc;
IC[] _ic575 = _ic;
V t_572 = default;
V a_573 = default;
V b_574 = default;
t_572 = Call(TL_12, V.Undef, Lit(ref _sh[93], _ln[93], ((V)(1D)), ((V)(1D)), ((V)(0.4)), ((V)(0.75))));
Call(jump_18, V.Undef, t_572, Lit(ref _sh[94], _ln[94], ((V)(9D)), ((V)(150D)), ((V)(220D)), ((V)(0.16)), ((V)(30D))));
a_573 = GetC(t_572, "t", ref _ic575[96]);
InvokeC(Invoke(t_572, "osc", ((V)(900D)), ((V)(2D)), Lit(ref _sh[96], _ln[96], ((V)(7D)), ((V)(2D)), ((V)(3D)), ((V)((-3D)))), Lit(ref _sh[97], _ln[97], ((V)((-7D))), ((V)((-2D))), ((V)((-3D))), ((V)(3D))), ((V)("io"))), "to", ref _mc576[111], ((V)(250D)), Lit(ref _sh[95], _ln[95], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
b_574 = GetC(t_572, "t", ref _ic575[97]);
InvokeC(t_572, "at", ref _mc576[112], ((V)(0D)));
Call(swing_20, V.Undef, t_572, b_574, ((V)(15D)), Lit(ref _sh[98], _ln[98], ((V)(34D))));
InvokeC(InvokeC(t_572, "at", ref _mc576[113], b_574), "e", ref _mc576[114], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
return Object_assign(InvokeC(t_572, "loop", ref _mc576[115]), Lit(ref _sh[99], _ln[99], ((V)((ToNum(b_574) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Tongue out, a bouncy hop, then a whole-body wiggle with his tail going non-stop."))), Arr(Call(Fn((V _arrowThis583, int _argc577, V _a579, V _a580, V _a581, V _a582, V[] _rest578) => {
MC[] _mc586 = _mc;
IC[] _ic587 = _ic;
V t_584 = default;
V a_585 = default;
t_584 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_584, "wait", ref _mc586[116], ((V)(150D))), "to", ref _mc586[117], ((V)(80D)), Lit(ref _sh[100], _ln[100], ((V)(0.1)), ((V)(1D)), ((V)((-14D))), ((V)((-14D))), ((V)(0.5)), ((V)(0.7))), ((V)("o")));
Call(jump_18, V.Undef, t_584, Lit(ref _sh[103], _ln[103], ((V)(7D)), ((V)(60D)), ((V)(200D)), ((V)(0.08)), ((V)(34D)), ((V)((-6D))), Lit(ref _sh[101], _ln[101], ((V)((-3D)))), Lit(ref _sh[102], _ln[102], ((V)((-1D))))));
InvokeC(InvokeC(InvokeC(t_584, "wait", ref _mc586[118], ((V)(250D))), "e", ref _mc586[119], ((V)("blink"))), "to", ref _mc586[120], ((V)(500D)), Lit(ref _sh[104], _ln[104], ((V)(0.3)), ((V)((-6D))), ((V)((-6D))), ((V)(0.15)), ((V)(0.85))), ((V)("io")));
InvokeC(InvokeC(t_584, "to", ref _mc586[121], ((V)(420D)), Lit(ref _sh[105], _ln[105], ((V)(15D)), ((V)(0.05)), ((V)(3D)), ((V)((-5D))), ((V)((-0.1)))), ((V)("io"))), "wait", ref _mc586[122], ((V)(500D)));
InvokeC(InvokeC(t_584, "to", ref _mc586[123], ((V)(480D)), Lit(ref _sh[106], _ln[106], ((V)((-14D))), ((V)((-5D))), ((V)(3D)), ((V)((-0.3)))), ((V)("io"))), "wait", ref _mc586[124], ((V)(420D)));
InvokeC(InvokeC(t_584, "e", ref _mc586[125], ((V)("blink"))), "to", ref _mc586[126], ((V)(380D)), Lit(ref _sh[107], _ln[107], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.35)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.7))), ((V)("io")));
a_585 = GetC(t_584, "t", ref _ic587[98]);
Invoke(t_584, "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[108], _ln[108], ((V)(26D))), Lit(ref _sh[109], _ln[109], ((V)((-26D)))), ((V)("io")));
InvokeC(InvokeC(t_584, "at", ref _mc586[127], a_585), "to", ref _mc586[128], ((V)(1200D)), Lit(ref _sh[110], _ln[110], ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_584, "rest", ref _mc586[129], ((V)(450D))), "done", ref _mc586[130], Lit(ref _sh[111], _ln[111], ((V)(0.5))));
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Ears jump up and he hops back, then does the puppy head tilt one way and the other, decides it is fine and wags."))), Arr(Call(Fn((V _arrowThis594, int _argc588, V _a590, V _a591, V _a592, V _a593, V[] _rest589) => {
MC[] _mc596 = _mc;
V t_595 = default;
t_595 = Call(TL_12, V.Undef);
Call(look_21, V.Undef, t_595, ((V)(0D)), ((V)(0.8)), Lit(ref _sh[112], _ln[112], ((V)(1.2))));
InvokeC(t_595, "wait", ref _mc596[131], ((V)(150D)));
InvokeC(InvokeC(t_595, "to", ref _mc596[132], ((V)(140D)), Lit(ref _sh[113], _ln[113], ((V)(0.1)), ((V)(0.6))), ((V)("io"))), "e", ref _mc596[133], ((V)("emit")), ((V)("dust")), ((V)("footL")), ((V)(2D)));
InvokeC(InvokeC(t_595, "to", ref _mc596[134], ((V)(900D)), Lit(ref _sh[115], _ln[115], ((V)(360D)), ((V)(3D)), ((V)(6D)), ((V)(0.4)), ((V)(0.2)), ((V)(2D)), ((V)(1.5)), ((V)(0.8)), ((V)(0.35)), ((V)((-0.02)))), ((V)("io"))), "to", ref _mc596[135], ((V)(1D)), Lit(ref _sh[114], _ln[114], ((V)(0D))), ((V)("l")));
InvokeC(t_595, "to", ref _mc596[136], ((V)(220D)), Lit(ref _sh[116], _ln[116], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.06)), ((V)(0.8)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(Invoke(t_595, "osc", ((V)(900D)), ((V)(2D)), Lit(ref _sh[118], _ln[118], ((V)(8D)), ((V)(1.2))), Lit(ref _sh[119], _ln[119], ((V)((-8D))), ((V)((-1.2)))), ((V)("io"))), "to", ref _mc596[137], ((V)(260D)), Lit(ref _sh[117], _ln[117], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "e", ref _mc596[138], ((V)("blink2")));
return InvokeC(InvokeC(InvokeC(t_595, "wait", ref _mc596[139], ((V)(300D))), "rest", ref _mc596[140], ((V)(420D))), "done", ref _mc596[141]);
return default;
}, 0, "", true), V.Undef), ((V)("Chases his tail")), ((V)("Spots his tail, spins round after it, gets dizzy (crossed eyes, wobbly head) and pants happily."))), Arr(Call(Fn((V _arrowThis603, int _argc597, V _a599, V _a600, V _a601, V _a602, V[] _rest598) => {
MC[] _mc606 = _mc;
IC[] _ic607 = _ic;
V t_604 = default;
V a_605 = default;
t_604 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_604, "to", ref _mc606[142], ((V)(150D)), Lit(ref _sh[121], _ln[121], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc606[143], ((V)(330D)), Lit(ref _sh[120], _ln[120], ((V)(0.38)), ((V)(0.9)), ((V)(0.8)), ((V)(0.3)), ((V)(18D)), ((V)(18D)), ((V)(5D)), ((V)(5D))), ((V)("io")));
a_605 = GetC(t_604, "t", ref _ic607[99]);
InvokeC(t_604, "wait", ref _mc606[144], ((V)(420D)));
InvokeC(Invoke(InvokeC(t_604, "at", ref _mc606[145], ((V)((ToNum(a_605) - 200D)))), "osc", ((V)(640D)), ((V)(4D)), Lit(ref _sh[122], _ln[122], ((V)(30D))), Lit(ref _sh[123], _ln[123], ((V)((-30D)))), ((V)("io"))), "at", ref _mc606[146], Add(a_605, ((V)(420D))));
InvokeC(InvokeC(InvokeC(InvokeC(t_604, "to", ref _mc606[147], ((V)(130D)), Lit(ref _sh[127], _ln[127], ((V)((-0.18))), ((V)((-6D))), ((V)((-6D))), ((V)((-4D))), ((V)((-4D))), ((V)(0D)), ((V)(1D)), ((V)(0.45))), ((V)("o"))), "to", ref _mc606[148], ((V)(150D)), Lit(ref _sh[126], _ln[126], ((V)(0.08))), ((V)("io"))), "to", ref _mc606[149], ((V)(160D)), Lit(ref _sh[125], _ln[125], ((V)((-0.03))), ((V)(0.3))), ((V)("io"))), "to", ref _mc606[150], ((V)(180D)), Lit(ref _sh[124], _ln[124], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Object_assign(InvokeC(t_604, "loop", ref _mc606[151]), Lit(ref _sh[128], _ln[128], ((V)((ToNum(GetC(t_604, "t", ref _ic607[100])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed flat with his tongue out and tail wagging, springs back with a big ear flop."))), Lit(ref _sh[129], _ln[129], ((V)(0.75)), ((V)(0.25))), Lit(ref _sh[131], _ln[131], ((V)(1100D)), Lit(ref _sh[130], _ln[130], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(3.5)), ((V)("o"))), Arr(((V)(280D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-14D))), ((V)("o"))), Arr(((V)(320D)), ((V)(10D)), ((V)("io"))), Arr(((V)(520D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(720D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-14D))), ((V)("o"))), Arr(((V)(320D)), ((V)(10D)), ((V)("io"))), Arr(((V)(520D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(720D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(130D)), ((V)(30D))), Arr(((V)(260D)), ((V)((-30D)))), Arr(((V)(390D)), ((V)(30D))), Arr(((V)(520D)), ((V)((-30D)))), Arr(((V)(650D)), ((V)(20D))), Arr(((V)(800D)), ((V)(0D)))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(700D)), ((V)(0.6))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(1D)), ((V)("o"))), Arr(((V)(800D)), ((V)(1D))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("heart")), ((V)("head")), ((V)(1D)))))), ref _ic213[101]);
SetC(MOVES_29, "truffle", Lit(ref _sh[189], _ln[189], Arr(Call(Fn((V _arrowThis614, int _argc608, V _a610, V _a611, V _a612, V _a613, V[] _rest609) => {
MC[] _mc618 = _mc;
IC[] _ic619 = _ic;
V t_615 = default;
double B_616 = 0;
V a_617 = default;
t_615 = Call(TL_12, V.Undef, Lit(ref _sh[133], _ln[133], ((V)(0.9)), ((V)(1D))));
B_616 = 500D;
InvokeC(t_615, "e", ref _mc618[152], ((V)("emit")), ((V)("note")), ((V)("head")));
a_617 = GetC(t_615, "t", ref _ic619[102]);
Call(swing_20, V.Undef, t_615, ((V)((4D * B_616))), ((V)(7D)), Lit(ref _sh[134], _ln[134], ((V)(5D)), ((V)(1.4)), ((V)(2.5)), ((V)(18D)), ((V)((-2.5)))));
Invoke(InvokeC(t_615, "at", ref _mc618[153], a_617), "osc", ((V)((4D * B_616))), ((V)(4D)), Lit(ref _sh[135], _ln[135], ((V)((-0.14))), ((V)(0.06))), Lit(ref _sh[136], _ln[136], ((V)(0.05)), ((V)((-0.02)))), ((V)("io")));
InvokeC(t_615, "to", ref _mc618[154], ((V)(200D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(9D)), ((V)(1D))), Lit(ref _sh[137], _ln[137], ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
{
double i_620 = 0;
i_620 = 0D;
while (true) {
if (!((i_620 < 3D))) break;
double d_622 = 0;
d_622 = (NumTruthy((i_620 % 2D)) ? 1D : (-1D));
InvokeC(InvokeC(InvokeC(t_615, "to", ref _mc618[155], ((V)(140D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(d_622)), ((V)(9D)), ((V)((-1D)))), Call(hand_14, V.Undef, ((V)((-d_622))), ((V)(9D)), ((V)(2D))), Lit(ref _sh[140], _ln[140], ((V)(0.15)), ((V)(0D)))), ((V)("i"))), "to", ref _mc618[156], ((V)(170D)), Lit(ref _sh[139], _ln[139], ((V)((-0.06))), ((V)(2.5))), ((V)("o"))), "to", ref _mc618[157], ((V)(190D)), Lit(ref _sh[138], _ln[138], ((V)(0.02)), ((V)(0D))), ((V)("i")));
i_620++;
}
}
InvokeC(InvokeC(InvokeC(t_615, "e", ref _mc618[158], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc618[159], ((V)(140D)), Call(o_16, V.Undef, NOHANDS_17, Lit(ref _sh[142], _ln[142], ((V)(0.6)), ((V)(0.8)), ((V)(0.2)), ((V)((-0.04))))), ((V)("o"))), "to", ref _mc618[160], ((V)(200D)), Lit(ref _sh[141], _ln[141], ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
a_617 = GetC(t_615, "t", ref _ic619[103]);
InvokeC(InvokeC(InvokeC(InvokeC(t_615, "to", ref _mc618[161], ((V)(500D)), Lit(ref _sh[145], _ln[145], ((V)(180D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc618[162], ((V)(1000D))), "to", ref _mc618[163], ((V)(500D)), Lit(ref _sh[144], _ln[144], ((V)(360D)), ((V)(0D))), ((V)("io"))), "to", ref _mc618[164], ((V)(1D)), Lit(ref _sh[143], _ln[143], ((V)(0D))), ((V)("l")));
InvokeC(t_615, "at", ref _mc618[165], a_617);
Call(steps_19, V.Undef, t_615, ((V)(500D)), ((V)(2D)), ((V)(2.5)));
Call(swing_20, V.Undef, t_615, ((V)(1000D)), ((V)(4D)), Lit(ref _sh[146], _ln[146], ((V)(6D)), ((V)(1.6)), ((V)(26D)), ((V)(0.4))));
Call(steps_19, V.Undef, t_615, ((V)(500D)), ((V)(2D)), ((V)(2.5)));
InvokeC(t_615, "at", ref _mc618[166], Add(a_617, ((V)(2001D))));
InvokeC(t_615, "e", ref _mc618[167], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_623 = 0;
i_623 = 0D;
while (true) {
if (!((i_623 < 4D))) break;
double d_625 = 0;
V k_626 = default;
d_625 = (NumTruthy((i_623 % 2D)) ? 1D : (-1D));
k_626 = Call(S_13, V.Undef, ((V)(d_625)));
InvokeC(InvokeC(InvokeC(InvokeC(t_615, "to", ref _mc618[168], ((V)(200D)), NewObj(5).Put("bend", ((V)(((-d_625) * 3.5)))).Put("x", ((V)(((-d_625) * 1.2)))).Put("htilt", ((V)((d_625 * 2D)))).PutK(GetC(k_626, "foot", ref _ic619[106]), ((V)(4D))).Put("sq", ((V)((-0.02)))).V, ((V)("o"))), "to", ref _mc618[169], ((V)(120D)), NewObj(3).PutK(GetC(k_626, "foot", ref _ic619[105]), ((V)(0D))).Put("sq", ((V)(0.1))).Put("bend", ((V)(((-d_625) * 1.5)))).V, ((V)("i"))), "e", ref _mc618[170], ((V)("emit")), ((V)("dust")), GetC(k_626, "foot", ref _ic619[104]), ((V)(3D))), "to", ref _mc618[171], ((V)(180D)), Lit(ref _sh[147], _ln[147], ((V)(0D))), ((V)("io")));
i_623++;
}
}
InvokeC(t_615, "to", ref _mc618[172], ((V)(200D)), Lit(ref _sh[148], _ln[148], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_18, V.Undef, t_615, Lit(ref _sh[151], _ln[151], ((V)(9D)), ((V)(220D)), ((V)(280D)), ((V)(0.22)), ((V)(45D)), (true ? V.True : V.False), Lit(ref _sh[149], _ln[149], ((V)(0.55)), ((V)(0.8)), ((V)(1D))), Lit(ref _sh[150], _ln[150], ((V)(0.2))), Arr(Arr(((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(4D))), Arr(((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))))));
InvokeC(Call(land_24, V.Undef, t_615, ((V)(0.1)), ((V)(3D)), ((V)(260D))), "to", ref _mc618[173], ((V)(160D)), Lit(ref _sh[152], _ln[152], ((V)(0D)), ((V)(1D))), ((V)("io")));
return InvokeC(t_615, "loop", ref _mc618[174], Lit(ref _sh[153], _ln[153], ((V)(0.7))));
return default;
}, 0, "", true), V.Undef), ((V)("Piggy Wiggle")), ((V)("Butt wiggle with snout bops, belly bounces with belly pats, an oink, turns round to wiggle his curly tail at you, mud stomps, and a big happy oink hop."))), Arr(Call(Fn((V _arrowThis633, int _argc627, V _a629, V _a630, V _a631, V _a632, V[] _rest628) => {
MC[] _mc637 = _mc;
IC[] _ic636 = _ic;
V t_634 = default;
V L_635 = default;
t_634 = Call(TL_12, V.Undef, Lit(ref _sh[154], _ln[154], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
Call(jump_18, V.Undef, t_634, Lit(ref _sh[155], _ln[155], ((V)(7D)), ((V)(200D)), ((V)(240D)), ((V)(0.2)), ((V)(36D)), (true ? V.True : V.False)));
Call(land_24, V.Undef, t_634, ((V)(0.08)), ((V)(2D)), ((V)(240D)));
Call(jump_18, V.Undef, t_634, Lit(ref _sh[158], _ln[158], ((V)(8D)), ((V)(180D)), ((V)(250D)), ((V)(0.22)), ((V)(44D)), (true ? V.True : V.False), Lit(ref _sh[156], _ln[156], ((V)(0.6))), Lit(ref _sh[157], _ln[157], ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))))));
Call(land_24, V.Undef, t_634, ((V)(0.09)), ((V)(3D)), ((V)(240D)));
L_635 = GetC(t_634, "t", ref _ic636[107]);
InvokeC(t_634, "at", ref _mc637[175], ((V)(0D)));
Call(swing_20, V.Undef, t_634, L_635, ((V)(11D)), Lit(ref _sh[159], _ln[159], ((V)(20D))));
InvokeC(t_634, "at", ref _mc637[176], L_635);
return Object_assign(InvokeC(t_634, "loop", ref _mc637[177]), Lit(ref _sh[160], _ln[160], ((V)((ToNum(L_635) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Two heavy happy hops, his round body jiggling after each landing, curly tail spinning, hearts."))), Arr(Call(Fn((V _arrowThis644, int _argc638, V _a640, V _a641, V _a642, V _a643, V[] _rest639) => {
MC[] _mc647 = _mc;
IC[] _ic648 = _ic;
V t_645 = default;
V a_646 = default;
t_645 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_645, "wait", ref _mc647[178], ((V)(150D))), "to", ref _mc647[179], ((V)(80D)), Lit(ref _sh[161], _ln[161], ((V)(0.12)), ((V)(1D)), ((V)((-12D))), ((V)((-12D))), ((V)(0.4))), ((V)("o")));
Call(jump_18, V.Undef, t_645, Lit(ref _sh[164], _ln[164], ((V)(6D)), ((V)(60D)), ((V)(210D)), ((V)(0.1)), ((V)(30D)), ((V)((-5D))), (true ? V.True : V.False), Lit(ref _sh[162], _ln[162], ((V)((-2.5)))), Lit(ref _sh[163], _ln[163], ((V)((-1D))))));
Call(land_24, V.Undef, t_645, ((V)(0.08)), ((V)(2D)), ((V)(220D)));
Invoke(t_645, "osc", ((V)(360D)), ((V)(2D)), Lit(ref _sh[165], _ln[165], ((V)(0.05)), ((V)(0.1)), ((V)(0.8))), Lit(ref _sh[166], _ln[166], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("o")));
InvokeC(t_645, "to", ref _mc647[180], ((V)(420D)), Lit(ref _sh[167], _ln[167], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.4)), ((V)((-0.18))), ((V)(0.4))), ((V)("io")));
a_646 = GetC(t_645, "t", ref _ic648[108]);
Invoke(t_645, "osc", ((V)(1200D)), ((V)(5D)), Lit(ref _sh[168], _ln[168], ((V)(0.02)), ((V)((-0.22)))), Lit(ref _sh[169], _ln[169], ((V)(0D)), ((V)((-0.16)))), ((V)("io")));
InvokeC(InvokeC(t_645, "at", ref _mc647[181], a_646), "to", ref _mc647[182], ((V)(1200D)), Lit(ref _sh[170], _ln[170], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_645, "to", ref _mc647[183], ((V)(300D)), Lit(ref _sh[171], _ln[171], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc647[184], ((V)(300D)));
return InvokeC(InvokeC(t_645, "rest", ref _mc647[185], ((V)(450D))), "done", ref _mc647[186]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Ears up, a heavy little hop back that wobbles his belly, two snorts, then sniffs his way back nose-first."))), Arr(Call(Fn((V _arrowThis655, int _argc649, V _a651, V _a652, V _a653, V _a654, V[] _rest650) => {
MC[] _mc659 = _mc;
IC[] _ic660 = _ic;
V t_656 = default;
V a_657 = default;
V b_658 = default;
t_656 = Call(TL_12, V.Undef);
InvokeC(t_656, "to", ref _mc659[187], ((V)(380D)), Lit(ref _sh[172], _ln[172], ((V)((-0.34))), ((V)(0.8)), ((V)(0.04))), ((V)("io")));
a_657 = GetC(t_656, "t", ref _ic660[109]);
InvokeC(InvokeC(InvokeC(t_656, "to", ref _mc659[188], ((V)(700D)), Lit(ref _sh[175], _ln[175], ((V)((-0.48))), ((V)((-2.2))), ((V)((-2.5))), ((V)((-0.12)))), ((V)("io"))), "to", ref _mc659[189], ((V)(900D)), Lit(ref _sh[174], _ln[174], ((V)(0.45)), ((V)(2.2)), ((V)(2.5)), ((V)(0.12))), ((V)("io"))), "to", ref _mc659[190], ((V)(500D)), Lit(ref _sh[173], _ln[173], ((V)(0.05)), ((V)(0.4)), ((V)(0D)), ((V)(0D))), ((V)("io")));
b_658 = GetC(t_656, "t", ref _ic660[110]);
InvokeC(Invoke(InvokeC(t_656, "at", ref _mc659[191], a_657), "osc", ((V)((ToNum(b_658) - ToNum(a_657)))), ((V)(10D)), Lit(ref _sh[176], _ln[176], ((V)(0.055)), ((V)((-0.4))), ((V)(0.85))), Lit(ref _sh[177], _ln[177], ((V)(0.015)), ((V)((-0.3))), ((V)(1D))), ((V)("o"))), "at", ref _mc659[192], b_658);
Invoke(InvokeC(InvokeC(t_656, "to", ref _mc659[193], ((V)(200D)), Lit(ref _sh[180], _ln[180], ((V)(0.1)), ((V)(0D)), ((V)((-0.04))), ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "e", ref _mc659[194], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[178], _ln[178], ((V)(22D)), ((V)(0.4))), Lit(ref _sh[179], _ln[179], ((V)((-22D))), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_656, "wait", ref _mc659[195], ((V)(250D))), "rest", ref _mc659[196], ((V)(450D))), "done", ref _mc659[197]);
return default;
}, 0, "", true), V.Undef), ((V)("Sniff sniff")), ((V)("Puts his snout to the ground and follows a scent left and right, then a happy snort."))), Arr(Call(Fn((V _arrowThis667, int _argc661, V _a663, V _a664, V _a665, V _a666, V[] _rest662) => {
MC[] _mc669 = _mc;
IC[] _ic670 = _ic;
V t_668 = default;
t_668 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_668, "to", ref _mc669[198], ((V)(150D)), Lit(ref _sh[182], _ln[182], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc669[199], ((V)(340D)), Lit(ref _sh[181], _ln[181], ((V)(0.42)), ((V)(0.9)), ((V)(0.4)), ((V)(20D)), ((V)(20D)), ((V)(10D)), ((V)(10D))), ((V)("io"))), "wait", ref _mc669[200], ((V)(400D)));
InvokeC(t_668, "to", ref _mc669[201], ((V)(120D)), Lit(ref _sh[183], _ln[183], ((V)((-0.2))), ((V)(0D)), ((V)((-4D))), ((V)((-4D))), ((V)((-6D))), ((V)((-6D))), ((V)(0D)), ((V)(1D)), ((V)(0.5)), ((V)(0.8))), ((V)("o")));
Call(jelly_23, V.Undef, t_668, ((V)(0.14)), ((V)(4D)), ((V)(230D)));
InvokeC(t_668, "to", ref _mc669[202], ((V)(160D)), Lit(ref _sh[184], _ln[184], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io")));
return Object_assign(InvokeC(t_668, "loop", ref _mc669[203]), Lit(ref _sh[185], _ln[185], ((V)((ToNum(GetC(t_668, "t", ref _ic670[111])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed into a round piggy pancake, then his whole body jiggles like jelly with an oink."))), Lit(ref _sh[186], _ln[186], ((V)(0.35))), Lit(ref _sh[188], _ln[188], ((V)(1300D)), Lit(ref _sh[187], _ln[187], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(230D)), ((V)(0.13)), ((V)("io"))), Arr(((V)(350D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(470D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(590D)), ((V)((-0.025))), ((V)("io"))), Arr(((V)(720D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.5)), ((V)("o"))), Arr(((V)(450D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(1D)), ((V)("o"))), Arr(((V)(900D)), ((V)(1D))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(20D))), Arr(((V)(300D)), ((V)((-20D)))), Arr(((V)(450D)), ((V)(16D))), Arr(((V)(600D)), ((V)((-10D)))), Arr(((V)(750D)), ((V)(0D))))), Arr(Arr(((V)("note")), ((V)("head")), ((V)(1D)))))), ref _ic213[112]);
SetC(MOVES_29, "nibbles", Lit(ref _sh[263], _ln[263], Arr(Call(Fn((V _arrowThis677, int _argc671, V _a673, V _a674, V _a675, V _a676, V[] _rest672) => {
MC[] _mc683 = _mc;
IC[] _ic687 = _ic;
V P_678 = default;
V t_679 = default;
double B_680 = 0;
V a_681 = default;
V b_682 = default;
P_678 = Call(both_15, V.Undef, ((V)(6D)), ((V)((-8D))));
t_679 = Call(TL_12, V.Undef, Call(o_16, V.Undef, P_678, Lit(ref _sh[190], _ln[190], ((V)(0.7)))));
B_680 = 500D;
InvokeC(t_679, "e", ref _mc683[204], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_684 = 0;
i_684 = 0D;
while (true) {
if (!((i_684 < 4D))) break;
double d_686 = 0;
d_686 = (NumTruthy((i_684 % 2D)) ? 1D : (-1D));
InvokeC(InvokeC(InvokeC(t_679, "to", ref _mc683[205], ((V)(110D)), NewObj(4).Put("puff", ((V)(1D))).Put("sq", ((V)(0.05))).Put("htilt", ((V)((d_686 * 5D)))).PutK(GetC(Call(S_13, V.Undef, ((V)(d_686))), "foot", ref _ic687[114]), ((V)(2D))).V, ((V)("o"))), "to", ref _mc683[206], ((V)(140D)), NewObj(2).Put("sq", ((V)(0D))).PutK(GetC(Call(S_13, V.Undef, ((V)(d_686))), "foot", ref _ic687[113]), ((V)(0D))).V, ((V)("io"))), "to", ref _mc683[207], ((V)(250D)), Lit(ref _sh[191], _ln[191], ((V)(0.15)), ((V)((d_686 * 2D)))), ((V)("io")));
i_684++;
}
}
InvokeC(t_679, "to", ref _mc683[208], ((V)(150D)), Lit(ref _sh[192], _ln[192], ((V)(0D)), ((V)(0D)), ((V)((-0.2))), ((V)(0.8)), ((V)(0.3))), ((V)("io")));
a_681 = GetC(t_679, "t", ref _ic687[115]);
Call(steps_19, V.Undef, t_679, ((V)(((4D * B_680) - 150D))), ((V)(14D)), ((V)(5.5)));
Invoke(InvokeC(t_679, "at", ref _mc683[209], a_681), "osc", ((V)(((4D * B_680) - 150D))), ((V)(7D)), Lit(ref _sh[193], _ln[193], ((V)(48D)), ((V)((-10D))), ((V)(0.7)), ((V)(2D))), Lit(ref _sh[194], _ln[194], ((V)((-10D))), ((V)(48D)), ((V)((-0.7))), ((V)((-2D)))), ((V)("io")));
Invoke(InvokeC(t_679, "at", ref _mc683[210], a_681), "osc", ((V)(((4D * B_680) - 150D))), ((V)(14D)), Lit(ref _sh[195], _ln[195], ((V)(1.6)), ((V)((-0.03)))), Lit(ref _sh[196], _ln[196], ((V)(0D)), ((V)(0.04))), ((V)("io")));
InvokeC(Invoke(InvokeC(t_679, "at", ref _mc683[211], a_681), "em", ((V)(((4D * B_680) - 300D))), ((V)(220D)), ((V)("dust")), ((V)("footL")), ((V)(1D))), "at", ref _mc683[212], ((V)((ToNum(Add(a_681, ((V)((4D * B_680))))) - 150D))));
InvokeC(InvokeC(t_679, "e", ref _mc683[213], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc683[214], ((V)(150D)), Lit(ref _sh[197], _ln[197], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_688 = 0;
i_688 = 0D;
while (true) {
if (!((i_688 < 3D))) break;
Invoke(InvokeC(InvokeC(InvokeC(t_679, "to", ref _mc683[215], ((V)(150D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(11D)), ((V)((-14D)))), Lit(ref _sh[201], _ln[201], ((V)((-0.06))), ((V)(0.03)))), ((V)("io"))), "e", ref _mc683[216], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(1D))), "to", ref _mc683[217], ((V)(110D)), Call(o_16, V.Undef, P_678, Lit(ref _sh[200], _ln[200], ((V)((0.35 + (i_688 * 0.32)))), ((V)(0D)))), ((V)("o"))), "osc", ((V)(240D)), ((V)(2D)), Lit(ref _sh[198], _ln[198], ((V)(0.12))), Lit(ref _sh[199], _ln[199], ((V)(0D))), ((V)("io")));
i_688++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_679, "to", ref _mc683[218], ((V)(110D)), Lit(ref _sh[205], _ln[205], ((V)(0.08)), ((V)(0.8)), ((V)(1.2))), ((V)("io"))), "to", ref _mc683[219], ((V)(70D)), Lit(ref _sh[204], _ln[204], ((V)(0D)), ((V)((-0.1))), ((V)(0.5)), ((V)(3D))), ((V)("o"))), "e", ref _mc683[220], ((V)("emit")), ((V)("seed")), ((V)("mouth")), ((V)(3D))), "to", ref _mc683[221], ((V)(180D)), Lit(ref _sh[203], _ln[203], ((V)(0D)), ((V)(0.05)), ((V)(0D))), ((V)("i"))), "to", ref _mc683[222], ((V)(160D)), Lit(ref _sh[202], _ln[202], ((V)(0D)), ((V)(0D))), ((V)("io")));
a_681 = GetC(t_679, "t", ref _ic687[116]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_679, "to", ref _mc683[223], ((V)(560D)), Lit(ref _sh[210], _ln[210], ((V)(360D))), ((V)("io"))), "to", ref _mc683[224], ((V)(1D)), Lit(ref _sh[209], _ln[209], ((V)(0D))), ((V)("l"))), "at", ref _mc683[225], a_681), "to", ref _mc683[226], ((V)(260D)), Lit(ref _sh[208], _ln[208], ((V)(4D)), ((V)((-0.06)))), ((V)("o"))), "to", ref _mc683[227], ((V)(300D)), Lit(ref _sh[207], _ln[207], ((V)(0D)), ((V)(0.08))), ((V)("i"))), "to", ref _mc683[228], ((V)(150D)), Lit(ref _sh[206], _ln[206], ((V)(0D))), ((V)("io")));
InvokeC(t_679, "at", ref _mc683[229], Add(a_681, ((V)(710D))));
Call(jump_18, V.Undef, t_679, Lit(ref _sh[211], _ln[211], ((V)(6D)), ((V)(110D)), ((V)(160D)), ((V)(0.12)), ((V)(20D)), (true ? V.True : V.False)));
Call(jump_18, V.Undef, t_679, Lit(ref _sh[212], _ln[212], ((V)(6D)), ((V)(100D)), ((V)(160D)), ((V)(0.12)), ((V)(20D))));
InvokeC(InvokeC(t_679, "e", ref _mc683[230], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc683[231], ((V)(200D)), Call(o_16, V.Undef, NOHANDS_17, Lit(ref _sh[213], _ln[213], ((V)(140D)), ((V)(140D)), ((V)(1D)), ((V)(1D)))), ((V)("o")));
a_681 = GetC(t_679, "t", ref _ic687[117]);
Invoke(t_679, "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[214], _ln[214], ((V)(120D)), ((V)(155D)), ((V)(0.15)), ((V)(3D))), Lit(ref _sh[215], _ln[215], ((V)(155D)), ((V)(120D)), ((V)((-0.15))), ((V)((-3D)))), ((V)("io")));
b_682 = GetC(t_679, "t", ref _ic687[118]);
InvokeC(Invoke(InvokeC(t_679, "at", ref _mc683[232], a_681), "osc", ((V)(1200D)), ((V)(8D)), Lit(ref _sh[216], _ln[216], ((V)(0.02)), ((V)(0.04))), Lit(ref _sh[217], _ln[217], ((V)(0D)), ((V)(0D))), ((V)("o"))), "at", ref _mc683[233], b_682);
InvokeC(t_679, "to", ref _mc683[234], ((V)(Max(150D, ((20D * B_680) - ToNum(b_682))))), Call(o_16, V.Undef, P_678, Lit(ref _sh[218], _ln[218], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.7)))), ((V)("io")));
return InvokeC(t_679, "loop", ref _mc683[235], Lit(ref _sh[219], _ln[219], ((V)(0.5))));
return default;
}, 0, "", true), V.Undef), ((V)("Cheek Wiggle")), ((V)("Cheek puffs on the beat, a hamster-wheel run, stuffs three seeds into his cheeks and pops them out, a quick spin, two tiny hops, paws-up wiggle."))), Arr(Call(Fn((V _arrowThis696, int _argc690, V _a692, V _a693, V _a694, V _a695, V[] _rest691) => {
MC[] _mc698 = _mc;
IC[] _ic699 = _ic;
V t_697 = default;
t_697 = Call(TL_12, V.Undef, Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-8D)))), Lit(ref _sh[220], _ln[220], ((V)(1D)), ((V)(1D)))));
Call(jump_18, V.Undef, t_697, Lit(ref _sh[223], _ln[223], ((V)(6D)), ((V)(110D)), ((V)(160D)), ((V)(0.12)), ((V)(18D)), (true ? V.True : V.False), Lit(ref _sh[221], _ln[221], ((V)(0.8))), Lit(ref _sh[222], _ln[222], ((V)(0.2)))));
Call(jump_18, V.Undef, t_697, Lit(ref _sh[226], _ln[226], ((V)(7D)), ((V)(100D)), ((V)(170D)), ((V)(0.12)), ((V)(18D)), Lit(ref _sh[224], _ln[224], ((V)(0.9))), Lit(ref _sh[225], _ln[225], ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))))));
Invoke(t_697, "osc", ((V)(500D)), ((V)(4D)), Lit(ref _sh[227], _ln[227], ((V)(0.05)), ((V)(0.02))), Lit(ref _sh[228], _ln[228], ((V)(0D)), ((V)(0D))), ((V)("o")));
return Object_assign(InvokeC(t_697, "loop", ref _mc698[236]), Lit(ref _sh[229], _ln[229], ((V)((ToNum(GetC(t_697, "t", ref _ic699[119])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Two quick tiny hops with his cheeks puffing, paws clasped, a nose twitch."))), Arr(Call(Fn((V _arrowThis706, int _argc700, V _a702, V _a703, V _a704, V _a705, V[] _rest701) => {
MC[] _mc708 = _mc;
V t_707 = default;
t_707 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_707, "wait", ref _mc708[237], ((V)(120D))), "to", ref _mc708[238], ((V)(70D)), Lit(ref _sh[232], _ln[232], ((V)(0.1)), ((V)(1D)), ((V)((-10D))), ((V)((-10D))), ((V)(0.3))), ((V)("o"))), "to", ref _mc708[239], ((V)(160D)), Lit(ref _sh[231], _ln[231], ((V)(4D)), ((V)((-0.08)))), ((V)("o"))), "to", ref _mc708[240], ((V)(170D)), Lit(ref _sh[230], _ln[230], ((V)(0D)), ((V)(0.06))), ((V)("i")));
InvokeC(InvokeC(t_707, "to", ref _mc708[241], ((V)(90D)), Lit(ref _sh[233], _ln[233], ((V)(0D)), ((V)(0D))), ((V)("o"))), "wait", ref _mc708[242], ((V)(900D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_707, "to", ref _mc708[243], ((V)(90D)), Lit(ref _sh[236], _ln[236], ((V)((-0.8)))), ((V)("o"))), "wait", ref _mc708[244], ((V)(320D))), "to", ref _mc708[245], ((V)(90D)), Lit(ref _sh[235], _ln[235], ((V)(0.8))), ((V)("o"))), "wait", ref _mc708[246], ((V)(320D))), "to", ref _mc708[247], ((V)(90D)), Lit(ref _sh[234], _ln[234], ((V)(0D))), ((V)("o"))), "wait", ref _mc708[248], ((V)(150D)));
InvokeC(InvokeC(t_707, "e", ref _mc708[249], ((V)("blink"))), "to", ref _mc708[250], ((V)(150D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(11D)), ((V)((-14D)))), Lit(ref _sh[237], _ln[237], ((V)(0D)), ((V)(0D)))), ((V)("io")));
InvokeC(Invoke(t_707, "osc", ((V)(600D)), ((V)(4D)), Lit(ref _sh[239], _ln[239], ((V)(0.7)), ((V)(0.02))), Lit(ref _sh[240], _ln[240], ((V)(0.5)), ((V)(0D))), ((V)("o"))), "to", ref _mc708[251], ((V)(220D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-8D)))), Lit(ref _sh[238], _ln[238], ((V)(0.2)))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_707, "wait", ref _mc708[252], ((V)(300D))), "rest", ref _mc708[253], ((V)(500D))), "done", ref _mc708[254], Lit(ref _sh[241], _ln[241], (true ? V.True : V.False)));
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("A tiny jump, then the hamster freeze - completely still, only his eyes dart left and right - and some nervous cheek stuffing."))), Arr(Call(Fn((V _arrowThis715, int _argc709, V _a711, V _a712, V _a713, V _a714, V[] _rest710) => {
MC[] _mc717 = _mc;
V t_716 = default;
t_716 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_716, "to", ref _mc717[255], ((V)(360D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(9D)), ((V)(6D))), Lit(ref _sh[242], _ln[242], ((V)((-0.24))), ((V)(0.6)), ((V)(0.04)), ((V)(0.5)))), ((V)("io"))), "e", ref _mc717[256], ((V)("emit")), ((V)("crumb")), ((V)("pawL")), ((V)(1D)));
InvokeC(Invoke(InvokeC(t_716, "to", ref _mc717[257], ((V)(320D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(11D)), ((V)((-14D)))), Lit(ref _sh[246], _ln[246], ((V)((-0.04))), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "osc", ((V)(420D)), ((V)(3D)), Lit(ref _sh[244], _ln[244], ((V)(0.14))), Lit(ref _sh[245], _ln[245], ((V)(0D))), ((V)("io"))), "to", ref _mc717[258], ((V)(160D)), Lit(ref _sh[243], _ln[243], ((V)(0.75))), ((V)("o")));
Invoke(InvokeC(t_716, "to", ref _mc717[259], ((V)(260D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(2D)), ((V)((-19D)))), Lit(ref _sh[249], _ln[249], ((V)(3D)))), ((V)("io"))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[247], _ln[247], ((V)((-21D))), ((V)((-17D))), ((V)(0.85))), Lit(ref _sh[248], _ln[248], ((V)((-17D))), ((V)((-21D))), ((V)(0.7))), ((V)("io")));
Invoke(InvokeC(t_716, "to", ref _mc717[260], ((V)(220D)), Call(o_16, V.Undef, NOHANDS_17, Lit(ref _sh[252], _ln[252], ((V)(0D)), ((V)(1D)), ((V)(1D)))), ((V)("io"))), "osc", ((V)(400D)), ((V)(4D)), Lit(ref _sh[250], _ln[250], ((V)(0.05)), ((V)(0.015))), Lit(ref _sh[251], _ln[251], ((V)(0D)), ((V)(0D))), ((V)("o")));
return InvokeC(InvokeC(InvokeC(t_716, "wait", ref _mc717[261], ((V)(250D))), "rest", ref _mc717[262], ((V)(500D))), "done", ref _mc717[263]);
return default;
}, 0, "", true), V.Undef), ((V)("Cheek stash")), ((V)("Picks a seed off the floor, stuffs it in his cheek, pats his full cheeks, nose twitch."))), Arr(Call(Fn((V _arrowThis724, int _argc718, V _a720, V _a721, V _a722, V _a723, V[] _rest719) => {
MC[] _mc726 = _mc;
IC[] _ic727 = _ic;
V t_725 = default;
t_725 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_725, "to", ref _mc726[264], ((V)(130D)), Lit(ref _sh[254], _ln[254], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc726[265], ((V)(300D)), Lit(ref _sh[253], _ln[253], ((V)(0.36)), ((V)(1.1)), ((V)(0.8)), ((V)(16D)), ((V)(16D))), ((V)("io"))), "wait", ref _mc726[266], ((V)(420D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_725, "to", ref _mc726[267], ((V)(80D)), Lit(ref _sh[258], _ln[258], ((V)((-0.2))), ((V)(0D)), ((V)(0D)), ((V)(0.45)), ((V)((-4D))), ((V)((-4D)))), ((V)("o"))), "e", ref _mc726[268], ((V)("emit")), ((V)("seed")), ((V)("mouth")), ((V)(3D))), "to", ref _mc726[269], ((V)(150D)), Lit(ref _sh[257], _ln[257], ((V)(0.07)), ((V)(0.1))), ((V)("io"))), "to", ref _mc726[270], ((V)(150D)), Lit(ref _sh[256], _ln[256], ((V)((-0.02)))), ((V)("io"))), "to", ref _mc726[271], ((V)(170D)), Lit(ref _sh[255], _ln[255], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Object_assign(InvokeC(t_725, "loop", ref _mc726[272]), Lit(ref _sh[259], _ln[259], ((V)((ToNum(GetC(t_725, "t", ref _ic727[120])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed, his cheeks balloon out - let go and the seeds pop out."))), Lit(ref _sh[260], _ln[260], ((V)(1D)), ((V)(0.6))), Lit(ref _sh[262], _ln[262], ((V)(900D)), Lit(ref _sh[261], _ln[261], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(90D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(220D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(340D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)(3D)), ((V)("o"))), Arr(((V)(240D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(80D)), ((V)(0.45)), ((V)("o"))), Arr(((V)(400D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(90D)), ((V)((-0.3))), ((V)("o"))), Arr(((V)(300D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("seed")), ((V)("mouth")), ((V)(3D)))))), ref _ic213[121]);
SetC(MOVES_29, "quill", Lit(ref _sh[315], _ln[315], Arr(Call(Fn((V _arrowThis734, int _argc728, V _a730, V _a731, V _a732, V _a733, V[] _rest729) => {
MC[] _mc739 = _mc;
IC[] _ic744 = _ic;
V P_735 = default;
V t_736 = default;
double B_737 = 0;
V a_738 = default;
P_735 = Call(both_15, V.Undef, ((V)(6D)), ((V)((-8D))));
t_736 = Call(TL_12, V.Undef, Call(o_16, V.Undef, P_735, Lit(ref _sh[264], _ln[264], ((V)((-0.08))), ((V)(0.45)), ((V)(0.5)), ((V)(0.3)))));
B_737 = 600D;
InvokeC(t_736, "e", ref _mc739[273], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_740 = 0;
i_740 = 0D;
while (true) {
if (!((i_740 < 4D))) break;
double d_742 = 0;
V k_743 = default;
d_742 = (NumTruthy((i_740 % 2D)) ? 1D : (-1D));
k_743 = Call(S_13, V.Undef, ((V)(d_742)));
InvokeC(InvokeC(t_736, "to", ref _mc739[274], ((V)((B_737 * 0.55))), NewObj(5).Put("x", ((V)((d_742 * 3.2)))).Put("bend", ((V)((d_742 * 3D)))).Put("htilt", ((V)(((-d_742) * 2D)))).PutK(GetC(k_743, "foot", ref _ic744[123]), ((V)(2D))).Put("ly", ((V)(((i_740 == 2D) ? 0D : 0.3)))).V, ((V)("io"))), "to", ref _mc739[275], ((V)((B_737 * 0.45))), NewObj(2).PutK(GetC(k_743, "foot", ref _ic744[122]), ((V)(0D))).Put("bend", ((V)((d_742 * 1.2)))).V, ((V)("io")));
i_740++;
}
}
InvokeC(InvokeC(t_736, "to", ref _mc739[276], ((V)(400D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[265], _ln[265], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-0.1))))), ((V)("io"))), "wait", ref _mc739[277], ((V)(300D)));
InvokeC(InvokeC(Invoke(InvokeC(t_736, "to", ref _mc739[278], ((V)(260D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-1D))), ((V)((-19D)))), Lit(ref _sh[269], _ln[269], ((V)(0.4)), ((V)(4D)))), ((V)("io"))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[267], _ln[267], ((V)(0.025)), ((V)(6D))), Lit(ref _sh[268], _ln[268], ((V)(0D)), ((V)(3D))), ((V)("io"))), "to", ref _mc739[279], ((V)(240D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[266], _ln[266], ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "wait", ref _mc739[280], ((V)(160D)));
InvokeC(InvokeC(InvokeC(t_736, "to", ref _mc739[281], ((V)(140D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)((-2D))), ((V)((-18D)))), Lit(ref _sh[272], _ln[272], ((V)(40D)), ((V)(40D)), ((V)(1D)), ((V)(0.45)), ((V)(0.9)), ((V)(0.05)), ((V)((-0.06))), ((V)(2D)))), ((V)("o"))), "to", ref _mc739[282], ((V)(200D)), Lit(ref _sh[271], _ln[271], ((V)(0.04)), ((V)(0D))), ((V)("i"))), "to", ref _mc739[283], ((V)(300D)), Call(o_16, V.Undef, P_735, Lit(ref _sh[270], _ln[270], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-0.08))), ((V)(0.6)), ((V)(0.3)))), ((V)("io")));
InvokeC(t_736, "e", ref _mc739[284], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_745 = 0;
i_745 = 0D;
while (true) {
if (!((i_745 < 4D))) break;
double d_747 = 0;
V k_748 = default;
d_747 = (NumTruthy((i_745 % 2D)) ? 1D : (-1D));
k_748 = Call(S_13, V.Undef, ((V)(d_747)));
InvokeC(InvokeC(t_736, "to", ref _mc739[285], ((V)((B_737 * 0.5))), Call(o_16, V.Undef, NOHANDS_17, NewObj(10).Put("x", ((V)((d_747 * 3.4)))).Put("bend", ((V)((d_747 * 3.5)))).Put("htilt", ((V)(((-d_747) * 2D)))).PutK(GetC(k_748, "foot", ref _ic744[125]), ((V)(2.2))).Put("armL", ((V)(((d_747 < 0D) ? 34D : 6D)))).Put("armR", ((V)(((d_747 > 0D) ? 34D : 6D)))).Put("ly", ((V)(0D))).Put("pitch", ((V)((-0.14)))).Put("sq", ((V)(0.03))).Put("smile", ((V)(0.9))).V), ((V)("io"))), "to", ref _mc739[286], ((V)((B_737 * 0.5))), NewObj(3).PutK(GetC(k_748, "foot", ref _ic744[124]), ((V)(0D))).Put("pitch", ((V)((-0.02)))).Put("sq", ((V)(0D))).V, ((V)("io")));
i_745++;
}
}
InvokeC(t_736, "to", ref _mc739[287], ((V)(380D)), Lit(ref _sh[273], _ln[273], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-10D))), ((V)((-10D))), ((V)(0.16)), ((V)((-0.6))), ((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
a_738 = GetC(t_736, "t", ref _ic744[126]);
InvokeC(InvokeC(t_736, "to", ref _mc739[288], ((V)(1150D)), Lit(ref _sh[275], _ln[275], ((V)(360D))), ((V)("io"))), "to", ref _mc739[289], ((V)(1D)), Lit(ref _sh[274], _ln[274], ((V)(0D))), ((V)("l")));
InvokeC(Invoke(InvokeC(t_736, "at", ref _mc739[290], a_738), "osc", ((V)(1150D)), ((V)(2D)), Lit(ref _sh[276], _ln[276], ((V)(1.5))), Lit(ref _sh[277], _ln[277], ((V)(0D))), ((V)("io"))), "at", ref _mc739[291], Add(a_738, ((V)(1151D))));
InvokeC(InvokeC(InvokeC(InvokeC(t_736, "to", ref _mc739[292], ((V)(160D)), Lit(ref _sh[280], _ln[280], ((V)((-0.12))), ((V)(0.08)), ((V)(0D)), ((V)(60D)), ((V)(60D)), ((V)(5D)), ((V)(0.4)), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "e", ref _mc739[293], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "to", ref _mc739[294], ((V)(220D)), Lit(ref _sh[279], _ln[279], ((V)(0D)), ((V)(0.08)), ((V)(0D))), ((V)("i"))), "to", ref _mc739[295], ((V)(190D)), Lit(ref _sh[278], _ln[278], ((V)(0D)), ((V)(10D)), ((V)(10D)), ((V)(0D))), ((V)("io")));
a_738 = GetC(t_736, "t", ref _ic744[127]);
Invoke(InvokeC(t_736, "to", ref _mc739[296], ((V)(300D)), Lit(ref _sh[283], _ln[283], ((V)(112D)), ((V)((-3D))), ((V)(4D)), ((V)(1D)), ((V)(0D))), ((V)("io"))), "osc", ((V)(1000D)), ((V)(3D)), Lit(ref _sh[281], _ln[281], ((V)(100D))), Lit(ref _sh[282], _ln[282], ((V)(124D))), ((V)("io")));
InvokeC(t_736, "to", ref _mc739[297], ((V)(Max(200D, ((20D * B_737) - ToNum(GetC(t_736, "t", ref _ic744[128])))))), Call(o_16, V.Undef, P_735, Lit(ref _sh[284], _ln[284], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.45)), ((V)(0.5)), ((V)(0.3)), ((V)((-0.08))))), ((V)("io")));
return InvokeC(t_736, "loop", ref _mc739[298], Lit(ref _sh[285], _ln[285], ((V)(0.4)), ((V)(0.8))));
return default;
}, 0, "", true), V.Undef), ((V)("Spike Shuffle")), ((V)("A shy side shuffle with paws clasped, peek-a-boo behind his paws, a braver shuffle, curls into a spiky ball and rolls round, pops open, tiny shy wave."))), Arr(Call(Fn((V _arrowThis755, int _argc749, V _a751, V _a752, V _a753, V _a754, V[] _rest750) => {
MC[] _mc757 = _mc;
IC[] _ic758 = _ic;
V t_756 = default;
t_756 = Call(TL_12, V.Undef, Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-8D)))), Lit(ref _sh[286], _ln[286], ((V)(1D)), ((V)(0.9)), ((V)(0.8)))));
Call(swing_20, V.Undef, t_756, ((V)(1600D)), ((V)(3D)), Lit(ref _sh[287], _ln[287], ((V)(1.8)), ((V)(2.5)), ((V)(2D)), ((V)((-2D)))));
Call(jump_18, V.Undef, t_756, Lit(ref _sh[288], _ln[288], ((V)(5D)), ((V)(200D)), ((V)(220D)), ((V)(0.12)), ((V)(14D))));
InvokeC(InvokeC(t_756, "e", ref _mc757[299], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc757[300], ((V)(200D)));
return Object_assign(InvokeC(t_756, "loop", ref _mc757[301]), Lit(ref _sh[289], _ln[289], ((V)((ToNum(GetC(t_756, "t", ref _ic758[129])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Rocks shyly from side to side with happy closed eyes and pink cheeks, a small hop, a heart."))), Arr(Call(Fn((V _arrowThis765, int _argc759, V _a761, V _a762, V _a763, V _a764, V[] _rest760) => {
MC[] _mc767 = _mc;
V t_766 = default;
t_766 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_766, "wait", ref _mc767[302], ((V)(150D))), "to", ref _mc767[303], ((V)(70D)), Lit(ref _sh[291], _ln[291], ((V)(1D)), ((V)(0.06))), ((V)("o"))), "to", ref _mc767[304], ((V)(240D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(4D)), ((V)(2D))), Lit(ref _sh[290], _ln[290], ((V)(0.17)), ((V)((-0.6))), ((V)(1D)), ((V)((-10D))), ((V)((-10D))))), ((V)("o")));
InvokeC(Invoke(t_766, "osc", ((V)(900D)), ((V)(9D)), Lit(ref _sh[293], _ln[293], ((V)(0.45))), Lit(ref _sh[294], _ln[294], ((V)((-0.45)))), ((V)("l"))), "to", ref _mc767[305], ((V)(60D)), Lit(ref _sh[292], _ln[292], ((V)(0D))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_766, "wait", ref _mc767[306], ((V)(250D))), "to", ref _mc767[307], ((V)(420D)), Lit(ref _sh[297], _ln[297], ((V)(0.55)), ((V)(0.14)), ((V)((-0.46))), ((V)(0.5)), ((V)((-0.2))), ((V)(0.4))), ((V)("io"))), "wait", ref _mc767[308], ((V)(300D))), "to", ref _mc767[309], ((V)(260D)), Lit(ref _sh[296], _ln[296], ((V)((-0.5)))), ((V)("io"))), "wait", ref _mc767[310], ((V)(250D))), "to", ref _mc767[311], ((V)(200D)), Lit(ref _sh[295], _ln[295], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_766, "to", ref _mc767[312], ((V)(700D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-8D)))), Lit(ref _sh[298], _ln[298], ((V)(0D)), ((V)((-0.08))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)(0.9)), ((V)(0.6)))), ((V)("io"))), "wait", ref _mc767[313], ((V)(500D)));
return InvokeC(InvokeC(t_766, "rest", ref _mc767[314], ((V)(600D))), "done", ref _mc767[315]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Curls into a ball at once and trembles, peeks out, then slowly uncurls, blushing."))), Arr(Call(Fn((V _arrowThis774, int _argc768, V _a770, V _a771, V _a772, V _a773, V[] _rest769) => {
MC[] _mc776 = _mc;
V t_775 = default;
t_775 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_775, "to", ref _mc776[316], ((V)(380D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[299], _ln[299], ((V)((-0.12))), ((V)(0.6)))), ((V)("io"))), "wait", ref _mc776[317], ((V)(350D)));
InvokeC(InvokeC(InvokeC(t_775, "to", ref _mc776[318], ((V)(300D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)((-1D))), ((V)((-19D)))), Lit(ref _sh[301], _ln[301], ((V)((-0.25))), ((V)((-0.6))), ((V)((-3D))))), ((V)("io"))), "wait", ref _mc776[319], ((V)(450D))), "to", ref _mc776[320], ((V)(260D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[300], _ln[300], ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_775, "to", ref _mc776[321], ((V)(300D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-1D))), ((V)((-19D)))), Lit(ref _sh[303], _ln[303], ((V)(0.25)), ((V)(0.6)), ((V)(3D)))), ((V)("io"))), "wait", ref _mc776[322], ((V)(450D))), "to", ref _mc776[323], ((V)(260D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[302], _ln[302], ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
InvokeC(InvokeC(t_775, "to", ref _mc776[324], ((V)(320D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-8D)))), Lit(ref _sh[304], _ln[304], ((V)(1D)), ((V)(0.7)), ((V)((-0.06))))), ((V)("io"))), "wait", ref _mc776[325], ((V)(500D)));
return InvokeC(InvokeC(t_775, "rest", ref _mc776[326], ((V)(600D))), "done", ref _mc776[327]);
return default;
}, 0, "", true), V.Undef), ((V)("Peek")), ((V)("Hides his face behind his paws and peeks out one side, then the other, blushing."))), Arr(Call(Fn((V _arrowThis783, int _argc777, V _a779, V _a780, V _a781, V _a782, V[] _rest778) => {
MC[] _mc785 = _mc;
IC[] _ic786 = _ic;
V t_784 = default;
t_784 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_784, "to", ref _mc785[328], ((V)(150D)), Lit(ref _sh[306], _ln[306], ((V)((-0.04)))), ((V)("o"))), "to", ref _mc785[329], ((V)(380D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(4D)), ((V)(2D))), Lit(ref _sh[305], _ln[305], ((V)(0.4)), ((V)((-0.5))), ((V)(1D)), ((V)((-10D))), ((V)((-10D))))), ((V)("io"))), "wait", ref _mc785[330], ((V)(420D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_784, "to", ref _mc785[331], ((V)(160D)), Call(o_16, V.Undef, NOHANDS_17, Lit(ref _sh[310], _ln[310], ((V)((-0.12))), ((V)(0.05)), ((V)(0D)), ((V)(40D)), ((V)(40D)), ((V)(0.8)), ((V)(0.9)))), ((V)("o"))), "to", ref _mc785[332], ((V)(200D)), Lit(ref _sh[309], _ln[309], ((V)(0.05)), ((V)(0D))), ((V)("io"))), "to", ref _mc785[333], ((V)(200D)), Lit(ref _sh[308], _ln[308], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc785[334], ((V)(220D)), Lit(ref _sh[307], _ln[307], ((V)(0D)), ((V)(0D))), ((V)("io")));
return Object_assign(InvokeC(t_784, "loop", ref _mc785[335]), Lit(ref _sh[311], _ln[311], ((V)((ToNum(GetC(t_784, "t", ref _ic786[130])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Curls into a tight ball when squeezed, unrolls with a stretch and a shy smile."))), Lit(ref _sh[312], _ln[312], ((V)((-0.45))), ((V)(0.4)), ((V)(1D))), Lit(ref _sh[314], _ln[314], ((V)(1200D)), Lit(ref _sh[313], _ln[313], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)((-0.12))), ((V)("o"))), Arr(((V)(360D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(560D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)(2.5)), ((V)("o"))), Arr(((V)(360D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.9))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.7))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))))))), ref _ic213[131]);
SetC(MOVES_29, "waffles", Lit(ref _sh[377], _ln[377], Arr(Call(Fn((V _arrowThis793, int _argc787, V _a789, V _a790, V _a791, V _a792, V[] _rest788) => {
MC[] _mc796 = _mc;
IC[] _ic799 = _ic;
V t_794 = default;
double B_795 = 0;
t_794 = Call(TL_12, V.Undef, Lit(ref _sh[316], _ln[316], ((V)(0.8)), ((V)(1D)), ((V)(0.3)), ((V)(0.6))));
B_795 = 500D;
InvokeC(t_794, "e", ref _mc796[336], ((V)("emit")), ((V)("note")), ((V)("head")));
Call(swing_20, V.Undef, t_794, ((V)((4D * B_795))), ((V)(11D)), Lit(ref _sh[317], _ln[317], ((V)(6D)), ((V)(1D)), ((V)(2D)), ((V)((-3D))), ((V)(36D))));
{
double i_797 = 0;
i_797 = 0D;
while (true) {
if (!((i_797 < 4D))) break;
Call(jump_18, V.Undef, t_794, Lit(ref _sh[320], _ln[320], ((V)(8D)), ((V)(110D)), ((V)(150D)), ((V)(130D)), ((V)(0.15)), ((V)(34D)), ((i_797 < 3D) ? V.True : V.False), Lit(ref _sh[318], _ln[318], ((V)((NumTruthy((i_797 % 2D)) ? 30D : (-30D))))), Lit(ref _sh[319], _ln[319], ((V)(0D)))));
i_797++;
}
}
InvokeC(InvokeC(InvokeC(t_794, "e", ref _mc796[337], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc796[338], ((V)(260D)), Lit(ref _sh[322], _ln[322], ((V)(0.36)), ((V)(34D)), ((V)(34D)), ((V)((-0.1))), ((V)(0.35))), ((V)("i"))), "to", ref _mc796[339], ((V)(90D)), Lit(ref _sh[321], _ln[321], ((V)(0.32))), ((V)("io")));
GSet("a", GetC(t_794, "t", ref _ic799[132]));
Call(swing_20, V.Undef, t_794, ((V)(700D)), ((V)(5D)), Lit(ref _sh[323], _ln[323], ((V)(32D))));
InvokeC(InvokeC(InvokeC(InvokeC(t_794, "at", ref _mc796[340], GV("a", ref _ic799[134])), "to", ref _mc796[341], ((V)(350D)), Lit(ref _sh[325], _ln[325], ((V)(5D))), ((V)("io"))), "to", ref _mc796[342], ((V)(350D)), Lit(ref _sh[324], _ln[324], ((V)(0D))), ((V)("io"))), "at", ref _mc796[343], Add(GV("a", ref _ic799[133]), ((V)(700D))));
InvokeC(t_794, "to", ref _mc796[344], ((V)(150D)), Lit(ref _sh[326], _ln[326], ((V)(0.4))), ((V)("io")));
Call(jump_18, V.Undef, t_794, Lit(ref _sh[327], _ln[327], ((V)(7D)), ((V)(120D)), ((V)(180D)), ((V)(0.42)), ((V)(50D))));
InvokeC(InvokeC(t_794, "e", ref _mc796[345], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc796[346], ((V)(160D)), Lit(ref _sh[328], _ln[328], ((V)((-2D))), ((V)((-4D))), ((V)(0.06)), ((V)(10D)), ((V)(10D)), ((V)(1D)), ((V)(0.45))), ((V)("io")));
GSet("a", GetC(t_794, "t", ref _ic799[135]));
InvokeC(InvokeC(t_794, "to", ref _mc796[347], ((V)(1500D)), Lit(ref _sh[330], _ln[330], ((V)(720D))), ((V)("io"))), "to", ref _mc796[348], ((V)(1D)), Lit(ref _sh[329], _ln[329], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(InvokeC(InvokeC(t_794, "at", ref _mc796[349], GV("a", ref _ic799[136])), "to", ref _mc796[350], ((V)(500D)), Lit(ref _sh[333], _ln[333], ((V)((-6D))), ((V)((-7D))), ((V)((-3D)))), ((V)("io"))), "to", ref _mc796[351], ((V)(500D)), Lit(ref _sh[332], _ln[332], ((V)(6D)), ((V)(7D)), ((V)(3D))), ((V)("io"))), "to", ref _mc796[352], ((V)(500D)), Lit(ref _sh[331], _ln[331], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Invoke(InvokeC(t_794, "at", ref _mc796[353], GV("a", ref _ic799[137])), "em", ((V)(1400D)), ((V)(200D)), ((V)("dust")), ((V)("footL")), ((V)(1D)));
InvokeC(t_794, "at", ref _mc796[354], GV("a", ref _ic799[138]));
Call(steps_19, V.Undef, t_794, ((V)(1500D)), ((V)(12D)), ((V)(3D)));
InvokeC(InvokeC(t_794, "at", ref _mc796[355], Add(GV("a", ref _ic799[139]), ((V)(1501D)))), "to", ref _mc796[356], ((V)(300D)), Lit(ref _sh[334], _ln[334], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.6)), ((V)(0.3))), ((V)("io")));
InvokeC(t_794, "to", ref _mc796[357], ((V)(300D)), Lit(ref _sh[335], _ln[335], ((V)((-0.32))), ((V)(0.1)), ((V)((-12D))), ((V)((-12D))), ((V)(0.2))), ((V)("io")));
Call(swing_20, V.Undef, t_794, ((V)(800D)), ((V)(5D)), Lit(ref _sh[336], _ln[336], ((V)(4D)), ((V)(36D))));
InvokeC(InvokeC(InvokeC(t_794, "to", ref _mc796[358], ((V)(110D)), Lit(ref _sh[338], _ln[338], ((V)((-0.1))), ((V)(0.85)), ((V)(0.85)), ((V)((-0.06))), ((V)((-6D))), ((V)((-6D)))), ((V)("o"))), "e", ref _mc796[359], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc796[360], ((V)(160D)), Lit(ref _sh[337], _ln[337], ((V)(0.3)), ((V)(1D)), ((V)(0.03)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_794, "to", ref _mc796[361], ((V)(300D)), Lit(ref _sh[339], _ln[339], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)(0.6))), ((V)("io")));
return InvokeC(t_794, "loop", ref _mc796[362], Lit(ref _sh[340], _ln[340], ((V)(0.7))));
return default;
}, 0, "", true), V.Undef), ((V)("Loaf Hop")), ((V)("Corgi butt wiggle, four loaf hops, a sploot (flops flat) and springs back up, zoomies (two spins), play bow and a happy boof."))), Arr(Call(Fn((V _arrowThis806, int _argc800, V _a802, V _a803, V _a804, V _a805, V[] _rest801) => {
MC[] _mc810 = _mc;
IC[] _ic811 = _ic;
V t_807 = default;
V a_808 = default;
V L_809 = default;
t_807 = Call(TL_12, V.Undef, Lit(ref _sh[341], _ln[341], ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0.7))));
InvokeC(t_807, "to", ref _mc810[363], ((V)(120D)), Lit(ref _sh[342], _ln[342], ((V)(0.1)), ((V)((-2D)))), ((V)("io")));
a_808 = GetC(t_807, "t", ref _ic811[140]);
InvokeC(InvokeC(t_807, "to", ref _mc810[364], ((V)(700D)), Lit(ref _sh[344], _ln[344], ((V)(360D))), ((V)("io"))), "to", ref _mc810[365], ((V)(1D)), Lit(ref _sh[343], _ln[343], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(InvokeC(t_807, "at", ref _mc810[366], a_808), "to", ref _mc810[367], ((V)(350D)), Lit(ref _sh[346], _ln[346], ((V)((-0.04))), ((V)((-3D))), ((V)((-5D))), ((V)((-2D)))), ((V)("io"))), "to", ref _mc810[368], ((V)(350D)), Lit(ref _sh[345], _ln[345], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_807, "at", ref _mc810[369], Add(a_808, ((V)(701D))));
Call(jump_18, V.Undef, t_807, Lit(ref _sh[347], _ln[347], ((V)(8D)), ((V)(130D)), ((V)(170D)), ((V)(0.15)), ((V)(36D)), Arr(Arr(((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))))));
L_809 = GetC(t_807, "t", ref _ic811[141]);
InvokeC(t_807, "at", ref _mc810[370], ((V)(0D)));
Call(swing_20, V.Undef, t_807, L_809, ((V)(23D)), Lit(ref _sh[348], _ln[348], ((V)(36D))));
InvokeC(t_807, "at", ref _mc810[371], L_809);
return Object_assign(InvokeC(t_807, "loop", ref _mc810[372]), Lit(ref _sh[349], _ln[349], ((V)((ToNum(L_809) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("A happy zoomie spin and a hop, stub tail going frantic, tongue out."))), Arr(Call(Fn((V _arrowThis818, int _argc812, V _a814, V _a815, V _a816, V _a817, V[] _rest813) => {
MC[] _mc821 = _mc;
IC[] _ic822 = _ic;
V t_819 = default;
V a_820 = default;
t_819 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_819, "wait", ref _mc821[373], ((V)(150D))), "to", ref _mc821[374], ((V)(80D)), Lit(ref _sh[350], _ln[350], ((V)(0.08)), ((V)(1D)), ((V)((-10D))), ((V)((-10D)))), ((V)("o")));
InvokeC(InvokeC(InvokeC(t_819, "to", ref _mc821[375], ((V)(260D)), Lit(ref _sh[352], _ln[352], ((V)((-6D))), ((V)((-4D))), ((V)((-3D))), ((V)(0.06))), ((V)("o"))), "e", ref _mc821[376], ((V)("emit")), ((V)("dust")), ((V)("footR")), ((V)(3D))), "to", ref _mc821[377], ((V)(220D)), Lit(ref _sh[351], _ln[351], ((V)((-1D))), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_819, "to", ref _mc821[378], ((V)(110D)), Lit(ref _sh[354], _ln[354], ((V)(0.85)), ((V)(0.85)), ((V)((-0.08))), ((V)(0.1))), ((V)("o"))), "e", ref _mc821[379], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc821[380], ((V)(200D)), Lit(ref _sh[353], _ln[353], ((V)(0.15)), ((V)(1D)), ((V)(0.03)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_819, "wait", ref _mc821[381], ((V)(200D))), "to", ref _mc821[382], ((V)(420D)), Lit(ref _sh[355], _ln[355], ((V)(13D)), ((V)(4D)), ((V)((-6D))), ((V)(0D)), ((V)(0.3))), ((V)("io"))), "wait", ref _mc821[383], ((V)(600D)));
InvokeC(InvokeC(t_819, "e", ref _mc821[384], ((V)("blink"))), "to", ref _mc821[385], ((V)(400D)), Lit(ref _sh[356], _ln[356], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.3))), ((V)("io")));
a_820 = GetC(t_819, "t", ref _ic822[142]);
Invoke(t_819, "osc", ((V)(1000D)), ((V)(6D)), Lit(ref _sh[357], _ln[357], ((V)(34D))), Lit(ref _sh[358], _ln[358], ((V)((-34D)))), ((V)("io")));
InvokeC(InvokeC(t_819, "at", ref _mc821[386], a_820), "to", ref _mc821[387], ((V)(1000D)), Lit(ref _sh[359], _ln[359], ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_819, "rest", ref _mc821[388], ((V)(450D))), "done", ref _mc821[389]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Ears shoot up, skids backwards, one big boof, a head tilt - then his stub tail starts going."))), Arr(Call(Fn((V _arrowThis829, int _argc823, V _a825, V _a826, V _a827, V _a828, V[] _rest824) => {
MC[] _mc831 = _mc;
V t_830 = default;
t_830 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_830, "to", ref _mc831[390], ((V)(300D)), Lit(ref _sh[361], _ln[361], ((V)((-0.3))), ((V)(0.1)), ((V)((-12D))), ((V)((-12D))), ((V)(0.6))), ((V)("io"))), "to", ref _mc831[391], ((V)(400D)), Lit(ref _sh[360], _ln[360], ((V)((-0.36))), ((V)(0.13)), ((V)(0.8)), ((V)(0.5)), ((V)(0.9))), ((V)("io")));
InvokeC(t_830, "to", ref _mc831[392], ((V)(300D)), Lit(ref _sh[362], _ln[362], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.85))), ((V)("io")));
InvokeC(t_830, "to", ref _mc831[393], ((V)(220D)), Lit(ref _sh[363], _ln[363], ((V)(0.06)), ((V)((-0.1))), ((V)(1D))), ((V)("io")));
Invoke(t_830, "em", ((V)(900D)), ((V)(130D)), ((V)("dust")), ((V)("body")), ((V)(1D)));
Call(shake_22, V.Undef, t_830, Lit(ref _sh[364], _ln[364], ((V)(110D)), ((V)(0.4)), ((V)(5D)), ((V)(14D)), ((V)(0.3)), ((V)(1.2)), ((V)(36D))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_830, "to", ref _mc831[394], ((V)(220D)), Lit(ref _sh[367], _ln[367], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc831[395], ((V)("blink"))), "to", ref _mc831[396], ((V)(150D)), Lit(ref _sh[366], _ln[366], ((V)((-7D)))), ((V)("o"))), "to", ref _mc831[397], ((V)(200D)), Lit(ref _sh[365], _ln[365], ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(0.6))), ((V)("io"))), "wait", ref _mc831[398], ((V)(500D)));
return InvokeC(InvokeC(t_830, "rest", ref _mc831[399], ((V)(450D))), "done", ref _mc831[400], Lit(ref _sh[368], _ln[368], ((V)(0D)), ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Stretch and shake")), ((V)("A play-bow stretch with a little yawn, then a wet-dog shake: he braces, his head twists left and right with his body following a moment later, it builds up and dies away with his ears flapping, then a happy blink."))), Arr(Call(Fn((V _arrowThis838, int _argc832, V _a834, V _a835, V _a836, V _a837, V[] _rest833) => {
MC[] _mc840 = _mc;
IC[] _ic841 = _ic;
V t_839 = default;
t_839 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_839, "to", ref _mc840[401], ((V)(150D)), Lit(ref _sh[370], _ln[370], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc840[402], ((V)(340D)), Lit(ref _sh[369], _ln[369], ((V)(0.42)), ((V)(0.9)), ((V)(24D)), ((V)(24D)), ((V)(12D)), ((V)(12D))), ((V)("io"))), "wait", ref _mc840[403], ((V)(400D)));
InvokeC(t_839, "to", ref _mc840[404], ((V)(120D)), Lit(ref _sh[371], _ln[371], ((V)((-0.22))), ((V)((-4D))), ((V)((-4D))), ((V)((-8D))), ((V)((-8D))), ((V)(0D)), ((V)(1D)), ((V)(0.4)), ((V)(0.6))), ((V)("o")));
Call(jelly_23, V.Undef, t_839, ((V)(0.12)), ((V)(3D)), ((V)(220D)));
InvokeC(t_839, "to", ref _mc840[405], ((V)(160D)), Lit(ref _sh[372], _ln[372], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Object_assign(InvokeC(t_839, "loop", ref _mc840[406]), Lit(ref _sh[373], _ln[373], ((V)((ToNum(GetC(t_839, "t", ref _ic841[143])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed flat like bread dough, then springs back with a doughy wobble."))), Lit(ref _sh[374], _ln[374], ((V)(0.5)), ((V)(0.2))), Lit(ref _sh[376], _ln[376], ((V)(1100D)), Lit(ref _sh[375], _ln[375], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.22))), ((V)("o"))), Arr(((V)(230D)), ((V)(0.12)), ((V)("io"))), Arr(((V)(350D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(470D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(600D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(3D)), ((V)("o"))), Arr(((V)(270D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)(34D))), Arr(((V)(200D)), ((V)((-34D)))), Arr(((V)(300D)), ((V)(34D))), Arr(((V)(400D)), ((V)((-34D)))), Arr(((V)(500D)), ((V)(30D))), Arr(((V)(600D)), ((V)((-20D)))), Arr(((V)(750D)), ((V)(0D)))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(1D)), ((V)("o"))), Arr(((V)(800D)), ((V)(1D))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))))), ref _ic213[144]);
popcorn_30 = Fn((V _arrowThis852, int _argc842, V t_848, V h_849, V d_850, V len_851, V[] _rest843) => {
MC[] _mc857 = _mc;
IC[] _ic855 = _ic;
V a_853 = default;
V b_854 = default;
a_853 = GetC(t_848, "t", ref _ic855[145]);
len_851 = (len_851 is var _t856 && Truthy(_t856) ? _t856 : ((V)(520D)));
InvokeC(InvokeC(t_848, "to", ref _mc857[407], ((V)((ToNum(len_851) * 0.4))), Lit(ref _sh[379], _ln[379], h_849, ((V)((ToNum(d_850) * 14D))), ((V)((ToNum(d_850) * 0.35)))), ((V)("o"))), "to", ref _mc857[408], ((V)((ToNum(len_851) * 0.4))), Lit(ref _sh[378], _ln[378], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
b_854 = GetC(t_848, "t", ref _ic855[146]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_848, "at", ref _mc857[409], a_853), "to", ref _mc857[410], ((V)(60D)), Lit(ref _sh[384], _ln[384], ((V)((-0.14)))), ((V)("o"))), "to", ref _mc857[411], ((V)(((ToNum(len_851) * 0.8) - 60D))), Lit(ref _sh[383], _ln[383], ((V)((-0.05)))), ((V)("io"))), "to", ref _mc857[412], ((V)(90D)), Lit(ref _sh[382], _ln[382], ((V)(0.14))), ((V)("o"))), "to", ref _mc857[413], ((V)((((ToNum(len_851) * 0.2) - 90D) + 60D))), Lit(ref _sh[381], _ln[381], ((V)((-0.03)))), ((V)("io"))), "to", ref _mc857[414], ((V)(140D)), Lit(ref _sh[380], _ln[380], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_848, "at", ref _mc857[415], b_854), "wait", ref _mc857[416], ((V)(((ToNum(len_851) * 0.2) + 200D))));
return default;
}, 4, "", true);
SetC(MOVES_29, "poppy", Lit(ref _sh[433], _ln[433], Arr(Call(Fn((V _arrowThis864, int _argc858, V _a860, V _a861, V _a862, V _a863, V[] _rest859) => {
MC[] _mc868 = _mc;
IC[] _ic869 = _ic;
V t_865 = default;
double B_866 = 0;
V a_867 = default;
t_865 = Call(TL_12, V.Undef, Lit(ref _sh[385], _ln[385], ((V)(0.7))));
B_866 = 500D;
InvokeC(t_865, "e", ref _mc868[417], ((V)("emit")), ((V)("note")), ((V)("head")));
a_867 = GetC(t_865, "t", ref _ic869[147]);
Call(steps_19, V.Undef, t_865, ((V)((3D * B_866))), ((V)(12D)), ((V)(1.8)));
InvokeC(t_865, "at", ref _mc868[418], a_867);
Call(swing_20, V.Undef, t_865, ((V)((3D * B_866))), ((V)(5D)), Lit(ref _sh[386], _ln[386], ((V)(1.5)), ((V)((-0.05)))));
InvokeC(Invoke(InvokeC(t_865, "at", ref _mc868[419], a_867), "osc", ((V)((3D * B_866))), ((V)(12D)), Lit(ref _sh[387], _ln[387], ((V)(0.02))), Lit(ref _sh[388], _ln[388], ((V)(0D))), ((V)("o"))), "at", ref _mc868[420], Add(a_867, ((V)((3D * B_866)))));
InvokeC(InvokeC(InvokeC(InvokeC(t_865, "to", ref _mc868[421], ((V)(140D)), Lit(ref _sh[391], _ln[391], ((V)(0.22)), ((V)(0.65)), ((V)(0.75)), ((V)((-0.04)))), ((V)("o"))), "e", ref _mc868[422], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc868[423], ((V)(200D)), Lit(ref _sh[390], _ln[390], ((V)(0.18)), ((V)(0.5))), ((V)("io"))), "to", ref _mc868[424], ((V)(160D)), Lit(ref _sh[389], _ln[389], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
InvokeC(t_865, "to", ref _mc868[425], ((V)(80D)), Lit(ref _sh[392], _ln[392], ((V)(0.6))), ((V)("o")));
Call(popcorn_30, V.Undef, t_865, ((V)(11D)), ((V)(1D)));
InvokeC(t_865, "wait", ref _mc868[426], ((V)(80D)));
Call(popcorn_30, V.Undef, t_865, ((V)(9D)), ((V)((-1D))), ((V)(480D)));
InvokeC(t_865, "wait", ref _mc868[427], ((V)(260D)));
Call(popcorn_30, V.Undef, t_865, ((V)(12D)), ((V)(1D)), ((V)(540D)));
InvokeC(t_865, "to", ref _mc868[428], ((V)(100D)), Lit(ref _sh[393], _ln[393], ((V)(0D)), ((V)(1D))), ((V)("io")));
{
double i_870 = 0;
i_870 = 0D;
while (true) {
if (!((i_870 < 4D))) break;
InvokeC(InvokeC(InvokeC(t_865, "to", ref _mc868[429], ((V)(140D)), Lit(ref _sh[395], _ln[395], ((V)(0.18)), ((V)(0.6)), ((V)(0.75)), ((V)((-0.04))), ((V)(1D))), ((V)("o"))), "e", ref _mc868[430], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc868[431], ((V)(360D)), Lit(ref _sh[394], _ln[394], ((V)(((-0.04) * ((i_870 < 3D) ? 1D : 0D)))), ((V)(0D)), ((V)(1D)), ((V)((0.03 * ((i_870 < 3D) ? 1D : 0D)))), ((V)(0D))), ((V)("io")));
i_870++;
}
}
a_867 = GetC(t_865, "t", ref _ic869[148]);
InvokeC(InvokeC(t_865, "to", ref _mc868[432], ((V)(1500D)), Lit(ref _sh[397], _ln[397], ((V)(360D))), ((V)("io"))), "to", ref _mc868[433], ((V)(1D)), Lit(ref _sh[396], _ln[396], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(InvokeC(InvokeC(t_865, "at", ref _mc868[434], a_867), "to", ref _mc868[435], ((V)(300D)), Lit(ref _sh[399], _ln[399], ((V)(2.5)), ((V)(4D)), ((V)((-0.12)))), ((V)("io"))), "wait", ref _mc868[436], ((V)(900D))), "to", ref _mc868[437], ((V)(300D)), Lit(ref _sh[398], _ln[398], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_865, "at", ref _mc868[438], a_867);
Call(steps_19, V.Undef, t_865, ((V)(1500D)), ((V)(10D)), ((V)(2.4)));
InvokeC(t_865, "at", ref _mc868[439], Add(a_867, ((V)(1501D))));
Call(popcorn_30, V.Undef, t_865, ((V)(14D)), ((V)((-1D))), ((V)(600D)));
a_867 = GetC(t_865, "t", ref _ic869[149]);
Call(swing_20, V.Undef, t_865, ((V)(1400D)), ((V)(3D)), Lit(ref _sh[400], _ln[400], ((V)(5D)), ((V)(1.5)), ((V)(2.5)), ((V)((-2D)))));
InvokeC(InvokeC(InvokeC(InvokeC(t_865, "at", ref _mc868[440], Add(a_867, ((V)(600D)))), "to", ref _mc868[441], ((V)(120D)), Lit(ref _sh[402], _ln[402], ((V)(1D))), ((V)("o"))), "to", ref _mc868[442], ((V)(260D)), Lit(ref _sh[401], _ln[401], ((V)(0D))), ((V)("io"))), "at", ref _mc868[443], Add(a_867, ((V)(1400D))));
InvokeC(t_865, "to", ref _mc868[444], ((V)(150D)), Lit(ref _sh[403], _ln[403], ((V)(0D)), ((V)(0.7))), ((V)("io")));
return InvokeC(t_865, "loop", ref _mc868[445], Lit(ref _sh[404], _ln[404], ((V)(0.8))));
return default;
}, 0, "", true), V.Undef), ((V)("Popcorn Bounce")), ((V)("Pitter-patter feet, a wheek, three sudden popcorn jumps with a twist in the air, a wheek song, runs a little circle, a big popcorn and a cheeky wink."))), Arr(Call(Fn((V _arrowThis878, int _argc872, V _a874, V _a875, V _a876, V _a877, V[] _rest873) => {
MC[] _mc880 = _mc;
IC[] _ic881 = _ic;
V t_879 = default;
t_879 = Call(TL_12, V.Undef, Lit(ref _sh[405], _ln[405], ((V)(1D)), ((V)(1D))));
Call(popcorn_30, V.Undef, t_879, ((V)(10D)), ((V)(1D)));
InvokeC(t_879, "wait", ref _mc880[446], ((V)(100D)));
Call(popcorn_30, V.Undef, t_879, ((V)(12D)), ((V)((-1D))), ((V)(560D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_879, "to", ref _mc880[447], ((V)(140D)), Lit(ref _sh[407], _ln[407], ((V)(0.18)), ((V)(0.6)), ((V)(0.75))), ((V)("o"))), "e", ref _mc880[448], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc880[449], ((V)(260D)), Lit(ref _sh[406], _ln[406], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc880[450], ((V)(200D)));
return Object_assign(InvokeC(t_879, "loop", ref _mc880[451]), Lit(ref _sh[408], _ln[408], ((V)((ToNum(GetC(t_879, "t", ref _ic881[150])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Two popcorn jumps with a twist in the air and a happy wheek."))), Arr(Call(Fn((V _arrowThis888, int _argc882, V _a884, V _a885, V _a886, V _a887, V[] _rest883) => {
MC[] _mc891 = _mc;
IC[] _ic892 = _ic;
V t_889 = default;
V a_890 = default;
t_889 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_889, "wait", ref _mc891[452], ((V)(150D))), "to", ref _mc891[453], ((V)(70D)), Lit(ref _sh[409], _ln[409], ((V)(1D)), ((V)(0.06)), ((V)((-10D))), ((V)((-10D)))), ((V)("o"))), "wait", ref _mc891[454], ((V)(500D)));
a_890 = GetC(t_889, "t", ref _ic892[151]);
InvokeC(t_889, "to", ref _mc891[455], ((V)(320D)), Lit(ref _sh[410], _ln[410], ((V)((-7D))), ((V)((-2.5)))), ((V)("o")));
InvokeC(t_889, "at", ref _mc891[456], a_890);
Call(steps_19, V.Undef, t_889, ((V)(320D)), ((V)(4D)), ((V)(2.2)));
InvokeC(InvokeC(InvokeC(InvokeC(t_889, "at", ref _mc891[457], Add(a_890, ((V)(320D)))), "to", ref _mc891[458], ((V)(130D)), Lit(ref _sh[412], _ln[412], ((V)(0D)), ((V)(0.22)), ((V)(0.8)), ((V)(0.7))), ((V)("o"))), "e", ref _mc891[459], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc891[460], ((V)(300D)), Lit(ref _sh[411], _ln[411], ((V)(0D)), ((V)(0.1)), ((V)(1D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_889, "wait", ref _mc891[461], ((V)(300D))), "to", ref _mc891[462], ((V)(300D)), Lit(ref _sh[414], _ln[414], ((V)(0.7)), ((V)(0.1))), ((V)("o"))), "wait", ref _mc891[463], ((V)(300D))), "to", ref _mc891[464], ((V)(300D)), Lit(ref _sh[413], _ln[413], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)(0D))), ((V)("io")));
a_890 = GetC(t_889, "t", ref _ic892[152]);
InvokeC(t_889, "to", ref _mc891[465], ((V)(800D)), Lit(ref _sh[415], _ln[415], ((V)(0D))), ((V)("io")));
InvokeC(t_889, "at", ref _mc891[466], a_890);
Call(steps_19, V.Undef, t_889, ((V)(800D)), ((V)(6D)), ((V)(1.6)));
return InvokeC(InvokeC(InvokeC(t_889, "at", ref _mc891[467], Add(a_890, ((V)(801D)))), "rest", ref _mc891[468], ((V)(450D))), "done", ref _mc891[469]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Freezes, zips backwards on pattering feet, an alarm wheek, then creeps back."))), Arr(Call(Fn((V _arrowThis899, int _argc893, V _a895, V _a896, V _a897, V _a898, V[] _rest894) => {
MC[] _mc902 = _mc;
IC[] _ic903 = _ic;
V t_900 = default;
V a_901 = default;
t_900 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_900, "to", ref _mc902[470], ((V)(300D)), Lit(ref _sh[416], _ln[416], ((V)((-0.2))), ((V)(0.5)), ((V)(0.03))), ((V)("io"))), "e", ref _mc902[471], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(2D)));
a_901 = GetC(t_900, "t", ref _ic903[153]);
Invoke(t_900, "osc", ((V)(1600D)), ((V)(8D)), Lit(ref _sh[417], _ln[417], ((V)(0.3)), ((V)(0.75)), ((V)(0.05)), ((V)((-0.26))), ((V)(3D))), Lit(ref _sh[418], _ln[418], ((V)(0.03)), ((V)(1D)), ((V)(0.02)), ((V)((-0.16))), ((V)((-3D)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_900, "at", ref _mc902[472], Add(a_901, ((V)(400D)))), "e", ref _mc902[473], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(1D))), "at", ref _mc902[474], Add(a_901, ((V)(1000D)))), "e", ref _mc902[475], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(1D))), "at", ref _mc902[476], Add(a_901, ((V)(1600D))));
InvokeC(InvokeC(InvokeC(t_900, "to", ref _mc902[477], ((V)(200D)), Lit(ref _sh[421], _ln[421], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io"))), "to", ref _mc902[478], ((V)(140D)), Lit(ref _sh[420], _ln[420], ((V)((-18D)))), ((V)("o"))), "to", ref _mc902[479], ((V)(240D)), Lit(ref _sh[419], _ln[419], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(Invoke(t_900, "osc", ((V)(420D)), ((V)(4D)), Lit(ref _sh[424], _ln[424], ((V)(0.05)), ((V)(0.015))), Lit(ref _sh[425], _ln[425], ((V)(0D)), ((V)(0D))), ((V)("o"))), "to", ref _mc902[480], ((V)(160D)), Lit(ref _sh[423], _ln[423], ((V)(0.05)), ((V)((-0.15)))), ((V)("io"))), "to", ref _mc902[481], ((V)(200D)), Lit(ref _sh[422], _ln[422], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_900, "wait", ref _mc902[482], ((V)(300D))), "rest", ref _mc902[483], ((V)(450D))), "done", ref _mc902[484]);
return default;
}, 0, "", true), V.Undef), ((V)("Hay munch")), ((V)("Munches some hay, an ear flick, a nose twitch and a gulp."))), Arr(Call(Fn((V _arrowThis910, int _argc904, V _a906, V _a907, V _a908, V _a909, V[] _rest905) => {
MC[] _mc912 = _mc;
IC[] _ic913 = _ic;
V t_911 = default;
t_911 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_911, "to", ref _mc912[485], ((V)(130D)), Lit(ref _sh[427], _ln[427], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc912[486], ((V)(320D)), Lit(ref _sh[426], _ln[426], ((V)(0.38)), ((V)(0.55)), ((V)(0.75)), ((V)(0.6))), ((V)("io"))), "e", ref _mc912[487], ((V)("emit")), ((V)("note")), ((V)("head"))), "wait", ref _mc912[488], ((V)(400D)));
InvokeC(t_911, "to", ref _mc912[489], ((V)(10D)), Lit(ref _sh[428], _ln[428], ((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(popcorn_30, V.Undef, t_911, ((V)(9D)), ((V)(1D)), ((V)(480D)));
InvokeC(t_911, "to", ref _mc912[490], ((V)(100D)), NewObj(0).V);
return Object_assign(InvokeC(t_911, "loop", ref _mc912[491]), Lit(ref _sh[429], _ln[429], ((V)((ToNum(GetC(t_911, "t", ref _ic913[154])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeaks when squeezed, then pops straight up in a popcorn jump."))), Lit(ref _sh[430], _ln[430], ((V)(0.4)), ((V)(0.8))), Lit(ref _sh[432], _ln[432], ((V)(900D)), Lit(ref _sh[431], _ln[431], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(9D)), ((V)("o"))), Arr(((V)(400D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(12D)), ((V)("o"))), Arr(((V)(400D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(400D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)((-0.14))), ((V)("o"))), Arr(((V)(380D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(460D)), ((V)(0.12)), ((V)("o"))), Arr(((V)(600D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(740D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("note")), ((V)("head")), ((V)(1D)))))), ref _ic213[155]);
SetC(MOVES_29, "duchess", Lit(ref _sh[483], _ln[483], Arr(Call(Fn((V _arrowThis920, int _argc914, V _a916, V _a917, V _a918, V _a919, V[] _rest915) => {
MC[] _mc925 = _mc;
IC[] _ic929 = _ic;
V t_921 = default;
double BAR_922 = 0;
double b3_923 = 0;
V a_924 = default;
t_921 = Call(TL_12, V.Undef, Lit(ref _sh[434], _ln[434], ((V)(0.1)), ((V)(0.3)), ((V)(0.6))));
BAR_922 = 2000D;
b3_923 = (BAR_922 / 3D);
InvokeC(t_921, "e", ref _mc925[492], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D)));
{
double j_926 = 0;
j_926 = 0D;
while (true) {
if (!((j_926 < 2D))) break;
double d_928 = 0;
d_928 = (NumTruthy(j_926) ? 1D : (-1D));
InvokeC(InvokeC(t_921, "to", ref _mc925[493], ((V)(b3_923)), Lit(ref _sh[436], _ln[436], ((V)(0.06)), ((V)((d_928 * 2.4))), ((V)((d_928 * 3D))), ((V)((d_928 * 2D))), ((V)(((-d_928) * 1.5))), ((V)(0D)), ((V)((d_928 * 14D))), ((V)((40D + (j_926 * 6D)))), ((V)((-2D)))), ((V)("io"))), "to", ref _mc925[494], ((V)((b3_923 * 2D))), Lit(ref _sh[435], _ln[435], ((V)((-0.03))), ((V)(1.6)), ((V)((d_928 * 1.4))), ((V)((d_928 * 0.6)))), ((V)("io")));
j_926++;
}
}
InvokeC(t_921, "to", ref _mc925[495], ((V)(600D)), Lit(ref _sh[437], _ln[437], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(72D)), ((V)(72D)), ((V)(0D)), ((V)(0.15))), ((V)("io")));
a_924 = GetC(t_921, "t", ref _ic929[156]);
InvokeC(InvokeC(t_921, "to", ref _mc925[496], ((V)(2400D)), Lit(ref _sh[439], _ln[439], ((V)(360D))), ((V)("io"))), "to", ref _mc925[497], ((V)(1D)), Lit(ref _sh[438], _ln[438], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(InvokeC(t_921, "at", ref _mc925[498], a_924), "to", ref _mc925[499], ((V)(1200D)), Lit(ref _sh[441], _ln[441], ((V)(3D)), ((V)((-0.04))), ((V)(0.5))), ((V)("io"))), "to", ref _mc925[500], ((V)(1200D)), Lit(ref _sh[440], _ln[440], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_921, "at", ref _mc925[501], Add(a_924, ((V)(600D)))), "e", ref _mc925[502], ((V)("emit")), ((V)("spark")), ((V)("body")), ((V)(3D))), "at", ref _mc925[503], Add(a_924, ((V)(2401D)))), "to", ref _mc925[504], ((V)(1000D)), Lit(ref _sh[442], _ln[442], ((V)(0D)), ((V)(0D)), ((V)(0.3))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_921, "to", ref _mc925[505], ((V)(500D)), Lit(ref _sh[445], _ln[445], ((V)(100D)), ((V)((-4D))), ((V)((-3D)))), ((V)("io"))), "to", ref _mc925[506], ((V)(500D)), Lit(ref _sh[444], _ln[444], ((V)(126D)), ((V)(3D)), ((V)((-6D)))), ((V)("io"))), "to", ref _mc925[507], ((V)(400D)), Lit(ref _sh[443], _ln[443], ((V)(92D)), ((V)(0D)), ((V)((-2D)))), ((V)("io")));
a_924 = GetC(t_921, "t", ref _ic929[157]);
Call(look_21, V.Undef, t_921, ((V)(0D)), ((V)(0.5)), Lit(ref _sh[446], _ln[446], ((V)(0.7)), ((V)(240D)), ((V)(280D))));
InvokeC(InvokeC(InvokeC(t_921, "at", ref _mc925[508], Add(a_924, ((V)(1130D)))), "to", ref _mc925[509], ((V)(600D)), Lit(ref _sh[448], _ln[448], ((V)(1D))), ((V)("io"))), "to", ref _mc925[510], ((V)(600D)), Lit(ref _sh[447], _ln[447], ((V)(0.3))), ((V)("io")));
InvokeC(InvokeC(t_921, "at", ref _mc925[511], Add(Add(a_924, ((V)(1130D))), ((V)(1200D)))), "to", ref _mc925[512], ((V)(500D)), Lit(ref _sh[449], _ln[449], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_921, "to", ref _mc925[513], ((V)(700D)), Lit(ref _sh[451], _ln[451], ((V)(2.2)), ((V)(0.14)), ((V)((-0.16))), ((V)((-14D))), ((V)((-14D))), ((V)(0.8)), ((V)(0.6))), ((V)("io"))), "wait", ref _mc925[514], ((V)(400D))), "to", ref _mc925[515], ((V)(Max(300D, (12000D - ToNum(GetC(t_921, "t", ref _ic929[158])))))), Lit(ref _sh[450], _ln[450], ((V)(0D)), ((V)(0D)), ((V)(0.1)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3))), ((V)("io")));
return InvokeC(t_921, "loop", ref _mc925[516], Lit(ref _sh[452], _ln[452], ((V)(0.3)), ((V)(0.8))));
return default;
}, 0, "", true), V.Undef), ((V)("Royal Sway")), ((V)("A slow waltz sway with one paw raised daintily, an elegant twirl with sparkles, a paw flourish, a slow cat blink at you over her shoulder, and a curtsy."))), Arr(Call(Fn((V _arrowThis936, int _argc930, V _a932, V _a933, V _a934, V _a935, V[] _rest931) => {
MC[] _mc938 = _mc;
IC[] _ic939 = _ic;
V t_937 = default;
t_937 = Call(TL_12, V.Undef, Lit(ref _sh[453], _ln[453], ((V)(0.12)), ((V)(0.9)), ((V)(0.35))));
InvokeC(InvokeC(t_937, "to", ref _mc938[517], ((V)(500D)), Lit(ref _sh[455], _ln[455], ((V)(1.6)), ((V)(2D)), ((V)(1.5)), ((V)(14D)), ((V)(0.4))), ((V)("io"))), "to", ref _mc938[518], ((V)(500D)), Lit(ref _sh[454], _ln[454], ((V)((-1.6))), ((V)((-2D))), ((V)((-1.5))), ((V)((-14D))), ((V)(0.1))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_937, "to", ref _mc938[519], ((V)(500D)), Lit(ref _sh[457], _ln[457], ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc938[520], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "to", ref _mc938[521], ((V)(600D)), Lit(ref _sh[456], _ln[456], ((V)(0.35))), ((V)("io"))), "wait", ref _mc938[522], ((V)(300D)));
return Object_assign(InvokeC(t_937, "loop", ref _mc938[523]), Lit(ref _sh[458], _ln[458], ((V)((ToNum(GetC(t_937, "t", ref _ic939[159])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Pleased: chin up, a gentle sway with her tail curling, a slow cat blink and a heart."))), Arr(Call(Fn((V _arrowThis946, int _argc940, V _a942, V _a943, V _a944, V _a945, V[] _rest941) => {
MC[] _mc948 = _mc;
V t_947 = default;
t_947 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_947, "wait", ref _mc948[524], ((V)(150D))), "to", ref _mc948[525], ((V)(120D)), Lit(ref _sh[461], _ln[461], ((V)(1D)), ((V)(0.05))), ((V)("o"))), "to", ref _mc948[526], ((V)(380D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-8D)))), Lit(ref _sh[460], _ln[460], ((V)((-4D))), ((V)((-3D))), ((V)(0.24)), ((V)(0.35)), ((V)(0.6)), ((V)(10D)), ((V)(0D)))), ((V)("o"))), "wait", ref _mc948[527], ((V)(700D))), "e", ref _mc948[528], ((V)("blink"))), "to", ref _mc948[529], ((V)(500D)), Lit(ref _sh[459], _ln[459], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_947, "to", ref _mc948[530], ((V)(400D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-2D))))), ((V)("io"))), "to", ref _mc948[531], ((V)(400D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-8D))))), ((V)("io"))), "to", ref _mc948[532], ((V)(300D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-2D))))), ((V)("io")));
InvokeC(InvokeC(t_947, "to", ref _mc948[533], ((V)(500D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[462], _ln[462], ((V)(0D)), ((V)(0.6)), ((V)(0.3)), ((V)(0.4)), ((V)(0.5)), ((V)((-3D))))), ((V)("io"))), "wait", ref _mc948[534], ((V)(700D)));
InvokeC(t_947, "to", ref _mc948[535], ((V)(600D)), Lit(ref _sh[463], _ln[463], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_947, "rest", ref _mc948[536], ((V)(500D))), "done", ref _mc948[537]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Draws back with a paw to her chest, then composes herself, smooths her fur and turns away with a dignified hmph."))), Arr(Call(Fn((V _arrowThis955, int _argc949, V _a951, V _a952, V _a953, V _a954, V[] _rest950) => {
MC[] _mc957 = _mc;
V t_956 = default;
t_956 = Call(TL_12, V.Undef);
InvokeC(t_956, "to", ref _mc957[538], ((V)(450D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-6D)))), Lit(ref _sh[464], _ln[464], ((V)(18D)), ((V)((-0.14))), ((V)(0.7)), ((V)(3D)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_956, "to", ref _mc957[539], ((V)(220D)), Lit(ref _sh[467], _ln[467], ((V)((-10D))), ((V)((-5D)))), ((V)("io"))), "to", ref _mc957[540], ((V)(220D)), Lit(ref _sh[466], _ln[466], ((V)((-6D))), ((V)((-6D)))), ((V)("io"))), "to", ref _mc957[541], ((V)(200D)), Lit(ref _sh[465], _ln[465], ((V)((-9D))), ((V)((-6D)))), ((V)("io"))), "wait", ref _mc957[542], ((V)(200D)));
Invoke(InvokeC(t_956, "to", ref _mc957[543], ((V)(450D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-15D)))), Lit(ref _sh[470], _ln[470], ((V)(20D)), ((V)(0.3)), ((V)((-0.08))))), ((V)("io"))), "osc", ((V)(700D)), ((V)(2D)), Lit(ref _sh[468], _ln[468], ((V)(0.8)), ((V)(0.12))), Lit(ref _sh[469], _ln[469], ((V)(0.1)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_956, "to", ref _mc957[544], ((V)(400D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[471], _ln[471], ((V)(0D)), ((V)(0D)), ((V)(0.18)), ((V)(0.5)), ((V)(0.8)), ((V)(0D)))), ((V)("io"))), "wait", ref _mc957[545], ((V)(600D)));
return InvokeC(InvokeC(t_956, "rest", ref _mc957[546], ((V)(600D))), "done", ref _mc957[547]);
return default;
}, 0, "", true), V.Undef), ((V)("Fixes her bow")), ((V)("Looks down and sets her bow straight with a paw, licks the paw, lifts her chin."))), Arr(Call(Fn((V _arrowThis964, int _argc958, V _a960, V _a961, V _a962, V _a963, V[] _rest959) => {
MC[] _mc966 = _mc;
IC[] _ic967 = _ic;
V t_965 = default;
t_965 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_965, "to", ref _mc966[548], ((V)(150D)), Lit(ref _sh[474], _ln[474], ((V)((-0.04)))), ((V)("o"))), "to", ref _mc966[549], ((V)(380D)), Lit(ref _sh[473], _ln[473], ((V)(0.34)), ((V)(0.8)), ((V)(0.4)), ((V)(14D)), ((V)(14D))), ((V)("io"))), "to", ref _mc966[550], ((V)(300D)), Lit(ref _sh[472], _ln[472], ((V)(0D)), ((V)(0.8)), ((V)(0D)), ((V)(0.6))), ((V)("io")));
InvokeC(InvokeC(t_965, "to", ref _mc966[551], ((V)(140D)), Lit(ref _sh[476], _ln[476], ((V)((-0.12))), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "to", ref _mc966[552], ((V)(180D)), Lit(ref _sh[475], _ln[475], ((V)(0.04))), ((V)("io")));
Call(shake_22, V.Undef, t_965, Lit(ref _sh[477], _ln[477], ((V)(95D)), Arr(((V)(0.5)), ((V)(1D)), ((V)(0.7)), ((V)(0.35))), ((V)(0.12)), ((V)(2D)), ((V)(6D)), ((V)(0.45))));
InvokeC(t_965, "to", ref _mc966[553], ((V)(200D)), Lit(ref _sh[478], _ln[478], ((V)(0D)), ((V)(0D))), ((V)("io")));
return Object_assign(InvokeC(t_965, "loop", ref _mc966[554]), Lit(ref _sh[479], _ln[479], ((V)((ToNum(GetC(t_965, "t", ref _ic967[160])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Not amused at first, then eyes close and she quite likes it; fluffs herself back up."))), Lit(ref _sh[480], _ln[480], ((V)(0.5)), ((V)(0.15))), Lit(ref _sh[482], _ln[482], ((V)(1100D)), Lit(ref _sh[481], _ln[481], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(140D)), ((V)((-0.12))), ((V)("o"))), Arr(((V)(320D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(480D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(0D))), Arr(((V)(580D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(680D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(780D)), ((V)(0.25)), ((V)("io"))), Arr(((V)(880D)), ((V)((-0.1))), ((V)("io"))), Arr(((V)(980D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.18)), ((V)("io"))), Arr(((V)(800D)), ((V)(0.18))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.5)), ((V)("io"))), Arr(((V)(800D)), ((V)(0.5))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("spark")), ((V)("head")), ((V)(2D)))))), ref _ic213[161]);
SetC(MOVES_29, "mamapaws", Lit(ref _sh[535], _ln[535], Arr(Call(Fn((V _arrowThis974, int _argc968, V _a970, V _a971, V _a972, V _a973, V[] _rest969) => {
MC[] _mc980 = _mc;
IC[] _ic981 = _ic;
V P_975 = default;
V t_976 = default;
double B_977 = 0;
V a_978 = default;
V e_979 = default;
P_975 = Call(both_15, V.Undef, ((V)(6D)), ((V)((-6D))));
t_976 = Call(TL_12, V.Undef, Call(o_16, V.Undef, P_975, Lit(ref _sh[484], _ln[484], ((V)(0.85)))));
B_977 = 600D;
InvokeC(t_976, "e", ref _mc980[555], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
a_978 = GetC(t_976, "t", ref _ic981[162]);
Call(swing_20, V.Undef, t_976, ((V)((4D * B_977))), ((V)(3D)), Lit(ref _sh[485], _ln[485], ((V)(2D)), ((V)(3D)), ((V)(2.5)), ((V)((-2D))), ((V)(0.03))));
InvokeC(InvokeC(InvokeC(t_976, "at", ref _mc980[556], a_978), "to", ref _mc980[557], ((V)(400D)), Lit(ref _sh[486], _ln[486], ((V)(0.9))), ((V)("io"))), "at", ref _mc980[558], Add(a_978, ((V)((4D * B_977)))));
a_978 = GetC(t_976, "t", ref _ic981[163]);
{
double i_982 = 0;
i_982 = 0D;
while (true) {
if (!((i_982 < 4D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_976, "to", ref _mc980[559], ((V)(160D)), Lit(ref _sh[490], _ln[490], ((V)(0.13))), ((V)("io"))), "to", ref _mc980[560], ((V)(200D)), Lit(ref _sh[489], _ln[489], ((V)((-0.06)))), ((V)("o"))), "to", ref _mc980[561], ((V)(140D)), Lit(ref _sh[488], _ln[488], ((V)(0.035))), ((V)("io"))), "to", ref _mc980[562], ((V)(100D)), Lit(ref _sh[487], _ln[487], ((V)(0D))), ((V)("io")));
i_982++;
}
}
e_979 = GetC(t_976, "t", ref _ic981[164]);
InvokeC(t_976, "at", ref _mc980[563], a_978);
Call(swing_20, V.Undef, t_976, ((V)((8D * B_977))), ((V)(23D)), Lit(ref _sh[491], _ln[491], ((V)(24D))));
InvokeC(t_976, "at", ref _mc980[564], e_979);
InvokeC(Invoke(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_976, "e", ref _mc980[565], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc980[566], ((V)(500D)), Lit(ref _sh[498], _ln[498], ((V)((-0.35))), ((V)((-0.06))), ((V)((-0.22))), ((V)((-6D))), ((V)(0.7)), ((V)((-0.3))), ((V)(0D))), ((V)("io"))), "osc", ((V)(500D)), ((V)(1D)), Lit(ref _sh[496], _ln[496], ((V)((-9D)))), Lit(ref _sh[497], _ln[497], ((V)((-5D)))), ((V)("io"))), "e", ref _mc980[567], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "to", ref _mc980[568], ((V)(600D)), Lit(ref _sh[495], _ln[495], ((V)(0.35)), ((V)(0.06)), ((V)(6D)), ((V)(0.3))), ((V)("io"))), "osc", ((V)(500D)), ((V)(1D)), Lit(ref _sh[493], _ln[493], ((V)(9D))), Lit(ref _sh[494], _ln[494], ((V)(5D))), ((V)("io"))), "to", ref _mc980[569], ((V)(300D)), Lit(ref _sh[492], _ln[492], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.9))), ((V)("io")));
Call(jump_18, V.Undef, t_976, Lit(ref _sh[499], _ln[499], ((V)(5D)), ((V)(260D)), ((V)(260D)), ((V)(0.12)), ((V)(0D)), (true ? V.True : V.False)));
Call(land_24, V.Undef, t_976, ((V)(0.1)), ((V)(4D)), ((V)(280D)));
a_978 = GetC(t_976, "t", ref _ic981[165]);
Invoke(InvokeC(t_976, "to", ref _mc980[570], ((V)(400D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[502], _ln[502], ((V)(118D)), ((V)((-3D))))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[500], _ln[500], ((V)(104D))), Lit(ref _sh[501], _ln[501], ((V)(130D))), ((V)("io")));
e_979 = GetC(t_976, "t", ref _ic981[166]);
InvokeC(t_976, "at", ref _mc980[571], a_978);
Call(swing_20, V.Undef, t_976, ((V)(1600D)), ((V)(1D)), Lit(ref _sh[503], _ln[503], ((V)(2.5)), ((V)(3D)), ((V)(3D))));
InvokeC(t_976, "at", ref _mc980[572], e_979);
InvokeC(t_976, "to", ref _mc980[573], ((V)(500D)), Call(o_16, V.Undef, P_975, Lit(ref _sh[504], _ln[504], ((V)(0D)), ((V)(0D)))), ((V)("io")));
return InvokeC(t_976, "loop", ref _mc980[574], Lit(ref _sh[505], _ln[505], ((V)(0.4))));
return default;
}, 0, "", true), V.Undef), ((V)("Puppy Pile Jelly")), ((V)("A soft jelly sway rocking her pup, wobbly jelly bounces, shows the pup off with nuzzles and hearts, a careful little hop and a wave - the pup dances along."))), Arr(Call(Fn((V _arrowThis990, int _argc984, V _a986, V _a987, V _a988, V _a989, V[] _rest985) => {
MC[] _mc996 = _mc;
IC[] _ic997 = _ic;
V P_991 = default;
V t_992 = default;
V L_993 = default;
P_991 = Call(both_15, V.Undef, ((V)(6D)), ((V)((-6D))));
t_992 = Call(TL_12, V.Undef, Call(o_16, V.Undef, P_991, Lit(ref _sh[506], _ln[506], ((V)(1D)), ((V)(1D)))));
{
double i_994 = 0;
i_994 = 0D;
while (true) {
if (!((i_994 < 2D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_992, "to", ref _mc996[575], ((V)(200D)), Lit(ref _sh[510], _ln[510], ((V)(0.12))), ((V)("io"))), "to", ref _mc996[576], ((V)(240D)), Lit(ref _sh[509], _ln[509], ((V)((-0.06))), ((V)(2D))), ((V)("o"))), "to", ref _mc996[577], ((V)(200D)), Lit(ref _sh[508], _ln[508], ((V)(0.04)), ((V)(0D))), ((V)("i"))), "to", ref _mc996[578], ((V)(200D)), Lit(ref _sh[507], _ln[507], ((V)(0D))), ((V)("io")));
i_994++;
}
}
InvokeC(InvokeC(InvokeC(t_992, "to", ref _mc996[579], ((V)(400D)), Lit(ref _sh[512], _ln[512], ((V)((-0.2))), ((V)((-5D))), ((V)(0.6))), ((V)("io"))), "e", ref _mc996[580], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))), "to", ref _mc996[581], ((V)(400D)), Lit(ref _sh[511], _ln[511], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
L_993 = GetC(t_992, "t", ref _ic997[167]);
InvokeC(t_992, "at", ref _mc996[582], ((V)(0D)));
Call(swing_20, V.Undef, t_992, L_993, ((V)(11D)), Lit(ref _sh[513], _ln[513], ((V)(26D))));
InvokeC(t_992, "at", ref _mc996[583], L_993);
return Object_assign(InvokeC(t_992, "loop", ref _mc996[584]), Lit(ref _sh[514], _ln[514], ((V)((ToNum(L_993) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Soft happy bounces, hugs her pup close, hearts, tail wagging."))), Arr(Call(Fn((V _arrowThis1004, int _argc998, V _a1000, V _a1001, V _a1002, V _a1003, V[] _rest999) => {
MC[] _mc1007 = _mc;
IC[] _ic1008 = _ic;
V t_1005 = default;
V a_1006 = default;
t_1005 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_1005, "wait", ref _mc1007[585], ((V)(150D))), "to", ref _mc1007[586], ((V)(100D)), Lit(ref _sh[515], _ln[515], ((V)(1D)), ((V)((-10D))), ((V)((-10D))), ((V)(0.05))), ((V)("o")));
InvokeC(t_1005, "to", ref _mc1007[587], ((V)(380D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(8D)), ((V)((-6D)))), Lit(ref _sh[516], _ln[516], ((V)((-0.45))), ((V)((-0.08))), ((V)(0.08)), ((V)((-1.5))), ((V)((-1.5))))), ((V)("io")));
Call(look_21, V.Undef, t_1005, ((V)(0D)), ((V)((-0.5))), Lit(ref _sh[517], _ln[517], ((V)(0.4))));
InvokeC(t_1005, "wait", ref _mc1007[588], ((V)(200D)));
a_1006 = GetC(t_1005, "t", ref _ic1008[168]);
InvokeC(InvokeC(InvokeC(t_1005, "to", ref _mc1007[589], ((V)(500D)), Lit(ref _sh[519], _ln[519], ((V)(0.45)), ((V)(0.9))), ((V)("io"))), "wait", ref _mc1007[590], ((V)(400D))), "to", ref _mc1007[591], ((V)(400D)), Lit(ref _sh[518], _ln[518], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_1005, "at", ref _mc1007[592], Add(a_1006, ((V)(1300D))));
InvokeC(InvokeC(InvokeC(t_1005, "to", ref _mc1007[593], ((V)(700D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-6D)))), Lit(ref _sh[522], _ln[522], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-0.06))), ((V)(0D)), ((V)(0D)), ((V)(0.7)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "to", ref _mc1007[594], ((V)(500D)), Lit(ref _sh[521], _ln[521], ((V)(0.03)), ((V)(0D)), ((V)(0.8))), ((V)("io"))), "to", ref _mc1007[595], ((V)(300D)), Lit(ref _sh[520], _ln[520], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_1005, "rest", ref _mc1007[596], ((V)(500D))), "done", ref _mc1007[597]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Turns to shield her pup, ears up, checks around, then a big relieved sigh."))), Arr(Call(Fn((V _arrowThis1015, int _argc1009, V _a1011, V _a1012, V _a1013, V _a1014, V[] _rest1010) => {
MC[] _mc1017 = _mc;
V t_1016 = default;
t_1016 = Call(TL_12, V.Undef);
InvokeC(t_1016, "to", ref _mc1017[598], ((V)(600D)), Lit(ref _sh[523], _ln[523], ((V)((-0.28))), ((V)(0.8)), ((V)((-4D))), ((V)(0.7))), ((V)("io")));
InvokeC(Invoke(t_1016, "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[524], _ln[524], ((V)((-9D))), ((V)(0.8)), ((V)(1.5)), ((V)(0.6))), Lit(ref _sh[525], _ln[525], ((V)((-3D))), ((V)((-0.8))), ((V)((-1.5))), ((V)(0.2))), ((V)("io"))), "e", ref _mc1017[599], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
InvokeC(InvokeC(t_1016, "to", ref _mc1017[600], ((V)(500D)), Lit(ref _sh[526], _ln[526], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc1017[601], ((V)(400D)));
return InvokeC(InvokeC(t_1016, "rest", ref _mc1017[602], ((V)(500D))), "done", ref _mc1017[603]);
return default;
}, 0, "", true), V.Undef), ((V)("Nuzzle the pup")), ((V)("Looks down at her pup, nuzzles it and rocks it gently, a heart."))), Arr(Call(Fn((V _arrowThis1024, int _argc1018, V _a1020, V _a1021, V _a1022, V _a1023, V[] _rest1019) => {
MC[] _mc1026 = _mc;
IC[] _ic1027 = _ic;
V t_1025 = default;
t_1025 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_1025, "to", ref _mc1026[604], ((V)(160D)), Lit(ref _sh[528], _ln[528], ((V)((-0.04)))), ((V)("o"))), "to", ref _mc1026[605], ((V)(400D)), Lit(ref _sh[527], _ln[527], ((V)(0.36)), ((V)(0.9)), ((V)(5D)), ((V)(5D))), ((V)("io"))), "wait", ref _mc1026[606], ((V)(400D)));
InvokeC(t_1025, "to", ref _mc1026[607], ((V)(150D)), Lit(ref _sh[529], _ln[529], ((V)((-0.14))), ((V)(0D)), ((V)(1D)), ((V)((-6D))), ((V)((-6D)))), ((V)("o")));
Call(jelly_23, V.Undef, t_1025, ((V)(0.12)), ((V)(4D)), ((V)(300D)));
InvokeC(t_1025, "to", ref _mc1026[608], ((V)(200D)), Lit(ref _sh[530], _ln[530], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Object_assign(InvokeC(t_1025, "loop", ref _mc1026[609]), Lit(ref _sh[531], _ln[531], ((V)((ToNum(GetC(t_1025, "t", ref _ic1027[169])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed into a soft cuddle, then a slow jelly wobble."))), Lit(ref _sh[532], _ln[532], ((V)(0.4))), Lit(ref _sh[534], _ln[534], ((V)(1600D)), Lit(ref _sh[533], _ln[533], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)((-0.14))), ((V)("o"))), Arr(((V)(300D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(450D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(600D)), ((V)(0.035)), ((V)("io"))), Arr(((V)(750D)), ((V)((-0.015))), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1200D)), ((V)(1D))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("heart")), ((V)("head")), ((V)(2D)))))), ref _ic213[170]);
croak_31 = Fn((V _arrowThis1037, int _argc1028, V t_1034, V n_1035, V per_1036, V _a1033, V[] _rest1029) => {
MC[] _mc1040 = _mc;
{
double i_1038 = 0;
i_1038 = 0D;
while (true) {
if (!(Lt(((V)(i_1038)), n_1035))) break;
InvokeC(InvokeC(t_1034, "to", ref _mc1040[610], ((V)((ToNum(per_1036) * 0.35))), Lit(ref _sh[537], _ln[537], ((V)(1.1)), ((V)(0.06))), ((V)("o"))), "to", ref _mc1040[611], ((V)((ToNum(per_1036) * 0.65))), Lit(ref _sh[536], _ln[536], ((V)(0D)), ((V)(0D))), ((V)("io")));
i_1038++;
}
}
return t_1034;
return default;
}, 3, "", true);
SetC(MOVES_29, "ribbit", Lit(ref _sh[594], _ln[594], Arr(Call(Fn((V _arrowThis1047, int _argc1041, V _a1043, V _a1044, V _a1045, V _a1046, V[] _rest1042) => {
MC[] _mc1051 = _mc;
IC[] _ic1054 = _ic;
V t_1048 = default;
double B_1049 = 0;
V a_1050 = default;
t_1048 = Call(TL_12, V.Undef, Lit(ref _sh[538], _ln[538], ((V)(0.85))));
B_1049 = 500D;
InvokeC(t_1048, "e", ref _mc1051[612], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_1052 = 0;
i_1052 = 0D;
while (true) {
if (!((i_1052 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_1048, "to", ref _mc1051[613], ((V)(200D)), Lit(ref _sh[541], _ln[541], ((V)(0.26)), ((V)(30D)), ((V)(30D)), ((V)((-0.08)))), ((V)("io"))), "to", ref _mc1051[614], ((V)(150D)), Lit(ref _sh[540], _ln[540], ((V)((-0.13))), ((V)(2.5)), ((V)(8D)), ((V)(8D)), ((V)(0.06))), ((V)("o"))), "to", ref _mc1051[615], ((V)(150D)), Lit(ref _sh[539], _ln[539], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
i_1052++;
}
}
InvokeC(InvokeC(t_1048, "to", ref _mc1051[616], ((V)(120D)), Lit(ref _sh[542], _ln[542], ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc1051[617], ((V)("emit")), ((V)("note")), ((V)("head")));
Call(croak_31, V.Undef, t_1048, ((V)(1D)), ((V)(450D)));
Call(jump_18, V.Undef, t_1048, Lit(ref _sh[545], _ln[545], ((V)(15D)), ((V)(160D)), ((V)(260D)), ((V)(240D)), ((V)(0.26)), ((V)(60D)), ((V)((-6D))), ((V)(1.1)), Lit(ref _sh[543], _ln[543], ((V)((-3D)))), Lit(ref _sh[544], _ln[544], ((V)(0D)))));
Call(jump_18, V.Undef, t_1048, Lit(ref _sh[548], _ln[548], ((V)(17D)), ((V)(150D)), ((V)(280D)), ((V)(260D)), ((V)(0.26)), ((V)(60D)), ((V)(6D)), ((V)(1.1)), Lit(ref _sh[546], _ln[546], ((V)(3D))), Lit(ref _sh[547], _ln[547], ((V)(0D)))));
Call(jump_18, V.Undef, t_1048, Lit(ref _sh[549], _ln[549], ((V)(13D)), ((V)(150D)), ((V)(240D)), ((V)(220D)), ((V)(0.24)), ((V)(50D)), ((V)(0D)), ((V)(1.1))));
InvokeC(InvokeC(t_1048, "e", ref _mc1051[618], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc1051[619], ((V)(200D)), Lit(ref _sh[550], _ln[550], ((V)(0.85)), ((V)(1D))), ((V)("io")));
a_1050 = GetC(t_1048, "t", ref _ic1054[171]);
Call(croak_31, V.Undef, t_1048, ((V)(4D)), ((V)(400D)));
InvokeC(t_1048, "at", ref _mc1051[620], a_1050);
Call(swing_20, V.Undef, t_1048, ((V)(1600D)), ((V)(3D)), Lit(ref _sh[551], _ln[551], ((V)(3D)), ((V)(2D)), ((V)(1D))));
InvokeC(t_1048, "at", ref _mc1051[621], Add(a_1050, ((V)(1600D))));
InvokeC(t_1048, "to", ref _mc1051[622], ((V)(100D)), Lit(ref _sh[552], _ln[552], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_1048, "to", ref _mc1051[623], ((V)(250D)), Lit(ref _sh[554], _ln[554], ((V)((-0.8))), ((V)((-0.9))), ((V)(0.15))), ((V)("o"))), "wait", ref _mc1051[624], ((V)(250D))), "to", ref _mc1051[625], ((V)(500D)), Lit(ref _sh[553], _ln[553], ((V)(0.8)), ((V)(0.2))), ((V)("io"))), "wait", ref _mc1051[626], ((V)(150D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_1048, "to", ref _mc1051[627], ((V)(90D)), Lit(ref _sh[557], _ln[557], ((V)(1D)), ((V)(0.5)), ((V)(0.2)), ((V)((-0.05)))), ((V)("o"))), "to", ref _mc1051[628], ((V)(130D)), Lit(ref _sh[556], _ln[556], ((V)(0D)), ((V)(0D)), ((V)(0.08)), ((V)((-0.06)))), ((V)("io"))), "to", ref _mc1051[629], ((V)(160D)), Lit(ref _sh[555], _ln[555], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc1051[630], ((V)(120D)));
Call(jump_18, V.Undef, t_1048, Lit(ref _sh[559], _ln[559], ((V)(20D)), ((V)(220D)), ((V)(330D)), ((V)(300D)), ((V)(0.3)), ((V)(80D)), ((V)(360D)), ((V)(1.15)), Lit(ref _sh[558], _ln[558], ((V)(0.38)), ((V)(40D)), ((V)(40D))), Arr(Arr(((V)("emit")), ((V)("splash")), ((V)("body")), ((V)(1D))), Arr(((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))))));
InvokeC(t_1048, "to", ref _mc1051[631], ((V)(150D)), Lit(ref _sh[560], _ln[560], ((V)(0D))), ((V)("io")));
return InvokeC(t_1048, "loop", ref _mc1051[632], Lit(ref _sh[561], _ln[561], ((V)(0.7))));
return default;
}, 0, "", true), V.Undef), ((V)("Lily Pad Hop")), ((V)("Squat-spring bounces, a croak, big leaps left and right, a croak song with his throat puffing, catches a fly with his tongue, and a spinning belly flop splash."))), Arr(Call(Fn((V _arrowThis1061, int _argc1055, V _a1057, V _a1058, V _a1059, V _a1060, V[] _rest1056) => {
MC[] _mc1063 = _mc;
IC[] _ic1064 = _ic;
V t_1062 = default;
t_1062 = Call(TL_12, V.Undef, Lit(ref _sh[562], _ln[562], ((V)(1D)), ((V)(1D))));
Call(jump_18, V.Undef, t_1062, Lit(ref _sh[563], _ln[563], ((V)(12D)), ((V)(150D)), ((V)(220D)), ((V)(0.24)), ((V)(50D)), ((V)(1.2))));
Call(croak_31, V.Undef, t_1062, ((V)(1D)), ((V)(340D)));
Call(jump_18, V.Undef, t_1062, Lit(ref _sh[564], _ln[564], ((V)(14D)), ((V)(140D)), ((V)(240D)), ((V)(0.26)), ((V)(56D)), ((V)(1.2)), Arr(Arr(((V)("emit")), ((V)("splash")), ((V)("body")), ((V)(1D))))));
Call(croak_31, V.Undef, t_1062, ((V)(1D)), ((V)(340D)));
return Object_assign(InvokeC(t_1062, "loop", ref _mc1063[633]), Lit(ref _sh[565], _ln[565], ((V)((ToNum(GetC(t_1062, "t", ref _ic1064[172])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Springy happy hops, a croak with his throat puffing after each."))), Arr(Call(Fn((V _arrowThis1071, int _argc1065, V _a1067, V _a1068, V _a1069, V _a1070, V[] _rest1066) => {
MC[] _mc1074 = _mc;
IC[] _ic1075 = _ic;
V t_1072 = default;
V a_1073 = default;
t_1072 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_1072, "wait", ref _mc1074[634], ((V)(120D))), "to", ref _mc1074[635], ((V)(70D)), Lit(ref _sh[566], _ln[566], ((V)(1D)), ((V)(0.12))), ((V)("o")));
Call(jump_18, V.Undef, t_1072, Lit(ref _sh[568], _ln[568], ((V)(14D)), ((V)(50D)), ((V)(240D)), ((V)(0.12)), ((V)(70D)), ((V)(1.3)), Lit(ref _sh[567], _ln[567], ((V)(0.3)))));
InvokeC(t_1072, "to", ref _mc1074[636], ((V)(200D)), Lit(ref _sh[569], _ln[569], ((V)(0.14))), ((V)("io")));
Call(croak_31, V.Undef, t_1072, ((V)(1D)), ((V)(400D)));
Call(look_21, V.Undef, t_1072, ((V)(0D)), ((V)((-0.55))), Lit(ref _sh[570], _ln[570], ((V)(0.6))));
InvokeC(t_1072, "wait", ref _mc1074[637], ((V)(150D)));
a_1073 = GetC(t_1072, "t", ref _ic1075[173]);
Call(look_21, V.Undef, t_1072, ((V)((-0.55))), ((V)(0.55)), Lit(ref _sh[571], _ln[571], ((V)(0.6))));
InvokeC(t_1072, "wait", ref _mc1074[638], ((V)(150D)));
Call(look_21, V.Undef, t_1072, ((V)(0.55)), ((V)(0D)), Lit(ref _sh[572], _ln[572], ((V)(0.6))));
InvokeC(t_1072, "to", ref _mc1074[639], ((V)(400D)), Lit(ref _sh[573], _ln[573], ((V)(0D)), ((V)(0D)), ((V)(0.8))), ((V)("io")));
return InvokeC(InvokeC(t_1072, "rest", ref _mc1074[640], ((V)(500D))), "done", ref _mc1074[641]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Eyes bulge, springs straight up and lands in a squat, a croak, then looks around."))), Arr(Call(Fn((V _arrowThis1082, int _argc1076, V _a1078, V _a1079, V _a1080, V _a1081, V[] _rest1077) => {
MC[] _mc1084 = _mc;
V t_1083 = default;
t_1083 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1083, "to", ref _mc1084[642], ((V)(220D)), Lit(ref _sh[576], _ln[576], ((V)((-0.8))), ((V)((-0.6)))), ((V)("o"))), "wait", ref _mc1084[643], ((V)(200D))), "to", ref _mc1084[644], ((V)(600D)), Lit(ref _sh[575], _ln[575], ((V)(0.8)), ((V)((-0.8))), ((V)(0.15))), ((V)("io"))), "to", ref _mc1084[645], ((V)(500D)), Lit(ref _sh[574], _ln[574], ((V)((-0.2))), ((V)((-0.5))), ((V)(0D))), ((V)("io"))), "wait", ref _mc1084[646], ((V)(120D)));
InvokeC(InvokeC(InvokeC(t_1083, "to", ref _mc1084[647], ((V)(120D)), Lit(ref _sh[579], _ln[579], ((V)(0.1)), ((V)((-0.06)))), ((V)("io"))), "to", ref _mc1084[648], ((V)(80D)), Lit(ref _sh[578], _ln[578], ((V)(1D)), ((V)(0.5)), ((V)((-0.06))), ((V)(0.16))), ((V)("o"))), "to", ref _mc1084[649], ((V)(140D)), Lit(ref _sh[577], _ln[577], ((V)(0D)), ((V)(0D)), ((V)(0.06)), ((V)((-0.06)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_1083, "to", ref _mc1084[650], ((V)(200D)), Lit(ref _sh[582], _ln[582], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1084[651], ((V)(160D)), Lit(ref _sh[581], _ln[581], ((V)(0.06)), ((V)(0.5))), ((V)("o"))), "to", ref _mc1084[652], ((V)(200D)), Lit(ref _sh[580], _ln[580], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
InvokeC(Invoke(InvokeC(t_1083, "to", ref _mc1084[653], ((V)(260D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(8D)), ((V)(2D)))), ((V)("io"))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[583], _ln[583], ((V)(4D)), ((V)(0D))), Lit(ref _sh[584], _ln[584], ((V)(0D)), ((V)(4D))), ((V)("io"))), "to", ref _mc1084[654], ((V)(240D)), Call(o_16, V.Undef, NOHANDS_17), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_1083, "wait", ref _mc1084[655], ((V)(200D))), "rest", ref _mc1084[656], ((V)(450D))), "done", ref _mc1084[657]);
return default;
}, 0, "", true), V.Undef), ((V)("Fly snack")), ((V)("Watches a fly buzz past, zaps it with his tongue, gulps and pats his belly."))), Arr(Call(Fn((V _arrowThis1091, int _argc1085, V _a1087, V _a1088, V _a1089, V _a1090, V[] _rest1086) => {
MC[] _mc1093 = _mc;
IC[] _ic1094 = _ic;
V t_1092 = default;
t_1092 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_1092, "to", ref _mc1093[658], ((V)(130D)), Lit(ref _sh[586], _ln[586], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc1093[659], ((V)(320D)), Lit(ref _sh[585], _ln[585], ((V)(0.36)), ((V)(1.2)), ((V)(30D)), ((V)(30D)), ((V)(0.5))), ((V)("io"))), "wait", ref _mc1093[660], ((V)(380D)));
InvokeC(t_1092, "to", ref _mc1093[661], ((V)(10D)), Lit(ref _sh[587], _ln[587], ((V)(0D))));
Call(jump_18, V.Undef, t_1092, Lit(ref _sh[588], _ln[588], ((V)(12D)), ((V)(40D)), ((V)(220D)), ((V)(0.36)), ((V)(60D)), ((V)(1.3))));
InvokeC(t_1092, "to", ref _mc1093[662], ((V)(100D)), Lit(ref _sh[589], _ln[589], ((V)(0D))), ((V)("io")));
return Object_assign(InvokeC(t_1092, "loop", ref _mc1093[663]), Lit(ref _sh[590], _ln[590], ((V)((ToNum(GetC(t_1092, "t", ref _ic1094[174])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed, his throat puffs right out - let go and he springs up high."))), Lit(ref _sh[591], _ln[591], ((V)(1.1)), ((V)(0.4))), Lit(ref _sh[593], _ln[593], ((V)(1000D)), Lit(ref _sh[592], _ln[592], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(13D)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(260D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(420D)), ((V)((-0.08))), ((V)("i"))), Arr(((V)(520D)), ((V)(0.22)), ((V)("o"))), Arr(((V)(660D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(60D)), ((V)("o"))), Arr(((V)(500D)), ((V)(20D)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(60D)), ((V)("o"))), Arr(((V)(500D)), ((V)(20D)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))))))), ref _ic213[175]);
PRESS_32 = SetC(R_8, "PRESS", (GetC(R_8, "PRESS", ref _ic213[176]) is var _t1095 && Truthy(_t1095) ? _t1095 : NewObj(0).V), ref _ic213[177]);
REL_33 = SetC(R_8, "REL", (GetC(R_8, "REL", ref _ic213[178]) is var _t1096 && Truthy(_t1096) ? _t1096 : NewObj(0).V), ref _ic213[179]);
install_34 = Fn((V _arrowThis1105, int _argc1097, V MOVES_1103, V CARDS_1104, V _a1101, V _a1102, V[] _rest1098) => {
MC[] _mc1132 = _mc;
IC[] _ic1148 = _ic;
V ST_1106 = default;
V QUIRK_1107 = default;
V QK_1108 = default;
V hook_1109 = default;
double tries_1110 = 0;
ST_1106 = NewObj(0).V;
QUIRK_1107 = Arr();
InvokeC(Object_keys(MOVES_1103), "forEach", ref _mc1132[666], Fn((V _arrowThis1118, int _argc1111, V key_1117, V _a1114, V _a1115, V _a1116, V[] _rest1112) => {
MC[] _mc1130 = _mc;
IC[] _ic1131 = _ic;
V M_1119 = default;
V D_1120 = default;
M_1119 = GetK(MOVES_1103, key_1117);
D_1120 = SetK(DESC_11, key_1117, (GetK(DESC_11, key_1117) is var _t1121 && Truthy(_t1121) ? _t1121 : NewObj(0).V));
InvokeC(Arr(((V)("dance")), ((V)("happy")), ((V)("surprised")), ((V)("squish"))), "forEach", ref _mc1130[664], Fn((V _arrowThis1129, int _argc1122, V n_1128, V _a1125, V _a1126, V _a1127, V[] _rest1123) => {
if (Truthy(GetK(M_1119, n_1128))) {
SetK(ST_1106, ((V)(JsStrBuf.Begin().V(n_1128).S("@").V(key_1117).End())), GetI(GetK(M_1119, n_1128), 0));
SetK(D_1120, n_1128, Arr(GetI(GetK(M_1119, n_1128), 1), GetI(GetK(M_1119, n_1128), 2)));
}
return default;
}, 1, "", true));
if (Truthy(GetC(M_1119, "quirk", ref _ic1131[180]))) {
SetK(ST_1106, ((V)(JsStrBuf.Begin().S("idle_quirk@").V(key_1117).End())), Object_assign(GetI(GetC(M_1119, "quirk", ref _ic1131[181]), 0), Lit(ref _sh[595], _ln[595], ((V)("idle")))));
SetC(D_1120, "idle_quirk", Arr(GetI(GetC(M_1119, "quirk", ref _ic1131[182]), 1), GetI(GetC(M_1119, "quirk", ref _ic1131[183]), 2)), ref _ic1131[184]);
PushC(QUIRK_1107, ref _mc1130[665], key_1117);
}
if (Truthy(GetC(M_1119, "look", ref _ic1131[185]))) {
SetK(ST_1106, ((V)(JsStrBuf.Begin().S("idle_look@").V(key_1117).End())), GetC(M_1119, "look", ref _ic1131[186]));
}
if (Truthy(GetC(M_1119, "press", ref _ic1131[187]))) {
SetK(PRESS_32, key_1117, GetC(M_1119, "press", ref _ic1131[188]));
}
if (Truthy(GetC(M_1119, "rel", ref _ic1131[189]))) {
SetK(REL_33, key_1117, GetC(M_1119, "rel", ref _ic1131[190]));
}
return default;
}, 1, "", true));
{
foreach (V _k1133 in ForInKeys(CARDS_1104)) {
V key_1134 = default;
key_1134 = _k1133;
SetK(CARD_25, key_1134, GetK(CARDS_1104, key_1134));
InvokeC(SHARED_28, "forEach", ref _mc1132[667], Fn((V _arrowThis1142, int _argc1135, V n_1141, V _a1138, V _a1139, V _a1140, V[] _rest1136) => {
IC[] _ic1145 = _ic;
V nm_1143 = default;
V f_1144 = default;
nm_1143 = ((V)(JsStrBuf.Begin().V(n_1141).S("@").V(key_1134).End()));
if (Truthy(((GetK(ST_1106, nm_1143) is var _t1146 && Truthy(_t1146) ? _t1146 : GetK(GetC(R_8, "STATES", ref _ic1145[191]), nm_1143)) is var _t1147 && Truthy(_t1147) ? _t1147 : (!(Truthy(GetK(GetC(R_8, "STATES", ref _ic1145[192]), n_1141))) ? V.True : V.False)))) {
return default;
}
f_1144 = Call(flavor_27, V.Undef, GetK(GetC(R_8, "STATES", ref _ic1145[193]), n_1141), GetK(CARDS_1104, key_1134));
if (Truthy(f_1144)) {
SetK(ST_1106, nm_1143, f_1144);
}
return default;
}, 1, "", true));
}
}
InvokeC(R_8, "add", ref _mc1132[668], ST_1106);
QK_1108 = SetC(R_8, "QUIRKK", (GetC(R_8, "QUIRKK", ref _ic1148[194]) is var _t1149 && Truthy(_t1149) ? _t1149 : New(GV("Set", ref _ic1148[195]))), ref _ic1148[196]);
InvokeC(QUIRK_1107, "forEach", ref _mc1132[670], Fn((V _arrowThis1157, int _argc1150, V k_1156, V _a1153, V _a1154, V _a1155, V[] _rest1151) => {
MC[] _mc1158 = _mc;
return InvokeC(QK_1108, "add", ref _mc1158[669], k_1156);
}, 1, "", true));
hook_1109 = Fn((V _arrowThis1165, int _argc1159, V _a1161, V _a1162, V _a1163, V _a1164, V[] _rest1160) => {
IC[] _ic1168 = _ic;
V W_1166 = default;
V b_1167 = default;
W_1166 = GetC(GV("window", ref _ic1168[197]), "HouseIdle", ref _ic1168[198]);
if (Truthy(((!(Truthy(W_1166)) ? V.True : V.False) is var _t1169 && Truthy(_t1169) ? _t1169 : GetC(W_1166, "__q", ref _ic1168[199])))) {
return default;
}
SetC(W_1166, "__q", ((V)(1D)), ref _ic1168[200]);
b_1167 = GetC(W_1166, "build", ref _ic1168[201]);
SetC(W_1166, "build", Fn((V _self1170, int _argc1171, V key_1177, V _a1174, V _a1175, V _a1176, V[] _rest1172) => {
MC[] _mc1181 = _mc;
IC[] _ic1182 = _ic;
V r_1179 = default;
V L_1180 = default;
if (_self1170.IsNullish) _self1170 = GlobalV;
V _arguments1178 = Arguments(_argc1171, key_1177, _a1174, _a1175, _a1176, _rest1172);
r_1179 = InvokeC(b_1167, "apply", ref _mc1181[671], _self1170, _arguments1178);
L_1180 = GetK(GetC(R_8, "FIDK", ref _ic1182[202]), key_1177);
if (Truthy(((InvokeC(QK_1108, "has", ref _mc1181[672], key_1177) is var _t1183 && !Truthy(_t1183) ? _t1183 : L_1180) is var _t1184 && !Truthy(_t1184) ? _t1184 : (!(Truthy(InvokeC(L_1180, "includes", ref _mc1181[673], ((V)("idle_quirk"))))) ? V.True : V.False)))) {
PushC(L_1180, ref _mc1181[674], ((V)("idle_quirk")));
}
return r_1179;
return default;
}, 1, "", false), ref _ic1168[203]);
return default;
}, 0, "", true);
tries_1110 = 0D;
Call(Named(addFid_1206 => Fn((V _self1185, int _argc1186, V _a1188, V _a1189, V _a1190, V _a1191, V[] _rest1187) => {
MC[] _mc1204 = _mc;
IC[] _ic1207 = _ic;
double left_1192 = 0;
if (_self1185.IsNullish) _self1185 = GlobalV;
Call(hook_1109, V.Undef);
left_1192 = 0D;
InvokeC(QUIRK_1107, "forEach", ref _mc1204[677], Fn((V _arrowThis1200, int _argc1193, V key_1199, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
MC[] _mc1203 = _mc;
IC[] _ic1202 = _ic;
V L_1201 = default;
L_1201 = GetK(GetC(R_8, "FIDK", ref _ic1202[204]), key_1199);
if (!(Truthy(L_1201))) {
left_1192++;
return default;
}
if (!(Truthy(InvokeC(L_1201, "includes", ref _mc1203[675], ((V)("idle_quirk")))))) {
PushC(L_1201, ref _mc1203[676], ((V)("idle_quirk")));
}
return default;
}, 1, "", true));
if (Truthy((((V)(left_1192)) is var _t1205 && !Truthy(_t1205) ? _t1205 : ((++tries_1110 < 120D) ? V.True : V.False)))) {
Call(GV("setTimeout", ref _ic1207[205]), V.Undef, addFid_1206.v, ((V)(100D)));
} else {
if (Truthy((((V)(left_1192)) is var _t1208 && !Truthy(_t1208) ? _t1208 : GetC(R_8, "idleV", ref _ic1207[206])))) {
InvokeC(QUIRK_1107, "forEach", ref _mc1204[680], Fn((V _arrowThis1216, int _argc1209, V key_1215, V _a1212, V _a1213, V _a1214, V[] _rest1210) => {
MC[] _mc1226 = _mc;
IC[] _ic1217 = _ic;
if (!(Truthy(GetK(GetC(R_8, "FIDK", ref _ic1217[207]), key_1215)))) {
SetK(GetC(R_8, "FIDK", ref _ic1217[209]), key_1215, InvokeC(InvokeC(GetC(R_8, "FIDGETS", ref _ic1217[208]), "filter", ref _mc1226[678], Fn((V _arrowThis1225, int _argc1218, V n_1224, V _a1221, V _a1222, V _a1223, V[] _rest1219) => {
return (!SEqS(n_1224, "idle_waveL") ? V.True : V.False);
}, 1, "", true)), "concat", ref _mc1226[679], ((V)("idle_quirk"))));
}
return default;
}, 1, "", true));
}
}
return default;
}, 0, "addFid", false)), V.Undef);
return default;
}, 2, "", true);
InvokeC(R_8, "add", ref _mc1227[681], Lit(ref _sh[597], _ln[597], Object_assign(NewObj(0).V, GetC(GetC(R_8, "STATES", ref _ic213[210]), "idle_yawn", ref _ic213[211]), Lit(ref _sh[596], _ln[596], ((V)("idle"))))));
SetC(R_8, "PETLIB", Lit(ref _sh[598], _ln[598], TL_12, S_13, hand_14, both_15, o_16, NOHANDS_17, jump_18, look_21, shake_22, swing_20, steps_19, jelly_23, land_24, popcorn_30, croak_31, CARD_25, DESC_11, install_34, flavor_27), ref _ic213[212]);
Call(install_34, V.Undef, MOVES_29, Object_assign(NewObj(0).V, CARD_25));
SetC(R_8, "HS", (GetC(R_8, "HS", ref _ic213[213]) is var _t1228 && Truthy(_t1228) ? _t1228 : NewObj(0).V), ref _ic213[214]);
G_35 = InvokeC(GetC(R_8, "GROUPS", ref _ic213[216]), "find", ref _mc1227[682], Fn((V _arrowThis1236, int _argc1229, V g_1235, V _a1232, V _a1233, V _a1234, V[] _rest1230) => {
IC[] _ic1237 = _ic;
return (SEqS(GetC(g_1235, "name", ref _ic1237[215]), "Idle") ? V.True : V.False);
}, 1, "", true));
if (Truthy((G_35 is var _t1246 && !Truthy(_t1246) ? _t1246 : (!(Truthy(InvokeC(GetC(G_35, "items", ref _ic213[217]), "some", ref _mc1227[683], Fn((V _arrowThis1245, int _argc1238, V i_1244, V _a1241, V _a1242, V _a1243, V[] _rest1239) => {
return (SEqS(GetI(i_1244, 0), "idle_quirk") ? V.True : V.False);
}, 1, "", true)))) ? V.True : V.False)))) {
InvokeC(GetC(G_35, "items", ref _ic213[218]), "splice", ref _mc1227[684], ((V)(2D)), ((V)(0D)), Arr(((V)("idle_quirk")), ((V)("Little habit")), ((V)("A habit of its own."))));
}
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
