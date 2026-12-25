// house-moves.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_moves_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        // cl (house-moves.js:173), called directly
        static double H726(double v_729, double a_727, double b_728) { return ((v_729 < a_727) ? a_727 : ((v_729 > b_728) ? b_728 : v_729)); }
        // r2 (house-moves.js:173), called directly
        static double H732(double v_733) { return (Round((v_733 * 100D)) / 100D); }
        // ss (house-moves.js:95), called directly
        static double H1423(double x_1424) { return ((x_1424 <= 0D) ? 0D : ((x_1424 >= 1D) ? 1D : ((x_1424 * x_1424) * (3D - (2D * x_1424))))); }
        // win (house-moves.js:476), called directly
        static double H1419(double tl_1420, double a_1421, double b_1425, double e_1422) { return Min(H1423(((tl_1420 - a_1421) / e_1422)), H1423(((b_1425 - tl_1420) / e_1422))); }
        // lerp (house-moves.js:532), called directly
        static double H1796(double a_1797, double b_1798, double u_1799) { return (a_1797 + ((b_1798 - a_1797) * u_1799)); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("^#[0-9a-f]{6}$", "i");
_ic = NewIC(1047);
_mc = NewMC(1029);
_sh = new Shape[896];
_ln = new string[][] {
new string[] { "loop" },
new string[] { "dur" },
new string[] { "k", "ev", "emit" },
new string[] { "next", "blend", "look" },
new string[] { "lift", "sq" },
new string[] { "lift" },
new string[] { "lift", "sq", "hap" },
new string[] { "sq", "lift", "open" },
new string[] { "sq", "lift" },
new string[] { "lift", "sq", "tilt" },
new string[] { "lift", "sq", "tilt", "open" },
new string[] { "sq", "tilt" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "sq" },
new string[] { "sq", "spin", "lift" },
new string[] { "sq" },
new string[] { "lift", "sq", "spin" },
new string[] { "lift", "sq", "spin", "footL", "footR" },
new string[] { "sq" },
new string[] { "sq", "lift" },
new string[] { "lift", "sq" },
new string[] { "footR", "lift", "tilt", "armR", "sq" },
new string[] { "footL", "footR", "lift", "tilt", "armL", "armR" },
new string[] { "footL", "lift", "tilt", "armL" },
new string[] { "sq" },
new string[] { "lift", "lean", "sq" },
new string[] { "lift", "lean", "sq" },
new string[] { "sq", "lean" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq", "footL", "footR", "armL", "armR" },
new string[] { "sq", "footL", "footR", "armL", "armR" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq", "tilt" },
new string[] { "lift", "sq", "tilt" },
new string[] { "sq", "tilt" },
new string[] { "lift", "sq", "footL", "footR", "armL", "armR" },
new string[] { "lift", "sq", "footL", "footR", "armL", "armR" },
new string[] { "sq", "pitch", "lean", "sit" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq", "tilt" },
new string[] { "lift", "sq", "tilt" },
new string[] { "sq", "tilt" },
new string[] { "lift", "sq", "footL", "footR", "armL", "armR" },
new string[] { "lift", "sq", "footL", "footR", "armL", "armR" },
new string[] { "sq", "pitch", "lean", "sit" },
new string[] { "sq", "lift" },
new string[] { "next", "blend" },
new string[] { "breathe", "look", "blend" },
new string[] { "breathe", "look", "blend" },
new string[] { "tilt", "lean", "x", "htilt", "close", "smile", "hap", "blush" },
new string[] { "htilt", "x", "sq" },
new string[] { "htilt", "x", "sq" },
new string[] { "close" },
new string[] { "blush", "sqz", "hap", "close" },
new string[] { "breathe", "look", "blend" },
new string[] { "dnX" },
new string[] { "pitch" },
new string[] { "breathe", "look", "blend", "noBlink", "fx" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "spin", "footL", "footR", "x" },
new string[] { "spin", "footL", "footR", "x" },
new string[] { "close", "zz", "smile" },
new string[] { "spin" },
new string[] { "spin", "close", "zz", "smile" },
new string[] { "lx", "ly", "turn", "hLy", "armL" },
new string[] { "hLy", "armL", "sq" },
new string[] { "hLy", "armL", "sq" },
new string[] { "lx", "ly", "turn" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "qk", "zz", "drm", "close", "smile" },
new string[] { "sq" },
new string[] { "sq", "smile" },
new string[] { "hLy", "hRy", "armL", "armR", "qk", "ly" },
new string[] { "hLy", "hRy", "armL", "armR", "ly" },
new string[] { "x", "tilt" },
new string[] { "x", "tilt" },
new string[] { "close", "zz", "smile" },
new string[] { "close" },
new string[] { "close" },
new string[] { "next", "blend", "fx" },
new string[] { "close", "wide" },
new string[] { "close" },
new string[] { "close", "zz", "drm" },
new string[] { "pitch", "sq", "lift", "tilt", "htilt", "turn", "curl", "lean", "x", "footL", "footR", "qk", "close", "smile", "mw", "winkL" },
new string[] { "armL", "armR", "hLy", "hRy", "hLx", "hRx", "sq", "close", "open", "mw", "tongue", "pitch", "wide" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "armL", "armR", "hLy", "hRy", "hLx", "hRx", "sq", "open", "mw", "tongue", "pitch", "close", "tilt" },
new string[] { "hLx", "hRx", "hLy", "hRy", "armL", "armR", "close" },
new string[] { "hLx", "hRx", "hLy", "hRy" },
new string[] { "hLx", "hRx", "hLy", "hRy" },
new string[] { "armL", "armR", "close" },
new string[] { "smile", "hap" },
new string[] { "next", "blend", "fx" },
new string[] { "qk", "smile", "hap" },
new string[] { "footL", "footR", "open" },
new string[] { "qk", "footL", "footR", "open" },
new string[] { "footL", "footR", "qk" },
new string[] { "footL", "footR", "qk" },
new string[] { "x", "tilt", "sq", "lift" },
new string[] { "x", "tilt" },
new string[] { "x", "tilt" },
new string[] { "sq", "lift" },
new string[] { "x" },
new string[] { "x" },
new string[] { "sq", "lift" },
new string[] { "next", "blend", "fx" },
new string[] { "sit", "lift" },
new string[] { "sit", "pitch", "htilt", "lift" },
new string[] { "qk" },
new string[] { "sit", "lift" },
new string[] { "wag", "tilt", "x", "lift", "htilt" },
new string[] { "wag", "tilt", "x", "lift", "htilt" },
new string[] { "lift", "sq", "tilt", "armL", "armR" },
new string[] { "lift", "sq", "tilt", "armL", "armR" },
new string[] { "lift", "sq", "turn", "tilt" },
new string[] { "lift", "sq", "turn", "tilt" },
new string[] { "armL", "armR", "tilt", "x", "lift", "htilt", "footL", "footR" },
new string[] { "armL", "armR", "tilt", "x", "lift", "htilt", "footL", "footR" },
new string[] { "x", "tilt", "htilt", "earL", "earR", "sq", "close", "open" },
new string[] { "x", "tilt", "htilt", "earL", "earR", "sq", "close", "open" },
new string[] { "sq", "close", "wet", "lift" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift", "wide", "hap", "smile", "open", "close", "wet" },
new string[] { "x", "tilt", "htilt", "earL", "earR", "wet" },
new string[] { "wide", "hap", "smile", "open", "sq", "lift", "close" },
new string[] { "breathe", "look", "blend" },
new string[] { "lift", "wd", "fm" },
new string[] { "lift", "sq", "hap" },
new string[] { "wd", "fm" },
new string[] { "lift", "sq", "footL", "footR", "armL", "armR", "open" },
new string[] { "sq", "armL", "armR" },
new string[] { "lift", "sq", "footL", "footR", "sit", "wd", "armL", "armR" },
new string[] { "dk", "close", "open" },
new string[] { "close", "open", "smile", "dk" },
new string[] { "sq", "wide", "open" },
new string[] { "next", "blend" },
new string[] { "sk", "wd", "lift", "sq", "open", "armL", "armR" },
new string[] { "dk", "fh", "spg" },
new string[] { "wd", "fm", "wet" },
new string[] { "lift", "sq", "wd", "sit", "footL", "footR", "armL", "armR" },
new string[] { "sq", "armL", "armR" },
new string[] { "lift", "sq", "footL", "footR", "armL", "armR" },
new string[] { "next", "blend" },
new string[] { "shw" },
new string[] { "footR", "lift", "tilt", "ly", "pitch" },
new string[] { "footL", "footR", "lift", "tilt" },
new string[] { "footL", "lift", "tilt" },
new string[] { "sqz", "wide" },
new string[] { "x" },
new string[] { "x" },
new string[] { "wide", "sq", "open", "mw", "armL", "armR", "wet" },
new string[] { "stm", "open" },
new string[] { "sqz", "ly", "x", "open" },
new string[] { "next", "blend" },
new string[] { "stm", "close", "pitch" },
new string[] { "shw", "fh" },
new string[] { "footR", "lift" },
new string[] { "footL", "footR", "lift" },
new string[] { "footL", "lift" },
new string[] { "next", "blend" },
new string[] { "footL", "footR", "tilt", "wd", "sk", "armL", "armR", "sit", "open" },
new string[] { "wide", "sqz", "smile", "hap" },
new string[] { "x" },
new string[] { "x" },
new string[] { "wide", "sq", "footL", "footR", "tilt" },
new string[] { "sqz", "x" },
new string[] { "next", "blend" },
new string[] { "footL", "footR", "tilt", "wd", "sk", "dv", "armL", "armR", "sit", "pitch", "wet" },
new string[] { "footL", "footR", "tilt", "wd" },
new string[] { "next", "blend" },
new string[] { "sit", "sk" },
new string[] { "wet" },
new string[] { "next", "blend" },
new string[] { "breathe", "look", "blend" },
new string[] { "ear", "wag" },
new string[] { "footL", "footR", "lean", "hap" },
new string[] { "footL", "footR", "lean" },
new string[] { "ly", "pitch", "sq", "sqz", "hLy", "hRy", "hap", "smile" },
new string[] { "sq", "sqz", "hLy", "hRy" },
new string[] { "ly", "pitch" },
new string[] { "open", "hap", "lean" },
new string[] { "lean", "sq" },
new string[] { "lean", "sq" },
new string[] { "sqz", "hLx", "hRx", "hap", "open", "smile" },
new string[] { "sqz", "hLx", "hRx" },
new string[] { "next", "blend" },
new string[] { "x", "wide" },
new string[] { "x" },
new string[] { "x" },
new string[] { "footL", "footR", "sq", "pitch", "wide" },
new string[] { "open", "pitch" },
new string[] { "pitch", "hLy", "hRy", "open" },
new string[] { "hap", "smile" },
new string[] { "hap", "smile" },
new string[] { "sq", "lift" },
new string[] { "next", "blend" },
new string[] { "footR", "lift" },
new string[] { "footL", "footR" },
new string[] { "footL", "lift" },
new string[] { "hLx", "hRx" },
new string[] { "hLx", "hRx" },
new string[] { "armL", "armR", "hap", "smile", "sqz" },
new string[] { "sqz" },
new string[] { "next", "blend" },
new string[] { "breathe", "look", "blend" },
new string[] { "lean", "tilt", "sq", "armR" },
new string[] { "lean", "tilt", "sq", "armR", "pitch" },
new string[] { "armR", "lx", "ly" },
new string[] { "wide", "sqz", "open", "x" },
new string[] { "x" },
new string[] { "x" },
new string[] { "wide", "sq", "open", "mw", "armR" },
new string[] { "pitch", "ly", "sq", "armL", "armR", "sqz", "mw" },
new string[] { "armL", "armR", "htilt", "x" },
new string[] { "armL", "armR", "htilt", "x" },
new string[] { "lx" },
new string[] { "armL", "armR", "htilt", "x", "lx", "ly" },
new string[] { "wide", "open", "mw", "armL", "armR", "pitch", "ly", "lx", "sq" },
new string[] { "armR", "hRx", "hRy", "armL", "hLx", "hLy", "lift", "sq", "hap", "smile", "open", "wide" },
new string[] { "sq" },
new string[] { "lift", "sq" },
new string[] { "x", "tilt" },
new string[] { "x", "tilt", "armR", "open" },
new string[] { "next", "blend" },
new string[] { "breathe", "look", "blend" },
new string[] { "sq" },
new string[] { "shd" },
new string[] { "sqz" },
new string[] { "shd", "sqz", "smile" },
new string[] { "armR", "shd", "smile" },
new string[] { "next", "blend" },
new string[] { "shd", "wide" },
new string[] { "armR" },
new string[] { "shd", "shu", "close" },
new string[] { "armL", "armR", "hLy", "hRy", "hLx", "hRx", "sq", "close", "open", "pitch", "smile" },
new string[] { "armL", "armR", "hLy", "hRy", "hLx", "hRx", "sq", "close", "open", "pitch", "wide" },
new string[] { "sq", "lift" },
new string[] { "next", "blend" },
new string[] { "footL", "footR", "lift", "tilt", "armL", "armR", "pitch", "ly" },
new string[] { "sit", "sq", "lift", "footL", "footR", "tilt", "armL", "armR", "pitch", "ly" },
new string[] { "pitch", "ly", "wide", "open", "mw" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy", "hap", "smile", "open", "mw", "pitch", "ly", "wide" },
new string[] { "lift", "x", "lean", "pitch", "earL", "earR", "footL", "footR", "sq" },
new string[] { "lift", "sq", "x", "lean" },
new string[] { "lift", "sq" },
new string[] { "sit", "sq", "lift", "armL", "armR", "earL", "earR", "footL", "footR", "pitch" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sqz", "hap", "smile", "open", "armL", "armR", "hLx", "hRx", "hLy", "hRy", "wide", "mw" },
new string[] { "next", "blend" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "sq", "lift" },
new string[] { "next", "blend" },
new string[] { "sq" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "sq", "lift" },
new string[] { "hap", "smile" },
new string[] { "sq", "lift" },
new string[] { "next", "blend" },
new string[] { "armR", "lx", "ly", "pitch", "smile" },
new string[] { "armR", "hRy", "tilt", "lean" },
new string[] { "hRy", "htilt" },
new string[] { "hRy", "htilt" },
new string[] { "armR", "tilt", "lean" },
new string[] { "armL", "armR", "hap", "smile", "sqz", "htilt", "ly" },
new string[] { "sqz", "close" },
new string[] { "next", "blend" },
new string[] { "armL", "armR", "pitch", "ly", "smile", "puff" },
new string[] { "breathe" },
new string[] { "sit", "lift" },
new string[] { "sit", "pitch", "htilt", "lift" },
new string[] { "qk", "zz", "drm", "close", "mw", "smile", "hap", "open", "shd", "shu", "puff" },
new string[] { "breathe", "noBlink" },
new string[] { "breathe" },
new string[] { "armL", "armR", "pitch", "ly", "smile", "hap" },
new string[] { "sq", "footL", "footR" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "next", "blend" },
new string[] { "armR", "armL", "pitch", "ly", "lx", "smile", "puff" },
new string[] { "hLx", "hLy" },
new string[] { "hRx", "hRy" },
new string[] { "arm", "hx", "hy", "ear", "foot", "wink" },
new string[] { "arm", "hx", "hy", "ear", "foot", "wink" },
new string[] { "footL", "footR", "lean" },
new string[] { "footL", "footR", "lean" },
new string[] { "lx", "turn", "htilt" },
new string[] { "lx", "turn", "htilt" },
new string[] { "sq", "pitch", "open", "mw", "close", "armL", "armR", "hLy", "hRy", "tongue", "tilt" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "sq", "pitch", "open", "mw", "close", "armL", "armR", "hLy", "hRy", "tongue" },
new string[] { "sq", "close" },
new string[] { "footL", "footR", "sq" },
new string[] { "footL", "footR", "sq" },
new string[] { "hap", "smile" },
new string[] { "x", "tilt" },
new string[] { "x", "tilt" },
new string[] { "hap", "smile" },
new string[] { "htilt", "lean" },
new string[] { "htilt", "lean" },
new string[] { "smile", "close", "hap" },
new string[] { "earL" },
new string[] { "earL" },
new string[] { "earR" },
new string[] { "earR" },
new string[] { "earR" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "hap", "smile" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "hap", "smile", "open" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "pitch", "close", "wide" },
new string[] { "close", "pitch" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "armL", "armR", "hLy", "hRy", "sq", "close", "open", "pitch", "footL", "footR" },
new string[] { "sq", "lift", "close", "open", "smile" },
new string[] { "sq", "lift", "close", "open" },
new string[] { "close", "wide", "pitch", "htilt" },
new string[] { "pitch" },
new string[] { "pitch" },
new string[] { "close", "pitch", "htilt" },
new string[] { "smile", "hap" },
new string[] { "sit", "sq", "lift", "pitch" },
new string[] { "sit", "sq", "lift", "pitch", "close", "smile", "hap", "armL", "armR", "footL", "footR", "tilt", "htilt", "lean" },
new string[] { "pip", "puff", "pearl" },
new string[] { "bubbly", "twinkle", "jelli", "finn", "aurora", "sealy", "shelly", "batty" },
new string[] { "puddi", "cakey", "maca", "melo", "choco", "chip", "twisty", "crois", "mochi", "frybo", "boba", "bunbun", "mallow", "dunkie", "scoop", "cuppy", "kernel", "bao", "chefbun" },
new string[] { "curl" },
new string[] { "curl" },
new string[] { "laughA", "nz" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "earL", "earR" },
new string[] { "wag" },
new string[] { "laughA", "laughB", "cheer", "nz" },
new string[] { "curl", "sq", "close", "armL", "armR", "hLy", "hRy", "hLx", "hRx" },
new string[] { "gasp" },
new string[] { "puff" },
new string[] { "puff" },
new string[] { "laugh", "gasp" },
new string[] { "blush" },
new string[] { "gasp" },
new string[] { "earL", "earR" },
new string[] { "cheer" },
new string[] { "sqz", "close", "open" },
new string[] { "tongue" },
new string[] { "laugh", "aww" },
new string[] { "close" },
new string[] { "wag" },
new string[] { "aww", "nz" },
new string[] { "sq" },
new string[] { "awwFx", "gasp" },
new string[] { "cheerFx" },
new string[] { "cheerFx" },
new string[] { "cheerFx" },
new string[] { "zap" },
new string[] { "zap" },
new string[] { "gasp", "cheer", "cheerFx" },
new string[] { "awwFx" },
new string[] { "puff" },
new string[] { "gasp", "cheerFx" },
new string[] { "cheerFx" },
new string[] { "spout" },
new string[] { "cheer", "cheerFx" },
new string[] { "sq" },
new string[] { "aww" },
new string[] { "cheerFx" },
new string[] { "cheerFx" },
new string[] { "fw" },
new string[] { "fw" },
new string[] { "cheer", "gasp" },
new string[] { "split" },
new string[] { "split" },
new string[] { "gasp", "cheer" },
new string[] { "melt" },
new string[] { "aww" },
new string[] { "chb" },
new string[] { "chb" },
new string[] { "laughA", "laughB" },
new string[] { "slurp" },
new string[] { "cheer" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "laughA", "laughB" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "laughA", "laughB", "cheerFx" },
new string[] { "open" },
new string[] { "clap" },
new string[] { "blo", "puff" },
new string[] { "gasp" },
new string[] { "hid" },
new string[] { "gasp" },
new string[] { "ocl" },
new string[] { "osp" },
new string[] { "gasp", "cheer" },
new string[] { "tlf" },
new string[] { "cheer" },
new string[] { "glow" },
new string[] { "cheer", "cheerFx" },
new string[] { "crw" },
new string[] { "cheer" },
new string[] { "pp" },
new string[] { "gasp" },
new string[] { "stw" },
new string[] { "gasp" },
new string[] { "sqz" },
new string[] { "aww" },
new string[] { "fzz" },
new string[] { "gasp" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "laughA", "laughB" },
new string[] { "blush" },
new string[] { "aww" },
new string[] { "brf", "wsp" },
new string[] { "gasp" },
new string[] { "wfl" },
new string[] { "cheer", "cheerFx" },
new string[] { "cheerFx" },
new string[] { "close" },
new string[] { "aww" },
new string[] { "tfl", "wide" },
new string[] { "gasp" },
new string[] { "mfl" },
new string[] { "mfl" },
new string[] { "gasp", "cheer" },
new string[] { "tfl" },
new string[] { "gasp" },
new string[] { "earL", "earR" },
new string[] { "gasp" },
new string[] { "cb" },
new string[] { "cb" },
new string[] { "laughA", "laughB" },
new string[] { "blm" },
new string[] { "cheer" },
new string[] { "flL", "flR" },
new string[] { "gasp" },
new string[] { "gho" },
new string[] { "gasp" },
new string[] { "wfl" },
new string[] { "cheer", "cheerFx" },
new string[] { "fzz" },
new string[] { "gasp" },
new string[] { "cheerFx" },
new string[] { "jig" },
new string[] { "jig" },
new string[] { "laughA", "laughB" },
new string[] { "cfl" },
new string[] { "cfl" },
new string[] { "gasp", "cheer" },
new string[] { "wsp" },
new string[] { "wsp", "wfl" },
new string[] { "gasp", "cheer" },
new string[] { "glo", "gwh" },
new string[] { "cheer" },
new string[] { "cheerFx" },
new string[] { "sq" },
new string[] { "laughA" },
new string[] { "sq" },
new string[] { "aww" },
new string[] { "cheerFx" },
new string[] { "armL", "armR" },
new string[] { "gasp" },
new string[] { "cheerFx" },
new string[] { "cheerFx" },
new string[] { "armL", "hLy", "hLx" },
new string[] { "gasp" },
new string[] { "wide", "open" },
new string[] { "pitch", "sq", "wide", "mw", "open", "ly" },
new string[] { "sq", "lift", "htilt" },
new string[] { "sq", "lift", "htilt" },
new string[] { "hap", "smile", "open", "sqz" },
new string[] { "wide", "open", "lift" },
new string[] { "armL", "armR", "wide", "open", "mw", "lift", "sq", "pitch" },
new string[] { "pitch", "ly", "open", "puff", "sq" },
new string[] { "open", "puff" },
new string[] { "open", "puff" },
new string[] { "pitch", "ly", "open", "sq" },
new string[] { "armL", "armR", "open", "puff", "pitch" },
new string[] { "open", "puff" },
new string[] { "open", "puff" },
new string[] { "armL", "armR", "open", "pitch" },
new string[] { "armL" },
new string[] { "armR", "puff", "open" },
new string[] { "open", "puff" },
new string[] { "open", "puff" },
new string[] { "armR", "open", "ly" },
new string[] { "armR", "ly" },
new string[] { "smile", "hap" },
new string[] { "hLx", "hRx" },
new string[] { "hLx", "hRx" },
new string[] { "armL", "armR", "hap", "smile", "open" },
new string[] { "armL", "armR", "close", "frown", "teary", "htilt", "mw" },
new string[] { "teary", "frown", "smile" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy", "hap", "smile", "open", "wide" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "sit", "sq", "lift", "pitch", "close", "mw", "smile", "htilt", "tilt", "armL", "armR", "footL", "footR", "lean", "hap", "open", "qk", "zz", "drm" },
new string[] { "sit", "sq", "lift", "pitch", "close", "mw", "smile", "htilt", "tilt", "turn", "curl", "lean", "armL", "armR", "footL", "footR", "hap", "open", "zz", "drm" },
new string[] { "fish", "bone", "apple", "nut", "flower", "carrot", "crown", "heart", "sun", "star", "bubble", "moon", "bolt", "rainbow", "cloud", "cup", "ketchup", "cheese", "cherry", "pearl", "cake", "shell", "leaf", "honey", "bamboo", "acorn", "drop", "snow", "candy", "fire", "berry" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "zz" },
new string[] { "sq", "lift", "open", "mw", "puff" },
new string[] { "sq", "lift", "open", "puff" },
new string[] { "zz" },
new string[] { "drm" },
new string[] { "open" },
new string[] { "open" },
new string[] { "drm", "smile", "hap", "htilt" },
new string[] { "sqz" },
new string[] { "sqz" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sqz" },
new string[] { "sqz" },
new string[] { "footL" },
new string[] { "footL" },
new string[] { "earR" },
new string[] { "earR" },
new string[] { "earR" },
new string[] { "x" },
new string[] { "x" },
new string[] { "htilt", "pitch", "sq", "smile" },
new string[] { "curl", "sq", "pitch", "htilt", "footL", "footR" },
new string[] { "zz" },
new string[] { "close", "winkL", "lx", "ly" },
new string[] { "close", "winkL", "lx", "ly", "zz" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "smile" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "turn", "tilt", "htilt", "lean", "sq" },
new string[] { "bed", "lie", "bean" },
new string[] { "sit", "sq", "lift", "sk", "wd", "fm", "dk", "dkx", "smile", "hap", "close", "pitch", "armL", "armR", "wet", "fh", "spg", "dv" },
new string[] { "sq", "lift", "sk", "tilt", "armL", "armR", "hLx", "hRx", "hLy", "hRy", "shw", "stm", "wet", "close", "smile", "hap", "pitch", "fh", "spg" },
new string[] { "sit", "sq", "lift", "sk", "wd", "pitch", "smile", "hap", "armL", "armR", "wet", "dv", "fm", "dk" },
new string[] { "sk", "wd", "armL", "armR", "pitch" },
new string[] { "sk", "wd", "armL", "armR" },
new string[] { "sk", "wd", "armL", "armR", "sq" },
new string[] { "paddle", "glide", "float", "bob" },
new string[] { "open" },
new string[] { "sk", "close", "smile", "open", "sq" },
new string[] { "spg", "sqz" },
new string[] { "hRy", "sqz" },
new string[] { "hRy", "sqz" },
new string[] { "armR", "fh" },
new string[] { "hRx", "htilt", "fh" },
new string[] { "hRx", "htilt", "fh" },
new string[] { "armR", "htilt", "close" },
new string[] { "spg" },
new string[] { "ly", "lx", "wide", "open", "mw" },
new string[] { "puff", "open", "mw" },
new string[] { "puff", "open", "close" },
new string[] { "hap", "sqz", "smile", "open" },
new string[] { "dkx" },
new string[] { "sqz", "smile" },
new string[] { "dkx", "hRx", "wide", "open", "hap" },
new string[] { "dkx" },
new string[] { "armR" },
new string[] { "lx", "ly", "turn", "htilt" },
new string[] { "hap", "smile", "open" },
new string[] { "sqz" },
new string[] { "armL", "armR", "hLy", "hRy", "lift", "sqz" },
new string[] { "armL", "armR", "hLy", "hRy", "lift" },
new string[] { "puff", "open", "fh", "pitch" },
new string[] { "puff", "ly", "open" },
new string[] { "sqz", "hap", "smile", "open" },
new string[] { "fh", "ly", "pitch", "wide" },
new string[] { "htilt", "x", "open" },
new string[] { "htilt", "x", "open" },
new string[] { "close", "smile", "open", "mw" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy", "fh" },
new string[] { "hLx", "hRx", "fh", "htilt" },
new string[] { "hLx", "hRx", "fh", "htilt" },
new string[] { "armL", "armR", "close", "smile" },
new string[] { "pitch", "close", "wide", "open" },
new string[] { "fh" },
new string[] { "open", "puff" },
new string[] { "open", "puff" },
new string[] { "pitch", "close", "open", "mw" },
new string[] { "htilt", "lean", "open" },
new string[] { "htilt", "lean", "open" },
new string[] { "armR", "close", "open", "mw" },
new string[] { "spin" },
new string[] { "spin", "close" },
new string[] { "sqz", "smile" },
new string[] { "sqz", "wide" },
new string[] { "x" },
new string[] { "x" },
new string[] { "wide", "sq", "open", "mw", "armL", "armR" },
new string[] { "lift", "tilt" },
new string[] { "lift", "tilt" },
new string[] { "pitch", "sk", "wd", "close", "smile", "armL", "armR", "hLy", "hRy", "tilt" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "lift", "sq" },
new string[] { "dv", "puff", "lift", "sq", "close", "wide", "open" },
new string[] { "dv", "sq" },
new string[] { "puff", "close", "wide" },
new string[] { "hap", "sqz", "smile" },
new string[] { "puff", "open", "mw" },
new string[] { "puff", "open" },
new string[] { "tub", "shower", "swim" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy", "smile", "hap" },
new string[] { "armL", "armR", "smile", "hap", "footL", "footR" },
new string[] { "sq", "lift", "pitch", "ly", "smile", "hap", "armR", "armL" },
new string[] { "open", "mw", "wide", "hap", "smile", "pitch", "footL", "footR" },
new string[] { "pitch", "close", "smile", "open", "footL", "footR", "htilt" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sqz", "hap", "smile", "wide", "ly", "open" },
new string[] { "pitch", "ly", "wide", "open", "mw", "sq" },
new string[] { "armR" },
new string[] { "armR" },
new string[] { "armR", "hRx", "hRy", "hap", "smile", "open", "htilt" },
new string[] { "sqz", "wide", "hap", "open" },
new string[] { "footL", "footR", "lean", "pitch" },
new string[] { "footL", "footR", "lean", "pitch" },
new string[] { "sqz", "smile", "mw", "open" },
new string[] { "sq", "htilt" },
new string[] { "sq", "htilt" },
new string[] { "hap", "sqz", "smile", "open", "blush" },
new string[] { "footL", "footR", "sq", "lift" },
new string[] { "footL", "footR", "sq", "lift" },
new string[] { "hap", "smile", "open" },
new string[] { "armR", "hRx", "hRy", "open", "mw", "hap", "smile", "wide", "htilt" },
new string[] { "hRx", "hRy" },
new string[] { "hRx", "hRy" },
new string[] { "hRx", "hRy" },
new string[] { "hRx", "hRy" },
new string[] { "lean" },
new string[] { "lean" },
new string[] { "pitch", "sq", "wide", "sqz", "smile", "mw", "hLy", "hRy" },
new string[] { "sqz", "hap", "smile", "open", "wide" },
new string[] { "pitch", "hLy", "hRy", "hLx", "hRx", "wide", "open", "mw" },
new string[] { "hRy" },
new string[] { "hRy" },
new string[] { "armR", "htilt", "lx", "ly", "smile", "close" },
new string[] { "swing", "ride" },
new string[] { "ly" },
new string[] { "hRx", "hRy" },
new string[] { "hRx", "hRy", "htilt" },
new string[] { "hRx", "hRy" },
new string[] { "hRx", "hRy", "htilt" },
new string[] { "hLy", "hLx" },
new string[] { "hLy", "hLx" },
new string[] { "hLy", "hLx" },
new string[] { "hLy", "hLx" },
new string[] { "armL", "htilt", "close" },
new string[] { "hRx", "hRy" },
new string[] { "hRx", "hRy" },
new string[] { "hRx", "hRy" },
new string[] { "hRx", "hRy" },
new string[] { "armR", "ly", "lx" },
new string[] { "hRy", "sq" },
new string[] { "armR", "lx" },
new string[] { "sq", "sqz", "hap", "smile", "open", "wide" },
new string[] { "sq", "hRy" },
new string[] { "ly", "pitch" },
new string[] { "armR", "hRy", "ly" },
new string[] { "armR", "hRy", "sq", "lx", "ly", "pitch", "wide", "open" },
new string[] { "hap", "smile", "sqz", "open", "htilt" },
new string[] { "lx", "ly", "htilt", "close", "hRy", "armR" },
new string[] { "open" },
new string[] { "open" },
new string[] { "open", "close", "mw" },
new string[] { "puff", "open", "mw" },
new string[] { "puff", "open" },
new string[] { "armR", "ly", "lx", "pitch" },
new string[] { "armR", "hRx", "hRy", "open", "mw", "puff", "sqz", "hap", "smile", "close" },
new string[] { "armR", "puff", "mw", "close", "lx", "ly" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "sq", "lift", "pitch", "ly", "lx", "smile", "hap", "armL", "armR", "footL", "footR", "lean", "tilt" },
new string[] { "sqz", "smile" },
new string[] { "hLx", "hRx", "hLy", "hRy" },
new string[] { "hLx", "hRx", "hLy", "hRy" },
new string[] { "hLy", "hRy", "armL", "armR", "ly" },
new string[] { "hLx", "hRx" },
new string[] { "hLx", "hRx" },
new string[] { "sqz", "close", "wide", "hap", "smile", "open", "sq", "htilt", "x" },
new string[] { "htilt", "x" },
new string[] { "htilt", "x" },
new string[] { "close", "sqz", "open", "sq" },
new string[] { "armL", "armR", "pitch", "ly", "close" },
new string[] { "armL", "armR", "hLx", "hRx" },
new string[] { "armL", "armR", "hLx", "hRx" },
new string[] { "hLy", "hRy", "armL", "armR" },
new string[] { "winkR", "sqz" },
new string[] { "winkR", "sqz" },
new string[] { "pitch", "ly", "smile", "hap", "htilt" },
new string[] { "smile", "hap" },
new string[] { "hLy", "hRy" },
new string[] { "hLy", "hRy" },
new string[] { "armL", "armR", "ly", "pitch" },
new string[] { "sq", "lift", "pitch", "ly", "lx", "armR", "armL", "open", "mw", "smile", "hap", "footL", "footR", "lean", "tilt", "puff" },
new string[] { "sqz" },
new string[] { "hRx", "htilt" },
new string[] { "hRx", "htilt" },
new string[] { "lx", "htilt", "armR", "hRy", "hRx", "mw" },
new string[] { "hRy" },
new string[] { "hRy" },
new string[] { "puff", "open" },
new string[] { "sq", "puff" },
new string[] { "sq", "puff" },
new string[] { "armR", "pitch", "ly", "open", "mw", "close" },
new string[] { "open", "sq" },
new string[] { "puff", "open", "mw", "sq" },
new string[] { "pitch", "ly", "puff", "open", "close" },
new string[] { "smile", "hap", "open", "mw", "wide", "pitch", "ly" },
new string[] { "pitch", "ly", "open", "sq" },
new string[] { "armL", "armR", "open", "pitch", "ly" },
new string[] { "armR", "open", "pitch", "ly" },
new string[] { "open", "puff", "sq" },
new string[] { "puff", "open" },
new string[] { "puff", "open" },
new string[] { "close", "smile", "open", "mw" },
new string[] { "puff", "close" },
new string[] { "puff", "close" },
new string[] { "armL", "pitch", "ly" },
new string[] { "hLx" },
new string[] { "hLx" },
new string[] { "armL", "ly", "pitch" },
new string[] { "tongue" },
new string[] { "tongue" },
new string[] { "tongue" },
new string[] { "armL", "close" },
new string[] { "smile", "hap", "sqz" },
new string[] { "sq", "lift", "pitch", "armL", "armR", "hLx", "hRx", "hLy", "hRy", "footL", "footR", "lean", "tilt", "x", "smile", "hap", "wide" },
new string[] { "tilt", "armL", "armR", "x" },
new string[] { "tilt", "armL", "armR", "x" },
new string[] { "wide" },
new string[] { "sq", "lift", "sqz", "open" },
new string[] { "sq", "lift", "armL", "armR", "hLy", "hRy", "pitch", "sqz" },
new string[] { "tilt", "lean", "armL", "armR", "htilt" },
new string[] { "tilt", "lean", "armL", "armR", "htilt", "smile" },
new string[] { "sq" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift", "armL", "armR", "open", "hap" },
new string[] { "sq", "lift" },
new string[] { "armR", "hRy", "open", "mw", "hap", "wide" },
new string[] { "armR" },
new string[] { "armR" },
new string[] { "sqz", "hap", "smile", "open" },
new string[] { "tilt", "x", "wide" },
new string[] { "tilt", "x" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "wide", "open", "mw", "tilt", "x" },
new string[] { "sq", "lift", "pitch", "armL", "armR", "footL", "footR", "lean", "tilt", "smile", "hap" },
new string[] { "sqz", "ly" },
new string[] { "armR", "armL", "lean", "tilt", "pitch" },
new string[] { "armR", "hRy", "armL", "lean", "tilt", "sqz", "open", "pitch" },
new string[] { "lean", "tilt", "open" },
new string[] { "wide", "pitch", "ly", "lean", "earL", "earR" },
new string[] { "hRy" },
new string[] { "hRy" },
new string[] { "armR", "hRy", "lean", "tilt", "wide", "open", "mw" },
new string[] { "hLx", "hLy" },
new string[] { "hLx", "hLy", "tilt" },
new string[] { "hLx", "hLy" },
new string[] { "hLx", "hLy", "tilt" },
new string[] { "armR", "hRy", "hRx", "armL", "hLy", "hLx", "lift", "sq", "lean", "tilt", "hap", "smile", "open", "wide" },
new string[] { "htilt", "lx", "ly", "armR", "open" },
new string[] { "sq" },
new string[] { "lift", "sq" },
new string[] { "smile" },
new string[] { "footL", "footR" },
new string[] { "footL", "footR" },
new string[] { "smile", "open", "mw" },
new string[] { "puff" },
new string[] { "puff" },
new string[] { "armR", "pitch" },
new string[] { "hLx", "hLy" },
new string[] { "hLx", "hLy" },
new string[] { "armL" },
new string[] { "shu", "wide", "lx", "ly", "sqz", "hap" },
new string[] { "sqz", "smile", "hap" },
new string[] { "shu", "wide", "lx", "ly", "pitch", "htilt", "close" },
new string[] { "sq", "lift", "pitch", "armL", "armR", "hLx", "hRx", "hLy", "hRy", "footL", "footR", "smile", "hap", "open" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "sq", "lift" },
new string[] { "hap", "open" },
new string[] { "sq", "lift", "armL", "armR", "footL", "footR" },
new string[] { "sq", "lift", "armL", "armR", "footL", "footR" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "lift", "armL", "armR", "hLx", "hRx", "hLy", "hRy", "footL", "footR", "open", "wide", "hap", "smile" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "sq" },
new string[] { "lift", "sq" },
new string[] { "lift", "armL", "armR", "hLx", "hRx", "hLy", "hRy", "footL", "footR", "wide" },
new string[] { "sq", "wide" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq", "hLx", "hRx", "hLy", "hRy", "armL", "armR", "footL", "footR", "close", "sqz", "wide", "open" },
new string[] { "lift", "sq", "armL", "armR", "footL", "footR", "close", "sqz" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "sq", "lift" },
new string[] { "sq", "sqz" },
new string[] { "lift", "sq" },
new string[] { "sit", "lift", "sq", "footL", "footR", "armL", "armR", "hLx", "hRx", "hLy", "hRy", "hap", "sqz" },
new string[] { "lift", "sq" },
new string[] { "sit", "sq", "lift", "footL", "footR", "armL", "armR", "open" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "sq", "lift" },
new string[] { "sq" },
new string[] { "spin" },
new string[] { "spin", "lift", "sq", "armL", "armR" },
new string[] { "sq", "lift", "spin", "armL", "armR", "hap", "open" },
new string[] { "sq", "lift" },
new string[] { "armR", "lean", "tilt", "lx", "ly" },
new string[] { "armR", "lean", "tilt", "lx", "ly" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "armL", "armR", "ly" },
new string[] { "armR", "lx", "ly", "tilt" },
new string[] { "armR", "lx", "ly", "tilt" },
new string[] { "armR", "sq" },
new string[] { "armR", "wide", "open", "sq" },
new string[] { "armR", "lx" },
new string[] { "sqz", "hap", "smile", "open", "wide" },
new string[] { "hLy", "hRy" },
new string[] { "hLy", "hRy" },
new string[] { "armL", "armR", "ly" },
new string[] { "hRy" },
new string[] { "armR", "ly" },
new string[] { "hRy", "armR", "hap", "smile", "open" },
new string[] { "armL", "armR", "pitch", "ly", "smile", "hap", "close", "htilt" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "frown", "sqz", "hap", "smile", "open", "wide", "lean" },
new string[] { "wide", "open", "mw", "pitch", "lean", "frown" },
new string[] { "armR", "lean", "lx", "ly" },
new string[] { "hRy" },
new string[] { "hRy" },
new string[] { "armR", "lean", "ly" },
new string[] { "sqz", "smile" },
new string[] { "sqz", "smile", "hap" },
new string[] { "wide", "open", "tilt" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "armL", "armR", "wide", "open", "mw", "lean" },
new string[] { "armL", "armR", "wide", "open", "mw", "pitch" },
new string[] { "hRx" },
new string[] { "hRx" },
new string[] { "armR", "lean", "lx", "ly" },
new string[] { "smile", "hap" },
new string[] { "hRy", "htilt" },
new string[] { "hRy", "htilt" },
new string[] { "lx", "ly", "wide", "smile" },
new string[] { "hRx", "tilt" },
new string[] { "hRx", "tilt" },
new string[] { "sqz", "smile" },
new string[] { "x" },
new string[] { "x" },
new string[] { "x" },
new string[] { "armR", "hRy", "wide", "open", "mw", "lean", "sq" },
new string[] { "sqz", "hap", "smile", "open", "wide" },
new string[] { "puff", "open" },
new string[] { "puff", "open" },
new string[] { "puff", "open", "mw" },
new string[] { "puff", "open", "lx" },
new string[] { "smile", "hap", "sqz", "puff" },
new string[] { "puff", "open" },
new string[] { "puff", "open" },
new string[] { "open", "puff" },
new string[] { "armR", "pitch", "lx", "ly", "open" },
new string[] { "sqz" },
new string[] { "sqz" },
new string[] { "armL", "lx" },
new string[] { "push" }
};
Call(Named(boot_2412 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc2804 = _mc;
IC[] _ic2411 = _ic;
V R_8 = default;
V REST_9 = default;
V o_10 = default;
V TL_11 = default;
V hand_12 = default;
V both_13 = default;
V SIDE_14 = default;
V keysOf_15 = default;
V BEAT_16 = default;
V SIT0_17 = default;
V LNG0_18 = default;
V seq_19 = default;
V sitdown_20 = default;
V enterMove_21 = default;
V exitMove_22 = default;
V standup_23 = default;
V hold_24 = default;
V ss_25 = default;
V TWO_26 = default;
V LAP_27 = default;
V RIGID_28 = default;
V WX_29 = default;
V WBEAT_30 = default;
V BUCKET_31 = default;
V popProp_32 = default;
V watchHold_33 = default;
V snug_34 = default;
V PROF_35 = default;
V build_36 = default;
double TAU_37 = 0;
V r2_38 = default;
V cl_39 = default;
V LIE0_40 = default;
V CURL0_41 = default;
V shade_42 = default;
V ci_43 = default;
V pa_44 = default;
V ICON_45 = default;
V quilt_46 = default;
V sleepFx_47 = default;
V ZB_48 = default;
V SORD_49 = default;
V sleepHold_50 = default;
V bedIn_51 = default;
V wakeUp_52 = default;
V bedOut_53 = default;
V BED_54 = default;
V bedBuild_55 = default;
V BATH0_56 = default;
V SHOW0_57 = default;
V SWIM0_58 = default;
V SWS_59 = default;
V stroke_60 = default;
V shakeDry_61 = default;
V TB_62 = default;
V SB0_63 = default;
V WB0_64 = default;
V WORD_65 = default;
V wHold_66 = default;
V tubIn_67 = default;
V tubOut_68 = default;
V showerIn_69 = default;
V showerOut_70 = default;
V swimIn_71 = default;
V swimOut_72 = default;
V WAT_73 = default;
V waterBuild_74 = default;
V SWG0_75 = default;
V RID0_76 = default;
V CK0_77 = default;
V PB_78 = default;
V RB_79 = default;
V PORD_80 = default;
V playHold_81 = default;
V playIn_82 = default;
V playOut_83 = default;
V CB_84 = default;
V SPOON_85 = default;
V PAN_86 = default;
V facing_87 = default;
V win_88 = default;
V cookProp_89 = default;
V cookIn_90 = default;
V cookHold_91 = default;
V fridgeMove_92 = default;
V PLY_93 = default;
V playBuild_94 = default;
V okp_95 = default;
V gnd_96 = default;
V rside_97 = default;
V cnt_98 = default;
V lerp_99 = default;
V G_100 = default;
V bHold_101 = default;
V SK0_102 = default;
V SKB_103 = default;
V BR0_104 = default;
V BRB_105 = default;
V brushProp_106 = default;
V DNB_107 = default;
V dineProp_108 = default;
V SF0_109 = default;
V SFB_110 = default;
V FS0_111 = default;
V FB_112 = default;
V fishProp_113 = default;
V SUNB_114 = default;
V SHADES_115 = default;
V sunProp_116 = default;
V sunIn_117 = default;
V sunOut_118 = default;
V slideMove_119 = default;
V TB0_120 = default;
V TBB_121 = default;
V bounceIn_122 = default;
V bounceOut_123 = default;
V DGB_124 = default;
V SAND_125 = default;
V SANDK_126 = default;
V SANDL_127 = default;
V PAIL_128 = default;
V SPADE_129 = default;
V digProp_130 = default;
V BLC_131 = default;
V BLL_132 = default;
V BLK_133 = default;
V BLB_134 = default;
V blocksProp_135 = default;
V CAN_136 = default;
V waterMove_137 = default;
V RSB_138 = default;
V roastProp_139 = default;
V BB_140 = default;
V bBuild_141 = default;
if (_self1.IsNullish) _self1 = GlobalV;
TL_11 = Fn((V _self142, int _argc143, V @base_149, V _a146, V _a147, V _a148, V[] _rest144) => {
V k_150 = default;
V ev_151 = default;
V em_152 = default;
V t_153 = default;
V bv_154 = default;
V T_155 = default;
if (_self142.IsNullish) _self142 = GlobalV;
k_150 = NewObj(0).V;
ev_151 = Arr();
em_152 = Arr();
t_153 = ((V)(0D));
@base_149 = (@base_149 is var _t156 && Truthy(_t156) ? _t156 : NewObj(0).V);
bv_154 = Fn((V _arrowThis164, int _argc157, V p_163, V _a160, V _a161, V _a162, V[] _rest158) => {
return (!GetK(@base_149, p_163).IsNullish ? GetK(@base_149, p_163) : (GetK(REST_9, p_163) is var _t165 && Truthy(_t165) ? _t165 : ((V)(0D))));
}, 1, "", true);
T_155 = NewObj(10).Put("B", @base_149).Getter("t", Fn((V _self166, int _argc167, V _a169, V _a170, V _a171, V _a172, V[] _rest168) => {
if (_self166.IsNullish) _self166 = GlobalV;
return t_153;
return default;
}, 0, "t", false)).Put("to", Fn((V _self173, int _argc174, V dt_180, V v_181, V ez_182, V _a179, V[] _rest175) => {
MC[] _mc187 = _mc;
if (_self173.IsNullish) _self173 = GlobalV;
{
foreach (V _k183 in ForInKeys(v_181)) {
V p_184 = default;
p_184 = _k183;
V L_185 = default;
L_185 = (GetK(k_150, p_184) is var _t186 && Truthy(_t186) ? _t186 : SetK(k_150, p_184, Arr(Arr(((V)(0D)), Call(bv_154, V.Undef, p_184)))));
if (Lt(GetI(GetIdx(L_185, (ToNum(GetLen(L_185)) - 1D)), 0), t_153)) {
PushC(L_185, ref _mc187[0], Arr(t_153, GetI(GetIdx(L_185, (ToNum(GetLen(L_185)) - 1D)), 1), ((V)("l"))));
}
}
}
t_153 = Add(t_153, dt_180);
{
foreach (V _k188 in ForInKeys(v_181)) {
V p_189 = default;
p_189 = _k188;
PushC(GetK(k_150, p_189), ref _mc187[1], Arr(t_153, GetK(v_181, p_189), (ez_182 is var _t190 && Truthy(_t190) ? _t190 : ((V)("io")))));
}
}
return T_155;
return default;
}, 3, "to", false)).Put("wait", Fn((V _self191, int _argc192, V dt_198, V _a195, V _a196, V _a197, V[] _rest193) => {
if (_self191.IsNullish) _self191 = GlobalV;
t_153 = Add(t_153, dt_198);
return T_155;
return default;
}, 1, "wait", false)).Put("at", Fn((V _self199, int _argc200, V x_206, V _a203, V _a204, V _a205, V[] _rest201) => {
if (_self199.IsNullish) _self199 = GlobalV;
t_153 = x_206;
return T_155;
return default;
}, 1, "at", false)).Put("e", Fn((V _self207, int _argc208, V _a210, V _a211, V _a212, V _a213, V[] _rest209) => {
MC[] _mc215 = _mc;
V a_214 = default;
if (_self207.IsNullish) _self207 = GlobalV;
a_214 = RestArgs(0, _argc208, _a210, _a211, _a212, _a213, _rest209);
PushC(ev_151, ref _mc215[2], new ArrBuilder().Add(t_153).Spread(a_214).V);
return T_155;
return default;
}, 1, "e", false)).Put("fx", Fn((V _self216, int _argc217, V n_223, V w_224, V c_225, V _a222, V[] _rest218) => {
MC[] _mc227 = _mc;
if (_self216.IsNullish) _self216 = GlobalV;
PushC(ev_151, ref _mc227[3], Arr(t_153, ((V)("emit")), n_223, (w_224 is var _t226 && Truthy(_t226) ? _t226 : ((V)("body"))), c_225));
return T_155;
return default;
}, 3, "fx", false)).Put("osc", Fn((V _self228, int _argc229, V dt_235, V n_236, V A_237, V Bv_238, V[] _rest230) => {
MC[] _mc245 = _mc;
double h_240 = 0;
V ez_239 = default;
if (_self228.IsNullish) _self228 = GlobalV;
ez_239 = (_argc229 > 4 ? _rest230[0] : V.Undef);
h_240 = ((ToNum(dt_235) / ToNum(n_236)) / 2D);
{
double i_241 = 0;
i_241 = 0D;
while (true) {
if (!(Lt(((V)(i_241)), n_236))) break;
InvokeC(InvokeC(T_155, "to", ref _mc245[4], ((V)(h_240)), A_237, (ez_239 is var _t244 && Truthy(_t244) ? _t244 : ((V)("io")))), "to", ref _mc245[5], ((V)(h_240)), Bv_238, (ez_239 is var _t243 && Truthy(_t243) ? _t243 : ((V)("io"))));
i_241++;
}
}
return T_155;
return default;
}, 5, "osc", false)).Put("back", Fn((V _self246, int _argc247, V dt_253, V keys_254, V ez_255, V _a252, V[] _rest248) => {
MC[] _mc266 = _mc;
V v_256 = default;
if (_self246.IsNullish) _self246 = GlobalV;
v_256 = NewObj(0).V;
InvokeC((keys_254 is var _t265 && Truthy(_t265) ? _t265 : Object_keys(k_150)), "forEach", ref _mc266[6], Fn((V _arrowThis264, int _argc257, V p_263, V _a260, V _a261, V _a262, V[] _rest258) => {
return SetK(v_256, p_263, Call(bv_154, V.Undef, p_263));
}, 1, "", true));
return InvokeC(T_155, "to", ref _mc266[7], (dt_253 is var _t267 && Truthy(_t267) ? _t267 : ((V)(400D))), v_256, ez_255);
return default;
}, 3, "back", false)).Put("out", Fn((V _self268, int _argc269, V x_275, V loop_276, V _a273, V _a274, V[] _rest270) => {
MC[] _mc288 = _mc;
if (_self268.IsNullish) _self268 = GlobalV;
{
foreach (V _k277 in ForInKeys(k_150)) {
V p_278 = default;
p_278 = _k277;
InvokeC(GetK(k_150, p_278), "sort", ref _mc288[8], Fn((V _arrowThis287, int _argc279, V a_285, V b_286, V _a283, V _a284, V[] _rest280) => {
return ((V)((ToNum(GetI(a_285, 0)) - ToNum(GetI(b_286, 0)))));
}, 2, "", true));
if (Truthy(loop_276)) {
V L_289 = default;
L_289 = GetK(k_150, p_278);
if (Lt(GetI(GetIdx(L_289, (ToNum(GetLen(L_289)) - 1D)), 0), t_153)) {
PushC(L_289, ref _mc288[9], Arr(t_153, GetI(GetI(L_289, 0), 1), ((V)("io"))));
}
}
}
}
InvokeC(ev_151, "sort", ref _mc288[10], Fn((V _arrowThis298, int _argc290, V a_296, V b_297, V _a294, V _a295, V[] _rest291) => {
return ((V)((ToNum(GetI(a_296, 0)) - ToNum(GetI(b_297, 0)))));
}, 2, "", true));
return Object_assign((Truthy(loop_276) ? Lit(ref _sh[0], _ln[0], t_153) : Lit(ref _sh[1], _ln[1], t_153)), Lit(ref _sh[2], _ln[2], k_150, ev_151, em_152), (x_275 is var _t299 && Truthy(_t299) ? _t299 : NewObj(0).V));
return default;
}, 2, "out", false)).V;
return T_155;
return default;
}, 1, "TL", false);
seq_19 = Fn((V _self300, int _argc301, V t_307, V list_308, V gap_309, V _a306, V[] _rest302) => {
MC[] _mc323 = _mc;
if (_self300.IsNullish) _self300 = GlobalV;
InvokeC(list_308, "forEach", ref _mc323[12], Fn((V _arrowThis318, int _argc310, V b_316, V i_317, V _a314, V _a315, V[] _rest311) => {
MC[] _mc319 = _mc;
InvokeC(t_307, "wait", ref _mc319[11], GetIdx(gap_309, (ToNum(i_317) % ToNum(GetLen(gap_309)))));
if (string.Equals(Typeof(b_316), "function")) {
Call(b_316, V.Undef, t_307);
} else {
V n_320 = default;
V a_321 = default;
{ Tup _t322 = (b_316.IsArr ? Tup.Of(b_316) : new Tup(b_316)).Listed();
n_320 = _t322.Get(0);
a_321 = _t322.Get(1);
}
InvokeK(BEAT_16, n_320, t_307, a_321);
}
return default;
}, 2, "", true));
return t_307;
return default;
}, 3, "seq", false);
sitdown_20 = Fn((V _self324, int _argc325, V B_331, V P_332, V _a329, V _a330, V[] _rest326) => {
MC[] _mc338 = _mc;
IC[] _ic336 = _ic;
V t_333 = default;
V all_334 = default;
V v_335 = default;
if (_self324.IsNullish) _self324 = GlobalV;
t_333 = Call(TL_11, V.Undef, REST_9);
all_334 = Call(keysOf_15, V.Undef, B_331);
Call(enterMove_21, V.Undef, t_333, B_331, (GetC(P_332, "dn", ref _ic336[0]) is var _t337 && Truthy(_t337) ? _t337 : ((V)("hop"))));
if (Truthy(GetC(P_332, "dnX", ref _ic336[1]))) {
InvokeC(P_332, "dnX", ref _mc338[13], t_333, B_331);
}
v_335 = NewObj(0).V;
InvokeC(all_334, "forEach", ref _mc338[14], Fn((V _arrowThis346, int _argc339, V p_345, V _a342, V _a343, V _a344, V[] _rest340) => {
return SetK(v_335, p_345, GetK(B_331, p_345));
}, 1, "", true));
InvokeC(t_333, "to", ref _mc338[15], ((V)(140D)), v_335, ((V)("io")));
return InvokeC(t_333, "out", ref _mc338[16], Lit(ref _sh[3], _ln[3], ((V)("sit")), ((V)(220D)), (true ? V.True : V.False)));
return default;
}, 2, "sitdown", false);
enterMove_21 = Fn((V _self347, int _argc348, V t_354, V B_355, V st_356, V _a353, V[] _rest349) => {
MC[] _mc362 = _mc;
IC[] _ic359 = _ic;
V L_357 = default;
V Q_358 = default;
if (_self347.IsNullish) _self347 = GlobalV;
L_357 = (GetC(B_355, "lift", ref _ic359[2]) is var _t360 && Truthy(_t360) ? _t360 : ((V)(0D)));
Q_358 = (GetC(B_355, "sq", ref _ic359[3]) is var _t361 && Truthy(_t361) ? _t361 : ((V)(0D)));
if (SEqS(st_356, "float")) {
InvokeC(InvokeC(InvokeC(t_354, "to", ref _mc362[17], ((V)(260D)), Lit(ref _sh[6], _ln[6], ((V)(3D)), ((V)((-0.04))), ((V)(0.4))), ((V)("o"))), "to", ref _mc362[18], ((V)(900D)), Call(o_10, V.Undef, B_355, Lit(ref _sh[5], _ln[5], Add(L_357, ((V)(0.6))))), ((V)("s"))), "to", ref _mc362[19], ((V)(320D)), Lit(ref _sh[4], _ln[4], L_357, Q_358), ((V)("io")));
} else {
if (SEqS(st_356, "flop")) {
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_354, "to", ref _mc362[20], ((V)(200D)), Lit(ref _sh[11], _ln[11], ((V)(0.1)), ((V)((-4D))))), "to", ref _mc362[21], ((V)(260D)), Lit(ref _sh[10], _ln[10], ((V)(6D)), ((V)((-0.08))), ((V)(6D)), ((V)(0.4))), ((V)("o"))), "to", ref _mc362[22], ((V)(220D)), Call(o_10, V.Undef, B_355, Lit(ref _sh[9], _ln[9], ((V)((ToNum(L_357) - 1D))), Add(Q_358, ((V)(0.16))), ((V)(0D)))), ((V)("i"))), "to", ref _mc362[23], ((V)(200D)), Lit(ref _sh[8], _ln[8], ((V)((ToNum(Q_358) - 0.03))), Add(L_357, ((V)(0.6)))), ((V)("o"))), "to", ref _mc362[24], ((V)(240D)), Lit(ref _sh[7], _ln[7], Q_358, L_357, (GetC(B_355, "open", ref _ic359[4]) is var _t363 && Truthy(_t363) ? _t363 : ((V)(0D)))), ((V)("io")));
} else {
if (SEqS(st_356, "bounce")) {
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_354, "to", ref _mc362[25], ((V)(160D)), Lit(ref _sh[18], _ln[18], ((V)(0.14)))), "to", ref _mc362[26], ((V)(240D)), Lit(ref _sh[17], _ln[17], ((V)(8D)), ((V)((-0.14)))), ((V)("o"))), "to", ref _mc362[27], ((V)(200D)), Call(o_10, V.Undef, B_355, Lit(ref _sh[16], _ln[16], L_357, Add(Q_358, ((V)(0.2))))), ((V)("i"))), "to", ref _mc362[28], ((V)(180D)), Lit(ref _sh[15], _ln[15], Add(L_357, ((V)(3D))), ((V)((ToNum(Q_358) - 0.08)))), ((V)("o"))), "to", ref _mc362[29], ((V)(170D)), Lit(ref _sh[14], _ln[14], L_357, Add(Q_358, ((V)(0.1)))), ((V)("i"))), "to", ref _mc362[30], ((V)(160D)), Lit(ref _sh[13], _ln[13], Add(L_357, ((V)(0.8))), ((V)((ToNum(Q_358) - 0.02)))), ((V)("o"))), "to", ref _mc362[31], ((V)(160D)), Lit(ref _sh[12], _ln[12], L_357, Q_358), ((V)("io")));
} else {
if (SEqS(st_356, "spin")) {
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_354, "to", ref _mc362[32], ((V)(160D)), Lit(ref _sh[23], _ln[23], ((V)(0.12)))), "to", ref _mc362[33], ((V)(380D)), Lit(ref _sh[22], _ln[22], ((V)(9D)), ((V)((-0.12))), ((V)(360D)), ((V)(2D)), ((V)(2D))), ((V)("o"))), "to", ref _mc362[34], ((V)(220D)), Call(o_10, V.Undef, B_355, Lit(ref _sh[21], _ln[21], ((V)((ToNum(L_357) - 0.4))), Add(Q_358, ((V)(0.12))), ((V)(360D)))), ((V)("i"))), "to", ref _mc362[35], ((V)(200D)), Lit(ref _sh[20], _ln[20], ((V)((ToNum(Q_358) - 0.02)))), ((V)("o"))), "to", ref _mc362[36], ((V)(180D)), Lit(ref _sh[19], _ln[19], Q_358, ((V)(360D)), L_357), ((V)("io")));
} else {
if (SEqS(st_356, "climb")) {
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_354, "to", ref _mc362[37], ((V)(220D)), Lit(ref _sh[28], _ln[28], ((V)(3D)), ((V)(1.5)), ((V)(2D)), ((V)(30D))), ((V)("io"))), "to", ref _mc362[38], ((V)(220D)), Lit(ref _sh[27], _ln[27], ((V)(0D)), ((V)(3D)), ((V)(4D)), ((V)((-2D))), ((V)(0D)), ((V)(30D))), ((V)("io"))), "to", ref _mc362[39], ((V)(200D)), Lit(ref _sh[26], _ln[26], ((V)(0D)), ((V)(5.5)), ((V)(0D)), ((V)(0D)), ((V)((-0.04)))), ((V)("o"))), "to", ref _mc362[40], ((V)(240D)), Call(o_10, V.Undef, B_355, Lit(ref _sh[25], _ln[25], ((V)((ToNum(L_357) - 0.4))), Add(Q_358, ((V)(0.1))))), ((V)("i"))), "to", ref _mc362[41], ((V)(200D)), Lit(ref _sh[24], _ln[24], Q_358, L_357), ((V)("io")));
} else {
if (SEqS(st_356, "slide")) {
InvokeC(InvokeC(InvokeC(InvokeC(t_354, "to", ref _mc362[42], ((V)(200D)), Lit(ref _sh[32], _ln[32], ((V)(0.08)), ((V)(2D)))), "to", ref _mc362[43], ((V)(420D)), Call(o_10, V.Undef, B_355, Lit(ref _sh[31], _ln[31], Add(L_357, ((V)(2D))), ((V)((-1.5))), ((V)((ToNum(Q_358) - 0.03))))), ((V)("o"))), "to", ref _mc362[44], ((V)(300D)), Lit(ref _sh[30], _ln[30], L_357, ((V)(0D)), Add(Q_358, ((V)(0.05)))), ((V)("io"))), "to", ref _mc362[45], ((V)(220D)), Lit(ref _sh[29], _ln[29], Q_358), ((V)("io")));
} else {
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_354, "to", ref _mc362[46], ((V)(160D)), Lit(ref _sh[37], _ln[37], ((V)(0.12)), ((V)(0D)), ((V)(0D)), ((V)((-8D))), ((V)((-8D)))), ((V)("io"))), "to", ref _mc362[47], ((V)(240D)), Lit(ref _sh[36], _ln[36], ((V)(7D)), ((V)((-0.12))), ((V)(2.2)), ((V)(2.2)), ((V)(40D)), ((V)(40D))), ((V)("o"))), "to", ref _mc362[48], ((V)(200D)), Call(o_10, V.Undef, B_355, Lit(ref _sh[35], _ln[35], ((V)((ToNum(L_357) - 0.6))), Add(Q_358, ((V)(0.12))))), ((V)("i"))), "to", ref _mc362[49], ((V)(200D)), Lit(ref _sh[34], _ln[34], ((V)((ToNum(Q_358) - 0.025))), Add(L_357, ((V)(0.4)))), ((V)("o"))), "to", ref _mc362[50], ((V)(200D)), Lit(ref _sh[33], _ln[33], Q_358, L_357), ((V)("io")));
}
}
}
}
}
}
return t_354;
return default;
}, 3, "enterMove", false);
exitMove_22 = Fn((V _self364, int _argc365, V t_371, V B_372, V st_373, V _a370, V[] _rest366) => {
MC[] _mc384 = _mc;
IC[] _ic385 = _ic;
V z_374 = default;
if (_self364.IsNullish) _self364 = GlobalV;
z_374 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_372), "forEach", ref _mc384[51], Fn((V _arrowThis382, int _argc375, V p_381, V _a378, V _a379, V _a380, V[] _rest376) => {
return SetK(z_374, p_381, (GetK(REST_9, p_381) is var _t383 && Truthy(_t383) ? _t383 : ((V)(0D))));
}, 1, "", true));
if (SEqS(st_373, "float")) {
InvokeC(InvokeC(t_371, "to", ref _mc384[52], ((V)(260D)), Lit(ref _sh[39], _ln[39], Add((GetC(B_372, "lift", ref _ic385[5]) is var _t386 && Truthy(_t386) ? _t386 : ((V)(0D))), ((V)(1D))), Add((GetC(B_372, "sq", ref _ic385[6]) is var _t387 && Truthy(_t387) ? _t387 : ((V)(0D))), ((V)(0.04)))), ((V)("io"))), "to", ref _mc384[53], ((V)(360D)), Call(o_10, V.Undef, z_374, Lit(ref _sh[38], _ln[38], ((V)(3D)), ((V)((-0.03))))), ((V)("o")));
} else {
if (SEqS(st_373, "flop")) {
InvokeC(InvokeC(InvokeC(t_371, "to", ref _mc384[54], ((V)(180D)), Lit(ref _sh[42], _ln[42], Add((GetC(B_372, "sq", ref _ic385[7]) is var _t388 && Truthy(_t388) ? _t388 : ((V)(0D))), ((V)(0.06))), ((V)(4D))), ((V)("io"))), "to", ref _mc384[55], ((V)(240D)), Call(o_10, V.Undef, z_374, Lit(ref _sh[41], _ln[41], ((V)(5D)), ((V)((-0.1))), ((V)((-3D))))), ((V)("o"))), "to", ref _mc384[56], ((V)(200D)), Lit(ref _sh[40], _ln[40], ((V)(0D)), ((V)(0.08)), ((V)(0D))), ((V)("i")));
} else {
InvokeC(InvokeC(InvokeC(t_371, "to", ref _mc384[57], ((V)(200D)), Lit(ref _sh[45], _ln[45], Add((GetC(B_372, "sq", ref _ic385[8]) is var _t389 && Truthy(_t389) ? _t389 : ((V)(0D))), ((V)(0.05))), ((V)((-0.12))), ((V)(0.8)), ((V)(0.6))), ((V)("io"))), "to", ref _mc384[58], ((V)(220D)), Call(o_10, V.Undef, z_374, Lit(ref _sh[44], _ln[44], ((V)(5D)), ((V)((-0.1))), ((V)(2D)), ((V)(2D)), ((V)(30D)), ((V)(30D)))), ((V)("o"))), "to", ref _mc384[59], ((V)(200D)), Lit(ref _sh[43], _ln[43], ((V)(0D)), ((V)(0.09)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
}
}
return t_371;
return default;
}, 3, "exitMove", false);
standup_23 = Fn((V _self390, int _argc391, V B_397, V P_398, V _a395, V _a396, V[] _rest392) => {
MC[] _mc413 = _mc;
IC[] _ic402 = _ic;
V t_399 = default;
V st_400 = default;
V z_401 = default;
if (_self390.IsNullish) _self390 = GlobalV;
t_399 = Call(TL_11, V.Undef, B_397);
st_400 = (GetC(P_398, "up", ref _ic402[9]) is var _t403 && Truthy(_t403) ? _t403 : ((V)("hop")));
z_401 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_397), "forEach", ref _mc413[60], Fn((V _arrowThis411, int _argc404, V p_410, V _a407, V _a408, V _a409, V[] _rest405) => {
return SetK(z_401, p_410, (GetK(REST_9, p_410) is var _t412 && Truthy(_t412) ? _t412 : ((V)(0D))));
}, 1, "", true));
if (SEqS(st_400, "float")) {
InvokeC(InvokeC(t_399, "to", ref _mc413[61], ((V)(260D)), Lit(ref _sh[47], _ln[47], Add((GetC(B_397, "lift", ref _ic402[10]) is var _t414 && Truthy(_t414) ? _t414 : ((V)(0D))), ((V)(1D))), Add((GetC(B_397, "sq", ref _ic402[11]) is var _t415 && Truthy(_t415) ? _t415 : ((V)(0D))), ((V)(0.04)))), ((V)("io"))), "to", ref _mc413[62], ((V)(360D)), Call(o_10, V.Undef, z_401, Lit(ref _sh[46], _ln[46], ((V)(3D)), ((V)((-0.03))))), ((V)("o")));
} else {
if (SEqS(st_400, "flop")) {
InvokeC(InvokeC(InvokeC(t_399, "to", ref _mc413[63], ((V)(180D)), Lit(ref _sh[50], _ln[50], Add((GetC(B_397, "sq", ref _ic402[12]) is var _t416 && Truthy(_t416) ? _t416 : ((V)(0D))), ((V)(0.06))), ((V)(4D))), ((V)("io"))), "to", ref _mc413[64], ((V)(240D)), Call(o_10, V.Undef, z_401, Lit(ref _sh[49], _ln[49], ((V)(5D)), ((V)((-0.1))), ((V)((-3D))))), ((V)("o"))), "to", ref _mc413[65], ((V)(200D)), Lit(ref _sh[48], _ln[48], ((V)(0D)), ((V)(0.08)), ((V)(0D))), ((V)("i")));
} else {
InvokeC(InvokeC(InvokeC(t_399, "to", ref _mc413[66], ((V)(200D)), Lit(ref _sh[53], _ln[53], Add((GetC(B_397, "sq", ref _ic402[13]) is var _t417 && Truthy(_t417) ? _t417 : ((V)(0D))), ((V)(0.05))), ((V)((-0.12))), ((V)(0.8)), ((V)(0.6))), ((V)("io"))), "to", ref _mc413[67], ((V)(220D)), Call(o_10, V.Undef, z_401, Lit(ref _sh[52], _ln[52], ((V)(5D)), ((V)((-0.1))), ((V)(2D)), ((V)(2D)), ((V)(30D)), ((V)(30D)))), ((V)("o"))), "to", ref _mc413[68], ((V)(200D)), Lit(ref _sh[51], _ln[51], ((V)(0D)), ((V)(0.09)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
}
}
if (Truthy(GetC(P_398, "upX", ref _ic402[14]))) {
InvokeC(P_398, "upX", ref _mc413[69], t_399, B_397);
}
InvokeC(t_399, "to", ref _mc413[70], ((V)(160D)), Lit(ref _sh[54], _ln[54], ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(t_399, "out", ref _mc413[71], Lit(ref _sh[55], _ln[55], ((V)("idle")), ((V)(160D))));
return default;
}, 2, "standup", false);
hold_24 = Fn((V _self418, int _argc419, V B_425, V beats_426, V gaps_427, V extra_428, V[] _rest420) => {
MC[] _mc439 = _mc;
V t_429 = default;
V v_430 = default;
if (_self418.IsNullish) _self418 = GlobalV;
t_429 = Call(TL_11, V.Undef, B_425);
v_430 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_425), "forEach", ref _mc439[72], Fn((V _arrowThis438, int _argc431, V p_437, V _a434, V _a435, V _a436, V[] _rest432) => {
return SetK(v_430, p_437, GetK(B_425, p_437));
}, 1, "", true));
InvokeC(t_429, "to", ref _mc439[73], ((V)(10D)), v_430);
Call(seq_19, V.Undef, t_429, beats_426, gaps_427);
InvokeC(t_429, "wait", ref _mc439[74], ((V)(1400D)));
return InvokeC(t_429, "out", ref _mc439[75], Call(o_10, V.Undef, Lit(ref _sh[56], _ln[56], ((V)(1D)), (true ? V.True : V.False), ((V)(520D))), (extra_428 is var _t440 && Truthy(_t440) ? _t440 : NewObj(0).V)), (true ? V.True : V.False));
return default;
}, 4, "hold", false);
watchHold_33 = Fn((V _self441, int _argc442, V B_448, V P_449, V key_450, V _a447, V[] _rest443) => {
MC[] _mc469 = _mc;
IC[] _ic478 = _ic;
V X_451 = default;
V two_452 = default;
V t_453 = default;
V v_454 = default;
V sig_455 = default;
V win_456 = default;
V bt_457 = default;
V gaps_458 = default;
V st_459 = default;
if (_self441.IsNullish) _self441 = GlobalV;
X_451 = (GetK(WX_29, key_450) is var _t460 && Truthy(_t460) ? _t460 : NewObj(0).V);
two_452 = (Truthy(GetK(LAP_27, key_450)) ? ((V)("lap")) : GetK(TWO_26, key_450));
t_453 = Call(TL_11, V.Undef, B_448);
v_454 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_448), "forEach", ref _mc469[76], Fn((V _arrowThis468, int _argc461, V p_467, V _a464, V _a465, V _a466, V[] _rest462) => {
return SetK(v_454, p_467, GetK(B_448, p_467));
}, 1, "", true));
InvokeC(t_453, "to", ref _mc469[77], ((V)(10D)), v_454);
sig_455 = InvokeC((GetC(P_449, "f", ref _ic478[15]) is var _t479 && Truthy(_t479) ? _t479 : Arr()), "find", ref _mc469[78], Fn((V _arrowThis477, int _argc470, V f_476, V _a473, V _a474, V _a475, V[] _rest471) => {
return (string.Equals(Typeof(f_476), "function") ? V.True : V.False);
}, 1, "", true));
win_456 = Arr();
bt_457 = Arr();
gaps_458 = (GetC(P_449, "gap", ref _ic478[16]) is var _t480 && Truthy(_t480) ? _t480 : Arr(((V)(1600D)), ((V)(2400D)), ((V)(1900D)), ((V)(2600D)), ((V)(2100D))));
InvokeC((GetC(X_451, "order", ref _ic478[20]) is var _t493 && Truthy(_t493) ? _t493 : Arr(((V)("leanin")), ((V)("laugh")), ((V)("popcorn")), ((V)("gasp")), ((V)("sig")), ((V)("clap")), ((V)("popcorn")), ((V)("aww")), ((V)("cheer")))), "forEach", ref _mc469[82], Fn((V _arrowThis489, int _argc481, V n_487, V i_488, V _a485, V _a486, V[] _rest482) => {
MC[] _mc491 = _mc;
IC[] _ic492 = _ic;
V a_490 = default;
InvokeC(t_453, "wait", ref _mc491[79], GetIdx(gaps_458, (ToNum(i_488) % ToNum(GetLen(gaps_458)))));
if (SEqS(n_487, "sig")) {
if (Truthy(sig_455)) {
Call(sig_455, V.Undef, t_453);
}
return default;
}
a_490 = GetC(t_453, "t", ref _ic492[17]);
InvokeK(WBEAT_30, n_487, t_453, X_451, two_452);
PushC(bt_457, ref _mc491[80], Arr(n_487, a_490, GetC(t_453, "t", ref _ic492[18])));
if (SEqS(n_487, "popcorn")) {
PushC(win_456, ref _mc491[81], Arr(a_490, GetC(t_453, "t", ref _ic492[19])));
}
return default;
}, 2, "", true));
InvokeC(t_453, "wait", ref _mc469[83], ((V)(1400D)));
st_459 = InvokeC(t_453, "out", ref _mc469[84], Lit(ref _sh[57], _ln[57], ((V)(1D)), (false ? V.True : V.False), ((V)(520D))), (true ? V.True : V.False));
SetC(st_459, "prop", Call(popProp_32, V.Undef, win_456, GetC(st_459, "loop", ref _ic478[21]), two_452), ref _ic478[22]);
SetC(st_459, "beats", bt_457, ref _ic478[23]);
return st_459;
return default;
}, 3, "watchHold", false);
snug_34 = Fn((V _self494, int _argc495, V B_501, V P_502, V s_503, V key_504, V[] _rest496) => {
MC[] _mc531 = _mc;
IC[] _ic518 = _ic;
V X_505 = default;
V K_506 = default;
V J_507 = default;
V la_508 = default;
V @short_509 = default;
double rg_510 = 0;
V SB_511 = default;
V t_512 = default;
V v_513 = default;
V NB_514 = default;
V bt_515 = default;
V st_516 = default;
if (_self494.IsNullish) _self494 = GlobalV;
X_505 = (GetK(WX_29, key_504) is var _t517 && Truthy(_t517) ? _t517 : NewObj(0).V);
K_506 = Call(SIDE_14, V.Undef, s_503);
J_507 = Call(SIDE_14, V.Undef, ((V)((-ToNum(s_503)))));
la_508 = ((GetC(P_502, "lpose", ref _ic518[24]) is var _t519 && !Truthy(_t519) ? _t519 : GetC(GetC(P_502, "lpose", ref _ic518[25]), "armL", ref _ic518[26])) is var _t520 && Truthy(_t520) ? _t520 : ((V)(34D)));
@short_509 = (LeN(la_508, 14D) ? V.True : V.False);
rg_510 = (Truthy(GetK(RIGID_28, key_504)) ? 0.45 : 1D);
SB_511 = Call(o_10, V.Undef, B_501, Lit(ref _sh[58], _ln[58], Add((GetC(B_501, "tilt", ref _ic518[27]) is var _t521 && Truthy(_t521) ? _t521 : ((V)(0D))), ((V)(((ToNum(s_503) * 5D) * rg_510)))), ((V)(((ToNum(s_503) * 2.4) * rg_510))), ((V)((ToNum(s_503) * 1.8))), ((V)(((ToNum(s_503) * 11D) * ((rg_510 < 1D) ? 0.6 : 1D)))), ((V)(0.5)), ((V)(1D)), ((V)(0.35)), ((V)(0.55))), (Truthy(@short_509) ? Call(hand_12, V.Undef, s_503, ((V)(3D)), ((V)(2D))) : Call(hand_12, V.Undef, s_503, ((V)(0D)), ((V)((-3D))))), NewObj(1).PutK(GetC(K_506, "arm", ref _ic518[28]), ((V)((Truthy(@short_509) ? 12D : Min(ToNum(la_508), 30D))))).V, Call(hand_12, V.Undef, ((V)((-ToNum(s_503)))), ((V)(7D)), ((V)(4D))), NewObj(1).PutK(GetC(J_507, "arm", ref _ic518[29]), ((V)(6D))).V, (GetC(X_505, "snug", ref _ic518[30]) is var _t522 && Truthy(_t522) ? _t522 : NewObj(0).V));
t_512 = Call(TL_11, V.Undef, SB_511);
v_513 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, SB_511), "forEach", ref _mc531[85], Fn((V _arrowThis530, int _argc523, V p_529, V _a526, V _a527, V _a528, V[] _rest524) => {
return SetK(v_513, p_529, GetK(SB_511, p_529));
}, 1, "", true));
InvokeC(t_512, "to", ref _mc531[86], ((V)(10D)), v_513);
NB_514 = NewObj(8).Put("nuzzle", Fn((V _self532, int _argc533, V t_539, V _a536, V _a537, V _a538, V[] _rest534) => {
MC[] _mc550 = _mc;
IC[] _ic540 = _ic;
if (_self532.IsNullish) _self532 = GlobalV;
Invoke(InvokeC(t_539, "to", ref _mc550[88], ((V)(300D)), Lit(ref _sh[61], _ln[61], ((V)(0.8)))), "osc", ((V)(1800D)), ((V)(4D)), Call(o_10, V.Undef, Lit(ref _sh[59], _ln[59], Add(GetC(SB_511, "htilt", ref _ic540[31]), ((V)((ToNum(s_503) * 6D)))), ((V)((ToNum(s_503) * 2.6))), Add(GetC(SB_511, "sq", ref _ic540[32]), ((V)(0.015)))), GetC(X_505, "nz", ref _ic540[33])), Call(o_10, V.Undef, Lit(ref _sh[60], _ln[60], ((V)((ToNum(GetC(SB_511, "htilt", ref _ic540[34])) - (ToNum(s_503) * 2D)))), ((V)((ToNum(s_503) * 1.5))), GetC(SB_511, "sq", ref _ic540[35])), (Truthy(GetC(X_505, "nz", ref _ic540[38])) ? Object_fromEntries(InvokeC(Object_keys(GetC(X_505, "nz", ref _ic540[37])), "map", ref _mc550[87], FnTup((V _arrowThis548, int _argc541, V k_547, V _a544, V _a545, V _a546, V[] _rest542) => {
IC[] _ic549 = _ic;
return new Tup(k_547, ((V)(((-ToNum(GetK(GetC(X_505, "nz", ref _ic549[36]), k_547))) * (SEqS(k_547, "wag") ? 1D : 0D)))));
}, 1, "", true))) : NewObj(0).V)), ((V)("s")));
return InvokeC(t_539, "back", ref _mc550[89], ((V)(500D)));
return default;
}, 1, "nuzzle", false)).Put("heart", Fn((V _self551, int _argc552, V t_558, V _a555, V _a556, V _a557, V[] _rest553) => {
MC[] _mc559 = _mc;
if (_self551.IsNullish) _self551 = GlobalV;
InvokeC(InvokeC(InvokeC(t_558, "to", ref _mc559[90], ((V)(300D)), Lit(ref _sh[62], _ln[62], ((V)(1D)), ((V)(0.6)), ((V)(1D)), ((V)(0D))), ((V)("o"))), "fx", ref _mc559[91], ((V)("heart")), ((V)("head")), ((V)(2D))), "wait", ref _mc559[92], ((V)(900D)));
return InvokeC(t_558, "back", ref _mc559[93], ((V)(500D)));
return default;
}, 1, "heart", false)).Put("pat", Fn((V _self560, int _argc561, V t_567, V _a564, V _a565, V _a566, V[] _rest562) => {
MC[] _mc569 = _mc;
IC[] _ic568 = _ic;
if (_self560.IsNullish) _self560 = GlobalV;
Invoke(t_567, "osc", ((V)(1500D)), ((V)(3D)), NewObj(2).PutK(GetC(K_506, "hy", ref _ic568[40]), ((V)((ToNum(GetK(SB_511, GetC(K_506, "hy", ref _ic568[39]))) - 5D)))).PutK(GetC(K_506, "arm", ref _ic568[42]), Add(GetK(SB_511, GetC(K_506, "arm", ref _ic568[41])), ((V)(6D)))).V, NewObj(2).PutK(GetC(K_506, "hy", ref _ic568[44]), GetK(SB_511, GetC(K_506, "hy", ref _ic568[43]))).PutK(GetC(K_506, "arm", ref _ic568[46]), GetK(SB_511, GetC(K_506, "arm", ref _ic568[45]))).V, ((V)("o")));
return InvokeC(t_567, "back", ref _mc569[94], ((V)(400D)));
return default;
}, 1, "pat", false)).Put("squeeze", Fn((V _self570, int _argc571, V t_577, V _a574, V _a575, V _a576, V[] _rest572) => {
MC[] _mc579 = _mc;
IC[] _ic578 = _ic;
if (_self570.IsNullish) _self570 = GlobalV;
InvokeC(InvokeC(t_577, "to", ref _mc579[95], ((V)(320D)), NewObj(5).Put("sq", Add(GetC(SB_511, "sq", ref _ic578[47]), ((V)(0.06)))).Put("x", ((V)((ToNum(s_503) * 3.2)))).Put("close", ((V)(1D))).Put("hap", ((V)(1D))).PutK(GetC(K_506, "arm", ref _ic578[49]), Add(GetK(SB_511, GetC(K_506, "arm", ref _ic578[48])), ((V)(10D)))).V, ((V)("o"))), "wait", ref _mc579[96], ((V)(700D)));
return InvokeC(t_577, "back", ref _mc579[97], ((V)(520D)));
return default;
}, 1, "squeeze", false)).Put("giggle", Fn((V _self580, int _argc581, V t_587, V _a584, V _a585, V _a586, V[] _rest582) => {
MC[] _mc588 = _mc;
if (_self580.IsNullish) _self580 = GlobalV;
InvokeC(BEAT_16, "giggle", ref _mc588[98], t_587, ((V)((-ToNum(s_503)))));
return t_587;
return default;
}, 1, "giggle", false)).Put("sigh", Fn((V _self589, int _argc590, V t_596, V _a593, V _a594, V _a595, V[] _rest591) => {
MC[] _mc597 = _mc;
if (_self589.IsNullish) _self589 = GlobalV;
InvokeC(BEAT_16, "sigh", ref _mc597[99], t_596);
return t_596;
return default;
}, 1, "sigh", false)).Put("doze", Fn((V _self598, int _argc599, V t_605, V _a602, V _a603, V _a604, V[] _rest600) => {
MC[] _mc606 = _mc;
if (_self598.IsNullish) _self598 = GlobalV;
InvokeC(BEAT_16, "doze", ref _mc606[100], t_605);
return t_605;
return default;
}, 1, "doze", false)).Put("ears", Fn((V _self607, int _argc608, V t_614, V _a611, V _a612, V _a613, V[] _rest609) => {
MC[] _mc615 = _mc;
if (_self607.IsNullish) _self607 = GlobalV;
InvokeC(BEAT_16, "ears", ref _mc615[101], t_614);
return t_614;
return default;
}, 1, "ears", false)).V;
bt_515 = Arr();
InvokeC((GetC(X_505, "snugOrder", ref _ic518[53]) is var _t630 && Truthy(_t630) ? _t630 : Arr(((V)("nuzzle")), ((V)("sigh")), ((V)("heart")), ((V)("pat")), ((V)("doze")), ((V)("ears")), ((V)("squeeze")), ((V)("giggle")))), "forEach", ref _mc531[104], Fn((V _arrowThis624, int _argc616, V n_622, V i_623, V _a620, V _a621, V[] _rest617) => {
MC[] _mc629 = _mc;
IC[] _ic627 = _ic;
V g_625 = default;
V a_626 = default;
g_625 = (GetC(P_502, "lgap", ref _ic627[50]) is var _t628 && Truthy(_t628) ? _t628 : Arr(((V)(1800D)), ((V)(2600D)), ((V)(2200D)), ((V)(3000D))));
InvokeC(t_512, "wait", ref _mc629[102], GetIdx(g_625, (ToNum(i_623) % ToNum(GetLen(g_625)))));
a_626 = GetC(t_512, "t", ref _ic627[51]);
InvokeK(NB_514, n_622, t_512);
PushC(bt_515, ref _mc629[103], Arr(n_622, a_626, GetC(t_512, "t", ref _ic627[52])));
return default;
}, 2, "", true));
InvokeC(t_512, "wait", ref _mc531[105], ((V)(1400D)));
st_516 = InvokeC(t_512, "out", ref _mc531[106], Lit(ref _sh[63], _ln[63], ((V)(1D)), (false ? V.True : V.False), ((V)(620D))), (true ? V.True : V.False));
SetC(st_516, "beats", bt_515, ref _ic518[54]);
return st_516;
return default;
}, 4, "snug", false);
build_36 = Fn((V _self631, int _argc632, V key_638, V P_639, V _a636, V _a637, V[] _rest633) => {
MC[] _mc668 = _mc;
IC[] _ic650 = _ic;
V B_640 = default;
V LB_641 = default;
V fid_642 = default;
V lf_643 = default;
V S_644 = default;
V dl_645 = default;
V WB_646 = default;
V nm_647 = default;
V dw_648 = default;
if (_self631.IsNullish) _self631 = GlobalV;
P_639 = (P_639 is var _t649 && Truthy(_t649) ? _t649 : NewObj(0).V);
B_640 = Call(o_10, V.Undef, SIT0_17, (GetC(P_639, "pose", ref _ic650[55]) is var _t651 && Truthy(_t651) ? _t651 : NewObj(0).V));
LB_641 = Call(o_10, V.Undef, B_640, LNG0_18, (GetC(P_639, "lpose", ref _ic650[56]) is var _t652 && Truthy(_t652) ? _t652 : NewObj(0).V));
fid_642 = (GetC(P_639, "f", ref _ic650[57]) is var _t653 && Truthy(_t653) ? _t653 : Arr(((V)("look")), ((V)("swing")), ((V)("pat")), ((V)("yawn"))));
lf_643 = (GetC(P_639, "lf", ref _ic650[58]) is var _t654 && Truthy(_t654) ? _t654 : Arr(((V)("sigh")), ((V)("stretch")), ((V)("doze")), ((V)("belly"))));
S_644 = NewObj(0).V;
SetK(S_644, ((V)((Truthy(key_638) ? JsStrBuf.Begin().S("sitdown@").V(key_638).End() : "sitdown"))), Call(sitdown_20, V.Undef, B_640, P_639));
SetK(S_644, ((V)((Truthy(key_638) ? JsStrBuf.Begin().S("sit@").V(key_638).End() : "sit"))), Call(hold_24, V.Undef, B_640, fid_642, (GetC(P_639, "gap", ref _ic650[59]) is var _t655 && Truthy(_t655) ? _t655 : Arr(((V)(1600D)), ((V)(2400D)), ((V)(1900D)), ((V)(2600D)), ((V)(2100D))))));
SetK(S_644, ((V)((Truthy(key_638) ? JsStrBuf.Begin().S("standup@").V(key_638).End() : "standup"))), Call(standup_23, V.Undef, B_640, P_639));
SetK(S_644, ((V)((Truthy(key_638) ? JsStrBuf.Begin().S("lounge@").V(key_638).End() : "lounge"))), Call(hold_24, V.Undef, LB_641, lf_643, (GetC(P_639, "lgap", ref _ic650[60]) is var _t656 && Truthy(_t656) ? _t656 : Arr(((V)(1800D)), ((V)(2600D)), ((V)(2200D)), ((V)(3000D))))));
dl_645 = Call(sitdown_20, V.Undef, LB_641, Call(o_10, V.Undef, P_639, Lit(ref _sh[64], _ln[64], (GetC(P_639, "ldnX", ref _ic650[61]) is var _t657 && Truthy(_t657) ? _t657 : GetC(P_639, "dnX", ref _ic650[62])))));
SetC(dl_645, "next", ((V)("lounge")), ref _ic650[63]);
SetK(S_644, ((V)((Truthy(key_638) ? JsStrBuf.Begin().S("sitdown_lounge@").V(key_638).End() : "sitdown_lounge"))), dl_645);
WB_646 = Call(o_10, V.Undef, B_640, Lit(ref _sh[65], _ln[65], ((V)((ToNum((GetC(B_640, "pitch", ref _ic650[64]) is var _t658 && Truthy(_t658) ? _t658 : ((V)(0D)))) - 0.03)))), (GetC(P_639, "wpose", ref _ic650[65]) is var _t659 && Truthy(_t659) ? _t659 : NewObj(0).V));
nm_647 = Fn((V _arrowThis667, int _argc660, V n_666, V _a663, V _a664, V _a665, V[] _rest661) => {
return (Truthy(key_638) ? ((V)(JsStrBuf.Begin().V(n_666).S("@").V(key_638).End())) : n_666);
}, 1, "", true);
SetK(S_644, Call(nm_647, V.Undef, ((V)("watch"))), Call(watchHold_33, V.Undef, WB_646, P_639, key_638));
dw_648 = Call(sitdown_20, V.Undef, WB_646, P_639);
SetC(dw_648, "next", ((V)("watch")), ref _ic650[66]);
SetK(S_644, Call(nm_647, V.Undef, ((V)("sitdown_watch"))), dw_648);
SetK(S_644, Call(nm_647, V.Undef, ((V)("snuggleL"))), Call(snug_34, V.Undef, B_640, P_639, ((V)((-1D))), key_638));
SetK(S_644, Call(nm_647, V.Undef, ((V)("snuggleR"))), Call(snug_34, V.Undef, B_640, P_639, ((V)(1D)), key_638));
InvokeC(R_8, "add", ref _mc668[107], S_644);
SetC(R_8, "HS", Object_assign((GetC(R_8, "HS", ref _ic650[67]) is var _t669 && Truthy(_t669) ? _t669 : NewObj(0).V), S_644), ref _ic650[68]);
if (Truthy(key_638)) {
SetK(PROF_35, key_638, P_639);
}
return default;
}, 2, "build", false);
quilt_46 = Fn((V _self670, int _argc671, V I_677, V P_678, V W_679, V qk_680, V[] _rest672) => {
MC[] _mc734 = _mc;
IC[] _ic715 = _ic;
V ok_681 = default;
V hx_682 = default;
double a_683 = 0;
Tup ux_684 = default;
Tup uy_685 = default;
V L_686 = default;
V Rr_687 = default;
V sp_688 = default;
double hw_689 = 0;
double mx_690 = 0;
double my_691 = 0;
V M_692 = default;
double mz_693 = 0;
V tg_694 = default;
double y1_695 = 0;
double y0_696 = 0;
V col_697 = default;
V dk_698 = default;
V lt_699 = default;
double hh_700 = 0;
double w2_701 = 0;
V top_702 = default;
V body_703 = default;
JsStrBuf h_704 = null;
if (_self670.IsNullish) _self670 = GlobalV;
ok_681 = Fn((V _arrowThis712, int _argc705, V p_711, V _a708, V _a709, V _a710, V[] _rest706) => {
return ((p_711 is var _t713 && !Truthy(_t713) ? _t713 : (IsFiniteV(GetI(p_711, 0)) ? V.True : V.False)) is var _t714 && !Truthy(_t714) ? _t714 : (IsFiniteV(GetI(p_711, 1)) ? V.True : V.False));
}, 1, "", true);
hx_682 = (GetC(I_677, "hq", ref _ic715[69]) is var _t716 && Truthy(_t716) ? _t716 : NewObj(0).V);
a_683 = ((ToNum((GetC(P_678, "tilt", ref _ic715[70]) is var _t717 && Truthy(_t717) ? _t717 : ((V)(0D)))) * System.Math.PI) / 180D);
ux_684 = new Tup(((V)(FdLibm.Cos(a_683))), ((V)(FdLibm.Sin(a_683))));
uy_685 = new Tup(((V)((-FdLibm.Sin(a_683)))), ((V)(FdLibm.Cos(a_683))));
L_686 = GetC(W_679, "sideL", ref _ic715[71]);
Rr_687 = GetC(W_679, "sideR", ref _ic715[72]);
if ((!(Truthy(Call(ok_681, V.Undef, L_686))) || !(Truthy(Call(ok_681, V.Undef, Rr_687))))) {
V fl_718 = default;
V fr_719 = default;
V c_720 = default;
double hs_721 = 0;
fl_718 = GetC(W_679, "footL", ref _ic715[73]);
fr_719 = GetC(W_679, "footR", ref _ic715[74]);
c_720 = (Truthy((Call(ok_681, V.Undef, fl_718) is var _t722 && !Truthy(_t722) ? _t722 : Call(ok_681, V.Undef, fr_719))) ? Arr(((V)(((ToNum(Add(GetI(fl_718, 0), GetI(fr_719, 0))) / 2D) - (ToNum(uy_685.Get(0)) * 11D)))), ((V)(((ToNum(Add(GetI(fl_718, 1), GetI(fr_719, 1))) / 2D) - (ToNum(uy_685.Get(1)) * 11D))))) : (Truthy(Call(ok_681, V.Undef, GetC(W_679, "belly", ref _ic715[78]))) ? GetC(W_679, "belly", ref _ic715[75]) : (Truthy(Call(ok_681, V.Undef, GetC(W_679, "body", ref _ic715[77]))) ? GetC(W_679, "body", ref _ic715[76]) : V.Null)));
if (!(Truthy(c_720))) {
return ((V)(""));
}
hs_721 = (Truthy((Call(ok_681, V.Undef, fl_718) is var _t723 && !Truthy(_t723) ? _t723 : Call(ok_681, V.Undef, fr_719))) ? Max(((Hypot((ToNum(GetI(fr_719, 0)) - ToNum(GetI(fl_718, 0))), (ToNum(GetI(fr_719, 1)) - ToNum(GetI(fl_718, 1)))) * 1.15) + 9D), 18D) : 20D);
L_686 = Arr(((V)((ToNum(GetI(c_720, 0)) - (ToNum(ux_684.Get(0)) * hs_721)))), ((V)((ToNum(GetI(c_720, 1)) - (ToNum(ux_684.Get(1)) * hs_721)))));
Rr_687 = Arr(Add(GetI(c_720, 0), ((V)((ToNum(ux_684.Get(0)) * hs_721)))), Add(GetI(c_720, 1), ((V)((ToNum(ux_684.Get(1)) * hs_721)))));
}
sp_688 = (((V)(Hypot((ToNum(GetI(Rr_687, 0)) - ToNum(GetI(L_686, 0))), (ToNum(GetI(Rr_687, 1)) - ToNum(GetI(L_686, 1)))))) is var _t724 && Truthy(_t724) ? _t724 : ((V)(30D)));
SetC(I_677, "_qs", ((V)(Max(ToNum((GetC(I_677, "_qs", ref _ic715[79]) is var _t725 && Truthy(_t725) ? _t725 : ((V)(0D)))), ToNum(sp_688)))), ref _ic715[80]);
hw_689 = Min(((ToNum(GetC(I_677, "_qs", ref _ic715[81])) * 0.56) + 4D), 40D);
mx_690 = (ToNum(Add(GetI(L_686, 0), GetI(Rr_687, 0))) / 2D);
my_691 = (ToNum(Add(GetI(L_686, 1), GetI(Rr_687, 1))) / 2D);
M_692 = GetC(W_679, "mouth", ref _ic715[82]);
mz_693 = (Truthy(Call(ok_681, V.Undef, M_692)) ? (((ToNum(GetI(M_692, 0)) - mx_690) * ToNum(uy_685.Get(0))) + ((ToNum(GetI(M_692, 1)) - my_691) * ToNum(uy_685.Get(1)))) : (-16D));
tg_694 = Add(((V)(H726((mz_693 + 6.5), (-24D), 2D))), (GetC(I_677, "_qy", ref _ic715[83]) is var _t730 && Truthy(_t730) ? _t730 : ((V)(0D))));
SetC(I_677, "_qt", (GetC(I_677, "_qt", ref _ic715[86]).IsNullish ? tg_694 : Add(GetC(I_677, "_qt", ref _ic715[84]), ((V)(((ToNum(tg_694) - ToNum(GetC(I_677, "_qt", ref _ic715[85]))) * 0.12))))), ref _ic715[87]);
y1_695 = 17D;
y0_696 = (y1_695 - ((y1_695 - ToNum(GetC(I_677, "_qt", ref _ic715[88]))) * ToNum(Call(cl_39, V.Undef, qk_680, ((V)(0D)), ((V)(1D))))));
if (((y1_695 - y0_696) < 1.2)) {
return ((V)(""));
}
col_697 = (GetC(hx_682, "quilt", ref _ic715[89]) is var _t731 && Truthy(_t731) ? _t731 : ((V)("#7f9fd0")));
dk_698 = Call(shade_42, V.Undef, col_697, ((V)(0.7)));
lt_699 = Call(shade_42, V.Undef, col_697, ((V)(1.35)));
hh_700 = (y1_695 - y0_696);
w2_701 = (hw_689 / 2D);
top_702 = ((V)(JsStrBuf.Begin().S("M").N(H732((-hw_689))).S(" ").N(H732(y0_696)).S("Q").N(H732((-w2_701))).S(" ").N(H732((y0_696 - 1.6))).S(" 0 ").N(H732((y0_696 - 0.4))).S("Q").N(H732(w2_701)).S(" ").N(H732((y0_696 - 1.6))).S(" ").N(H732(hw_689)).S(" ").N(H732(y0_696)).End()));
body_703 = ((V)(JsStrBuf.Begin().V(top_702).S("L").N(H732((hw_689 + 1.5))).S(" ").N(H732((y1_695 - 3D))).S("Q").N(H732((hw_689 + 1.5))).S(" ").N(H732((y1_695 + 1D))).S(" ").N(H732((hw_689 - 3D))).S(" ").N(H732((y1_695 + 1D))).S("L").N(H732(((-hw_689) + 3D))).S(" ").N(H732((y1_695 + 1D))).S("Q").N(H732(((-hw_689) - 1.5))).S(" ").N(H732((y1_695 + 1D))).S(" ").N(H732(((-hw_689) - 1.5))).S(" ").N(H732((y1_695 - 3D))).S("Z").End()));
h_704 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"matrix(").N(H732(ToNum(ux_684.Get(0)))).S(" ").N(H732(ToNum(ux_684.Get(1)))).S(" ").N(H732(ToNum(uy_685.Get(0)))).S(" ").N(H732(ToNum(uy_685.Get(1)))).S(" ").N(H732(mx_690)).S(" ").N(H732(my_691)).S(")\">").V(Call(pa_44, V.Undef, body_703, col_697, dk_698, ((V)(0.7)))).End());
h_704.S("<ellipse cx=\"").N(H732(((-hw_689) * 0.38))).S("\" cy=\"").N(H732((y0_696 + (hh_700 * 0.34)))).S("\" rx=\"").N(H732((hw_689 * 0.42))).S("\" ry=\"").N(H732((hh_700 * 0.22))).S("\" fill=\"").V(lt_699).S("\" opacity=\"0.45\"/>");
h_704.V(InvokeC(Call(pa_44, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(H732(((-hw_689) - 1.5))).S(" ").N(H732((y1_695 - 3D))).S("Q0 ").N(H732((y1_695 - 5.5))).S(" ").N(H732((hw_689 + 1.5))).S(" ").N(H732((y1_695 - 3D))).S("Q").N(H732((hw_689 + 1.5))).S(" ").N(H732((y1_695 + 1D))).S(" ").N(H732((hw_689 - 3D))).S(" ").N(H732((y1_695 + 1D))).S("L").N(H732(((-hw_689) + 3D))).S(" ").N(H732((y1_695 + 1D))).S("Q").N(H732(((-hw_689) - 1.5))).S(" ").N(H732((y1_695 + 1D))).S(" ").N(H732(((-hw_689) - 1.5))).S(" ").N(H732((y1_695 - 3D))).S("Z").End())), dk_698), "replace", ref _mc734[108], ((V)("/>")), ((V)(" opacity=\"0.35\"/>"))));
if ((hh_700 > 7D)) {
double ym_735 = 0;
ym_735 = H732((y0_696 + (hh_700 * 0.55)));
h_704.S("<path d=\"M").N(H732(((-hw_689) / 3D))).S(" ").N(H732((y0_696 + 3.4))).S("V").N(H732((y1_695 - 0.6))).S("M").N(H732((hw_689 / 3D))).S(" ").N(H732((y0_696 + 3.4))).S("V").N(H732((y1_695 - 0.6))).S("M").N(H732(((-hw_689) + 1D))).S(" ").N(ym_735).S("H").N(H732((hw_689 - 1D))).S("\" stroke=\"").V(dk_698).S("\" stroke-width=\"0.45\" stroke-dasharray=\"1.2 1\" opacity=\"0.7\" fill=\"none\"/>");
}
h_704.V(Call(pa_44, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(H732(((-hw_689) - 0.8))).S(" ").N(H732((y0_696 - 0.2))).S("Q").N(H732((-w2_701))).S(" ").N(H732((y0_696 - 1.8))).S(" 0 ").N(H732((y0_696 - 0.6))).S("Q").N(H732(w2_701)).S(" ").N(H732((y0_696 - 1.8))).S(" ").N(H732((hw_689 + 0.8))).S(" ").N(H732((y0_696 - 0.2))).S("L").N(H732((hw_689 + 0.6))).S(" ").N(H732((y0_696 + 2.6))).S("Q").N(H732(w2_701)).S(" ").N(H732((y0_696 + 1.4))).S(" 0 ").N(H732((y0_696 + 2.2))).S("Q").N(H732((-w2_701))).S(" ").N(H732((y0_696 + 1.4))).S(" ").N(H732(((-hw_689) - 0.6))).S(" ").N(H732((y0_696 + 2.6))).S("Z").End())), ((V)("#fffaf1")), ((V)("#d6cbb8")), ((V)(0.45))));
h_704.V(Call(pa_44, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(H732(((-hw_689) * 0.7))).S(" ").N(H732((y0_696 + 0.4))).S("Q").N(H732((-w2_701))).S(" ").N(H732((y0_696 - 0.6))).S(" ").N(H732(((-hw_689) * 0.2))).S(" ").N(H732((y0_696 - 0.1))).End())), V.Null, ((V)("#ffffff")), ((V)(0.6))));
return ((V)(string.Concat(h_704.Str, "</g>")));
return default;
}, 4, "quilt", false);
sleepFx_47 = Fn((V _self736, int _argc737, V icon_743, V zc_744, V qy_745, V _a742, V[] _rest738) => {
IC[] _ic747 = _ic;
V IC_746 = default;
if (_self736.IsNullish) _self736 = GlobalV;
IC_746 = (GetK(ICON_45, icon_743) is var _t748 && Truthy(_t748) ? _t748 : GetC(ICON_45, "star", ref _ic747[90]));
return Fn((V _arrowThis757, int _argc749, V I_755, V tt_756, V _a753, V _a754, V[] _rest750) => {
IC[] _ic765 = _ic;
V P_758 = default;
V W_759 = default;
JsStrBuf h_760 = null;
V qk_761 = default;
V H_762 = default;
V zz_763 = default;
V dm_764 = default;
P_758 = (GetC(I_755, "lastP", ref _ic765[91]) is var _t766 && Truthy(_t766) ? _t766 : NewObj(0).V);
W_759 = (GetC(I_755, "W", ref _ic765[92]) is var _t767 && Truthy(_t767) ? _t767 : NewObj(0).V);
h_760 = JsStrBuf.Local("");
SetC(I_755, "_qy", (qy_745 is var _t768 && Truthy(_t768) ? _t768 : ((V)(0D))), ref _ic765[93]);
qk_761 = (GetC(P_758, "qk", ref _ic765[94]) is var _t769 && Truthy(_t769) ? _t769 : ((V)(0D)));
if (GtN(qk_761, 0.02)) {
h_760.V(Call(quilt_46, V.Undef, I_755, P_758, W_759, qk_761));
}
H_762 = (GetC(W_759, "head", ref _ic765[95]) is var _t770 && Truthy(_t770) ? _t770 : GetC(I_755, "topW", ref _ic765[96]));
if (((!(Truthy(H_762)) || !(IsFiniteV(GetI(H_762, 0)))) || !(IsFiniteV(GetI(H_762, 1))))) {
return ((V)(h_760.Str));
}
zz_763 = (GetC(P_758, "zz", ref _ic765[97]) is var _t771 && Truthy(_t771) ? _t771 : ((V)(0D)));
if (GtN(zz_763, 0.03)) {
{
double i_772 = 0;
i_772 = 0D;
while (true) {
if (!((i_772 < 3D))) break;
double u_774 = 0;
double big_775 = 0;
V x_776 = default;
double y_777 = 0;
u_774 = (((ToNum(tt_756) / 2600D) + (i_772 / 3D)) % 1D);
big_775 = H726((ToNum(zz_763) - 1D), 0D, 1D);
x_776 = Add(Add(Add(GetI(H_762, 0), ((V)(11D))), ((V)((u_774 * 13D)))), ((V)((FdLibm.Sin((u_774 * TAU_37)) * 2D))));
y_777 = ((ToNum(Add(GetI(H_762, 1), ((V)(3D)))) - (u_774 * 21D)) - (big_775 * 2D));
h_760.S("<text x=\"").N(H732(ToNum(x_776))).S("\" y=\"").N(H732(y_777)).S("\" font-family=\"Fredoka,sans-serif\" font-weight=\"700\" font-size=\"").N(H732(((4.5 + (u_774 * 4.8)) * (1D + (big_775 * 0.55))))).S("\" fill=\"").V((zc_744 is var _t778 && Truthy(_t778) ? _t778 : ((V)("#8f3cf2")))).S("\" stroke=\"#ffffff\" stroke-width=\"0.6\" paint-order=\"stroke\" opacity=\"").N(H732((FdLibm.Sin((System.Math.PI * u_774)) * ToNum(Call(cl_39, V.Undef, zz_763, ((V)(0D)), ((V)(1D))))))).S("\">").S(((big_775 > 0.4) ? "Z" : "z")).S("</text>");
i_772++;
}
}
}
dm_764 = Call(cl_39, V.Undef, (GetC(P_758, "drm", ref _ic765[99]) is var _t780 && Truthy(_t780) ? _t780 : ((V)(0D))), ((V)(0D)), ((V)(1D)));
if (GtN(dm_764, 0.02)) {
double s_781 = 0;
double bx_782 = 0;
double by_783 = 0;
s_781 = (0.55 + (0.45 * ToNum(dm_764)));
bx_782 = (ToNum(GetI(H_762, 0)) - 15D);
by_783 = ((ToNum(GetI(H_762, 1)) - 13D) + (FdLibm.Sin((ToNum(tt_756) / 700D)) * 1.2));
h_760.S("<g opacity=\"").N(H732(ToNum(dm_764))).S("\">").V(Call(ci_43, V.Undef, ((V)(H732((ToNum(GetI(H_762, 0)) - 5D)))), ((V)(H732((ToNum(GetI(H_762, 1)) - 2D)))), ((V)(1.1)), ((V)("#ffffff")), ((V)("#b9a6e0")))).V(Call(ci_43, V.Undef, ((V)(H732((ToNum(GetI(H_762, 0)) - 9D)))), ((V)(H732((ToNum(GetI(H_762, 1)) - 6.5)))), ((V)(1.7)), ((V)("#ffffff")), ((V)("#b9a6e0")))).S("<g transform=\"translate(").N(H732(bx_782)).S(" ").N(H732(by_783)).S(") scale(").N(H732(s_781)).S(")\"><circle r=\"8\" fill=\"#ffffff\" stroke=\"#b9a6e0\" stroke-width=\"0.7\"/><circle cx=\"-3\" cy=\"-4\" r=\"2.2\" fill=\"#f2ecff\"/><g transform=\"scale(1.05) rotate(").N(H732((FdLibm.Sin((ToNum(tt_756) / 520D)) * 8D))).S(")\">").V(IC_746).S("</g></g></g>");
}
return ((V)(h_760.Str));
return default;
}, 2, "", true);
return default;
}, 3, "sleepFx", false);
sleepHold_50 = Fn((V _self784, int _argc785, V LB_791, V X_792, V kind_793, V fx_794, V[] _rest786) => {
MC[] _mc808 = _mc;
IC[] _ic809 = _ic;
V t_795 = default;
V v_796 = default;
V bt_797 = default;
V g_798 = default;
V st_799 = default;
if (_self784.IsNullish) _self784 = GlobalV;
t_795 = Call(TL_11, V.Undef, LB_791);
v_796 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, LB_791), "forEach", ref _mc808[109], Fn((V _arrowThis807, int _argc800, V p_806, V _a803, V _a804, V _a805, V[] _rest801) => {
return SetK(v_796, p_806, GetK(LB_791, p_806));
}, 1, "", true));
InvokeC(t_795, "to", ref _mc808[110], ((V)(10D)), v_796);
bt_797 = Arr();
g_798 = (GetC(X_792, "gap", ref _ic809[100]) is var _t810 && Truthy(_t810) ? _t810 : Arr(((V)(2200D)), ((V)(3000D)), ((V)(2600D)), ((V)(3400D))));
InvokeC((GetK(X_792, ((V)(JsStrBuf.Begin().V(kind_793).S("Ord").End()))) is var _t826 && Truthy(_t826) ? _t826 : GetK(SORD_49, kind_793)), "forEach", ref _mc808[114], Fn((V _arrowThis819, int _argc811, V b_817, V i_818, V _a815, V _a816, V[] _rest812) => {
MC[] _mc823 = _mc;
IC[] _ic825 = _ic;
V n_820 = default;
V a_821 = default;
V a0_822 = default;
InvokeC(t_795, "wait", ref _mc823[111], GetIdx(g_798, (ToNum(i_818) % ToNum(GetLen(g_798)))));
{ Tup _t824 = (b_817.IsArr ? Tup.Of(b_817) : new Tup(b_817)).Listed();
n_820 = _t824.Get(0);
a_821 = _t824.Get(1);
}
a0_822 = GetC(t_795, "t", ref _ic825[101]);
if (SEqS(n_820, "sig")) {
if (!(Truthy(GetC(X_792, "s", ref _ic825[102])))) {
return default;
}
InvokeC(X_792, "s", ref _mc823[112], t_795);
} else {
InvokeK(ZB_48, n_820, t_795, a_821, X_792);
}
PushC(bt_797, ref _mc823[113], Arr(n_820, a0_822, GetC(t_795, "t", ref _ic825[103])));
return default;
}, 2, "", true));
InvokeC(t_795, "wait", ref _mc808[115], ((V)(1600D)));
st_799 = InvokeC(t_795, "out", ref _mc808[116], Lit(ref _sh[66], _ln[66], ((V)(0.6)), (false ? V.True : V.False), ((V)(650D)), (true ? V.True : V.False), fx_794), (true ? V.True : V.False));
SetC(st_799, "beats", bt_797, ref _ic809[104]);
return st_799;
return default;
}, 4, "sleepHold", false);
bedIn_51 = Fn((V _self827, int _argc828, V B_834, V LB_835, V P_836, V X_837, V[] _rest829) => {
MC[] _mc847 = _mc;
IC[] _ic844 = _ic;
V t_840 = default;
V dn_841 = default;
V v_842 = default;
V v2_843 = default;
V kind_838 = default;
V fx_839 = default;
if (_self827.IsNullish) _self827 = GlobalV;
kind_838 = (_argc828 > 4 ? _rest829[0] : V.Undef);
fx_839 = (_argc828 > 5 ? _rest829[1] : V.Undef);
t_840 = Call(TL_11, V.Undef, REST_9);
dn_841 = (GetC(X_837, "dn", ref _ic844[105]) is var _t846 && Truthy(_t846) ? _t846 : (SEqS(kind_838, "bean") ? ((V)((SEqS(GetC(P_836, "dn", ref _ic844[106]), "float") ? "float" : "flop"))) : (GetC(P_836, "dn", ref _ic844[107]) is var _t845 && Truthy(_t845) ? _t845 : ((V)("hop")))));
Call(enterMove_21, V.Undef, t_840, B_834, dn_841);
if (Truthy(GetC(P_836, "dnX", ref _ic844[108]))) {
InvokeC(P_836, "dnX", ref _mc847[117], t_840, B_834);
}
v_842 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_834), "forEach", ref _mc847[118], Fn((V _arrowThis855, int _argc848, V p_854, V _a851, V _a852, V _a853, V[] _rest849) => {
return SetK(v_842, p_854, GetK(B_834, p_854));
}, 1, "", true));
InvokeC(t_840, "to", ref _mc847[119], ((V)(140D)), v_842, ((V)("io")));
if (SEqS(kind_838, "bean")) {
InvokeC(InvokeC(t_840, "to", ref _mc847[120], ((V)(240D)), Lit(ref _sh[68], _ln[68], Add(GetC(B_834, "sq", ref _ic844[111]), ((V)(0.2))), ((V)((ToNum(GetC(B_834, "lift", ref _ic844[112])) - 2.4)))), ((V)("i"))), "to", ref _mc847[121], ((V)(320D)), Lit(ref _sh[67], _ln[67], Add(GetC(B_834, "sq", ref _ic844[109]), ((V)(0.07))), ((V)((ToNum(GetC(B_834, "lift", ref _ic844[110])) - 1.2)))), ((V)("o")));
InvokeC(InvokeC(t_840, "to", ref _mc847[122], ((V)(700D)), Lit(ref _sh[70], _ln[70], ((V)(180D)), Add((GetC(B_834, "footL", ref _ic844[115]) is var _t858 && Truthy(_t858) ? _t858 : ((V)(0D))), ((V)(1.6))), (GetC(B_834, "footR", ref _ic844[116]) is var _t859 && Truthy(_t859) ? _t859 : ((V)(0D))), ((V)(0.8))), ((V)("io"))), "to", ref _mc847[123], ((V)(700D)), Lit(ref _sh[69], _ln[69], ((V)(360D)), (GetC(B_834, "footL", ref _ic844[113]) is var _t856 && Truthy(_t856) ? _t856 : ((V)(0D))), Add((GetC(B_834, "footR", ref _ic844[114]) is var _t857 && Truthy(_t857) ? _t857 : ((V)(0D))), ((V)(1.6))), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_840, "to", ref _mc847[124], ((V)(1000D)), Call(o_10, V.Undef, LB_835, Lit(ref _sh[73], _ln[73], ((V)(360D)), ((V)(0.6)), ((V)(0D)), ((V)(0.6)))), ((V)("s"))), "to", ref _mc847[125], ((V)(10D)), Lit(ref _sh[72], _ln[72], ((V)(0D)))), "to", ref _mc847[126], ((V)(900D)), Lit(ref _sh[71], _ln[71], ((V)(1D)), ((V)(1D)), GetC(LB_835, "smile", ref _ic844[117])), ((V)("s")));
} else {
InvokeC(Invoke(InvokeC(t_840, "to", ref _mc847[127], ((V)(300D)), Lit(ref _sh[77], _ln[77], ((V)((-0.5))), ((V)(0.6)), ((V)((-0.2)))), ((V)("io"))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[75], _ln[75], Add((GetC(B_834, "hLy", ref _ic844[120]) is var _t862 && Truthy(_t862) ? _t862 : ((V)(0D))), ((V)(6D))), ((V)(16D)), Add(GetC(B_834, "sq", ref _ic844[121]), ((V)(0.015)))), Lit(ref _sh[76], _ln[76], Add((GetC(B_834, "hLy", ref _ic844[122]) is var _t863 && Truthy(_t863) ? _t863 : ((V)(0D))), ((V)(2D))), ((V)(10D)), GetC(B_834, "sq", ref _ic844[123])), ((V)("o"))), "to", ref _mc847[128], ((V)(300D)), Lit(ref _sh[74], _ln[74], ((V)(0D)), ((V)(0D)), ((V)(0D)), (GetC(B_834, "hLy", ref _ic844[118]) is var _t860 && Truthy(_t860) ? _t860 : ((V)(0D))), (GetC(B_834, "armL", ref _ic844[119]) is var _t861 && Truthy(_t861) ? _t861 : ((V)(0D)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_840, "to", ref _mc847[129], ((V)(900D)), Call(o_10, V.Undef, LB_835, Lit(ref _sh[80], _ln[80], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)(0.5)))), ((V)("s"))), "to", ref _mc847[130], ((V)(260D)), Lit(ref _sh[79], _ln[79], Add(GetC(LB_835, "sq", ref _ic844[125]), ((V)(0.06)))), ((V)("o"))), "to", ref _mc847[131], ((V)(320D)), Lit(ref _sh[78], _ln[78], GetC(LB_835, "sq", ref _ic844[124])), ((V)("io")));
if (SEqS(kind_838, "bed")) {
InvokeC(InvokeC(InvokeC(InvokeC(t_840, "to", ref _mc847[132], ((V)(320D)), Lit(ref _sh[84], _ln[84], ((V)(9D)), ((V)(9D)), ((V)((-2D))), ((V)((-2D))), ((V)(0.7))), ((V)("io"))), "to", ref _mc847[133], ((V)(900D)), Lit(ref _sh[83], _ln[83], GetC(LB_835, "hLy", ref _ic844[128]), GetC(LB_835, "hRy", ref _ic844[129]), GetC(LB_835, "armL", ref _ic844[130]), GetC(LB_835, "armR", ref _ic844[131]), ((V)(1D)), ((V)(0D))), ((V)("io"))), "to", ref _mc847[134], ((V)(240D)), Lit(ref _sh[82], _ln[82], Add(GetC(LB_835, "sq", ref _ic844[127]), ((V)(0.05))), ((V)(0.8))), ((V)("o"))), "to", ref _mc847[135], ((V)(400D)), Lit(ref _sh[81], _ln[81], GetC(LB_835, "sq", ref _ic844[126])), ((V)("io")));
} else {
Invoke(t_840, "osc", ((V)(900D)), ((V)(2D)), Lit(ref _sh[85], _ln[85], ((V)(0.8)), Add(GetC(LB_835, "tilt", ref _ic844[132]), ((V)(2D)))), Lit(ref _sh[86], _ln[86], ((V)((-0.8))), ((V)((ToNum(GetC(LB_835, "tilt", ref _ic844[133])) - 2D)))), ((V)("s")));
}
InvokeC(InvokeC(InvokeC(t_840, "to", ref _mc847[136], ((V)(700D)), Lit(ref _sh[89], _ln[89], ((V)(0.75))), ((V)("s"))), "to", ref _mc847[137], ((V)(260D)), Lit(ref _sh[88], _ln[88], ((V)(0.45)))), "to", ref _mc847[138], ((V)(1000D)), Lit(ref _sh[87], _ln[87], ((V)(1D)), ((V)(1D)), GetC(LB_835, "smile", ref _ic844[134])), ((V)("s")));
}
v2_843 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, LB_835), "forEach", ref _mc847[139], Fn((V _arrowThis871, int _argc864, V p_870, V _a867, V _a868, V _a869, V[] _rest865) => {
return SetK(v2_843, p_870, GetK(LB_835, p_870));
}, 1, "", true));
InvokeC(t_840, "to", ref _mc847[140], ((V)(220D)), v2_843, ((V)("io")));
return InvokeC(t_840, "out", ref _mc847[141], Lit(ref _sh[90], _ln[90], kind_838, ((V)(220D)), fx_839));
return default;
}, 6, "bedIn", false);
wakeUp_52 = Fn((V _self872, int _argc873, V LB_879, V SB_880, V P_881, V X_882, V[] _rest874) => {
MC[] _mc889 = _mc;
IC[] _ic890 = _ic;
V t_885 = default;
V up_886 = default;
V W_887 = default;
V rs_888 = default;
V kind_883 = default;
V fx_884 = default;
if (_self872.IsNullish) _self872 = GlobalV;
kind_883 = (_argc873 > 4 ? _rest874[0] : V.Undef);
fx_884 = (_argc873 > 5 ? _rest874[1] : V.Undef);
t_885 = Call(TL_11, V.Undef, LB_879);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_885, "wait", ref _mc889[142], ((V)(120D))), "to", ref _mc889[143], ((V)(200D)), Lit(ref _sh[93], _ln[93], ((V)(0.5)), ((V)(0D)), ((V)(0D)))), "to", ref _mc889[144], ((V)(220D)), Lit(ref _sh[92], _ln[92], ((V)(1D)))), "wait", ref _mc889[145], ((V)(160D))), "to", ref _mc889[146], ((V)(180D)), Lit(ref _sh[91], _ln[91], ((V)(0.25)), ((V)(0.2))));
up_886 = Lit(ref _sh[94], _ln[94], (GetC(SB_880, "pitch", ref _ic890[135]) is var _t891 && Truthy(_t891) ? _t891 : ((V)(0D))), (GetC(SB_880, "sq", ref _ic890[136]) is var _t892 && Truthy(_t892) ? _t892 : ((V)(0D))), (GetC(SB_880, "lift", ref _ic890[137]) is var _t893 && Truthy(_t893) ? _t893 : ((V)(0D))), ((V)(0D)), ((V)(0D)), ((V)(0D)), (GetC(SB_880, "curl", ref _ic890[138]) is var _t894 && Truthy(_t894) ? _t894 : ((V)(0D))), ((V)(0D)), ((V)(0D)), (GetC(SB_880, "footL", ref _ic890[139]) is var _t895 && Truthy(_t895) ? _t895 : ((V)(0D))), (GetC(SB_880, "footR", ref _ic890[140]) is var _t896 && Truthy(_t896) ? _t896 : ((V)(0D))), ((V)((SEqS(kind_883, "bed") ? 0.55 : 0D))), ((V)(0.2)), ((V)(0.3)), ((V)(1D)), ((V)(0D)));
InvokeC(t_885, "to", ref _mc889[147], ((V)(650D)), up_886, ((V)("io")));
W_887 = Call(o_10, V.Undef, Lit(ref _sh[95], _ln[95], ((V)(165D)), ((V)(165D)), ((V)((-5D))), ((V)((-5D))), ((V)(0D)), ((V)(0D)), ((V)((ToNum((GetC(SB_880, "sq", ref _ic890[141]) is var _t897 && Truthy(_t897) ? _t897 : ((V)(0D)))) - 0.08))), ((V)(0.9)), ((V)(0.9)), ((V)(0.8)), ((V)(0.18)), Add((GetC(SB_880, "pitch", ref _ic890[142]) is var _t898 && Truthy(_t898) ? _t898 : ((V)(0D))), ((V)(0.3))), ((V)(0D))), (GetC(X_882, "wk", ref _ic890[143]) is var _t899 && Truthy(_t899) ? _t899 : NewObj(0).V));
InvokeC(t_885, "to", ref _mc889[148], ((V)(700D)), W_887, ((V)("io")));
if (Truthy(GetC(X_882, "wfx", ref _ic890[144]))) {
InvokeSpread(t_885, "fx", new ArrBuilder().Spread(GetC(X_882, "wfx", ref _ic890[145])).V);
}
Invoke(t_885, "osc", ((V)(560D)), ((V)(2D)), Lit(ref _sh[96], _ln[96], ((V)(1.6))), Lit(ref _sh[97], _ln[97], ((V)((-1.6)))), ((V)("s")));
rs_888 = Lit(ref _sh[98], _ln[98], (GetC(SB_880, "armL", ref _ic890[146]) is var _t900 && Truthy(_t900) ? _t900 : ((V)(0D))), (GetC(SB_880, "armR", ref _ic890[147]) is var _t901 && Truthy(_t901) ? _t901 : ((V)(0D))), (GetC(SB_880, "hLy", ref _ic890[148]) is var _t902 && Truthy(_t902) ? _t902 : ((V)(0D))), (GetC(SB_880, "hRy", ref _ic890[149]) is var _t903 && Truthy(_t903) ? _t903 : ((V)(0D))), (GetC(SB_880, "hLx", ref _ic890[150]) is var _t904 && Truthy(_t904) ? _t904 : ((V)(0D))), (GetC(SB_880, "hRx", ref _ic890[151]) is var _t905 && Truthy(_t905) ? _t905 : ((V)(0D))), (GetC(SB_880, "sq", ref _ic890[152]) is var _t906 && Truthy(_t906) ? _t906 : ((V)(0D))), ((V)(0D)), ((V)(1D)), ((V)(0D)), (GetC(SB_880, "pitch", ref _ic890[153]) is var _t907 && Truthy(_t907) ? _t907 : ((V)(0D))), ((V)(0.4)), ((V)(0D)));
InvokeC(Call(keysOf_15, V.Undef, (GetC(X_882, "wk", ref _ic890[154]) is var _t917 && Truthy(_t917) ? _t917 : NewObj(0).V)), "forEach", ref _mc889[149], Fn((V _arrowThis915, int _argc908, V p_914, V _a911, V _a912, V _a913, V[] _rest909) => {
if (GetK(rs_888, p_914).IsNullish) {
SetK(rs_888, p_914, (!GetK(SB_880, p_914).IsNullish ? GetK(SB_880, p_914) : (GetK(REST_9, p_914) is var _t916 && Truthy(_t916) ? _t916 : ((V)(0D)))));
}
return default;
}, 1, "", true));
InvokeC(InvokeC(t_885, "to", ref _mc889[150], ((V)(520D)), rs_888, ((V)("io"))), "e", ref _mc889[151], ((V)("blink")));
InvokeC(InvokeC(Invoke(InvokeC(t_885, "to", ref _mc889[152], ((V)(320D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(9D)), ((V)((-15D)))), Lit(ref _sh[102], _ln[102], ((V)(36D)), ((V)(36D)), ((V)(1D)))), ((V)("io"))), "osc", ((V)(720D)), ((V)(3D)), Lit(ref _sh[100], _ln[100], ((V)(11D)), ((V)((-11D))), ((V)((-14D))), ((V)((-14D)))), Lit(ref _sh[101], _ln[101], ((V)(8D)), ((V)((-8D))), ((V)((-16D))), ((V)((-16D)))), ((V)("s"))), "to", ref _mc889[153], ((V)(360D)), Lit(ref _sh[99], _ln[99], (GetC(SB_880, "hLx", ref _ic890[155]) is var _t918 && Truthy(_t918) ? _t918 : ((V)(0D))), (GetC(SB_880, "hRx", ref _ic890[156]) is var _t919 && Truthy(_t919) ? _t919 : ((V)(0D))), (GetC(SB_880, "hLy", ref _ic890[157]) is var _t920 && Truthy(_t920) ? _t920 : ((V)(0D))), (GetC(SB_880, "hRy", ref _ic890[158]) is var _t921 && Truthy(_t921) ? _t921 : ((V)(0D))), (GetC(SB_880, "armL", ref _ic890[159]) is var _t922 && Truthy(_t922) ? _t922 : ((V)(0D))), (GetC(SB_880, "armR", ref _ic890[160]) is var _t923 && Truthy(_t923) ? _t923 : ((V)(0D))), ((V)(0D))), ((V)("io"))), "e", ref _mc889[154], ((V)("blink2")));
InvokeC(InvokeC(t_885, "to", ref _mc889[155], ((V)(240D)), Lit(ref _sh[103], _ln[103], ((V)(1D)), ((V)(0.6))), ((V)("o"))), "wait", ref _mc889[156], ((V)(160D)));
return InvokeC(t_885, "out", ref _mc889[157], Lit(ref _sh[104], _ln[104], ((V)(JsStrBuf.Begin().V(kind_883).S("out").End())), ((V)(320D)), fx_884));
return default;
}, 6, "wakeUp", false);
bedOut_53 = Fn((V _self924, int _argc925, V SB_931, V P_932, V X_933, V kind_934, V[] _rest926) => {
MC[] _mc945 = _mc;
IC[] _ic942 = _ic;
V B_936 = default;
V t_937 = default;
V fL_938 = default;
V fR_939 = default;
V hop_940 = default;
V st_941 = default;
V fx_935 = default;
if (_self924.IsNullish) _self924 = GlobalV;
fx_935 = (_argc925 > 4 ? _rest926[0] : V.Undef);
B_936 = Call(o_10, V.Undef, SB_931, Lit(ref _sh[105], _ln[105], ((V)((SEqS(kind_934, "bed") ? 0.55 : 0D))), ((V)(1D)), ((V)(0.6))));
t_937 = Call(TL_11, V.Undef, B_936);
fL_938 = (GetC(SB_931, "footL", ref _ic942[161]) is var _t943 && Truthy(_t943) ? _t943 : ((V)(0D)));
fR_939 = (GetC(SB_931, "footR", ref _ic942[162]) is var _t944 && Truthy(_t944) ? _t944 : ((V)(0D)));
if (SEqS(kind_934, "bed")) {
InvokeC(InvokeC(Invoke(t_937, "osc", ((V)(660D)), ((V)(3D)), Lit(ref _sh[108], _ln[108], Add(fL_938, ((V)(3D))), fR_939, ((V)(0.42))), Lit(ref _sh[109], _ln[109], fL_938, Add(fR_939, ((V)(3D))), ((V)(0.32))), ((V)("o"))), "to", ref _mc945[158], ((V)(240D)), Lit(ref _sh[107], _ln[107], ((V)(0D)), Add(fL_938, ((V)(3.6))), Add(fR_939, ((V)(3.6))), ((V)(0.3))), ((V)("o"))), "to", ref _mc945[159], ((V)(220D)), Lit(ref _sh[106], _ln[106], fL_938, fR_939, ((V)(0D))));
} else {
if (SEqS(kind_934, "bean")) {
InvokeC(Invoke(InvokeC(t_937, "to", ref _mc945[160], ((V)(300D)), Lit(ref _sh[113], _ln[113], Add((GetC(SB_931, "sq", ref _ic942[165]) is var _t948 && Truthy(_t948) ? _t948 : ((V)(0D))), ((V)(0.12))), ((V)((ToNum((GetC(SB_931, "lift", ref _ic942[166]) is var _t949 && Truthy(_t949) ? _t949 : ((V)(0D)))) - 1D)))), ((V)("io"))), "osc", ((V)(640D)), ((V)(3D)), Lit(ref _sh[111], _ln[111], ((V)(1D)), ((V)(3D))), Lit(ref _sh[112], _ln[112], ((V)((-1D))), ((V)((-3D)))), ((V)("s"))), "to", ref _mc945[161], ((V)(200D)), Lit(ref _sh[110], _ln[110], ((V)(0D)), ((V)(0D)), (GetC(SB_931, "sq", ref _ic942[163]) is var _t946 && Truthy(_t946) ? _t946 : ((V)(0D))), (GetC(SB_931, "lift", ref _ic942[164]) is var _t947 && Truthy(_t947) ? _t947 : ((V)(0D)))), ((V)("io")));
} else {
Invoke(t_937, "osc", ((V)(600D)), ((V)(2D)), Lit(ref _sh[114], _ln[114], ((V)(0.8))), Lit(ref _sh[115], _ln[115], ((V)((-0.8)))), ((V)("s")));
}
}
hop_940 = GetC(t_937, "t", ref _ic942[167]);
Call(exitMove_22, V.Undef, t_937, B_936, (GetC(P_932, "up", ref _ic942[168]) is var _t950 && Truthy(_t950) ? _t950 : ((V)("hop"))));
InvokeC(t_937, "to", ref _mc945[162], ((V)(160D)), Lit(ref _sh[116], _ln[116], ((V)(0D)), ((V)(0D))), ((V)("io")));
st_941 = InvokeC(t_937, "out", ref _mc945[163], Lit(ref _sh[117], _ln[117], ((V)("idle")), ((V)(200D)), fx_935));
SetC(st_941, "hop", hop_940, ref _ic942[169]);
return st_941;
return default;
}, 5, "bedOut", false);
bedBuild_55 = Fn((V _self951, int _argc952, V key_958, V X_959, V _a956, V _a957, V[] _rest953) => {
MC[] _mc999 = _mc;
IC[] _ic973 = _ic;
V P_960 = default;
V SB_961 = default;
V nm_962 = default;
V fx_963 = default;
V fl_964 = default;
V sea_965 = default;
V adj_966 = default;
V LB_967 = default;
V LN_968 = default;
V CB_969 = default;
V S_970 = default;
if (_self951.IsNullish) _self951 = GlobalV;
X_959 = (X_959 is var _t971 && Truthy(_t971) ? _t971 : NewObj(0).V);
P_960 = (GetK(PROF_35, key_958) is var _t972 && Truthy(_t972) ? _t972 : NewObj(0).V);
SB_961 = Call(o_10, V.Undef, SIT0_17, (GetC(P_960, "pose", ref _ic973[170]) is var _t974 && Truthy(_t974) ? _t974 : NewObj(0).V));
nm_962 = Fn((V _arrowThis982, int _argc975, V n_981, V _a978, V _a979, V _a980, V[] _rest976) => {
return (Truthy(key_958) ? ((V)(JsStrBuf.Begin().V(n_981).S("@").V(key_958).End())) : n_981);
}, 1, "", true);
fx_963 = Call(sleepFx_47, V.Undef, GetC(X_959, "dr", ref _ic973[171]), GetC(X_959, "zc", ref _ic973[172]), GetC(X_959, "qy", ref _ic973[173]));
fl_964 = (SEqS(GetC(P_960, "dn", ref _ic973[174]), "float") ? V.True : V.False);
sea_965 = ((SEqS(GetC(P_960, "dn", ref _ic973[175]), "flop") && SEqN(GetC((GetC(P_960, "pose", ref _ic973[176]) is var _t983 && Truthy(_t983) ? _t983 : NewObj(0).V), "sit", ref _ic973[177]), 0D)) ? V.True : V.False);
adj_966 = (Truthy(fl_964) ? Lit(ref _sh[118], _ln[118], ((V)(0D)), ((V)(1.2))) : (Truthy(sea_965) ? Lit(ref _sh[119], _ln[119], ((V)(0D)), ((V)((-0.1))), ((V)(4D)), ((V)((-1.6)))) : NewObj(0).V));
LB_967 = Call(o_10, V.Undef, SB_961, LIE0_40, adj_966, (GetC(X_959, "lp", ref _ic973[178]) is var _t984 && Truthy(_t984) ? _t984 : NewObj(0).V));
LN_968 = Call(o_10, V.Undef, LB_967, Lit(ref _sh[120], _ln[120], ((V)(0D))), (GetC(X_959, "np", ref _ic973[179]) is var _t985 && Truthy(_t985) ? _t985 : NewObj(0).V));
CB_969 = Call(o_10, V.Undef, SB_961, CURL0_41, (Truthy(fl_964) ? Lit(ref _sh[121], _ln[121], ((V)(0D)), ((V)(0.4))) : NewObj(0).V), (GetC(X_959, "bp", ref _ic973[180]) is var _t986 && Truthy(_t986) ? _t986 : NewObj(0).V));
S_970 = NewObj(0).V;
InvokeC(Arr(Arr(((V)("bed")), LB_967), Arr(((V)("lie")), LN_968), Arr(((V)("bean")), CB_969)), "forEach", ref _mc999[164], Fn((V _arrowThis998, int _argc987, V _a989, V _a990, V _a991, V _a992, V[] _rest988) => {
V k_995 = default;
V @base_997 = default;
{ V _t993 = ListOf(_a989);
{ V _t994 = GetIdx(_t993, 0D);
k_995 = _t994; }
{ V _t996 = GetIdx(_t993, 1D);
@base_997 = _t996; }
}
SetK(S_970, Call(nm_962, V.Undef, ((V)(JsStrBuf.Begin().V(k_995).S("in").End()))), Call(bedIn_51, V.Undef, SB_961, @base_997, P_960, X_959, k_995, fx_963));
SetK(S_970, Call(nm_962, V.Undef, k_995), Call(sleepHold_50, V.Undef, @base_997, X_959, k_995, fx_963));
SetK(S_970, Call(nm_962, V.Undef, ((V)(JsStrBuf.Begin().V(k_995).S("wake").End()))), Call(wakeUp_52, V.Undef, @base_997, SB_961, P_960, X_959, k_995, fx_963));
SetK(S_970, Call(nm_962, V.Undef, ((V)(JsStrBuf.Begin().V(k_995).S("out").End()))), Call(bedOut_53, V.Undef, SB_961, P_960, X_959, k_995, fx_963));
return default;
}, 1, "", true));
InvokeC(R_8, "add", ref _mc999[165], S_970);
SetC(R_8, "HS", Object_assign((GetC(R_8, "HS", ref _ic973[181]) is var _t1000 && Truthy(_t1000) ? _t1000 : NewObj(0).V), S_970), ref _ic973[182]);
if (Truthy(key_958)) {
SetK(BED_54, key_958, X_959);
}
return default;
}, 2, "bedBuild", false);
stroke_60 = Fn((V _self1001, int _argc1002, V t_1008, V d_1009, V B_1010, V sw_1011, V[] _rest1003) => {
MC[] _mc1026 = _mc;
IC[] _ic1019 = _ic;
double n_1013 = 0;
double h_1014 = 0;
V L_1015 = default;
V Q_1016 = default;
V xa_1017 = default;
V xb_1018 = default;
V X_1012 = default;
if (_self1001.IsNullish) _self1001 = GlobalV;
X_1012 = (_argc1002 > 4 ? _rest1003[0] : V.Undef);
n_1013 = Max(1D, Round((ToNum(d_1009) / (SEqS(sw_1011, "glide") ? 1400D : (SEqS(sw_1011, "float") ? 1600D : (SEqS(sw_1011, "bob") ? 1300D : 900D))))));
h_1014 = ((ToNum(d_1009) / n_1013) / 2D);
L_1015 = (GetC(B_1010, "lift", ref _ic1019[183]) is var _t1020 && Truthy(_t1020) ? _t1020 : ((V)(0D)));
Q_1016 = (GetC(B_1010, "sq", ref _ic1019[184]) is var _t1021 && Truthy(_t1021) ? _t1021 : ((V)(0D)));
xa_1017 = (GetC(X_1012, "ka", ref _ic1019[185]) is var _t1022 && Truthy(_t1022) ? _t1022 : NewObj(0).V);
xb_1018 = (GetC(X_1012, "kb", ref _ic1019[186]) is var _t1023 && Truthy(_t1023) ? _t1023 : NewObj(0).V);
{
double i_1024 = 0;
i_1024 = 0D;
while (true) {
if (!((i_1024 < n_1013))) break;
if (SEqS(sw_1011, "glide")) {
InvokeC(InvokeC(t_1008, "to", ref _mc1026[166], ((V)(h_1014)), Call(o_10, V.Undef, Lit(ref _sh[123], _ln[123], ((V)(18D)), ((V)(1.6)), ((V)(0.6)), Add(L_1015, ((V)(0.6))), ((V)((-1.5)))), GetC(X_1012, "sa", ref _ic1019[188])), ((V)("s"))), "to", ref _mc1026[167], ((V)(h_1014)), Call(o_10, V.Undef, Lit(ref _sh[122], _ln[122], ((V)((-18D))), ((V)((-1.6))), ((V)((-0.6))), ((V)((ToNum(L_1015) - 0.3))), ((V)(1.5))), GetC(X_1012, "sb", ref _ic1019[187])), ((V)("s")));
} else {
if (SEqS(sw_1011, "float")) {
InvokeC(InvokeC(t_1008, "to", ref _mc1026[168], ((V)(h_1014)), Call(o_10, V.Undef, Lit(ref _sh[125], _ln[125], Add(L_1015, ((V)(1.6))), ((V)((ToNum(Q_1016) - 0.03))), ((V)(2D)), Add((GetC(B_1010, "armL", ref _ic1019[192]) is var _t1029 && Truthy(_t1029) ? _t1029 : ((V)(0D))), ((V)(14D))), ((V)((ToNum((GetC(B_1010, "armR", ref _ic1019[193]) is var _t1030 && Truthy(_t1030) ? _t1030 : ((V)(0D)))) - 6D)))), GetC(X_1012, "sa", ref _ic1019[194])), ((V)("s"))), "to", ref _mc1026[169], ((V)(h_1014)), Call(o_10, V.Undef, Lit(ref _sh[124], _ln[124], ((V)((ToNum(L_1015) - 0.4))), Add(Q_1016, ((V)(0.03))), ((V)((-2D))), ((V)((ToNum((GetC(B_1010, "armL", ref _ic1019[189]) is var _t1027 && Truthy(_t1027) ? _t1027 : ((V)(0D)))) - 6D))), Add((GetC(B_1010, "armR", ref _ic1019[190]) is var _t1028 && Truthy(_t1028) ? _t1028 : ((V)(0D))), ((V)(14D)))), GetC(X_1012, "sb", ref _ic1019[191])), ((V)("s")));
} else {
if (SEqS(sw_1011, "bob")) {
InvokeC(InvokeC(t_1008, "to", ref _mc1026[170], ((V)(h_1014)), Call(o_10, V.Undef, Lit(ref _sh[127], _ln[127], Add(L_1015, ((V)(1.3))), ((V)((ToNum(Q_1016) - 0.04))), ((V)(0.14)), ((V)(1.5))), GetC(X_1012, "sa", ref _ic1019[196])), ((V)("s"))), "to", ref _mc1026[171], ((V)(h_1014)), Call(o_10, V.Undef, Lit(ref _sh[126], _ln[126], ((V)((ToNum(L_1015) - 0.5))), Add(Q_1016, ((V)(0.04))), ((V)((-0.14))), ((V)((-1.5)))), GetC(X_1012, "sb", ref _ic1019[195])), ((V)("s")));
} else {
InvokeC(InvokeC(t_1008, "to", ref _mc1026[172], ((V)(h_1014)), Call(o_10, V.Undef, Lit(ref _sh[129], _ln[129], Add((GetC(B_1010, "armL", ref _ic1019[200]) is var _t1033 && Truthy(_t1033) ? _t1033 : ((V)(0D))), ((V)(26D))), ((V)((ToNum((GetC(B_1010, "armR", ref _ic1019[201]) is var _t1034 && Truthy(_t1034) ? _t1034 : ((V)(0D)))) - 16D))), ((V)(2.6)), ((V)(0.5)), Add(L_1015, ((V)(0.8))), ((V)((-2.2))), ((V)(1.4)), ((V)(0D))), GetC(X_1012, "sa", ref _ic1019[202])), ((V)("s"))), "to", ref _mc1026[173], ((V)(h_1014)), Call(o_10, V.Undef, Lit(ref _sh[128], _ln[128], ((V)((ToNum((GetC(B_1010, "armL", ref _ic1019[197]) is var _t1031 && Truthy(_t1031) ? _t1031 : ((V)(0D)))) - 16D))), Add((GetC(B_1010, "armR", ref _ic1019[198]) is var _t1032 && Truthy(_t1032) ? _t1032 : ((V)(0D))), ((V)(26D))), ((V)((-2.6))), ((V)((-0.5))), ((V)((ToNum(L_1015) - 0.3))), ((V)(2.2)), ((V)(0D)), ((V)(1.4))), GetC(X_1012, "sb", ref _ic1019[199])), ((V)("s")));
}
}
}
if (NumTruthy((i_1024 % 2D))) {
InvokeC(t_1008, "fx", ref _mc1026[174], ((V)("drop")), ((V)((((i_1024 % 4D) == 1D) ? "sideL" : "sideR"))), ((V)(2D)));
}
i_1024++;
}
}
return InvokeC(t_1008, "back", ref _mc1026[175], ((V)(260D)), Arr(((V)("armL")), ((V)("armR")), ((V)("tilt")), ((V)("x")), ((V)("lift")), ((V)("htilt")), ((V)("footL")), ((V)("footR")), ((V)("wag")), ((V)("sq")), ((V)("turn"))));
return default;
}, 5, "stroke", false);
shakeDry_61 = Fn((V _self1035, int _argc1036, V t_1042, V X_1043, V _a1040, V _a1041, V[] _rest1037) => {
MC[] _mc1050 = _mc;
IC[] _ic1048 = _ic;
V k_1044 = default;
V A_1045 = default;
V Bv_1046 = default;
V z_1047 = default;
if (_self1035.IsNullish) _self1035 = GlobalV;
k_1044 = (GetC(X_1043, "k", ref _ic1048[203]) is var _t1049 && Truthy(_t1049) ? _t1049 : NewObj(0).V);
A_1045 = Call(o_10, V.Undef, Lit(ref _sh[130], _ln[130], ((V)(1.7)), ((V)(8D)), ((V)((-7D))), ((V)((-14D))), ((V)(12D)), ((V)(0.03)), ((V)(0.7)), ((V)(0.2))), GetC(k_1044, "a", ref _ic1048[204]));
Bv_1046 = Call(o_10, V.Undef, Lit(ref _sh[131], _ln[131], ((V)((-1.7))), ((V)((-8D))), ((V)(7D)), ((V)(12D)), ((V)((-14D))), ((V)((-0.02))), ((V)(0.7)), ((V)(0.2))), GetC(k_1044, "b", ref _ic1048[205]));
InvokeC(t_1042, "to", ref _mc1050[176], ((V)(220D)), Lit(ref _sh[132], _ln[132], ((V)(0.08)), ((V)(0.5)), ((V)(1D)), ((V)(0D))), ((V)("io")));
{
double j_1051 = 0;
j_1051 = 0D;
while (true) {
if (!((j_1051 < 3D))) break;
Invoke(t_1042, "osc", ((V)(340D)), ((V)(3D)), A_1045, Bv_1046, ((V)("l")));
InvokeC(InvokeC(t_1042, "fx", ref _mc1050[177], ((V)("splash")), ((V)(((j_1051 == 1D) ? "head" : "body"))), ((V)(((j_1051 == 1D) ? 5D : 7D)))), "fx", ref _mc1050[178], ((V)("drop")), ((V)((NumTruthy((j_1051 % 2D)) ? "sideL" : "sideR"))), ((V)(4D)));
j_1051++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(t_1042, "to", ref _mc1050[179], ((V)(160D)), Lit(ref _sh[135], _ln[135], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.2))), ((V)("io"))), "to", ref _mc1050[180], ((V)(220D)), Call(o_10, V.Undef, Lit(ref _sh[134], _ln[134], ((V)((-0.09))), ((V)(2D)), ((V)(0.6)), ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0D)), ((V)(0D))), GetC(k_1044, "f", ref _ic1048[206])), ((V)("o"))), "to", ref _mc1050[181], ((V)(240D)), Lit(ref _sh[133], _ln[133], ((V)(0.03)), ((V)(0D))), ((V)("i"))), "e", ref _mc1050[182], ((V)("blink2")));
z_1047 = Lit(ref _sh[136], _ln[136], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
InvokeC(Object_keys(Call(o_10, V.Undef, GetC(k_1044, "a", ref _ic1048[207]), GetC(k_1044, "f", ref _ic1048[208]))), "forEach", ref _mc1050[183], Fn((V _arrowThis1060, int _argc1053, V p_1059, V _a1056, V _a1057, V _a1058, V[] _rest1054) => {
return SetK(z_1047, p_1059, (GetK(REST_9, p_1059) is var _t1061 && Truthy(_t1061) ? _t1061 : ((V)(0D))));
}, 1, "", true));
return InvokeC(t_1042, "to", ref _mc1050[184], ((V)(320D)), z_1047, ((V)("io")));
return default;
}, 2, "shakeDry", false);
wHold_66 = Fn((V _self1062, int _argc1063, V B_1069, V X_1070, V kind_1071, V sw_1072, V[] _rest1064) => {
MC[] _mc1089 = _mc;
IC[] _ic1090 = _ic;
V t_1073 = default;
V v_1074 = default;
V bt_1075 = default;
V g_1076 = default;
V L_1077 = default;
V BK_1078 = default;
V sig_1079 = default;
V st_1080 = default;
if (_self1062.IsNullish) _self1062 = GlobalV;
t_1073 = Call(TL_11, V.Undef, B_1069);
v_1074 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1069), "forEach", ref _mc1089[185], Fn((V _arrowThis1088, int _argc1081, V p_1087, V _a1084, V _a1085, V _a1086, V[] _rest1082) => {
return SetK(v_1074, p_1087, GetK(B_1069, p_1087));
}, 1, "", true));
InvokeC(t_1073, "to", ref _mc1089[186], ((V)(10D)), v_1074);
bt_1075 = Arr();
g_1076 = (GetC(X_1070, "gap", ref _ic1090[209]) is var _t1091 && Truthy(_t1091) ? _t1091 : (SEqS(kind_1071, "swim") ? Arr(((V)(1800D)), ((V)(2400D)), ((V)(2000D)), ((V)(2600D))) : Arr(((V)(1700D)), ((V)(2300D)), ((V)(1900D)), ((V)(2500D)))));
L_1077 = (GetK(X_1070, ((V)(JsStrBuf.Begin().V(kind_1071).S("Ord").End()))) is var _t1092 && Truthy(_t1092) ? _t1092 : GetK(WORD_65, kind_1071));
BK_1078 = (SEqS(kind_1071, "tub") ? TB_62 : (SEqS(kind_1071, "shower") ? SB0_63 : WB0_64));
sig_1079 = (SEqS(kind_1071, "swim") ? (GetC(X_1070, "ws", ref _ic1090[210]) is var _t1093 && Truthy(_t1093) ? _t1093 : GetC(X_1070, "s", ref _ic1090[211])) : (SEqS(kind_1071, "shower") ? (GetC(X_1070, "ss", ref _ic1090[212]) is var _t1094 && Truthy(_t1094) ? _t1094 : GetC(X_1070, "s", ref _ic1090[213])) : GetC(X_1070, "s", ref _ic1090[214])));
InvokeC(L_1077, "forEach", ref _mc1089[189], Fn((V _arrowThis1103, int _argc1095, V n_1101, V i_1102, V _a1099, V _a1100, V[] _rest1096) => {
MC[] _mc1105 = _mc;
IC[] _ic1106 = _ic;
V a_1104 = default;
if (SEqS(kind_1071, "swim")) {
Call(stroke_60, V.Undef, t_1073, GetIdx(g_1076, (ToNum(i_1102) % ToNum(GetLen(g_1076)))), B_1069, sw_1072, X_1070);
} else {
InvokeC(t_1073, "wait", ref _mc1105[187], GetIdx(g_1076, (ToNum(i_1102) % ToNum(GetLen(g_1076)))));
}
a_1104 = GetC(t_1073, "t", ref _ic1106[215]);
if (SEqS(n_1101, "sig")) {
if (!(Truthy(sig_1079))) {
return default;
}
Call(sig_1079, V.Undef, t_1073);
} else {
InvokeK(BK_1078, n_1101, t_1073);
}
PushC(bt_1075, ref _mc1105[188], Arr(n_1101, a_1104, GetC(t_1073, "t", ref _ic1106[216])));
return default;
}, 2, "", true));
if (SEqS(kind_1071, "swim")) {
Call(stroke_60, V.Undef, t_1073, ((V)(1600D)), B_1069, sw_1072, X_1070);
} else {
InvokeC(t_1073, "wait", ref _mc1089[190], ((V)(1400D)));
}
st_1080 = InvokeC(t_1073, "out", ref _mc1089[191], Lit(ref _sh[137], _ln[137], ((V)((SEqS(kind_1071, "swim") ? 0.4 : 0.8))), (!SEqS(kind_1071, "shower") ? V.True : V.False), ((V)(520D))), (true ? V.True : V.False));
SetC(st_1080, "beats", bt_1075, ref _ic1090[217]);
return st_1080;
return default;
}, 4, "wHold", false);
tubIn_67 = Fn((V _self1107, int _argc1108, V B_1114, V P_1115, V X_1116, V _a1113, V[] _rest1109) => {
MC[] _mc1121 = _mc;
IC[] _ic1120 = _ic;
V t_1117 = default;
V fl_1118 = default;
V v_1119 = default;
if (_self1107.IsNullish) _self1107 = GlobalV;
t_1117 = Call(TL_11, V.Undef, REST_9);
fl_1118 = (SEqS(GetC(P_1115, "dn", ref _ic1120[218]), "float") ? V.True : V.False);
if (Truthy(fl_1118)) {
InvokeC(InvokeC(t_1117, "to", ref _mc1121[192], ((V)(300D)), Lit(ref _sh[139], _ln[139], ((V)(6D)), ((V)((-0.04))), ((V)(0.4))), ((V)("o"))), "to", ref _mc1121[193], ((V)(500D)), Lit(ref _sh[138], _ln[138], ((V)(9D)), ((V)(0.25)), ((V)(1D))), ((V)("s")));
} else {
InvokeC(InvokeC(InvokeC(t_1117, "to", ref _mc1121[194], ((V)(160D)), Lit(ref _sh[142], _ln[142], ((V)(0.12)), ((V)((-8D))), ((V)((-8D)))), ((V)("io"))), "to", ref _mc1121[195], ((V)(260D)), Lit(ref _sh[141], _ln[141], ((V)(9D)), ((V)((-0.12))), ((V)(2.4)), ((V)(2.4)), ((V)(50D)), ((V)(50D)), ((V)(0.3))), ((V)("o"))), "to", ref _mc1121[196], ((V)(10D)), Lit(ref _sh[140], _ln[140], ((V)(0.25)), ((V)(1D))));
}
InvokeC(InvokeC(InvokeC(InvokeC(t_1117, "to", ref _mc1121[197], ((V)(230D)), Lit(ref _sh[143], _ln[143], ((V)(0D)), ((V)(0.14)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.45)), ((V)(40D)), ((V)(40D))), ((V)("i"))), "fx", ref _mc1121[198], ((V)("splash")), ((V)("belly")), ((V)(9D))), "fx", ref _mc1121[199], ((V)("drop")), ((V)("sideL")), ((V)(3D))), "fx", ref _mc1121[200], ((V)("drop")), ((V)("sideR")), ((V)(3D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_1117, "to", ref _mc1121[201], ((V)(220D)), Lit(ref _sh[146], _ln[146], ((V)(0.02)), ((V)(0.6)), ((V)(0.4))), ((V)("o"))), "to", ref _mc1121[202], ((V)(1000D)), Call(o_10, V.Undef, B_1114, Lit(ref _sh[145], _ln[145], ((V)(0.65)), ((V)(0.3)), ((V)(1D)), ((V)(0D)))), ((V)("s"))), "to", ref _mc1121[203], ((V)(450D)), Lit(ref _sh[144], _ln[144], ((V)(1D)), GetC(B_1114, "close", ref _ic1120[219]), ((V)(0D))), ((V)("o"))), "fx", ref _mc1121[204], ((V)("bubble")), ((V)("belly")), ((V)(2D)));
if (Truthy(GetC(X_1116, "inX", ref _ic1120[220]))) {
InvokeC(X_1116, "inX", ref _mc1121[205], t_1117, B_1114);
}
v_1119 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1114), "forEach", ref _mc1121[206], Fn((V _arrowThis1129, int _argc1122, V p_1128, V _a1125, V _a1126, V _a1127, V[] _rest1123) => {
return SetK(v_1119, p_1128, GetK(B_1114, p_1128));
}, 1, "", true));
InvokeC(t_1117, "to", ref _mc1121[207], ((V)(200D)), v_1119, ((V)("io")));
return InvokeC(t_1117, "out", ref _mc1121[208], Lit(ref _sh[147], _ln[147], ((V)("tub")), ((V)(240D))));
return default;
}, 3, "tubIn", false);
tubOut_68 = Fn((V _self1130, int _argc1131, V B_1137, V P_1138, V X_1139, V _a1136, V[] _rest1132) => {
MC[] _mc1144 = _mc;
IC[] _ic1145 = _ic;
V t_1140 = default;
V hop_1141 = default;
V z_1142 = default;
V st_1143 = default;
if (_self1130.IsNullish) _self1130 = GlobalV;
t_1140 = Call(TL_11, V.Undef, B_1137);
InvokeC(InvokeC(t_1140, "to", ref _mc1144[209], ((V)(400D)), Lit(ref _sh[149], _ln[149], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1144[210], ((V)(520D)), Lit(ref _sh[148], _ln[148], ((V)(0D)), ((V)(0.5)), ((V)(1.5)), ((V)((-0.03))), ((V)(0.15)), ((V)(30D)), ((V)(30D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_1140, "to", ref _mc1144[211], ((V)(160D)), Lit(ref _sh[152], _ln[152], ((V)(0.1)), ((V)((-6D))), ((V)((-6D)))), ((V)("io"))), "to", ref _mc1144[212], ((V)(250D)), Lit(ref _sh[151], _ln[151], ((V)(9D)), ((V)((-0.12))), ((V)(0.12)), ((V)(0D)), ((V)(2.4)), ((V)(2.4)), ((V)(40D)), ((V)(40D))), ((V)("o"))), "to", ref _mc1144[213], ((V)(10D)), Lit(ref _sh[150], _ln[150], ((V)(0D)), ((V)(0D)), ((V)(1D))));
hop_1141 = GetC(t_1140, "t", ref _ic1145[221]);
InvokeC(t_1140, "to", ref _mc1144[214], ((V)(210D)), Lit(ref _sh[153], _ln[153], ((V)(0D)), ((V)(0.1)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
Call(shakeDry_61, V.Undef, t_1140, X_1139);
z_1142 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1137), "forEach", ref _mc1144[215], Fn((V _arrowThis1153, int _argc1146, V p_1152, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
return SetK(z_1142, p_1152, (GetK(REST_9, p_1152) is var _t1154 && Truthy(_t1154) ? _t1154 : ((V)(0D))));
}, 1, "", true));
InvokeC(t_1140, "to", ref _mc1144[216], ((V)(200D)), z_1142, ((V)("io")));
st_1143 = InvokeC(t_1140, "out", ref _mc1144[217], Lit(ref _sh[154], _ln[154], ((V)("idle")), ((V)(200D))));
SetC(st_1143, "hop", hop_1141, ref _ic1145[222]);
return st_1143;
return default;
}, 3, "tubOut", false);
showerIn_69 = Fn((V _self1155, int _argc1156, V B_1162, V X_1163, V _a1160, V _a1161, V[] _rest1157) => {
MC[] _mc1166 = _mc;
IC[] _ic1175 = _ic;
V t_1164 = default;
V v_1165 = default;
if (_self1155.IsNullish) _self1155 = GlobalV;
t_1164 = Call(TL_11, V.Undef, REST_9);
InvokeC(InvokeC(InvokeC(InvokeC(t_1164, "to", ref _mc1166[218], ((V)(220D)), Lit(ref _sh[158], _ln[158], ((V)(2D)), ((V)(1.2)), ((V)(2D))), ((V)("io"))), "to", ref _mc1166[219], ((V)(220D)), Lit(ref _sh[157], _ln[157], ((V)(0D)), ((V)(2D)), ((V)(0.4)), ((V)((-2D)))), ((V)("io"))), "to", ref _mc1166[220], ((V)(200D)), Lit(ref _sh[156], _ln[156], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-0.9))), ((V)((-0.1)))), ((V)("io"))), "to", ref _mc1166[221], ((V)(300D)), Lit(ref _sh[155], _ln[155], ((V)(1D))), ((V)("o")));
InvokeC(InvokeC(Invoke(InvokeC(t_1164, "to", ref _mc1166[222], ((V)(110D)), Lit(ref _sh[162], _ln[162], ((V)(1D)), ((V)((-0.07))), ((V)(0.45)), ((V)(0.5)), ((V)(34D)), ((V)(34D)), ((V)(1D))), ((V)("o"))), "osc", ((V)(560D)), ((V)(6D)), Lit(ref _sh[160], _ln[160], ((V)(0.7))), Lit(ref _sh[161], _ln[161], ((V)((-0.7)))), ((V)("l"))), "to", ref _mc1166[223], ((V)(260D)), Lit(ref _sh[159], _ln[159], ((V)(0.7)), ((V)(0D)))), "fx", ref _mc1166[224], ((V)("splash")), ((V)("head")), ((V)(4D)));
v_1165 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1162), "forEach", ref _mc1166[225], Fn((V _arrowThis1174, int _argc1167, V p_1173, V _a1170, V _a1171, V _a1172, V[] _rest1168) => {
return SetK(v_1165, p_1173, GetK(B_1162, p_1173));
}, 1, "", true));
InvokeC(InvokeC(t_1164, "to", ref _mc1166[226], ((V)(700D)), Call(o_10, V.Undef, v_1165, Lit(ref _sh[164], _ln[164], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.2)))), ((V)("io"))), "to", ref _mc1166[227], ((V)(300D)), Lit(ref _sh[163], _ln[163], GetC(B_1162, "stm", ref _ic1175[223]), ((V)(0D))), ((V)("s")));
if (Truthy(GetC(X_1163, "inX", ref _ic1175[224]))) {
InvokeC(X_1163, "inX", ref _mc1166[228], t_1164, B_1162);
}
return InvokeC(t_1164, "out", ref _mc1166[229], Lit(ref _sh[165], _ln[165], ((V)("shower")), ((V)(220D))));
return default;
}, 2, "showerIn", false);
showerOut_70 = Fn((V _self1176, int _argc1177, V B_1183, V X_1184, V _a1181, V _a1182, V[] _rest1178) => {
MC[] _mc1187 = _mc;
V t_1185 = default;
V z_1186 = default;
if (_self1176.IsNullish) _self1176 = GlobalV;
t_1185 = Call(TL_11, V.Undef, B_1183);
InvokeC(InvokeC(t_1185, "to", ref _mc1187[230], ((V)(320D)), Lit(ref _sh[167], _ln[167], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1187[231], ((V)(300D)), Lit(ref _sh[166], _ln[166], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(shakeDry_61, V.Undef, t_1185, X_1184);
InvokeC(InvokeC(InvokeC(t_1185, "to", ref _mc1187[232], ((V)(220D)), Lit(ref _sh[170], _ln[170], ((V)(2D)), ((V)(1.2))), ((V)("io"))), "to", ref _mc1187[233], ((V)(220D)), Lit(ref _sh[169], _ln[169], ((V)(0D)), ((V)(2D)), ((V)(0.4))), ((V)("io"))), "to", ref _mc1187[234], ((V)(180D)), Lit(ref _sh[168], _ln[168], ((V)(0D)), ((V)(0D))), ((V)("io")));
z_1186 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1183), "forEach", ref _mc1187[235], Fn((V _arrowThis1195, int _argc1188, V p_1194, V _a1191, V _a1192, V _a1193, V[] _rest1189) => {
return SetK(z_1186, p_1194, (GetK(REST_9, p_1194) is var _t1196 && Truthy(_t1196) ? _t1196 : ((V)(0D))));
}, 1, "", true));
InvokeC(t_1185, "to", ref _mc1187[236], ((V)(200D)), z_1186, ((V)("io")));
return InvokeC(t_1185, "out", ref _mc1187[237], Lit(ref _sh[171], _ln[171], ((V)("idle")), ((V)(200D))));
return default;
}, 2, "showerOut", false);
swimIn_71 = Fn((V _self1197, int _argc1198, V B_1204, V X_1205, V _a1202, V _a1203, V[] _rest1199) => {
MC[] _mc1213 = _mc;
IC[] _ic1212 = _ic;
V t_1206 = default;
double n_1207 = 0;
V v_1208 = default;
if (_self1197.IsNullish) _self1197 = GlobalV;
t_1206 = Call(TL_11, V.Undef, REST_9);
n_1207 = 4D;
{
double i_1209 = 0;
i_1209 = 0D;
while (true) {
if (!((i_1209 < n_1207))) break;
double u_1211 = 0;
u_1211 = ((i_1209 + 1D) / n_1207);
InvokeC(InvokeC(t_1206, "to", ref _mc1213[238], ((V)(300D)), Lit(ref _sh[172], _ln[172], ((V)((NumTruthy((i_1209 % 2D)) ? 0D : 2.2))), ((V)((NumTruthy((i_1209 % 2D)) ? 2.2 : 0D))), ((V)((NumTruthy((i_1209 % 2D)) ? (-2D) : 2D))), ((V)((ToNum(GetC(B_1204, "wd", ref _ic1212[225])) * u_1211))), ((V)((ToNum(GetC(B_1204, "sk", ref _ic1212[226])) * u_1211))), ((V)((22D + (20D * u_1211)))), ((V)((22D + (20D * u_1211)))), ((V)((ToNum(GetC(B_1204, "sit", ref _ic1212[227])) * u_1211))), ((V)(0.2))), ((V)("io"))), "fx", ref _mc1213[239], ((V)("drop")), ((V)((NumTruthy((i_1209 % 2D)) ? "sideR" : "sideL"))), ((V)(3D)));
i_1209++;
}
}
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_1206, "to", ref _mc1213[240], ((V)(120D)), Lit(ref _sh[176], _ln[176], ((V)(0.9)), ((V)((-0.05))), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "osc", ((V)(500D)), ((V)(5D)), Lit(ref _sh[174], _ln[174], ((V)(0.6))), Lit(ref _sh[175], _ln[175], ((V)((-0.6)))), ((V)("l"))), "to", ref _mc1213[241], ((V)(240D)), Lit(ref _sh[173], _ln[173], ((V)(0D)), ((V)(0.5)), ((V)(1D)), ((V)(0.8)))), "fx", ref _mc1213[242], ((V)("splash")), ((V)("sideL")), ((V)(4D))), "fx", ref _mc1213[243], ((V)("splash")), ((V)("sideR")), ((V)(4D)));
v_1208 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1204), "forEach", ref _mc1213[244], Fn((V _arrowThis1221, int _argc1214, V p_1220, V _a1217, V _a1218, V _a1219, V[] _rest1215) => {
return SetK(v_1208, p_1220, GetK(B_1204, p_1220));
}, 1, "", true));
InvokeC(t_1206, "to", ref _mc1213[245], ((V)(500D)), Call(o_10, V.Undef, v_1208, Lit(ref _sh[177], _ln[177], ((V)(0D)), ((V)(0D)))), ((V)("io")));
if (Truthy(GetC(X_1205, "inX", ref _ic1212[228]))) {
InvokeC(X_1205, "inX", ref _mc1213[246], t_1206, B_1204);
}
return InvokeC(t_1206, "out", ref _mc1213[247], Lit(ref _sh[178], _ln[178], ((V)("swim")), ((V)(220D))));
return default;
}, 2, "swimIn", false);
swimOut_72 = Fn((V _self1222, int _argc1223, V B_1229, V X_1230, V _a1227, V _a1228, V[] _rest1224) => {
MC[] _mc1239 = _mc;
IC[] _ic1237 = _ic;
V t_1231 = default;
double n_1232 = 0;
V z_1233 = default;
if (_self1222.IsNullish) _self1222 = GlobalV;
t_1231 = Call(TL_11, V.Undef, B_1229);
n_1232 = 4D;
{
double i_1234 = 0;
i_1234 = 0D;
while (true) {
if (!((i_1234 < n_1232))) break;
double u_1236 = 0;
u_1236 = (1D - ((i_1234 + 1D) / n_1232));
InvokeC(InvokeC(t_1231, "to", ref _mc1239[248], ((V)(300D)), Lit(ref _sh[179], _ln[179], ((V)((NumTruthy((i_1234 % 2D)) ? 0D : 2.2))), ((V)((NumTruthy((i_1234 % 2D)) ? 2.2 : 0D))), ((V)((NumTruthy((i_1234 % 2D)) ? (-2D) : 2D))), ((V)((ToNum(GetC(B_1229, "wd", ref _ic1237[229])) * u_1236))), ((V)((ToNum(GetC(B_1229, "sk", ref _ic1237[230])) * u_1236))), ((V)(0D)), ((V)((10D + (20D * u_1236)))), ((V)((10D + (20D * u_1236)))), ((V)((ToNum((GetC(B_1229, "sit", ref _ic1237[231]) is var _t1238 && Truthy(_t1238) ? _t1238 : ((V)(0D)))) * u_1236))), ((V)(0D)), ((V)(1D))), ((V)("io"))), "fx", ref _mc1239[249], ((V)("drop")), ((V)((NumTruthy((i_1234 % 2D)) ? "sideR" : "sideL"))), ((V)(3D)));
i_1234++;
}
}
InvokeC(t_1231, "to", ref _mc1239[250], ((V)(160D)), Lit(ref _sh[180], _ln[180], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(shakeDry_61, V.Undef, t_1231, X_1230);
z_1233 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1229), "forEach", ref _mc1239[251], Fn((V _arrowThis1247, int _argc1240, V p_1246, V _a1243, V _a1244, V _a1245, V[] _rest1241) => {
return SetK(z_1233, p_1246, (GetK(REST_9, p_1246) is var _t1248 && Truthy(_t1248) ? _t1248 : ((V)(0D))));
}, 1, "", true));
InvokeC(t_1231, "to", ref _mc1239[252], ((V)(200D)), z_1233, ((V)("io")));
return InvokeC(t_1231, "out", ref _mc1239[253], Lit(ref _sh[181], _ln[181], ((V)("idle")), ((V)(200D))));
return default;
}, 2, "swimOut", false);
waterBuild_74 = Fn((V _self1249, int _argc1250, V key_1256, V X_1257, V _a1254, V _a1255, V[] _rest1251) => {
MC[] _mc1282 = _mc;
IC[] _ic1276 = _ic;
V P_1258 = default;
V nm_1259 = default;
V sw_1260 = default;
V S_1261 = default;
V TBp_1262 = default;
V SHp_1263 = default;
V SWp_1264 = default;
V sk_1265 = default;
if (_self1249.IsNullish) _self1249 = GlobalV;
X_1257 = (X_1257 is var _t1266 && Truthy(_t1266) ? _t1266 : NewObj(0).V);
P_1258 = (GetK(PROF_35, key_1256) is var _t1267 && Truthy(_t1267) ? _t1267 : NewObj(0).V);
nm_1259 = Fn((V _arrowThis1275, int _argc1268, V n_1274, V _a1271, V _a1272, V _a1273, V[] _rest1269) => {
return (Truthy(key_1256) ? ((V)(JsStrBuf.Begin().V(n_1274).S("@").V(key_1256).End())) : n_1274);
}, 1, "", true);
sw_1260 = (GetC(X_1257, "sw", ref _ic1276[232]) is var _t1277 && Truthy(_t1277) ? _t1277 : ((V)((SEqS(GetC(P_1258, "dn", ref _ic1276[233]), "float") ? "float" : "paddle"))));
S_1261 = NewObj(0).V;
TBp_1262 = Call(o_10, V.Undef, BATH0_56, (SEqS(GetC(P_1258, "dn", ref _ic1276[234]), "float") ? Lit(ref _sh[182], _ln[182], ((V)(0D)), ((V)(4D))) : NewObj(0).V), (GetC(X_1257, "bp", ref _ic1276[235]) is var _t1278 && Truthy(_t1278) ? _t1278 : NewObj(0).V));
SHp_1263 = Call(o_10, V.Undef, SHOW0_57, (GetC(X_1257, "hp", ref _ic1276[236]) is var _t1279 && Truthy(_t1279) ? _t1279 : NewObj(0).V));
SWp_1264 = Call(o_10, V.Undef, SWIM0_58, (GetK(SWS_59, sw_1260) is var _t1280 && Truthy(_t1280) ? _t1280 : NewObj(0).V), (GetC(X_1257, "wp", ref _ic1276[237]) is var _t1281 && Truthy(_t1281) ? _t1281 : NewObj(0).V));
SetK(S_1261, Call(nm_1259, V.Undef, ((V)("tubin"))), Call(tubIn_67, V.Undef, TBp_1262, P_1258, X_1257));
SetK(S_1261, Call(nm_1259, V.Undef, ((V)("tub"))), Call(wHold_66, V.Undef, TBp_1262, X_1257, ((V)("tub")), sw_1260));
SetK(S_1261, Call(nm_1259, V.Undef, ((V)("tubout"))), Call(tubOut_68, V.Undef, TBp_1262, P_1258, X_1257));
SetK(S_1261, Call(nm_1259, V.Undef, ((V)("showerin"))), Call(showerIn_69, V.Undef, SHp_1263, X_1257));
SetK(S_1261, Call(nm_1259, V.Undef, ((V)("shower"))), Call(wHold_66, V.Undef, SHp_1263, X_1257, ((V)("shower")), sw_1260));
SetK(S_1261, Call(nm_1259, V.Undef, ((V)("showerout"))), Call(showerOut_70, V.Undef, SHp_1263, X_1257));
SetK(S_1261, Call(nm_1259, V.Undef, ((V)("swimin"))), Call(swimIn_71, V.Undef, SWp_1264, X_1257));
SetK(S_1261, Call(nm_1259, V.Undef, ((V)("swim"))), Call(wHold_66, V.Undef, SWp_1264, X_1257, ((V)("swim")), sw_1260));
SetK(S_1261, Call(nm_1259, V.Undef, ((V)("swimout"))), Call(swimOut_72, V.Undef, SWp_1264, X_1257));
sk_1265 = Call(TL_11, V.Undef, Call(o_10, V.Undef, REST_9, Lit(ref _sh[183], _ln[183], ((V)(1D)))));
Call(shakeDry_61, V.Undef, sk_1265, X_1257);
SetK(S_1261, Call(nm_1259, V.Undef, ((V)("shake"))), InvokeC(sk_1265, "out", ref _mc1282[254], Lit(ref _sh[184], _ln[184], ((V)("idle")), ((V)(200D)))));
InvokeC(R_8, "add", ref _mc1282[255], S_1261);
SetC(R_8, "HS", Object_assign((GetC(R_8, "HS", ref _ic1276[238]) is var _t1283 && Truthy(_t1283) ? _t1283 : NewObj(0).V), S_1261), ref _ic1276[239]);
if (Truthy(key_1256)) {
SetK(WAT_73, key_1256, X_1257);
}
return default;
}, 2, "waterBuild", false);
playHold_81 = Fn((V _self1284, int _argc1285, V B_1291, V X_1292, V kind_1293, V sig_1294, V[] _rest1286) => {
MC[] _mc1309 = _mc;
IC[] _ic1310 = _ic;
V t_1295 = default;
V v_1296 = default;
V bt_1297 = default;
V g_1298 = default;
V BK_1299 = default;
V st_1300 = default;
if (_self1284.IsNullish) _self1284 = GlobalV;
t_1295 = Call(TL_11, V.Undef, B_1291);
v_1296 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1291), "forEach", ref _mc1309[256], Fn((V _arrowThis1308, int _argc1301, V p_1307, V _a1304, V _a1305, V _a1306, V[] _rest1302) => {
return SetK(v_1296, p_1307, GetK(B_1291, p_1307));
}, 1, "", true));
InvokeC(t_1295, "to", ref _mc1309[257], ((V)(10D)), v_1296);
bt_1297 = Arr();
g_1298 = (GetC(X_1292, "pgap", ref _ic1310[240]) is var _t1311 && Truthy(_t1311) ? _t1311 : Arr(((V)(1500D)), ((V)(2100D)), ((V)(1700D)), ((V)(2300D))));
BK_1299 = (SEqS(kind_1293, "swing") ? PB_78 : RB_79);
InvokeC((GetK(X_1292, ((V)(JsStrBuf.Begin().V(kind_1293).S("Ord").End()))) is var _t1324 && Truthy(_t1324) ? _t1324 : GetK(PORD_80, kind_1293)), "forEach", ref _mc1309[261], Fn((V _arrowThis1320, int _argc1312, V n_1318, V i_1319, V _a1316, V _a1317, V[] _rest1313) => {
MC[] _mc1322 = _mc;
IC[] _ic1323 = _ic;
V a_1321 = default;
InvokeC(t_1295, "wait", ref _mc1322[258], GetIdx(g_1298, (ToNum(i_1319) % ToNum(GetLen(g_1298)))));
a_1321 = GetC(t_1295, "t", ref _ic1323[241]);
if (SEqS(n_1318, "sig")) {
if (!(Truthy(sig_1294))) {
return default;
}
Call(sig_1294, V.Undef, t_1295);
} else {
if (SEqS(n_1318, "kick")) {
InvokeC(BEAT_16, "kick", ref _mc1322[259], t_1295);
} else {
InvokeK(BK_1299, n_1318, t_1295, X_1292);
}
}
PushC(bt_1297, ref _mc1322[260], Arr(n_1318, a_1321, GetC(t_1295, "t", ref _ic1323[242])));
return default;
}, 2, "", true));
InvokeC(t_1295, "wait", ref _mc1309[262], ((V)(1200D)));
st_1300 = InvokeC(t_1295, "out", ref _mc1309[263], Lit(ref _sh[185], _ln[185], ((V)(0.6)), (SEqS(kind_1293, "swing") ? V.True : V.False), ((V)(520D))), (true ? V.True : V.False));
SetC(st_1300, "beats", bt_1297, ref _ic1310[243]);
SetC(st_1300, "sync", Call(o_10, V.Undef, Lit(ref _sh[186], _ln[186], ((V)(14D)), ((V)(20D))), (GetC(X_1292, "sy", ref _ic1310[244]) is var _t1325 && Truthy(_t1325) ? _t1325 : NewObj(0).V)), ref _ic1310[245]);
return st_1300;
return default;
}, 4, "playHold", false);
playIn_82 = Fn((V _self1326, int _argc1327, V B_1333, V P_1334, V kind_1335, V _a1332, V[] _rest1328) => {
MC[] _mc1349 = _mc;
IC[] _ic1339 = _ic;
V t_1336 = default;
V dn_1337 = default;
V v_1338 = default;
if (_self1326.IsNullish) _self1326 = GlobalV;
t_1336 = Call(TL_11, V.Undef, REST_9);
dn_1337 = (SEqS(kind_1335, "ride") ? ((SEqS(GetC(P_1334, "dn", ref _ic1339[247]), "float") || SEqS(GetC(P_1334, "dn", ref _ic1339[248]), "flop")) ? GetC(P_1334, "dn", ref _ic1339[246]) : ((V)("climb"))) : (GetC(P_1334, "dn", ref _ic1339[249]) is var _t1340 && Truthy(_t1340) ? _t1340 : ((V)("hop"))));
Call(enterMove_21, V.Undef, t_1336, B_1333, dn_1337);
v_1338 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1333), "forEach", ref _mc1349[264], Fn((V _arrowThis1348, int _argc1341, V p_1347, V _a1344, V _a1345, V _a1346, V[] _rest1342) => {
return SetK(v_1338, p_1347, GetK(B_1333, p_1347));
}, 1, "", true));
InvokeC(t_1336, "to", ref _mc1349[265], ((V)(160D)), v_1338, ((V)("io")));
if (SEqS(kind_1335, "swing")) {
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1336, "to", ref _mc1349[266], ((V)(260D)), Lit(ref _sh[191], _ln[191], ((V)((-0.8))), Add((GetC(B_1333, "pitch", ref _ic1339[262]) is var _t1357 && Truthy(_t1357) ? _t1357 : ((V)(0D))), ((V)(0.12)))), ((V)("io"))), "to", ref _mc1349[267], ((V)(200D)), Lit(ref _sh[190], _ln[190], Add((GetC(B_1333, "sq", ref _ic1339[259]) is var _t1356 && Truthy(_t1356) ? _t1356 : ((V)(0D))), ((V)(0.05))), ((V)(0.5)), Add(GetC(B_1333, "hLy", ref _ic1339[260]), ((V)(1D))), Add(GetC(B_1333, "hRy", ref _ic1339[261]), ((V)(1D)))), ((V)("o"))), "to", ref _mc1349[268], ((V)(280D)), Lit(ref _sh[189], _ln[189], ((V)(0D)), (GetC(B_1333, "pitch", ref _ic1339[255]) is var _t1354 && Truthy(_t1354) ? _t1354 : ((V)(0D))), (GetC(B_1333, "sq", ref _ic1339[256]) is var _t1355 && Truthy(_t1355) ? _t1355 : ((V)(0D))), ((V)(0D)), GetC(B_1333, "hLy", ref _ic1339[257]), GetC(B_1333, "hRy", ref _ic1339[258]), ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc1349[269], ((V)(360D)), Lit(ref _sh[188], _ln[188], ((V)((ToNum((GetC(B_1333, "footL", ref _ic1339[253]) is var _t1352 && Truthy(_t1352) ? _t1352 : ((V)(0D)))) - 0.6))), ((V)((ToNum((GetC(B_1333, "footR", ref _ic1339[254]) is var _t1353 && Truthy(_t1353) ? _t1353 : ((V)(0D)))) - 0.6))), ((V)(1D))), ((V)("io"))), "to", ref _mc1349[270], ((V)(300D)), Lit(ref _sh[187], _ln[187], (GetC(B_1333, "footL", ref _ic1339[250]) is var _t1350 && Truthy(_t1350) ? _t1350 : ((V)(0D))), (GetC(B_1333, "footR", ref _ic1339[251]) is var _t1351 && Truthy(_t1351) ? _t1351 : ((V)(0D))), ((V)(0D)), GetC(B_1333, "hap", ref _ic1339[252])), ((V)("io")));
} else {
InvokeC(Invoke(InvokeC(InvokeC(t_1336, "to", ref _mc1349[271], ((V)(240D)), Lit(ref _sh[196], _ln[196], ((V)(0.4)), Add(GetC(B_1333, "hLx", ref _ic1339[268]), ((V)(1.5))), ((V)((ToNum(GetC(B_1333, "hRx", ref _ic1339[269])) - 1.5)))), ((V)("o"))), "to", ref _mc1349[272], ((V)(300D)), Lit(ref _sh[195], _ln[195], ((V)(0D)), GetC(B_1333, "hLx", ref _ic1339[266]), GetC(B_1333, "hRx", ref _ic1339[267]), ((V)(1D)), ((V)(0.4)), ((V)(1D))), ((V)("io"))), "osc", ((V)(700D)), ((V)(2D)), Lit(ref _sh[193], _ln[193], ((V)(1D)), Add((GetC(B_1333, "sq", ref _ic1339[264]) is var _t1358 && Truthy(_t1358) ? _t1358 : ((V)(0D))), ((V)(0.03)))), Lit(ref _sh[194], _ln[194], ((V)((-0.5))), (GetC(B_1333, "sq", ref _ic1339[265]) is var _t1359 && Truthy(_t1359) ? _t1359 : ((V)(0D)))), ((V)("s"))), "to", ref _mc1349[273], ((V)(260D)), Lit(ref _sh[192], _ln[192], ((V)(0D)), GetC(B_1333, "hap", ref _ic1339[263]), ((V)(0D))), ((V)("io")));
}
return InvokeC(t_1336, "out", ref _mc1349[274], Lit(ref _sh[197], _ln[197], kind_1335, ((V)(220D))));
return default;
}, 3, "playIn", false);
playOut_83 = Fn((V _self1360, int _argc1361, V B_1367, V P_1368, V kind_1369, V _a1366, V[] _rest1362) => {
MC[] _mc1380 = _mc;
IC[] _ic1375 = _ic;
V t_1370 = default;
V f_1371 = default;
V g_1372 = default;
V hop_1373 = default;
V st_1374 = default;
if (_self1360.IsNullish) _self1360 = GlobalV;
t_1370 = Call(TL_11, V.Undef, B_1367);
f_1371 = (GetC(B_1367, "footL", ref _ic1375[270]) is var _t1376 && Truthy(_t1376) ? _t1376 : ((V)(0D)));
g_1372 = (GetC(B_1367, "footR", ref _ic1375[271]) is var _t1377 && Truthy(_t1377) ? _t1377 : ((V)(0D)));
if (SEqS(kind_1369, "swing")) {
InvokeC(Invoke(InvokeC(t_1370, "to", ref _mc1380[275], ((V)(360D)), Lit(ref _sh[201], _ln[201], ((V)((ToNum(f_1371) - 0.8))), ((V)((ToNum(g_1372) - 0.8))), Add((GetC(B_1367, "sq", ref _ic1375[272]) is var _t1378 && Truthy(_t1378) ? _t1378 : ((V)(0D))), ((V)(0.04))), ((V)((ToNum((GetC(B_1367, "pitch", ref _ic1375[273]) is var _t1379 && Truthy(_t1379) ? _t1379 : ((V)(0D)))) - 0.1))), ((V)(0.3))), ((V)("io"))), "osc", ((V)(700D)), ((V)(4D)), Lit(ref _sh[199], _ln[199], ((V)(0.4))), Lit(ref _sh[200], _ln[200], ((V)((-0.4)))), ((V)("l"))), "to", ref _mc1380[276], ((V)(200D)), Lit(ref _sh[198], _ln[198], ((V)(0D)), ((V)(0D))));
} else {
InvokeC(InvokeC(InvokeC(t_1370, "to", ref _mc1380[277], ((V)(400D)), Lit(ref _sh[203], _ln[203], Add((GetC(B_1367, "pitch", ref _ic1375[275]) is var _t1382 && Truthy(_t1382) ? _t1382 : ((V)(0D))), ((V)(0.18))), Add(GetC(B_1367, "hLy", ref _ic1375[276]), ((V)(4D))), Add(GetC(B_1367, "hRy", ref _ic1375[277]), ((V)(4D))), ((V)(0.3))), ((V)("io"))), "wait", ref _mc1380[278], ((V)(500D))), "to", ref _mc1380[279], ((V)(200D)), Lit(ref _sh[202], _ln[202], ((V)(0D)), (GetC(B_1367, "pitch", ref _ic1375[274]) is var _t1381 && Truthy(_t1381) ? _t1381 : ((V)(0D)))));
}
hop_1373 = GetC(t_1370, "t", ref _ic1375[278]);
Call(exitMove_22, V.Undef, t_1370, B_1367, ((SEqS(GetC(P_1368, "up", ref _ic1375[280]), "float") || SEqS(GetC(P_1368, "up", ref _ic1375[281]), "flop")) ? GetC(P_1368, "up", ref _ic1375[279]) : ((V)("hop"))));
InvokeC(InvokeC(InvokeC(t_1370, "to", ref _mc1380[280], ((V)(160D)), Lit(ref _sh[206], _ln[206], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1380[281], ((V)(200D)), Lit(ref _sh[205], _ln[205], ((V)(0.8)), ((V)(1D))), ((V)("o"))), "to", ref _mc1380[282], ((V)(240D)), Lit(ref _sh[204], _ln[204], (GetC(REST_9, "hap", ref _ic1375[282]) is var _t1383 && Truthy(_t1383) ? _t1383 : ((V)(0D))), (GetC(REST_9, "smile", ref _ic1375[283]) is var _t1384 && Truthy(_t1384) ? _t1384 : ((V)(0D)))), ((V)("io")));
st_1374 = InvokeC(t_1370, "out", ref _mc1380[283], Lit(ref _sh[207], _ln[207], ((V)("idle")), ((V)(200D))));
SetC(st_1374, "hop", hop_1373, ref _ic1375[284]);
return st_1374;
return default;
}, 3, "playOut", false);
cookProp_89 = Fn((V _self1385, int _argc1386, V bt_1392, V rec_1393, V loop_1394, V _a1391, V[] _rest1387) => {
if (_self1385.IsNullish) _self1385 = GlobalV;
return Fn((V _arrowThis1403, int _argc1395, V I_1401, V tt_1402, V _a1399, V _a1400, V[] _rest1396) => {
MC[] _mc1436 = _mc;
IC[] _ic1409 = _ic;
V W_1404 = default;
double tl_1405 = 0;
V f_1406 = default;
V x_1407 = default;
V y_1408 = default;
W_1404 = GetC(I_1401, "W", ref _ic1409[285]);
if (((!(Truthy(W_1404)) || !(Truthy(GetC(W_1404, "pawR", ref _ic1409[286])))) || !(IsFiniteV(GetI(GetC(W_1404, "pawR", ref _ic1409[287]), 0))))) {
return ((V)(""));
}
tl_1405 = (ToNum(tt_1402) % ToNum(loop_1394));
f_1406 = Call(facing_87, V.Undef, I_1401);
if (LtN(f_1406, 0.02)) {
return ((V)(""));
}
x_1407 = GetI(GetC(W_1404, "pawR", ref _ic1409[288]), 0);
y_1408 = GetI(GetC(W_1404, "pawR", ref _ic1409[289]), 1);
{
foreach (V _k1410 in new JsIter(bt_1392)) {
V n_1411 = default;
V a_1412 = default;
V b_1413 = default;
{ V _t1414 = ListOf(_k1410);
{ V _t1415 = GetIdx(_t1414, 0D);
n_1411 = _t1415; }
{ V _t1416 = GetIdx(_t1414, 1D);
a_1412 = _t1416; }
{ V _t1417 = GetIdx(_t1414, 2D);
b_1413 = _t1417; }
}
double k_1418 = 0;
if ((Lt(((V)(tl_1405)), a_1412) || Gt(((V)(tl_1405)), b_1413))) {
continue;
}
k_1418 = (H1419(tl_1405, ToNum(a_1412), ToNum(b_1413), 220D) * ToNum(f_1406));
if ((k_1418 < 0.02)) {
return ((V)(""));
}
if ((SEqS(n_1411, "stir") || SEqS(n_1411, "taste"))) {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").N(H732(ToNum(x_1407))).S(" ").N(H732(ToNum(y_1408))).S(") rotate(").N(H732((SEqS(n_1411, "stir") ? (18D + (FdLibm.Sin((tl_1405 / 110D)) * 8D)) : 150D))).S(") scale(").N(H732((k_1418 * 1.5))).S(")\">").V(SPOON_85).S("</g>").End()));
}
if ((SEqS(n_1411, "shake") || SEqS(n_1411, "flip"))) {
JsStrBuf cake_1426 = null;
V r0_1427 = default;
cake_1426 = JsStrBuf.Local("<ellipse cx=\"13\" cy=\"0.9\" rx=\"4.3\" ry=\"2\" fill=\"#f2c26a\" stroke=\"#c98a3a\" stroke-width=\"0.35\"/><ellipse cx=\"11.8\" cy=\"0.4\" rx=\"1.6\" ry=\"0.6\" fill=\"#fff0c0\" opacity=\"0.7\"/>");
r0_1427 = InvokeC(rec_1393, "find", ref _mc1436[284], Fn((V _arrowThis1435, int _argc1428, V q_1434, V _a1431, V _a1432, V _a1433, V[] _rest1429) => {
return ((Ge(q_1434, a_1412) && Le(q_1434, b_1413)) ? V.True : V.False);
}, 1, "", true));
if ((SEqS(n_1411, "flip") && !r0_1427.IsNullish)) {
double u_1437 = 0;
u_1437 = ((tl_1405 - ToNum(r0_1427)) / 980D);
if (((u_1437 > 0D) && (u_1437 < 1D))) {
double th_1438 = 0;
double ry_1439 = 0;
th_1438 = (System.Math.PI * u_1437);
ry_1439 = Max(0.35, System.Math.Abs(((1.5 * FdLibm.Cos(th_1438)) + (4.3 * FdLibm.Sin(th_1438)))));
cake_1426.Set(JsStrBuf.Begin().S("<ellipse cx=\"13\" cy=\"").N(H732((0.4 - (22D * FdLibm.Sin((System.Math.PI * u_1437)))))).S("\" rx=\"4.3\" ry=\"").N(H732(ry_1439)).S("\" fill=\"").S(((u_1437 > 0.5) ? "#e0a24a" : "#f2c26a")).S("\" stroke=\"#c98a3a\" stroke-width=\"0.35\"/>").End());
}
}
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").N(H732(ToNum(x_1407))).S(" ").N(H732(ToNum(y_1408))).S(") scale(").N(H732((k_1418 * 1.45))).S(")\">").V(PAN_86).S(cake_1426.Str).S("</g>").End()));
}
return ((V)(""));
}
}
return ((V)(""));
return default;
}, 2, "", true);
return default;
}, 3, "cookProp", false);
cookIn_90 = Fn((V _self1440, int _argc1441, V B_1447, V _a1444, V _a1445, V _a1446, V[] _rest1442) => {
MC[] _mc1450 = _mc;
V t_1448 = default;
V v_1449 = default;
if (_self1440.IsNullish) _self1440 = GlobalV;
t_1448 = Call(TL_11, V.Undef, REST_9);
InvokeC(InvokeC(InvokeC(t_1448, "to", ref _mc1450[285], ((V)(220D)), Lit(ref _sh[210], _ln[210], ((V)(2D)), ((V)(1D))), ((V)("io"))), "to", ref _mc1450[286], ((V)(220D)), Lit(ref _sh[209], _ln[209], ((V)(0D)), ((V)(2D))), ((V)("io"))), "to", ref _mc1450[287], ((V)(180D)), Lit(ref _sh[208], _ln[208], ((V)(0D)), ((V)(0D))), ((V)("io")));
Invoke(InvokeC(t_1448, "to", ref _mc1450[288], ((V)(260D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(11D)), ((V)((-2D)))), Lit(ref _sh[213], _ln[213], ((V)(24D)), ((V)(24D)), ((V)(0.8)), ((V)(1D)), ((V)(0.5)))), ((V)("io"))), "osc", ((V)(800D)), ((V)(4D)), Lit(ref _sh[211], _ln[211], ((V)(13D)), ((V)((-13D)))), Lit(ref _sh[212], _ln[212], ((V)(9D)), ((V)((-9D)))), ((V)("l")));
v_1449 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1447), "forEach", ref _mc1450[289], Fn((V _arrowThis1458, int _argc1451, V p_1457, V _a1454, V _a1455, V _a1456, V[] _rest1452) => {
return SetK(v_1449, p_1457, GetK(B_1447, p_1457));
}, 1, "", true));
InvokeC(t_1448, "to", ref _mc1450[290], ((V)(420D)), Call(o_10, V.Undef, v_1449, Lit(ref _sh[214], _ln[214], ((V)(0D)))), ((V)("io")));
return InvokeC(t_1448, "out", ref _mc1450[291], Lit(ref _sh[215], _ln[215], ((V)("cook")), ((V)(200D))));
return default;
}, 1, "cookIn", false);
cookHold_91 = Fn((V _self1459, int _argc1460, V B_1466, V X_1467, V sig_1468, V _a1465, V[] _rest1461) => {
MC[] _mc1483 = _mc;
IC[] _ic1484 = _ic;
V t_1469 = default;
V v_1470 = default;
V bt_1471 = default;
V rec_1472 = default;
V g_1473 = default;
V st_1474 = default;
if (_self1459.IsNullish) _self1459 = GlobalV;
t_1469 = Call(TL_11, V.Undef, B_1466);
v_1470 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1466), "forEach", ref _mc1483[292], Fn((V _arrowThis1482, int _argc1475, V p_1481, V _a1478, V _a1479, V _a1480, V[] _rest1476) => {
return SetK(v_1470, p_1481, GetK(B_1466, p_1481));
}, 1, "", true));
InvokeC(t_1469, "to", ref _mc1483[293], ((V)(10D)), v_1470);
bt_1471 = Arr();
rec_1472 = Arr();
g_1473 = (GetC(X_1467, "cgap", ref _ic1484[290]) is var _t1485 && Truthy(_t1485) ? _t1485 : Arr(((V)(500D)), ((V)(700D)), ((V)(600D)), ((V)(800D))));
InvokeC((GetC(X_1467, "cOrd", ref _ic1484[293]) is var _t1498 && Truthy(_t1498) ? _t1498 : Arr(((V)("stir")), ((V)("season")), ((V)("shake")), ((V)("flip")), ((V)("sig")), ((V)("stir")), ((V)("taste")), ((V)("kiss")))), "forEach", ref _mc1483[296], Fn((V _arrowThis1494, int _argc1486, V n_1492, V i_1493, V _a1490, V _a1491, V[] _rest1487) => {
MC[] _mc1496 = _mc;
IC[] _ic1497 = _ic;
V a_1495 = default;
InvokeC(t_1469, "wait", ref _mc1496[294], GetIdx(g_1473, (ToNum(i_1493) % ToNum(GetLen(g_1473)))));
a_1495 = GetC(t_1469, "t", ref _ic1497[291]);
if (SEqS(n_1492, "sig")) {
if (!(Truthy(sig_1468))) {
return default;
}
Call(sig_1468, V.Undef, t_1469);
} else {
InvokeK(CB_84, n_1492, t_1469, X_1467, rec_1472);
}
PushC(bt_1471, ref _mc1496[295], Arr(n_1492, a_1495, GetC(t_1469, "t", ref _ic1497[292])));
return default;
}, 2, "", true));
InvokeC(t_1469, "wait", ref _mc1483[297], ((V)(900D)));
st_1474 = InvokeC(t_1469, "out", ref _mc1483[298], Lit(ref _sh[216], _ln[216], ((V)(0.6)), (false ? V.True : V.False), ((V)(420D))), (true ? V.True : V.False));
SetC(st_1474, "beats", bt_1471, ref _ic1484[294]);
SetC(st_1474, "prop", Call(cookProp_89, V.Undef, bt_1471, rec_1472, GetC(st_1474, "loop", ref _ic1484[295])), ref _ic1484[296]);
return st_1474;
return default;
}, 3, "cookHold", false);
fridgeMove_92 = Fn((V _self1499, int _argc1500, V X_1506, V icon_1507, V _a1504, V _a1505, V[] _rest1501) => {
MC[] _mc1517 = _mc;
IC[] _ic1515 = _ic;
V t_1508 = default;
V IC_1509 = default;
V found_1510 = default;
V turn_1511 = default;
V a_1512 = default;
V b_1513 = default;
V st_1514 = default;
if (_self1499.IsNullish) _self1499 = GlobalV;
t_1508 = Call(TL_11, V.Undef, REST_9);
IC_1509 = (GetK(ICON_45, icon_1507) is var _t1516 && Truthy(_t1516) ? _t1516 : GetC(ICON_45, "cookie", ref _ic1515[297]));
InvokeC(InvokeC(InvokeC(t_1508, "to", ref _mc1517[299], ((V)(320D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)((-6D)))), Lit(ref _sh[219], _ln[219], ((V)(62D)), ((V)(0.3)), ((V)((-0.2))))), ((V)("io"))), "to", ref _mc1517[300], ((V)(260D)), Lit(ref _sh[218], _ln[218], ((V)((-1D))), ((V)((-3D))), ((V)(0.04)), ((V)(46D)), ((V)(0.06))), ((V)("o"))), "to", ref _mc1517[301], ((V)(240D)), Lit(ref _sh[217], _ln[217], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(30D))), ((V)("io")));
InvokeC(Invoke(InvokeC(InvokeC(t_1508, "to", ref _mc1517[302], ((V)(110D)), Lit(ref _sh[223], _ln[223], ((V)(1D)), ((V)((-0.05))), ((V)(0.4)), ((V)(0.5)), ((V)(20D))), ((V)("o"))), "fx", ref _mc1517[303], ((V)("gust")), ((V)("head"))), "osc", ((V)(520D)), ((V)(6D)), Lit(ref _sh[221], _ln[221], ((V)(0.6))), Lit(ref _sh[222], _ln[222], ((V)((-0.6)))), ((V)("l"))), "to", ref _mc1517[304], ((V)(200D)), Lit(ref _sh[220], _ln[220], ((V)(0D)), ((V)(0.5)), ((V)(0D)), ((V)(0D))));
InvokeC(t_1508, "to", ref _mc1517[305], ((V)(360D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(6D)), ((V)((-6D)))), Lit(ref _sh[224], _ln[224], ((V)((-0.22))), ((V)(0.5)), ((V)(0.05)), ((V)(58D)), ((V)(58D)), ((V)(0D)), ((V)(1D)))), ((V)("io")));
{
double i_1518 = 0;
i_1518 = 0D;
while (true) {
if (!((i_1518 < 4D))) break;
InvokeC(InvokeC(t_1508, "to", ref _mc1517[306], ((V)(170D)), Lit(ref _sh[226], _ln[226], ((V)(74D)), ((V)(44D)), ((V)(5D)), ((V)(0.6))), ((V)("io"))), "to", ref _mc1517[307], ((V)(170D)), Lit(ref _sh[225], _ln[225], ((V)(44D)), ((V)(74D)), ((V)((-5D))), ((V)((-0.6)))), ((V)("io")));
if ((i_1518 == 1D)) {
InvokeC(t_1508, "fx", ref _mc1517[308], ((V)("crumb")), ((V)("head")), ((V)(3D)));
}
i_1518++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(t_1508, "to", ref _mc1517[309], ((V)(220D)), Lit(ref _sh[228], _ln[228], ((V)(58D)), ((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)((-0.6))), ((V)(0.3))), ((V)("io"))), "wait", ref _mc1517[310], ((V)(260D))), "to", ref _mc1517[311], ((V)(220D)), Lit(ref _sh[227], _ln[227], ((V)(0.6))), ((V)("io"))), "wait", ref _mc1517[312], ((V)(240D)));
found_1510 = GetC(t_1508, "t", ref _ic1515[298]);
InvokeC(InvokeC(t_1508, "to", ref _mc1517[313], ((V)(200D)), Lit(ref _sh[229], _ln[229], ((V)(0.9)), ((V)(0.35)), ((V)(0.6)), ((V)(22D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "wait", ref _mc1517[314], ((V)(320D)));
turn_1511 = GetC(t_1508, "t", ref _ic1515[299]);
InvokeC(t_1508, "to", ref _mc1517[315], ((V)(380D)), Call(o_10, V.Undef, Lit(ref _sh[230], _ln[230], ((V)(150D)), ((V)(1D)), ((V)((-4D))), ((V)(20D)), ((V)(0D)), ((V)(0D)), ((V)(2.4)), ((V)((-0.06))), ((V)(1D)), ((V)(1D)), ((V)(0.5)), ((V)(0.5))), GetC(X_1506, "cheer", ref _ic1515[300])), ((V)("o")));
if (Truthy(GetC(X_1506, "cheerFx", ref _ic1515[301]))) {
InvokeSpread(t_1508, "fx", new ArrBuilder().Spread(GetC(X_1506, "cheerFx", ref _ic1515[302])).V);
} else {
InvokeC(t_1508, "fx", ref _mc1517[316], ((V)("spark")), ((V)("pawR")), ((V)(4D)));
}
InvokeC(InvokeC(InvokeC(t_1508, "to", ref _mc1517[317], ((V)(200D)), Lit(ref _sh[232], _ln[232], ((V)(0D)), ((V)(0.04))), ((V)("i"))), "to", ref _mc1517[318], ((V)(200D)), Lit(ref _sh[231], _ln[231], ((V)(0D)))), "wait", ref _mc1517[319], ((V)(500D)));
InvokeC(InvokeC(InvokeC(t_1508, "to", ref _mc1517[320], ((V)(220D)), Lit(ref _sh[234], _ln[234], ((V)((-1.4))), ((V)((-6D))), ((V)(110D)), ((V)(0.3))), ((V)("o"))), "to", ref _mc1517[321], ((V)(260D)), Lit(ref _sh[233], _ln[233], ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc1517[322], ((V)(200D)));
a_1512 = Add(found_1510, ((V)(150D)));
b_1513 = Add(GetC(t_1508, "t", ref _ic1515[303]), ((V)(200D)));
InvokeC(t_1508, "back", ref _mc1517[323], ((V)(320D)));
st_1514 = InvokeC(t_1508, "out", ref _mc1517[324], Lit(ref _sh[235], _ln[235], ((V)("idle")), ((V)(180D))));
SetC(st_1514, "turn", turn_1511, ref _ic1515[304]);
SetC(st_1514, "prop", Fn((V _arrowThis1528, int _argc1520, V I_1526, V tt_1527, V _a1524, V _a1525, V[] _rest1521) => {
IC[] _ic1531 = _ic;
V W_1529 = default;
double k_1530 = 0;
W_1529 = GetC(I_1526, "W", ref _ic1531[305]);
if (((!(Truthy(W_1529)) || !(Truthy(GetC(W_1529, "pawR", ref _ic1531[306])))) || !(IsFiniteV(GetI(GetC(W_1529, "pawR", ref _ic1531[307]), 0))))) {
return ((V)(""));
}
k_1530 = (H1419(ToNum(tt_1527), ToNum(a_1512), ToNum(b_1513), 200D) * ToNum(Call(facing_87, V.Undef, I_1526)));
if ((k_1530 < 0.02)) {
return ((V)(""));
}
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").N(H732(ToNum(GetI(GetC(W_1529, "pawR", ref _ic1531[308]), 0)))).S(" ").N(H732((ToNum(GetI(GetC(W_1529, "pawR", ref _ic1531[309]), 1)) - 3D))).S(") scale(").N(H732((k_1530 * 3.2))).S(")\">").V(IC_1509).S("</g>").End()));
return default;
}, 2, "", true), ref _ic1515[310]);
return st_1514;
return default;
}, 2, "fridgeMove", false);
playBuild_94 = Fn((V _self1532, int _argc1533, V key_1539, V X_1540, V _a1537, V _a1538, V[] _rest1534) => {
MC[] _mc1572 = _mc;
IC[] _ic1561 = _ic;
V P_1541 = default;
V nm_1542 = default;
V S_1543 = default;
V SB_1544 = default;
V sig_1545 = default;
V ksig_1546 = default;
V SW_1547 = default;
V RD_1548 = default;
V CK_1549 = default;
if (_self1532.IsNullish) _self1532 = GlobalV;
X_1540 = Call(o_10, V.Undef, (GetK(WX_29, key_1539) is var _t1550 && Truthy(_t1550) ? _t1550 : NewObj(0).V), (X_1540 is var _t1551 && Truthy(_t1551) ? _t1551 : NewObj(0).V));
P_1541 = (GetK(PROF_35, key_1539) is var _t1552 && Truthy(_t1552) ? _t1552 : NewObj(0).V);
nm_1542 = Fn((V _arrowThis1560, int _argc1553, V n_1559, V _a1556, V _a1557, V _a1558, V[] _rest1554) => {
return (Truthy(key_1539) ? ((V)(JsStrBuf.Begin().V(n_1559).S("@").V(key_1539).End())) : n_1559);
}, 1, "", true);
S_1543 = NewObj(0).V;
SB_1544 = Call(o_10, V.Undef, SIT0_17, (GetC(P_1541, "pose", ref _ic1561[311]) is var _t1562 && Truthy(_t1562) ? _t1562 : NewObj(0).V));
sig_1545 = (GetC(X_1540, "p", ref _ic1561[312]) is var _t1573 && Truthy(_t1573) ? _t1573 : InvokeC((GetC(P_1541, "f", ref _ic1561[313]) is var _t1571 && Truthy(_t1571) ? _t1571 : Arr()), "find", ref _mc1572[325], Fn((V _arrowThis1570, int _argc1563, V f_1569, V _a1566, V _a1567, V _a1568, V[] _rest1564) => {
return (string.Equals(Typeof(f_1569), "function") ? V.True : V.False);
}, 1, "", true)));
ksig_1546 = (GetC(X_1540, "k", ref _ic1561[314]) is var _t1574 && Truthy(_t1574) ? _t1574 : sig_1545);
SW_1547 = Call(o_10, V.Undef, SB_1544, SWG0_75, (GetC(X_1540, "sp", ref _ic1561[315]) is var _t1575 && Truthy(_t1575) ? _t1575 : NewObj(0).V));
RD_1548 = Call(o_10, V.Undef, SB_1544, RID0_76, (GetC(X_1540, "rp", ref _ic1561[316]) is var _t1576 && Truthy(_t1576) ? _t1576 : NewObj(0).V));
CK_1549 = Call(o_10, V.Undef, CK0_77, (GetC(X_1540, "cp", ref _ic1561[317]) is var _t1577 && Truthy(_t1577) ? _t1577 : NewObj(0).V));
InvokeC(Arr(Arr(((V)("swing")), SW_1547), Arr(((V)("ride")), RD_1548)), "forEach", ref _mc1572[326], Fn((V _arrowThis1589, int _argc1578, V _a1580, V _a1581, V _a1582, V _a1583, V[] _rest1579) => {
V k_1586 = default;
V B_1588 = default;
{ V _t1584 = ListOf(_a1580);
{ V _t1585 = GetIdx(_t1584, 0D);
k_1586 = _t1585; }
{ V _t1587 = GetIdx(_t1584, 1D);
B_1588 = _t1587; }
}
SetK(S_1543, Call(nm_1542, V.Undef, ((V)(JsStrBuf.Begin().V(k_1586).S("in").End()))), Call(playIn_82, V.Undef, B_1588, P_1541, k_1586));
SetK(S_1543, Call(nm_1542, V.Undef, k_1586), Call(playHold_81, V.Undef, B_1588, X_1540, k_1586, sig_1545));
SetK(S_1543, Call(nm_1542, V.Undef, ((V)(JsStrBuf.Begin().V(k_1586).S("out").End()))), Call(playOut_83, V.Undef, B_1588, P_1541, k_1586));
return default;
}, 1, "", true));
SetK(S_1543, Call(nm_1542, V.Undef, ((V)("cookin"))), Call(cookIn_90, V.Undef, CK_1549));
SetK(S_1543, Call(nm_1542, V.Undef, ((V)("cook"))), Call(cookHold_91, V.Undef, CK_1549, X_1540, ksig_1546));
SetK(S_1543, Call(nm_1542, V.Undef, ((V)("fridge"))), Call(fridgeMove_92, V.Undef, X_1540, (GetC(X_1540, "sn", ref _ic1561[318]) is var _t1590 && Truthy(_t1590) ? _t1590 : ((V)("cookie")))));
InvokeC(R_8, "add", ref _mc1572[327], S_1543);
SetC(R_8, "HS", Object_assign((GetC(R_8, "HS", ref _ic1561[319]) is var _t1591 && Truthy(_t1591) ? _t1591 : NewObj(0).V), S_1543), ref _ic1561[320]);
if (Truthy(key_1539)) {
SetK(PLY_93, key_1539, X_1540);
}
return default;
}, 2, "playBuild", false);
bHold_101 = Fn((V _self1592, int _argc1593, V B_1599, V ord_1600, V BK_1601, V X_1602, V[] _rest1594) => {
MC[] _mc1619 = _mc;
IC[] _ic1633 = _ic;
V t_1606 = default;
V v_1607 = default;
V bt_1608 = default;
V rec_1609 = default;
V st_1610 = default;
V sig_1603 = default;
V gaps_1604 = default;
V ex_1605 = default;
if (_self1592.IsNullish) _self1592 = GlobalV;
sig_1603 = (_argc1593 > 4 ? _rest1594[0] : V.Undef);
gaps_1604 = (_argc1593 > 5 ? _rest1594[1] : V.Undef);
ex_1605 = (_argc1593 > 6 ? _rest1594[2] : V.Undef);
t_1606 = Call(TL_11, V.Undef, B_1599);
v_1607 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1599), "forEach", ref _mc1619[328], Fn((V _arrowThis1618, int _argc1611, V p_1617, V _a1614, V _a1615, V _a1616, V[] _rest1612) => {
return SetK(v_1607, p_1617, GetK(B_1599, p_1617));
}, 1, "", true));
InvokeC(t_1606, "to", ref _mc1619[329], ((V)(10D)), v_1607);
bt_1608 = Arr();
rec_1609 = NewObj(0).V;
InvokeC(ord_1600, "forEach", ref _mc1619[332], Fn((V _arrowThis1628, int _argc1620, V n_1626, V i_1627, V _a1624, V _a1625, V[] _rest1621) => {
MC[] _mc1630 = _mc;
IC[] _ic1631 = _ic;
V a_1629 = default;
InvokeC(t_1606, "wait", ref _mc1630[330], GetIdx(gaps_1604, (ToNum(i_1627) % ToNum(GetLen(gaps_1604)))));
a_1629 = GetC(t_1606, "t", ref _ic1631[321]);
if (SEqS(n_1626, "sig")) {
if (!(Truthy(sig_1603))) {
return default;
}
Call(sig_1603, V.Undef, t_1606);
} else {
if (Truthy(GetK(BK_1601, n_1626))) {
InvokeK(BK_1601, n_1626, t_1606, X_1602, rec_1609);
} else {
InvokeK(BEAT_16, n_1626, t_1606);
}
}
PushC(bt_1608, ref _mc1630[331], Arr(n_1626, a_1629, GetC(t_1606, "t", ref _ic1631[322])));
return default;
}, 2, "", true));
InvokeC(t_1606, "wait", ref _mc1619[333], ((V)(900D)));
st_1610 = InvokeC(t_1606, "out", ref _mc1619[334], Call(o_10, V.Undef, Lit(ref _sh[236], _ln[236], ((V)(0.6)), (false ? V.True : V.False), ((V)(460D))), (ex_1605 is var _t1632 && Truthy(_t1632) ? _t1632 : NewObj(0).V)), (true ? V.True : V.False));
SetC(st_1610, "beats", bt_1608, ref _ic1633[323]);
SetC(st_1610, "rec", rec_1609, ref _ic1633[324]);
return st_1610;
return default;
}, 7, "bHold", false);
brushProp_106 = Fn((V _self1634, int _argc1635, V st_1641, V col_1642, V _a1639, V _a1640, V[] _rest1636) => {
V BRU_1643 = default;
if (_self1634.IsNullish) _self1634 = GlobalV;
BRU_1643 = Fn((V _arrowThis1651, int _argc1644, V L_1650, V _a1647, V _a1648, V _a1649, V[] _rest1645) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-3\" y=\"-1.2\" width=\"").N(H732(ToNum(Add(L_1650, ((V)(3D)))))).S("\" height=\"2.4\" rx=\"1.2\" fill=\"").V(col_1642).S("\" stroke=\"").V(Call(shade_42, V.Undef, col_1642, ((V)(0.7)))).S("\" stroke-width=\"0.45\"/><path d=\"M-1.6-0.5H").N(H732((ToNum(L_1650) - 6D))).S("\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.45\" stroke-linecap=\"round\"/><rect x=\"").N(H732((ToNum(L_1650) - 4.6))).S("\" y=\"-4.4\" width=\"4.6\" height=\"3.4\" rx=\"0.8\" fill=\"#ffffff\" stroke=\"#b9c6d6\" stroke-width=\"0.45\"/><path d=\"M").N(H732((ToNum(L_1650) - 3.6))).S(" -4.2V-1.4M").N(H732((ToNum(L_1650) - 2.3))).S(" -4.2V-1.4M").N(H732((ToNum(L_1650) - 1D))).S(" -4.2V-1.4\" stroke=\"#d6e2ee\" stroke-width=\"0.4\"/>").End()));
}, 1, "", true);
return Fn((V _arrowThis1660, int _argc1652, V I_1658, V tt_1659, V _a1656, V _a1657, V[] _rest1653) => {
MC[] _mc1699 = _mc;
IC[] _ic1671 = _ic;
V W_1661 = default;
V f0_1662 = default;
double tl_1663 = 0;
V p_1664 = default;
Tup M_1665 = default;
double fm_1666 = 0;
double dx_1667 = 0;
double dy_1668 = 0;
V d_1669 = default;
V h_1670 = default;
W_1661 = GetC(I_1658, "W", ref _ic1671[325]);
if ((!(Truthy(W_1661)) || !(Truthy(Call(okp_95, V.Undef, GetC(W_1661, "pawR", ref _ic1671[326])))))) {
return ((V)(""));
}
f0_1662 = Call(facing_87, V.Undef, I_1658);
if (LtN(f0_1662, 0.02)) {
return ((V)(""));
}
tl_1663 = (ToNum(tt_1659) % ToNum(GetC(st_1641, "loop", ref _ic1671[327])));
p_1664 = GetC(W_1661, "pawR", ref _ic1671[328]);
M_1665 = (Truthy(Call(okp_95, V.Undef, GetC(W_1661, "mouth", ref _ic1671[329]))) ? Tup.Of(GetC(W_1661, "mouth", ref _ic1671[330])) : new Tup(((V)((ToNum(GetI(p_1664, 0)) - 8D))), GetI(p_1664, 1)));
fm_1666 = 0D;
{
foreach (V _k1672 in new JsIter(GetC(st_1641, "beats", ref _ic1671[331]))) {
V n_1673 = default;
V a_1674 = default;
V b_1675 = default;
{ V _t1676 = ListOf(_k1672);
{ V _t1677 = GetIdx(_t1676, 0D);
n_1673 = _t1677; }
{ V _t1678 = GetIdx(_t1676, 1D);
a_1674 = _t1678; }
{ V _t1679 = GetIdx(_t1676, 2D);
b_1675 = _t1679; }
}
double u_1680 = 0;
if (Lt(((V)(tl_1663)), a_1674)) {
break;
}
u_1680 = Min(1D, ((Min(tl_1663, ToNum(b_1675)) - ToNum(a_1674)) / 900D));
if ((SEqS(n_1673, "brush") || SEqS(n_1673, "side"))) {
fm_1666 = Max(fm_1666, u_1680);
} else {
if (SEqS(n_1673, "spit")) {
fm_1666 = (fm_1666 * (1D - H1423((((tl_1663 - ToNum(a_1674)) - 300D) / 180D))));
}
}
}
}
dx_1667 = (ToNum(M_1665.Get(0)) - ToNum(GetI(p_1664, 0)));
dy_1668 = (ToNum(M_1665.Get(1)) - ToNum(GetI(p_1664, 1)));
d_1669 = (((V)(Hypot(dx_1667, dy_1668))) is var _t1681 && Truthy(_t1681) ? _t1681 : ((V)(1D)));
h_1670 = Call(G_100, V.Undef, GetI(p_1664, 0), GetI(p_1664, 1), ((V)(((FdLibm.Atan2(dy_1668, dx_1667) * 180D) / System.Math.PI))), ((V)(1D)), Call(BRU_1643, V.Undef, Call(cl_39, V.Undef, Add(d_1669, ((V)(2D))), ((V)(9D)), ((V)(17D)))), f0_1662);
if ((fm_1666 > 0.03)) {
JsStrBuf fo_1682 = null;
fo_1682 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.6))), Arr(((V)((-1.8))), ((V)(0.7)), ((V)(1.2))), Arr(((V)(1.9)), ((V)(0.5)), ((V)(1.3))), Arr(((V)((-0.6))), ((V)(1.6)), ((V)(1D))), Arr(((V)(0.9)), ((V)((-0.9))), ((V)(0.9)))), "forEach", ref _mc1699[335], Fn((V _arrowThis1697, int _argc1683, V _a1685, V i_1689, V _a1687, V _a1688, V[] _rest1684) => {
double rr_1698 = 0;
V x_1692 = default;
V y_1694 = default;
V r_1696 = default;
{ V _t1690 = ListOf(_a1685);
{ V _t1691 = GetIdx(_t1690, 0D);
x_1692 = _t1691; }
{ V _t1693 = GetIdx(_t1690, 1D);
y_1694 = _t1693; }
{ V _t1695 = GetIdx(_t1690, 2D);
r_1696 = _t1695; }
}
rr_1698 = (((1.8 * ToNum(r_1696)) * fm_1666) * (0.9 + (0.12 * FdLibm.Sin(((ToNum(tt_1659) / 90D) + (ToNum(i_1689) * 2D))))));
if ((rr_1698 > 0.2)) {
fo_1682.V(Call(ci_43, V.Undef, ((V)(H732(ToNum(Add(M_1665.Get(0), ((V)(((1.8 * ToNum(x_1692)) * (0.6 + (fm_1666 * 0.5)))))))))), ((V)(H732(ToNum(Add(Add(M_1665.Get(1), ((V)(1.4))), ((V)((1.6 * ToNum(y_1694))))))))), ((V)(H732(rr_1698))), ((V)("#ffffff")), ((V)("#cfe6f6"))));
}
return default;
}, 2, "", true));
h_1670 = ((V)(JsStrBuf.Begin().V(h_1670).S("<g opacity=\"").N(H732((0.95 * ToNum(f0_1662)))).S("\">").S(fo_1682.Str).S("</g>").End()));
}
return h_1670;
return default;
}, 2, "", true);
return default;
}, 2, "brushProp", false);
dineProp_108 = Fn((V _self1700, int _argc1701, V st_1707, V icon_1708, V md_1709, V _a1706, V[] _rest1702) => {
IC[] _ic1711 = _ic;
V IC_1710 = default;
if (_self1700.IsNullish) _self1700 = GlobalV;
IC_1710 = (GetK(ICON_45, icon_1708) is var _t1712 && Truthy(_t1712) ? _t1712 : GetC(ICON_45, "cookie", ref _ic1711[332]));
return Fn((V _arrowThis1721, int _argc1713, V I_1719, V tt_1720, V _a1717, V _a1718, V[] _rest1714) => {
MC[] _mc1742 = _mc;
IC[] _ic1730 = _ic;
V W_1722 = default;
V f0_1723 = default;
double tl_1724 = 0;
double k_1725 = 0;
V x_1726 = default;
V y_1727 = default;
V h_1728 = default;
V sb_1729 = default;
W_1722 = GetC(I_1719, "W", ref _ic1730[333]);
if (((!(Truthy(W_1722)) || !(Truthy(Call(okp_95, V.Undef, GetC(W_1722, "pawR", ref _ic1730[334]))))) || !(Truthy(Call(okp_95, V.Undef, GetC(W_1722, "pawL", ref _ic1730[335])))))) {
return ((V)(""));
}
f0_1723 = Call(facing_87, V.Undef, I_1719);
if (LtN(f0_1723, 0.02)) {
return ((V)(""));
}
tl_1724 = (ToNum(tt_1720) % ToNum(GetC(st_1707, "loop", ref _ic1730[336])));
k_1725 = Max(0.35, (1D - (ToNum(Call(cnt_98, V.Undef, GetC(GetC(st_1707, "rec", ref _ic1730[337]), "bite", ref _ic1730[338]), ((V)(0D)), ((V)(tl_1724)))) * 0.2)));
x_1726 = V.Undef;
y_1727 = V.Undef;
if (SEqS(md_1709, "lap")) {
V B_1731 = default;
B_1731 = (Truthy(Call(okp_95, V.Undef, GetC(W_1722, "belly", ref _ic1730[341]))) ? GetC(W_1722, "belly", ref _ic1730[339]) : (GetC(W_1722, "body", ref _ic1730[340]) is var _t1732 && Truthy(_t1732) ? _t1732 : Arr(((V)(50D)), ((V)(80D)))));
x_1726 = GetI(B_1731, 0);
y_1727 = Add(GetI(B_1731, 1), ((V)(3D)));
} else {
if (Truthy(((SEqS(md_1709, "two") ? V.True : V.False) is var _t1733 && Truthy(_t1733) ? _t1733 : GetC(I_1719, "foodMid", ref _ic1730[342])))) {
x_1726 = ((V)((ToNum(Add(GetI(GetC(W_1722, "pawL", ref _ic1730[343]), 0), GetI(GetC(W_1722, "pawR", ref _ic1730[344]), 0))) / 2D)));
y_1727 = ((V)(((ToNum(Add(GetI(GetC(W_1722, "pawL", ref _ic1730[345]), 1), GetI(GetC(W_1722, "pawR", ref _ic1730[346]), 1))) / 2D) - 2D)));
} else {
x_1726 = GetI(GetC(W_1722, "pawR", ref _ic1730[347]), 0);
y_1727 = ((V)((ToNum(GetI(GetC(W_1722, "pawR", ref _ic1730[348]), 1)) - 2.5)));
}
}
h_1728 = Call(G_100, V.Undef, x_1726, ((V)((ToNum(y_1727) - 2D))), ((V)(0D)), ((V)((4D * k_1725))), IC_1710, f0_1723);
sb_1729 = InvokeC(GetC(st_1707, "beats", ref _ic1730[349]), "find", ref _mc1742[336], Fn((V _arrowThis1741, int _argc1734, V b_1740, V _a1737, V _a1738, V _a1739, V[] _rest1735) => {
return (((SEqS(GetI(b_1740, 0), "sip") && Ge(((V)(tl_1724)), GetI(b_1740, 1))) && Le(((V)(tl_1724)), GetI(b_1740, 2))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(sb_1729)) {
double u_1743 = 0;
u_1743 = H1419(tl_1724, ToNum(GetI(sb_1729, 1)), ToNum(GetI(sb_1729, 2)), 220D);
if ((u_1743 > 0.02)) {
h_1728 = Add(h_1728, Call(G_100, V.Undef, GetI(GetC(W_1722, "pawL", ref _ic1730[350]), 0), ((V)((ToNum(GetI(GetC(W_1722, "pawL", ref _ic1730[351]), 1)) - 4D))), ((V)((-10D))), ((V)((3.8 * u_1743))), GetC(ICON_45, "cup", ref _ic1730[352]), f0_1723));
}
}
return h_1728;
return default;
}, 2, "", true);
return default;
}, 3, "dineProp", false);
fishProp_113 = Fn((V _self1744, int _argc1745, V st_1751, V icon_1752, V _a1749, V _a1750, V[] _rest1746) => {
IC[] _ic1755 = _ic;
V IC_1753 = default;
V R0_1754 = default;
if (_self1744.IsNullish) _self1744 = GlobalV;
IC_1753 = (GetK(ICON_45, icon_1752) is var _t1756 && Truthy(_t1756) ? _t1756 : GetC(ICON_45, "fish", ref _ic1755[353]));
R0_1754 = GetC(st_1751, "rec", ref _ic1755[354]);
return Fn((V _arrowThis1765, int _argc1757, V I_1763, V tt_1764, V _a1761, V _a1762, V[] _rest1758) => {
MC[] _mc1814 = _mc;
IC[] _ic1790 = _ic;
V W_1766 = default;
double tl_1767 = 0;
V p_1768 = default;
V gx_1769 = default;
V gy_1770 = default;
Tup Wp_1771 = default;
double ang_1772 = 0;
double bend_1773 = 0;
JsStrBuf mode_1774 = null;
V E_1775 = default;
double fly_1776 = 0;
double cat_1777 = 0;
V C_1778 = default;
V Rl_1779 = default;
V Ct_1780 = default;
double an_1781 = 0;
double Ln_1782 = 0;
Tup tip_1783 = default;
double nx_1784 = 0;
double ny_1785 = 0;
Tup cp_1786 = default;
V hang_1787 = default;
JsStrBuf h_1788 = null;
double sag_1789 = 0;
W_1766 = GetC(I_1763, "W", ref _ic1790[355]);
if ((!(Truthy(W_1766)) || !(Truthy(Call(okp_95, V.Undef, GetC(W_1766, "pawR", ref _ic1790[356])))))) {
return ((V)(""));
}
tl_1767 = (ToNum(tt_1764) % ToNum(GetC(st_1751, "loop", ref _ic1790[357])));
p_1768 = GetC(W_1766, "pawR", ref _ic1790[358]);
{ Tup _t1791 = CallT(gnd_96, V.Undef, I_1763).Listed();
gx_1769 = _t1791.Get(0);
gy_1770 = _t1791.Get(1);
}
Wp_1771 = new Tup(Add(Call(rside_97, V.Undef, I_1763, gx_1769), ((V)(22D))), ((V)(((ToNum(gy_1770) - 2D) + (FdLibm.Sin((ToNum(tt_1764) / 420D)) * 0.6)))));
ang_1772 = (-40D);
bend_1773 = 0D;
mode_1774 = JsStrBuf.Local("tip");
E_1775 = V.Null;
fly_1776 = 0D;
cat_1777 = 0D;
C_1778 = GetI((GetC(R0_1754, "cast", ref _ic1790[359]) is var _t1792 && Truthy(_t1792) ? _t1792 : Arr()), 0);
Rl_1779 = GetI((GetC(R0_1754, "reel", ref _ic1790[360]) is var _t1793 && Truthy(_t1793) ? _t1793 : Arr()), 0);
Ct_1780 = GetI((GetC(R0_1754, "catch", ref _ic1790[361]) is var _t1794 && Truthy(_t1794) ? _t1794 : Arr()), 0);
if (Truthy((C_1778 is var _t1795 && !Truthy(_t1795) ? _t1795 : (Ge(((V)(tl_1767)), GetI(C_1778, 0)) ? V.True : V.False)))) {
if (Lt(((V)(tl_1767)), GetI(C_1778, 1))) {
ang_1772 = H1796((-40D), (-122D), H1423(((tl_1767 - ToNum(GetI(C_1778, 0))) / (ToNum(GetI(C_1778, 1)) - ToNum(GetI(C_1778, 0))))));
} else {
ang_1772 = H1796((-122D), (-30D), H1423(((tl_1767 - ToNum(GetI(C_1778, 1))) / 180D)));
fly_1776 = H726(((tl_1767 - ToNum(GetI(C_1778, 1))) / 650D), 0D, 1D);
mode_1774.Set(((fly_1776 < 1D) ? "fly" : "water"));
}
}
if (Truthy((Rl_1779 is var _t1800 && !Truthy(_t1800) ? _t1800 : (Ge(((V)(tl_1767)), GetI(Rl_1779, 0)) ? V.True : V.False)))) {
double u_1801 = 0;
u_1801 = H726(((tl_1767 - ToNum(GetI(Rl_1779, 0))) / (ToNum(GetI(Rl_1779, 1)) - ToNum(GetI(Rl_1779, 0)))), 0D, 1D);
ang_1772 = ((-52D) + (FdLibm.Sin((tl_1767 / 90D)) * 3D));
bend_1773 = (4D + FdLibm.Sin((tl_1767 / 70D)));
mode_1774.Set("reel");
fly_1776 = u_1801;
}
if (Truthy((Rl_1779 is var _t1802 && !Truthy(_t1802) ? _t1802 : (Gt(((V)(tl_1767)), GetI(Rl_1779, 1)) ? V.True : V.False)))) {
ang_1772 = (-60D);
bend_1773 = 3D;
mode_1774.Set("tip");
}
if (Truthy((Ct_1780 is var _t1803 && !Truthy(_t1803) ? _t1803 : (Ge(((V)(tl_1767)), GetI(Ct_1780, 0)) ? V.True : V.False)))) {
ang_1772 = H1796((-60D), (-84D), H1423(((tl_1767 - ToNum(GetI(Ct_1780, 0))) / 300D)));
bend_1773 = 1.5;
mode_1774.Set((Lt(((V)(tl_1767)), GetI(Ct_1780, 1)) ? "catch" : "tip"));
cat_1777 = H1419(tl_1767, ToNum(Add(GetI(Ct_1780, 0), ((V)(120D)))), ToNum(GetI(Ct_1780, 1)), 260D);
if (Gt(((V)(tl_1767)), GetI(Ct_1780, 1))) {
ang_1772 = H1796((-84D), (-40D), H1423(((tl_1767 - ToNum(GetI(Ct_1780, 1))) / 400D)));
}
}
an_1781 = ((ang_1772 * System.Math.PI) / 180D);
Ln_1782 = 42D;
tip_1783 = new Tup(Add(GetI(p_1768, 0), ((V)((FdLibm.Cos(an_1781) * Ln_1782)))), Add(GetI(p_1768, 1), ((V)((FdLibm.Sin(an_1781) * Ln_1782)))));
nx_1784 = (-FdLibm.Sin(an_1781));
ny_1785 = FdLibm.Cos(an_1781);
cp_1786 = new Tup(((V)(((ToNum(Add(GetI(p_1768, 0), tip_1783.Get(0))) / 2D) + (nx_1784 * bend_1773)))), ((V)(((ToNum(Add(GetI(p_1768, 1), tip_1783.Get(1))) / 2D) + (ny_1785 * bend_1773)))));
hang_1787 = Arr(tip_1783.Get(0), Add(tip_1783.Get(1), ((V)(10D))));
if (string.Equals(mode_1774.Str, "fly")) {
E_1775 = Arr(Call(lerp_99, V.Undef, tip_1783.Get(0), Wp_1771.Get(0), ((V)(fly_1776))), ((V)((ToNum(Call(lerp_99, V.Undef, tip_1783.Get(1), Wp_1771.Get(1), ((V)(fly_1776)))) - (FdLibm.Sin((System.Math.PI * fly_1776)) * 22D)))));
} else {
if (string.Equals(mode_1774.Str, "water")) {
V nb_1804 = default;
E_1775 = Arr(Wp_1771.Get(0), Wp_1771.Get(1));
nb_1804 = InvokeC((GetC(R0_1754, "nib", ref _ic1790[362]) is var _t1813 && Truthy(_t1813) ? _t1813 : Arr()), "find", ref _mc1814[337], Fn((V _arrowThis1812, int _argc1805, V n_1811, V _a1808, V _a1809, V _a1810, V[] _rest1806) => {
return ((Ge(((V)(tl_1767)), n_1811) && Lt(((V)(tl_1767)), Add(n_1811, ((V)(700D))))) ? V.True : V.False);
}, 1, "", true));
if (!nb_1804.IsNullish) {
OpSetK(E_1775, ((V)(1D)), 0, ((V)((3D * System.Math.Abs(FdLibm.Sin(((tl_1767 - ToNum(nb_1804)) / 115D)))))));
}
} else {
if (string.Equals(mode_1774.Str, "reel")) {
E_1775 = Arr(Call(lerp_99, V.Undef, Wp_1771.Get(0), GetI(hang_1787, 0), ((V)(fly_1776))), Call(lerp_99, V.Undef, Wp_1771.Get(1), GetI(hang_1787, 1), ((V)(fly_1776))));
} else {
E_1775 = hang_1787;
}
}
}
h_1788 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"M").N(H732(ToNum(GetI(p_1768, 0)))).S(" ").N(H732(ToNum(GetI(p_1768, 1)))).S("Q").N(H732(ToNum(cp_1786.Get(0)))).S(" ").N(H732(ToNum(cp_1786.Get(1)))).S(" ").N(H732(ToNum(tip_1783.Get(0)))).S(" ").N(H732(ToNum(tip_1783.Get(1)))).S("\" stroke=\"#8a5a2c\" stroke-width=\"1.7\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M").N(H732(ToNum(Add(GetI(p_1768, 0), ((V)((FdLibm.Cos(an_1781) * 30D))))))).S(" ").N(H732(ToNum(Add(GetI(p_1768, 1), ((V)((FdLibm.Sin(an_1781) * 30D))))))).S("L").N(H732(ToNum(tip_1783.Get(0)))).S(" ").N(H732(ToNum(tip_1783.Get(1)))).S("\" stroke=\"#b07a42\" stroke-width=\"1\" fill=\"none\" stroke-linecap=\"round\"/>").End());
h_1788.V(Call(ci_43, V.Undef, ((V)(H732(ToNum(Add(Add(GetI(p_1768, 0), ((V)((FdLibm.Cos(an_1781) * 4D)))), ((V)((nx_1784 * 2.6)))))))), ((V)(H732(ToNum(Add(Add(GetI(p_1768, 1), ((V)((FdLibm.Sin(an_1781) * 4D)))), ((V)((ny_1785 * 2.6)))))))), ((V)(2.2)), ((V)("#c9c9d6")), ((V)("#6a6a80"))));
sag_1789 = (string.Equals(mode_1774.Str, "water") ? 8D : 2D);
h_1788.S("<path d=\"M").N(H732(ToNum(tip_1783.Get(0)))).S(" ").N(H732(ToNum(tip_1783.Get(1)))).S("Q").N(H732((ToNum(Add(tip_1783.Get(0), GetI(E_1775, 0))) / 2D))).S(" ").N(H732(((ToNum(Add(tip_1783.Get(1), GetI(E_1775, 1))) / 2D) + sag_1789))).S(" ").N(H732(ToNum(GetI(E_1775, 0)))).S(" ").N(H732(ToNum(GetI(E_1775, 1)))).S("\" stroke=\"#5a6a7a\" stroke-width=\"0.45\" fill=\"none\" opacity=\"0.85\"/>");
if (string.Equals(mode_1774.Str, "water")) {
h_1788.S("<ellipse cx=\"").N(H732(ToNum(GetI(E_1775, 0)))).S("\" cy=\"").N(H732(ToNum(Add(Wp_1771.Get(1), ((V)(2D)))))).S("\" rx=\"").N(H732((5D + (FdLibm.Sin((ToNum(tt_1764) / 300D)) * 1.5)))).S("\" ry=\"1.5\" fill=\"none\" stroke=\"#8fd3ff\" stroke-width=\"0.6\" opacity=\"0.9\"/>");
}
if ((cat_1777 > 0.02)) {
h_1788.V(Call(G_100, V.Undef, GetI(E_1775, 0), Add(GetI(E_1775, 1), ((V)(5D))), ((V)(((FdLibm.Sin((ToNum(tt_1764) / 110D)) * 18D) + 70D))), ((V)((4D * cat_1777))), IC_1753));
}
if ((!string.Equals(mode_1774.Str, "catch") || (cat_1777 < 0.5))) {
h_1788.S("<path d=\"M").N(H732((ToNum(GetI(E_1775, 0)) - 2.1))).S(" ").N(H732(ToNum(GetI(E_1775, 1)))).S("A2.1 2.1 0 0 1 ").N(H732(ToNum(Add(GetI(E_1775, 0), ((V)(2.1)))))).S(" ").N(H732(ToNum(GetI(E_1775, 1)))).S("Z\" fill=\"#e8483c\" stroke=\"#b8302a\" stroke-width=\"0.35\"/><path d=\"M").N(H732((ToNum(GetI(E_1775, 0)) - 2.1))).S(" ").N(H732(ToNum(GetI(E_1775, 1)))).S("A2.1 2.1 0 0 0 ").N(H732(ToNum(Add(GetI(E_1775, 0), ((V)(2.1)))))).S(" ").N(H732(ToNum(GetI(E_1775, 1)))).S("Z\" fill=\"#ffffff\" stroke=\"#c9c9d6\" stroke-width=\"0.35\"/>");
}
return ((V)(h_1788.Str));
return default;
}, 2, "", true);
return default;
}, 2, "fishProp", false);
sunProp_116 = Fn((V _self1815, int _argc1816, V st_1822, V _a1819, V _a1820, V _a1821, V[] _rest1817) => {
if (_self1815.IsNullish) _self1815 = GlobalV;
return Fn((V _arrowThis1831, int _argc1823, V I_1829, V tt_1830, V _a1827, V _a1828, V[] _rest1824) => {
MC[] _mc1863 = _mc;
IC[] _ic1837 = _ic;
V P_1832 = default;
V W_1833 = default;
V k_1834 = default;
JsStrBuf h_1835 = null;
V f0_1836 = default;
P_1832 = (GetC(I_1829, "lastP", ref _ic1837[363]) is var _t1838 && Truthy(_t1838) ? _t1838 : NewObj(0).V);
W_1833 = (GetC(I_1829, "W", ref _ic1837[364]) is var _t1839 && Truthy(_t1839) ? _t1839 : NewObj(0).V);
k_1834 = Call(cl_39, V.Undef, (GetC(P_1832, "shd", ref _ic1837[366]) is var _t1841 && Truthy(_t1841) ? _t1841 : ((V)(0D))), ((V)(0D)), ((V)(1D)));
h_1835 = JsStrBuf.Local("");
f0_1836 = Call(facing_87, V.Undef, I_1829);
if ((GtN(k_1834, 0.02) && GtN(f0_1836, 0.05))) {
V a_1842 = default;
V b_1843 = default;
a_1842 = GetC(W_1833, "eyeL", ref _ic1837[367]);
b_1843 = GetC(W_1833, "eyeR", ref _ic1837[368]);
if (Truthy((Call(okp_95, V.Undef, a_1842) is var _t1844 && Truthy(_t1844) ? _t1844 : Call(okp_95, V.Undef, b_1843)))) {
double mx_1845 = 0;
double my_1846 = 0;
double d_1847 = 0;
double s_1848 = 0;
double dn_1849 = 0;
if (!(Truthy(Call(okp_95, V.Undef, a_1842)))) {
a_1842 = b_1843;
}
if (!(Truthy(Call(okp_95, V.Undef, b_1843)))) {
b_1843 = a_1842;
}
mx_1845 = (ToNum(Add(GetI(a_1842, 0), GetI(b_1843, 0))) / 2D);
my_1846 = (ToNum(Add(GetI(a_1842, 1), GetI(b_1843, 1))) / 2D);
d_1847 = Max(Hypot((ToNum(GetI(b_1843, 0)) - ToNum(GetI(a_1842, 0))), (ToNum(GetI(b_1843, 1)) - ToNum(GetI(a_1842, 1)))), 5D);
s_1848 = (d_1847 / 10D);
dn_1849 = (ToNum(Call(cl_39, V.Undef, (GetC(P_1832, "shu", ref _ic1837[370]) is var _t1851 && Truthy(_t1851) ? _t1851 : ((V)(0D))), ((V)(0D)), ((V)(1D)))) * 2.8);
h_1835.V(Call(G_100, V.Undef, ((V)(mx_1845)), ((V)((my_1846 + (dn_1849 * s_1848)))), ((V)(((FdLibm.Atan2((ToNum(GetI(b_1843, 1)) - ToNum(GetI(a_1842, 1))), (ToNum(GetI(b_1843, 0)) - ToNum(GetI(a_1842, 0)))) * 180D) / System.Math.PI))), ((V)((s_1848 * (0.6 + (0.4 * ToNum(k_1834)))))), SHADES_115, ((V)((ToNum(k_1834) * Min(1D, (ToNum(f0_1836) * 1.3)))))));
}
}
if (Truthy((st_1822 is var _t1852 && !Truthy(_t1852) ? _t1852 : Call(okp_95, V.Undef, GetC(W_1833, "pawR", ref _ic1837[371]))))) {
double tl_1853 = 0;
V sb_1854 = default;
tl_1853 = (ToNum(tt_1830) % ToNum(GetC(st_1822, "loop", ref _ic1837[372])));
sb_1854 = InvokeC(GetC(st_1822, "beats", ref _ic1837[373]), "find", ref _mc1863[338], Fn((V _arrowThis1862, int _argc1855, V q_1861, V _a1858, V _a1859, V _a1860, V[] _rest1856) => {
return (((SEqS(GetI(q_1861, 0), "sip") && Ge(((V)(tl_1853)), GetI(q_1861, 1))) && Le(((V)(tl_1853)), GetI(q_1861, 2))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(sb_1854)) {
double u_1864 = 0;
u_1864 = H1419(tl_1853, ToNum(GetI(sb_1854, 1)), ToNum(GetI(sb_1854, 2)), 220D);
if ((u_1864 > 0.02)) {
h_1835.V(Call(G_100, V.Undef, GetI(GetC(W_1833, "pawR", ref _ic1837[374]), 0), ((V)((ToNum(GetI(GetC(W_1833, "pawR", ref _ic1837[375]), 1)) - 4D))), ((V)(0D)), ((V)((3.8 * u_1864))), GetC(ICON_45, "cup", ref _ic1837[376]), f0_1836));
}
}
}
return ((V)(h_1835.Str));
return default;
}, 2, "", true);
return default;
}, 1, "sunProp", false);
sunIn_117 = Fn((V _self1865, int _argc1866, V SB_1872, V SN_1873, V P_1874, V _a1871, V[] _rest1867) => {
MC[] _mc1888 = _mc;
IC[] _ic1878 = _ic;
V t_1875 = default;
V v_1876 = default;
V v2_1877 = default;
if (_self1865.IsNullish) _self1865 = GlobalV;
t_1875 = Call(TL_11, V.Undef, REST_9);
Call(enterMove_21, V.Undef, t_1875, SB_1872, (GetC(P_1874, "dn", ref _ic1878[377]) is var _t1879 && Truthy(_t1879) ? _t1879 : ((V)("hop"))));
v_1876 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, SB_1872), "forEach", ref _mc1888[339], Fn((V _arrowThis1887, int _argc1880, V p_1886, V _a1883, V _a1884, V _a1885, V[] _rest1881) => {
return SetK(v_1876, p_1886, GetK(SB_1872, p_1886));
}, 1, "", true));
InvokeC(t_1875, "to", ref _mc1888[340], ((V)(140D)), v_1876, ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1875, "to", ref _mc1888[341], ((V)(320D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-14D)))), Lit(ref _sh[241], _ln[241], ((V)(40D)), ((V)(0D)), ((V)(0.8)))), ((V)("io"))), "to", ref _mc1888[342], ((V)(220D)), Lit(ref _sh[240], _ln[240], ((V)(1D)), ((V)(0.5)), ((V)(1D))), ((V)("o"))), "wait", ref _mc1888[343], ((V)(200D))), "to", ref _mc1888[344], ((V)(240D)), Lit(ref _sh[239], _ln[239], ((V)(0D)))), "to", ref _mc1888[345], ((V)(900D)), Call(o_10, V.Undef, SN_1873, Lit(ref _sh[238], _ln[238], ((V)(1D)))), ((V)("s"))), "to", ref _mc1888[346], ((V)(260D)), Lit(ref _sh[237], _ln[237], Add(GetC(SN_1873, "sq", ref _ic1878[378]), ((V)(0.05)))), ((V)("o")));
v2_1877 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, SN_1873), "forEach", ref _mc1888[347], Fn((V _arrowThis1896, int _argc1889, V p_1895, V _a1892, V _a1893, V _a1894, V[] _rest1890) => {
return SetK(v2_1877, p_1895, GetK(SN_1873, p_1895));
}, 1, "", true));
InvokeC(t_1875, "to", ref _mc1888[348], ((V)(300D)), v2_1877, ((V)("io")));
return InvokeC(t_1875, "out", ref _mc1888[349], Lit(ref _sh[242], _ln[242], ((V)("sun")), ((V)(220D))));
return default;
}, 3, "sunIn", false);
sunOut_118 = Fn((V _self1897, int _argc1898, V SN_1904, V SB_1905, V P_1906, V _a1903, V[] _rest1899) => {
MC[] _mc1910 = _mc;
IC[] _ic1911 = _ic;
V t_1907 = default;
V hop_1908 = default;
V st_1909 = default;
if (_self1897.IsNullish) _self1897 = GlobalV;
t_1907 = Call(TL_11, V.Undef, SN_1904);
InvokeC(InvokeC(InvokeC(t_1907, "to", ref _mc1910[350], ((V)(550D)), Call(o_10, V.Undef, SB_1905, Lit(ref _sh[245], _ln[245], ((V)(1D)), ((V)(0D)), ((V)(0.2)))), ((V)("io"))), "to", ref _mc1910[351], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-16D)))), Lit(ref _sh[244], _ln[244], ((V)(44D)))), ((V)("io"))), "to", ref _mc1910[352], ((V)(200D)), Lit(ref _sh[243], _ln[243], ((V)(0D)), ((V)(0.4))), ((V)("o")));
InvokeC(InvokeC(t_1907, "to", ref _mc1910[353], ((V)(600D)), Lit(ref _sh[247], _ln[247], ((V)(160D)), ((V)(160D)), ((V)((-5D))), ((V)((-5D))), ((V)(0D)), ((V)(0D)), ((V)((ToNum((GetC(SB_1905, "sq", ref _ic1911[387]) is var _t1916 && Truthy(_t1916) ? _t1916 : ((V)(0D)))) - 0.08))), ((V)(0.9)), ((V)(0.6)), Add((GetC(SB_1905, "pitch", ref _ic1911[388]) is var _t1917 && Truthy(_t1917) ? _t1917 : ((V)(0D))), ((V)(0.3))), ((V)(0D))), ((V)("io"))), "to", ref _mc1910[354], ((V)(420D)), Lit(ref _sh[246], _ln[246], (GetC(SB_1905, "armL", ref _ic1911[379]) is var _t1912 && Truthy(_t1912) ? _t1912 : ((V)(0D))), (GetC(SB_1905, "armR", ref _ic1911[380]) is var _t1913 && Truthy(_t1913) ? _t1913 : ((V)(0D))), GetC(SB_1905, "hLy", ref _ic1911[381]), GetC(SB_1905, "hRy", ref _ic1911[382]), GetC(SB_1905, "hLx", ref _ic1911[383]), GetC(SB_1905, "hRx", ref _ic1911[384]), (GetC(SB_1905, "sq", ref _ic1911[385]) is var _t1914 && Truthy(_t1914) ? _t1914 : ((V)(0D))), ((V)(0D)), ((V)(0D)), (GetC(SB_1905, "pitch", ref _ic1911[386]) is var _t1915 && Truthy(_t1915) ? _t1915 : ((V)(0D))), ((V)(1D))), ((V)("io")));
hop_1908 = GetC(t_1907, "t", ref _ic1911[389]);
Call(exitMove_22, V.Undef, t_1907, SB_1905, (GetC(P_1906, "up", ref _ic1911[390]) is var _t1918 && Truthy(_t1918) ? _t1918 : ((V)("hop"))));
InvokeC(t_1907, "to", ref _mc1910[355], ((V)(160D)), Lit(ref _sh[248], _ln[248], ((V)(0D)), ((V)(0D))), ((V)("io")));
st_1909 = InvokeC(t_1907, "out", ref _mc1910[356], Lit(ref _sh[249], _ln[249], ((V)("idle")), ((V)(200D))));
SetC(st_1909, "hop", hop_1908, ref _ic1911[391]);
return st_1909;
return default;
}, 3, "sunOut", false);
slideMove_119 = Fn((V _self1919, int _argc1920, V P_1926, V X_1927, V _a1924, V _a1925, V[] _rest1921) => {
MC[] _mc1934 = _mc;
IC[] _ic1935 = _ic;
V t_1928 = default;
V w0_1929 = default;
V st_1930 = default;
if (_self1919.IsNullish) _self1919 = GlobalV;
t_1928 = Call(TL_11, V.Undef, REST_9);
{
double i_1931 = 0;
i_1931 = 0D;
while (true) {
if (!((i_1931 < 4D))) break;
double s_1933 = 0;
s_1933 = (NumTruthy((i_1931 % 2D)) ? (-1D) : 1D);
InvokeC(t_1928, "to", ref _mc1934[357], ((V)(230D)), Lit(ref _sh[250], _ln[250], ((V)(((s_1933 > 0D) ? 3D : 0D))), ((V)(((s_1933 > 0D) ? 0D : 3D))), ((V)((1.5 + (i_1931 * 3.4)))), ((V)((s_1933 * 2D))), ((V)(((s_1933 > 0D) ? 64D : 22D))), ((V)(((s_1933 > 0D) ? 22D : 64D))), ((V)(0.12)), ((V)((-0.4)))), ((V)("io")));
i_1931++;
}
}
InvokeC(t_1928, "to", ref _mc1934[358], ((V)(260D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(6D)), ((V)(3D))), Lit(ref _sh[251], _ln[251], ((V)(1D)), ((V)(0.1)), ((V)(13.5)), ((V)(2D)), ((V)(2D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_1928, "to", ref _mc1934[359], ((V)(320D)), Lit(ref _sh[252], _ln[252], ((V)((-0.2))), ((V)(0.9)), ((V)(0.7)), ((V)(0.25)), ((V)(0.5))), ((V)("io"))), "wait", ref _mc1934[360], ((V)(420D))), "e", ref _mc1934[361], ((V)("blink")));
InvokeC(t_1928, "to", ref _mc1934[362], ((V)(260D)), Call(o_10, V.Undef, Lit(ref _sh[253], _ln[253], ((V)(160D)), ((V)(160D)), ((V)((-6D))), ((V)(6D)), ((V)((-6D))), ((V)((-6D))), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(0.8)), ((V)(0.12)), ((V)((-0.3))), ((V)(0.5))), GetC(X_1927, "cheer", ref _ic1935[392])), ((V)("o")));
if (Truthy(GetC(X_1927, "cheerFx", ref _ic1935[393]))) {
InvokeSpread(t_1928, "fx", new ArrBuilder().Spread(GetC(X_1927, "cheerFx", ref _ic1935[394])).V);
} else {
InvokeC(t_1928, "fx", ref _mc1934[363], ((V)("spark")), ((V)("head")), ((V)(3D)));
}
w0_1929 = GetC(t_1928, "t", ref _ic1935[395]);
InvokeC(t_1928, "to", ref _mc1934[364], ((V)(720D)), Lit(ref _sh[254], _ln[254], ((V)(0.6)), ((V)(5D)), ((V)((-1.6))), ((V)(0.28)), ((V)(16D)), ((V)((-16D))), ((V)(3.4)), ((V)(3.4)), ((V)(0.04))), ((V)("i")));
InvokeC(InvokeC(t_1928, "to", ref _mc1934[365], ((V)(140D)), Lit(ref _sh[255], _ln[255], ((V)(0D)), ((V)(0.16)), ((V)(6D)), ((V)(0D))), ((V)("o"))), "fx", ref _mc1934[366], ((V)("dust")), ((V)("belly")), ((V)(4D)));
InvokeC(InvokeC(t_1928, "to", ref _mc1934[367], ((V)(220D)), Lit(ref _sh[257], _ln[257], ((V)(0D)), ((V)((-0.06))), ((V)(3.2)), ((V)(110D)), ((V)(110D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "to", ref _mc1934[368], ((V)(200D)), Lit(ref _sh[256], _ln[256], ((V)(0D)), ((V)(0.06))), ((V)("i")));
Invoke(InvokeC(t_1928, "to", ref _mc1934[369], ((V)(260D)), Lit(ref _sh[260], _ln[260], ((V)(0.8)), ((V)(1D)), ((V)(1D)), ((V)(0.4)), ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("o"))), "osc", ((V)(700D)), ((V)(4D)), Lit(ref _sh[258], _ln[258], ((V)(0.03))), Lit(ref _sh[259], _ln[259], ((V)(0D))), ((V)("o")));
InvokeC(t_1928, "back", ref _mc1934[370], ((V)(500D)));
st_1930 = InvokeC(t_1928, "out", ref _mc1934[371], Lit(ref _sh[261], _ln[261], ((V)("idle")), ((V)(180D))));
SetC(st_1930, "whee", w0_1929, ref _ic1935[396]);
return st_1930;
return default;
}, 2, "slideMove", false);
bounceIn_122 = Fn((V _self1936, int _argc1937, V TB_1943, V P_1944, V _a1941, V _a1942, V[] _rest1938) => {
MC[] _mc1956 = _mc;
IC[] _ic1947 = _ic;
V t_1945 = default;
V v_1946 = default;
if (_self1936.IsNullish) _self1936 = GlobalV;
t_1945 = Call(TL_11, V.Undef, REST_9);
Call(enterMove_21, V.Undef, t_1945, TB_1943, ((V)((SEqS(GetC(P_1944, "dn", ref _ic1947[397]), "float") ? "float" : "hop"))));
v_1946 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, TB_1943), "forEach", ref _mc1956[372], Fn((V _arrowThis1955, int _argc1948, V p_1954, V _a1951, V _a1952, V _a1953, V[] _rest1949) => {
return SetK(v_1946, p_1954, GetK(TB_1943, p_1954));
}, 1, "", true));
InvokeC(t_1945, "to", ref _mc1956[373], ((V)(160D)), v_1946, ((V)("io")));
{
double i_1957 = 0;
i_1957 = 0D;
while (true) {
if (!((i_1957 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_1945, "to", ref _mc1956[374], ((V)(110D)), Lit(ref _sh[264], _ln[264], ((V)(0.1)), ((V)((-1D)))), ((V)("i"))), "to", ref _mc1956[375], ((V)(200D)), Lit(ref _sh[263], _ln[263], ((V)((-0.05))), ((V)(5D)), ((V)(50D)), ((V)(50D))), ((V)("o"))), "to", ref _mc1956[376], ((V)(200D)), Lit(ref _sh[262], _ln[262], ((V)(0D)), ((V)(0D)), GetC(TB_1943, "armL", ref _ic1947[398]), GetC(TB_1943, "armR", ref _ic1947[399])), ((V)("i")));
i_1957++;
}
}
return InvokeC(t_1945, "out", ref _mc1956[377], Lit(ref _sh[265], _ln[265], ((V)("bounce")), ((V)(200D))));
return default;
}, 2, "bounceIn", false);
bounceOut_123 = Fn((V _self1959, int _argc1960, V TB_1966, V P_1967, V _a1964, V _a1965, V[] _rest1961) => {
MC[] _mc1971 = _mc;
IC[] _ic1972 = _ic;
V t_1968 = default;
V hop_1969 = default;
V st_1970 = default;
if (_self1959.IsNullish) _self1959 = GlobalV;
t_1968 = Call(TL_11, V.Undef, TB_1966);
InvokeC(InvokeC(InvokeC(InvokeC(t_1968, "to", ref _mc1971[378], ((V)(130D)), Lit(ref _sh[269], _ln[269], ((V)(0.15)), ((V)((-1.4)))), ((V)("i"))), "to", ref _mc1971[379], ((V)(300D)), Lit(ref _sh[268], _ln[268], ((V)((-0.1))), ((V)(12D)), ((V)(110D)), ((V)(110D))), ((V)("o"))), "to", ref _mc1971[380], ((V)(300D)), Lit(ref _sh[267], _ln[267], ((V)(0.1)), ((V)(0D)), ((V)(40D)), ((V)(40D))), ((V)("i"))), "to", ref _mc1971[381], ((V)(200D)), Lit(ref _sh[266], _ln[266], ((V)(0D))), ((V)("o")));
hop_1969 = GetC(t_1968, "t", ref _ic1972[400]);
Call(exitMove_22, V.Undef, t_1968, TB_1966, ((V)((SEqS(GetC(P_1967, "up", ref _ic1972[401]), "float") ? "float" : "hop"))));
InvokeC(InvokeC(t_1968, "to", ref _mc1971[382], ((V)(160D)), Lit(ref _sh[271], _ln[271], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc1971[383], ((V)(200D)), Lit(ref _sh[270], _ln[270], ((V)(0.8)), ((V)(1D))), ((V)("o")));
st_1970 = InvokeC(t_1968, "out", ref _mc1971[384], Lit(ref _sh[272], _ln[272], ((V)("idle")), ((V)(200D))));
SetC(st_1970, "hop", hop_1969, ref _ic1972[402]);
return st_1970;
return default;
}, 2, "bounceOut", false);
digProp_130 = Fn((V _self1973, int _argc1974, V st_1980, V _a1977, V _a1978, V _a1979, V[] _rest1975) => {
IC[] _ic1983 = _ic;
V R0_1981 = default;
double K_1982 = 0;
if (_self1973.IsNullish) _self1973 = GlobalV;
R0_1981 = GetC(st_1980, "rec", ref _ic1983[403]);
K_1982 = 2D;
return Fn((V _arrowThis1992, int _argc1984, V I_1990, V tt_1991, V _a1988, V _a1989, V[] _rest1985) => {
MC[] _mc2033 = _mc;
IC[] _ic2013 = _ic;
V W_1993 = default;
double tl_1994 = 0;
V gx_1995 = default;
V gy_1996 = default;
V cx_1997 = default;
V cy_1998 = default;
V f0_1999 = default;
double pile_2000 = 0;
double tw_2001 = 0;
double fl_2002 = 0;
double sl_2003 = 0;
double pk_2004 = 0;
double ph_2005 = 0;
JsStrBuf c_2006 = null;
V tower_2007 = default;
double th_2008 = 0;
V h_2009 = default;
Tup B0_2010 = default;
V cur_2011 = default;
double PK_2012 = 0;
W_1993 = GetC(I_1990, "W", ref _ic2013[404]);
if ((!(Truthy(W_1993)) || !(Truthy(Call(okp_95, V.Undef, GetC(W_1993, "pawR", ref _ic2013[405])))))) {
return ((V)(""));
}
tl_1994 = (ToNum(tt_1991) % ToNum(GetC(st_1980, "loop", ref _ic2013[406])));
{ Tup _t2014 = CallT(gnd_96, V.Undef, I_1990).Listed();
gx_1995 = _t2014.Get(0);
gy_1996 = _t2014.Get(1);
}
cx_1997 = Add(gx_1995, ((V)(2D)));
cy_1998 = Add(gy_1996, ((V)(5D)));
f0_1999 = Call(facing_87, V.Undef, I_1990);
pile_2000 = 0D;
tw_2001 = 0D;
fl_2002 = 0D;
sl_2003 = 0D;
{
foreach (V _k2015 in new JsIter(GetC(st_1980, "beats", ref _ic2013[407]))) {
V n_2016 = default;
V a_2017 = default;
V b_2018 = default;
{ V _t2019 = ListOf(_k2015);
{ V _t2020 = GetIdx(_t2019, 0D);
n_2016 = _t2020; }
{ V _t2021 = GetIdx(_t2019, 1D);
a_2017 = _t2021; }
{ V _t2022 = GetIdx(_t2019, 2D);
b_2018 = _t2022; }
}
double u_2023 = 0;
if (Lt(((V)(tl_1994)), a_2017)) {
break;
}
u_2023 = H726(((tl_1994 - ToNum(a_2017)) / Max(1D, (ToNum(b_2018) - ToNum(a_2017)))), 0D, 1D);
if (SEqS(n_2016, "scoop")) {
pile_2000 = Max(pile_2000, (0.25 + (0.3 * u_2023)));
} else {
if (SEqS(n_2016, "pile")) {
pile_2000 = Max(pile_2000, (0.55 + (0.45 * u_2023)));
} else {
if (SEqS(n_2016, "crumble")) {
sl_2003 = H1423((((tl_1994 - ToNum(a_2017)) - 120D) / 700D));
}
}
}
}
}
InvokeC((GetC(R0_1981, "bk", ref _ic2013[408]) is var _t2032 && Truthy(_t2032) ? _t2032 : Arr()), "forEach", ref _mc2033[385], Fn((V _arrowThis2031, int _argc2024, V q_2030, V _a2027, V _a2028, V _a2029, V[] _rest2025) => {
if (Ge(((V)(tl_1994)), GetI(q_2030, 2))) {
tw_2001++;
}
return default;
}, 1, "", true));
InvokeC((GetC(R0_1981, "flag", ref _ic2013[409]) is var _t2042 && Truthy(_t2042) ? _t2042 : Arr()), "forEach", ref _mc2033[386], Fn((V _arrowThis2041, int _argc2034, V q_2040, V _a2037, V _a2038, V _a2039, V[] _rest2035) => {
if (Ge(((V)(tl_1994)), q_2040)) {
fl_2002 = 1D;
}
return default;
}, 1, "", true));
pk_2004 = (pile_2000 * (1D + (sl_2003 * 0.25)));
ph_2005 = ((3.6 * pile_2000) * (1D - (sl_2003 * 0.4)));
c_2006 = JsStrBuf.Local("");
if ((pile_2000 > 0.02)) {
c_2006.S("<ellipse cx=\"0\" cy=\"0\" rx=\"").N(H732((10D * pk_2004))).S("\" ry=\"").N(H732(Max(0.6, ph_2005))).S("\" fill=\"").V(SAND_125).S("\" stroke=\"").V(SANDK_126).S("\" stroke-width=\"0.35\"/><ellipse cx=\"").N(H732(((-2.4) * pk_2004))).S("\" cy=\"").N(H732(((-ph_2005) * 0.45))).S("\" rx=\"").N(H732((4D * pk_2004))).S("\" ry=\"").N(H732(Max(0.3, (ph_2005 * 0.35)))).S("\" fill=\"").V(SANDL_127).S("\" opacity=\"0.7\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-6D))), ((V)(0.4))), Arr(((V)(4D)), ((V)((-0.6)))), Arr(((V)(7D)), ((V)(0.8)))), "map", ref _mc2033[387], Fn((V _arrowThis2054, int _argc2043, V _a2045, V _a2046, V _a2047, V _a2048, V[] _rest2044) => {
V x_2051 = default;
V y_2053 = default;
{ V _t2049 = ListOf(_a2045);
{ V _t2050 = GetIdx(_t2049, 0D);
x_2051 = _t2050; }
{ V _t2052 = GetIdx(_t2049, 1D);
y_2053 = _t2052; }
}
return Call(ci_43, V.Undef, ((V)(H732((ToNum(x_2051) * pk_2004)))), ((V)(H732(((ToNum(y_2053) * ph_2005) * 0.4)))), ((V)(H732((0.35 * pk_2004)))), SANDK_126);
}, 1, "", true)), "join", ref _mc2033[388], ((V)(""))));
}
tower_2007 = Fn((V _arrowThis2063, int _argc2055, V x_2061, V hh_2062, V _a2059, V _a2060, V[] _rest2056) => {
double y0_2064 = 0;
double y1_2065 = 0;
y0_2064 = ((-ph_2005) * 0.6);
y1_2065 = (y0_2064 - ToNum(hh_2062));
if (LtN(hh_2062, 0.4)) {
return ((V)(""));
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(H732((ToNum(x_2061) - 2.8))).S(" ").N(H732(y0_2064)).S("L").N(H732((ToNum(x_2061) - 2.4))).S(" ").N(H732(y1_2065)).S("H").N(H732((ToNum(x_2061) - 1.4))).S("V").N(H732((y1_2065 - 1.1))).S("H").N(H732((ToNum(x_2061) - 0.5))).S("V").N(H732(y1_2065)).S("H").N(H732(ToNum(Add(x_2061, ((V)(0.5)))))).S("V").N(H732((y1_2065 - 1.1))).S("H").N(H732(ToNum(Add(x_2061, ((V)(1.4)))))).S("V").N(H732(y1_2065)).S("H").N(H732(ToNum(Add(x_2061, ((V)(2.4)))))).S("L").N(H732(ToNum(Add(x_2061, ((V)(2.8)))))).S(" ").N(H732(y0_2064)).S("Z\" fill=\"").V(SAND_125).S("\" stroke=\"").V(SANDK_126).S("\" stroke-width=\"0.35\"/><path d=\"M").N(H732(ToNum(Add(x_2061, ((V)(1.2)))))).S(" ").N(H732((y0_2064 - 0.2))).S("L").N(H732(ToNum(Add(x_2061, ((V)(1.2)))))).S(" ").N(H732((y1_2065 + 0.4))).S("H").N(H732(ToNum(Add(x_2061, ((V)(2.3)))))).S("L").N(H732(ToNum(Add(x_2061, ((V)(2.7)))))).S(" ").N(H732((y0_2064 - 0.2))).S("Z\" fill=\"").V(SANDK_126).S("\" opacity=\"0.35\"/><path d=\"M").N(H732((ToNum(x_2061) - 0.7))).S(" ").N(H732((y0_2064 - (ToNum(hh_2062) * 0.35)))).S("h1.4v-1.6a0.7 0.7 0 0 0-1.4 0Z\" fill=\"").V(SANDK_126).S("\" opacity=\"0.6\"/>").End()));
return default;
}, 2, "", true);
th_2008 = (6.5 * (1D - sl_2003));
if ((tw_2001 > 0D)) {
c_2006.V(Call(tower_2007, V.Undef, ((V)((-3.2))), ((V)(th_2008))));
}
if ((tw_2001 > 1D)) {
c_2006.V(Call(tower_2007, V.Undef, ((V)(3.4)), ((V)((th_2008 * 0.82)))));
}
if (Truthy((((V)(fl_2002)) is var _t2066 && !Truthy(_t2066) ? _t2066 : ((sl_2003 < 0.6) ? V.True : V.False)))) {
double fy0_2067 = 0;
double wv_2068 = 0;
fy0_2067 = ((((-ph_2005) * 0.6) - th_2008) - 1D);
wv_2068 = (FdLibm.Sin((ToNum(tt_1991) / 160D)) * 0.8);
c_2006.S("<g opacity=\"").N(H732((1D - (sl_2003 / 0.6)))).S("\"><path d=\"M-3.2 ").N(H732(fy0_2067)).S("V").N(H732((fy0_2067 - 6D))).S("\" stroke=\"#8a5a2c\" stroke-width=\"0.4\"/><path d=\"M-3.2 ").N(H732((fy0_2067 - 6D))).S("Q-1.2 ").N(H732(((fy0_2067 - 5.6) + wv_2068))).S(" 0.6 ").N(H732(((fy0_2067 - 4.9) + wv_2068))).S("L-3.2 ").N(H732((fy0_2067 - 3.8))).S("Z\" fill=\"#e8483c\"/></g>");
}
h_2009 = Call(G_100, V.Undef, cx_1997, cy_1998, ((V)(0D)), ((V)(K_1982)), ((V)(c_2006.Str)));
B0_2010 = new Tup(Add(Call(rside_97, V.Undef, I_1990, gx_1995), ((V)(6D))), Add(gy_1996, ((V)(2D))));
cur_2011 = InvokeC((GetC(R0_1981, "bk", ref _ic2013[410]) is var _t2077 && Truthy(_t2077) ? _t2077 : Arr()), "find", ref _mc2033[389], Fn((V _arrowThis2076, int _argc2069, V q_2075, V _a2072, V _a2073, V _a2074, V[] _rest2070) => {
return ((Ge(((V)(tl_1994)), GetI(q_2075, 0)) && Lt(((V)(tl_1994)), GetI(q_2075, 3))) ? V.True : V.False);
}, 1, "", true));
PK_2012 = 2.3;
if (Truthy(cur_2011)) {
V g_2078 = default;
V s_2079 = default;
V l_2080 = default;
V e_2081 = default;
{ V _t2082 = cur_2011;
{ V _t2083 = ListOf(_t2082);
{ V _t2084 = GetIdx(_t2083, 0D);
g_2078 = _t2084; }
{ V _t2085 = GetIdx(_t2083, 1D);
s_2079 = _t2085; }
{ V _t2086 = GetIdx(_t2083, 2D);
l_2080 = _t2086; }
{ V _t2087 = GetIdx(_t2083, 3D);
e_2081 = _t2087; }
} }
if (Lt(((V)(tl_1994)), s_2079)) {
double u_2088 = 0;
u_2088 = H1423(((tl_1994 - ToNum(g_2078)) / (ToNum(s_2079) - ToNum(g_2078))));
h_2009 = Add(h_2009, Call(G_100, V.Undef, GetI(GetC(W_1993, "pawR", ref _ic2013[411]), 0), Add(GetI(GetC(W_1993, "pawR", ref _ic2013[412]), 1), ((V)(4D))), ((V)((180D * u_2088))), ((V)(PK_2012)), PAIL_128));
} else {
if (Lt(((V)(tl_1994)), l_2080)) {
h_2009 = Add(h_2009, Call(G_100, V.Undef, Add(cx_1997, ((V)((K_1982 * (NumTruthy(tw_2001) ? 3.4 : (-3.2)))))), ((V)((ToNum(cy_1998) - (K_1982 * ((ph_2005 * 0.6) + 3.4))))), ((V)(180D)), ((V)(PK_2012)), PAIL_128));
} else {
double u_2089 = 0;
u_2089 = H1423(((tl_1994 - ToNum(l_2080)) / (ToNum(e_2081) - ToNum(l_2080))));
h_2009 = Add(h_2009, Call(G_100, V.Undef, GetI(GetC(W_1993, "pawR", ref _ic2013[413]), 0), Add(GetI(GetC(W_1993, "pawR", ref _ic2013[414]), 1), ((V)(4D))), ((V)((180D * (1D - u_2089)))), ((V)(PK_2012)), PAIL_128));
}
}
} else {
h_2009 = Add(h_2009, Call(G_100, V.Undef, B0_2010.Get(0), ((V)((ToNum(B0_2010.Get(1)) - 6D))), ((V)(0D)), ((V)(PK_2012)), PAIL_128));
}
if (!(Truthy(cur_2011))) {
h_2009 = Add(h_2009, Call(G_100, V.Undef, GetI(GetC(W_1993, "pawR", ref _ic2013[415]), 0), GetI(GetC(W_1993, "pawR", ref _ic2013[416]), 1), ((V)((Truthy(InvokeC(GetC(st_1980, "beats", ref _ic2013[417]), "some", ref _mc2033[390], Fn((V _arrowThis2097, int _argc2090, V b_2096, V _a2093, V _a2094, V _a2095, V[] _rest2091) => {
return (((SEqS(GetI(b_2096, 0), "scoop") && Ge(((V)(tl_1994)), GetI(b_2096, 1))) && Le(((V)(tl_1994)), GetI(b_2096, 2))) ? V.True : V.False);
}, 1, "", true))) ? (20D + (FdLibm.Sin((tl_1994 / 130D)) * 26D)) : 18D))), ((V)(2D)), SPADE_129, ((V)(Max(0.3, ToNum(f0_1999))))));
} else {
h_2009 = Add(h_2009, Call(G_100, V.Undef, ((V)((ToNum(gx_1995) - 26D))), Add(gy_1996, ((V)(2D))), ((V)(80D)), ((V)(2D)), SPADE_129));
}
return h_2009;
return default;
}, 2, "", true);
return default;
}, 1, "digProp", false);
blocksProp_135 = Fn((V _self2098, int _argc2099, V st_2105, V _a2102, V _a2103, V _a2104, V[] _rest2100) => {
IC[] _ic2109 = _ic;
V R0_2106 = default;
double BS_2107 = 0;
double Z_2108 = 0;
if (_self2098.IsNullish) _self2098 = GlobalV;
R0_2106 = GetC(st_2105, "rec", ref _ic2109[418]);
BS_2107 = 1.45;
Z_2108 = (5.6 * BS_2107);
return Fn((V _arrowThis2118, int _argc2110, V I_2116, V tt_2117, V _a2114, V _a2115, V[] _rest2111) => {
IC[] _ic2137 = _ic;
V W_2119 = default;
double tl_2120 = 0;
V gx_2121 = default;
V gy_2122 = default;
V tx_2123 = default;
double ty_2124 = 0;
V PL_2125 = default;
V SC_2126 = default;
V pk_2127 = default;
V pl_2128 = default;
V T0_2129 = default;
V Td_2130 = default;
V TdE_2131 = default;
V Wb_2132 = default;
double rot_2133 = 0;
double cs_2134 = 0;
double sn_2135 = 0;
JsStrBuf h_2136 = null;
W_2119 = GetC(I_2116, "W", ref _ic2137[419]);
if ((!(Truthy(W_2119)) || !(Truthy(Call(okp_95, V.Undef, GetC(W_2119, "pawR", ref _ic2137[420])))))) {
return ((V)(""));
}
tl_2120 = (ToNum(tt_2117) % ToNum(GetC(st_2105, "loop", ref _ic2137[421])));
{ Tup _t2138 = CallT(gnd_96, V.Undef, I_2116).Listed();
gx_2121 = _t2138.Get(0);
gy_2122 = _t2138.Get(1);
}
tx_2123 = Add(Call(rside_97, V.Undef, I_2116, gx_2121), ((V)(10D)));
ty_2124 = (ToNum(gy_2122) - (Z_2108 / 2D));
PL_2125 = Arr(Arr(((V)((ToNum(tx_2123) - 19D))), ((V)((ToNum(gy_2122) - 2D)))), Arr(((V)((ToNum(tx_2123) - 11D))), ((V)((ToNum(gy_2122) - 2D)))), Arr(((V)((ToNum(tx_2123) - 23D))), Add(gy_2122, ((V)(6D)))), Arr(((V)((ToNum(tx_2123) - 15D))), Add(gy_2122, ((V)(6D)))), Arr(((V)((ToNum(tx_2123) - 7D))), Add(gy_2122, ((V)(6D)))));
SC_2126 = Arr(Arr(((V)((ToNum(tx_2123) - 2D))), Add(gy_2122, ((V)(3D))), ((V)(20D))), Arr(Add(tx_2123, ((V)(8D))), Add(gy_2122, ((V)(1D))), ((V)((-35D)))), Arr(((V)((ToNum(tx_2123) - 10D))), Add(gy_2122, ((V)(8D))), ((V)(60D))), Arr(Add(tx_2123, ((V)(15D))), Add(gy_2122, ((V)(6D))), ((V)(15D))), Arr(((V)((ToNum(tx_2123) - 20D))), Add(gy_2122, ((V)(9D))), ((V)((-50D)))));
pk_2127 = (GetC(R0_2106, "pick", ref _ic2137[422]) is var _t2139 && Truthy(_t2139) ? _t2139 : Arr());
pl_2128 = (GetC(R0_2106, "place", ref _ic2137[423]) is var _t2140 && Truthy(_t2140) ? _t2140 : Arr());
T0_2129 = GetI((GetC(R0_2106, "top", ref _ic2137[424]) is var _t2141 && Truthy(_t2141) ? _t2141 : Arr()), 0);
Td_2130 = GetI((GetC(R0_2106, "tidy", ref _ic2137[425]) is var _t2142 && Truthy(_t2142) ? _t2142 : Arr()), 0);
TdE_2131 = (GetC(R0_2106, "tidyE", ref _ic2137[426]) is var _t2143 && Truthy(_t2143) ? _t2143 : ((V)(0D)));
Wb_2132 = GetI((GetC(R0_2106, "wob", ref _ic2137[427]) is var _t2144 && Truthy(_t2144) ? _t2144 : Arr()), 0);
rot_2133 = 0D;
if (((!Wb_2132.IsNullish && Gt(((V)(tl_2120)), Wb_2132)) && Lt(((V)(tl_2120)), Add(Wb_2132, ((V)(1500D)))))) {
rot_2133 = ((7D * FdLibm.Sin(((tl_2120 - ToNum(Wb_2132)) / 110D))) * (1D - ((tl_2120 - ToNum(Wb_2132)) / 1500D)));
}
if (((!T0_2129.IsNullish && Gt(((V)(tl_2120)), T0_2129)) && Lt(((V)(tl_2120)), Add(T0_2129, ((V)(260D)))))) {
rot_2133 = (14D * H1423(((tl_2120 - ToNum(T0_2129)) / 260D)));
}
cs_2134 = FdLibm.Cos(((rot_2133 * System.Math.PI) / 180D));
sn_2135 = FdLibm.Sin(((rot_2133 * System.Math.PI) / 180D));
h_2136 = JsStrBuf.Local("");
{
double i_2145 = 0;
i_2145 = 0D;
while (true) {
if (!((i_2145 < 5D))) break;
V x_2147 = default;
V y_2148 = default;
V r_2149 = default;
Tup slot_2150 = default;
V tow_2151 = default;
x_2147 = V.Undef;
y_2148 = V.Undef;
r_2149 = ((V)(0D));
slot_2150 = new Tup(tx_2123, ((V)((ty_2124 - (i_2145 * Z_2108)))));
tow_2151 = FnTup((V _arrowThis2158, int _argc2152, V _a2154, V _a2155, V _a2156, V _a2157, V[] _rest2153) => {
double dy_2159 = 0;
dy_2159 = (ToNum(slot_2150.Get(1)) - ToNum(gy_2122));
return new Tup(((V)((ToNum(tx_2123) - (dy_2159 * sn_2135)))), Add(gy_2122, ((V)((dy_2159 * cs_2134)))), ((V)(rot_2133)));
return default;
}, 0, "", true);
if (((!T0_2129.IsNullish && Ge(((V)(tl_2120)), Add(T0_2129, ((V)(260D))))) && (Td_2130.IsNullish || Lt(((V)(tl_2120)), Td_2130)))) {
double u_2160 = 0;
Tup q_2161 = default;
u_2160 = H1423((((tl_2120 - ToNum(T0_2129)) - 260D) / 520D));
q_2161 = CallT(tow_2151, V.Undef);
x_2147 = Call(lerp_99, V.Undef, q_2161.Get(0), GetI(GetIdx(SC_2126, i_2145), 0), ((V)(u_2160)));
y_2148 = ((V)((ToNum(Call(lerp_99, V.Undef, q_2161.Get(1), GetI(GetIdx(SC_2126, i_2145), 1), ((V)(u_2160)))) - (FdLibm.Sin((System.Math.PI * u_2160)) * (6D + (i_2145 * 2.5))))));
r_2149 = Call(lerp_99, V.Undef, q_2161.Get(2), GetI(GetIdx(SC_2126, i_2145), 2), ((V)(u_2160)));
} else {
if ((!Td_2130.IsNullish && Ge(((V)(tl_2120)), Td_2130))) {
double u_2162 = 0;
u_2162 = H1423(((tl_2120 - ToNum(Td_2130)) / Max(1D, (ToNum(TdE_2131) - ToNum(Td_2130)))));
x_2147 = Call(lerp_99, V.Undef, GetI(GetIdx(SC_2126, i_2145), 0), GetI(GetIdx(PL_2125, i_2145), 0), ((V)(u_2162)));
y_2148 = ((V)((ToNum(Call(lerp_99, V.Undef, GetI(GetIdx(SC_2126, i_2145), 1), GetI(GetIdx(PL_2125, i_2145), 1), ((V)(u_2162)))) - (FdLibm.Sin((System.Math.PI * u_2162)) * 3D))));
r_2149 = Call(lerp_99, V.Undef, GetI(GetIdx(SC_2126, i_2145), 2), ((V)(0D)), ((V)(u_2162)));
} else {
if ((!GetIdx(pl_2128, i_2145).IsNullish && Ge(((V)(tl_2120)), GetIdx(pl_2128, i_2145)))) {
{ Tup _t2163 = CallT(tow_2151, V.Undef).Listed();
x_2147 = _t2163.Get(0);
y_2148 = _t2163.Get(1);
r_2149 = _t2163.Get(2);
}
} else {
if ((!GetIdx(pk_2127, i_2145).IsNullish && Ge(((V)(tl_2120)), GetIdx(pk_2127, i_2145)))) {
Tup pw_2164 = default;
double u_2165 = 0;
pw_2164 = new Tup(GetI(GetC(W_2119, "pawR", ref _ic2137[428]), 0), ((V)((ToNum(GetI(GetC(W_2119, "pawR", ref _ic2137[429]), 1)) - 4D))));
u_2165 = H1423(((tl_2120 - (ToNum(GetIdx(pl_2128, i_2145)) - 320D)) / 320D));
x_2147 = Call(lerp_99, V.Undef, pw_2164.Get(0), slot_2150.Get(0), ((V)(u_2165)));
y_2148 = Call(lerp_99, V.Undef, pw_2164.Get(1), slot_2150.Get(1), ((V)(u_2165)));
} else {
x_2147 = GetI(GetIdx(PL_2125, i_2145), 0);
y_2148 = GetI(GetIdx(PL_2125, i_2145), 1);
}
}
}
}
h_2136.V(Call(G_100, V.Undef, x_2147, y_2148, r_2149, ((V)(BS_2107)), Call(BLK_133, V.Undef, ((V)(i_2145)))));
i_2145++;
}
}
return ((V)(h_2136.Str));
return default;
}, 2, "", true);
return default;
}, 1, "blocksProp", false);
waterMove_137 = Fn((V _self2166, int _argc2167, V X_2173, V _a2170, V _a2171, V _a2172, V[] _rest2168) => {
MC[] _mc2181 = _mc;
IC[] _ic2182 = _ic;
V t_2174 = default;
V a_2175 = default;
V p0_2176 = default;
V p1_2177 = default;
V b_2178 = default;
V st_2179 = default;
V e_2180 = default;
if (_self2166.IsNullish) _self2166 = GlobalV;
t_2174 = Call(TL_11, V.Undef, REST_9);
InvokeC(t_2174, "to", ref _mc2181[391], ((V)(380D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-3D))), ((V)((-1D)))), Lit(ref _sh[273], _ln[273], ((V)(46D)), ((V)(0.6)), ((V)(0.5)), ((V)((-0.08))), ((V)(0.8)))), ((V)("io")));
a_2175 = GetC(t_2174, "t", ref _ic2182[430]);
InvokeC(t_2174, "to", ref _mc2181[392], ((V)(420D)), Lit(ref _sh[274], _ln[274], ((V)(64D)), ((V)((-5D))), ((V)(3D)), ((V)(0.5))), ((V)("io")));
p0_2176 = GetC(t_2174, "t", ref _ic2182[431]);
Invoke(t_2174, "osc", ((V)(1800D)), ((V)(4D)), Lit(ref _sh[275], _ln[275], ((V)((-4D))), ((V)(3D))), Lit(ref _sh[276], _ln[276], ((V)((-6D))), ((V)((-3D)))), ((V)("s")));
p1_2177 = GetC(t_2174, "t", ref _ic2182[432]);
InvokeC(t_2174, "to", ref _mc2181[393], ((V)(380D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(4D)), ((V)(2D))), Lit(ref _sh[277], _ln[277], ((V)(18D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
b_2178 = GetC(t_2174, "t", ref _ic2182[433]);
InvokeC(t_2174, "to", ref _mc2181[394], ((V)(320D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(10D)), ((V)((-7D)))), Lit(ref _sh[278], _ln[278], ((V)(30D)), ((V)(30D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(6D)), ((V)(0.4))), GetC(X_2173, "cheer", ref _ic2182[434])), ((V)("o")));
if (Truthy(GetC(X_2173, "cheerFx", ref _ic2182[435]))) {
InvokeSpread(t_2174, "fx", new ArrBuilder().Spread(GetC(X_2173, "cheerFx", ref _ic2182[436])).V);
}
InvokeC(InvokeC(InvokeC(InvokeC(t_2174, "fx", ref _mc2181[395], ((V)("heart")), ((V)("head")), ((V)(2D))), "wait", ref _mc2181[396], ((V)(900D))), "to", ref _mc2181[397], ((V)(300D)), Lit(ref _sh[279], _ln[279], ((V)(0D)), ((V)(0.5)))), "wait", ref _mc2181[398], ((V)(300D)));
InvokeC(t_2174, "back", ref _mc2181[399], ((V)(420D)));
st_2179 = InvokeC(t_2174, "out", ref _mc2181[400], Lit(ref _sh[280], _ln[280], ((V)("idle")), ((V)(180D))));
e_2180 = GetC(st_2179, "dur", ref _ic2182[437]);
SetC(st_2179, "prop", Fn((V _arrowThis2191, int _argc2183, V I_2189, V tt_2190, V _a2187, V _a2188, V[] _rest2184) => {
IC[] _ic2206 = _ic;
V W_2192 = default;
V gx_2193 = default;
V gy_2194 = default;
V sx_2195 = default;
V sy_2196 = default;
V f0_2197 = default;
double CK_2198 = 0;
V h_2199 = default;
double gr_2200 = 0;
double bl_2201 = 0;
double fade_2202 = 0;
double sh_2203 = 0;
double ang_2204 = 0;
double vis_2205 = 0;
W_2192 = GetC(I_2189, "W", ref _ic2206[438]);
if ((!(Truthy(W_2192)) || !(Truthy(Call(okp_95, V.Undef, GetC(W_2192, "pawR", ref _ic2206[439])))))) {
return ((V)(""));
}
{ Tup _t2207 = CallT(gnd_96, V.Undef, I_2189).Listed();
gx_2193 = _t2207.Get(0);
gy_2194 = _t2207.Get(1);
}
sx_2195 = Add(Call(rside_97, V.Undef, I_2189, gx_2193), ((V)(10D)));
sy_2196 = Add(gy_2194, ((V)(1D)));
f0_2197 = Call(facing_87, V.Undef, I_2189);
CK_2198 = 1.9;
h_2199 = ((V)(""));
gr_2200 = H1423(((ToNum(tt_2190) - ToNum(p0_2176)) / (ToNum(p1_2177) - ToNum(p0_2176))));
bl_2201 = H1423((((ToNum(tt_2190) - ToNum(b_2178)) - 200D) / 500D));
fade_2202 = (1D - H1423((((ToNum(tt_2190) - ToNum(e_2180)) + 500D) / 500D)));
sh_2203 = ((3D + (13D * gr_2200)) * fade_2202);
if ((sh_2203 > 0.3)) {
double lf_2208 = 0;
lf_2208 = ((0.4 + (gr_2200 * 0.8)) * fade_2202);
h_2199 = ((V)(JsStrBuf.Begin().V(h_2199).S("<path d=\"M").N(H732(ToNum(sx_2195))).S(" ").N(H732(ToNum(sy_2196))).S("Q").N(H732((ToNum(sx_2195) - 0.8))).S(" ").N(H732((ToNum(sy_2196) - (sh_2203 * 0.5)))).S(" ").N(H732(ToNum(sx_2195))).S(" ").N(H732((ToNum(sy_2196) - sh_2203))).S("\" stroke=\"#4f8f3a\" stroke-width=\"1.3\" fill=\"none\"/>").V(Call(G_100, V.Undef, sx_2195, ((V)((ToNum(sy_2196) - (sh_2203 * 0.55)))), ((V)(((-30D) + (FdLibm.Sin((ToNum(tt_2190) / 400D)) * 6D)))), ((V)((lf_2208 * 1.8))), ((V)("<path d=\"M0 0Q-4-0.6-5-3Q-1.6-3.2 0 0Z\" fill=\"#7cc35a\" stroke=\"#4f8f3a\" stroke-width=\"0.35\"/>")))).V(Call(G_100, V.Undef, sx_2195, ((V)((ToNum(sy_2196) - (sh_2203 * 0.75)))), ((V)((20D - (FdLibm.Sin((ToNum(tt_2190) / 400D)) * 6D)))), ((V)((lf_2208 * 1.8))), ((V)("<path d=\"M0 0Q4-0.6 5-3Q1.6-3.2 0 0Z\" fill=\"#8fd06a\" stroke=\"#4f8f3a\" stroke-width=\"0.35\"/>")))).End()));
if ((bl_2201 > 0.02)) {
h_2199 = Add(h_2199, Call(G_100, V.Undef, sx_2195, ((V)((ToNum(sy_2196) - sh_2203))), ((V)(0D)), ((V)((bl_2201 * fade_2202))), GetC(ICON_45, "flower", ref _ic2206[440])));
}
h_2199 = ((V)(JsStrBuf.Begin().V(h_2199).S("<ellipse cx=\"").N(H732(ToNum(sx_2195))).S("\" cy=\"").N(H732(ToNum(Add(sy_2196, ((V)(0.4)))))).S("\" rx=\"6\" ry=\"1.6\" fill=\"#8a6a4a\" opacity=\"").N(H732((0.5 * fade_2202))).S("\"/>").End()));
}
ang_2204 = (Lt(tt_2190, a_2175) ? 0D : (Lt(tt_2190, p0_2176) ? (45D * H1423(((ToNum(tt_2190) - ToNum(a_2175)) / (ToNum(p0_2176) - ToNum(a_2175))))) : (Lt(tt_2190, p1_2177) ? (45D + (FdLibm.Sin((ToNum(tt_2190) / 200D)) * 5D)) : (45D * (1D - H1423(((ToNum(tt_2190) - ToNum(p1_2177)) / (ToNum(b_2178) - ToNum(p1_2177)))))))));
vis_2205 = (1D - H1423(((ToNum(tt_2190) - ToNum(b_2178)) / 300D)));
if ((vis_2205 > 0.02)) {
V p_2209 = default;
double an_2210 = 0;
double lx_2211 = 0;
double ly_2212 = 0;
Tup sp_2213 = default;
p_2209 = GetC(W_2192, "pawR", ref _ic2206[441]);
an_2210 = ((ang_2204 * System.Math.PI) / 180D);
lx_2211 = (12.4 * CK_2198);
ly_2212 = ((-1.2) * CK_2198);
sp_2213 = new Tup(((V)((ToNum(Add(GetI(p_2209, 0), ((V)((lx_2211 * FdLibm.Cos(an_2210)))))) - (ly_2212 * FdLibm.Sin(an_2210))))), Add(Add(Add(GetI(p_2209, 1), ((V)(2D))), ((V)((lx_2211 * FdLibm.Sin(an_2210))))), ((V)((ly_2212 * FdLibm.Cos(an_2210))))));
if ((GtN(tt_2190, (ToNum(p0_2176) - 80D)) && Lt(tt_2190, Add(p1_2177, ((V)(80D)))))) {
{
double i_2214 = 0;
i_2214 = 0D;
while (true) {
if (!((i_2214 < 7D))) break;
double u_2216 = 0;
V x_2217 = default;
double y_2218 = 0;
u_2216 = (((ToNum(tt_2190) / 260D) + (i_2214 / 7D)) % 1D);
x_2217 = Call(lerp_99, V.Undef, sp_2213.Get(0), sx_2195, ((V)(u_2216)));
y_2218 = ((ToNum(Call(lerp_99, V.Undef, sp_2213.Get(1), ((V)((ToNum(sy_2196) - sh_2203))), ((V)(u_2216)))) - (FdLibm.Sin((System.Math.PI * u_2216)) * 2.6)) + ((u_2216 * u_2216) * 2D));
h_2199 = ((V)(JsStrBuf.Begin().V(h_2199).S("<ellipse cx=\"").N(H732(ToNum(x_2217))).S("\" cy=\"").N(H732(y_2218)).S("\" rx=\"0.9\" ry=\"1.3\" fill=\"#8fd3ff\" stroke=\"#5ab4f0\" stroke-width=\"0.2\" opacity=\"0.9\"/>").End()));
i_2214++;
}
}
}
h_2199 = Add(Call(G_100, V.Undef, GetI(p_2209, 0), Add(GetI(p_2209, 1), ((V)(2D))), ((V)(ang_2204)), ((V)(CK_2198)), CAN_136, ((V)((vis_2205 * Max(0.35, ToNum(f0_2197)))))), h_2199);
}
return h_2199;
return default;
}, 2, "", true), ref _ic2182[442]);
return st_2179;
return default;
}, 1, "waterMove", false);
roastProp_139 = Fn((V _self2219, int _argc2220, V st_2226, V _a2223, V _a2224, V _a2225, V[] _rest2221) => {
if (_self2219.IsNullish) _self2219 = GlobalV;
return Fn((V _arrowThis2235, int _argc2227, V I_2233, V tt_2234, V _a2231, V _a2232, V[] _rest2228) => {
MC[] _mc2292 = _mc;
IC[] _ic2255 = _ic;
V W_2236 = default;
double tl_2237 = 0;
V p_2238 = default;
Tup M_2239 = default;
double f0_2240 = 0;
double tst_2241 = 0;
double burnt_2242 = 0;
double fire_2243 = 0;
double gone_2244 = 0;
double eat_2245 = 0;
double smk_2246 = 0;
double nw_2247 = 0;
double d_2248 = 0;
double a0_2249 = 0;
double a1_2250 = 0;
double an_2251 = 0;
double L_2252 = 0;
Tup tip_2253 = default;
JsStrBuf h_2254 = null;
W_2236 = GetC(I_2233, "W", ref _ic2255[443]);
if ((!(Truthy(W_2236)) || !(Truthy(Call(okp_95, V.Undef, GetC(W_2236, "pawR", ref _ic2255[444])))))) {
return ((V)(""));
}
tl_2237 = (ToNum(tt_2234) % ToNum(GetC(st_2226, "loop", ref _ic2255[445])));
p_2238 = GetC(W_2236, "pawR", ref _ic2255[446]);
M_2239 = (Truthy(Call(okp_95, V.Undef, GetC(W_2236, "mouth", ref _ic2255[447]))) ? Tup.Of(GetC(W_2236, "mouth", ref _ic2255[448])) : new Tup(((V)((ToNum(GetI(p_2238, 0)) - 8D))), ((V)((ToNum(GetI(p_2238, 1)) - 4D)))));
f0_2240 = Max(0.3, ToNum(Call(facing_87, V.Undef, I_2233)));
tst_2241 = 0D;
burnt_2242 = 0D;
fire_2243 = 0D;
gone_2244 = 0D;
eat_2245 = 0D;
smk_2246 = (-1D);
nw_2247 = 1D;
{
foreach (V _k2256 in new JsIter(GetC(st_2226, "beats", ref _ic2255[449]))) {
V n_2257 = default;
V a_2258 = default;
V b_2259 = default;
{ V _t2260 = ListOf(_k2256);
{ V _t2261 = GetIdx(_t2260, 0D);
n_2257 = _t2261; }
{ V _t2262 = GetIdx(_t2260, 1D);
a_2258 = _t2262; }
{ V _t2263 = GetIdx(_t2260, 2D);
b_2259 = _t2263; }
}
double u_2264 = 0;
if (Lt(((V)(tl_2237)), a_2258)) {
break;
}
u_2264 = H726(((tl_2237 - ToNum(a_2258)) / Max(1D, (ToNum(b_2259) - ToNum(a_2258)))), 0D, 1D);
if ((SEqS(n_2257, "hold") || SEqS(n_2257, "turn"))) {
tst_2241 = Min(1D, (tst_2241 + (0.5 * u_2264)));
} else {
if (SEqS(n_2257, "fire")) {
fire_2243 = H1423((u_2264 / 0.15));
burnt_2242 = u_2264;
} else {
if (SEqS(n_2257, "blow")) {
fire_2243 = (1D - H1423((((tl_2237 - ToNum(a_2258)) - 350D) / 250D)));
if (Gt(((V)(tl_2237)), Add(a_2258, ((V)(400D))))) {
smk_2246 = ((tl_2237 - ToNum(a_2258)) - 400D);
}
burnt_2242 = 1D;
} else {
if (SEqS(n_2257, "eat")) {
eat_2245 = H1419(tl_2237, ToNum(a_2258), ToNum(b_2259), 380D);
if ((u_2264 > 0.3)) {
gone_2244 = 1D;
}
} else {
if (SEqS(n_2257, "new")) {
nw_2247 = H1423(((u_2264 - 0.35) / 0.25));
if ((u_2264 > 0.35)) {
tst_2241 = 0D;
burnt_2242 = 0D;
gone_2244 = 0D;
fire_2243 = 0D;
smk_2246 = (-1D);
}
}
}
}
}
}
}
}
d_2248 = Hypot((ToNum(M_2239.Get(0)) - ToNum(GetI(p_2238, 0))), (ToNum(M_2239.Get(1)) - ToNum(GetI(p_2238, 1))));
a0_2249 = (((-22D) * System.Math.PI) / 180D);
a1_2250 = FdLibm.Atan2((ToNum(M_2239.Get(1)) - ToNum(GetI(p_2238, 1))), (ToNum(M_2239.Get(0)) - ToNum(GetI(p_2238, 0))));
an_2251 = H1796(a0_2249, a1_2250, eat_2245);
L_2252 = H1796(32D, Max(7D, d_2248), eat_2245);
tip_2253 = new Tup(Add(GetI(p_2238, 0), ((V)((FdLibm.Cos(an_2251) * L_2252)))), Add(GetI(p_2238, 1), ((V)((FdLibm.Sin(an_2251) * L_2252)))));
h_2254 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"M").N(H732((ToNum(GetI(p_2238, 0)) - (FdLibm.Cos(an_2251) * 2D)))).S(" ").N(H732((ToNum(GetI(p_2238, 1)) - (FdLibm.Sin(an_2251) * 2D)))).S("L").N(H732(ToNum(tip_2253.Get(0)))).S(" ").N(H732(ToNum(tip_2253.Get(1)))).S("\" stroke=\"#9a6a3a\" stroke-width=\"1.4\" stroke-linecap=\"round\" opacity=\"").N(H732(f0_2240)).S("\"/>").End());
if (!(NumTruthy(gone_2244))) {
V c0_2265 = default;
V c1_2266 = default;
V c2_2267 = default;
V mix_2268 = default;
V c_2269 = default;
V col_2270 = default;
double k_2271 = 0;
c0_2265 = Arr(((V)(246D)), ((V)(241D)), ((V)(230D)));
c1_2266 = Arr(((V)(224D)), ((V)(162D)), ((V)(74D)));
c2_2267 = Arr(((V)(70D)), ((V)(46D)), ((V)(34D)));
mix_2268 = Fn((V _arrowThis2281, int _argc2272, V x_2278, V y_2279, V u_2280, V _a2277, V[] _rest2273) => {
MC[] _mc2291 = _mc;
return InvokeC(x_2278, "map", ref _mc2291[401], Fn((V _arrowThis2290, int _argc2282, V v_2288, V i_2289, V _a2286, V _a2287, V[] _rest2283) => {
return ((V)(Round(ToNum(Call(lerp_99, V.Undef, v_2288, GetK(y_2279, i_2289), u_2280)))));
}, 2, "", true));
}, 3, "", true);
c_2269 = ((burnt_2242 > 0D) ? Call(mix_2268, V.Undef, Call(mix_2268, V.Undef, c0_2265, c1_2266, ((V)(tst_2241))), c2_2267, ((V)(H1423((burnt_2242 / 0.6))))) : Call(mix_2268, V.Undef, c0_2265, c1_2266, ((V)(tst_2241))));
col_2270 = ((V)(JsStrBuf.Begin().S("rgb(").V(InvokeC(c_2269, "join", ref _mc2292[402], ((V)(",")))).S(")").End()));
k_2271 = ((0.4 + (0.6 * nw_2247)) * 1.8);
h_2254.V(Call(G_100, V.Undef, tip_2253.Get(0), tip_2253.Get(1), ((V)(((an_2251 * 180D) / System.Math.PI))), ((V)(k_2271)), ((V)(JsStrBuf.Begin().S("<rect x=\"-0.6\" y=\"-2.2\" width=\"5.2\" height=\"4.4\" rx=\"1.8\" fill=\"").V(col_2270).S("\" stroke=\"").S(((burnt_2242 > 0.3) ? "#2a1a10" : "#c9a46a")).S("\" stroke-width=\"0.35\"/><ellipse cx=\"1.4\" cy=\"-1\" rx=\"1.4\" ry=\"0.6\" fill=\"#ffffff\" opacity=\"").N(H732((0.6 * (1D - burnt_2242)))).S("\"/>").S(((burnt_2242 > 0.5) ? "<path d=\"M0.4 1.6Q2 0.4 3.8 1.4\" stroke=\"#ff8a2a\" stroke-width=\"0.4\" fill=\"none\" opacity=\"0.7\"/>" : "")).End())), ((V)(f0_2240))));
if ((fire_2243 > 0.02)) {
h_2254.V(Call(G_100, V.Undef, Add(tip_2253.Get(0), ((V)(3D))), ((V)((ToNum(tip_2253.Get(1)) - 6D))), ((V)((FdLibm.Sin((ToNum(tt_2234) / 80D)) * 6D))), ((V)((fire_2243 * (2D + (FdLibm.Sin((ToNum(tt_2234) / 60D)) * 0.15))))), GetC(ICON_45, "fire", ref _ic2255[450])));
}
if (((smk_2246 >= 0D) && (smk_2246 < 1800D))) {
{
double i_2293 = 0;
i_2293 = 0D;
while (true) {
if (!((i_2293 < 3D))) break;
double u_2295 = 0;
u_2295 = H726(((smk_2246 - (i_2293 * 280D)) / 1300D), 0D, 1D);
if (((u_2295 > 0D) && (u_2295 < 1D))) {
h_2254.V(Call(ci_43, V.Undef, ((V)(H732(ToNum(Add(Add(tip_2253.Get(0), ((V)(3D))), ((V)((FdLibm.Sin(((u_2295 * 5D) + i_2293)) * 2.4)))))))), ((V)(H732(((ToNum(tip_2253.Get(1)) - 5D) - (u_2295 * 18D))))), ((V)(H732((2D + (u_2295 * 3.6))))), ((V)(JsStrBuf.Begin().S("rgba(150,150,150,").N(H732((0.55 * (1D - u_2295)))).S(")").End()))));
}
i_2293++;
}
}
}
}
return ((V)(h_2254.Str));
return default;
}, 2, "", true);
return default;
}, 1, "roastProp", false);
bBuild_141 = Fn((V _self2296, int _argc2297, V key_2303, V X_2304, V _a2301, V _a2302, V[] _rest2298) => {
MC[] _mc2337 = _mc;
IC[] _ic2324 = _ic;
V P_2305 = default;
V nm_2306 = default;
V S_2307 = default;
V SB_2308 = default;
V BX_2309 = default;
V sig_2310 = default;
V md_2311 = default;
if (_self2296.IsNullish) _self2296 = GlobalV;
X_2304 = Call(o_10, V.Undef, (GetK(WX_29, key_2303) is var _t2312 && Truthy(_t2312) ? _t2312 : NewObj(0).V), (GetK(PLY_93, key_2303) is var _t2313 && Truthy(_t2313) ? _t2313 : NewObj(0).V), (X_2304 is var _t2314 && Truthy(_t2314) ? _t2314 : NewObj(0).V));
P_2305 = (GetK(PROF_35, key_2303) is var _t2315 && Truthy(_t2315) ? _t2315 : NewObj(0).V);
nm_2306 = Fn((V _arrowThis2323, int _argc2316, V n_2322, V _a2319, V _a2320, V _a2321, V[] _rest2317) => {
return (Truthy(key_2303) ? ((V)(JsStrBuf.Begin().V(n_2322).S("@").V(key_2303).End())) : n_2322);
}, 1, "", true);
S_2307 = NewObj(0).V;
SB_2308 = Call(o_10, V.Undef, SIT0_17, (GetC(P_2305, "pose", ref _ic2324[451]) is var _t2325 && Truthy(_t2325) ? _t2325 : NewObj(0).V));
BX_2309 = (GetK(BED_54, key_2303) is var _t2326 && Truthy(_t2326) ? _t2326 : NewObj(0).V);
sig_2310 = ((GetC(X_2304, "b", ref _ic2324[452]) is var _t2327 && Truthy(_t2327) ? _t2327 : GetC(X_2304, "p", ref _ic2324[453])) is var _t2338 && Truthy(_t2338) ? _t2338 : InvokeC((GetC(P_2305, "f", ref _ic2324[454]) is var _t2336 && Truthy(_t2336) ? _t2336 : Arr()), "find", ref _mc2337[403], Fn((V _arrowThis2335, int _argc2328, V f_2334, V _a2331, V _a2332, V _a2333, V[] _rest2329) => {
return (string.Equals(Typeof(f_2334), "function") ? V.True : V.False);
}, 1, "", true)));
md_2311 = ((V)((Truthy(GetK(LAP_27, key_2303)) ? "lap" : (Truthy(GetK(TWO_26, key_2303)) ? "two" : ""))));
SetC(X_2304, "_dm", md_2311, ref _ic2324[455]);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("sinkwash"))), Call(bHold_101, V.Undef, Call(o_10, V.Undef, SK0_102, (GetC(X_2304, "skp", ref _ic2324[456]) is var _t2339 && Truthy(_t2339) ? _t2339 : NewObj(0).V)), (GetC(X_2304, "skOrd", ref _ic2324[457]) is var _t2340 && Truthy(_t2340) ? _t2340 : Arr(((V)("scrub")), ((V)("rinse")), ((V)("splash")), ((V)("sig")), ((V)("shake")), ((V)("mirror")), ((V)("scrub")), ((V)("dry")))), SKB_103, X_2304, sig_2310, Arr(((V)(400D)), ((V)(600D)), ((V)(500D)), ((V)(700D)))));
{
V st_2341 = default;
st_2341 = Call(bHold_101, V.Undef, Call(o_10, V.Undef, BR0_104, (GetC(X_2304, "brp", ref _ic2324[458]) is var _t2342 && Truthy(_t2342) ? _t2342 : NewObj(0).V)), (GetC(X_2304, "brOrd", ref _ic2324[459]) is var _t2343 && Truthy(_t2343) ? _t2343 : Arr(((V)("brush")), ((V)("side")), ((V)("brush")), ((V)("gargle")), ((V)("spit")), ((V)("grin")), ((V)("sig")))), BRB_105, X_2304, sig_2310, Arr(((V)(300D)), ((V)(500D)), ((V)(400D)), ((V)(600D))));
SetC(st_2341, "prop", Call(brushProp_106, V.Undef, st_2341, (GetC(X_2304, "tb", ref _ic2324[460]) is var _t2344 && Truthy(_t2344) ? _t2344 : ((V)("#5fb8e8")))), ref _ic2324[461]);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("brush"))), st_2341);
}
{
V DN_2345 = default;
V st_2346 = default;
V di_2347 = default;
DN_2345 = Call(o_10, V.Undef, SB_2308, Call(both_13, V.Undef, ((V)(8D)), ((V)((-3D)))), Lit(ref _sh[281], _ln[281], ((V)(22D)), ((V)(22D)), ((V)((ToNum((GetC(SB_2308, "pitch", ref _ic2324[462]) is var _t2348 && Truthy(_t2348) ? _t2348 : ((V)(0D)))) - 0.06))), ((V)(0.5)), ((V)(0.6)), ((V)(0D))), (GetC(X_2304, "dnp", ref _ic2324[463]) is var _t2349 && Truthy(_t2349) ? _t2349 : NewObj(0).V));
st_2346 = Call(bHold_101, V.Undef, DN_2345, (GetC(X_2304, "dnOrd", ref _ic2324[464]) is var _t2350 && Truthy(_t2350) ? _t2350 : (Truthy(md_2311) ? Arr(((V)("bite")), ((V)("chew")), ((V)("bite")), ((V)("crumbs")), ((V)("bite")), ((V)("sig")), ((V)("yum"))) : Arr(((V)("bite")), ((V)("chew")), ((V)("bite")), ((V)("sip")), ((V)("crumbs")), ((V)("bite")), ((V)("lick")), ((V)("sig")), ((V)("yum"))))), DNB_107, X_2304, sig_2310, Arr(((V)(700D)), ((V)(1100D)), ((V)(900D)), ((V)(1300D))));
SetC(st_2346, "prop", Call(dineProp_108, V.Undef, st_2346, (GetC(X_2304, "sn", ref _ic2324[465]) is var _t2351 && Truthy(_t2351) ? _t2351 : ((V)("cookie"))), md_2311), ref _ic2324[466]);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("dine"))), st_2346);
di_2347 = Call(sitdown_20, V.Undef, DN_2345, P_2305);
SetC(di_2347, "next", ((V)("dine")), ref _ic2324[467]);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("dinein"))), di_2347);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("dineout"))), Call(standup_23, V.Undef, DN_2345, P_2305));
}
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("surf"))), Call(bHold_101, V.Undef, Call(o_10, V.Undef, SF0_109, (GetC(X_2304, "sfp", ref _ic2324[468]) is var _t2352 && Truthy(_t2352) ? _t2352 : NewObj(0).V)), (GetC(X_2304, "sfOrd", ref _ic2324[469]) is var _t2353 && Truthy(_t2353) ? _t2353 : Arr(((V)("wobble")), ((V)("carve")), ((V)("bump")), ((V)("hang10")), ((V)("sig")), ((V)("crouch")), ((V)("wipe")))), SFB_110, X_2304, sig_2310, Arr(((V)(500D)), ((V)(800D)), ((V)(600D)), ((V)(900D))), Lit(ref _sh[282], _ln[282], ((V)(0.3)))));
{
V st_2354 = default;
st_2354 = Call(bHold_101, V.Undef, Call(o_10, V.Undef, FS0_111, (GetC(X_2304, "fsp", ref _ic2324[470]) is var _t2355 && Truthy(_t2355) ? _t2355 : NewObj(0).V)), (GetC(X_2304, "fsOrd", ref _ic2324[471]) is var _t2356 && Truthy(_t2356) ? _t2356 : Arr(((V)("cast")), ((V)("look")), ((V)("nibble")), ((V)("hum")), ((V)("nibble")), ((V)("reel")), ((V)("catch")), ((V)("sig")))), FB_112, X_2304, sig_2310, Arr(((V)(600D)), ((V)(900D)), ((V)(700D)), ((V)(1000D))));
SetC(st_2354, "prop", Call(fishProp_113, V.Undef, st_2354, (GetC(X_2304, "fc", ref _ic2324[472]) is var _t2357 && Truthy(_t2357) ? _t2357 : ((V)("fish")))), ref _ic2324[473]);
SetC(st_2354, "catchEnd", GetI((GetI((GetC(GetC(st_2354, "rec", ref _ic2324[474]), "catch", ref _ic2324[475]) is var _t2358 && Truthy(_t2358) ? _t2358 : Arr()), 0) is var _t2359 && Truthy(_t2359) ? _t2359 : Arr(((V)(0D)), GetC(st_2354, "loop", ref _ic2324[476]))), 1), ref _ic2324[477]);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("fishing"))), st_2354);
}
{
V fl_2360 = default;
V sea_2361 = default;
V adj_2362 = default;
V SN_2363 = default;
V a_2364 = default;
V st_2365 = default;
V b_2366 = default;
fl_2360 = (SEqS(GetC(P_2305, "dn", ref _ic2324[478]), "float") ? V.True : V.False);
sea_2361 = ((SEqS(GetC(P_2305, "dn", ref _ic2324[479]), "flop") && SEqN(GetC((GetC(P_2305, "pose", ref _ic2324[480]) is var _t2367 && Truthy(_t2367) ? _t2367 : NewObj(0).V), "sit", ref _ic2324[481]), 0D)) ? V.True : V.False);
adj_2362 = (Truthy(fl_2360) ? Lit(ref _sh[283], _ln[283], ((V)(0D)), ((V)(1.2))) : (Truthy(sea_2361) ? Lit(ref _sh[284], _ln[284], ((V)(0D)), ((V)((-0.1))), ((V)(4D)), ((V)((-1.6)))) : NewObj(0).V));
SN_2363 = Call(o_10, V.Undef, SB_2308, LIE0_40, adj_2362, (GetC(BX_2309, "lp", ref _ic2324[482]) is var _t2368 && Truthy(_t2368) ? _t2368 : NewObj(0).V), (GetC(BX_2309, "np", ref _ic2324[483]) is var _t2369 && Truthy(_t2369) ? _t2369 : NewObj(0).V), Lit(ref _sh[285], _ln[285], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)(1D)), ((V)(0.9)), ((V)(0.3)), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D))), (GetC(X_2304, "snp", ref _ic2324[484]) is var _t2370 && Truthy(_t2370) ? _t2370 : NewObj(0).V));
a_2364 = Call(sunIn_117, V.Undef, SB_2308, SN_2363, P_2305);
SetC(a_2364, "prop", Call(sunProp_116, V.Undef, V.Null), ref _ic2324[485]);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("sunin"))), a_2364);
st_2365 = Call(bHold_101, V.Undef, SN_2363, (GetC(X_2304, "snOrd", ref _ic2324[486]) is var _t2371 && Truthy(_t2371) ? _t2371 : Arr(((V)("sigh")), ((V)("toes")), ((V)("sip")), ((V)("sig")), ((V)("lotion")), ((V)("peek")), ((V)("doze")))), SUNB_114, X_2304, (GetC(X_2304, "ss", ref _ic2324[487]) is var _t2372 && Truthy(_t2372) ? _t2372 : GetC(BX_2309, "s", ref _ic2324[488])), Arr(((V)(1400D)), ((V)(2000D)), ((V)(1700D)), ((V)(2300D))), Lit(ref _sh[286], _ln[286], ((V)(0.6)), (false ? V.True : V.False)));
SetC(st_2365, "prop", Call(sunProp_116, V.Undef, st_2365), ref _ic2324[489]);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("sun"))), st_2365);
b_2366 = Call(sunOut_118, V.Undef, SN_2363, SB_2308, P_2305);
SetC(b_2366, "prop", Call(sunProp_116, V.Undef, V.Null), ref _ic2324[490]);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("sunout"))), b_2366);
}
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("slide"))), Call(slideMove_119, V.Undef, P_2305, X_2304));
{
V TB_2373 = default;
TB_2373 = Call(o_10, V.Undef, TB0_120, (GetC(X_2304, "tbp", ref _ic2324[491]) is var _t2374 && Truthy(_t2374) ? _t2374 : NewObj(0).V));
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("bouncein"))), Call(bounceIn_122, V.Undef, TB_2373, P_2305));
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("bounce"))), Call(bHold_101, V.Undef, TB_2373, (GetC(X_2304, "tbOrd", ref _ic2324[492]) is var _t2375 && Truthy(_t2375) ? _t2375 : Arr(((V)("hop")), ((V)("jumps")), ((V)("star")), ((V)("hop")), ((V)("tuck")), ((V)("seat")), ((V)("hop")), ((V)("spin")), ((V)("sig")), ((V)("jumps")))), TBB_121, X_2304, sig_2310, Arr(((V)(150D)), ((V)(250D)), ((V)(200D))), Lit(ref _sh[287], _ln[287], ((V)(0.2)))));
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("bounceout"))), Call(bounceOut_123, V.Undef, TB_2373, P_2305));
}
{
V DG_2376 = default;
V din_2377 = default;
DG_2376 = Call(o_10, V.Undef, SB_2308, Call(hand_12, V.Undef, ((V)(1D)), ((V)(10D)), ((V)(3D))), Call(hand_12, V.Undef, ((V)((-1D))), ((V)(8D)), ((V)(4D))), Lit(ref _sh[288], _ln[288], ((V)(20D)), ((V)(26D)), ((V)((ToNum((GetC(SB_2308, "pitch", ref _ic2324[493]) is var _t2378 && Truthy(_t2378) ? _t2378 : ((V)(0D)))) - 0.16))), ((V)(0.6)), ((V)(0.7)), ((V)(0.3))), (GetC(X_2304, "dgp", ref _ic2324[494]) is var _t2379 && Truthy(_t2379) ? _t2379 : NewObj(0).V));
din_2377 = Fn((V _arrowThis2387, int _argc2380, V nx_2386, V _a2383, V _a2384, V _a2385, V[] _rest2381) => {
MC[] _mc2390 = _mc;
IC[] _ic2399 = _ic;
V t_2388 = default;
V v_2389 = default;
t_2388 = Call(TL_11, V.Undef, REST_9);
InvokeC(t_2388, "to", ref _mc2390[404], ((V)(200D)), Lit(ref _sh[289], _ln[289], ((V)(0.12)), ((V)(0D)), ((V)(0D))), ((V)("io")));
v_2389 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, DG_2376), "forEach", ref _mc2390[405], Fn((V _arrowThis2398, int _argc2391, V p_2397, V _a2394, V _a2395, V _a2396, V[] _rest2392) => {
return SetK(v_2389, p_2397, GetK(DG_2376, p_2397));
}, 1, "", true));
InvokeC(InvokeC(InvokeC(t_2388, "to", ref _mc2390[406], ((V)(320D)), Call(o_10, V.Undef, v_2389, Lit(ref _sh[292], _ln[292], Add(GetC(DG_2376, "sq", ref _ic2399[497]), ((V)(0.1))))), ((V)("i"))), "to", ref _mc2390[407], ((V)(180D)), Lit(ref _sh[291], _ln[291], ((V)((ToNum(GetC(DG_2376, "sq", ref _ic2399[496])) - 0.02)))), ((V)("o"))), "to", ref _mc2390[408], ((V)(200D)), Lit(ref _sh[290], _ln[290], GetC(DG_2376, "sq", ref _ic2399[495])), ((V)("io")));
return InvokeC(t_2388, "out", ref _mc2390[409], Lit(ref _sh[293], _ln[293], nx_2386, ((V)(200D))));
return default;
}, 1, "", true);
{
V st_2400 = default;
st_2400 = Call(bHold_101, V.Undef, DG_2376, (GetC(X_2304, "dgOrd", ref _ic2324[498]) is var _t2401 && Truthy(_t2401) ? _t2401 : Arr(((V)("scoop")), ((V)("pile")), ((V)("bucket")), ((V)("pat")), ((V)("scoop")), ((V)("bucket")), ((V)("flag")), ((V)("admire")), ((V)("sig")), ((V)("crumble")))), DGB_124, X_2304, sig_2310, Arr(((V)(400D)), ((V)(600D)), ((V)(500D)), ((V)(700D))));
SetC(st_2400, "prop", Call(digProp_130, V.Undef, st_2400), ref _ic2324[499]);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("dig"))), st_2400);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("digin"))), Call(din_2377, V.Undef, ((V)("dig"))));
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("digout"))), Call(standup_23, V.Undef, DG_2376, P_2305));
}
{
V st_2402 = default;
st_2402 = Call(bHold_101, V.Undef, DG_2376, (GetC(X_2304, "blOrd", ref _ic2324[500]) is var _t2403 && Truthy(_t2403) ? _t2403 : Arr(((V)("stack")), ((V)("stack")), ((V)("stack")), ((V)("wobble")), ((V)("stack")), ((V)("stack")), ((V)("topple")), ((V)("giggle")), ((V)("sig")), ((V)("tidy")))), BLB_134, X_2304, sig_2310, Arr(((V)(500D)), ((V)(700D)), ((V)(600D))));
SetC(st_2402, "prop", Call(blocksProp_135, V.Undef, st_2402), ref _ic2324[501]);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("blocks"))), st_2402);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("blocksin"))), Call(din_2377, V.Undef, ((V)("blocks"))));
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("blocksout"))), Call(standup_23, V.Undef, DG_2376, P_2305));
}
}
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("water"))), Call(waterMove_137, V.Undef, X_2304));
{
V RS_2404 = default;
V st_2405 = default;
V ri_2406 = default;
RS_2404 = Call(o_10, V.Undef, SB_2308, Call(hand_12, V.Undef, ((V)(1D)), ((V)(1D)), ((V)((-2D)))), Call(hand_12, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)(3D))), Lit(ref _sh[294], _ln[294], ((V)(42D)), ((V)(16D)), ((V)((ToNum((GetC(SB_2308, "pitch", ref _ic2324[502]) is var _t2407 && Truthy(_t2407) ? _t2407 : ((V)(0D)))) - 0.02))), ((V)(0.2)), ((V)(0.5)), ((V)(0.7)), ((V)(0D))), (GetC(X_2304, "rsp", ref _ic2324[503]) is var _t2408 && Truthy(_t2408) ? _t2408 : NewObj(0).V));
st_2405 = Call(bHold_101, V.Undef, RS_2404, (GetC(X_2304, "rsOrd", ref _ic2324[504]) is var _t2409 && Truthy(_t2409) ? _t2409 : Arr(((V)("hold")), ((V)("turn")), ((V)("hold")), ((V)("eat")), ((V)("new")), ((V)("hold")), ((V)("turn")), ((V)("fire")), ((V)("blow")), ((V)("eat")), ((V)("new")), ((V)("sig")))), RSB_138, X_2304, sig_2310, Arr(((V)(600D)), ((V)(900D)), ((V)(700D)), ((V)(1000D))));
SetC(st_2405, "prop", Call(roastProp_139, V.Undef, st_2405), ref _ic2324[505]);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("roast"))), st_2405);
ri_2406 = Call(sitdown_20, V.Undef, RS_2404, P_2305);
SetC(ri_2406, "next", ((V)("roast")), ref _ic2324[506]);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("roastin"))), ri_2406);
SetK(S_2307, Call(nm_2306, V.Undef, ((V)("roastout"))), Call(standup_23, V.Undef, RS_2404, P_2305));
}
InvokeC(R_8, "add", ref _mc2337[410], S_2307);
SetC(R_8, "HS", Object_assign((GetC(R_8, "HS", ref _ic2324[507]) is var _t2410 && Truthy(_t2410) ? _t2410 : NewObj(0).V), S_2307), ref _ic2324[508]);
if (Truthy(key_2303)) {
SetK(BB_140, key_2303, X_2304);
}
return default;
}, 2, "bBuild", false);
R_8 = GetC(GV("window", ref _ic2411[509]), "RiveRig", ref _ic2411[510]);
if (((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "REST", ref _ic2411[511])))) || !(Truthy(GetC(R_8, "movesV", ref _ic2411[512]))))) {
Call(GV("setTimeout", ref _ic2411[513]), V.Undef, boot_2412.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(R_8, "houseV", ref _ic2411[514]))) {
return default;
}
SetC(R_8, "houseV", ((V)(1D)), ref _ic2411[515]);
REST_9 = GetC(R_8, "REST", ref _ic2411[516]);
o_10 = Fn((V _arrowThis2420, int _argc2413, V _a2415, V _a2416, V _a2417, V _a2418, V[] _rest2414) => {
IC[] _ic2421 = _ic;
V a_2419 = default;
a_2419 = RestArgs(0, _argc2413, _a2415, _a2416, _a2417, _a2418, _rest2414);
return InvokeSpread(GV("Object", ref _ic2421[517]), "assign", new ArrBuilder().Add(NewObj(0).V).Spread(a_2419).V);
}, 1, "", true);
hand_12 = Fn((V _arrowThis2431, int _argc2422, V s_2428, V inX_2429, V y_2430, V _a2427, V[] _rest2423) => {
return (LtN(s_2428, 0D) ? Lit(ref _sh[295], _ln[295], inX_2429, y_2430) : Lit(ref _sh[296], _ln[296], ((V)((-ToNum(inX_2429)))), y_2430));
}, 3, "", true);
both_13 = Fn((V _arrowThis2440, int _argc2432, V inX_2438, V y_2439, V _a2436, V _a2437, V[] _rest2433) => {
return Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), inX_2438, y_2439), Call(hand_12, V.Undef, ((V)(1D)), inX_2438, y_2439));
}, 2, "", true);
SIDE_14 = Fn((V _arrowThis2448, int _argc2441, V s_2447, V _a2444, V _a2445, V _a2446, V[] _rest2442) => {
return (LtN(s_2447, 0D) ? Lit(ref _sh[297], _ln[297], ((V)("armL")), ((V)("hLx")), ((V)("hLy")), ((V)("earL")), ((V)("footL")), ((V)("winkL"))) : Lit(ref _sh[298], _ln[298], ((V)("armR")), ((V)("hRx")), ((V)("hRy")), ((V)("earR")), ((V)("footR")), ((V)("winkR"))));
}, 1, "", true);
keysOf_15 = Fn((V _arrowThis2456, int _argc2449, V v_2455, V _a2452, V _a2453, V _a2454, V[] _rest2450) => {
return Object_keys(v_2455);
}, 1, "", true);
BEAT_16 = NewObj(17).Put("swing", Fn((V _self2457, int _argc2458, V t_2464, V _a2461, V _a2462, V _a2463, V[] _rest2459) => {
MC[] _mc2469 = _mc;
IC[] _ic2467 = _ic;
V B_2465 = default;
V a_2466 = default;
if (_self2457.IsNullish) _self2457 = GlobalV;
B_2465 = GetC(t_2464, "B", ref _ic2467[518]);
a_2466 = (GetC(B_2465, "footL", ref _ic2467[519]) is var _t2468 && Truthy(_t2468) ? _t2468 : ((V)(0D)));
Invoke(t_2464, "osc", ((V)(2600D)), ((V)(4D)), Lit(ref _sh[299], _ln[299], Add(a_2466, ((V)(1.8))), ((V)((ToNum(a_2466) - 0.6))), ((V)(0.5))), Lit(ref _sh[300], _ln[300], ((V)((ToNum(a_2466) - 0.6))), Add(a_2466, ((V)(1.8))), ((V)((-0.5)))), ((V)("s")));
return InvokeC(t_2464, "back", ref _mc2469[411], ((V)(380D)), Arr(((V)("footL")), ((V)("footR")), ((V)("lean"))));
return default;
}, 1, "swing", false)).Put("look", Fn((V _self2470, int _argc2471, V t_2477, V _a2474, V _a2475, V _a2476, V[] _rest2472) => {
MC[] _mc2478 = _mc;
if (_self2470.IsNullish) _self2470 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2477, "e", ref _mc2478[412], ((V)("blink"))), "to", ref _mc2478[413], ((V)(420D)), Lit(ref _sh[302], _ln[302], ((V)((-0.9))), ((V)((-0.22))), ((V)((-4D)))), ((V)("io"))), "wait", ref _mc2478[414], ((V)(1000D))), "to", ref _mc2478[415], ((V)(560D)), Lit(ref _sh[301], _ln[301], ((V)(0.9)), ((V)(0.22)), ((V)(4D))), ((V)("io"))), "wait", ref _mc2478[416], ((V)(1000D)));
return InvokeC(t_2477, "back", ref _mc2478[417], ((V)(480D)), Arr(((V)("lx")), ((V)("turn")), ((V)("htilt"))));
return default;
}, 1, "look", false)).Put("pat", Fn((V _self2479, int _argc2480, V t_2486, V s_2487, V _a2484, V _a2485, V[] _rest2481) => {
MC[] _mc2492 = _mc;
IC[] _ic2491 = _ic;
V K_2488 = default;
V B_2489 = default;
if (_self2479.IsNullish) _self2479 = GlobalV;
s_2487 = (s_2487 is var _t2490 && Truthy(_t2490) ? _t2490 : ((V)(1D)));
K_2488 = Call(SIDE_14, V.Undef, s_2487);
B_2489 = GetC(t_2486, "B", ref _ic2491[520]);
InvokeC(t_2486, "to", ref _mc2492[418], ((V)(380D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, s_2487, ((V)((-11D))), ((V)(9D))), NewObj(4).PutK(GetC(K_2488, "arm", ref _ic2491[521]), ((V)(18D))).Put("turn", ((V)((ToNum(s_2487) * 0.12)))).Put("lx", ((V)((ToNum(s_2487) * 0.6)))).Put("ly", ((V)(0.4))).V), ((V)("io")));
Invoke(t_2486, "osc", ((V)(1200D)), ((V)(3D)), NewObj(2).PutK(GetC(K_2488, "hy", ref _ic2491[522]), ((V)(11D))).Put("sq", Add((GetC(B_2489, "sq", ref _ic2491[523]) is var _t2493 && Truthy(_t2493) ? _t2493 : ((V)(0D))), ((V)(0.012)))).V, NewObj(2).PutK(GetC(K_2488, "hy", ref _ic2491[524]), ((V)(7D))).Put("sq", (GetC(B_2489, "sq", ref _ic2491[525]) is var _t2494 && Truthy(_t2494) ? _t2494 : ((V)(0D)))).V, ((V)("o")));
return InvokeC(t_2486, "back", ref _mc2492[419], ((V)(420D)), Arr(GetC(K_2488, "hx", ref _ic2491[526]), GetC(K_2488, "hy", ref _ic2491[527]), GetC(K_2488, "arm", ref _ic2491[528]), ((V)("turn")), ((V)("lx")), ((V)("ly")), ((V)("sq"))));
return default;
}, 2, "pat", false)).Put("yawn", Fn((V _self2495, int _argc2496, V t_2502, V _a2499, V _a2500, V _a2501, V[] _rest2497) => {
MC[] _mc2513 = _mc;
IC[] _ic2504 = _ic;
V B_2503 = default;
if (_self2495.IsNullish) _self2495 = GlobalV;
B_2503 = GetC(t_2502, "B", ref _ic2504[529]);
InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_2502, "to", ref _mc2513[420], ((V)(320D)), Lit(ref _sh[307], _ln[307], Add((GetC(B_2503, "sq", ref _ic2504[537]) is var _t2512 && Truthy(_t2512) ? _t2512 : ((V)(0D))), ((V)(0.03))), ((V)(0.35)))), "to", ref _mc2513[421], ((V)(620D)), Lit(ref _sh[306], _ln[306], ((V)((ToNum((GetC(B_2503, "sq", ref _ic2504[536]) is var _t2511 && Truthy(_t2511) ? _t2511 : ((V)(0D)))) - 0.06))), ((V)(0.4)), ((V)(0.9)), ((V)(0.8)), ((V)(0.85)), ((V)(120D)), ((V)(120D)), ((V)((-3D))), ((V)((-3D))), ((V)(0.2))), ((V)("io"))), "osc", ((V)(700D)), ((V)(2D)), Lit(ref _sh[304], _ln[304], ((V)(1.4))), Lit(ref _sh[305], _ln[305], ((V)((-1.4)))), ((V)("s"))), "to", ref _mc2513[422], ((V)(520D)), Lit(ref _sh[303], _ln[303], (GetC(B_2503, "sq", ref _ic2504[530]) is var _t2505 && Truthy(_t2505) ? _t2505 : ((V)(0D))), (GetC(B_2503, "pitch", ref _ic2504[531]) is var _t2506 && Truthy(_t2506) ? _t2506 : ((V)(0D))), ((V)(0D)), ((V)(1D)), ((V)(0.3)), (GetC(B_2503, "armL", ref _ic2504[532]) is var _t2507 && Truthy(_t2507) ? _t2507 : ((V)(0D))), (GetC(B_2503, "armR", ref _ic2504[533]) is var _t2508 && Truthy(_t2508) ? _t2508 : ((V)(0D))), (GetC(B_2503, "hLy", ref _ic2504[534]) is var _t2509 && Truthy(_t2509) ? _t2509 : ((V)(0D))), (GetC(B_2503, "hRy", ref _ic2504[535]) is var _t2510 && Truthy(_t2510) ? _t2510 : ((V)(0D))), ((V)(0D)), ((V)(0D))), ((V)("io"))), "e", ref _mc2513[423], ((V)("blink2")));
return InvokeC(t_2502, "back", ref _mc2513[424], ((V)(300D)), Arr(((V)("close"))));
return default;
}, 1, "yawn", false)).Put("kick", Fn((V _self2514, int _argc2515, V t_2521, V _a2518, V _a2519, V _a2520, V[] _rest2516) => {
MC[] _mc2527 = _mc;
IC[] _ic2523 = _ic;
V a_2522 = default;
if (_self2514.IsNullish) _self2514 = GlobalV;
a_2522 = (GetC(GetC(t_2521, "B", ref _ic2523[538]), "footL", ref _ic2523[539]) is var _t2524 && Truthy(_t2524) ? _t2524 : ((V)(0D)));
Invoke(InvokeC(t_2521, "to", ref _mc2527[425], ((V)(200D)), Lit(ref _sh[310], _ln[310], ((V)(0.8)), ((V)(1D)))), "osc", ((V)(1100D)), ((V)(3D)), Lit(ref _sh[308], _ln[308], Add(a_2522, ((V)(3D))), Add(a_2522, ((V)(3D))), ((V)((ToNum((GetC(GetC(t_2521, "B", ref _ic2523[540]), "sq", ref _ic2523[541]) is var _t2525 && Truthy(_t2525) ? _t2525 : ((V)(0D)))) - 0.02)))), Lit(ref _sh[309], _ln[309], a_2522, a_2522, (GetC(GetC(t_2521, "B", ref _ic2523[542]), "sq", ref _ic2523[543]) is var _t2526 && Truthy(_t2526) ? _t2526 : ((V)(0D)))), ((V)("o")));
return InvokeC(t_2521, "back", ref _mc2527[426], ((V)(360D)), Arr(((V)("hap")), ((V)("smile")), ((V)("footL")), ((V)("footR")), ((V)("sq"))));
return default;
}, 1, "kick", false)).Put("wiggle", Fn((V _self2528, int _argc2529, V t_2535, V _a2532, V _a2533, V _a2534, V[] _rest2530) => {
MC[] _mc2536 = _mc;
if (_self2528.IsNullish) _self2528 = GlobalV;
Invoke(InvokeC(t_2535, "to", ref _mc2536[427], ((V)(200D)), Lit(ref _sh[313], _ln[313], ((V)(0.6)), ((V)(0.8)))), "osc", ((V)(1500D)), ((V)(3D)), Lit(ref _sh[311], _ln[311], ((V)(1.2)), ((V)(2.4))), Lit(ref _sh[312], _ln[312], ((V)((-1.2))), ((V)((-2.4)))), ((V)("s")));
return InvokeC(t_2535, "back", ref _mc2536[428], ((V)(360D)), Arr(((V)("x")), ((V)("tilt")), ((V)("hap")), ((V)("smile"))));
return default;
}, 1, "wiggle", false)).Put("hum", Fn((V _self2537, int _argc2538, V t_2544, V _a2541, V _a2542, V _a2543, V[] _rest2539) => {
MC[] _mc2545 = _mc;
if (_self2537.IsNullish) _self2537 = GlobalV;
InvokeC(Invoke(InvokeC(InvokeC(t_2544, "to", ref _mc2545[429], ((V)(260D)), Lit(ref _sh[316], _ln[316], ((V)(0.9)), ((V)(0.5)), ((V)(0.5)))), "fx", ref _mc2545[430], ((V)("note")), ((V)("head"))), "osc", ((V)(2400D)), ((V)(4D)), Lit(ref _sh[314], _ln[314], ((V)(6D)), ((V)(0.6))), Lit(ref _sh[315], _ln[315], ((V)((-6D))), ((V)((-0.6)))), ((V)("s"))), "fx", ref _mc2545[431], ((V)("note")), ((V)("head")));
return InvokeC(t_2544, "back", ref _mc2545[432], ((V)(400D)), Arr(((V)("smile")), ((V)("close")), ((V)("hap")), ((V)("htilt")), ((V)("lean"))));
return default;
}, 1, "hum", false)).Put("ears", Fn((V _self2546, int _argc2547, V t_2553, V _a2550, V _a2551, V _a2552, V[] _rest2548) => {
MC[] _mc2554 = _mc;
if (_self2546.IsNullish) _self2546 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2553, "to", ref _mc2554[433], ((V)(90D)), Lit(ref _sh[321], _ln[321], ((V)((-10D)))), ((V)("o"))), "to", ref _mc2554[434], ((V)(160D)), Lit(ref _sh[320], _ln[320], ((V)(4D)))), "to", ref _mc2554[435], ((V)(140D)), Lit(ref _sh[319], _ln[319], ((V)(0D)))), "wait", ref _mc2554[436], ((V)(500D))), "to", ref _mc2554[437], ((V)(90D)), Lit(ref _sh[318], _ln[318], ((V)((-10D)))), ((V)("o"))), "to", ref _mc2554[438], ((V)(160D)), Lit(ref _sh[317], _ln[317], ((V)(4D))));
return InvokeC(t_2553, "back", ref _mc2554[439], ((V)(160D)), Arr(((V)("earL")), ((V)("earR"))));
return default;
}, 1, "ears", false)).Put("wag", Fn((V _self2555, int _argc2556, V t_2562, V _a2559, V _a2560, V _a2561, V[] _rest2557) => {
MC[] _mc2563 = _mc;
if (_self2555.IsNullish) _self2555 = GlobalV;
Invoke(InvokeC(t_2562, "to", ref _mc2563[440], ((V)(200D)), Lit(ref _sh[324], _ln[324], ((V)(0.5)), ((V)(0.7)))), "osc", ((V)(1800D)), ((V)(5D)), Lit(ref _sh[322], _ln[322], ((V)(20D))), Lit(ref _sh[323], _ln[323], ((V)((-20D)))), ((V)("io")));
return InvokeC(t_2562, "back", ref _mc2563[441], ((V)(300D)), Arr(((V)("wag")), ((V)("hap")), ((V)("smile"))));
return default;
}, 1, "wag", false)).Put("giggle", Fn((V _self2564, int _argc2565, V t_2571, V s_2572, V _a2569, V _a2570, V[] _rest2566) => {
MC[] _mc2578 = _mc;
IC[] _ic2575 = _ic;
V K_2573 = default;
if (_self2564.IsNullish) _self2564 = GlobalV;
s_2572 = (s_2572 is var _t2574 && Truthy(_t2574) ? _t2574 : ((V)(1D)));
K_2573 = Call(SIDE_14, V.Undef, s_2572);
Invoke(InvokeC(t_2571, "to", ref _mc2578[442], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, s_2572, ((V)(9D)), ((V)((-12D)))), NewObj(6).PutK(GetC(K_2573, "arm", ref _ic2575[548]), ((V)(30D))).Put("blush", ((V)(0.8))).Put("hap", ((V)(1D))).Put("sqz", ((V)(0.6))).Put("smile", ((V)(1D))).Put("htilt", ((V)((ToNum(s_2572) * 4D)))).V), ((V)("io"))), "osc", ((V)(900D)), ((V)(4D)), Lit(ref _sh[325], _ln[325], Add((GetC(GetC(t_2571, "B", ref _ic2575[544]), "sq", ref _ic2575[545]) is var _t2576 && Truthy(_t2576) ? _t2576 : ((V)(0D))), ((V)(0.025)))), Lit(ref _sh[326], _ln[326], (GetC(GetC(t_2571, "B", ref _ic2575[546]), "sq", ref _ic2575[547]) is var _t2577 && Truthy(_t2577) ? _t2577 : ((V)(0D)))), ((V)("o")));
return InvokeC(t_2571, "back", ref _mc2578[443], ((V)(420D)), Arr(GetC(K_2573, "hx", ref _ic2575[549]), GetC(K_2573, "hy", ref _ic2575[550]), GetC(K_2573, "arm", ref _ic2575[551]), ((V)("blush")), ((V)("hap")), ((V)("sqz")), ((V)("smile")), ((V)("htilt")), ((V)("sq"))));
return default;
}, 2, "giggle", false)).Put("bounce", Fn((V _self2579, int _argc2580, V t_2586, V _a2583, V _a2584, V _a2585, V[] _rest2581) => {
MC[] _mc2592 = _mc;
IC[] _ic2589 = _ic;
V L_2587 = default;
V Q_2588 = default;
if (_self2579.IsNullish) _self2579 = GlobalV;
L_2587 = (GetC(GetC(t_2586, "B", ref _ic2589[552]), "lift", ref _ic2589[553]) is var _t2590 && Truthy(_t2590) ? _t2590 : ((V)(0D)));
Q_2588 = (GetC(GetC(t_2586, "B", ref _ic2589[554]), "sq", ref _ic2589[555]) is var _t2591 && Truthy(_t2591) ? _t2591 : ((V)(0D)));
InvokeC(t_2586, "to", ref _mc2592[444], ((V)(180D)), Lit(ref _sh[327], _ln[327], ((V)(0.8)), ((V)(1D)), ((V)(0.3))));
{
double i_2593 = 0;
i_2593 = 0D;
while (true) {
if (!((i_2593 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_2586, "to", ref _mc2592[445], ((V)(130D)), Lit(ref _sh[330], _ln[330], Add(Q_2588, ((V)(0.08))), L_2587), ((V)("i"))), "to", ref _mc2592[446], ((V)(200D)), Lit(ref _sh[329], _ln[329], ((V)((ToNum(Q_2588) - 0.05))), Add(L_2587, ((V)(2.6)))), ((V)("o"))), "to", ref _mc2592[447], ((V)(170D)), Lit(ref _sh[328], _ln[328], Q_2588, L_2587), ((V)("i")));
i_2593++;
}
}
return InvokeC(t_2586, "back", ref _mc2592[448], ((V)(300D)), Arr(((V)("hap")), ((V)("smile")), ((V)("open")), ((V)("sq")), ((V)("lift"))));
return default;
}, 1, "bounce", false)).Put("wave", Fn((V _self2595, int _argc2596, V t_2602, V s_2603, V _a2600, V _a2601, V[] _rest2597) => {
MC[] _mc2607 = _mc;
IC[] _ic2606 = _ic;
V K_2604 = default;
if (_self2595.IsNullish) _self2595 = GlobalV;
s_2603 = (s_2603 is var _t2605 && Truthy(_t2605) ? _t2605 : ((V)(1D)));
K_2604 = Call(SIDE_14, V.Undef, s_2603);
Invoke(InvokeC(t_2602, "to", ref _mc2607[449], ((V)(380D)), NewObj(6).PutK(GetC(K_2604, "arm", ref _ic2606[558]), ((V)(145D))).PutK(GetC(K_2604, "hy", ref _ic2606[559]), ((V)((-3D)))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).Put("htilt", ((V)((ToNum(s_2603) * 4D)))).V, ((V)("o"))), "osc", ((V)(1400D)), ((V)(3D)), NewObj(1).PutK(GetC(K_2604, "arm", ref _ic2606[556]), ((V)(118D))).V, NewObj(1).PutK(GetC(K_2604, "arm", ref _ic2606[557]), ((V)(160D))).V, ((V)("io")));
return InvokeC(t_2602, "back", ref _mc2607[450], ((V)(420D)), Arr(GetC(K_2604, "arm", ref _ic2606[560]), GetC(K_2604, "hy", ref _ic2606[561]), ((V)("hap")), ((V)("smile")), ((V)("open")), ((V)("htilt"))));
return default;
}, 2, "wave", false)).Put("nod", Fn((V _self2608, int _argc2609, V t_2615, V _a2612, V _a2613, V _a2614, V[] _rest2610) => {
MC[] _mc2616 = _mc;
if (_self2608.IsNullish) _self2608 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_2615, "to", ref _mc2616[451], ((V)(600D)), Lit(ref _sh[332], _ln[332], ((V)(0.75)), ((V)((-0.18)))), ((V)("io"))), "wait", ref _mc2616[452], ((V)(500D))), "to", ref _mc2616[453], ((V)(140D)), Lit(ref _sh[331], _ln[331], ((V)(0.05)), ((V)(0D)), ((V)(0.5))), ((V)("o"))), "e", ref _mc2616[454], ((V)("blink2")));
return InvokeC(t_2615, "back", ref _mc2616[455], ((V)(380D)), Arr(((V)("close")), ((V)("pitch")), ((V)("wide"))));
return default;
}, 1, "nod", false)).Put("stretch", Fn((V _self2617, int _argc2618, V t_2624, V _a2621, V _a2622, V _a2623, V[] _rest2619) => {
MC[] _mc2630 = _mc;
IC[] _ic2626 = _ic;
V B_2625 = default;
if (_self2617.IsNullish) _self2617 = GlobalV;
B_2625 = GetC(t_2624, "B", ref _ic2626[562]);
Invoke(InvokeC(InvokeC(t_2624, "to", ref _mc2630[456], ((V)(700D)), Lit(ref _sh[335], _ln[335], ((V)(165D)), ((V)(165D)), ((V)((-5D))), ((V)((-5D))), ((V)((ToNum((GetC(B_2625, "sq", ref _ic2626[563]) is var _t2627 && Truthy(_t2627) ? _t2627 : ((V)(0D)))) - 0.09))), ((V)(0.9)), ((V)(0.45)), ((V)(0.35)), Add((GetC(B_2625, "footL", ref _ic2626[564]) is var _t2628 && Truthy(_t2628) ? _t2628 : ((V)(0D))), ((V)(2D))), Add((GetC(B_2625, "footR", ref _ic2626[565]) is var _t2629 && Truthy(_t2629) ? _t2629 : ((V)(0D))), ((V)(2D)))), ((V)("io"))), "wait", ref _mc2630[457], ((V)(500D))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[333], _ln[333], ((V)(1.2))), Lit(ref _sh[334], _ln[334], ((V)((-1.2)))), ((V)("s")));
return InvokeC(t_2624, "back", ref _mc2630[458], ((V)(650D)), Arr(((V)("armL")), ((V)("armR")), ((V)("hLy")), ((V)("hRy")), ((V)("sq")), ((V)("close")), ((V)("open")), ((V)("pitch")), ((V)("footL")), ((V)("footR")), ((V)("tilt"))));
return default;
}, 1, "stretch", false)).Put("sigh", Fn((V _self2631, int _argc2632, V t_2638, V _a2635, V _a2636, V _a2637, V[] _rest2633) => {
MC[] _mc2645 = _mc;
IC[] _ic2640 = _ic;
V B_2639 = default;
if (_self2631.IsNullish) _self2631 = GlobalV;
B_2639 = GetC(t_2638, "B", ref _ic2640[566]);
InvokeC(InvokeC(InvokeC(t_2638, "to", ref _mc2645[459], ((V)(900D)), Lit(ref _sh[337], _ln[337], ((V)((ToNum((GetC(B_2639, "sq", ref _ic2640[569]) is var _t2643 && Truthy(_t2643) ? _t2643 : ((V)(0D)))) - 0.05))), Add((GetC(B_2639, "lift", ref _ic2640[570]) is var _t2644 && Truthy(_t2644) ? _t2644 : ((V)(0D))), ((V)(0.8))), ((V)(0.6)), ((V)(0.2))), ((V)("s"))), "to", ref _mc2645[460], ((V)(1300D)), Lit(ref _sh[336], _ln[336], Add((GetC(B_2639, "sq", ref _ic2640[567]) is var _t2641 && Truthy(_t2641) ? _t2641 : ((V)(0D))), ((V)(0.07))), (GetC(B_2639, "lift", ref _ic2640[568]) is var _t2642 && Truthy(_t2642) ? _t2642 : ((V)(0D))), ((V)(0.8)), ((V)(0.1)), ((V)(0.9))), ((V)("s"))), "wait", ref _mc2645[461], ((V)(400D)));
return InvokeC(t_2638, "back", ref _mc2645[462], ((V)(700D)), Arr(((V)("sq")), ((V)("lift")), ((V)("close")), ((V)("open")), ((V)("smile"))));
return default;
}, 1, "sigh", false)).Put("doze", Fn((V _self2646, int _argc2647, V t_2653, V _a2650, V _a2651, V _a2652, V[] _rest2648) => {
MC[] _mc2659 = _mc;
IC[] _ic2654 = _ic;
if (_self2646.IsNullish) _self2646 = GlobalV;
InvokeC(InvokeC(Invoke(InvokeC(t_2653, "to", ref _mc2659[463], ((V)(900D)), Lit(ref _sh[341], _ln[341], ((V)(1D)), ((V)((ToNum((GetC(GetC(t_2653, "B", ref _ic2654[577]), "pitch", ref _ic2654[578]) is var _t2658 && Truthy(_t2658) ? _t2658 : ((V)(0D)))) - 0.2))), ((V)(5D))), ((V)("s"))), "osc", ((V)(2400D)), ((V)(2D)), Lit(ref _sh[339], _ln[339], ((V)((ToNum((GetC(GetC(t_2653, "B", ref _ic2654[573]), "pitch", ref _ic2654[574]) is var _t2656 && Truthy(_t2656) ? _t2656 : ((V)(0D)))) - 0.3)))), Lit(ref _sh[340], _ln[340], ((V)((ToNum((GetC(GetC(t_2653, "B", ref _ic2654[575]), "pitch", ref _ic2654[576]) is var _t2657 && Truthy(_t2657) ? _t2657 : ((V)(0D)))) - 0.16)))), ((V)("s"))), "to", ref _mc2659[464], ((V)(160D)), Lit(ref _sh[338], _ln[338], ((V)(0D)), ((V)(0.6)), (GetC(GetC(t_2653, "B", ref _ic2654[571]), "pitch", ref _ic2654[572]) is var _t2655 && Truthy(_t2655) ? _t2655 : ((V)(0D))), ((V)(0D))), ((V)("o"))), "e", ref _mc2659[465], ((V)("blink2")));
return InvokeC(t_2653, "back", ref _mc2659[466], ((V)(420D)), Arr(((V)("close")), ((V)("pitch")), ((V)("htilt")), ((V)("wide"))));
return default;
}, 1, "doze", false)).Put("belly", Fn((V _self2660, int _argc2661, V t_2667, V s_2668, V _a2665, V _a2666, V[] _rest2662) => {
MC[] _mc2672 = _mc;
IC[] _ic2671 = _ic;
V K_2669 = default;
if (_self2660.IsNullish) _self2660 = GlobalV;
s_2668 = (s_2668 is var _t2670 && Truthy(_t2670) ? _t2670 : ((V)((-1D))));
K_2669 = Call(SIDE_14, V.Undef, s_2668);
InvokeC(Invoke(InvokeC(t_2667, "to", ref _mc2672[467], ((V)(420D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, s_2668, ((V)(6D)), ((V)(6D))), NewObj(1).PutK(GetC(K_2669, "arm", ref _ic2671[581]), ((V)(10D))).V), ((V)("io"))), "osc", ((V)(1200D)), ((V)(3D)), NewObj(1).PutK(GetC(K_2669, "hy", ref _ic2671[579]), ((V)(8D))).V, NewObj(1).PutK(GetC(K_2669, "hy", ref _ic2671[580]), ((V)(5D))).V, ((V)("o"))), "to", ref _mc2672[468], ((V)(200D)), Lit(ref _sh[342], _ln[342], ((V)(1D)), ((V)(0.6))));
return InvokeC(t_2667, "back", ref _mc2672[469], ((V)(460D)), Arr(GetC(K_2669, "hx", ref _ic2671[582]), GetC(K_2669, "hy", ref _ic2671[583]), GetC(K_2669, "arm", ref _ic2671[584]), ((V)("smile")), ((V)("hap"))));
return default;
}, 2, "belly", false)).V;
SIT0_17 = Call(o_10, V.Undef, Lit(ref _sh[343], _ln[343], ((V)(1D)), ((V)(0.1)), ((V)((-2.6))), ((V)(0.06))), Call(both_13, V.Undef, ((V)(6D)), ((V)(3D))));
LNG0_18 = Call(o_10, V.Undef, Lit(ref _sh[344], _ln[344], ((V)(1D)), ((V)(0.14)), ((V)((-3.6))), ((V)(0.3)), ((V)(0.5)), ((V)(0.9)), ((V)(0.25)), ((V)(34D)), ((V)(34D)), ((V)(2D)), ((V)(0.3)), ((V)((-3.5))), ((V)(6D)), ((V)((-0.7)))), Call(both_13, V.Undef, ((V)((-2D))), ((V)((-1D)))));
ss_25 = Fn((V _arrowThis2679, int _argc2673, V x_1424, V _a2676, V _a2677, V _a2678, V[] _rest2674) => {
return ((V)((LeN(x_1424, 0D) ? 0D : (GeN(x_1424, 1D) ? 1D : ((ToNum(x_1424) * ToNum(x_1424)) * (3D - (2D * ToNum(x_1424))))))));
}, 1, "", true);
TWO_26 = Lit(ref _sh[345], _ln[345], ((V)(1D)), ((V)(1D)), ((V)(1D)));
LAP_27 = Lit(ref _sh[346], _ln[346], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)));
RIGID_28 = Lit(ref _sh[347], _ln[347], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)));
WX_29 = NewObj(78).Put("mittens", Lit(ref _sh[350], _ln[350], Lit(ref _sh[348], _ln[348], ((V)(0.5))), Lit(ref _sh[349], _ln[349], ((V)(0.7))))).Put("biscuit", Lit(ref _sh[355], _ln[355], Lit(ref _sh[351], _ln[351], ((V)(26D))), Lit(ref _sh[352], _ln[352], ((V)((-26D)))), Lit(ref _sh[353], _ln[353], ((V)((-14D))), ((V)((-14D)))), Lit(ref _sh[354], _ln[354], ((V)(18D))))).Put("prickle", Lit(ref _sh[357], _ln[357], Lit(ref _sh[356], _ln[356], ((V)(1D)), ((V)(0.24)), ((V)(1D)), ((V)((-10D))), ((V)((-10D))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))))).Put("nibbles", Lit(ref _sh[360], _ln[360], Lit(ref _sh[358], _ln[358], ((V)(0.8))), Lit(ref _sh[359], _ln[359], ((V)(1D))))).Put("quill", Lit(ref _sh[362], _ln[362], Lit(ref _sh[361], _ln[361], ((V)(1D))))).Put("poppy", Lit(ref _sh[364], _ln[364], Lit(ref _sh[363], _ln[363], ((V)((-16D))), ((V)((-16D)))))).Put("duchess", Lit(ref _sh[367], _ln[367], Lit(ref _sh[365], _ln[365], ((V)(0.3)), ((V)(0.5)), ((V)(0.25))), Lit(ref _sh[366], _ln[366], ((V)(0D))))).Put("mamapaws", Lit(ref _sh[370], _ln[370], Lit(ref _sh[368], _ln[368], ((V)(0.7))), Lit(ref _sh[369], _ln[369], ((V)(12D))))).Put("nimbo", Lit(ref _sh[372], _ln[372], Arr(((V)("drop")), ((V)("body")), ((V)(4D))), Lit(ref _sh[371], _ln[371], ((V)(0.24))))).Put("lumi", Lit(ref _sh[373], _ln[373], Arr(((V)("spark")), ((V)("head")), ((V)(5D))))).Put("bubbly", Lit(ref _sh[374], _ln[374], Arr(((V)("spark")), ((V)("body")), ((V)(4D))))).Put("twinkle", Lit(ref _sh[375], _ln[375], Arr(((V)("spark")), ((V)("body")), ((V)(6D))))).Put("zappi", Lit(ref _sh[378], _ln[378], Lit(ref _sh[376], _ln[376], ((V)(1D))), Lit(ref _sh[377], _ln[377], ((V)(0.7))), Arr(((V)("spark")), ((V)("body")), ((V)(6D))))).Put("plip", Lit(ref _sh[379], _ln[379], Arr(((V)("drop")), ((V)("head")), ((V)(2D))))).Put("breeze", Lit(ref _sh[381], _ln[381], Lit(ref _sh[380], _ln[380], ((V)(0.6))), Arr(((V)("gust")), ((V)("head"))))).Put("dusty", Lit(ref _sh[382], _ln[382], Arr(((V)("dust")), ((V)("body")), ((V)(4D))))).Put("aurora", Lit(ref _sh[384], _ln[384], Lit(ref _sh[383], _ln[383], ((V)(1D))), Arr(((V)("drop")), ((V)("head")), ((V)(4D))))).Put("mallow", Lit(ref _sh[386], _ln[386], Lit(ref _sh[385], _ln[385], ((V)(0.26))))).Put("bao", Lit(ref _sh[387], _ln[387], Arr(((V)("steam")), ((V)("head"))))).Put("dunkie", Lit(ref _sh[388], _ln[388], Arr(((V)("sprinkle")), ((V)("head"))))).Put("frybo", Lit(ref _sh[391], _ln[391], Lit(ref _sh[389], _ln[389], ((V)(1D))), Lit(ref _sh[390], _ln[390], ((V)(0.6))))).Put("bunbun", Lit(ref _sh[394], _ln[394], Lit(ref _sh[392], _ln[392], ((V)(0.5))), Lit(ref _sh[393], _ln[393], ((V)(0.3))))).Put("choco", Lit(ref _sh[396], _ln[396], Lit(ref _sh[395], _ln[395], ((V)(0.4))))).Put("scoop", Lit(ref _sh[399], _ln[399], Lit(ref _sh[397], _ln[397], ((V)(1D))), Lit(ref _sh[398], _ln[398], ((V)(0D))))).Put("boba", Lit(ref _sh[401], _ln[401], Lit(ref _sh[400], _ln[400], ((V)(0.6))))).Put("chefbun", NewObj(0).V).Put("pip", NewObj(0).V).Put("jelli", Lit(ref _sh[404], _ln[404], Lit(ref _sh[402], _ln[402], ((V)(0.2))), Lit(ref _sh[403], _ln[403], ((V)(0.02))))).Put("finn", Lit(ref _sh[407], _ln[407], Lit(ref _sh[405], _ln[405], ((V)(24D))), Lit(ref _sh[406], _ln[406], ((V)((-24D)))), Arr(((V)("drop")), ((V)("body")), ((V)(4D))))).Put("sealy", Lit(ref _sh[409], _ln[409], Lit(ref _sh[408], _ln[408], ((V)(0.5))))).Put("puff", Lit(ref _sh[411], _ln[411], Lit(ref _sh[410], _ln[410], ((V)(0.8)), ((V)(0.8))))).Put("shelly", Lit(ref _sh[413], _ln[413], Lit(ref _sh[412], _ln[412], ((V)(0.85))))).Put("octo", Lit(ref _sh[416], _ln[416], Lit(ref _sh[414], _ln[414], ((V)(1D))), Lit(ref _sh[415], _ln[415], ((V)(1D))))).Put("marina", Lit(ref _sh[418], _ln[418], Lit(ref _sh[417], _ln[417], ((V)(0.7))))).Put("pearl", Lit(ref _sh[420], _ln[420], Lit(ref _sh[419], _ln[419], ((V)(1D))), Arr(((V)("spark")), ((V)("head")), ((V)(4D))))).Put("pina", Lit(ref _sh[422], _ln[422], Lit(ref _sh[421], _ln[421], ((V)(1D))))).Put("avo", Lit(ref _sh[424], _ln[424], Lit(ref _sh[423], _ln[423], ((V)(0.4))))).Put("berri", Lit(ref _sh[426], _ln[426], Lit(ref _sh[425], _ln[425], ((V)(1D))))).Put("lemmy", Lit(ref _sh[428], _ln[428], Lit(ref _sh[427], _ln[427], ((V)(1D))))).Put("kiwi", Lit(ref _sh[430], _ln[430], Lit(ref _sh[429], _ln[429], ((V)(1D))))).Put("melo", Lit(ref _sh[433], _ln[433], Lit(ref _sh[431], _ln[431], ((V)(1D))), Lit(ref _sh[432], _ln[432], ((V)(0D))))).Put("peachy", Lit(ref _sh[435], _ln[435], Lit(ref _sh[434], _ln[434], ((V)(1D))))).Put("pitaya", Lit(ref _sh[437], _ln[437], Lit(ref _sh[436], _ln[436], ((V)(1D)), ((V)(0.8))))).Put("tutti", Lit(ref _sh[439], _ln[439], Lit(ref _sh[438], _ln[438], ((V)(1D))), Arr(((V)("dust")), ((V)("body")), ((V)(3D))))).Put("kiko", Lit(ref _sh[440], _ln[440], Arr(((V)("spark")), ((V)("head")), ((V)(3D))))).Put("teddy", Lit(ref _sh[442], _ln[442], Lit(ref _sh[441], _ln[441], ((V)(0.6))))).Put("hoot", Lit(ref _sh[444], _ln[444], Lit(ref _sh[443], _ln[443], ((V)(1D)), ((V)(1D))))).Put("leo", Lit(ref _sh[447], _ln[447], Lit(ref _sh[445], _ln[445], ((V)(1D))), Lit(ref _sh[446], _ln[446], ((V)(0.7))))).Put("panko", NewObj(0).V).Put("acorn", Lit(ref _sh[449], _ln[449], Lit(ref _sh[448], _ln[448], ((V)(1D))))).Put("fawn", Lit(ref _sh[451], _ln[451], Lit(ref _sh[450], _ln[450], ((V)((-14D))), ((V)((-14D)))))).Put("moss", Lit(ref _sh[454], _ln[454], Lit(ref _sh[452], _ln[452], ((V)(1D))), Lit(ref _sh[453], _ln[453], ((V)(0D))))).Put("sprout", Lit(ref _sh[456], _ln[456], Lit(ref _sh[455], _ln[455], ((V)(1D))))).Put("hana", Lit(ref _sh[458], _ln[458], Lit(ref _sh[457], _ln[457], ((V)(1D)), ((V)(1D))))).Put("boo", Lit(ref _sh[460], _ln[460], Lit(ref _sh[459], _ln[459], ((V)(0.5))))).Put("pixie", Lit(ref _sh[462], _ln[462], Lit(ref _sh[461], _ln[461], ((V)(1D))), Arr(((V)("dust")), ((V)("body")), ((V)(4D))))).Put("floof", Lit(ref _sh[464], _ln[464], Lit(ref _sh[463], _ln[463], ((V)(1D))))).Put("unibun", Lit(ref _sh[465], _ln[465], Arr(((V)("spark")), ((V)("head")), ((V)(5D))))).Put("gumdrop", Lit(ref _sh[468], _ln[468], Lit(ref _sh[466], _ln[466], ((V)(1D))), Lit(ref _sh[467], _ln[467], ((V)(0.3))))).Put("ember", Lit(ref _sh[471], _ln[471], Lit(ref _sh[469], _ln[469], ((V)(1D))), Lit(ref _sh[470], _ln[470], ((V)(1D))))).Put("drako", Lit(ref _sh[474], _ln[474], Lit(ref _sh[472], _ln[472], ((V)(1D))), Lit(ref _sh[473], _ln[473], ((V)(1D)), ((V)(1D))))).Put("jinni", Lit(ref _sh[476], _ln[476], Lit(ref _sh[475], _ln[475], ((V)(1D)), ((V)(1D))))).Put("cuppy", Lit(ref _sh[477], _ln[477], Arr(((V)("sprinkle")), ((V)("head"))))).Put("chip", NewObj(0).V).Put("twisty", NewObj(0).V).Put("crois", NewObj(0).V).Put("maca", NewObj(0).V).Put("puddi", Lit(ref _sh[479], _ln[479], Lit(ref _sh[478], _ln[478], ((V)(0.2))))).Put("mochi", Lit(ref _sh[481], _ln[481], Lit(ref _sh[480], _ln[480], ((V)(0.24))))).Put("cakey", NewObj(0).V).Put("sugarplum", Lit(ref _sh[482], _ln[482], Arr(((V)("spark")), ((V)("head")), ((V)(3D))))).Put("gourdy", NewObj(0).V).Put("batty", Lit(ref _sh[484], _ln[484], Lit(ref _sh[483], _ln[483], ((V)(70D)), ((V)(70D))))).Put("kernel", NewObj(0).V).Put("hexie", Lit(ref _sh[485], _ln[485], Arr(((V)("spark")), ((V)("head")), ((V)(4D))))).Put("mumbles", NewObj(0).V).Put("hocus", Lit(ref _sh[486], _ln[486], Arr(((V)("spark")), ((V)("body")), ((V)(4D))))).Put("countsquishula", Lit(ref _sh[488], _ln[488], Lit(ref _sh[487], _ln[487], ((V)(90D)), ((V)((-10D))), ((V)(6D))))).V;
WBEAT_30 = NewObj(7).Put("leanin", Fn((V _self2680, int _argc2681, V t_2687, V X_2688, V _a2685, V _a2686, V[] _rest2682) => {
MC[] _mc2693 = _mc;
IC[] _ic2690 = _ic;
V B_2689 = default;
if (_self2680.IsNullish) _self2680 = GlobalV;
B_2689 = GetC(t_2687, "B", ref _ic2690[585]);
InvokeC(InvokeC(InvokeC(InvokeC(t_2687, "to", ref _mc2693[470], ((V)(700D)), Call(o_10, V.Undef, Lit(ref _sh[490], _ln[490], ((V)((ToNum((GetC(B_2689, "pitch", ref _ic2690[586]) is var _t2691 && Truthy(_t2691) ? _t2691 : ((V)(0D)))) - 0.14))), Add((GetC(B_2689, "sq", ref _ic2690[587]) is var _t2692 && Truthy(_t2692) ? _t2692 : ((V)(0D))), ((V)(0.03))), ((V)(0.5)), ((V)(0.6)), ((V)(0.12)), ((V)(0.1))), GetC(X_2688, "lean", ref _ic2690[588])), ((V)("io"))), "wait", ref _mc2693[471], ((V)(1300D))), "to", ref _mc2693[472], ((V)(240D)), Lit(ref _sh[489], _ln[489], ((V)(0.9)), ((V)(0.3))), ((V)("o"))), "wait", ref _mc2693[473], ((V)(500D)));
return InvokeC(t_2687, "back", ref _mc2693[474], ((V)(600D)));
return default;
}, 2, "leanin", false)).Put("laugh", Fn((V _self2694, int _argc2695, V t_2701, V X_2702, V _a2699, V _a2700, V[] _rest2696) => {
MC[] _mc2709 = _mc;
IC[] _ic2706 = _ic;
V B_2703 = default;
V L_2704 = default;
V Q_2705 = default;
if (_self2694.IsNullish) _self2694 = GlobalV;
B_2703 = GetC(t_2701, "B", ref _ic2706[589]);
L_2704 = (GetC(B_2703, "lift", ref _ic2706[590]) is var _t2707 && Truthy(_t2707) ? _t2707 : ((V)(0D)));
Q_2705 = (GetC(B_2703, "sq", ref _ic2706[591]) is var _t2708 && Truthy(_t2708) ? _t2708 : ((V)(0D)));
Invoke(InvokeC(t_2701, "to", ref _mc2709[475], ((V)(220D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(7D)), ((V)(5D))), Lit(ref _sh[493], _ln[493], ((V)(1D)), ((V)(1D)), ((V)(0.55)), ((V)(0.8))), GetC(X_2702, "laugh", ref _ic2706[594])), ((V)("o"))), "osc", ((V)(1500D)), ((V)(7D)), Call(o_10, V.Undef, Lit(ref _sh[491], _ln[491], Add(Q_2705, ((V)(0.045))), Add(L_2704, ((V)(0.6))), ((V)(4D))), GetC(X_2702, "laughA", ref _ic2706[592])), Call(o_10, V.Undef, Lit(ref _sh[492], _ln[492], ((V)((ToNum(Q_2705) - 0.01))), L_2704, ((V)((-4D)))), GetC(X_2702, "laughB", ref _ic2706[593])), ((V)("o")));
return InvokeC(t_2701, "back", ref _mc2709[476], ((V)(450D)));
return default;
}, 2, "laugh", false)).Put("gasp", Fn((V _self2710, int _argc2711, V t_2717, V X_2718, V _a2715, V _a2716, V[] _rest2712) => {
MC[] _mc2726 = _mc;
IC[] _ic2722 = _ic;
V B_2719 = default;
V L_2720 = default;
V Q_2721 = default;
if (_self2710.IsNullish) _self2710 = GlobalV;
B_2719 = GetC(t_2717, "B", ref _ic2722[595]);
L_2720 = (GetC(B_2719, "lift", ref _ic2722[596]) is var _t2723 && Truthy(_t2723) ? _t2723 : ((V)(0D)));
Q_2721 = (GetC(B_2719, "sq", ref _ic2722[597]) is var _t2724 && Truthy(_t2724) ? _t2724 : ((V)(0D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_2717, "to", ref _mc2726[477], ((V)(170D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(10D)), ((V)((-12D)))), Lit(ref _sh[495], _ln[495], ((V)(34D)), ((V)(34D)), ((V)(1D)), ((V)(0.6)), ((V)(0.5)), Add(L_2720, ((V)(1.4))), ((V)((ToNum(Q_2721) - 0.05))), Add((GetC(B_2719, "pitch", ref _ic2722[598]) is var _t2725 && Truthy(_t2725) ? _t2725 : ((V)(0D))), ((V)(0.1)))), GetC(X_2718, "gasp", ref _ic2722[599])), ((V)("o"))), "wait", ref _mc2726[478], ((V)(1000D))), "to", ref _mc2726[479], ((V)(500D)), Lit(ref _sh[494], _ln[494], ((V)(0.4)), ((V)(0.2)), L_2720), ((V)("io"))), "wait", ref _mc2726[480], ((V)(300D)));
return InvokeC(t_2717, "back", ref _mc2726[481], ((V)(520D)));
return default;
}, 2, "gasp", false)).Put("popcorn", Fn((V _self2727, int _argc2728, V t_2734, V X_2735, V two_2736, V _a2733, V[] _rest2729) => {
MC[] _mc2745 = _mc;
IC[] _ic2739 = _ic;
V B_2737 = default;
V p0_2738 = default;
if (_self2727.IsNullish) _self2727 = GlobalV;
B_2737 = GetC(t_2734, "B", ref _ic2739[600]);
p0_2738 = (GetC(B_2737, "pitch", ref _ic2739[601]) is var _t2740 && Truthy(_t2740) ? _t2740 : ((V)(0D)));
if (SEqS(two_2736, "lap")) {
{
double i_2741 = 0;
i_2741 = 0D;
while (true) {
if (!((i_2741 < 3D))) break;
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_2734, "to", ref _mc2745[482], ((V)(340D)), Lit(ref _sh[499], _ln[499], ((V)((ToNum(p0_2738) - 0.24))), ((V)(0.7)), ((V)(0.3)), Add((GetC(B_2737, "sq", ref _ic2739[603]) is var _t2744 && Truthy(_t2744) ? _t2744 : ((V)(0D))), ((V)(0.03)))), ((V)("io"))), "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[497], _ln[497], ((V)(0.25)), ((V)(0.5))), Lit(ref _sh[498], _ln[498], ((V)(0D)), ((V)(0.2))), ((V)("l"))), "fx", ref _mc2745[483], ((V)("crumb")), ((V)("mouth"))), "to", ref _mc2745[484], ((V)(320D)), Lit(ref _sh[496], _ln[496], p0_2738, ((V)(0D)), ((V)(0D)), ((V)(0D)), (GetC(B_2737, "sq", ref _ic2739[602]) is var _t2743 && Truthy(_t2743) ? _t2743 : ((V)(0D)))), ((V)("io"))), "wait", ref _mc2745[485], ((V)(300D)));
i_2741++;
}
}
} else {
if (Truthy(two_2736)) {
InvokeC(t_2734, "to", ref _mc2745[486], ((V)(320D)), Call(both_13, V.Undef, ((V)(7D)), ((V)((-1D)))));
{
double i_2746 = 0;
i_2746 = 0D;
while (true) {
if (!((i_2746 < 3D))) break;
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_2734, "to", ref _mc2745[487], ((V)(320D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(9D)), ((V)((-12D)))), Lit(ref _sh[503], _ln[503], ((V)(30D)), ((V)(30D)), ((V)(0.35)), ((V)((ToNum(p0_2738) - 0.05))))), ((V)("io"))), "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[501], _ln[501], ((V)(0.25)), ((V)(0.5))), Lit(ref _sh[502], _ln[502], ((V)(0D)), ((V)(0.2))), ((V)("l"))), "fx", ref _mc2745[488], ((V)("crumb")), ((V)("mouth"))), "to", ref _mc2745[489], ((V)(300D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(7D)), ((V)((-1D)))), Lit(ref _sh[500], _ln[500], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), p0_2738)), ((V)("io"))), "wait", ref _mc2745[490], ((V)(240D)));
i_2746++;
}
}
} else {
InvokeC(t_2734, "to", ref _mc2745[491], ((V)(320D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), ((V)(5D)), ((V)(1D))), Lit(ref _sh[504], _ln[504], ((V)(8D)))));
{
double i_2748 = 0;
i_2748 = 0D;
while (true) {
if (!((i_2748 < 3D))) break;
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_2734, "to", ref _mc2745[492], ((V)(240D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(13D)), ((V)(1D))), Lit(ref _sh[509], _ln[509], ((V)(6D)), ((V)(0.5)))), ((V)("io"))), "to", ref _mc2745[493], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(10D)), ((V)((-14D)))), Lit(ref _sh[508], _ln[508], ((V)(36D)), ((V)(0.35)), ((V)(0D)))), ((V)("io"))), "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[506], _ln[506], ((V)(0.25)), ((V)(0.5))), Lit(ref _sh[507], _ln[507], ((V)(0D)), ((V)(0.2))), ((V)("l"))), "fx", ref _mc2745[494], ((V)("crumb")), ((V)("mouth"))), "to", ref _mc2745[495], ((V)(260D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(6D)), ((V)(3D))), Lit(ref _sh[505], _ln[505], ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "wait", ref _mc2745[496], ((V)(200D)));
i_2748++;
}
}
}
}
InvokeC(t_2734, "to", ref _mc2745[497], ((V)(200D)), Lit(ref _sh[510], _ln[510], ((V)(1D)), ((V)(0.5))));
return InvokeC(t_2734, "back", ref _mc2745[498], ((V)(420D)));
return default;
}, 3, "popcorn", false)).Put("clap", Fn((V _self2750, int _argc2751, V t_2757, V X_2758, V _a2755, V _a2756, V[] _rest2752) => {
MC[] _mc2760 = _mc;
IC[] _ic2759 = _ic;
if (_self2750.IsNullish) _self2750 = GlobalV;
InvokeC(Invoke(InvokeC(t_2757, "to", ref _mc2760[499], ((V)(260D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(11D)), ((V)((-5D)))), Lit(ref _sh[513], _ln[513], ((V)(28D)), ((V)(28D)), ((V)(1D)), ((V)(1D)), ((V)(0.4))), GetC(X_2758, "clap", ref _ic2759[604])), ((V)("o"))), "osc", ((V)(1300D)), ((V)(6D)), Lit(ref _sh[511], _ln[511], ((V)(14D)), ((V)((-14D)))), Lit(ref _sh[512], _ln[512], ((V)(8D)), ((V)((-8D)))), ((V)("io"))), "fx", ref _mc2760[500], ((V)("spark")), ((V)("head")), ((V)(3D)));
return InvokeC(t_2757, "back", ref _mc2760[501], ((V)(420D)));
return default;
}, 2, "clap", false)).Put("aww", Fn((V _self2761, int _argc2762, V t_2768, V X_2769, V _a2766, V _a2767, V[] _rest2763) => {
MC[] _mc2771 = _mc;
IC[] _ic2770 = _ic;
if (_self2761.IsNullish) _self2761 = GlobalV;
InvokeC(InvokeC(t_2768, "to", ref _mc2771[502], ((V)(600D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(8D)), ((V)((-5D)))), Lit(ref _sh[514], _ln[514], ((V)(18D)), ((V)(18D)), ((V)(0.35)), ((V)(0.5)), ((V)(0.6)), ((V)(7D)), ((V)(0.6))), GetC(X_2769, "aww", ref _ic2770[605])), ((V)("io"))), "wait", ref _mc2771[503], ((V)(700D)));
if (Truthy(GetC(X_2769, "awwFx", ref _ic2770[606]))) {
InvokeSpread(t_2768, "fx", new ArrBuilder().Spread(GetC(X_2769, "awwFx", ref _ic2770[607])).V);
}
InvokeC(InvokeC(t_2768, "wait", ref _mc2771[504], ((V)(600D))), "to", ref _mc2771[505], ((V)(400D)), Lit(ref _sh[515], _ln[515], ((V)(0.2)), ((V)(0D)), ((V)(0.6))), ((V)("io")));
return InvokeC(t_2768, "back", ref _mc2771[506], ((V)(600D)));
return default;
}, 2, "aww", false)).Put("cheer", Fn((V _self2772, int _argc2773, V t_2779, V X_2780, V _a2777, V _a2778, V[] _rest2774) => {
MC[] _mc2787 = _mc;
IC[] _ic2784 = _ic;
V B_2781 = default;
V L_2782 = default;
V Q_2783 = default;
if (_self2772.IsNullish) _self2772 = GlobalV;
B_2781 = GetC(t_2779, "B", ref _ic2784[608]);
L_2782 = (GetC(B_2781, "lift", ref _ic2784[609]) is var _t2785 && Truthy(_t2785) ? _t2785 : ((V)(0D)));
Q_2783 = (GetC(B_2781, "sq", ref _ic2784[610]) is var _t2786 && Truthy(_t2786) ? _t2786 : ((V)(0D)));
InvokeC(t_2779, "to", ref _mc2787[507], ((V)(260D)), Call(o_10, V.Undef, Lit(ref _sh[516], _ln[516], ((V)(160D)), ((V)(160D)), ((V)((-6D))), ((V)(6D)), ((V)((-6D))), ((V)((-6D))), ((V)(1D)), ((V)(1D)), ((V)(0.55)), ((V)(0.3))), GetC(X_2780, "cheer", ref _ic2784[611])), ((V)("o")));
if (Truthy(GetC(X_2780, "cheerFx", ref _ic2784[612]))) {
InvokeSpread(t_2779, "fx", new ArrBuilder().Spread(GetC(X_2780, "cheerFx", ref _ic2784[613])).V);
}
{
double i_2788 = 0;
i_2788 = 0D;
while (true) {
if (!((i_2788 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_2779, "to", ref _mc2787[508], ((V)(140D)), Lit(ref _sh[519], _ln[519], Add(Q_2783, ((V)(0.08))), L_2782), ((V)("i"))), "to", ref _mc2787[509], ((V)(200D)), Lit(ref _sh[518], _ln[518], ((V)((ToNum(Q_2783) - 0.05))), Add(L_2782, ((V)(2.6)))), ((V)("o"))), "to", ref _mc2787[510], ((V)(170D)), Lit(ref _sh[517], _ln[517], Q_2783, L_2782), ((V)("i")));
i_2788++;
}
}
return InvokeC(t_2779, "back", ref _mc2787[511], ((V)(450D)));
return default;
}, 2, "cheer", false)).V;
BUCKET_31 = ((V)(JsStrBuf.Begin().S("<path d=\"M-4.6 -2.4L4.6 -2.4L3.5 5.2L-3.5 5.2Z\" fill=\"#fffaf0\" stroke=\"#c9b9a0\" stroke-width=\"0.35\"/><path d=\"M-2.6 -2.4L-1.2 -2.4L-1 5.2L-2.1 5.2Z M1.2 -2.4L2.6 -2.4L2.1 5.2L1 5.2Z\" fill=\"#e8483c\"/><path d=\"M1.6 -2.4L4.6 -2.4L3.5 5.2L1.3 5.2Z\" fill=\"#3a1d10\" opacity=\"0.12\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-3D))), ((V)((-3D))), ((V)(1.6))), Arr(((V)((-0.8))), ((V)((-3.9))), ((V)(1.8))), Arr(((V)(1.6)), ((V)((-3.2))), ((V)(1.6))), Arr(((V)(3.4)), ((V)((-2.7))), ((V)(1.2))), Arr(((V)(0.6)), ((V)((-5.2))), ((V)(1.3))), Arr(((V)((-2.2))), ((V)((-4.7))), ((V)(1.2)))), "map", ref _mc2804[512], Fn((V _arrowThis2803, int _argc2790, V _a2792, V _a2793, V _a2794, V _a2795, V[] _rest2791) => {
V x_2798 = default;
V y_2800 = default;
V r_2802 = default;
{ V _t2796 = ListOf(_a2792);
{ V _t2797 = GetIdx(_t2796, 0D);
x_2798 = _t2797; }
{ V _t2799 = GetIdx(_t2796, 1D);
y_2800 = _t2799; }
{ V _t2801 = GetIdx(_t2796, 2D);
r_2802 = _t2801; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_2798).S("\" cy=\"").V(y_2800).S("\" r=\"").V(r_2802).S("\" fill=\"#fff4cf\" stroke=\"#e2b85e\" stroke-width=\"0.3\"/>").End()));
}, 1, "", true)), "join", ref _mc2804[513], ((V)("")))).S("<path d=\"M-4.9 -2.6L4.9 -2.6L4.7 -1.6L-4.7 -1.6Z\" fill=\"#e8483c\"/>").End()));
popProp_32 = Fn((V _arrowThis2814, int _argc2805, V win_2811, V loop_2812, V two_2813, V _a2810, V[] _rest2806) => {
return Fn((V _arrowThis2823, int _argc2815, V I_2821, V tt_2822, V _a2819, V _a2820, V[] _rest2816) => {
MC[] _mc2843 = _mc;
IC[] _ic2830 = _ic;
V W_2824 = default;
double tl_2825 = 0;
double k_2826 = 0;
V mid_2827 = default;
V x_2828 = default;
V y_2829 = default;
W_2824 = GetC(I_2821, "W", ref _ic2830[614]);
if (((!(Truthy(W_2824)) || !(Truthy(GetC(W_2824, "pawL", ref _ic2830[615])))) || !(Truthy(GetLen(win_2811))))) {
return ((V)(""));
}
tl_2825 = (ToNum(tt_2822) % ToNum(loop_2812));
k_2826 = 0D;
InvokeC(win_2811, "forEach", ref _mc2843[514], Fn((V _arrowThis2842, int _argc2831, V _a2833, V _a2834, V _a2835, V _a2836, V[] _rest2832) => {
V a_2839 = default;
V b_2841 = default;
{ V _t2837 = ListOf(_a2833);
{ V _t2838 = GetIdx(_t2837, 0D);
a_2839 = _t2838; }
{ V _t2840 = GetIdx(_t2837, 1D);
b_2841 = _t2840; }
}
if ((Gt(((V)(tl_2825)), a_2839) && Lt(((V)(tl_2825)), b_2841))) {
k_2826 = Max(k_2826, Min(H1423(((tl_2825 - ToNum(a_2839)) / 260D)), H1423(((ToNum(b_2841) - tl_2825) / 260D))));
}
return default;
}, 1, "", true));
if ((k_2826 < 0.01)) {
return ((V)(""));
}
mid_2827 = (two_2813 is var _t2844 && Truthy(_t2844) ? _t2844 : GetC(I_2821, "foodMid", ref _ic2830[616]));
x_2828 = (Truthy(mid_2827) ? ((V)((ToNum(Add(GetI(GetC(W_2824, "pawL", ref _ic2830[617]), 0), GetI(GetC(W_2824, "pawR", ref _ic2830[618]), 0))) / 2D))) : GetI(GetC(W_2824, "pawL", ref _ic2830[619]), 0));
y_2829 = Add((Truthy(mid_2827) ? ((V)((ToNum(Add(GetI(GetC(W_2824, "pawL", ref _ic2830[620]), 1), GetI(GetC(W_2824, "pawR", ref _ic2830[621]), 1))) / 2D))) : GetI(GetC(W_2824, "pawL", ref _ic2830[622]), 1)), ((V)((SEqS(two_2813, "lap") ? 5D : 0D))));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(InvokeC(x_2828, "toFixed", ref _mc2843[515], ((V)(2D)))).S(" ").V(InvokeC(((V)((ToNum(y_2829) - 4D))), "toFixed", ref _mc2843[516], ((V)(2D)))).S(") scale(").V(InvokeC(((V)((k_2826 * 2.3))), "toFixed", ref _mc2843[517], ((V)(3D)))).S(")\">").V(BUCKET_31).S("</g>").End()));
return default;
}, 2, "", true);
}, 3, "", true);
PROF_35 = NewObj(0).V;
TAU_37 = (System.Math.PI * 2D);
r2_38 = Fn((V _arrowThis2851, int _argc2845, V v_733, V _a2848, V _a2849, V _a2850, V[] _rest2846) => {
return ((V)((Round((ToNum(v_733) * 100D)) / 100D)));
}, 1, "", true);
cl_39 = Fn((V _arrowThis2858, int _argc2852, V v_729, V a_727, V b_728, V _a2857, V[] _rest2853) => {
return (Lt(v_729, a_727) ? a_727 : (Gt(v_729, b_728) ? b_728 : v_729));
}, 3, "", true);
LIE0_40 = Call(o_10, V.Undef, Lit(ref _sh[520], _ln[520], ((V)(1D)), ((V)(0.15)), ((V)((-2.6))), ((V)(0.34)), ((V)(1D)), ((V)(0.7)), ((V)(0.2)), ((V)(7D)), ((V)((-3D))), ((V)(6D)), ((V)(6D)), ((V)(0.6)), ((V)(0.6)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0D))), Call(both_13, V.Undef, ((V)(5D)), ((V)((-2D)))));
CURL0_41 = Call(o_10, V.Undef, Lit(ref _sh[521], _ln[521], ((V)(1D)), ((V)(0.24)), ((V)((-5.2))), ((V)((-0.26))), ((V)(1D)), ((V)(0.7)), ((V)(0.25)), ((V)(12D)), ((V)(6D)), ((V)(0.26)), ((V)(0.9)), ((V)(0.6)), ((V)((-4D))), ((V)((-4D))), ((V)(2D)), ((V)(2D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), Call(both_13, V.Undef, ((V)(7D)), ((V)(4D))));
shade_42 = Fn((V _arrowThis2867, int _argc2859, V h_2865, V k_2866, V _a2863, V _a2864, V[] _rest2860) => {
MC[] _mc2870 = _mc;
double n_2868 = 0;
if (!(Truthy(InvokeC(NewRegExp(RX0, "^#[0-9a-f]{6}$", "i"), "test", ref _mc2870[518], (h_2865 is var _t2869 && Truthy(_t2869) ? _t2869 : ((V)(""))))))) {
return ((V)((LtN(k_2866, 1D) ? "#56709a" : "#a9c2e8")));
}
n_2868 = ParseInt(InvokeC(h_2865, "slice", ref _mc2870[519], ((V)(1D))), ((V)(16D)));
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(Arr(((V)(((double)(ToInt32(n_2868) >> (int)(ToUint32(16D) & 31))))), ((V)(((double)(ToInt32(((double)(ToInt32(n_2868) >> (int)(ToUint32(8D) & 31)))) & ToInt32(255D))))), ((V)(((double)(ToInt32(n_2868) & ToInt32(255D)))))), "map", ref _mc2870[522], Fn((V _arrowThis2878, int _argc2871, V c_2877, V _a2874, V _a2875, V _a2876, V[] _rest2872) => {
MC[] _mc2879 = _mc;
return InvokeC(InvokeC(((V)(Round(ToNum(Call(cl_39, V.Undef, (LtN(k_2866, 1D) ? ((V)((ToNum(c_2877) * ToNum(k_2866)))) : Add(c_2877, ((V)(((255D - ToNum(c_2877)) * (ToNum(k_2866) - 1D)))))), ((V)(0D)), ((V)(255D))))))), "toString", ref _mc2879[520], ((V)(16D))), "padStart", ref _mc2879[521], ((V)(2D)), ((V)("0")));
}, 1, "", true)), "join", ref _mc2870[523], ((V)("")))).End()));
return default;
}, 2, "", true);
ci_43 = Fn((V _arrowThis2891, int _argc2880, V x_2886, V y_2887, V r_2888, V f_2889, V[] _rest2881) => {
V s_2890 = default;
s_2890 = (_argc2880 > 4 ? _rest2881[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_2886).S("\" cy=\"").V(y_2887).S("\" r=\"").V(r_2888).S("\" fill=\"").V(f_2889).S("\"").S((Truthy(s_2890) ? JsStrBuf.Begin().S(" stroke=\"").V(s_2890).S("\" stroke-width=\"0.4\"").End() : "")).S("/>").End()));
}, 5, "", true);
pa_44 = Fn((V _arrowThis2902, int _argc2892, V d_2898, V f_2899, V s_2900, V w_2901, V[] _rest2893) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(d_2898).S("\" fill=\"").V((f_2899 is var _t2903 && Truthy(_t2903) ? _t2903 : ((V)("none")))).S("\"").S((Truthy(s_2900) ? JsStrBuf.Begin().S(" stroke=\"").V(s_2900).S("\" stroke-width=\"").V((w_2901 is var _t2904 && Truthy(_t2904) ? _t2904 : ((V)(0.4)))).S("\" stroke-linecap=\"round\" stroke-linejoin=\"round\"").End() : "")).S("/>").End()));
}, 4, "", true);
ICON_45 = Lit(ref _sh[522], _ln[522], Add(Add(Call(pa_44, V.Undef, ((V)("M-4 0Q-1-3.2 2.4 0Q-1 3.2-4 0Z")), ((V)("#f2924a")), ((V)("#c96a2a"))), Call(pa_44, V.Undef, ((V)("M2 0L4.6-2.2V2.2Z")), ((V)("#f2924a")), ((V)("#c96a2a")))), Call(ci_43, V.Undef, ((V)((-2.2))), ((V)((-0.5))), ((V)(0.5)), ((V)("#3a2a20")))), Add(Add(Call(pa_44, V.Undef, ((V)("M-2.6-0.9H2.6V0.9H-2.6Z")), ((V)("#fff4dc"))), InvokeC(InvokeC(Arr(Arr(((V)((-3D))), ((V)((-0.9)))), Arr(((V)((-3D))), ((V)(0.9))), Arr(((V)(3D)), ((V)((-0.9)))), Arr(((V)(3D)), ((V)(0.9)))), "map", ref _mc2804[524], Fn((V _arrowThis2916, int _argc2905, V _a2907, V _a2908, V _a2909, V _a2910, V[] _rest2906) => {
V x_2913 = default;
V y_2915 = default;
{ V _t2911 = ListOf(_a2907);
{ V _t2912 = GetIdx(_t2911, 0D);
x_2913 = _t2912; }
{ V _t2914 = GetIdx(_t2911, 1D);
y_2915 = _t2914; }
}
return Call(ci_43, V.Undef, x_2913, y_2915, ((V)(1.2)), ((V)("#fff4dc")), ((V)("#c9b48a")));
}, 1, "", true)), "join", ref _mc2804[525], ((V)("")))), Call(pa_44, V.Undef, ((V)("M-2.6-0.9H2.6M-2.6 0.9H2.6")), V.Null, ((V)("#c9b48a")))), Add(Add(Add(Call(ci_43, V.Undef, ((V)(0D)), ((V)(0.8)), ((V)(3.2)), ((V)("#e8483c")), ((V)("#b8302a"))), Call(pa_44, V.Undef, ((V)("M0-2.2Q0.4-3.6 1-4")), V.Null, ((V)("#6a4a2a")), ((V)(0.6)))), Call(pa_44, V.Undef, ((V)("M0.4-3Q2.4-4.2 3-2.6Q1.6-2 0.4-3Z")), ((V)("#7cc35a")))), Call(ci_43, V.Undef, ((V)((-1.2))), ((V)((-0.4))), ((V)(0.8)), ((V)("#fff")))), Add(Add(Call(pa_44, V.Undef, ((V)("M-3-0.4Q0-3.4 3-0.4Z")), ((V)("#8a5a2c"))), Call(pa_44, V.Undef, ((V)("M-2.6-0.4Q-2.4 3.6 0 4Q2.4 3.6 2.6-0.4Z")), ((V)("#d39a5a")), ((V)("#a86b36")))), Call(pa_44, V.Undef, ((V)("M0-2.4V-3.6")), V.Null, ((V)("#6a4a2a")), ((V)(0.6)))), Add(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D))), "map", ref _mc2804[526], Fn((V _arrowThis2924, int _argc2917, V i_2923, V _a2920, V _a2921, V _a2922, V[] _rest2918) => {
return Call(ci_43, V.Undef, ((V)(H732((FdLibm.Cos(((ToNum(i_2923) * 1.2566) - 1.57)) * 2.3)))), ((V)(H732((FdLibm.Sin(((ToNum(i_2923) * 1.2566) - 1.57)) * 2.3)))), ((V)(1.6)), ((V)("#f7a8c4")), ((V)("#d9789a")));
}, 1, "", true)), "join", ref _mc2804[527], ((V)(""))), Call(ci_43, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1.3)), ((V)("#ffd84a")), ((V)("#d9a62a")))), Add(Call(pa_44, V.Undef, ((V)("M-1.9-1.6L1.9-1.6L0 4.4Z")), ((V)("#f28a1e")), ((V)("#c96a10"))), Call(pa_44, V.Undef, ((V)("M0-1.6L-1.4-4.2M0-1.6L0-4.6M0-1.6L1.4-4.2")), V.Null, ((V)("#5fae4a")), ((V)(0.9)))), Add(Call(pa_44, V.Undef, ((V)("M-4 2.4L-4-1.6L-2-0.2L0-2.8L2-0.2L4-1.6L4 2.4Z")), ((V)("#ffd24a")), ((V)("#c9962a"))), Call(ci_43, V.Undef, ((V)(0D)), ((V)(0.8)), ((V)(0.8)), ((V)("#e8483c")))), Call(pa_44, V.Undef, ((V)("M0 3.4C-4.6 0.4-4-3.6-1.6-3.2C-0.6-3 0-2.2 0-1.6C0-2.2 0.6-3 1.6-3.2C4-3.6 4.6 0.4 0 3.4Z")), ((V)("#ff6f86")), ((V)("#d9485e"))), Add(Call(pa_44, V.Undef, InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D)), ((V)(5D)), ((V)(6D)), ((V)(7D))), "map", ref _mc2804[528], Fn((V _arrowThis2932, int _argc2925, V i_2931, V _a2928, V _a2929, V _a2930, V[] _rest2926) => {
double a_2933 = 0;
a_2933 = (ToNum(i_2931) * 0.785);
return ((V)(JsStrBuf.Begin().S("M").N(H732((FdLibm.Cos(a_2933) * 3D))).S(" ").N(H732((FdLibm.Sin(a_2933) * 3D))).S("L").N(H732((FdLibm.Cos(a_2933) * 4.4))).S(" ").N(H732((FdLibm.Sin(a_2933) * 4.4))).End()));
return default;
}, 1, "", true)), "join", ref _mc2804[529], ((V)(""))), V.Null, ((V)("#f2a81e")), ((V)(0.8))), Call(ci_43, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(2.3)), ((V)("#ffcc3a")), ((V)("#e2961e")))), Call(pa_44, V.Undef, ((V)("M0-4.2L1.2-1.4L4.2-1.2L1.9 0.8L2.6 3.8L0 2.2L-2.6 3.8L-1.9 0.8L-4.2-1.2L-1.2-1.4Z")), ((V)("#ffd24a")), ((V)("#d9a22a"))), Add(Add(Call(ci_43, V.Undef, ((V)((-1D))), ((V)(0.6)), ((V)(2.6)), ((V)("rgba(160,220,255,0.35)")), ((V)("#5ab4f0"))), Call(ci_43, V.Undef, ((V)(2.4)), ((V)((-2D))), ((V)(1.3)), ((V)("rgba(160,220,255,0.35)")), ((V)("#5ab4f0")))), Call(ci_43, V.Undef, ((V)((-1.9))), ((V)((-0.4))), ((V)(0.6)), ((V)("#fff")))), Call(pa_44, V.Undef, ((V)("M1.2-3.6A3.8 3.8 0 1 0 1.2 3.6A3 3 0 1 1 1.2-3.6Z")), ((V)("#ffe08a")), ((V)("#d9b24a"))), Call(pa_44, V.Undef, ((V)("M0.8-4.2L-2.4 0.6H-0.2L-1 4.2L2.4-0.8H0.2Z")), ((V)("#ffd42a")), ((V)("#c9962a"))), Add(Add(Call(pa_44, V.Undef, ((V)("M-4 2.4A4 4 0 0 1 4 2.4")), V.Null, ((V)("#ff6a5a")), ((V)(1.1))), Call(pa_44, V.Undef, ((V)("M-2.9 2.4A2.9 2.9 0 0 1 2.9 2.4")), V.Null, ((V)("#ffd24a")), ((V)(1.1)))), Call(pa_44, V.Undef, ((V)("M-1.8 2.4A1.8 1.8 0 0 1 1.8 2.4")), V.Null, ((V)("#5ab4f0")), ((V)(1.1)))), Add(Add(Add(Call(ci_43, V.Undef, ((V)((-1.8))), ((V)(0.8)), ((V)(1.9)), ((V)("#fff")), ((V)("#a9b9d0"))), Call(ci_43, V.Undef, ((V)(1.8)), ((V)(0.8)), ((V)(1.9)), ((V)("#fff")), ((V)("#a9b9d0")))), Call(ci_43, V.Undef, ((V)(0D)), ((V)((-0.4))), ((V)(2.4)), ((V)("#fff")), ((V)("#a9b9d0")))), Call(pa_44, V.Undef, ((V)("M-3.2 1.4Q0 3.2 3.2 1.4")), ((V)("#fff")))), Add(Add(Call(pa_44, V.Undef, ((V)("M-2.8-1.2H2L1.6 3.2H-2.4Z")), ((V)("#c98a52")), ((V)("#8a5a2c"))), Call(pa_44, V.Undef, ((V)("M2-0.4Q3.6-0.4 3.4 1Q3.2 2 1.8 2")), V.Null, ((V)("#8a5a2c")), ((V)(0.7)))), Call(pa_44, V.Undef, ((V)("M-1.2-2.2Q-1.8-3.2-1.1-4M0.6-2.2Q0-3.2 0.7-4")), V.Null, ((V)("#b9a6c9")), ((V)(0.5)))), Add(Add(Call(pa_44, V.Undef, ((V)("M-1.8-1.2H1.8V3.8Q0 4.4-1.8 3.8Z")), ((V)("#e8483c")), ((V)("#b8302a"))), Call(pa_44, V.Undef, ((V)("M-0.8-3.8H0.8V-1.2H-0.8Z")), ((V)("#fffaf0")), ((V)("#c9b9a0")))), Call(pa_44, V.Undef, ((V)("M-1.8 0.6H1.8V1.8H-1.8Z")), ((V)("#ffd24a")))), Add(Add(Call(pa_44, V.Undef, ((V)("M-4 2.6L3.8 2.6L3.8-1.4L-4 0.4Z")), ((V)("#ffd24a")), ((V)("#d9a22a"))), Call(ci_43, V.Undef, ((V)((-1D))), ((V)(1.4)), ((V)(0.6)), ((V)("#e8b22a")))), Call(ci_43, V.Undef, ((V)(1.8)), ((V)(0.2)), ((V)(0.8)), ((V)("#e8b22a")))), Add(Add(Add(Call(pa_44, V.Undef, ((V)("M-1.6 0.6Q-0.6-2.8 1-4M1.8 1Q1.6-2 1-4")), V.Null, ((V)("#5fae4a")), ((V)(0.6))), Call(ci_43, V.Undef, ((V)((-1.8))), ((V)(1.6)), ((V)(1.8)), ((V)("#e8283c")), ((V)("#a81a2a")))), Call(ci_43, V.Undef, ((V)(2D)), ((V)(1.8)), ((V)(1.8)), ((V)("#e8283c")), ((V)("#a81a2a")))), Call(ci_43, V.Undef, ((V)((-2.4))), ((V)(1D)), ((V)(0.5)), ((V)("#fff")))), Add(Add(Call(ci_43, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(3D)), ((V)("#fff8f0")), ((V)("#c9b8d8"))), Call(ci_43, V.Undef, ((V)((-1D))), ((V)((-1D))), ((V)(0.9)), ((V)("#ffffff")))), Call(pa_44, V.Undef, ((V)("M1.2 1.6Q2.2 0.6 2 -0.6")), V.Null, ((V)("#e6d6ee")), ((V)(0.5)))), Add(Add(Call(pa_44, V.Undef, ((V)("M-3.8 3V-0.4L3.6-2.2V3Z")), ((V)("#f6dca8")), ((V)("#c9a46a"))), Call(pa_44, V.Undef, ((V)("M-3.8-0.4L3.6-2.2V-0.8L-3.8 1Z")), ((V)("#ff9fb6")))), Call(ci_43, V.Undef, ((V)(1.6)), ((V)((-2.8))), ((V)(0.9)), ((V)("#e8283c")))), Add(Call(pa_44, V.Undef, ((V)("M0 3.2L-3.8-1Q0-4.8 3.8-1Z")), ((V)("#ffc9a8")), ((V)("#d98a6a"))), Call(pa_44, V.Undef, ((V)("M0 3.2L-1.6-3.4M0 3.2L0-3.6M0 3.2L1.6-3.4")), V.Null, ((V)("#d98a6a")), ((V)(0.35)))), Add(Call(pa_44, V.Undef, ((V)("M-3.6 3Q-3.6-3.6 3.6-3.6Q3.6 3-3.6 3Z")), ((V)("#7cc35a")), ((V)("#4f8f3a"))), Call(pa_44, V.Undef, ((V)("M-3.6 3L2.4-2.4")), V.Null, ((V)("#4f8f3a")))), Add(Add(Call(pa_44, V.Undef, ((V)("M-2.8-1.4H2.8V2.6Q2.8 3.8 1.6 3.8H-1.6Q-2.8 3.8-2.8 2.6Z")), ((V)("#f2b43a")), ((V)("#c9861a"))), Call(pa_44, V.Undef, ((V)("M-3-2.8H3V-1.4H-3Z")), ((V)("#a86b36")))), Call(pa_44, V.Undef, ((V)("M-1.6 0.6H1.6")), V.Null, ((V)("#fff2c0")), ((V)(0.6)))), Add(Add(Call(pa_44, V.Undef, ((V)("M-0.9-4.2H0.9V4.2H-0.9Z")), ((V)("#8fc86a")), ((V)("#5f9a4a"))), Call(pa_44, V.Undef, ((V)("M-0.9-1.2H0.9M-0.9 1.8H0.9")), V.Null, ((V)("#5f9a4a")), ((V)(0.5)))), Call(pa_44, V.Undef, ((V)("M0.9-1.2Q3.4-2.6 3.8-0.8Q2.2-0.2 0.9-1.2Z")), ((V)("#7cc35a")))), Add(Add(Call(pa_44, V.Undef, ((V)("M-3-0.6Q0-3.6 3-0.6Z")), ((V)("#8a5a2c")), ((V)("#6a4220"))), Call(pa_44, V.Undef, ((V)("M-2.6-0.6Q-2.6 3.4 0 4Q2.6 3.4 2.6-0.6Z")), ((V)("#d39a5a")), ((V)("#a86b36")))), Call(pa_44, V.Undef, ((V)("M0-2.4L0.6-3.8")), V.Null, ((V)("#6a4220")), ((V)(0.6)))), Add(Call(pa_44, V.Undef, ((V)("M0-4Q3 0.2 2.4 1.6A2.6 2.6 0 0 1-2.4 1.6Q-3 0.2 0-4Z")), ((V)("#5ab4f0")), ((V)("#2e86c8"))), Call(ci_43, V.Undef, ((V)((-0.9))), ((V)(0.8)), ((V)(0.6)), ((V)("#fff")))), Call(pa_44, V.Undef, ((V)("M0-4V4M-3.5-2L3.5 2M-3.5 2L3.5-2M-0.9-3.2L0-2.3L0.9-3.2M-0.9 3.2L0 2.3L0.9 3.2")), V.Null, ((V)("#6aaee6")), ((V)(0.7))), Add(Add(Call(pa_44, V.Undef, ((V)("M-2.2 0L-4.2-1.8V1.8Z M2.2 0L4.2-1.8V1.8Z")), ((V)("#ffb84a")), ((V)("#d9861a"))), Call(ci_43, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(2.2)), ((V)("#ff8a4a")), ((V)("#d95a2a")))), Call(pa_44, V.Undef, ((V)("M-1.4-1Q0 0.4 1.4-1")), V.Null, ((V)("#fff2d8")), ((V)(0.5)))), Add(Call(pa_44, V.Undef, ((V)("M0 4Q-3.4 3.4-3 0Q-2.6-2 -1-2.6Q-1.4-1 0-0.6Q0.2-3 1.8-4.2Q1.6-2 2.8-0.8Q3.6 3.2 0 4Z")), ((V)("#ff8a2a")), ((V)("#d95a10"))), Call(pa_44, V.Undef, ((V)("M0 3.4Q-1.6 3-1.3 1.2Q-1 0.4 0 0.2Q0.4 1 1.2 1.2Q1.6 3 0 3.4Z")), ((V)("#ffd24a")))), Add(Add(Call(pa_44, V.Undef, ((V)("M-3-1Q0-2 3-1Q2.4 3 0 4.2Q-2.4 3-3-1Z")), ((V)("#e8483c")), ((V)("#b8302a"))), Call(pa_44, V.Undef, ((V)("M-2.4-1.2L-1-2.6L0-1.6L1-2.6L2.4-1.2Q0-0.4-2.4-1.2Z")), ((V)("#5fae4a")))), InvokeC(InvokeC(Arr(Arr(((V)((-1.2))), ((V)(0.6))), Arr(((V)(1D)), ((V)(0.4))), Arr(((V)(0D)), ((V)(2D))), Arr(((V)((-1.4))), ((V)(2.2))), Arr(((V)(1.3)), ((V)(2D)))), "map", ref _mc2804[530], Fn((V _arrowThis2945, int _argc2934, V _a2936, V _a2937, V _a2938, V _a2939, V[] _rest2935) => {
V x_2942 = default;
V y_2944 = default;
{ V _t2940 = ListOf(_a2936);
{ V _t2941 = GetIdx(_t2940, 0D);
x_2942 = _t2941; }
{ V _t2943 = GetIdx(_t2940, 1D);
y_2944 = _t2943; }
}
return Call(ci_43, V.Undef, x_2942, y_2944, ((V)(0.3)), ((V)("#ffe9a0")));
}, 1, "", true)), "join", ref _mc2804[531], ((V)("")))));
ZB_48 = NewObj(10).Put("breathe", Fn((V _self2946, int _argc2947, V t_2953, V _a2950, V _a2951, V _a2952, V[] _rest2948) => {
MC[] _mc2956 = _mc;
IC[] _ic2955 = _ic;
V B_2954 = default;
if (_self2946.IsNullish) _self2946 = GlobalV;
B_2954 = GetC(t_2953, "B", ref _ic2955[623]);
Invoke(t_2953, "osc", ((V)(5600D)), ((V)(2D)), Lit(ref _sh[523], _ln[523], Add(GetC(B_2954, "sq", ref _ic2955[624]), ((V)(0.05))), Add(GetC(B_2954, "lift", ref _ic2955[625]), ((V)(0.5)))), Lit(ref _sh[524], _ln[524], ((V)((ToNum(GetC(B_2954, "sq", ref _ic2955[626])) - 0.015))), GetC(B_2954, "lift", ref _ic2955[627])), ((V)("s")));
return InvokeC(t_2953, "back", ref _mc2956[532], ((V)(300D)), Arr(((V)("sq")), ((V)("lift"))));
return default;
}, 1, "breathe", false)).Put("snore", Fn((V _self2957, int _argc2958, V t_2964, V a_2965, V X_2966, V _a2963, V[] _rest2959) => {
MC[] _mc2969 = _mc;
IC[] _ic2968 = _ic;
V B_2967 = default;
if (_self2957.IsNullish) _self2957 = GlobalV;
B_2967 = GetC(t_2964, "B", ref _ic2968[628]);
InvokeC(t_2964, "to", ref _mc2969[533], ((V)(300D)), Lit(ref _sh[525], _ln[525], ((V)(1.8))));
{
double i_2970 = 0;
i_2970 = 0D;
while (true) {
if (!((i_2970 < 3D))) break;
InvokeC(InvokeC(t_2964, "to", ref _mc2969[534], ((V)(1000D)), Lit(ref _sh[527], _ln[527], ((V)((ToNum(GetC(B_2967, "sq", ref _ic2968[632])) - 0.03))), Add(GetC(B_2967, "lift", ref _ic2968[633]), ((V)(0.6))), ((V)(0.08)), ((V)(0D))), ((V)("s"))), "to", ref _mc2969[535], ((V)(700D)), Call(o_10, V.Undef, Lit(ref _sh[526], _ln[526], Add(GetC(B_2967, "sq", ref _ic2968[629]), ((V)(0.08))), GetC(B_2967, "lift", ref _ic2968[630]), ((V)(0.45)), ((V)(0.55)), ((V)(0.5))), GetC(X_2966, "snore", ref _ic2968[631])), ((V)("o")));
i_2970++;
}
}
InvokeC(t_2964, "to", ref _mc2969[536], ((V)(400D)), Lit(ref _sh[528], _ln[528], ((V)(1D))));
return InvokeC(t_2964, "back", ref _mc2969[537], ((V)(500D)));
return default;
}, 3, "snore", false)).Put("dream", Fn((V _self2972, int _argc2973, V t_2979, V a_2980, V X_2981, V _a2978, V[] _rest2974) => {
MC[] _mc2984 = _mc;
IC[] _ic2982 = _ic;
if (_self2972.IsNullish) _self2972 = GlobalV;
InvokeC(InvokeC(Invoke(InvokeC(t_2979, "to", ref _mc2984[538], ((V)(700D)), Call(o_10, V.Undef, Lit(ref _sh[532], _ln[532], ((V)(1D)), ((V)(0.9)), ((V)(0.3)), Add((GetC(GetC(t_2979, "B", ref _ic2982[634]), "htilt", ref _ic2982[635]) is var _t2983 && Truthy(_t2983) ? _t2983 : ((V)(0D))), ((V)(3D)))), GetC(X_2981, "dream", ref _ic2982[636])), ((V)("s"))), "osc", ((V)(1800D)), ((V)(3D)), Lit(ref _sh[530], _ln[530], ((V)(0.14))), Lit(ref _sh[531], _ln[531], ((V)(0D))), ((V)("s"))), "wait", ref _mc2984[539], ((V)(1600D))), "to", ref _mc2984[540], ((V)(600D)), Lit(ref _sh[529], _ln[529], ((V)(0D))), ((V)("io")));
return InvokeC(t_2979, "back", ref _mc2984[541], ((V)(600D)));
return default;
}, 3, "dream", false)).Put("roll", Fn((V _self2985, int _argc2986, V t_2992, V s_2993, V _a2990, V _a2991, V[] _rest2987) => {
MC[] _mc3000 = _mc;
IC[] _ic2995 = _ic;
V B_2994 = default;
if (_self2985.IsNullish) _self2985 = GlobalV;
B_2994 = GetC(t_2992, "B", ref _ic2995[637]);
s_2993 = (s_2993 is var _t2996 && Truthy(_t2996) ? _t2996 : ((V)(1D)));
InvokeC(InvokeC(Invoke(InvokeC(t_2992, "to", ref _mc3000[542], ((V)(1000D)), NewObj(6).Put("turn", Add((GetC(B_2994, "turn", ref _ic2995[640]) is var _t2997 && Truthy(_t2997) ? _t2997 : ((V)(0D))), ((V)((ToNum(s_2993) * 0.5))))).Put("tilt", Add((GetC(B_2994, "tilt", ref _ic2995[641]) is var _t2998 && Truthy(_t2998) ? _t2998 : ((V)(0D))), ((V)((ToNum(s_2993) * 12D))))).Put("x", ((V)((ToNum(s_2993) * 2.2)))).Put("htilt", ((V)((ToNum(s_2993) * 12D)))).Put("sq", Add(GetC(B_2994, "sq", ref _ic2995[642]), ((V)(0.03)))).PutK(((V)((LtN(s_2993, 0D) ? "armL" : "armR"))), Add((GetC(B_2994, "armL", ref _ic2995[643]) is var _t2999 && Truthy(_t2999) ? _t2999 : ((V)(0D))), ((V)(12D)))).V, ((V)("s"))), "osc", ((V)(4400D)), ((V)(2D)), Lit(ref _sh[535], _ln[535], Add(GetC(B_2994, "sq", ref _ic2995[638]), ((V)(0.07)))), Lit(ref _sh[536], _ln[536], Add(GetC(B_2994, "sq", ref _ic2995[639]), ((V)(0.02)))), ((V)("s"))), "to", ref _mc3000[543], ((V)(260D)), Lit(ref _sh[534], _ln[534], ((V)(0.4))), ((V)("o"))), "to", ref _mc3000[544], ((V)(300D)), Lit(ref _sh[533], _ln[533], ((V)(0D))));
return InvokeC(t_2992, "back", ref _mc3000[545], ((V)(1000D)));
return default;
}, 2, "roll", false)).Put("twitch", Fn((V _self3001, int _argc3002, V t_3008, V _a3005, V _a3006, V _a3007, V[] _rest3003) => {
MC[] _mc3013 = _mc;
IC[] _ic3010 = _ic;
V B_3009 = default;
if (_self3001.IsNullish) _self3001 = GlobalV;
B_3009 = GetC(t_3008, "B", ref _ic3010[644]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3008, "to", ref _mc3013[546], ((V)(90D)), Lit(ref _sh[543], _ln[543], ((V)((-10D)))), ((V)("o"))), "to", ref _mc3013[547], ((V)(160D)), Lit(ref _sh[542], _ln[542], ((V)(4D)))), "to", ref _mc3013[548], ((V)(140D)), Lit(ref _sh[541], _ln[541], ((V)(0D)))), "wait", ref _mc3013[549], ((V)(400D))), "to", ref _mc3013[550], ((V)(110D)), Lit(ref _sh[540], _ln[540], Add((GetC(B_3009, "footL", ref _ic3010[646]) is var _t3012 && Truthy(_t3012) ? _t3012 : ((V)(0D))), ((V)(2.4)))), ((V)("o"))), "to", ref _mc3013[551], ((V)(300D)), Lit(ref _sh[539], _ln[539], (GetC(B_3009, "footL", ref _ic3010[645]) is var _t3011 && Truthy(_t3011) ? _t3011 : ((V)(0D))))), "wait", ref _mc3013[552], ((V)(300D))), "to", ref _mc3013[553], ((V)(200D)), Lit(ref _sh[538], _ln[538], ((V)(0.35))), ((V)("o"))), "to", ref _mc3013[554], ((V)(300D)), Lit(ref _sh[537], _ln[537], ((V)(0D))));
return InvokeC(t_3008, "back", ref _mc3013[555], ((V)(300D)));
return default;
}, 1, "twitch", false)).Put("nuzzle", Fn((V _self3014, int _argc3015, V t_3021, V _a3018, V _a3019, V _a3020, V[] _rest3016) => {
MC[] _mc3026 = _mc;
IC[] _ic3023 = _ic;
V B_3022 = default;
if (_self3014.IsNullish) _self3014 = GlobalV;
B_3022 = GetC(t_3021, "B", ref _ic3023[647]);
Invoke(InvokeC(t_3021, "to", ref _mc3026[556], ((V)(600D)), Lit(ref _sh[546], _ln[546], Add((GetC(B_3022, "htilt", ref _ic3023[648]) is var _t3024 && Truthy(_t3024) ? _t3024 : ((V)(0D))), ((V)(6D))), Add((GetC(B_3022, "pitch", ref _ic3023[649]) is var _t3025 && Truthy(_t3025) ? _t3025 : ((V)(0D))), ((V)(0.08))), Add(GetC(B_3022, "sq", ref _ic3023[650]), ((V)(0.04))), ((V)(0.7))), ((V)("s"))), "osc", ((V)(1500D)), ((V)(3D)), Lit(ref _sh[544], _ln[544], ((V)(0.8))), Lit(ref _sh[545], _ln[545], ((V)((-0.8)))), ((V)("s")));
return InvokeC(t_3021, "back", ref _mc3026[557], ((V)(700D)));
return default;
}, 1, "nuzzle", false)).Put("curl", Fn((V _self3027, int _argc3028, V t_3034, V _a3031, V _a3032, V _a3033, V[] _rest3029) => {
MC[] _mc3041 = _mc;
IC[] _ic3036 = _ic;
V B_3035 = default;
if (_self3027.IsNullish) _self3027 = GlobalV;
B_3035 = GetC(t_3034, "B", ref _ic3036[651]);
InvokeC(InvokeC(t_3034, "to", ref _mc3041[558], ((V)(1000D)), Lit(ref _sh[547], _ln[547], ((V)(1D)), Add(GetC(B_3035, "sq", ref _ic3036[652]), ((V)(0.05))), ((V)((ToNum((GetC(B_3035, "pitch", ref _ic3036[653]) is var _t3037 && Truthy(_t3037) ? _t3037 : ((V)(0D)))) - 0.08))), Add((GetC(B_3035, "htilt", ref _ic3036[654]) is var _t3038 && Truthy(_t3038) ? _t3038 : ((V)(0D))), ((V)(3D))), Add((GetC(B_3035, "footL", ref _ic3036[655]) is var _t3039 && Truthy(_t3039) ? _t3039 : ((V)(0D))), ((V)(0.6))), Add((GetC(B_3035, "footR", ref _ic3036[656]) is var _t3040 && Truthy(_t3040) ? _t3040 : ((V)(0D))), ((V)(0.6)))), ((V)("s"))), "wait", ref _mc3041[559], ((V)(2000D)));
return InvokeC(t_3034, "back", ref _mc3041[560], ((V)(900D)));
return default;
}, 1, "curl", false)).Put("peek", Fn((V _self3042, int _argc3043, V t_3049, V _a3046, V _a3047, V _a3048, V[] _rest3044) => {
MC[] _mc3050 = _mc;
if (_self3042.IsNullish) _self3042 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_3049, "to", ref _mc3050[561], ((V)(300D)), Lit(ref _sh[550], _ln[550], ((V)(0D)), ((V)(1D)), ((V)(0.5)), ((V)(0.3)), ((V)(0D))), ((V)("o"))), "wait", ref _mc3050[562], ((V)(1300D))), "to", ref _mc3050[563], ((V)(500D)), Lit(ref _sh[549], _ln[549], ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc3050[564], ((V)(500D)), Lit(ref _sh[548], _ln[548], ((V)(1D))));
return InvokeC(t_3049, "back", ref _mc3050[565], ((V)(300D)));
return default;
}, 1, "peek", false)).Put("knead", Fn((V _self3051, int _argc3052, V t_3058, V _a3055, V _a3056, V _a3057, V[] _rest3053) => {
MC[] _mc3061 = _mc;
IC[] _ic3060 = _ic;
V B_3059 = default;
if (_self3051.IsNullish) _self3051 = GlobalV;
B_3059 = GetC(t_3058, "B", ref _ic3060[657]);
Invoke(InvokeC(t_3058, "to", ref _mc3061[566], ((V)(300D)), Lit(ref _sh[553], _ln[553], ((V)(0.7)))), "osc", ((V)(2400D)), ((V)(6D)), Lit(ref _sh[551], _ln[551], Add(GetC(B_3059, "hLy", ref _ic3060[658]), ((V)(3D))), GetC(B_3059, "hRy", ref _ic3060[659]), Add(GetC(B_3059, "sq", ref _ic3060[660]), ((V)(0.01)))), Lit(ref _sh[552], _ln[552], GetC(B_3059, "hLy", ref _ic3060[661]), Add(GetC(B_3059, "hRy", ref _ic3060[662]), ((V)(3D))), GetC(B_3059, "sq", ref _ic3060[663])), ((V)("s")));
return InvokeC(t_3058, "back", ref _mc3061[567], ((V)(400D)));
return default;
}, 1, "knead", false)).Put("shift", Fn((V _self3062, int _argc3063, V t_3069, V _a3066, V _a3067, V _a3068, V[] _rest3064) => {
MC[] _mc3076 = _mc;
IC[] _ic3071 = _ic;
V B_3070 = default;
if (_self3062.IsNullish) _self3062 = GlobalV;
B_3070 = GetC(t_3069, "B", ref _ic3071[664]);
Invoke(InvokeC(t_3069, "to", ref _mc3076[568], ((V)(1100D)), Lit(ref _sh[556], _ln[556], ((V)((-ToNum((GetC(B_3070, "turn", ref _ic3071[667]) is var _t3072 && Truthy(_t3072) ? _t3072 : ((V)(0D))))))), ((V)((-ToNum((GetC(B_3070, "tilt", ref _ic3071[668]) is var _t3073 && Truthy(_t3073) ? _t3073 : ((V)(0D))))))), ((V)((-ToNum((GetC(B_3070, "htilt", ref _ic3071[669]) is var _t3074 && Truthy(_t3074) ? _t3074 : ((V)(0D))))))), ((V)((-ToNum((GetC(B_3070, "lean", ref _ic3071[670]) is var _t3075 && Truthy(_t3075) ? _t3075 : ((V)(0D))))))), Add(GetC(B_3070, "sq", ref _ic3071[671]), ((V)(0.05)))), ((V)("s"))), "osc", ((V)(4000D)), ((V)(2D)), Lit(ref _sh[554], _ln[554], Add(GetC(B_3070, "sq", ref _ic3071[665]), ((V)(0.07)))), Lit(ref _sh[555], _ln[555], Add(GetC(B_3070, "sq", ref _ic3071[666]), ((V)(0.03)))), ((V)("s")));
return InvokeC(t_3069, "back", ref _mc3076[569], ((V)(1100D)));
return default;
}, 1, "shift", false)).V;
SORD_49 = Lit(ref _sh[557], _ln[557], Arr(((V)("breathe")), ((V)("dream")), ((V)("snore")), Arr(((V)("roll")), ((V)(1D))), ((V)("twitch")), ((V)("sig")), ((V)("breathe")), Arr(((V)("roll")), ((V)((-1D)))), ((V)("snore")), ((V)("nuzzle"))), Arr(((V)("breathe")), ((V)("dream")), Arr(((V)("roll")), ((V)((-1D)))), ((V)("snore")), ((V)("sig")), ((V)("twitch")), Arr(((V)("roll")), ((V)(1D))), ((V)("nuzzle"))), Arr(((V)("breathe")), ((V)("dream")), ((V)("curl")), ((V)("peek")), ((V)("sig")), ((V)("snore")), ((V)("knead")), ((V)("shift"))));
BED_54 = NewObj(0).V;
BATH0_56 = Call(o_10, V.Undef, Lit(ref _sh[558], _ln[558], ((V)(1D)), ((V)(0.08)), ((V)(0D)), ((V)(9D)), ((V)(0.74)), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0.85)), ((V)(0.35)), ((V)(0.2)), ((V)(0.05)), ((V)(26D)), ((V)(26D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), Call(both_13, V.Undef, ((V)(3D)), ((V)((-3D)))));
SHOW0_57 = Lit(ref _sh[559], _ln[559], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.7)), ((V)(1D)), ((V)(0.5)), ((V)(0.9)), ((V)(0.4)), ((V)((-0.1))), ((V)(0D)), ((V)(0D)));
SWIM0_58 = Call(o_10, V.Undef, Lit(ref _sh[560], _ln[560], ((V)(0D)), ((V)(0.03)), ((V)(0D)), ((V)(7D)), ((V)(0.8)), ((V)((-0.1))), ((V)(0.7)), ((V)(0.3)), ((V)(38D)), ((V)(38D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), Call(both_13, V.Undef, ((V)(1D)), ((V)((-4D)))));
SWS_59 = Lit(ref _sh[564], _ln[564], NewObj(0).V, Lit(ref _sh[561], _ln[561], ((V)(9D)), ((V)(0.86)), ((V)(24D)), ((V)(24D)), ((V)((-0.04)))), Lit(ref _sh[562], _ln[562], ((V)(2D)), ((V)(0.55)), ((V)(30D)), ((V)(30D))), Lit(ref _sh[563], _ln[563], ((V)(5D)), ((V)(0.7)), ((V)(20D)), ((V)(20D)), ((V)(0.05))));
TB_62 = NewObj(7).Put("soak", Fn((V _self3077, int _argc3078, V t_3084, V _a3081, V _a3082, V _a3083, V[] _rest3079) => {
MC[] _mc3087 = _mc;
IC[] _ic3086 = _ic;
V B_3085 = default;
if (_self3077.IsNullish) _self3077 = GlobalV;
B_3085 = GetC(t_3084, "B", ref _ic3086[672]);
InvokeC(InvokeC(InvokeC(InvokeC(t_3084, "to", ref _mc3087[570], ((V)(900D)), Lit(ref _sh[566], _ln[566], Add(GetC(B_3085, "sk", ref _ic3086[673]), ((V)(2.5))), ((V)(0.85)), ((V)(1D)), ((V)(0.15)), Add(GetC(B_3085, "sq", ref _ic3086[674]), ((V)(0.04)))), ((V)("s"))), "wait", ref _mc3087[571], ((V)(1300D))), "to", ref _mc3087[572], ((V)(700D)), Lit(ref _sh[565], _ln[565], ((V)(0D)))), "wait", ref _mc3087[573], ((V)(400D)));
return InvokeC(t_3084, "back", ref _mc3087[574], ((V)(700D)));
return default;
}, 1, "soak", false)).Put("scrub", Fn((V _self3088, int _argc3089, V t_3095, V _a3092, V _a3093, V _a3094, V[] _rest3090) => {
MC[] _mc3098 = _mc;
IC[] _ic3097 = _ic;
V B_3096 = default;
if (_self3088.IsNullish) _self3088 = GlobalV;
B_3096 = GetC(t_3095, "B", ref _ic3097[675]);
InvokeC(Invoke(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_3095, "to", ref _mc3098[575], ((V)(300D)), Lit(ref _sh[574], _ln[574], ((V)(1D))), ((V)("o"))), "to", ref _mc3098[576], ((V)(420D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-17D)))), Lit(ref _sh[573], _ln[573], ((V)(118D)), ((V)(5D)), ((V)(0.6)))), ((V)("io"))), "osc", ((V)(1500D)), ((V)(6D)), Lit(ref _sh[571], _ln[571], ((V)(2D)), ((V)(7D)), ((V)(0.5))), Lit(ref _sh[572], _ln[572], ((V)((-4D))), ((V)(3D)), ((V)(0.8))), ((V)("s"))), "fx", ref _mc3098[577], ((V)("foam")), ((V)("head")), ((V)(2D))), "to", ref _mc3098[578], ((V)(380D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-9D)))), Lit(ref _sh[570], _ln[570], ((V)(40D)), ((V)(1D)))), ((V)("io"))), "osc", ((V)(1000D)), ((V)(4D)), Lit(ref _sh[568], _ln[568], ((V)((-7D))), ((V)(0.5))), Lit(ref _sh[569], _ln[569], ((V)((-10D))), ((V)(0.2))), ((V)("s"))), "to", ref _mc3098[579], ((V)(260D)), Lit(ref _sh[567], _ln[567], ((V)(0D)), ((V)(0D))));
return InvokeC(t_3095, "back", ref _mc3098[580], ((V)(500D)), Arr(((V)("armR")), ((V)("hRx")), ((V)("hRy")), ((V)("htilt")), ((V)("close")), ((V)("sqz"))));
return default;
}, 1, "scrub", false)).Put("bubbles", Fn((V _self3099, int _argc3100, V t_3106, V _a3103, V _a3104, V _a3105, V[] _rest3101) => {
MC[] _mc3109 = _mc;
if (_self3099.IsNullish) _self3099 = GlobalV;
{
double i_3107 = 0;
i_3107 = 0D;
while (true) {
if (!((i_3107 < 2D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_3106, "to", ref _mc3109[581], ((V)(320D)), Lit(ref _sh[577], _ln[577], ((V)(0.75)), ((V)(0D)), ((V)(0.2))), ((V)("io"))), "to", ref _mc3109[582], ((V)(260D)), Lit(ref _sh[576], _ln[576], ((V)(0D)), ((V)(0.3)), ((V)(0.45))), ((V)("o"))), "fx", ref _mc3109[583], ((V)((NumTruthy(i_3107) ? "bigbubble" : "bubble"))), ((V)("mouth")), ((V)(2D))), "to", ref _mc3109[584], ((V)(700D)), Lit(ref _sh[575], _ln[575], ((V)((-0.9))), ((V)(0.5)), ((V)(0.5)), ((V)(0.1)), ((V)(1D))), ((V)("s")));
i_3107++;
}
}
InvokeC(InvokeC(t_3106, "to", ref _mc3109[585], ((V)(300D)), Lit(ref _sh[578], _ln[578], ((V)(1D)), ((V)(0.6)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "wait", ref _mc3109[586], ((V)(400D)));
return InvokeC(t_3106, "back", ref _mc3109[587], ((V)(500D)));
return default;
}, 1, "bubbles", false)).Put("duck", Fn((V _self3110, int _argc3111, V t_3117, V _a3114, V _a3115, V _a3116, V[] _rest3112) => {
MC[] _mc3118 = _mc;
if (_self3110.IsNullish) _self3110 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3117, "to", ref _mc3118[588], ((V)(500D)), Lit(ref _sh[584], _ln[584], ((V)(0.9)), ((V)(0.5)), ((V)(0.22)), ((V)(4D))), ((V)("io"))), "to", ref _mc3118[589], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(13D)), ((V)(0D))), Lit(ref _sh[583], _ln[583], ((V)(30D)))), ((V)("io"))), "to", ref _mc3118[590], ((V)(160D)), Lit(ref _sh[582], _ln[582], ((V)((-0.25)))), ((V)("o"))), "to", ref _mc3118[591], ((V)(500D)), Lit(ref _sh[581], _ln[581], ((V)(0.35)), ((V)((-8D))), ((V)(0.7)), ((V)(0.45)), ((V)(1D))), ((V)("o"))), "fx", ref _mc3118[592], ((V)("note")), ((V)("head"))), "to", ref _mc3118[593], ((V)(400D)), Lit(ref _sh[580], _ln[580], ((V)(0.7)), ((V)(1D)))), "wait", ref _mc3118[594], ((V)(500D))), "to", ref _mc3118[595], ((V)(900D)), Lit(ref _sh[579], _ln[579], ((V)(0D))), ((V)("s")));
return InvokeC(t_3117, "back", ref _mc3118[596], ((V)(500D)), Arr(((V)("lx")), ((V)("ly")), ((V)("turn")), ((V)("htilt")), ((V)("armR")), ((V)("hRx")), ((V)("hRy")), ((V)("wide")), ((V)("open")), ((V)("hap")), ((V)("sqz")), ((V)("smile"))));
return default;
}, 1, "duck", false)).Put("splash", Fn((V _self3119, int _argc3120, V t_3126, V _a3123, V _a3124, V _a3125, V[] _rest3121) => {
MC[] _mc3129 = _mc;
IC[] _ic3128 = _ic;
V B_3127 = default;
if (_self3119.IsNullish) _self3119 = GlobalV;
B_3127 = GetC(t_3126, "B", ref _ic3128[676]);
InvokeC(t_3126, "to", ref _mc3129[597], ((V)(200D)), Lit(ref _sh[585], _ln[585], ((V)(1D)), ((V)(1D)), ((V)(0.4))));
{
double i_3130 = 0;
i_3130 = 0D;
while (true) {
if (!((i_3130 < 3D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3126, "to", ref _mc3129[598], ((V)(220D)), Lit(ref _sh[588], _ln[588], ((V)(75D)), ((V)(75D)), ((V)((-8D))), ((V)((-8D))), ((V)(0.8))), ((V)("o"))), "to", ref _mc3129[599], ((V)(150D)), Lit(ref _sh[587], _ln[587], ((V)(18D)), ((V)(18D)), GetC(B_3127, "hLy", ref _ic3128[677]), GetC(B_3127, "hRy", ref _ic3128[678]), ((V)(0D)), ((V)(0.8))), ((V)("i"))), "fx", ref _mc3129[600], ((V)("splash")), ((V)("sideL")), ((V)(5D))), "fx", ref _mc3129[601], ((V)("splash")), ((V)("sideR")), ((V)(5D))), "to", ref _mc3129[602], ((V)(180D)), Lit(ref _sh[586], _ln[586], ((V)(0.3))));
i_3130++;
}
}
return InvokeC(t_3126, "back", ref _mc3129[603], ((V)(420D)));
return default;
}, 1, "splash", false)).Put("foamhat", Fn((V _self3132, int _argc3133, V t_3139, V _a3136, V _a3137, V _a3138, V[] _rest3134) => {
MC[] _mc3140 = _mc;
if (_self3132.IsNullish) _self3132 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3139, "to", ref _mc3140[604], ((V)(1400D)), Lit(ref _sh[592], _ln[592], ((V)(1.7)), ((V)((-1D))), ((V)(0.18)), ((V)(0.5))), ((V)("s"))), "to", ref _mc3140[605], ((V)(300D)), Lit(ref _sh[591], _ln[591], ((V)(0.7)), ((V)(1D)), ((V)(1D)), ((V)(0.3))), ((V)("o"))), "wait", ref _mc3140[606], ((V)(400D))), "to", ref _mc3140[607], ((V)(320D)), Lit(ref _sh[590], _ln[590], ((V)(0.8)), ((V)((-0.6))), ((V)(0D))), ((V)("io"))), "to", ref _mc3140[608], ((V)(260D)), Lit(ref _sh[589], _ln[589], ((V)(0D)), ((V)(0.35)), ((V)(0D)), ((V)((-0.05)))), ((V)("o"))), "fx", ref _mc3140[609], ((V)("foam")), ((V)("head")), ((V)(4D))), "fx", ref _mc3140[610], ((V)("bubble")), ((V)("head")), ((V)(3D))), "wait", ref _mc3140[611], ((V)(300D)));
return InvokeC(t_3139, "back", ref _mc3140[612], ((V)(500D)));
return default;
}, 1, "foamhat", false)).Put("sing", Fn((V _self3141, int _argc3142, V t_3148, V _a3145, V _a3146, V _a3147, V[] _rest3143) => {
MC[] _mc3149 = _mc;
if (_self3141.IsNullish) _self3141 = GlobalV;
InvokeC(Invoke(InvokeC(InvokeC(t_3148, "to", ref _mc3149[613], ((V)(300D)), Lit(ref _sh[595], _ln[595], ((V)(0.6)), ((V)(0.9)), ((V)(0.35)), ((V)(0.6)))), "fx", ref _mc3149[614], ((V)("note")), ((V)("head"))), "osc", ((V)(2400D)), ((V)(4D)), Lit(ref _sh[593], _ln[593], ((V)(7D)), ((V)(0.8)), ((V)(0.45))), Lit(ref _sh[594], _ln[594], ((V)((-7D))), ((V)((-0.8))), ((V)(0.25))), ((V)("s"))), "fx", ref _mc3149[615], ((V)("note")), ((V)("head")));
return InvokeC(t_3148, "back", ref _mc3149[616], ((V)(450D)));
return default;
}, 1, "sing", false)).V;
SB0_63 = NewObj(5).Put("lather", Fn((V _self3150, int _argc3151, V t_3157, V _a3154, V _a3155, V _a3156, V[] _rest3152) => {
MC[] _mc3165 = _mc;
IC[] _ic3158 = _ic;
if (_self3150.IsNullish) _self3150 = GlobalV;
InvokeC(InvokeC(Invoke(InvokeC(t_3157, "to", ref _mc3165[617], ((V)(380D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(4D)), ((V)((-18D)))), Lit(ref _sh[599], _ln[599], ((V)(120D)), ((V)(120D)), ((V)(0.9)), ((V)(1D)))), ((V)("io"))), "osc", ((V)(1800D)), ((V)(6D)), Lit(ref _sh[597], _ln[597], ((V)(6D)), ((V)((-1D))), ((V)(0.6)), ((V)(4D))), Lit(ref _sh[598], _ln[598], ((V)(1D)), ((V)((-6D))), ((V)(1D)), ((V)((-4D)))), ((V)("s"))), "fx", ref _mc3165[618], ((V)("foam")), ((V)("head")), ((V)(3D))), "to", ref _mc3165[619], ((V)(420D)), Lit(ref _sh[596], _ln[596], (GetC(GetC(t_3157, "B", ref _ic3158[679]), "armL", ref _ic3158[680]) is var _t3159 && Truthy(_t3159) ? _t3159 : ((V)(0D))), (GetC(GetC(t_3157, "B", ref _ic3158[681]), "armR", ref _ic3158[682]) is var _t3160 && Truthy(_t3160) ? _t3160 : ((V)(0D))), (GetC(GetC(t_3157, "B", ref _ic3158[683]), "hLx", ref _ic3158[684]) is var _t3161 && Truthy(_t3161) ? _t3161 : ((V)(0D))), (GetC(GetC(t_3157, "B", ref _ic3158[685]), "hRx", ref _ic3158[686]) is var _t3162 && Truthy(_t3162) ? _t3162 : ((V)(0D))), (GetC(GetC(t_3157, "B", ref _ic3158[687]), "hLy", ref _ic3158[688]) is var _t3163 && Truthy(_t3163) ? _t3163 : ((V)(0D))), (GetC(GetC(t_3157, "B", ref _ic3158[689]), "hRy", ref _ic3158[690]) is var _t3164 && Truthy(_t3164) ? _t3164 : ((V)(0D))), ((V)(1.1))), ((V)("io")));
return InvokeC(t_3157, "back", ref _mc3165[620], ((V)(300D)), Arr(((V)("close")), ((V)("smile")), ((V)("htilt"))));
return default;
}, 1, "lather", false)).Put("rinse", Fn((V _self3166, int _argc3167, V t_3173, V _a3170, V _a3171, V _a3172, V[] _rest3168) => {
MC[] _mc3174 = _mc;
if (_self3166.IsNullish) _self3166 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_3173, "to", ref _mc3174[621], ((V)(500D)), Lit(ref _sh[604], _ln[604], ((V)((-0.32))), ((V)(1D)), ((V)(0.3)), ((V)(0.6))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[602], _ln[602], ((V)(0.45)), ((V)(0.3))), Lit(ref _sh[603], _ln[603], ((V)(0.15)), ((V)(0D))), ((V)("s"))), "to", ref _mc3174[622], ((V)(900D)), Lit(ref _sh[601], _ln[601], ((V)(0D))), ((V)("io"))), "fx", ref _mc3174[623], ((V)("drop")), ((V)("head")), ((V)(5D))), "to", ref _mc3174[624], ((V)(240D)), Lit(ref _sh[600], _ln[600], ((V)((-0.05))), ((V)(0D)), ((V)(0.5)), ((V)(0.2))), ((V)("o"))), "e", ref _mc3174[625], ((V)("blink2")));
return InvokeC(t_3173, "back", ref _mc3174[626], ((V)(500D)));
return default;
}, 1, "rinse", false)).Put("sing", Fn((V _self3175, int _argc3176, V t_3182, V _a3179, V _a3180, V _a3181, V[] _rest3177) => {
MC[] _mc3183 = _mc;
if (_self3175.IsNullish) _self3175 = GlobalV;
InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_3182, "to", ref _mc3183[627], ((V)(380D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-12D)))), Lit(ref _sh[607], _ln[607], ((V)(34D)), ((V)(0.55)), ((V)(0.45)), ((V)(0.6)))), ((V)("io"))), "fx", ref _mc3183[628], ((V)("note")), ((V)("head"))), "osc", ((V)(2600D)), ((V)(4D)), Lit(ref _sh[605], _ln[605], ((V)(8D)), ((V)(0.8)), ((V)(0.55))), Lit(ref _sh[606], _ln[606], ((V)((-8D))), ((V)((-0.8))), ((V)(0.3))), ((V)("s"))), "fx", ref _mc3183[629], ((V)("note")), ((V)("head"))), "fx", ref _mc3183[630], ((V)("note")), ((V)("head")));
return InvokeC(t_3182, "back", ref _mc3183[631], ((V)(500D)));
return default;
}, 1, "sing", false)).Put("turn", Fn((V _self3184, int _argc3185, V t_3191, V _a3188, V _a3189, V _a3190, V[] _rest3186) => {
MC[] _mc3192 = _mc;
if (_self3184.IsNullish) _self3184 = GlobalV;
InvokeC(InvokeC(t_3191, "to", ref _mc3192[632], ((V)(1800D)), Lit(ref _sh[609], _ln[609], ((V)(360D)), ((V)(0.8))), ((V)("io"))), "to", ref _mc3192[633], ((V)(10D)), Lit(ref _sh[608], _ln[608], ((V)(0D))));
return InvokeC(t_3191, "back", ref _mc3192[634], ((V)(300D)), Arr(((V)("close"))));
return default;
}, 1, "turn", false)).Put("shiver", Fn((V _self3193, int _argc3194, V t_3200, V _a3197, V _a3198, V _a3199, V[] _rest3195) => {
MC[] _mc3203 = _mc;
IC[] _ic3201 = _ic;
if (_self3193.IsNullish) _self3193 = GlobalV;
InvokeC(InvokeC(Invoke(InvokeC(t_3200, "to", ref _mc3203[635], ((V)(120D)), Lit(ref _sh[614], _ln[614], ((V)(1D)), ((V)((ToNum((GetC(GetC(t_3200, "B", ref _ic3201[691]), "sq", ref _ic3201[692]) is var _t3202 && Truthy(_t3202) ? _t3202 : ((V)(0D)))) - 0.05))), ((V)(0.4)), ((V)(0.5)), ((V)(30D)), ((V)(30D))), ((V)("o"))), "osc", ((V)(600D)), ((V)(6D)), Lit(ref _sh[612], _ln[612], ((V)(0.6))), Lit(ref _sh[613], _ln[613], ((V)((-0.6)))), ((V)("l"))), "to", ref _mc3203[636], ((V)(240D)), Lit(ref _sh[611], _ln[611], ((V)(0.6)), ((V)(0D)))), "to", ref _mc3203[637], ((V)(300D)), Lit(ref _sh[610], _ln[610], ((V)(0D)), ((V)(1D))));
return InvokeC(t_3200, "back", ref _mc3203[638], ((V)(420D)));
return default;
}, 1, "shiver", false)).V;
WB0_64 = NewObj(5).Put("back", Fn((V _self3204, int _argc3205, V t_3211, V _a3208, V _a3209, V _a3210, V[] _rest3206) => {
MC[] _mc3216 = _mc;
IC[] _ic3213 = _ic;
V B_3212 = default;
if (_self3204.IsNullish) _self3204 = GlobalV;
B_3212 = GetC(t_3211, "B", ref _ic3213[693]);
Invoke(InvokeC(t_3211, "to", ref _mc3216[639], ((V)(800D)), Lit(ref _sh[617], _ln[617], ((V)(0.45)), ((V)((ToNum(GetC(B_3212, "sk", ref _ic3213[696])) - 2.5))), ((V)((ToNum(GetC(B_3212, "wd", ref _ic3213[697])) * 0.85))), ((V)(0.75)), ((V)(1D)), ((V)(96D)), ((V)(96D)), ((V)((-2D))), ((V)((-2D))), ((V)(0D))), ((V)("s"))), "osc", ((V)(2600D)), ((V)(2D)), Lit(ref _sh[615], _ln[615], Add((GetC(B_3212, "lift", ref _ic3213[694]) is var _t3214 && Truthy(_t3214) ? _t3214 : ((V)(0D))), ((V)(0.8))), ((V)(2D))), Lit(ref _sh[616], _ln[616], (GetC(B_3212, "lift", ref _ic3213[695]) is var _t3215 && Truthy(_t3215) ? _t3215 : ((V)(0D))), ((V)((-2D)))), ((V)("s")));
return InvokeC(t_3211, "back", ref _mc3216[640], ((V)(800D)));
return default;
}, 1, "back", false)).Put("dive", Fn((V _self3217, int _argc3218, V t_3224, V _a3221, V _a3222, V _a3223, V[] _rest3219) => {
MC[] _mc3231 = _mc;
IC[] _ic3225 = _ic;
if (_self3217.IsNullish) _self3217 = GlobalV;
InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3224, "to", ref _mc3231[641], ((V)(300D)), Lit(ref _sh[623], _ln[623], ((V)(0.7)), ((V)(1D)), ((V)(0D))), ((V)("io"))), "to", ref _mc3231[642], ((V)(420D)), Lit(ref _sh[622], _ln[622], ((V)(1D)), ((V)((ToNum((GetC(GetC(t_3224, "B", ref _ic3225[706]), "sq", ref _ic3225[707]) is var _t3230 && Truthy(_t3230) ? _t3230 : ((V)(0D)))) - 0.05)))), ((V)("i"))), "fx", ref _mc3231[643], ((V)("splash")), ((V)("head")), ((V)(5D))), "wait", ref _mc3231[644], ((V)(300D))), "fx", ref _mc3231[645], ((V)("bubble")), ((V)("head")), ((V)(3D))), "wait", ref _mc3231[646], ((V)(600D))), "fx", ref _mc3231[647], ((V)("bubble")), ((V)("head")), ((V)(2D))), "wait", ref _mc3231[648], ((V)(300D))), "to", ref _mc3231[649], ((V)(240D)), Lit(ref _sh[621], _ln[621], ((V)(0D)), ((V)(0D)), Add((GetC(GetC(t_3224, "B", ref _ic3225[702]), "lift", ref _ic3225[703]) is var _t3228 && Truthy(_t3228) ? _t3228 : ((V)(0D))), ((V)(3D))), ((V)((ToNum((GetC(GetC(t_3224, "B", ref _ic3225[704]), "sq", ref _ic3225[705]) is var _t3229 && Truthy(_t3229) ? _t3229 : ((V)(0D)))) - 0.08))), ((V)(0D)), ((V)(0.8)), ((V)(0.4))), ((V)("o"))), "fx", ref _mc3231[650], ((V)("splash")), ((V)("head")), ((V)(7D))), "to", ref _mc3231[651], ((V)(240D)), Lit(ref _sh[620], _ln[620], (GetC(GetC(t_3224, "B", ref _ic3225[698]), "lift", ref _ic3225[699]) is var _t3226 && Truthy(_t3226) ? _t3226 : ((V)(0D))), (GetC(GetC(t_3224, "B", ref _ic3225[700]), "sq", ref _ic3225[701]) is var _t3227 && Truthy(_t3227) ? _t3227 : ((V)(0D)))), ((V)("i"))), "osc", ((V)(500D)), ((V)(4D)), Lit(ref _sh[618], _ln[618], ((V)(9D))), Lit(ref _sh[619], _ln[619], ((V)((-9D)))), ((V)("l"))), "fx", ref _mc3231[652], ((V)("drop")), ((V)("head")), ((V)(4D)));
return InvokeC(t_3224, "back", ref _mc3231[653], ((V)(400D)));
return default;
}, 1, "dive", false)).Put("splash", Fn((V _self3232, int _argc3233, V t_3239, V _a3236, V _a3237, V _a3238, V[] _rest3234) => {
MC[] _mc3240 = _mc;
if (_self3232.IsNullish) _self3232 = GlobalV;
InvokeC(TB_62, "splash", ref _mc3240[654], t_3239);
return t_3239;
return default;
}, 1, "splash", false)).Put("spout", Fn((V _self3241, int _argc3242, V t_3248, V _a3245, V _a3246, V _a3247, V[] _rest3243) => {
MC[] _mc3249 = _mc;
if (_self3241.IsNullish) _self3241 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3248, "to", ref _mc3249[655], ((V)(300D)), Lit(ref _sh[626], _ln[626], ((V)(0.8)), ((V)(0D))), ((V)("io"))), "to", ref _mc3249[656], ((V)(160D)), Lit(ref _sh[625], _ln[625], ((V)(0D)), ((V)(0.45)), ((V)(0.5))), ((V)("o"))), "fx", ref _mc3249[657], ((V)("gush")), ((V)("mouth")), ((V)(4D))), "fx", ref _mc3249[658], ((V)("splash")), ((V)("mouth")), ((V)(4D))), "wait", ref _mc3249[659], ((V)(260D))), "to", ref _mc3249[660], ((V)(200D)), Lit(ref _sh[624], _ln[624], ((V)(1D)), ((V)(0.6)), ((V)(1D)))), "wait", ref _mc3249[661], ((V)(300D)));
return InvokeC(t_3248, "back", ref _mc3249[662], ((V)(400D)));
return default;
}, 1, "spout", false)).Put("wave", Fn((V _self3250, int _argc3251, V t_3257, V _a3254, V _a3255, V _a3256, V[] _rest3252) => {
MC[] _mc3258 = _mc;
if (_self3250.IsNullish) _self3250 = GlobalV;
InvokeC(BEAT_16, "wave", ref _mc3258[663], t_3257, ((V)(1D)));
return t_3257;
return default;
}, 1, "wave", false)).V;
WORD_65 = Lit(ref _sh[627], _ln[627], Arr(((V)("soak")), ((V)("scrub")), ((V)("bubbles")), ((V)("duck")), ((V)("sig")), ((V)("splash")), ((V)("foamhat")), ((V)("sing"))), Arr(((V)("lather")), ((V)("rinse")), ((V)("sing")), ((V)("sig")), ((V)("turn")), ((V)("shiver"))), Arr(((V)("back")), ((V)("splash")), ((V)("dive")), ((V)("sig")), ((V)("spout")), ((V)("wave"))));
WAT_73 = NewObj(0).V;
SetC(ICON_45, "cookie", Add(Add(Add(Add(Add(Call(ci_43, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(3.6)), ((V)("#e2a85a")), ((V)("#a8702e"))), Call(ci_43, V.Undef, ((V)((-1.2))), ((V)((-1.1))), ((V)(0.6)), ((V)("#5a3420")))), Call(ci_43, V.Undef, ((V)(1.4)), ((V)((-0.3))), ((V)(0.7)), ((V)("#5a3420")))), Call(ci_43, V.Undef, ((V)((-0.3))), ((V)(1.5)), ((V)(0.6)), ((V)("#5a3420")))), Call(ci_43, V.Undef, ((V)(1.7)), ((V)(1.9)), ((V)(0.4)), ((V)("#5a3420")))), Call(ci_43, V.Undef, ((V)((-1.9))), ((V)(0.9)), ((V)(0.4)), ((V)("#5a3420")))), ref _ic2411[708]);
SWG0_75 = Lit(ref _sh[628], _ln[628], ((V)(118D)), ((V)(118D)), ((V)((-1D))), ((V)(1D)), ((V)((-3D))), ((V)((-3D))), ((V)(0.9)), ((V)(0.4)));
RID0_76 = Call(o_10, V.Undef, Lit(ref _sh[629], _ln[629], ((V)(26D)), ((V)(26D)), ((V)(0.85)), ((V)(0.4)), ((V)(0.8)), ((V)(0.8))), Call(both_13, V.Undef, ((V)(10D)), ((V)((-3D)))));
CK0_77 = Call(o_10, V.Undef, Lit(ref _sh[630], _ln[630], ((V)(0D)), ((V)(0D)), ((V)((-0.12))), ((V)(0.6)), ((V)(0.6)), ((V)(0.2)), ((V)(40D)), ((V)(14D))), Call(hand_12, V.Undef, ((V)(1D)), ((V)(12D)), ((V)((-3D)))), Call(hand_12, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)(2D))));
PB_78 = NewObj(6).Put("wheee", Fn((V _self3259, int _argc3260, V t_3266, V X_3267, V _a3264, V _a3265, V[] _rest3261) => {
MC[] _mc3273 = _mc;
IC[] _ic3269 = _ic;
V B_3268 = default;
if (_self3259.IsNullish) _self3259 = GlobalV;
B_3268 = GetC(t_3266, "B", ref _ic3269[709]);
InvokeC(t_3266, "to", ref _mc3273[664], ((V)(300D)), Call(o_10, V.Undef, Lit(ref _sh[631], _ln[631], ((V)(0.6)), ((V)(0.6)), ((V)(0.8)), ((V)(1D)), ((V)(1D)), Add((GetC(B_3268, "pitch", ref _ic3269[710]) is var _t3270 && Truthy(_t3270) ? _t3270 : ((V)(0D))), ((V)(0.16))), Add((GetC(B_3268, "footL", ref _ic3269[711]) is var _t3271 && Truthy(_t3271) ? _t3271 : ((V)(0D))), ((V)(3D))), Add((GetC(B_3268, "footR", ref _ic3269[712]) is var _t3272 && Truthy(_t3272) ? _t3272 : ((V)(0D))), ((V)(3D)))), GetC(X_3267, "cheer", ref _ic3269[713])), ((V)("o")));
if (Truthy(GetC(X_3267, "cheerFx", ref _ic3269[714]))) {
InvokeSpread(t_3266, "fx", new ArrBuilder().Spread(GetC(X_3267, "cheerFx", ref _ic3269[715])).V);
} else {
InvokeC(t_3266, "fx", ref _mc3273[665], ((V)("spark")), ((V)("head")), ((V)(3D)));
}
InvokeC(t_3266, "wait", ref _mc3273[666], ((V)(1300D)));
return InvokeC(t_3266, "back", ref _mc3273[667], ((V)(500D)));
return default;
}, 2, "wheee", false)).Put("breeze", Fn((V _self3274, int _argc3275, V t_3281, V _a3278, V _a3279, V _a3280, V[] _rest3276) => {
MC[] _mc3287 = _mc;
IC[] _ic3283 = _ic;
V B_3282 = default;
if (_self3274.IsNullish) _self3274 = GlobalV;
B_3282 = GetC(t_3281, "B", ref _ic3283[716]);
InvokeC(InvokeC(t_3281, "to", ref _mc3287[668], ((V)(800D)), Lit(ref _sh[632], _ln[632], Add((GetC(B_3282, "pitch", ref _ic3283[717]) is var _t3284 && Truthy(_t3284) ? _t3284 : ((V)(0D))), ((V)(0.3))), ((V)(0.85)), ((V)(1D)), ((V)(0.15)), Add((GetC(B_3282, "footL", ref _ic3283[718]) is var _t3285 && Truthy(_t3285) ? _t3285 : ((V)(0D))), ((V)(2.4))), Add((GetC(B_3282, "footR", ref _ic3283[719]) is var _t3286 && Truthy(_t3286) ? _t3286 : ((V)(0D))), ((V)(2.4))), ((V)(5D))), ((V)("s"))), "wait", ref _mc3287[669], ((V)(1800D)));
return InvokeC(t_3281, "back", ref _mc3287[670], ((V)(700D)));
return default;
}, 1, "breeze", false)).Put("peek", Fn((V _self3288, int _argc3289, V t_3295, V _a3292, V _a3293, V _a3294, V[] _rest3290) => {
MC[] _mc3302 = _mc;
IC[] _ic3297 = _ic;
V B_3296 = default;
if (_self3288.IsNullish) _self3288 = GlobalV;
B_3296 = GetC(t_3295, "B", ref _ic3297[720]);
Invoke(InvokeC(InvokeC(InvokeC(t_3295, "to", ref _mc3302[671], ((V)(380D)), Lit(ref _sh[636], _ln[636], ((V)((ToNum((GetC(B_3296, "pitch", ref _ic3297[723]) is var _t3300 && Truthy(_t3300) ? _t3300 : ((V)(0D)))) - 0.24))), ((V)(0.9)), ((V)(1D)), ((V)(0.3)), ((V)(0.5)), ((V)((ToNum((GetC(B_3296, "sq", ref _ic3297[724]) is var _t3301 && Truthy(_t3301) ? _t3301 : ((V)(0D)))) - 0.03)))), ((V)("io"))), "wait", ref _mc3302[672], ((V)(700D))), "to", ref _mc3302[673], ((V)(220D)), Lit(ref _sh[635], _ln[635], ((V)(0.8)), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0.3)), ((V)(0.35))), ((V)("o"))), "osc", ((V)(700D)), ((V)(4D)), Lit(ref _sh[633], _ln[633], Add((GetC(B_3296, "sq", ref _ic3297[721]) is var _t3298 && Truthy(_t3298) ? _t3298 : ((V)(0D))), ((V)(0.03)))), Lit(ref _sh[634], _ln[634], (GetC(B_3296, "sq", ref _ic3297[722]) is var _t3299 && Truthy(_t3299) ? _t3299 : ((V)(0D)))), ((V)("o")));
return InvokeC(t_3295, "back", ref _mc3302[674], ((V)(450D)));
return default;
}, 1, "peek", false)).Put("onehand", Fn((V _self3303, int _argc3304, V t_3310, V _a3307, V _a3308, V _a3309, V[] _rest3305) => {
MC[] _mc3311 = _mc;
if (_self3303.IsNullish) _self3303 = GlobalV;
Invoke(InvokeC(t_3310, "to", ref _mc3311[675], ((V)(380D)), Lit(ref _sh[639], _ln[639], ((V)(152D)), ((V)(3D)), ((V)((-5D))), ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(5D))), ((V)("o"))), "osc", ((V)(1300D)), ((V)(3D)), Lit(ref _sh[637], _ln[637], ((V)(136D))), Lit(ref _sh[638], _ln[638], ((V)(168D))), ((V)("io")));
return InvokeC(t_3310, "back", ref _mc3311[676], ((V)(480D)));
return default;
}, 1, "onehand", false)).Put("higher", Fn((V _self3312, int _argc3313, V t_3319, V _a3316, V _a3317, V _a3318, V[] _rest3314) => {
MC[] _mc3328 = _mc;
IC[] _ic3324 = _ic;
V B_3320 = default;
V f_3321 = default;
V g_3322 = default;
V p0_3323 = default;
if (_self3312.IsNullish) _self3312 = GlobalV;
B_3320 = GetC(t_3319, "B", ref _ic3324[725]);
f_3321 = (GetC(B_3320, "footL", ref _ic3324[726]) is var _t3325 && Truthy(_t3325) ? _t3325 : ((V)(0D)));
g_3322 = (GetC(B_3320, "footR", ref _ic3324[727]) is var _t3326 && Truthy(_t3326) ? _t3326 : ((V)(0D)));
p0_3323 = (GetC(B_3320, "pitch", ref _ic3324[728]) is var _t3327 && Truthy(_t3327) ? _t3327 : ((V)(0D)));
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_3319, "to", ref _mc3328[677], ((V)(260D)), Lit(ref _sh[643], _ln[643], ((V)(0.3)), ((V)(1D)), ((V)(0.7)), ((V)(0.2)))), "osc", ((V)(1800D)), ((V)(4D)), Lit(ref _sh[641], _ln[641], Add(f_3321, ((V)(3.4))), Add(g_3322, ((V)(3.4))), ((V)(1.2)), Add(p0_3323, ((V)(0.12)))), Lit(ref _sh[642], _ln[642], ((V)((ToNum(f_3321) - 0.4))), ((V)((ToNum(g_3322) - 0.4))), ((V)((-1.2))), ((V)((ToNum(p0_3323) - 0.06)))), ((V)("s"))), "to", ref _mc3328[678], ((V)(260D)), Lit(ref _sh[640], _ln[640], ((V)(0D)), ((V)(0.6)), ((V)(1D)), ((V)(0.45))), ((V)("o"))), "fx", ref _mc3328[679], ((V)("spark")), ((V)("head")), ((V)(3D))), "wait", ref _mc3328[680], ((V)(400D)));
return InvokeC(t_3319, "back", ref _mc3328[681], ((V)(500D)));
return default;
}, 1, "higher", false)).Put("giggle", Fn((V _self3329, int _argc3330, V t_3336, V _a3333, V _a3334, V _a3335, V[] _rest3331) => {
MC[] _mc3341 = _mc;
IC[] _ic3338 = _ic;
V B_3337 = default;
if (_self3329.IsNullish) _self3329 = GlobalV;
B_3337 = GetC(t_3336, "B", ref _ic3338[729]);
Invoke(InvokeC(t_3336, "to", ref _mc3341[682], ((V)(260D)), Lit(ref _sh[646], _ln[646], ((V)(1D)), ((V)(0.7)), ((V)(1D)), ((V)(0.4)), ((V)(0.5))), ((V)("o"))), "osc", ((V)(1000D)), ((V)(5D)), Lit(ref _sh[644], _ln[644], Add((GetC(B_3337, "sq", ref _ic3338[730]) is var _t3339 && Truthy(_t3339) ? _t3339 : ((V)(0D))), ((V)(0.03))), ((V)(4D))), Lit(ref _sh[645], _ln[645], (GetC(B_3337, "sq", ref _ic3338[731]) is var _t3340 && Truthy(_t3340) ? _t3340 : ((V)(0D))), ((V)((-4D)))), ((V)("o")));
return InvokeC(t_3336, "back", ref _mc3341[683], ((V)(450D)));
return default;
}, 1, "giggle", false)).V;
RB_79 = NewObj(6).Put("gallop", Fn((V _self3342, int _argc3343, V t_3349, V _a3346, V _a3347, V _a3348, V[] _rest3344) => {
MC[] _mc3360 = _mc;
IC[] _ic3355 = _ic;
V B_3350 = default;
V L_3351 = default;
V Q_3352 = default;
V f_3353 = default;
V g_3354 = default;
if (_self3342.IsNullish) _self3342 = GlobalV;
B_3350 = GetC(t_3349, "B", ref _ic3355[732]);
L_3351 = (GetC(B_3350, "lift", ref _ic3355[733]) is var _t3356 && Truthy(_t3356) ? _t3356 : ((V)(0D)));
Q_3352 = (GetC(B_3350, "sq", ref _ic3355[734]) is var _t3357 && Truthy(_t3357) ? _t3357 : ((V)(0D)));
f_3353 = (GetC(B_3350, "footL", ref _ic3355[735]) is var _t3358 && Truthy(_t3358) ? _t3358 : ((V)(0D)));
g_3354 = (GetC(B_3350, "footR", ref _ic3355[736]) is var _t3359 && Truthy(_t3359) ? _t3359 : ((V)(0D)));
Invoke(InvokeC(t_3349, "to", ref _mc3360[684], ((V)(200D)), Lit(ref _sh[649], _ln[649], ((V)(1D)), ((V)(1D)), ((V)(0.35)))), "osc", ((V)(1500D)), ((V)(6D)), Lit(ref _sh[647], _ln[647], Add(f_3353, ((V)(2.6))), Add(g_3354, ((V)(2.6))), Add(Q_3352, ((V)(0.05))), L_3351), Lit(ref _sh[648], _ln[648], f_3353, g_3354, ((V)((ToNum(Q_3352) - 0.02))), Add(L_3351, ((V)(1.4)))), ((V)("o")));
return InvokeC(t_3349, "back", ref _mc3360[685], ((V)(400D)));
return default;
}, 1, "gallop", false)).Put("yeehaw", Fn((V _self3361, int _argc3362, V t_3368, V X_3369, V _a3366, V _a3367, V[] _rest3363) => {
MC[] _mc3371 = _mc;
IC[] _ic3370 = _ic;
if (_self3361.IsNullish) _self3361 = GlobalV;
InvokeC(t_3368, "to", ref _mc3371[686], ((V)(320D)), Call(o_10, V.Undef, Lit(ref _sh[650], _ln[650], ((V)(158D)), ((V)(0D)), ((V)((-8D))), ((V)(0.55)), ((V)(0.7)), ((V)(1D)), ((V)(1D)), ((V)(0.4)), ((V)((-4D)))), GetC(X_3369, "cheer", ref _ic3370[737])), ((V)("o")));
{
double i_3372 = 0;
i_3372 = 0D;
while (true) {
if (!((i_3372 < 3D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_3368, "to", ref _mc3371[687], ((V)(150D)), Lit(ref _sh[654], _ln[654], ((V)(4D)), ((V)((-10D)))), ((V)("l"))), "to", ref _mc3371[688], ((V)(150D)), Lit(ref _sh[653], _ln[653], ((V)(0D)), ((V)((-13D)))), ((V)("l"))), "to", ref _mc3371[689], ((V)(150D)), Lit(ref _sh[652], _ln[652], ((V)((-4D))), ((V)((-10D)))), ((V)("l"))), "to", ref _mc3371[690], ((V)(150D)), Lit(ref _sh[651], _ln[651], ((V)(0D)), ((V)((-7D)))), ((V)("l")));
i_3372++;
}
}
InvokeC(t_3368, "fx", ref _mc3371[691], ((V)("note")), ((V)("head")));
return InvokeC(t_3368, "back", ref _mc3371[692], ((V)(450D)));
return default;
}, 2, "yeehaw", false)).Put("race", Fn((V _self3374, int _argc3375, V t_3381, V _a3378, V _a3379, V _a3380, V[] _rest3376) => {
MC[] _mc3388 = _mc;
IC[] _ic3383 = _ic;
V B_3382 = default;
if (_self3374.IsNullish) _self3374 = GlobalV;
B_3382 = GetC(t_3381, "B", ref _ic3383[738]);
Invoke(InvokeC(t_3381, "to", ref _mc3388[693], ((V)(500D)), Lit(ref _sh[657], _ln[657], ((V)((ToNum((GetC(B_3382, "pitch", ref _ic3383[739]) is var _t3384 && Truthy(_t3384) ? _t3384 : ((V)(0D)))) - 0.2))), Add((GetC(B_3382, "sq", ref _ic3383[740]) is var _t3385 && Truthy(_t3385) ? _t3385 : ((V)(0D))), ((V)(0.03))), ((V)(0.6)), ((V)(0.25)), ((V)(1D)), ((V)(0.7)), Add((GetC(B_3382, "hLy", ref _ic3383[741]) is var _t3386 && Truthy(_t3386) ? _t3386 : ((V)(0D))), ((V)(3D))), Add((GetC(B_3382, "hRy", ref _ic3383[742]) is var _t3387 && Truthy(_t3387) ? _t3387 : ((V)(0D))), ((V)(3D)))), ((V)("io"))), "osc", ((V)(1400D)), ((V)(4D)), Lit(ref _sh[655], _ln[655], ((V)(0.8))), Lit(ref _sh[656], _ln[656], ((V)((-0.4)))), ((V)("s")));
return InvokeC(t_3381, "back", ref _mc3388[694], ((V)(500D)));
return default;
}, 1, "race", false)).Put("whoa", Fn((V _self3389, int _argc3390, V t_3396, V _a3393, V _a3394, V _a3395, V[] _rest3391) => {
MC[] _mc3404 = _mc;
IC[] _ic3398 = _ic;
V B_3397 = default;
if (_self3389.IsNullish) _self3389 = GlobalV;
B_3397 = GetC(t_3396, "B", ref _ic3398[743]);
InvokeC(InvokeC(InvokeC(InvokeC(t_3396, "to", ref _mc3404[695], ((V)(300D)), Lit(ref _sh[659], _ln[659], Add((GetC(B_3397, "pitch", ref _ic3398[744]) is var _t3399 && Truthy(_t3399) ? _t3399 : ((V)(0D))), ((V)(0.26))), Add((GetC(B_3397, "hLy", ref _ic3398[745]) is var _t3400 && Truthy(_t3400) ? _t3400 : ((V)(0D))), ((V)(5D))), Add((GetC(B_3397, "hRy", ref _ic3398[746]) is var _t3401 && Truthy(_t3401) ? _t3401 : ((V)(0D))), ((V)(5D))), ((V)((ToNum((GetC(B_3397, "hLx", ref _ic3398[747]) is var _t3402 && Truthy(_t3402) ? _t3402 : ((V)(0D)))) - 3D))), Add((GetC(B_3397, "hRx", ref _ic3398[748]) is var _t3403 && Truthy(_t3403) ? _t3403 : ((V)(0D))), ((V)(3D))), ((V)(0.8)), ((V)(0.45)), ((V)(0.5))), ((V)("o"))), "wait", ref _mc3404[696], ((V)(700D))), "to", ref _mc3404[697], ((V)(240D)), Lit(ref _sh[658], _ln[658], ((V)(0.6)), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(0D))), ((V)("o"))), "wait", ref _mc3404[698], ((V)(300D)));
return InvokeC(t_3396, "back", ref _mc3404[699], ((V)(500D)));
return default;
}, 1, "whoa", false)).Put("pat", Fn((V _self3405, int _argc3406, V t_3412, V _a3409, V _a3410, V _a3411, V[] _rest3407) => {
MC[] _mc3413 = _mc;
if (_self3405.IsNullish) _self3405 = GlobalV;
InvokeC(Invoke(InvokeC(t_3412, "to", ref _mc3413[700], ((V)(380D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(14D)), ((V)(4D))), Lit(ref _sh[662], _ln[662], ((V)(16D)), ((V)(5D)), ((V)(0.4)), ((V)(0.5)), ((V)(1D)), ((V)(0.3)))), ((V)("io"))), "osc", ((V)(1100D)), ((V)(3D)), Lit(ref _sh[660], _ln[660], ((V)(7D))), Lit(ref _sh[661], _ln[661], ((V)(3D))), ((V)("o"))), "fx", ref _mc3413[701], ((V)("heart")), ((V)("head")));
return InvokeC(t_3412, "back", ref _mc3413[702], ((V)(450D)));
return default;
}, 1, "pat", false)).Put("cheer", Fn((V _self3414, int _argc3415, V t_3421, V X_3422, V _a3419, V _a3420, V[] _rest3416) => {
MC[] _mc3423 = _mc;
if (_self3414.IsNullish) _self3414 = GlobalV;
InvokeC(WBEAT_30, "cheer", ref _mc3423[703], t_3421, X_3422);
return t_3421;
return default;
}, 2, "cheer", false)).V;
PORD_80 = Lit(ref _sh[663], _ln[663], Arr(((V)("wheee")), ((V)("peek")), ((V)("sig")), ((V)("breeze")), ((V)("onehand")), ((V)("higher")), ((V)("giggle")), ((V)("kick"))), Arr(((V)("gallop")), ((V)("yeehaw")), ((V)("pat")), ((V)("sig")), ((V)("race")), ((V)("whoa")), ((V)("cheer"))));
CB_84 = NewObj(6).Put("stir", Fn((V _self3424, int _argc3425, V t_3431, V _a3428, V _a3429, V _a3430, V[] _rest3426) => {
MC[] _mc3438 = _mc;
IC[] _ic3435 = _ic;
V B_3432 = default;
V x0_3433 = default;
V y0_3434 = default;
if (_self3424.IsNullish) _self3424 = GlobalV;
B_3432 = GetC(t_3431, "B", ref _ic3435[749]);
x0_3433 = (GetC(B_3432, "hRx", ref _ic3435[750]) is var _t3436 && Truthy(_t3436) ? _t3436 : ((V)(0D)));
y0_3434 = (GetC(B_3432, "hRy", ref _ic3435[751]) is var _t3437 && Truthy(_t3437) ? _t3437 : ((V)(0D)));
InvokeC(t_3431, "to", ref _mc3438[704], ((V)(200D)), Lit(ref _sh[664], _ln[664], ((V)(0.8))));
{
double i_3439 = 0;
i_3439 = 0D;
while (true) {
if (!((i_3439 < 4D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_3431, "to", ref _mc3438[705], ((V)(170D)), Lit(ref _sh[668], _ln[668], ((V)((ToNum(x0_3433) - 3D))), Add(y0_3434, ((V)(1.5))), ((V)(3D))), ((V)("l"))), "to", ref _mc3438[706], ((V)(170D)), Lit(ref _sh[667], _ln[667], x0_3433, Add(y0_3434, ((V)(3D)))), ((V)("l"))), "to", ref _mc3438[707], ((V)(170D)), Lit(ref _sh[666], _ln[666], Add(x0_3433, ((V)(3D))), Add(y0_3434, ((V)(1.5))), ((V)((-3D)))), ((V)("l"))), "to", ref _mc3438[708], ((V)(170D)), Lit(ref _sh[665], _ln[665], x0_3433, y0_3434), ((V)("l")));
i_3439++;
}
}
InvokeC(t_3431, "fx", ref _mc3438[709], ((V)("steam")), ((V)("pawR")));
return InvokeC(t_3431, "back", ref _mc3438[710], ((V)(300D)));
return default;
}, 1, "stir", false)).Put("season", Fn((V _self3441, int _argc3442, V t_3448, V _a3445, V _a3446, V _a3447, V[] _rest3443) => {
MC[] _mc3449 = _mc;
if (_self3441.IsNullish) _self3441 = GlobalV;
InvokeC(Invoke(InvokeC(Invoke(InvokeC(t_3448, "to", ref _mc3449[711], ((V)(340D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), ((V)(12D)), ((V)((-10D)))), Lit(ref _sh[673], _ln[673], ((V)(44D)), ((V)((-5D))), ((V)(0.3)))), ((V)("io"))), "osc", ((V)(450D)), ((V)(3D)), Lit(ref _sh[671], _ln[671], ((V)((-12D))), ((V)(13D))), Lit(ref _sh[672], _ln[672], ((V)((-9D))), ((V)(11D))), ((V)("l"))), "fx", ref _mc3449[712], ((V)("salt")), ((V)("pawL")), ((V)(3D))), "osc", ((V)(450D)), ((V)(3D)), Lit(ref _sh[669], _ln[669], ((V)((-12D))), ((V)(13D))), Lit(ref _sh[670], _ln[670], ((V)((-9D))), ((V)(11D))), ((V)("l"))), "fx", ref _mc3449[713], ((V)("salt")), ((V)("pawL")), ((V)(3D)));
return InvokeC(t_3448, "back", ref _mc3449[714], ((V)(400D)));
return default;
}, 1, "season", false)).Put("shake", Fn((V _self3450, int _argc3451, V t_3457, V _a3454, V _a3455, V _a3456, V[] _rest3452) => {
MC[] _mc3458 = _mc;
if (_self3450.IsNullish) _self3450 = GlobalV;
InvokeC(Invoke(InvokeC(Invoke(InvokeC(t_3457, "to", ref _mc3458[715], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-2D)))), Lit(ref _sh[678], _ln[678], ((V)(44D)), ((V)(0.7)), ((V)(0.5)))), ((V)("io"))), "osc", ((V)(600D)), ((V)(4D)), Lit(ref _sh[676], _ln[676], ((V)((-4D))), ((V)((-3D)))), Lit(ref _sh[677], _ln[677], ((V)(0D)), ((V)((-1D)))), ((V)("l"))), "fx", ref _mc3458[716], ((V)("steam")), ((V)("pawR"))), "osc", ((V)(600D)), ((V)(4D)), Lit(ref _sh[674], _ln[674], ((V)((-4D))), ((V)((-3D)))), Lit(ref _sh[675], _ln[675], ((V)(0D)), ((V)((-1D)))), ((V)("l"))), "fx", ref _mc3458[717], ((V)("steam")), ((V)("pawR")));
return InvokeC(t_3457, "back", ref _mc3458[718], ((V)(350D)));
return default;
}, 1, "shake", false)).Put("flip", Fn((V _self3459, int _argc3460, V t_3466, V X_3467, V rec_3468, V _a3465, V[] _rest3461) => {
MC[] _mc3475 = _mc;
IC[] _ic3472 = _ic;
V B_3469 = default;
V Q_3470 = default;
V p0_3471 = default;
if (_self3459.IsNullish) _self3459 = GlobalV;
B_3469 = GetC(t_3466, "B", ref _ic3472[752]);
Q_3470 = (GetC(B_3469, "sq", ref _ic3472[753]) is var _t3473 && Truthy(_t3473) ? _t3473 : ((V)(0D)));
p0_3471 = (GetC(B_3469, "pitch", ref _ic3472[754]) is var _t3474 && Truthy(_t3474) ? _t3474 : ((V)(0D)));
InvokeC(InvokeC(t_3466, "to", ref _mc3475[719], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-1D)))), Lit(ref _sh[680], _ln[680], ((V)(42D)), ((V)(0.5)))), ((V)("io"))), "to", ref _mc3475[720], ((V)(200D)), Lit(ref _sh[679], _ln[679], ((V)(2D)), Add(Q_3470, ((V)(0.04)))), ((V)("io")));
PushC(rec_3468, ref _mc3475[721], GetC(t_3466, "t", ref _ic3472[755]));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3466, "to", ref _mc3475[722], ((V)(160D)), Lit(ref _sh[685], _ln[685], ((V)(66D)), ((V)((-6D))), ((V)((ToNum(Q_3470) - 0.04))), ((V)(0.6)), ((V)((-0.9))), Add(p0_3471, ((V)(0.24))), ((V)(0.7)), ((V)(0.35))), ((V)("o"))), "to", ref _mc3475[723], ((V)(520D)), Lit(ref _sh[684], _ln[684], ((V)(48D)), ((V)((-2D))), ((V)((-1D)))), ((V)("io"))), "to", ref _mc3475[724], ((V)(320D)), Lit(ref _sh[683], _ln[683], ((V)(0.7)), ((V)((ToNum(p0_3471) - 0.06)))), ((V)("i"))), "to", ref _mc3475[725], ((V)(140D)), Lit(ref _sh[682], _ln[682], Add(Q_3470, ((V)(0.05))), ((V)(1D))), ((V)("o"))), "to", ref _mc3475[726], ((V)(260D)), Lit(ref _sh[681], _ln[681], Q_3470, ((V)(0.7)), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(0D))), ((V)("o"))), "wait", ref _mc3475[727], ((V)(400D)));
return InvokeC(t_3466, "back", ref _mc3475[728], ((V)(450D)));
return default;
}, 3, "flip", false)).Put("taste", Fn((V _self3476, int _argc3477, V t_3483, V X_3484, V _a3481, V _a3482, V[] _rest3478) => {
MC[] _mc3488 = _mc;
IC[] _ic3486 = _ic;
V B_3485 = default;
if (_self3476.IsNullish) _self3476 = GlobalV;
B_3485 = GetC(t_3483, "B", ref _ic3486[756]);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3483, "to", ref _mc3488[729], ((V)(420D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-13D)))), Lit(ref _sh[693], _ln[693], ((V)(36D)), ((V)(0D)), ((V)(0D)), Add((GetC(B_3485, "pitch", ref _ic3486[758]) is var _t3487 && Truthy(_t3487) ? _t3487 : ((V)(0D))), ((V)(0.04))))), ((V)("io"))), "to", ref _mc3488[730], ((V)(300D)), Lit(ref _sh[692], _ln[692], ((V)(0.6)), ((V)(0D)))), "to", ref _mc3488[731], ((V)(260D)), Lit(ref _sh[691], _ln[691], ((V)(0D)), ((V)(0.3)), ((V)(0.5))), ((V)("o"))), "fx", ref _mc3488[732], ((V)("steam")), ((V)("pawR"))), "to", ref _mc3488[733], ((V)(300D)), Lit(ref _sh[690], _ln[690], ((V)(0.25)), ((V)(0.7)), ((V)(0.8)))), "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[688], _ln[688], ((V)(0.15))), Lit(ref _sh[689], _ln[689], ((V)(0D))), ((V)("l"))), "to", ref _mc3488[734], ((V)(400D)), Lit(ref _sh[687], _ln[687], ((V)(0.6)), ((V)((-0.6))), ((V)(7D)), ((V)(0D)), ((V)((-6D))), ((V)(24D))), ((V)("io"))), "wait", ref _mc3488[735], ((V)(500D))), "to", ref _mc3488[736], ((V)(260D)), Call(o_10, V.Undef, Lit(ref _sh[686], _ln[686], ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(0.4)), ((V)(0D))), GetC(X_3484, "cheer", ref _ic3486[757])), ((V)("o")));
if (Truthy(GetC(X_3484, "cheerFx", ref _ic3486[759]))) {
InvokeSpread(t_3483, "fx", new ArrBuilder().Spread(GetC(X_3484, "cheerFx", ref _ic3486[760])).V);
} else {
InvokeC(t_3483, "fx", ref _mc3488[737], ((V)("heart")), ((V)("head")));
}
InvokeC(t_3483, "wait", ref _mc3488[738], ((V)(500D)));
return InvokeC(t_3483, "back", ref _mc3488[739], ((V)(500D)));
return default;
}, 2, "taste", false)).Put("kiss", Fn((V _self3489, int _argc3490, V t_3496, V _a3493, V _a3494, V _a3495, V[] _rest3491) => {
MC[] _mc3497 = _mc;
if (_self3489.IsNullish) _self3489 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3496, "to", ref _mc3497[740], ((V)(360D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(7D)), ((V)((-14D)))), Lit(ref _sh[695], _ln[695], ((V)(38D)), ((V)(0.3)), ((V)(0.4)), ((V)(0.6)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "wait", ref _mc3497[741], ((V)(200D))), "to", ref _mc3497[742], ((V)(200D)), Lit(ref _sh[694], _ln[694], ((V)(118D)), ((V)(4D)), ((V)((-6D))), ((V)(0.35)), ((V)(0.6)), ((V)(0D)), ((V)(0.8)), ((V)(1D)), ((V)(1D)), ((V)(0D))), ((V)("o"))), "fx", ref _mc3497[743], ((V)("heart")), ((V)("head")), ((V)(2D))), "fx", ref _mc3497[744], ((V)("spark")), ((V)("pawR")), ((V)(3D))), "wait", ref _mc3497[745], ((V)(600D)));
return InvokeC(t_3496, "back", ref _mc3497[746], ((V)(500D)));
return default;
}, 1, "kiss", false)).V;
SPOON_85 = ((V)("<path d=\"M-0.55 -3L0.55 -3L0.5 9.5L-0.5 9.5Z\" fill=\"#c98a52\" stroke=\"#8a5a2c\" stroke-width=\"0.3\"/><ellipse cx=\"0\" cy=\"12\" rx=\"2\" ry=\"2.8\" fill=\"#d9a066\" stroke=\"#8a5a2c\" stroke-width=\"0.35\"/><ellipse cx=\"-0.5\" cy=\"11.2\" rx=\"0.7\" ry=\"1.1\" fill=\"#f2c890\" opacity=\"0.8\"/>"));
PAN_86 = ((V)("<path d=\"M1 -0.9L7.5 -0.4L7.5 1.2L1 1.4Z\" fill=\"#3b2a24\" stroke=\"#1e1410\" stroke-width=\"0.3\"/><ellipse cx=\"13\" cy=\"1.6\" rx=\"7\" ry=\"3.6\" fill=\"#55556a\" stroke=\"#24242c\" stroke-width=\"0.45\"/><ellipse cx=\"13\" cy=\"1\" rx=\"6\" ry=\"2.8\" fill=\"#34343f\"/><path d=\"M7.6 0.4Q10 -0.8 13 -0.9\" stroke=\"#8a8a9a\" stroke-width=\"0.4\" fill=\"none\" opacity=\"0.7\"/>"));
facing_87 = Fn((V _arrowThis3505, int _argc3498, V I_3504, V _a3501, V _a3502, V _a3503, V[] _rest3499) => {
IC[] _ic3507 = _ic;
double s_3506 = 0;
s_3506 = ((ToNum(((GetC(I_3504, "lastP", ref _ic3507[761]) is var _t3508 && !Truthy(_t3508) ? _t3508 : GetC(GetC(I_3504, "lastP", ref _ic3507[762]), "spin", ref _ic3507[763])) is var _t3509 && Truthy(_t3509) ? _t3509 : ((V)(0D)))) * System.Math.PI) / 180D);
return ((V)(H1423(((FdLibm.Cos(s_3506) + 0.15) / 0.4))));
return default;
}, 1, "", true);
win_88 = Fn((V _arrowThis3516, int _argc3510, V tl_1420, V a_1421, V b_1425, V e_1422, V[] _rest3511) => {
return ((V)(Min(H1423(((ToNum(tl_1420) - ToNum(a_1421)) / ToNum(e_1422))), H1423(((ToNum(b_1425) - ToNum(tl_1420)) / ToNum(e_1422))))));
}, 4, "", true);
PLY_93 = NewObj(0).V;
if (Truthy(GetC(R_8, "PRE", ref _ic2411[764]))) {
SetC(GetC(R_8, "PRE", ref _ic2411[765]), "sand", Lit(ref _sh[696], _ln[696], ((V)(4D)), ((V)(12D)), ((V)((-16D))), ((V)(85D)), ((V)(700D)), Arr(((V)(0.5)), ((V)(0.95))), Arr(((V)("#e9cf94")), ((V)("#d8b874")), ((V)("#f3e2b0"))), ((V)("dot"))), ref _ic2411[766]);
}
SetC(ICON_45, "boot", Add(Add(Add(Call(pa_44, V.Undef, ((V)("M-2.6-4H1V0.6L4 1.4Q4.6 1.8 4.4 3.2H-2.6Z")), ((V)("#8a6a4a")), ((V)("#5a4028"))), Call(pa_44, V.Undef, ((V)("M-2.6 2.4H4.4")), V.Null, ((V)("#5a4028")), ((V)(0.5)))), Call(pa_44, V.Undef, ((V)("M-1.4-2.4L0.2-2.4M-1.4-1L0.2-1")), V.Null, ((V)("#d9c8a8")), ((V)(0.45)))), Call(ci_43, V.Undef, ((V)(3.6)), ((V)((-2.6))), ((V)(0.7)), ((V)("rgba(160,220,255,0.6)")), ((V)("#5ab4f0")))), ref _ic2411[767]);
SetC(ICON_45, "crab", Add(Add(Add(Add(Add(Call(pa_44, V.Undef, ((V)("M-3.4 0.6Q-3.4-2.6 0-2.6Q3.4-2.6 3.4 0.6Q3.4 2.4 0 2.4Q-3.4 2.4-3.4 0.6Z")), ((V)("#f2604a")), ((V)("#b8382a"))), Call(pa_44, V.Undef, ((V)("M-3.2-1Q-5-2.4-4.4-4M3.2-1Q5-2.4 4.4-4")), V.Null, ((V)("#b8382a")), ((V)(0.7)))), Call(ci_43, V.Undef, ((V)((-4.4))), ((V)((-4.2))), ((V)(0.9)), ((V)("#f2604a")), ((V)("#b8382a")))), Call(ci_43, V.Undef, ((V)(4.4)), ((V)((-4.2))), ((V)(0.9)), ((V)("#f2604a")), ((V)("#b8382a")))), Call(ci_43, V.Undef, ((V)((-1.1))), ((V)((-1.2))), ((V)(0.45)), ((V)("#2a1a10")))), Call(ci_43, V.Undef, ((V)(1.1)), ((V)((-1.2))), ((V)(0.45)), ((V)("#2a1a10")))), ref _ic2411[768]);
okp_95 = Fn((V _arrowThis3524, int _argc3517, V p_3523, V _a3520, V _a3521, V _a3522, V[] _rest3518) => {
return ((p_3523 is var _t3525 && !Truthy(_t3525) ? _t3525 : (IsFiniteV(GetI(p_3523, 0)) ? V.True : V.False)) is var _t3526 && !Truthy(_t3526) ? _t3526 : (IsFiniteV(GetI(p_3523, 1)) ? V.True : V.False));
}, 1, "", true);
gnd_96 = FnTup((V _arrowThis3534, int _argc3527, V I_3533, V _a3530, V _a3531, V _a3532, V[] _rest3528) => {
IC[] _ic3539 = _ic;
V W_3535 = default;
V a_3536 = default;
V b_3537 = default;
Tup B_3538 = default;
W_3535 = (GetC(I_3533, "W", ref _ic3539[769]) is var _t3540 && Truthy(_t3540) ? _t3540 : NewObj(0).V);
a_3536 = GetC(W_3535, "footL", ref _ic3539[770]);
b_3537 = GetC(W_3535, "footR", ref _ic3539[771]);
if (Truthy((Call(okp_95, V.Undef, a_3536) is var _t3541 && !Truthy(_t3541) ? _t3541 : Call(okp_95, V.Undef, b_3537)))) {
return new Tup(((V)((ToNum(Add(GetI(a_3536, 0), GetI(b_3537, 0))) / 2D))), ((V)((Max(ToNum(GetI(a_3536, 1)), ToNum(GetI(b_3537, 1))) + 2.5))));
}
B_3538 = (Truthy(Call(okp_95, V.Undef, GetC(W_3535, "belly", ref _ic3539[772]))) ? Tup.Of(GetC(W_3535, "belly", ref _ic3539[773])) : new Tup(((V)(50D)), ((V)(83D))));
return new Tup(B_3538.Get(0), Add(B_3538.Get(1), ((V)(13D))));
return default;
}, 1, "", true);
rside_97 = Fn((V _arrowThis3550, int _argc3542, V I_3548, V gx_3549, V _a3546, V _a3547, V[] _rest3543) => {
IC[] _ic3552 = _ic;
V s_3551 = default;
s_3551 = (GetC(I_3548, "W", ref _ic3552[774]) is var _t3553 && !Truthy(_t3553) ? _t3553 : GetC(GetC(I_3548, "W", ref _ic3552[775]), "sideR", ref _ic3552[776]));
return (Truthy(Call(okp_95, V.Undef, s_3551)) ? ((V)(Max(ToNum(Add(gx_3549, ((V)(18D)))), ToNum(Add(GetI(s_3551, 0), ((V)(6D))))))) : Add(gx_3549, ((V)(24D))));
return default;
}, 2, "", true);
cnt_98 = Fn((V _arrowThis3563, int _argc3554, V L_3560, V a_3561, V b_3562, V _a3559, V[] _rest3555) => {
MC[] _mc3573 = _mc;
return GetLen(InvokeC((L_3560 is var _t3572 && Truthy(_t3572) ? _t3572 : Arr()), "filter", ref _mc3573[747], Fn((V _arrowThis3571, int _argc3564, V x_3570, V _a3567, V _a3568, V _a3569, V[] _rest3565) => {
return ((Ge(x_3570, a_3561) && Le(x_3570, b_3562)) ? V.True : V.False);
}, 1, "", true)));
}, 3, "", true);
lerp_99 = Fn((V _arrowThis3580, int _argc3574, V a_1797, V b_1798, V u_1799, V _a3579, V[] _rest3575) => {
return Add(a_1797, ((V)(((ToNum(b_1798) - ToNum(a_1797)) * ToNum(u_1799)))));
}, 3, "", true);
G_100 = Fn((V _arrowThis3593, int _argc3581, V x_3587, V y_3588, V r_3589, V s_3590, V[] _rest3582) => {
V body_3591 = default;
V op_3592 = default;
body_3591 = (_argc3581 > 4 ? _rest3582[0] : V.Undef);
op_3592 = (_argc3581 > 5 ? _rest3582[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").N(H732(ToNum(x_3587))).S(" ").N(H732(ToNum(y_3588))).S(")").S((Truthy(r_3589) ? JsStrBuf.Begin().S(" rotate(").N(H732(ToNum(r_3589))).S(")").End() : "")).S(((!s_3590.IsNullish && !SEqN(s_3590, 1D)) ? JsStrBuf.Begin().S(" scale(").N(H732(ToNum(s_3590))).S(")").End() : "")).S("\"").S(((!op_3592.IsNullish && LtN(op_3592, 0.99)) ? JsStrBuf.Begin().S(" opacity=\"").N(H732(Max(0D, ToNum(op_3592)))).S("\"").End() : "")).S(">").V(body_3591).S("</g>").End()));
}, 6, "", true);
SK0_102 = Call(o_10, V.Undef, Lit(ref _sh[697], _ln[697], ((V)(0D)), ((V)(0D)), ((V)((-0.14))), ((V)(0.7)), ((V)(0D)), ((V)(0.5)), ((V)(0.2)), ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), Call(both_13, V.Undef, ((V)(9D)), ((V)((-2D)))));
SKB_103 = NewObj(6).Put("scrub", Fn((V _self3594, int _argc3595, V t_3601, V _a3598, V _a3599, V _a3600, V[] _rest3596) => {
MC[] _mc3604 = _mc;
IC[] _ic3603 = _ic;
V B_3602 = default;
if (_self3594.IsNullish) _self3594 = GlobalV;
B_3602 = GetC(t_3601, "B", ref _ic3603[777]);
InvokeC(t_3601, "to", ref _mc3604[748], ((V)(220D)), Lit(ref _sh[698], _ln[698], ((V)(0.3)), ((V)(0.8))));
{
double i_3605 = 0;
i_3605 = 0D;
while (true) {
if (!((i_3605 < 6D))) break;
InvokeC(InvokeC(t_3601, "to", ref _mc3604[749], ((V)(140D)), Lit(ref _sh[700], _ln[700], Add(GetC(B_3602, "hLx", ref _ic3603[782]), ((V)(2.6))), ((V)((ToNum(GetC(B_3602, "hRx", ref _ic3603[783])) - 2.6))), ((V)((ToNum(GetC(B_3602, "hLy", ref _ic3603[784])) - 1.4))), Add(GetC(B_3602, "hRy", ref _ic3603[785]), ((V)(1.4)))), ((V)("l"))), "to", ref _mc3604[750], ((V)(140D)), Lit(ref _sh[699], _ln[699], ((V)((ToNum(GetC(B_3602, "hLx", ref _ic3603[778])) - 0.6))), Add(GetC(B_3602, "hRx", ref _ic3603[779]), ((V)(0.6))), Add(GetC(B_3602, "hLy", ref _ic3603[780]), ((V)(1.4))), ((V)((ToNum(GetC(B_3602, "hRy", ref _ic3603[781])) - 1.4)))), ((V)("l")));
if (((i_3605 % 2D) == 0D)) {
InvokeC(t_3601, "fx", ref _mc3604[751], ((V)("foam")), ((V)((NumTruthy((i_3605 % 4D)) ? "pawL" : "pawR"))), ((V)(2D)));
}
i_3605++;
}
}
return InvokeC(t_3601, "back", ref _mc3604[752], ((V)(300D)));
return default;
}, 1, "scrub", false)).Put("rinse", Fn((V _self3607, int _argc3608, V t_3614, V _a3611, V _a3612, V _a3613, V[] _rest3609) => {
MC[] _mc3617 = _mc;
IC[] _ic3616 = _ic;
V B_3615 = default;
if (_self3607.IsNullish) _self3607 = GlobalV;
B_3615 = GetC(t_3614, "B", ref _ic3616[786]);
InvokeC(t_3614, "to", ref _mc3617[753], ((V)(300D)), Lit(ref _sh[701], _ln[701], ((V)((ToNum(GetC(B_3615, "hLy", ref _ic3616[787])) - 2D))), ((V)((ToNum(GetC(B_3615, "hRy", ref _ic3616[788])) - 2D))), ((V)(38D)), ((V)(38D)), ((V)(0.5))), ((V)("io")));
{
double i_3618 = 0;
i_3618 = 0D;
while (true) {
if (!((i_3618 < 3D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_3614, "to", ref _mc3617[754], ((V)(200D)), Lit(ref _sh[703], _ln[703], Add(GetC(B_3615, "hLx", ref _ic3616[791]), ((V)(1.5))), Add(GetC(B_3615, "hRx", ref _ic3616[792]), ((V)(1.5)))), ((V)("io"))), "fx", ref _mc3617[755], ((V)("drop")), ((V)("pawL")), ((V)(3D))), "to", ref _mc3617[756], ((V)(200D)), Lit(ref _sh[702], _ln[702], ((V)((ToNum(GetC(B_3615, "hLx", ref _ic3616[789])) - 1.5))), ((V)((ToNum(GetC(B_3615, "hRx", ref _ic3616[790])) - 1.5)))), ((V)("io"))), "fx", ref _mc3617[757], ((V)("drop")), ((V)("pawR")), ((V)(3D)));
i_3618++;
}
}
return InvokeC(t_3614, "back", ref _mc3617[758], ((V)(300D)));
return default;
}, 1, "rinse", false)).Put("splash", Fn((V _self3620, int _argc3621, V t_3627, V X_3628, V _a3625, V _a3626, V[] _rest3622) => {
MC[] _mc3631 = _mc;
IC[] _ic3630 = _ic;
V B_3629 = default;
if (_self3620.IsNullish) _self3620 = GlobalV;
B_3629 = GetC(t_3627, "B", ref _ic3630[793]);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(t_3627, "to", ref _mc3631[759], ((V)(320D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(9D)), ((V)((-13D)))), Lit(ref _sh[708], _ln[708], ((V)(44D)), ((V)(44D)), Add(GetC(B_3629, "pitch", ref _ic3630[797]), ((V)(0.12))), ((V)(0.2)), ((V)(0.5)))), ((V)("io"))), "to", ref _mc3631[760], ((V)(110D)), Lit(ref _sh[707], _ln[707], ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)((ToNum(GetC(B_3629, "sq", ref _ic3630[796])) - 0.05)))), ((V)("o"))), "fx", ref _mc3631[761], ((V)("splash")), ((V)("head")), ((V)(6D))), "osc", ((V)(560D)), ((V)(4D)), Lit(ref _sh[705], _ln[705], ((V)(7D)), ((V)(0.4))), Lit(ref _sh[706], _ln[706], ((V)((-7D))), ((V)((-0.4)))), ((V)("l"))), "fx", ref _mc3631[762], ((V)("drop")), ((V)("head")), ((V)(4D))), "to", ref _mc3631[763], ((V)(220D)), Call(o_10, V.Undef, Lit(ref _sh[704], _ln[704], ((V)(0D)), ((V)(0D)), ((V)(0.7)), ((V)(1D)), ((V)(1D)), ((V)(0.35)), GetC(B_3629, "sq", ref _ic3630[794]), ((V)(0D)), ((V)(0D))), GetC(X_3628, "wash", ref _ic3630[795])), ((V)("o"))), "wait", ref _mc3631[764], ((V)(400D)));
return InvokeC(t_3627, "back", ref _mc3631[765], ((V)(420D)));
return default;
}, 2, "splash", false)).Put("shake", Fn((V _self3632, int _argc3633, V t_3639, V _a3636, V _a3637, V _a3638, V[] _rest3634) => {
MC[] _mc3642 = _mc;
IC[] _ic3641 = _ic;
V B_3640 = default;
if (_self3632.IsNullish) _self3632 = GlobalV;
B_3640 = GetC(t_3639, "B", ref _ic3641[798]);
InvokeC(InvokeC(Invoke(InvokeC(t_3639, "to", ref _mc3642[766], ((V)(200D)), Lit(ref _sh[711], _ln[711], Add(GetC(B_3640, "hLy", ref _ic3641[803]), ((V)(2D))), Add(GetC(B_3640, "hRy", ref _ic3641[804]), ((V)(2D))), ((V)(22D)), ((V)(22D))), ((V)("io"))), "osc", ((V)(720D)), ((V)(6D)), Lit(ref _sh[709], _ln[709], ((V)(36D)), ((V)(12D)), Add(GetC(B_3640, "hLx", ref _ic3641[799]), ((V)(2D))), GetC(B_3640, "hRx", ref _ic3641[800])), Lit(ref _sh[710], _ln[710], ((V)(12D)), ((V)(36D)), GetC(B_3640, "hLx", ref _ic3641[801]), ((V)((ToNum(GetC(B_3640, "hRx", ref _ic3641[802])) - 2D)))), ((V)("l"))), "fx", ref _mc3642[767], ((V)("drop")), ((V)("pawL")), ((V)(3D))), "fx", ref _mc3642[768], ((V)("drop")), ((V)("pawR")), ((V)(3D)));
return InvokeC(t_3639, "back", ref _mc3642[769], ((V)(300D)));
return default;
}, 1, "shake", false)).Put("mirror", Fn((V _self3643, int _argc3644, V t_3650, V _a3647, V _a3648, V _a3649, V[] _rest3645) => {
MC[] _mc3653 = _mc;
IC[] _ic3652 = _ic;
V B_3651 = default;
if (_self3643.IsNullish) _self3643 = GlobalV;
B_3651 = GetC(t_3650, "B", ref _ic3652[805]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3650, "to", ref _mc3653[770], ((V)(420D)), Lit(ref _sh[714], _ln[714], Add(GetC(B_3651, "pitch", ref _ic3652[806]), ((V)(0.22))), ((V)((-0.5))), ((V)(1D)), ((V)(0.6)), ((V)(4D))), ((V)("io"))), "wait", ref _mc3653[771], ((V)(350D))), "to", ref _mc3653[772], ((V)(150D)), Lit(ref _sh[713], _ln[713], ((V)(1D)), ((V)(0.3))), ((V)("o"))), "fx", ref _mc3653[773], ((V)("spark")), ((V)("head")), ((V)(3D))), "wait", ref _mc3653[774], ((V)(380D))), "to", ref _mc3653[775], ((V)(200D)), Lit(ref _sh[712], _ln[712], ((V)(0D)), ((V)(0D)))), "e", ref _mc3653[776], ((V)("blink"))), "wait", ref _mc3653[777], ((V)(200D)));
return InvokeC(t_3650, "back", ref _mc3653[778], ((V)(420D)));
return default;
}, 1, "mirror", false)).Put("dry", Fn((V _self3654, int _argc3655, V t_3661, V _a3658, V _a3659, V _a3660, V[] _rest3656) => {
MC[] _mc3664 = _mc;
IC[] _ic3663 = _ic;
V B_3662 = default;
if (_self3654.IsNullish) _self3654 = GlobalV;
B_3662 = GetC(t_3661, "B", ref _ic3663[807]);
InvokeC(Invoke(InvokeC(t_3661, "to", ref _mc3664[779], ((V)(320D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(7D)), ((V)(5D))), Lit(ref _sh[718], _ln[718], ((V)(12D)), ((V)(12D)), ((V)(0.8)), ((V)((ToNum(GetC(B_3662, "pitch", ref _ic3663[808])) - 0.04))))), ((V)("io"))), "osc", ((V)(1100D)), ((V)(5D)), Lit(ref _sh[716], _ln[716], ((V)(8D)), ((V)(2D))), Lit(ref _sh[717], _ln[717], ((V)(2D)), ((V)(8D))), ((V)("o"))), "to", ref _mc3664[780], ((V)(200D)), Lit(ref _sh[715], _ln[715], ((V)(1D)), ((V)(0.6))));
return InvokeC(t_3661, "back", ref _mc3664[781], ((V)(380D)));
return default;
}, 1, "dry", false)).V;
BR0_104 = Call(o_10, V.Undef, Lit(ref _sh[719], _ln[719], ((V)(0D)), ((V)(0D)), ((V)((-0.04))), ((V)(0.2)), ((V)(0D)), ((V)(36D)), ((V)(16D)), ((V)(0.28)), ((V)(1.35)), ((V)(0.9)), ((V)(0.2)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), Call(hand_12, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-13D)))), Call(hand_12, V.Undef, ((V)((-1D))), ((V)(5D)), ((V)(3D))));
BRB_105 = NewObj(5).Put("brush", Fn((V _self3665, int _argc3666, V t_3672, V _a3669, V _a3670, V _a3671, V[] _rest3667) => {
MC[] _mc3675 = _mc;
IC[] _ic3674 = _ic;
V B_3673 = default;
if (_self3665.IsNullish) _self3665 = GlobalV;
B_3673 = GetC(t_3672, "B", ref _ic3674[809]);
InvokeC(t_3672, "to", ref _mc3675[782], ((V)(160D)), Lit(ref _sh[720], _ln[720], ((V)(0.25))));
{
double i_3676 = 0;
i_3676 = 0D;
while (true) {
if (!((i_3676 < 9D))) break;
InvokeC(InvokeC(t_3672, "to", ref _mc3675[783], ((V)(110D)), Lit(ref _sh[722], _ln[722], ((V)((ToNum(GetC(B_3673, "hRx", ref _ic3674[811])) - 2.4))), ((V)(2.5))), ((V)("l"))), "to", ref _mc3675[784], ((V)(110D)), Lit(ref _sh[721], _ln[721], Add(GetC(B_3673, "hRx", ref _ic3674[810]), ((V)(2.4))), ((V)((-2.5)))), ((V)("l")));
if (((i_3676 % 3D) == 1D)) {
InvokeC(t_3672, "fx", ref _mc3675[785], ((V)("foam")), ((V)("mouth")), ((V)(1D)));
}
i_3676++;
}
}
return InvokeC(t_3672, "back", ref _mc3675[786], ((V)(260D)));
return default;
}, 1, "brush", false)).Put("side", Fn((V _self3678, int _argc3679, V t_3685, V _a3682, V _a3683, V _a3684, V[] _rest3680) => {
MC[] _mc3688 = _mc;
IC[] _ic3687 = _ic;
V B_3686 = default;
if (_self3678.IsNullish) _self3678 = GlobalV;
B_3686 = GetC(t_3685, "B", ref _ic3687[812]);
InvokeC(t_3685, "to", ref _mc3688[787], ((V)(300D)), Lit(ref _sh[723], _ln[723], ((V)((-0.6))), ((V)((-7D))), Add(GetC(B_3686, "armR", ref _ic3687[813]), ((V)(8D))), ((V)((ToNum(GetC(B_3686, "hRy", ref _ic3687[814])) - 1D))), Add(GetC(B_3686, "hRx", ref _ic3687[815]), ((V)(2D))), ((V)(1.1))), ((V)("io")));
{
double i_3689 = 0;
i_3689 = 0D;
while (true) {
if (!((i_3689 < 7D))) break;
InvokeC(InvokeC(t_3685, "to", ref _mc3688[788], ((V)(110D)), Lit(ref _sh[725], _ln[725], ((V)((ToNum(GetC(B_3686, "hRy", ref _ic3687[817])) - 3.4)))), ((V)("l"))), "to", ref _mc3688[789], ((V)(110D)), Lit(ref _sh[724], _ln[724], ((V)((ToNum(GetC(B_3686, "hRy", ref _ic3687[816])) - 0.4)))), ((V)("l")));
i_3689++;
}
}
InvokeC(t_3685, "fx", ref _mc3688[790], ((V)("foam")), ((V)("mouth")), ((V)(2D)));
return InvokeC(t_3685, "back", ref _mc3688[791], ((V)(300D)));
return default;
}, 1, "side", false)).Put("gargle", Fn((V _self3691, int _argc3692, V t_3698, V _a3695, V _a3696, V _a3697, V[] _rest3693) => {
MC[] _mc3701 = _mc;
IC[] _ic3700 = _ic;
V B_3699 = default;
if (_self3691.IsNullish) _self3691 = GlobalV;
B_3699 = GetC(t_3698, "B", ref _ic3700[818]);
InvokeC(InvokeC(Invoke(InvokeC(t_3698, "to", ref _mc3701[792], ((V)(340D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(6D)), ((V)(1D))), Lit(ref _sh[729], _ln[729], ((V)(16D)), Add(GetC(B_3699, "pitch", ref _ic3700[821]), ((V)(0.34))), ((V)((-0.8))), ((V)(0.38)), ((V)(0.7)), ((V)(0.6)))), ((V)("io"))), "osc", ((V)(1000D)), ((V)(9D)), Lit(ref _sh[727], _ln[727], Add(GetC(B_3699, "sq", ref _ic3700[819]), ((V)(0.025))), ((V)(0.5))), Lit(ref _sh[728], _ln[728], GetC(B_3699, "sq", ref _ic3700[820]), ((V)(0.2))), ((V)("l"))), "fx", ref _mc3701[793], ((V)("bubble")), ((V)("mouth")), ((V)(3D))), "to", ref _mc3701[794], ((V)(200D)), Lit(ref _sh[726], _ln[726], ((V)(0.7)), ((V)(0D))));
return t_3698;
return default;
}, 1, "gargle", false)).Put("spit", Fn((V _self3702, int _argc3703, V t_3709, V _a3706, V _a3707, V _a3708, V[] _rest3704) => {
MC[] _mc3712 = _mc;
IC[] _ic3711 = _ic;
V B_3710 = default;
if (_self3702.IsNullish) _self3702 = GlobalV;
B_3710 = GetC(t_3709, "B", ref _ic3711[822]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3709, "to", ref _mc3712[795], ((V)(320D)), Lit(ref _sh[732], _ln[732], ((V)((ToNum(GetC(B_3710, "pitch", ref _ic3711[825])) - 0.3))), ((V)(0.9)), ((V)(0.9)), ((V)(0D)), ((V)(0.3))), ((V)("io"))), "to", ref _mc3712[796], ((V)(120D)), Lit(ref _sh[731], _ln[731], ((V)(0D)), ((V)(0.5)), ((V)(0.45)), Add(GetC(B_3710, "sq", ref _ic3711[824]), ((V)(0.04)))), ((V)("o"))), "fx", ref _mc3712[797], ((V)("drop")), ((V)("mouth")), ((V)(5D))), "wait", ref _mc3712[798], ((V)(260D))), "to", ref _mc3712[799], ((V)(200D)), Lit(ref _sh[730], _ln[730], ((V)(0.1)), GetC(B_3710, "sq", ref _ic3711[823])));
return InvokeC(t_3709, "back", ref _mc3712[800], ((V)(380D)));
return default;
}, 1, "spit", false)).Put("grin", Fn((V _self3713, int _argc3714, V t_3720, V X_3721, V _a3718, V _a3719, V[] _rest3715) => {
MC[] _mc3724 = _mc;
IC[] _ic3723 = _ic;
V B_3722 = default;
if (_self3713.IsNullish) _self3713 = GlobalV;
B_3722 = GetC(t_3720, "B", ref _ic3723[826]);
InvokeC(InvokeC(InvokeC(t_3720, "to", ref _mc3724[801], ((V)(300D)), Call(o_10, V.Undef, Lit(ref _sh[733], _ln[733], ((V)(1D)), ((V)(0.7)), ((V)(0.3)), ((V)(1.55)), ((V)(0.4)), Add(GetC(B_3722, "pitch", ref _ic3723[827]), ((V)(0.06))), ((V)(0D))), GetC(X_3721, "cheer", ref _ic3723[828])), ((V)("o"))), "fx", ref _mc3724[802], ((V)("spark")), ((V)("mouth")), ((V)(4D))), "wait", ref _mc3724[803], ((V)(900D)));
return InvokeC(t_3720, "back", ref _mc3724[804], ((V)(420D)));
return default;
}, 2, "grin", false)).V;
DNB_107 = NewObj(6).Put("bite", Fn((V _self3725, int _argc3726, V t_3732, V X_3733, V rec_3734, V _a3731, V[] _rest3727) => {
MC[] _mc3742 = _mc;
IC[] _ic3739 = _ic;
V B_3735 = default;
V p0_3736 = default;
V Q_3737 = default;
V md_3738 = default;
if (_self3725.IsNullish) _self3725 = GlobalV;
B_3735 = GetC(t_3732, "B", ref _ic3739[829]);
p0_3736 = (GetC(B_3735, "pitch", ref _ic3739[830]) is var _t3740 && Truthy(_t3740) ? _t3740 : ((V)(0D)));
Q_3737 = (GetC(B_3735, "sq", ref _ic3739[831]) is var _t3741 && Truthy(_t3741) ? _t3741 : ((V)(0D)));
md_3738 = GetC(X_3733, "_dm", ref _ic3739[832]);
if (SEqS(md_3738, "lap")) {
InvokeC(t_3732, "to", ref _mc3742[805], ((V)(340D)), Lit(ref _sh[734], _ln[734], ((V)((ToNum(p0_3736) - 0.24))), ((V)(0.7)), ((V)(0.3)), Add(Q_3737, ((V)(0.03)))), ((V)("io")));
} else {
if (SEqS(md_3738, "two")) {
InvokeC(t_3732, "to", ref _mc3742[806], ((V)(340D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(9D)), ((V)((-12D)))), Lit(ref _sh[735], _ln[735], ((V)(30D)), ((V)(30D)), ((V)(0.35)), Add(p0_3736, ((V)(0.02))), ((V)(0D)))), ((V)("io")));
} else {
InvokeC(t_3732, "to", ref _mc3742[807], ((V)(340D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-13D)))), Lit(ref _sh[736], _ln[736], ((V)(34D)), ((V)(0.35)), Add(p0_3736, ((V)(0.02))), ((V)(0D)))), ((V)("io")));
}
}
InvokeC(t_3732, "to", ref _mc3742[808], ((V)(120D)), Lit(ref _sh[737], _ln[737], ((V)(0D)), ((V)(0.55)), Add(Q_3737, ((V)(0.02)))), ((V)("o")));
PushC(SetC(rec_3734, "bite", (GetC(rec_3734, "bite", ref _ic3739[834]) is var _t3743 && Truthy(_t3743) ? _t3743 : Arr()), ref _ic3739[835]), ref _mc3742[809], GetC(t_3732, "t", ref _ic3739[833]));
Invoke(InvokeC(t_3732, "fx", ref _mc3742[810], ((V)("crumb")), ((V)("mouth")), ((V)(3D))), "osc", ((V)(900D)), ((V)(5D)), Lit(ref _sh[738], _ln[738], ((V)(0.6)), ((V)(0.12))), Lit(ref _sh[739], _ln[739], ((V)(0.2)), ((V)(0D))), ((V)("l")));
return InvokeC(t_3732, "back", ref _mc3742[811], ((V)(320D)));
return default;
}, 3, "bite", false)).Put("chew", Fn((V _self3744, int _argc3745, V t_3751, V _a3748, V _a3749, V _a3750, V[] _rest3746) => {
MC[] _mc3752 = _mc;
if (_self3744.IsNullish) _self3744 = GlobalV;
InvokeC(BEAT_16, "hum", ref _mc3752[812], t_3751);
return t_3751;
return default;
}, 1, "chew", false)).Put("sip", Fn((V _self3753, int _argc3754, V t_3760, V _a3757, V _a3758, V _a3759, V[] _rest3755) => {
MC[] _mc3763 = _mc;
IC[] _ic3762 = _ic;
V B_3761 = default;
if (_self3753.IsNullish) _self3753 = GlobalV;
B_3761 = GetC(t_3760, "B", ref _ic3762[836]);
InvokeC(InvokeC(Invoke(InvokeC(t_3760, "to", ref _mc3763[813], ((V)(340D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), ((V)(9D)), ((V)((-13D)))), Lit(ref _sh[743], _ln[743], ((V)(34D)), Add(GetC(B_3761, "pitch", ref _ic3762[837]), ((V)(0.12))), ((V)((-0.2))))), ((V)("io"))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[741], _ln[741], ((V)(0.3)), ((V)(0.5))), Lit(ref _sh[742], _ln[742], ((V)(0D)), ((V)(0.3))), ((V)("l"))), "to", ref _mc3763[814], ((V)(240D)), Lit(ref _sh[740], _ln[740], ((V)(0D)), ((V)(1D)), ((V)(0.3)), ((V)(0.6))), ((V)("o"))), "wait", ref _mc3763[815], ((V)(300D)));
return InvokeC(t_3760, "back", ref _mc3763[816], ((V)(380D)));
return default;
}, 1, "sip", false)).Put("crumbs", Fn((V _self3764, int _argc3765, V t_3771, V _a3768, V _a3769, V _a3770, V[] _rest3766) => {
MC[] _mc3774 = _mc;
IC[] _ic3773 = _ic;
V B_3772 = default;
if (_self3764.IsNullish) _self3764 = GlobalV;
B_3772 = GetC(t_3771, "B", ref _ic3773[838]);
InvokeC(Invoke(InvokeC(t_3771, "to", ref _mc3774[817], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)(7D))), Lit(ref _sh[746], _ln[746], ((V)(10D)), ((V)(0.8)), ((V)((ToNum(GetC(B_3772, "pitch", ref _ic3773[839])) - 0.08))))), ((V)("io"))), "osc", ((V)(800D)), ((V)(4D)), Lit(ref _sh[744], _ln[744], ((V)(9D))), Lit(ref _sh[745], _ln[745], ((V)(4D))), ((V)("l"))), "fx", ref _mc3774[818], ((V)("crumb")), ((V)("belly")), ((V)(4D)));
return InvokeC(t_3771, "back", ref _mc3774[819], ((V)(320D)));
return default;
}, 1, "crumbs", false)).Put("lick", Fn((V _self3775, int _argc3776, V t_3782, V _a3779, V _a3780, V _a3781, V[] _rest3777) => {
MC[] _mc3783 = _mc;
if (_self3775.IsNullish) _self3775 = GlobalV;
InvokeC(Invoke(InvokeC(t_3782, "to", ref _mc3783[820], ((V)(360D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), ((V)(8D)), ((V)((-12D)))), Lit(ref _sh[750], _ln[750], ((V)(32D)), ((V)(0.5)))), ((V)("io"))), "osc", ((V)(1100D)), ((V)(5D)), Lit(ref _sh[748], _ln[748], ((V)(0.6))), Lit(ref _sh[749], _ln[749], ((V)(0.1))), ((V)("s"))), "to", ref _mc3783[821], ((V)(160D)), Lit(ref _sh[747], _ln[747], ((V)(0D))));
return InvokeC(t_3782, "back", ref _mc3783[822], ((V)(380D)));
return default;
}, 1, "lick", false)).Put("yum", Fn((V _self3784, int _argc3785, V t_3791, V X_3792, V _a3789, V _a3790, V[] _rest3786) => {
MC[] _mc3793 = _mc;
IC[] _ic3794 = _ic;
if (_self3784.IsNullish) _self3784 = GlobalV;
InvokeC(BEAT_16, "belly", ref _mc3793[823], t_3791, ((V)((-1D))));
InvokeC(InvokeC(InvokeC(t_3791, "to", ref _mc3793[824], ((V)(240D)), Call(o_10, V.Undef, Lit(ref _sh[751], _ln[751], ((V)(1D)), ((V)(1D)), ((V)(0.6))), GetC(X_3792, "cheer", ref _ic3794[840])), ((V)("o"))), "fx", ref _mc3793[825], ((V)("heart")), ((V)("head")), ((V)(2D))), "wait", ref _mc3793[826], ((V)(400D)));
return InvokeC(t_3791, "back", ref _mc3793[827], ((V)(400D)));
return default;
}, 2, "yum", false)).V;
SF0_109 = Lit(ref _sh[752], _ln[752], ((V)(0.08)), ((V)((-1.2))), ((V)(0.04)), ((V)(82D)), ((V)(82D)), ((V)((-9D))), ((V)(9D)), ((V)((-1D))), ((V)((-1D))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.9)), ((V)(0.4)), ((V)(0.2)));
SFB_110 = NewObj(6).Put("wobble", Fn((V _self3795, int _argc3796, V t_3802, V _a3799, V _a3800, V _a3801, V[] _rest3797) => {
MC[] _mc3805 = _mc;
IC[] _ic3804 = _ic;
V B_3803 = default;
if (_self3795.IsNullish) _self3795 = GlobalV;
B_3803 = GetC(t_3802, "B", ref _ic3804[841]);
Invoke(InvokeC(t_3802, "to", ref _mc3805[828], ((V)(160D)), Lit(ref _sh[755], _ln[755], ((V)(0.6)))), "osc", ((V)(1600D)), ((V)(3D)), Lit(ref _sh[753], _ln[753], ((V)(7D)), ((V)(98D)), ((V)(58D)), ((V)(0.8))), Lit(ref _sh[754], _ln[754], ((V)((-7D))), ((V)(58D)), ((V)(98D)), ((V)((-0.8)))), ((V)("s")));
return InvokeC(t_3802, "back", ref _mc3805[829], ((V)(400D)));
return default;
}, 1, "wobble", false)).Put("crouch", Fn((V _self3806, int _argc3807, V t_3813, V _a3810, V _a3811, V _a3812, V[] _rest3808) => {
MC[] _mc3816 = _mc;
IC[] _ic3815 = _ic;
V B_3814 = default;
if (_self3806.IsNullish) _self3806 = GlobalV;
B_3814 = GetC(t_3813, "B", ref _ic3815[842]);
InvokeC(InvokeC(InvokeC(t_3813, "to", ref _mc3816[830], ((V)(400D)), Lit(ref _sh[757], _ln[757], Add(GetC(B_3814, "sq", ref _ic3815[845]), ((V)(0.1))), ((V)((ToNum(GetC(B_3814, "lift", ref _ic3815[846])) - 1.6))), ((V)(50D)), ((V)(50D)), ((V)(2D)), ((V)(2D)), ((V)((ToNum(GetC(B_3814, "pitch", ref _ic3815[847])) - 0.08))), ((V)(0.3))), ((V)("io"))), "wait", ref _mc3816[831], ((V)(600D))), "to", ref _mc3816[832], ((V)(300D)), Lit(ref _sh[756], _ln[756], ((V)((ToNum(GetC(B_3814, "sq", ref _ic3815[843])) - 0.06))), Add(GetC(B_3814, "lift", ref _ic3815[844]), ((V)(1.5))), ((V)(0D)), ((V)(0.4))), ((V)("o")));
return InvokeC(t_3813, "back", ref _mc3816[833], ((V)(400D)));
return default;
}, 1, "crouch", false)).Put("carve", Fn((V _self3817, int _argc3818, V t_3824, V _a3821, V _a3822, V _a3823, V[] _rest3819) => {
MC[] _mc3825 = _mc;
if (_self3817.IsNullish) _self3817 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3824, "to", ref _mc3825[834], ((V)(500D)), Lit(ref _sh[759], _ln[759], ((V)(9D)), ((V)(1.4)), ((V)(110D)), ((V)(40D)), ((V)((-6D))), ((V)(1D))), ((V)("s"))), "fx", ref _mc3825[835], ((V)("gust")), ((V)("head"))), "wait", ref _mc3825[836], ((V)(700D))), "to", ref _mc3825[837], ((V)(600D)), Lit(ref _sh[758], _ln[758], ((V)((-9D))), ((V)((-1.4))), ((V)(40D)), ((V)(110D)), ((V)(6D))), ((V)("s"))), "fx", ref _mc3825[838], ((V)("splash")), ((V)("belly")), ((V)(4D))), "wait", ref _mc3825[839], ((V)(500D)));
return InvokeC(t_3824, "back", ref _mc3825[840], ((V)(500D)));
return default;
}, 1, "carve", false)).Put("bump", Fn((V _self3826, int _argc3827, V t_3833, V _a3830, V _a3831, V _a3832, V[] _rest3828) => {
MC[] _mc3836 = _mc;
IC[] _ic3835 = _ic;
V B_3834 = default;
if (_self3826.IsNullish) _self3826 = GlobalV;
B_3834 = GetC(t_3833, "B", ref _ic3835[848]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3833, "to", ref _mc3836[841], ((V)(200D)), Lit(ref _sh[763], _ln[763], Add(GetC(B_3834, "sq", ref _ic3835[854]), ((V)(0.08))), ((V)((ToNum(GetC(B_3834, "lift", ref _ic3835[855])) - 1D)))), ((V)("i"))), "to", ref _mc3836[842], ((V)(260D)), Lit(ref _sh[762], _ln[762], ((V)((ToNum(GetC(B_3834, "sq", ref _ic3835[852])) - 0.08))), Add(GetC(B_3834, "lift", ref _ic3835[853]), ((V)(5D))), ((V)(110D)), ((V)(110D)), ((V)(0.4)), ((V)(1D))), ((V)("o"))), "fx", ref _mc3836[843], ((V)("splash")), ((V)("belly")), ((V)(6D))), "to", ref _mc3836[844], ((V)(260D)), Lit(ref _sh[761], _ln[761], Add(GetC(B_3834, "sq", ref _ic3835[850]), ((V)(0.1))), GetC(B_3834, "lift", ref _ic3835[851])), ((V)("i"))), "to", ref _mc3836[845], ((V)(200D)), Lit(ref _sh[760], _ln[760], GetC(B_3834, "sq", ref _ic3835[849])), ((V)("io")));
return InvokeC(t_3833, "back", ref _mc3836[846], ((V)(300D)));
return default;
}, 1, "bump", false)).Put("hang10", Fn((V _self3837, int _argc3838, V t_3844, V X_3845, V _a3842, V _a3843, V[] _rest3839) => {
MC[] _mc3847 = _mc;
IC[] _ic3846 = _ic;
if (_self3837.IsNullish) _self3837 = GlobalV;
InvokeC(t_3844, "to", ref _mc3847[847], ((V)(320D)), Call(o_10, V.Undef, Lit(ref _sh[764], _ln[764], ((V)(158D)), ((V)((-6D))), ((V)(0.5)), ((V)(0.7)), ((V)(1D)), ((V)(0.4))), GetC(X_3845, "cheer", ref _ic3846[856])), ((V)("o")));
if (Truthy(GetC(X_3845, "cheerFx", ref _ic3846[857]))) {
InvokeSpread(t_3844, "fx", new ArrBuilder().Spread(GetC(X_3845, "cheerFx", ref _ic3846[858])).V);
} else {
InvokeC(t_3844, "fx", ref _mc3847[848], ((V)("spark")), ((V)("head")), ((V)(3D)));
}
Invoke(t_3844, "osc", ((V)(1000D)), ((V)(3D)), Lit(ref _sh[765], _ln[765], ((V)(140D))), Lit(ref _sh[766], _ln[766], ((V)(165D))), ((V)("io")));
return InvokeC(t_3844, "back", ref _mc3847[849], ((V)(420D)));
return default;
}, 2, "hang10", false)).Put("wipe", Fn((V _self3848, int _argc3849, V t_3855, V _a3852, V _a3853, V _a3854, V[] _rest3850) => {
MC[] _mc3856 = _mc;
if (_self3848.IsNullish) _self3848 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_3855, "to", ref _mc3856[850], ((V)(150D)), Lit(ref _sh[772], _ln[772], ((V)(1D)), ((V)(0.6)), ((V)(0.5)), ((V)(12D)), ((V)(1.5))), ((V)("o"))), "osc", ((V)(900D)), ((V)(6D)), Lit(ref _sh[770], _ln[770], ((V)(150D)), ((V)(30D))), Lit(ref _sh[771], _ln[771], ((V)(30D)), ((V)(150D))), ((V)("l"))), "to", ref _mc3856[851], ((V)(300D)), Lit(ref _sh[769], _ln[769], ((V)((-4D))), ((V)((-0.5))))), "to", ref _mc3856[852], ((V)(300D)), Lit(ref _sh[768], _ln[768], ((V)(0D)), ((V)(0D)), ((V)(0.3)))), "fx", ref _mc3856[853], ((V)("sweat")), ((V)("head"))), "to", ref _mc3856[854], ((V)(300D)), Lit(ref _sh[767], _ln[767], ((V)(0.6)), ((V)(1D)), ((V)(1D)), ((V)(0.3))), ((V)("o")));
return InvokeC(t_3855, "back", ref _mc3856[855], ((V)(420D)));
return default;
}, 1, "wipe", false)).V;
FS0_111 = Call(o_10, V.Undef, Lit(ref _sh[773], _ln[773], ((V)(0D)), ((V)(0D)), ((V)(0.02)), ((V)(24D)), ((V)(30D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.6)), ((V)(0.2))), Call(hand_12, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-4D)))), Call(hand_12, V.Undef, ((V)((-1D))), ((V)(9D)), ((V)((-2D)))));
FB_112 = NewObj(4).Put("cast", Fn((V _self3857, int _argc3858, V t_3864, V X_3865, V rec_3866, V _a3863, V[] _rest3859) => {
MC[] _mc3871 = _mc;
IC[] _ic3870 = _ic;
V B_3867 = default;
V a_3868 = default;
V f_3869 = default;
if (_self3857.IsNullish) _self3857 = GlobalV;
B_3867 = GetC(t_3864, "B", ref _ic3870[859]);
InvokeC(t_3864, "to", ref _mc3871[856], ((V)(160D)), Lit(ref _sh[774], _ln[774], ((V)(0.3)), ((V)((-0.2)))));
a_3868 = GetC(t_3864, "t", ref _ic3870[860]);
InvokeC(t_3864, "to", ref _mc3871[857], ((V)(420D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-10D)))), Lit(ref _sh[775], _ln[775], ((V)(128D)), ((V)(60D)), ((V)((-1D))), ((V)((-4D))), Add(GetC(B_3867, "pitch", ref _ic3870[861]), ((V)(0.1))))), ((V)("io")));
f_3869 = GetC(t_3864, "t", ref _ic3870[862]);
InvokeC(t_3864, "to", ref _mc3871[858], ((V)(180D)), Lit(ref _sh[776], _ln[776], ((V)(44D)), ((V)((-5D))), ((V)(32D)), ((V)(1.2)), ((V)(3D)), ((V)(0D)), ((V)(0.35)), ((V)((ToNum(GetC(B_3867, "pitch", ref _ic3870[863])) - 0.04)))), ((V)("o")));
PushC(SetC(rec_3866, "cast", (GetC(rec_3866, "cast", ref _ic3870[864]) is var _t3872 && Truthy(_t3872) ? _t3872 : Arr()), ref _ic3870[865]), ref _mc3871[859], Arr(a_3868, f_3869));
InvokeC(InvokeC(t_3864, "to", ref _mc3871[860], ((V)(420D)), Lit(ref _sh[777], _ln[777], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc3871[861], ((V)(400D)));
return InvokeC(t_3864, "back", ref _mc3871[862], ((V)(400D)));
return default;
}, 3, "cast", false)).Put("nibble", Fn((V _self3873, int _argc3874, V t_3880, V X_3881, V rec_3882, V _a3879, V[] _rest3875) => {
MC[] _mc3885 = _mc;
IC[] _ic3884 = _ic;
V B_3883 = default;
if (_self3873.IsNullish) _self3873 = GlobalV;
B_3883 = GetC(t_3880, "B", ref _ic3884[866]);
InvokeC(t_3880, "to", ref _mc3885[863], ((V)(200D)), Lit(ref _sh[778], _ln[778], ((V)(0.8)), ((V)((ToNum(GetC(B_3883, "pitch", ref _ic3884[867])) - 0.1))), ((V)(0.7)), ((V)(0.6)), ((V)((-8D))), ((V)((-8D)))), ((V)("o")));
PushC(SetC(rec_3882, "nib", (GetC(rec_3882, "nib", ref _ic3884[869]) is var _t3886 && Truthy(_t3886) ? _t3886 : Arr()), ref _ic3884[870]), ref _mc3885[864], GetC(t_3880, "t", ref _ic3884[868]));
InvokeC(Invoke(t_3880, "osc", ((V)(700D)), ((V)(2D)), Lit(ref _sh[779], _ln[779], Add(GetC(B_3883, "hRy", ref _ic3884[871]), ((V)(1.5)))), Lit(ref _sh[780], _ln[780], GetC(B_3883, "hRy", ref _ic3884[872])), ((V)("l"))), "wait", ref _mc3885[865], ((V)(400D)));
return InvokeC(t_3880, "back", ref _mc3885[866], ((V)(380D)));
return default;
}, 3, "nibble", false)).Put("reel", Fn((V _self3887, int _argc3888, V t_3894, V X_3895, V rec_3896, V _a3893, V[] _rest3889) => {
MC[] _mc3900 = _mc;
IC[] _ic3899 = _ic;
V B_3897 = default;
V a_3898 = default;
if (_self3887.IsNullish) _self3887 = GlobalV;
B_3897 = GetC(t_3894, "B", ref _ic3899[873]);
a_3898 = GetC(t_3894, "t", ref _ic3899[874]);
InvokeC(t_3894, "to", ref _mc3900[867], ((V)(150D)), Lit(ref _sh[781], _ln[781], ((V)(66D)), ((V)((ToNum(GetC(B_3897, "hRy", ref _ic3899[875])) - 4D))), ((V)((-1D))), ((V)((-3D))), ((V)(1D)), ((V)(0.5)), ((V)(0.5))), ((V)("o")));
{
double i_3901 = 0;
i_3901 = 0D;
while (true) {
if (!((i_3901 < 6D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_3894, "to", ref _mc3900[868], ((V)(140D)), Lit(ref _sh[785], _ln[785], Add(GetC(B_3897, "hLx", ref _ic3899[882]), ((V)(2D))), ((V)((ToNum(GetC(B_3897, "hLy", ref _ic3899[883])) - 2D))), ((V)((-4D)))), ((V)("l"))), "to", ref _mc3900[869], ((V)(140D)), Lit(ref _sh[784], _ln[784], GetC(B_3897, "hLx", ref _ic3899[880]), ((V)((ToNum(GetC(B_3897, "hLy", ref _ic3899[881])) - 4D)))), ((V)("l"))), "to", ref _mc3900[870], ((V)(140D)), Lit(ref _sh[783], _ln[783], ((V)((ToNum(GetC(B_3897, "hLx", ref _ic3899[878])) - 2D))), ((V)((ToNum(GetC(B_3897, "hLy", ref _ic3899[879])) - 2D))), ((V)((-2D)))), ((V)("l"))), "to", ref _mc3900[871], ((V)(140D)), Lit(ref _sh[782], _ln[782], GetC(B_3897, "hLx", ref _ic3899[876]), GetC(B_3897, "hLy", ref _ic3899[877])), ((V)("l")));
i_3901++;
}
}
InvokeC(t_3894, "fx", ref _mc3900[872], ((V)("sweat")), ((V)("head")));
PushC(SetC(rec_3896, "reel", (GetC(rec_3896, "reel", ref _ic3899[885]) is var _t3903 && Truthy(_t3903) ? _t3903 : Arr()), ref _ic3899[886]), ref _mc3900[873], Arr(a_3898, GetC(t_3894, "t", ref _ic3899[884])));
return t_3894;
return default;
}, 3, "reel", false)).Put("catch", Fn((V _self3904, int _argc3905, V t_3911, V X_3912, V rec_3913, V _a3910, V[] _rest3906) => {
MC[] _mc3916 = _mc;
IC[] _ic3915 = _ic;
V a_3914 = default;
if (_self3904.IsNullish) _self3904 = GlobalV;
a_3914 = GetC(t_3911, "t", ref _ic3915[887]);
InvokeC(t_3911, "to", ref _mc3916[874], ((V)(240D)), Call(o_10, V.Undef, Lit(ref _sh[786], _ln[786], ((V)(150D)), ((V)((-10D))), ((V)(0D)), ((V)(124D)), ((V)((-8D))), ((V)(0D)), ((V)(2.4)), ((V)((-0.06))), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.5)), ((V)(0.5))), GetC(X_3912, "cheer", ref _ic3915[888])), ((V)("o")));
if (Truthy(GetC(X_3912, "cheerFx", ref _ic3915[889]))) {
InvokeSpread(t_3911, "fx", new ArrBuilder().Spread(GetC(X_3912, "cheerFx", ref _ic3915[890])).V);
} else {
InvokeC(t_3911, "fx", ref _mc3916[875], ((V)("spark")), ((V)("head")), ((V)(4D)));
}
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3911, "to", ref _mc3916[876], ((V)(200D)), Lit(ref _sh[789], _ln[789], ((V)(0D)), ((V)(0.04))), ((V)("i"))), "to", ref _mc3916[877], ((V)(200D)), Lit(ref _sh[788], _ln[788], ((V)(0D)))), "wait", ref _mc3916[878], ((V)(600D))), "to", ref _mc3916[879], ((V)(400D)), Lit(ref _sh[787], _ln[787], ((V)(8D)), ((V)(0.6)), ((V)((-0.6))), ((V)(128D)), ((V)(0.2))), ((V)("io"))), "wait", ref _mc3916[880], ((V)(800D)));
PushC(SetC(rec_3913, "catch", (GetC(rec_3913, "catch", ref _ic3915[892]) is var _t3917 && Truthy(_t3917) ? _t3917 : Arr()), ref _ic3915[893]), ref _mc3916[881], Arr(a_3914, GetC(t_3911, "t", ref _ic3915[891])));
return InvokeC(t_3911, "back", ref _mc3916[882], ((V)(450D)));
return default;
}, 3, "catch", false)).V;
SUNB_114 = NewObj(6).Put("sigh", Fn((V _self3918, int _argc3919, V t_3925, V _a3922, V _a3923, V _a3924, V[] _rest3920) => {
MC[] _mc3926 = _mc;
if (_self3918.IsNullish) _self3918 = GlobalV;
InvokeC(BEAT_16, "sigh", ref _mc3926[883], t_3925);
return t_3925;
return default;
}, 1, "sigh", false)).Put("doze", Fn((V _self3927, int _argc3928, V t_3934, V _a3931, V _a3932, V _a3933, V[] _rest3929) => {
MC[] _mc3935 = _mc;
if (_self3927.IsNullish) _self3927 = GlobalV;
InvokeC(BEAT_16, "doze", ref _mc3935[884], t_3934);
return t_3934;
return default;
}, 1, "doze", false)).Put("toes", Fn((V _self3936, int _argc3937, V t_3943, V _a3940, V _a3941, V _a3942, V[] _rest3938) => {
MC[] _mc3946 = _mc;
IC[] _ic3945 = _ic;
V B_3944 = default;
if (_self3936.IsNullish) _self3936 = GlobalV;
B_3944 = GetC(t_3943, "B", ref _ic3945[894]);
InvokeC(Invoke(t_3943, "osc", ((V)(1600D)), ((V)(4D)), Lit(ref _sh[791], _ln[791], Add(GetC(B_3944, "footL", ref _ic3945[895]), ((V)(1.6))), ((V)((ToNum(GetC(B_3944, "footR", ref _ic3945[896])) - 0.4)))), Lit(ref _sh[792], _ln[792], ((V)((ToNum(GetC(B_3944, "footL", ref _ic3945[897])) - 0.4))), Add(GetC(B_3944, "footR", ref _ic3945[898]), ((V)(1.6)))), ((V)("s"))), "to", ref _mc3946[885], ((V)(200D)), Lit(ref _sh[790], _ln[790], ((V)(1D))));
return InvokeC(t_3943, "back", ref _mc3946[886], ((V)(360D)));
return default;
}, 1, "toes", false)).Put("sip", Fn((V _self3947, int _argc3948, V t_3954, V _a3951, V _a3952, V _a3953, V[] _rest3949) => {
MC[] _mc3957 = _mc;
IC[] _ic3956 = _ic;
V B_3955 = default;
if (_self3947.IsNullish) _self3947 = GlobalV;
B_3955 = GetC(t_3954, "B", ref _ic3956[899]);
InvokeC(InvokeC(Invoke(InvokeC(t_3954, "to", ref _mc3957[887], ((V)(400D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-12D)))), Lit(ref _sh[796], _ln[796], ((V)(40D)), ((V)((ToNum(GetC(B_3955, "pitch", ref _ic3956[900])) - 0.06))))), ((V)("io"))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[794], _ln[794], ((V)(0.35))), Lit(ref _sh[795], _ln[795], ((V)(0D))), ((V)("l"))), "to", ref _mc3957[888], ((V)(240D)), Lit(ref _sh[793], _ln[793], ((V)(1D)), ((V)(0.3)), ((V)(0.6))), ((V)("o"))), "wait", ref _mc3957[889], ((V)(300D)));
return InvokeC(t_3954, "back", ref _mc3957[890], ((V)(420D)));
return default;
}, 1, "sip", false)).Put("lotion", Fn((V _self3958, int _argc3959, V t_3965, V _a3962, V _a3963, V _a3964, V[] _rest3960) => {
MC[] _mc3966 = _mc;
if (_self3958.IsNullish) _self3958 = GlobalV;
InvokeC(Invoke(InvokeC(t_3965, "to", ref _mc3966[891], ((V)(360D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)(6D))), Lit(ref _sh[799], _ln[799], ((V)(10D)))), ((V)("io"))), "osc", ((V)(1400D)), ((V)(4D)), Lit(ref _sh[797], _ln[797], ((V)(9D)), ((V)(4D))), Lit(ref _sh[798], _ln[798], ((V)(4D)), ((V)(8D))), ((V)("s"))), "fx", ref _mc3966[892], ((V)("spark")), ((V)("belly")), ((V)(2D)));
return InvokeC(t_3965, "back", ref _mc3966[893], ((V)(380D)));
return default;
}, 1, "lotion", false)).Put("peek", Fn((V _self3967, int _argc3968, V t_3974, V _a3971, V _a3972, V _a3973, V[] _rest3969) => {
MC[] _mc3977 = _mc;
IC[] _ic3976 = _ic;
V B_3975 = default;
if (_self3967.IsNullish) _self3967 = GlobalV;
B_3975 = GetC(t_3974, "B", ref _ic3976[901]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3974, "to", ref _mc3977[894], ((V)(300D)), Lit(ref _sh[802], _ln[802], ((V)(1D)), ((V)(0.7)), ((V)(0.6)), ((V)((-0.3))), ((V)((ToNum(GetC(B_3975, "pitch", ref _ic3976[903])) - 0.1))), ((V)((ToNum(GetC(B_3975, "htilt", ref _ic3976[904])) - 3D))), ((V)(0D))), ((V)("io"))), "wait", ref _mc3977[895], ((V)(900D))), "to", ref _mc3977[896], ((V)(200D)), Lit(ref _sh[801], _ln[801], ((V)(0.5)), ((V)(1D)), ((V)(0.6))), ((V)("o"))), "wait", ref _mc3977[897], ((V)(300D))), "to", ref _mc3977[898], ((V)(300D)), Lit(ref _sh[800], _ln[800], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), GetC(B_3975, "hap", ref _ic3976[902])), ((V)("io")));
return InvokeC(t_3974, "back", ref _mc3977[899], ((V)(300D)));
return default;
}, 1, "peek", false)).V;
SHADES_115 = ((V)(JsStrBuf.Begin().S("<path d=\"M-9.4-1.2L-12.8-2.6M9.4-1.2L12.8-2.6\" stroke=\"#2a1a30\" stroke-width=\"0.7\" stroke-linecap=\"round\"/><path d=\"M-1.4-0.6Q0-1.8 1.4-0.6\" stroke=\"#2a1a30\" stroke-width=\"0.8\" fill=\"none\"/>").V(InvokeC(InvokeC(Arr(((V)((-5D))), ((V)(5D))), "map", ref _mc2804[900], Fn((V _arrowThis3985, int _argc3978, V x_3984, V _a3981, V _a3982, V _a3983, V[] _rest3979) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(x_3984).S("\" cy=\"0\" rx=\"4.1\" ry=\"3.2\" fill=\"#2a2440\" stroke=\"#e8483c\" stroke-width=\"0.6\"/><path d=\"M").N((ToNum(x_3984) - 2.4)).S(" -1.2Q").N((ToNum(x_3984) - 1D)).S(" -2.4 ").V(Add(x_3984, ((V)(1D)))).S(" -2\" stroke=\"#ffffff\" stroke-width=\"0.7\" fill=\"none\" opacity=\"0.7\" stroke-linecap=\"round\"/>").End()));
}, 1, "", true)), "join", ref _mc2804[901], ((V)("")))).End()));
TB0_120 = Lit(ref _sh[803], _ln[803], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.9)), ((V)(0.5)), ((V)(0.1)));
TBB_121 = NewObj(6).Put("hop", Fn((V _self3986, int _argc3987, V t_3993, V _a3990, V _a3991, V _a3992, V[] _rest3988) => {
MC[] _mc3998 = _mc;
IC[] _ic3995 = _ic;
V B_3994 = default;
if (_self3986.IsNullish) _self3986 = GlobalV;
B_3994 = GetC(t_3993, "B", ref _ic3995[905]);
{
double i_3996 = 0;
i_3996 = 0D;
while (true) {
if (!((i_3996 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_3993, "to", ref _mc3998[902], ((V)(110D)), Lit(ref _sh[806], _ln[806], Add(GetC(B_3994, "sq", ref _ic3995[912]), ((V)(0.1))), ((V)((ToNum(GetC(B_3994, "lift", ref _ic3995[913])) - 1D)))), ((V)("i"))), "to", ref _mc3998[903], ((V)(200D)), Lit(ref _sh[805], _ln[805], ((V)((ToNum(GetC(B_3994, "sq", ref _ic3995[910])) - 0.05))), Add(GetC(B_3994, "lift", ref _ic3995[911]), ((V)(5D))), ((V)(50D)), ((V)(50D))), ((V)("o"))), "to", ref _mc3998[904], ((V)(200D)), Lit(ref _sh[804], _ln[804], GetC(B_3994, "sq", ref _ic3995[906]), GetC(B_3994, "lift", ref _ic3995[907]), GetC(B_3994, "armL", ref _ic3995[908]), GetC(B_3994, "armR", ref _ic3995[909])), ((V)("i")));
i_3996++;
}
}
return t_3993;
return default;
}, 1, "hop", false)).Put("jumps", Fn((V _self3999, int _argc4000, V t_4006, V _a4003, V _a4004, V _a4005, V[] _rest4001) => {
MC[] _mc4009 = _mc;
IC[] _ic4008 = _ic;
V B_4007 = default;
if (_self3999.IsNullish) _self3999 = GlobalV;
B_4007 = GetC(t_4006, "B", ref _ic4008[914]);
InvokeC(t_4006, "to", ref _mc4009[905], ((V)(160D)), Lit(ref _sh[807], _ln[807], ((V)(1D)), ((V)(0.4))));
{
double i_4010 = 0;
i_4010 = 0D;
while (true) {
if (!((i_4010 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_4006, "to", ref _mc4009[906], ((V)(120D)), Lit(ref _sh[810], _ln[810], Add(GetC(B_4007, "sq", ref _ic4008[919]), ((V)(0.16))), ((V)((ToNum(GetC(B_4007, "lift", ref _ic4008[920])) - 1.6))), ((V)(12D)), ((V)(12D))), ((V)("i"))), "to", ref _mc4009[907], ((V)(300D)), Lit(ref _sh[809], _ln[809], ((V)((ToNum(GetC(B_4007, "sq", ref _ic4008[917])) - 0.1))), Add(Add(GetC(B_4007, "lift", ref _ic4008[918]), ((V)(11D))), ((V)((i_4010 * 2D)))), ((V)(112D)), ((V)(112D)), ((V)(1.4)), ((V)(1.4))), ((V)("o"))), "to", ref _mc4009[908], ((V)(300D)), Lit(ref _sh[808], _ln[808], Add(GetC(B_4007, "sq", ref _ic4008[915]), ((V)(0.02))), GetC(B_4007, "lift", ref _ic4008[916]), ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
i_4010++;
}
}
return InvokeC(t_4006, "back", ref _mc4009[909], ((V)(200D)));
return default;
}, 1, "jumps", false)).Put("star", Fn((V _self4012, int _argc4013, V t_4019, V X_4020, V _a4017, V _a4018, V[] _rest4014) => {
MC[] _mc4024 = _mc;
IC[] _ic4022 = _ic;
V B_4021 = default;
if (_self4012.IsNullish) _self4012 = GlobalV;
B_4021 = GetC(t_4019, "B", ref _ic4022[921]);
InvokeC(InvokeC(InvokeC(t_4019, "to", ref _mc4024[910], ((V)(140D)), Lit(ref _sh[813], _ln[813], Add(GetC(B_4021, "sq", ref _ic4022[927]), ((V)(0.18))), ((V)((ToNum(GetC(B_4021, "lift", ref _ic4022[928])) - 2D)))), ((V)("i"))), "to", ref _mc4024[911], ((V)(340D)), Lit(ref _sh[812], _ln[812], ((V)((ToNum(GetC(B_4021, "sq", ref _ic4022[925])) - 0.12))), Add(GetC(B_4021, "lift", ref _ic4022[926]), ((V)(16D)))), ((V)("o"))), "to", ref _mc4024[912], ((V)(180D)), Call(o_10, V.Undef, Lit(ref _sh[811], _ln[811], Add(GetC(B_4021, "lift", ref _ic4022[922]), ((V)(18D))), ((V)(160D)), ((V)(160D)), ((V)((-7D))), ((V)(7D)), ((V)((-4D))), ((V)((-4D))), ((V)(3D)), ((V)(3D)), ((V)(0.6)), ((V)(0.6)), ((V)(1D)), ((V)(1D))), (GetC(X_4020, "tk", ref _ic4022[923]) is var _t4023 && Truthy(_t4023) ? _t4023 : GetC(X_4020, "cheer", ref _ic4022[924]))), ((V)("o")));
if (Truthy(GetC(X_4020, "cheerFx", ref _ic4022[929]))) {
InvokeSpread(t_4019, "fx", new ArrBuilder().Spread(GetC(X_4020, "cheerFx", ref _ic4022[930])).V);
} else {
InvokeC(t_4019, "fx", ref _mc4024[913], ((V)("spark")), ((V)("body")), ((V)(4D)));
}
InvokeC(InvokeC(InvokeC(t_4019, "to", ref _mc4024[914], ((V)(200D)), Lit(ref _sh[816], _ln[816], Add(GetC(B_4021, "lift", ref _ic4022[934]), ((V)(15D))), ((V)(60D)), ((V)(60D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc4024[915], ((V)(280D)), Lit(ref _sh[815], _ln[815], GetC(B_4021, "lift", ref _ic4022[932]), Add(GetC(B_4021, "sq", ref _ic4022[933]), ((V)(0.14)))), ((V)("i"))), "to", ref _mc4024[916], ((V)(200D)), Lit(ref _sh[814], _ln[814], GetC(B_4021, "sq", ref _ic4022[931])), ((V)("o")));
return InvokeC(t_4019, "back", ref _mc4024[917], ((V)(250D)));
return default;
}, 2, "star", false)).Put("tuck", Fn((V _self4025, int _argc4026, V t_4032, V _a4029, V _a4030, V _a4031, V[] _rest4027) => {
MC[] _mc4035 = _mc;
IC[] _ic4034 = _ic;
V B_4033 = default;
if (_self4025.IsNullish) _self4025 = GlobalV;
B_4033 = GetC(t_4032, "B", ref _ic4034[935]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_4032, "to", ref _mc4035[918], ((V)(140D)), Lit(ref _sh[822], _ln[822], Add(GetC(B_4033, "sq", ref _ic4034[945]), ((V)(0.18))), ((V)((ToNum(GetC(B_4033, "lift", ref _ic4034[946])) - 2D)))), ((V)("i"))), "to", ref _mc4035[919], ((V)(320D)), Lit(ref _sh[821], _ln[821], ((V)((ToNum(GetC(B_4033, "sq", ref _ic4034[943])) - 0.1))), Add(GetC(B_4033, "lift", ref _ic4034[944]), ((V)(15D))), ((V)(120D)), ((V)(120D))), ((V)("o"))), "to", ref _mc4035[920], ((V)(180D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(7D)), ((V)(6D))), Lit(ref _sh[820], _ln[820], Add(GetC(B_4033, "lift", ref _ic4034[941]), ((V)(17D))), Add(GetC(B_4033, "sq", ref _ic4034[942]), ((V)(0.12))), ((V)((-4D))), ((V)((-4D))), ((V)(4D)), ((V)(4D)), ((V)(1D)), ((V)(0.8)))), ((V)("io"))), "to", ref _mc4035[921], ((V)(180D)), Lit(ref _sh[819], _ln[819], Add(GetC(B_4033, "lift", ref _ic4034[939]), ((V)(14D))), ((V)((ToNum(GetC(B_4033, "sq", ref _ic4034[940])) - 0.06))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(70D)), ((V)(70D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.6)), ((V)(0.45))), ((V)("io"))), "to", ref _mc4035[922], ((V)(280D)), Lit(ref _sh[818], _ln[818], GetC(B_4033, "lift", ref _ic4034[937]), Add(GetC(B_4033, "sq", ref _ic4034[938]), ((V)(0.14)))), ((V)("i"))), "to", ref _mc4035[923], ((V)(200D)), Lit(ref _sh[817], _ln[817], GetC(B_4033, "sq", ref _ic4034[936]), ((V)(0D))), ((V)("o")));
return InvokeC(t_4032, "back", ref _mc4035[924], ((V)(250D)));
return default;
}, 1, "tuck", false)).Put("seat", Fn((V _self4036, int _argc4037, V t_4043, V _a4040, V _a4041, V _a4042, V[] _rest4038) => {
MC[] _mc4046 = _mc;
IC[] _ic4045 = _ic;
V B_4044 = default;
if (_self4036.IsNullish) _self4036 = GlobalV;
B_4044 = GetC(t_4043, "B", ref _ic4045[947]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_4043, "to", ref _mc4046[925], ((V)(130D)), Lit(ref _sh[829], _ln[829], Add(GetC(B_4044, "sq", ref _ic4045[959]), ((V)(0.14))), ((V)((ToNum(GetC(B_4044, "lift", ref _ic4045[960])) - 1.4)))), ((V)("i"))), "to", ref _mc4046[926], ((V)(280D)), Lit(ref _sh[828], _ln[828], ((V)((ToNum(GetC(B_4044, "sq", ref _ic4045[957])) - 0.08))), Add(GetC(B_4044, "lift", ref _ic4045[958]), ((V)(10D))), ((V)(90D)), ((V)(90D))), ((V)("o"))), "to", ref _mc4046[927], ((V)(260D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(4D)), ((V)(2D))), Lit(ref _sh[827], _ln[827], ((V)(1D)), Add(GetC(B_4044, "sq", ref _ic4045[955]), ((V)(0.06))), Add(GetC(B_4044, "lift", ref _ic4045[956]), ((V)(4D))), ((V)(2.4)), ((V)(2.4)), ((V)(20D)), ((V)(20D)), ((V)(0.4)))), ((V)("io"))), "to", ref _mc4046[928], ((V)(160D)), Lit(ref _sh[826], _ln[826], ((V)((ToNum(GetC(B_4044, "lift", ref _ic4045[953])) - 1.5))), Add(GetC(B_4044, "sq", ref _ic4045[954]), ((V)(0.2)))), ((V)("i"))), "to", ref _mc4046[929], ((V)(300D)), Lit(ref _sh[825], _ln[825], ((V)(0D)), Add(GetC(B_4044, "lift", ref _ic4045[951]), ((V)(9D))), ((V)((ToNum(GetC(B_4044, "sq", ref _ic4045[952])) - 0.08))), ((V)(0D)), ((V)(0D)), ((V)(110D)), ((V)(110D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.6))), ((V)("o"))), "to", ref _mc4046[930], ((V)(280D)), Lit(ref _sh[824], _ln[824], GetC(B_4044, "lift", ref _ic4045[949]), Add(GetC(B_4044, "sq", ref _ic4045[950]), ((V)(0.1)))), ((V)("i"))), "to", ref _mc4046[931], ((V)(200D)), Lit(ref _sh[823], _ln[823], GetC(B_4044, "sq", ref _ic4045[948]), ((V)(0D))), ((V)("o")));
return InvokeC(t_4043, "back", ref _mc4046[932], ((V)(250D)));
return default;
}, 1, "seat", false)).Put("spin", Fn((V _self4047, int _argc4048, V t_4054, V _a4051, V _a4052, V _a4053, V[] _rest4049) => {
MC[] _mc4057 = _mc;
IC[] _ic4056 = _ic;
V B_4055 = default;
if (_self4047.IsNullish) _self4047 = GlobalV;
B_4055 = GetC(t_4054, "B", ref _ic4056[961]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_4054, "to", ref _mc4057[933], ((V)(140D)), Lit(ref _sh[834], _ln[834], Add(GetC(B_4055, "sq", ref _ic4056[967]), ((V)(0.16))), ((V)((ToNum(GetC(B_4055, "lift", ref _ic4056[968])) - 1.8)))), ((V)("i"))), "to", ref _mc4057[934], ((V)(380D)), Lit(ref _sh[833], _ln[833], ((V)((ToNum(GetC(B_4055, "sq", ref _ic4056[965])) - 0.12))), Add(GetC(B_4055, "lift", ref _ic4056[966]), ((V)(16D))), ((V)(180D)), ((V)(150D)), ((V)(150D)), ((V)(1D)), ((V)(0.5))), ((V)("o"))), "to", ref _mc4057[935], ((V)(380D)), Lit(ref _sh[832], _ln[832], ((V)(360D)), GetC(B_4055, "lift", ref _ic4056[963]), Add(GetC(B_4055, "sq", ref _ic4056[964]), ((V)(0.12))), ((V)(60D)), ((V)(60D))), ((V)("i"))), "to", ref _mc4057[936], ((V)(10D)), Lit(ref _sh[831], _ln[831], ((V)(0D)))), "to", ref _mc4057[937], ((V)(200D)), Lit(ref _sh[830], _ln[830], GetC(B_4055, "sq", ref _ic4056[962])), ((V)("o")));
return InvokeC(t_4054, "back", ref _mc4057[938], ((V)(250D)));
return default;
}, 1, "spin", false)).V;
DGB_124 = NewObj(7).Put("scoop", Fn((V _self4058, int _argc4059, V t_4065, V _a4062, V _a4063, V _a4064, V[] _rest4060) => {
MC[] _mc4070 = _mc;
IC[] _ic4067 = _ic;
V B_4066 = default;
if (_self4058.IsNullish) _self4058 = GlobalV;
B_4066 = GetC(t_4065, "B", ref _ic4067[969]);
{
double i_4068 = 0;
i_4068 = 0D;
while (true) {
if (!((i_4068 < 3D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_4065, "to", ref _mc4070[939], ((V)(240D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-5D))), ((V)(9D))), Lit(ref _sh[836], _ln[836], ((V)(14D)), ((V)(0.4)), ((V)(2D)), ((V)(0.6)), ((V)(0.8)))), ((V)("i"))), "to", ref _mc4070[940], ((V)(260D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(6D)), ((V)(2D))), Lit(ref _sh[835], _ln[835], ((V)(26D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.7)))), ((V)("o"))), "fx", ref _mc4070[941], ((V)("sand")), ((V)("pawR")), ((V)(4D))), "wait", ref _mc4070[942], ((V)(100D)));
i_4068++;
}
}
return InvokeC(t_4065, "back", ref _mc4070[943], ((V)(300D)));
return default;
}, 1, "scoop", false)).Put("pile", Fn((V _self4071, int _argc4072, V t_4078, V _a4075, V _a4076, V _a4077, V[] _rest4073) => {
MC[] _mc4081 = _mc;
IC[] _ic4080 = _ic;
V B_4079 = default;
if (_self4071.IsNullish) _self4071 = GlobalV;
B_4079 = GetC(t_4078, "B", ref _ic4080[970]);
InvokeC(Invoke(InvokeC(t_4078, "to", ref _mc4081[944], ((V)(300D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(8D)), ((V)(7D))), Lit(ref _sh[839], _ln[839], ((V)(18D)), ((V)(18D)), ((V)(0.8)))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[837], _ln[837], ((V)(10D)), ((V)(10D)), Add(GetC(B_4079, "sq", ref _ic4080[971]), ((V)(0.02)))), Lit(ref _sh[838], _ln[838], ((V)(6D)), ((V)(6D)), GetC(B_4079, "sq", ref _ic4080[972])), ((V)("o"))), "fx", ref _mc4081[945], ((V)("sand")), ((V)("pawL")), ((V)(3D)));
return InvokeC(t_4078, "back", ref _mc4081[946], ((V)(320D)));
return default;
}, 1, "pile", false)).Put("bucket", Fn((V _self4082, int _argc4083, V t_4089, V X_4090, V rec_4091, V _a4088, V[] _rest4084) => {
MC[] _mc4098 = _mc;
IC[] _ic4097 = _ic;
V B_4092 = default;
V g_4093 = default;
V s_4094 = default;
V l_4095 = default;
V e_4096 = default;
if (_self4082.IsNullish) _self4082 = GlobalV;
B_4092 = GetC(t_4089, "B", ref _ic4097[973]);
InvokeC(t_4089, "to", ref _mc4098[947], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-9D))), ((V)(7D))), Lit(ref _sh[840], _ln[840], ((V)(20D)), ((V)(0.7)), ((V)(0.7)), ((V)(2D)))), ((V)("io")));
g_4093 = GetC(t_4089, "t", ref _ic4097[974]);
InvokeC(t_4089, "to", ref _mc4098[948], ((V)(360D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-4D)))), Lit(ref _sh[841], _ln[841], ((V)(44D)), ((V)(0D)), ((V)(0.4)), ((V)(0D)))), ((V)("io")));
InvokeC(t_4089, "to", ref _mc4098[949], ((V)(260D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(6D)), ((V)(5D))), Lit(ref _sh[842], _ln[842], ((V)(22D)), Add(GetC(B_4092, "sq", ref _ic4097[975]), ((V)(0.04))))), ((V)("i")));
s_4094 = GetC(t_4089, "t", ref _ic4097[976]);
InvokeC(InvokeC(t_4089, "fx", ref _mc4098[950], ((V)("sand")), ((V)("pawR")), ((V)(5D))), "wait", ref _mc4098[951], ((V)(300D)));
InvokeC(t_4089, "to", ref _mc4098[952], ((V)(320D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-6D)))), Lit(ref _sh[843], _ln[843], ((V)(48D)), ((V)(0.6)), ((V)(0.3)), GetC(B_4092, "sq", ref _ic4097[977]))), ((V)("o")));
l_4095 = GetC(t_4089, "t", ref _ic4097[978]);
InvokeC(InvokeC(t_4089, "to", ref _mc4098[953], ((V)(200D)), Lit(ref _sh[845], _ln[845], ((V)(0.6)), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(0D))), ((V)("o"))), "to", ref _mc4098[954], ((V)(380D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-9D))), ((V)(7D))), Lit(ref _sh[844], _ln[844], ((V)(20D)), ((V)(0.7)))), ((V)("io")));
e_4096 = GetC(t_4089, "t", ref _ic4097[979]);
PushC(SetC(rec_4091, "bk", (GetC(rec_4091, "bk", ref _ic4097[980]) is var _t4099 && Truthy(_t4099) ? _t4099 : Arr()), ref _ic4097[981]), ref _mc4098[955], Arr(g_4093, s_4094, l_4095, e_4096));
return InvokeC(t_4089, "back", ref _mc4098[956], ((V)(380D)));
return default;
}, 3, "bucket", false)).Put("pat", Fn((V _self4100, int _argc4101, V t_4107, V _a4104, V _a4105, V _a4106, V[] _rest4102) => {
MC[] _mc4108 = _mc;
if (_self4100.IsNullish) _self4100 = GlobalV;
InvokeC(Invoke(InvokeC(t_4107, "to", ref _mc4108[957], ((V)(280D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(8D)), ((V)(2D))), Lit(ref _sh[848], _ln[848], ((V)(22D)), ((V)(22D)), ((V)(0.6)))), ((V)("io"))), "osc", ((V)(900D)), ((V)(5D)), Lit(ref _sh[846], _ln[846], ((V)(3D)), ((V)(3D))), Lit(ref _sh[847], _ln[847], ((V)(0D)), ((V)(0D))), ((V)("o"))), "fx", ref _mc4108[958], ((V)("sand")), ((V)("pawR")), ((V)(2D)));
return InvokeC(t_4107, "back", ref _mc4108[959], ((V)(300D)));
return default;
}, 1, "pat", false)).Put("flag", Fn((V _self4109, int _argc4110, V t_4116, V X_4117, V rec_4118, V _a4115, V[] _rest4111) => {
MC[] _mc4119 = _mc;
IC[] _ic4120 = _ic;
if (_self4109.IsNullish) _self4109 = GlobalV;
InvokeC(InvokeC(t_4116, "to", ref _mc4119[960], ((V)(340D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(5D)), ((V)((-6D)))), Lit(ref _sh[850], _ln[850], ((V)(40D)), ((V)(0.3)))), ((V)("io"))), "to", ref _mc4119[961], ((V)(200D)), Lit(ref _sh[849], _ln[849], ((V)((-2D)))), ((V)("i")));
PushC(SetC(rec_4118, "flag", (GetC(rec_4118, "flag", ref _ic4120[983]) is var _t4121 && Truthy(_t4121) ? _t4121 : Arr()), ref _ic4120[984]), ref _mc4119[962], GetC(t_4116, "t", ref _ic4120[982]));
InvokeC(t_4116, "to", ref _mc4119[963], ((V)(260D)), Call(o_10, V.Undef, Lit(ref _sh[851], _ln[851], ((V)((-7D))), ((V)(60D)), ((V)(1D)), ((V)(1D)), ((V)(0.4))), GetC(X_4117, "cheer", ref _ic4120[985])), ((V)("o")));
if (Truthy(GetC(X_4117, "cheerFx", ref _ic4120[986]))) {
InvokeSpread(t_4116, "fx", new ArrBuilder().Spread(GetC(X_4117, "cheerFx", ref _ic4120[987])).V);
} else {
InvokeC(t_4116, "fx", ref _mc4119[964], ((V)("spark")), ((V)("head")), ((V)(3D)));
}
InvokeC(t_4116, "wait", ref _mc4119[965], ((V)(500D)));
return InvokeC(t_4116, "back", ref _mc4119[966], ((V)(400D)));
return default;
}, 3, "flag", false)).Put("admire", Fn((V _self4122, int _argc4123, V t_4129, V _a4126, V _a4127, V _a4128, V[] _rest4124) => {
MC[] _mc4132 = _mc;
IC[] _ic4131 = _ic;
V B_4130 = default;
if (_self4122.IsNullish) _self4122 = GlobalV;
B_4130 = GetC(t_4129, "B", ref _ic4131[988]);
InvokeC(InvokeC(InvokeC(t_4129, "to", ref _mc4132[967], ((V)(400D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(10D)), ((V)((-6D)))), Lit(ref _sh[852], _ln[852], ((V)(28D)), ((V)(28D)), Add(GetC(B_4130, "pitch", ref _ic4131[989]), ((V)(0.14))), ((V)(0.2)), ((V)(1D)), ((V)(0.6)), ((V)(0.4)), ((V)(6D)))), ((V)("io"))), "fx", ref _mc4132[968], ((V)("heart")), ((V)("head"))), "wait", ref _mc4132[969], ((V)(900D)));
return InvokeC(t_4129, "back", ref _mc4132[970], ((V)(420D)));
return default;
}, 1, "admire", false)).Put("crumble", Fn((V _self4133, int _argc4134, V t_4140, V X_4141, V rec_4142, V _a4139, V[] _rest4135) => {
MC[] _mc4146 = _mc;
IC[] _ic4144 = _ic;
V B_4143 = default;
if (_self4133.IsNullish) _self4133 = GlobalV;
B_4143 = GetC(t_4140, "B", ref _ic4144[990]);
PushC(SetC(rec_4142, "cr", (GetC(rec_4142, "cr", ref _ic4144[992]) is var _t4145 && Truthy(_t4145) ? _t4145 : Arr()), ref _ic4144[993]), ref _mc4146[971], GetC(t_4140, "t", ref _ic4144[991]));
Invoke(InvokeC(InvokeC(InvokeC(t_4140, "to", ref _mc4146[972], ((V)(200D)), Lit(ref _sh[856], _ln[856], ((V)(1D)), ((V)(0.55)), ((V)(0.5)), ((V)((ToNum(GetC(B_4143, "pitch", ref _ic4144[996])) - 0.08))), ((V)((-0.6))), ((V)(0.4))), ((V)("o"))), "wait", ref _mc4146[973], ((V)(700D))), "to", ref _mc4146[974], ((V)(240D)), Lit(ref _sh[855], _ln[855], ((V)(0D)), ((V)(0.8)), ((V)(1D)), ((V)(1D)), ((V)(0.4)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "osc", ((V)(900D)), ((V)(4D)), Lit(ref _sh[853], _ln[853], Add(GetC(B_4143, "sq", ref _ic4144[994]), ((V)(0.03)))), Lit(ref _sh[854], _ln[854], GetC(B_4143, "sq", ref _ic4144[995])), ((V)("o")));
return InvokeC(t_4140, "back", ref _mc4146[975], ((V)(420D)));
return default;
}, 3, "crumble", false)).V;
SAND_125 = ((V)("#e6c682"));
SANDK_126 = ((V)("#b8954e"));
SANDL_127 = ((V)("#f5e0b0"));
PAIL_128 = ((V)("<path d=\"M-3-2.6H3L2.3 3H-2.3Z\" fill=\"#5ab4f0\" stroke=\"#2e86c8\" stroke-width=\"0.4\"/><path d=\"M-3-2.6H3V-1.6H-3Z\" fill=\"#ffd24a\" stroke=\"#d9a22a\" stroke-width=\"0.3\"/><path d=\"M-2.6-2.6Q0-6 2.6-2.6\" stroke=\"#2e86c8\" stroke-width=\"0.4\" fill=\"none\"/>"));
SPADE_129 = ((V)("<path d=\"M-0.45 0H0.45V7H-0.45Z\" fill=\"#ffd24a\" stroke=\"#d9a22a\" stroke-width=\"0.25\"/><path d=\"M-2 7H2V9.6Q0 12-2 9.6Z\" fill=\"#e8483c\" stroke=\"#b8302a\" stroke-width=\"0.35\"/>"));
BLC_131 = Arr(((V)("#ff6f6f")), ((V)("#ffcc3a")), ((V)("#5ab4f0")), ((V)("#7cc35a")), ((V)("#b98ae8")));
BLL_132 = ((V)("ABCDE"));
BLK_133 = Fn((V _arrowThis4154, int _argc4147, V i_4153, V _a4150, V _a4151, V _a4152, V[] _rest4148) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-2.8\" y=\"-2.8\" width=\"5.6\" height=\"5.6\" rx=\"0.9\" fill=\"").V(GetK(BLC_131, i_4153)).S("\" stroke=\"").V(Call(shade_42, V.Undef, GetK(BLC_131, i_4153), ((V)(0.7)))).S("\" stroke-width=\"0.4\"/><path d=\"M-2.2-2.2H2.2\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.5\" stroke-linecap=\"round\"/><text x=\"0\" y=\"1.6\" text-anchor=\"middle\" font-family=\"Fredoka,sans-serif\" font-weight=\"700\" font-size=\"4.3\" fill=\"#ffffff\" stroke=\"").V(Call(shade_42, V.Undef, GetK(BLC_131, i_4153), ((V)(0.6)))).S("\" stroke-width=\"0.45\" paint-order=\"stroke\">").V(GetK(BLL_132, i_4153)).S("</text>").End()));
}, 1, "", true);
BLB_134 = NewObj(5).Put("stack", Fn((V _self4155, int _argc4156, V t_4162, V X_4163, V rec_4164, V _a4161, V[] _rest4157) => {
MC[] _mc4169 = _mc;
IC[] _ic4167 = _ic;
double n_4165 = 0;
double top_4166 = 0;
if (_self4155.IsNullish) _self4155 = GlobalV;
n_4165 = (ToNum(SetC(rec_4164, "n", Add((GetC(rec_4164, "n", ref _ic4167[997]) is var _t4168 && Truthy(_t4168) ? _t4168 : ((V)(0D))), ((V)(1D))), ref _ic4167[998])) - 1D);
top_4166 = (4D + (n_4165 * 8.1));
InvokeC(t_4162, "to", ref _mc4169[976], ((V)(320D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-6D))), ((V)(8D))), Lit(ref _sh[857], _ln[857], ((V)(22D)), ((V)(0.5)), ((V)(0.6)), ((V)(0.8)))), ((V)("io")));
PushC(SetC(rec_4164, "pick", (GetC(rec_4164, "pick", ref _ic4167[1000]) is var _t4170 && Truthy(_t4170) ? _t4170 : Arr()), ref _ic4167[1001]), ref _mc4169[977], GetC(t_4162, "t", ref _ic4167[999]));
Invoke(InvokeC(t_4162, "to", ref _mc4169[978], ((V)(420D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-14D))), ((V)((-top_4166)))), Lit(ref _sh[860], _ln[860], ((V)(H726((34D + (n_4165 * 19D)), 34D, 118D))), ((V)(0D)), ((V)(((-0.2) - (n_4165 * 0.12)))))), ((V)("io"))), "osc", ((V)(300D)), ((V)(2D)), Lit(ref _sh[858], _ln[858], ((V)(((-top_4166) - 0.6)))), Lit(ref _sh[859], _ln[859], ((V)((-top_4166)))), ((V)("l")));
PushC(SetC(rec_4164, "place", (GetC(rec_4164, "place", ref _ic4167[1003]) is var _t4171 && Truthy(_t4171) ? _t4171 : Arr()), ref _ic4167[1004]), ref _mc4169[979], GetC(t_4162, "t", ref _ic4167[1002]));
InvokeC(t_4162, "to", ref _mc4169[980], ((V)(200D)), Lit(ref _sh[861], _ln[861], ((V)(0.4)), ((V)(1D))), ((V)("o")));
return InvokeC(t_4162, "back", ref _mc4169[981], ((V)(380D)));
return default;
}, 3, "stack", false)).Put("wobble", Fn((V _self4172, int _argc4173, V t_4179, V X_4180, V rec_4181, V _a4178, V[] _rest4174) => {
MC[] _mc4184 = _mc;
IC[] _ic4182 = _ic;
if (_self4172.IsNullish) _self4172 = GlobalV;
PushC(SetC(rec_4181, "wob", (GetC(rec_4181, "wob", ref _ic4182[1006]) is var _t4183 && Truthy(_t4183) ? _t4183 : Arr()), ref _ic4182[1007]), ref _mc4184[982], GetC(t_4179, "t", ref _ic4182[1005]));
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_4179, "to", ref _mc4184[983], ((V)(200D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(10D)), ((V)((-9D)))), Lit(ref _sh[866], _ln[866], ((V)(34D)), ((V)(34D)), ((V)(1D)), ((V)(0.45)), ((V)(0.5)), ((V)((-0.8))))), ((V)("o"))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[864], _ln[864], ((V)(2D))), Lit(ref _sh[865], _ln[865], ((V)((-2D)))), ((V)("s"))), "fx", ref _mc4184[984], ((V)("sweat")), ((V)("head"))), "to", ref _mc4184[985], ((V)(400D)), Lit(ref _sh[863], _ln[863], ((V)(0.3)), ((V)(0.1)), ((V)(0D)))), "to", ref _mc4184[986], ((V)(200D)), Lit(ref _sh[862], _ln[862], ((V)(0.5)), ((V)(1D)), ((V)(0.6))), ((V)("o")));
return InvokeC(t_4179, "back", ref _mc4184[987], ((V)(380D)));
return default;
}, 3, "wobble", false)).Put("topple", Fn((V _self4185, int _argc4186, V t_4192, V X_4193, V rec_4194, V _a4191, V[] _rest4187) => {
MC[] _mc4198 = _mc;
IC[] _ic4196 = _ic;
V B_4195 = default;
if (_self4185.IsNullish) _self4185 = GlobalV;
B_4195 = GetC(t_4192, "B", ref _ic4196[1008]);
PushC(SetC(rec_4194, "top", (GetC(rec_4194, "top", ref _ic4196[1010]) is var _t4197 && Truthy(_t4197) ? _t4197 : Arr()), ref _ic4196[1011]), ref _mc4198[988], GetC(t_4192, "t", ref _ic4196[1009]));
InvokeC(InvokeC(InvokeC(t_4192, "wait", ref _mc4198[989], ((V)(250D))), "to", ref _mc4198[990], ((V)(220D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(10D)), ((V)((-13D)))), Lit(ref _sh[867], _ln[867], ((V)(40D)), ((V)(40D)), ((V)(1D)), ((V)(0.6)), ((V)(0.5)), Add(GetC(B_4195, "pitch", ref _ic4196[1012]), ((V)(0.1))))), ((V)("o"))), "wait", ref _mc4198[991], ((V)(700D)));
return InvokeC(t_4192, "back", ref _mc4198[992], ((V)(400D)));
return default;
}, 3, "topple", false)).Put("giggle", Fn((V _self4199, int _argc4200, V t_4206, V _a4203, V _a4204, V _a4205, V[] _rest4201) => {
MC[] _mc4207 = _mc;
if (_self4199.IsNullish) _self4199 = GlobalV;
InvokeC(BEAT_16, "giggle", ref _mc4207[993], t_4206, ((V)((-1D))));
return t_4206;
return default;
}, 1, "giggle", false)).Put("tidy", Fn((V _self4208, int _argc4209, V t_4215, V X_4216, V rec_4217, V _a4214, V[] _rest4210) => {
MC[] _mc4221 = _mc;
IC[] _ic4219 = _ic;
V B_4218 = default;
if (_self4208.IsNullish) _self4208 = GlobalV;
B_4218 = GetC(t_4215, "B", ref _ic4219[1013]);
PushC(SetC(rec_4217, "tidy", (GetC(rec_4217, "tidy", ref _ic4219[1015]) is var _t4220 && Truthy(_t4220) ? _t4220 : Arr()), ref _ic4219[1016]), ref _mc4221[994], GetC(t_4215, "t", ref _ic4219[1014]));
Invoke(InvokeC(t_4215, "to", ref _mc4221[995], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-12D))), ((V)(8D))), Lit(ref _sh[870], _ln[870], ((V)(22D)), ((V)(0.6)), ((V)(0.8)), ((V)(0.7)))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[868], _ln[868], Add(GetC(B_4218, "hRx", ref _ic4219[1017]), ((V)(4D)))), Lit(ref _sh[869], _ln[869], ((V)((ToNum(GetC(B_4218, "hRx", ref _ic4219[1018])) - 1D)))), ((V)("s")));
SetC(rec_4217, "tidyE", GetC(t_4215, "t", ref _ic4219[1019]), ref _ic4219[1020]);
InvokeC(t_4215, "to", ref _mc4221[996], ((V)(200D)), Lit(ref _sh[871], _ln[871], ((V)(1D)), ((V)(0.5))));
return InvokeC(t_4215, "back", ref _mc4221[997], ((V)(380D)));
return default;
}, 3, "tidy", false)).V;
CAN_136 = ((V)("<path d=\"M-1.2 0H6.8L6.2 6.4Q2.8 7.4-0.6 6.4Z\" fill=\"#7cc35a\" stroke=\"#4f8f3a\" stroke-width=\"0.45\"/><path d=\"M0 0Q2.8-3.6 5.6 0\" stroke=\"#4f8f3a\" stroke-width=\"0.7\" fill=\"none\"/><path d=\"M6.6 2.2L11.6-1.2L12.2-0.2L7 3.6Z\" fill=\"#7cc35a\" stroke=\"#4f8f3a\" stroke-width=\"0.4\"/><ellipse cx=\"12.1\" cy=\"-0.9\" rx=\"0.9\" ry=\"1.4\" transform=\"rotate(-35 12.1 -0.9)\" fill=\"#a8d88a\" stroke=\"#4f8f3a\" stroke-width=\"0.35\"/><path d=\"M0.4 1.4H5.8\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.4\"/>"));
RSB_138 = NewObj(6).Put("hold", Fn((V _self4222, int _argc4223, V t_4229, V _a4226, V _a4227, V _a4228, V[] _rest4224) => {
MC[] _mc4232 = _mc;
IC[] _ic4231 = _ic;
V B_4230 = default;
if (_self4222.IsNullish) _self4222 = GlobalV;
B_4230 = GetC(t_4229, "B", ref _ic4231[1021]);
Invoke(InvokeC(t_4229, "to", ref _mc4232[998], ((V)(300D)), Lit(ref _sh[874], _ln[874], ((V)(0.8)), ((V)(0.2)), ((V)(0.3)), ((V)(0.8))), ((V)("io"))), "osc", ((V)(1800D)), ((V)(3D)), Lit(ref _sh[872], _ln[872], ((V)((ToNum(GetC(B_4230, "hRy", ref _ic4231[1022])) - 0.8))), ((V)(2D))), Lit(ref _sh[873], _ln[873], Add(GetC(B_4230, "hRy", ref _ic4231[1023]), ((V)(0.4))), ((V)((-2D)))), ((V)("s")));
return InvokeC(t_4229, "back", ref _mc4232[999], ((V)(300D)));
return default;
}, 1, "hold", false)).Put("turn", Fn((V _self4233, int _argc4234, V t_4240, V _a4237, V _a4238, V _a4239, V[] _rest4235) => {
MC[] _mc4243 = _mc;
IC[] _ic4242 = _ic;
V B_4241 = default;
if (_self4233.IsNullish) _self4233 = GlobalV;
B_4241 = GetC(t_4240, "B", ref _ic4242[1024]);
Invoke(InvokeC(t_4240, "to", ref _mc4243[1000], ((V)(200D)), Lit(ref _sh[877], _ln[877], ((V)(0.3)), ((V)(1D)))), "osc", ((V)(1400D)), ((V)(4D)), Lit(ref _sh[875], _ln[875], ((V)((ToNum(GetC(B_4241, "hRx", ref _ic4242[1025])) - 1.2))), ((V)(1D))), Lit(ref _sh[876], _ln[876], Add(GetC(B_4241, "hRx", ref _ic4242[1026]), ((V)(0.6))), ((V)((-1D)))), ((V)("s")));
return InvokeC(t_4240, "back", ref _mc4243[1001], ((V)(300D)));
return default;
}, 1, "turn", false)).Put("fire", Fn((V _self4244, int _argc4245, V t_4251, V _a4248, V _a4249, V _a4250, V[] _rest4246) => {
MC[] _mc4254 = _mc;
IC[] _ic4253 = _ic;
V B_4252 = default;
if (_self4244.IsNullish) _self4244 = GlobalV;
B_4252 = GetC(t_4251, "B", ref _ic4253[1027]);
InvokeC(InvokeC(Invoke(InvokeC(t_4251, "to", ref _mc4254[1002], ((V)(160D)), Lit(ref _sh[881], _ln[881], ((V)(74D)), ((V)((ToNum(GetC(B_4252, "hRy", ref _ic4253[1028])) - 5D))), ((V)(1D)), ((V)(0.6)), ((V)(0.5)), ((V)((-0.8))), ((V)((ToNum(GetC(B_4252, "sq", ref _ic4253[1029])) - 0.04)))), ((V)("o"))), "osc", ((V)(600D)), ((V)(4D)), Lit(ref _sh[879], _ln[879], ((V)(0.6))), Lit(ref _sh[880], _ln[880], ((V)((-0.6)))), ((V)("l"))), "to", ref _mc4254[1003], ((V)(100D)), Lit(ref _sh[878], _ln[878], ((V)(0D)))), "wait", ref _mc4254[1004], ((V)(200D)));
return t_4251;
return default;
}, 1, "fire", false)).Put("blow", Fn((V _self4255, int _argc4256, V t_4262, V _a4259, V _a4260, V _a4261, V[] _rest4257) => {
MC[] _mc4263 = _mc;
if (_self4255.IsNullish) _self4255 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_4262, "to", ref _mc4263[1005], ((V)(260D)), Lit(ref _sh[886], _ln[886], ((V)(0.9)), ((V)(0D)), ((V)(0.8)))), "to", ref _mc4263[1006], ((V)(160D)), Lit(ref _sh[885], _ln[885], ((V)(0D)), ((V)(0.4)), ((V)(0.45))), ((V)("o"))), "fx", ref _mc4263[1007], ((V)("gust")), ((V)("mouth"))), "to", ref _mc4263[1008], ((V)(200D)), Lit(ref _sh[884], _ln[884], ((V)(0.8)), ((V)(0D)))), "to", ref _mc4263[1009], ((V)(160D)), Lit(ref _sh[883], _ln[883], ((V)(0D)), ((V)(0.4))), ((V)("o"))), "fx", ref _mc4263[1010], ((V)("gust")), ((V)("mouth"))), "wait", ref _mc4263[1011], ((V)(300D))), "to", ref _mc4263[1012], ((V)(240D)), Lit(ref _sh[882], _ln[882], ((V)(0.6)), ((V)(1D)), ((V)(1D)), ((V)(0.2)), ((V)(0D))), ((V)("o"))), "fx", ref _mc4263[1013], ((V)("sweat")), ((V)("head"))), "wait", ref _mc4263[1014], ((V)(300D)));
return InvokeC(t_4262, "back", ref _mc4263[1015], ((V)(420D)));
return default;
}, 1, "blow", false)).Put("eat", Fn((V _self4264, int _argc4265, V t_4271, V X_4272, V _a4269, V _a4270, V[] _rest4266) => {
MC[] _mc4276 = _mc;
IC[] _ic4274 = _ic;
V B_4273 = default;
if (_self4264.IsNullish) _self4264 = GlobalV;
B_4273 = GetC(t_4271, "B", ref _ic4274[1030]);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_4271, "to", ref _mc4276[1016], ((V)(420D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-13D)))), Lit(ref _sh[891], _ln[891], ((V)(36D)), Add((GetC(B_4273, "pitch", ref _ic4274[1032]) is var _t4275 && Truthy(_t4275) ? _t4275 : ((V)(0D))), ((V)(0.02))), ((V)(0D)), ((V)(0D)), ((V)(0.4)))), ((V)("io"))), "to", ref _mc4276[1017], ((V)(160D)), Lit(ref _sh[890], _ln[890], ((V)(0D)), ((V)(0.6))), ((V)("o"))), "osc", ((V)(900D)), ((V)(5D)), Lit(ref _sh[888], _ln[888], ((V)(0.6)), ((V)(0.1))), Lit(ref _sh[889], _ln[889], ((V)(0.2)), ((V)(0D))), ((V)("l"))), "to", ref _mc4276[1018], ((V)(260D)), Call(o_10, V.Undef, Lit(ref _sh[887], _ln[887], ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(0D))), GetC(X_4272, "cheer", ref _ic4274[1031])), ((V)("o"))), "fx", ref _mc4276[1019], ((V)("heart")), ((V)("head"))), "wait", ref _mc4276[1020], ((V)(300D)));
return InvokeC(t_4271, "back", ref _mc4276[1021], ((V)(420D)));
return default;
}, 2, "eat", false)).Put("new", Fn((V _self4277, int _argc4278, V t_4284, V _a4281, V _a4282, V _a4283, V[] _rest4279) => {
MC[] _mc4285 = _mc;
if (_self4277.IsNullish) _self4277 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_4284, "to", ref _mc4285[1022], ((V)(360D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), ((V)((-10D))), ((V)((-3D)))), Lit(ref _sh[894], _ln[894], ((V)(54D)), ((V)(0.6)))), ((V)("io"))), "wait", ref _mc4285[1023], ((V)(200D))), "to", ref _mc4285[1024], ((V)(160D)), Lit(ref _sh[893], _ln[893], ((V)(0.4))), ((V)("o"))), "to", ref _mc4285[1025], ((V)(300D)), Lit(ref _sh[892], _ln[892], ((V)(0D))));
return InvokeC(t_4284, "back", ref _mc4285[1026], ((V)(380D)));
return default;
}, 1, "new", false)).V;
BB_140 = NewObj(0).V;
Call(build_36, V.Undef, V.Null, NewObj(0).V);
Call(bedBuild_55, V.Undef, V.Null, NewObj(0).V);
Call(waterBuild_74, V.Undef, V.Null, NewObj(0).V);
Call(playBuild_94, V.Undef, V.Null, NewObj(0).V);
Call(bBuild_141, V.Undef, V.Null, NewObj(0).V);
SetC(R_8, "HOUSE", NewObj(49).Put("TL", TL_11).Put("BEAT", BEAT_16).Put("ZB", ZB_48).Put("TB", TB_62).Put("SB0", SB0_63).Put("WB0", WB0_64).Put("PB", PB_78).Put("RB", RB_79).Put("CB", CB_84).Put("build", build_36).Put("bedBuild", bedBuild_55).Put("waterBuild", waterBuild_74).Put("playBuild", playBuild_94).Put("bBuild", bBuild_141).Put("hand", hand_12).Put("both", both_13).Put("SIDE", SIDE_14).Put("SIT0", SIT0_17).Put("LNG0", LNG0_18).Put("LIE0", LIE0_40).Put("CURL0", CURL0_41).Put("PROF", PROF_35).Put("BED", BED_54).Put("WAT", WAT_73).Put("PLY", PLY_93).Put("BB", BB_140).Put("ICON", ICON_45).Put("o", o_10).Put("sitdown", sitdown_20).Put("standup", standup_23).Put("enterMove", enterMove_21).Put("exitMove", exitMove_22).Put("bHold", bHold_101).Put("gnd", gnd_96).Put("rside", rside_97).Put("G", G_100).Put("facing", facing_87).Put("win", win_88).Put("ss", ss_25).Put("cl", cl_39).Put("r2", r2_38).Put("shade", shade_42).Put("ci", ci_43).Put("pa", pa_44).Put("lerp", lerp_99).Put("okp", okp_95).Put("LAP", LAP_27).Put("TWO", TWO_26).Put("BATH0", BATH0_56).V, ref _ic2411[1033]);
if (Truthy(GetC(GV("window", ref _ic2411[1034]), "SquishLazy", ref _ic2411[1035]))) {
InvokeC(GetC(GV("window", ref _ic2411[1037]), "SquishLazy", ref _ic2411[1038]), "house", ref _mc2804[1027], GetC(R_8, "HOUSE", ref _ic2411[1036]));
}
if (Truthy(GetC(GV("window", ref _ic2411[1039]), "HouseCreatures", ref _ic2411[1040]))) {
InvokeC(GetC(GV("window", ref _ic2411[1042]), "HouseCreatures", ref _ic2411[1043]), "forEach", ref _mc2804[1028], Fn((V _arrowThis4293, int _argc4286, V f_4292, V _a4289, V _a4290, V _a4291, V[] _rest4287) => {
IC[] _ic4294 = _ic;
return Call(f_4292, V.Undef, GetC(R_8, "HOUSE", ref _ic4294[1041]));
}, 1, "", true));
}
SetC(GV("window", ref _ic2411[1045]), "HouseCreatures", Lit(ref _sh[895], _ln[895], Fn((V _arrowThis4302, int _argc4295, V f_4301, V _a4298, V _a4299, V _a4300, V[] _rest4296) => {
IC[] _ic4303 = _ic;
return Call(f_4301, V.Undef, GetC(R_8, "HOUSE", ref _ic4303[1044]));
}, 1, "push", true)), ref _ic2411[1046]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
