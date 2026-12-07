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
_ic = NewIC(234);
_mc = NewMC(757);
_sh = new Shape[669];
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
new string[] { "TL", "S", "hand", "both", "o", "NOHANDS", "jump", "look", "shake", "swing", "steps", "jelly", "land", "popcorn", "croak", "CARD", "DESC", "install", "flavor" },
new string[] { "pitch", "smile", "close" },
new string[] { "close" },
new string[] { "curl", "close" },
new string[] { "curl" },
new string[] { "close" },
new string[] { "h", "up", "ant", "c", "arm", "pre", "air", "fall", "land" },
new string[] { "curl", "close" },
new string[] { "curl" },
new string[] { "h", "up", "ant", "c", "arm", "air", "fall" },
new string[] { "close", "pitch" },
new string[] { "close", "pitch", "smile" },
new string[] { "smile", "hap", "open" },
new string[] { "tilt", "lean", "wag", "curl", "open" },
new string[] { "tilt", "open" },
new string[] { "tilt", "lean", "open" },
new string[] { "h", "up", "ant", "x", "air", "fall", "land", "chain" },
new string[] { "tilt", "lean", "wag", "open" },
new string[] { "tilt", "open" },
new string[] { "tilt", "lean", "open" },
new string[] { "h", "up", "ant", "x", "air", "fall", "land", "chain" },
new string[] { "tilt", "wag", "open" },
new string[] { "tilt", "open" },
new string[] { "tilt", "wag", "curl", "open" },
new string[] { "h", "up", "ant", "x", "air", "fall", "land" },
new string[] { "open" },
new string[] { "smile", "hap", "open" },
new string[] { "pitch", "smile" },
new string[] { "lx", "htilt", "sq", "armL", "armR", "earL", "earR", "hap", "open" },
new string[] { "lift" },
new string[] { "lift" },
new string[] { "sq", "pitch", "htilt" },
new string[] { "sq", "lean", "htilt" },
new string[] { "sq", "htilt" },
new string[] { "sq", "pitch", "tilt", "lean", "turn", "htilt" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "hyaw" },
new string[] { "hyaw" },
new string[] { "hyaw" },
new string[] { "hyaw" },
new string[] { "hyaw" },
new string[] { "hyaw" },
new string[] { "hyaw" },
new string[] { "spin" },
new string[] { "spin", "hyaw" },
new string[] { "armL", "armR", "wag", "curl", "hap" },
new string[] { "sq", "pitch", "tilt", "htilt", "earL", "earR", "wag", "open" },
new string[] { "close" },
new string[] { "close" },
new string[] { "whip" },
new string[] { "sq", "pitch", "ly", "wide", "armL", "armR", "earL", "earR" },
new string[] { "x", "wag", "bend" },
new string[] { "x", "wag", "bend" },
new string[] { "x", "wag", "bend" },
new string[] { "pitch", "wide", "curl", "earL", "earR" },
new string[] { "pitch" },
new string[] { "wide", "ly" },
new string[] { "h", "up", "ant", "c", "arm", "air", "fall", "land" },
new string[] { "pitch", "ly", "wide", "hap", "smile" },
new string[] { "wide", "sq", "earL", "earR", "open" },
new string[] { "wide", "curl" },
new string[] { "curl" },
new string[] { "h", "up", "dn", "ant", "c", "arm", "st", "air", "fall" },
new string[] { "wide", "open", "earL", "earR", "curl" },
new string[] { "close", "wide", "pitch", "hyaw", "lx", "htilt" },
new string[] { "close", "pitch", "hyaw", "lx", "htilt" },
new string[] { "jump_dainty", "jump_side", "jump_twirl", "jump_pounce", "jump_startle" },
new string[] { "jump_dainty", "jump_side", "jump_twirl", "jump_pounce", "jump_startle" },
new string[] { "name", "where", "only", "items" }
};
Call(Named(boot_216 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc1229 = _mc;
IC[] _ic215 = _ic;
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
V DJ_35 = default;
V MJ_36 = default;
V G_37 = default;
if (_self1.IsNullish) _self1 = GlobalV;
TL_12 = Fn((V _self38, int _argc39, V @base_45, V T_46, V _a43, V _a44, V[] _rest40) => {
V B0_47 = default;
V k_48 = default;
V ev_49 = default;
V em_50 = default;
V t_51 = default;
V o_52 = default;
if (_self38.IsNullish) _self38 = GlobalV;
@base_45 = (@base_45 is var _t53 && Truthy(_t53) ? _t53 : NewObj(0).V);
T_46 = (T_46 is var _t54 && Truthy(_t54) ? _t54 : ((V)(1D)));
B0_47 = Fn((V _arrowThis62, int _argc55, V p_61, V _a58, V _a59, V _a60, V[] _rest56) => {
return (HasProperty(@base_45, p_61) ? GetK(@base_45, p_61) : GetK(REST_9, p_61));
}, 1, "", true);
k_48 = NewObj(0).V;
ev_49 = Arr();
em_50 = Arr();
t_51 = ((V)(0D));
o_52 = NewObj(12).Getter("t", Fn((V _self63, int _argc64, V _a66, V _a67, V _a68, V _a69, V[] _rest65) => {
if (_self63.IsNullish) _self63 = GlobalV;
return t_51;
return default;
}, 0, "t", false)).Put("b", B0_47).Put("to", Fn((V _self70, int _argc71, V dt_77, V v_78, V ez_79, V _a76, V[] _rest72) => {
MC[] _mc84 = _mc;
if (_self70.IsNullish) _self70 = GlobalV;
dt_77 = ((V)((ToNum(dt_77) * ToNum(T_46))));
{
foreach (V _k80 in ForInKeys(v_78)) {
V p_81 = default;
p_81 = _k80;
V L_82 = default;
L_82 = (GetK(k_48, p_81) is var _t83 && Truthy(_t83) ? _t83 : SetK(k_48, p_81, Arr(Arr(((V)(0D)), Call(B0_47, V.Undef, p_81)))));
if (Lt(GetI(GetIdx(L_82, (ToNum(GetLen(L_82)) - 1D)), 0), t_51)) {
PushC(L_82, ref _mc84[0], Arr(t_51, GetI(GetIdx(L_82, (ToNum(GetLen(L_82)) - 1D)), 1), ((V)("l"))));
}
}
}
t_51 = Add(t_51, dt_77);
{
foreach (V _k85 in ForInKeys(v_78)) {
V p_86 = default;
p_86 = _k85;
PushC(GetK(k_48, p_86), ref _mc84[1], Arr(t_51, GetK(v_78, p_86), (ez_79 is var _t87 && Truthy(_t87) ? _t87 : ((V)("io")))));
}
}
return o_52;
return default;
}, 3, "to", false)).Put("wait", Fn((V _self88, int _argc89, V dt_95, V _a92, V _a93, V _a94, V[] _rest90) => {
if (_self88.IsNullish) _self88 = GlobalV;
t_51 = Add(t_51, ((V)((ToNum(dt_95) * ToNum(T_46)))));
return o_52;
return default;
}, 1, "wait", false)).Put("at", Fn((V _self96, int _argc97, V x_103, V _a100, V _a101, V _a102, V[] _rest98) => {
if (_self96.IsNullish) _self96 = GlobalV;
t_51 = x_103;
return o_52;
return default;
}, 1, "at", false)).Put("e", Fn((V _self104, int _argc105, V _a107, V _a108, V _a109, V _a110, V[] _rest106) => {
MC[] _mc112 = _mc;
V a_111 = default;
if (_self104.IsNullish) _self104 = GlobalV;
a_111 = RestArgs(0, _argc105, _a107, _a108, _a109, _a110, _rest106);
PushC(ev_49, ref _mc112[2], new ArrBuilder().Add(t_51).Spread(a_111).V);
return o_52;
return default;
}, 1, "e", false)).Put("em", Fn((V _self113, int _argc114, V dur_120, V every_121, V preset_122, V where_123, V[] _rest115) => {
MC[] _mc125 = _mc;
V n_124 = default;
if (_self113.IsNullish) _self113 = GlobalV;
n_124 = (_argc114 > 4 ? _rest115[0] : V.Undef);
PushC(em_50, ref _mc125[3], Arr(t_51, Add(t_51, dur_120), every_121, preset_122, where_123, n_124));
return o_52;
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
InvokeC(InvokeC(o_52, "to", ref _mc143[4], ((V)(h_138)), A_135, (ez_137 is var _t142 && Truthy(_t142) ? _t142 : ((V)("io")))), "to", ref _mc143[5], ((V)(h_138)), B_136, (ez_137 is var _t141 && Truthy(_t141) ? _t141 : ((V)("io"))));
i_139++;
}
}
return o_52;
return default;
}, 5, "osc", false)).Put("rest", Fn((V _self144, int _argc145, V dt_151, V ez_152, V _a149, V _a150, V[] _rest146) => {
MC[] _mc157 = _mc;
V b_153 = default;
if (_self144.IsNullish) _self144 = GlobalV;
b_153 = NewObj(0).V;
{
foreach (V _k154 in ForInKeys(k_48)) {
V p_155 = default;
p_155 = _k154;
SetK(b_153, p_155, Call(B0_47, V.Undef, p_155));
}
}
return InvokeC(o_52, "to", ref _mc157[6], (dt_151 is var _t156 && Truthy(_t156) ? _t156 : ((V)(450D))), b_153, ez_152);
return default;
}, 2, "rest", false)).Put("out", Fn((V _self158, int _argc159, V x_165, V loop_166, V _a163, V _a164, V[] _rest160) => {
MC[] _mc181 = _mc;
IC[] _ic185 = _ic;
if (_self158.IsNullish) _self158 = GlobalV;
{
foreach (V _k167 in ForInKeys(@base_45)) {
V p_168 = default;
p_168 = _k167;
if (!(Truthy(GetK(k_48, p_168)))) {
SetK(k_48, p_168, Arr(Arr(((V)(0D)), GetK(@base_45, p_168))));
}
}
}
{
foreach (V _k169 in ForInKeys(k_48)) {
V p_170 = default;
p_170 = _k169;
V L_171 = default;
L_171 = InvokeC(GetK(k_48, p_170), "sort", ref _mc181[7], Fn((V _arrowThis180, int _argc172, V a_178, V b_179, V _a176, V _a177, V[] _rest173) => {
return ((V)((ToNum(GetI(a_178, 0)) - ToNum(GetI(b_179, 0)))));
}, 2, "", true));
if ((GtN(GetLen(L_171), 1D) && Lt(GetI(GetIdx(L_171, (ToNum(GetLen(L_171)) - 1D)), 0), t_51))) {
PushC(L_171, ref _mc181[8], Arr(t_51, GetI(GetIdx(L_171, (ToNum(GetLen(L_171)) - 1D)), 1), ((V)("l"))));
}
if (Truthy((loop_166 is var _t182 && !Truthy(_t182) ? _t182 : (GtN(GetLen(L_171), 1D) ? V.True : V.False)))) {
V a_183 = default;
V b_184 = default;
a_183 = GetI(GetI(L_171, 0), 1);
b_184 = GetI(GetIdx(L_171, (ToNum(GetLen(L_171)) - 1D)), 1);
if ((SEqS(p_170, "spin") ? (System.Math.Abs((((((ToNum(b_184) - ToNum(a_183)) % 360D) + 540D) % 360D) - 180D)) > 0.5) : (System.Math.Abs((ToNum(b_184) - ToNum(a_183))) > 0.000001))) {
PushC(SetC(R_8, "LOOPWARN", (GetC(R_8, "LOOPWARN", ref _ic185[0]) is var _t186 && Truthy(_t186) ? _t186 : Arr()), ref _ic185[1]), ref _mc181[9], ((V)(JsStrBuf.Begin().V(p_170).S(" ").V(a_183).S("->").V(b_184).End())));
}
}
}
}
InvokeC(ev_49, "sort", ref _mc181[10], Fn((V _arrowThis195, int _argc187, V a_193, V b_194, V _a191, V _a192, V[] _rest188) => {
return ((V)((ToNum(GetI(a_193, 0)) - ToNum(GetI(b_194, 0)))));
}, 2, "", true));
return Object_assign((Truthy(loop_166) ? Lit(ref _sh[0], _ln[0], t_51) : Lit(ref _sh[1], _ln[1], t_51)), Lit(ref _sh[2], _ln[2], k_48, ev_49, em_50), (x_165 is var _t196 && Truthy(_t196) ? _t196 : NewObj(0).V));
return default;
}, 2, "out", false)).Put("done", Fn((V _self197, int _argc198, V x_204, V _a201, V _a202, V _a203, V[] _rest199) => {
MC[] _mc205 = _mc;
if (_self197.IsNullish) _self197 = GlobalV;
return InvokeC(o_52, "out", ref _mc205[11], x_204);
return default;
}, 1, "done", false)).Put("loop", Fn((V _self206, int _argc207, V x_213, V _a210, V _a211, V _a212, V[] _rest208) => {
MC[] _mc214 = _mc;
if (_self206.IsNullish) _self206 = GlobalV;
return InvokeC(o_52, "out", ref _mc214[12], x_213, (true ? V.True : V.False));
return default;
}, 1, "loop", false)).V;
return o_52;
return default;
}, 2, "TL", false);
R_8 = GetC(GV("window", ref _ic215[2]), "RiveRig", ref _ic215[3]);
if (((((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "REST", ref _ic215[4])))) || !(Truthy(GetC(R_8, "GROUPS", ref _ic215[5])))) || !(Truthy(GetC(GetC(R_8, "STATES", ref _ic215[6]), "dance", ref _ic215[7])))) || !(Truthy(GetC(GetC(R_8, "STATES", ref _ic215[8]), "poke_head", ref _ic215[9]))))) {
Call(GV("setTimeout", ref _ic215[10]), V.Undef, boot_216.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_8, "petV", ref _ic215[11]))) {
return default;
}
SetC(R_8, "petV", ((V)(1D)), ref _ic215[12]);
REST_9 = GetC(R_8, "REST", ref _ic215[13]);
ST_10 = NewObj(0).V;
DESC_11 = SetC(R_8, "DESC", (GetC(R_8, "DESC", ref _ic215[14]) is var _t217 && Truthy(_t217) ? _t217 : NewObj(0).V), ref _ic215[15]);
S_13 = Fn((V _arrowThis225, int _argc218, V s_224, V _a221, V _a222, V _a223, V[] _rest219) => {
return (LtN(s_224, 0D) ? Lit(ref _sh[3], _ln[3], ((V)("armL")), ((V)("hLx")), ((V)("hLy")), ((V)("earL")), ((V)("winkL")), ((V)("footL")), ((V)("pawL"))) : Lit(ref _sh[4], _ln[4], ((V)("armR")), ((V)("hRx")), ((V)("hRy")), ((V)("earR")), ((V)("winkR")), ((V)("footR")), ((V)("pawR"))));
}, 1, "", true);
hand_14 = Fn((V _arrowThis235, int _argc226, V s_232, V inX_233, V y_234, V _a231, V[] _rest227) => {
IC[] _ic237 = _ic;
V k_236 = default;
k_236 = Call(S_13, V.Undef, s_232);
return NewObj(2).PutK(GetC(k_236, "hx", ref _ic237[16]), (LtN(s_232, 0D) ? inX_233 : ((V)((-ToNum(inX_233)))))).PutK(GetC(k_236, "hy", ref _ic237[17]), y_234).V;
return default;
}, 3, "", true);
both_15 = Fn((V _arrowThis246, int _argc238, V inX_244, V y_245, V _a242, V _a243, V[] _rest239) => {
return Object_assign(Call(hand_14, V.Undef, ((V)((-1D))), inX_244, y_245), Call(hand_14, V.Undef, ((V)(1D)), inX_244, y_245));
}, 2, "", true);
o_16 = Fn((V _arrowThis254, int _argc247, V _a249, V _a250, V _a251, V _a252, V[] _rest248) => {
IC[] _ic255 = _ic;
V a_253 = default;
a_253 = RestArgs(0, _argc247, _a249, _a250, _a251, _a252, _rest248);
return InvokeSpread(GV("Object", ref _ic255[18]), "assign", new ArrBuilder().Add(NewObj(0).V).Spread(a_253).V);
}, 1, "", true);
NOHANDS_17 = Call(both_15, V.Undef, ((V)(0D)), ((V)(0D)));
jump_18 = Fn((V _arrowThis264, int _argc256, V t_262, V J_263, V _a260, V _a261, V[] _rest257) => {
MC[] _mc281 = _mc;
IC[] _ic275 = _ic;
V h_265 = default;
V up_266 = default;
V dn_267 = default;
V c_268 = default;
V ant_269 = default;
V arm_270 = default;
V st_271 = default;
V a_272 = default;
V b_273 = default;
J_263 = (J_263 is var _t274 && Truthy(_t274) ? _t274 : NewObj(0).V);
h_265 = (GetC(J_263, "h", ref _ic275[19]) is var _t276 && Truthy(_t276) ? _t276 : ((V)(12D)));
up_266 = (GetC(J_263, "up", ref _ic275[20]) is var _t277 && Truthy(_t277) ? _t277 : ((V)(260D)));
dn_267 = (GetC(J_263, "dn", ref _ic275[21]) is var _t278 && Truthy(_t278) ? _t278 : ((V)(Round((ToNum(up_266) * 0.92)))));
c_268 = (GetC(J_263, "c", ref _ic275[23]).IsNullish ? ((V)(0.18)) : GetC(J_263, "c", ref _ic275[22]));
ant_269 = (GetC(J_263, "ant", ref _ic275[24]) is var _t279 && Truthy(_t279) ? _t279 : ((V)(170D)));
arm_270 = (GetC(J_263, "arm", ref _ic275[26]).IsNullish ? ((V)(40D)) : GetC(J_263, "arm", ref _ic275[25]));
st_271 = (GetC(J_263, "st", ref _ic275[27]) is var _t280 && Truthy(_t280) ? _t280 : ((V)(1D)));
InvokeC(t_262, "to", ref _mc281[13], ant_269, Call(o_16, V.Undef, Lit(ref _sh[5], _ln[5], c_268, ((V)((-0.1))), ((V)((-8D))), ((V)((-8D)))), GetC(J_263, "pre", ref _ic275[28])), ((V)("io")));
a_272 = GetC(t_262, "t", ref _ic275[29]);
InvokeC(InvokeC(t_262, "to", ref _mc281[14], up_266, Call(o_16, V.Undef, Lit(ref _sh[7], _ln[7], h_265), GetC(J_263, "air", ref _ic275[31])), ((V)("o"))), "to", ref _mc281[15], dn_267, Call(o_16, V.Undef, Lit(ref _sh[6], _ln[6], ((V)(0D))), GetC(J_263, "fall", ref _ic275[30])), ((V)("i")));
b_273 = GetC(t_262, "t", ref _ic275[32]);
if (!GetC(J_263, "x", ref _ic275[33]).IsNullish) {
InvokeC(InvokeC(t_262, "at", ref _mc281[16], ((V)((ToNum(a_272) - 30D)))), "to", ref _mc281[17], Add(Add(up_266, dn_267), ((V)(30D))), Lit(ref _sh[8], _ln[8], GetC(J_263, "x", ref _ic275[34])), ((V)("io")));
}
if (Truthy(GetC(J_263, "spin", ref _ic275[35]))) {
InvokeC(InvokeC(t_262, "at", ref _mc281[18], a_272), "to", ref _mc281[19], Add(up_266, dn_267), Lit(ref _sh[9], _ln[9], GetC(J_263, "spin", ref _ic275[36])), ((V)("io")));
}
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_262, "at", ref _mc281[20], a_272), "to", ref _mc281[21], ((V)(80D)), Lit(ref _sh[13], _ln[13], ((V)(((-0.16) * ToNum(st_271))))), ((V)("o"))), "to", ref _mc281[22], ((V)((ToNum(up_266) - 80D))), Lit(ref _sh[12], _ln[12], ((V)((-0.03)))), ((V)("io"))), "to", ref _mc281[23], ((V)((ToNum(dn_267) * 0.6))), Lit(ref _sh[11], _ln[11], ((V)((-0.02)))), ((V)("io"))), "to", ref _mc281[24], ((V)((ToNum(dn_267) * 0.4))), Lit(ref _sh[10], _ln[10], ((V)(((-0.09) * ToNum(st_271))))), ((V)("i")));
InvokeC(InvokeC(InvokeC(t_262, "at", ref _mc281[25], Add(a_272, ((V)(40D)))), "to", ref _mc281[26], ((V)((ToNum(up_266) - 40D))), Lit(ref _sh[15], _ln[15], arm_270, arm_270, ((V)(0.12))), ((V)("o"))), "to", ref _mc281[27], dn_267, Lit(ref _sh[14], _ln[14], ((V)((ToNum(arm_270) * 0.6))), ((V)((ToNum(arm_270) * 0.6))), ((V)((-0.04)))), ((V)("io")));
InvokeC(t_262, "at", ref _mc281[28], b_273);
if (Truthy(GetC(J_263, "spin", ref _ic275[37]))) {
InvokeC(t_262, "to", ref _mc281[29], ((V)(1D)), Lit(ref _sh[16], _ln[16], ((V)(0D))), ((V)("l")));
}
InvokeC((GetC(J_263, "ev", ref _ic275[38]) is var _t290 && Truthy(_t290) ? _t290 : Arr()), "forEach", ref _mc281[30], Fn((V _arrowThis289, int _argc282, V e_288, V _a285, V _a286, V _a287, V[] _rest283) => {
return InvokeSpread(t_262, "e", new ArrBuilder().Spread(e_288).V);
}, 1, "", true));
if (Truthy(GetC(J_263, "chain", ref _ic275[39]))) {
return InvokeC(t_262, "to", ref _mc281[31], ((V)(80D)), Call(o_16, V.Undef, Lit(ref _sh[17], _ln[17], ((V)((ToNum(c_268) * 1.1))), ((V)((-0.08))), ((V)((-6D))), ((V)((-6D)))), GetC(J_263, "land", ref _ic275[40])), ((V)("o")));
}
return InvokeC(InvokeC(InvokeC(t_262, "to", ref _mc281[32], ((V)(80D)), Call(o_16, V.Undef, Lit(ref _sh[20], _ln[20], ((V)((ToNum(c_268) * 1.2))), ((V)((-0.12))), ((V)((-6D))), ((V)((-6D)))), GetC(J_263, "land", ref _ic275[41])), ((V)("o"))), "to", ref _mc281[33], ((V)(150D)), Lit(ref _sh[19], _ln[19], ((V)((-0.05))), ((V)(0.03)), ((V)(4D)), ((V)(4D))), ((V)("io"))), "to", ref _mc281[34], ((V)(140D)), Lit(ref _sh[18], _ln[18], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "", true);
steps_19 = Fn((V _arrowThis301, int _argc291, V t_297, V dur_298, V n_299, V h_300, V[] _rest292) => {
MC[] _mc306 = _mc;
double q_302 = 0;
q_302 = ((ToNum(dur_298) / ToNum(n_299)) / 2D);
{
double i_303 = 0;
i_303 = 0D;
while (true) {
if (!(Lt(((V)(i_303)), n_299))) break;
V f_305 = default;
f_305 = ((V)((NumTruthy((i_303 % 2D)) ? "footR" : "footL")));
InvokeC(InvokeC(t_297, "to", ref _mc306[35], ((V)(q_302)), NewObj(1).PutK(f_305, h_300).V, ((V)("o"))), "to", ref _mc306[36], ((V)(q_302)), NewObj(1).PutK(f_305, ((V)(0D))).V, ((V)("i")));
i_303++;
}
}
return t_297;
return default;
}, 4, "", true);
swing_20 = Fn((V _arrowThis318, int _argc307, V t_313, V dur_314, V n_315, V A_316, V[] _rest308) => {
MC[] _mc326 = _mc;
double h_319 = 0;
V z_320 = default;
V ez_317 = default;
ez_317 = (_argc307 > 4 ? _rest308[0] : V.Undef);
h_319 = (ToNum(dur_314) / ToNum(Add(n_315, ((V)(1D)))));
{
double i_321 = 0;
i_321 = 0D;
while (true) {
if (!(Lt(((V)(i_321)), n_315))) break;
V v_323 = default;
v_323 = NewObj(0).V;
{
foreach (V _k324 in ForInKeys(A_316)) {
V p_325 = default;
p_325 = _k324;
SetK(v_323, p_325, Add(InvokeC(t_313, "b", ref _mc326[37], p_325), ((V)((ToNum(GetK(A_316, p_325)) * (NumTruthy((i_321 % 2D)) ? (-1D) : 1D))))));
}
}
InvokeC(t_313, "to", ref _mc326[38], ((V)(h_319)), v_323, (ez_317 is var _t327 && Truthy(_t327) ? _t327 : ((V)("io"))));
i_321++;
}
}
z_320 = NewObj(0).V;
{
foreach (V _k328 in ForInKeys(A_316)) {
V p_329 = default;
p_329 = _k328;
SetK(z_320, p_329, InvokeC(t_313, "b", ref _mc326[39], p_329));
}
}
return InvokeC(t_313, "to", ref _mc326[40], ((V)(h_319)), z_320, (ez_317 is var _t330 && Truthy(_t330) ? _t330 : ((V)("io"))));
return default;
}, 5, "", true);
look_21 = Fn((V _arrowThis341, int _argc331, V t_337, V from_338, V to_339, V J_340, V[] _rest332) => {
MC[] _mc356 = _mc;
IC[] _ic353 = _ic;
V s_342 = default;
double dir_343 = 0;
V k_344 = default;
V d1_345 = default;
V d2_346 = default;
V T_347 = default;
double bendTo_348 = 0;
double twTo_349 = 0;
V e1_350 = default;
J_340 = (J_340 is var _t351 && Truthy(_t351) ? _t351 : NewObj(0).V);
s_342 = (((V)(Sign((ToNum(to_339) - ToNum(from_338))))) is var _t352 && Truthy(_t352) ? _t352 : ((V)(1D)));
dir_343 = Sign(ToNum(to_339));
k_344 = (GetC(J_340, "k", ref _ic353[43]).IsNullish ? ((V)(1D)) : GetC(J_340, "k", ref _ic353[42]));
d1_345 = (GetC(J_340, "d1", ref _ic353[44]) is var _t354 && Truthy(_t354) ? _t354 : ((V)(170D)));
d2_346 = (GetC(J_340, "d2", ref _ic353[45]) is var _t355 && Truthy(_t355) ? _t355 : ((V)(210D)));
T_347 = GetC(t_337, "t", ref _ic353[46]);
bendTo_348 = ((dir_343 * 4D) * ToNum(k_344));
twTo_349 = ((ToNum(to_339) * 0.36) * ToNum(k_344));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_337, "to", ref _mc356[41], ((V)(110D)), Lit(ref _sh[24], _ln[24], ((V)((dir_343 * 0.9)))), ((V)("o"))), "e", ref _mc356[42], ((V)("blink"))), "to", ref _mc356[43], d1_345, Lit(ref _sh[23], _ln[23], ((V)((ToNum(Add(from_338, to_339)) / 2D))), ((V)((-0.2))), ((V)((ToNum(s_342) * 7D))), ((V)(((-ToNum(s_342)) * 7D)))), ((V)("i"))), "to", ref _mc356[44], d2_346, Lit(ref _sh[22], _ln[22], Add(to_339, ((V)((ToNum(s_342) * 0.08)))), ((V)(0.05)), ((V)(((-ToNum(s_342)) * 3D))), ((V)((ToNum(s_342) * 3D))), ((V)(((dir_343 * 3D) - bendTo_348)))), ((V)("o"))), "to", ref _mc356[45], ((V)(320D)), Lit(ref _sh[21], _ln[21], to_339, ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
e1_350 = GetC(t_337, "t", ref _ic353[47]);
InvokeC(InvokeC(InvokeC(t_337, "at", ref _mc356[46], Add(T_347, ((V)(200D)))), "to", ref _mc356[47], Add(d1_345, d2_346), Lit(ref _sh[26], _ln[26], ((V)((twTo_349 + ((ToNum(s_342) * 0.06) * ToNum(k_344))))), ((V)((bendTo_348 + ((ToNum(s_342) * 1.2) * ToNum(k_344)))))), ((V)("io"))), "to", ref _mc356[48], ((V)(360D)), Lit(ref _sh[25], _ln[25], ((V)(twTo_349)), ((V)(bendTo_348))), ((V)("io")));
return InvokeC(t_337, "at", ref _mc356[49], ((V)(Max(ToNum(e1_350), ToNum(GetC(t_337, "t", ref _ic353[48]))))));
return default;
}, 4, "", true);
shake_22 = Fn((V _arrowThis365, int _argc357, V t_363, V J_364, V _a361, V _a362, V[] _rest358) => {
MC[] _mc437 = _mc;
IC[] _ic372 = _ic;
V env_366 = default;
V P_367 = default;
V a_368 = default;
V lag_369 = default;
V tr_370 = default;
V e_371 = default;
env_366 = (GetC(J_364, "env", ref _ic372[49]) is var _t373 && Truthy(_t373) ? _t373 : Arr(((V)(0.45)), ((V)(0.85)), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.6)), ((V)(0.35)), ((V)(0.15))));
P_367 = (GetC(J_364, "P", ref _ic372[50]) is var _t374 && Truthy(_t374) ? _t374 : ((V)(110D)));
a_368 = GetC(t_363, "t", ref _ic372[51]);
lag_369 = (GetC(J_364, "lag", ref _ic372[52]) is var _t375 && Truthy(_t375) ? _t375 : ((V)((ToNum(P_367) * 0.4))));
tr_370 = Fn((V _arrowThis384, int _argc376, V off_382, V f_383, V _a380, V _a381, V[] _rest377) => {
MC[] _mc385 = _mc;
IC[] _ic396 = _ic;
InvokeC(t_363, "at", ref _mc385[50], Add(a_368, off_382));
InvokeC(env_366, "forEach", ref _mc385[52], Fn((V _arrowThis394, int _argc386, V m_392, V i_393, V _a390, V _a391, V[] _rest387) => {
MC[] _mc395 = _mc;
InvokeC(t_363, "to", ref _mc395[51], P_367, Call(f_383, V.Undef, ((V)(((NumTruthy((ToNum(i_393) % 2D)) ? (-1D) : 1D) * ToNum(m_392))))), ((V)("io")));
return default;
}, 2, "", true));
InvokeC(t_363, "to", ref _mc385[53], P_367, Call(f_383, V.Undef, ((V)(0D))), ((V)("io")));
return GetC(t_363, "t", ref _ic396[53]);
return default;
}, 2, "", true);
e_371 = Call(tr_370, V.Undef, ((V)(0D)), Fn((V _arrowThis404, int _argc397, V s_403, V _a400, V _a401, V _a402, V[] _rest398) => {
IC[] _ic405 = _ic;
return Lit(ref _sh[27], _ln[27], ((V)((ToNum(s_403) * ToNum((GetC(J_364, "head", ref _ic405[54]) is var _t406 && Truthy(_t406) ? _t406 : ((V)(0.38))))))), ((V)((ToNum(s_403) * ToNum((GetC(J_364, "roll", ref _ic405[55]) is var _t407 && Truthy(_t407) ? _t407 : ((V)(4D))))))), ((V)(((-ToNum(s_403)) * ToNum((GetC(J_364, "ear", ref _ic405[56]) is var _t408 && Truthy(_t408) ? _t408 : ((V)(12D))))))), ((V)((ToNum(s_403) * ToNum((GetC(J_364, "ear", ref _ic405[57]) is var _t409 && Truthy(_t409) ? _t409 : ((V)(12D))))))));
}, 1, "", true));
if (Truthy(GetC(J_364, "chest", ref _ic372[58]))) {
e_371 = ((V)(Max(ToNum(e_371), ToNum(Call(tr_370, V.Undef, lag_369, Fn((V _arrowThis417, int _argc410, V s_416, V _a413, V _a414, V _a415, V[] _rest411) => {
IC[] _ic418 = _ic;
return Lit(ref _sh[28], _ln[28], ((V)((ToNum(s_416) * ToNum(GetC(J_364, "chest", ref _ic418[59]))))));
}, 1, "", true))))));
}
if (Truthy(GetC(J_364, "body", ref _ic372[60]))) {
e_371 = ((V)(Max(ToNum(e_371), ToNum(Call(tr_370, V.Undef, ((V)((ToNum(lag_369) * 1.6))), Fn((V _arrowThis426, int _argc419, V s_425, V _a422, V _a423, V _a424, V[] _rest420) => {
IC[] _ic427 = _ic;
return Lit(ref _sh[29], _ln[29], ((V)((ToNum(s_425) * ToNum(GetC(J_364, "body", ref _ic427[61]))))), ((V)(((ToNum(s_425) * ToNum(GetC(J_364, "body", ref _ic427[62]))) * 2.4))));
}, 1, "", true))))));
}
if (Truthy(GetC(J_364, "tail", ref _ic372[63]))) {
e_371 = ((V)(Max(ToNum(e_371), ToNum(Call(tr_370, V.Undef, ((V)((ToNum(lag_369) * 2.2))), Fn((V _arrowThis435, int _argc428, V s_434, V _a431, V _a432, V _a433, V[] _rest429) => {
IC[] _ic436 = _ic;
return Lit(ref _sh[30], _ln[30], ((V)((ToNum(s_434) * ToNum(GetC(J_364, "tail", ref _ic436[64]))))));
}, 1, "", true))))));
}
return InvokeC(t_363, "at", ref _mc437[54], e_371);
return default;
}, 2, "", true);
jelly_23 = Fn((V _arrowThis449, int _argc438, V t_444, V a_445, V n_446, V per_447, V[] _rest439) => {
MC[] _mc453 = _mc;
V ch_448 = default;
ch_448 = (_argc438 > 4 ? _rest439[0] : V.Undef);
ch_448 = (ch_448 is var _t450 && Truthy(_t450) ? _t450 : ((V)("sq")));
{
double i_451 = 0;
i_451 = 0D;
while (true) {
if (!(Lt(((V)(i_451)), n_446))) break;
InvokeC(t_444, "to", ref _mc453[55], ((V)((ToNum(per_447) / 2D))), NewObj(1).PutK(ch_448, ((V)((((NumTruthy((i_451 % 2D)) ? 1D : (-1D)) * ToNum(a_445)) * Pow(0.55, i_451))))).V, ((V)("io")));
i_451++;
}
}
return InvokeC(t_444, "to", ref _mc453[56], ((V)((ToNum(per_447) / 2D))), NewObj(1).PutK(ch_448, ((V)(0D))).V, ((V)("io")));
return default;
}, 5, "", true);
land_24 = Fn((V _arrowThis464, int _argc454, V t_460, V a_461, V n_462, V per_463, V[] _rest455) => {
MC[] _mc468 = _mc;
IC[] _ic467 = _ic;
V q_465 = default;
V e_466 = default;
q_465 = GetC(t_460, "t", ref _ic467[65]);
Call(jelly_23, V.Undef, t_460, a_461, n_462, per_463);
e_466 = GetC(t_460, "t", ref _ic467[66]);
return InvokeC(InvokeC(InvokeC(t_460, "at", ref _mc468[57], q_465), "to", ref _mc468[58], ((V)(Min(320D, (ToNum(e_466) - ToNum(q_465))))), Lit(ref _sh[31], _ln[31], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "at", ref _mc468[59], e_466);
return default;
}, 4, "", true);
CARD_25 = Lit(ref _sh[41], _ln[41], Lit(ref _sh[32], _ln[32], ((V)(0.86)), ((V)(1.2)), ((V)(1.1)), ((V)(1.6)), ((V)(1.3))), Lit(ref _sh[33], _ln[33], ((V)(1.06)), ((V)(1.3)), ((V)(1.15)), ((V)(1D)), ((V)(1D)), ((V)(1.3))), Lit(ref _sh[34], _ln[34], ((V)(0.78)), ((V)(0.9)), ((V)(0.85)), ((V)(1.2))), Lit(ref _sh[35], _ln[35], ((V)(1.18)), ((V)(0.75)), ((V)(0.8)), ((V)(0.8))), Lit(ref _sh[36], _ln[36], ((V)(0.94)), ((V)(1.25)), ((V)(1.1)), ((V)(1.8)), ((V)(1.1))), Lit(ref _sh[37], _ln[37], ((V)(0.86)), ((V)(1.15)), ((V)(0.9)), ((V)(1.4))), Lit(ref _sh[38], _ln[38], ((V)(1.25)), ((V)(0.7)), ((V)(0.9)), ((V)(0.7)), ((V)(1.3))), Lit(ref _sh[39], _ln[39], ((V)(1.2)), ((V)(0.85)), ((V)(0.9)), ((V)(1.3))), Lit(ref _sh[40], _ln[40], ((V)(0.9)), ((V)(1.3)), ((V)(1D)), ((V)(1D))));
GRP_26 = Lit(ref _sh[42], _ln[42], ((V)("b")), ((V)("b")), ((V)("s")), ((V)("s")), ((V)("s")), ((V)("s")), ((V)("w")), ((V)("e")), ((V)("e")), ((V)("c")));
flavor_27 = Fn((V _arrowThis477, int _argc469, V st_475, V c_476, V _a473, V _a474, V[] _rest470) => {
MC[] _mc503 = _mc;
IC[] _ic480 = _ic;
V T_478 = default;
V @out_479 = default;
if (Truthy((((((!(Truthy(st_475)) ? V.True : V.False) is var _t481 && Truthy(_t481) ? _t481 : GetC(st_475, "seq", ref _ic480[67])) is var _t482 && Truthy(_t482) ? _t482 : GetC(st_475, "fx", ref _ic480[68])) is var _t483 && Truthy(_t483) ? _t483 : GetC(st_475, "prop", ref _ic480[69])) is var _t484 && Truthy(_t484) ? _t484 : (!(Truthy(GetC(st_475, "k", ref _ic480[70]))) ? V.True : V.False)))) {
return V.Null;
}
T_478 = (GetC(c_476, "T", ref _ic480[71]) is var _t485 && Truthy(_t485) ? _t485 : ((V)(1D)));
@out_479 = Object_assign(NewObj(0).V, st_475, Lit(ref _sh[43], _ln[43], NewObj(0).V));
{
foreach (V _k486 in ForInKeys(GetC(st_475, "k", ref _ic480[72]))) {
V p_487 = default;
p_487 = _k486;
V a_488 = default;
V r_489 = default;
a_488 = (Truthy(GetK(GRP_26, p_487)) ? (GetK(c_476, GetK(GRP_26, p_487)) is var _t490 && Truthy(_t490) ? _t490 : ((V)(1D))) : ((V)(1D)));
r_489 = (GetK(REST_9, p_487) is var _t491 && Truthy(_t491) ? _t491 : ((V)(0D)));
SetK(GetC(@out_479, "k", ref _ic480[74]), p_487, InvokeC(GetK(GetC(st_475, "k", ref _ic480[73]), p_487), "map", ref _mc503[61], Fn((V _arrowThis499, int _argc492, V q_498, V _a495, V _a496, V _a497, V[] _rest493) => {
MC[] _mc502 = _mc;
V v_500 = default;
V n_501 = default;
v_500 = Add(r_489, ((V)(((ToNum(GetI(q_498, 1)) - ToNum(r_489)) * ToNum(a_488)))));
if (SEqS(p_487, "sq")) {
v_500 = ((V)(Max((-0.26), Min(0.36, ToNum(v_500)))));
}
n_501 = Arr(((V)((ToNum(GetI(q_498, 0)) * ToNum(T_478)))), v_500);
if (Truthy(GetI(q_498, 2))) {
PushC(n_501, ref _mc502[60], GetI(q_498, 2));
}
return n_501;
return default;
}, 1, "", true)));
}
}
if (Truthy(GetC(st_475, "dur", ref _ic480[75]))) {
SetC(@out_479, "dur", ((V)((ToNum(GetC(st_475, "dur", ref _ic480[76])) * ToNum(T_478)))), ref _ic480[77]);
}
if (Truthy(GetC(st_475, "loop", ref _ic480[78]))) {
SetC(@out_479, "loop", ((V)((ToNum(GetC(st_475, "loop", ref _ic480[79])) * ToNum(T_478)))), ref _ic480[80]);
}
if (Truthy(GetC(st_475, "ev", ref _ic480[81]))) {
SetC(@out_479, "ev", InvokeC(GetC(st_475, "ev", ref _ic480[82]), "map", ref _mc503[64], Fn((V _arrowThis511, int _argc504, V e_510, V _a507, V _a508, V _a509, V[] _rest505) => {
MC[] _mc512 = _mc;
return InvokeC(Arr(((V)((ToNum(GetI(e_510, 0)) * ToNum(T_478))))), "concat", ref _mc512[63], InvokeC(e_510, "slice", ref _mc512[62], ((V)(1D))));
}, 1, "", true)), ref _ic480[83]);
}
if (Truthy(GetC(st_475, "emit", ref _ic480[84]))) {
SetC(@out_479, "emit", InvokeC(GetC(st_475, "emit", ref _ic480[85]), "map", ref _mc503[67], Fn((V _arrowThis520, int _argc513, V m_519, V _a516, V _a517, V _a518, V[] _rest514) => {
MC[] _mc521 = _mc;
return InvokeC(Arr(((V)((ToNum(GetI(m_519, 0)) * ToNum(T_478)))), ((V)((ToNum(GetI(m_519, 1)) * ToNum(T_478)))), ((V)((ToNum(GetI(m_519, 2)) * ToNum(T_478))))), "concat", ref _mc521[66], InvokeC(m_519, "slice", ref _mc521[65], ((V)(3D))));
}, 1, "", true)), ref _ic480[86]);
}
return @out_479;
return default;
}, 2, "", true);
SHARED_28 = Arr(((V)("idle")), ((V)("look")), ((V)("squish")), ((V)("spin")), ((V)("hop")), ((V)("idle_yawn")), ((V)("idle_waveL")), ((V)("idle_waveR")), ((V)("cry")), ((V)("sob")), ((V)("sleep")), ((V)("poke_head")), ((V)("poke_earL")), ((V)("poke_earR")), ((V)("poke_nose")), ((V)("poke_cheekL")), ((V)("poke_cheekR")), ((V)("poke_eyeL")), ((V)("poke_eyeR")), ((V)("poke_belly")), ((V)("poke_sideL")), ((V)("poke_sideR")), ((V)("poke_footL")), ((V)("poke_footR")), ((V)("poke_tail")));
MOVES_29 = NewObj(0).V;
SetC(MOVES_29, "mittens", Lit(ref _sh[55], _ln[55], Arr(Call(Fn((V _arrowThis528, int _argc522, V _a524, V _a525, V _a526, V _a527, V[] _rest523) => {
MC[] _mc533 = _mc;
V t_529 = default;
V R1_530 = default;
V R2_531 = default;
V R3_532 = default;
t_529 = Call(TL_12, V.Undef);
R1_530 = Call(hand_14, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-15D))));
R2_531 = Call(hand_14, V.Undef, ((V)(1D)), ((V)(7D)), ((V)((-27D))));
R3_532 = Call(hand_14, V.Undef, ((V)(1D)), ((V)((-1D))), ((V)((-33D))));
InvokeC(InvokeC(t_529, "to", ref _mc533[68], ((V)(320D)), Call(o_16, V.Undef, R1_530, Lit(ref _sh[44], _ln[44], ((V)(20D)), ((V)((-0.12))), ((V)(4D)), ((V)(0.4)))), ((V)("io"))), "e", ref _mc533[69], ((V)("blink")));
Invoke(t_529, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[45], _ln[45], ((V)(0.9)), ((V)(0.15)), ((V)((-0.16))), ((V)(0.015))), Lit(ref _sh[46], _ln[46], ((V)(0.1)), ((V)(0D)), ((V)((-0.1))), ((V)(0D))), ((V)("io")));
InvokeC(t_529, "to", ref _mc533[70], ((V)(160D)), Lit(ref _sh[47], _ln[47], ((V)(0D)), ((V)(0.9))), ((V)("io")));
{
double i_534 = 0;
i_534 = 0D;
while (true) {
if (!((i_534 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_529, "to", ref _mc533[71], ((V)(260D)), Call(o_16, V.Undef, R2_531, Lit(ref _sh[50], _ln[50], ((V)(9D)), ((V)((-0.18))), ((V)(10D)))), ((V)("io"))), "to", ref _mc533[72], ((V)(260D)), Call(o_16, V.Undef, R3_532, Lit(ref _sh[49], _ln[49], ((V)(12D)), ((V)(18D)), ((V)(0.02)))), ((V)("o"))), "to", ref _mc533[73], ((V)(240D)), Call(o_16, V.Undef, R1_530, Lit(ref _sh[48], _ln[48], ((V)(5D)), ((V)(2D)), ((V)(0D)))), ((V)("io")));
i_534++;
}
}
InvokeC(t_529, "to", ref _mc533[74], ((V)(240D)), Call(o_16, V.Undef, NOHANDS_17, Lit(ref _sh[51], _ln[51], ((V)(0D)), ((V)((-0.05))), ((V)(0D)), ((V)(0.9)))), ((V)("io")));
Call(shake_22, V.Undef, t_529, Lit(ref _sh[52], _ln[52], ((V)(85D)), Arr(((V)(0.6)), ((V)(1D)), ((V)(0.85)), ((V)(0.55)), ((V)(0.25))), ((V)(0.36)), ((V)(4D)), ((V)(13D)), ((V)(0.08))));
InvokeC(InvokeC(InvokeC(InvokeC(t_529, "to", ref _mc533[75], ((V)(160D)), Lit(ref _sh[54], _ln[54], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc533[76], ((V)(200D)), Lit(ref _sh[53], _ln[53], ((V)(1D)), ((V)(0.8))), ((V)("io"))), "wait", ref _mc533[77], ((V)(450D))), "rest", ref _mc533[78], ((V)(420D)));
return InvokeC(t_529, "done", ref _mc533[79]);
return default;
}, 0, "", true), V.Undef), ((V)("Face wash")), ((V)("Licks a paw three times and wipes it over his ear (head leaning into it), then a quick cat head shake that dies away.")))), ref _ic215[87]);
SetC(MOVES_29, "biscuit", Lit(ref _sh[132], _ln[132], Arr(Call(Fn((V _arrowThis542, int _argc536, V _a538, V _a539, V _a540, V _a541, V[] _rest537) => {
MC[] _mc560 = _mc;
IC[] _ic566 = _ic;
V t_543 = default;
double B_544 = 0;
V snap_545 = default;
V a_546 = default;
V b_547 = default;
t_543 = Call(TL_12, V.Undef, Lit(ref _sh[56], _ln[56], ((V)(0.5))));
B_544 = 500D;
snap_545 = Fn((V _arrowThis557, int _argc548, V v_554, V over_555, V len_556, V _a553, V[] _rest549) => {
MC[] _mc558 = _mc;
InvokeC(InvokeC(t_543, "to", ref _mc558[80], ((V)(90D)), over_555, ((V)("o"))), "to", ref _mc558[81], ((V)(80D)), v_554, ((V)("io")));
return InvokeC(t_543, "wait", ref _mc558[82], ((V)((ToNum((len_556 is var _t559 && Truthy(_t559) ? _t559 : ((V)(B_544)))) - 170D))));
return default;
}, 3, "", true);
InvokeC(InvokeC(t_543, "e", ref _mc560[83], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc560[84], ((V)(60D)), Lit(ref _sh[57], _ln[57], ((V)(0.7))), ((V)("o")));
Call(snap_545, V.Undef, Lit(ref _sh[58], _ln[58], ((V)(88D)), ((V)(0.32)), ((V)(0D)), ((V)(14D)), ((V)((-2D)))), Lit(ref _sh[59], _ln[59], ((V)(97D)), ((V)(0.38)), ((V)(0.05)), ((V)(18D)), ((V)((-3D)))), ((V)((B_544 - 60D))));
InvokeC(t_543, "to", ref _mc560[85], ((V)(60D)), Lit(ref _sh[60], _ln[60], ((V)((-0.7)))), ((V)("o")));
Call(snap_545, V.Undef, Lit(ref _sh[61], _ln[61], ((V)(88D)), ((V)((-0.32))), ((V)(0D)), ((V)((-14D))), ((V)(2D))), Lit(ref _sh[62], _ln[62], ((V)(97D)), ((V)((-0.38))), ((V)(0.05)), ((V)((-18D))), ((V)(3D))), ((V)((B_544 - 60D))));
InvokeC(t_543, "to", ref _mc560[86], ((V)(60D)), Lit(ref _sh[63], _ln[63], ((V)(0D))), ((V)("o")));
Call(snap_545, V.Undef, Lit(ref _sh[64], _ln[64], ((V)(0D)), ((V)(9D)), ((V)(14D)), ((V)(0D))), Lit(ref _sh[65], _ln[65], ((V)(0.05)), ((V)(11D)), ((V)(18D)), ((V)(0.04))), ((V)((B_544 - 60D))));
Call(snap_545, V.Undef, Lit(ref _sh[66], _ln[66], ((V)((-9D))), ((V)((-14D))), ((V)(0D))), Lit(ref _sh[67], _ln[67], ((V)((-11D))), ((V)((-18D))), ((V)(0.04))));
Call(snap_545, V.Undef, Lit(ref _sh[68], _ln[68], ((V)(150D)), ((V)(0D)), ((V)(2D)), ((V)(0D)), ((V)(14D)), ((V)(0D))), Lit(ref _sh[69], _ln[69], ((V)(158D)), ((V)((-6D))), ((V)(2.6)), ((V)(1D)), ((V)(18D)), ((V)(0.05))));
Call(snap_545, V.Undef, Lit(ref _sh[70], _ln[70], ((V)(0D)), ((V)(150D)), ((V)((-2D))), ((V)((-14D))), ((V)(0D))), Lit(ref _sh[71], _ln[71], ((V)((-6D))), ((V)(158D)), ((V)((-2.6))), ((V)((-18D))), ((V)(0.05))));
Call(snap_545, V.Undef, Lit(ref _sh[72], _ln[72], ((V)(62D)), ((V)(62D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[73], _ln[73], ((V)(68D)), ((V)(68D)), ((V)(0.4)), ((V)(4D)), ((V)(0.06))));
Call(snap_545, V.Undef, Lit(ref _sh[74], _ln[74], ((V)(122D)), ((V)(28D)), ((V)(0D))), Lit(ref _sh[75], _ln[75], ((V)(128D)), ((V)(22D)), ((V)(0.05))));
InvokeC(t_543, "e", ref _mc560[87], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_561 = 0;
i_561 = 0D;
while (true) {
if (!((i_561 < 4D))) break;
double d_563 = 0;
V k_564 = default;
V j_565 = default;
d_563 = (NumTruthy((i_561 % 2D)) ? 1D : (-1D));
k_564 = Call(S_13, V.Undef, ((V)(d_563)));
j_565 = Call(S_13, V.Undef, ((V)((-d_563))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_543, "to", ref _mc560[88], ((V)(90D)), NewObj(9).PutK(GetC(k_564, "foot", ref _ic566[90]), ((V)(4.5))).PutK(GetC(j_565, "foot", ref _ic566[91]), ((V)(0D))).PutK(GetC(k_564, "arm", ref _ic566[92]), ((V)((-14D)))).PutK(GetC(j_565, "arm", ref _ic566[93]), ((V)(46D))).Put("turn", ((V)((d_563 * 0.12)))).Put("sq", ((V)((-0.03)))).Put("lift", ((V)(1D))).Put("x", ((V)((d_563 * 0.8)))).Put("wag", ((V)((d_563 * 12D)))).V, ((V)("o"))), "to", ref _mc560[89], ((V)(80D)), NewObj(2).PutK(GetC(k_564, "foot", ref _ic566[89]), ((V)(3.6))).Put("sq", ((V)((-0.01)))).V, ((V)("io"))), "wait", ref _mc560[90], ((V)(80D))), "to", ref _mc560[91], ((V)(90D)), NewObj(3).PutK(GetC(k_564, "foot", ref _ic566[88]), ((V)(0D))).Put("sq", ((V)(0.07))).Put("lift", ((V)(0D))).V, ((V)("i"))), "to", ref _mc560[92], ((V)(80D)), Lit(ref _sh[76], _ln[76], ((V)(0.02))), ((V)("io"))), "wait", ref _mc560[93], ((V)(80D)));
i_561++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(t_543, "to", ref _mc560[94], ((V)(120D)), Lit(ref _sh[80], _ln[80], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(30D)), ((V)(0D))), ((V)("io"))), "to", ref _mc560[95], ((V)(700D)), Lit(ref _sh[79], _ln[79], ((V)(0.17)), ((V)((-0.38))), ((V)((-8D))), ((V)((-8D))), ((V)(4D)), ((V)(4D)), ((V)(0.8)), ((V)(0D)), ((V)(0.6)), ((V)(6D))), ((V)("i"))), "to", ref _mc560[96], ((V)(90D)), Lit(ref _sh[78], _ln[78], ((V)(0.21))), ((V)("o"))), "to", ref _mc560[97], ((V)(90D)), Lit(ref _sh[77], _ln[77], ((V)(0.19))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_543, "e", ref _mc560[98], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(4D))), "to", ref _mc560[99], ((V)(70D)), Lit(ref _sh[84], _ln[84], ((V)(0D)), ((V)(1D)), ((V)((-0.2)))), ((V)("o"))), "to", ref _mc560[100], ((V)(160D)), Lit(ref _sh[83], _ln[83], ((V)((-0.09))), ((V)(5D)), ((V)(0.12)), ((V)(40D)), ((V)(40D)), ((V)((-8D))), ((V)((-8D))), ((V)(0D))), ((V)("o"))), "to", ref _mc560[101], ((V)(170D)), Lit(ref _sh[82], _ln[82], ((V)(0.1)), ((V)(0D)), ((V)((-0.02)))), ((V)("i"))), "to", ref _mc560[102], ((V)(100D)), Lit(ref _sh[81], _ln[81], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_543, "to", ref _mc560[103], ((V)(200D)), Lit(ref _sh[85], _ln[85], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.9)), ((V)(0.35)), ((V)(10D)), ((V)(10D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "e", ref _mc560[104], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))), "wait", ref _mc560[105], ((V)(300D)));
a_546 = GetC(t_543, "t", ref _ic566[94]);
Invoke(t_543, "osc", ((V)(1500D)), ((V)(3D)), Lit(ref _sh[86], _ln[86], ((V)(6D)), ((V)(1.6)), ((V)(3D)), ((V)((-3D)))), Lit(ref _sh[87], _ln[87], ((V)((-6D))), ((V)((-1.6))), ((V)((-3D))), ((V)(3D))), ((V)("io")));
b_547 = GetC(t_543, "t", ref _ic566[95]);
InvokeC(Invoke(InvokeC(t_543, "at", ref _mc560[106], ((V)((ToNum(a_546) - 300D)))), "osc", ((V)(1800D)), ((V)(6D)), Lit(ref _sh[88], _ln[88], ((V)(32D))), Lit(ref _sh[89], _ln[89], ((V)((-32D)))), ((V)("io"))), "at", ref _mc560[107], b_547);
InvokeC(InvokeC(t_543, "to", ref _mc560[108], ((V)(350D)), Lit(ref _sh[91], _ln[91], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.04))), ((V)("io"))), "to", ref _mc560[109], ((V)(150D)), Lit(ref _sh[90], _ln[90], ((V)(0D))), ((V)("io")));
return InvokeC(t_543, "loop", ref _mc560[110], Lit(ref _sh[92], _ln[92], ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Biscuit Bot")), ((V)("Robot head ticks, pop-lock arms and a stiff march while his floppy ears and tail keep swinging; powers down, reboots, and breaks into a happy puppy wiggle."))), Arr(Call(Fn((V _arrowThis573, int _argc567, V _a569, V _a570, V _a571, V _a572, V[] _rest568) => {
MC[] _mc578 = _mc;
IC[] _ic577 = _ic;
V t_574 = default;
V a_575 = default;
V b_576 = default;
t_574 = Call(TL_12, V.Undef, Lit(ref _sh[93], _ln[93], ((V)(1D)), ((V)(1D)), ((V)(0.4)), ((V)(0.75))));
Call(jump_18, V.Undef, t_574, Lit(ref _sh[94], _ln[94], ((V)(9D)), ((V)(150D)), ((V)(220D)), ((V)(0.16)), ((V)(30D))));
a_575 = GetC(t_574, "t", ref _ic577[96]);
InvokeC(Invoke(t_574, "osc", ((V)(900D)), ((V)(2D)), Lit(ref _sh[96], _ln[96], ((V)(7D)), ((V)(2D)), ((V)(3D)), ((V)((-3D)))), Lit(ref _sh[97], _ln[97], ((V)((-7D))), ((V)((-2D))), ((V)((-3D))), ((V)(3D))), ((V)("io"))), "to", ref _mc578[111], ((V)(250D)), Lit(ref _sh[95], _ln[95], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
b_576 = GetC(t_574, "t", ref _ic577[97]);
InvokeC(t_574, "at", ref _mc578[112], ((V)(0D)));
Call(swing_20, V.Undef, t_574, b_576, ((V)(15D)), Lit(ref _sh[98], _ln[98], ((V)(34D))));
InvokeC(InvokeC(t_574, "at", ref _mc578[113], b_576), "e", ref _mc578[114], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
return Object_assign(InvokeC(t_574, "loop", ref _mc578[115]), Lit(ref _sh[99], _ln[99], ((V)((ToNum(b_576) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Tongue out, a bouncy hop, then a whole-body wiggle with his tail going non-stop."))), Arr(Call(Fn((V _arrowThis585, int _argc579, V _a581, V _a582, V _a583, V _a584, V[] _rest580) => {
MC[] _mc588 = _mc;
IC[] _ic589 = _ic;
V t_586 = default;
V a_587 = default;
t_586 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_586, "wait", ref _mc588[116], ((V)(150D))), "to", ref _mc588[117], ((V)(80D)), Lit(ref _sh[100], _ln[100], ((V)(0.1)), ((V)(1D)), ((V)((-14D))), ((V)((-14D))), ((V)(0.5)), ((V)(0.7))), ((V)("o")));
Call(jump_18, V.Undef, t_586, Lit(ref _sh[103], _ln[103], ((V)(7D)), ((V)(60D)), ((V)(200D)), ((V)(0.08)), ((V)(34D)), ((V)((-6D))), Lit(ref _sh[101], _ln[101], ((V)((-3D)))), Lit(ref _sh[102], _ln[102], ((V)((-1D))))));
InvokeC(InvokeC(InvokeC(t_586, "wait", ref _mc588[118], ((V)(250D))), "e", ref _mc588[119], ((V)("blink"))), "to", ref _mc588[120], ((V)(500D)), Lit(ref _sh[104], _ln[104], ((V)(0.3)), ((V)((-6D))), ((V)((-6D))), ((V)(0.15)), ((V)(0.85))), ((V)("io")));
InvokeC(InvokeC(t_586, "to", ref _mc588[121], ((V)(420D)), Lit(ref _sh[105], _ln[105], ((V)(15D)), ((V)(0.05)), ((V)(3D)), ((V)((-5D))), ((V)((-0.1)))), ((V)("io"))), "wait", ref _mc588[122], ((V)(500D)));
InvokeC(InvokeC(t_586, "to", ref _mc588[123], ((V)(480D)), Lit(ref _sh[106], _ln[106], ((V)((-14D))), ((V)((-5D))), ((V)(3D)), ((V)((-0.3)))), ((V)("io"))), "wait", ref _mc588[124], ((V)(420D)));
InvokeC(InvokeC(t_586, "e", ref _mc588[125], ((V)("blink"))), "to", ref _mc588[126], ((V)(380D)), Lit(ref _sh[107], _ln[107], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.35)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.7))), ((V)("io")));
a_587 = GetC(t_586, "t", ref _ic589[98]);
Invoke(t_586, "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[108], _ln[108], ((V)(26D))), Lit(ref _sh[109], _ln[109], ((V)((-26D)))), ((V)("io")));
InvokeC(InvokeC(t_586, "at", ref _mc588[127], a_587), "to", ref _mc588[128], ((V)(1200D)), Lit(ref _sh[110], _ln[110], ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_586, "rest", ref _mc588[129], ((V)(450D))), "done", ref _mc588[130], Lit(ref _sh[111], _ln[111], ((V)(0.5))));
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Ears jump up and he hops back, then does the puppy head tilt one way and the other, decides it is fine and wags."))), Arr(Call(Fn((V _arrowThis596, int _argc590, V _a592, V _a593, V _a594, V _a595, V[] _rest591) => {
MC[] _mc598 = _mc;
V t_597 = default;
t_597 = Call(TL_12, V.Undef);
Call(look_21, V.Undef, t_597, ((V)(0D)), ((V)(0.8)), Lit(ref _sh[112], _ln[112], ((V)(1.2))));
InvokeC(t_597, "wait", ref _mc598[131], ((V)(150D)));
InvokeC(InvokeC(t_597, "to", ref _mc598[132], ((V)(140D)), Lit(ref _sh[113], _ln[113], ((V)(0.1)), ((V)(0.6))), ((V)("io"))), "e", ref _mc598[133], ((V)("emit")), ((V)("dust")), ((V)("footL")), ((V)(2D)));
InvokeC(InvokeC(t_597, "to", ref _mc598[134], ((V)(900D)), Lit(ref _sh[115], _ln[115], ((V)(360D)), ((V)(3D)), ((V)(6D)), ((V)(0.4)), ((V)(0.2)), ((V)(2D)), ((V)(1.5)), ((V)(0.8)), ((V)(0.35)), ((V)((-0.02)))), ((V)("io"))), "to", ref _mc598[135], ((V)(1D)), Lit(ref _sh[114], _ln[114], ((V)(0D))), ((V)("l")));
InvokeC(t_597, "to", ref _mc598[136], ((V)(220D)), Lit(ref _sh[116], _ln[116], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.06)), ((V)(0.8)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(Invoke(t_597, "osc", ((V)(900D)), ((V)(2D)), Lit(ref _sh[118], _ln[118], ((V)(8D)), ((V)(1.2))), Lit(ref _sh[119], _ln[119], ((V)((-8D))), ((V)((-1.2)))), ((V)("io"))), "to", ref _mc598[137], ((V)(260D)), Lit(ref _sh[117], _ln[117], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "e", ref _mc598[138], ((V)("blink2")));
return InvokeC(InvokeC(InvokeC(t_597, "wait", ref _mc598[139], ((V)(300D))), "rest", ref _mc598[140], ((V)(420D))), "done", ref _mc598[141]);
return default;
}, 0, "", true), V.Undef), ((V)("Chases his tail")), ((V)("Spots his tail, spins round after it, gets dizzy (crossed eyes, wobbly head) and pants happily."))), Arr(Call(Fn((V _arrowThis605, int _argc599, V _a601, V _a602, V _a603, V _a604, V[] _rest600) => {
MC[] _mc608 = _mc;
IC[] _ic609 = _ic;
V t_606 = default;
V a_607 = default;
t_606 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_606, "to", ref _mc608[142], ((V)(150D)), Lit(ref _sh[121], _ln[121], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc608[143], ((V)(330D)), Lit(ref _sh[120], _ln[120], ((V)(0.38)), ((V)(0.9)), ((V)(0.8)), ((V)(0.3)), ((V)(18D)), ((V)(18D)), ((V)(5D)), ((V)(5D))), ((V)("io")));
a_607 = GetC(t_606, "t", ref _ic609[99]);
InvokeC(t_606, "wait", ref _mc608[144], ((V)(420D)));
InvokeC(Invoke(InvokeC(t_606, "at", ref _mc608[145], ((V)((ToNum(a_607) - 200D)))), "osc", ((V)(640D)), ((V)(4D)), Lit(ref _sh[122], _ln[122], ((V)(30D))), Lit(ref _sh[123], _ln[123], ((V)((-30D)))), ((V)("io"))), "at", ref _mc608[146], Add(a_607, ((V)(420D))));
InvokeC(InvokeC(InvokeC(InvokeC(t_606, "to", ref _mc608[147], ((V)(130D)), Lit(ref _sh[127], _ln[127], ((V)((-0.18))), ((V)((-6D))), ((V)((-6D))), ((V)((-4D))), ((V)((-4D))), ((V)(0D)), ((V)(1D)), ((V)(0.45))), ((V)("o"))), "to", ref _mc608[148], ((V)(150D)), Lit(ref _sh[126], _ln[126], ((V)(0.08))), ((V)("io"))), "to", ref _mc608[149], ((V)(160D)), Lit(ref _sh[125], _ln[125], ((V)((-0.03))), ((V)(0.3))), ((V)("io"))), "to", ref _mc608[150], ((V)(180D)), Lit(ref _sh[124], _ln[124], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Object_assign(InvokeC(t_606, "loop", ref _mc608[151]), Lit(ref _sh[128], _ln[128], ((V)((ToNum(GetC(t_606, "t", ref _ic609[100])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed flat with his tongue out and tail wagging, springs back with a big ear flop."))), Lit(ref _sh[129], _ln[129], ((V)(0.75)), ((V)(0.25))), Lit(ref _sh[131], _ln[131], ((V)(1100D)), Lit(ref _sh[130], _ln[130], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(3.5)), ((V)("o"))), Arr(((V)(280D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-14D))), ((V)("o"))), Arr(((V)(320D)), ((V)(10D)), ((V)("io"))), Arr(((V)(520D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(720D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-14D))), ((V)("o"))), Arr(((V)(320D)), ((V)(10D)), ((V)("io"))), Arr(((V)(520D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(720D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(130D)), ((V)(30D))), Arr(((V)(260D)), ((V)((-30D)))), Arr(((V)(390D)), ((V)(30D))), Arr(((V)(520D)), ((V)((-30D)))), Arr(((V)(650D)), ((V)(20D))), Arr(((V)(800D)), ((V)(0D)))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(700D)), ((V)(0.6))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(1D)), ((V)("o"))), Arr(((V)(800D)), ((V)(1D))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("heart")), ((V)("head")), ((V)(1D)))))), ref _ic215[101]);
SetC(MOVES_29, "truffle", Lit(ref _sh[189], _ln[189], Arr(Call(Fn((V _arrowThis616, int _argc610, V _a612, V _a613, V _a614, V _a615, V[] _rest611) => {
MC[] _mc620 = _mc;
IC[] _ic621 = _ic;
V t_617 = default;
double B_618 = 0;
V a_619 = default;
t_617 = Call(TL_12, V.Undef, Lit(ref _sh[133], _ln[133], ((V)(0.9)), ((V)(1D))));
B_618 = 500D;
InvokeC(t_617, "e", ref _mc620[152], ((V)("emit")), ((V)("note")), ((V)("head")));
a_619 = GetC(t_617, "t", ref _ic621[102]);
Call(swing_20, V.Undef, t_617, ((V)((4D * B_618))), ((V)(7D)), Lit(ref _sh[134], _ln[134], ((V)(5D)), ((V)(1.4)), ((V)(2.5)), ((V)(18D)), ((V)((-2.5)))));
Invoke(InvokeC(t_617, "at", ref _mc620[153], a_619), "osc", ((V)((4D * B_618))), ((V)(4D)), Lit(ref _sh[135], _ln[135], ((V)((-0.14))), ((V)(0.06))), Lit(ref _sh[136], _ln[136], ((V)(0.05)), ((V)((-0.02)))), ((V)("io")));
InvokeC(t_617, "to", ref _mc620[154], ((V)(200D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(9D)), ((V)(1D))), Lit(ref _sh[137], _ln[137], ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
{
double i_622 = 0;
i_622 = 0D;
while (true) {
if (!((i_622 < 3D))) break;
double d_624 = 0;
d_624 = (NumTruthy((i_622 % 2D)) ? 1D : (-1D));
InvokeC(InvokeC(InvokeC(t_617, "to", ref _mc620[155], ((V)(140D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(d_624)), ((V)(9D)), ((V)((-1D)))), Call(hand_14, V.Undef, ((V)((-d_624))), ((V)(9D)), ((V)(2D))), Lit(ref _sh[140], _ln[140], ((V)(0.15)), ((V)(0D)))), ((V)("i"))), "to", ref _mc620[156], ((V)(170D)), Lit(ref _sh[139], _ln[139], ((V)((-0.06))), ((V)(2.5))), ((V)("o"))), "to", ref _mc620[157], ((V)(190D)), Lit(ref _sh[138], _ln[138], ((V)(0.02)), ((V)(0D))), ((V)("i")));
i_622++;
}
}
InvokeC(InvokeC(InvokeC(t_617, "e", ref _mc620[158], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc620[159], ((V)(140D)), Call(o_16, V.Undef, NOHANDS_17, Lit(ref _sh[142], _ln[142], ((V)(0.6)), ((V)(0.8)), ((V)(0.2)), ((V)((-0.04))))), ((V)("o"))), "to", ref _mc620[160], ((V)(200D)), Lit(ref _sh[141], _ln[141], ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
a_619 = GetC(t_617, "t", ref _ic621[103]);
InvokeC(InvokeC(InvokeC(InvokeC(t_617, "to", ref _mc620[161], ((V)(500D)), Lit(ref _sh[145], _ln[145], ((V)(180D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc620[162], ((V)(1000D))), "to", ref _mc620[163], ((V)(500D)), Lit(ref _sh[144], _ln[144], ((V)(360D)), ((V)(0D))), ((V)("io"))), "to", ref _mc620[164], ((V)(1D)), Lit(ref _sh[143], _ln[143], ((V)(0D))), ((V)("l")));
InvokeC(t_617, "at", ref _mc620[165], a_619);
Call(steps_19, V.Undef, t_617, ((V)(500D)), ((V)(2D)), ((V)(2.5)));
Call(swing_20, V.Undef, t_617, ((V)(1000D)), ((V)(4D)), Lit(ref _sh[146], _ln[146], ((V)(6D)), ((V)(1.6)), ((V)(26D)), ((V)(0.4))));
Call(steps_19, V.Undef, t_617, ((V)(500D)), ((V)(2D)), ((V)(2.5)));
InvokeC(t_617, "at", ref _mc620[166], Add(a_619, ((V)(2001D))));
InvokeC(t_617, "e", ref _mc620[167], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_625 = 0;
i_625 = 0D;
while (true) {
if (!((i_625 < 4D))) break;
double d_627 = 0;
V k_628 = default;
d_627 = (NumTruthy((i_625 % 2D)) ? 1D : (-1D));
k_628 = Call(S_13, V.Undef, ((V)(d_627)));
InvokeC(InvokeC(InvokeC(InvokeC(t_617, "to", ref _mc620[168], ((V)(200D)), NewObj(5).Put("bend", ((V)(((-d_627) * 3.5)))).Put("x", ((V)(((-d_627) * 1.2)))).Put("htilt", ((V)((d_627 * 2D)))).PutK(GetC(k_628, "foot", ref _ic621[106]), ((V)(4D))).Put("sq", ((V)((-0.02)))).V, ((V)("o"))), "to", ref _mc620[169], ((V)(120D)), NewObj(3).PutK(GetC(k_628, "foot", ref _ic621[105]), ((V)(0D))).Put("sq", ((V)(0.1))).Put("bend", ((V)(((-d_627) * 1.5)))).V, ((V)("i"))), "e", ref _mc620[170], ((V)("emit")), ((V)("dust")), GetC(k_628, "foot", ref _ic621[104]), ((V)(3D))), "to", ref _mc620[171], ((V)(180D)), Lit(ref _sh[147], _ln[147], ((V)(0D))), ((V)("io")));
i_625++;
}
}
InvokeC(t_617, "to", ref _mc620[172], ((V)(200D)), Lit(ref _sh[148], _ln[148], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_18, V.Undef, t_617, Lit(ref _sh[151], _ln[151], ((V)(9D)), ((V)(220D)), ((V)(280D)), ((V)(0.22)), ((V)(45D)), (true ? V.True : V.False), Lit(ref _sh[149], _ln[149], ((V)(0.55)), ((V)(0.8)), ((V)(1D))), Lit(ref _sh[150], _ln[150], ((V)(0.2))), Arr(Arr(((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(4D))), Arr(((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))))));
InvokeC(Call(land_24, V.Undef, t_617, ((V)(0.1)), ((V)(3D)), ((V)(260D))), "to", ref _mc620[173], ((V)(160D)), Lit(ref _sh[152], _ln[152], ((V)(0D)), ((V)(1D))), ((V)("io")));
return InvokeC(t_617, "loop", ref _mc620[174], Lit(ref _sh[153], _ln[153], ((V)(0.7))));
return default;
}, 0, "", true), V.Undef), ((V)("Piggy Wiggle")), ((V)("Butt wiggle with snout bops, belly bounces with belly pats, an oink, turns round to wiggle his curly tail at you, mud stomps, and a big happy oink hop."))), Arr(Call(Fn((V _arrowThis635, int _argc629, V _a631, V _a632, V _a633, V _a634, V[] _rest630) => {
MC[] _mc639 = _mc;
IC[] _ic638 = _ic;
V t_636 = default;
V L_637 = default;
t_636 = Call(TL_12, V.Undef, Lit(ref _sh[154], _ln[154], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
Call(jump_18, V.Undef, t_636, Lit(ref _sh[155], _ln[155], ((V)(7D)), ((V)(200D)), ((V)(240D)), ((V)(0.2)), ((V)(36D)), (true ? V.True : V.False)));
Call(land_24, V.Undef, t_636, ((V)(0.08)), ((V)(2D)), ((V)(240D)));
Call(jump_18, V.Undef, t_636, Lit(ref _sh[158], _ln[158], ((V)(8D)), ((V)(180D)), ((V)(250D)), ((V)(0.22)), ((V)(44D)), (true ? V.True : V.False), Lit(ref _sh[156], _ln[156], ((V)(0.6))), Lit(ref _sh[157], _ln[157], ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))))));
Call(land_24, V.Undef, t_636, ((V)(0.09)), ((V)(3D)), ((V)(240D)));
L_637 = GetC(t_636, "t", ref _ic638[107]);
InvokeC(t_636, "at", ref _mc639[175], ((V)(0D)));
Call(swing_20, V.Undef, t_636, L_637, ((V)(11D)), Lit(ref _sh[159], _ln[159], ((V)(20D))));
InvokeC(t_636, "at", ref _mc639[176], L_637);
return Object_assign(InvokeC(t_636, "loop", ref _mc639[177]), Lit(ref _sh[160], _ln[160], ((V)((ToNum(L_637) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Two heavy happy hops, his round body jiggling after each landing, curly tail spinning, hearts."))), Arr(Call(Fn((V _arrowThis646, int _argc640, V _a642, V _a643, V _a644, V _a645, V[] _rest641) => {
MC[] _mc649 = _mc;
IC[] _ic650 = _ic;
V t_647 = default;
V a_648 = default;
t_647 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_647, "wait", ref _mc649[178], ((V)(150D))), "to", ref _mc649[179], ((V)(80D)), Lit(ref _sh[161], _ln[161], ((V)(0.12)), ((V)(1D)), ((V)((-12D))), ((V)((-12D))), ((V)(0.4))), ((V)("o")));
Call(jump_18, V.Undef, t_647, Lit(ref _sh[164], _ln[164], ((V)(6D)), ((V)(60D)), ((V)(210D)), ((V)(0.1)), ((V)(30D)), ((V)((-5D))), (true ? V.True : V.False), Lit(ref _sh[162], _ln[162], ((V)((-2.5)))), Lit(ref _sh[163], _ln[163], ((V)((-1D))))));
Call(land_24, V.Undef, t_647, ((V)(0.08)), ((V)(2D)), ((V)(220D)));
Invoke(t_647, "osc", ((V)(360D)), ((V)(2D)), Lit(ref _sh[165], _ln[165], ((V)(0.05)), ((V)(0.1)), ((V)(0.8))), Lit(ref _sh[166], _ln[166], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("o")));
InvokeC(t_647, "to", ref _mc649[180], ((V)(420D)), Lit(ref _sh[167], _ln[167], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.4)), ((V)((-0.18))), ((V)(0.4))), ((V)("io")));
a_648 = GetC(t_647, "t", ref _ic650[108]);
Invoke(t_647, "osc", ((V)(1200D)), ((V)(5D)), Lit(ref _sh[168], _ln[168], ((V)(0.02)), ((V)((-0.22)))), Lit(ref _sh[169], _ln[169], ((V)(0D)), ((V)((-0.16)))), ((V)("io")));
InvokeC(InvokeC(t_647, "at", ref _mc649[181], a_648), "to", ref _mc649[182], ((V)(1200D)), Lit(ref _sh[170], _ln[170], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_647, "to", ref _mc649[183], ((V)(300D)), Lit(ref _sh[171], _ln[171], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc649[184], ((V)(300D)));
return InvokeC(InvokeC(t_647, "rest", ref _mc649[185], ((V)(450D))), "done", ref _mc649[186]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Ears up, a heavy little hop back that wobbles his belly, two snorts, then sniffs his way back nose-first."))), Arr(Call(Fn((V _arrowThis657, int _argc651, V _a653, V _a654, V _a655, V _a656, V[] _rest652) => {
MC[] _mc661 = _mc;
IC[] _ic662 = _ic;
V t_658 = default;
V a_659 = default;
V b_660 = default;
t_658 = Call(TL_12, V.Undef);
InvokeC(t_658, "to", ref _mc661[187], ((V)(380D)), Lit(ref _sh[172], _ln[172], ((V)((-0.34))), ((V)(0.8)), ((V)(0.04))), ((V)("io")));
a_659 = GetC(t_658, "t", ref _ic662[109]);
InvokeC(InvokeC(InvokeC(t_658, "to", ref _mc661[188], ((V)(700D)), Lit(ref _sh[175], _ln[175], ((V)((-0.48))), ((V)((-2.2))), ((V)((-2.5))), ((V)((-0.12)))), ((V)("io"))), "to", ref _mc661[189], ((V)(900D)), Lit(ref _sh[174], _ln[174], ((V)(0.45)), ((V)(2.2)), ((V)(2.5)), ((V)(0.12))), ((V)("io"))), "to", ref _mc661[190], ((V)(500D)), Lit(ref _sh[173], _ln[173], ((V)(0.05)), ((V)(0.4)), ((V)(0D)), ((V)(0D))), ((V)("io")));
b_660 = GetC(t_658, "t", ref _ic662[110]);
InvokeC(Invoke(InvokeC(t_658, "at", ref _mc661[191], a_659), "osc", ((V)((ToNum(b_660) - ToNum(a_659)))), ((V)(10D)), Lit(ref _sh[176], _ln[176], ((V)(0.055)), ((V)((-0.4))), ((V)(0.85))), Lit(ref _sh[177], _ln[177], ((V)(0.015)), ((V)((-0.3))), ((V)(1D))), ((V)("o"))), "at", ref _mc661[192], b_660);
Invoke(InvokeC(InvokeC(t_658, "to", ref _mc661[193], ((V)(200D)), Lit(ref _sh[180], _ln[180], ((V)(0.1)), ((V)(0D)), ((V)((-0.04))), ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "e", ref _mc661[194], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[178], _ln[178], ((V)(22D)), ((V)(0.4))), Lit(ref _sh[179], _ln[179], ((V)((-22D))), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_658, "wait", ref _mc661[195], ((V)(250D))), "rest", ref _mc661[196], ((V)(450D))), "done", ref _mc661[197]);
return default;
}, 0, "", true), V.Undef), ((V)("Sniff sniff")), ((V)("Puts his snout to the ground and follows a scent left and right, then a happy snort."))), Arr(Call(Fn((V _arrowThis669, int _argc663, V _a665, V _a666, V _a667, V _a668, V[] _rest664) => {
MC[] _mc671 = _mc;
IC[] _ic672 = _ic;
V t_670 = default;
t_670 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_670, "to", ref _mc671[198], ((V)(150D)), Lit(ref _sh[182], _ln[182], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc671[199], ((V)(340D)), Lit(ref _sh[181], _ln[181], ((V)(0.42)), ((V)(0.9)), ((V)(0.4)), ((V)(20D)), ((V)(20D)), ((V)(10D)), ((V)(10D))), ((V)("io"))), "wait", ref _mc671[200], ((V)(400D)));
InvokeC(t_670, "to", ref _mc671[201], ((V)(120D)), Lit(ref _sh[183], _ln[183], ((V)((-0.2))), ((V)(0D)), ((V)((-4D))), ((V)((-4D))), ((V)((-6D))), ((V)((-6D))), ((V)(0D)), ((V)(1D)), ((V)(0.5)), ((V)(0.8))), ((V)("o")));
Call(jelly_23, V.Undef, t_670, ((V)(0.14)), ((V)(4D)), ((V)(230D)));
InvokeC(t_670, "to", ref _mc671[202], ((V)(160D)), Lit(ref _sh[184], _ln[184], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io")));
return Object_assign(InvokeC(t_670, "loop", ref _mc671[203]), Lit(ref _sh[185], _ln[185], ((V)((ToNum(GetC(t_670, "t", ref _ic672[111])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed into a round piggy pancake, then his whole body jiggles like jelly with an oink."))), Lit(ref _sh[186], _ln[186], ((V)(0.35))), Lit(ref _sh[188], _ln[188], ((V)(1300D)), Lit(ref _sh[187], _ln[187], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(230D)), ((V)(0.13)), ((V)("io"))), Arr(((V)(350D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(470D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(590D)), ((V)((-0.025))), ((V)("io"))), Arr(((V)(720D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.5)), ((V)("o"))), Arr(((V)(450D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(1D)), ((V)("o"))), Arr(((V)(900D)), ((V)(1D))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(20D))), Arr(((V)(300D)), ((V)((-20D)))), Arr(((V)(450D)), ((V)(16D))), Arr(((V)(600D)), ((V)((-10D)))), Arr(((V)(750D)), ((V)(0D))))), Arr(Arr(((V)("note")), ((V)("head")), ((V)(1D)))))), ref _ic215[112]);
SetC(MOVES_29, "nibbles", Lit(ref _sh[263], _ln[263], Arr(Call(Fn((V _arrowThis679, int _argc673, V _a675, V _a676, V _a677, V _a678, V[] _rest674) => {
MC[] _mc685 = _mc;
IC[] _ic689 = _ic;
V P_680 = default;
V t_681 = default;
double B_682 = 0;
V a_683 = default;
V b_684 = default;
P_680 = Call(both_15, V.Undef, ((V)(6D)), ((V)((-8D))));
t_681 = Call(TL_12, V.Undef, Call(o_16, V.Undef, P_680, Lit(ref _sh[190], _ln[190], ((V)(0.7)))));
B_682 = 500D;
InvokeC(t_681, "e", ref _mc685[204], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_686 = 0;
i_686 = 0D;
while (true) {
if (!((i_686 < 4D))) break;
double d_688 = 0;
d_688 = (NumTruthy((i_686 % 2D)) ? 1D : (-1D));
InvokeC(InvokeC(InvokeC(t_681, "to", ref _mc685[205], ((V)(110D)), NewObj(4).Put("puff", ((V)(1D))).Put("sq", ((V)(0.05))).Put("htilt", ((V)((d_688 * 5D)))).PutK(GetC(Call(S_13, V.Undef, ((V)(d_688))), "foot", ref _ic689[114]), ((V)(2D))).V, ((V)("o"))), "to", ref _mc685[206], ((V)(140D)), NewObj(2).Put("sq", ((V)(0D))).PutK(GetC(Call(S_13, V.Undef, ((V)(d_688))), "foot", ref _ic689[113]), ((V)(0D))).V, ((V)("io"))), "to", ref _mc685[207], ((V)(250D)), Lit(ref _sh[191], _ln[191], ((V)(0.15)), ((V)((d_688 * 2D)))), ((V)("io")));
i_686++;
}
}
InvokeC(t_681, "to", ref _mc685[208], ((V)(150D)), Lit(ref _sh[192], _ln[192], ((V)(0D)), ((V)(0D)), ((V)((-0.2))), ((V)(0.8)), ((V)(0.3))), ((V)("io")));
a_683 = GetC(t_681, "t", ref _ic689[115]);
Call(steps_19, V.Undef, t_681, ((V)(((4D * B_682) - 150D))), ((V)(14D)), ((V)(5.5)));
Invoke(InvokeC(t_681, "at", ref _mc685[209], a_683), "osc", ((V)(((4D * B_682) - 150D))), ((V)(7D)), Lit(ref _sh[193], _ln[193], ((V)(48D)), ((V)((-10D))), ((V)(0.7)), ((V)(2D))), Lit(ref _sh[194], _ln[194], ((V)((-10D))), ((V)(48D)), ((V)((-0.7))), ((V)((-2D)))), ((V)("io")));
Invoke(InvokeC(t_681, "at", ref _mc685[210], a_683), "osc", ((V)(((4D * B_682) - 150D))), ((V)(14D)), Lit(ref _sh[195], _ln[195], ((V)(1.6)), ((V)((-0.03)))), Lit(ref _sh[196], _ln[196], ((V)(0D)), ((V)(0.04))), ((V)("io")));
InvokeC(Invoke(InvokeC(t_681, "at", ref _mc685[211], a_683), "em", ((V)(((4D * B_682) - 300D))), ((V)(220D)), ((V)("dust")), ((V)("footL")), ((V)(1D))), "at", ref _mc685[212], ((V)((ToNum(Add(a_683, ((V)((4D * B_682))))) - 150D))));
InvokeC(InvokeC(t_681, "e", ref _mc685[213], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc685[214], ((V)(150D)), Lit(ref _sh[197], _ln[197], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_690 = 0;
i_690 = 0D;
while (true) {
if (!((i_690 < 3D))) break;
Invoke(InvokeC(InvokeC(InvokeC(t_681, "to", ref _mc685[215], ((V)(150D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(11D)), ((V)((-14D)))), Lit(ref _sh[201], _ln[201], ((V)((-0.06))), ((V)(0.03)))), ((V)("io"))), "e", ref _mc685[216], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(1D))), "to", ref _mc685[217], ((V)(110D)), Call(o_16, V.Undef, P_680, Lit(ref _sh[200], _ln[200], ((V)((0.35 + (i_690 * 0.32)))), ((V)(0D)))), ((V)("o"))), "osc", ((V)(240D)), ((V)(2D)), Lit(ref _sh[198], _ln[198], ((V)(0.12))), Lit(ref _sh[199], _ln[199], ((V)(0D))), ((V)("io")));
i_690++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_681, "to", ref _mc685[218], ((V)(110D)), Lit(ref _sh[205], _ln[205], ((V)(0.08)), ((V)(0.8)), ((V)(1.2))), ((V)("io"))), "to", ref _mc685[219], ((V)(70D)), Lit(ref _sh[204], _ln[204], ((V)(0D)), ((V)((-0.1))), ((V)(0.5)), ((V)(3D))), ((V)("o"))), "e", ref _mc685[220], ((V)("emit")), ((V)("seed")), ((V)("mouth")), ((V)(3D))), "to", ref _mc685[221], ((V)(180D)), Lit(ref _sh[203], _ln[203], ((V)(0D)), ((V)(0.05)), ((V)(0D))), ((V)("i"))), "to", ref _mc685[222], ((V)(160D)), Lit(ref _sh[202], _ln[202], ((V)(0D)), ((V)(0D))), ((V)("io")));
a_683 = GetC(t_681, "t", ref _ic689[116]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_681, "to", ref _mc685[223], ((V)(560D)), Lit(ref _sh[210], _ln[210], ((V)(360D))), ((V)("io"))), "to", ref _mc685[224], ((V)(1D)), Lit(ref _sh[209], _ln[209], ((V)(0D))), ((V)("l"))), "at", ref _mc685[225], a_683), "to", ref _mc685[226], ((V)(260D)), Lit(ref _sh[208], _ln[208], ((V)(4D)), ((V)((-0.06)))), ((V)("o"))), "to", ref _mc685[227], ((V)(300D)), Lit(ref _sh[207], _ln[207], ((V)(0D)), ((V)(0.08))), ((V)("i"))), "to", ref _mc685[228], ((V)(150D)), Lit(ref _sh[206], _ln[206], ((V)(0D))), ((V)("io")));
InvokeC(t_681, "at", ref _mc685[229], Add(a_683, ((V)(710D))));
Call(jump_18, V.Undef, t_681, Lit(ref _sh[211], _ln[211], ((V)(6D)), ((V)(110D)), ((V)(160D)), ((V)(0.12)), ((V)(20D)), (true ? V.True : V.False)));
Call(jump_18, V.Undef, t_681, Lit(ref _sh[212], _ln[212], ((V)(6D)), ((V)(100D)), ((V)(160D)), ((V)(0.12)), ((V)(20D))));
InvokeC(InvokeC(t_681, "e", ref _mc685[230], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc685[231], ((V)(200D)), Call(o_16, V.Undef, NOHANDS_17, Lit(ref _sh[213], _ln[213], ((V)(140D)), ((V)(140D)), ((V)(1D)), ((V)(1D)))), ((V)("o")));
a_683 = GetC(t_681, "t", ref _ic689[117]);
Invoke(t_681, "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[214], _ln[214], ((V)(120D)), ((V)(155D)), ((V)(0.15)), ((V)(3D))), Lit(ref _sh[215], _ln[215], ((V)(155D)), ((V)(120D)), ((V)((-0.15))), ((V)((-3D)))), ((V)("io")));
b_684 = GetC(t_681, "t", ref _ic689[118]);
InvokeC(Invoke(InvokeC(t_681, "at", ref _mc685[232], a_683), "osc", ((V)(1200D)), ((V)(8D)), Lit(ref _sh[216], _ln[216], ((V)(0.02)), ((V)(0.04))), Lit(ref _sh[217], _ln[217], ((V)(0D)), ((V)(0D))), ((V)("o"))), "at", ref _mc685[233], b_684);
InvokeC(t_681, "to", ref _mc685[234], ((V)(Max(150D, ((20D * B_682) - ToNum(b_684))))), Call(o_16, V.Undef, P_680, Lit(ref _sh[218], _ln[218], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.7)))), ((V)("io")));
return InvokeC(t_681, "loop", ref _mc685[235], Lit(ref _sh[219], _ln[219], ((V)(0.5))));
return default;
}, 0, "", true), V.Undef), ((V)("Cheek Wiggle")), ((V)("Cheek puffs on the beat, a hamster-wheel run, stuffs three seeds into his cheeks and pops them out, a quick spin, two tiny hops, paws-up wiggle."))), Arr(Call(Fn((V _arrowThis698, int _argc692, V _a694, V _a695, V _a696, V _a697, V[] _rest693) => {
MC[] _mc700 = _mc;
IC[] _ic701 = _ic;
V t_699 = default;
t_699 = Call(TL_12, V.Undef, Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-8D)))), Lit(ref _sh[220], _ln[220], ((V)(1D)), ((V)(1D)))));
Call(jump_18, V.Undef, t_699, Lit(ref _sh[223], _ln[223], ((V)(6D)), ((V)(110D)), ((V)(160D)), ((V)(0.12)), ((V)(18D)), (true ? V.True : V.False), Lit(ref _sh[221], _ln[221], ((V)(0.8))), Lit(ref _sh[222], _ln[222], ((V)(0.2)))));
Call(jump_18, V.Undef, t_699, Lit(ref _sh[226], _ln[226], ((V)(7D)), ((V)(100D)), ((V)(170D)), ((V)(0.12)), ((V)(18D)), Lit(ref _sh[224], _ln[224], ((V)(0.9))), Lit(ref _sh[225], _ln[225], ((V)(0D))), Arr(Arr(((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))))));
Invoke(t_699, "osc", ((V)(500D)), ((V)(4D)), Lit(ref _sh[227], _ln[227], ((V)(0.05)), ((V)(0.02))), Lit(ref _sh[228], _ln[228], ((V)(0D)), ((V)(0D))), ((V)("o")));
return Object_assign(InvokeC(t_699, "loop", ref _mc700[236]), Lit(ref _sh[229], _ln[229], ((V)((ToNum(GetC(t_699, "t", ref _ic701[119])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Two quick tiny hops with his cheeks puffing, paws clasped, a nose twitch."))), Arr(Call(Fn((V _arrowThis708, int _argc702, V _a704, V _a705, V _a706, V _a707, V[] _rest703) => {
MC[] _mc710 = _mc;
V t_709 = default;
t_709 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_709, "wait", ref _mc710[237], ((V)(120D))), "to", ref _mc710[238], ((V)(70D)), Lit(ref _sh[232], _ln[232], ((V)(0.1)), ((V)(1D)), ((V)((-10D))), ((V)((-10D))), ((V)(0.3))), ((V)("o"))), "to", ref _mc710[239], ((V)(160D)), Lit(ref _sh[231], _ln[231], ((V)(4D)), ((V)((-0.08)))), ((V)("o"))), "to", ref _mc710[240], ((V)(170D)), Lit(ref _sh[230], _ln[230], ((V)(0D)), ((V)(0.06))), ((V)("i")));
InvokeC(InvokeC(t_709, "to", ref _mc710[241], ((V)(90D)), Lit(ref _sh[233], _ln[233], ((V)(0D)), ((V)(0D))), ((V)("o"))), "wait", ref _mc710[242], ((V)(900D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_709, "to", ref _mc710[243], ((V)(90D)), Lit(ref _sh[236], _ln[236], ((V)((-0.8)))), ((V)("o"))), "wait", ref _mc710[244], ((V)(320D))), "to", ref _mc710[245], ((V)(90D)), Lit(ref _sh[235], _ln[235], ((V)(0.8))), ((V)("o"))), "wait", ref _mc710[246], ((V)(320D))), "to", ref _mc710[247], ((V)(90D)), Lit(ref _sh[234], _ln[234], ((V)(0D))), ((V)("o"))), "wait", ref _mc710[248], ((V)(150D)));
InvokeC(InvokeC(t_709, "e", ref _mc710[249], ((V)("blink"))), "to", ref _mc710[250], ((V)(150D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(11D)), ((V)((-14D)))), Lit(ref _sh[237], _ln[237], ((V)(0D)), ((V)(0D)))), ((V)("io")));
InvokeC(Invoke(t_709, "osc", ((V)(600D)), ((V)(4D)), Lit(ref _sh[239], _ln[239], ((V)(0.7)), ((V)(0.02))), Lit(ref _sh[240], _ln[240], ((V)(0.5)), ((V)(0D))), ((V)("o"))), "to", ref _mc710[251], ((V)(220D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-8D)))), Lit(ref _sh[238], _ln[238], ((V)(0.2)))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_709, "wait", ref _mc710[252], ((V)(300D))), "rest", ref _mc710[253], ((V)(500D))), "done", ref _mc710[254], Lit(ref _sh[241], _ln[241], (true ? V.True : V.False)));
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("A tiny jump, then the hamster freeze - completely still, only his eyes dart left and right - and some nervous cheek stuffing."))), Arr(Call(Fn((V _arrowThis717, int _argc711, V _a713, V _a714, V _a715, V _a716, V[] _rest712) => {
MC[] _mc719 = _mc;
V t_718 = default;
t_718 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_718, "to", ref _mc719[255], ((V)(360D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(9D)), ((V)(6D))), Lit(ref _sh[242], _ln[242], ((V)((-0.24))), ((V)(0.6)), ((V)(0.04)), ((V)(0.5)))), ((V)("io"))), "e", ref _mc719[256], ((V)("emit")), ((V)("crumb")), ((V)("pawL")), ((V)(1D)));
InvokeC(Invoke(InvokeC(t_718, "to", ref _mc719[257], ((V)(320D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(11D)), ((V)((-14D)))), Lit(ref _sh[246], _ln[246], ((V)((-0.04))), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "osc", ((V)(420D)), ((V)(3D)), Lit(ref _sh[244], _ln[244], ((V)(0.14))), Lit(ref _sh[245], _ln[245], ((V)(0D))), ((V)("io"))), "to", ref _mc719[258], ((V)(160D)), Lit(ref _sh[243], _ln[243], ((V)(0.75))), ((V)("o")));
Invoke(InvokeC(t_718, "to", ref _mc719[259], ((V)(260D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(2D)), ((V)((-19D)))), Lit(ref _sh[249], _ln[249], ((V)(3D)))), ((V)("io"))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[247], _ln[247], ((V)((-21D))), ((V)((-17D))), ((V)(0.85))), Lit(ref _sh[248], _ln[248], ((V)((-17D))), ((V)((-21D))), ((V)(0.7))), ((V)("io")));
Invoke(InvokeC(t_718, "to", ref _mc719[260], ((V)(220D)), Call(o_16, V.Undef, NOHANDS_17, Lit(ref _sh[252], _ln[252], ((V)(0D)), ((V)(1D)), ((V)(1D)))), ((V)("io"))), "osc", ((V)(400D)), ((V)(4D)), Lit(ref _sh[250], _ln[250], ((V)(0.05)), ((V)(0.015))), Lit(ref _sh[251], _ln[251], ((V)(0D)), ((V)(0D))), ((V)("o")));
return InvokeC(InvokeC(InvokeC(t_718, "wait", ref _mc719[261], ((V)(250D))), "rest", ref _mc719[262], ((V)(500D))), "done", ref _mc719[263]);
return default;
}, 0, "", true), V.Undef), ((V)("Cheek stash")), ((V)("Picks a seed off the floor, stuffs it in his cheek, pats his full cheeks, nose twitch."))), Arr(Call(Fn((V _arrowThis726, int _argc720, V _a722, V _a723, V _a724, V _a725, V[] _rest721) => {
MC[] _mc728 = _mc;
IC[] _ic729 = _ic;
V t_727 = default;
t_727 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_727, "to", ref _mc728[264], ((V)(130D)), Lit(ref _sh[254], _ln[254], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc728[265], ((V)(300D)), Lit(ref _sh[253], _ln[253], ((V)(0.36)), ((V)(1.1)), ((V)(0.8)), ((V)(16D)), ((V)(16D))), ((V)("io"))), "wait", ref _mc728[266], ((V)(420D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_727, "to", ref _mc728[267], ((V)(80D)), Lit(ref _sh[258], _ln[258], ((V)((-0.2))), ((V)(0D)), ((V)(0D)), ((V)(0.45)), ((V)((-4D))), ((V)((-4D)))), ((V)("o"))), "e", ref _mc728[268], ((V)("emit")), ((V)("seed")), ((V)("mouth")), ((V)(3D))), "to", ref _mc728[269], ((V)(150D)), Lit(ref _sh[257], _ln[257], ((V)(0.07)), ((V)(0.1))), ((V)("io"))), "to", ref _mc728[270], ((V)(150D)), Lit(ref _sh[256], _ln[256], ((V)((-0.02)))), ((V)("io"))), "to", ref _mc728[271], ((V)(170D)), Lit(ref _sh[255], _ln[255], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Object_assign(InvokeC(t_727, "loop", ref _mc728[272]), Lit(ref _sh[259], _ln[259], ((V)((ToNum(GetC(t_727, "t", ref _ic729[120])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed, his cheeks balloon out - let go and the seeds pop out."))), Lit(ref _sh[260], _ln[260], ((V)(1D)), ((V)(0.6))), Lit(ref _sh[262], _ln[262], ((V)(900D)), Lit(ref _sh[261], _ln[261], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(90D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(220D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(340D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)(3D)), ((V)("o"))), Arr(((V)(240D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(80D)), ((V)(0.45)), ((V)("o"))), Arr(((V)(400D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(90D)), ((V)((-0.3))), ((V)("o"))), Arr(((V)(300D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("seed")), ((V)("mouth")), ((V)(3D)))))), ref _ic215[121]);
SetC(MOVES_29, "quill", Lit(ref _sh[315], _ln[315], Arr(Call(Fn((V _arrowThis736, int _argc730, V _a732, V _a733, V _a734, V _a735, V[] _rest731) => {
MC[] _mc741 = _mc;
IC[] _ic746 = _ic;
V P_737 = default;
V t_738 = default;
double B_739 = 0;
V a_740 = default;
P_737 = Call(both_15, V.Undef, ((V)(6D)), ((V)((-8D))));
t_738 = Call(TL_12, V.Undef, Call(o_16, V.Undef, P_737, Lit(ref _sh[264], _ln[264], ((V)((-0.08))), ((V)(0.45)), ((V)(0.5)), ((V)(0.3)))));
B_739 = 600D;
InvokeC(t_738, "e", ref _mc741[273], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_742 = 0;
i_742 = 0D;
while (true) {
if (!((i_742 < 4D))) break;
double d_744 = 0;
V k_745 = default;
d_744 = (NumTruthy((i_742 % 2D)) ? 1D : (-1D));
k_745 = Call(S_13, V.Undef, ((V)(d_744)));
InvokeC(InvokeC(t_738, "to", ref _mc741[274], ((V)((B_739 * 0.55))), NewObj(5).Put("x", ((V)((d_744 * 3.2)))).Put("bend", ((V)((d_744 * 3D)))).Put("htilt", ((V)(((-d_744) * 2D)))).PutK(GetC(k_745, "foot", ref _ic746[123]), ((V)(2D))).Put("ly", ((V)(((i_742 == 2D) ? 0D : 0.3)))).V, ((V)("io"))), "to", ref _mc741[275], ((V)((B_739 * 0.45))), NewObj(2).PutK(GetC(k_745, "foot", ref _ic746[122]), ((V)(0D))).Put("bend", ((V)((d_744 * 1.2)))).V, ((V)("io")));
i_742++;
}
}
InvokeC(InvokeC(t_738, "to", ref _mc741[276], ((V)(400D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[265], _ln[265], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-0.1))))), ((V)("io"))), "wait", ref _mc741[277], ((V)(300D)));
InvokeC(InvokeC(Invoke(InvokeC(t_738, "to", ref _mc741[278], ((V)(260D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-1D))), ((V)((-19D)))), Lit(ref _sh[269], _ln[269], ((V)(0.4)), ((V)(4D)))), ((V)("io"))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[267], _ln[267], ((V)(0.025)), ((V)(6D))), Lit(ref _sh[268], _ln[268], ((V)(0D)), ((V)(3D))), ((V)("io"))), "to", ref _mc741[279], ((V)(240D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[266], _ln[266], ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "wait", ref _mc741[280], ((V)(160D)));
InvokeC(InvokeC(InvokeC(t_738, "to", ref _mc741[281], ((V)(140D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)((-2D))), ((V)((-18D)))), Lit(ref _sh[272], _ln[272], ((V)(40D)), ((V)(40D)), ((V)(1D)), ((V)(0.45)), ((V)(0.9)), ((V)(0.05)), ((V)((-0.06))), ((V)(2D)))), ((V)("o"))), "to", ref _mc741[282], ((V)(200D)), Lit(ref _sh[271], _ln[271], ((V)(0.04)), ((V)(0D))), ((V)("i"))), "to", ref _mc741[283], ((V)(300D)), Call(o_16, V.Undef, P_737, Lit(ref _sh[270], _ln[270], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-0.08))), ((V)(0.6)), ((V)(0.3)))), ((V)("io")));
InvokeC(t_738, "e", ref _mc741[284], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_747 = 0;
i_747 = 0D;
while (true) {
if (!((i_747 < 4D))) break;
double d_749 = 0;
V k_750 = default;
d_749 = (NumTruthy((i_747 % 2D)) ? 1D : (-1D));
k_750 = Call(S_13, V.Undef, ((V)(d_749)));
InvokeC(InvokeC(t_738, "to", ref _mc741[285], ((V)((B_739 * 0.5))), Call(o_16, V.Undef, NOHANDS_17, NewObj(10).Put("x", ((V)((d_749 * 3.4)))).Put("bend", ((V)((d_749 * 3.5)))).Put("htilt", ((V)(((-d_749) * 2D)))).PutK(GetC(k_750, "foot", ref _ic746[125]), ((V)(2.2))).Put("armL", ((V)(((d_749 < 0D) ? 34D : 6D)))).Put("armR", ((V)(((d_749 > 0D) ? 34D : 6D)))).Put("ly", ((V)(0D))).Put("pitch", ((V)((-0.14)))).Put("sq", ((V)(0.03))).Put("smile", ((V)(0.9))).V), ((V)("io"))), "to", ref _mc741[286], ((V)((B_739 * 0.5))), NewObj(3).PutK(GetC(k_750, "foot", ref _ic746[124]), ((V)(0D))).Put("pitch", ((V)((-0.02)))).Put("sq", ((V)(0D))).V, ((V)("io")));
i_747++;
}
}
InvokeC(t_738, "to", ref _mc741[287], ((V)(380D)), Lit(ref _sh[273], _ln[273], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-10D))), ((V)((-10D))), ((V)(0.16)), ((V)((-0.6))), ((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
a_740 = GetC(t_738, "t", ref _ic746[126]);
InvokeC(InvokeC(t_738, "to", ref _mc741[288], ((V)(1150D)), Lit(ref _sh[275], _ln[275], ((V)(360D))), ((V)("io"))), "to", ref _mc741[289], ((V)(1D)), Lit(ref _sh[274], _ln[274], ((V)(0D))), ((V)("l")));
InvokeC(Invoke(InvokeC(t_738, "at", ref _mc741[290], a_740), "osc", ((V)(1150D)), ((V)(2D)), Lit(ref _sh[276], _ln[276], ((V)(1.5))), Lit(ref _sh[277], _ln[277], ((V)(0D))), ((V)("io"))), "at", ref _mc741[291], Add(a_740, ((V)(1151D))));
InvokeC(InvokeC(InvokeC(InvokeC(t_738, "to", ref _mc741[292], ((V)(160D)), Lit(ref _sh[280], _ln[280], ((V)((-0.12))), ((V)(0.08)), ((V)(0D)), ((V)(60D)), ((V)(60D)), ((V)(5D)), ((V)(0.4)), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "e", ref _mc741[293], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(3D))), "to", ref _mc741[294], ((V)(220D)), Lit(ref _sh[279], _ln[279], ((V)(0D)), ((V)(0.08)), ((V)(0D))), ((V)("i"))), "to", ref _mc741[295], ((V)(190D)), Lit(ref _sh[278], _ln[278], ((V)(0D)), ((V)(10D)), ((V)(10D)), ((V)(0D))), ((V)("io")));
a_740 = GetC(t_738, "t", ref _ic746[127]);
Invoke(InvokeC(t_738, "to", ref _mc741[296], ((V)(300D)), Lit(ref _sh[283], _ln[283], ((V)(112D)), ((V)((-3D))), ((V)(4D)), ((V)(1D)), ((V)(0D))), ((V)("io"))), "osc", ((V)(1000D)), ((V)(3D)), Lit(ref _sh[281], _ln[281], ((V)(100D))), Lit(ref _sh[282], _ln[282], ((V)(124D))), ((V)("io")));
InvokeC(t_738, "to", ref _mc741[297], ((V)(Max(200D, ((20D * B_739) - ToNum(GetC(t_738, "t", ref _ic746[128])))))), Call(o_16, V.Undef, P_737, Lit(ref _sh[284], _ln[284], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.45)), ((V)(0.5)), ((V)(0.3)), ((V)((-0.08))))), ((V)("io")));
return InvokeC(t_738, "loop", ref _mc741[298], Lit(ref _sh[285], _ln[285], ((V)(0.4)), ((V)(0.8))));
return default;
}, 0, "", true), V.Undef), ((V)("Spike Shuffle")), ((V)("A shy side shuffle with paws clasped, peek-a-boo behind his paws, a braver shuffle, curls into a spiky ball and rolls round, pops open, tiny shy wave."))), Arr(Call(Fn((V _arrowThis757, int _argc751, V _a753, V _a754, V _a755, V _a756, V[] _rest752) => {
MC[] _mc759 = _mc;
IC[] _ic760 = _ic;
V t_758 = default;
t_758 = Call(TL_12, V.Undef, Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-8D)))), Lit(ref _sh[286], _ln[286], ((V)(1D)), ((V)(0.9)), ((V)(0.8)))));
Call(swing_20, V.Undef, t_758, ((V)(1600D)), ((V)(3D)), Lit(ref _sh[287], _ln[287], ((V)(1.8)), ((V)(2.5)), ((V)(2D)), ((V)((-2D)))));
Call(jump_18, V.Undef, t_758, Lit(ref _sh[288], _ln[288], ((V)(5D)), ((V)(200D)), ((V)(220D)), ((V)(0.12)), ((V)(14D))));
InvokeC(InvokeC(t_758, "e", ref _mc759[299], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc759[300], ((V)(200D)));
return Object_assign(InvokeC(t_758, "loop", ref _mc759[301]), Lit(ref _sh[289], _ln[289], ((V)((ToNum(GetC(t_758, "t", ref _ic760[129])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Rocks shyly from side to side with happy closed eyes and pink cheeks, a small hop, a heart."))), Arr(Call(Fn((V _arrowThis767, int _argc761, V _a763, V _a764, V _a765, V _a766, V[] _rest762) => {
MC[] _mc769 = _mc;
V t_768 = default;
t_768 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_768, "wait", ref _mc769[302], ((V)(150D))), "to", ref _mc769[303], ((V)(70D)), Lit(ref _sh[291], _ln[291], ((V)(1D)), ((V)(0.06))), ((V)("o"))), "to", ref _mc769[304], ((V)(240D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(4D)), ((V)(2D))), Lit(ref _sh[290], _ln[290], ((V)(0.17)), ((V)((-0.6))), ((V)(1D)), ((V)((-10D))), ((V)((-10D))))), ((V)("o")));
InvokeC(Invoke(t_768, "osc", ((V)(900D)), ((V)(9D)), Lit(ref _sh[293], _ln[293], ((V)(0.45))), Lit(ref _sh[294], _ln[294], ((V)((-0.45)))), ((V)("l"))), "to", ref _mc769[305], ((V)(60D)), Lit(ref _sh[292], _ln[292], ((V)(0D))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_768, "wait", ref _mc769[306], ((V)(250D))), "to", ref _mc769[307], ((V)(420D)), Lit(ref _sh[297], _ln[297], ((V)(0.55)), ((V)(0.14)), ((V)((-0.46))), ((V)(0.5)), ((V)((-0.2))), ((V)(0.4))), ((V)("io"))), "wait", ref _mc769[308], ((V)(300D))), "to", ref _mc769[309], ((V)(260D)), Lit(ref _sh[296], _ln[296], ((V)((-0.5)))), ((V)("io"))), "wait", ref _mc769[310], ((V)(250D))), "to", ref _mc769[311], ((V)(200D)), Lit(ref _sh[295], _ln[295], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_768, "to", ref _mc769[312], ((V)(700D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-8D)))), Lit(ref _sh[298], _ln[298], ((V)(0D)), ((V)((-0.08))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)(0.9)), ((V)(0.6)))), ((V)("io"))), "wait", ref _mc769[313], ((V)(500D)));
return InvokeC(InvokeC(t_768, "rest", ref _mc769[314], ((V)(600D))), "done", ref _mc769[315]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Curls into a ball at once and trembles, peeks out, then slowly uncurls, blushing."))), Arr(Call(Fn((V _arrowThis776, int _argc770, V _a772, V _a773, V _a774, V _a775, V[] _rest771) => {
MC[] _mc778 = _mc;
V t_777 = default;
t_777 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_777, "to", ref _mc778[316], ((V)(380D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[299], _ln[299], ((V)((-0.12))), ((V)(0.6)))), ((V)("io"))), "wait", ref _mc778[317], ((V)(350D)));
InvokeC(InvokeC(InvokeC(t_777, "to", ref _mc778[318], ((V)(300D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)((-1D))), ((V)((-19D)))), Lit(ref _sh[301], _ln[301], ((V)((-0.25))), ((V)((-0.6))), ((V)((-3D))))), ((V)("io"))), "wait", ref _mc778[319], ((V)(450D))), "to", ref _mc778[320], ((V)(260D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[300], _ln[300], ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_777, "to", ref _mc778[321], ((V)(300D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-1D))), ((V)((-19D)))), Lit(ref _sh[303], _ln[303], ((V)(0.25)), ((V)(0.6)), ((V)(3D)))), ((V)("io"))), "wait", ref _mc778[322], ((V)(450D))), "to", ref _mc778[323], ((V)(260D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-27D)))), Lit(ref _sh[302], _ln[302], ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
InvokeC(InvokeC(t_777, "to", ref _mc778[324], ((V)(320D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-8D)))), Lit(ref _sh[304], _ln[304], ((V)(1D)), ((V)(0.7)), ((V)((-0.06))))), ((V)("io"))), "wait", ref _mc778[325], ((V)(500D)));
return InvokeC(InvokeC(t_777, "rest", ref _mc778[326], ((V)(600D))), "done", ref _mc778[327]);
return default;
}, 0, "", true), V.Undef), ((V)("Peek")), ((V)("Hides his face behind his paws and peeks out one side, then the other, blushing."))), Arr(Call(Fn((V _arrowThis785, int _argc779, V _a781, V _a782, V _a783, V _a784, V[] _rest780) => {
MC[] _mc787 = _mc;
IC[] _ic788 = _ic;
V t_786 = default;
t_786 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_786, "to", ref _mc787[328], ((V)(150D)), Lit(ref _sh[306], _ln[306], ((V)((-0.04)))), ((V)("o"))), "to", ref _mc787[329], ((V)(380D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(4D)), ((V)(2D))), Lit(ref _sh[305], _ln[305], ((V)(0.4)), ((V)((-0.5))), ((V)(1D)), ((V)((-10D))), ((V)((-10D))))), ((V)("io"))), "wait", ref _mc787[330], ((V)(420D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_786, "to", ref _mc787[331], ((V)(160D)), Call(o_16, V.Undef, NOHANDS_17, Lit(ref _sh[310], _ln[310], ((V)((-0.12))), ((V)(0.05)), ((V)(0D)), ((V)(40D)), ((V)(40D)), ((V)(0.8)), ((V)(0.9)))), ((V)("o"))), "to", ref _mc787[332], ((V)(200D)), Lit(ref _sh[309], _ln[309], ((V)(0.05)), ((V)(0D))), ((V)("io"))), "to", ref _mc787[333], ((V)(200D)), Lit(ref _sh[308], _ln[308], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc787[334], ((V)(220D)), Lit(ref _sh[307], _ln[307], ((V)(0D)), ((V)(0D))), ((V)("io")));
return Object_assign(InvokeC(t_786, "loop", ref _mc787[335]), Lit(ref _sh[311], _ln[311], ((V)((ToNum(GetC(t_786, "t", ref _ic788[130])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Curls into a tight ball when squeezed, unrolls with a stretch and a shy smile."))), Lit(ref _sh[312], _ln[312], ((V)((-0.45))), ((V)(0.4)), ((V)(1D))), Lit(ref _sh[314], _ln[314], ((V)(1200D)), Lit(ref _sh[313], _ln[313], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)((-0.12))), ((V)("o"))), Arr(((V)(360D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(560D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)(2.5)), ((V)("o"))), Arr(((V)(360D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.9))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.7))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))))))), ref _ic215[131]);
SetC(MOVES_29, "waffles", Lit(ref _sh[377], _ln[377], Arr(Call(Fn((V _arrowThis795, int _argc789, V _a791, V _a792, V _a793, V _a794, V[] _rest790) => {
MC[] _mc798 = _mc;
IC[] _ic801 = _ic;
V t_796 = default;
double B_797 = 0;
t_796 = Call(TL_12, V.Undef, Lit(ref _sh[316], _ln[316], ((V)(0.8)), ((V)(1D)), ((V)(0.3)), ((V)(0.6))));
B_797 = 500D;
InvokeC(t_796, "e", ref _mc798[336], ((V)("emit")), ((V)("note")), ((V)("head")));
Call(swing_20, V.Undef, t_796, ((V)((4D * B_797))), ((V)(11D)), Lit(ref _sh[317], _ln[317], ((V)(6D)), ((V)(1D)), ((V)(2D)), ((V)((-3D))), ((V)(36D))));
{
double i_799 = 0;
i_799 = 0D;
while (true) {
if (!((i_799 < 4D))) break;
Call(jump_18, V.Undef, t_796, Lit(ref _sh[320], _ln[320], ((V)(8D)), ((V)(110D)), ((V)(150D)), ((V)(130D)), ((V)(0.15)), ((V)(34D)), ((i_799 < 3D) ? V.True : V.False), Lit(ref _sh[318], _ln[318], ((V)((NumTruthy((i_799 % 2D)) ? 30D : (-30D))))), Lit(ref _sh[319], _ln[319], ((V)(0D)))));
i_799++;
}
}
InvokeC(InvokeC(InvokeC(t_796, "e", ref _mc798[337], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc798[338], ((V)(260D)), Lit(ref _sh[322], _ln[322], ((V)(0.36)), ((V)(34D)), ((V)(34D)), ((V)((-0.1))), ((V)(0.35))), ((V)("i"))), "to", ref _mc798[339], ((V)(90D)), Lit(ref _sh[321], _ln[321], ((V)(0.32))), ((V)("io")));
GSet("a", GetC(t_796, "t", ref _ic801[132]));
Call(swing_20, V.Undef, t_796, ((V)(700D)), ((V)(5D)), Lit(ref _sh[323], _ln[323], ((V)(32D))));
InvokeC(InvokeC(InvokeC(InvokeC(t_796, "at", ref _mc798[340], GV("a", ref _ic801[134])), "to", ref _mc798[341], ((V)(350D)), Lit(ref _sh[325], _ln[325], ((V)(5D))), ((V)("io"))), "to", ref _mc798[342], ((V)(350D)), Lit(ref _sh[324], _ln[324], ((V)(0D))), ((V)("io"))), "at", ref _mc798[343], Add(GV("a", ref _ic801[133]), ((V)(700D))));
InvokeC(t_796, "to", ref _mc798[344], ((V)(150D)), Lit(ref _sh[326], _ln[326], ((V)(0.4))), ((V)("io")));
Call(jump_18, V.Undef, t_796, Lit(ref _sh[327], _ln[327], ((V)(7D)), ((V)(120D)), ((V)(180D)), ((V)(0.42)), ((V)(50D))));
InvokeC(InvokeC(t_796, "e", ref _mc798[345], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc798[346], ((V)(160D)), Lit(ref _sh[328], _ln[328], ((V)((-2D))), ((V)((-4D))), ((V)(0.06)), ((V)(10D)), ((V)(10D)), ((V)(1D)), ((V)(0.45))), ((V)("io")));
GSet("a", GetC(t_796, "t", ref _ic801[135]));
InvokeC(InvokeC(t_796, "to", ref _mc798[347], ((V)(1500D)), Lit(ref _sh[330], _ln[330], ((V)(720D))), ((V)("io"))), "to", ref _mc798[348], ((V)(1D)), Lit(ref _sh[329], _ln[329], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(InvokeC(InvokeC(t_796, "at", ref _mc798[349], GV("a", ref _ic801[136])), "to", ref _mc798[350], ((V)(500D)), Lit(ref _sh[333], _ln[333], ((V)((-6D))), ((V)((-7D))), ((V)((-3D)))), ((V)("io"))), "to", ref _mc798[351], ((V)(500D)), Lit(ref _sh[332], _ln[332], ((V)(6D)), ((V)(7D)), ((V)(3D))), ((V)("io"))), "to", ref _mc798[352], ((V)(500D)), Lit(ref _sh[331], _ln[331], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Invoke(InvokeC(t_796, "at", ref _mc798[353], GV("a", ref _ic801[137])), "em", ((V)(1400D)), ((V)(200D)), ((V)("dust")), ((V)("footL")), ((V)(1D)));
InvokeC(t_796, "at", ref _mc798[354], GV("a", ref _ic801[138]));
Call(steps_19, V.Undef, t_796, ((V)(1500D)), ((V)(12D)), ((V)(3D)));
InvokeC(InvokeC(t_796, "at", ref _mc798[355], Add(GV("a", ref _ic801[139]), ((V)(1501D)))), "to", ref _mc798[356], ((V)(300D)), Lit(ref _sh[334], _ln[334], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.6)), ((V)(0.3))), ((V)("io")));
InvokeC(t_796, "to", ref _mc798[357], ((V)(300D)), Lit(ref _sh[335], _ln[335], ((V)((-0.32))), ((V)(0.1)), ((V)((-12D))), ((V)((-12D))), ((V)(0.2))), ((V)("io")));
Call(swing_20, V.Undef, t_796, ((V)(800D)), ((V)(5D)), Lit(ref _sh[336], _ln[336], ((V)(4D)), ((V)(36D))));
InvokeC(InvokeC(InvokeC(t_796, "to", ref _mc798[358], ((V)(110D)), Lit(ref _sh[338], _ln[338], ((V)((-0.1))), ((V)(0.85)), ((V)(0.85)), ((V)((-0.06))), ((V)((-6D))), ((V)((-6D)))), ((V)("o"))), "e", ref _mc798[359], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc798[360], ((V)(160D)), Lit(ref _sh[337], _ln[337], ((V)(0.3)), ((V)(1D)), ((V)(0.03)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_796, "to", ref _mc798[361], ((V)(300D)), Lit(ref _sh[339], _ln[339], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)(0.6))), ((V)("io")));
return InvokeC(t_796, "loop", ref _mc798[362], Lit(ref _sh[340], _ln[340], ((V)(0.7))));
return default;
}, 0, "", true), V.Undef), ((V)("Loaf Hop")), ((V)("Corgi butt wiggle, four loaf hops, a sploot (flops flat) and springs back up, zoomies (two spins), play bow and a happy boof."))), Arr(Call(Fn((V _arrowThis808, int _argc802, V _a804, V _a805, V _a806, V _a807, V[] _rest803) => {
MC[] _mc812 = _mc;
IC[] _ic813 = _ic;
V t_809 = default;
V a_810 = default;
V L_811 = default;
t_809 = Call(TL_12, V.Undef, Lit(ref _sh[341], _ln[341], ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0.7))));
InvokeC(t_809, "to", ref _mc812[363], ((V)(120D)), Lit(ref _sh[342], _ln[342], ((V)(0.1)), ((V)((-2D)))), ((V)("io")));
a_810 = GetC(t_809, "t", ref _ic813[140]);
InvokeC(InvokeC(t_809, "to", ref _mc812[364], ((V)(700D)), Lit(ref _sh[344], _ln[344], ((V)(360D))), ((V)("io"))), "to", ref _mc812[365], ((V)(1D)), Lit(ref _sh[343], _ln[343], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(InvokeC(t_809, "at", ref _mc812[366], a_810), "to", ref _mc812[367], ((V)(350D)), Lit(ref _sh[346], _ln[346], ((V)((-0.04))), ((V)((-3D))), ((V)((-5D))), ((V)((-2D)))), ((V)("io"))), "to", ref _mc812[368], ((V)(350D)), Lit(ref _sh[345], _ln[345], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_809, "at", ref _mc812[369], Add(a_810, ((V)(701D))));
Call(jump_18, V.Undef, t_809, Lit(ref _sh[347], _ln[347], ((V)(8D)), ((V)(130D)), ((V)(170D)), ((V)(0.15)), ((V)(36D)), Arr(Arr(((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))))));
L_811 = GetC(t_809, "t", ref _ic813[141]);
InvokeC(t_809, "at", ref _mc812[370], ((V)(0D)));
Call(swing_20, V.Undef, t_809, L_811, ((V)(23D)), Lit(ref _sh[348], _ln[348], ((V)(36D))));
InvokeC(t_809, "at", ref _mc812[371], L_811);
return Object_assign(InvokeC(t_809, "loop", ref _mc812[372]), Lit(ref _sh[349], _ln[349], ((V)((ToNum(L_811) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("A happy zoomie spin and a hop, stub tail going frantic, tongue out."))), Arr(Call(Fn((V _arrowThis820, int _argc814, V _a816, V _a817, V _a818, V _a819, V[] _rest815) => {
MC[] _mc823 = _mc;
IC[] _ic824 = _ic;
V t_821 = default;
V a_822 = default;
t_821 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_821, "wait", ref _mc823[373], ((V)(150D))), "to", ref _mc823[374], ((V)(80D)), Lit(ref _sh[350], _ln[350], ((V)(0.08)), ((V)(1D)), ((V)((-10D))), ((V)((-10D)))), ((V)("o")));
InvokeC(InvokeC(InvokeC(t_821, "to", ref _mc823[375], ((V)(260D)), Lit(ref _sh[352], _ln[352], ((V)((-6D))), ((V)((-4D))), ((V)((-3D))), ((V)(0.06))), ((V)("o"))), "e", ref _mc823[376], ((V)("emit")), ((V)("dust")), ((V)("footR")), ((V)(3D))), "to", ref _mc823[377], ((V)(220D)), Lit(ref _sh[351], _ln[351], ((V)((-1D))), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_821, "to", ref _mc823[378], ((V)(110D)), Lit(ref _sh[354], _ln[354], ((V)(0.85)), ((V)(0.85)), ((V)((-0.08))), ((V)(0.1))), ((V)("o"))), "e", ref _mc823[379], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc823[380], ((V)(200D)), Lit(ref _sh[353], _ln[353], ((V)(0.15)), ((V)(1D)), ((V)(0.03)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_821, "wait", ref _mc823[381], ((V)(200D))), "to", ref _mc823[382], ((V)(420D)), Lit(ref _sh[355], _ln[355], ((V)(13D)), ((V)(4D)), ((V)((-6D))), ((V)(0D)), ((V)(0.3))), ((V)("io"))), "wait", ref _mc823[383], ((V)(600D)));
InvokeC(InvokeC(t_821, "e", ref _mc823[384], ((V)("blink"))), "to", ref _mc823[385], ((V)(400D)), Lit(ref _sh[356], _ln[356], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.3))), ((V)("io")));
a_822 = GetC(t_821, "t", ref _ic824[142]);
Invoke(t_821, "osc", ((V)(1000D)), ((V)(6D)), Lit(ref _sh[357], _ln[357], ((V)(34D))), Lit(ref _sh[358], _ln[358], ((V)((-34D)))), ((V)("io")));
InvokeC(InvokeC(t_821, "at", ref _mc823[386], a_822), "to", ref _mc823[387], ((V)(1000D)), Lit(ref _sh[359], _ln[359], ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_821, "rest", ref _mc823[388], ((V)(450D))), "done", ref _mc823[389]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Ears shoot up, skids backwards, one big boof, a head tilt - then his stub tail starts going."))), Arr(Call(Fn((V _arrowThis831, int _argc825, V _a827, V _a828, V _a829, V _a830, V[] _rest826) => {
MC[] _mc833 = _mc;
V t_832 = default;
t_832 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_832, "to", ref _mc833[390], ((V)(300D)), Lit(ref _sh[361], _ln[361], ((V)((-0.3))), ((V)(0.1)), ((V)((-12D))), ((V)((-12D))), ((V)(0.6))), ((V)("io"))), "to", ref _mc833[391], ((V)(400D)), Lit(ref _sh[360], _ln[360], ((V)((-0.36))), ((V)(0.13)), ((V)(0.8)), ((V)(0.5)), ((V)(0.9))), ((V)("io")));
InvokeC(t_832, "to", ref _mc833[392], ((V)(300D)), Lit(ref _sh[362], _ln[362], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.85))), ((V)("io")));
InvokeC(t_832, "to", ref _mc833[393], ((V)(220D)), Lit(ref _sh[363], _ln[363], ((V)(0.06)), ((V)((-0.1))), ((V)(1D))), ((V)("io")));
Invoke(t_832, "em", ((V)(900D)), ((V)(130D)), ((V)("dust")), ((V)("body")), ((V)(1D)));
Call(shake_22, V.Undef, t_832, Lit(ref _sh[364], _ln[364], ((V)(110D)), ((V)(0.4)), ((V)(5D)), ((V)(14D)), ((V)(0.3)), ((V)(1.2)), ((V)(36D))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_832, "to", ref _mc833[394], ((V)(220D)), Lit(ref _sh[367], _ln[367], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc833[395], ((V)("blink"))), "to", ref _mc833[396], ((V)(150D)), Lit(ref _sh[366], _ln[366], ((V)((-7D)))), ((V)("o"))), "to", ref _mc833[397], ((V)(200D)), Lit(ref _sh[365], _ln[365], ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(0.6))), ((V)("io"))), "wait", ref _mc833[398], ((V)(500D)));
return InvokeC(InvokeC(t_832, "rest", ref _mc833[399], ((V)(450D))), "done", ref _mc833[400], Lit(ref _sh[368], _ln[368], ((V)(0D)), ((V)(0.6))));
return default;
}, 0, "", true), V.Undef), ((V)("Stretch and shake")), ((V)("A play-bow stretch with a little yawn, then a wet-dog shake: he braces, his head twists left and right with his body following a moment later, it builds up and dies away with his ears flapping, then a happy blink."))), Arr(Call(Fn((V _arrowThis840, int _argc834, V _a836, V _a837, V _a838, V _a839, V[] _rest835) => {
MC[] _mc842 = _mc;
IC[] _ic843 = _ic;
V t_841 = default;
t_841 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_841, "to", ref _mc842[401], ((V)(150D)), Lit(ref _sh[370], _ln[370], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc842[402], ((V)(340D)), Lit(ref _sh[369], _ln[369], ((V)(0.42)), ((V)(0.9)), ((V)(24D)), ((V)(24D)), ((V)(12D)), ((V)(12D))), ((V)("io"))), "wait", ref _mc842[403], ((V)(400D)));
InvokeC(t_841, "to", ref _mc842[404], ((V)(120D)), Lit(ref _sh[371], _ln[371], ((V)((-0.22))), ((V)((-4D))), ((V)((-4D))), ((V)((-8D))), ((V)((-8D))), ((V)(0D)), ((V)(1D)), ((V)(0.4)), ((V)(0.6))), ((V)("o")));
Call(jelly_23, V.Undef, t_841, ((V)(0.12)), ((V)(3D)), ((V)(220D)));
InvokeC(t_841, "to", ref _mc842[405], ((V)(160D)), Lit(ref _sh[372], _ln[372], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Object_assign(InvokeC(t_841, "loop", ref _mc842[406]), Lit(ref _sh[373], _ln[373], ((V)((ToNum(GetC(t_841, "t", ref _ic843[143])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed flat like bread dough, then springs back with a doughy wobble."))), Lit(ref _sh[374], _ln[374], ((V)(0.5)), ((V)(0.2))), Lit(ref _sh[376], _ln[376], ((V)(1100D)), Lit(ref _sh[375], _ln[375], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.22))), ((V)("o"))), Arr(((V)(230D)), ((V)(0.12)), ((V)("io"))), Arr(((V)(350D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(470D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(600D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(3D)), ((V)("o"))), Arr(((V)(270D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)(34D))), Arr(((V)(200D)), ((V)((-34D)))), Arr(((V)(300D)), ((V)(34D))), Arr(((V)(400D)), ((V)((-34D)))), Arr(((V)(500D)), ((V)(30D))), Arr(((V)(600D)), ((V)((-20D)))), Arr(((V)(750D)), ((V)(0D)))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(1D)), ((V)("o"))), Arr(((V)(800D)), ((V)(1D))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))))), ref _ic215[144]);
popcorn_30 = Fn((V _arrowThis854, int _argc844, V t_850, V h_851, V d_852, V len_853, V[] _rest845) => {
MC[] _mc859 = _mc;
IC[] _ic857 = _ic;
V a_855 = default;
V b_856 = default;
a_855 = GetC(t_850, "t", ref _ic857[145]);
len_853 = (len_853 is var _t858 && Truthy(_t858) ? _t858 : ((V)(520D)));
InvokeC(InvokeC(t_850, "to", ref _mc859[407], ((V)((ToNum(len_853) * 0.4))), Lit(ref _sh[379], _ln[379], h_851, ((V)((ToNum(d_852) * 14D))), ((V)((ToNum(d_852) * 0.35)))), ((V)("o"))), "to", ref _mc859[408], ((V)((ToNum(len_853) * 0.4))), Lit(ref _sh[378], _ln[378], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
b_856 = GetC(t_850, "t", ref _ic857[146]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_850, "at", ref _mc859[409], a_855), "to", ref _mc859[410], ((V)(60D)), Lit(ref _sh[384], _ln[384], ((V)((-0.14)))), ((V)("o"))), "to", ref _mc859[411], ((V)(((ToNum(len_853) * 0.8) - 60D))), Lit(ref _sh[383], _ln[383], ((V)((-0.05)))), ((V)("io"))), "to", ref _mc859[412], ((V)(90D)), Lit(ref _sh[382], _ln[382], ((V)(0.14))), ((V)("o"))), "to", ref _mc859[413], ((V)((((ToNum(len_853) * 0.2) - 90D) + 60D))), Lit(ref _sh[381], _ln[381], ((V)((-0.03)))), ((V)("io"))), "to", ref _mc859[414], ((V)(140D)), Lit(ref _sh[380], _ln[380], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_850, "at", ref _mc859[415], b_856), "wait", ref _mc859[416], ((V)(((ToNum(len_853) * 0.2) + 200D))));
return default;
}, 4, "", true);
SetC(MOVES_29, "poppy", Lit(ref _sh[433], _ln[433], Arr(Call(Fn((V _arrowThis866, int _argc860, V _a862, V _a863, V _a864, V _a865, V[] _rest861) => {
MC[] _mc870 = _mc;
IC[] _ic871 = _ic;
V t_867 = default;
double B_868 = 0;
V a_869 = default;
t_867 = Call(TL_12, V.Undef, Lit(ref _sh[385], _ln[385], ((V)(0.7))));
B_868 = 500D;
InvokeC(t_867, "e", ref _mc870[417], ((V)("emit")), ((V)("note")), ((V)("head")));
a_869 = GetC(t_867, "t", ref _ic871[147]);
Call(steps_19, V.Undef, t_867, ((V)((3D * B_868))), ((V)(12D)), ((V)(1.8)));
InvokeC(t_867, "at", ref _mc870[418], a_869);
Call(swing_20, V.Undef, t_867, ((V)((3D * B_868))), ((V)(5D)), Lit(ref _sh[386], _ln[386], ((V)(1.5)), ((V)((-0.05)))));
InvokeC(Invoke(InvokeC(t_867, "at", ref _mc870[419], a_869), "osc", ((V)((3D * B_868))), ((V)(12D)), Lit(ref _sh[387], _ln[387], ((V)(0.02))), Lit(ref _sh[388], _ln[388], ((V)(0D))), ((V)("o"))), "at", ref _mc870[420], Add(a_869, ((V)((3D * B_868)))));
InvokeC(InvokeC(InvokeC(InvokeC(t_867, "to", ref _mc870[421], ((V)(140D)), Lit(ref _sh[391], _ln[391], ((V)(0.22)), ((V)(0.65)), ((V)(0.75)), ((V)((-0.04)))), ((V)("o"))), "e", ref _mc870[422], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc870[423], ((V)(200D)), Lit(ref _sh[390], _ln[390], ((V)(0.18)), ((V)(0.5))), ((V)("io"))), "to", ref _mc870[424], ((V)(160D)), Lit(ref _sh[389], _ln[389], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
InvokeC(t_867, "to", ref _mc870[425], ((V)(80D)), Lit(ref _sh[392], _ln[392], ((V)(0.6))), ((V)("o")));
Call(popcorn_30, V.Undef, t_867, ((V)(11D)), ((V)(1D)));
InvokeC(t_867, "wait", ref _mc870[426], ((V)(80D)));
Call(popcorn_30, V.Undef, t_867, ((V)(9D)), ((V)((-1D))), ((V)(480D)));
InvokeC(t_867, "wait", ref _mc870[427], ((V)(260D)));
Call(popcorn_30, V.Undef, t_867, ((V)(12D)), ((V)(1D)), ((V)(540D)));
InvokeC(t_867, "to", ref _mc870[428], ((V)(100D)), Lit(ref _sh[393], _ln[393], ((V)(0D)), ((V)(1D))), ((V)("io")));
{
double i_872 = 0;
i_872 = 0D;
while (true) {
if (!((i_872 < 4D))) break;
InvokeC(InvokeC(InvokeC(t_867, "to", ref _mc870[429], ((V)(140D)), Lit(ref _sh[395], _ln[395], ((V)(0.18)), ((V)(0.6)), ((V)(0.75)), ((V)((-0.04))), ((V)(1D))), ((V)("o"))), "e", ref _mc870[430], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc870[431], ((V)(360D)), Lit(ref _sh[394], _ln[394], ((V)(((-0.04) * ((i_872 < 3D) ? 1D : 0D)))), ((V)(0D)), ((V)(1D)), ((V)((0.03 * ((i_872 < 3D) ? 1D : 0D)))), ((V)(0D))), ((V)("io")));
i_872++;
}
}
a_869 = GetC(t_867, "t", ref _ic871[148]);
InvokeC(InvokeC(t_867, "to", ref _mc870[432], ((V)(1500D)), Lit(ref _sh[397], _ln[397], ((V)(360D))), ((V)("io"))), "to", ref _mc870[433], ((V)(1D)), Lit(ref _sh[396], _ln[396], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(InvokeC(InvokeC(t_867, "at", ref _mc870[434], a_869), "to", ref _mc870[435], ((V)(300D)), Lit(ref _sh[399], _ln[399], ((V)(2.5)), ((V)(4D)), ((V)((-0.12)))), ((V)("io"))), "wait", ref _mc870[436], ((V)(900D))), "to", ref _mc870[437], ((V)(300D)), Lit(ref _sh[398], _ln[398], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_867, "at", ref _mc870[438], a_869);
Call(steps_19, V.Undef, t_867, ((V)(1500D)), ((V)(10D)), ((V)(2.4)));
InvokeC(t_867, "at", ref _mc870[439], Add(a_869, ((V)(1501D))));
Call(popcorn_30, V.Undef, t_867, ((V)(14D)), ((V)((-1D))), ((V)(600D)));
a_869 = GetC(t_867, "t", ref _ic871[149]);
Call(swing_20, V.Undef, t_867, ((V)(1400D)), ((V)(3D)), Lit(ref _sh[400], _ln[400], ((V)(5D)), ((V)(1.5)), ((V)(2.5)), ((V)((-2D)))));
InvokeC(InvokeC(InvokeC(InvokeC(t_867, "at", ref _mc870[440], Add(a_869, ((V)(600D)))), "to", ref _mc870[441], ((V)(120D)), Lit(ref _sh[402], _ln[402], ((V)(1D))), ((V)("o"))), "to", ref _mc870[442], ((V)(260D)), Lit(ref _sh[401], _ln[401], ((V)(0D))), ((V)("io"))), "at", ref _mc870[443], Add(a_869, ((V)(1400D))));
InvokeC(t_867, "to", ref _mc870[444], ((V)(150D)), Lit(ref _sh[403], _ln[403], ((V)(0D)), ((V)(0.7))), ((V)("io")));
return InvokeC(t_867, "loop", ref _mc870[445], Lit(ref _sh[404], _ln[404], ((V)(0.8))));
return default;
}, 0, "", true), V.Undef), ((V)("Popcorn Bounce")), ((V)("Pitter-patter feet, a wheek, three sudden popcorn jumps with a twist in the air, a wheek song, runs a little circle, a big popcorn and a cheeky wink."))), Arr(Call(Fn((V _arrowThis880, int _argc874, V _a876, V _a877, V _a878, V _a879, V[] _rest875) => {
MC[] _mc882 = _mc;
IC[] _ic883 = _ic;
V t_881 = default;
t_881 = Call(TL_12, V.Undef, Lit(ref _sh[405], _ln[405], ((V)(1D)), ((V)(1D))));
Call(popcorn_30, V.Undef, t_881, ((V)(10D)), ((V)(1D)));
InvokeC(t_881, "wait", ref _mc882[446], ((V)(100D)));
Call(popcorn_30, V.Undef, t_881, ((V)(12D)), ((V)((-1D))), ((V)(560D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_881, "to", ref _mc882[447], ((V)(140D)), Lit(ref _sh[407], _ln[407], ((V)(0.18)), ((V)(0.6)), ((V)(0.75))), ((V)("o"))), "e", ref _mc882[448], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc882[449], ((V)(260D)), Lit(ref _sh[406], _ln[406], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc882[450], ((V)(200D)));
return Object_assign(InvokeC(t_881, "loop", ref _mc882[451]), Lit(ref _sh[408], _ln[408], ((V)((ToNum(GetC(t_881, "t", ref _ic883[150])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Two popcorn jumps with a twist in the air and a happy wheek."))), Arr(Call(Fn((V _arrowThis890, int _argc884, V _a886, V _a887, V _a888, V _a889, V[] _rest885) => {
MC[] _mc893 = _mc;
IC[] _ic894 = _ic;
V t_891 = default;
V a_892 = default;
t_891 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_891, "wait", ref _mc893[452], ((V)(150D))), "to", ref _mc893[453], ((V)(70D)), Lit(ref _sh[409], _ln[409], ((V)(1D)), ((V)(0.06)), ((V)((-10D))), ((V)((-10D)))), ((V)("o"))), "wait", ref _mc893[454], ((V)(500D)));
a_892 = GetC(t_891, "t", ref _ic894[151]);
InvokeC(t_891, "to", ref _mc893[455], ((V)(320D)), Lit(ref _sh[410], _ln[410], ((V)((-7D))), ((V)((-2.5)))), ((V)("o")));
InvokeC(t_891, "at", ref _mc893[456], a_892);
Call(steps_19, V.Undef, t_891, ((V)(320D)), ((V)(4D)), ((V)(2.2)));
InvokeC(InvokeC(InvokeC(InvokeC(t_891, "at", ref _mc893[457], Add(a_892, ((V)(320D)))), "to", ref _mc893[458], ((V)(130D)), Lit(ref _sh[412], _ln[412], ((V)(0D)), ((V)(0.22)), ((V)(0.8)), ((V)(0.7))), ((V)("o"))), "e", ref _mc893[459], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc893[460], ((V)(300D)), Lit(ref _sh[411], _ln[411], ((V)(0D)), ((V)(0.1)), ((V)(1D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_891, "wait", ref _mc893[461], ((V)(300D))), "to", ref _mc893[462], ((V)(300D)), Lit(ref _sh[414], _ln[414], ((V)(0.7)), ((V)(0.1))), ((V)("o"))), "wait", ref _mc893[463], ((V)(300D))), "to", ref _mc893[464], ((V)(300D)), Lit(ref _sh[413], _ln[413], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)(0D))), ((V)("io")));
a_892 = GetC(t_891, "t", ref _ic894[152]);
InvokeC(t_891, "to", ref _mc893[465], ((V)(800D)), Lit(ref _sh[415], _ln[415], ((V)(0D))), ((V)("io")));
InvokeC(t_891, "at", ref _mc893[466], a_892);
Call(steps_19, V.Undef, t_891, ((V)(800D)), ((V)(6D)), ((V)(1.6)));
return InvokeC(InvokeC(InvokeC(t_891, "at", ref _mc893[467], Add(a_892, ((V)(801D)))), "rest", ref _mc893[468], ((V)(450D))), "done", ref _mc893[469]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Freezes, zips backwards on pattering feet, an alarm wheek, then creeps back."))), Arr(Call(Fn((V _arrowThis901, int _argc895, V _a897, V _a898, V _a899, V _a900, V[] _rest896) => {
MC[] _mc904 = _mc;
IC[] _ic905 = _ic;
V t_902 = default;
V a_903 = default;
t_902 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_902, "to", ref _mc904[470], ((V)(300D)), Lit(ref _sh[416], _ln[416], ((V)((-0.2))), ((V)(0.5)), ((V)(0.03))), ((V)("io"))), "e", ref _mc904[471], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(2D)));
a_903 = GetC(t_902, "t", ref _ic905[153]);
Invoke(t_902, "osc", ((V)(1600D)), ((V)(8D)), Lit(ref _sh[417], _ln[417], ((V)(0.3)), ((V)(0.75)), ((V)(0.05)), ((V)((-0.26))), ((V)(3D))), Lit(ref _sh[418], _ln[418], ((V)(0.03)), ((V)(1D)), ((V)(0.02)), ((V)((-0.16))), ((V)((-3D)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_902, "at", ref _mc904[472], Add(a_903, ((V)(400D)))), "e", ref _mc904[473], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(1D))), "at", ref _mc904[474], Add(a_903, ((V)(1000D)))), "e", ref _mc904[475], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(1D))), "at", ref _mc904[476], Add(a_903, ((V)(1600D))));
InvokeC(InvokeC(InvokeC(t_902, "to", ref _mc904[477], ((V)(200D)), Lit(ref _sh[421], _ln[421], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io"))), "to", ref _mc904[478], ((V)(140D)), Lit(ref _sh[420], _ln[420], ((V)((-18D)))), ((V)("o"))), "to", ref _mc904[479], ((V)(240D)), Lit(ref _sh[419], _ln[419], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(Invoke(t_902, "osc", ((V)(420D)), ((V)(4D)), Lit(ref _sh[424], _ln[424], ((V)(0.05)), ((V)(0.015))), Lit(ref _sh[425], _ln[425], ((V)(0D)), ((V)(0D))), ((V)("o"))), "to", ref _mc904[480], ((V)(160D)), Lit(ref _sh[423], _ln[423], ((V)(0.05)), ((V)((-0.15)))), ((V)("io"))), "to", ref _mc904[481], ((V)(200D)), Lit(ref _sh[422], _ln[422], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_902, "wait", ref _mc904[482], ((V)(300D))), "rest", ref _mc904[483], ((V)(450D))), "done", ref _mc904[484]);
return default;
}, 0, "", true), V.Undef), ((V)("Hay munch")), ((V)("Munches some hay, an ear flick, a nose twitch and a gulp."))), Arr(Call(Fn((V _arrowThis912, int _argc906, V _a908, V _a909, V _a910, V _a911, V[] _rest907) => {
MC[] _mc914 = _mc;
IC[] _ic915 = _ic;
V t_913 = default;
t_913 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_913, "to", ref _mc914[485], ((V)(130D)), Lit(ref _sh[427], _ln[427], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc914[486], ((V)(320D)), Lit(ref _sh[426], _ln[426], ((V)(0.38)), ((V)(0.55)), ((V)(0.75)), ((V)(0.6))), ((V)("io"))), "e", ref _mc914[487], ((V)("emit")), ((V)("note")), ((V)("head"))), "wait", ref _mc914[488], ((V)(400D)));
InvokeC(t_913, "to", ref _mc914[489], ((V)(10D)), Lit(ref _sh[428], _ln[428], ((V)(0D)), ((V)(1D)), ((V)(0D))));
Call(popcorn_30, V.Undef, t_913, ((V)(9D)), ((V)(1D)), ((V)(480D)));
InvokeC(t_913, "to", ref _mc914[490], ((V)(100D)), NewObj(0).V);
return Object_assign(InvokeC(t_913, "loop", ref _mc914[491]), Lit(ref _sh[429], _ln[429], ((V)((ToNum(GetC(t_913, "t", ref _ic915[154])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeaks when squeezed, then pops straight up in a popcorn jump."))), Lit(ref _sh[430], _ln[430], ((V)(0.4)), ((V)(0.8))), Lit(ref _sh[432], _ln[432], ((V)(900D)), Lit(ref _sh[431], _ln[431], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(9D)), ((V)("o"))), Arr(((V)(400D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(12D)), ((V)("o"))), Arr(((V)(400D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(400D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)((-0.14))), ((V)("o"))), Arr(((V)(380D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(460D)), ((V)(0.12)), ((V)("o"))), Arr(((V)(600D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(740D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("note")), ((V)("head")), ((V)(1D)))))), ref _ic215[155]);
SetC(MOVES_29, "duchess", Lit(ref _sh[483], _ln[483], Arr(Call(Fn((V _arrowThis922, int _argc916, V _a918, V _a919, V _a920, V _a921, V[] _rest917) => {
MC[] _mc927 = _mc;
IC[] _ic931 = _ic;
V t_923 = default;
double BAR_924 = 0;
double b3_925 = 0;
V a_926 = default;
t_923 = Call(TL_12, V.Undef, Lit(ref _sh[434], _ln[434], ((V)(0.1)), ((V)(0.3)), ((V)(0.6))));
BAR_924 = 2000D;
b3_925 = (BAR_924 / 3D);
InvokeC(t_923, "e", ref _mc927[492], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D)));
{
double j_928 = 0;
j_928 = 0D;
while (true) {
if (!((j_928 < 2D))) break;
double d_930 = 0;
d_930 = (NumTruthy(j_928) ? 1D : (-1D));
InvokeC(InvokeC(t_923, "to", ref _mc927[493], ((V)(b3_925)), Lit(ref _sh[436], _ln[436], ((V)(0.06)), ((V)((d_930 * 2.4))), ((V)((d_930 * 3D))), ((V)((d_930 * 2D))), ((V)(((-d_930) * 1.5))), ((V)(0D)), ((V)((d_930 * 14D))), ((V)((40D + (j_928 * 6D)))), ((V)((-2D)))), ((V)("io"))), "to", ref _mc927[494], ((V)((b3_925 * 2D))), Lit(ref _sh[435], _ln[435], ((V)((-0.03))), ((V)(1.6)), ((V)((d_930 * 1.4))), ((V)((d_930 * 0.6)))), ((V)("io")));
j_928++;
}
}
InvokeC(t_923, "to", ref _mc927[495], ((V)(600D)), Lit(ref _sh[437], _ln[437], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(72D)), ((V)(72D)), ((V)(0D)), ((V)(0.15))), ((V)("io")));
a_926 = GetC(t_923, "t", ref _ic931[156]);
InvokeC(InvokeC(t_923, "to", ref _mc927[496], ((V)(2400D)), Lit(ref _sh[439], _ln[439], ((V)(360D))), ((V)("io"))), "to", ref _mc927[497], ((V)(1D)), Lit(ref _sh[438], _ln[438], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(InvokeC(t_923, "at", ref _mc927[498], a_926), "to", ref _mc927[499], ((V)(1200D)), Lit(ref _sh[441], _ln[441], ((V)(3D)), ((V)((-0.04))), ((V)(0.5))), ((V)("io"))), "to", ref _mc927[500], ((V)(1200D)), Lit(ref _sh[440], _ln[440], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_923, "at", ref _mc927[501], Add(a_926, ((V)(600D)))), "e", ref _mc927[502], ((V)("emit")), ((V)("spark")), ((V)("body")), ((V)(3D))), "at", ref _mc927[503], Add(a_926, ((V)(2401D)))), "to", ref _mc927[504], ((V)(1000D)), Lit(ref _sh[442], _ln[442], ((V)(0D)), ((V)(0D)), ((V)(0.3))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_923, "to", ref _mc927[505], ((V)(500D)), Lit(ref _sh[445], _ln[445], ((V)(100D)), ((V)((-4D))), ((V)((-3D)))), ((V)("io"))), "to", ref _mc927[506], ((V)(500D)), Lit(ref _sh[444], _ln[444], ((V)(126D)), ((V)(3D)), ((V)((-6D)))), ((V)("io"))), "to", ref _mc927[507], ((V)(400D)), Lit(ref _sh[443], _ln[443], ((V)(92D)), ((V)(0D)), ((V)((-2D)))), ((V)("io")));
a_926 = GetC(t_923, "t", ref _ic931[157]);
Call(look_21, V.Undef, t_923, ((V)(0D)), ((V)(0.5)), Lit(ref _sh[446], _ln[446], ((V)(0.7)), ((V)(240D)), ((V)(280D))));
InvokeC(InvokeC(InvokeC(t_923, "at", ref _mc927[508], Add(a_926, ((V)(1130D)))), "to", ref _mc927[509], ((V)(600D)), Lit(ref _sh[448], _ln[448], ((V)(1D))), ((V)("io"))), "to", ref _mc927[510], ((V)(600D)), Lit(ref _sh[447], _ln[447], ((V)(0.3))), ((V)("io")));
InvokeC(InvokeC(t_923, "at", ref _mc927[511], Add(Add(a_926, ((V)(1130D))), ((V)(1200D)))), "to", ref _mc927[512], ((V)(500D)), Lit(ref _sh[449], _ln[449], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_923, "to", ref _mc927[513], ((V)(700D)), Lit(ref _sh[451], _ln[451], ((V)(2.2)), ((V)(0.14)), ((V)((-0.16))), ((V)((-14D))), ((V)((-14D))), ((V)(0.8)), ((V)(0.6))), ((V)("io"))), "wait", ref _mc927[514], ((V)(400D))), "to", ref _mc927[515], ((V)(Max(300D, (12000D - ToNum(GetC(t_923, "t", ref _ic931[158])))))), Lit(ref _sh[450], _ln[450], ((V)(0D)), ((V)(0D)), ((V)(0.1)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3))), ((V)("io")));
return InvokeC(t_923, "loop", ref _mc927[516], Lit(ref _sh[452], _ln[452], ((V)(0.3)), ((V)(0.8))));
return default;
}, 0, "", true), V.Undef), ((V)("Royal Sway")), ((V)("A slow waltz sway with one paw raised daintily, an elegant twirl with sparkles, a paw flourish, a slow cat blink at you over her shoulder, and a curtsy."))), Arr(Call(Fn((V _arrowThis938, int _argc932, V _a934, V _a935, V _a936, V _a937, V[] _rest933) => {
MC[] _mc940 = _mc;
IC[] _ic941 = _ic;
V t_939 = default;
t_939 = Call(TL_12, V.Undef, Lit(ref _sh[453], _ln[453], ((V)(0.12)), ((V)(0.9)), ((V)(0.35))));
InvokeC(InvokeC(t_939, "to", ref _mc940[517], ((V)(500D)), Lit(ref _sh[455], _ln[455], ((V)(1.6)), ((V)(2D)), ((V)(1.5)), ((V)(14D)), ((V)(0.4))), ((V)("io"))), "to", ref _mc940[518], ((V)(500D)), Lit(ref _sh[454], _ln[454], ((V)((-1.6))), ((V)((-2D))), ((V)((-1.5))), ((V)((-14D))), ((V)(0.1))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_939, "to", ref _mc940[519], ((V)(500D)), Lit(ref _sh[457], _ln[457], ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc940[520], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "to", ref _mc940[521], ((V)(600D)), Lit(ref _sh[456], _ln[456], ((V)(0.35))), ((V)("io"))), "wait", ref _mc940[522], ((V)(300D)));
return Object_assign(InvokeC(t_939, "loop", ref _mc940[523]), Lit(ref _sh[458], _ln[458], ((V)((ToNum(GetC(t_939, "t", ref _ic941[159])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Pleased: chin up, a gentle sway with her tail curling, a slow cat blink and a heart."))), Arr(Call(Fn((V _arrowThis948, int _argc942, V _a944, V _a945, V _a946, V _a947, V[] _rest943) => {
MC[] _mc950 = _mc;
V t_949 = default;
t_949 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_949, "wait", ref _mc950[524], ((V)(150D))), "to", ref _mc950[525], ((V)(120D)), Lit(ref _sh[461], _ln[461], ((V)(1D)), ((V)(0.05))), ((V)("o"))), "to", ref _mc950[526], ((V)(380D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-8D)))), Lit(ref _sh[460], _ln[460], ((V)((-4D))), ((V)((-3D))), ((V)(0.24)), ((V)(0.35)), ((V)(0.6)), ((V)(10D)), ((V)(0D)))), ((V)("o"))), "wait", ref _mc950[527], ((V)(700D))), "e", ref _mc950[528], ((V)("blink"))), "to", ref _mc950[529], ((V)(500D)), Lit(ref _sh[459], _ln[459], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_949, "to", ref _mc950[530], ((V)(400D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-2D))))), ((V)("io"))), "to", ref _mc950[531], ((V)(400D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-8D))))), ((V)("io"))), "to", ref _mc950[532], ((V)(300D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-2D))))), ((V)("io")));
InvokeC(InvokeC(t_949, "to", ref _mc950[533], ((V)(500D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[462], _ln[462], ((V)(0D)), ((V)(0.6)), ((V)(0.3)), ((V)(0.4)), ((V)(0.5)), ((V)((-3D))))), ((V)("io"))), "wait", ref _mc950[534], ((V)(700D)));
InvokeC(t_949, "to", ref _mc950[535], ((V)(600D)), Lit(ref _sh[463], _ln[463], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_949, "rest", ref _mc950[536], ((V)(500D))), "done", ref _mc950[537]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Draws back with a paw to her chest, then composes herself, smooths her fur and turns away with a dignified hmph."))), Arr(Call(Fn((V _arrowThis957, int _argc951, V _a953, V _a954, V _a955, V _a956, V[] _rest952) => {
MC[] _mc959 = _mc;
V t_958 = default;
t_958 = Call(TL_12, V.Undef);
InvokeC(t_958, "to", ref _mc959[538], ((V)(450D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-6D)))), Lit(ref _sh[464], _ln[464], ((V)(18D)), ((V)((-0.14))), ((V)(0.7)), ((V)(3D)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_958, "to", ref _mc959[539], ((V)(220D)), Lit(ref _sh[467], _ln[467], ((V)((-10D))), ((V)((-5D)))), ((V)("io"))), "to", ref _mc959[540], ((V)(220D)), Lit(ref _sh[466], _ln[466], ((V)((-6D))), ((V)((-6D)))), ((V)("io"))), "to", ref _mc959[541], ((V)(200D)), Lit(ref _sh[465], _ln[465], ((V)((-9D))), ((V)((-6D)))), ((V)("io"))), "wait", ref _mc959[542], ((V)(200D)));
Invoke(InvokeC(t_958, "to", ref _mc959[543], ((V)(450D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-15D)))), Lit(ref _sh[470], _ln[470], ((V)(20D)), ((V)(0.3)), ((V)((-0.08))))), ((V)("io"))), "osc", ((V)(700D)), ((V)(2D)), Lit(ref _sh[468], _ln[468], ((V)(0.8)), ((V)(0.12))), Lit(ref _sh[469], _ln[469], ((V)(0.1)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_958, "to", ref _mc959[544], ((V)(400D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[471], _ln[471], ((V)(0D)), ((V)(0D)), ((V)(0.18)), ((V)(0.5)), ((V)(0.8)), ((V)(0D)))), ((V)("io"))), "wait", ref _mc959[545], ((V)(600D)));
return InvokeC(InvokeC(t_958, "rest", ref _mc959[546], ((V)(600D))), "done", ref _mc959[547]);
return default;
}, 0, "", true), V.Undef), ((V)("Fixes her bow")), ((V)("Looks down and sets her bow straight with a paw, licks the paw, lifts her chin."))), Arr(Call(Fn((V _arrowThis966, int _argc960, V _a962, V _a963, V _a964, V _a965, V[] _rest961) => {
MC[] _mc968 = _mc;
IC[] _ic969 = _ic;
V t_967 = default;
t_967 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_967, "to", ref _mc968[548], ((V)(150D)), Lit(ref _sh[474], _ln[474], ((V)((-0.04)))), ((V)("o"))), "to", ref _mc968[549], ((V)(380D)), Lit(ref _sh[473], _ln[473], ((V)(0.34)), ((V)(0.8)), ((V)(0.4)), ((V)(14D)), ((V)(14D))), ((V)("io"))), "to", ref _mc968[550], ((V)(300D)), Lit(ref _sh[472], _ln[472], ((V)(0D)), ((V)(0.8)), ((V)(0D)), ((V)(0.6))), ((V)("io")));
InvokeC(InvokeC(t_967, "to", ref _mc968[551], ((V)(140D)), Lit(ref _sh[476], _ln[476], ((V)((-0.12))), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "to", ref _mc968[552], ((V)(180D)), Lit(ref _sh[475], _ln[475], ((V)(0.04))), ((V)("io")));
Call(shake_22, V.Undef, t_967, Lit(ref _sh[477], _ln[477], ((V)(95D)), Arr(((V)(0.5)), ((V)(1D)), ((V)(0.7)), ((V)(0.35))), ((V)(0.12)), ((V)(2D)), ((V)(6D)), ((V)(0.45))));
InvokeC(t_967, "to", ref _mc968[553], ((V)(200D)), Lit(ref _sh[478], _ln[478], ((V)(0D)), ((V)(0D))), ((V)("io")));
return Object_assign(InvokeC(t_967, "loop", ref _mc968[554]), Lit(ref _sh[479], _ln[479], ((V)((ToNum(GetC(t_967, "t", ref _ic969[160])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Not amused at first, then eyes close and she quite likes it; fluffs herself back up."))), Lit(ref _sh[480], _ln[480], ((V)(0.5)), ((V)(0.15))), Lit(ref _sh[482], _ln[482], ((V)(1100D)), Lit(ref _sh[481], _ln[481], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(140D)), ((V)((-0.12))), ((V)("o"))), Arr(((V)(320D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(480D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(0D))), Arr(((V)(580D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(680D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(780D)), ((V)(0.25)), ((V)("io"))), Arr(((V)(880D)), ((V)((-0.1))), ((V)("io"))), Arr(((V)(980D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.18)), ((V)("io"))), Arr(((V)(800D)), ((V)(0.18))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.5)), ((V)("io"))), Arr(((V)(800D)), ((V)(0.5))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("spark")), ((V)("head")), ((V)(2D)))))), ref _ic215[161]);
SetC(MOVES_29, "mamapaws", Lit(ref _sh[535], _ln[535], Arr(Call(Fn((V _arrowThis976, int _argc970, V _a972, V _a973, V _a974, V _a975, V[] _rest971) => {
MC[] _mc982 = _mc;
IC[] _ic983 = _ic;
V P_977 = default;
V t_978 = default;
double B_979 = 0;
V a_980 = default;
V e_981 = default;
P_977 = Call(both_15, V.Undef, ((V)(6D)), ((V)((-6D))));
t_978 = Call(TL_12, V.Undef, Call(o_16, V.Undef, P_977, Lit(ref _sh[484], _ln[484], ((V)(0.85)))));
B_979 = 600D;
InvokeC(t_978, "e", ref _mc982[555], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
a_980 = GetC(t_978, "t", ref _ic983[162]);
Call(swing_20, V.Undef, t_978, ((V)((4D * B_979))), ((V)(3D)), Lit(ref _sh[485], _ln[485], ((V)(2D)), ((V)(3D)), ((V)(2.5)), ((V)((-2D))), ((V)(0.03))));
InvokeC(InvokeC(InvokeC(t_978, "at", ref _mc982[556], a_980), "to", ref _mc982[557], ((V)(400D)), Lit(ref _sh[486], _ln[486], ((V)(0.9))), ((V)("io"))), "at", ref _mc982[558], Add(a_980, ((V)((4D * B_979)))));
a_980 = GetC(t_978, "t", ref _ic983[163]);
{
double i_984 = 0;
i_984 = 0D;
while (true) {
if (!((i_984 < 4D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_978, "to", ref _mc982[559], ((V)(160D)), Lit(ref _sh[490], _ln[490], ((V)(0.13))), ((V)("io"))), "to", ref _mc982[560], ((V)(200D)), Lit(ref _sh[489], _ln[489], ((V)((-0.06)))), ((V)("o"))), "to", ref _mc982[561], ((V)(140D)), Lit(ref _sh[488], _ln[488], ((V)(0.035))), ((V)("io"))), "to", ref _mc982[562], ((V)(100D)), Lit(ref _sh[487], _ln[487], ((V)(0D))), ((V)("io")));
i_984++;
}
}
e_981 = GetC(t_978, "t", ref _ic983[164]);
InvokeC(t_978, "at", ref _mc982[563], a_980);
Call(swing_20, V.Undef, t_978, ((V)((8D * B_979))), ((V)(23D)), Lit(ref _sh[491], _ln[491], ((V)(24D))));
InvokeC(t_978, "at", ref _mc982[564], e_981);
InvokeC(Invoke(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_978, "e", ref _mc982[565], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc982[566], ((V)(500D)), Lit(ref _sh[498], _ln[498], ((V)((-0.35))), ((V)((-0.06))), ((V)((-0.22))), ((V)((-6D))), ((V)(0.7)), ((V)((-0.3))), ((V)(0D))), ((V)("io"))), "osc", ((V)(500D)), ((V)(1D)), Lit(ref _sh[496], _ln[496], ((V)((-9D)))), Lit(ref _sh[497], _ln[497], ((V)((-5D)))), ((V)("io"))), "e", ref _mc982[567], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "to", ref _mc982[568], ((V)(600D)), Lit(ref _sh[495], _ln[495], ((V)(0.35)), ((V)(0.06)), ((V)(6D)), ((V)(0.3))), ((V)("io"))), "osc", ((V)(500D)), ((V)(1D)), Lit(ref _sh[493], _ln[493], ((V)(9D))), Lit(ref _sh[494], _ln[494], ((V)(5D))), ((V)("io"))), "to", ref _mc982[569], ((V)(300D)), Lit(ref _sh[492], _ln[492], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.9))), ((V)("io")));
Call(jump_18, V.Undef, t_978, Lit(ref _sh[499], _ln[499], ((V)(5D)), ((V)(260D)), ((V)(260D)), ((V)(0.12)), ((V)(0D)), (true ? V.True : V.False)));
Call(land_24, V.Undef, t_978, ((V)(0.1)), ((V)(4D)), ((V)(280D)));
a_980 = GetC(t_978, "t", ref _ic983[165]);
Invoke(InvokeC(t_978, "to", ref _mc982[570], ((V)(400D)), Call(o_16, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[502], _ln[502], ((V)(118D)), ((V)((-3D))))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[500], _ln[500], ((V)(104D))), Lit(ref _sh[501], _ln[501], ((V)(130D))), ((V)("io")));
e_981 = GetC(t_978, "t", ref _ic983[166]);
InvokeC(t_978, "at", ref _mc982[571], a_980);
Call(swing_20, V.Undef, t_978, ((V)(1600D)), ((V)(1D)), Lit(ref _sh[503], _ln[503], ((V)(2.5)), ((V)(3D)), ((V)(3D))));
InvokeC(t_978, "at", ref _mc982[572], e_981);
InvokeC(t_978, "to", ref _mc982[573], ((V)(500D)), Call(o_16, V.Undef, P_977, Lit(ref _sh[504], _ln[504], ((V)(0D)), ((V)(0D)))), ((V)("io")));
return InvokeC(t_978, "loop", ref _mc982[574], Lit(ref _sh[505], _ln[505], ((V)(0.4))));
return default;
}, 0, "", true), V.Undef), ((V)("Puppy Pile Jelly")), ((V)("A soft jelly sway rocking her pup, wobbly jelly bounces, shows the pup off with nuzzles and hearts, a careful little hop and a wave - the pup dances along."))), Arr(Call(Fn((V _arrowThis992, int _argc986, V _a988, V _a989, V _a990, V _a991, V[] _rest987) => {
MC[] _mc998 = _mc;
IC[] _ic999 = _ic;
V P_993 = default;
V t_994 = default;
V L_995 = default;
P_993 = Call(both_15, V.Undef, ((V)(6D)), ((V)((-6D))));
t_994 = Call(TL_12, V.Undef, Call(o_16, V.Undef, P_993, Lit(ref _sh[506], _ln[506], ((V)(1D)), ((V)(1D)))));
{
double i_996 = 0;
i_996 = 0D;
while (true) {
if (!((i_996 < 2D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_994, "to", ref _mc998[575], ((V)(200D)), Lit(ref _sh[510], _ln[510], ((V)(0.12))), ((V)("io"))), "to", ref _mc998[576], ((V)(240D)), Lit(ref _sh[509], _ln[509], ((V)((-0.06))), ((V)(2D))), ((V)("o"))), "to", ref _mc998[577], ((V)(200D)), Lit(ref _sh[508], _ln[508], ((V)(0.04)), ((V)(0D))), ((V)("i"))), "to", ref _mc998[578], ((V)(200D)), Lit(ref _sh[507], _ln[507], ((V)(0D))), ((V)("io")));
i_996++;
}
}
InvokeC(InvokeC(InvokeC(t_994, "to", ref _mc998[579], ((V)(400D)), Lit(ref _sh[512], _ln[512], ((V)((-0.2))), ((V)((-5D))), ((V)(0.6))), ((V)("io"))), "e", ref _mc998[580], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))), "to", ref _mc998[581], ((V)(400D)), Lit(ref _sh[511], _ln[511], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
L_995 = GetC(t_994, "t", ref _ic999[167]);
InvokeC(t_994, "at", ref _mc998[582], ((V)(0D)));
Call(swing_20, V.Undef, t_994, L_995, ((V)(11D)), Lit(ref _sh[513], _ln[513], ((V)(26D))));
InvokeC(t_994, "at", ref _mc998[583], L_995);
return Object_assign(InvokeC(t_994, "loop", ref _mc998[584]), Lit(ref _sh[514], _ln[514], ((V)((ToNum(L_995) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Soft happy bounces, hugs her pup close, hearts, tail wagging."))), Arr(Call(Fn((V _arrowThis1006, int _argc1000, V _a1002, V _a1003, V _a1004, V _a1005, V[] _rest1001) => {
MC[] _mc1009 = _mc;
IC[] _ic1010 = _ic;
V t_1007 = default;
V a_1008 = default;
t_1007 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_1007, "wait", ref _mc1009[585], ((V)(150D))), "to", ref _mc1009[586], ((V)(100D)), Lit(ref _sh[515], _ln[515], ((V)(1D)), ((V)((-10D))), ((V)((-10D))), ((V)(0.05))), ((V)("o")));
InvokeC(t_1007, "to", ref _mc1009[587], ((V)(380D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(8D)), ((V)((-6D)))), Lit(ref _sh[516], _ln[516], ((V)((-0.45))), ((V)((-0.08))), ((V)(0.08)), ((V)((-1.5))), ((V)((-1.5))))), ((V)("io")));
Call(look_21, V.Undef, t_1007, ((V)(0D)), ((V)((-0.5))), Lit(ref _sh[517], _ln[517], ((V)(0.4))));
InvokeC(t_1007, "wait", ref _mc1009[588], ((V)(200D)));
a_1008 = GetC(t_1007, "t", ref _ic1010[168]);
InvokeC(InvokeC(InvokeC(t_1007, "to", ref _mc1009[589], ((V)(500D)), Lit(ref _sh[519], _ln[519], ((V)(0.45)), ((V)(0.9))), ((V)("io"))), "wait", ref _mc1009[590], ((V)(400D))), "to", ref _mc1009[591], ((V)(400D)), Lit(ref _sh[518], _ln[518], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_1007, "at", ref _mc1009[592], Add(a_1008, ((V)(1300D))));
InvokeC(InvokeC(InvokeC(t_1007, "to", ref _mc1009[593], ((V)(700D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-6D)))), Lit(ref _sh[522], _ln[522], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-0.06))), ((V)(0D)), ((V)(0D)), ((V)(0.7)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "to", ref _mc1009[594], ((V)(500D)), Lit(ref _sh[521], _ln[521], ((V)(0.03)), ((V)(0D)), ((V)(0.8))), ((V)("io"))), "to", ref _mc1009[595], ((V)(300D)), Lit(ref _sh[520], _ln[520], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_1007, "rest", ref _mc1009[596], ((V)(500D))), "done", ref _mc1009[597]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Turns to shield her pup, ears up, checks around, then a big relieved sigh."))), Arr(Call(Fn((V _arrowThis1017, int _argc1011, V _a1013, V _a1014, V _a1015, V _a1016, V[] _rest1012) => {
MC[] _mc1019 = _mc;
V t_1018 = default;
t_1018 = Call(TL_12, V.Undef);
InvokeC(t_1018, "to", ref _mc1019[598], ((V)(600D)), Lit(ref _sh[523], _ln[523], ((V)((-0.28))), ((V)(0.8)), ((V)((-4D))), ((V)(0.7))), ((V)("io")));
InvokeC(Invoke(t_1018, "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[524], _ln[524], ((V)((-9D))), ((V)(0.8)), ((V)(1.5)), ((V)(0.6))), Lit(ref _sh[525], _ln[525], ((V)((-3D))), ((V)((-0.8))), ((V)((-1.5))), ((V)(0.2))), ((V)("io"))), "e", ref _mc1019[599], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
InvokeC(InvokeC(t_1018, "to", ref _mc1019[600], ((V)(500D)), Lit(ref _sh[526], _ln[526], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc1019[601], ((V)(400D)));
return InvokeC(InvokeC(t_1018, "rest", ref _mc1019[602], ((V)(500D))), "done", ref _mc1019[603]);
return default;
}, 0, "", true), V.Undef), ((V)("Nuzzle the pup")), ((V)("Looks down at her pup, nuzzles it and rocks it gently, a heart."))), Arr(Call(Fn((V _arrowThis1026, int _argc1020, V _a1022, V _a1023, V _a1024, V _a1025, V[] _rest1021) => {
MC[] _mc1028 = _mc;
IC[] _ic1029 = _ic;
V t_1027 = default;
t_1027 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_1027, "to", ref _mc1028[604], ((V)(160D)), Lit(ref _sh[528], _ln[528], ((V)((-0.04)))), ((V)("o"))), "to", ref _mc1028[605], ((V)(400D)), Lit(ref _sh[527], _ln[527], ((V)(0.36)), ((V)(0.9)), ((V)(5D)), ((V)(5D))), ((V)("io"))), "wait", ref _mc1028[606], ((V)(400D)));
InvokeC(t_1027, "to", ref _mc1028[607], ((V)(150D)), Lit(ref _sh[529], _ln[529], ((V)((-0.14))), ((V)(0D)), ((V)(1D)), ((V)((-6D))), ((V)((-6D)))), ((V)("o")));
Call(jelly_23, V.Undef, t_1027, ((V)(0.12)), ((V)(4D)), ((V)(300D)));
InvokeC(t_1027, "to", ref _mc1028[608], ((V)(200D)), Lit(ref _sh[530], _ln[530], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Object_assign(InvokeC(t_1027, "loop", ref _mc1028[609]), Lit(ref _sh[531], _ln[531], ((V)((ToNum(GetC(t_1027, "t", ref _ic1029[169])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed into a soft cuddle, then a slow jelly wobble."))), Lit(ref _sh[532], _ln[532], ((V)(0.4))), Lit(ref _sh[534], _ln[534], ((V)(1600D)), Lit(ref _sh[533], _ln[533], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)((-0.14))), ((V)("o"))), Arr(((V)(300D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(450D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(600D)), ((V)(0.035)), ((V)("io"))), Arr(((V)(750D)), ((V)((-0.015))), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1200D)), ((V)(1D))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("heart")), ((V)("head")), ((V)(2D)))))), ref _ic215[170]);
croak_31 = Fn((V _arrowThis1039, int _argc1030, V t_1036, V n_1037, V per_1038, V _a1035, V[] _rest1031) => {
MC[] _mc1042 = _mc;
{
double i_1040 = 0;
i_1040 = 0D;
while (true) {
if (!(Lt(((V)(i_1040)), n_1037))) break;
InvokeC(InvokeC(t_1036, "to", ref _mc1042[610], ((V)((ToNum(per_1038) * 0.35))), Lit(ref _sh[537], _ln[537], ((V)(1.1)), ((V)(0.06))), ((V)("o"))), "to", ref _mc1042[611], ((V)((ToNum(per_1038) * 0.65))), Lit(ref _sh[536], _ln[536], ((V)(0D)), ((V)(0D))), ((V)("io")));
i_1040++;
}
}
return t_1036;
return default;
}, 3, "", true);
SetC(MOVES_29, "ribbit", Lit(ref _sh[594], _ln[594], Arr(Call(Fn((V _arrowThis1049, int _argc1043, V _a1045, V _a1046, V _a1047, V _a1048, V[] _rest1044) => {
MC[] _mc1053 = _mc;
IC[] _ic1056 = _ic;
V t_1050 = default;
double B_1051 = 0;
V a_1052 = default;
t_1050 = Call(TL_12, V.Undef, Lit(ref _sh[538], _ln[538], ((V)(0.85))));
B_1051 = 500D;
InvokeC(t_1050, "e", ref _mc1053[612], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_1054 = 0;
i_1054 = 0D;
while (true) {
if (!((i_1054 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_1050, "to", ref _mc1053[613], ((V)(200D)), Lit(ref _sh[541], _ln[541], ((V)(0.26)), ((V)(30D)), ((V)(30D)), ((V)((-0.08)))), ((V)("io"))), "to", ref _mc1053[614], ((V)(150D)), Lit(ref _sh[540], _ln[540], ((V)((-0.13))), ((V)(2.5)), ((V)(8D)), ((V)(8D)), ((V)(0.06))), ((V)("o"))), "to", ref _mc1053[615], ((V)(150D)), Lit(ref _sh[539], _ln[539], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
i_1054++;
}
}
InvokeC(InvokeC(t_1050, "to", ref _mc1053[616], ((V)(120D)), Lit(ref _sh[542], _ln[542], ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc1053[617], ((V)("emit")), ((V)("note")), ((V)("head")));
Call(croak_31, V.Undef, t_1050, ((V)(1D)), ((V)(450D)));
Call(jump_18, V.Undef, t_1050, Lit(ref _sh[545], _ln[545], ((V)(15D)), ((V)(160D)), ((V)(260D)), ((V)(240D)), ((V)(0.26)), ((V)(60D)), ((V)((-6D))), ((V)(1.1)), Lit(ref _sh[543], _ln[543], ((V)((-3D)))), Lit(ref _sh[544], _ln[544], ((V)(0D)))));
Call(jump_18, V.Undef, t_1050, Lit(ref _sh[548], _ln[548], ((V)(17D)), ((V)(150D)), ((V)(280D)), ((V)(260D)), ((V)(0.26)), ((V)(60D)), ((V)(6D)), ((V)(1.1)), Lit(ref _sh[546], _ln[546], ((V)(3D))), Lit(ref _sh[547], _ln[547], ((V)(0D)))));
Call(jump_18, V.Undef, t_1050, Lit(ref _sh[549], _ln[549], ((V)(13D)), ((V)(150D)), ((V)(240D)), ((V)(220D)), ((V)(0.24)), ((V)(50D)), ((V)(0D)), ((V)(1.1))));
InvokeC(InvokeC(t_1050, "e", ref _mc1053[618], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc1053[619], ((V)(200D)), Lit(ref _sh[550], _ln[550], ((V)(0.85)), ((V)(1D))), ((V)("io")));
a_1052 = GetC(t_1050, "t", ref _ic1056[171]);
Call(croak_31, V.Undef, t_1050, ((V)(4D)), ((V)(400D)));
InvokeC(t_1050, "at", ref _mc1053[620], a_1052);
Call(swing_20, V.Undef, t_1050, ((V)(1600D)), ((V)(3D)), Lit(ref _sh[551], _ln[551], ((V)(3D)), ((V)(2D)), ((V)(1D))));
InvokeC(t_1050, "at", ref _mc1053[621], Add(a_1052, ((V)(1600D))));
InvokeC(t_1050, "to", ref _mc1053[622], ((V)(100D)), Lit(ref _sh[552], _ln[552], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_1050, "to", ref _mc1053[623], ((V)(250D)), Lit(ref _sh[554], _ln[554], ((V)((-0.8))), ((V)((-0.9))), ((V)(0.15))), ((V)("o"))), "wait", ref _mc1053[624], ((V)(250D))), "to", ref _mc1053[625], ((V)(500D)), Lit(ref _sh[553], _ln[553], ((V)(0.8)), ((V)(0.2))), ((V)("io"))), "wait", ref _mc1053[626], ((V)(150D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_1050, "to", ref _mc1053[627], ((V)(90D)), Lit(ref _sh[557], _ln[557], ((V)(1D)), ((V)(0.5)), ((V)(0.2)), ((V)((-0.05)))), ((V)("o"))), "to", ref _mc1053[628], ((V)(130D)), Lit(ref _sh[556], _ln[556], ((V)(0D)), ((V)(0D)), ((V)(0.08)), ((V)((-0.06)))), ((V)("io"))), "to", ref _mc1053[629], ((V)(160D)), Lit(ref _sh[555], _ln[555], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc1053[630], ((V)(120D)));
Call(jump_18, V.Undef, t_1050, Lit(ref _sh[559], _ln[559], ((V)(20D)), ((V)(220D)), ((V)(330D)), ((V)(300D)), ((V)(0.3)), ((V)(80D)), ((V)(360D)), ((V)(1.15)), Lit(ref _sh[558], _ln[558], ((V)(0.38)), ((V)(40D)), ((V)(40D))), Arr(Arr(((V)("emit")), ((V)("splash")), ((V)("body")), ((V)(1D))), Arr(((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))))));
InvokeC(t_1050, "to", ref _mc1053[631], ((V)(150D)), Lit(ref _sh[560], _ln[560], ((V)(0D))), ((V)("io")));
return InvokeC(t_1050, "loop", ref _mc1053[632], Lit(ref _sh[561], _ln[561], ((V)(0.7))));
return default;
}, 0, "", true), V.Undef), ((V)("Lily Pad Hop")), ((V)("Squat-spring bounces, a croak, big leaps left and right, a croak song with his throat puffing, catches a fly with his tongue, and a spinning belly flop splash."))), Arr(Call(Fn((V _arrowThis1063, int _argc1057, V _a1059, V _a1060, V _a1061, V _a1062, V[] _rest1058) => {
MC[] _mc1065 = _mc;
IC[] _ic1066 = _ic;
V t_1064 = default;
t_1064 = Call(TL_12, V.Undef, Lit(ref _sh[562], _ln[562], ((V)(1D)), ((V)(1D))));
Call(jump_18, V.Undef, t_1064, Lit(ref _sh[563], _ln[563], ((V)(12D)), ((V)(150D)), ((V)(220D)), ((V)(0.24)), ((V)(50D)), ((V)(1.2))));
Call(croak_31, V.Undef, t_1064, ((V)(1D)), ((V)(340D)));
Call(jump_18, V.Undef, t_1064, Lit(ref _sh[564], _ln[564], ((V)(14D)), ((V)(140D)), ((V)(240D)), ((V)(0.26)), ((V)(56D)), ((V)(1.2)), Arr(Arr(((V)("emit")), ((V)("splash")), ((V)("body")), ((V)(1D))))));
Call(croak_31, V.Undef, t_1064, ((V)(1D)), ((V)(340D)));
return Object_assign(InvokeC(t_1064, "loop", ref _mc1065[633]), Lit(ref _sh[565], _ln[565], ((V)((ToNum(GetC(t_1064, "t", ref _ic1066[172])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Springy happy hops, a croak with his throat puffing after each."))), Arr(Call(Fn((V _arrowThis1073, int _argc1067, V _a1069, V _a1070, V _a1071, V _a1072, V[] _rest1068) => {
MC[] _mc1076 = _mc;
IC[] _ic1077 = _ic;
V t_1074 = default;
V a_1075 = default;
t_1074 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_1074, "wait", ref _mc1076[634], ((V)(120D))), "to", ref _mc1076[635], ((V)(70D)), Lit(ref _sh[566], _ln[566], ((V)(1D)), ((V)(0.12))), ((V)("o")));
Call(jump_18, V.Undef, t_1074, Lit(ref _sh[568], _ln[568], ((V)(14D)), ((V)(50D)), ((V)(240D)), ((V)(0.12)), ((V)(70D)), ((V)(1.3)), Lit(ref _sh[567], _ln[567], ((V)(0.3)))));
InvokeC(t_1074, "to", ref _mc1076[636], ((V)(200D)), Lit(ref _sh[569], _ln[569], ((V)(0.14))), ((V)("io")));
Call(croak_31, V.Undef, t_1074, ((V)(1D)), ((V)(400D)));
Call(look_21, V.Undef, t_1074, ((V)(0D)), ((V)((-0.55))), Lit(ref _sh[570], _ln[570], ((V)(0.6))));
InvokeC(t_1074, "wait", ref _mc1076[637], ((V)(150D)));
a_1075 = GetC(t_1074, "t", ref _ic1077[173]);
Call(look_21, V.Undef, t_1074, ((V)((-0.55))), ((V)(0.55)), Lit(ref _sh[571], _ln[571], ((V)(0.6))));
InvokeC(t_1074, "wait", ref _mc1076[638], ((V)(150D)));
Call(look_21, V.Undef, t_1074, ((V)(0.55)), ((V)(0D)), Lit(ref _sh[572], _ln[572], ((V)(0.6))));
InvokeC(t_1074, "to", ref _mc1076[639], ((V)(400D)), Lit(ref _sh[573], _ln[573], ((V)(0D)), ((V)(0D)), ((V)(0.8))), ((V)("io")));
return InvokeC(InvokeC(t_1074, "rest", ref _mc1076[640], ((V)(500D))), "done", ref _mc1076[641]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Eyes bulge, springs straight up and lands in a squat, a croak, then looks around."))), Arr(Call(Fn((V _arrowThis1084, int _argc1078, V _a1080, V _a1081, V _a1082, V _a1083, V[] _rest1079) => {
MC[] _mc1086 = _mc;
V t_1085 = default;
t_1085 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1085, "to", ref _mc1086[642], ((V)(220D)), Lit(ref _sh[576], _ln[576], ((V)((-0.8))), ((V)((-0.6)))), ((V)("o"))), "wait", ref _mc1086[643], ((V)(200D))), "to", ref _mc1086[644], ((V)(600D)), Lit(ref _sh[575], _ln[575], ((V)(0.8)), ((V)((-0.8))), ((V)(0.15))), ((V)("io"))), "to", ref _mc1086[645], ((V)(500D)), Lit(ref _sh[574], _ln[574], ((V)((-0.2))), ((V)((-0.5))), ((V)(0D))), ((V)("io"))), "wait", ref _mc1086[646], ((V)(120D)));
InvokeC(InvokeC(InvokeC(t_1085, "to", ref _mc1086[647], ((V)(120D)), Lit(ref _sh[579], _ln[579], ((V)(0.1)), ((V)((-0.06)))), ((V)("io"))), "to", ref _mc1086[648], ((V)(80D)), Lit(ref _sh[578], _ln[578], ((V)(1D)), ((V)(0.5)), ((V)((-0.06))), ((V)(0.16))), ((V)("o"))), "to", ref _mc1086[649], ((V)(140D)), Lit(ref _sh[577], _ln[577], ((V)(0D)), ((V)(0D)), ((V)(0.06)), ((V)((-0.06)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_1085, "to", ref _mc1086[650], ((V)(200D)), Lit(ref _sh[582], _ln[582], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1086[651], ((V)(160D)), Lit(ref _sh[581], _ln[581], ((V)(0.06)), ((V)(0.5))), ((V)("o"))), "to", ref _mc1086[652], ((V)(200D)), Lit(ref _sh[580], _ln[580], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
InvokeC(Invoke(InvokeC(t_1085, "to", ref _mc1086[653], ((V)(260D)), Call(o_16, V.Undef, Call(both_15, V.Undef, ((V)(8D)), ((V)(2D)))), ((V)("io"))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[583], _ln[583], ((V)(4D)), ((V)(0D))), Lit(ref _sh[584], _ln[584], ((V)(0D)), ((V)(4D))), ((V)("io"))), "to", ref _mc1086[654], ((V)(240D)), Call(o_16, V.Undef, NOHANDS_17), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_1085, "wait", ref _mc1086[655], ((V)(200D))), "rest", ref _mc1086[656], ((V)(450D))), "done", ref _mc1086[657]);
return default;
}, 0, "", true), V.Undef), ((V)("Fly snack")), ((V)("Watches a fly buzz past, zaps it with his tongue, gulps and pats his belly."))), Arr(Call(Fn((V _arrowThis1093, int _argc1087, V _a1089, V _a1090, V _a1091, V _a1092, V[] _rest1088) => {
MC[] _mc1095 = _mc;
IC[] _ic1096 = _ic;
V t_1094 = default;
t_1094 = Call(TL_12, V.Undef);
InvokeC(InvokeC(InvokeC(t_1094, "to", ref _mc1095[658], ((V)(130D)), Lit(ref _sh[586], _ln[586], ((V)((-0.05)))), ((V)("o"))), "to", ref _mc1095[659], ((V)(320D)), Lit(ref _sh[585], _ln[585], ((V)(0.36)), ((V)(1.2)), ((V)(30D)), ((V)(30D)), ((V)(0.5))), ((V)("io"))), "wait", ref _mc1095[660], ((V)(380D)));
InvokeC(t_1094, "to", ref _mc1095[661], ((V)(10D)), Lit(ref _sh[587], _ln[587], ((V)(0D))));
Call(jump_18, V.Undef, t_1094, Lit(ref _sh[588], _ln[588], ((V)(12D)), ((V)(40D)), ((V)(220D)), ((V)(0.36)), ((V)(60D)), ((V)(1.3))));
InvokeC(t_1094, "to", ref _mc1095[662], ((V)(100D)), Lit(ref _sh[589], _ln[589], ((V)(0D))), ((V)("io")));
return Object_assign(InvokeC(t_1094, "loop", ref _mc1095[663]), Lit(ref _sh[590], _ln[590], ((V)((ToNum(GetC(t_1094, "t", ref _ic1096[174])) * 3D)))));
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed, his throat puffs right out - let go and he springs up high."))), Lit(ref _sh[591], _ln[591], ((V)(1.1)), ((V)(0.4))), Lit(ref _sh[593], _ln[593], ((V)(1000D)), Lit(ref _sh[592], _ln[592], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(13D)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(260D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(420D)), ((V)((-0.08))), ((V)("i"))), Arr(((V)(520D)), ((V)(0.22)), ((V)("o"))), Arr(((V)(660D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(60D)), ((V)("o"))), Arr(((V)(500D)), ((V)(20D)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(60D)), ((V)("o"))), Arr(((V)(500D)), ((V)(20D)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))))))), ref _ic215[175]);
PRESS_32 = SetC(R_8, "PRESS", (GetC(R_8, "PRESS", ref _ic215[176]) is var _t1097 && Truthy(_t1097) ? _t1097 : NewObj(0).V), ref _ic215[177]);
REL_33 = SetC(R_8, "REL", (GetC(R_8, "REL", ref _ic215[178]) is var _t1098 && Truthy(_t1098) ? _t1098 : NewObj(0).V), ref _ic215[179]);
install_34 = Fn((V _arrowThis1107, int _argc1099, V MOVES_1105, V CARDS_1106, V _a1103, V _a1104, V[] _rest1100) => {
MC[] _mc1134 = _mc;
IC[] _ic1150 = _ic;
V ST_1108 = default;
V QUIRK_1109 = default;
V QK_1110 = default;
V hook_1111 = default;
double tries_1112 = 0;
ST_1108 = NewObj(0).V;
QUIRK_1109 = Arr();
InvokeC(Object_keys(MOVES_1105), "forEach", ref _mc1134[666], Fn((V _arrowThis1120, int _argc1113, V key_1119, V _a1116, V _a1117, V _a1118, V[] _rest1114) => {
MC[] _mc1132 = _mc;
IC[] _ic1133 = _ic;
V M_1121 = default;
V D_1122 = default;
M_1121 = GetK(MOVES_1105, key_1119);
D_1122 = SetK(DESC_11, key_1119, (GetK(DESC_11, key_1119) is var _t1123 && Truthy(_t1123) ? _t1123 : NewObj(0).V));
InvokeC(Arr(((V)("dance")), ((V)("happy")), ((V)("surprised")), ((V)("squish"))), "forEach", ref _mc1132[664], Fn((V _arrowThis1131, int _argc1124, V n_1130, V _a1127, V _a1128, V _a1129, V[] _rest1125) => {
if (Truthy(GetK(M_1121, n_1130))) {
SetK(ST_1108, ((V)(JsStrBuf.Begin().V(n_1130).S("@").V(key_1119).End())), GetI(GetK(M_1121, n_1130), 0));
SetK(D_1122, n_1130, Arr(GetI(GetK(M_1121, n_1130), 1), GetI(GetK(M_1121, n_1130), 2)));
}
return default;
}, 1, "", true));
if (Truthy(GetC(M_1121, "quirk", ref _ic1133[180]))) {
SetK(ST_1108, ((V)(JsStrBuf.Begin().S("idle_quirk@").V(key_1119).End())), Object_assign(GetI(GetC(M_1121, "quirk", ref _ic1133[181]), 0), Lit(ref _sh[595], _ln[595], ((V)("idle")))));
SetC(D_1122, "idle_quirk", Arr(GetI(GetC(M_1121, "quirk", ref _ic1133[182]), 1), GetI(GetC(M_1121, "quirk", ref _ic1133[183]), 2)), ref _ic1133[184]);
PushC(QUIRK_1109, ref _mc1132[665], key_1119);
}
if (Truthy(GetC(M_1121, "look", ref _ic1133[185]))) {
SetK(ST_1108, ((V)(JsStrBuf.Begin().S("idle_look@").V(key_1119).End())), GetC(M_1121, "look", ref _ic1133[186]));
}
if (Truthy(GetC(M_1121, "press", ref _ic1133[187]))) {
SetK(PRESS_32, key_1119, GetC(M_1121, "press", ref _ic1133[188]));
}
if (Truthy(GetC(M_1121, "rel", ref _ic1133[189]))) {
SetK(REL_33, key_1119, GetC(M_1121, "rel", ref _ic1133[190]));
}
return default;
}, 1, "", true));
{
foreach (V _k1135 in ForInKeys(CARDS_1106)) {
V key_1136 = default;
key_1136 = _k1135;
SetK(CARD_25, key_1136, GetK(CARDS_1106, key_1136));
InvokeC(SHARED_28, "forEach", ref _mc1134[667], Fn((V _arrowThis1144, int _argc1137, V n_1143, V _a1140, V _a1141, V _a1142, V[] _rest1138) => {
IC[] _ic1147 = _ic;
V nm_1145 = default;
V f_1146 = default;
nm_1145 = ((V)(JsStrBuf.Begin().V(n_1143).S("@").V(key_1136).End()));
if (Truthy(((GetK(ST_1108, nm_1145) is var _t1148 && Truthy(_t1148) ? _t1148 : GetK(GetC(R_8, "STATES", ref _ic1147[191]), nm_1145)) is var _t1149 && Truthy(_t1149) ? _t1149 : (!(Truthy(GetK(GetC(R_8, "STATES", ref _ic1147[192]), n_1143))) ? V.True : V.False)))) {
return default;
}
f_1146 = Call(flavor_27, V.Undef, GetK(GetC(R_8, "STATES", ref _ic1147[193]), n_1143), GetK(CARDS_1106, key_1136));
if (Truthy(f_1146)) {
SetK(ST_1108, nm_1145, f_1146);
}
return default;
}, 1, "", true));
}
}
InvokeC(R_8, "add", ref _mc1134[668], ST_1108);
QK_1110 = SetC(R_8, "QUIRKK", (GetC(R_8, "QUIRKK", ref _ic1150[194]) is var _t1151 && Truthy(_t1151) ? _t1151 : New(GV("Set", ref _ic1150[195]))), ref _ic1150[196]);
InvokeC(QUIRK_1109, "forEach", ref _mc1134[670], Fn((V _arrowThis1159, int _argc1152, V k_1158, V _a1155, V _a1156, V _a1157, V[] _rest1153) => {
MC[] _mc1160 = _mc;
return InvokeC(QK_1110, "add", ref _mc1160[669], k_1158);
}, 1, "", true));
hook_1111 = Fn((V _arrowThis1167, int _argc1161, V _a1163, V _a1164, V _a1165, V _a1166, V[] _rest1162) => {
IC[] _ic1170 = _ic;
V W_1168 = default;
V b_1169 = default;
W_1168 = GetC(GV("window", ref _ic1170[197]), "HouseIdle", ref _ic1170[198]);
if (Truthy(((!(Truthy(W_1168)) ? V.True : V.False) is var _t1171 && Truthy(_t1171) ? _t1171 : GetC(W_1168, "__q", ref _ic1170[199])))) {
return default;
}
SetC(W_1168, "__q", ((V)(1D)), ref _ic1170[200]);
b_1169 = GetC(W_1168, "build", ref _ic1170[201]);
SetC(W_1168, "build", Fn((V _self1172, int _argc1173, V key_1179, V _a1176, V _a1177, V _a1178, V[] _rest1174) => {
MC[] _mc1183 = _mc;
IC[] _ic1184 = _ic;
V r_1181 = default;
V L_1182 = default;
if (_self1172.IsNullish) _self1172 = GlobalV;
V _arguments1180 = Arguments(_argc1173, key_1179, _a1176, _a1177, _a1178, _rest1174);
r_1181 = InvokeC(b_1169, "apply", ref _mc1183[671], _self1172, _arguments1180);
L_1182 = GetK(GetC(R_8, "FIDK", ref _ic1184[202]), key_1179);
if (Truthy(((InvokeC(QK_1110, "has", ref _mc1183[672], key_1179) is var _t1185 && !Truthy(_t1185) ? _t1185 : L_1182) is var _t1186 && !Truthy(_t1186) ? _t1186 : (!(Truthy(InvokeC(L_1182, "includes", ref _mc1183[673], ((V)("idle_quirk"))))) ? V.True : V.False)))) {
PushC(L_1182, ref _mc1183[674], ((V)("idle_quirk")));
}
return r_1181;
return default;
}, 1, "", false), ref _ic1170[203]);
return default;
}, 0, "", true);
tries_1112 = 0D;
Call(Named(addFid_1208 => Fn((V _self1187, int _argc1188, V _a1190, V _a1191, V _a1192, V _a1193, V[] _rest1189) => {
MC[] _mc1206 = _mc;
IC[] _ic1209 = _ic;
double left_1194 = 0;
if (_self1187.IsNullish) _self1187 = GlobalV;
Call(hook_1111, V.Undef);
left_1194 = 0D;
InvokeC(QUIRK_1109, "forEach", ref _mc1206[677], Fn((V _arrowThis1202, int _argc1195, V key_1201, V _a1198, V _a1199, V _a1200, V[] _rest1196) => {
MC[] _mc1205 = _mc;
IC[] _ic1204 = _ic;
V L_1203 = default;
L_1203 = GetK(GetC(R_8, "FIDK", ref _ic1204[204]), key_1201);
if (!(Truthy(L_1203))) {
left_1194++;
return default;
}
if (!(Truthy(InvokeC(L_1203, "includes", ref _mc1205[675], ((V)("idle_quirk")))))) {
PushC(L_1203, ref _mc1205[676], ((V)("idle_quirk")));
}
return default;
}, 1, "", true));
if (Truthy((((V)(left_1194)) is var _t1207 && !Truthy(_t1207) ? _t1207 : ((++tries_1112 < 120D) ? V.True : V.False)))) {
Call(GV("setTimeout", ref _ic1209[205]), V.Undef, addFid_1208.v, ((V)(100D)));
} else {
if (Truthy((((V)(left_1194)) is var _t1210 && !Truthy(_t1210) ? _t1210 : GetC(R_8, "idleV", ref _ic1209[206])))) {
InvokeC(QUIRK_1109, "forEach", ref _mc1206[680], Fn((V _arrowThis1218, int _argc1211, V key_1217, V _a1214, V _a1215, V _a1216, V[] _rest1212) => {
MC[] _mc1228 = _mc;
IC[] _ic1219 = _ic;
if (!(Truthy(GetK(GetC(R_8, "FIDK", ref _ic1219[207]), key_1217)))) {
SetK(GetC(R_8, "FIDK", ref _ic1219[209]), key_1217, InvokeC(InvokeC(GetC(R_8, "FIDGETS", ref _ic1219[208]), "filter", ref _mc1228[678], Fn((V _arrowThis1227, int _argc1220, V n_1226, V _a1223, V _a1224, V _a1225, V[] _rest1221) => {
return (!SEqS(n_1226, "idle_waveL") ? V.True : V.False);
}, 1, "", true)), "concat", ref _mc1228[679], ((V)("idle_quirk"))));
}
return default;
}, 1, "", true));
}
}
return default;
}, 0, "addFid", false)), V.Undef);
return default;
}, 2, "", true);
InvokeC(R_8, "add", ref _mc1229[681], Lit(ref _sh[597], _ln[597], Object_assign(NewObj(0).V, GetC(GetC(R_8, "STATES", ref _ic215[210]), "idle_yawn", ref _ic215[211]), Lit(ref _sh[596], _ln[596], ((V)("idle"))))));
SetC(R_8, "PETLIB", Lit(ref _sh[598], _ln[598], TL_12, S_13, hand_14, both_15, o_16, NOHANDS_17, jump_18, look_21, shake_22, swing_20, steps_19, jelly_23, land_24, popcorn_30, croak_31, CARD_25, DESC_11, install_34, flavor_27), ref _ic215[212]);
Call(install_34, V.Undef, MOVES_29, Object_assign(NewObj(0).V, CARD_25));
SetC(R_8, "HS", (GetC(R_8, "HS", ref _ic215[213]) is var _t1230 && Truthy(_t1230) ? _t1230 : NewObj(0).V), ref _ic215[214]);
DJ_35 = Lit(ref _sh[666], _ln[666], Arr(Call(Fn((V _arrowThis1237, int _argc1231, V _a1233, V _a1234, V _a1235, V _a1236, V[] _rest1232) => {
MC[] _mc1239 = _mc;
V t_1238 = default;
t_1238 = Call(TL_12, V.Undef, Lit(ref _sh[599], _ln[599], ((V)(0.1)), ((V)(0.7)), ((V)(0.3))));
Call(jump_18, V.Undef, t_1238, Lit(ref _sh[604], _ln[604], ((V)(7D)), ((V)(230D)), ((V)(200D)), ((V)(0.12)), ((V)(24D)), Lit(ref _sh[600], _ln[600], ((V)(0.6))), Lit(ref _sh[601], _ln[601], ((V)(0.5)), ((V)(0.8))), Lit(ref _sh[602], _ln[602], ((V)(0.2))), Lit(ref _sh[603], _ln[603], ((V)(0.4)))));
InvokeC(t_1238, "wait", ref _mc1239[682], ((V)(250D)));
Call(jump_18, V.Undef, t_1238, Lit(ref _sh[607], _ln[607], ((V)(5D)), ((V)(200D)), ((V)(150D)), ((V)(0.1)), ((V)(20D)), Lit(ref _sh[605], _ln[605], ((V)(0.4)), ((V)(0.8))), Lit(ref _sh[606], _ln[606], ((V)(0.1)))));
InvokeC(InvokeC(t_1238, "to", ref _mc1239[683], ((V)(400D)), Lit(ref _sh[609], _ln[609], ((V)(1D)), ((V)(0.18)), ((V)(0.9))), ((V)("io"))), "to", ref _mc1239[684], ((V)(500D)), Lit(ref _sh[608], _ln[608], ((V)(0.3)), ((V)(0.1))), ((V)("io")));
return InvokeC(InvokeC(t_1238, "rest", ref _mc1239[685], ((V)(400D))), "done", ref _mc1239[686]);
return default;
}, 0, "", true), V.Undef), ((V)("Dainty hops")), ((V)("Two small, light hops, chin up and eyes half closed, tail curling, then a pleased slow blink."))), Arr(Call(Fn((V _arrowThis1246, int _argc1240, V _a1242, V _a1243, V _a1244, V _a1245, V[] _rest1241) => {
MC[] _mc1248 = _mc;
V t_1247 = default;
t_1247 = Call(TL_12, V.Undef, Lit(ref _sh[610], _ln[610], ((V)(1D)), ((V)(1D)), ((V)(0.3))));
Call(jump_18, V.Undef, t_1247, Lit(ref _sh[614], _ln[614], ((V)(10D)), ((V)(260D)), ((V)(180D)), ((V)((-7D))), Lit(ref _sh[611], _ln[611], ((V)((-10D))), ((V)((-2D))), ((V)(18D)), ((V)(0.3)), ((V)(0.5))), Lit(ref _sh[612], _ln[612], ((V)((-4D))), ((V)(0.35))), Lit(ref _sh[613], _ln[613], ((V)(0D)), ((V)(0D)), ((V)(0.3))), ((V)(1D))));
Call(jump_18, V.Undef, t_1247, Lit(ref _sh[618], _ln[618], ((V)(10D)), ((V)(260D)), ((V)(130D)), ((V)(7D)), Lit(ref _sh[615], _ln[615], ((V)(10D)), ((V)(2D)), ((V)((-18D))), ((V)(0.5))), Lit(ref _sh[616], _ln[616], ((V)(4D)), ((V)(0.35))), Lit(ref _sh[617], _ln[617], ((V)(0D)), ((V)(0D)), ((V)(0.3))), ((V)(1D))));
Call(jump_18, V.Undef, t_1247, Lit(ref _sh[622], _ln[622], ((V)(8D)), ((V)(240D)), ((V)(130D)), ((V)(0D)), Lit(ref _sh[619], _ln[619], ((V)((-6D))), ((V)(10D)), ((V)(0.5))), Lit(ref _sh[620], _ln[620], ((V)(0D)), ((V)(0.35))), Lit(ref _sh[621], _ln[621], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3)))));
InvokeC(InvokeC(t_1247, "to", ref _mc1248[687], ((V)(400D)), Lit(ref _sh[624], _ln[624], ((V)(1D)), ((V)(1D)), ((V)(0.2))), ((V)("io"))), "to", ref _mc1248[688], ((V)(400D)), Lit(ref _sh[623], _ln[623], ((V)(0.1))), ((V)("io")));
return InvokeC(InvokeC(t_1247, "rest", ref _mc1248[689], ((V)(400D))), "done", ref _mc1248[690]);
return default;
}, 0, "", true), V.Undef), ((V)("Side hops")), ((V)("Hops to her left, to her right and back to the middle with a big happy face, leaning into each hop - the paw on the side that tilts up lifts."))), Arr(Call(Fn((V _arrowThis1255, int _argc1249, V _a1251, V _a1252, V _a1253, V _a1254, V[] _rest1250) => {
MC[] _mc1267 = _mc;
IC[] _ic1266 = _ic;
V t_1256 = default;
double d_1257 = 0;
V A_1258 = default;
V B_1259 = default;
V FT_1260 = default;
V OF_1261 = default;
V a_1262 = default;
double UP_1263 = 0;
double DN_1264 = 0;
V b_1265 = default;
t_1256 = Call(TL_12, V.Undef, Lit(ref _sh[625], _ln[625], ((V)(0.1)), ((V)(0.8))));
d_1257 = 1D;
A_1258 = GetC(Call(S_13, V.Undef, ((V)(d_1257))), "arm", ref _ic1266[215]);
B_1259 = GetC(Call(S_13, V.Undef, ((V)((-d_1257)))), "arm", ref _ic1266[216]);
FT_1260 = GetC(Call(S_13, V.Undef, ((V)(d_1257))), "foot", ref _ic1266[217]);
OF_1261 = GetC(Call(S_13, V.Undef, ((V)((-d_1257)))), "foot", ref _ic1266[218]);
InvokeC(InvokeC(t_1256, "wait", ref _mc1267[691], ((V)(100D))), "to", ref _mc1267[692], ((V)(90D)), Call(o_16, V.Undef, Lit(ref _sh[626], _ln[626], ((V)((0.9 * d_1257))), ((V)((3D * d_1257))), ((V)((-0.03))), ((V)(6D)), ((V)(6D)), ((V)((-3D))), ((V)((-3D))), ((V)(0.2)), ((V)(0D)))), ((V)("io")));
InvokeC(t_1256, "to", ref _mc1267[693], ((V)(230D)), Call(o_16, V.Undef, NewObj(16).Put("sq", ((V)(0.18))).Put("pitch", ((V)((-0.06)))).Put("spin", ((V)(((-40D) * d_1257)))).Put("turn", ((V)(((-0.12) * d_1257)))).Put("hyaw", ((V)((0.8 * d_1257)))).Put("tilt", ((V)(((-3D) * d_1257)))).Put("lean", ((V)(((-1D) * d_1257)))).Put("htilt", ((V)((6D * d_1257)))).Put("lx", ((V)(d_1257))).PutK(B_1259, ((V)(70D))).PutK(A_1258, ((V)((-6D)))).Put("close", ((V)(0.25))).Put("earL", ((V)(8D))).Put("earR", ((V)(8D))).Put("wag", ((V)((14D * d_1257)))).Put("hap", ((V)(0.35))).V), ((V)("o")));
InvokeC(t_1256, "to", ref _mc1267[694], ((V)(120D)), NewObj(4).Put("sq", ((V)(0.2))).Put("hyaw", ((V)((0.85 * d_1257)))).Put("htilt", ((V)((7D * d_1257)))).PutK(B_1259, ((V)(76D))).V, ((V)("io")));
a_1262 = GetC(t_1256, "t", ref _ic1266[219]);
UP_1263 = 320D;
DN_1264 = 300D;
b_1265 = Add(Add(a_1262, ((V)(UP_1263))), ((V)(DN_1264)));
InvokeC(InvokeC(InvokeC(t_1256, "at", ref _mc1267[695], a_1262), "to", ref _mc1267[696], ((V)(UP_1263)), Lit(ref _sh[628], _ln[628], ((V)(17D))), ((V)("o"))), "to", ref _mc1267[697], ((V)(DN_1264)), Lit(ref _sh[627], _ln[627], ((V)(0D))), ((V)("i")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1256, "at", ref _mc1267[698], a_1262), "to", ref _mc1267[699], ((V)(90D)), Lit(ref _sh[632], _ln[632], ((V)((-0.14))), ((V)(0.04)), ((V)(0D)), ((V)((0.5 * d_1257))), ((V)(0D)), ((V)((7D * d_1257)))), ((V)("o"))), "to", ref _mc1267[700], ((V)((UP_1263 - 90D))), Lit(ref _sh[631], _ln[631], ((V)((-0.07))), ((V)((7D * d_1257)))), ((V)("io"))), "to", ref _mc1267[701], ((V)((DN_1264 * 0.6))), Lit(ref _sh[630], _ln[630], ((V)((-0.05))), ((V)(0D)), ((V)((2D * d_1257)))), ((V)("io"))), "to", ref _mc1267[702], ((V)((DN_1264 * 0.4))), Lit(ref _sh[629], _ln[629], ((V)((-0.1))), ((V)(0D)), ((V)(0D))), ((V)("i")));
InvokeC(InvokeC(InvokeC(InvokeC(t_1256, "at", ref _mc1267[703], ((V)((ToNum(a_1262) - 50D)))), "to", ref _mc1267[704], ((V)(120D)), Lit(ref _sh[635], _ln[635], ((V)(0D))), ((V)("i"))), "to", ref _mc1267[705], ((V)(412D)), Lit(ref _sh[634], _ln[634], ((V)((331D * d_1257)))), ((V)("l"))), "to", ref _mc1267[706], ((V)(90D)), Lit(ref _sh[633], _ln[633], ((V)((361D * d_1257)))), ((V)("o")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1256, "at", ref _mc1267[707], a_1262), "to", ref _mc1267[708], ((V)(70D)), Lit(ref _sh[642], _ln[642], ((V)(0D))), ((V)("io"))), "to", ref _mc1267[709], ((V)(70D)), Lit(ref _sh[641], _ln[641], ((V)(((-1.1) * d_1257)))), ((V)("l"))), "to", ref _mc1267[710], ((V)(70D)), Lit(ref _sh[640], _ln[640], ((V)(((-1.1) * d_1257)))), ((V)("l"))), "to", ref _mc1267[711], ((V)(80D)), Lit(ref _sh[639], _ln[639], ((V)((0.9 * d_1257)))), ((V)("io"))), "to", ref _mc1267[712], ((V)(170D)), Lit(ref _sh[638], _ln[638], ((V)((1.1 * d_1257)))), ((V)("l"))), "to", ref _mc1267[713], ((V)(22D)), Lit(ref _sh[637], _ln[637], ((V)((0.75 * d_1257)))), ((V)("l"))), "to", ref _mc1267[714], ((V)(90D)), Lit(ref _sh[636], _ln[636], ((V)(((-0.05) * d_1257)))), ((V)("o")));
InvokeC(InvokeC(InvokeC(InvokeC(t_1256, "at", ref _mc1267[715], a_1262), "to", ref _mc1267[716], ((V)(100D)), NewObj(9).PutK(A_1258, ((V)(6D))).PutK(B_1259, ((V)(108D))).PutK(FT_1260, ((V)(5D))).PutK(OF_1261, ((V)((-5D)))).Put("close", ((V)(0.1))).Put("lx", ((V)((0.6 * d_1257)))).Put("earL", ((V)((-6D)))).Put("earR", ((V)((-6D)))).Put("curl", ((V)(0.5))).V, ((V)("o"))), "to", ref _mc1267[717], ((V)(340D)), NewObj(4).PutK(A_1258, ((V)(8D))).PutK(B_1259, ((V)(110D))).PutK(FT_1260, ((V)(6D))).PutK(OF_1261, ((V)((-5D)))).V, ((V)("l"))), "to", ref _mc1267[718], ((V)(140D)), NewObj(6).PutK(A_1258, ((V)(72D))).PutK(B_1259, ((V)(72D))).PutK(FT_1260, ((V)(0D))).PutK(OF_1261, ((V)(0D))).Put("earL", ((V)((-2D)))).Put("earR", ((V)((-2D)))).V, ((V)("o")));
InvokeC(InvokeC(t_1256, "at", ref _mc1267[719], b_1265), "e", ref _mc1267[720], ((V)("emit")), ((V)("spark")), ((V)("body")), ((V)(3D)));
InvokeC(t_1256, "to", ref _mc1267[721], ((V)(90D)), NewObj(14).Put("sq", ((V)(0.22))).Put("pitch", ((V)((-0.1)))).PutK(A_1258, ((V)(112D))).PutK(B_1259, ((V)(46D))).Put("earL", ((V)(12D))).Put("earR", ((V)(12D))).Put("wag", ((V)(((-18D) * d_1257)))).Put("tilt", ((V)(((-2D) * d_1257)))).Put("htilt", ((V)(((-3D) * d_1257)))).Put("lx", ((V)(0D))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).Put("curl", ((V)(0.2))).V, ((V)("o")));
InvokeC(InvokeC(InvokeC(t_1256, "at", ref _mc1267[722], b_1265), "to", ref _mc1267[723], ((V)(200D)), Lit(ref _sh[644], _ln[644], ((V)((360D * d_1257))), ((V)(0D))), ((V)("o"))), "to", ref _mc1267[724], ((V)(1D)), Lit(ref _sh[643], _ln[643], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1256, "at", ref _mc1267[725], Add(b_1265, ((V)(90D)))), "to", ref _mc1267[726], ((V)(160D)), NewObj(6).Put("sq", ((V)((-0.05)))).Put("pitch", ((V)(0.06))).Put("tilt", ((V)((0.6 * d_1257)))).Put("htilt", ((V)((1D * d_1257)))).PutK(A_1258, ((V)(116D))).PutK(B_1259, ((V)(44D))).V, ((V)("io"))), "to", ref _mc1267[727], ((V)(170D)), Lit(ref _sh[646], _ln[646], ((V)(0D)), ((V)(0.1)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((8D * d_1257))), ((V)(0D))), ((V)("io"))), "wait", ref _mc1267[728], ((V)(250D))), "to", ref _mc1267[729], ((V)(380D)), Lit(ref _sh[645], _ln[645], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.6))), ((V)("io")));
InvokeC(InvokeC(t_1256, "to", ref _mc1267[730], ((V)(500D)), Lit(ref _sh[648], _ln[648], ((V)(1D))), ((V)("io"))), "to", ref _mc1267[731], ((V)(500D)), Lit(ref _sh[647], _ln[647], ((V)(0.3))), ((V)("io")));
return InvokeC(InvokeC(t_1256, "rest", ref _mc1267[732], ((V)(400D))), "done", ref _mc1267[733], Lit(ref _sh[649], _ln[649], ((V)(1D))));
return default;
}, 0, "", true), V.Undef), ((V)("Twirl jump")), ((V)("A real jump turn: eyes on the spot, a deep plie with a coil the other way, then up - one paw up, the other low, one foot tucked, the head spots and comes round first, arms open to slow the turn, lands facing you with a ta-da, sparkles and a slow blink."))), Arr(Call(Fn((V _arrowThis1274, int _argc1268, V _a1270, V _a1271, V _a1272, V _a1273, V[] _rest1269) => {
MC[] _mc1276 = _mc;
V t_1275 = default;
t_1275 = Call(TL_12, V.Undef);
InvokeC(t_1275, "to", ref _mc1276[734], ((V)(420D)), Lit(ref _sh[650], _ln[650], ((V)(0.2)), ((V)((-0.2))), ((V)(0.6)), ((V)(0.6)), ((V)((-10D))), ((V)((-10D))), ((V)((-8D))), ((V)((-8D)))), ((V)("io")));
InvokeC(Invoke(t_1275, "osc", ((V)(640D)), ((V)(3D)), Lit(ref _sh[652], _ln[652], ((V)(1.2)), ((V)(22D)), ((V)(1D))), Lit(ref _sh[653], _ln[653], ((V)((-1.2))), ((V)((-22D))), ((V)((-1D)))), ((V)("io"))), "to", ref _mc1276[735], ((V)(150D)), Lit(ref _sh[651], _ln[651], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_18, V.Undef, t_1275, Lit(ref _sh[657], _ln[657], ((V)(13D)), ((V)(280D)), ((V)(90D)), ((V)(0.22)), ((V)(70D)), Lit(ref _sh[654], _ln[654], ((V)(0.2)), ((V)(1D)), ((V)(0.5)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[655], _ln[655], ((V)((-0.1)))), Lit(ref _sh[656], _ln[656], ((V)(0.3)), ((V)(0.9)))));
InvokeC(InvokeC(t_1275, "to", ref _mc1276[736], ((V)(500D)), Lit(ref _sh[658], _ln[658], ((V)((-0.15))), ((V)(0.9)), ((V)(0D)), ((V)(0.8)), ((V)(0.8))), ((V)("io"))), "wait", ref _mc1276[737], ((V)(500D)));
return InvokeC(InvokeC(t_1275, "rest", ref _mc1276[738], ((V)(500D))), "done", ref _mc1276[739]);
return default;
}, 0, "", true), V.Undef), ((V)("Pounce")), ((V)("Crouches low with a butt wiggle, eyes locked on something, then pounces and looks down at her catch, pleased."))), Arr(Call(Fn((V _arrowThis1283, int _argc1277, V _a1279, V _a1280, V _a1281, V _a1282, V[] _rest1278) => {
MC[] _mc1285 = _mc;
V t_1284 = default;
t_1284 = Call(TL_12, V.Undef);
InvokeC(InvokeC(t_1284, "wait", ref _mc1285[740], ((V)(150D))), "to", ref _mc1285[741], ((V)(90D)), Lit(ref _sh[659], _ln[659], ((V)(1D)), ((V)((-0.05))), ((V)(14D)), ((V)(14D)), ((V)(0.3))), ((V)("o")));
Call(jump_18, V.Undef, t_1284, Lit(ref _sh[662], _ln[662], ((V)(16D)), ((V)(220D)), ((V)(250D)), ((V)(60D)), ((V)(0.06)), ((V)(60D)), ((V)(1.4)), Lit(ref _sh[660], _ln[660], ((V)(1D)), ((V)(1D))), Lit(ref _sh[661], _ln[661], ((V)(0.6)))));
InvokeC(InvokeC(t_1284, "to", ref _mc1285[742], ((V)(300D)), Lit(ref _sh[663], _ln[663], ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc1285[743], ((V)(300D)));
InvokeC(InvokeC(InvokeC(t_1284, "to", ref _mc1285[744], ((V)(600D)), Lit(ref _sh[665], _ln[665], ((V)(0.6)), ((V)(0.3)), ((V)(0.4)), ((V)(0.5)), ((V)((-3D)))), ((V)("io"))), "wait", ref _mc1285[745], ((V)(700D))), "to", ref _mc1285[746], ((V)(600D)), Lit(ref _sh[664], _ln[664], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_1284, "rest", ref _mc1285[747], ((V)(500D))), "done", ref _mc1285[748]);
return default;
}, 0, "", true), V.Undef), ((V)("Startled jump")), ((V)("Something surprises her: she springs straight up, wide-eyed with her tail puffed, lands, and turns away with a dignified hmph."))));
MJ_36 = Lit(ref _sh[667], _ln[667], ((V)("Two small, light hops, chin up and eyes half closed, tail curling, then a pleased slow blink.")), ((V)("Hops to his left, to his right and back to the middle with a big happy face, leaning into each hop - the paw on the side that tilts up lifts.")), ((V)("A real jump turn: eyes on the spot, a deep plie with a coil the other way, then up - one paw up, the other low, one foot tucked, the head spots and comes round first, arms open to slow the turn, lands facing you with a ta-da, sparkles and a slow blink.")), ((V)("Crouches low with a butt wiggle, eyes locked on something, then pounces and looks down at his catch, pleased.")), ((V)("Something surprises him: he springs straight up, wide-eyed with his tail puffed, lands, and turns away with a dignified hmph.")));
{
V JS_1286 = default;
V DD_1287 = default;
V DM_1288 = default;
JS_1286 = NewObj(0).V;
DD_1287 = SetC(DESC_11, "duchess", (GetC(DESC_11, "duchess", ref _ic215[220]) is var _t1289 && Truthy(_t1289) ? _t1289 : NewObj(0).V), ref _ic215[221]);
DM_1288 = SetC(DESC_11, "mittens", (GetC(DESC_11, "mittens", ref _ic215[222]) is var _t1290 && Truthy(_t1290) ? _t1290 : NewObj(0).V), ref _ic215[223]);
InvokeC(Object_keys(DJ_35), "forEach", ref _mc1229[749], Fn((V _arrowThis1298, int _argc1291, V n_1297, V _a1294, V _a1295, V _a1296, V[] _rest1292) => {
IC[] _ic1300 = _ic;
SetK(JS_1286, ((V)(JsStrBuf.Begin().V(n_1297).S("@duchess").End())), GetI(GetK(DJ_35, n_1297), 0));
SetK(DD_1287, n_1297, Arr(GetI(GetK(DJ_35, n_1297), 1), GetI(GetK(DJ_35, n_1297), 2)));
SetK(JS_1286, ((V)(JsStrBuf.Begin().V(n_1297).S("@mittens").End())), GetI(GetK(DJ_35, n_1297), 0));
SetK(DM_1288, n_1297, Arr(GetI(GetK(DJ_35, n_1297), 1), (GetK(MJ_36, n_1297) is var _t1299 && Truthy(_t1299) ? _t1299 : GetI(GetK(DJ_35, n_1297), 2))));
if (!(Truthy(GetK(GetC(R_8, "STATES", ref _ic1300[224]), n_1297)))) {
SetK(JS_1286, n_1297, GetC(GetC(R_8, "STATES", ref _ic1300[225]), "hop", ref _ic1300[226]));
}
return default;
}, 1, "", true));
InvokeC(R_8, "add", ref _mc1229[750], JS_1286);
if (!(Truthy(InvokeC(GetC(R_8, "GROUPS", ref _ic215[228]), "some", ref _mc1229[751], Fn((V _arrowThis1308, int _argc1301, V g_1307, V _a1304, V _a1305, V _a1306, V[] _rest1302) => {
IC[] _ic1309 = _ic;
return (SEqS(GetC(g_1307, "name", ref _ic1309[227]), "Jumps") ? V.True : V.False);
}, 1, "", true))))) {
PushC(GetC(R_8, "GROUPS", ref _ic215[229]), ref _mc1229[753], Lit(ref _sh[668], _ln[668], ((V)("Jumps")), ((V)("Their own jumps")), Arr(((V)("duchess")), ((V)("mittens"))), InvokeC(Object_keys(DJ_35), "map", ref _mc1229[752], FnTup((V _arrowThis1317, int _argc1310, V n_1316, V _a1313, V _a1314, V _a1315, V[] _rest1311) => {
return new Tup(n_1316, GetI(GetK(DJ_35, n_1316), 1), GetI(GetK(DJ_35, n_1316), 2));
}, 1, "", true))));
}
}
G_37 = InvokeC(GetC(R_8, "GROUPS", ref _ic215[231]), "find", ref _mc1229[754], Fn((V _arrowThis1325, int _argc1318, V g_1324, V _a1321, V _a1322, V _a1323, V[] _rest1319) => {
IC[] _ic1326 = _ic;
return (SEqS(GetC(g_1324, "name", ref _ic1326[230]), "Idle") ? V.True : V.False);
}, 1, "", true));
if (Truthy((G_37 is var _t1335 && !Truthy(_t1335) ? _t1335 : (!(Truthy(InvokeC(GetC(G_37, "items", ref _ic215[232]), "some", ref _mc1229[755], Fn((V _arrowThis1334, int _argc1327, V i_1333, V _a1330, V _a1331, V _a1332, V[] _rest1328) => {
return (SEqS(GetI(i_1333, 0), "idle_quirk") ? V.True : V.False);
}, 1, "", true)))) ? V.True : V.False)))) {
InvokeC(GetC(G_37, "items", ref _ic215[233]), "splice", ref _mc1229[756], ((V)(2D)), ((V)(0D)), Arr(((V)("idle_quirk")), ((V)("Little habit")), ((V)("A habit of its own."))));
}
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
