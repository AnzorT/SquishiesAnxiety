// pet2-anims.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_pet2_anims_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(128);
_mc = NewMC(733);
_sh = new Shape[712];
_ln = new string[][] {
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "featherY", "featherG", "fluffY", "poof", "dustbath", "dustplume", "dustspray" },
new string[] { "dur" },
new string[] { "pitch", "sq" },
new string[] { "pitch", "sq" },
new string[] { "pitch" },
new string[] { "earL", "earR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "mw", "pitch", "sq" },
new string[] { "open", "mw", "pitch", "sq" },
new string[] { "open", "mw", "pitch", "wide" },
new string[] { "open", "mw", "pitch", "wide" },
new string[] { "sq", "pitch", "mw", "close" },
new string[] { "sq", "pitch", "mw", "close" },
new string[] { "open", "hap", "smile" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "sq", "open" },
new string[] { "mw", "pitch" },
new string[] { "mw", "pitch" },
new string[] { "sq", "pitch", "armL", "armR" },
new string[] { "lift", "sq", "pitch" },
new string[] { "lift", "sq", "pitch" },
new string[] { "sq", "armL", "armR" },
new string[] { "sq", "armL", "armR" },
new string[] { "tilt", "wag" },
new string[] { "tilt", "turn", "earL", "earR", "footL", "footR" },
new string[] { "tilt", "turn", "earL", "earR", "footL", "footR" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall" },
new string[] { "sq", "earL", "earR" },
new string[] { "close" },
new string[] { "close" },
new string[] { "dbb" },
new string[] { "dbb" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "lift", "sq" },
new string[] { "tilt", "x", "lift", "spin", "sq", "sit", "close", "hap", "smile", "earL", "earR", "footL", "footR", "armL", "armR", "htilt", "hyaw", "bend", "twist", "lean", "wag", "dbs", "wsk" },
new string[] { "tilt", "x", "lift", "spin", "sq", "footL", "footR", "armL", "armR", "earL", "earR", "htilt", "hyaw", "bend", "twist", "wag" },
new string[] { "tilt", "x", "lift", "spin", "sq", "footL", "footR", "armL", "armR", "earL", "earR", "htilt", "hyaw", "bend", "twist", "wag" },
new string[] { "tilt", "lift", "x" },
new string[] { "tilt", "lift", "x" },
new string[] { "tilt", "x", "lift", "spin", "sq", "sit", "earL", "earR", "close", "wsk" },
new string[] { "sq", "lift", "close", "hap", "smile", "earL", "earR" },
new string[] { "sq", "lift", "twist", "lean", "bend" },
new string[] { "footL", "footR" },
new string[] { "footL", "footR" },
new string[] { "dbh" },
new string[] { "dbh" },
new string[] { "tilt", "lift", "sq" },
new string[] { "tilt", "x", "lift", "spin", "sit", "sq", "close", "hap", "earL", "earR", "wsk" },
new string[] { "tilt", "x", "lift", "spin", "sit", "sq", "close", "footL", "footR", "armL", "armR", "htilt", "hyaw", "bend", "twist", "lean", "wag", "dbs", "wsk" },
new string[] { "h", "ant", "up", "c", "arm", "ev" },
new string[] { "dbb" },
new string[] { "P", "env", "head", "roll", "ear", "chest" },
new string[] { "T", "b", "s", "e" },
new string[] { "T", "b", "s", "e" },
new string[] { "T", "b", "s", "e" },
new string[] { "T", "b", "s", "e", "w" },
new string[] { "T", "b", "s", "e", "w" },
new string[] { "T", "b", "s", "w" },
new string[] { "T", "b", "s", "w", "e" },
new string[] { "T", "b", "s", "w", "e" },
new string[] { "T", "b", "s", "w", "e" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" },
new string[] { "hap", "smile" },
new string[] { "ly" },
new string[] { "armL", "armR", "lift", "sq" },
new string[] { "armL", "armR", "lift", "sq" },
new string[] { "armL", "armR", "sq", "ly" },
new string[] { "sq", "armL", "armR" },
new string[] { "lift", "sq", "armL", "armR" },
new string[] { "wide", "earL", "earR", "sq", "lift", "armL", "armR" },
new string[] { "k", "d1", "d2" },
new string[] { "k", "d1", "d2" },
new string[] { "k" },
new string[] { "earL", "earR", "wide" },
new string[] { "sq", "earL", "earR", "close", "hap", "armL", "armR" },
new string[] { "sq", "earL", "earR" },
new string[] { "sq", "lift", "earL", "earR", "armL", "armR" },
new string[] { "sq", "earL", "earR", "close", "hap", "wide", "lift", "armL", "armR" },
new string[] { "earL", "earR", "wide", "armL", "armR" },
new string[] { "hyaw", "pitch", "htilt", "armL", "twist" },
new string[] { "lx", "ly" },
new string[] { "pitch", "open", "mw", "hyaw" },
new string[] { "pitch", "open", "mw" },
new string[] { "hyaw", "pitch", "htilt", "armL", "twist", "lx", "ly" },
new string[] { "sq", "earL", "earR", "close" },
new string[] { "P", "env", "head", "roll", "ear", "chest", "body" },
new string[] { "sq", "earL", "earR", "close" },
new string[] { "sq", "earL", "earR", "close" },
new string[] { "earL", "earR", "sq", "close", "armL", "armR" },
new string[] { "dur", "k", "em" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "soft", "stretch" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel", "look" },
new string[] { "hap", "smile" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "mw", "pitch" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "h", "ant", "up", "c", "arm", "x", "air", "fall" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "h", "ant", "up", "c", "arm", "x", "air", "fall" },
new string[] { "h", "ant", "up", "c", "arm", "x" },
new string[] { "lift", "sq" },
new string[] { "wide", "sq", "lift" },
new string[] { "hyaw", "lx" },
new string[] { "hyaw", "lx" },
new string[] { "hyaw", "lx" },
new string[] { "hyaw", "lx" },
new string[] { "sq", "wide" },
new string[] { "close", "hap", "wide", "armL", "armR" },
new string[] { "sq", "close", "hap", "armL", "armR" },
new string[] { "sq" },
new string[] { "wide" },
new string[] { "k", "d1", "d2" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "mw", "pitch" },
new string[] { "pitch", "hyaw", "mw", "open" },
new string[] { "pitch", "hyaw", "mw", "open" },
new string[] { "k" },
new string[] { "sq", "close" },
new string[] { "lift", "sq", "close", "armL", "armR" },
new string[] { "dur", "k", "em" },
new string[] { "k", "d1", "d2" },
new string[] { "k", "d1", "d2" },
new string[] { "k", "d1", "d2" },
new string[] { "soft", "stretch" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel", "look" },
new string[] { "hap", "smile" },
new string[] { "wide", "sq" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "earL", "earR" },
new string[] { "lx", "wide", "earL", "earR" },
new string[] { "sq", "earL", "earR", "close", "hap", "pitch" },
new string[] { "sq" },
new string[] { "close", "hap" },
new string[] { "pitch", "earL", "earR" },
new string[] { "armL", "armR", "pitch", "close" },
new string[] { "pitch" },
new string[] { "pitch" },
new string[] { "armL", "armR", "hRx", "hRy", "htilt", "earL", "close" },
new string[] { "tongue", "open", "hLy" },
new string[] { "tongue", "open", "hLy" },
new string[] { "armL", "htilt", "earL", "tongue", "open", "close", "pitch" },
new string[] { "sq", "earL", "earR", "close" },
new string[] { "lift", "sq", "earL", "earR", "tilt", "close" },
new string[] { "dur", "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "soft", "stretch" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel", "look" },
new string[] { "hap", "smile" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wide", "earL", "earR", "sq" },
new string[] { "h", "ant", "up", "c", "arm", "x" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "lx", "wide", "earL", "earR", "sq" },
new string[] { "close", "hap" },
new string[] { "sq", "close", "hap", "earL", "earR" },
new string[] { "sq" },
new string[] { "earL", "earR" },
new string[] { "ly", "pitch", "hap", "smile" },
new string[] { "ly", "pitch" },
new string[] { "pitch" },
new string[] { "mw", "pitch" },
new string[] { "mw", "pitch" },
new string[] { "hap", "smile" },
new string[] { "P", "env", "head", "roll", "ear", "chest", "body", "tail" },
new string[] { "stretch", "soft" },
new string[] { "sq", "close", "hap" },
new string[] { "lift", "spin", "sq", "close", "hap" },
new string[] { "dur", "k", "em" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "soft", "stretch" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel", "look" },
new string[] { "hap", "smile" },
new string[] { "sq", "lift", "pitch" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "sq", "lift", "pitch", "wag" },
new string[] { "wide" },
new string[] { "h", "ant", "up", "c", "arm", "st" },
new string[] { "sq", "earL", "earR" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "mw", "pitch", "earL", "earR" },
new string[] { "mw", "pitch", "earL", "earR" },
new string[] { "wide", "sq", "earL", "earR" },
new string[] { "sq", "close", "hap", "earL", "earR" },
new string[] { "sq" },
new string[] { "close", "hap" },
new string[] { "h", "ant", "up", "c", "arm", "st" },
new string[] { "earL", "earR" },
new string[] { "armL", "armR", "sq", "pitch" },
new string[] { "htilt" },
new string[] { "pitch", "ly" },
new string[] { "open", "mw", "puff" },
new string[] { "open", "mw", "puff" },
new string[] { "armL", "armR", "sq", "pitch", "ly", "htilt", "hap", "smile" },
new string[] { "sq", "close", "earL", "earR" },
new string[] { "lift", "sq", "close", "earL", "earR", "open" },
new string[] { "dur", "k" },
new string[] { "k", "d1", "d2" },
new string[] { "mw" },
new string[] { "mw" },
new string[] { "k", "d1", "d2" },
new string[] { "k" },
new string[] { "soft", "stretch" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel", "look" },
new string[] { "hap", "smile" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "armL", "armR" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "wide", "earL", "earR" },
new string[] { "h", "ant", "up", "c", "arm", "st", "ev" },
new string[] { "lx", "wide", "earL", "earR" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "sq", "close", "hap", "mw", "open" },
new string[] { "sq" },
new string[] { "close", "hap", "mw", "open" },
new string[] { "h", "ant", "up", "c", "arm", "st" },
new string[] { "pitch" },
new string[] { "ly" },
new string[] { "sq" },
new string[] { "wag", "open" },
new string[] { "wag", "sq" },
new string[] { "wag", "sq" },
new string[] { "pitch", "ly", "tilt", "hap", "smile", "open" },
new string[] { "sq", "close", "mw", "open" },
new string[] { "lift", "sq", "close", "mw", "open", "wag", "armL", "armR" },
new string[] { "dur", "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "k" },
new string[] { "soft", "stretch" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel", "look" },
new string[] { "hap", "smile", "tongue", "open" },
new string[] { "x", "tilt", "wag", "bend" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "wide", "earL", "earR", "sq" },
new string[] { "htilt", "hyaw", "lx" },
new string[] { "htilt", "hyaw", "lx" },
new string[] { "htilt", "hyaw", "lx" },
new string[] { "wide", "earL", "earR", "sq" },
new string[] { "sq", "close", "puff", "mw" },
new string[] { "sq" },
new string[] { "close", "puff", "mw", "hap", "tongue", "open" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "wag", "x" },
new string[] { "hap", "tongue", "open" },
new string[] { "earL", "earR", "hyaw" },
new string[] { "lx", "ly" },
new string[] { "htilt", "hyaw" },
new string[] { "htilt" },
new string[] { "htilt", "hyaw", "lx", "ly", "earL", "earR" },
new string[] { "sq" },
new string[] { "pitch", "close", "mw", "sq" },
new string[] { "pitch", "close", "mw", "sq" },
new string[] { "tongue", "open", "hap" },
new string[] { "tongue", "open", "hap" },
new string[] { "sq", "puff", "close", "mw" },
new string[] { "lift", "sq", "puff", "close", "mw", "tongue", "open", "wag" },
new string[] { "dur", "k" },
new string[] { "k" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "k" },
new string[] { "k" },
new string[] { "soft", "stretch" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel", "look" },
new string[] { "hap", "smile" },
new string[] { "wag", "x", "open" },
new string[] { "wag", "x" },
new string[] { "wag", "x" },
new string[] { "lift", "sq" },
new string[] { "wide", "sq", "lift", "bend", "wag" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "h", "ant", "up", "c", "arm", "x", "air", "fall" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "h", "ant", "up", "c", "arm", "x", "air", "fall" },
new string[] { "bend", "wag", "wide", "sq" },
new string[] { "open", "hap", "smile" },
new string[] { "close", "hap", "smile" },
new string[] { "sq", "close", "hap", "wag" },
new string[] { "sq" },
new string[] { "h", "ant", "up", "c", "arm", "st", "spin" },
new string[] { "hap", "smile", "open", "wag" },
new string[] { "hyaw" },
new string[] { "lx" },
new string[] { "hyaw" },
new string[] { "lx" },
new string[] { "armL", "armR", "x", "sq", "pitch" },
new string[] { "armL", "armR", "x", "sq" },
new string[] { "hyaw", "lx", "pitch" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "close", "smile", "hap", "ly", "pitch" },
new string[] { "armL", "armR", "close", "smile", "hap", "ly", "pitch", "htilt" },
new string[] { "sq", "close", "hap" },
new string[] { "lift", "spin", "sq", "close", "hap", "open" },
new string[] { "dur", "k" },
new string[] { "k", "d1", "d2" },
new string[] { "k", "d1", "d2" },
new string[] { "k" },
new string[] { "soft", "stretch" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel", "look" },
new string[] { "hap", "smile" },
new string[] { "pitch", "sq" },
new string[] { "wag", "tilt", "x" },
new string[] { "wide", "sq" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "lx", "wide", "sq" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "sq", "close", "hap" },
new string[] { "sq" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift", "close", "hap", "smile" },
new string[] { "hap", "smile" },
new string[] { "wag", "hap", "smile" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "hap", "smile" },
new string[] { "sq", "close", "hap" },
new string[] { "sq", "lift", "close", "hap", "wag" },
new string[] { "dur", "k" },
new string[] { "k", "d1", "d2" },
new string[] { "k", "d1", "d2" },
new string[] { "k", "d1", "d2" },
new string[] { "soft", "stretch" },
new string[] { "happy", "surprised", "squish", "quirk", "press", "rel", "look" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" },
new string[] { "smile" },
new string[] { "pitch", "sq", "earL", "earR" },
new string[] { "pitch", "sq", "earL", "earR", "x" },
new string[] { "x", "pitch" },
new string[] { "armL", "armR", "sq", "lift" },
new string[] { "armL", "armR", "sq", "lift", "earL", "earR" },
new string[] { "tilt", "x", "htilt" },
new string[] { "armL", "armR", "earL", "earR" },
new string[] { "armL", "armR" },
new string[] { "h", "ant", "up", "c", "arm", "spin", "ev" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "pitch", "sq" },
new string[] { "pitch", "sq", "tilt" },
new string[] { "tilt", "pitch" },
new string[] { "armL", "armR", "htilt" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "h", "ant", "up", "c", "arm", "x", "air", "fall" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "h", "ant", "up", "c", "arm", "x", "air", "fall" },
new string[] { "h", "ant", "up", "c", "arm", "x" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "mw", "pitch" },
new string[] { "stretch" },
new string[] { "smile" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "h", "ant", "up", "c", "arm", "x", "air", "fall" },
new string[] { "tilt", "sq", "lift", "close", "hap", "smile", "earL", "earR" },
new string[] { "tilt", "sq", "earL", "earR", "hap" },
new string[] { "tilt", "sq", "lift", "close" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "h", "ant", "up", "c", "arm", "spin", "air", "fall" },
new string[] { "stretch" },
new string[] { "dbb", "lift", "sq", "smile" },
new string[] { "P", "env", "head", "roll", "ear", "chest", "body", "tail" },
new string[] { "h", "ant", "up", "c", "arm", "ev" },
new string[] { "lift", "sq" },
new string[] { "hap", "open", "smile" },
new string[] { "hap", "smile", "open" },
new string[] { "stretch", "soft" },
new string[] { "smile" },
new string[] { "armL", "armR" },
new string[] { "wag" },
new string[] { "wag", "x" },
new string[] { "wag", "x" },
new string[] { "wag", "x" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "armL", "armR", "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "stretch" },
new string[] { "smile" },
new string[] { "armL", "armR" },
new string[] { "sq" },
new string[] { "h", "ant", "up", "c", "arm", "land", "ev" },
new string[] { "wag", "x", "tilt" },
new string[] { "wag", "x", "tilt" },
new string[] { "wag", "x", "tilt" },
new string[] { "hap", "smile" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "hap" },
new string[] { "stretch" },
new string[] { "smile", "tongue", "open" },
new string[] { "x", "tilt", "wag", "bend" },
new string[] { "pitch", "sq", "lift", "armL", "armR", "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "pitch", "sq", "lift", "armL", "armR", "wag" },
new string[] { "spin" },
new string[] { "spin", "tilt" },
new string[] { "tilt" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "stretch" },
new string[] { "smile", "hap", "open" },
new string[] { "tilt", "bend", "wag" },
new string[] { "tilt", "bend", "wag" },
new string[] { "h", "ant", "up", "c", "arm", "x", "air", "fall" },
new string[] { "sq", "lift", "bend" },
new string[] { "sq", "lift", "bend" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "sq" },
new string[] { "h", "ant", "up", "c", "arm", "x", "air", "fall", "land" },
new string[] { "tilt", "close" },
new string[] { "x", "tilt", "close", "cross" },
new string[] { "x" },
new string[] { "h", "ant", "up", "c", "arm", "spin" },
new string[] { "open" },
new string[] { "stretch" },
new string[] { "smile", "hap" },
new string[] { "x", "tilt", "wag", "htilt" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "sq", "lift", "pitch" },
new string[] { "sq", "lift", "pitch" },
new string[] { "spin" },
new string[] { "spin" },
new string[] { "stretch" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "hap", "smile" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "sq", "open", "hap", "smile" },
new string[] { "mw", "pitch" },
new string[] { "mw", "pitch" },
new string[] { "pitch", "sq", "open" },
new string[] { "pitch", "sq", "open" },
new string[] { "earL", "earR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "ear", "side", "tail", "nose" },
new string[] { "ear", "tail", "earTap", "lbl" },
new string[] { "ear", "side", "tail", "nose" },
new string[] { "ear", "tail", "earTap", "lbl" },
new string[] { "ear", "tail" },
new string[] { "ear", "tail", "earTap", "lbl" },
new string[] { "tail" },
new string[] { "ear", "tail", "lbl" },
new string[] { "ear", "tail" },
new string[] { "ear", "side", "foot", "nose", "tail" },
new string[] { "ear", "tail", "earTap", "lbl" },
new string[] { "tail", "nose" },
new string[] { "ear", "tail", "lbl" },
new string[] { "tail" },
new string[] { "ear", "tail", "lbl" },
new string[] { "ear", "foot", "tail" },
new string[] { "ear", "tail", "noWalk", "earTap", "lbl" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" },
new string[] { "close", "hap" },
new string[] { "pitch" },
new string[] { "pitch" },
new string[] { "earL", "earR", "close", "hap" },
new string[] { "cross" },
new string[] { "cross", "hap" },
new string[] { "hap" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "sq", "earL", "earR" },
new string[] { "sq", "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "cross" },
new string[] { "cross" },
new string[] { "hyaw" },
new string[] { "hyaw" },
new string[] { "sq" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "close", "earL", "earR", "pitch", "sq", "hap", "smile" },
new string[] { "close", "hap", "smile", "earL", "earR", "pitch", "sq" },
new string[] { "cross" },
new string[] { "cross" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "sq" },
new string[] { "sq", "earL", "earR" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "close", "hap", "pitch", "earL", "earR" },
new string[] { "close", "hap", "pitch", "earL", "earR" },
new string[] { "cross" },
new string[] { "cross" },
new string[] { "sq" },
new string[] { "wag", "curl" },
new string[] { "wag", "curl" },
new string[] { "wag", "curl" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "sq", "earL", "earR" },
new string[] { "sq", "earL", "earR" },
new string[] { "cross" },
new string[] { "mw", "pitch" },
new string[] { "mw", "pitch" },
new string[] { "cross" },
new string[] { "sq" },
new string[] { "wide" },
new string[] { "wide" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wide" },
new string[] { "wide" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "sq", "earL", "earR" },
new string[] { "sq", "earL", "earR" },
new string[] { "cross" },
new string[] { "cross" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "close", "hap", "tongue", "open", "pitch" },
new string[] { "close", "hap", "tongue", "open", "pitch" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "cross" },
new string[] { "cross" },
new string[] { "tongue", "open" },
new string[] { "tongue", "open" },
new string[] { "sq", "hap", "tongue", "open" },
new string[] { "footL", "footR" },
new string[] { "footL", "footR" },
new string[] { "footL", "footR" },
new string[] { "tongue", "open", "hap" },
new string[] { "hap", "smile" },
new string[] { "hap", "smile" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "cross" },
new string[] { "cross" },
new string[] { "sq" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "h", "ant", "up", "c", "arm", "x", "air", "fall" },
new string[] { "wag", "sq" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wide", "sq" },
new string[] { "wide" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "hap", "smile" },
new string[] { "close", "pitch" },
new string[] { "close", "hap", "smile", "pitch" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "cross" },
new string[] { "tongue", "open" },
new string[] { "tongue", "open" },
new string[] { "cross" },
new string[] { "sq" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "bend", "wag" },
new string[] { "bend", "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "mw", "pitch" },
new string[] { "pitch", "sq" },
new string[] { "pitch", "sq" },
new string[] { "pitch" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "hap", "smile" },
new string[] { "armL", "armR", "earL", "earR" },
new string[] { "armL", "armR", "earL", "earR" },
new string[] { "chewMs", "chewN", "open", "crumbs", "txt", "pre", "post", "yum", "love" },
new string[] { "open", "mw" },
new string[] { "open", "mw" },
new string[] { "hap", "smile" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "chewMs", "chewN", "open", "crumbs", "txt", "yum", "love" },
new string[] { "mw", "pitch" },
new string[] { "mw", "pitch" },
new string[] { "mw" },
new string[] { "mw" },
new string[] { "hap", "smile" },
new string[] { "tilt", "turn", "earL", "earR", "footR" },
new string[] { "tilt", "turn", "earL", "earR", "footR" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall" },
new string[] { "chewMs", "chewN", "open", "txt", "pre", "yum", "love" },
new string[] { "hap", "smile" },
new string[] { "wag" },
new string[] { "chewMs", "chewN", "open", "crumbs", "headY", "txt", "yum", "love" },
new string[] { "mw", "pitch" },
new string[] { "mw", "pitch" },
new string[] { "open", "mw" },
new string[] { "open", "mw", "hap", "smile" },
new string[] { "wag" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "chewMs", "chewN", "open", "crumbs", "headY", "txt", "pre", "yum", "love" },
new string[] { "pitch", "sq" },
new string[] { "pitch", "sq" },
new string[] { "hap", "smile" },
new string[] { "wag" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "chewMs", "chewN", "open", "crumbs", "txt", "post", "yum", "love" },
new string[] { "sq", "pitch", "mw" },
new string[] { "sq", "pitch", "mw" },
new string[] { "tongue", "open", "pitch" },
new string[] { "tongue" },
new string[] { "tongue", "open", "pitch" },
new string[] { "hap", "smile" },
new string[] { "x", "tilt", "wag" },
new string[] { "chewMs", "chewN", "open", "crumbs", "txt", "pre", "post", "yum", "love" },
new string[] { "hyaw", "lx" },
new string[] { "hyaw" },
new string[] { "lx" },
new string[] { "hyaw" },
new string[] { "lx" },
new string[] { "open", "hap", "smile" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "sq", "open" },
new string[] { "h", "ant", "up", "c", "arm", "spin" },
new string[] { "chewMs", "chewN", "open", "crumbs", "txt", "pre", "yum", "love" },
new string[] { "wag", "pitch", "ly" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "pitch", "ly" },
new string[] { "tongue", "open", "pitch", "htilt", "winkR" },
new string[] { "tongue", "open", "pitch", "htilt", "winkR" },
new string[] { "hap", "smile" },
new string[] { "wag" },
new string[] { "chewMs", "chewN", "open", "crumbs", "txt", "pre", "post", "yum", "love" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V KEYS_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
KEYS_8 = Arr(((V)("tilly")), ((V)("pico")), ((V)("clover")), ((V)("chilla")), ((V)("mimi")), ((V)("puddles")), ((V)("bean")), ((V)("zippy")), ((V)("mango")));
Call(Named(boot_65 => Fn((V _self9, int _argc10, V _a12, V _a13, V _a14, V _a15, V[] _rest11) => {
MC[] _mc91 = _mc;
IC[] _ic64 = _ic;
V R_16 = default;
V TL_17 = default;
V S_18 = default;
V hand_19 = default;
V both_20 = default;
V o_21 = default;
V NOHANDS_22 = default;
V jump_23 = default;
V look_24 = default;
V shake_25 = default;
V swing_26 = default;
V steps_27 = default;
V jelly_28 = default;
V popcorn_29 = default;
V install_30 = default;
V loopN_31 = default;
V para_32 = default;
V bob_33 = default;
V crest_34 = default;
V flap_35 = default;
V chirp_36 = default;
V quack_37 = default;
V squeak_38 = default;
V snort_39 = default;
V dook_40 = default;
V twitch_41 = default;
V flutter_42 = default;
V stepTo_43 = default;
V waddle_44 = default;
V binky_45 = default;
V thump_46 = default;
V slowBlink_47 = default;
V bathIn_48 = default;
V BLIE_49 = default;
V BA_50 = default;
V BB_51 = default;
V bmix_52 = default;
V flopIn_53 = default;
V rolls_54 = default;
V rollUp_55 = default;
V rollBath_56 = default;
V dustOff_57 = default;
V bathOut_58 = default;
V eyeLick_59 = default;
V headShake_60 = default;
V CARDS_61 = default;
V MOVES_62 = default;
V DANCES_63 = default;
if (_self9.IsNullish) _self9 = GlobalV;
R_16 = GetC(GV("window", ref _ic64[0]), "RiveRig", ref _ic64[1]);
if ((((((!(Truthy(R_16)) || !(Truthy(GetC(R_16, "PETLIB", ref _ic64[2])))) || !(Truthy(GetC(GetC(R_16, "PETLIB", ref _ic64[3]), "install", ref _ic64[4])))) || !(Truthy(GetC(R_16, "SOFT", ref _ic64[5])))) || !(Truthy(GetC(R_16, "DEFS", ref _ic64[6])))) || !(Truthy(GetC(GetC(R_16, "DEFS", ref _ic64[7]), "mango", ref _ic64[8]))))) {
Call(GV("setTimeout", ref _ic64[9]), V.Undef, boot_65.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_16, "pet2V", ref _ic64[10]))) {
return default;
}
SetC(R_16, "pet2V", ((V)(1D)), ref _ic64[11]);
{ V _t66 = GetC(R_16, "PETLIB", ref _ic64[12]);
if (_t66.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t66));
{ V _t67 = Get(_t66, "TL");
TL_17 = _t67; }
{ V _t68 = Get(_t66, "S");
S_18 = _t68; }
{ V _t69 = Get(_t66, "hand");
hand_19 = _t69; }
{ V _t70 = Get(_t66, "both");
both_20 = _t70; }
{ V _t71 = Get(_t66, "o");
o_21 = _t71; }
{ V _t72 = Get(_t66, "NOHANDS");
NOHANDS_22 = _t72; }
{ V _t73 = Get(_t66, "jump");
jump_23 = _t73; }
{ V _t74 = Get(_t66, "look");
look_24 = _t74; }
{ V _t75 = Get(_t66, "shake");
shake_25 = _t75; }
{ V _t76 = Get(_t66, "swing");
swing_26 = _t76; }
{ V _t77 = Get(_t66, "steps");
steps_27 = _t77; }
{ V _t78 = Get(_t66, "jelly");
jelly_28 = _t78; }
{ V _t79 = Get(_t66, "popcorn");
popcorn_29 = _t79; }
{ V _t80 = Get(_t66, "install");
install_30 = _t80; } }
InvokeC(KEYS_8, "forEach", ref _mc91[1], Fn((V _arrowThis88, int _argc81, V k_87, V _a84, V _a85, V _a86, V[] _rest82) => {
MC[] _mc90 = _mc;
IC[] _ic89 = _ic;
return InvokeC(GetC(R_16, "SOFT", ref _ic89[13]), "add", ref _mc90[0], k_87);
}, 1, "", true));
if (Truthy(GetC(R_16, "PRE", ref _ic64[14]))) {
Object_assign(GetC(R_16, "PRE", ref _ic64[15]), Lit(ref _sh[7], _ln[7], Lit(ref _sh[0], _ln[0], ((V)(2D)), ((V)(10D)), ((V)((-9D))), ((V)(9D)), ((V)(1800D)), Arr(((V)(0.8)), ((V)(1.1))), Arr(((V)("#ffef9a")), ((V)("#e6e7ee")), ((V)("#cfd0d8"))), ((V)("leaf"))), Lit(ref _sh[1], _ln[1], ((V)(2D)), ((V)(10D)), ((V)((-9D))), ((V)(9D)), ((V)(1800D)), Arr(((V)(0.8)), ((V)(1.1))), Arr(((V)("#a9e25c")), ((V)("#fff07a")), ((V)("#86c84a"))), ((V)("leaf"))), Lit(ref _sh[2], _ln[2], ((V)(2D)), ((V)(9D)), ((V)((-8D))), ((V)(8D)), ((V)(1700D)), Arr(((V)(0.7)), ((V)(1D))), Arr(((V)("#fff6c2")), ((V)("#ffe46a")), ((V)("#ffffff"))), ((V)("leaf"))), Lit(ref _sh[3], _ln[3], ((V)(3D)), ((V)(14D)), ((V)((-6D))), ((V)(3D)), ((V)(1300D)), Arr(((V)(1.8)), ((V)(3.4))), Arr(((V)("#f2f1f7")), ((V)("#e2e1ea")), ((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[4], _ln[4], ((V)(3D)), ((V)(16D)), ((V)((-13D))), ((V)(4D)), ((V)(1500D)), Arr(((V)(2.8)), ((V)(4.8))), ((V)("haze"))), Lit(ref _sh[5], _ln[5], ((V)(1D)), ((V)(5D)), ((V)((-21D))), ((V)((-2D))), ((V)(1900D)), Arr(((V)(4D)), ((V)(6.2))), ((V)("haze"))), Lit(ref _sh[6], _ln[6], ((V)(4D)), ((V)(24D)), ((V)((-22D))), ((V)(55D)), ((V)(900D)), Arr(((V)(0.3)), ((V)(0.65))), Arr(((V)("#b5ada1")), ((V)("#d8d1c6")), ((V)("#f3f0ea"))), ((V)("dot")))));
}
loopN_31 = Fn((V _arrowThis100, int _argc92, V t_98, V n_99, V _a96, V _a97, V[] _rest93) => {
MC[] _mc101 = _mc;
IC[] _ic102 = _ic;
return Object_assign(InvokeC(t_98, "loop", ref _mc101[2]), Lit(ref _sh[8], _ln[8], ((V)((ToNum(GetC(t_98, "t", ref _ic102[16])) * ToNum((n_99 is var _t103 && Truthy(_t103) ? _t103 : ((V)(3D)))))))));
}, 2, "", true);
para_32 = Fn((V _arrowThis113, int _argc104, V t_110, V from_111, V fn_112, V _a109, V[] _rest105) => {
MC[] _mc116 = _mc;
IC[] _ic115 = _ic;
V e_114 = default;
e_114 = GetC(t_110, "t", ref _ic115[17]);
InvokeC(t_110, "at", ref _mc116[3], from_111);
Call(fn_112, V.Undef, t_110);
return InvokeC(t_110, "at", ref _mc116[4], ((V)(Max(ToNum(e_114), ToNum(GetC(t_110, "t", ref _ic115[18]))))));
return default;
}, 3, "", true);
bob_33 = Fn((V _arrowThis127, int _argc117, V t_123, V n_124, V per_125, V a_126, V[] _rest118) => {
MC[] _mc131 = _mc;
a_126 = (a_126 is var _t128 && Truthy(_t128) ? _t128 : ((V)(0.14)));
{
double i_129 = 0;
i_129 = 0D;
while (true) {
if (!(Lt(((V)(i_129)), n_124))) break;
InvokeC(InvokeC(t_123, "to", ref _mc131[5], ((V)((ToNum(per_125) * 0.4))), Lit(ref _sh[10], _ln[10], ((V)((-ToNum(a_126)))), ((V)(0.025))), ((V)("o"))), "to", ref _mc131[6], ((V)((ToNum(per_125) * 0.6))), Lit(ref _sh[9], _ln[9], ((V)((ToNum(a_126) * 0.25))), ((V)(0D))), ((V)("io")));
i_129++;
}
}
return InvokeC(t_123, "to", ref _mc131[7], ((V)(120D)), Lit(ref _sh[11], _ln[11], ((V)(0D))), ((V)("io")));
return default;
}, 4, "", true);
crest_34 = Fn((V _arrowThis142, int _argc132, V t_138, V v_139, V d_140, V ez_141, V[] _rest133) => {
MC[] _mc145 = _mc;
return InvokeC(t_138, "to", ref _mc145[8], (d_140 is var _t143 && Truthy(_t143) ? _t143 : ((V)(140D))), Lit(ref _sh[12], _ln[12], v_139, v_139), (ez_141 is var _t144 && Truthy(_t144) ? _t144 : ((V)("o"))));
}, 4, "", true);
flap_35 = Fn((V _arrowThis156, int _argc146, V t_152, V n_153, V per_154, V A_155, V[] _rest147) => {
MC[] _mc159 = _mc;
{
double i_157 = 0;
i_157 = 0D;
while (true) {
if (!(Lt(((V)(i_157)), n_153))) break;
InvokeC(InvokeC(t_152, "to", ref _mc159[9], ((V)((ToNum(per_154) * 0.45))), Lit(ref _sh[14], _ln[14], A_155, A_155), ((V)("o"))), "to", ref _mc159[10], ((V)((ToNum(per_154) * 0.55))), Lit(ref _sh[13], _ln[13], ((V)((ToNum(A_155) * 0.25))), ((V)((ToNum(A_155) * 0.25)))), ((V)("io")));
i_157++;
}
}
return t_152;
return default;
}, 4, "", true);
chirp_36 = Fn((V _arrowThis168, int _argc160, V t_166, V a_167, V _a164, V _a165, V[] _rest161) => {
MC[] _mc170 = _mc;
return InvokeC(InvokeC(InvokeC(t_166, "to", ref _mc170[11], ((V)(90D)), Lit(ref _sh[16], _ln[16], ((V)((0.5 * ToNum((a_167 is var _t169 && Truthy(_t169) ? _t169 : ((V)(1D))))))), ((V)(0.6)), ((V)(0.08))), ((V)("o"))), "e", ref _mc170[12], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc170[13], ((V)(140D)), Lit(ref _sh[15], _ln[15], ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
}, 2, "", true);
quack_37 = Fn((V _arrowThis178, int _argc171, V t_177, V _a174, V _a175, V _a176, V[] _rest172) => {
MC[] _mc179 = _mc;
return InvokeC(InvokeC(InvokeC(t_177, "to", ref _mc179[14], ((V)(90D)), Lit(ref _sh[18], _ln[18], ((V)(0.65)), ((V)(1.1)), ((V)(0.12)), ((V)((-0.03)))), ((V)("o"))), "e", ref _mc179[15], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc179[16], ((V)(170D)), Lit(ref _sh[17], _ln[17], ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "", true);
squeak_38 = Fn((V _arrowThis187, int _argc180, V t_186, V _a183, V _a184, V _a185, V[] _rest181) => {
MC[] _mc188 = _mc;
return InvokeC(InvokeC(InvokeC(t_186, "to", ref _mc188[17], ((V)(70D)), Lit(ref _sh[20], _ln[20], ((V)(0.4)), ((V)(0.55)), ((V)(0.1)), ((V)(0.3))), ((V)("o"))), "e", ref _mc188[18], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc188[19], ((V)(140D)), Lit(ref _sh[19], _ln[19], ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "", true);
snort_39 = Fn((V _arrowThis197, int _argc189, V t_195, V n_196, V _a193, V _a194, V[] _rest190) => {
MC[] _mc201 = _mc;
{
double i_198 = 0;
i_198 = 0D;
while (true) {
if (!(Lt(((V)(i_198)), (n_196 is var _t200 && Truthy(_t200) ? _t200 : ((V)(2D)))))) break;
InvokeC(InvokeC(t_195, "to", ref _mc201[20], ((V)(80D)), Lit(ref _sh[22], _ln[22], ((V)(0.05)), ((V)(0.1)), ((V)(0.75)), ((V)(0.5))), ((V)("o"))), "to", ref _mc201[21], ((V)(170D)), Lit(ref _sh[21], _ln[21], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
i_198++;
}
}
return t_195;
return default;
}, 2, "", true);
dook_40 = Fn((V _arrowThis210, int _argc202, V t_208, V n_209, V _a206, V _a207, V[] _rest203) => {
MC[] _mc211 = _mc;
InvokeC(t_208, "to", ref _mc211[22], ((V)(120D)), Lit(ref _sh[23], _ln[23], ((V)(0.35)), ((V)(1D)), ((V)(1D))), ((V)("o")));
{
double i_212 = 0;
i_212 = 0D;
while (true) {
if (!(Lt(((V)(i_212)), (n_209 is var _t214 && Truthy(_t214) ? _t214 : ((V)(3D)))))) break;
InvokeC(InvokeC(t_208, "to", ref _mc211[23], ((V)(80D)), Lit(ref _sh[25], _ln[25], ((V)(1.6)), ((V)((-0.05)))), ((V)("o"))), "to", ref _mc211[24], ((V)(90D)), Lit(ref _sh[24], _ln[24], ((V)(0D)), ((V)(0.04))), ((V)("i")));
i_212++;
}
}
InvokeC(t_208, "e", ref _mc211[25], ((V)("emit")), ((V)("note")), ((V)("head")));
return InvokeC(t_208, "to", ref _mc211[26], ((V)(140D)), Lit(ref _sh[26], _ln[26], ((V)(0D)), ((V)(0.1))), ((V)("io")));
return default;
}, 2, "", true);
twitch_41 = Fn((V _arrowThis223, int _argc215, V t_221, V n_222, V _a219, V _a220, V[] _rest216) => {
return Invoke(t_221, "osc", ((V)((ToNum((n_222 is var _t224 && Truthy(_t224) ? _t224 : ((V)(3D)))) * 150D))), (n_222 is var _t225 && Truthy(_t225) ? _t225 : ((V)(3D))), Lit(ref _sh[27], _ln[27], ((V)(0.7)), ((V)(0.04))), Lit(ref _sh[28], _ln[28], ((V)(1D)), ((V)(0D))), ((V)("o")));
}, 2, "", true);
flutter_42 = Fn((V _arrowThis237, int _argc226, V t_232, V h_233, V dur_234, V n_235, V[] _rest227) => {
MC[] _mc240 = _mc;
IC[] _ic241 = _ic;
V b_238 = default;
V e_239 = default;
V x_236 = default;
x_236 = (_argc226 > 4 ? _rest227[0] : V.Undef);
InvokeC(t_232, "to", ref _mc240[27], ((V)(120D)), Lit(ref _sh[29], _ln[29], ((V)(0.12)), ((V)((-0.08))), ((V)((-6D))), ((V)((-6D)))), ((V)("io")));
b_238 = GetC(t_232, "t", ref _ic241[19]);
InvokeC(InvokeC(t_232, "to", ref _mc240[28], ((V)((ToNum(dur_234) * 0.45))), Call(o_21, V.Undef, Lit(ref _sh[31], _ln[31], h_233, ((V)((-0.08))), ((V)(0.06))), (x_236 is var _t242 && Truthy(_t242) ? _t242 : NewObj(0).V)), ((V)("o"))), "to", ref _mc240[29], ((V)((ToNum(dur_234) * 0.55))), Lit(ref _sh[30], _ln[30], ((V)(0D)), ((V)((-0.02))), ((V)(0D))), ((V)("io")));
e_239 = GetC(t_232, "t", ref _ic241[20]);
InvokeC(t_232, "at", ref _mc240[30], b_238);
Call(flap_35, V.Undef, t_232, n_235, ((V)((ToNum(dur_234) / ToNum(n_235)))), ((V)(115D)));
InvokeC(t_232, "at", ref _mc240[31], e_239);
return InvokeC(InvokeC(t_232, "to", ref _mc240[32], ((V)(90D)), Lit(ref _sh[33], _ln[33], ((V)(0.1)), ((V)(10D)), ((V)(10D))), ((V)("o"))), "to", ref _mc240[33], ((V)(170D)), Lit(ref _sh[32], _ln[32], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 5, "", true);
stepTo_43 = Fn((V _arrowThis254, int _argc243, V t_249, V xs_250, V per_251, V h_252, V[] _rest244) => {
MC[] _mc268 = _mc;
V x_253 = default;
x_253 = (_argc243 > 4 ? _rest244[0] : V.Undef);
InvokeC(xs_250, "forEach", ref _mc268[36], Fn((V _arrowThis263, int _argc255, V X_261, V i_262, V _a259, V _a260, V[] _rest256) => {
MC[] _mc267 = _mc;
V f_264 = default;
f_264 = ((V)((NumTruthy((ToNum(i_262) % 2D)) ? "footL" : "footR")));
InvokeC(InvokeC(t_249, "to", ref _mc267[34], ((V)((ToNum(per_251) * 0.5))), Call(o_21, V.Undef, NewObj(3).PutK(f_264, (h_252 is var _t265 && Truthy(_t265) ? _t265 : ((V)(3D)))).Put("x", X_261).Put("tilt", ((V)((NumTruthy((ToNum(i_262) % 2D)) ? (-2D) : 2D)))).V, (x_253 is var _t266 && Truthy(_t266) ? _t266 : NewObj(0).V)), ((V)("o"))), "to", ref _mc267[35], ((V)((ToNum(per_251) * 0.5))), NewObj(2).PutK(f_264, ((V)(0D))).Put("tilt", ((V)(0D))).V, ((V)("i")));
return default;
}, 2, "", true));
return t_249;
return default;
}, 5, "", true);
waddle_44 = Fn((V _arrowThis278, int _argc269, V t_275, V xs_276, V per_277, V _a274, V[] _rest270) => {
MC[] _mc291 = _mc;
InvokeC(xs_276, "forEach", ref _mc291[39], Fn((V _arrowThis287, int _argc279, V X_285, V i_286, V _a283, V _a284, V[] _rest280) => {
MC[] _mc290 = _mc;
V f_288 = default;
double d_289 = 0;
f_288 = ((V)((NumTruthy((ToNum(i_286) % 2D)) ? "footL" : "footR")));
d_289 = (NumTruthy((ToNum(i_286) % 2D)) ? (-1D) : 1D);
InvokeC(InvokeC(t_275, "to", ref _mc290[37], ((V)((ToNum(per_277) * 0.5))), NewObj(5).PutK(f_288, ((V)(2.6))).Put("x", X_285).Put("tilt", ((V)((d_289 * 7D)))).Put("lean", ((V)((d_289 * 1.5)))).Put("wag", ((V)((d_289 * 20D)))).V, ((V)("o"))), "to", ref _mc290[38], ((V)((ToNum(per_277) * 0.5))), NewObj(3).PutK(f_288, ((V)(0D))).Put("tilt", ((V)((d_289 * 2D)))).Put("lean", ((V)(0D))).V, ((V)("i")));
return default;
}, 2, "", true));
return InvokeC(t_275, "to", ref _mc291[40], ((V)(160D)), Lit(ref _sh[34], _ln[34], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 3, "", true);
binky_45 = Fn((V _arrowThis301, int _argc292, V t_298, V s_299, V h_300, V _a297, V[] _rest293) => {
return Call(jump_23, V.Undef, t_298, Lit(ref _sh[37], _ln[37], (h_300 is var _t302 && Truthy(_t302) ? _t302 : ((V)(12D))), ((V)(150D)), ((V)(240D)), ((V)(0.18)), ((V)(20D)), Lit(ref _sh[35], _ln[35], ((V)((ToNum(s_299) * 10D))), ((V)((ToNum(s_299) * 0.35))), ((V)(28D)), ((V)(28D)), ((V)((LtN(s_299, 0D) ? 3.5 : 0D))), ((V)((GtN(s_299, 0D) ? 3.5 : 0D)))), Lit(ref _sh[36], _ln[36], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))));
}, 3, "", true);
thump_46 = Fn((V _arrowThis311, int _argc303, V t_309, V s_310, V _a307, V _a308, V[] _rest304) => {
MC[] _mc315 = _mc;
IC[] _ic314 = _ic;
V k_312 = default;
k_312 = Call(S_18, V.Undef, (s_310 is var _t313 && Truthy(_t313) ? _t313 : ((V)(1D))));
return InvokeC(InvokeC(InvokeC(InvokeC(t_309, "to", ref _mc315[41], ((V)(200D)), NewObj(5).PutK(GetC(k_312, "foot", ref _ic314[22]), ((V)(3.5))).Put("sq", ((V)((-0.03)))).Put("earL", ((V)(18D))).Put("earR", ((V)(18D))).Put("wide", ((V)(0.6))).V, ((V)("io"))), "to", ref _mc315[42], ((V)(70D)), NewObj(2).PutK(GetC(k_312, "foot", ref _ic314[21]), ((V)(0D))).Put("sq", ((V)(0.12))).V, ((V)("i"))), "e", ref _mc315[43], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(3D))), "to", ref _mc315[44], ((V)(160D)), Lit(ref _sh[38], _ln[38], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "", true);
slowBlink_47 = Fn((V _arrowThis323, int _argc316, V t_322, V _a319, V _a320, V _a321, V[] _rest317) => {
MC[] _mc324 = _mc;
return InvokeC(InvokeC(InvokeC(t_322, "to", ref _mc324[45], ((V)(380D)), Lit(ref _sh[40], _ln[40], ((V)(1D))), ((V)("io"))), "wait", ref _mc324[46], ((V)(250D))), "to", ref _mc324[47], ((V)(420D)), Lit(ref _sh[39], _ln[39], ((V)(0D))), ((V)("io")));
}, 1, "", true);
bathIn_48 = Fn((V _arrowThis332, int _argc325, V t_331, V _a328, V _a329, V _a330, V[] _rest326) => {
MC[] _mc335 = _mc;
IC[] _ic334 = _ic;
V a_333 = default;
a_333 = GetC(t_331, "t", ref _ic334[23]);
InvokeC(InvokeC(t_331, "to", ref _mc335[48], ((V)(240D)), Lit(ref _sh[42], _ln[42], ((V)(1.12))), ((V)("o"))), "to", ref _mc335[49], ((V)(170D)), Lit(ref _sh[41], _ln[41], ((V)(1D))), ((V)("io")));
InvokeC(t_331, "at", ref _mc335[50], Add(a_333, ((V)(90D))));
Call(jump_23, V.Undef, t_331, Lit(ref _sh[43], _ln[43], ((V)(8D)), ((V)(120D)), ((V)(190D)), ((V)(0.12)), ((V)(30D))));
return InvokeC(InvokeC(InvokeC(t_331, "to", ref _mc335[51], ((V)(220D)), Lit(ref _sh[44], _ln[44], ((V)((-2.5))), ((V)(0.1))), ((V)("io"))), "e", ref _mc335[52], ((V)("emit")), ((V)("dustbath")), Arr(((V)(36D)), ((V)(84D))), ((V)(2D))), "e", ref _mc335[53], ((V)("emit")), ((V)("dustbath")), Arr(((V)(64D)), ((V)(84D))), ((V)(2D)));
return default;
}, 1, "", true);
BLIE_49 = Lit(ref _sh[45], _ln[45], ((V)(99D)), ((V)((-43.5))), ((V)(26.5)), ((V)((-16D))), ((V)(0.1)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(18D)), ((V)(50D)), ((V)(1.5)), ((V)(1.5)), ((V)((-8D))), ((V)((-8D))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)));
BA_50 = Lit(ref _sh[46], _ln[46], ((V)(105D)), ((V)((-42D))), ((V)(28.5)), ((V)((-82D))), ((V)(0.18)), ((V)(3.4)), ((V)(1.2)), ((V)((-28D))), ((V)(6D)), ((V)(27D)), ((V)(50D)), ((V)((-11D))), ((V)((-0.14))), ((V)((-14D))), ((V)((-0.12))), ((V)((-32D))));
BB_51 = Lit(ref _sh[47], _ln[47], ((V)(95D)), ((V)((-46D))), ((V)(25.5)), ((V)(38D)), ((V)(0.18)), ((V)(0.6)), ((V)(3.4)), ((V)(6D)), ((V)((-28D))), ((V)(26D)), ((V)(55D)), ((V)(11D)), ((V)(0.14)), ((V)(18D)), ((V)(0.12)), ((V)(32D)));
bmix_52 = Fn((V _arrowThis344, int _argc336, V o_342, V g_343, V _a340, V _a341, V[] _rest337) => {
V r_345 = default;
r_345 = NewObj(0).V;
{
foreach (V _k346 in ForInKeys(o_342)) {
V k_347 = default;
k_347 = _k346;
SetK(r_345, k_347, Add(GetK(BLIE_49, k_347), ((V)(((ToNum(GetK(o_342, k_347)) - ToNum(GetK(BLIE_49, k_347))) * ToNum(g_343))))));
}
}
return r_345;
return default;
}, 2, "", true);
flopIn_53 = Fn((V _arrowThis355, int _argc348, V t_354, V _a351, V _a352, V _a353, V[] _rest349) => {
MC[] _mc356 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_354, "to", ref _mc356[54], ((V)(220D)), Lit(ref _sh[51], _ln[51], ((V)(0.22)), ((V)((-4D))), ((V)(0.7)), ((V)(1D)), ((V)(1D)), ((V)(10D)), ((V)(10D))), ((V)("io"))), "to", ref _mc356[55], ((V)(200D)), Lit(ref _sh[50], _ln[50], ((V)(44D)), ((V)((-17D))), ((V)(9D)), ((V)((-6D))), ((V)(0.06)), ((V)(0.6)), ((V)(18D)), ((V)(18D)), ((V)(1D)), ((V)(0.5))), ((V)("i"))), "to", ref _mc356[56], ((V)(190D)), Object_assign(NewObj(0).V, BLIE_49, Lit(ref _sh[49], _ln[49], ((V)(105D)), ((V)(25D)), ((V)((-42.5))))), ((V)("o"))), "e", ref _mc356[57], ((V)("emit")), ((V)("dustbath")), Arr(((V)(26D)), ((V)(83D))), ((V)(3D))), "e", ref _mc356[58], ((V)("emit")), ((V)("dustbath")), Arr(((V)(52D)), ((V)(84D))), ((V)(3D))), "e", ref _mc356[59], ((V)("emit")), ((V)("dustbath")), Arr(((V)(74D)), ((V)(83D))), ((V)(2D))), "e", ref _mc356[60], ((V)("emit")), ((V)("dustspray")), Arr(((V)(20D)), ((V)(82D))), ((V)(3D))), "e", ref _mc356[61], ((V)("emit")), ((V)("dustspray")), Arr(((V)(80D)), ((V)(82D))), ((V)(3D))), "to", ref _mc356[62], ((V)(170D)), Lit(ref _sh[48], _ln[48], ((V)(99D)), ((V)(26.5)), ((V)((-43.5)))), ((V)("io")));
}, 1, "", true);
rolls_54 = Fn((V _arrowThis367, int _argc357, V t_363, V n_364, V P_365, V hz_366, V[] _rest358) => {
MC[] _mc382 = _mc;
IC[] _ic371 = _ic;
V s0_368 = default;
V last_369 = default;
V s1_370 = default;
s0_368 = GetC(t_363, "t", ref _ic371[24]);
last_369 = BLIE_49;
{
double i_372 = 0;
i_372 = 0D;
while (true) {
if (!(Lt(((V)(i_372)), n_364))) break;
double g_374 = 0;
double big_375 = 0;
double amp_376 = 0;
V A_377 = default;
V q_378 = default;
V mid_379 = default;
g_374 = Min(1D, ((i_372 + 1D) / 3D), ((ToNum(n_364) - i_372) / 3D));
big_375 = ((((i_372 % 8D) == 5D) || ((i_372 % 8D) == 6D)) ? 1.22 : 1D);
amp_376 = ((g_374 * big_375) * (0.88 + (0.12 * FdLibm.Sin((i_372 * 1.7)))));
A_377 = (((i_372 % 2D) == 0D) ? V.True : V.False);
q_378 = Call(bmix_52, V.Undef, (Truthy(A_377) ? BA_50 : BB_51), ((V)(amp_376)));
mid_379 = NewObj(0).V;
{
foreach (V _k380 in ForInKeys(q_378)) {
V k_381 = default;
k_381 = _k380;
SetK(mid_379, k_381, ((V)((ToNum(Add(GetK(last_369, k_381), GetK(q_378, k_381))) / 2D))));
}
}
Object_assign(mid_379, Lit(ref _sh[52], _ln[52], ((V)((0.1 - (0.09 * g_374)))), Add(GetC(mid_379, "lift", ref _ic371[25]), ((V)((2.2 * g_374)))), ((V)(((Truthy(A_377) ? (-0.38) : 0.38) * g_374))), ((V)(((Truthy(A_377) ? (-3D) : 3D) * g_374))), ((V)((ToNum(GetC(mid_379, "bend", ref _ic371[26])) * 0.4)))), (Truthy(A_377) ? Lit(ref _sh[53], _ln[53], ((V)((1.5 + (3D * g_374)))), ((V)(0D))) : Lit(ref _sh[54], _ln[54], ((V)(0D)), ((V)((1.5 + (3D * g_374)))))));
InvokeC(InvokeC(t_363, "to", ref _mc382[63], ((V)((ToNum(P_365) / 2D))), mid_379, ((V)("i"))), "to", ref _mc382[64], ((V)((ToNum(P_365) / 2D))), q_378, ((V)("o")));
if (Truthy(A_377)) {
InvokeC(InvokeC(InvokeC(t_363, "e", ref _mc382[65], ((V)("emit")), ((V)("dustbath")), Arr(((V)((17D + ((i_372 * 7D) % 9D)))), ((V)(82D))), ((V)(1D))), "e", ref _mc382[66], ((V)("emit")), ((V)("dustspray")), Arr(((V)(82D)), ((V)(81D))), ((V)(2D))), "e", ref _mc382[67], ((V)("emit")), ((V)("dustplume")), (NumTruthy((i_372 % 4D)) ? Arr(((V)(86D)), ((V)(74D))) : Arr(((V)(14D)), ((V)(74D)))), ((V)(1D)));
} else {
InvokeC(InvokeC(t_363, "e", ref _mc382[68], ((V)("emit")), ((V)("dustbath")), Arr(((V)((((i_372 % 4D) == 1D) ? 30D : 70D))), ((V)(87D))), ((V)(1D))), "e", ref _mc382[69], ((V)("emit")), ((V)("dustspray")), Arr(((V)(24D)), ((V)(82D))), ((V)(2D)));
}
last_369 = q_378;
i_372++;
}
}
InvokeC(t_363, "to", ref _mc382[70], ((V)(200D)), Call(bmix_52, V.Undef, BA_50, ((V)(0D))), ((V)("io")));
s1_370 = GetC(t_363, "t", ref _ic371[27]);
Invoke(Invoke(Invoke(InvokeC(InvokeC(InvokeC(t_363, "at", ref _mc382[71], s0_368), "to", ref _mc382[72], ((V)(Min(700D, ((ToNum(s1_370) - ToNum(s0_368)) * 0.4)))), Lit(ref _sh[55], _ln[55], hz_366), ((V)("io"))), "at", ref _mc382[73], s0_368), "em", ((V)((ToNum(s1_370) - ToNum(s0_368)))), ((V)(100D)), ((V)("dustbath")), Arr(((V)(24D)), ((V)(83D))), ((V)(1D))), "em", ((V)((ToNum(s1_370) - ToNum(s0_368)))), ((V)(160D)), ((V)("dustbath")), Arr(((V)(50D)), ((V)(88D))), ((V)(1D))), "em", ((V)((ToNum(s1_370) - ToNum(s0_368)))), ((V)(110D)), ((V)("dustbath")), Arr(((V)(74D)), ((V)(83D))), ((V)(1D)));
InvokeC(InvokeC(t_363, "at", ref _mc382[74], s1_370), "to", ref _mc382[75], ((V)(1100D)), Lit(ref _sh[56], _ln[56], ((V)(0D))), ((V)("io")));
return InvokeC(t_363, "at", ref _mc382[76], s1_370);
return default;
}, 4, "", true);
rollUp_55 = Fn((V _arrowThis390, int _argc383, V t_389, V _a386, V _a387, V _a388, V[] _rest384) => {
MC[] _mc391 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_389, "to", ref _mc391[77], ((V)(230D)), Lit(ref _sh[59], _ln[59], ((V)(46D)), ((V)((-16D))), ((V)(10D)), ((V)((-6D))), ((V)(0.4)), ((V)(0.06)), ((V)(0.4)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.4))), ((V)("i"))), "e", ref _mc391[78], ((V)("emit")), ((V)("dustbath")), Arr(((V)(30D)), ((V)(83D))), ((V)(2D))), "e", ref _mc391[79], ((V)("emit")), ((V)("dustbath")), Arr(((V)(66D)), ((V)(83D))), ((V)(2D))), "to", ref _mc391[80], ((V)(230D)), Lit(ref _sh[58], _ln[58], ((V)((-6D))), ((V)(0D)), ((V)((-1D))), ((V)(0D)), ((V)(0D)), ((V)(0.04)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "to", ref _mc391[81], ((V)(170D)), Lit(ref _sh[57], _ln[57], ((V)(0D)), ((V)((-2.5))), ((V)(0.1))), ((V)("io")));
}, 1, "", true);
rollBath_56 = Fn((V _arrowThis400, int _argc392, V t_398, V n_399, V _a396, V _a397, V[] _rest393) => {
MC[] _mc401 = _mc;
Call(flopIn_53, V.Undef, t_398);
Call(rolls_54, V.Undef, t_398, n_399, ((V)(170D)), ((V)(0.8)));
return Call(rollUp_55, V.Undef, InvokeC(t_398, "wait", ref _mc401[82], ((V)(200D))));
return default;
}, 2, "", true);
dustOff_57 = Fn((V _arrowThis410, int _argc402, V t_408, V d_409, V _a406, V _a407, V[] _rest403) => {
MC[] _mc414 = _mc;
IC[] _ic412 = _ic;
V a_411 = default;
a_411 = GetC(t_408, "t", ref _ic412[28]);
Invoke(InvokeC(InvokeC(InvokeC(t_408, "e", ref _mc414[83], ((V)("emit")), ((V)("dustbath")), ((V)("head")), ((V)(2D))), "e", ref _mc414[84], ((V)("emit")), ((V)("dustbath")), ((V)("sideL")), ((V)(2D))), "e", ref _mc414[85], ((V)("emit")), ((V)("dustbath")), ((V)("sideR")), ((V)(2D))), "em", (d_409 is var _t413 && Truthy(_t413) ? _t413 : ((V)(500D))), ((V)(90D)), ((V)("dustbath")), ((V)("body")), ((V)(1D)));
return InvokeC(t_408, "at", ref _mc414[86], a_411);
return default;
}, 2, "", true);
bathOut_58 = Fn((V _arrowThis422, int _argc415, V t_421, V _a418, V _a419, V _a420, V[] _rest416) => {
MC[] _mc426 = _mc;
IC[] _ic425 = _ic;
V b_423 = default;
V e_424 = default;
b_423 = GetC(t_421, "t", ref _ic425[29]);
Call(jump_23, V.Undef, t_421, Lit(ref _sh[60], _ln[60], ((V)(10D)), ((V)(130D)), ((V)(210D)), ((V)(0.14)), ((V)(40D)), Arr(Arr(((V)("emit")), ((V)("dustbath")), Arr(((V)(34D)), ((V)(84D))), ((V)(2D))), Arr(((V)("emit")), ((V)("dustbath")), Arr(((V)(66D)), ((V)(84D))), ((V)(2D))))));
e_424 = GetC(t_421, "t", ref _ic425[30]);
InvokeC(InvokeC(t_421, "at", ref _mc426[87], Add(b_423, ((V)(230D)))), "to", ref _mc426[88], ((V)(260D)), Lit(ref _sh[61], _ln[61], ((V)(0D))), ((V)("i")));
return InvokeC(t_421, "at", ref _mc426[89], ((V)(Max(ToNum(e_424), ToNum(GetC(t_421, "t", ref _ic425[31]))))));
return default;
}, 1, "", true);
eyeLick_59 = Fn((V _arrowThis435, int _argc427, V t_433, V s_434, V _a431, V _a432, V[] _rest428) => {
MC[] _mc438 = _mc;
IC[] _ic437 = _ic;
V k_436 = default;
k_436 = Call(S_18, V.Undef, s_434);
return InvokeC(InvokeC(InvokeC(t_433, "to", ref _mc438[90], ((V)(120D)), NewObj(6).Put("tongue", ((V)(1D))).Put("open", ((V)(0.3))).Put("pitch", ((V)(0.18))).Put("htilt", ((V)((ToNum(s_434) * 8D)))).Put("hyaw", ((V)((ToNum(s_434) * 0.12)))).PutK(GetC(k_436, "wink", ref _ic437[34]), ((V)(0.8))).V, ((V)("o"))), "to", ref _mc438[91], ((V)(160D)), NewObj(2).Put("tongue", ((V)(0.7))).PutK(GetC(k_436, "wink", ref _ic437[33]), ((V)(1D))).V, ((V)("io"))), "to", ref _mc438[92], ((V)(150D)), NewObj(6).Put("tongue", ((V)(0D))).Put("open", ((V)(0D))).Put("pitch", ((V)(0D))).Put("htilt", ((V)(0D))).Put("hyaw", ((V)(0D))).PutK(GetC(k_436, "wink", ref _ic437[32]), ((V)(0D))).V, ((V)("io")));
return default;
}, 2, "", true);
headShake_60 = Fn((V _arrowThis447, int _argc439, V t_445, V a_446, V _a443, V _a444, V[] _rest440) => {
return Call(shake_25, V.Undef, t_445, Lit(ref _sh[62], _ln[62], ((V)(95D)), Arr(((V)(0.6)), ((V)(1D)), ((V)(0.8)), ((V)(0.5)), ((V)(0.25))), ((V)((0.32 * ToNum((a_446 is var _t448 && Truthy(_t448) ? _t448 : ((V)(1D))))))), ((V)(4D)), ((V)(14D)), ((V)(0.08))));
}, 2, "", true);
CARDS_61 = Lit(ref _sh[72], _ln[72], Lit(ref _sh[63], _ln[63], ((V)(0.95)), ((V)(1.05)), ((V)(1.1)), ((V)(1.4))), Lit(ref _sh[64], _ln[64], ((V)(0.8)), ((V)(1.15)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[65], _ln[65], ((V)(1D)), ((V)(1.2)), ((V)(1D)), ((V)(1.4))), Lit(ref _sh[66], _ln[66], ((V)(0.85)), ((V)(1.3)), ((V)(1.1)), ((V)(1.1)), ((V)(1.2))), Lit(ref _sh[67], _ln[67], ((V)(0.75)), ((V)(0.95)), ((V)(0.85)), ((V)(1.2)), ((V)(1.3))), Lit(ref _sh[68], _ln[68], ((V)(0.95)), ((V)(1.1)), ((V)(1.3)), ((V)(1.6))), Lit(ref _sh[69], _ln[69], ((V)(1.05)), ((V)(1.2)), ((V)(1.15)), ((V)(1.8)), ((V)(0.7))), Lit(ref _sh[70], _ln[70], ((V)(0.8)), ((V)(1.3)), ((V)(1.4)), ((V)(1.4)), ((V)(0.8))), Lit(ref _sh[71], _ln[71], ((V)(1.2)), ((V)(0.8)), ((V)(1.1)), ((V)(1.6)), ((V)(0D))));
MOVES_62 = Lit(ref _sh[362], _ln[362], Lit(ref _sh[105], _ln[105], Arr(Call(Fn((V _arrowThis455, int _argc449, V _a451, V _a452, V _a453, V _a454, V[] _rest450) => {
MC[] _mc457 = _mc;
V t_456 = default;
t_456 = Call(TL_17, V.Undef, Lit(ref _sh[73], _ln[73], ((V)(1D)), ((V)(1D))));
InvokeC(t_456, "to", ref _mc457[93], ((V)(110D)), Lit(ref _sh[74], _ln[74], ((V)((-0.4)))), ((V)("o")));
Call(crest_34, V.Undef, t_456, ((V)((-24D))), ((V)(170D)));
InvokeC(InvokeC(t_456, "to", ref _mc457[94], ((V)(150D)), Lit(ref _sh[76], _ln[76], ((V)(70D)), ((V)(70D)), ((V)(1D)), ((V)((-0.04)))), ((V)("o"))), "to", ref _mc457[95], ((V)(240D)), Lit(ref _sh[75], _ln[75], ((V)(96D)), ((V)(96D)), ((V)(0D)), ((V)(0.02))), ((V)("io")));
Call(bob_33, V.Undef, t_456, ((V)(4D)), ((V)(260D)), ((V)(0.16)));
Call(chirp_36, V.Undef, t_456);
Call(chirp_36, V.Undef, t_456, ((V)(0.7)));
InvokeC(t_456, "to", ref _mc457[96], ((V)(240D)), Lit(ref _sh[77], _ln[77], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(crest_34, V.Undef, t_456, ((V)(0D)), ((V)(280D)), ((V)("io")));
return Call(loopN_31, V.Undef, InvokeC(t_456, "rest", ref _mc457[97], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Her crest shoots up, she opens her wings in a heart shape, bobs her head and whistles."))), Arr(Call(Fn((V _arrowThis464, int _argc458, V _a460, V _a461, V _a462, V _a463, V[] _rest459) => {
MC[] _mc466 = _mc;
V t_465 = default;
t_465 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_465, "wait", ref _mc466[98], ((V)(120D))), "to", ref _mc466[99], ((V)(60D)), Lit(ref _sh[80], _ln[80], ((V)(1D)), ((V)((-32D))), ((V)((-32D))), ((V)((-0.07))), ((V)(1.5)), ((V)(45D)), ((V)(45D))), ((V)("o"))), "to", ref _mc466[100], ((V)(170D)), Lit(ref _sh[79], _ln[79], ((V)(0D)), ((V)(0.08)), ((V)(10D)), ((V)(10D))), ((V)("i"))), "to", ref _mc466[101], ((V)(150D)), Lit(ref _sh[78], _ln[78], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc466[102], ((V)("emit")), ((V)("featherY")), ((V)("body")), ((V)(2D)));
InvokeC(t_465, "wait", ref _mc466[103], ((V)(280D)));
Call(look_24, V.Undef, t_465, ((V)(0D)), ((V)((-0.55))), Lit(ref _sh[81], _ln[81], ((V)(0.7)), ((V)(140D)), ((V)(170D))));
InvokeC(t_465, "wait", ref _mc466[104], ((V)(120D)));
Call(look_24, V.Undef, t_465, ((V)((-0.55))), ((V)(0.55)), Lit(ref _sh[82], _ln[82], ((V)(0.7)), ((V)(140D)), ((V)(170D))));
InvokeC(t_465, "wait", ref _mc466[105], ((V)(120D)));
Call(look_24, V.Undef, t_465, ((V)(0.55)), ((V)(0D)), Lit(ref _sh[83], _ln[83], ((V)(0.7))));
InvokeC(t_465, "to", ref _mc466[106], ((V)(500D)), Lit(ref _sh[84], _ln[84], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(chirp_36, V.Undef, t_465, ((V)(0.6)));
return InvokeC(InvokeC(t_465, "rest", ref _mc466[107], ((V)(400D))), "done", ref _mc466[108]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Her crest flies straight up, eyes pop and her wings flick out, a few feathers drift down, she looks around, and the crest slowly lowers."))), Arr(Call(Fn((V _arrowThis473, int _argc467, V _a469, V _a470, V _a471, V _a472, V[] _rest468) => {
MC[] _mc475 = _mc;
V t_474 = default;
t_474 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(t_474, "to", ref _mc475[109], ((V)(130D)), Lit(ref _sh[86], _ln[86], ((V)((-0.04))), ((V)((-10D))), ((V)((-10D)))), ((V)("o"))), "to", ref _mc475[110], ((V)(320D)), Lit(ref _sh[85], _ln[85], ((V)(0.3)), ((V)(26D)), ((V)(26D)), ((V)(0.8)), ((V)(0.6)), ((V)(22D)), ((V)(22D))), ((V)("io"))), "wait", ref _mc475[111], ((V)(320D)));
InvokeC(InvokeC(InvokeC(t_474, "to", ref _mc475[112], ((V)(110D)), Lit(ref _sh[88], _ln[88], ((V)((-0.16))), ((V)((-32D))), ((V)((-32D))), ((V)(0D)), ((V)(0D)), ((V)(0.6)), ((V)(3D)), ((V)(90D)), ((V)(90D))), ((V)("o"))), "e", ref _mc475[113], ((V)("emit")), ((V)("featherY")), ((V)("body")), ((V)(3D))), "to", ref _mc475[114], ((V)(200D)), Lit(ref _sh[87], _ln[87], ((V)(0.06)), ((V)(0D)), ((V)(8D)), ((V)(8D)), ((V)(20D)), ((V)(20D))), ((V)("i")));
Call(jelly_28, V.Undef, t_474, ((V)(0.06)), ((V)(2D)), ((V)(260D)));
InvokeC(t_474, "to", ref _mc475[115], ((V)(260D)), Lit(ref _sh[89], _ln[89], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_31, V.Undef, t_474);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed, she puffs into a fluffy ball with her crest flat; let go and she pops up with her crest springing tall."))), Arr(Call(Fn((V _arrowThis482, int _argc476, V _a478, V _a479, V _a480, V _a481, V[] _rest477) => {
MC[] _mc484 = _mc;
V t_483 = default;
t_483 = Call(TL_17, V.Undef);
InvokeC(InvokeC(t_483, "to", ref _mc484[116], ((V)(180D)), Lit(ref _sh[91], _ln[91], ((V)((-0.8))), ((V)(0.5))), ((V)("o"))), "to", ref _mc484[117], ((V)(380D)), Lit(ref _sh[90], _ln[90], ((V)((-0.55))), ((V)((-0.25))), ((V)((-10D))), ((V)(32D)), ((V)((-0.12)))), ((V)("io")));
{
double i_485 = 0;
i_485 = 0D;
while (true) {
if (!((i_485 < 3D))) break;
InvokeC(InvokeC(t_483, "to", ref _mc484[118], ((V)(120D)), Lit(ref _sh[93], _ln[93], ((V)((-0.32))), ((V)(0.25)), ((V)(0.6))), ((V)("o"))), "to", ref _mc484[119], ((V)(170D)), Lit(ref _sh[92], _ln[92], ((V)((-0.22))), ((V)(0D)), ((V)(1D)), ((V)(((-0.55) + (NumTruthy((i_485 % 2D)) ? 0.05 : (-0.05)))))), ((V)("io")));
i_485++;
}
}
InvokeC(t_483, "to", ref _mc484[120], ((V)(360D)), Lit(ref _sh[94], _ln[94], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(t_483, "to", ref _mc484[121], ((V)(220D)), Lit(ref _sh[95], _ln[95], ((V)(0.12)), ((V)(18D)), ((V)(18D)), ((V)(0.6))), ((V)("io")));
Call(shake_25, V.Undef, t_483, Lit(ref _sh[96], _ln[96], ((V)(80D)), Arr(((V)(0.6)), ((V)(1D)), ((V)(0.8)), ((V)(0.5)), ((V)(0.25))), ((V)(0.3)), ((V)(4D)), ((V)((-14D))), ((V)(0.1)), ((V)(0.6))));
InvokeC(t_483, "e", ref _mc484[122], ((V)("emit")), ((V)("featherY")), ((V)("body")), ((V)(2D)));
InvokeC(t_483, "to", ref _mc484[123], ((V)(260D)), Lit(ref _sh[97], _ln[97], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(chirp_36, V.Undef, t_483, ((V)(0.6)));
return InvokeC(InvokeC(InvokeC(t_483, "wait", ref _mc484[124], ((V)(200D))), "rest", ref _mc484[125], ((V)(400D))), "done", ref _mc484[126]);
return default;
}, 0, "", true), V.Undef), ((V)("Preening")), ((V)("Lifts a wing and nibbles along her feathers, then fluffs right up and shakes every feather back into place, a little whistle."))), Lit(ref _sh[98], _ln[98], ((V)(0.12)), ((V)(24D)), ((V)(24D)), ((V)(0.6))), Lit(ref _sh[100], _ln[100], ((V)(1000D)), Lit(ref _sh[99], _ln[99], Arr(Arr(((V)(0D)), ((V)(24D))), Arr(((V)(120D)), ((V)((-32D))), ((V)("o"))), Arr(((V)(420D)), ((V)(6D)), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(24D))), Arr(((V)(120D)), ((V)((-32D))), ((V)("o"))), Arr(((V)(420D)), ((V)(6D)), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.12))), Arr(((V)(100D)), ((V)((-0.14))), ((V)("o"))), Arr(((V)(260D)), ((V)(0.06)), ((V)("io"))), Arr(((V)(420D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(100D)), ((V)(0D)), ((V)("o")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(140D)), ((V)(70D)), ((V)("o"))), Arr(((V)(520D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(140D)), ((V)(70D)), ((V)("o"))), Arr(((V)(520D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("featherY")), ((V)("body")), ((V)(2D))))), Call(Fn((V _arrowThis493, int _argc487, V _a489, V _a490, V _a491, V _a492, V[] _rest488) => {
MC[] _mc495 = _mc;
V t_494 = default;
t_494 = Call(TL_17, V.Undef);
Call(look_24, V.Undef, t_494, ((V)(0D)), ((V)((-0.6))), Lit(ref _sh[101], _ln[101], ((V)(0.8))));
InvokeC(t_494, "wait", ref _mc495[127], ((V)(600D)));
Call(look_24, V.Undef, t_494, ((V)((-0.6))), ((V)(0.6)), Lit(ref _sh[102], _ln[102], ((V)(0.8))));
Call(crest_34, V.Undef, t_494, ((V)((-12D))), ((V)(160D)));
InvokeC(t_494, "wait", ref _mc495[128], ((V)(500D)));
Call(crest_34, V.Undef, t_494, ((V)(0D)), ((V)(300D)), ((V)("io")));
Call(look_24, V.Undef, t_494, ((V)(0.6)), ((V)(0D)), Lit(ref _sh[103], _ln[103], ((V)(0.8))));
return InvokeC(InvokeC(t_494, "rest", ref _mc495[129], ((V)(300D))), "done", ref _mc495[130], Lit(ref _sh[104], _ln[104], ((V)(0.4)), ((V)(0D))));
return default;
}, 0, "", true), V.Undef)), Lit(ref _sh[140], _ln[140], Arr(Call(Fn((V _arrowThis502, int _argc496, V _a498, V _a499, V _a500, V _a501, V[] _rest497) => {
MC[] _mc504 = _mc;
V t_503 = default;
t_503 = Call(TL_17, V.Undef, Lit(ref _sh[106], _ln[106], ((V)(1D)), ((V)(1D))));
Invoke(InvokeC(t_503, "e", ref _mc504[131], ((V)("emit")), ((V)("note")), ((V)("head"))), "osc", ((V)(900D)), ((V)(6D)), Lit(ref _sh[107], _ln[107], ((V)(0.45)), ((V)(0.6)), ((V)(0.06))), Lit(ref _sh[108], _ln[108], ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("o")));
Call(jump_23, V.Undef, t_503, Lit(ref _sh[111], _ln[111], ((V)(6D)), ((V)(110D)), ((V)(160D)), ((V)(0.12)), ((V)(70D)), ((V)(2.5)), Lit(ref _sh[109], _ln[109], ((V)(4D))), Lit(ref _sh[110], _ln[110], ((V)(0D)))));
Call(jump_23, V.Undef, t_503, Lit(ref _sh[114], _ln[114], ((V)(6D)), ((V)(110D)), ((V)(160D)), ((V)(0.12)), ((V)(70D)), ((V)((-2.5))), Lit(ref _sh[112], _ln[112], ((V)((-4D)))), Lit(ref _sh[113], _ln[113], ((V)(0D)))));
Call(jump_23, V.Undef, t_503, Lit(ref _sh[115], _ln[115], ((V)(4D)), ((V)(100D)), ((V)(140D)), ((V)(0.1)), ((V)(50D)), ((V)(0D))));
Call(bob_33, V.Undef, t_503, ((V)(3D)), ((V)(200D)), ((V)(0.18)));
return Call(loopN_31, V.Undef, InvokeC(t_503, "rest", ref _mc504[132], ((V)(250D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Chatters away, hops right, left and home again, then bobs his head."))), Arr(Call(Fn((V _arrowThis511, int _argc505, V _a507, V _a508, V _a509, V _a510, V[] _rest506) => {
MC[] _mc513 = _mc;
V t_512 = default;
t_512 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_512, "wait", ref _mc513[133], ((V)(100D))), "to", ref _mc513[134], ((V)(60D)), Lit(ref _sh[117], _ln[117], ((V)(1D)), ((V)(0.1)), ((V)(1D))), ((V)("o"))), "to", ref _mc513[135], ((V)(120D)), Lit(ref _sh[116], _ln[116], ((V)(0D)), ((V)(0.08))), ((V)("i"))), "e", ref _mc513[136], ((V)("emit")), ((V)("featherG")), ((V)("body")), ((V)(1D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_512, "wait", ref _mc513[137], ((V)(350D))), "to", ref _mc513[138], ((V)(70D)), Lit(ref _sh[121], _ln[121], ((V)((-0.42))), ((V)((-0.9)))), ((V)("o"))), "wait", ref _mc513[139], ((V)(180D))), "to", ref _mc513[140], ((V)(70D)), Lit(ref _sh[120], _ln[120], ((V)(0.42)), ((V)(0.9))), ((V)("o"))), "wait", ref _mc513[141], ((V)(180D))), "to", ref _mc513[142], ((V)(70D)), Lit(ref _sh[119], _ln[119], ((V)((-0.2))), ((V)((-0.4)))), ((V)("o"))), "wait", ref _mc513[143], ((V)(140D))), "to", ref _mc513[144], ((V)(90D)), Lit(ref _sh[118], _ln[118], ((V)(0D)), ((V)(0D))), ((V)("o")));
InvokeC(t_512, "to", ref _mc513[145], ((V)(240D)), Lit(ref _sh[122], _ln[122], ((V)(0D)), ((V)(0.2))), ((V)("io")));
Call(chirp_36, V.Undef, t_512, ((V)(0.8)));
Call(chirp_36, V.Undef, t_512, ((V)(0.6)));
return InvokeC(InvokeC(t_512, "rest", ref _mc513[146], ((V)(400D))), "done", ref _mc513[147]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Puffs up with his eyes popping, freezes, snaps his head left, right, left the way birds do, then two little chirps."))), Arr(Call(Fn((V _arrowThis520, int _argc514, V _a516, V _a517, V _a518, V _a519, V[] _rest515) => {
MC[] _mc522 = _mc;
V t_521 = default;
t_521 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_521, "to", ref _mc522[148], ((V)(120D)), Lit(ref _sh[125], _ln[125], ((V)((-0.04)))), ((V)("o"))), "to", ref _mc522[149], ((V)(300D)), Lit(ref _sh[124], _ln[124], ((V)(0.32)), ((V)(0.7)), ((V)(0.5)), ((V)(20D)), ((V)(20D))), ((V)("io"))), "wait", ref _mc522[150], ((V)(300D))), "to", ref _mc522[151], ((V)(80D)), Lit(ref _sh[123], _ln[123], ((V)(0D)), ((V)(0D)), ((V)(0.5)), ((V)(0D)), ((V)(0D))), ((V)("o")));
Call(flutter_42, V.Undef, t_521, ((V)(9D)), ((V)(520D)), ((V)(4D)));
InvokeC(InvokeC(t_521, "e", ref _mc522[152], ((V)("emit")), ((V)("featherG")), ((V)("body")), ((V)(2D))), "to", ref _mc522[153], ((V)(160D)), Lit(ref _sh[126], _ln[126], ((V)(0D))), ((V)("io")));
Call(chirp_36, V.Undef, t_521);
return Call(loopN_31, V.Undef, t_521);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed, he puffs into a round ball; let go and he flutters up and chirps."))), Arr(Call(Fn((V _arrowThis529, int _argc523, V _a525, V _a526, V _a527, V _a528, V[] _rest524) => {
MC[] _mc531 = _mc;
V t_530 = default;
t_530 = Call(TL_17, V.Undef);
Call(look_24, V.Undef, t_530, ((V)(0D)), ((V)(0.55)), Lit(ref _sh[127], _ln[127], ((V)(0.8)), ((V)(140D)), ((V)(170D))));
Invoke(InvokeC(t_530, "e", ref _mc531[154], ((V)("emit")), ((V)("note")), ((V)("head"))), "osc", ((V)(1100D)), ((V)(8D)), Lit(ref _sh[128], _ln[128], ((V)(0.4)), ((V)(0.6)), ((V)(0.05))), Lit(ref _sh[129], _ln[129], ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("o")));
Call(bob_33, V.Undef, t_530, ((V)(3D)), ((V)(220D)), ((V)(0.18)));
InvokeC(InvokeC(InvokeC(t_530, "to", ref _mc531[155], ((V)(160D)), Lit(ref _sh[131], _ln[131], ((V)((-0.12))), ((V)(0.66)), ((V)(0.5)), ((V)(0.15))), ((V)("o"))), "e", ref _mc531[156], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "to", ref _mc531[157], ((V)(220D)), Lit(ref _sh[130], _ln[130], ((V)(0D)), ((V)(0.55)), ((V)(1D)), ((V)(0D))), ((V)("io")));
Call(look_24, V.Undef, t_530, ((V)(0.55)), ((V)(0D)), Lit(ref _sh[132], _ln[132], ((V)(0.8))));
return InvokeC(InvokeC(t_530, "rest", ref _mc531[158], ((V)(400D))), "done", ref _mc531[159]);
return default;
}, 0, "", true), V.Undef), ((V)("Mirror chat")), ((V)("Turns to the bird in his mirror, chatters at it, bobs his head and gives it a little kiss."))), Lit(ref _sh[133], _ln[133], ((V)(0.14)), ((V)(0.6))), Lit(ref _sh[135], _ln[135], ((V)(900D)), Lit(ref _sh[134], _ln[134], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(8D)), ((V)("o"))), Arr(((V)(520D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.14))), Arr(((V)(80D)), ((V)((-0.12))), ((V)("o"))), Arr(((V)(500D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(600D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(760D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(80D)), ((V)(0D)), ((V)("o")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(80D)), ((V)(110D)), ((V)("o"))), Arr(((V)(180D)), ((V)(40D)), ((V)("io"))), Arr(((V)(280D)), ((V)(110D)), ((V)("o"))), Arr(((V)(380D)), ((V)(40D)), ((V)("io"))), Arr(((V)(480D)), ((V)(100D)), ((V)("o"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(80D)), ((V)(110D)), ((V)("o"))), Arr(((V)(180D)), ((V)(40D)), ((V)("io"))), Arr(((V)(280D)), ((V)(110D)), ((V)("o"))), Arr(((V)(380D)), ((V)(40D)), ((V)("io"))), Arr(((V)(480D)), ((V)(100D)), ((V)("o"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("featherG")), ((V)("body")), ((V)(2D))))), Call(Fn((V _arrowThis538, int _argc532, V _a534, V _a535, V _a536, V _a537, V[] _rest533) => {
MC[] _mc540 = _mc;
V t_539 = default;
t_539 = Call(TL_17, V.Undef);
Call(look_24, V.Undef, t_539, ((V)(0D)), ((V)((-0.6))), Lit(ref _sh[136], _ln[136], ((V)(0.8)), ((V)(130D)), ((V)(160D))));
InvokeC(t_539, "wait", ref _mc540[160], ((V)(450D)));
Call(look_24, V.Undef, t_539, ((V)((-0.6))), ((V)(0.6)), Lit(ref _sh[137], _ln[137], ((V)(0.8)), ((V)(130D)), ((V)(160D))));
InvokeC(t_539, "wait", ref _mc540[161], ((V)(450D)));
Call(look_24, V.Undef, t_539, ((V)(0.6)), ((V)(0D)), Lit(ref _sh[138], _ln[138], ((V)(0.8)), ((V)(130D)), ((V)(160D))));
return InvokeC(InvokeC(t_539, "rest", ref _mc540[162], ((V)(300D))), "done", ref _mc540[163], Lit(ref _sh[139], _ln[139], ((V)(0.4)), ((V)(0D))));
return default;
}, 0, "", true), V.Undef)), Lit(ref _sh[165], _ln[165], Arr(Call(Fn((V _arrowThis547, int _argc541, V _a543, V _a544, V _a545, V _a546, V[] _rest542) => {
MC[] _mc549 = _mc;
V t_548 = default;
t_548 = Call(TL_17, V.Undef, Lit(ref _sh[141], _ln[141], ((V)(1D)), ((V)(1D))));
Call(twitch_41, V.Undef, t_548, ((V)(3D)));
Call(binky_45, V.Undef, t_548, ((V)(1D)), ((V)(12D)));
Call(binky_45, V.Undef, t_548, ((V)((-1D))), ((V)(13D)));
InvokeC(t_548, "wait", ref _mc549[164], ((V)(120D)));
Call(twitch_41, V.Undef, t_548, ((V)(2D)));
return Call(loopN_31, V.Undef, InvokeC(t_548, "rest", ref _mc549[165], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Nose twitching, she does two binkies - leaping up with a twist and a kick, her long ears flying out."))), Arr(Call(Fn((V _arrowThis556, int _argc550, V _a552, V _a553, V _a554, V _a555, V[] _rest551) => {
MC[] _mc558 = _mc;
V t_557 = default;
t_557 = Call(TL_17, V.Undef);
InvokeC(InvokeC(t_557, "wait", ref _mc558[166], ((V)(120D))), "to", ref _mc558[167], ((V)(70D)), Lit(ref _sh[142], _ln[142], ((V)(1D)), ((V)(0.05))), ((V)("o")));
Call(thump_46, V.Undef, t_557, ((V)(1D)));
InvokeC(t_557, "wait", ref _mc558[168], ((V)(200D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_557, "to", ref _mc558[169], ((V)(200D)), Lit(ref _sh[145], _ln[145], ((V)((-7D))), ((V)((-7D)))), ((V)("o"))), "wait", ref _mc558[170], ((V)(300D))), "to", ref _mc558[171], ((V)(90D)), Lit(ref _sh[144], _ln[144], ((V)((-0.8)))), ((V)("o"))), "wait", ref _mc558[172], ((V)(280D))), "to", ref _mc558[173], ((V)(90D)), Lit(ref _sh[143], _ln[143], ((V)(0.8))), ((V)("o"))), "wait", ref _mc558[174], ((V)(280D)));
Call(twitch_41, V.Undef, t_557, ((V)(4D)));
InvokeC(t_557, "to", ref _mc558[175], ((V)(300D)), Lit(ref _sh[146], _ln[146], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_557, "rest", ref _mc558[176], ((V)(400D))), "done", ref _mc558[177]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Eyes pop and she thumps a back foot, freezes with her ears pricked straight up while her eyes dart around, then her nose starts twitching again."))), Arr(Call(Fn((V _arrowThis565, int _argc559, V _a561, V _a562, V _a563, V _a564, V[] _rest560) => {
MC[] _mc567 = _mc;
V t_566 = default;
t_566 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(t_566, "to", ref _mc567[178], ((V)(120D)), Lit(ref _sh[148], _ln[148], ((V)((-0.04)))), ((V)("o"))), "to", ref _mc567[179], ((V)(320D)), Lit(ref _sh[147], _ln[147], ((V)(0.3)), ((V)((-10D))), ((V)((-10D))), ((V)(0.8)), ((V)(0.6)), ((V)((-0.08)))), ((V)("io"))), "wait", ref _mc567[180], ((V)(320D)));
InvokeC(t_566, "to", ref _mc567[181], ((V)(60D)), Lit(ref _sh[149], _ln[149], ((V)(0D)), ((V)(0D))), ((V)("o")));
Call(binky_45, V.Undef, t_566, ((V)(1D)), ((V)(14D)));
InvokeC(t_566, "to", ref _mc567[182], ((V)(200D)), Lit(ref _sh[150], _ln[150], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_31, V.Undef, t_566);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed into a bunny loaf; let go and she binkies straight up."))), Arr(Call(Fn((V _arrowThis574, int _argc568, V _a570, V _a571, V _a572, V _a573, V[] _rest569) => {
MC[] _mc576 = _mc;
V t_575 = default;
t_575 = Call(TL_17, V.Undef);
InvokeC(t_575, "to", ref _mc576[183], ((V)(300D)), Call(o_21, V.Undef, Call(both_20, V.Undef, ((V)(4D)), ((V)((-16D)))), Lit(ref _sh[151], _ln[151], ((V)(30D)), ((V)(30D)), ((V)((-0.08))), ((V)(0.8)))), ((V)("io")));
{
double i_577 = 0;
i_577 = 0D;
while (true) {
if (!((i_577 < 3D))) break;
InvokeC(InvokeC(t_575, "to", ref _mc576[184], ((V)(220D)), Call(o_21, V.Undef, Call(both_20, V.Undef, ((V)(5D)), ((V)((-22D)))), Lit(ref _sh[153], _ln[153], ((V)((-0.12))))), ((V)("io"))), "to", ref _mc576[185], ((V)(200D)), Call(o_21, V.Undef, Call(both_20, V.Undef, ((V)(4D)), ((V)((-13D)))), Lit(ref _sh[152], _ln[152], ((V)((-0.06))))), ((V)("io")));
i_577++;
}
}
InvokeC(t_575, "to", ref _mc576[186], ((V)(320D)), Call(o_21, V.Undef, Call(hand_19, V.Undef, ((V)((-1D))), ((V)((-4D))), ((V)((-24D)))), Lit(ref _sh[154], _ln[154], ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-12D))), ((V)((-16D))), ((V)(0.5)))), ((V)("io")));
Invoke(t_575, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[155], _ln[155], ((V)(0.8)), ((V)(0.2)), ((V)((-20D)))), Lit(ref _sh[156], _ln[156], ((V)(0.1)), ((V)(0D)), ((V)((-24D)))), ((V)("io")));
InvokeC(t_575, "to", ref _mc576[187], ((V)(300D)), Call(o_21, V.Undef, NOHANDS_22, Lit(ref _sh[157], _ln[157], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
Call(headShake_60, V.Undef, t_575, ((V)(0.7)));
Call(twitch_41, V.Undef, t_575, ((V)(3D)));
return InvokeC(InvokeC(InvokeC(t_575, "wait", ref _mc576[188], ((V)(200D))), "rest", ref _mc576[189], ((V)(400D))), "done", ref _mc576[190]);
return default;
}, 0, "", true), V.Undef), ((V)("Face wash")), ((V)("Washes her face with both paws, tips her head and pulls a long ear down to lick it clean, a quick head shake, nose twitch."))), Lit(ref _sh[158], _ln[158], ((V)(0.14)), ((V)((-8D))), ((V)((-8D))), ((V)(0.6))), Lit(ref _sh[160], _ln[160], ((V)(1100D)), Lit(ref _sh[159], _ln[159], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(12D)), ((V)("o"))), Arr(((V)(520D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0.14))), Arr(((V)(60D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(260D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(460D)), ((V)((-0.08))), ((V)("i"))), Arr(((V)(540D)), ((V)(0.16)), ((V)("o"))), Arr(((V)(700D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(840D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)((-8D)))), Arr(((V)(200D)), ((V)(28D)), ((V)("o"))), Arr(((V)(520D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)((-8D)))), Arr(((V)(200D)), ((V)(28D)), ((V)("o"))), Arr(((V)(520D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(8D)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(60D)), ((V)(0D)), ((V)("o")))))), Call(Fn((V _arrowThis585, int _argc579, V _a581, V _a582, V _a583, V _a584, V[] _rest580) => {
MC[] _mc587 = _mc;
V t_586 = default;
t_586 = Call(TL_17, V.Undef);
Call(look_24, V.Undef, t_586, ((V)(0D)), ((V)((-0.6))), Lit(ref _sh[161], _ln[161], ((V)(0.8))));
Call(twitch_41, V.Undef, t_586, ((V)(2D)));
InvokeC(t_586, "wait", ref _mc587[191], ((V)(500D)));
Call(look_24, V.Undef, t_586, ((V)((-0.6))), ((V)(0.6)), Lit(ref _sh[162], _ln[162], ((V)(0.8))));
Call(twitch_41, V.Undef, t_586, ((V)(2D)));
InvokeC(t_586, "wait", ref _mc587[192], ((V)(500D)));
Call(look_24, V.Undef, t_586, ((V)(0.6)), ((V)(0D)), Lit(ref _sh[163], _ln[163], ((V)(0.8))));
return InvokeC(InvokeC(t_586, "rest", ref _mc587[193], ((V)(300D))), "done", ref _mc587[194], Lit(ref _sh[164], _ln[164], ((V)(0.4)), ((V)(0D))));
return default;
}, 0, "", true), V.Undef)), Lit(ref _sh[194], _ln[194], Arr(Call(Fn((V _arrowThis594, int _argc588, V _a590, V _a591, V _a592, V _a593, V[] _rest589) => {
MC[] _mc596 = _mc;
V t_595 = default;
t_595 = Call(TL_17, V.Undef, Lit(ref _sh[166], _ln[166], ((V)(1D)), ((V)(1D))));
Call(popcorn_29, V.Undef, t_595, ((V)(13D)), ((V)(1D)), ((V)(520D)));
InvokeC(t_595, "wait", ref _mc596[195], ((V)(150D)));
Call(popcorn_29, V.Undef, t_595, ((V)(15D)), ((V)((-1D))), ((V)(540D)));
InvokeC(t_595, "e", ref _mc596[196], ((V)("emit")), ((V)("poof")), ((V)("body")), ((V)(2D)));
InvokeC(Invoke(t_595, "osc", ((V)(800D)), ((V)(4D)), Lit(ref _sh[168], _ln[168], ((V)(24D))), Lit(ref _sh[169], _ln[169], ((V)((-24D)))), ((V)("io"))), "to", ref _mc596[197], ((V)(150D)), Lit(ref _sh[167], _ln[167], ((V)(0D))), ((V)("io")));
return Call(loopN_31, V.Undef, InvokeC(t_595, "rest", ref _mc596[198], ((V)(300D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Popcorns twice - springing straight up with a twist in the air - and swishes her bushy tail."))), Arr(Call(Fn((V _arrowThis603, int _argc597, V _a599, V _a600, V _a601, V _a602, V[] _rest598) => {
MC[] _mc605 = _mc;
V t_604 = default;
t_604 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(t_604, "wait", ref _mc605[199], ((V)(120D))), "to", ref _mc605[200], ((V)(60D)), Lit(ref _sh[170], _ln[170], ((V)(1D)), ((V)((-12D))), ((V)((-12D))), ((V)(0.06))), ((V)("o"))), "wait", ref _mc605[201], ((V)(450D)));
Call(jump_23, V.Undef, t_604, Lit(ref _sh[171], _ln[171], ((V)(7D)), ((V)(60D)), ((V)(180D)), ((V)(0.1)), ((V)(30D)), ((V)((-3D)))));
InvokeC(t_604, "e", ref _mc605[202], ((V)("emit")), ((V)("poof")), ((V)("body")), ((V)(2D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_604, "to", ref _mc605[203], ((V)(90D)), Lit(ref _sh[173], _ln[173], ((V)((-0.8)))), ((V)("o"))), "wait", ref _mc605[204], ((V)(250D))), "to", ref _mc605[205], ((V)(90D)), Lit(ref _sh[172], _ln[172], ((V)(0.8))), ((V)("o"))), "wait", ref _mc605[206], ((V)(250D)));
Call(stepTo_43, V.Undef, t_604, Arr(((V)((-1.5))), ((V)(0D))), ((V)(220D)), ((V)(2D)));
InvokeC(t_604, "to", ref _mc605[207], ((V)(300D)), Lit(ref _sh[174], _ln[174], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_604, "rest", ref _mc605[208], ((V)(400D))), "done", ref _mc605[209]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Freezes with her big ears forward, hops back, eyes darting, then steps back to her spot."))), Arr(Call(Fn((V _arrowThis612, int _argc606, V _a608, V _a609, V _a610, V _a611, V[] _rest607) => {
MC[] _mc614 = _mc;
V t_613 = default;
t_613 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_613, "to", ref _mc614[210], ((V)(120D)), Lit(ref _sh[177], _ln[177], ((V)((-0.04)))), ((V)("o"))), "to", ref _mc614[211], ((V)(320D)), Lit(ref _sh[176], _ln[176], ((V)(0.34)), ((V)(0.9)), ((V)(0.8)), ((V)(10D)), ((V)(10D))), ((V)("io"))), "wait", ref _mc614[212], ((V)(320D))), "to", ref _mc614[213], ((V)(60D)), Lit(ref _sh[175], _ln[175], ((V)(0D)), ((V)(0D))), ((V)("o")));
Call(popcorn_29, V.Undef, t_613, ((V)(16D)), ((V)(1D)), ((V)(560D)));
InvokeC(InvokeC(t_613, "e", ref _mc614[214], ((V)("emit")), ((V)("poof")), ((V)("body")), ((V)(3D))), "to", ref _mc614[215], ((V)(260D)), Lit(ref _sh[178], _ln[178], ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_31, V.Undef, t_613);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squashed into a soft fluffball; let go and she popcorns up in a puff of dust."))), Arr(Call(Fn((V _arrowThis621, int _argc615, V _a617, V _a618, V _a619, V _a620, V[] _rest616) => {
MC[] _mc623 = _mc;
V t_622 = default;
t_622 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(t_622, "to", ref _mc623[216], ((V)(160D)), Lit(ref _sh[180], _ln[180], ((V)(0.8)), ((V)((-0.15)))), ((V)("o"))), "wait", ref _mc623[217], ((V)(150D))), "to", ref _mc623[218], ((V)(200D)), Lit(ref _sh[179], _ln[179], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(bathIn_48, V.Undef, t_622);
InvokeC(Invoke(t_622, "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[182], _ln[182], ((V)(0.7)), ((V)((-0.12)))), Lit(ref _sh[183], _ln[183], ((V)(1D)), ((V)((-0.05)))), ((V)("o"))), "to", ref _mc623[219], ((V)(150D)), Lit(ref _sh[181], _ln[181], ((V)(0D))), ((V)("io")));
Call(rollBath_56, V.Undef, t_622, ((V)(12D)));
InvokeC(t_622, "wait", ref _mc623[220], ((V)(120D)));
Call(bathOut_58, V.Undef, t_622);
InvokeC(t_622, "to", ref _mc623[221], ((V)(160D)), Lit(ref _sh[184], _ln[184], ((V)(0D)), ((V)(0.6))), ((V)("io")));
Call(dustOff_57, V.Undef, t_622, ((V)(520D)));
Call(shake_25, V.Undef, t_622, Lit(ref _sh[185], _ln[185], ((V)(85D)), Arr(((V)(0.6)), ((V)(1D)), ((V)(0.85)), ((V)(0.5)), ((V)(0.25))), ((V)(0.3)), ((V)(5D)), ((V)(12D)), ((V)(0.1)), ((V)(0.8)), ((V)(30D))));
InvokeC(InvokeC(InvokeC(t_622, "e", ref _mc623[222], ((V)("emit")), ((V)("poof")), ((V)("head")), ((V)(2D))), "e", ref _mc623[223], ((V)("emit")), ((V)("poof")), ((V)("sideL")), ((V)(1D))), "e", ref _mc623[224], ((V)("emit")), ((V)("poof")), ((V)("sideR")), ((V)(1D)));
return InvokeC(InvokeC(InvokeC(t_622, "wait", ref _mc623[225], ((V)(200D))), "rest", ref _mc623[226], ((V)(400D))), "done", ref _mc623[227], Lit(ref _sh[186], _ln[186], ((V)(0.3)), ((V)(0.45))));
return default;
}, 0, "", true), V.Undef), ((V)("Dust bath")), ((V)("Her big dust-bath tub pops in under her: she hops in, sniffs the dust, flops right over onto her side and rolls onto her back and over, feet in the air, dust flying; then she rolls back up, hops out - the tub pops away - and shakes the dust off."))), Lit(ref _sh[187], _ln[187], ((V)(0.16)), ((V)(0.7)), ((V)(0.6))), Lit(ref _sh[189], _ln[189], ((V)(1000D)), Lit(ref _sh[188], _ln[188], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(15D)), ((V)("o"))), Arr(((V)(520D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(520D)), ((V)(180D)), ((V)("io"))), Arr(((V)(521D)), ((V)((-180D))), ((V)("l"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.16))), Arr(((V)(60D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(260D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(460D)), ((V)((-0.08))), ((V)("i"))), Arr(((V)(540D)), ((V)(0.18)), ((V)("o"))), Arr(((V)(700D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(840D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.7))), Arr(((V)(60D)), ((V)(0D)), ((V)("o")))), Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(60D)), ((V)(1D)), ((V)("o"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))))), Arr(Arr(((V)("poof")), ((V)("body")), ((V)(3D))))), Call(Fn((V _arrowThis630, int _argc624, V _a626, V _a627, V _a628, V _a629, V[] _rest625) => {
MC[] _mc632 = _mc;
V t_631 = default;
t_631 = Call(TL_17, V.Undef);
Call(look_24, V.Undef, t_631, ((V)(0D)), ((V)((-0.6))), Lit(ref _sh[190], _ln[190], ((V)(0.8))));
InvokeC(t_631, "wait", ref _mc632[228], ((V)(500D)));
Call(look_24, V.Undef, t_631, ((V)((-0.6))), ((V)(0.6)), Lit(ref _sh[191], _ln[191], ((V)(0.8))));
InvokeC(t_631, "wait", ref _mc632[229], ((V)(500D)));
Call(look_24, V.Undef, t_631, ((V)(0.6)), ((V)(0D)), Lit(ref _sh[192], _ln[192], ((V)(0.8))));
return InvokeC(InvokeC(t_631, "rest", ref _mc632[230], ((V)(300D))), "done", ref _mc632[231], Lit(ref _sh[193], _ln[193], ((V)(0.4)), ((V)(0D))));
return default;
}, 0, "", true), V.Undef)), Lit(ref _sh[229], _ln[229], Arr(Call(Fn((V _arrowThis639, int _argc633, V _a635, V _a636, V _a637, V _a638, V[] _rest634) => {
MC[] _mc641 = _mc;
V t_640 = default;
t_640 = Call(TL_17, V.Undef, Lit(ref _sh[195], _ln[195], ((V)(1D)), ((V)(1D))));
InvokeC(t_640, "to", ref _mc641[232], ((V)(220D)), Lit(ref _sh[196], _ln[196], ((V)((-0.08))), ((V)(1.5)), ((V)(0.06))), ((V)("o")));
InvokeC(t_640, "to", ref _mc641[233], ((V)(160D)), Call(both_20, V.Undef, ((V)(6D)), ((V)((-4D)))), ((V)("io")));
{
double i_642 = 0;
i_642 = 0D;
while (true) {
if (!((i_642 < 4D))) break;
InvokeC(InvokeC(t_640, "to", ref _mc641[234], ((V)(90D)), Call(both_20, V.Undef, ((V)(2D)), ((V)((-5D)))), ((V)("o"))), "to", ref _mc641[235], ((V)(110D)), Call(both_20, V.Undef, ((V)(6D)), ((V)((-4D)))), ((V)("io")));
i_642++;
}
}
Call(squeak_38, V.Undef, t_640);
Invoke(t_640, "osc", ((V)(700D)), ((V)(4D)), Lit(ref _sh[197], _ln[197], ((V)(28D))), Lit(ref _sh[198], _ln[198], ((V)((-28D)))), ((V)("io")));
InvokeC(t_640, "to", ref _mc641[236], ((V)(240D)), Call(o_21, V.Undef, NOHANDS_22, Lit(ref _sh[199], _ln[199], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
return Call(loopN_31, V.Undef, InvokeC(t_640, "rest", ref _mc641[237], ((V)(250D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Stands up on her tiptoes, claps her tiny paws, squeaks and wiggles her tail."))), Arr(Call(Fn((V _arrowThis650, int _argc644, V _a646, V _a647, V _a648, V _a649, V[] _rest645) => {
MC[] _mc652 = _mc;
V t_651 = default;
t_651 = Call(TL_17, V.Undef);
InvokeC(InvokeC(t_651, "wait", ref _mc652[238], ((V)(100D))), "to", ref _mc652[239], ((V)(60D)), Lit(ref _sh[200], _ln[200], ((V)(1D))), ((V)("o")));
Call(squeak_38, V.Undef, t_651);
Call(jump_23, V.Undef, t_651, Lit(ref _sh[201], _ln[201], ((V)(9D)), ((V)(50D)), ((V)(180D)), ((V)(0.1)), ((V)(60D)), ((V)(1.2))));
InvokeC(InvokeC(t_651, "to", ref _mc652[240], ((V)(100D)), Lit(ref _sh[202], _ln[202], ((V)(0.06)), ((V)((-10D))), ((V)((-10D)))), ((V)("o"))), "wait", ref _mc652[241], ((V)(450D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_651, "to", ref _mc652[242], ((V)(90D)), Lit(ref _sh[205], _ln[205], ((V)((-0.8)))), ((V)("o"))), "wait", ref _mc652[243], ((V)(200D))), "to", ref _mc652[244], ((V)(90D)), Lit(ref _sh[204], _ln[204], ((V)(0.8))), ((V)("o"))), "wait", ref _mc652[245], ((V)(200D))), "to", ref _mc652[246], ((V)(90D)), Lit(ref _sh[203], _ln[203], ((V)(0D))), ((V)("o")));
Invoke(t_651, "osc", ((V)(700D)), ((V)(5D)), Lit(ref _sh[206], _ln[206], ((V)(0.7)), ((V)(0.06)), ((V)((-4D))), ((V)((-4D)))), Lit(ref _sh[207], _ln[207], ((V)(1D)), ((V)(0D)), ((V)((-10D))), ((V)((-10D)))), ((V)("o")));
InvokeC(t_651, "to", ref _mc652[247], ((V)(300D)), Lit(ref _sh[208], _ln[208], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_651, "rest", ref _mc652[248], ((V)(400D))), "done", ref _mc652[249]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Squeaks and jumps straight up, freezes with her ears forward, eyes darting, then sniffs the air with her whiskers twitching."))), Arr(Call(Fn((V _arrowThis659, int _argc653, V _a655, V _a656, V _a657, V _a658, V[] _rest654) => {
MC[] _mc661 = _mc;
V t_660 = default;
t_660 = Call(TL_17, V.Undef);
InvokeC(InvokeC(t_660, "to", ref _mc661[250], ((V)(120D)), Lit(ref _sh[210], _ln[210], ((V)((-0.04)))), ((V)("o"))), "to", ref _mc661[251], ((V)(300D)), Lit(ref _sh[209], _ln[209], ((V)(0.3)), ((V)(1D)), ((V)(0.6)), ((V)(12D)), ((V)(12D))), ((V)("io")));
Call(squeak_38, V.Undef, t_660);
InvokeC(InvokeC(t_660, "wait", ref _mc661[252], ((V)(200D))), "to", ref _mc661[253], ((V)(60D)), Lit(ref _sh[211], _ln[211], ((V)(0D)), ((V)(0D))), ((V)("o")));
Call(jump_23, V.Undef, t_660, Lit(ref _sh[212], _ln[212], ((V)(10D)), ((V)(40D)), ((V)(200D)), ((V)(0.3)), ((V)(50D)), ((V)(1.2))));
InvokeC(t_660, "to", ref _mc661[254], ((V)(220D)), Lit(ref _sh[213], _ln[213], ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_31, V.Undef, t_660);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed, she squeaks; let go and she springs up."))), Arr(Call(Fn((V _arrowThis668, int _argc662, V _a664, V _a665, V _a666, V _a667, V[] _rest663) => {
MC[] _mc670 = _mc;
V t_669 = default;
t_669 = Call(TL_17, V.Undef);
InvokeC(t_669, "to", ref _mc670[255], ((V)(240D)), Call(o_21, V.Undef, Call(both_20, V.Undef, ((V)(5D)), ((V)((-15D)))), Lit(ref _sh[214], _ln[214], ((V)(34D)), ((V)(34D)), ((V)((-0.04))), ((V)((-0.06))))), ((V)("io")));
{
double i_671 = 0;
i_671 = 0D;
while (true) {
if (!((i_671 < 4D))) break;
InvokeC(InvokeC(t_669, "to", ref _mc670[256], ((V)(110D)), Call(o_21, V.Undef, Call(both_20, V.Undef, ((V)(9D)), ((V)((-13D)))), Lit(ref _sh[215], _ln[215], ((V)((NumTruthy((i_671 % 2D)) ? 4D : (-4D)))))), ((V)("io"))), "to", ref _mc670[257], ((V)(110D)), Call(both_20, V.Undef, ((V)(4D)), ((V)((-15D)))), ((V)("io")));
i_671++;
}
}
InvokeC(t_669, "to", ref _mc670[258], ((V)(240D)), Call(o_21, V.Undef, Call(both_20, V.Undef, ((V)(2D)), ((V)((-13D)))), Lit(ref _sh[216], _ln[216], ((V)((-0.12))), ((V)(0.5)))), ((V)("io")));
InvokeC(Invoke(t_669, "osc", ((V)(900D)), ((V)(6D)), Lit(ref _sh[217], _ln[217], ((V)(0.25)), ((V)(0.6)), ((V)(0.3))), Lit(ref _sh[218], _ln[218], ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("o"))), "e", ref _mc670[259], ((V)("emit")), ((V)("crumb")), ((V)("head")), ((V)(2D)));
InvokeC(t_669, "to", ref _mc670[260], ((V)(260D)), Call(o_21, V.Undef, NOHANDS_22, Lit(ref _sh[219], _ln[219], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))), ((V)("io")));
Call(squeak_38, V.Undef, t_669);
return InvokeC(InvokeC(InvokeC(t_669, "wait", ref _mc670[261], ((V)(200D))), "rest", ref _mc670[262], ((V)(400D))), "done", ref _mc670[263]);
return default;
}, 0, "", true), V.Undef), ((V)("Whisker wash")), ((V)("Sits up and gives her whiskers a quick wash with both paws, finds a crumb and nibbles it super fast, then a happy squeak."))), Lit(ref _sh[220], _ln[220], ((V)(0.14)), ((V)(1D)), ((V)(10D)), ((V)(10D))), Lit(ref _sh[222], _ln[222], ((V)(900D)), Lit(ref _sh[221], _ln[221], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(220D)), ((V)(10D)), ((V)("o"))), Arr(((V)(440D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0.14))), Arr(((V)(60D)), ((V)((-0.14))), ((V)("o"))), Arr(((V)(220D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(400D)), ((V)((-0.06))), ((V)("i"))), Arr(((V)(460D)), ((V)(0.12)), ((V)("o"))), Arr(((V)(620D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(60D)), ((V)(0D)), ((V)("o")))), Arr(Arr(((V)(0D)), ((V)(10D))), Arr(((V)(220D)), ((V)((-12D))), ((V)("o"))), Arr(((V)(600D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(10D))), Arr(((V)(220D)), ((V)((-12D))), ((V)("o"))), Arr(((V)(600D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(80D)), ((V)(0.4)), ((V)("o"))), Arr(((V)(260D)), ((V)(0D)), ((V)("io")))))), Call(Fn((V _arrowThis679, int _argc673, V _a675, V _a676, V _a677, V _a678, V[] _rest674) => {
MC[] _mc681 = _mc;
V t_680 = default;
t_680 = Call(TL_17, V.Undef);
Call(look_24, V.Undef, t_680, ((V)(0D)), ((V)((-0.6))), Lit(ref _sh[223], _ln[223], ((V)(0.8)), ((V)(140D)), ((V)(170D))));
Invoke(t_680, "osc", ((V)(480D)), ((V)(3D)), Lit(ref _sh[224], _ln[224], ((V)(0.75))), Lit(ref _sh[225], _ln[225], ((V)(1D))), ((V)("o")));
InvokeC(t_680, "wait", ref _mc681[264], ((V)(300D)));
Call(look_24, V.Undef, t_680, ((V)((-0.6))), ((V)(0.6)), Lit(ref _sh[226], _ln[226], ((V)(0.8)), ((V)(140D)), ((V)(170D))));
InvokeC(t_680, "wait", ref _mc681[265], ((V)(450D)));
Call(look_24, V.Undef, t_680, ((V)(0.6)), ((V)(0D)), Lit(ref _sh[227], _ln[227], ((V)(0.8))));
return InvokeC(InvokeC(t_680, "rest", ref _mc681[266], ((V)(300D))), "done", ref _mc681[267], Lit(ref _sh[228], _ln[228], ((V)(0.4)), ((V)(0D))));
return default;
}, 0, "", true), V.Undef)), Lit(ref _sh[262], _ln[262], Arr(Call(Fn((V _arrowThis688, int _argc682, V _a684, V _a685, V _a686, V _a687, V[] _rest683) => {
MC[] _mc690 = _mc;
V t_689 = default;
t_689 = Call(TL_17, V.Undef, Lit(ref _sh[230], _ln[230], ((V)(1D)), ((V)(1D))));
InvokeC(Invoke(t_689, "osc", ((V)(700D)), ((V)(5D)), Lit(ref _sh[232], _ln[232], ((V)(30D))), Lit(ref _sh[233], _ln[233], ((V)((-30D)))), ((V)("io"))), "to", ref _mc690[268], ((V)(100D)), Lit(ref _sh[231], _ln[231], ((V)(0D))), ((V)("io")));
Call(flap_35, V.Undef, t_689, ((V)(3D)), ((V)(260D)), ((V)(100D)));
InvokeC(t_689, "to", ref _mc690[269], ((V)(160D)), Lit(ref _sh[234], _ln[234], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(quack_37, V.Undef, t_689);
Call(jump_23, V.Undef, t_689, Lit(ref _sh[235], _ln[235], ((V)(6D)), ((V)(130D)), ((V)(180D)), ((V)(0.14)), ((V)(70D))));
Call(quack_37, V.Undef, t_689);
return Call(loopN_31, V.Undef, InvokeC(t_689, "rest", ref _mc690[270], ((V)(250D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Waggles her little tail, flaps her wings, quacks, a happy hop and another quack."))), Arr(Call(Fn((V _arrowThis697, int _argc691, V _a693, V _a694, V _a695, V _a696, V[] _rest692) => {
MC[] _mc699 = _mc;
V t_698 = default;
t_698 = Call(TL_17, V.Undef);
InvokeC(InvokeC(t_698, "wait", ref _mc699[271], ((V)(100D))), "to", ref _mc699[272], ((V)(60D)), Lit(ref _sh[236], _ln[236], ((V)(1D)), ((V)((-20D))), ((V)((-20D)))), ((V)("o")));
Call(quack_37, V.Undef, t_698);
Call(jump_23, V.Undef, t_698, Lit(ref _sh[237], _ln[237], ((V)(9D)), ((V)(50D)), ((V)(190D)), ((V)(0.1)), ((V)(110D)), ((V)(1.2)), Arr(Arr(((V)("emit")), ((V)("fluffY")), ((V)("body")), ((V)(2D))))));
InvokeC(t_698, "wait", ref _mc699[273], ((V)(250D)));
Call(waddle_44, V.Undef, t_698, Arr(((V)((-1.5))), ((V)((-3D))), ((V)((-1.5))), ((V)(0D))), ((V)(260D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_698, "to", ref _mc699[274], ((V)(90D)), Lit(ref _sh[240], _ln[240], ((V)((-0.8)))), ((V)("o"))), "wait", ref _mc699[275], ((V)(220D))), "to", ref _mc699[276], ((V)(90D)), Lit(ref _sh[239], _ln[239], ((V)(0.8))), ((V)("o"))), "wait", ref _mc699[277], ((V)(220D))), "to", ref _mc699[278], ((V)(300D)), Lit(ref _sh[238], _ln[238], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_698, "rest", ref _mc699[279], ((V)(400D))), "done", ref _mc699[280]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Quacks with her head fluff standing up, jumps with her wings out, waddles back a step, eyes darting."))), Arr(Call(Fn((V _arrowThis706, int _argc700, V _a702, V _a703, V _a704, V _a705, V[] _rest701) => {
MC[] _mc708 = _mc;
V t_707 = default;
t_707 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_707, "to", ref _mc708[281], ((V)(120D)), Lit(ref _sh[242], _ln[242], ((V)((-0.04)))), ((V)("o"))), "to", ref _mc708[282], ((V)(260D)), Lit(ref _sh[241], _ln[241], ((V)(0.36)), ((V)(1D)), ((V)(0.5)), ((V)(0.6)), ((V)(0.3))), ((V)("io"))), "e", ref _mc708[283], ((V)("emit")), ((V)("note")), ((V)("head"))), "wait", ref _mc708[284], ((V)(280D)));
InvokeC(t_707, "to", ref _mc708[285], ((V)(60D)), Lit(ref _sh[243], _ln[243], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("o")));
Call(jump_23, V.Undef, t_707, Lit(ref _sh[244], _ln[244], ((V)(10D)), ((V)(40D)), ((V)(210D)), ((V)(0.34)), ((V)(90D)), ((V)(1.25))));
Call(quack_37, V.Undef, t_707);
return Call(loopN_31, V.Undef, t_707);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squeezed like a squeaky bath toy - squeak! - let go and she bounces up with a quack."))), Arr(Call(Fn((V _arrowThis715, int _argc709, V _a711, V _a712, V _a713, V _a714, V[] _rest710) => {
MC[] _mc717 = _mc;
V t_716 = default;
t_716 = Call(TL_17, V.Undef);
InvokeC(InvokeC(t_716, "to", ref _mc717[286], ((V)(110D)), Lit(ref _sh[246], _ln[246], ((V)(0.9))), ((V)("o"))), "to", ref _mc717[287], ((V)(260D)), Lit(ref _sh[245], _ln[245], ((V)((-0.22)))), ((V)("io")));
{
double i_718 = 0;
i_718 = 0D;
while (true) {
if (!((i_718 < 4D))) break;
V f_720 = default;
f_720 = ((V)((NumTruthy((i_718 % 2D)) ? "footL" : "footR")));
InvokeC(InvokeC(InvokeC(InvokeC(t_716, "to", ref _mc717[288], ((V)(140D)), NewObj(3).PutK(f_720, ((V)(3.5))).Put("tilt", ((V)((NumTruthy((i_718 % 2D)) ? (-4D) : 4D)))).Put("sq", ((V)((-0.03)))).V, ((V)("o"))), "to", ref _mc717[289], ((V)(90D)), NewObj(2).PutK(f_720, ((V)(0D))).Put("sq", ((V)(0.08))).V, ((V)("i"))), "e", ref _mc717[290], ((V)("emit")), ((V)("splash")), ((V)("body")), ((V)(2D))), "to", ref _mc717[291], ((V)(120D)), Lit(ref _sh[247], _ln[247], ((V)(0D))), ((V)("io")));
i_718++;
}
}
InvokeC(Invoke(InvokeC(t_716, "to", ref _mc717[292], ((V)(260D)), Lit(ref _sh[251], _ln[251], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.3))), ((V)("io"))), "osc", ((V)(700D)), ((V)(5D)), Lit(ref _sh[249], _ln[249], ((V)(30D)), ((V)(0.03))), Lit(ref _sh[250], _ln[250], ((V)((-30D))), ((V)(0D))), ((V)("io"))), "to", ref _mc717[293], ((V)(150D)), Lit(ref _sh[248], _ln[248], ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_716, "wait", ref _mc717[294], ((V)(200D))), "rest", ref _mc717[295], ((V)(400D))), "done", ref _mc717[296]);
return default;
}, 0, "", true), V.Undef), ((V)("Puddle stomp")), ((V)("Spots a puddle and stomps in it - splash, splash, splash, splash - then giggles with her tail waggling."))), Lit(ref _sh[252], _ln[252], ((V)(0.18)), ((V)(1D)), ((V)(0.6)), ((V)(0.25))), Lit(ref _sh[254], _ln[254], ((V)(1000D)), Lit(ref _sh[253], _ln[253], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(11D)), ((V)("o"))), Arr(((V)(480D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0.18))), Arr(((V)(60D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(240D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(420D)), ((V)((-0.08))), ((V)("i"))), Arr(((V)(500D)), ((V)(0.16)), ((V)("o"))), Arr(((V)(660D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(60D)), ((V)(0D)), ((V)("o")))), Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(80D)), ((V)(1D)), ((V)("o")))), Arr(Arr(((V)(0D)), ((V)(0.25))), Arr(((V)(520D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(520D)), ((V)(30D)), ((V)("io"))), Arr(((V)(640D)), ((V)((-30D))), ((V)("io"))), Arr(((V)(760D)), ((V)(20D)), ((V)("io"))), Arr(((V)(880D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(100D)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(100D)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io")))))), Call(Fn((V _arrowThis727, int _argc721, V _a723, V _a724, V _a725, V _a726, V[] _rest722) => {
MC[] _mc729 = _mc;
V t_728 = default;
t_728 = Call(TL_17, V.Undef);
Call(look_24, V.Undef, t_728, ((V)(0D)), ((V)((-0.6))), Lit(ref _sh[255], _ln[255], ((V)(0.8))));
InvokeC(t_728, "wait", ref _mc729[297], ((V)(500D)));
Call(look_24, V.Undef, t_728, ((V)((-0.6))), ((V)(0.6)), Lit(ref _sh[256], _ln[256], ((V)(0.8))));
InvokeC(Invoke(t_728, "osc", ((V)(500D)), ((V)(3D)), Lit(ref _sh[258], _ln[258], ((V)(20D))), Lit(ref _sh[259], _ln[259], ((V)((-20D)))), ((V)("io"))), "to", ref _mc729[298], ((V)(100D)), Lit(ref _sh[257], _ln[257], ((V)(0D))));
InvokeC(t_728, "wait", ref _mc729[299], ((V)(300D)));
Call(look_24, V.Undef, t_728, ((V)(0.6)), ((V)(0D)), Lit(ref _sh[260], _ln[260], ((V)(0.8))));
return InvokeC(InvokeC(t_728, "rest", ref _mc729[300], ((V)(300D))), "done", ref _mc729[301], Lit(ref _sh[261], _ln[261], ((V)(0.4)), ((V)(0D))));
return default;
}, 0, "", true), V.Undef)), Lit(ref _sh[296], _ln[296], Arr(Call(Fn((V _arrowThis736, int _argc730, V _a732, V _a733, V _a734, V _a735, V[] _rest731) => {
MC[] _mc738 = _mc;
V t_737 = default;
t_737 = Call(TL_17, V.Undef, Lit(ref _sh[263], _ln[263], ((V)(1D)), ((V)(1D)), ((V)(0.5)), ((V)(0.25))));
Call(snort_39, V.Undef, t_737, ((V)(2D)));
Call(swing_26, V.Undef, t_737, ((V)(1400D)), ((V)(7D)), Lit(ref _sh[264], _ln[264], ((V)(1.4)), ((V)(4D)), ((V)(40D)), ((V)(2D))));
Call(jump_23, V.Undef, t_737, Lit(ref _sh[265], _ln[265], ((V)(5D)), ((V)(140D)), ((V)(170D)), ((V)(0.14)), ((V)(30D))));
Call(snort_39, V.Undef, t_737, ((V)(1D)));
return Call(loopN_31, V.Undef, InvokeC(t_737, "rest", ref _mc738[302], ((V)(250D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Tongue out, two happy snorts, a big butt wiggle with his curly tail going, a little hop."))), Arr(Call(Fn((V _arrowThis745, int _argc739, V _a741, V _a742, V _a743, V _a744, V[] _rest740) => {
MC[] _mc747 = _mc;
V t_746 = default;
t_746 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(t_746, "wait", ref _mc747[303], ((V)(120D))), "to", ref _mc747[304], ((V)(70D)), Lit(ref _sh[266], _ln[266], ((V)(1D)), ((V)((-12D))), ((V)((-12D))), ((V)(0.04))), ((V)("o"))), "wait", ref _mc747[305], ((V)(250D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_746, "to", ref _mc747[306], ((V)(320D)), Lit(ref _sh[268], _ln[268], ((V)(16D)), ((V)(0.1)), ((V)(0.3))), ((V)("io"))), "wait", ref _mc747[307], ((V)(400D))), "to", ref _mc747[308], ((V)(380D)), Lit(ref _sh[267], _ln[267], ((V)((-16D))), ((V)((-0.1))), ((V)((-0.3)))), ((V)("io"))), "wait", ref _mc747[309], ((V)(400D)));
InvokeC(t_746, "to", ref _mc747[310], ((V)(260D)), Lit(ref _sh[269], _ln[269], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(snort_39, V.Undef, t_746, ((V)(2D)));
InvokeC(t_746, "to", ref _mc747[311], ((V)(300D)), Lit(ref _sh[270], _ln[270], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_746, "rest", ref _mc747[312], ((V)(400D))), "done", ref _mc747[313]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Eyes bulge and his ears perk up, a big puzzled pug head tilt one way, then the other, then two snorts."))), Arr(Call(Fn((V _arrowThis754, int _argc748, V _a750, V _a751, V _a752, V _a753, V[] _rest749) => {
MC[] _mc756 = _mc;
V t_755 = default;
t_755 = Call(TL_17, V.Undef);
InvokeC(InvokeC(t_755, "to", ref _mc756[314], ((V)(120D)), Lit(ref _sh[272], _ln[272], ((V)((-0.04)))), ((V)("o"))), "to", ref _mc756[315], ((V)(320D)), Lit(ref _sh[271], _ln[271], ((V)(0.3)), ((V)(0.8)), ((V)(0.6)), ((V)(0.7))), ((V)("io")));
Call(snort_39, V.Undef, t_755, ((V)(1D)));
InvokeC(t_755, "wait", ref _mc756[316], ((V)(200D)));
InvokeC(t_755, "to", ref _mc756[317], ((V)(60D)), Lit(ref _sh[273], _ln[273], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(0.3))), ((V)("o")));
Call(jump_23, V.Undef, t_755, Lit(ref _sh[274], _ln[274], ((V)(8D)), ((V)(40D)), ((V)(200D)), ((V)(0.3)), ((V)(40D))));
Call(swing_26, V.Undef, t_755, ((V)(700D)), ((V)(3D)), Lit(ref _sh[275], _ln[275], ((V)(36D)), ((V)(1D))));
InvokeC(t_755, "to", ref _mc756[318], ((V)(200D)), Lit(ref _sh[276], _ln[276], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_31, V.Undef, t_755);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squished, all his wrinkles bunch up and he snorts; let go and he bounces with his tongue out, tail wiggling."))), Arr(Call(Fn((V _arrowThis763, int _argc757, V _a759, V _a760, V _a761, V _a762, V[] _rest758) => {
MC[] _mc765 = _mc;
V t_764 = default;
t_764 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(t_764, "to", ref _mc765[319], ((V)(120D)), Lit(ref _sh[278], _ln[278], ((V)(0.8)), ((V)((-0.3)))), ((V)("o"))), "to", ref _mc765[320], ((V)(300D)), Lit(ref _sh[277], _ln[277], ((V)((-12D))), ((V)((-12D))), ((V)(0.2))), ((V)("io"))), "wait", ref _mc765[321], ((V)(300D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_764, "to", ref _mc765[322], ((V)(320D)), Lit(ref _sh[280], _ln[280], ((V)(18D))), ((V)("io"))), "wait", ref _mc765[323], ((V)(500D))), "to", ref _mc765[324], ((V)(360D)), Lit(ref _sh[279], _ln[279], ((V)((-12D))), ((V)(0.25))), ((V)("io"))), "wait", ref _mc765[325], ((V)(400D)));
InvokeC(t_764, "to", ref _mc765[326], ((V)(200D)), Lit(ref _sh[281], _ln[281], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_764, "to", ref _mc765[327], ((V)(120D)), Lit(ref _sh[284], _ln[284], ((V)(0.12)), ((V)(0.6)), ((V)(0.7)), ((V)((-0.03)))), ((V)("o"))), "to", ref _mc765[328], ((V)(160D)), Lit(ref _sh[283], _ln[283], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.03))), ((V)("io"))), "to", ref _mc765[329], ((V)(120D)), Lit(ref _sh[282], _ln[282], ((V)(0D))));
Call(snort_39, V.Undef, t_764, ((V)(2D)));
InvokeC(InvokeC(InvokeC(t_764, "to", ref _mc765[330], ((V)(160D)), Lit(ref _sh[286], _ln[286], ((V)(0.7)), ((V)(0.2)), ((V)(1D))), ((V)("o"))), "wait", ref _mc765[331], ((V)(600D))), "to", ref _mc765[332], ((V)(200D)), Lit(ref _sh[285], _ln[285], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_764, "wait", ref _mc765[333], ((V)(200D))), "rest", ref _mc765[334], ((V)(400D))), "done", ref _mc765[335]);
return default;
}, 0, "", true), V.Undef), ((V)("Head tilt")), ((V)("Hears something - a puzzled head tilt, then the other way - a big pug snort, and he forgets his tongue sticking out."))), Lit(ref _sh[287], _ln[287], ((V)(0.14)), ((V)(0.5)), ((V)(0.7)), ((V)(0.7))), Lit(ref _sh[289], _ln[289], ((V)(1000D)), Lit(ref _sh[288], _ln[288], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(9D)), ((V)("o"))), Arr(((V)(480D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0.14))), Arr(((V)(60D)), ((V)((-0.14))), ((V)("o"))), Arr(((V)(240D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(420D)), ((V)((-0.06))), ((V)("i"))), Arr(((V)(500D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(660D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(60D)), ((V)(0D)), ((V)("o")))), Arr(Arr(((V)(0D)), ((V)(0.7))), Arr(((V)(60D)), ((V)(0D)), ((V)("o")))), Arr(Arr(((V)(0D)), ((V)(0.7))), Arr(((V)(80D)), ((V)(1D)), ((V)("o")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.7)), ((V)("o"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)(36D)), ((V)("io"))), Arr(((V)(620D)), ((V)((-36D))), ((V)("io"))), Arr(((V)(740D)), ((V)(30D)), ((V)("io"))), Arr(((V)(860D)), ((V)(0D)), ((V)("io")))))), Call(Fn((V _arrowThis772, int _argc766, V _a768, V _a769, V _a770, V _a771, V[] _rest767) => {
MC[] _mc774 = _mc;
V t_773 = default;
t_773 = Call(TL_17, V.Undef);
Call(look_24, V.Undef, t_773, ((V)(0D)), ((V)((-0.55))), Lit(ref _sh[290], _ln[290], ((V)(0.8))));
InvokeC(InvokeC(InvokeC(t_773, "to", ref _mc774[336], ((V)(260D)), Lit(ref _sh[292], _ln[292], ((V)(8D))), ((V)("io"))), "wait", ref _mc774[337], ((V)(400D))), "to", ref _mc774[338], ((V)(260D)), Lit(ref _sh[291], _ln[291], ((V)(0D))), ((V)("io")));
Call(look_24, V.Undef, t_773, ((V)((-0.55))), ((V)(0.55)), Lit(ref _sh[293], _ln[293], ((V)(0.8))));
InvokeC(t_773, "wait", ref _mc774[339], ((V)(500D)));
Call(look_24, V.Undef, t_773, ((V)(0.55)), ((V)(0D)), Lit(ref _sh[294], _ln[294], ((V)(0.8))));
return InvokeC(InvokeC(t_773, "rest", ref _mc774[340], ((V)(300D))), "done", ref _mc774[341], Lit(ref _sh[295], _ln[295], ((V)(0.4)), ((V)(0D))));
return default;
}, 0, "", true), V.Undef)), Lit(ref _sh[334], _ln[334], Arr(Call(Fn((V _arrowThis781, int _argc775, V _a777, V _a778, V _a779, V _a780, V[] _rest776) => {
MC[] _mc783 = _mc;
V t_782 = default;
t_782 = Call(TL_17, V.Undef, Lit(ref _sh[297], _ln[297], ((V)(1D)), ((V)(1D))));
Call(dook_40, V.Undef, t_782, ((V)(3D)));
InvokeC(t_782, "wait", ref _mc783[342], ((V)(100D)));
Call(dook_40, V.Undef, t_782, ((V)(4D)));
InvokeC(Invoke(t_782, "osc", ((V)(800D)), ((V)(4D)), Lit(ref _sh[299], _ln[299], ((V)(32D)), ((V)(0.8))), Lit(ref _sh[300], _ln[300], ((V)((-32D))), ((V)((-0.8)))), ((V)("io"))), "to", ref _mc783[343], ((V)(150D)), Lit(ref _sh[298], _ln[298], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_31, V.Undef, InvokeC(t_782, "rest", ref _mc783[344], ((V)(250D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Happy ferret chuckles - dook dook dook - bouncing on the spot, his long tail swishing."))), Arr(Call(Fn((V _arrowThis790, int _argc784, V _a786, V _a787, V _a788, V _a789, V[] _rest785) => {
MC[] _mc792 = _mc;
V t_791 = default;
t_791 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(t_791, "wait", ref _mc792[345], ((V)(100D))), "to", ref _mc792[346], ((V)(70D)), Lit(ref _sh[302], _ln[302], ((V)(1D)), ((V)((-0.12))), ((V)(2D)), ((V)((-3D))), ((V)(20D))), ((V)("o"))), "to", ref _mc792[347], ((V)(200D)), Lit(ref _sh[301], _ln[301], ((V)(0D)), ((V)((-0.06)))), ((V)("i")));
Call(jump_23, V.Undef, t_791, Lit(ref _sh[305], _ln[305], ((V)(6D)), ((V)(60D)), ((V)(150D)), ((V)(0.08)), ((V)(40D)), ((V)((-3D))), Lit(ref _sh[303], _ln[303], ((V)((-8D)))), Lit(ref _sh[304], _ln[304], ((V)(0D)))));
Call(jump_23, V.Undef, t_791, Lit(ref _sh[308], _ln[308], ((V)(6D)), ((V)(60D)), ((V)(150D)), ((V)(0.08)), ((V)(40D)), ((V)(0D)), Lit(ref _sh[306], _ln[306], ((V)(8D))), Lit(ref _sh[307], _ln[307], ((V)(0D)))));
InvokeC(t_791, "to", ref _mc792[348], ((V)(260D)), Lit(ref _sh[309], _ln[309], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(dook_40, V.Undef, t_791, ((V)(2D)));
InvokeC(t_791, "to", ref _mc792[349], ((V)(200D)), Lit(ref _sh[310], _ln[310], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_791, "rest", ref _mc792[350], ((V)(400D))), "done", ref _mc792[351]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Arches up tall with his tail puffed, a startled sideways hop and back, then a little dook."))), Arr(Call(Fn((V _arrowThis799, int _argc793, V _a795, V _a796, V _a797, V _a798, V[] _rest794) => {
MC[] _mc801 = _mc;
V t_800 = default;
t_800 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(t_800, "to", ref _mc801[352], ((V)(120D)), Lit(ref _sh[313], _ln[313], ((V)((-0.04)))), ((V)("o"))), "to", ref _mc801[353], ((V)(320D)), Lit(ref _sh[312], _ln[312], ((V)(0.32)), ((V)(0.9)), ((V)(0.7)), ((V)(18D))), ((V)("io"))), "wait", ref _mc801[354], ((V)(300D))), "to", ref _mc801[355], ((V)(60D)), Lit(ref _sh[311], _ln[311], ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("o")));
Call(jump_23, V.Undef, t_800, Lit(ref _sh[314], _ln[314], ((V)(12D)), ((V)(40D)), ((V)(230D)), ((V)(0.32)), ((V)(60D)), ((V)(1.3)), ((V)(360D))));
Call(dook_40, V.Undef, t_800, ((V)(2D)));
InvokeC(t_800, "to", ref _mc801[356], ((V)(200D)), Lit(ref _sh[315], _ln[315], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_31, V.Undef, t_800);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squished; let go and he boings up with a spin and a dook."))), Arr(Call(Fn((V _arrowThis808, int _argc802, V _a804, V _a805, V _a806, V _a807, V[] _rest803) => {
MC[] _mc810 = _mc;
V t_809 = default;
t_809 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_809, "to", ref _mc810[357], ((V)(120D)), Lit(ref _sh[319], _ln[319], ((V)((-0.8)))), ((V)("o"))), "to", ref _mc810[358], ((V)(260D)), Lit(ref _sh[318], _ln[318], ((V)((-0.3)))), ((V)("io"))), "wait", ref _mc810[359], ((V)(200D))), "to", ref _mc810[360], ((V)(120D)), Lit(ref _sh[317], _ln[317], ((V)(0.8))), ((V)("o"))), "to", ref _mc810[361], ((V)(300D)), Lit(ref _sh[316], _ln[316], ((V)(0.3))), ((V)("io"))), "wait", ref _mc810[362], ((V)(200D)));
InvokeC(InvokeC(InvokeC(t_809, "to", ref _mc810[363], ((V)(200D)), Lit(ref _sh[322], _ln[322], ((V)(0D)), ((V)(0D)), ((V)((-0.1)))), ((V)("io"))), "to", ref _mc810[364], ((V)(140D)), Call(o_21, V.Undef, Call(both_20, V.Undef, ((V)(12D)), ((V)((-2D)))), Lit(ref _sh[321], _ln[321], ((V)(50D)), ((V)(50D)), ((V)(1.5)), ((V)((-0.04))))), ((V)("o"))), "to", ref _mc810[365], ((V)(240D)), Call(o_21, V.Undef, Call(both_20, V.Undef, ((V)((-2D))), ((V)(6D))), Lit(ref _sh[320], _ln[320], ((V)((-20D))), ((V)((-20D))), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
Invoke(InvokeC(t_809, "to", ref _mc810[366], ((V)(220D)), Lit(ref _sh[325], _ln[325], ((V)(0.6)), ((V)(1D)), ((V)(0.5)), ((V)((-0.5))), ((V)(0.1))), ((V)("io"))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[323], _ln[323], ((V)(5D))), Lit(ref _sh[324], _ln[324], ((V)((-5D)))), ((V)("io")));
InvokeC(t_809, "to", ref _mc810[367], ((V)(300D)), Call(o_21, V.Undef, NOHANDS_22, Lit(ref _sh[326], _ln[326], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_809, "wait", ref _mc810[368], ((V)(200D))), "rest", ref _mc810[369], ((V)(400D))), "done", ref _mc810[370]);
return default;
}, 0, "", true), V.Undef), ((V)("Sneaky stash")), ((V)("Shifty eyes - anyone looking? - grabs something, hides it behind his back and looks all innocent."))), Lit(ref _sh[327], _ln[327], ((V)(0.14)), ((V)(0.8)), ((V)(0.5))), Lit(ref _sh[329], _ln[329], ((V)(1000D)), Lit(ref _sh[328], _ln[328], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)(13D)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)(360D)), ((V)("io"))), Arr(((V)(501D)), ((V)(0D)), ((V)("l")))), Arr(Arr(((V)(0D)), ((V)(0.14))), Arr(((V)(60D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(250D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(430D)), ((V)((-0.08))), ((V)("i"))), Arr(((V)(510D)), ((V)(0.16)), ((V)("o"))), Arr(((V)(680D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.8))), Arr(((V)(60D)), ((V)(0D)), ((V)("o")))), Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(60D)), ((V)(1D)), ((V)("o"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(520D)), ((V)(0.4)), ((V)("o"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io")))))), Call(Fn((V _arrowThis817, int _argc811, V _a813, V _a814, V _a815, V _a816, V[] _rest812) => {
MC[] _mc819 = _mc;
V t_818 = default;
t_818 = Call(TL_17, V.Undef);
Call(look_24, V.Undef, t_818, ((V)(0D)), ((V)((-0.6))), Lit(ref _sh[330], _ln[330], ((V)(0.85)), ((V)(140D)), ((V)(170D))));
InvokeC(t_818, "wait", ref _mc819[371], ((V)(400D)));
Call(look_24, V.Undef, t_818, ((V)((-0.6))), ((V)(0.6)), Lit(ref _sh[331], _ln[331], ((V)(0.85)), ((V)(140D)), ((V)(170D))));
InvokeC(t_818, "wait", ref _mc819[372], ((V)(400D)));
Call(look_24, V.Undef, t_818, ((V)(0.6)), ((V)(0D)), Lit(ref _sh[332], _ln[332], ((V)(0.85))));
return InvokeC(InvokeC(t_818, "rest", ref _mc819[373], ((V)(300D))), "done", ref _mc819[374], Lit(ref _sh[333], _ln[333], ((V)(0.4)), ((V)(0D))));
return default;
}, 0, "", true), V.Undef)), Lit(ref _sh[361], _ln[361], Arr(Call(Fn((V _arrowThis826, int _argc820, V _a822, V _a823, V _a824, V _a825, V[] _rest821) => {
MC[] _mc828 = _mc;
V t_827 = default;
t_827 = Call(TL_17, V.Undef, Lit(ref _sh[335], _ln[335], ((V)(1D)), ((V)(1D))));
InvokeC(t_827, "to", ref _mc828[375], ((V)(500D)), Lit(ref _sh[336], _ln[336], ((V)(0.1)), ((V)((-0.03)))), ((V)("io")));
Call(slowBlink_47, V.Undef, t_827);
Call(swing_26, V.Undef, t_827, ((V)(1800D)), ((V)(3D)), Lit(ref _sh[337], _ln[337], ((V)(34D)), ((V)(2D)), ((V)(0.6))));
Call(bob_33, V.Undef, t_827, ((V)(2D)), ((V)(500D)), ((V)(0.1)));
return Call(loopN_31, V.Undef, InvokeC(t_827, "rest", ref _mc828[376], ((V)(400D))));
return default;
}, 0, "", true), V.Undef), ((V)("Happy")), ((V)("Lifts his chin with a big grin, a slow happy blink, waves his tail slowly and gives two chill nods."))), Arr(Call(Fn((V _arrowThis835, int _argc829, V _a831, V _a832, V _a833, V _a834, V[] _rest830) => {
MC[] _mc837 = _mc;
V t_836 = default;
t_836 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(t_836, "wait", ref _mc837[377], ((V)(150D))), "to", ref _mc837[378], ((V)(80D)), Lit(ref _sh[338], _ln[338], ((V)(1D)), ((V)(0.05))), ((V)("o"))), "wait", ref _mc837[379], ((V)(300D)));
InvokeC(Invoke(t_836, "osc", ((V)(700D)), ((V)(7D)), Lit(ref _sh[340], _ln[340], ((V)(10D))), Lit(ref _sh[341], _ln[341], ((V)((-6D)))), ((V)("l"))), "to", ref _mc837[380], ((V)(100D)), Lit(ref _sh[339], _ln[339], ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_836, "to", ref _mc837[381], ((V)(110D)), Lit(ref _sh[344], _ln[344], ((V)((-0.8)))), ((V)("o"))), "wait", ref _mc837[382], ((V)(350D))), "to", ref _mc837[383], ((V)(110D)), Lit(ref _sh[343], _ln[343], ((V)(0.8))), ((V)("o"))), "wait", ref _mc837[384], ((V)(350D))), "to", ref _mc837[385], ((V)(200D)), Lit(ref _sh[342], _ln[342], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(slowBlink_47, V.Undef, t_836);
return InvokeC(InvokeC(t_836, "rest", ref _mc837[386], ((V)(400D))), "done", ref _mc837[387]);
return default;
}, 0, "", true), V.Undef), ((V)("Surprised")), ((V)("Freezes, the tip of his tail twitches, his eyes slide left and right, then a slow relaxed blink."))), Arr(Call(Fn((V _arrowThis844, int _argc838, V _a840, V _a841, V _a842, V _a843, V[] _rest839) => {
MC[] _mc846 = _mc;
V t_845 = default;
t_845 = Call(TL_17, V.Undef);
InvokeC(InvokeC(InvokeC(t_845, "to", ref _mc846[388], ((V)(150D)), Lit(ref _sh[346], _ln[346], ((V)((-0.03)))), ((V)("o"))), "to", ref _mc846[389], ((V)(360D)), Lit(ref _sh[345], _ln[345], ((V)(0.3)), ((V)(1D)), ((V)(0.7))), ((V)("io"))), "wait", ref _mc846[390], ((V)(380D)));
InvokeC(InvokeC(t_845, "to", ref _mc846[391], ((V)(220D)), Lit(ref _sh[348], _ln[348], ((V)((-0.08))), ((V)(2D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("o"))), "to", ref _mc846[392], ((V)(260D)), Lit(ref _sh[347], _ln[347], ((V)(0.05)), ((V)(0D))), ((V)("i")));
Call(jelly_28, V.Undef, t_845, ((V)(0.05)), ((V)(2D)), ((V)(360D)));
Call(slowBlink_47, V.Undef, t_845);
InvokeC(t_845, "to", ref _mc846[393], ((V)(260D)), Lit(ref _sh[349], _ln[349], ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(loopN_31, V.Undef, t_845);
return default;
}, 0, "", true), V.Undef), ((V)("Squish")), ((V)("Squishes flat; let go and he puffs back up with a big grin and a slow blink."))), Arr(Call(Fn((V _arrowThis853, int _argc847, V _a849, V _a850, V _a851, V _a852, V[] _rest848) => {
MC[] _mc855 = _mc;
V t_854 = default;
t_854 = Call(TL_17, V.Undef);
Call(eyeLick_59, V.Undef, t_854, ((V)(1D)));
InvokeC(t_854, "wait", ref _mc855[394], ((V)(200D)));
Call(eyeLick_59, V.Undef, t_854, ((V)((-1D))));
InvokeC(Invoke(InvokeC(t_854, "to", ref _mc855[395], ((V)(240D)), Lit(ref _sh[353], _ln[353], ((V)(1D)), ((V)(1D))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[351], _ln[351], ((V)(26D))), Lit(ref _sh[352], _ln[352], ((V)((-26D)))), ((V)("io"))), "to", ref _mc855[396], ((V)(200D)), Lit(ref _sh[350], _ln[350], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(InvokeC(t_854, "wait", ref _mc855[397], ((V)(200D))), "rest", ref _mc855[398], ((V)(400D))), "done", ref _mc855[399]);
return default;
}, 0, "", true), V.Undef), ((V)("Eye lick")), ((V)("Licks his own eyeball - one, then the other (leopard geckos really do that) - then a grin and a lazy tail wave."))), Lit(ref _sh[354], _ln[354], ((V)(0.12)), ((V)(1D)), ((V)(0.6))), Lit(ref _sh[356], _ln[356], ((V)(1100D)), Lit(ref _sh[355], _ln[355], Arr(Arr(((V)(0D)), ((V)(0.12))), Arr(((V)(200D)), ((V)((-0.08))), ((V)("o"))), Arr(((V)(450D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(2D)), ((V)("o"))), Arr(((V)(450D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(300D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(400D)), ((V)(30D)), ((V)("io"))), Arr(((V)(700D)), ((V)((-30D))), ((V)("io"))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io")))))), Call(Fn((V _arrowThis862, int _argc856, V _a858, V _a859, V _a860, V _a861, V[] _rest857) => {
MC[] _mc864 = _mc;
V t_863 = default;
t_863 = Call(TL_17, V.Undef);
Call(look_24, V.Undef, t_863, ((V)(0D)), ((V)((-0.55))), Lit(ref _sh[357], _ln[357], ((V)(0.75)), ((V)(220D)), ((V)(260D))));
InvokeC(t_863, "wait", ref _mc864[400], ((V)(800D)));
Call(look_24, V.Undef, t_863, ((V)((-0.55))), ((V)(0.55)), Lit(ref _sh[358], _ln[358], ((V)(0.75)), ((V)(220D)), ((V)(260D))));
Call(slowBlink_47, V.Undef, t_863);
InvokeC(t_863, "wait", ref _mc864[401], ((V)(300D)));
Call(look_24, V.Undef, t_863, ((V)(0.55)), ((V)(0D)), Lit(ref _sh[359], _ln[359], ((V)(0.75)), ((V)(220D)), ((V)(260D))));
return InvokeC(InvokeC(t_863, "rest", ref _mc864[402], ((V)(400D))), "done", ref _mc864[403], Lit(ref _sh[360], _ln[360], ((V)(0.4)), ((V)(0D))));
return default;
}, 0, "", true), V.Undef)));
DANCES_63 = Lit(ref _sh[472], _ln[472], Arr(Call(Fn((V _arrowThis871, int _argc865, V _a867, V _a868, V _a869, V _a870, V[] _rest866) => {
MC[] _mc874 = _mc;
V t_872 = default;
double B_873 = 0;
t_872 = Call(TL_17, V.Undef, Lit(ref _sh[363], _ln[363], ((V)(0.8))));
B_873 = 460D;
InvokeC(t_872, "e", ref _mc874[404], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_875 = 0;
i_875 = 0D;
while (true) {
if (!((i_875 < 8D))) break;
InvokeC(InvokeC(t_872, "to", ref _mc874[405], ((V)((B_873 * 0.35))), Lit(ref _sh[365], _ln[365], ((V)((-0.16))), ((V)(0.03)), ((V)((-20D))), ((V)((-20D))), ((V)(((NumTruthy((i_875 % 2D)) ? 1D : (-1D)) * 0.8)))), ((V)("o"))), "to", ref _mc874[406], ((V)((B_873 * 0.65))), Lit(ref _sh[364], _ln[364], ((V)(0.04)), ((V)(0D)), ((V)((-4D))), ((V)((-4D)))), ((V)("io")));
if ((i_875 == 3D)) {
InvokeC(t_872, "e", ref _mc874[407], ((V)("emit")), ((V)("note")), ((V)("head")));
}
i_875++;
}
}
InvokeC(t_872, "to", ref _mc874[408], ((V)(200D)), Lit(ref _sh[366], _ln[366], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_872, "to", ref _mc874[409], ((V)(240D)), Lit(ref _sh[368], _ln[368], ((V)(100D)), ((V)(100D)), ((V)((-0.04))), ((V)(1D)), ((V)((-24D))), ((V)((-24D)))), ((V)("o"))), "to", ref _mc874[410], ((V)(160D)), Lit(ref _sh[367], _ln[367], ((V)(92D)), ((V)(92D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(swing_26, V.Undef, t_872, ((V)(1600D)), ((V)(3D)), Lit(ref _sh[369], _ln[369], ((V)(5D)), ((V)(1.5)), ((V)((-4D)))));
Call(chirp_36, V.Undef, t_872);
Call(chirp_36, V.Undef, t_872, ((V)(0.7)));
InvokeC(t_872, "to", ref _mc874[411], ((V)(220D)), Lit(ref _sh[370], _ln[370], ((V)(30D)), ((V)(30D)), ((V)((-6D))), ((V)((-6D)))), ((V)("io")));
Call(stepTo_43, V.Undef, t_872, Arr(((V)(2D)), ((V)(4D)), ((V)(2D)), ((V)(0D)), ((V)((-2D))), ((V)((-4D))), ((V)((-2D))), ((V)(0D))), ((V)(300D)), ((V)(2.5)));
InvokeC(t_872, "to", ref _mc874[412], ((V)(150D)), Lit(ref _sh[371], _ln[371], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_23, V.Undef, t_872, Lit(ref _sh[372], _ln[372], ((V)(11D)), ((V)(160D)), ((V)(290D)), ((V)(0.18)), ((V)(120D)), ((V)(360D)), Arr(Arr(((V)("emit")), ((V)("featherY")), ((V)("body")), ((V)(3D))))));
InvokeC(Invoke(t_872, "osc", ((V)(1000D)), ((V)(6D)), Lit(ref _sh[374], _ln[374], ((V)((-26D))), ((V)(6D))), Lit(ref _sh[375], _ln[375], ((V)(6D)), ((V)((-26D)))), ((V)("io"))), "to", ref _mc874[413], ((V)(160D)), Lit(ref _sh[373], _ln[373], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(chirp_36, V.Undef, t_872);
return InvokeC(InvokeC(t_872, "rest", ref _mc874[414], ((V)(300D))), "loop", ref _mc874[415], Lit(ref _sh[376], _ln[376], ((V)(0.7))));
return default;
}, 0, "", true), V.Undef), ((V)("Crest Shake Boogie")), ((V)("Bobs her head to the beat with her crest flicking up, opens her wings in a heart and sways, side-steps right and left, a flutter hop with a spin, and shakes her crest from side to side."))), Arr(Call(Fn((V _arrowThis883, int _argc877, V _a879, V _a880, V _a881, V _a882, V[] _rest878) => {
MC[] _mc886 = _mc;
V t_884 = default;
double B_885 = 0;
t_884 = Call(TL_17, V.Undef, Lit(ref _sh[377], _ln[377], ((V)(0.8)), ((V)(0.4))));
B_885 = 360D;
InvokeC(t_884, "e", ref _mc886[416], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_887 = 0;
i_887 = 0D;
while (true) {
if (!((i_887 < 8D))) break;
InvokeC(InvokeC(t_884, "to", ref _mc886[417], ((V)((B_885 * 0.35))), Lit(ref _sh[379], _ln[379], ((V)((-0.18))), ((V)(0.04)), ((V)((NumTruthy((i_887 % 2D)) ? 3D : (-3D))))), ((V)("o"))), "to", ref _mc886[418], ((V)((B_885 * 0.65))), Lit(ref _sh[378], _ln[378], ((V)(0.05)), ((V)(0D))), ((V)("io")));
i_887++;
}
}
InvokeC(t_884, "to", ref _mc886[419], ((V)(150D)), Lit(ref _sh[380], _ln[380], ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_889 = 0;
i_889 = 0D;
while (true) {
if (!((i_889 < 4D))) break;
V k_891 = default;
V j_892 = default;
k_891 = ((V)((NumTruthy((i_889 % 2D)) ? "armL" : "armR")));
j_892 = ((V)((NumTruthy((i_889 % 2D)) ? "armR" : "armL")));
InvokeC(InvokeC(t_884, "to", ref _mc886[420], ((V)(140D)), NewObj(3).PutK(k_891, ((V)(110D))).PutK(j_892, ((V)(10D))).Put("htilt", ((V)((NumTruthy((i_889 % 2D)) ? (-6D) : 6D)))).V, ((V)("o"))), "to", ref _mc886[421], ((V)(180D)), NewObj(1).PutK(k_891, ((V)(30D))).V, ((V)("io")));
if (NumTruthy((i_889 % 2D))) {
InvokeC(t_884, "e", ref _mc886[422], ((V)("emit")), ((V)("note")), ((V)("head")));
}
i_889++;
}
}
InvokeC(t_884, "to", ref _mc886[423], ((V)(150D)), Lit(ref _sh[381], _ln[381], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(jump_23, V.Undef, t_884, Lit(ref _sh[384], _ln[384], ((V)(6D)), ((V)(110D)), ((V)(160D)), ((V)(0.12)), ((V)(80D)), ((V)(3D)), Lit(ref _sh[382], _ln[382], ((V)(5D))), Lit(ref _sh[383], _ln[383], ((V)(0D)))));
Call(jump_23, V.Undef, t_884, Lit(ref _sh[387], _ln[387], ((V)(6D)), ((V)(110D)), ((V)(160D)), ((V)(0.12)), ((V)(80D)), ((V)((-3D))), Lit(ref _sh[385], _ln[385], ((V)((-5D)))), Lit(ref _sh[386], _ln[386], ((V)(0D)))));
Call(jump_23, V.Undef, t_884, Lit(ref _sh[388], _ln[388], ((V)(5D)), ((V)(110D)), ((V)(150D)), ((V)(0.1)), ((V)(60D)), ((V)(0D))));
Call(flutter_42, V.Undef, t_884, ((V)(12D)), ((V)(900D)), ((V)(6D)), Lit(ref _sh[389], _ln[389], ((V)(360D))));
InvokeC(InvokeC(t_884, "to", ref _mc886[424], ((V)(1D)), Lit(ref _sh[390], _ln[390], ((V)(0D))), ((V)("l"))), "e", ref _mc886[425], ((V)("emit")), ((V)("featherG")), ((V)("body")), ((V)(3D)));
Invoke(InvokeC(t_884, "e", ref _mc886[426], ((V)("emit")), ((V)("note")), ((V)("head"))), "osc", ((V)(900D)), ((V)(6D)), Lit(ref _sh[391], _ln[391], ((V)(0.45)), ((V)(0.6)), ((V)(0.06))), Lit(ref _sh[392], _ln[392], ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("o")));
Call(bob_33, V.Undef, t_884, ((V)(3D)), ((V)(220D)), ((V)(0.18)));
return InvokeC(InvokeC(t_884, "rest", ref _mc886[427], ((V)(250D))), "loop", ref _mc886[428], Lit(ref _sh[393], _ln[393], ((V)(0.7))));
return default;
}, 0, "", true), V.Undef), ((V)("Birdie Bop")), ((V)("Bops his head super fast to the beat, flaps one wing then the other, hops right, left and home, flutters up with a spin, then chatters and bobs."))), Arr(Call(Fn((V _arrowThis899, int _argc893, V _a895, V _a896, V _a897, V _a898, V[] _rest894) => {
MC[] _mc901 = _mc;
V t_900 = default;
t_900 = Call(TL_17, V.Undef, Lit(ref _sh[394], _ln[394], ((V)(0.8))));
InvokeC(t_900, "e", ref _mc901[429], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_902 = 0;
i_902 = 0D;
while (true) {
if (!((i_902 < 4D))) break;
Call(jump_23, V.Undef, t_900, Lit(ref _sh[397], _ln[397], ((V)(5D)), ((V)(110D)), ((V)(150D)), ((V)(0.12)), ((V)(15D)), GetIdx(Arr(((V)(2D)), ((V)(0D)), ((V)((-2D))), ((V)(0D))), i_902), Lit(ref _sh[395], _ln[395], ((V)(20D)), ((V)(20D))), Lit(ref _sh[396], _ln[396], ((V)(0D)), ((V)(0D)))));
i_902++;
}
}
Call(binky_45, V.Undef, t_900, ((V)(1D)), ((V)(13D)));
Call(binky_45, V.Undef, t_900, ((V)((-1D))), ((V)(14D)));
InvokeC(t_900, "e", ref _mc901[430], ((V)("emit")), ((V)("note")), ((V)("head")));
Call(twitch_41, V.Undef, t_900, ((V)(3D)));
InvokeC(InvokeC(InvokeC(t_900, "to", ref _mc901[431], ((V)(320D)), Lit(ref _sh[398], _ln[398], ((V)(26D)), ((V)(0.22)), ((V)((-1D))), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)((-10D))), ((V)(26D))), ((V)("io"))), "e", ref _mc901[432], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc901[433], ((V)(900D)));
InvokeC(InvokeC(t_900, "to", ref _mc901[434], ((V)(200D)), Lit(ref _sh[400], _ln[400], ((V)(8D)), ((V)(0.06)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "to", ref _mc901[435], ((V)(200D)), Lit(ref _sh[399], _ln[399], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(headShake_60, V.Undef, t_900, ((V)(0.8)));
Call(jump_23, V.Undef, t_900, Lit(ref _sh[403], _ln[403], ((V)(15D)), ((V)(170D)), ((V)(270D)), ((V)(0.2)), ((V)(30D)), ((V)(360D)), Lit(ref _sh[401], _ln[401], ((V)(30D)), ((V)(30D))), Lit(ref _sh[402], _ln[402], ((V)(0D)), ((V)(0D)))));
return InvokeC(InvokeC(t_900, "rest", ref _mc901[436], ((V)(300D))), "loop", ref _mc901[437], Lit(ref _sh[404], _ln[404], ((V)(0.7))));
return default;
}, 0, "", true), V.Undef), ((V)("Bunny Hop")), ((V)("Little bunny hops forward and back, two twisting binkies, a nose twitch, the happy bunny flop onto her side, back up with an ear shake, and a big spinning binky."))), Arr(Call(Fn((V _arrowThis910, int _argc904, V _a906, V _a907, V _a908, V _a909, V[] _rest905) => {
MC[] _mc912 = _mc;
V t_911 = default;
t_911 = Call(TL_17, V.Undef, Lit(ref _sh[405], _ln[405], ((V)(1D)), ((V)((-2.5))), ((V)(0.1)), ((V)(0.8))));
Call(flopIn_53, V.Undef, t_911);
Call(rolls_54, V.Undef, t_911, ((V)(Round((10000D / 170D)))), ((V)(170D)), ((V)(1D)));
Call(rollUp_55, V.Undef, InvokeC(t_911, "wait", ref _mc912[438], ((V)(260D))));
Call(dustOff_57, V.Undef, t_911, ((V)(520D)));
Call(shake_25, V.Undef, t_911, Lit(ref _sh[406], _ln[406], ((V)(85D)), Arr(((V)(0.6)), ((V)(1D)), ((V)(0.85)), ((V)(0.5)), ((V)(0.25))), ((V)(0.3)), ((V)(5D)), ((V)(12D)), ((V)(0.1)), ((V)(0.6)), ((V)(30D))));
InvokeC(InvokeC(InvokeC(t_911, "e", ref _mc912[439], ((V)("emit")), ((V)("poof")), ((V)("head")), ((V)(2D))), "e", ref _mc912[440], ((V)("emit")), ((V)("poof")), ((V)("sideL")), ((V)(1D))), "e", ref _mc912[441], ((V)("emit")), ((V)("poof")), ((V)("sideR")), ((V)(1D)));
Call(jump_23, V.Undef, t_911, Lit(ref _sh[407], _ln[407], ((V)(7D)), ((V)(130D)), ((V)(200D)), ((V)(0.12)), ((V)(45D)), Arr(Arr(((V)("emit")), ((V)("dustbath")), Arr(((V)(36D)), ((V)(83D))), ((V)(2D))), Arr(((V)("emit")), ((V)("dustbath")), Arr(((V)(64D)), ((V)(83D))), ((V)(2D))), Arr(((V)("emit")), ((V)("note")), ((V)("head")), ((V)(1D))))));
InvokeC(t_911, "to", ref _mc912[442], ((V)(220D)), Lit(ref _sh[408], _ln[408], ((V)((-2.5))), ((V)(0.1))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_911, "to", ref _mc912[443], ((V)(200D)), Lit(ref _sh[410], _ln[410], ((V)(1D)), ((V)(1D)), ((V)(0.3))), ((V)("io"))), "wait", ref _mc912[444], ((V)(350D))), "to", ref _mc912[445], ((V)(200D)), Lit(ref _sh[409], _ln[409], ((V)(0D)), ((V)(0D)), ((V)(0.8))), ((V)("io")));
return InvokeC(InvokeC(t_911, "rest", ref _mc912[446], ((V)(200D))), "loop", ref _mc912[447], Lit(ref _sh[411], _ln[411], ((V)(0.3)), ((V)(0.45))));
return default;
}, 0, "", true), V.Undef), ((V)("Dust Bath Roll")), ((V)("A big wooden tub of dust stays out the whole dance: she flops right over onto her side in it and rolls - over onto her back with her feet in the air and back over onto her other side, left and right really fast, non stop for 10 seconds, a cloud of dust rising over the tub; then she rolls back up, shakes the dust off, does a happy hop and flops straight back down to go again - over and over until you stop her."))), Arr(Call(Fn((V _arrowThis919, int _argc913, V _a915, V _a916, V _a917, V _a918, V[] _rest914) => {
MC[] _mc922 = _mc;
IC[] _ic923 = _ic;
V t_920 = default;
V H_921 = default;
t_920 = Call(TL_17, V.Undef, Lit(ref _sh[412], _ln[412], ((V)(0.8))));
H_921 = Call(both_20, V.Undef, ((V)(4D)), ((V)((-10D))));
InvokeC(InvokeC(t_920, "e", ref _mc922[448], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc922[449], ((V)(220D)), Call(o_21, V.Undef, H_921, Lit(ref _sh[413], _ln[413], ((V)(20D)), ((V)(20D)))), ((V)("io")));
Call(stepTo_43, V.Undef, t_920, Arr(((V)(1.5)), ((V)(3D)), ((V)(1.5)), ((V)(0D)), ((V)((-1.5))), ((V)((-3D))), ((V)((-1.5))), ((V)(0D))), ((V)(240D)), ((V)(2D)), Lit(ref _sh[414], _ln[414], ((V)(0D))));
InvokeC(Invoke(t_920, "osc", ((V)(700D)), ((V)(4D)), Lit(ref _sh[416], _ln[416], ((V)(30D)), ((V)(0.6))), Lit(ref _sh[417], _ln[417], ((V)((-30D))), ((V)((-0.6)))), ((V)("io"))), "to", ref _mc922[450], ((V)(120D)), Lit(ref _sh[415], _ln[415], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(squeak_38, V.Undef, t_920);
InvokeC(t_920, "e", ref _mc922[451], ((V)("emit")), ((V)("note")), ((V)("head")));
InvokeC(InvokeC(t_920, "to", ref _mc922[452], ((V)(900D)), Lit(ref _sh[419], _ln[419], ((V)(360D))), ((V)("io"))), "to", ref _mc922[453], ((V)(1D)), Lit(ref _sh[418], _ln[418], ((V)(0D))), ((V)("l")));
Call(para_32, V.Undef, t_920, ((V)((ToNum(GetC(t_920, "t", ref _ic923[35])) - 900D))), Fn((V _arrowThis931, int _argc924, V u_930, V _a927, V _a928, V _a929, V[] _rest925) => {
return Call(steps_27, V.Undef, u_930, ((V)(900D)), ((V)(4D)), ((V)(2D)));
}, 1, "", true));
InvokeC(t_920, "to", ref _mc922[454], ((V)(220D)), Call(o_21, V.Undef, NOHANDS_22, Lit(ref _sh[420], _ln[420], ((V)(0D)), ((V)(0D)), ((V)((-0.06))), ((V)(1.2)))), ((V)("o")));
{
double i_932 = 0;
i_932 = 0D;
while (true) {
if (!((i_932 < 3D))) break;
InvokeC(InvokeC(t_920, "to", ref _mc922[455], ((V)(90D)), Call(both_20, V.Undef, ((V)(2D)), ((V)((-6D)))), ((V)("o"))), "to", ref _mc922[456], ((V)(110D)), Call(both_20, V.Undef, ((V)(6D)), ((V)((-4D)))), ((V)("io")));
i_932++;
}
}
InvokeC(t_920, "to", ref _mc922[457], ((V)(220D)), Call(o_21, V.Undef, H_921, Lit(ref _sh[421], _ln[421], ((V)(0D)), ((V)(0D)))), ((V)("io")));
Call(squeak_38, V.Undef, t_920);
return InvokeC(InvokeC(t_920, "rest", ref _mc922[458], ((V)(250D))), "loop", ref _mc922[459], Lit(ref _sh[422], _ln[422], ((V)(0.7))));
return default;
}, 0, "", true), V.Undef), ((V)("Cheese Shuffle")), ((V)("Paws together, a tiny shuffle to the right and to the left, a tail swish and a squeak, a twirl on the spot, then up on her tiptoes clapping."))), Arr(Call(Fn((V _arrowThis940, int _argc934, V _a936, V _a937, V _a938, V _a939, V[] _rest935) => {
MC[] _mc942 = _mc;
IC[] _ic943 = _ic;
V t_941 = default;
t_941 = Call(TL_17, V.Undef, Lit(ref _sh[423], _ln[423], ((V)(0.8))));
InvokeC(t_941, "e", ref _mc942[460], ((V)("emit")), ((V)("note")), ((V)("head")));
Call(waddle_44, V.Undef, t_941, Arr(((V)(1.5)), ((V)(3D)), ((V)(4.5)), ((V)(3D)), ((V)(1.5)), ((V)(0D)), ((V)((-1.5))), ((V)((-3D))), ((V)((-4.5))), ((V)((-3D))), ((V)((-1.5))), ((V)(0D))), ((V)(280D)));
Call(flap_35, V.Undef, t_941, ((V)(3D)), ((V)(260D)), ((V)(105D)));
InvokeC(t_941, "to", ref _mc942[461], ((V)(150D)), Lit(ref _sh[424], _ln[424], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(quack_37, V.Undef, t_941);
Call(jump_23, V.Undef, t_941, Lit(ref _sh[426], _ln[426], ((V)(11D)), ((V)(170D)), ((V)(250D)), ((V)(0.2)), ((V)(110D)), Lit(ref _sh[425], _ln[425], ((V)(0.3))), Arr(Arr(((V)("emit")), ((V)("splash")), ((V)("body")), ((V)(2D))), Arr(((V)("emit")), ((V)("splash")), ((V)("body")), ((V)(2D))))));
InvokeC(Invoke(InvokeC(t_941, "to", ref _mc942[462], ((V)(200D)), Lit(ref _sh[430], _ln[430], ((V)(1D)), ((V)(1D))), ((V)("io"))), "osc", ((V)(900D)), ((V)(7D)), Lit(ref _sh[428], _ln[428], ((V)(34D)), ((V)(0.8)), ((V)(3D))), Lit(ref _sh[429], _ln[429], ((V)((-34D))), ((V)((-0.8))), ((V)((-3D)))), ((V)("io"))), "to", ref _mc942[463], ((V)(150D)), Lit(ref _sh[427], _ln[427], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_941, "to", ref _mc942[464], ((V)(900D)), Lit(ref _sh[432], _ln[432], ((V)(360D))), ((V)("io"))), "to", ref _mc942[465], ((V)(1D)), Lit(ref _sh[431], _ln[431], ((V)(0D))), ((V)("l")));
Call(para_32, V.Undef, t_941, ((V)((ToNum(GetC(t_941, "t", ref _ic943[36])) - 900D))), Fn((V _arrowThis951, int _argc944, V u_950, V _a947, V _a948, V _a949, V[] _rest945) => {
return Call(steps_27, V.Undef, u_950, ((V)(900D)), ((V)(4D)), ((V)(2D)));
}, 1, "", true));
Call(quack_37, V.Undef, t_941);
Call(quack_37, V.Undef, t_941);
InvokeC(t_941, "to", ref _mc942[466], ((V)(150D)), Lit(ref _sh[433], _ln[433], ((V)(0D))), ((V)("io")));
return InvokeC(InvokeC(t_941, "rest", ref _mc942[467], ((V)(250D))), "loop", ref _mc942[468], Lit(ref _sh[434], _ln[434], ((V)(0.7))));
return default;
}, 0, "", true), V.Undef), ((V)("Puddle Splash")), ((V)("Waddles right and left, flaps her wings and quacks, jumps into a puddle with a big splash, wiggles her tail feathers, a spin and two quacks."))), Arr(Call(Fn((V _arrowThis958, int _argc952, V _a954, V _a955, V _a956, V _a957, V[] _rest953) => {
MC[] _mc960 = _mc;
IC[] _ic963 = _ic;
V t_959 = default;
t_959 = Call(TL_17, V.Undef, Lit(ref _sh[435], _ln[435], ((V)(0.8)), ((V)(0.5)), ((V)(0.2))));
InvokeC(t_959, "e", ref _mc960[469], ((V)("emit")), ((V)("note")), ((V)("head")));
Call(swing_26, V.Undef, t_959, ((V)(1600D)), ((V)(7D)), Lit(ref _sh[436], _ln[436], ((V)(1.6)), ((V)(5D)), ((V)(42D)), ((V)(2D))));
Call(snort_39, V.Undef, t_959, ((V)(2D)));
InvokeC(Invoke(InvokeC(t_959, "to", ref _mc960[470], ((V)(260D)), Lit(ref _sh[440], _ln[440], ((V)((-0.25))), ((V)(0.12)), ((V)((-0.6))), ((V)((-20D))), ((V)((-20D))), ((V)(30D))), ((V)("io"))), "osc", ((V)(700D)), ((V)(4D)), Lit(ref _sh[438], _ln[438], ((V)((-40D)))), Lit(ref _sh[439], _ln[439], ((V)(40D))), ((V)("io"))), "to", ref _mc960[471], ((V)(240D)), Lit(ref _sh[437], _ln[437], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
{
double i_961 = 0;
i_961 = 0D;
while (true) {
if (!((i_961 < 2D))) break;
InvokeC(t_959, "e", ref _mc960[472], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(2D)));
InvokeC(InvokeC(t_959, "to", ref _mc960[473], ((V)(700D)), Lit(ref _sh[442], _ln[442], ((V)(360D)), ((V)(6D))), ((V)("io"))), "to", ref _mc960[474], ((V)(1D)), Lit(ref _sh[441], _ln[441], ((V)(0D))), ((V)("l")));
Call(para_32, V.Undef, t_959, ((V)((ToNum(GetC(t_959, "t", ref _ic963[37])) - 700D))), Fn((V _arrowThis971, int _argc964, V u_970, V _a967, V _a968, V _a969, V[] _rest965) => {
return Call(steps_27, V.Undef, u_970, ((V)(700D)), ((V)(4D)), ((V)(2.5)));
}, 1, "", true));
i_961++;
}
}
InvokeC(t_959, "to", ref _mc960[475], ((V)(150D)), Lit(ref _sh[443], _ln[443], ((V)(0D))), ((V)("io")));
Call(snort_39, V.Undef, t_959, ((V)(2D)));
Call(jump_23, V.Undef, t_959, Lit(ref _sh[444], _ln[444], ((V)(7D)), ((V)(150D)), ((V)(190D)), ((V)(0.16)), ((V)(40D))));
InvokeC(t_959, "e", ref _mc960[476], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
return InvokeC(InvokeC(t_959, "rest", ref _mc960[477], ((V)(300D))), "loop", ref _mc960[478], Lit(ref _sh[445], _ln[445], ((V)(0.7))));
return default;
}, 0, "", true), V.Undef), ((V)("Pug Wiggle")), ((V)("A big butt wiggle with his curly tail going, two snorts, a play bow, two rounds of zoomies spinning on the spot, more snorts and a happy hop - tongue out the whole time."))), Arr(Call(Fn((V _arrowThis978, int _argc972, V _a974, V _a975, V _a976, V _a977, V[] _rest973) => {
MC[] _mc980 = _mc;
IC[] _ic984 = _ic;
V t_979 = default;
t_979 = Call(TL_17, V.Undef, Lit(ref _sh[446], _ln[446], ((V)(0.9)), ((V)(0.6)), ((V)(0.25))));
InvokeC(t_979, "e", ref _mc980[479], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_981 = 0;
i_981 = 0D;
while (true) {
if (!((i_981 < 6D))) break;
double d_983 = 0;
d_983 = (NumTruthy((i_981 % 2D)) ? (-1D) : 1D);
Call(jump_23, V.Undef, t_979, Lit(ref _sh[449], _ln[449], ((V)(7D)), ((V)(70D)), ((V)(150D)), ((V)(0.1)), ((V)(50D)), GetIdx(Arr(((V)(4D)), ((V)((-4D))), ((V)(5D)), ((V)((-5D))), ((V)(2D)), ((V)(0D))), i_981), Lit(ref _sh[447], _ln[447], ((V)((d_983 * 12D))), ((V)((-3D))), ((V)((d_983 * 30D)))), Lit(ref _sh[448], _ln[448], ((V)(0D)), ((V)(0D)), ((V)(0D)))));
i_981++;
}
}
Call(dook_40, V.Undef, t_979, ((V)(3D)));
InvokeC(InvokeC(t_979, "to", ref _mc980[480], ((V)(200D)), Lit(ref _sh[451], _ln[451], ((V)((-0.12))), ((V)(1D)), ((V)((-4D)))), ((V)("o"))), "to", ref _mc980[481], ((V)(260D)), Lit(ref _sh[450], _ln[450], ((V)(0.08)), ((V)(0D)), ((V)(0D))), ((V)("i")));
Call(jump_23, V.Undef, t_979, Lit(ref _sh[455], _ln[455], ((V)(9D)), ((V)(70D)), ((V)(170D)), ((V)(0.12)), ((V)(50D)), ((V)(6D)), Lit(ref _sh[452], _ln[452], ((V)(18D))), Lit(ref _sh[453], _ln[453], ((V)(26D))), Lit(ref _sh[454], _ln[454], ((V)(0.2)))));
InvokeC(InvokeC(InvokeC(t_979, "to", ref _mc980[482], ((V)(120D)), Lit(ref _sh[457], _ln[457], ((V)(6D)), ((V)(30D)), ((V)(1D)), ((V)(0D))), ((V)("o"))), "wait", ref _mc980[483], ((V)(500D))), "to", ref _mc980[484], ((V)(260D)), Lit(ref _sh[456], _ln[456], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(headShake_60, V.Undef, t_979, ((V)(0.8)));
InvokeC(t_979, "to", ref _mc980[485], ((V)(500D)), Lit(ref _sh[458], _ln[458], ((V)(0D))), ((V)("io")));
Call(para_32, V.Undef, t_979, ((V)((ToNum(GetC(t_979, "t", ref _ic984[38])) - 500D))), Fn((V _arrowThis992, int _argc985, V u_991, V _a988, V _a989, V _a990, V[] _rest986) => {
return Call(steps_27, V.Undef, u_991, ((V)(500D)), ((V)(2D)), ((V)(2.5)));
}, 1, "", true));
Call(jump_23, V.Undef, t_979, Lit(ref _sh[459], _ln[459], ((V)(12D)), ((V)(120D)), ((V)(230D)), ((V)(0.18)), ((V)(60D)), ((V)(360D))));
Call(dook_40, V.Undef, t_979, ((V)(3D)));
InvokeC(t_979, "to", ref _mc980[486], ((V)(150D)), Lit(ref _sh[460], _ln[460], ((V)(0.25))), ((V)("io")));
return InvokeC(InvokeC(t_979, "rest", ref _mc980[487], ((V)(250D))), "loop", ref _mc980[488], Lit(ref _sh[461], _ln[461], ((V)(0.7))));
return default;
}, 0, "", true), V.Undef), ((V)("Weasel War Dance")), ((V)("Frantic sideways war-dance hops with his back arched and mouth open, dook dook dook, bonks into an invisible wall and flops over, gets up, shakes it off, then a spinning hop and more dooks."))), Arr(Call(Fn((V _arrowThis999, int _argc993, V _a995, V _a996, V _a997, V _a998, V[] _rest994) => {
MC[] _mc1002 = _mc;
IC[] _ic1006 = _ic;
V t_1000 = default;
double B_1001 = 0;
t_1000 = Call(TL_17, V.Undef, Lit(ref _sh[462], _ln[462], ((V)(0.9)), ((V)(0.4))));
B_1001 = 600D;
InvokeC(t_1000, "e", ref _mc1002[489], ((V)("emit")), ((V)("note")), ((V)("head")));
{
double i_1003 = 0;
i_1003 = 0D;
while (true) {
if (!((i_1003 < 4D))) break;
V f_1005 = default;
f_1005 = ((V)((NumTruthy((i_1003 % 2D)) ? "footL" : "footR")));
InvokeC(InvokeC(t_1000, "to", ref _mc1002[490], ((V)((B_1001 * 0.35))), NewObj(3).PutK(f_1005, ((V)(2.6))).Put("tilt", ((V)((NumTruthy((i_1003 % 2D)) ? (-3D) : 3D)))).Put("wag", ((V)((NumTruthy((i_1003 % 2D)) ? (-24D) : 24D)))).V, ((V)("o"))), "to", ref _mc1002[491], ((V)((B_1001 * 0.65))), NewObj(2).PutK(f_1005, ((V)(0D))).Put("tilt", ((V)(0D))).V, ((V)("i")));
i_1003++;
}
}
Call(swing_26, V.Undef, t_1000, ((V)(2000D)), ((V)(3D)), Lit(ref _sh[463], _ln[463], ((V)(1.5)), ((V)(4D)), ((V)(34D)), ((V)((-3D)))));
Call(bob_33, V.Undef, t_1000, ((V)(2D)), ((V)(500D)), ((V)(0.1)));
InvokeC(Invoke(InvokeC(t_1000, "e", ref _mc1002[492], ((V)("emit")), ((V)("note")), ((V)("head"))), "osc", ((V)(800D)), ((V)(10D)), Lit(ref _sh[465], _ln[465], ((V)(12D))), Lit(ref _sh[466], _ln[466], ((V)((-12D)))), ((V)("l"))), "to", ref _mc1002[493], ((V)(150D)), Lit(ref _sh[464], _ln[464], ((V)(0D))), ((V)("io")));
Call(eyeLick_59, V.Undef, t_1000, ((V)(1D)));
InvokeC(InvokeC(InvokeC(t_1000, "to", ref _mc1002[494], ((V)(220D)), Lit(ref _sh[468], _ln[468], ((V)((-0.06))), ((V)(1.5)), ((V)(0.12))), ((V)("o"))), "wait", ref _mc1002[495], ((V)(300D))), "to", ref _mc1002[496], ((V)(260D)), Lit(ref _sh[467], _ln[467], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(t_1000, "to", ref _mc1002[497], ((V)(1400D)), Lit(ref _sh[470], _ln[470], ((V)(360D))), ((V)("io"))), "to", ref _mc1002[498], ((V)(1D)), Lit(ref _sh[469], _ln[469], ((V)(0D))), ((V)("l")));
Call(para_32, V.Undef, t_1000, ((V)((ToNum(GetC(t_1000, "t", ref _ic1006[39])) - 1400D))), Fn((V _arrowThis1014, int _argc1007, V u_1013, V _a1010, V _a1011, V _a1012, V[] _rest1008) => {
return Call(steps_27, V.Undef, u_1013, ((V)(1400D)), ((V)(4D)), ((V)(2D)));
}, 1, "", true));
Call(slowBlink_47, V.Undef, t_1000);
return InvokeC(InvokeC(t_1000, "rest", ref _mc1002[499], ((V)(300D))), "loop", ref _mc1002[500], Lit(ref _sh[471], _ln[471], ((V)(0.7))));
return default;
}, 0, "", true), V.Undef), ((V)("Sticky Toe Tap")), ((V)("Taps his sticky toes left and right, sways slowly with his tail swishing, two chill nods, rattles his tail, licks his eye, stands up proud and does a slow turn on the spot."))));
InvokeC(KEYS_8, "forEach", ref _mc91[501], Fn((V _arrowThis1022, int _argc1015, V k_1021, V _a1018, V _a1019, V _a1020, V[] _rest1016) => {
IC[] _ic1023 = _ic;
SetC(GetK(MOVES_62, k_1021), "dance", GetK(DANCES_63, k_1021), ref _ic1023[40]);
return default;
}, 1, "", true));
Call(install_30, V.Undef, MOVES_62, CARDS_61);
return default;
}, 0, "boot", false)), V.Undef);
Call(Named(boot_1076 => Fn((V _self1024, int _argc1025, V _a1027, V _a1028, V _a1029, V _a1030, V[] _rest1026) => {
IC[] _ic1075 = _ic;
V R_1031 = default;
V S_1032 = default;
V o_1033 = default;
V jump_1034 = default;
V shake_1035 = default;
V jelly_1036 = default;
V popcorn_1037 = default;
V both_1038 = default;
V hand_1039 = default;
V NOHANDS_1040 = default;
V see_1041 = default;
V unsee_1042 = default;
V giggle_1043 = default;
V hmph_1044 = default;
V sneeze_1045 = default;
V sniff_1046 = default;
V lick_1047 = default;
V para_1048 = default;
V leanIn_1049 = default;
V swat_1050 = default;
V pawShake_1051 = default;
V headShake_1052 = default;
V snort_1053 = default;
V freeze_1054 = default;
V curl_1055 = default;
V blushy_1056 = default;
V happy_1057 = default;
V pat_1058 = default;
V smooth_1059 = default;
V rub_1060 = default;
V build_1061 = default;
V chirp_1062 = default;
V quack_1063 = default;
V squeak_1064 = default;
V dook_1065 = default;
V twitch_1066 = default;
V peck_1067 = default;
V crest_1068 = default;
V flap_1069 = default;
V wagT_1070 = default;
V eyeLick_1071 = default;
V BODY_1072 = default;
V RE_1073 = default;
V TXT_1074 = default;
if (_self1024.IsNullish) _self1024 = GlobalV;
R_1031 = GetC(GV("window", ref _ic1075[41]), "RiveRig", ref _ic1075[42]);
if ((((!(Truthy(R_1031)) || !(Truthy(GetC(R_1031, "POKELIB", ref _ic1075[43])))) || !(Truthy(GetC(R_1031, "pet2V", ref _ic1075[44])))) || !(Truthy(GetC(GetC(R_1031, "STATES", ref _ic1075[45]), "poke_head", ref _ic1075[46]))))) {
Call(GV("setTimeout", ref _ic1075[47]), V.Undef, boot_1076.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_1031, "pet2PokeV", ref _ic1075[48]))) {
return default;
}
SetC(R_1031, "pet2PokeV", ((V)(1D)), ref _ic1075[49]);
{ V _t1077 = GetC(R_1031, "PETLIB", ref _ic1075[50]);
if (_t1077.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1077));
{ V _t1078 = Get(_t1077, "S");
S_1032 = _t1078; }
{ V _t1079 = Get(_t1077, "o");
o_1033 = _t1079; }
{ V _t1080 = Get(_t1077, "jump");
jump_1034 = _t1080; }
{ V _t1081 = Get(_t1077, "shake");
shake_1035 = _t1081; }
{ V _t1082 = Get(_t1077, "jelly");
jelly_1036 = _t1082; }
{ V _t1083 = Get(_t1077, "popcorn");
popcorn_1037 = _t1083; }
{ V _t1084 = Get(_t1077, "both");
both_1038 = _t1084; }
{ V _t1085 = Get(_t1077, "hand");
hand_1039 = _t1085; }
{ V _t1086 = Get(_t1077, "NOHANDS");
NOHANDS_1040 = _t1086; } }
{ V _t1087 = GetC(R_1031, "POKELIB", ref _ic1075[51]);
if (_t1087.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1087));
{ V _t1088 = Get(_t1087, "see");
see_1041 = _t1088; }
{ V _t1089 = Get(_t1087, "unsee");
unsee_1042 = _t1089; }
{ V _t1090 = Get(_t1087, "giggle");
giggle_1043 = _t1090; }
{ V _t1091 = Get(_t1087, "hmph");
hmph_1044 = _t1091; }
{ V _t1092 = Get(_t1087, "sneeze");
sneeze_1045 = _t1092; }
{ V _t1093 = Get(_t1087, "sniff");
sniff_1046 = _t1093; }
{ V _t1094 = Get(_t1087, "lick");
lick_1047 = _t1094; }
{ V _t1095 = Get(_t1087, "para");
para_1048 = _t1095; }
{ V _t1096 = Get(_t1087, "leanIn");
leanIn_1049 = _t1096; }
{ V _t1097 = Get(_t1087, "swat");
swat_1050 = _t1097; }
{ V _t1098 = Get(_t1087, "pawShake");
pawShake_1051 = _t1098; }
{ V _t1099 = Get(_t1087, "headShake");
headShake_1052 = _t1099; }
{ V _t1100 = Get(_t1087, "snort");
snort_1053 = _t1100; }
{ V _t1101 = Get(_t1087, "freeze");
freeze_1054 = _t1101; }
{ V _t1102 = Get(_t1087, "curl");
curl_1055 = _t1102; }
{ V _t1103 = Get(_t1087, "blushy");
blushy_1056 = _t1103; }
{ V _t1104 = Get(_t1087, "happy");
happy_1057 = _t1104; }
{ V _t1105 = Get(_t1087, "pat");
pat_1058 = _t1105; }
{ V _t1106 = Get(_t1087, "smooth");
smooth_1059 = _t1106; }
{ V _t1107 = Get(_t1087, "rub");
rub_1060 = _t1107; }
{ V _t1108 = Get(_t1087, "build");
build_1061 = _t1108; } }
chirp_1062 = Fn((V _arrowThis1117, int _argc1109, V t_1115, V a_1116, V _a1113, V _a1114, V[] _rest1110) => {
MC[] _mc1119 = _mc;
return InvokeC(InvokeC(InvokeC(t_1115, "to", ref _mc1119[502], ((V)(90D)), Lit(ref _sh[474], _ln[474], ((V)((0.5 * ToNum((a_1116 is var _t1118 && Truthy(_t1118) ? _t1118 : ((V)(1D))))))), ((V)(0.6)), ((V)(0.08))), ((V)("o"))), "e", ref _mc1119[503], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc1119[504], ((V)(140D)), Lit(ref _sh[473], _ln[473], ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
}, 2, "", true);
quack_1063 = Fn((V _arrowThis1127, int _argc1120, V t_1126, V _a1123, V _a1124, V _a1125, V[] _rest1121) => {
MC[] _mc1128 = _mc;
return InvokeC(InvokeC(InvokeC(t_1126, "to", ref _mc1128[505], ((V)(90D)), Lit(ref _sh[476], _ln[476], ((V)(0.65)), ((V)(1.1)), ((V)(0.12))), ((V)("o"))), "e", ref _mc1128[506], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc1128[507], ((V)(170D)), Lit(ref _sh[475], _ln[475], ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
}, 1, "", true);
squeak_1064 = Fn((V _arrowThis1136, int _argc1129, V t_1135, V _a1132, V _a1133, V _a1134, V[] _rest1130) => {
MC[] _mc1137 = _mc;
return InvokeC(InvokeC(InvokeC(t_1135, "to", ref _mc1137[508], ((V)(70D)), Lit(ref _sh[478], _ln[478], ((V)(0.4)), ((V)(0.55)), ((V)(0.1))), ((V)("o"))), "e", ref _mc1137[509], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc1137[510], ((V)(140D)), Lit(ref _sh[477], _ln[477], ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
}, 1, "", true);
dook_1065 = Fn((V _arrowThis1146, int _argc1138, V t_1144, V n_1145, V _a1142, V _a1143, V[] _rest1139) => {
MC[] _mc1147 = _mc;
InvokeC(t_1144, "to", ref _mc1147[511], ((V)(120D)), Lit(ref _sh[479], _ln[479], ((V)(0.35)), ((V)(1D)), ((V)(1D))), ((V)("o")));
{
double i_1148 = 0;
i_1148 = 0D;
while (true) {
if (!(Lt(((V)(i_1148)), (n_1145 is var _t1150 && Truthy(_t1150) ? _t1150 : ((V)(3D)))))) break;
InvokeC(InvokeC(t_1144, "to", ref _mc1147[512], ((V)(80D)), Lit(ref _sh[481], _ln[481], ((V)(1.6)), ((V)((-0.05)))), ((V)("o"))), "to", ref _mc1147[513], ((V)(90D)), Lit(ref _sh[480], _ln[480], ((V)(0D)), ((V)(0.04))), ((V)("i")));
i_1148++;
}
}
InvokeC(t_1144, "e", ref _mc1147[514], ((V)("emit")), ((V)("note")), ((V)("head")));
return InvokeC(t_1144, "to", ref _mc1147[515], ((V)(160D)), Lit(ref _sh[482], _ln[482], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "", true);
twitch_1066 = Fn((V _arrowThis1159, int _argc1151, V t_1157, V n_1158, V _a1155, V _a1156, V[] _rest1152) => {
return Invoke(t_1157, "osc", ((V)((ToNum((n_1158 is var _t1160 && Truthy(_t1160) ? _t1160 : ((V)(3D)))) * 150D))), (n_1158 is var _t1161 && Truthy(_t1161) ? _t1161 : ((V)(3D))), Lit(ref _sh[483], _ln[483], ((V)(0.7)), ((V)(0.04))), Lit(ref _sh[484], _ln[484], ((V)(1D)), ((V)(0D))), ((V)("o")));
}, 2, "", true);
peck_1067 = Fn((V _arrowThis1170, int _argc1162, V t_1168, V n_1169, V _a1166, V _a1167, V[] _rest1163) => {
MC[] _mc1174 = _mc;
{
double i_1171 = 0;
i_1171 = 0D;
while (true) {
if (!(Lt(((V)(i_1171)), (n_1169 is var _t1173 && Truthy(_t1173) ? _t1173 : ((V)(2D)))))) break;
InvokeC(InvokeC(t_1168, "to", ref _mc1174[516], ((V)(90D)), Lit(ref _sh[486], _ln[486], ((V)((-0.2))), ((V)(0.04)), ((V)(0.2))), ((V)("o"))), "to", ref _mc1174[517], ((V)(150D)), Lit(ref _sh[485], _ln[485], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
i_1171++;
}
}
return t_1168;
return default;
}, 2, "", true);
crest_1068 = Fn((V _arrowThis1184, int _argc1175, V t_1181, V v_1182, V d_1183, V _a1180, V[] _rest1176) => {
MC[] _mc1186 = _mc;
return InvokeC(t_1181, "to", ref _mc1186[518], (d_1183 is var _t1185 && Truthy(_t1185) ? _t1185 : ((V)(140D))), Lit(ref _sh[487], _ln[487], v_1182, v_1182), ((V)("o")));
}, 3, "", true);
flap_1069 = Fn((V _arrowThis1196, int _argc1187, V t_1193, V n_1194, V A_1195, V _a1192, V[] _rest1188) => {
MC[] _mc1199 = _mc;
{
double i_1197 = 0;
i_1197 = 0D;
while (true) {
if (!(Lt(((V)(i_1197)), n_1194))) break;
InvokeC(InvokeC(t_1193, "to", ref _mc1199[519], ((V)(110D)), Lit(ref _sh[489], _ln[489], A_1195, A_1195), ((V)("o"))), "to", ref _mc1199[520], ((V)(140D)), Lit(ref _sh[488], _ln[488], ((V)((ToNum(A_1195) * 0.25))), ((V)((ToNum(A_1195) * 0.25)))), ((V)("io")));
i_1197++;
}
}
return InvokeC(t_1193, "to", ref _mc1199[521], ((V)(150D)), Lit(ref _sh[490], _ln[490], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 3, "", true);
wagT_1070 = Fn((V _arrowThis1210, int _argc1200, V t_1206, V n_1207, V a_1208, V per_1209, V[] _rest1201) => {
MC[] _mc1214 = _mc;
return InvokeC(Invoke(t_1206, "osc", ((V)((ToNum((per_1209 is var _t1211 && Truthy(_t1211) ? _t1211 : ((V)(160D)))) * ToNum(n_1207)))), n_1207, Lit(ref _sh[492], _ln[492], (a_1208 is var _t1212 && Truthy(_t1212) ? _t1212 : ((V)(30D)))), Lit(ref _sh[493], _ln[493], ((V)((-ToNum((a_1208 is var _t1213 && Truthy(_t1213) ? _t1213 : ((V)(30D)))))))), ((V)("io"))), "to", ref _mc1214[522], ((V)(120D)), Lit(ref _sh[491], _ln[491], ((V)(0D))), ((V)("io")));
}, 4, "", true);
eyeLick_1071 = Fn((V _arrowThis1223, int _argc1215, V t_1221, V s_1222, V _a1219, V _a1220, V[] _rest1216) => {
MC[] _mc1226 = _mc;
IC[] _ic1225 = _ic;
V k_1224 = default;
k_1224 = Call(S_1032, V.Undef, s_1222);
return InvokeC(InvokeC(InvokeC(t_1221, "to", ref _mc1226[523], ((V)(120D)), NewObj(5).Put("tongue", ((V)(1D))).Put("open", ((V)(0.3))).Put("pitch", ((V)(0.18))).Put("htilt", ((V)((ToNum(s_1222) * 8D)))).PutK(GetC(k_1224, "wink", ref _ic1225[54]), ((V)(0.8))).V, ((V)("o"))), "to", ref _mc1226[524], ((V)(160D)), NewObj(2).Put("tongue", ((V)(0.7))).PutK(GetC(k_1224, "wink", ref _ic1225[53]), ((V)(1D))).V, ((V)("io"))), "to", ref _mc1226[525], ((V)(150D)), NewObj(5).Put("tongue", ((V)(0D))).Put("open", ((V)(0D))).Put("pitch", ((V)(0D))).Put("htilt", ((V)(0D))).PutK(GetC(k_1224, "wink", ref _ic1225[52]), ((V)(0D))).V, ((V)("io")));
return default;
}, 2, "", true);
BODY_1072 = Lit(ref _sh[511], _ln[511], Lit(ref _sh[495], _ln[495], ((V)(1.3)), ((V)(1D)), Arr(((V)(44D)), ((V)(12D))), Lit(ref _sh[494], _ln[494], Fn((V _arrowThis1234, int _argc1227, V s_1233, V _a1230, V _a1231, V _a1232, V[] _rest1228) => {
return ((V)((LtN(s_1233, 0D) ? "Crest (left)" : "Crest (right)")));
}, 1, "ear", true), ((V)("wing")), ((V)("Tail feathers")), ((V)("Beak")))), Lit(ref _sh[497], _ln[497], ((V)(0D)), ((V)(1D)), Arr(((V)(30D)), ((V)(30D))), Lit(ref _sh[496], _ln[496], ((V)("head stripes")), ((V)("wing")), ((V)("Tail feathers")), ((V)("Beak")))), Lit(ref _sh[499], _ln[499], ((V)(1.3)), ((V)(1D)), Arr(((V)(39D)), ((V)(13D))), Lit(ref _sh[498], _ln[498], ((V)("long ear")), ((V)("Cotton tail")))), Lit(ref _sh[501], _ln[501], ((V)(1D)), ((V)(1D)), Lit(ref _sh[500], _ln[500], ((V)("Bushy tail")))), Lit(ref _sh[502], _ln[502], ((V)(1.1)), ((V)(1D))), Lit(ref _sh[504], _ln[504], ((V)(0.5)), ((V)(1D)), Arr(((V)(49D)), ((V)(15D))), Lit(ref _sh[503], _ln[503], Fn((V _arrowThis1242, int _argc1235, V s_1241, V _a1238, V _a1239, V _a1240, V[] _rest1236) => {
return ((V)((LtN(s_1241, 0D) ? "Head fluff (left)" : "Head fluff (right)")));
}, 1, "ear", true), ((V)("wing")), ((V)("webbed foot")), ((V)("Bill")), ((V)("Tail")))), Lit(ref _sh[506], _ln[506], ((V)(0.5)), ((V)(1D)), Lit(ref _sh[505], _ln[505], ((V)("Curly tail")), ((V)("Squishy nose")))), Lit(ref _sh[508], _ln[508], ((V)(0.6)), ((V)(1D)), Lit(ref _sh[507], _ln[507], ((V)("Fluffy tail")))), Lit(ref _sh[510], _ln[510], ((V)(0D)), ((V)(1D)), ((V)(1D)), Arr(((V)(24D)), ((V)(40D))), Lit(ref _sh[509], _ln[509], ((V)("head side")), ((V)("sticky toes")), ((V)("Chunky tail")))));
RE_1073 = Lit(ref _sh[625], _ln[625], Lit(ref _sh[524], _ln[524], Fn((V _arrowThis1251, int _argc1243, V t_1249, V s_1250, V _a1247, V _a1248, V[] _rest1244) => {
MC[] _mc1252 = _mc;
Call(crest_1068, V.Undef, t_1249, ((V)((-28D))), ((V)(120D)));
InvokeC(t_1249, "wait", ref _mc1252[526], ((V)(250D)));
Call(see_1041, V.Undef, t_1249, ((V)("head")), ((V)(0D)), ((V)(200D)));
Call(unsee_1042, V.Undef, t_1249);
InvokeC(Invoke(InvokeC(t_1249, "to", ref _mc1252[527], ((V)(260D)), Lit(ref _sh[515], _ln[515], ((V)(0D)), ((V)(0D)), ((V)(0.6)), ((V)(1D))), ((V)("io"))), "osc", ((V)(700D)), ((V)(2D)), Lit(ref _sh[513], _ln[513], ((V)((-0.12)))), Lit(ref _sh[514], _ln[514], ((V)(0D))), ((V)("io"))), "to", ref _mc1252[528], ((V)(200D)), Lit(ref _sh[512], _ln[512], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "head", true), Fn((V _arrowThis1261, int _argc1253, V t_1259, V s_1260, V _a1257, V _a1258, V[] _rest1254) => {
MC[] _mc1264 = _mc;
IC[] _ic1263 = _ic;
V k_1262 = default;
k_1262 = Call(S_1032, V.Undef, s_1260);
InvokeC(InvokeC(InvokeC(t_1259, "to", ref _mc1264[529], ((V)(90D)), NewObj(1).PutK(GetC(k_1262, "ear", ref _ic1263[57]), ((V)((-34D)))).V, ((V)("o"))), "to", ref _mc1264[530], ((V)(200D)), NewObj(1).PutK(GetC(k_1262, "ear", ref _ic1263[56]), ((V)(10D))).V, ((V)("io"))), "to", ref _mc1264[531], ((V)(200D)), NewObj(1).PutK(GetC(k_1262, "ear", ref _ic1263[55]), ((V)(0D))).V, ((V)("io")));
Call(see_1041, V.Undef, t_1259, ((V)("ear")), s_1260, ((V)(200D)));
Call(unsee_1042, V.Undef, t_1259);
Call(chirp_1062, V.Undef, t_1259, ((V)(0.7)));
return default;
}, 2, "ear", true), Fn((V _arrowThis1273, int _argc1265, V t_1271, V s_1272, V _a1269, V _a1270, V[] _rest1266) => {
MC[] _mc1274 = _mc;
InvokeC(t_1271, "to", ref _mc1274[532], ((V)(200D)), Lit(ref _sh[516], _ln[516], ((V)(1D))), ((V)("io")));
Call(peck_1067, V.Undef, t_1271, ((V)(2D)));
InvokeC(t_1271, "to", ref _mc1274[533], ((V)(150D)), Lit(ref _sh[517], _ln[517], ((V)(0D)), ((V)(1D))), ((V)("io")));
Call(chirp_1062, V.Undef, t_1271);
InvokeC(t_1271, "to", ref _mc1274[534], ((V)(200D)), Lit(ref _sh[518], _ln[518], ((V)(0D))), ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis1283, int _argc1275, V t_1281, V s_1282, V _a1279, V _a1280, V[] _rest1276) => {
MC[] _mc1286 = _mc;
IC[] _ic1285 = _ic;
V k_1284 = default;
k_1284 = Call(S_1032, V.Undef, s_1282);
InvokeC(InvokeC(InvokeC(t_1281, "to", ref _mc1286[535], ((V)(200D)), NewObj(3).PutK(GetC(k_1284, "wink", ref _ic1285[59]), ((V)(1D))).Put("earL", ((V)(16D))).Put("earR", ((V)(16D))).V, ((V)("io"))), "wait", ref _mc1286[536], ((V)(250D))), "to", ref _mc1286[537], ((V)(200D)), NewObj(3).PutK(GetC(k_1284, "wink", ref _ic1285[58]), ((V)(0D))).Put("earL", ((V)(0D))).Put("earR", ((V)(0D))).V, ((V)("io")));
Call(headShake_1052, V.Undef, t_1281, ((V)(0.7)));
return default;
}, 2, "eye", true), Fn((V _arrowThis1295, int _argc1287, V t_1293, V s_1294, V _a1291, V _a1292, V[] _rest1288) => {
MC[] _mc1296 = _mc;
Call(leanIn_1049, V.Undef, t_1293, s_1294, Lit(ref _sh[519], _ln[519], ((V)(14D)), ((V)(14D))));
InvokeC(t_1293, "to", ref _mc1296[538], ((V)(200D)), Lit(ref _sh[520], _ln[520], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1305, int _argc1297, V t_1303, V s_1304, V _a1301, V _a1302, V[] _rest1298) => {
MC[] _mc1306 = _mc;
InvokeC(t_1303, "to", ref _mc1306[539], ((V)(150D)), Lit(ref _sh[521], _ln[521], ((V)(0.14)), ((V)(18D)), ((V)(18D))), ((V)("o")));
Call(giggle_1043, V.Undef, t_1303, ((V)(3D)));
InvokeC(t_1303, "to", ref _mc1306[540], ((V)(200D)), Lit(ref _sh[522], _ln[522], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "belly", true), Fn((V _arrowThis1315, int _argc1307, V t_1313, V s_1314, V _a1311, V _a1312, V[] _rest1308) => {
MC[] _mc1318 = _mc;
IC[] _ic1317 = _ic;
V k_1316 = default;
k_1316 = Call(S_1032, V.Undef, s_1314);
InvokeC(InvokeC(InvokeC(t_1313, "to", ref _mc1318[541], ((V)(100D)), NewObj(1).PutK(GetC(k_1316, "arm", ref _ic1317[61]), ((V)(80D))).V, ((V)("o"))), "to", ref _mc1318[542], ((V)(260D)), NewObj(1).PutK(GetC(k_1316, "arm", ref _ic1317[60]), ((V)(20D))).V, ((V)("io"))), "e", ref _mc1318[543], ((V)("emit")), ((V)("featherY")), ((V)("body")), ((V)(1D)));
Call(see_1041, V.Undef, t_1313, ((V)("side")), s_1314, ((V)(200D)));
Call(unsee_1042, V.Undef, t_1313);
InvokeC(t_1313, "to", ref _mc1318[544], ((V)(150D)), NewObj(1).PutK(GetC(k_1316, "arm", ref _ic1317[62]), ((V)(0D))).V, ((V)("io")));
return default;
}, 2, "side", true), Fn((V _arrowThis1327, int _argc1319, V t_1325, V s_1326, V _a1323, V _a1324, V[] _rest1320) => {
MC[] _mc1330 = _mc;
IC[] _ic1329 = _ic;
V k_1328 = default;
k_1328 = Call(S_1032, V.Undef, s_1326);
InvokeC(InvokeC(t_1325, "to", ref _mc1330[545], ((V)(120D)), NewObj(2).PutK(GetC(k_1328, "foot", ref _ic1329[64]), ((V)(3D))).Put("lift", ((V)(1D))).V, ((V)("o"))), "to", ref _mc1330[546], ((V)(200D)), NewObj(2).PutK(GetC(k_1328, "foot", ref _ic1329[63]), ((V)(0D))).Put("lift", ((V)(0D))).V, ((V)("i")));
Call(see_1041, V.Undef, t_1325, ((V)("foot")), s_1326, ((V)(200D)));
Call(unsee_1042, V.Undef, t_1325);
Call(chirp_1062, V.Undef, t_1325, ((V)(0.5)));
return default;
}, 2, "foot", true), Fn((V _arrowThis1339, int _argc1331, V t_1337, V s_1338, V _a1335, V _a1336, V[] _rest1332) => {
MC[] _mc1340 = _mc;
Call(wagT_1070, V.Undef, t_1337, ((V)(3D)), ((V)(24D)));
Call(see_1041, V.Undef, t_1337, ((V)("tail")), ((V)(1D)), ((V)(300D)));
Call(unsee_1042, V.Undef, t_1337);
Call(crest_1068, V.Undef, t_1337, ((V)((-18D))), ((V)(140D)));
InvokeC(t_1337, "to", ref _mc1340[547], ((V)(250D)), Lit(ref _sh[523], _ln[523], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "tail", true)), Lit(ref _sh[534], _ln[534], Fn((V _arrowThis1349, int _argc1341, V t_1347, V s_1348, V _a1345, V _a1346, V[] _rest1342) => {
MC[] _mc1350 = _mc;
InvokeC(InvokeC(t_1347, "to", ref _mc1350[548], ((V)(80D)), Lit(ref _sh[526], _ln[526], ((V)(0.1))), ((V)("o"))), "to", ref _mc1350[549], ((V)(150D)), Lit(ref _sh[525], _ln[525], ((V)(0D))), ((V)("io")));
Call(see_1041, V.Undef, t_1347, ((V)("head")), ((V)(0D)), ((V)(150D)));
Call(unsee_1042, V.Undef, t_1347);
Call(chirp_1062, V.Undef, t_1347);
Call(chirp_1062, V.Undef, t_1347, ((V)(0.6)));
return default;
}, 2, "head", true), Fn((V _arrowThis1359, int _argc1351, V t_1357, V s_1358, V _a1355, V _a1356, V[] _rest1352) => {
Call(see_1041, V.Undef, t_1357, ((V)("ear")), s_1358, ((V)(100D)));
Invoke(t_1357, "osc", ((V)(600D)), ((V)(4D)), Lit(ref _sh[527], _ln[527], ((V)((ToNum(s_1358) * 10D)))), Lit(ref _sh[528], _ln[528], ((V)((ToNum(s_1358) * 4D)))), ((V)("io")));
Call(unsee_1042, V.Undef, t_1357);
Call(chirp_1062, V.Undef, t_1357, ((V)(0.7)));
return default;
}, 2, "ear", true), Fn((V _arrowThis1368, int _argc1360, V t_1366, V s_1367, V _a1364, V _a1365, V[] _rest1361) => {
MC[] _mc1369 = _mc;
InvokeC(t_1366, "to", ref _mc1369[550], ((V)(150D)), Lit(ref _sh[529], _ln[529], ((V)(1D))), ((V)("io")));
Call(peck_1067, V.Undef, t_1366, ((V)(3D)));
InvokeC(t_1366, "to", ref _mc1369[551], ((V)(150D)), Lit(ref _sh[530], _ln[530], ((V)(0D))), ((V)("io")));
InvokeC(t_1366, "e", ref _mc1369[552], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
Call(chirp_1062, V.Undef, t_1366);
return default;
}, 2, "nose", true), Fn((V _arrowThis1378, int _argc1370, V t_1376, V s_1377, V _a1374, V _a1375, V[] _rest1371) => {
MC[] _mc1381 = _mc;
IC[] _ic1380 = _ic;
V k_1379 = default;
k_1379 = Call(S_1032, V.Undef, s_1377);
InvokeC(InvokeC(InvokeC(t_1376, "to", ref _mc1381[553], ((V)(180D)), NewObj(1).PutK(GetC(k_1379, "wink", ref _ic1380[66]), ((V)(1D))).V, ((V)("io"))), "wait", ref _mc1381[554], ((V)(200D))), "to", ref _mc1381[555], ((V)(160D)), NewObj(1).PutK(GetC(k_1379, "wink", ref _ic1380[65]), ((V)(0D))).V, ((V)("io")));
InvokeC(InvokeC(InvokeC(t_1376, "to", ref _mc1381[556], ((V)(70D)), Lit(ref _sh[532], _ln[532], ((V)(((-ToNum(s_1377)) * 0.4)))), ((V)("o"))), "wait", ref _mc1381[557], ((V)(150D))), "to", ref _mc1381[558], ((V)(90D)), Lit(ref _sh[531], _ln[531], ((V)(0D))), ((V)("o")));
Call(chirp_1062, V.Undef, t_1376, ((V)(0.6)));
return default;
}, 2, "eye", true), Fn((V _arrowThis1390, int _argc1382, V t_1388, V s_1389, V _a1386, V _a1387, V[] _rest1383) => {
Call(leanIn_1049, V.Undef, t_1388, s_1389);
return default;
}, 2, "cheek", true), Fn((V _arrowThis1399, int _argc1391, V t_1397, V s_1398, V _a1395, V _a1396, V[] _rest1392) => {
MC[] _mc1400 = _mc;
InvokeC(t_1397, "to", ref _mc1400[559], ((V)(150D)), Lit(ref _sh[533], _ln[533], ((V)(0.12))), ((V)("o")));
Call(giggle_1043, V.Undef, t_1397, ((V)(3D)));
Call(flap_1069, V.Undef, t_1397, ((V)(2D)), ((V)(80D)));
return default;
}, 2, "belly", true), Fn((V _arrowThis1409, int _argc1401, V t_1407, V s_1408, V _a1405, V _a1406, V[] _rest1402) => {
MC[] _mc1412 = _mc;
IC[] _ic1411 = _ic;
V k_1410 = default;
k_1410 = Call(S_1032, V.Undef, s_1408);
InvokeC(InvokeC(InvokeC(t_1407, "to", ref _mc1412[560], ((V)(100D)), NewObj(1).PutK(GetC(k_1410, "arm", ref _ic1411[68]), ((V)(90D))).V, ((V)("o"))), "to", ref _mc1412[561], ((V)(220D)), NewObj(1).PutK(GetC(k_1410, "arm", ref _ic1411[67]), ((V)(15D))).V, ((V)("io"))), "e", ref _mc1412[562], ((V)("emit")), ((V)("featherG")), ((V)("body")), ((V)(1D)));
Call(see_1041, V.Undef, t_1407, ((V)("side")), s_1408, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1407);
InvokeC(t_1407, "to", ref _mc1412[563], ((V)(120D)), NewObj(1).PutK(GetC(k_1410, "arm", ref _ic1411[69]), ((V)(0D))).V, ((V)("io")));
return default;
}, 2, "side", true), Fn((V _arrowThis1421, int _argc1413, V t_1419, V s_1420, V _a1417, V _a1418, V[] _rest1414) => {
MC[] _mc1424 = _mc;
IC[] _ic1423 = _ic;
V k_1422 = default;
k_1422 = Call(S_1032, V.Undef, s_1420);
InvokeC(InvokeC(t_1419, "to", ref _mc1424[564], ((V)(100D)), NewObj(2).PutK(GetC(k_1422, "foot", ref _ic1423[71]), ((V)(3D))).Put("lift", ((V)(1D))).V, ((V)("o"))), "to", ref _mc1424[565], ((V)(150D)), NewObj(2).PutK(GetC(k_1422, "foot", ref _ic1423[70]), ((V)(0D))).Put("lift", ((V)(0D))).V, ((V)("i")));
Call(see_1041, V.Undef, t_1419, ((V)("foot")), s_1420, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1419);
Call(chirp_1062, V.Undef, t_1419, ((V)(0.5)));
return default;
}, 2, "foot", true), Fn((V _arrowThis1433, int _argc1425, V t_1431, V s_1432, V _a1429, V _a1430, V[] _rest1426) => {
Call(wagT_1070, V.Undef, t_1431, ((V)(4D)), ((V)(24D)), ((V)(120D)));
Call(see_1041, V.Undef, t_1431, ((V)("tail")), ((V)(1D)), ((V)(200D)));
Call(unsee_1042, V.Undef, t_1431);
Call(chirp_1062, V.Undef, t_1431);
return default;
}, 2, "tail", true)), Lit(ref _sh[546], _ln[546], Fn((V _arrowThis1442, int _argc1434, V t_1440, V s_1441, V _a1438, V _a1439, V[] _rest1435) => {
MC[] _mc1443 = _mc;
InvokeC(InvokeC(InvokeC(t_1440, "to", ref _mc1443[566], ((V)(260D)), Lit(ref _sh[536], _ln[536], ((V)(0.9)), ((V)(1D)), ((V)(1D)), ((V)(16D)), ((V)(16D)), ((V)((-0.12))), ((V)(0.06))), ((V)("io"))), "wait", ref _mc1443[567], ((V)(500D))), "to", ref _mc1443[568], ((V)(260D)), Lit(ref _sh[535], _ln[535], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(twitch_1066, V.Undef, t_1440, ((V)(3D)));
return default;
}, 2, "head", true), Fn((V _arrowThis1452, int _argc1444, V t_1450, V s_1451, V _a1448, V _a1449, V[] _rest1445) => {
MC[] _mc1455 = _mc;
IC[] _ic1454 = _ic;
V k_1453 = default;
k_1453 = Call(S_1032, V.Undef, s_1451);
InvokeC(InvokeC(InvokeC(t_1450, "to", ref _mc1455[569], ((V)(260D)), NewObj(1).PutK(GetC(k_1453, "ear", ref _ic1454[73]), ((V)(24D))).V, ((V)("io"))), "wait", ref _mc1455[570], ((V)(150D))), "to", ref _mc1455[571], ((V)(300D)), NewObj(1).PutK(GetC(k_1453, "ear", ref _ic1454[72]), ((V)(0D))).V, ((V)("io")));
Call(see_1041, V.Undef, t_1450, ((V)("ear")), s_1451, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1450);
Call(headShake_1052, V.Undef, t_1450, ((V)(0.7)));
return default;
}, 2, "ear", true), Fn((V _arrowThis1464, int _argc1456, V t_1462, V s_1463, V _a1460, V _a1461, V[] _rest1457) => {
MC[] _mc1465 = _mc;
InvokeC(t_1462, "to", ref _mc1465[572], ((V)(150D)), Lit(ref _sh[537], _ln[537], ((V)(1D))), ((V)("io")));
Call(twitch_1066, V.Undef, t_1462, ((V)(6D)));
InvokeC(t_1462, "to", ref _mc1465[573], ((V)(150D)), Lit(ref _sh[538], _ln[538], ((V)(0D))), ((V)("io")));
Call(lick_1047, V.Undef, t_1462, ((V)(1D)));
InvokeC(t_1462, "e", ref _mc1465[574], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
return default;
}, 2, "nose", true), Fn((V _arrowThis1474, int _argc1466, V t_1472, V s_1473, V _a1470, V _a1471, V[] _rest1467) => {
MC[] _mc1477 = _mc;
IC[] _ic1476 = _ic;
V k_1475 = default;
k_1475 = Call(S_1032, V.Undef, s_1473);
InvokeC(InvokeC(InvokeC(t_1472, "to", ref _mc1477[575], ((V)(200D)), NewObj(1).PutK(GetC(k_1475, "wink", ref _ic1476[75]), ((V)(1D))).V, ((V)("io"))), "wait", ref _mc1477[576], ((V)(250D))), "to", ref _mc1477[577], ((V)(200D)), NewObj(1).PutK(GetC(k_1475, "wink", ref _ic1476[74]), ((V)(0D))).V, ((V)("io")));
Call(rub_1060, V.Undef, t_1472, s_1473, ((V)("eye")), ((V)(2D)));
return default;
}, 2, "eye", true), Fn((V _arrowThis1486, int _argc1478, V t_1484, V s_1485, V _a1482, V _a1483, V[] _rest1479) => {
MC[] _mc1487 = _mc;
Call(leanIn_1049, V.Undef, t_1484, s_1485, Lit(ref _sh[539], _ln[539], ((V)(10D)), ((V)(10D))));
InvokeC(t_1484, "to", ref _mc1487[578], ((V)(200D)), Lit(ref _sh[540], _ln[540], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1496, int _argc1488, V t_1494, V s_1495, V _a1492, V _a1493, V[] _rest1489) => {
MC[] _mc1497 = _mc;
InvokeC(t_1494, "to", ref _mc1497[579], ((V)(150D)), Lit(ref _sh[541], _ln[541], ((V)(0.1))), ((V)("o")));
Call(giggle_1043, V.Undef, t_1494, ((V)(3D)));
return default;
}, 2, "belly", true), Fn((V _arrowThis1506, int _argc1498, V t_1504, V s_1505, V _a1502, V _a1503, V[] _rest1499) => {
Call(see_1041, V.Undef, t_1504, ((V)("side")), s_1505, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1504);
Call(twitch_1066, V.Undef, t_1504, ((V)(2D)));
return default;
}, 2, "side", true), Fn((V _arrowThis1515, int _argc1507, V t_1513, V s_1514, V _a1511, V _a1512, V[] _rest1508) => {
MC[] _mc1518 = _mc;
IC[] _ic1517 = _ic;
V k_1516 = default;
k_1516 = Call(S_1032, V.Undef, s_1514);
InvokeC(InvokeC(InvokeC(InvokeC(t_1513, "to", ref _mc1518[580], ((V)(200D)), NewObj(3).PutK(GetC(k_1516, "foot", ref _ic1517[77]), ((V)(3.5))).Put("earL", ((V)(14D))).Put("earR", ((V)(14D))).V, ((V)("io"))), "to", ref _mc1518[581], ((V)(70D)), NewObj(2).PutK(GetC(k_1516, "foot", ref _ic1517[76]), ((V)(0D))).Put("sq", ((V)(0.1))).V, ((V)("i"))), "e", ref _mc1518[582], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(2D))), "to", ref _mc1518[583], ((V)(160D)), Lit(ref _sh[542], _ln[542], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(see_1041, V.Undef, t_1513, ((V)("foot")), s_1514, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1513);
return default;
}, 2, "foot", true), Fn((V _arrowThis1527, int _argc1519, V t_1525, V s_1526, V _a1523, V _a1524, V[] _rest1520) => {
MC[] _mc1528 = _mc;
InvokeC(Invoke(t_1525, "osc", ((V)(500D)), ((V)(4D)), Lit(ref _sh[544], _ln[544], ((V)(20D))), Lit(ref _sh[545], _ln[545], ((V)((-20D)))), ((V)("io"))), "to", ref _mc1528[584], ((V)(100D)), Lit(ref _sh[543], _ln[543], ((V)(0D))));
Call(see_1041, V.Undef, t_1525, ((V)("tail")), ((V)(1D)), ((V)(300D)));
Call(unsee_1042, V.Undef, t_1525);
Call(giggle_1043, V.Undef, t_1525, ((V)(1D)));
return default;
}, 2, "tail", true)), Lit(ref _sh[555], _ln[555], Fn((V _arrowThis1537, int _argc1529, V t_1535, V s_1536, V _a1533, V _a1534, V[] _rest1530) => {
MC[] _mc1538 = _mc;
InvokeC(InvokeC(InvokeC(t_1535, "to", ref _mc1538[585], ((V)(250D)), Lit(ref _sh[548], _ln[548], ((V)(0.9)), ((V)(1D)), ((V)((-0.1))), ((V)(10D)), ((V)(10D))), ((V)("io"))), "wait", ref _mc1538[586], ((V)(500D))), "to", ref _mc1538[587], ((V)(250D)), Lit(ref _sh[547], _ln[547], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "head", true), Fn((V _arrowThis1547, int _argc1539, V t_1545, V s_1546, V _a1543, V _a1544, V[] _rest1540) => {
MC[] _mc1550 = _mc;
IC[] _ic1549 = _ic;
V k_1548 = default;
k_1548 = Call(S_1032, V.Undef, s_1546);
InvokeC(Invoke(t_1545, "osc", ((V)(500D)), ((V)(3D)), NewObj(1).PutK(GetC(k_1548, "ear", ref _ic1549[79]), ((V)((-14D)))).V, NewObj(1).PutK(GetC(k_1548, "ear", ref _ic1549[80]), ((V)(8D))).V, ((V)("io"))), "to", ref _mc1550[588], ((V)(120D)), NewObj(1).PutK(GetC(k_1548, "ear", ref _ic1549[78]), ((V)(0D))).V);
Call(see_1041, V.Undef, t_1545, ((V)("ear")), s_1546, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1545);
return default;
}, 2, "ear", true), Fn((V _arrowThis1559, int _argc1551, V t_1557, V s_1558, V _a1555, V _a1556, V[] _rest1552) => {
MC[] _mc1560 = _mc;
InvokeC(t_1557, "to", ref _mc1560[589], ((V)(150D)), Lit(ref _sh[549], _ln[549], ((V)(1D))), ((V)("io")));
Call(sniff_1046, V.Undef, t_1557, ((V)(4D)));
InvokeC(t_1557, "to", ref _mc1560[590], ((V)(150D)), Lit(ref _sh[550], _ln[550], ((V)(0D))), ((V)("io")));
Call(lick_1047, V.Undef, t_1557, ((V)(1D)));
return default;
}, 2, "nose", true), Fn((V _arrowThis1569, int _argc1561, V t_1567, V s_1568, V _a1565, V _a1566, V[] _rest1562) => {
MC[] _mc1572 = _mc;
IC[] _ic1571 = _ic;
V k_1570 = default;
k_1570 = Call(S_1032, V.Undef, s_1568);
InvokeC(InvokeC(InvokeC(t_1567, "to", ref _mc1572[591], ((V)(200D)), NewObj(1).PutK(GetC(k_1570, "wink", ref _ic1571[82]), ((V)(1D))).V, ((V)("io"))), "wait", ref _mc1572[592], ((V)(250D))), "to", ref _mc1572[593], ((V)(200D)), NewObj(1).PutK(GetC(k_1570, "wink", ref _ic1571[81]), ((V)(0D))).V, ((V)("io")));
Call(rub_1060, V.Undef, t_1567, s_1568, ((V)("eye")), ((V)(2D)));
return default;
}, 2, "eye", true), Fn((V _arrowThis1581, int _argc1573, V t_1579, V s_1580, V _a1577, V _a1578, V[] _rest1574) => {
Call(leanIn_1049, V.Undef, t_1579, s_1580);
return default;
}, 2, "cheek", true), Fn((V _arrowThis1590, int _argc1582, V t_1588, V s_1589, V _a1586, V _a1587, V[] _rest1583) => {
MC[] _mc1591 = _mc;
InvokeC(t_1588, "to", ref _mc1591[594], ((V)(150D)), Lit(ref _sh[551], _ln[551], ((V)(0.14))), ((V)("o")));
Call(giggle_1043, V.Undef, t_1588, ((V)(3D)));
InvokeC(t_1588, "e", ref _mc1591[595], ((V)("emit")), ((V)("poof")), ((V)("body")), ((V)(2D)));
return default;
}, 2, "belly", true), Fn((V _arrowThis1600, int _argc1592, V t_1598, V s_1599, V _a1596, V _a1597, V[] _rest1593) => {
MC[] _mc1601 = _mc;
Call(popcorn_1037, V.Undef, t_1598, ((V)(9D)), ((V)((-ToNum(s_1599)))), ((V)(460D)));
InvokeC(t_1598, "e", ref _mc1601[596], ((V)("emit")), ((V)("poof")), ((V)("body")), ((V)(2D)));
Call(see_1041, V.Undef, t_1598, ((V)("side")), s_1599, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1598);
return default;
}, 2, "side", true), Fn((V _arrowThis1610, int _argc1602, V t_1608, V s_1609, V _a1606, V _a1607, V[] _rest1603) => {
Call(pawShake_1051, V.Undef, t_1608, s_1609, ((V)(0.8)));
Call(see_1041, V.Undef, t_1608, ((V)("foot")), s_1609, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1608);
return default;
}, 2, "foot", true), Fn((V _arrowThis1619, int _argc1611, V t_1617, V s_1618, V _a1615, V _a1616, V[] _rest1612) => {
MC[] _mc1620 = _mc;
InvokeC(Invoke(t_1617, "osc", ((V)(700D)), ((V)(4D)), Lit(ref _sh[553], _ln[553], ((V)(30D)), ((V)(0.4))), Lit(ref _sh[554], _ln[554], ((V)((-30D))), ((V)(0D))), ((V)("io"))), "to", ref _mc1620[597], ((V)(120D)), Lit(ref _sh[552], _ln[552], ((V)(0D)), ((V)(0D))));
Call(see_1041, V.Undef, t_1617, ((V)("tail")), ((V)(1D)), ((V)(300D)));
Call(unsee_1042, V.Undef, t_1617);
Call(giggle_1043, V.Undef, t_1617, ((V)(1D)));
return default;
}, 2, "tail", true)), Lit(ref _sh[570], _ln[570], Fn((V _arrowThis1629, int _argc1621, V t_1627, V s_1628, V _a1625, V _a1626, V[] _rest1622) => {
MC[] _mc1630 = _mc;
InvokeC(t_1627, "to", ref _mc1630[598], ((V)(120D)), Lit(ref _sh[556], _ln[556], ((V)(0.12)), ((V)(14D)), ((V)(14D))), ((V)("o")));
Call(squeak_1064, V.Undef, t_1627);
InvokeC(t_1627, "to", ref _mc1630[599], ((V)(200D)), Lit(ref _sh[557], _ln[557], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(see_1041, V.Undef, t_1627, ((V)("head")), ((V)(0D)), ((V)(150D)));
Call(unsee_1042, V.Undef, t_1627);
return default;
}, 2, "head", true), Fn((V _arrowThis1639, int _argc1631, V t_1637, V s_1638, V _a1635, V _a1636, V[] _rest1632) => {
MC[] _mc1642 = _mc;
IC[] _ic1641 = _ic;
V k_1640 = default;
k_1640 = Call(S_1032, V.Undef, s_1638);
InvokeC(Invoke(t_1637, "osc", ((V)(400D)), ((V)(3D)), NewObj(1).PutK(GetC(k_1640, "ear", ref _ic1641[84]), ((V)((-16D)))).V, NewObj(1).PutK(GetC(k_1640, "ear", ref _ic1641[85]), ((V)(8D))).V, ((V)("io"))), "to", ref _mc1642[600], ((V)(100D)), NewObj(1).PutK(GetC(k_1640, "ear", ref _ic1641[83]), ((V)(0D))).V);
Call(see_1041, V.Undef, t_1637, ((V)("ear")), s_1638, ((V)(150D)));
Call(rub_1060, V.Undef, t_1637, s_1638, ((V)("ear")), ((V)(2D)));
Call(unsee_1042, V.Undef, t_1637);
return default;
}, 2, "ear", true), Fn((V _arrowThis1651, int _argc1643, V t_1649, V s_1650, V _a1647, V _a1648, V[] _rest1644) => {
MC[] _mc1652 = _mc;
InvokeC(t_1649, "to", ref _mc1652[601], ((V)(150D)), Lit(ref _sh[558], _ln[558], ((V)(1D))), ((V)("io")));
Invoke(t_1649, "osc", ((V)(900D)), ((V)(6D)), Lit(ref _sh[559], _ln[559], ((V)(0.7)), ((V)(0.05))), Lit(ref _sh[560], _ln[560], ((V)(1D)), ((V)(0D))), ((V)("o")));
InvokeC(t_1649, "to", ref _mc1652[602], ((V)(150D)), Lit(ref _sh[561], _ln[561], ((V)(0D))), ((V)("io")));
Call(squeak_1064, V.Undef, t_1649);
return default;
}, 2, "nose", true), Fn((V _arrowThis1661, int _argc1653, V t_1659, V s_1660, V _a1657, V _a1658, V[] _rest1654) => {
MC[] _mc1664 = _mc;
IC[] _ic1663 = _ic;
V k_1662 = default;
k_1662 = Call(S_1032, V.Undef, s_1660);
InvokeC(InvokeC(InvokeC(t_1659, "to", ref _mc1664[603], ((V)(160D)), NewObj(1).PutK(GetC(k_1662, "wink", ref _ic1663[87]), ((V)(1D))).V, ((V)("io"))), "wait", ref _mc1664[604], ((V)(200D))), "to", ref _mc1664[605], ((V)(160D)), NewObj(1).PutK(GetC(k_1662, "wink", ref _ic1663[86]), ((V)(0D))).V, ((V)("io")));
Call(rub_1060, V.Undef, t_1659, s_1660, ((V)("eye")), ((V)(3D)));
return default;
}, 2, "eye", true), Fn((V _arrowThis1673, int _argc1665, V t_1671, V s_1672, V _a1669, V _a1670, V[] _rest1666) => {
Call(leanIn_1049, V.Undef, t_1671, s_1672);
return default;
}, 2, "cheek", true), Fn((V _arrowThis1682, int _argc1674, V t_1680, V s_1681, V _a1678, V _a1679, V[] _rest1675) => {
MC[] _mc1683 = _mc;
InvokeC(t_1680, "to", ref _mc1683[606], ((V)(150D)), Lit(ref _sh[562], _ln[562], ((V)(0.12))), ((V)("o")));
Call(giggle_1043, V.Undef, t_1680, ((V)(4D)));
Call(squeak_1064, V.Undef, t_1680);
return default;
}, 2, "belly", true), Fn((V _arrowThis1692, int _argc1684, V t_1690, V s_1691, V _a1688, V _a1689, V[] _rest1685) => {
MC[] _mc1693 = _mc;
InvokeC(t_1690, "to", ref _mc1693[607], ((V)(70D)), Lit(ref _sh[563], _ln[563], ((V)(1D))), ((V)("o")));
Call(squeak_1064, V.Undef, t_1690);
Call(see_1041, V.Undef, t_1690, ((V)("side")), s_1691, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1690);
InvokeC(t_1690, "to", ref _mc1693[608], ((V)(150D)), Lit(ref _sh[564], _ln[564], ((V)(0D))), ((V)("io")));
return default;
}, 2, "side", true), Fn((V _arrowThis1702, int _argc1694, V t_1700, V s_1701, V _a1698, V _a1699, V[] _rest1695) => {
Call(pawShake_1051, V.Undef, t_1700, s_1701, ((V)(0.7)));
Call(see_1041, V.Undef, t_1700, ((V)("foot")), s_1701, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1700);
Call(squeak_1064, V.Undef, t_1700);
return default;
}, 2, "foot", true), Fn((V _arrowThis1711, int _argc1703, V t_1709, V s_1710, V _a1707, V _a1708, V[] _rest1704) => {
MC[] _mc1712 = _mc;
InvokeC(Invoke(t_1709, "osc", ((V)(500D)), ((V)(5D)), Lit(ref _sh[566], _ln[566], ((V)(34D))), Lit(ref _sh[567], _ln[567], ((V)((-34D)))), ((V)("io"))), "to", ref _mc1712[609], ((V)(100D)), Lit(ref _sh[565], _ln[565], ((V)(0D))));
InvokeC(t_1709, "to", ref _mc1712[610], ((V)(70D)), Lit(ref _sh[568], _ln[568], ((V)(1D))), ((V)("o")));
Call(squeak_1064, V.Undef, t_1709);
Call(see_1041, V.Undef, t_1709, ((V)("tail")), ((V)(1D)), ((V)(250D)));
Call(unsee_1042, V.Undef, t_1709);
InvokeC(t_1709, "to", ref _mc1712[611], ((V)(150D)), Lit(ref _sh[569], _ln[569], ((V)(0D))), ((V)("io")));
return default;
}, 2, "tail", true)), Lit(ref _sh[577], _ln[577], Fn((V _arrowThis1721, int _argc1713, V t_1719, V s_1720, V _a1717, V _a1718, V[] _rest1714) => {
MC[] _mc1722 = _mc;
InvokeC(InvokeC(t_1719, "to", ref _mc1722[612], ((V)(80D)), Lit(ref _sh[572], _ln[572], ((V)(0.14)), ((V)((-16D))), ((V)((-16D)))), ((V)("o"))), "to", ref _mc1722[613], ((V)(200D)), Lit(ref _sh[571], _ln[571], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(quack_1063, V.Undef, t_1719);
Call(see_1041, V.Undef, t_1719, ((V)("head")), ((V)(0D)), ((V)(150D)));
Call(unsee_1042, V.Undef, t_1719);
return default;
}, 2, "head", true), Fn((V _arrowThis1731, int _argc1723, V t_1729, V s_1730, V _a1727, V _a1728, V[] _rest1724) => {
MC[] _mc1734 = _mc;
IC[] _ic1733 = _ic;
V k_1732 = default;
k_1732 = Call(S_1032, V.Undef, s_1730);
InvokeC(Invoke(t_1729, "osc", ((V)(500D)), ((V)(3D)), NewObj(1).PutK(GetC(k_1732, "ear", ref _ic1733[89]), ((V)((-20D)))).V, NewObj(1).PutK(GetC(k_1732, "ear", ref _ic1733[90]), ((V)(10D))).V, ((V)("io"))), "to", ref _mc1734[614], ((V)(100D)), NewObj(1).PutK(GetC(k_1732, "ear", ref _ic1733[88]), ((V)(0D))).V);
Call(see_1041, V.Undef, t_1729, ((V)("ear")), s_1730, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1729);
Call(giggle_1043, V.Undef, t_1729, ((V)(1D)));
return default;
}, 2, "ear", true), Fn((V _arrowThis1743, int _argc1735, V t_1741, V s_1742, V _a1739, V _a1740, V[] _rest1736) => {
MC[] _mc1744 = _mc;
InvokeC(t_1741, "to", ref _mc1744[615], ((V)(150D)), Lit(ref _sh[573], _ln[573], ((V)(1D))), ((V)("io")));
Call(peck_1067, V.Undef, t_1741, ((V)(2D)));
InvokeC(t_1741, "to", ref _mc1744[616], ((V)(150D)), Lit(ref _sh[574], _ln[574], ((V)(0D))), ((V)("io")));
Call(quack_1063, V.Undef, t_1741);
return default;
}, 2, "nose", true), Fn((V _arrowThis1753, int _argc1745, V t_1751, V s_1752, V _a1749, V _a1750, V[] _rest1746) => {
MC[] _mc1756 = _mc;
IC[] _ic1755 = _ic;
V k_1754 = default;
k_1754 = Call(S_1032, V.Undef, s_1752);
InvokeC(InvokeC(InvokeC(t_1751, "to", ref _mc1756[617], ((V)(200D)), NewObj(1).PutK(GetC(k_1754, "wink", ref _ic1755[92]), ((V)(1D))).V, ((V)("io"))), "wait", ref _mc1756[618], ((V)(250D))), "to", ref _mc1756[619], ((V)(200D)), NewObj(1).PutK(GetC(k_1754, "wink", ref _ic1755[91]), ((V)(0D))).V, ((V)("io")));
Call(headShake_1052, V.Undef, t_1751, ((V)(0.7)));
return default;
}, 2, "eye", true), Fn((V _arrowThis1765, int _argc1757, V t_1763, V s_1764, V _a1761, V _a1762, V[] _rest1758) => {
Call(leanIn_1049, V.Undef, t_1763, s_1764);
return default;
}, 2, "cheek", true), Fn((V _arrowThis1774, int _argc1766, V t_1772, V s_1773, V _a1770, V _a1771, V[] _rest1767) => {
MC[] _mc1775 = _mc;
InvokeC(t_1772, "to", ref _mc1775[620], ((V)(150D)), Lit(ref _sh[575], _ln[575], ((V)(0.12))), ((V)("o")));
Call(giggle_1043, V.Undef, t_1772, ((V)(3D)));
Call(flap_1069, V.Undef, t_1772, ((V)(2D)), ((V)(90D)));
return default;
}, 2, "belly", true), Fn((V _arrowThis1784, int _argc1776, V t_1782, V s_1783, V _a1780, V _a1781, V[] _rest1777) => {
MC[] _mc1787 = _mc;
IC[] _ic1786 = _ic;
V k_1785 = default;
k_1785 = Call(S_1032, V.Undef, s_1783);
InvokeC(InvokeC(InvokeC(t_1782, "to", ref _mc1787[621], ((V)(100D)), NewObj(1).PutK(GetC(k_1785, "arm", ref _ic1786[94]), ((V)(90D))).V, ((V)("o"))), "to", ref _mc1787[622], ((V)(220D)), NewObj(1).PutK(GetC(k_1785, "arm", ref _ic1786[93]), ((V)(15D))).V, ((V)("io"))), "e", ref _mc1787[623], ((V)("emit")), ((V)("fluffY")), ((V)("body")), ((V)(1D)));
Call(see_1041, V.Undef, t_1782, ((V)("side")), s_1783, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1782);
InvokeC(t_1782, "to", ref _mc1787[624], ((V)(120D)), NewObj(1).PutK(GetC(k_1785, "arm", ref _ic1786[95]), ((V)(0D))).V, ((V)("io")));
return default;
}, 2, "side", true), Fn((V _arrowThis1796, int _argc1788, V t_1794, V s_1795, V _a1792, V _a1793, V[] _rest1789) => {
MC[] _mc1799 = _mc;
IC[] _ic1798 = _ic;
V k_1797 = default;
k_1797 = Call(S_1032, V.Undef, s_1795);
InvokeC(InvokeC(InvokeC(InvokeC(t_1794, "to", ref _mc1799[625], ((V)(150D)), NewObj(1).PutK(GetC(k_1797, "foot", ref _ic1798[97]), ((V)(3D))).V, ((V)("o"))), "to", ref _mc1799[626], ((V)(80D)), NewObj(2).PutK(GetC(k_1797, "foot", ref _ic1798[96]), ((V)(0D))).Put("sq", ((V)(0.08))).V, ((V)("i"))), "e", ref _mc1799[627], ((V)("emit")), ((V)("splash")), ((V)("body")), ((V)(2D))), "to", ref _mc1799[628], ((V)(150D)), Lit(ref _sh[576], _ln[576], ((V)(0D))), ((V)("io")));
Call(see_1041, V.Undef, t_1794, ((V)("foot")), s_1795, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1794);
Call(giggle_1043, V.Undef, t_1794, ((V)(1D)));
return default;
}, 2, "foot", true), Fn((V _arrowThis1808, int _argc1800, V t_1806, V s_1807, V _a1804, V _a1805, V[] _rest1801) => {
Call(wagT_1070, V.Undef, t_1806, ((V)(5D)), ((V)(34D)), ((V)(120D)));
Call(see_1041, V.Undef, t_1806, ((V)("tail")), ((V)(1D)), ((V)(250D)));
Call(unsee_1042, V.Undef, t_1806);
Call(quack_1063, V.Undef, t_1806);
return default;
}, 2, "tail", true)), Lit(ref _sh[593], _ln[593], Fn((V _arrowThis1817, int _argc1809, V t_1815, V s_1816, V _a1813, V _a1814, V[] _rest1810) => {
MC[] _mc1818 = _mc;
InvokeC(t_1815, "to", ref _mc1818[629], ((V)(260D)), Lit(ref _sh[578], _ln[578], ((V)(0.9)), ((V)(1D)), ((V)(0.6)), ((V)(0.25)), ((V)((-0.08)))), ((V)("io")));
Call(wagT_1070, V.Undef, t_1815, ((V)(4D)), ((V)(38D)));
InvokeC(t_1815, "to", ref _mc1818[630], ((V)(250D)), Lit(ref _sh[579], _ln[579], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "head", true), Fn((V _arrowThis1827, int _argc1819, V t_1825, V s_1826, V _a1823, V _a1824, V[] _rest1820) => {
MC[] _mc1830 = _mc;
IC[] _ic1829 = _ic;
V k_1828 = default;
k_1828 = Call(S_1032, V.Undef, s_1826);
InvokeC(InvokeC(t_1825, "to", ref _mc1830[631], ((V)(120D)), NewObj(1).PutK(GetC(k_1828, "ear", ref _ic1829[99]), ((V)((-14D)))).V, ((V)("o"))), "to", ref _mc1830[632], ((V)(200D)), NewObj(1).PutK(GetC(k_1828, "ear", ref _ic1829[98]), ((V)(0D))).V, ((V)("io")));
InvokeC(InvokeC(InvokeC(t_1825, "to", ref _mc1830[633], ((V)(300D)), Lit(ref _sh[581], _ln[581], ((V)((ToNum(s_1826) * 14D)))), ((V)("io"))), "wait", ref _mc1830[634], ((V)(300D))), "to", ref _mc1830[635], ((V)(250D)), Lit(ref _sh[580], _ln[580], ((V)(0D))), ((V)("io")));
return default;
}, 2, "ear", true), Fn((V _arrowThis1839, int _argc1831, V t_1837, V s_1838, V _a1835, V _a1836, V[] _rest1832) => {
MC[] _mc1840 = _mc;
InvokeC(t_1837, "to", ref _mc1840[636], ((V)(150D)), Lit(ref _sh[582], _ln[582], ((V)(1D))), ((V)("io")));
Call(snort_1053, V.Undef, t_1837, ((V)(2D)));
InvokeC(t_1837, "to", ref _mc1840[637], ((V)(150D)), Lit(ref _sh[583], _ln[583], ((V)(0D))), ((V)("io")));
Call(lick_1047, V.Undef, t_1837, ((V)(2D)));
InvokeC(t_1837, "e", ref _mc1840[638], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
return default;
}, 2, "nose", true), Fn((V _arrowThis1849, int _argc1841, V t_1847, V s_1848, V _a1845, V _a1846, V[] _rest1842) => {
MC[] _mc1852 = _mc;
IC[] _ic1851 = _ic;
V k_1850 = default;
k_1850 = Call(S_1032, V.Undef, s_1848);
InvokeC(InvokeC(InvokeC(t_1847, "to", ref _mc1852[639], ((V)(200D)), NewObj(1).PutK(GetC(k_1850, "wink", ref _ic1851[101]), ((V)(1D))).V, ((V)("io"))), "wait", ref _mc1852[640], ((V)(250D))), "to", ref _mc1852[641], ((V)(200D)), NewObj(1).PutK(GetC(k_1850, "wink", ref _ic1851[100]), ((V)(0D))).V, ((V)("io")));
Call(snort_1053, V.Undef, t_1847, ((V)(1D)));
return default;
}, 2, "eye", true), Fn((V _arrowThis1861, int _argc1853, V t_1859, V s_1860, V _a1857, V _a1858, V[] _rest1854) => {
MC[] _mc1862 = _mc;
Call(leanIn_1049, V.Undef, t_1859, s_1860, Lit(ref _sh[584], _ln[584], ((V)(0.5)), ((V)(0.2))));
InvokeC(t_1859, "to", ref _mc1862[642], ((V)(200D)), Lit(ref _sh[585], _ln[585], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1871, int _argc1863, V t_1869, V s_1870, V _a1867, V _a1868, V[] _rest1864) => {
MC[] _mc1873 = _mc;
IC[] _ic1874 = _ic;
V a_1872 = default;
InvokeC(t_1869, "to", ref _mc1873[643], ((V)(200D)), Lit(ref _sh[586], _ln[586], ((V)(0.12)), ((V)(1D)), ((V)(0.6)), ((V)(0.3))), ((V)("o")));
a_1872 = GetC(t_1869, "t", ref _ic1874[102]);
Call(giggle_1043, V.Undef, t_1869, ((V)(3D)));
Call(para_1048, V.Undef, t_1869, a_1872, Fn((V _arrowThis1882, int _argc1875, V u_1881, V _a1878, V _a1879, V _a1880, V[] _rest1876) => {
MC[] _mc1883 = _mc;
return InvokeC(Invoke(u_1881, "osc", ((V)(800D)), ((V)(4D)), Lit(ref _sh[588], _ln[588], ((V)(2.5)), ((V)(0D))), Lit(ref _sh[589], _ln[589], ((V)(0D)), ((V)(2.5))), ((V)("io"))), "to", ref _mc1883[644], ((V)(150D)), Lit(ref _sh[587], _ln[587], ((V)(0D)), ((V)(0D))));
}, 1, "", true));
InvokeC(t_1869, "to", ref _mc1873[645], ((V)(200D)), Lit(ref _sh[590], _ln[590], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "belly", true), Fn((V _arrowThis1892, int _argc1884, V t_1890, V s_1891, V _a1888, V _a1889, V[] _rest1885) => {
Call(see_1041, V.Undef, t_1890, ((V)("side")), s_1891, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1890);
Call(snort_1053, V.Undef, t_1890, ((V)(1D)));
return default;
}, 2, "side", true), Fn((V _arrowThis1901, int _argc1893, V t_1899, V s_1900, V _a1897, V _a1898, V[] _rest1894) => {
Call(pawShake_1051, V.Undef, t_1899, s_1900, ((V)(0.8)));
Call(see_1041, V.Undef, t_1899, ((V)("foot")), s_1900, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1899);
return default;
}, 2, "foot", true), Fn((V _arrowThis1910, int _argc1902, V t_1908, V s_1909, V _a1906, V _a1907, V[] _rest1903) => {
MC[] _mc1911 = _mc;
InvokeC(t_1908, "to", ref _mc1911[646], ((V)(300D)), Lit(ref _sh[591], _ln[591], ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(wagT_1070, V.Undef, t_1908, ((V)(6D)), ((V)(44D)), ((V)(120D)));
Call(see_1041, V.Undef, t_1908, ((V)("tail")), ((V)(1D)), ((V)(200D)));
Call(unsee_1042, V.Undef, t_1908);
InvokeC(t_1908, "to", ref _mc1911[647], ((V)(200D)), Lit(ref _sh[592], _ln[592], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "tail", true)), Lit(ref _sh[605], _ln[605], Fn((V _arrowThis1920, int _argc1912, V t_1918, V s_1919, V _a1916, V _a1917, V[] _rest1913) => {
Call(dook_1065, V.Undef, t_1918, ((V)(3D)));
Call(see_1041, V.Undef, t_1918, ((V)("head")), ((V)(0D)), ((V)(120D)));
Call(unsee_1042, V.Undef, t_1918);
return default;
}, 2, "head", true), Fn((V _arrowThis1929, int _argc1921, V t_1927, V s_1928, V _a1925, V _a1926, V[] _rest1922) => {
MC[] _mc1932 = _mc;
IC[] _ic1931 = _ic;
V k_1930 = default;
k_1930 = Call(S_1032, V.Undef, s_1928);
InvokeC(InvokeC(t_1927, "to", ref _mc1932[648], ((V)(80D)), NewObj(1).PutK(GetC(k_1930, "ear", ref _ic1931[104]), ((V)((-14D)))).V, ((V)("o"))), "to", ref _mc1932[649], ((V)(150D)), NewObj(1).PutK(GetC(k_1930, "ear", ref _ic1931[103]), ((V)(0D))).V, ((V)("io")));
Call(see_1041, V.Undef, t_1927, ((V)("ear")), s_1928, ((V)(100D)));
Call(unsee_1042, V.Undef, t_1927);
Call(dook_1065, V.Undef, t_1927, ((V)(2D)));
return default;
}, 2, "ear", true), Fn((V _arrowThis1941, int _argc1933, V t_1939, V s_1940, V _a1937, V _a1938, V[] _rest1934) => {
MC[] _mc1942 = _mc;
InvokeC(t_1939, "to", ref _mc1942[650], ((V)(150D)), Lit(ref _sh[594], _ln[594], ((V)(1D))), ((V)("io")));
Call(sniff_1046, V.Undef, t_1939, ((V)(3D)));
InvokeC(t_1939, "to", ref _mc1942[651], ((V)(150D)), Lit(ref _sh[595], _ln[595], ((V)(0D))), ((V)("io")));
Call(lick_1047, V.Undef, t_1939, ((V)(1D)));
return default;
}, 2, "nose", true), Fn((V _arrowThis1951, int _argc1943, V t_1949, V s_1950, V _a1947, V _a1948, V[] _rest1944) => {
MC[] _mc1954 = _mc;
IC[] _ic1953 = _ic;
V k_1952 = default;
k_1952 = Call(S_1032, V.Undef, s_1950);
InvokeC(InvokeC(InvokeC(t_1949, "to", ref _mc1954[652], ((V)(160D)), NewObj(1).PutK(GetC(k_1952, "wink", ref _ic1953[106]), ((V)(1D))).V, ((V)("io"))), "wait", ref _mc1954[653], ((V)(200D))), "to", ref _mc1954[654], ((V)(160D)), NewObj(1).PutK(GetC(k_1952, "wink", ref _ic1953[105]), ((V)(0D))).V, ((V)("io")));
Call(headShake_1052, V.Undef, t_1949, ((V)(0.8)));
return default;
}, 2, "eye", true), Fn((V _arrowThis1963, int _argc1955, V t_1961, V s_1962, V _a1959, V _a1960, V[] _rest1956) => {
Call(leanIn_1049, V.Undef, t_1961, s_1962);
return default;
}, 2, "cheek", true), Fn((V _arrowThis1972, int _argc1964, V t_1970, V s_1971, V _a1968, V _a1969, V[] _rest1965) => {
MC[] _mc1973 = _mc;
InvokeC(t_1970, "to", ref _mc1973[655], ((V)(150D)), Lit(ref _sh[596], _ln[596], ((V)(0.12))), ((V)("o")));
Call(giggle_1043, V.Undef, t_1970, ((V)(4D)), ((V)(1.2)));
Call(dook_1065, V.Undef, t_1970, ((V)(2D)));
return default;
}, 2, "belly", true), Fn((V _arrowThis1982, int _argc1974, V t_1980, V s_1981, V _a1978, V _a1979, V[] _rest1975) => {
Call(jump_1034, V.Undef, t_1980, Lit(ref _sh[599], _ln[599], ((V)(6D)), ((V)(50D)), ((V)(140D)), ((V)(0.08)), ((V)(40D)), ((V)(((-ToNum(s_1981)) * 3D))), Lit(ref _sh[597], _ln[597], ((V)(((-ToNum(s_1981)) * 10D)))), Lit(ref _sh[598], _ln[598], ((V)(0D)))));
Call(see_1041, V.Undef, t_1980, ((V)("side")), s_1981, ((V)(150D)));
Call(unsee_1042, V.Undef, t_1980);
return default;
}, 2, "side", true), Fn((V _arrowThis1991, int _argc1983, V t_1989, V s_1990, V _a1987, V _a1988, V[] _rest1984) => {
Call(pawShake_1051, V.Undef, t_1989, s_1990, ((V)(0.8)));
Call(see_1041, V.Undef, t_1989, ((V)("foot")), s_1990, ((V)(120D)));
Call(unsee_1042, V.Undef, t_1989);
Call(dook_1065, V.Undef, t_1989, ((V)(2D)));
return default;
}, 2, "foot", true), Fn((V _arrowThis2000, int _argc1992, V t_1998, V s_1999, V _a1996, V _a1997, V[] _rest1993) => {
MC[] _mc2001 = _mc;
InvokeC(Invoke(InvokeC(t_1998, "to", ref _mc2001[656], ((V)(70D)), Lit(ref _sh[603], _ln[603], ((V)(1D)), ((V)((-0.08)))), ((V)("o"))), "osc", ((V)(500D)), ((V)(4D)), Lit(ref _sh[601], _ln[601], ((V)(36D))), Lit(ref _sh[602], _ln[602], ((V)((-36D)))), ((V)("io"))), "to", ref _mc2001[657], ((V)(100D)), Lit(ref _sh[600], _ln[600], ((V)(0D)), ((V)(0D))));
Call(see_1041, V.Undef, t_1998, ((V)("tail")), ((V)(1D)), ((V)(200D)));
Call(unsee_1042, V.Undef, t_1998);
InvokeC(t_1998, "to", ref _mc2001[658], ((V)(150D)), Lit(ref _sh[604], _ln[604], ((V)(0D))), ((V)("io")));
Call(dook_1065, V.Undef, t_1998, ((V)(2D)));
return default;
}, 2, "tail", true)), Lit(ref _sh[624], _ln[624], Fn((V _arrowThis2010, int _argc2002, V t_2008, V s_2009, V _a2006, V _a2007, V[] _rest2003) => {
MC[] _mc2011 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_2008, "to", ref _mc2011[659], ((V)(300D)), Lit(ref _sh[608], _ln[608], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)((-0.06)))), ((V)("io"))), "wait", ref _mc2011[660], ((V)(700D))), "to", ref _mc2011[661], ((V)(400D)), Lit(ref _sh[607], _ln[607], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc2011[662], ((V)(200D)), Lit(ref _sh[606], _ln[606], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "head", true), Fn((V _arrowThis2020, int _argc2012, V t_2018, V s_2019, V _a2016, V _a2017, V[] _rest2013) => {
MC[] _mc2021 = _mc;
InvokeC(t_2018, "to", ref _mc2021[663], ((V)(300D)), Lit(ref _sh[609], _ln[609], ((V)((ToNum(s_2019) * 10D)))), ((V)("io")));
Call(see_1041, V.Undef, t_2018, ((V)("ear")), s_2019, ((V)(250D)));
Call(unsee_1042, V.Undef, t_2018, ((V)(400D)));
InvokeC(t_2018, "to", ref _mc2021[664], ((V)(250D)), Lit(ref _sh[610], _ln[610], ((V)(0D))), ((V)("io")));
return default;
}, 2, "ear", true), Fn((V _arrowThis2030, int _argc2022, V t_2028, V s_2029, V _a2026, V _a2027, V[] _rest2023) => {
MC[] _mc2031 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_2028, "to", ref _mc2031[665], ((V)(200D)), Lit(ref _sh[614], _ln[614], ((V)(1D))), ((V)("io"))), "to", ref _mc2031[666], ((V)(120D)), Lit(ref _sh[613], _ln[613], ((V)(0.9)), ((V)(0.3))), ((V)("o"))), "to", ref _mc2031[667], ((V)(160D)), Lit(ref _sh[612], _ln[612], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc2031[668], ((V)(200D)), Lit(ref _sh[611], _ln[611], ((V)(0D))), ((V)("io")));
InvokeC(t_2028, "e", ref _mc2031[669], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
return default;
}, 2, "nose", true), Fn((V _arrowThis2040, int _argc2032, V t_2038, V s_2039, V _a2036, V _a2037, V[] _rest2033) => {
MC[] _mc2043 = _mc;
IC[] _ic2042 = _ic;
V k_2041 = default;
k_2041 = Call(S_1032, V.Undef, s_2039);
InvokeC(InvokeC(InvokeC(t_2038, "to", ref _mc2043[670], ((V)(220D)), NewObj(1).PutK(GetC(k_2041, "wink", ref _ic2042[108]), ((V)(1D))).V, ((V)("io"))), "wait", ref _mc2043[671], ((V)(200D))), "to", ref _mc2043[672], ((V)(200D)), NewObj(1).PutK(GetC(k_2041, "wink", ref _ic2042[107]), ((V)(0D))).V, ((V)("io")));
Call(eyeLick_1071, V.Undef, t_2038, s_2039);
return default;
}, 2, "eye", true), Fn((V _arrowThis2052, int _argc2044, V t_2050, V s_2051, V _a2048, V _a2049, V[] _rest2045) => {
Call(leanIn_1049, V.Undef, t_2050, s_2051);
return default;
}, 2, "cheek", true), Fn((V _arrowThis2061, int _argc2053, V t_2059, V s_2060, V _a2057, V _a2058, V[] _rest2054) => {
MC[] _mc2062 = _mc;
InvokeC(t_2059, "to", ref _mc2062[673], ((V)(200D)), Lit(ref _sh[615], _ln[615], ((V)(0.1))), ((V)("o")));
Call(giggle_1043, V.Undef, t_2059, ((V)(2D)), ((V)(0.8)));
InvokeC(Invoke(t_2059, "osc", ((V)(600D)), ((V)(4D)), Lit(ref _sh[617], _ln[617], ((V)(20D))), Lit(ref _sh[618], _ln[618], ((V)((-20D)))), ((V)("io"))), "to", ref _mc2062[674], ((V)(100D)), Lit(ref _sh[616], _ln[616], ((V)(0D))));
return default;
}, 2, "belly", true), Fn((V _arrowThis2071, int _argc2063, V t_2069, V s_2070, V _a2067, V _a2068, V[] _rest2064) => {
MC[] _mc2072 = _mc;
InvokeC(t_2069, "to", ref _mc2072[675], ((V)(300D)), Lit(ref _sh[619], _ln[619], ((V)((ToNum(s_2070) * 4D))), ((V)(((-ToNum(s_2070)) * 20D)))), ((V)("io")));
Call(see_1041, V.Undef, t_2069, ((V)("side")), s_2070, ((V)(300D)));
Call(unsee_1042, V.Undef, t_2069, ((V)(400D)));
InvokeC(t_2069, "to", ref _mc2072[676], ((V)(300D)), Lit(ref _sh[620], _ln[620], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "side", true), Fn((V _arrowThis2081, int _argc2073, V t_2079, V s_2080, V _a2077, V _a2078, V[] _rest2074) => {
MC[] _mc2084 = _mc;
IC[] _ic2083 = _ic;
V k_2082 = default;
k_2082 = Call(S_1032, V.Undef, s_2080);
InvokeC(Invoke(InvokeC(t_2079, "to", ref _mc2084[677], ((V)(260D)), NewObj(1).PutK(GetC(k_2082, "foot", ref _ic2083[112]), ((V)(3D))).V, ((V)("io"))), "osc", ((V)(500D)), ((V)(3D)), NewObj(1).PutK(GetC(k_2082, "foot", ref _ic2083[110]), ((V)(3.5))).V, NewObj(1).PutK(GetC(k_2082, "foot", ref _ic2083[111]), ((V)(2.5))).V, ((V)("io"))), "to", ref _mc2084[678], ((V)(260D)), NewObj(1).PutK(GetC(k_2082, "foot", ref _ic2083[109]), ((V)(0D))).V, ((V)("io")));
Call(see_1041, V.Undef, t_2079, ((V)("foot")), s_2080, ((V)(200D)));
Call(unsee_1042, V.Undef, t_2079);
return default;
}, 2, "foot", true), Fn((V _arrowThis2093, int _argc2085, V t_2091, V s_2092, V _a2089, V _a2090, V[] _rest2086) => {
MC[] _mc2094 = _mc;
InvokeC(Invoke(t_2091, "osc", ((V)(800D)), ((V)(10D)), Lit(ref _sh[622], _ln[622], ((V)(12D))), Lit(ref _sh[623], _ln[623], ((V)((-12D)))), ((V)("l"))), "to", ref _mc2094[679], ((V)(100D)), Lit(ref _sh[621], _ln[621], ((V)(0D))));
Call(see_1041, V.Undef, t_2091, ((V)("tail")), ((V)(1D)), ((V)(300D)));
Call(unsee_1042, V.Undef, t_2091, ((V)(400D)));
return default;
}, 2, "tail", true)));
TXT_1074 = Lit(ref _sh[635], _ln[635], Lit(ref _sh[626], _ln[626], ((V)("Her crest pops up, then she bows her head for more scratches.")), ((V)("That crest feather flicks up and back, she looks up and whistles.")), ((V)("Gently nibbles your finger with her beak, then a happy whistle.")), ((V)("Blinks hard with her crest going flat, a little head shake.")), ((V)("Leans her cheek into your finger, crest flat with bliss.")), ((V)("Fluffs up and giggles, crest flat.")), ((V)("Her wing flicks out and a feather drifts down; she looks at the spot.")), ((V)("Lifts that foot, looks down and gives a small whistle.")), ((V)("Her tail feathers wag, she looks back and her crest pops up."))), Lit(ref _sh[627], _ln[627], ((V)("Bobs down under your finger, looks up, two chirps.")), ((V)("Tilts his head to show off his stripes, then chirps.")), ((V)("Pecks your finger playfully - peck peck peck - a heart and a chirp.")), ((V)("Blinks, a quick bird head-snap away and back, a chirp.")), ((V)("Leans into your finger.")), ((V)("Puffs up giggling and flaps his wings.")), ((V)("His wing flicks out and a feather drifts down.")), ((V)("Lifts that foot and looks at it, chirp.")), ((V)("Tail flicks fast, he looks back and chirps."))), Lit(ref _sh[628], _ln[628], ((V)("Melts flat with her eyes shut and her ears spread - a happy bunny - then her nose twitches.")), ((V)("That long ear flicks back and springs up, then an ear shake.")), ((V)("Her nose twitches like crazy at your finger, then a little lick and a heart.")), ((V)("Blinks and rubs her eye with a paw.")), ((V)("Leans into your finger.")), ((V)("Giggles.")), ((V)("Looks at the spot, nose twitching.")), ((V)("THUMP - stamps that foot and looks down at it.")), ((V)("Her cotton tail wiggles, she looks back and giggles."))), Lit(ref _sh[629], _ln[629], ((V)("Shuts her eyes and leans into the pat.")), ((V)("That big round ear flicks back and forth.")), ((V)("Sniffs your finger and licks it.")), ((V)("Blinks and rubs her eye.")), ((V)("Leans into your finger.")), ((V)("So fluffy that a little dust puffs out when she giggles.")), ((V)("Pops straight up like popcorn.")), ((V)("Shakes that foot.")), ((V)("Her bushy tail swishes, she looks back and giggles."))), Lit(ref _sh[630], _ln[630], ((V)("Squeaks and ducks with her ears out.")), ((V)("That big pink ear flutters, she rubs it.")), ((V)("Sniff-sniff-sniff with her whiskers going, then a squeak.")), ((V)("Blinks and rubs her eye with a tiny paw.")), ((V)("Leans into your finger.")), ((V)("Giggles and squeaks.")), ((V)("Jumps with a squeak, eyes wide.")), ((V)("Shakes that foot and squeaks.")), ((V)("Her tail flicks fast, squeak! - she looks back."))), Lit(ref _sh[631], _ln[631], ((V)("Ducks with her head fluff standing up, then a quack.")), ((V)("Her head fluff wiggles, she giggles.")), ((V)("Nibbles your finger with her bill, quack.")), ((V)("Blinks, a little head shake.")), ((V)("Leans into your finger.")), ((V)("Giggles and flaps her wings.")), ((V)("Her wing flicks out and some fluff floats off.")), ((V)("Stomps that webbed foot - splash - and giggles.")), ((V)("Waggles her tail, looks back, quack."))), Lit(ref _sh[632], _ln[632], ((V)("Eyes shut, tongue out, his curly tail going.")), ((V)("His ear perks and he tilts his head, puzzled.")), ((V)("Snorts at your finger, then licks it: a heart.")), ((V)("Blinks hard and snorts.")), ((V)("Leans into your finger with his tongue out.")), ((V)("Belly rub! Giggles with his back legs kicking.")), ((V)("Looks at the spot and snorts.")), ((V)("Shakes that paw.")), ((V)("His curly tail wags like mad."))), Lit(ref _sh[633], _ln[633], ((V)("Happy dooks, bouncing.")), ((V)("His ear flicks, he looks up - dook dook.")), ((V)("Sniffs your finger and licks it.")), ((V)("Blinks and shakes his head.")), ((V)("Leans into your finger.")), ((V)("Super ticklish: giggles and dooks.")), ((V)("A sideways war-dance hop away from the poke.")), ((V)("Shakes that paw, then dooks.")), ((V)("His tail puffs and swishes, he looks back - dook."))), Lit(ref _sh[634], _ln[634], ((V)("Shuts his eyes with a big grin for a long happy moment.")), ((V)("Tilts his head slowly toward the poke and looks.")), ((V)("Tastes your finger with his tongue: a heart.")), ((V)("Blinks, then licks that eyeball clean.")), ((V)("Leans into your finger.")), ((V)("Giggles, tail swishing.")), ((V)("Curves away and looks at the spot, slowly.")), ((V)("Peels his sticky toes up and pats them back down.")), ((V)("Rattles the tip of his tail."))));
Call(build_1061, V.Undef, RE_1073, TXT_1074, BODY_1072);
return default;
}, 0, "boot", false)), V.Undef);
Call(Named(boot_2117 => Fn((V _self2095, int _argc2096, V _a2098, V _a2099, V _a2100, V _a2101, V[] _rest2097) => {
IC[] _ic2116 = _ic;
V R_2102 = default;
V o_2103 = default;
V jump_2104 = default;
V swing_2105 = default;
V popcorn_2106 = default;
V EAR_2107 = default;
V sniffF_2108 = default;
V lipLick_2109 = default;
V hearts_2110 = default;
V buildAll_2111 = default;
V chirp_2112 = default;
V quack_2113 = default;
V bob_2114 = default;
V CARDS_2115 = default;
if (_self2095.IsNullish) _self2095 = GlobalV;
R_2102 = GetC(GV("window", ref _ic2116[113]), "RiveRig", ref _ic2116[114]);
if ((((!(Truthy(R_2102)) || !(Truthy(GetC(R_2102, "EATKIT", ref _ic2116[115])))) || !(Truthy(GetC(R_2102, "pet2V", ref _ic2116[116])))) || !(Truthy(GetC(R_2102, "EATLIB", ref _ic2116[117]))))) {
Call(GV("setTimeout", ref _ic2116[118]), V.Undef, boot_2117.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_2102, "pet2EatV", ref _ic2116[119]))) {
return default;
}
SetC(R_2102, "pet2EatV", ((V)(1D)), ref _ic2116[120]);
{ V _t2118 = GetC(R_2102, "PETLIB", ref _ic2116[121]);
if (_t2118.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2118));
{ V _t2119 = Get(_t2118, "o");
o_2103 = _t2119; }
{ V _t2120 = Get(_t2118, "jump");
jump_2104 = _t2120; }
{ V _t2121 = Get(_t2118, "swing");
swing_2105 = _t2121; }
{ V _t2122 = Get(_t2118, "popcorn");
popcorn_2106 = _t2122; } }
{ V _t2123 = GetC(R_2102, "EATKIT", ref _ic2116[122]);
if (_t2123.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2123));
{ V _t2124 = Get(_t2123, "EAR");
EAR_2107 = _t2124; }
{ V _t2125 = Get(_t2123, "sniffF");
sniffF_2108 = _t2125; }
{ V _t2126 = Get(_t2123, "lipLick");
lipLick_2109 = _t2126; }
{ V _t2127 = Get(_t2123, "hearts");
hearts_2110 = _t2127; }
{ V _t2128 = Get(_t2123, "buildAll");
buildAll_2111 = _t2128; } }
Object_assign(EAR_2107, Lit(ref _sh[636], _ln[636], ((V)(1D)), ((V)(0D)), ((V)(1.2)), ((V)(0.9)), ((V)(1D)), ((V)(0.4)), ((V)(0.5)), ((V)(0.6)), ((V)(0D))));
chirp_2112 = Fn((V _arrowThis2137, int _argc2129, V t_2135, V a_2136, V _a2133, V _a2134, V[] _rest2130) => {
MC[] _mc2139 = _mc;
return InvokeC(InvokeC(InvokeC(t_2135, "to", ref _mc2139[680], ((V)(90D)), Lit(ref _sh[638], _ln[638], ((V)((0.5 * ToNum((a_2136 is var _t2138 && Truthy(_t2138) ? _t2138 : ((V)(1D))))))), ((V)(0.6)), ((V)(0.08))), ((V)("o"))), "e", ref _mc2139[681], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc2139[682], ((V)(140D)), Lit(ref _sh[637], _ln[637], ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
}, 2, "", true);
quack_2113 = Fn((V _arrowThis2147, int _argc2140, V t_2146, V _a2143, V _a2144, V _a2145, V[] _rest2141) => {
MC[] _mc2148 = _mc;
return InvokeC(InvokeC(InvokeC(t_2146, "to", ref _mc2148[683], ((V)(90D)), Lit(ref _sh[640], _ln[640], ((V)(0.65)), ((V)(1.1)), ((V)(0.12))), ((V)("o"))), "e", ref _mc2148[684], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc2148[685], ((V)(170D)), Lit(ref _sh[639], _ln[639], ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
}, 1, "", true);
bob_2114 = Fn((V _arrowThis2157, int _argc2149, V t_2155, V n_2156, V _a2153, V _a2154, V[] _rest2150) => {
MC[] _mc2160 = _mc;
{
double i_2158 = 0;
i_2158 = 0D;
while (true) {
if (!(Lt(((V)(i_2158)), n_2156))) break;
InvokeC(InvokeC(t_2155, "to", ref _mc2160[686], ((V)(100D)), Lit(ref _sh[642], _ln[642], ((V)((-0.14))), ((V)(0.02))), ((V)("o"))), "to", ref _mc2160[687], ((V)(150D)), Lit(ref _sh[641], _ln[641], ((V)(0.03)), ((V)(0D))), ((V)("io")));
i_2158++;
}
}
return InvokeC(t_2155, "to", ref _mc2160[688], ((V)(100D)), Lit(ref _sh[643], _ln[643], ((V)(0D))), ((V)("io")));
return default;
}, 2, "", true);
CARDS_2115 = Lit(ref _sh[711], _ln[711], Lit(ref _sh[649], _ln[649], ((V)(110D)), ((V)(1.2)), ((V)(0.5)), ((V)(1D)), ((V)("Crest up with interest, quick little beak nibbles; bobs her head and whistles when she likes it.")), Fn((V _arrowThis2168, int _argc2161, V t_2167, V _a2164, V _a2165, V _a2166, V[] _rest2162) => {
MC[] _mc2169 = _mc;
InvokeC(t_2167, "to", ref _mc2169[689], ((V)(160D)), Lit(ref _sh[644], _ln[644], ((V)((-20D))), ((V)((-20D)))), ((V)("o")));
Call(sniffF_2108, V.Undef, t_2167, ((V)(1D)));
return default;
}, 1, "pre", true), Fn((V _arrowThis2177, int _argc2170, V t_2176, V _a2173, V _a2174, V _a2175, V[] _rest2171) => {
MC[] _mc2178 = _mc;
return InvokeC(t_2176, "to", ref _mc2178[690], ((V)(250D)), Lit(ref _sh[645], _ln[645], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "post", true), Fn((V _arrowThis2186, int _argc2179, V t_2185, V _a2182, V _a2183, V _a2184, V[] _rest2180) => {
MC[] _mc2187 = _mc;
InvokeC(t_2185, "to", ref _mc2187[691], ((V)(160D)), Lit(ref _sh[646], _ln[646], ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(bob_2114, V.Undef, t_2185, ((V)(3D)));
Call(chirp_2112, V.Undef, t_2185);
return default;
}, 1, "yum", true), Fn((V _arrowThis2195, int _argc2188, V t_2194, V _a2191, V _a2192, V _a2193, V[] _rest2189) => {
MC[] _mc2196 = _mc;
Call(hearts_2110, V.Undef, t_2194, ((V)(2D)));
InvokeC(t_2194, "to", ref _mc2196[692], ((V)(200D)), Lit(ref _sh[647], _ln[647], ((V)(96D)), ((V)(96D)), ((V)((-26D))), ((V)((-26D)))), ((V)("o")));
Call(bob_2114, V.Undef, t_2194, ((V)(3D)));
InvokeC(t_2194, "to", ref _mc2196[693], ((V)(240D)), Lit(ref _sh[648], _ln[648], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(chirp_2112, V.Undef, t_2194);
return default;
}, 1, "love", true)), Lit(ref _sh[654], _ln[654], ((V)(90D)), ((V)(1.4)), ((V)(0.5)), ((V)(2D)), ((V)("Pecks at it super fast; chatters and bobs when he likes it.")), Fn((V _arrowThis2204, int _argc2197, V t_2203, V _a2200, V _a2201, V _a2202, V[] _rest2198) => {
MC[] _mc2205 = _mc;
Invoke(InvokeC(t_2203, "to", ref _mc2205[694], ((V)(140D)), Lit(ref _sh[652], _ln[652], ((V)(1D)), ((V)(1D))), ((V)("io"))), "osc", ((V)(700D)), ((V)(5D)), Lit(ref _sh[650], _ln[650], ((V)(0.4)), ((V)(0.6))), Lit(ref _sh[651], _ln[651], ((V)(0D)), ((V)(1D))), ((V)("o")));
Call(bob_2114, V.Undef, t_2203, ((V)(3D)));
return default;
}, 1, "yum", true), Fn((V _arrowThis2213, int _argc2206, V t_2212, V _a2209, V _a2210, V _a2211, V[] _rest2207) => {
Call(hearts_2110, V.Undef, t_2212, ((V)(2D)));
Call(jump_2104, V.Undef, t_2212, Lit(ref _sh[653], _ln[653], ((V)(6D)), ((V)(100D)), ((V)(160D)), ((V)(0.12)), ((V)(90D))));
Call(bob_2114, V.Undef, t_2212, ((V)(3D)));
Call(chirp_2112, V.Undef, t_2212);
return default;
}, 1, "love", true)), Lit(ref _sh[663], _ln[663], ((V)(95D)), ((V)(1.5)), ((V)(0.4)), ((V)("Sniffs it with her nose twitching, tiny quick bunny nibbles; binkies when she loves it.")), Fn((V _arrowThis2221, int _argc2214, V t_2220, V _a2217, V _a2218, V _a2219, V[] _rest2215) => {
Invoke(t_2220, "osc", ((V)(450D)), ((V)(3D)), Lit(ref _sh[655], _ln[655], ((V)(0.7)), ((V)(0.04))), Lit(ref _sh[656], _ln[656], ((V)(1D)), ((V)(0D))), ((V)("o")));
return default;
}, 1, "pre", true), Fn((V _arrowThis2229, int _argc2222, V t_2228, V _a2225, V _a2226, V _a2227, V[] _rest2223) => {
MC[] _mc2230 = _mc;
Invoke(InvokeC(t_2228, "to", ref _mc2230[695], ((V)(160D)), Lit(ref _sh[659], _ln[659], ((V)(1D)), ((V)(1D))), ((V)("io"))), "osc", ((V)(450D)), ((V)(3D)), Lit(ref _sh[657], _ln[657], ((V)(0.7))), Lit(ref _sh[658], _ln[658], ((V)(1D))), ((V)("o")));
return default;
}, 1, "yum", true), Fn((V _arrowThis2238, int _argc2231, V t_2237, V _a2234, V _a2235, V _a2236, V[] _rest2232) => {
Call(hearts_2110, V.Undef, t_2237, ((V)(2D)));
Call(jump_2104, V.Undef, t_2237, Lit(ref _sh[662], _ln[662], ((V)(12D)), ((V)(150D)), ((V)(240D)), ((V)(0.18)), ((V)(20D)), Lit(ref _sh[660], _ln[660], ((V)(10D)), ((V)(0.35)), ((V)(28D)), ((V)(28D)), ((V)(3.5))), Lit(ref _sh[661], _ln[661], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))));
return default;
}, 1, "love", true)), Lit(ref _sh[666], _ln[666], ((V)(85D)), ((V)(1.5)), ((V)(0.45)), ((V)(1D)), ((V)((-14D))), ((V)("Holds it up in both paws and nibbles it fast; popcorns when she loves it.")), Fn((V _arrowThis2246, int _argc2239, V t_2245, V _a2242, V _a2243, V _a2244, V[] _rest2240) => {
MC[] _mc2247 = _mc;
InvokeC(t_2245, "to", ref _mc2247[696], ((V)(160D)), Lit(ref _sh[664], _ln[664], ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(swing_2105, V.Undef, t_2245, ((V)(700D)), ((V)(3D)), Lit(ref _sh[665], _ln[665], ((V)(26D))));
return default;
}, 1, "yum", true), Fn((V _arrowThis2255, int _argc2248, V t_2254, V _a2251, V _a2252, V _a2253, V[] _rest2249) => {
Call(hearts_2110, V.Undef, t_2254, ((V)(2D)));
Call(popcorn_2106, V.Undef, t_2254, ((V)(13D)), ((V)(1D)), ((V)(520D)));
return default;
}, 1, "love", true)), Lit(ref _sh[673], _ln[673], ((V)(70D)), ((V)(1.8)), ((V)(0.4)), ((V)(2D)), ((V)((-14D))), ((V)("Holds it in her tiny paws and nibbles it super fast, whiskers going; squeaks when she likes it.")), Fn((V _arrowThis2263, int _argc2256, V t_2262, V _a2259, V _a2260, V _a2261, V[] _rest2257) => {
Invoke(t_2262, "osc", ((V)(500D)), ((V)(4D)), Lit(ref _sh[667], _ln[667], ((V)(0.7)), ((V)(0.05))), Lit(ref _sh[668], _ln[668], ((V)(1D)), ((V)(0D))), ((V)("o")));
return default;
}, 1, "pre", true), Fn((V _arrowThis2271, int _argc2264, V t_2270, V _a2267, V _a2268, V _a2269, V[] _rest2265) => {
MC[] _mc2272 = _mc;
InvokeC(InvokeC(InvokeC(t_2270, "to", ref _mc2272[697], ((V)(70D)), Lit(ref _sh[670], _ln[670], ((V)(0.4)), ((V)(0.55)), ((V)(1D)), ((V)(1D))), ((V)("o"))), "e", ref _mc2272[698], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc2272[699], ((V)(140D)), Lit(ref _sh[669], _ln[669], ((V)(0D)), ((V)(1D))), ((V)("io")));
Call(swing_2105, V.Undef, t_2270, ((V)(600D)), ((V)(3D)), Lit(ref _sh[671], _ln[671], ((V)(30D))));
return default;
}, 1, "yum", true), Fn((V _arrowThis2280, int _argc2273, V t_2279, V _a2276, V _a2277, V _a2278, V[] _rest2274) => {
MC[] _mc2282 = _mc;
IC[] _ic2281 = _ic;
Call(hearts_2110, V.Undef, t_2279, ((V)(2D)));
Call(jump_2104, V.Undef, t_2279, Lit(ref _sh[672], _ln[672], ((V)(8D)), ((V)(60D)), ((V)(180D)), ((V)(0.12)), ((V)(50D))));
InvokeC(GetC(CARDS_2115, "mimi", ref _ic2281[123]), "yum", ref _mc2282[700], t_2279);
return default;
}, 1, "love", true)), Lit(ref _sh[682], _ln[682], ((V)(100D)), ((V)(1.1)), ((V)(0.6)), ((V)(2D)), ((V)("Dabbles at it with her bill, gulps it down; quacks and waggles her tail when she likes it.")), Fn((V _arrowThis2290, int _argc2283, V t_2289, V _a2286, V _a2287, V _a2288, V[] _rest2284) => {
MC[] _mc2291 = _mc;
return InvokeC(InvokeC(t_2289, "to", ref _mc2291[701], ((V)(120D)), Lit(ref _sh[675], _ln[675], ((V)(0.2)), ((V)((-0.04)))), ((V)("o"))), "to", ref _mc2291[702], ((V)(200D)), Lit(ref _sh[674], _ln[674], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "post", true), Fn((V _arrowThis2299, int _argc2292, V t_2298, V _a2295, V _a2296, V _a2297, V[] _rest2293) => {
MC[] _mc2300 = _mc;
InvokeC(t_2298, "to", ref _mc2300[703], ((V)(140D)), Lit(ref _sh[676], _ln[676], ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(quack_2113, V.Undef, t_2298);
Call(swing_2105, V.Undef, t_2298, ((V)(700D)), ((V)(5D)), Lit(ref _sh[677], _ln[677], ((V)(32D))));
return default;
}, 1, "yum", true), Fn((V _arrowThis2308, int _argc2301, V t_2307, V _a2304, V _a2305, V _a2306, V[] _rest2302) => {
MC[] _mc2309 = _mc;
IC[] _ic2310 = _ic;
Call(hearts_2110, V.Undef, t_2307, ((V)(2D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_2307, "to", ref _mc2309[704], ((V)(100D)), Lit(ref _sh[681], _ln[681], ((V)(100D)), ((V)(100D))), ((V)("o"))), "to", ref _mc2309[705], ((V)(140D)), Lit(ref _sh[680], _ln[680], ((V)(25D)), ((V)(25D))), ((V)("io"))), "to", ref _mc2309[706], ((V)(100D)), Lit(ref _sh[679], _ln[679], ((V)(100D)), ((V)(100D))), ((V)("o"))), "to", ref _mc2309[707], ((V)(160D)), Lit(ref _sh[678], _ln[678], ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(GetC(CARDS_2115, "puddles", ref _ic2310[124]), "yum", ref _mc2309[708], t_2307);
return default;
}, 1, "love", true)), Lit(ref _sh[690], _ln[690], ((V)(130D)), ((V)(0.7)), ((V)(0.85)), ((V)(3D)), ((V)("Snorts at it excitedly and gobbles it in big messy bites; licks his nose and wiggles his butt when he likes it.")), Fn((V _arrowThis2318, int _argc2311, V t_2317, V _a2314, V _a2315, V _a2316, V[] _rest2312) => {
MC[] _mc2321 = _mc;
{
double i_2319 = 0;
i_2319 = 0D;
while (true) {
if (!((i_2319 < 2D))) break;
InvokeC(InvokeC(t_2317, "to", ref _mc2321[709], ((V)(80D)), Lit(ref _sh[684], _ln[684], ((V)(0.05)), ((V)(0.1)), ((V)(0.75))), ((V)("o"))), "to", ref _mc2321[710], ((V)(150D)), Lit(ref _sh[683], _ln[683], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io")));
i_2319++;
}
}
return default;
}, 1, "pre", true), Fn((V _arrowThis2329, int _argc2322, V t_2328, V _a2325, V _a2326, V _a2327, V[] _rest2323) => {
MC[] _mc2330 = _mc;
return InvokeC(InvokeC(InvokeC(t_2328, "to", ref _mc2330[711], ((V)(150D)), Lit(ref _sh[687], _ln[687], ((V)(1D)), ((V)(0.35)), ((V)(0.12))), ((V)("o"))), "to", ref _mc2330[712], ((V)(200D)), Lit(ref _sh[686], _ln[686], ((V)(0.4))), ((V)("io"))), "to", ref _mc2330[713], ((V)(150D)), Lit(ref _sh[685], _ln[685], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "post", true), Fn((V _arrowThis2338, int _argc2331, V t_2337, V _a2334, V _a2335, V _a2336, V[] _rest2332) => {
MC[] _mc2339 = _mc;
InvokeC(t_2337, "to", ref _mc2339[714], ((V)(150D)), Lit(ref _sh[688], _ln[688], ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(swing_2105, V.Undef, t_2337, ((V)(1000D)), ((V)(7D)), Lit(ref _sh[689], _ln[689], ((V)(1.4)), ((V)(4D)), ((V)(40D))));
return default;
}, 1, "yum", true), Fn((V _arrowThis2347, int _argc2340, V t_2346, V _a2343, V _a2344, V _a2345, V[] _rest2341) => {
MC[] _mc2349 = _mc;
IC[] _ic2348 = _ic;
Call(hearts_2110, V.Undef, t_2346, ((V)(2D)));
InvokeC(GetC(CARDS_2115, "bean", ref _ic2348[125]), "yum", ref _mc2349[715], t_2346);
return default;
}, 1, "love", true)), Lit(ref _sh[701], _ln[701], ((V)(90D)), ((V)(1.2)), ((V)(0.6)), ((V)(2D)), ((V)("Grabs it quick, looks around in case anyone wants it, nibbles fast; dooks and bounces when he likes it.")), Fn((V _arrowThis2357, int _argc2350, V t_2356, V _a2353, V _a2354, V _a2355, V[] _rest2351) => {
MC[] _mc2358 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2356, "to", ref _mc2358[716], ((V)(90D)), Lit(ref _sh[695], _ln[695], ((V)((-0.8)))), ((V)("o"))), "to", ref _mc2358[717], ((V)(200D)), Lit(ref _sh[694], _ln[694], ((V)((-0.2)))), ((V)("io"))), "to", ref _mc2358[718], ((V)(90D)), Lit(ref _sh[693], _ln[693], ((V)(0.8))), ((V)("o"))), "to", ref _mc2358[719], ((V)(220D)), Lit(ref _sh[692], _ln[692], ((V)(0.2))), ((V)("io"))), "to", ref _mc2358[720], ((V)(200D)), Lit(ref _sh[691], _ln[691], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "pre", true), Fn((V _arrowThis2366, int _argc2359, V t_2365, V _a2362, V _a2363, V _a2364, V[] _rest2360) => {
MC[] _mc2367 = _mc;
InvokeC(t_2365, "to", ref _mc2367[721], ((V)(120D)), Lit(ref _sh[696], _ln[696], ((V)(0.35)), ((V)(1D)), ((V)(1D))), ((V)("o")));
{
double i_2368 = 0;
i_2368 = 0D;
while (true) {
if (!((i_2368 < 3D))) break;
InvokeC(InvokeC(t_2365, "to", ref _mc2367[722], ((V)(80D)), Lit(ref _sh[698], _ln[698], ((V)(1.6)), ((V)((-0.05)))), ((V)("o"))), "to", ref _mc2367[723], ((V)(90D)), Lit(ref _sh[697], _ln[697], ((V)(0D)), ((V)(0.04))), ((V)("i")));
i_2368++;
}
}
InvokeC(InvokeC(t_2365, "e", ref _mc2367[724], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc2367[725], ((V)(140D)), Lit(ref _sh[699], _ln[699], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true), Fn((V _arrowThis2377, int _argc2370, V t_2376, V _a2373, V _a2374, V _a2375, V[] _rest2371) => {
MC[] _mc2379 = _mc;
IC[] _ic2378 = _ic;
Call(hearts_2110, V.Undef, t_2376, ((V)(2D)));
Call(jump_2104, V.Undef, t_2376, Lit(ref _sh[700], _ln[700], ((V)(10D)), ((V)(100D)), ((V)(200D)), ((V)(0.14)), ((V)(50D)), ((V)(360D))));
InvokeC(GetC(CARDS_2115, "zippy", ref _ic2378[126]), "yum", ref _mc2379[726], t_2376);
return default;
}, 1, "love", true)), Lit(ref _sh[710], _ln[710], ((V)(170D)), ((V)(0.8)), ((V)(0.7)), ((V)(1D)), ((V)("Stalks it slowly with his tail tip twitching, a quick snap, slow chewing; licks his eye and grins when he likes it.")), Fn((V _arrowThis2387, int _argc2380, V t_2386, V _a2383, V _a2384, V _a2385, V[] _rest2381) => {
MC[] _mc2388 = _mc;
InvokeC(Invoke(InvokeC(t_2386, "to", ref _mc2388[727], ((V)(300D)), Lit(ref _sh[705], _ln[705], ((V)((-0.08))), ((V)(0.5))), ((V)("io"))), "osc", ((V)(700D)), ((V)(7D)), Lit(ref _sh[703], _ln[703], ((V)(10D))), Lit(ref _sh[704], _ln[704], ((V)((-6D)))), ((V)("l"))), "to", ref _mc2388[728], ((V)(100D)), Lit(ref _sh[702], _ln[702], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "pre", true), Fn((V _arrowThis2396, int _argc2389, V t_2395, V _a2392, V _a2393, V _a2394, V[] _rest2390) => {
return Call(lipLick_2109, V.Undef, t_2395);
}, 1, "post", true), Fn((V _arrowThis2404, int _argc2397, V t_2403, V _a2400, V _a2401, V _a2402, V[] _rest2398) => {
MC[] _mc2405 = _mc;
InvokeC(InvokeC(InvokeC(t_2403, "to", ref _mc2405[729], ((V)(300D)), Lit(ref _sh[708], _ln[708], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc2405[730], ((V)(120D)), Lit(ref _sh[707], _ln[707], ((V)(1D)), ((V)(0.3)), ((V)(0.18)), ((V)(8D)), ((V)(1D))), ((V)("o"))), "to", ref _mc2405[731], ((V)(180D)), Lit(ref _sh[706], _ln[706], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(swing_2105, V.Undef, t_2403, ((V)(1400D)), ((V)(3D)), Lit(ref _sh[709], _ln[709], ((V)(30D))));
return default;
}, 1, "yum", true), Fn((V _arrowThis2413, int _argc2406, V t_2412, V _a2409, V _a2410, V _a2411, V[] _rest2407) => {
MC[] _mc2415 = _mc;
IC[] _ic2414 = _ic;
Call(hearts_2110, V.Undef, t_2412, ((V)(2D)));
InvokeC(GetC(CARDS_2115, "mango", ref _ic2414[127]), "yum", ref _mc2415[732], t_2412);
return default;
}, 1, "love", true)));
Call(buildAll_2111, V.Undef, CARDS_2115);
return default;
}, 0, "boot", false)), V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
