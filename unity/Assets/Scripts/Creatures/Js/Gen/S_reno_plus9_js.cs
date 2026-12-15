// reno-plus9.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus9_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("<ellipse cy=\"0.2\"[^>]*\\/>", "");
RX1 = JsRegExp.Compile("[.@*+]", "");
_ic = NewIC(205);
_mc = NewMC(137);
_sh = new Shape[222];
_ln = new string[][] {
new string[] { "w", "d", "round", "topH", "topW" },
new string[] { "n", "rg" },
new string[] { "sx", "sy", "k", "n", "yaw" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "round", "topH", "topW" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "defs", "back", "front", "bb" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "seats" },
new string[] { "n" },
new string[] { "r", "yaw" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "topH", "topW", "seats" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "topH", "topW" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "front", "bb" },
new string[] { "y", "r" },
new string[] { "w", "d", "topH", "topW", "glow" },
new string[] { "mat", "shine", "emit", "r" },
new string[] { "r", "shine" },
new string[] { "n", "shine" },
new string[] { "pts" },
new string[] { "sh", "y", "pal", "flow", "gl", "wave" },
new string[] { "streaks", "mw" },
new string[] { "cx", "rx" },
new string[] { "cx", "rx" },
new string[] { "y", "sh" },
new string[] { "sh", "y", "rim", "pal", "rip", "gl" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "y", "r" },
new string[] { "w", "d", "round", "glow" },
new string[] { "n", "shine", "rg" },
new string[] { "n", "shine", "rg" },
new string[] { "n", "shine" },
new string[] { "emit", "n" },
new string[] { "defs", "front", "bb" },
new string[] { "y", "r" },
new string[] { "w", "d", "round", "glow" },
new string[] { "n", "shine", "rg" },
new string[] { "n", "shine", "rg" },
new string[] { "n", "shine", "rg" },
new string[] { "emit", "n" },
new string[] { "build", "wrap" },
new string[] { "defs", "back", "front", "bb" },
new string[] { "w", "d" },
new string[] { "rz", "n", "shine", "rg" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "back", "front", "bb" },
new string[] { "w", "d", "round" },
new string[] { "n", "shine" },
new string[] { "n", "shine", "rg" },
new string[] { "n" },
new string[] { "op" },
new string[] { "build", "wrap" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "y", "r" },
new string[] { "w", "d", "round", "glow" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "defs", "front", "bb" },
new string[] { "y", "r" },
new string[] { "w", "d", "round", "glow" },
new string[] { "n", "shine", "rg" },
new string[] { "emit", "n" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d" },
new string[] { "op" },
new string[] { "defs", "under", "back", "front", "bb" },
new string[] { "x", "z", "v", "a" },
new string[] { "x", "z", "v", "a" },
new string[] { "x", "z", "v", "a", "d" },
new string[] { "w", "d" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "op", "mat", "shine", "r" },
new string[] { "r" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "x", "z", "v", "a" },
new string[] { "x", "z", "v", "a", "d" },
new string[] { "x", "z", "v", "a", "d" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "x", "z", "v", "a" },
new string[] { "x", "z", "v", "a", "d" },
new string[] { "w", "d", "round" },
new string[] { "n" },
new string[] { "defs", "back", "front", "bb" },
new string[] { "x", "y", "z", "v", "a" },
new string[] { "x", "y", "z", "v", "a", "d" },
new string[] { "x", "y", "z", "v", "a", "d" },
new string[] { "x", "y", "z", "v", "a", "d" },
new string[] { "y", "r" },
new string[] { "w", "d", "glow" },
new string[] { "n", "shine", "rg" },
new string[] { "emit", "n" },
new string[] { "n", "shine", "rg" },
new string[] { "n", "shine" },
new string[] { "defs", "back", "front", "bb" },
new string[] { "x", "y", "z", "v", "a" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "build", "wrap" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "x", "y", "z", "v", "a" },
new string[] { "x", "z", "v", "a", "d" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "op", "mat" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "v", "a" },
new string[] { "x", "z", "v", "a", "d" },
new string[] { "w", "d", "round" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "v", "a" },
new string[] { "x", "z", "v", "a", "d" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "shine" },
new string[] { "cx", "cz", "hx", "hz", "r" },
new string[] { "sh", "y", "pal", "caust", "gl", "rip" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "y", "z", "v", "a" },
new string[] { "x", "y", "z", "v", "a", "d" },
new string[] { "x", "y", "z", "v", "a" },
new string[] { "w", "d" },
new string[] { "ax", "sh", "c", "pts", "rings", "col", "mat" },
new string[] { "ax", "sh", "c", "pts", "rings", "col", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "v", "a" },
new string[] { "x", "z", "v", "a", "d" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "v", "a" },
new string[] { "x", "z", "v", "a", "d" },
new string[] { "x", "z", "v", "a", "d" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "shine" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "v", "a" },
new string[] { "x", "z", "v", "a", "d" },
new string[] { "w", "d" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "soft" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "v", "a" },
new string[] { "x", "z", "v", "a", "d" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "x", "z", "v", "a" },
new string[] { "x", "y", "v", "a", "b", "d" },
new string[] { "spec", "play", "need", "loop", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "play", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "max" },
new string[] { "name" },
new string[] { "name" },
new string[] { "YRD-039", "YRD-056", "YRD-053", "YRD-036", "YRD-076", "YRD-096", "YRD-088", "YRD-099", "YRD-028", "YRD-024", "YRD-019", "YRD-003", "YRD-083", "YRD-104", "YRD-102", "YRD-126", "YRD-077", "YRD-105", "YRD-094", "YRD-054", "YRD-057", "YRD-103", "YRD-074", "YRD-037", "YRD-101", "YRD-017", "YRD-014", "YRD-034" }
};
Call(Named(boot_101 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc326 = _mc;
IC[] _ic96 = _ic;
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V solid_11 = default;
V box_12 = default;
V cyl_13 = default;
V ball_14 = default;
V arcW_15 = default;
V prism_16 = default;
V prismZ_17 = default;
V f1_18 = default;
V rep_19 = default;
V rng_20 = default;
V n4_21 = default;
V P2_22 = default;
V planeH_23 = default;
V plane_24 = default;
V planeX_25 = default;
V an_26 = default;
V BLUR_27 = default;
V bbOf_28 = default;
V mt_29 = default;
V wd_30 = default;
V cer_31 = default;
V pt_32 = default;
V tex_33 = default;
V atV_34 = default;
V once_35 = default;
V onceT_36 = default;
V G_37 = default;
V L_38 = default;
V ellPts_39 = default;
V lp_40 = default;
V sp_41 = default;
V quad_42 = default;
V planeT_43 = default;
V facing_44 = default;
V tube_45 = default;
V curve_46 = default;
V water_47 = default;
V WP_48 = default;
V WDEF_49 = default;
V FDEF_50 = default;
V smoke_51 = default;
V glowE_52 = default;
V isPlay_53 = default;
V stream_54 = default;
V flames_55 = default;
V fb_56 = default;
V kOf_57 = default;
V LEAF_58 = default;
V LEAFT_59 = default;
V sprinkle_60 = default;
V sway_61 = default;
V flower5_62 = default;
V N_63 = default;
double PI_64 = 0;
V GOLD_65 = default;
V CH_66 = default;
V B_67 = default;
V amo_68 = default;
V amoK_69 = default;
V pathOf_70 = default;
V arc3_71 = default;
V at_72 = default;
V PLATE_73 = default;
V GLASS_74 = default;
V WINE_75 = default;
V BOTTLE_76 = default;
V CANDLE_77 = default;
V BOWL_78 = default;
V SALAD_79 = default;
V BURGERS_80 = default;
V MELON_81 = default;
V CHICKEN_82 = default;
V BREAD_83 = default;
V SUSHI_84 = default;
V CHEESE_85 = default;
V CROISS_86 = default;
V COOKIES_87 = default;
V PITCHER_88 = default;
V PL9_89 = default;
V BALL_90 = default;
V turf_91 = default;
V ballFly_92 = default;
V draw8_93 = default;
V GAME_94 = default;
V edit8_95 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(GV("window", ref _ic96[0]), "RenoDraw", ref _ic96[1]);
X_9 = GetC(GV("window", ref _ic96[2]), "House3D", ref _ic96[3]);
if (!(Truthy(((((RD_8 is var _t97 && !Truthy(_t97) ? _t97 : GetC(RD_8, "PLUS8", ref _ic96[4])) is var _t98 && !Truthy(_t98) ? _t98 : GetC(RD_8, "H8", ref _ic96[5])) is var _t99 && !Truthy(_t99) ? _t99 : X_9) is var _t100 && !Truthy(_t100) ? _t100 : GetC(X_9, "K", ref _ic96[6]))))) {
Call(GV("setTimeout", ref _ic96[7]), V.Undef, boot_101.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS9", ref _ic96[8]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic96[9]);
{ V _t102 = K_10;
if (_t102.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t102));
{ V _t103 = Get(_t102, "solid");
solid_11 = _t103; }
{ V _t104 = Get(_t102, "box");
box_12 = _t104; }
{ V _t105 = Get(_t102, "cyl");
cyl_13 = _t105; }
{ V _t106 = Get(_t102, "ball");
ball_14 = _t106; }
{ V _t107 = Get(_t102, "arcW");
arcW_15 = _t107; }
{ V _t108 = Get(_t102, "prism");
prism_16 = _t108; }
{ V _t109 = Get(_t102, "prismZ");
prismZ_17 = _t109; }
{ V _t110 = Get(_t102, "f1");
f1_18 = _t110; } }
{ V _t111 = GetC(RD_8, "H3", ref _ic96[10]);
if (_t111.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t111));
{ V _t112 = Get(_t111, "rep");
rep_19 = _t112; }
{ V _t113 = Get(_t111, "rng");
rng_20 = _t113; }
{ V _t114 = Get(_t111, "n4");
n4_21 = _t114; }
{ V _t115 = Get(_t111, "P2");
P2_22 = _t115; }
{ V _t116 = Get(_t111, "planeH");
planeH_23 = _t116; }
{ V _t117 = Get(_t111, "plane");
plane_24 = _t117; }
{ V _t118 = Get(_t111, "planeX");
planeX_25 = _t118; }
{ V _t119 = Get(_t111, "an");
an_26 = _t119; }
{ V _t120 = Get(_t111, "BLUR");
BLUR_27 = _t120; }
{ V _t121 = Get(_t111, "bbOf");
bbOf_28 = _t121; }
{ V _t122 = Get(_t111, "mt");
mt_29 = _t122; }
{ V _t123 = Get(_t111, "wd");
wd_30 = _t123; }
{ V _t124 = Get(_t111, "cer");
cer_31 = _t124; }
{ V _t125 = Get(_t111, "pt");
pt_32 = _t125; }
{ V _t126 = Get(_t111, "tex");
tex_33 = _t126; } }
{ V _t127 = GetC(RD_8, "H7", ref _ic96[11]);
if (_t127.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t127));
{ V _t128 = Get(_t127, "atV");
atV_34 = _t128; }
{ V _t129 = Get(_t127, "once");
once_35 = _t129; }
{ V _t130 = Get(_t127, "onceT");
onceT_36 = _t130; }
{ V _t131 = Get(_t127, "G");
G_37 = _t131; }
{ V _t132 = Get(_t127, "L");
L_38 = _t132; }
{ V _t133 = Get(_t127, "ellPts");
ellPts_39 = _t133; }
{ V _t134 = Get(_t127, "lp");
lp_40 = _t134; }
{ V _t135 = Get(_t127, "sp");
sp_41 = _t135; }
{ V _t136 = Get(_t127, "quad");
quad_42 = _t136; }
{ V _t137 = Get(_t127, "planeT");
planeT_43 = _t137; }
{ V _t138 = Get(_t127, "facing");
facing_44 = _t138; }
{ V _t139 = Get(_t127, "tube");
tube_45 = _t139; }
{ V _t140 = Get(_t127, "curve");
curve_46 = _t140; }
{ V _t141 = Get(_t127, "water");
water_47 = _t141; }
{ V _t142 = Get(_t127, "WP");
WP_48 = _t142; }
{ V _t143 = Get(_t127, "WDEF");
WDEF_49 = _t143; }
{ V _t144 = Get(_t127, "FDEF");
FDEF_50 = _t144; }
{ V _t145 = Get(_t127, "smoke");
smoke_51 = _t145; }
{ V _t146 = Get(_t127, "glowE");
glowE_52 = _t146; }
{ V _t147 = Get(_t127, "isPlay");
isPlay_53 = _t147; }
{ V _t148 = Get(_t127, "stream");
stream_54 = _t148; }
{ V _t149 = Get(_t127, "flames");
flames_55 = _t149; } }
{ V _t150 = GetC(RD_8, "H8", ref _ic96[12]);
if (_t150.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t150));
{ V _t151 = Get(_t150, "fb");
fb_56 = _t151; }
{ V _t152 = Get(_t150, "kOf");
kOf_57 = _t152; }
{ V _t153 = Get(_t150, "LEAF");
LEAF_58 = _t153; }
{ V _t154 = Get(_t150, "LEAFT");
LEAFT_59 = _t154; }
{ V _t155 = Get(_t150, "sprinkle");
sprinkle_60 = _t155; }
{ V _t156 = Get(_t150, "sway");
sway_61 = _t156; }
{ V _t157 = Get(_t150, "flower5");
flower5_62 = _t157; } }
N_63 = GetC(RD_8, "N", ref _ic96[13]);
PI_64 = System.Math.PI;
GOLD_65 = ((V)("#e2b14a"));
CH_66 = ((V)("#d5dde2"));
B_67 = Fn((V _arrowThis165, int _argc158, V b_164, V _a161, V _a162, V _a163, V[] _rest159) => {
return ((V)((Truthy(b_164) ? string.Concat(" begin=\"", ToStr(Call(n4_21, V.Undef, b_164)), "s\"") : "")));
}, 1, "", true);
amo_68 = Fn((V _arrowThis176, int _argc166, V path_172, V d_173, V b_174, V rot_175, V[] _rest167) => {
return ((V)(string.Concat("<animateMotion dur=\"", ToStr(Call(n4_21, V.Undef, d_173)), "s\"", ToStr(Call(B_67, V.Undef, b_174)), " repeatCount=\"indefinite\"", (Truthy(rot_175) ? " rotate=\"auto\"" : ""), " path=\"", ToStr(path_172), "\"/>")));
}, 4, "", true);
amoK_69 = Fn((V _arrowThis187, int _argc177, V path_183, V d_184, V kt_185, V b_186, V[] _rest178) => {
return ((V)(string.Concat("<animateMotion dur=\"", ToStr(Call(n4_21, V.Undef, d_184)), "s\"", ToStr(Call(B_67, V.Undef, b_186)), " repeatCount=\"indefinite\" keyPoints=\"", ToStr(GetI(kt_185, 0)), "\" keyTimes=\"", ToStr(GetI(kt_185, 1)), "\" calcMode=\"linear\" path=\"", ToStr(path_183), "\"/>")));
}, 4, "", true);
pathOf_70 = Fn((V _arrowThis196, int _argc188, V p_194, V pts_195, V _a192, V _a193, V[] _rest189) => {
MC[] _mc205 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_195, "map", ref _mc205[0], Fn((V _arrowThis204, int _argc197, V q_203, V _a200, V _a201, V _a202, V[] _rest198) => {
return Call(P2_22, V.Undef, CallSpread1(p_194, V.Undef, q_203));
}, 1, "", true)), "join", ref _mc205[1], ((V)("L")))).End()));
}, 2, "", true);
arc3_71 = Fn((V _arrowThis216, int _argc206, V a_212, V b_213, V h_214, V n_215, V[] _rest207) => {
return Call(rep_19, V.Undef, Add(n_215, ((V)(1D))), FnTup((V _arrowThis224, int _argc217, V i_223, V _a220, V _a221, V _a222, V[] _rest218) => {
double t_225 = 0;
t_225 = (ToNum(i_223) / ToNum(n_215));
return new Tup(Add(GetI(a_212, 0), ((V)(((ToNum(GetI(b_213, 0)) - ToNum(GetI(a_212, 0))) * t_225)))), Add(Add(GetI(a_212, 1), ((V)(((ToNum(GetI(b_213, 1)) - ToNum(GetI(a_212, 1))) * t_225)))), ((V)((((ToNum(h_214) * 4D) * t_225) * (1D - t_225))))), Add(GetI(a_212, 2), ((V)(((ToNum(GetI(b_213, 2)) - ToNum(GetI(a_212, 2))) * t_225)))));
return default;
}, 1, "", true));
}, 4, "", true);
at_72 = Fn((V _arrowThis239, int _argc226, V p_232, V k_233, V x_234, V y_235, V[] _rest227) => {
V z_236 = default;
V s_237 = default;
V body_238 = default;
z_236 = (_argc226 > 4 ? _rest227[0] : V.Undef);
s_237 = (_argc226 > 5 ? _rest227[1] : V.Undef);
body_238 = (_argc226 > 6 ? _rest227[2] : V.Undef);
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, Call(p_232, V.Undef, x_234, y_235, z_236))), ") scale(", ToStr(Call(n4_21, V.Undef, ((V)((ToNum(k_233) * ToNum((s_237 is var _t240 && Truthy(_t240) ? _t240 : ((V)(1D))))))))), ")\">", ToStr(body_238), "</g>")));
}, 7, "", true);
PLATE_73 = Fn((V _arrowThis249, int _argc241, V r_247, V inner_248, V _a245, V _a246, V[] _rest242) => {
return ((V)(string.Concat("<ellipse cy=\"0.3\" rx=\"", ToStr(Add(r_247, ((V)(0.6)))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(Add(r_247, ((V)(0.6)))) * 0.5))))), "\" fill=\"#000000\" opacity=\"0.15\"/><ellipse rx=\"", ToStr(r_247), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_247) * 0.5))))), "\" fill=\"#fbfaf6\" stroke=\"#c9c3b6\" stroke-width=\"0.3\"/><ellipse rx=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_247) * 0.72))))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_247) * 0.36))))), "\" fill=\"#f1eee6\"/>", ToStr((inner_248 is var _t250 && Truthy(_t250) ? _t250 : ((V)("")))))));
}, 2, "", true);
GLASS_74 = Fn((V _arrowThis259, int _argc251, V col_257, V h_258, V _a255, V _a256, V[] _rest252) => {
h_258 = (h_258 is var _t260 && Truthy(_t260) ? _t260 : ((V)(6D)));
return ((V)(string.Concat("<ellipse cy=\"0.2\" rx=\"2\" ry=\"0.8\" fill=\"#000000\" opacity=\"0.15\"/><path d=\"M-1.8 ", NumStr((-ToNum(h_258))), "H1.8L1.5 0H-1.5Z\" fill=\"", ToStr(col_257), "\" opacity=\"0.85\"/><path d=\"M-1.8 ", NumStr((-ToNum(h_258))), "H1.8L1.5 0H-1.5Z\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"0.8\"/><ellipse cy=\"", NumStr((-ToNum(h_258))), "\" rx=\"1.8\" ry=\"0.6\" fill=\"#ffffff\" opacity=\"0.5\"/><path d=\"M-1 ", NumStr(((-ToNum(h_258)) + 1D)), "V-1\" stroke=\"#ffffff\" stroke-width=\"0.4\" opacity=\"0.6\"/>")));
return default;
}, 2, "", true);
WINE_75 = Fn((V _arrowThis268, int _argc261, V col_267, V _a264, V _a265, V _a266, V[] _rest262) => {
return ((V)(string.Concat("<ellipse cy=\"0.2\" rx=\"1.6\" ry=\"0.6\" fill=\"#000000\" opacity=\"0.15\"/><path d=\"M-1.4 0H1.4M0 0V-3.4\" stroke=\"#e8f4f8\" stroke-width=\"0.5\"/><path d=\"M-1.8 -7.6Q-1.8 -3.4 0 -3.4Q1.8 -3.4 1.8 -7.6Z\" fill=\"#e8f4f8\" opacity=\"0.5\"/><path d=\"M-1.6 -6Q-1.4 -3.8 0 -3.8Q1.4 -3.8 1.6 -6Z\" fill=\"", ToStr(col_267), "\"/>")));
}, 1, "", true);
BOTTLE_76 = Fn((V _arrowThis277, int _argc269, V col_275, V lab_276, V _a273, V _a274, V[] _rest270) => {
return ((V)(string.Concat("<ellipse cy=\"0.2\" rx=\"1.8\" ry=\"0.7\" fill=\"#000000\" opacity=\"0.18\"/><path d=\"M-1.6 0V-6Q-1.6 -7.6 -0.6 -8.4V-11H0.6V-8.4Q1.6 -7.6 1.6 -6V0Z\" fill=\"", ToStr(col_275), "\"/><rect x=\"-1.6\" y=\"-5\" width=\"3.2\" height=\"2.6\" fill=\"", ToStr((lab_276 is var _t278 && Truthy(_t278) ? _t278 : ((V)("#f4efe6")))), "\"/><path d=\"M-0.9 -7.6V-1\" stroke=\"#ffffff\" stroke-width=\"0.4\" opacity=\"0.5\"/><rect x=\"-0.7\" y=\"-11.6\" width=\"1.4\" height=\"0.8\" fill=\"#c9a24a\"/>")));
}, 2, "", true);
CANDLE_77 = Fn((V _arrowThis286, int _argc279, V b_285, V _a282, V _a283, V _a284, V[] _rest280) => {
return ((V)(string.Concat("<rect x=\"-1\" y=\"-5\" width=\"2\" height=\"5\" rx=\"0.4\" fill=\"#fbf6e8\"/><ellipse cy=\"-6.4\" rx=\"0.7\" ry=\"1.4\" fill=\"#ffd27a\">", ToStr(Call(an_26, V.Undef, ((V)("ry")), ((V)("1.2;1.6;1.3;1.5;1.2")), ((V)(0.9)), b_285)), "</ellipse><ellipse cy=\"-6.2\" rx=\"0.3\" ry=\"0.6\" fill=\"#ffffff\"/><circle cy=\"-6\" r=\"3\" fill=\"url(#f7g)\" opacity=\"0.7\"/>")));
}, 1, "", true);
BOWL_78 = Fn((V _arrowThis295, int _argc287, V r_293, V cols_294, V _a291, V _a292, V[] _rest288) => {
MC[] _mc305 = _mc;
return ((V)(string.Concat("<ellipse cy=\"0.4\" rx=\"", ToStr(Add(r_293, ((V)(0.5)))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_293) * 0.42))))), "\" fill=\"#000000\" opacity=\"0.15\"/><path d=\"M", NumStr((-ToNum(r_293))), " -1Q", NumStr((-ToNum(r_293))), " ", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_293) * 0.55))))), " 0 ", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_293) * 0.55))))), "Q", ToStr(r_293), " ", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_293) * 0.55))))), " ", ToStr(r_293), " -1Z\" fill=\"#f4efe6\" stroke=\"#c9c3b6\" stroke-width=\"0.3\"/>", ToStr(InvokeC(InvokeC(cols_294, "map", ref _mc305[2], Fn((V _arrowThis304, int _argc296, V c_302, V i_303, V _a300, V _a301, V[] _rest297) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_18, V.Undef, ((V)(((((ToNum(i_303) % 3D) - 1D) * ToNum(r_293)) * 0.42))))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, ((V)(((-1.6) - (System.Math.Floor((ToNum(i_303) / 3D)) * 1.4)))))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_293) * 0.32))))), "\" fill=\"", ToStr(c_302), "\"/><circle cx=\"", ToStr(Call(f1_18, V.Undef, ((V)((((((ToNum(i_303) % 3D) - 1D) * ToNum(r_293)) * 0.42) - (ToNum(r_293) * 0.1)))))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, ((V)(((-1.9) - (System.Math.Floor((ToNum(i_303) / 3D)) * 1.4)))))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_293) * 0.1))))), "\" fill=\"#ffffff\" opacity=\"0.5\"/>")));
}, 2, "", true)), "join", ref _mc305[3], ((V)("")))))));
}, 2, "", true);
SALAD_79 = Fn((V _arrowThis313, int _argc306, V r_312, V _a309, V _a310, V _a311, V[] _rest307) => {
return Call(BOWL_78, V.Undef, r_312, Arr(((V)("#7ac050")), ((V)("#9ad86a")), ((V)("#e8343c")), ((V)("#5aa844")), ((V)("#f2c14a")), ((V)("#7ac050"))));
}, 1, "", true);
BURGERS_80 = ((V)(string.Concat(ToStr(Call(PLATE_73, V.Undef, ((V)(6D)), InvokeC(InvokeC(Arr(Arr(((V)((-2.4))), ((V)((-0.6)))), Arr(((V)(2.2)), ((V)(0.4))), Arr(((V)(0D)), ((V)((-1.6))))), "map", ref _mc326[4], Fn((V _arrowThis325, int _argc314, V _a316, V _a317, V _a318, V _a319, V[] _rest315) => {
V x_322 = default;
V y_324 = default;
{ V _t320 = ListOf(_a316);
{ V _t321 = GetIdx(_t320, 0D);
x_322 = _t321; }
{ V _t323 = GetIdx(_t320, 1D);
y_324 = _t323; }
}
return ((V)(string.Concat("<g transform=\"translate(", ToStr(x_322), " ", ToStr(y_324), ")\"><ellipse rx=\"2.2\" ry=\"1.1\" fill=\"#7a4a2a\"/><ellipse cy=\"-0.6\" rx=\"2.3\" ry=\"1.2\" fill=\"#d89a4a\"/><ellipse cy=\"-0.9\" rx=\"1.2\" ry=\"0.4\" fill=\"#f2c47a\" opacity=\"0.7\"/><path d=\"M-2.1 0H2.1\" stroke=\"#5aa844\" stroke-width=\"0.4\"/></g>")));
}, 1, "", true)), "join", ref _mc326[5], ((V)(""))))), "")));
MELON_81 = ((V)(string.Concat(ToStr(Call(PLATE_73, V.Undef, ((V)(6D)), InvokeC(InvokeC(Arr(((V)((-2.4))), ((V)(0D)), ((V)(2.4))), "map", ref _mc326[6], Fn((V _arrowThis335, int _argc327, V x_333, V i_334, V _a331, V _a332, V[] _rest328) => {
return ((V)(string.Concat("<path d=\"M", NumStr((ToNum(x_333) - 2D)), " 0.6Q", ToStr(x_333), " -3.2 ", ToStr(Add(x_333, ((V)(2D)))), " 0.6Z\" fill=\"#e8344a\" transform=\"rotate(", NumStr(((ToNum(i_334) - 1D) * 8D)), " ", ToStr(x_333), " 0)\"/><path d=\"M", NumStr((ToNum(x_333) - 2D)), " 0.6Q", ToStr(x_333), " 1.1 ", ToStr(Add(x_333, ((V)(2D)))), " 0.6\" stroke=\"#3f8a34\" stroke-width=\"0.7\" fill=\"none\"/><circle cx=\"", NumStr((ToNum(x_333) - 0.4)), "\" cy=\"-0.6\" r=\"0.18\" fill=\"#1d1e22\"/><circle cx=\"", ToStr(Add(x_333, ((V)(0.5)))), "\" cy=\"-0.2\" r=\"0.18\" fill=\"#1d1e22\"/>")));
}, 2, "", true)), "join", ref _mc326[7], ((V)(""))))), "")));
CHICKEN_82 = ((V)(string.Concat(ToStr(Call(PLATE_73, V.Undef, ((V)(7D)), ((V)("<ellipse cy=\"-1.2\" rx=\"4.4\" ry=\"2.4\" fill=\"#c8782e\"/><ellipse cx=\"-1\" cy=\"-2\" rx=\"2.4\" ry=\"1\" fill=\"#e8a24a\" opacity=\"0.8\"/><path d=\"M3.6 -1.4Q6 -2 6 -0.6\" stroke=\"#c8782e\" stroke-width=\"1.2\" stroke-linecap=\"round\" fill=\"none\"/><circle cx=\"6.2\" cy=\"-0.6\" r=\"0.6\" fill=\"#fbf6e8\"/><circle cx=\"-3\" cy=\"0.6\" r=\"0.7\" fill=\"#5aa844\"/><circle cx=\"3\" cy=\"0.8\" r=\"0.6\" fill=\"#e8343c\"/>")))), "")));
BREAD_83 = ((V)(string.Concat("<ellipse cy=\"0.3\" rx=\"5\" ry=\"1.4\" fill=\"#000000\" opacity=\"0.15\"/><rect x=\"-5.4\" y=\"-0.4\" width=\"10.8\" height=\"1.2\" rx=\"0.4\" fill=\"#a8743a\"/><path d=\"M-4.4 -0.4Q-4.4 -3.4 0 -3.6Q4.4 -3.4 4.4 -0.4Z\" fill=\"#d8954a\"/>", ToStr(InvokeC(InvokeC(Arr(((V)((-2.4))), ((V)(0D)), ((V)(2.4))), "map", ref _mc326[8], Fn((V _arrowThis343, int _argc336, V x_342, V _a339, V _a340, V _a341, V[] _rest337) => {
return ((V)(string.Concat("<path d=\"M", NumStr((ToNum(x_342) - 0.8)), " -2.6L", ToStr(Add(x_342, ((V)(0.8)))), " -1.4\" stroke=\"#f2c47a\" stroke-width=\"0.4\"/>")));
}, 1, "", true)), "join", ref _mc326[9], ((V)("")))))));
SUSHI_84 = ((V)(string.Concat(ToStr(Call(PLATE_73, V.Undef, ((V)(6.4)), InvokeC(InvokeC(Arr(((V)((-3D))), ((V)((-1D))), ((V)(1D)), ((V)(3D))), "map", ref _mc326[10], Fn((V _arrowThis352, int _argc344, V x_350, V i_351, V _a348, V _a349, V[] _rest345) => {
return ((V)(string.Concat("<g transform=\"translate(", ToStr(x_350), " ", NumStr((NumTruthy((ToNum(i_351) % 2D)) ? 0.6 : (-0.6))), ")\"><ellipse rx=\"1.1\" ry=\"0.7\" fill=\"#1d2a1d\"/><ellipse cy=\"-0.4\" rx=\"0.9\" ry=\"0.5\" fill=\"#fbfaf6\"/><ellipse cy=\"-0.5\" rx=\"0.5\" ry=\"0.3\" fill=\"", ToStr(GetK(Arr(((V)("#ff7a5a")), ((V)("#ffb347")), ((V)("#e8344a")), ((V)("#7ac050"))), i_351)), "\"/></g>")));
}, 2, "", true)), "join", ref _mc326[11], ((V)(""))))), "")));
CHEESE_85 = ((V)(string.Concat("<ellipse cy=\"0.3\" rx=\"6\" ry=\"2.6\" fill=\"#000000\" opacity=\"0.15\"/><rect x=\"-6\" y=\"-2.2\" width=\"12\" height=\"4.4\" rx=\"1\" fill=\"#b98a52\" stroke=\"#7a5430\" stroke-width=\"0.3\"/><path d=\"M-4.4 -1L-1.4 -1.6L-2 0.6Z\" fill=\"#f2c14a\"/><path d=\"M-0.6 0.6L2 -1.4L2.6 0.4Z\" fill=\"#f6e6b0\"/><circle cx=\"3.6\" cy=\"-0.6\" r=\"0.6\" fill=\"#7a2a5a\"/><circle cx=\"4.4\" cy=\"0.2\" r=\"0.6\" fill=\"#7a2a5a\"/><circle cx=\"3.8\" cy=\"0.6\" r=\"0.6\" fill=\"#9a3a6a\"/>", "")));
CROISS_86 = ((V)(string.Concat(ToStr(Call(PLATE_73, V.Undef, ((V)(4.6)), InvokeC(InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "map", ref _mc326[12], Fn((V _arrowThis360, int _argc353, V x_359, V _a356, V _a357, V _a358, V[] _rest354) => {
return ((V)(string.Concat("<path d=\"M", NumStr((ToNum(x_359) - 2D)), " 0.2Q", ToStr(x_359), " -2.6 ", ToStr(Add(x_359, ((V)(2D)))), " 0.2Q", ToStr(x_359), " -0.6 ", NumStr((ToNum(x_359) - 2D)), " 0.2Z\" fill=\"#d8954a\" stroke=\"#a8743a\" stroke-width=\"0.2\"/>")));
}, 1, "", true)), "join", ref _mc326[13], ((V)(""))))), "")));
COOKIES_87 = ((V)(string.Concat(ToStr(Call(PLATE_73, V.Undef, ((V)(4.4)), InvokeC(InvokeC(Arr(Arr(((V)((-1.6))), ((V)((-0.4)))), Arr(((V)(1.4)), ((V)((-0.2)))), Arr(((V)(0D)), ((V)((-1.4))))), "map", ref _mc326[14], Fn((V _arrowThis372, int _argc361, V _a363, V _a364, V _a365, V _a366, V[] _rest362) => {
V x_369 = default;
V y_371 = default;
{ V _t367 = ListOf(_a363);
{ V _t368 = GetIdx(_t367, 0D);
x_369 = _t368; }
{ V _t370 = GetIdx(_t367, 1D);
y_371 = _t370; }
}
return ((V)(string.Concat("<ellipse cx=\"", ToStr(x_369), "\" cy=\"", ToStr(y_371), "\" rx=\"1.5\" ry=\"0.8\" fill=\"#c88a4a\"/><circle cx=\"", NumStr((ToNum(x_369) - 0.4)), "\" cy=\"", NumStr((ToNum(y_371) - 0.2)), "\" r=\"0.25\" fill=\"#4a2a18\"/><circle cx=\"", ToStr(Add(x_369, ((V)(0.5)))), "\" cy=\"", ToStr(Add(y_371, ((V)(0.1)))), "\" r=\"0.25\" fill=\"#4a2a18\"/>")));
}, 1, "", true)), "join", ref _mc326[15], ((V)(""))))), "")));
PITCHER_88 = ((V)(string.Concat("<ellipse cy=\"0.3\" rx=\"2.8\" ry=\"1\" fill=\"#000000\" opacity=\"0.15\"/><path d=\"M-2.4 0V-7Q-2.4 -8.4 -1.6 -8.6H2L2.6 -9.4V-8Q2.4 -7 2.4 -6V0Z\" fill=\"#fff2a0\" opacity=\"0.85\"/><path d=\"M-2.4 -8.6H2\" stroke=\"#ffffff\" stroke-width=\"0.4\"/><path d=\"M2.4 -6.6Q4.6 -6 4 -3Q3.6 -1.6 2.4 -1.6\" stroke=\"#e8f4f8\" stroke-width=\"0.7\" fill=\"none\"/><circle cx=\"-0.8\" cy=\"-4\" r=\"0.9\" fill=\"#ffd23a\"/><circle cx=\"0.8\" cy=\"-6\" r=\"0.8\" fill=\"#ffffff\" opacity=\"0.6\"/>", "")));
SetC(N_63, "stump8", Fn((V _arrowThis380, int _argc373, V S_379, V _a376, V _a377, V _a378, V[] _rest374) => {
IC[] _ic402 = _ic;
double H_381 = 0;
double R0_382 = 0;
V D_383 = default;
H_381 = 22D;
R0_382 = 13D;
D_383 = Lit(ref _sh[0], _ln[0], ((V)(40D)), ((V)(40D)), ((V)(1D)), ((V)(H_381)), ((V)(16D)));
SetC(D_383, "build", Fn((V _arrowThis391, int _argc384, V P_390, V _a387, V _a388, V _a389, V[] _rest385) => {
MC[] _mc401 = _mc;
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(R0_382)), ((V)(H_381)), ((V)("#6a4a30")), Call(wd_30, V.Undef, Lit(ref _sh[1], _ln[1], ((V)(22D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.4))), Arr(((V)(2D)), ((V)(0D)), ((V)(1.15))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))), Arr(((V)((H_381 - 1D))), ((V)(0D)), ((V)(1D))), Arr(((V)(H_381)), ((V)(0D)), ((V)(0.97)))))))).Spread(InvokeC(Arr(((V)(0.4)), ((V)(2.2)), ((V)(4.1)), ((V)(5.5))), "map", ref _mc401[16], Fn((V _arrowThis400, int _argc392, V a_398, V i_399, V _a396, V _a397, V[] _rest393) => {
return Call(ball_14, V.Undef, ((V)(((FdLibm.Sin(ToNum(a_398)) * R0_382) * 1.2))), ((V)(0D)), ((V)(((FdLibm.Cos(ToNum(a_398)) * R0_382) * 1.2))), ((V)((4D - (ToNum(i_399) % 2D)))), ((V)("#5a3e28")), Call(wd_30, V.Undef, Lit(ref _sh[2], _ln[2], ((V)(1.4)), ((V)(0.6)), ((V)(3D)), ((V)(8D)), ((V)((-ToNum(a_398)))))));
}, 2, "", true))).V;
}, 1, "", true), ref _ic402[14]);
SetC(D_383, "fx", Fn((V _arrowThis410, int _argc403, V c_409, V _a406, V _a407, V _a408, V[] _rest404) => {
MC[] _mc442 = _mc;
IC[] _ic414 = _ic;
V p_411 = default;
V k_412 = default;
JsStrBuf f_413 = null;
p_411 = GetC(c_409, "p", ref _ic414[15]);
k_412 = GetC(c_409, "k", ref _ic414[16]);
f_413 = new JsStrBuf("");
Call(rep_19, V.Undef, ((V)(20D)), Fn((V _arrowThis422, int _argc415, V i_421, V _a418, V _a419, V _a420, V[] _rest416) => {
MC[] _mc433 = _mc;
double th_423 = 0;
V pts_424 = default;
th_423 = (((ToNum(i_421) / 20D) * 2D) * PI_64);
if (LtN(Call(facing_44, V.Undef, ((V)(th_423))), 0.05)) {
return default;
}
pts_424 = Call(rep_19, V.Undef, ((V)(6D)), Fn((V _arrowThis432, int _argc425, V j_431, V _a428, V _a429, V _a430, V[] _rest426) => {
return Call(p_411, V.Undef, ((V)(((R0_382 + 0.15) * FdLibm.Sin((th_423 + (FdLibm.Sin(ToNum(Add(j_431, i_421))) * 0.03)))))), ((V)((1.5 + ((ToNum(j_431) * (H_381 - 3D)) / 5D)))), ((V)(((R0_382 + 0.15) * FdLibm.Cos((th_423 + (FdLibm.Sin(ToNum(Add(j_431, i_421))) * 0.03)))))));
}, 1, "", true));
f_413.S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(pts_424, "map", ref _mc433[17], P2_22), "join", ref _mc433[18], ((V)("L")))), "\" fill=\"none\" stroke=\"", (NumTruthy((ToNum(i_421) % 2D)) ? "#3a2818" : "#8a6a4a"), "\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)(((NumTruthy((ToNum(i_421) % 2D)) ? 0.7 : 0.4) * ToNum(k_412)))))), "\" opacity=\"0.75\"/>"));
return default;
}, 1, "", true));
f_413.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_411, ((V)((H_381 + 0.05))))), "\"><circle r=\"", NumStr((R0_382 * 0.97)), "\" fill=\"#d8b07a\"/><circle r=\"", NumStr((R0_382 * 0.97)), "\" fill=\"none\" stroke=\"#7a5030\" stroke-width=\"1.2\"/>", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(6D)), Fn((V _arrowThis441, int _argc434, V i_440, V _a437, V _a438, V _a439, V[] _rest435) => {
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_18, V.Undef, ((V)((1.4 + (ToNum(i_440) * 1.8)))))), "\" fill=\"none\" stroke=\"#b08050\" stroke-width=\"0.35\" opacity=\"0.8\"/>")));
}, 1, "", true)), "join", ref _mc442[19], ((V)("")))), "<path d=\"M0 0L9 -4M0 0L-6 7\" stroke=\"#7a5030\" stroke-width=\"0.4\"/></g>"));
f_413.V(Add(Call(at_72, V.Undef, p_411, k_412, ((V)((-3D))), ((V)(H_381)), ((V)(2D)), ((V)(1D)), COOKIES_87), Call(at_72, V.Undef, p_411, k_412, ((V)(4.6)), ((V)(H_381)), ((V)((-2.4))), ((V)(1D)), ((V)(JsStrBuf.Begin().V(Call(GLASS_74, V.Undef, ((V)("#ffd86a")), ((V)(6D)))).S("<circle cx=\"1\" cy=\"-6.2\" r=\"0.9\" fill=\"#ffd23a\"/>").End())))));
return Lit(ref _sh[3], _ln[3], FDEF_50, ((V)(f_413.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_411, V.Undef, ((V)((-20D))), ((V)(0D)), ((V)((-20D)))), Call(p_411, V.Undef, ((V)(20D)), ((V)(0D)), ((V)(20D))), Call(p_411, V.Undef, ((V)((-20D))), ((V)(0D)), ((V)(20D))), Call(p_411, V.Undef, ((V)(20D)), ((V)(0D)), ((V)((-20D)))), Call(p_411, V.Undef, ((V)(0D)), ((V)((H_381 + 10D))), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic402[17]);
return D_383;
return default;
}, 1, "", true), ref _ic96[18]);
SetC(N_63, "mosaic8", Fn((V _arrowThis450, int _argc443, V S_449, V _a446, V _a447, V _a448, V[] _rest444) => {
IC[] _ic463 = _ic;
double H_451 = 0;
double R0_452 = 0;
V IR_453 = default;
V D_454 = default;
H_451 = 30D;
R0_452 = 20D;
IR_453 = ((V)("#1f2124"));
D_454 = Lit(ref _sh[4], _ln[4], ((V)(50D)), ((V)(50D)), ((V)(1D)), ((V)((H_451 + 1.4))), ((V)(26D)));
SetC(D_454, "build", Fn((V _arrowThis462, int _argc455, V P_461, V _a458, V _a459, V _a460, V[] _rest456) => {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(H_451)), ((V)(0D)), ((V)(R0_452)), ((V)(1.6)), ((V)("#e8e2d4")), Call(cer_31, V.Undef, Lit(ref _sh[5], _ln[5], ((V)(30D))))), Call(arcW_15, V.Undef, ((V)(0D)), ((V)((H_451 - 0.4))), ((V)(0D)), ((V)((R0_452 + 0.8))), ((V)((R0_452 + 0.8))), ((V)(1.6)), ((V)(2.4)), ((V)(4.4)), ((V)((4.4 + (2D * PI_64)))), IR_453, Call(mt_29, V.Undef, Lit(ref _sh[6], _ln[6], ((V)(30D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(1.6)), ((V)((H_451 - 6D))), IR_453, Call(mt_29, V.Undef, Lit(ref _sh[7], _ln[7], ((V)(10D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(18D)), ((V)(0D)), ((V)(2.6)), ((V)(3D)), IR_453, Call(mt_29, V.Undef, Lit(ref _sh[8], _ln[8], ((V)(10D))))));
}, 1, "", true), ref _ic463[19]);
SetC(D_454, "fx", Fn((V _arrowThis471, int _argc464, V c_470, V _a467, V _a468, V _a469, V[] _rest465) => {
MC[] _mc539 = _mc;
IC[] _ic478 = _ic;
V p_472 = default;
V k_473 = default;
JsStrBuf f_474 = null;
JsStrBuf bk_475 = null;
JsStrBuf m_476 = null;
V C_477 = default;
p_472 = GetC(c_470, "p", ref _ic478[20]);
k_473 = GetC(c_470, "k", ref _ic478[21]);
f_474 = new JsStrBuf("");
bk_475 = new JsStrBuf("");
Call(rep_19, V.Undef, ((V)(3D)), Fn((V _arrowThis486, int _argc479, V i_485, V _a482, V _a483, V _a484, V[] _rest480) => {
MC[] _mc498 = _mc;
double th_487 = 0;
V pts_488 = default;
V s_489 = default;
th_487 = ((((ToNum(i_485) / 3D) * 2D) * PI_64) + 0.3);
pts_488 = InvokeC(Call(curve_46, V.Undef, Arr(((V)(0D)), ((V)(8D)), ((V)(0D))), Arr(((V)((FdLibm.Sin(th_487) * 10D))), ((V)(4D)), ((V)((FdLibm.Cos(th_487) * 10D)))), Arr(((V)((FdLibm.Sin(th_487) * 16D))), ((V)(0.6)), ((V)((FdLibm.Cos(th_487) * 16D)))), ((V)(6D))), "map", ref _mc498[20], Fn((V _arrowThis497, int _argc490, V q_496, V _a493, V _a494, V _a495, V[] _rest491) => {
return CallSpread1(p_472, V.Undef, q_496);
}, 1, "", true));
s_489 = Add(Call(tube_45, V.Undef, pts_488, ((V)(1.4)), k_473, IR_453, ((V)("#6a6e76"))), Call(tube_45, V.Undef, InvokeC(Call(rep_19, V.Undef, ((V)(8D)), FnTup((V _arrowThis514, int _argc507, V j_513, V _a510, V _a511, V _a512, V[] _rest508) => {
double a_515 = 0;
a_515 = (((ToNum(j_513) / 7D) * 1.6) * PI_64);
return new Tup(((V)((FdLibm.Sin(th_487) * (16D + (FdLibm.Cos(a_515) * 1.6))))), ((V)((2.6 + (FdLibm.Sin(a_515) * 1.6)))), ((V)((FdLibm.Cos(th_487) * (16D + (FdLibm.Cos(a_515) * 1.6))))));
return default;
}, 1, "", true)), "map", ref _mc498[21], Fn((V _arrowThis506, int _argc499, V q_505, V _a502, V _a503, V _a504, V[] _rest500) => {
return CallSpread1(p_472, V.Undef, q_505);
}, 1, "", true)), ((V)(0.6)), k_473, IR_453, ((V)("#6a6e76"))));
if (GtN(Call(facing_44, V.Undef, ((V)(th_487))), 0D)) {
f_474.V(s_489);
} else {
bk_475.V(s_489);
}
return default;
}, 1, "", true));
m_476 = new JsStrBuf(string.Concat("<circle r=\"", NumStr(R0_452), "\" fill=\"#efe8da\"/>"));
C_477 = Arr(((V)("#2a5aa8")), ((V)("#c4683a")), ((V)("#f2c14a")), ((V)("#fbfaf6")), ((V)("#2fa89a")));
InvokeC(Arr(Arr(((V)(3D)), ((V)(6D)), ((V)(0D))), Arr(((V)(7.4)), ((V)(12D)), ((V)(1D))), Arr(((V)(11.6)), ((V)(18D)), ((V)(2D))), Arr(((V)(15.8)), ((V)(24D)), ((V)(3D)))), "forEach", ref _mc539[22], Fn((V _arrowThis529, int _argc516, V _a518, V _a519, V _a520, V _a521, V[] _rest517) => {
V r_524 = default;
V n_526 = default;
V ri_528 = default;
{ V _t522 = ListOf(_a518);
{ V _t523 = GetIdx(_t522, 0D);
r_524 = _t523; }
{ V _t525 = GetIdx(_t522, 1D);
n_526 = _t525; }
{ V _t527 = GetIdx(_t522, 2D);
ri_528 = _t527; }
}
return Call(rep_19, V.Undef, n_526, Fn((V _arrowThis537, int _argc530, V i_536, V _a533, V _a534, V _a535, V[] _rest531) => {
double a_538 = 0;
a_538 = (((ToNum(i_536) / ToNum(n_526)) * 2D) * PI_64);
m_476.S(string.Concat("<rect x=\"-1.4\" y=\"-1.4\" width=\"2.8\" height=\"2.8\" rx=\"0.4\" fill=\"", ToStr(GetIdx(C_477, (ToNum(Add(i_536, ri_528)) % (SEqN(ri_528, 3D) ? 2D : 5D)))), "\" transform=\"translate(", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_524) * FdLibm.Cos(a_538)))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_524) * FdLibm.Sin(a_538)))))), ") rotate(", ToStr(Call(f1_18, V.Undef, ((V)((((a_538 * 180D) / PI_64) + 45D))))), ")\"/>"));
return default;
}, 1, "", true));
}, 1, "", true));
m_476.S(string.Concat("<circle r=\"1.8\" fill=\"#c4683a\"/><circle r=\"", NumStr((R0_452 - 0.3)), "\" fill=\"none\" stroke=\"#2a5aa8\" stroke-width=\"0.8\"/>"));
f_474.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_472, ((V)((H_451 + 1.65))))), "\">", m_476.Str, "</g>")).V(Call(at_72, V.Undef, p_472, k_473, ((V)((-6D))), ((V)((H_451 + 1.6))), ((V)(3D)), ((V)(1D)), CHEESE_85)).V(Call(at_72, V.Undef, p_472, k_473, ((V)(6D)), ((V)((H_451 + 1.6))), ((V)((-4D))), ((V)(1D)), CROISS_86)).V(Call(at_72, V.Undef, p_472, k_473, ((V)(2D)), ((V)((H_451 + 1.6))), ((V)(9D)), ((V)(1D)), Call(GLASS_74, V.Undef, ((V)("#d8b46a")), ((V)(6D))))).V(Call(at_72, V.Undef, p_472, k_473, ((V)((-2D))), ((V)((H_451 + 1.6))), ((V)((-9D))), ((V)(1D)), Call(GLASS_74, V.Undef, ((V)("#ffd86a")), ((V)(6D)))));
return Lit(ref _sh[9], _ln[9], FDEF_50, ((V)(bk_475.Str)), ((V)(f_474.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_472, V.Undef, ((V)((-24D))), ((V)(0D)), ((V)((-24D)))), Call(p_472, V.Undef, ((V)(24D)), ((V)(0D)), ((V)(24D))), Call(p_472, V.Undef, ((V)((-24D))), ((V)(0D)), ((V)(24D))), Call(p_472, V.Undef, ((V)(24D)), ((V)(0D)), ((V)((-24D)))), Call(p_472, V.Undef, ((V)(0D)), ((V)((H_451 + 12D))), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic463[22]);
return D_454;
return default;
}, 1, "", true), ref _ic96[23]);
SetC(N_63, "limeBench", Fn((V _arrowThis547, int _argc540, V S_546, V _a543, V _a544, V _a545, V[] _rest541) => {
MC[] _mc562 = _mc;
IC[] _ic581 = _ic;
V LS_548 = default;
double R0_549 = 0;
double A0_550 = 0;
double A1_551 = 0;
V D_552 = default;
LS_548 = ((V)("#ddd3bf"));
R0_549 = 60D;
A0_550 = (((-PI_64) / 2D) - 0.62);
A1_551 = (((-PI_64) / 2D) + 0.62);
D_552 = Lit(ref _sh[14], _ln[14], ((V)(90D)), ((V)(40D)), InvokeC(Arr(Lit(ref _sh[11], _ln[11], ((V)((-18D))), ((V)((-50D))), ((V)(18D))), Lit(ref _sh[12], _ln[12], ((V)(0D)), ((V)((-54D))), ((V)(18D))), Lit(ref _sh[13], _ln[13], ((V)(18D)), ((V)((-50D))), ((V)(18D)))), "map", ref _mc562[23], Fn((V _arrowThis560, int _argc553, V s_559, V _a556, V _a557, V _a558, V[] _rest554) => {
IC[] _ic561 = _ic;
return Lit(ref _sh[10], _ln[10], GetC(s_559, "x", ref _ic561[24]), Add(GetC(s_559, "z", ref _ic561[25]), ((V)(52D))), GetC(s_559, "h", ref _ic561[26]));
}, 1, "", true)));
SetC(D_552, "build", Fn((V _arrowThis570, int _argc563, V P_569, V _a566, V _a567, V _a568, V[] _rest564) => {
MC[] _mc580 = _mc;
return new ArrBuilder().Add(Call(arcW_15, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(60D)), ((V)((R0_549 + 6D))), ((V)((R0_549 + 6D))), ((V)(14D)), ((V)(4D)), ((V)(A0_550)), ((V)(A1_551)), LS_548, Call(pt_32, V.Undef, Lit(ref _sh[15], _ln[15], ((V)(10D)))))).Spread(InvokeC(Arr(((V)((-0.42))), ((V)(0D)), ((V)(0.42))), "map", ref _mc580[24], Fn((V _arrowThis578, int _argc571, V a_577, V _a574, V _a575, V _a576, V[] _rest572) => {
V t_579 = default;
t_579 = Add(((V)(((-PI_64) / 2D))), a_577);
return Call(box_12, V.Undef, ((V)(((R0_549 - 1D) * FdLibm.Cos(ToNum(t_579))))), ((V)(0D)), ((V)((60D + ((R0_549 - 1D) * FdLibm.Sin(ToNum(t_579)))))), ((V)(9D)), ((V)(14D)), ((V)(11D)), ((V)("#cfc4ae")), Call(pt_32, V.Undef, Lit(ref _sh[16], _ln[16], ((V)(1.2)), ((V)(((-ToNum(t_579)) - (PI_64 / 2D)))))));
return default;
}, 1, "", true))).V;
}, 1, "", true), ref _ic581[27]);
SetC(D_552, "fx", Fn((V _arrowThis589, int _argc582, V c_588, V _a585, V _a586, V _a587, V[] _rest583) => {
MC[] _mc605 = _mc;
IC[] _ic594 = _ic;
V p_590 = default;
V k_591 = default;
JsStrBuf f_592 = null;
V R_593 = default;
p_590 = GetC(c_588, "p", ref _ic594[28]);
k_591 = GetC(c_588, "k", ref _ic594[29]);
f_592 = new JsStrBuf("");
InvokeC(Arr(((V)((-0.42))), ((V)(0.42))), "forEach", ref _mc605[25], Fn((V _arrowThis602, int _argc595, V a_601, V _a598, V _a599, V _a600, V[] _rest596) => {
V t_603 = default;
V q_604 = default;
t_603 = Add(((V)(((-PI_64) / 2D))), a_601);
q_604 = Call(p_590, V.Undef, ((V)(((R0_549 + 4.6) * FdLibm.Cos(ToNum(t_603))))), ((V)(7D)), ((V)((60D + ((R0_549 + 4.6) * FdLibm.Sin(ToNum(t_603)))))));
f_592.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_604)), ") scale(", ToStr(Call(n4_21, V.Undef, k_591)), ")\"><path d=\"M-2.6 -4C-3.6 -1 -1 1 0 -1C1 1 3.6 -1 2.6 -4\" stroke=\"#a89a80\" stroke-width=\"0.5\" fill=\"none\"/><circle cy=\"2\" r=\"1\" fill=\"none\" stroke=\"#a89a80\" stroke-width=\"0.4\"/></g>"));
return default;
}, 1, "", true));
R_593 = Call(rng_20, V.Undef, ((V)("lich")));
Call(rep_19, V.Undef, ((V)(10D)), Fn((V _arrowThis613, int _argc606, V i_612, V _a609, V _a610, V _a611, V[] _rest607) => {
double t_614 = 0;
Tup q_615 = default;
t_614 = (A0_550 + (ToNum(Call(R_593, V.Undef)) * (A1_551 - A0_550)));
q_615 = CallT(p_590, V.Undef, ((V)(((R0_549 + 6.1) * FdLibm.Cos(t_614)))), ((V)((14.6 + (ToNum(Call(R_593, V.Undef)) * 3D)))), ((V)((60D + ((R0_549 + 6.1) * FdLibm.Sin(t_614))))));
f_592.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_18, V.Undef, q_615.Get(0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, q_615.Get(1))), "\" rx=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(Add(((V)(1D)), Call(R_593, V.Undef))) * ToNum(k_591)))))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.6 * ToNum(k_591)))))), "\" fill=\"", (NumTruthy((ToNum(i_612) % 2D)) ? "#9aa86a" : "#c8b86a"), "\" opacity=\"0.6\"/>"));
return default;
}, 1, "", true));
f_592.V(Add(Call(at_72, V.Undef, p_590, k_591, ((V)((-22D))), ((V)(18D)), ((V)((-1D))), ((V)(1D)), ((V)(JsStrBuf.Begin().S("<ellipse cy=\"0.3\" rx=\"6\" ry=\"1.6\" fill=\"#000000\" opacity=\"0.15\"/><path d=\"M-5 -5H5L4.2 0H-4.2Z\" fill=\"#c9965a\" stroke=\"#7a5430\" stroke-width=\"0.3\"/>").V(InvokeC(Call(rep_19, V.Undef, ((V)(3D)), Fn((V _arrowThis623, int _argc616, V j_622, V _a619, V _a620, V _a621, V[] _rest617) => {
return ((V)(string.Concat("<path d=\"M-4.8 ", NumStr(((-3.8) + (ToNum(j_622) * 1.4))), "H4.8\" stroke=\"#9a6a3a\" stroke-width=\"0.35\"/>")));
}, 1, "", true)), "join", ref _mc605[26], ((V)("")))).S("<path d=\"M-5 -5H5\" stroke=\"#e8343c\" stroke-width=\"0.8\"/><rect x=\"-5\" y=\"-5.6\" width=\"10\" height=\"1.4\" fill=\"url(#lb8g)\"/><path d=\"M-3.4 -5Q0 -11 3.4 -5\" stroke=\"#9a6a3a\" stroke-width=\"0.8\" fill=\"none\"/>").End()))), Call(at_72, V.Undef, p_590, k_591, ((V)(12D)), ((V)(18D)), ((V)((-1D))), ((V)(1D)), ((V)(JsStrBuf.Begin().S("<ellipse cy=\"0.3\" rx=\"6\" ry=\"2\" fill=\"#000000\" opacity=\"0.15\"/><rect x=\"-6\" y=\"-2\" width=\"12\" height=\"3.6\" rx=\"0.8\" fill=\"#c9a24a\"/><path d=\"M-3.4 0V-4Q-3.4 -6 -1 -6H0.6Q2 -6 2 -4V0Z\" fill=\"#fbfaf6\" stroke=\"#c9c3b6\" stroke-width=\"0.3\"/><path d=\"M2 -4.4Q4 -4.4 3.4 -2.4\" stroke=\"#fbfaf6\" stroke-width=\"0.8\" fill=\"none\"/><path d=\"M-3.4 -3H2\" stroke=\"#2a5aa8\" stroke-width=\"0.5\"/>").V(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Call(GLASS_74, V.Undef, ((V)("#c8782e")), ((V)(3D))), "replace", ref _mc605[27], NewRegExp(RX0, "<ellipse cy=\"0.2\"[^>]*\\/>", ""), ((V)(""))), "split", ref _mc605[28], ((V)(""))), "join", ref _mc605[29], ((V)(""))), "replace", ref _mc605[30], ((V)("M-1.8")), ((V)("M2.6"))), "replace", ref _mc605[31], ((V)("H1.8L1.5 0H-1.5Z")), ((V)("H6.2L5.9 0H3Z")))).End())))));
return Lit(ref _sh[17], _ln[17], InvokeC(Call(L_38, V.Undef, ((V)("lb8g")), Arr(Arr(((V)(0D)), ((V)("#e8343c"))), Arr(((V)(0.5)), ((V)("#ffffff"))), Arr(((V)(1D)), ((V)("#e8343c")))), ((V)("x1=\"0\" y1=\"0\" x2=\"0.2\" y2=\"0\""))), "replace", ref _mc605[32], ((V)("<linearGradient")), ((V)("<linearGradient spreadMethod=\"repeat\""))), ((V)(f_592.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_590, V.Undef, ((V)((-44D))), ((V)(0D)), ((V)((-16D)))), Call(p_590, V.Undef, ((V)(44D)), ((V)(0D)), ((V)((-16D)))), Call(p_590, V.Undef, ((V)((-48D))), ((V)(0D)), ((V)(16D))), Call(p_590, V.Undef, ((V)(48D)), ((V)(0D)), ((V)(16D))), Call(p_590, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D))), Call(p_590, V.Undef, ((V)((-22D))), ((V)(30D)), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic581[30]);
return D_552;
return default;
}, 1, "", true), ref _ic96[31]);
SetC(N_63, "picnic8", Fn((V _arrowThis631, int _argc624, V S_630, V _a627, V _a628, V _a629, V[] _rest625) => {
IC[] _ic682 = _ic;
V RW_632 = default;
V RW2_633 = default;
double W_634 = 0;
double TY_635 = 0;
V D_636 = default;
RW_632 = ((V)("#9a4a32"));
RW2_633 = ((V)("#b45a3c"));
W_634 = 46D;
TY_635 = 28D;
D_636 = Lit(ref _sh[22], _ln[22], ((V)(110D)), ((V)(76D)), ((V)((TY_635 + 2.6))), ((V)(70D)), Arr(Lit(ref _sh[18], _ln[18], ((V)((-16D))), ((V)(24D)), ((V)(17D))), Lit(ref _sh[19], _ln[19], ((V)(16D)), ((V)(24D)), ((V)(17D))), Lit(ref _sh[20], _ln[20], ((V)((-16D))), ((V)((-24D))), ((V)(17D))), Lit(ref _sh[21], _ln[21], ((V)(16D)), ((V)((-24D))), ((V)(17D)))));
SetC(D_636, "build", Fn((V _arrowThis644, int _argc637, V P_643, V _a640, V _a641, V _a642, V[] _rest638) => {
MC[] _mc672 = _mc;
V o_645 = default;
o_645 = Arr();
Call(rep_19, V.Undef, ((V)(5D)), Fn((V _arrowThis653, int _argc646, V i_652, V _a649, V _a650, V _a651, V[] _rest647) => {
MC[] _mc654 = _mc;
return PushC(o_645, ref _mc654[33], Call(box_12, V.Undef, ((V)(0D)), ((V)(TY_635)), ((V)(((-12D) + (ToNum(i_652) * 6D)))), ((V)((2D * W_634))), ((V)(2.6)), ((V)(5.4)), (NumTruthy((ToNum(i_652) % 2D)) ? RW_632 : RW2_633), Call(wd_30, V.Undef, Lit(ref _sh[23], _ln[23], ((V)(0.5))))));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc672[35], Fn((V _arrowThis662, int _argc655, V s_661, V _a658, V _a659, V _a660, V[] _rest656) => {
return Call(rep_19, V.Undef, ((V)(2D)), Fn((V _arrowThis670, int _argc663, V i_669, V _a666, V _a667, V _a668, V[] _rest664) => {
MC[] _mc671 = _mc;
return PushC(o_645, ref _mc671[34], Call(box_12, V.Undef, ((V)(0D)), ((V)(15D)), ((V)((ToNum(s_661) * (22D + (ToNum(i_669) * 5.6))))), ((V)(((2D * W_634) - 4D))), ((V)(2.4)), ((V)(5D)), (Truthy(i_669) ? RW_632 : RW2_633), Call(wd_30, V.Undef, Lit(ref _sh[24], _ln[24], ((V)(0.5))))));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(((V)(((-W_634) + 8D))), ((V)((W_634 - 8D)))), "forEach", ref _mc672[37], Fn((V _arrowThis680, int _argc673, V x_679, V _a676, V _a677, V _a678, V[] _rest674) => {
MC[] _mc681 = _mc;
InvokeC(o_645, "push", ref _mc681[36], Call(prism_16, V.Undef, ((V)((ToNum(x_679) - 1.6))), Add(x_679, ((V)(1.6))), Arr(Arr(((V)((-30D))), ((V)(0D))), Arr(((V)((-26D))), ((V)(0D))), Arr(((V)((-1.6))), ((V)(TY_635))), Arr(((V)(1.6)), ((V)(TY_635))), Arr(((V)(26D)), ((V)(0D))), Arr(((V)(30D)), ((V)(0D))), Arr(((V)(3D)), ((V)((TY_635 + 0.4)))), Arr(((V)((-3D))), ((V)((TY_635 + 0.4))))), RW_632, Call(wd_30, V.Undef, NewObj(0).V)), Call(box_12, V.Undef, x_679, ((V)(12.6)), ((V)(0D)), ((V)(3.4)), ((V)(2.4)), ((V)(60D)), RW_632, Call(wd_30, V.Undef, Lit(ref _sh[25], _ln[25], ((V)(0.4))))), Call(box_12, V.Undef, x_679, ((V)(20D)), ((V)(0D)), ((V)(3D)), ((V)(2D)), ((V)(30D)), RW_632, Call(wd_30, V.Undef, Lit(ref _sh[26], _ln[26], ((V)(0.3))))));
return default;
}, 1, "", true));
return o_645;
return default;
}, 1, "", true), ref _ic682[32]);
SetC(D_636, "fx", Fn((V _arrowThis690, int _argc683, V c_689, V _a686, V _a687, V _a688, V[] _rest684) => {
IC[] _ic694 = _ic;
V p_691 = default;
V k_692 = default;
JsStrBuf f_693 = null;
p_691 = GetC(c_689, "p", ref _ic694[33]);
k_692 = GetC(c_689, "k", ref _ic694[34]);
f_693 = JsStrBuf.Local("");
f_693.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_691, ((V)((TY_635 + 2.65))))), "\"><rect x=\"-26\" y=\"-11\" width=\"52\" height=\"22\" fill=\"url(#pc8g)\" opacity=\"0.92\"/><path d=\"M-26 -11H26M-26 11H26\" stroke=\"#ffffff\" stroke-width=\"0.4\" opacity=\"0.6\"/></g>"));
f_693.V(Add(Add(Add(Add(Add(Add(Call(at_72, V.Undef, p_691, k_692, ((V)((-16D))), ((V)((TY_635 + 2.6))), ((V)((-3D))), ((V)(1D)), MELON_81), Call(at_72, V.Undef, p_691, k_692, ((V)(6D)), ((V)((TY_635 + 2.6))), ((V)((-4D))), ((V)(1D)), BURGERS_80)), Call(at_72, V.Undef, p_691, k_692, ((V)(22D)), ((V)((TY_635 + 2.6))), ((V)(4D)), ((V)(1D)), PITCHER_88)), Call(at_72, V.Undef, p_691, k_692, ((V)((-2D))), ((V)((TY_635 + 2.6))), ((V)(6D)), ((V)(1D)), Call(BOWL_78, V.Undef, ((V)(4D)), Arr(((V)("#f2c14a")), ((V)("#f2c14a")), ((V)("#e8b03a")))))), Call(at_72, V.Undef, p_691, k_692, ((V)((-24D))), ((V)((TY_635 + 2.6))), ((V)(7D)), ((V)(1D)), Call(GLASS_74, V.Undef, ((V)("#fff2a0")), ((V)(5D))))), Call(at_72, V.Undef, p_691, k_692, ((V)(14D)), ((V)((TY_635 + 2.6))), ((V)(9D)), ((V)(1D)), Call(GLASS_74, V.Undef, ((V)("#fff2a0")), ((V)(5D))))), Call(at_72, V.Undef, p_691, k_692, ((V)(30D)), ((V)((TY_635 + 2.6))), ((V)((-6D))), ((V)(1D)), ((V)("<rect x=\"-1.2\" y=\"-8\" width=\"2.4\" height=\"8\" rx=\"0.8\" fill=\"#d8242c\"/><rect x=\"-0.5\" y=\"-9.6\" width=\"1\" height=\"1.6\" fill=\"#ffffff\"/><rect x=\"-1.2\" y=\"-5\" width=\"2.4\" height=\"1.6\" fill=\"#ffffff\"/>")))));
return Lit(ref _sh[27], _ln[27], ((V)(JsStrBuf.Begin().V(FDEF_50).S(string.Concat("<pattern id=\"pc8g\" width=\"4\" height=\"4\" patternUnits=\"userSpaceOnUse\"><rect width=\"4\" height=\"4\" fill=\"#fbfaf6\"/><rect width=\"2\" height=\"4\" fill=\"#e8343c\" opacity=\"0.55\"/><rect width=\"4\" height=\"2\" fill=\"#e8343c\" opacity=\"0.55\"/></pattern>", "")).End())), ((V)(f_693.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_691, V.Undef, ((V)(((-W_634) - 2D))), ((V)(0D)), ((V)((-34D)))), Call(p_691, V.Undef, ((V)((W_634 + 2D))), ((V)(0D)), ((V)(34D))), Call(p_691, V.Undef, ((V)(((-W_634) - 2D))), ((V)(0D)), ((V)(34D))), Call(p_691, V.Undef, ((V)((W_634 + 2D))), ((V)(0D)), ((V)((-34D)))), Call(p_691, V.Undef, ((V)(0D)), ((V)((TY_635 + 16D))), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic682[35]);
return D_636;
return default;
}, 1, "", true), ref _ic96[36]);
SetC(N_63, "teak8", Fn((V _arrowThis702, int _argc695, V S_701, V _a698, V _a699, V _a700, V[] _rest696) => {
IC[] _ic734 = _ic;
V TK_703 = default;
V TK2_704 = default;
double W_705 = 0;
double DZ_706 = 0;
double TY_707 = 0;
V D_708 = default;
TK_703 = ((V)("#8a5a34"));
TK2_704 = ((V)("#a46e40"));
W_705 = 78D;
DZ_706 = 20D;
TY_707 = 30D;
D_708 = Lit(ref _sh[28], _ln[28], ((V)(170D)), ((V)(56D)), ((V)((TY_707 + 4D))), ((V)(140D)));
SetC(D_708, "build", Fn((V _arrowThis716, int _argc709, V P_715, V _a712, V _a713, V _a714, V[] _rest710) => {
MC[] _mc725 = _mc;
return new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(TY_707)), ((V)(0D)), ((V)((2D * W_705))), ((V)(4D)), ((V)((2D * DZ_706))), TK2_704, Call(wd_30, V.Undef, Lit(ref _sh[29], _ln[29], ((V)(0.8)))))).Spread(InvokeC(Arr(((V)(((-W_705) + 10D))), ((V)((W_705 - 10D)))), "map", ref _mc725[38], Fn((V _arrowThis724, int _argc717, V x_723, V _a720, V _a721, V _a722, V[] _rest718) => {
return Call(box_12, V.Undef, x_723, ((V)(0D)), ((V)(0D)), ((V)(7D)), ((V)(TY_707)), ((V)(7D)), TK_703, Call(wd_30, V.Undef, Lit(ref _sh[30], _ln[30], ((V)(0.6)))));
}, 1, "", true))).Spread(InvokeC(Arr(((V)(((-W_705) + 10D))), ((V)((W_705 - 10D)))), "map", ref _mc725[39], Fn((V _arrowThis733, int _argc726, V x_732, V _a729, V _a730, V _a731, V[] _rest727) => {
return Call(box_12, V.Undef, x_732, ((V)(0D)), ((V)(0D)), ((V)(7D)), ((V)(3D)), ((V)(((2D * DZ_706) - 6D))), TK_703, Call(wd_30, V.Undef, Lit(ref _sh[31], _ln[31], ((V)(0.6)))));
}, 1, "", true))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(9D)), ((V)(0D)), ((V)(((2D * W_705) - 26D))), ((V)(4D)), ((V)(4D)), TK_703, Call(wd_30, V.Undef, Lit(ref _sh[32], _ln[32], ((V)(0.5)))))).V;
}, 1, "", true), ref _ic734[37]);
SetC(D_708, "fx", Fn((V _arrowThis742, int _argc735, V c_741, V _a738, V _a739, V _a740, V[] _rest736) => {
MC[] _mc758 = _mc;
IC[] _ic749 = _ic;
V p_743 = default;
V k_744 = default;
JsStrBuf f_745 = null;
V items_746 = default;
V deco_747 = default;
V cand_748 = default;
p_743 = GetC(c_741, "p", ref _ic749[38]);
k_744 = GetC(c_741, "k", ref _ic749[39]);
f_745 = new JsStrBuf("");
f_745.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_743, ((V)((TY_707 + 4.05))))), "\">", ToStr(InvokeC(InvokeC(Arr(((V)((-10D))), ((V)(0D)), ((V)(10D))), "map", ref _mc758[40], Fn((V _arrowThis757, int _argc750, V z_756, V _a753, V _a754, V _a755, V[] _rest751) => {
return ((V)(string.Concat("<path d=\"M", NumStr((-W_705)), " ", ToStr(z_756), "H", NumStr(W_705), "\" stroke=\"#5a3a1e\" stroke-width=\"0.4\" opacity=\"0.7\"/>")));
}, 1, "", true)), "join", ref _mc758[41], ((V)("")))), ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(9D)), Fn((V _arrowThis766, int _argc759, V i_765, V _a762, V _a763, V _a764, V[] _rest760) => {
return ((V)(string.Concat("<path d=\"M", NumStr((((-W_705) + 6D) + (ToNum(i_765) * 18D))), " ", NumStr((((-DZ_706) + 2D) + ((ToNum(i_765) % 3D) * 5D))), "q4 -0.6 8 0\" stroke=\"#6a4424\" stroke-width=\"0.3\" fill=\"none\" opacity=\"0.6\"/>")));
}, 1, "", true)), "join", ref _mc758[42], ((V)("")))), "<rect x=\"", NumStr(((-W_705) + 6D)), "\" y=\"-5\" width=\"", NumStr(((2D * W_705) - 12D)), "\" height=\"10\" fill=\"#e8dcc0\" opacity=\"0.92\"/><path d=\"M", NumStr(((-W_705) + 6D)), " -5H", NumStr((W_705 - 6D)), "M", NumStr(((-W_705) + 6D)), " 5H", NumStr((W_705 - 6D)), "\" stroke=\"#8a7a5a\" stroke-width=\"0.4\"/></g>"));
items_746 = Arr(Arr(((V)((-56D))), ((V)(2D)), CHICKEN_82, ((V)(1.1))), Arr(((V)((-34D))), ((V)((-8D))), Call(SALAD_79, V.Undef, ((V)(4.4))), ((V)(1D))), Arr(((V)((-14D))), ((V)(3D)), BREAD_83, ((V)(1.1))), Arr(((V)(8D)), ((V)((-6D))), Call(BOWL_78, V.Undef, ((V)(4.4)), Arr(((V)("#e8343c")), ((V)("#ff8a2a")), ((V)("#9ad86a")), ((V)("#7a2a5a")), ((V)("#f2c14a")))), ((V)(1D))), Arr(((V)(28D)), ((V)(4D)), CHEESE_85, ((V)(1D))), Arr(((V)(50D)), ((V)((-4D))), CHICKEN_82, ((V)(1D))));
deco_747 = Arr(Arr(((V)((-44D))), ((V)(10D)), Call(BOTTLE_76, V.Undef, ((V)("#3a1a24")))), Arr(((V)((-24D))), ((V)(11D)), Call(WINE_75, V.Undef, ((V)("#7a1a2a")))), Arr(((V)((-4D))), ((V)((-12D))), Call(WINE_75, V.Undef, ((V)("#7a1a2a")))), Arr(((V)(18D)), ((V)(12D)), Call(WINE_75, V.Undef, ((V)("#f2d27a")))), Arr(((V)(38D)), ((V)((-12D))), Call(BOTTLE_76, V.Undef, ((V)("#2f5a2a")))), Arr(((V)(62D)), ((V)(10D)), Call(WINE_75, V.Undef, ((V)("#7a1a2a")))));
cand_748 = Arr(Arr(((V)((-46D))), ((V)((-10D)))), Arr(((V)((-2D))), ((V)(10D))), Arr(((V)(40D)), ((V)(12D))));
InvokeC(InvokeC(InvokeC(InvokeC(items_746, "concat", ref _mc758[44], deco_747), "concat", ref _mc758[45], InvokeC(cand_748, "map", ref _mc758[43], Fn((V _arrowThis805, int _argc793, V _a795, V i_799, V _a797, V _a798, V[] _rest794) => {
V x_802 = default;
V z_804 = default;
{ V _t800 = ListOf(_a795);
{ V _t801 = GetIdx(_t800, 0D);
x_802 = _t801; }
{ V _t803 = GetIdx(_t800, 1D);
z_804 = _t803; }
}
return Arr(x_802, z_804, Call(CANDLE_77, V.Undef, ((V)(((-ToNum(i_799)) * 0.3)))), ((V)(1D)));
}, 2, "", true))), "sort", ref _mc758[46], Fn((V _arrowThis792, int _argc784, V a_790, V b_791, V _a788, V _a789, V[] _rest785) => {
return ((V)((((ToNum(GetI(a_790, 0)) * 0.5) + (ToNum(GetI(a_790, 1)) * 0.866)) - ((ToNum(GetI(b_791, 0)) * 0.5) + (ToNum(GetI(b_791, 1)) * 0.866)))));
}, 2, "", true)), "forEach", ref _mc758[47], Fn((V _arrowThis782, int _argc767, V _a769, V _a770, V _a771, V _a772, V[] _rest768) => {
V x_775 = default;
V z_777 = default;
V body_779 = default;
V s_781 = default;
{ V _t773 = ListOf(_a769);
{ V _t774 = GetIdx(_t773, 0D);
x_775 = _t774; }
{ V _t776 = GetIdx(_t773, 1D);
z_777 = _t776; }
{ V _t778 = GetIdx(_t773, 2D);
body_779 = _t778; }
{ V _t780 = GetIdx(_t773, 3D);
s_781 = _t780; }
}
return ((V)(f_745.V(Call(at_72, V.Undef, p_743, k_744, x_775, ((V)((TY_707 + 4D))), z_777, (s_781 is var _t783 && Truthy(_t783) ? _t783 : ((V)(1D))), body_779)).Str));
}, 1, "", true));
return Lit(ref _sh[33], _ln[33], FDEF_50, ((V)(f_745.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_743, V.Undef, ((V)(((-W_705) - 2D))), ((V)(0D)), ((V)(((-DZ_706) - 2D)))), Call(p_743, V.Undef, ((V)((W_705 + 2D))), ((V)(0D)), ((V)((DZ_706 + 2D)))), Call(p_743, V.Undef, ((V)(((-W_705) - 2D))), ((V)(0D)), ((V)((DZ_706 + 2D)))), Call(p_743, V.Undef, ((V)((W_705 + 2D))), ((V)(0D)), ((V)(((-DZ_706) - 2D)))), Call(p_743, V.Undef, ((V)(0D)), ((V)((TY_707 + 18D))), ((V)(0D))), Call(p_743, V.Undef, ((V)((-W_705))), ((V)((TY_707 + 18D))), ((V)(0D))), Call(p_743, V.Undef, ((V)(W_705)), ((V)((TY_707 + 18D))), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic734[40]);
return D_708;
return default;
}, 1, "", true), ref _ic96[41]);
SetC(N_63, "onyx8", Fn((V _arrowThis813, int _argc806, V S_812, V _a809, V _a810, V _a811, V[] _rest807) => {
IC[] _ic843 = _ic;
double W_814 = 0;
double DZ_815 = 0;
double TY_816 = 0;
V BR_817 = default;
V D_818 = default;
W_814 = 74D;
DZ_815 = 22D;
TY_816 = 30D;
BR_817 = ((V)("#8a6a3a"));
D_818 = Lit(ref _sh[35], _ln[35], ((V)(170D)), ((V)(60D)), ((V)((TY_816 + 4D))), ((V)(130D)), Fn((V _arrowThis825, int _argc819, V _a821, V _a822, V _a823, V _a824, V[] _rest820) => {
return Lit(ref _sh[34], _ln[34], ((V)(30D)), ((V)(90D)));
}, 0, "glow", true));
SetC(D_818, "build", Fn((V _arrowThis833, int _argc826, V P_832, V _a829, V _a830, V _a831, V[] _rest827) => {
MC[] _mc842 = _mc;
return new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(TY_816)), ((V)(0D)), ((V)((2D * W_814))), ((V)(4D)), ((V)((2D * DZ_815))), ((V)("#f2c47a")), Lit(ref _sh[36], _ln[36], ((V)("cer")), ((V)(1D)), ((V)(1D)), ((V)(1D))))).Spread(InvokeC(Arr(((V)(((-W_814) + 16D))), ((V)((W_814 - 16D)))), "map", ref _mc842[48], Fn((V _arrowThis841, int _argc834, V x_840, V _a837, V _a838, V _a839, V[] _rest835) => {
return Call(box_12, V.Undef, x_840, ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(TY_816)), ((V)(((2D * DZ_815) - 12D))), BR_817, Call(mt_29, V.Undef, Lit(ref _sh[37], _ln[37], ((V)(1D)), ((V)(1D)))));
}, 1, "", true))).Add(Call(cyl_13, V.Undef, ((V)((W_814 + 8D))), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(8D)), ((V)("#2a2b30")), Call(mt_29, V.Undef, Lit(ref _sh[38], _ln[38], ((V)(24D)), ((V)(1D)))))).V;
}, 1, "", true), ref _ic843[42]);
SetC(D_818, "fx", Fn((V _arrowThis851, int _argc844, V c_850, V _a847, V _a848, V _a849, V[] _rest845) => {
MC[] _mc894 = _mc;
IC[] _ic861 = _ic;
V p_852 = default;
V k_853 = default;
JsStrBuf f_854 = null;
JsStrBuf un_855 = null;
JsStrBuf o_856 = null;
V R_857 = default;
V Wt_858 = default;
V Wb_859 = default;
V items_860 = default;
p_852 = GetC(c_850, "p", ref _ic861[43]);
k_853 = GetC(c_850, "k", ref _ic861[44]);
f_854 = new JsStrBuf("");
un_855 = JsStrBuf.Local("");
o_856 = new JsStrBuf(string.Concat("<rect x=\"", NumStr((-W_814)), "\" y=\"", NumStr((-DZ_815)), "\" width=\"", NumStr((2D * W_814)), "\" height=\"", NumStr((2D * DZ_815)), "\" fill=\"url(#ox8)\"/>"));
R_857 = Call(rng_20, V.Undef, ((V)("onx")));
Call(rep_19, V.Undef, ((V)(9D)), Fn((V _arrowThis869, int _argc862, V i_868, V _a865, V _a866, V _a867, V[] _rest863) => {
double z_870 = 0;
z_870 = (((-DZ_815) + 3D) + (ToNum(Call(R_857, V.Undef)) * ((2D * DZ_815) - 6D)));
o_856.S(string.Concat("<path d=\"M", NumStr((-W_814)), " ", ToStr(Call(f1_18, V.Undef, ((V)(z_870)))), "Q", ToStr(Call(f1_18, V.Undef, ((V)(((-W_814) / 2D))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((z_870 + ((ToNum(Call(R_857, V.Undef)) - 0.5) * 10D)))))), " 0 ", ToStr(Call(f1_18, V.Undef, ((V)((z_870 + ((ToNum(Call(R_857, V.Undef)) - 0.5) * 6D)))))), "T", NumStr(W_814), " ", ToStr(Call(f1_18, V.Undef, ((V)((z_870 + ((ToNum(Call(R_857, V.Undef)) - 0.5) * 8D)))))), "\" stroke=\"", (NumTruthy((ToNum(i_868) % 2D)) ? "#fff6dc" : "#c8862e"), "\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, Add(((V)(0.4)), Call(R_857, V.Undef)))), "\" fill=\"none\" opacity=\"0.6\"/>"));
return default;
}, 1, "", true));
f_854.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_852, ((V)((TY_816 + 4.05))))), "\">", o_856.Str, "<rect x=\"", NumStr((-W_814)), "\" y=\"-3.4\" width=\"", NumStr((2D * W_814)), "\" height=\"6.8\" fill=\"#2a2b30\"/></g>"));
Wt_858 = Call(water_47, V.Undef, p_852, Lit(ref _sh[40], _ln[40], Lit(ref _sh[39], _ln[39], Arr(Arr(((V)(((-W_814) + 2D))), ((V)((-2.6)))), Arr(((V)((W_814 + 1D))), ((V)((-2.6)))), Arr(((V)((W_814 + 1D))), ((V)(2.6))), Arr(((V)(((-W_814) + 2D))), ((V)(2.6))))), ((V)((TY_816 + 3.4))), Arr(((V)("#1a6a7a")), ((V)("#2ab4c8")), ((V)("#9af0f8")), ((V)("#ffffff"))), ((V)(1D)), ((V)(6D)), ((V)(0.8))));
f_854.V(GetC(Wt_858, "svg", ref _ic861[45]));
f_854.V(Invoke(GetC(RD_8, "H7", ref _ic861[46]), "fall", p_852, k_853, Arr(Arr(((V)((W_814 + 1D))), ((V)((TY_816 + 3.4))), ((V)((-2.4)))), Arr(((V)((W_814 + 1D))), ((V)((TY_816 + 3.4))), ((V)(0D))), Arr(((V)((W_814 + 1D))), ((V)((TY_816 + 3.4))), ((V)(2.4)))), Arr(Arr(((V)((W_814 + 6D))), ((V)((TY_816 - 4D))), ((V)((-2.4)))), Arr(((V)((W_814 + 6D))), ((V)((TY_816 - 4D))), ((V)(0D))), Arr(((V)((W_814 + 6D))), ((V)((TY_816 - 4D))), ((V)(2.4)))), Arr(Arr(((V)((W_814 + 8D))), ((V)(8D)), ((V)((-3D)))), Arr(((V)((W_814 + 8D))), ((V)(8D)), ((V)(0D))), Arr(((V)((W_814 + 8D))), ((V)(8D)), ((V)(3D)))), Lit(ref _sh[41], _ln[41], ((V)(6D)), ((V)(8D)))));
Wb_859 = Call(water_47, V.Undef, p_852, Lit(ref _sh[45], _ln[45], Lit(ref _sh[42], _ln[42], ((V)((W_814 + 8D))), ((V)(8.6))), ((V)(7.6)), Lit(ref _sh[44], _ln[44], ((V)(8D)), Lit(ref _sh[43], _ln[43], ((V)((W_814 + 8D))), ((V)(8.6)))), GetC(WP_48, "lagoon", ref _ic861[47]), Arr(Arr(((V)((W_814 + 8D))), ((V)(0D)), ((V)(6D)), ((V)(1.3)), ((V)(0D)))), ((V)(2D))));
f_854.V(GetC(Wb_859, "svg", ref _ic861[48]));
items_860 = Arr(Arr(((V)((-54D))), ((V)((-12D))), SUSHI_84), Arr(((V)((-30D))), ((V)(12D)), Call(BOWL_78, V.Undef, ((V)(5D)), Arr(((V)("#ff8a2a")), ((V)("#e8343c")), ((V)("#9ad86a")), ((V)("#7a2a5a")), ((V)("#f2c14a")), ((V)("#ff8a2a"))))), Arr(((V)((-8D))), ((V)((-13D))), CHEESE_85), Arr(((V)(16D)), ((V)(12D)), SUSHI_84), Arr(((V)(40D)), ((V)((-12D))), Call(BOWL_78, V.Undef, ((V)(4.6)), Arr(((V)("#f2c14a")), ((V)("#e8343c")), ((V)("#7a2a5a"))))), Arr(((V)((-44D))), ((V)(13D)), Call(WINE_75, V.Undef, ((V)("#f2d27a")))), Arr(((V)((-20D))), ((V)((-11D))), Call(WINE_75, V.Undef, ((V)("#f2d27a")))), Arr(((V)(4D)), ((V)(13D)), Call(WINE_75, V.Undef, ((V)("#f2d27a")))), Arr(((V)(28D)), ((V)((-13D))), Call(WINE_75, V.Undef, ((V)("#f2d27a")))), Arr(((V)(56D)), ((V)(12D)), Call(CANDLE_77, V.Undef, ((V)(0D)))), Arr(((V)((-62D))), ((V)(10D)), Call(CANDLE_77, V.Undef, ((V)((-0.5))))));
InvokeC(InvokeC(items_860, "sort", ref _mc894[49], Fn((V _arrowThis893, int _argc885, V a_891, V b_892, V _a889, V _a890, V[] _rest886) => {
return ((V)((((ToNum(GetI(a_891, 0)) * 0.5) + (ToNum(GetI(a_891, 1)) * 0.866)) - ((ToNum(GetI(b_892, 0)) * 0.5) + (ToNum(GetI(b_892, 1)) * 0.866)))));
}, 2, "", true)), "forEach", ref _mc894[50], Fn((V _arrowThis884, int _argc871, V _a873, V _a874, V _a875, V _a876, V[] _rest872) => {
V x_879 = default;
V z_881 = default;
V body_883 = default;
{ V _t877 = ListOf(_a873);
{ V _t878 = GetIdx(_t877, 0D);
x_879 = _t878; }
{ V _t880 = GetIdx(_t877, 1D);
z_881 = _t880; }
{ V _t882 = GetIdx(_t877, 2D);
body_883 = _t882; }
}
return ((V)(f_854.V(Call(at_72, V.Undef, p_852, k_853, x_879, ((V)((TY_816 + 4D))), z_881, ((V)(1D)), body_883)).Str));
}, 1, "", true));
un_855.V(Call(glowE_52, V.Undef, p_852, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_814 + 10D))), ((V)((DZ_815 + 14D))), ((V)("#ffc870")), ((V)(0.4)), ((V)(1D))));
return Lit(ref _sh[46], _ln[46], Add(Add(Add(Add(WDEF_49, FDEF_50), GetC(Wt_858, "defs", ref _ic861[49])), GetC(Wb_859, "defs", ref _ic861[50])), Call(G_37, V.Undef, ((V)("ox8")), Arr(Arr(((V)(0D)), ((V)("#fff2c8"))), Arr(((V)(0.45)), ((V)("#f8c870"))), Arr(((V)(1D)), ((V)("#d8862e")))), ((V)("cx=\"50%\" cy=\"50%\" r=\"70%\"")))), ((V)(un_855.Str)), ((V)(f_854.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_852, V.Undef, ((V)(((-W_814) - 2D))), ((V)(0D)), ((V)(((-DZ_815) - 2D)))), Call(p_852, V.Undef, ((V)((W_814 + 20D))), ((V)(0D)), ((V)((DZ_815 + 2D)))), Call(p_852, V.Undef, ((V)(((-W_814) - 2D))), ((V)(0D)), ((V)((DZ_815 + 2D)))), Call(p_852, V.Undef, ((V)((W_814 + 20D))), ((V)(0D)), ((V)(((-DZ_815) - 2D)))), Call(p_852, V.Undef, ((V)(0D)), ((V)((TY_816 + 18D))), ((V)(0D))), Call(p_852, V.Undef, ((V)((-W_814))), ((V)((TY_816 + 16D))), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic843[51]);
return D_818;
return default;
}, 1, "", true), ref _ic96[52]);
SetC(N_63, "globe8", Fn((V _arrowThis902, int _argc895, V S_901, V _a898, V _a899, V _a900, V[] _rest896) => {
IC[] _ic921 = _ic;
double GY_903 = 0;
double GR_904 = 0;
V D_905 = default;
GY_903 = 50D;
GR_904 = 16D;
D_905 = Lit(ref _sh[48], _ln[48], ((V)(50D)), ((V)(50D)), ((V)(1D)), Fn((V _arrowThis912, int _argc906, V _a908, V _a909, V _a910, V _a911, V[] _rest907) => {
return Lit(ref _sh[47], _ln[47], ((V)(50D)), ((V)(40D)));
}, 0, "glow", true));
SetC(D_905, "build", Fn((V _arrowThis920, int _argc913, V P_919, V _a916, V _a917, V _a918, V[] _rest914) => {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(13D)), ((V)(4D)), ((V)("#2a2b30")), Call(mt_29, V.Undef, Lit(ref _sh[49], _ln[49], ((V)(24D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.86))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(3D)), ((V)(22D)), ((V)("#c9d0d6")), Call(mt_29, V.Undef, Lit(ref _sh[50], _ln[50], ((V)(12D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.2))), Arr(((V)(22D)), ((V)(0D)), ((V)(0.8))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)), ((V)(7D)), ((V)(3D)), ((V)("#2a2b30")), Call(mt_29, V.Undef, Lit(ref _sh[51], _ln[51], ((V)(18D)), ((V)(1D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(29D)), ((V)(0D)), ((V)(5D)), ((V)(1.2)), ((V)("#7ef6ff")), Lit(ref _sh[52], _ln[52], ((V)(1D)), ((V)(16D)))));
}, 1, "", true), ref _ic921[53]);
SetC(D_905, "fx", Fn((V _arrowThis929, int _argc922, V c_928, V _a925, V _a926, V _a927, V[] _rest923) => {
IC[] _ic938 = _ic;
V p_930 = default;
V k_931 = default;
JsStrBuf f_932 = null;
JsStrBuf g_933 = null;
V C_934 = default;
double r_935 = 0;
V R_936 = default;
JsStrBuf stars_937 = null;
p_930 = GetC(c_928, "p", ref _ic938[54]);
k_931 = GetC(c_928, "k", ref _ic938[55]);
f_932 = JsStrBuf.Local("");
g_933 = new JsStrBuf("");
C_934 = Call(p_930, V.Undef, ((V)(0D)), ((V)(GY_903)), ((V)(0D)));
r_935 = (GR_904 * ToNum(k_931));
g_933.S(string.Concat("<circle r=\"", ToStr(Call(f1_18, V.Undef, ((V)(r_935)))), "\" fill=\"url(#gb8)\"/>"));
Call(rep_19, V.Undef, ((V)(5D)), Fn((V _arrowThis946, int _argc939, V i_945, V _a942, V _a943, V _a944, V[] _rest940) => {
double ry_947 = 0;
ry_947 = (r_935 * (0.15 + (ToNum(i_945) * 0.2)));
g_933.S(string.Concat("<ellipse rx=\"", ToStr(Call(f1_18, V.Undef, ((V)(System.Math.Sqrt(Max(0D, ((r_935 * r_935) - Pow(((r_935 * (ToNum(i_945) - 2D)) * 0.36), 2D)))))))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((ry_947 * 0.25))))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, ((V)(((r_935 * (ToNum(i_945) - 2D)) * 0.36))))), "\" fill=\"none\" stroke=\"#7ef6ff\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.25 * ToNum(k_931)))))), "\" opacity=\"0.7\"/>"));
return default;
}, 1, "", true));
Call(rep_19, V.Undef, ((V)(6D)), Fn((V _arrowThis955, int _argc948, V i_954, V _a951, V _a952, V _a953, V[] _rest949) => {
return ((V)(g_933.S(string.Concat("<ellipse rx=\"", ToStr(Call(f1_18, V.Undef, ((V)(r_935)))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)(r_935)))), "\" fill=\"none\" stroke=\"#7ef6ff\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.25 * ToNum(k_931)))))), "\" opacity=\"0.6\"><animate attributeName=\"rx\" values=\"", ToStr(Call(f1_18, V.Undef, ((V)(r_935)))), ";", ToStr(Call(f1_18, V.Undef, ((V)((r_935 * 0.02))))), ";", ToStr(Call(f1_18, V.Undef, ((V)(r_935)))), "\" dur=\"8s\"", ToStr(Call(B_67, V.Undef, ((V)((((-ToNum(i_954)) * 8D) / 6D))))), " repeatCount=\"indefinite\"/></ellipse>")).Str));
}, 1, "", true));
R_936 = Call(rng_20, V.Undef, ((V)("gst")));
stars_937 = new JsStrBuf("");
Call(rep_19, V.Undef, ((V)(18D)), Fn((V _arrowThis963, int _argc956, V i_962, V _a959, V _a960, V _a961, V[] _rest957) => {
double a_964 = 0;
double e_965 = 0;
double x_966 = 0;
double y_967 = 0;
a_964 = ((ToNum(Call(R_936, V.Undef)) * 2D) * PI_64);
e_965 = (((ToNum(Call(R_936, V.Undef)) - 0.5) * PI_64) * 0.9);
x_966 = ((FdLibm.Cos(e_965) * FdLibm.Cos(a_964)) * r_935);
y_967 = (FdLibm.Sin(e_965) * r_935);
stars_937.S(string.Concat("<circle cx=\"", ToStr(Call(f1_18, V.Undef, ((V)(x_966)))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, ((V)(y_967)))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)(((0.4 + (ToNum(Call(R_936, V.Undef)) * 0.5)) * ToNum(k_931)))))), "\" fill=\"#ffffff\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.4;1;0.4")), Call(n4_21, V.Undef, ((V)((1.4 + (ToNum(Call(R_936, V.Undef)) * 2D))))), ((V)(((-ToNum(Call(R_936, V.Undef))) * 2D))))), "</circle>"));
return default;
}, 1, "", true));
g_933.S(string.Concat("<g>", ToStr(Call(atV_34, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)(string.Concat(ToStr(Call(f1_18, V.Undef, ((V)((r_935 * 0.3))))), " 0"))), ((V)("0 0"))), ((V)(8D)))), stars_937.Str, "<path d=\"M", ToStr(Call(f1_18, V.Undef, ((V)(((-r_935) * 0.5))))), " ", ToStr(Call(f1_18, V.Undef, ((V)(((-r_935) * 0.3))))), "L", ToStr(Call(f1_18, V.Undef, ((V)(((-r_935) * 0.1))))), " ", ToStr(Call(f1_18, V.Undef, ((V)(((-r_935) * 0.5))))), "L", ToStr(Call(f1_18, V.Undef, ((V)((r_935 * 0.3))))), " ", ToStr(Call(f1_18, V.Undef, ((V)(((-r_935) * 0.2))))), "L", ToStr(Call(f1_18, V.Undef, ((V)((r_935 * 0.5))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((r_935 * 0.2))))), "\" stroke=\"#bff8ff\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.3 * ToNum(k_931)))))), "\" fill=\"none\" opacity=\"0.8\"/></g>"));
g_933.S(string.Concat("<rect x=\"", ToStr(Call(f1_18, V.Undef, ((V)((-r_935))))), "\" y=\"", ToStr(Call(f1_18, V.Undef, ((V)((-r_935))))), "\" width=\"", ToStr(Call(f1_18, V.Undef, ((V)((2D * r_935))))), "\" height=\"", ToStr(Call(f1_18, V.Undef, ((V)((1.2 * ToNum(k_931)))))), "\" fill=\"#bff8ff\" opacity=\"0.35\">", ToStr(Call(an_26, V.Undef, ((V)("y")), ((V)(string.Concat(ToStr(Call(f1_18, V.Undef, ((V)((-r_935))))), ";", ToStr(Call(f1_18, V.Undef, ((V)(r_935))))))), ((V)(2.4)))), "</rect>"));
f_932.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, Call(p_930, V.Undef, ((V)((-4D))), ((V)(30D)), ((V)(0D))))), "L", ToStr(Call(P2_22, V.Undef, Call(p_930, V.Undef, ((V)(((-GR_904) * 0.9))), ((V)(GY_903)), ((V)(0D))))), "L", ToStr(Call(P2_22, V.Undef, Call(p_930, V.Undef, ((V)((GR_904 * 0.9))), ((V)(GY_903)), ((V)(0D))))), "L", ToStr(Call(P2_22, V.Undef, Call(p_930, V.Undef, ((V)(4D)), ((V)(30D)), ((V)(0D))))), "Z\" fill=\"#7ef6ff\" opacity=\"0.14\"/>"));
f_932.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, C_934)), ")\"><g>", ToStr(Call(atV_34, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)(string.Concat("0 ", ToStr(Call(f1_18, V.Undef, ((V)(((-2D) * ToNum(k_931))))))))), ((V)("0 0"))), ((V)(4D)))), "<g clip-path=\"url(#gb8c)\">", g_933.Str, "</g><circle r=\"", ToStr(Call(f1_18, V.Undef, ((V)(r_935)))), "\" fill=\"none\" stroke=\"#bff8ff\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.5 * ToNum(k_931)))))), "\" opacity=\"0.8\"/>", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.85;1;0.7;1;0.85")), ((V)(3D)))), "</g></g>"));
f_932.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, Call(p_930, V.Undef, ((V)(20D)), ((V)(36D)), ((V)(10D))))), ") scale(", ToStr(Call(n4_21, V.Undef, k_931)), ")\"><g>", ToStr(Call(atV_34, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)("0 -2.4")), ((V)("0 0"))), ((V)(3.2)), ((V)((-1D))))), "<ellipse cy=\"5\" rx=\"4\" ry=\"1.2\" fill=\"#7ef6ff\" opacity=\"0.3\"/><path d=\"M-3.6 0Q-4.6 -6 -1.4 -8V-12H1.4V-8Q4.6 -6 3.6 0Z\" fill=\"#e8fbff\" opacity=\"0.45\" stroke=\"#ffffff\" stroke-width=\"0.3\"/><path d=\"M-3.4 -1Q-3.8 -4 -2 -5.4H2Q3.8 -4 3.4 -1Z\" fill=\"#b48aff\" opacity=\"0.7\"/><path d=\"M-1.8 -7V-2\" stroke=\"#ffffff\" stroke-width=\"0.5\" opacity=\"0.7\"/></g></g>"));
f_932.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, Call(p_930, V.Undef, ((V)((-18D))), ((V)(32D)), ((V)(14D))))), ") scale(", ToStr(Call(n4_21, V.Undef, k_931)), ")\"><g>", ToStr(Call(atV_34, V.Undef, ((V)("translate")), Arr(((V)("0 -1")), ((V)("0 1")), ((V)("0 -1"))), ((V)(2.6)))), ToStr(Call(GLASS_74, V.Undef, ((V)("#b48aff")), ((V)(5D)))), "</g></g>"));
return Lit(ref _sh[53], _ln[53], ((V)(JsStrBuf.Begin().V(Add(FDEF_50, Call(G_37, V.Undef, ((V)("gb8")), Arr(Arr(((V)(0D)), ((V)("#7ef6ff")), ((V)(0.15))), Arr(((V)(0.7)), ((V)("#2a8aff")), ((V)(0.18))), Arr(((V)(1D)), ((V)("#7ef6ff")), ((V)(0.45)))), ((V)("cx=\"45%\" cy=\"40%\" r=\"60%\""))))).S(string.Concat("<clipPath id=\"gb8c\"><circle r=\"", ToStr(Call(f1_18, V.Undef, ((V)((r_935 + 0.2))))), "\"/></clipPath>")).End())), ((V)(f_932.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_930, V.Undef, ((V)((-24D))), ((V)(0D)), ((V)((-24D)))), Call(p_930, V.Undef, ((V)(24D)), ((V)(0D)), ((V)(24D))), Call(p_930, V.Undef, ((V)((-24D))), ((V)(0D)), ((V)(24D))), Call(p_930, V.Undef, ((V)(24D)), ((V)(0D)), ((V)((-24D)))), Call(p_930, V.Undef, ((V)(0D)), ((V)(((GY_903 + GR_904) + 6D))), ((V)(0D))), Call(p_930, V.Undef, ((V)(((-GR_904) - 4D))), ((V)(GY_903)), ((V)(0D))), Call(p_930, V.Undef, ((V)((GR_904 + 4D))), ((V)(GY_903)), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic921[56]);
return D_905;
return default;
}, 1, "", true), ref _ic96[57]);
SetC(N_63, "pedestal8", Fn((V _arrowThis975, int _argc968, V S_974, V _a971, V _a972, V _a973, V[] _rest969) => {
IC[] _ic993 = _ic;
double TY_976 = 0;
V D_977 = default;
TY_976 = 34D;
D_977 = Lit(ref _sh[55], _ln[55], ((V)(46D)), ((V)(46D)), ((V)(1D)), Fn((V _arrowThis984, int _argc978, V _a980, V _a981, V _a982, V _a983, V[] _rest979) => {
return Lit(ref _sh[54], _ln[54], ((V)(30D)), ((V)(40D)));
}, 0, "glow", true));
SetC(D_977, "build", FnTup((V _arrowThis992, int _argc985, V P_991, V _a988, V _a989, V _a990, V[] _rest986) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(4D)), ((V)("#26272b")), Call(mt_29, V.Undef, Lit(ref _sh[56], _ln[56], ((V)(28D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.9))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(6D)), ((V)(10D)), ((V)("#2f3136")), Call(mt_29, V.Undef, Lit(ref _sh[57], _ln[57], ((V)(16D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.2))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.8))))))));
}, 1, "", true), ref _ic993[58]);
SetC(D_977, "layers", Arr(Lit(ref _sh[60], _ln[60], FnTup((V _arrowThis1001, int _argc994, V P_1000, V _a997, V _a998, V _a999, V[] _rest995) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)((TY_976 - 3D))), ((V)(0D)), ((V)(14D)), ((V)(3D)), ((V)("#e8ecf0")), Call(mt_29, V.Undef, Lit(ref _sh[58], _ln[58], ((V)(28D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(3D)), ((V)(0D)), ((V)(1D))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((TY_976 - 3.6))), ((V)(0D)), ((V)(8D)), ((V)(0.6)), ((V)("#7ef6ff")), Lit(ref _sh[59], _ln[59], ((V)(1D)), ((V)(20D)))));
}, 1, "build", true), Fn((V _arrowThis1010, int _argc1002, V p_1008, V s_1009, V _a1006, V _a1007, V[] _rest1003) => {
V k_1011 = default;
V items_1012 = default;
k_1011 = Call(kOf_57, V.Undef, p_1008);
items_1012 = Add(Call(at_72, V.Undef, p_1008, k_1011, ((V)((-4D))), ((V)(TY_976)), ((V)(2D)), ((V)(1D)), ((V)(JsStrBuf.Begin().V(Call(GLASS_74, V.Undef, ((V)("#ff9a3a")), ((V)(7D)))).S("<path d=\"M0.6 -7L2.4 -11\" stroke=\"#ff4fb8\" stroke-width=\"0.4\"/><circle cx=\"-1\" cy=\"-7.2\" r=\"0.9\" fill=\"#ff5a3a\"/>").End()))), Call(at_72, V.Undef, p_1008, k_1011, ((V)(5D)), ((V)(TY_976)), ((V)((-3D))), ((V)(1D)), Call(WINE_75, V.Undef, ((V)("#7ef6ff")))));
return ((V)(string.Concat("<g>", ToStr(Call(atV_34, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)(string.Concat("0 ", ToStr(Call(f1_18, V.Undef, ((V)(((-3D) * ToNum(k_1011))))))))), ((V)("0 0"))), ((V)(3.6)))), ToStr(s_1009), ToStr(items_1012), "</g>")));
return default;
}, 2, "wrap", true))), ref _ic993[59]);
SetC(D_977, "fx", Fn((V _arrowThis1020, int _argc1013, V c_1019, V _a1016, V _a1017, V _a1018, V[] _rest1014) => {
MC[] _mc1034 = _mc;
IC[] _ic1025 = _ic;
V p_1021 = default;
V k_1022 = default;
JsStrBuf f_1023 = null;
V bk_1024 = default;
p_1021 = GetC(c_1019, "p", ref _ic1025[60]);
k_1022 = GetC(c_1019, "k", ref _ic1025[61]);
f_1023 = new JsStrBuf("");
bk_1024 = ((V)(""));
f_1023.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_1021, ((V)(4.05)))), "\"><circle r=\"14.6\" fill=\"#1a2a4a\"/>", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(6D)), Fn((V _arrowThis1033, int _argc1026, V i_1032, V _a1029, V _a1030, V _a1031, V[] _rest1027) => {
return ((V)(string.Concat("<path d=\"M", NumStr(((-12D) + (ToNum(i_1032) * 4.8))), " -12V12M-12 ", NumStr(((-12D) + (ToNum(i_1032) * 4.8))), "H12\" stroke=\"#4a7ad8\" stroke-width=\"0.4\" opacity=\"0.8\"/>")));
}, 1, "", true)), "join", ref _mc1034[51], ((V)("")))), "<circle r=\"14.6\" fill=\"url(#pd8)\"/><circle r=\"6.4\" fill=\"#2f3136\"/></g>"));
Call(rep_19, V.Undef, ((V)(3D)), Fn((V _arrowThis1042, int _argc1035, V i_1041, V _a1038, V _a1039, V _a1040, V[] _rest1036) => {
double y_1043 = 0;
y_1043 = (16D + (ToNum(i_1041) * 5D));
f_1023.S(string.Concat("<path d=\"", ToStr(Call(sp_41, V.Undef, p_1021, Call(ellPts_39, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(9D)), ((V)(9D)), ((V)(30D))), ((V)(y_1043)))), "\" fill=\"none\" stroke=\"#7ef6ff\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.5 * ToNum(k_1022)))))), "\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0.8;0\" dur=\"1.8s\"", ToStr(Call(B_67, V.Undef, ((V)(((-ToNum(i_1041)) * 0.6))))), " repeatCount=\"indefinite\"/></path>"));
return default;
}, 1, "", true));
f_1023.V(Call(glowE_52, V.Undef, p_1021, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(10D)), ((V)(10D)), ((V)("#7ef6ff")), ((V)(0.5)), ((V)(1D))));
return Lit(ref _sh[61], _ln[61], Add(FDEF_50, Call(G_37, V.Undef, ((V)("pd8")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.7)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.9)), ((V)("#ffffff")), ((V)(0.25))), Arr(((V)(1D)), ((V)("#ffffff")), ((V)(0D)))), ((V)("cx=\"40%\" cy=\"35%\" r=\"65%\"")))), bk_1024, ((V)(f_1023.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1021, V.Undef, ((V)((-20D))), ((V)(0D)), ((V)((-20D)))), Call(p_1021, V.Undef, ((V)(20D)), ((V)(0D)), ((V)(20D))), Call(p_1021, V.Undef, ((V)((-20D))), ((V)(0D)), ((V)(20D))), Call(p_1021, V.Undef, ((V)(20D)), ((V)(0D)), ((V)((-20D)))), Call(p_1021, V.Undef, ((V)(0D)), ((V)((TY_976 + 16D))), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic993[62]);
return D_977;
return default;
}, 1, "", true), ref _ic96[63]);
SetC(N_63, "tub8", Fn((V _arrowThis1051, int _argc1044, V S_1050, V _a1047, V _a1048, V _a1049, V[] _rest1045) => {
IC[] _ic1074 = _ic;
double RX_1052 = 0;
double RZ_1053 = 0;
double H_1054 = 0;
V GV_1055 = default;
V D_1056 = default;
RX_1052 = 24D;
RZ_1053 = 15D;
H_1054 = 18D;
GV_1055 = ((V)("#b8c0c6"));
D_1056 = Lit(ref _sh[62], _ln[62], ((V)(70D)), ((V)(44D)));
SetC(D_1056, "build", Fn((V _arrowThis1064, int _argc1057, V P_1063, V _a1060, V _a1061, V _a1062, V[] _rest1058) => {
MC[] _mc1073 = _mc;
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(RX_1052)), ((V)(H_1054)), GV_1055, Call(mt_29, V.Undef, Lit(ref _sh[63], _ln[63], ((V)(RZ_1053)), ((V)(32D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(H_1054)), ((V)(0D)), ((V)(1D)))))))).Add(Call(arcW_15, V.Undef, ((V)(0D)), ((V)((H_1054 - 1D))), ((V)(0D)), ((V)((RX_1052 + 0.8))), ((V)((RZ_1053 + 0.8))), ((V)(1.4)), ((V)(1.6)), ((V)(4.4)), ((V)((4.4 + (2D * PI_64)))), ((V)("#d5dde2")), Call(mt_29, V.Undef, Lit(ref _sh[64], _ln[64], ((V)(32D)), ((V)(1D)))))).Spread(InvokeC(Arr(((V)(4D)), ((V)(10D))), "map", ref _mc1073[52], Fn((V _arrowThis1072, int _argc1065, V y_1071, V _a1068, V _a1069, V _a1070, V[] _rest1066) => {
return Call(arcW_15, V.Undef, ((V)(0D)), y_1071, ((V)(0D)), ((V)(((RX_1052 * (0.9 + ((ToNum(y_1071) / H_1054) * 0.1))) + 0.5))), ((V)(((RZ_1053 * (0.9 + ((ToNum(y_1071) / H_1054) * 0.1))) + 0.5))), ((V)(0.8)), ((V)(1.2)), ((V)(4.4)), ((V)((4.4 + (2D * PI_64)))), ((V)("#9aa3a8")), Call(mt_29, V.Undef, Lit(ref _sh[65], _ln[65], ((V)(32D)))));
}, 1, "", true))).V;
}, 1, "", true), ref _ic1074[64]);
SetC(D_1056, "fx", Fn((V _arrowThis1082, int _argc1075, V c_1081, V _a1078, V _a1079, V _a1080, V[] _rest1076) => {
MC[] _mc1118 = _mc;
IC[] _ic1089 = _ic;
V p_1083 = default;
V k_1084 = default;
JsStrBuf f_1085 = null;
JsStrBuf ice_1086 = null;
V R_1087 = default;
V nq_1088 = default;
p_1083 = GetC(c_1081, "p", ref _ic1089[65]);
k_1084 = GetC(c_1081, "k", ref _ic1089[66]);
f_1085 = new JsStrBuf("");
ice_1086 = new JsStrBuf(string.Concat("<ellipse rx=\"", NumStr((RX_1052 - 1.4)), "\" ry=\"", NumStr((RZ_1053 - 1.2)), "\" fill=\"#d8eef4\"/>"));
R_1087 = Call(rng_20, V.Undef, ((V)("ice")));
Call(rep_19, V.Undef, ((V)(26D)), Fn((V _arrowThis1097, int _argc1090, V i_1096, V _a1093, V _a1094, V _a1095, V[] _rest1091) => {
double a_1098 = 0;
double r_1099 = 0;
double x_1100 = 0;
double z_1101 = 0;
a_1098 = ((ToNum(Call(R_1087, V.Undef)) * 2D) * PI_64);
r_1099 = System.Math.Sqrt(ToNum(Call(R_1087, V.Undef)));
x_1100 = ((FdLibm.Cos(a_1098) * r_1099) * (RX_1052 - 4D));
z_1101 = ((FdLibm.Sin(a_1098) * r_1099) * (RZ_1053 - 3D));
ice_1086.S(string.Concat("<rect x=\"", ToStr(Call(f1_18, V.Undef, ((V)((x_1100 - 1.6))))), "\" y=\"", ToStr(Call(f1_18, V.Undef, ((V)((z_1101 - 1.4))))), "\" width=\"3.2\" height=\"2.8\" rx=\"0.7\" fill=\"#f4fbff\" stroke=\"#a8d4e4\" stroke-width=\"0.25\" transform=\"rotate(", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(Call(R_1087, V.Undef)) * 90D))))), " ", ToStr(Call(f1_18, V.Undef, ((V)(x_1100)))), " ", ToStr(Call(f1_18, V.Undef, ((V)(z_1101)))), ")\" opacity=\"0.92\"/>"));
return default;
}, 1, "", true));
f_1085.S(string.Concat("<g clip-path=\"url(#tb8c)\"><g transform=\"", ToStr(Call(planeH_23, V.Undef, p_1083, ((V)((H_1054 - 2D))))), "\">", ice_1086.Str, "</g></g>"));
InvokeC(Arr(Arr(((V)((-12D))), ((V)((-4D))), Call(BOTTLE_76, V.Undef, ((V)("#3f7a34")), ((V)("#f2c14a"))), ((V)((-12D)))), Arr(((V)((-4D))), ((V)((-6D))), Call(BOTTLE_76, V.Undef, ((V)("#7a4a26")), ((V)("#f4efe6"))), ((V)(6D))), Arr(((V)(6D)), ((V)((-3D))), Call(BOTTLE_76, V.Undef, ((V)("#2f86c8")), ((V)("#ffffff"))), ((V)((-8D)))), Arr(((V)(14D)), ((V)((-5D))), Call(BOTTLE_76, V.Undef, ((V)("#3f7a34")), ((V)("#e8343c"))), ((V)(14D))), Arr(((V)((-8D))), ((V)(4D)), ((V)("<rect x=\"-1.8\" y=\"-6\" width=\"3.6\" height=\"6\" rx=\"0.6\" fill=\"#e8343c\"/><rect x=\"-1.8\" y=\"-4.4\" width=\"3.6\" height=\"1.6\" fill=\"#ffffff\"/>")), ((V)(0D))), Arr(((V)(8D)), ((V)(5D)), ((V)("<rect x=\"-1.8\" y=\"-6\" width=\"3.6\" height=\"6\" rx=\"0.6\" fill=\"#2fa89a\"/><rect x=\"-1.8\" y=\"-4.6\" width=\"3.6\" height=\"2\" fill=\"#f2c14a\"/>")), ((V)(10D)))), "forEach", ref _mc1118[53], Fn((V _arrowThis1117, int _argc1102, V _a1104, V _a1105, V _a1106, V _a1107, V[] _rest1103) => {
V x_1110 = default;
V z_1112 = default;
V body_1114 = default;
V rot_1116 = default;
{ V _t1108 = ListOf(_a1104);
{ V _t1109 = GetIdx(_t1108, 0D);
x_1110 = _t1109; }
{ V _t1111 = GetIdx(_t1108, 1D);
z_1112 = _t1111; }
{ V _t1113 = GetIdx(_t1108, 2D);
body_1114 = _t1113; }
{ V _t1115 = GetIdx(_t1108, 3D);
rot_1116 = _t1115; }
}
return ((V)(f_1085.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, Call(p_1083, V.Undef, x_1110, ((V)((H_1054 - 2.6))), z_1112))), ") scale(", ToStr(Call(n4_21, V.Undef, ((V)((ToNum(k_1084) * 1.25))))), ") rotate(", ToStr(rot_1116), ")\">", ToStr(body_1114), "</g>")).Str));
}, 1, "", true));
Call(rep_19, V.Undef, ((V)(9D)), Fn((V _arrowThis1126, int _argc1119, V i_1125, V _a1122, V _a1123, V _a1124, V[] _rest1120) => {
double th_1127 = 0;
Tup q0_1128 = default;
Tup q1_1129 = default;
double d_1130 = 0;
th_1127 = (((PI_64 / 6D) - 1D) + (ToNum(i_1125) * 0.25));
q0_1128 = CallT(p_1083, V.Undef, ((V)(((RX_1052 * FdLibm.Sin(th_1127)) * 1.01))), ((V)((H_1054 - 2D))), ((V)(((RZ_1053 * FdLibm.Cos(th_1127)) * 1.01))));
q1_1129 = CallT(p_1083, V.Undef, ((V)(((RX_1052 * FdLibm.Sin(th_1127)) * 0.92))), ((V)(2D)), ((V)(((RZ_1053 * FdLibm.Cos(th_1127)) * 0.92))));
d_1130 = (2.4 + ((ToNum(i_1125) % 3D) * 0.7));
f_1085.S(string.Concat("<ellipse rx=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.5 * ToNum(k_1084)))))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.7 * ToNum(k_1084)))))), "\" fill=\"#ffffff\" opacity=\"0.8\"><animate attributeName=\"cx\" values=\"", ToStr(Call(f1_18, V.Undef, q0_1128.Get(0))), ";", ToStr(Call(f1_18, V.Undef, q1_1129.Get(0))), "\" dur=\"", NumStr(d_1130), "s\"", ToStr(Call(B_67, V.Undef, ((V)(((-ToNum(i_1125)) * 0.5))))), " repeatCount=\"indefinite\"/><animate attributeName=\"cy\" values=\"", ToStr(Call(f1_18, V.Undef, q0_1128.Get(1))), ";", ToStr(Call(f1_18, V.Undef, q1_1129.Get(1))), "\" dur=\"", NumStr(d_1130), "s\"", ToStr(Call(B_67, V.Undef, ((V)(((-ToNum(i_1125)) * 0.5))))), " repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;0.85;0.85;0\" dur=\"", NumStr(d_1130), "s\"", ToStr(Call(B_67, V.Undef, ((V)(((-ToNum(i_1125)) * 0.5))))), " repeatCount=\"indefinite\"/></ellipse>"));
return default;
}, 1, "", true));
Call(rep_19, V.Undef, ((V)(5D)), Fn((V _arrowThis1138, int _argc1131, V i_1137, V _a1134, V _a1135, V _a1136, V[] _rest1132) => {
double th_1139 = 0;
Tup q_1140 = default;
th_1139 = (((PI_64 / 6D) - 0.8) + (ToNum(i_1137) * 0.4));
q_1140 = CallT(p_1083, V.Undef, ((V)((RX_1052 * FdLibm.Sin(th_1139)))), ((V)(H_1054)), ((V)((RZ_1053 * FdLibm.Cos(th_1139)))));
f_1085.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_18, V.Undef, q_1140.Get(0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, q_1140.Get(1))), "\" rx=\"", ToStr(Call(f1_18, V.Undef, ((V)((5D * ToNum(k_1084)))))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((2D * ToNum(k_1084)))))), "\" fill=\"#ffffff\" filter=\"url(#f7s)\" opacity=\"0\"><animate attributeName=\"cy\" values=\"", ToStr(Call(f1_18, V.Undef, q_1140.Get(1))), ";", ToStr(Call(f1_18, V.Undef, Add(q_1140.Get(1), ((V)((10D * ToNum(k_1084))))))), "\" dur=\"3.4s\"", ToStr(Call(B_67, V.Undef, ((V)(((-ToNum(i_1137)) * 0.7))))), " repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;0.5;0\" dur=\"3.4s\"", ToStr(Call(B_67, V.Undef, ((V)(((-ToNum(i_1137)) * 0.7))))), " repeatCount=\"indefinite\"/></ellipse>"));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1118[54], Fn((V _arrowThis1148, int _argc1141, V s_1147, V _a1144, V _a1145, V _a1146, V[] _rest1142) => {
return ((V)(f_1085.V(Call(tube_45, V.Undef, Arr(Call(p_1083, V.Undef, ((V)((ToNum(s_1147) * (RX_1052 + 0.6)))), ((V)((H_1054 - 4D))), ((V)(0D))), Call(p_1083, V.Undef, ((V)((ToNum(s_1147) * (RX_1052 + 4D)))), ((V)((H_1054 - 2D))), ((V)(0D))), Call(p_1083, V.Undef, ((V)((ToNum(s_1147) * (RX_1052 + 0.6)))), ((V)(H_1054)), ((V)(0D)))), ((V)(0.9)), k_1084, ((V)("#c9d0d6")))).Str));
}, 1, "", true));
nq_1088 = Call(p_1083, V.Undef, ((V)(34D)), ((V)(0D)), ((V)(10D)));
f_1085.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, nq_1088)), ") scale(", ToStr(Call(n4_21, V.Undef, k_1084)), ")\"><rect x=\"-4\" y=\"-6\" width=\"8\" height=\"6\" rx=\"0.6\" fill=\"#c9d0d6\" stroke=\"#7a8088\" stroke-width=\"0.3\"/><path d=\"M-3.4 -6Q-3 -11 0 -10Q3 -11 3.4 -6Z\" fill=\"url(#tbg)\"/></g>"));
return Lit(ref _sh[66], _ln[66], ((V)(JsStrBuf.Begin().V(FDEF_50).S(string.Concat("<clipPath id=\"tb8c\"><path d=\"", ToStr(Call(sp_41, V.Undef, p_1083, Call(ellPts_39, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((RX_1052 - 0.6))), ((V)((RZ_1053 - 0.6))), ((V)(40D))), ((V)(H_1054)))), "\"/></clipPath><pattern id=\"tbg\" width=\"2\" height=\"2\" patternUnits=\"userSpaceOnUse\"><rect width=\"2\" height=\"2\" fill=\"#fbfaf6\"/><rect width=\"1\" height=\"2\" fill=\"#e8343c\" opacity=\"0.5\"/><rect width=\"2\" height=\"1\" fill=\"#e8343c\" opacity=\"0.5\"/></pattern>")).End())), ((V)(f_1085.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1083, V.Undef, ((V)(((-RX_1052) - 6D))), ((V)(0D)), ((V)((-RZ_1053)))), Call(p_1083, V.Undef, ((V)((RX_1052 + 6D))), ((V)(0D)), ((V)(RZ_1053))), Call(p_1083, V.Undef, ((V)(((-RX_1052) - 6D))), ((V)(0D)), ((V)(RZ_1053))), Call(p_1083, V.Undef, ((V)((RX_1052 + 6D))), ((V)(0D)), ((V)((-RZ_1053)))), Call(p_1083, V.Undef, ((V)(0D)), ((V)((H_1054 + 14D))), ((V)(0D))), Call(p_1083, V.Undef, ((V)(40D)), ((V)(0D)), ((V)(12D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1074[67]);
return D_1056;
return default;
}, 1, "", true), ref _ic96[68]);
SetC(N_63, "chime8", Fn((V _arrowThis1156, int _argc1149, V S_1155, V _a1152, V _a1153, V _a1154, V[] _rest1150) => {
IC[] _ic1168 = _ic;
V CU_1157 = default;
double HY_1158 = 0;
V D_1159 = default;
CU_1157 = ((V)("#c8783e"));
HY_1158 = 92D;
D_1159 = Lit(ref _sh[67], _ln[67], ((V)(70D)), ((V)(40D)));
SetC(D_1159, "build", Fn((V _arrowThis1167, int _argc1160, V P_1166, V _a1163, V _a1164, V _a1165, V[] _rest1161) => {
return Arr(Call(box_12, V.Undef, ((V)((-20D))), ((V)(0D)), ((V)(0D)), ((V)(3D)), ((V)(64D)), ((V)(3D)), ((V)("#7a5a3a")), Call(wd_30, V.Undef, Lit(ref _sh[68], _ln[68], ((V)(0.4))))), Call(box_12, V.Undef, ((V)((-20D))), ((V)(64D)), ((V)(0D)), ((V)(16D)), ((V)(12D)), ((V)(14D)), ((V)("#e8dcc0")), Call(wd_30, V.Undef, Lit(ref _sh[69], _ln[69], ((V)(0.6))))), Call(prism_16, V.Undef, ((V)((-29D))), ((V)((-11D))), Arr(Arr(((V)((-9D))), ((V)(75D))), Arr(((V)(9D)), ((V)(75D))), Arr(((V)(0D)), ((V)(84D)))), ((V)("#3a6a8a")), Call(wd_30, V.Undef, NewObj(0).V)), Call(box_12, V.Undef, ((V)((-20D))), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(1.2)), ((V)(10D)), ((V)("#5a4632")), Call(wd_30, V.Undef, Lit(ref _sh[70], _ln[70], ((V)(0.4))))));
}, 1, "", true), ref _ic1168[69]);
SetC(D_1159, "fx", Fn((V _arrowThis1176, int _argc1169, V c_1175, V _a1172, V _a1173, V _a1174, V[] _rest1170) => {
MC[] _mc1195 = _mc;
IC[] _ic1186 = _ic;
V p_1177 = default;
V k_1178 = default;
JsStrBuf f_1179 = null;
JsStrBuf bk_1180 = null;
V hk_1181 = default;
JsStrBuf ch_1182 = null;
V top_1183 = default;
Tup cl_1184 = default;
V sl_1185 = default;
p_1177 = GetC(c_1175, "p", ref _ic1186[70]);
k_1178 = GetC(c_1175, "k", ref _ic1186[71]);
f_1179 = JsStrBuf.Local("");
bk_1180 = JsStrBuf.Local("");
f_1179.S(string.Concat("<g transform=\"", ToStr(Call(plane_24, V.Undef, p_1177, ((V)(7.05)), ((V)(74D)), ((V)((-28D))))), "\"><circle cx=\"8\" cy=\"5\" r=\"2.2\" fill=\"#2a1c12\"/><rect x=\"7.4\" y=\"7.6\" width=\"1.2\" height=\"3\" fill=\"#7a5a3a\"/><path d=\"M3 2H13\" stroke=\"#c8b898\" stroke-width=\"0.4\"/></g>"));
f_1179.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, Call(p_1177, V.Undef, ((V)((-20D))), ((V)(69D)), ((V)(7.3))))), ") scale(", ToStr(Call(n4_21, V.Undef, k_1178)), ")\"><g>", ToStr(Call(atV_34, V.Undef, ((V)("translate")), Arr(((V)("0 3")), ((V)("0 3")), ((V)("0 0")), ((V)("0 0")), ((V)("0 3"))), ((V)(7D)))), "<circle r=\"1.8\" fill=\"#e8743a\"/><circle cx=\"-0.6\" cy=\"-0.4\" r=\"0.35\" fill=\"#1d1e22\"/><path d=\"M1.4 0L3 0.4L1.4 0.8Z\" fill=\"#f2c14a\"/></g></g>"));
bk_1180.V(Call(tube_45, V.Undef, InvokeC(InvokeC(Call(curve_46, V.Undef, Arr(((V)(18D)), ((V)(0D)), ((V)(0D))), Arr(((V)(18D)), ((V)(70D)), ((V)(0D))), Arr(((V)(18D)), ((V)(94D)), ((V)(0D))), ((V)(6D))), "concat", ref _mc1195[56], InvokeC(Call(curve_46, V.Undef, Arr(((V)(18D)), ((V)(94D)), ((V)(0D))), Arr(((V)(18D)), ((V)(102D)), ((V)(0D))), Arr(((V)(8D)), ((V)(98D)), ((V)(0D))), ((V)(5D))), "slice", ref _mc1195[55], ((V)(1D)))), "map", ref _mc1195[57], Fn((V _arrowThis1194, int _argc1187, V q_1193, V _a1190, V _a1191, V _a1192, V[] _rest1188) => {
return CallSpread1(p_1177, V.Undef, q_1193);
}, 1, "", true)), ((V)(1.2)), k_1178, ((V)("#2a2b30")), ((V)("#8a8f98"))));
hk_1181 = Call(p_1177, V.Undef, ((V)(8D)), ((V)(HY_1158)), ((V)(0D)));
ch_1182 = new JsStrBuf(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, hk_1181)), "L", ToStr(Call(P2_22, V.Undef, Call(p_1177, V.Undef, ((V)(8D)), ((V)((HY_1158 - 6D))), ((V)(0D))))), "\" stroke=\"#4a4e56\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.3 * ToNum(k_1178)))))), "\"/>"));
top_1183 = Call(p_1177, V.Undef, ((V)(8D)), ((V)((HY_1158 - 6D))), ((V)(0D)));
ch_1182.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_18, V.Undef, GetI(top_1183, 0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, GetI(top_1183, 1))), "\" rx=\"", ToStr(Call(f1_18, V.Undef, ((V)((6D * ToNum(k_1178)))))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((2.2 * ToNum(k_1178)))))), "\" fill=\"", ToStr(CU_1157), "\" stroke=\"#7a3a1a\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.3 * ToNum(k_1178)))))), "\"/>"));
Call(rep_19, V.Undef, ((V)(6D)), Fn((V _arrowThis1203, int _argc1196, V i_1202, V _a1199, V _a1200, V _a1201, V[] _rest1197) => {
MC[] _mc1219 = _mc;
double a_1204 = 0;
double x_1205 = 0;
double z_1206 = 0;
double L0_1207 = 0;
V a0_1208 = default;
V a1_1209 = default;
V b1_1210 = default;
a_1204 = (((ToNum(i_1202) / 6D) * 2D) * PI_64);
x_1205 = (8D + (FdLibm.Cos(a_1204) * 4.6));
z_1206 = (FdLibm.Sin(a_1204) * 4.6);
L0_1207 = (14D + ((ToNum(i_1202) % 3D) * 5D));
a0_1208 = Call(p_1177, V.Undef, ((V)(x_1205)), ((V)((HY_1158 - 6.6))), ((V)(z_1206)));
a1_1209 = Call(p_1177, V.Undef, ((V)(x_1205)), ((V)((HY_1158 - 10D))), ((V)(z_1206)));
b1_1210 = Call(p_1177, V.Undef, ((V)(x_1205)), ((V)(((HY_1158 - 10D) - L0_1207))), ((V)(z_1206)));
ch_1182.S(string.Concat("<g><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"", ToStr(InvokeC(InvokeC(Arr(((V)((-6D))), ((V)(7D)), ((V)((-4D))), ((V)(5D)), ((V)((-6D)))), "map", ref _mc1219[58], Fn((V _arrowThis1218, int _argc1211, V v_1217, V _a1214, V _a1215, V _a1216, V[] _rest1212) => {
return ((V)(JsStrBuf.Begin().N((ToNum(v_1217) * (1D + ((ToNum(i_1202) % 2D) * 0.4)))).S(" ").V(Call(P2_22, V.Undef, a0_1208)).End()));
}, 1, "", true)), "join", ref _mc1219[59], ((V)(";")))), "\" dur=\"", ToStr(Call(n4_21, V.Undef, ((V)((2.6 + (ToNum(i_1202) * 0.37)))))), "s\" repeatCount=\"indefinite\" calcMode=\"spline\" keyTimes=\"0;0.25;0.5;0.75;1\" keySplines=\"0.45 0 0.55 1;0.45 0 0.55 1;0.45 0 0.55 1;0.45 0 0.55 1\"/><path d=\"M", ToStr(Call(P2_22, V.Undef, a0_1208)), "L", ToStr(Call(P2_22, V.Undef, a1_1209)), "\" stroke=\"#4a4e56\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.25 * ToNum(k_1178)))))), "\"/><path d=\"M", ToStr(Call(P2_22, V.Undef, a1_1209)), "L", ToStr(Call(P2_22, V.Undef, b1_1210)), "\" stroke=\"#7a3a1a\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((1.9 * ToNum(k_1178)))))), "\" stroke-linecap=\"round\"/><path d=\"M", ToStr(Call(P2_22, V.Undef, a1_1209)), "L", ToStr(Call(P2_22, V.Undef, b1_1210)), "\" stroke=\"", ToStr(CU_1157), "\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((1.4 * ToNum(k_1178)))))), "\" stroke-linecap=\"round\"/><path d=\"M", ToStr(Call(P2_22, V.Undef, a1_1209)), "L", ToStr(Call(P2_22, V.Undef, b1_1210)), "\" stroke=\"#ffd0a0\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.4 * ToNum(k_1178)))))), "\" stroke-linecap=\"round\" transform=\"translate(", ToStr(Call(f1_18, V.Undef, ((V)(((-0.4) * ToNum(k_1178)))))), " 0)\"/></g>"));
return default;
}, 1, "", true));
cl_1184 = CallT(p_1177, V.Undef, ((V)(8D)), ((V)((HY_1158 - 22D))), ((V)(0D)));
sl_1185 = Call(p_1177, V.Undef, ((V)(8D)), ((V)((HY_1158 - 34D))), ((V)(0D)));
ch_1182.S(string.Concat("<g><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"-10 ", ToStr(Call(P2_22, V.Undef, top_1183)), ";12 ", ToStr(Call(P2_22, V.Undef, top_1183)), ";-10 ", ToStr(Call(P2_22, V.Undef, top_1183)), "\" dur=\"2.2s\" repeatCount=\"indefinite\" calcMode=\"spline\" keyTimes=\"0;0.5;1\" keySplines=\"0.45 0 0.55 1;0.45 0 0.55 1\"/><path d=\"M", ToStr(Call(P2_22, V.Undef, top_1183)), "L", ToStr(Call(P2_22, V.Undef, sl_1185)), "\" stroke=\"#4a4e56\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.25 * ToNum(k_1178)))))), "\"/><ellipse cx=\"", ToStr(Call(f1_18, V.Undef, cl_1184.Get(0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, cl_1184.Get(1))), "\" rx=\"", ToStr(Call(f1_18, V.Undef, ((V)((2.4 * ToNum(k_1178)))))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.9 * ToNum(k_1178)))))), "\" fill=\"#a85a2a\"/><path d=\"M", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(GetI(sl_1185, 0)) - (2.6 * ToNum(k_1178))))))), " ", ToStr(Call(f1_18, V.Undef, GetI(sl_1185, 1))), "L", ToStr(Call(f1_18, V.Undef, Add(GetI(sl_1185, 0), ((V)((2.6 * ToNum(k_1178))))))), " ", ToStr(Call(f1_18, V.Undef, GetI(sl_1185, 1))), "L", ToStr(Call(f1_18, V.Undef, GetI(sl_1185, 0))), " ", ToStr(Call(f1_18, V.Undef, Add(GetI(sl_1185, 1), ((V)((6D * ToNum(k_1178))))))), "Z\" fill=\"", ToStr(CU_1157), "\" stroke=\"#7a3a1a\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.3 * ToNum(k_1178)))))), "\"/></g>"));
ch_1182.V(InvokeC(Call(rep_19, V.Undef, ((V)(3D)), Fn((V _arrowThis1227, int _argc1220, V i_1226, V _a1223, V _a1224, V _a1225, V[] _rest1221) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_18, V.Undef, cl_1184.Get(0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, cl_1184.Get(1))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)((3D * ToNum(k_1178)))))), "\" fill=\"none\" stroke=\"#ffd0a0\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.4 * ToNum(k_1178)))))), "\" opacity=\"0\"><animate attributeName=\"r\" values=\"", ToStr(Call(f1_18, V.Undef, ((V)((3D * ToNum(k_1178)))))), ";", ToStr(Call(f1_18, V.Undef, ((V)((14D * ToNum(k_1178)))))), "\" dur=\"1.1s\"", ToStr(Call(B_67, V.Undef, ((V)((ToNum(i_1226) * 0.73))))), " repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.8;0\" dur=\"1.1s\"", ToStr(Call(B_67, V.Undef, ((V)((ToNum(i_1226) * 0.73))))), " repeatCount=\"indefinite\"/></circle>")));
}, 1, "", true)), "join", ref _mc1195[60], ((V)(""))));
f_1179.S(ch_1182.Str);
return Lit(ref _sh[71], _ln[71], ((V)("")), ((V)(bk_1180.Str)), ((V)(f_1179.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1177, V.Undef, ((V)((-30D))), ((V)(0D)), ((V)((-10D)))), Call(p_1177, V.Undef, ((V)(24D)), ((V)(0D)), ((V)(10D))), Call(p_1177, V.Undef, ((V)((-30D))), ((V)(86D)), ((V)(0D))), Call(p_1177, V.Undef, ((V)(24D)), ((V)(104D)), ((V)(0D))), Call(p_1177, V.Undef, ((V)(8D)), ((V)(40D)), ((V)(10D)))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic1168[72]);
return D_1159;
return default;
}, 1, "", true), ref _ic96[73]);
SetC(N_63, "bucket8", Fn((V _arrowThis1235, int _argc1228, V S_1234, V _a1231, V _a1232, V _a1233, V[] _rest1229) => {
IC[] _ic1266 = _ic;
V tip_1236 = default;
V OR_1237 = default;
double H_1238 = 0;
double R0_1239 = 0;
V D_1240 = default;
V body_1241 = default;
tip_1236 = Call(isPlay_53, V.Undef, S_1234);
OR_1237 = ((V)("#f27a1a"));
H_1238 = 30D;
R0_1239 = 13D;
D_1240 = Lit(ref _sh[72], _ln[72], ((V)(60D)), ((V)(40D)), ((V)(1D)));
body_1241 = Fn((V _arrowThis1248, int _argc1242, V _a1244, V _a1245, V _a1246, V _a1247, V[] _rest1243) => {
MC[] _mc1257 = _mc;
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((R0_1239 + 1.2))), ((V)(3D)), ((V)("#e86a10")), Call(pt_32, V.Undef, Lit(ref _sh[73], _ln[73], ((V)(24D)), ((V)(1D)))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(R0_1239)), ((V)((H_1238 - 3D))), OR_1237, Call(pt_32, V.Undef, Lit(ref _sh[74], _ln[74], ((V)(24D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)((H_1238 - 3D))), ((V)(0D)), ((V)(0.84)))))))).Spread(InvokeC(Arr(((V)(6D)), ((V)(9D))), "map", ref _mc1257[61], Fn((V _arrowThis1256, int _argc1249, V y_1255, V _a1252, V _a1253, V _a1254, V[] _rest1250) => {
return Call(arcW_15, V.Undef, ((V)(0D)), y_1255, ((V)(0D)), ((V)((R0_1239 + 0.6))), ((V)((R0_1239 + 0.6))), ((V)(0.8)), ((V)(1.2)), ((V)(4.4)), ((V)((4.4 + (2D * PI_64)))), ((V)("#e86a10")), Call(pt_32, V.Undef, Lit(ref _sh[75], _ln[75], ((V)(24D)))));
}, 1, "", true))).V;
}, 0, "", true);
SetC(D_1240, "build", Fn((V _arrowThis1265, int _argc1258, V P_1264, V _a1261, V _a1262, V _a1263, V[] _rest1259) => {
return (Truthy(tip_1236) ? Arr() : Call(body_1241, V.Undef));
}, 1, "", true), ref _ic1266[74]);
if (Truthy(tip_1236)) {
SetC(D_1240, "build", FnTup((V _arrowThis1274, int _argc1267, V P_1273, V _a1270, V _a1271, V _a1272, V[] _rest1268) => {
return new Tup(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.1)), ((V)(1D)), ((V)("#000000")), Lit(ref _sh[76], _ln[76], ((V)(0D)))));
}, 1, "", true), ref _ic1266[75]);
}
SetC(D_1240, "layers", (Truthy(tip_1236) ? Arr(Lit(ref _sh[77], _ln[77], body_1241, Fn((V _arrowThis1283, int _argc1275, V p_1281, V s_1282, V _a1279, V _a1280, V[] _rest1276) => {
MC[] _mc1287 = _mc;
V piv_1284 = default;
V k_1285 = default;
V end_1286 = default;
piv_1284 = Call(p_1281, V.Undef, ((V)(R0_1239)), ((V)(0D)), ((V)(0D)));
k_1285 = Call(kOf_57, V.Undef, p_1281);
end_1286 = ((V)(string.Concat("90 ", ToStr(Call(P2_22, V.Undef, piv_1284)))));
return ((V)(JsStrBuf.Begin().V(InvokeC(((V)(string.Concat("<g>", ToStr(Call(onceT_36, V.Undef, ((V)("rotate")), ((V)(string.Concat("0 ", ToStr(Call(P2_22, V.Undef, piv_1284)), ";-12 ", ToStr(Call(P2_22, V.Undef, piv_1284)), ";95 ", ToStr(Call(P2_22, V.Undef, piv_1284)), ";86 ", ToStr(Call(P2_22, V.Undef, piv_1284)), ";90 ", ToStr(Call(P2_22, V.Undef, piv_1284))))), ((V)("0;0.2;0.62;0.8;1")), ((V)(1.1)))), "<g transform=\"translate(0 0)\">", ToStr(s_1282), "</g></g>"))), "replace", ref _mc1287[62], ((V)("<g transform=\"translate(0 0)\">")), ((V)(string.Concat("<g>", ""))))).S("").End()));
return default;
}, 2, "wrap", true))) : Arr()), ref _ic1266[76]);
SetC(D_1240, "fx", Fn((V _arrowThis1295, int _argc1288, V c_1294, V _a1291, V _a1292, V _a1293, V[] _rest1289) => {
IC[] _ic1300 = _ic;
V p_1296 = default;
V k_1297 = default;
JsStrBuf f_1298 = null;
JsStrBuf un_1299 = null;
p_1296 = GetC(c_1294, "p", ref _ic1300[77]);
k_1297 = GetC(c_1294, "k", ref _ic1300[78]);
f_1298 = new JsStrBuf("");
un_1299 = JsStrBuf.Local("");
if (!(Truthy(tip_1236))) {
V q_1301 = default;
q_1301 = Call(p_1296, V.Undef, ((V)(0D)), ((V)(H_1238)), ((V)(0D)));
f_1298.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_1296, ((V)((H_1238 + 0.05))))), "\"><circle r=\"", ToStr(Call(f1_18, V.Undef, ((V)((R0_1239 * 0.84))))), "\" fill=\"#f8923a\"/><circle r=\"", ToStr(Call(f1_18, V.Undef, ((V)((R0_1239 * 0.6))))), "\" fill=\"none\" stroke=\"#d85a08\" stroke-width=\"0.6\"/><text x=\"0\" y=\"1.6\" text-anchor=\"middle\" font-family=\"Arial Black, Arial\" font-size=\"4\" font-weight=\"900\" fill=\"#d85a08\">5 GAL</text></g>"));
_ = q_1301;
} else {
un_1299.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_1296, ((V)(0.3)))), "\"><ellipse cx=\"-14\" cy=\"6\" rx=\"2\" ry=\"1.4\" fill=\"#7ac8e8\" opacity=\"0.7\">", ToStr(Call(once_35, V.Undef, ((V)("rx")), ((V)("2;30;34")), ((V)("0;0.7;1")), ((V)(1.6)), ((V)(0.6)))), ToStr(Call(once_35, V.Undef, ((V)("ry")), ((V)("1.4;14;16")), ((V)("0;0.7;1")), ((V)(1.6)), ((V)(0.6)))), "</ellipse><ellipse cx=\"-14\" cy=\"6\" rx=\"1\" ry=\"1\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0\">", ToStr(Call(once_35, V.Undef, ((V)("opacity")), ((V)("0;0.8;0.3")), ((V)("0;0.3;1")), ((V)(1.8)), ((V)(0.7)))), ToStr(Call(once_35, V.Undef, ((V)("rx")), ((V)("1;24")), ((V)("0;1")), ((V)(1.8)), ((V)(0.7)))), ToStr(Call(once_35, V.Undef, ((V)("ry")), ((V)("1;11")), ((V)("0;1")), ((V)(1.8)), ((V)(0.7)))), "</ellipse></g>"));
Call(rep_19, V.Undef, ((V)(6D)), Fn((V _arrowThis1309, int _argc1302, V i_1308, V _a1305, V _a1306, V _a1307, V[] _rest1303) => {
V a_1310 = default;
V b_1311 = default;
Tup cc_1312 = default;
a_1310 = Call(p_1296, V.Undef, ((V)((-2D))), ((V)((6D + (ToNum(i_1308) * 1.2)))), ((V)(0D)));
b_1311 = Call(p_1296, V.Undef, ((V)(((-18D) - (ToNum(i_1308) * 3D)))), ((V)(0.3)), ((V)((4D + ((ToNum(i_1308) % 3D) * 3D)))));
cc_1312 = new Tup(((V)((ToNum(Add(GetI(a_1310, 0), GetI(b_1311, 0))) / 2D))), ((V)((ToNum(GetI(a_1310, 1)) - (6D * ToNum(k_1297))))));
f_1298.S(string.Concat("<circle r=\"", ToStr(Call(f1_18, V.Undef, ((V)(((0.8 + ((ToNum(i_1308) % 3D) * 0.3)) * ToNum(k_1297)))))), "\" fill=\"#bfe8f8\" opacity=\"0\"><animateMotion dur=\"0.7s\" begin=\"", ToStr(Call(n4_21, V.Undef, ((V)((0.55 + (ToNum(i_1308) * 0.08)))))), "s\" fill=\"freeze\" path=\"M", ToStr(Call(P2_22, V.Undef, a_1310)), "Q", ToStr(Call(f1_18, V.Undef, cc_1312.Get(0))), " ", ToStr(Call(f1_18, V.Undef, cc_1312.Get(1))), " ", ToStr(Call(P2_22, V.Undef, b_1311)), "\"/>", ToStr(Call(once_35, V.Undef, ((V)("opacity")), ((V)("0;1;0")), ((V)("0;0.3;1")), ((V)(0.7)), ((V)((0.55 + (ToNum(i_1308) * 0.08)))))), "</circle>"));
return default;
}, 1, "", true));
f_1298.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, Call(p_1296, V.Undef, ((V)((-26D))), ((V)(0D)), ((V)(12D))))), ") scale(", ToStr(Call(n4_21, V.Undef, k_1297)), ")\"><g opacity=\"0\">", ToStr(Call(once_35, V.Undef, ((V)("opacity")), ((V)("0;1")), ((V)("0;1")), ((V)(0.2)), ((V)(0.9)))), "<g>", ToStr(Call(onceT_36, V.Undef, ((V)("translate")), ((V)("18 -4;0 0")), ((V)("0;1")), ((V)(0.8)), ((V)(0.9)))), "<rect x=\"-3.4\" y=\"-3\" width=\"6.8\" height=\"3.4\" rx=\"0.8\" fill=\"#f2d23a\"/><rect x=\"-3.4\" y=\"-3.6\" width=\"6.8\" height=\"1.2\" rx=\"0.5\" fill=\"#3f8a34\"/></g></g></g>"));
}
return Lit(ref _sh[78], _ln[78], ((V)("")), ((V)(un_1299.Str)), ((V)(f_1298.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1296, V.Undef, ((V)((-40D))), ((V)(0D)), ((V)((-14D)))), Call(p_1296, V.Undef, ((V)(40D)), ((V)(0D)), ((V)(20D))), Call(p_1296, V.Undef, ((V)((-40D))), ((V)(0D)), ((V)(20D))), Call(p_1296, V.Undef, ((V)(16D)), ((V)((H_1238 + 6D))), ((V)(0D))), Call(p_1296, V.Undef, ((V)((H_1238 + 14D))), ((V)(18D)), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1266[79]);
return D_1240;
return default;
}, 1, "", true), ref _ic96[80]);
SetC(N_63, "zapper8", Fn((V _arrowThis1320, int _argc1313, V S_1319, V _a1316, V _a1317, V _a1318, V[] _rest1314) => {
IC[] _ic1338 = _ic;
double BY_1321 = 0;
V D_1322 = default;
BY_1321 = 70D;
D_1322 = Lit(ref _sh[80], _ln[80], ((V)(30D)), ((V)(30D)), ((V)(1D)), Fn((V _arrowThis1329, int _argc1323, V _a1325, V _a1326, V _a1327, V _a1328, V[] _rest1324) => {
return Lit(ref _sh[79], _ln[79], ((V)(BY_1321)), ((V)(40D)));
}, 0, "glow", true));
SetC(D_1322, "build", Fn((V _arrowThis1337, int _argc1330, V P_1336, V _a1333, V _a1334, V _a1335, V[] _rest1331) => {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(7D)), ((V)(2D)), ((V)("#6a6a6a")), Call(pt_32, V.Undef, Lit(ref _sh[81], _ln[81], ((V)(12D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0D)), ((V)(1.8)), ((V)((BY_1321 - 8D))), ((V)("#7a5a3a")), Call(wd_30, V.Undef, Lit(ref _sh[82], _ln[82], ((V)(10D))))), Call(box_12, V.Undef, ((V)(4D)), ((V)((BY_1321 - 8D))), ((V)(0D)), ((V)(9D)), ((V)(2D)), ((V)(2D)), ((V)("#2a2b30")), Call(mt_29, V.Undef, Lit(ref _sh[83], _ln[83], ((V)(0.4))))), Call(cyl_13, V.Undef, ((V)(10D)), ((V)((BY_1321 - 10D))), ((V)(0D)), ((V)(2.6)), ((V)(4D)), ((V)("#2a2b30")), Call(mt_29, V.Undef, Lit(ref _sh[84], _ln[84], ((V)(12D))))));
}, 1, "", true), ref _ic1338[81]);
SetC(D_1322, "fx", Fn((V _arrowThis1346, int _argc1339, V c_1345, V _a1342, V _a1343, V _a1344, V[] _rest1340) => {
MC[] _mc1361 = _mc;
IC[] _ic1352 = _ic;
V p_1347 = default;
V k_1348 = default;
JsStrBuf f_1349 = null;
V q_1350 = default;
V u_1351 = default;
p_1347 = GetC(c_1345, "p", ref _ic1352[82]);
k_1348 = GetC(c_1345, "k", ref _ic1352[83]);
f_1349 = new JsStrBuf("");
q_1350 = Call(p_1347, V.Undef, ((V)(10D)), ((V)((BY_1321 - 13D))), ((V)(0D)));
u_1351 = k_1348;
f_1349.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, q_1350)), ") scale(", ToStr(Call(n4_21, V.Undef, u_1351)), ")\"><circle cy=\"7\" r=\"16\" fill=\"#7a5aff\" opacity=\"0.18\" filter=\"url(#f7s)\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.14;0.24;0.14")), ((V)(1.6)))), "</circle><path d=\"M-5 0Q-6.4 7 -4 13Q0 16 4 13Q6.4 7 5 0Z\" fill=\"#cfe0ff\" opacity=\"0.55\"/><path d=\"M-4 2Q-5 7 -3 12Q0 14.4 3 12Q5 7 4 2Z\" fill=\"#8a7aff\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.75;1;0.8")), ((V)(0.4)))), "</path>")).V(InvokeC(Call(rep_19, V.Undef, ((V)(5D)), Fn((V _arrowThis1360, int _argc1353, V i_1359, V _a1356, V _a1357, V _a1358, V[] _rest1354) => {
return ((V)(string.Concat("<path d=\"M-4 ", NumStr((2.6 + (ToNum(i_1359) * 2.2))), "Q0 ", NumStr((3.6 + (ToNum(i_1359) * 2.2))), " 4 ", NumStr((2.6 + (ToNum(i_1359) * 2.2))), "\" stroke=\"#e8e0ff\" stroke-width=\"0.35\" fill=\"none\"/>")));
}, 1, "", true)), "join", ref _mc1361[63], ((V)("")))).V(InvokeC(Call(rep_19, V.Undef, ((V)(7D)), Fn((V _arrowThis1369, int _argc1362, V i_1368, V _a1365, V _a1366, V _a1367, V[] _rest1363) => {
return ((V)(string.Concat("<path d=\"M", NumStr(((-5D) + (ToNum(i_1368) * 1.66))), " 0V13\" stroke=\"#3a3c42\" stroke-width=\"0.4\"/>")));
}, 1, "", true)), "join", ref _mc1361[64], ((V)("")))).S("<rect x=\"-5.2\" y=\"-1\" width=\"10.4\" height=\"1.6\" rx=\"0.4\" fill=\"#2a2b30\"/><circle cy=\"15.6\" r=\"1\" fill=\"#2a2b30\"/>").S(string.Concat("<g opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0;1;0;0.8;0;0\" keyTimes=\"0;0.6;0.62;0.66;0.68;0.72;1\" dur=\"3.2s\" repeatCount=\"indefinite\"/><circle cy=\"7\" r=\"9\" fill=\"#ffffff\" filter=\"url(#f7b)\"/>", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(6D)), Fn((V _arrowThis1377, int _argc1370, V i_1376, V _a1373, V _a1374, V _a1375, V[] _rest1371) => {
double a_1378 = 0;
a_1378 = (((ToNum(i_1376) / 6D) * 2D) * PI_64);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_18, V.Undef, ((V)((FdLibm.Cos(a_1378) * 3D))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((7D + (FdLibm.Sin(a_1378) * 3D)))))), "L", ToStr(Call(f1_18, V.Undef, ((V)((FdLibm.Cos((a_1378 + 0.3)) * 7D))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((7D + (FdLibm.Sin((a_1378 + 0.3)) * 6D)))))), "L", ToStr(Call(f1_18, V.Undef, ((V)((FdLibm.Cos(a_1378) * 10D))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((7D + (FdLibm.Sin(a_1378) * 9D)))))), "\" stroke=\"#ffffff\" stroke-width=\"0.6\" fill=\"none\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1361[65], ((V)("")))), "<circle cx=\"3\" cy=\"4\" r=\"2.4\" fill=\"#4a4a4a\" opacity=\"0.5\" filter=\"url(#f7b)\"/></g></g>"));
Call(rep_19, V.Undef, ((V)(4D)), Fn((V _arrowThis1386, int _argc1379, V i_1385, V _a1382, V _a1383, V _a1384, V[] _rest1380) => {
double rx_1387 = 0;
double ry_1388 = 0;
double d_1389 = 0;
V pth_1390 = default;
rx_1387 = ((12D + (ToNum(i_1385) * 3D)) * ToNum(k_1348));
ry_1388 = ((6D + (ToNum(i_1385) * 1.6)) * ToNum(k_1348));
d_1389 = (2.6 + (ToNum(i_1385) * 0.7));
pth_1390 = ((V)(string.Concat("M", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(GetI(q_1350, 0)) - rx_1387))))), " ", ToStr(Call(f1_18, V.Undef, Add(GetI(q_1350, 1), ((V)((7D * ToNum(k_1348))))))), "a", ToStr(Call(f1_18, V.Undef, ((V)(rx_1387)))), " ", ToStr(Call(f1_18, V.Undef, ((V)(ry_1388)))), " 0 1 ", NumStr((ToNum(i_1385) % 2D)), " ", ToStr(Call(f1_18, V.Undef, ((V)((2D * rx_1387))))), " 0a", ToStr(Call(f1_18, V.Undef, ((V)(rx_1387)))), " ", ToStr(Call(f1_18, V.Undef, ((V)(ry_1388)))), " 0 1 ", NumStr((ToNum(i_1385) % 2D)), " ", ToStr(Call(f1_18, V.Undef, ((V)(((-2D) * rx_1387))))), " 0")));
f_1349.S(string.Concat("<g>", string.Concat("<animateMotion dur=\"", NumStr(d_1389), "s\" repeatCount=\"indefinite\" path=\"", ToStr(pth_1390), "\"/>"), "<g transform=\"scale(", ToStr(Call(n4_21, V.Undef, k_1348)), ")\"><ellipse rx=\"0.8\" ry=\"0.5\" fill=\"#5a4a3a\"/><path d=\"M0 0L-1.6 -1.4L-0.6 0L-1.6 1.4Z\" fill=\"#cbb89a\" opacity=\"0.85\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.9;0.3;0.9")), ((V)(0.12)))), "</path><path d=\"M0 0L1.6 -1.4L0.6 0L1.6 1.4Z\" fill=\"#cbb89a\" opacity=\"0.85\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.3;0.9;0.3")), ((V)(0.12)))), "</path></g></g>"));
return default;
}, 1, "", true));
return Lit(ref _sh[85], _ln[85], FDEF_50, ((V)(f_1349.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1347, V.Undef, ((V)((-12D))), ((V)(0D)), ((V)((-10D)))), Call(p_1347, V.Undef, ((V)(12D)), ((V)(0D)), ((V)(10D))), Call(p_1347, V.Undef, ((V)((-20D))), ((V)((BY_1321 + 10D))), ((V)(0D))), Call(p_1347, V.Undef, ((V)(36D)), ((V)((BY_1321 + 10D))), ((V)(0D))), Call(p_1347, V.Undef, ((V)(10D)), ((V)((BY_1321 - 30D))), ((V)(0D)))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic1338[84]);
return D_1322;
return default;
}, 1, "", true), ref _ic96[85]);
SetC(N_63, "drones8", Fn((V _arrowThis1398, int _argc1391, V S_1397, V _a1394, V _a1395, V _a1396, V[] _rest1392) => {
IC[] _ic1415 = _ic;
V D_1399 = default;
D_1399 = Lit(ref _sh[87], _ln[87], ((V)(80D)), ((V)(80D)), ((V)(1D)), Fn((V _arrowThis1406, int _argc1400, V _a1402, V _a1403, V _a1404, V _a1405, V[] _rest1401) => {
return Lit(ref _sh[86], _ln[86], ((V)(30D)), ((V)(60D)));
}, 0, "glow", true));
SetC(D_1399, "build", FnTup((V _arrowThis1414, int _argc1407, V P_1413, V _a1410, V _a1411, V _a1412, V[] _rest1408) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(12D)), ((V)(3D)), ((V)("#26272b")), Call(mt_29, V.Undef, Lit(ref _sh[88], _ln[88], ((V)(24D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.85))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(8D)), ((V)(1D)), ((V)("#c9ff7a")), Lit(ref _sh[89], _ln[89], ((V)(1D)), ((V)(20D)))));
}, 1, "", true), ref _ic1415[86]);
SetC(D_1399, "fx", Fn((V _arrowThis1423, int _argc1416, V c_1422, V _a1419, V _a1420, V _a1421, V[] _rest1417) => {
IC[] _ic1428 = _ic;
V p_1424 = default;
V k_1425 = default;
JsStrBuf f_1426 = null;
V R_1427 = default;
p_1424 = GetC(c_1422, "p", ref _ic1428[87]);
k_1425 = GetC(c_1422, "k", ref _ic1428[88]);
f_1426 = new JsStrBuf("");
R_1427 = Call(rng_20, V.Undef, ((V)("drn")));
Call(rep_19, V.Undef, ((V)(18D)), Fn((V _arrowThis1436, int _argc1429, V i_1435, V _a1432, V _a1433, V _a1434, V[] _rest1430) => {
MC[] _mc1455 = _mc;
double g_1437 = 0;
double cx_1438 = 0;
double cy_1439 = 0;
double ph_1440 = 0;
double rr_1441 = 0;
double d_1442 = 0;
V pts_1443 = default;
V pth_1444 = default;
V col_1445 = default;
g_1437 = (ToNum(i_1435) % 3D);
cx_1438 = 0D;
cy_1439 = (34D + (g_1437 * 10D));
ph_1440 = (((ToNum(i_1435) / 18D) * 2D) * PI_64);
rr_1441 = (18D + (g_1437 * 8D));
d_1442 = (9D + (g_1437 * 3D));
pts_1443 = Call(rep_19, V.Undef, ((V)(25D)), Fn((V _arrowThis1453, int _argc1446, V j_1452, V _a1449, V _a1450, V _a1451, V[] _rest1447) => {
double t_1454 = 0;
t_1454 = (((ToNum(j_1452) / 24D) * 2D) * PI_64);
return Call(p_1424, V.Undef, ((V)((cx_1438 + (FdLibm.Cos((t_1454 + ph_1440)) * rr_1441)))), ((V)((cy_1439 + (FdLibm.Sin(((2D * t_1454) + ph_1440)) * (6D + (g_1437 * 2D)))))), ((V)((((FdLibm.Sin((t_1454 + ph_1440)) * rr_1441) * 0.9) * ((g_1437 == 1D) ? (-1D) : 1D)))));
return default;
}, 1, "", true));
pth_1444 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_1443, "map", ref _mc1455[66], P2_22), "join", ref _mc1455[67], ((V)("L")))).S("Z").End()));
col_1445 = GetIdx(Arr(((V)("#c9ff7a")), ((V)("#ffe66a")), ((V)("#9af0ff"))), g_1437);
f_1426.S(string.Concat("<g>", ToStr(Call(amo_68, V.Undef, pth_1444, ((V)(d_1442)), ((V)((((-ToNum(i_1435)) * d_1442) / 18D))))), "<circle r=\"", ToStr(Call(f1_18, V.Undef, ((V)((4D * ToNum(k_1425)))))), "\" fill=\"", ToStr(col_1445), "\" opacity=\"0.25\" filter=\"url(#f7b)\"/><g transform=\"scale(", ToStr(Call(n4_21, V.Undef, k_1425)), ")\"><ellipse rx=\"2.2\" ry=\"0.5\" fill=\"#9aa1ad\" opacity=\"0.5\">", ToStr(Call(an_26, V.Undef, ((V)("rx")), ((V)("2.2;1.2;2.2")), ((V)(0.1)))), "</ellipse><circle r=\"0.9\" fill=\"#2a2b30\"/><circle cy=\"0.6\" r=\"0.6\" fill=\"", ToStr(col_1445), "\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("1;0.5;1")), Call(n4_21, V.Undef, Add(((V)(1D)), Call(R_1427, V.Undef))), ((V)((-ToNum(Call(R_1427, V.Undef))))))), "</circle></g></g>"));
return default;
}, 1, "", true));
f_1426.S(string.Concat("<path d=\"", ToStr(Call(sp_41, V.Undef, p_1424, Call(ellPts_39, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(11D)), ((V)(11D)), ((V)(30D))), ((V)(3D)))), "\" fill=\"none\" stroke=\"#c9ff7a\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.6 * ToNum(k_1425)))))), "\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.4;1;0.4")), ((V)(2D)))), "</path>"));
return Lit(ref _sh[90], _ln[90], FDEF_50, ((V)(f_1426.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1424, V.Undef, ((V)((-40D))), ((V)(0D)), ((V)((-40D)))), Call(p_1424, V.Undef, ((V)(40D)), ((V)(0D)), ((V)(40D))), Call(p_1424, V.Undef, ((V)((-40D))), ((V)(70D)), ((V)(0D))), Call(p_1424, V.Undef, ((V)(40D)), ((V)(70D)), ((V)(0D))), Call(p_1424, V.Undef, ((V)(0D)), ((V)(80D)), ((V)(0D)))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic1415[89]);
return D_1399;
return default;
}, 1, "", true), ref _ic96[90]);
PL9_89 = NewObj(0).V;
BALL_90 = Fn((V _arrowThis1464, int _argc1456, V r_1462, V kind_1463, V _a1460, V _a1461, V[] _rest1457) => {
return ((V)((SEqS(kind_1463, "soccer") ? string.Concat("<circle r=\"", ToStr(r_1462), "\" fill=\"#fbfbf6\" stroke=\"#1d1e22\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.08))))), "\"/><path d=\"M0 ", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.38))))), "L", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.36))))), " ", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.12))))), "L", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.22))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.3))))), "L", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.22))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.3))))), "L", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.36))))), " ", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.12))))), "Z\" fill=\"#1d1e22\"/><circle cx=\"", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.35))))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.4))))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.25))))), "\" fill=\"#ffffff\" opacity=\"0.5\"/>") : (SEqS(kind_1463, "bball") ? string.Concat("<circle r=\"", ToStr(r_1462), "\" fill=\"#e8742a\" stroke=\"#5a2a10\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.08))))), "\"/><path d=\"M", NumStr((-ToNum(r_1462))), " 0H", ToStr(r_1462), "M0 ", NumStr((-ToNum(r_1462))), "V", ToStr(r_1462), "M", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.7))))), " ", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.7))))), "Q0 0 ", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.7))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.7))))), "M", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.7))))), " ", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.7))))), "Q0 0 ", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.7))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.7))))), "\" stroke=\"#5a2a10\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.08))))), "\" fill=\"none\"/>") : (SEqS(kind_1463, "tennis") ? string.Concat("<circle r=\"", ToStr(r_1462), "\" fill=\"#d8f23a\" stroke=\"#8aa81a\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.08))))), "\"/><path d=\"M", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.8))))), " ", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.5))))), "Q0 ", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.2))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.8))))), " ", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.5))))), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.12))))), "\" fill=\"none\"/>") : string.Concat("<circle r=\"", ToStr(r_1462), "\" fill=\"", ToStr((kind_1463 is var _t1465 && Truthy(_t1465) ? _t1465 : ((V)("#ffffff")))), "\" stroke=\"#4a4a4a\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.08))))), "\"/><circle cx=\"", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.35))))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, ((V)(((-ToNum(r_1462)) * 0.35))))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(r_1462) * 0.3))))), "\" fill=\"#ffffff\" opacity=\"0.55\"/>"))))));
}, 2, "", true);
turf_91 = Fn((V _arrowThis1479, int _argc1466, V p_1472, V x_1473, V z_1474, V hx_1475, V[] _rest1467) => {
MC[] _mc1488 = _mc;
V hz_1476 = default;
V c1_1477 = default;
V c2_1478 = default;
hz_1476 = (_argc1466 > 4 ? _rest1467[0] : V.Undef);
c1_1477 = (_argc1466 > 5 ? _rest1467[1] : V.Undef);
c2_1478 = (_argc1466 > 6 ? _rest1467[2] : V.Undef);
return ((V)(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_1472, ((V)(0.3)))), "\"><rect x=\"", NumStr((ToNum(x_1473) - ToNum(hx_1475))), "\" y=\"", NumStr((ToNum(z_1474) - ToNum(hz_1476))), "\" width=\"", NumStr((2D * ToNum(hx_1475))), "\" height=\"", NumStr((2D * ToNum(hz_1476))), "\" rx=\"3\" fill=\"", ToStr(c1_1477), "\"/>", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(System.Math.Floor((ToNum(hx_1475) / 6D)))), Fn((V _arrowThis1487, int _argc1480, V i_1486, V _a1483, V _a1484, V _a1485, V[] _rest1481) => {
return ((V)((NumTruthy((ToNum(i_1486) % 2D)) ? "" : string.Concat("<rect x=\"", NumStr(((ToNum(x_1473) - ToNum(hx_1475)) + (ToNum(i_1486) * 12D))), "\" y=\"", NumStr((ToNum(z_1474) - ToNum(hz_1476))), "\" width=\"12\" height=\"", NumStr((2D * ToNum(hz_1476))), "\" fill=\"", ToStr(c2_1478), "\" opacity=\"0.5\"/>"))));
}, 1, "", true)), "join", ref _mc1488[68], ((V)("")))), "</g>")));
}, 7, "", true);
ballFly_92 = Fn((V _arrowThis1502, int _argc1489, V p_1495, V k_1496, V pts_1497, V d_1498, V[] _rest1490) => {
MC[] _mc1511 = _mc;
V body_1499 = default;
V s_1500 = default;
V b_1501 = default;
body_1499 = (_argc1489 > 4 ? _rest1490[0] : V.Undef);
s_1500 = (_argc1489 > 5 ? _rest1490[1] : V.Undef);
b_1501 = (_argc1489 > 6 ? _rest1490[2] : V.Undef);
return ((V)(string.Concat("<g>", ToStr(Call(amo_68, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_1497, "map", ref _mc1511[69], Fn((V _arrowThis1510, int _argc1503, V q_1509, V _a1506, V _a1507, V _a1508, V[] _rest1504) => {
return Call(P2_22, V.Undef, CallSpread1(p_1495, V.Undef, q_1509));
}, 1, "", true)), "join", ref _mc1511[70], ((V)("L")))).End())), d_1498, b_1501)), "<g transform=\"scale(", ToStr(Call(n4_21, V.Undef, ((V)((ToNum(k_1496) * ToNum((s_1500 is var _t1512 && Truthy(_t1512) ? _t1512 : ((V)(1D))))))))), ")\">", ToStr(body_1499), "</g></g>")));
}, 7, "", true);
SetC(N_63, "goal8", Fn((V _arrowThis1520, int _argc1513, V S_1519, V _a1516, V _a1517, V _a1518, V[] _rest1514) => {
IC[] _ic1534 = _ic;
double W_1521 = 0;
double H_1522 = 0;
double DP_1523 = 0;
V pl_1524 = default;
V D_1525 = default;
W_1521 = 44D;
H_1522 = 32D;
DP_1523 = 22D;
pl_1524 = Call(isPlay_53, V.Undef, S_1519);
D_1525 = Lit(ref _sh[91], _ln[91], ((V)(140D)), ((V)(120D)));
SetC(D_1525, "build", FnTup((V _arrowThis1533, int _argc1526, V P_1532, V _a1529, V _a1530, V _a1531, V[] _rest1527) => {
return new Tup(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(2D)), ((V)(0.1)), ((V)(2D)), ((V)("#ffffff")), Lit(ref _sh[92], _ln[92], ((V)(0D)))));
}, 1, "", true), ref _ic1534[91]);
SetC(D_1525, "fx", Fn((V _arrowThis1542, int _argc1535, V c_1541, V _a1538, V _a1539, V _a1540, V[] _rest1536) => {
MC[] _mc1588 = _mc;
IC[] _ic1552 = _ic;
V p_1543 = default;
V k_1544 = default;
JsStrBuf f_1545 = null;
JsStrBuf bk_1546 = null;
V un_1547 = default;
V post_1548 = default;
V bx_1549 = default;
JsStrBuf net_1550 = null;
V NET_1551 = default;
p_1543 = GetC(c_1541, "p", ref _ic1552[92]);
k_1544 = GetC(c_1541, "k", ref _ic1552[93]);
f_1545 = JsStrBuf.Local("");
bk_1546 = JsStrBuf.Local("");
un_1547 = ((V)(JsStrBuf.Begin().V(Call(turf_91, V.Undef, p_1543, ((V)(0D)), ((V)(22D)), ((V)(66D)), ((V)(46D)), ((V)("#5aa844")), ((V)("#6fbf54")))).S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_1543, ((V)(0.35)))), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1\"><path d=\"M", NumStr(((-W_1521) - 12D)), " 0V22H", NumStr((W_1521 + 12D)), "V0M", NumStr(((-W_1521) + 8D)), " 0V9H", NumStr((W_1521 - 8D)), "V0\"/><path d=\"M-14 22A14 10 0 0 0 14 22\"/><circle cx=\"0\" cy=\"16\" r=\"0.9\" fill=\"#ffffff\"/></g>")).End()));
post_1548 = Arr(Arr(((V)((-W_1521))), ((V)(0D)), ((V)(0D))), Arr(((V)((-W_1521))), ((V)(H_1522)), ((V)(0D))), Arr(((V)(W_1521)), ((V)(H_1522)), ((V)(0D))), Arr(((V)(W_1521)), ((V)(0D)), ((V)(0D))));
bx_1549 = Arr(Arr(((V)((-W_1521))), ((V)((H_1522 - 6D))), ((V)((-DP_1523)))), Arr(((V)(W_1521)), ((V)((H_1522 - 6D))), ((V)((-DP_1523)))));
net_1550 = new JsStrBuf("");
NET_1551 = ((V)("#f4f4f0"));
Call(rep_19, V.Undef, ((V)(12D)), Fn((V _arrowThis1560, int _argc1553, V i_1559, V _a1556, V _a1557, V _a1558, V[] _rest1554) => {
double x_1561 = 0;
x_1561 = ((-W_1521) + (ToNum(i_1559) * ((2D * W_1521) / 11D)));
net_1550.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, Call(p_1543, V.Undef, ((V)(x_1561)), ((V)(H_1522)), ((V)(0D))))), "L", ToStr(Call(P2_22, V.Undef, Call(p_1543, V.Undef, ((V)(x_1561)), ((V)((H_1522 - 6D))), ((V)((-DP_1523)))))), "L", ToStr(Call(P2_22, V.Undef, Call(p_1543, V.Undef, ((V)(x_1561)), ((V)(0D)), ((V)(((-DP_1523) - 4D)))))), "\" stroke=\"", ToStr(NET_1551), "\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.3 * ToNum(k_1544)))))), "\" fill=\"none\" opacity=\"0.8\"/>"));
return default;
}, 1, "", true));
Call(rep_19, V.Undef, ((V)(7D)), Fn((V _arrowThis1569, int _argc1562, V i_1568, V _a1565, V _a1566, V _a1567, V[] _rest1563) => {
double t_1570 = 0;
t_1570 = (ToNum(i_1568) / 6D);
net_1550.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, Call(p_1543, V.Undef, ((V)((-W_1521))), ((V)((H_1522 * (1D - t_1570)))), ((V)((((-DP_1523) * ((t_1570 < 0.2) ? (t_1570 * 5D) : 1D)) - (4D * t_1570))))))), "L", ToStr(Call(P2_22, V.Undef, Call(p_1543, V.Undef, ((V)(W_1521)), ((V)((H_1522 * (1D - t_1570)))), ((V)((((-DP_1523) * ((t_1570 < 0.2) ? (t_1570 * 5D) : 1D)) - (4D * t_1570))))))), "\" stroke=\"", ToStr(NET_1551), "\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.3 * ToNum(k_1544)))))), "\" opacity=\"0.8\"/>"));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-W_1521))), ((V)(W_1521))), "forEach", ref _mc1588[71], Fn((V _arrowThis1578, int _argc1571, V x_1577, V _a1574, V _a1575, V _a1576, V[] _rest1572) => {
Call(rep_19, V.Undef, ((V)(6D)), Fn((V _arrowThis1586, int _argc1579, V i_1585, V _a1582, V _a1583, V _a1584, V[] _rest1580) => {
double t_1587 = 0;
t_1587 = (ToNum(i_1585) / 5D);
net_1550.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, Call(p_1543, V.Undef, x_1577, ((V)((H_1522 * t_1587))), ((V)(0D))))), "L", ToStr(Call(P2_22, V.Undef, Call(p_1543, V.Undef, x_1577, ((V)(((H_1522 - 6D) * t_1587))), ((V)(((-DP_1523) - (4D * (1D - t_1587)))))))), "\" stroke=\"", ToStr(NET_1551), "\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.3 * ToNum(k_1544)))))), "\" opacity=\"0.7\"/>"));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
bk_1546.S(string.Concat("<g>", ToStr((Truthy(pl_1524) ? Call(atV_34, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)("0 0")), ((V)(string.Concat(ToStr(Call(f1_18, V.Undef, ((V)(((-1D) * ToNum(k_1544)))))), " ", ToStr(Call(f1_18, V.Undef, ((V)(((-2D) * ToNum(k_1544))))))))), ((V)("0 0")), ((V)("0 0"))), ((V)(4D))) : ((V)("")))), net_1550.Str, "</g>")).V(Call(tube_45, V.Undef, InvokeC(bx_1549, "map", ref _mc1588[72], Fn((V _arrowThis1596, int _argc1589, V q_1595, V _a1592, V _a1593, V _a1594, V[] _rest1590) => {
return CallSpread1(p_1543, V.Undef, q_1595);
}, 1, "", true)), ((V)(0.8)), k_1544, ((V)("#d8d8d4")))).V(Call(tube_45, V.Undef, Arr(Call(p_1543, V.Undef, ((V)((-W_1521))), ((V)(0D)), ((V)(((-DP_1523) - 4D)))), Call(p_1543, V.Undef, ((V)((-W_1521))), ((V)((H_1522 - 6D))), ((V)((-DP_1523)))), Call(p_1543, V.Undef, ((V)((-W_1521))), ((V)(H_1522)), ((V)(0D)))), ((V)(0.8)), k_1544, ((V)("#d8d8d4")))).V(Call(tube_45, V.Undef, Arr(Call(p_1543, V.Undef, ((V)(W_1521)), ((V)(0D)), ((V)(((-DP_1523) - 4D)))), Call(p_1543, V.Undef, ((V)(W_1521)), ((V)((H_1522 - 6D))), ((V)((-DP_1523)))), Call(p_1543, V.Undef, ((V)(W_1521)), ((V)(H_1522)), ((V)(0D)))), ((V)(0.8)), k_1544, ((V)("#d8d8d4"))));
f_1545.V(Call(tube_45, V.Undef, InvokeC(post_1548, "map", ref _mc1588[73], Fn((V _arrowThis1604, int _argc1597, V q_1603, V _a1600, V _a1601, V _a1602, V[] _rest1598) => {
return CallSpread1(p_1543, V.Undef, q_1603);
}, 1, "", true)), ((V)(1.8)), k_1544, ((V)("#ffffff")), ((V)("#ffffff")), ((V)("#6a6a60"))));
if (Truthy(pl_1524)) {
f_1545.V(Call(ballFly_92, V.Undef, p_1543, k_1544, Arr(Arr(((V)((-30D))), ((V)(2.2)), ((V)(54D))), Arr(((V)((-10D))), ((V)(2.2)), ((V)(46D))), Arr(((V)((-10D))), ((V)(2.2)), ((V)(46D))), Arr(((V)(18D)), ((V)(2.2)), ((V)(40D))), Arr(((V)(18D)), ((V)(2.2)), ((V)(40D))), Arr(((V)(8D)), ((V)(12D)), ((V)(18D))), Arr(((V)(6D)), ((V)(18D)), ((V)((-4D)))), Arr(((V)(4D)), ((V)(3D)), ((V)((-16D)))), Arr(((V)(0D)), ((V)(2.2)), ((V)(54D))), Arr(((V)((-30D))), ((V)(2.2)), ((V)(54D)))), ((V)(4D)), Call(BALL_90, V.Undef, ((V)(2.6)), ((V)("soccer")))));
} else {
f_1545.V(Call(at_72, V.Undef, p_1543, k_1544, ((V)(0D)), ((V)(2.6)), ((V)(16D)), ((V)(1D)), Call(BALL_90, V.Undef, ((V)(2.6)), ((V)("soccer")))));
}
return Lit(ref _sh[93], _ln[93], ((V)("")), un_1547, ((V)(bk_1546.Str)), ((V)(f_1545.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1543, V.Undef, ((V)((-66D))), ((V)(0D)), ((V)((-26D)))), Call(p_1543, V.Undef, ((V)(66D)), ((V)(0D)), ((V)(70D))), Call(p_1543, V.Undef, ((V)((-66D))), ((V)(0D)), ((V)(70D))), Call(p_1543, V.Undef, ((V)(66D)), ((V)(0D)), ((V)((-26D)))), Call(p_1543, V.Undef, ((V)((-W_1521))), ((V)((H_1522 + 8D))), ((V)(0D))), Call(p_1543, V.Undef, ((V)(W_1521)), ((V)((H_1522 + 8D))), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1534[94]);
return D_1525;
return default;
}, 1, "", true), ref _ic96[95]);
SetC(PL9_89, "goal8", FnTup((V _arrowThis1611, int _argc1605, V _a1607, V _a1608, V _a1609, V _a1610, V[] _rest1606) => {
return new Tup(Lit(ref _sh[94], _ln[94], ((V)(0D)), ((V)(6D)), ((V)("front")), ((V)("gkeep"))), Lit(ref _sh[95], _ln[95], ((V)((-24D))), ((V)(52D)), ((V)("back")), ((V)("grun"))), Lit(ref _sh[96], _ln[96], ((V)(20D)), ((V)(42D)), ((V)("back")), ((V)("gkick")), ((V)(0.3))));
}, 0, "", true), ref _ic96[96]);
SetC(N_63, "hoop8", Fn((V _arrowThis1619, int _argc1612, V S_1618, V _a1615, V _a1616, V _a1617, V[] _rest1613) => {
IC[] _ic1632 = _ic;
V pl_1620 = default;
double RY_1621 = 0;
double BZ_1622 = 0;
V D_1623 = default;
pl_1620 = Call(isPlay_53, V.Undef, S_1618);
RY_1621 = 64D;
BZ_1622 = (-30D);
D_1623 = Lit(ref _sh[97], _ln[97], ((V)(110D)), ((V)(110D)));
SetC(D_1623, "build", Fn((V _arrowThis1631, int _argc1624, V P_1630, V _a1627, V _a1628, V _a1629, V[] _rest1625) => {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((BZ_1622 - 8D))), ((V)(4D)), ((V)(2D)), ((V)("#3a3c42")), Call(mt_29, V.Undef, Lit(ref _sh[98], _ln[98], ((V)(12D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((BZ_1622 - 8D))), ((V)(1.8)), ((V)((RY_1621 + 14D))), ((V)("#3a3c42")), Call(mt_29, V.Undef, Lit(ref _sh[99], _ln[99], ((V)(12D)), ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((RY_1621 - 2D))), ((V)((BZ_1622 + 0.6))), ((V)(34D)), ((V)(22D)), ((V)(1.2)), ((V)("#e8f4f8")), Lit(ref _sh[100], _ln[100], ((V)(0.55)), ((V)("metal")), ((V)(1D)), ((V)(1D)))), Call(box_12, V.Undef, ((V)(0D)), ((V)((RY_1621 + 2D))), ((V)((BZ_1622 - 4D))), ((V)(6D)), ((V)(2D)), ((V)(8D)), ((V)("#3a3c42")), Call(mt_29, V.Undef, Lit(ref _sh[101], _ln[101], ((V)(0.4))))));
}, 1, "", true), ref _ic1632[97]);
SetC(D_1623, "fx", Fn((V _arrowThis1640, int _argc1633, V c_1639, V _a1636, V _a1637, V _a1638, V[] _rest1634) => {
MC[] _mc1656 = _mc;
IC[] _ic1647 = _ic;
V p_1641 = default;
V k_1642 = default;
JsStrBuf f_1643 = null;
V un_1644 = default;
V rim_1645 = default;
JsStrBuf net_1646 = null;
p_1641 = GetC(c_1639, "p", ref _ic1647[98]);
k_1642 = GetC(c_1639, "k", ref _ic1647[99]);
f_1643 = JsStrBuf.Local("");
un_1644 = ((V)(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_1641, ((V)(0.3)))), "\"><rect x=\"-50\" y=\"-36\" width=\"100\" height=\"90\" rx=\"2\" fill=\"#bdb8ae\"/>", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(8D)), Fn((V _arrowThis1655, int _argc1648, V i_1654, V _a1651, V _a1652, V _a1653, V[] _rest1649) => {
return ((V)(string.Concat("<path d=\"M-50 ", NumStr(((-36D) + (ToNum(i_1654) * 12D))), "H50\" stroke=\"#a8a398\" stroke-width=\"0.4\"/>")));
}, 1, "", true)), "join", ref _mc1656[74], ((V)("")))), "<path d=\"M-14 -34V8H14V-34M-14 8A14 14 0 0 0 14 8M-44 -34V-10A44 44 0 0 0 44 -10V-34\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1\"/></g>")));
f_1643.S(string.Concat("<g transform=\"", ToStr(Call(plane_24, V.Undef, p_1641, ((V)((BZ_1622 + 1.25))), ((V)((RY_1621 + 20D))), ((V)((-17D))))), "\"><rect x=\"0.6\" y=\"0.6\" width=\"32.8\" height=\"20.8\" rx=\"1\" fill=\"none\" stroke=\"#e8343c\" stroke-width=\"1.2\"/><rect x=\"11\" y=\"9\" width=\"12\" height=\"9\" fill=\"none\" stroke=\"#e8343c\" stroke-width=\"0.9\"/></g>"));
rim_1645 = InvokeC(Call(ellPts_39, V.Undef, ((V)(0D)), ((V)((BZ_1622 + 9D))), ((V)(7D)), ((V)(7D)), ((V)(24D))), "map", ref _mc1656[75], Fn((V _arrowThis1668, int _argc1657, V _a1659, V _a1660, V _a1661, V _a1662, V[] _rest1658) => {
V x_1665 = default;
V z_1667 = default;
{ V _t1663 = ListOf(_a1659);
{ V _t1664 = GetIdx(_t1663, 0D);
x_1665 = _t1664; }
{ V _t1666 = GetIdx(_t1663, 1D);
z_1667 = _t1666; }
}
return Call(p_1641, V.Undef, x_1665, ((V)(RY_1621)), z_1667);
}, 1, "", true));
net_1646 = new JsStrBuf("");
Call(rep_19, V.Undef, ((V)(12D)), Fn((V _arrowThis1676, int _argc1669, V i_1675, V _a1672, V _a1673, V _a1674, V[] _rest1670) => {
double a_1677 = 0;
V t0_1678 = default;
V t1_1679 = default;
a_1677 = (((ToNum(i_1675) / 12D) * 2D) * PI_64);
t0_1678 = Call(p_1641, V.Undef, ((V)((7D * FdLibm.Cos(a_1677)))), ((V)(RY_1621)), ((V)(((BZ_1622 + 9D) + (7D * FdLibm.Sin(a_1677))))));
t1_1679 = Call(p_1641, V.Undef, ((V)((4D * FdLibm.Cos((a_1677 + 0.4))))), ((V)((RY_1621 - 10D))), ((V)(((BZ_1622 + 9D) + (4D * FdLibm.Sin((a_1677 + 0.4)))))));
net_1646.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, t0_1678)), "L", ToStr(Call(P2_22, V.Undef, t1_1679)), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.3 * ToNum(k_1642)))))), "\" opacity=\"0.9\"/>"));
return default;
}, 1, "", true));
net_1646.V(InvokeC(InvokeC(Arr(((V)(3.4)), ((V)(6.8))), "map", ref _mc1656[76], Fn((V _arrowThis1687, int _argc1680, V dy_1686, V _a1683, V _a1684, V _a1685, V[] _rest1681) => {
return ((V)(string.Concat("<path d=\"", ToStr(Call(sp_41, V.Undef, p_1641, Call(ellPts_39, V.Undef, ((V)(0D)), ((V)((BZ_1622 + 9D))), ((V)((7D - (ToNum(dy_1686) * 0.3)))), ((V)((7D - (ToNum(dy_1686) * 0.3)))), ((V)(20D))), ((V)((RY_1621 - ToNum(dy_1686)))))), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.3 * ToNum(k_1642)))))), "\" opacity=\"0.8\"/>")));
}, 1, "", true)), "join", ref _mc1656[77], ((V)(""))));
f_1643.S(string.Concat("<g>", ToStr((Truthy(pl_1620) ? Call(atV_34, V.Undef, ((V)("scale")), Arr(((V)("1 1")), ((V)("1 1")), ((V)("1 1.08")), ((V)("1 1")), ((V)("1 1"))), ((V)(3.2))) : ((V)("")))), net_1646.Str, "</g><path d=\"M", ToStr(InvokeC(InvokeC(rim_1645, "map", ref _mc1656[78], P2_22), "join", ref _mc1656[79], ((V)("L")))), "Z\" fill=\"none\" stroke=\"#e8642a\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((1D * ToNum(k_1642)))))), "\"/>"));
if (Truthy(pl_1620)) {
V sh_1688 = default;
sh_1688 = Arr(Arr(((V)((-24D))), ((V)(34D)), ((V)(30D))), Arr(((V)((-12D))), ((V)(70D)), ((V)(8D))), Arr(((V)(0D)), ((V)((RY_1621 + 4D))), ((V)((BZ_1622 + 9D)))), Arr(((V)(0D)), ((V)((RY_1621 - 8D))), ((V)((BZ_1622 + 9D)))), Arr(((V)(0D)), ((V)(2.6)), ((V)((BZ_1622 + 14D)))), Arr(((V)(4D)), ((V)(10D)), ((V)((BZ_1622 + 24D)))), Arr(((V)(12D)), ((V)(2.6)), ((V)(6D))), Arr(((V)(18D)), ((V)(12D)), ((V)(18D))), Arr(((V)(22D)), ((V)(2.6)), ((V)(26D))), Arr(((V)((-10D))), ((V)(20D)), ((V)(30D))), Arr(((V)((-24D))), ((V)(34D)), ((V)(30D))));
f_1643.V(Call(ballFly_92, V.Undef, p_1641, k_1642, sh_1688, ((V)(3.2)), Call(BALL_90, V.Undef, ((V)(2.6)), ((V)("bball")))));
} else {
f_1643.V(Call(at_72, V.Undef, p_1641, k_1642, ((V)(10D)), ((V)(2.6)), ((V)(6D)), ((V)(1D)), Call(BALL_90, V.Undef, ((V)(2.6)), ((V)("bball")))));
}
return Lit(ref _sh[102], _ln[102], ((V)("")), un_1644, ((V)(f_1643.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1641, V.Undef, ((V)((-50D))), ((V)(0D)), ((V)((-36D)))), Call(p_1641, V.Undef, ((V)(50D)), ((V)(0D)), ((V)(54D))), Call(p_1641, V.Undef, ((V)((-50D))), ((V)(0D)), ((V)(54D))), Call(p_1641, V.Undef, ((V)(50D)), ((V)(0D)), ((V)((-36D)))), Call(p_1641, V.Undef, ((V)(0D)), ((V)((RY_1621 + 24D))), ((V)(BZ_1622))), Call(p_1641, V.Undef, ((V)((-17D))), ((V)((RY_1621 + 22D))), ((V)(BZ_1622)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1632[100]);
return D_1623;
return default;
}, 1, "", true), ref _ic96[101]);
SetC(PL9_89, "hoop8", FnTup((V _arrowThis1695, int _argc1689, V _a1691, V _a1692, V _a1693, V _a1694, V[] _rest1690) => {
return new Tup(Lit(ref _sh[103], _ln[103], ((V)((-24D))), ((V)(30D)), ((V)("back")), ((V)("gjump"))), Lit(ref _sh[104], _ln[104], ((V)(16D)), ((V)(22D)), ((V)("back")), ((V)("grun")), ((V)(0.4))), Lit(ref _sh[105], _ln[105], ((V)(0D)), ((V)((-6D))), ((V)("front")), ((V)("gjump")), ((V)(0.6))));
}, 0, "", true), ref _ic96[102]);
SetC(N_63, "golf8", Fn((V _arrowThis1703, int _argc1696, V S_1702, V _a1699, V _a1700, V _a1701, V[] _rest1697) => {
IC[] _ic1714 = _ic;
V pl_1704 = default;
V D_1705 = default;
pl_1704 = Call(isPlay_53, V.Undef, S_1702);
D_1705 = Lit(ref _sh[106], _ln[106], ((V)(160D)), ((V)(110D)));
SetC(D_1705, "build", FnTup((V _arrowThis1713, int _argc1706, V P_1712, V _a1709, V _a1710, V _a1711, V[] _rest1707) => {
return new Tup(Call(box_12, V.Undef, ((V)(46D)), ((V)(0D)), ((V)((-40D))), ((V)(4D)), ((V)(44D)), ((V)(4D)), ((V)("#2a2b30")), Call(mt_29, V.Undef, Lit(ref _sh[107], _ln[107], ((V)(0.6))))), Call(box_12, V.Undef, ((V)((46D + 48D))), ((V)(0D)), ((V)((-40D))), ((V)(4D)), ((V)(44D)), ((V)(4D)), ((V)("#2a2b30")), Call(mt_29, V.Undef, Lit(ref _sh[108], _ln[108], ((V)(0.6))))), Call(box_12, V.Undef, ((V)(70D)), ((V)(18D)), ((V)((-40D))), ((V)(52D)), ((V)(28D)), ((V)(2D)), ((V)("#2a2b30")), Call(mt_29, V.Undef, Lit(ref _sh[109], _ln[109], ((V)(0.6))))));
}, 1, "", true), ref _ic1714[103]);
SetC(D_1705, "fx", Fn((V _arrowThis1722, int _argc1715, V c_1721, V _a1718, V _a1719, V _a1720, V[] _rest1716) => {
MC[] _mc1751 = _mc;
IC[] _ic1729 = _ic;
V p_1723 = default;
V k_1724 = default;
JsStrBuf f_1725 = null;
V blob_1726 = default;
V un_1727 = default;
V sc_1728 = default;
p_1723 = GetC(c_1721, "p", ref _ic1729[104]);
k_1724 = GetC(c_1721, "k", ref _ic1729[105]);
f_1725 = new JsStrBuf("");
blob_1726 = Call(rep_19, V.Undef, ((V)(20D)), FnTup((V _arrowThis1737, int _argc1730, V i_1736, V _a1733, V _a1734, V _a1735, V[] _rest1731) => {
double a_1738 = 0;
a_1738 = (((ToNum(i_1736) / 20D) * 2D) * PI_64);
return new Tup(((V)(((-10D) + (FdLibm.Cos(a_1738) * (62D + (FdLibm.Sin((a_1738 * 3D)) * 6D)))))), ((V)((4D + (FdLibm.Sin(a_1738) * (40D + (FdLibm.Cos((a_1738 * 2D)) * 5D)))))));
return default;
}, 1, "", true));
un_1727 = ((V)(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_1723, ((V)(0.3)))), "\"><path d=\"", ToStr(Call(lp_40, V.Undef, InvokeC(blob_1726, "map", ref _mc1751[80], FnTup((V _arrowThis1750, int _argc1739, V _a1741, V _a1742, V _a1743, V _a1744, V[] _rest1740) => {
V x_1747 = default;
V z_1749 = default;
{ V _t1745 = ListOf(_a1741);
{ V _t1746 = GetIdx(_t1745, 0D);
x_1747 = _t1746; }
{ V _t1748 = GetIdx(_t1745, 1D);
z_1749 = _t1748; }
}
return new Tup(((V)((ToNum(x_1747) * 1.08))), ((V)((ToNum(z_1749) * 1.1))));
}, 1, "", true)))), "\" fill=\"#4f9a3e\"/><path d=\"", ToStr(Call(lp_40, V.Undef, blob_1726)), "\" fill=\"#6fbf54\"/><path d=\"", ToStr(Call(lp_40, V.Undef, blob_1726)), "\" fill=\"url(#gf8)\"/>", ToStr(InvokeC(InvokeC(Arr(Arr(((V)((-48D))), ((V)(20D))), Arr(((V)((-10D))), ((V)((-18D)))), Arr(((V)(26D)), ((V)(24D)))), "map", ref _mc1751[81], Fn((V _arrowThis1763, int _argc1752, V _a1754, V _a1755, V _a1756, V _a1757, V[] _rest1753) => {
V x_1760 = default;
V z_1762 = default;
{ V _t1758 = ListOf(_a1754);
{ V _t1759 = GetIdx(_t1758, 0D);
x_1760 = _t1759; }
{ V _t1761 = GetIdx(_t1758, 1D);
z_1762 = _t1761; }
}
return ((V)(string.Concat("<ellipse cx=\"", ToStr(x_1760), "\" cy=\"", ToStr(z_1762), "\" rx=\"2.2\" ry=\"2.2\" fill=\"#1d2a1d\"/><ellipse cx=\"", ToStr(x_1760), "\" cy=\"", ToStr(z_1762), "\" rx=\"2.2\" ry=\"2.2\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.4\"/>")));
}, 1, "", true)), "join", ref _mc1751[82], ((V)("")))), "</g>")));
InvokeC(Arr(Arr(((V)((-48D))), ((V)(20D)), ((V)(1D))), Arr(((V)((-10D))), ((V)((-18D))), ((V)(2D))), Arr(((V)(26D)), ((V)(24D)), ((V)(3D)))), "forEach", ref _mc1751[83], Fn((V _arrowThis1778, int _argc1764, V _a1766, V i_1770, V _a1768, V _a1769, V[] _rest1765) => {
V b_1779 = default;
V t_1780 = default;
V x_1773 = default;
V z_1775 = default;
V n_1777 = default;
{ V _t1771 = ListOf(_a1766);
{ V _t1772 = GetIdx(_t1771, 0D);
x_1773 = _t1772; }
{ V _t1774 = GetIdx(_t1771, 1D);
z_1775 = _t1774; }
{ V _t1776 = GetIdx(_t1771, 2D);
n_1777 = _t1776; }
}
b_1779 = Call(p_1723, V.Undef, x_1773, ((V)(0D)), z_1775);
t_1780 = Call(p_1723, V.Undef, x_1773, ((V)(24D)), z_1775);
f_1725.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, b_1779)), "L", ToStr(Call(P2_22, V.Undef, t_1780)), "\" stroke=\"#f4f4f0\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.6 * ToNum(k_1724)))))), "\"/><g transform=\"translate(", ToStr(Call(P2_22, V.Undef, t_1780)), ") scale(", ToStr(Call(n4_21, V.Undef, k_1724)), ")\"><path d=\"M0 0L9 2L0 5Z\" fill=\"", ToStr(GetK(Arr(((V)("#e8343c")), ((V)("#f2c14a")), ((V)("#2f86c8"))), i_1770)), "\">", ToStr(Call(atV_34, V.Undef, ((V)("skewY")), Arr(((V)("0")), ((V)("-8")), ((V)("4")), ((V)("0"))), ((V)(1.6)), ((V)(((-ToNum(i_1770)) * 0.4))))), "</path><text x=\"3\" y=\"3.6\" font-family=\"Arial\" font-size=\"2.8\" font-weight=\"800\" fill=\"#ffffff\">", ToStr(n_1777), "</text></g>"));
return default;
}, 2, "", true));
sc_1728 = ((V)(string.Concat("<rect x=\"0\" y=\"0\" width=\"48\" height=\"25\" fill=\"#0e1018\"/><rect x=\"1\" y=\"1\" width=\"46\" height=\"23\" fill=\"url(#gf8s)\"/><circle cx=\"12\" cy=\"14\" r=\"5\" fill=\"#ffd23a\">", ToStr(Call(an_26, V.Undef, ((V)("cx")), ((V)("8;40;8")), ((V)(6D)))), "</circle><rect x=\"1\" y=\"19\" width=\"46\" height=\"5\" fill=\"#5aa844\"/><path d=\"M30 19L36 9L42 19Z\" fill=\"#3f7a34\"/>")));
f_1725.S(string.Concat("<g transform=\"", ToStr(Call(plane_24, V.Undef, p_1723, ((V)((-38.9))), ((V)(45.5)), ((V)(46D)))), "\">", ToStr(sc_1728), "</g>"));
if (Truthy(pl_1704)) {
f_1725.V(Add(Call(ballFly_92, V.Undef, p_1723, k_1724, Arr(Arr(((V)((-30D))), ((V)(1.2)), ((V)(36D))), Arr(((V)((-38D))), ((V)(1.2)), ((V)(30D))), Arr(((V)((-46D))), ((V)(1.2)), ((V)(22D))), Arr(((V)((-48D))), ((V)(0D)), ((V)(20D))), Arr(((V)((-48D))), ((V)(0D)), ((V)(20D))), Arr(((V)((-30D))), ((V)(1.2)), ((V)(36D)))), ((V)(5D)), Call(BALL_90, V.Undef, ((V)(1.2)), ((V)("#ffffff")))), Call(ballFly_92, V.Undef, p_1723, k_1724, Arr(Arr(((V)(6D)), ((V)(1.2)), ((V)(6D))), Arr(((V)((-2D))), ((V)(1.2)), ((V)((-6D)))), Arr(((V)((-8D))), ((V)(1.2)), ((V)((-14D)))), Arr(((V)((-10D))), ((V)(0D)), ((V)((-18D)))), Arr(((V)((-10D))), ((V)(0D)), ((V)((-18D)))), Arr(((V)(6D)), ((V)(1.2)), ((V)(6D)))), ((V)(5D)), Call(BALL_90, V.Undef, ((V)(1.2)), ((V)("#ffffff"))), ((V)(1D)), ((V)((-2.4))))));
} else {
f_1725.V(Call(at_72, V.Undef, p_1723, k_1724, ((V)((-30D))), ((V)(1.2)), ((V)(36D)), ((V)(1D)), Call(BALL_90, V.Undef, ((V)(1.2)), ((V)("#ffffff")))));
}
return Lit(ref _sh[110], _ln[110], Add(Call(G_37, V.Undef, ((V)("gf8")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0.18))), Arr(((V)(1D)), ((V)("#000000")), ((V)(0.1)))), ((V)("cx=\"40%\" cy=\"40%\" r=\"70%\""))), Call(L_38, V.Undef, ((V)("gf8s")), Arr(Arr(((V)(0D)), ((V)("#7ac8ff"))), Arr(((V)(1D)), ((V)("#d8f2ff")))))), un_1727, ((V)(f_1725.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1723, V.Undef, ((V)((-80D))), ((V)(0D)), ((V)((-50D)))), Call(p_1723, V.Undef, ((V)(70D)), ((V)(0D)), ((V)(52D))), Call(p_1723, V.Undef, ((V)((-80D))), ((V)(0D)), ((V)(52D))), Call(p_1723, V.Undef, ((V)(98D)), ((V)(48D)), ((V)((-40D)))), Call(p_1723, V.Undef, ((V)(44D)), ((V)(48D)), ((V)((-40D))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1714[106]);
return D_1705;
return default;
}, 1, "", true), ref _ic96[107]);
SetC(PL9_89, "golf8", FnTup((V _arrowThis1787, int _argc1781, V _a1783, V _a1784, V _a1785, V _a1786, V[] _rest1782) => {
return new Tup(Lit(ref _sh[111], _ln[111], ((V)((-30D))), ((V)(42D)), ((V)("left")), ((V)("gswing"))), Lit(ref _sh[112], _ln[112], ((V)(8D)), ((V)(12D)), ((V)("left")), ((V)("gswing")), ((V)(0.5))));
}, 0, "", true), ref _ic96[108]);
SetC(N_63, "dome8", Fn((V _arrowThis1795, int _argc1788, V S_1794, V _a1791, V _a1792, V _a1793, V[] _rest1789) => {
IC[] _ic1806 = _ic;
double R0_1796 = 0;
V D_1797 = default;
R0_1796 = 40D;
D_1797 = Lit(ref _sh[113], _ln[113], ((V)(100D)), ((V)(100D)), ((V)(1D)));
SetC(D_1797, "build", FnTup((V _arrowThis1805, int _argc1798, V P_1804, V _a1801, V _a1802, V _a1803, V[] _rest1799) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((R0_1796 + 8D))), ((V)(1.2)), ((V)("#b86a3a")), Call(pt_32, V.Undef, Lit(ref _sh[114], _ln[114], ((V)(36D))))));
}, 1, "", true), ref _ic1806[109]);
SetC(D_1797, "fx", Fn((V _arrowThis1814, int _argc1807, V c_1813, V _a1810, V _a1811, V _a1812, V[] _rest1808) => {
MC[] _mc1846 = _mc;
IC[] _ic1822 = _ic;
V p_1815 = default;
V k_1816 = default;
JsStrBuf f_1817 = null;
JsStrBuf bk_1818 = null;
V RG_1819 = default;
V E_1820 = default;
V COL_1821 = default;
p_1815 = GetC(c_1813, "p", ref _ic1822[110]);
k_1816 = GetC(c_1813, "k", ref _ic1822[111]);
f_1817 = new JsStrBuf("");
bk_1818 = new JsStrBuf("");
RG_1819 = InvokeC(Arr(Arr(((V)(0D)), ((V)(10D))), Arr(((V)(18D)), ((V)(10D))), Arr(((V)(36D)), ((V)(10D))), Arr(((V)(56D)), ((V)(5D))), Arr(((V)(90D)), ((V)(1D)))), "map", ref _mc1846[84], Fn((V _arrowThis1835, int _argc1823, V _a1825, V i_1829, V _a1827, V _a1828, V[] _rest1824) => {
V e_1832 = default;
V n_1834 = default;
{ V _t1830 = ListOf(_a1825);
{ V _t1831 = GetIdx(_t1830, 0D);
e_1832 = _t1831; }
{ V _t1833 = GetIdx(_t1830, 1D);
n_1834 = _t1833; }
}
return Call(rep_19, V.Undef, n_1834, FnTup((V _arrowThis1843, int _argc1836, V j_1842, V _a1839, V _a1840, V _a1841, V[] _rest1837) => {
double a_1844 = 0;
double el_1845 = 0;
a_1844 = ((((ToNum(j_1842) / ToNum(n_1834)) * 2D) * PI_64) + (((ToNum(i_1829) % 2D) * PI_64) / ToNum(n_1834)));
el_1845 = ((ToNum(e_1832) * PI_64) / 180D);
return new Tup(((V)(((R0_1796 * FdLibm.Cos(el_1845)) * FdLibm.Cos(a_1844)))), ((V)((R0_1796 * FdLibm.Sin(el_1845)))), ((V)(((R0_1796 * FdLibm.Cos(el_1845)) * FdLibm.Sin(a_1844)))));
return default;
}, 1, "", true));
}, 2, "", true));
E_1820 = Arr();
InvokeC(RG_1819, "forEach", ref _mc1846[92], Fn((V _arrowThis1855, int _argc1847, V ring_1853, V i_1854, V _a1851, V _a1852, V[] _rest1848) => {
MC[] _mc1896 = _mc;
return InvokeC(ring_1853, "forEach", ref _mc1896[91], Fn((V _arrowThis1864, int _argc1856, V q_1862, V j_1863, V _a1860, V _a1861, V[] _rest1857) => {
MC[] _mc1866 = _mc;
V nx_1865 = default;
if (GtN(GetLen(ring_1853), 1D)) {
PushC(E_1820, ref _mc1866[85], Arr(q_1862, GetIdx(ring_1853, (ToNum(Add(j_1863, ((V)(1D)))) % ToNum(GetLen(ring_1853))))));
}
nx_1865 = GetK(RG_1819, Add(i_1854, ((V)(1D))));
if (Truthy(nx_1865)) {
V near_1867 = default;
near_1867 = InvokeC(InvokeC(InvokeC(nx_1865, "map", ref _mc1866[86], FnTup((V _arrowThis1884, int _argc1877, V v_1883, V _a1880, V _a1881, V _a1882, V[] _rest1878) => {
return new Tup(v_1883, ((V)(Hypot((ToNum(GetI(v_1883, 0)) - ToNum(GetI(q_1862, 0))), (ToNum(GetI(v_1883, 1)) - ToNum(GetI(q_1862, 1))), (ToNum(GetI(v_1883, 2)) - ToNum(GetI(q_1862, 2)))))));
}, 1, "", true)), "sort", ref _mc1866[87], Fn((V _arrowThis1876, int _argc1868, V a_1874, V b_1875, V _a1872, V _a1873, V[] _rest1869) => {
return ((V)((ToNum(GetI(a_1874, 1)) - ToNum(GetI(b_1875, 1)))));
}, 2, "", true)), "slice", ref _mc1866[88], ((V)(0D)), ((V)((GtN(GetLen(nx_1865), 2D) ? 2D : 1D))));
InvokeC(near_1867, "forEach", ref _mc1866[90], Fn((V _arrowThis1894, int _argc1885, V _a1887, V _a1888, V _a1889, V _a1890, V[] _rest1886) => {
MC[] _mc1895 = _mc;
V v_1893 = default;
{ V _t1891 = ListOf(_a1887);
{ V _t1892 = GetIdx(_t1891, 0D);
v_1893 = _t1892; }
}
return PushC(E_1820, ref _mc1895[89], Arr(q_1862, v_1893));
}, 1, "", true));
}
return default;
}, 2, "", true));
}, 2, "", true));
COL_1821 = Arr(((V)("#e8343c")), ((V)("#2f86e6")), ((V)("#f2c14a")), ((V)("#3faa5a")));
InvokeC(E_1820, "forEach", ref _mc1846[93], Fn((V _arrowThis1909, int _argc1897, V _a1899, V i_1903, V _a1901, V _a1902, V[] _rest1898) => {
Tup m_1910 = default;
double fr_1911 = 0;
V t_1912 = default;
V a_1906 = default;
V b_1908 = default;
{ V _t1904 = ListOf(_a1899);
{ V _t1905 = GetIdx(_t1904, 0D);
a_1906 = _t1905; }
{ V _t1907 = GetIdx(_t1904, 1D);
b_1908 = _t1907; }
}
m_1910 = new Tup(((V)((ToNum(Add(GetI(a_1906, 0), GetI(b_1908, 0))) / 2D))), ((V)((ToNum(Add(GetI(a_1906, 1), GetI(b_1908, 1))) / 2D))), ((V)((ToNum(Add(GetI(a_1906, 2), GetI(b_1908, 2))) / 2D))));
fr_1911 = (((ToNum(m_1910.Get(0)) * 0.5) + (ToNum(m_1910.Get(2)) * 0.866)) / R0_1796);
t_1912 = Call(tube_45, V.Undef, Arr(CallSpread1(p_1815, V.Undef, a_1906), CallSpread1(p_1815, V.Undef, b_1908)), ((V)(1.3)), k_1816, GetIdx(COL_1821, (ToNum(i_1903) % 4D)), ((V)("#ffffff")), ((V)("#2a2b30")));
if ((fr_1911 < (-0.05))) {
bk_1818.S(string.Concat("<g opacity=\"0.85\">", ToStr(t_1912), "</g>"));
} else {
f_1817.V(t_1912);
}
return default;
}, 2, "", true));
InvokeC(InvokeC(RG_1819, "flat", ref _mc1846[94]), "forEach", ref _mc1846[95], Fn((V _arrowThis1920, int _argc1913, V q_1919, V _a1916, V _a1917, V _a1918, V[] _rest1914) => {
V s_1921 = default;
double fr_1922 = 0;
V n_1923 = default;
s_1921 = CallSpread1(p_1815, V.Undef, q_1919);
fr_1922 = (((ToNum(GetI(q_1919, 0)) * 0.5) + (ToNum(GetI(q_1919, 2)) * 0.866)) / R0_1796);
n_1923 = ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_18, V.Undef, GetI(s_1921, 0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, GetI(s_1921, 1))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)((1.4 * ToNum(k_1816)))))), "\" fill=\"#3a3c42\"/>")));
if ((fr_1922 < (-0.05))) {
bk_1818.V(n_1923);
} else {
f_1817.V(n_1923);
}
return default;
}, 1, "", true));
return Lit(ref _sh[115], _ln[115], ((V)("")), ((V)(bk_1818.Str)), ((V)(f_1817.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1815, V.Undef, ((V)(((-R0_1796) - 8D))), ((V)(0D)), ((V)(((-R0_1796) - 8D)))), Call(p_1815, V.Undef, ((V)((R0_1796 + 8D))), ((V)(0D)), ((V)((R0_1796 + 8D)))), Call(p_1815, V.Undef, ((V)(((-R0_1796) - 8D))), ((V)(0D)), ((V)((R0_1796 + 8D)))), Call(p_1815, V.Undef, ((V)((R0_1796 + 8D))), ((V)(0D)), ((V)(((-R0_1796) - 8D)))), Call(p_1815, V.Undef, ((V)(0D)), ((V)((R0_1796 + 4D))), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1806[112]);
return D_1797;
return default;
}, 1, "", true), ref _ic96[113]);
SetC(PL9_89, "dome8", Fn((V _arrowThis1930, int _argc1924, V _a1926, V _a1927, V _a1928, V _a1929, V[] _rest1925) => {
return Arr(Lit(ref _sh[116], _ln[116], ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)("front")), ((V)("gclimb"))), Lit(ref _sh[117], _ln[117], ((V)((-24D))), ((V)(20D)), ((V)(22D)), ((V)("front")), ((V)("gclimb")), ((V)(0.3))), Lit(ref _sh[118], _ln[118], ((V)(26D)), ((V)(14D)), ((V)(26D)), ((V)("right")), ((V)("gclimb")), ((V)(0.6))), Lit(ref _sh[119], _ln[119], ((V)(34D)), ((V)(0D)), ((V)(34D)), ((V)("front")), ((V)("gjump")), ((V)(0.2))));
}, 0, "", true), ref _ic96[114]);
SetC(N_63, "bounce8", Fn((V _arrowThis1938, int _argc1931, V S_1937, V _a1934, V _a1935, V _a1936, V[] _rest1932) => {
IC[] _ic1957 = _ic;
V pl_1939 = default;
double R0_1940 = 0;
V D_1941 = default;
pl_1939 = Call(isPlay_53, V.Undef, S_1937);
R0_1940 = 34D;
D_1941 = Lit(ref _sh[121], _ln[121], ((V)(110D)), ((V)(90D)), Fn((V _arrowThis1948, int _argc1942, V _a1944, V _a1945, V _a1946, V _a1947, V[] _rest1943) => {
return Lit(ref _sh[120], _ln[120], ((V)(20D)), ((V)(60D)));
}, 0, "glow", true));
SetC(D_1941, "build", Fn((V _arrowThis1956, int _argc1949, V P_1955, V _a1952, V _a1953, V _a1954, V[] _rest1950) => {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((R0_1940 + 4D))), ((V)(4D)), ((V)("#26272b")), Call(mt_29, V.Undef, Lit(ref _sh[122], _ln[122], ((V)(36D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.95))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(R0_1940)), ((V)(0.8)), ((V)("#7ef6ff")), Lit(ref _sh[123], _ln[123], ((V)(1D)), ((V)(36D)))), Call(cyl_13, V.Undef, ((V)(52D)), ((V)(0D)), ((V)(18D)), ((V)(7D)), ((V)(10D)), ((V)("#e8ecf0")), Call(mt_29, V.Undef, Lit(ref _sh[124], _ln[124], ((V)(18D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.8))))))), Call(cyl_13, V.Undef, ((V)(52D)), ((V)(10D)), ((V)(18D)), ((V)(4D)), ((V)(6D)), ((V)("#2a2b30")), Call(mt_29, V.Undef, Lit(ref _sh[125], _ln[125], ((V)(14D)), ((V)(1D))))));
}, 1, "", true), ref _ic1957[115]);
SetC(D_1941, "fx", Fn((V _arrowThis1965, int _argc1958, V c_1964, V _a1961, V _a1962, V _a1963, V[] _rest1959) => {
MC[] _mc1983 = _mc;
IC[] _ic1974 = _ic;
V p_1966 = default;
V k_1967 = default;
JsStrBuf f_1968 = null;
V bk_1969 = default;
Tup C_1970 = default;
double Rr_1971 = 0;
V top_1972 = default;
V dome_1973 = default;
p_1966 = GetC(c_1964, "p", ref _ic1974[116]);
k_1967 = GetC(c_1964, "k", ref _ic1974[117]);
f_1968 = new JsStrBuf("");
bk_1969 = ((V)(""));
C_1970 = CallT(p_1966, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)));
Rr_1971 = (R0_1940 * ToNum(k_1967));
top_1972 = Call(p_1966, V.Undef, ((V)(0D)), ((V)((4D + R0_1940))), ((V)(0D)));
dome_1973 = ((V)(string.Concat("M", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(C_1970.Get(0)) - Rr_1971))))), " ", ToStr(Call(f1_18, V.Undef, C_1970.Get(1))), "A", ToStr(Call(f1_18, V.Undef, ((V)(Rr_1971)))), " ", ToStr(Call(f1_18, V.Undef, ((V)((Rr_1971 * 1.05))))), " 0 0 1 ", ToStr(Call(f1_18, V.Undef, Add(C_1970.Get(0), ((V)(Rr_1971))))), " ", ToStr(Call(f1_18, V.Undef, C_1970.Get(1))), "A", ToStr(Call(f1_18, V.Undef, ((V)(Rr_1971)))), " ", ToStr(Call(f1_18, V.Undef, ((V)((Rr_1971 * ToNum(GetC(X_9, "SA", ref _ic1974[118]))))))), " 0 0 1 ", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(C_1970.Get(0)) - Rr_1971))))), " ", ToStr(Call(f1_18, V.Undef, C_1970.Get(1))), "Z")));
_ = top_1972;
f_1968.S(string.Concat("<path d=\"", ToStr(dome_1973), "\" fill=\"url(#bd8)\"/><path d=\"", ToStr(dome_1973), "\" fill=\"url(#bd8h)\" opacity=\"0.9\"/><path d=\"", ToStr(dome_1973), "\" fill=\"none\" stroke=\"#bff8ff\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.6 * ToNum(k_1967)))))), "\" opacity=\"0.8\"/><path d=\"M", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(C_1970.Get(0)) - (Rr_1971 * 0.7)))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(C_1970.Get(1)) - (Rr_1971 * 0.5)))))), "Q", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(C_1970.Get(0)) - (Rr_1971 * 0.4)))))), " ", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(C_1970.Get(1)) - (Rr_1971 * 0.95)))))), " ", ToStr(Call(f1_18, V.Undef, C_1970.Get(0))), " ", ToStr(Call(f1_18, V.Undef, ((V)((ToNum(C_1970.Get(1)) - Rr_1971))))), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((1.4 * ToNum(k_1967)))))), "\" fill=\"none\" opacity=\"0.5\"/>"));
Call(rep_19, V.Undef, ((V)(3D)), Fn((V _arrowThis1982, int _argc1975, V i_1981, V _a1978, V _a1979, V _a1980, V[] _rest1976) => {
return ((V)(f_1968.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, Call(p_1966, V.Undef, ((V)(((-12D) + (ToNum(i_1981) * 12D)))), ((V)((22D + (ToNum(i_1981) * 4D)))), ((V)(((-6D) + (ToNum(i_1981) * 4D))))))), ") scale(", ToStr(Call(n4_21, V.Undef, k_1967)), ")\"><g>", ToStr(Call(atV_34, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)("0 -5")), ((V)("0 0"))), ((V)((2.4 + (ToNum(i_1981) * 0.5)))), ((V)((-ToNum(i_1981)))))), ToStr(Call(BALL_90, V.Undef, ((V)(2.4)), GetK(Arr(((V)("#ff4fb8")), ((V)("#7ef6ff")), ((V)("#ffe66a"))), i_1981))), "</g></g>")).Str));
}, 1, "", true));
if (Truthy(pl_1939)) {
f_1968.V(Call(ballFly_92, V.Undef, p_1966, k_1967, InvokeC(Call(arc3_71, V.Undef, Arr(((V)(52D)), ((V)(18D)), ((V)(18D))), Arr(((V)(0D)), ((V)(6D)), ((V)(0D))), ((V)(40D)), ((V)(14D))), "concat", ref _mc1983[97], InvokeC(Call(arc3_71, V.Undef, Arr(((V)(0D)), ((V)(6D)), ((V)(0D))), Arr(((V)(52D)), ((V)(18D)), ((V)(18D))), ((V)(30D)), ((V)(10D))), "slice", ref _mc1983[96], ((V)(1D)))), ((V)(3D)), ((V)(string.Concat("<circle r=\"4\" fill=\"#7ef6ff\" opacity=\"0.4\" filter=\"url(#f7b)\"/>", ToStr(Call(BALL_90, V.Undef, ((V)(2.2)), ((V)("#c9ff7a")))))))));
}
return Lit(ref _sh[126], _ln[126], ((V)(JsStrBuf.Begin().V(Add(FDEF_50, Call(G_37, V.Undef, ((V)("bd8")), Arr(Arr(((V)(0D)), ((V)("#bff8ff")), ((V)(0.12))), Arr(((V)(0.7)), ((V)("#3a9aff")), ((V)(0.22))), Arr(((V)(1D)), ((V)("#7ef6ff")), ((V)(0.55)))), ((V)("cx=\"42%\" cy=\"62%\" r=\"62%\""))))).S(string.Concat("<pattern id=\"bd8h\" width=\"8\" height=\"7\" patternUnits=\"userSpaceOnUse\"><path d=\"M2 0L6 0L8 3.5L6 7L2 7L0 3.5Z\" fill=\"none\" stroke=\"#7ef6ff\" stroke-width=\"0.3\" opacity=\"0.6\"/></pattern>", "")).End())), bk_1969, ((V)(f_1968.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1966, V.Undef, ((V)(((-R0_1940) - 6D))), ((V)(0D)), ((V)(((-R0_1940) - 6D)))), Call(p_1966, V.Undef, ((V)((R0_1940 + 6D))), ((V)(0D)), ((V)((R0_1940 + 6D)))), Call(p_1966, V.Undef, ((V)(((-R0_1940) - 6D))), ((V)(0D)), ((V)((R0_1940 + 6D)))), Call(p_1966, V.Undef, ((V)(60D)), ((V)(0D)), ((V)(26D))), Call(p_1966, V.Undef, ((V)(0D)), ((V)((R0_1940 + 10D))), ((V)(0D))), Call(p_1966, V.Undef, ((V)(30D)), ((V)(50D)), ((V)(10D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1957[119]);
return D_1941;
return default;
}, 1, "", true), ref _ic96[120]);
SetC(PL9_89, "bounce8", FnTup((V _arrowThis1990, int _argc1984, V _a1986, V _a1987, V _a1988, V _a1989, V[] _rest1985) => {
return new Tup(Lit(ref _sh[127], _ln[127], ((V)(0D)), ((V)(8D)), ((V)(4D)), ((V)("front")), ((V)("gbounce"))));
}, 0, "", true), ref _ic96[121]);
SetC(N_63, "agility8", Fn((V _arrowThis1998, int _argc1991, V S_1997, V _a1994, V _a1995, V _a1996, V[] _rest1992) => {
IC[] _ic2017 = _ic;
V pl_1999 = default;
V D_2000 = default;
pl_1999 = Call(isPlay_53, V.Undef, S_1997);
D_2000 = Lit(ref _sh[128], _ln[128], ((V)(150D)), ((V)(90D)));
SetC(D_2000, "build", Fn((V _arrowThis2008, int _argc2001, V P_2007, V _a2004, V _a2005, V _a2006, V[] _rest2002) => {
return new ArrBuilder().Add(Call(box_12, V.Undef, ((V)((-36D))), ((V)(0D)), ((V)((-12D))), ((V)(3D)), ((V)(40D)), ((V)(3D)), ((V)("#3f8ad8")), Call(pt_32, V.Undef, Lit(ref _sh[129], _ln[129], ((V)(0.6)))))).Add(Call(box_12, V.Undef, ((V)((-36D))), ((V)(0D)), ((V)(16D)), ((V)(3D)), ((V)(40D)), ((V)(3D)), ((V)("#3f8ad8")), Call(pt_32, V.Undef, Lit(ref _sh[130], _ln[130], ((V)(0.6)))))).Add(Call(box_12, V.Undef, ((V)((-36D))), ((V)(40D)), ((V)(2D)), ((V)(3D)), ((V)(3D)), ((V)(31D)), ((V)("#3f8ad8")), Call(pt_32, V.Undef, Lit(ref _sh[131], _ln[131], ((V)(0.6)))))).Add(Call(box_12, V.Undef, ((V)((-36D))), ((V)(0D)), ((V)(2D)), ((V)(16D)), ((V)(1.6)), ((V)(34D)), ((V)("#3f8ad8")), Call(pt_32, V.Undef, Lit(ref _sh[132], _ln[132], ((V)(0.6)))))).Add(Call(prism_16, V.Undef, ((V)(26D)), ((V)(34D)), Arr(Arr(((V)((-6D))), ((V)(0D))), Arr(((V)(6D)), ((V)(0D))), Arr(((V)(0D)), ((V)(10D)))), ((V)("#f2c14a")), Call(pt_32, V.Undef, NewObj(0).V))).Spread(Call(rep_19, V.Undef, ((V)(5D)), Fn((V _arrowThis2016, int _argc2009, V i_2015, V _a2012, V _a2013, V _a2014, V[] _rest2010) => {
return Call(cyl_13, V.Undef, ((V)(((-4D) + (ToNum(i_2015) * 7D)))), ((V)(0D)), ((V)(30D)), ((V)(1D)), ((V)(26D)), ((V)((NumTruthy((ToNum(i_2015) % 2D)) ? "#e8343c" : "#ffffff"))), Call(pt_32, V.Undef, Lit(ref _sh[133], _ln[133], ((V)(8D)))));
}, 1, "", true))).V;
}, 1, "", true), ref _ic2017[122]);
SetC(D_2000, "layers", Arr(Lit(ref _sh[136], _ln[136], FnTup((V _arrowThis2025, int _argc2018, V P_2024, V _a2021, V _a2022, V _a2023, V[] _rest2019) => {
return new Tup(Call(box_12, V.Undef, ((V)(30D)), ((V)(10D)), ((V)(0D)), ((V)(76D)), ((V)(2.2)), ((V)(12D)), ((V)("#e8343c")), Call(pt_32, V.Undef, Lit(ref _sh[134], _ln[134], ((V)(0.8))))), Call(box_12, V.Undef, ((V)(30D)), ((V)(12.2)), ((V)(0D)), ((V)(76D)), ((V)(0.4)), ((V)(10D)), ((V)("#f4f4f0")), Call(pt_32, V.Undef, Lit(ref _sh[135], _ln[135], ((V)(0.4))))));
}, 1, "build", true), Fn((V _arrowThis2034, int _argc2026, V p_2032, V s_2033, V _a2030, V _a2031, V[] _rest2027) => {
V pv_2035 = default;
pv_2035 = Call(p_2032, V.Undef, ((V)(30D)), ((V)(10D)), ((V)(0D)));
return ((V)(string.Concat("<g>", ToStr(Call(atV_34, V.Undef, ((V)("rotate")), Arr(((V)(string.Concat("-7 ", ToStr(Call(P2_22, V.Undef, pv_2035))))), ((V)(string.Concat("7 ", ToStr(Call(P2_22, V.Undef, pv_2035))))), ((V)(string.Concat("-7 ", ToStr(Call(P2_22, V.Undef, pv_2035)))))), ((V)(2.6)))), ToStr(s_2033), "</g>")));
return default;
}, 2, "wrap", true))), ref _ic2017[123]);
SetC(D_2000, "fx", Fn((V _arrowThis2043, int _argc2036, V c_2042, V _a2039, V _a2040, V _a2041, V[] _rest2037) => {
IC[] _ic2049 = _ic;
V p_2044 = default;
V k_2045 = default;
JsStrBuf f_2046 = null;
V un_2047 = default;
V tc_2048 = default;
p_2044 = GetC(c_2042, "p", ref _ic2049[124]);
k_2045 = GetC(c_2042, "k", ref _ic2049[125]);
f_2046 = JsStrBuf.Local("");
un_2047 = Call(turf_91, V.Undef, p_2044, ((V)(0D)), ((V)(6D)), ((V)(74D)), ((V)(44D)), ((V)("#5aa844")), ((V)("#6fbf54")));
tc_2048 = Call(p_2044, V.Undef, ((V)((-36D))), ((V)(24D)), ((V)(2D)));
f_2046.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, Call(p_2044, V.Undef, ((V)((-36D))), ((V)(40D)), ((V)((-6D)))))), "L", ToStr(Call(P2_22, V.Undef, Call(p_2044, V.Undef, ((V)((-36D))), ((V)(34D)), ((V)((-6D)))))), "M", ToStr(Call(P2_22, V.Undef, Call(p_2044, V.Undef, ((V)((-36D))), ((V)(40D)), ((V)(10D))))), "L", ToStr(Call(P2_22, V.Undef, Call(p_2044, V.Undef, ((V)((-36D))), ((V)(34D)), ((V)(10D))))), "\" stroke=\"#2a2b30\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.6 * ToNum(k_2045)))))), "\"/><g transform=\"translate(", ToStr(Call(P2_22, V.Undef, tc_2048)), ") scale(", ToStr(Call(n4_21, V.Undef, k_2045)), ")\"><ellipse rx=\"4.6\" ry=\"11\" fill=\"none\" stroke=\"#1d1e22\" stroke-width=\"4\"/><ellipse rx=\"4.6\" ry=\"11\" fill=\"none\" stroke=\"#3a3c42\" stroke-width=\"1.2\"/><ellipse cx=\"-0.6\" rx=\"3.6\" ry=\"9.6\" fill=\"none\" stroke=\"#e8343c\" stroke-width=\"0.5\" stroke-dasharray=\"2 2\"/></g>"));
if (Truthy(pl_1999)) {
f_2046.V(Call(ballFly_92, V.Undef, p_2044, k_2045, Arr(Arr(((V)((-60D))), ((V)(2D)), ((V)(2D))), Arr(((V)((-36D))), ((V)(24D)), ((V)(2D))), Arr(((V)((-12D))), ((V)(2D)), ((V)(2D))), Arr(((V)((-12D))), ((V)(2D)), ((V)(2D))), Arr(((V)((-60D))), ((V)(2D)), ((V)(2D)))), ((V)(5D)), Call(BALL_90, V.Undef, ((V)(2D)), ((V)("tennis")))));
}
return Lit(ref _sh[137], _ln[137], ((V)("")), un_2047, ((V)(f_2046.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2044, V.Undef, ((V)((-74D))), ((V)(0D)), ((V)((-40D)))), Call(p_2044, V.Undef, ((V)(74D)), ((V)(0D)), ((V)(50D))), Call(p_2044, V.Undef, ((V)((-74D))), ((V)(0D)), ((V)(50D))), Call(p_2044, V.Undef, ((V)(74D)), ((V)(0D)), ((V)((-40D)))), Call(p_2044, V.Undef, ((V)((-36D))), ((V)(48D)), ((V)(2D))), Call(p_2044, V.Undef, ((V)(68D)), ((V)(20D)), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2017[126]);
return D_2000;
return default;
}, 1, "", true), ref _ic96[127]);
SetC(PL9_89, "agility8", FnTup((V _arrowThis2056, int _argc2050, V _a2052, V _a2053, V _a2054, V _a2055, V[] _rest2051) => {
return new Tup(Lit(ref _sh[138], _ln[138], ((V)(52D)), ((V)(14D)), ((V)(0D)), ((V)("front")), ((V)("gsee"))), Lit(ref _sh[139], _ln[139], ((V)((-52D))), ((V)(2D)), ((V)("right")), ((V)("gjump")), ((V)(0.4))));
}, 0, "", true), ref _ic96[128]);
SetC(N_63, "bocce8", Fn((V _arrowThis2064, int _argc2057, V S_2063, V _a2060, V _a2061, V _a2062, V[] _rest2058) => {
IC[] _ic2089 = _ic;
V pl_2065 = default;
V CED_2066 = default;
V D_2067 = default;
pl_2065 = Call(isPlay_53, V.Undef, S_2063);
CED_2066 = ((V)("#b9733e"));
D_2067 = Lit(ref _sh[140], _ln[140], ((V)(170D)), ((V)(110D)));
SetC(D_2067, "build", Fn((V _arrowThis2075, int _argc2068, V P_2074, V _a2071, V _a2072, V _a2073, V[] _rest2069) => {
MC[] _mc2088 = _mc;
return new ArrBuilder().Add(Call(box_12, V.Undef, ((V)((-30D))), ((V)(0D)), ((V)(30D)), ((V)(110D)), ((V)(4D)), ((V)(4D)), CED_2066, Call(wd_30, V.Undef, Lit(ref _sh[141], _ln[141], ((V)(0.5)))))).Add(Call(box_12, V.Undef, ((V)((-30D))), ((V)(0D)), ((V)(60D)), ((V)(110D)), ((V)(4D)), ((V)(4D)), CED_2066, Call(wd_30, V.Undef, Lit(ref _sh[142], _ln[142], ((V)(0.5)))))).Add(Call(box_12, V.Undef, ((V)((-85D))), ((V)(0D)), ((V)(45D)), ((V)(4D)), ((V)(4D)), ((V)(34D)), CED_2066, Call(wd_30, V.Undef, Lit(ref _sh[143], _ln[143], ((V)(0.5)))))).Add(Call(box_12, V.Undef, ((V)(25D)), ((V)(0D)), ((V)(45D)), ((V)(4D)), ((V)(4D)), ((V)(34D)), CED_2066, Call(wd_30, V.Undef, Lit(ref _sh[144], _ln[144], ((V)(0.5)))))).Add(Call(box_12, V.Undef, ((V)((-30D))), ((V)(0D)), ((V)(45D)), ((V)(106D)), ((V)(1.6)), ((V)(26D)), ((V)("#d8c49a")), Call(pt_32, V.Undef, Lit(ref _sh[145], _ln[145], ((V)(0.5)))))).Add(Call(box_12, V.Undef, ((V)(10D)), ((V)(22D)), ((V)((-22D))), ((V)(76D)), ((V)(2D)), ((V)(40D)), ((V)("#1f5a8a")), Call(pt_32, V.Undef, Lit(ref _sh[146], _ln[146], ((V)(0.6)))))).Spread(InvokeC(Arr(Arr(((V)((-24D))), ((V)((-38D)))), Arr(((V)(44D)), ((V)((-38D)))), Arr(((V)((-24D))), ((V)((-6D)))), Arr(((V)(44D)), ((V)((-6D))))), "map", ref _mc2088[98], Fn((V _arrowThis2087, int _argc2076, V _a2078, V _a2079, V _a2080, V _a2081, V[] _rest2077) => {
V x_2084 = default;
V z_2086 = default;
{ V _t2082 = ListOf(_a2078);
{ V _t2083 = GetIdx(_t2082, 0D);
x_2084 = _t2083; }
{ V _t2085 = GetIdx(_t2082, 1D);
z_2086 = _t2085; }
}
return Call(box_12, V.Undef, x_2084, ((V)(0D)), z_2086, ((V)(2.6)), ((V)(22D)), ((V)(2.6)), ((V)("#2a2b30")), Call(mt_29, V.Undef, Lit(ref _sh[147], _ln[147], ((V)(0.4)))));
}, 1, "", true))).Add(Call(box_12, V.Undef, ((V)(10D)), ((V)(24D)), ((V)((-22D))), ((V)(0.8)), ((V)(6D)), ((V)(42D)), ((V)("#f4f4f0")), Lit(ref _sh[148], _ln[148], ((V)(0.75)), ((V)("fab"))))).V;
}, 1, "", true), ref _ic2089[129]);
SetC(D_2067, "fx", Fn((V _arrowThis2097, int _argc2090, V c_2096, V _a2093, V _a2094, V _a2095, V[] _rest2091) => {
MC[] _mc2116 = _mc;
IC[] _ic2101 = _ic;
V p_2098 = default;
V k_2099 = default;
JsStrBuf f_2100 = null;
p_2098 = GetC(c_2096, "p", ref _ic2101[130]);
k_2099 = GetC(c_2096, "k", ref _ic2101[131]);
f_2100 = JsStrBuf.Local("");
f_2100.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_2098, ((V)(24.05)))), "\"><rect x=\"-27.6\" y=\"-41.6\" width=\"75.2\" height=\"39.2\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.7\"/><path d=\"M-27.6 -22H47.6\" stroke=\"#ffffff\" stroke-width=\"0.4\"/></g>"));
f_2100.V(Add(InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)(40D)), ((V)("#c81e2a"))), Arr(((V)((-64D))), ((V)(50D)), ((V)("#c81e2a"))), Arr(((V)((-6D))), ((V)(42D)), ((V)("#2f6a3a"))), Arr(((V)(4D)), ((V)(52D)), ((V)("#2f6a3a")))), "map", ref _mc2116[99], Fn((V _arrowThis2115, int _argc2102, V _a2104, V _a2105, V _a2106, V _a2107, V[] _rest2103) => {
V x_2110 = default;
V z_2112 = default;
V c2_2114 = default;
{ V _t2108 = ListOf(_a2104);
{ V _t2109 = GetIdx(_t2108, 0D);
x_2110 = _t2109; }
{ V _t2111 = GetIdx(_t2108, 1D);
z_2112 = _t2111; }
{ V _t2113 = GetIdx(_t2108, 2D);
c2_2114 = _t2113; }
}
return Call(at_72, V.Undef, p_2098, k_2099, x_2110, ((V)(4.6)), z_2112, ((V)(1D)), Call(BALL_90, V.Undef, ((V)(3.2)), c2_2114));
}, 1, "", true)), "join", ref _mc2116[100], ((V)(""))), Call(at_72, V.Undef, p_2098, k_2099, ((V)((-20D))), ((V)(2.4)), ((V)(46D)), ((V)(1D)), Call(BALL_90, V.Undef, ((V)(1.4)), ((V)("#fbfbf6"))))));
if (Truthy(pl_2065)) {
f_2100.V(Call(ballFly_92, V.Undef, p_2098, k_2099, Arr(Arr(((V)((-20D))), ((V)(25D)), ((V)((-26D)))), Arr(((V)((-2D))), ((V)(32D)), ((V)((-24D)))), Arr(((V)(10D)), ((V)(30D)), ((V)((-22D)))), Arr(((V)(24D)), ((V)(25D)), ((V)((-20D)))), Arr(((V)(38D)), ((V)(31D)), ((V)((-18D)))), Arr(((V)(44D)), ((V)(26D)), ((V)((-18D)))), Arr(((V)(30D)), ((V)(31D)), ((V)((-20D)))), Arr(((V)(10D)), ((V)(30D)), ((V)((-22D)))), Arr(((V)((-6D))), ((V)(25D)), ((V)((-24D)))), Arr(((V)((-20D))), ((V)(25D)), ((V)((-26D))))), ((V)(1.6)), Call(BALL_90, V.Undef, ((V)(1D)), ((V)("#ffffff")))));
f_2100.V(Call(ballFly_92, V.Undef, p_2098, k_2099, Arr(Arr(((V)((-80D))), ((V)(4.6)), ((V)(45D))), Arr(((V)((-50D))), ((V)(4.6)), ((V)(46D))), Arr(((V)((-24D))), ((V)(4.6)), ((V)(46D))), Arr(((V)((-22D))), ((V)(4.6)), ((V)(46D))), Arr(((V)((-22D))), ((V)(4.6)), ((V)(46D))), Arr(((V)((-80D))), ((V)(4.6)), ((V)(45D)))), ((V)(6D)), Call(BALL_90, V.Undef, ((V)(3.2)), ((V)("#c81e2a")))));
}
return Lit(ref _sh[149], _ln[149], ((V)("")), ((V)(f_2100.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2098, V.Undef, ((V)((-88D))), ((V)(0D)), ((V)(64D))), Call(p_2098, V.Undef, ((V)(28D)), ((V)(0D)), ((V)(64D))), Call(p_2098, V.Undef, ((V)((-88D))), ((V)(0D)), ((V)(26D))), Call(p_2098, V.Undef, ((V)(48D)), ((V)(0D)), ((V)((-40D)))), Call(p_2098, V.Undef, ((V)((-26D))), ((V)(34D)), ((V)((-40D)))), Call(p_2098, V.Undef, ((V)(48D)), ((V)(34D)), ((V)((-4D))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2089[132]);
return D_2067;
return default;
}, 1, "", true), ref _ic96[133]);
SetC(PL9_89, "bocce8", FnTup((V _arrowThis2123, int _argc2117, V _a2119, V _a2120, V _a2121, V _a2122, V[] _rest2118) => {
return new Tup(Lit(ref _sh[150], _ln[150], ((V)((-38D))), ((V)((-22D))), ((V)("right")), ((V)("gswing"))), Lit(ref _sh[151], _ln[151], ((V)(58D)), ((V)((-22D))), ((V)("left")), ((V)("gswing")), ((V)(0.5))));
}, 0, "", true), ref _ic96[134]);
SetC(N_63, "tether8", Fn((V _arrowThis2131, int _argc2124, V S_2130, V _a2127, V _a2128, V _a2129, V[] _rest2125) => {
IC[] _ic2143 = _ic;
V pl_2132 = default;
double TOP_2133 = 0;
V D_2134 = default;
pl_2132 = Call(isPlay_53, V.Undef, S_2130);
TOP_2133 = 78D;
D_2134 = Lit(ref _sh[152], _ln[152], ((V)(90D)), ((V)(90D)), ((V)(1D)));
SetC(D_2134, "build", FnTup((V _arrowThis2142, int _argc2135, V P_2141, V _a2138, V _a2139, V _a2140, V[] _rest2136) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(4D)), ((V)("#a9a8a2")), Call(pt_32, V.Undef, Lit(ref _sh[153], _ln[153], ((V)(18D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(1.6)), ((V)((TOP_2133 - 4D))), ((V)("#e8e4dc")), Call(mt_29, V.Undef, Lit(ref _sh[154], _ln[154], ((V)(10D)), ((V)(1D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(TOP_2133)), ((V)(0D)), ((V)(2.2)), ((V)(1.4)), ((V)("#e8343c")), Call(mt_29, V.Undef, Lit(ref _sh[155], _ln[155], ((V)(10D))))));
}, 1, "", true), ref _ic2143[135]);
SetC(D_2134, "fx", Fn((V _arrowThis2151, int _argc2144, V c_2150, V _a2147, V _a2148, V _a2149, V[] _rest2145) => {
MC[] _mc2168 = _mc;
IC[] _ic2156 = _ic;
V p_2152 = default;
V k_2153 = default;
JsStrBuf f_2154 = null;
V tp_2155 = default;
p_2152 = GetC(c_2150, "p", ref _ic2156[136]);
k_2153 = GetC(c_2150, "k", ref _ic2156[137]);
f_2154 = JsStrBuf.Local("");
f_2154.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_2152, ((V)(0.3)))), "\"><circle r=\"36\" fill=\"none\" stroke=\"#f4f4f0\" stroke-width=\"1\" stroke-dasharray=\"3 2\"/><path d=\"M-36 0H36\" stroke=\"#f4f4f0\" stroke-width=\"0.8\" stroke-dasharray=\"3 2\"/></g>"));
tp_2155 = Call(p_2152, V.Undef, ((V)(0D)), ((V)((TOP_2133 - 2D))), ((V)(0D)));
if (Truthy(pl_2132)) {
V pts_2157 = default;
V pth_2158 = default;
pts_2157 = Call(rep_19, V.Undef, ((V)(25D)), Fn((V _arrowThis2166, int _argc2159, V i_2165, V _a2162, V _a2163, V _a2164, V[] _rest2160) => {
double a_2167 = 0;
a_2167 = (((ToNum(i_2165) / 24D) * 2D) * PI_64);
return Call(p_2152, V.Undef, ((V)((FdLibm.Cos(a_2167) * 26D))), ((V)((46D + (FdLibm.Sin((a_2167 * 2D)) * 3D)))), ((V)((FdLibm.Sin(a_2167) * 26D))));
return default;
}, 1, "", true));
pth_2158 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_2157, "map", ref _mc2168[101], P2_22), "join", ref _mc2168[102], ((V)("L")))).S("Z").End()));
f_2154.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, tp_2155)), "L", ToStr(Call(P2_22, V.Undef, GetI(pts_2157, 0))), "\" stroke=\"#f4efe6\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.6 * ToNum(k_2153)))))), "\"><animate attributeName=\"d\" values=\"", ToStr(InvokeC(InvokeC(pts_2157, "map", ref _mc2168[103], Fn((V _arrowThis2176, int _argc2169, V q_2175, V _a2172, V _a2173, V _a2174, V[] _rest2170) => {
return ((V)(string.Concat("M", ToStr(Call(P2_22, V.Undef, tp_2155)), "L", ToStr(Call(P2_22, V.Undef, q_2175)))));
}, 1, "", true)), "join", ref _mc2168[104], ((V)(";")))), "\" dur=\"2.4s\" repeatCount=\"indefinite\"/></path>")).S(string.Concat("<g>", ToStr(Call(amo_68, V.Undef, pth_2158, ((V)(2.4)), ((V)(0D)))), "<g transform=\"scale(", ToStr(Call(n4_21, V.Undef, k_2153)), ")\">", ToStr(Call(BALL_90, V.Undef, ((V)(4.4)), ((V)("#f2d23a")))), "<path d=\"M-3 -1Q0 -3 3 -1\" stroke=\"#c8a81a\" stroke-width=\"0.5\" fill=\"none\"/></g></g>"));
} else {
V b_2177 = default;
b_2177 = Call(p_2152, V.Undef, ((V)(4D)), ((V)(30D)), ((V)(4D)));
f_2154.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, tp_2155)), "Q", ToStr(Call(P2_22, V.Undef, Call(p_2152, V.Undef, ((V)(2D)), ((V)(50D)), ((V)(2D))))), " ", ToStr(Call(P2_22, V.Undef, b_2177)), "\" stroke=\"#f4efe6\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.6 * ToNum(k_2153)))))), "\" fill=\"none\"/>")).V(Call(at_72, V.Undef, p_2152, k_2153, ((V)(4D)), ((V)(30D)), ((V)(4D)), ((V)(1D)), Call(BALL_90, V.Undef, ((V)(4.4)), ((V)("#f2d23a")))));
}
return Lit(ref _sh[156], _ln[156], ((V)("")), ((V)(f_2154.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2152, V.Undef, ((V)((-38D))), ((V)(0D)), ((V)((-38D)))), Call(p_2152, V.Undef, ((V)(38D)), ((V)(0D)), ((V)(38D))), Call(p_2152, V.Undef, ((V)((-38D))), ((V)(0D)), ((V)(38D))), Call(p_2152, V.Undef, ((V)(38D)), ((V)(0D)), ((V)((-38D)))), Call(p_2152, V.Undef, ((V)(0D)), ((V)((TOP_2133 + 4D))), ((V)(0D))), Call(p_2152, V.Undef, ((V)((-30D))), ((V)(52D)), ((V)(0D))), Call(p_2152, V.Undef, ((V)(30D)), ((V)(52D)), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2143[138]);
return D_2134;
return default;
}, 1, "", true), ref _ic96[139]);
SetC(PL9_89, "tether8", FnTup((V _arrowThis2184, int _argc2178, V _a2180, V _a2181, V _a2182, V _a2183, V[] _rest2179) => {
return new Tup(Lit(ref _sh[157], _ln[157], ((V)((-24D))), ((V)(18D)), ((V)("right")), ((V)("gteth"))), Lit(ref _sh[158], _ln[158], ((V)(26D)), ((V)((-16D))), ((V)("left")), ((V)("gteth")), ((V)(0.5))));
}, 0, "", true), ref _ic96[140]);
SetC(N_63, "villa8", Fn((V _arrowThis2192, int _argc2185, V S_2191, V _a2188, V _a2189, V _a2190, V[] _rest2186) => {
IC[] _ic2214 = _ic;
V pl_2193 = default;
V WT_2194 = default;
V RF_2195 = default;
V D_2196 = default;
pl_2193 = Call(isPlay_53, V.Undef, S_2191);
WT_2194 = ((V)("#f6f2ea"));
RF_2195 = ((V)("#2f5a8a"));
D_2196 = Lit(ref _sh[159], _ln[159], ((V)(160D)), ((V)(110D)));
SetC(D_2196, "build", Fn((V _arrowThis2204, int _argc2197, V P_2203, V _a2200, V _a2201, V _a2202, V[] _rest2198) => {
MC[] _mc2213 = _mc;
return new ArrBuilder().Add(Call(box_12, V.Undef, ((V)((-34D))), ((V)(0D)), ((V)((-20D))), ((V)(60D)), ((V)(40D)), ((V)(36D)), WT_2194, Call(pt_32, V.Undef, Lit(ref _sh[160], _ln[160], ((V)(1D)))))).Add(Call(box_12, V.Undef, ((V)((-34D))), ((V)(40D)), ((V)((-20D))), ((V)(64D)), ((V)(3D)), ((V)(40D)), ((V)("#e8e2d4")), Call(pt_32, V.Undef, Lit(ref _sh[161], _ln[161], ((V)(0.6)))))).Add(Call(prism_16, V.Undef, ((V)((-68D))), ((V)(0D)), Arr(Arr(((V)((-42D))), ((V)(43D))), Arr(((V)(2D)), ((V)(43D))), Arr(((V)((-20D))), ((V)(62D)))), RF_2195, Call(pt_32, V.Undef, NewObj(0).V))).Add(Call(box_12, V.Undef, ((V)((-34D))), ((V)(0D)), ((V)((-1.4))), ((V)(18D)), ((V)(26D)), ((V)(2D)), ((V)("#e8e2d4")), Call(pt_32, V.Undef, Lit(ref _sh[162], _ln[162], ((V)(0.6)))))).Spread(InvokeC(Arr(((V)((-58D))), ((V)((-46D))), ((V)((-22D))), ((V)((-10D)))), "map", ref _mc2213[105], Fn((V _arrowThis2212, int _argc2205, V x_2211, V _a2208, V _a2209, V _a2210, V[] _rest2206) => {
return Call(cyl_13, V.Undef, x_2211, ((V)(0D)), ((V)(0D)), ((V)(1.8)), ((V)(40D)), WT_2194, Call(pt_32, V.Undef, Lit(ref _sh[163], _ln[163], ((V)(10D)))));
}, 1, "", true))).Add(Call(box_12, V.Undef, ((V)((-34D))), ((V)(40D)), ((V)(2D)), ((V)(30D)), ((V)(1.6)), ((V)(8D)), ((V)("#e8e2d4")), Call(pt_32, V.Undef, Lit(ref _sh[164], _ln[164], ((V)(0.4)))))).Add(Call(box_12, V.Undef, ((V)((-34D))), ((V)(0D)), ((V)(2D)), ((V)(70D)), ((V)(1.6)), ((V)(10D)), ((V)("#d8cfbe")), Call(cer_31, V.Undef, Lit(ref _sh[165], _ln[165], ((V)(0.4)))))).Add(Call(box_12, V.Undef, ((V)(36D)), ((V)(0D)), ((V)(16D)), ((V)(80D)), ((V)(1D)), ((V)(70D)), ((V)("#7ac8e8")), Call(cer_31, V.Undef, Lit(ref _sh[166], _ln[166], ((V)(3D)), ((V)(1D)))))).V;
}, 1, "", true), ref _ic2214[141]);
SetC(D_2196, "fx", Fn((V _arrowThis2222, int _argc2215, V c_2221, V _a2218, V _a2219, V _a2220, V[] _rest2216) => {
MC[] _mc2240 = _mc;
IC[] _ic2227 = _ic;
V p_2223 = default;
V k_2224 = default;
JsStrBuf f_2225 = null;
V Wp_2226 = default;
p_2223 = GetC(c_2221, "p", ref _ic2227[142]);
k_2224 = GetC(c_2221, "k", ref _ic2227[143]);
f_2225 = new JsStrBuf("");
f_2225.S(string.Concat("<g transform=\"", ToStr(Call(plane_24, V.Undef, p_2223, ((V)((-1.75))), ((V)(26D)), ((V)((-43D))))), "\"><rect x=\"3\" y=\"4\" width=\"12\" height=\"22\" rx=\"6\" fill=\"#1d2a3a\"/><rect x=\"3\" y=\"4\" width=\"12\" height=\"22\" rx=\"6\" fill=\"none\" stroke=\"", ToStr(GOLD_65), "\" stroke-width=\"0.8\"/><circle cx=\"9\" cy=\"13\" r=\"1.4\" fill=\"#ffe8a0\"/></g>"));
InvokeC(Arr(Arr(((V)((-62D))), ((V)(30D))), Arr(((V)((-14D))), ((V)(30D))), Arr(((V)((-62D))), ((V)(12D))), Arr(((V)((-14D))), ((V)(12D)))), "forEach", ref _mc2240[106], Fn((V _arrowThis2239, int _argc2228, V _a2230, V _a2231, V _a2232, V _a2233, V[] _rest2229) => {
V x_2236 = default;
V y_2238 = default;
{ V _t2234 = ListOf(_a2230);
{ V _t2235 = GetIdx(_t2234, 0D);
x_2236 = _t2235; }
{ V _t2237 = GetIdx(_t2234, 1D);
y_2238 = _t2237; }
}
return ((V)(f_2225.S(string.Concat("<g transform=\"", ToStr(Call(plane_24, V.Undef, p_2223, ((V)((-1.95))), y_2238, x_2236)), "\"><rect x=\"0\" y=\"0\" width=\"8\" height=\"9\" rx=\"4\" fill=\"#9ad8f2\"/><path d=\"M4 0V9M0 4.5H8\" stroke=\"", ToStr(WT_2194), "\" stroke-width=\"0.8\"/><rect x=\"-0.6\" y=\"9\" width=\"9.2\" height=\"1.4\" fill=\"#e8e2d4\"/></g>")).Str));
}, 1, "", true));
f_2225.S(string.Concat("<g transform=\"", ToStr(Call(plane_24, V.Undef, p_2223, ((V)(2.05)), ((V)(56D)), ((V)((-34D))))), "\"><circle r=\"3\" fill=\"", ToStr(GOLD_65), "\"/><path d=\"M-1.6 0.4Q0 2 1.6 0.4\" stroke=\"#ffffff\" stroke-width=\"0.5\" fill=\"none\"/></g>"));
Wp_2226 = Call(water_47, V.Undef, p_2223, Lit(ref _sh[168], _ln[168], Lit(ref _sh[167], _ln[167], ((V)(36D)), ((V)(16D)), ((V)(39D)), ((V)(34D)), ((V)(3D))), ((V)(1.1)), Arr(((V)("#4fb8e0")), ((V)("#7ad8f2")), ((V)("#c8f4ff")), ((V)("#ffffff"))), ((V)(0.5)), ((V)(8D)), Arr(Arr(((V)(20D)), ((V)(0D)), ((V)(6D)), ((V)(1.4)), ((V)(0D))), Arr(((V)(52D)), ((V)(0D)), ((V)(6D)), ((V)(1.6)), ((V)((-0.5)))), Arr(((V)(20D)), ((V)(30D)), ((V)(6D)), ((V)(1.5)), ((V)((-1D)))), Arr(((V)(52D)), ((V)(30D)), ((V)(6D)), ((V)(1.3)), ((V)((-0.3)))), Arr(((V)(36D)), ((V)(16D)), ((V)(8D)), ((V)(1.8)), ((V)((-0.8)))))));
f_2225.V(GetC(Wp_2226, "svg", ref _ic2227[144]));
InvokeC(Arr(Arr(((V)(20D)), ((V)(0D))), Arr(((V)(52D)), ((V)(0D))), Arr(((V)(20D)), ((V)(30D))), Arr(((V)(52D)), ((V)(30D))), Arr(((V)(36D)), ((V)(16D)))), "forEach", ref _mc2240[107], Fn((V _arrowThis2253, int _argc2241, V _a2243, V i_2247, V _a2245, V _a2246, V[] _rest2242) => {
double h_2254 = 0;
V x_2250 = default;
V z_2252 = default;
{ V _t2248 = ListOf(_a2243);
{ V _t2249 = GetIdx(_t2248, 0D);
x_2250 = _t2249; }
{ V _t2251 = GetIdx(_t2248, 1D);
z_2252 = _t2251; }
}
h_2254 = ((SEqN(i_2247, 4D) ? 30D : 18D) * (Truthy(pl_2193) ? 1D : 0.55));
Call(rep_19, V.Undef, ((V)(4D)), Fn((V _arrowThis2262, int _argc2255, V j_2261, V _a2258, V _a2259, V _a2260, V[] _rest2256) => {
V a_2263 = default;
a_2263 = Add(((V)((((ToNum(j_2261) / 4D) * 2D) * PI_64))), i_2247);
f_2225.V(Call(stream_54, V.Undef, p_2223, k_2224, Arr(x_2250, ((V)(1.2)), z_2252), Arr(Add(x_2250, ((V)((FdLibm.Cos(ToNum(a_2263)) * 3D)))), ((V)((h_2254 + 6D))), Add(z_2252, ((V)((FdLibm.Sin(ToNum(a_2263)) * 3D))))), Arr(Add(x_2250, ((V)((FdLibm.Cos(ToNum(a_2263)) * 8D)))), ((V)(1.2)), Add(z_2252, ((V)((FdLibm.Sin(ToNum(a_2263)) * 8D))))), ((V)(0.8)), ((V)(0.7)), ((V)((((-ToNum(j_2261)) * 0.17) - (ToNum(i_2247) * 0.1))))));
return default;
}, 1, "", true));
f_2225.S(string.Concat("<circle cx=\"", ToStr(Call(f1_18, V.Undef, CallT(p_2223, V.Undef, x_2250, ((V)(1.2)), z_2252).Get(0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, CallT(p_2223, V.Undef, x_2250, ((V)(1.2)), z_2252).Get(1))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)((1.2 * ToNum(k_2224)))))), "\" fill=\"#c9d0d6\"/>"));
return default;
}, 2, "", true));
return Lit(ref _sh[169], _ln[169], Add(WDEF_49, GetC(Wp_2226, "defs", ref _ic2227[145])), ((V)(f_2225.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2223, V.Undef, ((V)((-70D))), ((V)(0D)), ((V)((-40D)))), Call(p_2223, V.Undef, ((V)(78D)), ((V)(0D)), ((V)(52D))), Call(p_2223, V.Undef, ((V)((-70D))), ((V)(0D)), ((V)(52D))), Call(p_2223, V.Undef, ((V)(78D)), ((V)(0D)), ((V)((-20D)))), Call(p_2223, V.Undef, ((V)((-20D))), ((V)(66D)), ((V)((-20D)))), Call(p_2223, V.Undef, ((V)(36D)), ((V)(36D)), ((V)(16D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2214[146]);
return D_2196;
return default;
}, 1, "", true), ref _ic96[147]);
SetC(PL9_89, "villa8", FnTup((V _arrowThis2270, int _argc2264, V _a2266, V _a2267, V _a2268, V _a2269, V[] _rest2265) => {
return new Tup(Lit(ref _sh[170], _ln[170], ((V)(30D)), ((V)(1D)), ((V)(10D)), ((V)("front")), ((V)("gsplash"))), Lit(ref _sh[171], _ln[171], ((V)(48D)), ((V)(1D)), ((V)(26D)), ((V)("front")), ((V)("gsplash")), ((V)(0.4))), Lit(ref _sh[172], _ln[172], ((V)((-34D))), ((V)(0D)), ((V)(10D)), ((V)("front")), ((V)("grest"))));
}, 0, "", true), ref _ic96[148]);
SetC(N_63, "cornhole8", Fn((V _arrowThis2278, int _argc2271, V S_2277, V _a2274, V _a2275, V _a2276, V[] _rest2272) => {
IC[] _ic2332 = _ic;
V pl_2279 = default;
V D_2280 = default;
V board_2281 = default;
pl_2279 = Call(isPlay_53, V.Undef, S_2277);
D_2280 = Lit(ref _sh[173], _ln[173], ((V)(170D)), ((V)(60D)));
board_2281 = Fn((V _arrowThis2291, int _argc2282, V o_2288, V x_2289, V dir_2290, V _a2287, V[] _rest2283) => {
MC[] _mc2300 = _mc;
PushC(o_2288, ref _mc2300[109], Call(prism_16, V.Undef, ((V)((ToNum(x_2289) - (12D * ToNum(dir_2290))))), Add(x_2289, ((V)((12D * ToNum(dir_2290))))), InvokeC(Arr(Arr(((V)((-11D))), ((V)(0D))), Arr(((V)(11D)), ((V)(0D))), Arr(((V)(11D)), ((V)(1.6))), Arr(((V)((-11D))), ((V)(1.6)))), "map", ref _mc2300[108], Fn((V _arrowThis2299, int _argc2292, V q_2298, V _a2295, V _a2296, V _a2297, V[] _rest2293) => {
return q_2298;
}, 1, "", true)), ((V)("#e8dcc0")), Call(wd_30, V.Undef, NewObj(0).V)));
PushC(o_2288, ref _mc2300[111], Call(solid_11, V.Undef, Lit(ref _sh[174], _ln[174], ((V)("z")), ((V)("poly")), Arr(((V)(0D)), ((V)(0D))), InvokeC(Arr(Arr(((V)((ToNum(x_2289) - (24D * ToNum(dir_2290))))), ((V)(2D))), Arr(Add(x_2289, ((V)((24D * ToNum(dir_2290))))), ((V)(12D))), Arr(Add(x_2289, ((V)((24D * ToNum(dir_2290))))), ((V)(14D))), Arr(((V)((ToNum(x_2289) - (24D * ToNum(dir_2290))))), ((V)(4D)))), "map", ref _mc2300[110], Fn((V _arrowThis2308, int _argc2301, V q_2307, V _a2304, V _a2305, V _a2306, V[] _rest2302) => {
return q_2307;
}, 1, "", true)), Arr(Arr(((V)((-12D))), ((V)(0D))), Arr(((V)(12D)), ((V)(0D)))), ((V)((GtN(dir_2290, 0D) ? "#2f6fb0" : "#c81e2a"))), ((V)("paint")))));
return default;
}, 3, "", true);
SetC(D_2280, "build", Fn((V _arrowThis2316, int _argc2309, V P_2315, V _a2312, V _a2313, V _a2314, V[] _rest2310) => {
MC[] _mc2331 = _mc;
V o_2317 = default;
o_2317 = Arr();
InvokeC(Arr(Arr(((V)((-56D))), ((V)(1D))), Arr(((V)(56D)), ((V)((-1D))))), "forEach", ref _mc2331[113], Fn((V _arrowThis2329, int _argc2318, V _a2320, V _a2321, V _a2322, V _a2323, V[] _rest2319) => {
MC[] _mc2330 = _mc;
V x_2326 = default;
V d_2328 = default;
{ V _t2324 = ListOf(_a2320);
{ V _t2325 = GetIdx(_t2324, 0D);
x_2326 = _t2325; }
{ V _t2327 = GetIdx(_t2324, 1D);
d_2328 = _t2327; }
}
InvokeC(o_2317, "push", ref _mc2330[112], Call(solid_11, V.Undef, Lit(ref _sh[175], _ln[175], ((V)("z")), ((V)("poly")), Arr(((V)(0D)), ((V)(0D))), (GtN(d_2328, 0D) ? Arr(Arr(((V)((ToNum(x_2326) - 24D))), ((V)(0D))), Arr(Add(x_2326, ((V)(24D))), ((V)(10D))), Arr(Add(x_2326, ((V)(24D))), ((V)(12.4))), Arr(((V)((ToNum(x_2326) - 24D))), ((V)(2.4)))) : Arr(Arr(((V)((ToNum(x_2326) - 24D))), ((V)(10D))), Arr(Add(x_2326, ((V)(24D))), ((V)(0D))), Arr(Add(x_2326, ((V)(24D))), ((V)(2.4))), Arr(((V)((ToNum(x_2326) - 24D))), ((V)(12.4))))), Arr(Arr(((V)((-12D))), ((V)(0D))), Arr(((V)(12D)), ((V)(0D)))), ((V)((GtN(d_2328, 0D) ? "#2f6fb0" : "#c81e2a"))), ((V)("paint")))), Call(box_12, V.Undef, Add(x_2326, ((V)((ToNum(d_2328) * 22D)))), ((V)(0D)), ((V)((-10D))), ((V)(2D)), ((V)(10D)), ((V)(2D)), ((V)("#a8875a")), Call(wd_30, V.Undef, Lit(ref _sh[176], _ln[176], ((V)(0.3))))), Call(box_12, V.Undef, Add(x_2326, ((V)((ToNum(d_2328) * 22D)))), ((V)(0D)), ((V)(10D)), ((V)(2D)), ((V)(10D)), ((V)(2D)), ((V)("#a8875a")), Call(wd_30, V.Undef, Lit(ref _sh[177], _ln[177], ((V)(0.3))))));
return default;
}, 1, "", true));
_ = board_2281;
return o_2317;
return default;
}, 1, "", true), ref _ic2332[149]);
SetC(D_2280, "fx", Fn((V _arrowThis2340, int _argc2333, V c_2339, V _a2336, V _a2337, V _a2338, V[] _rest2334) => {
MC[] _mc2383 = _mc;
IC[] _ic2344 = _ic;
V p_2341 = default;
V k_2342 = default;
JsStrBuf f_2343 = null;
p_2341 = GetC(c_2339, "p", ref _ic2344[150]);
k_2342 = GetC(c_2339, "k", ref _ic2344[151]);
f_2343 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-56D))), ((V)(1D))), Arr(((V)(56D)), ((V)((-1D))))), "forEach", ref _mc2383[115], Fn((V _arrowThis2356, int _argc2345, V _a2347, V _a2348, V _a2349, V _a2350, V[] _rest2346) => {
MC[] _mc2382 = _mc;
V hx_2357 = default;
double y_2358 = 0;
V yy_2359 = default;
Tup h_2360 = default;
V x_2353 = default;
V d_2355 = default;
{ V _t2351 = ListOf(_a2347);
{ V _t2352 = GetIdx(_t2351, 0D);
x_2353 = _t2352; }
{ V _t2354 = GetIdx(_t2351, 1D);
d_2355 = _t2354; }
}
hx_2357 = Add(x_2353, ((V)((ToNum(d_2355) * 12D))));
y_2358 = (GtN(d_2355, 0D) ? ((2.4 + ((36D / 48D) * 10D)) + 0.1) : ((2.4 + ((12D / 48D) * 10D)) + 0.1));
_ = y_2358;
yy_2359 = Fn((V _arrowThis2368, int _argc2361, V xx_2367, V _a2364, V _a2365, V _a2366, V[] _rest2362) => {
return ((V)((GtN(d_2355, 0D) ? (2.4 + (((ToNum(xx_2367) - (ToNum(x_2353) - 24D)) / 48D) * 10D)) : (2.4 + (((ToNum(Add(x_2353, ((V)(24D)))) - ToNum(xx_2367)) / 48D) * 10D)))));
}, 1, "", true);
h_2360 = CallT(p_2341, V.Undef, hx_2357, Add(Call(yy_2359, V.Undef, hx_2357), ((V)(0.05))), ((V)(0D)));
f_2343.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_18, V.Undef, h_2360.Get(0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, h_2360.Get(1))), "\" rx=\"", ToStr(Call(f1_18, V.Undef, ((V)((3.4 * ToNum(k_2342)))))), "\" ry=\"", ToStr(Call(f1_18, V.Undef, ((V)((2.6 * ToNum(k_2342)))))), "\" fill=\"#1d1e22\"/><path d=\"M", ToStr(Call(P2_22, V.Undef, Call(p_2341, V.Undef, ((V)((ToNum(x_2353) - 24D))), Add(Call(yy_2359, V.Undef, ((V)((ToNum(x_2353) - 24D)))), ((V)(0.05))), ((V)((-9D)))))), "L", ToStr(Call(P2_22, V.Undef, Call(p_2341, V.Undef, Add(x_2353, ((V)(24D))), Add(Call(yy_2359, V.Undef, Add(x_2353, ((V)(24D)))), ((V)(0.05))), ((V)((-9D)))))), "M", ToStr(Call(P2_22, V.Undef, Call(p_2341, V.Undef, ((V)((ToNum(x_2353) - 24D))), Add(Call(yy_2359, V.Undef, ((V)((ToNum(x_2353) - 24D)))), ((V)(0.05))), ((V)(9D))))), "L", ToStr(Call(P2_22, V.Undef, Call(p_2341, V.Undef, Add(x_2353, ((V)(24D))), Add(Call(yy_2359, V.Undef, Add(x_2353, ((V)(24D)))), ((V)(0.05))), ((V)(9D))))), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.7 * ToNum(k_2342)))))), "\" opacity=\"0.8\"/>"));
InvokeC(Arr(Arr(((V)((ToNum(x_2353) - (ToNum(d_2355) * 6D)))), ((V)(3D))), Arr(Add(x_2353, ((V)((ToNum(d_2355) * 4D)))), ((V)((-4D))))), "forEach", ref _mc2382[114], Fn((V _arrowThis2381, int _argc2369, V _a2371, V j_2375, V _a2373, V _a2374, V[] _rest2370) => {
V bx_2378 = default;
V bz_2380 = default;
{ V _t2376 = ListOf(_a2371);
{ V _t2377 = GetIdx(_t2376, 0D);
bx_2378 = _t2377; }
{ V _t2379 = GetIdx(_t2376, 1D);
bz_2380 = _t2379; }
}
return ((V)(f_2343.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, Call(p_2341, V.Undef, bx_2378, Add(Call(yy_2359, V.Undef, bx_2378), ((V)(0.6))), bz_2380))), ") scale(", ToStr(Call(n4_21, V.Undef, k_2342)), ")\"><rect x=\"-2.4\" y=\"-1.2\" width=\"4.8\" height=\"2.4\" rx=\"0.9\" fill=\"", (NumTruthy((ToNum(Add(j_2375, ((V)((GtN(d_2355, 0D) ? 0D : 1D))))) % 2D)) ? "#c81e2a" : "#2f6fb0"), "\"/></g>")).Str));
}, 2, "", true));
return default;
}, 1, "", true));
if (Truthy(pl_2279)) {
InvokeC(Arr(Arr(Arr(((V)((-34D))), ((V)(18D)), ((V)(0D))), Arr(((V)(40D)), ((V)(3D)), ((V)(0D)))), Arr(Arr(((V)(34D)), ((V)(18D)), ((V)(0D))), Arr(((V)((-44D))), ((V)(3D)), ((V)(2D))))), "forEach", ref _mc2383[117], Fn((V _arrowThis2396, int _argc2384, V _a2386, V i_2390, V _a2388, V _a2389, V[] _rest2385) => {
MC[] _mc2397 = _mc;
V a_2393 = default;
V b_2395 = default;
{ V _t2391 = ListOf(_a2386);
{ V _t2392 = GetIdx(_t2391, 0D);
a_2393 = _t2392; }
{ V _t2394 = GetIdx(_t2391, 1D);
b_2395 = _t2394; }
}
return ((V)(f_2343.V(Call(ballFly_92, V.Undef, p_2341, k_2342, InvokeC(Call(arc3_71, V.Undef, a_2393, b_2395, ((V)(26D)), ((V)(12D))), "concat", ref _mc2397[116], Arr(b_2395, b_2395, b_2395)), ((V)(2.6)), ((V)(string.Concat("<rect x=\"-2.4\" y=\"-1.2\" width=\"4.8\" height=\"2.4\" rx=\"0.9\" fill=\"", (Truthy(i_2390) ? "#2f6fb0" : "#c81e2a"), "\"/>"))), ((V)(1D)), ((V)(((-ToNum(i_2390)) * 1.3))))).Str));
}, 2, "", true));
}
return Lit(ref _sh[178], _ln[178], ((V)("")), ((V)(f_2343.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2341, V.Undef, ((V)((-84D))), ((V)(0D)), ((V)((-14D)))), Call(p_2341, V.Undef, ((V)(84D)), ((V)(0D)), ((V)(14D))), Call(p_2341, V.Undef, ((V)((-84D))), ((V)(0D)), ((V)(14D))), Call(p_2341, V.Undef, ((V)(84D)), ((V)(0D)), ((V)((-14D)))), Call(p_2341, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2332[152]);
return D_2280;
return default;
}, 1, "", true), ref _ic96[153]);
SetC(PL9_89, "cornhole8", FnTup((V _arrowThis2404, int _argc2398, V _a2400, V _a2401, V _a2402, V _a2403, V[] _rest2399) => {
return new Tup(Lit(ref _sh[179], _ln[179], ((V)((-36D))), ((V)(18D)), ((V)("right")), ((V)("gtoss"))), Lit(ref _sh[180], _ln[180], ((V)(36D)), ((V)((-18D))), ((V)("left")), ((V)("gtoss")), ((V)(0.5))));
}, 0, "", true), ref _ic96[154]);
SetC(N_63, "hop8", Fn((V _arrowThis2412, int _argc2405, V S_2411, V _a2408, V _a2409, V _a2410, V[] _rest2406) => {
IC[] _ic2423 = _ic;
V pl_2413 = default;
V D_2414 = default;
pl_2413 = Call(isPlay_53, V.Undef, S_2411);
D_2414 = Lit(ref _sh[181], _ln[181], ((V)(150D)), ((V)(70D)));
SetC(D_2414, "build", FnTup((V _arrowThis2422, int _argc2415, V P_2421, V _a2418, V _a2419, V _a2420, V[] _rest2416) => {
return new Tup(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(148D)), ((V)(0.8)), ((V)(66D)), ((V)("#a9a8a2")), Call(pt_32, V.Undef, Lit(ref _sh[182], _ln[182], ((V)(1D))))));
}, 1, "", true), ref _ic2423[155]);
SetC(D_2414, "fx", Fn((V _arrowThis2431, int _argc2424, V c_2430, V _a2427, V _a2428, V _a2429, V[] _rest2425) => {
MC[] _mc2465 = _mc;
IC[] _ic2438 = _ic;
V p_2432 = default;
V k_2433 = default;
JsStrBuf f_2434 = null;
V SQ_2435 = default;
V CC_2436 = default;
JsStrBuf g_2437 = null;
p_2432 = GetC(c_2430, "p", ref _ic2438[156]);
k_2433 = GetC(c_2430, "k", ref _ic2438[157]);
f_2434 = JsStrBuf.Local("");
SQ_2435 = Arr(Arr(((V)((-50D))), ((V)(0D)), ((V)(1D))), Arr(((V)((-34D))), ((V)(0D)), ((V)(2D))), Arr(((V)((-18D))), ((V)((-8D))), ((V)(3D))), Arr(((V)((-18D))), ((V)(8D)), ((V)(4D))), Arr(((V)((-2D))), ((V)(0D)), ((V)(5D))), Arr(((V)(14D)), ((V)((-8D))), ((V)(6D))), Arr(((V)(14D)), ((V)(8D)), ((V)(7D))), Arr(((V)(30D)), ((V)(0D)), ((V)(8D))), Arr(((V)(46D)), ((V)((-8D))), ((V)(9D))), Arr(((V)(46D)), ((V)(8D)), ((V)(10D))));
CC_2436 = Arr(((V)("#ff6a8a")), ((V)("#ffd23a")), ((V)("#6ad8ff")), ((V)("#9af06a")), ((V)("#c89aff")));
g_2437 = new JsStrBuf(string.Concat("<rect x=\"-74\" y=\"-33\" width=\"148\" height=\"66\" fill=\"url(#hp8)\" opacity=\"0.5\"/>", ""));
InvokeC(SQ_2435, "forEach", ref _mc2465[119], Fn((V _arrowThis2453, int _argc2439, V _a2441, V i_2445, V _a2443, V _a2444, V[] _rest2440) => {
MC[] _mc2464 = _mc;
double w_2454 = 0;
double h_2455 = 0;
V x_2448 = default;
V z_2450 = default;
V n_2452 = default;
{ V _t2446 = ListOf(_a2441);
{ V _t2447 = GetIdx(_t2446, 0D);
x_2448 = _t2447; }
{ V _t2449 = GetIdx(_t2446, 1D);
z_2450 = _t2449; }
{ V _t2451 = GetIdx(_t2446, 2D);
n_2452 = _t2451; }
}
w_2454 = 15D;
h_2455 = (GtN(GetLen(InvokeC(SQ_2435, "filter", ref _mc2464[118], Fn((V _arrowThis2463, int _argc2456, V q_2462, V _a2459, V _a2460, V _a2461, V[] _rest2457) => {
return (SEq(GetI(q_2462, 0), x_2448) ? V.True : V.False);
}, 1, "", true))), 1D) ? 15D : 15D);
g_2437.S(string.Concat("<rect x=\"", NumStr((ToNum(x_2448) - (w_2454 / 2D))), "\" y=\"", NumStr((ToNum(z_2450) - (h_2455 / 2D))), "\" width=\"", NumStr(w_2454), "\" height=\"", NumStr(h_2455), "\" fill=\"", ToStr(GetIdx(CC_2436, (ToNum(i_2445) % 5D))), "\" opacity=\"0.18\"/><rect x=\"", NumStr((ToNum(x_2448) - (w_2454 / 2D))), "\" y=\"", NumStr((ToNum(z_2450) - (h_2455 / 2D))), "\" width=\"", NumStr(w_2454), "\" height=\"", NumStr(h_2455), "\" fill=\"none\" stroke=\"#fbfbf6\" stroke-width=\"1.1\" stroke-dasharray=\"6 0.6 3 0.4\" opacity=\"0.92\"/><text x=\"", ToStr(x_2448), "\" y=\"", ToStr(Add(z_2450, ((V)(2.4)))), "\" text-anchor=\"middle\" font-family=\"Comic Sans MS, Marker Felt, cursive\" font-size=\"7\" font-weight=\"700\" fill=\"", ToStr(GetIdx(CC_2436, (ToNum(i_2445) % 5D))), "\" opacity=\"0.95\">", ToStr(n_2452), "</text>"));
return default;
}, 2, "", true));
g_2437.S(string.Concat("<path d=\"M58 -8A10 10 0 0 1 58 8\" fill=\"none\" stroke=\"#fbfbf6\" stroke-width=\"1.1\"/><text x=\"64\" y=\"2.4\" text-anchor=\"middle\" font-family=\"Comic Sans MS, Marker Felt, cursive\" font-size=\"5\" fill=\"#ffd23a\">HOME</text>", ""));
f_2434.S(string.Concat("<g transform=\"", ToStr(Call(planeH_23, V.Undef, p_2432, ((V)(0.85)))), "\">", g_2437.Str, "</g>"));
f_2434.V(Call(at_72, V.Undef, p_2432, k_2433, ((V)((-66D))), ((V)(0.9)), ((V)(26D)), ((V)(1D)), ((V)("<rect x=\"-3\" y=\"-0.8\" width=\"6\" height=\"1.6\" rx=\"0.8\" fill=\"#ff6a8a\"/><rect x=\"1\" y=\"1\" width=\"5\" height=\"1.4\" rx=\"0.7\" fill=\"#6ad8ff\"/>"))));
if (Truthy(pl_2413)) {
f_2434.V(Call(ballFly_92, V.Undef, p_2432, k_2433, InvokeC(Call(arc3_71, V.Undef, Arr(((V)((-64D))), ((V)(1.4)), ((V)(20D))), Arr(((V)((-18D))), ((V)(1.4)), ((V)(8D))), ((V)(14D)), ((V)(10D))), "concat", ref _mc2465[120], Arr(Arr(((V)((-18D))), ((V)(1.4)), ((V)(8D))), Arr(((V)((-18D))), ((V)(1.4)), ((V)(8D))), Arr(((V)((-18D))), ((V)(1.4)), ((V)(8D))), Arr(((V)((-18D))), ((V)(1.4)), ((V)(8D))), Arr(((V)((-64D))), ((V)(1.4)), ((V)(20D))))), ((V)(6D)), ((V)("<ellipse rx=\"1.8\" ry=\"1\" fill=\"#6a6a64\"/><ellipse cx=\"-0.4\" cy=\"-0.3\" rx=\"0.7\" ry=\"0.35\" fill=\"#9a9a94\"/>"))));
} else {
f_2434.V(Call(at_72, V.Undef, p_2432, k_2433, ((V)((-18D))), ((V)(1.4)), ((V)(8D)), ((V)(1D)), ((V)("<ellipse rx=\"1.8\" ry=\"1\" fill=\"#6a6a64\"/>"))));
}
return Lit(ref _sh[183], _ln[183], ((V)(string.Concat("<pattern id=\"hp8\" width=\"5\" height=\"5\" patternUnits=\"userSpaceOnUse\"><circle cx=\"1\" cy=\"1\" r=\"0.4\" fill=\"#8a8984\"/><circle cx=\"3.4\" cy=\"3\" r=\"0.3\" fill=\"#c8c7c0\"/></pattern>", ""))), ((V)(f_2434.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2432, V.Undef, ((V)((-76D))), ((V)(0D)), ((V)((-35D)))), Call(p_2432, V.Undef, ((V)(76D)), ((V)(0D)), ((V)(35D))), Call(p_2432, V.Undef, ((V)((-76D))), ((V)(0D)), ((V)(35D))), Call(p_2432, V.Undef, ((V)(76D)), ((V)(0D)), ((V)((-35D))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2423[158]);
return D_2414;
return default;
}, 1, "", true), ref _ic96[159]);
SetC(PL9_89, "hop8", FnTup((V _arrowThis2472, int _argc2466, V _a2468, V _a2469, V _a2470, V _a2471, V[] _rest2467) => {
return new Tup(Lit(ref _sh[184], _ln[184], ((V)((-52D))), ((V)(2D)), ((V)("right")), ((V)("ghop"))), Lit(ref _sh[185], _ln[185], ((V)((-66D))), ((V)(24D)), ((V)("front")), ((V)("grest")), ((V)(0.3))), Lit(ref _sh[186], _ln[186], ((V)((-64D))), ((V)((-22D))), ((V)("front")), ((V)("gjump")), ((V)(0.6))));
}, 0, "", true), ref _ic96[160]);
SetC(N_63, "shoe8", Fn((V _arrowThis2480, int _argc2473, V S_2479, V _a2476, V _a2477, V _a2478, V[] _rest2474) => {
IC[] _ic2516 = _ic;
V pl_2481 = default;
V D_2482 = default;
pl_2481 = Call(isPlay_53, V.Undef, S_2479);
D_2482 = Lit(ref _sh[187], _ln[187], ((V)(170D)), ((V)(50D)));
SetC(D_2482, "build", Fn((V _arrowThis2490, int _argc2483, V P_2489, V _a2486, V _a2487, V _a2488, V[] _rest2484) => {
MC[] _mc2499 = _mc;
return new ArrBuilder().Spread(InvokeC(Arr(((V)((-60D))), ((V)(60D))), "map", ref _mc2499[121], Fn((V _arrowThis2498, int _argc2491, V x_2497, V _a2494, V _a2495, V _a2496, V[] _rest2492) => {
return Call(box_12, V.Undef, x_2497, ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(2.4)), ((V)(22D)), ((V)("#c8a878")), Call(pt_32, V.Undef, Lit(ref _sh[188], _ln[188], ((V)(0.8)))));
}, 1, "", true))).Spread(InvokeC(Arr(((V)((-60D))), ((V)(60D))), "map", ref _mc2499[122], Fn((V _arrowThis2507, int _argc2500, V x_2506, V _a2503, V _a2504, V _a2505, V[] _rest2501) => {
return Call(box_12, V.Undef, x_2506, ((V)(0D)), ((V)(0D)), ((V)(34D)), ((V)(3D)), ((V)(2D)), ((V)("#8a5a34")), Call(wd_30, V.Undef, Lit(ref _sh[189], _ln[189], ((V)(0.4)))));
}, 1, "", true))).Spread(InvokeC(Arr(((V)((-60D))), ((V)(60D))), "map", ref _mc2499[123], Fn((V _arrowThis2515, int _argc2508, V x_2514, V _a2511, V _a2512, V _a2513, V[] _rest2509) => {
return Call(cyl_13, V.Undef, x_2514, ((V)(2.4)), ((V)(0D)), ((V)(0.7)), ((V)(12D)), ((V)("#5a5e66")), Call(mt_29, V.Undef, Lit(ref _sh[190], _ln[190], ((V)(8D)), ((V)(1D)))));
}, 1, "", true))).V;
}, 1, "", true), ref _ic2516[161]);
SetC(D_2482, "fx", Fn((V _arrowThis2524, int _argc2517, V c_2523, V _a2520, V _a2521, V _a2522, V[] _rest2518) => {
MC[] _mc2544 = _mc;
IC[] _ic2529 = _ic;
V p_2525 = default;
V k_2526 = default;
JsStrBuf f_2527 = null;
V SHOE_2528 = default;
p_2525 = GetC(c_2523, "p", ref _ic2529[162]);
k_2526 = GetC(c_2523, "k", ref _ic2529[163]);
f_2527 = new JsStrBuf("");
SHOE_2528 = ((V)("<path d=\"M-2.6 1.6V-0.6A2.6 2.6 0 0 1 2.6 -0.6V1.6\" fill=\"none\" stroke=\"#3a3c42\" stroke-width=\"1.3\" stroke-linecap=\"round\"/><path d=\"M-2.6 1.6V-0.6A2.6 2.6 0 0 1 2.6 -0.6V1.6\" fill=\"none\" stroke=\"#9aa1ad\" stroke-width=\"0.4\"/>"));
InvokeC(Arr(Arr(((V)((-60D))), ((V)(6D)), ((V)(4D))), Arr(((V)((-54D))), ((V)((-5D))), ((V)(40D))), Arr(((V)(62D)), ((V)(3D)), ((V)(120D))), Arr(((V)(56D)), ((V)((-6D))), ((V)(200D)))), "forEach", ref _mc2544[124], Fn((V _arrowThis2543, int _argc2530, V _a2532, V _a2533, V _a2534, V _a2535, V[] _rest2531) => {
V x_2538 = default;
V z_2540 = default;
V r_2542 = default;
{ V _t2536 = ListOf(_a2532);
{ V _t2537 = GetIdx(_t2536, 0D);
x_2538 = _t2537; }
{ V _t2539 = GetIdx(_t2536, 1D);
z_2540 = _t2539; }
{ V _t2541 = GetIdx(_t2536, 2D);
r_2542 = _t2541; }
}
return ((V)(f_2527.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, Call(p_2525, V.Undef, x_2538, ((V)(2.6)), z_2540))), ") scale(", ToStr(Call(n4_21, V.Undef, ((V)((ToNum(k_2526) * 1.3))))), ") rotate(", ToStr(r_2542), ") scale(1 0.55)\">", ToStr(SHOE_2528), "</g>")).Str));
}, 1, "", true));
if (Truthy(pl_2481)) {
InvokeC(Arr(Arr(Arr(((V)((-48D))), ((V)(18D)), ((V)(4D))), Arr(((V)(60D)), ((V)(6D)), ((V)(0D)))), Arr(Arr(((V)(48D)), ((V)(18D)), ((V)((-4D)))), Arr(((V)((-60D))), ((V)(6D)), ((V)(0D))))), "forEach", ref _mc2544[126], Fn((V _arrowThis2557, int _argc2545, V _a2547, V i_2551, V _a2549, V _a2550, V[] _rest2546) => {
MC[] _mc2558 = _mc;
V a_2554 = default;
V b_2556 = default;
{ V _t2552 = ListOf(_a2547);
{ V _t2553 = GetIdx(_t2552, 0D);
a_2554 = _t2553; }
{ V _t2555 = GetIdx(_t2552, 1D);
b_2556 = _t2555; }
}
f_2527.V(Call(ballFly_92, V.Undef, p_2525, ((V)((ToNum(k_2526) * 1.3))), InvokeC(Call(arc3_71, V.Undef, a_2554, b_2556, ((V)(34D)), ((V)(14D))), "concat", ref _mc2558[125], Arr(b_2556, b_2556, b_2556, b_2556)), ((V)(3D)), ((V)(string.Concat("<g>", ToStr(Call(atV_34, V.Undef, ((V)("rotate")), Arr(((V)("0")), ((V)("360"))), ((V)(0.6)))), ToStr(SHOE_2528), "</g>"))), ((V)(1D)), ((V)(((-ToNum(i_2551)) * 1.5)))));
f_2527.S(string.Concat("<circle cx=\"", ToStr(Call(f1_18, V.Undef, GetI(CallSpread1(p_2525, V.Undef, b_2556), 0))), "\" cy=\"", ToStr(Call(f1_18, V.Undef, GetI(CallSpread1(p_2525, V.Undef, b_2556), 1))), "\" r=\"", ToStr(Call(f1_18, V.Undef, ((V)((2D * ToNum(k_2526)))))), "\" fill=\"#ffe8a0\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0;0;1;0;0\" keyTimes=\"0;0.6;0.62;0.66;0.75;1\" dur=\"3s\"", ToStr(Call(B_67, V.Undef, ((V)(((-ToNum(i_2551)) * 1.5))))), " repeatCount=\"indefinite\"/></circle>"));
return default;
}, 2, "", true));
}
return Lit(ref _sh[191], _ln[191], ((V)("")), ((V)(f_2527.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2525, V.Undef, ((V)((-80D))), ((V)(0D)), ((V)((-14D)))), Call(p_2525, V.Undef, ((V)(80D)), ((V)(0D)), ((V)(14D))), Call(p_2525, V.Undef, ((V)((-80D))), ((V)(0D)), ((V)(14D))), Call(p_2525, V.Undef, ((V)(80D)), ((V)(0D)), ((V)((-14D)))), Call(p_2525, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2516[164]);
return D_2482;
return default;
}, 1, "", true), ref _ic96[165]);
SetC(PL9_89, "shoe8", FnTup((V _arrowThis2565, int _argc2559, V _a2561, V _a2562, V _a2563, V _a2564, V[] _rest2560) => {
return new Tup(Lit(ref _sh[192], _ln[192], ((V)((-38D))), ((V)(18D)), ((V)("right")), ((V)("gtoss"))), Lit(ref _sh[193], _ln[193], ((V)(38D)), ((V)((-18D))), ((V)("left")), ((V)("gtoss")), ((V)(0.5))));
}, 0, "", true), ref _ic96[166]);
SetC(N_63, "tunnel8", Fn((V _arrowThis2573, int _argc2566, V S_2572, V _a2569, V _a2570, V _a2571, V[] _rest2567) => {
IC[] _ic2594 = _ic;
V pl_2574 = default;
double L0_2575 = 0;
double R0_2576 = 0;
V D_2577 = default;
pl_2574 = Call(isPlay_53, V.Undef, S_2572);
L0_2575 = 90D;
R0_2576 = 13D;
D_2577 = Lit(ref _sh[194], _ln[194], ((V)(120D)), ((V)(50D)));
SetC(D_2577, "build", FnTup((V _arrowThis2585, int _argc2578, V P_2584, V _a2581, V _a2582, V _a2583, V[] _rest2579) => {
return new Tup(Call(solid_11, V.Undef, Lit(ref _sh[195], _ln[195], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(R0_2576))), ((V)(R0_2576)), ((V)(R0_2576)), ((V)(22D)), Call(rep_19, V.Undef, ((V)(9D)), FnTup((V _arrowThis2593, int _argc2586, V i_2592, V _a2589, V _a2590, V _a2591, V[] _rest2587) => {
return new Tup(((V)((((-L0_2575) / 2D) + ((ToNum(i_2592) * L0_2575) / 8D)))), ((V)(0D)), ((V)((NumTruthy((ToNum(i_2592) % 2D)) ? 0.94 : 1D))));
}, 1, "", true)), ((V)("#3f8ad8")), ((V)("fab")), ((V)(1D)))));
}, 1, "", true), ref _ic2594[167]);
SetC(D_2577, "fx", Fn((V _arrowThis2602, int _argc2595, V c_2601, V _a2598, V _a2599, V _a2600, V[] _rest2596) => {
IC[] _ic2606 = _ic;
V p_2603 = default;
V k_2604 = default;
JsStrBuf f_2605 = null;
p_2603 = GetC(c_2601, "p", ref _ic2606[168]);
k_2604 = GetC(c_2601, "k", ref _ic2606[169]);
f_2605 = new JsStrBuf("");
Call(rep_19, V.Undef, ((V)(9D)), Fn((V _arrowThis2614, int _argc2607, V i_2613, V _a2610, V _a2611, V _a2612, V[] _rest2608) => {
MC[] _mc2626 = _mc;
double x_2615 = 0;
V pts_2616 = default;
x_2615 = (((-L0_2575) / 2D) + ((ToNum(i_2613) * L0_2575) / 8D));
pts_2616 = Call(rep_19, V.Undef, ((V)(13D)), Fn((V _arrowThis2624, int _argc2617, V j_2623, V _a2620, V _a2621, V _a2622, V[] _rest2618) => {
double a_2625 = 0;
a_2625 = (((-PI_64) * 0.15) + (((ToNum(j_2623) / 12D) * PI_64) * 1.1));
return Call(p_2603, V.Undef, ((V)(x_2615)), ((V)((((((R0_2576 + (((FdLibm.Sin((a_2625 + (PI_64 / 2D))) * R0_2576) * (NumTruthy((ToNum(i_2613) % 2D)) ? 0.94 : 1D)) * 0D)) + ((R0_2576 * FdLibm.Cos(a_2625)) * 0D)) + ((R0_2576 * FdLibm.Sin(((-a_2625) + PI_64))) * 0D)) + (((R0_2576 * (NumTruthy((ToNum(i_2613) % 2D)) ? 0.94 : 1D)) * FdLibm.Cos((a_2625 - (PI_64 / 2D)))) * 0D)) + ((R0_2576 * FdLibm.Sin(a_2625)) * (NumTruthy((ToNum(i_2613) % 2D)) ? 0.94 : 1D))))), ((V)(((R0_2576 * FdLibm.Cos(a_2625)) * (NumTruthy((ToNum(i_2613) % 2D)) ? 0.94 : 1D)))));
return default;
}, 1, "", true));
if (!(NumTruthy((ToNum(i_2613) % 2D)))) {
f_2605.S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(pts_2616, "map", ref _mc2626[127], P2_22), "join", ref _mc2626[128], ((V)("L")))), "\" fill=\"none\" stroke=\"#1f4a8a\" stroke-width=\"", ToStr(Call(f1_18, V.Undef, ((V)((0.9 * ToNum(k_2604)))))), "\" opacity=\"0.7\"/>"));
}
return default;
}, 1, "", true));
f_2605.S(string.Concat("<g transform=\"", ToStr(Call(planeX_25, V.Undef, p_2603, ((V)(((L0_2575 / 2D) + 0.05))), ((V)(R0_2576)), ((V)(0D)))), "\"><ellipse rx=\"", NumStr(R0_2576), "\" ry=\"", NumStr(R0_2576), "\" fill=\"#1a2a4a\"/><ellipse rx=\"", NumStr((R0_2576 * 0.8)), "\" ry=\"", NumStr((R0_2576 * 0.8)), "\" fill=\"#0e1830\"/><ellipse rx=\"", NumStr(R0_2576), "\" ry=\"", NumStr(R0_2576), "\" fill=\"none\" stroke=\"#f2c14a\" stroke-width=\"1.6\"/></g>"));
Call(rep_19, V.Undef, ((V)(3D)), Fn((V _arrowThis2634, int _argc2627, V i_2633, V _a2630, V _a2631, V _a2632, V[] _rest2628) => {
double x_2635 = 0;
x_2635 = ((((-L0_2575) / 2D) + 12D) + (ToNum(i_2633) * 32D));
f_2605.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, Call(p_2603, V.Undef, ((V)(x_2635)), ((V)((R0_2576 * 1.6))), ((V)((R0_2576 * 0.8)))))), ") scale(", ToStr(Call(n4_21, V.Undef, k_2604)), ")\"><circle r=\"2\" fill=\"#f2c14a\" opacity=\"0.9\"/><circle r=\"1\" fill=\"#ffffff\"/></g>"));
return default;
}, 1, "", true));
if (Truthy(pl_2574)) {
f_2605.V(Call(ballFly_92, V.Undef, p_2603, k_2604, Arr(Arr(((V)(((L0_2575 / 2D) + 20D))), ((V)(2D)), ((V)(10D))), Arr(((V)(((L0_2575 / 2D) + 4D))), ((V)(2D)), ((V)(4D))), Arr(((V)(((L0_2575 / 2D) - 4D))), ((V)(2D)), ((V)(0D))), Arr(((V)(((L0_2575 / 2D) + 20D))), ((V)(2D)), ((V)(10D)))), ((V)(3.4)), Call(BALL_90, V.Undef, ((V)(2.2)), ((V)("tennis")))));
} else {
f_2605.V(Call(at_72, V.Undef, p_2603, k_2604, ((V)(((L0_2575 / 2D) + 14D))), ((V)(2.2)), ((V)(10D)), ((V)(1D)), Call(BALL_90, V.Undef, ((V)(2.2)), ((V)("tennis")))));
}
return Lit(ref _sh[196], _ln[196], ((V)("")), ((V)(f_2605.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2603, V.Undef, ((V)((((-L0_2575) / 2D) - 4D))), ((V)(0D)), ((V)((-R0_2576)))), Call(p_2603, V.Undef, ((V)(((L0_2575 / 2D) + 24D))), ((V)(0D)), ((V)((R0_2576 + 10D)))), Call(p_2603, V.Undef, ((V)(((-L0_2575) / 2D))), ((V)(((2D * R0_2576) + 4D))), ((V)(0D))), Call(p_2603, V.Undef, ((V)((L0_2575 / 2D))), ((V)(((2D * R0_2576) + 4D))), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2594[170]);
return D_2577;
return default;
}, 1, "", true), ref _ic96[171]);
SetC(PL9_89, "tunnel8", FnTup((V _arrowThis2642, int _argc2636, V _a2638, V _a2639, V _a2640, V _a2641, V[] _rest2637) => {
return new Tup(Lit(ref _sh[197], _ln[197], ((V)(54D)), ((V)(14D)), ((V)("left")), ((V)("gcrawl"))), Lit(ref _sh[198], _ln[198], ((V)((-56D))), ((V)(10D)), ((V)("right")), ((V)("gcrawl")), ((V)(0.5))));
}, 0, "", true), ref _ic96[172]);
SetC(N_63, "aframe8", Fn((V _arrowThis2650, int _argc2643, V S_2649, V _a2646, V _a2647, V _a2648, V[] _rest2644) => {
IC[] _ic2662 = _ic;
V pl_2651 = default;
V WD_2652 = default;
V D_2653 = default;
pl_2651 = Call(isPlay_53, V.Undef, S_2649);
WD_2652 = ((V)("#c08a52"));
D_2653 = Lit(ref _sh[199], _ln[199], ((V)(140D)), ((V)(90D)));
SetC(D_2653, "build", Fn((V _arrowThis2661, int _argc2654, V P_2660, V _a2657, V _a2658, V _a2659, V[] _rest2655) => {
return Arr(Call(box_12, V.Undef, ((V)((-26D))), ((V)(0D)), ((V)(0D)), ((V)(44D)), ((V)(1.4)), ((V)(44D)), ((V)("#a8683a")), Call(wd_30, V.Undef, Lit(ref _sh[200], _ln[200], ((V)(0.4))))), Call(prismZ_17, V.Undef, ((V)((-18D))), ((V)(18D)), Arr(Arr(((V)((-44D))), ((V)(1.4))), Arr(((V)((-8D))), ((V)(1.4))), Arr(((V)((-26D))), ((V)(33D)))), WD_2652, Call(wd_30, V.Undef, NewObj(0).V)), Call(prismZ_17, V.Undef, ((V)((-20D))), ((V)(20D)), Arr(Arr(((V)((-46.4))), ((V)(0.6))), Arr(((V)((-43D))), ((V)(0.6))), Arr(((V)((-24.4))), ((V)(35D))), Arr(((V)((-27.6))), ((V)(35D)))), ((V)("#7a4a2a")), Call(wd_30, V.Undef, NewObj(0).V)), Call(prismZ_17, V.Undef, ((V)((-20D))), ((V)(20D)), Arr(Arr(((V)((-9D))), ((V)(0.6))), Arr(((V)((-5.6))), ((V)(0.6))), Arr(((V)((-24.4))), ((V)(35D))), Arr(((V)((-27.6))), ((V)(35D)))), ((V)("#7a4a2a")), Call(wd_30, V.Undef, NewObj(0).V)));
}, 1, "", true), ref _ic2662[173]);
SetC(D_2653, "fx", Fn((V _arrowThis2670, int _argc2663, V c_2669, V _a2666, V _a2667, V _a2668, V[] _rest2664) => {
MC[] _mc2685 = _mc;
IC[] _ic2676 = _ic;
V p_2671 = default;
V k_2672 = default;
JsStrBuf f_2673 = null;
V un_2674 = default;
V FR_2675 = default;
p_2671 = GetC(c_2669, "p", ref _ic2676[174]);
k_2672 = GetC(c_2669, "k", ref _ic2676[175]);
f_2673 = JsStrBuf.Local("");
un_2674 = Call(turf_91, V.Undef, p_2671, ((V)(26D)), ((V)(6D)), ((V)(40D)), ((V)(40D)), ((V)("#5aa844")), ((V)("#6fbf54")));
f_2673.S(string.Concat("<g transform=\"", ToStr(Call(plane_24, V.Undef, p_2671, ((V)(18.05)), ((V)(33D)), ((V)((-44D))))), "\"><path d=\"M9 31.6V20A9 9 0 0 1 27 20V31.6Z\" fill=\"#2a1a10\"/><path d=\"M9 31.6V20A9 9 0 0 1 27 20V31.6\" fill=\"none\" stroke=\"#7a4a2a\" stroke-width=\"0.8\"/><rect x=\"11\" y=\"9\" width=\"14\" height=\"5\" rx=\"1\" fill=\"#f4efe6\" stroke=\"#7a4a2a\" stroke-width=\"0.4\"/><text x=\"18\" y=\"12.9\" text-anchor=\"middle\" font-family=\"Georgia, serif\" font-size=\"3.4\" font-weight=\"700\" fill=\"#7a4a2a\">SQUISH</text>", ToStr(InvokeC(Call(rep_19, V.Undef, ((V)(5D)), Fn((V _arrowThis2684, int _argc2677, V i_2683, V _a2680, V _a2681, V _a2682, V[] _rest2678) => {
return ((V)(string.Concat("<path d=\"M", NumStr((5D + (ToNum(i_2683) * 6.5))), " ", NumStr((31D - (ToNum(i_2683) * 0D))), " L18 ", NumStr(0.6), "\" stroke=\"#8a5a30\" stroke-width=\"0.3\" opacity=\"0.45\"/>")));
}, 1, "", true)), "join", ref _mc2685[129], ((V)("")))), "</g>"));
FR_2675 = ((V)("<ellipse rx=\"4\" ry=\"1.6\" fill=\"#ff4fb8\"/><ellipse rx=\"2.6\" ry=\"0.9\" fill=\"#ff8ad0\"/>"));
if (Truthy(pl_2651)) {
f_2673.V(Call(ballFly_92, V.Undef, p_2671, k_2672, InvokeC(Call(arc3_71, V.Undef, Arr(((V)(0D)), ((V)(6D)), ((V)(10D))), Arr(((V)(56D)), ((V)(6D)), ((V)(0D))), ((V)(16D)), ((V)(12D))), "concat", ref _mc2685[131], InvokeC(Call(arc3_71, V.Undef, Arr(((V)(56D)), ((V)(6D)), ((V)(0D))), Arr(((V)(0D)), ((V)(6D)), ((V)(10D))), ((V)(10D)), ((V)(10D))), "slice", ref _mc2685[130], ((V)(1D)))), ((V)(4D)), ((V)(string.Concat("<g>", ToStr(Call(atV_34, V.Undef, ((V)("scale")), Arr(((V)("1 1")), ((V)("1 0.7")), ((V)("1 1"))), ((V)(0.3)))), ToStr(FR_2675), "</g>")))));
} else {
f_2673.V(Call(at_72, V.Undef, p_2671, k_2672, ((V)(30D)), ((V)(0.6)), ((V)(14D)), ((V)(1D)), FR_2675));
}
return Lit(ref _sh[201], _ln[201], ((V)("")), un_2674, ((V)(f_2673.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2671, V.Undef, ((V)((-50D))), ((V)(0D)), ((V)((-22D)))), Call(p_2671, V.Undef, ((V)(66D)), ((V)(0D)), ((V)(46D))), Call(p_2671, V.Undef, ((V)((-50D))), ((V)(0D)), ((V)(22D))), Call(p_2671, V.Undef, ((V)(66D)), ((V)(0D)), ((V)((-34D)))), Call(p_2671, V.Undef, ((V)((-26D))), ((V)(36D)), ((V)(0D))), Call(p_2671, V.Undef, ((V)(30D)), ((V)(26D)), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2662[176]);
return D_2653;
return default;
}, 1, "", true), ref _ic96[177]);
SetC(PL9_89, "aframe8", FnTup((V _arrowThis2692, int _argc2686, V _a2688, V _a2689, V _a2690, V _a2691, V[] _rest2687) => {
return new Tup(Lit(ref _sh[202], _ln[202], ((V)(50D)), ((V)(6D)), ((V)("left")), ((V)("gfetch"))));
}, 0, "", true), ref _ic96[178]);
draw8_93 = GetC(RD_8, "draw", ref _ic96[179]);
SetC(RD_8, "draw", Fn((V _arrowThis2701, int _argc2693, V r_2699, V o_2700, V _a2697, V _a2698, V[] _rest2694) => {
MC[] _mc2706 = _mc;
IC[] _ic2703 = _ic;
V res_2702 = default;
res_2702 = Call(draw8_93, V.Undef, r_2699, o_2700);
if (Truthy(((!(Truthy(res_2702)) ? V.True : V.False) is var _t2704 && Truthy(_t2704) ? _t2704 : GetC(res_2702, "_p9", ref _ic2703[180])))) {
return res_2702;
}
SetC(res_2702, "_p9", ((V)(1D)), ref _ic2703[181]);
try {
V sp0_2705 = default;
sp0_2705 = (Truthy(GetC(r_2699, "spec", ref _ic2703[183])) ? GetI(InvokeC(GetC(r_2699, "spec", ref _ic2703[182]), "split", ref _mc2706[132], NewRegExp(RX1, "[.@*+]", "")), 0) : ((V)("")));
if (Truthy((GetK(PL9_89, sp0_2705) is var _t2707 && !Truthy(_t2707) ? _t2707 : GetC(res_2702, "bb", ref _ic2703[184])))) {
V p_2708 = default;
p_2708 = InvokeC(RD_8, "projOf", ref _mc2706[133], ((V)(1D)));
SetC(res_2702, "players", InvokeC(InvokeK(PL9_89, sp0_2705, (o_2700 is var _t2721 && !Truthy(_t2721) ? _t2721 : GetC(o_2700, "st", ref _ic2703[192]))), "map", ref _mc2706[134], Fn((V _arrowThis2716, int _argc2709, V q_2715, V _a2712, V _a2713, V _a2714, V[] _rest2710) => {
IC[] _ic2718 = _ic;
Tup s_2717 = default;
s_2717 = CallT(p_2708, V.Undef, GetC(q_2715, "x", ref _ic2718[185]), (GetC(q_2715, "y", ref _ic2718[186]) is var _t2719 && Truthy(_t2719) ? _t2719 : ((V)(0D))), GetC(q_2715, "z", ref _ic2718[187]));
return Lit(ref _sh[203], _ln[203], s_2717.Get(0), s_2717.Get(1), GetC(q_2715, "v", ref _ic2718[188]), GetC(q_2715, "a", ref _ic2718[189]), (!(!(Truthy(GetC(q_2715, "b", ref _ic2718[190])))) ? V.True : V.False), (GetC(q_2715, "d", ref _ic2718[191]) is var _t2720 && Truthy(_t2720) ? _t2720 : ((V)(0D))));
return default;
}, 1, "", true)), ref _ic2703[193]);
}
} catch (System.Exception _ex2722) {
V e_2723 = default;
e_2723 = Caught(_ex2722);
InvokeC(GV("console", ref _ic2703[195]), "warn", ref _mc2706[135], ((V)("reno plus9")), GetC(r_2699, "id", ref _ic2703[194]), e_2723);
}
return res_2702;
return default;
}, 2, "", true), ref _ic96[196]);
GAME_94 = Fn((V _arrowThis2736, int _argc2724, V spec_2730, V need_2731, V loop_2732, V live_2733, V[] _rest2725) => {
V note_2734 = default;
V extra_2735 = default;
note_2734 = (_argc2724 > 4 ? _rest2725[0] : V.Undef);
extra_2735 = (_argc2724 > 5 ? _rest2725[1] : V.Undef);
return Object_assign(Lit(ref _sh[204], _ln[204], spec_2730, ((V)("game")), need_2731, loop_2732, live_2733, note_2734), (extra_2735 is var _t2737 && Truthy(_t2737) ? _t2737 : NewObj(0).V));
}, 6, "", true);
SetC(RD_8, "SET9", Lit(ref _sh[221], _ln[221], Lit(ref _sh[205], _ln[205], ((V)("stump8")), ((V)("A rough-cut stump with flared roots, deep bark ridges and a sanded top that shows its growth rings. Set with a plate of cookies and a glass of lemonade."))), Lit(ref _sh[206], _ln[206], ((V)("mosaic8")), ((V)("A round bistro table with a hand-laid mosaic top (cobalt, terracotta, saffron and white tesserae in rings) on a scrolled wrought-iron base. Set with a cheese board, croissants and iced tea."))), Lit(ref _sh[207], _ln[207], ((V)("limeBench")), ((V)("A curved English limestone bench on three carved pedestals, with lichen spots and scroll detail. A picnic basket and a tea tray sit on it. Seats 3."))), Lit(ref _sh[208], _ln[208], ((V)("picnic8")), ((V)("A redwood A-frame picnic table with attached benches, set with a red gingham runner, watermelon slices, a burger platter, corn, a lemonade pitcher, glasses and ketchup. Seats 4."))), Lit(ref _sh[209], _ln[209], ((V)("teak8")), ((V)("A 10-foot reclaimed teak harvest table on chunky trestle legs, with a linen runner and a full feast: two roast chickens, salad, a bread loaf, a fruit bowl, cheese board, wine and candles."))), Lit(ref _sh[210], _ln[210], ((V)("onyx8")), ((V)("Glowing \u00b7 water flowing")), ((V)("A backlit honey-onyx banquet slab on bronze plinths. A water channel runs down the middle and spills off the end into a small basin. Set with sushi platters, fruit, cheese, champagne flutes and candles."))), Lit(ref _sh[211], _ln[211], ((V)("globe8")), ((V)("Hologram spinning")), ((V)("A chrome pedestal projecting a spinning holographic star-map globe (meridians turning, twinkling stars, constellation line, scan line) next to a floating crystal carafe and glass that bob in the air."))), Lit(ref _sh[212], _ln[212], ((V)("pedestal8")), ((V)("Floating")), ((V)("A solar-cell base that levitates a round drinks tray on a cyan magnetic field: pulsing field rings, a glow underneath, and two drinks riding the floating tray as it bobs."))), Lit(ref _sh[213], _ln[213], ((V)("tub8")), ((V)("Ice cold")), ((V)("A ribbed galvanized drinks tub packed with ice cubes, bottles and cans. Condensation drops slide down the outside and cold mist spills over the rim. A gingham napkin holder sits beside it."))), Lit(ref _sh[214], _ln[214], ((V)("chime8")), ((V)("Swaying \u00b7 ringing")), ((V)("Six copper chime tubes on a shepherd hook, each swinging on its own string, with a clapper and wind sail that ring them (sound rings ripple out). Beside it a painted birdhouse on a post with a little bird peeking out."))), Lit(ref _sh[215], _ln[215], ((V)("bucket8")), ((V)("tip")), ((V)("Tap to tip")), ((V)("An orange 5-gallon bucket turned upside down as a stool. Tap it: it tips over and rolls onto its side, trapped water gushes out into a spreading puddle and a sponge rolls out. Tap again to stand it back up."))), Lit(ref _sh[216], _ln[216], ((V)("zapper8")), ((V)("Zapping")), ((V)("A UV bug-zapper bulb on a post: violet glow behind a steel cage, moths circling the light, and every few seconds a bright zap flash with sparks."))), Lit(ref _sh[217], _ln[217], ((V)("drones8")), ((V)("Swarm flying")), ((V)("A docking hub that sends out a swarm of tiny glowing micro-drones. They fly smooth figure-eight loops in three colour layers, lights pulsing like fireflies."))), Call(GAME_94, V.Undef, ((V)("goal8")), ((V)(3D)), ((V)(120D)), ((V)("Needs 3 players")), ((V)("A regulation-style white goal with a full net, back stanchions and painted box lines on striped turf. Needs 3 players (a keeper and two strikers): they dribble, pass and shoot into the net in a 2-minute match that loops."))), Call(GAME_94, V.Undef, ((V)("hoop8")), ((V)(3D)), ((V)(120D)), ((V)("Needs 3 players")), ((V)("A driveway hoop: steel pole, glass backboard with the red square, orange rim and white net over a concrete court with a key. Needs 3 players for a 2-minute pickup game that loops."))), Call(GAME_94, V.Undef, ((V)("hoop8")), ((V)(3D)), ((V)(120D)), ((V)("Needs 3 players")), ((V)("The driveway hoop in gold: gold pole and base, glass backboard with gold trim, a gold rim and white net over chalk court lines. Needs 3 players for a 2-minute pickup game that loops."))), Call(GAME_94, V.Undef, ((V)("golf8")), ((V)(2D)), ((V)(60D)), ((V)("Needs 2 players")), ((V)("A three-hole putting green (fringe, cups, numbered flags) with an outdoor cinema screen on a black frame playing a cartoon. Needs 2 players: they putt while the movie plays, looping every minute."))), Call(GAME_94, V.Undef, ((V)("dome8")), ((V)(4D)), ((V)(60D)), ((V)("Needs 4 players")), ((V)("A sturdy geodesic climbing dome in four colours on a rubber mulch pad. Fits 4 players who climb and play on it in a 1-minute loop."))), Call(GAME_94, V.Undef, ((V)("bounce8")), ((V)(1D)), ((V)(60D)), ((V)("1 player")), ((V)("A glass anti-gravity dome with a glowing ring base and floating orbs inside, plus an automated fetch launcher that lobs a glowing ball. 1 player bounces and fetches in a 1-minute loop."))), Call(GAME_94, V.Undef, ((V)("agility8")), ((V)(2D)), ((V)(60D)), ((V)("Needs 2 players")), ((V)("An agility course: a tire jump in a blue frame, a red seesaw on a yellow fulcrum that rocks without stopping, and weave poles on turf. Needs 2 players."))), Call(GAME_94, V.Undef, ((V)("bocce8")), ((V)(2D)), ((V)(120D)), ((V)("Needs 2 players")), ((V)("A cedar-framed bocce court with red and green balls and a pallino, next to a blue ping-pong table with net. Needs 2 players for a 2-minute rally + bocce match that loops."))), Call(GAME_94, V.Undef, ((V)("tether8")), ((V)(2D)), ((V)(120D)), ((V)("Needs 2 players")), ((V)("A tetherball pole in a concrete base with a chalk circle. Needs 2 players: the yellow ball whips round the pole on its rope as they strike it, round after round."))), Call(GAME_94, V.Undef, ((V)("villa8")), ((V)(1D)), ((V)(120D)), ((V)("Up to 3 players")), ((V)("A white mini-mansion for pets: columns, a blue roof with a gold crest, arched door, windows and a balcony, beside a splash pad of rising water jets and ripples. Fits up to 3 for a 2-minute splash-and-play loop.")), Lit(ref _sh[218], _ln[218], ((V)(3D)))), Call(GAME_94, V.Undef, ((V)("cornhole8")), ((V)(2D)), ((V)(120D)), ((V)("Needs 2 players")), ((V)("Two angled cornhole boards (blue and red) with holes and edge lines, and beanbags. Needs 2 players: beanbags arc across and land on the boards in a 2-minute match that loops."))), Call(GAME_94, V.Undef, ((V)("hop8")), ((V)(3D)), ((V)(120D)), ((V)("Needs 3 players")), ((V)("A clean chalk hopscotch court on concrete: numbered squares 1 to 10 in bright chalk colours and a HOME arc. Needs 3 players: one hops, one tosses the stone, one waits, in a 2-minute loop."))), Call(GAME_94, V.Undef, ((V)("shoe8")), ((V)(2D)), ((V)(120D)), ((V)("Needs 2 players")), ((V)("Two horseshoe pits with sand boxes, wooden backstops and steel stakes. Needs 2 players: horseshoes spin through the air and ring the stakes in a 2-minute match that loops.")), Lit(ref _sh[219], _ln[219], ((V)("Horseshoe Pits with Steel Stakes")))), Call(GAME_94, V.Undef, ((V)("tunnel8")), ((V)(2D)), ((V)(60D)), ((V)("Needs 2 players")), ((V)("A blue pop-up pet tunnel with wire rings and a tennis ball. Needs 2 players who crawl through after the ball in a 1-minute loop.")), Lit(ref _sh[220], _ln[220], ((V)("Pop-Up Pet Tunnel & Tennis Ball")))), Call(GAME_94, V.Undef, ((V)("aframe8")), ((V)(1D)), ((V)(60D)), ((V)("1 player")), ((V)("A cedar A-frame pet house with an arched door and name plate, on a frisbee turf patch. 1 player catches the frisbee and rests in a 1-minute loop.")))), ref _ic96[197]);
edit8_95 = GetC(RD_8, "edit", ref _ic96[198]);
SetC(RD_8, "edit", Fn((V _arrowThis2745, int _argc2738, V rows_2744, V _a2741, V _a2742, V _a2743, V[] _rest2739) => {
MC[] _mc2755 = _mc;
return InvokeC(Call(edit8_95, V.Undef, rows_2744), "map", ref _mc2755[136], Fn((V _arrowThis2753, int _argc2746, V r_2752, V _a2749, V _a2750, V _a2751, V[] _rest2747) => {
IC[] _ic2754 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET9", ref _ic2754[201]), GetC(r_2752, "id", ref _ic2754[202]))) ? Object_assign(NewObj(0).V, r_2752, GetK(GetC(RD_8, "SET9", ref _ic2754[199]), GetC(r_2752, "id", ref _ic2754[200]))) : r_2752);
}, 1, "", true));
}, 1, "", true), ref _ic96[203]);
SetC(RD_8, "PLUS9", ((V)(1D)), ref _ic96[204]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
