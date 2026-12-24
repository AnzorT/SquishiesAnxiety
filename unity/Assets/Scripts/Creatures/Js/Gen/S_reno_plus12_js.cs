// reno-plus12.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus12_js
    {
        static System.Text.RegularExpressions.Regex RX0;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("(-?\\d*\\.?\\d+) (-?\\d*\\.?\\d+)", "g");
_ic = NewIC(178);
_mc = NewMC(105);
_sh = new Shape[103];
_ln = new string[][] {
new string[] { "top", "ao", "board" },
new string[] { "mat", "defs", "board", "ro" },
new string[] { "top", "ao", "board" },
new string[] { "mat", "defs", "board", "ro" },
new string[] { "top", "ao", "board" },
new string[] { "mat", "defs", "board", "ro" },
new string[] { "top", "ao", "board" },
new string[] { "mat", "defs", "board", "ro" },
new string[] { "mat", "tpat", "gl", "olw", "olo", "olc", "edge" },
new string[] { "mat", "pat", "olw", "olo" },
new string[] { "g", "e", "t" },
new string[] { "side" },
new string[] { "dry", "char", "slat", "star" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "w", "h", "y", "a" },
new string[] { "x", "w", "h", "y", "a" },
new string[] { "x", "w", "h", "y", "a" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "dx", "dy", "op" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "hole", "olc", "olw", "edge" },
new string[] { "t", "g", "e" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "dx", "dy", "op" },
new string[] { "f" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "hole", "dec", "olc", "olw", "edge" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "dec", "olc", "olw", "edge" },
new string[] { "t", "g", "e" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "dec", "olc", "olw", "edge" },
new string[] { "dx", "dy", "op" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "r2", "mat", "olw" },
new string[] { "r2", "mat", "noCap", "olw" },
new string[] { "t", "g", "e" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "w", "h", "y", "a", "c" },
new string[] { "x", "w", "h", "y", "a", "c" },
new string[] { "x", "w", "h", "y", "a", "c" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "dx", "dy", "op" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "hole", "olc", "olw", "edge" },
new string[] { "t", "g", "e" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "mat", "olw" },
new string[] { "defs", "front", "bb" },
new string[] { "N", "O", "W", "S", "H", "I", "G" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "dx", "dy", "op" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "olc", "olw", "edge" },
new string[] { "mat", "olw" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw", "capCol", "cap" },
new string[] { "mat", "noCap", "olw" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "dx", "dy", "op", "f" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "olw" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "dec", "olw", "edge" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "olw" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "dec", "olw" },
new string[] { "defs", "front", "bb" },
new string[] { "c", "r", "yaw", "T" },
new string[] { "c", "r", "yaw", "T" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "dx", "dy", "op", "f" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "dec", "olc", "olw", "edge" },
new string[] { "defs", "front", "bb" },
new string[] { "s12", "note" },
new string[] { "s12", "note" },
new string[] { "s12", "live", "note" },
new string[] { "s3", "s12", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "MOV-001", "MOV-021", "MOV-061", "MOV-081", "MOV-004", "MOV-024", "MOV-044", "MOV-064", "MOV-084", "MOV-018", "MOV-038", "MOV-058", "MOV-078", "MOV-098" },
new string[] { "DEF12", "WD", "wsh", "innerW", "paperFx", "NZ", "NR", "BL", "tube", "word", "tile", "room", "blot", "outlet", "BB", "SURF12" }
};
Call(Named(boot_254 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic248 = _ic;
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V shade_11 = default;
V N_12 = default;
double PI_13 = 0;
V H_14 = default;
V cam_15 = default;
V FR_16 = default;
V vis_17 = default;
V lit_18 = default;
V add_19 = default;
V mul_20 = default;
V rng_21 = default;
V an_22 = default;
V at_23 = default;
V SPL_24 = default;
V f1_25 = default;
V n4_26 = default;
V rep_27 = default;
V P2_28 = default;
V FONT_29 = default;
V pth_30 = default;
V DEF11_31 = default;
V ext_32 = default;
V box3_33 = default;
V cyl3_34 = default;
V sph_35 = default;
V pane_36 = default;
V DEF12_37 = default;
V WD_38 = default;
V wsh_39 = default;
V innerW_40 = default;
V T_41 = default;
V paperFx_42 = default;
V per_43 = default;
V ln_44 = default;
V NZ_45 = default;
V NR_46 = default;
V BL_47 = default;
V BLR_48 = default;
V blot_49 = default;
double BB_50 = 0;
V room_51 = default;
V tile_52 = default;
V outlet_53 = default;
V sDry_54 = default;
V sChar_55 = default;
V sSlat_56 = default;
V sStar_57 = default;
V SURF12_58 = default;
V draw11_59 = default;
V artSpace_60 = default;
V artRocket_61 = default;
V artSaucer_62 = default;
V artRobot_63 = default;
V artMoon_64 = default;
V aNeb_65 = default;
V aInk_66 = default;
V aSq_67 = default;
V GL_68 = default;
V GS_69 = default;
V word_70 = default;
V tube_71 = default;
V edit11_72 = default;
if (_self1.IsNullish) _self1 = GlobalV;
sDry_54 = Fn((V _self73, int _argc74, V _a76, V _a77, V _a78, V _a79, V[] _rest75) => {
MC[] _mc93 = _mc;
V R_80 = default;
JsStrBuf s_81 = null;
V stain_82 = default;
V flake_83 = default;
V crt_84 = default;
if (_self73.IsNullish) _self73 = GlobalV;
R_80 = Call(rng_21, V.Undef, ((V)("dry13")));
s_81 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#c5c3bc\"/>").V(Call(blot_49, V.Undef, ((V)("dry")), ((V)(34D)), Arr(((V)("#d2d0c9")), ((V)("#b6b4ac")), ((V)("#bfbdb5"))), ((V)(0.55)), ((V)(3D)))).End());
InvokeC(Arr(((V)(0D)), ((V)(26.67)), ((V)(53.33)), ((V)(80D))), "forEach", ref _mc93[0], Fn((V _arrowThis92, int _argc85, V x_91, V _a88, V _a89, V _a90, V[] _rest86) => {
return ((V)(s_81.S("<rect x=\"").V(Call(f1_25, V.Undef, ((V)((ToNum(x_91) - 1.1))))).S("\" width=\"2.2\" height=\"56\" fill=\"#d5d3cc\" opacity=\"0.8\"/><path d=\"M").V(Call(f1_25, V.Undef, ((V)((ToNum(x_91) - 1.1))))).S(" 0V56M").V(Call(f1_25, V.Undef, Add(x_91, ((V)(1.1))))).S(" 0V56\" stroke=\"#adaba3\" stroke-width=\"0.12\" opacity=\"0.7\"/>").Str));
}, 1, "", true));
InvokeC(Arr(((V)(8.9)), ((V)(17.8)), ((V)(35.6)), ((V)(44.4)), ((V)(62.2)), ((V)(71.1))), "forEach", ref _mc93[1], Fn((V _arrowThis101, int _argc94, V x_100, V _a97, V _a98, V _a99, V[] _rest95) => {
{
double y_102 = 0;
y_102 = 3.2;
while (true) {
if (!((y_102 < 53D))) break;
s_81.S("<circle cx=\"").V(Call(f1_25, V.Undef, x_100)).S("\" cy=\"").V(Call(f1_25, V.Undef, ((V)(y_102)))).S("\" r=\"0.26\" fill=\"#a4a29a\"/><circle cx=\"").V(Call(f1_25, V.Undef, ((V)((ToNum(x_100) - 0.07))))).S("\" cy=\"").V(Call(f1_25, V.Undef, ((V)((y_102 - 0.07))))).S("\" r=\"0.1\" fill=\"#e4e2dc\"/>");
y_102 = (y_102 + 6.4);
}
}
return default;
}, 1, "", true));
stain_82 = Fn((V _arrowThis113, int _argc104, V x0_110, V w_111, V h_112, V _a109, V[] _rest105) => {
JsStrBuf d_114 = null;
d_114 = new JsStrBuf(JsStrBuf.Begin().S("M").V(Call(f1_25, V.Undef, x0_110)).S(" 56").End());
Call(rep_27, V.Undef, ((V)(7D)), Fn((V _arrowThis122, int _argc115, V i_121, V _a118, V _a119, V _a120, V[] _rest116) => {
d_114.S("L").V(Call(f1_25, V.Undef, Add(x0_110, ((V)(((ToNum(w_111) * ToNum(i_121)) / 6D)))))).S(" ").V(Call(f1_25, V.Undef, ((V)((54D - ((ToNum(h_112) * Pow(FdLibm.Sin(((PI_13 * ToNum(i_121)) / 6D)), 0.6)) * (0.8 + (0.2 * ToNum(Call(R_80, V.Undef))))))))));
return default;
}, 1, "", true));
d_114.S("L").V(Call(f1_25, V.Undef, Add(x0_110, w_111))).S(" 56Z");
return ((V)(JsStrBuf.Begin().S("<path d=\"").S(d_114.Str).S("\" fill=\"#9d9174\" opacity=\"0.22\" filter=\"url(#wb2)\"/><path d=\"").S(d_114.Str).S("\" fill=\"none\" stroke=\"#857553\" stroke-width=\"0.3\" opacity=\"0.32\" filter=\"url(#wb1)\"/>").End()));
return default;
}, 3, "", true);
s_81.V(Add(Call(stain_82, V.Undef, ((V)(3D)), ((V)(16D)), ((V)(8D))), Call(stain_82, V.Undef, ((V)(57D)), ((V)(9D)), ((V)(4.5)))));
flake_83 = Fn((V _arrowThis132, int _argc123, V x_129, V y_130, V r_131, V _a128, V[] _rest124) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_25, V.Undef, ((V)((ToNum(x_129) - ToNum(r_131)))))).S(" ").V(Call(f1_25, V.Undef, y_130)).S("Q").V(Call(f1_25, V.Undef, ((V)((ToNum(x_129) - (ToNum(r_131) * 0.4)))))).S(" ").V(Call(f1_25, V.Undef, ((V)((ToNum(y_130) - (ToNum(r_131) * 0.9)))))).S(" ").V(Call(f1_25, V.Undef, Add(x_129, ((V)((ToNum(r_131) * 0.6)))))).S(" ").V(Call(f1_25, V.Undef, ((V)((ToNum(y_130) - (ToNum(r_131) * 0.6)))))).S("Q").V(Call(f1_25, V.Undef, Add(x_129, r_131))).S(" ").V(Call(f1_25, V.Undef, Add(y_130, ((V)((ToNum(r_131) * 0.2)))))).S(" ").V(Call(f1_25, V.Undef, Add(x_129, ((V)((ToNum(r_131) * 0.2)))))).S(" ").V(Call(f1_25, V.Undef, Add(y_130, ((V)((ToNum(r_131) * 0.7)))))).S("Q").V(Call(f1_25, V.Undef, ((V)((ToNum(x_129) - (ToNum(r_131) * 0.6)))))).S(" ").V(Call(f1_25, V.Undef, Add(y_130, ((V)((ToNum(r_131) * 0.8)))))).S(" ").V(Call(f1_25, V.Undef, ((V)((ToNum(x_129) - ToNum(r_131)))))).S(" ").V(Call(f1_25, V.Undef, y_130)).S("Z\" fill=\"#aa9878\"/>").S("<path d=\"M").V(Call(f1_25, V.Undef, Add(x_129, ((V)((ToNum(r_131) * 0.6)))))).S(" ").V(Call(f1_25, V.Undef, ((V)((ToNum(y_130) - (ToNum(r_131) * 0.6)))))).S("Q").V(Call(f1_25, V.Undef, Add(x_129, ((V)((ToNum(r_131) * 1.5)))))).S(" ").V(Call(f1_25, V.Undef, ((V)((ToNum(y_130) - (ToNum(r_131) * 1.2)))))).S(" ").V(Call(f1_25, V.Undef, Add(x_129, ((V)((ToNum(r_131) * 1.4)))))).S(" ").V(Call(f1_25, V.Undef, ((V)((ToNum(y_130) - (ToNum(r_131) * 0.1)))))).S("Q").V(Call(f1_25, V.Undef, Add(x_129, r_131))).S(" ").V(Call(f1_25, V.Undef, ((V)((ToNum(y_130) - (ToNum(r_131) * 0.5)))))).S(" ").V(Call(f1_25, V.Undef, Add(x_129, ((V)((ToNum(r_131) * 0.6)))))).S(" ").V(Call(f1_25, V.Undef, ((V)((ToNum(y_130) - (ToNum(r_131) * 0.6)))))).S("Z\" fill=\"#eeece6\" stroke=\"#b1afa7\" stroke-width=\"0.1\"/>").End()));
}, 3, "", true);
s_81.V(Add(Add(Add(Call(flake_83, V.Undef, ((V)(23.5)), ((V)(11D)), ((V)(1D))), Call(flake_83, V.Undef, ((V)(50.5)), ((V)(37D)), ((V)(0.75)))), Call(flake_83, V.Undef, ((V)(9.5)), ((V)(29D)), ((V)(0.65)))), Call(flake_83, V.Undef, ((V)(75D)), ((V)(42D)), ((V)(0.6)))));
crt_84 = Fn((V _arrowThis142, int _argc133, V x_139, V y_140, V rot_141, V _a138, V[] _rest134) => {
JsStrBuf o_143 = null;
o_143 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"translate(").V(x_139).S(" ").V(y_140).S(") rotate(").V(rot_141).S(" 3 2.1)\"><rect x=\"0.35\" y=\"0.5\" width=\"6\" height=\"4.2\" rx=\"0.4\" fill=\"#000000\" opacity=\"0.24\" filter=\"url(#wb1)\"/><rect width=\"6\" height=\"4.2\" rx=\"0.4\" fill=\"#8c8e8d\"/>").End());
{
double j_144 = 0;
j_144 = 0D;
while (true) {
if (!((j_144 < 2D))) break;
{
double i_146 = 0;
i_146 = 0D;
while (true) {
if (!((i_146 < 3D))) break;
o_143.S("<circle cx=\"").N((1D + (i_146 * 2D))).S("\" cy=\"").V(Call(f1_25, V.Undef, ((V)((1.05 + (j_144 * 2.1)))))).S("\" r=\"0.82\" fill=\"url(#dpk)\"/>");
i_146++;
}
}
j_144++;
}
}
return ((V)(string.Concat(o_143.Str, "<rect width=\"6\" height=\"0.35\" rx=\"0.2\" fill=\"#ffffff\" opacity=\"0.2\"/></g>")));
return default;
}, 3, "", true);
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)), ((V)(1D))), Arr(((V)(2D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)(1D)), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)), ((V)(0D)))), "forEach", ref _mc93[2], Fn((V _arrowThis161, int _argc148, V _a150, V _a151, V _a152, V _a153, V[] _rest149) => {
V i_156 = default;
V j_158 = default;
V r_160 = default;
{ V _t154 = ListOf(_a150);
{ V _t155 = GetIdx(_t154, 0D);
i_156 = _t155; }
{ V _t157 = GetIdx(_t154, 1D);
j_158 = _t157; }
{ V _t159 = GetIdx(_t154, 2D);
r_160 = _t159; }
}
return ((V)(s_81.V(Call(crt_84, V.Undef, ((V)((30D + (ToNum(i_156) * 6.3)))), ((V)((21D + (ToNum(j_158) * 4.5)))), r_160)).Str));
}, 1, "", true));
s_81.V(Add(Add(Call(crt_84, V.Undef, ((V)(44.2)), ((V)(30.8)), ((V)(9D))), Call(crt_84, V.Undef, ((V)(66D)), ((V)(13.6)), ((V)((-3D))))), Call(crt_84, V.Undef, ((V)(72.4)), ((V)(14.1)), ((V)(2D)))));
s_81.V(Call(outlet_53, V.Undef, ((V)(60.5)), ((V)(46.2)), ((V)("#e6e4dd")), ((V)("#5a5852"))));
return Lit(ref _sh[1], _ln[1], ((V)(s_81.Str)), ((V)("<radialGradient id=\"dpk\" cx=\"38%\" cy=\"34%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#a9acb0\"/><stop offset=\"1\" stop-color=\"#6a6d72\"/></radialGradient>")), ((V)("#a7a59e")), Lit(ref _sh[0], _ln[0], ((V)(0.07)), ((V)(0.12)), InvokeC(Call(rep_27, V.Undef, ((V)(26D)), Fn((V _arrowThis168, int _argc162, V _a164, V _a165, V _a166, V _a167, V[] _rest163) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_25, V.Undef, ((V)((ToNum(Call(R_80, V.Undef)) * 80D))))).S("\" cy=\"").V(Call(f1_25, V.Undef, ((V)(((BB_50 + 0.6) + (ToNum(Call(R_80, V.Undef)) * 1.6)))))).S("\" r=\"").V(Call(f1_25, V.Undef, ((V)((0.14 + (ToNum(Call(R_80, V.Undef)) * 0.16)))))).S("\" fill=\"").S((LtN(Call(R_80, V.Undef), 0.5) ? "#8d8b84" : "#c9c7c0")).S("\"/>").End()));
}, 0, "", true)), "join", ref _mc93[3], ((V)("")))));
return default;
}, 0, "sDry", false);
sChar_55 = Fn((V _self169, int _argc170, V _a172, V _a173, V _a174, V _a175, V[] _rest171) => {
V R_176 = default;
JsStrBuf s_177 = null;
if (_self169.IsNullish) _self169 = GlobalV;
R_176 = Call(rng_21, V.Undef, ((V)("char13")));
s_177 = JsStrBuf.Local("<rect width=\"80\" height=\"56\" fill=\"#4a4e57\"/>");
{
double i_178 = 0;
i_178 = 0D;
while (true) {
if (!((i_178 < 16D))) break;
s_177.S("<rect x=\"").N((i_178 * 5D)).S("\" width=\"5\" height=\"56\" fill=\"").S((NumTruthy((i_178 % 2D)) ? "#ffffff" : "#000000")).S("\" opacity=\"").V(Call(f1_25, V.Undef, ((V)((0.005 + (ToNum(Call(R_176, V.Undef)) * 0.008)))))).S("\"/>");
i_178++;
}
}
s_177.V(Call(blot_49, V.Undef, ((V)("char")), ((V)(28D)), Arr(((V)("#535761")), ((V)("#40444c"))), ((V)(0.5)), ((V)(3D)))).S("<rect width=\"80\" height=\"56\" fill=\"url(#chs)\"/>");
s_177.V(Call(outlet_53, V.Undef, ((V)(21D)), ((V)(46.4)), ((V)("#3c3f46")), ((V)("#16171a"))));
s_177.S("<g filter=\"url(#wb2)\"><ellipse cx=\"61\" cy=\"52.6\" rx=\"3.4\" ry=\"1.6\" fill=\"#ffc27a\" opacity=\"0.35\">").V(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.3;0.42;0.3")), ((V)(4D)), ((V)(0D)), Call(SPL_24, V.Undef, ((V)(2D))))).S("</ellipse></g><rect x=\"60\" y=\"49.6\" width=\"2\" height=\"1.1\" rx=\"0.25\" fill=\"#1c1d21\"/><rect x=\"60.3\" y=\"50.15\" width=\"1.4\" height=\"0.4\" rx=\"0.15\" fill=\"#ffd9a0\"/>");
return Lit(ref _sh[3], _ln[3], ((V)(s_177.Str)), ((V)("<pattern id=\"chs\" width=\"1.6\" height=\"1.6\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.4\" cy=\"0.5\" r=\"0.2\" fill=\"#000000\" fill-opacity=\"0.1\"/><circle cx=\"1.2\" cy=\"1.2\" r=\"0.16\" fill=\"#ffffff\" fill-opacity=\"0.05\"/></pattern>")), ((V)("#2a2d32")), Lit(ref _sh[2], _ln[2], ((V)(0.05)), ((V)(0.1)), ((V)(JsStrBuf.Begin().S("<rect y=\"").N((BB_50 + 0.45)).S("\" width=\"80\" height=\"0.35\" fill=\"#5a5e66\" opacity=\"0.55\"/>").End()))));
return default;
}, 0, "sChar", false);
sSlat_56 = Fn((V _self180, int _argc181, V _a183, V _a184, V _a185, V _a186, V[] _rest182) => {
MC[] _mc202 = _mc;
double PD_187 = 0;
double SW_188 = 0;
V PC_189 = default;
V R_190 = default;
V defs_191 = default;
JsStrBuf s_192 = null;
if (_self180.IsNullish) _self180 = GlobalV;
PD_187 = 3.2;
SW_188 = 2.3;
PC_189 = Arr(((V)("#704329")), ((V)("#7c4a2c")), ((V)("#663c24")), ((V)("#82502f")), ((V)("#6b4027")));
R_190 = Call(rng_21, V.Undef, ((V)("slat13")));
defs_191 = ((V)(JsStrBuf.Begin().S("<linearGradient id=\"sg\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffcf7a\" stop-opacity=\"0.75\"/><stop offset=\"0.25\" stop-color=\"#ffab3a\" stop-opacity=\"0.28\"/><stop offset=\"0.65\" stop-color=\"#ff9a2a\" stop-opacity=\"0.22\"/><stop offset=\"0.95\" stop-color=\"#ffcf7a\" stop-opacity=\"0.95\"/></linearGradient>").V(InvokeC(InvokeC(PC_189, "map", ref _mc202[4], Fn((V _arrowThis201, int _argc193, V c_199, V i_200, V _a197, V _a198, V[] _rest194) => {
return ((V)(JsStrBuf.Begin().S("<linearGradient id=\"sw").V(i_200).S("\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"").V(Call(shade_11, V.Undef, c_199, ((V)(1.24)))).S("\"/><stop offset=\"0.35\" stop-color=\"").V(c_199).S("\"/><stop offset=\"1\" stop-color=\"").V(Call(shade_11, V.Undef, c_199, ((V)(0.74)))).S("\"/></linearGradient>").End()));
}, 2, "", true)), "join", ref _mc202[5], ((V)("")))).End()));
s_192 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#1d120b\"/><g>").V(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.65;1;0.65")), ((V)(7D)), ((V)(0D)), Call(SPL_24, V.Undef, ((V)(2D))))).S("<rect width=\"80\" height=\"56\" fill=\"url(#sg)\"/></g>").End());
{
double i_203 = 0;
i_203 = 0D;
while (true) {
if (!((i_203 < 25D))) break;
double x0_205 = 0;
double c_206 = 0;
x0_205 = ((i_203 * PD_187) + ((PD_187 - SW_188) / 2D));
c_206 = (i_203 % 5D);
s_192.S("<rect x=\"").V(Call(f1_25, V.Undef, ((V)((x0_205 + SW_188))))).S("\" width=\"0.35\" height=\"56\" fill=\"#000000\" opacity=\"0.35\"/><rect x=\"").V(Call(f1_25, V.Undef, ((V)(x0_205)))).S("\" width=\"").N(SW_188).S("\" height=\"56\" fill=\"url(#sw").N(c_206).S(")\"/><path d=\"").V(Call(ln_44, V.Undef, Call(per_43, V.Undef, ((V)(((x0_205 + 0.7) + (ToNum(Call(R_190, V.Undef)) * 0.9)))), ((V)(0.12)), ((V)((ToNum(Call(R_190, V.Undef)) * 6D)))))).S("\" stroke=\"").V(Call(shade_11, V.Undef, GetIdx(PC_189, c_206), ((V)(0.68)))).S("\" stroke-opacity=\"0.5\" stroke-width=\"0.14\" fill=\"none\"/>");
i_203++;
}
}
return Lit(ref _sh[5], _ln[5], ((V)(s_192.Str)), defs_191, ((V)("#3b2213")), Lit(ref _sh[4], _ln[4], ((V)(0.05)), ((V)(0.08)), ((V)(JsStrBuf.Begin().S("<rect y=\"").N((BB_50 - 3D)).S("\" width=\"80\" height=\"3\" fill=\"#ffcf7a\" opacity=\"0.4\" filter=\"url(#wb2)\">").V(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.3;0.55;0.3")), ((V)(4D)), ((V)(0D)), Call(SPL_24, V.Undef, ((V)(2D))))).S("</rect><rect y=\"").N((BB_50 - 0.5)).S("\" width=\"80\" height=\"0.5\" fill=\"#ffe7b8\"/>").End()))));
return default;
}, 0, "sSlat", false);
sStar_57 = Fn((V _self207, int _argc208, V _a210, V _a211, V _a212, V _a213, V[] _rest209) => {
MC[] _mc232 = _mc;
V R_214 = default;
JsStrBuf s_215 = null;
V COL_216 = default;
double n_217 = 0;
if (_self207.IsNullish) _self207 = GlobalV;
R_214 = Call(rng_21, V.Undef, ((V)("star13")));
s_215 = JsStrBuf.Local("<rect width=\"80\" height=\"56\" fill=\"#0c0a16\"/>");
{
double j_218 = 0;
j_218 = 0D;
while (true) {
if (!((j_218 < 7D))) break;
{
double i_220 = 0;
i_220 = 0D;
while (true) {
if (!((i_220 < 10D))) break;
double x_222 = 0;
double y_223 = 0;
x_222 = ((i_220 * 8D) + 0.3);
y_223 = ((j_218 * 8D) + 0.3);
s_215.S("<rect x=\"").V(Call(f1_25, V.Undef, ((V)(x_222)))).S("\" y=\"").V(Call(f1_25, V.Undef, ((V)(y_223)))).S("\" width=\"7.4\" height=\"7.4\" rx=\"1.3\" fill=\"url(#spg)\"/><rect x=\"").V(Call(f1_25, V.Undef, ((V)((x_222 + 0.6))))).S("\" y=\"").V(Call(f1_25, V.Undef, ((V)((y_223 + 0.5))))).S("\" width=\"6.2\" height=\"2.4\" rx=\"1\" fill=\"#ffffff\" opacity=\"0.05\"/><circle cx=\"").V(Call(f1_25, V.Undef, ((V)((x_222 + 3.7))))).S("\" cy=\"").V(Call(f1_25, V.Undef, ((V)((y_223 + 3.7))))).S("\" r=\"0.22\" fill=\"#0c0a16\" opacity=\"0.55\"/>");
i_220++;
}
}
j_218++;
}
}
s_215.S("<path d=\"").V(InvokeC(Call(rep_27, V.Undef, ((V)(10D)), Fn((V _arrowThis231, int _argc224, V i_230, V _a227, V _a228, V _a229, V[] _rest225) => {
return ((V)(JsStrBuf.Begin().S("M").N((ToNum(i_230) * 8D)).S(" 0V56").End()));
}, 1, "", true)), "join", ref _mc232[6], ((V)("")))).V(InvokeC(Call(rep_27, V.Undef, ((V)(7D)), Fn((V _arrowThis240, int _argc233, V j_239, V _a236, V _a237, V _a238, V[] _rest234) => {
return ((V)(JsStrBuf.Begin().S("M0 ").N((ToNum(j_239) * 8D)).S("H80").End()));
}, 1, "", true)), "join", ref _mc232[7], ((V)("")))).S("\" stroke=\"#7a6cff\" stroke-width=\"0.14\" fill=\"none\" opacity=\"0.3\">").V(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.18;0.4;0.18")), ((V)(4D)), ((V)(0D)), Call(SPL_24, V.Undef, ((V)(2D))))).S("</path>");
COL_216 = Arr(((V)("#fff4dc")), ((V)("#cfe6ff")), ((V)("#ffffff")), ((V)("#ffd6ef")));
n_217 = 0D;
while ((n_217 < 90D)) {
double x_241 = 0;
double y_242 = 0;
double mx_243 = 0;
double my_244 = 0;
V col_245 = default;
V A_246 = default;
x_241 = (0.6 + (ToNum(Call(R_214, V.Undef)) * 78.8));
y_242 = (0.6 + (ToNum(Call(R_214, V.Undef)) * 52D));
mx_243 = (x_241 % 8D);
my_244 = (y_242 % 8D);
if ((((((mx_243 < 0.9) || (mx_243 > 7.1)) || (my_244 < 0.9)) || (my_244 > 7.1)) || ((System.Math.Abs((mx_243 - 3.7)) < 0.5) && (System.Math.Abs((my_244 - 3.7)) < 0.5)))) {
continue;
}
n_217++;
col_245 = GetIdx(COL_216, (n_217 % 4D));
A_246 = Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.2;1;0.2")), Call(n4_26, V.Undef, ((V)((1.8 + (ToNum(Call(R_214, V.Undef)) * 3D))))), Call(n4_26, V.Undef, ((V)(((-ToNum(Call(R_214, V.Undef))) * 4D)))));
if (((n_217 % 9D) == 0D)) {
double r_247 = 0;
r_247 = 0.55;
s_215.S("<path d=\"M").V(Call(f1_25, V.Undef, ((V)(x_241)))).S(" ").V(Call(f1_25, V.Undef, ((V)((y_242 - r_247))))).S("Q").V(Call(f1_25, V.Undef, ((V)((x_241 + (r_247 * 0.18)))))).S(" ").V(Call(f1_25, V.Undef, ((V)((y_242 - (r_247 * 0.18)))))).S(" ").V(Call(f1_25, V.Undef, ((V)((x_241 + r_247))))).S(" ").V(Call(f1_25, V.Undef, ((V)(y_242)))).S("Q").V(Call(f1_25, V.Undef, ((V)((x_241 + (r_247 * 0.18)))))).S(" ").V(Call(f1_25, V.Undef, ((V)((y_242 + (r_247 * 0.18)))))).S(" ").V(Call(f1_25, V.Undef, ((V)(x_241)))).S(" ").V(Call(f1_25, V.Undef, ((V)((y_242 + r_247))))).S("Q").V(Call(f1_25, V.Undef, ((V)((x_241 - (r_247 * 0.18)))))).S(" ").V(Call(f1_25, V.Undef, ((V)((y_242 + (r_247 * 0.18)))))).S(" ").V(Call(f1_25, V.Undef, ((V)((x_241 - r_247))))).S(" ").V(Call(f1_25, V.Undef, ((V)(y_242)))).S("Q").V(Call(f1_25, V.Undef, ((V)((x_241 - (r_247 * 0.18)))))).S(" ").V(Call(f1_25, V.Undef, ((V)((y_242 - (r_247 * 0.18)))))).S(" ").V(Call(f1_25, V.Undef, ((V)(x_241)))).S(" ").V(Call(f1_25, V.Undef, ((V)((y_242 - r_247))))).S("Z\" fill=\"").V(col_245).S("\">").V(A_246).S("</path>");
} else {
s_215.S("<circle cx=\"").V(Call(f1_25, V.Undef, ((V)(x_241)))).S("\" cy=\"").V(Call(f1_25, V.Undef, ((V)(y_242)))).S("\" r=\"").V(Call(f1_25, V.Undef, ((V)((0.12 + (ToNum(Call(R_214, V.Undef)) * 0.18)))))).S("\" fill=\"").V(col_245).S("\">").V(A_246).S("</circle>");
}
}
s_215.S("<g opacity=\"0\"><path d=\"M0 0L-3.6 -0.25L-3.6 0.25Z\" fill=\"#ffffff\" transform=\"translate(18 9) rotate(22)\"/><circle cx=\"18\" cy=\"9\" r=\"0.3\" fill=\"#ffffff\"/>").V(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0;0;1;0;0")), ((V)(13D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.84;0.87;0.92;1\"")))).V(Call(at_23, V.Undef, ((V)("translate")), ((V)("0 0;0 0;6 2.5;11 4.5;11 4.5")), ((V)(13D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.84;0.87;0.92;1\"")))).S("</g>");
return Lit(ref _sh[7], _ln[7], ((V)(s_215.Str)), ((V)("<linearGradient id=\"spg\" x1=\"0\" y1=\"0\" x2=\"0.3\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2f2852\"/><stop offset=\"1\" stop-color=\"#1a1530\"/></linearGradient>")), ((V)("#0e0b1e")), Lit(ref _sh[6], _ln[6], ((V)(0.05)), ((V)(0.08)), ((V)(JsStrBuf.Begin().S("<rect y=\"").N((BB_50 - 2.4)).S("\" width=\"80\" height=\"2.6\" fill=\"#7a6cff\" opacity=\"0.35\" filter=\"url(#wb2)\">").V(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.2;0.5;0.2")), ((V)(4D)), ((V)(0D)), Call(SPL_24, V.Undef, ((V)(2D))))).S("</rect><rect y=\"").N((BB_50 + 0.5)).S("\" width=\"80\" height=\"0.35\" fill=\"#a49bff\"/>").End()))));
return default;
}, 0, "sStar", false);
RD_8 = GetC(GV("window", ref _ic248[0]), "RenoDraw", ref _ic248[1]);
X_9 = GetC(GV("window", ref _ic248[2]), "House3D", ref _ic248[3]);
if (!(Truthy((((((RD_8 is var _t249 && !Truthy(_t249) ? _t249 : GetC(RD_8, "PLUS11", ref _ic248[4])) is var _t250 && !Truthy(_t250) ? _t250 : GetC(RD_8, "H11", ref _ic248[5])) is var _t251 && !Truthy(_t251) ? _t251 : GetC(RD_8, "H10", ref _ic248[6])) is var _t252 && !Truthy(_t252) ? _t252 : X_9) is var _t253 && !Truthy(_t253) ? _t253 : GetC(X_9, "K", ref _ic248[7]))))) {
Call(GV("setTimeout", ref _ic248[8]), V.Undef, boot_254.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS12", ref _ic248[9]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic248[10]);
shade_11 = GetC(K_10, "shade", ref _ic248[11]);
N_12 = GetC(RD_8, "N", ref _ic248[12]);
PI_13 = System.Math.PI;
H_14 = GetC(RD_8, "H10", ref _ic248[13]);
{ V _t255 = H_14;
if (_t255.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t255));
{ V _t256 = Get(_t255, "cam");
cam_15 = _t256; }
{ V _t257 = Get(_t255, "FR");
FR_16 = _t257; }
{ V _t258 = Get(_t255, "vis");
vis_17 = _t258; }
{ V _t259 = Get(_t255, "lit");
lit_18 = _t259; }
{ V _t260 = Get(_t255, "add");
add_19 = _t260; }
{ V _t261 = Get(_t255, "mul");
mul_20 = _t261; }
{ V _t262 = Get(_t255, "rng");
rng_21 = _t262; }
{ V _t263 = Get(_t255, "an");
an_22 = _t263; }
{ V _t264 = Get(_t255, "at");
at_23 = _t264; }
{ V _t265 = Get(_t255, "SPL");
SPL_24 = _t265; }
{ V _t266 = Get(_t255, "f1");
f1_25 = _t266; }
{ V _t267 = Get(_t255, "n4");
n4_26 = _t267; }
{ V _t268 = Get(_t255, "rep");
rep_27 = _t268; }
{ V _t269 = Get(_t255, "P2");
P2_28 = _t269; }
{ V _t270 = Get(_t255, "FONT");
FONT_29 = _t270; }
{ V _t271 = Get(_t255, "pth");
pth_30 = _t271; } }
{ V _t272 = GetC(RD_8, "H11", ref _ic248[14]);
if (_t272.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t272));
{ V _t273 = Get(_t272, "DEF11");
DEF11_31 = _t273; }
{ V _t274 = Get(_t272, "ext");
ext_32 = _t274; } }
box3_33 = Fn((V _arrowThis283, int _argc275, V C_281, V o_282, V _a279, V _a280, V[] _rest276) => {
MC[] _mc288 = _mc;
IC[] _ic284 = _ic;
return InvokeC(H_14, "box3", ref _mc288[8], C_281, Object_assign(NewObj(0).V, o_282, Lit(ref _sh[8], _ln[8], V.Null, V.Null, ((V)((Truthy(GetC(o_282, "gl", ref _ic284[16])) ? Min(ToNum(GetC(o_282, "gl", ref _ic284[15])), 0.2) : 0D))), ((V)(1D)), ((V)(0.95)), (Truthy((((GetC(o_282, "olc", ref _ic284[19]) is var _t285 && !Truthy(_t285) ? _t285 : (!SEqS(GetC(o_282, "olc", ref _ic284[20]), "#050506") ? V.True : V.False)) is var _t286 && !Truthy(_t286) ? _t286 : (!SEqS(GetC(o_282, "olc", ref _ic284[21]), "#050608") ? V.True : V.False)) is var _t287 && !Truthy(_t287) ? _t287 : (!SEqS(GetC(o_282, "olc", ref _ic284[22]), "#020203") ? V.True : V.False))) ? GetC(o_282, "olc", ref _ic284[17]) : Call(shade_11, V.Undef, GetC(o_282, "col", ref _ic284[18]), ((V)(0.32)))), ((V)(0.5)))));
}, 2, "", true);
cyl3_34 = Fn((V _arrowThis301, int _argc289, V C_295, V a_296, V b_297, V r_298, V[] _rest290) => {
IC[] _ic303 = _ic;
V col_299 = default;
V o_300 = default;
col_299 = (_argc289 > 4 ? _rest290[0] : V.Undef);
o_300 = (_argc289 > 5 ? _rest290[1] : V.Undef);
return Invoke(H_14, "cyl3", C_295, a_296, b_297, r_298, col_299, Object_assign(NewObj(0).V, (o_300 is var _t302 && Truthy(_t302) ? _t302 : NewObj(0).V), Lit(ref _sh[9], _ln[9], ((V)((Truthy((o_300 is var _t304 && !Truthy(_t304) ? _t304 : (SEqS(GetC(o_300, "mat", ref _ic303[23]), "gloss") ? V.True : V.False))) ? "gloss" : "plastic"))), V.Null, ((V)(0.8)), ((V)(0.95)))));
}, 6, "", true);
sph_35 = Fn((V _arrowThis316, int _argc305, V C_311, V q_312, V r_313, V col_314, V[] _rest306) => {
MC[] _mc318 = _mc;
IC[] _ic319 = _ic;
V c_317 = default;
V o_315 = default;
o_315 = (_argc305 > 4 ? _rest306[0] : V.Undef);
c_317 = InvokeC(C_311, "P", ref _mc318[9], q_312);
return ((V)(JsStrBuf.Begin().V(Invoke(H_14, "sph", C_311, q_312, r_313, col_314, o_315)).S(string.Concat("<circle cx=\"", ToStr(Call(f1_25, V.Undef, GetI(c_317, 0))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, GetI(c_317, 1))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(r_313) * ToNum(GetC(C_311, "k", ref _ic319[24]))))))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_11, V.Undef, col_314, ((V)(0.35)))), "\" stroke-width=\"0.5\"/>")).End()));
return default;
}, 5, "", true);
pane_36 = Fn((V _arrowThis333, int _argc320, V C_326, V O_327, V U_328, V V_329, V[] _rest321) => {
IC[] _ic334 = _ic;
V w_330 = default;
V h_331 = default;
V o_332 = default;
w_330 = (_argc320 > 4 ? _rest321[0] : V.Undef);
h_331 = (_argc320 > 5 ? _rest321[1] : V.Undef);
o_332 = (_argc320 > 6 ? _rest321[2] : V.Undef);
return Invoke(GetC(RD_8, "H11", ref _ic334[25]), "pane", C_326, O_327, U_328, V_329, w_330, h_331, Object_assign(NewObj(0).V, o_332, Lit(ref _sh[10], _ln[10], ((V)(0.3)), ((V)(0.12)), ((V)(0.03)))));
}, 7, "", true);
DEF12_37 = ((V)(JsStrBuf.Begin().V(DEF11_31).S("<pattern id=\"m12ht\" width=\"1.4\" height=\"1.4\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.7\" cy=\"0.7\" r=\"0.32\" fill=\"#3a2a10\" fill-opacity=\"0.13\"/></pattern>").S("<pattern id=\"m12scan\" width=\"2\" height=\"0.9\" patternUnits=\"userSpaceOnUse\"><rect width=\"2\" height=\"0.3\" fill=\"#ffffff\" fill-opacity=\"0.08\"/></pattern>").S("<linearGradient id=\"m12sh\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#d8fcff\" stop-opacity=\"0.3\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>").S("<linearGradient id=\"m12rt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.42\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0\"/></linearGradient>").S("<linearGradient id=\"m12rl\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0\"/></linearGradient>").S("<linearGradient id=\"m12gl\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.12\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.14\"/></linearGradient>").S("<filter id=\"m12b1\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.55\"/></filter><filter id=\"m12b2\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"1.4\"/></filter>").End()));
WD_38 = Fn((V _arrowThis348, int _argc335, V C_341, V x_342, V y_343, V z_344, V[] _rest336) => {
V s_345 = default;
V w_346 = default;
V h_347 = default;
s_345 = (_argc335 > 4 ? _rest336[0] : V.Undef);
w_346 = (_argc335 > 5 ? _rest336[1] : V.Undef);
h_347 = (_argc335 > 6 ? _rest336[2] : V.Undef);
if (Truthy(w_346)) {
Call(ext_32, V.Undef, C_341, Arr(Arr(x_342, y_343, z_344), Arr(Add(x_342, w_346), ((V)((ToNum(y_343) - ToNum(h_347)))), z_344)));
}
return ((V)(string.Concat("<g transform=\"", ToStr(Call(FR_16, V.Undef, C_341, Arr(x_342, y_343, z_344), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\">", ToStr(s_345), "</g>")));
return default;
}, 7, "", true);
wsh_39 = Fn((V _arrowThis361, int _argc349, V C_355, V x_356, V y_357, V w_358, V[] _rest350) => {
IC[] _ic362 = _ic;
V h_359 = default;
V o_360 = default;
h_359 = (_argc349 > 4 ? _rest350[0] : V.Undef);
o_360 = (_argc349 > 5 ? _rest350[1] : V.Undef);
return Call(WD_38, V.Undef, C_355, Add(x_356, (GetC(o_360, "dx", ref _ic362[27]).IsNullish ? ((V)(1.6)) : GetC(o_360, "dx", ref _ic362[26]))), ((V)((ToNum(y_357) - ToNum((GetC(o_360, "dy", ref _ic362[29]).IsNullish ? ((V)(2.4)) : GetC(o_360, "dy", ref _ic362[28])))))), ((V)(0.06)), ((V)(string.Concat("<rect width=\"", ToStr(Call(f1_25, V.Undef, w_358)), "\" height=\"", ToStr(Call(f1_25, V.Undef, h_359)), "\" rx=\"", ToStr((GetC(o_360, "r", ref _ic362[30]) is var _t363 && Truthy(_t363) ? _t363 : ((V)(1D)))), "\" fill=\"#000000\" opacity=\"", ToStr((GetC(o_360, "op", ref _ic362[31]) is var _t364 && Truthy(_t364) ? _t364 : ((V)(0.4)))), "\" filter=\"url(#", ToStr((GetC(o_360, "f", ref _ic362[32]) is var _t365 && Truthy(_t365) ? _t365 : ((V)("m10b3")))), ")\"/>"))));
}, 6, "", true);
innerW_40 = Fn((V _arrowThis381, int _argc366, V C_372, V x0_373, V x1_374, V yb_375, V[] _rest367) => {
MC[] _mc408 = _mc;
V yt_376 = default;
V z0_377 = default;
V z1_378 = default;
V col_379 = default;
V f_380 = default;
yt_376 = (_argc366 > 4 ? _rest367[0] : V.Undef);
z0_377 = (_argc366 > 5 ? _rest367[1] : V.Undef);
z1_378 = (_argc366 > 6 ? _rest367[2] : V.Undef);
col_379 = (_argc366 > 7 ? _rest367[3] : V.Undef);
f_380 = (_argc366 > 8 ? _rest367[4] : V.Undef);
return InvokeC(InvokeC(InvokeC(Arr(Arr(Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), Arr(Arr(x0_373, yb_375, z0_377), Arr(x1_374, yb_375, z0_377), Arr(x1_374, yb_375, z1_378), Arr(x0_373, yb_375, z1_378))), Arr(Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))), Arr(Arr(x0_373, yt_376, z0_377), Arr(x1_374, yt_376, z0_377), Arr(x1_374, yt_376, z1_378), Arr(x0_373, yt_376, z1_378))), Arr(Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(Arr(x0_373, yb_375, z0_377), Arr(x0_373, yt_376, z0_377), Arr(x0_373, yt_376, z1_378), Arr(x0_373, yb_375, z1_378))), Arr(Arr(((V)((-1D))), ((V)(0D)), ((V)(0D))), Arr(Arr(x1_374, yb_375, z0_377), Arr(x1_374, yt_376, z0_377), Arr(x1_374, yt_376, z1_378), Arr(x1_374, yb_375, z1_378)))), "filter", ref _mc408[11], Fn((V _arrowThis407, int _argc398, V _a400, V _a401, V _a402, V _a403, V[] _rest399) => {
V n_406 = default;
{ V _t404 = ListOf(_a400);
{ V _t405 = GetIdx(_t404, 0D);
n_406 = _t405; }
}
return Call(vis_17, V.Undef, C_372, n_406);
}, 1, "", true)), "map", ref _mc408[12], Fn((V _arrowThis393, int _argc382, V _a384, V _a385, V _a386, V _a387, V[] _rest383) => {
MC[] _mc397 = _mc;
IC[] _ic396 = _ic;
V c_394 = default;
V n_390 = default;
V Q_392 = default;
{ V _t388 = ListOf(_a384);
{ V _t389 = GetIdx(_t388, 0D);
n_390 = _t389; }
{ V _t391 = GetIdx(_t388, 1D);
Q_392 = _t391; }
}
c_394 = Call(shade_11, V.Undef, col_379, ((V)((ToNum(Call(lit_18, V.Undef, C_372, n_390)) * ToNum((f_380 is var _t395 && Truthy(_t395) ? _t395 : ((V)(0.85))))))));
return ((V)(string.Concat("<path d=\"", ToStr(Call(pth_30, V.Undef, InvokeC(Q_392, "map", ref _mc397[10], GetC(C_372, "P", ref _ic396[33])))), "\" fill=\"", ToStr(c_394), "\" stroke=\"", ToStr(c_394), "\" stroke-width=\"0.2\"/>")));
return default;
}, 1, "", true)), "join", ref _mc408[13], ((V)("")));
}, 9, "", true);
T_41 = Fn((V _arrowThis421, int _argc409, V x_415, V y_416, V sz_417, V col_418, V[] _rest410) => {
V txt_419 = default;
V ex_420 = default;
txt_419 = (_argc409 > 4 ? _rest410[0] : V.Undef);
ex_420 = (_argc409 > 5 ? _rest410[1] : V.Undef);
return ((V)(string.Concat("<text x=\"", ToStr(Call(f1_25, V.Undef, x_415)), "\" y=\"", ToStr(Call(f1_25, V.Undef, y_416)), "\" text-anchor=\"middle\" ", ToStr(FONT_29), " font-size=\"", ToStr(Call(f1_25, V.Undef, sz_417)), "\" fill=\"", ToStr(col_418), "\"", (Truthy(ex_420) ? JsStrBuf.Begin().S(" ").V(ex_420).End() : ""), ">", ToStr(txt_419), "</text>")));
}, 6, "", true);
paperFx_42 = Fn((V _arrowThis432, int _argc422, V p_428, V w_429, V h_430, V ht_431, V[] _rest423) => {
return ((V)(string.Concat(string.Concat("<defs><radialGradient id=\"", ToStr(p_428), "v\" cx=\"50%\" cy=\"46%\" r=\"72%\"><stop offset=\"0.55\" stop-color=\"#7a5a2a\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#7a5a2a\" stop-opacity=\"0.45\"/></radialGradient></defs>"), string.Concat("<rect width=\"", ToStr(Call(f1_25, V.Undef, w_429)), "\" height=\"", ToStr(Call(f1_25, V.Undef, h_430)), "\" fill=\"url(#m12gl)\" opacity=\"0.6\"/>"))));
}, 4, "", true);
per_43 = Fn((V _arrowThis444, int _argc433, V x0_439, V a_440, V ph_441, V b_442, V[] _rest434) => {
V ph2_443 = default;
ph2_443 = (_argc433 > 4 ? _rest434[0] : V.Undef);
return Call(rep_27, V.Undef, ((V)(29D)), FnTup((V _arrowThis452, int _argc445, V j_451, V _a448, V _a449, V _a450, V[] _rest446) => {
double y_453 = 0;
y_453 = (ToNum(j_451) * 2D);
return new Tup(Add(Add(x0_439, ((V)((ToNum(a_440) * FdLibm.Sin(ToNum(Add(((V)((((2D * PI_13) * y_453) / 56D))), ph_441))))))), ((V)((ToNum((b_442 is var _t454 && Truthy(_t454) ? _t454 : ((V)(0D)))) * FdLibm.Sin(ToNum(Add(((V)((((4D * PI_13) * y_453) / 56D))), (ph2_443 is var _t455 && Truthy(_t455) ? _t455 : ((V)(0D)))))))))), ((V)(y_453)));
return default;
}, 1, "", true));
}, 5, "", true);
ln_44 = Fn((V _arrowThis463, int _argc456, V P_462, V _a459, V _a460, V _a461, V[] _rest457) => {
MC[] _mc464 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(P_462, "map", ref _mc464[14], P2_28), "join", ref _mc464[15], ((V)("L")))).End()));
}, 1, "", true);
NZ_45 = Fn((V _arrowThis479, int _argc465, V id_471, V bf_472, V oct_473, V seed_474, V[] _rest466) => {
V c_475 = default;
V ch_476 = default;
V a_477 = default;
V b_478 = default;
c_475 = (_argc465 > 4 ? _rest466[0] : V.Undef);
ch_476 = (_argc465 > 5 ? _rest466[1] : V.Undef);
a_477 = (_argc465 > 6 ? _rest466[2] : V.Undef);
b_478 = (_argc465 > 7 ? _rest466[3] : V.Undef);
return ((V)(string.Concat(string.Concat("<filter id=\"", ToStr(id_471), "\" filterUnits=\"userSpaceOnUse\" x=\"0\" y=\"0\" width=\"80\" height=\"56\" color-interpolation-filters=\"sRGB\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"", ToStr(bf_472), "\" numOctaves=\"", ToStr(oct_473), "\" seed=\"", ToStr(seed_474), "\" stitchTiles=\"stitch\"/>"), string.Concat("<feColorMatrix values=\"0 0 0 0 ", ToStr(c_475), " 0 0 0 0 ", ToStr(c_475), " 0 0 0 0 ", ToStr(c_475), " ", ToStr((SEqN(ch_476, 0D) ? a_477 : ((V)(0D)))), " ", ToStr((SEqN(ch_476, 1D) ? a_477 : ((V)(0D)))), " ", ToStr((SEqN(ch_476, 2D) ? a_477 : ((V)(0D)))), " 0 ", ToStr(b_478), "\"/></filter>"))));
}, 8, "", true);
NR_46 = Fn((V _arrowThis489, int _argc480, V id_486, V op_487, V clip_488, V _a485, V[] _rest481) => {
return ((V)(string.Concat("<rect width=\"80\" height=\"56\" filter=\"url(#", ToStr(id_486), ")\" opacity=\"", ToStr(op_487), "\"", (Truthy(clip_488) ? string.Concat(" clip-path=\"url(#", ToStr(clip_488), ")\"") : ""), "/>")));
}, 3, "", true);
BL_47 = Fn((V _arrowThis498, int _argc490, V id_496, V s_497, V _a494, V _a495, V[] _rest491) => {
return ((V)(string.Concat("<filter id=\"", ToStr(id_496), "\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"", ToStr(s_497), "\"/></filter>")));
}, 2, "", true);
BLR_48 = ((V)("<filter id=\"wb2\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"1.3\"/></filter><filter id=\"wb1\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.45\"/></filter>"));
blot_49 = Fn((V _arrowThis510, int _argc499, V seed_505, V n_506, V cols_507, V op_508, V[] _rest500) => {
V R_511 = default;
JsStrBuf o_512 = null;
V sz_509 = default;
sz_509 = (_argc499 > 4 ? _rest500[0] : V.Undef);
R_511 = Call(rng_21, V.Undef, seed_505);
o_512 = new JsStrBuf("<g filter=\"url(#wb2)\">");
Call(rep_27, V.Undef, n_506, Fn((V _arrowThis520, int _argc513, V i_519, V _a516, V _a517, V _a518, V[] _rest514) => {
MC[] _mc545 = _mc;
double x_521 = 0;
double y_522 = 0;
double rx_523 = 0;
double ry_524 = 0;
x_521 = (ToNum(Call(R_511, V.Undef)) * 80D);
y_522 = (ToNum(Call(R_511, V.Undef)) * 56D);
rx_523 = (ToNum((sz_509 is var _t525 && Truthy(_t525) ? _t525 : ((V)(3D)))) * (0.6 + (ToNum(Call(R_511, V.Undef)) * 0.9)));
ry_524 = (rx_523 * (0.5 + (ToNum(Call(R_511, V.Undef)) * 0.3)));
InvokeC(Arr(((V)((-80D))), ((V)(0D)), ((V)(80D))), "forEach", ref _mc545[17], Fn((V _arrowThis533, int _argc526, V dx_532, V _a529, V _a530, V _a531, V[] _rest527) => {
MC[] _mc544 = _mc;
return InvokeC(Arr(((V)((-56D))), ((V)(0D)), ((V)(56D))), "forEach", ref _mc544[16], Fn((V _arrowThis541, int _argc534, V dy_540, V _a537, V _a538, V _a539, V[] _rest535) => {
V cx_542 = default;
V cy_543 = default;
cx_542 = Add(((V)(x_521)), dx_532);
cy_543 = Add(((V)(y_522)), dy_540);
if ((((LtN(Add(cx_542, ((V)(rx_523))), (-3D)) || ((ToNum(cx_542) - rx_523) > 83D)) || LtN(Add(cy_543, ((V)(ry_524))), (-3D))) || ((ToNum(cy_543) - ry_524) > 59D))) {
return default;
}
o_512.S("<ellipse cx=\"").V(Call(f1_25, V.Undef, cx_542)).S("\" cy=\"").V(Call(f1_25, V.Undef, cy_543)).S("\" rx=\"").V(Call(f1_25, V.Undef, ((V)(rx_523)))).S("\" ry=\"").V(Call(f1_25, V.Undef, ((V)(ry_524)))).S("\" fill=\"").V(GetIdx(cols_507, (ToNum(i_519) % ToNum(GetLen(cols_507))))).S("\" opacity=\"").V(op_508).S("\"/>");
return default;
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
return ((V)(string.Concat(o_512.Str, "</g>")));
return default;
}, 5, "", true);
BB_50 = 53.6;
room_51 = Fn((V _arrowThis554, int _argc546, V board_552, V o_553, V _a550, V _a551, V[] _rest547) => {
IC[] _ic558 = _ic;
V lip_555 = default;
V dk_556 = default;
o_553 = (o_553 is var _t557 && Truthy(_t557) ? _t557 : NewObj(0).V);
lip_555 = Call(shade_11, V.Undef, board_552, ((V)(1.35)));
dk_556 = Call(shade_11, V.Undef, board_552, ((V)(0.7)));
return ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"wsh\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\">").S((Truthy(GetC(o_553, "side", ref _ic558[34])) ? "<stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/>" : "<stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.2\"/><stop offset=\"0.07\" stop-color=\"#000000\" stop-opacity=\"0\"/>")).S("<stop offset=\"0.22\" stop-color=\"#ffffff\" stop-opacity=\"").V((GetC(o_553, "top", ref _ic558[35]) is var _t559 && Truthy(_t559) ? _t559 : ((V)(0.06)))).S("\"/><stop offset=\"0.55\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.84\" stop-color=\"#000000\" stop-opacity=\"0\"/><stop offset=\"0.957\" stop-color=\"#000000\" stop-opacity=\"").V((GetC(o_553, "ao", ref _ic558[36]) is var _t560 && Truthy(_t560) ? _t560 : ((V)(0.13)))).S("\"/></linearGradient></defs>").S("<rect width=\"80\" height=\"56\" fill=\"url(#wsh)\"/><rect y=\"").N((BB_50 - 0.8)).S("\" width=\"80\" height=\"1\" fill=\"#000000\" opacity=\"0.18\" filter=\"url(#wb1)\"/>").S("<rect y=\"").N(BB_50).S("\" width=\"80\" height=\"").V(Call(f1_25, V.Undef, ((V)((56D - BB_50))))).S("\" fill=\"").V(board_552).S("\"/><rect y=\"").N(BB_50).S("\" width=\"80\" height=\"0.45\" fill=\"").V(lip_555).S("\"/><rect y=\"55.35\" width=\"80\" height=\"0.65\" fill=\"").V(dk_556).S("\"/>").V((GetC(o_553, "board", ref _ic558[37]) is var _t561 && Truthy(_t561) ? _t561 : ((V)("")))).End()));
return default;
}, 2, "", true);
tile_52 = Fn((V _arrowThis570, int _argc562, V S_568, V side_569, V _a566, V _a567, V[] _rest563) => {
MC[] _mc587 = _mc;
IC[] _ic574 = _ic;
V m_571 = default;
V mu_572 = default;
V d_573 = default;
m_571 = ((V)(JsStrBuf.Begin().S("<g clip-path=\"url(#wtc)\">").V(((side_569 is var _t575 && !Truthy(_t575) ? _t575 : GetC(S_568, "smat", ref _ic574[38])) is var _t576 && Truthy(_t576) ? _t576 : GetC(S_568, "mat", ref _ic574[39]))).S("</g>").End()));
mu_572 = (Truthy((side_569 is var _t577 && !Truthy(_t577) ? _t577 : GetC(S_568, "sup", ref _ic574[41]))) ? ((V)(JsStrBuf.Begin().S("<g clip-path=\"url(#wtc)\">").V(GetC(S_568, "sup", ref _ic574[40])).S("</g>").End())) : m_571);
d_573 = ((V)(JsStrBuf.Begin().S("<defs>").V(BLR_48).S("<clipPath id=\"wtc\"><rect width=\"80\" height=\"56\"/></clipPath>").V((GetC(S_568, "defs", ref _ic574[42]) is var _t578 && Truthy(_t578) ? _t578 : ((V)("")))).S("</defs>").End()));
return Add(Add(Add(d_573, (Truthy(side_569) ? InvokeC(Call(rep_27, V.Undef, ((V)(4D)), Fn((V _arrowThis586, int _argc579, V i_585, V _a582, V _a583, V _a584, V[] _rest580) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(0 ").N(((-56D) * ToNum(Add(i_585, ((V)(1D)))))).S(")\">").V(mu_572).S("</g>").End()));
}, 1, "", true)), "join", ref _mc587[18], ((V)(""))) : ((V)("")))), m_571), Call(room_51, V.Undef, GetC(S_568, "board", ref _ic574[43]), Object_assign(NewObj(0).V, GetC(S_568, "ro", ref _ic574[44]), (Truthy(side_569) ? Lit(ref _sh[11], _ln[11], ((V)(1D))) : NewObj(0).V))));
return default;
}, 2, "", true);
outlet_53 = Fn((V _arrowThis598, int _argc588, V x_594, V y_595, V pl_596, V sl_597, V[] _rest589) => {
MC[] _mc607 = _mc;
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(x_594).S("\" y=\"").V(y_595).S("\" width=\"1.5\" height=\"2.3\" rx=\"0.22\" fill=\"").V(pl_596).S("\" stroke=\"").V(Call(shade_11, V.Undef, pl_596, ((V)(0.7)))).S("\" stroke-width=\"0.12\"/>").V(InvokeC(InvokeC(Arr(((V)(0.55)), ((V)(1.45))), "map", ref _mc607[19], Fn((V _arrowThis606, int _argc599, V dy_605, V _a602, V _a603, V _a604, V[] _rest600) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_25, V.Undef, Add(x_594, ((V)(0.45))))).S("\" y=\"").V(Call(f1_25, V.Undef, Add(y_595, dy_605))).S("\" width=\"0.16\" height=\"0.38\" fill=\"").V(sl_597).S("\"/><rect x=\"").V(Call(f1_25, V.Undef, Add(x_594, ((V)(0.9))))).S("\" y=\"").V(Call(f1_25, V.Undef, Add(y_595, dy_605))).S("\" width=\"0.16\" height=\"0.38\" fill=\"").V(sl_597).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc607[20], ((V)("")))).End()));
}, 4, "", true);
SURF12_58 = Lit(ref _sh[12], _ln[12], sDry_54, sChar_55, sSlat_56, sStar_57);
draw11_59 = GetC(RD_8, "draw", ref _ic248[45]);
SetC(RD_8, "draw", Fn((V _arrowThis616, int _argc608, V r_614, V o_615, V _a612, V _a613, V[] _rest609) => {
MC[] _mc624 = _mc;
IC[] _ic618 = _ic;
V res_617 = default;
res_617 = Call(draw11_59, V.Undef, r_614, o_615);
if (Truthy(((!(Truthy(res_617)) ? V.True : V.False) is var _t619 && Truthy(_t619) ? _t619 : GetC(res_617, "_p12", ref _ic618[46])))) {
return res_617;
}
try {
V f_620 = default;
f_620 = (GetC(r_614, "s12", ref _ic618[47]) is var _t621 && !Truthy(_t621) ? _t621 : GetK(SURF12_58, GetC(r_614, "s12", ref _ic618[48])));
if (Truthy((f_620 is var _t622 && !Truthy(_t622) ? _t622 : GetC(res_617, "surf", ref _ic618[49])))) {
V S_623 = default;
S_623 = Call(f_620, V.Undef);
SetC(res_617, "_p12", ((V)(1D)), ref _ic618[50]);
SetC(res_617, "vb", ((V)("0 0 80 56")), ref _ic618[51]);
SetC(res_617, "svg", InvokeC(RD_8, "svgDoc", ref _mc624[21], ((V)("0 0 80 56")), Arr(), Call(tile_52, V.Undef, S_623)), ref _ic618[52]);
SetC(res_617, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic618[55]), V.Undef, GetC(res_617, "svg", ref _ic618[54]))).End())), ref _ic618[56]);
SetC(res_617, "side", InvokeC(RD_8, "svgDoc", ref _mc624[22], ((V)("0 -224 80 280")), Arr(), Call(tile_52, V.Undef, S_623, ((V)(1D)))), ref _ic618[57]);
SetC(res_617, "board", GetC(S_623, "board", ref _ic618[58]), ref _ic618[59]);
SetC(res_617, "tile", ((V)(1D)), ref _ic618[60]);
}
} catch (System.Exception _ex625) {
V e_626 = default;
e_626 = Caught(_ex625);
InvokeC(GV("console", ref _ic618[62]), "warn", ref _mc624[23], ((V)("reno plus12")), GetC(r_614, "id", ref _ic618[61]), e_626);
}
return res_617;
return default;
}, 2, "", true), ref _ic248[63]);
artSpace_60 = Fn((V _arrowThis636, int _argc627, V p_633, V w_634, V h_635, V _a632, V[] _rest628) => {
MC[] _mc657 = _mc;
V R_637 = default;
double px_638 = 0;
double py_639 = 0;
double pr_640 = 0;
V ring_641 = default;
R_637 = Call(rng_21, V.Undef, ((V)(JsStrBuf.Begin().S("sp").V(p_633).End())));
px_638 = (ToNum(w_634) * 0.72);
py_639 = (ToNum(h_635) * 0.36);
pr_640 = (ToNum(w_634) * 0.17);
ring_641 = Fn((V _arrowThis649, int _argc642, V sw_648, V _a645, V _a646, V _a647, V[] _rest643) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_25, V.Undef, ((V)((px_638 - (pr_640 * 1.7)))))), " ", ToStr(Call(f1_25, V.Undef, ((V)(py_639)))), "A", ToStr(Call(f1_25, V.Undef, ((V)((pr_640 * 1.7))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((pr_640 * 0.42))))), " 0 0 ", ToStr(sw_648), " ", ToStr(Call(f1_25, V.Undef, ((V)((px_638 + (pr_640 * 1.7)))))), " ", ToStr(Call(f1_25, V.Undef, ((V)(py_639)))), "\" fill=\"none\" stroke=\"#f6d49a\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((pr_640 * 0.16))))), "\" opacity=\"0.85\" transform=\"rotate(-14 ", ToStr(Call(f1_25, V.Undef, ((V)(px_638)))), " ", ToStr(Call(f1_25, V.Undef, ((V)(py_639)))), ")\"/>")));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S(string.Concat("<defs><linearGradient id=\"", ToStr(p_633), "k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#151a3e\"/><stop offset=\"0.5\" stop-color=\"#3b2060\"/><stop offset=\"0.8\" stop-color=\"#a5356b\"/><stop offset=\"1\" stop-color=\"#ee8a4a\"/></linearGradient><radialGradient id=\"", ToStr(p_633), "p\" cx=\"34%\" cy=\"30%\" r=\"72%\"><stop offset=\"0\" stop-color=\"#ffd9a0\"/><stop offset=\"0.5\" stop-color=\"#e8863c\"/><stop offset=\"1\" stop-color=\"#6a2618\"/></radialGradient><linearGradient id=\"", ToStr(p_633), "f\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff6b0\"/><stop offset=\"0.5\" stop-color=\"#ffb02e\"/><stop offset=\"1\" stop-color=\"#ff5a1a\" stop-opacity=\"0\"/></linearGradient></defs>")).S(string.Concat("<rect width=\"", ToStr(w_634), "\" height=\"", ToStr(h_635), "\" fill=\"url(#", ToStr(p_633), "k)\"/>")).V(InvokeC(Call(rep_27, V.Undef, ((V)(36D)), Fn((V _arrowThis656, int _argc650, V _a652, V _a653, V _a654, V _a655, V[] _rest651) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(Call(R_637, V.Undef)) * ToNum(w_634)))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)(((ToNum(Call(R_637, V.Undef)) * ToNum(h_635)) * 0.7))))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((0.12 + (ToNum(Call(R_637, V.Undef)) * 0.28)))))), "\" fill=\"#fff6e0\" opacity=\"", ToStr(Call(f1_25, V.Undef, ((V)((0.4 + (ToNum(Call(R_637, V.Undef)) * 0.6)))))), "\"/>")));
}, 0, "", true)), "join", ref _mc657[24], ((V)("")))).V(Call(ring_641, V.Undef, ((V)(1D)))).S(string.Concat("<circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)(px_638)))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)(py_639)))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)(pr_640)))), "\" fill=\"url(#", ToStr(p_633), "p)\"/>")).V(Call(ring_641, V.Undef, ((V)(0D)))).S(string.Concat("<path d=\"M0 ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_635) * 0.86))))), "Q", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_634) * 0.2))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_635) * 0.78))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_634) * 0.42))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_635) * 0.84))))), "T", ToStr(Call(f1_25, V.Undef, w_634)), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_635) * 0.8))))), "V", ToStr(h_635), "H0Z\" fill=\"#2a1238\"/>")).S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_634) * 0.34))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_635) * 0.6))))), ") rotate(-32) scale(", ToStr(Call(n4_26, V.Undef, ((V)((ToNum(w_634) / 50D))))), ")\"><path d=\"M-2.6 9Q0 19 2.6 9Z\" fill=\"url(#", ToStr(p_633), "f)\"/><path d=\"M0 -12C4 -8 4.2 0 3 9H-3C-4.2 0 -4 -8 0 -12Z\" fill=\"#e8e2d4\"/><path d=\"M0 -12C2 -10 2.6 -7.6 2.8 -6H-2.8C-2.6 -7.6 -2 -10 0 -12Z\" fill=\"#d6363a\"/><path d=\"M-3 3L-6.5 9.5L-3 8.6ZM3 3L6.5 9.5L3 8.6Z\" fill=\"#d6363a\"/><circle cy=\"-2\" r=\"1.6\" fill=\"#7fd6ff\" stroke=\"#5a5f6a\" stroke-width=\"0.6\"/><path d=\"M-1.8 -9.6C-2.9 -6 -3 -1 -2.4 7\" stroke=\"#ffffff\" stroke-opacity=\"0.5\" stroke-width=\"0.5\" fill=\"none\"/></g>")).V(Call(T_41, V.Undef, ((V)((ToNum(w_634) / 2D))), ((V)((ToNum(h_635) * 0.11))), ((V)((ToNum(w_634) * 0.11))), ((V)("#f6e7c8")), ((V)("SPACE")), ((V)(string.Concat("letter-spacing=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_634) * 0.03))))), "\""))))).V(Call(T_41, V.Undef, ((V)((ToNum(w_634) / 2D))), ((V)((ToNum(h_635) * 0.235))), ((V)((ToNum(w_634) * 0.2))), ((V)("#ffd34a")), ((V)("SQUISH")), ((V)(string.Concat("stroke=\"#7a1d2a\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_634) * 0.014))))), "\" paint-order=\"stroke\""))))).V(Call(T_41, V.Undef, ((V)((ToNum(w_634) / 2D))), ((V)((ToNum(h_635) * 0.905))), ((V)((ToNum(w_634) * 0.042))), ((V)("#ffe7b8")), ((V)("THE BLOB THAT ATE THE MOON!")))).V(InvokeC(Call(rep_27, V.Undef, ((V)(3D)), Fn((V _arrowThis665, int _argc658, V i_664, V _a661, V _a662, V _a663, V[] _rest659) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_634) * (0.18 + (ToNum(i_664) * 0.02))))))), "\" y=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_635) * (0.925 + (ToNum(i_664) * 0.022))))))), "\" width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_634) * (0.64 - (ToNum(i_664) * 0.04))))))), "\" height=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_635) * 0.009))))), "\" fill=\"#e9d6c0\" opacity=\"0.7\"/>")));
}, 1, "", true)), "join", ref _mc657[25], ((V)("")))).End()));
return default;
}, 3, "", true);
artRocket_61 = Fn((V _arrowThis675, int _argc666, V p_672, V w_673, V h_674, V _a671, V[] _rest667) => {
MC[] _mc685 = _mc;
double k_676 = 0;
k_676 = (ToNum(w_673) / 24D);
return ((V)(JsStrBuf.Begin().S(string.Concat("<rect width=\"", ToStr(Call(f1_25, V.Undef, w_673)), "\" height=\"", ToStr(Call(f1_25, V.Undef, h_674)), "\" fill=\"#f1e4c4\"/><circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_673) / 2D))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_674) * 0.48))))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_673) * 0.4))))), "\" fill=\"#e8b13c\"/>")).V(InvokeC(Call(rep_27, V.Undef, ((V)(8D)), Fn((V _arrowThis684, int _argc677, V i_683, V _a680, V _a681, V _a682, V[] _rest678) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_673) / 2D))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_674) * 0.48))))), "L", ToStr(Call(f1_25, V.Undef, ((V)(((ToNum(w_673) / 2D) + (ToNum(w_673) * FdLibm.Cos(((ToNum(i_683) * PI_13) / 4D)))))))), " ", ToStr(Call(f1_25, V.Undef, ((V)(((ToNum(h_674) * 0.48) + (ToNum(w_673) * FdLibm.Sin(((ToNum(i_683) * PI_13) / 4D)))))))), "\" stroke=\"#f1e4c4\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((k_676 * 0.5))))), "\"/>")));
}, 1, "", true)), "join", ref _mc685[26], ((V)("")))).S(string.Concat("<path d=\"M0 ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_674) * 0.84))))), "Q", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_673) * 0.5))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_674) * 0.74))))), " ", ToStr(Call(f1_25, V.Undef, w_673)), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_674) * 0.84))))), "V", ToStr(Call(f1_25, V.Undef, h_674)), "H0Z\" fill=\"#2f8f8a\"/>")).S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_673) / 2D))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_674) * 0.46))))), ") scale(", ToStr(Call(n4_26, V.Undef, ((V)(k_676)))), ")\" stroke=\"#233047\" stroke-width=\"0.5\" stroke-linejoin=\"round\"><path d=\"M-2.2 11Q0 19 2.2 11Z\" fill=\"#e8b13c\"/><path d=\"M-1.1 11Q0 15.6 1.1 11Z\" fill=\"#fff3c0\" stroke=\"none\"/><path d=\"M0 -13C4.5 -8 4.6 4 3.2 9H-3.2C-4.6 4 -4.5 -8 0 -13Z\" fill=\"#e0533a\"/><path d=\"M-4.3 -1H4.3V1.2H-4.3Z\" fill=\"#f1e4c4\" stroke=\"none\"/><circle cy=\"-5\" r=\"2\" fill=\"#2f8f8a\"/><circle cx=\"-0.6\" cy=\"-5.6\" r=\"0.6\" fill=\"#ffffff\" stroke=\"none\"/><path d=\"M-3.2 4L-7.5 11L-3.2 9ZM3.2 4L7.5 11L3.2 9Z\" fill=\"#2f8f8a\"/><path d=\"M-2 9H2L2.6 11H-2.6Z\" fill=\"#233047\"/></g>")).V(InvokeC(Call(rep_27, V.Undef, ((V)(5D)), Fn((V _arrowThis693, int _argc686, V i_692, V _a689, V _a690, V _a691, V[] _rest687) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_673) * (0.14 + (ToNum(i_692) * 0.18))))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)(((ToNum(h_674) * 0.83) - (((ToNum(i_692) % 2D) * k_676) * 1.2)))))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((k_676 * (2.2 + ((ToNum(i_692) % 2D) * 0.6))))))), "\" fill=\"#f8efd8\" stroke=\"#233047\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((k_676 * 0.3))))), "\"/>")));
}, 1, "", true)), "join", ref _mc685[27], ((V)("")))).V(Call(T_41, V.Undef, ((V)((ToNum(w_673) / 2D))), ((V)((ToNum(h_674) * 0.13))), ((V)((ToNum(w_673) * 0.19))), ((V)("#233047")), ((V)("ROCKET")))).V(Call(T_41, V.Undef, ((V)((ToNum(w_673) / 2D))), ((V)((ToNum(h_674) * 0.96))), ((V)((ToNum(w_673) * 0.15))), ((V)("#e0533a")), ((V)("RANGERS")))).End()));
return default;
}, 3, "", true);
artSaucer_62 = Fn((V _arrowThis703, int _argc694, V p_700, V w_701, V h_702, V _a699, V[] _rest695) => {
MC[] _mc715 = _mc;
V R_704 = default;
double k_705 = 0;
double sx_706 = 0;
double sy_707 = 0;
R_704 = Call(rng_21, V.Undef, ((V)(JsStrBuf.Begin().S("sau").V(p_700).End())));
k_705 = (ToNum(w_701) / 28D);
sx_706 = (ToNum(w_701) / 2D);
sy_707 = (ToNum(h_702) * 0.42);
return ((V)(JsStrBuf.Begin().S(string.Concat("<defs><linearGradient id=\"", ToStr(p_700), "n\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#1c2740\"/><stop offset=\"1\" stop-color=\"#3e5272\"/></linearGradient></defs><rect width=\"", ToStr(Call(f1_25, V.Undef, w_701)), "\" height=\"", ToStr(Call(f1_25, V.Undef, h_702)), "\" fill=\"url(#", ToStr(p_700), "n)\"/>")).V(InvokeC(Call(rep_27, V.Undef, ((V)(22D)), Fn((V _arrowThis714, int _argc708, V _a710, V _a711, V _a712, V _a713, V[] _rest709) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(Call(R_704, V.Undef)) * ToNum(w_701)))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)(((ToNum(Call(R_704, V.Undef)) * ToNum(h_702)) * 0.6))))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((0.15 + (ToNum(Call(R_704, V.Undef)) * 0.25)))))), "\" fill=\"#f1e4c4\"/>")));
}, 0, "", true)), "join", ref _mc715[28], ((V)("")))).S(string.Concat("<circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_701) * 0.2))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_702) * 0.24))))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((3.2 * k_705))))), "\" fill=\"#f1e4c4\"/><circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)(((ToNum(w_701) * 0.2) + (k_705 * 1.2)))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)(((ToNum(h_702) * 0.24) - (k_705 * 0.6)))))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((2.6 * k_705))))), "\" fill=\"#1c2740\" opacity=\"0.25\"/>")).S(string.Concat("<path d=\"M", ToStr(Call(f1_25, V.Undef, ((V)((sx_706 - (4D * k_705)))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((sy_707 + k_705))))), "L", ToStr(Call(f1_25, V.Undef, ((V)((sx_706 - (10D * k_705)))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_702) * 0.86))))), "H", ToStr(Call(f1_25, V.Undef, ((V)((sx_706 + (10D * k_705)))))), "L", ToStr(Call(f1_25, V.Undef, ((V)((sx_706 + (4D * k_705)))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((sy_707 + k_705))))), "Z\" fill=\"#f1e4c4\" opacity=\"0.3\"/>")).S(string.Concat("<path d=\"M", ToStr(Call(f1_25, V.Undef, ((V)((sx_706 - (4.6 * k_705)))))), " ", ToStr(Call(f1_25, V.Undef, ((V)(sy_707)))), "A", ToStr(Call(f1_25, V.Undef, ((V)((4.6 * k_705))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((3.8 * k_705))))), " 0 0 1 ", ToStr(Call(f1_25, V.Undef, ((V)((sx_706 + (4.6 * k_705)))))), " ", ToStr(Call(f1_25, V.Undef, ((V)(sy_707)))), "Z\" fill=\"#bfe8e0\" stroke=\"#233047\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((k_705 * 0.3))))), "\"/><ellipse cx=\"", ToStr(Call(f1_25, V.Undef, ((V)(sx_706)))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)(sy_707)))), "\" rx=\"", ToStr(Call(f1_25, V.Undef, ((V)((9.5 * k_705))))), "\" ry=\"", ToStr(Call(f1_25, V.Undef, ((V)((2.4 * k_705))))), "\" fill=\"#2f8f8a\" stroke=\"#141c2b\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((k_705 * 0.3))))), "\"/>")).V(InvokeC(Call(rep_27, V.Undef, ((V)(5D)), Fn((V _arrowThis723, int _argc716, V i_722, V _a719, V _a720, V _a721, V[] _rest717) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((sx_706 + (((ToNum(i_722) - 2D) * 3.4) * k_705)))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((sy_707 + (k_705 * 0.5)))))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((k_705 * 0.6))))), "\" fill=\"#e8b13c\"/>")));
}, 1, "", true)), "join", ref _mc715[29], ((V)("")))).V(InvokeC(Call(rep_27, V.Undef, ((V)(7D)), Fn((V _arrowThis731, int _argc724, V i_730, V _a727, V _a728, V _a729, V[] _rest725) => {
MC[] _mc743 = _mc;
double bw_732 = 0;
double bh_733 = 0;
double x_734 = 0;
bw_732 = (ToNum(w_701) / 7D);
bh_733 = (ToNum(h_702) * (0.12 + (((ToNum(i_730) * 37D) % 5D) * 0.035)));
x_734 = (ToNum(i_730) * bw_732);
return ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"", ToStr(Call(f1_25, V.Undef, ((V)(x_734)))), "\" y=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_702) - bh_733))))), "\" width=\"", ToStr(Call(f1_25, V.Undef, ((V)((bw_732 + 0.2))))), "\" height=\"", ToStr(Call(f1_25, V.Undef, ((V)(bh_733)))), "\" fill=\"#141c2b\"/>")).V(InvokeC(Call(rep_27, V.Undef, ((V)(3D)), Fn((V _arrowThis742, int _argc735, V j_741, V _a738, V _a739, V _a740, V[] _rest736) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_25, V.Undef, ((V)((x_734 + (bw_732 * 0.25)))))), "\" y=\"", ToStr(Call(f1_25, V.Undef, ((V)((((ToNum(h_702) - bh_733) + 1.2) + (ToNum(j_741) * 2.2)))))), "\" width=\"", ToStr(Call(f1_25, V.Undef, ((V)((bw_732 * 0.18))))), "\" height=\"0.9\" fill=\"#e8b13c\" opacity=\"", NumStr((NumTruthy((ToNum(Add(i_730, j_741)) % 3D)) ? 0.9 : 0.25)), "\"/>")));
}, 1, "", true)), "join", ref _mc743[30], ((V)("")))).End()));
return default;
}, 1, "", true)), "join", ref _mc715[31], ((V)("")))).V(Call(T_41, V.Undef, ((V)((ToNum(w_701) / 2D))), ((V)((ToNum(h_702) * 0.11))), ((V)((ToNum(w_701) * 0.17))), ((V)("#f1e4c4")), ((V)("SAUCER")))).V(Call(T_41, V.Undef, ((V)((ToNum(w_701) / 2D))), ((V)((ToNum(h_702) * 0.7))), ((V)((ToNum(w_701) * 0.16))), ((V)("#e8b13c")), ((V)("SUMMER")), ((V)("stroke=\"#1c2740\" stroke-width=\"0.5\" paint-order=\"stroke\"")))).End()));
return default;
}, 3, "", true);
artRobot_63 = Fn((V _arrowThis753, int _argc744, V p_750, V w_751, V h_752, V _a749, V[] _rest745) => {
MC[] _mc767 = _mc;
double k_754 = 0;
double cx_755 = 0;
double cy_756 = 0;
k_754 = (ToNum(w_751) / 24D);
cx_755 = (ToNum(w_751) / 2D);
cy_756 = (ToNum(h_752) * 0.52);
return ((V)(JsStrBuf.Begin().S(string.Concat("<rect width=\"", ToStr(Call(f1_25, V.Undef, w_751)), "\" height=\"", ToStr(Call(f1_25, V.Undef, h_752)), "\" fill=\"#e8b13c\"/>")).V(InvokeC(Call(rep_27, V.Undef, ((V)(12D)), Fn((V _arrowThis764, int _argc757, V i_763, V _a760, V _a761, V _a762, V[] _rest758) => {
double a_765 = 0;
double b_766 = 0;
a_765 = ((ToNum(i_763) * PI_13) / 6D);
b_766 = (a_765 + (PI_13 / 12D));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_25, V.Undef, ((V)(cx_755)))), " ", ToStr(Call(f1_25, V.Undef, ((V)(cy_756)))), "L", ToStr(Call(f1_25, V.Undef, ((V)((cx_755 + (ToNum(h_752) * FdLibm.Cos(a_765))))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((cy_756 + (ToNum(h_752) * FdLibm.Sin(a_765))))))), "L", ToStr(Call(f1_25, V.Undef, ((V)((cx_755 + (ToNum(h_752) * FdLibm.Cos(b_766))))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((cy_756 + (ToNum(h_752) * FdLibm.Sin(b_766))))))), "Z\" fill=\"#f2c763\"/>")));
return default;
}, 1, "", true)), "join", ref _mc767[32], ((V)("")))).S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_25, V.Undef, ((V)(cx_755)))), " ", ToStr(Call(f1_25, V.Undef, ((V)(cy_756)))), ") scale(", ToStr(Call(n4_26, V.Undef, ((V)(k_754)))), ")\" stroke=\"#233047\" stroke-width=\"0.5\" stroke-linejoin=\"round\"><path d=\"M0 -12V-14.5\" fill=\"none\"/><circle cy=\"-15\" r=\"1\" fill=\"#e0533a\"/><rect x=\"-5\" y=\"-12\" width=\"10\" height=\"8\" rx=\"1.4\" fill=\"#c9d3d6\"/><circle cx=\"-2.2\" cy=\"-8.4\" r=\"1.5\" fill=\"#2f8f8a\"/><circle cx=\"2.2\" cy=\"-8.4\" r=\"1.5\" fill=\"#2f8f8a\"/><path d=\"M-2.4 -5.6H2.4M-2.4 -5.6V-4.8M-0.8 -5.6V-4.8M0.8 -5.6V-4.8M2.4 -5.6V-4.8\" fill=\"none\"/>")).S(string.Concat("<rect x=\"-6\" y=\"-3\" width=\"12\" height=\"10\" rx=\"1.2\" fill=\"#e0533a\"/><circle cx=\"-2.4\" cy=\"0.6\" r=\"1.4\" fill=\"#f1e4c4\"/><circle cx=\"2.4\" cy=\"0.6\" r=\"1.4\" fill=\"#2f8f8a\"/><rect x=\"-3\" y=\"3.4\" width=\"6\" height=\"1.6\" fill=\"#f1e4c4\"/><path d=\"M-6 -1L-9.5 4.5M6 -1L9.5 -5\" fill=\"none\" stroke-width=\"1.6\"/><path d=\"M-11 4.6L-9.5 4.5L-9.4 6.2M8.2 -6.2L9.5 -5L11 -5.4\" fill=\"none\"/>", "")).S(string.Concat("<path d=\"M-3.5 7V11.5M3.5 7V11.5\" fill=\"none\" stroke-width=\"1.6\"/><rect x=\"-6\" y=\"11.5\" width=\"4.6\" height=\"1.8\" rx=\"0.6\" fill=\"#233047\"/><rect x=\"1.4\" y=\"11.5\" width=\"4.6\" height=\"1.8\" rx=\"0.6\" fill=\"#233047\"/></g>", "")).V(Call(T_41, V.Undef, ((V)((ToNum(w_751) / 2D))), ((V)((ToNum(h_752) * 0.15))), ((V)((ToNum(w_751) * 0.24))), ((V)("#233047")), ((V)("ROBO")))).V(Call(T_41, V.Undef, ((V)((ToNum(w_751) / 2D))), ((V)((ToNum(h_752) * 0.95))), ((V)((ToNum(w_751) * 0.22))), ((V)("#e0533a")), ((V)("PAL")), ((V)("stroke=\"#233047\" stroke-width=\"0.4\" paint-order=\"stroke\"")))).End()));
return default;
}, 3, "", true);
artMoon_64 = Fn((V _arrowThis777, int _argc768, V p_774, V w_775, V h_776, V _a773, V[] _rest769) => {
MC[] _mc787 = _mc;
V R_778 = default;
double hz_779 = 0;
R_778 = Call(rng_21, V.Undef, ((V)(JsStrBuf.Begin().S("moon").V(p_774).End())));
hz_779 = (ToNum(h_776) * 0.62);
return ((V)(JsStrBuf.Begin().S(string.Concat("<defs><linearGradient id=\"", ToStr(p_774), "s\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#1b1446\"/><stop offset=\"0.55\" stop-color=\"#6a2a7a\"/><stop offset=\"1\" stop-color=\"#ff8a4a\"/></linearGradient><linearGradient id=\"", ToStr(p_774), "w\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#4a2160\"/><stop offset=\"1\" stop-color=\"#140b2a\"/></linearGradient><radialGradient id=\"", ToStr(p_774), "m\" cx=\"42%\" cy=\"38%\" r=\"60%\"><stop offset=\"0\" stop-color=\"#fffdf0\"/><stop offset=\"0.8\" stop-color=\"#ffe6b0\"/><stop offset=\"1\" stop-color=\"#f2c27a\"/></radialGradient><radialGradient id=\"", ToStr(p_774), "g\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff1c4\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#fff1c4\" stop-opacity=\"0\"/></radialGradient></defs>")).S(string.Concat("<rect width=\"", ToStr(Call(f1_25, V.Undef, w_775)), "\" height=\"", ToStr(Call(f1_25, V.Undef, ((V)(hz_779)))), "\" fill=\"url(#", ToStr(p_774), "s)\"/>")).V(InvokeC(Call(rep_27, V.Undef, ((V)(26D)), Fn((V _arrowThis786, int _argc780, V _a782, V _a783, V _a784, V _a785, V[] _rest781) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(Call(R_778, V.Undef)) * ToNum(w_775)))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)(((ToNum(Call(R_778, V.Undef)) * hz_779) * 0.7))))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((0.15 + (ToNum(Call(R_778, V.Undef)) * 0.25)))))), "\" fill=\"#fff6e0\" opacity=\"", ToStr(Call(f1_25, V.Undef, ((V)((0.5 + (ToNum(Call(R_778, V.Undef)) * 0.5)))))), "\"/>")));
}, 0, "", true)), "join", ref _mc787[33], ((V)("")))).S(string.Concat("<circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) / 2D))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_776) * 0.38))))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.4))))), "\" fill=\"url(#", ToStr(p_774), "g)\"/><circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) / 2D))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_776) * 0.38))))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.2))))), "\" fill=\"url(#", ToStr(p_774), "m)\"/><circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.45))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_776) * 0.35))))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.035))))), "\" fill=\"#e8c890\" opacity=\"0.6\"/><circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.56))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_776) * 0.41))))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.025))))), "\" fill=\"#e8c890\" opacity=\"0.5\"/>")).S(string.Concat("<rect y=\"", ToStr(Call(f1_25, V.Undef, ((V)(hz_779)))), "\" width=\"", ToStr(Call(f1_25, V.Undef, w_775)), "\" height=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_776) - hz_779))))), "\" fill=\"url(#", ToStr(p_774), "w)\"/>")).V(InvokeC(Call(rep_27, V.Undef, ((V)(8D)), Fn((V _arrowThis795, int _argc788, V i_794, V _a791, V _a792, V _a793, V[] _rest789) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_25, V.Undef, ((V)(((ToNum(w_775) / 2D) - (ToNum(w_775) * (0.16 - (ToNum(i_794) * 0.012)))))))), "\" y=\"", ToStr(Call(f1_25, V.Undef, ((V)(((hz_779 + 1.2) + (ToNum(i_794) * 2.2)))))), "\" width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * (0.32 - (ToNum(i_794) * 0.024))))))), "\" height=\"0.6\" rx=\"0.3\" fill=\"#fff1c4\" opacity=\"", ToStr(Call(f1_25, V.Undef, ((V)((0.75 - (ToNum(i_794) * 0.07)))))), "\"/>")));
}, 1, "", true)), "join", ref _mc787[34], ((V)("")))).S(string.Concat("<path d=\"M", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.18))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((hz_779 - 0.4))))), "h", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.2))))), "l-", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.03))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.04))))), "h-", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.14))))), "Z M", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.27))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((hz_779 - 0.4))))), "V", ToStr(Call(f1_25, V.Undef, ((V)((hz_779 - (ToNum(w_775) * 0.17)))))), "L", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.35))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((hz_779 - 0.8))))), "Z\" fill=\"#140b2a\"/>")).V(Call(T_41, V.Undef, ((V)((ToNum(w_775) / 2D))), ((V)((ToNum(h_776) * 0.1))), ((V)((ToNum(w_775) * 0.16))), ((V)("#fff1c4")), ((V)("MOONLIT")), ((V)(string.Concat("letter-spacing=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.02))))), "\""))))).V(Call(T_41, V.Undef, ((V)((ToNum(w_775) / 2D))), ((V)((ToNum(h_776) * 0.19))), ((V)((ToNum(w_775) * 0.16))), ((V)("#ffb36a")), ((V)("MATINEE")), ((V)(string.Concat("letter-spacing=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.02))))), "\""))))).V(Call(T_41, V.Undef, ((V)((ToNum(w_775) / 2D))), ((V)((ToNum(h_776) * 0.9))), ((V)((ToNum(w_775) * 0.065))), ((V)("#fff1c4")), ((V)("TONIGHT ONLY")), ((V)(string.Concat("letter-spacing=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * 0.02))))), "\""))))).V(InvokeC(Call(rep_27, V.Undef, ((V)(2D)), Fn((V _arrowThis803, int _argc796, V i_802, V _a799, V _a800, V _a801, V[] _rest797) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * (0.2 + (ToNum(i_802) * 0.04))))))), "\" y=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_776) * (0.93 + (ToNum(i_802) * 0.025))))))), "\" width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_775) * (0.6 - (ToNum(i_802) * 0.08))))))), "\" height=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_776) * 0.008))))), "\" fill=\"#e9d6c0\" opacity=\"0.6\"/>")));
}, 1, "", true)), "join", ref _mc787[35], ((V)("")))).End()));
return default;
}, 3, "", true);
SetC(N_12, "torn12", Fn((V _arrowThis811, int _argc804, V S_810, V _a807, V _a808, V _a809, V[] _rest805) => {
IC[] _ic927 = _ic;
double W_812 = 0;
double Hh_813 = 0;
double Z_814 = 0;
double X0_815 = 0;
V D_816 = default;
W_812 = 56D;
Hh_813 = 80D;
Z_814 = 0.25;
X0_815 = ((-W_812) / 2D);
D_816 = Lit(ref _sh[13], _ln[13], ((V)(62D)), ((V)(4D)), ((V)("wall")), ((V)(48D)), Fn((V _arrowThis823, int _argc817, V _a819, V _a820, V _a821, V _a822, V[] _rest818) => {
return Arr();
}, 0, "build", true));
SetC(D_816, "fx", Fn((V _arrowThis831, int _argc824, V ctx_830, V _a827, V _a828, V _a829, V[] _rest825) => {
MC[] _mc926 = _mc;
V C_832 = default;
V R_833 = default;
V jag_834 = default;
V c0_835 = default;
V c1_836 = default;
V c2_837 = default;
V c3_838 = default;
V c4_839 = default;
V c5_840 = default;
V r0_841 = default;
V r1_842 = default;
V r2_843 = default;
V torn_844 = default;
V O_845 = default;
V od_846 = default;
V fl_847 = default;
V d1_848 = default;
V d2_849 = default;
V tape_850 = default;
V crease_851 = default;
V wr_852 = default;
V defs_853 = default;
V s_854 = default;
C_832 = Call(cam_15, V.Undef, ctx_830);
R_833 = Call(rng_21, V.Undef, ((V)("torn12")));
jag_834 = Fn((V _arrowThis865, int _argc855, V a_861, V b_862, V n_863, V j_864, V[] _rest856) => {
return Call(rep_27, V.Undef, n_863, FnTup((V _arrowThis873, int _argc866, V i_872, V _a869, V _a870, V _a871, V[] _rest867) => {
double t_874 = 0;
double nx_875 = 0;
double ny_876 = 0;
V l_877 = default;
double o_878 = 0;
t_874 = (ToNum(Add(i_872, ((V)(1D)))) / ToNum(Add(n_863, ((V)(1D)))));
nx_875 = (ToNum(GetI(a_861, 1)) - ToNum(GetI(b_862, 1)));
ny_876 = (ToNum(GetI(b_862, 0)) - ToNum(GetI(a_861, 0)));
l_877 = (((V)(Hypot(nx_875, ny_876))) is var _t879 && Truthy(_t879) ? _t879 : ((V)(1D)));
o_878 = (((ToNum(Call(R_833, V.Undef)) - 0.5) * 2D) * ToNum(j_864));
return new Tup(Add(Add(GetI(a_861, 0), ((V)(((ToNum(GetI(b_862, 0)) - ToNum(GetI(a_861, 0))) * t_874)))), ((V)(((nx_875 / ToNum(l_877)) * o_878)))), Add(Add(GetI(a_861, 1), ((V)(((ToNum(GetI(b_862, 1)) - ToNum(GetI(a_861, 1))) * t_874)))), ((V)(((ny_876 / ToNum(l_877)) * o_878)))));
return default;
}, 1, "", true));
}, 4, "", true);
c0_835 = Arr(((V)(0.4)), ((V)(0.5)));
c1_836 = Arr(((V)((W_812 - 8D))), ((V)(0.2)));
c2_837 = Arr(((V)((W_812 - 0.1))), ((V)(8D)));
c3_838 = Arr(((V)((W_812 - 0.3))), ((V)((Hh_813 - 15D))));
c4_839 = Arr(((V)((W_812 - 16D))), ((V)((Hh_813 - 0.3))));
c5_840 = Arr(((V)(0.5)), ((V)((Hh_813 - 0.4))));
r0_841 = Arr(((V)(0.3)), ((V)((Hh_813 * 0.64))));
r1_842 = Arr(((V)(3.4)), ((V)((Hh_813 * 0.615))));
r2_843 = Arr(((V)(0.2)), ((V)((Hh_813 * 0.59))));
torn_844 = new ArrBuilder().Add(c3_838).Spread(Call(jag_834, V.Undef, c3_838, c4_839, ((V)(9D)), ((V)(0.9)))).Add(c4_839).V;
O_845 = new ArrBuilder().Add(c0_835).Spread(Call(jag_834, V.Undef, c0_835, c1_836, ((V)(14D)), ((V)(0.22)))).Add(c1_836).Add(c2_837).Spread(Call(jag_834, V.Undef, c2_837, c3_838, ((V)(12D)), ((V)(0.22)))).Spread(torn_844).Spread(Call(jag_834, V.Undef, c4_839, c5_840, ((V)(10D)), ((V)(0.3)))).Add(c5_840).Spread(Call(jag_834, V.Undef, c5_840, r0_841, ((V)(4D)), ((V)(0.2)))).Add(r0_841).Add(r1_842).Add(r2_843).Spread(Call(jag_834, V.Undef, r2_843, c0_835, ((V)(8D)), ((V)(0.22)))).V;
od_846 = Call(pth_30, V.Undef, O_845);
fl_847 = Fn((V _arrowThis889, int _argc880, V Tp_886, V q1_887, V q2_888, V _a885, V[] _rest881) => {
return ((V)(string.Concat("M", ToStr(Call(P2_28, V.Undef, c1_836)), "L", ToStr(Call(P2_28, V.Undef, c2_837)), "Q", ToStr(Call(P2_28, V.Undef, q1_887)), " ", ToStr(Call(P2_28, V.Undef, Tp_886)), "Q", ToStr(Call(P2_28, V.Undef, q2_888)), " ", ToStr(Call(P2_28, V.Undef, c1_836)), "Z")));
}, 3, "", true);
d1_848 = Call(fl_847, V.Undef, Arr(((V)((W_812 - 7.6))), ((V)(7.6))), Arr(((V)((W_812 - 3D))), ((V)(7D))), Arr(((V)((W_812 - 7D))), ((V)(3.4))));
d2_849 = Call(fl_847, V.Undef, Arr(((V)((W_812 - 6.2))), ((V)(6.2))), Arr(((V)((W_812 - 2.6))), ((V)(5.9))), Arr(((V)((W_812 - 6D))), ((V)(2.9))));
tape_850 = Fn((V _arrowThis902, int _argc890, V x_896, V y_897, V L_898, V Wd_899, V[] _rest891) => {
MC[] _mc916 = _mc;
double hl_903 = 0;
double hw_904 = 0;
V rt_905 = default;
V lf_906 = default;
V d_907 = default;
V rot_900 = default;
V op_901 = default;
rot_900 = (_argc890 > 4 ? _rest891[0] : V.Undef);
op_901 = (_argc890 > 5 ? _rest891[1] : V.Undef);
hl_903 = (ToNum(L_898) / 2D);
hw_904 = (ToNum(Wd_899) / 2D);
rt_905 = InvokeC(Call(rep_27, V.Undef, ((V)(4D)), Fn((V _arrowThis915, int _argc908, V i_914, V _a911, V _a912, V _a913, V[] _rest909) => {
return ((V)(string.Concat("L", ToStr(Call(f1_25, V.Undef, ((V)((hl_903 + (NumTruthy((ToNum(i_914) % 2D)) ? 0D : 0.45)))))), " ", ToStr(Call(f1_25, V.Undef, ((V)(((-hw_904) + ((ToNum(Add(i_914, ((V)(1D)))) * ToNum(Wd_899)) / 4D)))))))));
}, 1, "", true)), "join", ref _mc916[36], ((V)("")));
lf_906 = InvokeC(Call(rep_27, V.Undef, ((V)(4D)), Fn((V _arrowThis924, int _argc917, V i_923, V _a920, V _a921, V _a922, V[] _rest918) => {
return ((V)(string.Concat("L", ToStr(Call(f1_25, V.Undef, ((V)(((-hl_903) - (NumTruthy((ToNum(i_923) % 2D)) ? 0D : 0.45)))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((hw_904 - ((ToNum(Add(i_923, ((V)(1D)))) * ToNum(Wd_899)) / 4D)))))))));
}, 1, "", true)), "join", ref _mc916[37], ((V)("")));
d_907 = ((V)(string.Concat("M", ToStr(Call(f1_25, V.Undef, ((V)((-hl_903))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((-hw_904))))), "H", ToStr(Call(f1_25, V.Undef, ((V)(hl_903)))), ToStr(rt_905), "L", ToStr(Call(f1_25, V.Undef, ((V)((-hl_903))))), " ", ToStr(Call(f1_25, V.Undef, ((V)(hw_904)))), ToStr(lf_906), "Z")));
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(f1_25, V.Undef, x_896)), " ", ToStr(Call(f1_25, V.Undef, y_897)), ") rotate(", ToStr(rot_900), ")\" opacity=\"", ToStr((op_901 is var _t925 && Truthy(_t925) ? _t925 : ((V)(1D)))), "\"><path d=\"", ToStr(d_907), "\" fill=\"#fff6c8\" opacity=\"0.8\" stroke=\"#c9b67a\" stroke-width=\"0.35\" stroke-linejoin=\"round\"/><path d=\"M", ToStr(Call(f1_25, V.Undef, ((V)(((-hl_903) * 0.6))))), " ", ToStr(Call(f1_25, V.Undef, ((V)(((-hw_904) * 0.45))))), "H", ToStr(Call(f1_25, V.Undef, ((V)((hl_903 * 0.3))))), "\" stroke=\"#ffffff\" stroke-width=\"0.5\" stroke-linecap=\"round\"/></g>")));
return default;
}, 6, "", true);
crease_851 = ((V)(string.Concat("<path d=\"M", NumStr((W_812 / 2D)), " 0V", NumStr(Hh_813), "M0 ", NumStr((Hh_813 / 2D)), "H", NumStr(W_812), "\" stroke=\"#000000\" stroke-opacity=\"0.2\" stroke-width=\"0.5\"/><path d=\"M", NumStr(((W_812 / 2D) + 0.45)), " 0V", NumStr(Hh_813), "M0 ", NumStr(((Hh_813 / 2D) + 0.45)), "H", NumStr(W_812), "\" stroke=\"#ffffff\" stroke-opacity=\"0.24\" stroke-width=\"0.35\"/><rect x=\"", NumStr((W_812 / 2D)), "\" width=\"", NumStr((W_812 / 2D)), "\" height=\"", NumStr(Hh_813), "\" fill=\"#000000\" opacity=\"0.04\"/><rect y=\"", NumStr((Hh_813 / 2D)), "\" width=\"", NumStr(W_812), "\" height=\"", NumStr((Hh_813 / 2D)), "\" fill=\"#ffffff\" opacity=\"0.03\"/>")));
wr_852 = ((V)("<g filter=\"url(#m12b2)\"><path d=\"M7 54Q16 47 25 49\" stroke=\"#000000\" stroke-opacity=\"0.16\" stroke-width=\"1.3\" fill=\"none\"/><path d=\"M7.6 55.2Q16.6 48.2 25.6 50.2\" stroke=\"#ffffff\" stroke-opacity=\"0.14\" stroke-width=\"1\" fill=\"none\"/><path d=\"M36 16Q42 24 40 33\" stroke=\"#000000\" stroke-opacity=\"0.12\" stroke-width=\"1.2\" fill=\"none\"/><path d=\"M37.2 16Q43.2 24 41.2 33\" stroke=\"#ffffff\" stroke-opacity=\"0.12\" stroke-width=\"0.9\" fill=\"none\"/></g>"));
defs_853 = ((V)(JsStrBuf.Begin().S("<defs><clipPath id=\"tpc\"><path d=\"").V(od_846).S("\"/></clipPath><linearGradient id=\"tpg\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.45\" stop-color=\"#ffffff\" stop-opacity=\"0.55\"/><stop offset=\"0.6\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0.2\"/></linearGradient>").S(string.Concat("<linearGradient id=\"tpb\" gradientUnits=\"userSpaceOnUse\" x1=\"", NumStr((W_812 - 3.5)), "\" y1=\"3.5\" x2=\"", NumStr((W_812 - 7.6)), "\" y2=\"7.6\"><stop offset=\"0\" stop-color=\"#cfc5ab\"/><stop offset=\"1\" stop-color=\"#f4eddc\"/></linearGradient></defs>")).End()));
s_854 = Call(WD_38, V.Undef, C_832, ((V)(X0_815)), ((V)(Hh_813)), ((V)(0.06)), ((V)(string.Concat("<path d=\"", ToStr(od_846), "\" fill=\"#000000\" opacity=\"0.35\" transform=\"translate(0.5 0.9)\" filter=\"url(#m12b1)\"/>"))));
s_854 = Add(s_854, Call(WD_38, V.Undef, C_832, ((V)(X0_815)), ((V)(Hh_813)), ((V)(Z_814)), ((V)(JsStrBuf.Begin().V(defs_853).S(string.Concat("<g clip-path=\"url(#tpc)\">", ToStr(Call(artSpace_60, V.Undef, ((V)("tp")), ((V)(W_812)), ((V)(Hh_813)))), ToStr(Call(paperFx_42, V.Undef, ((V)("tp")), ((V)(W_812)), ((V)(Hh_813)), ((V)(1D)))), "<path d=\"M", NumStr((W_812 / 2D)), " 0V", NumStr(Hh_813), "M0 ", NumStr((Hh_813 / 2D)), "H", NumStr(W_812), "\" stroke=\"#ffffff\" stroke-opacity=\"0.18\" stroke-width=\"0.5\"/></g>")).S(string.Concat("<path d=\"", ToStr(od_846), "\" fill=\"none\" stroke=\"#3a2a2e\" stroke-width=\"0.8\" stroke-linejoin=\"round\"/>")).S(string.Concat("<path d=\"", ToStr(d1_848), "\" fill=\"#000000\" opacity=\"0.32\" transform=\"translate(0.8 1)\" filter=\"url(#m12b1)\"/><path d=\"", ToStr(d1_848), "\" fill=\"url(#tpb)\" stroke=\"#3a2a2e\" stroke-width=\"0.6\" stroke-linejoin=\"round\"><animate attributeName=\"d\" values=\"", ToStr(d1_848), ";", ToStr(d2_849), ";", ToStr(d1_848), "\" dur=\"3.4s\" repeatCount=\"indefinite\"", ToStr(Call(SPL_24, V.Undef, ((V)(2D)))), "/></path>")).V(Call(tape_850, V.Undef, ((V)(2.6)), ((V)(2.8)), ((V)(12D)), ((V)(4D)), ((V)((-42D))))).V(Call(tape_850, V.Undef, ((V)(3D)), ((V)((Hh_813 - 3.2))), ((V)(11D)), ((V)(4D)), ((V)(38D)))).V(Call(tape_850, V.Undef, ((V)((W_812 - 1.2))), ((V)((Hh_813 * 0.46))), ((V)(10D)), ((V)(3.6)), ((V)(84D)))).V(Call(tape_850, V.Undef, ((V)((W_812 - 1.6))), ((V)(1.8)), ((V)(6D)), ((V)(3D)), ((V)(45D)), ((V)(0.6)))).End())), ((V)(W_812)), ((V)(Hh_813))));
return Lit(ref _sh[14], _ln[14], DEF12_37, s_854, InvokeC(C_832, "bb", ref _mc926[38], ((V)(3D))));
return default;
}, 1, "", true), ref _ic927[64]);
return D_816;
return default;
}, 1, "", true), ref _ic248[65]);
SetC(N_12, "trio12", Fn((V _arrowThis935, int _argc928, V S_934, V _a931, V _a932, V _a933, V[] _rest929) => {
IC[] _ic980 = _ic;
V FS_936 = default;
double FD_937 = 0;
double FB_938 = 0;
double MI_939 = 0;
V FC_940 = default;
V D_941 = default;
FS_936 = Arr(Lit(ref _sh[15], _ln[15], ((V)((-44D))), ((V)(36D)), ((V)(50D)), ((V)(5D)), artRocket_61), Lit(ref _sh[16], _ln[16], ((V)(0D)), ((V)(40D)), ((V)(58D)), ((V)(1D)), artSaucer_62), Lit(ref _sh[17], _ln[17], ((V)(44D)), ((V)(36D)), ((V)(50D)), ((V)(5D)), artRobot_63));
FD_937 = 2.6;
FB_938 = 2.4;
MI_939 = 3.2;
FC_940 = ((V)("#1c1b1e"));
D_941 = Lit(ref _sh[18], _ln[18], ((V)(136D)), ((V)(6D)), ((V)("wall")), ((V)(44D)), Fn((V _arrowThis948, int _argc942, V _a944, V _a945, V _a946, V _a947, V[] _rest943) => {
return Arr();
}, 0, "build", true));
SetC(D_941, "fx", Fn((V _arrowThis956, int _argc949, V ctx_955, V _a952, V _a953, V _a954, V[] _rest950) => {
MC[] _mc979 = _mc;
V C_957 = default;
JsStrBuf s_958 = null;
C_957 = Call(cam_15, V.Undef, ctx_955);
s_958 = new JsStrBuf("");
InvokeC(FS_936, "forEach", ref _mc979[40], Fn((V _arrowThis967, int _argc959, V F_965, V i_966, V _a963, V _a964, V[] _rest960) => {
MC[] _mc978 = _mc;
IC[] _ic977 = _ic;
double x0_968 = 0;
V yt_969 = default;
double ow_970 = 0;
double oh_971 = 0;
double aw_972 = 0;
double ah_973 = 0;
V p_974 = default;
double e_975 = 0;
V bev_976 = default;
x0_968 = (ToNum(GetC(F_965, "x", ref _ic977[66])) - (ToNum(GetC(F_965, "w", ref _ic977[67])) / 2D));
yt_969 = Add(GetC(F_965, "y", ref _ic977[68]), GetC(F_965, "h", ref _ic977[69]));
ow_970 = (ToNum(GetC(F_965, "w", ref _ic977[70])) - (2D * FB_938));
oh_971 = (ToNum(GetC(F_965, "h", ref _ic977[71])) - (2D * FB_938));
aw_972 = (ow_970 - (2D * MI_939));
ah_973 = (oh_971 - (2D * MI_939));
p_974 = ((V)(JsStrBuf.Begin().S("tr").V(i_966).End()));
e_975 = 0.6;
s_958.V(Call(wsh_39, V.Undef, C_957, ((V)(x0_968)), yt_969, GetC(F_965, "w", ref _ic977[72]), GetC(F_965, "h", ref _ic977[73]), Lit(ref _sh[19], _ln[19], ((V)(1.8)), ((V)(2.8)), ((V)(0.42)))));
bev_976 = ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_25, V.Undef, ((V)((MI_939 - e_975))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((MI_939 - e_975))))), "H", ToStr(Call(f1_25, V.Undef, ((V)(((MI_939 + aw_972) + e_975))))), "L", ToStr(Call(f1_25, V.Undef, ((V)((MI_939 + aw_972))))), " ", NumStr(MI_939), "H", NumStr(MI_939), "Z\" fill=\"#d6ccb6\"/><path d=\"M", ToStr(Call(f1_25, V.Undef, ((V)((MI_939 - e_975))))), " ", ToStr(Call(f1_25, V.Undef, ((V)(((MI_939 + ah_973) + e_975))))), "H", ToStr(Call(f1_25, V.Undef, ((V)(((MI_939 + aw_972) + e_975))))), "L", ToStr(Call(f1_25, V.Undef, ((V)((MI_939 + aw_972))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((MI_939 + ah_973))))), "H", NumStr(MI_939), "Z\" fill=\"#fffaf0\"/><path d=\"M", ToStr(Call(f1_25, V.Undef, ((V)((MI_939 - e_975))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((MI_939 - e_975))))), "V", ToStr(Call(f1_25, V.Undef, ((V)(((MI_939 + ah_973) + e_975))))), "L", NumStr(MI_939), " ", ToStr(Call(f1_25, V.Undef, ((V)((MI_939 + ah_973))))), "V", NumStr(MI_939), "Z\" fill=\"#e6ddc9\"/><path d=\"M", ToStr(Call(f1_25, V.Undef, ((V)(((MI_939 + aw_972) + e_975))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((MI_939 - e_975))))), "V", ToStr(Call(f1_25, V.Undef, ((V)(((MI_939 + ah_973) + e_975))))), "L", ToStr(Call(f1_25, V.Undef, ((V)((MI_939 + aw_972))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((MI_939 + ah_973))))), "V", NumStr(MI_939), "Z\" fill=\"#f8f1e2\"/>")));
s_958.V(Call(WD_38, V.Undef, C_957, ((V)((x0_968 + FB_938))), ((V)((ToNum(yt_969) - FB_938))), ((V)(0.5)), ((V)(string.Concat(string.Concat("<rect width=\"", ToStr(Call(f1_25, V.Undef, ((V)(ow_970)))), "\" height=\"", ToStr(Call(f1_25, V.Undef, ((V)(oh_971)))), "\" fill=\"#efe6d2\"/>", ToStr(bev_976), "<g transform=\"translate(", NumStr(MI_939), " ", NumStr(MI_939), ")\"><clipPath id=\"", ToStr(p_974), "c\"><rect width=\"", ToStr(Call(f1_25, V.Undef, ((V)(aw_972)))), "\" height=\"", ToStr(Call(f1_25, V.Undef, ((V)(ah_973)))), "\"/></clipPath><g clip-path=\"url(#", ToStr(p_974), "c)\">", ToStr(InvokeC(F_965, "a", ref _mc978[39], p_974, ((V)(aw_972)), ((V)(ah_973)))), ToStr(Call(paperFx_42, V.Undef, p_974, ((V)(aw_972)), ((V)(ah_973)), ((V)(1D)))), "</g></g>"), string.Concat("<rect width=\"", ToStr(Call(f1_25, V.Undef, ((V)(ow_970)))), "\" height=\"2.6\" fill=\"url(#m12rt)\"/><rect width=\"2.2\" height=\"", ToStr(Call(f1_25, V.Undef, ((V)(oh_971)))), "\" fill=\"url(#m12rl)\"/>")))), ((V)(ow_970)), ((V)(oh_971))));
s_958.V(Call(innerW_40, V.Undef, C_957, ((V)((x0_968 + FB_938))), ((V)((ToNum(Add(((V)(x0_968)), GetC(F_965, "w", ref _ic977[74]))) - FB_938))), Add(GetC(F_965, "y", ref _ic977[75]), ((V)(FB_938))), ((V)((ToNum(yt_969) - FB_938))), ((V)(0.5)), ((V)(FD_937)), FC_940, ((V)(0.95))));
s_958.V(Call(box3_33, V.Undef, C_957, Lit(ref _sh[21], _ln[21], Arr(GetC(F_965, "x", ref _ic977[76]), GetC(F_965, "y", ref _ic977[77]), ((V)((FD_937 / 2D)))), GetC(F_965, "w", ref _ic977[78]), GetC(F_965, "h", ref _ic977[79]), ((V)(FD_937)), ((V)(0.3)), FC_940, ((V)("brush")), ((V)(0.5)), Lit(ref _sh[20], _ln[20], Arr(((V)(FB_938)), ((V)(FB_938)), ((V)(FB_938)), ((V)(FB_938)))), ((V)("#050506")), ((V)(0.35)), ((V)(0.3)))));
s_958.V(Call(pane_36, V.Undef, C_957, Arr(((V)((x0_968 + FB_938))), ((V)((ToNum(yt_969) - FB_938))), ((V)((FD_937 - 0.5)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))), ((V)(ow_970)), ((V)(oh_971)), Lit(ref _sh[22], _ln[22], ((V)(0.04)), ((V)(0.85)), ((V)(0.25)))));
return default;
}, 2, "", true));
return Lit(ref _sh[23], _ln[23], DEF12_37, ((V)(s_958.Str)), InvokeC(C_957, "bb", ref _mc979[41], ((V)(4D))));
return default;
}, 1, "", true), ref _ic980[80]);
return D_941;
return default;
}, 1, "", true), ref _ic248[81]);
SetC(N_12, "lbox12", Fn((V _arrowThis988, int _argc981, V S_987, V _a984, V _a985, V _a986, V[] _rest982) => {
MC[] _mc1010 = _mc;
IC[] _ic1062 = _ic;
double W_989 = 0;
double Hh_990 = 0;
double Dp_991 = 0;
double BW_992 = 0;
double HW_993 = 0;
double HH_994 = 0;
V D_995 = default;
V BP_996 = default;
double L0_997 = 0;
double L1_998 = 0;
double B0_999 = 0;
double B1_1000 = 0;
W_989 = 70D;
Hh_990 = 100D;
Dp_991 = 6D;
BW_992 = 9D;
HW_993 = 60D;
HH_994 = 13D;
D_995 = Lit(ref _sh[24], _ln[24], ((V)(80D)), ((V)(10D)), ((V)("wall")), ((V)(30D)), Fn((V _arrowThis1007, int _argc1001, V _a1003, V _a1004, V _a1005, V _a1006, V[] _rest1002) => {
return Arr();
}, 0, "build", true));
BP_996 = Arr();
L0_997 = (((-W_989) / 2D) + 4.5);
L1_998 = ((W_989 / 2D) - 4.5);
B0_999 = 4.5;
B1_1000 = (Hh_990 - 4.5);
{
double i_1008 = 0;
i_1008 = 0D;
while (true) {
if (!((i_1008 < 9D))) break;
PushC(BP_996, ref _mc1010[42], Arr(((V)((L0_997 + (((L1_998 - L0_997) * i_1008) / 8D)))), ((V)(B1_1000))));
i_1008++;
}
}
{
double i_1011 = 0;
i_1011 = 1D;
while (true) {
if (!((i_1011 < 12D))) break;
PushC(BP_996, ref _mc1010[43], Arr(((V)(L1_998)), ((V)((B1_1000 - (((B1_1000 - B0_999) * i_1011) / 12D))))));
i_1011++;
}
}
{
double i_1013 = 0;
i_1013 = 8D;
while (true) {
if (!((i_1013 >= 0D))) break;
PushC(BP_996, ref _mc1010[44], Arr(((V)((L0_997 + (((L1_998 - L0_997) * i_1013) / 8D)))), ((V)(B0_999))));
i_1013--;
}
}
{
double i_1015 = 0;
i_1015 = 11D;
while (true) {
if (!((i_1015 >= 1D))) break;
PushC(BP_996, ref _mc1010[45], Arr(((V)(L0_997)), ((V)((B1_1000 - (((B1_1000 - B0_999) * i_1015) / 12D))))));
i_1015--;
}
}
SetC(D_995, "fx", Fn((V _arrowThis1024, int _argc1017, V ctx_1023, V _a1020, V _a1021, V _a1022, V[] _rest1018) => {
MC[] _mc1043 = _mc;
V C_1025 = default;
double ow_1026 = 0;
double oh_1027 = 0;
JsStrBuf s_1028 = null;
V sock_1029 = default;
V hdr_1030 = default;
C_1025 = Call(cam_15, V.Undef, ctx_1023);
ow_1026 = (W_989 - (2D * BW_992));
oh_1027 = (Hh_990 - (2D * BW_992));
s_1028 = new JsStrBuf("");
s_1028.V(Call(WD_38, V.Undef, C_1025, ((V)((((-W_989) / 2D) - 12D))), ((V)(((Hh_990 + HH_994) + 12D))), ((V)(0.05)), ((V)(string.Concat("<rect width=\"", NumStr((W_989 + 24D)), "\" height=\"", NumStr(((Hh_990 + HH_994) + 24D)), "\" rx=\"14\" fill=\"#ffc870\" opacity=\"0.3\" filter=\"url(#m11b8)\">", ToStr(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.22;0.34;0.22")), ((V)(3.2)), ((V)(0D)), Call(SPL_24, V.Undef, ((V)(2D))))), "</rect>")))));
s_1028.V(Call(wsh_39, V.Undef, C_1025, ((V)(((-W_989) / 2D))), ((V)((Hh_990 + HH_994))), ((V)(W_989)), ((V)((Hh_990 + HH_994))), Lit(ref _sh[25], _ln[25], ((V)(2.2)), ((V)(3.2)), ((V)(0.5)))));
s_1028.V(Call(WD_38, V.Undef, C_1025, ((V)((((-W_989) / 2D) + BW_992))), ((V)((Hh_990 - BW_992))), ((V)(1.2)), ((V)(string.Concat(string.Concat("<defs><radialGradient id=\"lbh\" cx=\"50%\" cy=\"45%\" r=\"60%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.3\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></radialGradient></defs>", ToStr(Call(artMoon_64, V.Undef, ((V)("lb")), ((V)(ow_1026)), ((V)(oh_1027)))), "<rect width=\"", NumStr(ow_1026), "\" height=\"", NumStr(oh_1027), "\" fill=\"url(#lbh)\"/>"), string.Concat("<rect x=\"0.6\" y=\"0.6\" width=\"", NumStr((ow_1026 - 1.2)), "\" height=\"", NumStr((oh_1027 - 1.2)), "\" fill=\"none\" stroke=\"#e2e5e8\" stroke-width=\"1.2\"/><rect x=\"1.2\" y=\"1.2\" width=\"", NumStr((ow_1026 - 2.4)), "\" height=\"", NumStr((oh_1027 - 2.4)), "\" fill=\"none\" stroke=\"#8a8f95\" stroke-width=\"0.25\"/>")))), ((V)(ow_1026)), ((V)(oh_1027))));
s_1028.V(Call(innerW_40, V.Undef, C_1025, ((V)((((-W_989) / 2D) + BW_992))), ((V)(((W_989 / 2D) - BW_992))), ((V)(BW_992)), ((V)((Hh_990 - BW_992))), ((V)(1.2)), ((V)(Dp_991)), ((V)("#d4d8dc")), ((V)(0.95))));
sock_1029 = InvokeC(InvokeC(BP_996, "map", ref _mc1043[46], Fn((V _arrowThis1042, int _argc1031, V _a1033, V _a1034, V _a1035, V _a1036, V[] _rest1032) => {
V x_1039 = default;
V y_1041 = default;
{ V _t1037 = ListOf(_a1033);
{ V _t1038 = GetIdx(_t1037, 0D);
x_1039 = _t1038; }
{ V _t1040 = GetIdx(_t1037, 1D);
y_1041 = _t1040; }
}
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_25, V.Undef, Add(x_1039, ((V)((W_989 / 2D)))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((Hh_990 - ToNum(y_1041)))))), "\" r=\"1.9\" fill=\"#232326\" stroke=\"#c9a24a\" stroke-width=\"0.3\"/>")));
}, 1, "", true)), "join", ref _mc1043[47], ((V)("")));
s_1028.V(Call(box3_33, V.Undef, C_1025, Lit(ref _sh[28], _ln[28], Arr(((V)(0D)), ((V)(0D)), ((V)((Dp_991 / 2D)))), ((V)(W_989)), ((V)(Hh_990)), ((V)(Dp_991)), ((V)(0.8)), ((V)("#141416")), ((V)(0.5)), Lit(ref _sh[26], _ln[26], Arr(((V)(BW_992)), ((V)(BW_992)), ((V)(BW_992)), ((V)(BW_992)))), Lit(ref _sh[27], _ln[27], ((V)(string.Concat("<rect x=\"1.2\" y=\"1.2\" width=\"", NumStr((W_989 - 2.4)), "\" height=\"", NumStr((Hh_990 - 2.4)), "\" rx=\"0.6\" fill=\"none\" stroke=\"#c9a24a\" stroke-width=\"0.45\"/><rect x=\"", NumStr((BW_992 - 1D)), "\" y=\"", NumStr((BW_992 - 1D)), "\" width=\"", NumStr((ow_1026 + 2D)), "\" height=\"", NumStr((oh_1027 + 2D)), "\" fill=\"none\" stroke=\"#c9a24a\" stroke-width=\"0.45\"/>", ToStr(sock_1029))))), ((V)("#050506")), ((V)(0.4)), ((V)(0.3)))));
hdr_1030 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"2.4\" y=\"2.2\" width=\"", NumStr((HW_993 - 4.8)), "\" height=\"8.6\" rx=\"0.8\" fill=\"#fff8e6\"/><rect x=\"2.4\" y=\"2.2\" width=\"", NumStr((HW_993 - 4.8)), "\" height=\"8.6\" rx=\"0.8\" fill=\"url(#lbh)\"/>")).V(Call(T_41, V.Undef, ((V)((HW_993 / 2D))), ((V)(8.6)), ((V)(5.4)), ((V)("#c8202a")), ((V)("NOW PLAYING")), ((V)("letter-spacing=\"0.5\"")))).S(string.Concat("<rect x=\"2.4\" y=\"2.2\" width=\"", NumStr((HW_993 - 4.8)), "\" height=\"8.6\" rx=\"0.8\" fill=\"none\" stroke=\"#c9a24a\" stroke-width=\"0.4\"/>")).End()));
s_1028.V(Call(box3_33, V.Undef, C_1025, Lit(ref _sh[30], _ln[30], Arr(((V)(0D)), ((V)(Hh_990)), ((V)(2.6))), ((V)(HW_993)), ((V)(HH_994)), ((V)(5.2)), ((V)(0.8)), ((V)("#141416")), ((V)(0.5)), Lit(ref _sh[29], _ln[29], hdr_1030), ((V)("#050506")), ((V)(0.4)), ((V)(0.3)))));
s_1028.V(Call(pane_36, V.Undef, C_1025, Arr(((V)((((-W_989) / 2D) + BW_992))), ((V)((Hh_990 - BW_992))), ((V)((Dp_991 - 0.6)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))), ((V)(ow_1026)), ((V)(oh_1027)), Lit(ref _sh[31], _ln[31], ((V)(0.03)), ((V)(0.6)), ((V)(0.2)))));
InvokeC(BP_996, "forEach", ref _mc1043[49], Fn((V _arrowThis1056, int _argc1044, V _a1046, V i_1050, V _a1048, V _a1049, V[] _rest1045) => {
MC[] _mc1060 = _mc;
IC[] _ic1061 = _ic;
V q_1057 = default;
V c_1058 = default;
double ph_1059 = 0;
V x_1053 = default;
V y_1055 = default;
{ V _t1051 = ListOf(_a1046);
{ V _t1052 = GetIdx(_t1051, 0D);
x_1053 = _t1052; }
{ V _t1054 = GetIdx(_t1051, 1D);
y_1055 = _t1054; }
}
q_1057 = Arr(x_1053, y_1055, ((V)((Dp_991 + 1.1))));
c_1058 = InvokeC(C_1025, "P", ref _mc1060[48], q_1057);
ph_1059 = (ToNum(i_1050) % 4D);
s_1028.V(Call(sph_35, V.Undef, C_1025, q_1057, ((V)(1.3)), ((V)("#9c875c")))).S(string.Concat("<g opacity=\"1\"><animate attributeName=\"opacity\" values=\"1;1;0.08;0.08\" keyTimes=\"0;0.25;0.5;0.75\" calcMode=\"discrete\" dur=\"1.6s\" begin=\"", ToStr(Call(n4_26, V.Undef, ((V)(((-ph_1059) * 0.4))))), "s\" repeatCount=\"indefinite\"/><circle cx=\"", ToStr(Call(f1_25, V.Undef, GetI(c_1058, 0))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, GetI(c_1058, 1))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetC(C_1025, "k", ref _ic1061[82])) * 3.8))))), "\" fill=\"url(#m11warm)\"/>", ToStr(Call(sph_35, V.Undef, C_1025, q_1057, ((V)(1.3)), ((V)("#fff2c4")))), "</g>"));
return default;
}, 2, "", true));
return Lit(ref _sh[32], _ln[32], DEF12_37, ((V)(s_1028.Str)), InvokeC(C_1025, "bb", ref _mc1043[50], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1062[83]);
return D_995;
return default;
}, 1, "", true), ref _ic248[84]);
SetC(N_12, "sbox12", Fn((V _arrowThis1070, int _argc1063, V S_1069, V _a1066, V _a1067, V _a1068, V[] _rest1064) => {
IC[] _ic1122 = _ic;
double W_1071 = 0;
double Hh_1072 = 0;
double Dp_1073 = 0;
double Tk_1074 = 0;
V WO_1075 = default;
V BR_1076 = default;
V D_1077 = default;
W_1071 = 64D;
Hh_1072 = 82D;
Dp_1073 = 11D;
Tk_1074 = 5D;
WO_1075 = ((V)("#5a3420"));
BR_1076 = ((V)("#d4a640"));
D_1077 = Lit(ref _sh[33], _ln[33], ((V)(70D)), ((V)(18D)), ((V)("wall")), ((V)(40D)), Fn((V _arrowThis1084, int _argc1078, V _a1080, V _a1081, V _a1082, V _a1083, V[] _rest1079) => {
return Arr();
}, 0, "build", true));
SetC(D_1077, "fx", Fn((V _arrowThis1092, int _argc1085, V ctx_1091, V _a1088, V _a1089, V _a1090, V[] _rest1086) => {
MC[] _mc1121 = _mc;
V C_1093 = default;
double iw_1094 = 0;
double ih_1095 = 0;
V rail_1096 = default;
JsStrBuf s_1097 = null;
V photo_1098 = default;
V plq_1099 = default;
double hx_1100 = 0;
double hz_1101 = 0;
C_1093 = Call(cam_15, V.Undef, ctx_1091);
iw_1094 = (W_1071 - (2D * Tk_1074));
ih_1095 = (Hh_1072 - (2D * Tk_1074));
rail_1096 = Fn((V _arrowThis1112, int _argc1102, V c_1108, V w_1109, V h_1110, V f_1111, V[] _rest1103) => {
return Call(box3_33, V.Undef, C_1093, Lit(ref _sh[35], _ln[35], c_1108, w_1109, h_1110, ((V)(Dp_1073)), ((V)(0.5)), WO_1075, ((V)("wood")), ((V)(0.35)), (Truthy(f_1111) ? Lit(ref _sh[34], _ln[34], f_1111) : V.Null), ((V)("#1e0f06")), ((V)(0.35)), ((V)(0.25))));
}, 4, "", true);
s_1097 = new JsStrBuf("");
s_1097.V(Call(wsh_39, V.Undef, C_1093, ((V)(((-W_1071) / 2D))), ((V)(Hh_1072)), ((V)(W_1071)), ((V)(Hh_1072)), Lit(ref _sh[36], _ln[36], ((V)(2.6)), ((V)(3.6)), ((V)(0.5)))));
photo_1098 = ((V)(string.Concat(string.Concat("<defs><linearGradient id=\"sbp\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9c9c9c\"/><stop offset=\"1\" stop-color=\"#3a3a3a\"/></linearGradient><radialGradient id=\"sbf\" cx=\"40%\" cy=\"35%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#f2f2f2\"/><stop offset=\"1\" stop-color=\"#9a9a9a\"/></radialGradient></defs><g transform=\"rotate(-4 11 14)\"><rect x=\"0.5\" y=\"0.8\" width=\"22\" height=\"28\" fill=\"#000000\" opacity=\"0.4\" filter=\"url(#m12b1)\"/><rect width=\"22\" height=\"28\" fill=\"#f4efe4\"/><rect x=\"1.6\" y=\"1.6\" width=\"18.8\" height=\"20\" fill=\"url(#sbp)\"/>", ""), string.Concat("<path d=\"M3.6 21.6Q4.6 15.6 11 15.2Q17.4 15.6 18.4 21.6Z\" fill=\"#2a2a2a\"/><ellipse cx=\"11\" cy=\"10\" rx=\"3.6\" ry=\"4.4\" fill=\"url(#sbf)\"/><path d=\"M7.2 9.4Q7 4.6 11.2 4.8Q15.4 5 14.8 9.6Q13.6 6.8 11 7.2Q8.6 7.4 7.2 9.4Z\" fill=\"#1a1a1a\"/><path d=\"M9.4 15.2L11 18L12.6 15.2\" fill=\"#e8e8e8\"/><path d=\"M8.8 8.9Q9.6 8.4 10.3 8.9M11.7 8.9Q12.4 8.4 13.2 8.9\" stroke=\"#3a3a3a\" stroke-width=\"0.3\" fill=\"none\"/><ellipse cx=\"9.6\" cy=\"9.6\" rx=\"0.5\" ry=\"0.32\" fill=\"#3a3a3a\"/><ellipse cx=\"12.4\" cy=\"9.6\" rx=\"0.5\" ry=\"0.32\" fill=\"#3a3a3a\"/><path d=\"M11 10.2L10.7 11.6H11.3\" stroke=\"#8a8a8a\" stroke-width=\"0.2\" fill=\"none\"/><path d=\"M10 12.6Q11 13.3 12 12.6Q11 12.2 10 12.6Z\" fill=\"#5a5a5a\"/><path d=\"M14.2 9.6Q15.6 12 14.6 14.4Q16.4 12 15 8.4Z\" fill=\"#1a1a1a\"/>", ""), string.Concat("<path d=\"M3 25.4c2 -3 3 1 4.5 -1s2 -2 2.6 0.5c0.6 1.6 2 -2.4 3.4 -0.6s1.6 0.8 3.4 -1.2M4 26.6c4 -0.6 9 -0.8 13 -0.2\" stroke=\"#1d3a9a\" stroke-width=\"0.45\" fill=\"none\" stroke-linecap=\"round\"/><rect width=\"22\" height=\"28\" fill=\"url(#m12gl)\"/></g>", ""))));
s_1097.V(Call(WD_38, V.Undef, C_1093, ((V)(((-iw_1094) / 2D))), ((V)((Hh_1072 - Tk_1074))), ((V)(0.3)), ((V)(string.Concat(string.Concat("<defs><radialGradient id=\"sbl\" cx=\"50%\" cy=\"4%\" r=\"95%\"><stop offset=\"0\" stop-color=\"#fff0c8\" stop-opacity=\"0.38\"/><stop offset=\"0.6\" stop-color=\"#fff0c8\" stop-opacity=\"0.05\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.3\"/></radialGradient></defs><rect width=\"", NumStr(iw_1094), "\" height=\"", NumStr(ih_1095), "\" fill=\"#1f3a2d\"/><rect width=\"", NumStr(iw_1094), "\" height=\"", NumStr(ih_1095), "\" fill=\"url(#sbl)\"/>"), string.Concat("<g transform=\"translate(3 4)\">", ToStr(photo_1098), "</g><rect width=\"", NumStr(iw_1094), "\" height=\"4\" fill=\"url(#m12rt)\"/><rect width=\"3\" height=\"", NumStr(ih_1095), "\" fill=\"url(#m12rl)\"/>")))), ((V)(iw_1094)), ((V)(ih_1095))));
plq_1099 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"", NumStr(((W_1071 / 2D) - 13D)), "\" y=\"1\" width=\"26\" height=\"3\" rx=\"0.4\" fill=\"url(#sbb)\"/><rect x=\"", NumStr(((W_1071 / 2D) - 13D)), "\" y=\"1\" width=\"26\" height=\"3\" rx=\"0.4\" fill=\"none\" stroke=\"#7a5a1c\" stroke-width=\"0.2\"/>")).V(Call(T_41, V.Undef, ((V)((W_1071 / 2D))), ((V)(3D)), ((V)(1.35)), ((V)("#4a3410")), ((V)("GOLDEN AGE \u00b7 SIGNED REPLICA \u00b7 1939")), ((V)("letter-spacing=\"0.15\"")))).End()));
s_1097.S(string.Concat("<defs><linearGradient id=\"sbb\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f6dc8a\"/><stop offset=\"0.5\" stop-color=\"#c99a3a\"/><stop offset=\"1\" stop-color=\"#8a6420\"/></linearGradient></defs>", ""));
s_1097.V(Add(Add(Call(rail_1096, V.Undef, Arr(((V)(0D)), ((V)(0D)), ((V)((Dp_1073 / 2D)))), ((V)(W_1071)), ((V)(Tk_1074)), plq_1099), Call(rail_1096, V.Undef, Arr(((V)((((-W_1071) / 2D) + (Tk_1074 / 2D)))), ((V)(Tk_1074)), ((V)((Dp_1073 / 2D)))), ((V)(Tk_1074)), ((V)(ih_1095)))), Call(rail_1096, V.Undef, Arr(((V)(((W_1071 / 2D) - (Tk_1074 / 2D)))), ((V)(Tk_1074)), ((V)((Dp_1073 / 2D)))), ((V)(Tk_1074)), ((V)(ih_1095)))));
s_1097.V(Add(Add(Add(Add(Invoke(H_14, "shadow", C_1093, ((V)(13D)), ((V)(4D)), ((V)(3D)), ((V)(2D)), ((V)(0.7)), ((V)((Tk_1074 + 0.02)))), Call(cyl3_34, V.Undef, C_1093, Arr(((V)(15D)), ((V)(Tk_1074)), ((V)(4.2))), Arr(((V)(6D)), ((V)(((Hh_1072 - Tk_1074) - 6D))), ((V)(2.6))), ((V)(0.85)), ((V)("#141416")), Lit(ref _sh[37], _ln[37], ((V)("gloss")), ((V)(0.25))))), Call(cyl3_34, V.Undef, C_1093, Arr(((V)(15D)), ((V)(Tk_1074)), ((V)(4.2))), Arr(((V)(14.7)), ((V)((Tk_1074 + 2.4))), ((V)(4.15))), ((V)(0.95)), BR_1076, Lit(ref _sh[38], _ln[38], ((V)("metal")), ((V)(0.2))))), Call(cyl3_34, V.Undef, C_1093, Arr(((V)(6.6)), ((V)(((Hh_1072 - Tk_1074) - 10.2))), ((V)(2.7))), Arr(((V)(6.3)), ((V)(((Hh_1072 - Tk_1074) - 8.2))), ((V)(2.65))), ((V)(1D)), ((V)("#d9dce0")), Lit(ref _sh[39], _ln[39], ((V)("chrome")), ((V)(0.2))))), Call(sph_35, V.Undef, C_1093, Arr(((V)(6D)), ((V)(((Hh_1072 - Tk_1074) - 6D))), ((V)(2.6))), ((V)(2.1)), BR_1076)));
hx_1100 = (-10D);
hz_1101 = 5.5;
s_1097.V(Add(Add(Add(Invoke(H_14, "shadow", C_1093, ((V)((hx_1100 + 1D))), ((V)((hz_1101 + 0.6))), ((V)(6.2)), ((V)(4D)), ((V)(0.9)), ((V)((Tk_1074 + 0.02)))), Call(cyl3_34, V.Undef, C_1093, Arr(((V)(hx_1100)), ((V)(Tk_1074)), ((V)(hz_1101))), Arr(((V)(hx_1100)), ((V)((Tk_1074 + 0.7))), ((V)(hz_1101))), ((V)(5.4)), ((V)("#1b1b1e")), Lit(ref _sh[40], _ln[40], ((V)("gloss")), ((V)(0.3))))), Call(cyl3_34, V.Undef, C_1093, Arr(((V)(hx_1100)), ((V)((Tk_1074 + 0.7))), ((V)(hz_1101))), Arr(((V)(hx_1100)), ((V)((Tk_1074 + 12D))), ((V)(hz_1101))), ((V)(3.8)), ((V)("#141417")), Lit(ref _sh[41], _ln[41], ((V)(4.1)), ((V)("gloss")), ((V)(0.3))))), Call(cyl3_34, V.Undef, C_1093, Arr(((V)(hx_1100)), ((V)((Tk_1074 + 0.7))), ((V)(hz_1101))), Arr(((V)(hx_1100)), ((V)((Tk_1074 + 3D))), ((V)(hz_1101))), ((V)(3.86)), ((V)("#6a1a2a")), Lit(ref _sh[42], _ln[42], ((V)(3.92)), ((V)("gloss")), ((V)(1D)), ((V)(0.2))))));
s_1097.V(Call(rail_1096, V.Undef, Arr(((V)(0D)), ((V)((Hh_1072 - Tk_1074))), ((V)((Dp_1073 / 2D)))), ((V)(W_1071)), ((V)(Tk_1074))));
s_1097.V(Call(pane_36, V.Undef, C_1093, Arr(((V)(((-iw_1094) / 2D))), ((V)((Hh_1072 - Tk_1074))), ((V)((Dp_1073 - 0.4)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))), ((V)(iw_1094)), ((V)(ih_1095)), Lit(ref _sh[43], _ln[43], ((V)(0.05)), ((V)(0.9)), ((V)(0.3)))));
s_1097.V(Call(WD_38, V.Undef, C_1093, ((V)(((-iw_1094) / 2D))), ((V)((Hh_1072 - Tk_1074))), ((V)((Dp_1073 - 0.3))), ((V)(string.Concat("<defs><linearGradient id=\"sbw\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffe4a8\" stop-opacity=\"0.3\"/><stop offset=\"1\" stop-color=\"#ffe4a8\" stop-opacity=\"0\"/></linearGradient></defs><path d=\"M", NumStr(((iw_1094 / 2D) - 14D)), " 0H", NumStr(((iw_1094 / 2D) + 14D)), "L", NumStr(iw_1094), " ", NumStr((ih_1095 * 0.6)), "H0Z\" fill=\"url(#sbw)\"/>")))));
InvokeC(Arr(((V)((-10D))), ((V)(10D))), "forEach", ref _mc1121[51], Fn((V _arrowThis1120, int _argc1113, V x_1119, V _a1116, V _a1117, V _a1118, V[] _rest1114) => {
return ((V)(s_1097.V(Call(cyl3_34, V.Undef, C_1093, Arr(x_1119, ((V)((Hh_1072 - 1.6))), ((V)(Dp_1073))), Arr(x_1119, ((V)((Hh_1072 + 2.4))), ((V)((Dp_1073 + 3.6)))), ((V)(0.5)), BR_1076, Lit(ref _sh[44], _ln[44], ((V)("metal")), ((V)(0.2))))).Str));
}, 1, "", true));
s_1097.V(Call(cyl3_34, V.Undef, C_1093, Arr(((V)((-14D))), ((V)((Hh_1072 + 2.9))), ((V)((Dp_1073 + 4.2)))), Arr(((V)(14D)), ((V)((Hh_1072 + 2.9))), ((V)((Dp_1073 + 4.2)))), ((V)(1.8)), BR_1076, Lit(ref _sh[45], _ln[45], ((V)("metal")), ((V)(0.3)))));
return Lit(ref _sh[46], _ln[46], DEF12_37, ((V)(s_1097.Str)), InvokeC(C_1093, "bb", ref _mc1121[52], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1122[85]);
return D_1077;
return default;
}, 1, "", true), ref _ic248[86]);
aNeb_65 = Fn((V _arrowThis1132, int _argc1123, V p_1129, V w_1130, V h_1131, V _a1128, V[] _rest1124) => {
V R_1133 = default;
V st_1134 = default;
V field_1135 = default;
R_1133 = Call(rng_21, V.Undef, ((V)(JsStrBuf.Begin().S("neb").V(p_1129).End())));
st_1134 = Call(rep_27, V.Undef, ((V)(26D)), Fn((V _arrowThis1142, int _argc1136, V _a1138, V _a1139, V _a1140, V _a1141, V[] _rest1137) => {
return Arr(((V)((ToNum(Call(R_1133, V.Undef)) * ToNum(w_1130)))), ((V)((ToNum(Call(R_1133, V.Undef)) * ToNum(h_1131)))), ((V)((0.6 + (ToNum(Call(R_1133, V.Undef)) * 1.8)))), Call(R_1133, V.Undef));
}, 0, "", true));
field_1135 = Fn((V _arrowThis1150, int _argc1143, V dy_1149, V _a1146, V _a1147, V _a1148, V[] _rest1144) => {
MC[] _mc1167 = _mc;
return InvokeC(InvokeC(st_1134, "map", ref _mc1167[53], Fn((V _arrowThis1166, int _argc1151, V _a1153, V _a1154, V _a1155, V _a1156, V[] _rest1152) => {
V x_1159 = default;
V y_1161 = default;
V l_1163 = default;
V o_1165 = default;
{ V _t1157 = ListOf(_a1153);
{ V _t1158 = GetIdx(_t1157, 0D);
x_1159 = _t1158; }
{ V _t1160 = GetIdx(_t1157, 1D);
y_1161 = _t1160; }
{ V _t1162 = GetIdx(_t1157, 2D);
l_1163 = _t1162; }
{ V _t1164 = GetIdx(_t1157, 3D);
o_1165 = _t1164; }
}
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_25, V.Undef, x_1159)), " ", ToStr(Call(f1_25, V.Undef, Add(y_1161, dy_1149))), "v", ToStr(Call(f1_25, V.Undef, l_1163)), "\" stroke=\"#dff6ff\" stroke-opacity=\"", ToStr(Call(f1_25, V.Undef, ((V)((0.35 + (ToNum(o_1165) * 0.6)))))), "\" stroke-width=\"0.35\" stroke-linecap=\"round\"/>")));
}, 1, "", true)), "join", ref _mc1167[54], ((V)("")));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S(string.Concat("<defs><radialGradient id=\"", ToStr(p_1129), "b\" cx=\"50%\" cy=\"45%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#3a1f7a\"/><stop offset=\"0.55\" stop-color=\"#160c3a\"/><stop offset=\"1\" stop-color=\"#05030f\"/></radialGradient><radialGradient id=\"", ToStr(p_1129), "n\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#ff5fb4\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ff5fb4\" stop-opacity=\"0\"/></radialGradient></defs><rect width=\"", ToStr(Call(f1_25, V.Undef, w_1130)), "\" height=\"", ToStr(Call(f1_25, V.Undef, h_1131)), "\" fill=\"url(#", ToStr(p_1129), "b)\"/>")).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_1130) * 0.3))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_1131) * 0.66))))), "\" rx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_1130) * 0.5))))), "\" ry=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_1131) * 0.2))))), "\" fill=\"url(#", ToStr(p_1129), "n)\">", ToStr(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.6")), ((V)(5D)), ((V)(0D)), Call(SPL_24, V.Undef, ((V)(2D))))), "</ellipse>")).S(string.Concat("<g>", ToStr(Call(at_23, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;0 ", ToStr(Call(f1_25, V.Undef, h_1131))))), ((V)(2.6)))), ToStr(Call(field_1135, V.Undef, ((V)(0D)))), ToStr(Call(field_1135, V.Undef, ((V)((-ToNum(h_1131)))))), "</g>")).S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_1130) / 2D))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_1131) * 0.56))))), ") scale(", ToStr(Call(n4_26, V.Undef, ((V)((ToNum(w_1130) / 30D))))), ")\"><g>", ToStr(Call(at_23, V.Undef, ((V)("translate")), ((V)("0 -1;0 1;0 -1")), ((V)(2.2)), ((V)(0D)), Call(SPL_24, V.Undef, ((V)(2D))))), "<g transform=\"translate(0 9)\"><g>", ToStr(Call(at_23, V.Undef, ((V)("scale")), ((V)("1 1;1 1.4;1 0.85;1 1")), ((V)(0.32)))), "<path d=\"M-2.4 0Q0 9 2.4 0Z\" fill=\"#ffb02e\"/><path d=\"M-1.2 0Q0 5 1.2 0Z\" fill=\"#fff6c0\"/></g></g>")).S(string.Concat("<path d=\"M0 -12C4 -8 4.2 0 3 9H-3C-4.2 0 -4 -8 0 -12Z\" fill=\"#e8eef6\"/><path d=\"M0 -12C2 -10 2.6 -7.6 2.8 -6H-2.8C-2.6 -7.6 -2 -10 0 -12Z\" fill=\"#3fd0ff\"/><path d=\"M-3 3L-6.5 9.5L-3 8.6ZM3 3L6.5 9.5L3 8.6Z\" fill=\"#3fd0ff\"/><circle cy=\"-2\" r=\"1.6\" fill=\"#ff5fb4\" stroke=\"#5a5f6a\" stroke-width=\"0.5\"/></g></g>", "")).V(Call(T_41, V.Undef, ((V)((ToNum(w_1130) / 2D))), ((V)((ToNum(h_1131) * 0.12))), ((V)((ToNum(w_1130) * 0.11))), ((V)("#7ff0ff")), ((V)("NEBULA RUN")), ((V)("letter-spacing=\"0.3\"")))).End()));
return default;
}, 3, "", true);
aInk_66 = Fn((V _arrowThis1177, int _argc1168, V p_1174, V w_1175, V h_1176, V _a1173, V[] _rest1169) => {
MC[] _mc1204 = _mc;
double P_1178 = 0;
V wave_1179 = default;
P_1178 = (ToNum(w_1175) / 2D);
wave_1179 = Fn((V _arrowThis1192, int _argc1180, V yb_1186, V amp_1187, V col_1188, V op_1189, V[] _rest1181) => {
JsStrBuf d_1193 = null;
V dur_1190 = default;
V rev_1191 = default;
dur_1190 = (_argc1180 > 4 ? _rest1181[0] : V.Undef);
rev_1191 = (_argc1180 > 5 ? _rest1181[1] : V.Undef);
d_1193 = JsStrBuf.Local(string.Concat("M", ToStr(Call(f1_25, V.Undef, ((V)((-ToNum(w_1175)))))), " ", ToStr(Call(f1_25, V.Undef, yb_1186)), "Q", ToStr(Call(f1_25, V.Undef, ((V)(((-ToNum(w_1175)) + (P_1178 / 4D)))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(yb_1186) - ToNum(amp_1187)))))), " ", ToStr(Call(f1_25, V.Undef, ((V)(((-ToNum(w_1175)) + (P_1178 / 2D)))))), " ", ToStr(Call(f1_25, V.Undef, yb_1186))));
{
double x_1194 = 0;
x_1194 = ((-ToNum(w_1175)) + P_1178);
while (true) {
if (!((x_1194 <= ((2D * ToNum(w_1175)) + 0.01)))) break;
d_1193.S(string.Concat("T", ToStr(Call(f1_25, V.Undef, ((V)(x_1194)))), " ", ToStr(Call(f1_25, V.Undef, yb_1186))));
x_1194 = (x_1194 + (P_1178 / 2D));
}
}
d_1193.S(string.Concat("V", ToStr(Call(f1_25, V.Undef, Add(h_1176, ((V)(2D))))), "H", ToStr(Call(f1_25, V.Undef, ((V)((-ToNum(w_1175)))))), "Z"));
return ((V)(string.Concat("<path d=\"", d_1193.Str, "\" fill=\"", ToStr(col_1188), "\" opacity=\"", ToStr(op_1189), "\">", ToStr(Call(at_23, V.Undef, ((V)("translate")), ((V)((Truthy(rev_1191) ? string.Concat(ToStr(Call(f1_25, V.Undef, ((V)(P_1178)))), " 0;0 0") : string.Concat("0 0;", ToStr(Call(f1_25, V.Undef, ((V)(P_1178)))), " 0")))), dur_1190)), "</path>")));
return default;
}, 6, "", true);
return ((V)(JsStrBuf.Begin().S(string.Concat("<defs><linearGradient id=\"", ToStr(p_1174), "b\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#0b1430\"/><stop offset=\"1\" stop-color=\"#1b2d5a\"/></linearGradient><radialGradient id=\"", ToStr(p_1174), "g\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff1c8\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#fff1c8\" stop-opacity=\"0\"/></radialGradient></defs><rect width=\"", ToStr(Call(f1_25, V.Undef, w_1175)), "\" height=\"", ToStr(Call(f1_25, V.Undef, h_1176)), "\" fill=\"url(#", ToStr(p_1174), "b)\"/>")).S(string.Concat("<circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_1175) * 0.68))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_1176) * 0.3))))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_1175) * 0.3))))), "\" fill=\"url(#", ToStr(p_1174), "g)\">", ToStr(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.6")), ((V)(4D)), ((V)(0D)), Call(SPL_24, V.Undef, ((V)(2D))))), "</circle><circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_1175) * 0.68))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_1176) * 0.3))))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_1175) * 0.12))))), "\" fill=\"#fff1c8\"/>")).V(InvokeC(Call(rep_27, V.Undef, ((V)(2D)), Fn((V _arrowThis1203, int _argc1196, V i_1202, V _a1199, V _a1200, V _a1201, V[] _rest1197) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_1175) * (0.28 + (ToNum(i_1202) * 0.12))))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_1176) * (0.4 + (ToNum(i_1202) * 0.06))))))), "\" r=\"1\" fill=\"none\" stroke=\"#8fd4ff\" stroke-width=\"0.4\"><animate attributeName=\"r\" values=\"0.5;", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_1175) * 0.3))))), "\" dur=\"4s\" begin=\"", NumStr(((-ToNum(i_1202)) * 2D)), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.8;0\" dur=\"4s\" begin=\"", NumStr(((-ToNum(i_1202)) * 2D)), "s\" repeatCount=\"indefinite\"/></circle>")));
}, 1, "", true)), "join", ref _mc1204[55], ((V)("")))).V(Call(wave_1179, V.Undef, ((V)((ToNum(h_1176) * 0.6))), ((V)(1.6)), ((V)("#2a5aa8")), ((V)(0.75)), ((V)(7D)))).V(Call(wave_1179, V.Undef, ((V)((ToNum(h_1176) * 0.7))), ((V)(2D)), ((V)("#3f86d8")), ((V)(0.8)), ((V)(5D)), ((V)(1D)))).V(Call(wave_1179, V.Undef, ((V)((ToNum(h_1176) * 0.82))), ((V)(2.4)), ((V)("#8fd4ff")), ((V)(0.9)), ((V)(3.6)))).V(Call(T_41, V.Undef, ((V)((ToNum(w_1175) / 2D))), ((V)((ToNum(h_1176) * 0.12))), ((V)((ToNum(w_1175) * 0.12))), ((V)("#ffe9a8")), ((V)("INK TIDE")), ((V)("letter-spacing=\"0.4\"")))).End()));
return default;
}, 3, "", true);
aSq_67 = Fn((V _arrowThis1214, int _argc1205, V p_1211, V w_1212, V h_1213, V _a1210, V[] _rest1206) => {
MC[] _mc1228 = _mc;
double k_1215 = 0;
double cx_1216 = 0;
double by_1217 = 0;
k_1215 = (ToNum(w_1212) / 34D);
cx_1216 = (ToNum(w_1212) / 2D);
by_1217 = (ToNum(h_1213) * 0.8);
return ((V)(JsStrBuf.Begin().S(string.Concat("<defs><radialGradient id=\"", ToStr(p_1211), "b\" cx=\"50%\" cy=\"55%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffb3d6\"/><stop offset=\"1\" stop-color=\"#c2408a\"/></radialGradient><radialGradient id=\"", ToStr(p_1211), "c\" cx=\"36%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#c8a8ff\"/><stop offset=\"0.6\" stop-color=\"#8a5cff\"/><stop offset=\"1\" stop-color=\"#5a2fc8\"/></radialGradient></defs><rect width=\"", ToStr(Call(f1_25, V.Undef, w_1212)), "\" height=\"", ToStr(Call(f1_25, V.Undef, h_1213)), "\" fill=\"url(#", ToStr(p_1211), "b)\"/>")).S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_25, V.Undef, ((V)(cx_1216)))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_1213) * 0.56))))), ")\"><g>", ToStr(Call(at_23, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(24D)))), ToStr(InvokeC(Call(rep_27, V.Undef, ((V)(12D)), Fn((V _arrowThis1225, int _argc1218, V i_1224, V _a1221, V _a1222, V _a1223, V[] _rest1219) => {
double a_1226 = 0;
double b_1227 = 0;
a_1226 = ((ToNum(i_1224) * PI_13) / 6D);
b_1227 = (a_1226 + (PI_13 / 12D));
return ((V)(string.Concat("<path d=\"M0 0L", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_1213) * FdLibm.Cos(a_1226)))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_1213) * FdLibm.Sin(a_1226)))))), "L", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_1213) * FdLibm.Cos(b_1227)))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_1213) * FdLibm.Sin(b_1227)))))), "Z\" fill=\"#ffffff\" opacity=\"0.13\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1228[56], ((V)("")))), "</g></g>")).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_25, V.Undef, ((V)(cx_1216)))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((by_1217 + 0.6))))), "\" rx=\"", ToStr(Call(f1_25, V.Undef, ((V)((9D * k_1215))))), "\" ry=\"", ToStr(Call(f1_25, V.Undef, ((V)((1.6 * k_1215))))), "\" fill=\"#5a1a4a\" opacity=\"0.35\"><animate attributeName=\"rx\" values=\"", ToStr(Call(f1_25, V.Undef, ((V)((9D * k_1215))))), ";", ToStr(Call(f1_25, V.Undef, ((V)((6D * k_1215))))), ";", ToStr(Call(f1_25, V.Undef, ((V)((9D * k_1215))))), "\" dur=\"1.1s\" repeatCount=\"indefinite\"", ToStr(Call(SPL_24, V.Undef, ((V)(2D)))), "/></ellipse>")).S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_25, V.Undef, ((V)(cx_1216)))), " ", ToStr(Call(f1_25, V.Undef, ((V)(by_1217)))), ")\"><g>", ToStr(Call(at_23, V.Undef, ((V)("translate")), ((V)("0 0;0 -6;0 0")), ((V)(1.1)), ((V)(0D)), Call(SPL_24, V.Undef, ((V)(2D))))), "<g>", ToStr(Call(at_23, V.Undef, ((V)("scale")), ((V)("1.12 0.88;0.95 1.06;1.12 0.88")), ((V)(1.1)), ((V)(0D)), Call(SPL_24, V.Undef, ((V)(2D))))), "<g transform=\"scale(", ToStr(Call(n4_26, V.Undef, ((V)(k_1215)))), ")\">")).S(string.Concat("<path d=\"M-9 0C-9.5 -8 -5.5 -13 0 -13C5.5 -13 9.5 -8 9 0Z\" fill=\"url(#", ToStr(p_1211), "c)\"/><ellipse cx=\"-3.6\" cy=\"-9.6\" rx=\"2.4\" ry=\"1.4\" fill=\"#ffffff\" opacity=\"0.45\"/><ellipse cx=\"-5\" cy=\"-4\" rx=\"1.4\" ry=\"0.8\" fill=\"#ff8ac8\" opacity=\"0.7\"/><ellipse cx=\"5\" cy=\"-4\" rx=\"1.4\" ry=\"0.8\" fill=\"#ff8ac8\" opacity=\"0.7\"/>")).S(string.Concat("<g transform=\"translate(0 -7)\"><g><animateTransform attributeName=\"transform\" type=\"scale\" values=\"1 1;1 1;1 0.1;1 1\" keyTimes=\"0;0.9;0.95;1\" dur=\"3.2s\" repeatCount=\"indefinite\"/><circle cx=\"-3\" r=\"1.7\" fill=\"#ffffff\"/><circle cx=\"3\" r=\"1.7\" fill=\"#ffffff\"/><circle cx=\"-2.7\" cy=\"0.3\" r=\"0.95\" fill=\"#2a1450\"/><circle cx=\"3.3\" cy=\"0.3\" r=\"0.95\" fill=\"#2a1450\"/></g></g>", "")).S(string.Concat("<path d=\"M-2 -3.4Q0 -1.4 2 -3.4\" stroke=\"#2a1450\" stroke-width=\"0.6\" fill=\"none\" stroke-linecap=\"round\"/></g></g></g></g>", "")).S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_1212) / 2D))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(h_1213) * 0.15))))), ")\"><g>", ToStr(Call(at_23, V.Undef, ((V)("scale")), ((V)("1;1.08;1")), ((V)(1.1)), ((V)(0D)), Call(SPL_24, V.Undef, ((V)(2D))))), ToStr(Call(T_41, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((ToNum(w_1212) * 0.17))), ((V)("#ffffff")), ((V)("SQUISH!")), ((V)(string.Concat("stroke=\"#6a2fc8\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(w_1212) * 0.02))))), "\" paint-order=\"stroke\""))))), "</g></g>")).End()));
return default;
}, 3, "", true);
SetC(N_12, "holo12", Fn((V _arrowThis1236, int _argc1229, V S_1235, V _a1232, V _a1233, V _a1234, V[] _rest1230) => {
IC[] _ic1275 = _ic;
V FS_1237 = default;
double FD_1238 = 0;
double FB_1239 = 0;
V D_1240 = default;
FS_1237 = Arr(Lit(ref _sh[47], _ln[47], ((V)((-44D))), ((V)(34D)), ((V)(48D)), ((V)(6D)), aNeb_65, ((V)("#3fd0ff"))), Lit(ref _sh[48], _ln[48], ((V)(0D)), ((V)(38D)), ((V)(56D)), ((V)(2D)), aInk_66, ((V)("#7f8cff"))), Lit(ref _sh[49], _ln[49], ((V)(44D)), ((V)(34D)), ((V)(48D)), ((V)(6D)), aSq_67, ((V)("#ff5fb4"))));
FD_1238 = 1.6;
FB_1239 = 1.4;
D_1240 = Lit(ref _sh[50], _ln[50], ((V)(132D)), ((V)(6D)), ((V)("wall")), ((V)(44D)), Fn((V _arrowThis1247, int _argc1241, V _a1243, V _a1244, V _a1245, V _a1246, V[] _rest1242) => {
return Arr();
}, 0, "build", true));
SetC(D_1240, "fx", Fn((V _arrowThis1255, int _argc1248, V ctx_1254, V _a1251, V _a1252, V _a1253, V[] _rest1249) => {
MC[] _mc1274 = _mc;
V C_1256 = default;
JsStrBuf s_1257 = null;
C_1256 = Call(cam_15, V.Undef, ctx_1254);
s_1257 = new JsStrBuf("");
InvokeC(FS_1237, "forEach", ref _mc1274[58], Fn((V _arrowThis1266, int _argc1258, V F_1264, V i_1265, V _a1262, V _a1263, V[] _rest1259) => {
MC[] _mc1273 = _mc;
IC[] _ic1272 = _ic;
double x0_1267 = 0;
V yt_1268 = default;
double ow_1269 = 0;
double oh_1270 = 0;
V p_1271 = default;
x0_1267 = (ToNum(GetC(F_1264, "x", ref _ic1272[87])) - (ToNum(GetC(F_1264, "w", ref _ic1272[88])) / 2D));
yt_1268 = Add(GetC(F_1264, "y", ref _ic1272[89]), GetC(F_1264, "h", ref _ic1272[90]));
ow_1269 = (ToNum(GetC(F_1264, "w", ref _ic1272[91])) - (2D * FB_1239));
oh_1270 = (ToNum(GetC(F_1264, "h", ref _ic1272[92])) - (2D * FB_1239));
p_1271 = ((V)(JsStrBuf.Begin().S("hg").V(i_1265).End()));
s_1257.V(Call(WD_38, V.Undef, C_1256, ((V)((x0_1267 - 4D))), Add(yt_1268, ((V)(4D))), ((V)(0.05)), ((V)(string.Concat("<rect width=\"", ToStr(Add(GetC(F_1264, "w", ref _ic1272[93]), ((V)(8D)))), "\" height=\"", ToStr(Add(GetC(F_1264, "h", ref _ic1272[94]), ((V)(8D)))), "\" rx=\"5\" fill=\"", ToStr(GetC(F_1264, "c", ref _ic1272[95])), "\" opacity=\"0.5\" filter=\"url(#m11b4)\">", ToStr(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.35;0.6;0.35")), ((V)((3D + (ToNum(i_1265) * 0.6)))), ((V)(0D)), Call(SPL_24, V.Undef, ((V)(2D))))), "</rect>")))));
s_1257.V(Call(wsh_39, V.Undef, C_1256, ((V)(x0_1267)), yt_1268, GetC(F_1264, "w", ref _ic1272[96]), GetC(F_1264, "h", ref _ic1272[97]), Lit(ref _sh[51], _ln[51], ((V)(1.2)), ((V)(2D)), ((V)(0.4)))));
s_1257.V(Call(WD_38, V.Undef, C_1256, ((V)((x0_1267 + FB_1239))), ((V)((ToNum(yt_1268) - FB_1239))), ((V)(0.7)), ((V)(string.Concat(string.Concat("<clipPath id=\"", ToStr(p_1271), "c\"><rect width=\"", ToStr(Call(f1_25, V.Undef, ((V)(ow_1269)))), "\" height=\"", ToStr(Call(f1_25, V.Undef, ((V)(oh_1270)))), "\"/></clipPath><g clip-path=\"url(#", ToStr(p_1271), "c)\">", ToStr(InvokeC(F_1264, "a", ref _mc1273[57], p_1271, ((V)(ow_1269)), ((V)(oh_1270)))), "<rect width=\"", ToStr(Call(f1_25, V.Undef, ((V)(ow_1269)))), "\" height=\"", ToStr(Call(f1_25, V.Undef, ((V)(oh_1270)))), "\" fill=\"url(#m12scan)\"/><rect x=\"", ToStr(Call(f1_25, V.Undef, ((V)(((-ow_1269) * 0.6))))), "\" width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ow_1269 * 0.45))))), "\" height=\"", ToStr(Call(f1_25, V.Undef, ((V)(oh_1270)))), "\" fill=\"url(#m12sh)\" transform=\"skewX(-18)\">", ToStr(Call(at_23, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;0 0;", ToStr(Call(f1_25, V.Undef, ((V)((ow_1269 * 2.4))))), " 0"))), ((V)(5.5)), ((V)(((-ToNum(i_1265)) * 1.7))), ((V)(" keyTimes=\"0;0.55;1\" additive=\"sum\"")))), "</rect></g>"), string.Concat("<rect x=\"0.25\" y=\"0.25\" width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ow_1269 - 0.5))))), "\" height=\"", ToStr(Call(f1_25, V.Undef, ((V)((oh_1270 - 0.5))))), "\" fill=\"none\" stroke=\"", ToStr(GetC(F_1264, "c", ref _ic1272[98])), "\" stroke-width=\"0.5\" opacity=\"0.8\">", ToStr(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.5;0.95;0.5")), ((V)((2.4 + (ToNum(i_1265) * 0.4)))))), "</rect>")))), ((V)(ow_1269)), ((V)(oh_1270))));
s_1257.V(Call(innerW_40, V.Undef, C_1256, ((V)((x0_1267 + FB_1239))), ((V)((ToNum(Add(((V)(x0_1267)), GetC(F_1264, "w", ref _ic1272[99]))) - FB_1239))), Add(GetC(F_1264, "y", ref _ic1272[100]), ((V)(FB_1239))), ((V)((ToNum(yt_1268) - FB_1239))), ((V)(0.7)), ((V)(FD_1238)), ((V)("#16171c")), ((V)(0.9))));
s_1257.V(Call(box3_33, V.Undef, C_1256, Lit(ref _sh[53], _ln[53], Arr(GetC(F_1264, "x", ref _ic1272[101]), GetC(F_1264, "y", ref _ic1272[102]), ((V)((FD_1238 / 2D)))), GetC(F_1264, "w", ref _ic1272[103]), GetC(F_1264, "h", ref _ic1272[104]), ((V)(FD_1238)), ((V)(0.3)), ((V)("#101116")), ((V)(0.9)), Lit(ref _sh[52], _ln[52], Arr(((V)(FB_1239)), ((V)(FB_1239)), ((V)(FB_1239)), ((V)(FB_1239)))), ((V)("#020203")), ((V)(0.3)), ((V)(0.4)))));
s_1257.V(Call(pane_36, V.Undef, C_1256, Arr(((V)((x0_1267 + FB_1239))), ((V)((ToNum(yt_1268) - FB_1239))), ((V)((FD_1238 - 0.3)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))), ((V)(ow_1269)), ((V)(oh_1270)), Lit(ref _sh[54], _ln[54], ((V)(0.02)), ((V)(0.7)), ((V)(0.2)))));
return default;
}, 2, "", true));
return Lit(ref _sh[55], _ln[55], DEF12_37, ((V)(s_1257.Str)), InvokeC(C_1256, "bb", ref _mc1274[59], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1275[105]);
return D_1240;
return default;
}, 1, "", true), ref _ic248[106]);
SetC(N_12, "lant12", Fn((V _arrowThis1283, int _argc1276, V S_1282, V _a1279, V _a1280, V _a1281, V[] _rest1277) => {
IC[] _ic1392 = _ic;
V COL_1284 = default;
double HX_1285 = 0;
double HY_1286 = 0;
double SAG_1287 = 0;
V XS_1288 = default;
V D_1289 = default;
COL_1284 = Arr(((V)("#fff0cc")), ((V)("#ffb8cb")), ((V)("#c4f2d8")), ((V)("#c4e2ff")), ((V)("#dccbff")), ((V)("#ffd3aa")), ((V)("#fff2a6")));
HX_1285 = 76D;
HY_1286 = 100D;
SAG_1287 = 17D;
XS_1288 = Arr(((V)((-57D))), ((V)((-38D))), ((V)((-19D))), ((V)(0D)), ((V)(19D)), ((V)(38D)), ((V)(57D)));
D_1289 = Lit(ref _sh[56], _ln[56], ((V)(160D)), ((V)(16D)), ((V)("wall")), ((V)(24D)), Fn((V _arrowThis1296, int _argc1290, V _a1292, V _a1293, V _a1294, V _a1295, V[] _rest1291) => {
return Arr();
}, 0, "build", true));
SetC(D_1289, "fx", Fn((V _arrowThis1304, int _argc1297, V ctx_1303, V _a1300, V _a1301, V _a1302, V[] _rest1298) => {
MC[] _mc1337 = _mc;
IC[] _ic1359 = _ic;
V C_1305 = default;
V cy_1306 = default;
V cz_1307 = default;
V defs_1308 = default;
JsStrBuf s_1309 = null;
V cp_1310 = default;
V cd_1311 = default;
C_1305 = Call(cam_15, V.Undef, ctx_1303);
cy_1306 = Fn((V _arrowThis1319, int _argc1312, V x_1318, V _a1315, V _a1316, V _a1317, V[] _rest1313) => {
return ((V)((HY_1286 - (SAG_1287 * (1D - Pow((ToNum(x_1318) / HX_1285), 2D))))));
}, 1, "", true);
cz_1307 = Fn((V _arrowThis1327, int _argc1320, V x_1326, V _a1323, V _a1324, V _a1325, V[] _rest1321) => {
return ((V)((1.4 + (3.4 * (1D - Pow((ToNum(x_1326) / HX_1285), 2D))))));
}, 1, "", true);
defs_1308 = InvokeC(InvokeC(COL_1284, "map", ref _mc1337[60], Fn((V _arrowThis1336, int _argc1328, V c_1334, V i_1335, V _a1332, V _a1333, V[] _rest1329) => {
return ((V)(string.Concat("<radialGradient id=\"ln", ToStr(i_1335), "\" cx=\"44%\" cy=\"40%\" r=\"62%\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.3\" stop-color=\"", ToStr(Call(shade_11, V.Undef, c_1334, ((V)(1.06)))), "\"/><stop offset=\"0.8\" stop-color=\"", ToStr(c_1334), "\"/><stop offset=\"1\" stop-color=\"", ToStr(Call(shade_11, V.Undef, c_1334, ((V)(0.7)))), "\"/></radialGradient><radialGradient id=\"lw", ToStr(i_1335), "\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"", ToStr(c_1334), "\" stop-opacity=\"0.75\"/><stop offset=\"0.45\" stop-color=\"", ToStr(c_1334), "\" stop-opacity=\"0.22\"/><stop offset=\"1\" stop-color=\"", ToStr(c_1334), "\" stop-opacity=\"0\"/></radialGradient>")));
}, 2, "", true)), "join", ref _mc1337[61], ((V)("")));
s_1309 = new JsStrBuf(string.Concat("<defs>", ToStr(defs_1308), "</defs>"));
InvokeC(XS_1288, "forEach", ref _mc1337[62], Fn((V _arrowThis1346, int _argc1338, V x_1344, V i_1345, V _a1342, V _a1343, V[] _rest1339) => {
double r_1347 = 0;
double ly_1348 = 0;
r_1347 = (NumTruthy((ToNum(i_1345) % 2D)) ? 6D : 7D);
ly_1348 = ((ToNum(Call(cy_1306, V.Undef, x_1344)) - 2.6) - r_1347);
s_1309.V(Call(WD_38, V.Undef, C_1305, ((V)((ToNum(x_1344) - 18D))), ((V)((ly_1348 + 18D))), ((V)(0.05)), ((V)(string.Concat("<circle cx=\"18\" cy=\"18\" r=\"18\" fill=\"url(#lw", ToStr(i_1345), ")\">", ToStr(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.8;1;0.85;1;0.8")), ((V)((3D + (ToNum(i_1345) * 0.37)))))), "</circle>"))), ((V)(36D)), ((V)(36D))));
return default;
}, 2, "", true));
cp_1310 = Call(rep_27, V.Undef, ((V)(41D)), Fn((V _arrowThis1356, int _argc1349, V j_1355, V _a1352, V _a1353, V _a1354, V[] _rest1350) => {
MC[] _mc1358 = _mc;
double x_1357 = 0;
x_1357 = ((-HX_1285) + (((ToNum(j_1355) * 2D) * HX_1285) / 40D));
return InvokeC(C_1305, "p", ref _mc1358[63], ((V)(x_1357)), Call(cy_1306, V.Undef, ((V)(x_1357))), Call(cz_1307, V.Undef, ((V)(x_1357))));
return default;
}, 1, "", true));
cd_1311 = Call(ln_44, V.Undef, cp_1310);
s_1309.S(string.Concat("<path d=\"", ToStr(cd_1311), "\" stroke=\"#000000\" stroke-opacity=\"0.2\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetC(C_1305, "k", ref _ic1359[107])) * 0.9))))), "\" fill=\"none\" transform=\"translate(", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetC(C_1305, "k", ref _ic1359[108])) * 0.8))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetC(C_1305, "k", ref _ic1359[109])) * 1.8))))), ")\" filter=\"url(#m12b1)\"/><path d=\"", ToStr(cd_1311), "\" stroke=\"#2c2622\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetC(C_1305, "k", ref _ic1359[110])) * 0.55))))), "\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(cd_1311), "\" stroke=\"#8a7a6a\" stroke-opacity=\"0.5\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetC(C_1305, "k", ref _ic1359[111])) * 0.18))))), "\" fill=\"none\" transform=\"translate(0 ", ToStr(Call(f1_25, V.Undef, ((V)(((-ToNum(GetC(C_1305, "k", ref _ic1359[112]))) * 0.15))))), ")\"/>"));
InvokeC(Arr(((V)((-HX_1285))), ((V)(HX_1285))), "forEach", ref _mc1337[64], Fn((V _arrowThis1367, int _argc1360, V x_1366, V _a1363, V _a1364, V _a1365, V[] _rest1361) => {
return ((V)(s_1309.V(Add(Call(cyl3_34, V.Undef, C_1305, Arr(x_1366, ((V)(HY_1286)), ((V)(0D))), Arr(x_1366, ((V)(HY_1286)), ((V)(1.8))), ((V)(0.55)), ((V)("#c9ccd0")), Lit(ref _sh[57], _ln[57], ((V)("chrome")), ((V)(0.2)))), Call(sph_35, V.Undef, C_1305, Arr(x_1366, ((V)(HY_1286)), ((V)(1.9))), ((V)(0.8)), ((V)("#d9dce0"))))).Str));
}, 1, "", true));
InvokeC(XS_1288, "forEach", ref _mc1337[67], Fn((V _arrowThis1376, int _argc1368, V x_1374, V i_1375, V _a1372, V _a1373, V[] _rest1369) => {
MC[] _mc1386 = _mc;
IC[] _ic1387 = _ic;
double r_1377 = 0;
V c_1378 = default;
V q0_1379 = default;
V ctr_1380 = default;
double R_1381 = 0;
double ry_1382 = 0;
double wy_1383 = 0;
double a_1384 = 0;
JsStrBuf L_1385 = null;
r_1377 = (NumTruthy((ToNum(i_1375) % 2D)) ? 6D : 7D);
c_1378 = GetK(COL_1284, i_1375);
q0_1379 = InvokeC(C_1305, "p", ref _mc1386[65], x_1374, Call(cy_1306, V.Undef, x_1374), Call(cz_1307, V.Undef, x_1374));
ctr_1380 = InvokeC(C_1305, "p", ref _mc1386[66], x_1374, ((V)(((ToNum(Call(cy_1306, V.Undef, x_1374)) - 2.6) - (r_1377 * 0.92)))), Add(Call(cz_1307, V.Undef, x_1374), ((V)(0.6))));
R_1381 = (r_1377 * ToNum(GetC(C_1305, "k", ref _ic1387[113])));
ry_1382 = (R_1381 * 0.92);
wy_1383 = (ToNum(GetI(ctr_1380, 1)) - ry_1382);
a_1384 = (3D + (ToNum(i_1375) % 3D));
L_1385 = JsStrBuf.Local(string.Concat(string.Concat("<path d=\"M", ToStr(Call(P2_28, V.Undef, q0_1379)), "L", ToStr(Call(f1_25, V.Undef, GetI(ctr_1380, 0))), " ", ToStr(Call(f1_25, V.Undef, ((V)(wy_1383)))), "\" stroke=\"#3a332c\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetC(C_1305, "k", ref _ic1387[114])) * 0.22))))), "\"/><ellipse cx=\"", ToStr(Call(f1_25, V.Undef, GetI(ctr_1380, 0))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, GetI(ctr_1380, 1))), "\" rx=\"", ToStr(Call(f1_25, V.Undef, ((V)(R_1381)))), "\" ry=\"", ToStr(Call(f1_25, V.Undef, ((V)(ry_1382)))), "\" fill=\"url(#ln", ToStr(i_1375), ")\"/>"), string.Concat("<ellipse cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetI(ctr_1380, 0)) - (R_1381 * 0.08)))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetI(ctr_1380, 1)) - (ry_1382 * 0.06)))))), "\" rx=\"", ToStr(Call(f1_25, V.Undef, ((V)((R_1381 * 0.42))))), "\" ry=\"", ToStr(Call(f1_25, V.Undef, ((V)((ry_1382 * 0.42))))), "\" fill=\"#ffffff\" opacity=\"0.35\">", ToStr(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.22;0.45;0.3;0.42;0.22")), ((V)((2.2 + (ToNum(i_1375) * 0.3)))))), "</ellipse>")));
{
double k_1388 = 0;
k_1388 = (-2D);
while (true) {
if (!((k_1388 <= 2D))) break;
V yy_1390 = default;
double hw_1391 = 0;
yy_1390 = Add(GetI(ctr_1380, 1), ((V)(((k_1388 * ry_1382) * 0.34))));
hw_1391 = (R_1381 * System.Math.Sqrt(Max(0D, (1D - Pow((k_1388 * 0.34), 2D)))));
L_1385.S(string.Concat("<path d=\"M", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetI(ctr_1380, 0)) - hw_1391))))), " ", ToStr(Call(f1_25, V.Undef, yy_1390)), "Q", ToStr(Call(f1_25, V.Undef, GetI(ctr_1380, 0))), " ", ToStr(Call(f1_25, V.Undef, Add(yy_1390, ((V)((R_1381 * 0.12)))))), " ", ToStr(Call(f1_25, V.Undef, Add(GetI(ctr_1380, 0), ((V)(hw_1391))))), " ", ToStr(Call(f1_25, V.Undef, yy_1390)), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_11, V.Undef, c_1378, ((V)(0.6)))), "\" stroke-opacity=\"0.42\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetC(C_1305, "k", ref _ic1387[115])) * 0.16))))), "\"/>"));
k_1388++;
}
}
L_1385.S(string.Concat("<path d=\"M", ToStr(Call(f1_25, V.Undef, GetI(ctr_1380, 0))), " ", ToStr(Call(f1_25, V.Undef, ((V)(wy_1383)))), "Q", ToStr(Call(f1_25, V.Undef, Add(GetI(ctr_1380, 0), ((V)((R_1381 * 0.1)))))), " ", ToStr(Call(f1_25, V.Undef, GetI(ctr_1380, 1))), " ", ToStr(Call(f1_25, V.Undef, GetI(ctr_1380, 0))), " ", ToStr(Call(f1_25, V.Undef, Add(GetI(ctr_1380, 1), ((V)(ry_1382))))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_11, V.Undef, c_1378, ((V)(0.6)))), "\" stroke-opacity=\"0.2\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetC(C_1305, "k", ref _ic1387[116])) * 0.14))))), "\"/><ellipse cx=\"", ToStr(Call(f1_25, V.Undef, GetI(ctr_1380, 0))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, GetI(ctr_1380, 1))), "\" rx=\"", ToStr(Call(f1_25, V.Undef, ((V)(R_1381)))), "\" ry=\"", ToStr(Call(f1_25, V.Undef, ((V)(ry_1382)))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_11, V.Undef, c_1378, ((V)(0.4)))), "\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetC(C_1305, "k", ref _ic1387[117])) * 0.45))))), "\"/>")).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_25, V.Undef, GetI(ctr_1380, 0))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((wy_1383 + (R_1381 * 0.04)))))), "\" rx=\"", ToStr(Call(f1_25, V.Undef, ((V)((R_1381 * 0.34))))), "\" ry=\"", ToStr(Call(f1_25, V.Undef, ((V)((R_1381 * 0.12))))), "\" fill=\"#2a2420\"/><ellipse cx=\"", ToStr(Call(f1_25, V.Undef, GetI(ctr_1380, 0))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(Add(GetI(ctr_1380, 1), ((V)(ry_1382)))) - (R_1381 * 0.04)))))), "\" rx=\"", ToStr(Call(f1_25, V.Undef, ((V)((R_1381 * 0.3))))), "\" ry=\"", ToStr(Call(f1_25, V.Undef, ((V)((R_1381 * 0.11))))), "\" fill=\"#2a2420\"/><path d=\"M", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetI(ctr_1380, 0)) - (R_1381 * 0.25)))))), " ", ToStr(Call(f1_25, V.Undef, ((V)(wy_1383)))), "H", ToStr(Call(f1_25, V.Undef, Add(GetI(ctr_1380, 0), ((V)((R_1381 * 0.1)))))), "\" stroke=\"#7a6a5a\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetC(C_1305, "k", ref _ic1387[118])) * 0.15))))), "\"/>"));
s_1309.S(string.Concat("<g><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"", NumStr((-a_1384)), " ", ToStr(Call(P2_28, V.Undef, q0_1379)), ";", NumStr(a_1384), " ", ToStr(Call(P2_28, V.Undef, q0_1379)), ";", NumStr((-a_1384)), " ", ToStr(Call(P2_28, V.Undef, q0_1379)), "\" dur=\"", ToStr(Call(n4_26, V.Undef, ((V)((3.2 + (ToNum(i_1375) * 0.41)))))), "s\" begin=\"", ToStr(Call(n4_26, V.Undef, ((V)(((-ToNum(i_1375)) * 0.7))))), "s\" repeatCount=\"indefinite\"", ToStr(Call(SPL_24, V.Undef, ((V)(2D)))), "/>", L_1385.Str, "</g>"));
return default;
}, 2, "", true));
Call(ext_32, V.Undef, C_1305, Arr(Arr(((V)(((-HX_1285) - 2D))), ((V)((HY_1286 + 3D))), ((V)(0D))), Arr(((V)((HX_1285 + 2D))), ((V)((ToNum(Call(cy_1306, V.Undef, ((V)(0D)))) - 20D))), ((V)(0D)))));
return Lit(ref _sh[58], _ln[58], DEF12_37, ((V)(s_1309.Str)), InvokeC(C_1305, "bb", ref _mc1337[68], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1392[119]);
return D_1289;
return default;
}, 1, "", true), ref _ic248[120]);
GL_68 = Lit(ref _sh[59], _ln[59], Arr(((V)(0.62)), ((V)("M0 1L0 0L1 1L1 0"))), Arr(((V)(0.7)), ((V)("M0.5 0C0.1 0 0 0.3 0 0.5C0 0.7 0.1 1 0.5 1C0.9 1 1 0.7 1 0.5C1 0.3 0.9 0 0.5 0Z"))), Arr(((V)(0.9)), ((V)("M0 0L0.25 1L0.5 0.35L0.75 1L1 0"))), Arr(((V)(0.55)), ((V)("M0.95 0.15C0.8 0 0.2 -0.02 0.08 0.2C-0.02 0.42 0.3 0.48 0.5 0.52C0.75 0.57 1.02 0.62 0.94 0.82C0.85 1.04 0.2 1.02 0.04 0.85"))), Arr(((V)(0.6)), ((V)("M0 0L0 1M1 0L1 1M0 0.5L1 0.5"))), Arr(((V)(0D)), ((V)("M0 0L0 1"))), Arr(((V)(0.68)), ((V)("M0.95 0.18C0.85 0.04 0.7 0 0.5 0C0.15 0 0 0.25 0 0.5C0 0.78 0.18 1 0.5 1C0.8 1 1 0.82 1 0.55L0.55 0.55"))));
GS_69 = Fn((V _arrowThis1404, int _argc1393, V d_1399, V x0_1400, V y0_1401, V w_1402, V[] _rest1394) => {
MC[] _mc1415 = _mc;
V h_1403 = default;
h_1403 = (_argc1393 > 4 ? _rest1394[0] : V.Undef);
return InvokeC(d_1399, "replace", ref _mc1415[69], NewRegExp(RX0, "(-?\\d*\\.?\\d+) (-?\\d*\\.?\\d+)", "g"), Fn((V _arrowThis1414, int _argc1405, V m_1411, V a_1412, V b_1413, V _a1410, V[] _rest1406) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_25, V.Undef, Add(x0_1400, ((V)((ToNum(a_1412) * ToNum(w_1402))))))).S(" ").V(Call(f1_25, V.Undef, Add(y0_1401, ((V)((ToNum(b_1413) * ToNum(h_1403))))))).End()));
}, 3, "", true));
}, 5, "", true);
word_70 = Fn((V _arrowThis1427, int _argc1416, V str_1422, V cx_1423, V y_1424, V hg_1425, V[] _rest1417) => {
MC[] _mc1440 = _mc;
V ws_1428 = default;
V tw_1429 = default;
V x_1430 = default;
JsStrBuf d_1431 = null;
V gap_1426 = default;
gap_1426 = (_argc1416 > 4 ? _rest1417[0] : V.Undef);
ws_1428 = InvokeC(InvokeC(str_1422, "split", ref _mc1440[70], ((V)(""))), "map", ref _mc1440[71], Fn((V _arrowThis1439, int _argc1432, V ch_1438, V _a1435, V _a1436, V _a1437, V[] _rest1433) => {
return ((V)((ToNum(GetI(GetK(GL_68, ch_1438), 0)) * ToNum(hg_1425))));
}, 1, "", true));
tw_1429 = Add(InvokeC(ws_1428, "reduce", ref _mc1440[72], Fn((V _arrowThis1449, int _argc1441, V a_1447, V b_1448, V _a1445, V _a1446, V[] _rest1442) => {
return Add(a_1447, b_1448);
}, 2, "", true), ((V)(0D))), ((V)((ToNum(gap_1426) * (ToNum(GetLen(str_1422)) - 1D)))));
x_1430 = ((V)((ToNum(cx_1423) - (ToNum(tw_1429) / 2D))));
d_1431 = new JsStrBuf("");
InvokeC(InvokeC(str_1422, "split", ref _mc1440[73], ((V)(""))), "forEach", ref _mc1440[74], Fn((V _arrowThis1458, int _argc1450, V ch_1456, V i_1457, V _a1454, V _a1455, V[] _rest1451) => {
d_1431.V(Call(GS_69, V.Undef, GetI(GetK(GL_68, ch_1456), 1), x_1430, y_1424, GetK(ws_1428, i_1457), hg_1425));
x_1430 = Add(x_1430, Add(GetK(ws_1428, i_1457), gap_1426));
return default;
}, 2, "", true));
return ((V)(d_1431.Str));
return default;
}, 5, "", true);
tube_71 = Fn((V _arrowThis1468, int _argc1459, V d_1465, V col_1466, V ex_1467, V _a1464, V[] _rest1460) => {
return ((V)(string.Concat("<g fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\">", ToStr((ex_1467 is var _t1469 && Truthy(_t1469) ? _t1469 : ((V)("")))), "<path d=\"", ToStr(d_1465), "\" stroke=\"", ToStr(col_1466), "\" stroke-width=\"4.6\" opacity=\"0.35\" filter=\"url(#m12b2)\"/><path d=\"", ToStr(d_1465), "\" stroke=\"", ToStr(col_1466), "\" stroke-width=\"2.2\"/><path d=\"", ToStr(d_1465), "\" stroke=\"#ffffff\" stroke-width=\"0.7\" opacity=\"0.8\"/></g>")));
}, 3, "", true);
SetC(N_12, "neon12", Fn((V _arrowThis1477, int _argc1470, V S_1476, V _a1473, V _a1474, V _a1475, V[] _rest1471) => {
IC[] _ic1535 = _ic;
double W_1478 = 0;
double Hh_1479 = 0;
V D_1480 = default;
W_1478 = 118D;
Hh_1479 = 62D;
D_1480 = Lit(ref _sh[60], _ln[60], ((V)(124D)), ((V)(10D)), ((V)("wall")), ((V)(50D)), Fn((V _arrowThis1487, int _argc1481, V _a1483, V _a1484, V _a1485, V _a1486, V[] _rest1482) => {
return Arr();
}, 0, "build", true));
SetC(D_1480, "fx", Fn((V _arrowThis1495, int _argc1488, V ctx_1494, V _a1491, V _a1492, V _a1493, V[] _rest1489) => {
MC[] _mc1522 = _mc;
V C_1496 = default;
V bd_1497 = default;
V nw_1498 = default;
V sw_1499 = default;
V FLK_1500 = default;
V chev_1501 = default;
V tubes_1502 = default;
V s_1503 = default;
C_1496 = Call(cam_15, V.Undef, ctx_1494);
bd_1497 = ((V)("M10 4.5H108Q113.5 4.5 113.5 10V52Q113.5 57.5 108 57.5H10Q4.5 57.5 4.5 52V10Q4.5 4.5 10 4.5Z"));
nw_1498 = Call(word_70, V.Undef, ((V)("NOW")), ((V)(59D)), ((V)(9D)), ((V)(20D)), ((V)(4D)));
sw_1499 = Call(word_70, V.Undef, ((V)("SHOWING")), ((V)(59D)), ((V)(36D)), ((V)(12D)), ((V)(3D)));
FLK_1500 = Call(an_22, V.Undef, ((V)("opacity")), ((V)("1;1;0.25;1;0.4;1;1")), ((V)(6D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.8;0.81;0.83;0.84;0.86;1\"")));
chev_1501 = Fn((V _arrowThis1513, int _argc1504, V x_1510, V dir_1511, V i_1512, V _a1509, V[] _rest1505) => {
return ((V)(string.Concat("<g opacity=\"0.2\">", ToStr(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.15;1;0.15")), ((V)(1.2)), ((V)((-(ToNum((GtN(dir_1511, 0D) ? i_1512 : ((V)((2D - ToNum(i_1512)))))) * 0.4)))))), ToStr(Call(tube_71, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_25, V.Undef, x_1510)), " 38.5L", ToStr(Call(f1_25, V.Undef, Add(x_1510, ((V)((2.6 * ToNum(dir_1511))))))), " 42L", ToStr(Call(f1_25, V.Undef, x_1510)), " 45.5"))), ((V)("#ffb347")))), "</g>")));
}, 3, "", true);
tubes_1502 = Add(Add(Add(Call(tube_71, V.Undef, bd_1497, ((V)("#ffb347"))), Call(tube_71, V.Undef, nw_1498, ((V)("#ff4fa0")), FLK_1500)), Call(tube_71, V.Undef, sw_1499, ((V)("#3fe0ff")))), InvokeC(Call(rep_27, V.Undef, ((V)(3D)), Fn((V _arrowThis1521, int _argc1514, V i_1520, V _a1517, V _a1518, V _a1519, V[] _rest1515) => {
return Add(Call(chev_1501, V.Undef, ((V)((16.5 - (ToNum(i_1520) * 3.6)))), ((V)((-1D))), i_1520), Call(chev_1501, V.Undef, ((V)((101.5 + (ToNum(i_1520) * 3.6)))), ((V)(1D)), i_1520));
}, 1, "", true)), "join", ref _mc1522[75], ((V)(""))));
s_1503 = Call(WD_38, V.Undef, C_1496, ((V)((((-W_1478) / 2D) - 16D))), ((V)((Hh_1479 + 16D))), ((V)(0.05)), ((V)(string.Concat("<defs><linearGradient id=\"ngw\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ff4fa0\"/><stop offset=\"1\" stop-color=\"#3fe0ff\"/></linearGradient></defs><rect width=\"", NumStr((W_1478 + 32D)), "\" height=\"", NumStr((Hh_1479 + 32D)), "\" rx=\"22\" fill=\"url(#ngw)\" opacity=\"0.4\" filter=\"url(#m11b8)\">", ToStr(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.32;0.45;0.32")), ((V)(4D)))), "</rect>"))));
s_1503 = Add(s_1503, Call(wsh_39, V.Undef, C_1496, ((V)(((-W_1478) / 2D))), ((V)(Hh_1479)), ((V)(W_1478)), ((V)(Hh_1479)), Lit(ref _sh[61], _ln[61], ((V)(1.4)), ((V)(2.2)), ((V)(0.45)))));
s_1503 = Add(s_1503, Call(box3_33, V.Undef, C_1496, Lit(ref _sh[62], _ln[62], Arr(((V)(0D)), ((V)(0D)), ((V)(1.6))), ((V)(W_1478)), ((V)(Hh_1479)), ((V)(2.4)), ((V)(2.4)), ((V)("#16151b")), ((V)("noise")), ((V)(0.55)), ((V)("#050506")), ((V)(0.35)), ((V)(0.3)))));
s_1503 = Add(s_1503, Call(WD_38, V.Undef, C_1496, ((V)(((-W_1478) / 2D))), ((V)(Hh_1479)), ((V)(2.85)), ((V)(string.Concat("<g opacity=\"0.5\" filter=\"url(#m11b4)\" fill=\"none\" stroke-width=\"3\"><path d=\"", ToStr(bd_1497), "\" stroke=\"#ffb347\"/><path d=\"", ToStr(nw_1498), "\" stroke=\"#ff4fa0\">", ToStr(FLK_1500), "</path><path d=\"", ToStr(sw_1499), "\" stroke=\"#3fe0ff\"/></g>"))), ((V)(W_1478)), ((V)(Hh_1479))));
InvokeC(Arr(Arr(((V)((-54D))), ((V)(4D))), Arr(((V)(54D)), ((V)(4D))), Arr(((V)((-54D))), ((V)(58D))), Arr(((V)(54D)), ((V)(58D)))), "forEach", ref _mc1522[76], Fn((V _arrowThis1534, int _argc1523, V _a1525, V _a1526, V _a1527, V _a1528, V[] _rest1524) => {
V x_1531 = default;
V y_1533 = default;
{ V _t1529 = ListOf(_a1525);
{ V _t1530 = GetIdx(_t1529, 0D);
x_1531 = _t1530; }
{ V _t1532 = GetIdx(_t1529, 1D);
y_1533 = _t1532; }
}
return (s_1503 = Add(s_1503, Call(cyl3_34, V.Undef, C_1496, Arr(x_1531, y_1533, ((V)(2.8))), Arr(x_1531, y_1533, ((V)(3.8))), ((V)(1.4)), ((V)("#d9dce0")), Lit(ref _sh[63], _ln[63], ((V)("chrome")), ((V)(0.2))))));
}, 1, "", true));
s_1503 = Add(s_1503, Call(WD_38, V.Undef, C_1496, ((V)(((-W_1478) / 2D))), ((V)(Hh_1479)), ((V)(4.2)), tubes_1502, ((V)(W_1478)), ((V)(Hh_1479))));
return Lit(ref _sh[64], _ln[64], DEF12_37, s_1503, InvokeC(C_1496, "bb", ref _mc1522[77], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1535[121]);
return D_1480;
return default;
}, 1, "", true), ref _ic248[122]);
SetC(N_12, "bron12", Fn((V _arrowThis1543, int _argc1536, V S_1542, V _a1539, V _a1540, V _a1541, V[] _rest1537) => {
IC[] _ic1597 = _ic;
V BZ_1544 = default;
V SX_1545 = default;
double Y0_1546 = 0;
double Y1_1547 = 0;
double ZC_1548 = 0;
double RR_1549 = 0;
V D_1550 = default;
BZ_1544 = ((V)("#8e6334"));
SX_1545 = Arr(((V)((-27D))), ((V)(27D)));
Y0_1546 = 44D;
Y1_1547 = 68D;
ZC_1548 = 8D;
RR_1549 = 5.4;
D_1550 = Lit(ref _sh[65], _ln[65], ((V)(86D)), ((V)(16D)), ((V)("wall")), ((V)(28D)), Fn((V _arrowThis1557, int _argc1551, V _a1553, V _a1554, V _a1555, V _a1556, V[] _rest1552) => {
return Arr();
}, 0, "build", true));
SetC(D_1550, "fx", Fn((V _arrowThis1565, int _argc1558, V ctx_1564, V _a1561, V _a1562, V _a1563, V[] _rest1559) => {
MC[] _mc1596 = _mc;
V C_1566 = default;
JsStrBuf s_1567 = null;
C_1566 = Call(cam_15, V.Undef, ctx_1564);
s_1567 = new JsStrBuf("<defs><linearGradient id=\"bmU\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffdca0\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#ffc870\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#ffd690\" stop-opacity=\"0\"/></linearGradient><linearGradient id=\"bmD\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffdca0\" stop-opacity=\"0.9\"/><stop offset=\"0.35\" stop-color=\"#ffc870\" stop-opacity=\"0.4\"/><stop offset=\"1\" stop-color=\"#ffd690\" stop-opacity=\"0\"/></linearGradient><radialGradient id=\"bmH\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff6de\" stop-opacity=\"0.95\"/><stop offset=\"1\" stop-color=\"#fff6de\" stop-opacity=\"0\"/></radialGradient></defs>");
InvokeC(SX_1545, "forEach", ref _mc1596[81], Fn((V _arrowThis1575, int _argc1568, V x_1574, V _a1571, V _a1572, V _a1573, V[] _rest1569) => {
MC[] _mc1594 = _mc;
IC[] _ic1595 = _ic;
V t_1576 = default;
V b_1577 = default;
s_1567.V(Add(Call(WD_38, V.Undef, C_1566, ((V)((ToNum(x_1574) - 17D))), ((V)((Y1_1547 + 40D))), ((V)(0.05)), ((V)(string.Concat("<path d=\"M12.4 40L0 5Q17 -3 34 5L21.6 40Z\" fill=\"url(#bmU)\"/><ellipse cx=\"17\" cy=\"40\" rx=\"8\" ry=\"3.4\" fill=\"url(#bmH)\"/>", ""))), ((V)(34D)), ((V)(44D))), Call(WD_38, V.Undef, C_1566, ((V)((ToNum(x_1574) - 15D))), ((V)(Y0_1546)), ((V)(0.05)), ((V)(string.Concat("<path d=\"M12.6 0L0 32Q15 38 30 32L17.4 0Z\" fill=\"url(#bmD)\"/><ellipse cx=\"15\" cy=\"0\" rx=\"7\" ry=\"3\" fill=\"url(#bmH)\"/>", ""))), ((V)(30D)), ((V)(36D)))));
s_1567.V(Add(Call(box3_33, V.Undef, C_1566, Lit(ref _sh[66], _ln[66], Arr(x_1574, ((V)(49D)), ((V)(0.45))), ((V)(7.6)), ((V)(14D)), ((V)(0.9)), ((V)(0.9)), BZ_1544, ((V)("brush")), ((V)(0.4)), ((V)(0.25)))), Call(cyl3_34, V.Undef, C_1566, Arr(x_1574, ((V)(56D)), ((V)(0.9))), Arr(x_1574, ((V)(56D)), ((V)(((ZC_1548 - RR_1549) + 0.4)))), ((V)(1.5)), BZ_1544, Lit(ref _sh[67], _ln[67], ((V)("metal")), ((V)(0.25))))));
s_1567.V(Call(cyl3_34, V.Undef, C_1566, Arr(x_1574, ((V)(Y0_1546)), ((V)(ZC_1548))), Arr(x_1574, ((V)(Y1_1547)), ((V)(ZC_1548))), ((V)(RR_1549)), BZ_1544, Lit(ref _sh[68], _ln[68], ((V)("metal")), ((V)(0.35)), ((V)("#fff0cc")), Fn((V _arrowThis1585, int _argc1578, V cr_1584, V _a1581, V _a1582, V _a1583, V[] _rest1579) => {
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(cr_1584) * 0.86))))), "\" fill=\"none\" stroke=\"#5a3c1c\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(cr_1584) * 0.14))))), "\"/><circle r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(cr_1584) * 0.5))))), "\" fill=\"#ffffff\" opacity=\"0.75\"/>")));
}, 1, "cap", true))));
InvokeC(Arr(((V)((Y0_1546 + 2.4))), ((V)((Y1_1547 - 3.2)))), "forEach", ref _mc1594[78], Fn((V _arrowThis1593, int _argc1586, V y_1592, V _a1589, V _a1590, V _a1591, V[] _rest1587) => {
return ((V)(s_1567.V(Call(cyl3_34, V.Undef, C_1566, Arr(x_1574, y_1592, ((V)(ZC_1548))), Arr(x_1574, Add(y_1592, ((V)(0.8))), ((V)(ZC_1548))), ((V)((RR_1549 + 0.25))), Call(shade_11, V.Undef, BZ_1544, ((V)(0.72))), Lit(ref _sh[69], _ln[69], ((V)("metal")), ((V)(1D)), ((V)(0.2))))).Str));
}, 1, "", true));
t_1576 = InvokeC(C_1566, "p", ref _mc1594[79], x_1574, ((V)(Y1_1547)), ((V)(ZC_1548)));
b_1577 = InvokeC(C_1566, "p", ref _mc1594[80], x_1574, ((V)(Y0_1546)), ((V)(ZC_1548)));
s_1567.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_25, V.Undef, GetI(t_1576, 0))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, GetI(t_1576, 1))), "\" rx=\"", ToStr(Call(f1_25, V.Undef, ((V)(((RR_1549 * ToNum(GetC(C_1566, "k", ref _ic1595[123]))) * 1.6))))), "\" ry=\"", ToStr(Call(f1_25, V.Undef, ((V)(((RR_1549 * ToNum(GetC(C_1566, "k", ref _ic1595[124]))) * 0.7))))), "\" fill=\"url(#bmH)\" opacity=\"0.55\"/><ellipse cx=\"", ToStr(Call(f1_25, V.Undef, GetI(b_1577, 0))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, Add(GetI(b_1577, 1), ((V)((ToNum(GetC(C_1566, "k", ref _ic1595[125])) * 0.6)))))), "\" rx=\"", ToStr(Call(f1_25, V.Undef, ((V)(((RR_1549 * ToNum(GetC(C_1566, "k", ref _ic1595[126]))) * 1.1))))), "\" ry=\"", ToStr(Call(f1_25, V.Undef, ((V)(((RR_1549 * ToNum(GetC(C_1566, "k", ref _ic1595[127]))) * 0.45))))), "\" fill=\"url(#bmH)\" opacity=\"0.45\"/>"));
return default;
}, 1, "", true));
return Lit(ref _sh[70], _ln[70], DEF12_37, ((V)(s_1567.Str)), InvokeC(C_1566, "bb", ref _mc1596[82], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1597[128]);
return D_1550;
return default;
}, 1, "", true), ref _ic248[129]);
SetC(N_12, "rgbw12", Fn((V _arrowThis1605, int _argc1598, V S_1604, V _a1601, V _a1602, V _a1603, V[] _rest1599) => {
IC[] _ic1661 = _ic;
V BX_1606 = default;
double Y0_1607 = 0;
double BH_1608 = 0;
V D_1609 = default;
V STO_1610 = default;
V G_1611 = default;
BX_1606 = Arr(((V)((-42D))), ((V)(42D)));
Y0_1607 = 6D;
BH_1608 = 88D;
D_1609 = Lit(ref _sh[71], _ln[71], ((V)(110D)), ((V)(10D)), ((V)("wall")), ((V)(26D)), Fn((V _arrowThis1618, int _argc1612, V _a1614, V _a1615, V _a1616, V _a1617, V[] _rest1613) => {
return Arr();
}, 0, "build", true));
STO_1610 = ((V)("<stop offset=\"0\" stop-color=\"#ff3b7a\"/><stop offset=\"0.2\" stop-color=\"#ffb13b\"/><stop offset=\"0.38\" stop-color=\"#f4ffef\"/><stop offset=\"0.55\" stop-color=\"#3bffb0\"/><stop offset=\"0.75\" stop-color=\"#3bb4ff\"/><stop offset=\"0.9\" stop-color=\"#a64bff\"/><stop offset=\"1\" stop-color=\"#ff3b7a\"/>"));
G_1611 = Fn((V _arrowThis1629, int _argc1619, V id_1625, V L_1626, V rev_1627, V dur_1628, V[] _rest1620) => {
return ((V)(string.Concat("<linearGradient id=\"", ToStr(id_1625), "\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"", ToStr(L_1626), "\" spreadMethod=\"repeat\">", ToStr(STO_1610), "<animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"", (Truthy(rev_1627) ? string.Concat("0 ", ToStr(L_1626), ";0 0") : string.Concat("0 0;0 ", ToStr(L_1626))), "\" dur=\"", ToStr(dur_1628), "s\" repeatCount=\"indefinite\"/></linearGradient>")));
}, 4, "", true);
SetC(D_1609, "fx", Fn((V _arrowThis1637, int _argc1630, V ctx_1636, V _a1633, V _a1634, V _a1635, V[] _rest1631) => {
MC[] _mc1652 = _mc;
V C_1638 = default;
JsStrBuf s_1639 = null;
JsStrBuf defs_1640 = null;
V hub_1641 = default;
C_1638 = Call(cam_15, V.Undef, ctx_1636);
s_1639 = new JsStrBuf("");
defs_1640 = new JsStrBuf("");
InvokeC(BX_1606, "forEach", ref _mc1652[83], Fn((V _arrowThis1650, int _argc1642, V x_1648, V i_1649, V _a1646, V _a1647, V[] _rest1643) => {
V dec_1651 = default;
defs_1640.V(Add(Call(G_1611, V.Undef, ((V)(JsStrBuf.Begin().S("rg").V(i_1649).End())), ((V)(44D)), i_1649, ((V)(6D))), Call(G_1611, V.Undef, ((V)(JsStrBuf.Begin().S("rw").V(i_1649).End())), ((V)(44D)), i_1649, ((V)(6D)))));
s_1639.V(Call(WD_38, V.Undef, C_1638, ((V)((ToNum(x_1648) - 16D))), ((V)(((Y0_1607 + BH_1608) + 8D))), ((V)(0.05)), ((V)(string.Concat("<g opacity=\"0.55\">", ToStr(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.38;0.62;0.42;0.7;0.38")), ((V)(1.7)))), "<rect width=\"32\" height=\"", NumStr((BH_1608 + 16D)), "\" rx=\"16\" fill=\"url(#rw", ToStr(i_1649), ")\" filter=\"url(#m11b8)\"/></g>"))), ((V)(32D)), ((V)((BH_1608 + 16D)))));
s_1639.V(Call(wsh_39, V.Undef, C_1638, ((V)((ToNum(x_1648) - 2.3))), ((V)((Y0_1607 + BH_1608))), ((V)(4.6)), ((V)(BH_1608)), Lit(ref _sh[72], _ln[72], ((V)(0.8)), ((V)(1.4)), ((V)(0.35)), ((V)("m12b2")))));
dec_1651 = ((V)(string.Concat("<rect x=\"0.8\" y=\"1.2\" width=\"3\" height=\"", NumStr((BH_1608 - 2.4)), "\" rx=\"1.3\" fill=\"url(#rg", ToStr(i_1649), ")\"/><rect x=\"0.8\" y=\"1.2\" width=\"3\" height=\"", NumStr((BH_1608 - 2.4)), "\" rx=\"1.3\" fill=\"#ffffff\" opacity=\"0.26\"/><rect x=\"2\" y=\"1.6\" width=\"0.6\" height=\"", NumStr((BH_1608 - 3.2)), "\" rx=\"0.3\" fill=\"#ffffff\" opacity=\"0.6\"/>")));
s_1639.V(Call(box3_33, V.Undef, C_1638, Lit(ref _sh[73], _ln[73], Arr(x_1648, ((V)((Y0_1607 - 1.2))), ((V)(1.8))), ((V)(5D)), ((V)(1.2)), ((V)(3.6)), ((V)(1D)), ((V)("#2a2c30")), ((V)(0.4)), ((V)(0.25)))));
s_1639.V(Call(box3_33, V.Undef, C_1638, Lit(ref _sh[75], _ln[75], Arr(x_1648, ((V)(Y0_1607)), ((V)(1.7))), ((V)(4.6)), ((V)(BH_1608)), ((V)(3.4)), ((V)(1D)), ((V)("#b9bec4")), ((V)("brush")), ((V)(0.7)), Lit(ref _sh[74], _ln[74], dec_1651), ((V)(0.3)), ((V)(0.4)))));
s_1639.V(Call(box3_33, V.Undef, C_1638, Lit(ref _sh[76], _ln[76], Arr(x_1648, ((V)((Y0_1607 + BH_1608))), ((V)(1.8))), ((V)(5D)), ((V)(1.2)), ((V)(3.6)), ((V)(1D)), ((V)("#2a2c30")), ((V)(0.4)), ((V)(0.25)))));
return default;
}, 2, "", true));
hub_1641 = Add(InvokeC(Call(rep_27, V.Undef, ((V)(5D)), Fn((V _arrowThis1660, int _argc1653, V i_1659, V _a1656, V _a1657, V _a1658, V[] _rest1654) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)((3.2 + (ToNum(i_1659) * 2.4)))))), "\" cy=\"2.6\" r=\"0.6\" fill=\"", ToStr(GetK(Arr(((V)("#ff3b7a")), ((V)("#ffb13b")), ((V)("#3bffb0")), ((V)("#3bb4ff")), ((V)("#a64bff"))), i_1659)), "\">", ToStr(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.25;1;0.25")), ((V)(0.85)), ((V)(((-ToNum(i_1659)) * 0.17))))), "</circle>")));
}, 1, "", true)), "join", ref _mc1652[84], ((V)(""))), Call(T_41, V.Undef, ((V)(8D)), ((V)(5.6)), ((V)(1.5)), ((V)("#7d838b")), ((V)("SYNC")), ((V)("letter-spacing=\"0.4\""))));
s_1639.V(Call(box3_33, V.Undef, C_1638, Lit(ref _sh[78], _ln[78], Arr(((V)(0D)), ((V)(42D)), ((V)(0.8))), ((V)(16D)), ((V)(7D)), ((V)(1.6)), ((V)(1.4)), ((V)("#1d1f24")), ((V)(0.6)), Lit(ref _sh[77], _ln[77], hub_1641), ((V)(0.3)))));
return Lit(ref _sh[79], _ln[79], ((V)(JsStrBuf.Begin().V(DEF12_37).S(defs_1640.Str).End())), ((V)(s_1639.Str)), InvokeC(C_1638, "bb", ref _mc1652[85], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1661[130]);
return D_1609;
return default;
}, 1, "", true), ref _ic248[131]);
SetC(N_12, "reel12", Fn((V _arrowThis1669, int _argc1662, V S_1668, V _a1665, V _a1666, V _a1667, V[] _rest1663) => {
IC[] _ic1787 = _ic;
V RL_1670 = default;
V D_1671 = default;
V reel_1672 = default;
RL_1670 = Arr(Lit(ref _sh[80], _ln[80], Arr(((V)((-30D))), ((V)(62D)), ((V)(13D))), ((V)(17D)), ((V)(0.42)), ((V)(5D))), Lit(ref _sh[81], _ln[81], Arr(((V)(31D)), ((V)(72D)), ((V)(10D))), ((V)(12.5)), ((V)((-0.38))), ((V)(3.6))));
D_1671 = Lit(ref _sh[82], _ln[82], ((V)(124D)), ((V)(30D)), ((V)("wall")), ((V)(36D)), Fn((V _arrowThis1679, int _argc1673, V _a1675, V _a1676, V _a1677, V _a1678, V[] _rest1674) => {
return Arr();
}, 0, "build", true));
reel_1672 = Fn((V _arrowThis1687, int _argc1680, V r_1686, V _a1683, V _a1684, V _a1685, V[] _rest1681) => {
MC[] _mc1696 = _mc;
return ((V)(JsStrBuf.Begin().S(string.Concat("<circle r=\"", ToStr(Call(f1_25, V.Undef, r_1686)), "\" fill=\"#5ff0ff\" fill-opacity=\"0.1\" stroke=\"#9ff8ff\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(r_1686) * 0.05))))), "\"/><circle r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(r_1686) * 0.8))))), "\" fill=\"#0b4a5a\" fill-opacity=\"0.35\" stroke=\"#5ff0ff\" stroke-opacity=\"0.6\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(r_1686) * 0.02))))), "\"/>")).V(InvokeC(InvokeC(Arr(((V)(0.62)), ((V)(0.7)), ((V)(0.76))), "map", ref _mc1696[86], Fn((V _arrowThis1695, int _argc1688, V k_1694, V _a1691, V _a1692, V _a1693, V[] _rest1689) => {
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(r_1686) * ToNum(k_1694)))))), "\" fill=\"none\" stroke=\"#8ff6ff\" stroke-opacity=\"0.2\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(r_1686) * 0.012))))), "\"/>")));
}, 1, "", true)), "join", ref _mc1696[87], ((V)("")))).V(InvokeC(Call(rep_27, V.Undef, ((V)(5D)), Fn((V _arrowThis1704, int _argc1697, V i_1703, V _a1700, V _a1701, V _a1702, V[] _rest1698) => {
double a_1705 = 0;
a_1705 = (((ToNum(i_1703) * 72D) * PI_13) / 180D);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_25, V.Undef, ((V)(((ToNum(r_1686) * 0.5) * FdLibm.Cos(a_1705)))))), "\" cy=\"", ToStr(Call(f1_25, V.Undef, ((V)(((ToNum(r_1686) * 0.5) * FdLibm.Sin(a_1705)))))), "\" r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(r_1686) * 0.18))))), "\" fill=\"#02141a\" fill-opacity=\"0.55\" stroke=\"#c8fbff\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(r_1686) * 0.03))))), "\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1696[88], ((V)("")))).S(string.Concat("<circle r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(r_1686) * 0.16))))), "\" fill=\"#c8fbff\" fill-opacity=\"0.5\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(r_1686) * 0.03))))), "\"/><circle r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(r_1686) * 0.06))))), "\" fill=\"#ffffff\"/>")).End()));
}, 1, "", true);
SetC(D_1671, "fx", Fn((V _arrowThis1713, int _argc1706, V ctx_1712, V _a1709, V _a1710, V _a1711, V[] _rest1707) => {
MC[] _mc1735 = _mc;
IC[] _ic1776 = _ic;
V C_1714 = default;
JsStrBuf s_1715 = null;
V lens_1716 = default;
V U_1717 = default;
V R1_1718 = default;
V R2_1719 = default;
V u1_1720 = default;
V u2_1721 = default;
V A_1722 = default;
V B_1723 = default;
V k_1724 = default;
V fd_1725 = default;
C_1714 = Call(cam_15, V.Undef, ctx_1712);
s_1715 = new JsStrBuf("");
s_1715.V(Call(WD_38, V.Undef, C_1714, ((V)((-64D))), ((V)(96D)), ((V)(0.05)), ((V)(string.Concat("<rect width=\"128\" height=\"70\" rx=\"30\" fill=\"#3fd0ff\" opacity=\"0.18\" filter=\"url(#m11b8)\">", ToStr(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.12;0.24;0.15;0.22;0.12")), ((V)(3.4)))), "</rect>")))));
s_1715.V(Call(wsh_39, V.Undef, C_1714, ((V)((-56D))), ((V)(35D)), ((V)(112D)), ((V)(5D)), Lit(ref _sh[83], _ln[83], ((V)(1D)), ((V)(1.6)), ((V)(0.45)), ((V)("m12b2")))));
lens_1716 = InvokeC(InvokeC(RL_1670, "map", ref _mc1735[89], Fn((V _arrowThis1733, int _argc1726, V R_1732, V _a1729, V _a1730, V _a1731, V[] _rest1727) => {
IC[] _ic1734 = _ic;
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_25, V.Undef, Add(GetI(GetC(R_1732, "c", ref _ic1734[132]), 0), ((V)(56D))))), "\" cy=\"2.2\" rx=\"2.4\" ry=\"1.5\" fill=\"#dffcff\"/><ellipse cx=\"", ToStr(Call(f1_25, V.Undef, Add(GetI(GetC(R_1732, "c", ref _ic1734[133]), 0), ((V)(56D))))), "\" cy=\"2.2\" rx=\"1.2\" ry=\"0.7\" fill=\"#ffffff\"/>")));
}, 1, "", true)), "join", ref _mc1735[90], ((V)("")));
s_1715.V(Call(box3_33, V.Undef, C_1714, Lit(ref _sh[85], _ln[85], Arr(((V)(0D)), ((V)(30D)), ((V)(2.2))), ((V)(112D)), ((V)(5D)), ((V)(4.4)), ((V)(1.6)), ((V)("#1e2129")), ((V)(0.6)), Lit(ref _sh[84], _ln[84], ((V)(string.Concat("<rect x=\"5\" y=\"2\" width=\"102\" height=\"1\" rx=\"0.5\" fill=\"#8ff6ff\">", ToStr(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.6")), ((V)(2.2)))), "</rect>"))), lens_1716), ((V)("#050608")), ((V)(0.35)), ((V)(0.3)))));
U_1717 = FnTup((V _arrowThis1743, int _argc1736, V R_1742, V _a1739, V _a1740, V _a1741, V[] _rest1737) => {
IC[] _ic1744 = _ic;
return new Tup(((V)(FdLibm.Cos(ToNum(GetC(R_1742, "yaw", ref _ic1744[134]))))), ((V)(0D)), ((V)((-FdLibm.Sin(ToNum(GetC(R_1742, "yaw", ref _ic1744[135])))))));
}, 1, "", true);
InvokeC(RL_1670, "forEach", ref _mc1735[99], Fn((V _arrowThis1752, int _argc1745, V R_1751, V _a1748, V _a1749, V _a1750, V[] _rest1746) => {
MC[] _mc1762 = _mc;
IC[] _ic1761 = _ic;
V u_1753 = default;
V e0_1754 = default;
V e1_1755 = default;
V a_1756 = default;
V b_1757 = default;
V id_1758 = default;
V m_1759 = default;
V c_1760 = default;
u_1753 = Call(U_1717, V.Undef, R_1751);
e0_1754 = InvokeC(C_1714, "p", ref _mc1762[91], ((V)((ToNum(GetI(GetC(R_1751, "c", ref _ic1761[136]), 0)) - 2.4))), ((V)(35D)), ((V)(2.2)));
e1_1755 = InvokeC(C_1714, "p", ref _mc1762[92], Add(GetI(GetC(R_1751, "c", ref _ic1761[137]), 0), ((V)(2.4))), ((V)(35D)), ((V)(2.2)));
a_1756 = InvokeC(C_1714, "P", ref _mc1762[93], Call(add_19, V.Undef, GetC(R_1751, "c", ref _ic1761[138]), Call(add_19, V.Undef, Call(mul_20, V.Undef, u_1753, ((V)(((-ToNum(GetC(R_1751, "r", ref _ic1761[139]))) * 0.85)))), Arr(((V)(0D)), ((V)(((-ToNum(GetC(R_1751, "r", ref _ic1761[140]))) * 0.5))), ((V)(0D))))));
b_1757 = InvokeC(C_1714, "P", ref _mc1762[94], Call(add_19, V.Undef, GetC(R_1751, "c", ref _ic1761[141]), Call(add_19, V.Undef, Call(mul_20, V.Undef, u_1753, ((V)((ToNum(GetC(R_1751, "r", ref _ic1761[142])) * 0.85)))), Arr(((V)(0D)), ((V)(((-ToNum(GetC(R_1751, "r", ref _ic1761[143]))) * 0.5))), ((V)(0D))))));
id_1758 = InvokeC(C_1714, "u", ref _mc1762[95], ((V)("bm")));
s_1715.S(string.Concat("<defs><linearGradient id=\"", ToStr(id_1758), "\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"", ToStr(Call(f1_25, V.Undef, GetI(e0_1754, 1))), "\" x2=\"0\" y2=\"", ToStr(Call(f1_25, V.Undef, GetI(a_1756, 1))), "\"><stop offset=\"0\" stop-color=\"#8ff6ff\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#8ff6ff\" stop-opacity=\"0.03\"/></linearGradient></defs><path d=\"M", ToStr(Call(P2_28, V.Undef, e0_1754)), "L", ToStr(Call(P2_28, V.Undef, a_1756)), "L", ToStr(Call(P2_28, V.Undef, b_1757)), "L", ToStr(Call(P2_28, V.Undef, e1_1755)), "Z\" fill=\"url(#", ToStr(id_1758), ")\">", ToStr(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.7;1;0.6;0.95;0.7")), ((V)(2.6)))), "</path>"));
m_1759 = InvokeC(C_1714, "p", ref _mc1762[96], GetI(GetC(R_1751, "c", ref _ic1761[144]), 0), ((V)(35D)), ((V)(2.2)));
c_1760 = InvokeC(C_1714, "P", ref _mc1762[97], GetC(R_1751, "c", ref _ic1761[145]));
s_1715.V(InvokeC(Call(rep_27, V.Undef, ((V)(5D)), Fn((V _arrowThis1770, int _argc1763, V i_1769, V _a1766, V _a1767, V _a1768, V[] _rest1764) => {
IC[] _ic1771 = _ic;
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetC(C_1714, "k", ref _ic1771[146])) * 0.45))))), "\" fill=\"#dffcff\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0.9;0\" dur=\"1.8s\" begin=\"", ToStr(Call(n4_26, V.Undef, ((V)(((-ToNum(i_1769)) * 0.36))))), "s\" repeatCount=\"indefinite\"/><animateMotion dur=\"1.8s\" begin=\"", ToStr(Call(n4_26, V.Undef, ((V)(((-ToNum(i_1769)) * 0.36))))), "s\" repeatCount=\"indefinite\" path=\"M", ToStr(Call(f1_25, V.Undef, Add(GetI(m_1759, 0), ((V)((((ToNum(i_1769) - 2D) * ToNum(GetC(C_1714, "k", ref _ic1771[147]))) * 1.4)))))), " ", ToStr(Call(f1_25, V.Undef, GetI(m_1759, 1))), "L", ToStr(Call(f1_25, V.Undef, Add(GetI(c_1760, 0), ((V)((((ToNum(i_1769) - 2D) * ToNum(GetC(C_1714, "k", ref _ic1771[148]))) * 3D)))))), " ", ToStr(Call(f1_25, V.Undef, Add(GetI(c_1760, 1), ((V)(((ToNum(GetC(R_1751, "r", ref _ic1771[149])) * ToNum(GetC(C_1714, "k", ref _ic1771[150]))) * 0.4)))))), "\"/></circle>")));
}, 1, "", true)), "join", ref _mc1762[98], ((V)(""))));
return default;
}, 1, "", true));
{ V _t1772 = RL_1670;
{ V _t1773 = ListOf(_t1772);
{ V _t1774 = GetIdx(_t1773, 0D);
R1_1718 = _t1774; }
{ V _t1775 = GetIdx(_t1773, 1D);
R2_1719 = _t1775; }
} }
u1_1720 = Call(U_1717, V.Undef, R1_1718);
u2_1721 = Call(U_1717, V.Undef, R2_1719);
A_1722 = InvokeC(C_1714, "P", ref _mc1735[100], Call(add_19, V.Undef, GetC(R1_1718, "c", ref _ic1776[151]), Call(add_19, V.Undef, Call(mul_20, V.Undef, u1_1720, ((V)((ToNum(GetC(R1_1718, "r", ref _ic1776[152])) * 0.7)))), Arr(((V)(0D)), ((V)(((-ToNum(GetC(R1_1718, "r", ref _ic1776[153]))) * 0.7))), ((V)(0D))))));
B_1723 = InvokeC(C_1714, "P", ref _mc1735[101], Call(add_19, V.Undef, GetC(R2_1719, "c", ref _ic1776[154]), Call(add_19, V.Undef, Call(mul_20, V.Undef, u2_1721, ((V)(((-ToNum(GetC(R2_1719, "r", ref _ic1776[155]))) * 0.7)))), Arr(((V)(0D)), ((V)(((-ToNum(GetC(R2_1719, "r", ref _ic1776[156]))) * 0.7))), ((V)(0D))))));
k_1724 = GetC(C_1714, "k", ref _ic1776[157]);
fd_1725 = ((V)(string.Concat("M", ToStr(Call(P2_28, V.Undef, A_1722)), "C", ToStr(Call(f1_25, V.Undef, Add(GetI(A_1722, 0), ((V)((12D * ToNum(k_1724))))))), " ", ToStr(Call(f1_25, V.Undef, Add(GetI(A_1722, 1), ((V)((10D * ToNum(k_1724))))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((ToNum(GetI(B_1723, 0)) - (10D * ToNum(k_1724))))))), " ", ToStr(Call(f1_25, V.Undef, Add(GetI(B_1723, 1), ((V)((12D * ToNum(k_1724))))))), " ", ToStr(Call(P2_28, V.Undef, B_1723)))));
s_1715.S(string.Concat("<path d=\"", ToStr(fd_1725), "\" fill=\"none\" stroke=\"#5ff0ff\" stroke-opacity=\"0.24\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((3.4 * ToNum(k_1724)))))), "\"/><path d=\"", ToStr(fd_1725), "\" fill=\"none\" stroke=\"#dffcff\" stroke-opacity=\"0.5\" stroke-width=\"", ToStr(Call(f1_25, V.Undef, ((V)((2.4 * ToNum(k_1724)))))), "\" stroke-dasharray=\"", ToStr(Call(f1_25, V.Undef, ((V)((0.45 * ToNum(k_1724)))))), " ", ToStr(Call(f1_25, V.Undef, ((V)((1.2 * ToNum(k_1724)))))), "\">", ToStr(Call(an_22, V.Undef, ((V)("stroke-dashoffset")), ((V)(string.Concat("0;", ToStr(Call(f1_25, V.Undef, ((V)(((-1.65) * ToNum(k_1724))))))))), ((V)(0.5)))), "</path>"));
InvokeC(RL_1670, "forEach", ref _mc1735[102], Fn((V _arrowThis1784, int _argc1777, V R_1783, V _a1780, V _a1781, V _a1782, V[] _rest1778) => {
IC[] _ic1786 = _ic;
V sp_1785 = default;
Call(ext_32, V.Undef, C_1714, Arr(Call(add_19, V.Undef, GetC(R_1783, "c", ref _ic1786[158]), Arr(((V)((-ToNum(GetC(R_1783, "r", ref _ic1786[159]))))), ((V)((-ToNum(GetC(R_1783, "r", ref _ic1786[160]))))), ((V)(0D)))), Call(add_19, V.Undef, GetC(R_1783, "c", ref _ic1786[161]), Arr(GetC(R_1783, "r", ref _ic1786[162]), GetC(R_1783, "r", ref _ic1786[163]), ((V)(0D))))));
sp_1785 = ((V)(string.Concat("<g>", ToStr(Call(at_23, V.Undef, ((V)("rotate")), ((V)("0;360")), GetC(R_1783, "T", ref _ic1786[164]))), ToStr(Call(reel_1672, V.Undef, GetC(R_1783, "r", ref _ic1786[165]))), "</g>")));
s_1715.S(string.Concat("<g transform=\"", ToStr(Call(FR_16, V.Undef, C_1714, GetC(R_1783, "c", ref _ic1786[166]), Call(U_1717, V.Undef, R_1783), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><g opacity=\"0.55\" filter=\"url(#m11b4)\">", ToStr(sp_1785), "</g><g>", ToStr(Call(an_22, V.Undef, ((V)("opacity")), ((V)("0.85;1;0.9;1;0.85")), ((V)(2.3)))), ToStr(sp_1785), "</g></g>"));
return default;
}, 1, "", true));
return Lit(ref _sh[86], _ln[86], DEF12_37, ((V)(s_1715.Str)), InvokeC(C_1714, "bb", ref _mc1735[103], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1787[167]);
return D_1671;
return default;
}, 1, "", true), ref _ic248[168]);
SetC(RD_8, "SET12", Lit(ref _sh[101], _ln[101], Lit(ref _sh[87], _ln[87], ((V)("dry")), ((V)("Old grey drywall with a taped seam, mudded screw heads, a brown water stain and a patch where the paint is peeling off. Two charcoal egg-crate foam panels are glued on as DIY soundproofing (one a little crooked)."))), Lit(ref _sh[88], _ln[88], ((V)("char")), ((V)("Walls rolled in a deep matte charcoal that swallows stray light. You can see the fine roller stipple and soft lap marks up close."))), Lit(ref _sh[89], _ln[89], ((V)("slat")), ((V)("Glowing slats")), ((V)("Vertical walnut slats with real grain over black acoustic felt. Amber LED strips behind them glow through the gaps and slowly breathe brighter and dimmer."))), Lit(ref _sh[90], _ln[90], V.Null, ((V)("star")), ((V)("Twinkling stars")), ((V)("Padded obsidian fabric panels with hundreds of fibre-optic stars in warm and cool white. They twinkle at their own pace, and now and then a shooting star streaks past."))), Lit(ref _sh[91], _ln[91], ((V)("torn12")), ((V)("Corner flutters")), ((V)("A sun-faded \"Space Squish\" B-movie poster with fold creases, wrinkles and a torn-off bottom corner, held up with yellowed scotch tape. The top corner has come loose, folded over, and flutters in the draft."))), Lit(ref _sh[92], _ln[92], ((V)("trio12")), ((V)("Three retro sci-fi posters (Rocket Rangers, Saucer Summer, Robo Pal) in satin black frames with cream bevel-cut mats and glass that catches the light. They are printed in faded halftone inks."))), Lit(ref _sh[93], _ln[93], ((V)("lbox12")), ((V)("Chasing bulbs")), ((V)("A black marquee lightbox with a NOW PLAYING header and a backlit \"Moonlit Matinee\" poster behind acrylic. A ring of warm bulbs chases around the frame."))), Lit(ref _sh[94], _ln[94], ((V)("sbox12")), ((V)("A deep walnut shadowbox lined with green velvet: a replica silk top hat and gold-topped cane, a signed black-and-white star photo and an engraved brass plaque, under glass and a brass picture light."))), Lit(ref _sh[95], _ln[95], ((V)("holo12")), ((V)("Animated posters")), ((V)("Three slim glowing frames with living posters: a rocket blasting through streaking stars, ink waves rolling under a pulsing moon, and a bouncy Squish blob that blinks. Holo shimmer sweeps across the glass."))), Lit(ref _sh[96], _ln[96], ((V)("lant12")), ((V)("Swaying lanterns")), ((V)("A drooping cord of seven ribbed paper lanterns in soft pastel colours, hung from two wall hooks. Each one glows from inside, flickers a little and sways on its own."))), Lit(ref _sh[97], _ln[97], ((V)("neon12")), ((V)("Flickering neon")), ((V)("Glass neon tubes on a black backer with chrome standoffs: pink NOW over cyan SHOWING inside an amber border, with chasing arrows. The NOW tube flickers now and then, and the whole sign glows on the wall."))), Lit(ref _sh[98], _ln[98], ((V)("bron12")), ((V)("A pair of brushed-bronze cylinder sconces on wall plates. Each one throws a warm fan of light up the wall and another one down."))), Lit(ref _sh[99], _ln[99], ((V)("rgbw12")), ((V)("Colour waves")), ((V)("Two aluminium light bars with frosted diffusers. Rainbow colour waves run up and down them and wash the wall, pulsing to the beat, with a small SYNC hub between them."))), Lit(ref _sh[100], _ln[100], ((V)("reel12")), ((V)("Spinning reels")), ((V)("Two see-through holographic film reels float above a wall emitter bar and spin. A strip of film runs between them, light beams rise from the emitter, and the reels flicker like a hologram.")))), ref _ic248[169]);
edit11_72 = GetC(RD_8, "edit", ref _ic248[170]);
SetC(RD_8, "edit", Fn((V _arrowThis1795, int _argc1788, V rows_1794, V _a1791, V _a1792, V _a1793, V[] _rest1789) => {
MC[] _mc1805 = _mc;
return InvokeC(Call(edit11_72, V.Undef, rows_1794), "map", ref _mc1805[104], Fn((V _arrowThis1803, int _argc1796, V r_1802, V _a1799, V _a1800, V _a1801, V[] _rest1797) => {
IC[] _ic1804 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET12", ref _ic1804[173]), GetC(r_1802, "id", ref _ic1804[174]))) ? Object_assign(NewObj(0).V, r_1802, GetK(GetC(RD_8, "SET12", ref _ic1804[171]), GetC(r_1802, "id", ref _ic1804[172]))) : r_1802);
}, 1, "", true));
}, 1, "", true), ref _ic248[175]);
SetC(RD_8, "H12", Lit(ref _sh[102], _ln[102], DEF12_37, WD_38, wsh_39, innerW_40, paperFx_42, NZ_45, NR_46, BL_47, tube_71, word_70, tile_52, room_51, blot_49, outlet_53, ((V)(BB_50)), SURF12_58), ref _ic248[176]);
SetC(RD_8, "PLUS12", ((V)(1D)), ref _ic248[177]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
