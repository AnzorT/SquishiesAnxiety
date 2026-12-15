// reno-plus7.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus7_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        // lerp (reno-plus7.js:21), called directly
        static double H168(double a_169, double b_170, double t_171) { return (a_169 + ((b_170 - a_169) * t_171)); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("play", "");
_ic = NewIC(208);
_mc = NewMC(174);
_sh = new Shape[216];
_ln = new string[][] {
new string[] { "defs", "svg" },
new string[] { "x", "hh", "ww" },
new string[] { "pool", "kid", "cedar", "koi", "marble", "lagoon", "night" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "round", "seats" },
new string[] { "n", "rg", "shine" },
new string[] { "rx" },
new string[] { "rx" },
new string[] { "y", "sh" },
new string[] { "sh", "y", "rim", "pal", "cs", "floor", "rip", "gl" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "round", "seats" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "r", "yaw" },
new string[] { "r", "yaw" },
new string[] { "build", "wrap" },
new string[] { "rx" },
new string[] { "rx" },
new string[] { "y", "sh" },
new string[] { "sh", "y", "rim", "pal", "cs", "floor", "rip", "gl", "over" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d" },
new string[] { "rz", "n" },
new string[] { "sx", "sy", "sz", "k", "n", "yaw" },
new string[] { "sx", "sy", "k", "n", "soft" },
new string[] { "sx", "sy", "k", "n", "yaw" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "sx", "sy", "k", "n", "yaw" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "r" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "sx", "sy", "k", "n", "soft" },
new string[] { "sx", "sy", "k", "n", "soft" },
new string[] { "rx", "rz" },
new string[] { "sh", "y", "pal", "cs", "caust", "tint", "floor", "under", "over", "slow", "rip", "gl" },
new string[] { "build", "wrap" },
new string[] { "mw" },
new string[] { "streaks", "mist", "op" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "seats" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "hx", "hz", "r" },
new string[] { "hx", "hz", "r" },
new string[] { "y", "sh" },
new string[] { "sh", "y", "rim", "pal", "cs", "floor", "over", "rip", "gl" },
new string[] { "r" },
new string[] { "shine" },
new string[] { "mat", "soft" },
new string[] { "mat", "soft", "sx", "sy", "sz", "k", "n" },
new string[] { "n" },
new string[] { "mat", "soft", "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "build", "wrap" },
new string[] { "seed", "n", "H", "col", "op", "d", "r0", "r1", "drift", "b" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "w", "d", "seats" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "pts" },
new string[] { "p3" },
new string[] { "sh", "y", "rim", "pal", "cs", "floor", "flow", "rip", "gl" },
new string[] { "sx", "sy", "k", "n", "yaw" },
new string[] { "sx", "sy", "k", "n", "soft" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "rg", "shine" },
new string[] { "mat", "soft", "n", "rg" },
new string[] { "build", "wrap" },
new string[] { "streaks", "mist", "op" },
new string[] { "pts" },
new string[] { "sh", "y", "pal", "flow", "gl", "wave" },
new string[] { "mw", "op" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "round" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "sx", "sy", "k", "n", "shine" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "k", "n" },
new string[] { "sx", "k", "n", "shine" },
new string[] { "sx", "k", "n" },
new string[] { "rx" },
new string[] { "rx" },
new string[] { "y", "sh" },
new string[] { "sh", "y", "rim", "pal", "cs", "rip", "gl" },
new string[] { "rx" },
new string[] { "rx" },
new string[] { "y", "sh" },
new string[] { "sh", "y", "rim", "pal", "cs", "rip", "gl" },
new string[] { "rx" },
new string[] { "rx" },
new string[] { "y", "sh" },
new string[] { "sh", "y", "rim", "pal", "cs", "rip", "gl", "edge" },
new string[] { "n", "rg" },
new string[] { "n", "shine" },
new string[] { "build", "wrap" },
new string[] { "n", "rg" },
new string[] { "n", "shine" },
new string[] { "build", "wrap" },
new string[] { "n" },
new string[] { "sy", "k", "shine" },
new string[] { "k" },
new string[] { "build", "wrap" },
new string[] { "defs", "front", "bb" },
new string[] { "y", "r" },
new string[] { "w", "d", "round", "glow" },
new string[] { "n", "shine" },
new string[] { "mat", "n", "shine" },
new string[] { "rx" },
new string[] { "rx" },
new string[] { "y", "sh" },
new string[] { "sh", "y", "rim", "pal", "cs", "caust", "floor", "under", "rip", "gl" },
new string[] { "ax", "sh", "c", "a", "b", "r", "yaw", "rings", "col", "mat", "shine" },
new string[] { "seed", "n", "sp", "h", "w", "emb", "noGlow" },
new string[] { "build", "wrap" },
new string[] { "seed", "n", "H", "col", "op", "d", "r1" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "y", "r" },
new string[] { "w", "d", "round", "glow" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "seed", "n", "sp", "h", "w", "emb" },
new string[] { "seed", "n", "H", "col", "op", "d", "r1", "drift" },
new string[] { "defs", "back", "under", "front", "bb" },
new string[] { "y", "r" },
new string[] { "w", "d", "round", "glow" },
new string[] { "n" },
new string[] { "n", "rg", "shine" },
new string[] { "n", "shine" },
new string[] { "seed", "n", "sp", "h", "w", "emb" },
new string[] { "seed", "n", "sp", "h", "noGlow", "emb" },
new string[] { "seed", "n", "sp", "h", "noGlow", "emb" },
new string[] { "seed", "n", "H", "op", "d", "r1", "drift" },
new string[] { "defs", "back", "under", "front", "bb" },
new string[] { "w", "d", "round" },
new string[] { "n", "rg", "shine" },
new string[] { "n", "shine" },
new string[] { "n", "rg", "shine" },
new string[] { "n", "rg", "shine" },
new string[] { "n", "shine" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "shine" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat", "shine" },
new string[] { "build" },
new string[] { "build", "wrap" },
new string[] { "build", "wrap" },
new string[] { "build" },
new string[] { "seed", "n", "H", "col", "op", "d", "r1", "drift" },
new string[] { "seed", "n", "sp", "h", "emb" },
new string[] { "seed", "n", "sp", "h", "emb" },
new string[] { "defs", "back", "under", "front", "bb" },
new string[] { "y", "r" },
new string[] { "w", "d", "glow" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "r" },
new string[] { "seed", "n", "sp", "h", "w", "emb" },
new string[] { "seed", "n", "H", "col", "op", "d", "r1", "drift", "b" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "play", "live", "note" },
new string[] { "spec", "play", "live", "note" },
new string[] { "spec", "play", "live", "note" },
new string[] { "YRD-015", "YRD-035", "YRD-055", "YRD-075", "YRD-095", "YRD-106", "YRD-098", "YRD-058", "YRD-038", "YRD-022", "YRD-002" }
};
Call(Named(boot_388 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic383 = _ic;
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V solid_11 = default;
V box_12 = default;
V cyl_13 = default;
V ball_14 = default;
V arcW_15 = default;
V prismZ_16 = default;
V f1_17 = default;
V rep_18 = default;
V rng_19 = default;
V n4_20 = default;
V P2_21 = default;
V mtx_22 = default;
V plane_23 = default;
V planeX_24 = default;
V planeH_25 = default;
V an_26 = default;
V BLUR_27 = default;
V bbOf_28 = default;
V mt_29 = default;
V wd_30 = default;
V cer_31 = default;
V pt_32 = default;
V N_33 = default;
double PI_34 = 0;
V GOLD_35 = default;
V CH_36 = default;
V MARB_37 = default;
V isPlay_38 = default;
V B_39 = default;
V kts_40 = default;
V anV_41 = default;
V atV_42 = default;
V once_43 = default;
V onceT_44 = default;
V st_45 = default;
V G_46 = default;
V L_47 = default;
V lerp_48 = default;
V shade7_49 = default;
V lerpA_50 = default;
V ellPts_51 = default;
V rrPts_52 = default;
V shPts_53 = default;
V lp_54 = default;
V sp_55 = default;
V quad_56 = default;
V planeT_57 = default;
V facing_58 = default;
V aboveFront_59 = default;
V tube_60 = default;
V curve_61 = default;
double UID_62 = 0;
V WP_63 = default;
V C1_64 = default;
V C2_65 = default;
V ripple_66 = default;
V STAR4_67 = default;
V water_68 = default;
V WDEF_69 = default;
V fall_70 = default;
V stream_71 = default;
V FDEF_72 = default;
V FLP_73 = default;
V tongue_74 = default;
V embers_75 = default;
V flames_76 = default;
V smoke_77 = default;
V glowE_78 = default;
V DUCK_79 = default;
V BBALL_80 = default;
V BBDEF_81 = default;
V edit6_82 = default;
if (_self1.IsNullish) _self1 = GlobalV;
water_68 = Fn((V _self83, int _argc84, V p_90, V o_91, V _a88, V _a89, V[] _rest85) => {
MC[] _mc123 = _mc;
IC[] _ic111 = _ic;
V id_92 = default;
V pts_93 = default;
V Lp_94 = default;
V C_95 = default;
V R_96 = default;
V cs_97 = default;
double x0_98 = 0;
double x1_99 = 0;
double z0_100 = 0;
double z1_101 = 0;
double cx_102 = 0;
double cz_103 = 0;
V rect_104 = default;
double t1_105 = 0;
double t2_106 = 0;
double sp1_107 = 0;
V defs_108 = default;
JsStrBuf s_109 = null;
V svg_110 = default;
if (_self83.IsNullish) _self83 = GlobalV;
id_92 = ((V)(JsStrBuf.Begin().S("w7").N(++UID_62).End()));
pts_93 = Call(shPts_53, V.Undef, GetC(o_91, "sh", ref _ic111[0]));
Lp_94 = Call(lp_54, V.Undef, pts_93);
C_95 = (GetC(o_91, "pal", ref _ic111[1]) is var _t112 && Truthy(_t112) ? _t112 : GetC(WP_63, "pool", ref _ic111[2]));
R_96 = Call(rng_19, V.Undef, Add(id_92, (GetC(o_91, "seed", ref _ic111[3]) is var _t113 && Truthy(_t113) ? _t113 : ((V)("")))));
cs_97 = (GetC(o_91, "cs", ref _ic111[4]) is var _t114 && Truthy(_t114) ? _t114 : ((V)(1D)));
x0_98 = 1000000000D;
x1_99 = (-1000000000D);
z0_100 = 1000000000D;
z1_101 = (-1000000000D);
cx_102 = 0D;
cz_103 = 0D;
InvokeC(pts_93, "forEach", ref _mc123[0], Fn((V _arrowThis122, int _argc115, V q_121, V _a118, V _a119, V _a120, V[] _rest116) => {
x0_98 = Min(x0_98, ToNum(GetI(q_121, 0)));
x1_99 = Max(x1_99, ToNum(GetI(q_121, 0)));
z0_100 = Min(z0_100, ToNum(GetI(q_121, 1)));
z1_101 = Max(z1_101, ToNum(GetI(q_121, 1)));
cx_102 = (cx_102 + (ToNum(GetI(q_121, 0)) / ToNum(GetLen(pts_93))));
cz_103 = (cz_103 + (ToNum(GetI(q_121, 1)) / ToNum(GetLen(pts_93))));
return default;
}, 1, "", true));
rect_104 = Fn((V _arrowThis132, int _argc124, V fill_130, V op_131, V _a128, V _a129, V[] _rest125) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_17, V.Undef, ((V)((x0_98 - 2D))))), "\" y=\"", ToStr(Call(f1_17, V.Undef, ((V)((z0_100 - 2D))))), "\" width=\"", ToStr(Call(f1_17, V.Undef, ((V)(((x1_99 - x0_98) + 4D))))), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(((z1_101 - z0_100) + 4D))))), "\" fill=\"", ToStr(fill_130), "\" opacity=\"", ToStr(op_131), "\"/>")));
}, 2, "", true);
t1_105 = (22D * ToNum(cs_97));
t2_106 = (31D * ToNum(cs_97));
sp1_107 = (Truthy(GetC(o_91, "slow", ref _ic111[5])) ? 2D : 1D);
defs_108 = ((V)(JsStrBuf.Begin().S(string.Concat("<clipPath id=\"", ToStr(id_92), "L\"><path d=\"", ToStr(Lp_94), "\"/></clipPath>")).S((Truthy(GetC(o_91, "rim", ref _ic111[15])) ? string.Concat("<clipPath id=\"", ToStr(id_92), "S\"><path d=\"", ToStr((Truthy(GetC(GetC(o_91, "rim", ref _ic111[13]), "p3", ref _ic111[14])) ? ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(GetC(GetC(o_91, "rim", ref _ic111[6]), "p3", ref _ic111[7]), "map", ref _mc123[1], Fn((V _arrowThis140, int _argc133, V q_139, V _a136, V _a137, V _a138, V[] _rest134) => {
return Call(P2_21, V.Undef, CallSpread1(p_90, V.Undef, q_139));
}, 1, "", true)), "join", ref _mc123[2], ((V)("L")))).S("Z").End())) : Call(sp_55, V.Undef, p_90, Call(shPts_53, V.Undef, (GetC(GetC(o_91, "rim", ref _ic111[8]), "sh", ref _ic111[9]) is var _t141 && Truthy(_t141) ? _t141 : GetC(o_91, "sh", ref _ic111[10]))), GetC(GetC(o_91, "rim", ref _ic111[11]), "y", ref _ic111[12])))), "\"/></clipPath>") : "")).S(string.Concat("<linearGradient id=\"", ToStr(id_92), "g\" gradientUnits=\"userSpaceOnUse\" x1=\"", ToStr(Call(f1_17, V.Undef, ((V)((cx_102 - ((x1_99 - x0_98) * 0.12)))))), "\" y1=\"", ToStr(Call(f1_17, V.Undef, ((V)(z0_100)))), "\" x2=\"", ToStr(Call(f1_17, V.Undef, ((V)((cx_102 + ((x1_99 - x0_98) * 0.12)))))), "\" y2=\"", ToStr(Call(f1_17, V.Undef, ((V)(z1_101)))), "\">", ToStr(Call(st_45, V.Undef, Arr(Arr(((V)(0D)), GetI(C_95, 2), Call(n4_20, V.Undef, ((V)((0.92 * ToNum((GetC(o_91, "tint", ref _ic111[16]) is var _t142 && Truthy(_t142) ? _t142 : ((V)(1D))))))))), Arr(((V)(0.3)), GetI(C_95, 1), Call(n4_20, V.Undef, ((V)((0.55 * ToNum((GetC(o_91, "tint", ref _ic111[17]) is var _t143 && Truthy(_t143) ? _t143 : ((V)(1D))))))))), Arr(((V)(1D)), GetI(C_95, 0), Call(n4_20, V.Undef, ((V)((0.4 * ToNum((GetC(o_91, "tint", ref _ic111[18]) is var _t144 && Truthy(_t144) ? _t144 : ((V)(1D)))))))))))), "</linearGradient>")).S(string.Concat("<pattern id=\"", ToStr(id_92), "a\" width=\"", ToStr(Call(f1_17, V.Undef, ((V)(t1_105)))), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(t1_105)))), "\" patternUnits=\"userSpaceOnUse\"><path d=\"", ToStr(C1_64), "\" transform=\"scale(", ToStr(cs_97), ")\" fill=\"none\" stroke=\"", ToStr(GetI(C_95, 3)), "\" stroke-width=\"0.85\" stroke-linecap=\"round\"/><animateTransform attributeName=\"patternTransform\" type=\"translate\" values=\"0 0;", ToStr(Call(f1_17, V.Undef, ((V)(t1_105)))), " ", ToStr(Call(f1_17, V.Undef, ((V)(t1_105)))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)((9D * sp1_107))))), "s\" repeatCount=\"indefinite\"/></pattern>")).S(string.Concat("<pattern id=\"", ToStr(id_92), "b\" width=\"", ToStr(Call(f1_17, V.Undef, ((V)(t2_106)))), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(t2_106)))), "\" patternUnits=\"userSpaceOnUse\"><path d=\"", ToStr(C2_65), "\" transform=\"scale(", ToStr(cs_97), ")\" fill=\"none\" stroke=\"", ToStr(GetI(C_95, 3)), "\" stroke-width=\"1.1\" stroke-linecap=\"round\"/><animateTransform attributeName=\"patternTransform\" type=\"translate\" values=\"", ToStr(Call(f1_17, V.Undef, ((V)(t2_106)))), " 0;0 ", ToStr(Call(f1_17, V.Undef, ((V)(t2_106)))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)((13D * sp1_107))))), "s\" repeatCount=\"indefinite\"/></pattern>")).S(string.Concat("<pattern id=\"", ToStr(id_92), "w\" width=\"16\" height=\"9\" patternUnits=\"userSpaceOnUse\"><path d=\"M1.5 2.6q2.2-1.5 4.4 0M9.5 7q2.2-1.5 4.4 0\" stroke=\"#ffffff\" stroke-width=\"0.55\" stroke-linecap=\"round\" fill=\"none\"/><animateTransform attributeName=\"patternTransform\" type=\"translate\" values=\"0 0;", (Truthy(GetC(o_91, "flow", ref _ic111[19])) ? "32 0" : "16 9"), "\" dur=\"", NumStr((Truthy(GetC(o_91, "flow", ref _ic111[20])) ? 3D : (7D * sp1_107))), "s\" repeatCount=\"indefinite\"/></pattern>")).S(string.Concat("<pattern id=\"", ToStr(id_92), "v\" width=\"23\" height=\"13\" patternUnits=\"userSpaceOnUse\"><path d=\"M2 4q3-2 6 0M13 10q3-2 6 0\" stroke=\"#ffffff\" stroke-width=\"0.45\" stroke-linecap=\"round\" fill=\"none\"/><animateTransform attributeName=\"patternTransform\" type=\"translate\" values=\"0 0;", (Truthy(GetC(o_91, "flow", ref _ic111[21])) ? "46 0" : "-23 13"), "\" dur=\"", NumStr((Truthy(GetC(o_91, "flow", ref _ic111[22])) ? 4.2 : (10D * sp1_107))), "s\" repeatCount=\"indefinite\"/></pattern>")).V(Call(BLUR_27, V.Undef, ((V)(JsStrBuf.Begin().V(id_92).S("f").End())), ((V)(1.6)))).End()));
s_109 = new JsStrBuf(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(Lp_94), "\" fill=\"", ToStr(GetI(C_95, 0)), "\"/>")).V((GetC(o_91, "floor", ref _ic111[23]) is var _t145 && Truthy(_t145) ? _t145 : ((V)("")))).End());
s_109.V(Add(Add(Call(rect_104, V.Undef, ((V)(string.Concat("url(#", ToStr(id_92), "a)"))), (GetC(o_91, "caust", ref _ic111[25]).IsNullish ? ((V)(0.42)) : GetC(o_91, "caust", ref _ic111[24]))), Call(rect_104, V.Undef, ((V)(string.Concat("url(#", ToStr(id_92), "b)"))), ((V)((ToNum((GetC(o_91, "caust", ref _ic111[27]).IsNullish ? ((V)(0.42)) : GetC(o_91, "caust", ref _ic111[26]))) * 0.7))))), (GetC(o_91, "under", ref _ic111[28]) is var _t146 && Truthy(_t146) ? _t146 : ((V)("")))));
s_109.S(string.Concat("<path d=\"", ToStr(Lp_94), "\" fill=\"url(#", ToStr(id_92), "g)\"/><path d=\"", ToStr(Lp_94), "\" fill=\"none\" stroke=\"", ToStr(GetI(C_95, 2)), "\" stroke-width=\"", ToStr((GetC(o_91, "edge", ref _ic111[29]) is var _t147 && Truthy(_t147) ? _t147 : ((V)(5D)))), "\" opacity=\"0.5\" filter=\"url(#", ToStr(id_92), "f)\"/>"));
s_109.V(Add(Call(rect_104, V.Undef, ((V)(string.Concat("url(#", ToStr(id_92), "w)"))), (GetC(o_91, "wave", ref _ic111[31]).IsNullish ? ((V)(0.5)) : GetC(o_91, "wave", ref _ic111[30]))), Call(rect_104, V.Undef, ((V)(string.Concat("url(#", ToStr(id_92), "v)"))), ((V)((ToNum((GetC(o_91, "wave", ref _ic111[33]).IsNullish ? ((V)(0.5)) : GetC(o_91, "wave", ref _ic111[32]))) * 0.75))))));
InvokeC((GetC(o_91, "rip", ref _ic111[34]) is var _t156 && Truthy(_t156) ? _t156 : Arr()), "forEach", ref _mc123[3], Fn((V _arrowThis155, int _argc148, V r_154, V _a151, V _a152, V _a153, V[] _rest149) => {
return ((V)(s_109.V(CallSpread1(ripple_66, V.Undef, r_154)).Str));
}, 1, "", true));
Call(rep_18, V.Undef, (GetC(o_91, "gl", ref _ic111[36]).IsNullish ? ((V)(6D)) : GetC(o_91, "gl", ref _ic111[35])), Fn((V _arrowThis164, int _argc157, V i_163, V _a160, V _a161, V _a162, V[] _rest158) => {
V q_165 = default;
double f_166 = 0;
double d_167 = 0;
q_165 = GetIdx(pts_93, System.Math.Floor((ToNum(Call(R_96, V.Undef)) * ToNum(GetLen(pts_93)))));
f_166 = (System.Math.Sqrt(ToNum(Call(R_96, V.Undef))) * 0.85);
d_167 = (2.2 + (ToNum(Call(R_96, V.Undef)) * 1.6));
s_109.S(string.Concat("<path d=\"", ToStr(STAR4_67), "\" fill=\"#ffffff\" opacity=\"0\" transform=\"translate(", ToStr(Call(f1_17, V.Undef, ((V)(H168(cx_102, ToNum(GetI(q_165, 0)), f_166))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(H168(cz_103, ToNum(GetI(q_165, 1)), f_166))))), ") scale(", ToStr(Call(n4_20, V.Undef, ((V)((0.8 + (ToNum(Call(R_96, V.Undef)) * 0.7)))))), ")\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0;0;1;0")), Call(n4_20, V.Undef, ((V)(d_167))), Call(n4_20, V.Undef, ((V)(((-ToNum(Call(R_96, V.Undef))) * d_167)))))), "</path>"));
return default;
}, 1, "", true));
s_109.V((GetC(o_91, "over", ref _ic111[37]) is var _t172 && Truthy(_t172) ? _t172 : ((V)("")))).S(string.Concat("<path d=\"", ToStr(Lp_94), "\" fill=\"none\" stroke=\"", ToStr(GetI(C_95, 3)), "\" stroke-width=\"0.7\" opacity=\"0.75\"/>"));
svg_110 = ((V)(string.Concat("<g", (Truthy(GetC(o_91, "rim", ref _ic111[38])) ? string.Concat(" clip-path=\"url(#", ToStr(id_92), "S)\"") : ""), "><g transform=\"", ToStr(Call(planeH_25, V.Undef, p_90, GetC(o_91, "y", ref _ic111[39]))), "\"><g clip-path=\"url(#", ToStr(id_92), "L)\">", s_109.Str, "</g>", ToStr((GetC(o_91, "top", ref _ic111[40]) is var _t173 && Truthy(_t173) ? _t173 : ((V)("")))), "</g></g>")));
return Lit(ref _sh[0], _ln[0], defs_108, svg_110);
return default;
}, 2, "water", false);
fall_70 = Fn((V _self174, int _argc175, V p_181, V k_182, V A_183, V Cc_184, V[] _rest176) => {
MC[] _mc202 = _mc;
IC[] _ic219 = _ic;
V a_187 = default;
V c_188 = default;
V b_189 = default;
double n_190 = 0;
JsStrBuf s_191 = null;
V m_192 = default;
V Bt_185 = default;
V o_186 = default;
if (_self174.IsNullish) _self174 = GlobalV;
Bt_185 = (_argc175 > 4 ? _rest176[0] : V.Undef);
o_186 = (_argc175 > 5 ? _rest176[1] : V.Undef);
o_186 = (o_186 is var _t193 && Truthy(_t193) ? _t193 : NewObj(0).V);
a_187 = InvokeC(A_183, "map", ref _mc202[4], Fn((V _arrowThis201, int _argc194, V q_200, V _a197, V _a198, V _a199, V[] _rest195) => {
return CallSpread1(p_181, V.Undef, q_200);
}, 1, "", true));
c_188 = InvokeC(Cc_184, "map", ref _mc202[5], Fn((V _arrowThis210, int _argc203, V q_209, V _a206, V _a207, V _a208, V[] _rest204) => {
return CallSpread1(p_181, V.Undef, q_209);
}, 1, "", true));
b_189 = InvokeC(Bt_185, "map", ref _mc202[6], Fn((V _arrowThis218, int _argc211, V q_217, V _a214, V _a215, V _a216, V[] _rest212) => {
return CallSpread1(p_181, V.Undef, q_217);
}, 1, "", true));
n_190 = (ToNum(GetLen(a_187)) - 1D);
s_191 = new JsStrBuf(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(a_187, "map", ref _mc202[7], P2_21), "join", ref _mc202[8], ((V)("L")))), "Q", ToStr(Call(P2_21, V.Undef, GetIdx(c_188, n_190))), " ", ToStr(Call(P2_21, V.Undef, GetIdx(b_189, n_190))), "L", ToStr(InvokeC(InvokeC(InvokeC(InvokeC(b_189, "slice", ref _mc202[9]), "reverse", ref _mc202[10]), "map", ref _mc202[11], P2_21), "join", ref _mc202[12], ((V)("L")))), "Q", ToStr(Call(P2_21, V.Undef, GetI(c_188, 0))), " ", ToStr(Call(P2_21, V.Undef, GetI(a_187, 0))), "Z\" fill=\"url(#w7fall)\" opacity=\"", ToStr((GetC(o_186, "op", ref _ic219[41]) is var _t220 && Truthy(_t220) ? _t220 : ((V)(0.8)))), "\"/>"));
m_192 = (GetC(o_186, "streaks", ref _ic219[42]) is var _t221 && Truthy(_t221) ? _t221 : ((V)(Max(4D, ((n_190 * 2D) + 2D)))));
Call(rep_18, V.Undef, m_192, Fn((V _arrowThis229, int _argc222, V i_228, V _a225, V _a226, V _a227, V[] _rest223) => {
double t_230 = 0;
V A1_231 = default;
V C2_232 = default;
V B1_233 = default;
double len_234 = 0;
t_230 = (ToNum(Add(i_228, ((V)(0.5)))) / ToNum(m_192));
A1_231 = Call(lerpA_50, V.Undef, a_187, ((V)(t_230)));
C2_232 = Call(lerpA_50, V.Undef, c_188, ((V)(t_230)));
B1_233 = Call(lerpA_50, V.Undef, b_189, ((V)(t_230)));
len_234 = (Hypot((ToNum(GetI(B1_233, 0)) - ToNum(GetI(A1_231, 0))), (ToNum(GetI(B1_233, 1)) - ToNum(GetI(A1_231, 1)))) + 1D);
s_191.S(string.Concat("<path d=\"M", ToStr(Call(P2_21, V.Undef, A1_231)), "Q", ToStr(Call(P2_21, V.Undef, C2_232)), " ", ToStr(Call(P2_21, V.Undef, B1_233)), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)(((0.45 + ((ToNum(i_228) % 3D) * 0.22)) * ToNum(k_182)))))), "\" stroke-linecap=\"round\" stroke-dasharray=\"", ToStr(Call(f1_17, V.Undef, ((V)((len_234 * 0.22))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((len_234 * 0.14))))), "\" opacity=\"", ToStr(Call(n4_20, V.Undef, ((V)((0.45 + ((ToNum(i_228) % 2D) * 0.35)))))), "\">", ToStr(Call(an_26, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_17, V.Undef, ((V)((len_234 * 0.72))))).End())), Call(n4_20, V.Undef, ((V)((0.55 + ((ToNum(i_228) % 4D) * 0.07))))), Call(n4_20, V.Undef, ((V)(((-ToNum(i_228)) * 0.13)))))), "</path>"));
return default;
}, 1, "", true));
if (!SEqN(GetC(o_186, "foam", ref _ic219[43]), 0D)) {
Call(rep_18, V.Undef, ((V)(Max(3D, (n_190 + 2D)))), Fn((V _arrowThis242, int _argc235, V i_241, V _a238, V _a239, V _a240, V[] _rest236) => {
Tup B1_243 = default;
double d_244 = 0;
B1_243 = CallT(lerpA_50, V.Undef, b_189, ((V)((ToNum(i_241) / Max(1D, (n_190 + 1D))))));
d_244 = (0.8 + ((ToNum(i_241) % 3D) * 0.2));
s_191.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, B1_243.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, B1_243.Get(1))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((2.6 * ToNum(k_182)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.2 * ToNum(k_182)))))), "\" fill=\"#ffffff\" opacity=\"0.8\">", ToStr(Call(an_26, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_17, V.Undef, ((V)((1.6 * ToNum(k_182)))))).S(";").V(Call(f1_17, V.Undef, ((V)((3.2 * ToNum(k_182)))))).S(";").V(Call(f1_17, V.Undef, ((V)((1.6 * ToNum(k_182)))))).End())), ((V)(d_244)), ((V)(((-ToNum(i_241)) * 0.3))))), ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.9;0.5;0.9")), ((V)(d_244)), ((V)(((-ToNum(i_241)) * 0.3))))), "</ellipse>"));
return default;
}, 1, "", true));
}
if (!SEqN(GetC(o_186, "mist", ref _ic219[44]), 0D)) {
Tup M_245 = default;
M_245 = CallT(lerpA_50, V.Undef, b_189, ((V)(0.5)));
s_191.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, M_245.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(M_245.Get(1)) - (3D * ToNum(k_182))))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum((GetC(o_186, "mw", ref _ic219[45]) is var _t246 && Truthy(_t246) ? _t246 : ((V)(14D)))) * ToNum(k_182)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((5D * ToNum(k_182)))))), "\" fill=\"#ffffff\" filter=\"url(#w7m)\" opacity=\"0.5\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.35;0.65;0.35")), ((V)(2.6)))), "</ellipse>"));
}
return ((V)(s_191.Str));
return default;
}, 6, "fall", false);
tongue_74 = Fn((V _self247, int _argc248, V R_254, V h_255, V w_256, V d_257, V[] _rest249) => {
MC[] _mc268 = _mc;
V V_259 = default;
V Ly_260 = default;
V b_258 = default;
if (_self247.IsNullish) _self247 = GlobalV;
b_258 = (_argc248 > 4 ? _rest249[0] : V.Undef);
V_259 = Call(rep_18, V.Undef, ((V)(4D)), FnTup((V _arrowThis267, int _argc261, V _a263, V _a264, V _a265, V _a266, V[] _rest262) => {
return new Tup(((V)((((ToNum(Call(R_254, V.Undef)) - 0.5) * ToNum(w_256)) * 2.4))), ((V)((ToNum(h_255) * (0.74 + (ToNum(Call(R_254, V.Undef)) * 0.38))))));
}, 0, "", true));
PushC(V_259, ref _mc268[13], GetI(V_259, 0));
Ly_260 = Fn((V _arrowThis278, int _argc269, V sc_275, V f_276, V dy_277, V _a274, V[] _rest270) => {
MC[] _mc287 = _mc;
return ((V)(string.Concat("<path d=\"", ToStr(Call(FLP_73, V.Undef, ((V)((ToNum(GetI(GetI(V_259, 0), 0)) * ToNum(sc_275)))), ((V)((ToNum(GetI(GetI(V_259, 0), 1)) * ToNum(sc_275)))), ((V)((ToNum(w_256) * ToNum(sc_275)))))), "\" fill=\"", ToStr(f_276), "\"", (Truthy(dy_277) ? string.Concat(" transform=\"translate(0 ", ToStr(dy_277), ")\"") : ""), ">", ToStr(Call(anV_41, V.Undef, ((V)("d")), InvokeC(V_259, "map", ref _mc287[14], Fn((V _arrowThis286, int _argc279, V v_285, V _a282, V _a283, V _a284, V[] _rest280) => {
return Call(FLP_73, V.Undef, ((V)((ToNum(GetI(v_285, 0)) * ToNum(sc_275)))), ((V)((ToNum(GetI(v_285, 1)) * ToNum(sc_275)))), ((V)((ToNum(w_256) * ToNum(sc_275)))));
}, 1, "", true)), d_257, b_258)), "</path>")));
}, 3, "", true);
return Add(Add(Call(Ly_260, V.Undef, ((V)(1D)), ((V)("url(#f7o)"))), Call(Ly_260, V.Undef, ((V)(0.66)), ((V)("url(#f7m)")), Call(f1_17, V.Undef, ((V)((ToNum(w_256) * 0.1)))))), Call(Ly_260, V.Undef, ((V)(0.36)), ((V)("url(#f7c)")), Call(f1_17, V.Undef, ((V)((ToNum(w_256) * 0.2))))));
return default;
}, 5, "tongue", false);
flames_76 = Fn((V _self288, int _argc289, V q_295, V u_296, V o_297, V _a294, V[] _rest290) => {
MC[] _mc331 = _mc;
IC[] _ic306 = _ic;
V R_298 = default;
V n_299 = default;
V spr_300 = default;
V h_301 = default;
V w_302 = default;
JsStrBuf s_303 = null;
V T_304 = default;
if (_self288.IsNullish) _self288 = GlobalV;
o_297 = (o_297 is var _t305 && Truthy(_t305) ? _t305 : NewObj(0).V);
R_298 = Call(rng_19, V.Undef, (GetC(o_297, "seed", ref _ic306[46]) is var _t307 && Truthy(_t307) ? _t307 : ((V)("f"))));
n_299 = (GetC(o_297, "n", ref _ic306[47]) is var _t308 && Truthy(_t308) ? _t308 : ((V)(5D)));
spr_300 = (GetC(o_297, "sp", ref _ic306[49]).IsNullish ? ((V)(9D)) : GetC(o_297, "sp", ref _ic306[48]));
h_301 = (GetC(o_297, "h", ref _ic306[50]) is var _t309 && Truthy(_t309) ? _t309 : ((V)(16D)));
w_302 = (GetC(o_297, "w", ref _ic306[51]) is var _t310 && Truthy(_t310) ? _t310 : ((V)(3.6)));
s_303 = new JsStrBuf("");
if (!(Truthy(GetC(o_297, "noGlow", ref _ic306[52])))) {
s_303.S(string.Concat("<ellipse cx=\"0\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(h_301)) * 0.35))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(spr_300) * 1.2) + 9D))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(h_301) * 0.85))))), "\" fill=\"url(#f7g)\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.7;1;0.78;0.95;0.7")), ((V)(1.3)))), "</ellipse>"));
}
T_304 = InvokeC(Call(rep_18, V.Undef, n_299, Fn((V _arrowThis328, int _argc321, V i_327, V _a324, V _a325, V _a326, V[] _rest322) => {
double x_329 = 0;
double c_330 = 0;
x_329 = (SEqN(n_299, 1D) ? 0D : ((((ToNum(i_327) / (ToNum(n_299) - 1D)) - 0.5) * ToNum(spr_300)) * 2D));
c_330 = (1D - (System.Math.Abs(x_329) / ((ToNum(spr_300) * 1.5) + 0.000001)));
return Lit(ref _sh[1], _ln[1], ((V)((x_329 + ((ToNum(Call(R_298, V.Undef)) - 0.5) * 2D)))), ((V)(((ToNum(h_301) * (0.45 + (0.55 * c_330))) * (0.85 + (ToNum(Call(R_298, V.Undef)) * 0.3))))), ((V)((ToNum(w_302) * (0.72 + (0.38 * c_330))))));
return default;
}, 1, "", true)), "sort", ref _mc331[15], Fn((V _arrowThis319, int _argc311, V a_317, V b_318, V _a315, V _a316, V[] _rest312) => {
IC[] _ic320 = _ic;
return ((V)((ToNum(GetC(a_317, "hh", ref _ic320[53])) - ToNum(GetC(b_318, "hh", ref _ic320[54])))));
}, 2, "", true));
InvokeC(T_304, "forEach", ref _mc331[16], Fn((V _arrowThis339, int _argc332, V t_338, V _a335, V _a336, V _a337, V[] _rest333) => {
IC[] _ic340 = _ic;
return ((V)(s_303.S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_17, V.Undef, GetC(t_338, "x", ref _ic340[55]))), " 0)\">", ToStr(Call(tongue_74, V.Undef, R_298, GetC(t_338, "hh", ref _ic340[56]), GetC(t_338, "ww", ref _ic340[57]), ((V)((0.5 + (ToNum(Call(R_298, V.Undef)) * 0.4)))), ((V)((-ToNum(Call(R_298, V.Undef))))))), "</g>")).Str));
}, 1, "", true));
if (!SEqN(GetC(o_297, "emb", ref _ic306[58]), 0D)) {
s_303.V(Call(embers_75, V.Undef, R_298, (GetC(o_297, "emb", ref _ic306[59]) is var _t341 && Truthy(_t341) ? _t341 : ((V)(4D))), Add(spr_300, ((V)(4D))), h_301));
}
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, q_295)), ") scale(", ToStr(Call(n4_20, V.Undef, u_296)), ")\">", s_303.Str, "</g>")));
return default;
}, 3, "flames", false);
smoke_77 = Fn((V _self342, int _argc343, V q_349, V u_350, V o_351, V _a348, V[] _rest344) => {
MC[] _mc382 = _mc;
IC[] _ic359 = _ic;
V R_352 = default;
V n_353 = default;
V H_354 = default;
V col_355 = default;
V op_356 = default;
V d_357 = default;
if (_self342.IsNullish) _self342 = GlobalV;
o_351 = (o_351 is var _t358 && Truthy(_t358) ? _t358 : NewObj(0).V);
R_352 = Call(rng_19, V.Undef, (GetC(o_351, "seed", ref _ic359[60]) is var _t360 && Truthy(_t360) ? _t360 : ((V)("s"))));
n_353 = (GetC(o_351, "n", ref _ic359[61]) is var _t361 && Truthy(_t361) ? _t361 : ((V)(5D)));
H_354 = (GetC(o_351, "H", ref _ic359[62]) is var _t362 && Truthy(_t362) ? _t362 : ((V)(50D)));
col_355 = (GetC(o_351, "col", ref _ic359[63]) is var _t363 && Truthy(_t363) ? _t363 : ((V)("#8a8784")));
op_356 = (GetC(o_351, "op", ref _ic359[64]) is var _t364 && Truthy(_t364) ? _t364 : ((V)(0.35)));
d_357 = (GetC(o_351, "d", ref _ic359[65]) is var _t365 && Truthy(_t365) ? _t365 : ((V)(4.5)));
return ((V)(JsStrBuf.Begin().S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, q_349)), ") scale(", ToStr(Call(n4_20, V.Undef, u_350)), ")\" filter=\"url(#f7s)\">")).V(InvokeC(Call(rep_18, V.Undef, n_353, Fn((V _arrowThis373, int _argc366, V i_372, V _a369, V _a370, V _a371, V[] _rest367) => {
IC[] _ic376 = _ic;
V b_374 = default;
double dx_375 = 0;
b_374 = Add(((V)((((-ToNum(i_372)) * ToNum(d_357)) / ToNum(n_353)))), (GetC(o_351, "b", ref _ic376[66]) is var _t377 && Truthy(_t377) ? _t377 : ((V)(0D))));
dx_375 = ((ToNum(Call(R_352, V.Undef)) - 0.3) * ToNum((GetC(o_351, "drift", ref _ic376[67]) is var _t378 && Truthy(_t378) ? _t378 : ((V)(14D)))));
return ((V)(string.Concat("<circle cx=\"0\" cy=\"0\" r=\"3\" fill=\"", ToStr(col_355), "\" opacity=\"0\"><animate attributeName=\"cx\" values=\"0;", ToStr(Call(f1_17, V.Undef, ((V)((dx_375 * 0.4))))), ";", ToStr(Call(f1_17, V.Undef, ((V)(dx_375)))), "\" dur=\"", ToStr(d_357), "s\"", ToStr(Call(B_39, V.Undef, b_374)), " repeatCount=\"indefinite\"/><animate attributeName=\"cy\" values=\"0;", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(H_354)) * 0.5))))), ";", ToStr(Call(f1_17, V.Undef, ((V)((-ToNum(H_354)))))), "\" dur=\"", ToStr(d_357), "s\"", ToStr(Call(B_39, V.Undef, b_374)), " repeatCount=\"indefinite\"/><animate attributeName=\"r\" values=\"", ToStr(Call(f1_17, V.Undef, (GetC(o_351, "r0", ref _ic376[68]) is var _t379 && Truthy(_t379) ? _t379 : ((V)(2.5))))), ";", ToStr(Call(f1_17, V.Undef, ((V)((ToNum((GetC(o_351, "r1", ref _ic376[69]) is var _t380 && Truthy(_t380) ? _t380 : ((V)(9D)))) * 0.7))))), ";", ToStr(Call(f1_17, V.Undef, (GetC(o_351, "r1", ref _ic376[70]) is var _t381 && Truthy(_t381) ? _t381 : ((V)(9D))))), "\" dur=\"", ToStr(d_357), "s\"", ToStr(Call(B_39, V.Undef, b_374)), " repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;", ToStr(op_356), ";", ToStr(Call(n4_20, V.Undef, ((V)((ToNum(op_356) * 0.55))))), ";0\" dur=\"", ToStr(d_357), "s\"", ToStr(Call(B_39, V.Undef, b_374)), " repeatCount=\"indefinite\"/></circle>")));
return default;
}, 1, "", true)), "join", ref _mc382[17], ((V)("")))).S("</g>").End()));
return default;
}, 3, "smoke", false);
RD_8 = GetC(GV("window", ref _ic383[71]), "RenoDraw", ref _ic383[72]);
X_9 = GetC(GV("window", ref _ic383[73]), "House3D", ref _ic383[74]);
if (!(Truthy(((((RD_8 is var _t384 && !Truthy(_t384) ? _t384 : GetC(RD_8, "PLUS6", ref _ic383[75])) is var _t385 && !Truthy(_t385) ? _t385 : GetC(RD_8, "H3", ref _ic383[76])) is var _t386 && !Truthy(_t386) ? _t386 : X_9) is var _t387 && !Truthy(_t387) ? _t387 : GetC(X_9, "K", ref _ic383[77]))))) {
Call(GV("setTimeout", ref _ic383[78]), V.Undef, boot_388.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS7", ref _ic383[79]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic383[80]);
{ V _t389 = K_10;
if (_t389.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t389));
{ V _t390 = Get(_t389, "solid");
solid_11 = _t390; }
{ V _t391 = Get(_t389, "box");
box_12 = _t391; }
{ V _t392 = Get(_t389, "cyl");
cyl_13 = _t392; }
{ V _t393 = Get(_t389, "ball");
ball_14 = _t393; }
{ V _t394 = Get(_t389, "arcW");
arcW_15 = _t394; }
{ V _t395 = Get(_t389, "prismZ");
prismZ_16 = _t395; }
{ V _t396 = Get(_t389, "f1");
f1_17 = _t396; } }
{ V _t397 = GetC(RD_8, "H3", ref _ic383[81]);
if (_t397.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t397));
{ V _t398 = Get(_t397, "rep");
rep_18 = _t398; }
{ V _t399 = Get(_t397, "rng");
rng_19 = _t399; }
{ V _t400 = Get(_t397, "n4");
n4_20 = _t400; }
{ V _t401 = Get(_t397, "P2");
P2_21 = _t401; }
{ V _t402 = Get(_t397, "mtx");
mtx_22 = _t402; }
{ V _t403 = Get(_t397, "plane");
plane_23 = _t403; }
{ V _t404 = Get(_t397, "planeX");
planeX_24 = _t404; }
{ V _t405 = Get(_t397, "planeH");
planeH_25 = _t405; }
{ V _t406 = Get(_t397, "an");
an_26 = _t406; }
{ V _t407 = Get(_t397, "BLUR");
BLUR_27 = _t407; }
{ V _t408 = Get(_t397, "bbOf");
bbOf_28 = _t408; }
{ V _t409 = Get(_t397, "mt");
mt_29 = _t409; }
{ V _t410 = Get(_t397, "wd");
wd_30 = _t410; }
{ V _t411 = Get(_t397, "cer");
cer_31 = _t411; }
{ V _t412 = Get(_t397, "pt");
pt_32 = _t412; } }
N_33 = GetC(RD_8, "N", ref _ic383[82]);
PI_34 = System.Math.PI;
GOLD_35 = ((V)("#e2b14a"));
CH_36 = ((V)("#d5dde2"));
MARB_37 = ((V)("#f3efe8"));
isPlay_38 = Fn((V _arrowThis420, int _argc413, V S_419, V _a416, V _a417, V _a418, V[] _rest414) => {
MC[] _mc423 = _mc;
IC[] _ic421 = _ic;
return InvokeC(NewRegExp(RX0, "play", ""), "test", ref _mc423[18], (GetC(S_419, "st", ref _ic421[83]) is var _t422 && Truthy(_t422) ? _t422 : ((V)(""))));
}, 1, "", true);
B_39 = Fn((V _arrowThis431, int _argc424, V b_430, V _a427, V _a428, V _a429, V[] _rest425) => {
return ((V)((Truthy(b_430) ? JsStrBuf.Begin().S(" begin=\"").V(Call(n4_20, V.Undef, b_430)).S("s\"").End() : "")));
}, 1, "", true);
kts_40 = Fn((V _arrowThis439, int _argc432, V n_438, V _a435, V _a436, V _a437, V[] _rest433) => {
MC[] _mc448 = _mc;
return InvokeC(Call(rep_18, V.Undef, Add(n_438, ((V)(1D))), Fn((V _arrowThis447, int _argc440, V i_446, V _a443, V _a444, V _a445, V[] _rest441) => {
return Call(n4_20, V.Undef, ((V)((ToNum(i_446) / ToNum(n_438)))));
}, 1, "", true)), "join", ref _mc448[19], ((V)(";")));
}, 1, "", true);
anV_41 = Fn((V _arrowThis459, int _argc449, V a_455, V vals_456, V d_457, V b_458, V[] _rest450) => {
MC[] _mc460 = _mc;
return ((V)(string.Concat("<animate attributeName=\"", ToStr(a_455), "\" values=\"", ToStr(InvokeC(vals_456, "join", ref _mc460[20], ((V)(";")))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, d_457)), "s\" calcMode=\"spline\" keyTimes=\"", ToStr(Call(kts_40, V.Undef, ((V)((ToNum(GetLen(vals_456)) - 1D))))), "\" keySplines=\"", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)((ToNum(GetLen(vals_456)) - 1D))), Fn((V _arrowThis467, int _argc461, V _a463, V _a464, V _a465, V _a466, V[] _rest462) => {
return ((V)("0.45 0 0.55 1"));
}, 0, "", true)), "join", ref _mc460[21], ((V)(";")))), "\"", ToStr(Call(B_39, V.Undef, b_458)), " repeatCount=\"indefinite\"/>")));
}, 4, "", true);
atV_42 = Fn((V _arrowThis478, int _argc468, V type_474, V vals_475, V d_476, V b_477, V[] _rest469) => {
MC[] _mc479 = _mc;
return ((V)(string.Concat("<animateTransform attributeName=\"transform\" type=\"", ToStr(type_474), "\" values=\"", ToStr(InvokeC(vals_475, "join", ref _mc479[22], ((V)(";")))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, d_476)), "s\" calcMode=\"spline\" keyTimes=\"", ToStr(Call(kts_40, V.Undef, ((V)((ToNum(GetLen(vals_475)) - 1D))))), "\" keySplines=\"", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)((ToNum(GetLen(vals_475)) - 1D))), Fn((V _arrowThis486, int _argc480, V _a482, V _a483, V _a484, V _a485, V[] _rest481) => {
return ((V)("0.45 0 0.55 1"));
}, 0, "", true)), "join", ref _mc479[23], ((V)(";")))), "\"", ToStr(Call(B_39, V.Undef, b_477)), " repeatCount=\"indefinite\"/>")));
}, 4, "", true);
once_43 = Fn((V _arrowThis498, int _argc487, V a_493, V vals_494, V kt_495, V d_496, V[] _rest488) => {
V b_497 = default;
b_497 = (_argc487 > 4 ? _rest488[0] : V.Undef);
return ((V)(string.Concat("<animate attributeName=\"", ToStr(a_493), "\" values=\"", ToStr(vals_494), "\" keyTimes=\"", ToStr(kt_495), "\" dur=\"", ToStr(d_496), "s\"", ToStr(Call(B_39, V.Undef, b_497)), " fill=\"freeze\"/>")));
}, 5, "", true);
onceT_44 = Fn((V _arrowThis510, int _argc499, V type_505, V vals_506, V kt_507, V d_508, V[] _rest500) => {
V b_509 = default;
b_509 = (_argc499 > 4 ? _rest500[0] : V.Undef);
return ((V)(string.Concat("<animateTransform attributeName=\"transform\" type=\"", ToStr(type_505), "\" values=\"", ToStr(vals_506), "\" keyTimes=\"", ToStr(kt_507), "\" dur=\"", ToStr(d_508), "s\"", ToStr(Call(B_39, V.Undef, b_509)), " fill=\"freeze\"/>")));
}, 5, "", true);
st_45 = Fn((V _arrowThis518, int _argc511, V s_517, V _a514, V _a515, V _a516, V[] _rest512) => {
MC[] _mc527 = _mc;
return InvokeC(InvokeC(s_517, "map", ref _mc527[24], Fn((V _arrowThis526, int _argc519, V q_525, V _a522, V _a523, V _a524, V[] _rest520) => {
return ((V)(string.Concat("<stop offset=\"", ToStr(GetI(q_525, 0)), "\" stop-color=\"", ToStr(GetI(q_525, 1)), "\"", (!GetI(q_525, 2).IsNullish ? string.Concat(" stop-opacity=\"", ToStr(GetI(q_525, 2)), "\"") : ""), "/>")));
}, 1, "", true)), "join", ref _mc527[25], ((V)("")));
}, 1, "", true);
G_46 = Fn((V _arrowThis537, int _argc528, V id_534, V s_535, V a_536, V _a533, V[] _rest529) => {
return ((V)(string.Concat("<radialGradient id=\"", ToStr(id_534), "\" ", ToStr((a_536 is var _t538 && Truthy(_t538) ? _t538 : ((V)("cx=\"38%\" cy=\"34%\" r=\"70%\"")))), ">", ToStr(Call(st_45, V.Undef, s_535)), "</radialGradient>")));
}, 3, "", true);
L_47 = Fn((V _arrowThis548, int _argc539, V id_545, V s_546, V a_547, V _a544, V[] _rest540) => {
return ((V)(string.Concat("<linearGradient id=\"", ToStr(id_545), "\" ", ToStr((a_547 is var _t549 && Truthy(_t549) ? _t549 : ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"")))), ">", ToStr(Call(st_45, V.Undef, s_546)), "</linearGradient>")));
}, 3, "", true);
lerp_48 = Fn((V _arrowThis556, int _argc550, V a_169, V b_170, V t_171, V _a555, V[] _rest551) => {
return Add(a_169, ((V)(((ToNum(b_170) - ToNum(a_169)) * ToNum(t_171)))));
}, 3, "", true);
shade7_49 = Fn((V _arrowThis564, int _argc557, V c_563, V _a560, V _a561, V _a562, V[] _rest558) => {
MC[] _mc565 = _mc;
IC[] _ic566 = _ic;
return (Truthy(GetC(K_10, "shade", ref _ic566[84])) ? InvokeC(K_10, "shade", ref _mc565[26], c_563, ((V)(0.92))) : c_563);
}, 1, "", true);
lerpA_50 = Fn((V _arrowThis575, int _argc567, V arr_573, V t_574, V _a571, V _a572, V[] _rest568) => {
MC[] _mc588 = _mc;
double f_576 = 0;
double i_577 = 0;
double u_578 = 0;
f_576 = (ToNum(t_574) * (ToNum(GetLen(arr_573)) - 1D));
i_577 = Min((ToNum(GetLen(arr_573)) - 2D), Max(0D, System.Math.Floor(f_576)));
u_578 = (f_576 - i_577);
return InvokeC(GetIdx(arr_573, i_577), "map", ref _mc588[27], Fn((V _arrowThis587, int _argc579, V v_585, V j_586, V _a583, V _a584, V[] _rest580) => {
return Add(v_585, ((V)(((ToNum(GetK(GetIdx(arr_573, (i_577 + 1D)), j_586)) - ToNum(v_585)) * u_578))));
}, 2, "", true));
return default;
}, 2, "", true);
ellPts_51 = Fn((V _arrowThis602, int _argc589, V cx_595, V cz_596, V rx_597, V rz_598, V[] _rest590) => {
V full_603 = default;
V n_599 = default;
V a0_600 = default;
V a1_601 = default;
n_599 = (_argc589 > 4 ? _rest590[0] : V.Undef);
a0_600 = (_argc589 > 5 ? _rest590[1] : V.Undef);
a1_601 = (_argc589 > 6 ? _rest590[2] : V.Undef);
full_603 = (a1_601.IsNullish ? V.True : V.False);
a0_600 = (a0_600 is var _t604 && Truthy(_t604) ? _t604 : ((V)(0D)));
if (Truthy(full_603)) {
a1_601 = Add(a0_600, ((V)((2D * PI_34))));
}
return Call(rep_18, V.Undef, (Truthy(full_603) ? n_599 : Add(n_599, ((V)(1D)))), FnTup((V _arrowThis612, int _argc605, V i_611, V _a608, V _a609, V _a610, V[] _rest606) => {
V t_613 = default;
t_613 = Add(a0_600, ((V)((((ToNum(a1_601) - ToNum(a0_600)) * ToNum(i_611)) / ToNum(n_599)))));
return new Tup(Add(cx_595, ((V)((ToNum(rx_597) * FdLibm.Cos(ToNum(t_613)))))), Add(cz_596, ((V)((ToNum(rz_598) * FdLibm.Sin(ToNum(t_613)))))));
return default;
}, 1, "", true));
return default;
}, 7, "", true);
rrPts_52 = Fn((V _arrowThis625, int _argc614, V cx_620, V cz_621, V hx_622, V hz_623, V[] _rest615) => {
MC[] _mc645 = _mc;
V o_626 = default;
V r_624 = default;
r_624 = (_argc614 > 4 ? _rest615[0] : V.Undef);
r_624 = ((V)(Min(ToNum(r_624), ToNum(hx_622), ToNum(hz_623))));
o_626 = Arr();
InvokeC(Arr(Arr(((V)(1D)), ((V)(1D)), ((V)(0D))), Arr(((V)((-1D))), ((V)(1D)), ((V)(0.5))), Arr(((V)((-1D))), ((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)((-1D))), ((V)(1.5)))), "forEach", ref _mc645[29], Fn((V _arrowThis640, int _argc627, V _a629, V _a630, V _a631, V _a632, V[] _rest628) => {
MC[] _mc644 = _mc;
V sx_635 = default;
V sz_637 = default;
V a0_639 = default;
{ V _t633 = ListOf(_a629);
{ V _t634 = GetIdx(_t633, 0D);
sx_635 = _t634; }
{ V _t636 = GetIdx(_t633, 1D);
sz_637 = _t636; }
{ V _t638 = GetIdx(_t633, 2D);
a0_639 = _t638; }
}
{
double i_641 = 0;
i_641 = 0D;
while (true) {
if (!((i_641 <= 5D))) break;
double a_643 = 0;
a_643 = (ToNum(Add(a0_639, ((V)((i_641 / 10D))))) * PI_34);
PushC(o_626, ref _mc644[28], Arr(Add(Add(cx_620, ((V)((ToNum(sx_635) * (ToNum(hx_622) - ToNum(r_624)))))), ((V)((ToNum(r_624) * FdLibm.Cos(a_643))))), Add(Add(cz_621, ((V)((ToNum(sz_637) * (ToNum(hz_623) - ToNum(r_624)))))), ((V)((ToNum(r_624) * FdLibm.Sin(a_643)))))));
i_641++;
}
}
return default;
}, 1, "", true));
return o_626;
return default;
}, 5, "", true);
shPts_53 = Fn((V _arrowThis653, int _argc646, V s_652, V _a649, V _a650, V _a651, V[] _rest647) => {
IC[] _ic654 = _ic;
return (GetC(s_652, "pts", ref _ic654[85]) is var _t659 && Truthy(_t659) ? _t659 : (Truthy(GetC(s_652, "hx", ref _ic654[98])) ? Call(rrPts_52, V.Undef, (GetC(s_652, "cx", ref _ic654[86]) is var _t655 && Truthy(_t655) ? _t655 : ((V)(0D))), (GetC(s_652, "cz", ref _ic654[87]) is var _t656 && Truthy(_t656) ? _t656 : ((V)(0D))), GetC(s_652, "hx", ref _ic654[88]), GetC(s_652, "hz", ref _ic654[89]), (GetC(s_652, "r", ref _ic654[91]).IsNullish ? ((V)(3D)) : GetC(s_652, "r", ref _ic654[90]))) : Call(ellPts_51, V.Undef, (GetC(s_652, "cx", ref _ic654[92]) is var _t657 && Truthy(_t657) ? _t657 : ((V)(0D))), (GetC(s_652, "cz", ref _ic654[93]) is var _t658 && Truthy(_t658) ? _t658 : ((V)(0D))), GetC(s_652, "rx", ref _ic654[94]), (GetC(s_652, "rz", ref _ic654[97]).IsNullish ? GetC(s_652, "rx", ref _ic654[95]) : GetC(s_652, "rz", ref _ic654[96])), ((V)(60D)))));
}, 1, "", true);
lp_54 = Fn((V _arrowThis667, int _argc660, V pts_666, V _a663, V _a664, V _a665, V[] _rest661) => {
MC[] _mc676 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_666, "map", ref _mc676[30], Fn((V _arrowThis675, int _argc668, V q_674, V _a671, V _a672, V _a673, V[] _rest669) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_17, V.Undef, GetI(q_674, 0))).S(" ").V(Call(f1_17, V.Undef, GetI(q_674, 1))).End()));
}, 1, "", true)), "join", ref _mc676[31], ((V)("L")))).S("Z").End()));
}, 1, "", true);
sp_55 = Fn((V _arrowThis686, int _argc677, V p_683, V pts_684, V y_685, V _a682, V[] _rest678) => {
MC[] _mc695 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_684, "map", ref _mc695[32], Fn((V _arrowThis694, int _argc687, V q_693, V _a690, V _a691, V _a692, V[] _rest688) => {
return Call(P2_21, V.Undef, Call(p_683, V.Undef, GetI(q_693, 0), y_685, GetI(q_693, 1)));
}, 1, "", true)), "join", ref _mc695[33], ((V)("L")))).S("Z").End()));
}, 3, "", true);
quad_56 = Fn((V _arrowThis707, int _argc696, V p_702, V a_703, V b_704, V c_705, V[] _rest697) => {
MC[] _mc716 = _mc;
V d_706 = default;
d_706 = (_argc696 > 4 ? _rest697[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_703, b_704, c_705, d_706), "map", ref _mc716[34], Fn((V _arrowThis715, int _argc708, V q_714, V _a711, V _a712, V _a713, V[] _rest709) => {
return Call(P2_21, V.Undef, CallSpread1(p_702, V.Undef, q_714));
}, 1, "", true)), "join", ref _mc716[35], ((V)("L")))).S("Z").End()));
}, 5, "", true);
planeT_57 = Fn((V _arrowThis729, int _argc717, V p_723, V cx_724, V cz_725, V R_726, V[] _rest718) => {
double s_730 = 0;
double c_731 = 0;
V o_732 = default;
V th_727 = default;
V y_728 = default;
th_727 = (_argc717 > 4 ? _rest718[0] : V.Undef);
y_728 = (_argc717 > 5 ? _rest718[1] : V.Undef);
s_730 = FdLibm.Sin(ToNum(th_727));
c_731 = FdLibm.Cos(ToNum(th_727));
o_732 = Arr(Add(cx_724, ((V)((ToNum(R_726) * s_730)))), y_728, Add(cz_725, ((V)((ToNum(R_726) * c_731)))));
return Call(mtx_22, V.Undef, CallSpread1(p_723, V.Undef, o_732), Call(p_723, V.Undef, Add(GetI(o_732, 0), ((V)(c_731))), y_728, ((V)((ToNum(GetI(o_732, 2)) - s_730)))), Call(p_723, V.Undef, GetI(o_732, 0), ((V)((ToNum(y_728) - 1D))), GetI(o_732, 2)));
return default;
}, 6, "", true);
facing_58 = Fn((V _arrowThis740, int _argc733, V th_739, V _a736, V _a737, V _a738, V[] _rest734) => {
return ((V)(FdLibm.Cos((ToNum(th_739) - (PI_34 / 6D)))));
}, 1, "", true);
aboveFront_59 = Fn((V _arrowThis752, int _argc741, V p_747, V r_748, V y_749, V cx_750, V[] _rest742) => {
MC[] _mc764 = _mc;
V a_753 = default;
V cz_751 = default;
cz_751 = (_argc741 > 4 ? _rest742[0] : V.Undef);
a_753 = InvokeC(Call(ellPts_51, V.Undef, (cx_750 is var _t762 && Truthy(_t762) ? _t762 : ((V)(0D))), (cz_751 is var _t763 && Truthy(_t763) ? _t763 : ((V)(0D))), r_748, r_748, ((V)(24D)), ((V)(((-PI_34) / 6D))), ((V)(((5D * PI_34) / 6D)))), "map", ref _mc764[36], Fn((V _arrowThis761, int _argc754, V q_760, V _a757, V _a758, V _a759, V[] _rest755) => {
return Call(p_747, V.Undef, GetI(q_760, 0), y_749, GetI(q_760, 1));
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(a_753, "map", ref _mc764[37], P2_21), "join", ref _mc764[38], ((V)("L")))).S(string.Concat("L", ToStr(Call(f1_17, V.Undef, GetI(GetIdx(a_753, (ToNum(GetLen(a_753)) - 1D)), 0))), " -999L", ToStr(Call(f1_17, V.Undef, GetI(GetI(a_753, 0), 0))), " -999Z")).End()));
return default;
}, 5, "", true);
tube_60 = Fn((V _arrowThis777, int _argc765, V pts_771, V w_772, V k_773, V c_774, V[] _rest766) => {
MC[] _mc779 = _mc;
V d_778 = default;
V hl_775 = default;
V ol_776 = default;
hl_775 = (_argc765 > 4 ? _rest766[0] : V.Undef);
ol_776 = (_argc765 > 5 ? _rest766[1] : V.Undef);
d_778 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_771, "map", ref _mc779[39], P2_21), "join", ref _mc779[40], ((V)("L")))).End()));
return ((V)(string.Concat("<path d=\"", ToStr(d_778), "\" fill=\"none\" stroke=\"", ToStr((ol_776 is var _t780 && Truthy(_t780) ? _t780 : ((V)("#141418")))), "\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(Add(w_772, ((V)(0.7)))) * ToNum(k_773)))))), "\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"", ToStr(d_778), "\" fill=\"none\" stroke=\"", ToStr(c_774), "\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(w_772) * ToNum(k_773)))))), "\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"", ToStr(d_778), "\" fill=\"none\" stroke=\"", ToStr((hl_775 is var _t781 && Truthy(_t781) ? _t781 : ((V)("#ffffff")))), "\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(w_772) * 0.3) * ToNum(k_773)))))), "\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.5\" transform=\"translate(", ToStr(Call(f1_17, V.Undef, ((V)((((-0.22) * ToNum(w_772)) * ToNum(k_773)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((((-0.22) * ToNum(w_772)) * ToNum(k_773)))))), ")\"/>")));
return default;
}, 6, "", true);
curve_61 = Fn((V _arrowThis792, int _argc782, V a_788, V b_789, V c_790, V n_791, V[] _rest783) => {
return Call(rep_18, V.Undef, Add(n_791, ((V)(1D))), Fn((V _arrowThis800, int _argc793, V i_799, V _a796, V _a797, V _a798, V[] _rest794) => {
MC[] _mc812 = _mc;
double t_801 = 0;
double u_802 = 0;
t_801 = (ToNum(i_799) / ToNum(n_791));
u_802 = (1D - t_801);
return InvokeC(a_788, "map", ref _mc812[41], Fn((V _arrowThis811, int _argc803, V v_809, V j_810, V _a807, V _a808, V[] _rest804) => {
return ((V)(((((u_802 * u_802) * ToNum(v_809)) + (((2D * u_802) * t_801) * ToNum(GetK(b_789, j_810)))) + ((t_801 * t_801) * ToNum(GetK(c_790, j_810))))));
}, 2, "", true));
return default;
}, 1, "", true));
}, 4, "", true);
UID_62 = 0D;
WP_63 = Lit(ref _sh[2], _ln[2], Arr(((V)("#147aa6")), ((V)("#2ab0d6")), ((V)("#93e6f6")), ((V)("#ffffff"))), Arr(((V)("#2a9ed8")), ((V)("#4cc6ee")), ((V)("#aeeefb")), ((V)("#ffffff"))), Arr(((V)("#0e5a72")), ((V)("#1f8ea8")), ((V)("#80d4e4")), ((V)("#eafcff"))), Arr(((V)("#153b37")), ((V)("#2a6a5d")), ((V)("#6aae98")), ((V)("#e6fff4"))), Arr(((V)("#2a8fb4")), ((V)("#57bfdc")), ((V)("#b8eef8")), ((V)("#ffffff"))), Arr(((V)("#0a6886")), ((V)("#1db2cd")), ((V)("#8af0f5")), ((V)("#ffffff"))), Arr(((V)("#05101a")), ((V)("#0f2536")), ((V)("#294b62")), ((V)("#ffc890"))));
C1_64 = ((V)("M0 5.5C3 3.2 6.5 8.4 11 5.2S18.5 2.8 22 5.5M0 16.5C4 13.6 7.4 19.8 12.2 16.8S19 14.4 22 16.5M5.5 0C3.4 3.6 8.2 6.8 5.4 11.4S3 18.6 5.5 22M16.5 0C14 4.4 19.6 7.2 16.8 12S14.6 19 16.5 22"));
C2_65 = ((V)("M0 9C6 5 11 14 17 9S26 6 31 9M0 24C5 20 12 28 18 23S27 21 31 24M9 0C5 6 14 11 9 17S6 26 9 31M24 0C20 5 28 12 23 18S21 27 24 31"));
ripple_66 = Fn((V _arrowThis826, int _argc813, V x_819, V z_820, V R1_821, V d_822, V[] _rest814) => {
MC[] _mc838 = _mc;
V b_823 = default;
V col_824 = default;
V w_825 = default;
b_823 = (_argc813 > 4 ? _rest814[0] : V.Undef);
col_824 = (_argc813 > 5 ? _rest814[1] : V.Undef);
w_825 = (_argc813 > 6 ? _rest814[2] : V.Undef);
return InvokeC(Call(rep_18, V.Undef, ((V)(2D)), Fn((V _arrowThis834, int _argc827, V j_833, V _a830, V _a831, V _a832, V[] _rest828) => {
double bb_835 = 0;
bb_835 = (ToNum(b_823) - ((ToNum(j_833) * ToNum(d_822)) / 2D));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_17, V.Undef, x_819)), "\" cy=\"", ToStr(Call(f1_17, V.Undef, z_820)), "\" r=\"0.4\" fill=\"none\" stroke=\"", ToStr((col_824 is var _t836 && Truthy(_t836) ? _t836 : ((V)("#ffffff")))), "\" stroke-width=\"", ToStr((w_825 is var _t837 && Truthy(_t837) ? _t837 : ((V)(0.7)))), "\"><animate attributeName=\"r\" values=\"0.4;", ToStr(Call(f1_17, V.Undef, R1_821)), "\" dur=\"", ToStr(Call(n4_20, V.Undef, d_822)), "s\"", ToStr(Call(B_39, V.Undef, ((V)(bb_835)))), " repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.85;0\" dur=\"", ToStr(Call(n4_20, V.Undef, d_822)), "s\"", ToStr(Call(B_39, V.Undef, ((V)(bb_835)))), " repeatCount=\"indefinite\"/></circle>")));
return default;
}, 1, "", true)), "join", ref _mc838[42], ((V)("")));
}, 7, "", true);
STAR4_67 = ((V)("M0 -1.7L0.35 -0.35L1.7 0L0.35 0.35L0 1.7L-0.35 0.35L-1.7 0L-0.35 -0.35Z"));
WDEF_69 = Add(Call(L_47, V.Undef, ((V)("w7fall")), Arr(Arr(((V)(0D)), ((V)("#f2fdff")), ((V)(0.95))), Arr(((V)(0.5)), ((V)("#bdeef8")), ((V)(0.7))), Arr(((V)(1D)), ((V)("#8fd8ec")), ((V)(0.55))))), Call(BLUR_27, V.Undef, ((V)("w7m")), ((V)(2.4))));
stream_71 = Fn((V _arrowThis853, int _argc839, V p_845, V k_846, V a_847, V c_848, V[] _rest840) => {
V A_854 = default;
V Cc_855 = default;
V Bb_856 = default;
double len_857 = 0;
V dd_858 = default;
V b_849 = default;
V w_850 = default;
V d_851 = default;
V bg_852 = default;
b_849 = (_argc839 > 4 ? _rest840[0] : V.Undef);
w_850 = (_argc839 > 5 ? _rest840[1] : V.Undef);
d_851 = (_argc839 > 6 ? _rest840[2] : V.Undef);
bg_852 = (_argc839 > 7 ? _rest840[3] : V.Undef);
A_854 = CallSpread1(p_845, V.Undef, a_847);
Cc_855 = CallSpread1(p_845, V.Undef, c_848);
Bb_856 = CallSpread1(p_845, V.Undef, b_849);
len_857 = ((Hypot((ToNum(GetI(Bb_856, 0)) - ToNum(GetI(A_854, 0))), (ToNum(GetI(Bb_856, 1)) - ToNum(GetI(A_854, 1)))) + (Hypot((ToNum(GetI(Cc_855, 0)) - ToNum(GetI(A_854, 0))), (ToNum(GetI(Cc_855, 1)) - ToNum(GetI(A_854, 1)))) * 0.3)) + 1D);
dd_858 = ((V)(string.Concat("M", ToStr(Call(P2_21, V.Undef, A_854)), "Q", ToStr(Call(P2_21, V.Undef, Cc_855)), " ", ToStr(Call(P2_21, V.Undef, Bb_856)))));
return ((V)(string.Concat("<path d=\"", ToStr(dd_858), "\" fill=\"none\" stroke=\"#bfeefa\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(w_850) * ToNum(k_846)))))), "\" stroke-linecap=\"round\" opacity=\"0.6\"/><path d=\"", ToStr(dd_858), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(w_850) * 0.55) * ToNum(k_846)))))), "\" stroke-linecap=\"round\" stroke-dasharray=\"", ToStr(Call(f1_17, V.Undef, ((V)((len_857 * 0.16))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((len_857 * 0.1))))), "\">", ToStr(Call(an_26, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_17, V.Undef, ((V)((len_857 * 0.52))))).End())), Call(n4_20, V.Undef, (d_851 is var _t859 && Truthy(_t859) ? _t859 : ((V)(0.6)))), (bg_852 is var _t860 && Truthy(_t860) ? _t860 : ((V)(0D))))), "</path>")));
return default;
}, 8, "", true);
FDEF_72 = Add(Add(Add(Add(Add(Call(L_47, V.Undef, ((V)("f7o")), Arr(Arr(((V)(0D)), ((V)("#b8241a")), ((V)(0D))), Arr(((V)(0.2)), ((V)("#d8361a")), ((V)(0.9))), Arr(((V)(0.62)), ((V)("#ff6a1c"))), Arr(((V)(1D)), ((V)("#ffa22e"))))), Call(L_47, V.Undef, ((V)("f7m")), Arr(Arr(((V)(0D)), ((V)("#ff7a1c")), ((V)(0.15))), Arr(((V)(0.38)), ((V)("#ffa42a"))), Arr(((V)(1D)), ((V)("#ffe066")))))), Call(L_47, V.Undef, ((V)("f7c")), Arr(Arr(((V)(0D)), ((V)("#fff3b8")), ((V)(0.2))), Arr(((V)(0.5)), ((V)("#fff8d8"))), Arr(((V)(1D)), ((V)("#ffffff")))))), Call(G_46, V.Undef, ((V)("f7g")), Arr(Arr(((V)(0D)), ((V)("#ffb347")), ((V)(0.75))), Arr(((V)(0.5)), ((V)("#ff7a22")), ((V)(0.24))), Arr(((V)(1D)), ((V)("#ff5a1a")), ((V)(0D)))), ((V)("cx=\"50%\" cy=\"50%\" r=\"50%\"")))), Call(BLUR_27, V.Undef, ((V)("f7s")), ((V)(2.4)))), Call(BLUR_27, V.Undef, ((V)("f7b")), ((V)(1.2))));
FLP_73 = Fn((V _arrowThis870, int _argc861, V s_867, V h_868, V w_869, V _a866, V[] _rest862) => {
return ((V)(string.Concat("M", ToStr(Call(f1_17, V.Undef, ((V)((-ToNum(w_869)))))), " 0C", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(w_869)) * 1.15))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(h_868)) * 0.32))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((((-ToNum(w_869)) * 0.2) + (ToNum(s_867) * 0.4)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(h_868)) * 0.58))))), " ", ToStr(Call(f1_17, V.Undef, s_867)), " ", ToStr(Call(f1_17, V.Undef, ((V)((-ToNum(h_868)))))), "C", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(w_869) * 0.3) + (ToNum(s_867) * 0.45)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(h_868)) * 0.6))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(w_869) * 1.15))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(h_868)) * 0.3))))), " ", ToStr(Call(f1_17, V.Undef, w_869)), " 0Q0 ", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(w_869) * 0.9))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((-ToNum(w_869)))))), " 0Z")));
}, 3, "", true);
embers_75 = Fn((V _arrowThis881, int _argc871, V R_877, V n_878, V sp_879, V h_880, V[] _rest872) => {
MC[] _mc893 = _mc;
return InvokeC(Call(rep_18, V.Undef, n_878, Fn((V _arrowThis888, int _argc882, V _a884, V _a885, V _a886, V _a887, V[] _rest883) => {
double x_889 = 0;
double d_890 = 0;
double b_891 = 0;
double dx_892 = 0;
x_889 = (((ToNum(Call(R_877, V.Undef)) - 0.5) * ToNum(sp_879)) * 1.6);
d_890 = (1.5 + (ToNum(Call(R_877, V.Undef)) * 1.5));
b_891 = ((-ToNum(Call(R_877, V.Undef))) * d_890);
dx_892 = ((ToNum(Call(R_877, V.Undef)) - 0.5) * 12D);
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.45 + (ToNum(Call(R_877, V.Undef)) * 0.45)))))), "\" fill=\"#ffd66b\"><animate attributeName=\"cx\" values=\"", ToStr(Call(f1_17, V.Undef, ((V)(x_889)))), ";", ToStr(Call(f1_17, V.Undef, ((V)((x_889 + (dx_892 * 0.5)))))), ";", ToStr(Call(f1_17, V.Undef, ((V)((x_889 + dx_892))))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_890)))), "s\"", ToStr(Call(B_39, V.Undef, ((V)(b_891)))), " repeatCount=\"indefinite\"/><animate attributeName=\"cy\" values=\"", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(h_880)) * 0.5))))), ";", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(h_880)) * 2.4))))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_890)))), "s\"", ToStr(Call(B_39, V.Undef, ((V)(b_891)))), " repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;1;0.8;0\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_890)))), "s\"", ToStr(Call(B_39, V.Undef, ((V)(b_891)))), " repeatCount=\"indefinite\"/></circle>")));
return default;
}, 0, "", true)), "join", ref _mc893[43], ((V)("")));
}, 4, "", true);
glowE_78 = Fn((V _arrowThis909, int _argc894, V p_900, V x_901, V y_902, V z_903, V[] _rest895) => {
Tup q_910 = default;
Tup q2_911 = default;
Tup q3_912 = default;
V rx_904 = default;
V rz_905 = default;
V col_906 = default;
V op_907 = default;
V fl_908 = default;
rx_904 = (_argc894 > 4 ? _rest895[0] : V.Undef);
rz_905 = (_argc894 > 5 ? _rest895[1] : V.Undef);
col_906 = (_argc894 > 6 ? _rest895[2] : V.Undef);
op_907 = (_argc894 > 7 ? _rest895[3] : V.Undef);
fl_908 = (_argc894 > 8 ? _rest895[4] : V.Undef);
q_910 = CallT(p_900, V.Undef, x_901, y_902, z_903);
q2_911 = CallT(p_900, V.Undef, Add(x_901, rx_904), y_902, z_903);
q3_912 = CallT(p_900, V.Undef, x_901, y_902, Add(z_903, rz_905));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, q_910.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, q_910.Get(1))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((Hypot((ToNum(q2_911.Get(0)) - ToNum(q_910.Get(0))), (ToNum(q2_911.Get(1)) - ToNum(q_910.Get(1)))) * 1.2))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)(((System.Math.Abs((ToNum(q3_912.Get(1)) - ToNum(q_910.Get(1)))) * 1.3) + 2D))))), "\" fill=\"", ToStr(col_906), "\" opacity=\"", ToStr(op_907), "\" filter=\"url(#f7s)\">", ToStr((Truthy(fl_908) ? Call(an_26, V.Undef, ((V)("opacity")), ((V)(string.Concat(ToStr(op_907), ";", ToStr(Call(n4_20, V.Undef, ((V)((ToNum(op_907) * 0.6))))), ";", ToStr(op_907), ";", ToStr(Call(n4_20, V.Undef, ((V)((ToNum(op_907) * 0.75))))), ";", ToStr(op_907)))), ((V)(1.6))) : ((V)("")))), "</ellipse>")));
return default;
}, 9, "", true);
DUCK_79 = ((V)(string.Concat("<ellipse cx=\"0\" cy=\"0.8\" rx=\"7\" ry=\"2.1\" fill=\"#ffffff\" opacity=\"0.35\"/><path d=\"M-5.6 -1.6Q-6.4 -4.6 -3.4 -4.4Q0 -3.6 3.6 -4.2Q6 -4.4 5.6 -1.4Q5 0.8 0 0.9Q-5 0.8 -5.6 -1.6Z\" fill=\"#ffd23a\" stroke=\"#c98a10\" stroke-width=\"0.3\"/><path d=\"M-4 -3.6Q-1 -1.8 3 -3\" stroke=\"#e8a81a\" stroke-width=\"0.5\" fill=\"none\"/>", "<path d=\"M-6 -2.6Q-7.8 -4.2 -7 -5.2Q-5.6 -4.4 -5 -3Z\" fill=\"#ffd23a\"/><circle cx=\"2.6\" cy=\"-6.8\" r=\"3\" fill=\"#ffd23a\" stroke=\"#c98a10\" stroke-width=\"0.3\"/><path d=\"M5.2 -7.3Q7.8 -7 7.5 -6Q6.8 -5.3 5.2 -5.8Z\" fill=\"#ff7a1a\"/><circle cx=\"3.5\" cy=\"-7.6\" r=\"0.55\" fill=\"#1d1e22\"/><ellipse cx=\"1.5\" cy=\"-8.2\" rx=\"1.1\" ry=\"0.7\" fill=\"#ffffff\" opacity=\"0.65\"/>")));
BBALL_80 = Fn((V _arrowThis920, int _argc913, V r_919, V _a916, V _a917, V _a918, V[] _rest914) => {
MC[] _mc933 = _mc;
return ((V)(string.Concat("<ellipse cx=\"0\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_919) * 0.85))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_919) * 1.15))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_919) * 0.3))))), "\" fill=\"#ffffff\" opacity=\"0.3\"/><circle r=\"", ToStr(r_919), "\" fill=\"#fbfbf6\"/><g clip-path=\"url(#k7bb)\">", ToStr(InvokeC(InvokeC(Arr(Arr(((V)("#e8343c")), ((V)(0D))), Arr(((V)("#2a86e6")), ((V)(60D))), Arr(((V)("#ffd23a")), ((V)(120D)))), "map", ref _mc933[44], Fn((V _arrowThis932, int _argc921, V _a923, V _a924, V _a925, V _a926, V[] _rest922) => {
V c_929 = default;
V a_931 = default;
{ V _t927 = ListOf(_a923);
{ V _t928 = GetIdx(_t927, 0D);
c_929 = _t928; }
{ V _t930 = GetIdx(_t927, 1D);
a_931 = _t930; }
}
return ((V)(string.Concat("<ellipse rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_919) * 0.36))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_919) * 1.1))))), "\" fill=\"", ToStr(c_929), "\" transform=\"rotate(", ToStr(a_931), ")\"/>")));
}, 1, "", true)), "join", ref _mc933[45], ((V)("")))), "</g><circle r=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_919) * 0.22))))), "\" fill=\"#fbfbf6\"/><circle r=\"", ToStr(r_919), "\" fill=\"url(#k7bs)\"/><ellipse cx=\"", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(r_919)) * 0.35))))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(r_919)) * 0.4))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_919) * 0.3))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_919) * 0.18))))), "\" fill=\"#ffffff\" opacity=\"0.8\"/>")));
}, 1, "", true);
BBDEF_81 = Fn((V _arrowThis941, int _argc934, V r_940, V _a937, V _a938, V _a939, V[] _rest935) => {
return ((V)(JsStrBuf.Begin().S(string.Concat("<clipPath id=\"k7bb\"><circle r=\"", ToStr(r_940), "\"/></clipPath>")).V(Call(G_46, V.Undef, ((V)("k7bs")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.6)), ((V)("#000000")), ((V)(0D))), Arr(((V)(1D)), ((V)("#000000")), ((V)(0.3)))), ((V)("cx=\"40%\" cy=\"38%\" r=\"65%\"")))).End()));
}, 1, "", true);
SetC(N_33, "kiddie", Fn((V _arrowThis949, int _argc942, V S_948, V _a945, V _a946, V _a947, V[] _rest943) => {
IC[] _ic983 = _ic;
double R0_950 = 0;
double RI_951 = 0;
double TY_952 = 0;
double WY_953 = 0;
V BL_954 = default;
V WT_955 = default;
V D_956 = default;
V prof_957 = default;
R0_950 = 52D;
RI_951 = 40D;
TY_952 = 30D;
WY_953 = 21D;
BL_954 = ((V)("#2a86e6"));
WT_955 = ((V)("#f6f9fc"));
D_956 = Lit(ref _sh[5], _ln[5], ((V)(112D)), ((V)(112D)), ((V)(1D)), Arr(Lit(ref _sh[3], _ln[3], ((V)((-16D))), ((V)(6D)), ((V)(WY_953))), Lit(ref _sh[4], _ln[4], ((V)(16D)), ((V)((-6D))), ((V)(WY_953)))));
prof_957 = Fn((V _arrowThis965, int _argc958, V top_964, V _a961, V _a962, V _a963, V[] _rest959) => {
return (Truthy(top_964) ? Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.955))), Arr(((V)(2.5)), ((V)(0D)), ((V)(0.99))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))), Arr(((V)(7.4)), ((V)(0D)), ((V)(0.985))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.95))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.9)))) : Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.955))), Arr(((V)(2.5)), ((V)(0D)), ((V)(0.99))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))), Arr(((V)(7.5)), ((V)(0D)), ((V)(0.99))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.955)))));
}, 1, "", true);
SetC(D_956, "build", Fn((V _arrowThis973, int _argc966, V P_972, V _a969, V _a970, V _a971, V[] _rest967) => {
MC[] _mc982 = _mc;
return InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc982[46], Fn((V _arrowThis981, int _argc974, V i_980, V _a977, V _a978, V _a979, V[] _rest975) => {
return Call(cyl_13, V.Undef, ((V)(0D)), ((V)((ToNum(i_980) * 10D))), ((V)(0D)), ((V)(R0_950)), ((V)(10D)), (SEqN(i_980, 1D) ? WT_955 : BL_954), Lit(ref _sh[6], _ln[6], ((V)(48D)), Call(prof_957, V.Undef, (SEqN(i_980, 2D) ? V.True : V.False)), ((V)(1D))));
}, 1, "", true));
}, 1, "", true), ref _ic983[99]);
SetC(D_956, "fx", Fn((V _arrowThis991, int _argc984, V c_990, V _a987, V _a988, V _a989, V[] _rest985) => {
MC[] _mc1026 = _mc;
IC[] _ic1001 = _ic;
V p_992 = default;
V k_993 = default;
JsStrBuf f_994 = null;
V defs_995 = default;
V FISH_996 = default;
V STAR_997 = default;
V cr_998 = default;
V fl_999 = default;
V W_1000 = default;
p_992 = GetC(c_990, "p", ref _ic1001[100]);
k_993 = GetC(c_990, "k", ref _ic1001[101]);
f_994 = new JsStrBuf("");
defs_995 = Add(WDEF_69, Call(BBDEF_81, V.Undef, ((V)(5.2))));
FISH_996 = ((V)("<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/><circle cx=\"-6\" cy=\"-2.4\" r=\"0.8\" fill=\"none\" stroke=\"#5ab4f0\" stroke-width=\"0.35\"/><circle cx=\"-7.4\" cy=\"-4\" r=\"0.5\" fill=\"none\" stroke=\"#5ab4f0\" stroke-width=\"0.3\"/>"));
STAR_997 = ((V)("<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>"));
Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis1009, int _argc1002, V i_1008, V _a1005, V _a1006, V _a1007, V[] _rest1003) => {
double th_1010 = 0;
th_1010 = ((-1.25) + (ToNum(i_1008) * 0.42));
if (LtN(Call(facing_58, V.Undef, ((V)(th_1010))), 0.18)) {
return default;
}
f_994.S(string.Concat("<g transform=\"", ToStr(Call(planeT_57, V.Undef, p_992, ((V)(0D)), ((V)(0D)), ((V)((R0_950 + 0.15))), ((V)(th_1010)), ((V)(15D)))), "\">", ToStr((NumTruthy((ToNum(i_1008) % 2D)) ? STAR_997 : FISH_996)), "</g>"));
return default;
}, 1, "", true));
cr_998 = ((V)(string.Concat("<radialGradient id=\"k7cr\" gradientUnits=\"userSpaceOnUse\" cx=\"0\" cy=\"0\" r=\"47\">", ToStr(Call(st_45, V.Undef, Arr(Arr(((V)(0D)), ((V)("#1a5fb0"))), Arr(((V)(0.851)), ((V)("#1a5fb0"))), Arr(((V)(0.9)), ((V)("#9ad6ff"))), Arr(((V)(0.955)), ((V)("#3f9af0"))), Arr(((V)(1D)), BL_954)))), "</radialGradient>")));
defs_995 = Add(defs_995, Add(cr_998, Call(L_47, V.Undef, ((V)("k7in")), Arr(Arr(((V)(0D)), ((V)("#1b5fae"))), Arr(((V)(1D)), ((V)("#4aa2f2")))))));
f_994.S(string.Concat("<g transform=\"", ToStr(Call(planeH_25, V.Undef, p_992, ((V)(TY_952)))), "\"><path d=\"", ToStr(Call(lp_54, V.Undef, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(46.9)), ((V)(46.9)), ((V)(60D))))), ToStr(Call(lp_54, V.Undef, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(RI_951)), ((V)(RI_951)), ((V)(60D))))), "\" fill=\"url(#k7cr)\" fill-rule=\"evenodd\"/><ellipse cx=\"", ToStr(Call(f1_17, V.Undef, ((V)((46D * FdLibm.Cos((-0.5))))))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)(((46D * FdLibm.Sin((-0.5))) + 0D))))), "\" rx=\"1.6\" ry=\"1.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.3\"/></g>"));
f_994.S(string.Concat("<path d=\"", ToStr(Call(sp_55, V.Undef, p_992, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(RI_951)), ((V)(RI_951)), ((V)(60D))), ((V)(TY_952)))), "\" fill=\"url(#k7in)\"/>"));
fl_999 = ((V)(JsStrBuf.Begin().S(string.Concat("<circle r=\"", NumStr(RI_951), "\" fill=\"#8fdcf6\" opacity=\"0.55\"/>")).V(InvokeC(InvokeC(Arr(Arr(((V)((-14D))), ((V)((-10D))), ((V)(1D))), Arr(((V)(12D)), ((V)(12D)), ((V)(0D))), Arr(((V)((-6D))), ((V)(18D)), ((V)(1D))), Arr(((V)(18D)), ((V)((-14D))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))), "map", ref _mc1026[47], Fn((V _arrowThis1025, int _argc1011, V _a1013, V i_1017, V _a1015, V _a1016, V[] _rest1012) => {
V x_1020 = default;
V z_1022 = default;
V t_1024 = default;
{ V _t1018 = ListOf(_a1013);
{ V _t1019 = GetIdx(_t1018, 0D);
x_1020 = _t1019; }
{ V _t1021 = GetIdx(_t1018, 1D);
z_1022 = _t1021; }
{ V _t1023 = GetIdx(_t1018, 2D);
t_1024 = _t1023; }
}
return ((V)(string.Concat("<g transform=\"translate(", ToStr(x_1020), " ", ToStr(z_1022), ") rotate(", NumStr((ToNum(i_1017) * 47D)), ") scale(1.3)\" opacity=\"0.5\">", (Truthy(t_1024) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/>"), "</g>")));
}, 2, "", true)), "join", ref _mc1026[48], ((V)("")))).End()));
W_1000 = Call(water_68, V.Undef, p_992, Lit(ref _sh[10], _ln[10], Lit(ref _sh[7], _ln[7], ((V)((RI_951 + 0.5)))), ((V)(WY_953)), Lit(ref _sh[9], _ln[9], ((V)(TY_952)), Lit(ref _sh[8], _ln[8], ((V)(RI_951)))), GetC(WP_63, "kid", ref _ic1001[102]), ((V)(0.8)), fl_999, Arr(Arr(((V)((-14D))), ((V)(8D)), ((V)(9D)), ((V)(2.6)), ((V)(0D))), Arr(((V)(10D)), ((V)((-10D))), ((V)(8D)), ((V)(3.1)), ((V)((-1.2)))), Arr(((V)(4D)), ((V)(14D)), ((V)(7D)), ((V)(2.2)), ((V)((-0.6))))), ((V)(7D))));
defs_995 = Add(defs_995, GetC(W_1000, "defs", ref _ic1001[103]));
f_994.V(GetC(W_1000, "svg", ref _ic1001[104]));
{
V path_1027 = default;
V bq_1028 = default;
path_1027 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(ellPts_51, V.Undef, ((V)(4D)), ((V)((-4D))), ((V)(17D)), ((V)(12D)), ((V)(24D))), "map", ref _mc1026[49], Fn((V _arrowThis1036, int _argc1029, V q_1035, V _a1032, V _a1033, V _a1034, V[] _rest1030) => {
return Call(P2_21, V.Undef, Call(p_992, V.Undef, GetI(q_1035, 0), ((V)(WY_953)), GetI(q_1035, 1)));
}, 1, "", true)), "join", ref _mc1026[50], ((V)("L")))).S("Z").End()));
f_994.S(string.Concat("<g><animateMotion dur=\"18s\" repeatCount=\"indefinite\" path=\"", ToStr(path_1027), "\"/><g transform=\"scale(", ToStr(Call(n4_20, V.Undef, ((V)((ToNum(k_993) * 0.95))))), ")\"><g>", ToStr(Call(atV_42, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)("0 -0.8")), ((V)("0 0"))), ((V)(1.6)))), "<g>", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-5")), ((V)("5")), ((V)("-5"))), ((V)(2.2)))), ToStr(DUCK_79), "</g></g></g></g>"));
bq_1028 = Call(p_992, V.Undef, ((V)((-20D))), ((V)(WY_953)), ((V)(12D)));
f_994.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, bq_1028)), ") scale(", ToStr(Call(n4_20, V.Undef, k_993)), ")\"><g>", ToStr(Call(atV_42, V.Undef, ((V)("translate")), Arr(((V)("0 -5")), ((V)("0 -5.9")), ((V)("0 -5"))), ((V)(1.9)), ((V)((-0.7))))), "<g>", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-14")), ((V)("14")), ((V)("-14"))), ((V)(5D)))), ToStr(Call(BBALL_80, V.Undef, ((V)(5.2)))), "</g></g></g>"));
}
return Lit(ref _sh[11], _ln[11], defs_995, ((V)(f_994.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_992, V.Undef, ((V)((-R0_950))), ((V)(0D)), ((V)((-R0_950)))), Call(p_992, V.Undef, ((V)(R0_950)), ((V)(0D)), ((V)(R0_950))), Call(p_992, V.Undef, ((V)((-R0_950))), ((V)(34D)), ((V)(R0_950))), Call(p_992, V.Undef, ((V)(R0_950)), ((V)(34D)), ((V)((-R0_950)))), Call(p_992, V.Undef, ((V)(R0_950)), ((V)(0D)), ((V)((-R0_950)))), Call(p_992, V.Undef, ((V)((-R0_950))), ((V)(0D)), ((V)(R0_950)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic983[105]);
return D_956;
return default;
}, 1, "", true), ref _ic383[106]);
SetC(N_33, "plunge", Fn((V _arrowThis1044, int _argc1037, V S_1043, V _a1040, V _a1041, V _a1042, V[] _rest1038) => {
IC[] _ic1076 = _ic;
double RO_1045 = 0;
double RI_1046 = 0;
double H_1047 = 0;
double CAP_1048 = 0;
double WY_1049 = 0;
double TH_1050 = 0;
double sT_1051 = 0;
double cT_1052 = 0;
V CED_1053 = default;
V CED2_1054 = default;
V D_1055 = default;
V at_1056 = default;
RO_1045 = 58D;
RI_1046 = 51D;
H_1047 = 40D;
CAP_1048 = 43D;
WY_1049 = 35D;
TH_1050 = ((72D * PI_34) / 180D);
sT_1051 = FdLibm.Sin(TH_1050);
cT_1052 = FdLibm.Cos(TH_1050);
CED_1053 = ((V)("#b9733e"));
CED2_1054 = ((V)("#cf8f55"));
D_1055 = Lit(ref _sh[15], _ln[15], ((V)(150D)), ((V)(150D)), ((V)(1D)), Arr(Lit(ref _sh[12], _ln[12], ((V)((-18D))), ((V)(4D)), ((V)(WY_1049))), Lit(ref _sh[13], _ln[13], ((V)(14D)), ((V)((-10D))), ((V)(WY_1049))), Lit(ref _sh[14], _ln[14], ((V)(2D)), ((V)(16D)), ((V)(WY_1049)))));
SetC(D_1055, "build", Fn((V _arrowThis1064, int _argc1057, V P_1063, V _a1060, V _a1061, V _a1062, V[] _rest1058) => {
MC[] _mc1075 = _mc;
V o_1065 = default;
o_1065 = Arr(Call(arcW_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(RO_1045)), ((V)(RO_1045)), ((V)((RO_1045 - RI_1046))), ((V)(H_1047)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), CED_1053, Call(wd_30, V.Undef, Lit(ref _sh[16], _ln[16], ((V)(56D))))), Call(arcW_15, V.Undef, ((V)(0D)), ((V)(H_1047)), ((V)(0D)), ((V)((RO_1045 + 1.6))), ((V)((RO_1045 + 1.6))), ((V)(((RO_1045 - RI_1046) + 3.2))), ((V)(3D)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), CED2_1054, Call(wd_30, V.Undef, Lit(ref _sh[17], _ln[17], ((V)(56D))))));
InvokeC(Arr(((V)(6D)), ((V)(30D))), "forEach", ref _mc1075[52], Fn((V _arrowThis1073, int _argc1066, V y_1072, V _a1069, V _a1070, V _a1071, V[] _rest1067) => {
MC[] _mc1074 = _mc;
return PushC(o_1065, ref _mc1074[51], Call(arcW_15, V.Undef, ((V)(0D)), y_1072, ((V)(0D)), ((V)((RO_1045 + 0.9))), ((V)((RO_1045 + 0.9))), ((V)(1.3)), ((V)(2.6)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), ((V)("#2a2c31")), Call(mt_29, V.Undef, Lit(ref _sh[18], _ln[18], ((V)(56D)), ((V)(1D))))));
}, 1, "", true));
return o_1065;
return default;
}, 1, "", true), ref _ic1076[107]);
at_1056 = FnTup((V _arrowThis1086, int _argc1077, V r_1083, V t_1084, V y_1085, V _a1082, V[] _rest1078) => {
return new Tup(((V)(((sT_1051 * ToNum(r_1083)) + (cT_1052 * ToNum(t_1084))))), y_1085, ((V)(((cT_1052 * ToNum(r_1083)) - (sT_1051 * ToNum(t_1084))))));
}, 3, "", true);
SetC(D_1055, "layers", Arr(Lit(ref _sh[21], _ln[21], FnTup((V _arrowThis1094, int _argc1087, V P_1093, V _a1090, V _a1091, V _a1092, V[] _rest1088) => {
return new Tup(Call(box_12, V.Undef, ((V)((sT_1051 * 76D))), ((V)(0D)), ((V)((cT_1052 * 76D))), ((V)(34D)), ((V)(14D)), ((V)(11D)), CED2_1054, Call(wd_30, V.Undef, Lit(ref _sh[19], _ln[19], ((V)(1.2)), ((V)((-TH_1050)))))), Call(box_12, V.Undef, ((V)((sT_1051 * 66D))), ((V)(0D)), ((V)((cT_1052 * 66D))), ((V)(34D)), ((V)(28D)), ((V)(10D)), CED_1053, Call(wd_30, V.Undef, Lit(ref _sh[20], _ln[20], ((V)(1.2)), ((V)((-TH_1050)))))));
}, 1, "build", true), Fn((V _arrowThis1103, int _argc1095, V p_1101, V s_1102, V _a1099, V _a1100, V[] _rest1096) => {
JsStrBuf ln_1104 = null;
ln_1104 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(64D)), Fn((V _arrowThis1112, int _argc1105, V i_1111, V _a1108, V _a1109, V _a1110, V[] _rest1106) => {
double th_1113 = 0;
V a_1114 = default;
V b_1115 = default;
th_1113 = (((ToNum(i_1111) / 64D) * 2D) * PI_34);
if (LtN(Call(facing_58, V.Undef, ((V)(th_1113))), 0.04)) {
return default;
}
a_1114 = Call(p_1101, V.Undef, ((V)((RO_1045 * FdLibm.Sin(th_1113)))), ((V)(0.6)), ((V)((RO_1045 * FdLibm.Cos(th_1113)))));
b_1115 = Call(p_1101, V.Undef, ((V)((RO_1045 * FdLibm.Sin(th_1113)))), ((V)((H_1047 - 0.4))), ((V)((RO_1045 * FdLibm.Cos(th_1113)))));
ln_1104.S(string.Concat("<path d=\"M", ToStr(Call(P2_21, V.Undef, a_1114)), "L", ToStr(Call(P2_21, V.Undef, b_1115)), "\" stroke=\"#6e3f1e\" stroke-width=\"0.55\" opacity=\"", ToStr(Call(n4_20, V.Undef, ((V)((0.35 + (0.4 * ToNum(Call(facing_58, V.Undef, ((V)(th_1113)))))))))), "\"/>"));
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S(ln_1104.Str).V(s_1102).End()));
return default;
}, 2, "wrap", true))), ref _ic1076[108]);
SetC(D_1055, "fx", Fn((V _arrowThis1123, int _argc1116, V c_1122, V _a1119, V _a1120, V _a1121, V[] _rest1117) => {
MC[] _mc1150 = _mc;
IC[] _ic1132 = _ic;
V p_1124 = default;
V k_1125 = default;
JsStrBuf f_1126 = null;
V defs_1127 = default;
JsStrBuf inn_1128 = null;
V fl_1129 = default;
V leaf_1130 = default;
V W_1131 = default;
p_1124 = GetC(c_1122, "p", ref _ic1132[109]);
k_1125 = GetC(c_1122, "k", ref _ic1132[110]);
f_1126 = new JsStrBuf("");
defs_1127 = WDEF_69;
inn_1128 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(56D)), Fn((V _arrowThis1140, int _argc1133, V i_1139, V _a1136, V _a1137, V _a1138, V[] _rest1134) => {
double th_1141 = 0;
th_1141 = (((ToNum(i_1139) / 56D) * 2D) * PI_34);
if (GtN(Call(facing_58, V.Undef, ((V)(th_1141))), (-0.05))) {
return default;
}
inn_1128.S(string.Concat("<path d=\"M", ToStr(Call(P2_21, V.Undef, Call(p_1124, V.Undef, ((V)((RI_1046 * FdLibm.Sin(th_1141)))), ((V)(CAP_1048)), ((V)((RI_1046 * FdLibm.Cos(th_1141))))))), "L", ToStr(Call(P2_21, V.Undef, Call(p_1124, V.Undef, ((V)((RI_1046 * FdLibm.Sin(th_1141)))), ((V)(WY_1049)), ((V)((RI_1046 * FdLibm.Cos(th_1141))))))), "\" stroke=\"#7a4522\" stroke-width=\"0.5\" opacity=\"0.6\"/>"));
return default;
}, 1, "", true));
f_1126.S(string.Concat("<g clip-path=\"url(#p7rim)\">", inn_1128.Str, "</g>"));
defs_1127 = ((V)(JsStrBuf.Begin().V(defs_1127).S(string.Concat("<clipPath id=\"p7rim\"><path d=\"", ToStr(Call(sp_55, V.Undef, p_1124, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(RI_1046)), ((V)(RI_1046)), ((V)(60D))), ((V)(CAP_1048)))), "\"/></clipPath>")).End()));
fl_1129 = ((V)(JsStrBuf.Begin().S(string.Concat("<circle r=\"", NumStr(RI_1046), "\" fill=\"#5a8a7a\" opacity=\"0.35\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis1149, int _argc1142, V i_1148, V _a1145, V _a1146, V _a1147, V[] _rest1143) => {
return ((V)(string.Concat("<path d=\"M", NumStr((-RI_1046)), " ", NumStr((((-RI_1046) + 6D) + (ToNum(i_1148) * 11D))), "H", NumStr(RI_1046), "\" stroke=\"#3b5f55\" stroke-width=\"0.8\" opacity=\"0.35\"/>")));
}, 1, "", true)), "join", ref _mc1150[53], ((V)("")))).End()));
leaf_1130 = ((V)("<path d=\"M0 0Q2.6 -2.6 6 0Q2.6 2.6 0 0Z\" fill=\"#d9a03a\"/><path d=\"M0 0H6\" stroke=\"#9a6a1e\" stroke-width=\"0.3\"/>"));
W_1131 = Call(water_68, V.Undef, p_1124, Lit(ref _sh[25], _ln[25], Lit(ref _sh[22], _ln[22], ((V)(RI_1046))), ((V)(WY_1049)), Lit(ref _sh[24], _ln[24], ((V)(CAP_1048)), Lit(ref _sh[23], _ln[23], ((V)(RI_1046)))), GetC(WP_63, "cedar", ref _ic1132[111]), ((V)(1.1)), fl_1129, Arr(Arr(((V)((-10D))), ((V)(6D)), ((V)(10D)), ((V)(3D)), ((V)(0D))), Arr(((V)(16D)), ((V)((-8D))), ((V)(9D)), ((V)(3.6)), ((V)((-1.5))))), ((V)(6D)), ((V)(string.Concat("<g transform=\"translate(-22 -18)\">", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-20")), ((V)("25")), ((V)("-20"))), ((V)(14D)))), ToStr(leaf_1130), "</g><g transform=\"translate(24 10) rotate(140)\">", ToStr(leaf_1130), "</g>")))));
defs_1127 = Add(defs_1127, GetC(W_1131, "defs", ref _ic1132[112]));
f_1126.V(GetC(W_1131, "svg", ref _ic1132[113]));
{
V q_1151 = default;
q_1151 = Call(p_1124, V.Undef, ((V)(10D)), ((V)(WY_1049)), ((V)(4D)));
f_1126.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, q_1151)), ") scale(", ToStr(Call(n4_20, V.Undef, k_1125)), ")\"><g>", ToStr(Call(atV_42, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)("2 -0.6")), ((V)("0 0"))), ((V)(4.4)))), "<ellipse cx=\"0\" cy=\"0.6\" rx=\"5\" ry=\"1.4\" fill=\"#ffffff\" opacity=\"0.35\"/><rect x=\"-1.4\" y=\"-7.6\" width=\"2.8\" height=\"8\" rx=\"1.4\" fill=\"#c98c56\" stroke=\"#6e3f1e\" stroke-width=\"0.3\"/><rect x=\"-0.4\" y=\"-6.4\" width=\"0.8\" height=\"5\" rx=\"0.4\" fill=\"#ffffff\"/><rect x=\"-0.4\" y=\"-3.8\" width=\"0.8\" height=\"2.4\" fill=\"#e8343c\"/><circle cx=\"0\" cy=\"-8.4\" r=\"1\" fill=\"#6e3f1e\"/></g></g>"));
}
InvokeC(Arr(((V)((-9D))), ((V)(9D))), "forEach", ref _mc1150[57], Fn((V _arrowThis1159, int _argc1152, V t_1158, V _a1155, V _a1156, V _a1157, V[] _rest1153) => {
MC[] _mc1169 = _mc;
V pts_1160 = default;
pts_1160 = InvokeC(InvokeC(Call(curve_61, V.Undef, Call(at_1056, V.Undef, ((V)(70D)), t_1158, ((V)(28D))), Call(at_1056, V.Undef, ((V)(68D)), t_1158, ((V)(62D))), Call(at_1056, V.Undef, ((V)(54D)), t_1158, ((V)(50D))), ((V)(10D))), "concat", ref _mc1169[55], InvokeC(Call(curve_61, V.Undef, Call(at_1056, V.Undef, ((V)(54D)), t_1158, ((V)(50D))), Call(at_1056, V.Undef, ((V)(48D)), t_1158, ((V)(44D))), Call(at_1056, V.Undef, ((V)(47D)), t_1158, ((V)(26D))), ((V)(6D))), "slice", ref _mc1169[54], ((V)(1D)))), "map", ref _mc1169[56], Fn((V _arrowThis1168, int _argc1161, V q_1167, V _a1164, V _a1165, V _a1166, V[] _rest1162) => {
return CallSpread1(p_1124, V.Undef, q_1167);
}, 1, "", true));
f_1126.V(Call(tube_60, V.Undef, pts_1160, ((V)(1.5)), k_1125, ((V)("#c9d0d6"))));
return default;
}, 1, "", true));
return Lit(ref _sh[26], _ln[26], defs_1127, ((V)(f_1126.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1124, V.Undef, ((V)(((-RO_1045) - 2D))), ((V)(0D)), ((V)(((-RO_1045) - 2D)))), Call(p_1124, V.Undef, ((V)((RO_1045 + 2D))), ((V)(0D)), ((V)((RO_1045 + 2D)))), Call(p_1124, V.Undef, ((V)(((-RO_1045) - 2D))), ((V)(CAP_1048)), ((V)((RO_1045 + 2D)))), Call(p_1124, V.Undef, ((V)((RO_1045 + 2D))), ((V)(CAP_1048)), ((V)(((-RO_1045) - 2D)))), CallSpread1(p_1124, V.Undef, Call(at_1056, V.Undef, ((V)(82D)), ((V)(0D)), ((V)(0D)))), CallSpread1(p_1124, V.Undef, Call(at_1056, V.Undef, ((V)(70D)), ((V)(0D)), ((V)(62D))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1076[114]);
return D_1055;
return default;
}, 1, "", true), ref _ic383[115]);
SetC(N_33, "koiPond", Fn((V _arrowThis1177, int _argc1170, V S_1176, V _a1173, V _a1174, V _a1175, V[] _rest1171) => {
IC[] _ic1200 = _ic;
double RX_1178 = 0;
double RZ_1179 = 0;
double WY_1180 = 0;
V R_1181 = default;
V ST_1182 = default;
V MOSS_1183 = default;
V D_1184 = default;
V rocks_1185 = default;
V KOI_1186 = default;
V fish_1187 = default;
V loop_1188 = default;
V PAD_1189 = default;
V WAT_1190 = default;
V mkWater_1191 = default;
RX_1178 = 56D;
RZ_1179 = 42D;
WY_1180 = 5.5;
R_1181 = Call(rng_19, V.Undef, ((V)("koiP")));
ST_1182 = Arr(((V)("#8f8a7e")), ((V)("#a39d90")), ((V)("#7d786d")), ((V)("#b3ab9c")), ((V)("#948c7c")));
MOSS_1183 = ((V)("#6f9a4a"));
D_1184 = Lit(ref _sh[27], _ln[27], ((V)(140D)), ((V)(112D)));
SetC(D_1184, "build", FnTup((V _arrowThis1199, int _argc1192, V P_1198, V _a1195, V _a1196, V _a1197, V[] _rest1193) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((RX_1178 + 5D))), ((V)(4.6)), ((V)("#4f4436")), Call(pt_32, V.Undef, Lit(ref _sh[28], _ln[28], ((V)((RZ_1179 + 5D))), ((V)(44D))))));
}, 1, "", true), ref _ic1200[116]);
rocks_1185 = Fn((V _arrowThis1207, int _argc1201, V _a1203, V _a1204, V _a1205, V _a1206, V[] _rest1202) => {
V o_1208 = default;
V RR_1209 = default;
o_1208 = Arr();
RR_1209 = Call(rng_19, V.Undef, ((V)("koiR")));
Call(rep_18, V.Undef, ((V)(26D)), Fn((V _arrowThis1217, int _argc1210, V i_1216, V _a1213, V _a1214, V _a1215, V[] _rest1211) => {
MC[] _mc1222 = _mc;
double t_1218 = 0;
double r_1219 = 0;
double x_1220 = 0;
double z_1221 = 0;
t_1218 = ((((ToNum(i_1216) / 26D) * 2D) * PI_34) + 0.08);
if ((FdLibm.Sin(t_1218) < (-0.82))) {
return default;
}
r_1219 = (6D + (ToNum(Call(RR_1209, V.Undef)) * 4D));
x_1220 = ((RX_1178 + 1.5) * FdLibm.Cos(t_1218));
z_1221 = ((RZ_1179 + 1.5) * FdLibm.Sin(t_1218));
PushC(o_1208, ref _mc1222[58], Call(ball_14, V.Undef, ((V)(x_1220)), ((V)((-0.5))), ((V)(z_1221)), ((V)(r_1219)), GetIdx(ST_1182, (ToNum(i_1216) % 5D)), Call(pt_32, V.Undef, Lit(ref _sh[29], _ln[29], ((V)((1.15 + (ToNum(Call(RR_1209, V.Undef)) * 0.3)))), ((V)((0.6 + (ToNum(Call(RR_1209, V.Undef)) * 0.25)))), ((V)(0.95)), ((V)(4D)), ((V)(10D)), ((V)((ToNum(Call(RR_1209, V.Undef)) * 3D)))))));
if (((ToNum(i_1216) % 3D) == 0D)) {
PushC(o_1208, ref _mc1222[59], Call(ball_14, V.Undef, ((V)((x_1220 - 0.6))), ((V)((r_1219 * 0.62))), ((V)(z_1221)), ((V)((r_1219 * 0.6))), MOSS_1183, Call(pt_32, V.Undef, Lit(ref _sh[30], _ln[30], ((V)(1.3)), ((V)(0.28)), ((V)(3D)), ((V)(10D)), ((V)(1D))))));
}
return default;
}, 1, "", true));
Invoke(o_1208, "push", Call(ball_14, V.Undef, ((V)((-17D))), ((V)((-1D))), ((V)((-42D))), ((V)(13D)), GetI(ST_1182, 2), Call(pt_32, V.Undef, Lit(ref _sh[31], _ln[31], ((V)(1.1)), ((V)(1.15)), ((V)(5D)), ((V)(12D)), ((V)(0.6))))), Call(ball_14, V.Undef, ((V)((-15D))), ((V)(17D)), ((V)((-46D))), ((V)(10D)), GetI(ST_1182, 0), Call(pt_32, V.Undef, Lit(ref _sh[32], _ln[32], ((V)(1.15)), ((V)(0.9)), ((V)(5D)), ((V)(12D))))), Call(ball_14, V.Undef, ((V)(17D)), ((V)((-1D))), ((V)((-43D))), ((V)(12D)), GetI(ST_1182, 4), Call(pt_32, V.Undef, Lit(ref _sh[33], _ln[33], ((V)(1.1)), ((V)(1.2)), ((V)(5D)), ((V)(12D)), ((V)(1.4))))), Call(ball_14, V.Undef, ((V)(16D)), ((V)(16D)), ((V)((-47D))), ((V)(10D)), GetI(ST_1182, 1), Call(pt_32, V.Undef, Lit(ref _sh[34], _ln[34], ((V)(1.2)), ((V)(0.95)), ((V)(5D)), ((V)(12D))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(6D)), ((V)((-54D))), ((V)(15D)), GetI(ST_1182, 2), Call(pt_32, V.Undef, Lit(ref _sh[35], _ln[35], ((V)(1.5)), ((V)(1.5)), ((V)(5D)), ((V)(12D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(28D)), ((V)((-40D))), ((V)(22D)), ((V)(3D)), ((V)(14D)), ((V)("#7b766a")), Call(pt_32, V.Undef, Lit(ref _sh[36], _ln[36], ((V)(2D))))), Call(ball_14, V.Undef, ((V)((-8D))), ((V)(30D)), ((V)((-50D))), ((V)(7D)), GetI(ST_1182, 3), Call(pt_32, V.Undef, Lit(ref _sh[37], _ln[37], ((V)(1.3)), ((V)(0.7)), ((V)(4D)), ((V)(10D))))), Call(ball_14, V.Undef, ((V)(10D)), ((V)(30D)), ((V)((-52D))), ((V)(6D)), GetI(ST_1182, 0), Call(pt_32, V.Undef, Lit(ref _sh[38], _ln[38], ((V)(1.2)), ((V)(0.8)), ((V)(4D)), ((V)(10D))))), Call(ball_14, V.Undef, ((V)((-17D))), ((V)(26D)), ((V)((-46D))), ((V)(6D)), MOSS_1183, Call(pt_32, V.Undef, Lit(ref _sh[39], _ln[39], ((V)(1.3)), ((V)(0.3)), ((V)(3D)), ((V)(10D)), ((V)(1D))))), Call(ball_14, V.Undef, ((V)(16D)), ((V)(25D)), ((V)((-47D))), ((V)(6D)), MOSS_1183, Call(pt_32, V.Undef, Lit(ref _sh[40], _ln[40], ((V)(1.2)), ((V)(0.3)), ((V)(3D)), ((V)(10D)), ((V)(1D))))));
return o_1208;
return default;
}, 0, "", true);
KOI_1186 = Arr(Arr(((V)("#f7f2ea")), ((V)("#e8452c")), ((V)(1D))), Arr(((V)("#ff8a2a")), ((V)("#ffb347")), ((V)(0D))), Arr(((V)("#1d1d22")), ((V)("#e8452c")), ((V)(2D))), Arr(((V)("#f2c14a")), ((V)("#fff1a8")), ((V)(0D))), Arr(((V)("#f7f2ea")), ((V)("#ff7a2a")), ((V)(1D))));
fish_1187 = Fn((V _arrowThis1232, int _argc1223, V c0_1229, V c1_1230, V kind_1231, V _a1228, V[] _rest1224) => {
return ((V)(string.Concat(string.Concat("<path d=\"M-6.5 0Q-3.8 -2.3 0 -2.7Q4.6 -2.4 6.6 0Q4.6 2.4 0 2.7Q-3.8 2.3 -6.5 0Z\" fill=\"", ToStr(c0_1229), "\"/>"), (SEqN(kind_1231, 1D) ? string.Concat("<path d=\"M-2 -2.2Q1 -3 3.4 -1.6Q1.8 0.4 -1.6 0.8Z\" fill=\"", ToStr(c1_1230), "\"/><path d=\"M3.6 -1.4Q5.6 -1 5.8 0.4Q4.4 1.4 3 0.6Z\" fill=\"", ToStr(c1_1230), "\"/>") : (SEqN(kind_1231, 2D) ? string.Concat("<path d=\"M-3.4 -1.6Q0 -2.8 3 -1Q1 1.8 -2.4 1.2Z\" fill=\"", ToStr(c1_1230), "\"/><path d=\"M2.4 1Q4.6 1.6 5.4 0.2\" stroke=\"#f7f2ea\" stroke-width=\"1.1\" fill=\"none\"/>") : string.Concat("<path d=\"M-3 -0.9Q1 -2 4.6 -0.4\" stroke=\"", ToStr(c1_1230), "\" stroke-width=\"0.9\" fill=\"none\" opacity=\"0.8\"/>"))), string.Concat("<g>", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-22")), ((V)("22")), ((V)("-22"))), ((V)(0.55)))), "<path d=\"M-6.2 0Q-8.8 -3.6 -11.2 -3.4Q-9.6 0 -11.2 3.4Q-8.8 3.6 -6.2 0Z\" fill=\"", ToStr(c0_1229), "\" opacity=\"0.88\"/></g>"), string.Concat("<path d=\"M1.2 -2.3Q-0.6 -5.2 -2.6 -4.8Q-1.2 -3 -0.6 -2.4Z\" fill=\"", ToStr(c0_1229), "\" opacity=\"0.8\"/><path d=\"M1.2 2.3Q-0.6 5.2 -2.6 4.8Q-1.2 3 -0.6 2.4Z\" fill=\"", ToStr(c0_1229), "\" opacity=\"0.8\"/><circle cx=\"4.6\" cy=\"-1\" r=\"0.4\" fill=\"#1d1e22\"/><circle cx=\"4.6\" cy=\"1\" r=\"0.4\" fill=\"#1d1e22\"/>"))));
}, 3, "", true);
loop_1188 = Fn((V _arrowThis1244, int _argc1233, V cx_1239, V cz_1240, V rx_1241, V rz_1242, V[] _rest1234) => {
V rev_1243 = default;
rev_1243 = (_argc1233 > 4 ? _rest1234[0] : V.Undef);
return ((V)(string.Concat("M", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(cx_1239) - ToNum(rx_1241)))))), " ", ToStr(cz_1240), "A", ToStr(rx_1241), " ", ToStr(rz_1242), " 0 1 ", NumStr((Truthy(rev_1243) ? 0D : 1D)), " ", ToStr(Call(f1_17, V.Undef, Add(cx_1239, rx_1241))), " ", ToStr(cz_1240), "A", ToStr(rx_1241), " ", ToStr(rz_1242), " 0 1 ", NumStr((Truthy(rev_1243) ? 0D : 1D)), " ", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(cx_1239) - ToNum(rx_1241)))))), " ", ToStr(cz_1240), "Z")));
}, 5, "", true);
PAD_1189 = Fn((V _arrowThis1253, int _argc1245, V r_1251, V a_1252, V _a1249, V _a1250, V[] _rest1246) => {
MC[] _mc1263 = _mc;
return ((V)(string.Concat("<g transform=\"rotate(", ToStr(a_1252), ")\"><path d=\"M0 0L", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_1251) * FdLibm.Cos(0.22)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_1251) * FdLibm.Sin(0.22)))))), "A", ToStr(r_1251), " ", ToStr(r_1251), " 0 1 1 ", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_1251) * FdLibm.Cos((-0.22))))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_1251) * FdLibm.Sin((-0.22))))))), "Z\" fill=\"url(#k7pad)\" stroke=\"#2f6a26\" stroke-width=\"0.35\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis1261, int _argc1254, V i_1260, V _a1257, V _a1258, V _a1259, V[] _rest1255) => {
double t_1262 = 0;
t_1262 = (0.5 + (ToNum(i_1260) * 0.8));
return ((V)(string.Concat("<path d=\"M0 0L", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(r_1251) * 0.85) * FdLibm.Cos(t_1262)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(r_1251) * 0.85) * FdLibm.Sin(t_1262)))))), "\" stroke=\"#9ad06a\" stroke-width=\"0.25\" opacity=\"0.7\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1263[60], ((V)("")))), "</g>")));
}, 2, "", true);
WAT_1190 = V.Null;
mkWater_1191 = Fn((V _arrowThis1271, int _argc1264, V p_1270, V _a1267, V _a1268, V _a1269, V[] _rest1265) => {
MC[] _mc1288 = _mc;
IC[] _ic1314 = _ic;
V RR_1272 = default;
V under_1273 = default;
V floor_1274 = default;
V over_1275 = default;
if (Truthy(WAT_1190)) {
return WAT_1190;
}
RR_1272 = Call(rng_19, V.Undef, ((V)("koiW")));
under_1273 = InvokeC(InvokeC(KOI_1186, "map", ref _mc1288[61], Fn((V _arrowThis1284, int _argc1276, V c_1282, V i_1283, V _a1280, V _a1281, V[] _rest1277) => {
V pth_1285 = default;
double d_1286 = 0;
double b_1287 = 0;
pth_1285 = Call(loop_1188, V.Undef, GetK(Arr(((V)((-14D))), ((V)(10D)), ((V)((-6D))), ((V)(16D)), ((V)(4D))), i_1283), GetK(Arr(((V)(4D)), ((V)((-6D))), ((V)(10D)), ((V)(4D)), ((V)((-2D)))), i_1283), GetK(Arr(((V)(26D)), ((V)(22D)), ((V)(30D)), ((V)(18D)), ((V)(34D))), i_1283), GetK(Arr(((V)(16D)), ((V)(14D)), ((V)(18D)), ((V)(12D)), ((V)(20D))), i_1283), ((V)((ToNum(i_1283) % 2D))));
d_1286 = (16D + (ToNum(i_1283) * 4D));
b_1287 = ((-ToNum(Call(RR_1272, V.Undef))) * d_1286);
return ((V)(string.Concat("<g opacity=\"0.3\" filter=\"url(#w7m)\"><animateMotion dur=\"", NumStr(d_1286), "s\"", ToStr(Call(B_39, V.Undef, ((V)(b_1287)))), " repeatCount=\"indefinite\" rotate=\"auto\" path=\"", ToStr(pth_1285), "\"/><g transform=\"translate(2.4 3.4) scale(1.45)\"><ellipse rx=\"7\" ry=\"2.6\" fill=\"#0a1a18\"/></g></g><g><animateMotion dur=\"", NumStr(d_1286), "s\"", ToStr(Call(B_39, V.Undef, ((V)(b_1287)))), " repeatCount=\"indefinite\" rotate=\"auto\" path=\"", ToStr(pth_1285), "\"/><g transform=\"scale(1.45)\">", ToStr(CallSpread1(fish_1187, V.Undef, c_1282)), "</g></g>")));
return default;
}, 2, "", true)), "join", ref _mc1288[62], ((V)("")));
floor_1274 = ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_18, V.Undef, ((V)(30D)), Fn((V _arrowThis1296, int _argc1289, V i_1295, V _a1292, V _a1293, V _a1294, V[] _rest1290) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, ((V)((((ToNum(Call(RR_1272, V.Undef)) - 0.5) * RX_1178) * 1.7))))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)((((ToNum(Call(RR_1272, V.Undef)) - 0.5) * RZ_1179) * 1.7))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.4 + (ToNum(Call(RR_1272, V.Undef)) * 2.2)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((1D + (ToNum(Call(RR_1272, V.Undef)) * 1.6)))))), "\" fill=\"", ToStr(GetIdx(Arr(((V)("#6b6a5a")), ((V)("#8a8470")), ((V)("#4f5a48"))), (ToNum(i_1295) % 3D))), "\" opacity=\"0.5\"/>")));
}, 1, "", true)), "join", ref _mc1288[63], ((V)("")))).S(string.Concat("<ellipse rx=\"", NumStr((RX_1178 * 0.6)), "\" ry=\"", NumStr((RZ_1179 * 0.6)), "\" fill=\"#0c2622\" opacity=\"0.45\" filter=\"url(#w7m)\"/>")).End()));
over_1275 = InvokeC(InvokeC(Arr(Arr(((V)(22D)), ((V)(10D)), ((V)(6.5)), ((V)(30D))), Arr(((V)(30D)), ((V)((-6D))), ((V)(5D)), ((V)(160D))), Arr(((V)((-30D))), ((V)(14D)), ((V)(6D)), ((V)(250D))), Arr(((V)((-24D))), ((V)(24D)), ((V)(4.4)), ((V)(80D))), Arr(((V)(8D)), ((V)(26D)), ((V)(5.4)), ((V)(300D))), Arr(((V)((-36D))), ((V)((-6D))), ((V)(4.6)), ((V)(200D)))), "map", ref _mc1288[64], Fn((V _arrowThis1313, int _argc1297, V _a1299, V i_1303, V _a1301, V _a1302, V[] _rest1298) => {
V x_1306 = default;
V z_1308 = default;
V r_1310 = default;
V a_1312 = default;
{ V _t1304 = ListOf(_a1299);
{ V _t1305 = GetIdx(_t1304, 0D);
x_1306 = _t1305; }
{ V _t1307 = GetIdx(_t1304, 1D);
z_1308 = _t1307; }
{ V _t1309 = GetIdx(_t1304, 2D);
r_1310 = _t1309; }
{ V _t1311 = GetIdx(_t1304, 3D);
a_1312 = _t1311; }
}
return ((V)(string.Concat("<g transform=\"translate(", ToStr(x_1306), " ", ToStr(z_1308), ")\"><g>", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-6")), ((V)("6")), ((V)("-6"))), ((V)((9D + (ToNum(i_1303) * 1.7)))), ((V)((-ToNum(i_1303)))))), "<ellipse cx=\"0.8\" cy=\"1\" rx=\"", ToStr(Call(f1_17, V.Undef, r_1310)), "\" ry=\"", ToStr(Call(f1_17, V.Undef, r_1310)), "\" fill=\"#0c2622\" opacity=\"0.3\"/>", ToStr(Call(PAD_1189, V.Undef, r_1310, a_1312)), "</g></g>")));
}, 2, "", true)), "join", ref _mc1288[65], ((V)("")));
WAT_1190 = Call(water_68, V.Undef, p_1270, Lit(ref _sh[42], _ln[42], Lit(ref _sh[41], _ln[41], ((V)(RX_1178)), ((V)(RZ_1179))), ((V)(WY_1180)), GetC(WP_63, "koi", ref _ic1314[117]), ((V)(1.25)), ((V)(0.3)), ((V)(0.45)), floor_1274, under_1273, over_1275, ((V)(1D)), Arr(Arr(((V)(0D)), ((V)((-26D))), ((V)(12D)), ((V)(1.6)), ((V)(0D))), Arr(((V)((-4D))), ((V)((-24D))), ((V)(9D)), ((V)(1.9)), ((V)((-0.7)))), Arr(((V)(5D)), ((V)((-25D))), ((V)(8D)), ((V)(1.4)), ((V)((-0.3)))), Arr(((V)((-20D))), ((V)(6D)), ((V)(7D)), ((V)(3.2)), ((V)((-1D)))), Arr(((V)(14D)), ((V)(2D)), ((V)(6D)), ((V)(3.8)), ((V)((-2D))))), ((V)(5D))));
return WAT_1190;
return default;
}, 1, "", true);
SetC(D_1184, "layers", Arr(Lit(ref _sh[43], _ln[43], rocks_1185, Fn((V _arrowThis1323, int _argc1315, V p_1321, V s_1322, V _a1319, V _a1320, V[] _rest1316) => {
IC[] _ic1324 = _ic;
return Add(GetC(Call(mkWater_1191, V.Undef, p_1321), "svg", ref _ic1324[118]), s_1322);
}, 2, "wrap", true))), ref _ic1200[119]);
SetC(D_1184, "fx", Fn((V _arrowThis1332, int _argc1325, V c_1331, V _a1328, V _a1329, V _a1330, V[] _rest1326) => {
MC[] _mc1350 = _mc;
IC[] _ic1341 = _ic;
V p_1333 = default;
V k_1334 = default;
V W_1335 = default;
JsStrBuf f_1336 = null;
V defs_1337 = default;
V xs_1338 = default;
V lotus_1339 = default;
V RR_1340 = default;
p_1333 = GetC(c_1331, "p", ref _ic1341[120]);
k_1334 = GetC(c_1331, "k", ref _ic1341[121]);
W_1335 = Call(mkWater_1191, V.Undef, p_1333);
f_1336 = new JsStrBuf("");
defs_1337 = Add(Add(WDEF_69, GetC(W_1335, "defs", ref _ic1341[122])), Call(L_47, V.Undef, ((V)("k7pad")), Arr(Arr(((V)(0D)), ((V)("#6fb04a"))), Arr(((V)(1D)), ((V)("#3f7f2c")))), ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\""))));
xs_1338 = Arr(((V)((-8D))), ((V)((-4D))), ((V)(0D)), ((V)(4D)), ((V)(8D)));
f_1336.V(Call(fall_70, V.Undef, p_1333, k_1334, InvokeC(xs_1338, "map", ref _mc1350[66], FnTup((V _arrowThis1349, int _argc1342, V x_1348, V _a1345, V _a1346, V _a1347, V[] _rest1343) => {
return new Tup(x_1348, ((V)(31D)), ((V)((-33D))));
}, 1, "", true)), InvokeC(xs_1338, "map", ref _mc1350[67], FnTup((V _arrowThis1358, int _argc1351, V x_1357, V _a1354, V _a1355, V _a1356, V[] _rest1352) => {
return new Tup(((V)((ToNum(x_1357) * 1.05))), ((V)(26D)), ((V)((-29D))));
}, 1, "", true)), InvokeC(xs_1338, "map", ref _mc1350[68], FnTup((V _arrowThis1366, int _argc1359, V x_1365, V _a1362, V _a1363, V _a1364, V[] _rest1360) => {
return new Tup(((V)((ToNum(x_1365) * 1.15))), ((V)((WY_1180 + 0.4))), ((V)((-26D))));
}, 1, "", true)), Lit(ref _sh[44], _ln[44], ((V)(16D)))));
f_1336.V(Call(fall_70, V.Undef, p_1333, k_1334, Arr(Arr(((V)((-19D))), ((V)(22D)), ((V)((-38D)))), Arr(((V)((-15D))), ((V)(22D)), ((V)((-37D))))), Arr(Arr(((V)((-20D))), ((V)(15D)), ((V)((-34D)))), Arr(((V)((-15D))), ((V)(15D)), ((V)((-33D))))), Arr(Arr(((V)((-21D))), ((V)((WY_1180 + 0.4))), ((V)((-31D)))), Arr(((V)((-15D))), ((V)((WY_1180 + 0.4))), ((V)((-31D))))), Lit(ref _sh[45], _ln[45], ((V)(3D)), ((V)(0D)), ((V)(0.7)))));
lotus_1339 = Fn((V _arrowThis1376, int _argc1367, V x_1373, V z_1374, V s_1375, V _a1372, V[] _rest1368) => {
MC[] _mc1391 = _mc;
V q_1377 = default;
JsStrBuf l_1378 = null;
q_1377 = Call(p_1333, V.Undef, x_1373, ((V)((WY_1180 + 0.6))), z_1374);
l_1378 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-50D))), ((V)("#f7b7cf"))), Arr(((V)(50D)), ((V)("#f7b7cf"))), Arr(((V)((-28D))), ((V)("#f49ac0"))), Arr(((V)(28D)), ((V)("#f49ac0"))), Arr(((V)((-8D))), ((V)("#fcd4e2"))), Arr(((V)(8D)), ((V)("#fcd4e2"))), Arr(((V)(0D)), ((V)("#ffe6ee")))), "forEach", ref _mc1391[69], Fn((V _arrowThis1390, int _argc1379, V _a1381, V _a1382, V _a1383, V _a1384, V[] _rest1380) => {
V a_1387 = default;
V col_1389 = default;
{ V _t1385 = ListOf(_a1381);
{ V _t1386 = GetIdx(_t1385, 0D);
a_1387 = _t1386; }
{ V _t1388 = GetIdx(_t1385, 1D);
col_1389 = _t1388; }
}
return ((V)(l_1378.S(string.Concat("<path d=\"M0 0Q-2.4 -3.4 0 -7.6Q2.4 -3.4 0 0Z\" fill=\"", ToStr(col_1389), "\" stroke=\"#d26a94\" stroke-width=\"0.25\" transform=\"rotate(", ToStr(a_1387), ")\"/>")).Str));
}, 1, "", true));
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, q_1377)), ") scale(", ToStr(Call(n4_20, V.Undef, ((V)((ToNum(k_1334) * ToNum(s_1375)))))), ")\"><g>", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-3")), ((V)("3")), ((V)("-3"))), ((V)(9D)))), l_1378.Str, "<circle cy=\"-1.4\" r=\"1.3\" fill=\"#ffd23a\"/></g></g>")));
return default;
}, 3, "", true);
f_1336.V(Add(Call(lotus_1339, V.Undef, ((V)(22D)), ((V)(10D)), ((V)(1D))), Call(lotus_1339, V.Undef, ((V)((-30D))), ((V)(14D)), ((V)(0.85)))));
InvokeC(Arr(Arr(((V)((-50D))), ((V)((-18D)))), Arr(((V)((-46D))), ((V)((-24D)))), Arr(((V)((-53D))), ((V)((-12D)))), Arr(((V)(44D)), ((V)((-26D))))), "forEach", ref _mc1350[70], Fn((V _arrowThis1404, int _argc1392, V _a1394, V i_1398, V _a1396, V _a1397, V[] _rest1393) => {
V b0_1405 = default;
double h_1406 = 0;
V x_1401 = default;
V z_1403 = default;
{ V _t1399 = ListOf(_a1394);
{ V _t1400 = GetIdx(_t1399, 0D);
x_1401 = _t1400; }
{ V _t1402 = GetIdx(_t1399, 1D);
z_1403 = _t1402; }
}
b0_1405 = Call(p_1333, V.Undef, x_1401, ((V)(4D)), z_1403);
h_1406 = ((30D + (ToNum(i_1398) * 4D)) * ToNum(k_1334));
f_1336.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, b0_1405)), ")\"><g>", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-3")), ((V)("4")), ((V)("-3"))), ((V)((3.6 + (ToNum(i_1398) * 0.4)))), ((V)((-ToNum(i_1398)))))), "<path d=\"M0 0Q", ToStr(Call(f1_17, V.Undef, ((V)((2D * ToNum(k_1334)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-h_1406) * 0.5))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((1D * ToNum(k_1334)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((-h_1406))))), "\" stroke=\"#5a8a3a\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.8 * ToNum(k_1334)))))), "\" fill=\"none\"/><rect x=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.2 * ToNum(k_1334)))))), "\" y=\"", ToStr(Call(f1_17, V.Undef, ((V)(((-h_1406) * 0.92))))), "\" width=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.8 * ToNum(k_1334)))))), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)((7D * ToNum(k_1334)))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.9 * ToNum(k_1334)))))), "\" fill=\"#7a4a26\"/><path d=\"M0 0Q", ToStr(Call(f1_17, V.Undef, ((V)(((-4D) * ToNum(k_1334)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-h_1406) * 0.4))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-6D) * ToNum(k_1334)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-h_1406) * 0.6))))), "\" stroke=\"#6fa84a\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.9 * ToNum(k_1334)))))), "\" fill=\"none\"/></g></g>"));
return default;
}, 2, "", true));
RR_1340 = Call(rng_19, V.Undef, ((V)("tuft")));
Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis1414, int _argc1407, V i_1413, V _a1410, V _a1411, V _a1412, V[] _rest1408) => {
MC[] _mc1425 = _mc;
double t_1415 = 0;
V b0_1416 = default;
t_1415 = ((((ToNum(i_1413) / 9D) * 2D) * PI_34) + 0.4);
if ((FdLibm.Sin(t_1415) < (-0.8))) {
return default;
}
b0_1416 = Call(p_1333, V.Undef, ((V)(((RX_1178 + 4D) * FdLibm.Cos(t_1415)))), ((V)(6D)), ((V)(((RZ_1179 + 4D) * FdLibm.Sin(t_1415)))));
f_1336.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, b0_1416)), ") scale(", ToStr(Call(n4_20, V.Undef, k_1334)), ")\">", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis1424, int _argc1417, V j_1423, V _a1420, V _a1421, V _a1422, V[] _rest1418) => {
return ((V)(string.Concat("<path d=\"M0 0Q", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(j_1423) - 2D) * 1.2))))), " -3 ", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(j_1423) - 2D) * 2.2))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-5D) - (ToNum(Call(RR_1340, V.Undef)) * 3D)))))), "\" stroke=\"", (NumTruthy((ToNum(j_1423) % 2D)) ? "#5f9a3e" : "#7ab854"), "\" stroke-width=\"0.7\" fill=\"none\"/>")));
}, 1, "", true)), "join", ref _mc1425[71], ((V)("")))), "</g>"));
return default;
}, 1, "", true));
return Lit(ref _sh[46], _ln[46], defs_1337, ((V)(f_1336.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1333, V.Undef, ((V)(((-RX_1178) - 8D))), ((V)(0D)), ((V)(((-RZ_1179) - 8D)))), Call(p_1333, V.Undef, ((V)((RX_1178 + 8D))), ((V)(0D)), ((V)((RZ_1179 + 8D)))), Call(p_1333, V.Undef, ((V)(((-RX_1178) - 8D))), ((V)(0D)), ((V)((RZ_1179 + 8D)))), Call(p_1333, V.Undef, ((V)((RX_1178 + 8D))), ((V)(0D)), ((V)(((-RZ_1179) - 8D)))), Call(p_1333, V.Undef, ((V)(0D)), ((V)(52D)), ((V)((-54D)))), Call(p_1333, V.Undef, ((V)((-52D))), ((V)(42D)), ((V)((-18D))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1200[123]);
return D_1184;
return default;
}, 1, "", true), ref _ic383[124]);
SetC(N_33, "lapPool", Fn((V _arrowThis1433, int _argc1426, V S_1432, V _a1429, V _a1430, V _a1431, V[] _rest1427) => {
IC[] _ic1453 = _ic;
double HX_1434 = 0;
double HZ_1435 = 0;
double IX_1436 = 0;
double IZ_1437 = 0;
double BH_1438 = 0;
double CY_1439 = 0;
double WY_1440 = 0;
V TRV_1441 = default;
V D_1442 = default;
V WAT_1443 = default;
V mkW_1444 = default;
HX_1434 = 90D;
HZ_1435 = 34D;
IX_1436 = 82D;
IZ_1437 = 26D;
BH_1438 = 16D;
CY_1439 = 19D;
WY_1440 = 15D;
TRV_1441 = ((V)("#e9dfc9"));
D_1442 = Lit(ref _sh[51], _ln[51], ((V)(190D)), ((V)(80D)), Arr(Lit(ref _sh[47], _ln[47], ((V)((-52D))), ((V)((-6D))), ((V)(WY_1440))), Lit(ref _sh[48], _ln[48], ((V)((-14D))), ((V)(7D)), ((V)(WY_1440))), Lit(ref _sh[49], _ln[49], ((V)(22D)), ((V)((-6D))), ((V)(WY_1440))), Lit(ref _sh[50], _ln[50], ((V)(66D)), ((V)(4D)), ((V)(17.5)))));
SetC(D_1442, "build", Fn((V _arrowThis1452, int _argc1445, V P_1451, V _a1448, V _a1449, V _a1450, V[] _rest1446) => {
return Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((2D * HX_1434))), ((V)(BH_1438)), ((V)((2D * HZ_1435))), ((V)("#d4c7ac")), Call(cer_31, V.Undef, Lit(ref _sh[52], _ln[52], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(BH_1438)), ((V)(((IZ_1437 + HZ_1435) / 2D))), ((V)(((2D * HX_1434) + 1D))), ((V)(3D)), ((V)(((HZ_1435 - IZ_1437) + 1D))), TRV_1441, Call(cer_31, V.Undef, Lit(ref _sh[53], _ln[53], ((V)(1.4))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(BH_1438)), ((V)(((-(IZ_1437 + HZ_1435)) / 2D))), ((V)(((2D * HX_1434) + 1D))), ((V)(3D)), ((V)(((HZ_1435 - IZ_1437) + 1D))), TRV_1441, Call(cer_31, V.Undef, Lit(ref _sh[54], _ln[54], ((V)(1.4))))), Call(box_12, V.Undef, ((V)(((-(IX_1436 + HX_1434)) / 2D))), ((V)(BH_1438)), ((V)(0D)), ((V)(((HX_1434 - IX_1436) + 1D))), ((V)(3D)), ((V)((2D * IZ_1437))), TRV_1441, Call(cer_31, V.Undef, Lit(ref _sh[55], _ln[55], ((V)(1D))))), Call(box_12, V.Undef, ((V)(((IX_1436 + HX_1434) / 2D))), ((V)(BH_1438)), ((V)(0D)), ((V)(((HX_1434 - IX_1436) + 1D))), ((V)(3D)), ((V)((2D * IZ_1437))), TRV_1441, Call(cer_31, V.Undef, Lit(ref _sh[56], _ln[56], ((V)(1D))))));
}, 1, "", true), ref _ic1453[125]);
WAT_1443 = V.Null;
mkW_1444 = Fn((V _arrowThis1461, int _argc1454, V p_1460, V _a1457, V _a1458, V _a1459, V[] _rest1455) => {
MC[] _mc1474 = _mc;
IC[] _ic1491 = _ic;
V lanes_1462 = default;
V shelf_1463 = default;
V tiles_1464 = default;
V rope_1465 = default;
if (Truthy(WAT_1443)) {
return WAT_1443;
}
lanes_1462 = InvokeC(InvokeC(Arr(((V)((-13D))), ((V)(13D))), "map", ref _mc1474[72], Fn((V _arrowThis1473, int _argc1466, V z_1472, V _a1469, V _a1470, V _a1471, V[] _rest1467) => {
return ((V)(string.Concat("<rect x=\"", NumStr(((-IX_1436) + 8D)), "\" y=\"", NumStr((ToNum(z_1472) - 1.2)), "\" width=\"", NumStr(((2D * IX_1436) - 48D)), "\" height=\"2.4\" fill=\"#16467e\" opacity=\"0.6\"/><rect x=\"", NumStr(((-IX_1436) + 6D)), "\" y=\"", NumStr((ToNum(z_1472) - 4D)), "\" width=\"1.6\" height=\"8\" fill=\"#16467e\" opacity=\"0.6\"/><rect x=\"", NumStr((IX_1436 - 42D)), "\" y=\"", NumStr((ToNum(z_1472) - 4D)), "\" width=\"1.6\" height=\"8\" fill=\"#16467e\" opacity=\"0.6\"/>")));
}, 1, "", true)), "join", ref _mc1474[73], ((V)("")));
shelf_1463 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"46\" y=\"", NumStr((-IZ_1437)), "\" width=\"", NumStr((IX_1436 - 46D)), "\" height=\"", NumStr((2D * IZ_1437)), "\" fill=\"#c9f2fa\" opacity=\"0.55\"/><path d=\"M46 ", NumStr((-IZ_1437)), "V", NumStr(IZ_1437), "\" stroke=\"#ffffff\" stroke-width=\"1.2\" opacity=\"0.7\"/>")).V(InvokeC(InvokeC(Arr(((V)((-12D))), ((V)(12D))), "map", ref _mc1474[74], Fn((V _arrowThis1482, int _argc1475, V x_1481, V _a1478, V _a1479, V _a1480, V[] _rest1476) => {
return ((V)(string.Concat("<ellipse cx=\"", NumStr(((ToNum(x_1481) * 4D) - 20D)), "\" cy=\"", NumStr(((-IZ_1437) + 2D)), "\" rx=\"5\" ry=\"2.2\" fill=\"#fff8d0\" opacity=\"0.7\" filter=\"url(#w7m)\"/>")));
}, 1, "", true)), "join", ref _mc1474[75], ((V)("")))).End()));
tiles_1464 = ((V)(string.Concat("<rect x=\"", NumStr((-IX_1436)), "\" y=\"", NumStr((-IZ_1437)), "\" width=\"", NumStr((2D * IX_1436)), "\" height=\"", NumStr((2D * IZ_1437)), "\" fill=\"url(#k7tile)\" opacity=\"0.35\"/>")));
rope_1465 = InvokeC(Call(rep_18, V.Undef, ((V)(34D)), Fn((V _arrowThis1490, int _argc1483, V i_1489, V _a1486, V _a1487, V _a1488, V[] _rest1484) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_17, V.Undef, ((V)((((-IX_1436) + 4D) + (ToNum(i_1489) * 3.5)))))), "\" cy=\"0\" r=\"1.25\" fill=\"", ToStr(GetIdx(Arr(((V)("#e8343c")), ((V)("#ffffff")), ((V)("#1f5fb8"))), (System.Math.Floor((ToNum(i_1489) / 3D)) % 3D))), "\" stroke=\"#0a2a4a\" stroke-width=\"0.2\"/>")));
}, 1, "", true)), "join", ref _mc1474[76], ((V)("")));
WAT_1443 = Call(water_68, V.Undef, p_1460, Lit(ref _sh[60], _ln[60], Lit(ref _sh[57], _ln[57], ((V)(IX_1436)), ((V)(IZ_1437)), ((V)(1.5))), ((V)(WY_1440)), Lit(ref _sh[59], _ln[59], ((V)(CY_1439)), Lit(ref _sh[58], _ln[58], ((V)(IX_1436)), ((V)(IZ_1437)), ((V)(1.5)))), GetC(WP_63, "pool", ref _ic1491[126]), ((V)(1D)), Add(Add(tiles_1464, lanes_1462), shelf_1463), ((V)(string.Concat("<g>", ToStr(Call(atV_42, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)("0 0.6")), ((V)("0 0"))), ((V)(3.4)))), ToStr(rope_1465), "</g>"))), Arr(Arr(((V)((-40D))), ((V)((-10D))), ((V)(9D)), ((V)(3.2)), ((V)(0D))), Arr(((V)(12D)), ((V)(12D)), ((V)(8D)), ((V)(3.6)), ((V)((-1.6)))), Arr(((V)(64D)), ((V)((-4D))), ((V)(7D)), ((V)(2.8)), ((V)((-0.8))))), ((V)(9D))));
return WAT_1443;
return default;
}, 1, "", true);
SetC(D_1442, "layers", Arr(Lit(ref _sh[71], _ln[71], Fn((V _arrowThis1499, int _argc1492, V P_1498, V _a1495, V _a1496, V _a1497, V[] _rest1493) => {
MC[] _mc1515 = _mc;
V AL_1500 = default;
V o_1501 = default;
AL_1500 = ((V)("#f4f4f0"));
o_1501 = Arr();
InvokeC(Arr(Arr(((V)(56D)), ((V)((-5.6)))), Arr(((V)(56D)), ((V)(5.6))), Arr(((V)(75D)), ((V)((-5.6)))), Arr(((V)(75D)), ((V)(5.6)))), "forEach", ref _mc1515[78], Fn((V _arrowThis1513, int _argc1502, V _a1504, V _a1505, V _a1506, V _a1507, V[] _rest1503) => {
MC[] _mc1514 = _mc;
V x_1510 = default;
V z_1512 = default;
{ V _t1508 = ListOf(_a1504);
{ V _t1509 = GetIdx(_t1508, 0D);
x_1510 = _t1509; }
{ V _t1511 = GetIdx(_t1508, 1D);
z_1512 = _t1511; }
}
return PushC(o_1501, ref _mc1514[77], Call(box_12, V.Undef, x_1510, ((V)((WY_1440 - 0.4))), z_1512, ((V)(1.4)), ((V)(2.2)), ((V)(1.4)), AL_1500, Call(mt_29, V.Undef, Lit(ref _sh[61], _ln[61], ((V)(0.4))))));
}, 1, "", true));
InvokeC(o_1501, "push", ref _mc1515[79], Call(prismZ_16, V.Undef, ((V)((-7D))), ((V)(7D)), Arr(Arr(((V)(53D)), ((V)(16.4))), Arr(((V)(77D)), ((V)(16.4))), Arr(((V)(77D)), ((V)(17.6))), Arr(((V)(62D)), ((V)(17.6))), Arr(((V)(56.6)), ((V)(25.6))), Arr(((V)(54.8)), ((V)(25D)))), AL_1500, Call(mt_29, V.Undef, Lit(ref _sh[62], _ln[62], ((V)(1D))))), Call(prismZ_16, V.Undef, ((V)((-6.3))), ((V)(6.3)), Arr(Arr(((V)(61.8)), ((V)(17.4))), Arr(((V)(76.4)), ((V)(17.4))), Arr(((V)(76.4)), ((V)(19.8))), Arr(((V)(62.8)), ((V)(19.8))), Arr(((V)(57.8)), ((V)(26.8))), Arr(((V)(56.2)), ((V)(25.8)))), ((V)("#f0e9da")), Lit(ref _sh[63], _ln[63], ((V)("fab")), ((V)(1D)))), Call(ball_14, V.Undef, ((V)(58.8)), ((V)(26.2)), ((V)(0D)), ((V)(3.4)), ((V)("#2f86c8")), Lit(ref _sh[64], _ln[64], ((V)("fab")), ((V)(1D)), ((V)(0.7)), ((V)(0.75)), ((V)(1.7)), ((V)(4D)), ((V)(12D)))));
Invoke(o_1501, "push", Call(cyl_13, V.Undef, ((V)(79D)), ((V)((WY_1440 - 0.4))), ((V)((-19D))), ((V)(0.8)), ((V)(38D)), AL_1500, Call(mt_29, V.Undef, Lit(ref _sh[65], _ln[65], ((V)(8D))))), Call(cyl_13, V.Undef, ((V)(79D)), ((V)((WY_1440 + 34D))), ((V)((-19D))), ((V)(17D)), ((V)(5D)), ((V)("#f2ece0")), Lit(ref _sh[66], _ln[66], ((V)("fab")), ((V)(1D)), ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.2)), ((V)(0D)), ((V)(0.96))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.06)))))), Call(cyl_13, V.Undef, ((V)(79D)), ((V)((WY_1440 + 38.6))), ((V)((-19D))), ((V)(1.2)), ((V)(1.6)), AL_1500, Call(mt_29, V.Undef, Lit(ref _sh[67], _ln[67], ((V)(8D))))), Call(cyl_13, V.Undef, ((V)(68D)), ((V)((WY_1440 - 0.4))), ((V)((-14D))), ((V)(3.6)), ((V)(1.2)), ((V)("#f2ece0")), Call(cer_31, V.Undef, Lit(ref _sh[68], _ln[68], ((V)(14D))))), Call(cyl_13, V.Undef, ((V)(68D)), ((V)((WY_1440 + 0.8))), ((V)((-14D))), ((V)(0.6)), ((V)(5D)), AL_1500, Call(mt_29, V.Undef, Lit(ref _sh[69], _ln[69], ((V)(6D))))), Call(cyl_13, V.Undef, ((V)(68D)), ((V)((WY_1440 + 5.8))), ((V)((-14D))), ((V)(4D)), ((V)(0.8)), AL_1500, Call(mt_29, V.Undef, Lit(ref _sh[70], _ln[70], ((V)(14D))))));
return o_1501;
return default;
}, 1, "build", true), Fn((V _arrowThis1524, int _argc1516, V p_1522, V s_1523, V _a1520, V _a1521, V[] _rest1517) => {
MC[] _mc1542 = _mc;
IC[] _ic1528 = _ic;
V W_1525 = default;
double k_1526 = 0;
V back_1527 = default;
W_1525 = Call(mkW_1444, V.Undef, p_1522);
k_1526 = ((ToNum(CallT(p_1522, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))).Get(1)) - ToNum(CallT(p_1522, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D))).Get(1))) / ToNum(GetC(X_9, "CA", ref _ic1528[127])));
back_1527 = ((V)(string.Concat(string.Concat("<path d=\"", ToStr(Call(quad_56, V.Undef, p_1522, Arr(((V)((-IX_1436))), ((V)(CY_1439)), ((V)((-IZ_1437)))), Arr(((V)(IX_1436)), ((V)(CY_1439)), ((V)((-IZ_1437)))), Arr(((V)(IX_1436)), ((V)((WY_1440 - 0.5))), ((V)((-IZ_1437)))), Arr(((V)((-IX_1436))), ((V)((WY_1440 - 0.5))), ((V)((-IZ_1437)))))), "\" fill=\"#d9eef2\"/><g transform=\"", ToStr(Call(plane_23, V.Undef, p_1522, ((V)(((-IZ_1437) + 0.05))), ((V)((CY_1439 - 0.6))), ((V)((-IX_1436))))), "\"><rect x=\"0\" y=\"0\" width=\"", NumStr((2D * IX_1436)), "\" height=\"2.6\" fill=\"url(#k7mos)\"/></g>"), string.Concat("<path d=\"", ToStr(Call(quad_56, V.Undef, p_1522, Arr(((V)((-IX_1436))), ((V)(CY_1439)), ((V)((-IZ_1437)))), Arr(((V)((-IX_1436))), ((V)(CY_1439)), ((V)(IZ_1437))), Arr(((V)((-IX_1436))), ((V)((WY_1440 - 0.5))), ((V)(IZ_1437))), Arr(((V)((-IX_1436))), ((V)((WY_1440 - 0.5))), ((V)((-IZ_1437)))))), "\" fill=\"#c3dfe6\"/><g transform=\"", ToStr(Call(planeX_24, V.Undef, p_1522, ((V)(((-IX_1436) + 0.05))), ((V)((CY_1439 - 0.6))), ((V)((-IZ_1437))))), "\"><rect x=\"0\" y=\"0\" width=\"", NumStr((2D * IZ_1437)), "\" height=\"2.6\" fill=\"url(#k7mos)\"/></g>"))));
return ((V)(JsStrBuf.Begin().S(string.Concat("<g clip-path=\"url(#k7rim)\">", ToStr(back_1527), "</g>")).V(GetC(W_1525, "svg", ref _ic1528[128])).V(s_1523).V(InvokeC(Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis1536, int _argc1529, V i_1535, V _a1532, V _a1533, V _a1534, V[] _rest1530) => {
double a0_1537 = 0;
double a1_1538 = 0;
V A_1539 = default;
V Bq_1540 = default;
V T_1541 = default;
if (NumTruthy((ToNum(i_1535) % 2D))) {
return ((V)(""));
}
a0_1537 = (((ToNum(i_1535) / 8D) * 2D) * PI_34);
a1_1538 = (a0_1537 + (PI_34 / 4D));
A_1539 = Call(p_1522, V.Undef, ((V)((79D + (16.6 * FdLibm.Cos(a0_1537))))), ((V)((WY_1440 + 34.2))), ((V)(((-19D) + (16.6 * FdLibm.Sin(a0_1537))))));
Bq_1540 = Call(p_1522, V.Undef, ((V)((79D + (16.6 * FdLibm.Cos(a1_1538))))), ((V)((WY_1440 + 34.2))), ((V)(((-19D) + (16.6 * FdLibm.Sin(a1_1538))))));
T_1541 = Call(p_1522, V.Undef, ((V)(79D)), ((V)((WY_1440 + 39D))), ((V)((-19D))));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(P2_21, V.Undef, T_1541)), "L", ToStr(Call(P2_21, V.Undef, A_1539)), "L", ToStr(Call(P2_21, V.Undef, Bq_1540)), "Z\" fill=\"#2f86c8\" opacity=\"0.85\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1542[80], ((V)("")))).V(Call(Fn((V _arrowThis1549, int _argc1543, V _a1545, V _a1546, V _a1547, V _a1548, V[] _rest1544) => {
V q_1550 = default;
q_1550 = Call(p_1522, V.Undef, ((V)(68D)), ((V)((WY_1440 + 6.6))), ((V)((-14D))));
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, q_1550)), ") scale(", ToStr(Call(n4_20, V.Undef, ((V)(k_1526)))), ")\"><path d=\"M-1.6 -5H1.6L1.1 0H-1.1Z\" fill=\"#8fe0f0\" opacity=\"0.8\"/><path d=\"M-1.4 -3.4H1.4L1.1 0H-1.1Z\" fill=\"#ff9a3a\"/><circle cx=\"1.4\" cy=\"-5\" r=\"0.9\" fill=\"#ffd23a\"/></g>")));
return default;
}, 0, "", true), V.Undef)).End()));
return default;
}, 2, "wrap", true))), ref _ic1453[129]);
SetC(D_1442, "fx", Fn((V _arrowThis1558, int _argc1551, V c_1557, V _a1554, V _a1555, V _a1556, V[] _rest1552) => {
MC[] _mc1578 = _mc;
IC[] _ic1564 = _ic;
V p_1559 = default;
V k_1560 = default;
V W_1561 = default;
JsStrBuf f_1562 = null;
V defs_1563 = default;
p_1559 = GetC(c_1557, "p", ref _ic1564[130]);
k_1560 = GetC(c_1557, "k", ref _ic1564[131]);
W_1561 = Call(mkW_1444, V.Undef, p_1559);
f_1562 = new JsStrBuf("");
defs_1563 = ((V)(JsStrBuf.Begin().V(Add(Add(WDEF_69, FDEF_72), GetC(W_1561, "defs", ref _ic1564[132]))).S(string.Concat("<clipPath id=\"k7rim\"><path d=\"", ToStr(Call(sp_55, V.Undef, p_1559, Call(rrPts_52, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(IX_1436)), ((V)(IZ_1437)), ((V)(1.5))), ((V)(CY_1439)))), "\"/></clipPath>")).S(string.Concat("<pattern id=\"k7mos\" width=\"2.6\" height=\"2.6\" patternUnits=\"userSpaceOnUse\"><rect width=\"2.6\" height=\"2.6\" fill=\"#1f6fb0\"/><rect x=\"0.15\" y=\"0.15\" width=\"1.1\" height=\"1.1\" fill=\"#2f8fd0\"/><rect x=\"1.35\" y=\"1.35\" width=\"1.1\" height=\"1.1\" fill=\"#4fb0e8\"/><rect x=\"1.35\" y=\"0.15\" width=\"1.1\" height=\"1.1\" fill=\"#1a5f9a\"/></pattern>", "")).S(string.Concat("<pattern id=\"k7tile\" width=\"6\" height=\"6\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0H6M0 0V6\" stroke=\"#ffffff\" stroke-width=\"0.4\"/></pattern>", "")).End()));
InvokeC(Arr(Arr(((V)((-60D))), ((V)((-8D)))), Arr(((V)((-20D))), ((V)(10D))), Arr(((V)(20D)), ((V)((-14D)))), Arr(((V)(52D)), ((V)(6D))), Arr(((V)((-40D))), ((V)(14D)))), "forEach", ref _mc1578[81], Fn((V _arrowThis1577, int _argc1565, V _a1567, V i_1571, V _a1569, V _a1570, V[] _rest1566) => {
V x_1574 = default;
V z_1576 = default;
{ V _t1572 = ListOf(_a1567);
{ V _t1573 = GetIdx(_t1572, 0D);
x_1574 = _t1573; }
{ V _t1575 = GetIdx(_t1572, 1D);
z_1576 = _t1575; }
}
return ((V)(f_1562.V(Call(smoke_77, V.Undef, Call(p_1559, V.Undef, x_1574, ((V)(WY_1440)), z_1576), k_1560, Lit(ref _sh[72], _ln[72], ((V)(JsStrBuf.Begin().S("st").V(i_1571).End())), ((V)(3D)), ((V)(26D)), ((V)("#ffffff")), ((V)(0.32)), ((V)((5D + (ToNum(i_1571) * 0.6)))), ((V)(2D)), ((V)(8D)), ((V)(10D)), ((V)((-ToNum(i_1571))))))).Str));
}, 2, "", true));
InvokeC(Arr(((V)((-72D))), ((V)((-62D)))), "forEach", ref _mc1578[85], Fn((V _arrowThis1586, int _argc1579, V x_1585, V _a1582, V _a1583, V _a1584, V[] _rest1580) => {
MC[] _mc1595 = _mc;
return ((V)(f_1562.V(Call(tube_60, V.Undef, InvokeC(InvokeC(Call(curve_61, V.Undef, Arr(x_1585, ((V)((CY_1439 + 0.5))), ((V)((IZ_1437 + 6D)))), Arr(x_1585, ((V)((CY_1439 + 14D))), ((V)((IZ_1437 + 6D)))), Arr(x_1585, ((V)((CY_1439 + 10D))), ((V)((IZ_1437 - 1D)))), ((V)(8D))), "concat", ref _mc1595[83], InvokeC(Call(curve_61, V.Undef, Arr(x_1585, ((V)((CY_1439 + 10D))), ((V)((IZ_1437 - 1D)))), Arr(x_1585, ((V)((CY_1439 + 6D))), ((V)((IZ_1437 - 4D)))), Arr(x_1585, ((V)(4D)), ((V)((IZ_1437 - 4D)))), ((V)(5D))), "slice", ref _mc1595[82], ((V)(1D)))), "map", ref _mc1595[84], Fn((V _arrowThis1594, int _argc1587, V q_1593, V _a1590, V _a1591, V _a1592, V[] _rest1588) => {
return CallSpread1(p_1559, V.Undef, q_1593);
}, 1, "", true)), ((V)(1.5)), k_1560, ((V)("#cfd6dc")))).Str));
}, 1, "", true));
return Lit(ref _sh[73], _ln[73], defs_1563, ((V)(f_1562.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1559, V.Undef, ((V)((-HX_1434))), ((V)(0D)), ((V)((-HZ_1435)))), Call(p_1559, V.Undef, ((V)(HX_1434)), ((V)(0D)), ((V)(HZ_1435))), Call(p_1559, V.Undef, ((V)((-HX_1434))), ((V)(CY_1439)), ((V)(HZ_1435))), Call(p_1559, V.Undef, ((V)(HX_1434)), ((V)(CY_1439)), ((V)((-HZ_1435)))), Call(p_1559, V.Undef, ((V)((-HX_1434))), ((V)(50D)), ((V)((-HZ_1435)))), Call(p_1559, V.Undef, ((V)(HX_1434)), ((V)(46D)), ((V)((-HZ_1435)))), Call(p_1559, V.Undef, ((V)((-72D))), ((V)((CY_1439 + 15D))), ((V)((IZ_1437 + 6D))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1453[133]);
return D_1442;
return default;
}, 1, "", true), ref _ic383[134]);
SetC(N_33, "lagoon", Fn((V _arrowThis1603, int _argc1596, V S_1602, V _a1599, V _a1600, V _a1601, V[] _rest1597) => {
IC[] _ic1626 = _ic;
double IX_1604 = 0;
double IZ0_1605 = 0;
double IZ1_1606 = 0;
double H_1607 = 0;
double WY_1608 = 0;
V ST_1609 = default;
V ST2_1610 = default;
V ROCK_1611 = default;
V TEAK_1612 = default;
V LIME_1613 = default;
V D_1614 = default;
V WAT_1615 = default;
V SH_1616 = default;
V mkW_1617 = default;
IX_1604 = 90D;
IZ0_1605 = (-52D);
IZ1_1606 = 55D;
H_1607 = 30D;
WY_1608 = 29.3;
ST_1609 = ((V)("#3d434a"));
ST2_1610 = ((V)("#4a5058"));
ROCK_1611 = Arr(((V)("#5f5a52")), ((V)("#6e685e")), ((V)("#585248")), ((V)("#7a7266")));
TEAK_1612 = ((V)("#8a5a34"));
LIME_1613 = ((V)("#e9e1d0"));
D_1614 = Lit(ref _sh[79], _ln[79], ((V)(214D)), ((V)(124D)), Arr(Lit(ref _sh[74], _ln[74], ((V)(34D)), ((V)((-26D))), ((V)((WY_1608 + 1.4)))), Lit(ref _sh[75], _ln[75], ((V)(50D)), ((V)((-26D))), ((V)((WY_1608 + 1.4)))), Lit(ref _sh[76], _ln[76], ((V)(66D)), ((V)((-26D))), ((V)((WY_1608 + 1.4)))), Lit(ref _sh[77], _ln[77], ((V)((-10D))), ((V)(20D)), ((V)(WY_1608))), Lit(ref _sh[78], _ln[78], ((V)(20D)), ((V)(30D)), ((V)(WY_1608)))));
SetC(D_1614, "build", Fn((V _arrowThis1625, int _argc1618, V P_1624, V _a1621, V _a1622, V _a1623, V[] _rest1619) => {
return Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(((2D * IX_1604) + 12D))), ((V)(2D)), ((V)(((IZ1_1606 - IZ0_1605) + 6D))), ((V)("#24303a")), Call(pt_32, V.Undef, Lit(ref _sh[80], _ln[80], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((IZ0_1605 - 3D))), ((V)(((2D * IX_1604) + 12D))), ((V)(H_1607)), ((V)(6D)), ST_1609, Call(pt_32, V.Undef, Lit(ref _sh[81], _ln[81], ((V)(1.5))))), Call(box_12, V.Undef, ((V)(((-IX_1604) - 3D))), ((V)(0D)), ((V)(1.5)), ((V)(6D)), ((V)(H_1607)), ((V)(((IZ1_1606 - IZ0_1605) + 3D))), ST_1609, Call(pt_32, V.Undef, Lit(ref _sh[82], _ln[82], ((V)(1.5))))), Call(box_12, V.Undef, ((V)((IX_1604 + 3D))), ((V)(0D)), ((V)(1.5)), ((V)(6D)), ((V)((H_1607 - 0.9))), ((V)(((IZ1_1606 - IZ0_1605) + 3D))), ((V)("#2c3238")), Call(cer_31, V.Undef, Lit(ref _sh[83], _ln[83], ((V)(0.6))))), Call(box_12, V.Undef, ((V)((IX_1604 + 12D))), ((V)(0D)), ((V)(1.5)), ((V)(12D)), ((V)(9D)), ((V)(((IZ1_1606 - IZ0_1605) + 9D))), ST2_1610, Call(pt_32, V.Undef, Lit(ref _sh[84], _ln[84], ((V)(1.5))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((IZ1_1606 + 1.5))), ((V)(((2D * IX_1604) + 12D))), ((V)(1.8)), ((V)(3D)), ((V)("#1c2026")), Call(mt_29, V.Undef, Lit(ref _sh[85], _ln[85], ((V)(0.6))))), Call(box_12, V.Undef, ((V)(((-IX_1604) - 3D))), ((V)(H_1607)), ((V)(1.5)), ((V)(7D)), ((V)(1.4)), ((V)(((IZ1_1606 - IZ0_1605) + 4D))), ((V)("#5a6068")), Call(pt_32, V.Undef, Lit(ref _sh[86], _ln[86], ((V)(0.6))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(H_1607)), ((V)((IZ0_1605 - 3D))), ((V)(((2D * IX_1604) + 12D))), ((V)(1.4)), ((V)(7D)), ((V)("#5a6068")), Call(pt_32, V.Undef, Lit(ref _sh[87], _ln[87], ((V)(0.6))))));
}, 1, "", true), ref _ic1626[135]);
WAT_1615 = V.Null;
SH_1616 = Lit(ref _sh[88], _ln[88], Arr(Arr(((V)((-IX_1604))), ((V)(IZ0_1605))), Arr(((V)((IX_1604 + 6D))), ((V)(IZ0_1605))), Arr(((V)((IX_1604 + 6D))), ((V)(IZ1_1606))), Arr(((V)((-IX_1604))), ((V)(IZ1_1606)))));
mkW_1617 = Fn((V _arrowThis1634, int _argc1627, V p_1633, V _a1630, V _a1631, V _a1632, V[] _rest1628) => {
MC[] _mc1644 = _mc;
IC[] _ic1653 = _ic;
V floor_1635 = default;
if (Truthy(WAT_1615)) {
return WAT_1615;
}
floor_1635 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"", NumStr((-IX_1604)), "\" y=\"", NumStr(IZ0_1605), "\" width=\"", NumStr(((2D * IX_1604) + 6D)), "\" height=\"", NumStr((IZ1_1606 - IZ0_1605)), "\" fill=\"url(#k7lg)\" opacity=\"0.4\"/><rect x=\"18\" y=\"", NumStr(IZ0_1605), "\" width=\"64\" height=\"16\" fill=\"#1a4a5a\" opacity=\"0.5\"/>", ToStr(InvokeC(InvokeC(Arr(((V)(34D)), ((V)(50D)), ((V)(66D))), "map", ref _mc1644[86], Fn((V _arrowThis1643, int _argc1636, V x_1642, V _a1639, V _a1640, V _a1641, V[] _rest1637) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Add(x_1642, ((V)(1D)))), "\" cy=\"-24\" rx=\"4.6\" ry=\"4.6\" fill=\"#0a3a4a\" opacity=\"0.55\"/>")));
}, 1, "", true)), "join", ref _mc1644[87], ((V)("")))))).V(InvokeC(InvokeC(Arr(((V)((-40D))), ((V)(0D)), ((V)(40D))), "map", ref _mc1644[88], Fn((V _arrowThis1652, int _argc1645, V x_1651, V _a1648, V _a1649, V _a1650, V[] _rest1646) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(x_1651), "\" cy=\"", NumStr((IZ0_1605 + 3D)), "\" rx=\"7\" ry=\"2.4\" fill=\"#d8fbff\" opacity=\"0.6\" filter=\"url(#w7m)\"/>")));
}, 1, "", true)), "join", ref _mc1644[89], ((V)("")))).End()));
WAT_1615 = Call(water_68, V.Undef, p_1633, Lit(ref _sh[90], _ln[90], SH_1616, ((V)(WY_1608)), Lit(ref _sh[89], _ln[89], Arr(Arr(((V)((-IX_1604))), ((V)((H_1607 + 1.4))), ((V)(IZ0_1605))), Arr(((V)((IX_1604 + 6D))), ((V)((H_1607 + 1.4))), ((V)(IZ0_1605))), Arr(((V)((IX_1604 + 6D))), ((V)(WY_1608)), ((V)(IZ0_1605))), Arr(((V)((IX_1604 + 6D))), ((V)(WY_1608)), ((V)(IZ1_1606))), Arr(((V)((-IX_1604))), ((V)((WY_1608 + 0.5))), ((V)(IZ1_1606))), Arr(((V)((-IX_1604))), ((V)((H_1607 + 1.4))), ((V)((IZ1_1606 - 1D)))))), GetC(WP_63, "lagoon", ref _ic1653[136]), ((V)(1.2)), floor_1635, ((V)(1D)), Arr(Arr(((V)((-64D))), ((V)((-30D))), ((V)(12D)), ((V)(1.5)), ((V)(0D))), Arr(((V)((-58D))), ((V)((-28D))), ((V)(10D)), ((V)(1.8)), ((V)((-0.6)))), Arr(((V)((-70D))), ((V)((-26D))), ((V)(8D)), ((V)(1.3)), ((V)((-0.3)))), Arr(((V)(34D)), ((V)((-26D))), ((V)(9D)), ((V)(3D)), ((V)((-0.4)))), Arr(((V)(50D)), ((V)((-26D))), ((V)(9D)), ((V)(3.2)), ((V)((-1.4)))), Arr(((V)(66D)), ((V)((-26D))), ((V)(9D)), ((V)(2.8)), ((V)((-2.2)))), Arr(((V)(42D)), ((V)((-22D))), ((V)(6D)), ((V)(3D)), ((V)((-1D)))), Arr(((V)((-6D))), ((V)(18D)), ((V)(9D)), ((V)(3.4)), ((V)((-2D))))), ((V)(10D))));
return WAT_1615;
return default;
}, 1, "", true);
SetC(D_1614, "layers", Arr(Lit(ref _sh[97], _ln[97], Fn((V _arrowThis1661, int _argc1654, V P_1660, V _a1657, V _a1658, V _a1659, V[] _rest1655) => {
MC[] _mc1685 = _mc;
V o_1662 = default;
V RR_1663 = default;
o_1662 = Arr();
RR_1663 = Call(rng_19, V.Undef, ((V)("grot")));
InvokeC(Arr(Arr(((V)((-72D))), ((V)(0D)), ((V)((-40D))), ((V)(22D)), ((V)(1.3)), GetI(ROCK_1611, 0)), Arr(((V)((-52D))), ((V)(6D)), ((V)((-46D))), ((V)(17D)), ((V)(1.2)), GetI(ROCK_1611, 1)), Arr(((V)((-84D))), ((V)(0D)), ((V)((-22D))), ((V)(13D)), ((V)(1.1)), GetI(ROCK_1611, 2)), Arr(((V)((-64D))), ((V)(28D)), ((V)((-44D))), ((V)(14D)), ((V)(0.95)), GetI(ROCK_1611, 3)), Arr(((V)((-80D))), ((V)(22D)), ((V)((-34D))), ((V)(10D)), ((V)(1D)), GetI(ROCK_1611, 1)), Arr(((V)((-44D))), ((V)(22D)), ((V)((-48D))), ((V)(9D)), ((V)(1D)), GetI(ROCK_1611, 2)), Arr(((V)((-60D))), ((V)(44D)), ((V)((-46D))), ((V)(9D)), ((V)(0.8)), GetI(ROCK_1611, 0))), "forEach", ref _mc1685[91], Fn((V _arrowThis1683, int _argc1664, V _a1666, V _a1667, V _a1668, V _a1669, V[] _rest1665) => {
MC[] _mc1684 = _mc;
V x_1672 = default;
V y_1674 = default;
V z_1676 = default;
V r_1678 = default;
V sy_1680 = default;
V c2_1682 = default;
{ V _t1670 = ListOf(_a1666);
{ V _t1671 = GetIdx(_t1670, 0D);
x_1672 = _t1671; }
{ V _t1673 = GetIdx(_t1670, 1D);
y_1674 = _t1673; }
{ V _t1675 = GetIdx(_t1670, 2D);
z_1676 = _t1675; }
{ V _t1677 = GetIdx(_t1670, 3D);
r_1678 = _t1677; }
{ V _t1679 = GetIdx(_t1670, 4D);
sy_1680 = _t1679; }
{ V _t1681 = GetIdx(_t1670, 5D);
c2_1682 = _t1681; }
}
return PushC(o_1662, ref _mc1684[90], Call(ball_14, V.Undef, x_1672, ((V)(Max(ToNum(y_1674), (WY_1608 - ((ToNum(r_1678) * ToNum(sy_1680)) * 0.4))))), z_1676, r_1678, c2_1682, Call(pt_32, V.Undef, Lit(ref _sh[91], _ln[91], ((V)(1.15)), sy_1680, ((V)(5D)), ((V)(12D)), ((V)((ToNum(Call(RR_1663, V.Undef)) * 3D)))))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-66D))), ((V)(50D)), ((V)((-46D))), ((V)(9D))), Arr(((V)((-84D))), ((V)(31D)), ((V)((-30D))), ((V)(6D))), Arr(((V)((-46D))), ((V)(31D)), ((V)((-46D))), ((V)(6D)))), "forEach", ref _mc1685[93], Fn((V _arrowThis1701, int _argc1686, V _a1688, V _a1689, V _a1690, V _a1691, V[] _rest1687) => {
MC[] _mc1702 = _mc;
V x_1694 = default;
V y_1696 = default;
V z_1698 = default;
V r_1700 = default;
{ V _t1692 = ListOf(_a1688);
{ V _t1693 = GetIdx(_t1692, 0D);
x_1694 = _t1693; }
{ V _t1695 = GetIdx(_t1692, 1D);
y_1696 = _t1695; }
{ V _t1697 = GetIdx(_t1692, 2D);
z_1698 = _t1697; }
{ V _t1699 = GetIdx(_t1692, 3D);
r_1700 = _t1699; }
}
return PushC(o_1662, ref _mc1702[92], Call(ball_14, V.Undef, x_1694, y_1696, z_1698, r_1700, ((V)("#4f8a3a")), Call(pt_32, V.Undef, Lit(ref _sh[92], _ln[92], ((V)(1.3)), ((V)(0.32)), ((V)(3D)), ((V)(10D)), ((V)(1D))))));
}, 1, "", true));
InvokeC(o_1662, "push", ref _mc1685[94], Call(box_12, V.Undef, ((V)(50D)), ((V)((WY_1608 - 0.5))), ((V)((-42D))), ((V)(64D)), ((V)(11D)), ((V)(12D)), LIME_1613, Call(cer_31, V.Undef, Lit(ref _sh[93], _ln[93], ((V)(1.5))))), Call(box_12, V.Undef, ((V)(50D)), ((V)((WY_1608 + 10.5))), ((V)((-41D))), ((V)(70D)), ((V)(2.4)), ((V)(16D)), TEAK_1612, Call(wd_30, V.Undef, Lit(ref _sh[94], _ln[94], ((V)(1.2))))));
InvokeC(Arr(((V)(34D)), ((V)(50D)), ((V)(66D))), "forEach", ref _mc1685[96], Fn((V _arrowThis1710, int _argc1703, V x_1709, V _a1706, V _a1707, V _a1708, V[] _rest1704) => {
MC[] _mc1711 = _mc;
return InvokeC(o_1662, "push", ref _mc1711[95], Call(cyl_13, V.Undef, x_1709, ((V)((WY_1608 - 0.6))), ((V)((-26D))), ((V)(4.8)), ((V)(2.4)), ((V)("#2fa8b8")), Call(cer_31, V.Undef, Lit(ref _sh[95], _ln[95], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(1.6)), ((V)(0D)), ((V)(1D))), Arr(((V)(2.4)), ((V)(0D)), ((V)(0.84)))), ((V)(1D))))), Call(cyl_13, V.Undef, x_1709, ((V)((WY_1608 + 1.7))), ((V)((-26D))), ((V)(3.9)), ((V)(1D)), ((V)("#f4efe6")), Lit(ref _sh[96], _ln[96], ((V)("fab")), ((V)(1D)), ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0.6)), ((V)(0D)), ((V)(1D))), Arr(((V)(1D)), ((V)(0D)), ((V)(0.8)))))));
}, 1, "", true));
return o_1662;
return default;
}, 1, "build", true), Fn((V _arrowThis1720, int _argc1712, V p_1718, V s_1719, V _a1716, V _a1717, V[] _rest1713) => {
IC[] _ic1721 = _ic;
return Add(GetC(Call(mkW_1617, V.Undef, p_1718), "svg", ref _ic1721[137]), s_1719);
}, 2, "wrap", true))), ref _ic1626[138]);
SetC(D_1614, "fx", Fn((V _arrowThis1729, int _argc1722, V c_1728, V _a1725, V _a1726, V _a1727, V[] _rest1723) => {
MC[] _mc1769 = _mc;
IC[] _ic1737 = _ic;
V p_1730 = default;
V k_1731 = default;
V W_1732 = default;
JsStrBuf f_1733 = null;
V un_1734 = default;
JsStrBuf defs_1735 = null;
V drink_1736 = default;
p_1730 = GetC(c_1728, "p", ref _ic1737[139]);
k_1731 = GetC(c_1728, "k", ref _ic1737[140]);
W_1732 = Call(mkW_1617, V.Undef, p_1730);
f_1733 = new JsStrBuf("");
un_1734 = ((V)(""));
defs_1735 = JsStrBuf.Local(JsStrBuf.Begin().V(Add(Add(Add(Add(WDEF_69, GetC(W_1732, "defs", ref _ic1737[141])), Call(L_47, V.Undef, ((V)("k7lg")), Arr(Arr(((V)(0D)), ((V)("#0a4a62"))), Arr(((V)(1D)), ((V)("#2ad0e8")))))), Call(L_47, V.Undef, ((V)("k7gw")), Arr(Arr(((V)(0D)), ((V)("#5fe0f0")), ((V)(0.5))), Arr(((V)(0.25)), ((V)("#2ab4d0")), ((V)(0.62))), Arr(((V)(1D)), ((V)("#06506a")), ((V)(0.88)))))), Call(L_47, V.Undef, ((V)("k7gl")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.48)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.5)), ((V)("#ffffff")), ((V)(0.5))), Arr(((V)(0.56)), ((V)("#ffffff")), ((V)(0.06))), Arr(((V)(0.62)), ((V)("#ffffff")), ((V)(0.25))), Arr(((V)(0.66)), ((V)("#ffffff")), ((V)(0D)))), ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0.6\""))))).S(string.Concat("<pattern id=\"k7ray\" width=\"18\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(WY_1608)))), "\" patternUnits=\"userSpaceOnUse\"><path d=\"M3 0Q6 ", ToStr(Call(f1_17, V.Undef, ((V)((WY_1608 * 0.5))))), " 2 ", ToStr(Call(f1_17, V.Undef, ((V)(WY_1608)))), "M11 0Q8 ", ToStr(Call(f1_17, V.Undef, ((V)((WY_1608 * 0.4))))), " 13 ", ToStr(Call(f1_17, V.Undef, ((V)(WY_1608)))), "\" stroke=\"#d8fbff\" stroke-width=\"1.6\" fill=\"none\" opacity=\"0.45\"/><animateTransform attributeName=\"patternTransform\" type=\"translate\" values=\"0 0;18 0\" dur=\"5s\" repeatCount=\"indefinite\"/></pattern>")).End());
{
JsStrBuf g_1738 = null;
V RR_1739 = default;
g_1738 = new JsStrBuf(string.Concat(string.Concat("<rect x=\"0\" y=\"0\" width=\"", NumStr(((2D * IX_1604) + 6D)), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(WY_1608)))), "\" fill=\"url(#k7gw)\"/><rect x=\"0\" y=\"0\" width=\"", NumStr(((2D * IX_1604) + 6D)), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(WY_1608)))), "\" fill=\"url(#k7ray)\"/>"), string.Concat("<path d=\"M0 0.4Q20 -0.6 40 0.4T80 0.4T120 0.4T160 0.4T200 0.4\" stroke=\"#ffffff\" stroke-width=\"0.8\" fill=\"none\" opacity=\"0.8\">", ToStr(Call(atV_42, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)("-20 0")), ((V)("0 0"))), ((V)(4D)))), "</path>")));
RR_1739 = Call(rng_19, V.Undef, ((V)("bub")));
Call(rep_18, V.Undef, ((V)(14D)), Fn((V _arrowThis1747, int _argc1740, V i_1746, V _a1743, V _a1744, V _a1745, V[] _rest1741) => {
double x_1748 = 0;
double d_1749 = 0;
double b_1750 = 0;
x_1748 = (8D + (ToNum(Call(RR_1739, V.Undef)) * ((2D * IX_1604) - 10D)));
d_1749 = (3D + (ToNum(Call(RR_1739, V.Undef)) * 3D));
b_1750 = ((-ToNum(Call(RR_1739, V.Undef))) * d_1749);
g_1738.S(string.Concat("<circle cx=\"", ToStr(Call(f1_17, V.Undef, ((V)(x_1748)))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)(WY_1608)))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.5 + (ToNum(Call(RR_1739, V.Undef)) * 0.8)))))), "\" fill=\"none\" stroke=\"#e8fdff\" stroke-width=\"0.3\"><animate attributeName=\"cy\" values=\"", ToStr(Call(f1_17, V.Undef, ((V)((WY_1608 - 1D))))), ";1\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_1749)))), "s\"", ToStr(Call(B_39, V.Undef, ((V)(b_1750)))), " repeatCount=\"indefinite\"/><animate attributeName=\"cx\" values=\"", ToStr(Call(f1_17, V.Undef, ((V)(x_1748)))), ";", ToStr(Call(f1_17, V.Undef, ((V)((x_1748 + 2D))))), ";", ToStr(Call(f1_17, V.Undef, ((V)((x_1748 - 1D))))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_1749)))), "s\"", ToStr(Call(B_39, V.Undef, ((V)(b_1750)))), " repeatCount=\"indefinite\"/></circle>"));
return default;
}, 1, "", true));
g_1738.S(string.Concat("<rect x=\"0\" y=\"", ToStr(Call(f1_17, V.Undef, ((V)((WY_1608 - 1.6))))), "\" width=\"", NumStr(((2D * IX_1604) + 6D)), "\" height=\"1.2\" fill=\"#8af6ff\" opacity=\"0.9\"/><rect x=\"0\" y=\"0\" width=\"", NumStr(((2D * IX_1604) + 6D)), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(WY_1608)))), "\" fill=\"url(#k7gl)\"/><rect x=\"0\" y=\"0\" width=\"", NumStr(((2D * IX_1604) + 6D)), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(WY_1608)))), "\" fill=\"none\" stroke=\"#e8fbff\" stroke-width=\"0.5\" opacity=\"0.6\"/>"));
f_1733.S(string.Concat("<g transform=\"", ToStr(Call(plane_23, V.Undef, p_1730, ((V)((IZ1_1606 + 0.2))), ((V)(WY_1608)), ((V)((-IX_1604))))), "\">", g_1738.Str, "</g>")).S(string.Concat("<path d=\"", ToStr(Call(quad_56, V.Undef, p_1730, Arr(((V)(((-IX_1604) - 6D))), ((V)((WY_1608 + 0.5))), ((V)((IZ1_1606 + 0.3)))), Arr(((V)((IX_1604 + 6D))), ((V)((WY_1608 + 0.5))), ((V)((IZ1_1606 + 0.3)))), Arr(((V)((IX_1604 + 6D))), ((V)((WY_1608 - 0.6))), ((V)((IZ1_1606 + 0.3)))), Arr(((V)(((-IX_1604) - 6D))), ((V)((WY_1608 - 0.6))), ((V)((IZ1_1606 + 0.3)))))), "\" fill=\"#cfd6dc\"/>"));
}
{
V zs_1751 = default;
V T_1752 = default;
zs_1751 = Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis1760, int _argc1753, V i_1759, V _a1756, V _a1757, V _a1758, V[] _rest1754) => {
return ((V)(((IZ0_1605 + 2D) + ((ToNum(i_1759) * ((IZ1_1606 - IZ0_1605) - 4D)) / 8D))));
}, 1, "", true));
f_1733.V(Call(fall_70, V.Undef, p_1730, k_1731, InvokeC(zs_1751, "map", ref _mc1769[97], FnTup((V _arrowThis1768, int _argc1761, V z_1767, V _a1764, V _a1765, V _a1766, V[] _rest1762) => {
return new Tup(((V)((IX_1604 + 6D))), ((V)(WY_1608)), z_1767);
}, 1, "", true)), InvokeC(zs_1751, "map", ref _mc1769[98], FnTup((V _arrowThis1777, int _argc1770, V z_1776, V _a1773, V _a1774, V _a1775, V[] _rest1771) => {
return new Tup(((V)((IX_1604 + 6.6))), ((V)(20D)), z_1776);
}, 1, "", true)), InvokeC(zs_1751, "map", ref _mc1769[99], FnTup((V _arrowThis1785, int _argc1778, V z_1784, V _a1781, V _a1782, V _a1783, V[] _rest1779) => {
return new Tup(((V)((IX_1604 + 8D))), ((V)(9D)), z_1784);
}, 1, "", true)), Lit(ref _sh[98], _ln[98], ((V)(22D)), ((V)(0D)), ((V)(0.65)))));
T_1752 = Call(water_68, V.Undef, p_1730, Lit(ref _sh[100], _ln[100], Lit(ref _sh[99], _ln[99], Arr(Arr(((V)((IX_1604 + 7D))), ((V)((IZ0_1605 - 2D)))), Arr(((V)((IX_1604 + 17D))), ((V)((IZ0_1605 - 2D)))), Arr(((V)((IX_1604 + 17D))), ((V)((IZ1_1606 + 4D)))), Arr(((V)((IX_1604 + 7D))), ((V)((IZ1_1606 + 4D)))))), ((V)(8.6)), GetC(WP_63, "lagoon", ref _ic1737[142]), ((V)(1D)), ((V)(3D)), ((V)(0.7))));
defs_1735.V(GetC(T_1752, "defs", ref _ic1737[143]));
f_1733.V(GetC(T_1752, "svg", ref _ic1737[144]));
}
{
Tup cq_1786 = default;
V xs_1787 = default;
cq_1786 = CallT(p_1730, V.Undef, ((V)((-62D))), ((V)(36D)), ((V)((-27D))));
f_1733.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, cq_1786.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, cq_1786.Get(1))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((11D * ToNum(k_1731)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((8D * ToNum(k_1731)))))), "\" fill=\"#1a1612\" opacity=\"0.92\"/><ellipse cx=\"", ToStr(Call(f1_17, V.Undef, cq_1786.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, Add(cq_1786.Get(1), ((V)((3D * ToNum(k_1731))))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((8D * ToNum(k_1731)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((4D * ToNum(k_1731)))))), "\" fill=\"#2a8aa0\" opacity=\"0.5\"/>"));
xs_1787 = Arr(((V)((-74D))), ((V)((-68D))), ((V)((-62D))), ((V)((-56D))), ((V)((-50D))));
f_1733.V(Call(fall_70, V.Undef, p_1730, k_1731, InvokeC(xs_1787, "map", ref _mc1769[100], FnTup((V _arrowThis1795, int _argc1788, V x_1794, V _a1791, V _a1792, V _a1793, V[] _rest1789) => {
return new Tup(x_1794, ((V)(50D)), ((V)((-32D))));
}, 1, "", true)), InvokeC(xs_1787, "map", ref _mc1769[101], FnTup((V _arrowThis1803, int _argc1796, V x_1802, V _a1799, V _a1800, V _a1801, V[] _rest1797) => {
return new Tup(x_1802, ((V)(44D)), ((V)((-24D))));
}, 1, "", true)), InvokeC(xs_1787, "map", ref _mc1769[102], FnTup((V _arrowThis1811, int _argc1804, V x_1810, V _a1807, V _a1808, V _a1809, V[] _rest1805) => {
return new Tup(x_1810, ((V)((WY_1608 + 0.4))), ((V)((-20D))));
}, 1, "", true)), Lit(ref _sh[101], _ln[101], ((V)(22D)), ((V)(0.7)))));
}
InvokeC(Arr(Arr(((V)((-66D))), ((V)(54D)), ((V)((-46D))), ((V)(0D))), Arr(((V)((-86D))), ((V)(34D)), ((V)((-30D))), ((V)(1D))), Arr(((V)((-46D))), ((V)(34D)), ((V)((-48D))), ((V)(2D)))), "forEach", ref _mc1769[104], Fn((V _arrowThis1827, int _argc1812, V _a1814, V _a1815, V _a1816, V _a1817, V[] _rest1813) => {
MC[] _mc1837 = _mc;
V q_1828 = default;
V x_1820 = default;
V y_1822 = default;
V z_1824 = default;
V i_1826 = default;
{ V _t1818 = ListOf(_a1814);
{ V _t1819 = GetIdx(_t1818, 0D);
x_1820 = _t1819; }
{ V _t1821 = GetIdx(_t1818, 1D);
y_1822 = _t1821; }
{ V _t1823 = GetIdx(_t1818, 2D);
z_1824 = _t1823; }
{ V _t1825 = GetIdx(_t1818, 3D);
i_1826 = _t1825; }
}
q_1828 = Call(p_1730, V.Undef, x_1820, y_1822, z_1824);
f_1733.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, q_1828)), ") scale(", ToStr(Call(n4_20, V.Undef, k_1731)), ")\"><g>", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-4")), ((V)("4")), ((V)("-4"))), Add(((V)(4D)), i_1826), ((V)((-ToNum(i_1826)))))), ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis1836, int _argc1829, V j_1835, V _a1832, V _a1833, V _a1834, V[] _rest1830) => {
return ((V)(string.Concat("<path d=\"M0 0Q", ToStr(Call(f1_17, V.Undef, ((V)((FdLibm.Cos(((-PI_34) * (0.1 + (ToNum(j_1835) * 0.16)))) * 8D))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((FdLibm.Sin(((-PI_34) * (0.1 + (ToNum(j_1835) * 0.16)))) * 10D) - 2D))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((FdLibm.Cos(((-PI_34) * (0.1 + (ToNum(j_1835) * 0.16)))) * 16D))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((FdLibm.Sin(((-PI_34) * (0.1 + (ToNum(j_1835) * 0.16)))) * 12D) + 4D))))), "\" stroke=\"", (NumTruthy((ToNum(j_1835) % 2D)) ? "#3f8a34" : "#5aaa44"), "\" stroke-width=\"2.2\" stroke-linecap=\"round\" fill=\"none\"/>")));
}, 1, "", true)), "join", ref _mc1837[103], ((V)("")))), "</g></g>"));
return default;
}, 1, "", true));
drink_1736 = Fn((V _arrowThis1847, int _argc1838, V x_1844, V z_1845, V kind_1846, V _a1843, V[] _rest1839) => {
V q_1848 = default;
q_1848 = Call(p_1730, V.Undef, x_1844, ((V)((WY_1608 + 12.9))), z_1845);
return ((V)(string.Concat(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, q_1848)), ") scale(", ToStr(Call(n4_20, V.Undef, k_1731)), ")\">"), (Truthy(kind_1846) ? "<ellipse cx=\"0\" cy=\"-2.6\" rx=\"2.8\" ry=\"2.8\" fill=\"#7a4a26\"/><ellipse cx=\"-0.8\" cy=\"-3.4\" rx=\"1\" ry=\"0.7\" fill=\"#b07a4a\"/><path d=\"M0.6 -5L2.4 -9\" stroke=\"#ff4fb8\" stroke-width=\"0.4\"/>" : "<path d=\"M-2 -7.6H2L1 -2.4H-1Z\" fill=\"#ff9a3a\" opacity=\"0.9\"/><path d=\"M-2 -7.6H2L1 -2.4H-1Z\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"0.8\"/><path d=\"M0 -2.4V0M-1.4 0H1.4\" stroke=\"#ffffff\" stroke-width=\"0.35\"/><path d=\"M0.5 -7.6L2.6 -11\" stroke=\"#7a4a26\" stroke-width=\"0.25\"/><path d=\"M0.4 -11.6Q2.6 -13.2 4.8 -11.6Z\" fill=\"#ffd23a\"/><circle cx=\"-1.2\" cy=\"-7.8\" r=\"0.8\" fill=\"#ff5a3a\"/>"), "</g>")));
return default;
}, 3, "", true);
f_1733.V(Add(Add(Add(Call(drink_1736, V.Undef, ((V)(36D)), ((V)((-42D))), ((V)(0D))), Call(drink_1736, V.Undef, ((V)(48D)), ((V)((-40D))), ((V)(1D)))), Call(drink_1736, V.Undef, ((V)(60D)), ((V)((-42D))), ((V)(0D)))), Call(drink_1736, V.Undef, ((V)(70D)), ((V)((-40D))), ((V)(1D)))));
return Lit(ref _sh[102], _ln[102], ((V)(defs_1735.Str)), ((V)(f_1733.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_1730, V.Undef, ((V)(((-IX_1604) - 7D))), ((V)(0D)), ((V)((IZ0_1605 - 6D)))), Call(p_1730, V.Undef, ((V)((IX_1604 + 18D))), ((V)(0D)), ((V)((IZ1_1606 + 6D)))), Call(p_1730, V.Undef, ((V)(((-IX_1604) - 7D))), ((V)(0D)), ((V)((IZ1_1606 + 6D)))), Call(p_1730, V.Undef, ((V)((IX_1604 + 18D))), ((V)(0D)), ((V)((IZ0_1605 - 6D)))), Call(p_1730, V.Undef, ((V)((-62D))), ((V)(70D)), ((V)((-46D)))), Call(p_1730, V.Undef, ((V)((-90D))), ((V)(50D)), ((V)((-30D)))), Call(p_1730, V.Undef, ((V)((IX_1604 + 18D))), ((V)(H_1607)), ((V)((IZ0_1605 - 6D))))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1626[145]);
return D_1614;
return default;
}, 1, "", true), ref _ic383[146]);
SetC(N_33, "marbleFount", Fn((V _arrowThis1856, int _argc1849, V S_1855, V _a1852, V _a1853, V _a1854, V[] _rest1850) => {
IC[] _ic1892 = _ic;
double BR_1857 = 0;
double BI_1858 = 0;
double BY_1859 = 0;
double BH_1860 = 0;
double BW_1861 = 0;
double MY_1862 = 0;
double MR_1863 = 0;
double TY_1864 = 0;
double TR_1865 = 0;
V D_1866 = default;
V balu_1867 = default;
V swan_1868 = default;
V SW_1869 = default;
V WB_1870 = default;
V WM_1871 = default;
V WT_1872 = default;
V mk_1873 = default;
BR_1857 = 58D;
BI_1858 = 50D;
BY_1859 = 2.5;
BH_1860 = 16D;
BW_1861 = 15.5;
MY_1862 = 47.4;
MR_1863 = 26D;
TY_1864 = 70D;
TR_1865 = 13.6;
D_1866 = Lit(ref _sh[103], _ln[103], ((V)(128D)), ((V)(128D)), ((V)(1D)));
balu_1867 = Fn((V _arrowThis1883, int _argc1874, V y_1880, V r_1881, V h_1882, V _a1879, V[] _rest1875) => {
return Call(cyl_13, V.Undef, ((V)(0D)), y_1880, ((V)(0D)), r_1881, h_1882, MARB_37, Call(cer_31, V.Undef, Lit(ref _sh[104], _ln[104], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.25))), Arr(((V)((ToNum(h_1882) * 0.12))), ((V)(0D)), ((V)(0.9))), Arr(((V)((ToNum(h_1882) * 0.45))), ((V)(0D)), ((V)(0.72))), Arr(((V)((ToNum(h_1882) * 0.75))), ((V)(0D)), ((V)(0.82))), Arr(((V)((ToNum(h_1882) * 0.9))), ((V)(0D)), ((V)(1.05))), Arr(h_1882, ((V)(0D)), ((V)(1.2)))))));
}, 3, "", true);
SetC(D_1866, "build", FnTup((V _arrowThis1891, int _argc1884, V P_1890, V _a1887, V _a1888, V _a1889, V[] _rest1885) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((BR_1857 + 5D))), ((V)(BY_1859)), ((V)("#e2ddd3")), Call(cer_31, V.Undef, Lit(ref _sh[105], _ln[105], ((V)(48D))))), Call(arcW_15, V.Undef, ((V)(0D)), ((V)(BY_1859)), ((V)(0D)), ((V)(BR_1857)), ((V)(BR_1857)), ((V)((BR_1857 - BI_1858))), ((V)(BH_1860)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), MARB_37, Call(cer_31, V.Undef, Lit(ref _sh[106], _ln[106], ((V)(52D))))), Call(arcW_15, V.Undef, ((V)(0D)), ((V)((BY_1859 + BH_1860))), ((V)(0D)), ((V)((BR_1857 + 1D))), ((V)((BR_1857 + 1D))), ((V)(((BR_1857 - BI_1858) + 1.6))), ((V)(1.6)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), GOLD_35, Call(mt_29, V.Undef, Lit(ref _sh[107], _ln[107], ((V)(52D)), ((V)(1D))))));
}, 1, "", true), ref _ic1892[147]);
swan_1868 = Fn((V _arrowThis1903, int _argc1893, V o_1899, V x_1900, V z_1901, V d_1902, V[] _rest1894) => {
MC[] _mc1905 = _mc;
double by_1904 = 0;
by_1904 = (BW_1861 - 0.6);
InvokeC(o_1899, "push", ref _mc1905[105], Call(ball_14, V.Undef, x_1900, ((V)(by_1904)), z_1901, ((V)(7D)), GOLD_35, Call(mt_29, V.Undef, Lit(ref _sh[108], _ln[108], ((V)(1.45)), ((V)(0.55)), ((V)(5D)), ((V)(14D)), ((V)(1D))))), Call(ball_14, V.Undef, Add(x_1900, ((V)((ToNum(d_1902) * 1.5)))), ((V)((by_1904 + 2.6))), ((V)((ToNum(z_1901) - 2.6))), ((V)(4.4)), GOLD_35, Call(mt_29, V.Undef, Lit(ref _sh[109], _ln[109], ((V)(1.5)), ((V)(0.5)), ((V)(4D)), ((V)(12D))))), Call(ball_14, V.Undef, Add(x_1900, ((V)((ToNum(d_1902) * 1.5)))), ((V)((by_1904 + 2.6))), Add(z_1901, ((V)(2.6))), ((V)(4.4)), GOLD_35, Call(mt_29, V.Undef, Lit(ref _sh[110], _ln[110], ((V)(1.5)), ((V)(0.5)), ((V)(4D)), ((V)(12D))))), Call(ball_14, V.Undef, Add(x_1900, ((V)((ToNum(d_1902) * 8.6)))), ((V)((by_1904 + 4.6))), z_1901, ((V)(2.2)), GOLD_35, Call(mt_29, V.Undef, Lit(ref _sh[111], _ln[111], ((V)(1.2)), ((V)(1.3)), ((V)(3D)), ((V)(8D))))));
InvokeC(Arr(Arr(((V)((-5.6))), ((V)(4.4)), ((V)(2.3))), Arr(((V)((-7D))), ((V)(8D)), ((V)(2D))), Arr(((V)((-6.4))), ((V)(11.6)), ((V)(1.8))), Arr(((V)((-4.8))), ((V)(14.6)), ((V)(1.7)))), "forEach", ref _mc1905[107], Fn((V _arrowThis1919, int _argc1906, V _a1908, V _a1909, V _a1910, V _a1911, V[] _rest1907) => {
MC[] _mc1920 = _mc;
V dx_1914 = default;
V dy_1916 = default;
V r_1918 = default;
{ V _t1912 = ListOf(_a1908);
{ V _t1913 = GetIdx(_t1912, 0D);
dx_1914 = _t1913; }
{ V _t1915 = GetIdx(_t1912, 1D);
dy_1916 = _t1915; }
{ V _t1917 = GetIdx(_t1912, 2D);
r_1918 = _t1917; }
}
return PushC(o_1899, ref _mc1920[106], Call(ball_14, V.Undef, Add(x_1900, ((V)((ToNum(d_1902) * ToNum(dx_1914))))), Add(((V)(by_1904)), dy_1916), z_1901, r_1918, GOLD_35, Call(mt_29, V.Undef, Lit(ref _sh[112], _ln[112], ((V)(3D)), ((V)(8D))))));
}, 1, "", true));
InvokeC(o_1899, "push", ref _mc1905[108], Call(ball_14, V.Undef, ((V)((ToNum(x_1900) - (ToNum(d_1902) * 3.6)))), ((V)((by_1904 + 16.6))), z_1901, ((V)(2.3)), GOLD_35, Call(mt_29, V.Undef, Lit(ref _sh[113], _ln[113], ((V)(1.25)), ((V)(3D)), ((V)(8D)), ((V)(1D))))), Call(ball_14, V.Undef, ((V)((ToNum(x_1900) - (ToNum(d_1902) * 5.8)))), ((V)((by_1904 + 16.2))), z_1901, ((V)(1D)), ((V)("#b9862a")), Call(mt_29, V.Undef, Lit(ref _sh[114], _ln[114], ((V)(1.6)), ((V)(3D)), ((V)(6D))))));
return default;
}, 4, "", true);
SW_1869 = Arr(Arr(((V)((-38D))), ((V)(14D)), ((V)((-1D)))), Arr(((V)(38D)), ((V)((-12D))), ((V)(1D))), Arr(((V)(30D)), ((V)(26D)), ((V)(1D))), Arr(((V)((-30D))), ((V)((-24D))), ((V)((-1D)))));
WB_1870 = V.Null;
WM_1871 = V.Null;
WT_1872 = V.Null;
mk_1873 = Fn((V _arrowThis1928, int _argc1921, V p_1927, V _a1924, V _a1925, V _a1926, V[] _rest1922) => {
MC[] _mc1945 = _mc;
IC[] _ic1929 = _ic;
if (Truthy(WB_1870)) {
return default;
}
WB_1870 = Call(water_68, V.Undef, p_1927, Lit(ref _sh[118], _ln[118], Lit(ref _sh[115], _ln[115], ((V)((BI_1858 + 0.5)))), ((V)(BW_1861)), Lit(ref _sh[117], _ln[117], ((V)(((BY_1859 + BH_1860) + 1.6))), Lit(ref _sh[116], _ln[116], ((V)(BI_1858)))), GetC(WP_63, "marble", ref _ic1929[148]), ((V)(1D)), InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis1953, int _argc1946, V i_1952, V _a1949, V _a1950, V _a1951, V[] _rest1947) => {
double t_1954 = 0;
t_1954 = ((-0.4) + (ToNum(i_1952) * 0.24));
return Arr(((V)((32D * FdLibm.Cos((t_1954 + 0.5))))), ((V)((32D * FdLibm.Sin((t_1954 + 0.5))))), ((V)(7D)), ((V)((1.6 + ((ToNum(i_1952) % 3D) * 0.3)))), ((V)(((-ToNum(i_1952)) * 0.3))));
return default;
}, 1, "", true)), "concat", ref _mc1945[110], InvokeC(SW_1869, "map", ref _mc1945[109], Fn((V _arrowThis1944, int _argc1930, V _a1932, V i_1936, V _a1934, V _a1935, V[] _rest1931) => {
V x_1939 = default;
V z_1941 = default;
V d_1943 = default;
{ V _t1937 = ListOf(_a1932);
{ V _t1938 = GetIdx(_t1937, 0D);
x_1939 = _t1938; }
{ V _t1940 = GetIdx(_t1937, 1D);
z_1941 = _t1940; }
{ V _t1942 = GetIdx(_t1937, 2D);
d_1943 = _t1942; }
}
return Arr(((V)((ToNum(x_1939) - (ToNum(d_1943) * 17D)))), z_1941, ((V)(5D)), ((V)(1.4)), ((V)(((-ToNum(i_1936)) * 0.4))));
}, 2, "", true))), ((V)(8D))));
WM_1871 = Call(water_68, V.Undef, p_1927, Lit(ref _sh[122], _ln[122], Lit(ref _sh[119], _ln[119], ((V)(MR_1863))), ((V)((MY_1862 - 1.6))), Lit(ref _sh[121], _ln[121], ((V)(MY_1862)), Lit(ref _sh[120], _ln[120], ((V)(MR_1863)))), GetC(WP_63, "marble", ref _ic1929[149]), ((V)(0.7)), Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis1962, int _argc1955, V i_1961, V _a1958, V _a1959, V _a1960, V[] _rest1956) => {
return Arr(((V)((16D * FdLibm.Cos((ToNum(i_1961) * 1.25))))), ((V)((16D * FdLibm.Sin((ToNum(i_1961) * 1.25))))), ((V)(5D)), ((V)(1.4)), ((V)(((-ToNum(i_1961)) * 0.3))));
}, 1, "", true)), ((V)(4D))));
WT_1872 = Call(water_68, V.Undef, p_1927, Lit(ref _sh[126], _ln[126], Lit(ref _sh[123], _ln[123], ((V)(TR_1865))), ((V)((TY_1864 - 1.2))), Lit(ref _sh[125], _ln[125], ((V)(TY_1864)), Lit(ref _sh[124], _ln[124], ((V)(TR_1865)))), GetC(WP_63, "marble", ref _ic1929[150]), ((V)(0.5)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(7D)), ((V)(1.2)), ((V)(0D))), Arr(((V)(4D)), ((V)(3D)), ((V)(4D)), ((V)(1D)), ((V)((-0.5))))), ((V)(2D)), ((V)(3D))));
return default;
}, 1, "", true);
SetC(D_1866, "layers", Arr(Lit(ref _sh[129], _ln[129], Fn((V _arrowThis1970, int _argc1963, V P_1969, V _a1966, V _a1967, V _a1968, V[] _rest1964) => {
MC[] _mc1980 = _mc;
V o_1971 = default;
o_1971 = Arr(Call(balu_1867, V.Undef, ((V)(BW_1861)), ((V)(9D)), ((V)(((MY_1862 - 8D) - BW_1861)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((MY_1862 - 8D))), ((V)(0D)), ((V)((MR_1863 + 1.6))), ((V)(8D)), MARB_37, Call(cer_31, V.Undef, Lit(ref _sh[127], _ln[127], ((V)(28D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.3))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.66))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D))))))), Call(arcW_15, V.Undef, ((V)(0D)), ((V)((MY_1862 - 1D))), ((V)(0D)), ((V)((MR_1863 + 2.2))), ((V)((MR_1863 + 2.2))), ((V)(2.6)), ((V)(1.6)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), GOLD_35, Call(mt_29, V.Undef, Lit(ref _sh[128], _ln[128], ((V)(30D)), ((V)(1D))))));
InvokeC(SW_1869, "forEach", ref _mc1980[111], Fn((V _arrowThis1979, int _argc1972, V s_1978, V _a1975, V _a1976, V _a1977, V[] _rest1973) => {
return CallSpread(swan_1868, V.Undef, new ArrBuilder().Add(o_1971).Spread(s_1978).V);
}, 1, "", true));
return o_1971;
return default;
}, 1, "build", true), Fn((V _arrowThis1989, int _argc1981, V p_1987, V s_1988, V _a1985, V _a1986, V[] _rest1982) => {
IC[] _ic1990 = _ic;
Call(mk_1873, V.Undef, p_1987);
return Add(GetC(WB_1870, "svg", ref _ic1990[151]), s_1988);
return default;
}, 2, "wrap", true)), Lit(ref _sh[132], _ln[132], FnTup((V _arrowThis1998, int _argc1991, V P_1997, V _a1994, V _a1995, V _a1996, V[] _rest1992) => {
return new Tup(Call(balu_1867, V.Undef, ((V)((MY_1862 - 1.6))), ((V)(4.8)), ((V)((((TY_1864 - 5D) - MY_1862) + 1.6)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((TY_1864 - 5D))), ((V)(0D)), ((V)((TR_1865 + 1.6))), ((V)(5D)), MARB_37, Call(cer_31, V.Undef, Lit(ref _sh[130], _ln[130], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.36))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.84))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))))))), Call(arcW_15, V.Undef, ((V)(0D)), ((V)((TY_1864 - 0.6))), ((V)(0D)), ((V)((TR_1865 + 2D))), ((V)((TR_1865 + 2D))), ((V)(2D)), ((V)(1D)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), GOLD_35, Call(mt_29, V.Undef, Lit(ref _sh[131], _ln[131], ((V)(20D)), ((V)(1D))))));
}, 1, "build", true), Fn((V _arrowThis2007, int _argc1999, V p_2005, V s_2006, V _a2003, V _a2004, V[] _rest2000) => {
IC[] _ic2008 = _ic;
Call(mk_1873, V.Undef, p_2005);
return Add(GetC(WM_1871, "svg", ref _ic2008[152]), s_2006);
return default;
}, 2, "wrap", true)), Lit(ref _sh[136], _ln[136], FnTup((V _arrowThis2016, int _argc2009, V P_2015, V _a2012, V _a2013, V _a2014, V[] _rest2010) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)((TY_1864 - 1.2))), ((V)(0D)), ((V)(2.6)), ((V)(4D)), GOLD_35, Call(mt_29, V.Undef, Lit(ref _sh[133], _ln[133], ((V)(12D))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)((TY_1864 + 4.4))), ((V)(0D)), ((V)(3.6)), GOLD_35, Call(mt_29, V.Undef, Lit(ref _sh[134], _ln[134], ((V)(1.5)), ((V)(5D)), ((V)(1D))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)((TY_1864 + 14D))), ((V)(0D)), ((V)(1.4)), GOLD_35, Call(mt_29, V.Undef, Lit(ref _sh[135], _ln[135], ((V)(3D))))));
}, 1, "build", true), Fn((V _arrowThis2025, int _argc2017, V p_2023, V s_2024, V _a2021, V _a2022, V[] _rest2018) => {
IC[] _ic2026 = _ic;
Call(mk_1873, V.Undef, p_2023);
return Add(GetC(WT_1872, "svg", ref _ic2026[153]), s_2024);
return default;
}, 2, "wrap", true))), ref _ic1892[154]);
SetC(D_1866, "fx", Fn((V _arrowThis2034, int _argc2027, V c_2033, V _a2030, V _a2031, V _a2032, V[] _rest2028) => {
MC[] _mc2090 = _mc;
IC[] _ic2040 = _ic;
V p_2035 = default;
V k_2036 = default;
JsStrBuf f_2037 = null;
V defs_2038 = default;
V curt_2039 = default;
p_2035 = GetC(c_2033, "p", ref _ic2040[155]);
k_2036 = GetC(c_2033, "k", ref _ic2040[156]);
Call(mk_1873, V.Undef, p_2035);
f_2037 = new JsStrBuf("");
defs_2038 = Add(Add(Add(WDEF_69, GetC(WB_1870, "defs", ref _ic2040[157])), GetC(WM_1871, "defs", ref _ic2040[158])), GetC(WT_1872, "defs", ref _ic2040[159]));
Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis2048, int _argc2041, V i_2047, V _a2044, V _a2045, V _a2046, V[] _rest2042) => {
double t_2049 = 0;
t_2049 = (((ToNum(i_2047) / 8D) * 2D) * PI_34);
f_2037.V(Call(stream_71, V.Undef, p_2035, k_2036, Arr(((V)(0D)), ((V)((TY_1864 + 15D))), ((V)(0D))), Arr(((V)((FdLibm.Cos(t_2049) * 6D))), ((V)((TY_1864 + 30D))), ((V)((FdLibm.Sin(t_2049) * 6D)))), Arr(((V)((FdLibm.Cos(t_2049) * 10D))), ((V)((TY_1864 - 1D))), ((V)((FdLibm.Sin(t_2049) * 10D)))), ((V)(0.9)), ((V)(0.7)), ((V)(((-ToNum(i_2047)) * 0.09)))));
return default;
}, 1, "", true));
f_2037.V(Call(stream_71, V.Undef, p_2035, k_2036, Arr(((V)(0D)), ((V)((TY_1864 + 15D))), ((V)(0D))), Arr(((V)(0D)), ((V)((TY_1864 + 28D))), ((V)(0D))), Arr(((V)(0D)), ((V)((TY_1864 + 21D))), ((V)(0D))), ((V)(1.6)), ((V)(0.5))));
curt_2039 = Fn((V _arrowThis2062, int _argc2050, V r0_2056, V y0_2057, V r1_2058, V y1_2059, V[] _rest2051) => {
JsStrBuf s_2063 = null;
V n_2060 = default;
V w_2061 = default;
n_2060 = (_argc2050 > 4 ? _rest2051[0] : V.Undef);
w_2061 = (_argc2050 > 5 ? _rest2051[1] : V.Undef);
s_2063 = new JsStrBuf("");
Call(rep_18, V.Undef, n_2060, Fn((V _arrowThis2071, int _argc2064, V i_2070, V _a2067, V _a2068, V _a2069, V[] _rest2065) => {
double t_2072 = 0;
double cs_2073 = 0;
double sn_2074 = 0;
t_2072 = ((((-PI_34) / 6D) + ((ToNum(Add(i_2070, ((V)(0.5)))) / ToNum(n_2060)) * PI_34)) + ((PI_34 / 3D) * 0D));
cs_2073 = FdLibm.Cos((((t_2072 + (PI_34 / 3D)) - (PI_34 / 2D)) + (PI_34 / 6D)));
sn_2074 = FdLibm.Sin((((t_2072 + (PI_34 / 3D)) - (PI_34 / 2D)) + (PI_34 / 6D)));
s_2063.V(Call(stream_71, V.Undef, p_2035, k_2036, Arr(((V)((cs_2073 * ToNum(r0_2056)))), y0_2057, ((V)((sn_2074 * ToNum(r0_2056))))), Arr(((V)((cs_2073 * ToNum(Add(r0_2056, ((V)(4D))))))), ((V)((ToNum(y0_2057) - ((ToNum(y0_2057) - ToNum(y1_2059)) * 0.25)))), ((V)((sn_2074 * ToNum(Add(r0_2056, ((V)(4D)))))))), Arr(((V)((cs_2073 * ToNum(r1_2058)))), y1_2059, ((V)((sn_2074 * ToNum(r1_2058))))), w_2061, ((V)((0.55 + ((ToNum(i_2070) % 3D) * 0.06)))), ((V)(((-ToNum(i_2070)) * 0.11)))));
return default;
}, 1, "", true));
return ((V)(s_2063.Str));
return default;
}, 6, "", true);
f_2037.V(Add(Call(curt_2039, V.Undef, ((V)((TR_1865 + 2D))), ((V)((TY_1864 - 0.2))), ((V)((TR_1865 + 6D))), ((V)((MY_1862 - 1.4))), ((V)(10D)), ((V)(1D))), Call(curt_2039, V.Undef, ((V)((MR_1863 + 2.2))), ((V)((MY_1862 + 0.4))), ((V)(33D)), ((V)((BW_1861 + 0.2))), ((V)(16D)), ((V)(1.1)))));
InvokeC(SW_1869, "forEach", ref _mc2090[112], Fn((V _arrowThis2089, int _argc2075, V _a2077, V i_2081, V _a2079, V _a2080, V[] _rest2076) => {
V x_2084 = default;
V z_2086 = default;
V d_2088 = default;
{ V _t2082 = ListOf(_a2077);
{ V _t2083 = GetIdx(_t2082, 0D);
x_2084 = _t2083; }
{ V _t2085 = GetIdx(_t2082, 1D);
z_2086 = _t2085; }
{ V _t2087 = GetIdx(_t2082, 2D);
d_2088 = _t2087; }
}
f_2037.V(Call(stream_71, V.Undef, p_2035, k_2036, Arr(((V)((ToNum(x_2084) - (ToNum(d_2088) * 6.4)))), ((V)((BW_1861 + 15.8))), z_2086), Arr(((V)((ToNum(x_2084) - (ToNum(d_2088) * 12D)))), ((V)((BW_1861 + 19D))), z_2086), Arr(((V)((ToNum(x_2084) - (ToNum(d_2088) * 17D)))), ((V)(BW_1861)), z_2086), ((V)(0.7)), ((V)(0.6)), ((V)(((-ToNum(i_2081)) * 0.2)))));
return default;
}, 2, "", true));
f_2037.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, CallT(p_2035, V.Undef, ((V)(0D)), ((V)(BW_1861)), ((V)(0D))).Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, CallT(p_2035, V.Undef, ((V)(0D)), ((V)((BW_1861 + 2D))), ((V)(0D))).Get(1))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((38D * ToNum(k_2036)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((10D * ToNum(k_2036)))))), "\" fill=\"#ffffff\" filter=\"url(#w7m)\" opacity=\"0.18\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.12;0.26;0.12")), ((V)(3D)))), "</ellipse>"));
return Lit(ref _sh[137], _ln[137], defs_2038, ((V)(f_2037.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2035, V.Undef, ((V)(((-BR_1857) - 5D))), ((V)(0D)), ((V)(((-BR_1857) - 5D)))), Call(p_2035, V.Undef, ((V)((BR_1857 + 5D))), ((V)(0D)), ((V)((BR_1857 + 5D)))), Call(p_2035, V.Undef, ((V)(((-BR_1857) - 5D))), ((V)(0D)), ((V)((BR_1857 + 5D)))), Call(p_2035, V.Undef, ((V)((BR_1857 + 5D))), ((V)(0D)), ((V)(((-BR_1857) - 5D)))), Call(p_2035, V.Undef, ((V)(0D)), ((V)((TY_1864 + 34D))), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic1892[160]);
return D_1866;
return default;
}, 1, "", true), ref _ic383[161]);
SetC(N_33, "obelisk", Fn((V _arrowThis2098, int _argc2091, V S_2097, V _a2094, V _a2095, V _a2096, V[] _rest2092) => {
MC[] _mc2141 = _mc;
IC[] _ic2130 = _ic;
double RB_2099 = 0;
double RI_2100 = 0;
double WY_2101 = 0;
double TOP_2102 = 0;
V OB_2103 = default;
double YW_2104 = 0;
double A0_2105 = 0;
double Y0_2106 = 0;
double Y1_2107 = 0;
double Y2_2108 = 0;
double Y3_2109 = 0;
V D_2110 = default;
V FL_2111 = default;
V WAT_2112 = default;
V mkW_2113 = default;
V corner_2114 = default;
RB_2099 = 47D;
RI_2100 = 43D;
WY_2101 = 10D;
TOP_2102 = 11D;
OB_2103 = ((V)("#0f0c16"));
YW_2104 = 0.32;
A0_2105 = 8.4;
Y0_2106 = 36D;
Y1_2107 = 45D;
Y2_2108 = 116D;
Y3_2109 = 130D;
D_2110 = Lit(ref _sh[139], _ln[139], ((V)(104D)), ((V)(104D)), ((V)(1D)), Fn((V _arrowThis2121, int _argc2115, V _a2117, V _a2118, V _a2119, V _a2120, V[] _rest2116) => {
return Lit(ref _sh[138], _ln[138], ((V)(20D)), ((V)(70D)));
}, 0, "glow", true));
SetC(D_2110, "build", FnTup((V _arrowThis2129, int _argc2122, V P_2128, V _a2125, V _a2126, V _a2127, V[] _rest2123) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((RB_2099 + 4D))), ((V)(3D)), ((V)("#1b1a20")), Call(mt_29, V.Undef, Lit(ref _sh[140], _ln[140], ((V)(44D)), ((V)(1D))))), Call(arcW_15, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(RB_2099)), ((V)(RB_2099)), ((V)((RB_2099 - RI_2100))), ((V)(8D)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), ((V)("#121016")), Lit(ref _sh[141], _ln[141], ((V)("gloss")), ((V)(48D)), ((V)(1D)))));
}, 1, "", true), ref _ic2130[162]);
FL_2111 = InvokeC(Call(rep_18, V.Undef, ((V)(8D)), FnTup((V _arrowThis2138, int _argc2131, V i_2137, V _a2134, V _a2135, V _a2136, V[] _rest2132) => {
double t_2139 = 0;
double r_2140 = 0;
t_2139 = ((((ToNum(i_2137) / 8D) * 2D) * PI_34) + 0.2);
r_2140 = (NumTruthy((ToNum(i_2137) % 2D)) ? 24D : 18D);
return new Tup(((V)((r_2140 * FdLibm.Cos(t_2139)))), ((V)((r_2140 * FdLibm.Sin(t_2139)))), i_2137);
return default;
}, 1, "", true)), "concat", ref _mc2141[113], Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), Arr(((V)(6D)), ((V)((-4D))), ((V)(9D))), Arr(((V)((-5D))), ((V)(5D)), ((V)(10D)))));
WAT_2112 = V.Null;
mkW_2113 = Fn((V _arrowThis2149, int _argc2142, V p_2148, V _a2145, V _a2146, V _a2147, V[] _rest2143) => {
MC[] _mc2163 = _mc;
IC[] _ic2150 = _ic;
return (WAT_2112 is var _t2178 && Truthy(_t2178) ? _t2178 : (WAT_2112 = Call(water_68, V.Undef, p_2148, Lit(ref _sh[145], _ln[145], Lit(ref _sh[142], _ln[142], ((V)(RI_2100))), ((V)(WY_2101)), Lit(ref _sh[144], _ln[144], ((V)(TOP_2102)), Lit(ref _sh[143], _ln[143], ((V)((RI_2100 - 0.5))))), GetC(WP_63, "night", ref _ic2150[163]), ((V)(0.9)), ((V)(0.28)), ((V)(string.Concat("<circle r=\"", NumStr(RI_2100), "\" fill=\"url(#o7led)\" opacity=\"0.6\"/>"))), InvokeC(InvokeC(FL_2111, "map", ref _mc2163[114], Fn((V _arrowThis2162, int _argc2151, V _a2153, V _a2154, V _a2155, V _a2156, V[] _rest2152) => {
V x_2159 = default;
V z_2161 = default;
{ V _t2157 = ListOf(_a2153);
{ V _t2158 = GetIdx(_t2157, 0D);
x_2159 = _t2158; }
{ V _t2160 = GetIdx(_t2157, 1D);
z_2161 = _t2160; }
}
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, x_2159)), "\" cy=\"", ToStr(Call(f1_17, V.Undef, z_2161)), "\" rx=\"7\" ry=\"7\" fill=\"#ff7a22\" opacity=\"0.4\" filter=\"url(#w7m)\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.25;0.5;0.3;0.45;0.25")), ((V)(1.2)))), "</ellipse>")));
}, 1, "", true)), "join", ref _mc2163[115], ((V)(""))), InvokeC(InvokeC(InvokeC(FL_2111, "slice", ref _mc2163[116], ((V)(0D)), ((V)(8D))), "map", ref _mc2163[117], Fn((V _arrowThis2177, int _argc2164, V _a2166, V _a2167, V _a2168, V _a2169, V[] _rest2165) => {
V x_2172 = default;
V z_2174 = default;
V i_2176 = default;
{ V _t2170 = ListOf(_a2166);
{ V _t2171 = GetIdx(_t2170, 0D);
x_2172 = _t2171; }
{ V _t2173 = GetIdx(_t2170, 1D);
z_2174 = _t2173; }
{ V _t2175 = GetIdx(_t2170, 2D);
i_2176 = _t2175; }
}
return Arr(x_2172, z_2174, ((V)(8D)), ((V)((1.4 + ((ToNum(i_2176) % 3D) * 0.25)))), ((V)(((-ToNum(i_2176)) * 0.21))), ((V)("#ffb070")), ((V)(0.6)));
}, 1, "", true)), "concat", ref _mc2163[118], Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(2.4)), ((V)(0D)), ((V)("#ffd0a0")), ((V)(0.5))))), ((V)(6D))))));
}, 1, "", true);
corner_2114 = FnTup((V _arrowThis2188, int _argc2179, V j_2185, V y_2186, V sc_2187, V _a2184, V[] _rest2180) => {
double u_2189 = 0;
double v_2190 = 0;
double cy_2191 = 0;
double sy_2192 = 0;
u_2189 = (((SEqN(j_2185, 0D) || SEqN(j_2185, 3D)) ? A0_2105 : (-A0_2105)) * ToNum(sc_2187));
v_2190 = ((LtN(j_2185, 2D) ? A0_2105 : (-A0_2105)) * ToNum(sc_2187));
cy_2191 = FdLibm.Cos(YW_2104);
sy_2192 = FdLibm.Sin(YW_2104);
return new Tup(((V)(((u_2189 * cy_2191) - (v_2190 * sy_2192)))), y_2186, ((V)(((u_2189 * sy_2192) + (v_2190 * cy_2191)))));
return default;
}, 3, "", true);
SetC(D_2110, "layers", Arr(Lit(ref _sh[148], _ln[148], FnTup((V _arrowThis2200, int _argc2193, V P_2199, V _a2196, V _a2197, V _a2198, V[] _rest2194) => {
return new Tup(Call(solid_11, V.Undef, Lit(ref _sh[146], _ln[146], ((V)("y")), ((V)("rr")), Arr(((V)(0D)), ((V)(0D))), ((V)(A0_2105)), ((V)(A0_2105)), ((V)(0.3)), ((V)(YW_2104)), Arr(Arr(((V)(Y0_2106)), ((V)(0D)), ((V)(0.05))), Arr(((V)(Y1_2107)), ((V)(0D)), ((V)(1D))), Arr(((V)(Y2_2108)), ((V)(0D)), ((V)(0.6))), Arr(((V)(Y3_2109)), ((V)(0D)), ((V)(0.04)))), OB_2103, ((V)("gloss")), ((V)(1D)))));
}, 1, "build", true), Fn((V _arrowThis2209, int _argc2201, V p_2207, V s_2208, V _a2205, V _a2206, V[] _rest2202) => {
MC[] _mc2232 = _mc;
IC[] _ic2216 = _ic;
V W_2210 = default;
double k_2211 = 0;
JsStrBuf back_2212 = null;
JsStrBuf front_2213 = null;
JsStrBuf ed_2214 = null;
Tup q0_2215 = default;
W_2210 = Call(mkW_2113, V.Undef, p_2207);
k_2211 = ((ToNum(CallT(p_2207, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))).Get(1)) - ToNum(CallT(p_2207, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D))).Get(1))) / ToNum(GetC(X_9, "CA", ref _ic2216[164])));
back_2212 = new JsStrBuf("");
front_2213 = new JsStrBuf("");
ed_2214 = new JsStrBuf("");
InvokeC(FL_2111, "forEach", ref _mc2232[119], Fn((V _arrowThis2230, int _argc2217, V _a2219, V _a2220, V _a2221, V _a2222, V[] _rest2218) => {
V fl_2231 = default;
V x_2225 = default;
V z_2227 = default;
V i_2229 = default;
{ V _t2223 = ListOf(_a2219);
{ V _t2224 = GetIdx(_t2223, 0D);
x_2225 = _t2224; }
{ V _t2226 = GetIdx(_t2223, 1D);
z_2227 = _t2226; }
{ V _t2228 = GetIdx(_t2223, 2D);
i_2229 = _t2228; }
}
fl_2231 = Call(flames_76, V.Undef, Call(p_2207, V.Undef, x_2225, ((V)(WY_2101)), z_2227), ((V)((k_2211 * (GeN(i_2229, 8D) ? 0.9 : 0.8)))), Lit(ref _sh[147], _ln[147], ((V)(JsStrBuf.Begin().S("ob").V(i_2229).End())), ((V)(3D)), ((V)(4D)), ((V)((GeN(i_2229, 8D) ? 24D : 19D))), ((V)(3.2)), ((V)(2D)), ((V)((ToNum(i_2229) % 2D)))));
if ((((0.5 * ToNum(x_2225)) + (0.866 * ToNum(z_2227))) < 2D)) {
back_2212.V(fl_2231);
} else {
front_2213.V(fl_2231);
}
return default;
}, 1, "", true));
Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis2240, int _argc2233, V j_2239, V _a2236, V _a2237, V _a2238, V[] _rest2234) => {
MC[] _mc2252 = _mc;
Tup nx_2241 = default;
double dot_2242 = 0;
V pts_2243 = default;
nx_2241 = CallT(corner_2114, V.Undef, j_2239, ((V)(0D)), ((V)(1D)));
dot_2242 = ((((0.5 * ToNum(nx_2241.Get(0))) + (0.866 * ToNum(nx_2241.Get(2)))) / A0_2105) / 1.414);
if ((dot_2242 < (-0.35))) {
return default;
}
pts_2243 = InvokeC(Arr(Call(corner_2114, V.Undef, j_2239, ((V)(Y0_2106)), ((V)(0.05))), Call(corner_2114, V.Undef, j_2239, ((V)(Y1_2107)), ((V)(1D))), Call(corner_2114, V.Undef, j_2239, ((V)(Y2_2108)), ((V)(0.6))), Call(corner_2114, V.Undef, j_2239, ((V)(Y3_2109)), ((V)(0.04)))), "map", ref _mc2252[120], Fn((V _arrowThis2251, int _argc2244, V q_2250, V _a2247, V _a2248, V _a2249, V[] _rest2245) => {
return CallSpread1(p_2207, V.Undef, q_2250);
}, 1, "", true));
ed_2214.S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(pts_2243, "map", ref _mc2252[121], P2_21), "join", ref _mc2252[122], ((V)("L")))), "\" fill=\"none\" stroke=\"", ((dot_2242 > 0.6) ? "#f2e8ff" : "#9a88c8"), "\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((((dot_2242 > 0.6) ? 0.5 : 0.35) * k_2211))))), "\" opacity=\"", ToStr(Call(n4_20, V.Undef, ((V)((0.45 + (dot_2242 * 0.5)))))), "\"/>"));
return default;
}, 1, "", true));
Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis2260, int _argc2253, V j_2259, V _a2256, V _a2257, V _a2258, V[] _rest2254) => {
Tup a_2261 = default;
Tup b_2262 = default;
double nx_2263 = 0;
double nz_2264 = 0;
a_2261 = CallT(corner_2114, V.Undef, j_2259, ((V)(0D)), ((V)(1D)));
b_2262 = CallT(corner_2114, V.Undef, ((V)((ToNum(Add(j_2259, ((V)(1D)))) % 4D))), ((V)(0D)), ((V)(1D)));
nx_2263 = (ToNum(Add(a_2261.Get(0), b_2262.Get(0))) / 2D);
nz_2264 = (ToNum(Add(a_2261.Get(2), b_2262.Get(2))) / 2D);
if ((((0.5 * nx_2263) + (0.866 * nz_2264)) < 0D)) {
return default;
}
ed_2214.S(string.Concat("<path d=\"", ToStr(Call(quad_56, V.Undef, p_2207, Call(corner_2114, V.Undef, j_2259, ((V)(Y1_2107)), ((V)(1D))), Call(corner_2114, V.Undef, ((V)((ToNum(Add(j_2259, ((V)(1D)))) % 4D))), ((V)(Y1_2107)), ((V)(1D))), Call(corner_2114, V.Undef, ((V)((ToNum(Add(j_2259, ((V)(1D)))) % 4D))), ((V)((Y1_2107 + 34D))), ((V)(0.86))), Call(corner_2114, V.Undef, j_2259, ((V)((Y1_2107 + 34D))), ((V)(0.86))))), "\" fill=\"url(#o7fl)\" opacity=\"0.75\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.55;0.85;0.6;0.8;0.55")), ((V)(1.4)))), "</path><path d=\"", ToStr(Call(quad_56, V.Undef, p_2207, Call(corner_2114, V.Undef, j_2259, ((V)(Y0_2106)), ((V)(0.05))), Call(corner_2114, V.Undef, ((V)((ToNum(Add(j_2259, ((V)(1D)))) % 4D))), ((V)(Y0_2106)), ((V)(0.05))), Call(corner_2114, V.Undef, ((V)((ToNum(Add(j_2259, ((V)(1D)))) % 4D))), ((V)(Y1_2107)), ((V)(1D))), Call(corner_2114, V.Undef, j_2259, ((V)(Y1_2107)), ((V)(1D))))), "\" fill=\"#ff8a3a\" opacity=\"0.45\"/>"));
return default;
}, 1, "", true));
q0_2215 = CallT(p_2207, V.Undef, ((V)(0D)), ((V)(Y3_2109)), ((V)(0D)));
ed_2214.S(string.Concat("<circle cx=\"", ToStr(Call(f1_17, V.Undef, q0_2215.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, q0_2215.Get(1))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.6 * k_2211))))), "\" fill=\"#ffe0c0\" filter=\"url(#f7b)\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.4;1;0.4")), ((V)(2.4)))), "</circle>"));
return ((V)(JsStrBuf.Begin().V(GetC(W_2210, "svg", ref _ic2216[165])).S(back_2212.Str).S(string.Concat("<g>", ToStr(Call(atV_42, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)(string.Concat("0 ", ToStr(Call(f1_17, V.Undef, ((V)(((-4D) * k_2211)))))))), ((V)("0 0"))), ((V)(4.4)))), ToStr(s_2208), ed_2214.Str, "</g>")).S(front_2213.Str).End()));
return default;
}, 2, "wrap", true))), ref _ic2130[166]);
SetC(D_2110, "fx", Fn((V _arrowThis2272, int _argc2265, V c_2271, V _a2268, V _a2269, V _a2270, V[] _rest2266) => {
MC[] _mc2288 = _mc;
IC[] _ic2279 = _ic;
V p_2273 = default;
V k_2274 = default;
V W_2275 = default;
JsStrBuf f_2276 = null;
JsStrBuf un_2277 = null;
V defs_2278 = default;
p_2273 = GetC(c_2271, "p", ref _ic2279[167]);
k_2274 = GetC(c_2271, "k", ref _ic2279[168]);
W_2275 = Call(mkW_2113, V.Undef, p_2273);
f_2276 = JsStrBuf.Local("");
un_2277 = JsStrBuf.Local("");
defs_2278 = Add(Add(Add(Add(WDEF_69, FDEF_72), GetC(W_2275, "defs", ref _ic2279[169])), Call(G_46, V.Undef, ((V)("o7led")), Arr(Arr(((V)(0D)), ((V)("#ff7a22")), ((V)(0D))), Arr(((V)(0.82)), ((V)("#ff7a22")), ((V)(0D))), Arr(((V)(0.95)), ((V)("#ff9a4a")), ((V)(0.7))), Arr(((V)(1D)), ((V)("#ff7a22")), ((V)(0D)))), ((V)("cx=\"50%\" cy=\"50%\" r=\"50%\"")))), Call(L_47, V.Undef, ((V)("o7fl")), Arr(Arr(((V)(0D)), ((V)("#ff9a4a")), ((V)(0D))), Arr(((V)(1D)), ((V)("#ff7a22")), ((V)(0.7))))));
f_2276.S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((RB_2099 - 0.6))), ((V)((RB_2099 - 0.6))), ((V)(20D)), ((V)(((-PI_34) / 6D))), ((V)(((5D * PI_34) / 6D)))), "map", ref _mc2288[123], Fn((V _arrowThis2287, int _argc2280, V q_2286, V _a2283, V _a2284, V _a2285, V[] _rest2281) => {
return Call(P2_21, V.Undef, Call(p_2273, V.Undef, GetI(q_2286, 0), ((V)(TOP_2102)), GetI(q_2286, 1)));
}, 1, "", true)), "join", ref _mc2288[124], ((V)("L")))), "\" fill=\"none\" stroke=\"#c8b8ff\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.45 * ToNum(k_2274)))))), "\" opacity=\"0.55\"/>"));
f_2276.V(Call(smoke_77, V.Undef, Call(p_2273, V.Undef, ((V)(0D)), ((V)((WY_2101 + 30D))), ((V)(0D))), k_2274, Lit(ref _sh[149], _ln[149], ((V)("obs")), ((V)(4D)), ((V)(60D)), ((V)("#ffffff")), ((V)(0.12)), ((V)(6D)), ((V)(14D)))));
un_2277.V(Call(glowE_78, V.Undef, p_2273, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(60D)), ((V)(60D)), ((V)("#ff8a3a")), ((V)(0.35)), ((V)(1D))));
return Lit(ref _sh[150], _ln[150], defs_2278, ((V)(un_2277.Str)), ((V)(f_2276.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2273, V.Undef, ((V)(((-RB_2099) - 6D))), ((V)(0D)), ((V)(((-RB_2099) - 6D)))), Call(p_2273, V.Undef, ((V)((RB_2099 + 6D))), ((V)(0D)), ((V)((RB_2099 + 6D)))), Call(p_2273, V.Undef, ((V)(((-RB_2099) - 6D))), ((V)(0D)), ((V)((RB_2099 + 6D)))), Call(p_2273, V.Undef, ((V)((RB_2099 + 6D))), ((V)(0D)), ((V)(((-RB_2099) - 6D)))), Call(p_2273, V.Undef, ((V)(0D)), ((V)((Y3_2109 + 12D))), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2130[170]);
return D_2110;
return default;
}, 1, "", true), ref _ic383[171]);
SetC(N_33, "chiminea", Fn((V _arrowThis2296, int _argc2289, V S_2295, V _a2292, V _a2293, V _a2294, V[] _rest2290) => {
IC[] _ic2338 = _ic;
double BY_2297 = 0;
double R0_2298 = 0;
V TC_2299 = default;
double TM_2300 = 0;
V RG_2301 = default;
V Rb_2302 = default;
V D_2303 = default;
BY_2297 = 12D;
R0_2298 = 30D;
TC_2299 = ((V)("#c4683a"));
TM_2300 = (PI_34 / 6D);
RG_2301 = Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(3D)), ((V)(0.74))), Arr(((V)(9D)), ((V)(0.93))), Arr(((V)(17D)), ((V)(1D))), Arr(((V)(26D)), ((V)(0.95))), Arr(((V)(33D)), ((V)(0.78))), Arr(((V)(38D)), ((V)(0.56))), Arr(((V)(42D)), ((V)(0.4))), Arr(((V)(46D)), ((V)(0.3))), Arr(((V)(86D)), ((V)(0.27))), Arr(((V)(89D)), ((V)(0.31))), Arr(((V)(92D)), ((V)(0.3))));
Rb_2302 = Fn((V _arrowThis2311, int _argc2304, V y_2310, V _a2307, V _a2308, V _a2309, V[] _rest2305) => {
{
double i_2312 = 0;
i_2312 = 0D;
while (true) {
if (!((i_2312 < (ToNum(GetLen(RG_2301)) - 1D)))) break;
if (Le(y_2310, GetI(GetIdx(RG_2301, (i_2312 + 1D)), 0))) {
return ((V)((R0_2298 * ToNum(Call(lerp_48, V.Undef, GetI(GetIdx(RG_2301, i_2312), 1), GetI(GetIdx(RG_2301, (i_2312 + 1D)), 1), ((V)(((ToNum(y_2310) - ToNum(GetI(GetIdx(RG_2301, i_2312), 0))) / (ToNum(GetI(GetIdx(RG_2301, (i_2312 + 1D)), 0)) - ToNum(GetI(GetIdx(RG_2301, i_2312), 0)))))))))));
}
i_2312++;
}
}
return ((V)((R0_2298 * ToNum(GetI(GetIdx(RG_2301, (ToNum(GetLen(RG_2301)) - 1D)), 1)))));
return default;
}, 1, "", true);
D_2303 = Lit(ref _sh[152], _ln[152], ((V)(70D)), ((V)(70D)), ((V)(1D)), Fn((V _arrowThis2320, int _argc2314, V _a2316, V _a2317, V _a2318, V _a2319, V[] _rest2315) => {
return Lit(ref _sh[151], _ln[151], ((V)(30D)), ((V)(60D)));
}, 0, "glow", true));
SetC(D_2303, "build", Fn((V _arrowThis2328, int _argc2321, V P_2327, V _a2324, V _a2325, V _a2326, V[] _rest2322) => {
MC[] _mc2337 = _mc;
return Arr(Call(arcW_15, V.Undef, ((V)(0D)), ((V)((BY_2297 - 2D))), ((V)(0D)), ((V)(21D)), ((V)(21D)), ((V)(2.2)), ((V)(2D)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), ((V)("#1c1c1f")), Call(mt_29, V.Undef, Lit(ref _sh[153], _ln[153], ((V)(30D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(BY_2297)), ((V)(0D)), ((V)(R0_2298)), ((V)(46D)), TC_2299, Call(pt_32, V.Undef, Lit(ref _sh[154], _ln[154], ((V)(40D)), InvokeC(InvokeC(RG_2301, "slice", ref _mc2337[125], ((V)(0D)), ((V)(9D))), "map", ref _mc2337[126], FnTup((V _arrowThis2336, int _argc2329, V r_2335, V _a2332, V _a2333, V _a2334, V[] _rest2330) => {
return new Tup(GetI(r_2335, 0), ((V)(0D)), GetI(r_2335, 1));
}, 1, "", true))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((BY_2297 + 45D))), ((V)(0D)), ((V)((R0_2298 * 0.3))), ((V)(41D)), TC_2299, Call(pt_32, V.Undef, Lit(ref _sh[155], _ln[155], ((V)(28D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(41D)), ((V)(0D)), ((V)(0.9))))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((BY_2297 + 86D))), ((V)(0D)), ((V)((R0_2298 * 0.31))), ((V)(6D)), Call(shade7_49, V.Undef, TC_2299), Call(pt_32, V.Undef, Lit(ref _sh[156], _ln[156], ((V)(28D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(3D)), ((V)(0D)), ((V)(1.03))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))))))));
}, 1, "", true), ref _ic2338[172]);
SetC(D_2303, "fx", Fn((V _arrowThis2346, int _argc2339, V c_2345, V _a2342, V _a2343, V _a2344, V[] _rest2340) => {
MC[] _mc2379 = _mc;
IC[] _ic2366 = _ic;
V p_2347 = default;
V k_2348 = default;
JsStrBuf f_2349 = null;
JsStrBuf bk_2350 = null;
JsStrBuf un_2351 = null;
V defs_2352 = default;
V S3_2353 = default;
V outer_2354 = default;
V pth_2355 = default;
V OUT_2356 = default;
V INN_2357 = default;
V visClip_2358 = default;
JsStrBuf ins_2359 = null;
V L0_2360 = default;
V L1_2361 = default;
V L2_2362 = default;
V L3_2363 = default;
V ct_2364 = default;
double cr_2365 = 0;
p_2347 = GetC(c_2345, "p", ref _ic2366[173]);
k_2348 = GetC(c_2345, "k", ref _ic2366[174]);
f_2349 = new JsStrBuf("");
bk_2350 = new JsStrBuf("");
un_2351 = JsStrBuf.Local("");
defs_2352 = Add(Add(FDEF_72, Call(G_46, V.Undef, ((V)("c7in")), Arr(Arr(((V)(0D)), ((V)("#8a3414"))), Arr(((V)(0.55)), ((V)("#3a160c"))), Arr(((V)(1D)), ((V)("#120806")))), ((V)("cx=\"50%\" cy=\"80%\" r=\"75%\"")))), Call(L_47, V.Undef, ((V)("c7lip")), Arr(Arr(((V)(0D)), ((V)("#7a3a20"))), Arr(((V)(1D)), ((V)("#e0864a"))))));
InvokeC(Arr(((V)((TM_2300 + 0.2))), ((V)((TM_2300 + 2.3))), ((V)((TM_2300 + 4.4)))), "forEach", ref _mc2379[127], Fn((V _arrowThis2374, int _argc2367, V t_2373, V _a2370, V _a2371, V _a2372, V[] _rest2368) => {
V a_2375 = default;
V m_2376 = default;
V b_2377 = default;
V s_2378 = default;
a_2375 = Call(p_2347, V.Undef, ((V)((20D * FdLibm.Sin(ToNum(t_2373))))), ((V)((BY_2297 - 1D))), ((V)((20D * FdLibm.Cos(ToNum(t_2373))))));
m_2376 = Call(p_2347, V.Undef, ((V)((23D * FdLibm.Sin(ToNum(t_2373))))), ((V)(5D)), ((V)((23D * FdLibm.Cos(ToNum(t_2373))))));
b_2377 = Call(p_2347, V.Undef, ((V)((26D * FdLibm.Sin(ToNum(t_2373))))), ((V)(0.8)), ((V)((26D * FdLibm.Cos(ToNum(t_2373))))));
s_2378 = ((V)(JsStrBuf.Begin().V(Call(tube_60, V.Undef, Arr(a_2375, m_2376, b_2377), ((V)(1.6)), k_2348, ((V)("#26262a")), ((V)("#7a7a80")))).S(string.Concat("<path d=\"M", ToStr(Call(P2_21, V.Undef, b_2377)), "c", ToStr(Call(f1_17, V.Undef, ((V)((2D * ToNum(k_2348)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((0.4 * ToNum(k_2348)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((3D * ToNum(k_2348)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-2D) * ToNum(k_2348)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((1.2 * ToNum(k_2348)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-2.6) * ToNum(k_2348)))))), "\" fill=\"none\" stroke=\"#26262a\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.4 * ToNum(k_2348)))))), "\" stroke-linecap=\"round\"/>")).End()));
if (GtN(Call(facing_58, V.Undef, t_2373), (-0.1))) {
f_2349.V(s_2378);
} else {
bk_2350.V(s_2378);
}
return default;
}, 1, "", true));
S3_2353 = Fn((V _arrowThis2389, int _argc2380, V u_2386, V yr_2387, V d_2388, V _a2385, V[] _rest2381) => {
double R_2390 = 0;
double th_2391 = 0;
R_2390 = (ToNum(Call(Rb_2302, V.Undef, yr_2387)) - ToNum((d_2388 is var _t2392 && Truthy(_t2392) ? _t2392 : ((V)(0D)))));
th_2391 = (TM_2300 + (ToNum(u_2386) / Max(4D, ToNum(Call(Rb_2302, V.Undef, yr_2387)))));
return Call(p_2347, V.Undef, ((V)((R_2390 * FdLibm.Sin(th_2391)))), Add(((V)(BY_2297)), yr_2387), ((V)((R_2390 * FdLibm.Cos(th_2391)))));
return default;
}, 3, "", true);
outer_2354 = Call(Fn((V _arrowThis2399, int _argc2393, V _a2395, V _a2396, V _a2397, V _a2398, V[] _rest2394) => {
V o_2400 = default;
o_2400 = Arr();
Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis2408, int _argc2401, V i_2407, V _a2404, V _a2405, V _a2406, V[] _rest2402) => {
MC[] _mc2409 = _mc;
return PushC(o_2400, ref _mc2409[128], Arr(((V)((-14D))), ((V)((5D + ((12D * ToNum(i_2407)) / 8D))))));
}, 1, "", true));
Call(rep_18, V.Undef, ((V)(17D)), Fn((V _arrowThis2417, int _argc2410, V i_2416, V _a2413, V _a2414, V _a2415, V[] _rest2411) => {
MC[] _mc2419 = _mc;
double a_2418 = 0;
a_2418 = (PI_34 + ((ToNum(i_2416) / 16D) * PI_34));
PushC(o_2400, ref _mc2419[129], Arr(((V)((14D * FdLibm.Cos(a_2418)))), ((V)((17D - (9D * FdLibm.Sin(a_2418)))))));
return default;
}, 1, "", true));
Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis2427, int _argc2420, V i_2426, V _a2423, V _a2424, V _a2425, V[] _rest2421) => {
MC[] _mc2428 = _mc;
return PushC(o_2400, ref _mc2428[130], Arr(((V)(14D)), ((V)((17D - ((12D * ToNum(i_2426)) / 8D))))));
}, 1, "", true));
return o_2400;
return default;
}, 0, "", true), V.Undef);
pth_2355 = Fn((V _arrowThis2437, int _argc2429, V pts_2435, V d_2436, V _a2433, V _a2434, V[] _rest2430) => {
MC[] _mc2450 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_2435, "map", ref _mc2450[131], Fn((V _arrowThis2449, int _argc2438, V _a2440, V _a2441, V _a2442, V _a2443, V[] _rest2439) => {
V u_2446 = default;
V y_2448 = default;
{ V _t2444 = ListOf(_a2440);
{ V _t2445 = GetIdx(_t2444, 0D);
u_2446 = _t2445; }
{ V _t2447 = GetIdx(_t2444, 1D);
y_2448 = _t2447; }
}
return Call(P2_21, V.Undef, Call(S3_2353, V.Undef, u_2446, y_2448, d_2436));
}, 1, "", true)), "join", ref _mc2450[132], ((V)("L")))).S("Z").End()));
}, 2, "", true);
OUT_2356 = Call(pth_2355, V.Undef, outer_2354, ((V)((-0.2))));
INN_2357 = Call(pth_2355, V.Undef, InvokeC(outer_2354, "map", ref _mc2379[133], FnTup((V _arrowThis2462, int _argc2451, V _a2453, V _a2454, V _a2455, V _a2456, V[] _rest2452) => {
V u_2459 = default;
V y_2461 = default;
{ V _t2457 = ListOf(_a2453);
{ V _t2458 = GetIdx(_t2457, 0D);
u_2459 = _t2458; }
{ V _t2460 = GetIdx(_t2457, 1D);
y_2461 = _t2460; }
}
return new Tup(((V)((ToNum(u_2459) * 0.84))), ((V)((6D + ((ToNum(y_2461) - 5D) * 0.86)))));
}, 1, "", true)), ((V)(3.4)));
{
JsStrBuf bnd_2463 = null;
V vis_2464 = default;
V line_2465 = default;
bnd_2463 = new JsStrBuf("");
vis_2464 = Fn((V _arrowThis2473, int _argc2466, V yr_2472, V _a2469, V _a2470, V _a2471, V[] _rest2467) => {
return Call(rep_18, V.Undef, ((V)(37D)), Fn((V _arrowThis2481, int _argc2474, V i_2480, V _a2477, V _a2478, V _a2479, V[] _rest2475) => {
return ((V)((((-1.5) + (ToNum(i_2480) / 12D)) * ToNum(Call(Rb_2302, V.Undef, yr_2472)))));
}, 1, "", true));
}, 1, "", true);
line_2465 = Fn((V _arrowThis2491, int _argc2482, V yr_2488, V col_2489, V w_2490, V _a2487, V[] _rest2483) => {
MC[] _mc2500 = _mc;
return ((V)(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(Call(vis_2464, V.Undef, yr_2488), "map", ref _mc2500[134], Fn((V _arrowThis2499, int _argc2492, V u_2498, V _a2495, V _a2496, V _a2497, V[] _rest2493) => {
return Call(P2_21, V.Undef, Call(S3_2353, V.Undef, u_2498, yr_2488, ((V)((-0.1)))));
}, 1, "", true)), "join", ref _mc2500[135], ((V)("L")))), "\" fill=\"none\" stroke=\"", ToStr(col_2489), "\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(w_2490) * ToNum(k_2348)))))), "\" stroke-linecap=\"round\"/>")));
}, 3, "", true);
bnd_2463.V(Add(Call(line_2465, V.Undef, ((V)(29.6)), ((V)("#2a5aa8")), ((V)(0.9))), Call(line_2465, V.Undef, ((V)(36D)), ((V)("#2a5aa8")), ((V)(0.9))))).S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(Call(vis_2464, V.Undef, ((V)(32.8))), "map", ref _mc2379[136], Fn((V _arrowThis2509, int _argc2501, V u_2507, V i_2508, V _a2505, V _a2506, V[] _rest2502) => {
return Call(P2_21, V.Undef, Call(S3_2353, V.Undef, u_2507, ((V)((NumTruthy((ToNum(i_2508) % 2D)) ? 31.2 : 34.4))), ((V)((-0.1)))));
}, 2, "", true)), "join", ref _mc2379[137], ((V)("L")))), "\" fill=\"none\" stroke=\"#f6efe0\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.7 * ToNum(k_2348)))))), "\" stroke-linejoin=\"round\"/>"));
InvokeC(Call(vis_2464, V.Undef, ((V)(32.8))), "forEach", ref _mc2379[138], Fn((V _arrowThis2518, int _argc2510, V u_2516, V i_2517, V _a2514, V _a2515, V[] _rest2511) => {
Tup q_2519 = default;
if (NumTruthy((ToNum(i_2517) % 2D))) {
return default;
}
q_2519 = CallT(S3_2353, V.Undef, u_2516, ((V)(32.8)), ((V)((-0.1))));
bnd_2463.S(string.Concat("<circle cx=\"", ToStr(Call(f1_17, V.Undef, q_2519.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, q_2519.Get(1))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.55 * ToNum(k_2348)))))), "\" fill=\"", (NumTruthy((ToNum(i_2517) % 4D)) ? "#f2c14a" : "#2fa89a"), "\"/>"));
return default;
}, 2, "", true));
f_2349.S(bnd_2463.Str);
}
visClip_2358 = ((V)(""));
f_2349.S(string.Concat("<path d=\"", ToStr(OUT_2356), "\" fill=\"url(#c7lip)\"/><path d=\"", ToStr(INN_2357), "\" fill=\"url(#c7in)\"/>"));
ins_2359 = new JsStrBuf("");
L0_2360 = Call(S3_2353, V.Undef, ((V)((-8D))), ((V)(7.4)), ((V)(9D)));
L1_2361 = Call(S3_2353, V.Undef, ((V)(8D)), ((V)(8.2)), ((V)(8D)));
L2_2362 = Call(S3_2353, V.Undef, ((V)((-7D))), ((V)(8.4)), ((V)(6D)));
L3_2363 = Call(S3_2353, V.Undef, ((V)(7D)), ((V)(7.2)), ((V)(11D)));
ins_2359.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(Add(GetI(L0_2360, 0), GetI(L1_2361, 0))) / 2D))))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(Add(GetI(L0_2360, 1), GetI(L1_2361, 1))) / 2D) + (1.4 * ToNum(k_2348))))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((11D * ToNum(k_2348)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((2.6 * ToNum(k_2348)))))), "\" fill=\"#ff6a1a\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.7;0.9;0.6")), ((V)(1.1)))), "</ellipse>"));
InvokeC(Arr(Arr(L0_2360, L1_2361), Arr(L2_2362, L3_2363)), "forEach", ref _mc2379[139], Fn((V _arrowThis2531, int _argc2520, V _a2522, V _a2523, V _a2524, V _a2525, V[] _rest2521) => {
V a_2528 = default;
V b_2530 = default;
{ V _t2526 = ListOf(_a2522);
{ V _t2527 = GetIdx(_t2526, 0D);
a_2528 = _t2527; }
{ V _t2529 = GetIdx(_t2526, 1D);
b_2530 = _t2529; }
}
return ((V)(ins_2359.S(string.Concat("<path d=\"M", ToStr(Call(P2_21, V.Undef, a_2528)), "L", ToStr(Call(P2_21, V.Undef, b_2530)), "\" stroke=\"#2a1608\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((3.6 * ToNum(k_2348)))))), "\" stroke-linecap=\"round\"/><path d=\"M", ToStr(Call(P2_21, V.Undef, a_2528)), "L", ToStr(Call(P2_21, V.Undef, b_2530)), "\" stroke=\"#5a3418\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((2.6 * ToNum(k_2348)))))), "\" stroke-linecap=\"round\"/><path d=\"M", ToStr(Call(P2_21, V.Undef, a_2528)), "L", ToStr(Call(P2_21, V.Undef, b_2530)), "\" stroke=\"#ff7a2a\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.5 * ToNum(k_2348)))))), "\" stroke-dasharray=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.4 * ToNum(k_2348)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((2D * ToNum(k_2348)))))), "\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.4;1;0.5")), ((V)(0.9)))), "</path><circle cx=\"", ToStr(Call(f1_17, V.Undef, GetI(b_2530, 0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, GetI(b_2530, 1))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.3 * ToNum(k_2348)))))), "\" fill=\"#ff9a3a\"/>")).Str));
}, 1, "", true));
ins_2359.V(Call(flames_76, V.Undef, Call(S3_2353, V.Undef, ((V)(0D)), ((V)(8.6)), ((V)(7D))), ((V)((ToNum(k_2348) * 0.95))), Lit(ref _sh[157], _ln[157], ((V)("chim")), ((V)(6D)), ((V)(8D)), ((V)(20D)), ((V)(3.6)), ((V)(3D)))));
f_2349.S(string.Concat("<g clip-path=\"url(#c7m)\">", ins_2359.Str, "</g>")).S(string.Concat("<path d=\"", ToStr(INN_2357), "\" fill=\"none\" stroke=\"#2a120a\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.6 * ToNum(k_2348)))))), "\" opacity=\"0.7\"/>"));
ct_2364 = Call(p_2347, V.Undef, ((V)(0D)), ((V)((BY_2297 + 92D))), ((V)(0D)));
cr_2365 = (ToNum(Call(Rb_2302, V.Undef, ((V)(92D)))) - 2D);
f_2349.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, GetI(ct_2364, 0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, GetI(ct_2364, 1))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)(((cr_2365 * ToNum(k_2348)) * 1.02))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((((cr_2365 * ToNum(k_2348)) * ToNum(GetC(X_9, "SA", ref _ic2366[175]))) * 1.02))))), "\" fill=\"#2a120a\"/><ellipse cx=\"", ToStr(Call(f1_17, V.Undef, GetI(ct_2364, 0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, GetI(ct_2364, 1))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)(((cr_2365 * ToNum(k_2348)) * 0.6))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((((cr_2365 * ToNum(k_2348)) * ToNum(GetC(X_9, "SA", ref _ic2366[176]))) * 0.6))))), "\" fill=\"#ff7a2a\" opacity=\"0.7\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.4;0.85;0.5")), ((V)(1.4)))), "</ellipse>"));
f_2349.V(Call(smoke_77, V.Undef, ct_2364, k_2348, Lit(ref _sh[158], _ln[158], ((V)("chs")), ((V)(5D)), ((V)(50D)), ((V)("#9a948e")), ((V)(0.38)), ((V)(4.6)), ((V)(11D)), ((V)(18D))))).S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, ct_2364)), ") scale(", ToStr(Call(n4_20, V.Undef, k_2348)), ")\">", ToStr(Call(embers_75, V.Undef, Call(rng_19, V.Undef, ((V)("che"))), ((V)(4D)), ((V)(6D)), ((V)(8D)))), "</g>"));
un_2351.V(Call(glowE_78, V.Undef, p_2347, ((V)((34D * FdLibm.Sin(TM_2300)))), ((V)(0D)), ((V)((34D * FdLibm.Cos(TM_2300)))), ((V)(26D)), ((V)(18D)), ((V)("#ff8a3a")), ((V)(0.45)), ((V)(1D))));
return Lit(ref _sh[159], _ln[159], ((V)(JsStrBuf.Begin().V(defs_2352).S(string.Concat("<clipPath id=\"c7m\"><path d=\"", ToStr(INN_2357), "\"/></clipPath>")).V(visClip_2358).End())), ((V)(bk_2350.Str)), ((V)(un_2351.Str)), ((V)(f_2349.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2347, V.Undef, ((V)((-34D))), ((V)(0D)), ((V)((-34D)))), Call(p_2347, V.Undef, ((V)(34D)), ((V)(0D)), ((V)(34D))), Call(p_2347, V.Undef, ((V)((-34D))), ((V)(0D)), ((V)(34D))), Call(p_2347, V.Undef, ((V)(34D)), ((V)(0D)), ((V)((-34D)))), Call(p_2347, V.Undef, ((V)(0D)), ((V)(((BY_2297 + 92D) + 50D))), ((V)(0D))), Call(p_2347, V.Undef, ((V)(18D)), ((V)(((BY_2297 + 92D) + 50D))), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2338[177]);
return D_2303;
return default;
}, 1, "", true), ref _ic383[178]);
SetC(N_33, "bowlPit", Fn((V _arrowThis2539, int _argc2532, V S_2538, V _a2535, V _a2536, V _a2537, V[] _rest2533) => {
IC[] _ic2564 = _ic;
V lit_2540 = default;
double BY_2541 = 0;
double RT_2542 = 0;
double LY_2543 = 0;
double LR_2544 = 0;
double LI_2545 = 0;
double AY_2546 = 0;
V STL_2547 = default;
V D_2548 = default;
lit_2540 = Call(isPlay_38, V.Undef, S_2538);
BY_2541 = 13D;
RT_2542 = 33D;
LY_2543 = 31.2;
LR_2544 = 37.5;
LI_2545 = 32D;
AY_2546 = 21D;
STL_2547 = ((V)("#34363b"));
D_2548 = Lit(ref _sh[161], _ln[161], ((V)(84D)), ((V)(84D)), ((V)(1D)), (Truthy(lit_2540) ? Fn((V _arrowThis2555, int _argc2549, V _a2551, V _a2552, V _a2553, V _a2554, V[] _rest2550) => {
return Lit(ref _sh[160], _ln[160], ((V)(30D)), ((V)(70D)));
}, 0, "", true) : V.Undef));
SetC(D_2548, "build", FnTup((V _arrowThis2563, int _argc2556, V P_2562, V _a2559, V _a2560, V _a2561, V[] _rest2557) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(10.5)), ((V)(0D)), ((V)(9D)), ((V)(2.6)), ((V)("#222428")), Call(mt_29, V.Undef, Lit(ref _sh[162], _ln[162], ((V)(16D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(BY_2541)), ((V)(0D)), ((V)(RT_2542)), ((V)(17D)), STL_2547, Call(mt_29, V.Undef, Lit(ref _sh[163], _ln[163], ((V)(44D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.42))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(17D)), ((V)(0D)), ((V)(1D)))), ((V)(1D))))), Call(arcW_15, V.Undef, ((V)(0D)), ((V)((LY_2543 - 1.6))), ((V)(0D)), ((V)(LR_2544)), ((V)(LR_2544)), ((V)((LR_2544 - LI_2545))), ((V)(1.6)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), ((V)("#2a2c30")), Call(mt_29, V.Undef, Lit(ref _sh[164], _ln[164], ((V)(52D)), ((V)(1D))))));
}, 1, "", true), ref _ic2564[179]);
SetC(D_2548, "fx", Fn((V _arrowThis2572, int _argc2565, V c_2571, V _a2568, V _a2569, V _a2570, V[] _rest2566) => {
MC[] _mc2593 = _mc;
IC[] _ic2582 = _ic;
V p_2573 = default;
V k_2574 = default;
JsStrBuf f_2575 = null;
JsStrBuf bk_2576 = null;
JsStrBuf un_2577 = null;
V defs_2578 = default;
JsStrBuf ins_2579 = null;
V RR_2580 = default;
V log_2581 = default;
p_2573 = GetC(c_2571, "p", ref _ic2582[180]);
k_2574 = GetC(c_2571, "k", ref _ic2582[181]);
f_2575 = new JsStrBuf("");
bk_2576 = new JsStrBuf("");
un_2577 = JsStrBuf.Local("");
defs_2578 = ((V)(JsStrBuf.Begin().V(Add(Add(FDEF_72, Call(G_46, V.Undef, ((V)("b7in")), Arr(Arr(((V)(0D)), ((V)("#151517"))), Arr(((V)(0.6)), ((V)("#1e1f22"))), Arr(((V)(0.85)), ((V)("#3a3c41"))), Arr(((V)(1D)), ((V)("#55585e")))), ((V)("cx=\"50%\" cy=\"58%\" r=\"55%\"")))), Call(G_46, V.Undef, ((V)("b7ash")), Arr(Arr(((V)(0D)), ((V)((Truthy(lit_2540) ? "#ff7a2a" : "#45413d")))), Arr(((V)(0.5)), ((V)((Truthy(lit_2540) ? "#a8422a" : "#5e5953")))), Arr(((V)(1D)), ((V)((Truthy(lit_2540) ? "#b8b2aa" : "#857f77"))))), ((V)("cx=\"50%\" cy=\"50%\" r=\"50%\""))))).S(string.Concat("<clipPath id=\"b7rim\"><path d=\"", ToStr(Call(sp_55, V.Undef, p_2573, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(LI_2545)), ((V)(LI_2545)), ((V)(60D))), ((V)(LY_2543)))), "\"/></clipPath><clipPath id=\"b7up\"><path d=\"", ToStr(Call(aboveFront_59, V.Undef, p_2573, ((V)(LR_2544)), ((V)(LY_2543)))), "\"/></clipPath>")).End()));
InvokeC(Arr(((V)((PI_34 / 12D))), ((V)(((PI_34 / 12D) + (PI_34 / 2D)))), ((V)(((PI_34 / 12D) + PI_34))), ((V)(((PI_34 / 12D) + (1.5 * PI_34))))), "forEach", ref _mc2593[140], Fn((V _arrowThis2590, int _argc2583, V t_2589, V _a2586, V _a2587, V _a2588, V[] _rest2584) => {
V pts_2591 = default;
V s_2592 = default;
pts_2591 = Arr(Call(p_2573, V.Undef, ((V)((10D * FdLibm.Sin(ToNum(t_2589))))), ((V)(11D)), ((V)((10D * FdLibm.Cos(ToNum(t_2589)))))), Call(p_2573, V.Undef, ((V)((24D * FdLibm.Sin(ToNum(t_2589))))), ((V)(9.5)), ((V)((24D * FdLibm.Cos(ToNum(t_2589)))))), Call(p_2573, V.Undef, ((V)((33D * FdLibm.Sin(ToNum(t_2589))))), ((V)(0.8)), ((V)((33D * FdLibm.Cos(ToNum(t_2589)))))));
s_2592 = ((V)(JsStrBuf.Begin().V(Call(tube_60, V.Undef, pts_2591, ((V)(1.9)), k_2574, ((V)("#2c2e33")), ((V)("#8a8f98")))).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, GetI(GetI(pts_2591, 2), 0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, Add(GetI(GetI(pts_2591, 2), 1), ((V)((0.4 * ToNum(k_2574))))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((2.6 * ToNum(k_2574)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.1 * ToNum(k_2574)))))), "\" fill=\"#141416\"/>")).End()));
if (GtN(Call(facing_58, V.Undef, t_2589), 0D)) {
f_2575.V(s_2592);
} else {
bk_2576.V(s_2592);
}
return default;
}, 1, "", true));
Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis2601, int _argc2594, V i_2600, V _a2597, V _a2598, V _a2599, V[] _rest2595) => {
double th_2602 = 0;
Tup q_2603 = default;
th_2602 = ((-0.9) + (ToNum(i_2600) * 0.4));
if (LtN(Call(facing_58, V.Undef, ((V)(th_2602))), 0.1)) {
return default;
}
q_2603 = CallT(p_2573, V.Undef, ((V)(((RT_2542 - 0.5) * FdLibm.Sin(th_2602)))), ((V)((LY_2543 - 4.5))), ((V)(((RT_2542 - 0.5) * FdLibm.Cos(th_2602)))));
f_2575.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, q_2603.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, q_2603.Get(1))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((5D * ToNum(k_2574)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((2.2 * ToNum(k_2574)))))), "\" fill=\"#0c0c0e\" opacity=\"0.4\" filter=\"url(#f7b)\"/>"));
return default;
}, 1, "", true));
ins_2579 = new JsStrBuf(string.Concat("<path d=\"", ToStr(Call(sp_55, V.Undef, p_2573, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(LI_2545)), ((V)(LI_2545)), ((V)(60D))), ((V)(LY_2543)))), "\" fill=\"url(#b7in)\"/><g transform=\"", ToStr(Call(planeH_25, V.Undef, p_2573, ((V)(AY_2546)))), "\"><ellipse rx=\"24\" ry=\"24\" fill=\"url(#b7ash)\"/>"));
RR_2580 = Call(rng_19, V.Undef, ((V)("pitc")));
Call(rep_18, V.Undef, ((V)(26D)), Fn((V _arrowThis2611, int _argc2604, V i_2610, V _a2607, V _a2608, V _a2609, V[] _rest2605) => {
double a_2612 = 0;
double r_2613 = 0;
double x_2614 = 0;
double z_2615 = 0;
a_2612 = ((ToNum(Call(RR_2580, V.Undef)) * 2D) * PI_34);
r_2613 = (System.Math.Sqrt(ToNum(Call(RR_2580, V.Undef))) * 20D);
x_2614 = (r_2613 * FdLibm.Cos(a_2612));
z_2615 = (r_2613 * FdLibm.Sin(a_2612));
ins_2579.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, ((V)(x_2614)))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)(z_2615)))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, Add(((V)(1.4)), Call(RR_2580, V.Undef)))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.1 + (ToNum(Call(RR_2580, V.Undef)) * 0.8)))))), "\" fill=\"", (Truthy(lit_2540) ? (NumTruthy((ToNum(i_2610) % 3D)) ? "#ff5a1a" : "#ffb347") : (NumTruthy((ToNum(i_2610) % 3D)) ? "#1d1c1b" : "#3a3836")), "\">", ToStr((Truthy(lit_2540) ? Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.55;1;0.6")), Call(n4_20, V.Undef, Add(((V)(0.8)), Call(RR_2580, V.Undef))), Call(n4_20, V.Undef, ((V)((-ToNum(Call(RR_2580, V.Undef))))))) : ((V)("")))), "</ellipse>"));
return default;
}, 1, "", true));
ins_2579.S("</g>");
log_2581 = Fn((V _arrowThis2624, int _argc2616, V a_2622, V b_2623, V _a2620, V _a2621, V[] _rest2617) => {
V A_2625 = default;
V Bq_2626 = default;
A_2625 = CallSpread1(p_2573, V.Undef, a_2622);
Bq_2626 = CallSpread1(p_2573, V.Undef, b_2623);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(P2_21, V.Undef, A_2625)), "L", ToStr(Call(P2_21, V.Undef, Bq_2626)), "\" stroke=\"#1a120c\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((4.8 * ToNum(k_2574)))))), "\" stroke-linecap=\"round\"/><path d=\"M", ToStr(Call(P2_21, V.Undef, A_2625)), "L", ToStr(Call(P2_21, V.Undef, Bq_2626)), "\" stroke=\"", (Truthy(lit_2540) ? "#3a2416" : "#6e4a2c"), "\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((3.8 * ToNum(k_2574)))))), "\" stroke-linecap=\"round\"/><path d=\"M", ToStr(Call(P2_21, V.Undef, A_2625)), "L", ToStr(Call(P2_21, V.Undef, Bq_2626)), "\" stroke=\"", (Truthy(lit_2540) ? "#ff6a1a" : "#9a7048"), "\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.6 * ToNum(k_2574)))))), "\" stroke-dasharray=\"", ToStr(Call(f1_17, V.Undef, ((V)((2D * ToNum(k_2574)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((1.6 * ToNum(k_2574)))))), "\" transform=\"translate(0 ", ToStr(Call(f1_17, V.Undef, ((V)(((-0.9) * ToNum(k_2574)))))), ")\">", ToStr((Truthy(lit_2540) ? Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.4;1;0.5")), ((V)(1D))) : ((V)("")))), "</path><circle cx=\"", ToStr(Call(f1_17, V.Undef, GetI(Bq_2626, 0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, GetI(Bq_2626, 1))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.9 * ToNum(k_2574)))))), "\" fill=\"", (Truthy(lit_2540) ? "#ff8a3a" : "#d1aa78"), "\" stroke=\"#5a3a20\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.3 * ToNum(k_2574)))))), "\"/><circle cx=\"", ToStr(Call(f1_17, V.Undef, GetI(Bq_2626, 0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, GetI(Bq_2626, 1))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.9 * ToNum(k_2574)))))), "\" fill=\"none\" stroke=\"#8a5a34\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.2 * ToNum(k_2574)))))), "\"/>")));
return default;
}, 2, "", true);
ins_2579.V(Add(Add(Call(log_2581, V.Undef, Arr(((V)((-15D))), ((V)(22.5)), ((V)((-4D)))), Arr(((V)(14D)), ((V)(25.5)), ((V)(5D)))), Call(log_2581, V.Undef, Arr(((V)((-9D))), ((V)(23.5)), ((V)(12D))), Arr(((V)(12D)), ((V)(26D)), ((V)((-9D)))))), Call(log_2581, V.Undef, Arr(((V)(2D)), ((V)(22.5)), ((V)((-15D)))), Arr(((V)((-1D))), ((V)(27.5)), ((V)(12D))))));
f_2575.S(string.Concat("<g clip-path=\"url(#b7rim)\">", ins_2579.Str, "</g>"));
if (Truthy(lit_2540)) {
f_2575.S(string.Concat("<g clip-path=\"url(#b7up)\">", ToStr(Add(Add(Call(flames_76, V.Undef, Call(p_2573, V.Undef, ((V)(0D)), ((V)(25D)), ((V)(0D))), k_2574, Lit(ref _sh[165], _ln[165], ((V)("pit")), ((V)(7D)), ((V)(11D)), ((V)(28D)), ((V)(3.8)), ((V)(6D)))), Call(flames_76, V.Undef, Call(p_2573, V.Undef, ((V)((-10D))), ((V)(23D)), ((V)(6D))), ((V)((ToNum(k_2574) * 0.7))), Lit(ref _sh[166], _ln[166], ((V)("pit2")), ((V)(3D)), ((V)(4D)), ((V)(16D)), ((V)(1D)), ((V)(0D))))), Call(flames_76, V.Undef, Call(p_2573, V.Undef, ((V)(10D)), ((V)(23D)), ((V)((-4D)))), ((V)((ToNum(k_2574) * 0.7))), Lit(ref _sh[167], _ln[167], ((V)("pit3")), ((V)(3D)), ((V)(4D)), ((V)(15D)), ((V)(1D)), ((V)(0D)))))), "</g>"));
f_2575.S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((LI_2545 + 0.5))), ((V)((LI_2545 + 0.5))), ((V)(20D)), ((V)(((5D * PI_34) / 6D))), ((V)(((11D * PI_34) / 6D)))), "map", ref _mc2593[141], Fn((V _arrowThis2634, int _argc2627, V q_2633, V _a2630, V _a2631, V _a2632, V[] _rest2628) => {
return Call(P2_21, V.Undef, Call(p_2573, V.Undef, GetI(q_2633, 0), ((V)(LY_2543)), GetI(q_2633, 1)));
}, 1, "", true)), "join", ref _mc2593[142], ((V)("L")))), "\" fill=\"none\" stroke=\"#ff9a4a\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.4 * ToNum(k_2574)))))), "\" opacity=\"0.55\" filter=\"url(#f7b)\"/>"));
f_2575.V(Call(smoke_77, V.Undef, Call(p_2573, V.Undef, ((V)(0D)), ((V)(52D)), ((V)(0D))), k_2574, Lit(ref _sh[168], _ln[168], ((V)("pits")), ((V)(6D)), ((V)(60D)), ((V)(0.3)), ((V)(5D)), ((V)(14D)), ((V)(16D)))));
un_2577.V(Call(glowE_78, V.Undef, p_2573, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(52D)), ((V)(52D)), ((V)("#ff8a3a")), ((V)(0.5)), ((V)(1D))));
}
f_2575.V(Add(Add(Call(tube_60, V.Undef, Arr(Call(p_2573, V.Undef, ((V)((-30D))), ((V)(0.6)), ((V)(28D))), Call(p_2573, V.Undef, ((V)((-27D))), ((V)(31.4)), ((V)(17D)))), ((V)(0.8)), k_2574, ((V)("#3a3c42")), ((V)("#a0a6b0"))), Call(tube_60, V.Undef, Arr(Call(p_2573, V.Undef, ((V)((-27D))), ((V)(31.4)), ((V)(17D))), Call(p_2573, V.Undef, ((V)((-26.2))), ((V)(34D)), ((V)(15.4)))), ((V)(1.3)), k_2574, ((V)("#6e4a2c")), ((V)("#c09060")))), Call(tube_60, V.Undef, Arr(Call(p_2573, V.Undef, ((V)((-30D))), ((V)(0.6)), ((V)(28D))), Call(p_2573, V.Undef, ((V)((-32.4))), ((V)(2.6)), ((V)(29.4)))), ((V)(0.8)), k_2574, ((V)("#3a3c42")), ((V)("#a0a6b0")))));
return Lit(ref _sh[169], _ln[169], defs_2578, ((V)(bk_2576.Str)), ((V)(un_2577.Str)), ((V)(f_2575.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2573, V.Undef, ((V)((-40D))), ((V)(0D)), ((V)((-40D)))), Call(p_2573, V.Undef, ((V)(40D)), ((V)(0D)), ((V)(40D))), Call(p_2573, V.Undef, ((V)((-40D))), ((V)(0D)), ((V)(40D))), Call(p_2573, V.Undef, ((V)(40D)), ((V)(0D)), ((V)((-40D)))), Call(p_2573, V.Undef, ((V)(0D)), ((V)((Truthy(lit_2540) ? 112D : 34D))), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2564[182]);
return D_2548;
return default;
}, 1, "", true), ref _ic383[183]);
SetC(N_33, "kettle", Fn((V _arrowThis2642, int _argc2635, V S_2641, V _a2638, V _a2639, V _a2640, V[] _rest2636) => {
IC[] _ic2662 = _ic;
double TM0_2643 = 0;
V lit_2644 = default;
V RED_2645 = default;
double BY_2646 = 0;
double BR_2647 = 0;
double RY_2648 = 0;
V LID_2649 = default;
V D_2650 = default;
V LEG_2651 = default;
V closedLid_2652 = default;
V hungLid_2653 = default;
TM0_2643 = (PI_34 / 6D);
lit_2644 = Call(isPlay_38, V.Undef, S_2641);
RED_2645 = ((V)("#c41e26"));
BY_2646 = 40D;
BR_2647 = 27D;
RY_2648 = 58.8;
LID_2649 = Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.96))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.84))), Arr(((V)(15D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(18D)), ((V)(0D)), ((V)(0.3))), Arr(((V)(19D)), ((V)(0D)), ((V)(0.1))));
D_2650 = Lit(ref _sh[170], _ln[170], ((V)(80D)), ((V)(80D)), ((V)(1D)));
LEG_2651 = Arr(((V)((PI_34 / 6D))), ((V)(((PI_34 / 6D) + 2.1))), ((V)(((PI_34 / 6D) + 4.2))));
SetC(D_2650, "build", FnTup((V _arrowThis2661, int _argc2654, V P_2660, V _a2657, V _a2658, V _a2659, V[] _rest2655) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(BY_2646)), ((V)(0D)), ((V)(BR_2647)), ((V)(18D)), RED_2645, Call(cer_31, V.Undef, Lit(ref _sh[171], _ln[171], ((V)(44D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.32))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.66))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(18D)), ((V)(0D)), ((V)(1D)))), ((V)(1D))))), Call(arcW_15, V.Undef, ((V)(0D)), ((V)((RY_2648 - 1.4))), ((V)(0D)), ((V)((BR_2647 + 0.6))), ((V)((BR_2647 + 0.6))), ((V)(1.4)), ((V)(1.4)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), CH_36, Call(mt_29, V.Undef, Lit(ref _sh[172], _ln[172], ((V)(44D)), ((V)(1D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(31D)), ((V)(0D)), ((V)(10D)), ((V)(4D)), CH_36, Call(mt_29, V.Undef, Lit(ref _sh[173], _ln[173], ((V)(24D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.72))), Arr(((V)(4D)), ((V)(0D)), ((V)(1D)))), ((V)(1D))))));
}, 1, "", true), ref _ic2662[184]);
closedLid_2652 = Fn((V _arrowThis2670, int _argc2663, V P_2669, V _a2666, V _a2667, V _a2668, V[] _rest2664) => {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(RY_2648)), ((V)(0D)), ((V)((BR_2647 + 0.6))), ((V)(19D)), RED_2645, Call(cer_31, V.Undef, Lit(ref _sh[174], _ln[174], ((V)(44D)), LID_2649, ((V)(1D))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((RY_2648 + 17.6))), ((V)(0D)), ((V)(6D)), ((V)(1.4)), CH_36, Call(mt_29, V.Undef, Lit(ref _sh[175], _ln[175], ((V)(18D)), ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((RY_2648 + 20.6))), ((V)(9D)), ((V)(18D)), ((V)(2.6)), ((V)(3.2)), ((V)("#1a1a1d")), Call(pt_32, V.Undef, Lit(ref _sh[176], _ln[176], ((V)(1.3))))), Call(box_12, V.Undef, ((V)((-7D))), ((V)((RY_2648 + 16.6))), ((V)(9D)), ((V)(1.4)), ((V)(4.2)), ((V)(1.4)), CH_36, Call(mt_29, V.Undef, Lit(ref _sh[177], _ln[177], ((V)(0.4))))), Call(box_12, V.Undef, ((V)(7D)), ((V)((RY_2648 + 16.6))), ((V)(9D)), ((V)(1.4)), ((V)(4.2)), ((V)(1.4)), CH_36, Call(mt_29, V.Undef, Lit(ref _sh[178], _ln[178], ((V)(0.4))))));
}, 1, "", true);
hungLid_2653 = FnTup((V _arrowThis2678, int _argc2671, V P_2677, V _a2674, V _a2675, V _a2676, V[] _rest2672) => {
MC[] _mc2687 = _mc;
return new Tup(Call(solid_11, V.Undef, Lit(ref _sh[179], _ln[179], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(48D))), ((V)((BR_2647 + 0.6))), ((V)((BR_2647 + 0.6))), ((V)(44D)), InvokeC(LID_2649, "map", ref _mc2687[143], FnTup((V _arrowThis2686, int _argc2679, V r_2685, V _a2682, V _a2683, V _a2684, V[] _rest2680) => {
return new Tup(Add(((V)((BR_2647 + 2D))), GetI(r_2685, 0)), ((V)(0D)), GetI(r_2685, 2));
}, 1, "", true)), RED_2645, ((V)("cer")), ((V)(1D)))), Call(solid_11, V.Undef, Lit(ref _sh[180], _ln[180], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(48D))), ((V)(6D)), ((V)(6D)), ((V)(18D)), Arr(Arr(((V)((BR_2647 + 19.6))), ((V)(0D))), Arr(((V)((BR_2647 + 21D))), ((V)(0D)))), CH_36, ((V)("metal")), ((V)(1D)))));
}, 1, "", true);
SetC(D_2650, "layers", (Truthy((lit_2644 is var _t2706 && !Truthy(_t2706) ? _t2706 : GetC(GV("window", ref _ic2662[185]), "R7END", ref _ic2662[186]))) ? Arr(Lit(ref _sh[181], _ln[181], hungLid_2653)) : (Truthy(lit_2644) ? Arr(Lit(ref _sh[182], _ln[182], closedLid_2652, Fn((V _arrowThis2696, int _argc2688, V p_2694, V s_2695, V _a2692, V _a2693, V[] _rest2689) => {
return ((V)(string.Concat("<g>", ToStr(Call(once_43, V.Undef, ((V)("opacity")), ((V)("1;1;0")), ((V)("0;0.4;1")), ((V)(0.7)))), "<g>", ToStr(Call(onceT_44, V.Undef, ((V)("translate")), ((V)("0 0;0 -14;12 -20")), ((V)("0;0.6;1")), ((V)(0.7)))), ToStr(s_2695), "</g></g>")));
}, 2, "wrap", true)), Lit(ref _sh[183], _ln[183], hungLid_2653, Fn((V _arrowThis2705, int _argc2697, V p_2703, V s_2704, V _a2701, V _a2702, V[] _rest2698) => {
return ((V)(string.Concat("<g opacity=\"0\">", ToStr(Call(once_43, V.Undef, ((V)("opacity")), ((V)("0;0;1")), ((V)("0;0.5;1")), ((V)(0.9)))), ToStr(s_2704), "</g>")));
}, 2, "wrap", true))) : Arr(Lit(ref _sh[184], _ln[184], closedLid_2652)))), ref _ic2662[187]);
SetC(D_2650, "fx", Fn((V _arrowThis2714, int _argc2707, V c_2713, V _a2710, V _a2711, V _a2712, V[] _rest2708) => {
MC[] _mc2734 = _mc;
IC[] _ic2721 = _ic;
V p_2715 = default;
V k_2716 = default;
JsStrBuf f_2717 = null;
JsStrBuf bk_2718 = null;
JsStrBuf un_2719 = null;
JsStrBuf defs_2720 = null;
p_2715 = GetC(c_2713, "p", ref _ic2721[188]);
k_2716 = GetC(c_2713, "k", ref _ic2721[189]);
f_2717 = new JsStrBuf("");
bk_2718 = new JsStrBuf("");
un_2719 = JsStrBuf.Local("");
defs_2720 = JsStrBuf.Local(JsStrBuf.Begin().V(Add(FDEF_72, Call(G_46, V.Undef, ((V)("k7bowl")), Arr(Arr(((V)(0D)), ((V)("#0e0e10"))), Arr(((V)(0.7)), ((V)("#1c1c1f"))), Arr(((V)(1D)), ((V)("#3a3a40")))), ((V)("cx=\"50%\" cy=\"60%\" r=\"55%\""))))).S(string.Concat("<clipPath id=\"k7rimK\"><path d=\"", ToStr(Call(sp_55, V.Undef, p_2715, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((BR_2647 - 0.4))), ((V)((BR_2647 - 0.4))), ((V)(60D))), ((V)(RY_2648)))), "\"/></clipPath>")).End());
InvokeC(LEG_2651, "forEach", ref _mc2734[144], Fn((V _arrowThis2730, int _argc2722, V t_2728, V i_2729, V _a2726, V _a2727, V[] _rest2723) => {
V a_2731 = default;
V b_2732 = default;
V s_2733 = default;
a_2731 = Call(p_2715, V.Undef, ((V)((21D * FdLibm.Sin(ToNum(t_2728))))), ((V)((BY_2646 + 4D))), ((V)((21D * FdLibm.Cos(ToNum(t_2728))))));
b_2732 = Call(p_2715, V.Undef, ((V)((30D * FdLibm.Sin(ToNum(t_2728))))), ((V)(2.4)), ((V)((30D * FdLibm.Cos(ToNum(t_2728))))));
s_2733 = Call(tube_60, V.Undef, Arr(a_2731, b_2732), ((V)(2.4)), k_2716, ((V)("#1d1e22")), ((V)("#6a6e78")));
if (Truthy(i_2729)) {
s_2733 = ((V)(JsStrBuf.Begin().V(s_2733).S(string.Concat("<g transform=\"", ToStr(Call(planeT_57, V.Undef, p_2715, ((V)(0D)), ((V)(0D)), ((V)(31.5)), t_2728, ((V)(2.6)))), "\"><circle r=\"4.4\" fill=\"#141416\"/><circle r=\"2.4\" fill=\"#5a5e66\"/><circle r=\"0.9\" fill=\"", ToStr(CH_36), "\"/></g>")).End()));
} else {
s_2733 = ((V)(JsStrBuf.Begin().V(s_2733).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, GetI(b_2732, 0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, Add(GetI(b_2732, 1), ((V)((1.4 * ToNum(k_2716))))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((2D * ToNum(k_2716)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((1D * ToNum(k_2716)))))), "\" fill=\"#141416\"/>")).End()));
}
if (GtN(Call(facing_58, V.Undef, t_2728), (-0.2))) {
f_2717.V(s_2733);
} else {
bk_2718.V(s_2733);
}
return default;
}, 2, "", true));
{
V tri_2735 = default;
tri_2735 = InvokeC(LEG_2651, "map", ref _mc2734[145], Fn((V _arrowThis2743, int _argc2736, V t_2742, V _a2739, V _a2740, V _a2741, V[] _rest2737) => {
return Call(p_2715, V.Undef, ((V)((26.4 * FdLibm.Sin(ToNum(t_2742))))), ((V)(16D)), ((V)((26.4 * FdLibm.Cos(ToNum(t_2742))))));
}, 1, "", true));
bk_2718.V(Call(tube_60, V.Undef, Arr(GetI(tri_2735, 1), GetI(tri_2735, 2)), ((V)(1D)), k_2716, ((V)("#3a3b40")), ((V)("#8a8f98"))));
f_2717.V(Call(tube_60, V.Undef, Arr(GetI(tri_2735, 2), GetI(tri_2735, 0), GetI(tri_2735, 1)), ((V)(1D)), k_2716, ((V)("#3a3b40")), ((V)("#8a8f98"))));
}
{
V th_2744 = default;
th_2744 = Fn((V _arrowThis2752, int _argc2745, V TH_2751, V _a2748, V _a2749, V _a2750, V[] _rest2746) => {
return Call(p_2715, V.Undef, ((V)(((BR_2647 + 1D) * FdLibm.Sin(ToNum(TH_2751))))), ((V)((RY_2648 - 4D))), ((V)(((BR_2647 + 1D) * FdLibm.Cos(ToNum(TH_2751))))));
}, 1, "", true);
f_2717.V(Call(tube_60, V.Undef, Arr(Call(th_2744, V.Undef, ((V)(1.2))), Call(p_2715, V.Undef, ((V)(((BR_2647 + 5D) * FdLibm.Sin(1.35)))), ((V)((RY_2648 - 3.4))), ((V)(((BR_2647 + 5D) * FdLibm.Cos(1.35))))), Call(p_2715, V.Undef, ((V)(((BR_2647 + 5D) * FdLibm.Sin(1.75)))), ((V)((RY_2648 - 3.4))), ((V)(((BR_2647 + 5D) * FdLibm.Cos(1.75))))), Call(th_2744, V.Undef, ((V)(1.9)))), ((V)(1.4)), k_2716, ((V)("#1a1a1d")), ((V)("#5a5e66"))));
}
if (!(Truthy(lit_2644))) {
V vq_2753 = default;
f_2717.S(string.Concat("<g transform=\"", ToStr(Call(planeT_57, V.Undef, p_2715, ((V)(0D)), ((V)(0D)), ((V)((BR_2647 * 0.97))), ((V)(TM0_2643)), ((V)((RY_2648 + 6D))))), "\"><circle r=\"3.4\" fill=\"", ToStr(CH_36), "\" stroke=\"#7a8088\" stroke-width=\"0.4\"/><circle r=\"2.7\" fill=\"#fbfaf4\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis2761, int _argc2754, V i_2760, V _a2757, V _a2758, V _a2759, V[] _rest2755) => {
return ((V)(string.Concat("<path d=\"M0 -2.4V-1.9\" stroke=\"#3a3a40\" stroke-width=\"0.25\" transform=\"rotate(", NumStr(((-120D) + (ToNum(i_2760) * 30D))), ")\"/>")));
}, 1, "", true)), "join", ref _mc2734[146], ((V)("")))), "<path d=\"M0 0L1.6 -1.2\" stroke=\"#e8343c\" stroke-width=\"0.4\" stroke-linecap=\"round\"/><circle r=\"0.4\" fill=\"#3a3a40\"/></g>"));
vq_2753 = Call(p_2715, V.Undef, ((V)(0D)), ((V)((RY_2648 + 19D))), ((V)(0D)));
f_2717.S(string.Concat("<g transform=\"", ToStr(Call(planeH_25, V.Undef, p_2715, ((V)((RY_2648 + 19.05))))), "\">", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis2769, int _argc2762, V i_2768, V _a2765, V _a2766, V _a2767, V[] _rest2763) => {
return ((V)(string.Concat("<path d=\"M0 0L", ToStr(Call(f1_17, V.Undef, ((V)((4D * FdLibm.Cos((ToNum(i_2768) * 2.1))))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((4D * FdLibm.Sin((ToNum(i_2768) * 2.1))))))), "\" stroke=\"#7a8088\" stroke-width=\"1.1\" stroke-linecap=\"round\"/>")));
}, 1, "", true)), "join", ref _mc2734[147], ((V)("")))), "<circle r=\"1.1\" fill=\"#9aa1ad\"/></g>"));
_ = vq_2753;
}
if (Truthy(lit_2644)) {
JsStrBuf ins_2770 = null;
V RR_2771 = default;
V patty_2772 = default;
V saus_2773 = default;
V RS_2774 = default;
ins_2770 = new JsStrBuf(string.Concat("<path d=\"", ToStr(Call(sp_55, V.Undef, p_2715, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(BR_2647)), ((V)(BR_2647)), ((V)(60D))), ((V)(RY_2648)))), "\" fill=\"url(#k7bowl)\"/><g transform=\"", ToStr(Call(planeH_25, V.Undef, p_2715, ((V)(49D)))), "\">"));
RR_2771 = Call(rng_19, V.Undef, ((V)("kco")));
Call(rep_18, V.Undef, ((V)(34D)), Fn((V _arrowThis2782, int _argc2775, V i_2781, V _a2778, V _a2779, V _a2780, V[] _rest2776) => {
double a_2783 = 0;
double r_2784 = 0;
double x_2785 = 0;
double z_2786 = 0;
a_2783 = ((ToNum(Call(RR_2771, V.Undef)) * 2D) * PI_34);
r_2784 = (System.Math.Sqrt(ToNum(Call(RR_2771, V.Undef))) * 17D);
x_2785 = (r_2784 * FdLibm.Cos(a_2783));
z_2786 = (r_2784 * FdLibm.Sin(a_2783));
ins_2770.S(string.Concat("<rect x=\"", ToStr(Call(f1_17, V.Undef, ((V)((x_2785 - 1.8))))), "\" y=\"", ToStr(Call(f1_17, V.Undef, ((V)((z_2786 - 1.6))))), "\" width=\"3.6\" height=\"3.2\" rx=\"1.3\" fill=\"#d8d2c8\" transform=\"rotate(", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(Call(RR_2771, V.Undef)) * 90D))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(x_2785)))), " ", ToStr(Call(f1_17, V.Undef, ((V)(z_2786)))), ")\"/><rect x=\"", ToStr(Call(f1_17, V.Undef, ((V)((x_2785 - 1.2))))), "\" y=\"", ToStr(Call(f1_17, V.Undef, ((V)((z_2786 - 1D))))), "\" width=\"2.4\" height=\"2\" rx=\"0.9\" fill=\"#ff5a1a\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.5;1;0.6")), Call(n4_20, V.Undef, Add(((V)(0.8)), Call(RR_2771, V.Undef))), Call(n4_20, V.Undef, ((V)((-ToNum(Call(RR_2771, V.Undef)))))))), "</rect>"));
return default;
}, 1, "", true));
ins_2770.S("</g>");
ins_2770.S(string.Concat("<g transform=\"", ToStr(Call(planeH_25, V.Undef, p_2715, ((V)(55D)))), "\">")).V(InvokeC(Call(rep_18, V.Undef, ((V)(15D)), Fn((V _arrowThis2794, int _argc2787, V i_2793, V _a2790, V _a2791, V _a2792, V[] _rest2788) => {
return ((V)(string.Concat("<path d=\"M", NumStr((-26D)), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-24D) + (ToNum(i_2793) * 3.4)))))), "H26\" stroke=\"#2a2b30\" stroke-width=\"0.9\"/><path d=\"M", NumStr((-26D)), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-24.4) + (ToNum(i_2793) * 3.4)))))), "H26\" stroke=\"#c9d0d6\" stroke-width=\"0.45\"/>")));
}, 1, "", true)), "join", ref _mc2734[148], ((V)("")))).S(string.Concat("<circle r=\"25.6\" fill=\"none\" stroke=\"#c9d0d6\" stroke-width=\"0.9\"/>", ""));
patty_2772 = Fn((V _arrowThis2803, int _argc2795, V x_2801, V z_2802, V _a2799, V _a2800, V[] _rest2796) => {
MC[] _mc2812 = _mc;
return ((V)(string.Concat("<g transform=\"translate(", ToStr(x_2801), " ", ToStr(z_2802), ")\"><ellipse rx=\"6.2\" ry=\"6.2\" fill=\"#4a2a18\"/><ellipse rx=\"5.6\" ry=\"5.6\" fill=\"#7a4a2a\"/>", ToStr(InvokeC(InvokeC(Arr(((V)((-2.6))), ((V)(0D)), ((V)(2.6))), "map", ref _mc2812[149], Fn((V _arrowThis2811, int _argc2804, V d_2810, V _a2807, V _a2808, V _a2809, V[] _rest2805) => {
return ((V)(string.Concat("<path d=\"M-4.6 ", NumStr((ToNum(d_2810) - 1.4)), "L4.6 ", ToStr(Add(d_2810, ((V)(1.4)))), "\" stroke=\"#2a1608\" stroke-width=\"0.9\" stroke-linecap=\"round\"/>")));
}, 1, "", true)), "join", ref _mc2812[150], ((V)("")))), "<path d=\"M-4.4 -4.4H4.4V3.6L2 6L1 3.6L-1 5.4L-4.4 3.2Z\" fill=\"#ffc02e\" opacity=\"0.92\"/></g>")));
}, 2, "", true);
saus_2773 = Fn((V _arrowThis2822, int _argc2813, V x_2819, V z_2820, V a_2821, V _a2818, V[] _rest2814) => {
MC[] _mc2831 = _mc;
return ((V)(string.Concat("<g transform=\"translate(", ToStr(x_2819), " ", ToStr(z_2820), ") rotate(", ToStr(a_2821), ")\"><rect x=\"-8\" y=\"-2\" width=\"16\" height=\"4\" rx=\"2\" fill=\"#7a2a1a\"/><rect x=\"-7.6\" y=\"-1.6\" width=\"15.2\" height=\"1.6\" rx=\"0.8\" fill=\"#b4542e\"/>", ToStr(InvokeC(InvokeC(Arr(((V)((-4D))), ((V)(0D)), ((V)(4D))), "map", ref _mc2831[151], Fn((V _arrowThis2830, int _argc2823, V d_2829, V _a2826, V _a2827, V _a2828, V[] _rest2824) => {
return ((V)(string.Concat("<path d=\"M", NumStr((ToNum(d_2829) - 1D)), " -1.8L", ToStr(Add(d_2829, ((V)(1D)))), " 1.8\" stroke=\"#2a1008\" stroke-width=\"0.7\"/>")));
}, 1, "", true)), "join", ref _mc2831[152], ((V)("")))), "</g>")));
}, 3, "", true);
ins_2770.V(Add(Add(Add(Call(patty_2772, V.Undef, ((V)((-9D))), ((V)((-6D)))), Call(patty_2772, V.Undef, ((V)(9D)), ((V)(4D)))), Call(saus_2773, V.Undef, ((V)((-6D))), ((V)(12D)), ((V)(10D)))), Call(saus_2773, V.Undef, ((V)(10D)), ((V)((-12D))), ((V)((-14D)))))).S(string.Concat("<g transform=\"translate(-14 8) rotate(-60)\"><rect x=\"-6\" y=\"-2.2\" width=\"12\" height=\"4.4\" rx=\"2.2\" fill=\"#f2c14a\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis2839, int _argc2832, V i_2838, V _a2835, V _a2836, V _a2837, V[] _rest2833) => {
return ((V)(string.Concat("<circle cx=\"", NumStr(((-5D) + (ToNum(i_2838) * 1.1))), "\" cy=\"", NumStr((NumTruthy((ToNum(i_2838) % 2D)) ? (-1D) : 1D)), "\" r=\"0.5\" fill=\"#d89a1a\"/>")));
}, 1, "", true)), "join", ref _mc2734[153], ((V)("")))), "<path d=\"M6 0L9 -2.4L8.4 1.6Z\" fill=\"#8aa84a\"/></g></g>"));
f_2717.S((Truthy(GetC(GV("window", ref _ic2721[190]), "R7END", ref _ic2721[191])) ? string.Concat("<g clip-path=\"url(#k7rimK)\">", ins_2770.Str, "</g>") : string.Concat("<g clip-path=\"url(#k7rimK)\" opacity=\"0\">", ToStr(Call(once_43, V.Undef, ((V)("opacity")), ((V)("0;0;1")), ((V)("0;0.45;1")), ((V)(0.8)))), ins_2770.Str, "</g>")));
RS_2774 = Call(rng_19, V.Undef, ((V)("siz")));
Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis2847, int _argc2840, V i_2846, V _a2843, V _a2844, V _a2845, V[] _rest2841) => {
Tup q_2848 = default;
double d_2849 = 0;
q_2848 = CallT(p_2715, V.Undef, ((V)(((ToNum(Call(RS_2774, V.Undef)) - 0.5) * 30D))), ((V)(56D)), ((V)(((ToNum(Call(RS_2774, V.Undef)) - 0.5) * 30D))));
d_2849 = (0.6 + (ToNum(Call(RS_2774, V.Undef)) * 0.5));
f_2717.S(string.Concat("<circle cx=\"", ToStr(Call(f1_17, V.Undef, q_2848.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, q_2848.Get(1))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.5 * ToNum(k_2716)))))), "\" fill=\"#fff6c8\" opacity=\"0\"><animate attributeName=\"cy\" values=\"", ToStr(Call(f1_17, V.Undef, q_2848.Get(1))), ";", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(q_2848.Get(1)) - (6D * ToNum(k_2716))))))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_2849)))), "s\" begin=\"", ToStr(Call(n4_20, V.Undef, Add(((V)(0.8)), Call(RS_2774, V.Undef)))), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;1;0\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_2849)))), "s\" begin=\"", ToStr(Call(n4_20, V.Undef, Add(((V)(0.8)), Call(RS_2774, V.Undef)))), "s\" repeatCount=\"indefinite\"/></circle>"));
return default;
}, 1, "", true));
f_2717.V(Call(smoke_77, V.Undef, Call(p_2715, V.Undef, ((V)(0D)), ((V)(60D)), ((V)(0D))), k_2716, Lit(ref _sh[185], _ln[185], ((V)("kts")), ((V)(7D)), ((V)(72D)), ((V)("#d4cfc8")), ((V)(0.42)), ((V)(5D)), ((V)(16D)), ((V)(20D))))).S(string.Concat("<g clip-path=\"url(#k7up)\">", ToStr(Call(flames_76, V.Undef, Call(p_2715, V.Undef, ((V)((-12D))), ((V)(52D)), ((V)(4D))), ((V)((ToNum(k_2716) * 0.5))), Lit(ref _sh[186], _ln[186], ((V)("kf1")), ((V)(3D)), ((V)(3D)), ((V)(9D)), ((V)(2D))))), ToStr(Call(flames_76, V.Undef, Call(p_2715, V.Undef, ((V)(12D)), ((V)(52D)), ((V)((-6D)))), ((V)((ToNum(k_2716) * 0.5))), Lit(ref _sh[187], _ln[187], ((V)("kf2")), ((V)(3D)), ((V)(3D)), ((V)(9D)), ((V)(2D))))), "</g>"));
defs_2720.S(string.Concat("<clipPath id=\"k7up\"><path d=\"", ToStr(Call(aboveFront_59, V.Undef, p_2715, ((V)(BR_2647)), ((V)(RY_2648)))), "\"/></clipPath>"));
un_2719.V(Call(glowE_78, V.Undef, p_2715, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(36D)), ((V)(36D)), ((V)("#ff8a3a")), ((V)(0.2)), ((V)(1D))));
}
return Lit(ref _sh[188], _ln[188], ((V)(defs_2720.Str)), ((V)(bk_2718.Str)), ((V)(un_2719.Str)), ((V)(f_2717.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2715, V.Undef, ((V)((-34D))), ((V)(0D)), ((V)((-34D)))), Call(p_2715, V.Undef, ((V)(34D)), ((V)(0D)), ((V)(34D))), Call(p_2715, V.Undef, ((V)((-34D))), ((V)(0D)), ((V)(34D))), Call(p_2715, V.Undef, ((V)(34D)), ((V)(0D)), ((V)((-34D)))), Call(p_2715, V.Undef, ((V)(0D)), ((V)((Truthy(lit_2644) ? 136D : 82D))), ((V)(0D))), Call(p_2715, V.Undef, ((V)((BR_2647 + 24D))), ((V)(76D)), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2662[192]);
return D_2650;
return default;
}, 1, "", true), ref _ic383[193]);
SetC(N_33, "hibachi", Fn((V _arrowThis2857, int _argc2850, V S_2856, V _a2853, V _a2854, V _a2855, V[] _rest2851) => {
IC[] _ic2916 = _ic;
V lit_2858 = default;
V CI_2859 = default;
V CI2_2860 = default;
double W_2861 = 0;
double DZ_2862 = 0;
double Y0_2863 = 0;
double H_2864 = 0;
double TOP_2865 = 0;
double GY_2866 = 0;
V D_2867 = default;
lit_2858 = Call(isPlay_38, V.Undef, S_2856);
CI_2859 = ((V)("#34302c"));
CI2_2860 = ((V)("#2a2724"));
W_2861 = 66D;
DZ_2862 = 34D;
Y0_2863 = 4D;
H_2864 = 13D;
TOP_2865 = (Y0_2863 + H_2864);
GY_2866 = 21D;
D_2867 = Lit(ref _sh[190], _ln[190], ((V)(96D)), ((V)(50D)), (Truthy(lit_2858) ? Fn((V _arrowThis2874, int _argc2868, V _a2870, V _a2871, V _a2872, V _a2873, V[] _rest2869) => {
return Lit(ref _sh[189], _ln[189], ((V)(20D)), ((V)(50D)));
}, 0, "", true) : V.Undef));
SetC(D_2867, "build", Fn((V _arrowThis2882, int _argc2875, V P_2881, V _a2878, V _a2879, V _a2880, V[] _rest2876) => {
MC[] _mc2897 = _mc;
V o_2883 = default;
o_2883 = Arr();
InvokeC(Arr(Arr(((V)((-27D))), ((V)((-12D)))), Arr(((V)(27D)), ((V)((-12D)))), Arr(((V)((-27D))), ((V)(12D))), Arr(((V)(27D)), ((V)(12D)))), "forEach", ref _mc2897[155], Fn((V _arrowThis2895, int _argc2884, V _a2886, V _a2887, V _a2888, V _a2889, V[] _rest2885) => {
MC[] _mc2896 = _mc;
V x_2892 = default;
V z_2894 = default;
{ V _t2890 = ListOf(_a2886);
{ V _t2891 = GetIdx(_t2890, 0D);
x_2892 = _t2891; }
{ V _t2893 = GetIdx(_t2890, 1D);
z_2894 = _t2893; }
}
return PushC(o_2883, ref _mc2896[154], Call(box_12, V.Undef, x_2892, ((V)(0D)), z_2894, ((V)(6D)), ((V)((Y0_2863 + 0.2))), ((V)(6D)), CI2_2860, Call(pt_32, V.Undef, Lit(ref _sh[191], _ln[191], ((V)(1D))))));
}, 1, "", true));
Invoke(o_2883, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(Y0_2863)), ((V)(0D)), ((V)((W_2861 - 6D))), ((V)(2D)), ((V)((DZ_2862 - 6D))), CI_2859, Call(pt_32, V.Undef, Lit(ref _sh[192], _ln[192], ((V)(0.6))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(Y0_2863)), ((V)(((DZ_2862 / 2D) - 1.5))), ((V)(W_2861)), ((V)(H_2864)), ((V)(3D)), CI_2859, Call(pt_32, V.Undef, Lit(ref _sh[193], _ln[193], ((V)(0.8))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(Y0_2863)), ((V)((((-DZ_2862) / 2D) + 1.5))), ((V)(W_2861)), ((V)(H_2864)), ((V)(3D)), CI_2859, Call(pt_32, V.Undef, Lit(ref _sh[194], _ln[194], ((V)(0.8))))), Call(box_12, V.Undef, ((V)((((-W_2861) / 2D) + 1.5))), ((V)(Y0_2863)), ((V)(0D)), ((V)(3D)), ((V)(H_2864)), ((V)((DZ_2862 - 6D))), CI_2859, Call(pt_32, V.Undef, Lit(ref _sh[195], _ln[195], ((V)(0.8))))), Call(box_12, V.Undef, ((V)(((W_2861 / 2D) - 1.5))), ((V)(Y0_2863)), ((V)(0D)), ((V)(3D)), ((V)(H_2864)), ((V)((DZ_2862 - 6D))), CI_2859, Call(pt_32, V.Undef, Lit(ref _sh[196], _ln[196], ((V)(0.8))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2897[159], Fn((V _arrowThis2905, int _argc2898, V s_2904, V _a2901, V _a2902, V _a2903, V[] _rest2899) => {
MC[] _mc2906 = _mc;
InvokeC(o_2883, "push", ref _mc2906[156], Call(box_12, V.Undef, ((V)((ToNum(s_2904) * ((W_2861 / 2D) + 2.6)))), ((V)(10.6)), ((V)((-6D))), ((V)(5.4)), ((V)(1.8)), ((V)(1.6)), CI2_2860, Call(pt_32, V.Undef, Lit(ref _sh[197], _ln[197], ((V)(0.4))))), Call(box_12, V.Undef, ((V)((ToNum(s_2904) * ((W_2861 / 2D) + 2.6)))), ((V)(10.6)), ((V)(6D)), ((V)(5.4)), ((V)(1.8)), ((V)(1.6)), CI2_2860, Call(pt_32, V.Undef, Lit(ref _sh[198], _ln[198], ((V)(0.4))))), Call(solid_11, V.Undef, Lit(ref _sh[199], _ln[199], ((V)("z")), ((V)("el")), Arr(((V)((ToNum(s_2904) * ((W_2861 / 2D) + 5.4)))), ((V)(11.5))), ((V)(2.2)), ((V)(2.2)), ((V)(14D)), Arr(Arr(((V)((-8.5))), ((V)(0D))), Arr(((V)(8.5)), ((V)(0D)))), ((V)("#8a5a34")), ((V)("wood")))));
InvokeC(Arr(((V)((-11D))), ((V)(11D))), "forEach", ref _mc2906[158], Fn((V _arrowThis2914, int _argc2907, V z_2913, V _a2910, V _a2911, V _a2912, V[] _rest2908) => {
MC[] _mc2915 = _mc;
return PushC(o_2883, ref _mc2915[157], Call(box_12, V.Undef, ((V)((ToNum(s_2904) * ((W_2861 / 2D) - 1.6)))), ((V)(TOP_2865)), z_2913, ((V)(2.6)), ((V)(5.4)), ((V)(2.6)), CI2_2860, Call(pt_32, V.Undef, Lit(ref _sh[200], _ln[200], ((V)(0.5))))));
}, 1, "", true));
return default;
}, 1, "", true));
return o_2883;
return default;
}, 1, "", true), ref _ic2916[194]);
SetC(D_2867, "fx", Fn((V _arrowThis2924, int _argc2917, V c_2923, V _a2920, V _a2921, V _a2922, V[] _rest2918) => {
MC[] _mc2942 = _mc;
IC[] _ic2933 = _ic;
V p_2925 = default;
V k_2926 = default;
JsStrBuf f_2927 = null;
JsStrBuf un_2928 = null;
JsStrBuf defs_2929 = null;
JsStrBuf fr_2930 = null;
JsStrBuf cb_2931 = null;
V RR_2932 = default;
p_2925 = GetC(c_2923, "p", ref _ic2933[195]);
k_2926 = GetC(c_2923, "k", ref _ic2933[196]);
f_2927 = new JsStrBuf("");
un_2928 = JsStrBuf.Local("");
defs_2929 = JsStrBuf.Local(JsStrBuf.Begin().V(FDEF_72).S(string.Concat("<clipPath id=\"h7rim\"><path d=\"", ToStr(Call(sp_55, V.Undef, p_2925, Call(rrPts_52, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(((W_2861 / 2D) - 3D))), ((V)(((DZ_2862 / 2D) - 3D))), ((V)(0.6))), ((V)(TOP_2865)))), "\"/></clipPath>")).V(Call(G_46, V.Undef, ((V)("h7rust")), Arr(Arr(((V)(0D)), ((V)("#a8562a")), ((V)(0.55))), Arr(((V)(1D)), ((V)("#a8562a")), ((V)(0D)))), ((V)("cx=\"50%\" cy=\"50%\" r=\"50%\"")))).End());
fr_2930 = new JsStrBuf(JsStrBuf.Begin().S(string.Concat("<rect x=\"0\" y=\"0\" width=\"", NumStr(W_2861), "\" height=\"", NumStr(H_2864), "\" fill=\"none\"/>")).V(InvokeC(InvokeC(Arr(((V)(3.2)), ((V)(9.8))), "map", ref _mc2942[160], Fn((V _arrowThis2941, int _argc2934, V y_2940, V _a2937, V _a2938, V _a2939, V[] _rest2935) => {
return ((V)(string.Concat("<rect x=\"1\" y=\"", ToStr(y_2940), "\" width=\"", NumStr((W_2861 - 2D)), "\" height=\"0.8\" fill=\"#4a4540\"/><rect x=\"1\" y=\"", ToStr(Add(y_2940, ((V)(0.8)))), "\" width=\"", NumStr((W_2861 - 2D)), "\" height=\"0.4\" fill=\"#1a1816\"/>")));
}, 1, "", true)), "join", ref _mc2942[161], ((V)("")))).End());
InvokeC(Arr(((V)(14D)), ((V)(40D))), "forEach", ref _mc2942[163], Fn((V _arrowThis2950, int _argc2943, V x_2949, V _a2946, V _a2947, V _a2948, V[] _rest2944) => {
MC[] _mc2959 = _mc;
fr_2930.S(string.Concat("<rect x=\"", ToStr(x_2949), "\" y=\"4.4\" width=\"12\" height=\"5\" rx=\"0.6\" fill=\"#1a1816\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis2958, int _argc2951, V i_2957, V _a2954, V _a2955, V _a2956, V[] _rest2952) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Add(Add(x_2949, ((V)(1.2))), ((V)((ToNum(i_2957) * 2.7))))), "\" y=\"5.2\" width=\"1.6\" height=\"3.4\" rx=\"0.3\" fill=\"", (Truthy(lit_2858) ? "#ff6a1a" : "#0a0908"), "\">", ToStr((Truthy(lit_2858) ? Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.5;1;0.6")), ((V)(1.2)), ((V)(((-ToNum(i_2957)) * 0.2)))) : ((V)("")))), "</rect>")));
}, 1, "", true)), "join", ref _mc2959[162], ((V)("")))), "<rect x=\"", NumStr(((ToNum(x_2949) - 0.6) + (Truthy(lit_2858) ? 5D : 0D))), "\" y=\"3.8\" width=\"7.4\" height=\"6.2\" rx=\"0.6\" fill=\"#3a3632\" stroke=\"#55504a\" stroke-width=\"0.3\">", (Truthy(lit_2858) ? string.Concat("<animate attributeName=\"x\" values=\"", NumStr((ToNum(x_2949) - 0.6)), ";", ToStr(Add(x_2949, ((V)(4.4)))), "\" dur=\"0.5s\" fill=\"freeze\"/>") : ""), "</rect><circle cx=\"", ToStr(Add(Add(x_2949, ((V)(3.1))), ((V)((Truthy(lit_2858) ? 5D : 0D))))), "\" cy=\"7\" r=\"0.7\" fill=\"#6a645c\"/>"));
return default;
}, 1, "", true));
fr_2930.V(InvokeC(InvokeC(Arr(Arr(((V)(8D)), ((V)(6D)), ((V)(7D))), Arr(((V)(32D)), ((V)(9D)), ((V)(5D))), Arr(((V)(55D)), ((V)(4D)), ((V)(6D)))), "map", ref _mc2942[164], Fn((V _arrowThis2973, int _argc2960, V _a2962, V _a2963, V _a2964, V _a2965, V[] _rest2961) => {
V x_2968 = default;
V y_2970 = default;
V r_2972 = default;
{ V _t2966 = ListOf(_a2962);
{ V _t2967 = GetIdx(_t2966, 0D);
x_2968 = _t2967; }
{ V _t2969 = GetIdx(_t2966, 1D);
y_2970 = _t2969; }
{ V _t2971 = GetIdx(_t2966, 2D);
r_2972 = _t2971; }
}
return ((V)(string.Concat("<ellipse cx=\"", ToStr(x_2968), "\" cy=\"", ToStr(y_2970), "\" rx=\"", ToStr(r_2972), "\" ry=\"", NumStr((ToNum(r_2972) * 0.6)), "\" fill=\"url(#h7rust)\"/>")));
}, 1, "", true)), "join", ref _mc2942[165], ((V)("")))).S(string.Concat("<text x=\"", NumStr((W_2861 / 2D)), "\" y=\"11.6\" text-anchor=\"middle\" font-family=\"Georgia, serif\" font-weight=\"700\" font-size=\"1.7\" fill=\"#5a544c\" letter-spacing=\"0.4\">SQUISH IRONWORKS</text>"));
f_2927.S(string.Concat("<g transform=\"", ToStr(Call(plane_23, V.Undef, p_2925, ((V)(((DZ_2862 / 2D) + 0.05))), ((V)(TOP_2865)), ((V)(((-W_2861) / 2D))))), "\">", fr_2930.Str, "</g><g transform=\"", ToStr(Call(planeX_24, V.Undef, p_2925, ((V)(((W_2861 / 2D) + 0.05))), ((V)(TOP_2865)), ((V)((DZ_2862 / 2D))))), "\"><g transform=\"scale(-1 1)\">", ToStr(InvokeC(InvokeC(Arr(((V)(3.2)), ((V)(9.8))), "map", ref _mc2942[166], Fn((V _arrowThis2981, int _argc2974, V y_2980, V _a2977, V _a2978, V _a2979, V[] _rest2975) => {
return ((V)(string.Concat("<rect x=\"1\" y=\"", ToStr(y_2980), "\" width=\"", NumStr((DZ_2862 - 2D)), "\" height=\"0.8\" fill=\"#4a4540\"/>")));
}, 1, "", true)), "join", ref _mc2942[167], ((V)("")))), "<ellipse cx=\"12\" cy=\"7\" rx=\"6\" ry=\"3.4\" fill=\"url(#h7rust)\"/></g></g>"));
cb_2931 = new JsStrBuf(string.Concat("<rect x=\"", NumStr((((-W_2861) / 2D) + 3D)), "\" y=\"", NumStr((((-DZ_2862) / 2D) + 3D)), "\" width=\"", NumStr((W_2861 - 6D)), "\" height=\"", NumStr((DZ_2862 - 6D)), "\" fill=\"#151312\"/>"));
RR_2932 = Call(rng_19, V.Undef, ((V)("hib")));
Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis2989, int _argc2982, V j_2988, V _a2985, V _a2986, V _a2987, V[] _rest2983) => {
return Call(rep_18, V.Undef, ((V)(11D)), Fn((V _arrowThis2997, int _argc2990, V i_2996, V _a2993, V _a2994, V _a2995, V[] _rest2991) => {
double x_2998 = 0;
double z_2999 = 0;
V a_3000 = default;
double tI_3001 = 0;
x_2998 = ((((-27D) + (ToNum(i_2996) * 5.4)) + ((ToNum(j_2988) % 2D) * 2.4)) + (ToNum(Call(RR_2932, V.Undef)) - 0.5));
z_2999 = (((-11D) + (ToNum(j_2988) * 5.4)) + (ToNum(Call(RR_2932, V.Undef)) - 0.5));
a_3000 = Call(f1_17, V.Undef, ((V)(((ToNum(Call(RR_2932, V.Undef)) * 40D) - 20D))));
tI_3001 = (0.3 + ((Hypot((x_2998 + 28D), (z_2999 - 12D)) / 64D) * 3.2));
cb_2931.S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_17, V.Undef, ((V)(x_2998)))), " ", ToStr(Call(f1_17, V.Undef, ((V)(z_2999)))), ") rotate(", ToStr(a_3000), ")\"><rect x=\"-2.4\" y=\"-2.2\" width=\"4.8\" height=\"4.4\" rx=\"1.8\" fill=\"#262422\"/><rect x=\"-1.8\" y=\"-1.9\" width=\"2.6\" height=\"1.4\" rx=\"0.7\" fill=\"#4a4744\"/>")).S((Truthy(lit_2858) ? string.Concat("<rect x=\"-2.4\" y=\"-2.2\" width=\"4.8\" height=\"4.4\" rx=\"1.8\" fill=\"#d6d0c6\" opacity=\"0\">", ToStr(Call(once_43, V.Undef, ((V)("opacity")), ((V)("0;0.85")), ((V)("0;1")), ((V)(1.6)), ((V)((tI_3001 + 0.6))))), "</rect><rect x=\"-1.6\" y=\"-1.4\" width=\"3.2\" height=\"2.8\" rx=\"1.2\" fill=\"#ff5a1a\" opacity=\"0\">", ToStr(Call(once_43, V.Undef, ((V)("opacity")), ((V)("0;1")), ((V)("0;1")), ((V)(0.6)), ((V)(tI_3001)))), "<animate attributeName=\"opacity\" values=\"1;0.55;1\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)((0.9 + (ToNum(Call(RR_2932, V.Undef)) * 0.8)))))), "s\" begin=\"", ToStr(Call(n4_20, V.Undef, ((V)((tI_3001 + 0.6))))), "s\" repeatCount=\"indefinite\"/></rect>") : "")).S("</g>");
return default;
}, 1, "", true));
}, 1, "", true));
f_2927.S(string.Concat("<g clip-path=\"url(#h7rim)\"><g transform=\"", ToStr(Call(planeH_25, V.Undef, p_2925, ((V)((Y0_2863 + 3.4))))), "\">", cb_2931.Str, "</g></g>"));
if (Truthy(lit_2858)) {
f_2927.S(string.Concat("<g clip-path=\"url(#h7up)\">", "")).V(InvokeC(InvokeC(Arr(Arr(((V)((-20D))), ((V)((-4D))), ((V)(0.4))), Arr(((V)((-6D))), ((V)(6D)), ((V)(1.4))), Arr(((V)(10D)), ((V)((-6D))), ((V)(2.4))), Arr(((V)(22D)), ((V)(4D)), ((V)(3D)))), "map", ref _mc2942[168], Fn((V _arrowThis3016, int _argc3002, V _a3004, V i_3008, V _a3006, V _a3007, V[] _rest3003) => {
V x_3011 = default;
V z_3013 = default;
V b_3015 = default;
{ V _t3009 = ListOf(_a3004);
{ V _t3010 = GetIdx(_t3009, 0D);
x_3011 = _t3010; }
{ V _t3012 = GetIdx(_t3009, 1D);
z_3013 = _t3012; }
{ V _t3014 = GetIdx(_t3009, 2D);
b_3015 = _t3014; }
}
return ((V)(string.Concat("<g opacity=\"0\">", ToStr(Call(once_43, V.Undef, ((V)("opacity")), ((V)("0;1")), ((V)("0;1")), ((V)(0.5)), b_3015)), ToStr(Call(flames_76, V.Undef, Call(p_2925, V.Undef, x_3011, ((V)((Y0_2863 + 4D))), z_3013), ((V)((ToNum(k_2926) * 0.45))), Lit(ref _sh[201], _ln[201], ((V)(JsStrBuf.Begin().S("hf").V(i_3008).End())), ((V)(3D)), ((V)(4D)), ((V)(10D)), ((V)(3D)), ((V)(2D))))), "</g>")));
}, 2, "", true)), "join", ref _mc2942[169], ((V)("")))).S("</g>");
defs_2929.S(string.Concat("<clipPath id=\"h7up\"><path d=\"M", ToStr(Call(P2_21, V.Undef, Call(p_2925, V.Undef, ((V)(((-W_2861) / 2D))), ((V)(TOP_2865)), ((V)((DZ_2862 / 2D)))))), "L", ToStr(Call(P2_21, V.Undef, Call(p_2925, V.Undef, ((V)((W_2861 / 2D))), ((V)(TOP_2865)), ((V)((DZ_2862 / 2D)))))), "L", ToStr(Call(P2_21, V.Undef, Call(p_2925, V.Undef, ((V)((W_2861 / 2D))), ((V)(TOP_2865)), ((V)(((-DZ_2862) / 2D)))))), "L", ToStr(Call(f1_17, V.Undef, CallT(p_2925, V.Undef, ((V)((W_2861 / 2D))), ((V)(TOP_2865)), ((V)(((-DZ_2862) / 2D)))).Get(0))), " -999L", ToStr(Call(f1_17, V.Undef, CallT(p_2925, V.Undef, ((V)(((-W_2861) / 2D))), ((V)(TOP_2865)), ((V)((DZ_2862 / 2D)))).Get(0))), " -999Z\"/></clipPath>"));
}
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2942[170], Fn((V _arrowThis3024, int _argc3017, V s_3023, V _a3020, V _a3021, V _a3022, V[] _rest3018) => {
JsStrBuf g_3025 = null;
g_3025 = new JsStrBuf(string.Concat("<rect x=\"-14.5\" y=\"-12.5\" width=\"29\" height=\"25\" rx=\"1\" fill=\"none\" stroke=\"#1a1816\" stroke-width=\"2\"/><rect x=\"-14.5\" y=\"-12.5\" width=\"29\" height=\"25\" rx=\"1\" fill=\"none\" stroke=\"#4a4540\" stroke-width=\"0.8\"/>", ""));
Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis3033, int _argc3026, V i_3032, V _a3029, V _a3030, V _a3031, V[] _rest3027) => {
return ((V)(g_3025.S(string.Concat("<path d=\"M", NumStr(((-11D) + (ToNum(i_3032) * 3.7))), " -12V12\" stroke=\"#1a1816\" stroke-width=\"1.5\"/><path d=\"M", NumStr(((-11.3) + (ToNum(i_3032) * 3.7))), " -12V12\" stroke=\"#55504a\" stroke-width=\"0.5\"/>")).Str));
}, 1, "", true));
f_2927.S(string.Concat("<g transform=\"", ToStr(Call(planeH_25, V.Undef, p_2925, ((V)(GY_2866)), ((V)((ToNum(s_3023) * 15D))), ((V)(0D)))), "\">", g_3025.Str, "</g>"));
return default;
}, 1, "", true));
if (Truthy(lit_2858)) {
V sk_3034 = default;
V RS_3035 = default;
sk_3034 = Fn((V _arrowThis3044, int _argc3036, V x_3042, V z_3043, V _a3040, V _a3041, V[] _rest3037) => {
MC[] _mc3054 = _mc;
return ((V)(string.Concat("<g transform=\"", ToStr(Call(planeH_25, V.Undef, p_2925, ((V)((GY_2866 + 1.2))), x_3042, z_3043)), "\"><path d=\"M-17 0H17\" stroke=\"#d8c08a\" stroke-width=\"0.9\" stroke-linecap=\"round\"/>", ToStr(InvokeC(InvokeC(Arr(((V)((-10D))), ((V)((-4D))), ((V)(2D)), ((V)(8D))), "map", ref _mc3054[171], Fn((V _arrowThis3053, int _argc3045, V d_3051, V i_3052, V _a3049, V _a3050, V[] _rest3046) => {
return ((V)(string.Concat(string.Concat("<rect x=\"", NumStr((ToNum(d_3051) - 2.2)), "\" y=\"-2.4\" width=\"4.4\" height=\"4.8\" rx=\"1.6\" fill=\"", (NumTruthy((ToNum(i_3052) % 2D)) ? "#c9d88a" : "#b7743a"), "\"/>"), (NumTruthy((ToNum(i_3052) % 2D)) ? "" : string.Concat("<path d=\"M", NumStr((ToNum(d_3051) - 1.6)), " -1.2H", ToStr(Add(d_3051, ((V)(1.6)))), "M", NumStr((ToNum(d_3051) - 1.6)), " 1H", ToStr(Add(d_3051, ((V)(1.6)))), "\" stroke=\"#4a2410\" stroke-width=\"0.6\"/>")))));
}, 2, "", true)), "join", ref _mc3054[172], ((V)("")))), "</g>")));
}, 2, "", true);
f_2927.S(string.Concat("<g opacity=\"0\">", ToStr(Call(once_43, V.Undef, ((V)("opacity")), ((V)("0;1")), ((V)("0;1")), ((V)(0.5)), ((V)(1.6)))), ToStr(Add(Call(sk_3034, V.Undef, ((V)((-14D))), ((V)((-2D)))), Call(sk_3034, V.Undef, ((V)(14D)), ((V)(4D))))), "</g>")).V(Call(smoke_77, V.Undef, Call(p_2925, V.Undef, ((V)(0D)), ((V)((GY_2866 + 2D))), ((V)(0D))), k_2926, Lit(ref _sh[202], _ln[202], ((V)("hbs")), ((V)(5D)), ((V)(50D)), ((V)("#c8c2ba")), ((V)(0.32)), ((V)(4.4)), ((V)(10D)), ((V)(14D)), ((V)(0D)))));
RS_3035 = Call(rng_19, V.Undef, ((V)("hsp")));
Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis3062, int _argc3055, V i_3061, V _a3058, V _a3059, V _a3060, V[] _rest3056) => {
Tup q_3063 = default;
double d_3064 = 0;
V b_3065 = default;
q_3063 = CallT(p_2925, V.Undef, ((V)(((ToNum(Call(RS_3035, V.Undef)) - 0.5) * 50D))), ((V)(GY_2866)), ((V)(((ToNum(Call(RS_3035, V.Undef)) - 0.5) * 20D))));
d_3064 = (0.7 + (ToNum(Call(RS_3035, V.Undef)) * 0.6));
b_3065 = Call(n4_20, V.Undef, ((V)((1D + (ToNum(Call(RS_3035, V.Undef)) * 3D)))));
f_2927.S(string.Concat("<circle cx=\"", ToStr(Call(f1_17, V.Undef, q_3063.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, q_3063.Get(1))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.4 * ToNum(k_2926)))))), "\" fill=\"#ffd66b\" opacity=\"0\"><animate attributeName=\"cy\" values=\"", ToStr(Call(f1_17, V.Undef, q_3063.Get(1))), ";", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(q_3063.Get(1)) - (10D * ToNum(k_2926))))))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_3064)))), "s\" begin=\"", ToStr(b_3065), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;1;0\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_3064)))), "s\" begin=\"", ToStr(b_3065), "s\" repeatCount=\"indefinite\"/></circle>"));
return default;
}, 1, "", true));
un_2928.V(Call(glowE_78, V.Undef, p_2925, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(44D)), ((V)(26D)), ((V)("#ff8a3a")), ((V)(0.35)), ((V)(1D))));
}
return Lit(ref _sh[203], _ln[203], ((V)(defs_2929.Str)), ((V)(un_2928.Str)), ((V)(f_2927.Str)), Call(bbOf_28, V.Undef, Arr(Call(p_2925, V.Undef, ((V)((((-W_2861) / 2D) - 9D))), ((V)(0D)), ((V)(((-DZ_2862) / 2D)))), Call(p_2925, V.Undef, ((V)(((W_2861 / 2D) + 9D))), ((V)(0D)), ((V)((DZ_2862 / 2D)))), Call(p_2925, V.Undef, ((V)((((-W_2861) / 2D) - 9D))), ((V)(0D)), ((V)((DZ_2862 / 2D)))), Call(p_2925, V.Undef, ((V)(((W_2861 / 2D) + 9D))), ((V)(0D)), ((V)(((-DZ_2862) / 2D)))), Call(p_2925, V.Undef, ((V)(0D)), ((V)((Truthy(lit_2858) ? 76D : (GY_2866 + 4D)))), ((V)(0D)))), ((V)(3D))));
return default;
}, 1, "", true), ref _ic2916[197]);
return D_2867;
return default;
}, 1, "", true), ref _ic383[198]);
SetC(RD_8, "SET7", Lit(ref _sh[215], _ln[215], Lit(ref _sh[204], _ln[204], ((V)("kiddie")), ((V)("Rippling water")), ((V)("A clean three-ring inflatable kiddie pool: fat glossy blue and white tubes printed with little fish and starfish. The water is alive with moving sunlight caustics, ripples and sparkles, a rubber duck drifts round and a beach ball bobs. Seats 2 splashing creatures."))), Lit(ref _sh[205], _ln[205], ((V)("plunge")), ((V)("Rippling water")), ((V)("A round above-ground plunge pool built from vertical cedar staves held by two steel hoops, with a wide cedar cap, cedar steps and stainless handrails. Deep teal water with drifting caustics, ripples, a floating thermometer and a couple of leaves. Seats 3."))), Lit(ref _sh[206], _ln[206], ((V)("koiPond")), ((V)("Koi swimming")), ((V)("A natural pond ringed with mossy boulders. Water spills off a stone ledge in a flowing waterfall with foam and mist, five koi (kohaku, showa, ogon, yamabuki) swim lazy loops under the surface, lily pads sway, two pink lotus flowers bloom and cattails nod."))), Lit(ref _sh[207], _ln[207], ((V)("lapPool")), ((V)("Heated \u00b7 steaming")), ((V)("A long travertine-edged lap pool with a blue mosaic waterline, lane stripes on the floor and a red-white-blue lane rope that bobs on the surface. The sunken sun shelf at the end holds an in-water chaise. Warm water steams gently. Seats 4."))), Lit(ref _sh[208], _ln[208], ((V)("lagoon")), ((V)("Waterfalls + infinity edge")), ((V)("A dark-stone lagoon with a glass front wall, so you see the water in cross-section with light rays and rising bubbles. A grotto waterfall pours over a hidden cave, the right side spills over an infinity edge into a catch trough, and the swim-up bar has stools in the water and tropical drinks. Seats 5."))), Lit(ref _sh[209], _ln[209], ((V)("marbleFount")), ((V)("Flowing fountain")), ((V)("Three Carrara marble tiers with gold rims. A crown jet sprays from the gold finial, water spills over every bowl rim in shining curtains, four gold swans spout into the basin, and each pool ripples with sunlight caustics."))), Lit(ref _sh[210], _ln[210], ((V)("obelisk")), ((V)("Fire on water")), ((V)("A razor-sharp obsidian obelisk that hovers above a black reflecting basin. Living fire tongues rise straight out of the rippling water around its base, the polished faces glow with firelight and the water mirrors the flames."))), Lit(ref _sh[211], _ln[211], ((V)("chiminea")), ((V)("Live fire")), ((V)("A pot-bellied terracotta chiminea with a hand-painted Talavera band on a wrought-iron stand. The logs and flames burn inside the clay chamber behind the arched mouth (you can see the wall thickness at the lip), smoke and sparks rise from the chimney and the mouth throws a warm glow on the ground."))), Lit(ref _sh[212], _ln[212], ((V)("bowlPit")), ((V)("fire")), ((V)("Tap to light")), ((V)("A deep steel bowl fire pit with a wide lip, four bent tube legs and a poker. The bowl is soot-darkened inside with a bed of ash and three split logs. Tap to light it: flames roar up out of the logs, coals and log cracks glow, embers drift up and smoke rises."))), Lit(ref _sh[213], _ln[213], ((V)("kettle")), ((V)("grill")), ((V)("Tap to grill")), ((V)("The classic red enamel kettle grill: glossy dome lid with a chrome vent and thermometer, black handle, ash catcher, triangle rack and two wheels. Tap to grill: the lid comes off and hangs on the side, the charcoal glows, burgers with melting cheese, sausages and corn sizzle and smoke billows up."))), Lit(ref _sh[214], _ln[214], ((V)("hibachi")), ((V)("coals")), ((V)("Tap to light")), ((V)("A heavy cast-iron hibachi with casting ribs, rust patina, sliding draft doors, wooden end handles and twin grates on notched posts. Tap to light: the draft doors slide open, the briquettes catch one by one (orange cores, grey ash coat), small flames lick up and two yakitori skewers start to sizzle.")))), ref _ic383[199]);
edit6_82 = GetC(RD_8, "edit", ref _ic383[200]);
SetC(RD_8, "edit", Fn((V _arrowThis3073, int _argc3066, V rows_3072, V _a3069, V _a3070, V _a3071, V[] _rest3067) => {
MC[] _mc3083 = _mc;
return InvokeC(Call(edit6_82, V.Undef, rows_3072), "map", ref _mc3083[173], Fn((V _arrowThis3081, int _argc3074, V r_3080, V _a3077, V _a3078, V _a3079, V[] _rest3075) => {
IC[] _ic3082 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET7", ref _ic3082[203]), GetC(r_3080, "id", ref _ic3082[204]))) ? Object_assign(NewObj(0).V, r_3080, GetK(GetC(RD_8, "SET7", ref _ic3082[201]), GetC(r_3080, "id", ref _ic3082[202]))) : r_3080);
}, 1, "", true));
}, 1, "", true), ref _ic383[205]);
SetC(RD_8, "H7", NewObj(37).Put("isPlay", isPlay_38).Put("B", B_39).Put("anV", anV_41).Put("atV", atV_42).Put("once", once_43).Put("onceT", onceT_44).Put("st", st_45).Put("G", G_46).Put("L", L_47).Put("lerp", lerp_48).Put("lerpA", lerpA_50).Put("ellPts", ellPts_51).Put("rrPts", rrPts_52).Put("shPts", shPts_53).Put("lp", lp_54).Put("sp", sp_55).Put("quad", quad_56).Put("planeT", planeT_57).Put("facing", facing_58).Put("aboveFront", aboveFront_59).Put("tube", tube_60).Put("curve", curve_61).Put("water", water_68).Put("WP", WP_63).Put("WDEF", WDEF_69).Put("fall", fall_70).Put("stream", stream_71).Put("FDEF", FDEF_72).Put("flames", flames_76).Put("tongue", tongue_74).Put("embers", embers_75).Put("smoke", smoke_77).Put("glowE", glowE_78).Put("DUCK", DUCK_79).Put("BBALL", BBALL_80).Put("BBDEF", BBDEF_81).Put("ripple", ripple_66).V, ref _ic383[206]);
SetC(RD_8, "PLUS7", ((V)(1D)), ref _ic383[207]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
