// reno-plus11.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus11_js
    {
        static System.Text.RegularExpressions.Regex RX0;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("d=\"([^\"]+)\"", "");
_ic = NewIC(124);
_mc = NewMC(192);
_sh = new Shape[245];
_ln = new string[][] {
new string[] { "wood", "marb", "qz", "fab" },
new string[] { "n", "O", "U", "W" },
new string[] { "n", "O", "U", "W" },
new string[] { "n", "O", "U", "W" },
new string[] { "n", "O", "U", "W" },
new string[] { "t", "g", "e" },
new string[] { "t", "g", "e" },
new string[] { "back", "front" },
new string[] { "chrome", "gloss" },
new string[] { "play", "playL", "stopL", "playS", "idleS", "live", "note" },
new string[] { "play", "playL", "stopL", "playS", "idleS", "live", "note" },
new string[] { "x", "z" },
new string[] { "w", "d", "mount", "elev", "act", "use" },
new string[] { "scr", "r", "emit", "noOut", "op" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "olw" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "dec", "olc", "olw", "edge" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "mat", "ol" },
new string[] { "f", "t", "r" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "mat", "dec", "olw", "olo" },
new string[] { "t" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "gl", "dec", "olw" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "olw" },
new string[] { "mat", "olw" },
new string[] { "c", "w", "h", "d", "r", "col", "olw" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "dec", "olc", "olw" },
new string[] { "q", "s" },
new string[] { "q", "s" },
new string[] { "mat", "ol" },
new string[] { "q", "s" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "dec", "olc", "olw", "edge" },
new string[] { "q", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "r2", "mat", "olw", "cap" },
new string[] { "mat", "olw" },
new string[] { "sg", "s" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "olw" },
new string[] { "f", "b", "r", "l" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "dec", "olw" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "olw" },
new string[] { "mat", "olw" },
new string[] { "q", "s" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "olw" },
new string[] { "f", "b", "r", "l" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "dec", "olw" },
new string[] { "f", "b" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "dec", "olw" },
new string[] { "mat", "olw" },
new string[] { "r2", "mat", "ol" },
new string[] { "q", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "f", "b" },
new string[] { "f", "b" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "gl", "dec", "hole", "olw" },
new string[] { "t", "tint" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "op", "olw", "noCap" },
new string[] { "r2", "mat", "op", "olw", "noCap" },
new string[] { "mat", "op", "noCap", "olw" },
new string[] { "mat", "olw" },
new string[] { "r2", "mat", "olw" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "olw" },
new string[] { "f" },
new string[] { "r" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "hole", "dec", "olw" },
new string[] { "i", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "c", "w", "h", "d", "r", "col", "olw" },
new string[] { "mat", "olw" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "olw" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "dec", "olw" },
new string[] { "f", "r", "l", "t" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "mat", "dec", "olc", "olw", "edge" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "cap", "olw" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "dec", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "pat", "olw" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "olw" },
new string[] { "f", "r", "l" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "dec", "olc", "olw", "edge" },
new string[] { "t" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "gl", "dec", "olc", "olw" },
new string[] { "q", "s" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "dec", "olc", "olw" },
new string[] { "q", "s" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "dec", "olc", "olw" },
new string[] { "q", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "mat", "olw" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "olw" },
new string[] { "op", "mat", "noCap", "olc", "olw", "olo" },
new string[] { "op", "mat", "noCap", "ol" },
new string[] { "mat", "olw" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "olw" },
new string[] { "f", "r", "l" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "dec", "olc", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "edge", "olc", "olw" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "olw" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "dec", "olw" },
new string[] { "q", "s" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "dec", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "q", "s" },
new string[] { "t" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "hole", "olw" },
new string[] { "q", "s" },
new string[] { "r2", "mat", "pat", "olw" },
new string[] { "q", "s" },
new string[] { "op", "mat", "olw" },
new string[] { "q", "s" },
new string[] { "q", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "f", "b" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "mat", "gl", "hole", "olw" },
new string[] { "t", "tint", "g" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "r2", "mat", "noCap", "olw" },
new string[] { "mat", "olw" },
new string[] { "op", "mat", "olw" },
new string[] { "op", "mat", "ol" },
new string[] { "r2", "mat", "olw", "capCol" },
new string[] { "r2", "op", "mat", "noCap", "olc", "olw", "olo" },
new string[] { "c", "w", "h", "d", "r", "col", "olw" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "olw" },
new string[] { "q", "s" },
new string[] { "q", "s" },
new string[] { "mat", "op", "olw" },
new string[] { "r2", "mat", "op", "noCap", "olw" },
new string[] { "mat", "olw" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "hole", "olw" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "olw" },
new string[] { "i", "s" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "edge", "olc", "olw" },
new string[] { "mat", "olw" },
new string[] { "r2", "mat", "noCap", "olw" },
new string[] { "mat", "olw" },
new string[] { "q", "s" },
new string[] { "q", "s" },
new string[] { "q", "s" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "olw", "olc" },
new string[] { "c", "w", "h", "d", "r", "col", "op", "gl", "edge", "olc", "olw", "olo" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "olw" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "olw" },
new string[] { "mat", "olw" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "dec", "olw" },
new string[] { "t" },
new string[] { "c", "w", "h", "d", "r", "col", "olw", "dec" },
new string[] { "q", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "op", "mat", "noCap", "ol" },
new string[] { "op", "mat", "noCap", "olc", "olw", "olo" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "r2", "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "r2", "mat", "pat", "olw" },
new string[] { "mat", "ol" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "dec", "olw", "olo" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "dec", "olw", "olo" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "dec", "olw", "olo" },
new string[] { "q", "s" },
new string[] { "r2", "mat", "pat", "olw" },
new string[] { "q", "s" },
new string[] { "mat", "olw" },
new string[] { "q", "s" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "q", "s" },
new string[] { "q", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "r2", "mat", "noCap", "olw", "olo" },
new string[] { "mat", "noCap", "ol", "f" },
new string[] { "mat", "olw", "cap" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "r2", "mat", "op", "olw", "capCol" },
new string[] { "op", "mat", "olw" },
new string[] { "i", "s" },
new string[] { "r2", "op", "mat", "noCap", "olc", "olw", "olo" },
new string[] { "once" },
new string[] { "defs", "front", "bb" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "sx" },
new string[] { "spec" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "sx" },
new string[] { "spec" },
new string[] { "spec", "live" },
new string[] { "spec" },
new string[] { "spec", "sx" },
new string[] { "MOV-042", "MOV-046", "MOV-050", "MOV-051", "MOV-054", "MOV-066", "MOV-070", "MOV-071", "MOV-074", "MOV-091", "MOV-094", "MOV-102" },
new string[] { "DEF11", "ext", "zsort", "loopF", "pane", "glassBox", "woof", "twt", "baffle", "heap", "chips", "planeE", "OPEN", "SHOW" }
};
Call(Named(boot_78 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic72 = _ic;
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V slab_11 = default;
V shade_12 = default;
V N_13 = default;
double PI_14 = 0;
V H_15 = default;
V PAT_16 = default;
V cam_17 = default;
V box3_18 = default;
V cyl3_19 = default;
V sph_20 = default;
V shadow_21 = default;
V tanF_22 = default;
V FR_23 = default;
V flip_24 = default;
V KV_25 = default;
V easeA_26 = default;
V mist_27 = default;
V vis_28 = default;
V yawA_29 = default;
V DEF10_30 = default;
V can3_31 = default;
V puffAt_32 = default;
V add_33 = default;
V sub_34 = default;
V mul_35 = default;
V dot_36 = default;
V rng_37 = default;
V isPlay_38 = default;
V an_39 = default;
V at_40 = default;
V SPL_41 = default;
V f1_42 = default;
V n4_43 = default;
V rep_44 = default;
V P2_45 = default;
V FONT_46 = default;
V pth_47 = default;
V hull_48 = default;
V DEF11_49 = default;
V ext_50 = default;
V zsort_51 = default;
V loopF_52 = default;
V slide_53 = default;
V pane_54 = default;
V FACES_55 = default;
V glassBox_56 = default;
V woof_57 = default;
V twt_58 = default;
V baffle_59 = default;
V byDepth_60 = default;
V heap_61 = default;
V CHIP_62 = default;
V chips_63 = default;
V planeE_64 = default;
V BST_65 = default;
V band_66 = default;
V OPEN_67 = default;
V SHOW_68 = default;
V cart11_69 = default;
V PUFF0_70 = default;
V edit10_71 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(GV("window", ref _ic72[0]), "RenoDraw", ref _ic72[1]);
X_9 = GetC(GV("window", ref _ic72[2]), "House3D", ref _ic72[3]);
if (!(Truthy((((((RD_8 is var _t73 && !Truthy(_t73) ? _t73 : GetC(RD_8, "PLUS10", ref _ic72[4])) is var _t74 && !Truthy(_t74) ? _t74 : GetC(RD_8, "H10", ref _ic72[5])) is var _t75 && !Truthy(_t75) ? _t75 : GetC(GetC(RD_8, "H10", ref _ic72[6]), "PAT", ref _ic72[7])) is var _t76 && !Truthy(_t76) ? _t76 : X_9) is var _t77 && !Truthy(_t77) ? _t77 : GetC(X_9, "K", ref _ic72[8]))))) {
Call(GV("setTimeout", ref _ic72[9]), V.Undef, boot_78.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS11", ref _ic72[10]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic72[11]);
{ V _t79 = K_10;
if (_t79.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t79));
{ V _t80 = Get(_t79, "slab");
slab_11 = _t80; }
{ V _t81 = Get(_t79, "shade");
shade_12 = _t81; } }
N_13 = GetC(RD_8, "N", ref _ic72[12]);
PI_14 = System.Math.PI;
H_15 = GetC(RD_8, "H10", ref _ic72[13]);
{ V _t82 = H_15;
if (_t82.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t82));
{ V _t83 = Get(_t82, "PAT");
PAT_16 = _t83; }
{ V _t84 = Get(_t82, "cam");
cam_17 = _t84; }
{ V _t85 = Get(_t82, "box3");
box3_18 = _t85; }
{ V _t86 = Get(_t82, "cyl3");
cyl3_19 = _t86; }
{ V _t87 = Get(_t82, "sph");
sph_20 = _t87; }
{ V _t88 = Get(_t82, "shadow");
shadow_21 = _t88; }
{ V _t89 = Get(_t82, "tanF");
tanF_22 = _t89; }
{ V _t90 = Get(_t82, "FR");
FR_23 = _t90; }
{ V _t91 = Get(_t82, "flip");
flip_24 = _t91; }
{ V _t92 = Get(_t82, "KV");
KV_25 = _t92; }
{ V _t93 = Get(_t82, "easeA");
easeA_26 = _t93; }
{ V _t94 = Get(_t82, "mist");
mist_27 = _t94; }
{ V _t95 = Get(_t82, "vis");
vis_28 = _t95; }
{ V _t96 = Get(_t82, "yawA");
yawA_29 = _t96; }
{ V _t97 = Get(_t82, "DEF10");
DEF10_30 = _t97; }
{ V _t98 = Get(_t82, "can3");
can3_31 = _t98; }
{ V _t99 = Get(_t82, "puffAt");
puffAt_32 = _t99; }
{ V _t100 = Get(_t82, "add");
add_33 = _t100; }
{ V _t101 = Get(_t82, "sub");
sub_34 = _t101; }
{ V _t102 = Get(_t82, "mul");
mul_35 = _t102; }
{ V _t103 = Get(_t82, "dot");
dot_36 = _t103; }
{ V _t104 = Get(_t82, "rng");
rng_37 = _t104; }
{ V _t105 = Get(_t82, "isPlay");
isPlay_38 = _t105; }
{ V _t106 = Get(_t82, "an");
an_39 = _t106; }
{ V _t107 = Get(_t82, "at");
at_40 = _t107; }
{ V _t108 = Get(_t82, "SPL");
SPL_41 = _t108; }
{ V _t109 = Get(_t82, "f1");
f1_42 = _t109; }
{ V _t110 = Get(_t82, "n4");
n4_43 = _t110; }
{ V _t111 = Get(_t82, "rep");
rep_44 = _t111; }
{ V _t112 = Get(_t82, "P2");
P2_45 = _t112; }
{ V _t113 = Get(_t82, "FONT");
FONT_46 = _t113; }
{ V _t114 = Get(_t82, "pth");
pth_47 = _t114; }
{ V _t115 = Get(_t82, "hull");
hull_48 = _t115; } }
Object_assign(PAT_16, Lit(ref _sh[0], _ln[0], ((V)("m11wood")), ((V)("m11marb")), ((V)("m11qz")), ((V)("m11fab"))));
DEF11_49 = ((V)(JsStrBuf.Begin().V(DEF10_30).S("<pattern id=\"m11wood\" width=\"46\" height=\"6.4\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 1.1C9 0.5 20 1.9 31 1S42 0.7 46 1.1\" stroke=\"#2a1404\" stroke-opacity=\"0.26\" stroke-width=\"0.35\" fill=\"none\"/><path d=\"M0 3.4C11 4.2 23 2.8 34 3.7S43 3.2 46 3.4\" stroke=\"#2a1404\" stroke-opacity=\"0.16\" stroke-width=\"0.7\" fill=\"none\"/><path d=\"M0 5.4C14 5 27 6 46 5.4\" stroke=\"#ffe2b8\" stroke-opacity=\"0.13\" stroke-width=\"0.3\" fill=\"none\"/></pattern>").S("<pattern id=\"m11marb\" width=\"64\" height=\"44\" patternUnits=\"userSpaceOnUse\"><path d=\"M-2 20C18 24 40 16 66 22\" stroke=\"#ddd7cc\" stroke-opacity=\"0.55\" stroke-width=\"2.6\" fill=\"none\"/><path d=\"M-2 8C10 10 16 4 26 9S44 18 52 12 62 8 66 10\" stroke=\"#8f897f\" stroke-opacity=\"0.4\" stroke-width=\"0.45\" fill=\"none\"/><path d=\"M4 30C14 26 22 34 34 29S50 36 66 31\" stroke=\"#a39c90\" stroke-opacity=\"0.32\" stroke-width=\"0.3\" fill=\"none\"/><path d=\"M26 9C28 16 24 22 30 29\" stroke=\"#a39c90\" stroke-opacity=\"0.26\" stroke-width=\"0.25\" fill=\"none\"/><path d=\"M8 40C20 38 30 43 44 40\" stroke=\"#c4a160\" stroke-opacity=\"0.34\" stroke-width=\"0.35\" fill=\"none\"/></pattern>").S("<pattern id=\"m11qz\" width=\"4\" height=\"4\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.8\" cy=\"1\" r=\"0.22\" fill=\"#4a4a4a\" fill-opacity=\"0.35\"/><circle cx=\"2.9\" cy=\"2.6\" r=\"0.16\" fill=\"#ffffff\" fill-opacity=\"0.75\"/><circle cx=\"1.9\" cy=\"3.4\" r=\"0.18\" fill=\"#7a7570\" fill-opacity=\"0.3\"/><circle cx=\"3.4\" cy=\"0.6\" r=\"0.12\" fill=\"#2a2a2a\" fill-opacity=\"0.3\"/></pattern>").S("<pattern id=\"m11fab\" width=\"0.9\" height=\"0.9\" patternUnits=\"userSpaceOnUse\"><rect width=\"0.45\" height=\"0.45\" fill=\"#ffffff\" fill-opacity=\"0.07\"/><rect x=\"0.45\" y=\"0.45\" width=\"0.45\" height=\"0.45\" fill=\"#000000\" fill-opacity=\"0.14\"/></pattern>").S("<pattern id=\"m11str\" width=\"2.2\" height=\"2\" patternUnits=\"userSpaceOnUse\"><rect width=\"1.1\" height=\"2\" fill=\"#d8283c\" fill-opacity=\"0.85\"/></pattern>").S("<pattern id=\"m11rib\" width=\"4\" height=\"1.6\" patternUnits=\"userSpaceOnUse\"><rect width=\"4\" height=\"0.6\" fill=\"#000000\" fill-opacity=\"0.22\"/><rect y=\"0.6\" width=\"4\" height=\"0.3\" fill=\"#ffffff\" fill-opacity=\"0.3\"/></pattern>").S("<filter id=\"m11b8\" x=\"-60%\" y=\"-60%\" width=\"220%\" height=\"220%\"><feGaussianBlur stdDeviation=\"8\"/></filter><filter id=\"m11b4\" x=\"-60%\" y=\"-60%\" width=\"220%\" height=\"220%\"><feGaussianBlur stdDeviation=\"4\"/></filter>").S("<linearGradient id=\"m11gl\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.3\"/><stop offset=\"0.28\" stop-color=\"#ffffff\" stop-opacity=\"0.03\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.15\"/><stop offset=\"0.56\" stop-color=\"#ffffff\" stop-opacity=\"0.02\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0.1\"/></linearGradient>").S("<radialGradient id=\"m11warm\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#ffd27a\" stop-opacity=\"0.9\"/><stop offset=\"0.5\" stop-color=\"#ffab3a\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#ff8a1a\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"m11cy\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#8ff6ff\" stop-opacity=\"0.85\"/><stop offset=\"0.5\" stop-color=\"#3fd0ff\" stop-opacity=\"0.28\"/><stop offset=\"1\" stop-color=\"#3fd0ff\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"wfc11\" cx=\"45%\" cy=\"40%\" r=\"62%\"><stop offset=\"0\" stop-color=\"#5c6066\"/><stop offset=\"0.7\" stop-color=\"#202125\"/><stop offset=\"1\" stop-color=\"#0c0c0e\"/></radialGradient>").S("<radialGradient id=\"wfk11\" cx=\"42%\" cy=\"38%\" r=\"64%\"><stop offset=\"0\" stop-color=\"#e0a254\"/><stop offset=\"0.6\" stop-color=\"#9a5a22\"/><stop offset=\"1\" stop-color=\"#3a1e08\"/></radialGradient>").S("<radialGradient id=\"wfd11\" cx=\"36%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#a9aeb6\"/><stop offset=\"0.45\" stop-color=\"#3c3f45\"/><stop offset=\"1\" stop-color=\"#101113\"/></radialGradient>").S("<radialGradient id=\"twd11\" cx=\"35%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#e2e4e7\"/><stop offset=\"0.5\" stop-color=\"#6c6f74\"/><stop offset=\"1\" stop-color=\"#232427\"/></radialGradient>").End()));
ext_50 = Fn((V _arrowThis124, int _argc116, V C_122, V P_123, V _a120, V _a121, V[] _rest117) => {
MC[] _mc134 = _mc;
return InvokeC(P_123, "forEach", ref _mc134[1], Fn((V _arrowThis132, int _argc125, V q_131, V _a128, V _a129, V _a130, V[] _rest126) => {
MC[] _mc133 = _mc;
return InvokeC(C_122, "P", ref _mc133[0], q_131);
}, 1, "", true));
}, 2, "", true);
zsort_51 = Fn((V _arrowThis143, int _argc135, V C_141, V L_142, V _a139, V _a140, V[] _rest136) => {
MC[] _mc163 = _mc;
return InvokeC(InvokeC(InvokeC(L_142, "sort", ref _mc163[2], Fn((V _arrowThis161, int _argc153, V a_159, V b_160, V _a157, V _a158, V[] _rest154) => {
IC[] _ic162 = _ic;
return ((V)((ToNum(Call(dot_36, V.Undef, GetC(a_159, "q", ref _ic162[15]), GetC(C_141, "v", ref _ic162[16]))) - ToNum(Call(dot_36, V.Undef, GetC(b_160, "q", ref _ic162[17]), GetC(C_141, "v", ref _ic162[18]))))));
}, 2, "", true)), "map", ref _mc163[3], Fn((V _arrowThis151, int _argc144, V o_150, V _a147, V _a148, V _a149, V[] _rest145) => {
IC[] _ic152 = _ic;
return GetC(o_150, "s", ref _ic152[14]);
}, 1, "", true)), "join", ref _mc163[4], ((V)("")));
}, 2, "", true);
loopF_52 = Fn((V _arrowThis173, int _argc164, V frames_170, V T_171, V b_172, V _a169, V[] _rest165) => {
MC[] _mc176 = _mc;
V n_174 = default;
V bg_175 = default;
n_174 = GetLen(frames_170);
if (LtN(n_174, 2D)) {
return InvokeC(frames_170, "join", ref _mc176[5], ((V)("")));
}
bg_175 = ((V)((Truthy(b_172) ? string.Concat(" begin=\"", ToStr(Call(n4_43, V.Undef, b_172)), "s\"") : "")));
return InvokeC(InvokeC(InvokeC(frames_170, "concat", ref _mc176[6], Arr(GetI(frames_170, 0))), "map", ref _mc176[7], Fn((V _arrowThis185, int _argc177, V s_183, V i_184, V _a181, V _a182, V[] _rest178) => {
V P_186 = default;
P_186 = (SEqN(i_184, 0D) ? Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)((0.5 / ToNum(n_174)))), ((V)(1D))), Arr(((V)((1D / ToNum(n_174)))), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)))) : (SEq(i_184, n_174) ? Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(((ToNum(n_174) - 1D) / ToNum(n_174)))), ((V)(0D))), Arr(((V)(((ToNum(n_174) - 0.5) / ToNum(n_174)))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))) : Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(((ToNum(i_184) - 1D) / ToNum(n_174)))), ((V)(0D))), Arr(((V)(((ToNum(i_184) - 0.5) / ToNum(n_174)))), ((V)(1D))), Arr(((V)((ToNum(Add(i_184, ((V)(0.5)))) / ToNum(n_174)))), ((V)(1D))), Arr(((V)((ToNum(Add(i_184, ((V)(1D)))) / ToNum(n_174)))), ((V)(0D))), Arr(((V)(1D)), ((V)(0D))))));
return ((V)(string.Concat("<g opacity=\"", NumStr((Truthy(i_184) ? 0D : 1D)), "\"><animate attributeName=\"opacity\" ", ToStr(Call(KV_25, V.Undef, P_186)), " dur=\"", ToStr(Call(n4_43, V.Undef, T_171)), "s\"", ToStr(bg_175), " repeatCount=\"indefinite\"/>", ToStr(s_183), "</g>")));
return default;
}, 2, "", true)), "join", ref _mc176[8], ((V)("")));
return default;
}, 3, "", true);
slide_53 = Fn((V _arrowThis200, int _argc187, V C_193, V s_194, V O_195, V keys_196, V[] _rest188) => {
MC[] _mc203 = _mc;
IC[] _ic214 = _ic;
V q0_201 = default;
V V_202 = default;
V kt_197 = default;
V T_198 = default;
V o_199 = default;
kt_197 = (_argc187 > 4 ? _rest188[0] : V.Undef);
T_198 = (_argc187 > 5 ? _rest188[1] : V.Undef);
o_199 = (_argc187 > 6 ? _rest188[2] : V.Undef);
q0_201 = InvokeC(C_193, "P", ref _mc203[9], O_195);
V_202 = InvokeC(keys_196, "map", ref _mc203[11], Fn((V _arrowThis211, int _argc204, V d_210, V _a207, V _a208, V _a209, V[] _rest205) => {
MC[] _mc213 = _mc;
V q_212 = default;
q_212 = InvokeC(C_193, "P", ref _mc213[10], Arr(Add(GetI(O_195, 0), GetI(d_210, 0)), Add(GetI(O_195, 1), GetI(d_210, 1)), Add(GetI(O_195, 2), GetI(d_210, 2))));
return ((V)(JsStrBuf.Begin().V(Call(f1_42, V.Undef, ((V)((ToNum(GetI(q_212, 0)) - ToNum(GetI(q0_201, 0))))))).S(" ").V(Call(f1_42, V.Undef, ((V)((ToNum(GetI(q_212, 1)) - ToNum(GetI(q0_201, 1))))))).End()));
return default;
}, 1, "", true));
return ((V)(string.Concat("<g", (Truthy((o_199 is var _t215 && !Truthy(_t215) ? _t215 : GetC(o_199, "once", ref _ic214[19]))) ? string.Concat(" transform=\"translate(", ToStr(GetIdx(V_202, (ToNum(GetLen(V_202)) - 1D))), ")\"") : ""), "><animateTransform attributeName=\"transform\" type=\"translate\" values=\"", ToStr(InvokeC(V_202, "join", ref _mc203[12], ((V)(";")))), "\" keyTimes=\"", ToStr(kt_197), "\" dur=\"", ToStr(Call(n4_43, V.Undef, T_198)), "s\" calcMode=\"spline\" keySplines=\"", ToStr(InvokeC(Call(rep_44, V.Undef, ((V)((ToNum(GetLen(keys_196)) - 1D))), Fn((V _arrowThis222, int _argc216, V _a218, V _a219, V _a220, V _a221, V[] _rest217) => {
return ((V)("0.42 0 0.58 1"));
}, 0, "", true)), "join", ref _mc203[13], ((V)(";")))), "\"", (Truthy((o_199 is var _t223 && !Truthy(_t223) ? _t223 : GetC(o_199, "once", ref _ic214[20]))) ? " fill=\"freeze\"" : " repeatCount=\"indefinite\""), "/>", ToStr(s_194), "</g>")));
return default;
}, 7, "", true);
pane_54 = Fn((V _arrowThis237, int _argc224, V C_230, V O_231, V U_232, V V_233, V[] _rest225) => {
IC[] _ic239 = _ic;
V w_234 = default;
V h_235 = default;
V o_236 = default;
w_234 = (_argc224 > 4 ? _rest225[0] : V.Undef);
h_235 = (_argc224 > 5 ? _rest225[1] : V.Undef);
o_236 = (_argc224 > 6 ? _rest225[2] : V.Undef);
o_236 = (o_236 is var _t238 && Truthy(_t238) ? _t238 : NewObj(0).V);
return ((V)(string.Concat(string.Concat("<g transform=\"", ToStr(Call(FR_23, V.Undef, C_230, O_231, U_232, V_233)), "\"><rect width=\"", ToStr(Call(f1_42, V.Undef, w_234)), "\" height=\"", ToStr(Call(f1_42, V.Undef, h_235)), "\" fill=\"", ToStr((GetC(o_236, "tint", ref _ic239[21]) is var _t240 && Truthy(_t240) ? _t240 : ((V)("#d6eef6")))), "\" opacity=\"", ToStr((GetC(o_236, "t", ref _ic239[23]).IsNullish ? ((V)(0.1)) : GetC(o_236, "t", ref _ic239[22]))), "\"/><rect width=\"", ToStr(Call(f1_42, V.Undef, w_234)), "\" height=\"", ToStr(Call(f1_42, V.Undef, h_235)), "\" fill=\"url(#m11gl)\" opacity=\"", ToStr((GetC(o_236, "g", ref _ic239[25]).IsNullish ? ((V)(1D)) : GetC(o_236, "g", ref _ic239[24]))), "\"/>"), string.Concat("<path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(w_234) * 0.2))))), " 0L", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(w_234) * 0.06))))), " ", ToStr(Call(f1_42, V.Undef, h_235)), "H", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(w_234) * 0.13))))), "L", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(w_234) * 0.27))))), " 0Z\" fill=\"#ffffff\" opacity=\"", NumStr((GetC(o_236, "g", ref _ic239[27]).IsNullish ? 0.1 : (0.1 * ToNum(GetC(o_236, "g", ref _ic239[26]))))), "\"/><rect width=\"", ToStr(Call(f1_42, V.Undef, w_234)), "\" height=\"", ToStr(Call(f1_42, V.Undef, h_235)), "\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"", ToStr((GetC(o_236, "e", ref _ic239[29]).IsNullish ? ((V)(0.45)) : GetC(o_236, "e", ref _ic239[28]))), "\" stroke-width=\"0.35\"/></g>"))));
return default;
}, 7, "", true);
FACES_55 = Fn((V _arrowThis251, int _argc241, V c_247, V w_248, V h_249, V d_250, V[] _rest242) => {
double hw_252 = 0;
double hd_253 = 0;
V y_254 = default;
hw_252 = (ToNum(w_248) / 2D);
hd_253 = (ToNum(d_250) / 2D);
y_254 = Add(GetI(c_247, 1), h_249);
return Arr(Lit(ref _sh[1], _ln[1], Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(GetI(c_247, 0)) - hw_252))), y_254, Add(GetI(c_247, 2), ((V)(hd_253)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), w_248), Lit(ref _sh[2], _ln[2], Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(Add(GetI(c_247, 0), ((V)(hw_252))), y_254, Add(GetI(c_247, 2), ((V)(hd_253)))), Arr(((V)(0D)), ((V)(0D)), ((V)((-1D)))), d_250), Lit(ref _sh[3], _ln[3], Arr(((V)(0D)), ((V)(0D)), ((V)((-1D)))), Arr(Add(GetI(c_247, 0), ((V)(hw_252))), y_254, ((V)((ToNum(GetI(c_247, 2)) - hd_253)))), Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))), w_248), Lit(ref _sh[4], _ln[4], Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))), Arr(((V)((ToNum(GetI(c_247, 0)) - hw_252))), y_254, ((V)((ToNum(GetI(c_247, 2)) - hd_253)))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), d_250));
return default;
}, 4, "", true);
glassBox_56 = Fn((V _arrowThis267, int _argc255, V C_261, V c_262, V w_263, V h_264, V[] _rest256) => {
MC[] _mc279 = _mc;
IC[] _ic280 = _ic;
JsStrBuf back_268 = null;
JsStrBuf front_269 = null;
V d_265 = default;
V o_266 = default;
d_265 = (_argc255 > 4 ? _rest256[0] : V.Undef);
o_266 = (_argc255 > 5 ? _rest256[1] : V.Undef);
back_268 = new JsStrBuf("");
front_269 = new JsStrBuf("");
InvokeC(Call(FACES_55, V.Undef, c_262, w_263, h_264, d_265), "forEach", ref _mc279[14], Fn((V _arrowThis277, int _argc270, V F_276, V _a273, V _a274, V _a275, V[] _rest271) => {
IC[] _ic278 = _ic;
if (Truthy(Call(vis_28, V.Undef, C_261, GetC(F_276, "n", ref _ic278[30])))) {
front_269.V(Call(pane_54, V.Undef, C_261, GetC(F_276, "O", ref _ic278[31]), GetC(F_276, "U", ref _ic278[32]), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))), GetC(F_276, "W", ref _ic278[33]), h_264, o_266));
} else {
back_268.V(Call(pane_54, V.Undef, C_261, GetC(F_276, "O", ref _ic278[34]), GetC(F_276, "U", ref _ic278[35]), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))), GetC(F_276, "W", ref _ic278[36]), h_264, Object_assign(NewObj(0).V, o_266, Lit(ref _sh[5], _ln[5], ((V)(0.05)), ((V)(0.35)), ((V)(0.22))))));
}
return default;
}, 1, "", true));
if (Truthy((o_266 is var _t281 && !Truthy(_t281) ? _t281 : GetC(o_266, "top", ref _ic280[37])))) {
V T_282 = default;
T_282 = Arr(((V)((ToNum(GetI(c_262, 0)) - (ToNum(w_263) / 2D)))), Add(GetI(c_262, 1), h_264), ((V)((ToNum(GetI(c_262, 2)) - (ToNum(d_265) / 2D)))));
front_269.V(Call(pane_54, V.Undef, C_261, T_282, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), w_263, d_265, Lit(ref _sh[6], _ln[6], ((V)(0.06)), ((V)(0.5)), ((V)(0.4)))));
}
Call(ext_50, V.Undef, C_261, Arr(Arr(((V)((ToNum(GetI(c_262, 0)) - (ToNum(w_263) / 2D)))), GetI(c_262, 1), ((V)((ToNum(GetI(c_262, 2)) - (ToNum(d_265) / 2D))))), Arr(Add(GetI(c_262, 0), ((V)((ToNum(w_263) / 2D)))), Add(GetI(c_262, 1), h_264), Add(GetI(c_262, 2), ((V)((ToNum(d_265) / 2D)))))));
return Lit(ref _sh[7], _ln[7], ((V)(back_268.Str)), ((V)(front_269.Str)));
return default;
}, 6, "", true);
woof_57 = Fn((V _arrowThis295, int _argc283, V cx_289, V cy_290, V r_291, V on_292, V[] _rest284) => {
V ph_293 = default;
V cu_294 = default;
ph_293 = (_argc283 > 4 ? _rest284[0] : V.Undef);
cu_294 = (_argc283 > 5 ? _rest284[1] : V.Undef);
return ((V)(string.Concat(string.Concat("<g transform=\"translate(", ToStr(Call(f1_42, V.Undef, cx_289)), " ", ToStr(Call(f1_42, V.Undef, cy_290)), ")\"><circle r=\"", ToStr(Call(f1_42, V.Undef, r_291)), "\" fill=\"#0a0a0b\"/><circle r=\"", ToStr(Call(f1_42, V.Undef, r_291)), "\" fill=\"none\" stroke=\"", (Truthy(cu_294) ? "#8c6a34" : "#55585e"), "\" stroke-width=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(r_291) * 0.07))))), "\"/>"), string.Concat("<g>", ToStr((Truthy(on_292) ? Call(at_40, V.Undef, ((V)("scale")), ((V)("1;1.07;0.97;1")), ((V)(0.46)), (ph_293 is var _t296 && Truthy(_t296) ? _t296 : ((V)(0D))), Call(SPL_41, V.Undef, ((V)(3D)))) : ((V)("")))), "<circle r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(r_291) * 0.86))))), "\" fill=\"#26272b\"/><circle r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(r_291) * 0.8))))), "\" fill=\"none\" stroke=\"#3d3f44\" stroke-width=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(r_291) * 0.1))))), "\"/><circle r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(r_291) * 0.7))))), "\" fill=\"url(#", (Truthy(cu_294) ? "wfk11" : "wfc11"), ")\"/><circle r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(r_291) * 0.28))))), "\" fill=\"url(#wfd11)\"/>"), string.Concat("<path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)(((-ToNum(r_291)) * 0.62))))), " ", ToStr(Call(f1_42, V.Undef, ((V)(((-ToNum(r_291)) * 0.42))))), "A", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(r_291) * 0.78))))), " ", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(r_291) * 0.78))))), " 0 0 1 ", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(r_291) * 0.42))))), " ", ToStr(Call(f1_42, V.Undef, ((V)(((-ToNum(r_291)) * 0.64))))), "\" stroke=\"#ffffff\" stroke-opacity=\"0.2\" stroke-width=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(r_291) * 0.07))))), "\" fill=\"none\"/></g></g>"))));
}, 6, "", true);
twt_58 = Fn((V _arrowThis307, int _argc297, V cx_303, V cy_304, V r_305, V gold_306, V[] _rest298) => {
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(f1_42, V.Undef, cx_303)), " ", ToStr(Call(f1_42, V.Undef, cy_304)), ")\"><circle r=\"", ToStr(Call(f1_42, V.Undef, r_305)), "\" fill=\"#141416\" stroke=\"", (Truthy(gold_306) ? "#b8913f" : "#4a4c51"), "\" stroke-width=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(r_305) * 0.14))))), "\"/><circle r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(r_305) * 0.6))))), "\" fill=\"url(#twd11)\"/><circle cx=\"", ToStr(Call(f1_42, V.Undef, ((V)(((-ToNum(r_305)) * 0.2))))), "\" cy=\"", ToStr(Call(f1_42, V.Undef, ((V)(((-ToNum(r_305)) * 0.22))))), "\" r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(r_305) * 0.15))))), "\" fill=\"#ffffff\" opacity=\"0.75\"/></g>")));
}, 4, "", true);
baffle_59 = Fn((V _arrowThis317, int _argc308, V w_314, V h_315, V c_316, V _a313, V[] _rest309) => {
return ((V)(string.Concat("<rect width=\"", ToStr(Call(f1_42, V.Undef, w_314)), "\" height=\"", ToStr(Call(f1_42, V.Undef, h_315)), "\" rx=\"0.8\" fill=\"", ToStr((c_316 is var _t318 && Truthy(_t318) ? _t318 : ((V)("#18191c")))), "\"/><rect width=\"", ToStr(Call(f1_42, V.Undef, w_314)), "\" height=\"", ToStr(Call(f1_42, V.Undef, h_315)), "\" rx=\"0.8\" fill=\"url(#m10noise)\"/><rect width=\"", ToStr(Call(f1_42, V.Undef, w_314)), "\" height=\"", ToStr(Call(f1_42, V.Undef, h_315)), "\" rx=\"0.8\" fill=\"url(#m10v)\"/><rect x=\"0.35\" y=\"0.35\" width=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(w_314) - 0.7))))), "\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(h_315) - 0.7))))), "\" rx=\"0.6\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.6\" stroke-width=\"0.3\"/>")));
}, 3, "", true);
byDepth_60 = Fn((V _arrowThis327, int _argc319, V C_325, V L_326, V _a323, V _a324, V[] _rest320) => {
MC[] _mc338 = _mc;
return InvokeC(L_326, "sort", ref _mc338[15], Fn((V _arrowThis336, int _argc328, V a_334, V b_335, V _a332, V _a333, V[] _rest329) => {
IC[] _ic337 = _ic;
return ((V)((ToNum(Call(dot_36, V.Undef, a_334, GetC(C_325, "v", ref _ic337[38]))) - ToNum(Call(dot_36, V.Undef, b_335, GetC(C_325, "v", ref _ic337[39]))))));
}, 2, "", true));
}, 2, "", true);
heap_61 = Fn((V _arrowThis355, int _argc339, V C_345, V cx_346, V cz_347, V rx_348, V[] _rest340) => {
MC[] _mc375 = _mc;
V R_356 = default;
V rz_349 = default;
V y0_350 = default;
V hg_351 = default;
V n_352 = default;
V seed_353 = default;
V sc_354 = default;
rz_349 = (_argc339 > 4 ? _rest340[0] : V.Undef);
y0_350 = (_argc339 > 5 ? _rest340[1] : V.Undef);
hg_351 = (_argc339 > 6 ? _rest340[2] : V.Undef);
n_352 = (_argc339 > 7 ? _rest340[3] : V.Undef);
seed_353 = (_argc339 > 8 ? _rest340[4] : V.Undef);
sc_354 = (_argc339 > 9 ? _rest340[5] : V.Undef);
R_356 = Call(rng_37, V.Undef, seed_353);
return InvokeC(InvokeC(Call(byDepth_60, V.Undef, C_345, Call(rep_44, V.Undef, n_352, Fn((V _arrowThis371, int _argc365, V _a367, V _a368, V _a369, V _a370, V[] _rest366) => {
double a_372 = 0;
double d_373 = 0;
a_372 = ((ToNum(Call(R_356, V.Undef)) * 2D) * PI_14);
d_373 = System.Math.Sqrt(ToNum(Call(R_356, V.Undef)));
return Arr(Add(cx_346, ((V)(((d_373 * ToNum(rx_348)) * FdLibm.Cos(a_372))))), Add(Add(y0_350, ((V)((ToNum(hg_351) * (1D - (d_373 * d_373)))))), ((V)((ToNum(Call(R_356, V.Undef)) * 1.1)))), Add(cz_347, ((V)(((d_373 * ToNum(rz_349)) * FdLibm.Sin(a_372))))), ((V)((ToNum(Call(R_356, V.Undef)) * 360D))), ((V)((ToNum((sc_354 is var _t374 && Truthy(_t374) ? _t374 : ((V)(1D)))) * (0.9 + (ToNum(Call(R_356, V.Undef)) * 0.3))))));
return default;
}, 0, "", true))), "map", ref _mc375[16], Fn((V _arrowThis364, int _argc357, V q_363, V _a360, V _a361, V _a362, V[] _rest358) => {
return Call(puffAt_32, V.Undef, C_345, q_363, GetI(q_363, 4), GetI(q_363, 3));
}, 1, "", true)), "join", ref _mc375[17], ((V)("")));
return default;
}, 10, "", true);
CHIP_62 = ((V)("<path d=\"M-1.7 1.1L1.8 0.7L0.1 -1.9Z\" fill=\"#f0bf4c\" stroke=\"#b9801c\" stroke-width=\"0.2\" stroke-linejoin=\"round\"/><path d=\"M-0.6 0.4l0.5 -0.9\" stroke=\"#ffe39a\" stroke-width=\"0.3\"/><circle cx=\"0.6\" cy=\"0.1\" r=\"0.18\" fill=\"#c98a2a\"/>"));
chips_63 = Fn((V _arrowThis391, int _argc376, V C_382, V cx_383, V cz_384, V rx_385, V[] _rest377) => {
MC[] _mc413 = _mc;
V R_392 = default;
V rz_386 = default;
V y0_387 = default;
V hg_388 = default;
V n_389 = default;
V seed_390 = default;
rz_386 = (_argc376 > 4 ? _rest377[0] : V.Undef);
y0_387 = (_argc376 > 5 ? _rest377[1] : V.Undef);
hg_388 = (_argc376 > 6 ? _rest377[2] : V.Undef);
n_389 = (_argc376 > 7 ? _rest377[3] : V.Undef);
seed_390 = (_argc376 > 8 ? _rest377[4] : V.Undef);
R_392 = Call(rng_37, V.Undef, seed_390);
return InvokeC(InvokeC(Call(byDepth_60, V.Undef, C_382, Call(rep_44, V.Undef, n_389, Fn((V _arrowThis410, int _argc404, V _a406, V _a407, V _a408, V _a409, V[] _rest405) => {
double a_411 = 0;
double d_412 = 0;
a_411 = ((ToNum(Call(R_392, V.Undef)) * 2D) * PI_14);
d_412 = System.Math.Sqrt(ToNum(Call(R_392, V.Undef)));
return Arr(Add(cx_383, ((V)(((d_412 * ToNum(rx_385)) * FdLibm.Cos(a_411))))), Add(Add(y0_387, ((V)((ToNum(hg_388) * (1D - (d_412 * d_412)))))), ((V)((ToNum(Call(R_392, V.Undef)) * 0.8)))), Add(cz_384, ((V)(((d_412 * ToNum(rz_386)) * FdLibm.Sin(a_411))))), ((V)((ToNum(Call(R_392, V.Undef)) * 360D))), ((V)((0.9 + (ToNum(Call(R_392, V.Undef)) * 0.4)))));
return default;
}, 0, "", true))), "map", ref _mc413[19], Fn((V _arrowThis400, int _argc393, V q_399, V _a396, V _a397, V _a398, V[] _rest394) => {
MC[] _mc402 = _mc;
IC[] _ic403 = _ic;
V c_401 = default;
c_401 = InvokeC(C_382, "P", ref _mc402[18], q_399);
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_45, V.Undef, c_401)), ") rotate(", ToStr(Call(f1_42, V.Undef, GetI(q_399, 3))), ") scale(", ToStr(Call(n4_43, V.Undef, ((V)((ToNum(GetC(C_382, "k", ref _ic403[40])) * ToNum(GetI(q_399, 4))))))), ")\">", ToStr(CHIP_62), "</g>")));
return default;
}, 1, "", true)), "join", ref _mc413[20], ((V)("")));
return default;
}, 9, "", true);
planeE_64 = Fn((V _arrowThis429, int _argc414, V C_420, V x_421, V y_422, V z_423, V[] _rest415) => {
V rx_424 = default;
V rz_425 = default;
V fill_426 = default;
V op_427 = default;
V ex_428 = default;
rx_424 = (_argc414 > 4 ? _rest415[0] : V.Undef);
rz_425 = (_argc414 > 5 ? _rest415[1] : V.Undef);
fill_426 = (_argc414 > 6 ? _rest415[2] : V.Undef);
op_427 = (_argc414 > 7 ? _rest415[3] : V.Undef);
ex_428 = (_argc414 > 8 ? _rest415[4] : V.Undef);
return ((V)(string.Concat("<g transform=\"", ToStr(Call(FR_23, V.Undef, C_420, Arr(x_421, y_422, z_423), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><ellipse rx=\"", ToStr(Call(f1_42, V.Undef, rx_424)), "\" ry=\"", ToStr(Call(f1_42, V.Undef, rz_425)), "\" fill=\"", ToStr(fill_426), "\"", (!op_427.IsNullish ? string.Concat(" opacity=\"", ToStr(op_427), "\"") : ""), ">", ToStr((ex_428 is var _t430 && Truthy(_t430) ? _t430 : ((V)("")))), "</ellipse></g>")));
}, 9, "", true);
BST_65 = Lit(ref _sh[8], _ln[8], Arr(Arr(((V)(0D)), ((V)(0.55))), Arr(((V)(0.12)), ((V)(1.6))), Arr(((V)(0.25)), ((V)(0.9))), Arr(((V)(0.45)), ((V)(0.45))), Arr(((V)(0.6)), ((V)(1.3))), Arr(((V)(0.78)), ((V)(0.6))), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)(1D)), ((V)(0.5)))), Arr(Arr(((V)(0D)), ((V)(0.75))), Arr(((V)(0.2)), ((V)(1.35))), Arr(((V)(0.5)), ((V)(1D))), Arr(((V)(1D)), ((V)(0.7)))));
band_66 = Fn((V _arrowThis445, int _argc431, V C_437, V c_438, V y0_439, V y1_440, V[] _rest432) => {
MC[] _mc458 = _mc;
IC[] _ic457 = _ic;
double n_446 = 0;
V P0_447 = default;
V P1_448 = default;
V id_449 = default;
V a_450 = default;
V b_451 = default;
V r_441 = default;
V col_442 = default;
V mat_443 = default;
V back_444 = default;
r_441 = (_argc431 > 4 ? _rest432[0] : V.Undef);
col_442 = (_argc431 > 5 ? _rest432[1] : V.Undef);
mat_443 = (_argc431 > 6 ? _rest432[2] : V.Undef);
back_444 = (_argc431 > 7 ? _rest432[3] : V.Undef);
n_446 = 40D;
P0_447 = Arr();
P1_448 = Arr();
{
double i_452 = 0;
i_452 = 0D;
while (true) {
if (!((i_452 <= n_446))) break;
V t_454 = default;
double sx_455 = 0;
double sz_456 = 0;
t_454 = Add(Add(GetC(C_437, "thV", ref _ic457[41]), ((V)((Truthy(back_444) ? (PI_14 / 2D) : ((-PI_14) / 2D))))), ((V)(((i_452 / n_446) * PI_14))));
sx_455 = FdLibm.Sin(ToNum(t_454));
sz_456 = FdLibm.Cos(ToNum(t_454));
PushC(P1_448, ref _mc458[22], InvokeC(C_437, "p", ref _mc458[21], Add(GetI(c_438, 0), ((V)((ToNum(r_441) * sx_455)))), y1_440, Add(GetI(c_438, 2), ((V)((ToNum(r_441) * sz_456))))));
PushC(P0_447, ref _mc458[24], InvokeC(C_437, "p", ref _mc458[23], Add(GetI(c_438, 0), ((V)((ToNum(r_441) * sx_455)))), y0_439, Add(GetI(c_438, 2), ((V)((ToNum(r_441) * sz_456))))));
i_452++;
}
}
id_449 = InvokeC(C_437, "u", ref _mc458[25], ((V)("b")));
a_450 = GetI(P1_448, 0);
b_451 = GetIdx(P1_448, n_446);
return ((V)(string.Concat("<defs><linearGradient id=\"", ToStr(id_449), "\" gradientUnits=\"userSpaceOnUse\" x1=\"", ToStr(Call(f1_42, V.Undef, GetI(a_450, 0))), "\" y1=\"", ToStr(Call(f1_42, V.Undef, GetI(a_450, 1))), "\" x2=\"", ToStr(Call(f1_42, V.Undef, GetI(b_451, 0))), "\" y2=\"", ToStr(Call(f1_42, V.Undef, GetI(b_451, 1))), "\">", ToStr(InvokeC(InvokeC((GetK(BST_65, mat_443) is var _t471 && Truthy(_t471) ? _t471 : GetC(BST_65, "gloss", ref _ic457[42])), "map", ref _mc458[26], Fn((V _arrowThis470, int _argc459, V _a461, V _a462, V _a463, V _a464, V[] _rest460) => {
V t_467 = default;
V f_469 = default;
{ V _t465 = ListOf(_a461);
{ V _t466 = GetIdx(_t465, 0D);
t_467 = _t466; }
{ V _t468 = GetIdx(_t465, 1D);
f_469 = _t468; }
}
return ((V)(string.Concat("<stop offset=\"", ToStr(t_467), "\" stop-color=\"", ToStr(Call(shade_12, V.Undef, col_442, ((V)((ToNum(f_469) * (Truthy(back_444) ? 0.7 : 1D)))))), "\"/>")));
}, 1, "", true)), "join", ref _mc458[27], ((V)("")))), "</linearGradient></defs><path d=\"M", ToStr(InvokeC(InvokeC(P1_448, "map", ref _mc458[28], P2_45), "join", ref _mc458[29], ((V)("L")))), "L", ToStr(InvokeC(InvokeC(InvokeC(P0_447, "reverse", ref _mc458[30]), "map", ref _mc458[31], P2_45), "join", ref _mc458[32], ((V)("L")))), "Z\" fill=\"url(#", ToStr(id_449), ")\" stroke=\"", ToStr(Call(shade_12, V.Undef, col_442, ((V)(0.45)))), "\" stroke-width=\"0.25\" stroke-opacity=\"0.6\"/>")));
return default;
}, 8, "", true);
OPEN_67 = Fn((V _arrowThis482, int _argc472, V l_478, V s_479, V note_480, V ex_481, V[] _rest473) => {
return Object_assign(Lit(ref _sh[9], _ln[9], ((V)("open")), ((V)(JsStrBuf.Begin().S("Open the ").V(l_478).End())), ((V)(JsStrBuf.Begin().S("Close the ").V(l_478).End())), s_479, ((V)(JsStrBuf.Begin().S("Tap to open the ").V(l_478).End())), ((V)("Opens")), note_480), (ex_481 is var _t483 && Truthy(_t483) ? _t483 : NewObj(0).V));
}, 4, "", true);
SHOW_68 = Fn((V _arrowThis496, int _argc484, V pl_490, V sl_491, V s_492, V idle_493, V[] _rest485) => {
V note_494 = default;
V ex_495 = default;
note_494 = (_argc484 > 4 ? _rest485[0] : V.Undef);
ex_495 = (_argc484 > 5 ? _rest485[1] : V.Undef);
return Object_assign(Lit(ref _sh[10], _ln[10], ((V)("show")), pl_490, sl_491, s_492, idle_493, ((V)("Tap to run")), note_494), (ex_495 is var _t497 && Truthy(_t497) ? _t497 : NewObj(0).V));
}, 6, "", true);
SetC(N_13, "qled11", Fn((V _arrowThis505, int _argc498, V S_504, V _a501, V _a502, V _a503, V[] _rest499) => {
IC[] _ic524 = _ic;
double TW_506 = 0;
double TH_507 = 0;
double TD_508 = 0;
double ZB_509 = 0;
double ZF_510 = 0;
double BZ_511 = 0;
double BB_512 = 0;
double SW_513 = 0;
double SH_514 = 0;
V D_515 = default;
V front_516 = default;
TW_506 = 190D;
TH_507 = 108D;
TD_508 = 2.2;
ZB_509 = 3.4;
ZF_510 = (ZB_509 + TD_508);
BZ_511 = 1.4;
BB_512 = 2.8;
SW_513 = (TW_506 - (2D * BZ_511));
SH_514 = ((TH_507 - BZ_511) - BB_512);
D_515 = Lit(ref _sh[12], _ln[12], ((V)(196D)), ((V)(10D)), ((V)("wall")), ((V)(30D)), ((V)("watch")), Lit(ref _sh[11], _ln[11], ((V)(0D)), ((V)(160D))));
SetC(D_515, "build", FnTup((V _arrowThis523, int _argc517, V _a519, V _a520, V _a521, V _a522, V[] _rest518) => {
return new Tup(Call(slab_11, V.Undef, ((V)(0D)), ((V)(BB_512)), ((V)((ZF_510 + 0.05))), ((V)(SW_513)), ((V)(SH_514)), ((V)(0.2)), ((V)("#000000")), Lit(ref _sh[13], _ln[13], ((V)(1D)), ((V)(0.3)), ((V)(1D)), ((V)(1D)), ((V)(0D)))));
}, 0, "", true), ref _ic524[43]);
front_516 = ((V)(JsStrBuf.Begin().S(string.Concat("<defs><linearGradient id=\"ql11s\" x1=\"0\" y1=\"0\" x2=\"0.3\" y2=\"1\"><stop offset=\"0\" stop-color=\"#262a31\"/><stop offset=\"0.45\" stop-color=\"#101216\"/><stop offset=\"1\" stop-color=\"#050506\"/></linearGradient><linearGradient id=\"ql11r\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.075\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs>", "")).S(string.Concat("<rect width=\"", NumStr(TW_506), "\" height=\"", NumStr(TH_507), "\" fill=\"#0c0d10\"/><rect x=\"", NumStr(BZ_511), "\" y=\"", NumStr(BZ_511), "\" width=\"", ToStr(Call(f1_42, V.Undef, ((V)(SW_513)))), "\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)(SH_514)))), "\" fill=\"url(#ql11s)\"/>")).S(string.Concat("<path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)((BZ_511 + (SW_513 * 0.5)))))), " ", NumStr(BZ_511), "H", ToStr(Call(f1_42, V.Undef, ((V)((BZ_511 + (SW_513 * 0.72)))))), "L", ToStr(Call(f1_42, V.Undef, ((V)((BZ_511 + (SW_513 * 0.5)))))), " ", ToStr(Call(f1_42, V.Undef, ((V)((BZ_511 + SH_514))))), "H", ToStr(Call(f1_42, V.Undef, ((V)((BZ_511 + (SW_513 * 0.28)))))), "Z\" fill=\"url(#ql11r)\"/><path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)((BZ_511 + (SW_513 * 0.76)))))), " ", NumStr(BZ_511), "H", ToStr(Call(f1_42, V.Undef, ((V)((BZ_511 + (SW_513 * 0.8)))))), "L", ToStr(Call(f1_42, V.Undef, ((V)((BZ_511 + (SW_513 * 0.58)))))), " ", ToStr(Call(f1_42, V.Undef, ((V)((BZ_511 + SH_514))))), "H", ToStr(Call(f1_42, V.Undef, ((V)((BZ_511 + (SW_513 * 0.54)))))), "Z\" fill=\"#ffffff\" opacity=\"0.025\"/>")).S(string.Concat("<rect x=\"", NumStr(BZ_511), "\" y=\"", NumStr(BZ_511), "\" width=\"", ToStr(Call(f1_42, V.Undef, ((V)(SW_513)))), "\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)((SH_514 * 0.22))))), "\" fill=\"#ffffff\" opacity=\"0.018\"/><path d=\"M", NumStr(BZ_511), " ", NumStr((BZ_511 + 0.15)), "H", ToStr(Call(f1_42, V.Undef, ((V)((TW_506 - BZ_511))))), "\" stroke=\"#ffffff\" stroke-opacity=\"0.1\" stroke-width=\"0.3\"/>")).S(string.Concat("<text x=\"", NumStr((TW_506 / 2D)), "\" y=\"", ToStr(Call(f1_42, V.Undef, ((V)((TH_507 - 0.75))))), "\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"1.5\" letter-spacing=\"0.6\" fill=\"#7d838b\">QLED</text><circle cx=\"", NumStr(((TW_506 / 2D) + 60D)), "\" cy=\"", ToStr(Call(f1_42, V.Undef, ((V)((TH_507 - 1.3))))), "\" r=\"0.32\" fill=\"#ffffff\" opacity=\"0.55\"/>")).End()));
SetC(D_515, "fx", Fn((V _arrowThis532, int _argc525, V ctx_531, V _a528, V _a529, V _a530, V[] _rest526) => {
MC[] _mc548 = _mc;
V C_533 = default;
V QC_534 = default;
JsStrBuf s_535 = null;
C_533 = Call(cam_17, V.Undef, ctx_531);
QC_534 = ((V)("#5b6cff;#b04dff;#ff5a8a;#ffb347;#33c9d6;#5b6cff"));
s_535 = JsStrBuf.Local(JsStrBuf.Begin().S(string.Concat("<g transform=\"", ToStr(Call(FR_23, V.Undef, C_533, Arr(((V)(((-TW_506) / 2D))), ((V)(TH_507)), ((V)(0.1))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\" color=\"#5b6cff\">", ToStr(Call(an_39, V.Undef, ((V)("color")), QC_534, ((V)(18D)))))).V(InvokeC(InvokeC(Arr(Arr(((V)(30D)), ((V)(0.07))), Arr(((V)(22D)), ((V)(0.1))), Arr(((V)(15D)), ((V)(0.14))), Arr(((V)(9D)), ((V)(0.2))), Arr(((V)(4D)), ((V)(0.26)))), "map", ref _mc548[33], Fn((V _arrowThis547, int _argc536, V _a538, V _a539, V _a540, V _a541, V[] _rest537) => {
V e_544 = default;
V op_546 = default;
{ V _t542 = ListOf(_a538);
{ V _t543 = GetIdx(_t542, 0D);
e_544 = _t543; }
{ V _t545 = GetIdx(_t542, 1D);
op_546 = _t545; }
}
return ((V)(string.Concat("<rect x=\"", NumStr((-ToNum(e_544))), "\" y=\"", NumStr((-ToNum(e_544))), "\" width=\"", NumStr((TW_506 + (2D * ToNum(e_544)))), "\" height=\"", NumStr((TH_507 + (2D * ToNum(e_544)))), "\" rx=\"", ToStr(Add(e_544, ((V)(2D)))), "\" fill=\"currentColor\" opacity=\"", ToStr(op_546), "\"/>")));
}, 1, "", true)), "join", ref _mc548[34], ((V)("")))).S("</g>").S(string.Concat("<g transform=\"", ToStr(Call(FR_23, V.Undef, C_533, Arr(((V)(((-TW_506) / 2D))), ((V)(TH_507)), ((V)(0.15))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect x=\"1\" y=\"2.5\" width=\"", NumStr((TW_506 + 3D)), "\" height=\"", NumStr((TH_507 + 3D)), "\" rx=\"3\" fill=\"#000000\" opacity=\"0.12\"/><rect x=\"2.2\" y=\"3.6\" width=\"", NumStr(TW_506), "\" height=\"", NumStr(TH_507), "\" rx=\"2\" fill=\"#000000\" opacity=\"0.14\"/></g>")).End());
s_535.V(Call(box3_18, V.Undef, C_533, Lit(ref _sh[14], _ln[14], Arr(((V)(0D)), ((V)(30D)), ((V)((ZB_509 / 2D)))), ((V)(70D)), ((V)(44D)), ((V)(ZB_509)), ((V)(0.6)), ((V)("#26282c")), ((V)("brush")), ((V)(0.3)))));
s_535.V(Call(box3_18, V.Undef, C_533, Lit(ref _sh[16], _ln[16], Arr(((V)(0D)), ((V)(0D)), ((V)((ZB_509 + (TD_508 / 2D))))), ((V)(TW_506)), ((V)(TH_507)), ((V)(TD_508)), ((V)(0.5)), ((V)("#35383e")), ((V)("brush")), ((V)(0.6)), Lit(ref _sh[15], _ln[15], front_516), ((V)("#050506")), ((V)(0.5)), ((V)(0.4)))));
Call(ext_50, V.Undef, C_533, Arr(Arr(((V)((((-TW_506) / 2D) - 24D))), ((V)((TH_507 + 24D))), ((V)(0D))), Arr(((V)(((TW_506 / 2D) + 24D))), ((V)((-20D))), ((V)(0D)))));
return Lit(ref _sh[17], _ln[17], DEF11_49, ((V)(s_535.Str)), InvokeC(C_533, "bb", ref _mc548[35], ((V)(2D))));
return default;
}, 1, "", true), ref _ic524[44]);
return D_515;
return default;
}, 1, "", true), ref _ic72[45]);
SetC(N_13, "ust11", Fn((V _arrowThis556, int _argc549, V S_555, V _a552, V _a553, V _a554, V[] _rest550) => {
MC[] _mc579 = _mc;
IC[] _ic619 = _ic;
double W_557 = 0;
double Hh_558 = 0;
double Dd_559 = 0;
V D_560 = default;
V front_561 = default;
V top_562 = default;
V side_563 = default;
W_557 = 62D;
Hh_558 = 13D;
Dd_559 = 36D;
D_560 = Lit(ref _sh[18], _ln[18], ((V)(74D)), ((V)(44D)), Fn((V _arrowThis570, int _argc564, V _a566, V _a567, V _a568, V _a569, V[] _rest565) => {
return Arr();
}, 0, "build", true));
front_561 = ((V)(string.Concat(string.Concat("<rect x=\"2.6\" y=\"2.8\" width=\"", NumStr((W_557 - 5.2)), "\" height=\"", NumStr((Hh_558 - 4.6)), "\" rx=\"1.4\" fill=\"#34363b\"/><rect x=\"2.6\" y=\"2.8\" width=\"", NumStr((W_557 - 5.2)), "\" height=\"", NumStr((Hh_558 - 4.6)), "\" rx=\"1.4\" fill=\"url(#m11fab)\"/><rect x=\"2.6\" y=\"2.8\" width=\"", NumStr((W_557 - 5.2)), "\" height=\"", NumStr((Hh_558 - 4.6)), "\" rx=\"1.4\" fill=\"url(#m10v)\"/><path d=\"M3.4 3.1H", NumStr((W_557 - 3.4)), "\" stroke=\"#ffffff\" stroke-opacity=\"0.14\" stroke-width=\"0.3\"/>"), string.Concat("<rect x=\"", NumStr(((W_557 / 2D) - 4D)), "\" y=\"", NumStr((Hh_558 - 3.7)), "\" width=\"8\" height=\"1.2\" rx=\"0.5\" fill=\"#c9ccd0\"/><text x=\"", NumStr((W_557 / 2D)), "\" y=\"", NumStr((Hh_558 - 2.8)), "\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"0.8\" fill=\"#3a3c40\" letter-spacing=\"0.3\">LASER TV</text>"))));
top_562 = ((V)(string.Concat(string.Concat("<defs><linearGradient id=\"us11w\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2a2d36\"/><stop offset=\"0.5\" stop-color=\"#0b0c10\"/><stop offset=\"1\" stop-color=\"#1a1c22\"/></linearGradient></defs><rect x=\"7\" y=\"3\" width=\"", NumStr((W_557 - 14D)), "\" height=\"9.6\" rx=\"3\" fill=\"#c9c9c5\"/><rect x=\"7.6\" y=\"3.5\" width=\"", NumStr((W_557 - 15.2)), "\" height=\"8.6\" rx=\"2.6\" fill=\"url(#us11w)\"/>"), string.Concat("<rect x=\"", NumStr(((W_557 / 2D) - 13D)), "\" y=\"6.6\" width=\"26\" height=\"1.6\" rx=\"0.8\" fill=\"#bfe2ff\" opacity=\"0.3\">", ToStr(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.18;0.45;0.18")), ((V)(4.5)))), "</rect><path d=\"M9 4.6H", NumStr((W_557 - 20D)), "\" stroke=\"#ffffff\" stroke-opacity=\"0.35\" stroke-width=\"0.35\"/><path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)((W_557 * 0.62))))), " 3.6L", ToStr(Call(f1_42, V.Undef, ((V)((W_557 * 0.55))))), " 12\" stroke=\"#ffffff\" stroke-opacity=\"0.12\" stroke-width=\"1.6\"/>"), string.Concat("<g transform=\"translate(", NumStr((W_557 - 11D)), " ", NumStr((Dd_559 - 8D)), ")\">", ToStr(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(3.4)), ((V)(6.8))), "map", ref _mc579[36], Fn((V _arrowThis578, int _argc571, V x_577, V _a574, V _a575, V _a576, V[] _rest572) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(x_577) - 3.4))))), "\" r=\"1\" fill=\"#dcdcd8\" stroke=\"#a9aaa6\" stroke-width=\"0.2\"/>")));
}, 1, "", true)), "join", ref _mc579[37], ((V)("")))), "<circle cx=\"-7\" r=\"0.35\" fill=\"#ffffff\">", ToStr(Call(an_39, V.Undef, ((V)("opacity")), ((V)("1;0.3;1")), ((V)(3D)))), "</circle></g><text x=\"10\" y=\"", NumStr((Dd_559 - 6.6)), "\" ", ToStr(FONT_46), " font-size=\"1.6\" fill=\"#b4b5b1\" letter-spacing=\"0.8\">LUMEN</text>"))));
side_563 = InvokeC(Call(rep_44, V.Undef, ((V)(9D)), Fn((V _arrowThis587, int _argc580, V i_586, V _a583, V _a584, V _a585, V[] _rest581) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_42, V.Undef, ((V)((8D + (ToNum(i_586) * 2.2)))))), "\" y=\"4\" width=\"1\" height=\"5.4\" rx=\"0.5\" fill=\"#000000\" fill-opacity=\"0.22\"/>")));
}, 1, "", true)), "join", ref _mc579[38], ((V)("")));
SetC(D_560, "fx", Fn((V _arrowThis595, int _argc588, V ctx_594, V _a591, V _a592, V _a593, V[] _rest589) => {
MC[] _mc610 = _mc;
V C_596 = default;
V s_597 = default;
C_596 = Call(cam_17, V.Undef, ctx_594);
s_597 = Call(shadow_21, V.Undef, C_596, ((V)(0D)), ((V)(0D)), ((V)(36D)), ((V)(22D)), ((V)(0.85)));
InvokeC(Arr(Arr(((V)((-24D))), ((V)((-13D)))), Arr(((V)(24D)), ((V)((-13D)))), Arr(((V)((-24D))), ((V)(13D))), Arr(((V)(24D)), ((V)(13D)))), "forEach", ref _mc610[39], Fn((V _arrowThis609, int _argc598, V _a600, V _a601, V _a602, V _a603, V[] _rest599) => {
V x_606 = default;
V z_608 = default;
{ V _t604 = ListOf(_a600);
{ V _t605 = GetIdx(_t604, 0D);
x_606 = _t605; }
{ V _t607 = GetIdx(_t604, 1D);
z_608 = _t607; }
}
return (s_597 = Add(s_597, Call(cyl3_19, V.Undef, C_596, Arr(x_606, ((V)(0D)), z_608), Arr(x_606, ((V)(1.2)), z_608), ((V)(1.8)), ((V)("#2a2b2e")), Lit(ref _sh[19], _ln[19], ((V)("matte")), ((V)(0D))))));
}, 1, "", true));
s_597 = Add(s_597, Call(box3_18, V.Undef, C_596, Lit(ref _sh[21], _ln[21], Arr(((V)(0D)), ((V)(1.2)), ((V)(0D))), ((V)(W_557)), ((V)(Hh_558)), ((V)(Dd_559)), ((V)(6.5)), ((V)("#e8e7e3")), ((V)(0.25)), ((V)("noise")), Lit(ref _sh[20], _ln[20], front_561, top_562, side_563), ((V)(0.4)), ((V)(0.5)))));
s_597 = Add(s_597, Add(Call(shadow_21, V.Undef, C_596, ((V)(40D)), ((V)(14D)), ((V)(5D)), ((V)(9D)), ((V)(0.6))), Call(box3_18, V.Undef, C_596, Lit(ref _sh[23], _ln[23], Arr(((V)(40D)), ((V)(0D)), ((V)(14D))), Call(yawA_29, V.Undef, ((V)(0.35))), ((V)(4.4)), ((V)(1.3)), ((V)(15D)), ((V)(1.8)), ((V)("#1c1d20")), ((V)(0.5)), Lit(ref _sh[22], _ln[22], ((V)(JsStrBuf.Begin().S(string.Concat("<circle cx=\"2.2\" cy=\"2.6\" r=\"0.7\" fill=\"#c23a32\"/>", "")).V(InvokeC(Call(rep_44, V.Undef, ((V)(3D)), Fn((V _arrowThis618, int _argc611, V i_617, V _a614, V _a615, V _a616, V[] _rest612) => {
return ((V)(string.Concat("<circle cx=\"1.3\" cy=\"", ToStr(Call(f1_42, V.Undef, ((V)((5.4 + (ToNum(i_617) * 1.8)))))), "\" r=\"0.45\" fill=\"#45474c\"/><circle cx=\"3.1\" cy=\"", ToStr(Call(f1_42, V.Undef, ((V)((5.4 + (ToNum(i_617) * 1.8)))))), "\" r=\"0.45\" fill=\"#45474c\"/>")));
}, 1, "", true)), "join", ref _mc610[40], ((V)("")))).S(string.Concat("<circle cx=\"2.2\" cy=\"11.6\" r=\"1.1\" fill=\"none\" stroke=\"#55575c\" stroke-width=\"0.35\"/>", "")).End()))), ((V)(0.3))))));
return Lit(ref _sh[24], _ln[24], DEF11_49, s_597, InvokeC(C_596, "bb", ref _mc610[41], ((V)(4D))));
return default;
}, 1, "", true), ref _ic619[46]);
return D_560;
return default;
}, 1, "", true), ref _ic72[47]);
SetC(N_13, "spk11", Fn((V _arrowThis627, int _argc620, V S_626, V _a623, V _a624, V _a625, V[] _rest621) => {
IC[] _ic696 = _ic;
V on_628 = default;
V WAL_629 = default;
V D_630 = default;
V fF_631 = default;
V fS_632 = default;
V fC_633 = default;
V fW_634 = default;
on_628 = Call(isPlay_38, V.Undef, S_626);
WAL_629 = ((V)("#7a4724"));
D_630 = Lit(ref _sh[25], _ln[25], ((V)(150D)), ((V)(70D)), Fn((V _arrowThis641, int _argc635, V _a637, V _a638, V _a639, V _a640, V[] _rest636) => {
return Arr();
}, 0, "build", true));
fF_631 = ((V)(JsStrBuf.Begin().V(Add(Add(Call(baffle_59, V.Undef, ((V)(15D)), ((V)(24D))), Call(twt_58, V.Undef, ((V)(7.5)), ((V)(5D)), ((V)(2.4)))), Call(woof_57, V.Undef, ((V)(7.5)), ((V)(14.2)), ((V)(5.4)), on_628, ((V)(0D))))).S(string.Concat("<rect x=\"5\" y=\"20.8\" width=\"5\" height=\"1.4\" rx=\"0.7\" fill=\"#000000\"/><text x=\"7.5\" y=\"23.4\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"0.75\" fill=\"#9a9da2\" letter-spacing=\"0.3\">ARIA</text>")).End()));
fS_632 = Add(Add(Call(baffle_59, V.Undef, ((V)(10D)), ((V)(16D))), Call(twt_58, V.Undef, ((V)(5D)), ((V)(4D)), ((V)(1.8)))), Call(woof_57, V.Undef, ((V)(5D)), ((V)(10.6)), ((V)(3.7)), on_628, ((V)(0.3))));
fC_633 = ((V)(JsStrBuf.Begin().V(Add(Add(Add(Call(baffle_59, V.Undef, ((V)(36D)), ((V)(11D))), Call(woof_57, V.Undef, ((V)(8D)), ((V)(5.5)), ((V)(4.2)), on_628, ((V)(0.1)))), Call(twt_58, V.Undef, ((V)(18D)), ((V)(5.5)), ((V)(2.2)))), Call(woof_57, V.Undef, ((V)(28D)), ((V)(5.5)), ((V)(4.2)), on_628, ((V)(0.2))))).S(string.Concat("<text x=\"18\" y=\"10.2\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"0.75\" fill=\"#9a9da2\" letter-spacing=\"0.3\">ARIA</text>")).End()));
fW_634 = ((V)(JsStrBuf.Begin().V(Add(Call(baffle_59, V.Undef, ((V)(24D)), ((V)(26D)), ((V)("#1b1b1e"))), Call(woof_57, V.Undef, ((V)(12D)), ((V)(12D)), ((V)(9.6)), on_628, ((V)(0.05))))).S(string.Concat("<rect x=\"7\" y=\"23\" width=\"10\" height=\"1.6\" rx=\"0.8\" fill=\"#000000\"/><text x=\"12\" y=\"2.4\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"1\" fill=\"#7c7f84\" letter-spacing=\"0.6\">SUB 10</text><circle cx=\"21\" cy=\"24\" r=\"0.4\" fill=\"", (Truthy(on_628) ? "#3fa8ff" : "#2a4a6a"), "\"/>")).End()));
SetC(D_630, "fx", Fn((V _arrowThis649, int _argc642, V ctx_648, V _a645, V _a646, V _a647, V[] _rest643) => {
MC[] _mc687 = _mc;
V C_650 = default;
V L_651 = default;
V stand_652 = default;
V wbox_653 = default;
C_650 = Call(cam_17, V.Undef, ctx_648);
L_651 = Arr();
stand_652 = Fn((V _arrowThis663, int _argc654, V x_660, V z_661, V h_662, V _a659, V[] _rest655) => {
return Add(Add(Add(Call(shadow_21, V.Undef, C_650, x_660, z_661, ((V)(10D)), ((V)(10D)), ((V)(0.7))), Call(box3_18, V.Undef, C_650, Lit(ref _sh[26], _ln[26], Arr(x_660, ((V)(0D)), z_661), ((V)(14D)), ((V)(1.4)), ((V)(14D)), ((V)(1D)), ((V)("#1c1c1f")), ((V)(0.3)), ((V)(0.3))))), Call(cyl3_19, V.Undef, C_650, Arr(x_660, ((V)(1.4)), z_661), Arr(x_660, ((V)((ToNum(h_662) - 1.2))), z_661), ((V)(1.6)), ((V)("#2c2d31")), Lit(ref _sh[27], _ln[27], ((V)("metal")), ((V)(0.3))))), Call(box3_18, V.Undef, C_650, Lit(ref _sh[28], _ln[28], Arr(x_660, ((V)((ToNum(h_662) - 1.2))), z_661), ((V)(12D)), ((V)(1.2)), ((V)(14D)), ((V)(0.8)), ((V)("#1c1c1f")), ((V)(0.3)))));
}, 3, "", true);
wbox_653 = Fn((V _arrowThis677, int _argc664, V x_670, V y_671, V z_672, V w_673, V[] _rest665) => {
V h_674 = default;
V d_675 = default;
V f_676 = default;
h_674 = (_argc664 > 4 ? _rest665[0] : V.Undef);
d_675 = (_argc664 > 5 ? _rest665[1] : V.Undef);
f_676 = (_argc664 > 6 ? _rest665[2] : V.Undef);
return Call(box3_18, V.Undef, C_650, Lit(ref _sh[30], _ln[30], Arr(x_670, y_671, z_672), w_673, h_674, d_675, ((V)(1D)), WAL_629, ((V)("wood")), ((V)(0.35)), Lit(ref _sh[29], _ln[29], f_676), ((V)("#2a1608")), ((V)(0.4))));
}, 7, "", true);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc687[44], Fn((V _arrowThis685, int _argc678, V sg_684, V _a681, V _a682, V _a683, V[] _rest679) => {
MC[] _mc686 = _mc;
PushC(L_651, ref _mc686[42], Lit(ref _sh[31], _ln[31], Arr(((V)((ToNum(sg_684) * 42D))), ((V)(30D)), ((V)((-2D)))), Add(Call(stand_652, V.Undef, ((V)((ToNum(sg_684) * 42D))), ((V)((-2D))), ((V)(26D))), Call(wbox_653, V.Undef, ((V)((ToNum(sg_684) * 42D))), ((V)(26D)), ((V)((-2D))), ((V)(15D)), ((V)(24D)), ((V)(18D)), fF_631))));
PushC(L_651, ref _mc686[43], Lit(ref _sh[32], _ln[32], Arr(((V)((ToNum(sg_684) * 64D))), ((V)(36D)), ((V)((-24D)))), Add(Call(stand_652, V.Undef, ((V)((ToNum(sg_684) * 64D))), ((V)((-24D))), ((V)(36D))), Call(wbox_653, V.Undef, ((V)((ToNum(sg_684) * 64D))), ((V)(36D)), ((V)((-24D))), ((V)(10D)), ((V)(16D)), ((V)(10D)), fS_632))));
return default;
}, 1, "", true));
PushC(L_651, ref _mc687[47], Lit(ref _sh[34], _ln[34], Arr(((V)(0D)), ((V)(6D)), ((V)(16D))), Add(Add(Call(shadow_21, V.Undef, C_650, ((V)(0D)), ((V)(16D)), ((V)(22D)), ((V)(9D)), ((V)(0.75))), InvokeC(InvokeC(Arr(((V)((-14D))), ((V)(14D))), "map", ref _mc687[45], Fn((V _arrowThis695, int _argc688, V x_694, V _a691, V _a692, V _a693, V[] _rest689) => {
return Call(cyl3_19, V.Undef, C_650, Arr(x_694, ((V)(0D)), ((V)(16D))), Arr(x_694, ((V)(1.2)), ((V)(16D))), ((V)(1.2)), ((V)("#151517")), Lit(ref _sh[33], _ln[33], ((V)("matte")), ((V)(0D))));
}, 1, "", true)), "join", ref _mc687[46], ((V)("")))), Call(wbox_653, V.Undef, ((V)(0D)), ((V)(1.2)), ((V)(16D)), ((V)(36D)), ((V)(11D)), ((V)(15D)), fC_633))));
PushC(L_651, ref _mc687[48], Lit(ref _sh[37], _ln[37], Arr(((V)(0D)), ((V)(13D)), ((V)((-20D)))), Add(Call(shadow_21, V.Undef, C_650, ((V)(0D)), ((V)((-20D))), ((V)(17D)), ((V)(15D)), ((V)(0.8))), Call(box3_18, V.Undef, C_650, Lit(ref _sh[36], _ln[36], Arr(((V)(0D)), ((V)(1.4)), ((V)((-20D)))), ((V)(24D)), ((V)(26D)), ((V)(24D)), ((V)(1.6)), ((V)("#1d1d20")), ((V)("noise")), ((V)(0.2)), Lit(ref _sh[35], _ln[35], fW_634), ((V)("#060607")), ((V)(0.45)), ((V)(0.2)))))));
return Lit(ref _sh[38], _ln[38], DEF11_49, Call(zsort_51, V.Undef, C_650, L_651), InvokeC(C_650, "bb", ref _mc687[49], ((V)(4D))));
return default;
}, 1, "", true), ref _ic696[48]);
return D_630;
return default;
}, 1, "", true), ref _ic72[49]);
cart11_69 = Fn((V _arrowThis705, int _argc697, V S_703, V R_704, V _a701, V _a702, V[] _rest698) => {
IC[] _ic1105 = _ic;
V on_706 = default;
double W_707 = 0;
double Dd_708 = 0;
double Y0_709 = 0;
double BH_710 = 0;
double Y1_711 = 0;
double GH_712 = 0;
double Y2_713 = 0;
double RH_714 = 0;
double GW_715 = 0;
double GD_716 = 0;
V BODY_717 = default;
V GOLD_718 = default;
V POST_719 = default;
V MET_720 = default;
V KET_721 = default;
V D_722 = default;
V curl_723 = default;
V corners_724 = default;
V crown_725 = default;
V fK_726 = default;
V fR_727 = default;
V sideD_728 = default;
V bulbs_729 = default;
V awn_730 = default;
V roofD_731 = default;
V signF_732 = default;
V wheel_733 = default;
V kettle_734 = default;
on_706 = Call(isPlay_38, V.Undef, S_703);
W_707 = 62D;
Dd_708 = 36D;
Y0_709 = 14D;
BH_710 = 30D;
Y1_711 = (Y0_709 + BH_710);
GH_712 = 40D;
Y2_713 = (Y1_711 + GH_712);
RH_714 = 5D;
GW_715 = 58D;
GD_716 = 32D;
BODY_717 = ((V)((Truthy(R_704) ? "#6d1226" : "#c4222b")));
GOLD_718 = ((V)("#d4a640"));
POST_719 = (Truthy(R_704) ? GOLD_718 : ((V)("#c4222b")));
MET_720 = (Truthy(R_704) ? GOLD_718 : ((V)("#c9ced3")));
KET_721 = ((V)((Truthy(R_704) ? "#d79a3c" : "#c9ced3")));
D_722 = Lit(ref _sh[39], _ln[39], ((V)(96D)), ((V)(50D)), Fn((V _arrowThis741, int _argc735, V _a737, V _a738, V _a739, V _a740, V[] _rest736) => {
return Arr();
}, 0, "build", true));
curl_723 = Fn((V _arrowThis753, int _argc742, V x_748, V y_749, V sx_750, V sy_751, V[] _rest743) => {
V c_752 = default;
c_752 = (_argc742 > 4 ? _rest743[0] : V.Undef);
return ((V)(string.Concat("<path transform=\"translate(", ToStr(x_748), " ", ToStr(y_749), ") scale(", ToStr(sx_750), " ", ToStr(sy_751), ")\" d=\"M0 0c3 -0.4 5 1.2 4.6 3.4c-0.3 1.6 -2.4 1.8 -2.6 0.5c-0.1 -0.8 0.9 -1.1 1.2 -0.5\" stroke=\"", ToStr(c_752), "\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/>")));
}, 5, "", true);
corners_724 = Fn((V _arrowThis763, int _argc754, V w_760, V h_761, V c_762, V _a759, V[] _rest755) => {
return Add(Add(Add(Call(curl_723, V.Undef, ((V)(3.4)), ((V)(3.4)), ((V)(1D)), ((V)(1D)), c_762), Call(curl_723, V.Undef, ((V)((ToNum(w_760) - 3.4))), ((V)(3.4)), ((V)((-1D))), ((V)(1D)), c_762)), Call(curl_723, V.Undef, ((V)(3.4)), ((V)((ToNum(h_761) - 3.4))), ((V)(1D)), ((V)((-1D))), c_762)), Call(curl_723, V.Undef, ((V)((ToNum(w_760) - 3.4))), ((V)((ToNum(h_761) - 3.4))), ((V)((-1D))), ((V)((-1D))), c_762));
}, 3, "", true);
crown_725 = Fn((V _arrowThis773, int _argc764, V cx_770, V cy_771, V s_772, V _a769, V[] _rest765) => {
return ((V)(string.Concat("<path transform=\"translate(", ToStr(cx_770), " ", ToStr(cy_771), ") scale(", ToStr(s_772), ")\" d=\"M-5 2L-6 -3L-3 0L0 -4L3 0L6 -3L5 2Z\" fill=\"", ToStr(GOLD_718), "\" stroke=\"#8a6420\" stroke-width=\"0.3\"/>")));
}, 3, "", true);
fK_726 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"2.4\" y=\"2.4\" width=\"57.2\" height=\"25.2\" rx=\"2\" fill=\"none\" stroke=\"#f6efe0\" stroke-width=\"0.7\"/><rect x=\"3.6\" y=\"3.6\" width=\"54.8\" height=\"22.8\" rx=\"1.4\" fill=\"none\" stroke=\"#f6efe0\" stroke-opacity=\"0.55\" stroke-width=\"0.3\"/>", "")).V(Call(corners_724, V.Undef, ((V)(W_707)), ((V)(BH_710)), ((V)("#f6efe0")))).S(string.Concat("<ellipse cx=\"31\" cy=\"15\" rx=\"19\" ry=\"8.6\" fill=\"#f7f0de\" stroke=\"#d9b45a\" stroke-width=\"0.8\"/><ellipse cx=\"31\" cy=\"15\" rx=\"17.4\" ry=\"7.1\" fill=\"none\" stroke=\"#c4222b\" stroke-width=\"0.35\"/><text x=\"31\" y=\"9.9\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"1.4\" letter-spacing=\"0.5\" fill=\"#8a6a3a\">\u2605 FRESH \u2605</text>")).S(string.Concat("<text x=\"31\" y=\"15\" text-anchor=\"middle\" font-family=\"Georgia,'Times New Roman',serif\" font-style=\"italic\" font-weight=\"700\" font-size=\"5\" fill=\"#b81d26\">Kettle</text><text x=\"31\" y=\"20.2\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"3.6\" letter-spacing=\"1.4\" fill=\"#2b1a10\">CORN</text>")).End()));
fR_727 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"2\" y=\"2\" width=\"58\" height=\"26\" rx=\"1\" fill=\"none\" stroke=\"#e8c463\" stroke-width=\"1\"/><rect x=\"3.6\" y=\"3.6\" width=\"54.8\" height=\"22.8\" fill=\"none\" stroke=\"#e8c463\" stroke-opacity=\"0.6\" stroke-width=\"0.35\"/>", "")).V(Call(corners_724, V.Undef, ((V)(W_707)), ((V)(BH_710)), ((V)("#e8c463")))).V(Call(crown_725, V.Undef, ((V)(31D)), ((V)(9.6)), ((V)(0.62)))).S(string.Concat("<text x=\"31\" y=\"17\" text-anchor=\"middle\" font-family=\"Georgia,'Times New Roman',serif\" font-weight=\"700\" font-size=\"4.6\" letter-spacing=\"0.8\" fill=\"#f2d27a\">ROYAL</text><text x=\"31\" y=\"22.2\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"2.6\" letter-spacing=\"1.6\" fill=\"#e8c463\">POPCORN</text>")).End()));
sideD_728 = Fn((V _arrowThis781, int _argc774, V w_780, V _a777, V _a778, V _a779, V[] _rest775) => {
return ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"2.4\" y=\"2.4\" width=\"", NumStr((ToNum(w_780) - 4.8)), "\" height=\"25.2\" rx=\"", NumStr((Truthy(R_704) ? 1D : 2D)), "\" fill=\"none\" stroke=\"", (Truthy(R_704) ? "#e8c463" : "#f6efe0"), "\" stroke-width=\"", NumStr((Truthy(R_704) ? 0.9 : 0.7)), "\"/>")).V(Call(corners_724, V.Undef, w_780, ((V)(BH_710)), ((V)((Truthy(R_704) ? "#e8c463" : "#f6efe0"))))).V((Truthy(R_704) ? Call(crown_725, V.Undef, ((V)((ToNum(w_780) / 2D))), ((V)(15D)), ((V)(0.7))) : ((V)(string.Concat("<circle cx=\"", NumStr((ToNum(w_780) / 2D)), "\" cy=\"15\" r=\"5\" fill=\"#f7f0de\" stroke=\"#d9b45a\" stroke-width=\"0.6\"/><text x=\"", NumStr((ToNum(w_780) / 2D)), "\" y=\"16.4\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"3.4\" fill=\"#b81d26\">\u2605</text>"))))).End()));
}, 1, "", true);
bulbs_729 = Fn((V _arrowThis792, int _argc782, V w_788, V y_789, V n_790, V off_791, V[] _rest783) => {
MC[] _mc803 = _mc;
return InvokeC(Call(rep_44, V.Undef, n_790, Fn((V _arrowThis800, int _argc793, V i_799, V _a796, V _a797, V _a798, V[] _rest794) => {
V x_801 = default;
x_801 = Call(f1_42, V.Undef, ((V)((2D + (((ToNum(w_788) - 4D) * ToNum(i_799)) / (ToNum(n_790) - 1D))))));
return ((V)(string.Concat("<circle cx=\"", ToStr(x_801), "\" cy=\"", ToStr(y_789), "\" r=\"1.4\" fill=\"#ffcf5a\" opacity=\"0.35\"/><circle cx=\"", ToStr(x_801), "\" cy=\"", ToStr(y_789), "\" r=\"0.75\" fill=\"#fff6c8\">", ToStr((Truthy(on_706) ? Call(an_39, V.Undef, ((V)("fill-opacity")), ((V)("1;0.25;1")), ((V)(0.9)), ((V)(((-(ToNum(Add(i_799, (off_791 is var _t802 && Truthy(_t802) ? _t802 : ((V)(0D))))) % 6D)) * 0.15)))) : ((V)("")))), "</circle>")));
return default;
}, 1, "", true)), "join", ref _mc803[50], ((V)("")));
}, 4, "", true);
awn_730 = Fn((V _arrowThis811, int _argc804, V w_810, V _a807, V _a808, V _a809, V[] _rest805) => {
MC[] _mc822 = _mc;
double n_812 = 0;
double sw_813 = 0;
n_812 = Round((ToNum(w_810) / 4D));
sw_813 = (ToNum(w_810) / n_812);
return ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_44, V.Undef, ((V)(n_812)), Fn((V _arrowThis821, int _argc814, V i_820, V _a817, V _a818, V _a819, V[] _rest815) => {
return ((V)((NumTruthy((ToNum(i_820) % 2D)) ? string.Concat("<rect x=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(i_820) * sw_813))))), "\" width=\"", ToStr(Call(f1_42, V.Undef, ((V)(sw_813)))), "\" height=\"", NumStr(RH_714), "\" fill=\"#f6efe2\"/><path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(i_820) * sw_813))))), " ", NumStr(RH_714), "a", ToStr(Call(f1_42, V.Undef, ((V)((sw_813 / 2D))))), " ", ToStr(Call(f1_42, V.Undef, ((V)((sw_813 / 2D))))), " 0 0 0 ", ToStr(Call(f1_42, V.Undef, ((V)(sw_813)))), " 0Z\" fill=\"#f6efe2\"/>") : string.Concat("<path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(i_820) * sw_813))))), " ", NumStr(RH_714), "a", ToStr(Call(f1_42, V.Undef, ((V)((sw_813 / 2D))))), " ", ToStr(Call(f1_42, V.Undef, ((V)((sw_813 / 2D))))), " 0 0 0 ", ToStr(Call(f1_42, V.Undef, ((V)(sw_813)))), " 0Z\" fill=\"#c4222b\"/>"))));
}, 1, "", true)), "join", ref _mc822[51], ((V)("")))).S(string.Concat("<path d=\"M0 0.3H", ToStr(w_810), "\" stroke=\"#ffffff\" stroke-opacity=\"0.5\" stroke-width=\"0.4\"/>")).End()));
return default;
}, 1, "", true);
roofD_731 = Fn((V _arrowThis830, int _argc823, V w_829, V _a826, V _a827, V _a828, V[] _rest824) => {
return (Truthy(R_704) ? ((V)(JsStrBuf.Begin().S(string.Concat("<rect width=\"", ToStr(w_829), "\" height=\"", NumStr(RH_714), "\" fill=\"url(#m10v)\"/>")).V(Call(bulbs_729, V.Undef, w_829, ((V)((RH_714 / 2D))), ((V)(Round((ToNum(w_829) / 5D)))))).End())) : Call(awn_730, V.Undef, w_829));
}, 1, "", true);
signF_732 = ((V)((Truthy(R_704) ? JsStrBuf.Begin().S(string.Concat("<rect x=\"0.8\" y=\"0.8\" width=\"42.4\" height=\"10.4\" rx=\"1\" fill=\"none\" stroke=\"#e8c463\" stroke-width=\"0.8\"/>", "")).V(Call(bulbs_729, V.Undef, ((V)(44D)), ((V)(0.9)), ((V)(12D)))).S(string.Concat("<text x=\"22\" y=\"8\" text-anchor=\"middle\" font-family=\"Georgia,'Times New Roman',serif\" font-weight=\"700\" font-size=\"4.4\" letter-spacing=\"0.6\" fill=\"#f2d27a\">Grand Cinema</text>", "")).End() : string.Concat("<rect x=\"0.8\" y=\"0.8\" width=\"42.4\" height=\"10.4\" rx=\"1.6\" fill=\"none\" stroke=\"#c4222b\" stroke-width=\"0.8\"/><text x=\"22\" y=\"7.4\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"4.6\" letter-spacing=\"0.8\" fill=\"#c4222b\">KETTLE CORN</text><text x=\"22\" y=\"10.1\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"1.4\" letter-spacing=\"0.8\" fill=\"#6a4a2a\">HOT \u00b7 SWEET \u00b7 SALTY</text>"))));
wheel_733 = Fn((V _arrowThis840, int _argc831, V C_837, V xw_838, V sg_839, V _a836, V[] _rest832) => {
MC[] _mc860 = _mc;
double Rw_841 = 0;
double yc_842 = 0;
double zc_843 = 0;
V U_844 = default;
V V_845 = default;
V tyre_846 = default;
V rim_847 = default;
double ns_848 = 0;
V spk_849 = default;
V ring_850 = default;
Rw_841 = 17D;
yc_842 = 17D;
zc_843 = (-5D);
U_844 = Arr(((V)(0D)), ((V)(0D)), ((V)((-ToNum(sg_839)))));
V_845 = Arr(((V)(0D)), ((V)((-1D))), ((V)(0D)));
tyre_846 = ((V)((Truthy(R_704) ? "#2a1c10" : "#1d1b1a")));
rim_847 = (Truthy(R_704) ? GOLD_718 : ((V)("#c4222b")));
ns_848 = (Truthy(R_704) ? 16D : 12D);
spk_849 = InvokeC(Call(rep_44, V.Undef, ((V)(ns_848)), Fn((V _arrowThis858, int _argc851, V i_857, V _a854, V _a855, V _a856, V[] _rest852) => {
double a_859 = 0;
a_859 = (((ToNum(i_857) / ns_848) * 2D) * PI_14);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)((2.6 * FdLibm.Cos(a_859)))))), " ", ToStr(Call(f1_42, V.Undef, ((V)((2.6 * FdLibm.Sin(a_859)))))), "L", ToStr(Call(f1_42, V.Undef, ((V)(((Rw_841 - 2D) * FdLibm.Cos(a_859)))))), " ", ToStr(Call(f1_42, V.Undef, ((V)(((Rw_841 - 2D) * FdLibm.Sin(a_859)))))), "\" stroke=\"", ToStr(rim_847), "\" stroke-width=\"", NumStr((Truthy(R_704) ? 0.8 : 1.05)), "\" stroke-linecap=\"round\"/>")));
return default;
}, 1, "", true)), "join", ref _mc860[52], ((V)("")));
ring_850 = Fn((V _arrowThis869, int _argc861, V c1_867, V c2_868, V _a865, V _a866, V[] _rest862) => {
return ((V)(string.Concat("<circle r=\"", NumStr(Rw_841), "\" fill=\"none\" stroke=\"", ToStr(c1_867), "\" stroke-width=\"2.4\"/><circle r=\"", NumStr((Rw_841 - 1.7)), "\" fill=\"none\" stroke=\"", ToStr(c2_868), "\" stroke-width=\"1.3\"/>")));
}, 2, "", true);
return ((V)(string.Concat(string.Concat("<g transform=\"", ToStr(Call(FR_23, V.Undef, C_837, Arr(((V)((ToNum(xw_838) - (ToNum(sg_839) * 1.3)))), ((V)(yc_842)), ((V)(zc_843))), U_844, V_845)), "\">", ToStr(Call(ring_850, V.Undef, Call(shade_12, V.Undef, tyre_846, ((V)(0.7))), Call(shade_12, V.Undef, rim_847, ((V)(0.55))))), "</g><g transform=\"", ToStr(Call(FR_23, V.Undef, C_837, Arr(Add(xw_838, ((V)((ToNum(sg_839) * 1.3)))), ((V)(yc_842)), ((V)(zc_843))), U_844, V_845)), "\">", ToStr(Call(ring_850, V.Undef, tyre_846, rim_847)), ToStr(spk_849), (Truthy(R_704) ? string.Concat("<circle r=\"", NumStr((Rw_841 * 0.55)), "\" fill=\"none\" stroke=\"", ToStr(GOLD_718), "\" stroke-width=\"0.6\"/>") : "")), string.Concat("<circle r=\"3\" fill=\"", ToStr((Truthy(R_704) ? GOLD_718 : ((V)("#d6b04a")))), "\" stroke=\"#7a5a1a\" stroke-width=\"0.3\"/><circle r=\"1.1\" fill=\"", (Truthy(R_704) ? "#6d1226" : "#8a6a2a"), "\"/><path d=\"M", NumStr(((-Rw_841) + 0.6)), " -2A", NumStr(Rw_841), " ", NumStr(Rw_841), " 0 0 1 -2 ", NumStr(((-Rw_841) + 0.6)), "\" stroke=\"#ffffff\" stroke-opacity=\"0.3\" stroke-width=\"0.6\" fill=\"none\"/></g>"))));
return default;
}, 3, "", true);
kettle_734 = Fn((V _arrowThis878, int _argc870, V C_876, V t_877, V _a874, V _a875, V[] _rest871) => {
MC[] _mc899 = _mc;
Tup P0_879 = default;
V rot_880 = default;
V b_881 = default;
V a_882 = default;
P0_879 = new Tup(((V)(0D)), ((V)((Y2_713 - 12D))), ((V)(0D)));
rot_880 = FnTup((V _arrowThis890, int _argc883, V q_889, V _a886, V _a887, V _a888, V[] _rest884) => {
return new Tup(GetI(q_889, 0), ((V)((ToNum(Add(P0_879.Get(1), ((V)((ToNum(GetI(q_889, 1)) * FdLibm.Cos(ToNum(t_877))))))) - (ToNum(GetI(q_889, 2)) * FdLibm.Sin(ToNum(t_877)))))), Add(Add(P0_879.Get(2), ((V)((ToNum(GetI(q_889, 1)) * FdLibm.Sin(ToNum(t_877)))))), ((V)((ToNum(GetI(q_889, 2)) * FdLibm.Cos(ToNum(t_877)))))));
}, 1, "", true);
b_881 = Call(rot_880, V.Undef, Arr(((V)(0D)), ((V)((-14D))), ((V)(0D))));
a_882 = Call(rot_880, V.Undef, Arr(((V)(0D)), ((V)((-3D))), ((V)(0D))));
return Add(Add(Add(InvokeC(InvokeC(Arr(((V)((-11.4))), ((V)(11.4))), "map", ref _mc899[53], Fn((V _arrowThis898, int _argc891, V x_897, V _a894, V _a895, V _a896, V[] _rest892) => {
return Call(cyl3_19, V.Undef, C_876, Arr(x_897, ((V)(Y2_713)), ((V)(0D))), Arr(x_897, ((V)((Y2_713 - 12D))), ((V)(0D))), ((V)(0.55)), MET_720, Lit(ref _sh[40], _ln[40], ((V)("metal")), ((V)(0.25))));
}, 1, "", true)), "join", ref _mc899[54], ((V)(""))), Call(cyl3_19, V.Undef, C_876, Arr(((V)((-11.6))), ((V)((Y2_713 - 12D))), ((V)(0D))), Arr(((V)(11.6)), ((V)((Y2_713 - 12D))), ((V)(0D))), ((V)(0.7)), MET_720, Lit(ref _sh[41], _ln[41], ((V)("metal")), ((V)(0.25))))), Call(cyl3_19, V.Undef, C_876, b_881, a_882, ((V)(6.2)), KET_721, Lit(ref _sh[42], _ln[42], ((V)(10.4)), ((V)("metal")), ((V)(0.4)), Fn((V _arrowThis907, int _argc900, V cr_906, V _a903, V _a904, V _a905, V[] _rest901) => {
MC[] _mc916 = _mc;
return ((V)(JsStrBuf.Begin().S(string.Concat("<circle r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(cr_906) * 0.92))))), "\" fill=\"#6a4a22\"/><circle r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(cr_906) * 0.92))))), "\" fill=\"url(#m10in)\"/>")).V(InvokeC(Call(rep_44, V.Undef, ((V)(9D)), Fn((V _arrowThis915, int _argc908, V i_914, V _a911, V _a912, V _a913, V[] _rest909) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_42, V.Undef, ((V)((((FdLibm.Cos((ToNum(i_914) * 2.4)) * ToNum(cr_906)) * 0.55) * (((ToNum(i_914) % 3D) / 3D) + 0.3)))))), "\" cy=\"", ToStr(Call(f1_42, V.Undef, ((V)((((FdLibm.Sin((ToNum(i_914) * 2.4)) * ToNum(cr_906)) * 0.55) * (((ToNum(i_914) % 3D) / 3D) + 0.3)))))), "\" r=\"0.9\" fill=\"", (NumTruthy((ToNum(i_914) % 2D)) ? "#fff4d6" : "#e8b44a"), "\"/>")));
}, 1, "", true)), "join", ref _mc916[55], ((V)("")))).End()));
}, 1, "cap", true)))), Call(cyl3_19, V.Undef, C_876, Call(rot_880, V.Undef, Arr(((V)(0D)), ((V)((-2.6))), ((V)((-4D))))), Call(rot_880, V.Undef, Arr(((V)(0D)), ((V)((-1.4))), ((V)((-4D))))), ((V)(4.6)), KET_721, Lit(ref _sh[43], _ln[43], ((V)("metal")), ((V)(0.3)))));
return default;
}, 2, "", true);
SetC(D_722, "fx", Fn((V _arrowThis924, int _argc917, V ctx_923, V _a920, V _a921, V _a922, V[] _rest918) => {
MC[] _mc944 = _mc;
IC[] _ic990 = _ic;
V C_925 = default;
V s_926 = default;
V after_927 = default;
V wh_928 = default;
double hx_929 = 0;
double hy_930 = 0;
V handle_931 = default;
V G_932 = default;
V posts_933 = default;
V c0_934 = default;
V lp_935 = default;
C_925 = Call(cam_17, V.Undef, ctx_923);
s_926 = Call(shadow_21, V.Undef, C_925, ((V)(0D)), ((V)(0D)), ((V)(44D)), ((V)(28D)), ((V)(0.85)));
after_927 = Arr();
wh_928 = InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc944[56], Fn((V _arrowThis943, int _argc936, V sg_942, V _a939, V _a940, V _a941, V[] _rest937) => {
return Lit(ref _sh[44], _ln[44], sg_942, Call(wheel_733, V.Undef, C_925, ((V)((ToNum(sg_942) * ((W_707 / 2D) + 2.6)))), sg_942));
}, 1, "", true));
InvokeC(wh_928, "forEach", ref _mc944[58], Fn((V _arrowThis952, int _argc945, V w_951, V _a948, V _a949, V _a950, V[] _rest946) => {
MC[] _mc954 = _mc;
IC[] _ic953 = _ic;
if (Truthy(Call(vis_28, V.Undef, C_925, Arr(GetC(w_951, "sg", ref _ic953[50]), ((V)(0D)), ((V)(0D)))))) {
PushC(after_927, ref _mc954[57], GetC(w_951, "s", ref _ic953[51]));
} else {
s_926 = Add(s_926, GetC(w_951, "s", ref _ic953[52]));
}
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc944[59], Fn((V _arrowThis962, int _argc955, V sg_961, V _a958, V _a959, V _a960, V[] _rest956) => {
return (s_926 = Add(s_926, Add(Call(cyl3_19, V.Undef, C_925, Arr(((V)((ToNum(sg_961) * ((W_707 / 2D) - 5D)))), ((V)(0.8)), ((V)(((Dd_708 / 2D) - 4D)))), Arr(((V)((ToNum(sg_961) * ((W_707 / 2D) - 5D)))), ((V)(Y0_709)), ((V)(((Dd_708 / 2D) - 4D)))), ((V)(1.1)), MET_720, Lit(ref _sh[45], _ln[45], ((V)((Truthy(R_704) ? "metal" : "chrome"))), ((V)(0.25)))), Call(cyl3_19, V.Undef, C_925, Arr(((V)((ToNum(sg_961) * ((W_707 / 2D) - 5D)))), ((V)(0D)), ((V)(((Dd_708 / 2D) - 4D)))), Arr(((V)((ToNum(sg_961) * ((W_707 / 2D) - 5D)))), ((V)(1.2)), ((V)(((Dd_708 / 2D) - 4D)))), ((V)(2D)), ((V)("#2a2a2c")), Lit(ref _sh[46], _ln[46], ((V)("matte")), ((V)(0.25)))))));
}, 1, "", true));
hx_929 = (((-W_707) / 2D) - 12D);
hy_930 = (Y1_711 - 2D);
handle_931 = Add(InvokeC(InvokeC(Arr(((V)((-10D))), ((V)(10D))), "map", ref _mc944[60], Fn((V _arrowThis970, int _argc963, V z_969, V _a966, V _a967, V _a968, V[] _rest964) => {
return Call(cyl3_19, V.Undef, C_925, Arr(((V)((((-W_707) / 2D) + 0.5))), ((V)((Y1_711 - 7D))), z_969), Arr(((V)(hx_929)), ((V)(hy_930)), z_969), ((V)(0.9)), MET_720, Lit(ref _sh[47], _ln[47], ((V)((Truthy(R_704) ? "metal" : "chrome"))), ((V)(0.25))));
}, 1, "", true)), "join", ref _mc944[61], ((V)(""))), Call(cyl3_19, V.Undef, C_925, Arr(((V)(hx_929)), ((V)(hy_930)), ((V)((-11.6)))), Arr(((V)(hx_929)), ((V)(hy_930)), ((V)(11.6))), ((V)(1.2)), ((V)((Truthy(R_704) ? "#3a1a10" : "#1d1d1f"))), Lit(ref _sh[48], _ln[48], ((V)("matte")), ((V)(0.3)))));
if (Truthy(Call(vis_28, V.Undef, C_925, Arr(((V)((-1D))), ((V)(0D)), ((V)(0D)))))) {
PushC(after_927, ref _mc944[62], handle_931);
} else {
s_926 = Add(s_926, handle_931);
}
s_926 = Add(s_926, Call(box3_18, V.Undef, C_925, Lit(ref _sh[49], _ln[49], Arr(((V)(0D)), ((V)((Y0_709 - 2D))), ((V)(0D))), ((V)((W_707 + 2D))), ((V)(2.2)), ((V)((Dd_708 + 2D))), ((V)(1.6)), (Truthy(R_704) ? GOLD_718 : ((V)("#d9dde0"))), ((V)("brush")), ((V)(0.8)), ((V)(0.3)))));
s_926 = Add(s_926, Call(box3_18, V.Undef, C_925, Lit(ref _sh[51], _ln[51], Arr(((V)(0D)), ((V)(Y0_709)), ((V)(0D))), ((V)(W_707)), ((V)(BH_710)), ((V)(Dd_708)), ((V)(1.6)), BODY_717, ((V)((Truthy(R_704) ? 0.5 : 0.85))), Lit(ref _sh[50], _ln[50], (Truthy(R_704) ? fR_727 : fK_726), (Truthy(R_704) ? fR_727 : fK_726), Call(sideD_728, V.Undef, ((V)(Dd_708))), Call(sideD_728, V.Undef, ((V)(Dd_708)))), ((V)(0.45)))));
s_926 = Add(s_926, Call(box3_18, V.Undef, C_925, Lit(ref _sh[52], _ln[52], Arr(((V)(0D)), ((V)((Y1_711 - 0.4))), ((V)(0D))), ((V)((W_707 + 1.6))), ((V)(2D)), ((V)((Dd_708 + 1.6))), ((V)(1.6)), (Truthy(R_704) ? GOLD_718 : ((V)("#d9dde0"))), ((V)("brush")), ((V)(0.8)), ((V)(0.3)))));
s_926 = Add(s_926, InvokeC(after_927, "join", ref _mc944[63], ((V)(""))));
G_932 = Call(glassBox_56, V.Undef, C_925, Arr(((V)(0D)), ((V)((Y1_711 + 1.6))), ((V)(0D))), ((V)(GW_715)), ((V)((GH_712 - 1.6))), ((V)(GD_716)));
posts_933 = InvokeC(Arr(((V)((-1D))), ((V)(1D))), "flatMap", ref _mc944[65], Fn((V _arrowThis978, int _argc971, V sx_977, V _a974, V _a975, V _a976, V[] _rest972) => {
MC[] _mc989 = _mc;
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc989[64], Fn((V _arrowThis986, int _argc979, V sz_985, V _a982, V _a983, V _a984, V[] _rest980) => {
double x_987 = 0;
double z_988 = 0;
x_987 = ((ToNum(sx_977) * GW_715) / 2D);
z_988 = ((ToNum(sz_985) * GD_716) / 2D);
return Lit(ref _sh[54], _ln[54], Arr(((V)(x_987)), ((V)(Y1_711)), ((V)(z_988))), Add(Call(cyl3_19, V.Undef, C_925, Arr(((V)(x_987)), ((V)((Y1_711 + 1.6))), ((V)(z_988))), Arr(((V)(x_987)), ((V)(Y2_713)), ((V)(z_988))), ((V)((Truthy(R_704) ? 1.5 : 1.3))), POST_719, Lit(ref _sh[53], _ln[53], ((V)((Truthy(R_704) ? "metal" : "gloss"))), ((V)(0.3)))), (Truthy(R_704) ? Call(sph_20, V.Undef, C_925, Arr(((V)(x_987)), ((V)((Y1_711 + 2.4))), ((V)(z_988))), ((V)(1.9)), GOLD_718) : ((V)("")))));
return default;
}, 1, "", true));
}, 1, "", true));
c0_934 = Call(dot_36, V.Undef, Arr(((V)(0D)), ((V)(Y1_711)), ((V)(0D))), GetC(C_925, "v", ref _ic990[53]));
s_926 = Add(s_926, Add(GetC(G_932, "back", ref _ic990[54]), InvokeC(InvokeC(InvokeC(posts_933, "filter", ref _mc944[66], Fn((V _arrowThis1007, int _argc1000, V p_1006, V _a1003, V _a1004, V _a1005, V[] _rest1001) => {
IC[] _ic1008 = _ic;
return (Lt(Call(dot_36, V.Undef, GetC(p_1006, "q", ref _ic1008[56]), GetC(C_925, "v", ref _ic1008[57])), c0_934) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc944[67], Fn((V _arrowThis998, int _argc991, V p_997, V _a994, V _a995, V _a996, V[] _rest992) => {
IC[] _ic999 = _ic;
return GetC(p_997, "s", ref _ic999[55]);
}, 1, "", true)), "join", ref _mc944[68], ((V)("")))));
s_926 = Add(s_926, Call(heap_61, V.Undef, C_925, ((V)(0D)), ((V)(0D)), ((V)(((GW_715 / 2D) - 3D))), ((V)(((GD_716 / 2D) - 3D))), ((V)((Y1_711 + 1.6))), ((V)(10D)), ((V)(120D)), ((V)((Truthy(R_704) ? "rcart" : "kcart"))), ((V)(1.05))));
s_926 = Add(s_926, Call(box3_18, V.Undef, C_925, Lit(ref _sh[55], _ln[55], Arr(((V)(0D)), ((V)((Y2_713 - 6.5))), ((V)(0D))), ((V)(10D)), ((V)(6D)), ((V)(8D)), ((V)(1.2)), MET_720, ((V)("brush")), ((V)(0.5)), ((V)(0.3)))));
if (Truthy(on_706)) {
V R2_1009 = default;
V m0_1010 = default;
s_926 = Add(s_926, Call(loopF_52, V.Undef, InvokeC(Call(rep_44, V.Undef, ((V)(12D)), Fn((V _arrowThis1026, int _argc1019, V j_1025, V _a1022, V _a1023, V _a1024, V[] _rest1020) => {
return ((V)((0.23 * (1D - FdLibm.Cos((((2D * PI_14) * ToNum(j_1025)) / 12D))))));
}, 1, "", true)), "map", ref _mc944[69], Fn((V _arrowThis1018, int _argc1011, V t_1017, V _a1014, V _a1015, V _a1016, V[] _rest1012) => {
return Call(kettle_734, V.Undef, C_925, t_1017);
}, 1, "", true)), ((V)(2.4))));
R2_1009 = Call(rng_37, V.Undef, ((V)(string.Concat("pop", (Truthy(R_704) ? "r" : "k")))));
m0_1010 = InvokeC(C_925, "p", ref _mc944[70], ((V)(0D)), ((V)((Y2_713 - 16D))), ((V)(4D)));
s_926 = Add(s_926, InvokeC(Call(rep_44, V.Undef, ((V)(8D)), Fn((V _arrowThis1034, int _argc1027, V i_1033, V _a1030, V _a1031, V _a1032, V[] _rest1028) => {
MC[] _mc1039 = _mc;
IC[] _ic1040 = _ic;
V e_1035 = default;
V c_1036 = default;
double d_1037 = 0;
double b_1038 = 0;
e_1035 = InvokeC(C_925, "p", ref _mc1039[71], ((V)(((ToNum(Call(R2_1009, V.Undef)) - 0.5) * 40D))), ((V)(((Y1_711 + 5D) + (ToNum(Call(R2_1009, V.Undef)) * 3D)))), ((V)(((ToNum(Call(R2_1009, V.Undef)) - 0.5) * 20D))));
c_1036 = Arr(((V)(((ToNum(Add(GetI(m0_1010, 0), GetI(e_1035, 0))) / 2D) + ((ToNum(Call(R2_1009, V.Undef)) - 0.5) * 10D)))), ((V)(((Min(ToNum(GetI(m0_1010, 1)), ToNum(GetI(e_1035, 1))) - 5D) - (ToNum(Call(R2_1009, V.Undef)) * 6D)))));
d_1037 = (0.9 + (ToNum(Call(R2_1009, V.Undef)) * 0.5));
b_1038 = ((-ToNum(i_1033)) * 0.3);
return ((V)(string.Concat("<g opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;1;1;0\" keyTimes=\"0;0.08;0.85;1\" dur=\"", ToStr(Call(n4_43, V.Undef, ((V)(d_1037)))), "s\" begin=\"", ToStr(Call(n4_43, V.Undef, ((V)(b_1038)))), "s\" repeatCount=\"indefinite\"/><animateMotion dur=\"", ToStr(Call(n4_43, V.Undef, ((V)(d_1037)))), "s\" begin=\"", ToStr(Call(n4_43, V.Undef, ((V)(b_1038)))), "s\" repeatCount=\"indefinite\" path=\"M", ToStr(Call(P2_45, V.Undef, m0_1010)), "Q", ToStr(Call(P2_45, V.Undef, c_1036)), " ", ToStr(Call(P2_45, V.Undef, e_1035)), "\"/><g transform=\"scale(", ToStr(Call(n4_43, V.Undef, ((V)((ToNum(GetC(C_925, "k", ref _ic1040[58])) * 1.05))))), ")\"><g>", ToStr(Call(at_40, V.Undef, ((V)("rotate")), ((V)(string.Concat("0;", NumStr((GtN(Call(R2_1009, V.Undef), 0.5) ? 360D : (-360D)))))), ((V)((d_1037 * 0.9))))), ToStr(PUFF0_70), "</g></g></g>")));
return default;
}, 1, "", true)), "join", ref _mc944[72], ((V)(""))));
} else {
s_926 = Add(s_926, Call(kettle_734, V.Undef, C_925, ((V)(0D))));
}
lp_935 = InvokeC(C_925, "p", ref _mc944[73], ((V)(0D)), ((V)((Y2_713 - 1D))), ((V)(0D)));
s_926 = ((V)(JsStrBuf.Begin().V(s_926).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_42, V.Undef, GetI(lp_935, 0))), "\" cy=\"", ToStr(Call(f1_42, V.Undef, Add(GetI(lp_935, 1), ((V)((6D * ToNum(GetC(C_925, "k", ref _ic990[59])))))))), "\" rx=\"", ToStr(Call(f1_42, V.Undef, ((V)((26D * ToNum(GetC(C_925, "k", ref _ic990[60]))))))), "\" ry=\"", ToStr(Call(f1_42, V.Undef, ((V)((14D * ToNum(GetC(C_925, "k", ref _ic990[61]))))))), "\" fill=\"url(#m11warm)\" opacity=\"", NumStr((Truthy(on_706) ? 0.7 : 0.32)), "\">", ToStr((Truthy(on_706) ? Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.55;0.85;0.6;0.8;0.55")), ((V)(1.6))) : ((V)("")))), "</ellipse>")).End()));
s_926 = Add(s_926, Add(GetC(G_932, "front", ref _ic990[62]), InvokeC(InvokeC(InvokeC(posts_933, "filter", ref _mc944[74], Fn((V _arrowThis1057, int _argc1050, V p_1056, V _a1053, V _a1054, V _a1055, V[] _rest1051) => {
IC[] _ic1058 = _ic;
return (Ge(Call(dot_36, V.Undef, GetC(p_1056, "q", ref _ic1058[64]), GetC(C_925, "v", ref _ic1058[65])), c0_934) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc944[75], Fn((V _arrowThis1048, int _argc1041, V p_1047, V _a1044, V _a1045, V _a1046, V[] _rest1042) => {
IC[] _ic1049 = _ic;
return GetC(p_1047, "s", ref _ic1049[63]);
}, 1, "", true)), "join", ref _mc944[76], ((V)("")))));
s_926 = Add(s_926, Call(box3_18, V.Undef, C_925, Lit(ref _sh[57], _ln[57], Arr(((V)(0D)), ((V)(Y2_713)), ((V)(0D))), ((V)((GW_715 + 8D))), ((V)(RH_714)), ((V)((GD_716 + 8D))), ((V)(1.2)), (Truthy(R_704) ? GOLD_718 : ((V)("#c4222b"))), (Truthy(R_704) ? ((V)("brush")) : V.Undef), ((V)(0.8)), Lit(ref _sh[56], _ln[56], Call(roofD_731, V.Undef, ((V)((GW_715 + 8D)))), Call(roofD_731, V.Undef, ((V)((GW_715 + 8D)))), Call(roofD_731, V.Undef, ((V)((GD_716 + 8D)))), Call(roofD_731, V.Undef, ((V)((GD_716 + 8D))))), ((V)(0.35)))));
s_926 = Add(s_926, Call(box3_18, V.Undef, C_925, Lit(ref _sh[59], _ln[59], Arr(((V)(0D)), ((V)((Y2_713 + RH_714))), ((V)(0D))), ((V)(44D)), ((V)(12D)), ((V)(1.6)), ((V)(0.4)), ((V)((Truthy(R_704) ? "#6d1226" : "#f6efe0"))), ((V)(0.5)), Lit(ref _sh[58], _ln[58], signF_732, signF_732), ((V)(0.35)))));
if (Truthy(R_704)) {
double y_1059 = 0;
y_1059 = ((Y2_713 + RH_714) + 11.4);
s_926 = Add(s_926, Add(Add(Add(Call(sph_20, V.Undef, C_925, Arr(((V)(0D)), ((V)((y_1059 + 3.4))), ((V)(0D))), ((V)(3.4)), ((V)("#9a1530"))), Call(cyl3_19, V.Undef, C_925, Arr(((V)(0D)), ((V)(y_1059)), ((V)(0D))), Arr(((V)(0D)), ((V)((y_1059 + 3D))), ((V)(0D))), ((V)(4.6)), GOLD_718, Lit(ref _sh[60], _ln[60], ((V)("metal")), ((V)(0.3))))), Call(zsort_51, V.Undef, C_925, Call(rep_44, V.Undef, ((V)(5D)), Fn((V _arrowThis1067, int _argc1060, V i_1066, V _a1063, V _a1064, V _a1065, V[] _rest1061) => {
IC[] _ic1070 = _ic;
V a_1068 = default;
V q_1069 = default;
a_1068 = Add(GetC(C_925, "thV", ref _ic1070[66]), ((V)(((ToNum(i_1066) - 2D) * 0.62))));
q_1069 = Arr(((V)((4.3 * FdLibm.Sin(ToNum(a_1068))))), ((V)((y_1059 + 3D))), ((V)((4.3 * FdLibm.Cos(ToNum(a_1068))))));
return Lit(ref _sh[62], _ln[62], q_1069, Add(Call(cyl3_19, V.Undef, C_925, q_1069, Call(add_33, V.Undef, q_1069, Arr(((V)(0D)), ((V)(3.6)), ((V)(0D)))), ((V)(0.9)), GOLD_718, Lit(ref _sh[61], _ln[61], ((V)(0.15)), ((V)("metal")), ((V)(0D)))), Call(sph_20, V.Undef, C_925, Call(add_33, V.Undef, q_1069, Arr(((V)(0D)), ((V)(3.8)), ((V)(0D)))), ((V)(0.6)), ((V)("#fff1b0")))));
return default;
}, 1, "", true)))), Call(sph_20, V.Undef, C_925, Arr(((V)(0D)), ((V)((y_1059 + 7.6))), ((V)(0D))), ((V)(1.1)), GOLD_718)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc944[78], Fn((V _arrowThis1078, int _argc1071, V sx_1077, V _a1074, V _a1075, V _a1076, V[] _rest1072) => {
MC[] _mc1087 = _mc;
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1087[77], Fn((V _arrowThis1086, int _argc1079, V sz_1085, V _a1082, V _a1083, V _a1084, V[] _rest1080) => {
return (s_926 = Add(s_926, Call(sph_20, V.Undef, C_925, Arr(((V)((ToNum(sx_1077) * ((GW_715 / 2D) + 3D)))), ((V)(((Y2_713 + RH_714) + 1.2))), ((V)((ToNum(sz_1085) * ((GD_716 / 2D) + 3D))))), ((V)(1.7)), GOLD_718)));
}, 1, "", true));
}, 1, "", true));
} else {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc944[80], Fn((V _arrowThis1095, int _argc1088, V sx_1094, V _a1091, V _a1092, V _a1093, V[] _rest1089) => {
MC[] _mc1104 = _mc;
return InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1104[79], Fn((V _arrowThis1103, int _argc1096, V sz_1102, V _a1099, V _a1100, V _a1101, V[] _rest1097) => {
return (s_926 = Add(s_926, Call(sph_20, V.Undef, C_925, Arr(((V)((ToNum(sx_1094) * ((GW_715 / 2D) + 3D)))), ((V)(((Y2_713 + RH_714) + 1.2))), ((V)((ToNum(sz_1102) * ((GD_716 / 2D) + 3D))))), ((V)(1.5)), ((V)("#e8c24a")))));
}, 1, "", true));
}, 1, "", true));
}
if (Truthy(on_706)) {
s_926 = Add(s_926, Call(mist_27, V.Undef, C_925, ((V)(0D)), ((V)(((Y2_713 + RH_714) + 4D))), ((V)(0D)), ((V)(4D)), ((V)(1.1))));
}
return Lit(ref _sh[63], _ln[63], DEF11_49, s_926, InvokeC(C_925, "bb", ref _mc944[81], ((V)(8D))));
return default;
}, 1, "", true), ref _ic1105[67]);
return D_722;
return default;
}, 2, "", true);
PUFF0_70 = GetC(H_15, "PUFF", ref _ic72[68]);
SetC(N_13, "kcart11", Fn((V _arrowThis1113, int _argc1106, V S_1112, V _a1109, V _a1110, V _a1111, V[] _rest1107) => {
return Call(cart11_69, V.Undef, S_1112, ((V)(0D)));
}, 1, "", true), ref _ic72[69]);
SetC(N_13, "rcart11", Fn((V _arrowThis1121, int _argc1114, V S_1120, V _a1117, V _a1118, V _a1119, V[] _rest1115) => {
return Call(cart11_69, V.Undef, S_1120, ((V)(1D)));
}, 1, "", true), ref _ic72[70]);
SetC(N_13, "cola11", Fn((V _arrowThis1129, int _argc1122, V S_1128, V _a1125, V _a1126, V _a1127, V[] _rest1123) => {
MC[] _mc1165 = _mc;
IC[] _ic1305 = _ic;
V open_1130 = default;
V RED_1131 = default;
double W_1132 = 0;
double Dd_1133 = 0;
double H_1134 = 0;
double FT_1135 = 0;
double DT_1136 = 0;
double Z0_1137 = 0;
double ZF_1138 = 0;
double ID_1139 = 0;
double WL_1140 = 0;
double WT_1141 = 0;
double WR_1142 = 0;
double WB_1143 = 0;
V D_1144 = default;
V doorF_1145 = default;
V liner_1146 = default;
V doorAt_1147 = default;
V bottle_1148 = default;
V shelf_1149 = default;
open_1130 = Call(isPlay_38, V.Undef, S_1128);
RED_1131 = ((V)("#c41e27"));
W_1132 = 40D;
Dd_1133 = 32D;
H_1134 = 56D;
FT_1135 = 5D;
DT_1136 = 3.4;
Z0_1137 = (-16D);
ZF_1138 = 13D;
ID_1139 = 2.8;
WL_1140 = 4D;
WT_1141 = 15D;
WR_1142 = 4D;
WB_1143 = 5.5;
D_1144 = Lit(ref _sh[64], _ln[64], ((V)(48D)), ((V)(44D)), Fn((V _arrowThis1156, int _argc1150, V _a1152, V _a1153, V _a1154, V _a1155, V[] _rest1151) => {
return Arr();
}, 0, "build", true));
doorF_1145 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"", NumStr((WL_1140 - 1D)), "\" y=\"", NumStr((WT_1141 - 1D)), "\" width=\"", NumStr((((W_1132 - WL_1140) - WR_1142) + 2D)), "\" height=\"", NumStr((((H_1134 - WT_1141) - WB_1143) + 2D)), "\" rx=\"1\" fill=\"none\" stroke=\"#e6e9ec\" stroke-width=\"1.6\"/><rect x=\"", NumStr((WL_1140 - 1.8)), "\" y=\"", NumStr((WT_1141 - 1.8)), "\" width=\"", NumStr((((W_1132 - WL_1140) - WR_1142) + 3.6)), "\" height=\"", NumStr((((H_1134 - WT_1141) - WB_1143) + 3.6)), "\" rx=\"1.4\" fill=\"none\" stroke=\"#7d8288\" stroke-width=\"0.3\"/>")).S(string.Concat("<text x=\"", NumStr((W_1132 / 2D)), "\" y=\"7\" text-anchor=\"middle\" font-family=\"Georgia,'Times New Roman',serif\" font-style=\"italic\" font-weight=\"700\" font-size=\"4.6\" fill=\"#ffffff\">Ice Cold</text><rect x=\"", NumStr(((W_1132 / 2D) - 9D)), "\" y=\"8.4\" width=\"18\" height=\"4.2\" rx=\"2.1\" fill=\"#ffffff\"/><text x=\"", NumStr((W_1132 / 2D)), "\" y=\"11.65\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"3.2\" letter-spacing=\"1.2\" fill=\"", ToStr(RED_1131), "\">COLA</text>")).V(InvokeC(Call(rep_44, V.Undef, ((V)(8D)), Fn((V _arrowThis1164, int _argc1157, V i_1163, V _a1160, V _a1161, V _a1162, V[] _rest1158) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_42, V.Undef, ((V)((9D + (ToNum(i_1163) * 2.9)))))), "\" y=\"", NumStr((H_1134 - 4D)), "\" width=\"1.7\" height=\"2.6\" rx=\"0.5\" fill=\"#2a0a0c\" opacity=\"0.65\"/>")));
}, 1, "", true)), "join", ref _mc1165[82], ((V)("")))).End()));
liner_1146 = ((V)(string.Concat("<rect x=\"1.5\" y=\"1.5\" width=\"", NumStr((W_1132 - 3D)), "\" height=\"", NumStr((H_1134 - 3D)), "\" rx=\"2\" fill=\"#f1f2f0\"/><rect x=\"1.5\" y=\"1.5\" width=\"", NumStr((W_1132 - 3D)), "\" height=\"", NumStr((H_1134 - 3D)), "\" rx=\"2\" fill=\"none\" stroke=\"#a7aaa8\" stroke-width=\"1.1\"/>")));
doorAt_1147 = Fn((V _arrowThis1174, int _argc1166, V C_1172, V th_1173, V _a1170, V _a1171, V[] _rest1167) => {
double t_1175 = 0;
V ex_1176 = default;
V ez_1177 = default;
V hg_1178 = default;
V L_1179 = default;
double hu_1180 = 0;
V s_1181 = default;
V h1_1182 = default;
V h2_1183 = default;
V o1_1184 = default;
V o2_1185 = default;
t_1175 = ((ToNum(th_1173) * PI_14) / 180D);
ex_1176 = Arr(((V)(FdLibm.Cos(t_1175))), ((V)(0D)), ((V)(FdLibm.Sin(t_1175))));
ez_1177 = Arr(((V)((-FdLibm.Sin(t_1175)))), ((V)(0D)), ((V)(FdLibm.Cos(t_1175))));
hg_1178 = Arr(((V)(((-W_1132) / 2D))), ((V)(FT_1135)), ((V)(ZF_1138)));
L_1179 = Fn((V _arrowThis1195, int _argc1186, V u_1192, V y_1193, V sd_1194, V _a1191, V[] _rest1187) => {
return Call(add_33, V.Undef, Call(add_33, V.Undef, hg_1178, Call(mul_35, V.Undef, ex_1176, u_1192)), Call(add_33, V.Undef, Call(mul_35, V.Undef, ez_1177, sd_1194), Arr(((V)(0D)), y_1193, ((V)(0D)))));
}, 3, "", true);
hu_1180 = (W_1132 - 3.6);
s_1181 = Call(box3_18, V.Undef, C_1172, Lit(ref _sh[67], _ln[67], Call(add_33, V.Undef, hg_1178, Call(add_33, V.Undef, Call(mul_35, V.Undef, ex_1176, ((V)((W_1132 / 2D)))), Call(mul_35, V.Undef, ez_1177, ((V)((DT_1136 / 2D)))))), Arr(ex_1176, Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ez_1177), ((V)(W_1132)), ((V)(H_1134)), ((V)(DT_1136)), ((V)(2D)), RED_1131, ((V)(0.85)), Lit(ref _sh[65], _ln[65], doorF_1145, liner_1146), Lit(ref _sh[66], _ln[66], Arr(((V)(WL_1140)), ((V)(WT_1141)), ((V)(WR_1142)), ((V)(WB_1143))), Arr(((V)(WR_1142)), ((V)(WT_1141)), ((V)(WL_1140)), ((V)(WB_1143)))), ((V)(0.45))));
s_1181 = Add(s_1181, Call(pane_54, V.Undef, C_1172, Call(L_1179, V.Undef, ((V)(WL_1140)), ((V)((H_1134 - WT_1141))), ((V)((DT_1136 * 0.6)))), ex_1176, Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))), ((V)(((W_1132 - WL_1140) - WR_1142))), ((V)(((H_1134 - WT_1141) - WB_1143))), Lit(ref _sh[68], _ln[68], ((V)(0.12)), ((V)("#cfe9f2")))));
h1_1182 = Call(L_1179, V.Undef, ((V)(hu_1180)), ((V)(18D)), ((V)(DT_1136)));
h2_1183 = Call(L_1179, V.Undef, ((V)(hu_1180)), ((V)(40D)), ((V)(DT_1136)));
o1_1184 = Call(L_1179, V.Undef, ((V)(hu_1180)), ((V)(18D)), ((V)((DT_1136 + 2D))));
o2_1185 = Call(L_1179, V.Undef, ((V)(hu_1180)), ((V)(40D)), ((V)((DT_1136 + 2D))));
s_1181 = Add(s_1181, Add(Add(Call(cyl3_19, V.Undef, C_1172, h1_1182, o1_1184, ((V)(0.7)), ((V)("#cfd4d8")), Lit(ref _sh[69], _ln[69], ((V)("chrome")), ((V)(0.2)))), Call(cyl3_19, V.Undef, C_1172, h2_1183, o2_1185, ((V)(0.7)), ((V)("#cfd4d8")), Lit(ref _sh[70], _ln[70], ((V)("chrome")), ((V)(0.2))))), Call(cyl3_19, V.Undef, C_1172, Call(add_33, V.Undef, o1_1184, Arr(((V)(0D)), ((V)((-1D))), ((V)(0D)))), Call(add_33, V.Undef, o2_1185, Arr(((V)(0D)), ((V)(1D)), ((V)(0D)))), ((V)(0.95)), ((V)("#d9dde0")), Lit(ref _sh[71], _ln[71], ((V)("chrome")), ((V)(0.25))))));
return s_1181;
return default;
}, 2, "", true);
bottle_1148 = Fn((V _arrowThis1206, int _argc1196, V C_1202, V x_1203, V y_1204, V z_1205, V[] _rest1197) => {
IC[] _ic1207 = _ic;
return ((V)(JsStrBuf.Begin().V(Add(Add(Add(Call(cyl3_19, V.Undef, C_1202, Arr(x_1203, y_1204, z_1205), Arr(x_1203, Add(y_1204, ((V)(6.6))), z_1205), ((V)(2D)), ((V)("#4b1d0e")), Lit(ref _sh[72], _ln[72], ((V)("gloss")), ((V)(0.94)), ((V)(0.25)), ((V)(1D)))), Call(cyl3_19, V.Undef, C_1202, Arr(x_1203, Add(y_1204, ((V)(6.6))), z_1205), Arr(x_1203, Add(y_1204, ((V)(9.8))), z_1205), ((V)(2D)), ((V)("#5a2412")), Lit(ref _sh[73], _ln[73], ((V)(0.85)), ((V)("gloss")), ((V)(0.94)), ((V)(0.25)), ((V)(1D))))), Call(cyl3_19, V.Undef, C_1202, Arr(x_1203, Add(y_1204, ((V)(9.8))), z_1205), Arr(x_1203, Add(y_1204, ((V)(11.6))), z_1205), ((V)(0.85)), ((V)("#5a2412")), Lit(ref _sh[74], _ln[74], ((V)("gloss")), ((V)(0.94)), ((V)(1D)), ((V)(0.2))))), Call(cyl3_19, V.Undef, C_1202, Arr(x_1203, Add(y_1204, ((V)(11.6))), z_1205), Arr(x_1203, Add(y_1204, ((V)(12.4))), z_1205), ((V)(1.05)), ((V)("#d8322f")), Lit(ref _sh[75], _ln[75], ((V)("metal")), ((V)(0.2)))))).S(string.Concat("<g transform=\"", ToStr(Call(tanF_22, V.Undef, C_1202, x_1203, z_1205, ((V)(2.02)), GetC(C_1202, "thV", ref _ic1207[71]), Add(y_1204, ((V)(4.2))))), "\"><path d=\"M-1.8 0q0.9 -0.8 1.8 0t1.8 0\" stroke=\"#ffffff\" stroke-width=\"0.55\" fill=\"none\"/></g>")).End()));
}, 4, "", true);
shelf_1149 = Fn((V _arrowThis1220, int _argc1208, V C_1214, V xi_1215, V y_1216, V zi_1217, V[] _rest1209) => {
MC[] _mc1229 = _mc;
V IW_1218 = default;
V IDp_1219 = default;
IW_1218 = (_argc1208 > 4 ? _rest1209[0] : V.Undef);
IDp_1219 = (_argc1208 > 5 ? _rest1209[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S(string.Concat("<g transform=\"", ToStr(Call(FR_23, V.Undef, C_1214, Arr(xi_1215, y_1216, zi_1217), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\">")).V(InvokeC(Call(rep_44, V.Undef, ((V)(12D)), Fn((V _arrowThis1228, int _argc1221, V i_1227, V _a1224, V _a1225, V _a1226, V[] _rest1222) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)((0.6 + ((ToNum(i_1227) * (ToNum(IW_1218) - 1.2)) / 11D)))))), " 0.4V", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(IDp_1219) - 0.6))))), "\" stroke=\"#80898e\" stroke-width=\"0.5\"/><path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)((0.45 + ((ToNum(i_1227) * (ToNum(IW_1218) - 1.2)) / 11D)))))), " 0.4V", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(IDp_1219) - 0.6))))), "\" stroke=\"#eef2f4\" stroke-width=\"0.26\"/>")));
}, 1, "", true)), "join", ref _mc1229[83], ((V)("")))).S(string.Concat("<path d=\"M0 ", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(IDp_1219) - 0.8))))), "H", ToStr(Call(f1_42, V.Undef, IW_1218)), "\" stroke=\"#dfe5e8\" stroke-width=\"1\"/></g>")).End()));
}, 6, "", true);
SetC(D_1144, "fx", Fn((V _arrowThis1237, int _argc1230, V ctx_1236, V _a1233, V _a1234, V _a1235, V[] _rest1231) => {
MC[] _mc1261 = _mc;
V C_1238 = default;
V s_1239 = default;
double xi_1240 = 0;
double yb_1241 = 0;
double yt_1242 = 0;
double zi_1243 = 0;
double IW_1244 = 0;
double IH_1245 = 0;
double IDp_1246 = 0;
V IN_1247 = default;
double L_1248 = 0;
C_1238 = Call(cam_17, V.Undef, ctx_1236);
s_1239 = Call(shadow_21, V.Undef, C_1238, ((V)(0D)), ((V)((-1D))), ((V)(26D)), ((V)(22D)), ((V)(0.85)));
InvokeC(Arr(Arr(((V)((-15D))), ((V)((-12D)))), Arr(((V)(15D)), ((V)((-12D)))), Arr(((V)((-15D))), ((V)(10D))), Arr(((V)(15D)), ((V)(10D)))), "forEach", ref _mc1261[84], Fn((V _arrowThis1260, int _argc1249, V _a1251, V _a1252, V _a1253, V _a1254, V[] _rest1250) => {
V x_1257 = default;
V z_1259 = default;
{ V _t1255 = ListOf(_a1251);
{ V _t1256 = GetIdx(_t1255, 0D);
x_1257 = _t1256; }
{ V _t1258 = GetIdx(_t1255, 1D);
z_1259 = _t1258; }
}
return (s_1239 = Add(s_1239, Call(cyl3_19, V.Undef, C_1238, Arr(x_1257, ((V)(0D)), z_1259), Arr(x_1257, ((V)(FT_1135)), z_1259), ((V)(1.5)), ((V)("#d5dadd")), Lit(ref _sh[76], _ln[76], ((V)(1D)), ((V)("chrome")), ((V)(0.25))))));
}, 1, "", true));
s_1239 = Add(s_1239, Call(box3_18, V.Undef, C_1238, Lit(ref _sh[77], _ln[77], Arr(((V)(0D)), ((V)((FT_1135 - 1.2))), ((V)(((Z0_1137 + ZF_1138) / 2D)))), ((V)((W_1132 - 2D))), ((V)(1.4)), ((V)(((ZF_1138 - Z0_1137) - 2D))), ((V)(5D)), ((V)("#d5dadd")), ((V)("brush")), ((V)(0.8)), ((V)(0.25)))));
xi_1240 = (((-W_1132) / 2D) + ID_1139);
yb_1241 = (FT_1135 + ID_1139);
yt_1242 = ((FT_1135 + H_1134) - ID_1139);
zi_1243 = (Z0_1137 + ID_1139);
IW_1244 = (W_1132 - (2D * ID_1139));
IH_1245 = (yt_1242 - yb_1241);
IDp_1246 = (ZF_1138 - zi_1243);
IN_1247 = ((V)("#f4f6f7"));
L_1248 = (Truthy(open_1130) ? 1.06 : 0.96);
s_1239 = ((V)(JsStrBuf.Begin().V(s_1239).S(string.Concat("<g transform=\"", ToStr(Call(FR_23, V.Undef, C_1238, Arr(((V)(xi_1240)), ((V)(yt_1242)), ((V)(zi_1243))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", ToStr(Call(f1_42, V.Undef, ((V)(IW_1244)))), "\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)(IH_1245)))), "\" fill=\"", ToStr(Call(shade_12, V.Undef, IN_1247, ((V)((0.92 * L_1248))))), "\"/><rect width=\"", ToStr(Call(f1_42, V.Undef, ((V)(IW_1244)))), "\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)(IH_1245)))), "\" fill=\"url(#m10in)\" opacity=\"0.5\"/><rect x=\"3\" y=\"0.8\" width=\"", ToStr(Call(f1_42, V.Undef, ((V)((IW_1244 - 6D))))), "\" height=\"1.2\" rx=\"0.6\" fill=\"#fff8e0\"/><ellipse cx=\"", ToStr(Call(f1_42, V.Undef, ((V)((IW_1244 / 2D))))), "\" cy=\"3\" rx=\"", ToStr(Call(f1_42, V.Undef, ((V)((IW_1244 * 0.45))))), "\" ry=\"10\" fill=\"#fff6d8\" opacity=\"0.4\"/></g>")).S(string.Concat("<g transform=\"", ToStr(Call(FR_23, V.Undef, C_1238, Arr(((V)(xi_1240)), ((V)(yt_1242)), ((V)(zi_1243))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", ToStr(Call(f1_42, V.Undef, ((V)(IDp_1246)))), "\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)(IH_1245)))), "\" fill=\"", ToStr(Call(shade_12, V.Undef, IN_1247, ((V)((0.8 * L_1248))))), "\"/><rect width=\"", ToStr(Call(f1_42, V.Undef, ((V)(IDp_1246)))), "\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)(IH_1245)))), "\" fill=\"url(#m10in)\" opacity=\"0.5\"/></g>")).S(string.Concat("<g transform=\"", ToStr(Call(FR_23, V.Undef, C_1238, Arr(((V)(xi_1240)), ((V)(yb_1241)), ((V)(zi_1243))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><rect width=\"", ToStr(Call(f1_42, V.Undef, ((V)(IW_1244)))), "\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)(IDp_1246)))), "\" fill=\"", ToStr(Call(shade_12, V.Undef, IN_1247, ((V)((0.86 * L_1248))))), "\"/></g>")).End()));
InvokeC(Arr(((V)((-11D))), ((V)((-3.7))), ((V)(3.7)), ((V)(11D))), "forEach", ref _mc1261[85], Fn((V _arrowThis1270, int _argc1262, V x_1268, V i_1269, V _a1266, V _a1267, V[] _rest1263) => {
return (s_1239 = Add(s_1239, Call(can3_31, V.Undef, C_1238, x_1268, ((V)(yb_1241)), ((V)((-1D))), ((V)(3D)), ((V)(8D)), GetK(Arr(((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(1D))), i_1269))));
}, 2, "", true));
s_1239 = Add(s_1239, Call(shelf_1149, V.Undef, C_1238, ((V)(xi_1240)), ((V)((FT_1135 + 21D))), ((V)(zi_1243)), ((V)(IW_1244)), ((V)(IDp_1246))));
InvokeC(Arr(((V)((-10.5))), ((V)((-3.5))), ((V)(3.5)), ((V)(10.5))), "forEach", ref _mc1261[86], Fn((V _arrowThis1278, int _argc1271, V x_1277, V _a1274, V _a1275, V _a1276, V[] _rest1272) => {
return (s_1239 = Add(s_1239, Call(bottle_1148, V.Undef, C_1238, x_1277, ((V)((FT_1135 + 21D))), ((V)((-1D))))));
}, 1, "", true));
s_1239 = Add(s_1239, Call(shelf_1149, V.Undef, C_1238, ((V)(xi_1240)), ((V)((FT_1135 + 34.5))), ((V)(zi_1243)), ((V)(IW_1244)), ((V)(IDp_1246))));
InvokeC(Arr(((V)((-10.5))), ((V)((-3.5))), ((V)(3.5)), ((V)(10.5))), "forEach", ref _mc1261[87], Fn((V _arrowThis1286, int _argc1279, V x_1285, V _a1282, V _a1283, V _a1284, V[] _rest1280) => {
return (s_1239 = Add(s_1239, Call(bottle_1148, V.Undef, C_1238, x_1285, ((V)((FT_1135 + 34.5))), ((V)((-1D))))));
}, 1, "", true));
if (Truthy(open_1130)) {
s_1239 = ((V)(JsStrBuf.Begin().V(s_1239).S(string.Concat("<g transform=\"", ToStr(Call(FR_23, V.Undef, C_1238, Arr(((V)(xi_1240)), ((V)(yt_1242)), ((V)(ZF_1138))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", ToStr(Call(f1_42, V.Undef, ((V)(IW_1244)))), "\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)(IH_1245)))), "\" fill=\"url(#m10cold)\">", ToStr(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.8;1;0.8")), ((V)(3D)))), "</rect></g>")).V(Call(mist_27, V.Undef, C_1238, ((V)(0D)), ((V)((FT_1135 + 10D))), ((V)((ZF_1138 + 2D))), ((V)(3D)), ((V)(0.9)))).End()));
}
s_1239 = Add(s_1239, Call(box3_18, V.Undef, C_1238, Lit(ref _sh[80], _ln[80], Arr(((V)(0D)), ((V)(FT_1135)), ((V)(((Z0_1137 + ZF_1138) / 2D)))), ((V)(W_1132)), ((V)(H_1134)), ((V)((ZF_1138 - Z0_1137))), ((V)(6D)), RED_1131, ((V)(0.85)), Lit(ref _sh[78], _ln[78], Arr(((V)(ID_1139)), ((V)(ID_1139)), ((V)(ID_1139)), ((V)(ID_1139)))), Lit(ref _sh[79], _ln[79], ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_44, V.Undef, ((V)(6D)), Fn((V _arrowThis1294, int _argc1287, V i_1293, V _a1290, V _a1291, V _a1292, V[] _rest1288) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_42, V.Undef, ((V)((8D + (ToNum(i_1293) * 2.6)))))), "\" y=\"", NumStr((H_1134 - 9D)), "\" width=\"1.2\" height=\"6\" rx=\"0.6\" fill=\"#000000\" fill-opacity=\"0.28\"/>")));
}, 1, "", true)), "join", ref _mc1261[88], ((V)("")))).S(string.Concat("<path d=\"M3 ", NumStr((H_1134 - 1.2)), "H", NumStr(((ZF_1138 - Z0_1137) - 3D)), "\" stroke=\"#ffffff\" stroke-opacity=\"0.3\" stroke-width=\"0.4\"/>")).End()))), ((V)(0.45)))));
if (!(Truthy(open_1130))) {
s_1239 = Add(s_1239, Call(doorAt_1147, V.Undef, C_1238, ((V)(0D))));
} else {
V A_1295 = default;
A_1295 = Call(easeA_26, V.Undef, ((V)(110D)), ((V)(10D)));
s_1239 = Add(s_1239, Call(flip_24, V.Undef, InvokeC(A_1295, "map", ref _mc1261[89], Fn((V _arrowThis1304, int _argc1296, V a_1302, V i_1303, V _a1300, V _a1301, V[] _rest1297) => {
return Lit(ref _sh[81], _ln[81], i_1303, Call(doorAt_1147, V.Undef, C_1238, a_1302));
}, 2, "", true)), GetLen(A_1295), ((V)(0.7))));
}
return Lit(ref _sh[82], _ln[82], DEF11_49, s_1239, InvokeC(C_1238, "bb", ref _mc1261[90], ((V)(6D))));
return default;
}, 1, "", true), ref _ic1305[72]);
return D_1144;
return default;
}, 1, "", true), ref _ic72[73]);
SetC(N_13, "rig11", Fn((V _arrowThis1313, int _argc1306, V S_1312, V _a1309, V _a1310, V _a1311, V[] _rest1307) => {
MC[] _mc1372 = _mc;
IC[] _ic1438 = _ic;
V D_1314 = default;
V GR_1315 = default;
V lens_1316 = default;
V unit_1317 = default;
V rackF_1318 = default;
V headF_1319 = default;
V headR_1320 = default;
V headT_1321 = default;
D_1314 = Lit(ref _sh[83], _ln[83], ((V)(84D)), ((V)(74D)), Fn((V _arrowThis1328, int _argc1322, V _a1324, V _a1325, V _a1326, V _a1327, V[] _rest1323) => {
return Arr();
}, 0, "build", true));
GR_1315 = ((V)("#2d3036"));
lens_1316 = Fn((V _arrowThis1336, int _argc1329, V cr_1335, V _a1332, V _a1333, V _a1334, V[] _rest1330) => {
return ((V)(string.Concat(string.Concat("<defs><radialGradient id=\"rg11l\" cx=\"42%\" cy=\"38%\" r=\"62%\"><stop offset=\"0\" stop-color=\"#5a5fb0\"/><stop offset=\"0.45\" stop-color=\"#1b2046\"/><stop offset=\"1\" stop-color=\"#04050a\"/></radialGradient></defs><circle r=\"", ToStr(Call(f1_42, V.Undef, cr_1335)), "\" fill=\"#0f1013\"/><circle r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(cr_1335) * 0.8))))), "\" fill=\"url(#rg11l)\"/><circle r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(cr_1335) * 0.8))))), "\" fill=\"none\" stroke=\"#3a3d44\" stroke-width=\"0.35\"/>"), string.Concat("<path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)(((-ToNum(cr_1335)) * 0.6))))), " ", ToStr(Call(f1_42, V.Undef, ((V)(((-ToNum(cr_1335)) * 0.12))))), "A", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(cr_1335) * 0.62))))), " ", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(cr_1335) * 0.62))))), " 0 0 1 ", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(cr_1335) * 0.12))))), " ", ToStr(Call(f1_42, V.Undef, ((V)(((-ToNum(cr_1335)) * 0.6))))), "\" stroke=\"#7affc8\" stroke-opacity=\"0.45\" stroke-width=\"0.4\" fill=\"none\"/><ellipse cx=\"", ToStr(Call(f1_42, V.Undef, ((V)(((-ToNum(cr_1335)) * 0.28))))), "\" cy=\"", ToStr(Call(f1_42, V.Undef, ((V)(((-ToNum(cr_1335)) * 0.3))))), "\" rx=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(cr_1335) * 0.22))))), "\" ry=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(cr_1335) * 0.12))))), "\" fill=\"#ffffff\" opacity=\"0.75\" transform=\"rotate(-35 ", ToStr(Call(f1_42, V.Undef, ((V)(((-ToNum(cr_1335)) * 0.28))))), " ", ToStr(Call(f1_42, V.Undef, ((V)(((-ToNum(cr_1335)) * 0.3))))), ")\"/><circle r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(cr_1335) * 0.5))))), "\" fill=\"#cfe4ff\" opacity=\"0.12\">", ToStr(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.06;0.2;0.08;0.16;0.06")), ((V)(2.2)))), "</circle>"))));
}, 1, "", true);
unit_1317 = Fn((V _arrowThis1346, int _argc1337, V y_1343, V h_1344, V k_1345, V _a1342, V[] _rest1338) => {
MC[] _mc1355 = _mc;
return ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"2\" y=\"", ToStr(y_1343), "\" width=\"50\" height=\"", ToStr(h_1344), "\" rx=\"0.5\" fill=\"#1a1c20\" stroke=\"#000000\" stroke-width=\"0.3\"/><rect x=\"2\" y=\"", ToStr(y_1343), "\" width=\"50\" height=\"0.5\" fill=\"#ffffff\" opacity=\"0.1\"/><circle cx=\"3.4\" cy=\"", ToStr(Call(f1_42, V.Undef, Add(y_1343, ((V)(1.2))))), "\" r=\"0.45\" fill=\"#8a8f96\"/><circle cx=\"50.6\" cy=\"", ToStr(Call(f1_42, V.Undef, Add(y_1343, ((V)(1.2))))), "\" r=\"0.45\" fill=\"#8a8f96\"/>")).V((SEqN(k_1345, 0D) ? ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"8\" y=\"", ToStr(Call(f1_42, V.Undef, Add(y_1343, ((V)(2D))))), "\" width=\"14\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(h_1344) - 4D))))), "\" rx=\"0.5\" fill=\"#0a1a2a\"/><text x=\"15\" y=\"", ToStr(Call(f1_42, V.Undef, Add(Add(y_1343, ((V)((ToNum(h_1344) / 2D)))), ((V)(0.8))))), "\" text-anchor=\"middle\" font-family=\"monospace\" font-size=\"2.2\" fill=\"#5fd0ff\">48fps 4K</text>")).V(InvokeC(Call(rep_44, V.Undef, ((V)(6D)), Fn((V _arrowThis1354, int _argc1347, V i_1353, V _a1350, V _a1351, V _a1352, V[] _rest1348) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_42, V.Undef, ((V)((28D + (ToNum(i_1353) * 3D)))))), "\" cy=\"", ToStr(Call(f1_42, V.Undef, Add(y_1343, ((V)((ToNum(h_1344) / 2D)))))), "\" r=\"0.55\" fill=\"", ToStr(GetK(Arr(((V)("#3fff8a")), ((V)("#3fff8a")), ((V)("#ffb43f")), ((V)("#3fff8a")), ((V)("#3fd0ff")), ((V)("#ff4a4a"))), i_1353)), "\">", ToStr(Call(an_39, V.Undef, ((V)("opacity")), ((V)("1;0.3;1")), ((V)((1D + (ToNum(i_1353) * 0.37)))), ((V)(((-ToNum(i_1353)) * 0.2))))), "</circle>")));
}, 1, "", true)), "join", ref _mc1355[91], ((V)("")))).End())) : InvokeC(Call(rep_44, V.Undef, ((V)(16D)), Fn((V _arrowThis1363, int _argc1356, V i_1362, V _a1359, V _a1360, V _a1361, V[] _rest1357) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_42, V.Undef, ((V)((6D + (ToNum(i_1362) * 2.7)))))), "\" y=\"", ToStr(Call(f1_42, V.Undef, Add(y_1343, ((V)(1.5))))), "\" width=\"1.4\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(h_1344) - 3D))))), "\" rx=\"0.5\" fill=\"#000000\" opacity=\"0.6\"/>")));
}, 1, "", true)), "join", ref _mc1355[92], ((V)(""))))).End()));
}, 3, "", true);
rackF_1318 = Add(Add(Add(Call(unit_1317, V.Undef, ((V)(1.5)), ((V)(8D)), ((V)(0D))), Call(unit_1317, V.Undef, ((V)(10.5)), ((V)(8D)), ((V)(1D)))), Call(unit_1317, V.Undef, ((V)(19.5)), ((V)(6D)), ((V)(0D)))), Call(unit_1317, V.Undef, ((V)(26.5)), ((V)(6D)), ((V)(1D))));
headF_1319 = ((V)(string.Concat(string.Concat("<circle cx=\"20\" cy=\"14\" r=\"10.2\" fill=\"#121316\"/><circle cx=\"50\" cy=\"14\" r=\"10.2\" fill=\"#121316\"/><circle cx=\"20\" cy=\"14\" r=\"10.2\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.2\" stroke-width=\"0.35\"/><circle cx=\"50\" cy=\"14\" r=\"10.2\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.2\" stroke-width=\"0.35\"/>", ""), string.Concat("<rect x=\"2\" y=\"22.6\" width=\"66\" height=\"3.6\" rx=\"0.6\" fill=\"url(#m10perf)\"/><text x=\"4\" y=\"4.4\" ", ToStr(FONT_46), " font-size=\"2.2\" letter-spacing=\"0.8\" fill=\"#d9dde2\">CINEMAX</text><rect x=\"58\" y=\"2\" width=\"9\" height=\"3.6\" rx=\"0.6\" fill=\"#c4262c\"/><text x=\"62.5\" y=\"4.8\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"2.6\" fill=\"#ffffff\">3D</text>"))));
headR_1320 = ((V)(JsStrBuf.Begin().S(string.Concat("<circle cx=\"20\" cy=\"14\" r=\"9.4\" fill=\"#0d0e10\"/><g transform=\"translate(20 14)\"><g>", ToStr(Call(at_40, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(0.5)))), ToStr(InvokeC(Call(rep_44, V.Undef, ((V)(7D)), Fn((V _arrowThis1371, int _argc1364, V i_1370, V _a1367, V _a1368, V _a1369, V[] _rest1365) => {
return ((V)(string.Concat("<path d=\"M0 0Q3.6 -2.6 2.4 -8.2L-1 -8Q0.8 -3.8 0 0Z\" fill=\"#4a4e55\" transform=\"rotate(", NumStr((ToNum(i_1370) * 51.4)), ")\"/>")));
}, 1, "", true)), "join", ref _mc1372[93], ((V)("")))), "</g><circle r=\"2\" fill=\"#2a2d32\"/></g><circle cx=\"20\" cy=\"14\" r=\"9.4\" fill=\"url(#m10perf)\"/><circle cx=\"20\" cy=\"14\" r=\"9.4\" fill=\"none\" stroke=\"#5a5e65\" stroke-width=\"0.6\"/>")).S(string.Concat("<rect x=\"36\" y=\"5\" width=\"20\" height=\"9\" rx=\"0.8\" fill=\"#0a1626\" stroke=\"#4a4e55\" stroke-width=\"0.4\"/><text x=\"46\" y=\"9\" text-anchor=\"middle\" font-family=\"monospace\" font-size=\"2.2\" fill=\"#5fd0ff\">3D \u25b6 READY</text><text x=\"46\" y=\"12.2\" text-anchor=\"middle\" font-family=\"monospace\" font-size=\"1.8\" fill=\"#3fff8a\">LAMP 98%</text>", "")).V(InvokeC(Call(rep_44, V.Undef, ((V)(8D)), Fn((V _arrowThis1380, int _argc1373, V i_1379, V _a1376, V _a1377, V _a1378, V[] _rest1374) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_42, V.Undef, ((V)((36D + (ToNum(i_1379) * 2.5)))))), "\" y=\"17\" width=\"1.3\" height=\"7\" rx=\"0.6\" fill=\"#000000\" opacity=\"0.55\"/>")));
}, 1, "", true)), "join", ref _mc1372[94], ((V)("")))).End()));
headT_1321 = ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_44, V.Undef, ((V)(10D)), Fn((V _arrowThis1388, int _argc1381, V i_1387, V _a1384, V _a1385, V _a1386, V[] _rest1382) => {
return ((V)(string.Concat("<path d=\"M4 ", ToStr(Call(f1_42, V.Undef, ((V)((8D + (ToNum(i_1387) * 5D)))))), "H66\" stroke=\"#000000\" stroke-opacity=\"0.25\" stroke-width=\"0.5\"/>")));
}, 1, "", true)), "join", ref _mc1372[95], ((V)("")))).S(string.Concat("<rect x=\"44\" y=\"44\" width=\"16\" height=\"7\" rx=\"0.6\" fill=\"#f2c230\"/><text x=\"52\" y=\"48.6\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"1.6\" fill=\"#1a1a1a\">\u26a0 HOT \u00b7 UV</text>")).End()));
SetC(D_1314, "fx", Fn((V _arrowThis1396, int _argc1389, V ctx_1395, V _a1392, V _a1393, V _a1394, V[] _rest1390) => {
MC[] _mc1413 = _mc;
V C_1397 = default;
V s_1398 = default;
V cb_1399 = default;
V cd_1400 = default;
C_1397 = Call(cam_17, V.Undef, ctx_1395);
s_1398 = Call(shadow_21, V.Undef, C_1397, ((V)(0D)), ((V)(0D)), ((V)(44D)), ((V)(38D)), ((V)(0.9)));
InvokeC(Arr(Arr(((V)((-28D))), ((V)((-24D)))), Arr(((V)(28D)), ((V)((-24D)))), Arr(((V)((-28D))), ((V)(24D))), Arr(((V)(28D)), ((V)(24D)))), "forEach", ref _mc1413[96], Fn((V _arrowThis1412, int _argc1401, V _a1403, V _a1404, V _a1405, V _a1406, V[] _rest1402) => {
V x_1409 = default;
V z_1411 = default;
{ V _t1407 = ListOf(_a1403);
{ V _t1408 = GetIdx(_t1407, 0D);
x_1409 = _t1408; }
{ V _t1410 = GetIdx(_t1407, 1D);
z_1411 = _t1410; }
}
return (s_1398 = Add(s_1398, Add(Call(box3_18, V.Undef, C_1397, Lit(ref _sh[84], _ln[84], Arr(x_1409, ((V)(3.5)), z_1411), ((V)(3.6)), ((V)(3.6)), ((V)(3.6)), ((V)(0.4)), ((V)("#3a3d42")), ((V)(0.25)))), Call(cyl3_19, V.Undef, C_1397, Arr(((V)((ToNum(x_1409) - 1.4))), ((V)(3.2)), z_1411), Arr(Add(x_1409, ((V)(1.4))), ((V)(3.2)), z_1411), ((V)(3.2)), ((V)("#17171a")), Lit(ref _sh[85], _ln[85], ((V)("matte")), ((V)(0.3)))))));
}, 1, "", true));
s_1398 = Add(s_1398, Call(box3_18, V.Undef, C_1397, Lit(ref _sh[86], _ln[86], Arr(((V)(0D)), ((V)(7D)), ((V)(0D))), ((V)(64D)), ((V)(5D)), ((V)(58D)), ((V)(1D)), ((V)("#26282c")), ((V)("brush")), ((V)(0.35)))));
s_1398 = Add(s_1398, Call(box3_18, V.Undef, C_1397, Lit(ref _sh[88], _ln[88], Arr(((V)(0D)), ((V)(12D)), ((V)((-2D)))), ((V)(54D)), ((V)(35D)), ((V)(48D)), ((V)(1D)), ((V)("#202226")), ((V)("brush")), Lit(ref _sh[87], _ln[87], rackF_1318), ((V)(0.35)))));
s_1398 = Add(s_1398, Call(box3_18, V.Undef, C_1397, Lit(ref _sh[90], _ln[90], Arr(((V)(0D)), ((V)(47D)), ((V)(0D))), ((V)(70D)), ((V)(28D)), ((V)(62D)), ((V)(3D)), GR_1315, ((V)(0.4)), ((V)("noise")), Lit(ref _sh[89], _ln[89], headF_1319, headR_1320, headR_1320, headT_1321), ((V)("#0a0a0c")), ((V)(0.45)), ((V)(0.3)))));
InvokeC(Arr(((V)((-15D))), ((V)(15D))), "forEach", ref _mc1413[97], Fn((V _arrowThis1421, int _argc1414, V x_1420, V _a1417, V _a1418, V _a1419, V[] _rest1415) => {
return (s_1398 = Add(s_1398, Add(Add(Call(cyl3_19, V.Undef, C_1397, Arr(x_1420, ((V)(61D)), ((V)(30.6))), Arr(x_1420, ((V)(61D)), ((V)(37D))), ((V)(8.2)), ((V)("#1c1d21")), Lit(ref _sh[91], _ln[91], ((V)("metal")), ((V)(0.35)))), Call(cyl3_19, V.Undef, C_1397, Arr(x_1420, ((V)(61D)), ((V)(37D))), Arr(x_1420, ((V)(61D)), ((V)(38.4))), ((V)(8.6)), ((V)("#3a3d43")), Lit(ref _sh[92], _ln[92], ((V)("metal")), ((V)(0.3))))), Call(cyl3_19, V.Undef, C_1397, Arr(x_1420, ((V)(61D)), ((V)(38.4))), Arr(x_1420, ((V)(61D)), ((V)(41D))), ((V)(7.4)), ((V)("#141517")), Lit(ref _sh[93], _ln[93], ((V)("gloss")), lens_1316, ((V)(0.35)))))));
}, 1, "", true));
s_1398 = Add(s_1398, Call(box3_18, V.Undef, C_1397, Lit(ref _sh[95], _ln[95], Arr(((V)(0D)), ((V)(55D)), ((V)(33D))), ((V)(9D)), ((V)(12D)), ((V)(5D)), ((V)(1D)), ((V)("#1b1c20")), ((V)(0.5)), Lit(ref _sh[94], _ln[94], ((V)(string.Concat("<circle cx=\"4.5\" cy=\"3.6\" r=\"1.6\" fill=\"#ff3b4a\" opacity=\"0.85\"/><circle cx=\"4.5\" cy=\"8.2\" r=\"1.6\" fill=\"#3b7bff\" opacity=\"0.85\"/><circle cx=\"4\" cy=\"3.1\" r=\"0.5\" fill=\"#ffffff\" opacity=\"0.6\"/><circle cx=\"4\" cy=\"7.7\" r=\"0.5\" fill=\"#ffffff\" opacity=\"0.6\"/>", "")))), ((V)(0.3)))));
InvokeC(Arr(((V)((-18D))), ((V)(18D))), "forEach", ref _mc1413[98], Fn((V _arrowThis1429, int _argc1422, V z_1428, V _a1425, V _a1426, V _a1427, V[] _rest1423) => {
return (s_1398 = Add(s_1398, Add(Add(Call(cyl3_19, V.Undef, C_1397, Arr(((V)((-22D))), ((V)(75D)), z_1428), Arr(((V)((-22D))), ((V)(79D)), z_1428), ((V)(0.9)), ((V)("#3a3d43")), Lit(ref _sh[96], _ln[96], ((V)("metal")), ((V)(0.25)))), Call(cyl3_19, V.Undef, C_1397, Arr(((V)(22D)), ((V)(75D)), z_1428), Arr(((V)(22D)), ((V)(79D)), z_1428), ((V)(0.9)), ((V)("#3a3d43")), Lit(ref _sh[97], _ln[97], ((V)("metal")), ((V)(0.25))))), Call(cyl3_19, V.Undef, C_1397, Arr(((V)((-22D))), ((V)(79D)), z_1428), Arr(((V)(22D)), ((V)(79D)), z_1428), ((V)(1D)), ((V)("#4a4d53")), Lit(ref _sh[98], _ln[98], ((V)("metal")), ((V)(0.25)))))));
}, 1, "", true));
s_1398 = Add(s_1398, Call(cyl3_19, V.Undef, C_1397, Arr(((V)(6D)), ((V)(75D)), ((V)((-18D)))), Arr(((V)(6D)), ((V)(94D)), ((V)((-18D)))), ((V)(7D)), ((V)("#bfc4ca")), Lit(ref _sh[99], _ln[99], ((V)("metal")), ((V)("m11rib")), ((V)(0.35)))));
cb_1399 = InvokeC(Arr(Arr(((V)((-30D))), ((V)(52D)), ((V)((-28D)))), Arr(((V)((-36D))), ((V)(40D)), ((V)((-30D)))), Arr(((V)((-30D))), ((V)(26D)), ((V)((-28D)))), Arr(((V)((-27D))), ((V)(18D)), ((V)((-26D))))), "map", ref _mc1413[99], Fn((V _arrowThis1437, int _argc1430, V q_1436, V _a1433, V _a1434, V _a1435, V[] _rest1431) => {
return InvokeSpread(C_1397, "p", new ArrBuilder().Spread(q_1436).V);
}, 1, "", true));
cd_1400 = ((V)(string.Concat("M", ToStr(Call(P2_45, V.Undef, GetI(cb_1399, 0))), "C", ToStr(Call(P2_45, V.Undef, GetI(cb_1399, 1))), " ", ToStr(Call(P2_45, V.Undef, GetI(cb_1399, 2))), " ", ToStr(Call(P2_45, V.Undef, GetI(cb_1399, 3))))));
s_1398 = ((V)(JsStrBuf.Begin().V(s_1398).S(string.Concat("<path d=\"", ToStr(cd_1400), "\" stroke=\"#0e0f11\" stroke-width=\"2.2\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(cd_1400), "\" stroke=\"#4a4d52\" stroke-width=\"0.6\" fill=\"none\" transform=\"translate(-0.5 -0.3)\"/>")).End()));
return Lit(ref _sh[100], _ln[100], DEF11_49, s_1398, InvokeC(C_1397, "bb", ref _mc1413[100], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1438[74]);
return D_1314;
return default;
}, 1, "", true), ref _ic72[75]);
SetC(N_13, "tower11", Fn((V _arrowThis1446, int _argc1439, V S_1445, V _a1442, V _a1443, V _a1444, V[] _rest1440) => {
MC[] _mc1469 = _mc;
IC[] _ic1515 = _ic;
V on_1447 = default;
V D_1448 = default;
V tF_1449 = default;
V tS_1450 = default;
V subF_1451 = default;
V cF_1452 = default;
on_1447 = Call(isPlay_38, V.Undef, S_1445);
D_1448 = Lit(ref _sh[101], _ln[101], ((V)(124D)), ((V)(44D)), Fn((V _arrowThis1459, int _argc1453, V _a1455, V _a1456, V _a1457, V _a1458, V[] _rest1454) => {
return Arr();
}, 0, "build", true));
tF_1449 = ((V)(JsStrBuf.Begin().V(Add(Add(Add(Call(baffle_59, V.Undef, ((V)(16D)), ((V)(104D)), ((V)("#0f1012"))), Call(twt_58, V.Undef, ((V)(8D)), ((V)(8.5)), ((V)(2.6)), ((V)(1D)))), Call(woof_57, V.Undef, ((V)(8D)), ((V)(19.5)), ((V)(4.4)), on_1447, ((V)(0.05)), ((V)(1D)))), InvokeC(InvokeC(Arr(((V)(33D)), ((V)(46.5)), ((V)(60D)), ((V)(73.5))), "map", ref _mc1469[101], Fn((V _arrowThis1468, int _argc1460, V y_1466, V i_1467, V _a1464, V _a1465, V[] _rest1461) => {
return Call(woof_57, V.Undef, ((V)(8D)), y_1466, ((V)(5.6)), on_1447, ((V)((ToNum(i_1467) * 0.06))), ((V)(1D)));
}, 2, "", true)), "join", ref _mc1469[102], ((V)(""))))).S(string.Concat("<rect x=\"5\" y=\"86\" width=\"6\" height=\"1.6\" rx=\"0.8\" fill=\"#000000\"/><rect x=\"5\" y=\"91\" width=\"6\" height=\"1.6\" rx=\"0.8\" fill=\"#000000\"/><rect x=\"4\" y=\"98\" width=\"8\" height=\"2.4\" rx=\"0.4\" fill=\"#b9bec4\"/><text x=\"8\" y=\"99.8\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"1.3\" fill=\"#2a2c30\" letter-spacing=\"0.4\">ARRAY</text>")).End()));
tS_1450 = ((V)(string.Concat("<rect x=\"0\" y=\"0\" width=\"1.4\" height=\"104\" fill=\"#c9ced3\"/><rect x=\"18.6\" y=\"0\" width=\"1.4\" height=\"104\" fill=\"#c9ced3\"/>", "")));
subF_1451 = ((V)(JsStrBuf.Begin().V(Call(baffle_59, V.Undef, ((V)(24D)), ((V)(24D)), ((V)("#141518")))).S((Truthy(on_1447) ? string.Concat("<circle cx=\"12\" cy=\"12\" r=\"10.4\" fill=\"none\" stroke=\"#3fd0ff\" stroke-width=\"0.4\">", ToStr(Call(an_39, V.Undef, ((V)("stroke-opacity")), ((V)("0.9;0.3;0.9")), ((V)(0.46)))), "</circle>") : "")).V(Call(woof_57, V.Undef, ((V)(12D)), ((V)(12D)), ((V)(9.4)), on_1447, ((V)(0D)), ((V)(1D)))).End()));
cF_1452 = Add(Add(Add(Add(Add(Call(baffle_59, V.Undef, ((V)(50D)), ((V)(9D)), ((V)("#0f1012"))), Call(woof_57, V.Undef, ((V)(7D)), ((V)(4.5)), ((V)(3.4)), on_1447, ((V)(0.1)), ((V)(1D)))), Call(woof_57, V.Undef, ((V)(15D)), ((V)(4.5)), ((V)(3.4)), on_1447, ((V)(0.12)), ((V)(1D)))), Call(twt_58, V.Undef, ((V)(25D)), ((V)(4.5)), ((V)(2.2)), ((V)(1D)))), Call(woof_57, V.Undef, ((V)(35D)), ((V)(4.5)), ((V)(3.4)), on_1447, ((V)(0.14)), ((V)(1D)))), Call(woof_57, V.Undef, ((V)(43D)), ((V)(4.5)), ((V)(3.4)), on_1447, ((V)(0.16)), ((V)(1D))));
SetC(D_1448, "fx", Fn((V _arrowThis1477, int _argc1470, V ctx_1476, V _a1473, V _a1474, V _a1475, V[] _rest1471) => {
MC[] _mc1504 = _mc;
V C_1478 = default;
V L_1479 = default;
V glow_1480 = default;
C_1478 = Call(cam_17, V.Undef, ctx_1476);
L_1479 = Arr();
glow_1480 = Fn((V _arrowThis1491, int _argc1481, V x_1487, V z_1488, V rx_1489, V rz_1490, V[] _rest1482) => {
return Call(planeE_64, V.Undef, C_1478, x_1487, ((V)(0.06)), z_1488, rx_1489, rz_1490, ((V)("url(#m11cy)")), ((V)((Truthy(on_1447) ? 0.8 : 0.4))), (Truthy(on_1447) ? Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.5;0.95;0.5")), ((V)(0.46))) : ((V)(""))));
}, 4, "", true);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1504[104], Fn((V _arrowThis1499, int _argc1492, V sg_1498, V _a1495, V _a1496, V _a1497, V[] _rest1493) => {
MC[] _mc1503 = _mc;
double x_1500 = 0;
double a_1501 = 0;
V ax_1502 = default;
x_1500 = (ToNum(sg_1498) * 46D);
a_1501 = 0.34;
ax_1502 = Arr(Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(FdLibm.Cos(a_1501))), ((V)(FdLibm.Sin(a_1501)))), Arr(((V)(0D)), ((V)((-FdLibm.Sin(a_1501)))), ((V)(FdLibm.Cos(a_1501)))));
PushC(L_1479, ref _mc1503[103], Lit(ref _sh[107], _ln[107], Arr(((V)(x_1500)), ((V)(50D)), ((V)(0D))), Add(Add(Add(Add(Call(glow_1480, V.Undef, ((V)(x_1500)), ((V)(0D)), ((V)(18D)), ((V)(15D))), Call(shadow_21, V.Undef, C_1478, ((V)(x_1500)), ((V)(0D)), ((V)(13D)), ((V)(15D)), ((V)(0.8)))), Call(box3_18, V.Undef, C_1478, Lit(ref _sh[102], _ln[102], Arr(((V)(x_1500)), ((V)(0D)), ((V)(0D))), ((V)(20D)), ((V)(3D)), ((V)(24D)), ((V)(1D)), ((V)("#b9bec4")), ((V)("brush")), ((V)(0.8)), ((V)(0.3))))), Call(box3_18, V.Undef, C_1478, Lit(ref _sh[104], _ln[104], Arr(((V)(x_1500)), ((V)(3D)), ((V)(0D))), ((V)(16D)), ((V)(104D)), ((V)(20D)), ((V)(2.4)), ((V)("#121316")), ((V)(0.95)), Lit(ref _sh[103], _ln[103], tF_1449, tS_1450, tS_1450), ((V)("#000000")), ((V)(0.45)), ((V)(0.3))))), Call(box3_18, V.Undef, C_1478, Lit(ref _sh[106], _ln[106], Arr(((V)(x_1500)), ((V)(106.4)), ((V)((-1.5)))), ax_1502, ((V)(15D)), ((V)(6D)), ((V)(16D)), ((V)(2D)), ((V)("#141518")), ((V)(0.8)), Lit(ref _sh[105], _ln[105], ((V)(JsStrBuf.Begin().S(string.Concat("<rect width=\"15\" height=\"16\" rx=\"2\" fill=\"#0d0d0f\"/>", "")).V(Call(woof_57, V.Undef, ((V)(7.5)), ((V)(8D)), ((V)(5.2)), on_1447, ((V)(0.2)), ((V)(1D)))).End()))), ((V)("#000000")), ((V)(0.4)))))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-14D))), ((V)(14D))), "forEach", ref _mc1504[106], Fn((V _arrowThis1513, int _argc1505, V x_1511, V i_1512, V _a1509, V _a1510, V[] _rest1506) => {
MC[] _mc1514 = _mc;
return PushC(L_1479, ref _mc1514[105], Lit(ref _sh[110], _ln[110], Arr(x_1511, ((V)(12D)), ((V)((-8D)))), Add(Add(Call(glow_1480, V.Undef, x_1511, ((V)((-8D))), ((V)(15D)), ((V)(15D))), Call(shadow_21, V.Undef, C_1478, x_1511, ((V)((-8D))), ((V)(14D)), ((V)(14D)), ((V)(0.8)))), Call(box3_18, V.Undef, C_1478, Lit(ref _sh[109], _ln[109], Arr(x_1511, ((V)(0D)), ((V)((-8D)))), ((V)(24D)), ((V)(24D)), ((V)(24D)), ((V)(1.6)), ((V)("#141518")), ((V)("noise")), ((V)(0.5)), Lit(ref _sh[108], _ln[108], subF_1451), ((V)("#000000")), ((V)(0.45)))))));
}, 2, "", true));
PushC(L_1479, ref _mc1504[107], Lit(ref _sh[113], _ln[113], Arr(((V)(0D)), ((V)(28D)), ((V)((-6D)))), Call(box3_18, V.Undef, C_1478, Lit(ref _sh[112], _ln[112], Arr(((V)(0D)), ((V)(24D)), ((V)((-6D)))), ((V)(50D)), ((V)(9D)), ((V)(16D)), ((V)(1.6)), ((V)("#121316")), ((V)(0.95)), Lit(ref _sh[111], _ln[111], cF_1452), ((V)("#000000")), ((V)(0.45))))));
return Lit(ref _sh[114], _ln[114], DEF11_49, Call(zsort_51, V.Undef, C_1478, L_1479), InvokeC(C_1478, "bb", ref _mc1504[108], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1515[76]);
return D_1448;
return default;
}, 1, "", true), ref _ic72[77]);
SetC(N_13, "conc11", Fn((V _arrowThis1523, int _argc1516, V S_1522, V _a1519, V _a1520, V _a1521, V[] _rest1517) => {
MC[] _mc1550 = _mc;
IC[] _ic1680 = _ic;
V on_1524 = default;
double W_1525 = 0;
double Dd_1526 = 0;
double Hc_1527 = 0;
double TY_1528 = 0;
V D_1529 = default;
double BH_1530 = 0;
V flute_1531 = default;
V warmF_1532 = default;
V pumpAt_1533 = default;
V glass_1534 = default;
on_1524 = Call(isPlay_38, V.Undef, S_1522);
W_1525 = 120D;
Dd_1526 = 40D;
Hc_1527 = 40D;
TY_1528 = (Hc_1527 + 3.6);
D_1529 = Lit(ref _sh[115], _ln[115], ((V)(134D)), ((V)(54D)), Fn((V _arrowThis1541, int _argc1535, V _a1537, V _a1538, V _a1539, V _a1540, V[] _rest1536) => {
return Arr();
}, 0, "build", true));
BH_1530 = (Hc_1527 - 4D);
flute_1531 = ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_44, V.Undef, ((V)(29D)), Fn((V _arrowThis1549, int _argc1542, V i_1548, V _a1545, V _a1546, V _a1547, V[] _rest1543) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)((4D + (ToNum(i_1548) * 4D)))))), " 7V", NumStr((BH_1530 - 3D)), "\" stroke=\"#000000\" stroke-opacity=\"0.35\" stroke-width=\"0.7\"/><path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)((4.9 + (ToNum(i_1548) * 4D)))))), " 7V", NumStr((BH_1530 - 3D)), "\" stroke=\"#ffd9a8\" stroke-opacity=\"0.16\" stroke-width=\"0.5\"/>")));
}, 1, "", true)), "join", ref _mc1550[109], ((V)("")))).S(string.Concat("<rect x=\"0\" y=\"1.6\" width=\"", NumStr(W_1525), "\" height=\"3.4\" fill=\"#c99a44\"/><rect x=\"0\" y=\"1.6\" width=\"", NumStr(W_1525), "\" height=\"1\" fill=\"#fff0c0\" opacity=\"0.4\"/><text x=\"", NumStr((W_1525 / 2D)), "\" y=\"4.25\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"2.2\" letter-spacing=\"2.4\" fill=\"#3a2414\">CONCESSIONS</text>")).End()));
warmF_1532 = ((V)(string.Concat("<rect x=\"2\" y=\"0.8\" width=\"28\" height=\"3.8\" rx=\"0.8\" fill=\"#c4262c\"/><text x=\"16\" y=\"3.7\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"3\" fill=\"#ffd34a\" letter-spacing=\"1\">NACHOS</text>")));
pumpAt_1533 = Fn((V _arrowThis1559, int _argc1551, V C_1557, V p_1558, V _a1555, V _a1556, V[] _rest1552) => {
return Add(Call(cyl3_19, V.Undef, C_1557, Arr(((V)((-8D))), ((V)((TY_1528 + 17D))), ((V)((-8D)))), Arr(((V)((-8D))), ((V)(((TY_1528 + 21D) - ToNum(p_1558)))), ((V)((-8D)))), ((V)(0.9)), ((V)("#d5d9dd")), Lit(ref _sh[116], _ln[116], ((V)("chrome")), ((V)(0.2)))), Call(box3_18, V.Undef, C_1557, Lit(ref _sh[117], _ln[117], Arr(((V)((-8D))), ((V)(((TY_1528 + 21D) - ToNum(p_1558)))), ((V)((-6D)))), ((V)(3.4)), ((V)(2D)), ((V)(9D)), ((V)(0.8)), ((V)("#1d1e21")), ((V)(0.5)), ((V)(0.25)))));
}, 2, "", true);
glass_1534 = Fn((V _arrowThis1571, int _argc1560, V C_1566, V x_1567, V z_1568, V col_1569, V[] _rest1561) => {
MC[] _mc1594 = _mc;
IC[] _ic1595 = _ic;
V R_1572 = default;
V b_1573 = default;
V seed_1570 = default;
seed_1570 = (_argc1560 > 4 ? _rest1561[0] : V.Undef);
R_1572 = Call(rng_37, V.Undef, seed_1570);
b_1573 = Call(byDepth_60, V.Undef, C_1566, Call(rep_44, V.Undef, ((V)(36D)), Fn((V _arrowThis1580, int _argc1574, V _a1576, V _a1577, V _a1578, V _a1579, V[] _rest1575) => {
double a_1581 = 0;
double d_1582 = 0;
a_1581 = ((ToNum(Call(R_1572, V.Undef)) * 2D) * PI_14);
d_1582 = (System.Math.Sqrt(ToNum(Call(R_1572, V.Undef))) * 3.3);
return Arr(Add(x_1567, ((V)((d_1582 * FdLibm.Cos(a_1581))))), ((V)(((TY_1528 + 1D) + (ToNum(Call(R_1572, V.Undef)) * 7.5)))), Add(z_1568, ((V)((d_1582 * FdLibm.Sin(a_1581))))), Call(R_1572, V.Undef));
return default;
}, 0, "", true)));
return ((V)(JsStrBuf.Begin().V(Add(Add(Call(cyl3_19, V.Undef, C_1566, Arr(x_1567, ((V)(TY_1528)), z_1568), Arr(x_1567, ((V)((TY_1528 + 11D))), z_1568), ((V)(4.2)), ((V)("#e6f2f6")), Lit(ref _sh[118], _ln[118], ((V)(0.18)), ((V)("gloss")), ((V)(1D)), ((V)("#8aa5b0")), ((V)(0.3)), ((V)(0.5)))), InvokeC(InvokeC(b_1573, "map", ref _mc1594[111], Fn((V _arrowThis1590, int _argc1583, V q_1589, V _a1586, V _a1587, V _a1588, V[] _rest1584) => {
MC[] _mc1592 = _mc;
IC[] _ic1593 = _ic;
V c_1591 = default;
c_1591 = InvokeC(C_1566, "P", ref _mc1592[110], q_1589);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_42, V.Undef, GetI(c_1591, 0))), "\" cy=\"", ToStr(Call(f1_42, V.Undef, GetI(c_1591, 1))), "\" r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetC(C_1566, "k", ref _ic1593[78])) * 0.95))))), "\" fill=\"", ToStr(GetIdx(col_1569, System.Math.Floor((ToNum(GetI(q_1589, 3)) * ToNum(GetLen(col_1569)))))), "\"/><circle cx=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetI(c_1591, 0)) - (ToNum(GetC(C_1566, "k", ref _ic1593[79])) * 0.3)))))), "\" cy=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetI(c_1591, 1)) - (ToNum(GetC(C_1566, "k", ref _ic1593[80])) * 0.3)))))), "\" r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetC(C_1566, "k", ref _ic1593[81])) * 0.3))))), "\" fill=\"#ffffff\" opacity=\"0.6\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1594[112], ((V)("")))), Call(cyl3_19, V.Undef, C_1566, Arr(x_1567, ((V)(TY_1528)), z_1568), Arr(x_1567, ((V)((TY_1528 + 11D))), z_1568), ((V)(4.2)), ((V)("#e6f2f6")), Lit(ref _sh[119], _ln[119], ((V)(0.16)), ((V)("gloss")), ((V)(1D)), ((V)(0D)))))).S(string.Concat("<g transform=\"", ToStr(Call(tanF_22, V.Undef, C_1566, x_1567, z_1568, ((V)(4.25)), ((V)((ToNum(GetC(C_1566, "thV", ref _ic1595[82])) - 0.6))), ((V)((TY_1528 + 10D))))), "\"><rect x=\"-0.4\" width=\"0.8\" height=\"8.5\" rx=\"0.4\" fill=\"#ffffff\" opacity=\"0.5\"/></g>")).V(Call(cyl3_19, V.Undef, C_1566, Arr(x_1567, ((V)((TY_1528 + 11D))), z_1568), Arr(x_1567, ((V)((TY_1528 + 12.6))), z_1568), ((V)(4.4)), ((V)("#d5d9dd")), Lit(ref _sh[120], _ln[120], ((V)("chrome")), ((V)(0.25))))).V(Call(sph_20, V.Undef, C_1566, Arr(x_1567, ((V)((TY_1528 + 13.4))), z_1568), ((V)(1D)), ((V)("#d5d9dd")))).End()));
return default;
}, 5, "", true);
SetC(D_1529, "fx", Fn((V _arrowThis1603, int _argc1596, V ctx_1602, V _a1599, V _a1600, V _a1601, V[] _rest1597) => {
MC[] _mc1615 = _mc;
IC[] _ic1634 = _ic;
V C_1604 = default;
V s_1605 = default;
V L_1606 = default;
C_1604 = Call(cam_17, V.Undef, ctx_1602);
s_1605 = Add(Call(shadow_21, V.Undef, C_1604, ((V)(0D)), ((V)(2D)), ((V)(70D)), ((V)(30D)), ((V)(0.85))), Call(planeE_64, V.Undef, C_1604, ((V)(0D)), ((V)(0.08)), ((V)(((Dd_1526 / 2D) + 6D))), ((V)(56D)), ((V)(7D)), ((V)("url(#m11warm)")), ((V)(0.5))));
s_1605 = Add(s_1605, Call(box3_18, V.Undef, C_1604, Lit(ref _sh[121], _ln[121], Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)((W_1525 - 2D))), ((V)(4D)), ((V)((Dd_1526 - 2D))), ((V)(0.8)), ((V)("#b88a3c")), ((V)("brush")), ((V)(0.9)), ((V)(0.3)))));
s_1605 = Add(s_1605, Call(box3_18, V.Undef, C_1604, Lit(ref _sh[123], _ln[123], Arr(((V)(0D)), ((V)(4D)), ((V)(0D))), ((V)(W_1525)), ((V)(BH_1530)), ((V)(Dd_1526)), ((V)(0.8)), ((V)("#4a2c18")), ((V)("wood")), ((V)(0.35)), Lit(ref _sh[122], _ln[122], flute_1531, InvokeC(Call(rep_44, V.Undef, ((V)(9D)), Fn((V _arrowThis1614, int _argc1607, V i_1613, V _a1610, V _a1611, V _a1612, V[] _rest1608) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)((4D + (ToNum(i_1613) * 4D)))))), " 7V", NumStr((BH_1530 - 3D)), "\" stroke=\"#000000\" stroke-opacity=\"0.35\" stroke-width=\"0.7\"/>")));
}, 1, "", true)), "join", ref _mc1615[113], ((V)(""))), InvokeC(Call(rep_44, V.Undef, ((V)(9D)), Fn((V _arrowThis1623, int _argc1616, V i_1622, V _a1619, V _a1620, V _a1621, V[] _rest1617) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)((4D + (ToNum(i_1622) * 4D)))))), " 7V", NumStr((BH_1530 - 3D)), "\" stroke=\"#000000\" stroke-opacity=\"0.35\" stroke-width=\"0.7\"/>")));
}, 1, "", true)), "join", ref _mc1615[114], ((V)("")))), ((V)("#1a0d04")), ((V)(0.45)))));
s_1605 = Add(s_1605, Add(InvokeC(InvokeC(Arr(((V)((-50D))), ((V)(0D)), ((V)(50D))), "map", ref _mc1615[115], Fn((V _arrowThis1631, int _argc1624, V x_1630, V _a1627, V _a1628, V _a1629, V[] _rest1625) => {
return Call(cyl3_19, V.Undef, C_1604, Arr(x_1630, ((V)(8D)), ((V)((Dd_1526 / 2D)))), Arr(x_1630, ((V)(8D)), ((V)(((Dd_1526 / 2D) + 4D)))), ((V)(0.8)), ((V)("#c9993f")), Lit(ref _sh[124], _ln[124], ((V)("metal")), ((V)(0.2))));
}, 1, "", true)), "join", ref _mc1615[116], ((V)(""))), Call(cyl3_19, V.Undef, C_1604, Arr(((V)((-57D))), ((V)(8D)), ((V)(((Dd_1526 / 2D) + 4D)))), Arr(((V)(57D)), ((V)(8D)), ((V)(((Dd_1526 / 2D) + 4D)))), ((V)(1.3)), ((V)("#d4a64a")), Lit(ref _sh[125], _ln[125], ((V)("metal")), ((V)(0.3))))));
s_1605 = Add(s_1605, Call(box3_18, V.Undef, C_1604, Lit(ref _sh[126], _ln[126], Arr(((V)(0D)), ((V)(Hc_1527)), ((V)(1D))), ((V)((W_1525 + 6D))), ((V)(3.6)), ((V)((Dd_1526 + 6D))), ((V)(1D)), ((V)("#f2efe9")), ((V)("marb")), ((V)(0.5)), ((V)(0.6)), ((V)("#8f8a80")), ((V)(0.4)))));
L_1606 = Arr();
{
V G_1632 = default;
V lp_1633 = default;
G_1632 = Call(glassBox_56, V.Undef, C_1604, Arr(((V)((-36D))), ((V)((TY_1528 + 4D))), ((V)((-4D)))), ((V)(30D)), ((V)(17D)), ((V)(22D)));
lp_1633 = InvokeC(C_1604, "p", ref _mc1615[117], ((V)((-36D))), ((V)((TY_1528 + 18D))), ((V)((-4D))));
PushC(L_1606, ref _mc1615[118], Lit(ref _sh[130], _ln[130], Arr(((V)((-36D))), ((V)((TY_1528 + 10D))), ((V)((-4D)))), ((V)(JsStrBuf.Begin().V(Add(Add(Call(box3_18, V.Undef, C_1604, Lit(ref _sh[127], _ln[127], Arr(((V)((-36D))), ((V)(TY_1528)), ((V)((-4D)))), ((V)(32D)), ((V)(4D)), ((V)(24D)), ((V)(0.8)), ((V)("#c9ced3")), ((V)("brush")), ((V)(0.6)), ((V)(0.3)))), GetC(G_1632, "back", ref _ic1634[83])), Call(chips_63, V.Undef, C_1604, ((V)((-36D))), ((V)((-4D))), ((V)(12D)), ((V)(8.5)), ((V)((TY_1528 + 4.2))), ((V)(7D)), ((V)(64D)), ((V)("nacho"))))).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_42, V.Undef, GetI(lp_1633, 0))), "\" cy=\"", ToStr(Call(f1_42, V.Undef, Add(GetI(lp_1633, 1), ((V)((5D * ToNum(GetC(C_1604, "k", ref _ic1634[84])))))))), "\" rx=\"", ToStr(Call(f1_42, V.Undef, ((V)((16D * ToNum(GetC(C_1604, "k", ref _ic1634[85]))))))), "\" ry=\"", ToStr(Call(f1_42, V.Undef, ((V)((9D * ToNum(GetC(C_1604, "k", ref _ic1634[86]))))))), "\" fill=\"url(#m11warm)\" opacity=\"", NumStr((Truthy(on_1524) ? 0.85 : 0.45)), "\">", ToStr((Truthy(on_1524) ? Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.65;1;0.7;0.95;0.65")), ((V)(1.4))) : ((V)("")))), "</ellipse>")).V(GetC(G_1632, "front", ref _ic1634[87])).V(Call(box3_18, V.Undef, C_1604, Lit(ref _sh[129], _ln[129], Arr(((V)((-36D))), ((V)((TY_1528 + 21D))), ((V)((-4D)))), ((V)(32D)), ((V)(5.4)), ((V)(24D)), ((V)(0.8)), ((V)("#c9ced3")), ((V)("brush")), ((V)(0.6)), Lit(ref _sh[128], _ln[128], warmF_1532), ((V)(0.3))))).V((Truthy(on_1524) ? Call(mist_27, V.Undef, C_1604, ((V)((-36D))), ((V)((TY_1528 + 26D))), ((V)((-4D))), ((V)(3D)), ((V)(0.8))) : ((V)("")))).End()))));
}
{
V cw_1635 = default;
V n0_1636 = default;
V n1_1637 = default;
cw_1635 = ((V)(string.Concat("<rect x=\"2.5\" y=\"4\" width=\"7\" height=\"9\" rx=\"1\" fill=\"#2a2a2a\"/><rect x=\"3\" y=\"", NumStr((Truthy(on_1524) ? 7.8 : 6.6)), "\" width=\"6\" height=\"", NumStr((Truthy(on_1524) ? 4.8 : 6D)), "\" rx=\"0.8\" fill=\"#f2a21c\"/><rect x=\"3\" y=\"", NumStr((Truthy(on_1524) ? 7.8 : 6.6)), "\" width=\"2\" height=\"", NumStr((Truthy(on_1524) ? 4.8 : 6D)), "\" fill=\"#ffffff\" opacity=\"0.25\"/><text x=\"6\" y=\"2.8\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"1.5\" fill=\"#c4262c\">CHEESE</text>")));
PushC(L_1606, ref _mc1615[119], Lit(ref _sh[138], _ln[138], Arr(((V)((-8D))), ((V)((TY_1528 + 8D))), ((V)((-8D)))), Add(Add(Add(Call(box3_18, V.Undef, C_1604, Lit(ref _sh[132], _ln[132], Arr(((V)((-8D))), ((V)(TY_1528)), ((V)((-8D)))), ((V)(12D)), ((V)(17D)), ((V)(13D)), ((V)(1D)), ((V)("#d5d9dd")), ((V)("brush")), ((V)(0.5)), Lit(ref _sh[131], _ln[131], cw_1635), ((V)(0.3)))), (Truthy(on_1524) ? Add(Call(cyl3_19, V.Undef, C_1604, Arr(((V)((-8D))), ((V)((TY_1528 + 17D))), ((V)((-8D)))), Arr(((V)((-8D))), ((V)((TY_1528 + 19.2))), ((V)((-8D)))), ((V)(0.9)), ((V)("#d5d9dd")), Lit(ref _sh[133], _ln[133], ((V)("chrome")), ((V)(0.2)))), Call(slide_53, V.Undef, C_1604, Add(Call(cyl3_19, V.Undef, C_1604, Arr(((V)((-8D))), ((V)((TY_1528 + 19.2))), ((V)((-8D)))), Arr(((V)((-8D))), ((V)((TY_1528 + 21D))), ((V)((-8D)))), ((V)(0.9)), ((V)("#d5d9dd")), Lit(ref _sh[134], _ln[134], ((V)("chrome")), ((V)(0.2)))), Call(box3_18, V.Undef, C_1604, Lit(ref _sh[135], _ln[135], Arr(((V)((-8D))), ((V)((TY_1528 + 21D))), ((V)((-6D)))), ((V)(3.4)), ((V)(2D)), ((V)(9D)), ((V)(0.8)), ((V)("#1d1e21")), ((V)(0.5)), ((V)(0.25))))), Arr(((V)((-8D))), ((V)((TY_1528 + 21D))), ((V)((-6D)))), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1.8))), ((V)(0D))), Arr(((V)(0D)), ((V)((-1.8))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("0;0.3;0.62;1")), ((V)(0.9)))) : Call(pumpAt_1533, V.Undef, C_1604, ((V)(0D))))), Call(cyl3_19, V.Undef, C_1604, Arr(((V)((-8D))), ((V)((TY_1528 + 14D))), ((V)((-1.6)))), Arr(((V)((-8D))), ((V)((TY_1528 + 14D))), ((V)(2.6))), ((V)(0.85)), ((V)("#d5d9dd")), Lit(ref _sh[136], _ln[136], ((V)("chrome")), ((V)(0.2))))), Call(cyl3_19, V.Undef, C_1604, Arr(((V)((-8D))), ((V)((TY_1528 + 14D))), ((V)(2.6))), Arr(((V)((-8D))), ((V)((TY_1528 + 12.4))), ((V)(2.6))), ((V)(0.7)), ((V)("#d5d9dd")), Lit(ref _sh[137], _ln[137], ((V)("chrome")), ((V)(0.2)))))));
n0_1636 = InvokeC(C_1604, "p", ref _mc1615[120], ((V)((-8D))), ((V)((TY_1528 + 12.4))), ((V)(2.6)));
n1_1637 = InvokeC(C_1604, "p", ref _mc1615[121], ((V)((-8D))), ((V)((TY_1528 + 2.8))), ((V)(2.6)));
PushC(L_1606, ref _mc1615[122], Lit(ref _sh[141], _ln[141], Arr(((V)((-8D))), ((V)((TY_1528 + 2D))), ((V)(5D))), ((V)(JsStrBuf.Begin().V(Add(Add(Call(box3_18, V.Undef, C_1604, Lit(ref _sh[140], _ln[140], Arr(((V)((-8D))), ((V)(TY_1528)), ((V)(5D))), ((V)(13D)), ((V)(2.4)), ((V)(8D)), ((V)(1D)), ((V)("#151517")), ((V)(0.4)), Lit(ref _sh[139], _ln[139], ((V)(0.6))), ((V)(0.3)))), Call(chips_63, V.Undef, C_1604, ((V)((-8D))), ((V)(5D)), ((V)(5D)), ((V)(3D)), ((V)((TY_1528 + 2.2))), ((V)(1.6)), ((V)(22D)), ((V)("tray")))), Call(planeE_64, V.Undef, C_1604, ((V)((-8D))), ((V)((TY_1528 + 3.4))), ((V)(4.6)), ((V)((Truthy(on_1524) ? 3.6 : 2D))), ((V)((Truthy(on_1524) ? 2.4 : 1.3))), ((V)("#f5a41c")), ((V)(0.95)), (Truthy(on_1524) ? Add(Call(an_39, V.Undef, ((V)("rx")), ((V)("2;3.8;3.8")), ((V)(3D))), Call(an_39, V.Undef, ((V)("ry")), ((V)("1.3;2.5;2.5")), ((V)(3D)))) : ((V)("")))))).S((Truthy(on_1524) ? JsStrBuf.Begin().S(string.Concat("<path d=\"M", ToStr(Call(P2_45, V.Undef, n0_1636)), "L", ToStr(Call(P2_45, V.Undef, n1_1637)), "\" stroke=\"#f5a41c\" stroke-width=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetC(C_1604, "k", ref _ic1634[88])) * 0.9))))), "\" stroke-linecap=\"round\" stroke-dasharray=\"1.6 0.6\">", ToStr(Call(an_39, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-4.4")), ((V)(0.4)))), "</path>")).V(Call(mist_27, V.Undef, C_1604, ((V)((-8D))), ((V)((TY_1528 + 5D))), ((V)(5D)), ((V)(2D)), ((V)(0.5)))).End() : "")).End()))));
}
InvokeC(Arr(Arr(((V)(11D)), ((V)((-13D)))), Arr(((V)(18D)), ((V)((-13D)))), Arr(((V)(14.5)), ((V)((-6D))))), "forEach", ref _mc1615[124], Fn((V _arrowThis1649, int _argc1638, V _a1640, V _a1641, V _a1642, V _a1643, V[] _rest1639) => {
MC[] _mc1650 = _mc;
V x_1646 = default;
V z_1648 = default;
{ V _t1644 = ListOf(_a1640);
{ V _t1645 = GetIdx(_t1644, 0D);
x_1646 = _t1645; }
{ V _t1647 = GetIdx(_t1644, 1D);
z_1648 = _t1647; }
}
return PushC(L_1606, ref _mc1650[123], Lit(ref _sh[143], _ln[143], Arr(x_1646, ((V)((TY_1528 + 6D))), z_1648), Call(cyl3_19, V.Undef, C_1604, Arr(x_1646, ((V)(TY_1528)), z_1648), Arr(x_1646, ((V)((TY_1528 + 12D))), z_1648), ((V)(3.3)), ((V)("#f4f2ec")), Lit(ref _sh[142], _ln[142], ((V)(2.7)), ((V)("gloss")), ((V)("m11str")), ((V)(0.3))))));
}, 1, "", true));
PushC(L_1606, ref _mc1615[128], Lit(ref _sh[145], _ln[145], Arr(((V)(25D)), ((V)((TY_1528 + 5D))), ((V)((-5D)))), Add(InvokeC(Call(rep_44, V.Undef, ((V)(7D)), Fn((V _arrowThis1658, int _argc1651, V i_1657, V _a1654, V _a1655, V _a1656, V[] _rest1652) => {
MC[] _mc1662 = _mc;
IC[] _ic1663 = _ic;
double a_1659 = 0;
V p_1660 = default;
V q_1661 = default;
a_1659 = (ToNum(i_1657) * 0.9);
p_1660 = InvokeC(C_1604, "p", ref _mc1662[125], ((V)((25D + (FdLibm.Cos(a_1659) * 1.2)))), ((V)((TY_1528 + 10D))), ((V)(((-5D) + (FdLibm.Sin(a_1659) * 1.2)))));
q_1661 = InvokeC(C_1604, "p", ref _mc1662[126], ((V)((25D + (FdLibm.Cos(a_1659) * 2D)))), ((V)(((TY_1528 + 15D) + (ToNum(i_1657) % 3D)))), ((V)(((-5D) + (FdLibm.Sin(a_1659) * 2D)))));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(P2_45, V.Undef, p_1660)), "L", ToStr(Call(P2_45, V.Undef, q_1661)), "\" stroke=\"", ToStr(GetIdx(Arr(((V)("#d8283c")), ((V)("#ffffff")), ((V)("#2f6fe0")), ((V)("#f2c230"))), (ToNum(i_1657) % 4D))), "\" stroke-width=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetC(C_1604, "k", ref _ic1663[89])) * 0.5))))), "\" stroke-linecap=\"round\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1615[127], ((V)(""))), Call(cyl3_19, V.Undef, C_1604, Arr(((V)(25D)), ((V)(TY_1528)), ((V)((-5D)))), Arr(((V)(25D)), ((V)((TY_1528 + 10D))), ((V)((-5D)))), ((V)(2.4)), ((V)("#e6f2f6")), Lit(ref _sh[144], _ln[144], ((V)(0.3)), ((V)("gloss")), ((V)(0.3)))))));
InvokeC(Arr(Arr(((V)(36D)), ((V)((-11D))), Arr(((V)("#d8283c")), ((V)("#f2c230")), ((V)("#3fbf5a")))), Arr(((V)(47D)), ((V)((-11D))), Arr(((V)("#ff7ac8")), ((V)("#ffffff")), ((V)("#8fd8ff")))), Arr(((V)(41.5)), ((V)((-2D))), Arr(((V)("#5a2a12")), ((V)("#f5e6c8")), ((V)("#c98a2a"))))), "forEach", ref _mc1615[130], Fn((V _arrowThis1678, int _argc1664, V _a1666, V i_1670, V _a1668, V _a1669, V[] _rest1665) => {
MC[] _mc1679 = _mc;
V x_1673 = default;
V z_1675 = default;
V cl_1677 = default;
{ V _t1671 = ListOf(_a1666);
{ V _t1672 = GetIdx(_t1671, 0D);
x_1673 = _t1672; }
{ V _t1674 = GetIdx(_t1671, 1D);
z_1675 = _t1674; }
{ V _t1676 = GetIdx(_t1671, 2D);
cl_1677 = _t1676; }
}
return PushC(L_1606, ref _mc1679[129], Lit(ref _sh[146], _ln[146], Arr(x_1673, ((V)((TY_1528 + 6D))), z_1675), Add(Call(shadow_21, V.Undef, C_1604, x_1673, z_1675, ((V)(5D)), ((V)(5D)), ((V)(0.5)), ((V)((TY_1528 + 0.05)))), Call(glass_1534, V.Undef, C_1604, x_1673, z_1675, cl_1677, ((V)(JsStrBuf.Begin().S("jar").V(i_1670).End()))))));
}, 2, "", true));
s_1605 = Add(s_1605, Call(zsort_51, V.Undef, C_1604, L_1606));
return Lit(ref _sh[147], _ln[147], DEF11_49, s_1605, InvokeC(C_1604, "bb", ref _mc1615[131], ((V)(6D))));
return default;
}, 1, "", true), ref _ic1680[90]);
return D_1529;
return default;
}, 1, "", true), ref _ic72[91]);
SetC(N_13, "wine11", Fn((V _arrowThis1688, int _argc1681, V S_1687, V _a1684, V _a1685, V _a1686, V[] _rest1682) => {
IC[] _ic1902 = _ic;
V open_1689 = default;
double W_1690 = 0;
double Hc_1691 = 0;
double Dd_1692 = 0;
double PL_1693 = 0;
double DT_1694 = 0;
double ZF_1695 = 0;
double ID_1696 = 0;
double DW_1697 = 0;
double DH_1698 = 0;
V SS_1699 = default;
V D_1700 = default;
V doorAt_1701 = default;
V wineB_1702 = default;
V wglass_1703 = default;
V auger_1704 = default;
V augerA_1705 = default;
open_1689 = Call(isPlay_38, V.Undef, S_1687);
W_1690 = 80D;
Hc_1691 = 42D;
Dd_1692 = 34D;
PL_1693 = 4D;
DT_1694 = 2.4;
ZF_1695 = (Dd_1692 / 2D);
ID_1696 = 2.2;
DW_1697 = 38.8;
DH_1698 = ((Hc_1691 - PL_1693) - 1D);
SS_1699 = ((V)("#c3c8cd"));
D_1700 = Lit(ref _sh[148], _ln[148], ((V)(92D)), ((V)(46D)), Fn((V _arrowThis1712, int _argc1706, V _a1708, V _a1709, V _a1710, V _a1711, V[] _rest1707) => {
return Arr();
}, 0, "build", true));
doorAt_1701 = Fn((V _arrowThis1722, int _argc1713, V C_1719, V sg_1720, V th_1721, V _a1718, V[] _rest1714) => {
double t_1723 = 0;
V E_1724 = default;
V Z_1725 = default;
V hg_1726 = default;
V L_1727 = default;
V s_1728 = default;
V a1_1729 = default;
V a2_1730 = default;
V b1_1731 = default;
V b2_1732 = default;
t_1723 = ((ToNum(th_1721) * PI_14) / 180D);
E_1724 = Arr(((V)(((-ToNum(sg_1720)) * FdLibm.Cos(t_1723)))), ((V)(0D)), ((V)(FdLibm.Sin(t_1723))));
Z_1725 = Arr(((V)((ToNum(sg_1720) * FdLibm.Sin(t_1723)))), ((V)(0D)), ((V)(FdLibm.Cos(t_1723))));
hg_1726 = Arr(((V)(((ToNum(sg_1720) * W_1690) / 2D))), ((V)((PL_1693 + 0.5))), ((V)(ZF_1695)));
L_1727 = Fn((V _arrowThis1742, int _argc1733, V u_1739, V y_1740, V sd_1741, V _a1738, V[] _rest1734) => {
return Call(add_33, V.Undef, Call(add_33, V.Undef, hg_1726, Call(mul_35, V.Undef, E_1724, u_1739)), Call(add_33, V.Undef, Call(mul_35, V.Undef, Z_1725, sd_1741), Arr(((V)(0D)), y_1740, ((V)(0D)))));
}, 3, "", true);
s_1728 = Call(box3_18, V.Undef, C_1719, Lit(ref _sh[150], _ln[150], Call(add_33, V.Undef, hg_1726, Call(add_33, V.Undef, Call(mul_35, V.Undef, E_1724, ((V)((DW_1697 / 2D)))), Call(mul_35, V.Undef, Z_1725, ((V)((DT_1694 / 2D)))))), Arr(E_1724, Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), Z_1725), ((V)(DW_1697)), ((V)(DH_1698)), ((V)(DT_1694)), ((V)(0.8)), SS_1699, ((V)("brush")), ((V)(0.6)), Lit(ref _sh[149], _ln[149], Arr(((V)(3D)), ((V)(3D)), ((V)(3D)), ((V)(3D))), Arr(((V)(3D)), ((V)(3D)), ((V)(3D)), ((V)(3D)))), ((V)(0.35))));
s_1728 = Add(s_1728, Call(pane_54, V.Undef, C_1719, Call(L_1727, V.Undef, ((V)(3D)), ((V)((DH_1698 - 3D))), ((V)((DT_1694 * 0.5)))), E_1724, Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))), ((V)((DW_1697 - 6D))), ((V)((DH_1698 - 6D))), Lit(ref _sh[151], _ln[151], ((V)(0.26)), ((V)("#3c4a56")), ((V)(0.8)))));
a1_1729 = Call(L_1727, V.Undef, ((V)((DW_1697 - 3.4))), ((V)(9D)), ((V)(DT_1694)));
a2_1730 = Call(L_1727, V.Undef, ((V)((DW_1697 - 3.4))), ((V)(29D)), ((V)(DT_1694)));
b1_1731 = Call(L_1727, V.Undef, ((V)((DW_1697 - 3.4))), ((V)(9D)), ((V)((DT_1694 + 2D))));
b2_1732 = Call(L_1727, V.Undef, ((V)((DW_1697 - 3.4))), ((V)(29D)), ((V)((DT_1694 + 2D))));
s_1728 = Add(s_1728, Add(Add(Call(cyl3_19, V.Undef, C_1719, a1_1729, b1_1731, ((V)(0.6)), ((V)("#d9dde0")), Lit(ref _sh[152], _ln[152], ((V)("chrome")), ((V)(0.2)))), Call(cyl3_19, V.Undef, C_1719, a2_1730, b2_1732, ((V)(0.6)), ((V)("#d9dde0")), Lit(ref _sh[153], _ln[153], ((V)("chrome")), ((V)(0.2))))), Call(cyl3_19, V.Undef, C_1719, b1_1731, b2_1732, ((V)(0.85)), ((V)("#e2e5e8")), Lit(ref _sh[154], _ln[154], ((V)("chrome")), ((V)(0.25))))));
return s_1728;
return default;
}, 3, "", true);
wineB_1702 = Fn((V _arrowThis1754, int _argc1743, V C_1749, V x_1750, V y_1751, V z0_1752, V[] _rest1744) => {
V cap_1753 = default;
cap_1753 = (_argc1743 > 4 ? _rest1744[0] : V.Undef);
return Add(Add(Call(cyl3_19, V.Undef, C_1749, Arr(x_1750, y_1751, z0_1752), Arr(x_1750, y_1751, Add(z0_1752, ((V)(16D)))), ((V)(2.9)), ((V)("#1f3a26")), Lit(ref _sh[155], _ln[155], ((V)("gloss")), ((V)(0.25)))), Call(cyl3_19, V.Undef, C_1749, Arr(x_1750, y_1751, Add(z0_1752, ((V)(16D)))), Arr(x_1750, y_1751, Add(z0_1752, ((V)(19D)))), ((V)(2.9)), ((V)("#1f3a26")), Lit(ref _sh[156], _ln[156], ((V)(1.05)), ((V)("gloss")), ((V)(1D)), ((V)(0.25))))), Call(cyl3_19, V.Undef, C_1749, Arr(x_1750, y_1751, Add(z0_1752, ((V)(19D)))), Arr(x_1750, y_1751, Add(z0_1752, ((V)(21.6)))), ((V)(1.15)), cap_1753, Lit(ref _sh[157], _ln[157], ((V)("metal")), ((V)(0.2)))));
}, 5, "", true);
wglass_1703 = Fn((V _arrowThis1766, int _argc1755, V C_1761, V x_1762, V y_1763, V z_1764, V[] _rest1756) => {
V fill_1765 = default;
fill_1765 = (_argc1755 > 4 ? _rest1756[0] : V.Undef);
return Add(Add(Add(Call(cyl3_19, V.Undef, C_1761, Arr(x_1762, y_1763, z_1764), Arr(x_1762, Add(y_1763, ((V)(0.4))), z_1764), ((V)(2.2)), ((V)("#e6f2f6")), Lit(ref _sh[158], _ln[158], ((V)(0.5)), ((V)("gloss")), ((V)(0.2)))), Call(cyl3_19, V.Undef, C_1761, Arr(x_1762, Add(y_1763, ((V)(0.4))), z_1764), Arr(x_1762, Add(y_1763, ((V)(5.2))), z_1764), ((V)(0.32)), ((V)("#e6f2f6")), Lit(ref _sh[159], _ln[159], ((V)(0.6)), ((V)("gloss")), ((V)(0D))))), (Truthy(fill_1765) ? Call(cyl3_19, V.Undef, C_1761, Arr(x_1762, Add(y_1763, ((V)(5.4))), z_1764), Arr(x_1762, Add(y_1763, ((V)(7.4))), z_1764), ((V)(1.5)), ((V)("#6a0f1e")), Lit(ref _sh[160], _ln[160], ((V)(2.05)), ((V)("gloss")), ((V)(0.15)), ((V)("#8a1626")))) : ((V)("")))), Call(cyl3_19, V.Undef, C_1761, Arr(x_1762, Add(y_1763, ((V)(5.2))), z_1764), Arr(x_1762, Add(y_1763, ((V)(10.6))), z_1764), ((V)(1.5)), ((V)("#e6f2f6")), Lit(ref _sh[161], _ln[161], ((V)(2.7)), ((V)(0.25)), ((V)("gloss")), ((V)(1D)), ((V)("#9ab5c0")), ((V)(0.25)), ((V)(0.6)))));
}, 5, "", true);
auger_1704 = Fn((V _arrowThis1776, int _argc1767, V C_1773, V x_1774, V ph_1775, V _a1772, V[] _rest1768) => {
MC[] _mc1789 = _mc;
IC[] _ic1790 = _ic;
V P_1777 = default;
P_1777 = Call(rep_44, V.Undef, ((V)(40D)), Fn((V _arrowThis1785, int _argc1778, V i_1784, V _a1781, V _a1782, V _a1783, V[] _rest1779) => {
MC[] _mc1788 = _mc;
double z_1786 = 0;
V a_1787 = default;
z_1786 = ((-12D) + (ToNum(i_1784) * 0.36));
a_1787 = Add(((V)((z_1786 * 1.1))), ph_1775);
return InvokeC(C_1773, "p", ref _mc1788[132], Add(x_1774, ((V)((3.2 * FdLibm.Cos(ToNum(a_1787)))))), ((V)(((Hc_1691 + 18D) + (3.2 * FdLibm.Sin(ToNum(a_1787)))))), ((V)(z_1786)));
return default;
}, 1, "", true));
return ((V)(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(P_1777, "map", ref _mc1789[133], P2_45), "join", ref _mc1789[134], ((V)("L")))), "\" stroke=\"#ffffff\" stroke-opacity=\"0.6\" stroke-width=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetC(C_1773, "k", ref _ic1790[92])) * 0.55))))), "\" fill=\"none\" stroke-linecap=\"round\"/>")));
return default;
}, 3, "", true);
augerA_1705 = Fn((V _arrowThis1800, int _argc1791, V C_1797, V x_1798, V ph_1799, V _a1796, V[] _rest1792) => {
MC[] _mc1812 = _mc;
IC[] _ic1811 = _ic;
V ds_1801 = default;
ds_1801 = Call(rep_44, V.Undef, ((V)(13D)), Fn((V _arrowThis1809, int _argc1802, V j_1808, V _a1805, V _a1806, V _a1807, V[] _rest1803) => {
MC[] _mc1810 = _mc;
return GetI(InvokeC(Call(auger_1704, V.Undef, C_1797, x_1798, Add(ph_1799, ((V)((((2D * PI_14) * ToNum(j_1808)) / 12D))))), "match", ref _mc1810[135], NewRegExp(RX0, "d=\"([^\"]+)\"", "")), 1);
}, 1, "", true));
return ((V)(string.Concat("<path d=\"", ToStr(GetI(ds_1801, 0)), "\" stroke=\"#ffffff\" stroke-opacity=\"0.6\" stroke-width=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetC(C_1797, "k", ref _ic1811[93])) * 0.55))))), "\" fill=\"none\" stroke-linecap=\"round\"><animate attributeName=\"d\" values=\"", ToStr(InvokeC(ds_1801, "join", ref _mc1812[136], ((V)(";")))), "\" dur=\"0.8s\" repeatCount=\"indefinite\"/></path>")));
return default;
}, 3, "", true);
SetC(D_1700, "fx", Fn((V _arrowThis1820, int _argc1813, V ctx_1819, V _a1816, V _a1817, V _a1818, V[] _rest1814) => {
MC[] _mc1854 = _mc;
IC[] _ic1883 = _ic;
V C_1821 = default;
V s_1822 = default;
double xl_1823 = 0;
double yb_1824 = 0;
double yt_1825 = 0;
double zi_1826 = 0;
double IH_1827 = 0;
double IDp_1828 = 0;
V IN_1829 = default;
V WB_1830 = default;
double T_1831 = 0;
V L_1832 = default;
V tank_1833 = default;
C_1821 = Call(cam_17, V.Undef, ctx_1819);
s_1822 = Call(shadow_21, V.Undef, C_1821, ((V)(0D)), ((V)(0D)), ((V)(46D)), ((V)(24D)), ((V)(0.85)));
s_1822 = Add(s_1822, Call(box3_18, V.Undef, C_1821, Lit(ref _sh[162], _ln[162], Arr(((V)(0D)), ((V)(0D)), ((V)((-1D)))), ((V)((W_1690 - 2D))), ((V)(PL_1693)), ((V)((Dd_1692 - 2D))), ((V)(0.5)), ((V)("#111214")), ((V)(0.3)))));
xl_1823 = (((-W_1690) / 2D) + ID_1696);
yb_1824 = (PL_1693 + ID_1696);
yt_1825 = (Hc_1691 - ID_1696);
zi_1826 = (((-Dd_1692) / 2D) + ID_1696);
IH_1827 = (yt_1825 - yb_1824);
IDp_1828 = (ZF_1695 - zi_1826);
IN_1829 = ((V)("#1b1e24"));
s_1822 = ((V)(JsStrBuf.Begin().V(s_1822).S(string.Concat("<g transform=\"", ToStr(Call(FR_23, V.Undef, C_1821, Arr(((V)(xl_1823)), ((V)(yt_1825)), ((V)(zi_1826))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", ToStr(Call(f1_42, V.Undef, ((V)((W_1690 - (2D * ID_1696)))))), "\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)(IH_1827)))), "\" fill=\"", ToStr(IN_1829), "\"/><rect width=\"", ToStr(Call(f1_42, V.Undef, ((V)((W_1690 - (2D * ID_1696)))))), "\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)(IH_1827)))), "\" fill=\"url(#m10in)\"/><rect x=\"2\" y=\"0.6\" width=\"", ToStr(Call(f1_42, V.Undef, ((V)(((W_1690 - (2D * ID_1696)) - 4D))))), "\" height=\"1\" rx=\"0.5\" fill=\"#7fd8ff\" opacity=\"", NumStr((Truthy(open_1689) ? 1D : 0.8)), "\"/><ellipse cx=\"", ToStr(Call(f1_42, V.Undef, ((V)(((W_1690 - (2D * ID_1696)) / 2D))))), "\" cy=\"2\" rx=\"", ToStr(Call(f1_42, V.Undef, ((V)((W_1690 * 0.45))))), "\" ry=\"9\" fill=\"#5fc8ff\" opacity=\"0.14\"/></g>")).S(string.Concat("<g transform=\"", ToStr(Call(FR_23, V.Undef, C_1821, Arr(((V)(xl_1823)), ((V)(yt_1825)), ((V)(zi_1826))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", ToStr(Call(f1_42, V.Undef, ((V)(IDp_1828)))), "\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)(IH_1827)))), "\" fill=\"", ToStr(Call(shade_12, V.Undef, IN_1829, ((V)(0.8)))), "\"/></g><g transform=\"", ToStr(Call(FR_23, V.Undef, C_1821, Arr(((V)(xl_1823)), ((V)(yb_1824)), ((V)(zi_1826))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><rect width=\"", ToStr(Call(f1_42, V.Undef, ((V)((W_1690 - (2D * ID_1696)))))), "\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)(IDp_1828)))), "\" fill=\"", ToStr(Call(shade_12, V.Undef, IN_1829, ((V)(1.2)))), "\"/></g>")).End()));
WB_1830 = Arr();
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "forEach", ref _mc1854[140], Fn((V _arrowThis1841, int _argc1834, V r_1840, V _a1837, V _a1838, V _a1839, V[] _rest1835) => {
MC[] _mc1843 = _mc;
double y_1842 = 0;
y_1842 = ((yb_1824 + 1D) + (ToNum(r_1840) * 9D));
PushC(WB_1830, ref _mc1843[137], Lit(ref _sh[164], _ln[164], Arr(((V)((-20D))), ((V)((y_1842 - 0.5))), ((V)((-2D)))), Call(box3_18, V.Undef, C_1821, Lit(ref _sh[163], _ln[163], Arr(((V)((-20D))), ((V)(y_1842)), ((V)((-2D)))), ((V)((((W_1690 / 2D) - ID_1696) - 1.6))), ((V)(0.9)), ((V)((IDp_1828 - 2D))), ((V)(0.3)), ((V)("#d9b07a")), ((V)("wood")), ((V)(0.2))))));
InvokeC(Arr(((V)((-33D))), ((V)((-25D))), ((V)((-17D))), ((V)((-9D)))), "forEach", ref _mc1843[139], Fn((V _arrowThis1852, int _argc1844, V x_1850, V j_1851, V _a1848, V _a1849, V[] _rest1845) => {
MC[] _mc1853 = _mc;
return PushC(WB_1830, ref _mc1853[138], Lit(ref _sh[165], _ln[165], Arr(x_1850, ((V)((y_1842 + 3.8))), ((V)(2D))), Call(wineB_1702, V.Undef, C_1821, x_1850, ((V)((y_1842 + 3.8))), ((V)((-12D))), ((V)((NumTruthy((ToNum(Add(r_1840, j_1851)) % 2D)) ? "#c9a24a" : "#7a1c2a"))))));
}, 2, "", true));
return default;
}, 1, "", true));
s_1822 = Add(s_1822, Call(zsort_51, V.Undef, C_1821, WB_1830));
s_1822 = ((V)(JsStrBuf.Begin().V(s_1822).S(string.Concat("<g transform=\"", ToStr(Call(FR_23, V.Undef, C_1821, Arr(((V)((ID_1696 + 1.2))), ((V)((yb_1824 + 18D))), ((V)(zi_1826))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><rect width=\"", ToStr(Call(f1_42, V.Undef, ((V)((((W_1690 / 2D) - (2D * ID_1696)) - 1.2))))), "\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)((IDp_1828 - 1D))))), "\" fill=\"#cfe6ee\" opacity=\"0.4\"/><path d=\"M0 ", ToStr(Call(f1_42, V.Undef, ((V)((IDp_1828 - 1.2))))), "H", ToStr(Call(f1_42, V.Undef, ((V)((((W_1690 / 2D) - (2D * ID_1696)) - 1.2))))), "\" stroke=\"#ffffff\" stroke-opacity=\"0.7\" stroke-width=\"0.6\"/></g>")).End()));
InvokeC(Arr(((V)(8D)), ((V)(15.5)), ((V)(23D)), ((V)(30.5))), "forEach", ref _mc1854[141], Fn((V _arrowThis1863, int _argc1855, V x_1861, V i_1862, V _a1859, V _a1860, V[] _rest1856) => {
return (s_1822 = Add(s_1822, Call(can3_31, V.Undef, C_1821, x_1861, ((V)(yb_1824)), ((V)(2D)), ((V)(2.9)), ((V)(8.5)), GetK(Arr(((V)(4D)), ((V)(2D)), ((V)(3D)), ((V)(5D))), i_1862))));
}, 2, "", true));
InvokeC(Arr(((V)(10D)), ((V)(19D)), ((V)(28D))), "forEach", ref _mc1854[142], Fn((V _arrowThis1872, int _argc1864, V x_1870, V i_1871, V _a1868, V _a1869, V[] _rest1865) => {
return (s_1822 = Add(s_1822, Add(Add(Call(cyl3_19, V.Undef, C_1821, Arr(x_1870, ((V)((yb_1824 + 18D))), ((V)(2D))), Arr(x_1870, ((V)((yb_1824 + 26D))), ((V)(2D))), ((V)(2.2)), GetK(Arr(((V)("#ff8a2a")), ((V)("#7ed04a")), ((V)("#ff4f8a"))), i_1871), Lit(ref _sh[166], _ln[166], ((V)("gloss")), ((V)(0.85)), ((V)(0.25)))), Call(cyl3_19, V.Undef, C_1821, Arr(x_1870, ((V)((yb_1824 + 26D))), ((V)(2D))), Arr(x_1870, ((V)((yb_1824 + 29D))), ((V)(2D))), ((V)(2.2)), ((V)("#e8eef2")), Lit(ref _sh[167], _ln[167], ((V)(0.9)), ((V)("gloss")), ((V)(0.6)), ((V)(1D)), ((V)(0.2))))), Call(cyl3_19, V.Undef, C_1821, Arr(x_1870, ((V)((yb_1824 + 29D))), ((V)(2D))), Arr(x_1870, ((V)((yb_1824 + 30.4))), ((V)(2D))), ((V)(1D)), ((V)("#2a2c30")), Lit(ref _sh[168], _ln[168], ((V)("matte")), ((V)(0.2)))))));
}, 2, "", true));
if (Truthy(open_1689)) {
s_1822 = ((V)(JsStrBuf.Begin().V(s_1822).S(string.Concat("<g transform=\"", ToStr(Call(FR_23, V.Undef, C_1821, Arr(((V)(xl_1823)), ((V)(yt_1825)), ((V)(ZF_1695))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", ToStr(Call(f1_42, V.Undef, ((V)((W_1690 - (2D * ID_1696)))))), "\" height=\"", ToStr(Call(f1_42, V.Undef, ((V)(IH_1827)))), "\" fill=\"url(#m10cold)\">", ToStr(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.6;0.85;0.6")), ((V)(3D)))), "</rect></g>")).V(Call(mist_27, V.Undef, C_1821, ((V)((-18D))), ((V)((PL_1693 + 8D))), ((V)((ZF_1695 + 2D))), ((V)(3D)), ((V)(0.8)))).V(Call(mist_27, V.Undef, C_1821, ((V)(18D)), ((V)((PL_1693 + 8D))), ((V)((ZF_1695 + 2D))), ((V)(3D)), ((V)(0.8)))).End()));
}
s_1822 = Add(s_1822, Call(box3_18, V.Undef, C_1821, Lit(ref _sh[170], _ln[170], Arr(((V)(0D)), ((V)(PL_1693)), ((V)(0D))), ((V)(W_1690)), ((V)((Hc_1691 - PL_1693))), ((V)(Dd_1692)), ((V)(1D)), ((V)("#2a2d32")), ((V)("brush")), ((V)(0.3)), Lit(ref _sh[169], _ln[169], Arr(((V)(ID_1696)), ((V)(ID_1696)), ((V)(ID_1696)), ((V)(ID_1696)))), ((V)(0.4)))));
s_1822 = Add(s_1822, Call(box3_18, V.Undef, C_1821, Lit(ref _sh[171], _ln[171], Arr(((V)(0D)), ((V)(PL_1693)), ((V)((ZF_1695 - 1D)))), ((V)(2.4)), ((V)((Hc_1691 - PL_1693))), ((V)(2D)), ((V)(0.3)), ((V)("#2a2d32")), ((V)("brush")), ((V)(0.25)))));
if (!(Truthy(open_1689))) {
s_1822 = Add(s_1822, Add(Call(doorAt_1701, V.Undef, C_1821, ((V)((-1D))), ((V)(0D))), Call(doorAt_1701, V.Undef, C_1821, ((V)(1D)), ((V)(0D)))));
} else {
V A_1873 = default;
A_1873 = Call(easeA_26, V.Undef, ((V)(100D)), ((V)(9D)));
s_1822 = Add(s_1822, Call(flip_24, V.Undef, InvokeC(A_1873, "map", ref _mc1854[143], Fn((V _arrowThis1882, int _argc1874, V a_1880, V i_1881, V _a1878, V _a1879, V[] _rest1875) => {
return Lit(ref _sh[172], _ln[172], i_1881, Add(Call(doorAt_1701, V.Undef, C_1821, ((V)((-1D))), a_1880), Call(doorAt_1701, V.Undef, C_1821, ((V)(1D)), a_1880)));
}, 2, "", true)), GetLen(A_1873), ((V)(0.7))));
}
s_1822 = Add(s_1822, Call(box3_18, V.Undef, C_1821, Lit(ref _sh[173], _ln[173], Arr(((V)(0D)), ((V)(Hc_1691)), ((V)(1D))), ((V)((W_1690 + 4D))), ((V)(3D)), ((V)((Dd_1692 + 4D))), ((V)(0.8)), ((V)("#dcdad5")), ((V)("qz")), ((V)(0.45)), ((V)(0.6)), ((V)("#7a7873")), ((V)(0.35)))));
T_1831 = (Hc_1691 + 3D);
L_1832 = Arr();
PushC(L_1832, ref _mc1854[144], Lit(ref _sh[177], _ln[177], Arr(((V)((-30D))), ((V)((T_1831 + 8D))), ((V)((-6D)))), ((V)(JsStrBuf.Begin().V(Add(Add(Add(Call(shadow_21, V.Undef, C_1821, ((V)((-30D))), ((V)((-6D))), ((V)(4D)), ((V)(4D)), ((V)(0.5)), ((V)((T_1831 + 0.05)))), Call(cyl3_19, V.Undef, C_1821, Arr(((V)((-30D))), ((V)(T_1831)), ((V)((-6D)))), Arr(((V)((-30D))), ((V)((T_1831 + 12D))), ((V)((-6D)))), ((V)(3D)), ((V)("#1f3a26")), Lit(ref _sh[174], _ln[174], ((V)("gloss")), ((V)(0.3))))), Call(cyl3_19, V.Undef, C_1821, Arr(((V)((-30D))), ((V)((T_1831 + 12D))), ((V)((-6D)))), Arr(((V)((-30D))), ((V)((T_1831 + 15D))), ((V)((-6D)))), ((V)(3D)), ((V)("#1f3a26")), Lit(ref _sh[175], _ln[175], ((V)(1.1)), ((V)("gloss")), ((V)(1D)), ((V)(0.25))))), Call(cyl3_19, V.Undef, C_1821, Arr(((V)((-30D))), ((V)((T_1831 + 15D))), ((V)((-6D)))), Arr(((V)((-30D))), ((V)((T_1831 + 19D))), ((V)((-6D)))), ((V)(1.1)), ((V)("#7a1c2a")), Lit(ref _sh[176], _ln[176], ((V)("metal")), ((V)(0.2)))))).S(string.Concat("<g transform=\"", ToStr(Call(tanF_22, V.Undef, C_1821, ((V)((-30D))), ((V)((-6D))), ((V)(3.02)), GetC(C_1821, "thV", ref _ic1883[94]), ((V)((T_1831 + 9D))))), "\"><rect x=\"-2.2\" width=\"4.4\" height=\"5\" rx=\"0.4\" fill=\"#f3ead6\"/><text y=\"2.6\" text-anchor=\"middle\" font-family=\"Georgia,serif\" font-size=\"1.3\" fill=\"#5a1a1a\">Rouge</text><path d=\"M-1.5 3.6h3\" stroke=\"#b8913f\" stroke-width=\"0.3\"/></g>")).End()))));
InvokeC(L_1832, "push", ref _mc1854[145], Lit(ref _sh[178], _ln[178], Arr(((V)((-21D))), ((V)((T_1831 + 5D))), ((V)(3D))), Call(wglass_1703, V.Undef, C_1821, ((V)((-21D))), ((V)(T_1831)), ((V)(3D)), ((V)(1D)))), Lit(ref _sh[179], _ln[179], Arr(((V)((-14D))), ((V)((T_1831 + 5D))), ((V)((-3D)))), Call(wglass_1703, V.Undef, C_1821, ((V)((-14D))), ((V)(T_1831)), ((V)((-3D))), ((V)(1D)))));
tank_1833 = Fn((V _arrowThis1893, int _argc1884, V x_1890, V col_1891, V ph_1892, V _a1889, V[] _rest1885) => {
return Add(Add(Add(Add(Add(Call(box3_18, V.Undef, C_1821, Lit(ref _sh[180], _ln[180], Arr(x_1890, ((V)((T_1831 + 9D))), ((V)((-5D)))), ((V)(11.4)), ((V)(13D)), ((V)(16D)), ((V)(3D)), col_1891, ((V)(0.6)), ((V)(0.25)), Call(shade_12, V.Undef, col_1891, ((V)(0.5))))), Call(augerA_1705, V.Undef, C_1821, x_1890, ph_1892)), Call(box3_18, V.Undef, C_1821, Lit(ref _sh[181], _ln[181], Arr(x_1890, ((V)((T_1831 + 8D))), ((V)((-5D)))), ((V)(13D)), ((V)(19D)), ((V)(18D)), ((V)(4D)), ((V)("#eef6fa")), ((V)(0.24)), ((V)(1D)), ((V)(0.8)), ((V)("#8aa5b0")), ((V)(0.3)), ((V)(0.6))))), Call(box3_18, V.Undef, C_1821, Lit(ref _sh[182], _ln[182], Arr(x_1890, ((V)((T_1831 + 27D))), ((V)((-5D)))), ((V)(13.6)), ((V)(3.4)), ((V)(18.6)), ((V)(4D)), ((V)("#f4f5f6")), ((V)(0.5)), ((V)(0.3))))), Call(box3_18, V.Undef, C_1821, Lit(ref _sh[183], _ln[183], Arr(x_1890, ((V)((T_1831 + 3.2))), ((V)(7.4))), ((V)(2.6)), ((V)(4D)), ((V)(1.8)), ((V)(0.6)), col_1891, ((V)(0.6)), ((V)(0.2))))), Call(cyl3_19, V.Undef, C_1821, Arr(x_1890, ((V)((T_1831 + 3D))), ((V)(6.2))), Arr(x_1890, ((V)((T_1831 + 1.6))), ((V)(6.2))), ((V)(0.7)), ((V)("#2a2c30")), Lit(ref _sh[184], _ln[184], ((V)("matte")), ((V)(0.2)))));
}, 3, "", true);
PushC(L_1832, ref _mc1854[147], Lit(ref _sh[189], _ln[189], Arr(((V)(18D)), ((V)((T_1831 + 10D))), ((V)((-4D)))), Add(Add(Add(Add(Call(shadow_21, V.Undef, C_1821, ((V)(18D)), ((V)((-2D))), ((V)(18D)), ((V)(14D)), ((V)(0.6)), ((V)((T_1831 + 0.05)))), Call(box3_18, V.Undef, C_1821, Lit(ref _sh[186], _ln[186], Arr(((V)(18D)), ((V)(T_1831)), ((V)((-4D)))), ((V)(30D)), ((V)(8D)), ((V)(22D)), ((V)(1.2)), ((V)("#d0d4d8")), ((V)("brush")), ((V)(0.6)), Lit(ref _sh[185], _ln[185], ((V)(string.Concat("<text x=\"7.5\" y=\"6\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"1.6\" fill=\"#c4262c\">CHERRY</text><text x=\"22.5\" y=\"6\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"1.6\" fill=\"#2f6fe0\">BLUE RAZZ</text>")))), ((V)(0.3))))), Call(box3_18, V.Undef, C_1821, Lit(ref _sh[188], _ln[188], Arr(((V)(18D)), ((V)(T_1831)), ((V)(9.4))), ((V)(26D)), ((V)(1.6)), ((V)(5D)), ((V)(0.6)), ((V)("#3a3c40")), ((V)(0.25)), Lit(ref _sh[187], _ln[187], InvokeC(Call(rep_44, V.Undef, ((V)(9D)), Fn((V _arrowThis1901, int _argc1894, V i_1900, V _a1897, V _a1898, V _a1899, V[] _rest1895) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)((2D + (ToNum(i_1900) * 2.75)))))), " 0.8V4.2\" stroke=\"#1a1b1d\" stroke-width=\"0.6\"/>")));
}, 1, "", true)), "join", ref _mc1854[146], ((V)(""))))))), Call(tank_1833, V.Undef, ((V)(10.5)), ((V)("#d8283c")), ((V)(0D)))), Call(tank_1833, V.Undef, ((V)(25.5)), ((V)("#2f7ff0")), ((V)(0.8))))));
s_1822 = Add(s_1822, Call(zsort_51, V.Undef, C_1821, L_1832));
return Lit(ref _sh[190], _ln[190], DEF11_49, s_1822, InvokeC(C_1821, "bb", ref _mc1854[148], ((V)(6D))));
return default;
}, 1, "", true), ref _ic1902[95]);
return D_1700;
return default;
}, 1, "", true), ref _ic72[96]);
SetC(N_13, "chef11", Fn((V _arrowThis1910, int _argc1903, V S_1909, V _a1906, V _a1907, V _a1908, V[] _rest1904) => {
MC[] _mc1942 = _mc;
IC[] _ic2109 = _ic;
V on_1911 = default;
double W_1912 = 0;
double Hb_1913 = 0;
double Dd_1914 = 0;
double TY_1915 = 0;
V D_1916 = default;
V scr_1917 = default;
V baseF_1918 = default;
V backF_1919 = default;
V tube_1920 = default;
V arm_1921 = default;
V KP_1922 = default;
on_1911 = Call(isPlay_38, V.Undef, S_1909);
W_1912 = 100D;
Hb_1913 = 40D;
Dd_1914 = 46D;
TY_1915 = (Hb_1913 + 3D);
D_1916 = Lit(ref _sh[191], _ln[191], ((V)(112D)), ((V)(58D)), Fn((V _arrowThis1929, int _argc1923, V _a1925, V _a1926, V _a1927, V _a1928, V[] _rest1924) => {
return Arr();
}, 0, "build", true));
scr_1917 = ((V)((Truthy(on_1911) ? string.Concat("<text x=\"50\" y=\"12.4\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"2.6\" fill=\"#8ff6ff\">Preparing your snack\u2026</text><rect x=\"36\" y=\"15.6\" width=\"28\" height=\"1.6\" rx=\"0.8\" fill=\"#1d3a48\"/><rect x=\"36\" y=\"15.6\" width=\"28\" height=\"1.6\" rx=\"0.8\" fill=\"#5ff0ff\">", ToStr(Call(an_39, V.Undef, ((V)("width")), ((V)("0;28")), ((V)(4.8)))), "</rect>") : string.Concat("<text x=\"50\" y=\"12.6\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"3.6\" letter-spacing=\"1.2\" fill=\"#8ff6ff\">AI CHEF</text><text x=\"50\" y=\"17\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"1.8\" fill=\"#bfefff\">Tap to order</text>"))));
baseF_1918 = ((V)(JsStrBuf.Begin().S(string.Concat("<defs><linearGradient id=\"ch11s\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#16202c\"/><stop offset=\"1\" stop-color=\"#05070a\"/></linearGradient></defs><rect x=\"32\" y=\"5.4\" width=\"36\" height=\"19\" rx=\"2\" fill=\"url(#ch11s)\" stroke=\"#c9d3dc\" stroke-width=\"0.5\"/>", ToStr(scr_1917))).V(InvokeC(InvokeC(Arr(Arr(((V)("#ff7ac8")), ((V)(38D))), Arr(((V)("#f2c230")), ((V)(46D))), Arr(((V)("#5ff0ff")), ((V)(54D))), Arr(((V)("#9b7bff")), ((V)(62D)))), "map", ref _mc1942[149], Fn((V _arrowThis1941, int _argc1930, V _a1932, V _a1933, V _a1934, V _a1935, V[] _rest1931) => {
V c_1938 = default;
V x_1940 = default;
{ V _t1936 = ListOf(_a1932);
{ V _t1937 = GetIdx(_t1936, 0D);
c_1938 = _t1937; }
{ V _t1939 = GetIdx(_t1936, 1D);
x_1940 = _t1939; }
}
return ((V)(string.Concat("<circle cx=\"", ToStr(x_1940), "\" cy=\"21.4\" r=\"1.3\" fill=\"", ToStr(c_1938), "\" opacity=\"0.85\"/>")));
}, 1, "", true)), "join", ref _mc1942[150], ((V)("")))).S(string.Concat("<path d=\"M34 6.4H66\" stroke=\"#ffffff\" stroke-opacity=\"0.18\" stroke-width=\"0.4\"/>", "")).S(string.Concat("<rect x=\"7\" y=\"8\" width=\"18\" height=\"15\" rx=\"2\" fill=\"#0d1218\"/><rect x=\"7\" y=\"8\" width=\"18\" height=\"15\" rx=\"2\" fill=\"none\" stroke=\"#5ff0ff\" stroke-opacity=\"0.7\" stroke-width=\"0.5\"/><text x=\"16\" y=\"27\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"1.6\" letter-spacing=\"0.6\" fill=\"#7d8b98\">PICK UP</text>")).S(string.Concat("<path d=\"M3 1.4H", NumStr((W_1912 - 3D)), "\" stroke=\"#5ff0ff\" stroke-width=\"0.9\" stroke-linecap=\"round\"", (Truthy(on_1911) ? " stroke-dasharray=\"4 3\"" : ""), ">", ToStr((Truthy(on_1911) ? Call(an_39, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-14")), ((V)(0.8))) : ((V)("")))), "</path><rect x=\"0\" y=\"", NumStr((Hb_1913 - 3D)), "\" width=\"", NumStr(W_1912), "\" height=\"3\" fill=\"#000000\" opacity=\"0.08\"/>")).V(InvokeC(Call(rep_44, V.Undef, ((V)(6D)), Fn((V _arrowThis1950, int _argc1943, V i_1949, V _a1946, V _a1947, V _a1948, V[] _rest1944) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_42, V.Undef, ((V)((76D + (ToNum(i_1949) * 3D)))))), "\" y=\"10\" width=\"1.4\" height=\"12\" rx=\"0.7\" fill=\"#000000\" opacity=\"0.12\"/>")));
}, 1, "", true)), "join", ref _mc1942[151], ((V)("")))).End()));
backF_1919 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"4\" y=\"4\" width=\"92\" height=\"46\" rx=\"2\" fill=\"#0e131a\"/><rect x=\"4\" y=\"4\" width=\"92\" height=\"46\" rx=\"2\" fill=\"url(#m10v)\"/><text x=\"72\" y=\"12\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"4\" letter-spacing=\"1.6\" fill=\"#ff7ac8\" opacity=\"0.95\">CANDY LAB</text><text x=\"72\" y=\"12\" text-anchor=\"middle\" ", ToStr(FONT_46), " font-size=\"4\" letter-spacing=\"1.6\" fill=\"#ff7ac8\" opacity=\"0.35\" filter=\"url(#m10b1)\">CANDY LAB</text>")).V(InvokeC(Call(rep_44, V.Undef, ((V)(8D)), Fn((V _arrowThis1958, int _argc1951, V i_1957, V _a1954, V _a1955, V _a1956, V[] _rest1952) => {
return ((V)(string.Concat("<path d=\"M4 ", ToStr(Call(f1_42, V.Undef, ((V)((16D + (ToNum(i_1957) * 4.4)))))), "H96\" stroke=\"#5ff0ff\" stroke-opacity=\"0.05\" stroke-width=\"0.3\"/>")));
}, 1, "", true)), "join", ref _mc1942[152], ((V)("")))).End()));
tube_1920 = Fn((V _arrowThis1970, int _argc1959, V C_1965, V x_1966, V z_1967, V cl_1968, V[] _rest1960) => {
MC[] _mc1995 = _mc;
IC[] _ic1996 = _ic;
V R_1971 = default;
double y0_1972 = 0;
double y1_1973 = 0;
V b_1974 = default;
V seed_1969 = default;
seed_1969 = (_argc1959 > 4 ? _rest1960[0] : V.Undef);
R_1971 = Call(rng_37, V.Undef, seed_1969);
y0_1972 = (TY_1915 + 20D);
y1_1973 = (TY_1915 + 50D);
b_1974 = Call(byDepth_60, V.Undef, C_1965, Call(rep_44, V.Undef, ((V)(64D)), Fn((V _arrowThis1981, int _argc1975, V _a1977, V _a1978, V _a1979, V _a1980, V[] _rest1976) => {
double a_1982 = 0;
double d_1983 = 0;
a_1982 = ((ToNum(Call(R_1971, V.Undef)) * 2D) * PI_14);
d_1983 = (System.Math.Sqrt(ToNum(Call(R_1971, V.Undef))) * 3.4);
return Arr(Add(x_1966, ((V)((d_1983 * FdLibm.Cos(a_1982))))), ((V)(((y0_1972 + 0.8) + (ToNum(Call(R_1971, V.Undef)) * ((y1_1973 - y0_1972) - 6D))))), Add(z_1967, ((V)((d_1983 * FdLibm.Sin(a_1982))))), Call(R_1971, V.Undef));
return default;
}, 0, "", true)));
return ((V)(JsStrBuf.Begin().V(Add(Add(Call(cyl3_19, V.Undef, C_1965, Arr(x_1966, ((V)(y0_1972)), z_1967), Arr(x_1966, ((V)(y1_1973)), z_1967), ((V)(4.2)), ((V)("#e6f2f6")), Lit(ref _sh[192], _ln[192], ((V)(0.16)), ((V)("gloss")), ((V)(1D)), ((V)(0D)))), InvokeC(InvokeC(b_1974, "map", ref _mc1995[154], Fn((V _arrowThis1991, int _argc1984, V q_1990, V _a1987, V _a1988, V _a1989, V[] _rest1985) => {
MC[] _mc1993 = _mc;
IC[] _ic1994 = _ic;
V c_1992 = default;
c_1992 = InvokeC(C_1965, "P", ref _mc1993[153], q_1990);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_42, V.Undef, GetI(c_1992, 0))), "\" cy=\"", ToStr(Call(f1_42, V.Undef, GetI(c_1992, 1))), "\" r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetC(C_1965, "k", ref _ic1994[97])) * 1.05))))), "\" fill=\"", ToStr(GetIdx(cl_1968, System.Math.Floor((ToNum(GetI(q_1990, 3)) * ToNum(GetLen(cl_1968)))))), "\"/><circle cx=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetI(c_1992, 0)) - (ToNum(GetC(C_1965, "k", ref _ic1994[98])) * 0.32)))))), "\" cy=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetI(c_1992, 1)) - (ToNum(GetC(C_1965, "k", ref _ic1994[99])) * 0.34)))))), "\" r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetC(C_1965, "k", ref _ic1994[100])) * 0.32))))), "\" fill=\"#ffffff\" opacity=\"0.65\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1995[155], ((V)("")))), Call(cyl3_19, V.Undef, C_1965, Arr(x_1966, ((V)(y0_1972)), z_1967), Arr(x_1966, ((V)(y1_1973)), z_1967), ((V)(4.2)), ((V)("#e6f2f6")), Lit(ref _sh[193], _ln[193], ((V)(0.14)), ((V)("gloss")), ((V)(1D)), ((V)("#9ab5c0")), ((V)(0.3)), ((V)(0.5)))))).S(string.Concat("<g transform=\"", ToStr(Call(tanF_22, V.Undef, C_1965, x_1966, z_1967, ((V)(4.25)), ((V)((ToNum(GetC(C_1965, "thV", ref _ic1996[101])) - 0.6))), ((V)((y1_1973 - 1D))))), "\"><rect x=\"-0.4\" width=\"0.8\" height=\"26\" rx=\"0.4\" fill=\"#ffffff\" opacity=\"0.5\"/></g>")).V(Call(cyl3_19, V.Undef, C_1965, Arr(x_1966, ((V)(y1_1973)), z_1967), Arr(x_1966, ((V)((y1_1973 + 2D))), z_1967), ((V)(4.6)), ((V)("#dfe5ea")), Lit(ref _sh[194], _ln[194], ((V)("chrome")), ((V)(0.25))))).V(Call(cyl3_19, V.Undef, C_1965, Arr(x_1966, ((V)((y0_1972 - 1.6))), z_1967), Arr(x_1966, ((V)(y0_1972)), z_1967), ((V)(4.6)), ((V)("#dfe5ea")), Lit(ref _sh[195], _ln[195], ((V)("chrome")), ((V)(0.25))))).V(Call(cyl3_19, V.Undef, C_1965, Arr(x_1966, ((V)((y0_1972 - 1.6))), z_1967), Arr(x_1966, ((V)((TY_1915 + 15D))), z_1967), ((V)(2.4)), ((V)("#dfe5ea")), Lit(ref _sh[196], _ln[196], ((V)(1.1)), ((V)("chrome")), ((V)(0.25))))).End()));
return default;
}, 5, "", true);
arm_1921 = Fn((V _arrowThis2008, int _argc1997, V C_2003, V ps_2004, V al_2005, V be_2006, V[] _rest1998) => {
MC[] _mc2031 = _mc;
V B_2009 = default;
V dir_2010 = default;
V P1_2011 = default;
V P2v_2012 = default;
V P3_2013 = default;
V s_2014 = default;
V hold_2007 = default;
hold_2007 = (_argc1997 > 4 ? _rest1998[0] : V.Undef);
B_2009 = Arr(((V)(4D)), ((V)((TY_1915 + 8D))), ((V)(2D)));
dir_2010 = FnTup((V _arrowThis2022, int _argc2015, V a_2021, V _a2018, V _a2019, V _a2020, V[] _rest2016) => {
return new Tup(((V)((FdLibm.Sin(ToNum(a_2021)) * FdLibm.Sin(ToNum(ps_2004))))), ((V)(FdLibm.Cos(ToNum(a_2021)))), ((V)((FdLibm.Sin(ToNum(a_2021)) * FdLibm.Cos(ToNum(ps_2004))))));
}, 1, "", true);
P1_2011 = Call(add_33, V.Undef, B_2009, Call(mul_35, V.Undef, Call(dir_2010, V.Undef, al_2005), ((V)(18D))));
P2v_2012 = Call(add_33, V.Undef, P1_2011, Call(mul_35, V.Undef, Call(dir_2010, V.Undef, Add(al_2005, be_2006)), ((V)(16D))));
P3_2013 = Call(add_33, V.Undef, P2v_2012, Arr(((V)(0D)), ((V)((-3D))), ((V)(0D))));
s_2014 = Add(Add(Add(Add(Call(cyl3_19, V.Undef, C_2003, B_2009, P1_2011, ((V)(3.2)), ((V)("#f4f6f8")), Lit(ref _sh[197], _ln[197], ((V)("gloss")), ((V)(0.3)))), Call(sph_20, V.Undef, C_2003, P1_2011, ((V)(3.8)), ((V)("#b7c0ca")))), Call(cyl3_19, V.Undef, C_2003, P1_2011, P2v_2012, ((V)(2.6)), ((V)("#f4f6f8")), Lit(ref _sh[198], _ln[198], ((V)("gloss")), ((V)(0.3))))), Call(sph_20, V.Undef, C_2003, P2v_2012, ((V)(2.8)), ((V)("#b7c0ca")))), Call(cyl3_19, V.Undef, C_2003, P2v_2012, P3_2013, ((V)(1.2)), ((V)("#8f99a3")), Lit(ref _sh[199], _ln[199], ((V)("metal")), ((V)(0.25)))));
if (Truthy(hold_2007)) {
s_2014 = Add(s_2014, Add(Call(cyl3_19, V.Undef, C_2003, Call(add_33, V.Undef, P3_2013, Arr(((V)(0D)), ((V)((-9D))), ((V)(0D)))), Call(add_33, V.Undef, P3_2013, Arr(((V)(0D)), ((V)((-1.6))), ((V)(0D)))), ((V)(2.6)), ((V)("#f4f2ec")), Lit(ref _sh[200], _ln[200], ((V)(3.5)), ((V)("gloss")), ((V)("m11str")), ((V)(0.3)))), Call(heap_61, V.Undef, C_2003, GetI(P3_2013, 0), GetI(P3_2013, 2), ((V)(2.6)), ((V)(2.6)), ((V)((ToNum(GetI(P3_2013, 1)) - 2D))), ((V)(2D)), ((V)(9D)), ((V)("bk")), ((V)(0.85)))));
}
return Add(s_2014, InvokeC(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc2031[156], Fn((V _arrowThis2030, int _argc2023, V sg_2029, V _a2026, V _a2027, V _a2028, V[] _rest2024) => {
return Call(cyl3_19, V.Undef, C_2003, P3_2013, Call(add_33, V.Undef, P3_2013, Arr(((V)(((ToNum(sg_2029) * 1.6) * FdLibm.Cos(ToNum(ps_2004))))), ((V)((-2.6))), ((V)((((-ToNum(sg_2029)) * 1.6) * FdLibm.Sin(ToNum(ps_2004))))))), ((V)(0.5)), ((V)("#5a646e")), Lit(ref _sh[201], _ln[201], ((V)("metal")), ((V)(0D))));
}, 1, "", true)), "join", ref _mc2031[157], ((V)(""))));
return default;
}, 5, "", true);
KP_1922 = Arr(Arr(((V)(0.25)), ((V)(0.5)), ((V)(1.5)), ((V)(0D))), Arr(((V)((-1.75))), ((V)(1.15)), ((V)(0.65)), ((V)(0D))), Arr(((V)((-1.75))), ((V)(1.05)), ((V)(0.75)), ((V)(0D))), Arr(((V)((-0.4))), ((V)(0.75)), ((V)(1.1)), ((V)(0D))), Arr(((V)(1.75)), ((V)(1D)), ((V)(0.7)), ((V)(0D))), Arr(((V)(1.75)), ((V)(1D)), ((V)(0.75)), ((V)(1D))), Arr(((V)(0.6)), ((V)(0.85)), ((V)(0.9)), ((V)(1D))), Arr(((V)(0.25)), ((V)(0.95)), ((V)(0.75)), ((V)(1D))), Arr(((V)(0.25)), ((V)(0.5)), ((V)(1.5)), ((V)(0D))));
SetC(D_1916, "fx", Fn((V _arrowThis2039, int _argc2032, V ctx_2038, V _a2035, V _a2036, V _a2037, V[] _rest2033) => {
MC[] _mc2058 = _mc;
V C_2040 = default;
V s_2041 = default;
V L_2042 = default;
V fr_2043 = default;
C_2040 = Call(cam_17, V.Undef, ctx_2038);
s_2041 = Add(Call(shadow_21, V.Undef, C_2040, ((V)(0D)), ((V)(0D)), ((V)(58D)), ((V)(32D)), ((V)(0.85))), Call(planeE_64, V.Undef, C_2040, ((V)(0D)), ((V)(0.06)), ((V)(0D)), ((V)(56D)), ((V)(30D)), ((V)("url(#m11cy)")), ((V)((Truthy(on_1911) ? 0.6 : 0.35))), (Truthy(on_1911) ? Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.4;0.7;0.4")), ((V)(2D))) : ((V)("")))));
s_2041 = Add(s_2041, Call(box3_18, V.Undef, C_2040, Lit(ref _sh[203], _ln[203], Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)(W_1912)), ((V)(Hb_1913)), ((V)(Dd_1914)), ((V)(5D)), ((V)("#f3f5f7")), ((V)(0.8)), Lit(ref _sh[202], _ln[202], baseF_1918), ((V)(0.4)), ((V)(0.5)))));
s_2041 = Add(s_2041, Call(box3_18, V.Undef, C_2040, Lit(ref _sh[205], _ln[205], Arr(((V)(0D)), ((V)(Hb_1913)), ((V)(1D))), ((V)((W_1912 + 4D))), ((V)(3D)), ((V)((Dd_1914 + 4D))), ((V)(5.5)), ((V)("#e3e8ed")), ((V)(0.9)), Lit(ref _sh[204], _ln[204], ((V)(string.Concat("<path d=\"M5 2.2H", NumStr((W_1912 - 1D)), "\" stroke=\"#5ff0ff\" stroke-width=\"0.6\" stroke-opacity=\"0.8\"/>")))), ((V)(0.35)), ((V)(0.5)))));
s_2041 = Add(s_2041, Call(box3_18, V.Undef, C_2040, Lit(ref _sh[207], _ln[207], Arr(((V)(0D)), ((V)(TY_1915)), ((V)((((-Dd_1914) / 2D) + 4D)))), ((V)(W_1912)), ((V)(54D)), ((V)(8D)), ((V)(3D)), ((V)("#f3f5f7")), ((V)(0.7)), Lit(ref _sh[206], _ln[206], backF_1919), ((V)(0.35)), ((V)(0.5)))));
L_2042 = Arr();
InvokeC(Arr(Arr(((V)((-42D))), Arr(((V)("#ff5a8a")), ((V)("#ff9ac0")), ((V)("#ffffff")))), Arr(((V)((-31D))), Arr(((V)("#f2c230")), ((V)("#ff8a2a")), ((V)("#ffe9a0")))), Arr(((V)((-20D))), Arr(((V)("#5ff0ff")), ((V)("#9b7bff")), ((V)("#7ed04a"))))), "forEach", ref _mc2058[159], Fn((V _arrowThis2056, int _argc2044, V _a2046, V i_2050, V _a2048, V _a2049, V[] _rest2045) => {
MC[] _mc2057 = _mc;
V x_2053 = default;
V cl_2055 = default;
{ V _t2051 = ListOf(_a2046);
{ V _t2052 = GetIdx(_t2051, 0D);
x_2053 = _t2052; }
{ V _t2054 = GetIdx(_t2051, 1D);
cl_2055 = _t2054; }
}
return PushC(L_2042, ref _mc2057[158], Lit(ref _sh[208], _ln[208], Arr(x_2053, ((V)((TY_1915 + 30D))), ((V)((-12D)))), Call(tube_1920, V.Undef, C_2040, x_2053, ((V)((-12D))), cl_2055, ((V)(JsStrBuf.Begin().S("tb").V(i_2050).End())))));
}, 2, "", true));
PushC(L_2042, ref _mc2058[163], Lit(ref _sh[210], _ln[210], Arr(((V)((-31D))), ((V)((TY_1915 + 3D))), ((V)((-12D)))), Add(Call(cyl3_19, V.Undef, C_2040, Arr(((V)((-31D))), ((V)(TY_1915)), ((V)((-12D)))), Arr(((V)((-31D))), ((V)((TY_1915 + 7D))), ((V)((-12D)))), ((V)(2.4)), ((V)("#f4f2ec")), Lit(ref _sh[209], _ln[209], ((V)(3.2)), ((V)("gloss")), ((V)("m11str")), ((V)(0.3)))), (Truthy(on_1911) ? InvokeC(Call(rep_44, V.Undef, ((V)(4D)), Fn((V _arrowThis2066, int _argc2059, V i_2065, V _a2062, V _a2063, V _a2064, V[] _rest2060) => {
MC[] _mc2070 = _mc;
IC[] _ic2071 = _ic;
V a_2067 = default;
V b_2068 = default;
V c_2069 = default;
a_2067 = InvokeC(C_2040, "p", ref _mc2070[160], ((V)((-31D))), ((V)((TY_1915 + 14.6))), ((V)((-12D))));
b_2068 = InvokeC(C_2040, "p", ref _mc2070[161], ((V)((-31D))), ((V)((TY_1915 + 6.5))), ((V)((-12D))));
c_2069 = GetK(Arr(((V)("#ff5a8a")), ((V)("#f2c230")), ((V)("#5ff0ff")), ((V)("#7ed04a"))), i_2065);
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetC(C_2040, "k", ref _ic2071[102])) * 0.9))))), "\" fill=\"", ToStr(c_2069), "\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;1;1;0\" keyTimes=\"0;0.1;0.9;1\" dur=\"0.6s\" begin=\"", ToStr(Call(n4_43, V.Undef, ((V)(((-ToNum(i_2065)) * 0.15))))), "s\" repeatCount=\"indefinite\"/><animateMotion dur=\"0.6s\" begin=\"", ToStr(Call(n4_43, V.Undef, ((V)(((-ToNum(i_2065)) * 0.15))))), "s\" repeatCount=\"indefinite\" path=\"M", ToStr(Call(P2_45, V.Undef, a_2067)), "L", ToStr(Call(P2_45, V.Undef, b_2068)), "\"/></circle>")));
return default;
}, 1, "", true)), "join", ref _mc2058[162], ((V)(""))) : ((V)(""))))));
{
V ring_2072 = default;
V dome_2073 = default;
ring_2072 = Fn((V _arrowThis2082, int _argc2074, V y_2080, V r_2081, V _a2078, V _a2079, V[] _rest2075) => {
return Call(rep_44, V.Undef, ((V)(24D)), Fn((V _arrowThis2090, int _argc2083, V i_2089, V _a2086, V _a2087, V _a2088, V[] _rest2084) => {
MC[] _mc2092 = _mc;
double t_2091 = 0;
t_2091 = (((ToNum(i_2089) / 24D) * 2D) * PI_14);
return InvokeC(C_2040, "p", ref _mc2092[164], ((V)((36D + (ToNum(r_2081) * FdLibm.Cos(t_2091))))), y_2080, ((V)(((-6D) + (ToNum(r_2081) * FdLibm.Sin(t_2091))))));
return default;
}, 1, "", true));
}, 2, "", true);
dome_2073 = Call(hull_48, V.Undef, InvokeSpread(Arr(), "concat", new ArrBuilder().Add(Call(ring_2072, V.Undef, ((V)((TY_1915 + 5D))), ((V)(9.4)))).Spread(InvokeC(Arr(((V)(0.3)), ((V)(0.6)), ((V)(0.85)), ((V)(1D))), "map", ref _mc2058[165], Fn((V _arrowThis2100, int _argc2093, V k_2099, V _a2096, V _a2097, V _a2098, V[] _rest2094) => {
return Call(ring_2072, V.Undef, ((V)(((TY_1915 + 13D) + (9.4 * FdLibm.Sin(((ToNum(k_2099) * PI_14) / 2D)))))), ((V)((9.4 * FdLibm.Cos((((ToNum(k_2099) * PI_14) / 2D) * 0.98))))));
}, 1, "", true))).V));
PushC(L_2042, ref _mc2058[166], Lit(ref _sh[212], _ln[212], Arr(((V)(36D)), ((V)((TY_1915 + 8D))), ((V)((-6D)))), ((V)(JsStrBuf.Begin().V(Add(Call(cyl3_19, V.Undef, C_2040, Arr(((V)(36D)), ((V)(TY_1915)), ((V)((-6D)))), Arr(((V)(36D)), ((V)((TY_1915 + 5D))), ((V)((-6D)))), ((V)(10D)), ((V)("#dfe5ea")), Lit(ref _sh[211], _ln[211], ((V)("chrome")), ((V)(0.3)))), Call(heap_61, V.Undef, C_2040, ((V)(36D)), ((V)((-6D))), ((V)(7.4)), ((V)(7.4)), ((V)((TY_1915 + 5D))), ((V)(7D)), ((V)(46D)), ((V)("dome")), ((V)(1D))))).S(string.Concat("<path d=\"", ToStr(Call(pth_47, V.Undef, dome_2073)), "\" fill=\"#e6f2f6\" opacity=\"0.16\" stroke=\"#9ab5c0\" stroke-opacity=\"0.55\" stroke-width=\"0.35\"/><path d=\"", ToStr(Call(pth_47, V.Undef, dome_2073)), "\" fill=\"url(#m11gl)\" opacity=\"0.8\"/>")).V(Call(sph_20, V.Undef, C_2040, Arr(((V)(36D)), ((V)((TY_1915 + 23.4))), ((V)((-6D)))), ((V)(1.4)), ((V)("#dfe5ea")))).End()))));
}
PushC(L_2042, ref _mc2058[168], Lit(ref _sh[215], _ln[215], Arr(((V)(4D)), ((V)((TY_1915 + 2D))), ((V)(2D))), Add(Add(Add(Call(cyl3_19, V.Undef, C_2040, Arr(((V)(4D)), ((V)(TY_1915)), ((V)(2D))), Arr(((V)(4D)), ((V)((TY_1915 + 3D))), ((V)(2D))), ((V)(6.4)), ((V)("#dfe4ea")), Lit(ref _sh[213], _ln[213], ((V)("gloss")), ((V)(0.3)))), Call(cyl3_19, V.Undef, C_2040, Arr(((V)(4D)), ((V)((TY_1915 + 3D))), ((V)(2D))), Arr(((V)(4D)), ((V)((TY_1915 + 8D))), ((V)(2D))), ((V)(4.2)), ((V)("#f4f6f8")), Lit(ref _sh[214], _ln[214], ((V)("gloss")), ((V)(0.3))))), InvokeC(Call(planeE_64, V.Undef, C_2040, ((V)(4D)), ((V)((TY_1915 + 3.1))), ((V)(2D)), ((V)(5.4)), ((V)(5.4)), ((V)("none")), ((V)(1D))), "replace", ref _mc2058[167], ((V)("fill=\"none\"")), ((V)("fill=\"none\" stroke=\"#5ff0ff\" stroke-width=\"0.5\"")))), Call(sph_20, V.Undef, C_2040, Arr(((V)(4D)), ((V)((TY_1915 + 8D))), ((V)(2D))), ((V)(3.6)), ((V)("#c9d0d8"))))));
fr_2043 = Arr();
if (Truthy(on_1911)) {
{
double i_2101 = 0;
i_2101 = 0D;
while (true) {
if (!((i_2101 < (ToNum(GetLen(KP_1922)) - 1D)))) break;
{
double k_2103 = 0;
k_2103 = 0D;
while (true) {
if (!((k_2103 < 4D))) break;
V a_2105 = default;
V b_2106 = default;
double t_2107 = 0;
a_2105 = GetIdx(KP_1922, i_2101);
b_2106 = GetIdx(KP_1922, (i_2101 + 1D));
t_2107 = (k_2103 / 4D);
PushC(fr_2043, ref _mc2058[169], Call(arm_1921, V.Undef, C_2040, Add(GetI(a_2105, 0), ((V)(((ToNum(GetI(b_2106, 0)) - ToNum(GetI(a_2105, 0))) * t_2107)))), Add(GetI(a_2105, 1), ((V)(((ToNum(GetI(b_2106, 1)) - ToNum(GetI(a_2105, 1))) * t_2107)))), Add(GetI(a_2105, 2), ((V)(((ToNum(GetI(b_2106, 2)) - ToNum(GetI(a_2105, 2))) * t_2107)))), (NumTruthy(k_2103) ? (GetI(b_2106, 3) is var _t2108 && !Truthy(_t2108) ? _t2108 : GetI(a_2105, 3)) : GetI(a_2105, 3))));
k_2103++;
}
}
i_2101++;
}
}
}
PushC(L_2042, ref _mc2058[170], Lit(ref _sh[216], _ln[216], Arr(((V)(4D)), ((V)((TY_1915 + 10D))), ((V)(4D))), (Truthy(on_1911) ? Call(loopF_52, V.Undef, fr_2043, ((V)(6.4))) : Call(arm_1921, V.Undef, C_2040, GetI(GetI(KP_1922, 0), 0), GetI(GetI(KP_1922, 0), 1), GetI(GetI(KP_1922, 0), 2), ((V)(0D))))));
s_2041 = Add(s_2041, Call(zsort_51, V.Undef, C_2040, L_2042));
return Lit(ref _sh[217], _ln[217], DEF11_49, s_2041, InvokeC(C_2040, "bb", ref _mc2058[171], ((V)(6D))));
return default;
}, 1, "", true), ref _ic2109[103]);
return D_1916;
return default;
}, 1, "", true), ref _ic72[104]);
SetC(N_13, "mock11", Fn((V _arrowThis2117, int _argc2110, V S_2116, V _a2113, V _a2114, V _a2115, V[] _rest2111) => {
IC[] _ic2301 = _ic;
V open_2118 = default;
V D_2119 = default;
double Y_2120 = 0;
double RD0_2121 = 0;
V SC_2122 = default;
open_2118 = Call(isPlay_38, V.Undef, S_2116);
D_2119 = Lit(ref _sh[218], _ln[218], ((V)(64D)), ((V)(64D)), Fn((V _arrowThis2129, int _argc2123, V _a2125, V _a2126, V _a2127, V _a2128, V[] _rest2124) => {
return Arr();
}, 0, "build", true));
Y_2120 = 35D;
RD0_2121 = 19.5;
SC_2122 = Arr(Arr(((V)("#ff4fa0")), ((V)("#ffd0e6"))), Arr(((V)("#9bff4a")), ((V)("#eaffd0"))), Arr(((V)("#3fb6ff")), ((V)("#d6f2ff"))));
SetC(D_2119, "fx", Fn((V _arrowThis2137, int _argc2130, V ctx_2136, V _a2133, V _a2134, V _a2135, V[] _rest2131) => {
MC[] _mc2162 = _mc;
IC[] _ic2148 = _ic;
V C_2138 = default;
V th_2139 = default;
V s_2140 = default;
V defs_2141 = default;
double gl0_2142 = 0;
V liq_2143 = default;
double oy_2144 = 0;
V orb_2145 = default;
V op_2146 = default;
V dome_2147 = default;
C_2138 = Call(cam_17, V.Undef, ctx_2136);
th_2139 = GetC(C_2138, "thV", ref _ic2148[105]);
s_2140 = Add(Call(planeE_64, V.Undef, C_2138, ((V)(0D)), ((V)(0.06)), ((V)(0D)), ((V)(34D)), ((V)(34D)), ((V)("url(#m11cy)")), ((V)(0.55)), Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.4;0.65;0.4")), ((V)(3D)))), Call(shadow_21, V.Undef, C_2138, ((V)(0D)), ((V)(0D)), ((V)(28D)), ((V)(28D)), ((V)(0.7))));
defs_2141 = InvokeC(InvokeC(SC_2122, "map", ref _mc2162[172], Fn((V _arrowThis2161, int _argc2149, V _a2151, V i_2155, V _a2153, V _a2154, V[] _rest2150) => {
V a_2158 = default;
V b_2160 = default;
{ V _t2156 = ListOf(_a2151);
{ V _t2157 = GetIdx(_t2156, 0D);
a_2158 = _t2157; }
{ V _t2159 = GetIdx(_t2156, 1D);
b_2160 = _t2159; }
}
return ((V)(string.Concat("<radialGradient id=\"mk11g", ToStr(i_2155), "\" cx=\"35%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"", ToStr(b_2160), "\"/><stop offset=\"0.35\" stop-color=\"", ToStr(a_2158), "\"/><stop offset=\"1\" stop-color=\"", ToStr(Call(shade_12, V.Undef, a_2158, ((V)(0.45)))), "\"/></radialGradient>")));
}, 2, "", true)), "join", ref _mc2162[173], ((V)("")));
s_2140 = Add(s_2140, Add(Call(cyl3_19, V.Undef, C_2138, Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(32D)), ((V)(0D))), ((V)(24D)), ((V)("#f2f4f7")), Lit(ref _sh[219], _ln[219], ((V)(20D)), ((V)("gloss")), ((V)(1D)), ((V)(0.4)), ((V)(0.5)))), Call(cyl3_19, V.Undef, C_2138, Arr(((V)(0D)), ((V)(27.5)), ((V)(0D))), Arr(((V)(0D)), ((V)(29.2)), ((V)(0D))), ((V)(20.9)), ((V)("#5ff0ff")), Lit(ref _sh[220], _ln[220], ((V)("gloss")), ((V)(1D)), ((V)(0D)), ((V)(1.2))))));
{
V c_2163 = default;
c_2163 = InvokeC(C_2138, "p", ref _mc2162[174], ((V)(0D)), ((V)(28.3)), ((V)(0D)));
s_2140 = ((V)(JsStrBuf.Begin().V(s_2140).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_42, V.Undef, GetI(c_2163, 0))), "\" cy=\"", ToStr(Call(f1_42, V.Undef, GetI(c_2163, 1))), "\" rx=\"", ToStr(Call(f1_42, V.Undef, ((V)((24D * ToNum(GetC(C_2138, "k", ref _ic2148[106]))))))), "\" ry=\"", ToStr(Call(f1_42, V.Undef, ((V)((9D * ToNum(GetC(C_2138, "k", ref _ic2148[107]))))))), "\" fill=\"url(#m11cy)\" opacity=\"0.5\">", ToStr(Call(an_39, V.Undef, ((V)("opacity")), ((V)("0.3;0.6;0.3")), ((V)(2.4)))), "</ellipse>")).End()));
}
s_2140 = Add(s_2140, Call(cyl3_19, V.Undef, C_2138, Arr(((V)(0D)), ((V)(32D)), ((V)(0D))), Arr(((V)(0D)), ((V)(Y_2120)), ((V)(0D))), ((V)(21.5)), ((V)("#d9dee3")), Lit(ref _sh[221], _ln[221], ((V)("chrome")), ((V)(0.35)), Fn((V _arrowThis2171, int _argc2164, V cr_2170, V _a2167, V _a2168, V _a2169, V[] _rest2165) => {
MC[] _mc2180 = _mc;
return ((V)(JsStrBuf.Begin().S(string.Concat("<circle r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(cr_2170) * 0.9))))), "\" fill=\"none\" stroke=\"#9aa3ab\" stroke-width=\"0.5\"/>")).V(InvokeC(Call(rep_44, V.Undef, ((V)(12D)), Fn((V _arrowThis2179, int _argc2172, V i_2178, V _a2175, V _a2176, V _a2177, V[] _rest2173) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_42, V.Undef, ((V)(((ToNum(cr_2170) * 0.2) * FdLibm.Cos(((ToNum(i_2178) * PI_14) / 6D))))))), " ", ToStr(Call(f1_42, V.Undef, ((V)(((ToNum(cr_2170) * 0.2) * FdLibm.Sin(((ToNum(i_2178) * PI_14) / 6D))))))), "L", ToStr(Call(f1_42, V.Undef, ((V)(((ToNum(cr_2170) * 0.5) * FdLibm.Cos(((ToNum(i_2178) * PI_14) / 6D))))))), " ", ToStr(Call(f1_42, V.Undef, ((V)(((ToNum(cr_2170) * 0.5) * FdLibm.Sin(((ToNum(i_2178) * PI_14) / 6D))))))), "\" stroke=\"#aab2ba\" stroke-width=\"0.6\"/>")));
}, 1, "", true)), "join", ref _mc2180[175], ((V)("")))).End()));
}, 1, "cap", true))));
InvokeC(Arr(((V)((-0.6))), ((V)(0D)), ((V)(0.6))), "forEach", ref _mc2162[176], Fn((V _arrowThis2189, int _argc2181, V da_2187, V i_2188, V _a2185, V _a2186, V[] _rest2182) => {
V a_2190 = default;
V o_2191 = default;
V e_2192 = default;
a_2190 = Add(th_2139, da_2187);
o_2191 = Arr(((V)((20D * FdLibm.Sin(ToNum(a_2190))))), ((V)(31D)), ((V)((20D * FdLibm.Cos(ToNum(a_2190))))));
e_2192 = Arr(((V)((25D * FdLibm.Sin(ToNum(a_2190))))), ((V)(31D)), ((V)((25D * FdLibm.Cos(ToNum(a_2190))))));
s_2140 = Add(s_2140, Add(Add(Call(cyl3_19, V.Undef, C_2138, o_2191, e_2192, ((V)(1D)), ((V)("#d9dee3")), Lit(ref _sh[222], _ln[222], ((V)("chrome")), ((V)(0.25)))), Call(cyl3_19, V.Undef, C_2138, e_2192, Call(add_33, V.Undef, e_2192, Arr(((V)(0D)), ((V)((-3D))), ((V)(0D)))), ((V)(0.75)), ((V)("#d9dee3")), Lit(ref _sh[223], _ln[223], ((V)("chrome")), ((V)(0.2))))), Call(sph_20, V.Undef, C_2138, Call(add_33, V.Undef, o_2191, Arr(((V)(0D)), ((V)(2.6)), ((V)(0D)))), ((V)(1.3)), GetI(GetK(SC_2122, i_2188), 0))));
return default;
}, 2, "", true));
s_2140 = Add(s_2140, Call(cyl3_19, V.Undef, C_2138, Arr(((V)(0D)), ((V)(Y_2120)), ((V)(0D))), Arr(((V)(0D)), ((V)((Y_2120 + 4D))), ((V)(0D))), ((V)(3D)), ((V)("#d9dee3")), Lit(ref _sh[224], _ln[224], ((V)("chrome")), ((V)(0.25)))));
gl0_2142 = (Y_2120 + 4.6);
liq_2143 = Fn((V _arrowThis2200, int _argc2193, V L_2199, V _a2196, V _a2197, V _a2198, V[] _rest2194) => {
return Call(cyl3_19, V.Undef, C_2138, Arr(((V)(0D)), ((V)(gl0_2142)), ((V)(0D))), Arr(((V)(0D)), Add(((V)(gl0_2142)), L_2199), ((V)(0D))), ((V)(3.1)), ((V)("#ff4fa0")), Lit(ref _sh[225], _ln[225], ((V)((3.1 + (ToNum(L_2199) * 0.05)))), ((V)("gloss")), ((V)(0.88)), ((V)(0.2)), ((V)("#ff86c0"))));
}, 1, "", true);
s_2140 = Add(s_2140, Call(cyl3_19, V.Undef, C_2138, Arr(((V)(0D)), ((V)((Y_2120 + 4D))), ((V)(0D))), Arr(((V)(0D)), ((V)((Y_2120 + 4.6))), ((V)(0D))), ((V)(3.6)), ((V)("#e6f2f6")), Lit(ref _sh[226], _ln[226], ((V)(0.5)), ((V)("gloss")), ((V)(0.2)))));
if (Truthy(open_2118)) {
V LV_2201 = default;
V g0_2202 = default;
LV_2201 = Call(rep_44, V.Undef, ((V)(10D)), Fn((V _arrowThis2210, int _argc2203, V i_2209, V _a2206, V _a2207, V _a2208, V[] _rest2204) => {
return Add(((V)(5D)), i_2209);
}, 1, "", true));
s_2140 = Add(s_2140, Call(flip_24, V.Undef, InvokeC(LV_2201, "map", ref _mc2162[177], Fn((V _arrowThis2219, int _argc2211, V l_2217, V i_2218, V _a2215, V _a2216, V[] _rest2212) => {
return Lit(ref _sh[227], _ln[227], i_2218, Call(liq_2143, V.Undef, l_2217));
}, 2, "", true)), GetLen(LV_2201), ((V)(2.4))));
g0_2202 = InvokeC(C_2138, "p", ref _mc2162[178], ((V)(0D)), ((V)((gl0_2142 + 1D))), ((V)(0D)));
s_2140 = Add(s_2140, InvokeC(Call(rep_44, V.Undef, ((V)(6D)), Fn((V _arrowThis2227, int _argc2220, V i_2226, V _a2223, V _a2224, V _a2225, V[] _rest2221) => {
IC[] _ic2228 = _ic;
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetC(C_2138, "k", ref _ic2228[108])) * 0.35))))), "\" fill=\"#ffffff\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0.8;0\" dur=\"1.4s\" begin=\"", ToStr(Call(n4_43, V.Undef, ((V)(((-ToNum(i_2226)) * 0.23))))), "s\" repeatCount=\"indefinite\"/><animateMotion dur=\"1.4s\" begin=\"", ToStr(Call(n4_43, V.Undef, ((V)(((-ToNum(i_2226)) * 0.23))))), "s\" repeatCount=\"indefinite\" path=\"M", ToStr(Call(f1_42, V.Undef, Add(GetI(g0_2202, 0), ((V)(((((ToNum(i_2226) % 3D) - 1D) * ToNum(GetC(C_2138, "k", ref _ic2228[109]))) * 1.4)))))), " ", ToStr(Call(f1_42, V.Undef, GetI(g0_2202, 1))), "v", ToStr(Call(f1_42, V.Undef, ((V)(((-11D) * ToNum(GetC(C_2138, "k", ref _ic2228[110]))))))), "\"/></circle>")));
}, 1, "", true)), "join", ref _mc2162[179], ((V)(""))));
} else {
s_2140 = Add(s_2140, Call(liq_2143, V.Undef, ((V)(4D))));
}
s_2140 = Add(s_2140, Call(cyl3_19, V.Undef, C_2138, Arr(((V)(0D)), ((V)((Y_2120 + 4.6))), ((V)(0D))), Arr(((V)(0D)), ((V)((Y_2120 + 20D))), ((V)(0D))), ((V)(3.5)), ((V)("#e6f2f6")), Lit(ref _sh[228], _ln[228], ((V)(4.3)), ((V)(0.22)), ((V)("gloss")), ((V)(1D)), ((V)("#9ab5c0")), ((V)(0.25)), ((V)(0.6)))));
oy_2144 = (Truthy(open_2118) ? 58D : 52D);
orb_2145 = Call(rep_44, V.Undef, ((V)(32D)), Fn((V _arrowThis2236, int _argc2229, V i_2235, V _a2232, V _a2233, V _a2234, V[] _rest2230) => {
MC[] _mc2238 = _mc;
double t_2237 = 0;
t_2237 = (((ToNum(i_2235) / 32D) * 2D) * PI_14);
return InvokeC(C_2138, "p", ref _mc2238[180], ((V)((11D * FdLibm.Cos(t_2237)))), ((V)((oy_2144 + (1.6 * FdLibm.Sin((t_2237 * 2D)))))), ((V)((11D * FdLibm.Sin(t_2237)))));
return default;
}, 1, "", true));
op_2146 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(orb_2145, "map", ref _mc2162[181], P2_45), "join", ref _mc2162[182], ((V)("L")))).S("Z").End()));
s_2140 = Add(s_2140, InvokeC(InvokeC(SC_2122, "map", ref _mc2162[183], Fn((V _arrowThis2247, int _argc2239, V c_2245, V i_2246, V _a2243, V _a2244, V[] _rest2240) => {
IC[] _ic2248 = _ic;
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetC(C_2138, "k", ref _ic2248[111])) * 2.7))))), "\" fill=\"url(#mk11g", ToStr(i_2246), ")\"><animateMotion dur=\"", NumStr((Truthy(open_2118) ? 2.4 : 6D)), "s\" begin=\"", ToStr(Call(n4_43, V.Undef, ((V)(((-ToNum(i_2246)) * (Truthy(open_2118) ? 0.8 : 2D)))))), "s\" repeatCount=\"indefinite\" path=\"", ToStr(op_2146), "\"/></circle>")));
}, 2, "", true)), "join", ref _mc2162[184], ((V)(""))));
if (Truthy(open_2118)) {
V g_2249 = default;
g_2249 = InvokeC(C_2138, "p", ref _mc2162[185], ((V)(0D)), ((V)((gl0_2142 + 15D))), ((V)(0D)));
s_2140 = Add(s_2140, InvokeC(Call(rep_44, V.Undef, ((V)(6D)), Fn((V _arrowThis2257, int _argc2250, V i_2256, V _a2253, V _a2254, V _a2255, V[] _rest2251) => {
MC[] _mc2259 = _mc;
IC[] _ic2260 = _ic;
V st_2258 = default;
st_2258 = InvokeC(C_2138, "p", ref _mc2259[186], ((V)((11D * FdLibm.Cos(ToNum(i_2256))))), ((V)(oy_2144)), ((V)((11D * FdLibm.Sin(ToNum(i_2256))))));
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetC(C_2138, "k", ref _ic2260[112])) * 0.9))))), "\" fill=\"url(#mk11g", NumStr((ToNum(i_2256) % 3D)), ")\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;1;1;0\" keyTimes=\"0;0.1;0.85;1\" dur=\"1.2s\" begin=\"", ToStr(Call(n4_43, V.Undef, ((V)(((-ToNum(i_2256)) * 0.2))))), "s\" repeatCount=\"indefinite\"/><animateMotion dur=\"1.2s\" begin=\"", ToStr(Call(n4_43, V.Undef, ((V)(((-ToNum(i_2256)) * 0.2))))), "s\" repeatCount=\"indefinite\" path=\"M", ToStr(Call(P2_45, V.Undef, st_2258)), "Q", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(Add(GetI(st_2258, 0), GetI(g_2249, 0))) / 2D))))), " ", ToStr(Call(f1_42, V.Undef, ((V)((ToNum(GetI(st_2258, 1)) - 6D))))), " ", ToStr(Call(P2_45, V.Undef, g_2249)), "\"/></circle>")));
return default;
}, 1, "", true)), "join", ref _mc2162[187], ((V)(""))));
}
dome_2147 = Fn((V _arrowThis2268, int _argc2261, V dy_2267, V _a2264, V _a2265, V _a2266, V[] _rest2262) => {
MC[] _mc2300 = _mc;
V ring_2269 = default;
V y0_2270 = default;
V y1_2271 = default;
V P_2272 = default;
ring_2269 = Fn((V _arrowThis2281, int _argc2273, V y_2279, V r_2280, V _a2277, V _a2278, V[] _rest2274) => {
return Call(rep_44, V.Undef, ((V)(28D)), Fn((V _arrowThis2289, int _argc2282, V i_2288, V _a2285, V _a2286, V _a2287, V[] _rest2283) => {
MC[] _mc2291 = _mc;
double t_2290 = 0;
t_2290 = (((ToNum(i_2288) / 28D) * 2D) * PI_14);
return InvokeC(C_2138, "p", ref _mc2291[188], ((V)((ToNum(r_2280) * FdLibm.Cos(t_2290)))), y_2279, ((V)((ToNum(r_2280) * FdLibm.Sin(t_2290)))));
return default;
}, 1, "", true));
}, 2, "", true);
y0_2270 = Add(((V)(Y_2120)), dy_2267);
y1_2271 = Add(((V)((Y_2120 + 26D))), dy_2267);
P_2272 = Call(hull_48, V.Undef, InvokeSpread(Arr(), "concat", new ArrBuilder().Add(Call(ring_2269, V.Undef, y0_2270, ((V)(RD0_2121)))).Add(Call(ring_2269, V.Undef, y1_2271, ((V)(RD0_2121)))).Spread(InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.72)), ((V)(0.9)), ((V)(1D))), "map", ref _mc2300[189], Fn((V _arrowThis2299, int _argc2292, V k_2298, V _a2295, V _a2296, V _a2297, V[] _rest2293) => {
return Call(ring_2269, V.Undef, Add(y1_2271, ((V)(((RD0_2121 * 0.8) * FdLibm.Sin(((ToNum(k_2298) * PI_14) / 2D)))))), ((V)((RD0_2121 * FdLibm.Cos((((ToNum(k_2298) * PI_14) / 2D) * 0.97))))));
}, 1, "", true))).V));
return ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(Call(pth_47, V.Undef, P_2272)), "\" fill=\"#dff4ff\" opacity=\"0.15\"/><path d=\"", ToStr(Call(pth_47, V.Undef, P_2272)), "\" fill=\"url(#m11gl)\" opacity=\"0.75\"/><path d=\"", ToStr(Call(pth_47, V.Undef, P_2272)), "\" fill=\"none\" stroke=\"#9ab5c0\" stroke-opacity=\"0.6\" stroke-width=\"0.35\"/>")).S(string.Concat("<g transform=\"", ToStr(Call(tanF_22, V.Undef, C_2138, ((V)(0D)), ((V)(0D)), ((V)((RD0_2121 + 0.05))), ((V)((ToNum(th_2139) - 0.7))), Add(y1_2271, ((V)(4D))))), "\"><rect x=\"-0.6\" width=\"1.2\" height=\"26\" rx=\"0.6\" fill=\"#ffffff\" opacity=\"0.45\"/></g>")).V(Call(band_66, V.Undef, C_2138, Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), y0_2270, Add(y0_2270, ((V)(2D))), ((V)((RD0_2121 + 0.4))), ((V)("#d9dee3")), ((V)("chrome")))).V(Call(sph_20, V.Undef, C_2138, Arr(((V)(0D)), Add(Add(y1_2271, ((V)((RD0_2121 * 0.8)))), ((V)(1.4))), ((V)(0D))), ((V)(1.6)), ((V)("#d9dee3")))).End()));
return default;
}, 1, "", true);
if (!(Truthy(open_2118))) {
s_2140 = Add(s_2140, Call(dome_2147, V.Undef, ((V)(0D))));
} else {
s_2140 = Add(s_2140, Call(slide_53, V.Undef, C_2138, Call(dome_2147, V.Undef, ((V)(0D))), Arr(((V)(0D)), ((V)(Y_2120)), ((V)(0D))), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(26D)), ((V)(0D)))), ((V)("0;1")), ((V)(0.9)), Lit(ref _sh[229], _ln[229], ((V)(1D)))));
}
Call(ext_50, V.Undef, C_2138, Arr(Arr(((V)(0D)), ((V)((((Y_2120 + 26D) + 26D) + RD0_2121))), ((V)(0D)))));
return Lit(ref _sh[230], _ln[230], Add(DEF11_49, defs_2141), s_2140, InvokeC(C_2138, "bb", ref _mc2162[190], ((V)(6D))));
return default;
}, 1, "", true), ref _ic2301[113]);
return D_2119;
return default;
}, 1, "", true), ref _ic72[114]);
SetC(RD_8, "SET11", Lit(ref _sh[243], _ln[243], Lit(ref _sh[231], _ln[231], ((V)("qled11")), ((V)("A razor-thin 85-inch QLED with a brushed-metal edge and a deep black glass screen that mirrors the room. An ambient backlight glows on the wall behind it, slowly drifting through blue, violet, pink, amber and teal."))), Lit(ref _sh[232], _ln[232], ((V)("ust11")), ((V)("A satin-white ultra-short-throw laser projector that sits right under the screen: charcoal fabric speaker front, glossy laser window on top with a soft light inside, touch buttons, a breathing status light and its remote beside it."))), Lit(ref _sh[233], _ln[233], ((V)("spk11")), ((V)("A walnut 5.1 kit: two bookshelf speakers on steel stands, two surround speakers on taller stands, a centre speaker and a black 10-inch subwoofer. Every driver has a real cone, surround and dust cap. Tap it to play music: all the cones pump to the beat."))), Call(SHOW_68, V.Undef, ((V)("Start the kettle")), ((V)("Stop the kettle")), ((V)("Kettle stirring \u00b7 corn popping\u2026 tap to stop")), ((V)("Tap to pop kettle corn")), ((V)("A glossy red kettle-corn cart with spoked wagon wheels, a push handle, pinstriped panels, a striped awning and a glass cabinet piled with popcorn. Tap it: the heat lamp glows, the steel kettle rocks and popcorn flies out into the cabinet.")), Lit(ref _sh[234], _ln[234], ((V)("kcart11")), NewObj(0).V)), Object_assign(Lit(ref _sh[235], _ln[235], ((V)("cola11"))), Call(OPEN_67, V.Undef, ((V)("door")), ((V)("Door open \u00b7 ice cold \u00b7 tap to close")), ((V)("A glossy red retro mini-fridge on chrome legs with an \"Ice Cold COLA\" door, a chrome-framed glass window and a chrome bar handle. Inside you can see glass cola bottles on wire shelves and cans below. Tap it: the door swings open and cold mist rolls out. Tap again to close it.")))), Lit(ref _sh[236], _ln[236], ((V)("rig11")), ((V)("A commercial dual-lens 3D cinema projector on a rolling rack: graphite head with two big coated lenses and a red/blue 3D modulator between them, a spinning cooling fan behind the side grille, a status screen, a ribbed exhaust duct, carry rails and a rack of blinking media servers below."))), Lit(ref _sh[237], _ln[237], ((V)("tower11")), ((V)("Two piano-black tower speakers on brushed plinths with gold-ringed tweeters, copper cones and angled up-firing Atmos modules on top, two subwoofers and a wide centre speaker on top of them, plus a cyan floor glow. Tap it to play music: cones pump and the glow pulses."))), Call(SHOW_68, V.Undef, ((V)("Serve nachos")), ((V)("Stop serving")), ((V)("Heat lamp on \u00b7 cheese pumping\u2026 tap to stop")), ((V)("Tap to serve nachos")), ((V)("A built-in concession bar: fluted walnut front, brass CONCESSIONS band, brass footrail and kick plate, a veined white marble top, a glass nacho warmer, a cheese pump over a tray of chips, striped cup stacks, straws and three candy jars. Tap it: the heat lamp glows, the pump presses and hot cheese pours onto the nachos.")), Lit(ref _sh[238], _ln[238], ((V)("conc11")), NewObj(0).V)), Object_assign(Lit(ref _sh[239], _ln[239], ((V)("wine11"))), Call(OPEN_67, V.Undef, ((V)("doors")), ((V)("Doors open \u00b7 cold air rolling\u2026 tap to close")), ((V)("An under-counter bar with a speckled quartz top: wine bottles on beech racks behind the left smoked-glass door, cans and juice bottles behind the right one, and a two-tank cherry / blue-razz slushie machine on top with augers always churning. Tap it: both doors swing open. Tap again to close them.")))), Call(SHOW_68, V.Undef, ((V)("Order a snack")), ((V)("Stop the chef")), ((V)("Robot chef at work\u2026 tap to stop")), ((V)("Tap to order a snack")), ((V)("A glossy white AI snack kiosk: three candy tubes, a popcorn dome, a pick-up window, a touch screen and a white robot arm with a gripper. Tap it: candy drops into the cup, the arm swings round, scoops a striped bucket of popcorn and serves it, and the screen shows the progress.")), Lit(ref _sh[240], _ln[240], ((V)("chef11")), ((V)("Tap to order")))), Object_assign(Lit(ref _sh[241], _ln[241], ((V)("mock11"))), Call(OPEN_67, V.Undef, ((V)("dome")), ((V)("Dome open \u00b7 glass filling\u2026 tap to close")), ((V)("A white pedestal fountain with a cyan glow ring and three chrome taps under a glass dome. Inside, three flavour spheres float in orbit around a tall glass. Tap it: the dome rises, the spheres speed up, pearls drop into the glass and it fills with fizzy pink mocktail. Tap again to close it.")))), Call(SHOW_68, V.Undef, ((V)("Start the carriage")), ((V)("Stop the carriage")), ((V)("Bulbs chasing \u00b7 kettle popping\u2026 tap to stop")), ((V)("Tap to start the carriage")), ((V)("A gilded royal popcorn carriage: burgundy panels with gold scrollwork and crowns, gold spoked wheels, twisted gold columns, a marquee roof and sign ringed with bulbs and a velvet crown on top. Tap it: the bulbs chase, the copper kettle rocks and popcorn bursts out.")), Lit(ref _sh[242], _ln[242], ((V)("rcart11")), NewObj(0).V))), ref _ic72[115]);
edit10_71 = GetC(RD_8, "edit", ref _ic72[116]);
SetC(RD_8, "edit", Fn((V _arrowThis2309, int _argc2302, V rows_2308, V _a2305, V _a2306, V _a2307, V[] _rest2303) => {
MC[] _mc2319 = _mc;
return InvokeC(Call(edit10_71, V.Undef, rows_2308), "map", ref _mc2319[191], Fn((V _arrowThis2317, int _argc2310, V r_2316, V _a2313, V _a2314, V _a2315, V[] _rest2311) => {
IC[] _ic2318 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET11", ref _ic2318[119]), GetC(r_2316, "id", ref _ic2318[120]))) ? Object_assign(NewObj(0).V, r_2316, GetK(GetC(RD_8, "SET11", ref _ic2318[117]), GetC(r_2316, "id", ref _ic2318[118]))) : r_2316);
}, 1, "", true));
}, 1, "", true), ref _ic72[121]);
SetC(RD_8, "H11", Lit(ref _sh[244], _ln[244], DEF11_49, ext_50, zsort_51, loopF_52, pane_54, glassBox_56, woof_57, twt_58, baffle_59, heap_61, chips_63, planeE_64, OPEN_67, SHOW_68), ref _ic72[122]);
SetC(RD_8, "PLUS11", ((V)(1D)), ref _ic72[123]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
