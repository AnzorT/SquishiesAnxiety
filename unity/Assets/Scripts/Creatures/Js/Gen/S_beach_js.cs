// beach.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_beach_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("<", "g");
        static readonly System.Text.RegularExpressions.Regex RX1 = JsRegExp.Compile("\"", "g");
        static readonly System.Text.RegularExpressions.Regex RX2 = JsRegExp.Compile("&", "g");
        // WY (beach.js:6), called directly
        static double H163(double y_164) { return ((652D + (1.235 * (y_164 - 100D))) / 652D); }
        // n3 (beach.js:11), called directly
        static double H363(double v_364) { return (Round((v_364 * 1000D)) / 1000D); }
        static readonly IC[] _ic = new IC[225];
        public static void Run()
        {
Call(Named(boot_978 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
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
V L_80 = default;
if (_self69.IsNullish) _self69 = GlobalV;
o_79 = (o_79 is var _t81 && Truthy(_t81) ? _t81 : NewObj(0).V);
y_77 = ((V)(Max(BY0_35, Min(ToNum(GetC(X_8, "FY1", ref _ic[0])), ToNum(y_77)))));
L_80 = Add(InvokeC(X_8, "edge", ref _ic[1], y_77), ((V)((m_78.IsNullish ? BM_36 : Min(ToNum(m_78), BM_36)))));
if (Truthy((Call(nearPier_45, V.Undef, x_76, y_77) is var _t82 && !Truthy(_t82) ? _t82 : (GtN(x_76, (ToNum(Call(shore_37, V.Undef, y_77)) - 24D)) ? V.True : V.False)))) {
if (GtN(x_76, (ToNum(GetC(PIER_38, "xe", ref _ic[2])) - 6D))) {
return new Tup(((V)(Min((ToNum(GetC(PIER_38, "xp1", ref _ic[3])) - 10D), ToNum(x_76)))), ((V)(Max(ToNum(Add(GetC(PIER_38, "py0", ref _ic[4]), ((V)(6D)))), Min((ToNum(GetC(PIER_38, "py1", ref _ic[5])) - 6D), ToNum(y_77))))));
}
return new Tup(((V)(Max(ToNum(Add(GetC(PIER_38, "x0", ref _ic[6]), ((V)(8D)))), ToNum(x_76)))), ((V)(Max(ToNum(Add(GetC(PIER_38, "y0", ref _ic[7]), ((V)(4D)))), Min((ToNum(GetC(PIER_38, "y1", ref _ic[8])) - 4D), ToNum(y_77))))));
}
if (Truthy(GetC(o_79, "sea", ref _ic[9]))) {
double xs_83 = 0;
xs_83 = Min(834D, ToNum(x_76));
if (Gt(((V)(xs_83)), Add(Add(Call(shore_37, V.Undef, y_77), Call(ice_41, V.Undef)), ((V)(10D))))) {
V yy_84 = default;
yy_84 = y_77;
if (((Gt(((V)(xs_83)), GetC(PIER_38, "x0", ref _ic[10])) && GtN(yy_84, (ToNum(GetC(PIER_38, "py0", ref _ic[11])) - 16D))) && Lt(yy_84, Add(GetC(PIER_38, "py1", ref _ic[12]), ((V)(12D)))))) {
yy_84 = (LtN(yy_84, (ToNum(Add(GetC(PIER_38, "py0", ref _ic[15]), GetC(PIER_38, "py1", ref _ic[16]))) / 2D)) ? ((V)((ToNum(GetC(PIER_38, "py0", ref _ic[13])) - 16D))) : Add(GetC(PIER_38, "py1", ref _ic[14]), ((V)(12D))));
}
return new Tup(((V)(xs_83)), ((V)(Max(BY0_35, Min(ToNum(GetC(X_8, "FY1", ref _ic[17])), ToNum(yy_84))))));
}
}
return new Tup(((V)(Max(ToNum(L_80), Min((ToNum(Add(Call(shore_37, V.Undef, y_77), Call(ice_41, V.Undef))) - 18D), ToNum(x_76))))), y_77);
return default;
}, 4, "clamp", false);
randSand_47 = FnTup((V _self85, int _argc86, V R_92, V _a89, V _a90, V _a91, V[] _rest87) => {
double y_93 = 0;
V a_94 = default;
double b_95 = 0;
if (_self85.IsNullish) _self85 = GlobalV;
R_92 = (R_92 is var _t96 && Truthy(_t96) ? _t96 : GetC(G("Math"), "random", ref _ic[18]));
y_93 = (118D + (ToNum(Call(R_92, V.Undef)) * (ToNum(GetC(X_8, "FY1", ref _ic[19])) - 118D)));
a_94 = Add(InvokeC(X_8, "edge", ref _ic[20], ((V)(y_93))), ((V)(40D)));
b_95 = (ToNum(Add(Call(shore_37, V.Undef, ((V)(y_93))), Call(ice_41, V.Undef))) - 40D);
return new Tup(Add(a_94, ((V)((ToNum(Call(R_92, V.Undef)) * Max(10D, (b_95 - ToNum(a_94))))))), ((V)(y_93)));
return default;
}, 1, "randSand", false);
randSea_48 = FnTup((V _self97, int _argc98, V R_104, V _a101, V _a102, V _a103, V[] _rest99) => {
if (_self97.IsNullish) _self97 = GlobalV;
R_104 = (R_104 is var _t105 && Truthy(_t105) ? _t105 : GetC(G("Math"), "random", ref _ic[21]));
{
double i_106 = 0;
i_106 = 0D;
while (true) {
if (!((i_106 < 20D))) break;
double y_108 = 0;
V a_109 = default;
double b_110 = 0;
y_108 = (140D + (ToNum(Call(R_104, V.Undef)) * (ToNum(GetC(X_8, "FY1", ref _ic[22])) - 140D)));
if (((y_108 > (ToNum(GetC(PIER_38, "py0", ref _ic[23])) - 16D)) && Lt(((V)(y_108)), Add(GetC(PIER_38, "py1", ref _ic[24]), ((V)(12D)))))) {
goto _cont107;
}
a_109 = Add(Add(Call(shore_37, V.Undef, ((V)(y_108))), Call(ice_41, V.Undef)), ((V)(34D)));
b_110 = 826D;
if (((b_110 - ToNum(a_109)) < 20D)) {
goto _cont107;
}
return new Tup(Add(a_109, ((V)((ToNum(Call(R_104, V.Undef)) * (b_110 - ToNum(a_109)))))), ((V)(y_108)));
_cont107: ;
i_106++;
}
}
return new Tup(((V)(760D)), ((V)(300D)));
return default;
}, 1, "randSea", false);
itemX_49 = Fn((V _self111, int _argc112, V x_118, V y_119, V hx_120, V sea_121, V[] _rest113) => {
V s_122 = default;
if (_self111.IsNullish) _self111 = GlobalV;
s_122 = Add(Call(shore_37, V.Undef, y_119), Call(ice_41, V.Undef));
if (Truthy(sea_121)) {
return ((V)(Max(ToNum(Add(Add(s_122, hx_120), ((V)(8D)))), Min((VW_13 - 14D), ToNum(x_118)))));
}
return ((V)(Min(((ToNum(s_122) - (ToNum(hx_120) * 0.6)) - 6D), ToNum(x_118))));
return default;
}, 4, "itemX", false);
gate_50 = Fn((V _self123, int _argc124, V s_130, V lk_131, V lab_132, V _a129, V[] _rest125) => {
double t0_133 = 0;
double t1_134 = 0;
V M_135 = default;
V Q_136 = default;
V Ln_137 = default;
V W_138 = default;
V WL_139 = default;
V WD_140 = default;
V o_141 = default;
V T_142 = default;
Tup top_143 = default;
double w_144 = 0;
double h_145 = 0;
V cx_146 = default;
double cy_147 = 0;
V ny_148 = default;
V hit_149 = default;
double tm_150 = 0;
double y_151 = 0;
V ex_152 = default;
if (_self123.IsNullish) _self123 = GlobalV;
t0_133 = 0.42;
t1_134 = 0.66;
M_135 = FnTup((V _arrowThis161, int _argc153, V u_159, V v_160, V _a157, V _a158, V[] _rest154) => {
Tup p_162 = default;
p_162 = CallT(sideB_17, V.Undef, s_130, ((V)((t0_133 + ((t1_134 - t0_133) * ToNum(u_159))))));
return new Tup(p_162.Get(0), ((V)((ToNum(p_162.Get(1)) - ((72D * H163(ToNum(p_162.Get(1)))) * ToNum(v_160))))));
return default;
}, 2, "", true);
Q_136 = Fn((V _arrowThis172, int _argc165, V pts_171, V _a168, V _a169, V _a170, V[] _rest166) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_171, "map", ref _ic[25], Fn((V _arrowThis180, int _argc173, V q_179, V _a176, V _a177, V _a178, V[] _rest174) => {
Tup p_181 = default;
p_181 = CallT(M_135, V.Undef, GetIdx(q_179, 0D), GetIdx(q_179, 1D));
return ((V)(JsStrBuf.Begin().V(Call(f1_10, V.Undef, p_181.Get(0))).S(" ").V(Call(f1_10, V.Undef, p_181.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[26], ((V)("L")))).S("Z").End()));
}, 1, "", true);
Ln_137 = Fn((V _arrowThis190, int _argc182, V a_188, V b_189, V _a186, V _a187, V[] _rest183) => {
Tup p_191 = default;
Tup q_192 = default;
p_191 = CallT(M_135, V.Undef, GetIdx(a_188, 0D), GetIdx(a_188, 1D));
q_192 = CallT(M_135, V.Undef, GetIdx(b_189, 0D), GetIdx(b_189, 1D));
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_10, V.Undef, p_191.Get(0))).S(" ").V(Call(f1_10, V.Undef, p_191.Get(1))).S("L").V(Call(f1_10, V.Undef, q_192.Get(0))).S(" ").V(Call(f1_10, V.Undef, q_192.Get(1))).End()));
return default;
}, 2, "", true);
W_138 = ((V)("#b8804a"));
WL_139 = ((V)("#d49a60"));
WD_140 = ((V)("#5e3c1c"));
o_141 = Arr();
T_142 = Arr();
InvokeC(o_141, "push", ref _ic[27], Call(pd_22, V.Undef, Call(Q_136, V.Undef, Arr(Arr(((V)((-0.2))), ((V)(0.02))), Arr(((V)(1.2)), ((V)(0.02))), Arr(((V)(1.2)), ((V)((-0.08)))), Arr(((V)((-0.2))), ((V)((-0.08)))))), ((V)("#2a1608")), ((V)(0D)), ((V)(0D)), ((V)(0.16))));
InvokeC(Arr(Arr(((V)((-0.07))), ((V)(0.05))), Arr(((V)(0.95)), ((V)(1.07)))), "forEach", ref _ic[29], Fn((V _arrowThis204, int _argc193, V _a195, V _a196, V _a197, V _a198, V[] _rest194) => {
V a_201 = default;
V b_203 = default;
{ V _t199 = ListOf(_a195);
{ V _t200 = GetIdx(_t199, 0D);
a_201 = _t200; }
{ V _t202 = GetIdx(_t199, 1D);
b_203 = _t202; }
}
InvokeC(o_141, "push", ref _ic[28], Call(pd_22, V.Undef, Call(Q_136, V.Undef, Arr(Arr(a_201, ((V)(0D))), Arr(b_203, ((V)(0D))), Arr(b_203, ((V)(1.2))), Arr(a_201, ((V)(1.2))))), W_138, WD_140, ((V)(1.5))), Call(pd_22, V.Undef, Call(Ln_137, V.Undef, Arr(Add(a_201, ((V)(0.04))), ((V)(0.05))), Arr(Add(a_201, ((V)(0.04))), ((V)(1.15)))), ((V)("none")), WL_139, ((V)(1.2)), ((V)(0.8))));
return default;
}, 1, "", true));
InvokeC(o_141, "push", ref _ic[30], Call(pd_22, V.Undef, Call(Q_136, V.Undef, Arr(Arr(((V)((-0.18))), ((V)(1.1))), Arr(((V)(1.18)), ((V)(1.1))), Arr(((V)(1.18)), ((V)(1.26))), Arr(((V)((-0.18))), ((V)(1.26))))), WL_139, WD_140, ((V)(1.5))), Call(pd_22, V.Undef, Call(Ln_137, V.Undef, Arr(((V)((-0.14))), ((V)(1.16))), Arr(((V)(1.14)), ((V)(1.16)))), ((V)("none")), ((V)("#f0c48a")), ((V)(1D)), ((V)(0.7))));
if (Truthy(lk_131)) {
Tup m_205 = default;
InvokeC(Arr(Arr(((V)(0.16)), ((V)(0.3))), Arr(((V)(0.5)), ((V)(0.64))), Arr(((V)(0.78)), ((V)(0.9)))), "forEach", ref _ic[32], Fn((V _arrowThis218, int _argc206, V _a208, V i_212, V _a210, V _a211, V[] _rest207) => {
V a_215 = default;
V b_217 = default;
{ V _t213 = ListOf(_a208);
{ V _t214 = GetIdx(_t213, 0D);
a_215 = _t214; }
{ V _t216 = GetIdx(_t213, 1D);
b_217 = _t216; }
}
return InvokeC(o_141, "push", ref _ic[31], Call(pd_22, V.Undef, Call(Q_136, V.Undef, Arr(Arr(((V)((-0.04))), a_215), Arr(((V)(1.04)), ((V)((ToNum(b_217) - 0.02)))), Arr(((V)(1.04)), Add(b_217, ((V)(0.1)))), Arr(((V)((-0.04))), Add(a_215, ((V)(0.12)))))), ((V)((NumTruthy((ToNum(i_212) % 2D)) ? "#a07a50" : "#b08a5e"))), ((V)("#6b4a2a")), ((V)(1D))));
}, 2, "", true));
m_205 = CallT(M_135, V.Undef, ((V)(0.5)), ((V)(0.56)));
InvokeC(o_141, "push", ref _ic[33], Call(pd_22, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_10, V.Undef, ((V)((ToNum(m_205.Get(0)) - 4D))))).S(" ").V(Call(f1_10, V.Undef, ((V)((ToNum(m_205.Get(1)) - 2D))))).S("V").V(Call(f1_10, V.Undef, ((V)((ToNum(m_205.Get(1)) - 6D))))).S("a4 4 0 0 1 8 0V").V(Call(f1_10, V.Undef, ((V)((ToNum(m_205.Get(1)) - 2D))))).End())), ((V)("none")), ((V)("#5a5450")), ((V)(2.2))), Call(pd_22, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(m_205.Get(0)) - 6.5))), ((V)((ToNum(m_205.Get(1)) - 2D))), ((V)(13D)), ((V)(10.5)), ((V)(2.5))), ((V)("#ffd66b")), ((V)("#a87a1a")), ((V)(1D))), Call(pd_22, V.Undef, Call(circ_28, V.Undef, m_205.Get(0), Add(m_205.Get(1), ((V)(3.2))), ((V)(1.5))), ((V)("#7a5a10"))));
} else {
Tup a_219 = default;
Tup b_220 = default;
Tup c_221 = default;
a_219 = CallT(M_135, V.Undef, ((V)(0D)), ((V)(0.42)));
b_220 = CallT(M_135, V.Undef, ((V)(1D)), ((V)(0.42)));
c_221 = CallT(M_135, V.Undef, ((V)(0.5)), ((V)(0.3)));
InvokeC(o_141, "push", ref _ic[34], Call(pd_22, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_10, V.Undef, a_219.Get(0))).S(" ").V(Call(f1_10, V.Undef, a_219.Get(1))).S("Q").V(Call(f1_10, V.Undef, c_221.Get(0))).S(" ").V(Call(f1_10, V.Undef, Add(c_221.Get(1), ((V)(6D))))).S(" ").V(Call(f1_10, V.Undef, b_220.Get(0))).S(" ").V(Call(f1_10, V.Undef, b_220.Get(1))).End())), ((V)("none")), ((V)("#e8d2a0")), ((V)(2.4))));
InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "forEach", ref _ic[36], Fn((V _arrowThis230, int _argc222, V u_228, V i_229, V _a226, V _a227, V[] _rest223) => {
Tup q_231 = default;
q_231 = CallT(M_135, V.Undef, u_228, ((V)((0.34 - (FdLibm.Sin((ToNum(u_228) * PI_14)) * 0.06)))));
InvokeC(o_141, "push", ref _ic[35], Call(pd_22, V.Undef, Call(ell_29, V.Undef, q_231.Get(0), Add(q_231.Get(1), ((V)(3D))), ((V)(2.6)), ((V)(3.2))), GetK(Arr(((V)("#ffb3a0")), ((V)("#fff1d8")), ((V)("#9fe0e0"))), i_229), ((V)("#8a5a2c")), ((V)(0.8))));
return default;
}, 2, "", true));
}
top_143 = CallT(M_135, V.Undef, ((V)(0.5)), ((V)(1.26)));
w_144 = (16D + (ToNum(GetC(lab_132, "length", ref _ic[37])) * 5.2));
h_145 = 15D;
cx_146 = top_143.Get(0);
cy_147 = (ToNum(top_143.Get(1)) - 14D);
ny_148 = top_143.Get(1);
InvokeC(o_141, "push", ref _ic[38], Call(pd_22, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_10, V.Undef, ((V)((ToNum(cx_146) - (w_144 * 0.3)))))).S(" ").V(Call(f1_10, V.Undef, ((V)((cy_147 - (h_145 / 2D)))))).S("L").V(Call(f1_10, V.Undef, ((V)((ToNum(cx_146) - (w_144 * 0.3)))))).S(" ").V(Call(f1_10, V.Undef, ny_148)).S("M").V(Call(f1_10, V.Undef, Add(cx_146, ((V)((w_144 * 0.3)))))).S(" ").V(Call(f1_10, V.Undef, ((V)((cy_147 - (h_145 / 2D)))))).S("L").V(Call(f1_10, V.Undef, Add(cx_146, ((V)((w_144 * 0.3)))))).S(" ").V(Call(f1_10, V.Undef, ny_148)).End())), ((V)("none")), ((V)("#6b4426")), ((V)(1.2))));
InvokeC(o_141, "push", ref _ic[39], Call(pd_22, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(cx_146) - (w_144 / 2D)))), ((V)(((cy_147 - (h_145 / 2D)) + 1.6))), ((V)(w_144)), ((V)(h_145)), ((V)(3D))), ((V)("rgba(60,30,10,0.28)"))), Call(pd_22, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(cx_146) - (w_144 / 2D)))), ((V)((cy_147 - (h_145 / 2D)))), ((V)(w_144)), ((V)(h_145)), ((V)(3D))), ((V)((Truthy(lk_131) ? "#c9b896" : "#fff2cf"))), ((V)((Truthy(lk_131) ? "#7d6248" : "#8a5a2c"))), ((V)(1.8))));
if (!(Truthy(lk_131))) {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[41], Fn((V _arrowThis239, int _argc232, V sg_238, V _a235, V _a236, V _a237, V[] _rest233) => {
return InvokeC(o_141, "push", ref _ic[40], Call(pd_22, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_10, V.Undef, ((V)((ToNum(Add(cx_146, ((V)((ToNum(sg_238) * ((w_144 / 2D) - 6D)))))) - 3D))))).S(" ").V(Call(f1_10, V.Undef, ((V)(cy_147)))).S("q1.5 -2.4 3 0t3 0").End())), ((V)("none")), ((V)("#3fa8d8")), ((V)(1.2))));
}, 1, "", true));
}
InvokeC(T_142, "push", ref _ic[42], NewObj(5).Put("x", cx_146).Put("y", ((V)((cy_147 + 3.6)))).Put("t", lab_132).Put("f", ((V)((Truthy(lk_131) ? "#b23a2e" : "#5b3418")))).Put("sz", ((V)(8.8))).V);
hit_149 = Add(Call(Q_136, V.Undef, Arr(Arr(((V)((-0.24))), ((V)((-0.04)))), Arr(((V)(1.24)), ((V)((-0.04)))), Arr(((V)(1.24)), ((V)(1.5))), Arr(((V)((-0.24))), ((V)(1.5))))), Call(rr_30, V.Undef, ((V)(((ToNum(cx_146) - (w_144 / 2D)) - 2D))), ((V)(((cy_147 - (h_145 / 2D)) - 2D))), ((V)((w_144 + 4D))), ((V)((h_145 + 4D))), ((V)(3D))));
tm_150 = ((t0_133 + t1_134) / 2D);
y_151 = Max(ToNum(Add(GetC(X_8, "FY0", ref _ic[43]), ((V)(6D)))), ((100D + (162D * tm_150)) + 10D));
ex_152 = Add(InvokeC(X_8, "edge", ref _ic[44], ((V)(y_151))), ((V)(30D)));
return NewObj(5).Put("polys", o_141).Put("texts", T_142).Put("hit", hit_149).Put("spawn", Arr((SEqS(s_130, "L") ? ex_152 : ((V)((VW_13 - ToNum(ex_152))))), ((V)(y_151)))).Put("walk", Arr((SEqS(s_130, "L") ? Add(ex_152, ((V)(90D))) : ((V)(((VW_13 - ToNum(ex_152)) - 90D)))), ((V)((y_151 + 10D))))).V;
return default;
}, 3, "gate", false);
scene_58 = Fn((V _self240, int _argc241, V o_247, V _a244, V _a245, V _a246, V[] _rest242) => {
V sea_248 = default;
V nt_249 = default;
double st_250 = 0;
double pt_251 = 0;
double lt_252 = 0;
V rainy_253 = default;
V snowy_254 = default;
V sunny_255 = default;
V R_256 = default;
V NM_257 = default;
double icew_258 = 0;
double spd_259 = 0;
V sk_260 = default;
V SC_261 = default;
V sand_262 = default;
V sandD_263 = default;
V sandL_264 = default;
V wetC_265 = default;
V SH_266 = default;
V shoreD_267 = default;
V shoreOff_268 = default;
V seaPoly_269 = default;
V sandPoly_270 = default;
V d_271 = default;
JsStrBuf s_272 = null;
V cloud_273 = default;
double CL_274 = 0;
V cc_275 = default;
double NCR_276 = 0;
V Rt_277 = default;
double fo_278 = 0;
double fd_279 = 0;
V palm_280 = default;
V DF_281 = default;
V g_282 = default;
V PR_283 = default;
V X0_284 = default;
V Y0_285 = default;
V Y1_286 = default;
V XE_287 = default;
V Q0_288 = default;
V Q1_289 = default;
V XP_290 = default;
V FC_291 = default;
V pa_292 = default;
V pb_293 = default;
V pe_294 = default;
V pf_295 = default;
V pp_296 = default;
JsStrBuf pl_297 = null;
V railPosts_298 = default;
V glow_299 = default;
if (_self240.IsNullish) _self240 = GlobalV;
o_247 = (o_247 is var _t300 && Truthy(_t300) ? _t300 : NewObj(0).V);
sea_248 = (Truthy(GetK(SKY_53, GetC(o_247, "season", ref _ic[46]))) ? GetC(o_247, "season", ref _ic[45]) : ((V)("sunny")));
nt_249 = (!(!(Truthy(GetC(o_247, "night", ref _ic[47])))) ? V.True : V.False);
st_250 = Max(1D, Min(5D, ToNum((GetC(o_247, "sand", ref _ic[48]) is var _t301 && Truthy(_t301) ? _t301 : ((V)(1D))))));
pt_251 = Max(1D, Min(5D, ToNum((GetC(o_247, "pier", ref _ic[49]) is var _t302 && Truthy(_t302) ? _t302 : ((V)(1D))))));
lt_252 = Max(0D, Min(5D, ToNum((GetC(o_247, "light", ref _ic[50]) is var _t303 && Truthy(_t303) ? _t303 : ((V)(0D))))));
rainy_253 = (SEqS(sea_248, "rainy") ? V.True : V.False);
snowy_254 = (SEqS(sea_248, "snowy") ? V.True : V.False);
sunny_255 = (SEqS(sea_248, "sunny") ? V.True : V.False);
R_256 = Call(rng_19, V.Undef, ((V)(JsStrBuf.Begin().S("beach").V(sea_248).N(st_250).N(pt_251).End())));
NM_257 = Fn((V _arrowThis312, int _argc304, V c_310, V k_311, V _a308, V _a309, V[] _rest305) => {
return (Truthy(nt_249) ? Call(mix_11, V.Undef, c_310, NIGHT_56, k_311) : c_310);
}, 2, "", true);
icew_258 = (Truthy(snowy_254) ? 62D : 0D);
spd_259 = (Truthy(rainy_253) ? 0.62 : (Truthy(snowy_254) ? 1.8 : 1D));
sk_260 = InvokeC(GetK(SKY_53, sea_248), "map", ref _ic[51], Fn((V _arrowThis321, int _argc313, V c_319, V i_320, V _a317, V _a318, V[] _rest314) => {
return Call(NM_257, V.Undef, c_319, ((V)((Truthy(i_320) ? 0.72 : 0.82))));
}, 2, "", true));
SC_261 = InvokeC(GetK(SEA_54, sea_248), "map", ref _ic[52], Fn((V _arrowThis329, int _argc322, V c_328, V _a325, V _a326, V _a327, V[] _rest323) => {
return Call(NM_257, V.Undef, c_328, ((V)(0.62)));
}, 1, "", true));
sand_262 = GetIdx(SAND_55, (st_250 - 1D));
if (Truthy(rainy_253)) {
sand_262 = Call(mix_11, V.Undef, sand_262, ((V)("#8a7a5c")), ((V)(0.22)));
}
if (Truthy(snowy_254)) {
sand_262 = Call(mix_11, V.Undef, sand_262, ((V)("#e6ecf0")), ((V)(0.3)));
}
sand_262 = Call(NM_257, V.Undef, sand_262, ((V)(0.5)));
sandD_263 = Call(shade_12, V.Undef, sand_262, ((V)(0.86)));
sandL_264 = Call(mix_11, V.Undef, sand_262, ((V)("#ffffff")), ((V)(0.25)));
wetC_265 = Call(mix_11, V.Undef, sand_262, ((V)((Truthy(rainy_253) ? "#5a4a30" : "#8a6a3a"))), ((V)(0.32)));
SH_266 = Call(rep_20, V.Undef, ((V)(36D)), FnTup((V _arrowThis337, int _argc330, V i_336, V _a333, V _a334, V _a335, V[] _rest331) => {
double y_338 = 0;
y_338 = (54D + (((393D - 54D) * ToNum(i_336)) / 35D));
return new Tup(Call(shore_37, V.Undef, ((V)(y_338))), ((V)(y_338)));
return default;
}, 1, "", true));
shoreD_267 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(SH_266, "map", ref _ic[53], Fn((V _arrowThis346, int _argc339, V q_345, V _a342, V _a343, V _a344, V[] _rest340) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_10, V.Undef, GetIdx(q_345, 0D))).S(" ").V(Call(f1_10, V.Undef, GetIdx(q_345, 1D))).End()));
}, 1, "", true)), "join", ref _ic[54], ((V)("L")))).End()));
shoreOff_268 = Fn((V _arrowThis354, int _argc347, V dx_353, V _a350, V _a351, V _a352, V[] _rest348) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(SH_266, "map", ref _ic[55], Fn((V _arrowThis362, int _argc355, V q_361, V _a358, V _a359, V _a360, V[] _rest356) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_10, V.Undef, Add(GetIdx(q_361, 0D), ((V)((ToNum(dx_353) * H163(Max(100D, ToNum(GetIdx(q_361, 1D)))))))))).S(" ").V(Call(f1_10, V.Undef, GetIdx(q_361, 1D))).End()));
}, 1, "", true)), "join", ref _ic[56], ((V)("L")))).End()));
}, 1, "", true);
seaPoly_269 = ((V)(JsStrBuf.Begin().V(shoreD_267).S("L870 393L870 54Z").End()));
sandPoly_270 = ((V)(JsStrBuf.Begin().S("M-20 54").V(InvokeC(shoreD_267, "replace", ref _ic[57], ((V)("M")), ((V)("L")))).S("L-20 400Z").End()));
d_271 = ((V)(JsStrBuf.Begin().V(Add(Add(Add(Add(Add(Add(Add(Call(LG_32, V.Undef, ((V)("bzSky")), Arr(Arr(((V)(0D)), GetIdx(sk_260, 0D)), Arr(((V)(1D)), GetIdx(sk_260, 1D))), ((V)("x1=\"0\" y1=\"-60\" x2=\"0\" y2=\"60\" gradientUnits=\"userSpaceOnUse\""))), Call(LG_32, V.Undef, ((V)("bzSea")), Arr(Arr(((V)(0D)), GetIdx(SC_261, 0D)), Arr(((V)(0.12)), GetIdx(SC_261, 1D)), Arr(((V)(0.55)), GetIdx(SC_261, 2D)), Arr(((V)(1D)), Call(mix_11, V.Undef, GetIdx(SC_261, 2D), GetIdx(SC_261, 3D), ((V)(0.4))))), ((V)("x1=\"0\" y1=\"54\" x2=\"0\" y2=\"393\" gradientUnits=\"userSpaceOnUse\"")))), Call(LG_32, V.Undef, ((V)("bzSand")), Arr(Arr(((V)(0D)), Call(mix_11, V.Undef, sand_262, GetIdx(sk_260, 1D), ((V)(0.25)))), Arr(((V)(0.25)), sand_262), Arr(((V)(1D)), Call(mix_11, V.Undef, sand_262, ((V)("#ffffff")), ((V)((Truthy(nt_249) ? 0D : 0.12)))))), ((V)("x1=\"0\" y1=\"54\" x2=\"0\" y2=\"393\" gradientUnits=\"userSpaceOnUse\"")))), Call(LG_32, V.Undef, ((V)("bzDune")), Arr(Arr(((V)(0D)), Call(mix_11, V.Undef, sandL_264, ((V)("#ffffff")), ((V)(0.1)))), Arr(((V)(0.55)), sand_262), Arr(((V)(1D)), sandD_263)), ((V)("x1=\"0\" y1=\"10\" x2=\"0\" y2=\"120\" gradientUnits=\"userSpaceOnUse\"")))), Call(LG_32, V.Undef, ((V)("bzDune2")), Arr(Arr(((V)(0D)), Call(mix_11, V.Undef, sand_262, GetIdx(sk_260, 1D), ((V)(0.45)))), Arr(((V)(1D)), Call(mix_11, V.Undef, sand_262, GetIdx(sk_260, 1D), ((V)(0.2))))))), Call(RG_33, V.Undef, ((V)("bzGlow")), Arr(Arr(((V)(0D)), ((V)("#fff2b0")), ((V)(0.85))), Arr(((V)(0.4)), ((V)("#ffd88a")), ((V)(0.35))), Arr(((V)(1D)), ((V)("#ffd88a")), ((V)(0D)))))), Call(RG_33, V.Undef, ((V)("bzSun")), Arr(Arr(((V)(0D)), ((V)("#fffbe0")), ((V)(0.95))), Arr(((V)(0.5)), ((V)("#fff1a8")), ((V)(0.4))), Arr(((V)(1D)), ((V)("#fff1a8")), ((V)(0D)))))), Call(RG_33, V.Undef, ((V)("bzCyan")), Arr(Arr(((V)(0D)), ((V)("#bffcff")), ((V)(0.9))), Arr(((V)(0.45)), ((V)("#4fe0f0")), ((V)(0.35))), Arr(((V)(1D)), ((V)("#4fe0f0")), ((V)(0D))))))).S(string.Concat("<clipPath id=\"bzSeaC\"><path d=\"", ToStr(seaPoly_269), "\"/></clipPath><clipPath id=\"bzSandC\"><path d=\"", ToStr(sandPoly_270), "\"/></clipPath>")).S(string.Concat("<filter id=\"bzB3\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"3\"/></filter><filter id=\"bzB8\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"8\"/></filter>", "")).S(string.Concat("<pattern id=\"bzWv\" width=\"54\" height=\"22\" patternUnits=\"userSpaceOnUse\"><path d=\"M4 6q6-4 12 0t12 0M30 17q6-4 12 0\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.3\" stroke-linecap=\"round\"/><animateTransform attributeName=\"patternTransform\" type=\"translate\" values=\"0 0;-54 22\" dur=\"", NumStr(H363((14D * spd_259))), "s\" repeatCount=\"indefinite\"/></pattern>")).S(string.Concat("<pattern id=\"bzWv2\" width=\"90\" height=\"34\" patternUnits=\"userSpaceOnUse\"><path d=\"M8 10q9-5 18 0t18 0M52 26q8-4 16 0\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.8\" stroke-linecap=\"round\"/><animateTransform attributeName=\"patternTransform\" type=\"translate\" values=\"0 0;-90 34\" dur=\"", NumStr(H363((21D * spd_259))), "s\" repeatCount=\"indefinite\"/></pattern>")).End()));
s_272 = new JsStrBuf("");
s_272.S(string.Concat("<rect x=\"-20\" y=\"-70\" width=\"900\" height=\"140\" fill=\"url(#bzSky)\"/>", ""));
if (Truthy(nt_249)) {
V Rs_365 = default;
Rs_365 = Call(rng_19, V.Undef, ((V)("stars")));
s_272.V(InvokeC(Call(rep_20, V.Undef, ((V)(46D)), Fn((V _arrowThis373, int _argc366, V i_372, V _a369, V _a370, V _a371, V[] _rest367) => {
double x_374 = 0;
double y_375 = 0;
double r_376 = 0;
double dd_377 = 0;
x_374 = (ToNum(Call(Rs_365, V.Undef)) * 860D);
y_375 = ((-48D) + (ToNum(Call(Rs_365, V.Undef)) * 96D));
r_376 = (0.6 + (ToNum(Call(Rs_365, V.Undef)) * 1.1));
dd_377 = (1.6 + (ToNum(Call(Rs_365, V.Undef)) * 2.4));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_10, V.Undef, ((V)(x_374)))), "\" cy=\"", ToStr(Call(f1_10, V.Undef, ((V)(y_375)))), "\" r=\"", ToStr(Call(f1_10, V.Undef, ((V)(r_376)))), "\" fill=\"#fffbe6\">", ToStr(Call(AN_26, V.Undef, ((V)("opacity")), ((V)("1;0.25;1")), ((V)(dd_377)), ((V)(((-ToNum(Call(Rs_365, V.Undef))) * dd_377))))), "</circle>")));
return default;
}, 1, "", true)), "join", ref _ic[58], ((V)(""))));
s_272.S(string.Concat("<circle cx=\"620\" cy=\"-16\" r=\"46\" fill=\"url(#bzSun)\" opacity=\"0.5\"/>", "")).V(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(620D)), ((V)((-16D))), ((V)(17D))), ((V)("#fff8dc")))).V(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(628D)), ((V)((-21D))), ((V)(15D))), GetIdx(sk_260, 0D))).V(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(612D)), ((V)((-12D))), ((V)(2.4))), ((V)("#efe6c4")), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.7\""))));
} else {
if (!(Truthy(rainy_253))) {
s_272.S(string.Concat("<circle cx=\"630\" cy=\"-22\" r=\"60\" fill=\"url(#bzSun)\"/>", "")).V(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(630D)), ((V)((-22D))), ((V)(19D))), ((V)((Truthy(snowy_254) ? "#fffdf2" : "#fff4b8"))), ((V)("#ffe07a")), ((V)(1.4))));
}
}
cloud_273 = Fn((V _arrowThis389, int _argc378, V x_384, V y_385, V k_386, V c_387, V[] _rest379) => {
V op_388 = default;
op_388 = (_argc378 > 4 ? _rest379[0] : V.Undef);
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(f1_10, V.Undef, x_384)), " ", ToStr(Call(f1_10, V.Undef, y_385)), ") scale(", NumStr(H363(ToNum(k_386))), ")\" opacity=\"", ToStr(op_388), "\">", ToStr(Call(P_24, V.Undef, ((V)("M-34 8C-46 8-48-6-36-8C-36-22-16-26-8-16C-2-30 22-28 24-12C40-14 44 6 30 8Z")), c_387, Call(mix_11, V.Undef, c_387, ((V)("#7a9ab0")), ((V)(0.35))), ((V)(1.2)))), ToStr(Call(P_24, V.Undef, ((V)("M-28 2C-24-6-14-6-10-2")), ((V)("none")), ((V)("#ffffff")), ((V)(1.4)), ((V)(" opacity=\"0.7\"")))), "</g>")));
}, 5, "", true);
CL_274 = (Truthy(rainy_253) ? 9D : (Truthy(snowy_254) ? 6D : 4D));
cc_275 = (Truthy(rainy_253) ? Call(NM_257, V.Undef, ((V)("#d6dce2")), ((V)(0.6))) : Call(NM_257, V.Undef, ((V)("#ffffff")), ((V)(0.6))));
Call(rep_20, V.Undef, ((V)(CL_274)), Fn((V _arrowThis397, int _argc390, V i_396, V _a393, V _a394, V _a395, V[] _rest391) => {
double y_398 = 0;
double k_399 = 0;
double dur_400 = 0;
double x0_401 = 0;
y_398 = ((-40D) + ((ToNum(i_396) * 23D) % 70D));
k_399 = (0.7 + ((ToNum(i_396) % 3D) * 0.3));
dur_400 = ((90D + (ToNum(i_396) * 23D)) / (Truthy(rainy_253) ? 1.6 : 1D));
x0_401 = (-80D);
s_272.S(string.Concat("<g>", ToStr(Call(AT_25, V.Undef, ((V)("translate")), ((V)(string.Concat(NumStr(x0_401), " 0;", NumStr(940D), " 0"))), ((V)(dur_400)), ((V)(((-dur_400) * ((ToNum(i_396) * 0.37) % 1D)))))), ToStr(Call(cloud_273, V.Undef, ((V)(0D)), ((V)(y_398)), ((V)((k_399 * (Truthy(rainy_253) ? 1.4 : 1D)))), cc_275, ((V)((Truthy(rainy_253) ? 0.95 : 0.9))))), "</g>"));
return default;
}, 1, "", true));
s_272.S(string.Concat("<g clip-path=\"url(#bzSeaC)\"><rect x=\"0\" y=\"50\" width=\"870\" height=\"350\" fill=\"url(#bzSea)\"/></g>", ""));
s_272.V(Call(P_24, V.Undef, ((V)("M688 56C700 44 716 40 730 44C742 34 764 36 776 46C790 46 800 52 806 56Z")), Call(NM_257, V.Undef, ((V)((Truthy(snowy_254) ? "#cfe0e4" : "#7fb87a"))), ((V)(0.6))), Call(NM_257, V.Undef, ((V)("#4f7a50")), ((V)(0.6))), ((V)(1D))));
s_272.S(string.Concat("<g>", ToStr(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)(756D)), ((V)(22D)), ((V)(8D)), ((V)(26D)), ((V)(2D))), Call(NM_257, V.Undef, ((V)("#fffaf1")), ((V)(0.5))), Call(NM_257, V.Undef, ((V)("#7a6a5a")), ((V)(0.5))), ((V)(1D)))), ToStr(Call(P_24, V.Undef, ((V)("M756 30H764M756 38H764")), ((V)("none")), ((V)("#e2554a")), ((V)(2.6)))), ToStr(Call(P_24, V.Undef, ((V)("M754 22H766L760 15Z")), Call(NM_257, V.Undef, ((V)("#e2554a")), ((V)(0.4))), Call(NM_257, V.Undef, ((V)("#7a2a20")), ((V)(0.5))), ((V)(1D)))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(760D)), ((V)(19D)), ((V)(2.6))), ((V)((Truthy(nt_249) ? "#fff1a8" : "#fff8d8"))))), "</g>"));
if (Truthy(nt_249)) {
s_272.S(string.Concat("<g>", ToStr(Call(AT_25, V.Undef, ((V)("rotate")), ((V)("0 760 19;360 760 19")), ((V)(6D)))), "<path d=\"M760 19L860 4L860 34Z\" fill=\"#fff1a8\" opacity=\"0.22\"/></g><circle cx=\"760\" cy=\"19\" r=\"10\" fill=\"url(#bzGlow)\"/>"));
}
s_272.S(string.Concat("<g>", ToStr(Call(AT_25, V.Undef, ((V)("translate")), ((V)("400 0;900 0")), ((V)((110D * spd_259))), ((V)((-40D))))), "<g transform=\"translate(0 53)\">", ToStr(Call(P_24, V.Undef, ((V)("M-8 0H8L5 3H-5Z")), Call(NM_257, V.Undef, ((V)("#c4651f")), ((V)(0.5))))), ToStr(Call(P_24, V.Undef, ((V)("M0 -1V-14L7 -2Z")), Call(NM_257, V.Undef, ((V)("#ffffff")), ((V)(0.5))), Call(NM_257, V.Undef, ((V)("#b8c4cc")), ((V)(0.5))), ((V)(0.6)))), "</g></g>"));
s_272.S(string.Concat("<g clip-path=\"url(#bzSeaC)\">", ""));
s_272.V(Call(P_24, V.Undef, Call(shoreOff_268, V.Undef, ((V)(16D))), ((V)("none")), Call(NM_257, V.Undef, GetIdx(GetK(SEA_54, sea_248), 3D), ((V)(0.6))), ((V)(70D)), ((V)(" opacity=\"0.75\" filter=\"url(#bzB8)\""))));
s_272.S(string.Concat("<rect x=\"300\" y=\"60\" width=\"570\" height=\"340\" fill=\"url(#bzWv)\" opacity=\"", NumStr((Truthy(rainy_253) ? 0.45 : 0.28)), "\"/><rect x=\"300\" y=\"120\" width=\"570\" height=\"280\" fill=\"url(#bzWv2)\" opacity=\"", NumStr((Truthy(rainy_253) ? 0.4 : 0.22)), "\"/>"));
NCR_276 = (Truthy(rainy_253) ? 16D : 9D);
Call(rep_20, V.Undef, ((V)(NCR_276)), Fn((V _arrowThis409, int _argc402, V i_408, V _a405, V _a406, V _a407, V[] _rest403) => {
double y_410 = 0;
V xs_411 = default;
double k_412 = 0;
double dur_413 = 0;
y_410 = (70D + ((ToNum(i_408) * 61D) % 320D));
xs_411 = Add(Add(Call(shore_37, V.Undef, ((V)(y_410))), ((V)(40D))), ((V)(((ToNum(i_408) * 97D) % 260D))));
k_412 = (H163(Max(100D, y_410)) * (Truthy(rainy_253) ? 1.4 : 1D));
dur_413 = ((5D + (ToNum(i_408) % 4D)) * spd_259);
if (GtN(xs_411, 850D)) {
return default;
}
s_272.S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_10, V.Undef, xs_411)), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_410)))), ") scale(", NumStr(H363(k_412)), ")\"><g>", ToStr(Call(AT_25, V.Undef, ((V)("translate")), ((V)("0 0;-26 6")), ((V)(dur_413)), ((V)(((-ToNum(i_408)) * 0.9))))), ToStr(Call(P_24, V.Undef, ((V)("M-10 0Q-4 -5 2 -1Q6 1 10 -1")), ((V)("none")), ((V)("#ffffff")), ((V)(1.6)))), ToStr(Call(AN_26, V.Undef, ((V)("opacity")), ((V)("0;0.9;0")), ((V)(dur_413)), ((V)(((-ToNum(i_408)) * 0.9))))), "</g></g>"));
return default;
}, 1, "", true));
if (!(Truthy(rainy_253))) {
V Rg_414 = default;
Rg_414 = Call(rng_19, V.Undef, ((V)(JsStrBuf.Begin().S("glint").V(sea_248).End())));
Call(rep_20, V.Undef, ((V)((Truthy(sunny_255) ? 18D : 8D))), Fn((V _arrowThis422, int _argc415, V i_421, V _a418, V _a419, V _a420, V[] _rest416) => {
double y_423 = 0;
V x_424 = default;
double dd_425 = 0;
y_423 = (70D + (ToNum(Call(Rg_414, V.Undef)) * 310D));
x_424 = Add(Add(Call(shore_37, V.Undef, ((V)(y_423))), ((V)(30D))), ((V)((ToNum(Call(Rg_414, V.Undef)) * 380D))));
if (GtN(x_424, 850D)) {
return default;
}
dd_425 = (1.8 + (ToNum(Call(Rg_414, V.Undef)) * 2D));
s_272.S(string.Concat("<path d=\"M0 -3L0.6 -0.6L3 0L0.6 0.6L0 3L-0.6 0.6L-3 0L-0.6 -0.6Z\" fill=\"#ffffff\" transform=\"translate(", ToStr(Call(f1_10, V.Undef, x_424)), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_423)))), ") scale(", NumStr(H363(ToNum(Add(((V)(0.8)), Call(Rg_414, V.Undef))))), ")\" opacity=\"0\">", ToStr(Call(AN_26, V.Undef, ((V)("opacity")), ((V)("0;0;1;0")), ((V)(dd_425)), ((V)(((-ToNum(Call(Rg_414, V.Undef))) * dd_425))))), "</path>"));
return default;
}, 1, "", true));
}
if (Truthy(nt_249)) {
s_272.V(InvokeC(Call(rep_20, V.Undef, ((V)(14D)), Fn((V _arrowThis433, int _argc426, V i_432, V _a429, V _a430, V _a431, V[] _rest427) => {
double y_434 = 0;
double x_435 = 0;
double w_436 = 0;
y_434 = (70D + (ToNum(i_432) * 24D));
x_435 = ((600D + (FdLibm.Sin((ToNum(i_432) * 1.7)) * 10D)) + ((y_434 - 60D) * 0.3));
w_436 = (6D + ((ToNum(i_432) % 3D) * 4D));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_10, V.Undef, ((V)((x_435 - w_436))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_434)))), "H", ToStr(Call(f1_10, V.Undef, ((V)((x_435 + w_436))))), "\" stroke=\"#fff6c8\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\">", ToStr(Call(AN_26, V.Undef, ((V)("opacity")), ((V)("0.15;0.6;0.15")), ((V)((1.4 + ((ToNum(i_432) % 4D) * 0.3)))), ((V)(((-ToNum(i_432)) * 0.2))))), "</path>")));
return default;
}, 1, "", true)), "join", ref _ic[59], ((V)(""))));
}
s_272.S(string.Concat("<g transform=\"translate(772 150)\"><g>", ToStr(Call(AT_25, V.Undef, ((V)("translate")), ((V)("0 0;0 -2.5;0 0")), ((V)((2.6 * spd_259))), ((V)(0D)), Call(SPL_27, V.Undef, ((V)(2D))))), ToStr(Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(9D)), ((V)(3D))), ((V)("none")), ((V)("#ffffff")), ((V)(1.2)), ((V)(" opacity=\"0.6\"")))), ToStr(Call(P_24, V.Undef, ((V)("M-6 4L-4 -10H4L6 4Z")), Call(NM_257, V.Undef, ((V)("#e2554a")), ((V)(0.5))), Call(NM_257, V.Undef, ((V)("#7a2a20")), ((V)(0.5))), ((V)(1D)))), ToStr(Call(P_24, V.Undef, ((V)("M-5 -3H5")), ((V)("none")), Call(NM_257, V.Undef, ((V)("#ffffff")), ((V)(0.5))), ((V)(2.4)))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)((-12D))), ((V)(2.4))), (Truthy(nt_249) ? ((V)("#ffd66b")) : Call(NM_257, V.Undef, ((V)("#ffe9a0")), ((V)(0.4)))))), "</g></g>"));
if (Truthy(nt_249)) {
s_272.S(string.Concat("<circle cx=\"772\" cy=\"138\" r=\"9\" fill=\"url(#bzGlow)\">", ToStr(Call(AN_26, V.Undef, ((V)("opacity")), ((V)("1;0.2;1")), ((V)(2D)))), "</circle>"));
}
s_272.S(string.Concat("</g>", ""));
s_272.V(Call(P_24, V.Undef, sandPoly_270, ((V)("url(#bzSand)"))));
s_272.S(string.Concat("<g clip-path=\"url(#bzSandC)\">", "")).V(Call(P_24, V.Undef, Call(shoreOff_268, V.Undef, ((V)((-12D)))), ((V)("none")), wetC_265, ((V)(30D)), ((V)(string.Concat(" opacity=\"", NumStr((Truthy(rainy_253) ? 0.7 : 0.5)), "\" filter=\"url(#bzB3)\"")))));
Rt_277 = Call(rng_19, V.Undef, ((V)(JsStrBuf.Begin().S("sand").N(st_250).End())));
Call(rep_20, V.Undef, ((V)(44D)), Fn((V _arrowThis444, int _argc437, V i_443, V _a440, V _a441, V _a442, V[] _rest438) => {
double y_445 = 0;
V x_446 = default;
double k_447 = 0;
y_445 = (112D + (ToNum(Call(Rt_277, V.Undef)) * 280D));
x_446 = Add(InvokeC(X_8, "edge", ref _ic[60], ((V)(y_445))), ((V)((ToNum(Call(Rt_277, V.Undef)) * (ToNum(Call(shore_37, V.Undef, ((V)(y_445)))) - ToNum(InvokeC(X_8, "edge", ref _ic[61], ((V)(y_445)))))))));
k_447 = H163(y_445);
s_272.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_446) - (7D * k_447)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_445)))), "q", ToStr(Call(f1_10, V.Undef, ((V)((7D * k_447))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(((-3D) * k_447))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((14D * k_447))))), " 0"))), ((V)("none")), (NumTruthy((ToNum(i_443) % 2D)) ? sandL_264 : sandD_263), ((V)(1.1)), ((V)(" opacity=\"0.6\""))));
return default;
}, 1, "", true));
if ((st_250 == 1D)) {
Call(rep_20, V.Undef, ((V)(36D)), Fn((V _arrowThis455, int _argc448, V i_454, V _a451, V _a452, V _a453, V[] _rest449) => {
double y_456 = 0;
V x_457 = default;
double k_458 = 0;
y_456 = (112D + (ToNum(Call(Rt_277, V.Undef)) * 280D));
x_457 = Add(Add(InvokeC(X_8, "edge", ref _ic[62], ((V)(y_456))), ((V)(20D))), ((V)((ToNum(Call(Rt_277, V.Undef)) * ((ToNum(Call(shore_37, V.Undef, ((V)(y_456)))) - ToNum(InvokeC(X_8, "edge", ref _ic[63], ((V)(y_456))))) - 30D)))));
k_458 = H163(y_456);
s_272.V(Call(P_24, V.Undef, Call(ell_29, V.Undef, x_457, ((V)(y_456)), ((V)((2.4 * k_458))), ((V)((1.5 * k_458)))), Call(NM_257, V.Undef, GetIdx(Arr(((V)("#9a948a")), ((V)("#b4ada0")), ((V)("#7f786e"))), (ToNum(i_454) % 3D)), ((V)(0.5))), Call(NM_257, V.Undef, ((V)("#5e584e")), ((V)(0.5))), ((V)(0.5))));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(230D)), ((V)(300D))), Arr(((V)(420D)), ((V)(208D))), Arr(((V)(150D)), ((V)(250D)))), "forEach", ref _ic[64], Fn((V _arrowThis471, int _argc459, V _a461, V i_465, V _a463, V _a464, V[] _rest460) => {
V x_468 = default;
V y_470 = default;
{ V _t466 = ListOf(_a461);
{ V _t467 = GetIdx(_t466, 0D);
x_468 = _t467; }
{ V _t469 = GetIdx(_t466, 1D);
y_470 = _t469; }
}
return ((V)(s_272.V(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", NumStr((ToNum(x_468) - 12D)), " ", ToStr(y_470), "q4 -6 8 -1t8 -2t8 1"))), ((V)("none")), Call(NM_257, V.Undef, ((V)("#3f6a3a")), ((V)(0.5))), ((V)(2.4))), Call(P_24, V.Undef, ((V)(string.Concat("M", NumStr((ToNum(x_468) - 8D)), " ", ToStr(Add(y_470, ((V)(2D)))), "q5 -4 10 0"))), ((V)("none")), Call(NM_257, V.Undef, ((V)("#5a8a44")), ((V)(0.5))), ((V)(1.6))))).Str));
}, 2, "", true));
s_272.S(string.Concat("<g transform=\"translate(330 330) rotate(-24)\">", ToStr(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((-7D))), ((V)((-4D))), ((V)(14D)), ((V)(8D)), ((V)(2D))), Call(NM_257, V.Undef, ((V)("#d84a3a")), ((V)(0.5))), Call(NM_257, V.Undef, ((V)("#7a2a20")), ((V)(0.5))), ((V)(1D)))), ToStr(Call(P_24, V.Undef, ((V)("M-7 -1.4H7")), ((V)("none")), Call(NM_257, V.Undef, ((V)("#ffffff")), ((V)(0.5))), ((V)(1.4)))), ToStr(Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)(7D)), ((V)(0D)), ((V)(1.2)), ((V)(4D))), Call(NM_257, V.Undef, ((V)("#c9cdd2")), ((V)(0.5))))), "</g>"));
} else {
if ((st_250 == 2D)) {
{
double r_472 = 0;
r_472 = 0D;
while (true) {
if (!((r_472 < 9D))) break;
double y0_474 = 0;
JsStrBuf dd_475 = null;
y0_474 = (150D + (r_472 * 24D));
dd_475 = JsStrBuf.Local("");
{
V x_476 = default;
x_476 = Add(InvokeC(X_8, "edge", ref _ic[65], ((V)(y0_474))), ((V)(40D)));
while (true) {
if (!(LtN(x_476, (ToNum(Call(shore_37, V.Undef, ((V)(y0_474)))) - 30D)))) break;
dd_475.S((((dd_475.Str).Length != 0) ? "L" : "M")).V(Call(f1_10, V.Undef, x_476)).S(" ").V(Call(f1_10, V.Undef, ((V)((y0_474 + (FdLibm.Sin(((ToNum(x_476) * 0.04) + r_472)) * 2.2))))));
x_476 = Add(x_476, ((V)(12D)));
}
}
if (((dd_475.Str).Length != 0)) {
s_272.V(Call(P_24, V.Undef, ((V)(dd_475.Str)), ((V)("none")), sandD_263, ((V)(1.4)), ((V)(" opacity=\"0.5\""))));
}
r_472++;
}
}
} else {
if ((st_250 == 3D)) {
Call(rep_20, V.Undef, ((V)(70D)), Fn((V _arrowThis485, int _argc478, V i_484, V _a481, V _a482, V _a483, V[] _rest479) => {
double y_486 = 0;
V x_487 = default;
y_486 = (112D + (ToNum(Call(Rt_277, V.Undef)) * 280D));
x_487 = Add(InvokeC(X_8, "edge", ref _ic[66], ((V)(y_486))), ((V)((ToNum(Call(Rt_277, V.Undef)) * (ToNum(Call(shore_37, V.Undef, ((V)(y_486)))) - ToNum(InvokeC(X_8, "edge", ref _ic[67], ((V)(y_486)))))))));
s_272.V(Call(P_24, V.Undef, Call(circ_28, V.Undef, x_487, ((V)(y_486)), ((V)((0.8 + (ToNum(Call(Rt_277, V.Undef)) * 0.8))))), GetIdx(Arr(((V)("#ffffff")), ((V)("#ffd8cc")), ((V)("#fff4d8"))), (ToNum(i_484) % 3D)), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.9\""))));
return default;
}, 1, "", true));
} else {
if ((st_250 == 4D)) {
Call(rep_20, V.Undef, ((V)(34D)), Fn((V _arrowThis495, int _argc488, V i_494, V _a491, V _a492, V _a493, V[] _rest489) => {
double y_496 = 0;
V x_497 = default;
double k_498 = 0;
y_496 = (112D + (ToNum(Call(Rt_277, V.Undef)) * 280D));
x_497 = Add(InvokeC(X_8, "edge", ref _ic[68], ((V)(y_496))), ((V)((ToNum(Call(Rt_277, V.Undef)) * (ToNum(Call(shore_37, V.Undef, ((V)(y_496)))) - ToNum(InvokeC(X_8, "edge", ref _ic[69], ((V)(y_496)))))))));
k_498 = H163(y_496);
s_272.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, x_497)), " ", ToStr(Call(f1_10, V.Undef, ((V)((y_496 - (2D * k_498)))))), "l", ToStr(Call(f1_10, V.Undef, ((V)((2.6 * k_498))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((1.2 * k_498))))), "l", ToStr(Call(f1_10, V.Undef, ((V)(((-0.8) * k_498))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((2.2 * k_498))))), "l", ToStr(Call(f1_10, V.Undef, ((V)(((-2.6) * k_498))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(((-0.6) * k_498))))), "Z"))), Call(NM_257, V.Undef, GetIdx(Arr(((V)("#7fe0d0")), ((V)("#a6e8f6")), ((V)("#c4f0b0")), ((V)("#ff9db0"))), (ToNum(i_494) % 4D)), ((V)(0.5))), ((V)("#ffffff")), ((V)(0.5)), ((V)(" opacity=\"0.9\""))));
return default;
}, 1, "", true));
} else {
Call(rep_20, V.Undef, ((V)(46D)), Fn((V _arrowThis506, int _argc499, V i_505, V _a502, V _a503, V _a504, V[] _rest500) => {
double y_507 = 0;
V x_508 = default;
double dd_509 = 0;
y_507 = (112D + (ToNum(Call(Rt_277, V.Undef)) * 280D));
x_508 = Add(InvokeC(X_8, "edge", ref _ic[70], ((V)(y_507))), ((V)((ToNum(Call(Rt_277, V.Undef)) * (ToNum(Call(shore_37, V.Undef, ((V)(y_507)))) - ToNum(InvokeC(X_8, "edge", ref _ic[71], ((V)(y_507)))))))));
dd_509 = (1.4 + (ToNum(Call(Rt_277, V.Undef)) * 2D));
s_272.S(string.Concat("<path d=\"M0 -2.6L0.5 -0.5L2.6 0L0.5 0.5L0 2.6L-0.5 0.5L-2.6 0L-0.5 -0.5Z\" fill=\"", ToStr(GetIdx(Arr(((V)("#fff6c8")), ((V)("#ffffff")), ((V)("#ffe08a")), ((V)("#d8f6ff"))), (ToNum(i_505) % 4D))), "\" transform=\"translate(", ToStr(Call(f1_10, V.Undef, x_508)), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_507)))), ")\" opacity=\"0\">", ToStr(Call(AN_26, V.Undef, ((V)("opacity")), ((V)("0;1;0;0")), ((V)(dd_509)), ((V)(((-ToNum(Call(Rt_277, V.Undef))) * dd_509))))), "</path>"));
return default;
}, 1, "", true));
}
}
}
}
if (Truthy(rainy_253)) {
Call(rep_20, V.Undef, ((V)(6D)), Fn((V _arrowThis517, int _argc510, V i_516, V _a513, V _a514, V _a515, V[] _rest511) => {
double y_518 = 0;
V x_519 = default;
double k_520 = 0;
y_518 = (170D + (ToNum(i_516) * 30D));
x_519 = Add(Add(InvokeC(X_8, "edge", ref _ic[72], ((V)(y_518))), ((V)(70D))), ((V)(((ToNum(i_516) * 131D) % Max(40D, ((ToNum(Call(shore_37, V.Undef, ((V)(y_518)))) - ToNum(InvokeC(X_8, "edge", ref _ic[73], ((V)(y_518))))) - 150D))))));
k_520 = H163(y_518);
s_272.V(Add(Add(Call(P_24, V.Undef, Call(ell_29, V.Undef, x_519, ((V)(y_518)), ((V)((26D * k_520))), ((V)((7D * k_520)))), Call(NM_257, V.Undef, ((V)("#8fb0bc")), ((V)(0.5))), Call(NM_257, V.Undef, ((V)("#6a8a96")), ((V)(0.5))), ((V)(1D)), ((V)(" opacity=\"0.85\""))), Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)((ToNum(x_519) - (6D * k_520)))), ((V)((y_518 - (2D * k_520)))), ((V)((10D * k_520))), ((V)((2D * k_520)))), ((V)("#ffffff")), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.4\"")))), InvokeC(Call(rep_20, V.Undef, ((V)(2D)), Fn((V _arrowThis528, int _argc521, V j_527, V _a524, V _a525, V _a526, V[] _rest522) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_10, V.Undef, Add(x_519, ((V)(((Truthy(j_527) ? 8D : (-6D)) * k_520)))))), "\" cy=\"", ToStr(Call(f1_10, V.Undef, ((V)(y_518)))), "\" rx=\"1\" ry=\"0.4\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.8\"><animate attributeName=\"rx\" values=\"1;", ToStr(Call(f1_10, V.Undef, ((V)((9D * k_520))))), "\" dur=\"1.2s\" begin=\"", NumStr(H363((((-ToNum(j_527)) * 0.6) - (ToNum(i_516) * 0.2)))), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"ry\" values=\"0.4;", ToStr(Call(f1_10, V.Undef, ((V)((3D * k_520))))), "\" dur=\"1.2s\" begin=\"", NumStr(H363((((-ToNum(j_527)) * 0.6) - (ToNum(i_516) * 0.2)))), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.9;0\" dur=\"1.2s\" begin=\"", NumStr(H363((((-ToNum(j_527)) * 0.6) - (ToNum(i_516) * 0.2)))), "s\" repeatCount=\"indefinite\"/></ellipse>")));
}, 1, "", true)), "join", ref _ic[74], ((V)("")))));
return default;
}, 1, "", true));
}
if (Truthy(snowy_254)) {
V Rn_529 = default;
Rn_529 = Call(rng_19, V.Undef, ((V)("snowp")));
Call(rep_20, V.Undef, ((V)(16D)), Fn((V _arrowThis537, int _argc530, V i_536, V _a533, V _a534, V _a535, V[] _rest531) => {
double y_538 = 0;
V x_539 = default;
double k_540 = 0;
y_538 = (130D + (ToNum(Call(Rn_529, V.Undef)) * 260D));
x_539 = Add(InvokeC(X_8, "edge", ref _ic[75], ((V)(y_538))), ((V)((ToNum(Call(Rn_529, V.Undef)) * (ToNum(Call(shore_37, V.Undef, ((V)(y_538)))) - ToNum(InvokeC(X_8, "edge", ref _ic[76], ((V)(y_538)))))))));
k_540 = H163(y_538);
s_272.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_539) - (22D * k_540)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_538)))), "C", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_539) - (18D * k_540)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((y_538 - (8D * k_540)))))), " ", ToStr(Call(f1_10, V.Undef, Add(x_539, ((V)((14D * k_540)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((y_538 - (9D * k_540)))))), " ", ToStr(Call(f1_10, V.Undef, Add(x_539, ((V)((24D * k_540)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_538)))), "C", ToStr(Call(f1_10, V.Undef, Add(x_539, ((V)((10D * k_540)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((y_538 + (6D * k_540)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_539) - (12D * k_540)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((y_538 + (5D * k_540)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_539) - (22D * k_540)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_538)))), "Z"))), Call(NM_257, V.Undef, ((V)("#ffffff")), ((V)(0.45))), Call(NM_257, V.Undef, ((V)("#cfdde6")), ((V)(0.5))), ((V)(0.8)), ((V)(" opacity=\"0.92\""))));
return default;
}, 1, "", true));
}
s_272.S(string.Concat("</g>", ""));
if (Truthy(snowy_254)) {
V IC_541 = default;
IC_541 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(SH_266, "filter", ref _ic[77], Fn((V _arrowThis557, int _argc550, V q_556, V _a553, V _a554, V _a555, V[] _rest551) => {
return (GeN(GetIdx(q_556, 1D), 90D) ? V.True : V.False);
}, 1, "", true)), "map", ref _ic[78], Fn((V _arrowThis549, int _argc542, V q_548, V _a545, V _a546, V _a547, V[] _rest543) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_10, V.Undef, ((V)((ToNum(GetIdx(q_548, 0D)) - 4D))))).S(" ").V(Call(f1_10, V.Undef, GetIdx(q_548, 1D))).End()));
}, 1, "", true)), "join", ref _ic[79], ((V)("L")))).S("L").V(InvokeC(InvokeC(InvokeC(InvokeC(SH_266, "filter", ref _ic[80], Fn((V _arrowThis573, int _argc566, V q_572, V _a569, V _a570, V _a571, V[] _rest567) => {
return (GeN(GetIdx(q_572, 1D), 90D) ? V.True : V.False);
}, 1, "", true)), "reverse", ref _ic[81]), "map", ref _ic[82], Fn((V _arrowThis565, int _argc558, V q_564, V _a561, V _a562, V _a563, V[] _rest559) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_10, V.Undef, Add(Add(GetIdx(q_564, 0D), ((V)((icew_258 * H163(ToNum(GetIdx(q_564, 1D))))))), ((V)((FdLibm.Sin((ToNum(GetIdx(q_564, 1D)) * 0.08)) * 6D)))))).S(" ").V(Call(f1_10, V.Undef, GetIdx(q_564, 1D))).End()));
}, 1, "", true)), "join", ref _ic[83], ((V)("L")))).S("Z").End()));
s_272.V(Add(Add(Call(P_24, V.Undef, IC_541, Call(NM_257, V.Undef, ((V)("#e6f6fb")), ((V)(0.5))), Call(NM_257, V.Undef, ((V)("#a8d8ea")), ((V)(0.5))), ((V)(2D)), ((V)(" opacity=\"0.95\""))), InvokeC(Call(rep_20, V.Undef, ((V)(9D)), Fn((V _arrowThis581, int _argc574, V i_580, V _a577, V _a578, V _a579, V[] _rest575) => {
double y_582 = 0;
V x_583 = default;
y_582 = (120D + (ToNum(i_580) * 30D));
x_583 = Add(Add(Call(shore_37, V.Undef, ((V)(y_582))), ((V)(12D))), ((V)(((ToNum(i_580) % 3D) * 12D))));
return Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, x_583)), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_582)))), "l9 4l-3 8l10 5"))), ((V)("none")), Call(NM_257, V.Undef, ((V)("#a8cfe0")), ((V)(0.5))), ((V)(1D)));
return default;
}, 1, "", true)), "join", ref _ic[84], ((V)("")))), Call(P_24, V.Undef, Call(shoreOff_268, V.Undef, ((V)(icew_258))), ((V)("none")), ((V)("#ffffff")), ((V)(2D)), ((V)(" opacity=\"0.8\"")))));
}
fo_278 = (Truthy(snowy_254) ? icew_258 : 0D);
fd_279 = (4.2 * spd_259);
InvokeC(Arr(Arr(((V)(2D)), ((V)(0D)), ((V)(3.6)), ((V)(0.95))), Arr(((V)(16D)), ((V)(((-fd_279) / 2D))), ((V)(2.2)), ((V)(0.6)))), "forEach", ref _ic[85], Fn((V _arrowThis599, int _argc584, V _a586, V _a587, V _a588, V _a589, V[] _rest585) => {
V dx_592 = default;
V b_594 = default;
V w_596 = default;
V op_598 = default;
{ V _t590 = ListOf(_a586);
{ V _t591 = GetIdx(_t590, 0D);
dx_592 = _t591; }
{ V _t593 = GetIdx(_t590, 1D);
b_594 = _t593; }
{ V _t595 = GetIdx(_t590, 2D);
w_596 = _t595; }
{ V _t597 = GetIdx(_t590, 3D);
op_598 = _t597; }
}
return ((V)(s_272.S(string.Concat("<g>", ToStr(Call(AT_25, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;", ToStr(Call(f1_10, V.Undef, ((V)(((-8D) * (Truthy(rainy_253) ? 1.6 : 1D)))))), " 1;0 0"))), ((V)(fd_279)), b_594, Call(SPL_27, V.Undef, ((V)(2D))))), "<path d=\"", ToStr(Call(shoreOff_268, V.Undef, Add(((V)(fo_278)), dx_592))), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"", ToStr(w_596), "\" stroke-linecap=\"round\" stroke-dasharray=\"", (Truthy(rainy_253) ? "18 6" : "26 10"), "\" opacity=\"", ToStr(op_598), "\">", ToStr(Call(AN_26, V.Undef, ((V)("opacity")), ((V)(string.Concat(ToStr(op_598), ";", NumStr(H363((ToNum(op_598) * 0.4))), ";", ToStr(op_598)))), ((V)(fd_279)), b_594)), "</path></g>")).Str));
}, 1, "", true));
if ((lt_252 == 5D)) {
s_272.S(string.Concat("<g>", ToStr(Call(AT_25, V.Undef, ((V)("translate")), ((V)("0 0;-8 1;0 0")), ((V)(fd_279)), ((V)(0D)), Call(SPL_27, V.Undef, ((V)(2D))))), "<path d=\"", ToStr(Call(shoreOff_268, V.Undef, ((V)((fo_278 + 4D))))), "\" fill=\"none\" stroke=\"#7af6ff\" stroke-width=\"", NumStr((Truthy(nt_249) ? 6D : 3D)), "\" stroke-linecap=\"round\" stroke-dasharray=\"3 9\" opacity=\"", NumStr((Truthy(nt_249) ? 0.95 : 0.5)), "\">", ToStr(Call(AN_26, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-24")), ((V)(3D)))), "</path><path d=\"", ToStr(Call(shoreOff_268, V.Undef, ((V)((fo_278 + 4D))))), "\" fill=\"none\" stroke=\"#4fe0f0\" stroke-width=\"", NumStr((Truthy(nt_249) ? 18D : 8D)), "\" opacity=\"", NumStr((Truthy(nt_249) ? 0.35 : 0.15)), "\" filter=\"url(#bzB3)\"/></g>"));
}
s_272.V(Call(P_24, V.Undef, ((V)("M-20 60C40 30 110 22 170 34C230 46 290 20 360 30C400 36 430 46 452 60L-20 60Z")), ((V)("url(#bzDune2)"))));
palm_280 = Fn((V _arrowThis611, int _argc600, V x_606, V y_607, V k_608, V lean_609, V[] _rest601) => {
V tx_612 = default;
double ty_613 = 0;
JsStrBuf fr_614 = null;
V ph_610 = default;
ph_610 = (_argc600 > 4 ? _rest601[0] : V.Undef);
tx_612 = Add(x_606, ((V)(((ToNum(lean_609) * 40D) * ToNum(k_608)))));
ty_613 = (ToNum(y_607) - (90D * ToNum(k_608)));
fr_614 = new JsStrBuf("");
Call(rep_20, V.Undef, ((V)(7D)), Fn((V _arrowThis622, int _argc615, V i_621, V _a618, V _a619, V _a620, V[] _rest616) => {
double a_623 = 0;
double L_624 = 0;
V ex_625 = default;
double ey_626 = 0;
V mx_627 = default;
double my_628 = 0;
a_623 = ((((-PI_14) * 0.95) + ((ToNum(i_621) * PI_14) * 0.32)) + ((ToNum(i_621) % 2D) * 0.1));
L_624 = ((36D + ((ToNum(i_621) % 3D) * 6D)) * ToNum(k_608));
ex_625 = Add(tx_612, ((V)((FdLibm.Cos(a_623) * L_624))));
ey_626 = ((ty_613 + ((FdLibm.Sin(a_623) * L_624) * 0.62)) + (L_624 * 0.28));
mx_627 = Add(tx_612, ((V)(((FdLibm.Cos(a_623) * L_624) * 0.5))));
my_628 = ((ty_613 + ((FdLibm.Sin(a_623) * L_624) * 0.5)) - (8D * ToNum(k_608)));
fr_614.V(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, tx_612)), " ", ToStr(Call(f1_10, V.Undef, ((V)(ty_613)))), "Q", ToStr(Call(f1_10, V.Undef, mx_627)), " ", ToStr(Call(f1_10, V.Undef, ((V)(my_628)))), " ", ToStr(Call(f1_10, V.Undef, ex_625)), " ", ToStr(Call(f1_10, V.Undef, ((V)(ey_626)))), "Q", ToStr(Call(f1_10, V.Undef, Add(mx_627, ((V)((4D * ToNum(k_608))))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((my_628 + (6D * ToNum(k_608))))))), " ", ToStr(Call(f1_10, V.Undef, tx_612)), " ", ToStr(Call(f1_10, V.Undef, ((V)((ty_613 + (2D * ToNum(k_608))))))), "Z"))), Call(NM_257, V.Undef, ((V)((NumTruthy((ToNum(i_621) % 2D)) ? "#3f9a42" : "#4fb04a"))), ((V)(0.55))), Call(NM_257, V.Undef, ((V)("#22602a")), ((V)(0.55))), ((V)(1.1))), (Truthy(snowy_254) ? Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, tx_612)), " ", ToStr(Call(f1_10, V.Undef, ((V)(ty_613)))), "Q", ToStr(Call(f1_10, V.Undef, mx_627)), " ", ToStr(Call(f1_10, V.Undef, ((V)(my_628)))), " ", ToStr(Call(f1_10, V.Undef, ex_625)), " ", ToStr(Call(f1_10, V.Undef, ((V)(ey_626))))))), ((V)("none")), ((V)("#ffffff")), ((V)((2.2 * ToNum(k_608)))), ((V)(" opacity=\"0.85\""))) : ((V)("")))));
return default;
}, 1, "", true));
return ((V)(string.Concat("<g>", ToStr(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_606) - (5D * ToNum(k_608))))))), " ", ToStr(Call(f1_10, V.Undef, y_607)), "Q", ToStr(Call(f1_10, V.Undef, Add(x_606, ((V)(((ToNum(lean_609) * 10D) * ToNum(k_608))))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_607) - (50D * ToNum(k_608))))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(tx_612) - (2D * ToNum(k_608))))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(ty_613)))), "L", ToStr(Call(f1_10, V.Undef, Add(tx_612, ((V)((3D * ToNum(k_608))))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(ty_613)))), "Q", ToStr(Call(f1_10, V.Undef, Add(Add(x_606, ((V)(((ToNum(lean_609) * 14D) * ToNum(k_608))))), ((V)((6D * ToNum(k_608))))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_607) - (50D * ToNum(k_608))))))), " ", ToStr(Call(f1_10, V.Undef, Add(x_606, ((V)((5D * ToNum(k_608))))))), " ", ToStr(Call(f1_10, V.Undef, y_607)), "Z"))), Call(NM_257, V.Undef, ((V)("#b07a44")), ((V)(0.55))), Call(NM_257, V.Undef, ((V)("#5e3c1c")), ((V)(0.55))), ((V)(1.2)))), ToStr(InvokeC(Call(rep_20, V.Undef, ((V)(6D)), Fn((V _arrowThis636, int _argc629, V i_635, V _a632, V _a633, V _a634, V[] _rest630) => {
double t_637 = 0;
V cx_638 = default;
t_637 = (ToNum(Add(i_635, ((V)(1D)))) / 7D);
cx_638 = Add(Add(x_606, ((V)(((((ToNum(tx_612) - ToNum(x_606)) * t_637) * t_637) * 0.9)))), ((V)((((ToNum(lean_609) * 4D) * ToNum(k_608)) * t_637))));
return Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(cx_638) - (4.5 * ToNum(k_608))))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_607) - ((ToNum(y_607) - ty_613) * t_637)))))), "h", ToStr(Call(f1_10, V.Undef, ((V)((9D * ToNum(k_608))))))))), ((V)("none")), Call(NM_257, V.Undef, ((V)("#7a4e24")), ((V)(0.55))), ((V)(1D)));
return default;
}, 1, "", true)), "join", ref _ic[86], ((V)("")))), "<g>", ToStr(Call(AT_25, V.Undef, ((V)("rotate")), ((V)(string.Concat("-2.5 ", ToStr(Call(f1_10, V.Undef, tx_612)), " ", ToStr(Call(f1_10, V.Undef, ((V)(ty_613)))), ";2.5 ", ToStr(Call(f1_10, V.Undef, tx_612)), " ", ToStr(Call(f1_10, V.Undef, ((V)(ty_613)))), ";-2.5 ", ToStr(Call(f1_10, V.Undef, tx_612)), " ", ToStr(Call(f1_10, V.Undef, ((V)(ty_613))))))), ((V)((5D * (Truthy(rainy_253) ? 0.5 : 1D)))), ph_610, Call(SPL_27, V.Undef, ((V)(2D))))), fr_614.Str, ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)((ToNum(tx_612) - (3D * ToNum(k_608))))), ((V)((ty_613 + (4D * ToNum(k_608))))), ((V)((3.4 * ToNum(k_608))))), Call(NM_257, V.Undef, ((V)("#7a4e24")), ((V)(0.5))))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, Add(tx_612, ((V)((3D * ToNum(k_608))))), ((V)((ty_613 + (5D * ToNum(k_608))))), ((V)((3.4 * ToNum(k_608))))), Call(NM_257, V.Undef, ((V)("#8a5a2c")), ((V)(0.5))))), "</g></g>")));
return default;
}, 5, "", true);
s_272.V(Add(Add(Call(palm_280, V.Undef, ((V)(70D)), ((V)(50D)), ((V)(0.62)), ((V)(0.5)), ((V)(0D))), Call(palm_280, V.Undef, ((V)(196D)), ((V)(40D)), ((V)(0.5)), ((V)((-0.4))), ((V)((-1.4))))), Call(palm_280, V.Undef, ((V)(318D)), ((V)(44D)), ((V)(0.56)), ((V)(0.6)), ((V)((-2.6))))));
DF_281 = ((V)("M-20 272L0 262Q44 180 96 94Q250 80 480 86Q520 80 540 64L540 54C490 42 400 40 330 46C270 54 230 30 170 40C110 50 70 30 30 46C10 54 -6 70 -20 84Z"));
s_272.V(Call(P_24, V.Undef, DF_281, ((V)("url(#bzDune)")), Call(NM_257, V.Undef, Call(shade_12, V.Undef, sand_262, ((V)(0.72))), ((V)(0.3))), ((V)(1.6))));
s_272.V(Call(P_24, V.Undef, ((V)("M-10 250Q38 172 90 100Q240 86 470 92")), ((V)("none")), Call(NM_257, V.Undef, Call(shade_12, V.Undef, sand_262, ((V)(0.8))), ((V)(0.3))), ((V)(10D)), ((V)(" opacity=\"0.35\" filter=\"url(#bzB3)\""))));
if (Truthy(snowy_254)) {
s_272.V(Call(P_24, V.Undef, ((V)("M-20 84C-6 70 10 54 30 46C70 30 110 50 170 40C230 30 270 54 330 46C380 40 430 44 470 54L466 62C420 54 380 50 330 56C270 64 230 40 170 50C110 60 70 40 34 56C14 64 0 80 -20 96Z")), Call(NM_257, V.Undef, ((V)("#ffffff")), ((V)(0.45))), Call(NM_257, V.Undef, ((V)("#cfdde6")), ((V)(0.5))), ((V)(1D))));
}
g_282 = Call(gate_50, V.Undef, ((V)("L")), (GetC(o_247, "gateLock", ref _ic[87]) is var _t639 && Truthy(_t639) ? _t639 : ((V)(0D))), ((V)("BACKYARD")));
s_272.V(Add(Add(Call(P_24, V.Undef, ((V)("M18 236Q60 230 110 226L140 214Q80 210 44 196Z")), Call(mix_11, V.Undef, sand_262, ((V)("#ffffff")), ((V)(0.18))), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.8\""))), Call(polySvg_51, V.Undef, GetC(g_282, "polys", ref _ic[88]))), InvokeC(InvokeC(GetC(g_282, "texts", ref _ic[89]), "map", ref _ic[90], textSvg_52), "join", ref _ic[91], ((V)("")))));
PR_283 = GetIdx(PIERS_57, (pt_251 - 1D));
X0_284 = GetC(PIER_38, "x0", ref _ic[92]);
Y0_285 = GetC(PIER_38, "y0", ref _ic[93]);
Y1_286 = GetC(PIER_38, "y1", ref _ic[94]);
XE_287 = GetC(PIER_38, "xe", ref _ic[95]);
Q0_288 = GetC(PIER_38, "py0", ref _ic[96]);
Q1_289 = GetC(PIER_38, "py1", ref _ic[97]);
XP_290 = GetC(PIER_38, "xp1", ref _ic[98]);
FC_291 = GetC(PIER_38, "face", ref _ic[99]);
pa_292 = Call(NM_257, V.Undef, GetC(PR_283, "a", ref _ic[100]), ((V)(0.5)));
pb_293 = Call(NM_257, V.Undef, GetC(PR_283, "b", ref _ic[101]), ((V)(0.5)));
pe_294 = Call(NM_257, V.Undef, GetC(PR_283, "e", ref _ic[102]), ((V)(0.5)));
pf_295 = Call(NM_257, V.Undef, GetC(PR_283, "face", ref _ic[103]), ((V)(0.5)));
pp_296 = Call(NM_257, V.Undef, GetC(PR_283, "post", ref _ic[104]), ((V)(0.5)));
s_272.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Add(X0_284, ((V)(30D)))), " ", ToStr(Add(Y1_286, FC_291)), "H", ToStr(XE_287), "V", ToStr(Add(Q1_289, FC_291)), "H", ToStr(Add(XP_290, ((V)(6D)))), "L", ToStr(Add(XP_290, ((V)(10D)))), " ", ToStr(Add(Add(Q1_289, FC_291), ((V)(12D)))), "H", ToStr(Add(X0_284, ((V)(40D)))), "Z"))), ((V)("#06324a")), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.22\" filter=\"url(#bzB3)\""))));
Call(rep_20, V.Undef, ((V)((System.Math.Floor((((ToNum(XP_290) - ToNum(X0_284)) - 40D) / 44D)) + 1D))), Fn((V _arrowThis647, int _argc640, V i_646, V _a643, V _a644, V _a645, V[] _rest641) => {
V x_648 = default;
V yb_649 = default;
double crook_650 = 0;
x_648 = Add(Add(X0_284, ((V)(44D))), ((V)((ToNum(i_646) * 44D))));
yb_649 = (Gt(x_648, XE_287) ? Q1_289 : Y1_286);
if (Gt(x_648, XP_290)) {
return default;
}
crook_650 = ((pt_251 == 1D) ? (NumTruthy((ToNum(i_646) % 2D)) ? 2D : (-1.5)) : 0D);
s_272.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_648) - 3D))))), " ", ToStr(yb_649), "L", ToStr(Call(f1_10, V.Undef, ((V)(((ToNum(x_648) - 3D) + crook_650))))), " ", ToStr(Add(Add(yb_649, FC_291), ((V)(13D)))), "H", ToStr(Call(f1_10, V.Undef, Add(Add(x_648, ((V)(3D))), ((V)(crook_650))))), "L", ToStr(Call(f1_10, V.Undef, Add(x_648, ((V)(3D))))), " ", ToStr(yb_649), "Z"))), pp_296, Call(NM_257, V.Undef, ((V)("#2a1c10")), ((V)(0.5))), ((V)(1D)))).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_10, V.Undef, Add(x_648, ((V)(crook_650))))), "\" cy=\"", ToStr(Add(Add(yb_649, FC_291), ((V)(13D)))), "\" rx=\"5\" ry=\"1.6\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1\" opacity=\"0.7\">", ToStr(Call(AN_26, V.Undef, ((V)("rx")), ((V)("4;8;4")), ((V)((2.4 * spd_259))), ((V)(((-ToNum(i_646)) * 0.3))))), "</ellipse>"));
return default;
}, 1, "", true));
s_272.V(Add(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(X0_284), " ", ToStr(Y1_286), "H", ToStr(XE_287), "V", ToStr(Add(Y1_286, FC_291)), "H", ToStr(Add(X0_284, ((V)(8D)))), "Z"))), pf_295, pe_294, ((V)(1.2))), Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(XE_287), " ", ToStr(Q1_289), "H", ToStr(XP_290), "V", ToStr(Add(Q1_289, FC_291)), "H", ToStr(XE_287), "Z"))), pf_295, pe_294, ((V)(1.2)))), Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(XP_290), " ", ToStr(Q0_288), "L", ToStr(Add(XP_290, ((V)(6D)))), " ", ToStr(Add(Q0_288, ((V)(8D)))), "V", ToStr(Add(Add(Q1_289, FC_291), ((V)(6D)))), "L", ToStr(XP_290), " ", ToStr(Add(Q1_289, FC_291)), "Z"))), Call(shade_12, V.Undef, pf_295, ((V)(0.82))), pe_294, ((V)(1.2)))));
if (Truthy(snowy_254)) {
s_272.V(InvokeC(Call(rep_20, V.Undef, ((V)(14D)), Fn((V _arrowThis658, int _argc651, V i_657, V _a654, V _a655, V _a656, V[] _rest652) => {
V x_659 = default;
x_659 = Add(Add(X0_284, ((V)(30D))), ((V)((ToNum(i_657) * 21D))));
return Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(x_659), " ", ToStr((Gt(x_659, XE_287) ? Add(Q1_289, FC_291) : Add(Y1_286, FC_291))), "l2 ", NumStr((6D + ((ToNum(i_657) % 3D) * 3D))), "l2 ", NumStr((-(6D + ((ToNum(i_657) % 3D) * 3D)))), "Z"))), ((V)("#eaf8ff")), ((V)("#b8dcec")), ((V)(0.6)));
return default;
}, 1, "", true)), "join", ref _ic[105], ((V)(""))));
}
s_272.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Add(X0_284, ((V)(6D)))), " ", ToStr(Y0_285), "H", ToStr(XE_287), "V", ToStr(Q0_288), "H", ToStr(XP_290), "V", ToStr(Q1_289), "H", ToStr(XE_287), "V", ToStr(Y1_286), "H", ToStr(X0_284), "Z"))), pa_292, pe_294, ((V)(1.6))));
pl_297 = JsStrBuf.Local("");
{
V x_660 = default;
x_660 = Add(X0_284, ((V)(14D)));
while (true) {
if (!(LtN(x_660, (ToNum(XP_290) - 2D)))) break;
V top_662 = default;
V bot_663 = default;
top_662 = (Gt(x_660, XE_287) ? Q0_288 : Y0_285);
bot_663 = (Gt(x_660, XE_287) ? Q1_289 : Y1_286);
pl_297.S(string.Concat("M", ToStr(Call(f1_10, V.Undef, x_660)), " ", ToStr(Add(top_662, ((V)(1D)))), "L", ToStr(Call(f1_10, V.Undef, x_660)), " ", NumStr((ToNum(bot_663) - 1D))));
x_660 = Add(x_660, ((V)(9D)));
}
}
s_272.V(Call(P_24, V.Undef, ((V)(pl_297.Str)), ((V)("none")), pe_294, ((V)(0.8)), ((V)(" opacity=\"0.55\""))));
{
V x_664 = default;
double j_665 = 0;
x_664 = Add(X0_284, ((V)(18D)));
j_665 = 0D;
while (true) {
if (!(LtN(x_664, (ToNum(XP_290) - 4D)))) break;
if (NumTruthy((j_665 % 2D))) {
s_272.V(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(x_664) - 8D))), (Gt(x_664, XE_287) ? Add(Q0_288, ((V)(2D))) : Add(Y0_285, ((V)(2D)))), ((V)(8D)), ((V)(((Gt(x_664, XE_287) ? (ToNum(Q1_289) - ToNum(Q0_288)) : (ToNum(Y1_286) - ToNum(Y0_285))) - 4D))), ((V)(0.5))), pb_293, ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.8\""))));
}
x_664 = Add(x_664, ((V)(18D)));
j_665++;
}
}
if ((pt_251 == 1D)) {
InvokeC(Arr(Arr(Add(X0_284, ((V)(120D))), ((V)(0D))), Arr(Add(X0_284, ((V)(174D))), ((V)(1D))), Arr(Add(XE_287, ((V)(30D))), ((V)(2D)))), "forEach", ref _ic[106], Fn((V _arrowThis678, int _argc667, V _a669, V _a670, V _a671, V _a672, V[] _rest668) => {
V top_679 = default;
V bot_680 = default;
V x_675 = default;
V j_677 = default;
{ V _t673 = ListOf(_a669);
{ V _t674 = GetIdx(_t673, 0D);
x_675 = _t674; }
{ V _t676 = GetIdx(_t673, 1D);
j_677 = _t676; }
}
top_679 = (Gt(x_675, XE_287) ? Q0_288 : Y0_285);
bot_680 = (Gt(x_675, XE_287) ? Q1_289 : Y1_286);
s_272.V(Call(P_24, V.Undef, Call(rr_30, V.Undef, x_675, Add(top_679, ((V)((SEqN(j_677, 1D) ? 8D : 1D)))), ((V)(8D)), ((V)(((ToNum(bot_680) - ToNum(top_679)) - (SEqN(j_677, 1D) ? 9D : 2D)))), ((V)(0.5))), Call(NM_257, V.Undef, ((V)("#1a5a7a")), ((V)(0.5))), Call(NM_257, V.Undef, ((V)("#3a3020")), ((V)(0.5))), ((V)(0.8))));
return default;
}, 1, "", true));
}
if (Truthy(snowy_254)) {
s_272.V(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Add(X0_284, ((V)(8D)))), " ", ToStr(Add(Y0_285, ((V)(2D)))), "H", ToStr(XE_287), "V", ToStr(Add(Q0_288, ((V)(2D)))), "H", NumStr((ToNum(XP_290) - 2D))))), ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)(" opacity=\"0.85\""))), InvokeC(Call(rep_20, V.Undef, ((V)(8D)), Fn((V _arrowThis688, int _argc681, V i_687, V _a684, V _a685, V _a686, V[] _rest682) => {
return Call(P_24, V.Undef, Call(ell_29, V.Undef, Add(Add(X0_284, ((V)(40D))), ((V)((ToNum(i_687) * 36D)))), (NumTruthy((ToNum(i_687) % 2D)) ? Add(Y0_285, ((V)(6D))) : ((V)((ToNum(Y1_286) - 5D)))), ((V)(7D)), ((V)(2D))), ((V)("#ffffff")), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.75\"")));
}, 1, "", true)), "join", ref _ic[107], ((V)("")))));
}
railPosts_298 = Arr();
{
V x_689 = default;
x_689 = Add(X0_284, ((V)(24D)));
while (true) {
if (!(Le(x_689, XE_287))) break;
InvokeC(railPosts_298, "push", ref _ic[108], Arr(x_689, Y0_285));
x_689 = Add(x_689, ((V)(36D)));
}
}
InvokeC(railPosts_298, "push", ref _ic[109], Arr(XE_287, Q0_288), Arr(Add(XE_287, ((V)(43D))), Q0_288), Arr(((V)((ToNum(XP_290) - 2D))), Q0_288));
if (SEqS(GetC(PR_283, "rail", ref _ic[110]), "rope")) {
JsStrBuf rp_691 = null;
InvokeC(railPosts_298, "forEach", ref _ic[111], Fn((V _arrowThis703, int _argc692, V _a694, V _a695, V _a696, V _a697, V[] _rest693) => {
V x_700 = default;
V y_702 = default;
{ V _t698 = ListOf(_a694);
{ V _t699 = GetIdx(_t698, 0D);
x_700 = _t699; }
{ V _t701 = GetIdx(_t698, 1D);
y_702 = _t701; }
}
return ((V)(s_272.V(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(x_700) - 1.8))), ((V)((ToNum(y_702) - 16D))), ((V)(3.6)), ((V)(16D)), ((V)(1D))), pp_296, Call(NM_257, V.Undef, ((V)("#3a2614")), ((V)(0.5))), ((V)(0.8)))).Str));
}, 1, "", true));
rp_691 = JsStrBuf.Local("");
{
double i_704 = 0;
i_704 = 0D;
while (true) {
if (!((i_704 < (ToNum(GetC(railPosts_298, "length", ref _ic[112])) - 1D)))) break;
V a_706 = default;
V b_707 = default;
a_706 = GetIdx(railPosts_298, i_704);
b_707 = GetIdx(railPosts_298, (i_704 + 1D));
rp_691.S(string.Concat("M", ToStr(GetIdx(a_706, 0D)), " ", NumStr((ToNum(GetIdx(a_706, 1D)) - 13D)), "Q", NumStr((ToNum(Add(GetIdx(a_706, 0D), GetIdx(b_707, 0D))) / 2D)), " ", NumStr(((ToNum(Add(GetIdx(a_706, 1D), GetIdx(b_707, 1D))) / 2D) - 7D)), " ", ToStr(GetIdx(b_707, 0D)), " ", NumStr((ToNum(GetIdx(b_707, 1D)) - 13D))));
i_704++;
}
}
s_272.V(Call(P_24, V.Undef, ((V)(rp_691.Str)), ((V)("none")), Call(NM_257, V.Undef, ((V)("#e2c890")), ((V)(0.5))), ((V)(1.8))));
s_272.S(string.Concat("<g transform=\"translate(", NumStr((ToNum(XP_290) - 14D)), " ", NumStr((ToNum(Q0_288) - 6D)), ")\">", ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(7D))), ((V)("none")), Call(NM_257, V.Undef, ((V)("#e2554a")), ((V)(0.45))), ((V)(3.4)))), ToStr(Call(P_24, V.Undef, ((V)("M-7 0H-4M4 0H7M0 -7V-4M0 4V7")), ((V)("none")), Call(NM_257, V.Undef, ((V)("#ffffff")), ((V)(0.45))), ((V)(3.4)))), "</g>"));
} else {
if (Truthy(GetC(PR_283, "rail", ref _ic[113]))) {
V rc_708 = default;
V ro_709 = default;
double ht_710 = 0;
JsStrBuf bal_711 = null;
rc_708 = Call(NM_257, V.Undef, ((V)((SEqS(GetC(PR_283, "rail", ref _ic[115]), "white") ? "#ffffff" : (SEqS(GetC(PR_283, "rail", ref _ic[114]), "teak") ? "#8a4e24" : "#e2b14a")))), ((V)(0.45)));
ro_709 = Call(NM_257, V.Undef, ((V)((SEqS(GetC(PR_283, "rail", ref _ic[117]), "white") ? "#9aa4b0" : (SEqS(GetC(PR_283, "rail", ref _ic[116]), "teak") ? "#4a2810" : "#9a6a10")))), ((V)(0.45)));
ht_710 = (SEqS(GetC(PR_283, "rail", ref _ic[118]), "gold") ? 20D : 16D);
bal_711 = new JsStrBuf("");
InvokeC(railPosts_298, "forEach", ref _ic[119], Fn((V _arrowThis723, int _argc712, V _a714, V _a715, V _a716, V _a717, V[] _rest713) => {
V x_720 = default;
V y_722 = default;
{ V _t718 = ListOf(_a714);
{ V _t719 = GetIdx(_t718, 0D);
x_720 = _t719; }
{ V _t721 = GetIdx(_t718, 1D);
y_722 = _t721; }
}
return ((V)(bal_711.V(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(x_720) - 2D))), ((V)((ToNum(y_722) - ht_710))), ((V)(4D)), ((V)(ht_710)), ((V)(1D))), rc_708, ro_709, ((V)(0.8)))).Str));
}, 1, "", true));
{
double i_724 = 0;
i_724 = 0D;
while (true) {
if (!((i_724 < (ToNum(GetC(railPosts_298, "length", ref _ic[120])) - 1D)))) break;
V a_726 = default;
V b_727 = default;
a_726 = GetIdx(railPosts_298, i_724);
b_727 = GetIdx(railPosts_298, (i_724 + 1D));
{
double k_728 = 0;
k_728 = 1D;
while (true) {
if (!((k_728 < 4D))) break;
V x_730 = default;
V y_731 = default;
x_730 = Add(GetIdx(a_726, 0D), ((V)((((ToNum(GetIdx(b_727, 0D)) - ToNum(GetIdx(a_726, 0D))) * k_728) / 4D))));
y_731 = Add(GetIdx(a_726, 1D), ((V)((((ToNum(GetIdx(b_727, 1D)) - ToNum(GetIdx(a_726, 1D))) * k_728) / 4D))));
bal_711.V((SEqS(GetC(PR_283, "rail", ref _ic[121]), "gold") ? Call(P_24, V.Undef, Call(ell_29, V.Undef, x_730, ((V)((ToNum(y_731) - (ht_710 / 2D)))), ((V)(1.6)), ((V)(((ht_710 / 2D) - 1D)))), rc_708, ro_709, ((V)(0.5))) : Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, x_730)), " ", ToStr(Call(f1_10, V.Undef, y_731)), "V", ToStr(Call(f1_10, V.Undef, ((V)(((ToNum(y_731) - ht_710) + 3D)))))))), ((V)("none")), rc_708, ((V)(1.3)))));
k_728++;
}
}
i_724++;
}
}
s_272.S(bal_711.Str).V(Call(P_24, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(railPosts_298, "map", ref _ic[122], Fn((V _arrowThis739, int _argc732, V q_738, V _a735, V _a736, V _a737, V[] _rest733) => {
return ((V)(JsStrBuf.Begin().V(GetIdx(q_738, 0D)).S(" ").N((ToNum(GetIdx(q_738, 1D)) - ht_710)).End()));
}, 1, "", true)), "join", ref _ic[123], ((V)("L")))).End())), ((V)("none")), ro_709, ((V)(4.2)))).V(Call(P_24, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(railPosts_298, "map", ref _ic[124], Fn((V _arrowThis747, int _argc740, V q_746, V _a743, V _a744, V _a745, V[] _rest741) => {
return ((V)(JsStrBuf.Begin().V(GetIdx(q_746, 0D)).S(" ").N((ToNum(GetIdx(q_746, 1D)) - ht_710)).End()));
}, 1, "", true)), "join", ref _ic[125], ((V)("L")))).End())), ((V)("none")), rc_708, ((V)(2.6))));
if (SEqS(GetC(PR_283, "rail", ref _ic[126]), "teak")) {
JsStrBuf bn_748 = null;
InvokeC(Arr(Add(XE_287, ((V)(4D))), ((V)((ToNum(XP_290) - 4D)))), "forEach", ref _ic[127], Fn((V _arrowThis757, int _argc749, V x_755, V j_756, V _a753, V _a754, V[] _rest750) => {
s_272.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(x_755), " ", ToStr(Q0_288), "V", NumStr((ToNum(Q0_288) - 52D))))), ((V)("none")), Call(NM_257, V.Undef, ((V)("#f4f1ea")), ((V)(0.45))), ((V)(2D)))).S(string.Concat("<g transform=\"translate(", ToStr(x_755), " ", NumStr((ToNum(Q0_288) - 52D)), ")\">", ToStr(Call(P_24, V.Undef, ((V)("M0 0L16 4L0 9Z")), Call(NM_257, V.Undef, ((V)((Truthy(j_756) ? "#3f7fc8" : "#e2554a"))), ((V)(0.45))), Call(NM_257, V.Undef, ((V)("#2a2a40")), ((V)(0.5))), ((V)(0.8)), ((V)("")))), "</g>"));
return default;
}, 2, "", true));
bn_748 = new JsStrBuf("");
Call(rep_20, V.Undef, ((V)(9D)), Fn((V _arrowThis765, int _argc758, V i_764, V _a761, V _a762, V _a763, V[] _rest759) => {
double t_766 = 0;
V x_767 = default;
double y_768 = 0;
t_766 = (ToNum(Add(i_764, ((V)(0.5)))) / 9D);
x_767 = Add(Add(XE_287, ((V)(4D))), ((V)((((ToNum(XP_290) - ToNum(XE_287)) - 8D) * t_766))));
y_768 = ((ToNum(Q0_288) - 48D) + (FdLibm.Sin((t_766 * PI_14)) * 8D));
bn_748.S(string.Concat("<path d=\"M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_767) - 3D))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_768)))), "L", ToStr(Call(f1_10, V.Undef, Add(x_767, ((V)(3D))))), " ", ToStr(Call(f1_10, V.Undef, ((V)(y_768)))), "L", ToStr(Call(f1_10, V.Undef, x_767)), " ", ToStr(Call(f1_10, V.Undef, ((V)((y_768 + 7D))))), "Z\" fill=\"", ToStr(Call(NM_257, V.Undef, GetIdx(Arr(((V)("#e2554a")), ((V)("#ffd23f")), ((V)("#3f7fc8")), ((V)("#ffffff"))), (ToNum(i_764) % 4D)), ((V)(0.45)))), "\"/>"));
return default;
}, 1, "", true));
s_272.V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Add(XE_287, ((V)(4D)))), " ", NumStr((ToNum(Q0_288) - 48D)), "Q", NumStr((ToNum(Add(XE_287, XP_290)) / 2D)), " ", NumStr((ToNum(Q0_288) - 36D)), " ", NumStr((ToNum(XP_290) - 4D)), " ", NumStr((ToNum(Q0_288) - 48D))))), ((V)("none")), Call(NM_257, V.Undef, ((V)("#3a2a20")), ((V)(0.5))), ((V)(0.8)))).S(string.Concat("<g>", ToStr(Call(AT_25, V.Undef, ((V)("skewX")), ((V)("-3;3;-3")), ((V)(2.4)), ((V)(0D)), Call(SPL_27, V.Undef, ((V)(2D))))), bn_748.Str, "</g>"));
InvokeC(Arr(Add(X0_284, ((V)(80D))), Add(X0_284, ((V)(160D))), ((V)((ToNum(XE_287) - 20D)))), "forEach", ref _ic[128], Fn((V _arrowThis776, int _argc769, V x_775, V _a772, V _a773, V _a774, V[] _rest770) => {
return ((V)(s_272.V(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(x_775) - 4D))), ((V)((ToNum(Y1_286) - 4D))), ((V)(8D)), ((V)(2.6)), ((V)(1.2))), Call(NM_257, V.Undef, ((V)("#e2b14a")), ((V)(0.4))), Call(NM_257, V.Undef, ((V)("#8a5d00")), ((V)(0.4))), ((V)(0.6)))).Str));
}, 1, "", true));
}
if ((SEqS(GetC(PR_283, "rail", ref _ic[129]), "white") || SEqS(GetC(PR_283, "rail", ref _ic[130]), "gold"))) {
V lamps_777 = default;
lamps_777 = (SEqS(GetC(PR_283, "rail", ref _ic[131]), "gold") ? Arr(Arr(Add(X0_284, ((V)(60D))), Y0_285), Arr(((V)((ToNum(XE_287) - 10D))), Y0_285), Arr(Add(XE_287, ((V)(4D))), Q0_288), Arr(((V)((ToNum(XP_290) - 4D))), Q0_288)) : Arr(Arr(Add(X0_284, ((V)(90D))), Y0_285), Arr(((V)((ToNum(XE_287) - 40D))), Y0_285), Arr(((V)((ToNum(XP_290) - 6D))), Q0_288)));
InvokeC(lamps_777, "forEach", ref _ic[135], Fn((V _arrowThis789, int _argc778, V _a780, V _a781, V _a782, V _a783, V[] _rest779) => {
double H_790 = 0;
V lc_791 = default;
V x_786 = default;
V y_788 = default;
{ V _t784 = ListOf(_a780);
{ V _t785 = GetIdx(_t784, 0D);
x_786 = _t785; }
{ V _t787 = GetIdx(_t784, 1D);
y_788 = _t787; }
}
H_790 = (SEqS(GetC(PR_283, "rail", ref _ic[132]), "gold") ? 46D : 40D);
lc_791 = ((V)((SEqS(GetC(PR_283, "rail", ref _ic[133]), "gold") ? "#e2b14a" : "#2c2d31")));
s_272.V(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(x_786), " ", ToStr(y_788), "V", NumStr((ToNum(y_788) - H_790))))), ((V)("none")), Call(NM_257, V.Undef, lc_791, ((V)(0.4))), ((V)(2.6))), (SEqS(GetC(PR_283, "rail", ref _ic[134]), "gold") ? Add(Call(P_24, V.Undef, ((V)(string.Concat("M", NumStr((ToNum(x_786) - 5D)), " ", NumStr((ToNum(y_788) - H_790)), "h10l-2 -10h-6Z"))), Call(NM_257, V.Undef, ((V)("#fff1b8")), ((V)((Truthy(nt_249) ? 0D : 0.3)))), Call(NM_257, V.Undef, ((V)("#9a6a10")), ((V)(0.4))), ((V)(1D))), Call(P_24, V.Undef, ((V)(string.Concat("M", NumStr((ToNum(x_786) - 6D)), " ", NumStr(((ToNum(y_788) - H_790) - 10D)), "h12l-6 -6Z"))), Call(NM_257, V.Undef, ((V)("#e2b14a")), ((V)(0.4))))) : Add(Call(P_24, V.Undef, Call(circ_28, V.Undef, x_786, ((V)(((ToNum(y_788) - H_790) - 3D))), ((V)(4.4))), Call(NM_257, V.Undef, ((V)("#fff6c8")), ((V)((Truthy(nt_249) ? 0D : 0.3)))), Call(NM_257, V.Undef, ((V)("#2c2d31")), ((V)(0.4))), ((V)(1.2))), Call(P_24, V.Undef, ((V)(string.Concat("M", NumStr((ToNum(x_786) - 5D)), " ", NumStr(((ToNum(y_788) - H_790) - 6D)), "h10"))), ((V)("none")), Call(NM_257, V.Undef, ((V)("#2c2d31")), ((V)(0.4))), ((V)(2D)))))));
if (Truthy(nt_249)) {
s_272.S(string.Concat("<circle cx=\"", ToStr(x_786), "\" cy=\"", NumStr(((ToNum(y_788) - H_790) - 5D)), "\" r=\"26\" fill=\"url(#bzGlow)\"/>"));
}
return default;
}, 1, "", true));
}
}
}
s_272.S(string.Concat("<g transform=\"translate(", NumStr((ToNum(XP_290) - 40D)), " ", ToStr(Add(Q0_288, ((V)(5D)))), ")\">", ToStr(Call(P_24, V.Undef, ((V)("M-6 -9L-5 0H5L6 -9Z")), Call(NM_257, V.Undef, ((V)("#9aa4ac")), ((V)(0.45))), Call(NM_257, V.Undef, ((V)("#4a5058")), ((V)(0.45))), ((V)(1D)))), ToStr(Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)(0D)), ((V)((-9D))), ((V)(6D)), ((V)(1.8))), Call(NM_257, V.Undef, ((V)("#2a5a7a")), ((V)(0.45))), Call(NM_257, V.Undef, ((V)("#4a5058")), ((V)(0.45))), ((V)(0.8)))), ToStr(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)(9D)), ((V)((-6D))), ((V)(12D)), ((V)(7D)), ((V)(1.5))), Call(NM_257, V.Undef, ((V)("#3f9a5a")), ((V)(0.45))), Call(NM_257, V.Undef, ((V)("#1e5a32")), ((V)(0.45))), ((V)(0.8)))), ToStr(Call(P_24, V.Undef, ((V)("M-12 -1L-2 -34")), ((V)("none")), Call(NM_257, V.Undef, ((V)("#6a4a2a")), ((V)(0.45))), ((V)(1.4)))), ToStr(Call(P_24, V.Undef, ((V)("M-2 -34Q4 -20 2 -6")), ((V)("none")), Call(NM_257, V.Undef, ((V)("#ffffff")), ((V)(0.45))), ((V)(0.5)), ((V)(" opacity=\"0.8\"")))), "</g>"));
glow_299 = Fn((V _arrowThis802, int _argc792, V x_798, V y_799, V r_800, V c_801, V[] _rest793) => {
return ((V)((Truthy(nt_249) ? string.Concat("<circle cx=\"", ToStr(Call(f1_10, V.Undef, x_798)), "\" cy=\"", ToStr(Call(f1_10, V.Undef, y_799)), "\" r=\"", ToStr(Call(f1_10, V.Undef, r_800)), "\" fill=\"url(#", ToStr((c_801 is var _t803 && Truthy(_t803) ? _t803 : ((V)("bzGlow")))), ")\"/>") : "")));
}, 4, "", true);
if ((lt_252 == 1D)) {
V lx_804 = default;
V ly_805 = default;
lx_804 = Add(X0_284, ((V)(30D)));
ly_805 = Y0_285;
s_272.V(Add(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(lx_804), " ", ToStr(ly_805), "L", NumStr((ToNum(lx_804) - 2D)), " ", NumStr((ToNum(ly_805) - 32D)), "L", ToStr(Add(lx_804, ((V)(4D)))), " ", NumStr((ToNum(ly_805) - 32D)), "L", ToStr(Add(lx_804, ((V)(5D)))), " ", ToStr(ly_805), "Z"))), Call(NM_257, V.Undef, ((V)("#9a7a56")), ((V)(0.5))), Call(NM_257, V.Undef, ((V)("#4a3a28")), ((V)(0.5))), ((V)(1D))), Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(lx_804) - 4D))), ((V)((ToNum(ly_805) - 36D))), ((V)(12D)), ((V)(7D)), ((V)(2D))), Call(NM_257, V.Undef, ((V)("#3a3d44")), ((V)(0.5))), ((V)("")), ((V)(0D)))), Call(P_24, V.Undef, Call(rr_30, V.Undef, lx_804, ((V)((ToNum(ly_805) - 30D))), ((V)(4D)), ((V)(3D)), ((V)(1D))), Call(NM_257, V.Undef, ((V)("#c9c9c9")), ((V)(0.5))))));
if (Truthy(nt_249)) {
s_272.V(Call(glow_299, V.Undef, Add(lx_804, ((V)(8D))), ((V)((ToNum(ly_805) - 33D))), ((V)(22D))));
}
} else {
if ((lt_252 == 2D)) {
InvokeC(Arr(Arr(Add(X0_284, ((V)(40D))), Y0_285), Arr(Add(X0_284, ((V)(110D))), Y0_285), Arr(((V)((ToNum(XE_287) - 20D))), Y0_285), Arr(((V)((ToNum(XP_290) - 10D))), Q0_288)), "forEach", ref _ic[136], Fn((V _arrowThis817, int _argc806, V _a808, V _a809, V _a810, V _a811, V[] _rest807) => {
V x_814 = default;
V y_816 = default;
{ V _t812 = ListOf(_a808);
{ V _t813 = GetIdx(_t812, 0D);
x_814 = _t813; }
{ V _t815 = GetIdx(_t812, 1D);
y_816 = _t815; }
}
s_272.V(Add(Add(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(x_814), " ", ToStr(y_816), "V", NumStr((ToNum(y_816) - 12D))))), ((V)("none")), Call(NM_257, V.Undef, ((V)("#3a3d44")), ((V)(0.5))), ((V)(1.6))), Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(x_814) - 3.5))), ((V)((ToNum(y_816) - 19D))), ((V)(7D)), ((V)(7D)), ((V)(1.5))), Call(NM_257, V.Undef, ((V)((Truthy(nt_249) ? "#fff6c8" : "#e6eef2"))), ((V)(0.3))), Call(NM_257, V.Undef, ((V)("#3a3d44")), ((V)(0.5))), ((V)(0.8)))), Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((ToNum(x_814) - 4.5))), ((V)((ToNum(y_816) - 21D))), ((V)(9D)), ((V)(2.5)), ((V)(1D))), Call(NM_257, V.Undef, ((V)("#2a5aa8")), ((V)(0.4))))), Call(glow_299, V.Undef, x_814, ((V)((ToNum(y_816) - 15D))), ((V)(20D)))));
return default;
}, 1, "", true));
} else {
if ((lt_252 == 3D)) {
InvokeC(Arr(Arr(Add(X0_284, ((V)(10D))), ((V)((ToNum(Y0_285) - 2D)))), Arr(((V)((ToNum(XE_287) - 10D))), ((V)((ToNum(Y0_285) - 2D)))), Arr(((V)((ToNum(XP_290) - 8D))), ((V)((ToNum(Q0_288) - 2D))))), "forEach", ref _ic[137], Fn((V _arrowThis830, int _argc818, V _a820, V i_824, V _a822, V _a823, V[] _rest819) => {
double k_831 = 0;
double fy_832 = 0;
V x_827 = default;
V y_829 = default;
{ V _t825 = ListOf(_a820);
{ V _t826 = GetIdx(_t825, 0D);
x_827 = _t826; }
{ V _t828 = GetIdx(_t825, 1D);
y_829 = _t828; }
}
k_831 = H163(ToNum(y_829));
s_272.V(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", NumStr((ToNum(x_827) - (1.6 * k_831))), " ", ToStr(y_829), "L", NumStr((ToNum(x_827) - (1.2 * k_831))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_829) - (34D * k_831)))))), "H", ToStr(Call(f1_10, V.Undef, Add(x_827, ((V)((1.2 * k_831)))))), "L", ToStr(Call(f1_10, V.Undef, Add(x_827, ((V)((1.6 * k_831)))))), " ", ToStr(y_829), "Z"))), Call(NM_257, V.Undef, ((V)("#8a6a3e")), ((V)(0.5))), Call(NM_257, V.Undef, ((V)("#4a3018")), ((V)(0.5))), ((V)(0.8))), Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_827) - (4D * k_831)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_829) - (34D * k_831)))))), "L", ToStr(Call(f1_10, V.Undef, Add(x_827, ((V)((4D * k_831)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_829) - (34D * k_831)))))), "L", ToStr(Call(f1_10, V.Undef, Add(x_827, ((V)((3D * k_831)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_829) - (41D * k_831)))))), "L", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_827) - (3D * k_831)))))), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(y_829) - (41D * k_831)))))), "Z"))), Call(NM_257, V.Undef, ((V)("#c49a5a")), ((V)(0.5))), Call(NM_257, V.Undef, ((V)("#6a4a20")), ((V)(0.5))), ((V)(0.8)))));
fy_832 = (ToNum(y_829) - (41D * k_831));
s_272.S(string.Concat("<g transform=\"translate(", ToStr(x_827), " ", ToStr(Call(f1_10, V.Undef, ((V)(fy_832)))), ") scale(", NumStr(H363(k_831)), ")\"><path d=\"M0 -12C4 -7 4 -3 0 0C-4 -3 -4 -7 0 -12Z\" fill=\"#ff8a2a\">", ToStr(Call(AN_26, V.Undef, ((V)("d")), ((V)("M0 -12C4 -7 4 -3 0 0C-4 -3 -4 -7 0 -12Z;M1 -14C5 -8 4 -3 0 0C-4 -3 -3 -8 1 -14Z;M-1 -11C3 -7 4 -3 0 0C-4 -3 -4 -6 -1 -11Z;M0 -12C4 -7 4 -3 0 0C-4 -3 -4 -7 0 -12Z")), ((V)(0.9)), ((V)(((-ToNum(i_824)) * 0.2))))), "</path><path d=\"M0 -7C2 -4 2 -2 0 0C-2 -2 -2 -4 0 -7Z\" fill=\"#ffe9a0\"/></g>")).V(Call(glow_299, V.Undef, x_827, ((V)((fy_832 - 4D))), ((V)(22D)))).S((Truthy(nt_249) ? "" : string.Concat("<circle cx=\"", ToStr(x_827), "\" cy=\"", ToStr(Call(f1_10, V.Undef, ((V)((fy_832 - 4D))))), "\" r=\"8\" fill=\"url(#bzGlow)\" opacity=\"0.5\"/>")));
return default;
}, 2, "", true));
} else {
if ((lt_252 == 4D)) {
V C_833 = default;
V line_834 = default;
C_833 = Arr(((V)("#ff9d4a")), ((V)("#ffd66b")), ((V)("#ff7aa0")), ((V)("#6ac8ff")), ((V)("#a6f06a")));
line_834 = Fn((V _arrowThis848, int _argc835, V x0_841, V y0_842, V ym_843, V x1_844, V[] _rest836) => {
double xm_849 = 0;
V t_850 = default;
V y1_845 = default;
V n_846 = default;
V seed_847 = default;
y1_845 = (_argc835 > 4 ? _rest836[0] : V.Undef);
n_846 = (_argc835 > 5 ? _rest836[1] : V.Undef);
seed_847 = (_argc835 > 6 ? _rest836[2] : V.Undef);
xm_849 = (ToNum(Add(x0_841, x1_844)) / 2D);
t_850 = Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(x0_841), " ", ToStr(y0_842), "Q", NumStr(xm_849), " ", ToStr(ym_843), " ", ToStr(x1_844), " ", ToStr(y1_845)))), ((V)("none")), Call(NM_257, V.Undef, ((V)("#4a3a30")), ((V)(0.5))), ((V)(1D)));
Call(rep_20, V.Undef, n_846, Fn((V _arrowThis858, int _argc851, V i_857, V _a854, V _a855, V _a856, V[] _rest852) => {
double u_859 = 0;
double bx_860 = 0;
double by_861 = 0;
V c_862 = default;
double h_863 = 0;
u_859 = (ToNum(Add(i_857, ((V)(0.5)))) / ToNum(n_846));
bx_860 = (((((1D - u_859) * (1D - u_859)) * ToNum(x0_841)) + (((2D * (1D - u_859)) * u_859) * xm_849)) + ((u_859 * u_859) * ToNum(x1_844)));
by_861 = (((((1D - u_859) * (1D - u_859)) * ToNum(y0_842)) + (((2D * (1D - u_859)) * u_859) * ToNum(ym_843))) + ((u_859 * u_859) * ToNum(y1_845)));
c_862 = GetIdx(C_833, (ToNum(Add(i_857, seed_847)) % 5D));
h_863 = (6D + ((ToNum(i_857) % 2D) * 2D));
t_850 = ((V)(JsStrBuf.Begin().V(t_850).V(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)(bx_860)))), " ", ToStr(Call(f1_10, V.Undef, ((V)(by_861)))), "v3"))), ((V)("none")), Call(NM_257, V.Undef, ((V)("#4a3a30")), ((V)(0.5))), ((V)(0.8)))).S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_10, V.Undef, ((V)(bx_860)))), " ", ToStr(Call(f1_10, V.Undef, ((V)((by_861 + 3D))))), ")\"><g>", ToStr(Call(AT_25, V.Undef, ((V)("rotate")), ((V)("-6;6;-6")), ((V)(2.6)), ((V)(((-ToNum(i_857)) * 0.3))), Call(SPL_27, V.Undef, ((V)(2D))))), ToStr(Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)(0D)), ((V)(h_863)), ((V)((h_863 * 0.8))), ((V)(h_863))), Call(NM_257, V.Undef, c_862, ((V)((Truthy(nt_249) ? 0D : 0.35)))), Call(NM_257, V.Undef, Call(shade_12, V.Undef, c_862, ((V)(0.6))), ((V)(0.4))), ((V)(0.8)))), ToStr(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)(((-h_863) * 0.8))))), " ", NumStr(h_863), "H", ToStr(Call(f1_10, V.Undef, ((V)((h_863 * 0.8)))))))), ((V)("none")), Call(NM_257, V.Undef, Call(shade_12, V.Undef, c_862, ((V)(0.7))), ((V)(0.4))), ((V)(0.6)))), "</g></g>")).V(Call(glow_299, V.Undef, ((V)(bx_860)), ((V)(((by_861 + 3D) + h_863))), ((V)(16D)))).End()));
return default;
}, 1, "", true));
return t_850;
return default;
}, 7, "", true);
s_272.V(Add(Add(Call(P_24, V.Undef, ((V)(string.Concat("M", ToStr(Add(X0_284, ((V)(24D)))), " ", ToStr(Y0_285), "V", NumStr((ToNum(Y0_285) - 34D)), "M", ToStr(XE_287), " ", ToStr(Y0_285), "V", NumStr((ToNum(Y0_285) - 34D)), "M", NumStr((ToNum(XP_290) - 4D)), " ", ToStr(Q0_288), "V", NumStr((ToNum(Q0_288) - 34D))))), ((V)("none")), Call(NM_257, V.Undef, ((V)("#8a6a48")), ((V)(0.5))), ((V)(2D))), Call(line_834, V.Undef, Add(X0_284, ((V)(24D))), ((V)((ToNum(Y0_285) - 32D))), ((V)((ToNum(Y0_285) - 16D))), XE_287, ((V)((ToNum(Y0_285) - 32D))), ((V)(8D)), ((V)(2D)))), Call(line_834, V.Undef, XE_287, ((V)((ToNum(Y0_285) - 32D))), ((V)((ToNum(Q0_288) - 22D))), ((V)((ToNum(XP_290) - 4D))), ((V)((ToNum(Q0_288) - 32D))), ((V)(3D)), ((V)(1D)))));
} else {
if ((lt_252 == 5D)) {
Call(rep_20, V.Undef, ((V)(7D)), Fn((V _arrowThis871, int _argc864, V i_870, V _a867, V _a868, V _a869, V[] _rest865) => {
double x_872 = 0;
double y_873 = 0;
x_872 = (560D + ((ToNum(i_870) * 47D) % 260D));
y_873 = (120D + ((ToNum(i_870) * 53D) % 200D));
if (Truthy(Call(nearPier_45, V.Undef, ((V)(x_872)), ((V)(y_873))))) {
return default;
}
s_272.S(string.Concat("<g transform=\"translate(", NumStr(x_872), " ", NumStr(y_873), ")\"><g>", ToStr(Call(AT_25, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;", NumStr((NumTruthy((ToNum(i_870) % 2D)) ? 6D : (-6D))), " -8;0 0"))), ((V)((4D + (ToNum(i_870) * 0.6)))), ((V)((-ToNum(i_870)))), Call(SPL_27, V.Undef, ((V)(2D))))), "<circle r=\"", NumStr((Truthy(nt_249) ? 14D : 8D)), "\" fill=\"url(#bzCyan)\"/><circle r=\"2.4\" fill=\"#e8ffff\"/></g></g>"));
return default;
}, 1, "", true));
}
}
}
}
}
if (Truthy(rainy_253)) {
V Rr_874 = default;
Rr_874 = Call(rng_19, V.Undef, ((V)("rain")));
s_272.S(string.Concat("<g opacity=\"0.55\">", "")).V(InvokeC(Call(rep_20, V.Undef, ((V)(70D)), Fn((V _arrowThis882, int _argc875, V i_881, V _a878, V _a879, V _a880, V[] _rest876) => {
double x_883 = 0;
double dd_884 = 0;
x_883 = (ToNum(Call(Rr_874, V.Undef)) * 900D);
dd_884 = (0.5 + (ToNum(Call(Rr_874, V.Undef)) * 0.35));
return ((V)(string.Concat("<path d=\"M0 0l-4 12\" stroke=\"#e6eef4\" stroke-width=\"1.1\" stroke-linecap=\"round\"><animateTransform attributeName=\"transform\" type=\"translate\" values=\"", ToStr(Call(f1_10, V.Undef, ((V)(x_883)))), " -60;", ToStr(Call(f1_10, V.Undef, ((V)((x_883 - 30D))))), " 400\" dur=\"", NumStr(H363(dd_884)), "s\" begin=\"", NumStr(H363(((-ToNum(Call(Rr_874, V.Undef))) * dd_884))), "s\" repeatCount=\"indefinite\"/></path>")));
return default;
}, 1, "", true)), "join", ref _ic[138], ((V)("")))).S(string.Concat("</g>", ""));
}
if (Truthy(snowy_254)) {
V Rs_885 = default;
Rs_885 = Call(rng_19, V.Undef, ((V)("snowf")));
s_272.V(InvokeC(Call(rep_20, V.Undef, ((V)(54D)), Fn((V _arrowThis893, int _argc886, V i_892, V _a889, V _a890, V _a891, V[] _rest887) => {
double x_894 = 0;
double w_895 = 0;
double dd_896 = 0;
x_894 = ((ToNum(Call(Rs_885, V.Undef)) * 870D) - 10D);
w_895 = (8D + (ToNum(Call(Rs_885, V.Undef)) * 14D));
dd_896 = (7D + (ToNum(Call(Rs_885, V.Undef)) * 6D));
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_10, V.Undef, ((V)((1.2 + (ToNum(Call(Rs_885, V.Undef)) * 1.8)))))), "\" fill=\"#ffffff\" opacity=\"0.9\"><animateTransform attributeName=\"transform\" type=\"translate\" values=\"", ToStr(Call(f1_10, V.Undef, ((V)(x_894)))), " -60;", ToStr(Call(f1_10, V.Undef, ((V)((x_894 + w_895))))), " 110;", ToStr(Call(f1_10, V.Undef, ((V)((x_894 - w_895))))), " 260;", ToStr(Call(f1_10, V.Undef, ((V)((x_894 + (w_895 * 0.5)))))), " 400\" dur=\"", NumStr(H363(dd_896)), "s\" begin=\"", NumStr(H363(((-ToNum(Call(Rs_885, V.Undef))) * dd_896))), "s\" repeatCount=\"indefinite\"/></circle>")));
return default;
}, 1, "", true)), "join", ref _ic[139], ((V)(""))));
}
if (Truthy((sunny_255 is var _t897 && !Truthy(_t897) ? _t897 : (!(Truthy(nt_249)) ? V.True : V.False)))) {
s_272.V(InvokeC(Call(rep_20, V.Undef, ((V)(2D)), Fn((V _arrowThis905, int _argc898, V i_904, V _a901, V _a902, V _a903, V[] _rest899) => {
return ((V)(string.Concat("<g>", string.Concat("<animateMotion dur=\"", NumStr((18D + (ToNum(i_904) * 7D))), "s\" begin=\"", NumStr(((-ToNum(i_904)) * 9D)), "s\" repeatCount=\"indefinite\" path=\"M-40 ", NumStr((10D + (ToNum(i_904) * 14D))), "C200 ", NumStr(((-20D) + (ToNum(i_904) * 10D))), " 500 ", NumStr((30D + (ToNum(i_904) * 6D))), " 900 ", NumStr(((-4D) + (ToNum(i_904) * 12D))), "\"/>"), "<path d=\"M-6 0Q-3 -3 0 0Q3 -3 6 0\" fill=\"none\" stroke=\"#4a5058\" stroke-width=\"1.4\" stroke-linecap=\"round\">", ToStr(Call(AN_26, V.Undef, ((V)("d")), ((V)("M-6 0Q-3 -3 0 0Q3 -3 6 0;M-6 -2Q-3 1 0 0Q3 1 6 -2;M-6 0Q-3 -3 0 0Q3 -3 6 0")), ((V)(0.6)), ((V)(((-ToNum(i_904)) * 0.2))))), "</path></g>")));
}, 1, "", true)), "join", ref _ic[140], ((V)(""))));
}
return NewObj(2).Put("defs", d_271).Put("body", ((V)(s_272.Str))).V;
return default;
}, 1, "scene", false);
thumb_59 = Fn((V _self906, int _argc907, V kind_913, V tier_914, V _a911, V _a912, V[] _rest908) => {
V o_915 = default;
V sc_916 = default;
V vb_917 = default;
if (_self906.IsNullish) _self906 = GlobalV;
o_915 = NewObj(5).Put("season", ((V)("sunny"))).Put("sand", (SEqS(kind_913, "ground") ? tier_914 : ((V)(3D)))).Put("pier", (SEqS(kind_913, "fence") ? tier_914 : ((V)(2D)))).Put("light", (SEqS(kind_913, "ylight") ? tier_914 : ((V)(0D)))).Put("night", (SEqS(kind_913, "ylight") ? V.True : V.False)).V;
sc_916 = Call(scene_58, V.Undef, o_915);
vb_917 = ((V)((SEqS(kind_913, "ground") ? "140 186 360 200" : (SEqS(kind_913, "fence") ? "470 150 382 140" : (SEqN(tier_914, 5D) ? "470 90 382 240" : (SEqN(tier_914, 1D) ? "280 40 200 120" : (SEqN(tier_914, 4D) ? "80 10 420 160" : "20 60 420 200")))))));
return ((V)(string.Concat("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"", ToStr(vb_917), "\" preserveAspectRatio=\"xMidYMid slice\"><defs>", ToStr(GetC(sc_916, "defs", ref _ic[141])), "</defs>", ToStr(GetC(sc_916, "body", ref _ic[142])), "</svg>")));
return default;
}, 2, "thumb", false);
shellSvg_61 = Fn((V _self918, int _argc919, V k_925, V _a922, V _a923, V _a924, V[] _rest920) => {
V a_926 = default;
V b_927 = default;
V body_928 = default;
if (_self918.IsNullish) _self918 = GlobalV;
{ V _t929 = GetIdx(SHELLK_60, (ToNum(k_925) % ToNum(GetC(SHELLK_60, "length", ref _ic[143]))));
{ V _t930 = ListOf(_t929);
{ V _t931 = GetIdx(_t930, 0D);
a_926 = _t931; }
{ V _t932 = GetIdx(_t930, 1D);
b_927 = _t932; }
} }
body_928 = ((V)((((ToNum(k_925) % 3D) == 0D) ? string.Concat(ToStr(Call(P_24, V.Undef, ((V)("M-9 3C-9-6 9-6 9 3Q0 6-9 3Z")), a_926, b_927, ((V)(1.2)))), ToStr(Call(P_24, V.Undef, ((V)("M0 4L0-4M-4 4L-2-4M4 4L2-4M-7 3L-5-2M7 3L5-2")), ((V)("none")), b_927, ((V)(0.8)))), ToStr(Call(P_24, V.Undef, Call(rr_30, V.Undef, ((V)((-3D))), ((V)(3D)), ((V)(6D)), ((V)(3D)), ((V)(1D))), a_926, b_927, ((V)(1D))))) : (((ToNum(k_925) % 3D) == 1D) ? string.Concat(ToStr(Call(P_24, V.Undef, ((V)("M-8 4Q-10-2-2-6Q8-8 9 0Q8 5 0 5Z")), a_926, b_927, ((V)(1.2)))), ToStr(Call(P_24, V.Undef, ((V)("M-6 2Q0-2 6 1M-4 -2Q2-4 6-2")), ((V)("none")), b_927, ((V)(0.8)))), ToStr(Call(P_24, V.Undef, ((V)("M8 0l4 3")), ((V)("none")), b_927, ((V)(1.4))))) : string.Concat(ToStr(Call(P_24, V.Undef, ((V)("M0-8L2.4-2.6L8-2.6L3.6 1L5.4 7L0 3.6L-5.4 7L-3.6 1L-8-2.6L-2.4-2.6Z")), a_926, b_927, ((V)(1.2)))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1.2))), b_927)))))));
return ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(G("encodeURIComponent"), V.Undef, ((V)(string.Concat("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"-14 -12 28 22\">", ToStr(Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(9D)), ((V)(2.4))), ((V)("#3a2210")), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.18\"")))), ToStr(body_928), ToStr(Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)((-3D))), ((V)((-2D))), ((V)(2.4)), ((V)(1.2))), ((V)("#ffffff")), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.6\"")))), "</svg>"))))).End()));
return default;
}, 1, "shellSvg", false);
snowmanSvg_62 = Fn((V _self933, int _argc934, V i_940, V _a937, V _a938, V _a939, V[] _rest935) => {
V sc_941 = default;
if (_self933.IsNullish) _self933 = GlobalV;
sc_941 = GetIdx(Arr(((V)("#e2554a")), ((V)("#3f7fc8")), ((V)("#4fae5a"))), (ToNum(i_940) % 3D));
return ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(G("encodeURIComponent"), V.Undef, ((V)(string.Concat("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"-30 -84 60 92\"><radialGradient id=\"sn\" cx=\"38%\" cy=\"32%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"1\" stop-color=\"#cfe0ea\"/></radialGradient>", ToStr(Call(P_24, V.Undef, Call(ell_29, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(22D)), ((V)(5D))), ((V)("#2a3a50")), ((V)("")), ((V)(0D)), ((V)(" opacity=\"0.2\"")))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)((-14D))), ((V)(19D))), ((V)("url(#sn)")), ((V)("#9ab4c6")), ((V)(1.5)))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)((-44D))), ((V)(14D))), ((V)("url(#sn)")), ((V)("#9ab4c6")), ((V)(1.5)))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)((-66D))), ((V)(10D))), ((V)("url(#sn)")), ((V)("#9ab4c6")), ((V)(1.5)))), ToStr(Call(P_24, V.Undef, ((V)("M-12 -56Q0 -50 12 -56L13 -51Q0 -45 -13 -51Z")), sc_941, Call(shade_12, V.Undef, sc_941, ((V)(0.6))), ((V)(1D)))), ToStr(Call(P_24, V.Undef, ((V)("M8 -52l4 14l-6 0Z")), sc_941, Call(shade_12, V.Undef, sc_941, ((V)(0.6))), ((V)(1D)))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)((-3.5))), ((V)((-69D))), ((V)(1.4))), ((V)("#2a2a30")))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(3.5)), ((V)((-69D))), ((V)(1.4))), ((V)("#2a2a30")))), ToStr(Call(P_24, V.Undef, ((V)("M0 -66l8 2l-8 2Z")), ((V)("#ff8a2a")), ((V)("#c4561c")), ((V)(0.6)))), ToStr(Call(P_24, V.Undef, ((V)("M-4 -61q4 3 8 0")), ((V)("none")), ((V)("#2a2a30")), ((V)(1.1)))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)((-42D))), ((V)(1.6))), ((V)("#2a2a30")))), ToStr(Call(P_24, V.Undef, Call(circ_28, V.Undef, ((V)(0D)), ((V)((-34D))), ((V)(1.6))), ((V)("#2a2a30")))), ToStr(Call(P_24, V.Undef, ((V)("M-13 -46L-26 -54M-24 -53l-2 -5M13 -46L26 -56M24 -55l3 -4")), ((V)("none")), ((V)("#7a5434")), ((V)(1.6)))), ToStr(Call(P_24, V.Undef, ((V)("M-10 -74H10L7 -76V-84H-7V-76Z")), ((V)("#2c2d31")), ((V)("#16171a")), ((V)(1D)))), ToStr(Call(P_24, V.Undef, ((V)("M-7 -77H7")), ((V)("none")), sc_941, ((V)(1.6)))), "</svg>"))))).End()));
return default;
}, 1, "snowmanSvg", false);
props_64 = Fn((V _self942, int _argc943, V o_949, V _a946, V _a947, V _a948, V[] _rest944) => {
V @out_950 = default;
if (_self942.IsNullish) _self942 = GlobalV;
@out_950 = Arr();
if (SEqS(GetC(o_949, "season", ref _ic[144]), "snowy")) {
InvokeC(SNOWMEN_63, "forEach", ref _ic[146], Fn((V _arrowThis963, int _argc951, V _a953, V i_957, V _a955, V _a956, V[] _rest952) => {
V x_960 = default;
V y_962 = default;
{ V _t958 = ListOf(_a953);
{ V _t959 = GetIdx(_t958, 0D);
x_960 = _t959; }
{ V _t961 = GetIdx(_t958, 1D);
y_962 = _t961; }
}
return InvokeC(@out_950, "push", ref _ic[145], NewObj(9).Put("id", ((V)(JsStrBuf.Begin().S("sm").V(i_957).End()))).Put("x", x_960).Put("y", y_962).Put("w", ((V)(60D))).Put("h", ((V)(92D))).Put("ax", ((V)(30D))).Put("ay", ((V)(84D))).Put("src", Call(snowmanSvg_62, V.Undef, i_957)).Put("kind", ((V)("snowman"))).V);
}, 2, "", true));
}
return @out_950;
return default;
}, 1, "props", false);
beachShell_68 = Fn((V _self964, int _argc965, V _a967, V _a968, V _a969, V _a970, V[] _rest966) => {
V g_971 = default;
V P0_972 = default;
if (_self964.IsNullish) _self964 = GlobalV;
if (Truthy(GetC(BSH_67, "s", ref _ic[147]))) {
return GetC(BSH_67, "s", ref _ic[148]);
}
g_971 = Call(gate_50, V.Undef, ((V)("L")), ((V)(0D)), ((V)("BACKYARD")));
P0_972 = NewObj(22).Put("b0", ((V)("#9fd6f4"))).Put("b1", ((V)("#e3f4fb"))).Put("l0", ((V)("#e9cf98"))).Put("l1", ((V)("#f1dcae"))).Put("r0", ((V)("#5ec4ea"))).Put("r1", ((V)("#8fd8f0"))).Put("w0", ((V)("#e9cf98"))).Put("w1", ((V)("#e2c48a"))).Put("wr0", ((V)("#5ec4ea"))).Put("wr1", ((V)("#4fb8e2"))).Put("trim", ((V)("#f1dcae"))).Put("pat", ((V)("#9fd6f4"))).Put("f0", ((V)("#ead09a"))).Put("f1", ((V)("#f1d9a6"))).Put("f2", ((V)("#f6e2b6"))).Put("fl", ((V)("#d8b878"))).Put("fd", ((V)("#d8b878"))).Put("fli", ((V)("#fbefd2"))).Put("edge", ((V)("#8a6a3a"))).Put("op", Arr(((V)(0D)), ((V)(0D)), ((V)(0D)))).Put("door", ((V)("#84b6c9"))).Put("doorL", ((V)("#b4d6e2"))).V;
return Set(BSH_67, "s", NewObj(13).Put("P", P0_972).Put("decor", Arr()).Put("texts", Arr()).Put("doors", Arr(NewObj(6).Put("id", ((V)("g-backyard"))).Put("to", ((V)("backyard"))).Put("hit", GetC(g_971, "hit", ref _ic[149])).Put("spawn", GetC(g_971, "spawn", ref _ic[150])).Put("walk", GetC(g_971, "walk", ref _ic[151])).Put("lock", ((V)(0D))).V)).Put("floor", NewObj(4).Put("lines", ((V)(""))).Put("dark", ((V)(""))).Put("light", ((V)(""))).Put("tiles", Arr()).V).Put("fop", Arr(((V)(0D)), ((V)(0D)), ((V)(0D)))).Put("wall", ((V)("siding"))).Put("out", (true ? V.True : V.False)).Put("beach", (true ? V.True : V.False)).Put("dark", (false ? V.True : V.False)).Put("rusty", (false ? V.True : V.False)).Put("name", ((V)("Beach"))).Put("light", V.Null).V);
return default;
}, 0, "beachShell", false);
X_8 = GetC(G("window"), "House3D", ref _ic[152]);
if (!(Truthy((((((X_8 is var _t973 && !Truthy(_t973) ? _t973 : GetC(X_8, "ROOMS", ref _ic[153])) is var _t974 && !Truthy(_t974) ? _t974 : GetC(X_8, "shell", ref _ic[154])) is var _t975 && !Truthy(_t975) ? _t975 : GetC(X_8, "RKEYS", ref _ic[155])) is var _t976 && !Truthy(_t976) ? _t976 : GetC(X_8, "K", ref _ic[156])) is var _t977 && !Truthy(_t977) ? _t977 : GetC(X_8, "edge", ref _ic[157]))))) {
Call(G("setTimeout"), V.Undef, boot_978.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(G("window"), "Beach", ref _ic[158]))) {
return default;
}
K_9 = GetC(X_8, "K", ref _ic[159]);
f1_10 = GetC(K_9, "f1", ref _ic[160]);
mix_11 = GetC(K_9, "mix", ref _ic[161]);
shade_12 = GetC(K_9, "shade", ref _ic[162]);
VW_13 = 852D;
PI_14 = System.Math.PI;
LV_15 = 30D;
WY_16 = Fn((V _arrowThis985, int _argc979, V y_164, V _a982, V _a983, V _a984, V[] _rest980) => {
return ((V)(((652D + (1.235 * (ToNum(y_164) - 100D))) / 652D)));
}, 1, "", true);
sideB_17 = FnTup((V _arrowThis994, int _argc986, V s_992, V t_993, V _a990, V _a991, V[] _rest987) => {
return (SEqS(s_992, "L") ? new Tup(((V)((100D - (100D * ToNum(t_993))))), ((V)((100D + (162D * ToNum(t_993)))))) : new Tup(((V)((752D + (100D * ToNum(t_993))))), ((V)((100D + (162D * ToNum(t_993)))))));
}, 2, "", true);
hash_18 = Fn((V _arrowThis1002, int _argc995, V s_1001, V _a998, V _a999, V _a1000, V[] _rest996) => {
double h_1003 = 0;
h_1003 = 7D;
{
foreach (V _k1004 in new JsIter(((V)(ToStrS(s_1001))))) {
V ch_1005 = default;
ch_1005 = _k1004;
h_1003 = ((double)(ToInt32(ToNum(Add(((V)((h_1003 * 31D))), InvokeC(ch_1005, "charCodeAt", ref _ic[163], ((V)(0D)))))) | ToInt32(0D)));
}
}
return (((V)(System.Math.Abs(h_1003))) is var _t1006 && Truthy(_t1006) ? _t1006 : ((V)(1D)));
return default;
}, 1, "", true);
rng_19 = Fn((V _arrowThis1014, int _argc1007, V s_1013, V _a1010, V _a1011, V _a1012, V[] _rest1008) => {
V h_1015 = default;
h_1015 = Call(hash_18, V.Undef, s_1013);
return Fn((V _arrowThis1022, int _argc1016, V _a1018, V _a1019, V _a1020, V _a1021, V[] _rest1017) => {
h_1015 = ((V)(((double)(ToInt32(((ToNum(h_1015) * 1103515245D) + 12345D)) | ToInt32(0D)))));
return ((V)((((double)(ToInt32(((double)(ToUint32(ToNum(h_1015)) >> (int)(ToUint32(8D) & 31)))) & ToInt32(65535D))) / 65536D)));
return default;
}, 0, "", true);
return default;
}, 1, "", true);
rep_20 = Fn((V _arrowThis1031, int _argc1023, V n_1029, V f_1030, V _a1027, V _a1028, V[] _rest1024) => {
return Array_from(NewObj(1).Put("length", n_1029).V, Fn((V _arrowThis1040, int _argc1032, V __1038, V i_1039, V _a1036, V _a1037, V[] _rest1033) => {
return Call(f_1030, V.Undef, i_1039);
}, 2, "", true));
}, 2, "", true);
n3_21 = Fn((V _arrowThis1047, int _argc1041, V v_364, V _a1044, V _a1045, V _a1046, V[] _rest1042) => {
return ((V)((Round((ToNum(v_364) * 1000D)) / 1000D)));
}, 1, "", true);
pd_22 = Fn((V _arrowThis1059, int _argc1048, V d_1054, V f_1055, V s_1056, V w_1057, V[] _rest1049) => {
V o_1058 = default;
o_1058 = (_argc1048 > 4 ? _rest1049[0] : V.Undef);
return NewObj(5).Put("d", d_1054).Put("f", f_1055).Put("s", (s_1056 is var _t1060 && Truthy(_t1060) ? _t1060 : ((V)("none")))).Put("w", (w_1057 is var _t1061 && Truthy(_t1061) ? _t1061 : ((V)(0D)))).Put("o", (o_1058.IsNullish ? ((V)(1D)) : o_1058)).V;
}, 5, "", true);
esc_23 = Fn((V _arrowThis1069, int _argc1062, V s_1068, V _a1065, V _a1066, V _a1067, V[] _rest1063) => {
return InvokeC(InvokeC(InvokeC(((V)(ToStrS(s_1068))), "replace", ref _ic[164], NewRegExp(RX2, "&", "g"), ((V)("&amp;"))), "replace", ref _ic[165], NewRegExp(RX1, "\"", "g"), ((V)("&quot;"))), "replace", ref _ic[166], NewRegExp(RX0, "<", "g"), ((V)("&lt;")));
}, 1, "", true);
P_24 = Fn((V _arrowThis1081, int _argc1070, V d_1076, V f_1077, V s_1078, V w_1079, V[] _rest1071) => {
V ex_1080 = default;
ex_1080 = (_argc1070 > 4 ? _rest1071[0] : V.Undef);
return ((V)(string.Concat("<path d=\"", ToStr(d_1076), "\" fill=\"", ToStr((f_1077 is var _t1082 && Truthy(_t1082) ? _t1082 : ((V)("none")))), "\"", (Truthy(s_1078) ? string.Concat(" stroke=\"", ToStr(s_1078), "\" stroke-width=\"", ToStr((w_1079 is var _t1083 && Truthy(_t1083) ? _t1083 : ((V)(1D)))), "\" stroke-linejoin=\"round\" stroke-linecap=\"round\"") : ""), ToStr((ex_1080 is var _t1084 && Truthy(_t1084) ? _t1084 : ((V)("")))), "/>")));
}, 5, "", true);
AT_25 = Fn((V _arrowThis1096, int _argc1085, V type_1091, V vals_1092, V d_1093, V b_1094, V[] _rest1086) => {
V ex_1095 = default;
ex_1095 = (_argc1085 > 4 ? _rest1086[0] : V.Undef);
return ((V)(string.Concat("<animateTransform attributeName=\"transform\" type=\"", ToStr(type_1091), "\" values=\"", ToStr(vals_1092), "\" dur=\"", NumStr(H363(ToNum(d_1093))), "s\"", (Truthy(b_1094) ? string.Concat(" begin=\"", NumStr(H363(ToNum(b_1094))), "s\"") : ""), " repeatCount=\"indefinite\"", ToStr((ex_1095 is var _t1097 && Truthy(_t1097) ? _t1097 : ((V)("")))), "/>")));
}, 5, "", true);
AN_26 = Fn((V _arrowThis1109, int _argc1098, V a_1104, V vals_1105, V d_1106, V b_1107, V[] _rest1099) => {
V ex_1108 = default;
ex_1108 = (_argc1098 > 4 ? _rest1099[0] : V.Undef);
return ((V)(string.Concat("<animate attributeName=\"", ToStr(a_1104), "\" values=\"", ToStr(vals_1105), "\" dur=\"", NumStr(H363(ToNum(d_1106))), "s\"", (Truthy(b_1107) ? string.Concat(" begin=\"", NumStr(H363(ToNum(b_1107))), "s\"") : ""), " repeatCount=\"indefinite\"", ToStr((ex_1108 is var _t1110 && Truthy(_t1110) ? _t1110 : ((V)("")))), "/>")));
}, 5, "", true);
SPL_27 = Fn((V _arrowThis1118, int _argc1111, V n_1117, V _a1114, V _a1115, V _a1116, V[] _rest1112) => {
return ((V)(string.Concat(" calcMode=\"spline\" keyTimes=\"", ToStr(InvokeC(Call(rep_20, V.Undef, Add(n_1117, ((V)(1D))), Fn((V _arrowThis1126, int _argc1119, V i_1125, V _a1122, V _a1123, V _a1124, V[] _rest1120) => {
return ((V)(H363((ToNum(i_1125) / ToNum(n_1117)))));
}, 1, "", true)), "join", ref _ic[167], ((V)(";")))), "\" keySplines=\"", ToStr(InvokeC(Call(rep_20, V.Undef, n_1117, Fn((V _arrowThis1133, int _argc1127, V _a1129, V _a1130, V _a1131, V _a1132, V[] _rest1128) => {
return ((V)("0.45 0 0.55 1"));
}, 0, "", true)), "join", ref _ic[168], ((V)(";")))), "\"")));
}, 1, "", true);
circ_28 = Fn((V _arrowThis1143, int _argc1134, V x_1140, V y_1141, V r_1142, V _a1139, V[] _rest1135) => {
return ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_1140) - ToNum(r_1142)))))), " ", ToStr(Call(f1_10, V.Undef, y_1141)), "a", ToStr(Call(f1_10, V.Undef, r_1142)), " ", ToStr(Call(f1_10, V.Undef, r_1142)), " 0 1 0 ", ToStr(Call(f1_10, V.Undef, ((V)((2D * ToNum(r_1142)))))), " 0a", ToStr(Call(f1_10, V.Undef, r_1142)), " ", ToStr(Call(f1_10, V.Undef, r_1142)), " 0 1 0 ", ToStr(Call(f1_10, V.Undef, ((V)(((-2D) * ToNum(r_1142)))))), " 0Z")));
}, 3, "", true);
ell_29 = Fn((V _arrowThis1154, int _argc1144, V x_1150, V y_1151, V rx_1152, V ry_1153, V[] _rest1145) => {
return ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(x_1150) - ToNum(rx_1152)))))), " ", ToStr(Call(f1_10, V.Undef, y_1151)), "a", ToStr(Call(f1_10, V.Undef, rx_1152)), " ", ToStr(Call(f1_10, V.Undef, ry_1153)), " 0 1 0 ", ToStr(Call(f1_10, V.Undef, ((V)((2D * ToNum(rx_1152)))))), " 0a", ToStr(Call(f1_10, V.Undef, rx_1152)), " ", ToStr(Call(f1_10, V.Undef, ry_1153)), " 0 1 0 ", ToStr(Call(f1_10, V.Undef, ((V)(((-2D) * ToNum(rx_1152)))))), " 0Z")));
}, 4, "", true);
rr_30 = Fn((V _arrowThis1166, int _argc1155, V x_1161, V y_1162, V w_1163, V h_1164, V[] _rest1156) => {
V r_1165 = default;
r_1165 = (_argc1155 > 4 ? _rest1156[0] : V.Undef);
r_1165 = ((V)(Min(ToNum(r_1165), (ToNum(w_1163) / 2D), (ToNum(h_1164) / 2D))));
return ((V)(string.Concat("M", ToStr(Call(f1_10, V.Undef, Add(x_1161, r_1165))), " ", ToStr(Call(f1_10, V.Undef, y_1162)), "H", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(Add(x_1161, w_1163)) - ToNum(r_1165)))))), "A", ToStr(r_1165), " ", ToStr(r_1165), " 0 0 1 ", ToStr(Call(f1_10, V.Undef, Add(x_1161, w_1163))), " ", ToStr(Call(f1_10, V.Undef, Add(y_1162, r_1165))), "V", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(Add(y_1162, h_1164)) - ToNum(r_1165)))))), "A", ToStr(r_1165), " ", ToStr(r_1165), " 0 0 1 ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(Add(x_1161, w_1163)) - ToNum(r_1165)))))), " ", ToStr(Call(f1_10, V.Undef, Add(y_1162, h_1164))), "H", ToStr(Call(f1_10, V.Undef, Add(x_1161, r_1165))), "A", ToStr(r_1165), " ", ToStr(r_1165), " 0 0 1 ", ToStr(Call(f1_10, V.Undef, x_1161)), " ", ToStr(Call(f1_10, V.Undef, ((V)((ToNum(Add(y_1162, h_1164)) - ToNum(r_1165)))))), "V", ToStr(Call(f1_10, V.Undef, Add(y_1162, r_1165))), "A", ToStr(r_1165), " ", ToStr(r_1165), " 0 0 1 ", ToStr(Call(f1_10, V.Undef, Add(x_1161, r_1165))), " ", ToStr(Call(f1_10, V.Undef, y_1162)), "Z")));
return default;
}, 5, "", true);
stp_31 = Fn((V _arrowThis1174, int _argc1167, V s_1173, V _a1170, V _a1171, V _a1172, V[] _rest1168) => {
return InvokeC(InvokeC(s_1173, "map", ref _ic[169], Fn((V _arrowThis1182, int _argc1175, V q_1181, V _a1178, V _a1179, V _a1180, V[] _rest1176) => {
return ((V)(string.Concat("<stop offset=\"", ToStr(GetIdx(q_1181, 0D)), "\" stop-color=\"", ToStr(GetIdx(q_1181, 1D)), "\"", (!GetIdx(q_1181, 2D).IsNullish ? string.Concat(" stop-opacity=\"", ToStr(GetIdx(q_1181, 2D)), "\"") : ""), "/>")));
}, 1, "", true)), "join", ref _ic[170], ((V)("")));
}, 1, "", true);
LG_32 = Fn((V _arrowThis1192, int _argc1183, V id_1189, V s_1190, V a_1191, V _a1188, V[] _rest1184) => {
return ((V)(string.Concat("<linearGradient id=\"", ToStr(id_1189), "\" ", ToStr((a_1191 is var _t1193 && Truthy(_t1193) ? _t1193 : ((V)("x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"")))), ">", ToStr(Call(stp_31, V.Undef, s_1190)), "</linearGradient>")));
}, 3, "", true);
RG_33 = Fn((V _arrowThis1203, int _argc1194, V id_1200, V s_1201, V a_1202, V _a1199, V[] _rest1195) => {
return ((V)(string.Concat("<radialGradient id=\"", ToStr(id_1200), "\" ", ToStr((a_1202 is var _t1204 && Truthy(_t1204) ? _t1204 : ((V)("cx=\"50%\" cy=\"50%\" r=\"50%\"")))), ">", ToStr(Call(stp_31, V.Undef, s_1201)), "</radialGradient>")));
}, 3, "", true);
SO_34 = 540D;
BY0_35 = 104D;
BM_36 = 22D;
shore_37 = Fn((V _arrowThis1212, int _argc1205, V y_1211, V _a1208, V _a1209, V _a1210, V[] _rest1206) => {
return ((V)((GeN(y_1211, 100D) ? ((SO_34 + (0.95 * (ToNum(y_1211) - 100D))) - ((0.0009 * (ToNum(y_1211) - 100D)) * (ToNum(y_1211) - 100D))) : (SO_34 - ((100D - ToNum(y_1211)) * 2.4)))));
}, 1, "", true);
PIER_38 = NewObj(7).Put("y0", ((V)(226D))).Put("y1", ((V)(248D))).Put("py0", ((V)(212D))).Put("py1", ((V)(258D))).Put("xe", ((V)(742D))).Put("xp1", ((V)(828D))).Put("face", ((V)(7D))).V;
Set(PIER_38, "x0", ((V)(Round((ToNum(Call(shore_37, V.Undef, ((V)(237D)))) - 58D)))));
FISH_39 = Arr(NewObj(3).Put("x", ((V)(806D))).Put("y", ((V)(232D))).Put("face", ((V)(90D))).V, NewObj(3).Put("x", ((V)(770D))).Put("y", ((V)(250D))).Put("face", ((V)(20D))).V);
B_40 = NewObj(1).Put("season", ((V)("sunny"))).V;
ice_41 = Fn((V _arrowThis1219, int _argc1213, V _a1215, V _a1216, V _a1217, V _a1218, V[] _rest1214) => {
return ((V)((SEqS(GetC(B_40, "season", ref _ic[171]), "snowy") ? 62D : 0D)));
}, 0, "", true);
onPier_42 = Fn((V _arrowThis1228, int _argc1220, V x_1226, V y_1227, V _a1224, V _a1225, V[] _rest1221) => {
return (((((Ge(x_1226, Add(GetC(PIER_38, "x0", ref _ic[172]), ((V)(4D)))) && Le(x_1226, Add(GetC(PIER_38, "xe", ref _ic[173]), ((V)(2D))))) && Ge(y_1227, Add(GetC(PIER_38, "y0", ref _ic[174]), ((V)(2D))))) && LeN(y_1227, (ToNum(GetC(PIER_38, "y1", ref _ic[175])) - 2D))) || (((GtN(x_1226, (ToNum(GetC(PIER_38, "xe", ref _ic[176])) - 6D)) && LeN(x_1226, (ToNum(GetC(PIER_38, "xp1", ref _ic[177])) - 6D))) && Ge(y_1227, Add(GetC(PIER_38, "py0", ref _ic[178]), ((V)(4D))))) && LeN(y_1227, (ToNum(GetC(PIER_38, "py1", ref _ic[179])) - 4D)))) ? V.True : V.False);
}, 2, "", true);
inSea_43 = Fn((V _arrowThis1237, int _argc1229, V x_1235, V y_1236, V _a1233, V _a1234, V[] _rest1230) => {
return (Gt(x_1235, Add(Call(shore_37, V.Undef, y_1236), Call(ice_41, V.Undef))) ? V.True : V.False);
}, 2, "", true);
wet_44 = Fn((V _arrowThis1246, int _argc1238, V x_1244, V y_1245, V _a1242, V _a1243, V[] _rest1239) => {
return (Call(inSea_43, V.Undef, x_1244, y_1245) is var _t1247 && !Truthy(_t1247) ? _t1247 : (!(Truthy(Call(onPier_42, V.Undef, x_1244, y_1245))) ? V.True : V.False));
}, 2, "", true);
nearPier_45 = Fn((V _arrowThis1256, int _argc1248, V x_1254, V y_1255, V _a1252, V _a1253, V[] _rest1249) => {
return (((((Ge(x_1254, GetC(PIER_38, "x0", ref _ic[180])) && Le(x_1254, GetC(PIER_38, "xe", ref _ic[181]))) && GeN(y_1255, (ToNum(GetC(PIER_38, "y0", ref _ic[182])) - 8D))) && Le(y_1255, Add(GetC(PIER_38, "y1", ref _ic[183]), ((V)(8D))))) || (((GtN(x_1254, (ToNum(GetC(PIER_38, "xe", ref _ic[184])) - 6D)) && Le(x_1254, Add(GetC(PIER_38, "xp1", ref _ic[185]), ((V)(10D))))) && GeN(y_1255, (ToNum(GetC(PIER_38, "py0", ref _ic[186])) - 8D))) && Le(y_1255, Add(GetC(PIER_38, "py1", ref _ic[187]), ((V)(8D)))))) ? V.True : V.False);
}, 2, "", true);
polySvg_51 = Fn((V _arrowThis1264, int _argc1257, V L_1263, V _a1260, V _a1261, V _a1262, V[] _rest1258) => {
return InvokeC(InvokeC(L_1263, "map", ref _ic[195], Fn((V _arrowThis1272, int _argc1265, V p_1271, V _a1268, V _a1269, V _a1270, V[] _rest1266) => {
return Call(P_24, V.Undef, GetC(p_1271, "d", ref _ic[188]), GetC(p_1271, "f", ref _ic[189]), (!SEqS(GetC(p_1271, "s", ref _ic[191]), "none") ? GetC(p_1271, "s", ref _ic[190]) : ((V)(""))), GetC(p_1271, "w", ref _ic[192]), ((V)((!SEqN(GetC(p_1271, "o", ref _ic[194]), 1D) ? string.Concat(" opacity=\"", ToStr(GetC(p_1271, "o", ref _ic[193])), "\"") : ""))));
}, 1, "", true)), "join", ref _ic[196], ((V)("")));
}, 1, "", true);
textSvg_52 = Fn((V _arrowThis1280, int _argc1273, V t_1279, V _a1276, V _a1277, V _a1278, V[] _rest1274) => {
return ((V)(string.Concat("<text x=\"", ToStr(Call(f1_10, V.Undef, GetC(t_1279, "x", ref _ic[197]))), "\" y=\"", ToStr(Call(f1_10, V.Undef, GetC(t_1279, "y", ref _ic[198]))), "\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"", ToStr(GetC(t_1279, "sz", ref _ic[199])), "\" fill=\"", ToStr(GetC(t_1279, "f", ref _ic[200])), "\">", ToStr(Call(esc_23, V.Undef, GetC(t_1279, "t", ref _ic[201]))), "</text>")));
}, 1, "", true);
SKY_53 = NewObj(3).Put("sunny", Arr(((V)("#68bdf0")), ((V)("#d4f0fb")))).Put("rainy", Arr(((V)("#7d8c99")), ((V)("#c4ccd2")))).Put("snowy", Arr(((V)("#9cbcd2")), ((V)("#eaf2f6")))).V;
SEA_54 = NewObj(3).Put("sunny", Arr(((V)("#b4e6f2")), ((V)("#1f93d2")), ((V)("#3cb8e6")), ((V)("#74e2e2")))).Put("rainy", Arr(((V)("#a6b8c0")), ((V)("#285f80")), ((V)("#36809e")), ((V)("#5aa6b2")))).Put("snowy", Arr(((V)("#d8eef4")), ((V)("#3f8cbc")), ((V)("#5aaad2")), ((V)("#94d6e6")))).V;
SAND_55 = Arr(((V)("#d4c09a")), ((V)("#f0cf8a")), ((V)("#f6e8ca")), ((V)("#f4cfbe")), ((V)("#f3dca4")));
NIGHT_56 = ((V)("#0f1a40"));
PIERS_57 = Arr(NewObj(7).Put("n", ((V)("drift"))).Put("a", ((V)("#a8977c"))).Put("b", ((V)("#968670"))).Put("e", ((V)("#6a5c48"))).Put("face", ((V)("#7a6a54"))).Put("post", ((V)("#5e5040"))).Put("rail", ((V)(0D))).V, NewObj(7).Put("n", ((V)("board"))).Put("a", ((V)("#dcb880"))).Put("b", ((V)("#cfa86e"))).Put("e", ((V)("#8a6a3e"))).Put("face", ((V)("#a8804c"))).Put("post", ((V)("#7a5a34"))).Put("rail", ((V)("rope"))).V, NewObj(7).Put("n", ((V)("white"))).Put("a", ((V)("#f4f2ec"))).Put("b", ((V)("#e8e6de"))).Put("e", ((V)("#9aa4b0"))).Put("face", ((V)("#3f7fc8"))).Put("post", ((V)("#e8e6de"))).Put("rail", ((V)("white"))).V, NewObj(7).Put("n", ((V)("teak"))).Put("a", ((V)("#c27a42"))).Put("b", ((V)("#b06a36"))).Put("e", ((V)("#6a3a18"))).Put("face", ((V)("#8a4e24"))).Put("post", ((V)("#5a3418"))).Put("rail", ((V)("teak"))).V, NewObj(7).Put("n", ((V)("marble"))).Put("a", ((V)("#f6f2ea"))).Put("b", ((V)("#ebe4d6"))).Put("e", ((V)("#c9b48a"))).Put("face", ((V)("#e2d6bc"))).Put("post", ((V)("#e2b14a"))).Put("rail", ((V)("gold"))).V);
SHELLK_60 = Arr(Arr(((V)("#ffd2c4")), ((V)("#e8907a"))), Arr(((V)("#fff1d8")), ((V)("#d8b480"))), Arr(((V)("#ffc6dc")), ((V)("#d8708e"))), Arr(((V)("#cfeefb")), ((V)("#6aa8c8"))), Arr(((V)("#ffe9a0")), ((V)("#d8a440"))));
SNOWMEN_63 = Arr(Arr(((V)(210D)), ((V)(286D))), Arr(((V)(120D)), ((V)(214D))));
Set(GetC(X_8, "ROOMS", ref _ic[202]), "beach", NewObj(8).Put("name", ((V)("Beach"))).Put("unlock", ((V)(LV_15))).Put("out", ((V)(1D))).Put("beach", ((V)(1D))).Put("visit", ((V)(1D))).Put("doors", Arr(NewObj(3).Put("s", ((V)("L"))).Put("to", ((V)("backyard"))).Put("lab", ((V)("BACKYARD"))).V)).Put("start", Arr(Arr(((V)("")), ((V)(230D)), ((V)(210D))), Arr(((V)("")), ((V)(330D)), ((V)(262D))), Arr(((V)("")), ((V)(170D)), ((V)(300D))))).Put("toys", Arr(Arr(((V)("ball")), ((V)(380D)), ((V)(300D))))).V);
if (!(Truthy(InvokeC(GetC(X_8, "RKEYS", ref _ic[203]), "includes", ref _ic[204], ((V)("beach")))))) {
InvokeC(GetC(X_8, "RKEYS", ref _ic[205]), "push", ref _ic[206], ((V)("beach")));
}
if (Truthy(GetC(X_8, "NAME", ref _ic[207]))) {
Set(GetC(X_8, "NAME", ref _ic[208]), "beach", ((V)("BEACH")));
}
shell0_65 = GetC(X_8, "shell", ref _ic[209]);
AUG_66 = New(G("WeakMap"));
BSH_67 = NewObj(0).V;
Set(X_8, "shell", Fn((V _self1281, int _argc1282, V rk_1288, V sf_1289, V lockOf_1290, V _a1287, V[] _rest1283) => {
V sh_1291 = default;
V lk_1292 = default;
V m_1293 = default;
V g_1294 = default;
if (_self1281.IsNullish) _self1281 = GlobalV;
if (SEqS(rk_1288, "beach")) {
return Call(beachShell_68, V.Undef);
}
sh_1291 = Call(shell0_65, V.Undef, rk_1288, sf_1289, lockOf_1290);
if (((!SEqS(rk_1288, "backyard") || !(Truthy(sh_1291))) || !(Truthy(GetC(G("window"), "BEACH_GATE", ref _ic[210]))))) {
return sh_1291;
}
lk_1292 = (Truthy(lockOf_1290) ? (Call(lockOf_1290, V.Undef, ((V)("beach"))) is var _t1295 && Truthy(_t1295) ? _t1295 : ((V)(0D))) : ((V)(0D)));
m_1293 = InvokeC(AUG_66, "get", ref _ic[211], sh_1291);
if (!(Truthy(m_1293))) {
InvokeC(AUG_66, "set", ref _ic[212], sh_1291, (m_1293 = NewObj(0).V));
}
if (Truthy(GetK(m_1293, lk_1292))) {
return GetK(m_1293, lk_1292);
}
g_1294 = Call(gate_50, V.Undef, ((V)("R")), lk_1292, ((V)((Truthy(lk_1292) ? JsStrBuf.Begin().S("Lv ").V(lk_1292).S(" \u00b7 BEACH").End() : "BEACH"))));
return SetK(m_1293, lk_1292, Object_assign(NewObj(0).V, sh_1291, NewObj(3).Put("decor", InvokeC(GetC(sh_1291, "decor", ref _ic[214]), "concat", ref _ic[215], GetC(g_1294, "polys", ref _ic[213]))).Put("texts", InvokeC(GetC(sh_1291, "texts", ref _ic[217]), "concat", ref _ic[218], GetC(g_1294, "texts", ref _ic[216]))).Put("doors", InvokeC((GetC(sh_1291, "doors", ref _ic[222]) is var _t1296 && Truthy(_t1296) ? _t1296 : Arr()), "concat", ref _ic[223], Arr(NewObj(6).Put("id", ((V)("g-beach"))).Put("to", ((V)("beach"))).Put("hit", GetC(g_1294, "hit", ref _ic[219])).Put("spawn", GetC(g_1294, "spawn", ref _ic[220])).Put("walk", GetC(g_1294, "walk", ref _ic[221])).Put("lock", lk_1292).V))).V));
return default;
}, 3, "", false));
Set(G("window"), "Beach", NewObj(24).Put("LV", ((V)(LV_15))).Put("PIER", PIER_38).Put("FISH", FISH_39).Put("shore", shore_37).Put("onPier", onPier_42).Put("inSea", inSea_43).Put("wet", wet_44).Put("clamp", clamp_46).Put("randSand", randSand_47).Put("randSea", randSea_48).Put("itemX", itemX_49).Put("nearPier", nearPier_45).Put("scene", scene_58).Put("thumb", thumb_59).Put("props", props_64).Put("shellSvg", shellSvg_61).Put("SHELLK", SHELLK_60).Put("gate", gate_50).Put("WY", WY_16).Put("rng", rng_19).Put("setSeason", Fn((V _arrowThis1304, int _argc1297, V s_1303, V _a1300, V _a1301, V _a1302, V[] _rest1298) => {
Set(B_40, "season", (s_1303 is var _t1305 && Truthy(_t1305) ? _t1305 : ((V)("sunny"))));
return default;
}, 1, "setSeason", true)).Put("season", Fn((V _arrowThis1312, int _argc1306, V _a1308, V _a1309, V _a1310, V _a1311, V[] _rest1307) => {
return GetC(B_40, "season", ref _ic[224]);
}, 0, "season", true)).Put("ice", ice_41).Put("ready", ((V)(1D))).V);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
