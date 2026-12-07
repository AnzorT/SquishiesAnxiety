// beach.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_beach_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;
        static System.Text.RegularExpressions.Regex RX2;
        // WY (beach.js:6), called directly
        static double H168(double y_169) { return ((652D + (1.235 * (y_169 - 100D))) / 652D); }
        // n3 (beach.js:11), called directly
        static double H378(double v_379) { return (Round((v_379 * 1000D)) / 1000D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("<", "g");
RX1 = JsRegExp.Compile("\"", "g");
RX2 = JsRegExp.Compile("&", "g");
_ic = NewIC(142);
_mc = NewMC(96);
_sh = new Shape[27];
_ln = new string[][] {
new string[] { "x", "y", "t", "f", "sz" },
new string[] { "polys", "texts", "hit", "spawn", "walk" },
new string[] { "defs", "body" },
new string[] { "season", "sand", "pier", "light", "night" },
new string[] { "id", "x", "y", "w", "h", "ax", "ay", "src", "kind" },
new string[] { "b0", "b1", "l0", "l1", "r0", "r1", "w0", "w1", "wr0", "wr1", "trim", "pat", "f0", "f1", "f2", "fl", "fd", "fli", "edge", "op", "door", "doorL" },
new string[] { "id", "to", "hit", "spawn", "walk", "lock" },
new string[] { "lines", "dark", "light", "tiles" },
new string[] { "P", "decor", "texts", "doors", "floor", "fop", "wall", "out", "beach", "dark", "rusty", "name", "light" },
new string[] { "length" },
new string[] { "d", "f", "s", "w", "o" },
new string[] { "y0", "y1", "py0", "py1", "xe", "xp1", "face" },
new string[] { "x", "y", "face" },
new string[] { "x", "y", "face" },
new string[] { "season" },
new string[] { "sunny", "rainy", "snowy" },
new string[] { "sunny", "rainy", "snowy" },
new string[] { "n", "a", "b", "e", "face", "post", "rail" },
new string[] { "n", "a", "b", "e", "face", "post", "rail" },
new string[] { "n", "a", "b", "e", "face", "post", "rail" },
new string[] { "n", "a", "b", "e", "face", "post", "rail" },
new string[] { "n", "a", "b", "e", "face", "post", "rail" },
new string[] { "s", "to", "lab" },
new string[] { "name", "unlock", "out", "beach", "visit", "doors", "start", "toys" },
new string[] { "id", "to", "hit", "spawn", "walk", "lock" },
new string[] { "decor", "texts", "doors" },
new string[] { "LV", "PIER", "FISH", "shore", "onPier", "inSea", "wet", "clamp", "randSand", "randSea", "itemX", "nearPier", "scene", "thumb", "props", "shellSvg", "SHELLK", "gate", "WY", "rng", "setSeason", "season", "ice", "ready" }
};
Call(Named(boot_1010 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc1323 = _mc;
IC[] _ic1004 = _ic;
V X_8 = default;
V K_9 = default;
V f1_10 = default;
V mix_11 = default;
V shade_12 = default;
double VW_13 = 0;
double PI_14 = 0;
double LV_15 = 0;
V WY_16 = default;
V sideB_17 = default;
V hash_18 = default;
V rng_19 = default;
V rep_20 = default;
V n3_21 = default;
V pd_22 = default;
V esc_23 = default;
V P_24 = default;
V AT_25 = default;
V AN_26 = default;
V SPL_27 = default;
V circ_28 = default;
V ell_29 = default;
V rr_30 = default;
V stp_31 = default;
V LG_32 = default;
V RG_33 = default;
double SO_34 = 0;
double BY0_35 = 0;
double BM_36 = 0;
V shore_37 = default;
V PIER_38 = default;
V FISH_39 = default;
V B_40 = default;
V ice_41 = default;
V onPier_42 = default;
V inSea_43 = default;
V wet_44 = default;
V nearPier_45 = default;
V clamp_46 = default;
V randSand_47 = default;
V randSea_48 = default;
V itemX_49 = default;
V gate_50 = default;
V polySvg_51 = default;
V textSvg_52 = default;
V SKY_53 = default;
V SEA_54 = default;
V SAND_55 = default;
V NIGHT_56 = default;
V PIERS_57 = default;
V scene_58 = default;
V thumb_59 = default;
V SHELLK_60 = default;
V shellSvg_61 = default;
V snowmanSvg_62 = default;
V SNOWMEN_63 = default;
V props_64 = default;
V shell0_65 = default;
V AUG_66 = default;
V BSH_67 = default;
V beachShell_68 = default;
if (_self1.IsNullish) _self1 = GlobalV;
clamp_46 = FnTup((V _self69, int _argc70, V x_76, V y_77, V m_78, V o_79, V[] _rest71) => {
MC[] _mc83 = _mc;
IC[] _ic82 = _ic;
V L_80 = default;
if (_self69.IsNullish) _self69 = GlobalV;
o_79 = (o_79 is var _t81 && Truthy(_t81) ? _t81 : NewObj(0).V);
y_77 = ((V)(Max(BY0_35, Min(ToNum(GetC(X_8, "FY1", ref _ic82[0])), ToNum(y_77)))));
L_80 = Add(InvokeC(X_8, "edge", ref _mc83[0], y_77), ((V)((m_78.IsNullish ? BM_36 : Min(ToNum(m_78), BM_36)))));
if (Truthy((Call(nearPier_45, V.Undef, x_76, y_77) is var _t84 && !Truthy(_t84) ? _t84 : (GtN(x_76, (ToNum(Call(shore_37, V.Undef, y_77)) - 24D)) ? V.True : V.False)))) {
if (GtN(x_76, (ToNum(GetC(PIER_38, "xe", ref _ic82[1])) - 6D))) {
return new Tup(((V)(Min((ToNum(GetC(PIER_38, "xp1", ref _ic82[2])) - 10D), ToNum(x_76)))), ((V)(Max(ToNum(Add(GetC(PIER_38, "py0", ref _ic82[3]), ((V)(6D)))), Min((ToNum(GetC(PIER_38, "py1", ref _ic82[4])) - 6D), ToNum(y_77))))));
}
return new Tup(((V)(Max(ToNum(Add(GetC(PIER_38, "x0", ref _ic82[5]), ((V)(8D)))), ToNum(x_76)))), ((V)(Max(ToNum(Add(GetC(PIER_38, "y0", ref _ic82[6]), ((V)(4D)))), Min((ToNum(GetC(PIER_38, "y1", ref _ic82[7])) - 4D), ToNum(y_77))))));
}
if (Truthy(GetC(o_79, "sea", ref _ic82[8]))) {
double xs_85 = 0;
xs_85 = Min(834D, ToNum(x_76));
if (Gt(((V)(xs_85)), Add(Add(Call(shore_37, V.Undef, y_77), Call(ice_41, V.Undef)), ((V)(10D))))) {
V yy_86 = default;
yy_86 = y_77;
if (((Gt(((V)(xs_85)), GetC(PIER_38, "x0", ref _ic82[9])) && GtN(yy_86, (ToNum(GetC(PIER_38, "py0", ref _ic82[10])) - 16D))) && Lt(yy_86, Add(GetC(PIER_38, "py1", ref _ic82[11]), ((V)(12D)))))) {
yy_86 = (LtN(yy_86, (ToNum(Add(GetC(PIER_38, "py0", ref _ic82[14]), GetC(PIER_38, "py1", ref _ic82[15]))) / 2D)) ? ((V)((ToNum(GetC(PIER_38, "py0", ref _ic82[12])) - 16D))) : Add(GetC(PIER_38, "py1", ref _ic82[13]), ((V)(12D))));
}
return new Tup(((V)(xs_85)), ((V)(Max(BY0_35, Min(ToNum(GetC(X_8, "FY1", ref _ic82[16])), ToNum(yy_86))))));
}
}
return new Tup(((V)(Max(ToNum(L_80), Min((ToNum(Add(Call(shore_37, V.Undef, y_77), Call(ice_41, V.Undef))) - 18D), ToNum(x_76))))), y_77);
return default;
}, 4, "clamp", false);
randSand_47 = FnTup((V _self87, int _argc88, V R_94, V _a91, V _a92, V _a93, V[] _rest89) => {
MC[] _mc100 = _mc;
IC[] _ic98 = _ic;
double y_95 = 0;
V a_96 = default;
double b_97 = 0;
if (_self87.IsNullish) _self87 = GlobalV;
R_94 = (R_94 is var _t99 && Truthy(_t99) ? _t99 : GetC(GV("Math", ref _ic98[17]), "random", ref _ic98[18]));
y_95 = (118D + (ToNum(Call(R_94, V.Undef)) * (ToNum(GetC(X_8, "FY1", ref _ic98[19])) - 118D)));
a_96 = Add(InvokeC(X_8, "edge", ref _mc100[1], ((V)(y_95))), ((V)(40D)));
b_97 = (ToNum(Add(Call(shore_37, V.Undef, ((V)(y_95))), Call(ice_41, V.Undef))) - 40D);
return new Tup(Add(a_96, ((V)((ToNum(Call(R_94, V.Undef)) * Max(10D, (b_97 - ToNum(a_96))))))), ((V)(y_95)));
return default;
}, 1, "randSand", false);
randSea_48 = FnTup((V _self101, int _argc102, V R_108, V _a105, V _a106, V _a107, V[] _rest103) => {
IC[] _ic109 = _ic;
if (_self101.IsNullish) _self101 = GlobalV;
R_108 = (R_108 is var _t110 && Truthy(_t110) ? _t110 : GetC(GV("Math", ref _ic109[20]), "random", ref _ic109[21]));
{
double i_111 = 0;
i_111 = 0D;
while (true) {
if (!((i_111 < 20D))) break;
double y_113 = 0;
V a_114 = default;
double b_115 = 0;
y_113 = (140D + (ToNum(Call(R_108, V.Undef)) * (ToNum(GetC(X_8, "FY1", ref _ic109[22])) - 140D)));
if (((y_113 > (ToNum(GetC(PIER_38, "py0", ref _ic109[23])) - 16D)) && Lt(((V)(y_113)), Add(GetC(PIER_38, "py1", ref _ic109[24]), ((V)(12D)))))) {
goto _cont112;
}
a_114 = Add(Add(Call(shore_37, V.Undef, ((V)(y_113))), Call(ice_41, V.Undef)), ((V)(34D)));
b_115 = 826D;
if (((b_115 - ToNum(a_114)) < 20D)) {
goto _cont112;
}
return new Tup(Add(a_114, ((V)((ToNum(Call(R_108, V.Undef)) * (b_115 - ToNum(a_114)))))), ((V)(y_113)));
_cont112: ;
i_111++;
}
}
return new Tup(((V)(760D)), ((V)(300D)));
return default;
}, 1, "randSea", false);
itemX_49 = Fn((V _self116, int _argc117, V x_123, V y_124, V hx_125, V sea_126, V[] _rest118) => {
V s_127 = default;
if (_self116.IsNullish) _self116 = GlobalV;
s_127 = Add(Call(shore_37, V.Undef, y_124), Call(ice_41, V.Undef));
if (Truthy(sea_126)) {
return ((V)(Max(ToNum(Add(Add(s_127, hx_125), ((V)(8D)))), Min((VW_13 - 14D), ToNum(x_123)))));
}
return ((V)(Min(((ToNum(s_127) - (ToNum(hx_125) * 0.6)) - 6D), ToNum(x_123))));
return default;
}, 4, "itemX", false);
gate_50 = Fn((V _self128, int _argc129, V s_135, V lk_136, V lab_137, V _a134, V[] _rest130) => {
MC[] _mc199 = _mc;
IC[] _ic251 = _ic;
double t0_138 = 0;
double t1_139 = 0;
V M_140 = default;
V Q_141 = default;
V Ln_142 = default;
V W_143 = default;
V WL_144 = default;
V WD_145 = default;
V o_146 = default;
V T_147 = default;
Tup top_148 = default;
double w_149 = 0;
double h_150 = 0;
V cx_151 = default;
double cy_152 = 0;
V ny_153 = default;
V hit_154 = default;
double tm_155 = 0;
double y_156 = 0;
V ex_157 = default;
if (_self128.IsNullish) _self128 = GlobalV;
t0_138 = 0.42;
t1_139 = 0.66;
M_140 = FnTup((V _arrowThis166, int _argc158, V u_164, V v_165, V _a162, V _a163, V[] _rest159) => {
Tup p_167 = default;
p_167 = CallT(sideB_17, V.Undef, s_135, ((V)((t0_138 + ((t1_139 - t0_138) * ToNum(u_164))))));
return new Tup(p_167.Get(0), ((V)((ToNum(p_167.Get(1)) - ((72D * H168(ToNum(p_167.Get(1)))) * ToNum(v_165))))));
return default;
}, 2, "", true);
Q_141 = Fn((V _arrowThis177, int _argc170, V pts_176, V _a173, V _a174, V _a175, V[] _rest171) => {
MC[] _mc187 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_176, "map", ref _mc187[2], Fn((V _arrowThis185, int _argc178, V q_184, V _a181, V _a182, V _a183, V[] _rest179) => {
Tup p_186 = default;
p_186 = CallT(M_140, V.Undef, GetI(q_184, 0), GetI(q_184, 1));
return ((V)(JsStrBuf.Begin().V(Call(f1_10, V.Undef, p_186.Get(0))).S(" ").V(Call(f1_10, V.Undef, p_186.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc187[3], ((V)("L")))).S("Z").End()));
}, 1, "", true);
Ln_142 = Fn((V _arrowThis196, int _argc188, V a_194, V b_195, V _a192, V _a193, V[] _rest189) => {
Tup p_197 = default;
Tup q_198 = default;
p_197 = CallT(M_140, V.Undef, GetI(a_194, 0), GetI(a_194, 1));
q_198 = CallT(M_140, V.Undef, GetI(b_195, 0), GetI(b_195, 1));
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_10, V.Undef, p_197.Get(0))).S(" ").V(Call(f1_10, V.Undef, p_197.Get(1))).S("L").V(Call(f1_10, V.Undef, q_198.Get(0))).S(" ").V(Call(f1_10, V.Undef, q_198.Get(1))).End()));
return default;
}, 2, "", true);
W_143 = ((V)("#b8804a"));
WL_144 = ((V)("#d49a60"));
WD_145 = ((V)("#5e3c1c"));
o_146 = Arr();
T_147 = Arr();
PushC(o_146, ref _mc199[4], Call(pd_22, V.Undef, Call(Q_141, V.Undef, Arr(Arr(((V)((-0.2))), ((V)(0.02))), Arr(((V)(1.2)), ((V)(0.02))), Arr(((V)(1.2)), ((V)((-0.08)))), Arr(((V)((-0.2))), ((V)((-0.08)))))), ((V)("#2a1608")), ((V)(0D)), ((V)(0D)), ((V)(0.16))));
InvokeC(Arr(Arr(((V)((-0.07))), ((V)(0.05))), Arr(((V)(0.95)), ((V)(1.07)))), "forEach", ref _mc199[6], Fn((V _arrowThis211, int _argc200, V _a202, V _a203, V _a204, V _a205, V[] _rest201) => {
MC[] _mc212 = _mc;
V a_208 = default;
V b_210 = default;
{ V _t206 = ListOf(_a202);
{ V _t207 = GetIdx(_t206, 0D);
a_208 = _t207; }
{ V _t209 = GetIdx(_t206, 1D);
b_210 = _t209; }
}
InvokeC(o_146, "push", ref _mc212[5], Call(pd_22, V.Undef, Call(Q_141, V.Undef, Arr(Arr(a_208, ((V)(0D))), Arr(b_210, ((V)(0D))), Arr(b_210, ((V)(1.2))), Arr(a_208, ((V)(1.2))))), W_143, WD_145, ((V)(1.5))), Call(pd_22, V.Undef, Call(Ln_142, V.Undef, Arr(Add(a_208, ((V)(0.04))), ((V)(0.05))), Arr(Add(a_208, ((V)(0.04))), ((V)(1.15)))), ((V)("none")), WL_144, ((V)(1.2)), ((V)(0.8))));
return default;
}, 1, "", true));
InvokeC(o_146, "push", ref _mc199[7], Call(pd_22, V.Undef, Call(Q_141, V.Undef, Arr(Arr(((V)((-0.18))), ((V)(1.1))), Arr(((V)(1.18)), ((V)(1.1))), Arr(((V)(1.18)), ((V)(1.26))), Arr(((V)((-0.18))), ((V)(1.26))))), WL_144, WD_145, ((V)(1.5))), Call(pd_22, V.Undef, Call(Ln_142, V.Undef, Arr(((V)((-0.14))), ((V)(1.16))), Arr(((V)(1.14)), ((V)(1.16)))), ((V)("none")), ((V)("#f0c48a")), ((V)(1D)), ((V)(0.7))));
if (Truthy(lk_136)) {
Tup m_213 = default;
InvokeC(Arr(Arr(((V)(0.16)), ((V)(0.3))), Arr(((V)(0.5)), ((V)(0.64))), Arr(((V)(0.78)), ((V)(0.9)))), "forEach", ref _mc199[9], Fn((V _arrowThis226, int _argc214, V _a216, V i_220, V _a218, V _a219, V[] _rest215) => {
MC[] _mc227 = _mc;
V a_223 = default;
V b_225 = default;
{ V _t221 = ListOf(_a216);
{ V _t222 = GetIdx(_t221, 0D);
a_223 = _t222; }
{ V _t224 = GetIdx(_t221, 1D);
b_225 = _t224; }
}
return PushC(o_146, ref _mc227[8], Call(pd_22, V.Undef, Call(Q_141, V.Undef, Arr(Arr(((V)((-0.04))), a_223), Arr(((V)(1.04)), ((V)((ToNum(b_225) - 0.02)))), Arr(((V)(1.04)), Add(b_225, ((V)(0.1)))), Arr(((V)((-0.04))), Add(a_223, ((V)(0.12)))))), ((V)((NumTruthy((ToNum(i_220) % 2D)) ? "#a07a50" : "#b08a5e"))), ((V)("#6b4a2a")), ((V)(1D))));
}, 2, "", true));
m_213 = CallT(M_140, V.Undef, ((V)(0.5)), ((V)(0.56)));
InvokeC(o_146, "push", ref _mc199[10], Call(pd_22, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_10, V.Undef, ((V)((ToNum(m_213.Get(0)) - 4D))))).S(" ").V(Call(f1_10, V.Undef, ((V)((ToNum(m_213.Get(1)) - 2D))))).S("V").V(Call(f1_10, V.Undef, ((V)((ToNum(m_213.Get(1)) - 6D))))).S("a4 4 0 0 1 8 0V").V(Call(f1_10, V.Undef, ((V)((ToNum(m_213.Get(1)) - 2D))))).End())), ((V)("none")), ((V)("#5a5450")), ((V)(2.2))), Call(pd_22, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(m_213.Get(0)) - 6.5))), ((V)((ToNum(m_213.Get(1)) - 2D))), ((V)(13D)), ((V)(10.5)), ((V)(2.5))), ((V)("#ffd66b")), ((V)("#a87a1a")), ((V)(1D))), Call(pd_22, V.Undef, Call(circ_28, V.Undef, m_213.Get(0), Add(m_213.Get(1), ((V)(3.2))), ((V)(1.5))), ((V)("#7a5a10"))));
} else {
Tup a_228 = default;
Tup b_229 = default;
Tup c_230 = default;
a_228 = CallT(M_140, V.Undef, ((V)(0D)), ((V)(0.42)));
b_229 = CallT(M_140, V.Undef, ((V)(1D)), ((V)(0.42)));
c_230 = CallT(M_140, V.Undef, ((V)(0.5)), ((V)(0.3)));
PushC(o_146, ref _mc199[11], Call(pd_22, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_10, V.Undef, a_228.Get(0))).S(" ").V(Call(f1_10, V.Undef, a_228.Get(1))).S("Q").V(Call(f1_10, V.Undef, c_230.Get(0))).S(" ").V(Call(f1_10, V.Undef, Add(c_230.Get(1), ((V)(6D))))).S(" ").V(Call(f1_10, V.Undef, b_229.Get(0))).S(" ").V(Call(f1_10, V.Undef, b_229.Get(1))).End())), ((V)("none")), ((V)("#e8d2a0")), ((V)(2.4))));
InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "forEach", ref _mc199[13], Fn((V _arrowThis239, int _argc231, V u_237, V i_238, V _a235, V _a236, V[] _rest232) => {
MC[] _mc241 = _mc;
Tup q_240 = default;
q_240 = CallT(M_140, V.Undef, u_237, ((V)((0.34 - (FdLibm.Sin((ToNum(u_237) * PI_14)) * 0.06)))));
PushC(o_146, ref _mc241[12], Call(pd_22, V.Undef, Call(ell_29, V.Undef, q_240.Get(0), Add(q_240.Get(1), ((V)(3D))), ((V)(2.6)), ((V)(3.2))), GetK(Arr(((V)("#ffb3a0")), ((V)("#fff1d8")), ((V)("#9fe0e0"))), i_238), ((V)("#8a5a2c")), ((V)(0.8))));
return default;
}, 2, "", true));
}
top_148 = CallT(M_140, V.Undef, ((V)(0.5)), ((V)(1.26)));
w_149 = (16D + (ToNum(GetLen(lab_137)) * 5.2));
h_150 = 15D;
cx_151 = top_148.Get(0);
cy_152 = (ToNum(top_148.Get(1)) - 14D);
ny_153 = top_148.Get(1);
PushC(o_146, ref _mc199[14], Call(pd_22, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_10, V.Undef, ((V)((ToNum(cx_151) - (w_149 * 0.3)))))).S(" ").V(Call(f1_10, V.Undef, ((V)((cy_152 - (h_150 / 2D)))))).S("L").V(Call(f1_10, V.Undef, ((V)((ToNum(cx_151) - (w_149 * 0.3)))))).S(" ").V(Call(f1_10, V.Undef, ny_153)).S("M").V(Call(f1_10, V.Undef, Add(cx_151, ((V)((w_149 * 0.3)))))).S(" ").V(Call(f1_10, V.Undef, ((V)((cy_152 - (h_150 / 2D)))))).S("L").V(Call(f1_10, V.Undef, Add(cx_151, ((V)((w_149 * 0.3)))))).S(" ").V(Call(f1_10, V.Undef, ny_153)).End())), ((V)("none")), ((V)("#6b4426")), ((V)(1.2))));
InvokeC(o_146, "push", ref _mc199[15], Call(pd_22, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(cx_151) - (w_149 / 2D)))), ((V)(((cy_152 - (h_150 / 2D)) + 1.6))), ((V)(w_149)), ((V)(h_150)), ((V)(3D))), ((V)("rgba(60,30,10,0.28)"))), Call(pd_22, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(cx_151) - (w_149 / 2D)))), ((V)((cy_152 - (h_150 / 2D)))), ((V)(w_149)), ((V)(h_150)), ((V)(3D))), ((V)((Truthy(lk_136) ? "#c9b896" : "#fff2cf"))), ((V)((Truthy(lk_136) ? "#7d6248" : "#8a5a2c"))), ((V)(1.8))));
if (!(Truthy(lk_136))) {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc199[17], Fn((V _arrowThis249, int _argc242, V sg_248, V _a245, V _a246, V _a247, V[] _rest243) => {
MC[] _mc250 = _mc;
return PushC(o_146, ref _mc250[16], Call(pd_22, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_10, V.Undef, ((V)((ToNum(Add(cx_151, ((V)((ToNum(sg_248) * ((w_149 / 2D) - 6D)))))) - 3D))))).S(" ").V(Call(f1_10, V.Undef, ((V)(cy_152)))).S("q1.5 -2.4 3 0t3 0").End())), ((V)("none")), ((V)("#3fa8d8")), ((V)(1.2))));
}, 1, "", true));
}
PushC(T_147, ref _mc199[18], Lit(ref _sh[0], _ln[0], cx_151, ((V)((cy_152 + 3.6))), lab_137, ((V)((Truthy(lk_136) ? "#b23a2e" : "#5b3418"))), ((V)(8.8))));
hit_154 = Add(Call(Q_141, V.Undef, Arr(Arr(((V)((-0.24))), ((V)((-0.04)))), Arr(((V)(1.24)), ((V)((-0.04)))), Arr(((V)(1.24)), ((V)(1.5))), Arr(((V)((-0.24))), ((V)(1.5))))), Call(rr_30, V.Undef, ((V)(((ToNum(cx_151) - (w_149 / 2D)) - 2D))), ((V)(((cy_152 - (h_150 / 2D)) - 2D))), ((V)((w_149 + 4D))), ((V)((h_150 + 4D))), ((V)(3D))));
tm_155 = ((t0_138 + t1_139) / 2D);
y_156 = Max(ToNum(Add(GetC(X_8, "FY0", ref _ic251[25]), ((V)(6D)))), ((100D + (162D * tm_155)) + 10D));
ex_157 = Add(InvokeC(X_8, "edge", ref _mc199[19], ((V)(y_156))), ((V)(30D)));
return Lit(ref _sh[1], _ln[1], o_146, T_147, hit_154, Arr((SEqS(s_135, "L") ? ex_157 : ((V)((VW_13 - ToNum(ex_157))))), ((V)(y_156))), Arr((SEqS(s_135, "L") ? Add(ex_157, ((V)(90D))) : ((V)(((VW_13 - ToNum(ex_157)) - 90D)))), ((V)((y_156 + 10D)))));
return default;
}, 3, "gate", false);
scene_58 = Fn((V _self252, int _argc253, V o_259, V _a256, V _a257, V _a258, V[] _rest254) => {
MC[] _mc335 = _mc;
IC[] _ic313 = _ic;
V sea_260 = default;
V nt_261 = default;
double st_262 = 0;
double pt_263 = 0;
double lt_264 = 0;
V rainy_265 = default;
V snowy_266 = default;
V sunny_267 = default;
V R_268 = default;
V NM_269 = default;
double icew_270 = 0;
double spd_271 = 0;
V sk_272 = default;
V SC_273 = default;
V sand_274 = default;
V sandD_275 = default;
V sandL_276 = default;
V wetC_277 = default;
V SH_278 = default;
V shoreD_279 = default;
V shoreOff_280 = default;
V seaPoly_281 = default;
V sandPoly_282 = default;
V d_283 = default;
JsStrBuf s_284 = null;
V cloud_285 = default;
double CL_286 = 0;
V cc_287 = default;
double NCR_288 = 0;
V Rt_289 = default;
double fo_290 = 0;
double fd_291 = 0;
V palm_292 = default;
V DF_293 = default;
V g_294 = default;
V PR_295 = default;
V X0_296 = default;
V Y0_297 = default;
V Y1_298 = default;
V XE_299 = default;
V Q0_300 = default;
V Q1_301 = default;
V XP_302 = default;
V FC_303 = default;
V pa_304 = default;
V pb_305 = default;
V pe_306 = default;
V pf_307 = default;
V pp_308 = default;
JsStrBuf pl_309 = null;
V railPosts_310 = default;
V glow_311 = default;
if (_self252.IsNullish) _self252 = GlobalV;
o_259 = (o_259 is var _t312 && Truthy(_t312) ? _t312 : NewObj(0).V);
sea_260 = (Truthy(GetK(SKY_53, GetC(o_259, "season", ref _ic313[27]))) ? GetC(o_259, "season", ref _ic313[26]) : ((V)("sunny")));
nt_261 = (!(!(Truthy(GetC(o_259, "night", ref _ic313[28])))) ? V.True : V.False);
st_262 = Max(1D, Min(5D, ToNum((GetC(o_259, "sand", ref _ic313[29]) is var _t314 && Truthy(_t314) ? _t314 : ((V)(1D))))));
pt_263 = Max(1D, Min(5D, ToNum((GetC(o_259, "pier", ref _ic313[30]) is var _t315 && Truthy(_t315) ? _t315 : ((V)(1D))))));
lt_264 = Max(0D, Min(5D, ToNum((GetC(o_259, "light", ref _ic313[31]) is var _t316 && Truthy(_t316) ? _t316 : ((V)(0D))))));
rainy_265 = (SEqS(sea_260, "rainy") ? V.True : V.False);
snowy_266 = (SEqS(sea_260, "snowy") ? V.True : V.False);
sunny_267 = (SEqS(sea_260, "sunny") ? V.True : V.False);
R_268 = Call(rng_19, V.Undef, ((V)(JsStrBuf.Begin().S("beach").V(sea_260).N(st_262).N(pt_263).End())));
NM_269 = Fn((V _arrowThis325, int _argc317, V c_323, V k_324, V _a321, V _a322, V[] _rest318) => {
return (Truthy(nt_261) ? Call(mix_11, V.Undef, c_323, NIGHT_56, k_324) : c_323);
}, 2, "", true);
icew_270 = (Truthy(snowy_266) ? 62D : 0D);
spd_271 = (Truthy(rainy_265) ? 0.62 : (Truthy(snowy_266) ? 1.8 : 1D));
sk_272 = InvokeC(GetK(SKY_53, sea_260), "map", ref _mc335[20], Fn((V _arrowThis334, int _argc326, V c_332, V i_333, V _a330, V _a331, V[] _rest327) => {
return Call(NM_269, V.Undef, c_332, ((V)((Truthy(i_333) ? 0.72 : 0.82))));
}, 2, "", true));
SC_273 = InvokeC(GetK(SEA_54, sea_260), "map", ref _mc335[21], Fn((V _arrowThis343, int _argc336, V c_342, V _a339, V _a340, V _a341, V[] _rest337) => {
return Call(NM_269, V.Undef, c_342, ((V)(0.62)));
}, 1, "", true));
sand_274 = GetIdx(SAND_55, (st_262 - 1D));
if (Truthy(rainy_265)) {
sand_274 = Call(mix_11, V.Undef, sand_274, ((V)("#8a7a5c")), ((V)(0.22)));
}
if (Truthy(snowy_266)) {
sand_274 = Call(mix_11, V.Undef, sand_274, ((V)("#e6ecf0")), ((V)(0.3)));
}
sand_274 = Call(NM_269, V.Undef, sand_274, ((V)(0.5)));
sandD_275 = Call(shade_12, V.Undef, sand_274, ((V)(0.86)));
sandL_276 = Call(mix_11, V.Undef, sand_274, ((V)("#ffffff")), ((V)(0.25)));
wetC_277 = Call(mix_11, V.Undef, sand_274, ((V)((Truthy(rainy_265) ? "#5a4a30" : "#8a6a3a"))), ((V)(0.32)));
SH_278 = Call(rep_20, V.Undef, ((V)(36D)), FnTup((V _arrowThis351, int _argc344, V i_350, V _a347, V _a348, V _a349, V[] _rest345) => {
double y_352 = 0;
y_352 = (54D + (((393D - 54D) * ToNum(i_350)) / 35D));
return new Tup(Call(shore_37, V.Undef, ((V)(y_352))), ((V)(y_352)));
return default;
}, 1, "", true));
shoreD_279 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(SH_278, "map", ref _mc335[22], Fn((V _arrowThis360, int _argc353, V q_359, V _a356, V _a357, V _a358, V[] _rest354) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_10, V.Undef, GetI(q_359, 0))).S(" ").V(Call(f1_10, V.Undef, GetI(q_359, 1))).End()));
}, 1, "", true)), "join", ref _mc335[23], ((V)("L")))).End()));
shoreOff_280 = Fn((V _arrowThis368, int _argc361, V dx_367, V _a364, V _a365, V _a366, V[] _rest362) => {
MC[] _mc377 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(SH_278, "map", ref _mc377[24], Fn((V _arrowThis376, int _argc369, V q_375, V _a372, V _a373, V _a374, V[] _rest370) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_10, V.Undef, Add(GetI(q_375, 0), ((V)((ToNum(dx_367) * H168(Max(100D, ToNum(GetI(q_375, 1)))))))))).S(" ").V(Call(f1_10, V.Undef, GetI(q_375, 1))).End()));
}, 1, "", true)), "join", ref _mc377[25], ((V)("L")))).End()));
}, 1, "", true);
seaPoly_281 = ((V)(JsStrBuf.Begin().V(shoreD_279).S("L870 393L870 54Z").End()));
sandPoly_282 = ((V)(JsStrBuf.Begin().S("M-20 54").V(InvokeC(shoreD_279, "replace", ref _mc335[26], ((V)("M")), ((V)("L")))).S("L-20 400Z").End()));
d_283 = ((V)(JsStrBuf.Begin().V(Add(Add(Add(Add(Add(Add(Add(Call(LG_32, V.Undef, ((V)("bzSky")), Arr(Arr(((V)(0D)), GetI(sk_272, 0)), Arr(((V)(1D)), GetI(sk_272, 1))), ((V)("x1=\"0\" y1=\"-60\" x2=\"0\" y2=\"60\" gradientUnits=\"userSpaceOnUse\""))), Call(LG_32, V.Undef, ((V)("bzSea")), Arr(Arr(((V)(0D)), GetI(SC_273, 0)), Arr(((V)(0.12)), GetI(SC_273, 1)), Arr(((V)(0.55)), GetI(SC_273, 2)), Arr(((V)(1D)), Call(mix_11, V.Undef, GetI(SC_273, 2), GetI(SC_273, 3), ((V)(0.4))))), ((V)("x1=\"0\" y1=\"54\" x2=\"0\" y2=\"393\" gradientUnits=\"userSpaceOnUse\"")))), Call(LG_32, V.Undef, ((V)("bzSand")), Arr(Arr(((V)(0D)), Call(mix_11, V.Undef, sand_274, GetI(sk_272, 1), ((V)(0.25)))), Arr(((V)(0.25)), sand_274), Arr(((V)(1D)), Call(mix_11, V.Undef, sand_274, ((V)("#ffffff")), ((V)((Truthy(nt_261) ? 0D : 0.12)))))), ((V)("x1=\"0\" y1=\"54\" x2=\"0\" y2=\"393\" gradientUnits=\"userSpaceOnUse\"")))), Call(LG_32, V.Undef, ((V)("bzDune")), Arr(Arr(((V)(0D)), Call(mix_11, V.Undef, sandL_276, ((V)("#ffffff")), ((V)(0.1)))), Arr(((V)(0.55)), sand_274), Arr(((V)(1D)), sandD_275)), ((V)("x1=\"0\" y1=\"10\" x2=\"0\" y2=\"120\" gradientUnits=\"userSpaceOnUse\"")))), Call(LG_32, V.Undef, ((V)("bzDune2")), Arr(Arr(((V)(0D)), Call(mix_11, V.Undef, sand_274, GetI(sk_272, 1), ((V)(0.45)))), Arr(((V)(1D)), Call(mix_11, V.Undef, sand_274, GetI(sk_272, 1), ((V)(0.2))))))), Call(RG_33, V.Undef, ((V)("bzGlow")), Arr(Arr(((V)(0D)), ((V)("#fff2b0")), ((V)(0.85))), Arr(((V)(0.4)), ((V)("#ffd88a")), ((V)(0.35))), Arr(((V)(1D)), ((V)("#ffd88a")), ((V)(0D)))))), Call(RG_33, V.Undef, ((V)("bzSun")), Arr(Arr(((V)(0D)), ((V)("#fffbe0")), ((V)(0.95))), Arr(((V)(0.5)), ((V)("#fff1a8")), ((V)(0.4))), Arr(((V)(1D)), ((V)("#fff1a8")), ((V)(0D)))))), Call(RG_33, V.Undef, ((V)("bzCyan")), Arr(Arr(((V)(0D)), ((V)("#bffcff")), ((V)(0.9))), Arr(((V)(0.45)), ((V)("#4fe0f0")), ((V)(0.35))), Arr(((V)(1D)), ((V)("#4fe0f0")), ((V)(0D))))))).S(string.Concat("<clipPath id=\"bzSeaC\"><path d=\"", ToStr(seaPoly_281), "\"/></clipPath><clipPath id=\"bzSandC\"><path d=\"", ToStr(sandPoly_282), "\"/></clipPath>")).S(string.Concat("<filter id=\"bzB3\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"3\"/></filter><filter id=\"bzB8\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"8\"/></filter>", "")).S(string.Concat("<pattern id=\"bzWv\" width=\"54\" height=\"22\" patternUnits=\"userSpaceOnUse\"><path d=\"M4 6q6-4 12 0t12 0M30 17q6-4 12 0\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.3\" stroke-linecap=\"round\"/><animateTransform attributeName=\"patternTransform\" type=\"translate\" values=\"0 0;-54 22\" dur=\"", NumStr(H378((14D * spd_271))), "s\" repeatCount=\"indefinite\"/></pattern>")).S(string.Concat("<pattern id=\"bzWv2\" width=\"90\" height=\"34\" patternUnits=\"userSpaceOnUse\"><path d=\"M8 10q9-5 18 0t18 0M52 26q8-4 16 0\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.8\" stroke-linecap=\"round\"/><animateTransform attributeName=\"patternTransform\" type=\"translate\" values=\"0 0;-90 34\" dur=\"", NumStr(H378((21D * spd_271))), "s\" repeatCount=\"indefinite\"/></pattern>")).End()));
s_284 = new JsStrBuf("");
s_284.S(string.Concat("<rect x=\"-20\" y=\"-70\" width=\"900\" height=\"140\" fill=\"url(#bzSky)\"/>", ""));
if (Truthy(nt_261)) {
V Rs_380 = default;
Rs_380 = Call(rng_19, V.Undef, ((V)("stars")));
s_284.V(InvokeC(Call(rep_20, V.Undef, ((V)(46D)), Fn((V _arrowThis388, int _argc381, V i_387, V _a384, V _a385, V _a386, V[] _rest382) => {
double x_389 = 0;
double y_390 = 0;
double r_391 = 0;
double dd_392 = 0;
x_389 = (ToNum(Call(Rs_380, V.Undef)) * 860D);
y_390 = ((-48D) + (ToNum(Call(Rs_380, V.Undef)) * 96D));
r_391 = (0.6 + (ToNum(Call(Rs_380, V.Undef)) * 1.1));
dd_392 = (1.6 + (ToNum(Call(Rs_380, V.Undef)) * 2.4));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_10, V.Undef, ((V)(x_389)))), "\" cy=\"", ToStr(Call(f1_10, V.Undef, ((V)(y_390)))), "\" r=\"", ToStr(Call(f1_10, V.Undef, ((V)(r_391)))), "\" fill=\"#fffbe6\">", ToStr(Call(AN_26, V.Undef, ((V)("opacity")), ((V)("1;0.25;1")), ((V)(dd_392)), ((V)(((-ToNum(Call(Rs_380, V.Undef))) * dd_392))))), "</circle>")));
return default;
}, 1, "", true)), "join", ref _mc335[27], ((V)(""))));
s_284.S(string.Concat("<circle cx=\"620\" cy=\"-16\" r=\"46\" fill=\"url(#bzSun)\" opacity=\"0.5\"/>", "")).V(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(620D)), ((V)((-16D))), ((V)(17D))), ((V)("#fff8dc")))).V(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(628D)), ((V)((-21D))), ((V)(15D))), GetI(sk_272, 0))).V(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(612D)), ((V)((-12D))), ((V)(2.4))), ((V)("#efe6c4")), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.7\""))));
} else {
if (!(Truthy(rainy_265))) {
s_284.S(string.Concat("<circle cx=\"630\" cy=\"-22\" r=\"60\" fill=\"url(#bzSun)\"/>", "")).V(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(630D)), ((V)((-22D))), ((V)(19D))), ((V)((Truthy(snowy_266) ? "#fffdf2" : "#fff4b8"))), ((V)("#ffe07a")), ((V)(1.4))));
}
}
cloud_285 = Fn((V _arrowThis404, int _argc393, V x_399, V y_400, V k_401, V c_402, V[] _rest394) => {
V op_403 = default;
op_403 = (_argc393 > 4 ? _rest394[0] : V.Undef);
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(f1_10, V.Undef, x_399)), " ", ToStr(Call(f1_10, V.Undef, y_400)), ") scale(", NumStr(H378(ToNum(k_401))), ")\" opacity=\"", ToStr(op_403), "\">", ToStr(Call(P_24, V.Undef, ((V)("M-34 8C-46 8-48-6-36-8C-36-22-16-26-8-16C-2-30 22-28 24-12C40-14 44 6 30 8Z")), c_402, Call(mix_11, V.Undef, c_402, ((V)("#7a9ab0")), ((V)(0.35))), ((V)(1.2)))), ToStr(Call(P_24, V.Undef, ((V)("M-28 2C-24-6-14-6-10-2")), ((V)("none")), ((V)("#ffffff")), ((V)(1.4)), ((V)(" opacity=\"0.7\"")))), "</g>")));
}, 5, "", true);
CL_286 = (Truthy(rainy_265) ? 9D : (Truthy(snowy_266) ? 6D : 4D));
cc_287 = (Truthy(rainy_265) ? Call(NM_269, V.Undef, ((V)("#d6dce2")), ((V)(0.6))) : Call(NM_269, V.Undef, ((V)("#ffffff")), ((V)(0.6))));
Call(rep_20, V.Undef, ((V)(CL_286)), Fn((V _arrowThis412, int _argc405, V i_411, V _a408, V _a409, V _a410, V[] _rest406) => {
double y_413 = 0;
double k_414 = 0;
double dur_415 = 0;
double x0_416 = 0;
y_413 = ((-40D) + ((ToNum(i_411) * 23D) % 70D));
k_414 = (0.7 + ((ToNum(i_411) % 3D) * 0.3));
dur_415 = ((90D + (ToNum(i_411) * 23D)) / (Truthy(rainy_265) ? 1.6 : 1D));
x0_416 = (-80D);
s_284.S(string.Concat("<g>", ToStr(Call(AT_25, V.Undef, ((V)("translate")), ((V)(string.Concat(NumStr(x0_416), " 0;", NumStr(940D), " 0"))), ((V)(dur_415)), ((V)(((-dur_415) * ((ToNum(i_411) * 0.37) % 1D)))))), ToStr(Call(cloud_285, V.Undef, ((V)(0D)), ((V)(y_413)), ((V)((k_414 * (Truthy(rainy_265) ? 1.4 : 1D)))), cc_287, ((V)((Truthy(rainy_265) ? 0.95 : 0.9))))), "</g>"));
return default;
}, 1, "", true));
s_284.S(string.Concat("<g clip-path=\"url(#bzSeaC)\"><rect x=\"0\" y=\"50\" width=\"870\" height=\"350\" fill=\"url(#bzSea)\"/></g>", ""));
s_284.V(Call(P_24, V.Undef, ((V)("M688 56C700 44 716 40 730 44C742 34 764 36 776 46C790 46 800 52 806 56Z")), Call(NM_269, V.Undef, ((V)((Truthy(snowy_266) ? "#cfe0e4" : "#7fb87a"))), ((V)(0.6))), Call(NM_269, V.Undef, ((V)("#4f7a50")), ((V)(0.6))), ((V)(1D))));
s_284.S(string.Concat("<g>", ToStr(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)(756D)), ((V)(22D)), ((V)(8D)), ((V)(26D)), ((V)(2D))), Call(NM_269, V.Undef, ((V)("#fffaf1")), ((V)(0.5))), Call(NM_269, V.Undef, ((V)("#7a6a5a")), ((V)(0.5))), ((V)(1D)))), ToStr(Call(P_24, V.Undef, ((V)("M756 30H764M756 38H764")), ((V)("none")), ((V)("#e2554a")), ((V)(2.6)))), ToStr(Call(P_24, V.Undef, ((V)("M754 22H766L760 15Z")), Call(NM_269, V.Undef, ((V)("#e2554a")), ((V)(0.4))), Call(NM_269, V.Undef, ((V)("#7a2a20")), ((V)(0.5))), ((V)(1D)))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(760D)), ((V)(19D)), ((V)(2.6))), ((V)((Truthy(nt_261) ? "#fff1a8" : "#fff8d8"))))), "</g>"));
if (Truthy(nt_261)) {
s_284.S(string.Concat("<g>", ToStr(Call(AT_25, V.Undef, ((V)("rotate")), ((V)("0 760 19;360 760 19")), ((V)(6D)))), "<path d=\"M760 19L860 4L860 34Z\" fill=\"#fff1a8\" opacity=\"0.22\"/></g><circle cx=\"760\" cy=\"19\" r=\"10\" fill=\"url(#bzGlow)\"/>"));
}
s_284.S(string.Concat("<g>", ToStr(Call(AT_25, V.Undef, ((V)("translate")), ((V)("400 0;900 0")), ((V)((110D * spd_271))), ((V)((-40D))))), "<g transform=\"translate(0 53)\">", ToStr(Call(P_24, V.Undef, ((V)("M-8 0H8L5 3H-5Z")), Call(NM_269, V.Undef, ((V)("#c4651f")), ((V)(0.5))))), ToStr(Call(P_24, V.Undef, ((V)("M0 -1V-14L7 -2Z")), Call(NM_269, V.Undef, ((V)("#ffffff")), ((V)(0.5))), Call(NM_269, V.Undef, ((V)("#b8c4cc")), ((V)(0.5))), ((V)(0.6)))), "</g></g>"));
s_284.S(string.Concat("<g clip-path=\"url(#bzSeaC)\">", ""));
s_284.V(Call(P_24, V.Undef, Call(shoreOff_280, V.Undef, ((V)(16D))), ((V)("none")), Call(NM_269, V.Undef, GetI(GetK(SEA_54, sea_260), 3), ((V)(0.6))), ((V)(70D)), ((V)(" opacity=\"0.75\" filter=\"url(#bzB8)\""))));
s_284.S(string.Concat("<rect x=\"300\" y=\"60\" width=\"570\" height=\"340\" fill=\"url(#bzWv)\" opacity=\"", NumStr((Truthy(rainy_265) ? 0.45 : 0.28)), "\"/><rect x=\"300\" y=\"120\" width=\"570\" height=\"280\" fill=\"url(#bzWv2)\" opacity=\"", NumStr((Truthy(rainy_265) ? 0.4 : 0.22)), "\"/>"));
NCR_288 = (Truthy(rainy_265) ? 16D : 9D);
Call(rep_20, V.Undef, ((V)(NCR_288)), Fn((V _arrowThis424, int _argc417, V i_423, V _a420, V _a421, V _a422, V[] _rest418) => {
double y_425 = 0;
V xs_426 = default;
double k_427 = 0;
double dur_428 = 0;
y_425 = (70D + ((ToNum(i_423) * 61D) % 320D));
xs_426 = Add(Add(Call(shore_37, V.Undef, ((V)(y_425))), ((V)(40D))), ((V)(((ToNum(i_423) * 97D) % 260D))));
k_427 = (H168(Max(100D, y_425)) * (Truthy(rainy_265) ? 1.4 : 1D));
dur_428 = ((5D + (ToNum(i_423) % 4D)) * spd_271);
if (GtN(xs_426, 850D)) {
return default;
}
s_284.S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_10, V.Undef, xs_426)), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_425)))), ") scale(", NumStr(H378(k_427)), ")\"><g>", ToStr(Call(AT_25, V.Undef, ((V)("translate")), ((V)("0 0;-26 6")), ((V)(dur_428)), ((V)(((-ToNum(i_423)) * 0.9))))), ToStr(Call(P_24, V.Undef, ((V)("M-10 0Q-4 -5 2 -1Q6 1 10 -1")), ((V)("none")), ((V)("#ffffff")), ((V)(1.6)))), ToStr(Call(AN_26, V.Undef, ((V)("opacity")), ((V)("0;0.9;0")), ((V)(dur_428)), ((V)(((-ToNum(i_423)) * 0.9))))), "</g></g>"));
return default;
}, 1, "", true));
if (!(Truthy(rainy_265))) {
V Rg_429 = default;
Rg_429 = Call(rng_19, V.Undef, ((V)(JsStrBuf.Begin().S("glint").V(sea_260).End())));
Call(rep_20, V.Undef, ((V)((Truthy(sunny_267) ? 18D : 8D))), Fn((V _arrowThis437, int _argc430, V i_436, V _a433, V _a434, V _a435, V[] _rest431) => {
double y_438 = 0;
V x_439 = default;
double dd_440 = 0;
y_438 = (70D + (ToNum(Call(Rg_429, V.Undef)) * 310D));
x_439 = Add(Add(Call(shore_37, V.Undef, ((V)(y_438))), ((V)(30D))), ((V)((ToNum(Call(Rg_429, V.Undef)) * 380D))));
if (GtN(x_439, 850D)) {
return default;
}
dd_440 = (1.8 + (ToNum(Call(Rg_429, V.Undef)) * 2D));
s_284.S(string.Concat("<path d=\"M0 -3L0.6 -0.6L3 0L0.6 0.6L0 3L-0.6 0.6L-3 0L-0.6 -0.6Z\" fill=\"#ffffff\" transform=\"translate(", ToStr(Call(f1_10, V.Undef, x_439)), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_438)))), ") scale(", NumStr(H378(ToNum(Add(((V)(0.8)), Call(Rg_429, V.Undef))))), ")\" opacity=\"0\">", ToStr(Call(AN_26, V.Undef, ((V)("opacity")), ((V)("0;0;1;0")), ((V)(dd_440)), ((V)(((-ToNum(Call(Rg_429, V.Undef))) * dd_440))))), "</path>"));
return default;
}, 1, "", true));
}
if (Truthy(nt_261)) {
s_284.V(InvokeC(Call(rep_20, V.Undef, ((V)(14D)), Fn((V _arrowThis448, int _argc441, V i_447, V _a444, V _a445, V _a446, V[] _rest442) => {
double y_449 = 0;
double x_450 = 0;
double w_451 = 0;
y_449 = (70D + (ToNum(i_447) * 24D));
x_450 = ((600D + (FdLibm.Sin((ToNum(i_447) * 1.7)) * 10D)) + ((y_449 - 60D) * 0.3));
w_451 = (6D + ((ToNum(i_447) % 3D) * 4D));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_10, V.Undef, ((V)((x_450 - w_451))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_449)))), "H", ToStr(Call(f1_10, V.Undef, ((V)((x_450 + w_451))))), "\" stroke=\"#fff6c8\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\">", ToStr(Call(AN_26, V.Undef, ((V)("opacity")), ((V)("0.15;0.6;0.15")), ((V)((1.4 + ((ToNum(i_447) % 4D) * 0.3)))), ((V)(((-ToNum(i_447)) * 0.2))))), "</path>")));
return default;
}, 1, "", true)), "join", ref _mc335[28], ((V)(""))));
}
s_284.S(string.Concat("<g transform=\"translate(772 150)\"><g>", ToStr(Call(AT_25, V.Undef, ((V)("translate")), ((V)("0 0;0 -2.5;0 0")), ((V)((2.6 * spd_271))), ((V)(0D)), Call(SPL_27, V.Undef, ((V)(2D))))), ToStr(Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(9D)), ((V)(3D))), ((V)("none")), ((V)("#ffffff")), ((V)(1.2)), ((V)(" opacity=\"0.6\"")))), ToStr(Call(P_24, V.Undef, ((V)("M-6 4L-4 -10H4L6 4Z")), Call(NM_269, V.Undef, ((V)("#e2554a")), ((V)(0.5))), Call(NM_269, V.Undef, ((V)("#7a2a20")), ((V)(0.5))), ((V)(1D)))), ToStr(Call(P_24, V.Undef, ((V)("M-5 -3H5")), ((V)("none")), Call(NM_269, V.Undef, ((V)("#ffffff")), ((V)(0.5))), ((V)(2.4)))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)((-12D))), ((V)(2.4))), (Truthy(nt_261) ? ((V)("#ffd66b")) : Call(NM_269, V.Undef, ((V)("#ffe9a0")), ((V)(0.4)))))), "</g></g>"));
if (Truthy(nt_261)) {
s_284.S(string.Concat("<circle cx=\"772\" cy=\"138\" r=\"9\" fill=\"url(#bzGlow)\">", ToStr(Call(AN_26, V.Undef, ((V)("opacity")), ((V)("1;0.2;1")), ((V)(2D)))), "</circle>"));
}
s_284.S(string.Concat("</g>", ""));
s_284.V(Call(P_24, V.Undef, sandPoly_282, ((V)("url(#bzSand)"))));
s_284.S(string.Concat("<g clip-path=\"url(#bzSandC)\">", "")).V(Call(P_24, V.Undef, Call(shoreOff_280, V.Undef, ((V)((-12D)))), ((V)("none")), wetC_277, ((V)(30D)), ((V)(string.Concat(" opacity=\"", NumStr((Truthy(rainy_265) ? 0.7 : 0.5)), "\" filter=\"url(#bzB3)\"")))));
Rt_289 = Call(rng_19, V.Undef, ((V)(JsStrBuf.Begin().S("sand").N(st_262).End())));
Call(rep_20, V.Undef, ((V)(44D)), Fn((V _arrowThis459, int _argc452, V i_458, V _a455, V _a456, V _a457, V[] _rest453) => {
MC[] _mc463 = _mc;
double y_460 = 0;
V x_461 = default;
double k_462 = 0;
y_460 = (112D + (ToNum(Call(Rt_289, V.Undef)) * 280D));
x_461 = Add(InvokeC(X_8, "edge", ref _mc463[29], ((V)(y_460))), ((V)((ToNum(Call(Rt_289, V.Undef)) * (ToNum(Call(shore_37, V.Undef, ((V)(y_460)))) - ToNum(InvokeC(X_8, "edge", ref _mc463[30], ((V)(y_460)))))))));
k_462 = H168(y_460);
s_284.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_461) - (7D * k_462)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_460)))), "q", ToStr(Call(f1_10, V.Undef, ((V)((7D * k_462))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(((-3D) * k_462))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((14D * k_462))))), " 0"))), ((V)("none")), (NumTruthy((ToNum(i_458) % 2D)) ? sandL_276 : sandD_275), ((V)(1.1)), ((V)(" opacity=\"0.6\""))));
return default;
}, 1, "", true));
if ((st_262 == 1D)) {
Call(rep_20, V.Undef, ((V)(36D)), Fn((V _arrowThis471, int _argc464, V i_470, V _a467, V _a468, V _a469, V[] _rest465) => {
MC[] _mc475 = _mc;
double y_472 = 0;
V x_473 = default;
double k_474 = 0;
y_472 = (112D + (ToNum(Call(Rt_289, V.Undef)) * 280D));
x_473 = Add(Add(InvokeC(X_8, "edge", ref _mc475[31], ((V)(y_472))), ((V)(20D))), ((V)((ToNum(Call(Rt_289, V.Undef)) * ((ToNum(Call(shore_37, V.Undef, ((V)(y_472)))) - ToNum(InvokeC(X_8, "edge", ref _mc475[32], ((V)(y_472))))) - 30D)))));
k_474 = H168(y_472);
s_284.V(Call(P_24, V.Undef, Call(ell_29, V.Undef, x_473, ((V)(y_472)), ((V)((2.4 * k_474))), ((V)((1.5 * k_474)))), Call(NM_269, V.Undef, GetIdx(Arr(((V)("#9a948a")), ((V)("#b4ada0")), ((V)("#7f786e"))), (ToNum(i_470) % 3D)), ((V)(0.5))), Call(NM_269, V.Undef, ((V)("#5e584e")), ((V)(0.5))), ((V)(0.5))));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(230D)), ((V)(300D))), Arr(((V)(420D)), ((V)(208D))), Arr(((V)(150D)), ((V)(250D)))), "forEach", ref _mc335[33], Fn((V _arrowThis488, int _argc476, V _a478, V i_482, V _a480, V _a481, V[] _rest477) => {
V x_485 = default;
V y_487 = default;
{ V _t483 = ListOf(_a478);
{ V _t484 = GetIdx(_t483, 0D);
x_485 = _t484; }
{ V _t486 = GetIdx(_t483, 1D);
y_487 = _t486; }
}
return ((V)(s_284.V(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", NumStr((ToNum(x_485) - 12D)), " ", ToStr(y_487), "q4 -6 8 -1t8 -2t8 1"))), ((V)("none")), Call(NM_269, V.Undef, ((V)("#3f6a3a")), ((V)(0.5))), ((V)(2.4))), Call(P_24, V.Undef, ((V)(string.Concat("M", NumStr((ToNum(x_485) - 8D)), " ", ToStr(Add(y_487, ((V)(2D)))), "q5 -4 10 0"))), ((V)("none")), Call(NM_269, V.Undef, ((V)("#5a8a44")), ((V)(0.5))), ((V)(1.6))))).Str));
}, 2, "", true));
s_284.S(string.Concat("<g transform=\"translate(330 330) rotate(-24)\">", ToStr(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((-7D))), ((V)((-4D))), ((V)(14D)), ((V)(8D)), ((V)(2D))), Call(NM_269, V.Undef, ((V)("#d84a3a")), ((V)(0.5))), Call(NM_269, V.Undef, ((V)("#7a2a20")), ((V)(0.5))), ((V)(1D)))), ToStr(Call(P_24, V.Undef, ((V)("M-7 -1.4H7")), ((V)("none")), Call(NM_269, V.Undef, ((V)("#ffffff")), ((V)(0.5))), ((V)(1.4)))), ToStr(Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)(7D)), ((V)(0D)), ((V)(1.2)), ((V)(4D))), Call(NM_269, V.Undef, ((V)("#c9cdd2")), ((V)(0.5))))), "</g>"));
} else {
if ((st_262 == 2D)) {
{
double r_489 = 0;
r_489 = 0D;
while (true) {
if (!((r_489 < 9D))) break;
double y0_491 = 0;
JsStrBuf dd_492 = null;
y0_491 = (150D + (r_489 * 24D));
dd_492 = JsStrBuf.Local("");
{
V x_493 = default;
x_493 = Add(InvokeC(X_8, "edge", ref _mc335[34], ((V)(y0_491))), ((V)(40D)));
while (true) {
if (!(LtN(x_493, (ToNum(Call(shore_37, V.Undef, ((V)(y0_491)))) - 30D)))) break;
dd_492.S((((dd_492.Str).Length != 0) ? "L" : "M")).V(Call(f1_10, V.Undef, x_493)).S(" ").V(Call(f1_10, V.Undef, ((V)((y0_491 + (FdLibm.Sin(((ToNum(x_493) * 0.04) + r_489)) * 2.2))))));
x_493 = Add(x_493, ((V)(12D)));
}
}
if (((dd_492.Str).Length != 0)) {
s_284.V(Call(P_24, V.Undef, ((V)(dd_492.Str)), ((V)("none")), sandD_275, ((V)(1.4)), ((V)(" opacity=\"0.5\""))));
}
r_489++;
}
}
} else {
if ((st_262 == 3D)) {
Call(rep_20, V.Undef, ((V)(70D)), Fn((V _arrowThis502, int _argc495, V i_501, V _a498, V _a499, V _a500, V[] _rest496) => {
MC[] _mc505 = _mc;
double y_503 = 0;
V x_504 = default;
y_503 = (112D + (ToNum(Call(Rt_289, V.Undef)) * 280D));
x_504 = Add(InvokeC(X_8, "edge", ref _mc505[35], ((V)(y_503))), ((V)((ToNum(Call(Rt_289, V.Undef)) * (ToNum(Call(shore_37, V.Undef, ((V)(y_503)))) - ToNum(InvokeC(X_8, "edge", ref _mc505[36], ((V)(y_503)))))))));
s_284.V(Call(P_24, V.Undef, Call(circ_28, V.Undef, x_504, ((V)(y_503)), ((V)((0.8 + (ToNum(Call(Rt_289, V.Undef)) * 0.8))))), GetIdx(Arr(((V)("#ffffff")), ((V)("#ffd8cc")), ((V)("#fff4d8"))), (ToNum(i_501) % 3D)), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.9\""))));
return default;
}, 1, "", true));
} else {
if ((st_262 == 4D)) {
Call(rep_20, V.Undef, ((V)(34D)), Fn((V _arrowThis513, int _argc506, V i_512, V _a509, V _a510, V _a511, V[] _rest507) => {
MC[] _mc517 = _mc;
double y_514 = 0;
V x_515 = default;
double k_516 = 0;
y_514 = (112D + (ToNum(Call(Rt_289, V.Undef)) * 280D));
x_515 = Add(InvokeC(X_8, "edge", ref _mc517[37], ((V)(y_514))), ((V)((ToNum(Call(Rt_289, V.Undef)) * (ToNum(Call(shore_37, V.Undef, ((V)(y_514)))) - ToNum(InvokeC(X_8, "edge", ref _mc517[38], ((V)(y_514)))))))));
k_516 = H168(y_514);
s_284.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, x_515)), " ", ToStr(Call(f1_10, V.Undef, ((V)((y_514 - (2D * k_516)))))), "l", ToStr(Call(f1_10, V.Undef, ((V)((2.6 * k_516))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((1.2 * k_516))))), "l", ToStr(Call(f1_10, V.Undef, ((V)(((-0.8) * k_516))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((2.2 * k_516))))), "l", ToStr(Call(f1_10, V.Undef, ((V)(((-2.6) * k_516))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(((-0.6) * k_516))))), "Z"))), Call(NM_269, V.Undef, GetIdx(Arr(((V)("#7fe0d0")), ((V)("#a6e8f6")), ((V)("#c4f0b0")), ((V)("#ff9db0"))), (ToNum(i_512) % 4D)), ((V)(0.5))), ((V)("#ffffff")), ((V)(0.5)), ((V)(" opacity=\"0.9\""))));
return default;
}, 1, "", true));
} else {
Call(rep_20, V.Undef, ((V)(46D)), Fn((V _arrowThis525, int _argc518, V i_524, V _a521, V _a522, V _a523, V[] _rest519) => {
MC[] _mc529 = _mc;
double y_526 = 0;
V x_527 = default;
double dd_528 = 0;
y_526 = (112D + (ToNum(Call(Rt_289, V.Undef)) * 280D));
x_527 = Add(InvokeC(X_8, "edge", ref _mc529[39], ((V)(y_526))), ((V)((ToNum(Call(Rt_289, V.Undef)) * (ToNum(Call(shore_37, V.Undef, ((V)(y_526)))) - ToNum(InvokeC(X_8, "edge", ref _mc529[40], ((V)(y_526)))))))));
dd_528 = (1.4 + (ToNum(Call(Rt_289, V.Undef)) * 2D));
s_284.S(string.Concat("<path d=\"M0 -2.6L0.5 -0.5L2.6 0L0.5 0.5L0 2.6L-0.5 0.5L-2.6 0L-0.5 -0.5Z\" fill=\"", ToStr(GetIdx(Arr(((V)("#fff6c8")), ((V)("#ffffff")), ((V)("#ffe08a")), ((V)("#d8f6ff"))), (ToNum(i_524) % 4D))), "\" transform=\"translate(", ToStr(Call(f1_10, V.Undef, x_527)), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_526)))), ")\" opacity=\"0\">", ToStr(Call(AN_26, V.Undef, ((V)("opacity")), ((V)("0;1;0;0")), ((V)(dd_528)), ((V)(((-ToNum(Call(Rt_289, V.Undef))) * dd_528))))), "</path>"));
return default;
}, 1, "", true));
}
}
}
}
if (Truthy(rainy_265)) {
Call(rep_20, V.Undef, ((V)(6D)), Fn((V _arrowThis537, int _argc530, V i_536, V _a533, V _a534, V _a535, V[] _rest531) => {
MC[] _mc541 = _mc;
double y_538 = 0;
V x_539 = default;
double k_540 = 0;
y_538 = (170D + (ToNum(i_536) * 30D));
x_539 = Add(Add(InvokeC(X_8, "edge", ref _mc541[41], ((V)(y_538))), ((V)(70D))), ((V)(((ToNum(i_536) * 131D) % Max(40D, ((ToNum(Call(shore_37, V.Undef, ((V)(y_538)))) - ToNum(InvokeC(X_8, "edge", ref _mc541[42], ((V)(y_538))))) - 150D))))));
k_540 = H168(y_538);
s_284.V(Add(Add(Call(P_24, V.Undef, Call(ell_29, V.Undef, x_539, ((V)(y_538)), ((V)((26D * k_540))), ((V)((7D * k_540)))), Call(NM_269, V.Undef, ((V)("#8fb0bc")), ((V)(0.5))), Call(NM_269, V.Undef, ((V)("#6a8a96")), ((V)(0.5))), ((V)(1D)), ((V)(" opacity=\"0.85\""))), Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)((ToNum(x_539) - (6D * k_540)))), ((V)((y_538 - (2D * k_540)))), ((V)((10D * k_540))), ((V)((2D * k_540)))), ((V)("#ffffff")), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.4\"")))), InvokeC(Call(rep_20, V.Undef, ((V)(2D)), Fn((V _arrowThis549, int _argc542, V j_548, V _a545, V _a546, V _a547, V[] _rest543) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_10, V.Undef, Add(x_539, ((V)(((Truthy(j_548) ? 8D : (-6D)) * k_540)))))), "\" cy=\"", ToStr(Call(f1_10, V.Undef, ((V)(y_538)))), "\" rx=\"1\" ry=\"0.4\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.8\"><animate attributeName=\"rx\" values=\"1;", ToStr(Call(f1_10, V.Undef, ((V)((9D * k_540))))), "\" dur=\"1.2s\" begin=\"", NumStr(H378((((-ToNum(j_548)) * 0.6) - (ToNum(i_536) * 0.2)))), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"ry\" values=\"0.4;", ToStr(Call(f1_10, V.Undef, ((V)((3D * k_540))))), "\" dur=\"1.2s\" begin=\"", NumStr(H378((((-ToNum(j_548)) * 0.6) - (ToNum(i_536) * 0.2)))), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.9;0\" dur=\"1.2s\" begin=\"", NumStr(H378((((-ToNum(j_548)) * 0.6) - (ToNum(i_536) * 0.2)))), "s\" repeatCount=\"indefinite\"/></ellipse>")));
}, 1, "", true)), "join", ref _mc541[43], ((V)("")))));
return default;
}, 1, "", true));
}
if (Truthy(snowy_266)) {
V Rn_550 = default;
Rn_550 = Call(rng_19, V.Undef, ((V)("snowp")));
Call(rep_20, V.Undef, ((V)(16D)), Fn((V _arrowThis558, int _argc551, V i_557, V _a554, V _a555, V _a556, V[] _rest552) => {
MC[] _mc562 = _mc;
double y_559 = 0;
V x_560 = default;
double k_561 = 0;
y_559 = (130D + (ToNum(Call(Rn_550, V.Undef)) * 260D));
x_560 = Add(InvokeC(X_8, "edge", ref _mc562[44], ((V)(y_559))), ((V)((ToNum(Call(Rn_550, V.Undef)) * (ToNum(Call(shore_37, V.Undef, ((V)(y_559)))) - ToNum(InvokeC(X_8, "edge", ref _mc562[45], ((V)(y_559)))))))));
k_561 = H168(y_559);
s_284.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_560) - (22D * k_561)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_559)))), "C", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_560) - (18D * k_561)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((y_559 - (8D * k_561)))))), " ", ToStr(Call(f1_10, V.Undef, Add(x_560, ((V)((14D * k_561)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((y_559 - (9D * k_561)))))), " ", ToStr(Call(f1_10, V.Undef, Add(x_560, ((V)((24D * k_561)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_559)))), "C", ToStr(Call(f1_10, V.Undef, Add(x_560, ((V)((10D * k_561)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((y_559 + (6D * k_561)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_560) - (12D * k_561)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((y_559 + (5D * k_561)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_560) - (22D * k_561)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_559)))), "Z"))), Call(NM_269, V.Undef, ((V)("#ffffff")), ((V)(0.45))), Call(NM_269, V.Undef, ((V)("#cfdde6")), ((V)(0.5))), ((V)(0.8)), ((V)(" opacity=\"0.92\""))));
return default;
}, 1, "", true));
}
s_284.S(string.Concat("</g>", ""));
if (Truthy(snowy_266)) {
V IC_563 = default;
IC_563 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(SH_278, "filter", ref _mc335[46], Fn((V _arrowThis579, int _argc572, V q_578, V _a575, V _a576, V _a577, V[] _rest573) => {
return (GeN(GetI(q_578, 1), 90D) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc335[47], Fn((V _arrowThis571, int _argc564, V q_570, V _a567, V _a568, V _a569, V[] _rest565) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_10, V.Undef, ((V)((ToNum(GetI(q_570, 0)) - 4D))))).S(" ").V(Call(f1_10, V.Undef, GetI(q_570, 1))).End()));
}, 1, "", true)), "join", ref _mc335[48], ((V)("L")))).S("L").V(InvokeC(InvokeC(InvokeC(InvokeC(SH_278, "filter", ref _mc335[49], Fn((V _arrowThis595, int _argc588, V q_594, V _a591, V _a592, V _a593, V[] _rest589) => {
return (GeN(GetI(q_594, 1), 90D) ? V.True : V.False);
}, 1, "", true)), "reverse", ref _mc335[50]), "map", ref _mc335[51], Fn((V _arrowThis587, int _argc580, V q_586, V _a583, V _a584, V _a585, V[] _rest581) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_10, V.Undef, Add(Add(GetI(q_586, 0), ((V)((icew_270 * H168(ToNum(GetI(q_586, 1))))))), ((V)((FdLibm.Sin((ToNum(GetI(q_586, 1)) * 0.08)) * 6D)))))).S(" ").V(Call(f1_10, V.Undef, GetI(q_586, 1))).End()));
}, 1, "", true)), "join", ref _mc335[52], ((V)("L")))).S("Z").End()));
s_284.V(Add(Add(Call(P_24, V.Undef, IC_563, Call(NM_269, V.Undef, ((V)("#e6f6fb")), ((V)(0.5))), Call(NM_269, V.Undef, ((V)("#a8d8ea")), ((V)(0.5))), ((V)(2D)), ((V)(" opacity=\"0.95\""))), InvokeC(Call(rep_20, V.Undef, ((V)(9D)), Fn((V _arrowThis603, int _argc596, V i_602, V _a599, V _a600, V _a601, V[] _rest597) => {
double y_604 = 0;
V x_605 = default;
y_604 = (120D + (ToNum(i_602) * 30D));
x_605 = Add(Add(Call(shore_37, V.Undef, ((V)(y_604))), ((V)(12D))), ((V)(((ToNum(i_602) % 3D) * 12D))));
return Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, x_605)), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_604)))), "l9 4l-3 8l10 5"))), ((V)("none")), Call(NM_269, V.Undef, ((V)("#a8cfe0")), ((V)(0.5))), ((V)(1D)));
return default;
}, 1, "", true)), "join", ref _mc335[53], ((V)("")))), Call(P_24, V.Undef, Call(shoreOff_280, V.Undef, ((V)(icew_270))), ((V)("none")), ((V)("#ffffff")), ((V)(2D)), ((V)(" opacity=\"0.8\"")))));
}
fo_290 = (Truthy(snowy_266) ? icew_270 : 0D);
fd_291 = (4.2 * spd_271);
InvokeC(Arr(Arr(((V)(2D)), ((V)(0D)), ((V)(3.6)), ((V)(0.95))), Arr(((V)(16D)), ((V)(((-fd_291) / 2D))), ((V)(2.2)), ((V)(0.6)))), "forEach", ref _mc335[54], Fn((V _arrowThis621, int _argc606, V _a608, V _a609, V _a610, V _a611, V[] _rest607) => {
V dx_614 = default;
V b_616 = default;
V w_618 = default;
V op_620 = default;
{ V _t612 = ListOf(_a608);
{ V _t613 = GetIdx(_t612, 0D);
dx_614 = _t613; }
{ V _t615 = GetIdx(_t612, 1D);
b_616 = _t615; }
{ V _t617 = GetIdx(_t612, 2D);
w_618 = _t617; }
{ V _t619 = GetIdx(_t612, 3D);
op_620 = _t619; }
}
return ((V)(s_284.S(string.Concat("<g>", ToStr(Call(AT_25, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;", ToStr(Call(f1_10, V.Undef, ((V)(((-8D) * (Truthy(rainy_265) ? 1.6 : 1D)))))), " 1;0 0"))), ((V)(fd_291)), b_616, Call(SPL_27, V.Undef, ((V)(2D))))), "<path d=\"", ToStr(Call(shoreOff_280, V.Undef, Add(((V)(fo_290)), dx_614))), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"", ToStr(w_618), "\" stroke-linecap=\"round\" stroke-dasharray=\"", (Truthy(rainy_265) ? "18 6" : "26 10"), "\" opacity=\"", ToStr(op_620), "\">", ToStr(Call(AN_26, V.Undef, ((V)("opacity")), ((V)(string.Concat(ToStr(op_620), ";", NumStr(H378((ToNum(op_620) * 0.4))), ";", ToStr(op_620)))), ((V)(fd_291)), b_616)), "</path></g>")).Str));
}, 1, "", true));
if ((lt_264 == 5D)) {
s_284.S(string.Concat("<g>", ToStr(Call(AT_25, V.Undef, ((V)("translate")), ((V)("0 0;-8 1;0 0")), ((V)(fd_291)), ((V)(0D)), Call(SPL_27, V.Undef, ((V)(2D))))), "<path d=\"", ToStr(Call(shoreOff_280, V.Undef, ((V)((fo_290 + 4D))))), "\" fill=\"none\" stroke=\"#7af6ff\" stroke-width=\"", NumStr((Truthy(nt_261) ? 6D : 3D)), "\" stroke-linecap=\"round\" stroke-dasharray=\"3 9\" opacity=\"", NumStr((Truthy(nt_261) ? 0.95 : 0.5)), "\">", ToStr(Call(AN_26, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-24")), ((V)(3D)))), "</path><path d=\"", ToStr(Call(shoreOff_280, V.Undef, ((V)((fo_290 + 4D))))), "\" fill=\"none\" stroke=\"#4fe0f0\" stroke-width=\"", NumStr((Truthy(nt_261) ? 18D : 8D)), "\" opacity=\"", NumStr((Truthy(nt_261) ? 0.35 : 0.15)), "\" filter=\"url(#bzB3)\"/></g>"));
}
s_284.V(Call(P_24, V.Undef, ((V)("M-20 60C40 30 110 22 170 34C230 46 290 20 360 30C400 36 430 46 452 60L-20 60Z")), ((V)("url(#bzDune2)"))));
palm_292 = Fn((V _arrowThis633, int _argc622, V x_628, V y_629, V k_630, V lean_631, V[] _rest623) => {
MC[] _mc661 = _mc;
V tx_634 = default;
double ty_635 = 0;
JsStrBuf fr_636 = null;
V ph_632 = default;
ph_632 = (_argc622 > 4 ? _rest623[0] : V.Undef);
tx_634 = Add(x_628, ((V)(((ToNum(lean_631) * 40D) * ToNum(k_630)))));
ty_635 = (ToNum(y_629) - (90D * ToNum(k_630)));
fr_636 = new JsStrBuf("");
Call(rep_20, V.Undef, ((V)(7D)), Fn((V _arrowThis644, int _argc637, V i_643, V _a640, V _a641, V _a642, V[] _rest638) => {
double a_645 = 0;
double L_646 = 0;
V ex_647 = default;
double ey_648 = 0;
V mx_649 = default;
double my_650 = 0;
a_645 = ((((-PI_14) * 0.95) + ((ToNum(i_643) * PI_14) * 0.32)) + ((ToNum(i_643) % 2D) * 0.1));
L_646 = ((36D + ((ToNum(i_643) % 3D) * 6D)) * ToNum(k_630));
ex_647 = Add(tx_634, ((V)((FdLibm.Cos(a_645) * L_646))));
ey_648 = ((ty_635 + ((FdLibm.Sin(a_645) * L_646) * 0.62)) + (L_646 * 0.28));
mx_649 = Add(tx_634, ((V)(((FdLibm.Cos(a_645) * L_646) * 0.5))));
my_650 = ((ty_635 + ((FdLibm.Sin(a_645) * L_646) * 0.5)) - (8D * ToNum(k_630)));
fr_636.V(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, tx_634)), " ", ToStr(Call(f1_10, V.Undef, ((V)(ty_635)))), "Q", ToStr(Call(f1_10, V.Undef, mx_649)), " ", ToStr(Call(f1_10, V.Undef, ((V)(my_650)))), " ", ToStr(Call(f1_10, V.Undef, ex_647)), " ", ToStr(Call(f1_10, V.Undef, ((V)(ey_648)))), "Q", ToStr(Call(f1_10, V.Undef, Add(mx_649, ((V)((4D * ToNum(k_630))))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((my_650 + (6D * ToNum(k_630))))))), " ", ToStr(Call(f1_10, V.Undef, tx_634)), " ", ToStr(Call(f1_10, V.Undef, ((V)((ty_635 + (2D * ToNum(k_630))))))), "Z"))), Call(NM_269, V.Undef, ((V)((NumTruthy((ToNum(i_643) % 2D)) ? "#3f9a42" : "#4fb04a"))), ((V)(0.55))), Call(NM_269, V.Undef, ((V)("#22602a")), ((V)(0.55))), ((V)(1.1))), (Truthy(snowy_266) ? Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, tx_634)), " ", ToStr(Call(f1_10, V.Undef, ((V)(ty_635)))), "Q", ToStr(Call(f1_10, V.Undef, mx_649)), " ", ToStr(Call(f1_10, V.Undef, ((V)(my_650)))), " ", ToStr(Call(f1_10, V.Undef, ex_647)), " ", ToStr(Call(f1_10, V.Undef, ((V)(ey_648))))))), ((V)("none")), ((V)("#ffffff")), ((V)((2.2 * ToNum(k_630)))), ((V)(" opacity=\"0.85\""))) : ((V)("")))));
return default;
}, 1, "", true));
return ((V)(string.Concat("<g>", ToStr(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_628) - (5D * ToNum(k_630))))))), " ", ToStr(Call(f1_10, V.Undef, y_629)), "Q", ToStr(Call(f1_10, V.Undef, Add(x_628, ((V)(((ToNum(lean_631) * 10D) * ToNum(k_630))))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_629) - (50D * ToNum(k_630))))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(tx_634) - (2D * ToNum(k_630))))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(ty_635)))), "L", ToStr(Call(f1_10, V.Undef, Add(tx_634, ((V)((3D * ToNum(k_630))))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(ty_635)))), "Q", ToStr(Call(f1_10, V.Undef, Add(Add(x_628, ((V)(((ToNum(lean_631) * 14D) * ToNum(k_630))))), ((V)((6D * ToNum(k_630))))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_629) - (50D * ToNum(k_630))))))), " ", ToStr(Call(f1_10, V.Undef, Add(x_628, ((V)((5D * ToNum(k_630))))))), " ", ToStr(Call(f1_10, V.Undef, y_629)), "Z"))), Call(NM_269, V.Undef, ((V)("#b07a44")), ((V)(0.55))), Call(NM_269, V.Undef, ((V)("#5e3c1c")), ((V)(0.55))), ((V)(1.2)))), ToStr(InvokeC(Call(rep_20, V.Undef, ((V)(6D)), Fn((V _arrowThis658, int _argc651, V i_657, V _a654, V _a655, V _a656, V[] _rest652) => {
double t_659 = 0;
V cx_660 = default;
t_659 = (ToNum(Add(i_657, ((V)(1D)))) / 7D);
cx_660 = Add(Add(x_628, ((V)(((((ToNum(tx_634) - ToNum(x_628)) * t_659) * t_659) * 0.9)))), ((V)((((ToNum(lean_631) * 4D) * ToNum(k_630)) * t_659))));
return Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(cx_660) - (4.5 * ToNum(k_630))))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_629) - ((ToNum(y_629) - ty_635) * t_659)))))), "h", ToStr(Call(f1_10, V.Undef, ((V)((9D * ToNum(k_630))))))))), ((V)("none")), Call(NM_269, V.Undef, ((V)("#7a4e24")), ((V)(0.55))), ((V)(1D)));
return default;
}, 1, "", true)), "join", ref _mc661[55], ((V)("")))), "<g>", ToStr(Call(AT_25, V.Undef, ((V)("rotate")), ((V)(string.Concat("-2.5 ", ToStr(Call(f1_10, V.Undef, tx_634)), " ", ToStr(Call(f1_10, V.Undef, ((V)(ty_635)))), ";2.5 ", ToStr(Call(f1_10, V.Undef, tx_634)), " ", ToStr(Call(f1_10, V.Undef, ((V)(ty_635)))), ";-2.5 ", ToStr(Call(f1_10, V.Undef, tx_634)), " ", ToStr(Call(f1_10, V.Undef, ((V)(ty_635))))))), ((V)((5D * (Truthy(rainy_265) ? 0.5 : 1D)))), ph_632, Call(SPL_27, V.Undef, ((V)(2D))))), fr_636.Str, ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)((ToNum(tx_634) - (3D * ToNum(k_630))))), ((V)((ty_635 + (4D * ToNum(k_630))))), ((V)((3.4 * ToNum(k_630))))), Call(NM_269, V.Undef, ((V)("#7a4e24")), ((V)(0.5))))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, Add(tx_634, ((V)((3D * ToNum(k_630))))), ((V)((ty_635 + (5D * ToNum(k_630))))), ((V)((3.4 * ToNum(k_630))))), Call(NM_269, V.Undef, ((V)("#8a5a2c")), ((V)(0.5))))), "</g></g>")));
return default;
}, 5, "", true);
s_284.V(Add(Add(Call(palm_292, V.Undef, ((V)(70D)), ((V)(50D)), ((V)(0.62)), ((V)(0.5)), ((V)(0D))), Call(palm_292, V.Undef, ((V)(196D)), ((V)(40D)), ((V)(0.5)), ((V)((-0.4))), ((V)((-1.4))))), Call(palm_292, V.Undef, ((V)(318D)), ((V)(44D)), ((V)(0.56)), ((V)(0.6)), ((V)((-2.6))))));
DF_293 = ((V)("M-20 272L0 262Q44 180 96 94Q250 80 480 86Q520 80 540 64L540 54C490 42 400 40 330 46C270 54 230 30 170 40C110 50 70 30 30 46C10 54 -6 70 -20 84Z"));
s_284.V(Call(P_24, V.Undef, DF_293, ((V)("url(#bzDune)")), Call(NM_269, V.Undef, Call(shade_12, V.Undef, sand_274, ((V)(0.72))), ((V)(0.3))), ((V)(1.6))));
s_284.V(Call(P_24, V.Undef, ((V)("M-10 250Q38 172 90 100Q240 86 470 92")), ((V)("none")), Call(NM_269, V.Undef, Call(shade_12, V.Undef, sand_274, ((V)(0.8))), ((V)(0.3))), ((V)(10D)), ((V)(" opacity=\"0.35\" filter=\"url(#bzB3)\""))));
if (Truthy(snowy_266)) {
s_284.V(Call(P_24, V.Undef, ((V)("M-20 84C-6 70 10 54 30 46C70 30 110 50 170 40C230 30 270 54 330 46C380 40 430 44 470 54L466 62C420 54 380 50 330 56C270 64 230 40 170 50C110 60 70 40 34 56C14 64 0 80 -20 96Z")), Call(NM_269, V.Undef, ((V)("#ffffff")), ((V)(0.45))), Call(NM_269, V.Undef, ((V)("#cfdde6")), ((V)(0.5))), ((V)(1D))));
}
g_294 = Call(gate_50, V.Undef, ((V)("L")), (GetC(o_259, "gateLock", ref _ic313[32]) is var _t662 && Truthy(_t662) ? _t662 : ((V)(0D))), ((V)("BACKYARD")));
s_284.V(Add(Add(Call(P_24, V.Undef, ((V)("M18 236Q60 230 110 226L140 214Q80 210 44 196Z")), Call(mix_11, V.Undef, sand_274, ((V)("#ffffff")), ((V)(0.18))), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.8\""))), Call(polySvg_51, V.Undef, GetC(g_294, "polys", ref _ic313[33]))), InvokeC(InvokeC(GetC(g_294, "texts", ref _ic313[34]), "map", ref _mc335[56], textSvg_52), "join", ref _mc335[57], ((V)("")))));
PR_295 = GetIdx(PIERS_57, (pt_263 - 1D));
X0_296 = GetC(PIER_38, "x0", ref _ic313[35]);
Y0_297 = GetC(PIER_38, "y0", ref _ic313[36]);
Y1_298 = GetC(PIER_38, "y1", ref _ic313[37]);
XE_299 = GetC(PIER_38, "xe", ref _ic313[38]);
Q0_300 = GetC(PIER_38, "py0", ref _ic313[39]);
Q1_301 = GetC(PIER_38, "py1", ref _ic313[40]);
XP_302 = GetC(PIER_38, "xp1", ref _ic313[41]);
FC_303 = GetC(PIER_38, "face", ref _ic313[42]);
pa_304 = Call(NM_269, V.Undef, GetC(PR_295, "a", ref _ic313[43]), ((V)(0.5)));
pb_305 = Call(NM_269, V.Undef, GetC(PR_295, "b", ref _ic313[44]), ((V)(0.5)));
pe_306 = Call(NM_269, V.Undef, GetC(PR_295, "e", ref _ic313[45]), ((V)(0.5)));
pf_307 = Call(NM_269, V.Undef, GetC(PR_295, "face", ref _ic313[46]), ((V)(0.5)));
pp_308 = Call(NM_269, V.Undef, GetC(PR_295, "post", ref _ic313[47]), ((V)(0.5)));
s_284.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Add(X0_296, ((V)(30D)))), " ", ToStr(Add(Y1_298, FC_303)), "H", ToStr(XE_299), "V", ToStr(Add(Q1_301, FC_303)), "H", ToStr(Add(XP_302, ((V)(6D)))), "L", ToStr(Add(XP_302, ((V)(10D)))), " ", ToStr(Add(Add(Q1_301, FC_303), ((V)(12D)))), "H", ToStr(Add(X0_296, ((V)(40D)))), "Z"))), ((V)("#06324a")), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.22\" filter=\"url(#bzB3)\""))));
Call(rep_20, V.Undef, ((V)((System.Math.Floor((((ToNum(XP_302) - ToNum(X0_296)) - 40D) / 44D)) + 1D))), Fn((V _arrowThis670, int _argc663, V i_669, V _a666, V _a667, V _a668, V[] _rest664) => {
V x_671 = default;
V yb_672 = default;
double crook_673 = 0;
x_671 = Add(Add(X0_296, ((V)(44D))), ((V)((ToNum(i_669) * 44D))));
yb_672 = (Gt(x_671, XE_299) ? Q1_301 : Y1_298);
if (Gt(x_671, XP_302)) {
return default;
}
crook_673 = ((pt_263 == 1D) ? (NumTruthy((ToNum(i_669) % 2D)) ? 2D : (-1.5)) : 0D);
s_284.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_671) - 3D))))), " ", ToStr(yb_672), "L", ToStr(Call(f1_10, V.Undef, ((V)(((ToNum(x_671) - 3D) + crook_673))))), " ", ToStr(Add(Add(yb_672, FC_303), ((V)(13D)))), "H", ToStr(Call(f1_10, V.Undef, Add(Add(x_671, ((V)(3D))), ((V)(crook_673))))), "L", ToStr(Call(f1_10, V.Undef, Add(x_671, ((V)(3D))))), " ", ToStr(yb_672), "Z"))), pp_308, Call(NM_269, V.Undef, ((V)("#2a1c10")), ((V)(0.5))), ((V)(1D)))).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_10, V.Undef, Add(x_671, ((V)(crook_673))))), "\" cy=\"", ToStr(Add(Add(yb_672, FC_303), ((V)(13D)))), "\" rx=\"5\" ry=\"1.6\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1\" opacity=\"0.7\">", ToStr(Call(AN_26, V.Undef, ((V)("rx")), ((V)("4;8;4")), ((V)((2.4 * spd_271))), ((V)(((-ToNum(i_669)) * 0.3))))), "</ellipse>"));
return default;
}, 1, "", true));
s_284.V(Add(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(X0_296), " ", ToStr(Y1_298), "H", ToStr(XE_299), "V", ToStr(Add(Y1_298, FC_303)), "H", ToStr(Add(X0_296, ((V)(8D)))), "Z"))), pf_307, pe_306, ((V)(1.2))), Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(XE_299), " ", ToStr(Q1_301), "H", ToStr(XP_302), "V", ToStr(Add(Q1_301, FC_303)), "H", ToStr(XE_299), "Z"))), pf_307, pe_306, ((V)(1.2)))), Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(XP_302), " ", ToStr(Q0_300), "L", ToStr(Add(XP_302, ((V)(6D)))), " ", ToStr(Add(Q0_300, ((V)(8D)))), "V", ToStr(Add(Add(Q1_301, FC_303), ((V)(6D)))), "L", ToStr(XP_302), " ", ToStr(Add(Q1_301, FC_303)), "Z"))), Call(shade_12, V.Undef, pf_307, ((V)(0.82))), pe_306, ((V)(1.2)))));
if (Truthy(snowy_266)) {
s_284.V(InvokeC(Call(rep_20, V.Undef, ((V)(14D)), Fn((V _arrowThis681, int _argc674, V i_680, V _a677, V _a678, V _a679, V[] _rest675) => {
V x_682 = default;
x_682 = Add(Add(X0_296, ((V)(30D))), ((V)((ToNum(i_680) * 21D))));
return Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(x_682), " ", ToStr((Gt(x_682, XE_299) ? Add(Q1_301, FC_303) : Add(Y1_298, FC_303))), "l2 ", NumStr((6D + ((ToNum(i_680) % 3D) * 3D))), "l2 ", NumStr((-(6D + ((ToNum(i_680) % 3D) * 3D)))), "Z"))), ((V)("#eaf8ff")), ((V)("#b8dcec")), ((V)(0.6)));
return default;
}, 1, "", true)), "join", ref _mc335[58], ((V)(""))));
}
s_284.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Add(X0_296, ((V)(6D)))), " ", ToStr(Y0_297), "H", ToStr(XE_299), "V", ToStr(Q0_300), "H", ToStr(XP_302), "V", ToStr(Q1_301), "H", ToStr(XE_299), "V", ToStr(Y1_298), "H", ToStr(X0_296), "Z"))), pa_304, pe_306, ((V)(1.6))));
pl_309 = JsStrBuf.Local("");
{
V x_683 = default;
x_683 = Add(X0_296, ((V)(14D)));
while (true) {
if (!(LtN(x_683, (ToNum(XP_302) - 2D)))) break;
V top_685 = default;
V bot_686 = default;
top_685 = (Gt(x_683, XE_299) ? Q0_300 : Y0_297);
bot_686 = (Gt(x_683, XE_299) ? Q1_301 : Y1_298);
pl_309.S(string.Concat("M", ToStr(Call(f1_10, V.Undef, x_683)), " ", ToStr(Add(top_685, ((V)(1D)))), "L", ToStr(Call(f1_10, V.Undef, x_683)), " ", NumStr((ToNum(bot_686) - 1D))));
x_683 = Add(x_683, ((V)(9D)));
}
}
s_284.V(Call(P_24, V.Undef, ((V)(pl_309.Str)), ((V)("none")), pe_306, ((V)(0.8)), ((V)(" opacity=\"0.55\""))));
{
V x_687 = default;
double j_688 = 0;
x_687 = Add(X0_296, ((V)(18D)));
j_688 = 0D;
while (true) {
if (!(LtN(x_687, (ToNum(XP_302) - 4D)))) break;
if (NumTruthy((j_688 % 2D))) {
s_284.V(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(x_687) - 8D))), (Gt(x_687, XE_299) ? Add(Q0_300, ((V)(2D))) : Add(Y0_297, ((V)(2D)))), ((V)(8D)), ((V)(((Gt(x_687, XE_299) ? (ToNum(Q1_301) - ToNum(Q0_300)) : (ToNum(Y1_298) - ToNum(Y0_297))) - 4D))), ((V)(0.5))), pb_305, ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.8\""))));
}
x_687 = Add(x_687, ((V)(18D)));
j_688++;
}
}
if ((pt_263 == 1D)) {
InvokeC(Arr(Arr(Add(X0_296, ((V)(120D))), ((V)(0D))), Arr(Add(X0_296, ((V)(174D))), ((V)(1D))), Arr(Add(XE_299, ((V)(30D))), ((V)(2D)))), "forEach", ref _mc335[59], Fn((V _arrowThis701, int _argc690, V _a692, V _a693, V _a694, V _a695, V[] _rest691) => {
V top_702 = default;
V bot_703 = default;
V x_698 = default;
V j_700 = default;
{ V _t696 = ListOf(_a692);
{ V _t697 = GetIdx(_t696, 0D);
x_698 = _t697; }
{ V _t699 = GetIdx(_t696, 1D);
j_700 = _t699; }
}
top_702 = (Gt(x_698, XE_299) ? Q0_300 : Y0_297);
bot_703 = (Gt(x_698, XE_299) ? Q1_301 : Y1_298);
s_284.V(Call(P_24, V.Undef, Call(rr_30, V.Undef, x_698, Add(top_702, ((V)((SEqN(j_700, 1D) ? 8D : 1D)))), ((V)(8D)), ((V)(((ToNum(bot_703) - ToNum(top_702)) - (SEqN(j_700, 1D) ? 9D : 2D)))), ((V)(0.5))), Call(NM_269, V.Undef, ((V)("#1a5a7a")), ((V)(0.5))), Call(NM_269, V.Undef, ((V)("#3a3020")), ((V)(0.5))), ((V)(0.8))));
return default;
}, 1, "", true));
}
if (Truthy(snowy_266)) {
s_284.V(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Add(X0_296, ((V)(8D)))), " ", ToStr(Add(Y0_297, ((V)(2D)))), "H", ToStr(XE_299), "V", ToStr(Add(Q0_300, ((V)(2D)))), "H", NumStr((ToNum(XP_302) - 2D))))), ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)(" opacity=\"0.85\""))), InvokeC(Call(rep_20, V.Undef, ((V)(8D)), Fn((V _arrowThis711, int _argc704, V i_710, V _a707, V _a708, V _a709, V[] _rest705) => {
return Call(P_24, V.Undef, Call(ell_29, V.Undef, Add(Add(X0_296, ((V)(40D))), ((V)((ToNum(i_710) * 36D)))), (NumTruthy((ToNum(i_710) % 2D)) ? Add(Y0_297, ((V)(6D))) : ((V)((ToNum(Y1_298) - 5D)))), ((V)(7D)), ((V)(2D))), ((V)("#ffffff")), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.75\"")));
}, 1, "", true)), "join", ref _mc335[60], ((V)("")))));
}
railPosts_310 = Arr();
{
V x_712 = default;
x_712 = Add(X0_296, ((V)(24D)));
while (true) {
if (!(Le(x_712, XE_299))) break;
PushC(railPosts_310, ref _mc335[61], Arr(x_712, Y0_297));
x_712 = Add(x_712, ((V)(36D)));
}
}
InvokeC(railPosts_310, "push", ref _mc335[62], Arr(XE_299, Q0_300), Arr(Add(XE_299, ((V)(43D))), Q0_300), Arr(((V)((ToNum(XP_302) - 2D))), Q0_300));
if (SEqS(GetC(PR_295, "rail", ref _ic313[48]), "rope")) {
JsStrBuf rp_714 = null;
InvokeC(railPosts_310, "forEach", ref _mc335[63], Fn((V _arrowThis726, int _argc715, V _a717, V _a718, V _a719, V _a720, V[] _rest716) => {
V x_723 = default;
V y_725 = default;
{ V _t721 = ListOf(_a717);
{ V _t722 = GetIdx(_t721, 0D);
x_723 = _t722; }
{ V _t724 = GetIdx(_t721, 1D);
y_725 = _t724; }
}
return ((V)(s_284.V(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(x_723) - 1.8))), ((V)((ToNum(y_725) - 16D))), ((V)(3.6)), ((V)(16D)), ((V)(1D))), pp_308, Call(NM_269, V.Undef, ((V)("#3a2614")), ((V)(0.5))), ((V)(0.8)))).Str));
}, 1, "", true));
rp_714 = JsStrBuf.Local("");
{
double i_727 = 0;
i_727 = 0D;
while (true) {
if (!((i_727 < (ToNum(GetLen(railPosts_310)) - 1D)))) break;
V a_729 = default;
V b_730 = default;
a_729 = GetIdx(railPosts_310, i_727);
b_730 = GetIdx(railPosts_310, (i_727 + 1D));
rp_714.S(string.Concat("M", ToStr(GetI(a_729, 0)), " ", NumStr((ToNum(GetI(a_729, 1)) - 13D)), "Q", NumStr((ToNum(Add(GetI(a_729, 0), GetI(b_730, 0))) / 2D)), " ", NumStr(((ToNum(Add(GetI(a_729, 1), GetI(b_730, 1))) / 2D) - 7D)), " ", ToStr(GetI(b_730, 0)), " ", NumStr((ToNum(GetI(b_730, 1)) - 13D))));
i_727++;
}
}
s_284.V(Call(P_24, V.Undef, ((V)(rp_714.Str)), ((V)("none")), Call(NM_269, V.Undef, ((V)("#e2c890")), ((V)(0.5))), ((V)(1.8))));
s_284.S(string.Concat("<g transform=\"translate(", NumStr((ToNum(XP_302) - 14D)), " ", NumStr((ToNum(Q0_300) - 6D)), ")\">", ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(7D))), ((V)("none")), Call(NM_269, V.Undef, ((V)("#e2554a")), ((V)(0.45))), ((V)(3.4)))), ToStr(Call(P_24, V.Undef, ((V)("M-7 0H-4M4 0H7M0 -7V-4M0 4V7")), ((V)("none")), Call(NM_269, V.Undef, ((V)("#ffffff")), ((V)(0.45))), ((V)(3.4)))), "</g>"));
} else {
if (Truthy(GetC(PR_295, "rail", ref _ic313[49]))) {
V rc_731 = default;
V ro_732 = default;
double ht_733 = 0;
JsStrBuf bal_734 = null;
rc_731 = Call(NM_269, V.Undef, ((V)((SEqS(GetC(PR_295, "rail", ref _ic313[51]), "white") ? "#ffffff" : (SEqS(GetC(PR_295, "rail", ref _ic313[50]), "teak") ? "#8a4e24" : "#e2b14a")))), ((V)(0.45)));
ro_732 = Call(NM_269, V.Undef, ((V)((SEqS(GetC(PR_295, "rail", ref _ic313[53]), "white") ? "#9aa4b0" : (SEqS(GetC(PR_295, "rail", ref _ic313[52]), "teak") ? "#4a2810" : "#9a6a10")))), ((V)(0.45)));
ht_733 = (SEqS(GetC(PR_295, "rail", ref _ic313[54]), "gold") ? 20D : 16D);
bal_734 = new JsStrBuf("");
InvokeC(railPosts_310, "forEach", ref _mc335[64], Fn((V _arrowThis746, int _argc735, V _a737, V _a738, V _a739, V _a740, V[] _rest736) => {
V x_743 = default;
V y_745 = default;
{ V _t741 = ListOf(_a737);
{ V _t742 = GetIdx(_t741, 0D);
x_743 = _t742; }
{ V _t744 = GetIdx(_t741, 1D);
y_745 = _t744; }
}
return ((V)(bal_734.V(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(x_743) - 2D))), ((V)((ToNum(y_745) - ht_733))), ((V)(4D)), ((V)(ht_733)), ((V)(1D))), rc_731, ro_732, ((V)(0.8)))).Str));
}, 1, "", true));
{
double i_747 = 0;
i_747 = 0D;
while (true) {
if (!((i_747 < (ToNum(GetLen(railPosts_310)) - 1D)))) break;
V a_749 = default;
V b_750 = default;
a_749 = GetIdx(railPosts_310, i_747);
b_750 = GetIdx(railPosts_310, (i_747 + 1D));
{
double k_751 = 0;
k_751 = 1D;
while (true) {
if (!((k_751 < 4D))) break;
V x_753 = default;
V y_754 = default;
x_753 = Add(GetI(a_749, 0), ((V)((((ToNum(GetI(b_750, 0)) - ToNum(GetI(a_749, 0))) * k_751) / 4D))));
y_754 = Add(GetI(a_749, 1), ((V)((((ToNum(GetI(b_750, 1)) - ToNum(GetI(a_749, 1))) * k_751) / 4D))));
bal_734.V((SEqS(GetC(PR_295, "rail", ref _ic313[55]), "gold") ? Call(P_24, V.Undef, Call(ell_29, V.Undef, x_753, ((V)((ToNum(y_754) - (ht_733 / 2D)))), ((V)(1.6)), ((V)(((ht_733 / 2D) - 1D)))), rc_731, ro_732, ((V)(0.5))) : Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, x_753)), " ", ToStr(Call(f1_10, V.Undef, y_754)), "V", ToStr(Call(f1_10, V.Undef, ((V)(((ToNum(y_754) - ht_733) + 3D)))))))), ((V)("none")), rc_731, ((V)(1.3)))));
k_751++;
}
}
i_747++;
}
}
s_284.S(bal_734.Str).V(Call(P_24, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(railPosts_310, "map", ref _mc335[65], Fn((V _arrowThis762, int _argc755, V q_761, V _a758, V _a759, V _a760, V[] _rest756) => {
return ((V)(JsStrBuf.Begin().V(GetI(q_761, 0)).S(" ").N((ToNum(GetI(q_761, 1)) - ht_733)).End()));
}, 1, "", true)), "join", ref _mc335[66], ((V)("L")))).End())), ((V)("none")), ro_732, ((V)(4.2)))).V(Call(P_24, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(railPosts_310, "map", ref _mc335[67], Fn((V _arrowThis770, int _argc763, V q_769, V _a766, V _a767, V _a768, V[] _rest764) => {
return ((V)(JsStrBuf.Begin().V(GetI(q_769, 0)).S(" ").N((ToNum(GetI(q_769, 1)) - ht_733)).End()));
}, 1, "", true)), "join", ref _mc335[68], ((V)("L")))).End())), ((V)("none")), rc_731, ((V)(2.6))));
if (SEqS(GetC(PR_295, "rail", ref _ic313[56]), "teak")) {
JsStrBuf bn_771 = null;
InvokeC(Arr(Add(XE_299, ((V)(4D))), ((V)((ToNum(XP_302) - 4D)))), "forEach", ref _mc335[69], Fn((V _arrowThis780, int _argc772, V x_778, V j_779, V _a776, V _a777, V[] _rest773) => {
s_284.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(x_778), " ", ToStr(Q0_300), "V", NumStr((ToNum(Q0_300) - 52D))))), ((V)("none")), Call(NM_269, V.Undef, ((V)("#f4f1ea")), ((V)(0.45))), ((V)(2D)))).S(string.Concat("<g transform=\"translate(", ToStr(x_778), " ", NumStr((ToNum(Q0_300) - 52D)), ")\">", ToStr(Call(P_24, V.Undef, ((V)("M0 0L16 4L0 9Z")), Call(NM_269, V.Undef, ((V)((Truthy(j_779) ? "#3f7fc8" : "#e2554a"))), ((V)(0.45))), Call(NM_269, V.Undef, ((V)("#2a2a40")), ((V)(0.5))), ((V)(0.8)), ((V)("")))), "</g>"));
return default;
}, 2, "", true));
bn_771 = new JsStrBuf("");
Call(rep_20, V.Undef, ((V)(9D)), Fn((V _arrowThis788, int _argc781, V i_787, V _a784, V _a785, V _a786, V[] _rest782) => {
double t_789 = 0;
V x_790 = default;
double y_791 = 0;
t_789 = (ToNum(Add(i_787, ((V)(0.5)))) / 9D);
x_790 = Add(Add(XE_299, ((V)(4D))), ((V)((((ToNum(XP_302) - ToNum(XE_299)) - 8D) * t_789))));
y_791 = ((ToNum(Q0_300) - 48D) + (FdLibm.Sin((t_789 * PI_14)) * 8D));
bn_771.S(string.Concat("<path d=\"M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_790) - 3D))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_791)))), "L", ToStr(Call(f1_10, V.Undef, Add(x_790, ((V)(3D))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_791)))), "L", ToStr(Call(f1_10, V.Undef, x_790)), " ", ToStr(Call(f1_10, V.Undef, ((V)((y_791 + 7D))))), "Z\" fill=\"", ToStr(Call(NM_269, V.Undef, GetIdx(Arr(((V)("#e2554a")), ((V)("#ffd23f")), ((V)("#3f7fc8")), ((V)("#ffffff"))), (ToNum(i_787) % 4D)), ((V)(0.45)))), "\"/>"));
return default;
}, 1, "", true));
s_284.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Add(XE_299, ((V)(4D)))), " ", NumStr((ToNum(Q0_300) - 48D)), "Q", NumStr((ToNum(Add(XE_299, XP_302)) / 2D)), " ", NumStr((ToNum(Q0_300) - 36D)), " ", NumStr((ToNum(XP_302) - 4D)), " ", NumStr((ToNum(Q0_300) - 48D))))), ((V)("none")), Call(NM_269, V.Undef, ((V)("#3a2a20")), ((V)(0.5))), ((V)(0.8)))).S(string.Concat("<g>", ToStr(Call(AT_25, V.Undef, ((V)("skewX")), ((V)("-3;3;-3")), ((V)(2.4)), ((V)(0D)), Call(SPL_27, V.Undef, ((V)(2D))))), bn_771.Str, "</g>"));
InvokeC(Arr(Add(X0_296, ((V)(80D))), Add(X0_296, ((V)(160D))), ((V)((ToNum(XE_299) - 20D)))), "forEach", ref _mc335[70], Fn((V _arrowThis799, int _argc792, V x_798, V _a795, V _a796, V _a797, V[] _rest793) => {
return ((V)(s_284.V(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(x_798) - 4D))), ((V)((ToNum(Y1_298) - 4D))), ((V)(8D)), ((V)(2.6)), ((V)(1.2))), Call(NM_269, V.Undef, ((V)("#e2b14a")), ((V)(0.4))), Call(NM_269, V.Undef, ((V)("#8a5d00")), ((V)(0.4))), ((V)(0.6)))).Str));
}, 1, "", true));
}
if ((SEqS(GetC(PR_295, "rail", ref _ic313[57]), "white") || SEqS(GetC(PR_295, "rail", ref _ic313[58]), "gold"))) {
V lamps_800 = default;
lamps_800 = (SEqS(GetC(PR_295, "rail", ref _ic313[59]), "gold") ? Arr(Arr(Add(X0_296, ((V)(60D))), Y0_297), Arr(((V)((ToNum(XE_299) - 10D))), Y0_297), Arr(Add(XE_299, ((V)(4D))), Q0_300), Arr(((V)((ToNum(XP_302) - 4D))), Q0_300)) : Arr(Arr(Add(X0_296, ((V)(90D))), Y0_297), Arr(((V)((ToNum(XE_299) - 40D))), Y0_297), Arr(((V)((ToNum(XP_302) - 6D))), Q0_300)));
InvokeC(lamps_800, "forEach", ref _mc335[71], Fn((V _arrowThis812, int _argc801, V _a803, V _a804, V _a805, V _a806, V[] _rest802) => {
IC[] _ic815 = _ic;
double H_813 = 0;
V lc_814 = default;
V x_809 = default;
V y_811 = default;
{ V _t807 = ListOf(_a803);
{ V _t808 = GetIdx(_t807, 0D);
x_809 = _t808; }
{ V _t810 = GetIdx(_t807, 1D);
y_811 = _t810; }
}
H_813 = (SEqS(GetC(PR_295, "rail", ref _ic815[60]), "gold") ? 46D : 40D);
lc_814 = ((V)((SEqS(GetC(PR_295, "rail", ref _ic815[61]), "gold") ? "#e2b14a" : "#2c2d31")));
s_284.V(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(x_809), " ", ToStr(y_811), "V", NumStr((ToNum(y_811) - H_813))))), ((V)("none")), Call(NM_269, V.Undef, lc_814, ((V)(0.4))), ((V)(2.6))), (SEqS(GetC(PR_295, "rail", ref _ic815[62]), "gold") ? Add(Call(P_24, V.Undef, ((V)(string.Concat("M", NumStr((ToNum(x_809) - 5D)), " ", NumStr((ToNum(y_811) - H_813)), "h10l-2 -10h-6Z"))), Call(NM_269, V.Undef, ((V)("#fff1b8")), ((V)((Truthy(nt_261) ? 0D : 0.3)))), Call(NM_269, V.Undef, ((V)("#9a6a10")), ((V)(0.4))), ((V)(1D))), Call(P_24, V.Undef, ((V)(string.Concat("M", NumStr((ToNum(x_809) - 6D)), " ", NumStr(((ToNum(y_811) - H_813) - 10D)), "h12l-6 -6Z"))), Call(NM_269, V.Undef, ((V)("#e2b14a")), ((V)(0.4))))) : Add(Call(P_24, V.Undef, Call(circ_28, V.Undef, x_809, ((V)(((ToNum(y_811) - H_813) - 3D))), ((V)(4.4))), Call(NM_269, V.Undef, ((V)("#fff6c8")), ((V)((Truthy(nt_261) ? 0D : 0.3)))), Call(NM_269, V.Undef, ((V)("#2c2d31")), ((V)(0.4))), ((V)(1.2))), Call(P_24, V.Undef, ((V)(string.Concat("M", NumStr((ToNum(x_809) - 5D)), " ", NumStr(((ToNum(y_811) - H_813) - 6D)), "h10"))), ((V)("none")), Call(NM_269, V.Undef, ((V)("#2c2d31")), ((V)(0.4))), ((V)(2D)))))));
if (Truthy(nt_261)) {
s_284.S(string.Concat("<circle cx=\"", ToStr(x_809), "\" cy=\"", NumStr(((ToNum(y_811) - H_813) - 5D)), "\" r=\"26\" fill=\"url(#bzGlow)\"/>"));
}
return default;
}, 1, "", true));
}
}
}
s_284.S(string.Concat("<g transform=\"translate(", NumStr((ToNum(XP_302) - 40D)), " ", ToStr(Add(Q0_300, ((V)(5D)))), ")\">", ToStr(Call(P_24, V.Undef, ((V)("M-6 -9L-5 0H5L6 -9Z")), Call(NM_269, V.Undef, ((V)("#9aa4ac")), ((V)(0.45))), Call(NM_269, V.Undef, ((V)("#4a5058")), ((V)(0.45))), ((V)(1D)))), ToStr(Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)(0D)), ((V)((-9D))), ((V)(6D)), ((V)(1.8))), Call(NM_269, V.Undef, ((V)("#2a5a7a")), ((V)(0.45))), Call(NM_269, V.Undef, ((V)("#4a5058")), ((V)(0.45))), ((V)(0.8)))), ToStr(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)(9D)), ((V)((-6D))), ((V)(12D)), ((V)(7D)), ((V)(1.5))), Call(NM_269, V.Undef, ((V)("#3f9a5a")), ((V)(0.45))), Call(NM_269, V.Undef, ((V)("#1e5a32")), ((V)(0.45))), ((V)(0.8)))), ToStr(Call(P_24, V.Undef, ((V)("M-12 -1L-2 -34")), ((V)("none")), Call(NM_269, V.Undef, ((V)("#6a4a2a")), ((V)(0.45))), ((V)(1.4)))), ToStr(Call(P_24, V.Undef, ((V)("M-2 -34Q4 -20 2 -6")), ((V)("none")), Call(NM_269, V.Undef, ((V)("#ffffff")), ((V)(0.45))), ((V)(0.5)), ((V)(" opacity=\"0.8\"")))), "</g>"));
glow_311 = Fn((V _arrowThis826, int _argc816, V x_822, V y_823, V r_824, V c_825, V[] _rest817) => {
return ((V)((Truthy(nt_261) ? string.Concat("<circle cx=\"", ToStr(Call(f1_10, V.Undef, x_822)), "\" cy=\"", ToStr(Call(f1_10, V.Undef, y_823)), "\" r=\"", ToStr(Call(f1_10, V.Undef, r_824)), "\" fill=\"url(#", ToStr((c_825 is var _t827 && Truthy(_t827) ? _t827 : ((V)("bzGlow")))), ")\"/>") : "")));
}, 4, "", true);
if ((lt_264 == 1D)) {
V lx_828 = default;
V ly_829 = default;
lx_828 = Add(X0_296, ((V)(30D)));
ly_829 = Y0_297;
s_284.V(Add(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(lx_828), " ", ToStr(ly_829), "L", NumStr((ToNum(lx_828) - 2D)), " ", NumStr((ToNum(ly_829) - 32D)), "L", ToStr(Add(lx_828, ((V)(4D)))), " ", NumStr((ToNum(ly_829) - 32D)), "L", ToStr(Add(lx_828, ((V)(5D)))), " ", ToStr(ly_829), "Z"))), Call(NM_269, V.Undef, ((V)("#9a7a56")), ((V)(0.5))), Call(NM_269, V.Undef, ((V)("#4a3a28")), ((V)(0.5))), ((V)(1D))), Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(lx_828) - 4D))), ((V)((ToNum(ly_829) - 36D))), ((V)(12D)), ((V)(7D)), ((V)(2D))), Call(NM_269, V.Undef, ((V)("#3a3d44")), ((V)(0.5))), ((V)("")), ((V)(0D)))), Call(P_24, V.Undef, Call(rr_30, V.Undef, lx_828, ((V)((ToNum(ly_829) - 30D))), ((V)(4D)), ((V)(3D)), ((V)(1D))), Call(NM_269, V.Undef, ((V)("#c9c9c9")), ((V)(0.5))))));
if (Truthy(nt_261)) {
s_284.V(Call(glow_311, V.Undef, Add(lx_828, ((V)(8D))), ((V)((ToNum(ly_829) - 33D))), ((V)(22D))));
}
} else {
if ((lt_264 == 2D)) {
InvokeC(Arr(Arr(Add(X0_296, ((V)(40D))), Y0_297), Arr(Add(X0_296, ((V)(110D))), Y0_297), Arr(((V)((ToNum(XE_299) - 20D))), Y0_297), Arr(((V)((ToNum(XP_302) - 10D))), Q0_300)), "forEach", ref _mc335[72], Fn((V _arrowThis841, int _argc830, V _a832, V _a833, V _a834, V _a835, V[] _rest831) => {
V x_838 = default;
V y_840 = default;
{ V _t836 = ListOf(_a832);
{ V _t837 = GetIdx(_t836, 0D);
x_838 = _t837; }
{ V _t839 = GetIdx(_t836, 1D);
y_840 = _t839; }
}
s_284.V(Add(Add(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(x_838), " ", ToStr(y_840), "V", NumStr((ToNum(y_840) - 12D))))), ((V)("none")), Call(NM_269, V.Undef, ((V)("#3a3d44")), ((V)(0.5))), ((V)(1.6))), Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(x_838) - 3.5))), ((V)((ToNum(y_840) - 19D))), ((V)(7D)), ((V)(7D)), ((V)(1.5))), Call(NM_269, V.Undef, ((V)((Truthy(nt_261) ? "#fff6c8" : "#e6eef2"))), ((V)(0.3))), Call(NM_269, V.Undef, ((V)("#3a3d44")), ((V)(0.5))), ((V)(0.8)))), Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(x_838) - 4.5))), ((V)((ToNum(y_840) - 21D))), ((V)(9D)), ((V)(2.5)), ((V)(1D))), Call(NM_269, V.Undef, ((V)("#2a5aa8")), ((V)(0.4))))), Call(glow_311, V.Undef, x_838, ((V)((ToNum(y_840) - 15D))), ((V)(20D)))));
return default;
}, 1, "", true));
} else {
if ((lt_264 == 3D)) {
InvokeC(Arr(Arr(Add(X0_296, ((V)(10D))), ((V)((ToNum(Y0_297) - 2D)))), Arr(((V)((ToNum(XE_299) - 10D))), ((V)((ToNum(Y0_297) - 2D)))), Arr(((V)((ToNum(XP_302) - 8D))), ((V)((ToNum(Q0_300) - 2D))))), "forEach", ref _mc335[73], Fn((V _arrowThis854, int _argc842, V _a844, V i_848, V _a846, V _a847, V[] _rest843) => {
double k_855 = 0;
double fy_856 = 0;
V x_851 = default;
V y_853 = default;
{ V _t849 = ListOf(_a844);
{ V _t850 = GetIdx(_t849, 0D);
x_851 = _t850; }
{ V _t852 = GetIdx(_t849, 1D);
y_853 = _t852; }
}
k_855 = H168(ToNum(y_853));
s_284.V(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", NumStr((ToNum(x_851) - (1.6 * k_855))), " ", ToStr(y_853), "L", NumStr((ToNum(x_851) - (1.2 * k_855))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_853) - (34D * k_855)))))), "H", ToStr(Call(f1_10, V.Undef, Add(x_851, ((V)((1.2 * k_855)))))), "L", ToStr(Call(f1_10, V.Undef, Add(x_851, ((V)((1.6 * k_855)))))), " ", ToStr(y_853), "Z"))), Call(NM_269, V.Undef, ((V)("#8a6a3e")), ((V)(0.5))), Call(NM_269, V.Undef, ((V)("#4a3018")), ((V)(0.5))), ((V)(0.8))), Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_851) - (4D * k_855)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_853) - (34D * k_855)))))), "L", ToStr(Call(f1_10, V.Undef, Add(x_851, ((V)((4D * k_855)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_853) - (34D * k_855)))))), "L", ToStr(Call(f1_10, V.Undef, Add(x_851, ((V)((3D * k_855)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_853) - (41D * k_855)))))), "L", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_851) - (3D * k_855)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_853) - (41D * k_855)))))), "Z"))), Call(NM_269, V.Undef, ((V)("#c49a5a")), ((V)(0.5))), Call(NM_269, V.Undef, ((V)("#6a4a20")), ((V)(0.5))), ((V)(0.8)))));
fy_856 = (ToNum(y_853) - (41D * k_855));
s_284.S(string.Concat("<g transform=\"translate(", ToStr(x_851), " ", ToStr(Call(f1_10, V.Undef, ((V)(fy_856)))), ") scale(", NumStr(H378(k_855)), ")\"><path d=\"M0 -12C4 -7 4 -3 0 0C-4 -3 -4 -7 0 -12Z\" fill=\"#ff8a2a\">", ToStr(Call(AN_26, V.Undef, ((V)("d")), ((V)("M0 -12C4 -7 4 -3 0 0C-4 -3 -4 -7 0 -12Z;M1 -14C5 -8 4 -3 0 0C-4 -3 -3 -8 1 -14Z;M-1 -11C3 -7 4 -3 0 0C-4 -3 -4 -6 -1 -11Z;M0 -12C4 -7 4 -3 0 0C-4 -3 -4 -7 0 -12Z")), ((V)(0.9)), ((V)(((-ToNum(i_848)) * 0.2))))), "</path><path d=\"M0 -7C2 -4 2 -2 0 0C-2 -2 -2 -4 0 -7Z\" fill=\"#ffe9a0\"/></g>")).V(Call(glow_311, V.Undef, x_851, ((V)((fy_856 - 4D))), ((V)(22D)))).S((Truthy(nt_261) ? "" : string.Concat("<circle cx=\"", ToStr(x_851), "\" cy=\"", ToStr(Call(f1_10, V.Undef, ((V)((fy_856 - 4D))))), "\" r=\"8\" fill=\"url(#bzGlow)\" opacity=\"0.5\"/>")));
return default;
}, 2, "", true));
} else {
if ((lt_264 == 4D)) {
V C_857 = default;
V line_858 = default;
C_857 = Arr(((V)("#ff9d4a")), ((V)("#ffd66b")), ((V)("#ff7aa0")), ((V)("#6ac8ff")), ((V)("#a6f06a")));
line_858 = Fn((V _arrowThis872, int _argc859, V x0_865, V y0_866, V ym_867, V x1_868, V[] _rest860) => {
double xm_873 = 0;
V t_874 = default;
V y1_869 = default;
V n_870 = default;
V seed_871 = default;
y1_869 = (_argc859 > 4 ? _rest860[0] : V.Undef);
n_870 = (_argc859 > 5 ? _rest860[1] : V.Undef);
seed_871 = (_argc859 > 6 ? _rest860[2] : V.Undef);
xm_873 = (ToNum(Add(x0_865, x1_868)) / 2D);
t_874 = Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(x0_865), " ", ToStr(y0_866), "Q", NumStr(xm_873), " ", ToStr(ym_867), " ", ToStr(x1_868), " ", ToStr(y1_869)))), ((V)("none")), Call(NM_269, V.Undef, ((V)("#4a3a30")), ((V)(0.5))), ((V)(1D)));
Call(rep_20, V.Undef, n_870, Fn((V _arrowThis882, int _argc875, V i_881, V _a878, V _a879, V _a880, V[] _rest876) => {
double u_883 = 0;
double bx_884 = 0;
double by_885 = 0;
V c_886 = default;
double h_887 = 0;
u_883 = (ToNum(Add(i_881, ((V)(0.5)))) / ToNum(n_870));
bx_884 = (((((1D - u_883) * (1D - u_883)) * ToNum(x0_865)) + (((2D * (1D - u_883)) * u_883) * xm_873)) + ((u_883 * u_883) * ToNum(x1_868)));
by_885 = (((((1D - u_883) * (1D - u_883)) * ToNum(y0_866)) + (((2D * (1D - u_883)) * u_883) * ToNum(ym_867))) + ((u_883 * u_883) * ToNum(y1_869)));
c_886 = GetIdx(C_857, (ToNum(Add(i_881, seed_871)) % 5D));
h_887 = (6D + ((ToNum(i_881) % 2D) * 2D));
t_874 = ((V)(JsStrBuf.Begin().V(t_874).V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)(bx_884)))), " ", ToStr(Call(f1_10, V.Undef, ((V)(by_885)))), "v3"))), ((V)("none")), Call(NM_269, V.Undef, ((V)("#4a3a30")), ((V)(0.5))), ((V)(0.8)))).S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_10, V.Undef, ((V)(bx_884)))), " ", ToStr(Call(f1_10, V.Undef, ((V)((by_885 + 3D))))), ")\"><g>", ToStr(Call(AT_25, V.Undef, ((V)("rotate")), ((V)("-6;6;-6")), ((V)(2.6)), ((V)(((-ToNum(i_881)) * 0.3))), Call(SPL_27, V.Undef, ((V)(2D))))), ToStr(Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)(0D)), ((V)(h_887)), ((V)((h_887 * 0.8))), ((V)(h_887))), Call(NM_269, V.Undef, c_886, ((V)((Truthy(nt_261) ? 0D : 0.35)))), Call(NM_269, V.Undef, Call(shade_12, V.Undef, c_886, ((V)(0.6))), ((V)(0.4))), ((V)(0.8)))), ToStr(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)(((-h_887) * 0.8))))), " ", NumStr(h_887), "H", ToStr(Call(f1_10, V.Undef, ((V)((h_887 * 0.8)))))))), ((V)("none")), Call(NM_269, V.Undef, Call(shade_12, V.Undef, c_886, ((V)(0.7))), ((V)(0.4))), ((V)(0.6)))), "</g></g>")).V(Call(glow_311, V.Undef, ((V)(bx_884)), ((V)(((by_885 + 3D) + h_887))), ((V)(16D)))).End()));
return default;
}, 1, "", true));
return t_874;
return default;
}, 7, "", true);
s_284.V(Add(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Add(X0_296, ((V)(24D)))), " ", ToStr(Y0_297), "V", NumStr((ToNum(Y0_297) - 34D)), "M", ToStr(XE_299), " ", ToStr(Y0_297), "V", NumStr((ToNum(Y0_297) - 34D)), "M", NumStr((ToNum(XP_302) - 4D)), " ", ToStr(Q0_300), "V", NumStr((ToNum(Q0_300) - 34D))))), ((V)("none")), Call(NM_269, V.Undef, ((V)("#8a6a48")), ((V)(0.5))), ((V)(2D))), Call(line_858, V.Undef, Add(X0_296, ((V)(24D))), ((V)((ToNum(Y0_297) - 32D))), ((V)((ToNum(Y0_297) - 16D))), XE_299, ((V)((ToNum(Y0_297) - 32D))), ((V)(8D)), ((V)(2D)))), Call(line_858, V.Undef, XE_299, ((V)((ToNum(Y0_297) - 32D))), ((V)((ToNum(Q0_300) - 22D))), ((V)((ToNum(XP_302) - 4D))), ((V)((ToNum(Q0_300) - 32D))), ((V)(3D)), ((V)(1D)))));
} else {
if ((lt_264 == 5D)) {
Call(rep_20, V.Undef, ((V)(7D)), Fn((V _arrowThis895, int _argc888, V i_894, V _a891, V _a892, V _a893, V[] _rest889) => {
double x_896 = 0;
double y_897 = 0;
x_896 = (560D + ((ToNum(i_894) * 47D) % 260D));
y_897 = (120D + ((ToNum(i_894) * 53D) % 200D));
if (Truthy(Call(nearPier_45, V.Undef, ((V)(x_896)), ((V)(y_897))))) {
return default;
}
s_284.S(string.Concat("<g transform=\"translate(", NumStr(x_896), " ", NumStr(y_897), ")\"><g>", ToStr(Call(AT_25, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;", NumStr((NumTruthy((ToNum(i_894) % 2D)) ? 6D : (-6D))), " -8;0 0"))), ((V)((4D + (ToNum(i_894) * 0.6)))), ((V)((-ToNum(i_894)))), Call(SPL_27, V.Undef, ((V)(2D))))), "<circle r=\"", NumStr((Truthy(nt_261) ? 14D : 8D)), "\" fill=\"url(#bzCyan)\"/><circle r=\"2.4\" fill=\"#e8ffff\"/></g></g>"));
return default;
}, 1, "", true));
}
}
}
}
}
if (Truthy(rainy_265)) {
V Rr_898 = default;
Rr_898 = Call(rng_19, V.Undef, ((V)("rain")));
s_284.S(string.Concat("<g opacity=\"0.55\">", "")).V(InvokeC(Call(rep_20, V.Undef, ((V)(70D)), Fn((V _arrowThis906, int _argc899, V i_905, V _a902, V _a903, V _a904, V[] _rest900) => {
double x_907 = 0;
double dd_908 = 0;
x_907 = (ToNum(Call(Rr_898, V.Undef)) * 900D);
dd_908 = (0.5 + (ToNum(Call(Rr_898, V.Undef)) * 0.35));
return ((V)(string.Concat("<path d=\"M0 0l-4 12\" stroke=\"#e6eef4\" stroke-width=\"1.1\" stroke-linecap=\"round\"><animateTransform attributeName=\"transform\" type=\"translate\" values=\"", ToStr(Call(f1_10, V.Undef, ((V)(x_907)))), " -60;", ToStr(Call(f1_10, V.Undef, ((V)((x_907 - 30D))))), " 400\" dur=\"", NumStr(H378(dd_908)), "s\" begin=\"", NumStr(H378(((-ToNum(Call(Rr_898, V.Undef))) * dd_908))), "s\" repeatCount=\"indefinite\"/></path>")));
return default;
}, 1, "", true)), "join", ref _mc335[74], ((V)("")))).S(string.Concat("</g>", ""));
}
if (Truthy(snowy_266)) {
V Rs_909 = default;
Rs_909 = Call(rng_19, V.Undef, ((V)("snowf")));
s_284.V(InvokeC(Call(rep_20, V.Undef, ((V)(54D)), Fn((V _arrowThis917, int _argc910, V i_916, V _a913, V _a914, V _a915, V[] _rest911) => {
double x_918 = 0;
double w_919 = 0;
double dd_920 = 0;
x_918 = ((ToNum(Call(Rs_909, V.Undef)) * 870D) - 10D);
w_919 = (8D + (ToNum(Call(Rs_909, V.Undef)) * 14D));
dd_920 = (7D + (ToNum(Call(Rs_909, V.Undef)) * 6D));
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_10, V.Undef, ((V)((1.2 + (ToNum(Call(Rs_909, V.Undef)) * 1.8)))))), "\" fill=\"#ffffff\" opacity=\"0.9\"><animateTransform attributeName=\"transform\" type=\"translate\" values=\"", ToStr(Call(f1_10, V.Undef, ((V)(x_918)))), " -60;", ToStr(Call(f1_10, V.Undef, ((V)((x_918 + w_919))))), " 110;", ToStr(Call(f1_10, V.Undef, ((V)((x_918 - w_919))))), " 260;", ToStr(Call(f1_10, V.Undef, ((V)((x_918 + (w_919 * 0.5)))))), " 400\" dur=\"", NumStr(H378(dd_920)), "s\" begin=\"", NumStr(H378(((-ToNum(Call(Rs_909, V.Undef))) * dd_920))), "s\" repeatCount=\"indefinite\"/></circle>")));
return default;
}, 1, "", true)), "join", ref _mc335[75], ((V)(""))));
}
if (Truthy((sunny_267 is var _t921 && !Truthy(_t921) ? _t921 : (!(Truthy(nt_261)) ? V.True : V.False)))) {
s_284.V(InvokeC(Call(rep_20, V.Undef, ((V)(2D)), Fn((V _arrowThis929, int _argc922, V i_928, V _a925, V _a926, V _a927, V[] _rest923) => {
return ((V)(string.Concat("<g>", string.Concat("<animateMotion dur=\"", NumStr((18D + (ToNum(i_928) * 7D))), "s\" begin=\"", NumStr(((-ToNum(i_928)) * 9D)), "s\" repeatCount=\"indefinite\" path=\"M-40 ", NumStr((10D + (ToNum(i_928) * 14D))), "C200 ", NumStr(((-20D) + (ToNum(i_928) * 10D))), " 500 ", NumStr((30D + (ToNum(i_928) * 6D))), " 900 ", NumStr(((-4D) + (ToNum(i_928) * 12D))), "\"/>"), "<path d=\"M-6 0Q-3 -3 0 0Q3 -3 6 0\" fill=\"none\" stroke=\"#4a5058\" stroke-width=\"1.4\" stroke-linecap=\"round\">", ToStr(Call(AN_26, V.Undef, ((V)("d")), ((V)("M-6 0Q-3 -3 0 0Q3 -3 6 0;M-6 -2Q-3 1 0 0Q3 1 6 -2;M-6 0Q-3 -3 0 0Q3 -3 6 0")), ((V)(0.6)), ((V)(((-ToNum(i_928)) * 0.2))))), "</path></g>")));
}, 1, "", true)), "join", ref _mc335[76], ((V)(""))));
}
return Lit(ref _sh[2], _ln[2], d_283, ((V)(s_284.Str)));
return default;
}, 1, "scene", false);
thumb_59 = Fn((V _self930, int _argc931, V kind_937, V tier_938, V _a935, V _a936, V[] _rest932) => {
IC[] _ic942 = _ic;
V o_939 = default;
V sc_940 = default;
V vb_941 = default;
if (_self930.IsNullish) _self930 = GlobalV;
o_939 = Lit(ref _sh[3], _ln[3], ((V)("sunny")), (SEqS(kind_937, "ground") ? tier_938 : ((V)(3D))), (SEqS(kind_937, "fence") ? tier_938 : ((V)(2D))), (SEqS(kind_937, "ylight") ? tier_938 : ((V)(0D))), (SEqS(kind_937, "ylight") ? V.True : V.False));
sc_940 = Call(scene_58, V.Undef, o_939);
vb_941 = ((V)((SEqS(kind_937, "ground") ? "140 186 360 200" : (SEqS(kind_937, "fence") ? "470 150 382 140" : (SEqN(tier_938, 5D) ? "470 90 382 240" : (SEqN(tier_938, 1D) ? "280 40 200 120" : (SEqN(tier_938, 4D) ? "80 10 420 160" : "20 60 420 200")))))));
return ((V)(string.Concat("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"", ToStr(vb_941), "\" preserveAspectRatio=\"xMidYMid slice\"><defs>", ToStr(GetC(sc_940, "defs", ref _ic942[63])), "</defs>", ToStr(GetC(sc_940, "body", ref _ic942[64])), "</svg>")));
return default;
}, 2, "thumb", false);
shellSvg_61 = Fn((V _self943, int _argc944, V k_950, V _a947, V _a948, V _a949, V[] _rest945) => {
IC[] _ic958 = _ic;
V a_951 = default;
V b_952 = default;
V body_953 = default;
if (_self943.IsNullish) _self943 = GlobalV;
{ V _t954 = GetIdx(SHELLK_60, (ToNum(k_950) % ToNum(GetLen(SHELLK_60))));
{ V _t955 = ListOf(_t954);
{ V _t956 = GetIdx(_t955, 0D);
a_951 = _t956; }
{ V _t957 = GetIdx(_t955, 1D);
b_952 = _t957; }
} }
body_953 = ((V)((((ToNum(k_950) % 3D) == 0D) ? string.Concat(ToStr(Call(P_24, V.Undef, ((V)("M-9 3C-9-6 9-6 9 3Q0 6-9 3Z")), a_951, b_952, ((V)(1.2)))), ToStr(Call(P_24, V.Undef, ((V)("M0 4L0-4M-4 4L-2-4M4 4L2-4M-7 3L-5-2M7 3L5-2")), ((V)("none")), b_952, ((V)(0.8)))), ToStr(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((-3D))), ((V)(3D)), ((V)(6D)), ((V)(3D)), ((V)(1D))), a_951, b_952, ((V)(1D))))) : (((ToNum(k_950) % 3D) == 1D) ? string.Concat(ToStr(Call(P_24, V.Undef, ((V)("M-8 4Q-10-2-2-6Q8-8 9 0Q8 5 0 5Z")), a_951, b_952, ((V)(1.2)))), ToStr(Call(P_24, V.Undef, ((V)("M-6 2Q0-2 6 1M-4 -2Q2-4 6-2")), ((V)("none")), b_952, ((V)(0.8)))), ToStr(Call(P_24, V.Undef, ((V)("M8 0l4 3")), ((V)("none")), b_952, ((V)(1.4))))) : string.Concat(ToStr(Call(P_24, V.Undef, ((V)("M0-8L2.4-2.6L8-2.6L3.6 1L5.4 7L0 3.6L-5.4 7L-3.6 1L-8-2.6L-2.4-2.6Z")), a_951, b_952, ((V)(1.2)))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1.2))), b_952)))))));
return ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic958[65]), V.Undef, ((V)(string.Concat("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"-14 -12 28 22\">", ToStr(Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(9D)), ((V)(2.4))), ((V)("#3a2210")), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.18\"")))), ToStr(body_953), ToStr(Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)((-3D))), ((V)((-2D))), ((V)(2.4)), ((V)(1.2))), ((V)("#ffffff")), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.6\"")))), "</svg>"))))).End()));
return default;
}, 1, "shellSvg", false);
snowmanSvg_62 = Fn((V _self959, int _argc960, V i_966, V _a963, V _a964, V _a965, V[] _rest961) => {
IC[] _ic968 = _ic;
V sc_967 = default;
if (_self959.IsNullish) _self959 = GlobalV;
sc_967 = GetIdx(Arr(((V)("#e2554a")), ((V)("#3f7fc8")), ((V)("#4fae5a"))), (ToNum(i_966) % 3D));
return ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic968[66]), V.Undef, ((V)(string.Concat("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"-30 -84 60 92\"><radialGradient id=\"sn\" cx=\"38%\" cy=\"32%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"1\" stop-color=\"#cfe0ea\"/></radialGradient>", ToStr(Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(22D)), ((V)(5D))), ((V)("#2a3a50")), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.2\"")))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)((-14D))), ((V)(19D))), ((V)("url(#sn)")), ((V)("#9ab4c6")), ((V)(1.5)))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)((-44D))), ((V)(14D))), ((V)("url(#sn)")), ((V)("#9ab4c6")), ((V)(1.5)))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)((-66D))), ((V)(10D))), ((V)("url(#sn)")), ((V)("#9ab4c6")), ((V)(1.5)))), ToStr(Call(P_24, V.Undef, ((V)("M-12 -56Q0 -50 12 -56L13 -51Q0 -45 -13 -51Z")), sc_967, Call(shade_12, V.Undef, sc_967, ((V)(0.6))), ((V)(1D)))), ToStr(Call(P_24, V.Undef, ((V)("M8 -52l4 14l-6 0Z")), sc_967, Call(shade_12, V.Undef, sc_967, ((V)(0.6))), ((V)(1D)))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)((-3.5))), ((V)((-69D))), ((V)(1.4))), ((V)("#2a2a30")))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(3.5)), ((V)((-69D))), ((V)(1.4))), ((V)("#2a2a30")))), ToStr(Call(P_24, V.Undef, ((V)("M0 -66l8 2l-8 2Z")), ((V)("#ff8a2a")), ((V)("#c4561c")), ((V)(0.6)))), ToStr(Call(P_24, V.Undef, ((V)("M-4 -61q4 3 8 0")), ((V)("none")), ((V)("#2a2a30")), ((V)(1.1)))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)((-42D))), ((V)(1.6))), ((V)("#2a2a30")))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)((-34D))), ((V)(1.6))), ((V)("#2a2a30")))), ToStr(Call(P_24, V.Undef, ((V)("M-13 -46L-26 -54M-24 -53l-2 -5M13 -46L26 -56M24 -55l3 -4")), ((V)("none")), ((V)("#7a5434")), ((V)(1.6)))), ToStr(Call(P_24, V.Undef, ((V)("M-10 -74H10L7 -76V-84H-7V-76Z")), ((V)("#2c2d31")), ((V)("#16171a")), ((V)(1D)))), ToStr(Call(P_24, V.Undef, ((V)("M-7 -77H7")), ((V)("none")), sc_967, ((V)(1.6)))), "</svg>"))))).End()));
return default;
}, 1, "snowmanSvg", false);
props_64 = Fn((V _self969, int _argc970, V o_976, V _a973, V _a974, V _a975, V[] _rest971) => {
MC[] _mc993 = _mc;
IC[] _ic978 = _ic;
V @out_977 = default;
if (_self969.IsNullish) _self969 = GlobalV;
@out_977 = Arr();
if (SEqS(GetC(o_976, "season", ref _ic978[67]), "snowy")) {
InvokeC(SNOWMEN_63, "forEach", ref _mc993[78], Fn((V _arrowThis991, int _argc979, V _a981, V i_985, V _a983, V _a984, V[] _rest980) => {
MC[] _mc992 = _mc;
V x_988 = default;
V y_990 = default;
{ V _t986 = ListOf(_a981);
{ V _t987 = GetIdx(_t986, 0D);
x_988 = _t987; }
{ V _t989 = GetIdx(_t986, 1D);
y_990 = _t989; }
}
return PushC(@out_977, ref _mc992[77], Lit(ref _sh[4], _ln[4], ((V)(JsStrBuf.Begin().S("sm").V(i_985).End())), x_988, y_990, ((V)(60D)), ((V)(92D)), ((V)(30D)), ((V)(84D)), Call(snowmanSvg_62, V.Undef, i_985), ((V)("snowman"))));
}, 2, "", true));
}
return @out_977;
return default;
}, 1, "props", false);
beachShell_68 = Fn((V _self994, int _argc995, V _a997, V _a998, V _a999, V _a1000, V[] _rest996) => {
IC[] _ic1003 = _ic;
V g_1001 = default;
V P0_1002 = default;
if (_self994.IsNullish) _self994 = GlobalV;
if (Truthy(GetC(BSH_67, "s", ref _ic1003[68]))) {
return GetC(BSH_67, "s", ref _ic1003[69]);
}
g_1001 = Call(gate_50, V.Undef, ((V)("L")), ((V)(0D)), ((V)("BACKYARD")));
P0_1002 = Lit(ref _sh[5], _ln[5], ((V)("#9fd6f4")), ((V)("#e3f4fb")), ((V)("#e9cf98")), ((V)("#f1dcae")), ((V)("#5ec4ea")), ((V)("#8fd8f0")), ((V)("#e9cf98")), ((V)("#e2c48a")), ((V)("#5ec4ea")), ((V)("#4fb8e2")), ((V)("#f1dcae")), ((V)("#9fd6f4")), ((V)("#ead09a")), ((V)("#f1d9a6")), ((V)("#f6e2b6")), ((V)("#d8b878")), ((V)("#d8b878")), ((V)("#fbefd2")), ((V)("#8a6a3a")), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("#84b6c9")), ((V)("#b4d6e2")));
return SetC(BSH_67, "s", Lit(ref _sh[8], _ln[8], P0_1002, Arr(), Arr(), Arr(Lit(ref _sh[6], _ln[6], ((V)("g-backyard")), ((V)("backyard")), GetC(g_1001, "hit", ref _ic1003[70]), GetC(g_1001, "spawn", ref _ic1003[71]), GetC(g_1001, "walk", ref _ic1003[72]), ((V)(0D)))), Lit(ref _sh[7], _ln[7], ((V)("")), ((V)("")), ((V)("")), Arr()), Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("siding")), (true ? V.True : V.False), (true ? V.True : V.False), (false ? V.True : V.False), (false ? V.True : V.False), ((V)("Beach")), V.Null), ref _ic1003[73]);
return default;
}, 0, "beachShell", false);
X_8 = GetC(GV("window", ref _ic1004[74]), "House3D", ref _ic1004[75]);
if (!(Truthy((((((X_8 is var _t1005 && !Truthy(_t1005) ? _t1005 : GetC(X_8, "ROOMS", ref _ic1004[76])) is var _t1006 && !Truthy(_t1006) ? _t1006 : GetC(X_8, "shell", ref _ic1004[77])) is var _t1007 && !Truthy(_t1007) ? _t1007 : GetC(X_8, "RKEYS", ref _ic1004[78])) is var _t1008 && !Truthy(_t1008) ? _t1008 : GetC(X_8, "K", ref _ic1004[79])) is var _t1009 && !Truthy(_t1009) ? _t1009 : GetC(X_8, "edge", ref _ic1004[80]))))) {
Call(GV("setTimeout", ref _ic1004[81]), V.Undef, boot_1010.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(GV("window", ref _ic1004[82]), "Beach", ref _ic1004[83]))) {
return default;
}
K_9 = GetC(X_8, "K", ref _ic1004[84]);
f1_10 = GetC(K_9, "f1", ref _ic1004[85]);
mix_11 = GetC(K_9, "mix", ref _ic1004[86]);
shade_12 = GetC(K_9, "shade", ref _ic1004[87]);
VW_13 = 852D;
PI_14 = System.Math.PI;
LV_15 = 30D;
WY_16 = Fn((V _arrowThis1017, int _argc1011, V y_169, V _a1014, V _a1015, V _a1016, V[] _rest1012) => {
return ((V)(((652D + (1.235 * (ToNum(y_169) - 100D))) / 652D)));
}, 1, "", true);
sideB_17 = FnTup((V _arrowThis1026, int _argc1018, V s_1024, V t_1025, V _a1022, V _a1023, V[] _rest1019) => {
return (SEqS(s_1024, "L") ? new Tup(((V)((100D - (100D * ToNum(t_1025))))), ((V)((100D + (162D * ToNum(t_1025)))))) : new Tup(((V)((752D + (100D * ToNum(t_1025))))), ((V)((100D + (162D * ToNum(t_1025)))))));
}, 2, "", true);
hash_18 = Fn((V _arrowThis1034, int _argc1027, V s_1033, V _a1030, V _a1031, V _a1032, V[] _rest1028) => {
MC[] _mc1038 = _mc;
double h_1035 = 0;
h_1035 = 7D;
{
foreach (V _k1036 in new JsIter(((V)(ToStrS(s_1033))))) {
V ch_1037 = default;
ch_1037 = _k1036;
h_1035 = ((double)(ToInt32(ToNum(Add(((V)((h_1035 * 31D))), InvokeC(ch_1037, "charCodeAt", ref _mc1038[79], ((V)(0D)))))) | ToInt32(0D)));
}
}
return (((V)(System.Math.Abs(h_1035))) is var _t1039 && Truthy(_t1039) ? _t1039 : ((V)(1D)));
return default;
}, 1, "", true);
rng_19 = Fn((V _arrowThis1047, int _argc1040, V s_1046, V _a1043, V _a1044, V _a1045, V[] _rest1041) => {
V h_1048 = default;
h_1048 = Call(hash_18, V.Undef, s_1046);
return Fn((V _arrowThis1055, int _argc1049, V _a1051, V _a1052, V _a1053, V _a1054, V[] _rest1050) => {
h_1048 = ((V)(((double)(ToInt32(((ToNum(h_1048) * 1103515245D) + 12345D)) | ToInt32(0D)))));
return ((V)((((double)(ToInt32(((double)(ToUint32(ToNum(h_1048)) >> (int)(ToUint32(8D) & 31)))) & ToInt32(65535D))) / 65536D)));
return default;
}, 0, "", true);
return default;
}, 1, "", true);
rep_20 = Fn((V _arrowThis1064, int _argc1056, V n_1062, V f_1063, V _a1060, V _a1061, V[] _rest1057) => {
return Array_from(Lit(ref _sh[9], _ln[9], n_1062), Fn((V _arrowThis1073, int _argc1065, V __1071, V i_1072, V _a1069, V _a1070, V[] _rest1066) => {
return Call(f_1063, V.Undef, i_1072);
}, 2, "", true));
}, 2, "", true);
n3_21 = Fn((V _arrowThis1080, int _argc1074, V v_379, V _a1077, V _a1078, V _a1079, V[] _rest1075) => {
return ((V)((Round((ToNum(v_379) * 1000D)) / 1000D)));
}, 1, "", true);
pd_22 = Fn((V _arrowThis1092, int _argc1081, V d_1087, V f_1088, V s_1089, V w_1090, V[] _rest1082) => {
V o_1091 = default;
o_1091 = (_argc1081 > 4 ? _rest1082[0] : V.Undef);
return Lit(ref _sh[10], _ln[10], d_1087, f_1088, (s_1089 is var _t1093 && Truthy(_t1093) ? _t1093 : ((V)("none"))), (w_1090 is var _t1094 && Truthy(_t1094) ? _t1094 : ((V)(0D))), (o_1091.IsNullish ? ((V)(1D)) : o_1091));
}, 5, "", true);
esc_23 = Fn((V _arrowThis1102, int _argc1095, V s_1101, V _a1098, V _a1099, V _a1100, V[] _rest1096) => {
MC[] _mc1103 = _mc;
return InvokeC(InvokeC(InvokeC(((V)(ToStrS(s_1101))), "replace", ref _mc1103[80], NewRegExp(RX2, "&", "g"), ((V)("&amp;"))), "replace", ref _mc1103[81], NewRegExp(RX1, "\"", "g"), ((V)("&quot;"))), "replace", ref _mc1103[82], NewRegExp(RX0, "<", "g"), ((V)("&lt;")));
}, 1, "", true);
P_24 = Fn((V _arrowThis1115, int _argc1104, V d_1110, V f_1111, V s_1112, V w_1113, V[] _rest1105) => {
V ex_1114 = default;
ex_1114 = (_argc1104 > 4 ? _rest1105[0] : V.Undef);
return ((V)(string.Concat("<path d=\"", ToStr(d_1110), "\" fill=\"", ToStr((f_1111 is var _t1116 && Truthy(_t1116) ? _t1116 : ((V)("none")))), "\"", (Truthy(s_1112) ? string.Concat(" stroke=\"", ToStr(s_1112), "\" stroke-width=\"", ToStr((w_1113 is var _t1117 && Truthy(_t1117) ? _t1117 : ((V)(1D)))), "\" stroke-linejoin=\"round\" stroke-linecap=\"round\"") : ""), ToStr((ex_1114 is var _t1118 && Truthy(_t1118) ? _t1118 : ((V)("")))), "/>")));
}, 5, "", true);
AT_25 = Fn((V _arrowThis1130, int _argc1119, V type_1125, V vals_1126, V d_1127, V b_1128, V[] _rest1120) => {
V ex_1129 = default;
ex_1129 = (_argc1119 > 4 ? _rest1120[0] : V.Undef);
return ((V)(string.Concat("<animateTransform attributeName=\"transform\" type=\"", ToStr(type_1125), "\" values=\"", ToStr(vals_1126), "\" dur=\"", NumStr(H378(ToNum(d_1127))), "s\"", (Truthy(b_1128) ? string.Concat(" begin=\"", NumStr(H378(ToNum(b_1128))), "s\"") : ""), " repeatCount=\"indefinite\"", ToStr((ex_1129 is var _t1131 && Truthy(_t1131) ? _t1131 : ((V)("")))), "/>")));
}, 5, "", true);
AN_26 = Fn((V _arrowThis1143, int _argc1132, V a_1138, V vals_1139, V d_1140, V b_1141, V[] _rest1133) => {
V ex_1142 = default;
ex_1142 = (_argc1132 > 4 ? _rest1133[0] : V.Undef);
return ((V)(string.Concat("<animate attributeName=\"", ToStr(a_1138), "\" values=\"", ToStr(vals_1139), "\" dur=\"", NumStr(H378(ToNum(d_1140))), "s\"", (Truthy(b_1141) ? string.Concat(" begin=\"", NumStr(H378(ToNum(b_1141))), "s\"") : ""), " repeatCount=\"indefinite\"", ToStr((ex_1142 is var _t1144 && Truthy(_t1144) ? _t1144 : ((V)("")))), "/>")));
}, 5, "", true);
SPL_27 = Fn((V _arrowThis1152, int _argc1145, V n_1151, V _a1148, V _a1149, V _a1150, V[] _rest1146) => {
MC[] _mc1161 = _mc;
return ((V)(string.Concat(" calcMode=\"spline\" keyTimes=\"", ToStr(InvokeC(Call(rep_20, V.Undef, Add(n_1151, ((V)(1D))), Fn((V _arrowThis1160, int _argc1153, V i_1159, V _a1156, V _a1157, V _a1158, V[] _rest1154) => {
return ((V)(H378((ToNum(i_1159) / ToNum(n_1151)))));
}, 1, "", true)), "join", ref _mc1161[83], ((V)(";")))), "\" keySplines=\"", ToStr(InvokeC(Call(rep_20, V.Undef, n_1151, Fn((V _arrowThis1168, int _argc1162, V _a1164, V _a1165, V _a1166, V _a1167, V[] _rest1163) => {
return ((V)("0.45 0 0.55 1"));
}, 0, "", true)), "join", ref _mc1161[84], ((V)(";")))), "\"")));
}, 1, "", true);
circ_28 = Fn((V _arrowThis1178, int _argc1169, V x_1175, V y_1176, V r_1177, V _a1174, V[] _rest1170) => {
return ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_1175) - ToNum(r_1177)))))), " ", ToStr(Call(f1_10, V.Undef, y_1176)), "a", ToStr(Call(f1_10, V.Undef, r_1177)), " ", ToStr(Call(f1_10, V.Undef, r_1177)), " 0 1 0 ", ToStr(Call(f1_10, V.Undef, ((V)((2D * ToNum(r_1177)))))), " 0a", ToStr(Call(f1_10, V.Undef, r_1177)), " ", ToStr(Call(f1_10, V.Undef, r_1177)), " 0 1 0 ", ToStr(Call(f1_10, V.Undef, ((V)(((-2D) * ToNum(r_1177)))))), " 0Z")));
}, 3, "", true);
ell_29 = Fn((V _arrowThis1189, int _argc1179, V x_1185, V y_1186, V rx_1187, V ry_1188, V[] _rest1180) => {
return ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_1185) - ToNum(rx_1187)))))), " ", ToStr(Call(f1_10, V.Undef, y_1186)), "a", ToStr(Call(f1_10, V.Undef, rx_1187)), " ", ToStr(Call(f1_10, V.Undef, ry_1188)), " 0 1 0 ", ToStr(Call(f1_10, V.Undef, ((V)((2D * ToNum(rx_1187)))))), " 0a", ToStr(Call(f1_10, V.Undef, rx_1187)), " ", ToStr(Call(f1_10, V.Undef, ry_1188)), " 0 1 0 ", ToStr(Call(f1_10, V.Undef, ((V)(((-2D) * ToNum(rx_1187)))))), " 0Z")));
}, 4, "", true);
rr_30 = Fn((V _arrowThis1201, int _argc1190, V x_1196, V y_1197, V w_1198, V h_1199, V[] _rest1191) => {
V r_1200 = default;
r_1200 = (_argc1190 > 4 ? _rest1191[0] : V.Undef);
r_1200 = ((V)(Min(ToNum(r_1200), (ToNum(w_1198) / 2D), (ToNum(h_1199) / 2D))));
return ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, Add(x_1196, r_1200))), " ", ToStr(Call(f1_10, V.Undef, y_1197)), "H", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(Add(x_1196, w_1198)) - ToNum(r_1200)))))), "A", ToStr(r_1200), " ", ToStr(r_1200), " 0 0 1 ", ToStr(Call(f1_10, V.Undef, Add(x_1196, w_1198))), " ", ToStr(Call(f1_10, V.Undef, Add(y_1197, r_1200))), "V", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(Add(y_1197, h_1199)) - ToNum(r_1200)))))), "A", ToStr(r_1200), " ", ToStr(r_1200), " 0 0 1 ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(Add(x_1196, w_1198)) - ToNum(r_1200)))))), " ", ToStr(Call(f1_10, V.Undef, Add(y_1197, h_1199))), "H", ToStr(Call(f1_10, V.Undef, Add(x_1196, r_1200))), "A", ToStr(r_1200), " ", ToStr(r_1200), " 0 0 1 ", ToStr(Call(f1_10, V.Undef, x_1196)), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(Add(y_1197, h_1199)) - ToNum(r_1200)))))), "V", ToStr(Call(f1_10, V.Undef, Add(y_1197, r_1200))), "A", ToStr(r_1200), " ", ToStr(r_1200), " 0 0 1 ", ToStr(Call(f1_10, V.Undef, Add(x_1196, r_1200))), " ", ToStr(Call(f1_10, V.Undef, y_1197)), "Z")));
return default;
}, 5, "", true);
stp_31 = Fn((V _arrowThis1209, int _argc1202, V s_1208, V _a1205, V _a1206, V _a1207, V[] _rest1203) => {
MC[] _mc1218 = _mc;
return InvokeC(InvokeC(s_1208, "map", ref _mc1218[85], Fn((V _arrowThis1217, int _argc1210, V q_1216, V _a1213, V _a1214, V _a1215, V[] _rest1211) => {
return ((V)(string.Concat("<stop offset=\"", ToStr(GetI(q_1216, 0)), "\" stop-color=\"", ToStr(GetI(q_1216, 1)), "\"", (!GetI(q_1216, 2).IsNullish ? string.Concat(" stop-opacity=\"", ToStr(GetI(q_1216, 2)), "\"") : ""), "/>")));
}, 1, "", true)), "join", ref _mc1218[86], ((V)("")));
}, 1, "", true);
LG_32 = Fn((V _arrowThis1228, int _argc1219, V id_1225, V s_1226, V a_1227, V _a1224, V[] _rest1220) => {
return ((V)(string.Concat("<linearGradient id=\"", ToStr(id_1225), "\" ", ToStr((a_1227 is var _t1229 && Truthy(_t1229) ? _t1229 : ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"")))), ">", ToStr(Call(stp_31, V.Undef, s_1226)), "</linearGradient>")));
}, 3, "", true);
RG_33 = Fn((V _arrowThis1239, int _argc1230, V id_1236, V s_1237, V a_1238, V _a1235, V[] _rest1231) => {
return ((V)(string.Concat("<radialGradient id=\"", ToStr(id_1236), "\" ", ToStr((a_1238 is var _t1240 && Truthy(_t1240) ? _t1240 : ((V)("cx=\"50%\" cy=\"50%\" r=\"50%\"")))), ">", ToStr(Call(stp_31, V.Undef, s_1237)), "</radialGradient>")));
}, 3, "", true);
SO_34 = 540D;
BY0_35 = 104D;
BM_36 = 22D;
shore_37 = Fn((V _arrowThis1248, int _argc1241, V y_1247, V _a1244, V _a1245, V _a1246, V[] _rest1242) => {
return ((V)((GeN(y_1247, 100D) ? ((SO_34 + (0.95 * (ToNum(y_1247) - 100D))) - ((0.0009 * (ToNum(y_1247) - 100D)) * (ToNum(y_1247) - 100D))) : (SO_34 - ((100D - ToNum(y_1247)) * 2.4)))));
}, 1, "", true);
PIER_38 = Lit(ref _sh[11], _ln[11], ((V)(226D)), ((V)(248D)), ((V)(212D)), ((V)(258D)), ((V)(742D)), ((V)(828D)), ((V)(7D)));
SetC(PIER_38, "x0", ((V)(Round((ToNum(Call(shore_37, V.Undef, ((V)(237D)))) - 58D)))), ref _ic1004[88]);
FISH_39 = Arr(Lit(ref _sh[12], _ln[12], ((V)(806D)), ((V)(232D)), ((V)(90D))), Lit(ref _sh[13], _ln[13], ((V)(770D)), ((V)(250D)), ((V)(20D))));
B_40 = Lit(ref _sh[14], _ln[14], ((V)("sunny")));
ice_41 = Fn((V _arrowThis1255, int _argc1249, V _a1251, V _a1252, V _a1253, V _a1254, V[] _rest1250) => {
IC[] _ic1256 = _ic;
return ((V)((SEqS(GetC(B_40, "season", ref _ic1256[89]), "snowy") ? 62D : 0D)));
}, 0, "", true);
onPier_42 = Fn((V _arrowThis1265, int _argc1257, V x_1263, V y_1264, V _a1261, V _a1262, V[] _rest1258) => {
IC[] _ic1266 = _ic;
return (((((Ge(x_1263, Add(GetC(PIER_38, "x0", ref _ic1266[90]), ((V)(4D)))) && Le(x_1263, Add(GetC(PIER_38, "xe", ref _ic1266[91]), ((V)(2D))))) && Ge(y_1264, Add(GetC(PIER_38, "y0", ref _ic1266[92]), ((V)(2D))))) && LeN(y_1264, (ToNum(GetC(PIER_38, "y1", ref _ic1266[93])) - 2D))) || (((GtN(x_1263, (ToNum(GetC(PIER_38, "xe", ref _ic1266[94])) - 6D)) && LeN(x_1263, (ToNum(GetC(PIER_38, "xp1", ref _ic1266[95])) - 6D))) && Ge(y_1264, Add(GetC(PIER_38, "py0", ref _ic1266[96]), ((V)(4D))))) && LeN(y_1264, (ToNum(GetC(PIER_38, "py1", ref _ic1266[97])) - 4D)))) ? V.True : V.False);
}, 2, "", true);
inSea_43 = Fn((V _arrowThis1275, int _argc1267, V x_1273, V y_1274, V _a1271, V _a1272, V[] _rest1268) => {
return (Gt(x_1273, Add(Call(shore_37, V.Undef, y_1274), Call(ice_41, V.Undef))) ? V.True : V.False);
}, 2, "", true);
wet_44 = Fn((V _arrowThis1284, int _argc1276, V x_1282, V y_1283, V _a1280, V _a1281, V[] _rest1277) => {
return (Call(inSea_43, V.Undef, x_1282, y_1283) is var _t1285 && !Truthy(_t1285) ? _t1285 : (!(Truthy(Call(onPier_42, V.Undef, x_1282, y_1283))) ? V.True : V.False));
}, 2, "", true);
nearPier_45 = Fn((V _arrowThis1294, int _argc1286, V x_1292, V y_1293, V _a1290, V _a1291, V[] _rest1287) => {
IC[] _ic1295 = _ic;
return (((((Ge(x_1292, GetC(PIER_38, "x0", ref _ic1295[98])) && Le(x_1292, GetC(PIER_38, "xe", ref _ic1295[99]))) && GeN(y_1293, (ToNum(GetC(PIER_38, "y0", ref _ic1295[100])) - 8D))) && Le(y_1293, Add(GetC(PIER_38, "y1", ref _ic1295[101]), ((V)(8D))))) || (((GtN(x_1292, (ToNum(GetC(PIER_38, "xe", ref _ic1295[102])) - 6D)) && Le(x_1292, Add(GetC(PIER_38, "xp1", ref _ic1295[103]), ((V)(10D))))) && GeN(y_1293, (ToNum(GetC(PIER_38, "py0", ref _ic1295[104])) - 8D))) && Le(y_1293, Add(GetC(PIER_38, "py1", ref _ic1295[105]), ((V)(8D)))))) ? V.True : V.False);
}, 2, "", true);
polySvg_51 = Fn((V _arrowThis1303, int _argc1296, V L_1302, V _a1299, V _a1300, V _a1301, V[] _rest1297) => {
MC[] _mc1313 = _mc;
return InvokeC(InvokeC(L_1302, "map", ref _mc1313[87], Fn((V _arrowThis1311, int _argc1304, V p_1310, V _a1307, V _a1308, V _a1309, V[] _rest1305) => {
IC[] _ic1312 = _ic;
return Call(P_24, V.Undef, GetC(p_1310, "d", ref _ic1312[106]), GetC(p_1310, "f", ref _ic1312[107]), (!SEqS(GetC(p_1310, "s", ref _ic1312[109]), "none") ? GetC(p_1310, "s", ref _ic1312[108]) : ((V)(""))), GetC(p_1310, "w", ref _ic1312[110]), ((V)((!SEqN(GetC(p_1310, "o", ref _ic1312[112]), 1D) ? string.Concat(" opacity=\"", ToStr(GetC(p_1310, "o", ref _ic1312[111])), "\"") : ""))));
}, 1, "", true)), "join", ref _mc1313[88], ((V)("")));
}, 1, "", true);
textSvg_52 = Fn((V _arrowThis1321, int _argc1314, V t_1320, V _a1317, V _a1318, V _a1319, V[] _rest1315) => {
IC[] _ic1322 = _ic;
return ((V)(string.Concat("<text x=\"", ToStr(Call(f1_10, V.Undef, GetC(t_1320, "x", ref _ic1322[113]))), "\" y=\"", ToStr(Call(f1_10, V.Undef, GetC(t_1320, "y", ref _ic1322[114]))), "\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"", ToStr(GetC(t_1320, "sz", ref _ic1322[115])), "\" fill=\"", ToStr(GetC(t_1320, "f", ref _ic1322[116])), "\">", ToStr(Call(esc_23, V.Undef, GetC(t_1320, "t", ref _ic1322[117]))), "</text>")));
}, 1, "", true);
SKY_53 = Lit(ref _sh[15], _ln[15], Arr(((V)("#68bdf0")), ((V)("#d4f0fb"))), Arr(((V)("#7d8c99")), ((V)("#c4ccd2"))), Arr(((V)("#9cbcd2")), ((V)("#eaf2f6"))));
SEA_54 = Lit(ref _sh[16], _ln[16], Arr(((V)("#b4e6f2")), ((V)("#1f93d2")), ((V)("#3cb8e6")), ((V)("#74e2e2"))), Arr(((V)("#a6b8c0")), ((V)("#285f80")), ((V)("#36809e")), ((V)("#5aa6b2"))), Arr(((V)("#d8eef4")), ((V)("#3f8cbc")), ((V)("#5aaad2")), ((V)("#94d6e6"))));
SAND_55 = Arr(((V)("#d4c09a")), ((V)("#f0cf8a")), ((V)("#f6e8ca")), ((V)("#f4cfbe")), ((V)("#f3dca4")));
NIGHT_56 = ((V)("#0f1a40"));
PIERS_57 = Arr(Lit(ref _sh[17], _ln[17], ((V)("drift")), ((V)("#a8977c")), ((V)("#968670")), ((V)("#6a5c48")), ((V)("#7a6a54")), ((V)("#5e5040")), ((V)(0D))), Lit(ref _sh[18], _ln[18], ((V)("board")), ((V)("#dcb880")), ((V)("#cfa86e")), ((V)("#8a6a3e")), ((V)("#a8804c")), ((V)("#7a5a34")), ((V)("rope"))), Lit(ref _sh[19], _ln[19], ((V)("white")), ((V)("#f4f2ec")), ((V)("#e8e6de")), ((V)("#9aa4b0")), ((V)("#3f7fc8")), ((V)("#e8e6de")), ((V)("white"))), Lit(ref _sh[20], _ln[20], ((V)("teak")), ((V)("#c27a42")), ((V)("#b06a36")), ((V)("#6a3a18")), ((V)("#8a4e24")), ((V)("#5a3418")), ((V)("teak"))), Lit(ref _sh[21], _ln[21], ((V)("marble")), ((V)("#f6f2ea")), ((V)("#ebe4d6")), ((V)("#c9b48a")), ((V)("#e2d6bc")), ((V)("#e2b14a")), ((V)("gold"))));
SHELLK_60 = Arr(Arr(((V)("#ffd2c4")), ((V)("#e8907a"))), Arr(((V)("#fff1d8")), ((V)("#d8b480"))), Arr(((V)("#ffc6dc")), ((V)("#d8708e"))), Arr(((V)("#cfeefb")), ((V)("#6aa8c8"))), Arr(((V)("#ffe9a0")), ((V)("#d8a440"))));
SNOWMEN_63 = Arr(Arr(((V)(210D)), ((V)(286D))), Arr(((V)(120D)), ((V)(214D))));
SetC(GetC(X_8, "ROOMS", ref _ic1004[118]), "beach", Lit(ref _sh[23], _ln[23], ((V)("Beach")), ((V)(LV_15)), ((V)(1D)), ((V)(1D)), ((V)(1D)), Arr(Lit(ref _sh[22], _ln[22], ((V)("L")), ((V)("backyard")), ((V)("BACKYARD")))), Arr(Arr(((V)("")), ((V)(230D)), ((V)(210D))), Arr(((V)("")), ((V)(330D)), ((V)(262D))), Arr(((V)("")), ((V)(170D)), ((V)(300D)))), Arr(Arr(((V)("ball")), ((V)(380D)), ((V)(300D))))), ref _ic1004[119]);
if (!(Truthy(InvokeC(GetC(X_8, "RKEYS", ref _ic1004[120]), "includes", ref _mc1323[89], ((V)("beach")))))) {
PushC(GetC(X_8, "RKEYS", ref _ic1004[121]), ref _mc1323[90], ((V)("beach")));
}
if (Truthy(GetC(X_8, "NAME", ref _ic1004[122]))) {
SetC(GetC(X_8, "NAME", ref _ic1004[123]), "beach", ((V)("BEACH")), ref _ic1004[124]);
}
shell0_65 = GetC(X_8, "shell", ref _ic1004[125]);
AUG_66 = New(GV("WeakMap", ref _ic1004[126]));
BSH_67 = NewObj(0).V;
SetC(X_8, "shell", Fn((V _self1324, int _argc1325, V rk_1331, V sf_1332, V lockOf_1333, V _a1330, V[] _rest1326) => {
MC[] _mc1340 = _mc;
IC[] _ic1338 = _ic;
V sh_1334 = default;
V lk_1335 = default;
V m_1336 = default;
V g_1337 = default;
if (_self1324.IsNullish) _self1324 = GlobalV;
if (SEqS(rk_1331, "beach")) {
return Call(beachShell_68, V.Undef);
}
sh_1334 = Call(shell0_65, V.Undef, rk_1331, sf_1332, lockOf_1333);
if (((!SEqS(rk_1331, "backyard") || !(Truthy(sh_1334))) || !(Truthy(GetC(GV("window", ref _ic1338[127]), "BEACH_GATE", ref _ic1338[128]))))) {
return sh_1334;
}
lk_1335 = (Truthy(lockOf_1333) ? (Call(lockOf_1333, V.Undef, ((V)("beach"))) is var _t1339 && Truthy(_t1339) ? _t1339 : ((V)(0D))) : ((V)(0D)));
m_1336 = InvokeC(AUG_66, "get", ref _mc1340[91], sh_1334);
if (!(Truthy(m_1336))) {
InvokeC(AUG_66, "set", ref _mc1340[92], sh_1334, (m_1336 = NewObj(0).V));
}
if (Truthy(GetK(m_1336, lk_1335))) {
return GetK(m_1336, lk_1335);
}
g_1337 = Call(gate_50, V.Undef, ((V)("R")), lk_1335, ((V)((Truthy(lk_1335) ? JsStrBuf.Begin().S("Lv ").V(lk_1335).S(" \u00b7 BEACH").End() : "BEACH"))));
return SetK(m_1336, lk_1335, Object_assign(NewObj(0).V, sh_1334, Lit(ref _sh[25], _ln[25], InvokeC(GetC(sh_1334, "decor", ref _ic1338[130]), "concat", ref _mc1340[93], GetC(g_1337, "polys", ref _ic1338[129])), InvokeC(GetC(sh_1334, "texts", ref _ic1338[132]), "concat", ref _mc1340[94], GetC(g_1337, "texts", ref _ic1338[131])), InvokeC((GetC(sh_1334, "doors", ref _ic1338[136]) is var _t1341 && Truthy(_t1341) ? _t1341 : Arr()), "concat", ref _mc1340[95], Arr(Lit(ref _sh[24], _ln[24], ((V)("g-beach")), ((V)("beach")), GetC(g_1337, "hit", ref _ic1338[133]), GetC(g_1337, "spawn", ref _ic1338[134]), GetC(g_1337, "walk", ref _ic1338[135]), lk_1335))))));
return default;
}, 3, "", false), ref _ic1004[137]);
SetC(GV("window", ref _ic1004[140]), "Beach", Lit(ref _sh[26], _ln[26], ((V)(LV_15)), PIER_38, FISH_39, shore_37, onPier_42, inSea_43, wet_44, clamp_46, randSand_47, randSea_48, itemX_49, nearPier_45, scene_58, thumb_59, props_64, shellSvg_61, SHELLK_60, gate_50, WY_16, rng_19, Fn((V _arrowThis1349, int _argc1342, V s_1348, V _a1345, V _a1346, V _a1347, V[] _rest1343) => {
IC[] _ic1351 = _ic;
SetC(B_40, "season", (s_1348 is var _t1350 && Truthy(_t1350) ? _t1350 : ((V)("sunny"))), ref _ic1351[138]);
return default;
}, 1, "setSeason", true), Fn((V _arrowThis1358, int _argc1352, V _a1354, V _a1355, V _a1356, V _a1357, V[] _rest1353) => {
IC[] _ic1359 = _ic;
return GetC(B_40, "season", ref _ic1359[139]);
}, 0, "season", true), ice_41, ((V)(1D))), ref _ic1004[141]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
