// reno-plus7.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus7_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("play", "");
        // lerp (reno-plus7.js:21), called directly
        static double H166(double a_167, double b_168, double t_169) { return (a_167 + ((b_168 - a_167) * t_169)); }
        static readonly IC[] _ic = new IC[346];
        public static void Run()
        {
Call(Named(boot_374 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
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
pts_93 = Call(shPts_53, V.Undef, GetC(o_91, "sh", ref _ic[0]));
Lp_94 = Call(lp_54, V.Undef, pts_93);
C_95 = (GetC(o_91, "pal", ref _ic[1]) is var _t111 && Truthy(_t111) ? _t111 : GetC(WP_63, "pool", ref _ic[2]));
R_96 = Call(rng_19, V.Undef, Add(id_92, (GetC(o_91, "seed", ref _ic[3]) is var _t112 && Truthy(_t112) ? _t112 : ((V)("")))));
cs_97 = (GetC(o_91, "cs", ref _ic[4]) is var _t113 && Truthy(_t113) ? _t113 : ((V)(1D)));
x0_98 = 1000000000D;
x1_99 = (-1000000000D);
z0_100 = 1000000000D;
z1_101 = (-1000000000D);
cx_102 = 0D;
cz_103 = 0D;
InvokeC(pts_93, "forEach", ref _ic[7], Fn((V _arrowThis121, int _argc114, V q_120, V _a117, V _a118, V _a119, V[] _rest115) => {
x0_98 = Min(x0_98, ToNum(GetIdx(q_120, 0D)));
x1_99 = Max(x1_99, ToNum(GetIdx(q_120, 0D)));
z0_100 = Min(z0_100, ToNum(GetIdx(q_120, 1D)));
z1_101 = Max(z1_101, ToNum(GetIdx(q_120, 1D)));
cx_102 = (cx_102 + (ToNum(GetIdx(q_120, 0D)) / ToNum(GetC(pts_93, "length", ref _ic[5]))));
cz_103 = (cz_103 + (ToNum(GetIdx(q_120, 1D)) / ToNum(GetC(pts_93, "length", ref _ic[6]))));
return default;
}, 1, "", true));
rect_104 = Fn((V _arrowThis130, int _argc122, V fill_128, V op_129, V _a126, V _a127, V[] _rest123) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_17, V.Undef, ((V)((x0_98 - 2D))))), "\" y=\"", ToStr(Call(f1_17, V.Undef, ((V)((z0_100 - 2D))))), "\" width=\"", ToStr(Call(f1_17, V.Undef, ((V)(((x1_99 - x0_98) + 4D))))), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(((z1_101 - z0_100) + 4D))))), "\" fill=\"", ToStr(fill_128), "\" opacity=\"", ToStr(op_129), "\"/>")));
}, 2, "", true);
t1_105 = (22D * ToNum(cs_97));
t2_106 = (31D * ToNum(cs_97));
sp1_107 = (Truthy(GetC(o_91, "slow", ref _ic[8])) ? 2D : 1D);
defs_108 = ((V)(JsStrBuf.Begin().S(string.Concat("<clipPath id=\"", ToStr(id_92), "L\"><path d=\"", ToStr(Lp_94), "\"/></clipPath>")).S((Truthy(GetC(o_91, "rim", ref _ic[20])) ? string.Concat("<clipPath id=\"", ToStr(id_92), "S\"><path d=\"", ToStr((Truthy(GetC(GetC(o_91, "rim", ref _ic[18]), "p3", ref _ic[19])) ? ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(GetC(GetC(o_91, "rim", ref _ic[9]), "p3", ref _ic[10]), "map", ref _ic[11], Fn((V _arrowThis138, int _argc131, V q_137, V _a134, V _a135, V _a136, V[] _rest132) => {
return Call(P2_21, V.Undef, CallSpread(p_90, V.Undef, new ArrBuilder().Spread(q_137).V));
}, 1, "", true)), "join", ref _ic[12], ((V)("L")))).S("Z").End())) : Call(sp_55, V.Undef, p_90, Call(shPts_53, V.Undef, (GetC(GetC(o_91, "rim", ref _ic[13]), "sh", ref _ic[14]) is var _t139 && Truthy(_t139) ? _t139 : GetC(o_91, "sh", ref _ic[15]))), GetC(GetC(o_91, "rim", ref _ic[16]), "y", ref _ic[17])))), "\"/></clipPath>") : "")).S(string.Concat("<linearGradient id=\"", ToStr(id_92), "g\" gradientUnits=\"userSpaceOnUse\" x1=\"", ToStr(Call(f1_17, V.Undef, ((V)((cx_102 - ((x1_99 - x0_98) * 0.12)))))), "\" y1=\"", ToStr(Call(f1_17, V.Undef, ((V)(z0_100)))), "\" x2=\"", ToStr(Call(f1_17, V.Undef, ((V)((cx_102 + ((x1_99 - x0_98) * 0.12)))))), "\" y2=\"", ToStr(Call(f1_17, V.Undef, ((V)(z1_101)))), "\">", ToStr(Call(st_45, V.Undef, Arr(Arr(((V)(0D)), GetIdx(C_95, 2D), Call(n4_20, V.Undef, ((V)((0.92 * ToNum((GetC(o_91, "tint", ref _ic[21]) is var _t140 && Truthy(_t140) ? _t140 : ((V)(1D))))))))), Arr(((V)(0.3)), GetIdx(C_95, 1D), Call(n4_20, V.Undef, ((V)((0.55 * ToNum((GetC(o_91, "tint", ref _ic[22]) is var _t141 && Truthy(_t141) ? _t141 : ((V)(1D))))))))), Arr(((V)(1D)), GetIdx(C_95, 0D), Call(n4_20, V.Undef, ((V)((0.4 * ToNum((GetC(o_91, "tint", ref _ic[23]) is var _t142 && Truthy(_t142) ? _t142 : ((V)(1D)))))))))))), "</linearGradient>")).S(string.Concat("<pattern id=\"", ToStr(id_92), "a\" width=\"", ToStr(Call(f1_17, V.Undef, ((V)(t1_105)))), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(t1_105)))), "\" patternUnits=\"userSpaceOnUse\"><path d=\"", ToStr(C1_64), "\" transform=\"scale(", ToStr(cs_97), ")\" fill=\"none\" stroke=\"", ToStr(GetIdx(C_95, 3D)), "\" stroke-width=\"0.85\" stroke-linecap=\"round\"/><animateTransform attributeName=\"patternTransform\" type=\"translate\" values=\"0 0;", ToStr(Call(f1_17, V.Undef, ((V)(t1_105)))), " ", ToStr(Call(f1_17, V.Undef, ((V)(t1_105)))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)((9D * sp1_107))))), "s\" repeatCount=\"indefinite\"/></pattern>")).S(string.Concat("<pattern id=\"", ToStr(id_92), "b\" width=\"", ToStr(Call(f1_17, V.Undef, ((V)(t2_106)))), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(t2_106)))), "\" patternUnits=\"userSpaceOnUse\"><path d=\"", ToStr(C2_65), "\" transform=\"scale(", ToStr(cs_97), ")\" fill=\"none\" stroke=\"", ToStr(GetIdx(C_95, 3D)), "\" stroke-width=\"1.1\" stroke-linecap=\"round\"/><animateTransform attributeName=\"patternTransform\" type=\"translate\" values=\"", ToStr(Call(f1_17, V.Undef, ((V)(t2_106)))), " 0;0 ", ToStr(Call(f1_17, V.Undef, ((V)(t2_106)))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)((13D * sp1_107))))), "s\" repeatCount=\"indefinite\"/></pattern>")).S(string.Concat("<pattern id=\"", ToStr(id_92), "w\" width=\"16\" height=\"9\" patternUnits=\"userSpaceOnUse\"><path d=\"M1.5 2.6q2.2-1.5 4.4 0M9.5 7q2.2-1.5 4.4 0\" stroke=\"#ffffff\" stroke-width=\"0.55\" stroke-linecap=\"round\" fill=\"none\"/><animateTransform attributeName=\"patternTransform\" type=\"translate\" values=\"0 0;", (Truthy(GetC(o_91, "flow", ref _ic[24])) ? "32 0" : "16 9"), "\" dur=\"", NumStr((Truthy(GetC(o_91, "flow", ref _ic[25])) ? 3D : (7D * sp1_107))), "s\" repeatCount=\"indefinite\"/></pattern>")).S(string.Concat("<pattern id=\"", ToStr(id_92), "v\" width=\"23\" height=\"13\" patternUnits=\"userSpaceOnUse\"><path d=\"M2 4q3-2 6 0M13 10q3-2 6 0\" stroke=\"#ffffff\" stroke-width=\"0.45\" stroke-linecap=\"round\" fill=\"none\"/><animateTransform attributeName=\"patternTransform\" type=\"translate\" values=\"0 0;", (Truthy(GetC(o_91, "flow", ref _ic[26])) ? "46 0" : "-23 13"), "\" dur=\"", NumStr((Truthy(GetC(o_91, "flow", ref _ic[27])) ? 4.2 : (10D * sp1_107))), "s\" repeatCount=\"indefinite\"/></pattern>")).V(Call(BLUR_27, V.Undef, ((V)(JsStrBuf.Begin().V(id_92).S("f").End())), ((V)(1.6)))).End()));
s_109 = new JsStrBuf(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(Lp_94), "\" fill=\"", ToStr(GetIdx(C_95, 0D)), "\"/>")).V((GetC(o_91, "floor", ref _ic[28]) is var _t143 && Truthy(_t143) ? _t143 : ((V)("")))).End());
s_109.V(Add(Add(Call(rect_104, V.Undef, ((V)(string.Concat("url(#", ToStr(id_92), "a)"))), (GetC(o_91, "caust", ref _ic[30]).IsNullish ? ((V)(0.42)) : GetC(o_91, "caust", ref _ic[29]))), Call(rect_104, V.Undef, ((V)(string.Concat("url(#", ToStr(id_92), "b)"))), ((V)((ToNum((GetC(o_91, "caust", ref _ic[32]).IsNullish ? ((V)(0.42)) : GetC(o_91, "caust", ref _ic[31]))) * 0.7))))), (GetC(o_91, "under", ref _ic[33]) is var _t144 && Truthy(_t144) ? _t144 : ((V)("")))));
s_109.S(string.Concat("<path d=\"", ToStr(Lp_94), "\" fill=\"url(#", ToStr(id_92), "g)\"/><path d=\"", ToStr(Lp_94), "\" fill=\"none\" stroke=\"", ToStr(GetIdx(C_95, 2D)), "\" stroke-width=\"", ToStr((GetC(o_91, "edge", ref _ic[34]) is var _t145 && Truthy(_t145) ? _t145 : ((V)(5D)))), "\" opacity=\"0.5\" filter=\"url(#", ToStr(id_92), "f)\"/>"));
s_109.V(Add(Call(rect_104, V.Undef, ((V)(string.Concat("url(#", ToStr(id_92), "w)"))), (GetC(o_91, "wave", ref _ic[36]).IsNullish ? ((V)(0.5)) : GetC(o_91, "wave", ref _ic[35]))), Call(rect_104, V.Undef, ((V)(string.Concat("url(#", ToStr(id_92), "v)"))), ((V)((ToNum((GetC(o_91, "wave", ref _ic[38]).IsNullish ? ((V)(0.5)) : GetC(o_91, "wave", ref _ic[37]))) * 0.75))))));
InvokeC((GetC(o_91, "rip", ref _ic[39]) is var _t154 && Truthy(_t154) ? _t154 : Arr()), "forEach", ref _ic[40], Fn((V _arrowThis153, int _argc146, V r_152, V _a149, V _a150, V _a151, V[] _rest147) => {
return ((V)(s_109.V(CallSpread(ripple_66, V.Undef, new ArrBuilder().Spread(r_152).V)).Str));
}, 1, "", true));
Call(rep_18, V.Undef, (GetC(o_91, "gl", ref _ic[42]).IsNullish ? ((V)(6D)) : GetC(o_91, "gl", ref _ic[41])), Fn((V _arrowThis162, int _argc155, V i_161, V _a158, V _a159, V _a160, V[] _rest156) => {
V q_163 = default;
double f_164 = 0;
double d_165 = 0;
q_163 = GetIdx(pts_93, System.Math.Floor((ToNum(Call(R_96, V.Undef)) * ToNum(GetC(pts_93, "length", ref _ic[43])))));
f_164 = (System.Math.Sqrt(ToNum(Call(R_96, V.Undef))) * 0.85);
d_165 = (2.2 + (ToNum(Call(R_96, V.Undef)) * 1.6));
s_109.S(string.Concat("<path d=\"", ToStr(STAR4_67), "\" fill=\"#ffffff\" opacity=\"0\" transform=\"translate(", ToStr(Call(f1_17, V.Undef, ((V)(H166(cx_102, ToNum(GetIdx(q_163, 0D)), f_164))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(H166(cz_103, ToNum(GetIdx(q_163, 1D)), f_164))))), ") scale(", ToStr(Call(n4_20, V.Undef, ((V)((0.8 + (ToNum(Call(R_96, V.Undef)) * 0.7)))))), ")\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0;0;1;0")), Call(n4_20, V.Undef, ((V)(d_165))), Call(n4_20, V.Undef, ((V)(((-ToNum(Call(R_96, V.Undef))) * d_165)))))), "</path>"));
return default;
}, 1, "", true));
s_109.V((GetC(o_91, "over", ref _ic[44]) is var _t170 && Truthy(_t170) ? _t170 : ((V)("")))).S(string.Concat("<path d=\"", ToStr(Lp_94), "\" fill=\"none\" stroke=\"", ToStr(GetIdx(C_95, 3D)), "\" stroke-width=\"0.7\" opacity=\"0.75\"/>"));
svg_110 = ((V)(string.Concat("<g", (Truthy(GetC(o_91, "rim", ref _ic[45])) ? string.Concat(" clip-path=\"url(#", ToStr(id_92), "S)\"") : ""), "><g transform=\"", ToStr(Call(planeH_25, V.Undef, p_90, GetC(o_91, "y", ref _ic[46]))), "\"><g clip-path=\"url(#", ToStr(id_92), "L)\">", s_109.Str, "</g>", ToStr((GetC(o_91, "top", ref _ic[47]) is var _t171 && Truthy(_t171) ? _t171 : ((V)("")))), "</g></g>")));
return NewObj(2).Put("defs", defs_108).Put("svg", svg_110).V;
return default;
}, 2, "water", false);
fall_70 = Fn((V _self172, int _argc173, V p_179, V k_180, V A_181, V Cc_182, V[] _rest174) => {
V a_185 = default;
V c_186 = default;
V b_187 = default;
double n_188 = 0;
JsStrBuf s_189 = null;
V m_190 = default;
V Bt_183 = default;
V o_184 = default;
if (_self172.IsNullish) _self172 = GlobalV;
Bt_183 = (_argc173 > 4 ? _rest174[0] : V.Undef);
o_184 = (_argc173 > 5 ? _rest174[1] : V.Undef);
o_184 = (o_184 is var _t191 && Truthy(_t191) ? _t191 : NewObj(0).V);
a_185 = InvokeC(A_181, "map", ref _ic[48], Fn((V _arrowThis199, int _argc192, V q_198, V _a195, V _a196, V _a197, V[] _rest193) => {
return CallSpread(p_179, V.Undef, new ArrBuilder().Spread(q_198).V);
}, 1, "", true));
c_186 = InvokeC(Cc_182, "map", ref _ic[49], Fn((V _arrowThis207, int _argc200, V q_206, V _a203, V _a204, V _a205, V[] _rest201) => {
return CallSpread(p_179, V.Undef, new ArrBuilder().Spread(q_206).V);
}, 1, "", true));
b_187 = InvokeC(Bt_183, "map", ref _ic[50], Fn((V _arrowThis215, int _argc208, V q_214, V _a211, V _a212, V _a213, V[] _rest209) => {
return CallSpread(p_179, V.Undef, new ArrBuilder().Spread(q_214).V);
}, 1, "", true));
n_188 = (ToNum(GetC(a_185, "length", ref _ic[51])) - 1D);
s_189 = new JsStrBuf(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(a_185, "map", ref _ic[52], P2_21), "join", ref _ic[53], ((V)("L")))), "Q", ToStr(Call(P2_21, V.Undef, GetIdx(c_186, n_188))), " ", ToStr(Call(P2_21, V.Undef, GetIdx(b_187, n_188))), "L", ToStr(InvokeC(InvokeC(InvokeC(InvokeC(b_187, "slice", ref _ic[54]), "reverse", ref _ic[55]), "map", ref _ic[56], P2_21), "join", ref _ic[57], ((V)("L")))), "Q", ToStr(Call(P2_21, V.Undef, GetIdx(c_186, 0D))), " ", ToStr(Call(P2_21, V.Undef, GetIdx(a_185, 0D))), "Z\" fill=\"url(#w7fall)\" opacity=\"", ToStr((GetC(o_184, "op", ref _ic[58]) is var _t216 && Truthy(_t216) ? _t216 : ((V)(0.8)))), "\"/>"));
m_190 = (GetC(o_184, "streaks", ref _ic[59]) is var _t217 && Truthy(_t217) ? _t217 : ((V)(Max(4D, ((n_188 * 2D) + 2D)))));
Call(rep_18, V.Undef, m_190, Fn((V _arrowThis225, int _argc218, V i_224, V _a221, V _a222, V _a223, V[] _rest219) => {
double t_226 = 0;
V A1_227 = default;
V C2_228 = default;
V B1_229 = default;
double len_230 = 0;
t_226 = (ToNum(Add(i_224, ((V)(0.5)))) / ToNum(m_190));
A1_227 = Call(lerpA_50, V.Undef, a_185, ((V)(t_226)));
C2_228 = Call(lerpA_50, V.Undef, c_186, ((V)(t_226)));
B1_229 = Call(lerpA_50, V.Undef, b_187, ((V)(t_226)));
len_230 = (Hypot((ToNum(GetIdx(B1_229, 0D)) - ToNum(GetIdx(A1_227, 0D))), (ToNum(GetIdx(B1_229, 1D)) - ToNum(GetIdx(A1_227, 1D)))) + 1D);
s_189.S(string.Concat("<path d=\"M", ToStr(Call(P2_21, V.Undef, A1_227)), "Q", ToStr(Call(P2_21, V.Undef, C2_228)), " ", ToStr(Call(P2_21, V.Undef, B1_229)), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)(((0.45 + ((ToNum(i_224) % 3D) * 0.22)) * ToNum(k_180)))))), "\" stroke-linecap=\"round\" stroke-dasharray=\"", ToStr(Call(f1_17, V.Undef, ((V)((len_230 * 0.22))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((len_230 * 0.14))))), "\" opacity=\"", ToStr(Call(n4_20, V.Undef, ((V)((0.45 + ((ToNum(i_224) % 2D) * 0.35)))))), "\">", ToStr(Call(an_26, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_17, V.Undef, ((V)((len_230 * 0.72))))).End())), Call(n4_20, V.Undef, ((V)((0.55 + ((ToNum(i_224) % 4D) * 0.07))))), Call(n4_20, V.Undef, ((V)(((-ToNum(i_224)) * 0.13)))))), "</path>"));
return default;
}, 1, "", true));
if (!SEqN(GetC(o_184, "foam", ref _ic[60]), 0D)) {
Call(rep_18, V.Undef, ((V)(Max(3D, (n_188 + 2D)))), Fn((V _arrowThis238, int _argc231, V i_237, V _a234, V _a235, V _a236, V[] _rest232) => {
Tup B1_239 = default;
double d_240 = 0;
B1_239 = CallT(lerpA_50, V.Undef, b_187, ((V)((ToNum(i_237) / Max(1D, (n_188 + 1D))))));
d_240 = (0.8 + ((ToNum(i_237) % 3D) * 0.2));
s_189.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, B1_239.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, B1_239.Get(1))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((2.6 * ToNum(k_180)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.2 * ToNum(k_180)))))), "\" fill=\"#ffffff\" opacity=\"0.8\">", ToStr(Call(an_26, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_17, V.Undef, ((V)((1.6 * ToNum(k_180)))))).S(";").V(Call(f1_17, V.Undef, ((V)((3.2 * ToNum(k_180)))))).S(";").V(Call(f1_17, V.Undef, ((V)((1.6 * ToNum(k_180)))))).End())), ((V)(d_240)), ((V)(((-ToNum(i_237)) * 0.3))))), ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.9;0.5;0.9")), ((V)(d_240)), ((V)(((-ToNum(i_237)) * 0.3))))), "</ellipse>"));
return default;
}, 1, "", true));
}
if (!SEqN(GetC(o_184, "mist", ref _ic[61]), 0D)) {
Tup M_241 = default;
M_241 = CallT(lerpA_50, V.Undef, b_187, ((V)(0.5)));
s_189.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, M_241.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(M_241.Get(1)) - (3D * ToNum(k_180))))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum((GetC(o_184, "mw", ref _ic[62]) is var _t242 && Truthy(_t242) ? _t242 : ((V)(14D)))) * ToNum(k_180)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((5D * ToNum(k_180)))))), "\" fill=\"#ffffff\" filter=\"url(#w7m)\" opacity=\"0.5\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.35;0.65;0.35")), ((V)(2.6)))), "</ellipse>"));
}
return ((V)(s_189.Str));
return default;
}, 6, "fall", false);
tongue_74 = Fn((V _self243, int _argc244, V R_250, V h_251, V w_252, V d_253, V[] _rest245) => {
V V_255 = default;
V Ly_256 = default;
V b_254 = default;
if (_self243.IsNullish) _self243 = GlobalV;
b_254 = (_argc244 > 4 ? _rest245[0] : V.Undef);
V_255 = Call(rep_18, V.Undef, ((V)(4D)), FnTup((V _arrowThis263, int _argc257, V _a259, V _a260, V _a261, V _a262, V[] _rest258) => {
return new Tup(((V)((((ToNum(Call(R_250, V.Undef)) - 0.5) * ToNum(w_252)) * 2.4))), ((V)((ToNum(h_251) * (0.74 + (ToNum(Call(R_250, V.Undef)) * 0.38))))));
}, 0, "", true));
InvokeC(V_255, "push", ref _ic[63], GetIdx(V_255, 0D));
Ly_256 = Fn((V _arrowThis273, int _argc264, V sc_270, V f_271, V dy_272, V _a269, V[] _rest265) => {
return ((V)(string.Concat("<path d=\"", ToStr(Call(FLP_73, V.Undef, ((V)((ToNum(GetIdx(GetIdx(V_255, 0D), 0D)) * ToNum(sc_270)))), ((V)((ToNum(GetIdx(GetIdx(V_255, 0D), 1D)) * ToNum(sc_270)))), ((V)((ToNum(w_252) * ToNum(sc_270)))))), "\" fill=\"", ToStr(f_271), "\"", (Truthy(dy_272) ? string.Concat(" transform=\"translate(0 ", ToStr(dy_272), ")\"") : ""), ">", ToStr(Call(anV_41, V.Undef, ((V)("d")), InvokeC(V_255, "map", ref _ic[64], Fn((V _arrowThis281, int _argc274, V v_280, V _a277, V _a278, V _a279, V[] _rest275) => {
return Call(FLP_73, V.Undef, ((V)((ToNum(GetIdx(v_280, 0D)) * ToNum(sc_270)))), ((V)((ToNum(GetIdx(v_280, 1D)) * ToNum(sc_270)))), ((V)((ToNum(w_252) * ToNum(sc_270)))));
}, 1, "", true)), d_253, b_254)), "</path>")));
}, 3, "", true);
return Add(Add(Call(Ly_256, V.Undef, ((V)(1D)), ((V)("url(#f7o)"))), Call(Ly_256, V.Undef, ((V)(0.66)), ((V)("url(#f7m)")), Call(f1_17, V.Undef, ((V)((ToNum(w_252) * 0.1)))))), Call(Ly_256, V.Undef, ((V)(0.36)), ((V)("url(#f7c)")), Call(f1_17, V.Undef, ((V)((ToNum(w_252) * 0.2))))));
return default;
}, 5, "tongue", false);
flames_76 = Fn((V _self282, int _argc283, V q_289, V u_290, V o_291, V _a288, V[] _rest284) => {
V R_292 = default;
V n_293 = default;
V spr_294 = default;
V h_295 = default;
V w_296 = default;
JsStrBuf s_297 = null;
V T_298 = default;
if (_self282.IsNullish) _self282 = GlobalV;
o_291 = (o_291 is var _t299 && Truthy(_t299) ? _t299 : NewObj(0).V);
R_292 = Call(rng_19, V.Undef, (GetC(o_291, "seed", ref _ic[65]) is var _t300 && Truthy(_t300) ? _t300 : ((V)("f"))));
n_293 = (GetC(o_291, "n", ref _ic[66]) is var _t301 && Truthy(_t301) ? _t301 : ((V)(5D)));
spr_294 = (GetC(o_291, "sp", ref _ic[68]).IsNullish ? ((V)(9D)) : GetC(o_291, "sp", ref _ic[67]));
h_295 = (GetC(o_291, "h", ref _ic[69]) is var _t302 && Truthy(_t302) ? _t302 : ((V)(16D)));
w_296 = (GetC(o_291, "w", ref _ic[70]) is var _t303 && Truthy(_t303) ? _t303 : ((V)(3.6)));
s_297 = new JsStrBuf("");
if (!(Truthy(GetC(o_291, "noGlow", ref _ic[71])))) {
s_297.S(string.Concat("<ellipse cx=\"0\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(h_295)) * 0.35))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(spr_294) * 1.2) + 9D))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(h_295) * 0.85))))), "\" fill=\"url(#f7g)\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.7;1;0.78;0.95;0.7")), ((V)(1.3)))), "</ellipse>"));
}
T_298 = InvokeC(Call(rep_18, V.Undef, n_293, Fn((V _arrowThis320, int _argc313, V i_319, V _a316, V _a317, V _a318, V[] _rest314) => {
double x_321 = 0;
double c_322 = 0;
x_321 = (SEqN(n_293, 1D) ? 0D : ((((ToNum(i_319) / (ToNum(n_293) - 1D)) - 0.5) * ToNum(spr_294)) * 2D));
c_322 = (1D - (System.Math.Abs(x_321) / ((ToNum(spr_294) * 1.5) + 0.000001)));
return NewObj(3).Put("x", ((V)((x_321 + ((ToNum(Call(R_292, V.Undef)) - 0.5) * 2D))))).Put("hh", ((V)(((ToNum(h_295) * (0.45 + (0.55 * c_322))) * (0.85 + (ToNum(Call(R_292, V.Undef)) * 0.3)))))).Put("ww", ((V)((ToNum(w_296) * (0.72 + (0.38 * c_322)))))).V;
return default;
}, 1, "", true)), "sort", ref _ic[74], Fn((V _arrowThis312, int _argc304, V a_310, V b_311, V _a308, V _a309, V[] _rest305) => {
return ((V)((ToNum(GetC(a_310, "hh", ref _ic[72])) - ToNum(GetC(b_311, "hh", ref _ic[73])))));
}, 2, "", true));
InvokeC(T_298, "forEach", ref _ic[78], Fn((V _arrowThis330, int _argc323, V t_329, V _a326, V _a327, V _a328, V[] _rest324) => {
return ((V)(s_297.S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_17, V.Undef, GetC(t_329, "x", ref _ic[75]))), " 0)\">", ToStr(Call(tongue_74, V.Undef, R_292, GetC(t_329, "hh", ref _ic[76]), GetC(t_329, "ww", ref _ic[77]), ((V)((0.5 + (ToNum(Call(R_292, V.Undef)) * 0.4)))), ((V)((-ToNum(Call(R_292, V.Undef))))))), "</g>")).Str));
}, 1, "", true));
if (!SEqN(GetC(o_291, "emb", ref _ic[79]), 0D)) {
s_297.V(Call(embers_75, V.Undef, R_292, (GetC(o_291, "emb", ref _ic[80]) is var _t331 && Truthy(_t331) ? _t331 : ((V)(4D))), Add(spr_294, ((V)(4D))), h_295));
}
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, q_289)), ") scale(", ToStr(Call(n4_20, V.Undef, u_290)), ")\">", s_297.Str, "</g>")));
return default;
}, 3, "flames", false);
smoke_77 = Fn((V _self332, int _argc333, V q_339, V u_340, V o_341, V _a338, V[] _rest334) => {
V R_342 = default;
V n_343 = default;
V H_344 = default;
V col_345 = default;
V op_346 = default;
V d_347 = default;
if (_self332.IsNullish) _self332 = GlobalV;
o_341 = (o_341 is var _t348 && Truthy(_t348) ? _t348 : NewObj(0).V);
R_342 = Call(rng_19, V.Undef, (GetC(o_341, "seed", ref _ic[81]) is var _t349 && Truthy(_t349) ? _t349 : ((V)("s"))));
n_343 = (GetC(o_341, "n", ref _ic[82]) is var _t350 && Truthy(_t350) ? _t350 : ((V)(5D)));
H_344 = (GetC(o_341, "H", ref _ic[83]) is var _t351 && Truthy(_t351) ? _t351 : ((V)(50D)));
col_345 = (GetC(o_341, "col", ref _ic[84]) is var _t352 && Truthy(_t352) ? _t352 : ((V)("#8a8784")));
op_346 = (GetC(o_341, "op", ref _ic[85]) is var _t353 && Truthy(_t353) ? _t353 : ((V)(0.35)));
d_347 = (GetC(o_341, "d", ref _ic[86]) is var _t354 && Truthy(_t354) ? _t354 : ((V)(4.5)));
return ((V)(JsStrBuf.Begin().S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, q_339)), ") scale(", ToStr(Call(n4_20, V.Undef, u_340)), ")\" filter=\"url(#f7s)\">")).V(InvokeC(Call(rep_18, V.Undef, n_343, Fn((V _arrowThis362, int _argc355, V i_361, V _a358, V _a359, V _a360, V[] _rest356) => {
V b_363 = default;
double dx_364 = 0;
b_363 = Add(((V)((((-ToNum(i_361)) * ToNum(d_347)) / ToNum(n_343)))), (GetC(o_341, "b", ref _ic[87]) is var _t365 && Truthy(_t365) ? _t365 : ((V)(0D))));
dx_364 = ((ToNum(Call(R_342, V.Undef)) - 0.3) * ToNum((GetC(o_341, "drift", ref _ic[88]) is var _t366 && Truthy(_t366) ? _t366 : ((V)(14D)))));
return ((V)(string.Concat("<circle cx=\"0\" cy=\"0\" r=\"3\" fill=\"", ToStr(col_345), "\" opacity=\"0\"><animate attributeName=\"cx\" values=\"0;", ToStr(Call(f1_17, V.Undef, ((V)((dx_364 * 0.4))))), ";", ToStr(Call(f1_17, V.Undef, ((V)(dx_364)))), "\" dur=\"", ToStr(d_347), "s\"", ToStr(Call(B_39, V.Undef, b_363)), " repeatCount=\"indefinite\"/><animate attributeName=\"cy\" values=\"0;", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(H_344)) * 0.5))))), ";", ToStr(Call(f1_17, V.Undef, ((V)((-ToNum(H_344)))))), "\" dur=\"", ToStr(d_347), "s\"", ToStr(Call(B_39, V.Undef, b_363)), " repeatCount=\"indefinite\"/><animate attributeName=\"r\" values=\"", ToStr(Call(f1_17, V.Undef, (GetC(o_341, "r0", ref _ic[89]) is var _t367 && Truthy(_t367) ? _t367 : ((V)(2.5))))), ";", ToStr(Call(f1_17, V.Undef, ((V)((ToNum((GetC(o_341, "r1", ref _ic[90]) is var _t368 && Truthy(_t368) ? _t368 : ((V)(9D)))) * 0.7))))), ";", ToStr(Call(f1_17, V.Undef, (GetC(o_341, "r1", ref _ic[91]) is var _t369 && Truthy(_t369) ? _t369 : ((V)(9D))))), "\" dur=\"", ToStr(d_347), "s\"", ToStr(Call(B_39, V.Undef, b_363)), " repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;", ToStr(op_346), ";", ToStr(Call(n4_20, V.Undef, ((V)((ToNum(op_346) * 0.55))))), ";0\" dur=\"", ToStr(d_347), "s\"", ToStr(Call(B_39, V.Undef, b_363)), " repeatCount=\"indefinite\"/></circle>")));
return default;
}, 1, "", true)), "join", ref _ic[92], ((V)("")))).S("</g>").End()));
return default;
}, 3, "smoke", false);
RD_8 = GetC(G("window"), "RenoDraw", ref _ic[93]);
X_9 = GetC(G("window"), "House3D", ref _ic[94]);
if (!(Truthy(((((RD_8 is var _t370 && !Truthy(_t370) ? _t370 : GetC(RD_8, "PLUS6", ref _ic[95])) is var _t371 && !Truthy(_t371) ? _t371 : GetC(RD_8, "H3", ref _ic[96])) is var _t372 && !Truthy(_t372) ? _t372 : X_9) is var _t373 && !Truthy(_t373) ? _t373 : GetC(X_9, "K", ref _ic[97]))))) {
Call(G("setTimeout"), V.Undef, boot_374.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS7", ref _ic[98]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic[99]);
{ V _t375 = K_10;
if (_t375.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t375));
{ V _t376 = Get(_t375, "solid");
solid_11 = _t376; }
{ V _t377 = Get(_t375, "box");
box_12 = _t377; }
{ V _t378 = Get(_t375, "cyl");
cyl_13 = _t378; }
{ V _t379 = Get(_t375, "ball");
ball_14 = _t379; }
{ V _t380 = Get(_t375, "arcW");
arcW_15 = _t380; }
{ V _t381 = Get(_t375, "prismZ");
prismZ_16 = _t381; }
{ V _t382 = Get(_t375, "f1");
f1_17 = _t382; } }
{ V _t383 = GetC(RD_8, "H3", ref _ic[100]);
if (_t383.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t383));
{ V _t384 = Get(_t383, "rep");
rep_18 = _t384; }
{ V _t385 = Get(_t383, "rng");
rng_19 = _t385; }
{ V _t386 = Get(_t383, "n4");
n4_20 = _t386; }
{ V _t387 = Get(_t383, "P2");
P2_21 = _t387; }
{ V _t388 = Get(_t383, "mtx");
mtx_22 = _t388; }
{ V _t389 = Get(_t383, "plane");
plane_23 = _t389; }
{ V _t390 = Get(_t383, "planeX");
planeX_24 = _t390; }
{ V _t391 = Get(_t383, "planeH");
planeH_25 = _t391; }
{ V _t392 = Get(_t383, "an");
an_26 = _t392; }
{ V _t393 = Get(_t383, "BLUR");
BLUR_27 = _t393; }
{ V _t394 = Get(_t383, "bbOf");
bbOf_28 = _t394; }
{ V _t395 = Get(_t383, "mt");
mt_29 = _t395; }
{ V _t396 = Get(_t383, "wd");
wd_30 = _t396; }
{ V _t397 = Get(_t383, "cer");
cer_31 = _t397; }
{ V _t398 = Get(_t383, "pt");
pt_32 = _t398; } }
N_33 = GetC(RD_8, "N", ref _ic[101]);
PI_34 = System.Math.PI;
GOLD_35 = ((V)("#e2b14a"));
CH_36 = ((V)("#d5dde2"));
MARB_37 = ((V)("#f3efe8"));
isPlay_38 = Fn((V _arrowThis406, int _argc399, V S_405, V _a402, V _a403, V _a404, V[] _rest400) => {
return InvokeC(NewRegExp(RX0, "play", ""), "test", ref _ic[103], (GetC(S_405, "st", ref _ic[102]) is var _t407 && Truthy(_t407) ? _t407 : ((V)(""))));
}, 1, "", true);
B_39 = Fn((V _arrowThis415, int _argc408, V b_414, V _a411, V _a412, V _a413, V[] _rest409) => {
return ((V)((Truthy(b_414) ? JsStrBuf.Begin().S(" begin=\"").V(Call(n4_20, V.Undef, b_414)).S("s\"").End() : "")));
}, 1, "", true);
kts_40 = Fn((V _arrowThis423, int _argc416, V n_422, V _a419, V _a420, V _a421, V[] _rest417) => {
return InvokeC(Call(rep_18, V.Undef, Add(n_422, ((V)(1D))), Fn((V _arrowThis431, int _argc424, V i_430, V _a427, V _a428, V _a429, V[] _rest425) => {
return Call(n4_20, V.Undef, ((V)((ToNum(i_430) / ToNum(n_422)))));
}, 1, "", true)), "join", ref _ic[104], ((V)(";")));
}, 1, "", true);
anV_41 = Fn((V _arrowThis442, int _argc432, V a_438, V vals_439, V d_440, V b_441, V[] _rest433) => {
return ((V)(string.Concat("<animate attributeName=\"", ToStr(a_438), "\" values=\"", ToStr(InvokeC(vals_439, "join", ref _ic[105], ((V)(";")))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, d_440)), "s\" calcMode=\"spline\" keyTimes=\"", ToStr(Call(kts_40, V.Undef, ((V)((ToNum(GetC(vals_439, "length", ref _ic[106])) - 1D))))), "\" keySplines=\"", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)((ToNum(GetC(vals_439, "length", ref _ic[107])) - 1D))), Fn((V _arrowThis449, int _argc443, V _a445, V _a446, V _a447, V _a448, V[] _rest444) => {
return ((V)("0.45 0 0.55 1"));
}, 0, "", true)), "join", ref _ic[108], ((V)(";")))), "\"", ToStr(Call(B_39, V.Undef, b_441)), " repeatCount=\"indefinite\"/>")));
}, 4, "", true);
atV_42 = Fn((V _arrowThis460, int _argc450, V type_456, V vals_457, V d_458, V b_459, V[] _rest451) => {
return ((V)(string.Concat("<animateTransform attributeName=\"transform\" type=\"", ToStr(type_456), "\" values=\"", ToStr(InvokeC(vals_457, "join", ref _ic[109], ((V)(";")))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, d_458)), "s\" calcMode=\"spline\" keyTimes=\"", ToStr(Call(kts_40, V.Undef, ((V)((ToNum(GetC(vals_457, "length", ref _ic[110])) - 1D))))), "\" keySplines=\"", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)((ToNum(GetC(vals_457, "length", ref _ic[111])) - 1D))), Fn((V _arrowThis467, int _argc461, V _a463, V _a464, V _a465, V _a466, V[] _rest462) => {
return ((V)("0.45 0 0.55 1"));
}, 0, "", true)), "join", ref _ic[112], ((V)(";")))), "\"", ToStr(Call(B_39, V.Undef, b_459)), " repeatCount=\"indefinite\"/>")));
}, 4, "", true);
once_43 = Fn((V _arrowThis479, int _argc468, V a_474, V vals_475, V kt_476, V d_477, V[] _rest469) => {
V b_478 = default;
b_478 = (_argc468 > 4 ? _rest469[0] : V.Undef);
return ((V)(string.Concat("<animate attributeName=\"", ToStr(a_474), "\" values=\"", ToStr(vals_475), "\" keyTimes=\"", ToStr(kt_476), "\" dur=\"", ToStr(d_477), "s\"", ToStr(Call(B_39, V.Undef, b_478)), " fill=\"freeze\"/>")));
}, 5, "", true);
onceT_44 = Fn((V _arrowThis491, int _argc480, V type_486, V vals_487, V kt_488, V d_489, V[] _rest481) => {
V b_490 = default;
b_490 = (_argc480 > 4 ? _rest481[0] : V.Undef);
return ((V)(string.Concat("<animateTransform attributeName=\"transform\" type=\"", ToStr(type_486), "\" values=\"", ToStr(vals_487), "\" keyTimes=\"", ToStr(kt_488), "\" dur=\"", ToStr(d_489), "s\"", ToStr(Call(B_39, V.Undef, b_490)), " fill=\"freeze\"/>")));
}, 5, "", true);
st_45 = Fn((V _arrowThis499, int _argc492, V s_498, V _a495, V _a496, V _a497, V[] _rest493) => {
return InvokeC(InvokeC(s_498, "map", ref _ic[113], Fn((V _arrowThis507, int _argc500, V q_506, V _a503, V _a504, V _a505, V[] _rest501) => {
return ((V)(string.Concat("<stop offset=\"", ToStr(GetIdx(q_506, 0D)), "\" stop-color=\"", ToStr(GetIdx(q_506, 1D)), "\"", (!GetIdx(q_506, 2D).IsNullish ? string.Concat(" stop-opacity=\"", ToStr(GetIdx(q_506, 2D)), "\"") : ""), "/>")));
}, 1, "", true)), "join", ref _ic[114], ((V)("")));
}, 1, "", true);
G_46 = Fn((V _arrowThis517, int _argc508, V id_514, V s_515, V a_516, V _a513, V[] _rest509) => {
return ((V)(string.Concat("<radialGradient id=\"", ToStr(id_514), "\" ", ToStr((a_516 is var _t518 && Truthy(_t518) ? _t518 : ((V)("cx=\"38%\" cy=\"34%\" r=\"70%\"")))), ">", ToStr(Call(st_45, V.Undef, s_515)), "</radialGradient>")));
}, 3, "", true);
L_47 = Fn((V _arrowThis528, int _argc519, V id_525, V s_526, V a_527, V _a524, V[] _rest520) => {
return ((V)(string.Concat("<linearGradient id=\"", ToStr(id_525), "\" ", ToStr((a_527 is var _t529 && Truthy(_t529) ? _t529 : ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"")))), ">", ToStr(Call(st_45, V.Undef, s_526)), "</linearGradient>")));
}, 3, "", true);
lerp_48 = Fn((V _arrowThis536, int _argc530, V a_167, V b_168, V t_169, V _a535, V[] _rest531) => {
return Add(a_167, ((V)(((ToNum(b_168) - ToNum(a_167)) * ToNum(t_169)))));
}, 3, "", true);
shade7_49 = Fn((V _arrowThis544, int _argc537, V c_543, V _a540, V _a541, V _a542, V[] _rest538) => {
return (Truthy(GetC(K_10, "shade", ref _ic[116])) ? InvokeC(K_10, "shade", ref _ic[115], c_543, ((V)(0.92))) : c_543);
}, 1, "", true);
lerpA_50 = Fn((V _arrowThis553, int _argc545, V arr_551, V t_552, V _a549, V _a550, V[] _rest546) => {
double f_554 = 0;
double i_555 = 0;
double u_556 = 0;
f_554 = (ToNum(t_552) * (ToNum(GetC(arr_551, "length", ref _ic[117])) - 1D));
i_555 = Min((ToNum(GetC(arr_551, "length", ref _ic[118])) - 2D), Max(0D, System.Math.Floor(f_554)));
u_556 = (f_554 - i_555);
return InvokeC(GetIdx(arr_551, i_555), "map", ref _ic[119], Fn((V _arrowThis565, int _argc557, V v_563, V j_564, V _a561, V _a562, V[] _rest558) => {
return Add(v_563, ((V)(((ToNum(GetK(GetIdx(arr_551, (i_555 + 1D)), j_564)) - ToNum(v_563)) * u_556))));
}, 2, "", true));
return default;
}, 2, "", true);
ellPts_51 = Fn((V _arrowThis579, int _argc566, V cx_572, V cz_573, V rx_574, V rz_575, V[] _rest567) => {
V full_580 = default;
V n_576 = default;
V a0_577 = default;
V a1_578 = default;
n_576 = (_argc566 > 4 ? _rest567[0] : V.Undef);
a0_577 = (_argc566 > 5 ? _rest567[1] : V.Undef);
a1_578 = (_argc566 > 6 ? _rest567[2] : V.Undef);
full_580 = (a1_578.IsNullish ? V.True : V.False);
a0_577 = (a0_577 is var _t581 && Truthy(_t581) ? _t581 : ((V)(0D)));
if (Truthy(full_580)) {
a1_578 = Add(a0_577, ((V)((2D * PI_34))));
}
return Call(rep_18, V.Undef, (Truthy(full_580) ? n_576 : Add(n_576, ((V)(1D)))), FnTup((V _arrowThis589, int _argc582, V i_588, V _a585, V _a586, V _a587, V[] _rest583) => {
V t_590 = default;
t_590 = Add(a0_577, ((V)((((ToNum(a1_578) - ToNum(a0_577)) * ToNum(i_588)) / ToNum(n_576)))));
return new Tup(Add(cx_572, ((V)((ToNum(rx_574) * FdLibm.Cos(ToNum(t_590)))))), Add(cz_573, ((V)((ToNum(rz_575) * FdLibm.Sin(ToNum(t_590)))))));
return default;
}, 1, "", true));
return default;
}, 7, "", true);
rrPts_52 = Fn((V _arrowThis602, int _argc591, V cx_597, V cz_598, V hx_599, V hz_600, V[] _rest592) => {
V o_603 = default;
V r_601 = default;
r_601 = (_argc591 > 4 ? _rest592[0] : V.Undef);
r_601 = ((V)(Min(ToNum(r_601), ToNum(hx_599), ToNum(hz_600))));
o_603 = Arr();
InvokeC(Arr(Arr(((V)(1D)), ((V)(1D)), ((V)(0D))), Arr(((V)((-1D))), ((V)(1D)), ((V)(0.5))), Arr(((V)((-1D))), ((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)((-1D))), ((V)(1.5)))), "forEach", ref _ic[121], Fn((V _arrowThis617, int _argc604, V _a606, V _a607, V _a608, V _a609, V[] _rest605) => {
V sx_612 = default;
V sz_614 = default;
V a0_616 = default;
{ V _t610 = ListOf(_a606);
{ V _t611 = GetIdx(_t610, 0D);
sx_612 = _t611; }
{ V _t613 = GetIdx(_t610, 1D);
sz_614 = _t613; }
{ V _t615 = GetIdx(_t610, 2D);
a0_616 = _t615; }
}
{
double i_618 = 0;
i_618 = 0D;
while (true) {
if (!((i_618 <= 5D))) break;
double a_620 = 0;
a_620 = (ToNum(Add(a0_616, ((V)((i_618 / 10D))))) * PI_34);
InvokeC(o_603, "push", ref _ic[120], Arr(Add(Add(cx_597, ((V)((ToNum(sx_612) * (ToNum(hx_599) - ToNum(r_601)))))), ((V)((ToNum(r_601) * FdLibm.Cos(a_620))))), Add(Add(cz_598, ((V)((ToNum(sz_614) * (ToNum(hz_600) - ToNum(r_601)))))), ((V)((ToNum(r_601) * FdLibm.Sin(a_620)))))));
i_618++;
}
}
return default;
}, 1, "", true));
return o_603;
return default;
}, 5, "", true);
shPts_53 = Fn((V _arrowThis628, int _argc621, V s_627, V _a624, V _a625, V _a626, V[] _rest622) => {
return (GetC(s_627, "pts", ref _ic[122]) is var _t633 && Truthy(_t633) ? _t633 : (Truthy(GetC(s_627, "hx", ref _ic[135])) ? Call(rrPts_52, V.Undef, (GetC(s_627, "cx", ref _ic[123]) is var _t629 && Truthy(_t629) ? _t629 : ((V)(0D))), (GetC(s_627, "cz", ref _ic[124]) is var _t630 && Truthy(_t630) ? _t630 : ((V)(0D))), GetC(s_627, "hx", ref _ic[125]), GetC(s_627, "hz", ref _ic[126]), (GetC(s_627, "r", ref _ic[128]).IsNullish ? ((V)(3D)) : GetC(s_627, "r", ref _ic[127]))) : Call(ellPts_51, V.Undef, (GetC(s_627, "cx", ref _ic[129]) is var _t631 && Truthy(_t631) ? _t631 : ((V)(0D))), (GetC(s_627, "cz", ref _ic[130]) is var _t632 && Truthy(_t632) ? _t632 : ((V)(0D))), GetC(s_627, "rx", ref _ic[131]), (GetC(s_627, "rz", ref _ic[134]).IsNullish ? GetC(s_627, "rx", ref _ic[132]) : GetC(s_627, "rz", ref _ic[133])), ((V)(60D)))));
}, 1, "", true);
lp_54 = Fn((V _arrowThis641, int _argc634, V pts_640, V _a637, V _a638, V _a639, V[] _rest635) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_640, "map", ref _ic[136], Fn((V _arrowThis649, int _argc642, V q_648, V _a645, V _a646, V _a647, V[] _rest643) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_17, V.Undef, GetIdx(q_648, 0D))).S(" ").V(Call(f1_17, V.Undef, GetIdx(q_648, 1D))).End()));
}, 1, "", true)), "join", ref _ic[137], ((V)("L")))).S("Z").End()));
}, 1, "", true);
sp_55 = Fn((V _arrowThis659, int _argc650, V p_656, V pts_657, V y_658, V _a655, V[] _rest651) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_657, "map", ref _ic[138], Fn((V _arrowThis667, int _argc660, V q_666, V _a663, V _a664, V _a665, V[] _rest661) => {
return Call(P2_21, V.Undef, Call(p_656, V.Undef, GetIdx(q_666, 0D), y_658, GetIdx(q_666, 1D)));
}, 1, "", true)), "join", ref _ic[139], ((V)("L")))).S("Z").End()));
}, 3, "", true);
quad_56 = Fn((V _arrowThis679, int _argc668, V p_674, V a_675, V b_676, V c_677, V[] _rest669) => {
V d_678 = default;
d_678 = (_argc668 > 4 ? _rest669[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_675, b_676, c_677, d_678), "map", ref _ic[140], Fn((V _arrowThis687, int _argc680, V q_686, V _a683, V _a684, V _a685, V[] _rest681) => {
return Call(P2_21, V.Undef, CallSpread(p_674, V.Undef, new ArrBuilder().Spread(q_686).V));
}, 1, "", true)), "join", ref _ic[141], ((V)("L")))).S("Z").End()));
}, 5, "", true);
planeT_57 = Fn((V _arrowThis700, int _argc688, V p_694, V cx_695, V cz_696, V R_697, V[] _rest689) => {
double s_701 = 0;
double c_702 = 0;
V o_703 = default;
V th_698 = default;
V y_699 = default;
th_698 = (_argc688 > 4 ? _rest689[0] : V.Undef);
y_699 = (_argc688 > 5 ? _rest689[1] : V.Undef);
s_701 = FdLibm.Sin(ToNum(th_698));
c_702 = FdLibm.Cos(ToNum(th_698));
o_703 = Arr(Add(cx_695, ((V)((ToNum(R_697) * s_701)))), y_699, Add(cz_696, ((V)((ToNum(R_697) * c_702)))));
return Call(mtx_22, V.Undef, CallSpread(p_694, V.Undef, new ArrBuilder().Spread(o_703).V), Call(p_694, V.Undef, Add(GetIdx(o_703, 0D), ((V)(c_702))), y_699, ((V)((ToNum(GetIdx(o_703, 2D)) - s_701)))), Call(p_694, V.Undef, GetIdx(o_703, 0D), ((V)((ToNum(y_699) - 1D))), GetIdx(o_703, 2D)));
return default;
}, 6, "", true);
facing_58 = Fn((V _arrowThis711, int _argc704, V th_710, V _a707, V _a708, V _a709, V[] _rest705) => {
return ((V)(FdLibm.Cos((ToNum(th_710) - (PI_34 / 6D)))));
}, 1, "", true);
aboveFront_59 = Fn((V _arrowThis723, int _argc712, V p_718, V r_719, V y_720, V cx_721, V[] _rest713) => {
V a_724 = default;
V cz_722 = default;
cz_722 = (_argc712 > 4 ? _rest713[0] : V.Undef);
a_724 = InvokeC(Call(ellPts_51, V.Undef, (cx_721 is var _t733 && Truthy(_t733) ? _t733 : ((V)(0D))), (cz_722 is var _t734 && Truthy(_t734) ? _t734 : ((V)(0D))), r_719, r_719, ((V)(24D)), ((V)(((-PI_34) / 6D))), ((V)(((5D * PI_34) / 6D)))), "map", ref _ic[142], Fn((V _arrowThis732, int _argc725, V q_731, V _a728, V _a729, V _a730, V[] _rest726) => {
return Call(p_718, V.Undef, GetIdx(q_731, 0D), y_720, GetIdx(q_731, 1D));
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(a_724, "map", ref _ic[143], P2_21), "join", ref _ic[144], ((V)("L")))).S(string.Concat("L", ToStr(Call(f1_17, V.Undef, GetIdx(GetIdx(a_724, (ToNum(GetC(a_724, "length", ref _ic[145])) - 1D)), 0D))), " -999L", ToStr(Call(f1_17, V.Undef, GetIdx(GetIdx(a_724, 0D), 0D))), " -999Z")).End()));
return default;
}, 5, "", true);
tube_60 = Fn((V _arrowThis747, int _argc735, V pts_741, V w_742, V k_743, V c_744, V[] _rest736) => {
V d_748 = default;
V hl_745 = default;
V ol_746 = default;
hl_745 = (_argc735 > 4 ? _rest736[0] : V.Undef);
ol_746 = (_argc735 > 5 ? _rest736[1] : V.Undef);
d_748 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_741, "map", ref _ic[146], P2_21), "join", ref _ic[147], ((V)("L")))).End()));
return ((V)(string.Concat("<path d=\"", ToStr(d_748), "\" fill=\"none\" stroke=\"", ToStr((ol_746 is var _t749 && Truthy(_t749) ? _t749 : ((V)("#141418")))), "\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(Add(w_742, ((V)(0.7)))) * ToNum(k_743)))))), "\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"", ToStr(d_748), "\" fill=\"none\" stroke=\"", ToStr(c_744), "\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(w_742) * ToNum(k_743)))))), "\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"", ToStr(d_748), "\" fill=\"none\" stroke=\"", ToStr((hl_745 is var _t750 && Truthy(_t750) ? _t750 : ((V)("#ffffff")))), "\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(w_742) * 0.3) * ToNum(k_743)))))), "\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.5\" transform=\"translate(", ToStr(Call(f1_17, V.Undef, ((V)((((-0.22) * ToNum(w_742)) * ToNum(k_743)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((((-0.22) * ToNum(w_742)) * ToNum(k_743)))))), ")\"/>")));
return default;
}, 6, "", true);
curve_61 = Fn((V _arrowThis761, int _argc751, V a_757, V b_758, V c_759, V n_760, V[] _rest752) => {
return Call(rep_18, V.Undef, Add(n_760, ((V)(1D))), Fn((V _arrowThis769, int _argc762, V i_768, V _a765, V _a766, V _a767, V[] _rest763) => {
double t_770 = 0;
double u_771 = 0;
t_770 = (ToNum(i_768) / ToNum(n_760));
u_771 = (1D - t_770);
return InvokeC(a_757, "map", ref _ic[148], Fn((V _arrowThis780, int _argc772, V v_778, V j_779, V _a776, V _a777, V[] _rest773) => {
return ((V)(((((u_771 * u_771) * ToNum(v_778)) + (((2D * u_771) * t_770) * ToNum(GetK(b_758, j_779)))) + ((t_770 * t_770) * ToNum(GetK(c_759, j_779))))));
}, 2, "", true));
return default;
}, 1, "", true));
}, 4, "", true);
UID_62 = 0D;
WP_63 = NewObj(7).Put("pool", Arr(((V)("#147aa6")), ((V)("#2ab0d6")), ((V)("#93e6f6")), ((V)("#ffffff")))).Put("kid", Arr(((V)("#2a9ed8")), ((V)("#4cc6ee")), ((V)("#aeeefb")), ((V)("#ffffff")))).Put("cedar", Arr(((V)("#0e5a72")), ((V)("#1f8ea8")), ((V)("#80d4e4")), ((V)("#eafcff")))).Put("koi", Arr(((V)("#153b37")), ((V)("#2a6a5d")), ((V)("#6aae98")), ((V)("#e6fff4")))).Put("marble", Arr(((V)("#2a8fb4")), ((V)("#57bfdc")), ((V)("#b8eef8")), ((V)("#ffffff")))).Put("lagoon", Arr(((V)("#0a6886")), ((V)("#1db2cd")), ((V)("#8af0f5")), ((V)("#ffffff")))).Put("night", Arr(((V)("#05101a")), ((V)("#0f2536")), ((V)("#294b62")), ((V)("#ffc890")))).V;
C1_64 = ((V)("M0 5.5C3 3.2 6.5 8.4 11 5.2S18.5 2.8 22 5.5M0 16.5C4 13.6 7.4 19.8 12.2 16.8S19 14.4 22 16.5M5.5 0C3.4 3.6 8.2 6.8 5.4 11.4S3 18.6 5.5 22M16.5 0C14 4.4 19.6 7.2 16.8 12S14.6 19 16.5 22"));
C2_65 = ((V)("M0 9C6 5 11 14 17 9S26 6 31 9M0 24C5 20 12 28 18 23S27 21 31 24M9 0C5 6 14 11 9 17S6 26 9 31M24 0C20 5 28 12 23 18S21 27 24 31"));
ripple_66 = Fn((V _arrowThis794, int _argc781, V x_787, V z_788, V R1_789, V d_790, V[] _rest782) => {
V b_791 = default;
V col_792 = default;
V w_793 = default;
b_791 = (_argc781 > 4 ? _rest782[0] : V.Undef);
col_792 = (_argc781 > 5 ? _rest782[1] : V.Undef);
w_793 = (_argc781 > 6 ? _rest782[2] : V.Undef);
return InvokeC(Call(rep_18, V.Undef, ((V)(2D)), Fn((V _arrowThis802, int _argc795, V j_801, V _a798, V _a799, V _a800, V[] _rest796) => {
double bb_803 = 0;
bb_803 = (ToNum(b_791) - ((ToNum(j_801) * ToNum(d_790)) / 2D));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_17, V.Undef, x_787)), "\" cy=\"", ToStr(Call(f1_17, V.Undef, z_788)), "\" r=\"0.4\" fill=\"none\" stroke=\"", ToStr((col_792 is var _t804 && Truthy(_t804) ? _t804 : ((V)("#ffffff")))), "\" stroke-width=\"", ToStr((w_793 is var _t805 && Truthy(_t805) ? _t805 : ((V)(0.7)))), "\"><animate attributeName=\"r\" values=\"0.4;", ToStr(Call(f1_17, V.Undef, R1_789)), "\" dur=\"", ToStr(Call(n4_20, V.Undef, d_790)), "s\"", ToStr(Call(B_39, V.Undef, ((V)(bb_803)))), " repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.85;0\" dur=\"", ToStr(Call(n4_20, V.Undef, d_790)), "s\"", ToStr(Call(B_39, V.Undef, ((V)(bb_803)))), " repeatCount=\"indefinite\"/></circle>")));
return default;
}, 1, "", true)), "join", ref _ic[149], ((V)("")));
}, 7, "", true);
STAR4_67 = ((V)("M0 -1.7L0.35 -0.35L1.7 0L0.35 0.35L0 1.7L-0.35 0.35L-1.7 0L-0.35 -0.35Z"));
WDEF_69 = Add(Call(L_47, V.Undef, ((V)("w7fall")), Arr(Arr(((V)(0D)), ((V)("#f2fdff")), ((V)(0.95))), Arr(((V)(0.5)), ((V)("#bdeef8")), ((V)(0.7))), Arr(((V)(1D)), ((V)("#8fd8ec")), ((V)(0.55))))), Call(BLUR_27, V.Undef, ((V)("w7m")), ((V)(2.4))));
stream_71 = Fn((V _arrowThis820, int _argc806, V p_812, V k_813, V a_814, V c_815, V[] _rest807) => {
V A_821 = default;
V Cc_822 = default;
V Bb_823 = default;
double len_824 = 0;
V dd_825 = default;
V b_816 = default;
V w_817 = default;
V d_818 = default;
V bg_819 = default;
b_816 = (_argc806 > 4 ? _rest807[0] : V.Undef);
w_817 = (_argc806 > 5 ? _rest807[1] : V.Undef);
d_818 = (_argc806 > 6 ? _rest807[2] : V.Undef);
bg_819 = (_argc806 > 7 ? _rest807[3] : V.Undef);
A_821 = CallSpread(p_812, V.Undef, new ArrBuilder().Spread(a_814).V);
Cc_822 = CallSpread(p_812, V.Undef, new ArrBuilder().Spread(c_815).V);
Bb_823 = CallSpread(p_812, V.Undef, new ArrBuilder().Spread(b_816).V);
len_824 = ((Hypot((ToNum(GetIdx(Bb_823, 0D)) - ToNum(GetIdx(A_821, 0D))), (ToNum(GetIdx(Bb_823, 1D)) - ToNum(GetIdx(A_821, 1D)))) + (Hypot((ToNum(GetIdx(Cc_822, 0D)) - ToNum(GetIdx(A_821, 0D))), (ToNum(GetIdx(Cc_822, 1D)) - ToNum(GetIdx(A_821, 1D)))) * 0.3)) + 1D);
dd_825 = ((V)(string.Concat("M", ToStr(Call(P2_21, V.Undef, A_821)), "Q", ToStr(Call(P2_21, V.Undef, Cc_822)), " ", ToStr(Call(P2_21, V.Undef, Bb_823)))));
return ((V)(string.Concat("<path d=\"", ToStr(dd_825), "\" fill=\"none\" stroke=\"#bfeefa\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(w_817) * ToNum(k_813)))))), "\" stroke-linecap=\"round\" opacity=\"0.6\"/><path d=\"", ToStr(dd_825), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(w_817) * 0.55) * ToNum(k_813)))))), "\" stroke-linecap=\"round\" stroke-dasharray=\"", ToStr(Call(f1_17, V.Undef, ((V)((len_824 * 0.16))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((len_824 * 0.1))))), "\">", ToStr(Call(an_26, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_17, V.Undef, ((V)((len_824 * 0.52))))).End())), Call(n4_20, V.Undef, (d_818 is var _t826 && Truthy(_t826) ? _t826 : ((V)(0.6)))), (bg_819 is var _t827 && Truthy(_t827) ? _t827 : ((V)(0D))))), "</path>")));
return default;
}, 8, "", true);
FDEF_72 = Add(Add(Add(Add(Add(Call(L_47, V.Undef, ((V)("f7o")), Arr(Arr(((V)(0D)), ((V)("#b8241a")), ((V)(0D))), Arr(((V)(0.2)), ((V)("#d8361a")), ((V)(0.9))), Arr(((V)(0.62)), ((V)("#ff6a1c"))), Arr(((V)(1D)), ((V)("#ffa22e"))))), Call(L_47, V.Undef, ((V)("f7m")), Arr(Arr(((V)(0D)), ((V)("#ff7a1c")), ((V)(0.15))), Arr(((V)(0.38)), ((V)("#ffa42a"))), Arr(((V)(1D)), ((V)("#ffe066")))))), Call(L_47, V.Undef, ((V)("f7c")), Arr(Arr(((V)(0D)), ((V)("#fff3b8")), ((V)(0.2))), Arr(((V)(0.5)), ((V)("#fff8d8"))), Arr(((V)(1D)), ((V)("#ffffff")))))), Call(G_46, V.Undef, ((V)("f7g")), Arr(Arr(((V)(0D)), ((V)("#ffb347")), ((V)(0.75))), Arr(((V)(0.5)), ((V)("#ff7a22")), ((V)(0.24))), Arr(((V)(1D)), ((V)("#ff5a1a")), ((V)(0D)))), ((V)("cx=\"50%\" cy=\"50%\" r=\"50%\"")))), Call(BLUR_27, V.Undef, ((V)("f7s")), ((V)(2.4)))), Call(BLUR_27, V.Undef, ((V)("f7b")), ((V)(1.2))));
FLP_73 = Fn((V _arrowThis837, int _argc828, V s_834, V h_835, V w_836, V _a833, V[] _rest829) => {
return ((V)(string.Concat("M", ToStr(Call(f1_17, V.Undef, ((V)((-ToNum(w_836)))))), " 0C", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(w_836)) * 1.15))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(h_835)) * 0.32))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((((-ToNum(w_836)) * 0.2) + (ToNum(s_834) * 0.4)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(h_835)) * 0.58))))), " ", ToStr(Call(f1_17, V.Undef, s_834)), " ", ToStr(Call(f1_17, V.Undef, ((V)((-ToNum(h_835)))))), "C", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(w_836) * 0.3) + (ToNum(s_834) * 0.45)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(h_835)) * 0.6))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(w_836) * 1.15))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(h_835)) * 0.3))))), " ", ToStr(Call(f1_17, V.Undef, w_836)), " 0Q0 ", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(w_836) * 0.9))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((-ToNum(w_836)))))), " 0Z")));
}, 3, "", true);
embers_75 = Fn((V _arrowThis848, int _argc838, V R_844, V n_845, V sp_846, V h_847, V[] _rest839) => {
return InvokeC(Call(rep_18, V.Undef, n_845, Fn((V _arrowThis855, int _argc849, V _a851, V _a852, V _a853, V _a854, V[] _rest850) => {
double x_856 = 0;
double d_857 = 0;
double b_858 = 0;
double dx_859 = 0;
x_856 = (((ToNum(Call(R_844, V.Undef)) - 0.5) * ToNum(sp_846)) * 1.6);
d_857 = (1.5 + (ToNum(Call(R_844, V.Undef)) * 1.5));
b_858 = ((-ToNum(Call(R_844, V.Undef))) * d_857);
dx_859 = ((ToNum(Call(R_844, V.Undef)) - 0.5) * 12D);
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.45 + (ToNum(Call(R_844, V.Undef)) * 0.45)))))), "\" fill=\"#ffd66b\"><animate attributeName=\"cx\" values=\"", ToStr(Call(f1_17, V.Undef, ((V)(x_856)))), ";", ToStr(Call(f1_17, V.Undef, ((V)((x_856 + (dx_859 * 0.5)))))), ";", ToStr(Call(f1_17, V.Undef, ((V)((x_856 + dx_859))))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_857)))), "s\"", ToStr(Call(B_39, V.Undef, ((V)(b_858)))), " repeatCount=\"indefinite\"/><animate attributeName=\"cy\" values=\"", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(h_847)) * 0.5))))), ";", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(h_847)) * 2.4))))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_857)))), "s\"", ToStr(Call(B_39, V.Undef, ((V)(b_858)))), " repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;1;0.8;0\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_857)))), "s\"", ToStr(Call(B_39, V.Undef, ((V)(b_858)))), " repeatCount=\"indefinite\"/></circle>")));
return default;
}, 0, "", true)), "join", ref _ic[150], ((V)("")));
}, 4, "", true);
glowE_78 = Fn((V _arrowThis875, int _argc860, V p_866, V x_867, V y_868, V z_869, V[] _rest861) => {
Tup q_876 = default;
Tup q2_877 = default;
Tup q3_878 = default;
V rx_870 = default;
V rz_871 = default;
V col_872 = default;
V op_873 = default;
V fl_874 = default;
rx_870 = (_argc860 > 4 ? _rest861[0] : V.Undef);
rz_871 = (_argc860 > 5 ? _rest861[1] : V.Undef);
col_872 = (_argc860 > 6 ? _rest861[2] : V.Undef);
op_873 = (_argc860 > 7 ? _rest861[3] : V.Undef);
fl_874 = (_argc860 > 8 ? _rest861[4] : V.Undef);
q_876 = CallT(p_866, V.Undef, x_867, y_868, z_869);
q2_877 = CallT(p_866, V.Undef, Add(x_867, rx_870), y_868, z_869);
q3_878 = CallT(p_866, V.Undef, x_867, y_868, Add(z_869, rz_871));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, q_876.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, q_876.Get(1))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((Hypot((ToNum(q2_877.Get(0)) - ToNum(q_876.Get(0))), (ToNum(q2_877.Get(1)) - ToNum(q_876.Get(1)))) * 1.2))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)(((System.Math.Abs((ToNum(q3_878.Get(1)) - ToNum(q_876.Get(1)))) * 1.3) + 2D))))), "\" fill=\"", ToStr(col_872), "\" opacity=\"", ToStr(op_873), "\" filter=\"url(#f7s)\">", ToStr((Truthy(fl_874) ? Call(an_26, V.Undef, ((V)("opacity")), ((V)(string.Concat(ToStr(op_873), ";", ToStr(Call(n4_20, V.Undef, ((V)((ToNum(op_873) * 0.6))))), ";", ToStr(op_873), ";", ToStr(Call(n4_20, V.Undef, ((V)((ToNum(op_873) * 0.75))))), ";", ToStr(op_873)))), ((V)(1.6))) : ((V)("")))), "</ellipse>")));
return default;
}, 9, "", true);
DUCK_79 = ((V)(string.Concat("<ellipse cx=\"0\" cy=\"0.8\" rx=\"7\" ry=\"2.1\" fill=\"#ffffff\" opacity=\"0.35\"/><path d=\"M-5.6 -1.6Q-6.4 -4.6 -3.4 -4.4Q0 -3.6 3.6 -4.2Q6 -4.4 5.6 -1.4Q5 0.8 0 0.9Q-5 0.8 -5.6 -1.6Z\" fill=\"#ffd23a\" stroke=\"#c98a10\" stroke-width=\"0.3\"/><path d=\"M-4 -3.6Q-1 -1.8 3 -3\" stroke=\"#e8a81a\" stroke-width=\"0.5\" fill=\"none\"/>", "<path d=\"M-6 -2.6Q-7.8 -4.2 -7 -5.2Q-5.6 -4.4 -5 -3Z\" fill=\"#ffd23a\"/><circle cx=\"2.6\" cy=\"-6.8\" r=\"3\" fill=\"#ffd23a\" stroke=\"#c98a10\" stroke-width=\"0.3\"/><path d=\"M5.2 -7.3Q7.8 -7 7.5 -6Q6.8 -5.3 5.2 -5.8Z\" fill=\"#ff7a1a\"/><circle cx=\"3.5\" cy=\"-7.6\" r=\"0.55\" fill=\"#1d1e22\"/><ellipse cx=\"1.5\" cy=\"-8.2\" rx=\"1.1\" ry=\"0.7\" fill=\"#ffffff\" opacity=\"0.65\"/>")));
BBALL_80 = Fn((V _arrowThis886, int _argc879, V r_885, V _a882, V _a883, V _a884, V[] _rest880) => {
return ((V)(string.Concat("<ellipse cx=\"0\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_885) * 0.85))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_885) * 1.15))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_885) * 0.3))))), "\" fill=\"#ffffff\" opacity=\"0.3\"/><circle r=\"", ToStr(r_885), "\" fill=\"#fbfbf6\"/><g clip-path=\"url(#k7bb)\">", ToStr(InvokeC(InvokeC(Arr(Arr(((V)("#e8343c")), ((V)(0D))), Arr(((V)("#2a86e6")), ((V)(60D))), Arr(((V)("#ffd23a")), ((V)(120D)))), "map", ref _ic[151], Fn((V _arrowThis898, int _argc887, V _a889, V _a890, V _a891, V _a892, V[] _rest888) => {
V c_895 = default;
V a_897 = default;
{ V _t893 = ListOf(_a889);
{ V _t894 = GetIdx(_t893, 0D);
c_895 = _t894; }
{ V _t896 = GetIdx(_t893, 1D);
a_897 = _t896; }
}
return ((V)(string.Concat("<ellipse rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_885) * 0.36))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_885) * 1.1))))), "\" fill=\"", ToStr(c_895), "\" transform=\"rotate(", ToStr(a_897), ")\"/>")));
}, 1, "", true)), "join", ref _ic[152], ((V)("")))), "</g><circle r=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_885) * 0.22))))), "\" fill=\"#fbfbf6\"/><circle r=\"", ToStr(r_885), "\" fill=\"url(#k7bs)\"/><ellipse cx=\"", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(r_885)) * 0.35))))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)(((-ToNum(r_885)) * 0.4))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_885) * 0.3))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_885) * 0.18))))), "\" fill=\"#ffffff\" opacity=\"0.8\"/>")));
}, 1, "", true);
BBDEF_81 = Fn((V _arrowThis906, int _argc899, V r_905, V _a902, V _a903, V _a904, V[] _rest900) => {
return ((V)(JsStrBuf.Begin().S(string.Concat("<clipPath id=\"k7bb\"><circle r=\"", ToStr(r_905), "\"/></clipPath>")).V(Call(G_46, V.Undef, ((V)("k7bs")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.6)), ((V)("#000000")), ((V)(0D))), Arr(((V)(1D)), ((V)("#000000")), ((V)(0.3)))), ((V)("cx=\"40%\" cy=\"38%\" r=\"65%\"")))).End()));
}, 1, "", true);
Set(N_33, "kiddie", Fn((V _arrowThis914, int _argc907, V S_913, V _a910, V _a911, V _a912, V[] _rest908) => {
double R0_915 = 0;
double RI_916 = 0;
double TY_917 = 0;
double WY_918 = 0;
V BL_919 = default;
V WT_920 = default;
V D_921 = default;
V prof_922 = default;
R0_915 = 52D;
RI_916 = 40D;
TY_917 = 30D;
WY_918 = 21D;
BL_919 = ((V)("#2a86e6"));
WT_920 = ((V)("#f6f9fc"));
D_921 = NewObj(4).Put("w", ((V)(112D))).Put("d", ((V)(112D))).Put("round", ((V)(1D))).Put("seats", Arr(NewObj(3).Put("x", ((V)((-16D)))).Put("z", ((V)(6D))).Put("h", ((V)(WY_918))).V, NewObj(3).Put("x", ((V)(16D))).Put("z", ((V)((-6D)))).Put("h", ((V)(WY_918))).V)).V;
prof_922 = Fn((V _arrowThis930, int _argc923, V top_929, V _a926, V _a927, V _a928, V[] _rest924) => {
return (Truthy(top_929) ? Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.955))), Arr(((V)(2.5)), ((V)(0D)), ((V)(0.99))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))), Arr(((V)(7.4)), ((V)(0D)), ((V)(0.985))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.95))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.9)))) : Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.955))), Arr(((V)(2.5)), ((V)(0D)), ((V)(0.99))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))), Arr(((V)(7.5)), ((V)(0D)), ((V)(0.99))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.955)))));
}, 1, "", true);
Set(D_921, "build", Fn((V _arrowThis938, int _argc931, V P_937, V _a934, V _a935, V _a936, V[] _rest932) => {
return InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[153], Fn((V _arrowThis946, int _argc939, V i_945, V _a942, V _a943, V _a944, V[] _rest940) => {
return Call(cyl_13, V.Undef, ((V)(0D)), ((V)((ToNum(i_945) * 10D))), ((V)(0D)), ((V)(R0_915)), ((V)(10D)), (SEqN(i_945, 1D) ? WT_920 : BL_919), NewObj(3).Put("n", ((V)(48D))).Put("rg", Call(prof_922, V.Undef, (SEqN(i_945, 2D) ? V.True : V.False))).Put("shine", ((V)(1D))).V);
}, 1, "", true));
}, 1, "", true));
Set(D_921, "fx", Fn((V _arrowThis954, int _argc947, V c_953, V _a950, V _a951, V _a952, V[] _rest948) => {
V p_955 = default;
V k_956 = default;
JsStrBuf f_957 = null;
V defs_958 = default;
V FISH_959 = default;
V STAR_960 = default;
V cr_961 = default;
V fl_962 = default;
V W_963 = default;
p_955 = GetC(c_953, "p", ref _ic[154]);
k_956 = GetC(c_953, "k", ref _ic[155]);
f_957 = new JsStrBuf("");
defs_958 = Add(WDEF_69, Call(BBDEF_81, V.Undef, ((V)(5.2))));
FISH_959 = ((V)("<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/><circle cx=\"-6\" cy=\"-2.4\" r=\"0.8\" fill=\"none\" stroke=\"#5ab4f0\" stroke-width=\"0.35\"/><circle cx=\"-7.4\" cy=\"-4\" r=\"0.5\" fill=\"none\" stroke=\"#5ab4f0\" stroke-width=\"0.3\"/>"));
STAR_960 = ((V)("<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>"));
Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis971, int _argc964, V i_970, V _a967, V _a968, V _a969, V[] _rest965) => {
double th_972 = 0;
th_972 = ((-1.25) + (ToNum(i_970) * 0.42));
if (LtN(Call(facing_58, V.Undef, ((V)(th_972))), 0.18)) {
return default;
}
f_957.S(string.Concat("<g transform=\"", ToStr(Call(planeT_57, V.Undef, p_955, ((V)(0D)), ((V)(0D)), ((V)((R0_915 + 0.15))), ((V)(th_972)), ((V)(15D)))), "\">", ToStr((NumTruthy((ToNum(i_970) % 2D)) ? STAR_960 : FISH_959)), "</g>"));
return default;
}, 1, "", true));
cr_961 = ((V)(string.Concat("<radialGradient id=\"k7cr\" gradientUnits=\"userSpaceOnUse\" cx=\"0\" cy=\"0\" r=\"47\">", ToStr(Call(st_45, V.Undef, Arr(Arr(((V)(0D)), ((V)("#1a5fb0"))), Arr(((V)(0.851)), ((V)("#1a5fb0"))), Arr(((V)(0.9)), ((V)("#9ad6ff"))), Arr(((V)(0.955)), ((V)("#3f9af0"))), Arr(((V)(1D)), BL_919)))), "</radialGradient>")));
defs_958 = Add(defs_958, Add(cr_961, Call(L_47, V.Undef, ((V)("k7in")), Arr(Arr(((V)(0D)), ((V)("#1b5fae"))), Arr(((V)(1D)), ((V)("#4aa2f2")))))));
f_957.S(string.Concat("<g transform=\"", ToStr(Call(planeH_25, V.Undef, p_955, ((V)(TY_917)))), "\"><path d=\"", ToStr(Call(lp_54, V.Undef, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(46.9)), ((V)(46.9)), ((V)(60D))))), ToStr(Call(lp_54, V.Undef, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(RI_916)), ((V)(RI_916)), ((V)(60D))))), "\" fill=\"url(#k7cr)\" fill-rule=\"evenodd\"/><ellipse cx=\"", ToStr(Call(f1_17, V.Undef, ((V)((46D * FdLibm.Cos((-0.5))))))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)(((46D * FdLibm.Sin((-0.5))) + 0D))))), "\" rx=\"1.6\" ry=\"1.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.3\"/></g>"));
f_957.S(string.Concat("<path d=\"", ToStr(Call(sp_55, V.Undef, p_955, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(RI_916)), ((V)(RI_916)), ((V)(60D))), ((V)(TY_917)))), "\" fill=\"url(#k7in)\"/>"));
fl_962 = ((V)(JsStrBuf.Begin().S(string.Concat("<circle r=\"", NumStr(RI_916), "\" fill=\"#8fdcf6\" opacity=\"0.55\"/>")).V(InvokeC(InvokeC(Arr(Arr(((V)((-14D))), ((V)((-10D))), ((V)(1D))), Arr(((V)(12D)), ((V)(12D)), ((V)(0D))), Arr(((V)((-6D))), ((V)(18D)), ((V)(1D))), Arr(((V)(18D)), ((V)((-14D))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))), "map", ref _ic[156], Fn((V _arrowThis987, int _argc973, V _a975, V i_979, V _a977, V _a978, V[] _rest974) => {
V x_982 = default;
V z_984 = default;
V t_986 = default;
{ V _t980 = ListOf(_a975);
{ V _t981 = GetIdx(_t980, 0D);
x_982 = _t981; }
{ V _t983 = GetIdx(_t980, 1D);
z_984 = _t983; }
{ V _t985 = GetIdx(_t980, 2D);
t_986 = _t985; }
}
return ((V)(string.Concat("<g transform=\"translate(", ToStr(x_982), " ", ToStr(z_984), ") rotate(", NumStr((ToNum(i_979) * 47D)), ") scale(1.3)\" opacity=\"0.5\">", (Truthy(t_986) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/>"), "</g>")));
}, 2, "", true)), "join", ref _ic[157], ((V)("")))).End()));
W_963 = Call(water_68, V.Undef, p_955, NewObj(8).Put("sh", NewObj(1).Put("rx", ((V)((RI_916 + 0.5)))).V).Put("y", ((V)(WY_918))).Put("rim", NewObj(2).Put("y", ((V)(TY_917))).Put("sh", NewObj(1).Put("rx", ((V)(RI_916))).V).V).Put("pal", GetC(WP_63, "kid", ref _ic[158])).Put("cs", ((V)(0.8))).Put("floor", fl_962).Put("rip", Arr(Arr(((V)((-14D))), ((V)(8D)), ((V)(9D)), ((V)(2.6)), ((V)(0D))), Arr(((V)(10D)), ((V)((-10D))), ((V)(8D)), ((V)(3.1)), ((V)((-1.2)))), Arr(((V)(4D)), ((V)(14D)), ((V)(7D)), ((V)(2.2)), ((V)((-0.6)))))).Put("gl", ((V)(7D))).V);
defs_958 = Add(defs_958, GetC(W_963, "defs", ref _ic[159]));
f_957.V(GetC(W_963, "svg", ref _ic[160]));
{
V path_988 = default;
V bq_989 = default;
path_988 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(ellPts_51, V.Undef, ((V)(4D)), ((V)((-4D))), ((V)(17D)), ((V)(12D)), ((V)(24D))), "map", ref _ic[161], Fn((V _arrowThis997, int _argc990, V q_996, V _a993, V _a994, V _a995, V[] _rest991) => {
return Call(P2_21, V.Undef, Call(p_955, V.Undef, GetIdx(q_996, 0D), ((V)(WY_918)), GetIdx(q_996, 1D)));
}, 1, "", true)), "join", ref _ic[162], ((V)("L")))).S("Z").End()));
f_957.S(string.Concat("<g><animateMotion dur=\"18s\" repeatCount=\"indefinite\" path=\"", ToStr(path_988), "\"/><g transform=\"scale(", ToStr(Call(n4_20, V.Undef, ((V)((ToNum(k_956) * 0.95))))), ")\"><g>", ToStr(Call(atV_42, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)("0 -0.8")), ((V)("0 0"))), ((V)(1.6)))), "<g>", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-5")), ((V)("5")), ((V)("-5"))), ((V)(2.2)))), ToStr(DUCK_79), "</g></g></g></g>"));
bq_989 = Call(p_955, V.Undef, ((V)((-20D))), ((V)(WY_918)), ((V)(12D)));
f_957.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, bq_989)), ") scale(", ToStr(Call(n4_20, V.Undef, k_956)), ")\"><g>", ToStr(Call(atV_42, V.Undef, ((V)("translate")), Arr(((V)("0 -5")), ((V)("0 -5.9")), ((V)("0 -5"))), ((V)(1.9)), ((V)((-0.7))))), "<g>", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-14")), ((V)("14")), ((V)("-14"))), ((V)(5D)))), ToStr(Call(BBALL_80, V.Undef, ((V)(5.2)))), "</g></g></g>"));
}
return NewObj(3).Put("defs", defs_958).Put("front", ((V)(f_957.Str))).Put("bb", Call(bbOf_28, V.Undef, Arr(Call(p_955, V.Undef, ((V)((-R0_915))), ((V)(0D)), ((V)((-R0_915)))), Call(p_955, V.Undef, ((V)(R0_915)), ((V)(0D)), ((V)(R0_915))), Call(p_955, V.Undef, ((V)((-R0_915))), ((V)(34D)), ((V)(R0_915))), Call(p_955, V.Undef, ((V)(R0_915)), ((V)(34D)), ((V)((-R0_915)))), Call(p_955, V.Undef, ((V)(R0_915)), ((V)(0D)), ((V)((-R0_915)))), Call(p_955, V.Undef, ((V)((-R0_915))), ((V)(0D)), ((V)(R0_915)))), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_921;
return default;
}, 1, "", true));
Set(N_33, "plunge", Fn((V _arrowThis1005, int _argc998, V S_1004, V _a1001, V _a1002, V _a1003, V[] _rest999) => {
double RO_1006 = 0;
double RI_1007 = 0;
double H_1008 = 0;
double CAP_1009 = 0;
double WY_1010 = 0;
double TH_1011 = 0;
double sT_1012 = 0;
double cT_1013 = 0;
V CED_1014 = default;
V CED2_1015 = default;
V D_1016 = default;
V at_1017 = default;
RO_1006 = 58D;
RI_1007 = 51D;
H_1008 = 40D;
CAP_1009 = 43D;
WY_1010 = 35D;
TH_1011 = ((72D * PI_34) / 180D);
sT_1012 = FdLibm.Sin(TH_1011);
cT_1013 = FdLibm.Cos(TH_1011);
CED_1014 = ((V)("#b9733e"));
CED2_1015 = ((V)("#cf8f55"));
D_1016 = NewObj(4).Put("w", ((V)(150D))).Put("d", ((V)(150D))).Put("round", ((V)(1D))).Put("seats", Arr(NewObj(3).Put("x", ((V)((-18D)))).Put("z", ((V)(4D))).Put("h", ((V)(WY_1010))).V, NewObj(3).Put("x", ((V)(14D))).Put("z", ((V)((-10D)))).Put("h", ((V)(WY_1010))).V, NewObj(3).Put("x", ((V)(2D))).Put("z", ((V)(16D))).Put("h", ((V)(WY_1010))).V)).V;
Set(D_1016, "build", Fn((V _arrowThis1025, int _argc1018, V P_1024, V _a1021, V _a1022, V _a1023, V[] _rest1019) => {
V o_1026 = default;
o_1026 = Arr(Call(arcW_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(RO_1006)), ((V)(RO_1006)), ((V)((RO_1006 - RI_1007))), ((V)(H_1008)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), CED_1014, Call(wd_30, V.Undef, NewObj(1).Put("n", ((V)(56D))).V)), Call(arcW_15, V.Undef, ((V)(0D)), ((V)(H_1008)), ((V)(0D)), ((V)((RO_1006 + 1.6))), ((V)((RO_1006 + 1.6))), ((V)(((RO_1006 - RI_1007) + 3.2))), ((V)(3D)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), CED2_1015, Call(wd_30, V.Undef, NewObj(1).Put("n", ((V)(56D))).V)));
InvokeC(Arr(((V)(6D)), ((V)(30D))), "forEach", ref _ic[164], Fn((V _arrowThis1034, int _argc1027, V y_1033, V _a1030, V _a1031, V _a1032, V[] _rest1028) => {
return InvokeC(o_1026, "push", ref _ic[163], Call(arcW_15, V.Undef, ((V)(0D)), y_1033, ((V)(0D)), ((V)((RO_1006 + 0.9))), ((V)((RO_1006 + 0.9))), ((V)(1.3)), ((V)(2.6)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), ((V)("#2a2c31")), Call(mt_29, V.Undef, NewObj(2).Put("n", ((V)(56D))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
return o_1026;
return default;
}, 1, "", true));
at_1017 = FnTup((V _arrowThis1044, int _argc1035, V r_1041, V t_1042, V y_1043, V _a1040, V[] _rest1036) => {
return new Tup(((V)(((sT_1012 * ToNum(r_1041)) + (cT_1013 * ToNum(t_1042))))), y_1043, ((V)(((cT_1013 * ToNum(r_1041)) - (sT_1012 * ToNum(t_1042))))));
}, 3, "", true);
Set(D_1016, "layers", Arr(NewObj(2).Put("build", FnTup((V _arrowThis1052, int _argc1045, V P_1051, V _a1048, V _a1049, V _a1050, V[] _rest1046) => {
return new Tup(Call(box_12, V.Undef, ((V)((sT_1012 * 76D))), ((V)(0D)), ((V)((cT_1013 * 76D))), ((V)(34D)), ((V)(14D)), ((V)(11D)), CED2_1015, Call(wd_30, V.Undef, NewObj(2).Put("r", ((V)(1.2))).Put("yaw", ((V)((-TH_1011)))).V)), Call(box_12, V.Undef, ((V)((sT_1012 * 66D))), ((V)(0D)), ((V)((cT_1013 * 66D))), ((V)(34D)), ((V)(28D)), ((V)(10D)), CED_1014, Call(wd_30, V.Undef, NewObj(2).Put("r", ((V)(1.2))).Put("yaw", ((V)((-TH_1011)))).V)));
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis1061, int _argc1053, V p_1059, V s_1060, V _a1057, V _a1058, V[] _rest1054) => {
JsStrBuf ln_1062 = null;
ln_1062 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(64D)), Fn((V _arrowThis1070, int _argc1063, V i_1069, V _a1066, V _a1067, V _a1068, V[] _rest1064) => {
double th_1071 = 0;
V a_1072 = default;
V b_1073 = default;
th_1071 = (((ToNum(i_1069) / 64D) * 2D) * PI_34);
if (LtN(Call(facing_58, V.Undef, ((V)(th_1071))), 0.04)) {
return default;
}
a_1072 = Call(p_1059, V.Undef, ((V)((RO_1006 * FdLibm.Sin(th_1071)))), ((V)(0.6)), ((V)((RO_1006 * FdLibm.Cos(th_1071)))));
b_1073 = Call(p_1059, V.Undef, ((V)((RO_1006 * FdLibm.Sin(th_1071)))), ((V)((H_1008 - 0.4))), ((V)((RO_1006 * FdLibm.Cos(th_1071)))));
ln_1062.S(string.Concat("<path d=\"M", ToStr(Call(P2_21, V.Undef, a_1072)), "L", ToStr(Call(P2_21, V.Undef, b_1073)), "\" stroke=\"#6e3f1e\" stroke-width=\"0.55\" opacity=\"", ToStr(Call(n4_20, V.Undef, ((V)((0.35 + (0.4 * ToNum(Call(facing_58, V.Undef, ((V)(th_1071)))))))))), "\"/>"));
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S(ln_1062.Str).V(s_1060).End()));
return default;
}, 2, "wrap", true)).V));
Set(D_1016, "fx", Fn((V _arrowThis1081, int _argc1074, V c_1080, V _a1077, V _a1078, V _a1079, V[] _rest1075) => {
V p_1082 = default;
V k_1083 = default;
JsStrBuf f_1084 = null;
V defs_1085 = default;
JsStrBuf inn_1086 = null;
V fl_1087 = default;
V leaf_1088 = default;
V W_1089 = default;
p_1082 = GetC(c_1080, "p", ref _ic[165]);
k_1083 = GetC(c_1080, "k", ref _ic[166]);
f_1084 = new JsStrBuf("");
defs_1085 = WDEF_69;
inn_1086 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(56D)), Fn((V _arrowThis1097, int _argc1090, V i_1096, V _a1093, V _a1094, V _a1095, V[] _rest1091) => {
double th_1098 = 0;
th_1098 = (((ToNum(i_1096) / 56D) * 2D) * PI_34);
if (GtN(Call(facing_58, V.Undef, ((V)(th_1098))), (-0.05))) {
return default;
}
inn_1086.S(string.Concat("<path d=\"M", ToStr(Call(P2_21, V.Undef, Call(p_1082, V.Undef, ((V)((RI_1007 * FdLibm.Sin(th_1098)))), ((V)(CAP_1009)), ((V)((RI_1007 * FdLibm.Cos(th_1098))))))), "L", ToStr(Call(P2_21, V.Undef, Call(p_1082, V.Undef, ((V)((RI_1007 * FdLibm.Sin(th_1098)))), ((V)(WY_1010)), ((V)((RI_1007 * FdLibm.Cos(th_1098))))))), "\" stroke=\"#7a4522\" stroke-width=\"0.5\" opacity=\"0.6\"/>"));
return default;
}, 1, "", true));
f_1084.S(string.Concat("<g clip-path=\"url(#p7rim)\">", inn_1086.Str, "</g>"));
defs_1085 = ((V)(JsStrBuf.Begin().V(defs_1085).S(string.Concat("<clipPath id=\"p7rim\"><path d=\"", ToStr(Call(sp_55, V.Undef, p_1082, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(RI_1007)), ((V)(RI_1007)), ((V)(60D))), ((V)(CAP_1009)))), "\"/></clipPath>")).End()));
fl_1087 = ((V)(JsStrBuf.Begin().S(string.Concat("<circle r=\"", NumStr(RI_1007), "\" fill=\"#5a8a7a\" opacity=\"0.35\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis1106, int _argc1099, V i_1105, V _a1102, V _a1103, V _a1104, V[] _rest1100) => {
return ((V)(string.Concat("<path d=\"M", NumStr((-RI_1007)), " ", NumStr((((-RI_1007) + 6D) + (ToNum(i_1105) * 11D))), "H", NumStr(RI_1007), "\" stroke=\"#3b5f55\" stroke-width=\"0.8\" opacity=\"0.35\"/>")));
}, 1, "", true)), "join", ref _ic[167], ((V)("")))).End()));
leaf_1088 = ((V)("<path d=\"M0 0Q2.6 -2.6 6 0Q2.6 2.6 0 0Z\" fill=\"#d9a03a\"/><path d=\"M0 0H6\" stroke=\"#9a6a1e\" stroke-width=\"0.3\"/>"));
W_1089 = Call(water_68, V.Undef, p_1082, NewObj(9).Put("sh", NewObj(1).Put("rx", ((V)(RI_1007))).V).Put("y", ((V)(WY_1010))).Put("rim", NewObj(2).Put("y", ((V)(CAP_1009))).Put("sh", NewObj(1).Put("rx", ((V)(RI_1007))).V).V).Put("pal", GetC(WP_63, "cedar", ref _ic[168])).Put("cs", ((V)(1.1))).Put("floor", fl_1087).Put("rip", Arr(Arr(((V)((-10D))), ((V)(6D)), ((V)(10D)), ((V)(3D)), ((V)(0D))), Arr(((V)(16D)), ((V)((-8D))), ((V)(9D)), ((V)(3.6)), ((V)((-1.5)))))).Put("gl", ((V)(6D))).Put("over", ((V)(string.Concat("<g transform=\"translate(-22 -18)\">", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-20")), ((V)("25")), ((V)("-20"))), ((V)(14D)))), ToStr(leaf_1088), "</g><g transform=\"translate(24 10) rotate(140)\">", ToStr(leaf_1088), "</g>")))).V);
defs_1085 = Add(defs_1085, GetC(W_1089, "defs", ref _ic[169]));
f_1084.V(GetC(W_1089, "svg", ref _ic[170]));
{
V q_1107 = default;
q_1107 = Call(p_1082, V.Undef, ((V)(10D)), ((V)(WY_1010)), ((V)(4D)));
f_1084.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, q_1107)), ") scale(", ToStr(Call(n4_20, V.Undef, k_1083)), ")\"><g>", ToStr(Call(atV_42, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)("2 -0.6")), ((V)("0 0"))), ((V)(4.4)))), "<ellipse cx=\"0\" cy=\"0.6\" rx=\"5\" ry=\"1.4\" fill=\"#ffffff\" opacity=\"0.35\"/><rect x=\"-1.4\" y=\"-7.6\" width=\"2.8\" height=\"8\" rx=\"1.4\" fill=\"#c98c56\" stroke=\"#6e3f1e\" stroke-width=\"0.3\"/><rect x=\"-0.4\" y=\"-6.4\" width=\"0.8\" height=\"5\" rx=\"0.4\" fill=\"#ffffff\"/><rect x=\"-0.4\" y=\"-3.8\" width=\"0.8\" height=\"2.4\" fill=\"#e8343c\"/><circle cx=\"0\" cy=\"-8.4\" r=\"1\" fill=\"#6e3f1e\"/></g></g>"));
}
InvokeC(Arr(((V)((-9D))), ((V)(9D))), "forEach", ref _ic[174], Fn((V _arrowThis1115, int _argc1108, V t_1114, V _a1111, V _a1112, V _a1113, V[] _rest1109) => {
V pts_1116 = default;
pts_1116 = InvokeC(InvokeC(Call(curve_61, V.Undef, Call(at_1017, V.Undef, ((V)(70D)), t_1114, ((V)(28D))), Call(at_1017, V.Undef, ((V)(68D)), t_1114, ((V)(62D))), Call(at_1017, V.Undef, ((V)(54D)), t_1114, ((V)(50D))), ((V)(10D))), "concat", ref _ic[172], InvokeC(Call(curve_61, V.Undef, Call(at_1017, V.Undef, ((V)(54D)), t_1114, ((V)(50D))), Call(at_1017, V.Undef, ((V)(48D)), t_1114, ((V)(44D))), Call(at_1017, V.Undef, ((V)(47D)), t_1114, ((V)(26D))), ((V)(6D))), "slice", ref _ic[171], ((V)(1D)))), "map", ref _ic[173], Fn((V _arrowThis1124, int _argc1117, V q_1123, V _a1120, V _a1121, V _a1122, V[] _rest1118) => {
return CallSpread(p_1082, V.Undef, new ArrBuilder().Spread(q_1123).V);
}, 1, "", true));
f_1084.V(Call(tube_60, V.Undef, pts_1116, ((V)(1.5)), k_1083, ((V)("#c9d0d6"))));
return default;
}, 1, "", true));
return NewObj(3).Put("defs", defs_1085).Put("front", ((V)(f_1084.Str))).Put("bb", Call(bbOf_28, V.Undef, Arr(Call(p_1082, V.Undef, ((V)(((-RO_1006) - 2D))), ((V)(0D)), ((V)(((-RO_1006) - 2D)))), Call(p_1082, V.Undef, ((V)((RO_1006 + 2D))), ((V)(0D)), ((V)((RO_1006 + 2D)))), Call(p_1082, V.Undef, ((V)(((-RO_1006) - 2D))), ((V)(CAP_1009)), ((V)((RO_1006 + 2D)))), Call(p_1082, V.Undef, ((V)((RO_1006 + 2D))), ((V)(CAP_1009)), ((V)(((-RO_1006) - 2D)))), CallSpread(p_1082, V.Undef, new ArrBuilder().Spread(Call(at_1017, V.Undef, ((V)(82D)), ((V)(0D)), ((V)(0D)))).V), CallSpread(p_1082, V.Undef, new ArrBuilder().Spread(Call(at_1017, V.Undef, ((V)(70D)), ((V)(0D)), ((V)(62D)))).V)), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_1016;
return default;
}, 1, "", true));
Set(N_33, "koiPond", Fn((V _arrowThis1132, int _argc1125, V S_1131, V _a1128, V _a1129, V _a1130, V[] _rest1126) => {
double RX_1133 = 0;
double RZ_1134 = 0;
double WY_1135 = 0;
V R_1136 = default;
V ST_1137 = default;
V MOSS_1138 = default;
V D_1139 = default;
V rocks_1140 = default;
V KOI_1141 = default;
V fish_1142 = default;
V loop_1143 = default;
V PAD_1144 = default;
V WAT_1145 = default;
V mkWater_1146 = default;
RX_1133 = 56D;
RZ_1134 = 42D;
WY_1135 = 5.5;
R_1136 = Call(rng_19, V.Undef, ((V)("koiP")));
ST_1137 = Arr(((V)("#8f8a7e")), ((V)("#a39d90")), ((V)("#7d786d")), ((V)("#b3ab9c")), ((V)("#948c7c")));
MOSS_1138 = ((V)("#6f9a4a"));
D_1139 = NewObj(2).Put("w", ((V)(140D))).Put("d", ((V)(112D))).V;
Set(D_1139, "build", FnTup((V _arrowThis1154, int _argc1147, V P_1153, V _a1150, V _a1151, V _a1152, V[] _rest1148) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((RX_1133 + 5D))), ((V)(4.6)), ((V)("#4f4436")), Call(pt_32, V.Undef, NewObj(2).Put("rz", ((V)((RZ_1134 + 5D)))).Put("n", ((V)(44D))).V)));
}, 1, "", true));
rocks_1140 = Fn((V _arrowThis1161, int _argc1155, V _a1157, V _a1158, V _a1159, V _a1160, V[] _rest1156) => {
V o_1162 = default;
V RR_1163 = default;
o_1162 = Arr();
RR_1163 = Call(rng_19, V.Undef, ((V)("koiR")));
Call(rep_18, V.Undef, ((V)(26D)), Fn((V _arrowThis1171, int _argc1164, V i_1170, V _a1167, V _a1168, V _a1169, V[] _rest1165) => {
double t_1172 = 0;
double r_1173 = 0;
double x_1174 = 0;
double z_1175 = 0;
t_1172 = ((((ToNum(i_1170) / 26D) * 2D) * PI_34) + 0.08);
if ((FdLibm.Sin(t_1172) < (-0.82))) {
return default;
}
r_1173 = (6D + (ToNum(Call(RR_1163, V.Undef)) * 4D));
x_1174 = ((RX_1133 + 1.5) * FdLibm.Cos(t_1172));
z_1175 = ((RZ_1134 + 1.5) * FdLibm.Sin(t_1172));
InvokeC(o_1162, "push", ref _ic[175], Call(ball_14, V.Undef, ((V)(x_1174)), ((V)((-0.5))), ((V)(z_1175)), ((V)(r_1173)), GetIdx(ST_1137, (ToNum(i_1170) % 5D)), Call(pt_32, V.Undef, NewObj(6).Put("sx", ((V)((1.15 + (ToNum(Call(RR_1163, V.Undef)) * 0.3))))).Put("sy", ((V)((0.6 + (ToNum(Call(RR_1163, V.Undef)) * 0.25))))).Put("sz", ((V)(0.95))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("yaw", ((V)((ToNum(Call(RR_1163, V.Undef)) * 3D)))).V)));
if (((ToNum(i_1170) % 3D) == 0D)) {
InvokeC(o_1162, "push", ref _ic[176], Call(ball_14, V.Undef, ((V)((x_1174 - 0.6))), ((V)((r_1173 * 0.62))), ((V)(z_1175)), ((V)((r_1173 * 0.6))), MOSS_1138, Call(pt_32, V.Undef, NewObj(5).Put("sx", ((V)(1.3))).Put("sy", ((V)(0.28))).Put("k", ((V)(3D))).Put("n", ((V)(10D))).Put("soft", ((V)(1D))).V)));
}
return default;
}, 1, "", true));
Invoke(o_1162, "push", Call(ball_14, V.Undef, ((V)((-17D))), ((V)((-1D))), ((V)((-42D))), ((V)(13D)), GetIdx(ST_1137, 2D), Call(pt_32, V.Undef, NewObj(5).Put("sx", ((V)(1.1))).Put("sy", ((V)(1.15))).Put("k", ((V)(5D))).Put("n", ((V)(12D))).Put("yaw", ((V)(0.6))).V)), Call(ball_14, V.Undef, ((V)((-15D))), ((V)(17D)), ((V)((-46D))), ((V)(10D)), GetIdx(ST_1137, 0D), Call(pt_32, V.Undef, NewObj(4).Put("sx", ((V)(1.15))).Put("sy", ((V)(0.9))).Put("k", ((V)(5D))).Put("n", ((V)(12D))).V)), Call(ball_14, V.Undef, ((V)(17D)), ((V)((-1D))), ((V)((-43D))), ((V)(12D)), GetIdx(ST_1137, 4D), Call(pt_32, V.Undef, NewObj(5).Put("sx", ((V)(1.1))).Put("sy", ((V)(1.2))).Put("k", ((V)(5D))).Put("n", ((V)(12D))).Put("yaw", ((V)(1.4))).V)), Call(ball_14, V.Undef, ((V)(16D)), ((V)(16D)), ((V)((-47D))), ((V)(10D)), GetIdx(ST_1137, 1D), Call(pt_32, V.Undef, NewObj(4).Put("sx", ((V)(1.2))).Put("sy", ((V)(0.95))).Put("k", ((V)(5D))).Put("n", ((V)(12D))).V)), Call(ball_14, V.Undef, ((V)(0D)), ((V)(6D)), ((V)((-54D))), ((V)(15D)), GetIdx(ST_1137, 2D), Call(pt_32, V.Undef, NewObj(4).Put("sx", ((V)(1.5))).Put("sy", ((V)(1.5))).Put("k", ((V)(5D))).Put("n", ((V)(12D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(28D)), ((V)((-40D))), ((V)(22D)), ((V)(3D)), ((V)(14D)), ((V)("#7b766a")), Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(ball_14, V.Undef, ((V)((-8D))), ((V)(30D)), ((V)((-50D))), ((V)(7D)), GetIdx(ST_1137, 3D), Call(pt_32, V.Undef, NewObj(4).Put("sx", ((V)(1.3))).Put("sy", ((V)(0.7))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V)), Call(ball_14, V.Undef, ((V)(10D)), ((V)(30D)), ((V)((-52D))), ((V)(6D)), GetIdx(ST_1137, 0D), Call(pt_32, V.Undef, NewObj(4).Put("sx", ((V)(1.2))).Put("sy", ((V)(0.8))).Put("k", ((V)(4D))).Put("n", ((V)(10D))).V)), Call(ball_14, V.Undef, ((V)((-17D))), ((V)(26D)), ((V)((-46D))), ((V)(6D)), MOSS_1138, Call(pt_32, V.Undef, NewObj(5).Put("sx", ((V)(1.3))).Put("sy", ((V)(0.3))).Put("k", ((V)(3D))).Put("n", ((V)(10D))).Put("soft", ((V)(1D))).V)), Call(ball_14, V.Undef, ((V)(16D)), ((V)(25D)), ((V)((-47D))), ((V)(6D)), MOSS_1138, Call(pt_32, V.Undef, NewObj(5).Put("sx", ((V)(1.2))).Put("sy", ((V)(0.3))).Put("k", ((V)(3D))).Put("n", ((V)(10D))).Put("soft", ((V)(1D))).V)));
return o_1162;
return default;
}, 0, "", true);
KOI_1141 = Arr(Arr(((V)("#f7f2ea")), ((V)("#e8452c")), ((V)(1D))), Arr(((V)("#ff8a2a")), ((V)("#ffb347")), ((V)(0D))), Arr(((V)("#1d1d22")), ((V)("#e8452c")), ((V)(2D))), Arr(((V)("#f2c14a")), ((V)("#fff1a8")), ((V)(0D))), Arr(((V)("#f7f2ea")), ((V)("#ff7a2a")), ((V)(1D))));
fish_1142 = Fn((V _arrowThis1185, int _argc1176, V c0_1182, V c1_1183, V kind_1184, V _a1181, V[] _rest1177) => {
return ((V)(string.Concat(string.Concat("<path d=\"M-6.5 0Q-3.8 -2.3 0 -2.7Q4.6 -2.4 6.6 0Q4.6 2.4 0 2.7Q-3.8 2.3 -6.5 0Z\" fill=\"", ToStr(c0_1182), "\"/>"), (SEqN(kind_1184, 1D) ? string.Concat("<path d=\"M-2 -2.2Q1 -3 3.4 -1.6Q1.8 0.4 -1.6 0.8Z\" fill=\"", ToStr(c1_1183), "\"/><path d=\"M3.6 -1.4Q5.6 -1 5.8 0.4Q4.4 1.4 3 0.6Z\" fill=\"", ToStr(c1_1183), "\"/>") : (SEqN(kind_1184, 2D) ? string.Concat("<path d=\"M-3.4 -1.6Q0 -2.8 3 -1Q1 1.8 -2.4 1.2Z\" fill=\"", ToStr(c1_1183), "\"/><path d=\"M2.4 1Q4.6 1.6 5.4 0.2\" stroke=\"#f7f2ea\" stroke-width=\"1.1\" fill=\"none\"/>") : string.Concat("<path d=\"M-3 -0.9Q1 -2 4.6 -0.4\" stroke=\"", ToStr(c1_1183), "\" stroke-width=\"0.9\" fill=\"none\" opacity=\"0.8\"/>"))), string.Concat("<g>", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-22")), ((V)("22")), ((V)("-22"))), ((V)(0.55)))), "<path d=\"M-6.2 0Q-8.8 -3.6 -11.2 -3.4Q-9.6 0 -11.2 3.4Q-8.8 3.6 -6.2 0Z\" fill=\"", ToStr(c0_1182), "\" opacity=\"0.88\"/></g>"), string.Concat("<path d=\"M1.2 -2.3Q-0.6 -5.2 -2.6 -4.8Q-1.2 -3 -0.6 -2.4Z\" fill=\"", ToStr(c0_1182), "\" opacity=\"0.8\"/><path d=\"M1.2 2.3Q-0.6 5.2 -2.6 4.8Q-1.2 3 -0.6 2.4Z\" fill=\"", ToStr(c0_1182), "\" opacity=\"0.8\"/><circle cx=\"4.6\" cy=\"-1\" r=\"0.4\" fill=\"#1d1e22\"/><circle cx=\"4.6\" cy=\"1\" r=\"0.4\" fill=\"#1d1e22\"/>"))));
}, 3, "", true);
loop_1143 = Fn((V _arrowThis1197, int _argc1186, V cx_1192, V cz_1193, V rx_1194, V rz_1195, V[] _rest1187) => {
V rev_1196 = default;
rev_1196 = (_argc1186 > 4 ? _rest1187[0] : V.Undef);
return ((V)(string.Concat("M", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(cx_1192) - ToNum(rx_1194)))))), " ", ToStr(cz_1193), "A", ToStr(rx_1194), " ", ToStr(rz_1195), " 0 1 ", NumStr((Truthy(rev_1196) ? 0D : 1D)), " ", ToStr(Call(f1_17, V.Undef, Add(cx_1192, rx_1194))), " ", ToStr(cz_1193), "A", ToStr(rx_1194), " ", ToStr(rz_1195), " 0 1 ", NumStr((Truthy(rev_1196) ? 0D : 1D)), " ", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(cx_1192) - ToNum(rx_1194)))))), " ", ToStr(cz_1193), "Z")));
}, 5, "", true);
PAD_1144 = Fn((V _arrowThis1206, int _argc1198, V r_1204, V a_1205, V _a1202, V _a1203, V[] _rest1199) => {
return ((V)(string.Concat("<g transform=\"rotate(", ToStr(a_1205), ")\"><path d=\"M0 0L", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_1204) * FdLibm.Cos(0.22)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_1204) * FdLibm.Sin(0.22)))))), "A", ToStr(r_1204), " ", ToStr(r_1204), " 0 1 1 ", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_1204) * FdLibm.Cos((-0.22))))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(r_1204) * FdLibm.Sin((-0.22))))))), "Z\" fill=\"url(#k7pad)\" stroke=\"#2f6a26\" stroke-width=\"0.35\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis1214, int _argc1207, V i_1213, V _a1210, V _a1211, V _a1212, V[] _rest1208) => {
double t_1215 = 0;
t_1215 = (0.5 + (ToNum(i_1213) * 0.8));
return ((V)(string.Concat("<path d=\"M0 0L", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(r_1204) * 0.85) * FdLibm.Cos(t_1215)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(r_1204) * 0.85) * FdLibm.Sin(t_1215)))))), "\" stroke=\"#9ad06a\" stroke-width=\"0.25\" opacity=\"0.7\"/>")));
return default;
}, 1, "", true)), "join", ref _ic[177], ((V)("")))), "</g>")));
}, 2, "", true);
WAT_1145 = V.Null;
mkWater_1146 = Fn((V _arrowThis1223, int _argc1216, V p_1222, V _a1219, V _a1220, V _a1221, V[] _rest1217) => {
V RR_1224 = default;
V under_1225 = default;
V floor_1226 = default;
V over_1227 = default;
if (Truthy(WAT_1145)) {
return WAT_1145;
}
RR_1224 = Call(rng_19, V.Undef, ((V)("koiW")));
under_1225 = InvokeC(InvokeC(KOI_1141, "map", ref _ic[178], Fn((V _arrowThis1236, int _argc1228, V c_1234, V i_1235, V _a1232, V _a1233, V[] _rest1229) => {
V pth_1237 = default;
double d_1238 = 0;
double b_1239 = 0;
pth_1237 = Call(loop_1143, V.Undef, GetK(Arr(((V)((-14D))), ((V)(10D)), ((V)((-6D))), ((V)(16D)), ((V)(4D))), i_1235), GetK(Arr(((V)(4D)), ((V)((-6D))), ((V)(10D)), ((V)(4D)), ((V)((-2D)))), i_1235), GetK(Arr(((V)(26D)), ((V)(22D)), ((V)(30D)), ((V)(18D)), ((V)(34D))), i_1235), GetK(Arr(((V)(16D)), ((V)(14D)), ((V)(18D)), ((V)(12D)), ((V)(20D))), i_1235), ((V)((ToNum(i_1235) % 2D))));
d_1238 = (16D + (ToNum(i_1235) * 4D));
b_1239 = ((-ToNum(Call(RR_1224, V.Undef))) * d_1238);
return ((V)(string.Concat("<g opacity=\"0.3\" filter=\"url(#w7m)\"><animateMotion dur=\"", NumStr(d_1238), "s\"", ToStr(Call(B_39, V.Undef, ((V)(b_1239)))), " repeatCount=\"indefinite\" rotate=\"auto\" path=\"", ToStr(pth_1237), "\"/><g transform=\"translate(2.4 3.4) scale(1.45)\"><ellipse rx=\"7\" ry=\"2.6\" fill=\"#0a1a18\"/></g></g><g><animateMotion dur=\"", NumStr(d_1238), "s\"", ToStr(Call(B_39, V.Undef, ((V)(b_1239)))), " repeatCount=\"indefinite\" rotate=\"auto\" path=\"", ToStr(pth_1237), "\"/><g transform=\"scale(1.45)\">", ToStr(CallSpread(fish_1142, V.Undef, new ArrBuilder().Spread(c_1234).V)), "</g></g>")));
return default;
}, 2, "", true)), "join", ref _ic[179], ((V)("")));
floor_1226 = ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_18, V.Undef, ((V)(30D)), Fn((V _arrowThis1247, int _argc1240, V i_1246, V _a1243, V _a1244, V _a1245, V[] _rest1241) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, ((V)((((ToNum(Call(RR_1224, V.Undef)) - 0.5) * RX_1133) * 1.7))))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)((((ToNum(Call(RR_1224, V.Undef)) - 0.5) * RZ_1134) * 1.7))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.4 + (ToNum(Call(RR_1224, V.Undef)) * 2.2)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((1D + (ToNum(Call(RR_1224, V.Undef)) * 1.6)))))), "\" fill=\"", ToStr(GetIdx(Arr(((V)("#6b6a5a")), ((V)("#8a8470")), ((V)("#4f5a48"))), (ToNum(i_1246) % 3D))), "\" opacity=\"0.5\"/>")));
}, 1, "", true)), "join", ref _ic[180], ((V)("")))).S(string.Concat("<ellipse rx=\"", NumStr((RX_1133 * 0.6)), "\" ry=\"", NumStr((RZ_1134 * 0.6)), "\" fill=\"#0c2622\" opacity=\"0.45\" filter=\"url(#w7m)\"/>")).End()));
over_1227 = InvokeC(InvokeC(Arr(Arr(((V)(22D)), ((V)(10D)), ((V)(6.5)), ((V)(30D))), Arr(((V)(30D)), ((V)((-6D))), ((V)(5D)), ((V)(160D))), Arr(((V)((-30D))), ((V)(14D)), ((V)(6D)), ((V)(250D))), Arr(((V)((-24D))), ((V)(24D)), ((V)(4.4)), ((V)(80D))), Arr(((V)(8D)), ((V)(26D)), ((V)(5.4)), ((V)(300D))), Arr(((V)((-36D))), ((V)((-6D))), ((V)(4.6)), ((V)(200D)))), "map", ref _ic[181], Fn((V _arrowThis1264, int _argc1248, V _a1250, V i_1254, V _a1252, V _a1253, V[] _rest1249) => {
V x_1257 = default;
V z_1259 = default;
V r_1261 = default;
V a_1263 = default;
{ V _t1255 = ListOf(_a1250);
{ V _t1256 = GetIdx(_t1255, 0D);
x_1257 = _t1256; }
{ V _t1258 = GetIdx(_t1255, 1D);
z_1259 = _t1258; }
{ V _t1260 = GetIdx(_t1255, 2D);
r_1261 = _t1260; }
{ V _t1262 = GetIdx(_t1255, 3D);
a_1263 = _t1262; }
}
return ((V)(string.Concat("<g transform=\"translate(", ToStr(x_1257), " ", ToStr(z_1259), ")\"><g>", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-6")), ((V)("6")), ((V)("-6"))), ((V)((9D + (ToNum(i_1254) * 1.7)))), ((V)((-ToNum(i_1254)))))), "<ellipse cx=\"0.8\" cy=\"1\" rx=\"", ToStr(Call(f1_17, V.Undef, r_1261)), "\" ry=\"", ToStr(Call(f1_17, V.Undef, r_1261)), "\" fill=\"#0c2622\" opacity=\"0.3\"/>", ToStr(Call(PAD_1144, V.Undef, r_1261, a_1263)), "</g></g>")));
}, 2, "", true)), "join", ref _ic[182], ((V)("")));
WAT_1145 = Call(water_68, V.Undef, p_1222, NewObj(12).Put("sh", NewObj(2).Put("rx", ((V)(RX_1133))).Put("rz", ((V)(RZ_1134))).V).Put("y", ((V)(WY_1135))).Put("pal", GetC(WP_63, "koi", ref _ic[183])).Put("cs", ((V)(1.25))).Put("caust", ((V)(0.3))).Put("tint", ((V)(0.45))).Put("floor", floor_1226).Put("under", under_1225).Put("over", over_1227).Put("slow", ((V)(1D))).Put("rip", Arr(Arr(((V)(0D)), ((V)((-26D))), ((V)(12D)), ((V)(1.6)), ((V)(0D))), Arr(((V)((-4D))), ((V)((-24D))), ((V)(9D)), ((V)(1.9)), ((V)((-0.7)))), Arr(((V)(5D)), ((V)((-25D))), ((V)(8D)), ((V)(1.4)), ((V)((-0.3)))), Arr(((V)((-20D))), ((V)(6D)), ((V)(7D)), ((V)(3.2)), ((V)((-1D)))), Arr(((V)(14D)), ((V)(2D)), ((V)(6D)), ((V)(3.8)), ((V)((-2D)))))).Put("gl", ((V)(5D))).V);
return WAT_1145;
return default;
}, 1, "", true);
Set(D_1139, "layers", Arr(NewObj(2).Put("build", rocks_1140).Put("wrap", Fn((V _arrowThis1273, int _argc1265, V p_1271, V s_1272, V _a1269, V _a1270, V[] _rest1266) => {
return Add(GetC(Call(mkWater_1146, V.Undef, p_1271), "svg", ref _ic[184]), s_1272);
}, 2, "wrap", true)).V));
Set(D_1139, "fx", Fn((V _arrowThis1281, int _argc1274, V c_1280, V _a1277, V _a1278, V _a1279, V[] _rest1275) => {
V p_1282 = default;
V k_1283 = default;
V W_1284 = default;
JsStrBuf f_1285 = null;
V defs_1286 = default;
V xs_1287 = default;
V lotus_1288 = default;
V RR_1289 = default;
p_1282 = GetC(c_1280, "p", ref _ic[185]);
k_1283 = GetC(c_1280, "k", ref _ic[186]);
W_1284 = Call(mkWater_1146, V.Undef, p_1282);
f_1285 = new JsStrBuf("");
defs_1286 = Add(Add(WDEF_69, GetC(W_1284, "defs", ref _ic[187])), Call(L_47, V.Undef, ((V)("k7pad")), Arr(Arr(((V)(0D)), ((V)("#6fb04a"))), Arr(((V)(1D)), ((V)("#3f7f2c")))), ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\""))));
xs_1287 = Arr(((V)((-8D))), ((V)((-4D))), ((V)(0D)), ((V)(4D)), ((V)(8D)));
f_1285.V(Call(fall_70, V.Undef, p_1282, k_1283, InvokeC(xs_1287, "map", ref _ic[188], FnTup((V _arrowThis1297, int _argc1290, V x_1296, V _a1293, V _a1294, V _a1295, V[] _rest1291) => {
return new Tup(x_1296, ((V)(31D)), ((V)((-33D))));
}, 1, "", true)), InvokeC(xs_1287, "map", ref _ic[189], FnTup((V _arrowThis1305, int _argc1298, V x_1304, V _a1301, V _a1302, V _a1303, V[] _rest1299) => {
return new Tup(((V)((ToNum(x_1304) * 1.05))), ((V)(26D)), ((V)((-29D))));
}, 1, "", true)), InvokeC(xs_1287, "map", ref _ic[190], FnTup((V _arrowThis1313, int _argc1306, V x_1312, V _a1309, V _a1310, V _a1311, V[] _rest1307) => {
return new Tup(((V)((ToNum(x_1312) * 1.15))), ((V)((WY_1135 + 0.4))), ((V)((-26D))));
}, 1, "", true)), NewObj(1).Put("mw", ((V)(16D))).V));
f_1285.V(Call(fall_70, V.Undef, p_1282, k_1283, Arr(Arr(((V)((-19D))), ((V)(22D)), ((V)((-38D)))), Arr(((V)((-15D))), ((V)(22D)), ((V)((-37D))))), Arr(Arr(((V)((-20D))), ((V)(15D)), ((V)((-34D)))), Arr(((V)((-15D))), ((V)(15D)), ((V)((-33D))))), Arr(Arr(((V)((-21D))), ((V)((WY_1135 + 0.4))), ((V)((-31D)))), Arr(((V)((-15D))), ((V)((WY_1135 + 0.4))), ((V)((-31D))))), NewObj(3).Put("streaks", ((V)(3D))).Put("mist", ((V)(0D))).Put("op", ((V)(0.7))).V));
lotus_1288 = Fn((V _arrowThis1323, int _argc1314, V x_1320, V z_1321, V s_1322, V _a1319, V[] _rest1315) => {
V q_1324 = default;
JsStrBuf l_1325 = null;
q_1324 = Call(p_1282, V.Undef, x_1320, ((V)((WY_1135 + 0.6))), z_1321);
l_1325 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-50D))), ((V)("#f7b7cf"))), Arr(((V)(50D)), ((V)("#f7b7cf"))), Arr(((V)((-28D))), ((V)("#f49ac0"))), Arr(((V)(28D)), ((V)("#f49ac0"))), Arr(((V)((-8D))), ((V)("#fcd4e2"))), Arr(((V)(8D)), ((V)("#fcd4e2"))), Arr(((V)(0D)), ((V)("#ffe6ee")))), "forEach", ref _ic[191], Fn((V _arrowThis1337, int _argc1326, V _a1328, V _a1329, V _a1330, V _a1331, V[] _rest1327) => {
V a_1334 = default;
V col_1336 = default;
{ V _t1332 = ListOf(_a1328);
{ V _t1333 = GetIdx(_t1332, 0D);
a_1334 = _t1333; }
{ V _t1335 = GetIdx(_t1332, 1D);
col_1336 = _t1335; }
}
return ((V)(l_1325.S(string.Concat("<path d=\"M0 0Q-2.4 -3.4 0 -7.6Q2.4 -3.4 0 0Z\" fill=\"", ToStr(col_1336), "\" stroke=\"#d26a94\" stroke-width=\"0.25\" transform=\"rotate(", ToStr(a_1334), ")\"/>")).Str));
}, 1, "", true));
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, q_1324)), ") scale(", ToStr(Call(n4_20, V.Undef, ((V)((ToNum(k_1283) * ToNum(s_1322)))))), ")\"><g>", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-3")), ((V)("3")), ((V)("-3"))), ((V)(9D)))), l_1325.Str, "<circle cy=\"-1.4\" r=\"1.3\" fill=\"#ffd23a\"/></g></g>")));
return default;
}, 3, "", true);
f_1285.V(Add(Call(lotus_1288, V.Undef, ((V)(22D)), ((V)(10D)), ((V)(1D))), Call(lotus_1288, V.Undef, ((V)((-30D))), ((V)(14D)), ((V)(0.85)))));
InvokeC(Arr(Arr(((V)((-50D))), ((V)((-18D)))), Arr(((V)((-46D))), ((V)((-24D)))), Arr(((V)((-53D))), ((V)((-12D)))), Arr(((V)(44D)), ((V)((-26D))))), "forEach", ref _ic[192], Fn((V _arrowThis1350, int _argc1338, V _a1340, V i_1344, V _a1342, V _a1343, V[] _rest1339) => {
V b0_1351 = default;
double h_1352 = 0;
V x_1347 = default;
V z_1349 = default;
{ V _t1345 = ListOf(_a1340);
{ V _t1346 = GetIdx(_t1345, 0D);
x_1347 = _t1346; }
{ V _t1348 = GetIdx(_t1345, 1D);
z_1349 = _t1348; }
}
b0_1351 = Call(p_1282, V.Undef, x_1347, ((V)(4D)), z_1349);
h_1352 = ((30D + (ToNum(i_1344) * 4D)) * ToNum(k_1283));
f_1285.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, b0_1351)), ")\"><g>", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-3")), ((V)("4")), ((V)("-3"))), ((V)((3.6 + (ToNum(i_1344) * 0.4)))), ((V)((-ToNum(i_1344)))))), "<path d=\"M0 0Q", ToStr(Call(f1_17, V.Undef, ((V)((2D * ToNum(k_1283)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-h_1352) * 0.5))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((1D * ToNum(k_1283)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((-h_1352))))), "\" stroke=\"#5a8a3a\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.8 * ToNum(k_1283)))))), "\" fill=\"none\"/><rect x=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.2 * ToNum(k_1283)))))), "\" y=\"", ToStr(Call(f1_17, V.Undef, ((V)(((-h_1352) * 0.92))))), "\" width=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.8 * ToNum(k_1283)))))), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)((7D * ToNum(k_1283)))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.9 * ToNum(k_1283)))))), "\" fill=\"#7a4a26\"/><path d=\"M0 0Q", ToStr(Call(f1_17, V.Undef, ((V)(((-4D) * ToNum(k_1283)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-h_1352) * 0.4))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-6D) * ToNum(k_1283)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-h_1352) * 0.6))))), "\" stroke=\"#6fa84a\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.9 * ToNum(k_1283)))))), "\" fill=\"none\"/></g></g>"));
return default;
}, 2, "", true));
RR_1289 = Call(rng_19, V.Undef, ((V)("tuft")));
Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis1360, int _argc1353, V i_1359, V _a1356, V _a1357, V _a1358, V[] _rest1354) => {
double t_1361 = 0;
V b0_1362 = default;
t_1361 = ((((ToNum(i_1359) / 9D) * 2D) * PI_34) + 0.4);
if ((FdLibm.Sin(t_1361) < (-0.8))) {
return default;
}
b0_1362 = Call(p_1282, V.Undef, ((V)(((RX_1133 + 4D) * FdLibm.Cos(t_1361)))), ((V)(6D)), ((V)(((RZ_1134 + 4D) * FdLibm.Sin(t_1361)))));
f_1285.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, b0_1362)), ") scale(", ToStr(Call(n4_20, V.Undef, k_1283)), ")\">", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis1370, int _argc1363, V j_1369, V _a1366, V _a1367, V _a1368, V[] _rest1364) => {
return ((V)(string.Concat("<path d=\"M0 0Q", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(j_1369) - 2D) * 1.2))))), " -3 ", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(j_1369) - 2D) * 2.2))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-5D) - (ToNum(Call(RR_1289, V.Undef)) * 3D)))))), "\" stroke=\"", (NumTruthy((ToNum(j_1369) % 2D)) ? "#5f9a3e" : "#7ab854"), "\" stroke-width=\"0.7\" fill=\"none\"/>")));
}, 1, "", true)), "join", ref _ic[193], ((V)("")))), "</g>"));
return default;
}, 1, "", true));
return NewObj(3).Put("defs", defs_1286).Put("front", ((V)(f_1285.Str))).Put("bb", Call(bbOf_28, V.Undef, Arr(Call(p_1282, V.Undef, ((V)(((-RX_1133) - 8D))), ((V)(0D)), ((V)(((-RZ_1134) - 8D)))), Call(p_1282, V.Undef, ((V)((RX_1133 + 8D))), ((V)(0D)), ((V)((RZ_1134 + 8D)))), Call(p_1282, V.Undef, ((V)(((-RX_1133) - 8D))), ((V)(0D)), ((V)((RZ_1134 + 8D)))), Call(p_1282, V.Undef, ((V)((RX_1133 + 8D))), ((V)(0D)), ((V)(((-RZ_1134) - 8D)))), Call(p_1282, V.Undef, ((V)(0D)), ((V)(52D)), ((V)((-54D)))), Call(p_1282, V.Undef, ((V)((-52D))), ((V)(42D)), ((V)((-18D))))), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_1139;
return default;
}, 1, "", true));
Set(N_33, "lapPool", Fn((V _arrowThis1378, int _argc1371, V S_1377, V _a1374, V _a1375, V _a1376, V[] _rest1372) => {
double HX_1379 = 0;
double HZ_1380 = 0;
double IX_1381 = 0;
double IZ_1382 = 0;
double BH_1383 = 0;
double CY_1384 = 0;
double WY_1385 = 0;
V TRV_1386 = default;
V D_1387 = default;
V WAT_1388 = default;
V mkW_1389 = default;
HX_1379 = 90D;
HZ_1380 = 34D;
IX_1381 = 82D;
IZ_1382 = 26D;
BH_1383 = 16D;
CY_1384 = 19D;
WY_1385 = 15D;
TRV_1386 = ((V)("#e9dfc9"));
D_1387 = NewObj(3).Put("w", ((V)(190D))).Put("d", ((V)(80D))).Put("seats", Arr(NewObj(3).Put("x", ((V)((-52D)))).Put("z", ((V)((-6D)))).Put("h", ((V)(WY_1385))).V, NewObj(3).Put("x", ((V)((-14D)))).Put("z", ((V)(7D))).Put("h", ((V)(WY_1385))).V, NewObj(3).Put("x", ((V)(22D))).Put("z", ((V)((-6D)))).Put("h", ((V)(WY_1385))).V, NewObj(3).Put("x", ((V)(66D))).Put("z", ((V)(4D))).Put("h", ((V)(17.5))).V)).V;
Set(D_1387, "build", Fn((V _arrowThis1397, int _argc1390, V P_1396, V _a1393, V _a1394, V _a1395, V[] _rest1391) => {
return Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((2D * HX_1379))), ((V)(BH_1383)), ((V)((2D * HZ_1380))), ((V)("#d4c7ac")), Call(cer_31, V.Undef, NewObj(1).Put("r", ((V)(2D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(BH_1383)), ((V)(((IZ_1382 + HZ_1380) / 2D))), ((V)(((2D * HX_1379) + 1D))), ((V)(3D)), ((V)(((HZ_1380 - IZ_1382) + 1D))), TRV_1386, Call(cer_31, V.Undef, NewObj(1).Put("r", ((V)(1.4))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(BH_1383)), ((V)(((-(IZ_1382 + HZ_1380)) / 2D))), ((V)(((2D * HX_1379) + 1D))), ((V)(3D)), ((V)(((HZ_1380 - IZ_1382) + 1D))), TRV_1386, Call(cer_31, V.Undef, NewObj(1).Put("r", ((V)(1.4))).V)), Call(box_12, V.Undef, ((V)(((-(IX_1381 + HX_1379)) / 2D))), ((V)(BH_1383)), ((V)(0D)), ((V)(((HX_1379 - IX_1381) + 1D))), ((V)(3D)), ((V)((2D * IZ_1382))), TRV_1386, Call(cer_31, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(((IX_1381 + HX_1379) / 2D))), ((V)(BH_1383)), ((V)(0D)), ((V)(((HX_1379 - IX_1381) + 1D))), ((V)(3D)), ((V)((2D * IZ_1382))), TRV_1386, Call(cer_31, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
}, 1, "", true));
WAT_1388 = V.Null;
mkW_1389 = Fn((V _arrowThis1405, int _argc1398, V p_1404, V _a1401, V _a1402, V _a1403, V[] _rest1399) => {
V lanes_1406 = default;
V shelf_1407 = default;
V tiles_1408 = default;
V rope_1409 = default;
if (Truthy(WAT_1388)) {
return WAT_1388;
}
lanes_1406 = InvokeC(InvokeC(Arr(((V)((-13D))), ((V)(13D))), "map", ref _ic[194], Fn((V _arrowThis1417, int _argc1410, V z_1416, V _a1413, V _a1414, V _a1415, V[] _rest1411) => {
return ((V)(string.Concat("<rect x=\"", NumStr(((-IX_1381) + 8D)), "\" y=\"", NumStr((ToNum(z_1416) - 1.2)), "\" width=\"", NumStr(((2D * IX_1381) - 48D)), "\" height=\"2.4\" fill=\"#16467e\" opacity=\"0.6\"/><rect x=\"", NumStr(((-IX_1381) + 6D)), "\" y=\"", NumStr((ToNum(z_1416) - 4D)), "\" width=\"1.6\" height=\"8\" fill=\"#16467e\" opacity=\"0.6\"/><rect x=\"", NumStr((IX_1381 - 42D)), "\" y=\"", NumStr((ToNum(z_1416) - 4D)), "\" width=\"1.6\" height=\"8\" fill=\"#16467e\" opacity=\"0.6\"/>")));
}, 1, "", true)), "join", ref _ic[195], ((V)("")));
shelf_1407 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"46\" y=\"", NumStr((-IZ_1382)), "\" width=\"", NumStr((IX_1381 - 46D)), "\" height=\"", NumStr((2D * IZ_1382)), "\" fill=\"#c9f2fa\" opacity=\"0.55\"/><path d=\"M46 ", NumStr((-IZ_1382)), "V", NumStr(IZ_1382), "\" stroke=\"#ffffff\" stroke-width=\"1.2\" opacity=\"0.7\"/>")).V(InvokeC(InvokeC(Arr(((V)((-12D))), ((V)(12D))), "map", ref _ic[196], Fn((V _arrowThis1425, int _argc1418, V x_1424, V _a1421, V _a1422, V _a1423, V[] _rest1419) => {
return ((V)(string.Concat("<ellipse cx=\"", NumStr(((ToNum(x_1424) * 4D) - 20D)), "\" cy=\"", NumStr(((-IZ_1382) + 2D)), "\" rx=\"5\" ry=\"2.2\" fill=\"#fff8d0\" opacity=\"0.7\" filter=\"url(#w7m)\"/>")));
}, 1, "", true)), "join", ref _ic[197], ((V)("")))).End()));
tiles_1408 = ((V)(string.Concat("<rect x=\"", NumStr((-IX_1381)), "\" y=\"", NumStr((-IZ_1382)), "\" width=\"", NumStr((2D * IX_1381)), "\" height=\"", NumStr((2D * IZ_1382)), "\" fill=\"url(#k7tile)\" opacity=\"0.35\"/>")));
rope_1409 = InvokeC(Call(rep_18, V.Undef, ((V)(34D)), Fn((V _arrowThis1433, int _argc1426, V i_1432, V _a1429, V _a1430, V _a1431, V[] _rest1427) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_17, V.Undef, ((V)((((-IX_1381) + 4D) + (ToNum(i_1432) * 3.5)))))), "\" cy=\"0\" r=\"1.25\" fill=\"", ToStr(GetIdx(Arr(((V)("#e8343c")), ((V)("#ffffff")), ((V)("#1f5fb8"))), (System.Math.Floor((ToNum(i_1432) / 3D)) % 3D))), "\" stroke=\"#0a2a4a\" stroke-width=\"0.2\"/>")));
}, 1, "", true)), "join", ref _ic[198], ((V)("")));
WAT_1388 = Call(water_68, V.Undef, p_1404, NewObj(9).Put("sh", NewObj(3).Put("hx", ((V)(IX_1381))).Put("hz", ((V)(IZ_1382))).Put("r", ((V)(1.5))).V).Put("y", ((V)(WY_1385))).Put("rim", NewObj(2).Put("y", ((V)(CY_1384))).Put("sh", NewObj(3).Put("hx", ((V)(IX_1381))).Put("hz", ((V)(IZ_1382))).Put("r", ((V)(1.5))).V).V).Put("pal", GetC(WP_63, "pool", ref _ic[199])).Put("cs", ((V)(1D))).Put("floor", Add(Add(tiles_1408, lanes_1406), shelf_1407)).Put("over", ((V)(string.Concat("<g>", ToStr(Call(atV_42, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)("0 0.6")), ((V)("0 0"))), ((V)(3.4)))), ToStr(rope_1409), "</g>")))).Put("rip", Arr(Arr(((V)((-40D))), ((V)((-10D))), ((V)(9D)), ((V)(3.2)), ((V)(0D))), Arr(((V)(12D)), ((V)(12D)), ((V)(8D)), ((V)(3.6)), ((V)((-1.6)))), Arr(((V)(64D)), ((V)((-4D))), ((V)(7D)), ((V)(2.8)), ((V)((-0.8)))))).Put("gl", ((V)(9D))).V);
return WAT_1388;
return default;
}, 1, "", true);
Set(D_1387, "layers", Arr(NewObj(2).Put("build", Fn((V _arrowThis1441, int _argc1434, V P_1440, V _a1437, V _a1438, V _a1439, V[] _rest1435) => {
V AL_1442 = default;
V o_1443 = default;
AL_1442 = ((V)("#f4f4f0"));
o_1443 = Arr();
InvokeC(Arr(Arr(((V)(56D)), ((V)((-5.6)))), Arr(((V)(56D)), ((V)(5.6))), Arr(((V)(75D)), ((V)((-5.6)))), Arr(((V)(75D)), ((V)(5.6)))), "forEach", ref _ic[201], Fn((V _arrowThis1455, int _argc1444, V _a1446, V _a1447, V _a1448, V _a1449, V[] _rest1445) => {
V x_1452 = default;
V z_1454 = default;
{ V _t1450 = ListOf(_a1446);
{ V _t1451 = GetIdx(_t1450, 0D);
x_1452 = _t1451; }
{ V _t1453 = GetIdx(_t1450, 1D);
z_1454 = _t1453; }
}
return InvokeC(o_1443, "push", ref _ic[200], Call(box_12, V.Undef, x_1452, ((V)((WY_1385 - 0.4))), z_1454, ((V)(1.4)), ((V)(2.2)), ((V)(1.4)), AL_1442, Call(mt_29, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
}, 1, "", true));
InvokeC(o_1443, "push", ref _ic[202], Call(prismZ_16, V.Undef, ((V)((-7D))), ((V)(7D)), Arr(Arr(((V)(53D)), ((V)(16.4))), Arr(((V)(77D)), ((V)(16.4))), Arr(((V)(77D)), ((V)(17.6))), Arr(((V)(62D)), ((V)(17.6))), Arr(((V)(56.6)), ((V)(25.6))), Arr(((V)(54.8)), ((V)(25D)))), AL_1442, Call(mt_29, V.Undef, NewObj(1).Put("shine", ((V)(1D))).V)), Call(prismZ_16, V.Undef, ((V)((-6.3))), ((V)(6.3)), Arr(Arr(((V)(61.8)), ((V)(17.4))), Arr(((V)(76.4)), ((V)(17.4))), Arr(((V)(76.4)), ((V)(19.8))), Arr(((V)(62.8)), ((V)(19.8))), Arr(((V)(57.8)), ((V)(26.8))), Arr(((V)(56.2)), ((V)(25.8)))), ((V)("#f0e9da")), NewObj(2).Put("mat", ((V)("fab"))).Put("soft", ((V)(1D))).V), Call(ball_14, V.Undef, ((V)(58.8)), ((V)(26.2)), ((V)(0D)), ((V)(3.4)), ((V)("#2f86c8")), NewObj(7).Put("mat", ((V)("fab"))).Put("soft", ((V)(1D))).Put("sx", ((V)(0.7))).Put("sy", ((V)(0.75))).Put("sz", ((V)(1.7))).Put("k", ((V)(4D))).Put("n", ((V)(12D))).V));
Invoke(o_1443, "push", Call(cyl_13, V.Undef, ((V)(79D)), ((V)((WY_1385 - 0.4))), ((V)((-19D))), ((V)(0.8)), ((V)(38D)), AL_1442, Call(mt_29, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)), Call(cyl_13, V.Undef, ((V)(79D)), ((V)((WY_1385 + 34D))), ((V)((-19D))), ((V)(17D)), ((V)(5D)), ((V)("#f2ece0")), NewObj(4).Put("mat", ((V)("fab"))).Put("soft", ((V)(1D))).Put("n", ((V)(16D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.2)), ((V)(0D)), ((V)(0.96))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.06))))).V), Call(cyl_13, V.Undef, ((V)(79D)), ((V)((WY_1385 + 38.6))), ((V)((-19D))), ((V)(1.2)), ((V)(1.6)), AL_1442, Call(mt_29, V.Undef, NewObj(1).Put("n", ((V)(8D))).V)), Call(cyl_13, V.Undef, ((V)(68D)), ((V)((WY_1385 - 0.4))), ((V)((-14D))), ((V)(3.6)), ((V)(1.2)), ((V)("#f2ece0")), Call(cer_31, V.Undef, NewObj(1).Put("n", ((V)(14D))).V)), Call(cyl_13, V.Undef, ((V)(68D)), ((V)((WY_1385 + 0.8))), ((V)((-14D))), ((V)(0.6)), ((V)(5D)), AL_1442, Call(mt_29, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(cyl_13, V.Undef, ((V)(68D)), ((V)((WY_1385 + 5.8))), ((V)((-14D))), ((V)(4D)), ((V)(0.8)), AL_1442, Call(mt_29, V.Undef, NewObj(1).Put("n", ((V)(14D))).V)));
return o_1443;
return default;
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis1464, int _argc1456, V p_1462, V s_1463, V _a1460, V _a1461, V[] _rest1457) => {
V W_1465 = default;
double k_1466 = 0;
V back_1467 = default;
W_1465 = Call(mkW_1389, V.Undef, p_1462);
k_1466 = ((ToNum(CallT(p_1462, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))).Get(1)) - ToNum(CallT(p_1462, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D))).Get(1))) / ToNum(GetC(X_9, "CA", ref _ic[203])));
back_1467 = ((V)(string.Concat(string.Concat("<path d=\"", ToStr(Call(quad_56, V.Undef, p_1462, Arr(((V)((-IX_1381))), ((V)(CY_1384)), ((V)((-IZ_1382)))), Arr(((V)(IX_1381)), ((V)(CY_1384)), ((V)((-IZ_1382)))), Arr(((V)(IX_1381)), ((V)((WY_1385 - 0.5))), ((V)((-IZ_1382)))), Arr(((V)((-IX_1381))), ((V)((WY_1385 - 0.5))), ((V)((-IZ_1382)))))), "\" fill=\"#d9eef2\"/><g transform=\"", ToStr(Call(plane_23, V.Undef, p_1462, ((V)(((-IZ_1382) + 0.05))), ((V)((CY_1384 - 0.6))), ((V)((-IX_1381))))), "\"><rect x=\"0\" y=\"0\" width=\"", NumStr((2D * IX_1381)), "\" height=\"2.6\" fill=\"url(#k7mos)\"/></g>"), string.Concat("<path d=\"", ToStr(Call(quad_56, V.Undef, p_1462, Arr(((V)((-IX_1381))), ((V)(CY_1384)), ((V)((-IZ_1382)))), Arr(((V)((-IX_1381))), ((V)(CY_1384)), ((V)(IZ_1382))), Arr(((V)((-IX_1381))), ((V)((WY_1385 - 0.5))), ((V)(IZ_1382))), Arr(((V)((-IX_1381))), ((V)((WY_1385 - 0.5))), ((V)((-IZ_1382)))))), "\" fill=\"#c3dfe6\"/><g transform=\"", ToStr(Call(planeX_24, V.Undef, p_1462, ((V)(((-IX_1381) + 0.05))), ((V)((CY_1384 - 0.6))), ((V)((-IZ_1382))))), "\"><rect x=\"0\" y=\"0\" width=\"", NumStr((2D * IZ_1382)), "\" height=\"2.6\" fill=\"url(#k7mos)\"/></g>"))));
return ((V)(JsStrBuf.Begin().S(string.Concat("<g clip-path=\"url(#k7rim)\">", ToStr(back_1467), "</g>")).V(GetC(W_1465, "svg", ref _ic[204])).V(s_1463).V(InvokeC(Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis1475, int _argc1468, V i_1474, V _a1471, V _a1472, V _a1473, V[] _rest1469) => {
double a0_1476 = 0;
double a1_1477 = 0;
V A_1478 = default;
V Bq_1479 = default;
V T_1480 = default;
if (NumTruthy((ToNum(i_1474) % 2D))) {
return ((V)(""));
}
a0_1476 = (((ToNum(i_1474) / 8D) * 2D) * PI_34);
a1_1477 = (a0_1476 + (PI_34 / 4D));
A_1478 = Call(p_1462, V.Undef, ((V)((79D + (16.6 * FdLibm.Cos(a0_1476))))), ((V)((WY_1385 + 34.2))), ((V)(((-19D) + (16.6 * FdLibm.Sin(a0_1476))))));
Bq_1479 = Call(p_1462, V.Undef, ((V)((79D + (16.6 * FdLibm.Cos(a1_1477))))), ((V)((WY_1385 + 34.2))), ((V)(((-19D) + (16.6 * FdLibm.Sin(a1_1477))))));
T_1480 = Call(p_1462, V.Undef, ((V)(79D)), ((V)((WY_1385 + 39D))), ((V)((-19D))));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(P2_21, V.Undef, T_1480)), "L", ToStr(Call(P2_21, V.Undef, A_1478)), "L", ToStr(Call(P2_21, V.Undef, Bq_1479)), "Z\" fill=\"#2f86c8\" opacity=\"0.85\"/>")));
return default;
}, 1, "", true)), "join", ref _ic[205], ((V)("")))).V(Call(Fn((V _arrowThis1487, int _argc1481, V _a1483, V _a1484, V _a1485, V _a1486, V[] _rest1482) => {
V q_1488 = default;
q_1488 = Call(p_1462, V.Undef, ((V)(68D)), ((V)((WY_1385 + 6.6))), ((V)((-14D))));
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, q_1488)), ") scale(", ToStr(Call(n4_20, V.Undef, ((V)(k_1466)))), ")\"><path d=\"M-1.6 -5H1.6L1.1 0H-1.1Z\" fill=\"#8fe0f0\" opacity=\"0.8\"/><path d=\"M-1.4 -3.4H1.4L1.1 0H-1.1Z\" fill=\"#ff9a3a\"/><circle cx=\"1.4\" cy=\"-5\" r=\"0.9\" fill=\"#ffd23a\"/></g>")));
return default;
}, 0, "", true), V.Undef)).End()));
return default;
}, 2, "wrap", true)).V));
Set(D_1387, "fx", Fn((V _arrowThis1496, int _argc1489, V c_1495, V _a1492, V _a1493, V _a1494, V[] _rest1490) => {
V p_1497 = default;
V k_1498 = default;
V W_1499 = default;
JsStrBuf f_1500 = null;
V defs_1501 = default;
p_1497 = GetC(c_1495, "p", ref _ic[206]);
k_1498 = GetC(c_1495, "k", ref _ic[207]);
W_1499 = Call(mkW_1389, V.Undef, p_1497);
f_1500 = new JsStrBuf("");
defs_1501 = ((V)(JsStrBuf.Begin().V(Add(Add(WDEF_69, FDEF_72), GetC(W_1499, "defs", ref _ic[208]))).S(string.Concat("<clipPath id=\"k7rim\"><path d=\"", ToStr(Call(sp_55, V.Undef, p_1497, Call(rrPts_52, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(IX_1381)), ((V)(IZ_1382)), ((V)(1.5))), ((V)(CY_1384)))), "\"/></clipPath>")).S(string.Concat("<pattern id=\"k7mos\" width=\"2.6\" height=\"2.6\" patternUnits=\"userSpaceOnUse\"><rect width=\"2.6\" height=\"2.6\" fill=\"#1f6fb0\"/><rect x=\"0.15\" y=\"0.15\" width=\"1.1\" height=\"1.1\" fill=\"#2f8fd0\"/><rect x=\"1.35\" y=\"1.35\" width=\"1.1\" height=\"1.1\" fill=\"#4fb0e8\"/><rect x=\"1.35\" y=\"0.15\" width=\"1.1\" height=\"1.1\" fill=\"#1a5f9a\"/></pattern>", "")).S(string.Concat("<pattern id=\"k7tile\" width=\"6\" height=\"6\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0H6M0 0V6\" stroke=\"#ffffff\" stroke-width=\"0.4\"/></pattern>", "")).End()));
InvokeC(Arr(Arr(((V)((-60D))), ((V)((-8D)))), Arr(((V)((-20D))), ((V)(10D))), Arr(((V)(20D)), ((V)((-14D)))), Arr(((V)(52D)), ((V)(6D))), Arr(((V)((-40D))), ((V)(14D)))), "forEach", ref _ic[209], Fn((V _arrowThis1514, int _argc1502, V _a1504, V i_1508, V _a1506, V _a1507, V[] _rest1503) => {
V x_1511 = default;
V z_1513 = default;
{ V _t1509 = ListOf(_a1504);
{ V _t1510 = GetIdx(_t1509, 0D);
x_1511 = _t1510; }
{ V _t1512 = GetIdx(_t1509, 1D);
z_1513 = _t1512; }
}
return ((V)(f_1500.V(Call(smoke_77, V.Undef, Call(p_1497, V.Undef, x_1511, ((V)(WY_1385)), z_1513), k_1498, NewObj(10).Put("seed", ((V)(JsStrBuf.Begin().S("st").V(i_1508).End()))).Put("n", ((V)(3D))).Put("H", ((V)(26D))).Put("col", ((V)("#ffffff"))).Put("op", ((V)(0.32))).Put("d", ((V)((5D + (ToNum(i_1508) * 0.6))))).Put("r0", ((V)(2D))).Put("r1", ((V)(8D))).Put("drift", ((V)(10D))).Put("b", ((V)((-ToNum(i_1508))))).V)).Str));
}, 2, "", true));
InvokeC(Arr(((V)((-72D))), ((V)((-62D)))), "forEach", ref _ic[213], Fn((V _arrowThis1522, int _argc1515, V x_1521, V _a1518, V _a1519, V _a1520, V[] _rest1516) => {
return ((V)(f_1500.V(Call(tube_60, V.Undef, InvokeC(InvokeC(Call(curve_61, V.Undef, Arr(x_1521, ((V)((CY_1384 + 0.5))), ((V)((IZ_1382 + 6D)))), Arr(x_1521, ((V)((CY_1384 + 14D))), ((V)((IZ_1382 + 6D)))), Arr(x_1521, ((V)((CY_1384 + 10D))), ((V)((IZ_1382 - 1D)))), ((V)(8D))), "concat", ref _ic[211], InvokeC(Call(curve_61, V.Undef, Arr(x_1521, ((V)((CY_1384 + 10D))), ((V)((IZ_1382 - 1D)))), Arr(x_1521, ((V)((CY_1384 + 6D))), ((V)((IZ_1382 - 4D)))), Arr(x_1521, ((V)(4D)), ((V)((IZ_1382 - 4D)))), ((V)(5D))), "slice", ref _ic[210], ((V)(1D)))), "map", ref _ic[212], Fn((V _arrowThis1530, int _argc1523, V q_1529, V _a1526, V _a1527, V _a1528, V[] _rest1524) => {
return CallSpread(p_1497, V.Undef, new ArrBuilder().Spread(q_1529).V);
}, 1, "", true)), ((V)(1.5)), k_1498, ((V)("#cfd6dc")))).Str));
}, 1, "", true));
return NewObj(3).Put("defs", defs_1501).Put("front", ((V)(f_1500.Str))).Put("bb", Call(bbOf_28, V.Undef, Arr(Call(p_1497, V.Undef, ((V)((-HX_1379))), ((V)(0D)), ((V)((-HZ_1380)))), Call(p_1497, V.Undef, ((V)(HX_1379)), ((V)(0D)), ((V)(HZ_1380))), Call(p_1497, V.Undef, ((V)((-HX_1379))), ((V)(CY_1384)), ((V)(HZ_1380))), Call(p_1497, V.Undef, ((V)(HX_1379)), ((V)(CY_1384)), ((V)((-HZ_1380)))), Call(p_1497, V.Undef, ((V)((-HX_1379))), ((V)(50D)), ((V)((-HZ_1380)))), Call(p_1497, V.Undef, ((V)(HX_1379)), ((V)(46D)), ((V)((-HZ_1380)))), Call(p_1497, V.Undef, ((V)((-72D))), ((V)((CY_1384 + 15D))), ((V)((IZ_1382 + 6D))))), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_1387;
return default;
}, 1, "", true));
Set(N_33, "lagoon", Fn((V _arrowThis1538, int _argc1531, V S_1537, V _a1534, V _a1535, V _a1536, V[] _rest1532) => {
double IX_1539 = 0;
double IZ0_1540 = 0;
double IZ1_1541 = 0;
double H_1542 = 0;
double WY_1543 = 0;
V ST_1544 = default;
V ST2_1545 = default;
V ROCK_1546 = default;
V TEAK_1547 = default;
V LIME_1548 = default;
V D_1549 = default;
V WAT_1550 = default;
V SH_1551 = default;
V mkW_1552 = default;
IX_1539 = 90D;
IZ0_1540 = (-52D);
IZ1_1541 = 55D;
H_1542 = 30D;
WY_1543 = 29.3;
ST_1544 = ((V)("#3d434a"));
ST2_1545 = ((V)("#4a5058"));
ROCK_1546 = Arr(((V)("#5f5a52")), ((V)("#6e685e")), ((V)("#585248")), ((V)("#7a7266")));
TEAK_1547 = ((V)("#8a5a34"));
LIME_1548 = ((V)("#e9e1d0"));
D_1549 = NewObj(3).Put("w", ((V)(214D))).Put("d", ((V)(124D))).Put("seats", Arr(NewObj(3).Put("x", ((V)(34D))).Put("z", ((V)((-26D)))).Put("h", ((V)((WY_1543 + 1.4)))).V, NewObj(3).Put("x", ((V)(50D))).Put("z", ((V)((-26D)))).Put("h", ((V)((WY_1543 + 1.4)))).V, NewObj(3).Put("x", ((V)(66D))).Put("z", ((V)((-26D)))).Put("h", ((V)((WY_1543 + 1.4)))).V, NewObj(3).Put("x", ((V)((-10D)))).Put("z", ((V)(20D))).Put("h", ((V)(WY_1543))).V, NewObj(3).Put("x", ((V)(20D))).Put("z", ((V)(30D))).Put("h", ((V)(WY_1543))).V)).V;
Set(D_1549, "build", Fn((V _arrowThis1560, int _argc1553, V P_1559, V _a1556, V _a1557, V _a1558, V[] _rest1554) => {
return Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(((2D * IX_1539) + 12D))), ((V)(2D)), ((V)(((IZ1_1541 - IZ0_1540) + 6D))), ((V)("#24303a")), Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((IZ0_1540 - 3D))), ((V)(((2D * IX_1539) + 12D))), ((V)(H_1542)), ((V)(6D)), ST_1544, Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)), Call(box_12, V.Undef, ((V)(((-IX_1539) - 3D))), ((V)(0D)), ((V)(1.5)), ((V)(6D)), ((V)(H_1542)), ((V)(((IZ1_1541 - IZ0_1540) + 3D))), ST_1544, Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)), Call(box_12, V.Undef, ((V)((IX_1539 + 3D))), ((V)(0D)), ((V)(1.5)), ((V)(6D)), ((V)((H_1542 - 0.9))), ((V)(((IZ1_1541 - IZ0_1540) + 3D))), ((V)("#2c3238")), Call(cer_31, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(box_12, V.Undef, ((V)((IX_1539 + 12D))), ((V)(0D)), ((V)(1.5)), ((V)(12D)), ((V)(9D)), ((V)(((IZ1_1541 - IZ0_1540) + 9D))), ST2_1545, Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((IZ1_1541 + 1.5))), ((V)(((2D * IX_1539) + 12D))), ((V)(1.8)), ((V)(3D)), ((V)("#1c2026")), Call(mt_29, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(box_12, V.Undef, ((V)(((-IX_1539) - 3D))), ((V)(H_1542)), ((V)(1.5)), ((V)(7D)), ((V)(1.4)), ((V)(((IZ1_1541 - IZ0_1540) + 4D))), ((V)("#5a6068")), Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(H_1542)), ((V)((IZ0_1540 - 3D))), ((V)(((2D * IX_1539) + 12D))), ((V)(1.4)), ((V)(7D)), ((V)("#5a6068")), Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)));
}, 1, "", true));
WAT_1550 = V.Null;
SH_1551 = NewObj(1).Put("pts", Arr(Arr(((V)((-IX_1539))), ((V)(IZ0_1540))), Arr(((V)((IX_1539 + 6D))), ((V)(IZ0_1540))), Arr(((V)((IX_1539 + 6D))), ((V)(IZ1_1541))), Arr(((V)((-IX_1539))), ((V)(IZ1_1541))))).V;
mkW_1552 = Fn((V _arrowThis1568, int _argc1561, V p_1567, V _a1564, V _a1565, V _a1566, V[] _rest1562) => {
V floor_1569 = default;
if (Truthy(WAT_1550)) {
return WAT_1550;
}
floor_1569 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"", NumStr((-IX_1539)), "\" y=\"", NumStr(IZ0_1540), "\" width=\"", NumStr(((2D * IX_1539) + 6D)), "\" height=\"", NumStr((IZ1_1541 - IZ0_1540)), "\" fill=\"url(#k7lg)\" opacity=\"0.4\"/><rect x=\"18\" y=\"", NumStr(IZ0_1540), "\" width=\"64\" height=\"16\" fill=\"#1a4a5a\" opacity=\"0.5\"/>", ToStr(InvokeC(InvokeC(Arr(((V)(34D)), ((V)(50D)), ((V)(66D))), "map", ref _ic[214], Fn((V _arrowThis1577, int _argc1570, V x_1576, V _a1573, V _a1574, V _a1575, V[] _rest1571) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Add(x_1576, ((V)(1D)))), "\" cy=\"-24\" rx=\"4.6\" ry=\"4.6\" fill=\"#0a3a4a\" opacity=\"0.55\"/>")));
}, 1, "", true)), "join", ref _ic[215], ((V)("")))))).V(InvokeC(InvokeC(Arr(((V)((-40D))), ((V)(0D)), ((V)(40D))), "map", ref _ic[216], Fn((V _arrowThis1585, int _argc1578, V x_1584, V _a1581, V _a1582, V _a1583, V[] _rest1579) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(x_1584), "\" cy=\"", NumStr((IZ0_1540 + 3D)), "\" rx=\"7\" ry=\"2.4\" fill=\"#d8fbff\" opacity=\"0.6\" filter=\"url(#w7m)\"/>")));
}, 1, "", true)), "join", ref _ic[217], ((V)("")))).End()));
WAT_1550 = Call(water_68, V.Undef, p_1567, NewObj(9).Put("sh", SH_1551).Put("y", ((V)(WY_1543))).Put("rim", NewObj(1).Put("p3", Arr(Arr(((V)((-IX_1539))), ((V)((H_1542 + 1.4))), ((V)(IZ0_1540))), Arr(((V)((IX_1539 + 6D))), ((V)((H_1542 + 1.4))), ((V)(IZ0_1540))), Arr(((V)((IX_1539 + 6D))), ((V)(WY_1543)), ((V)(IZ0_1540))), Arr(((V)((IX_1539 + 6D))), ((V)(WY_1543)), ((V)(IZ1_1541))), Arr(((V)((-IX_1539))), ((V)((WY_1543 + 0.5))), ((V)(IZ1_1541))), Arr(((V)((-IX_1539))), ((V)((H_1542 + 1.4))), ((V)((IZ1_1541 - 1D)))))).V).Put("pal", GetC(WP_63, "lagoon", ref _ic[218])).Put("cs", ((V)(1.2))).Put("floor", floor_1569).Put("flow", ((V)(1D))).Put("rip", Arr(Arr(((V)((-64D))), ((V)((-30D))), ((V)(12D)), ((V)(1.5)), ((V)(0D))), Arr(((V)((-58D))), ((V)((-28D))), ((V)(10D)), ((V)(1.8)), ((V)((-0.6)))), Arr(((V)((-70D))), ((V)((-26D))), ((V)(8D)), ((V)(1.3)), ((V)((-0.3)))), Arr(((V)(34D)), ((V)((-26D))), ((V)(9D)), ((V)(3D)), ((V)((-0.4)))), Arr(((V)(50D)), ((V)((-26D))), ((V)(9D)), ((V)(3.2)), ((V)((-1.4)))), Arr(((V)(66D)), ((V)((-26D))), ((V)(9D)), ((V)(2.8)), ((V)((-2.2)))), Arr(((V)(42D)), ((V)((-22D))), ((V)(6D)), ((V)(3D)), ((V)((-1D)))), Arr(((V)((-6D))), ((V)(18D)), ((V)(9D)), ((V)(3.4)), ((V)((-2D)))))).Put("gl", ((V)(10D))).V);
return WAT_1550;
return default;
}, 1, "", true);
Set(D_1549, "layers", Arr(NewObj(2).Put("build", Fn((V _arrowThis1593, int _argc1586, V P_1592, V _a1589, V _a1590, V _a1591, V[] _rest1587) => {
V o_1594 = default;
V RR_1595 = default;
o_1594 = Arr();
RR_1595 = Call(rng_19, V.Undef, ((V)("grot")));
InvokeC(Arr(Arr(((V)((-72D))), ((V)(0D)), ((V)((-40D))), ((V)(22D)), ((V)(1.3)), GetIdx(ROCK_1546, 0D)), Arr(((V)((-52D))), ((V)(6D)), ((V)((-46D))), ((V)(17D)), ((V)(1.2)), GetIdx(ROCK_1546, 1D)), Arr(((V)((-84D))), ((V)(0D)), ((V)((-22D))), ((V)(13D)), ((V)(1.1)), GetIdx(ROCK_1546, 2D)), Arr(((V)((-64D))), ((V)(28D)), ((V)((-44D))), ((V)(14D)), ((V)(0.95)), GetIdx(ROCK_1546, 3D)), Arr(((V)((-80D))), ((V)(22D)), ((V)((-34D))), ((V)(10D)), ((V)(1D)), GetIdx(ROCK_1546, 1D)), Arr(((V)((-44D))), ((V)(22D)), ((V)((-48D))), ((V)(9D)), ((V)(1D)), GetIdx(ROCK_1546, 2D)), Arr(((V)((-60D))), ((V)(44D)), ((V)((-46D))), ((V)(9D)), ((V)(0.8)), GetIdx(ROCK_1546, 0D))), "forEach", ref _ic[220], Fn((V _arrowThis1615, int _argc1596, V _a1598, V _a1599, V _a1600, V _a1601, V[] _rest1597) => {
V x_1604 = default;
V y_1606 = default;
V z_1608 = default;
V r_1610 = default;
V sy_1612 = default;
V c2_1614 = default;
{ V _t1602 = ListOf(_a1598);
{ V _t1603 = GetIdx(_t1602, 0D);
x_1604 = _t1603; }
{ V _t1605 = GetIdx(_t1602, 1D);
y_1606 = _t1605; }
{ V _t1607 = GetIdx(_t1602, 2D);
z_1608 = _t1607; }
{ V _t1609 = GetIdx(_t1602, 3D);
r_1610 = _t1609; }
{ V _t1611 = GetIdx(_t1602, 4D);
sy_1612 = _t1611; }
{ V _t1613 = GetIdx(_t1602, 5D);
c2_1614 = _t1613; }
}
return InvokeC(o_1594, "push", ref _ic[219], Call(ball_14, V.Undef, x_1604, ((V)(Max(ToNum(y_1606), (WY_1543 - ((ToNum(r_1610) * ToNum(sy_1612)) * 0.4))))), z_1608, r_1610, c2_1614, Call(pt_32, V.Undef, NewObj(5).Put("sx", ((V)(1.15))).Put("sy", sy_1612).Put("k", ((V)(5D))).Put("n", ((V)(12D))).Put("yaw", ((V)((ToNum(Call(RR_1595, V.Undef)) * 3D)))).V)));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-66D))), ((V)(50D)), ((V)((-46D))), ((V)(9D))), Arr(((V)((-84D))), ((V)(31D)), ((V)((-30D))), ((V)(6D))), Arr(((V)((-46D))), ((V)(31D)), ((V)((-46D))), ((V)(6D)))), "forEach", ref _ic[222], Fn((V _arrowThis1631, int _argc1616, V _a1618, V _a1619, V _a1620, V _a1621, V[] _rest1617) => {
V x_1624 = default;
V y_1626 = default;
V z_1628 = default;
V r_1630 = default;
{ V _t1622 = ListOf(_a1618);
{ V _t1623 = GetIdx(_t1622, 0D);
x_1624 = _t1623; }
{ V _t1625 = GetIdx(_t1622, 1D);
y_1626 = _t1625; }
{ V _t1627 = GetIdx(_t1622, 2D);
z_1628 = _t1627; }
{ V _t1629 = GetIdx(_t1622, 3D);
r_1630 = _t1629; }
}
return InvokeC(o_1594, "push", ref _ic[221], Call(ball_14, V.Undef, x_1624, y_1626, z_1628, r_1630, ((V)("#4f8a3a")), Call(pt_32, V.Undef, NewObj(5).Put("sx", ((V)(1.3))).Put("sy", ((V)(0.32))).Put("k", ((V)(3D))).Put("n", ((V)(10D))).Put("soft", ((V)(1D))).V)));
}, 1, "", true));
InvokeC(o_1594, "push", ref _ic[223], Call(box_12, V.Undef, ((V)(50D)), ((V)((WY_1543 - 0.5))), ((V)((-42D))), ((V)(64D)), ((V)(11D)), ((V)(12D)), LIME_1548, Call(cer_31, V.Undef, NewObj(1).Put("r", ((V)(1.5))).V)), Call(box_12, V.Undef, ((V)(50D)), ((V)((WY_1543 + 10.5))), ((V)((-41D))), ((V)(70D)), ((V)(2.4)), ((V)(16D)), TEAK_1547, Call(wd_30, V.Undef, NewObj(1).Put("r", ((V)(1.2))).V)));
InvokeC(Arr(((V)(34D)), ((V)(50D)), ((V)(66D))), "forEach", ref _ic[225], Fn((V _arrowThis1639, int _argc1632, V x_1638, V _a1635, V _a1636, V _a1637, V[] _rest1633) => {
return InvokeC(o_1594, "push", ref _ic[224], Call(cyl_13, V.Undef, x_1638, ((V)((WY_1543 - 0.6))), ((V)((-26D))), ((V)(4.8)), ((V)(2.4)), ((V)("#2fa8b8")), Call(cer_31, V.Undef, NewObj(3).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(1.6)), ((V)(0D)), ((V)(1D))), Arr(((V)(2.4)), ((V)(0D)), ((V)(0.84))))).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, x_1638, ((V)((WY_1543 + 1.7))), ((V)((-26D))), ((V)(3.9)), ((V)(1D)), ((V)("#f4efe6")), NewObj(4).Put("mat", ((V)("fab"))).Put("soft", ((V)(1D))).Put("n", ((V)(18D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0.6)), ((V)(0D)), ((V)(1D))), Arr(((V)(1D)), ((V)(0D)), ((V)(0.8))))).V));
}, 1, "", true));
return o_1594;
return default;
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis1648, int _argc1640, V p_1646, V s_1647, V _a1644, V _a1645, V[] _rest1641) => {
return Add(GetC(Call(mkW_1552, V.Undef, p_1646), "svg", ref _ic[226]), s_1647);
}, 2, "wrap", true)).V));
Set(D_1549, "fx", Fn((V _arrowThis1656, int _argc1649, V c_1655, V _a1652, V _a1653, V _a1654, V[] _rest1650) => {
V p_1657 = default;
V k_1658 = default;
V W_1659 = default;
JsStrBuf f_1660 = null;
V un_1661 = default;
JsStrBuf defs_1662 = null;
V drink_1663 = default;
p_1657 = GetC(c_1655, "p", ref _ic[227]);
k_1658 = GetC(c_1655, "k", ref _ic[228]);
W_1659 = Call(mkW_1552, V.Undef, p_1657);
f_1660 = new JsStrBuf("");
un_1661 = ((V)(""));
defs_1662 = JsStrBuf.Local(JsStrBuf.Begin().V(Add(Add(Add(Add(WDEF_69, GetC(W_1659, "defs", ref _ic[229])), Call(L_47, V.Undef, ((V)("k7lg")), Arr(Arr(((V)(0D)), ((V)("#0a4a62"))), Arr(((V)(1D)), ((V)("#2ad0e8")))))), Call(L_47, V.Undef, ((V)("k7gw")), Arr(Arr(((V)(0D)), ((V)("#5fe0f0")), ((V)(0.5))), Arr(((V)(0.25)), ((V)("#2ab4d0")), ((V)(0.62))), Arr(((V)(1D)), ((V)("#06506a")), ((V)(0.88)))))), Call(L_47, V.Undef, ((V)("k7gl")), Arr(Arr(((V)(0D)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.48)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.5)), ((V)("#ffffff")), ((V)(0.5))), Arr(((V)(0.56)), ((V)("#ffffff")), ((V)(0.06))), Arr(((V)(0.62)), ((V)("#ffffff")), ((V)(0.25))), Arr(((V)(0.66)), ((V)("#ffffff")), ((V)(0D)))), ((V)("x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0.6\""))))).S(string.Concat("<pattern id=\"k7ray\" width=\"18\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(WY_1543)))), "\" patternUnits=\"userSpaceOnUse\"><path d=\"M3 0Q6 ", ToStr(Call(f1_17, V.Undef, ((V)((WY_1543 * 0.5))))), " 2 ", ToStr(Call(f1_17, V.Undef, ((V)(WY_1543)))), "M11 0Q8 ", ToStr(Call(f1_17, V.Undef, ((V)((WY_1543 * 0.4))))), " 13 ", ToStr(Call(f1_17, V.Undef, ((V)(WY_1543)))), "\" stroke=\"#d8fbff\" stroke-width=\"1.6\" fill=\"none\" opacity=\"0.45\"/><animateTransform attributeName=\"patternTransform\" type=\"translate\" values=\"0 0;18 0\" dur=\"5s\" repeatCount=\"indefinite\"/></pattern>")).End());
{
JsStrBuf g_1664 = null;
V RR_1665 = default;
g_1664 = new JsStrBuf(string.Concat(string.Concat("<rect x=\"0\" y=\"0\" width=\"", NumStr(((2D * IX_1539) + 6D)), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(WY_1543)))), "\" fill=\"url(#k7gw)\"/><rect x=\"0\" y=\"0\" width=\"", NumStr(((2D * IX_1539) + 6D)), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(WY_1543)))), "\" fill=\"url(#k7ray)\"/>"), string.Concat("<path d=\"M0 0.4Q20 -0.6 40 0.4T80 0.4T120 0.4T160 0.4T200 0.4\" stroke=\"#ffffff\" stroke-width=\"0.8\" fill=\"none\" opacity=\"0.8\">", ToStr(Call(atV_42, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)("-20 0")), ((V)("0 0"))), ((V)(4D)))), "</path>")));
RR_1665 = Call(rng_19, V.Undef, ((V)("bub")));
Call(rep_18, V.Undef, ((V)(14D)), Fn((V _arrowThis1673, int _argc1666, V i_1672, V _a1669, V _a1670, V _a1671, V[] _rest1667) => {
double x_1674 = 0;
double d_1675 = 0;
double b_1676 = 0;
x_1674 = (8D + (ToNum(Call(RR_1665, V.Undef)) * ((2D * IX_1539) - 10D)));
d_1675 = (3D + (ToNum(Call(RR_1665, V.Undef)) * 3D));
b_1676 = ((-ToNum(Call(RR_1665, V.Undef))) * d_1675);
g_1664.S(string.Concat("<circle cx=\"", ToStr(Call(f1_17, V.Undef, ((V)(x_1674)))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)(WY_1543)))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.5 + (ToNum(Call(RR_1665, V.Undef)) * 0.8)))))), "\" fill=\"none\" stroke=\"#e8fdff\" stroke-width=\"0.3\"><animate attributeName=\"cy\" values=\"", ToStr(Call(f1_17, V.Undef, ((V)((WY_1543 - 1D))))), ";1\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_1675)))), "s\"", ToStr(Call(B_39, V.Undef, ((V)(b_1676)))), " repeatCount=\"indefinite\"/><animate attributeName=\"cx\" values=\"", ToStr(Call(f1_17, V.Undef, ((V)(x_1674)))), ";", ToStr(Call(f1_17, V.Undef, ((V)((x_1674 + 2D))))), ";", ToStr(Call(f1_17, V.Undef, ((V)((x_1674 - 1D))))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_1675)))), "s\"", ToStr(Call(B_39, V.Undef, ((V)(b_1676)))), " repeatCount=\"indefinite\"/></circle>"));
return default;
}, 1, "", true));
g_1664.S(string.Concat("<rect x=\"0\" y=\"", ToStr(Call(f1_17, V.Undef, ((V)((WY_1543 - 1.6))))), "\" width=\"", NumStr(((2D * IX_1539) + 6D)), "\" height=\"1.2\" fill=\"#8af6ff\" opacity=\"0.9\"/><rect x=\"0\" y=\"0\" width=\"", NumStr(((2D * IX_1539) + 6D)), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(WY_1543)))), "\" fill=\"url(#k7gl)\"/><rect x=\"0\" y=\"0\" width=\"", NumStr(((2D * IX_1539) + 6D)), "\" height=\"", ToStr(Call(f1_17, V.Undef, ((V)(WY_1543)))), "\" fill=\"none\" stroke=\"#e8fbff\" stroke-width=\"0.5\" opacity=\"0.6\"/>"));
f_1660.S(string.Concat("<g transform=\"", ToStr(Call(plane_23, V.Undef, p_1657, ((V)((IZ1_1541 + 0.2))), ((V)(WY_1543)), ((V)((-IX_1539))))), "\">", g_1664.Str, "</g>")).S(string.Concat("<path d=\"", ToStr(Call(quad_56, V.Undef, p_1657, Arr(((V)(((-IX_1539) - 6D))), ((V)((WY_1543 + 0.5))), ((V)((IZ1_1541 + 0.3)))), Arr(((V)((IX_1539 + 6D))), ((V)((WY_1543 + 0.5))), ((V)((IZ1_1541 + 0.3)))), Arr(((V)((IX_1539 + 6D))), ((V)((WY_1543 - 0.6))), ((V)((IZ1_1541 + 0.3)))), Arr(((V)(((-IX_1539) - 6D))), ((V)((WY_1543 - 0.6))), ((V)((IZ1_1541 + 0.3)))))), "\" fill=\"#cfd6dc\"/>"));
}
{
V zs_1677 = default;
V T_1678 = default;
zs_1677 = Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis1686, int _argc1679, V i_1685, V _a1682, V _a1683, V _a1684, V[] _rest1680) => {
return ((V)(((IZ0_1540 + 2D) + ((ToNum(i_1685) * ((IZ1_1541 - IZ0_1540) - 4D)) / 8D))));
}, 1, "", true));
f_1660.V(Call(fall_70, V.Undef, p_1657, k_1658, InvokeC(zs_1677, "map", ref _ic[230], FnTup((V _arrowThis1694, int _argc1687, V z_1693, V _a1690, V _a1691, V _a1692, V[] _rest1688) => {
return new Tup(((V)((IX_1539 + 6D))), ((V)(WY_1543)), z_1693);
}, 1, "", true)), InvokeC(zs_1677, "map", ref _ic[231], FnTup((V _arrowThis1702, int _argc1695, V z_1701, V _a1698, V _a1699, V _a1700, V[] _rest1696) => {
return new Tup(((V)((IX_1539 + 6.6))), ((V)(20D)), z_1701);
}, 1, "", true)), InvokeC(zs_1677, "map", ref _ic[232], FnTup((V _arrowThis1710, int _argc1703, V z_1709, V _a1706, V _a1707, V _a1708, V[] _rest1704) => {
return new Tup(((V)((IX_1539 + 8D))), ((V)(9D)), z_1709);
}, 1, "", true)), NewObj(3).Put("streaks", ((V)(22D))).Put("mist", ((V)(0D))).Put("op", ((V)(0.65))).V));
T_1678 = Call(water_68, V.Undef, p_1657, NewObj(6).Put("sh", NewObj(1).Put("pts", Arr(Arr(((V)((IX_1539 + 7D))), ((V)((IZ0_1540 - 2D)))), Arr(((V)((IX_1539 + 17D))), ((V)((IZ0_1540 - 2D)))), Arr(((V)((IX_1539 + 17D))), ((V)((IZ1_1541 + 4D)))), Arr(((V)((IX_1539 + 7D))), ((V)((IZ1_1541 + 4D)))))).V).Put("y", ((V)(8.6))).Put("pal", GetC(WP_63, "lagoon", ref _ic[233])).Put("flow", ((V)(1D))).Put("gl", ((V)(3D))).Put("wave", ((V)(0.7))).V);
defs_1662.V(GetC(T_1678, "defs", ref _ic[234]));
f_1660.V(GetC(T_1678, "svg", ref _ic[235]));
}
{
Tup cq_1711 = default;
V xs_1712 = default;
cq_1711 = CallT(p_1657, V.Undef, ((V)((-62D))), ((V)(36D)), ((V)((-27D))));
f_1660.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, cq_1711.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, cq_1711.Get(1))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((11D * ToNum(k_1658)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((8D * ToNum(k_1658)))))), "\" fill=\"#1a1612\" opacity=\"0.92\"/><ellipse cx=\"", ToStr(Call(f1_17, V.Undef, cq_1711.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, Add(cq_1711.Get(1), ((V)((3D * ToNum(k_1658))))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((8D * ToNum(k_1658)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((4D * ToNum(k_1658)))))), "\" fill=\"#2a8aa0\" opacity=\"0.5\"/>"));
xs_1712 = Arr(((V)((-74D))), ((V)((-68D))), ((V)((-62D))), ((V)((-56D))), ((V)((-50D))));
f_1660.V(Call(fall_70, V.Undef, p_1657, k_1658, InvokeC(xs_1712, "map", ref _ic[236], FnTup((V _arrowThis1720, int _argc1713, V x_1719, V _a1716, V _a1717, V _a1718, V[] _rest1714) => {
return new Tup(x_1719, ((V)(50D)), ((V)((-32D))));
}, 1, "", true)), InvokeC(xs_1712, "map", ref _ic[237], FnTup((V _arrowThis1728, int _argc1721, V x_1727, V _a1724, V _a1725, V _a1726, V[] _rest1722) => {
return new Tup(x_1727, ((V)(44D)), ((V)((-24D))));
}, 1, "", true)), InvokeC(xs_1712, "map", ref _ic[238], FnTup((V _arrowThis1736, int _argc1729, V x_1735, V _a1732, V _a1733, V _a1734, V[] _rest1730) => {
return new Tup(x_1735, ((V)((WY_1543 + 0.4))), ((V)((-20D))));
}, 1, "", true)), NewObj(2).Put("mw", ((V)(22D))).Put("op", ((V)(0.7))).V));
}
InvokeC(Arr(Arr(((V)((-66D))), ((V)(54D)), ((V)((-46D))), ((V)(0D))), Arr(((V)((-86D))), ((V)(34D)), ((V)((-30D))), ((V)(1D))), Arr(((V)((-46D))), ((V)(34D)), ((V)((-48D))), ((V)(2D)))), "forEach", ref _ic[240], Fn((V _arrowThis1752, int _argc1737, V _a1739, V _a1740, V _a1741, V _a1742, V[] _rest1738) => {
V q_1753 = default;
V x_1745 = default;
V y_1747 = default;
V z_1749 = default;
V i_1751 = default;
{ V _t1743 = ListOf(_a1739);
{ V _t1744 = GetIdx(_t1743, 0D);
x_1745 = _t1744; }
{ V _t1746 = GetIdx(_t1743, 1D);
y_1747 = _t1746; }
{ V _t1748 = GetIdx(_t1743, 2D);
z_1749 = _t1748; }
{ V _t1750 = GetIdx(_t1743, 3D);
i_1751 = _t1750; }
}
q_1753 = Call(p_1657, V.Undef, x_1745, y_1747, z_1749);
f_1660.S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, q_1753)), ") scale(", ToStr(Call(n4_20, V.Undef, k_1658)), ")\"><g>", ToStr(Call(atV_42, V.Undef, ((V)("rotate")), Arr(((V)("-4")), ((V)("4")), ((V)("-4"))), Add(((V)(4D)), i_1751), ((V)((-ToNum(i_1751)))))), ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis1761, int _argc1754, V j_1760, V _a1757, V _a1758, V _a1759, V[] _rest1755) => {
return ((V)(string.Concat("<path d=\"M0 0Q", ToStr(Call(f1_17, V.Undef, ((V)((FdLibm.Cos(((-PI_34) * (0.1 + (ToNum(j_1760) * 0.16)))) * 8D))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((FdLibm.Sin(((-PI_34) * (0.1 + (ToNum(j_1760) * 0.16)))) * 10D) - 2D))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((FdLibm.Cos(((-PI_34) * (0.1 + (ToNum(j_1760) * 0.16)))) * 16D))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((FdLibm.Sin(((-PI_34) * (0.1 + (ToNum(j_1760) * 0.16)))) * 12D) + 4D))))), "\" stroke=\"", (NumTruthy((ToNum(j_1760) % 2D)) ? "#3f8a34" : "#5aaa44"), "\" stroke-width=\"2.2\" stroke-linecap=\"round\" fill=\"none\"/>")));
}, 1, "", true)), "join", ref _ic[239], ((V)("")))), "</g></g>"));
return default;
}, 1, "", true));
drink_1663 = Fn((V _arrowThis1771, int _argc1762, V x_1768, V z_1769, V kind_1770, V _a1767, V[] _rest1763) => {
V q_1772 = default;
q_1772 = Call(p_1657, V.Undef, x_1768, ((V)((WY_1543 + 12.9))), z_1769);
return ((V)(string.Concat(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, q_1772)), ") scale(", ToStr(Call(n4_20, V.Undef, k_1658)), ")\">"), (Truthy(kind_1770) ? "<ellipse cx=\"0\" cy=\"-2.6\" rx=\"2.8\" ry=\"2.8\" fill=\"#7a4a26\"/><ellipse cx=\"-0.8\" cy=\"-3.4\" rx=\"1\" ry=\"0.7\" fill=\"#b07a4a\"/><path d=\"M0.6 -5L2.4 -9\" stroke=\"#ff4fb8\" stroke-width=\"0.4\"/>" : "<path d=\"M-2 -7.6H2L1 -2.4H-1Z\" fill=\"#ff9a3a\" opacity=\"0.9\"/><path d=\"M-2 -7.6H2L1 -2.4H-1Z\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"0.8\"/><path d=\"M0 -2.4V0M-1.4 0H1.4\" stroke=\"#ffffff\" stroke-width=\"0.35\"/><path d=\"M0.5 -7.6L2.6 -11\" stroke=\"#7a4a26\" stroke-width=\"0.25\"/><path d=\"M0.4 -11.6Q2.6 -13.2 4.8 -11.6Z\" fill=\"#ffd23a\"/><circle cx=\"-1.2\" cy=\"-7.8\" r=\"0.8\" fill=\"#ff5a3a\"/>"), "</g>")));
return default;
}, 3, "", true);
f_1660.V(Add(Add(Add(Call(drink_1663, V.Undef, ((V)(36D)), ((V)((-42D))), ((V)(0D))), Call(drink_1663, V.Undef, ((V)(48D)), ((V)((-40D))), ((V)(1D)))), Call(drink_1663, V.Undef, ((V)(60D)), ((V)((-42D))), ((V)(0D)))), Call(drink_1663, V.Undef, ((V)(70D)), ((V)((-40D))), ((V)(1D)))));
return NewObj(3).Put("defs", ((V)(defs_1662.Str))).Put("front", ((V)(f_1660.Str))).Put("bb", Call(bbOf_28, V.Undef, Arr(Call(p_1657, V.Undef, ((V)(((-IX_1539) - 7D))), ((V)(0D)), ((V)((IZ0_1540 - 6D)))), Call(p_1657, V.Undef, ((V)((IX_1539 + 18D))), ((V)(0D)), ((V)((IZ1_1541 + 6D)))), Call(p_1657, V.Undef, ((V)(((-IX_1539) - 7D))), ((V)(0D)), ((V)((IZ1_1541 + 6D)))), Call(p_1657, V.Undef, ((V)((IX_1539 + 18D))), ((V)(0D)), ((V)((IZ0_1540 - 6D)))), Call(p_1657, V.Undef, ((V)((-62D))), ((V)(70D)), ((V)((-46D)))), Call(p_1657, V.Undef, ((V)((-90D))), ((V)(50D)), ((V)((-30D)))), Call(p_1657, V.Undef, ((V)((IX_1539 + 18D))), ((V)(H_1542)), ((V)((IZ0_1540 - 6D))))), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_1549;
return default;
}, 1, "", true));
Set(N_33, "marbleFount", Fn((V _arrowThis1780, int _argc1773, V S_1779, V _a1776, V _a1777, V _a1778, V[] _rest1774) => {
double BR_1781 = 0;
double BI_1782 = 0;
double BY_1783 = 0;
double BH_1784 = 0;
double BW_1785 = 0;
double MY_1786 = 0;
double MR_1787 = 0;
double TY_1788 = 0;
double TR_1789 = 0;
V D_1790 = default;
V balu_1791 = default;
V swan_1792 = default;
V SW_1793 = default;
V WB_1794 = default;
V WM_1795 = default;
V WT_1796 = default;
V mk_1797 = default;
BR_1781 = 58D;
BI_1782 = 50D;
BY_1783 = 2.5;
BH_1784 = 16D;
BW_1785 = 15.5;
MY_1786 = 47.4;
MR_1787 = 26D;
TY_1788 = 70D;
TR_1789 = 13.6;
D_1790 = NewObj(3).Put("w", ((V)(128D))).Put("d", ((V)(128D))).Put("round", ((V)(1D))).V;
balu_1791 = Fn((V _arrowThis1807, int _argc1798, V y_1804, V r_1805, V h_1806, V _a1803, V[] _rest1799) => {
return Call(cyl_13, V.Undef, ((V)(0D)), y_1804, ((V)(0D)), r_1805, h_1806, MARB_37, Call(cer_31, V.Undef, NewObj(2).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.25))), Arr(((V)((ToNum(h_1806) * 0.12))), ((V)(0D)), ((V)(0.9))), Arr(((V)((ToNum(h_1806) * 0.45))), ((V)(0D)), ((V)(0.72))), Arr(((V)((ToNum(h_1806) * 0.75))), ((V)(0D)), ((V)(0.82))), Arr(((V)((ToNum(h_1806) * 0.9))), ((V)(0D)), ((V)(1.05))), Arr(h_1806, ((V)(0D)), ((V)(1.2))))).V));
}, 3, "", true);
Set(D_1790, "build", FnTup((V _arrowThis1815, int _argc1808, V P_1814, V _a1811, V _a1812, V _a1813, V[] _rest1809) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((BR_1781 + 5D))), ((V)(BY_1783)), ((V)("#e2ddd3")), Call(cer_31, V.Undef, NewObj(1).Put("n", ((V)(48D))).V)), Call(arcW_15, V.Undef, ((V)(0D)), ((V)(BY_1783)), ((V)(0D)), ((V)(BR_1781)), ((V)(BR_1781)), ((V)((BR_1781 - BI_1782))), ((V)(BH_1784)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), MARB_37, Call(cer_31, V.Undef, NewObj(1).Put("n", ((V)(52D))).V)), Call(arcW_15, V.Undef, ((V)(0D)), ((V)((BY_1783 + BH_1784))), ((V)(0D)), ((V)((BR_1781 + 1D))), ((V)((BR_1781 + 1D))), ((V)(((BR_1781 - BI_1782) + 1.6))), ((V)(1.6)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), GOLD_35, Call(mt_29, V.Undef, NewObj(2).Put("n", ((V)(52D))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
swan_1792 = Fn((V _arrowThis1826, int _argc1816, V o_1822, V x_1823, V z_1824, V d_1825, V[] _rest1817) => {
double by_1827 = 0;
by_1827 = (BW_1785 - 0.6);
InvokeC(o_1822, "push", ref _ic[241], Call(ball_14, V.Undef, x_1823, ((V)(by_1827)), z_1824, ((V)(7D)), GOLD_35, Call(mt_29, V.Undef, NewObj(5).Put("sx", ((V)(1.45))).Put("sy", ((V)(0.55))).Put("k", ((V)(5D))).Put("n", ((V)(14D))).Put("shine", ((V)(1D))).V)), Call(ball_14, V.Undef, Add(x_1823, ((V)((ToNum(d_1825) * 1.5)))), ((V)((by_1827 + 2.6))), ((V)((ToNum(z_1824) - 2.6))), ((V)(4.4)), GOLD_35, Call(mt_29, V.Undef, NewObj(4).Put("sx", ((V)(1.5))).Put("sy", ((V)(0.5))).Put("k", ((V)(4D))).Put("n", ((V)(12D))).V)), Call(ball_14, V.Undef, Add(x_1823, ((V)((ToNum(d_1825) * 1.5)))), ((V)((by_1827 + 2.6))), Add(z_1824, ((V)(2.6))), ((V)(4.4)), GOLD_35, Call(mt_29, V.Undef, NewObj(4).Put("sx", ((V)(1.5))).Put("sy", ((V)(0.5))).Put("k", ((V)(4D))).Put("n", ((V)(12D))).V)), Call(ball_14, V.Undef, Add(x_1823, ((V)((ToNum(d_1825) * 8.6)))), ((V)((by_1827 + 4.6))), z_1824, ((V)(2.2)), GOLD_35, Call(mt_29, V.Undef, NewObj(4).Put("sx", ((V)(1.2))).Put("sy", ((V)(1.3))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
InvokeC(Arr(Arr(((V)((-5.6))), ((V)(4.4)), ((V)(2.3))), Arr(((V)((-7D))), ((V)(8D)), ((V)(2D))), Arr(((V)((-6.4))), ((V)(11.6)), ((V)(1.8))), Arr(((V)((-4.8))), ((V)(14.6)), ((V)(1.7)))), "forEach", ref _ic[243], Fn((V _arrowThis1841, int _argc1828, V _a1830, V _a1831, V _a1832, V _a1833, V[] _rest1829) => {
V dx_1836 = default;
V dy_1838 = default;
V r_1840 = default;
{ V _t1834 = ListOf(_a1830);
{ V _t1835 = GetIdx(_t1834, 0D);
dx_1836 = _t1835; }
{ V _t1837 = GetIdx(_t1834, 1D);
dy_1838 = _t1837; }
{ V _t1839 = GetIdx(_t1834, 2D);
r_1840 = _t1839; }
}
return InvokeC(o_1822, "push", ref _ic[242], Call(ball_14, V.Undef, Add(x_1823, ((V)((ToNum(d_1825) * ToNum(dx_1836))))), Add(((V)(by_1827)), dy_1838), z_1824, r_1840, GOLD_35, Call(mt_29, V.Undef, NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
}, 1, "", true));
InvokeC(o_1822, "push", ref _ic[244], Call(ball_14, V.Undef, ((V)((ToNum(x_1823) - (ToNum(d_1825) * 3.6)))), ((V)((by_1827 + 16.6))), z_1824, ((V)(2.3)), GOLD_35, Call(mt_29, V.Undef, NewObj(4).Put("sx", ((V)(1.25))).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(1D))).V)), Call(ball_14, V.Undef, ((V)((ToNum(x_1823) - (ToNum(d_1825) * 5.8)))), ((V)((by_1827 + 16.2))), z_1824, ((V)(1D)), ((V)("#b9862a")), Call(mt_29, V.Undef, NewObj(3).Put("sx", ((V)(1.6))).Put("k", ((V)(3D))).Put("n", ((V)(6D))).V)));
return default;
}, 4, "", true);
SW_1793 = Arr(Arr(((V)((-38D))), ((V)(14D)), ((V)((-1D)))), Arr(((V)(38D)), ((V)((-12D))), ((V)(1D))), Arr(((V)(30D)), ((V)(26D)), ((V)(1D))), Arr(((V)((-30D))), ((V)((-24D))), ((V)((-1D)))));
WB_1794 = V.Null;
WM_1795 = V.Null;
WT_1796 = V.Null;
mk_1797 = Fn((V _arrowThis1849, int _argc1842, V p_1848, V _a1845, V _a1846, V _a1847, V[] _rest1843) => {
if (Truthy(WB_1794)) {
return default;
}
WB_1794 = Call(water_68, V.Undef, p_1848, NewObj(7).Put("sh", NewObj(1).Put("rx", ((V)((BI_1782 + 0.5)))).V).Put("y", ((V)(BW_1785))).Put("rim", NewObj(2).Put("y", ((V)(((BY_1783 + BH_1784) + 1.6)))).Put("sh", NewObj(1).Put("rx", ((V)(BI_1782))).V).V).Put("pal", GetC(WP_63, "marble", ref _ic[245])).Put("cs", ((V)(1D))).Put("rip", InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis1872, int _argc1865, V i_1871, V _a1868, V _a1869, V _a1870, V[] _rest1866) => {
double t_1873 = 0;
t_1873 = ((-0.4) + (ToNum(i_1871) * 0.24));
return Arr(((V)((32D * FdLibm.Cos((t_1873 + 0.5))))), ((V)((32D * FdLibm.Sin((t_1873 + 0.5))))), ((V)(7D)), ((V)((1.6 + ((ToNum(i_1871) % 3D) * 0.3)))), ((V)(((-ToNum(i_1871)) * 0.3))));
return default;
}, 1, "", true)), "concat", ref _ic[247], InvokeC(SW_1793, "map", ref _ic[246], Fn((V _arrowThis1864, int _argc1850, V _a1852, V i_1856, V _a1854, V _a1855, V[] _rest1851) => {
V x_1859 = default;
V z_1861 = default;
V d_1863 = default;
{ V _t1857 = ListOf(_a1852);
{ V _t1858 = GetIdx(_t1857, 0D);
x_1859 = _t1858; }
{ V _t1860 = GetIdx(_t1857, 1D);
z_1861 = _t1860; }
{ V _t1862 = GetIdx(_t1857, 2D);
d_1863 = _t1862; }
}
return Arr(((V)((ToNum(x_1859) - (ToNum(d_1863) * 17D)))), z_1861, ((V)(5D)), ((V)(1.4)), ((V)(((-ToNum(i_1856)) * 0.4))));
}, 2, "", true)))).Put("gl", ((V)(8D))).V);
WM_1795 = Call(water_68, V.Undef, p_1848, NewObj(7).Put("sh", NewObj(1).Put("rx", ((V)(MR_1787))).V).Put("y", ((V)((MY_1786 - 1.6)))).Put("rim", NewObj(2).Put("y", ((V)(MY_1786))).Put("sh", NewObj(1).Put("rx", ((V)(MR_1787))).V).V).Put("pal", GetC(WP_63, "marble", ref _ic[248])).Put("cs", ((V)(0.7))).Put("rip", Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis1881, int _argc1874, V i_1880, V _a1877, V _a1878, V _a1879, V[] _rest1875) => {
return Arr(((V)((16D * FdLibm.Cos((ToNum(i_1880) * 1.25))))), ((V)((16D * FdLibm.Sin((ToNum(i_1880) * 1.25))))), ((V)(5D)), ((V)(1.4)), ((V)(((-ToNum(i_1880)) * 0.3))));
}, 1, "", true))).Put("gl", ((V)(4D))).V);
WT_1796 = Call(water_68, V.Undef, p_1848, NewObj(8).Put("sh", NewObj(1).Put("rx", ((V)(TR_1789))).V).Put("y", ((V)((TY_1788 - 1.2)))).Put("rim", NewObj(2).Put("y", ((V)(TY_1788))).Put("sh", NewObj(1).Put("rx", ((V)(TR_1789))).V).V).Put("pal", GetC(WP_63, "marble", ref _ic[249])).Put("cs", ((V)(0.5))).Put("rip", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(7D)), ((V)(1.2)), ((V)(0D))), Arr(((V)(4D)), ((V)(3D)), ((V)(4D)), ((V)(1D)), ((V)((-0.5)))))).Put("gl", ((V)(2D))).Put("edge", ((V)(3D))).V);
return default;
}, 1, "", true);
Set(D_1790, "layers", Arr(NewObj(2).Put("build", Fn((V _arrowThis1889, int _argc1882, V P_1888, V _a1885, V _a1886, V _a1887, V[] _rest1883) => {
V o_1890 = default;
o_1890 = Arr(Call(balu_1791, V.Undef, ((V)(BW_1785)), ((V)(9D)), ((V)(((MY_1786 - 8D) - BW_1785)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((MY_1786 - 8D))), ((V)(0D)), ((V)((MR_1787 + 1.6))), ((V)(8D)), MARB_37, Call(cer_31, V.Undef, NewObj(2).Put("n", ((V)(28D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.3))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.66))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D))))).V)), Call(arcW_15, V.Undef, ((V)(0D)), ((V)((MY_1786 - 1D))), ((V)(0D)), ((V)((MR_1787 + 2.2))), ((V)((MR_1787 + 2.2))), ((V)(2.6)), ((V)(1.6)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), GOLD_35, Call(mt_29, V.Undef, NewObj(2).Put("n", ((V)(30D))).Put("shine", ((V)(1D))).V)));
InvokeC(SW_1793, "forEach", ref _ic[250], Fn((V _arrowThis1898, int _argc1891, V s_1897, V _a1894, V _a1895, V _a1896, V[] _rest1892) => {
return CallSpread(swan_1792, V.Undef, new ArrBuilder().Add(o_1890).Spread(s_1897).V);
}, 1, "", true));
return o_1890;
return default;
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis1907, int _argc1899, V p_1905, V s_1906, V _a1903, V _a1904, V[] _rest1900) => {
Call(mk_1797, V.Undef, p_1905);
return Add(GetC(WB_1794, "svg", ref _ic[251]), s_1906);
return default;
}, 2, "wrap", true)).V, NewObj(2).Put("build", FnTup((V _arrowThis1915, int _argc1908, V P_1914, V _a1911, V _a1912, V _a1913, V[] _rest1909) => {
return new Tup(Call(balu_1791, V.Undef, ((V)((MY_1786 - 1.6))), ((V)(4.8)), ((V)((((TY_1788 - 5D) - MY_1786) + 1.6)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((TY_1788 - 5D))), ((V)(0D)), ((V)((TR_1789 + 1.6))), ((V)(5D)), MARB_37, Call(cer_31, V.Undef, NewObj(2).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.36))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.84))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))))).V)), Call(arcW_15, V.Undef, ((V)(0D)), ((V)((TY_1788 - 0.6))), ((V)(0D)), ((V)((TR_1789 + 2D))), ((V)((TR_1789 + 2D))), ((V)(2D)), ((V)(1D)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), GOLD_35, Call(mt_29, V.Undef, NewObj(2).Put("n", ((V)(20D))).Put("shine", ((V)(1D))).V)));
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis1924, int _argc1916, V p_1922, V s_1923, V _a1920, V _a1921, V[] _rest1917) => {
Call(mk_1797, V.Undef, p_1922);
return Add(GetC(WM_1795, "svg", ref _ic[252]), s_1923);
return default;
}, 2, "wrap", true)).V, NewObj(2).Put("build", FnTup((V _arrowThis1932, int _argc1925, V P_1931, V _a1928, V _a1929, V _a1930, V[] _rest1926) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)((TY_1788 - 1.2))), ((V)(0D)), ((V)(2.6)), ((V)(4D)), GOLD_35, Call(mt_29, V.Undef, NewObj(1).Put("n", ((V)(12D))).V)), Call(ball_14, V.Undef, ((V)(0D)), ((V)((TY_1788 + 4.4))), ((V)(0D)), ((V)(3.6)), GOLD_35, Call(mt_29, V.Undef, NewObj(3).Put("sy", ((V)(1.5))).Put("k", ((V)(5D))).Put("shine", ((V)(1D))).V)), Call(ball_14, V.Undef, ((V)(0D)), ((V)((TY_1788 + 14D))), ((V)(0D)), ((V)(1.4)), GOLD_35, Call(mt_29, V.Undef, NewObj(1).Put("k", ((V)(3D))).V)));
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis1941, int _argc1933, V p_1939, V s_1940, V _a1937, V _a1938, V[] _rest1934) => {
Call(mk_1797, V.Undef, p_1939);
return Add(GetC(WT_1796, "svg", ref _ic[253]), s_1940);
return default;
}, 2, "wrap", true)).V));
Set(D_1790, "fx", Fn((V _arrowThis1949, int _argc1942, V c_1948, V _a1945, V _a1946, V _a1947, V[] _rest1943) => {
V p_1950 = default;
V k_1951 = default;
JsStrBuf f_1952 = null;
V defs_1953 = default;
V curt_1954 = default;
p_1950 = GetC(c_1948, "p", ref _ic[254]);
k_1951 = GetC(c_1948, "k", ref _ic[255]);
Call(mk_1797, V.Undef, p_1950);
f_1952 = new JsStrBuf("");
defs_1953 = Add(Add(Add(WDEF_69, GetC(WB_1794, "defs", ref _ic[256])), GetC(WM_1795, "defs", ref _ic[257])), GetC(WT_1796, "defs", ref _ic[258]));
Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis1962, int _argc1955, V i_1961, V _a1958, V _a1959, V _a1960, V[] _rest1956) => {
double t_1963 = 0;
t_1963 = (((ToNum(i_1961) / 8D) * 2D) * PI_34);
f_1952.V(Call(stream_71, V.Undef, p_1950, k_1951, Arr(((V)(0D)), ((V)((TY_1788 + 15D))), ((V)(0D))), Arr(((V)((FdLibm.Cos(t_1963) * 6D))), ((V)((TY_1788 + 30D))), ((V)((FdLibm.Sin(t_1963) * 6D)))), Arr(((V)((FdLibm.Cos(t_1963) * 10D))), ((V)((TY_1788 - 1D))), ((V)((FdLibm.Sin(t_1963) * 10D)))), ((V)(0.9)), ((V)(0.7)), ((V)(((-ToNum(i_1961)) * 0.09)))));
return default;
}, 1, "", true));
f_1952.V(Call(stream_71, V.Undef, p_1950, k_1951, Arr(((V)(0D)), ((V)((TY_1788 + 15D))), ((V)(0D))), Arr(((V)(0D)), ((V)((TY_1788 + 28D))), ((V)(0D))), Arr(((V)(0D)), ((V)((TY_1788 + 21D))), ((V)(0D))), ((V)(1.6)), ((V)(0.5))));
curt_1954 = Fn((V _arrowThis1976, int _argc1964, V r0_1970, V y0_1971, V r1_1972, V y1_1973, V[] _rest1965) => {
JsStrBuf s_1977 = null;
V n_1974 = default;
V w_1975 = default;
n_1974 = (_argc1964 > 4 ? _rest1965[0] : V.Undef);
w_1975 = (_argc1964 > 5 ? _rest1965[1] : V.Undef);
s_1977 = new JsStrBuf("");
Call(rep_18, V.Undef, n_1974, Fn((V _arrowThis1985, int _argc1978, V i_1984, V _a1981, V _a1982, V _a1983, V[] _rest1979) => {
double t_1986 = 0;
double cs_1987 = 0;
double sn_1988 = 0;
t_1986 = ((((-PI_34) / 6D) + ((ToNum(Add(i_1984, ((V)(0.5)))) / ToNum(n_1974)) * PI_34)) + ((PI_34 / 3D) * 0D));
cs_1987 = FdLibm.Cos((((t_1986 + (PI_34 / 3D)) - (PI_34 / 2D)) + (PI_34 / 6D)));
sn_1988 = FdLibm.Sin((((t_1986 + (PI_34 / 3D)) - (PI_34 / 2D)) + (PI_34 / 6D)));
s_1977.V(Call(stream_71, V.Undef, p_1950, k_1951, Arr(((V)((cs_1987 * ToNum(r0_1970)))), y0_1971, ((V)((sn_1988 * ToNum(r0_1970))))), Arr(((V)((cs_1987 * ToNum(Add(r0_1970, ((V)(4D))))))), ((V)((ToNum(y0_1971) - ((ToNum(y0_1971) - ToNum(y1_1973)) * 0.25)))), ((V)((sn_1988 * ToNum(Add(r0_1970, ((V)(4D)))))))), Arr(((V)((cs_1987 * ToNum(r1_1972)))), y1_1973, ((V)((sn_1988 * ToNum(r1_1972))))), w_1975, ((V)((0.55 + ((ToNum(i_1984) % 3D) * 0.06)))), ((V)(((-ToNum(i_1984)) * 0.11)))));
return default;
}, 1, "", true));
return ((V)(s_1977.Str));
return default;
}, 6, "", true);
f_1952.V(Add(Call(curt_1954, V.Undef, ((V)((TR_1789 + 2D))), ((V)((TY_1788 - 0.2))), ((V)((TR_1789 + 6D))), ((V)((MY_1786 - 1.4))), ((V)(10D)), ((V)(1D))), Call(curt_1954, V.Undef, ((V)((MR_1787 + 2.2))), ((V)((MY_1786 + 0.4))), ((V)(33D)), ((V)((BW_1785 + 0.2))), ((V)(16D)), ((V)(1.1)))));
InvokeC(SW_1793, "forEach", ref _ic[259], Fn((V _arrowThis2003, int _argc1989, V _a1991, V i_1995, V _a1993, V _a1994, V[] _rest1990) => {
V x_1998 = default;
V z_2000 = default;
V d_2002 = default;
{ V _t1996 = ListOf(_a1991);
{ V _t1997 = GetIdx(_t1996, 0D);
x_1998 = _t1997; }
{ V _t1999 = GetIdx(_t1996, 1D);
z_2000 = _t1999; }
{ V _t2001 = GetIdx(_t1996, 2D);
d_2002 = _t2001; }
}
f_1952.V(Call(stream_71, V.Undef, p_1950, k_1951, Arr(((V)((ToNum(x_1998) - (ToNum(d_2002) * 6.4)))), ((V)((BW_1785 + 15.8))), z_2000), Arr(((V)((ToNum(x_1998) - (ToNum(d_2002) * 12D)))), ((V)((BW_1785 + 19D))), z_2000), Arr(((V)((ToNum(x_1998) - (ToNum(d_2002) * 17D)))), ((V)(BW_1785)), z_2000), ((V)(0.7)), ((V)(0.6)), ((V)(((-ToNum(i_1995)) * 0.2)))));
return default;
}, 2, "", true));
f_1952.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, CallT(p_1950, V.Undef, ((V)(0D)), ((V)(BW_1785)), ((V)(0D))).Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, CallT(p_1950, V.Undef, ((V)(0D)), ((V)((BW_1785 + 2D))), ((V)(0D))).Get(1))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((38D * ToNum(k_1951)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((10D * ToNum(k_1951)))))), "\" fill=\"#ffffff\" filter=\"url(#w7m)\" opacity=\"0.18\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.12;0.26;0.12")), ((V)(3D)))), "</ellipse>"));
return NewObj(3).Put("defs", defs_1953).Put("front", ((V)(f_1952.Str))).Put("bb", Call(bbOf_28, V.Undef, Arr(Call(p_1950, V.Undef, ((V)(((-BR_1781) - 5D))), ((V)(0D)), ((V)(((-BR_1781) - 5D)))), Call(p_1950, V.Undef, ((V)((BR_1781 + 5D))), ((V)(0D)), ((V)((BR_1781 + 5D)))), Call(p_1950, V.Undef, ((V)(((-BR_1781) - 5D))), ((V)(0D)), ((V)((BR_1781 + 5D)))), Call(p_1950, V.Undef, ((V)((BR_1781 + 5D))), ((V)(0D)), ((V)(((-BR_1781) - 5D)))), Call(p_1950, V.Undef, ((V)(0D)), ((V)((TY_1788 + 34D))), ((V)(0D)))), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_1790;
return default;
}, 1, "", true));
Set(N_33, "obelisk", Fn((V _arrowThis2011, int _argc2004, V S_2010, V _a2007, V _a2008, V _a2009, V[] _rest2005) => {
double RB_2012 = 0;
double RI_2013 = 0;
double WY_2014 = 0;
double TOP_2015 = 0;
V OB_2016 = default;
double YW_2017 = 0;
double A0_2018 = 0;
double Y0_2019 = 0;
double Y1_2020 = 0;
double Y2_2021 = 0;
double Y3_2022 = 0;
V D_2023 = default;
V FL_2024 = default;
V WAT_2025 = default;
V mkW_2026 = default;
V corner_2027 = default;
RB_2012 = 47D;
RI_2013 = 43D;
WY_2014 = 10D;
TOP_2015 = 11D;
OB_2016 = ((V)("#0f0c16"));
YW_2017 = 0.32;
A0_2018 = 8.4;
Y0_2019 = 36D;
Y1_2020 = 45D;
Y2_2021 = 116D;
Y3_2022 = 130D;
D_2023 = NewObj(4).Put("w", ((V)(104D))).Put("d", ((V)(104D))).Put("round", ((V)(1D))).Put("glow", Fn((V _arrowThis2034, int _argc2028, V _a2030, V _a2031, V _a2032, V _a2033, V[] _rest2029) => {
return NewObj(2).Put("y", ((V)(20D))).Put("r", ((V)(70D))).V;
}, 0, "glow", true)).V;
Set(D_2023, "build", FnTup((V _arrowThis2042, int _argc2035, V P_2041, V _a2038, V _a2039, V _a2040, V[] _rest2036) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((RB_2012 + 4D))), ((V)(3D)), ((V)("#1b1a20")), Call(mt_29, V.Undef, NewObj(2).Put("n", ((V)(44D))).Put("shine", ((V)(1D))).V)), Call(arcW_15, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(RB_2012)), ((V)(RB_2012)), ((V)((RB_2012 - RI_2013))), ((V)(8D)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), ((V)("#121016")), NewObj(3).Put("mat", ((V)("gloss"))).Put("n", ((V)(48D))).Put("shine", ((V)(1D))).V));
}, 1, "", true));
FL_2024 = InvokeC(Call(rep_18, V.Undef, ((V)(8D)), FnTup((V _arrowThis2050, int _argc2043, V i_2049, V _a2046, V _a2047, V _a2048, V[] _rest2044) => {
double t_2051 = 0;
double r_2052 = 0;
t_2051 = ((((ToNum(i_2049) / 8D) * 2D) * PI_34) + 0.2);
r_2052 = (NumTruthy((ToNum(i_2049) % 2D)) ? 24D : 18D);
return new Tup(((V)((r_2052 * FdLibm.Cos(t_2051)))), ((V)((r_2052 * FdLibm.Sin(t_2051)))), i_2049);
return default;
}, 1, "", true)), "concat", ref _ic[260], Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), Arr(((V)(6D)), ((V)((-4D))), ((V)(9D))), Arr(((V)((-5D))), ((V)(5D)), ((V)(10D)))));
WAT_2025 = V.Null;
mkW_2026 = Fn((V _arrowThis2060, int _argc2053, V p_2059, V _a2056, V _a2057, V _a2058, V[] _rest2054) => {
return (WAT_2025 is var _t2087 && Truthy(_t2087) ? _t2087 : (WAT_2025 = Call(water_68, V.Undef, p_2059, NewObj(10).Put("sh", NewObj(1).Put("rx", ((V)(RI_2013))).V).Put("y", ((V)(WY_2014))).Put("rim", NewObj(2).Put("y", ((V)(TOP_2015))).Put("sh", NewObj(1).Put("rx", ((V)((RI_2013 - 0.5)))).V).V).Put("pal", GetC(WP_63, "night", ref _ic[261])).Put("cs", ((V)(0.9))).Put("caust", ((V)(0.28))).Put("floor", ((V)(string.Concat("<circle r=\"", NumStr(RI_2013), "\" fill=\"url(#o7led)\" opacity=\"0.6\"/>")))).Put("under", InvokeC(InvokeC(FL_2024, "map", ref _ic[262], Fn((V _arrowThis2072, int _argc2061, V _a2063, V _a2064, V _a2065, V _a2066, V[] _rest2062) => {
V x_2069 = default;
V z_2071 = default;
{ V _t2067 = ListOf(_a2063);
{ V _t2068 = GetIdx(_t2067, 0D);
x_2069 = _t2068; }
{ V _t2070 = GetIdx(_t2067, 1D);
z_2071 = _t2070; }
}
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, x_2069)), "\" cy=\"", ToStr(Call(f1_17, V.Undef, z_2071)), "\" rx=\"7\" ry=\"7\" fill=\"#ff7a22\" opacity=\"0.4\" filter=\"url(#w7m)\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.25;0.5;0.3;0.45;0.25")), ((V)(1.2)))), "</ellipse>")));
}, 1, "", true)), "join", ref _ic[263], ((V)("")))).Put("rip", InvokeC(InvokeC(InvokeC(FL_2024, "slice", ref _ic[264], ((V)(0D)), ((V)(8D))), "map", ref _ic[265], Fn((V _arrowThis2086, int _argc2073, V _a2075, V _a2076, V _a2077, V _a2078, V[] _rest2074) => {
V x_2081 = default;
V z_2083 = default;
V i_2085 = default;
{ V _t2079 = ListOf(_a2075);
{ V _t2080 = GetIdx(_t2079, 0D);
x_2081 = _t2080; }
{ V _t2082 = GetIdx(_t2079, 1D);
z_2083 = _t2082; }
{ V _t2084 = GetIdx(_t2079, 2D);
i_2085 = _t2084; }
}
return Arr(x_2081, z_2083, ((V)(8D)), ((V)((1.4 + ((ToNum(i_2085) % 3D) * 0.25)))), ((V)(((-ToNum(i_2085)) * 0.21))), ((V)("#ffb070")), ((V)(0.6)));
}, 1, "", true)), "concat", ref _ic[266], Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(2.4)), ((V)(0D)), ((V)("#ffd0a0")), ((V)(0.5)))))).Put("gl", ((V)(6D))).V)));
}, 1, "", true);
corner_2027 = FnTup((V _arrowThis2097, int _argc2088, V j_2094, V y_2095, V sc_2096, V _a2093, V[] _rest2089) => {
double u_2098 = 0;
double v_2099 = 0;
double cy_2100 = 0;
double sy_2101 = 0;
u_2098 = (((SEqN(j_2094, 0D) || SEqN(j_2094, 3D)) ? A0_2018 : (-A0_2018)) * ToNum(sc_2096));
v_2099 = ((LtN(j_2094, 2D) ? A0_2018 : (-A0_2018)) * ToNum(sc_2096));
cy_2100 = FdLibm.Cos(YW_2017);
sy_2101 = FdLibm.Sin(YW_2017);
return new Tup(((V)(((u_2098 * cy_2100) - (v_2099 * sy_2101)))), y_2095, ((V)(((u_2098 * sy_2101) + (v_2099 * cy_2100)))));
return default;
}, 3, "", true);
Set(D_2023, "layers", Arr(NewObj(2).Put("build", FnTup((V _arrowThis2109, int _argc2102, V P_2108, V _a2105, V _a2106, V _a2107, V[] _rest2103) => {
return new Tup(Call(solid_11, V.Undef, NewObj(11).Put("ax", ((V)("y"))).Put("sh", ((V)("rr"))).Put("c", Arr(((V)(0D)), ((V)(0D)))).Put("a", ((V)(A0_2018))).Put("b", ((V)(A0_2018))).Put("r", ((V)(0.3))).Put("yaw", ((V)(YW_2017))).Put("rings", Arr(Arr(((V)(Y0_2019)), ((V)(0D)), ((V)(0.05))), Arr(((V)(Y1_2020)), ((V)(0D)), ((V)(1D))), Arr(((V)(Y2_2021)), ((V)(0D)), ((V)(0.6))), Arr(((V)(Y3_2022)), ((V)(0D)), ((V)(0.04))))).Put("col", OB_2016).Put("mat", ((V)("gloss"))).Put("shine", ((V)(1D))).V));
}, 1, "build", true)).Put("wrap", Fn((V _arrowThis2118, int _argc2110, V p_2116, V s_2117, V _a2114, V _a2115, V[] _rest2111) => {
V W_2119 = default;
double k_2120 = 0;
JsStrBuf back_2121 = null;
JsStrBuf front_2122 = null;
JsStrBuf ed_2123 = null;
Tup q0_2124 = default;
W_2119 = Call(mkW_2026, V.Undef, p_2116);
k_2120 = ((ToNum(CallT(p_2116, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))).Get(1)) - ToNum(CallT(p_2116, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D))).Get(1))) / ToNum(GetC(X_9, "CA", ref _ic[267])));
back_2121 = new JsStrBuf("");
front_2122 = new JsStrBuf("");
ed_2123 = new JsStrBuf("");
InvokeC(FL_2024, "forEach", ref _ic[268], Fn((V _arrowThis2138, int _argc2125, V _a2127, V _a2128, V _a2129, V _a2130, V[] _rest2126) => {
V fl_2139 = default;
V x_2133 = default;
V z_2135 = default;
V i_2137 = default;
{ V _t2131 = ListOf(_a2127);
{ V _t2132 = GetIdx(_t2131, 0D);
x_2133 = _t2132; }
{ V _t2134 = GetIdx(_t2131, 1D);
z_2135 = _t2134; }
{ V _t2136 = GetIdx(_t2131, 2D);
i_2137 = _t2136; }
}
fl_2139 = Call(flames_76, V.Undef, Call(p_2116, V.Undef, x_2133, ((V)(WY_2014)), z_2135), ((V)((k_2120 * (GeN(i_2137, 8D) ? 0.9 : 0.8)))), NewObj(7).Put("seed", ((V)(JsStrBuf.Begin().S("ob").V(i_2137).End()))).Put("n", ((V)(3D))).Put("sp", ((V)(4D))).Put("h", ((V)((GeN(i_2137, 8D) ? 24D : 19D)))).Put("w", ((V)(3.2))).Put("emb", ((V)(2D))).Put("noGlow", ((V)((ToNum(i_2137) % 2D)))).V);
if ((((0.5 * ToNum(x_2133)) + (0.866 * ToNum(z_2135))) < 2D)) {
back_2121.V(fl_2139);
} else {
front_2122.V(fl_2139);
}
return default;
}, 1, "", true));
Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis2147, int _argc2140, V j_2146, V _a2143, V _a2144, V _a2145, V[] _rest2141) => {
Tup nx_2148 = default;
double dot_2149 = 0;
V pts_2150 = default;
nx_2148 = CallT(corner_2027, V.Undef, j_2146, ((V)(0D)), ((V)(1D)));
dot_2149 = ((((0.5 * ToNum(nx_2148.Get(0))) + (0.866 * ToNum(nx_2148.Get(2)))) / A0_2018) / 1.414);
if ((dot_2149 < (-0.35))) {
return default;
}
pts_2150 = InvokeC(Arr(Call(corner_2027, V.Undef, j_2146, ((V)(Y0_2019)), ((V)(0.05))), Call(corner_2027, V.Undef, j_2146, ((V)(Y1_2020)), ((V)(1D))), Call(corner_2027, V.Undef, j_2146, ((V)(Y2_2021)), ((V)(0.6))), Call(corner_2027, V.Undef, j_2146, ((V)(Y3_2022)), ((V)(0.04)))), "map", ref _ic[269], Fn((V _arrowThis2158, int _argc2151, V q_2157, V _a2154, V _a2155, V _a2156, V[] _rest2152) => {
return CallSpread(p_2116, V.Undef, new ArrBuilder().Spread(q_2157).V);
}, 1, "", true));
ed_2123.S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(pts_2150, "map", ref _ic[270], P2_21), "join", ref _ic[271], ((V)("L")))), "\" fill=\"none\" stroke=\"", ((dot_2149 > 0.6) ? "#f2e8ff" : "#9a88c8"), "\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((((dot_2149 > 0.6) ? 0.5 : 0.35) * k_2120))))), "\" opacity=\"", ToStr(Call(n4_20, V.Undef, ((V)((0.45 + (dot_2149 * 0.5)))))), "\"/>"));
return default;
}, 1, "", true));
Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis2166, int _argc2159, V j_2165, V _a2162, V _a2163, V _a2164, V[] _rest2160) => {
Tup a_2167 = default;
Tup b_2168 = default;
double nx_2169 = 0;
double nz_2170 = 0;
a_2167 = CallT(corner_2027, V.Undef, j_2165, ((V)(0D)), ((V)(1D)));
b_2168 = CallT(corner_2027, V.Undef, ((V)((ToNum(Add(j_2165, ((V)(1D)))) % 4D))), ((V)(0D)), ((V)(1D)));
nx_2169 = (ToNum(Add(a_2167.Get(0), b_2168.Get(0))) / 2D);
nz_2170 = (ToNum(Add(a_2167.Get(2), b_2168.Get(2))) / 2D);
if ((((0.5 * nx_2169) + (0.866 * nz_2170)) < 0D)) {
return default;
}
ed_2123.S(string.Concat("<path d=\"", ToStr(Call(quad_56, V.Undef, p_2116, Call(corner_2027, V.Undef, j_2165, ((V)(Y1_2020)), ((V)(1D))), Call(corner_2027, V.Undef, ((V)((ToNum(Add(j_2165, ((V)(1D)))) % 4D))), ((V)(Y1_2020)), ((V)(1D))), Call(corner_2027, V.Undef, ((V)((ToNum(Add(j_2165, ((V)(1D)))) % 4D))), ((V)((Y1_2020 + 34D))), ((V)(0.86))), Call(corner_2027, V.Undef, j_2165, ((V)((Y1_2020 + 34D))), ((V)(0.86))))), "\" fill=\"url(#o7fl)\" opacity=\"0.75\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.55;0.85;0.6;0.8;0.55")), ((V)(1.4)))), "</path><path d=\"", ToStr(Call(quad_56, V.Undef, p_2116, Call(corner_2027, V.Undef, j_2165, ((V)(Y0_2019)), ((V)(0.05))), Call(corner_2027, V.Undef, ((V)((ToNum(Add(j_2165, ((V)(1D)))) % 4D))), ((V)(Y0_2019)), ((V)(0.05))), Call(corner_2027, V.Undef, ((V)((ToNum(Add(j_2165, ((V)(1D)))) % 4D))), ((V)(Y1_2020)), ((V)(1D))), Call(corner_2027, V.Undef, j_2165, ((V)(Y1_2020)), ((V)(1D))))), "\" fill=\"#ff8a3a\" opacity=\"0.45\"/>"));
return default;
}, 1, "", true));
q0_2124 = CallT(p_2116, V.Undef, ((V)(0D)), ((V)(Y3_2022)), ((V)(0D)));
ed_2123.S(string.Concat("<circle cx=\"", ToStr(Call(f1_17, V.Undef, q0_2124.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, q0_2124.Get(1))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.6 * k_2120))))), "\" fill=\"#ffe0c0\" filter=\"url(#f7b)\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.4;1;0.4")), ((V)(2.4)))), "</circle>"));
return ((V)(JsStrBuf.Begin().V(GetC(W_2119, "svg", ref _ic[272])).S(back_2121.Str).S(string.Concat("<g>", ToStr(Call(atV_42, V.Undef, ((V)("translate")), Arr(((V)("0 0")), ((V)(string.Concat("0 ", ToStr(Call(f1_17, V.Undef, ((V)(((-4D) * k_2120)))))))), ((V)("0 0"))), ((V)(4.4)))), ToStr(s_2117), ed_2123.Str, "</g>")).S(front_2122.Str).End()));
return default;
}, 2, "wrap", true)).V));
Set(D_2023, "fx", Fn((V _arrowThis2178, int _argc2171, V c_2177, V _a2174, V _a2175, V _a2176, V[] _rest2172) => {
V p_2179 = default;
V k_2180 = default;
V W_2181 = default;
JsStrBuf f_2182 = null;
JsStrBuf un_2183 = null;
V defs_2184 = default;
p_2179 = GetC(c_2177, "p", ref _ic[273]);
k_2180 = GetC(c_2177, "k", ref _ic[274]);
W_2181 = Call(mkW_2026, V.Undef, p_2179);
f_2182 = JsStrBuf.Local("");
un_2183 = JsStrBuf.Local("");
defs_2184 = Add(Add(Add(Add(WDEF_69, FDEF_72), GetC(W_2181, "defs", ref _ic[275])), Call(G_46, V.Undef, ((V)("o7led")), Arr(Arr(((V)(0D)), ((V)("#ff7a22")), ((V)(0D))), Arr(((V)(0.82)), ((V)("#ff7a22")), ((V)(0D))), Arr(((V)(0.95)), ((V)("#ff9a4a")), ((V)(0.7))), Arr(((V)(1D)), ((V)("#ff7a22")), ((V)(0D)))), ((V)("cx=\"50%\" cy=\"50%\" r=\"50%\"")))), Call(L_47, V.Undef, ((V)("o7fl")), Arr(Arr(((V)(0D)), ((V)("#ff9a4a")), ((V)(0D))), Arr(((V)(1D)), ((V)("#ff7a22")), ((V)(0.7))))));
f_2182.S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((RB_2012 - 0.6))), ((V)((RB_2012 - 0.6))), ((V)(20D)), ((V)(((-PI_34) / 6D))), ((V)(((5D * PI_34) / 6D)))), "map", ref _ic[276], Fn((V _arrowThis2192, int _argc2185, V q_2191, V _a2188, V _a2189, V _a2190, V[] _rest2186) => {
return Call(P2_21, V.Undef, Call(p_2179, V.Undef, GetIdx(q_2191, 0D), ((V)(TOP_2015)), GetIdx(q_2191, 1D)));
}, 1, "", true)), "join", ref _ic[277], ((V)("L")))), "\" fill=\"none\" stroke=\"#c8b8ff\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.45 * ToNum(k_2180)))))), "\" opacity=\"0.55\"/>"));
f_2182.V(Call(smoke_77, V.Undef, Call(p_2179, V.Undef, ((V)(0D)), ((V)((WY_2014 + 30D))), ((V)(0D))), k_2180, NewObj(7).Put("seed", ((V)("obs"))).Put("n", ((V)(4D))).Put("H", ((V)(60D))).Put("col", ((V)("#ffffff"))).Put("op", ((V)(0.12))).Put("d", ((V)(6D))).Put("r1", ((V)(14D))).V));
un_2183.V(Call(glowE_78, V.Undef, p_2179, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(60D)), ((V)(60D)), ((V)("#ff8a3a")), ((V)(0.35)), ((V)(1D))));
return NewObj(4).Put("defs", defs_2184).Put("under", ((V)(un_2183.Str))).Put("front", ((V)(f_2182.Str))).Put("bb", Call(bbOf_28, V.Undef, Arr(Call(p_2179, V.Undef, ((V)(((-RB_2012) - 6D))), ((V)(0D)), ((V)(((-RB_2012) - 6D)))), Call(p_2179, V.Undef, ((V)((RB_2012 + 6D))), ((V)(0D)), ((V)((RB_2012 + 6D)))), Call(p_2179, V.Undef, ((V)(((-RB_2012) - 6D))), ((V)(0D)), ((V)((RB_2012 + 6D)))), Call(p_2179, V.Undef, ((V)((RB_2012 + 6D))), ((V)(0D)), ((V)(((-RB_2012) - 6D)))), Call(p_2179, V.Undef, ((V)(0D)), ((V)((Y3_2022 + 12D))), ((V)(0D)))), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_2023;
return default;
}, 1, "", true));
Set(N_33, "chiminea", Fn((V _arrowThis2200, int _argc2193, V S_2199, V _a2196, V _a2197, V _a2198, V[] _rest2194) => {
double BY_2201 = 0;
double R0_2202 = 0;
V TC_2203 = default;
double TM_2204 = 0;
V RG_2205 = default;
V Rb_2206 = default;
V D_2207 = default;
BY_2201 = 12D;
R0_2202 = 30D;
TC_2203 = ((V)("#c4683a"));
TM_2204 = (PI_34 / 6D);
RG_2205 = Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(3D)), ((V)(0.74))), Arr(((V)(9D)), ((V)(0.93))), Arr(((V)(17D)), ((V)(1D))), Arr(((V)(26D)), ((V)(0.95))), Arr(((V)(33D)), ((V)(0.78))), Arr(((V)(38D)), ((V)(0.56))), Arr(((V)(42D)), ((V)(0.4))), Arr(((V)(46D)), ((V)(0.3))), Arr(((V)(86D)), ((V)(0.27))), Arr(((V)(89D)), ((V)(0.31))), Arr(((V)(92D)), ((V)(0.3))));
Rb_2206 = Fn((V _arrowThis2215, int _argc2208, V y_2214, V _a2211, V _a2212, V _a2213, V[] _rest2209) => {
{
double i_2216 = 0;
i_2216 = 0D;
while (true) {
if (!((i_2216 < (ToNum(GetC(RG_2205, "length", ref _ic[278])) - 1D)))) break;
if (Le(y_2214, GetIdx(GetIdx(RG_2205, (i_2216 + 1D)), 0D))) {
return ((V)((R0_2202 * ToNum(Call(lerp_48, V.Undef, GetIdx(GetIdx(RG_2205, i_2216), 1D), GetIdx(GetIdx(RG_2205, (i_2216 + 1D)), 1D), ((V)(((ToNum(y_2214) - ToNum(GetIdx(GetIdx(RG_2205, i_2216), 0D))) / (ToNum(GetIdx(GetIdx(RG_2205, (i_2216 + 1D)), 0D)) - ToNum(GetIdx(GetIdx(RG_2205, i_2216), 0D)))))))))));
}
i_2216++;
}
}
return ((V)((R0_2202 * ToNum(GetIdx(GetIdx(RG_2205, (ToNum(GetC(RG_2205, "length", ref _ic[279])) - 1D)), 1D)))));
return default;
}, 1, "", true);
D_2207 = NewObj(4).Put("w", ((V)(70D))).Put("d", ((V)(70D))).Put("round", ((V)(1D))).Put("glow", Fn((V _arrowThis2224, int _argc2218, V _a2220, V _a2221, V _a2222, V _a2223, V[] _rest2219) => {
return NewObj(2).Put("y", ((V)(30D))).Put("r", ((V)(60D))).V;
}, 0, "glow", true)).V;
Set(D_2207, "build", Fn((V _arrowThis2232, int _argc2225, V P_2231, V _a2228, V _a2229, V _a2230, V[] _rest2226) => {
return Arr(Call(arcW_15, V.Undef, ((V)(0D)), ((V)((BY_2201 - 2D))), ((V)(0D)), ((V)(21D)), ((V)(21D)), ((V)(2.2)), ((V)(2D)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), ((V)("#1c1c1f")), Call(mt_29, V.Undef, NewObj(1).Put("n", ((V)(30D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(BY_2201)), ((V)(0D)), ((V)(R0_2202)), ((V)(46D)), TC_2203, Call(pt_32, V.Undef, NewObj(2).Put("n", ((V)(40D))).Put("rg", InvokeC(InvokeC(RG_2205, "slice", ref _ic[280], ((V)(0D)), ((V)(9D))), "map", ref _ic[281], FnTup((V _arrowThis2240, int _argc2233, V r_2239, V _a2236, V _a2237, V _a2238, V[] _rest2234) => {
return new Tup(GetIdx(r_2239, 0D), ((V)(0D)), GetIdx(r_2239, 1D));
}, 1, "", true))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((BY_2201 + 45D))), ((V)(0D)), ((V)((R0_2202 * 0.3))), ((V)(41D)), TC_2203, Call(pt_32, V.Undef, NewObj(2).Put("n", ((V)(28D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(41D)), ((V)(0D)), ((V)(0.9))))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((BY_2201 + 86D))), ((V)(0D)), ((V)((R0_2202 * 0.31))), ((V)(6D)), Call(shade7_49, V.Undef, TC_2203), Call(pt_32, V.Undef, NewObj(2).Put("n", ((V)(28D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(3D)), ((V)(0D)), ((V)(1.03))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))))).V)));
}, 1, "", true));
Set(D_2207, "fx", Fn((V _arrowThis2248, int _argc2241, V c_2247, V _a2244, V _a2245, V _a2246, V[] _rest2242) => {
V p_2249 = default;
V k_2250 = default;
JsStrBuf f_2251 = null;
JsStrBuf bk_2252 = null;
JsStrBuf un_2253 = null;
V defs_2254 = default;
V S3_2255 = default;
V outer_2256 = default;
V pth_2257 = default;
V OUT_2258 = default;
V INN_2259 = default;
V visClip_2260 = default;
JsStrBuf ins_2261 = null;
V L0_2262 = default;
V L1_2263 = default;
V L2_2264 = default;
V L3_2265 = default;
V ct_2266 = default;
double cr_2267 = 0;
p_2249 = GetC(c_2247, "p", ref _ic[282]);
k_2250 = GetC(c_2247, "k", ref _ic[283]);
f_2251 = new JsStrBuf("");
bk_2252 = new JsStrBuf("");
un_2253 = JsStrBuf.Local("");
defs_2254 = Add(Add(FDEF_72, Call(G_46, V.Undef, ((V)("c7in")), Arr(Arr(((V)(0D)), ((V)("#8a3414"))), Arr(((V)(0.55)), ((V)("#3a160c"))), Arr(((V)(1D)), ((V)("#120806")))), ((V)("cx=\"50%\" cy=\"80%\" r=\"75%\"")))), Call(L_47, V.Undef, ((V)("c7lip")), Arr(Arr(((V)(0D)), ((V)("#7a3a20"))), Arr(((V)(1D)), ((V)("#e0864a"))))));
InvokeC(Arr(((V)((TM_2204 + 0.2))), ((V)((TM_2204 + 2.3))), ((V)((TM_2204 + 4.4)))), "forEach", ref _ic[284], Fn((V _arrowThis2275, int _argc2268, V t_2274, V _a2271, V _a2272, V _a2273, V[] _rest2269) => {
V a_2276 = default;
V m_2277 = default;
V b_2278 = default;
V s_2279 = default;
a_2276 = Call(p_2249, V.Undef, ((V)((20D * FdLibm.Sin(ToNum(t_2274))))), ((V)((BY_2201 - 1D))), ((V)((20D * FdLibm.Cos(ToNum(t_2274))))));
m_2277 = Call(p_2249, V.Undef, ((V)((23D * FdLibm.Sin(ToNum(t_2274))))), ((V)(5D)), ((V)((23D * FdLibm.Cos(ToNum(t_2274))))));
b_2278 = Call(p_2249, V.Undef, ((V)((26D * FdLibm.Sin(ToNum(t_2274))))), ((V)(0.8)), ((V)((26D * FdLibm.Cos(ToNum(t_2274))))));
s_2279 = ((V)(JsStrBuf.Begin().V(Call(tube_60, V.Undef, Arr(a_2276, m_2277, b_2278), ((V)(1.6)), k_2250, ((V)("#26262a")), ((V)("#7a7a80")))).S(string.Concat("<path d=\"M", ToStr(Call(P2_21, V.Undef, b_2278)), "c", ToStr(Call(f1_17, V.Undef, ((V)((2D * ToNum(k_2250)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((0.4 * ToNum(k_2250)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((3D * ToNum(k_2250)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-2D) * ToNum(k_2250)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((1.2 * ToNum(k_2250)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-2.6) * ToNum(k_2250)))))), "\" fill=\"none\" stroke=\"#26262a\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.4 * ToNum(k_2250)))))), "\" stroke-linecap=\"round\"/>")).End()));
if (GtN(Call(facing_58, V.Undef, t_2274), (-0.1))) {
f_2251.V(s_2279);
} else {
bk_2252.V(s_2279);
}
return default;
}, 1, "", true));
S3_2255 = Fn((V _arrowThis2289, int _argc2280, V u_2286, V yr_2287, V d_2288, V _a2285, V[] _rest2281) => {
double R_2290 = 0;
double th_2291 = 0;
R_2290 = (ToNum(Call(Rb_2206, V.Undef, yr_2287)) - ToNum((d_2288 is var _t2292 && Truthy(_t2292) ? _t2292 : ((V)(0D)))));
th_2291 = (TM_2204 + (ToNum(u_2286) / Max(4D, ToNum(Call(Rb_2206, V.Undef, yr_2287)))));
return Call(p_2249, V.Undef, ((V)((R_2290 * FdLibm.Sin(th_2291)))), Add(((V)(BY_2201)), yr_2287), ((V)((R_2290 * FdLibm.Cos(th_2291)))));
return default;
}, 3, "", true);
outer_2256 = Call(Fn((V _arrowThis2299, int _argc2293, V _a2295, V _a2296, V _a2297, V _a2298, V[] _rest2294) => {
V o_2300 = default;
o_2300 = Arr();
Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis2308, int _argc2301, V i_2307, V _a2304, V _a2305, V _a2306, V[] _rest2302) => {
return InvokeC(o_2300, "push", ref _ic[285], Arr(((V)((-14D))), ((V)((5D + ((12D * ToNum(i_2307)) / 8D))))));
}, 1, "", true));
Call(rep_18, V.Undef, ((V)(17D)), Fn((V _arrowThis2316, int _argc2309, V i_2315, V _a2312, V _a2313, V _a2314, V[] _rest2310) => {
double a_2317 = 0;
a_2317 = (PI_34 + ((ToNum(i_2315) / 16D) * PI_34));
InvokeC(o_2300, "push", ref _ic[286], Arr(((V)((14D * FdLibm.Cos(a_2317)))), ((V)((17D - (9D * FdLibm.Sin(a_2317)))))));
return default;
}, 1, "", true));
Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis2325, int _argc2318, V i_2324, V _a2321, V _a2322, V _a2323, V[] _rest2319) => {
return InvokeC(o_2300, "push", ref _ic[287], Arr(((V)(14D)), ((V)((17D - ((12D * ToNum(i_2324)) / 8D))))));
}, 1, "", true));
return o_2300;
return default;
}, 0, "", true), V.Undef);
pth_2257 = Fn((V _arrowThis2334, int _argc2326, V pts_2332, V d_2333, V _a2330, V _a2331, V[] _rest2327) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_2332, "map", ref _ic[288], Fn((V _arrowThis2346, int _argc2335, V _a2337, V _a2338, V _a2339, V _a2340, V[] _rest2336) => {
V u_2343 = default;
V y_2345 = default;
{ V _t2341 = ListOf(_a2337);
{ V _t2342 = GetIdx(_t2341, 0D);
u_2343 = _t2342; }
{ V _t2344 = GetIdx(_t2341, 1D);
y_2345 = _t2344; }
}
return Call(P2_21, V.Undef, Call(S3_2255, V.Undef, u_2343, y_2345, d_2333));
}, 1, "", true)), "join", ref _ic[289], ((V)("L")))).S("Z").End()));
}, 2, "", true);
OUT_2258 = Call(pth_2257, V.Undef, outer_2256, ((V)((-0.2))));
INN_2259 = Call(pth_2257, V.Undef, InvokeC(outer_2256, "map", ref _ic[290], FnTup((V _arrowThis2358, int _argc2347, V _a2349, V _a2350, V _a2351, V _a2352, V[] _rest2348) => {
V u_2355 = default;
V y_2357 = default;
{ V _t2353 = ListOf(_a2349);
{ V _t2354 = GetIdx(_t2353, 0D);
u_2355 = _t2354; }
{ V _t2356 = GetIdx(_t2353, 1D);
y_2357 = _t2356; }
}
return new Tup(((V)((ToNum(u_2355) * 0.84))), ((V)((6D + ((ToNum(y_2357) - 5D) * 0.86)))));
}, 1, "", true)), ((V)(3.4)));
{
JsStrBuf bnd_2359 = null;
V vis_2360 = default;
V line_2361 = default;
bnd_2359 = new JsStrBuf("");
vis_2360 = Fn((V _arrowThis2369, int _argc2362, V yr_2368, V _a2365, V _a2366, V _a2367, V[] _rest2363) => {
return Call(rep_18, V.Undef, ((V)(37D)), Fn((V _arrowThis2377, int _argc2370, V i_2376, V _a2373, V _a2374, V _a2375, V[] _rest2371) => {
return ((V)((((-1.5) + (ToNum(i_2376) / 12D)) * ToNum(Call(Rb_2206, V.Undef, yr_2368)))));
}, 1, "", true));
}, 1, "", true);
line_2361 = Fn((V _arrowThis2387, int _argc2378, V yr_2384, V col_2385, V w_2386, V _a2383, V[] _rest2379) => {
return ((V)(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(Call(vis_2360, V.Undef, yr_2384), "map", ref _ic[291], Fn((V _arrowThis2395, int _argc2388, V u_2394, V _a2391, V _a2392, V _a2393, V[] _rest2389) => {
return Call(P2_21, V.Undef, Call(S3_2255, V.Undef, u_2394, yr_2384, ((V)((-0.1)))));
}, 1, "", true)), "join", ref _ic[292], ((V)("L")))), "\" fill=\"none\" stroke=\"", ToStr(col_2385), "\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(w_2386) * ToNum(k_2250)))))), "\" stroke-linecap=\"round\"/>")));
}, 3, "", true);
bnd_2359.V(Add(Call(line_2361, V.Undef, ((V)(29.6)), ((V)("#2a5aa8")), ((V)(0.9))), Call(line_2361, V.Undef, ((V)(36D)), ((V)("#2a5aa8")), ((V)(0.9))))).S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(Call(vis_2360, V.Undef, ((V)(32.8))), "map", ref _ic[293], Fn((V _arrowThis2404, int _argc2396, V u_2402, V i_2403, V _a2400, V _a2401, V[] _rest2397) => {
return Call(P2_21, V.Undef, Call(S3_2255, V.Undef, u_2402, ((V)((NumTruthy((ToNum(i_2403) % 2D)) ? 31.2 : 34.4))), ((V)((-0.1)))));
}, 2, "", true)), "join", ref _ic[294], ((V)("L")))), "\" fill=\"none\" stroke=\"#f6efe0\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.7 * ToNum(k_2250)))))), "\" stroke-linejoin=\"round\"/>"));
InvokeC(Call(vis_2360, V.Undef, ((V)(32.8))), "forEach", ref _ic[295], Fn((V _arrowThis2413, int _argc2405, V u_2411, V i_2412, V _a2409, V _a2410, V[] _rest2406) => {
Tup q_2414 = default;
if (NumTruthy((ToNum(i_2412) % 2D))) {
return default;
}
q_2414 = CallT(S3_2255, V.Undef, u_2411, ((V)(32.8)), ((V)((-0.1))));
bnd_2359.S(string.Concat("<circle cx=\"", ToStr(Call(f1_17, V.Undef, q_2414.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, q_2414.Get(1))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.55 * ToNum(k_2250)))))), "\" fill=\"", (NumTruthy((ToNum(i_2412) % 4D)) ? "#f2c14a" : "#2fa89a"), "\"/>"));
return default;
}, 2, "", true));
f_2251.S(bnd_2359.Str);
}
visClip_2260 = ((V)(""));
f_2251.S(string.Concat("<path d=\"", ToStr(OUT_2258), "\" fill=\"url(#c7lip)\"/><path d=\"", ToStr(INN_2259), "\" fill=\"url(#c7in)\"/>"));
ins_2261 = new JsStrBuf("");
L0_2262 = Call(S3_2255, V.Undef, ((V)((-8D))), ((V)(7.4)), ((V)(9D)));
L1_2263 = Call(S3_2255, V.Undef, ((V)(8D)), ((V)(8.2)), ((V)(8D)));
L2_2264 = Call(S3_2255, V.Undef, ((V)((-7D))), ((V)(8.4)), ((V)(6D)));
L3_2265 = Call(S3_2255, V.Undef, ((V)(7D)), ((V)(7.2)), ((V)(11D)));
ins_2261.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(Add(GetIdx(L0_2262, 0D), GetIdx(L1_2263, 0D))) / 2D))))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)(((ToNum(Add(GetIdx(L0_2262, 1D), GetIdx(L1_2263, 1D))) / 2D) + (1.4 * ToNum(k_2250))))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((11D * ToNum(k_2250)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((2.6 * ToNum(k_2250)))))), "\" fill=\"#ff6a1a\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.7;0.9;0.6")), ((V)(1.1)))), "</ellipse>"));
InvokeC(Arr(Arr(L0_2262, L1_2263), Arr(L2_2264, L3_2265)), "forEach", ref _ic[296], Fn((V _arrowThis2426, int _argc2415, V _a2417, V _a2418, V _a2419, V _a2420, V[] _rest2416) => {
V a_2423 = default;
V b_2425 = default;
{ V _t2421 = ListOf(_a2417);
{ V _t2422 = GetIdx(_t2421, 0D);
a_2423 = _t2422; }
{ V _t2424 = GetIdx(_t2421, 1D);
b_2425 = _t2424; }
}
return ((V)(ins_2261.S(string.Concat("<path d=\"M", ToStr(Call(P2_21, V.Undef, a_2423)), "L", ToStr(Call(P2_21, V.Undef, b_2425)), "\" stroke=\"#2a1608\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((3.6 * ToNum(k_2250)))))), "\" stroke-linecap=\"round\"/><path d=\"M", ToStr(Call(P2_21, V.Undef, a_2423)), "L", ToStr(Call(P2_21, V.Undef, b_2425)), "\" stroke=\"#5a3418\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((2.6 * ToNum(k_2250)))))), "\" stroke-linecap=\"round\"/><path d=\"M", ToStr(Call(P2_21, V.Undef, a_2423)), "L", ToStr(Call(P2_21, V.Undef, b_2425)), "\" stroke=\"#ff7a2a\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.5 * ToNum(k_2250)))))), "\" stroke-dasharray=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.4 * ToNum(k_2250)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((2D * ToNum(k_2250)))))), "\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.4;1;0.5")), ((V)(0.9)))), "</path><circle cx=\"", ToStr(Call(f1_17, V.Undef, GetIdx(b_2425, 0D))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, GetIdx(b_2425, 1D))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.3 * ToNum(k_2250)))))), "\" fill=\"#ff9a3a\"/>")).Str));
}, 1, "", true));
ins_2261.V(Call(flames_76, V.Undef, Call(S3_2255, V.Undef, ((V)(0D)), ((V)(8.6)), ((V)(7D))), ((V)((ToNum(k_2250) * 0.95))), NewObj(6).Put("seed", ((V)("chim"))).Put("n", ((V)(6D))).Put("sp", ((V)(8D))).Put("h", ((V)(20D))).Put("w", ((V)(3.6))).Put("emb", ((V)(3D))).V));
f_2251.S(string.Concat("<g clip-path=\"url(#c7m)\">", ins_2261.Str, "</g>")).S(string.Concat("<path d=\"", ToStr(INN_2259), "\" fill=\"none\" stroke=\"#2a120a\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.6 * ToNum(k_2250)))))), "\" opacity=\"0.7\"/>"));
ct_2266 = Call(p_2249, V.Undef, ((V)(0D)), ((V)((BY_2201 + 92D))), ((V)(0D)));
cr_2267 = (ToNum(Call(Rb_2206, V.Undef, ((V)(92D)))) - 2D);
f_2251.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, GetIdx(ct_2266, 0D))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, GetIdx(ct_2266, 1D))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)(((cr_2267 * ToNum(k_2250)) * 1.02))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((((cr_2267 * ToNum(k_2250)) * ToNum(GetC(X_9, "SA", ref _ic[297]))) * 1.02))))), "\" fill=\"#2a120a\"/><ellipse cx=\"", ToStr(Call(f1_17, V.Undef, GetIdx(ct_2266, 0D))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, GetIdx(ct_2266, 1D))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)(((cr_2267 * ToNum(k_2250)) * 0.6))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((((cr_2267 * ToNum(k_2250)) * ToNum(GetC(X_9, "SA", ref _ic[298]))) * 0.6))))), "\" fill=\"#ff7a2a\" opacity=\"0.7\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.4;0.85;0.5")), ((V)(1.4)))), "</ellipse>"));
f_2251.V(Call(smoke_77, V.Undef, ct_2266, k_2250, NewObj(8).Put("seed", ((V)("chs"))).Put("n", ((V)(5D))).Put("H", ((V)(50D))).Put("col", ((V)("#9a948e"))).Put("op", ((V)(0.38))).Put("d", ((V)(4.6))).Put("r1", ((V)(11D))).Put("drift", ((V)(18D))).V)).S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_21, V.Undef, ct_2266)), ") scale(", ToStr(Call(n4_20, V.Undef, k_2250)), ")\">", ToStr(Call(embers_75, V.Undef, Call(rng_19, V.Undef, ((V)("che"))), ((V)(4D)), ((V)(6D)), ((V)(8D)))), "</g>"));
un_2253.V(Call(glowE_78, V.Undef, p_2249, ((V)((34D * FdLibm.Sin(TM_2204)))), ((V)(0D)), ((V)((34D * FdLibm.Cos(TM_2204)))), ((V)(26D)), ((V)(18D)), ((V)("#ff8a3a")), ((V)(0.45)), ((V)(1D))));
return NewObj(5).Put("defs", ((V)(JsStrBuf.Begin().V(defs_2254).S(string.Concat("<clipPath id=\"c7m\"><path d=\"", ToStr(INN_2259), "\"/></clipPath>")).V(visClip_2260).End()))).Put("back", ((V)(bk_2252.Str))).Put("under", ((V)(un_2253.Str))).Put("front", ((V)(f_2251.Str))).Put("bb", Call(bbOf_28, V.Undef, Arr(Call(p_2249, V.Undef, ((V)((-34D))), ((V)(0D)), ((V)((-34D)))), Call(p_2249, V.Undef, ((V)(34D)), ((V)(0D)), ((V)(34D))), Call(p_2249, V.Undef, ((V)((-34D))), ((V)(0D)), ((V)(34D))), Call(p_2249, V.Undef, ((V)(34D)), ((V)(0D)), ((V)((-34D)))), Call(p_2249, V.Undef, ((V)(0D)), ((V)(((BY_2201 + 92D) + 50D))), ((V)(0D))), Call(p_2249, V.Undef, ((V)(18D)), ((V)(((BY_2201 + 92D) + 50D))), ((V)(0D)))), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_2207;
return default;
}, 1, "", true));
Set(N_33, "bowlPit", Fn((V _arrowThis2434, int _argc2427, V S_2433, V _a2430, V _a2431, V _a2432, V[] _rest2428) => {
V lit_2435 = default;
double BY_2436 = 0;
double RT_2437 = 0;
double LY_2438 = 0;
double LR_2439 = 0;
double LI_2440 = 0;
double AY_2441 = 0;
V STL_2442 = default;
V D_2443 = default;
lit_2435 = Call(isPlay_38, V.Undef, S_2433);
BY_2436 = 13D;
RT_2437 = 33D;
LY_2438 = 31.2;
LR_2439 = 37.5;
LI_2440 = 32D;
AY_2441 = 21D;
STL_2442 = ((V)("#34363b"));
D_2443 = NewObj(4).Put("w", ((V)(84D))).Put("d", ((V)(84D))).Put("round", ((V)(1D))).Put("glow", (Truthy(lit_2435) ? Fn((V _arrowThis2450, int _argc2444, V _a2446, V _a2447, V _a2448, V _a2449, V[] _rest2445) => {
return NewObj(2).Put("y", ((V)(30D))).Put("r", ((V)(70D))).V;
}, 0, "", true) : V.Undef)).V;
Set(D_2443, "build", FnTup((V _arrowThis2458, int _argc2451, V P_2457, V _a2454, V _a2455, V _a2456, V[] _rest2452) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(10.5)), ((V)(0D)), ((V)(9D)), ((V)(2.6)), ((V)("#222428")), Call(mt_29, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(BY_2436)), ((V)(0D)), ((V)(RT_2437)), ((V)(17D)), STL_2442, Call(mt_29, V.Undef, NewObj(3).Put("n", ((V)(44D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.42))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(17D)), ((V)(0D)), ((V)(1D))))).Put("shine", ((V)(1D))).V)), Call(arcW_15, V.Undef, ((V)(0D)), ((V)((LY_2438 - 1.6))), ((V)(0D)), ((V)(LR_2439)), ((V)(LR_2439)), ((V)((LR_2439 - LI_2440))), ((V)(1.6)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), ((V)("#2a2c30")), Call(mt_29, V.Undef, NewObj(2).Put("n", ((V)(52D))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
Set(D_2443, "fx", Fn((V _arrowThis2466, int _argc2459, V c_2465, V _a2462, V _a2463, V _a2464, V[] _rest2460) => {
V p_2467 = default;
V k_2468 = default;
JsStrBuf f_2469 = null;
JsStrBuf bk_2470 = null;
JsStrBuf un_2471 = null;
V defs_2472 = default;
JsStrBuf ins_2473 = null;
V RR_2474 = default;
V log_2475 = default;
p_2467 = GetC(c_2465, "p", ref _ic[299]);
k_2468 = GetC(c_2465, "k", ref _ic[300]);
f_2469 = new JsStrBuf("");
bk_2470 = new JsStrBuf("");
un_2471 = JsStrBuf.Local("");
defs_2472 = ((V)(JsStrBuf.Begin().V(Add(Add(FDEF_72, Call(G_46, V.Undef, ((V)("b7in")), Arr(Arr(((V)(0D)), ((V)("#151517"))), Arr(((V)(0.6)), ((V)("#1e1f22"))), Arr(((V)(0.85)), ((V)("#3a3c41"))), Arr(((V)(1D)), ((V)("#55585e")))), ((V)("cx=\"50%\" cy=\"58%\" r=\"55%\"")))), Call(G_46, V.Undef, ((V)("b7ash")), Arr(Arr(((V)(0D)), ((V)((Truthy(lit_2435) ? "#ff7a2a" : "#45413d")))), Arr(((V)(0.5)), ((V)((Truthy(lit_2435) ? "#a8422a" : "#5e5953")))), Arr(((V)(1D)), ((V)((Truthy(lit_2435) ? "#b8b2aa" : "#857f77"))))), ((V)("cx=\"50%\" cy=\"50%\" r=\"50%\""))))).S(string.Concat("<clipPath id=\"b7rim\"><path d=\"", ToStr(Call(sp_55, V.Undef, p_2467, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(LI_2440)), ((V)(LI_2440)), ((V)(60D))), ((V)(LY_2438)))), "\"/></clipPath><clipPath id=\"b7up\"><path d=\"", ToStr(Call(aboveFront_59, V.Undef, p_2467, ((V)(LR_2439)), ((V)(LY_2438)))), "\"/></clipPath>")).End()));
InvokeC(Arr(((V)((PI_34 / 12D))), ((V)(((PI_34 / 12D) + (PI_34 / 2D)))), ((V)(((PI_34 / 12D) + PI_34))), ((V)(((PI_34 / 12D) + (1.5 * PI_34))))), "forEach", ref _ic[301], Fn((V _arrowThis2483, int _argc2476, V t_2482, V _a2479, V _a2480, V _a2481, V[] _rest2477) => {
V pts_2484 = default;
V s_2485 = default;
pts_2484 = Arr(Call(p_2467, V.Undef, ((V)((10D * FdLibm.Sin(ToNum(t_2482))))), ((V)(11D)), ((V)((10D * FdLibm.Cos(ToNum(t_2482)))))), Call(p_2467, V.Undef, ((V)((24D * FdLibm.Sin(ToNum(t_2482))))), ((V)(9.5)), ((V)((24D * FdLibm.Cos(ToNum(t_2482)))))), Call(p_2467, V.Undef, ((V)((33D * FdLibm.Sin(ToNum(t_2482))))), ((V)(0.8)), ((V)((33D * FdLibm.Cos(ToNum(t_2482)))))));
s_2485 = ((V)(JsStrBuf.Begin().V(Call(tube_60, V.Undef, pts_2484, ((V)(1.9)), k_2468, ((V)("#2c2e33")), ((V)("#8a8f98")))).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, GetIdx(GetIdx(pts_2484, 2D), 0D))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, Add(GetIdx(GetIdx(pts_2484, 2D), 1D), ((V)((0.4 * ToNum(k_2468))))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((2.6 * ToNum(k_2468)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.1 * ToNum(k_2468)))))), "\" fill=\"#141416\"/>")).End()));
if (GtN(Call(facing_58, V.Undef, t_2482), 0D)) {
f_2469.V(s_2485);
} else {
bk_2470.V(s_2485);
}
return default;
}, 1, "", true));
Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis2493, int _argc2486, V i_2492, V _a2489, V _a2490, V _a2491, V[] _rest2487) => {
double th_2494 = 0;
Tup q_2495 = default;
th_2494 = ((-0.9) + (ToNum(i_2492) * 0.4));
if (LtN(Call(facing_58, V.Undef, ((V)(th_2494))), 0.1)) {
return default;
}
q_2495 = CallT(p_2467, V.Undef, ((V)(((RT_2437 - 0.5) * FdLibm.Sin(th_2494)))), ((V)((LY_2438 - 4.5))), ((V)(((RT_2437 - 0.5) * FdLibm.Cos(th_2494)))));
f_2469.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, q_2495.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, q_2495.Get(1))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((5D * ToNum(k_2468)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((2.2 * ToNum(k_2468)))))), "\" fill=\"#0c0c0e\" opacity=\"0.4\" filter=\"url(#f7b)\"/>"));
return default;
}, 1, "", true));
ins_2473 = new JsStrBuf(string.Concat("<path d=\"", ToStr(Call(sp_55, V.Undef, p_2467, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(LI_2440)), ((V)(LI_2440)), ((V)(60D))), ((V)(LY_2438)))), "\" fill=\"url(#b7in)\"/><g transform=\"", ToStr(Call(planeH_25, V.Undef, p_2467, ((V)(AY_2441)))), "\"><ellipse rx=\"24\" ry=\"24\" fill=\"url(#b7ash)\"/>"));
RR_2474 = Call(rng_19, V.Undef, ((V)("pitc")));
Call(rep_18, V.Undef, ((V)(26D)), Fn((V _arrowThis2503, int _argc2496, V i_2502, V _a2499, V _a2500, V _a2501, V[] _rest2497) => {
double a_2504 = 0;
double r_2505 = 0;
double x_2506 = 0;
double z_2507 = 0;
a_2504 = ((ToNum(Call(RR_2474, V.Undef)) * 2D) * PI_34);
r_2505 = (System.Math.Sqrt(ToNum(Call(RR_2474, V.Undef))) * 20D);
x_2506 = (r_2505 * FdLibm.Cos(a_2504));
z_2507 = (r_2505 * FdLibm.Sin(a_2504));
ins_2473.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, ((V)(x_2506)))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, ((V)(z_2507)))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, Add(((V)(1.4)), Call(RR_2474, V.Undef)))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.1 + (ToNum(Call(RR_2474, V.Undef)) * 0.8)))))), "\" fill=\"", (Truthy(lit_2435) ? (NumTruthy((ToNum(i_2502) % 3D)) ? "#ff5a1a" : "#ffb347") : (NumTruthy((ToNum(i_2502) % 3D)) ? "#1d1c1b" : "#3a3836")), "\">", ToStr((Truthy(lit_2435) ? Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.55;1;0.6")), Call(n4_20, V.Undef, Add(((V)(0.8)), Call(RR_2474, V.Undef))), Call(n4_20, V.Undef, ((V)((-ToNum(Call(RR_2474, V.Undef))))))) : ((V)("")))), "</ellipse>"));
return default;
}, 1, "", true));
ins_2473.S("</g>");
log_2475 = Fn((V _arrowThis2516, int _argc2508, V a_2514, V b_2515, V _a2512, V _a2513, V[] _rest2509) => {
V A_2517 = default;
V Bq_2518 = default;
A_2517 = CallSpread(p_2467, V.Undef, new ArrBuilder().Spread(a_2514).V);
Bq_2518 = CallSpread(p_2467, V.Undef, new ArrBuilder().Spread(b_2515).V);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(P2_21, V.Undef, A_2517)), "L", ToStr(Call(P2_21, V.Undef, Bq_2518)), "\" stroke=\"#1a120c\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((4.8 * ToNum(k_2468)))))), "\" stroke-linecap=\"round\"/><path d=\"M", ToStr(Call(P2_21, V.Undef, A_2517)), "L", ToStr(Call(P2_21, V.Undef, Bq_2518)), "\" stroke=\"", (Truthy(lit_2435) ? "#3a2416" : "#6e4a2c"), "\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((3.8 * ToNum(k_2468)))))), "\" stroke-linecap=\"round\"/><path d=\"M", ToStr(Call(P2_21, V.Undef, A_2517)), "L", ToStr(Call(P2_21, V.Undef, Bq_2518)), "\" stroke=\"", (Truthy(lit_2435) ? "#ff6a1a" : "#9a7048"), "\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.6 * ToNum(k_2468)))))), "\" stroke-dasharray=\"", ToStr(Call(f1_17, V.Undef, ((V)((2D * ToNum(k_2468)))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((1.6 * ToNum(k_2468)))))), "\" transform=\"translate(0 ", ToStr(Call(f1_17, V.Undef, ((V)(((-0.9) * ToNum(k_2468)))))), ")\">", ToStr((Truthy(lit_2435) ? Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.4;1;0.5")), ((V)(1D))) : ((V)("")))), "</path><circle cx=\"", ToStr(Call(f1_17, V.Undef, GetIdx(Bq_2518, 0D))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, GetIdx(Bq_2518, 1D))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.9 * ToNum(k_2468)))))), "\" fill=\"", (Truthy(lit_2435) ? "#ff8a3a" : "#d1aa78"), "\" stroke=\"#5a3a20\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.3 * ToNum(k_2468)))))), "\"/><circle cx=\"", ToStr(Call(f1_17, V.Undef, GetIdx(Bq_2518, 0D))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, GetIdx(Bq_2518, 1D))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.9 * ToNum(k_2468)))))), "\" fill=\"none\" stroke=\"#8a5a34\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.2 * ToNum(k_2468)))))), "\"/>")));
return default;
}, 2, "", true);
ins_2473.V(Add(Add(Call(log_2475, V.Undef, Arr(((V)((-15D))), ((V)(22.5)), ((V)((-4D)))), Arr(((V)(14D)), ((V)(25.5)), ((V)(5D)))), Call(log_2475, V.Undef, Arr(((V)((-9D))), ((V)(23.5)), ((V)(12D))), Arr(((V)(12D)), ((V)(26D)), ((V)((-9D)))))), Call(log_2475, V.Undef, Arr(((V)(2D)), ((V)(22.5)), ((V)((-15D)))), Arr(((V)((-1D))), ((V)(27.5)), ((V)(12D))))));
f_2469.S(string.Concat("<g clip-path=\"url(#b7rim)\">", ins_2473.Str, "</g>"));
if (Truthy(lit_2435)) {
f_2469.S(string.Concat("<g clip-path=\"url(#b7up)\">", ToStr(Add(Add(Call(flames_76, V.Undef, Call(p_2467, V.Undef, ((V)(0D)), ((V)(25D)), ((V)(0D))), k_2468, NewObj(6).Put("seed", ((V)("pit"))).Put("n", ((V)(7D))).Put("sp", ((V)(11D))).Put("h", ((V)(28D))).Put("w", ((V)(3.8))).Put("emb", ((V)(6D))).V), Call(flames_76, V.Undef, Call(p_2467, V.Undef, ((V)((-10D))), ((V)(23D)), ((V)(6D))), ((V)((ToNum(k_2468) * 0.7))), NewObj(6).Put("seed", ((V)("pit2"))).Put("n", ((V)(3D))).Put("sp", ((V)(4D))).Put("h", ((V)(16D))).Put("noGlow", ((V)(1D))).Put("emb", ((V)(0D))).V)), Call(flames_76, V.Undef, Call(p_2467, V.Undef, ((V)(10D)), ((V)(23D)), ((V)((-4D)))), ((V)((ToNum(k_2468) * 0.7))), NewObj(6).Put("seed", ((V)("pit3"))).Put("n", ((V)(3D))).Put("sp", ((V)(4D))).Put("h", ((V)(15D))).Put("noGlow", ((V)(1D))).Put("emb", ((V)(0D))).V))), "</g>"));
f_2469.S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((LI_2440 + 0.5))), ((V)((LI_2440 + 0.5))), ((V)(20D)), ((V)(((5D * PI_34) / 6D))), ((V)(((11D * PI_34) / 6D)))), "map", ref _ic[302], Fn((V _arrowThis2526, int _argc2519, V q_2525, V _a2522, V _a2523, V _a2524, V[] _rest2520) => {
return Call(P2_21, V.Undef, Call(p_2467, V.Undef, GetIdx(q_2525, 0D), ((V)(LY_2438)), GetIdx(q_2525, 1D)));
}, 1, "", true)), "join", ref _ic[303], ((V)("L")))), "\" fill=\"none\" stroke=\"#ff9a4a\" stroke-width=\"", ToStr(Call(f1_17, V.Undef, ((V)((1.4 * ToNum(k_2468)))))), "\" opacity=\"0.55\" filter=\"url(#f7b)\"/>"));
f_2469.V(Call(smoke_77, V.Undef, Call(p_2467, V.Undef, ((V)(0D)), ((V)(52D)), ((V)(0D))), k_2468, NewObj(7).Put("seed", ((V)("pits"))).Put("n", ((V)(6D))).Put("H", ((V)(60D))).Put("op", ((V)(0.3))).Put("d", ((V)(5D))).Put("r1", ((V)(14D))).Put("drift", ((V)(16D))).V));
un_2471.V(Call(glowE_78, V.Undef, p_2467, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(52D)), ((V)(52D)), ((V)("#ff8a3a")), ((V)(0.5)), ((V)(1D))));
}
f_2469.V(Add(Add(Call(tube_60, V.Undef, Arr(Call(p_2467, V.Undef, ((V)((-30D))), ((V)(0.6)), ((V)(28D))), Call(p_2467, V.Undef, ((V)((-27D))), ((V)(31.4)), ((V)(17D)))), ((V)(0.8)), k_2468, ((V)("#3a3c42")), ((V)("#a0a6b0"))), Call(tube_60, V.Undef, Arr(Call(p_2467, V.Undef, ((V)((-27D))), ((V)(31.4)), ((V)(17D))), Call(p_2467, V.Undef, ((V)((-26.2))), ((V)(34D)), ((V)(15.4)))), ((V)(1.3)), k_2468, ((V)("#6e4a2c")), ((V)("#c09060")))), Call(tube_60, V.Undef, Arr(Call(p_2467, V.Undef, ((V)((-30D))), ((V)(0.6)), ((V)(28D))), Call(p_2467, V.Undef, ((V)((-32.4))), ((V)(2.6)), ((V)(29.4)))), ((V)(0.8)), k_2468, ((V)("#3a3c42")), ((V)("#a0a6b0")))));
return NewObj(5).Put("defs", defs_2472).Put("back", ((V)(bk_2470.Str))).Put("under", ((V)(un_2471.Str))).Put("front", ((V)(f_2469.Str))).Put("bb", Call(bbOf_28, V.Undef, Arr(Call(p_2467, V.Undef, ((V)((-40D))), ((V)(0D)), ((V)((-40D)))), Call(p_2467, V.Undef, ((V)(40D)), ((V)(0D)), ((V)(40D))), Call(p_2467, V.Undef, ((V)((-40D))), ((V)(0D)), ((V)(40D))), Call(p_2467, V.Undef, ((V)(40D)), ((V)(0D)), ((V)((-40D)))), Call(p_2467, V.Undef, ((V)(0D)), ((V)((Truthy(lit_2435) ? 112D : 34D))), ((V)(0D)))), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_2443;
return default;
}, 1, "", true));
Set(N_33, "kettle", Fn((V _arrowThis2534, int _argc2527, V S_2533, V _a2530, V _a2531, V _a2532, V[] _rest2528) => {
double TM0_2535 = 0;
V lit_2536 = default;
V RED_2537 = default;
double BY_2538 = 0;
double BR_2539 = 0;
double RY_2540 = 0;
V LID_2541 = default;
V D_2542 = default;
V LEG_2543 = default;
V closedLid_2544 = default;
V hungLid_2545 = default;
TM0_2535 = (PI_34 / 6D);
lit_2536 = Call(isPlay_38, V.Undef, S_2533);
RED_2537 = ((V)("#c41e26"));
BY_2538 = 40D;
BR_2539 = 27D;
RY_2540 = 58.8;
LID_2541 = Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.96))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.84))), Arr(((V)(15D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(18D)), ((V)(0D)), ((V)(0.3))), Arr(((V)(19D)), ((V)(0D)), ((V)(0.1))));
D_2542 = NewObj(3).Put("w", ((V)(80D))).Put("d", ((V)(80D))).Put("round", ((V)(1D))).V;
LEG_2543 = Arr(((V)((PI_34 / 6D))), ((V)(((PI_34 / 6D) + 2.1))), ((V)(((PI_34 / 6D) + 4.2))));
Set(D_2542, "build", FnTup((V _arrowThis2553, int _argc2546, V P_2552, V _a2549, V _a2550, V _a2551, V[] _rest2547) => {
return new Tup(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(BY_2538)), ((V)(0D)), ((V)(BR_2539)), ((V)(18D)), RED_2537, Call(cer_31, V.Undef, NewObj(3).Put("n", ((V)(44D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.32))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.66))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(18D)), ((V)(0D)), ((V)(1D))))).Put("shine", ((V)(1D))).V)), Call(arcW_15, V.Undef, ((V)(0D)), ((V)((RY_2540 - 1.4))), ((V)(0D)), ((V)((BR_2539 + 0.6))), ((V)((BR_2539 + 0.6))), ((V)(1.4)), ((V)(1.4)), ((V)(4.4)), ((V)((4.4 + (2D * PI_34)))), CH_36, Call(mt_29, V.Undef, NewObj(2).Put("n", ((V)(44D))).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(31D)), ((V)(0D)), ((V)(10D)), ((V)(4D)), CH_36, Call(mt_29, V.Undef, NewObj(3).Put("n", ((V)(24D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.72))), Arr(((V)(4D)), ((V)(0D)), ((V)(1D))))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
closedLid_2544 = Fn((V _arrowThis2561, int _argc2554, V P_2560, V _a2557, V _a2558, V _a2559, V[] _rest2555) => {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(RY_2540)), ((V)(0D)), ((V)((BR_2539 + 0.6))), ((V)(19D)), RED_2537, Call(cer_31, V.Undef, NewObj(3).Put("n", ((V)(44D))).Put("rg", LID_2541).Put("shine", ((V)(1D))).V)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((RY_2540 + 17.6))), ((V)(0D)), ((V)(6D)), ((V)(1.4)), CH_36, Call(mt_29, V.Undef, NewObj(2).Put("n", ((V)(18D))).Put("shine", ((V)(1D))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)((RY_2540 + 20.6))), ((V)(9D)), ((V)(18D)), ((V)(2.6)), ((V)(3.2)), ((V)("#1a1a1d")), Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(1.3))).V)), Call(box_12, V.Undef, ((V)((-7D))), ((V)((RY_2540 + 16.6))), ((V)(9D)), ((V)(1.4)), ((V)(4.2)), ((V)(1.4)), CH_36, Call(mt_29, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(box_12, V.Undef, ((V)(7D)), ((V)((RY_2540 + 16.6))), ((V)(9D)), ((V)(1.4)), ((V)(4.2)), ((V)(1.4)), CH_36, Call(mt_29, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
}, 1, "", true);
hungLid_2545 = FnTup((V _arrowThis2569, int _argc2562, V P_2568, V _a2565, V _a2566, V _a2567, V[] _rest2563) => {
return new Tup(Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(48D)))).Put("a", ((V)((BR_2539 + 0.6)))).Put("b", ((V)((BR_2539 + 0.6)))).Put("n", ((V)(44D))).Put("rings", InvokeC(LID_2541, "map", ref _ic[304], FnTup((V _arrowThis2577, int _argc2570, V r_2576, V _a2573, V _a2574, V _a2575, V[] _rest2571) => {
return new Tup(Add(((V)((BR_2539 + 2D))), GetIdx(r_2576, 0D)), ((V)(0D)), GetIdx(r_2576, 2D));
}, 1, "", true))).Put("col", RED_2537).Put("mat", ((V)("cer"))).Put("shine", ((V)(1D))).V), Call(solid_11, V.Undef, NewObj(10).Put("ax", ((V)("x"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)(0D)), ((V)(48D)))).Put("a", ((V)(6D))).Put("b", ((V)(6D))).Put("n", ((V)(18D))).Put("rings", Arr(Arr(((V)((BR_2539 + 19.6))), ((V)(0D))), Arr(((V)((BR_2539 + 21D))), ((V)(0D))))).Put("col", CH_36).Put("mat", ((V)("metal"))).Put("shine", ((V)(1D))).V));
}, 1, "", true);
Set(D_2542, "layers", (Truthy((lit_2536 is var _t2596 && !Truthy(_t2596) ? _t2596 : GetC(G("window"), "R7END", ref _ic[305]))) ? Arr(NewObj(1).Put("build", hungLid_2545).V) : (Truthy(lit_2536) ? Arr(NewObj(2).Put("build", closedLid_2544).Put("wrap", Fn((V _arrowThis2586, int _argc2578, V p_2584, V s_2585, V _a2582, V _a2583, V[] _rest2579) => {
return ((V)(string.Concat("<g>", ToStr(Call(once_43, V.Undef, ((V)("opacity")), ((V)("1;1;0")), ((V)("0;0.4;1")), ((V)(0.7)))), "<g>", ToStr(Call(onceT_44, V.Undef, ((V)("translate")), ((V)("0 0;0 -14;12 -20")), ((V)("0;0.6;1")), ((V)(0.7)))), ToStr(s_2585), "</g></g>")));
}, 2, "wrap", true)).V, NewObj(2).Put("build", hungLid_2545).Put("wrap", Fn((V _arrowThis2595, int _argc2587, V p_2593, V s_2594, V _a2591, V _a2592, V[] _rest2588) => {
return ((V)(string.Concat("<g opacity=\"0\">", ToStr(Call(once_43, V.Undef, ((V)("opacity")), ((V)("0;0;1")), ((V)("0;0.5;1")), ((V)(0.9)))), ToStr(s_2594), "</g>")));
}, 2, "wrap", true)).V) : Arr(NewObj(1).Put("build", closedLid_2544).V))));
Set(D_2542, "fx", Fn((V _arrowThis2604, int _argc2597, V c_2603, V _a2600, V _a2601, V _a2602, V[] _rest2598) => {
V p_2605 = default;
V k_2606 = default;
JsStrBuf f_2607 = null;
JsStrBuf bk_2608 = null;
JsStrBuf un_2609 = null;
JsStrBuf defs_2610 = null;
p_2605 = GetC(c_2603, "p", ref _ic[306]);
k_2606 = GetC(c_2603, "k", ref _ic[307]);
f_2607 = new JsStrBuf("");
bk_2608 = new JsStrBuf("");
un_2609 = JsStrBuf.Local("");
defs_2610 = JsStrBuf.Local(JsStrBuf.Begin().V(Add(FDEF_72, Call(G_46, V.Undef, ((V)("k7bowl")), Arr(Arr(((V)(0D)), ((V)("#0e0e10"))), Arr(((V)(0.7)), ((V)("#1c1c1f"))), Arr(((V)(1D)), ((V)("#3a3a40")))), ((V)("cx=\"50%\" cy=\"60%\" r=\"55%\""))))).S(string.Concat("<clipPath id=\"k7rimK\"><path d=\"", ToStr(Call(sp_55, V.Undef, p_2605, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((BR_2539 - 0.4))), ((V)((BR_2539 - 0.4))), ((V)(60D))), ((V)(RY_2540)))), "\"/></clipPath>")).End());
InvokeC(LEG_2543, "forEach", ref _ic[308], Fn((V _arrowThis2619, int _argc2611, V t_2617, V i_2618, V _a2615, V _a2616, V[] _rest2612) => {
V a_2620 = default;
V b_2621 = default;
V s_2622 = default;
a_2620 = Call(p_2605, V.Undef, ((V)((21D * FdLibm.Sin(ToNum(t_2617))))), ((V)((BY_2538 + 4D))), ((V)((21D * FdLibm.Cos(ToNum(t_2617))))));
b_2621 = Call(p_2605, V.Undef, ((V)((30D * FdLibm.Sin(ToNum(t_2617))))), ((V)(2.4)), ((V)((30D * FdLibm.Cos(ToNum(t_2617))))));
s_2622 = Call(tube_60, V.Undef, Arr(a_2620, b_2621), ((V)(2.4)), k_2606, ((V)("#1d1e22")), ((V)("#6a6e78")));
if (Truthy(i_2618)) {
s_2622 = ((V)(JsStrBuf.Begin().V(s_2622).S(string.Concat("<g transform=\"", ToStr(Call(planeT_57, V.Undef, p_2605, ((V)(0D)), ((V)(0D)), ((V)(31.5)), t_2617, ((V)(2.6)))), "\"><circle r=\"4.4\" fill=\"#141416\"/><circle r=\"2.4\" fill=\"#5a5e66\"/><circle r=\"0.9\" fill=\"", ToStr(CH_36), "\"/></g>")).End()));
} else {
s_2622 = ((V)(JsStrBuf.Begin().V(s_2622).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_17, V.Undef, GetIdx(b_2621, 0D))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, Add(GetIdx(b_2621, 1D), ((V)((1.4 * ToNum(k_2606))))))), "\" rx=\"", ToStr(Call(f1_17, V.Undef, ((V)((2D * ToNum(k_2606)))))), "\" ry=\"", ToStr(Call(f1_17, V.Undef, ((V)((1D * ToNum(k_2606)))))), "\" fill=\"#141416\"/>")).End()));
}
if (GtN(Call(facing_58, V.Undef, t_2617), (-0.2))) {
f_2607.V(s_2622);
} else {
bk_2608.V(s_2622);
}
return default;
}, 2, "", true));
{
V tri_2623 = default;
tri_2623 = InvokeC(LEG_2543, "map", ref _ic[309], Fn((V _arrowThis2631, int _argc2624, V t_2630, V _a2627, V _a2628, V _a2629, V[] _rest2625) => {
return Call(p_2605, V.Undef, ((V)((26.4 * FdLibm.Sin(ToNum(t_2630))))), ((V)(16D)), ((V)((26.4 * FdLibm.Cos(ToNum(t_2630))))));
}, 1, "", true));
bk_2608.V(Call(tube_60, V.Undef, Arr(GetIdx(tri_2623, 1D), GetIdx(tri_2623, 2D)), ((V)(1D)), k_2606, ((V)("#3a3b40")), ((V)("#8a8f98"))));
f_2607.V(Call(tube_60, V.Undef, Arr(GetIdx(tri_2623, 2D), GetIdx(tri_2623, 0D), GetIdx(tri_2623, 1D)), ((V)(1D)), k_2606, ((V)("#3a3b40")), ((V)("#8a8f98"))));
}
{
V th_2632 = default;
th_2632 = Fn((V _arrowThis2640, int _argc2633, V TH_2639, V _a2636, V _a2637, V _a2638, V[] _rest2634) => {
return Call(p_2605, V.Undef, ((V)(((BR_2539 + 1D) * FdLibm.Sin(ToNum(TH_2639))))), ((V)((RY_2540 - 4D))), ((V)(((BR_2539 + 1D) * FdLibm.Cos(ToNum(TH_2639))))));
}, 1, "", true);
f_2607.V(Call(tube_60, V.Undef, Arr(Call(th_2632, V.Undef, ((V)(1.2))), Call(p_2605, V.Undef, ((V)(((BR_2539 + 5D) * FdLibm.Sin(1.35)))), ((V)((RY_2540 - 3.4))), ((V)(((BR_2539 + 5D) * FdLibm.Cos(1.35))))), Call(p_2605, V.Undef, ((V)(((BR_2539 + 5D) * FdLibm.Sin(1.75)))), ((V)((RY_2540 - 3.4))), ((V)(((BR_2539 + 5D) * FdLibm.Cos(1.75))))), Call(th_2632, V.Undef, ((V)(1.9)))), ((V)(1.4)), k_2606, ((V)("#1a1a1d")), ((V)("#5a5e66"))));
}
if (!(Truthy(lit_2536))) {
V vq_2641 = default;
f_2607.S(string.Concat("<g transform=\"", ToStr(Call(planeT_57, V.Undef, p_2605, ((V)(0D)), ((V)(0D)), ((V)((BR_2539 * 0.97))), ((V)(TM0_2535)), ((V)((RY_2540 + 6D))))), "\"><circle r=\"3.4\" fill=\"", ToStr(CH_36), "\" stroke=\"#7a8088\" stroke-width=\"0.4\"/><circle r=\"2.7\" fill=\"#fbfaf4\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis2649, int _argc2642, V i_2648, V _a2645, V _a2646, V _a2647, V[] _rest2643) => {
return ((V)(string.Concat("<path d=\"M0 -2.4V-1.9\" stroke=\"#3a3a40\" stroke-width=\"0.25\" transform=\"rotate(", NumStr(((-120D) + (ToNum(i_2648) * 30D))), ")\"/>")));
}, 1, "", true)), "join", ref _ic[310], ((V)("")))), "<path d=\"M0 0L1.6 -1.2\" stroke=\"#e8343c\" stroke-width=\"0.4\" stroke-linecap=\"round\"/><circle r=\"0.4\" fill=\"#3a3a40\"/></g>"));
vq_2641 = Call(p_2605, V.Undef, ((V)(0D)), ((V)((RY_2540 + 19D))), ((V)(0D)));
f_2607.S(string.Concat("<g transform=\"", ToStr(Call(planeH_25, V.Undef, p_2605, ((V)((RY_2540 + 19.05))))), "\">", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis2657, int _argc2650, V i_2656, V _a2653, V _a2654, V _a2655, V[] _rest2651) => {
return ((V)(string.Concat("<path d=\"M0 0L", ToStr(Call(f1_17, V.Undef, ((V)((4D * FdLibm.Cos((ToNum(i_2656) * 2.1))))))), " ", ToStr(Call(f1_17, V.Undef, ((V)((4D * FdLibm.Sin((ToNum(i_2656) * 2.1))))))), "\" stroke=\"#7a8088\" stroke-width=\"1.1\" stroke-linecap=\"round\"/>")));
}, 1, "", true)), "join", ref _ic[311], ((V)("")))), "<circle r=\"1.1\" fill=\"#9aa1ad\"/></g>"));
_ = vq_2641;
}
if (Truthy(lit_2536)) {
JsStrBuf ins_2658 = null;
V RR_2659 = default;
V patty_2660 = default;
V saus_2661 = default;
V RS_2662 = default;
ins_2658 = new JsStrBuf(string.Concat("<path d=\"", ToStr(Call(sp_55, V.Undef, p_2605, Call(ellPts_51, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(BR_2539)), ((V)(BR_2539)), ((V)(60D))), ((V)(RY_2540)))), "\" fill=\"url(#k7bowl)\"/><g transform=\"", ToStr(Call(planeH_25, V.Undef, p_2605, ((V)(49D)))), "\">"));
RR_2659 = Call(rng_19, V.Undef, ((V)("kco")));
Call(rep_18, V.Undef, ((V)(34D)), Fn((V _arrowThis2670, int _argc2663, V i_2669, V _a2666, V _a2667, V _a2668, V[] _rest2664) => {
double a_2671 = 0;
double r_2672 = 0;
double x_2673 = 0;
double z_2674 = 0;
a_2671 = ((ToNum(Call(RR_2659, V.Undef)) * 2D) * PI_34);
r_2672 = (System.Math.Sqrt(ToNum(Call(RR_2659, V.Undef))) * 17D);
x_2673 = (r_2672 * FdLibm.Cos(a_2671));
z_2674 = (r_2672 * FdLibm.Sin(a_2671));
ins_2658.S(string.Concat("<rect x=\"", ToStr(Call(f1_17, V.Undef, ((V)((x_2673 - 1.8))))), "\" y=\"", ToStr(Call(f1_17, V.Undef, ((V)((z_2674 - 1.6))))), "\" width=\"3.6\" height=\"3.2\" rx=\"1.3\" fill=\"#d8d2c8\" transform=\"rotate(", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(Call(RR_2659, V.Undef)) * 90D))))), " ", ToStr(Call(f1_17, V.Undef, ((V)(x_2673)))), " ", ToStr(Call(f1_17, V.Undef, ((V)(z_2674)))), ")\"/><rect x=\"", ToStr(Call(f1_17, V.Undef, ((V)((x_2673 - 1.2))))), "\" y=\"", ToStr(Call(f1_17, V.Undef, ((V)((z_2674 - 1D))))), "\" width=\"2.4\" height=\"2\" rx=\"0.9\" fill=\"#ff5a1a\">", ToStr(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.5;1;0.6")), Call(n4_20, V.Undef, Add(((V)(0.8)), Call(RR_2659, V.Undef))), Call(n4_20, V.Undef, ((V)((-ToNum(Call(RR_2659, V.Undef)))))))), "</rect>"));
return default;
}, 1, "", true));
ins_2658.S("</g>");
ins_2658.S(string.Concat("<g transform=\"", ToStr(Call(planeH_25, V.Undef, p_2605, ((V)(55D)))), "\">")).V(InvokeC(Call(rep_18, V.Undef, ((V)(15D)), Fn((V _arrowThis2682, int _argc2675, V i_2681, V _a2678, V _a2679, V _a2680, V[] _rest2676) => {
return ((V)(string.Concat("<path d=\"M", NumStr((-26D)), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-24D) + (ToNum(i_2681) * 3.4)))))), "H26\" stroke=\"#2a2b30\" stroke-width=\"0.9\"/><path d=\"M", NumStr((-26D)), " ", ToStr(Call(f1_17, V.Undef, ((V)(((-24.4) + (ToNum(i_2681) * 3.4)))))), "H26\" stroke=\"#c9d0d6\" stroke-width=\"0.45\"/>")));
}, 1, "", true)), "join", ref _ic[312], ((V)("")))).S(string.Concat("<circle r=\"25.6\" fill=\"none\" stroke=\"#c9d0d6\" stroke-width=\"0.9\"/>", ""));
patty_2660 = Fn((V _arrowThis2691, int _argc2683, V x_2689, V z_2690, V _a2687, V _a2688, V[] _rest2684) => {
return ((V)(string.Concat("<g transform=\"translate(", ToStr(x_2689), " ", ToStr(z_2690), ")\"><ellipse rx=\"6.2\" ry=\"6.2\" fill=\"#4a2a18\"/><ellipse rx=\"5.6\" ry=\"5.6\" fill=\"#7a4a2a\"/>", ToStr(InvokeC(InvokeC(Arr(((V)((-2.6))), ((V)(0D)), ((V)(2.6))), "map", ref _ic[313], Fn((V _arrowThis2699, int _argc2692, V d_2698, V _a2695, V _a2696, V _a2697, V[] _rest2693) => {
return ((V)(string.Concat("<path d=\"M-4.6 ", NumStr((ToNum(d_2698) - 1.4)), "L4.6 ", ToStr(Add(d_2698, ((V)(1.4)))), "\" stroke=\"#2a1608\" stroke-width=\"0.9\" stroke-linecap=\"round\"/>")));
}, 1, "", true)), "join", ref _ic[314], ((V)("")))), "<path d=\"M-4.4 -4.4H4.4V3.6L2 6L1 3.6L-1 5.4L-4.4 3.2Z\" fill=\"#ffc02e\" opacity=\"0.92\"/></g>")));
}, 2, "", true);
saus_2661 = Fn((V _arrowThis2709, int _argc2700, V x_2706, V z_2707, V a_2708, V _a2705, V[] _rest2701) => {
return ((V)(string.Concat("<g transform=\"translate(", ToStr(x_2706), " ", ToStr(z_2707), ") rotate(", ToStr(a_2708), ")\"><rect x=\"-8\" y=\"-2\" width=\"16\" height=\"4\" rx=\"2\" fill=\"#7a2a1a\"/><rect x=\"-7.6\" y=\"-1.6\" width=\"15.2\" height=\"1.6\" rx=\"0.8\" fill=\"#b4542e\"/>", ToStr(InvokeC(InvokeC(Arr(((V)((-4D))), ((V)(0D)), ((V)(4D))), "map", ref _ic[315], Fn((V _arrowThis2717, int _argc2710, V d_2716, V _a2713, V _a2714, V _a2715, V[] _rest2711) => {
return ((V)(string.Concat("<path d=\"M", NumStr((ToNum(d_2716) - 1D)), " -1.8L", ToStr(Add(d_2716, ((V)(1D)))), " 1.8\" stroke=\"#2a1008\" stroke-width=\"0.7\"/>")));
}, 1, "", true)), "join", ref _ic[316], ((V)("")))), "</g>")));
}, 3, "", true);
ins_2658.V(Add(Add(Add(Call(patty_2660, V.Undef, ((V)((-9D))), ((V)((-6D)))), Call(patty_2660, V.Undef, ((V)(9D)), ((V)(4D)))), Call(saus_2661, V.Undef, ((V)((-6D))), ((V)(12D)), ((V)(10D)))), Call(saus_2661, V.Undef, ((V)(10D)), ((V)((-12D))), ((V)((-14D)))))).S(string.Concat("<g transform=\"translate(-14 8) rotate(-60)\"><rect x=\"-6\" y=\"-2.2\" width=\"12\" height=\"4.4\" rx=\"2.2\" fill=\"#f2c14a\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis2725, int _argc2718, V i_2724, V _a2721, V _a2722, V _a2723, V[] _rest2719) => {
return ((V)(string.Concat("<circle cx=\"", NumStr(((-5D) + (ToNum(i_2724) * 1.1))), "\" cy=\"", NumStr((NumTruthy((ToNum(i_2724) % 2D)) ? (-1D) : 1D)), "\" r=\"0.5\" fill=\"#d89a1a\"/>")));
}, 1, "", true)), "join", ref _ic[317], ((V)("")))), "<path d=\"M6 0L9 -2.4L8.4 1.6Z\" fill=\"#8aa84a\"/></g></g>"));
f_2607.S((Truthy(GetC(G("window"), "R7END", ref _ic[318])) ? string.Concat("<g clip-path=\"url(#k7rimK)\">", ins_2658.Str, "</g>") : string.Concat("<g clip-path=\"url(#k7rimK)\" opacity=\"0\">", ToStr(Call(once_43, V.Undef, ((V)("opacity")), ((V)("0;0;1")), ((V)("0;0.45;1")), ((V)(0.8)))), ins_2658.Str, "</g>")));
RS_2662 = Call(rng_19, V.Undef, ((V)("siz")));
Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis2733, int _argc2726, V i_2732, V _a2729, V _a2730, V _a2731, V[] _rest2727) => {
Tup q_2734 = default;
double d_2735 = 0;
q_2734 = CallT(p_2605, V.Undef, ((V)(((ToNum(Call(RS_2662, V.Undef)) - 0.5) * 30D))), ((V)(56D)), ((V)(((ToNum(Call(RS_2662, V.Undef)) - 0.5) * 30D))));
d_2735 = (0.6 + (ToNum(Call(RS_2662, V.Undef)) * 0.5));
f_2607.S(string.Concat("<circle cx=\"", ToStr(Call(f1_17, V.Undef, q_2734.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, q_2734.Get(1))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.5 * ToNum(k_2606)))))), "\" fill=\"#fff6c8\" opacity=\"0\"><animate attributeName=\"cy\" values=\"", ToStr(Call(f1_17, V.Undef, q_2734.Get(1))), ";", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(q_2734.Get(1)) - (6D * ToNum(k_2606))))))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_2735)))), "s\" begin=\"", ToStr(Call(n4_20, V.Undef, Add(((V)(0.8)), Call(RS_2662, V.Undef)))), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;1;0\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_2735)))), "s\" begin=\"", ToStr(Call(n4_20, V.Undef, Add(((V)(0.8)), Call(RS_2662, V.Undef)))), "s\" repeatCount=\"indefinite\"/></circle>"));
return default;
}, 1, "", true));
f_2607.V(Call(smoke_77, V.Undef, Call(p_2605, V.Undef, ((V)(0D)), ((V)(60D)), ((V)(0D))), k_2606, NewObj(8).Put("seed", ((V)("kts"))).Put("n", ((V)(7D))).Put("H", ((V)(72D))).Put("col", ((V)("#d4cfc8"))).Put("op", ((V)(0.42))).Put("d", ((V)(5D))).Put("r1", ((V)(16D))).Put("drift", ((V)(20D))).V)).S(string.Concat("<g clip-path=\"url(#k7up)\">", ToStr(Call(flames_76, V.Undef, Call(p_2605, V.Undef, ((V)((-12D))), ((V)(52D)), ((V)(4D))), ((V)((ToNum(k_2606) * 0.5))), NewObj(5).Put("seed", ((V)("kf1"))).Put("n", ((V)(3D))).Put("sp", ((V)(3D))).Put("h", ((V)(9D))).Put("emb", ((V)(2D))).V)), ToStr(Call(flames_76, V.Undef, Call(p_2605, V.Undef, ((V)(12D)), ((V)(52D)), ((V)((-6D)))), ((V)((ToNum(k_2606) * 0.5))), NewObj(5).Put("seed", ((V)("kf2"))).Put("n", ((V)(3D))).Put("sp", ((V)(3D))).Put("h", ((V)(9D))).Put("emb", ((V)(2D))).V)), "</g>"));
defs_2610.S(string.Concat("<clipPath id=\"k7up\"><path d=\"", ToStr(Call(aboveFront_59, V.Undef, p_2605, ((V)(BR_2539)), ((V)(RY_2540)))), "\"/></clipPath>"));
un_2609.V(Call(glowE_78, V.Undef, p_2605, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(36D)), ((V)(36D)), ((V)("#ff8a3a")), ((V)(0.2)), ((V)(1D))));
}
return NewObj(5).Put("defs", ((V)(defs_2610.Str))).Put("back", ((V)(bk_2608.Str))).Put("under", ((V)(un_2609.Str))).Put("front", ((V)(f_2607.Str))).Put("bb", Call(bbOf_28, V.Undef, Arr(Call(p_2605, V.Undef, ((V)((-34D))), ((V)(0D)), ((V)((-34D)))), Call(p_2605, V.Undef, ((V)(34D)), ((V)(0D)), ((V)(34D))), Call(p_2605, V.Undef, ((V)((-34D))), ((V)(0D)), ((V)(34D))), Call(p_2605, V.Undef, ((V)(34D)), ((V)(0D)), ((V)((-34D)))), Call(p_2605, V.Undef, ((V)(0D)), ((V)((Truthy(lit_2536) ? 136D : 82D))), ((V)(0D))), Call(p_2605, V.Undef, ((V)((BR_2539 + 24D))), ((V)(76D)), ((V)(0D)))), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_2542;
return default;
}, 1, "", true));
Set(N_33, "hibachi", Fn((V _arrowThis2743, int _argc2736, V S_2742, V _a2739, V _a2740, V _a2741, V[] _rest2737) => {
V lit_2744 = default;
V CI_2745 = default;
V CI2_2746 = default;
double W_2747 = 0;
double DZ_2748 = 0;
double Y0_2749 = 0;
double H_2750 = 0;
double TOP_2751 = 0;
double GY_2752 = 0;
V D_2753 = default;
lit_2744 = Call(isPlay_38, V.Undef, S_2742);
CI_2745 = ((V)("#34302c"));
CI2_2746 = ((V)("#2a2724"));
W_2747 = 66D;
DZ_2748 = 34D;
Y0_2749 = 4D;
H_2750 = 13D;
TOP_2751 = (Y0_2749 + H_2750);
GY_2752 = 21D;
D_2753 = NewObj(3).Put("w", ((V)(96D))).Put("d", ((V)(50D))).Put("glow", (Truthy(lit_2744) ? Fn((V _arrowThis2760, int _argc2754, V _a2756, V _a2757, V _a2758, V _a2759, V[] _rest2755) => {
return NewObj(2).Put("y", ((V)(20D))).Put("r", ((V)(50D))).V;
}, 0, "", true) : V.Undef)).V;
Set(D_2753, "build", Fn((V _arrowThis2768, int _argc2761, V P_2767, V _a2764, V _a2765, V _a2766, V[] _rest2762) => {
V o_2769 = default;
o_2769 = Arr();
InvokeC(Arr(Arr(((V)((-27D))), ((V)((-12D)))), Arr(((V)(27D)), ((V)((-12D)))), Arr(((V)((-27D))), ((V)(12D))), Arr(((V)(27D)), ((V)(12D)))), "forEach", ref _ic[320], Fn((V _arrowThis2781, int _argc2770, V _a2772, V _a2773, V _a2774, V _a2775, V[] _rest2771) => {
V x_2778 = default;
V z_2780 = default;
{ V _t2776 = ListOf(_a2772);
{ V _t2777 = GetIdx(_t2776, 0D);
x_2778 = _t2777; }
{ V _t2779 = GetIdx(_t2776, 1D);
z_2780 = _t2779; }
}
return InvokeC(o_2769, "push", ref _ic[319], Call(box_12, V.Undef, x_2778, ((V)(0D)), z_2780, ((V)(6D)), ((V)((Y0_2749 + 0.2))), ((V)(6D)), CI2_2746, Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(1D))).V)));
}, 1, "", true));
Invoke(o_2769, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(Y0_2749)), ((V)(0D)), ((V)((W_2747 - 6D))), ((V)(2D)), ((V)((DZ_2748 - 6D))), CI_2745, Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(Y0_2749)), ((V)(((DZ_2748 / 2D) - 1.5))), ((V)(W_2747)), ((V)(H_2750)), ((V)(3D)), CI_2745, Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)), Call(box_12, V.Undef, ((V)(0D)), ((V)(Y0_2749)), ((V)((((-DZ_2748) / 2D) + 1.5))), ((V)(W_2747)), ((V)(H_2750)), ((V)(3D)), CI_2745, Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)), Call(box_12, V.Undef, ((V)((((-W_2747) / 2D) + 1.5))), ((V)(Y0_2749)), ((V)(0D)), ((V)(3D)), ((V)(H_2750)), ((V)((DZ_2748 - 6D))), CI_2745, Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)), Call(box_12, V.Undef, ((V)(((W_2747 / 2D) - 1.5))), ((V)(Y0_2749)), ((V)(0D)), ((V)(3D)), ((V)(H_2750)), ((V)((DZ_2748 - 6D))), CI_2745, Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[324], Fn((V _arrowThis2789, int _argc2782, V s_2788, V _a2785, V _a2786, V _a2787, V[] _rest2783) => {
InvokeC(o_2769, "push", ref _ic[321], Call(box_12, V.Undef, ((V)((ToNum(s_2788) * ((W_2747 / 2D) + 2.6)))), ((V)(10.6)), ((V)((-6D))), ((V)(5.4)), ((V)(1.8)), ((V)(1.6)), CI2_2746, Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(box_12, V.Undef, ((V)((ToNum(s_2788) * ((W_2747 / 2D) + 2.6)))), ((V)(10.6)), ((V)(6D)), ((V)(5.4)), ((V)(1.8)), ((V)(1.6)), CI2_2746, Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(solid_11, V.Undef, NewObj(9).Put("ax", ((V)("z"))).Put("sh", ((V)("el"))).Put("c", Arr(((V)((ToNum(s_2788) * ((W_2747 / 2D) + 5.4)))), ((V)(11.5)))).Put("a", ((V)(2.2))).Put("b", ((V)(2.2))).Put("n", ((V)(14D))).Put("rings", Arr(Arr(((V)((-8.5))), ((V)(0D))), Arr(((V)(8.5)), ((V)(0D))))).Put("col", ((V)("#8a5a34"))).Put("mat", ((V)("wood"))).V));
InvokeC(Arr(((V)((-11D))), ((V)(11D))), "forEach", ref _ic[323], Fn((V _arrowThis2797, int _argc2790, V z_2796, V _a2793, V _a2794, V _a2795, V[] _rest2791) => {
return InvokeC(o_2769, "push", ref _ic[322], Call(box_12, V.Undef, ((V)((ToNum(s_2788) * ((W_2747 / 2D) - 1.6)))), ((V)(TOP_2751)), z_2796, ((V)(2.6)), ((V)(5.4)), ((V)(2.6)), CI2_2746, Call(pt_32, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V)));
}, 1, "", true));
return default;
}, 1, "", true));
return o_2769;
return default;
}, 1, "", true));
Set(D_2753, "fx", Fn((V _arrowThis2805, int _argc2798, V c_2804, V _a2801, V _a2802, V _a2803, V[] _rest2799) => {
V p_2806 = default;
V k_2807 = default;
JsStrBuf f_2808 = null;
JsStrBuf un_2809 = null;
JsStrBuf defs_2810 = null;
JsStrBuf fr_2811 = null;
JsStrBuf cb_2812 = null;
V RR_2813 = default;
p_2806 = GetC(c_2804, "p", ref _ic[325]);
k_2807 = GetC(c_2804, "k", ref _ic[326]);
f_2808 = new JsStrBuf("");
un_2809 = JsStrBuf.Local("");
defs_2810 = JsStrBuf.Local(JsStrBuf.Begin().V(FDEF_72).S(string.Concat("<clipPath id=\"h7rim\"><path d=\"", ToStr(Call(sp_55, V.Undef, p_2806, Call(rrPts_52, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(((W_2747 / 2D) - 3D))), ((V)(((DZ_2748 / 2D) - 3D))), ((V)(0.6))), ((V)(TOP_2751)))), "\"/></clipPath>")).V(Call(G_46, V.Undef, ((V)("h7rust")), Arr(Arr(((V)(0D)), ((V)("#a8562a")), ((V)(0.55))), Arr(((V)(1D)), ((V)("#a8562a")), ((V)(0D)))), ((V)("cx=\"50%\" cy=\"50%\" r=\"50%\"")))).End());
fr_2811 = new JsStrBuf(JsStrBuf.Begin().S(string.Concat("<rect x=\"0\" y=\"0\" width=\"", NumStr(W_2747), "\" height=\"", NumStr(H_2750), "\" fill=\"none\"/>")).V(InvokeC(InvokeC(Arr(((V)(3.2)), ((V)(9.8))), "map", ref _ic[327], Fn((V _arrowThis2821, int _argc2814, V y_2820, V _a2817, V _a2818, V _a2819, V[] _rest2815) => {
return ((V)(string.Concat("<rect x=\"1\" y=\"", ToStr(y_2820), "\" width=\"", NumStr((W_2747 - 2D)), "\" height=\"0.8\" fill=\"#4a4540\"/><rect x=\"1\" y=\"", ToStr(Add(y_2820, ((V)(0.8)))), "\" width=\"", NumStr((W_2747 - 2D)), "\" height=\"0.4\" fill=\"#1a1816\"/>")));
}, 1, "", true)), "join", ref _ic[328], ((V)("")))).End());
InvokeC(Arr(((V)(14D)), ((V)(40D))), "forEach", ref _ic[330], Fn((V _arrowThis2829, int _argc2822, V x_2828, V _a2825, V _a2826, V _a2827, V[] _rest2823) => {
fr_2811.S(string.Concat("<rect x=\"", ToStr(x_2828), "\" y=\"4.4\" width=\"12\" height=\"5\" rx=\"0.6\" fill=\"#1a1816\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis2837, int _argc2830, V i_2836, V _a2833, V _a2834, V _a2835, V[] _rest2831) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Add(Add(x_2828, ((V)(1.2))), ((V)((ToNum(i_2836) * 2.7))))), "\" y=\"5.2\" width=\"1.6\" height=\"3.4\" rx=\"0.3\" fill=\"", (Truthy(lit_2744) ? "#ff6a1a" : "#0a0908"), "\">", ToStr((Truthy(lit_2744) ? Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.5;1;0.6")), ((V)(1.2)), ((V)(((-ToNum(i_2836)) * 0.2)))) : ((V)("")))), "</rect>")));
}, 1, "", true)), "join", ref _ic[329], ((V)("")))), "<rect x=\"", NumStr(((ToNum(x_2828) - 0.6) + (Truthy(lit_2744) ? 5D : 0D))), "\" y=\"3.8\" width=\"7.4\" height=\"6.2\" rx=\"0.6\" fill=\"#3a3632\" stroke=\"#55504a\" stroke-width=\"0.3\">", (Truthy(lit_2744) ? string.Concat("<animate attributeName=\"x\" values=\"", NumStr((ToNum(x_2828) - 0.6)), ";", ToStr(Add(x_2828, ((V)(4.4)))), "\" dur=\"0.5s\" fill=\"freeze\"/>") : ""), "</rect><circle cx=\"", ToStr(Add(Add(x_2828, ((V)(3.1))), ((V)((Truthy(lit_2744) ? 5D : 0D))))), "\" cy=\"7\" r=\"0.7\" fill=\"#6a645c\"/>"));
return default;
}, 1, "", true));
fr_2811.V(InvokeC(InvokeC(Arr(Arr(((V)(8D)), ((V)(6D)), ((V)(7D))), Arr(((V)(32D)), ((V)(9D)), ((V)(5D))), Arr(((V)(55D)), ((V)(4D)), ((V)(6D)))), "map", ref _ic[331], Fn((V _arrowThis2851, int _argc2838, V _a2840, V _a2841, V _a2842, V _a2843, V[] _rest2839) => {
V x_2846 = default;
V y_2848 = default;
V r_2850 = default;
{ V _t2844 = ListOf(_a2840);
{ V _t2845 = GetIdx(_t2844, 0D);
x_2846 = _t2845; }
{ V _t2847 = GetIdx(_t2844, 1D);
y_2848 = _t2847; }
{ V _t2849 = GetIdx(_t2844, 2D);
r_2850 = _t2849; }
}
return ((V)(string.Concat("<ellipse cx=\"", ToStr(x_2846), "\" cy=\"", ToStr(y_2848), "\" rx=\"", ToStr(r_2850), "\" ry=\"", NumStr((ToNum(r_2850) * 0.6)), "\" fill=\"url(#h7rust)\"/>")));
}, 1, "", true)), "join", ref _ic[332], ((V)("")))).S(string.Concat("<text x=\"", NumStr((W_2747 / 2D)), "\" y=\"11.6\" text-anchor=\"middle\" font-family=\"Georgia, serif\" font-weight=\"700\" font-size=\"1.7\" fill=\"#5a544c\" letter-spacing=\"0.4\">SQUISH IRONWORKS</text>"));
f_2808.S(string.Concat("<g transform=\"", ToStr(Call(plane_23, V.Undef, p_2806, ((V)(((DZ_2748 / 2D) + 0.05))), ((V)(TOP_2751)), ((V)(((-W_2747) / 2D))))), "\">", fr_2811.Str, "</g><g transform=\"", ToStr(Call(planeX_24, V.Undef, p_2806, ((V)(((W_2747 / 2D) + 0.05))), ((V)(TOP_2751)), ((V)((DZ_2748 / 2D))))), "\"><g transform=\"scale(-1 1)\">", ToStr(InvokeC(InvokeC(Arr(((V)(3.2)), ((V)(9.8))), "map", ref _ic[333], Fn((V _arrowThis2859, int _argc2852, V y_2858, V _a2855, V _a2856, V _a2857, V[] _rest2853) => {
return ((V)(string.Concat("<rect x=\"1\" y=\"", ToStr(y_2858), "\" width=\"", NumStr((DZ_2748 - 2D)), "\" height=\"0.8\" fill=\"#4a4540\"/>")));
}, 1, "", true)), "join", ref _ic[334], ((V)("")))), "<ellipse cx=\"12\" cy=\"7\" rx=\"6\" ry=\"3.4\" fill=\"url(#h7rust)\"/></g></g>"));
cb_2812 = new JsStrBuf(string.Concat("<rect x=\"", NumStr((((-W_2747) / 2D) + 3D)), "\" y=\"", NumStr((((-DZ_2748) / 2D) + 3D)), "\" width=\"", NumStr((W_2747 - 6D)), "\" height=\"", NumStr((DZ_2748 - 6D)), "\" fill=\"#151312\"/>"));
RR_2813 = Call(rng_19, V.Undef, ((V)("hib")));
Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis2867, int _argc2860, V j_2866, V _a2863, V _a2864, V _a2865, V[] _rest2861) => {
return Call(rep_18, V.Undef, ((V)(11D)), Fn((V _arrowThis2875, int _argc2868, V i_2874, V _a2871, V _a2872, V _a2873, V[] _rest2869) => {
double x_2876 = 0;
double z_2877 = 0;
V a_2878 = default;
double tI_2879 = 0;
x_2876 = ((((-27D) + (ToNum(i_2874) * 5.4)) + ((ToNum(j_2866) % 2D) * 2.4)) + (ToNum(Call(RR_2813, V.Undef)) - 0.5));
z_2877 = (((-11D) + (ToNum(j_2866) * 5.4)) + (ToNum(Call(RR_2813, V.Undef)) - 0.5));
a_2878 = Call(f1_17, V.Undef, ((V)(((ToNum(Call(RR_2813, V.Undef)) * 40D) - 20D))));
tI_2879 = (0.3 + ((Hypot((x_2876 + 28D), (z_2877 - 12D)) / 64D) * 3.2));
cb_2812.S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_17, V.Undef, ((V)(x_2876)))), " ", ToStr(Call(f1_17, V.Undef, ((V)(z_2877)))), ") rotate(", ToStr(a_2878), ")\"><rect x=\"-2.4\" y=\"-2.2\" width=\"4.8\" height=\"4.4\" rx=\"1.8\" fill=\"#262422\"/><rect x=\"-1.8\" y=\"-1.9\" width=\"2.6\" height=\"1.4\" rx=\"0.7\" fill=\"#4a4744\"/>")).S((Truthy(lit_2744) ? string.Concat("<rect x=\"-2.4\" y=\"-2.2\" width=\"4.8\" height=\"4.4\" rx=\"1.8\" fill=\"#d6d0c6\" opacity=\"0\">", ToStr(Call(once_43, V.Undef, ((V)("opacity")), ((V)("0;0.85")), ((V)("0;1")), ((V)(1.6)), ((V)((tI_2879 + 0.6))))), "</rect><rect x=\"-1.6\" y=\"-1.4\" width=\"3.2\" height=\"2.8\" rx=\"1.2\" fill=\"#ff5a1a\" opacity=\"0\">", ToStr(Call(once_43, V.Undef, ((V)("opacity")), ((V)("0;1")), ((V)("0;1")), ((V)(0.6)), ((V)(tI_2879)))), "<animate attributeName=\"opacity\" values=\"1;0.55;1\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)((0.9 + (ToNum(Call(RR_2813, V.Undef)) * 0.8)))))), "s\" begin=\"", ToStr(Call(n4_20, V.Undef, ((V)((tI_2879 + 0.6))))), "s\" repeatCount=\"indefinite\"/></rect>") : "")).S("</g>");
return default;
}, 1, "", true));
}, 1, "", true));
f_2808.S(string.Concat("<g clip-path=\"url(#h7rim)\"><g transform=\"", ToStr(Call(planeH_25, V.Undef, p_2806, ((V)((Y0_2749 + 3.4))))), "\">", cb_2812.Str, "</g></g>"));
if (Truthy(lit_2744)) {
f_2808.S(string.Concat("<g clip-path=\"url(#h7up)\">", "")).V(InvokeC(InvokeC(Arr(Arr(((V)((-20D))), ((V)((-4D))), ((V)(0.4))), Arr(((V)((-6D))), ((V)(6D)), ((V)(1.4))), Arr(((V)(10D)), ((V)((-6D))), ((V)(2.4))), Arr(((V)(22D)), ((V)(4D)), ((V)(3D)))), "map", ref _ic[335], Fn((V _arrowThis2894, int _argc2880, V _a2882, V i_2886, V _a2884, V _a2885, V[] _rest2881) => {
V x_2889 = default;
V z_2891 = default;
V b_2893 = default;
{ V _t2887 = ListOf(_a2882);
{ V _t2888 = GetIdx(_t2887, 0D);
x_2889 = _t2888; }
{ V _t2890 = GetIdx(_t2887, 1D);
z_2891 = _t2890; }
{ V _t2892 = GetIdx(_t2887, 2D);
b_2893 = _t2892; }
}
return ((V)(string.Concat("<g opacity=\"0\">", ToStr(Call(once_43, V.Undef, ((V)("opacity")), ((V)("0;1")), ((V)("0;1")), ((V)(0.5)), b_2893)), ToStr(Call(flames_76, V.Undef, Call(p_2806, V.Undef, x_2889, ((V)((Y0_2749 + 4D))), z_2891), ((V)((ToNum(k_2807) * 0.45))), NewObj(6).Put("seed", ((V)(JsStrBuf.Begin().S("hf").V(i_2886).End()))).Put("n", ((V)(3D))).Put("sp", ((V)(4D))).Put("h", ((V)(10D))).Put("w", ((V)(3D))).Put("emb", ((V)(2D))).V)), "</g>")));
}, 2, "", true)), "join", ref _ic[336], ((V)("")))).S("</g>");
defs_2810.S(string.Concat("<clipPath id=\"h7up\"><path d=\"M", ToStr(Call(P2_21, V.Undef, Call(p_2806, V.Undef, ((V)(((-W_2747) / 2D))), ((V)(TOP_2751)), ((V)((DZ_2748 / 2D)))))), "L", ToStr(Call(P2_21, V.Undef, Call(p_2806, V.Undef, ((V)((W_2747 / 2D))), ((V)(TOP_2751)), ((V)((DZ_2748 / 2D)))))), "L", ToStr(Call(P2_21, V.Undef, Call(p_2806, V.Undef, ((V)((W_2747 / 2D))), ((V)(TOP_2751)), ((V)(((-DZ_2748) / 2D)))))), "L", ToStr(Call(f1_17, V.Undef, CallT(p_2806, V.Undef, ((V)((W_2747 / 2D))), ((V)(TOP_2751)), ((V)(((-DZ_2748) / 2D)))).Get(0))), " -999L", ToStr(Call(f1_17, V.Undef, CallT(p_2806, V.Undef, ((V)(((-W_2747) / 2D))), ((V)(TOP_2751)), ((V)((DZ_2748 / 2D)))).Get(0))), " -999Z\"/></clipPath>"));
}
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[337], Fn((V _arrowThis2902, int _argc2895, V s_2901, V _a2898, V _a2899, V _a2900, V[] _rest2896) => {
JsStrBuf g_2903 = null;
g_2903 = new JsStrBuf(string.Concat("<rect x=\"-14.5\" y=\"-12.5\" width=\"29\" height=\"25\" rx=\"1\" fill=\"none\" stroke=\"#1a1816\" stroke-width=\"2\"/><rect x=\"-14.5\" y=\"-12.5\" width=\"29\" height=\"25\" rx=\"1\" fill=\"none\" stroke=\"#4a4540\" stroke-width=\"0.8\"/>", ""));
Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis2911, int _argc2904, V i_2910, V _a2907, V _a2908, V _a2909, V[] _rest2905) => {
return ((V)(g_2903.S(string.Concat("<path d=\"M", NumStr(((-11D) + (ToNum(i_2910) * 3.7))), " -12V12\" stroke=\"#1a1816\" stroke-width=\"1.5\"/><path d=\"M", NumStr(((-11.3) + (ToNum(i_2910) * 3.7))), " -12V12\" stroke=\"#55504a\" stroke-width=\"0.5\"/>")).Str));
}, 1, "", true));
f_2808.S(string.Concat("<g transform=\"", ToStr(Call(planeH_25, V.Undef, p_2806, ((V)(GY_2752)), ((V)((ToNum(s_2901) * 15D))), ((V)(0D)))), "\">", g_2903.Str, "</g>"));
return default;
}, 1, "", true));
if (Truthy(lit_2744)) {
V sk_2912 = default;
V RS_2913 = default;
sk_2912 = Fn((V _arrowThis2922, int _argc2914, V x_2920, V z_2921, V _a2918, V _a2919, V[] _rest2915) => {
return ((V)(string.Concat("<g transform=\"", ToStr(Call(planeH_25, V.Undef, p_2806, ((V)((GY_2752 + 1.2))), x_2920, z_2921)), "\"><path d=\"M-17 0H17\" stroke=\"#d8c08a\" stroke-width=\"0.9\" stroke-linecap=\"round\"/>", ToStr(InvokeC(InvokeC(Arr(((V)((-10D))), ((V)((-4D))), ((V)(2D)), ((V)(8D))), "map", ref _ic[338], Fn((V _arrowThis2931, int _argc2923, V d_2929, V i_2930, V _a2927, V _a2928, V[] _rest2924) => {
return ((V)(string.Concat(string.Concat("<rect x=\"", NumStr((ToNum(d_2929) - 2.2)), "\" y=\"-2.4\" width=\"4.4\" height=\"4.8\" rx=\"1.6\" fill=\"", (NumTruthy((ToNum(i_2930) % 2D)) ? "#c9d88a" : "#b7743a"), "\"/>"), (NumTruthy((ToNum(i_2930) % 2D)) ? "" : string.Concat("<path d=\"M", NumStr((ToNum(d_2929) - 1.6)), " -1.2H", ToStr(Add(d_2929, ((V)(1.6)))), "M", NumStr((ToNum(d_2929) - 1.6)), " 1H", ToStr(Add(d_2929, ((V)(1.6)))), "\" stroke=\"#4a2410\" stroke-width=\"0.6\"/>")))));
}, 2, "", true)), "join", ref _ic[339], ((V)("")))), "</g>")));
}, 2, "", true);
f_2808.S(string.Concat("<g opacity=\"0\">", ToStr(Call(once_43, V.Undef, ((V)("opacity")), ((V)("0;1")), ((V)("0;1")), ((V)(0.5)), ((V)(1.6)))), ToStr(Add(Call(sk_2912, V.Undef, ((V)((-14D))), ((V)((-2D)))), Call(sk_2912, V.Undef, ((V)(14D)), ((V)(4D))))), "</g>")).V(Call(smoke_77, V.Undef, Call(p_2806, V.Undef, ((V)(0D)), ((V)((GY_2752 + 2D))), ((V)(0D))), k_2807, NewObj(9).Put("seed", ((V)("hbs"))).Put("n", ((V)(5D))).Put("H", ((V)(50D))).Put("col", ((V)("#c8c2ba"))).Put("op", ((V)(0.32))).Put("d", ((V)(4.4))).Put("r1", ((V)(10D))).Put("drift", ((V)(14D))).Put("b", ((V)(0D))).V));
RS_2913 = Call(rng_19, V.Undef, ((V)("hsp")));
Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis2939, int _argc2932, V i_2938, V _a2935, V _a2936, V _a2937, V[] _rest2933) => {
Tup q_2940 = default;
double d_2941 = 0;
V b_2942 = default;
q_2940 = CallT(p_2806, V.Undef, ((V)(((ToNum(Call(RS_2913, V.Undef)) - 0.5) * 50D))), ((V)(GY_2752)), ((V)(((ToNum(Call(RS_2913, V.Undef)) - 0.5) * 20D))));
d_2941 = (0.7 + (ToNum(Call(RS_2913, V.Undef)) * 0.6));
b_2942 = Call(n4_20, V.Undef, ((V)((1D + (ToNum(Call(RS_2913, V.Undef)) * 3D)))));
f_2808.S(string.Concat("<circle cx=\"", ToStr(Call(f1_17, V.Undef, q_2940.Get(0))), "\" cy=\"", ToStr(Call(f1_17, V.Undef, q_2940.Get(1))), "\" r=\"", ToStr(Call(f1_17, V.Undef, ((V)((0.4 * ToNum(k_2807)))))), "\" fill=\"#ffd66b\" opacity=\"0\"><animate attributeName=\"cy\" values=\"", ToStr(Call(f1_17, V.Undef, q_2940.Get(1))), ";", ToStr(Call(f1_17, V.Undef, ((V)((ToNum(q_2940.Get(1)) - (10D * ToNum(k_2807))))))), "\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_2941)))), "s\" begin=\"", ToStr(b_2942), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;1;0\" dur=\"", ToStr(Call(n4_20, V.Undef, ((V)(d_2941)))), "s\" begin=\"", ToStr(b_2942), "s\" repeatCount=\"indefinite\"/></circle>"));
return default;
}, 1, "", true));
un_2809.V(Call(glowE_78, V.Undef, p_2806, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(44D)), ((V)(26D)), ((V)("#ff8a3a")), ((V)(0.35)), ((V)(1D))));
}
return NewObj(4).Put("defs", ((V)(defs_2810.Str))).Put("under", ((V)(un_2809.Str))).Put("front", ((V)(f_2808.Str))).Put("bb", Call(bbOf_28, V.Undef, Arr(Call(p_2806, V.Undef, ((V)((((-W_2747) / 2D) - 9D))), ((V)(0D)), ((V)(((-DZ_2748) / 2D)))), Call(p_2806, V.Undef, ((V)(((W_2747 / 2D) + 9D))), ((V)(0D)), ((V)((DZ_2748 / 2D)))), Call(p_2806, V.Undef, ((V)((((-W_2747) / 2D) - 9D))), ((V)(0D)), ((V)((DZ_2748 / 2D)))), Call(p_2806, V.Undef, ((V)(((W_2747 / 2D) + 9D))), ((V)(0D)), ((V)(((-DZ_2748) / 2D)))), Call(p_2806, V.Undef, ((V)(0D)), ((V)((Truthy(lit_2744) ? 76D : (GY_2752 + 4D)))), ((V)(0D)))), ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_2753;
return default;
}, 1, "", true));
Set(RD_8, "SET7", NewObj(11).Put("YRD-015", NewObj(3).Put("spec", ((V)("kiddie"))).Put("live", ((V)("Rippling water"))).Put("note", ((V)("A clean three-ring inflatable kiddie pool: fat glossy blue and white tubes printed with little fish and starfish. The water is alive with moving sunlight caustics, ripples and sparkles, a rubber duck drifts round and a beach ball bobs. Seats 2 splashing creatures."))).V).Put("YRD-035", NewObj(3).Put("spec", ((V)("plunge"))).Put("live", ((V)("Rippling water"))).Put("note", ((V)("A round above-ground plunge pool built from vertical cedar staves held by two steel hoops, with a wide cedar cap, cedar steps and stainless handrails. Deep teal water with drifting caustics, ripples, a floating thermometer and a couple of leaves. Seats 3."))).V).Put("YRD-055", NewObj(3).Put("spec", ((V)("koiPond"))).Put("live", ((V)("Koi swimming"))).Put("note", ((V)("A natural pond ringed with mossy boulders. Water spills off a stone ledge in a flowing waterfall with foam and mist, five koi (kohaku, showa, ogon, yamabuki) swim lazy loops under the surface, lily pads sway, two pink lotus flowers bloom and cattails nod."))).V).Put("YRD-075", NewObj(3).Put("spec", ((V)("lapPool"))).Put("live", ((V)("Heated \u00b7 steaming"))).Put("note", ((V)("A long travertine-edged lap pool with a blue mosaic waterline, lane stripes on the floor and a red-white-blue lane rope that bobs on the surface. The sunken sun shelf at the end holds an in-water chaise. Warm water steams gently. Seats 4."))).V).Put("YRD-095", NewObj(3).Put("spec", ((V)("lagoon"))).Put("live", ((V)("Waterfalls + infinity edge"))).Put("note", ((V)("A dark-stone lagoon with a glass front wall, so you see the water in cross-section with light rays and rising bubbles. A grotto waterfall pours over a hidden cave, the right side spills over an infinity edge into a catch trough, and the swim-up bar has stools in the water and tropical drinks. Seats 5."))).V).Put("YRD-106", NewObj(3).Put("spec", ((V)("marbleFount"))).Put("live", ((V)("Flowing fountain"))).Put("note", ((V)("Three Carrara marble tiers with gold rims. A crown jet sprays from the gold finial, water spills over every bowl rim in shining curtains, four gold swans spout into the basin, and each pool ripples with sunlight caustics."))).V).Put("YRD-098", NewObj(3).Put("spec", ((V)("obelisk"))).Put("live", ((V)("Fire on water"))).Put("note", ((V)("A razor-sharp obsidian obelisk that hovers above a black reflecting basin. Living fire tongues rise straight out of the rippling water around its base, the polished faces glow with firelight and the water mirrors the flames."))).V).Put("YRD-058", NewObj(3).Put("spec", ((V)("chiminea"))).Put("live", ((V)("Live fire"))).Put("note", ((V)("A pot-bellied terracotta chiminea with a hand-painted Talavera band on a wrought-iron stand. The logs and flames burn inside the clay chamber behind the arched mouth (you can see the wall thickness at the lip), smoke and sparks rise from the chimney and the mouth throws a warm glow on the ground."))).V).Put("YRD-038", NewObj(4).Put("spec", ((V)("bowlPit"))).Put("play", ((V)("fire"))).Put("live", ((V)("Tap to light"))).Put("note", ((V)("A deep steel bowl fire pit with a wide lip, four bent tube legs and a poker. The bowl is soot-darkened inside with a bed of ash and three split logs. Tap to light it: flames roar up out of the logs, coals and log cracks glow, embers drift up and smoke rises."))).V).Put("YRD-022", NewObj(4).Put("spec", ((V)("kettle"))).Put("play", ((V)("grill"))).Put("live", ((V)("Tap to grill"))).Put("note", ((V)("The classic red enamel kettle grill: glossy dome lid with a chrome vent and thermometer, black handle, ash catcher, triangle rack and two wheels. Tap to grill: the lid comes off and hangs on the side, the charcoal glows, burgers with melting cheese, sausages and corn sizzle and smoke billows up."))).V).Put("YRD-002", NewObj(4).Put("spec", ((V)("hibachi"))).Put("play", ((V)("coals"))).Put("live", ((V)("Tap to light"))).Put("note", ((V)("A heavy cast-iron hibachi with casting ribs, rust patina, sliding draft doors, wooden end handles and twin grates on notched posts. Tap to light: the draft doors slide open, the briquettes catch one by one (orange cores, grey ash coat), small flames lick up and two yakitori skewers start to sizzle."))).V).V);
edit6_82 = GetC(RD_8, "edit", ref _ic[340]);
Set(RD_8, "edit", Fn((V _arrowThis2950, int _argc2943, V rows_2949, V _a2946, V _a2947, V _a2948, V[] _rest2944) => {
return InvokeC(Call(edit6_82, V.Undef, rows_2949), "map", ref _ic[345], Fn((V _arrowThis2958, int _argc2951, V r_2957, V _a2954, V _a2955, V _a2956, V[] _rest2952) => {
return (Truthy(GetK(GetC(RD_8, "SET7", ref _ic[343]), GetC(r_2957, "id", ref _ic[344]))) ? Object_assign(NewObj(0).V, r_2957, GetK(GetC(RD_8, "SET7", ref _ic[341]), GetC(r_2957, "id", ref _ic[342]))) : r_2957);
}, 1, "", true));
}, 1, "", true));
Set(RD_8, "H7", NewObj(37).Put("isPlay", isPlay_38).Put("B", B_39).Put("anV", anV_41).Put("atV", atV_42).Put("once", once_43).Put("onceT", onceT_44).Put("st", st_45).Put("G", G_46).Put("L", L_47).Put("lerp", lerp_48).Put("lerpA", lerpA_50).Put("ellPts", ellPts_51).Put("rrPts", rrPts_52).Put("shPts", shPts_53).Put("lp", lp_54).Put("sp", sp_55).Put("quad", quad_56).Put("planeT", planeT_57).Put("facing", facing_58).Put("aboveFront", aboveFront_59).Put("tube", tube_60).Put("curve", curve_61).Put("water", water_68).Put("WP", WP_63).Put("WDEF", WDEF_69).Put("fall", fall_70).Put("stream", stream_71).Put("FDEF", FDEF_72).Put("flames", flames_76).Put("tongue", tongue_74).Put("embers", embers_75).Put("smoke", smoke_77).Put("glowE", glowE_78).Put("DUCK", DUCK_79).Put("BBALL", BBALL_80).Put("BBDEF", BBDEF_81).Put("ripple", ripple_66).V);
Set(RD_8, "PLUS7", ((V)(1D)));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
