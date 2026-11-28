// house4-rooms.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house4_rooms_js
    {

        // WY (house4-rooms.js:7), called directly
        static double H449(double y_450) { return ((652D + (1.235 * (y_450 - 100D))) / 652D); }
        // qb (house4-rooms.js:150), called directly
        static double H538(double t_539, double a_540, double b_541, double c_542) { return (((((1D - t_539) * (1D - t_539)) * a_540) + (((2D * (1D - t_539)) * t_539) * b_541)) + ((t_539 * t_539) * c_542)); }
        static readonly IC[] _ic = new IC[402];
        public static void Run()
        {
Call(Named(boot_1223 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V X_8 = default;
V K_9 = default;
V mix_10 = default;
V shade_11 = default;
V f1_12 = default;
V circ_13 = default;
V ell_14 = default;
V CR_15 = default;
V WH_16 = default;
V GOLD_17 = default;
double VW_18 = 0;
V FY0_19 = default;
V pd_20 = default;
V rr_21 = default;
double BL_22 = 0;
double BR_23 = 0;
V WY_24 = default;
V sideB_25 = default;
V lum_26 = default;
V SPEC_27 = default;
V DEF_28 = default;
V SLOTS_IN_29 = default;
V SLOTS_OUT_30 = default;
V ROOMS_31 = default;
V RKEYS_32 = default;
V NAME_33 = default;
V YARD_34 = default;
V slotsOf_35 = default;
V specOf_36 = default;
V palette_37 = default;
V curtains_38 = default;
V hill_39 = default;
V window__40 = default;
V light_41 = default;
V art_42 = default;
V rust_43 = default;
V @fixed_44 = default;
V fence_45 = default;
V qb_46 = default;
V ylights_47 = default;
V ARROW_48 = default;
V SIGN_49 = default;
V SHAPE_50 = default;
V outl_51 = default;
V ell2_52 = default;
V box2_53 = default;
V door_54 = default;
double SC_55 = 0;
V ST_56 = default;
V PW_57 = default;
V wp_58 = default;
V WT_59 = default;
V WF_60 = default;
V WS_61 = default;
V WE_62 = default;
V RL_63 = default;
V RD_64 = default;
V NOSE_65 = default;
V upStairs_66 = default;
V downStairs_67 = default;
V @lock_68 = default;
V boards_69 = default;
V rowsK_70 = default;
V floor_71 = default;
V SH_72 = default;
V shell_73 = default;
V MOTIF_74 = default;
V swatch_75 = default;
if (_self1.IsNullish) _self1 = GlobalV;
palette_37 = Fn((V _self76, int _argc77, V rk_83, V sf_84, V _a81, V _a82, V[] _rest78) => {
V w_85 = default;
V t_86 = default;
V f_87 = default;
V d_88 = default;
if (_self76.IsNullish) _self76 = GlobalV;
if (Truthy(GetC(GetK(ROOMS_31, rk_83), "out", ref _ic[0]))) {
V g_89 = default;
g_89 = Call(specOf_36, V.Undef, ((V)("ground")), GetC(sf_84, "ground", ref _ic[1]));
return Object_assign(NewObj(0).V, YARD_34, NewObj(9).Put("f0", GetC(g_89, "f0", ref _ic[2])).Put("f1", GetC(g_89, "f1", ref _ic[3])).Put("f2", GetC(g_89, "f2", ref _ic[4])).Put("fl", GetC(g_89, "fl", ref _ic[5])).Put("fd", GetC(g_89, "fd", ref _ic[6])).Put("fli", GetC(g_89, "fli", ref _ic[7])).Put("op", GetC(g_89, "op", ref _ic[8])).Put("door", ((V)("#84b6c9"))).Put("doorL", ((V)("#b4d6e2"))).V);
}
w_85 = Call(specOf_36, V.Undef, ((V)("wall")), GetC(sf_84, "wall", ref _ic[9]));
t_86 = Call(specOf_36, V.Undef, ((V)("trim")), GetC(sf_84, "trim", ref _ic[10]));
f_87 = Call(specOf_36, V.Undef, ((V)("floor")), GetC(sf_84, "floor", ref _ic[11]));
d_88 = Call(specOf_36, V.Undef, ((V)("door")), GetC(sf_84, "door", ref _ic[12]));
return NewObj(22).Put("b0", GetC(w_85, "b0", ref _ic[13])).Put("b1", GetC(w_85, "b1", ref _ic[14])).Put("l0", Call(mix_10, V.Undef, GetC(w_85, "b0", ref _ic[15]), ((V)("#ffffff")), ((V)(0.12)))).Put("l1", GetC(w_85, "b0", ref _ic[16])).Put("r0", Call(shade_11, V.Undef, GetC(w_85, "b0", ref _ic[17]), ((V)(0.88)))).Put("r1", Call(shade_11, V.Undef, GetC(w_85, "b0", ref _ic[18]), ((V)(0.94)))).Put("pat", GetC(w_85, "pc", ref _ic[19])).Put("w0", GetC(t_86, "w0", ref _ic[20])).Put("w1", GetC(t_86, "w1", ref _ic[21])).Put("wr0", Call(shade_11, V.Undef, GetC(t_86, "w0", ref _ic[22]), ((V)(0.9)))).Put("wr1", Call(shade_11, V.Undef, GetC(t_86, "w1", ref _ic[23]), ((V)(0.9)))).Put("trim", GetC(t_86, "trim", ref _ic[24])).Put("f0", GetC(f_87, "f0", ref _ic[25])).Put("f1", GetC(f_87, "f1", ref _ic[26])).Put("f2", GetC(f_87, "f2", ref _ic[27])).Put("fl", GetC(f_87, "fl", ref _ic[28])).Put("fd", GetC(f_87, "fd", ref _ic[29])).Put("fli", GetC(f_87, "fli", ref _ic[30])).Put("op", GetC(f_87, "op", ref _ic[31])).Put("door", GetC(d_88, "c", ref _ic[32])).Put("doorL", GetC(d_88, "cl", ref _ic[33])).Put("edge", (LtN(Call(lum_26, V.Undef, GetC(f_87, "f1", ref _ic[35])), 0.35) ? ((V)("#000000")) : Call(shade_11, V.Undef, GetC(f_87, "f0", ref _ic[34]), ((V)(0.45))))).V;
return default;
}, 2, "palette", false);
curtains_38 = Fn((V _self90, int _argc91, V o_97, V x_98, V y_99, V w_100, V[] _rest92) => {
V D_103 = default;
V h_101 = default;
V c_102 = default;
if (_self90.IsNullish) _self90 = GlobalV;
h_101 = (_argc91 > 4 ? _rest92[0] : V.Undef);
c_102 = (_argc91 > 5 ? _rest92[1] : V.Undef);
D_103 = Call(shade_11, V.Undef, c_102, ((V)(0.85)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[37], Fn((V _arrowThis111, int _argc104, V s_110, V _a107, V _a108, V _a109, V[] _rest105) => {
V a_112 = default;
V b_113 = default;
a_112 = Add(x_98, ((V)((ToNum(s_110) * ((ToNum(w_100) / 2D) + 16D)))));
b_113 = Add(x_98, ((V)((ToNum(s_110) * ((ToNum(w_100) / 2D) - 6D)))));
InvokeC(o_97, "push", ref _ic[36], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(a_112).S(" ").N((ToNum(y_99) - 8D)).S("H").V(b_113).S("Q").V(Add(b_113, ((V)((ToNum(s_110) * 7D))))).S(" ").V(Add(y_99, ((V)((ToNum(h_101) / 2D))))).S(" ").N((ToNum(b_113) - (ToNum(s_110) * 2D))).S(" ").V(Add(Add(y_99, h_101), ((V)(10D)))).S("H").V(Add(a_112, ((V)((ToNum(s_110) * 3D))))).S("Q").N((ToNum(a_112) - (ToNum(s_110) * 4D))).S(" ").V(Add(y_99, ((V)((ToNum(h_101) / 2D))))).S(" ").V(a_112).S(" ").N((ToNum(y_99) - 8D)).S("Z").End())), c_102, D_103, ((V)(1D))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, ((V)((ToNum(Add(a_112, b_113)) / 2D))))).S(" ").N((ToNum(y_99) - 6D)).S("Q").V(Call(f1_12, V.Undef, ((V)(((ToNum(Add(a_112, b_113)) / 2D) + (ToNum(s_110) * 2D)))))).S(" ").V(Add(y_99, ((V)((ToNum(h_101) / 2D))))).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(Add(a_112, b_113)) / 2D))))).S(" ").V(Add(Add(y_99, h_101), ((V)(8D)))).End())), ((V)("none")), D_103, ((V)(1.4)), ((V)(0.8))));
return default;
}, 1, "", true));
InvokeC(o_97, "push", ref _ic[38], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_98) - (ToNum(w_100) / 2D)) - 22D))), ((V)((ToNum(y_99) - 11D))), Add(w_100, ((V)(44D))), ((V)(5D)), ((V)(2.5))), ((V)("#b97a42"))));
return default;
}, 6, "curtains", false);
hill_39 = Fn((V _self114, int _argc115, V o_121, V x_122, V y_123, V w_124, V[] _rest116) => {
V h_125 = default;
if (_self114.IsNullish) _self114 = GlobalV;
h_125 = (_argc115 > 4 ? _rest116[0] : V.Undef);
InvokeC(o_121, "push", ref _ic[39], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_122) - (ToNum(w_124) / 2D))).S(" ").V(Add(y_123, ((V)((ToNum(h_125) * 0.78))))).S("Q").V(Call(f1_12, V.Undef, ((V)((ToNum(x_122) - (ToNum(w_124) / 6D)))))).S(" ").V(Call(f1_12, V.Undef, Add(y_123, ((V)((ToNum(h_125) * 0.52)))))).S(" ").V(Call(f1_12, V.Undef, Add(x_122, ((V)((ToNum(w_124) / 8D)))))).S(" ").V(Call(f1_12, V.Undef, Add(y_123, ((V)((ToNum(h_125) * 0.7)))))).S("T").V(Add(x_122, ((V)((ToNum(w_124) / 2D))))).S(" ").V(Call(f1_12, V.Undef, Add(y_123, ((V)((ToNum(h_125) * 0.64)))))).S("V").V(Add(y_123, h_125)).S("H").N((ToNum(x_122) - (ToNum(w_124) / 2D))).S("Z").End())), ((V)("#a8d08a"))));
return default;
}, 5, "hill", false);
window__40 = Fn((V _self126, int _argc127, V o_133, V x_134, V S_135, V _a132, V[] _rest128) => {
V k_136 = default;
double w_137 = 0;
double h_138 = 0;
double y_139 = 0;
if (_self126.IsNullish) _self126 = GlobalV;
k_136 = GetC(S_135, "k", ref _ic[40]);
w_137 = (SEqS(k_136, "big") ? 140D : 76D);
h_138 = 46D;
y_139 = 12D;
if (Truthy(GetC(S_135, "ir", ref _ic[41]))) {
V a_140 = default;
V b_141 = default;
V iw_142 = default;
V ih_143 = default;
{ V _t144 = GetC(S_135, "ir", ref _ic[42]);
{ V _t145 = ListOf(_t144);
{ V _t146 = GetIdx(_t145, 0D);
a_140 = _t146; }
{ V _t147 = GetIdx(_t145, 1D);
b_141 = _t147; }
{ V _t148 = GetIdx(_t145, 2D);
iw_142 = _t148; }
{ V _t149 = GetIdx(_t145, 3D);
ih_143 = _t149; }
} }
InvokeC(o_133, "push", ref _ic[43], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Add(x_134, a_140))).S(" ").V(b_141).S("h").V(iw_142).S("v").V(ih_143).S("h").N((-ToNum(iw_142))).S("Z").End())), ((V)("url(#rnWin)"))));
return default;
}
if (SEqS(k_136, "port")) {
InvokeC(o_133, "push", ref _ic[46], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_134, ((V)(36D)), ((V)(28D))), GetC(S_135, "fr", ref _ic[44]), Call(shade_11, V.Undef, GetC(S_135, "fr", ref _ic[45]), ((V)(0.7))), ((V)(1.5))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_134, ((V)(36D)), ((V)(22D))), ((V)("url(#hsSky)"))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)((ToNum(x_134) - 2D))), ((V)(40D)), ((V)(12D)), ((V)(4D))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_134) - 22D)).S(" 46Q").V(x_134).S(" 34 ").V(Add(x_134, ((V)(22D)))).S(" 44").End())), ((V)("none")), ((V)("#a8d08a")), ((V)(6D)), ((V)(0.9))));
{
double i_150 = 0;
i_150 = 0D;
while (true) {
if (!((i_150 < 8D))) break;
double a_152 = 0;
a_152 = (((i_150 / 8D) * System.Math.PI) * 2D);
InvokeC(o_133, "push", ref _ic[47], Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_134, ((V)((25D * FdLibm.Cos(a_152))))), ((V)((36D + (25D * FdLibm.Sin(a_152))))), ((V)(1.8))), ((V)("#8a949a"))));
i_150++;
}
}
return default;
}
if (SEqS(k_136, "bonbon")) {
V C_153 = default;
C_153 = Arr(((V)("#cdb8f5")), WH_16, ((V)("#bff0dc")), WH_16, ((V)("#fff1a0")), WH_16, ((V)("#bfe4ff")), WH_16);
InvokeC(C_153, "forEach", ref _ic[49], Fn((V _arrowThis162, int _argc154, V c_160, V i_161, V _a158, V _a159, V[] _rest155) => {
double a0_163 = 0;
double a1_164 = 0;
a0_163 = (((ToNum(i_161) / 8D) * System.Math.PI) * 2D);
a1_164 = (((ToNum(Add(i_161, ((V)(1D)))) / 8D) * System.Math.PI) * 2D);
InvokeC(o_133, "push", ref _ic[48], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_134).S(" 36L").V(Call(f1_12, V.Undef, Add(x_134, ((V)((30D * FdLibm.Cos(a0_163))))))).S(" ").V(Call(f1_12, V.Undef, ((V)((36D + (30D * FdLibm.Sin(a0_163))))))).S("A30 30 0 0 1 ").V(Call(f1_12, V.Undef, Add(x_134, ((V)((30D * FdLibm.Cos(a1_164))))))).S(" ").V(Call(f1_12, V.Undef, ((V)((36D + (30D * FdLibm.Sin(a1_164))))))).S("Z").End())), c_160));
return default;
}, 2, "", true));
InvokeC(o_133, "push", ref _ic[50], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_134, ((V)(36D)), ((V)(23D))), ((V)("url(#hsSky)"))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)((ToNum(x_134) - 6D))), ((V)(30D)), ((V)(9D)), ((V)(4D))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_134) - 23D)).S(" 44Q").V(x_134).S(" 34 ").V(Add(x_134, ((V)(23D)))).S(" 42").End())), ((V)("none")), ((V)("#b4ead2")), ((V)(7D)), ((V)(0.9))));
return default;
}
if (SEqS(k_136, "arch")) {
V a_165 = default;
V b_166 = default;
a_165 = ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_134) - 34D)).S(" 62V36Q").N((ToNum(x_134) - 34D)).S(" 4 ").V(x_134).S(" 4Q").V(Add(x_134, ((V)(34D)))).S(" 4 ").V(Add(x_134, ((V)(34D)))).S(" 36V62Z").End()));
b_166 = ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_134) - 28D)).S(" 58V37Q").N((ToNum(x_134) - 28D)).S(" 10 ").V(x_134).S(" 10Q").V(Add(x_134, ((V)(28D)))).S(" 10 ").V(Add(x_134, ((V)(28D)))).S(" 37V58Z").End()));
InvokeC(o_133, "push", ref _ic[51], Call(pd_20, V.Undef, a_165, ((V)("url(#hsGold)")), ((V)("#c9961f")), ((V)(1.4))), Call(pd_20, V.Undef, b_166, ((V)("url(#hsSky)"))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, Add(x_134, ((V)(10D))), ((V)(24D)), ((V)(9D)), ((V)(4D))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_134).S(" 10V58M").N((ToNum(x_134) - 28D)).S(" 36H").V(Add(x_134, ((V)(28D)))).End())), ((V)("none")), GOLD_17, ((V)(3D))));
Call(curtains_38, V.Undef, o_133, x_134, ((V)(6D)), ((V)(64D)), ((V)(52D)), GetC(S_135, "cu", ref _ic[52]));
InvokeC(o_133, "push", ref _ic[53], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_134) - 46D))), ((V)(40D)), ((V)(3.5))), ((V)("url(#hsGold)"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_134, ((V)(46D))), ((V)(40D)), ((V)(3.5))), ((V)("url(#hsGold)"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_134) - 40D))), ((V)(62D)), ((V)(80D)), ((V)(6D)), ((V)(3D))), GOLD_17));
return default;
}
InvokeC(o_133, "push", ref _ic[56], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_134) - (w_137 / 2D)) - 5D))), ((V)((y_139 - 5D))), ((V)((w_137 + 10D))), ((V)((h_138 + 10D))), ((V)((SEqS(k_136, "big") ? 3D : 8D)))), GetC(S_135, "fr", ref _ic[54]), Call(shade_11, V.Undef, GetC(S_135, "fr", ref _ic[55]), ((V)(0.75))), ((V)(1D))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_134) - (w_137 / 2D)))), ((V)(y_139)), ((V)(w_137)), ((V)(h_138)), ((V)((SEqS(k_136, "big") ? 2D : 5D)))), ((V)("url(#hsSky)"))));
if (!SEqS(k_136, "crack")) {
InvokeC(o_133, "push", ref _ic[57], Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_134, ((V)((w_137 * 0.28)))), ((V)((y_139 + 12D))), ((V)(6D))), ((V)("#fff1a8"))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)((ToNum(x_134) - (w_137 * 0.2)))), ((V)((y_139 + 14D))), ((V)(11D)), ((V)(4.5))), WH_16));
}
Call(hill_39, V.Undef, o_133, x_134, ((V)(y_139)), ((V)(w_137)), ((V)(h_138)));
if (SEqS(k_136, "crack")) {
InvokeC(o_133, "push", ref _ic[58], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_134) - (w_137 / 2D)))), ((V)(y_139)), ((V)(w_137)), ((V)(h_138)), ((V)(5D))), ((V)("#8a7454")), ((V)(0D)), ((V)(0D)), ((V)(0.28))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_134) - 30D)).S(" ").N((y_139 + 6D)).S("L").N((ToNum(x_134) - 16D)).S(" ").N((y_139 + 18D)).S("L").N((ToNum(x_134) - 22D)).S(" ").N((y_139 + 26D)).S("L").N((ToNum(x_134) - 6D)).S(" ").N((y_139 + 38D)).S("M").N((ToNum(x_134) - 16D)).S(" ").N((y_139 + 18D)).S("L").N((ToNum(x_134) - 4D)).S(" ").N((y_139 + 14D)).End())), ((V)("none")), WH_16, ((V)(1.4)), ((V)(0.9))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Add(x_134, ((V)(6D)))).S(" ").N((y_139 + 4D)).S("L").V(Add(x_134, ((V)(34D)))).S(" ").N((y_139 + 40D)).End())), ((V)("none")), ((V)("#e8dcc0")), ((V)(7D)), ((V)(0.95))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Add(x_134, ((V)(34D)))).S(" ").N((y_139 + 4D)).S("L").V(Add(x_134, ((V)(6D)))).S(" ").N((y_139 + 40D)).End())), ((V)("none")), ((V)("#e8dcc0")), ((V)(7D)), ((V)(0.95))));
}
if (!SEqS(k_136, "big")) {
InvokeC(o_133, "push", ref _ic[61], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_134) - 2D))), ((V)(y_139)), ((V)(4D)), ((V)(h_138)), ((V)(1D))), GetC(S_135, "fr", ref _ic[59])), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_134) - (w_137 / 2D)))), ((V)(((y_139 + (h_138 / 2D)) - 2D))), ((V)(w_137)), ((V)(4D)), ((V)(1D))), GetC(S_135, "fr", ref _ic[60])));
} else {
InvokeC(o_133, "push", ref _ic[64], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_134) - (w_137 / 6D)) - 1.5))), ((V)(y_139)), ((V)(3D)), ((V)(h_138)), ((V)(1D))), GetC(S_135, "fr", ref _ic[62])), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(Add(x_134, ((V)((w_137 / 6D))))) - 1.5))), ((V)(y_139)), ((V)(3D)), ((V)(h_138)), ((V)(1D))), GetC(S_135, "fr", ref _ic[63])));
}
InvokeC(o_133, "push", ref _ic[66], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_134) - (w_137 / 2D)) - 9D))), ((V)(((y_139 + h_138) + 4D))), ((V)((w_137 + 18D))), ((V)(6D)), ((V)(3D))), (SEqS(k_136, "crack") ? ((V)("#b9ab92")) : GetC(S_135, "fr", ref _ic[65]))));
if ((SEqS(k_136, "curt") || SEqS(k_136, "flower"))) {
Call(curtains_38, V.Undef, o_133, x_134, ((V)(y_139)), ((V)(w_137)), ((V)(h_138)), GetC(S_135, "cu", ref _ic[67]));
}
if (SEqS(k_136, "lace")) {
Call(curtains_38, V.Undef, o_133, x_134, ((V)(y_139)), ((V)(w_137)), ((V)(h_138)), ((V)("#ffffff")));
{
double i_167 = 0;
i_167 = 0D;
while (true) {
if (!((i_167 < 5D))) break;
InvokeC(o_133, "push", ref _ic[68], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((((ToNum(x_134) - (w_137 / 2D)) - 10D) + ((i_167 % 2D) * 6D)))), ((V)(((y_139 + 6D) + (i_167 * 9D)))), ((V)(1.6))), ((V)("#e6e0d2"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(Add(Add(x_134, ((V)((w_137 / 2D)))), ((V)(6D))), ((V)(((i_167 % 2D) * 4D)))), ((V)(((y_139 + 6D) + (i_167 * 9D)))), ((V)(1.6))), ((V)("#e6e0d2"))));
i_167++;
}
}
}
if (SEqS(k_136, "flower")) {
InvokeC(o_133, "push", ref _ic[69], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_134) - (w_137 / 2D)) - 4D))), ((V)(((y_139 + h_138) + 6D))), ((V)((w_137 + 8D))), ((V)(12D)), ((V)(3D))), ((V)("#b97a42"))));
InvokeC(Arr(((V)("#e3946a")), ((V)("#f2c255")), CR_15, ((V)("#c4a0e0")), ((V)("#e3946a")), ((V)("#f2c255"))), "forEach", ref _ic[71], Fn((V _arrowThis177, int _argc169, V c_175, V i_176, V _a173, V _a174, V[] _rest170) => {
double fx_178 = 0;
fx_178 = (((ToNum(x_134) - (w_137 / 2D)) + 6D) + ((ToNum(i_176) * (w_137 - 12D)) / 5D));
InvokeC(o_133, "push", ref _ic[70], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(fx_178)), ((V)(((y_139 + h_138) + 4D))), ((V)(5.5))), ((V)("#7ab45c"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(fx_178)), ((V)(((y_139 + h_138) + 2D))), ((V)(3.4))), c_175));
return default;
}, 2, "", true));
}
return default;
}, 3, "window_", false);
light_41 = Fn((V _self179, int _argc180, V o_186, V x_187, V S_188, V sw_189, V[] _rest181) => {
V k_190 = default;
V cord_191 = default;
if (_self179.IsNullish) _self179 = GlobalV;
k_190 = GetC(S_188, "k", ref _ic[72]);
cord_191 = Fn((V _arrowThis199, int _argc192, V y_198, V _a195, V _a196, V _a197, V[] _rest193) => {
return InvokeC(o_186, "push", ref _ic[73], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_187).S(" 0V").V(y_198).End())), ((V)("none")), ((V)("#6a5a4a")), ((V)(1.6))));
}, 1, "", true);
if (SEqS(k_190, "none")) {
return default;
}
if (SEqS(k_190, "halo")) {
InvokeC(o_186, "push", ref _ic[74], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_187) - 30D)).S(" 0V30M").V(Add(x_187, ((V)(30D)))).S(" 0V30M").V(x_187).S(" 0V48").End())), ((V)("none")), ((V)("#8a8fa8")), ((V)(1D))));
InvokeC(Arr(Arr(((V)(30D)), ((V)(42D)), ((V)(11D)), ((V)("#4fe0d0")), ((V)("#d6fffa"))), Arr(((V)(40D)), ((V)(30D)), ((V)(8D)), ((V)("#8f7bff")), ((V)("#e6e0ff"))), Arr(((V)(48D)), ((V)(18D)), ((V)(5D)), ((V)("#ff4fd8")), ((V)("#ffe0f6")))), "forEach", ref _ic[76], Fn((V _arrowThis217, int _argc200, V _a202, V _a203, V _a204, V _a205, V[] _rest201) => {
V y_208 = default;
V rx_210 = default;
V ry_212 = default;
V c_214 = default;
V h_216 = default;
{ V _t206 = ListOf(_a202);
{ V _t207 = GetIdx(_t206, 0D);
y_208 = _t207; }
{ V _t209 = GetIdx(_t206, 1D);
rx_210 = _t209; }
{ V _t211 = GetIdx(_t206, 2D);
ry_212 = _t211; }
{ V _t213 = GetIdx(_t206, 3D);
c_214 = _t213; }
{ V _t215 = GetIdx(_t206, 4D);
h_216 = _t215; }
}
return InvokeC(o_186, "push", ref _ic[75], Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_187, y_208, rx_210, ry_212), ((V)("none")), c_214, ((V)(12D)), ((V)(0.2))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_187, y_208, rx_210, ry_212), ((V)("none")), c_214, ((V)(4.4))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_187, y_208, rx_210, ry_212), ((V)("none")), h_216, ((V)(1.6))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)((ToNum(x_187) - (ToNum(rx_210) * 0.45)))), ((V)((ToNum(y_208) - (ToNum(ry_212) * 0.75)))), ((V)((ToNum(rx_210) * 0.22))), ((V)(1D))), ((V)("#ffffff")), ((V)(0D)), ((V)(0D)), ((V)(0.8))));
}, 1, "", true));
return default;
}
if (SEqS(k_190, "laser")) {
double W_218 = 0;
double Ln_219 = 0;
V C_220 = default;
W_218 = (Truthy(sw_189) ? 36D : 90D);
Ln_219 = (Truthy(sw_189) ? 40D : 230D);
C_220 = Arr(((V)("#ff3b6b")), ((V)("#4fe0d0")), ((V)("#a6f06a")), ((V)("#8f7bff")), ((V)("#ffd66b")));
InvokeC(o_186, "push", ref _ic[77], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_187) - W_218)).S(" 0V8M").V(Add(x_187, ((V)(W_218)))).S(" 0V8").End())), ((V)("none")), ((V)("#6a6f80")), ((V)(1.4))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_187) - W_218) - 6D))), ((V)(8D)), ((V)(((2D * W_218) + 12D))), ((V)(7D)), ((V)(2D))), ((V)("#3a3d4a")), ((V)("#22242e")), ((V)(1D))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(((ToNum(x_187) - W_218) - 4D)).S(" 11.5H").V(Add(Add(x_187, ((V)(W_218))), ((V)(4D)))).End())), ((V)("none")), ((V)("#6a6f80")), ((V)(0.8))));
{
double i_221 = 0;
i_221 = 0D;
while (true) {
if (!((i_221 < 5D))) break;
double h0_223 = 0;
V c_224 = default;
h0_223 = ((ToNum(x_187) - W_218) + ((i_221 * W_218) / 2D));
c_224 = GetIdx(C_220, i_221);
{
double j_225 = 0;
j_225 = (-1D);
while (true) {
if (!((j_225 <= 1D))) break;
double ex_227 = 0;
double ey_228 = 0;
V dl_229 = default;
ex_227 = ((h0_223 + (j_225 * (Truthy(sw_189) ? 9D : 70D))) + ((i_221 - 2D) * (Truthy(sw_189) ? 3D : 24D)));
ey_228 = (15D + Ln_219);
dl_229 = ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, ((V)(h0_223)))).S(" 18L").V(Call(f1_12, V.Undef, ((V)(ex_227)))).S(" ").V(Call(f1_12, V.Undef, ((V)(ey_228)))).End()));
InvokeC(o_186, "push", ref _ic[78], Call(pd_20, V.Undef, dl_229, ((V)("none")), c_224, ((V)(3.6)), ((V)(0.16))), Call(pd_20, V.Undef, dl_229, ((V)("none")), c_224, ((V)(1D)), ((V)(0.8))));
if (!(Truthy(sw_189))) {
InvokeC(o_186, "push", ref _ic[79], Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(ex_227)), ((V)(ey_228)), ((V)(5D)), ((V)(2D))), c_224, ((V)(0D)), ((V)(0D)), ((V)(0.5))));
}
j_225++;
}
}
InvokeC(o_186, "push", ref _ic[80], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((h0_223 - 5D))), ((V)(14D)), ((V)(10D)), ((V)(6D)), ((V)(2D))), ((V)("#22242e"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(h0_223)), ((V)(19D)), ((V)(2.2))), c_224));
i_221++;
}
}
return default;
}
if (SEqS(k_190, "truss")) {
double W_230 = 0;
double Ln_231 = 0;
V C_232 = default;
double n_233 = 0;
JsStrBuf z_234 = null;
W_230 = (Truthy(sw_189) ? 40D : 110D);
Ln_231 = (Truthy(sw_189) ? 36D : 170D);
C_232 = Arr(((V)("#ff9d4a")), ((V)("#4fe0d0")), ((V)("#ff4fd8")), ((V)("#ffd66b")), ((V)("#6ac8ff")));
n_233 = (Truthy(sw_189) ? 3D : 5D);
InvokeC(o_186, "push", ref _ic[81], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(((ToNum(x_187) - W_230) + 10D)).S(" 0V6M").N((ToNum(Add(x_187, ((V)(W_230)))) - 10D)).S(" 0V6").End())), ((V)("none")), ((V)("#9aa0ae")), ((V)(1.4))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_187) - W_230))), ((V)(6D)), ((V)((2D * W_230))), ((V)(10D)), ((V)(1.5))), ((V)("#c9cfd8")), ((V)("#7a8090")), ((V)(1D))));
z_234 = JsStrBuf.Local("");
{
double i_235 = 0;
i_235 = 0D;
while (true) {
if (!((i_235 <= (2D * W_230)))) break;
z_234.S((NumTruthy(i_235) ? "L" : "M")).V(Call(f1_12, V.Undef, ((V)(((ToNum(x_187) - W_230) + i_235))))).S(" ").N((NumTruthy(((i_235 / 8D) % 2D)) ? 15D : 7D));
i_235 = (i_235 + 8D);
}
}
InvokeC(o_186, "push", ref _ic[82], Call(pd_20, V.Undef, ((V)(z_234.Str)), ((V)("none")), ((V)("#7a8090")), ((V)(1D))));
{
double i_237 = 0;
i_237 = 0D;
while (true) {
if (!((i_237 < n_233))) break;
double h0_239 = 0;
V c_240 = default;
double tx_241 = 0;
double sp_242 = 0;
h0_239 = (((ToNum(x_187) - W_230) + 14D) + ((i_237 * ((2D * W_230) - 28D)) / (n_233 - 1D)));
c_240 = GetIdx(C_232, i_237);
tx_241 = (h0_239 + ((i_237 - ((n_233 - 1D) / 2D)) * (Truthy(sw_189) ? 6D : 34D)));
sp_242 = (Truthy(sw_189) ? 9D : 34D);
Invoke(o_186, "push", Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, ((V)((h0_239 - 4D))))).S(" 26L").V(Call(f1_12, V.Undef, ((V)((tx_241 - sp_242))))).S(" ").N((26D + Ln_231)).S("L").V(Call(f1_12, V.Undef, ((V)((tx_241 + sp_242))))).S(" ").N((26D + Ln_231)).S("L").V(Call(f1_12, V.Undef, ((V)((h0_239 + 4D))))).S(" 26Z").End())), c_240, ((V)(0D)), ((V)(0D)), ((V)(0.14))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, ((V)((h0_239 - 7D))))).S(" 16V24M").V(Call(f1_12, V.Undef, ((V)((h0_239 + 7D))))).S(" 16V24").End())), ((V)("none")), ((V)("#2c2e38")), ((V)(2D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(h0_239)), ((V)(23D)), ((V)(6.5))), ((V)("#2c2e38")), ((V)("#1a1b22")), ((V)(1D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(h0_239)), ((V)(24.5)), ((V)(3.6))), c_240), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((h0_239 - 1.2))), ((V)(23.4)), ((V)(1.2))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.9))));
i_237++;
}
}
return default;
}
if (SEqS(k_190, "crys")) {
V R_243 = default;
Call(cord_191, V.Undef, ((V)(8D)));
R_243 = Arr(((V)("#bff0ff")), ((V)("#e6d9ff")), ((V)("#ffe0f6")), ((V)("#fff1b8")), ((V)("#c8ffe6")));
InvokeC(o_186, "push", ref _ic[83], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_187, ((V)(34D)), ((V)(46D))), ((V)("url(#gNeon)")), ((V)(0D)), ((V)(0D)), ((V)(0.7))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_187, ((V)(22D)), ((V)(34D)), ((V)(7D))), ((V)("none")), GOLD_17, ((V)(3D))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_187, ((V)(34D)), ((V)(22D)), ((V)(5D))), ((V)("none")), GOLD_17, ((V)(2.4))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_187).S(" 8V40").End())), ((V)("none")), GOLD_17, ((V)(2.4))));
{
double i_244 = 0;
i_244 = 0D;
while (true) {
if (!((i_244 < 9D))) break;
double a_246 = 0;
double dx_247 = 0;
double dy_248 = 0;
double Lq_249 = 0;
a_246 = (((i_244 / 9D) * System.Math.PI) * 2D);
dx_247 = (FdLibm.Cos(a_246) * 34D);
dy_248 = (22D + (FdLibm.Sin(a_246) * 7D));
Lq_249 = (10D + ((i_244 % 3D) * 5D));
InvokeC(o_186, "push", ref _ic[84], Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_187, ((V)(dx_247))), ((V)((dy_248 + (Lq_249 * 0.5)))), ((V)(5.5))), GetIdx(R_243, (i_244 % 5D)), ((V)(0D)), ((V)(0D)), ((V)(0.35))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Add(x_187, ((V)(dx_247))))).S(" ").V(Call(f1_12, V.Undef, ((V)(dy_248)))).S("l-3 ").V(Call(f1_12, V.Undef, ((V)((Lq_249 * 0.5))))).S("l3 ").V(Call(f1_12, V.Undef, ((V)((Lq_249 * 0.5))))).S("l3 -").V(Call(f1_12, V.Undef, ((V)((Lq_249 * 0.5))))).S("z").End())), GetIdx(R_243, (i_244 % 5D)), WH_16, ((V)(0.8)), ((V)(0.95))));
i_244++;
}
}
{
double i_250 = 0;
i_250 = 0D;
while (true) {
if (!((i_250 < 5D))) break;
double dx_252 = 0;
dx_252 = ((i_250 - 2D) * 9D);
InvokeC(o_186, "push", ref _ic[85], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Add(x_187, ((V)(dx_252))))).S(" 36l-2.6 8l2.6 9l2.6-9z").End())), GetIdx(R_243, ((i_250 + 2D) % 5D)), WH_16, ((V)(0.8))));
i_250++;
}
}
return default;
}
if ((!SEqS(k_190, "neon") && !SEqS(k_190, "disco"))) {
InvokeC(o_186, "push", ref _ic[86], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_187, ((V)((SEqS(k_190, "chand") ? 40D : 44D))), ((V)(44D))), ((V)("url(#gWarm)")), ((V)(0D)), ((V)(0D)), ((V)(0.8))));
}
if (SEqS(k_190, "bulb")) {
Call(cord_191, V.Undef, ((V)(22D)));
InvokeC(o_186, "push", ref _ic[87], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_187) - 4D))), ((V)(20D)), ((V)(8D)), ((V)(7D)), ((V)(2D))), ((V)("#6a625c"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_187, ((V)(32D)), ((V)(6.5))), ((V)("#fff6c8")), ((V)("#d9c48a")), ((V)(1D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_187) - 2D))), ((V)(30D)), ((V)(2D))), WH_16));
} else {
if (SEqS(k_190, "jar")) {
Call(cord_191, V.Undef, ((V)(14D)));
InvokeC(o_186, "push", ref _ic[88], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_187) - 9D))), ((V)(14D)), ((V)(18D)), ((V)(4D)), ((V)(1.5))), ((V)("#a9b0b4"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_187) - 10D))), ((V)(18D)), ((V)(20D)), ((V)(24D)), ((V)(6D))), ((V)("#fff4c8")), ((V)("#c9b48e")), ((V)(1.2))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_187, ((V)(30D)), ((V)(4D))), ((V)("#ffd66b"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_187) - 7D))), ((V)(21D)), ((V)(4D)), ((V)(14D)), ((V)(2D))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.7))));
} else {
if (SEqS(k_190, "wicker")) {
Call(cord_191, V.Undef, ((V)(16D)));
InvokeC(o_186, "push", ref _ic[89], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_187) - 24D)).S(" 40Q").N((ToNum(x_187) - 24D)).S(" 16 ").V(x_187).S(" 16Q").V(Add(x_187, ((V)(24D)))).S(" 16 ").V(Add(x_187, ((V)(24D)))).S(" 40Z").End())), ((V)("#d9b47a")), ((V)("#a8824e")), ((V)(1.2))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_187) - 22D)).S(" 32H").V(Add(x_187, ((V)(22D)))).S("M").N((ToNum(x_187) - 18D)).S(" 24H").V(Add(x_187, ((V)(18D)))).S("M").N((ToNum(x_187) - 10D)).S(" 17V40M").V(x_187).S(" 16V40M").V(Add(x_187, ((V)(10D)))).S(" 17V40").End())), ((V)("none")), ((V)("#b8925a")), ((V)(1D))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_187, ((V)(41D)), ((V)(14D)), ((V)(3.5))), ((V)("#fff6c8"))));
} else {
if (SEqS(k_190, "neon")) {
Call(cord_191, V.Undef, ((V)(10D)));
InvokeC(o_186, "push", ref _ic[90], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_187, ((V)(32D)), ((V)(20D))), ((V)("none")), ((V)("#4fe0d0")), ((V)(9D)), ((V)(0.3))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_187, ((V)(32D)), ((V)(20D))), ((V)("none")), ((V)("#bffcf4")), ((V)(3D))));
InvokeC(o_186, "push", ref _ic[91], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_187, ((V)(32D)), ((V)(13D))), ((V)("none")), ((V)("#ff9d4a")), ((V)(7D)), ((V)(0.3))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_187, ((V)(32D)), ((V)(13D))), ((V)("none")), ((V)("#ffe0c0")), ((V)(2.4))));
} else {
if (SEqS(k_190, "disco")) {
InvokeC(o_186, "push", ref _ic[92], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_187).S(" 0V14").End())), ((V)("none")), ((V)("#c9cde8")), ((V)(2D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_187, ((V)(34D)), ((V)(22D))), ((V)("url(#dBall)"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_187) - 22D)).S(" 26H").V(Add(x_187, ((V)(22D)))).S("M").N((ToNum(x_187) - 22D)).S(" 34H").V(Add(x_187, ((V)(22D)))).S("M").N((ToNum(x_187) - 21D)).S(" 42H").V(Add(x_187, ((V)(21D)))).S("M").N((ToNum(x_187) - 8D)).S(" 13V55M").V(Add(x_187, ((V)(8D)))).S(" 13V55").End())), ((V)("none")), ((V)("#5a5f96")), ((V)(1D)), ((V)(0.6))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_187) - 13D))), ((V)(21D)), ((V)(8D)), ((V)(7D)), ((V)(1D))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.85))));
} else {
if (SEqS(k_190, "globe")) {
Call(cord_191, V.Undef, ((V)(14D)));
InvokeC(o_186, "push", ref _ic[93], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_187) - 5D))), ((V)(12D)), ((V)(10D)), ((V)(5D)), ((V)(2D))), ((V)("#2c2d31"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_187, ((V)(32D)), ((V)(16D))), ((V)("#f6f1e2")), ((V)("#d6cdb6")), ((V)(1D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_187) - 5D))), ((V)(26D)), ((V)(5D))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_187, ((V)(34D)), ((V)(6D))), ((V)("#fff1a8")), ((V)(0D)), ((V)(0D)), ((V)(0.8))));
} else {
if (SEqS(k_190, "sprinkle")) {
Call(cord_191, V.Undef, ((V)(14D)));
InvokeC(o_186, "push", ref _ic[94], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_187) - 22D)).S(" 36Q").N((ToNum(x_187) - 20D)).S(" 14 ").V(x_187).S(" 14Q").V(Add(x_187, ((V)(20D)))).S(" 14 ").V(Add(x_187, ((V)(22D)))).S(" 36Z").End())), ((V)("#cdb8f5")), ((V)("#a98be8")), ((V)(1.2))));
InvokeC(Arr(((V)("#4fe0d0")), ((V)("#ffd66b")), ((V)("#ff9d4a")), ((V)("#a6f06a")), ((V)("#6ac8ff"))), "forEach", ref _ic[96], Fn((V _arrowThis261, int _argc253, V c_259, V i_260, V _a257, V _a258, V[] _rest254) => {
return InvokeC(o_186, "push", ref _ic[95], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_187) - 15D) + (ToNum(i_260) * 7D)))), ((V)((20D + ((ToNum(i_260) % 2D) * 7D)))), ((V)(5D)), ((V)(2.4)), ((V)(1.2))), c_259));
}, 2, "", true));
{
double i_262 = 0;
i_262 = 0D;
while (true) {
if (!((i_262 < 5D))) break;
InvokeC(o_186, "push", ref _ic[97], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(((ToNum(x_187) - 22D) + (i_262 * 11D))).S(" 36q2 6 0 8").End())), ((V)("none")), ((V)("#bff0dc")), ((V)(4D))));
i_262++;
}
}
InvokeC(o_186, "push", ref _ic[98], Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_187, ((V)(37D)), ((V)(12D)), ((V)(3D))), ((V)("#fff6c8"))));
} else {
if (SEqS(k_190, "chand")) {
Call(cord_191, V.Undef, ((V)(10D)));
InvokeC(o_186, "push", ref _ic[99], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_187, ((V)(12D)), ((V)(4D))), ((V)("url(#hsGold)"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_187) - 34D)).S(" 34Q").V(x_187).S(" 50 ").V(Add(x_187, ((V)(34D)))).S(" 34").End())), ((V)("none")), GOLD_17, ((V)(3D))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_187) - 20D)).S(" 28Q").V(x_187).S(" 40 ").V(Add(x_187, ((V)(20D)))).S(" 28").End())), ((V)("none")), GOLD_17, ((V)(2.4))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_187).S(" 12V44").End())), ((V)("none")), GOLD_17, ((V)(3D))));
InvokeC(Arr(((V)((-34D))), ((V)((-20D))), ((V)(0D)), ((V)(20D)), ((V)(34D))), "forEach", ref _ic[101], Fn((V _arrowThis272, int _argc264, V dx_270, V i_271, V _a268, V _a269, V[] _rest265) => {
double yy_273 = 0;
yy_273 = (SEqN(i_271, 2D) ? 44D : ((System.Math.Abs(ToNum(dx_270)) > 30D) ? 34D : 28D));
InvokeC(o_186, "push", ref _ic[100], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(Add(x_187, dx_270)) - 2.4))), ((V)((yy_273 - 10D))), ((V)(4.8)), ((V)(10D)), ((V)(1.5))), CR_15), Call(pd_20, V.Undef, Call(ell_14, V.Undef, Add(x_187, dx_270), ((V)((yy_273 - 13D))), ((V)(2.4)), ((V)(3.6))), ((V)("#ffb347"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Add(x_187, dx_270)).S(" ").N((yy_273 + 2D)).S("l-3 6l3 5l3-5z").End())), ((V)("#e9f7fd")), ((V)("#bfe4ff")), ((V)(0.8))));
return default;
}, 2, "", true));
}
}
}
}
}
}
}
}
return default;
}, 4, "light", false);
art_42 = Fn((V _self274, int _argc275, V o_281, V x_282, V S_283, V T_284, V[] _rest276) => {
V k_285 = default;
if (_self274.IsNullish) _self274 = GlobalV;
k_285 = GetC(S_283, "k", ref _ic[102]);
if (SEqS(k_285, "none")) {
return default;
}
if (SEqS(k_285, "cards")) {
InvokeC(Arr(Arr(((V)((-20D))), ((V)(22D)), ((V)((-0.12))), ((V)("#f2c255"))), Arr(((V)(6D)), ((V)(18D)), ((V)(0.1)), ((V)("#84b6c9"))), Arr(((V)((-6D))), ((V)(40D)), ((V)(0.06)), ((V)("#e3946a"))), Arr(((V)(20D)), ((V)(38D)), ((V)((-0.08))), ((V)("#9fc684")))), "forEach", ref _ic[108], Fn((V _arrowThis301, int _argc286, V _a288, V _a289, V _a290, V _a291, V[] _rest287) => {
V cx_302 = default;
double w_303 = 0;
double h_304 = 0;
double co_305 = 0;
double si_306 = 0;
V P_307 = default;
V dx_294 = default;
V y_296 = default;
V r_298 = default;
V c_300 = default;
{ V _t292 = ListOf(_a288);
{ V _t293 = GetIdx(_t292, 0D);
dx_294 = _t293; }
{ V _t295 = GetIdx(_t292, 1D);
y_296 = _t295; }
{ V _t297 = GetIdx(_t292, 2D);
r_298 = _t297; }
{ V _t299 = GetIdx(_t292, 3D);
c_300 = _t299; }
}
cx_302 = Add(x_282, dx_294);
w_303 = 22D;
h_304 = 15D;
co_305 = FdLibm.Cos(ToNum(r_298));
si_306 = FdLibm.Sin(ToNum(r_298));
P_307 = InvokeC(Arr(Arr(((V)(((-w_303) / 2D))), ((V)(((-h_304) / 2D)))), Arr(((V)((w_303 / 2D))), ((V)(((-h_304) / 2D)))), Arr(((V)((w_303 / 2D))), ((V)((h_304 / 2D)))), Arr(((V)(((-w_303) / 2D))), ((V)((h_304 / 2D))))), "map", ref _ic[103], FnTup((V _arrowThis319, int _argc308, V _a310, V _a311, V _a312, V _a313, V[] _rest309) => {
V a_316 = default;
V b_318 = default;
{ V _t314 = ListOf(_a310);
{ V _t315 = GetIdx(_t314, 0D);
a_316 = _t315; }
{ V _t317 = GetIdx(_t314, 1D);
b_318 = _t317; }
}
return new Tup(((V)((ToNum(Add(cx_302, ((V)((ToNum(a_316) * co_305))))) - (ToNum(b_318) * si_306)))), Add(Add(y_296, ((V)((ToNum(a_316) * si_306)))), ((V)((ToNum(b_318) * co_305)))));
}, 1, "", true));
InvokeC(o_281, "push", ref _ic[107], Call(pd_20, V.Undef, InvokeC(K_9, "pathOf", ref _ic[104], P_307), WH_16, ((V)("#c9bfa8")), ((V)(1D))), Call(pd_20, V.Undef, InvokeC(K_9, "pathOf", ref _ic[106], InvokeC(P_307, "map", ref _ic[105], FnTup((V _arrowThis331, int _argc320, V _a322, V _a323, V _a324, V _a325, V[] _rest321) => {
V a_328 = default;
V b_330 = default;
{ V _t326 = ListOf(_a322);
{ V _t327 = GetIdx(_t326, 0D);
a_328 = _t327; }
{ V _t329 = GetIdx(_t326, 1D);
b_330 = _t329; }
}
return new Tup(Add(cx_302, ((V)(((ToNum(a_328) - ToNum(cx_302)) * 0.7)))), Add(y_296, ((V)(((ToNum(b_330) - ToNum(y_296)) * 0.6)))));
}, 1, "", true))), c_300, ((V)(0D)), ((V)(0D)), ((V)(0.8))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, cx_302, ((V)(((ToNum(y_296) - (h_304 / 2D)) + 1D))), ((V)(1.8))), ((V)("#e2554a"))));
return default;
}, 1, "", true));
} else {
if (SEqS(k_285, "map")) {
Invoke(o_281, "push", Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_282) - 32D))), ((V)(14D)), ((V)(64D)), ((V)(44D)), ((V)(2D))), ((V)("#efe0bc")), ((V)("#c9b48e")), ((V)(1.2))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_282) - 22D)).S(" 30q8-10 16-2t14 4q4 10-8 12t-18-4z").End())), ((V)("#a8c88a")), ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Add(x_282, ((V)(8D)))).S(" 22q10-4 16 4t-4 10z").End())), ((V)("#a8c88a")), ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_282) - 14D)).S(" 48l8-6l8 4l10-8").End())), ((V)("none")), ((V)("#e2554a")), ((V)(1.4))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Add(x_282, ((V)(14D)))).S(" 36l3 3m0-3l-3 3").End())), ((V)("none")), ((V)("#e2554a")), ((V)(1.6))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_282) - 32D))), ((V)(14D)), ((V)(2.4))), ((V)("#b8714a"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_282, ((V)(32D))), ((V)(14D)), ((V)(2.4))), ((V)("#b8714a"))));
} else {
if (SEqS(k_285, "flowers")) {
InvokeC(o_281, "push", ref _ic[109], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_282) - 26D))), ((V)(12D)), ((V)(52D)), ((V)(50D)), ((V)(4D))), ((V)("url(#hsWood)"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_282) - 21D))), ((V)(17D)), ((V)(42D)), ((V)(40D)), ((V)(2D))), ((V)("#fbf6e8"))));
InvokeC(Arr(Arr(((V)((-8D))), ((V)(30D)), ((V)("#e3946a"))), Arr(((V)(8D)), ((V)(26D)), ((V)("#c4a0e0"))), Arr(((V)(0D)), ((V)(42D)), ((V)("#f2c255")))), "forEach", ref _ic[113], Fn((V _arrowThis345, int _argc332, V _a334, V _a335, V _a336, V _a337, V[] _rest333) => {
V dx_340 = default;
V y_342 = default;
V c_344 = default;
{ V _t338 = ListOf(_a334);
{ V _t339 = GetIdx(_t338, 0D);
dx_340 = _t339; }
{ V _t341 = GetIdx(_t338, 1D);
y_342 = _t341; }
{ V _t343 = GetIdx(_t338, 2D);
c_344 = _t343; }
}
InvokeC(o_281, "push", ref _ic[110], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Add(x_282, dx_340)).S(" ").V(Add(y_342, ((V)(4D)))).S("Q").V(Add(Add(x_282, dx_340), ((V)(2D)))).S(" ").V(Add(y_342, ((V)(12D)))).S(" ").V(x_282).S(" 54").End())), ((V)("none")), ((V)("#7ab45c")), ((V)(1.4))));
{
double i_346 = 0;
i_346 = 0D;
while (true) {
if (!((i_346 < 5D))) break;
double a_348 = 0;
a_348 = (((i_346 / 5D) * System.Math.PI) * 2D);
InvokeC(o_281, "push", ref _ic[111], Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(Add(x_282, dx_340), ((V)((4D * FdLibm.Cos(a_348))))), Add(y_342, ((V)((4D * FdLibm.Sin(a_348))))), ((V)(3D))), c_344));
i_346++;
}
}
InvokeC(o_281, "push", ref _ic[112], Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_282, dx_340), y_342, ((V)(2D))), ((V)("#fff1a8"))));
return default;
}, 1, "", true));
} else {
if (SEqS(k_285, "clock")) {
{
double i_349 = 0;
i_349 = 0D;
while (true) {
if (!((i_349 < 12D))) break;
double a_351 = 0;
double r_352 = 0;
a_351 = (((i_349 / 12D) * System.Math.PI) * 2D);
r_352 = (NumTruthy((i_349 % 2D)) ? 26D : 32D);
InvokeC(o_281, "push", ref _ic[114], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Add(x_282, ((V)((18D * FdLibm.Cos(a_351))))))).S(" ").V(Call(f1_12, V.Undef, ((V)((36D + (18D * FdLibm.Sin(a_351))))))).S("L").V(Call(f1_12, V.Undef, Add(x_282, ((V)((r_352 * FdLibm.Cos(a_351))))))).S(" ").V(Call(f1_12, V.Undef, ((V)((36D + (r_352 * FdLibm.Sin(a_351))))))).End())), ((V)("none")), (NumTruthy((i_349 % 2D)) ? ((V)("#e2554a")) : GOLD_17), ((V)(2.4))));
InvokeC(o_281, "push", ref _ic[115], Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_282, ((V)((r_352 * FdLibm.Cos(a_351))))), ((V)((36D + (r_352 * FdLibm.Sin(a_351))))), ((V)(2.6))), ((V)((NumTruthy((i_349 % 2D)) ? "#e2554a" : "#5cc8c0")))));
i_349++;
}
}
InvokeC(o_281, "push", ref _ic[116], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_282, ((V)(36D)), ((V)(17D))), ((V)("url(#hsClock)")), ((V)("#c9b48e")), ((V)(1.2))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_282).S(" 36L").N((ToNum(x_282) - 6D)).S(" 30").End())), ((V)("none")), ((V)("#3b2e28")), ((V)(2.4))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_282).S(" 36L").V(Add(x_282, ((V)(8D)))).S(" 27").End())), ((V)("none")), ((V)("#3b2e28")), ((V)(1.6))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_282, ((V)(36D)), ((V)(2D))), ((V)("#e2554a"))));
} else {
if (SEqS(k_285, "records")) {
InvokeC(Arr(Arr(((V)((-24D))), ((V)(28D))), Arr(((V)(2D)), ((V)(22D))), Arr(((V)(26D)), ((V)(34D)))), "forEach", ref _ic[117], Fn((V _arrowThis365, int _argc353, V _a355, V i_359, V _a357, V _a358, V[] _rest354) => {
V dx_362 = default;
V y_364 = default;
{ V _t360 = ListOf(_a355);
{ V _t361 = GetIdx(_t360, 0D);
dx_362 = _t361; }
{ V _t363 = GetIdx(_t360, 1D);
y_364 = _t363; }
}
return Invoke(o_281, "push", Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_282, dx_362), Add(y_364, ((V)(8D))), ((V)(14D))), ((V)("#2b2b33"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_282, dx_362), Add(y_364, ((V)(8D))), ((V)(9D))), ((V)("none")), ((V)("#4a4a56")), ((V)(1D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_282, dx_362), Add(y_364, ((V)(8D))), ((V)(5D))), GetK(Arr(((V)("#e2554a")), ((V)("#ffd23f")), ((V)("#5cc8c0"))), i_359)), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_282, dx_362), Add(y_364, ((V)(8D))), ((V)(1.2))), ((V)("#2b2b33"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(Add(x_282, dx_362)) - 8D)).S(" ").V(Add(y_364, ((V)(2D)))).S("A10 10 0 0 1 ").V(Add(Add(x_282, dx_362), ((V)(2D)))).S(" ").N((ToNum(y_364) - 2D)).End())), ((V)("none")), WH_16, ((V)(1.4)), ((V)(0.5))));
}, 2, "", true));
} else {
if (SEqS(k_285, "canvas")) {
InvokeC(o_281, "push", ref _ic[118], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_282) - 28D))), ((V)(12D)), ((V)(56D)), ((V)(50D)), ((V)(1D))), ((V)("#fbfaf6")), ((V)("#d4d0c6")), ((V)(1.2))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_282) - 8D))), ((V)(32D)), ((V)(12D))), ((V)("#e8b04a"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_282) - 2D))), ((V)(26D)), ((V)(22D)), ((V)(26D)), ((V)(1D))), ((V)("#c46a4a")), ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_282) - 24D)).S(" 54Q").V(x_282).S(" 40 ").V(Add(x_282, ((V)(24D)))).S(" 50").End())), ((V)("none")), ((V)("#5a6270")), ((V)(3D))));
} else {
if (SEqS(k_285, "rainbow")) {
InvokeC(Arr(((V)("#ff9d4a")), ((V)("#ffd66b")), ((V)("#a6f06a")), ((V)("#6ac8ff")), ((V)("#8f7bff"))), "forEach", ref _ic[120], Fn((V _arrowThis374, int _argc366, V c_372, V i_373, V _a370, V _a371, V[] _rest367) => {
double r_375 = 0;
r_375 = (30D - (ToNum(i_373) * 5.5));
InvokeC(o_281, "push", ref _ic[119], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_282) - r_375)).S(" 58A").N(r_375).S(" ").N(r_375).S(" 0 0 1 ").V(Add(x_282, ((V)(r_375)))).S(" 58").End())), ((V)("none")), c_372, ((V)(5.5))));
return default;
}, 2, "", true));
InvokeC(o_281, "push", ref _ic[121], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_282) - 30D))), ((V)(56D)), ((V)(8D))), WH_16), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_282) - 22D))), ((V)(54D)), ((V)(9D))), WH_16), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_282, ((V)(22D))), ((V)(54D)), ((V)(9D))), WH_16), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_282, ((V)(30D))), ((V)(56D)), ((V)(8D))), WH_16));
} else {
if (SEqS(k_285, "portrait")) {
Invoke(o_281, "push", Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_282, ((V)(36D)), ((V)(26D)), ((V)(30D))), ((V)("url(#hsGold)")), ((V)("#c9961f")), ((V)(1.2))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_282, ((V)(36D)), ((V)(20D)), ((V)(24D))), ((V)("#7a1e2c"))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_282, ((V)(44D)), ((V)(12D)), ((V)(11D))), ((V)("#fbe3c4"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_282) - 4D))), ((V)(42D)), ((V)(1.6))), ((V)("#3b2e28"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_282, ((V)(4D))), ((V)(42D)), ((V)(1.6))), ((V)("#3b2e28"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_282) - 9D)).S(" 33L").N((ToNum(x_282) - 9D)).S(" 24L").N((ToNum(x_282) - 4D)).S(" 29L").V(x_282).S(" 22L").V(Add(x_282, ((V)(4D)))).S(" 29L").V(Add(x_282, ((V)(9D)))).S(" 24L").V(Add(x_282, ((V)(9D)))).S(" 33Z").End())), GOLD_17, ((V)("#c9961f")), ((V)(1D))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_282) - 4D)).S(" 48q4 3 8 0").End())), ((V)("none")), ((V)("#c4651f")), ((V)(1.4))));
}
}
}
}
}
}
}
}
return default;
}, 4, "art", false);
rust_43 = Fn((V _self376, int _argc377, V o_383, V P_384, V _a381, V _a382, V[] _rest378) => {
V web_385 = default;
if (_self376.IsNullish) _self376 = GlobalV;
web_385 = Fn((V _arrowThis394, int _argc386, V x_392, V s_393, V _a390, V _a391, V[] _rest387) => {
JsStrBuf d_395 = null;
d_395 = JsStrBuf.Local("");
{
double i_396 = 0;
i_396 = 1D;
while (true) {
if (!((i_396 <= 3D))) break;
d_395.S("M").V(x_392).S(" ").N((i_396 * 9D)).S("Q").V(Add(x_392, ((V)(((ToNum(s_393) * i_396) * 5D))))).S(" ").N((i_396 * 6D)).S(" ").V(Add(x_392, ((V)(((ToNum(s_393) * i_396) * 9D))))).S(" 0");
i_396++;
}
}
d_395.S("M").V(x_392).S(" 0L").V(Add(x_392, ((V)((ToNum(s_393) * 30D))))).S(" 30M").V(x_392).S(" 0L").V(Add(x_392, ((V)((ToNum(s_393) * 14D))))).S(" 34M").V(x_392).S(" 0L").V(Add(x_392, ((V)((ToNum(s_393) * 34D))))).S(" 12");
InvokeC(o_383, "push", ref _ic[122], Call(pd_20, V.Undef, ((V)(d_395.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(1D)), ((V)(0.7))));
return default;
}, 2, "", true);
Call(web_385, V.Undef, ((V)(BL_22)), ((V)(1D)));
Call(web_385, V.Undef, ((V)(BR_23)), ((V)((-1D))));
InvokeC(o_383, "push", ref _ic[123], Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(214D)), ((V)(40D)), ((V)(18D)), ((V)(12D))), ((V)("#8a6a48")), ((V)(0D)), ((V)(0D)), ((V)(0.12))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(600D)), ((V)(26D)), ((V)(14D)), ((V)(20D))), ((V)("#8a6a48")), ((V)(0D)), ((V)(0D)), ((V)(0.1))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(60D)), ((V)(120D)), ((V)(16D)), ((V)(24D))), ((V)("#8a6a48")), ((V)(0D)), ((V)(0D)), ((V)(0.1))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(790D)), ((V)(110D)), ((V)(18D)), ((V)(22D))), ((V)("#8a6a48")), ((V)(0D)), ((V)(0D)), ((V)(0.1))));
InvokeC(o_383, "push", ref _ic[127], Call(pd_20, V.Undef, ((V)("M380 0L386 10L382 18L390 30L386 40")), ((V)("none")), Call(shade_11, V.Undef, GetC(P_384, "b0", ref _ic[124]), ((V)(0.7))), ((V)(1.4))), Call(pd_20, V.Undef, ((V)("M660 66L652 54L656 46L648 36")), ((V)("none")), Call(shade_11, V.Undef, GetC(P_384, "b0", ref _ic[125]), ((V)(0.7))), ((V)(1.4))), Call(pd_20, V.Undef, ((V)("M30 160L42 150L38 138L50 128")), ((V)("none")), Call(shade_11, V.Undef, GetC(P_384, "b0", ref _ic[126]), ((V)(0.7))), ((V)(1.4))));
InvokeC(o_383, "push", ref _ic[130], Call(pd_20, V.Undef, ((V)("M540 4Q552 8 548 22Q546 30 556 34L560 4Z")), ((V)("#f1e8d6")), Call(shade_11, V.Undef, GetC(P_384, "b0", ref _ic[128]), ((V)(0.8))), ((V)(1D))), Call(pd_20, V.Undef, ((V)("M170 70Q176 60 186 66L190 52L172 54Z")), ((V)("#f1e8d6")), Call(shade_11, V.Undef, GetC(P_384, "b0", ref _ic[129]), ((V)(0.8))), ((V)(1D))));
return default;
}, 2, "rust", false);
@fixed_44 = Fn((V _self398, int _argc399, V k_405, V a_406, V P_407, V o_408, V[] _rest400) => {
V x_410 = default;
V T_409 = default;
if (_self398.IsNullish) _self398 = GlobalV;
T_409 = (_argc399 > 4 ? _rest400[0] : V.Undef);
x_410 = GetIdx(a_406, 1D);
if (SEqS(k_405, "hwin")) {
double w_411 = 0;
double h_412 = 0;
double y_413 = 0;
w_411 = 54D;
h_412 = 44D;
y_413 = 22D;
Invoke(o_408, "push", Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_410) - (w_411 / 2D)) - 16D))), ((V)((y_413 - 2D))), ((V)(13D)), ((V)((h_412 + 4D))), ((V)(3D))), ((V)("#84b6c9"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, Add(Add(x_410, ((V)((w_411 / 2D)))), ((V)(3D))), ((V)((y_413 - 2D))), ((V)(13D)), ((V)((h_412 + 4D))), ((V)(3D))), ((V)("#84b6c9"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_410) - (w_411 / 2D)) - 5D))), ((V)((y_413 - 5D))), ((V)((w_411 + 10D))), ((V)((h_412 + 10D))), ((V)(8D))), CR_15), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_410) - (w_411 / 2D)))), ((V)(y_413)), ((V)(w_411)), ((V)(h_412)), ((V)(5D))), ((V)("url(#hsSky)"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_410) - 2D))), ((V)(y_413)), ((V)(4D)), ((V)(h_412)), ((V)(1D))), CR_15), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_410) - (w_411 / 2D)))), ((V)(((y_413 + (h_412 / 2D)) - 2D))), ((V)(w_411)), ((V)(4D)), ((V)(1D))), CR_15));
} else {
if (SEqS(k_405, "mirror")) {
InvokeC(o_408, "push", ref _ic[131], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_410, ((V)(36D)), ((V)(26D))), ((V)("url(#hsWood)"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_410, ((V)(36D)), ((V)(21D))), ((V)("url(#bMirror)"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_410) - 12D)).S(" 30L").N((ToNum(x_410) - 2D)).S(" 20M").N((ToNum(x_410) - 9D)).S(" 42L").V(Add(x_410, ((V)(9D)))).S(" 24").End())), ((V)("none")), WH_16, ((V)(4D)), ((V)(0.8))));
} else {
if (SEqS(k_405, "neon")) {
InvokeC(T_409, "push", ref _ic[132], NewObj(7).Put("x", x_410).Put("y", ((V)(54D))).Put("t", GetIdx(a_406, 2D)).Put("f", ((V)("#eafffb"))).Put("s", ((V)("#4fe0d0"))).Put("sz", ((V)(36D))).Put("glow", ((V)(1D))).V);
}
}
}
return default;
}, 5, "fixed", false);
fence_45 = Fn((V _self414, int _argc415, V o_421, V S_422, V _a419, V _a420, V[] _rest416) => {
V k_423 = default;
V c_424 = default;
V posts_425 = default;
V rail_426 = default;
V hedge_427 = default;
if (_self414.IsNullish) _self414 = GlobalV;
k_423 = GetC(S_422, "k", ref _ic[133]);
c_424 = GetC(S_422, "c", ref _ic[134]);
posts_425 = Fn((V _arrowThis435, int _argc428, V s_434, V _a431, V _a432, V _a433, V[] _rest429) => {
JsStrBuf d_436 = null;
double N_437 = 0;
d_436 = JsStrBuf.Local("");
N_437 = (SEqS(k_423, "slat") ? 30D : 15D);
{
double i_438 = 0;
i_438 = 0D;
while (true) {
if (!((i_438 < N_437))) break;
double t0_440 = 0;
double t1_441 = 0;
Tup p_442 = default;
Tup q_443 = default;
double H_444 = 0;
double tilt_445 = 0;
double hp_446 = 0;
double hq_447 = 0;
double tip_448 = 0;
if ((SEqS(k_423, "broken") && (((i_438 == 4D) || (i_438 == 9D)) || (i_438 == 12D)))) {
goto _cont439;
}
t0_440 = ((i_438 / N_437) + (SEqS(k_423, "slat") ? 0.004 : 0.012));
t1_441 = (((i_438 + 1D) / N_437) - (SEqS(k_423, "slat") ? 0.004 : 0.012));
p_442 = CallT(sideB_25, V.Undef, s_434, ((V)(t0_440)));
q_443 = CallT(sideB_25, V.Undef, s_434, ((V)(t1_441)));
H_444 = (SEqS(k_423, "gold") ? 54D : (SEqS(k_423, "slat") ? 50D : 40D));
tilt_445 = ((SEqS(k_423, "broken") && ((i_438 % 3D) == 1D)) ? 6D : 0D);
hp_446 = (H_444 * H449(ToNum(p_442.Get(1))));
hq_447 = ((H_444 * H449(ToNum(q_443.Get(1)))) - tilt_445);
tip_448 = (SEqS(k_423, "slat") ? 0D : (SEqS(k_423, "gold") ? 12D : 7D));
d_436.S("M").V(Call(f1_12, V.Undef, p_442.Get(0))).S(" ").V(Call(f1_12, V.Undef, p_442.Get(1))).S("L").V(Call(f1_12, V.Undef, q_443.Get(0))).S(" ").V(Call(f1_12, V.Undef, q_443.Get(1))).S("L").V(Call(f1_12, V.Undef, q_443.Get(0))).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(q_443.Get(1)) - hq_447))))).S("L").V(Call(f1_12, V.Undef, ((V)((ToNum(Add(p_442.Get(0), q_443.Get(0))) / 2D))))).S(" ").V(Call(f1_12, V.Undef, ((V)((((ToNum(Add(p_442.Get(1), q_443.Get(1))) / 2D) - ((hp_446 + hq_447) / 2D)) - tip_448))))).S("L").V(Call(f1_12, V.Undef, p_442.Get(0))).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(p_442.Get(1)) - hp_446))))).S("Z");
_cont439: ;
i_438++;
}
}
return ((V)(d_436.Str));
return default;
}, 1, "", true);
rail_426 = Fn((V _arrowThis459, int _argc451, V s_457, V f_458, V _a455, V _a456, V[] _rest452) => {
Tup p_460 = default;
Tup q_461 = default;
p_460 = CallT(sideB_25, V.Undef, s_457, ((V)(0D)));
q_461 = CallT(sideB_25, V.Undef, s_457, ((V)(1D)));
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, p_460.Get(0))).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(p_460.Get(1)) - ((40D * ToNum(f_458)) * H449(ToNum(p_460.Get(1))))))))).S("L").V(Call(f1_12, V.Undef, q_461.Get(0))).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(q_461.Get(1)) - ((40D * ToNum(f_458)) * H449(ToNum(q_461.Get(1))))))))).End()));
return default;
}, 2, "", true);
hedge_427 = Fn((V _arrowThis469, int _argc462, V s_468, V _a465, V _a466, V _a467, V[] _rest463) => {
JsStrBuf d_470 = null;
d_470 = JsStrBuf.Local("");
{
double i_471 = 0;
i_471 = 0D;
while (true) {
if (!((i_471 < 7D))) break;
Tup p_473 = default;
double r_474 = 0;
p_473 = CallT(sideB_25, V.Undef, s_468, ((V)(((i_471 + 0.5) / 7D))));
r_474 = (18D * H449(ToNum(p_473.Get(1))));
d_470.V(Call(circ_13, V.Undef, Add(p_473.Get(0), ((V)((SEqS(s_468, "L") ? ((-r_474) * 0.4) : (r_474 * 0.4))))), ((V)((ToNum(p_473.Get(1)) - (46D * H449(ToNum(p_473.Get(1))))))), ((V)(r_474))));
i_471++;
}
}
return ((V)(d_470.Str));
return default;
}, 1, "", true);
if (SEqS(k_423, "hedge")) {
InvokeC(Arr(((V)("L")), ((V)("R"))), "forEach", ref _ic[136], Fn((V _arrowThis482, int _argc475, V s_481, V _a478, V _a479, V _a480, V[] _rest476) => {
return InvokeC(o_421, "push", ref _ic[135], Call(pd_20, V.Undef, Call(hedge_427, V.Undef, s_481), ((V)("#7ab45c")), ((V)("#4f8a40")), ((V)(2.5))));
}, 1, "", true));
InvokeC(o_421, "push", ref _ic[137], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(95D)), ((V)(0D)), ((V)(662D)), ((V)(9D)), ((V)(0D))), ((V)("#c4651f"))), Call(pd_20, V.Undef, ((V)("M95 9H757")), ((V)("none")), ((V)("#9a4a14")), ((V)(2D))));
return default;
}
InvokeC(Arr(((V)("L")), ((V)("R"))), "forEach", ref _ic[143], Fn((V _arrowThis490, int _argc483, V s_489, V _a486, V _a487, V _a488, V[] _rest484) => {
InvokeC(o_421, "push", ref _ic[138], Call(pd_20, V.Undef, Call(hedge_427, V.Undef, s_489), ((V)((SEqS(k_423, "broken") ? "#93a86a" : "#7ab45c"))), ((V)((SEqS(k_423, "broken") ? "#6c7f48" : "#4f8a40"))), ((V)(2.5))));
if (!SEqS(k_423, "slat")) {
InvokeC(o_421, "push", ref _ic[139], Call(pd_20, V.Undef, Add(Call(rail_426, V.Undef, s_489, ((V)(0.35))), Call(rail_426, V.Undef, s_489, ((V)(0.7)))), ((V)("none")), Call(shade_11, V.Undef, c_424, ((V)(0.78))), ((V)(4D))));
}
InvokeC(o_421, "push", ref _ic[140], Call(pd_20, V.Undef, Call(posts_425, V.Undef, s_489), c_424, Call(shade_11, V.Undef, c_424, ((V)(0.75))), ((V)(1.2))));
if (SEqS(k_423, "cane")) {
JsStrBuf d_491 = null;
d_491 = JsStrBuf.Local("");
{
double i_492 = 0;
i_492 = 0D;
while (true) {
if (!((i_492 < 15D))) break;
Tup p_494 = default;
p_494 = CallT(sideB_25, V.Undef, s_489, ((V)(((i_492 + 0.5) / 15D))));
{
double j_495 = 0;
j_495 = 1D;
while (true) {
if (!((j_495 < 4D))) break;
d_491.S("M").V(Call(f1_12, V.Undef, ((V)((ToNum(p_494.Get(0)) - 4D))))).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(p_494.Get(1)) - ((j_495 * 11D) * H449(ToNum(p_494.Get(1))))))))).S("l8 -4");
j_495++;
}
}
i_492++;
}
}
InvokeC(o_421, "push", ref _ic[141], Call(pd_20, V.Undef, ((V)(d_491.Str)), ((V)("none")), ((V)("#e2554a")), ((V)(3D))));
}
if (SEqS(k_423, "gold")) {
JsStrBuf d_497 = null;
d_497 = JsStrBuf.Local("");
{
double i_498 = 0;
i_498 = 0D;
while (true) {
if (!((i_498 < 15D))) break;
Tup p_500 = default;
p_500 = CallT(sideB_25, V.Undef, s_489, ((V)(((i_498 + 0.5) / 15D))));
d_497.V(Call(circ_13, V.Undef, p_500.Get(0), ((V)((ToNum(p_500.Get(1)) - (62D * H449(ToNum(p_500.Get(1))))))), ((V)((3.4 * H449(ToNum(p_500.Get(1))))))));
i_498++;
}
}
InvokeC(o_421, "push", ref _ic[142], Call(pd_20, V.Undef, ((V)(d_497.Str)), ((V)("url(#hsGold)"))));
}
return default;
}, 1, "", true));
if (SEqS(k_423, "broken")) {
InvokeC(o_421, "push", ref _ic[144], Call(pd_20, V.Undef, ((V)("M40 230l20 -6l4 4l-20 7z")), Call(shade_11, V.Undef, c_424, ((V)(0.85))), Call(shade_11, V.Undef, c_424, ((V)(0.6))), ((V)(1D))), Call(pd_20, V.Undef, ((V)("M800 220l-22 -4l-2 5l22 5z")), Call(shade_11, V.Undef, c_424, ((V)(0.85))), Call(shade_11, V.Undef, c_424, ((V)(0.6))), ((V)(1D))));
}
InvokeC(o_421, "push", ref _ic[145], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(95D)), ((V)(0D)), ((V)(662D)), ((V)(9D)), ((V)(0D))), ((V)("#c4651f"))), Call(pd_20, V.Undef, ((V)("M95 9H757")), ((V)("none")), ((V)("#9a4a14")), ((V)(2D))));
return default;
}, 2, "fence", false);
ylights_47 = Fn((V _self501, int _argc502, V o_508, V S_509, V _a506, V _a507, V[] _rest503) => {
V C_510 = default;
V W_511 = default;
if (_self501.IsNullish) _self501 = GlobalV;
if (SEqS(GetC(S_509, "k", ref _ic[146]), "none")) {
return default;
}
C_510 = Arr(((V)("#ff9d4a")), ((V)("#ffd66b")), ((V)("#a6f06a")), ((V)("#6ac8ff")), ((V)("#8f7bff")), ((V)("#4fe0d0")));
W_511 = ((V)("#5a4a40"));
if (SEqS(GetC(S_509, "k", ref _ic[147]), "fairy")) {
InvokeC(Arr(Arr(((V)(105D)), ((V)(8D)), ((V)(30D)), ((V)(747D)), ((V)(8D))), Arr(((V)(105D)), ((V)(20D)), ((V)(46D)), ((V)(747D)), ((V)(20D))), Arr(((V)(0D)), ((V)(60D)), ((V)(90D)), ((V)(100D)), ((V)(30D))), Arr(((V)(852D)), ((V)(60D)), ((V)(90D)), ((V)(752D)), ((V)(30D)))), "forEach", ref _ic[150], Fn((V _arrowThis530, int _argc512, V _a514, V r_518, V _a516, V _a517, V[] _rest513) => {
double xm_531 = 0;
double N_532 = 0;
V x0_521 = default;
V y0_523 = default;
V ym_525 = default;
V x1_527 = default;
V y1_529 = default;
{ V _t519 = ListOf(_a514);
{ V _t520 = GetIdx(_t519, 0D);
x0_521 = _t520; }
{ V _t522 = GetIdx(_t519, 1D);
y0_523 = _t522; }
{ V _t524 = GetIdx(_t519, 2D);
ym_525 = _t524; }
{ V _t526 = GetIdx(_t519, 3D);
x1_527 = _t526; }
{ V _t528 = GetIdx(_t519, 4D);
y1_529 = _t528; }
}
xm_531 = (ToNum(Add(x0_521, x1_527)) / 2D);
InvokeC(o_508, "push", ref _ic[148], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x0_521).S(" ").V(y0_523).S("Q").N(xm_531).S(" ").V(ym_525).S(" ").V(x1_527).S(" ").V(y1_529).End())), ((V)("none")), ((V)("#6a5a4a")), ((V)(0.8)), ((V)(0.7))));
N_532 = (LtN(r_518, 2D) ? 34D : 8D);
{
double n_533 = 0;
n_533 = 0D;
while (true) {
if (!((n_533 < N_532))) break;
double t_535 = 0;
double bx_536 = 0;
double by_537 = 0;
t_535 = ((n_533 + 0.5) / N_532);
bx_536 = H538(t_535, ToNum(x0_521), xm_531, ToNum(x1_527));
by_537 = (H538(t_535, ToNum(y0_523), ToNum(ym_525), ToNum(y1_529)) + 1.5);
InvokeC(o_508, "push", ref _ic[149], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(bx_536)), ((V)(by_537)), ((V)(5D))), ((V)("#fff4c8")), ((V)(0D)), ((V)(0D)), ((V)(0.22))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(bx_536)), ((V)(by_537)), ((V)(1.7))), ((V)("#fffbe6"))));
n_533++;
}
}
return default;
}, 2, "", true));
return default;
}
if (SEqS(GetC(S_509, "k", ref _ic[151]), "festoon")) {
InvokeC(Arr(Arr(((V)(105D)), ((V)(6D)), ((V)(50D)), ((V)(520D)), ((V)(10D))), Arr(((V)(332D)), ((V)(10D)), ((V)(54D)), ((V)(747D)), ((V)(6D)))), "forEach", ref _ic[153], Fn((V _arrowThis560, int _argc543, V _a545, V _a546, V _a547, V _a548, V[] _rest544) => {
double xm_561 = 0;
V x0_551 = default;
V y0_553 = default;
V ym_555 = default;
V x1_557 = default;
V y1_559 = default;
{ V _t549 = ListOf(_a545);
{ V _t550 = GetIdx(_t549, 0D);
x0_551 = _t550; }
{ V _t552 = GetIdx(_t549, 1D);
y0_553 = _t552; }
{ V _t554 = GetIdx(_t549, 2D);
ym_555 = _t554; }
{ V _t556 = GetIdx(_t549, 3D);
x1_557 = _t556; }
{ V _t558 = GetIdx(_t549, 4D);
y1_559 = _t558; }
}
xm_561 = (ToNum(Add(x0_551, x1_557)) / 2D);
InvokeC(o_508, "push", ref _ic[152], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x0_551).S(" ").V(y0_553).S("Q").N(xm_561).S(" ").V(ym_555).S(" ").V(x1_557).S(" ").V(y1_559).End())), ((V)("none")), ((V)("#2c2d31")), ((V)(1.4))));
{
double n_562 = 0;
n_562 = 0D;
while (true) {
if (!((n_562 < 10D))) break;
double t_564 = 0;
double bx_565 = 0;
double by_566 = 0;
t_564 = ((n_562 + 0.5) / 10D);
bx_565 = H538(t_564, ToNum(x0_551), xm_561, ToNum(x1_557));
by_566 = H538(t_564, ToNum(y0_553), ToNum(ym_555), ToNum(y1_559));
Invoke(o_508, "push", Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, ((V)(bx_565)))).S(" ").V(Call(f1_12, V.Undef, ((V)(by_566)))).S("v4").End())), ((V)("none")), ((V)("#2c2d31")), ((V)(1.4))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((bx_565 - 2.4))), ((V)((by_566 + 3D))), ((V)(4.8)), ((V)(4D)), ((V)(1D))), ((V)("#2c2d31"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(bx_565)), ((V)((by_566 + 12D))), ((V)(12D))), ((V)("#ffe9a0")), ((V)(0D)), ((V)(0D)), ((V)(0.2))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(bx_565)), ((V)((by_566 + 12D))), ((V)(4.2)), ((V)(5.6))), ((V)("#fff1b8")), ((V)("#e2b14a")), ((V)(0.8))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)((bx_565 - 1.4))), ((V)((by_566 + 10D))), ((V)(1.2)), ((V)(2D))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.85))));
n_562++;
}
}
return default;
}, 1, "", true));
return default;
}
if (SEqS(GetC(S_509, "k", ref _ic[154]), "lantern")) {
InvokeC(o_508, "push", ref _ic[155], Call(pd_20, V.Undef, ((V)("M105 10Q426 40 747 10")), ((V)("none")), W_511, ((V)(1.2))));
{
double n_567 = 0;
n_567 = 0D;
while (true) {
if (!((n_567 < 9D))) break;
double t_569 = 0;
double bx_570 = 0;
double by_571 = 0;
V c_572 = default;
double h_573 = 0;
t_569 = ((n_567 + 0.5) / 9D);
bx_570 = H538(t_569, 105D, 426D, 747D);
by_571 = H538(t_569, 10D, 40D, 10D);
c_572 = GetIdx(C_510, (n_567 % 6D));
h_573 = (13D + ((n_567 % 3D) * 3D));
Invoke(o_508, "push", Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, ((V)(bx_570)))).S(" ").V(Call(f1_12, V.Undef, ((V)(by_571)))).S("v5").End())), ((V)("none")), W_511, ((V)(1D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(bx_570)), ((V)(((by_571 + 6D) + h_573))), ((V)((h_573 + 8D)))), c_572, ((V)(0D)), ((V)(0D)), ((V)(0.18))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(bx_570)), ((V)(((by_571 + 6D) + h_573))), ((V)((h_573 * 0.9))), ((V)(h_573))), c_572, Call(shade_11, V.Undef, c_572, ((V)(0.7))), ((V)(1D))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, ((V)((bx_570 - (h_573 * 0.9)))))).S(" ").V(Call(f1_12, V.Undef, ((V)(((by_571 + 6D) + h_573))))).S("H").V(Call(f1_12, V.Undef, ((V)((bx_570 + (h_573 * 0.9)))))).S("M").V(Call(f1_12, V.Undef, ((V)((bx_570 - (h_573 * 0.8)))))).S(" ").V(Call(f1_12, V.Undef, ((V)(((by_571 + 6D) + (h_573 * 0.55)))))).S("H").V(Call(f1_12, V.Undef, ((V)((bx_570 + (h_573 * 0.8)))))).S("M").V(Call(f1_12, V.Undef, ((V)((bx_570 - (h_573 * 0.8)))))).S(" ").V(Call(f1_12, V.Undef, ((V)(((by_571 + 6D) + (h_573 * 1.45)))))).S("H").V(Call(f1_12, V.Undef, ((V)((bx_570 + (h_573 * 0.8)))))).End())), ((V)("none")), Call(shade_11, V.Undef, c_572, ((V)(0.75))), ((V)(0.8))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((bx_570 - 4D))), ((V)((by_571 + 4D))), ((V)(8D)), ((V)(3D)), ((V)(1D))), ((V)("#2c2d31"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((bx_570 - 4D))), ((V)(((by_571 + 5D) + (h_573 * 2D)))), ((V)(8D)), ((V)(3D)), ((V)(1D))), ((V)("#2c2d31"))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)((bx_570 - (h_573 * 0.35)))), ((V)(((by_571 + 6D) + (h_573 * 0.6)))), ((V)((h_573 * 0.22))), ((V)((h_573 * 0.3)))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.45))));
n_567++;
}
}
return default;
}
if (SEqS(GetC(S_509, "k", ref _ic[156]), "torch")) {
InvokeC(Arr(Arr(((V)(30D)), ((V)(150D))), Arr(((V)(70D)), ((V)(92D))), Arr(((V)(782D)), ((V)(92D))), Arr(((V)(822D)), ((V)(150D))), Arr(((V)(140D)), ((V)(30D))), Arr(((V)(712D)), ((V)(30D)))), "forEach", ref _ic[157], Fn((V _arrowThis585, int _argc574, V _a576, V _a577, V _a578, V _a579, V[] _rest575) => {
V x_582 = default;
V y_584 = default;
{ V _t580 = ListOf(_a576);
{ V _t581 = GetIdx(_t580, 0D);
x_582 = _t581; }
{ V _t583 = GetIdx(_t580, 1D);
y_584 = _t583; }
}
Invoke(o_508, "push", Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_582) - 2D))), ((V)((ToNum(y_584) - 10D))), ((V)(4D)), ((V)(74D)), ((V)(2D))), ((V)("#8a6a3e")), ((V)("#5a4020")), ((V)(0.8))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_582) - 2D)).S(" ").V(Add(y_584, ((V)(6D)))).S("h4M").N((ToNum(x_582) - 2D)).S(" ").V(Add(y_584, ((V)(24D)))).S("h4").End())), ((V)("none")), ((V)("#5a4020")), ((V)(1D))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_582) - 7D)).S(" ").N((ToNum(y_584) - 22D)).S("L").V(Add(x_582, ((V)(7D)))).S(" ").N((ToNum(y_584) - 22D)).S("L").V(Add(x_582, ((V)(4D)))).S(" ").N((ToNum(y_584) - 8D)).S("L").N((ToNum(x_582) - 4D)).S(" ").N((ToNum(y_584) - 8D)).S("Z").End())), GOLD_17, ((V)("#8a5d00")), ((V)(1D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_582, ((V)((ToNum(y_584) - 34D))), ((V)(22D))), ((V)("#ffb340")), ((V)(0D)), ((V)(0D)), ((V)(0.18))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_582).S(" ").N((ToNum(y_584) - 46D)).S("C").V(Add(x_582, ((V)(9D)))).S(" ").N((ToNum(y_584) - 34D)).S(" ").V(Add(x_582, ((V)(7D)))).S(" ").N((ToNum(y_584) - 24D)).S(" ").V(x_582).S(" ").N((ToNum(y_584) - 22D)).S("C").N((ToNum(x_582) - 7D)).S(" ").N((ToNum(y_584) - 24D)).S(" ").N((ToNum(x_582) - 9D)).S(" ").N((ToNum(y_584) - 34D)).S(" ").V(x_582).S(" ").N((ToNum(y_584) - 46D)).S("Z").End())), ((V)("#ff9d2a"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_582).S(" ").N((ToNum(y_584) - 38D)).S("C").V(Add(x_582, ((V)(4D)))).S(" ").N((ToNum(y_584) - 31D)).S(" ").V(Add(x_582, ((V)(3D)))).S(" ").N((ToNum(y_584) - 25D)).S(" ").V(x_582).S(" ").N((ToNum(y_584) - 24D)).S("C").N((ToNum(x_582) - 3D)).S(" ").N((ToNum(y_584) - 25D)).S(" ").N((ToNum(x_582) - 4D)).S(" ").N((ToNum(y_584) - 31D)).S(" ").V(x_582).S(" ").N((ToNum(y_584) - 38D)).S("Z").End())), ((V)("#ffe9a0"))));
return default;
}, 1, "", true));
return default;
}
InvokeC(o_508, "push", ref _ic[158], Call(pd_20, V.Undef, ((V)("M105 14Q426 44 747 14")), ((V)("none")), ((V)("#5a4a40")), ((V)(1.6))), Call(pd_20, V.Undef, ((V)("M0 70Q50 96 100 40")), ((V)("none")), ((V)("#5a4a40")), ((V)(1.6))), Call(pd_20, V.Undef, ((V)("M852 70Q802 96 752 40")), ((V)("none")), ((V)("#5a4a40")), ((V)(1.6))));
{
double n_586 = 0;
n_586 = 0D;
while (true) {
if (!((n_586 < 18D))) break;
double t_588 = 0;
double bx_589 = 0;
double by_590 = 0;
t_588 = ((n_586 + 0.5) / 18D);
bx_589 = (((((1D - t_588) * (1D - t_588)) * 105D) + (((2D * (1D - t_588)) * t_588) * 426D)) + ((t_588 * t_588) * 747D));
by_590 = ((((((1D - t_588) * (1D - t_588)) * 14D) + (((2D * (1D - t_588)) * t_588) * 44D)) + ((t_588 * t_588) * 14D)) + 6D);
InvokeC(o_508, "push", ref _ic[159], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(bx_589)), ((V)(by_590)), ((V)(9D))), GetIdx(C_510, (n_586 % 6D)), ((V)(0D)), ((V)(0D)), ((V)(0.25))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(bx_589)), ((V)(by_590)), ((V)(3.6)), ((V)(5D))), GetIdx(C_510, (n_586 % 6D)), Call(shade_11, V.Undef, GetIdx(C_510, (n_586 % 6D)), ((V)(0.75))), ((V)(0.8))));
n_586++;
}
}
return default;
}, 2, "ylights", false);
outl_51 = Fn((V _self591, int _argc592, V sh_598, V ua_599, V ub_600, V vb_601, V[] _rest593) => {
V P_603 = default;
double m_604 = 0;
double hw_605 = 0;
V vt_602 = default;
if (_self591.IsNullish) _self591 = GlobalV;
vt_602 = (_argc592 > 4 ? _rest593[0] : V.Undef);
P_603 = Arr(Arr(ua_599, vb_601), Arr(ub_600, vb_601));
m_604 = (ToNum(Add(ua_599, ub_600)) / 2D);
hw_605 = ((ToNum(ub_600) - ToNum(ua_599)) / 2D);
if (SEqS(sh_598, "arch")) {
V vs_606 = default;
vs_606 = Add(vb_601, ((V)(((ToNum(vt_602) - ToNum(vb_601)) * 0.64))));
InvokeC(P_603, "push", ref _ic[160], Arr(ub_600, vs_606));
{
double i_607 = 0;
i_607 = 1D;
while (true) {
if (!((i_607 < 14D))) break;
double an_609 = 0;
an_609 = ((i_607 / 14D) * System.Math.PI);
InvokeC(P_603, "push", ref _ic[161], Arr(((V)((m_604 + (hw_605 * FdLibm.Cos(an_609))))), Add(vs_606, ((V)(((ToNum(vt_602) - ToNum(vs_606)) * FdLibm.Sin(an_609)))))));
i_607++;
}
}
InvokeC(P_603, "push", ref _ic[162], Arr(ua_599, vs_606));
} else {
if (SEqS(sh_598, "round")) {
double ru_610 = 0;
double rv_611 = 0;
ru_610 = (hw_605 * 0.42);
rv_611 = ((ToNum(vt_602) - ToNum(vb_601)) * 0.16);
{
double i_612 = 0;
i_612 = 0D;
while (true) {
if (!((i_612 <= 5D))) break;
double an_614 = 0;
an_614 = (((i_612 / 5D) * System.Math.PI) / 2D);
InvokeC(P_603, "push", ref _ic[163], Arr(((V)(((ToNum(ub_600) - ru_610) + (ru_610 * FdLibm.Cos(an_614))))), ((V)(((ToNum(vt_602) - rv_611) + (rv_611 * FdLibm.Sin(an_614)))))));
i_612++;
}
}
{
double i_615 = 0;
i_615 = 0D;
while (true) {
if (!((i_615 <= 5D))) break;
double an_617 = 0;
an_617 = ((System.Math.PI / 2D) + (((i_615 / 5D) * System.Math.PI) / 2D));
InvokeC(P_603, "push", ref _ic[164], Arr(Add(Add(ua_599, ((V)(ru_610))), ((V)((ru_610 * FdLibm.Cos(an_617))))), ((V)(((ToNum(vt_602) - rv_611) + (rv_611 * FdLibm.Sin(an_617)))))));
i_615++;
}
}
} else {
InvokeC(P_603, "push", ref _ic[165], Arr(ub_600, vt_602), Arr(ua_599, vt_602));
}
}
return P_603;
return default;
}, 5, "outl", false);
door_54 = Fn((V _self618, int _argc619, V dd_625, V P_626, V o_627, V T_628, V[] _rest620) => {
V dark_633 = default;
V k_634 = default;
V side_635 = default;
V x_636 = default;
V isUp_637 = default;
V isDn_638 = default;
double @base_639 = 0;
double vh_640 = 0;
double t0_641 = 0;
double t1_642 = 0;
V M_643 = default;
V pth_644 = default;
V ln_645 = default;
V special_646 = default;
V sh_647 = default;
double du_648 = 0;
double vt_649 = 0;
double fT_650 = 0;
V frame_651 = default;
V inner_652 = default;
double sc_653 = 0;
V st_654 = default;
double tm_655 = 0;
double y_656 = 0;
V ex_657 = default;
V R_629 = default;
V sp_630 = default;
V lockLv_631 = default;
V noLab_632 = default;
if (_self618.IsNullish) _self618 = GlobalV;
R_629 = (_argc619 > 4 ? _rest620[0] : V.Undef);
sp_630 = (_argc619 > 5 ? _rest620[1] : V.Undef);
lockLv_631 = (_argc619 > 6 ? _rest620[2] : V.Undef);
noLab_632 = (_argc619 > 7 ? _rest620[3] : V.Undef);
dark_633 = GetC(R_629, "dark", ref _ic[166]);
k_634 = (GetC(sp_630, "k", ref _ic[167]) is var _t658 && Truthy(_t658) ? _t658 : ((V)("arch")));
side_635 = (!SEqS(GetC(dd_625, "s", ref _ic[168]), "B") ? V.True : V.False);
x_636 = GetC(dd_625, "x", ref _ic[169]);
isUp_637 = ((!(Truthy(side_635)) && SEqS(GetC(dd_625, "k", ref _ic[170]), "up")) ? V.True : V.False);
isDn_638 = ((!(Truthy(side_635)) && SEqS(GetC(dd_625, "k", ref _ic[171]), "down")) ? V.True : V.False);
@base_639 = 100D;
vh_640 = 74D;
t0_641 = 0.4;
t1_642 = 0.68;
M_643 = (Truthy(side_635) ? FnTup((V _arrowThis667, int _argc659, V u_665, V v_666, V _a663, V _a664, V[] _rest660) => {
Tup p_668 = default;
p_668 = CallT(sideB_25, V.Undef, GetC(dd_625, "s", ref _ic[172]), ((V)((t0_641 + ((t1_642 - t0_641) * ToNum(u_665))))));
return new Tup(p_668.Get(0), ((V)((ToNum(p_668.Get(1)) - ((72D * H449(ToNum(p_668.Get(1)))) * ToNum(v_666))))));
return default;
}, 2, "", true) : FnTup((V _arrowThis677, int _argc669, V u_675, V v_676, V _a673, V _a674, V[] _rest670) => {
return new Tup(((V)(((ToNum(x_636) - 31D) + (62D * ToNum(u_675))))), ((V)((@base_639 - (vh_640 * ToNum(v_676))))));
}, 2, "", true));
pth_644 = Fn((V _arrowThis685, int _argc678, V pts_684, V _a681, V _a682, V _a683, V[] _rest679) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_684, "map", ref _ic[173], Fn((V _arrowThis693, int _argc686, V q_692, V _a689, V _a690, V _a691, V[] _rest687) => {
Tup p_694 = default;
p_694 = CallT(M_643, V.Undef, GetIdx(q_692, 0D), GetIdx(q_692, 1D));
return ((V)(JsStrBuf.Begin().V(Call(f1_12, V.Undef, p_694.Get(0))).S(" ").V(Call(f1_12, V.Undef, p_694.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[174], ((V)("L")))).S("Z").End()));
}, 1, "", true);
ln_645 = Fn((V _arrowThis703, int _argc695, V a_701, V b_702, V _a699, V _a700, V[] _rest696) => {
Tup p_704 = default;
Tup q_705 = default;
p_704 = CallT(M_643, V.Undef, GetIdx(a_701, 0D), GetIdx(a_701, 1D));
q_705 = CallT(M_643, V.Undef, GetIdx(b_702, 0D), GetIdx(b_702, 1D));
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, p_704.Get(0))).S(" ").V(Call(f1_12, V.Undef, p_704.Get(1))).S("L").V(Call(f1_12, V.Undef, q_705.Get(0))).S(" ").V(Call(f1_12, V.Undef, q_705.Get(1))).End()));
return default;
}, 2, "", true);
special_646 = ((!(Truthy(side_635)) && ((SEqS(GetC(dd_625, "k", ref _ic[175]), "up") || SEqS(GetC(dd_625, "k", ref _ic[176]), "down")) || SEqS(GetC(dd_625, "k", ref _ic[177]), "glass"))) ? V.True : V.False);
sh_647 = (Truthy(special_646) ? ((V)("arch")) : (GetK(SHAPE_50, k_634) is var _t706 && Truthy(_t706) ? _t706 : ((V)("arch"))));
du_648 = (Truthy(side_635) ? (0.03 / 0.28) : (5D / 62D));
vt_649 = (Truthy(side_635) ? 1D : 1D);
fT_650 = (Truthy(side_635) ? 1.08 : (80D / 74D));
frame_651 = Call(pth_644, V.Undef, Call(outl_51, V.Undef, sh_647, ((V)((-du_648))), ((V)((1D + du_648))), ((V)(0D)), ((V)(fT_650))));
inner_652 = Call(pth_644, V.Undef, Call(outl_51, V.Undef, sh_647, ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(vt_649))));
sc_653 = (Truthy(side_635) ? H449(ToNum(CallT(M_643, V.Undef, ((V)(0.5)), ((V)(0D))).Get(1))) : 1D);
st_654 = V.Null;
if (Truthy(isDn_638)) {
st_654 = Call(downStairs_67, V.Undef, o_627, x_636, lockLv_631, dark_633);
} else {
if (Truthy(dark_633)) {
InvokeC(o_627, "push", ref _ic[178], Call(pd_20, V.Undef, frame_651, ((V)("#4fe0d0")), ((V)("#4fe0d0")), ((V)(6D)), ((V)(0.35))));
}
InvokeC(o_627, "push", ref _ic[181], Call(pd_20, V.Undef, frame_651, (SEqS(k_634, "palace") ? GOLD_17 : GetC(P_626, "trim", ref _ic[179])), Call(shade_11, V.Undef, (Truthy(dark_633) ? ((V)("#4fe0d0")) : GetC(P_626, "trim", ref _ic[180])), ((V)(0.8))), ((V)(1.5))));
}
if (Truthy(special_646)) {
if (Truthy(isUp_637)) {
InvokeC(o_627, "push", ref _ic[182], Call(pd_20, V.Undef, inner_652, ((V)("#3a2414"))));
{
double i_707 = 0;
i_707 = 0D;
while (true) {
if (!((i_707 < 5D))) break;
InvokeC(o_627, "push", ref _ic[183], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_636) - 27D) + (i_707 * 3D)))), ((V)((@base_639 - ((i_707 + 1D) * 8.5)))), ((V)((54D - (i_707 * 6D)))), ((V)(8.5)), ((V)(1D))), Call(shade_11, V.Undef, ((V)((NumTruthy((i_707 % 2D)) ? "#a86b36" : "#c98d58"))), ((V)((1D - (i_707 * 0.1)))))));
i_707++;
}
}
} else {
if (Truthy(isDn_638)) {

} else {
if (SEqS(GetC(dd_625, "k", ref _ic[184]), "glass")) {
InvokeC(o_627, "push", ref _ic[186], Call(pd_20, V.Undef, inner_652, ((V)("url(#hsSky)"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_636) - 31D)).S(" 84Q").N((ToNum(x_636) - 10D)).S(" 72 ").V(Add(x_636, ((V)(8D)))).S(" 80T").V(Add(x_636, ((V)(31D)))).S(" 78V100H").N((ToNum(x_636) - 31D)).S("Z").End())), ((V)("#a8d08a"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_636).S(" 26V100M").N((ToNum(x_636) - 31D)).S(" 62H").V(Add(x_636, ((V)(31D)))).End())), ((V)("none")), GetC(P_626, "trim", ref _ic[185]), ((V)(4D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_636, ((V)(24D))), ((V)(66D)), ((V)(3.5))), ((V)("url(#hsGold)"))));
}
}
}
} else {
V D_709 = default;
V DL_710 = default;
D_709 = GetC(P_626, "door", ref _ic[187]);
DL_710 = GetC(P_626, "doorL", ref _ic[188]);
InvokeC(o_627, "push", ref _ic[189], Call(pd_20, V.Undef, inner_652, D_709));
if ((SEqS(k_634, "plank") || SEqS(k_634, "scuff"))) {
InvokeC(o_627, "push", ref _ic[190], Call(pd_20, V.Undef, Add(Add(Call(ln_645, V.Undef, Arr(((V)(0.25)), ((V)(0D))), Arr(((V)(0.25)), ((V)(1D)))), Call(ln_645, V.Undef, Arr(((V)(0.5)), ((V)(0D))), Arr(((V)(0.5)), ((V)(1D))))), Call(ln_645, V.Undef, Arr(((V)(0.75)), ((V)(0D))), Arr(((V)(0.75)), ((V)(1D))))), ((V)("none")), Call(shade_11, V.Undef, D_709, ((V)(0.78))), ((V)(1.4))), Call(pd_20, V.Undef, Call(pth_644, V.Undef, Call(box2_53, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0.27)), ((V)(0.35)))), Call(shade_11, V.Undef, D_709, ((V)(0.85)))), Call(pd_20, V.Undef, Call(pth_644, V.Undef, Call(box2_53, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0.68)), ((V)(0.76)))), Call(shade_11, V.Undef, D_709, ((V)(0.85)))), Call(pd_20, V.Undef, Call(ln_645, V.Undef, Arr(((V)(0D)), ((V)(0.31))), Arr(((V)(1D)), ((V)(0.72)))), ((V)("none")), Call(shade_11, V.Undef, D_709, ((V)(0.82))), ((V)(3D))));
if (SEqS(k_634, "scuff")) {
InvokeC(o_627, "push", ref _ic[191], Call(pd_20, V.Undef, Add(Call(ln_645, V.Undef, Arr(((V)(0.15)), ((V)(0.5))), Arr(((V)(0.32)), ((V)(0.46)))), Call(ln_645, V.Undef, Arr(((V)(0.6)), ((V)(0.15))), Arr(((V)(0.8)), ((V)(0.19))))), ((V)("none")), Call(shade_11, V.Undef, D_709, ((V)(0.62))), ((V)(1.4))));
}
} else {
if (SEqS(k_634, "jet")) {
InvokeC(o_627, "push", ref _ic[192], Call(pd_20, V.Undef, Call(pth_644, V.Undef, Call(ell2_52, V.Undef, ((V)(0.5)), ((V)(0.66)), ((V)(0.24)), ((V)(0.16)))), ((V)("url(#hsSky)")), ((V)("#d5dde2")), ((V)((3D * sc_653)))), Call(pd_20, V.Undef, Call(pth_644, V.Undef, Call(box2_53, V.Undef, ((V)(0.14)), ((V)(0.86)), ((V)(0.3)), ((V)(0.34)))), DL_710), Call(pd_20, V.Undef, Call(pth_644, V.Undef, Call(box2_53, V.Undef, ((V)(0.14)), ((V)(0.86)), ((V)(0.2)), ((V)(0.24)))), DL_710));
} else {
if (SEqS(k_634, "flush")) {
InvokeC(o_627, "push", ref _ic[193], Call(pd_20, V.Undef, Call(ln_645, V.Undef, Arr(((V)(0.12)), ((V)(0.02))), Arr(((V)(0.12)), ((V)(0.98)))), ((V)("none")), Call(shade_11, V.Undef, D_709, ((V)(0.9))), ((V)(1D))), Call(pd_20, V.Undef, Call(pth_644, V.Undef, Call(box2_53, V.Undef, ((V)(0.8)), ((V)(0.86)), ((V)(0.38)), ((V)(0.64)))), ((V)("#2c2d31"))));
} else {
if (SEqS(k_634, "ginger")) {
JsStrBuf z_711 = null;
InvokeC(o_627, "push", ref _ic[194], Call(pd_20, V.Undef, Call(pth_644, V.Undef, Call(outl_51, V.Undef, ((V)("arch")), ((V)(0.08)), ((V)(0.92)), ((V)(0.06)), ((V)(0.92)))), ((V)("none")), CR_15, ((V)((2.4 * sc_653)))));
InvokeC(Arr(Arr(((V)(0.3)), ((V)(0.6)), ((V)("#e2554a"))), Arr(((V)(0.7)), ((V)(0.6)), ((V)("#a6f06a"))), Arr(((V)(0.5)), ((V)(0.36)), ((V)("#6ac8ff")))), "forEach", ref _ic[196], Fn((V _arrowThis725, int _argc712, V _a714, V _a715, V _a716, V _a717, V[] _rest713) => {
V u_720 = default;
V v_722 = default;
V c_724 = default;
{ V _t718 = ListOf(_a714);
{ V _t719 = GetIdx(_t718, 0D);
u_720 = _t719; }
{ V _t721 = GetIdx(_t718, 1D);
v_722 = _t721; }
{ V _t723 = GetIdx(_t718, 2D);
c_724 = _t723; }
}
return InvokeC(o_627, "push", ref _ic[195], Call(pd_20, V.Undef, Call(pth_644, V.Undef, Call(ell2_52, V.Undef, u_720, v_722, ((V)(0.08)), ((V)(0.06)), ((V)(12D)))), c_724), Call(pd_20, V.Undef, Call(pth_644, V.Undef, Call(ell2_52, V.Undef, ((V)((ToNum(u_720) - 0.025))), Add(v_722, ((V)(0.02))), ((V)(0.025)), ((V)(0.02)), ((V)(8D)))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.7))));
}, 1, "", true));
z_711 = JsStrBuf.Local("");
{
double i_726 = 0;
i_726 = 0D;
while (true) {
if (!((i_726 <= 8D))) break;
Tup p_728 = default;
p_728 = CallT(M_643, V.Undef, ((V)((0.12 + (i_726 * 0.095)))), ((V)((0.16 + ((i_726 % 2D) * 0.05)))));
z_711.S((NumTruthy(i_726) ? "L" : "M")).V(Call(f1_12, V.Undef, p_728.Get(0))).S(" ").V(Call(f1_12, V.Undef, p_728.Get(1)));
i_726++;
}
}
InvokeC(o_627, "push", ref _ic[197], Call(pd_20, V.Undef, ((V)(z_711.Str)), ((V)("none")), CR_15, ((V)((2.4 * sc_653)))));
} else {
double pc_729 = 0;
pc_729 = (SEqS(k_634, "palace") ? 1D : 0.75);
InvokeC(o_627, "push", ref _ic[198], Call(pd_20, V.Undef, Call(pth_644, V.Undef, Call(box2_53, V.Undef, ((V)(0.15)), ((V)(0.85)), ((V)(0.08)), ((V)(0.42)))), DL_710, ((V)(0D)), ((V)(0D)), ((V)(pc_729))), Call(pd_20, V.Undef, Call(pth_644, V.Undef, Call(outl_51, V.Undef, ((V)("arch")), ((V)(0.15)), ((V)(0.85)), ((V)(0.5)), ((V)(0.9)))), DL_710, ((V)(0D)), ((V)(0D)), ((V)(pc_729))));
if (SEqS(k_634, "palace")) {
InvokeC(o_627, "push", ref _ic[199], Call(pd_20, V.Undef, Call(pth_644, V.Undef, Call(box2_53, V.Undef, ((V)(0.22)), ((V)(0.78)), ((V)(0.13)), ((V)(0.37)))), D_709), Call(pd_20, V.Undef, Call(pth_644, V.Undef, Call(outl_51, V.Undef, ((V)("arch")), ((V)(0.22)), ((V)(0.78)), ((V)(0.55)), ((V)(0.84)))), D_709), Call(pd_20, V.Undef, Call(pth_644, V.Undef, Call(box2_53, V.Undef, ((V)(0.15)), ((V)(0.85)), ((V)(0.08)), ((V)(0.42)))), ((V)("none")), GOLD_17, ((V)((1.4 * sc_653)))));
}
}
}
}
}
if (!SEqS(k_634, "flush")) {
Tup kp_730 = default;
kp_730 = CallT(M_643, V.Undef, ((V)(0.86)), ((V)(0.46)));
InvokeC(o_627, "push", ref _ic[200], Call(pd_20, V.Undef, Call(circ_13, V.Undef, kp_730.Get(0), kp_730.Get(1), ((V)((4D * sc_653)))), ((V)("url(#hsGold)"))));
}
}
if (Truthy((lockLv_631 is var _t731 && !Truthy(_t731) ? _t731 : (!(Truthy(isDn_638)) ? V.True : V.False)))) {
Tup m_732 = default;
InvokeC(Arr(Arr(((V)(0.18)), ((V)(0.3))), Arr(((V)(0.52)), ((V)(0.64))), Arr(((V)(0.82)), ((V)(0.94)))), "forEach", ref _ic[202], Fn((V _arrowThis745, int _argc733, V _a735, V i_739, V _a737, V _a738, V[] _rest734) => {
V a_742 = default;
V b_744 = default;
{ V _t740 = ListOf(_a735);
{ V _t741 = GetIdx(_t740, 0D);
a_742 = _t741; }
{ V _t743 = GetIdx(_t740, 1D);
b_744 = _t743; }
}
return InvokeC(o_627, "push", ref _ic[201], Call(pd_20, V.Undef, Call(pth_644, V.Undef, Call(box2_53, V.Undef, ((V)((-0.05))), ((V)(1.05)), a_742, b_744)), ((V)((NumTruthy((ToNum(i_739) % 2D)) ? "#a07a50" : "#b08a5e"))), ((V)("#7d6248")), ((V)(1D))));
}, 2, "", true));
m_732 = CallT(M_643, V.Undef, ((V)(0.5)), ((V)(0.58)));
Call(@lock_68, V.Undef, o_627, m_732.Get(0), m_732.Get(1));
}
if (!(Truthy(noLab_632))) {
V lab_746 = default;
V S3_747 = default;
Tup top_748 = default;
V cx_749 = default;
double w_750 = 0;
double h_751 = 0;
double cy_752 = 0;
double ny_753 = 0;
lab_746 = ((V)((Truthy(lockLv_631) ? JsStrBuf.Begin().S("Lv ").V(lockLv_631).S(" \u00b7 ").V(GetK(NAME_33, GetC(dd_625, "to", ref _ic[203]))).End() : JsStrBuf.Begin().V((GetK(ARROW_48, GetC(dd_625, "k", ref _ic[204])) is var _t754 && Truthy(_t754) ? _t754 : ((V)("")))).S((Truthy(GetC(dd_625, "lab", ref _ic[206])) ? JsStrBuf.Begin().V(GetC(dd_625, "lab", ref _ic[205])).S(" \u00b7 ").End() : "")).V(GetK(NAME_33, GetC(dd_625, "to", ref _ic[207]))).End())));
S3_747 = (Truthy(lockLv_631) ? GetC(SIGN_49, "scuff", ref _ic[208]) : (GetK(SIGN_49, k_634) is var _t755 && Truthy(_t755) ? _t755 : GetC(SIGN_49, "arch", ref _ic[209])));
top_748 = (Truthy(isDn_638) ? new Tup(x_636, ((V)(74D))) : CallT(M_643, V.Undef, ((V)(0.5)), ((V)(fT_650))));
cx_749 = top_748.Get(0);
w_750 = (14D + (ToNum(GetC(lab_746, "length", ref _ic[210])) * 5.1));
h_751 = 15D;
cy_752 = ((ToNum(top_748.Get(1)) - 6D) - (h_751 / 2D));
ny_753 = ((cy_752 - (h_751 / 2D)) - 7D);
InvokeC(o_627, "push", ref _ic[211], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, cx_749)).S(" ").V(Call(f1_12, V.Undef, ((V)(ny_753)))).S("L").V(Call(f1_12, V.Undef, ((V)((ToNum(cx_749) - (w_750 * 0.32)))))).S(" ").V(Call(f1_12, V.Undef, ((V)((cy_752 - (h_751 / 2D)))))).S("M").V(Call(f1_12, V.Undef, cx_749)).S(" ").V(Call(f1_12, V.Undef, ((V)(ny_753)))).S("L").V(Call(f1_12, V.Undef, Add(cx_749, ((V)((w_750 * 0.32)))))).S(" ").V(Call(f1_12, V.Undef, ((V)((cy_752 - (h_751 / 2D)))))).End())), ((V)("none")), ((V)("#6b4426")), ((V)(1.2))));
InvokeC(o_627, "push", ref _ic[212], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(cx_749) - (w_750 / 2D)))), ((V)(((cy_752 - (h_751 / 2D)) + 1.5))), ((V)(w_750)), ((V)(h_751)), ((V)(3D))), ((V)("rgba(60,30,10,0.25)"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(cx_749) - (w_750 / 2D)))), ((V)((cy_752 - (h_751 / 2D)))), ((V)(w_750)), ((V)(h_751)), ((V)(3D))), (Truthy((dark_633 is var _t756 && !Truthy(_t756) ? _t756 : (!(Truthy(lockLv_631)) ? V.True : V.False))) ? ((V)("#1c1f4d")) : GetIdx(S3_747, 0D)), (Truthy((dark_633 is var _t757 && !Truthy(_t757) ? _t757 : (!(Truthy(lockLv_631)) ? V.True : V.False))) ? ((V)("#4fe0d0")) : GetIdx(S3_747, 1D)), ((V)(1.8))));
if ((SEqS(k_634, "palace") && !(Truthy(lockLv_631)))) {
InvokeC(o_627, "push", ref _ic[213], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(cx_749) - (w_750 / 2D)) + 2.5))), ((V)(((cy_752 - (h_751 / 2D)) + 2.5))), ((V)((w_750 - 5D))), ((V)((h_751 - 5D))), ((V)(2D))), ((V)("none")), GOLD_17, ((V)(1D))));
}
if ((SEqS(k_634, "ginger") && !(Truthy(lockLv_631)))) {
InvokeC(o_627, "push", ref _ic[214], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(cx_749) - (w_750 / 2D)) + 2.5))), ((V)(((cy_752 - (h_751 / 2D)) + 2.5))), ((V)((w_750 - 5D))), ((V)((h_751 - 5D))), ((V)(2D))), ((V)("none")), CR_15, ((V)(1.2))));
}
InvokeC(o_627, "push", ref _ic[215], Call(pd_20, V.Undef, Call(circ_13, V.Undef, cx_749, ((V)(ny_753)), ((V)(2.2))), ((V)("url(#hsGold)")), ((V)("#6b4426")), ((V)(0.8))));
InvokeC(T_628, "push", ref _ic[216], NewObj(5).Put("x", cx_749).Put("y", ((V)((cy_752 + 3.6)))).Put("t", lab_746).Put("f", (Truthy(lockLv_631) ? ((V)("#b23a2e")) : (Truthy(dark_633) ? ((V)("#bffcf4")) : GetIdx(S3_747, 2D)))).Put("sz", ((V)(8.8))).V);
}
if (Truthy(st_654)) {
return NewObj(3).Put("hit", Add((Truthy(isDn_638) ? ((V)("")) : frame_651), GetC(st_654, "hit", ref _ic[217]))).Put("spawn", Arr(GetC(st_654, "foot", ref _ic[218]), ((V)(134D)))).Put("walk", Arr(GetC(st_654, "foot", ref _ic[219]), ((V)(176D)))).V;
}
if (!(Truthy(side_635))) {
return NewObj(3).Put("hit", frame_651).Put("spawn", Arr(x_636, ((V)(134D)))).Put("walk", Arr(x_636, ((V)(176D)))).V;
}
tm_655 = ((t0_641 + t1_642) / 2D);
y_656 = Max(ToNum(Add(FY0_19, ((V)(6D)))), ((100D + (162D * tm_655)) + 10D));
ex_657 = Add(InvokeC(X_8, "edge", ref _ic[220], ((V)(y_656))), ((V)(30D)));
return NewObj(3).Put("hit", frame_651).Put("spawn", Arr((SEqS(GetC(dd_625, "s", ref _ic[221]), "L") ? ex_657 : ((V)((VW_18 - ToNum(ex_657))))), ((V)(y_656)))).Put("walk", Arr((SEqS(GetC(dd_625, "s", ref _ic[222]), "L") ? Add(ex_657, ((V)(90D))) : ((V)(((VW_18 - ToNum(ex_657)) - 90D)))), ((V)((y_656 + 10D))))).V;
return default;
}, 8, "door", false);
upStairs_66 = Fn((V _self758, int _argc759, V o_765, V x_766, V _a763, V _a764, V[] _rest760) => {
double dir_767 = 0;
V Z_768 = default;
V LH_769 = default;
double hw_770 = 0;
double n_771 = 0;
double sw_772 = 0;
double rise_773 = 0;
V ex_774 = default;
double far_775 = 0;
V foot_776 = default;
double hl_777 = 0;
V blocks_778 = default;
double lo_779 = 0;
double hi_780 = 0;
V wr_781 = default;
JsStrBuf br_782 = null;
double RH_783 = 0;
double zr_784 = 0;
double nx_785 = 0;
JsStrBuf posts_786 = null;
V rail_787 = default;
Tup k_788 = default;
V hit_789 = default;
if (_self758.IsNullish) _self758 = GlobalV;
dir_767 = (GtN(x_766, SC_55) ? (-1D) : 1D);
Z_768 = GetC(ST_56, "Z", ref _ic[223]);
LH_769 = GetC(ST_56, "LH", ref _ic[224]);
hw_770 = 34D;
n_771 = 4D;
sw_772 = 14D;
rise_773 = 8D;
ex_774 = Add(x_766, ((V)((dir_767 * hw_770))));
far_775 = (ToNum(x_766) - (dir_767 * hw_770));
foot_776 = Add(ex_774, ((V)(((dir_767 * sw_772) * n_771))));
hl_777 = (ToNum(LH_769) - (rise_773 * n_771));
blocks_778 = Arr(Arr(((V)((ToNum(x_766) - hw_770))), Add(x_766, ((V)(hw_770))), LH_769));
{
double j_790 = 0;
j_790 = 0D;
while (true) {
if (!((j_790 < n_771))) break;
V a_792 = default;
V b_793 = default;
a_792 = Add(ex_774, ((V)(((dir_767 * sw_772) * j_790))));
b_793 = Add(ex_774, ((V)(((dir_767 * sw_772) * (j_790 + 1D)))));
InvokeC(blocks_778, "push", ref _ic[225], Arr(((V)(Min(ToNum(a_792), ToNum(b_793)))), ((V)(Max(ToNum(a_792), ToNum(b_793)))), ((V)((ToNum(LH_769) - (rise_773 * (j_790 + 1D)))))));
j_790++;
}
}
lo_779 = Min(ToNum(foot_776), far_775);
hi_780 = Max(ToNum(foot_776), far_775);
InvokeC(o_765, "push", ref _ic[226], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)((lo_779 - 3D))), ((V)((ToNum(Z_768) - 4D))), ((V)(0D))), Arr(((V)((hi_780 + 3D))), ((V)((ToNum(Z_768) - 4D))), ((V)(0D))), Arr(((V)((hi_780 + 6D))), Add(Z_768, ((V)(5D))), ((V)(0D))), Arr(((V)((lo_779 - 6D))), Add(Z_768, ((V)(5D))), ((V)(0D))))), ((V)("#2a1608")), ((V)(0D)), ((V)(0D)), ((V)(0.18))));
wr_781 = Call(wp_58, V.Undef, Arr(Arr(foot_776, ((V)(1D)), ((V)((hl_777 + 15D)))), Arr(ex_774, ((V)(1D)), Add(LH_769, ((V)(15D))))), ((V)(1D)));
br_782 = JsStrBuf.Local("");
{
double j_794 = 0;
j_794 = 1D;
while (true) {
if (!((j_794 < n_771))) break;
V bx_796 = default;
double h_797 = 0;
bx_796 = Add(ex_774, ((V)(((dir_767 * sw_772) * (j_794 + 0.5)))));
h_797 = ((ToNum(LH_769) - (rise_773 * (j_794 + 1D))) + 15D);
br_782.V(Call(wp_58, V.Undef, Arr(Arr(bx_796, ((V)(1D)), ((V)(h_797))), Arr(bx_796, ((V)(1D)), ((V)((h_797 - 6D))))), ((V)(1D))));
j_794 = (j_794 + 2D);
}
}
InvokeC(o_765, "push", ref _ic[227], Call(pd_20, V.Undef, ((V)(br_782.Str)), ((V)("none")), RD_64, ((V)(1.4))), Call(pd_20, V.Undef, wr_781, ((V)("none")), RD_64, ((V)(3.4))), Call(pd_20, V.Undef, wr_781, ((V)("none")), RL_63, ((V)(1.6))));
InvokeC(blocks_778, "forEach", ref _ic[233], Fn((V _arrowThis811, int _argc798, V _a800, V _a801, V _a802, V _a803, V[] _rest799) => {
V xs_812 = default;
V a_806 = default;
V b_808 = default;
V h_810 = default;
{ V _t804 = ListOf(_a800);
{ V _t805 = GetIdx(_t804, 0D);
a_806 = _t805; }
{ V _t807 = GetIdx(_t804, 1D);
b_808 = _t807; }
{ V _t809 = GetIdx(_t804, 2D);
h_810 = _t809; }
}
xs_812 = ((dir_767 < 0D) ? a_806 : b_808);
InvokeC(o_765, "push", ref _ic[228], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(xs_812, ((V)(0D)), h_810), Arr(xs_812, Z_768, h_810), Arr(xs_812, Z_768, ((V)(0D))), Arr(xs_812, ((V)(0D)), ((V)(0D))))), WS_61, WE_62, ((V)(1D))));
InvokeC(o_765, "push", ref _ic[229], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(a_806, Z_768, h_810), Arr(b_808, Z_768, h_810), Arr(b_808, Z_768, ((V)(0D))), Arr(a_806, Z_768, ((V)(0D))))), WF_60, WE_62, ((V)(1D))));
InvokeC(o_765, "push", ref _ic[230], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(a_806, ((V)(0D)), h_810), Arr(b_808, ((V)(0D)), h_810), Arr(b_808, Z_768, h_810), Arr(a_806, Z_768, h_810))), WT_59, WE_62, ((V)(1D))));
InvokeC(o_765, "push", ref _ic[231], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(Add(a_806, ((V)(1D))), Z_768, h_810), Arr(((V)((ToNum(b_808) - 1D))), Z_768, h_810)), ((V)(1D))), ((V)("none")), NOSE_65, ((V)(1.4))));
if (Lt(h_810, LH_769)) {
InvokeC(o_765, "push", ref _ic[232], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(Add(a_806, ((V)(1D))), Z_768, ((V)((ToNum(h_810) - 2.5)))), Arr(((V)((ToNum(b_808) - 1D))), Z_768, ((V)((ToNum(h_810) - 2.5))))), ((V)(1D))), ((V)("none")), WE_62, ((V)(0.8)), ((V)(0.5))));
}
return default;
}, 1, "", true));
InvokeC(o_765, "push", ref _ic[234], Call(pd_20, V.Undef, Add(Call(wp_58, V.Undef, Arr(Arr(((V)(((ToNum(x_766) - hw_770) + 4D))), Z_768, ((V)((ToNum(LH_769) - 10D)))), Arr(((V)((ToNum(Add(x_766, ((V)(hw_770)))) - 4D))), Z_768, ((V)((ToNum(LH_769) - 10D))))), ((V)(1D))), Call(wp_58, V.Undef, Arr(Arr(((V)(((ToNum(x_766) - hw_770) + 4D))), Z_768, ((V)((ToNum(LH_769) - 22D)))), Arr(((V)((ToNum(Add(x_766, ((V)(hw_770)))) - 4D))), Z_768, ((V)((ToNum(LH_769) - 22D))))), ((V)(1D)))), ((V)("none")), WE_62, ((V)(0.8)), ((V)(0.45))));
RH_783 = 17D;
zr_784 = (ToNum(Z_768) - 2.5);
nx_785 = (ToNum(foot_776) - (dir_767 * 3D));
posts_786 = JsStrBuf.Local("");
{
double j_813 = 0;
j_813 = 0D;
while (true) {
if (!((j_813 < (n_771 - 1D)))) break;
V px_815 = default;
double h_816 = 0;
px_815 = Add(ex_774, ((V)(((dir_767 * sw_772) * (j_813 + 0.5)))));
h_816 = (ToNum(LH_769) - (rise_773 * (j_813 + 1D)));
posts_786.V(Call(wp_58, V.Undef, Arr(Arr(px_815, ((V)(zr_784)), ((V)(h_816))), Arr(px_815, ((V)(zr_784)), ((V)((h_816 + RH_783))))), ((V)(1D))));
j_813++;
}
}
{
double i_817 = 0;
i_817 = 0D;
while (true) {
if (!((i_817 <= 5D))) break;
double px_819 = 0;
px_819 = (ToNum(ex_774) - (((dir_767 * ((2D * hw_770) - 3D)) * i_817) / 5D));
posts_786.V(Call(wp_58, V.Undef, Arr(Arr(((V)(px_819)), ((V)(zr_784)), LH_769), Arr(((V)(px_819)), ((V)(zr_784)), Add(LH_769, ((V)(RH_783))))), ((V)(1D))));
i_817++;
}
}
{
double i_820 = 0;
i_820 = 1D;
while (true) {
if (!((i_820 < 3D))) break;
double z_822 = 0;
z_822 = ((zr_784 * i_820) / 3D);
posts_786.V(Call(wp_58, V.Undef, Arr(Arr(((V)((far_775 + (dir_767 * 3D)))), ((V)(z_822)), LH_769), Arr(((V)((far_775 + (dir_767 * 3D)))), ((V)(z_822)), Add(LH_769, ((V)(RH_783))))), ((V)(1D))));
i_820++;
}
}
rail_787 = Call(wp_58, V.Undef, Arr(Arr(((V)(nx_785)), ((V)(zr_784)), ((V)(((hl_777 + RH_783) + 2D)))), Arr(ex_774, ((V)(zr_784)), Add(LH_769, ((V)(RH_783)))), Arr(((V)((far_775 + (dir_767 * 3D)))), ((V)(zr_784)), Add(LH_769, ((V)(RH_783)))), Arr(((V)((far_775 + (dir_767 * 3D)))), ((V)(1D)), Add(LH_769, ((V)(RH_783))))), ((V)(1D)));
InvokeC(o_765, "push", ref _ic[235], Call(pd_20, V.Undef, ((V)(posts_786.Str)), ((V)("none")), RD_64, ((V)(1.6))), Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(nx_785)), ((V)(zr_784)), ((V)(hl_777))), Arr(((V)(nx_785)), ((V)(zr_784)), ((V)(((hl_777 + RH_783) + 3D))))), ((V)(1D))), ((V)("none")), RD_64, ((V)(4.4))), Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(nx_785)), ((V)(zr_784)), ((V)(hl_777))), Arr(((V)(nx_785)), ((V)(zr_784)), ((V)(((hl_777 + RH_783) + 3D))))), ((V)(1D))), ((V)("none")), RL_63, ((V)(2D))));
InvokeC(o_765, "push", ref _ic[236], Call(pd_20, V.Undef, rail_787, ((V)("none")), RD_64, ((V)(4.4))), Call(pd_20, V.Undef, rail_787, ((V)("none")), RL_63, ((V)(2.2))));
k_788 = CallT(PW_57, V.Undef, ((V)(nx_785)), ((V)(zr_784)), ((V)(((hl_777 + RH_783) + 4D))));
InvokeC(o_765, "push", ref _ic[237], Call(pd_20, V.Undef, Call(circ_13, V.Undef, k_788.Get(0), k_788.Get(1), ((V)(3D))), RL_63, RD_64, ((V)(1.2))));
hit_789 = Add(Call(wp_58, V.Undef, Arr(Arr(((V)((lo_779 - 4D))), ((V)(0D)), ((V)(0D))), Arr(((V)((hi_780 + 4D))), ((V)(0D)), ((V)(0D))), Arr(((V)((hi_780 + 4D))), Add(Z_768, ((V)(4D))), ((V)(0D))), Arr(((V)((lo_779 - 4D))), Add(Z_768, ((V)(4D))), ((V)(0D))))), Call(wp_58, V.Undef, Arr(Arr(((V)((ToNum(x_766) - hw_770))), Z_768, Add(LH_769, ((V)(RH_783)))), Arr(Add(x_766, ((V)(hw_770))), Z_768, Add(LH_769, ((V)(RH_783)))), Arr(Add(x_766, ((V)(hw_770))), Z_768, ((V)(0D))), Arr(((V)(lo_779)), Z_768, ((V)(0D))), Arr(((V)(lo_779)), Z_768, ((V)((hl_777 + RH_783)))))));
return NewObj(2).Put("hit", hit_789).Put("foot", Add(foot_776, ((V)((dir_767 * 10D))))).V;
return default;
}, 2, "upStairs", false);
downStairs_67 = Fn((V _self823, int _argc824, V o_830, V x_831, V lockLv_832, V dark_833, V[] _rest825) => {
double dir_834 = 0;
double Z_835 = 0;
double hw_836 = 0;
double n_837 = 0;
double d_838 = 0;
double sw_839 = 0;
double a_840 = 0;
V b_841 = default;
V ent_842 = default;
double far_843 = 0;
V pit_844 = default;
double RH_845 = 0;
double zr_846 = 0;
double s0_847 = 0;
double s1_848 = 0;
JsStrBuf posts_849 = null;
V rail_850 = default;
Tup k_851 = default;
V hit_852 = default;
if (_self823.IsNullish) _self823 = GlobalV;
dir_834 = (GtN(x_831, SC_55) ? (-1D) : 1D);
Z_835 = 34D;
hw_836 = 46D;
n_837 = 5D;
d_838 = 6.4;
sw_839 = ((2D * hw_836) / n_837);
a_840 = (ToNum(x_831) - hw_836);
b_841 = Add(x_831, ((V)(hw_836)));
ent_842 = ((dir_834 < 0D) ? ((V)(a_840)) : b_841);
far_843 = (ToNum(ent_842) - ((dir_834 * 2D) * hw_836));
pit_844 = Call(wp_58, V.Undef, Arr(Arr(((V)(a_840)), ((V)(0D)), ((V)(0D))), Arr(b_841, ((V)(0D)), ((V)(0D))), Arr(b_841, ((V)(Z_835)), ((V)(0D))), Arr(((V)(a_840)), ((V)(Z_835)), ((V)(0D)))));
InvokeC(o_830, "push", ref _ic[238], Call(pd_20, V.Undef, pit_844, ((V)((Truthy(dark_833) ? "#0e0b20" : "#2a1a10")))));
{
double j_853 = 0;
j_853 = 0D;
while (true) {
if (!((j_853 < n_837))) break;
double dj_855 = 0;
double x0_856 = 0;
double x1_857 = 0;
V tc_858 = default;
double zc_859 = 0;
dj_855 = (d_838 * (j_853 + 1D));
if ((dj_855 >= Z_835)) {
break;
}
x0_856 = (ToNum(ent_842) - ((dir_834 * sw_839) * j_853));
x1_857 = (ToNum(ent_842) - ((dir_834 * sw_839) * (j_853 + 1D)));
tc_858 = Call(shade_11, V.Undef, WT_59, ((V)((1D - (j_853 * 0.16)))));
zc_859 = (Z_835 - dj_855);
InvokeC(o_830, "push", ref _ic[239], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(x0_856)), ((V)(0D)), ((V)((-dj_855)))), Arr(((V)(x1_857)), ((V)(0D)), ((V)((-dj_855)))), Arr(((V)(x1_857)), ((V)(zc_859)), ((V)((-dj_855)))), Arr(((V)(x0_856)), ((V)(zc_859)), ((V)((-dj_855)))))), tc_858));
InvokeC(o_830, "push", ref _ic[240], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(x0_856)), ((V)(0D)), ((V)((-dj_855)))), Arr(((V)(x1_857)), ((V)(0D)), ((V)((-dj_855))))), ((V)(1D))), ((V)("none")), ((V)("#1a0e06")), ((V)(1.6)), ((V)(0.6))));
if ((j_853 < (n_837 - 1D))) {
InvokeC(o_830, "push", ref _ic[241], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(x1_857)), ((V)(0D)), ((V)((-dj_855)))), Arr(((V)(x1_857)), ((V)(zc_859)), ((V)((-dj_855))))), ((V)(1D))), ((V)("none")), NOSE_65, ((V)(1.6)), ((V)((0.85 - (j_853 * 0.15))))));
}
j_853++;
}
}
InvokeC(o_830, "push", ref _ic[242], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(a_840)), ((V)(0D)), ((V)(0D))), Arr(b_841, ((V)(0D)), ((V)(0D))), Arr(b_841, ((V)(7D)), ((V)(0D))), Arr(((V)(a_840)), ((V)(7D)), ((V)(0D))))), ((V)("#000000")), ((V)(0D)), ((V)(0D)), ((V)(0.22))));
InvokeC(o_830, "push", ref _ic[243], Call(pd_20, V.Undef, pit_844, ((V)("none")), WE_62, ((V)(2D))), Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(a_840)), ((V)(Z_835)), ((V)(0D))), Arr(b_841, ((V)(Z_835)), ((V)(0D)))), ((V)(1D))), ((V)("none")), NOSE_65, ((V)(1.2)), ((V)(0.6))));
if (Truthy(lockLv_832)) {
Tup m_860 = default;
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _ic[245], Fn((V _arrowThis868, int _argc861, V i_867, V _a864, V _a865, V _a866, V[] _rest862) => {
return InvokeC(o_830, "push", ref _ic[244], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)((a_840 - 5D))), ((V)((2D + (ToNum(i_867) * 8.6)))), ((V)(0D))), Arr(Add(b_841, ((V)(5D))), ((V)((2D + (ToNum(i_867) * 8.6)))), ((V)(0D))), Arr(Add(b_841, ((V)(5D))), ((V)((8.5 + (ToNum(i_867) * 8.6)))), ((V)(0D))), Arr(((V)((a_840 - 5D))), ((V)((8.5 + (ToNum(i_867) * 8.6)))), ((V)(0D))))), ((V)((NumTruthy((ToNum(i_867) % 2D)) ? "#a07a50" : "#b08a5e"))), ((V)("#7d6248")), ((V)(1D))));
}, 1, "", true));
m_860 = CallT(PW_57, V.Undef, x_831, ((V)((Z_835 / 2D))), ((V)(0D)));
Call(@lock_68, V.Undef, o_830, m_860.Get(0), ((V)((ToNum(m_860.Get(1)) - 4D))));
}
RH_845 = 15D;
zr_846 = (Z_835 + 1.5);
s0_847 = (ToNum(ent_842) - (dir_834 * 3D));
s1_848 = (far_843 + (dir_834 * 2D));
posts_849 = JsStrBuf.Local("");
{
double i_869 = 0;
i_869 = 1D;
while (true) {
if (!((i_869 <= 4D))) break;
double px_871 = 0;
px_871 = (s0_847 + (((s1_848 - s0_847) * i_869) / 4D));
posts_849.V(Call(wp_58, V.Undef, Arr(Arr(((V)(px_871)), ((V)(zr_846)), ((V)(0D))), Arr(((V)(px_871)), ((V)(zr_846)), ((V)(RH_845)))), ((V)(1D))));
i_869++;
}
}
{
double i_872 = 0;
i_872 = 1D;
while (true) {
if (!((i_872 < 3D))) break;
double z_874 = 0;
z_874 = ((zr_846 * i_872) / 3D);
posts_849.V(Call(wp_58, V.Undef, Arr(Arr(((V)(s1_848)), ((V)(z_874)), ((V)(0D))), Arr(((V)(s1_848)), ((V)(z_874)), ((V)(RH_845)))), ((V)(1D))));
i_872++;
}
}
rail_850 = Call(wp_58, V.Undef, Arr(Arr(((V)(s0_847)), ((V)(zr_846)), ((V)((RH_845 + 1D)))), Arr(((V)(s1_848)), ((V)(zr_846)), ((V)(RH_845))), Arr(((V)(s1_848)), ((V)(1D)), ((V)(RH_845)))), ((V)(1D)));
InvokeC(o_830, "push", ref _ic[246], Call(pd_20, V.Undef, ((V)(posts_849.Str)), ((V)("none")), RD_64, ((V)(1.6))), Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(s0_847)), ((V)(zr_846)), ((V)(0D))), Arr(((V)(s0_847)), ((V)(zr_846)), ((V)((RH_845 + 3D))))), ((V)(1D))), ((V)("none")), RD_64, ((V)(4.4))), Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(s0_847)), ((V)(zr_846)), ((V)(0D))), Arr(((V)(s0_847)), ((V)(zr_846)), ((V)((RH_845 + 3D))))), ((V)(1D))), ((V)("none")), RL_63, ((V)(2D))));
InvokeC(o_830, "push", ref _ic[247], Call(pd_20, V.Undef, rail_850, ((V)("none")), RD_64, ((V)(4.4))), Call(pd_20, V.Undef, rail_850, ((V)("none")), RL_63, ((V)(2.2))));
k_851 = CallT(PW_57, V.Undef, ((V)(s0_847)), ((V)(zr_846)), ((V)((RH_845 + 4D))));
InvokeC(o_830, "push", ref _ic[248], Call(pd_20, V.Undef, Call(circ_13, V.Undef, k_851.Get(0), k_851.Get(1), ((V)(3D))), RL_63, RD_64, ((V)(1.2))));
hit_852 = Call(wp_58, V.Undef, Arr(Arr(((V)((a_840 - 4D))), ((V)(0D)), ((V)(RH_845))), Arr(Add(b_841, ((V)(4D))), ((V)(0D)), ((V)(RH_845))), Arr(Add(b_841, ((V)(4D))), ((V)((Z_835 + 5D))), ((V)(0D))), Arr(((V)((a_840 - 4D))), ((V)((Z_835 + 5D))), ((V)(0D)))));
return NewObj(2).Put("hit", hit_852).Put("foot", Add(ent_842, ((V)((dir_834 * 14D))))).V;
return default;
}, 4, "downStairs", false);
@lock_68 = Fn((V _self875, int _argc876, V o_882, V x_883, V y_884, V _a881, V[] _rest877) => {
if (_self875.IsNullish) _self875 = GlobalV;
InvokeC(o_882, "push", ref _ic[249], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_883) - 5D)).S(" ").N((ToNum(y_884) - 2D)).S("V").N((ToNum(y_884) - 7D)).S("a5 5 0 0 1 10 0V").N((ToNum(y_884) - 2D)).End())), ((V)("none")), ((V)("#5a5450")), ((V)(2.6))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_883) - 8D))), ((V)((ToNum(y_884) - 2D))), ((V)(16D)), ((V)(13D)), ((V)(3D))), ((V)("url(#hsGold)")), ((V)("#a87a1a")), ((V)(1D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_883, Add(y_884, ((V)(4D))), ((V)(1.8))), ((V)("#7a5a10"))));
return default;
}, 3, "lock", false);
boards_69 = Fn((V _self885, int _argc886, V o_892, V x_893, V y_894, V w_895, V[] _rest887) => {
V h_896 = default;
if (_self885.IsNullish) _self885 = GlobalV;
h_896 = (_argc886 > 4 ? _rest887[0] : V.Undef);
InvokeC(o_892, "push", ref _ic[250], Call(pd_20, V.Undef, Call(rr_21, V.Undef, x_893, Add(y_894, ((V)((ToNum(h_896) * 0.18)))), w_895, ((V)(11D)), ((V)(2D))), ((V)("#b08a5e")), ((V)("#7d6248")), ((V)(1D))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, x_893, Add(y_894, ((V)((ToNum(h_896) * 0.55)))), w_895, ((V)(11D)), ((V)(2D))), ((V)("#a07a50")), ((V)("#7d6248")), ((V)(1D))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_893).S(" ").V(Add(y_894, h_896)).S("L").V(Add(x_893, ((V)(8D)))).S(" ").V(Add(Add(y_894, h_896), ((V)(6D)))).S("L").V(Add(x_893, w_895)).S(" ").V(Add(y_894, ((V)(6D)))).S("L").N((ToNum(Add(x_893, w_895)) - 8D)).S(" ").V(y_894).S("Z").End())), ((V)("#c09a6c")), ((V)("#7d6248")), ((V)(1D))));
InvokeC(Arr(Arr(Add(x_893, ((V)(4D))), Add(Add(y_894, ((V)((ToNum(h_896) * 0.18)))), ((V)(5D)))), Arr(((V)((ToNum(Add(x_893, w_895)) - 4D))), Add(Add(y_894, ((V)((ToNum(h_896) * 0.18)))), ((V)(5D)))), Arr(Add(x_893, ((V)(4D))), Add(Add(y_894, ((V)((ToNum(h_896) * 0.55)))), ((V)(5D)))), Arr(((V)((ToNum(Add(x_893, w_895)) - 4D))), Add(Add(y_894, ((V)((ToNum(h_896) * 0.55)))), ((V)(5D))))), "forEach", ref _ic[252], Fn((V _arrowThis908, int _argc897, V _a899, V _a900, V _a901, V _a902, V[] _rest898) => {
V a_905 = default;
V b_907 = default;
{ V _t903 = ListOf(_a899);
{ V _t904 = GetIdx(_t903, 0D);
a_905 = _t904; }
{ V _t906 = GetIdx(_t903, 1D);
b_907 = _t906; }
}
return InvokeC(o_892, "push", ref _ic[251], Call(pd_20, V.Undef, Call(circ_13, V.Undef, a_905, b_907, ((V)(1.4))), ((V)("#5a5450"))));
}, 1, "", true));
Call(@lock_68, V.Undef, o_892, Add(x_893, ((V)((ToNum(w_895) / 2D)))), Add(y_894, ((V)((ToNum(h_896) * 0.42)))));
return default;
}, 5, "boards", false);
floor_71 = Fn((V _self909, int _argc910, V type_916, V k_917, V _a914, V _a915, V[] _rest911) => {
double H_918 = 0;
double sp0_919 = 0;
double sp1_920 = 0;
V xb_921 = default;
V quad_922 = default;
V RW_923 = default;
V RB_924 = default;
V RT_925 = default;
JsStrBuf lines_926 = null;
JsStrBuf dark_927 = null;
JsStrBuf light_928 = null;
V tiles_929 = default;
V vl_930 = default;
if (_self909.IsNullish) _self909 = GlobalV;
k_917 = (k_917 is var _t931 && Truthy(_t931) ? _t931 : ((V)(1D)));
H_918 = 100D;
sp0_919 = ((562D / 16.5) * ToNum(k_917));
sp1_920 = (sp0_919 * H449(393D));
xb_921 = Fn((V _arrowThis940, int _argc932, V j_938, V y_939, V _a936, V _a937, V[] _rest933) => {
return ((V)((426D + (ToNum(j_938) * (sp0_919 + (((sp1_920 - sp0_919) * (ToNum(y_939) - H_918)) / 293D))))));
}, 2, "", true);
quad_922 = Fn((V _arrowThis951, int _argc941, V j_947, V a_948, V b_949, V step_950, V[] _rest942) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, j_947, a_948))).S(" ").V(a_948).S("L").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, Add(j_947, step_950), a_948))).S(" ").V(a_948).S("L").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, Add(j_947, step_950), b_949))).S(" ").V(b_949).S("L").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, j_947, b_949))).S(" ").V(b_949).S("Z").End()));
}, 4, "", true);
RW_923 = Call(rowsK_70, V.Undef, Arr(((V)(100D)), ((V)(114D)), ((V)(130D)), ((V)(149D)), ((V)(171D)), ((V)(197D)), ((V)(228D)), ((V)(265D)), ((V)(310D)), ((V)(393D))), k_917);
RB_924 = Call(rowsK_70, V.Undef, Arr(((V)(100D)), ((V)(122D)), ((V)(148D)), ((V)(180D)), ((V)(218D)), ((V)(264D)), ((V)(320D)), ((V)(393D))), k_917);
RT_925 = Call(rowsK_70, V.Undef, Arr(((V)(100D)), ((V)(113D)), ((V)(128D)), ((V)(145D)), ((V)(165D)), ((V)(188D)), ((V)(215D)), ((V)(246D)), ((V)(283D)), ((V)(330D)), ((V)(393D))), k_917);
lines_926 = new JsStrBuf("");
dark_927 = JsStrBuf.Local("");
light_928 = JsStrBuf.Local("");
tiles_929 = Arr();
vl_930 = Fn((V _arrowThis961, int _argc952, V a_958, V b_959, V st_960, V _a957, V[] _rest953) => {
{
V j_962 = default;
j_962 = a_958;
while (true) {
if (!(Le(j_962, b_959))) break;
lines_926.S("M").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, j_962, ((V)(H_918))))).S(" ").N(H_918).S("L").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, j_962, ((V)(393D))))).S(" 393");
j_962 = Add(j_962, st_960);
}
}
return default;
}, 3, "", true);
if ((SEqS(type_916, "wood") || SEqS(type_916, "boards"))) {
double st_964 = 0;
st_964 = (SEqS(type_916, "boards") ? 2D : 1D);
Call(vl_930, V.Undef, ((V)((-24D))), ((V)(24D)), ((V)(st_964)));
{
double r_965 = 0;
r_965 = 1D;
while (true) {
if (!((r_965 < (ToNum(GetC(RW_923, "length", ref _ic[253])) - 1D)))) break;
{
double j_967 = 0;
j_967 = (-24D);
while (true) {
if (!((j_967 < 24D))) break;
if (((((((j_967 * 2D) + r_965) % 3D) + 3D) % 3D) == 0D)) {
lines_926.S("M").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, ((V)(j_967)), GetIdx(RW_923, r_965)))).S(" ").V(GetIdx(RW_923, r_965)).S("L").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, ((V)((j_967 + st_964))), GetIdx(RW_923, r_965)))).S(" ").V(GetIdx(RW_923, r_965));
}
j_967 = (j_967 + st_964);
}
}
r_965++;
}
}
{
double r_969 = 0;
r_969 = 0D;
while (true) {
if (!((r_969 < (ToNum(GetC(RW_923, "length", ref _ic[254])) - 1D)))) break;
{
double j_971 = 0;
j_971 = (-24D);
while (true) {
if (!((j_971 < 24D))) break;
double m_973 = 0;
m_973 = (((((j_971 * 7D) + (r_969 * 3D)) % (SEqS(type_916, "boards") ? 9D : 5D)) + 9D) % (SEqS(type_916, "boards") ? 9D : 5D));
if ((m_973 == 0D)) {
dark_927.V((SEqS(type_916, "boards") ? Call(quad_922, V.Undef, ((V)((j_971 + 0.7))), GetIdx(RW_923, r_969), GetIdx(RW_923, (r_969 + 1D)), ((V)(0.6))) : Call(quad_922, V.Undef, ((V)(j_971)), GetIdx(RW_923, r_969), GetIdx(RW_923, (r_969 + 1D)), ((V)(1D)))));
} else {
if ((m_973 == 2D)) {
light_928.V(Call(quad_922, V.Undef, ((V)(j_971)), GetIdx(RW_923, r_969), GetIdx(RW_923, (r_969 + 1D)), ((V)(st_964))));
}
}
j_971 = (j_971 + st_964);
}
}
r_969++;
}
}
} else {
if ((SEqS(type_916, "checker") || SEqS(type_916, "dance"))) {
{
double r_974 = 0;
r_974 = 0D;
while (true) {
if (!((r_974 < (ToNum(GetC(RB_924, "length", ref _ic[255])) - 1D)))) break;
{
double j_976 = 0;
j_976 = (-14D);
while (true) {
if (!((j_976 < 14D))) break;
V q_978 = default;
q_978 = Call(quad_922, V.Undef, ((V)(j_976)), GetIdx(RB_924, r_974), GetIdx(RB_924, (r_974 + 1D)), ((V)(2D)));
if (SEqS(type_916, "dance")) {
InvokeC(tiles_929, "push", ref _ic[256], NewObj(3).Put("i", ((V)((j_976 / 2D)))).Put("r", ((V)(r_974))).Put("d", q_978).V);
} else {
if (((((((j_976 / 2D) + r_974) % 2D) + 2D) % 2D) == 0D)) {
dark_927.V(q_978);
}
}
j_976 = (j_976 + 2D);
}
}
r_974++;
}
}
if (SEqS(type_916, "dance")) {
Call(vl_930, V.Undef, ((V)((-14D))), ((V)(14D)), ((V)(2D)));
InvokeC(RB_924, "forEach", ref _ic[257], Fn((V _arrowThis986, int _argc979, V y_985, V _a982, V _a983, V _a984, V[] _rest980) => {
return ((V)(lines_926.S("M0 ").V(y_985).S("H852").Str));
}, 1, "", true));
}
} else {
if (SEqS(type_916, "tile")) {
Call(vl_930, V.Undef, ((V)((-24D))), ((V)(24D)), ((V)(1D)));
InvokeC(RT_925, "forEach", ref _ic[258], Fn((V _arrowThis994, int _argc987, V y_993, V _a990, V _a991, V _a992, V[] _rest988) => {
return ((V)(lines_926.S("M0 ").V(y_993).S("H852").Str));
}, 1, "", true));
{
double r_995 = 0;
r_995 = 0D;
while (true) {
if (!((r_995 < (ToNum(GetC(RT_925, "length", ref _ic[259])) - 1D)))) break;
{
double j_997 = 0;
j_997 = (-24D);
while (true) {
if (!((j_997 < 24D))) break;
if (((((((j_997 * 3D) + (r_995 * 5D)) % 7D) + 7D) % 7D) == 0D)) {
light_928.V(Call(quad_922, V.Undef, ((V)(j_997)), GetIdx(RT_925, r_995), GetIdx(RT_925, (r_995 + 1D)), ((V)(1D))));
}
j_997++;
}
}
r_995++;
}
}
} else {
if (((SEqS(type_916, "lino") || SEqS(type_916, "marble")) || SEqS(type_916, "ballroom"))) {
V R_999 = default;
R_999 = Call(rowsK_70, V.Undef, Arr(((V)(100D)), ((V)(130D)), ((V)(170D)), ((V)(222D)), ((V)(290D)), ((V)(393D))), k_917);
Call(vl_930, V.Undef, ((V)((-15D))), ((V)(15D)), ((V)(3D)));
InvokeC(R_999, "forEach", ref _ic[260], Fn((V _arrowThis1007, int _argc1000, V y_1006, V _a1003, V _a1004, V _a1005, V[] _rest1001) => {
return ((V)(lines_926.S("M0 ").V(y_1006).S("H852").Str));
}, 1, "", true));
{
double r_1008 = 0;
r_1008 = 0D;
while (true) {
if (!((r_1008 < (ToNum(GetC(R_999, "length", ref _ic[261])) - 1D)))) break;
{
double j_1010 = 0;
j_1010 = (-15D);
while (true) {
if (!((j_1010 < 15D))) break;
double odd_1012 = 0;
odd_1012 = (((((j_1010 / 3D) + r_1008) % 2D) + 2D) % 2D);
if (NumTruthy(odd_1012)) {
if (SEqS(type_916, "marble")) {
light_928.V(Call(quad_922, V.Undef, ((V)(j_1010)), GetIdx(R_999, r_1008), GetIdx(R_999, (r_1008 + 1D)), ((V)(3D))));
} else {
dark_927.V(Call(quad_922, V.Undef, ((V)(j_1010)), GetIdx(R_999, r_1008), GetIdx(R_999, (r_1008 + 1D)), ((V)(3D))));
}
}
j_1010 = (j_1010 + 3D);
}
}
r_1008++;
}
}
if (SEqS(type_916, "marble")) {
{
double n_1013 = 0;
n_1013 = 0D;
while (true) {
if (!((n_1013 < 9D))) break;
double y_1015 = 0;
double x_1016 = 0;
y_1015 = (112D + (n_1013 * 30D));
x_1016 = (140D + ((n_1013 * 211D) % 560D));
lines_926.S("M").N(x_1016).S(" ").N(y_1015).S("q30 8 50 -2t44 10");
n_1013++;
}
}
}
if (SEqS(type_916, "lino")) {
{
double n_1017 = 0;
n_1017 = 0D;
while (true) {
if (!((n_1017 < 6D))) break;
dark_927.V(Call(circ_13, V.Undef, ((V)((160D + ((n_1017 * 173D) % 540D)))), ((V)((150D + (n_1017 * 38D)))), ((V)((10D + ((n_1017 % 3D) * 5D))))));
n_1017++;
}
}
}
if (SEqS(type_916, "ballroom")) {
{
double n_1019 = 0;
n_1019 = 0D;
while (true) {
if (!((n_1019 < 40D))) break;
double y_1021 = 0;
double x_1022 = 0;
double s_1023 = 0;
y_1021 = (108D + ((n_1019 * 47D) % 280D));
x_1022 = (426D + ((((((n_1019 * 97D) % 160D) - 80D) * 9D) * H449(y_1021)) * 0.6));
s_1023 = (2D + (n_1019 % 3D));
light_928.S("M").V(Call(f1_12, V.Undef, ((V)(x_1022)))).S(" ").V(Call(f1_12, V.Undef, ((V)((y_1021 - (s_1023 * 2D)))))).S("L").V(Call(f1_12, V.Undef, ((V)((x_1022 + (s_1023 * 0.6)))))).S(" ").V(Call(f1_12, V.Undef, ((V)((y_1021 - (s_1023 * 0.6)))))).S("L").V(Call(f1_12, V.Undef, ((V)((x_1022 + (s_1023 * 2D)))))).S(" ").N(y_1021).S("L").V(Call(f1_12, V.Undef, ((V)((x_1022 + (s_1023 * 0.6)))))).S(" ").V(Call(f1_12, V.Undef, ((V)((y_1021 + (s_1023 * 0.6)))))).S("L").V(Call(f1_12, V.Undef, ((V)(x_1022)))).S(" ").V(Call(f1_12, V.Undef, ((V)((y_1021 + (s_1023 * 2D)))))).S("L").V(Call(f1_12, V.Undef, ((V)((x_1022 - (s_1023 * 0.6)))))).S(" ").V(Call(f1_12, V.Undef, ((V)((y_1021 + (s_1023 * 0.6)))))).S("L").V(Call(f1_12, V.Undef, ((V)((x_1022 - (s_1023 * 2D)))))).S(" ").N(y_1021).S("L").V(Call(f1_12, V.Undef, ((V)((x_1022 - (s_1023 * 0.6)))))).S(" ").V(Call(f1_12, V.Undef, ((V)((y_1021 - (s_1023 * 0.6)))))).S("Z");
n_1019++;
}
}
}
} else {
if (SEqS(type_916, "herring")) {
{
double r_1024 = 0;
r_1024 = 0D;
while (true) {
if (!((r_1024 < (ToNum(GetC(RW_923, "length", ref _ic[262])) - 1D)))) break;
{
double j_1026 = 0;
j_1026 = (-24D);
while (true) {
if (!((j_1026 < 24D))) break;
V a_1028 = default;
V b_1029 = default;
a_1028 = GetIdx(RW_923, r_1024);
b_1029 = GetIdx(RW_923, (r_1024 + 1D));
lines_926.S((NumTruthy(((j_1026 + r_1024) % 2D)) ? JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, ((V)(j_1026)), a_1028))).S(" ").V(a_1028).S("L").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, ((V)((j_1026 + 1D))), b_1029))).S(" ").V(b_1029).End() : JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, ((V)((j_1026 + 1D))), a_1028))).S(" ").V(a_1028).S("L").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, ((V)(j_1026)), b_1029))).S(" ").V(b_1029).End()));
if (((((((j_1026 * 5D) + (r_1024 * 3D)) % 6D) + 6D) % 6D) == 0D)) {
dark_927.V(Call(quad_922, V.Undef, ((V)(j_1026)), a_1028, b_1029, ((V)(1D))));
}
j_1026++;
}
}
r_1024++;
}
}
InvokeC(RW_923, "forEach", ref _ic[263], Fn((V _arrowThis1037, int _argc1030, V y_1036, V _a1033, V _a1034, V _a1035, V[] _rest1031) => {
return ((V)(lines_926.S("M0 ").V(y_1036).S("H852").Str));
}, 1, "", true));
} else {
if (SEqS(type_916, "wafer")) {
{
double j_1038 = 0;
j_1038 = (-40D);
while (true) {
if (!((j_1038 <= 40D))) break;
lines_926.S("M").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, ((V)(j_1038)), ((V)(H_918))))).S(" ").N(H_918).S("L").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, ((V)((j_1038 + 8D))), ((V)(393D))))).S(" 393M").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, ((V)(j_1038)), ((V)(H_918))))).S(" ").N(H_918).S("L").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, ((V)((j_1038 - 8D))), ((V)(393D))))).S(" 393");
j_1038 = (j_1038 + 2D);
}
}
{
double n_1040 = 0;
n_1040 = 0D;
while (true) {
if (!((n_1040 < 30D))) break;
light_928.V(Call(circ_13, V.Undef, ((V)((150D + ((n_1040 * 131D) % 560D)))), ((V)((112D + ((n_1040 * 59D) % 270D)))), ((V)(2.4))));
n_1040++;
}
}
} else {
if ((SEqS(type_916, "grass") || SEqS(type_916, "patchy"))) {
{
double j_1042 = 0;
j_1042 = (-14D);
while (true) {
if (!((j_1042 < 14D))) break;
if ((((((j_1042 / 2D) % 2D) + 2D) % 2D) == 0D)) {
light_928.V(Call(quad_922, V.Undef, ((V)(j_1042)), ((V)(H_918)), ((V)(393D)), ((V)(2D))));
}
j_1042 = (j_1042 + 2D);
}
}
{
double n_1044 = 0;
n_1044 = 0D;
while (true) {
if (!((n_1044 < 70D))) break;
double y_1046 = 0;
double x_1047 = 0;
double k_1048 = 0;
y_1046 = (110D + ((n_1044 * 53D) % 280D));
x_1047 = (426D + ((((((n_1044 * 97D) % 160D) - 80D) * 10D) * H449(y_1046)) * 0.6));
k_1048 = (H449(y_1046) * 3D);
lines_926.S("M").V(Call(f1_12, V.Undef, ((V)(x_1047)))).S(" ").N(y_1046).S("l").V(Call(f1_12, V.Undef, ((V)((-k_1048))))).S(" ").V(Call(f1_12, V.Undef, ((V)(((-k_1048) * 2D))))).S("M").V(Call(f1_12, V.Undef, ((V)((x_1047 + 3D))))).S(" ").N(y_1046).S("l").V(Call(f1_12, V.Undef, ((V)((k_1048 * 0.4))))).S(" ").V(Call(f1_12, V.Undef, ((V)(((-k_1048) * 2.4)))));
n_1044++;
}
}
if (SEqS(type_916, "patchy")) {
{
double n_1049 = 0;
n_1049 = 0D;
while (true) {
if (!((n_1049 < 9D))) break;
double y_1051 = 0;
double x_1052 = 0;
y_1051 = (140D + ((n_1049 * 71D) % 230D));
x_1052 = (120D + ((n_1049 * 197D) % 620D));
dark_927.V(Call(ell_14, V.Undef, ((V)(x_1052)), ((V)(y_1051)), ((V)((30D * H449(y_1051)))), ((V)((11D * H449(y_1051))))));
n_1049++;
}
}
}
} else {
if (SEqS(type_916, "patio")) {
V R_1053 = default;
R_1053 = Call(rowsK_70, V.Undef, Arr(((V)(100D)), ((V)(126D)), ((V)(158D)), ((V)(198D)), ((V)(248D)), ((V)(312D)), ((V)(393D))), k_917);
InvokeC(R_1053, "forEach", ref _ic[264], Fn((V _arrowThis1061, int _argc1054, V y_1060, V _a1057, V _a1058, V _a1059, V[] _rest1055) => {
return ((V)(lines_926.S("M0 ").V(y_1060).S("H852").Str));
}, 1, "", true));
{
double r_1062 = 0;
r_1062 = 0D;
while (true) {
if (!((r_1062 < (ToNum(GetC(R_1053, "length", ref _ic[265])) - 1D)))) break;
{
double j_1064 = 0;
j_1064 = ((-18D) + ((r_1062 % 2D) * 1.5));
while (true) {
if (!((j_1064 < 18D))) break;
lines_926.S("M").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, ((V)(j_1064)), GetIdx(R_1053, r_1062)))).S(" ").V(GetIdx(R_1053, r_1062)).S("L").V(Call(f1_12, V.Undef, Call(xb_921, V.Undef, ((V)(j_1064)), GetIdx(R_1053, (r_1062 + 1D))))).S(" ").V(GetIdx(R_1053, (r_1062 + 1D)));
if (((((((Round(j_1064) * 3D) + r_1062) % 4D) + 4D) % 4D) == 0D)) {
light_928.V(Call(quad_922, V.Undef, ((V)(j_1064)), GetIdx(R_1053, r_1062), GetIdx(R_1053, (r_1062 + 1D)), ((V)(3D))));
}
j_1064 = (j_1064 + 3D);
}
}
r_1062++;
}
}
} else {
if (SEqS(type_916, "cloud")) {
{
double n_1066 = 0;
n_1066 = 0D;
while (true) {
if (!((n_1066 < 26D))) break;
double y_1068 = 0;
double x_1069 = 0;
double s_1070 = 0;
y_1068 = (120D + ((n_1066 * 53D) % 260D));
x_1069 = (120D + ((n_1066 * 211D) % 620D));
s_1070 = H449(y_1068);
light_928.V(Add(Call(ell_14, V.Undef, ((V)(x_1069)), ((V)(y_1068)), ((V)((34D * s_1070))), ((V)((12D * s_1070)))), Call(ell_14, V.Undef, ((V)((x_1069 + (24D * s_1070)))), ((V)((y_1068 - (6D * s_1070)))), ((V)((20D * s_1070))), ((V)((10D * s_1070))))));
n_1066++;
}
}
}
}
}
}
}
}
}
}
}
return NewObj(4).Put("lines", ((V)(lines_926.Str))).Put("dark", ((V)(dark_927.Str))).Put("light", ((V)(light_928.Str))).Put("tiles", tiles_929).V;
return default;
}, 2, "floor", false);
shell_73 = Fn((V _self1071, int _argc1072, V rk_1078, V sf_1079, V lockOf_1080, V _a1077, V[] _rest1073) => {
V R_1081 = default;
V locks_1082 = default;
V kf_1083 = default;
V key_1084 = default;
V P_1085 = default;
V o_1086 = default;
V T_1087 = default;
V @out_1088 = default;
V junk_1089 = default;
V dark_1090 = default;
V Rr_1091 = default;
V doors_1092 = default;
V top_1093 = default;
V fs_1094 = default;
V fl_1095 = default;
if (_self1071.IsNullish) _self1071 = GlobalV;
R_1081 = GetK(ROOMS_31, rk_1078);
sf_1079 = (sf_1079 is var _t1096 && Truthy(_t1096) ? _t1096 : NewObj(0).V);
locks_1082 = InvokeC(GetC(R_1081, "doors", ref _ic[267]), "map", ref _ic[268], Fn((V _arrowThis1104, int _argc1097, V d_1103, V _a1100, V _a1101, V _a1102, V[] _rest1098) => {
return (Truthy(lockOf_1080) ? Call(lockOf_1080, V.Undef, GetC(d_1103, "to", ref _ic[266])) : ((V)(0D)));
}, 1, "", true));
kf_1083 = ((GetC(X_8, "BIG", ref _ic[269]) is var _t1105 && !Truthy(_t1105) ? _t1105 : GetK(GetC(X_8, "BIG", ref _ic[270]), rk_1078)) is var _t1106 && Truthy(_t1106) ? _t1106 : ((V)(1D)));
key_1084 = ((V)(JsStrBuf.Begin().V(rk_1078).S("|").V(InvokeC(InvokeC(Call(slotsOf_35, V.Undef, rk_1078), "map", ref _ic[271], Fn((V _arrowThis1114, int _argc1107, V s_1113, V _a1110, V _a1111, V _a1112, V[] _rest1108) => {
return (GetK(sf_1079, s_1113) is var _t1115 && Truthy(_t1115) ? _t1115 : GetK(DEF_28, s_1113));
}, 1, "", true)), "join", ref _ic[272], ((V)(",")))).S("|").V(InvokeC(locks_1082, "join", ref _ic[273], ((V)(",")))).S("|").V(kf_1083).S("|").V((!GetC(sf_1079, "lx", ref _ic[275]).IsNullish ? GetC(sf_1079, "lx", ref _ic[274]) : ((V)("")))).S("|").V((GetC(sf_1079, "lz", ref _ic[276]) is var _t1116 && Truthy(_t1116) ? _t1116 : ((V)(1D)))).S("|").S((Truthy((GetK(SPEC_27, GetC(sf_1079, "win", ref _ic[277])) is var _t1117 && !Truthy(_t1117) ? _t1117 : GetC(GetK(SPEC_27, GetC(sf_1079, "win", ref _ic[278])), "ir", ref _ic[279]))) ? "ir" : "")).End()));
if (Truthy(GetK(SH_72, key_1084))) {
return GetK(SH_72, key_1084);
}
P_1085 = Call(palette_37, V.Undef, rk_1078, sf_1079);
o_1086 = Arr();
T_1087 = Arr();
@out_1088 = (!(!(Truthy(GetC(R_1081, "out", ref _ic[280])))) ? V.True : V.False);
junk_1089 = ((((!(Truthy(@out_1088)) && SEqS(GetC(Call(specOf_36, V.Undef, ((V)("wall")), GetC(sf_1079, "wall", ref _ic[281])), "pat", ref _ic[282]), "peel")) && SEqS((GetC(sf_1079, "trim", ref _ic[283]) is var _t1118 && Truthy(_t1118) ? _t1118 : GetC(DEF_28, "trim", ref _ic[284])), "t_scuff")) && SEqS((GetC(sf_1079, "floor", ref _ic[285]) is var _t1119 && Truthy(_t1119) ? _t1119 : GetC(DEF_28, "floor", ref _ic[286])), "f_boards")) ? V.True : V.False);
dark_1090 = ((((!(Truthy(@out_1088)) && LtN(Call(lum_26, V.Undef, GetC(P_1085, "b0", ref _ic[287])), 0.4)) && SEqS(rk_1078, "dance")) || ((!(Truthy(@out_1088)) && SEqS(GetC(Call(specOf_36, V.Undef, ((V)("floor")), GetC(sf_1079, "floor", ref _ic[288])), "ft", ref _ic[289]), "dance")) && LtN(Call(lum_26, V.Undef, GetC(P_1085, "b0", ref _ic[290])), 0.5))) ? V.True : V.False);
Rr_1091 = NewObj(1).Put("dark", dark_1090).V;
if (Truthy(@out_1088)) {
Call(fence_45, V.Undef, o_1086, Call(specOf_36, V.Undef, ((V)("fence")), GetC(sf_1079, "fence", ref _ic[291])));
} else {
if (Truthy(junk_1089)) {
Call(rust_43, V.Undef, o_1086, P_1085);
}
}
InvokeC((GetC(R_1081, "fixed", ref _ic[292]) is var _t1128 && Truthy(_t1128) ? _t1128 : Arr()), "forEach", ref _ic[293], Fn((V _arrowThis1127, int _argc1120, V a_1126, V _a1123, V _a1124, V _a1125, V[] _rest1121) => {
return Call(@fixed_44, V.Undef, GetIdx(a_1126, 0D), a_1126, P_1085, o_1086, T_1087);
}, 1, "", true));
if (!(Truthy(@out_1088))) {
if (!GetC(R_1081, "winX", ref _ic[294]).IsNullish) {
Call(window__40, V.Undef, o_1086, GetC(R_1081, "winX", ref _ic[295]), Call(specOf_36, V.Undef, ((V)("win")), GetC(sf_1079, "win", ref _ic[296])));
}
if (!GetC(R_1081, "artX", ref _ic[297]).IsNullish) {
Call(art_42, V.Undef, o_1086, GetC(R_1081, "artX", ref _ic[298]), Call(specOf_36, V.Undef, ((V)("art")), GetC(sf_1079, "art", ref _ic[299])), T_1087);
}
}
doors_1092 = Arr();
top_1093 = Arr();
if (Truthy(@out_1088)) {
Call(ylights_47, V.Undef, top_1093, Call(specOf_36, V.Undef, ((V)("ylight")), GetC(sf_1079, "ylight", ref _ic[300])));
} else {
V LX_1129 = default;
V LS_1130 = default;
V lz_1131 = default;
V n0_1132 = default;
LX_1129 = ((!GetC(R_1081, "lightX", ref _ic[303]).IsNullish && !GetC(sf_1079, "lx", ref _ic[304]).IsNullish) ? ((V)(ToNum(GetC(sf_1079, "lx", ref _ic[301])))) : GetC(R_1081, "lightX", ref _ic[302]));
LS_1130 = Call(specOf_36, V.Undef, ((V)("light")), GetC(sf_1079, "light", ref _ic[305]));
lz_1131 = (((V)(ToNum(GetC(sf_1079, "lz", ref _ic[306])))) is var _t1133 && Truthy(_t1133) ? _t1133 : ((V)(1D)));
if ((!LX_1129.IsNullish && !SEqS(GetC(LS_1130, "k", ref _ic[307]), "none"))) {
InvokeC(top_1093, "push", ref _ic[308], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(LX_1129).S(" -72V4").End())), ((V)("none")), ((V)("#7a6a58")), ((V)(1.6))));
}
n0_1132 = GetC(top_1093, "length", ref _ic[309]);
Call(light_41, V.Undef, top_1093, LX_1129, LS_1130);
if ((!SEqN(lz_1131, 1D) && !LX_1129.IsNullish)) {
{
V i_1134 = default;
i_1134 = n0_1132;
while (true) {
if (!(Lt(i_1134, GetC(top_1093, "length", ref _ic[310])))) break;
Set(GetK(top_1093, i_1134), "tf", ((V)(JsStrBuf.Begin().S("matrix(").V(lz_1131).S(" 0 0 ").V(lz_1131).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(LX_1129) * (1D - ToNum(lz_1131))))))).S(" 0)").End())));
PostInc(ref i_1134, 1D);
}
}
}
}
fs_1094 = (Truthy(@out_1088) ? Call(specOf_36, V.Undef, ((V)("ground")), GetC(sf_1079, "ground", ref _ic[311])) : Call(specOf_36, V.Undef, ((V)("floor")), GetC(sf_1079, "floor", ref _ic[312])));
fl_1095 = Call(floor_71, V.Undef, GetC(fs_1094, "ft", ref _ic[313]), kf_1083);
SetK(SH_72, key_1084, NewObj(12).Put("P", P_1085).Put("decor", InvokeC(InvokeC(o_1086, "concat", ref _ic[315], top_1093), "map", ref _ic[316], Fn((V _arrowThis1143, int _argc1136, V p_1142, V _a1139, V _a1140, V _a1141, V[] _rest1137) => {
return (GetC(p_1142, "tf", ref _ic[314]).IsNullish ? Object_assign(p_1142, NewObj(1).Put("tf", ((V)(""))).V) : p_1142);
}, 1, "", true))).Put("texts", T_1087).Put("doors", doors_1092).Put("floor", fl_1095).Put("fop", GetC(fs_1094, "op", ref _ic[317])).Put("wall", (Truthy(@out_1088) ? ((V)("siding")) : GetC(Call(specOf_36, V.Undef, ((V)("wall")), GetC(sf_1079, "wall", ref _ic[318])), "pat", ref _ic[319]))).Put("out", @out_1088).Put("dark", dark_1090).Put("rusty", junk_1089).Put("name", GetC(R_1081, "name", ref _ic[320])).Put("light", (Truthy(@out_1088) ? V.Null : GetC(Call(specOf_36, V.Undef, ((V)("light")), GetC(sf_1079, "light", ref _ic[321])), "k", ref _ic[322]))).V);
return GetK(SH_72, key_1084);
return default;
}, 3, "shell", false);
swatch_75 = Fn((V _self1144, int _argc1145, V id_1151, V _a1148, V _a1149, V _a1150, V[] _rest1146) => {
V M_1152 = default;
V S_1153 = default;
V o_1154 = default;
V T_1155 = default;
V sl_1156 = default;
if (_self1144.IsNullish) _self1144 = GlobalV;
M_1152 = GetK(GetC(X_8, "SURF", ref _ic[323]), id_1151);
S_1153 = GetK(SPEC_27, id_1151);
if ((!(Truthy(M_1152)) || !(Truthy(S_1153)))) {
return NewObj(2).Put("vb", ((V)("0 0 80 56"))).Put("polys", Arr()).V;
}
o_1154 = Arr();
T_1155 = Arr();
sl_1156 = GetC(M_1152, "arch", ref _ic[324]);
if (SEqS(sl_1156, "wall")) {
InvokeC(o_1154, "push", ref _ic[326], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(56D)), ((V)(6D))), GetC(S_1153, "b0", ref _ic[325])));
InvokeC(Call((GetK(MOTIF_74, GetC(S_1153, "pat", ref _ic[329])) is var _t1172 && Truthy(_t1172) ? _t1172 : Fn((V _arrowThis1171, int _argc1165, V _a1167, V _a1168, V _a1169, V _a1170, V[] _rest1166) => {
return Arr();
}, 0, "", true)), V.Undef, GetC(S_1153, "pc", ref _ic[328])), "forEach", ref _ic[330], Fn((V _arrowThis1164, int _argc1157, V p_1163, V _a1160, V _a1161, V _a1162, V[] _rest1158) => {
return InvokeC(o_1154, "push", ref _ic[327], p_1163);
}, 1, "", true));
InvokeC(o_1154, "push", ref _ic[331], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(80D)), ((V)(16D)), ((V)(0D))), ((V)("#d8cbb4")), ((V)(0D)), ((V)(0D)), ((V)(0D))));
return NewObj(2).Put("vb", ((V)("0 0 80 56"))).Put("polys", o_1154).V;
}
if (SEqS(sl_1156, "trim")) {
InvokeC(o_1154, "push", ref _ic[334], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(56D)), ((V)(6D))), ((V)("#efe6d6"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(80D)), ((V)(30D)), ((V)(0D))), GetC(S_1153, "w0", ref _ic[332])), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(80D)), ((V)(4D)), ((V)(0D))), GetC(S_1153, "trim", ref _ic[333])));
return NewObj(2).Put("vb", ((V)("0 0 80 56"))).Put("polys", o_1154).V;
}
if ((SEqS(sl_1156, "floor") || SEqS(sl_1156, "ground"))) {
V P_1173 = default;
V L_1174 = default;
P_1173 = NewObj(1).Put("f1", GetC(S_1153, "f1", ref _ic[335])).V;
InvokeC(o_1154, "push", ref _ic[337], Call(pd_20, V.Undef, ((V)("M14 0H66L80 56H0Z")), GetC(S_1153, "f1", ref _ic[336])));
L_1174 = (GetK(NewObj(14).Put("wood", ((V)("M22 0L14 56M34 0L30 56M46 0L50 56M58 0L66 56"))).Put("boards", ((V)("M28 0L22 56M52 0L58 56"))).Put("checker", ((V)(""))).Put("dance", ((V)(""))).Put("tile", ((V)("M28 0L24 56M40 0V56M52 0L56 56M0 28H80"))).Put("lino", ((V)("M40 0V56M0 26H80"))).Put("marble", ((V)("M40 0V56M0 26H80M10 40q14 -6 24 2"))).Put("herring", ((V)("M20 6l10 10l10 -10l10 10l10 -10M16 26l10 10l10 -10l10 10l10 -10M12 46l10 10l10 -10l10 10l10 -10"))).Put("wafer", ((V)("M14 0L40 56M40 0L66 56M66 0L40 56M40 0L14 56"))).Put("ballroom", ((V)(""))).Put("grass", ((V)("M20 30l-2 -5M24 30l1 -6M50 18l-2 -5M54 18l1 -6M40 46l-2 -5M44 46l1 -6"))).Put("patchy", ((V)("M20 30l-2 -5M24 30l1 -6M56 40l-2 -5"))).Put("patio", ((V)("M0 18H80M0 38H80M30 0V18M54 18V38M24 38V56"))).Put("cloud", ((V)(""))).V, GetC(S_1153, "ft", ref _ic[338])) is var _t1175 && Truthy(_t1175) ? _t1175 : ((V)("")));
if ((SEqS(GetC(S_1153, "ft", ref _ic[339]), "checker") || SEqS(GetC(S_1153, "ft", ref _ic[340]), "dance"))) {
InvokeC(Arr(Arr(((V)(14D)), ((V)(0D))), Arr(((V)(40D)), ((V)(14D))), Arr(((V)(14D)), ((V)(28D))), Arr(((V)(40D)), ((V)(42D))), Arr(((V)(66D)), ((V)(28D)))), "forEach", ref _ic[346], Fn((V _arrowThis1188, int _argc1176, V _a1178, V i_1182, V _a1180, V _a1181, V[] _rest1177) => {
V x_1185 = default;
V y_1187 = default;
{ V _t1183 = ListOf(_a1178);
{ V _t1184 = GetIdx(_t1183, 0D);
x_1185 = _t1184; }
{ V _t1186 = GetIdx(_t1183, 1D);
y_1187 = _t1186; }
}
return InvokeC(o_1154, "push", ref _ic[345], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_1185) - 4D))), y_1187, ((V)(22D)), ((V)(14D)), ((V)(0D))), (SEqS(GetC(S_1153, "ft", ref _ic[343]), "dance") ? GetK(GetC(K_9, "NEON", ref _ic[341]), i_1182) : GetC(S_1153, "fd", ref _ic[342])), ((V)(0D)), ((V)(0D)), ((V)((SEqS(GetC(S_1153, "ft", ref _ic[344]), "dance") ? 0.9 : 0.85)))));
}, 2, "", true));
}
if (SEqS(GetC(S_1153, "ft", ref _ic[347]), "ballroom")) {
InvokeC(Arr(Arr(((V)(24D)), ((V)(14D))), Arr(((V)(52D)), ((V)(30D))), Arr(((V)(34D)), ((V)(44D))), Arr(((V)(62D)), ((V)(12D)))), "forEach", ref _ic[350], Fn((V _arrowThis1200, int _argc1189, V _a1191, V _a1192, V _a1193, V _a1194, V[] _rest1190) => {
V x_1197 = default;
V y_1199 = default;
{ V _t1195 = ListOf(_a1191);
{ V _t1196 = GetIdx(_t1195, 0D);
x_1197 = _t1196; }
{ V _t1198 = GetIdx(_t1195, 1D);
y_1199 = _t1198; }
}
return InvokeC(o_1154, "push", ref _ic[349], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_1197, y_1199, ((V)(2.4))), GetC(S_1153, "fli", ref _ic[348])));
}, 1, "", true));
}
if (SEqS(GetC(S_1153, "ft", ref _ic[351]), "patchy")) {
InvokeC(o_1154, "push", ref _ic[353], Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(50D)), ((V)(36D)), ((V)(14D)), ((V)(6D))), GetC(S_1153, "fd", ref _ic[352]), ((V)(0D)), ((V)(0D)), ((V)(0.8))));
}
if (SEqS(GetC(S_1153, "ft", ref _ic[354]), "cloud")) {
InvokeC(o_1154, "push", ref _ic[355], Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(30D)), ((V)(22D)), ((V)(14D)), ((V)(6D))), WH_16), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(52D)), ((V)(40D)), ((V)(16D)), ((V)(6D))), WH_16));
}
if (Truthy(L_1174)) {
InvokeC(o_1154, "push", ref _ic[357], Call(pd_20, V.Undef, L_1174, ((V)("none")), GetC(S_1153, "fl", ref _ic[356]), ((V)(1.4))));
}
return NewObj(2).Put("vb", ((V)("0 0 80 56"))).Put("polys", o_1154).V;
}
if (SEqS(sl_1156, "win")) {
Call(window__40, V.Undef, o_1154, ((V)(0D)), S_1153);
return NewObj(2).Put("vb", ((V)("-56 -12 112 92"))).Put("polys", o_1154).V;
}
if (SEqS(sl_1156, "light")) {
if (SEqS(GetC(S_1153, "k", ref _ic[358]), "none")) {
return NewObj(2).Put("vb", ((V)("0 0 80 56"))).Put("polys", Arr()).V;
}
Call(light_41, V.Undef, o_1154, ((V)(0D)), S_1153, ((V)(1D)));
return NewObj(2).Put("vb", ((V)(((SEqS(GetC(S_1153, "k", ref _ic[359]), "laser") || SEqS(GetC(S_1153, "k", ref _ic[360]), "truss")) ? "-50 -4 100 70" : "-46 -4 92 64")))).Put("polys", o_1154).V;
}
if (SEqS(sl_1156, "art")) {
Call(art_42, V.Undef, o_1154, ((V)(0D)), S_1153, T_1155);
return NewObj(2).Put("vb", ((V)("-40 6 80 62"))).Put("polys", o_1154).V;
}
if (SEqS(sl_1156, "door")) {
V P_1201 = default;
P_1201 = NewObj(3).Put("door", GetC(S_1153, "c", ref _ic[361])).Put("doorL", GetC(S_1153, "cl", ref _ic[362])).Put("trim", CR_15).V;
Call(door_54, V.Undef, NewObj(4).Put("s", ((V)("B"))).Put("x", ((V)(0D))).Put("to", ((V)("living"))).Put("k", ((V)("door"))).V, P_1201, o_1154, Arr(), NewObj(0).V, S_1153, ((V)(0D)), ((V)(1D)));
return NewObj(2).Put("vb", ((V)("-40 16 80 86"))).Put("polys", o_1154).V;
}
if (SEqS(sl_1156, "fence")) {
V c_1202 = default;
V d_1203 = default;
c_1202 = GetC(S_1153, "c", ref _ic[363]);
d_1203 = Call(shade_11, V.Undef, c_1202, ((V)(0.75)));
{
double i_1204 = 0;
i_1204 = 0D;
while (true) {
if (!((i_1204 < 5D))) break;
double x_1206 = 0;
double h_1207 = 0;
double tilt_1208 = 0;
x_1206 = (6D + (i_1204 * 15D));
h_1207 = (SEqS(GetC(S_1153, "k", ref _ic[365]), "gold") ? 46D : (SEqS(GetC(S_1153, "k", ref _ic[364]), "slat") ? 44D : 38D));
tilt_1208 = ((SEqS(GetC(S_1153, "k", ref _ic[366]), "broken") && (i_1204 == 2D)) ? 8D : 0D);
if ((SEqS(GetC(S_1153, "k", ref _ic[367]), "broken") && (i_1204 == 3D))) {
goto _cont1205;
}
InvokeC(o_1154, "push", ref _ic[369], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(x_1206).S(" 56V").N(((56D - h_1207) + tilt_1208)).S("L").N((x_1206 + 6D)).S(" ").N((((56D - h_1207) - (SEqS(GetC(S_1153, "k", ref _ic[368]), "slat") ? 0D : 7D)) + tilt_1208)).S("L").N((x_1206 + 12D)).S(" ").N(((56D - h_1207) + tilt_1208)).S("V56Z").End())), c_1202, d_1203, ((V)(1.2))));
if (SEqS(GetC(S_1153, "k", ref _ic[370]), "cane")) {
InvokeC(o_1154, "push", ref _ic[371], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((x_1206 + 1D)).S(" 30l10 -4M").N((x_1206 + 1D)).S(" 42l10 -4").End())), ((V)("none")), ((V)("#e2554a")), ((V)(3D))));
}
if (SEqS(GetC(S_1153, "k", ref _ic[372]), "gold")) {
InvokeC(o_1154, "push", ref _ic[373], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((x_1206 + 6D))), ((V)(6D)), ((V)(3D))), ((V)("url(#hsGold)"))));
}
_cont1205: ;
i_1204++;
}
}
return NewObj(2).Put("vb", ((V)("0 0 80 56"))).Put("polys", o_1154).V;
}
if ((SEqS(sl_1156, "ylight") && !SEqS(GetC(S_1153, "k", ref _ic[374]), "string"))) {
if (SEqS(GetC(S_1153, "k", ref _ic[375]), "none")) {
return NewObj(2).Put("vb", ((V)("0 0 80 56"))).Put("polys", Arr()).V;
}
Call(ylights_47, V.Undef, o_1154, S_1153);
return NewObj(2).Put("vb", ((V)((SEqS(GetC(S_1153, "k", ref _ic[376]), "torch") ? "0 40 200 140" : "230 -4 300 110")))).Put("polys", o_1154).V;
}
if (SEqS(sl_1156, "ylight")) {
if (SEqS(GetC(S_1153, "k", ref _ic[377]), "none")) {
return NewObj(2).Put("vb", ((V)("0 0 80 56"))).Put("polys", Arr()).V;
}
InvokeC(o_1154, "push", ref _ic[378], Call(pd_20, V.Undef, ((V)("M0 10Q40 40 80 10")), ((V)("none")), ((V)("#5a4a40")), ((V)(1.6))));
InvokeC(Arr(((V)("#ff9d4a")), ((V)("#ffd66b")), ((V)("#a6f06a")), ((V)("#6ac8ff")), ((V)("#8f7bff"))), "forEach", ref _ic[380], Fn((V _arrowThis1217, int _argc1209, V c_1215, V i_1216, V _a1213, V _a1214, V[] _rest1210) => {
double t_1218 = 0;
double x_1219 = 0;
double y_1220 = 0;
t_1218 = (ToNum(Add(i_1216, ((V)(0.5)))) / 5D);
x_1219 = (t_1218 * 80D);
y_1220 = ((10D + ((((30D * 4D) * t_1218) * (1D - t_1218)) * 0.5)) + 6D);
InvokeC(o_1154, "push", ref _ic[379], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(x_1219)), ((V)(y_1220)), ((V)(8D))), c_1215, ((V)(0D)), ((V)(0D)), ((V)(0.3))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(x_1219)), ((V)(y_1220)), ((V)(4D)), ((V)(5.5))), c_1215));
return default;
}, 2, "", true));
return NewObj(2).Put("vb", ((V)("0 0 80 56"))).Put("polys", o_1154).V;
}
return NewObj(2).Put("vb", ((V)("0 0 80 56"))).Put("polys", Arr()).V;
return default;
}, 1, "swatch", false);
X_8 = GetC(G("window"), "House3D", ref _ic[381]);
if (!(Truthy(((X_8 is var _t1221 && !Truthy(_t1221) ? _t1221 : GetC(X_8, "K", ref _ic[382])) is var _t1222 && !Truthy(_t1222) ? _t1222 : GetC(X_8, "CAT", ref _ic[383]))))) {
Call(G("setTimeout"), V.Undef, boot_1223.v, ((V)(20D)));
return default;
}
if (Truthy(GetC(X_8, "SPEC", ref _ic[384]))) {
return default;
}
K_9 = GetC(X_8, "K", ref _ic[385]);
{ V _t1224 = K_9;
if (_t1224.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1224));
{ V _t1225 = Get(_t1224, "mix");
mix_10 = _t1225; }
{ V _t1226 = Get(_t1224, "shade");
shade_11 = _t1226; }
{ V _t1227 = Get(_t1224, "f1");
f1_12 = _t1227; }
{ V _t1228 = Get(_t1224, "circ");
circ_13 = _t1228; }
{ V _t1229 = Get(_t1224, "ell");
ell_14 = _t1229; } }
CR_15 = ((V)("#fffaf1"));
WH_16 = ((V)("#ffffff"));
GOLD_17 = ((V)("#e2b14a"));
VW_18 = 852D;
FY0_19 = GetC(X_8, "FY0", ref _ic[386]);
pd_20 = Fn((V _arrowThis1241, int _argc1230, V d_1236, V f_1237, V s_1238, V w_1239, V[] _rest1231) => {
V o_1240 = default;
o_1240 = (_argc1230 > 4 ? _rest1231[0] : V.Undef);
return NewObj(5).Put("d", d_1236).Put("f", f_1237).Put("s", (s_1238 is var _t1242 && Truthy(_t1242) ? _t1242 : ((V)("none")))).Put("w", (w_1239 is var _t1243 && Truthy(_t1243) ? _t1243 : ((V)(0D)))).Put("o", (o_1240.IsNullish ? ((V)(1D)) : o_1240)).V;
}, 5, "", true);
rr_21 = Fn((V _arrowThis1255, int _argc1244, V x_1250, V y_1251, V w_1252, V h_1253, V[] _rest1245) => {
V r_1254 = default;
r_1254 = (_argc1244 > 4 ? _rest1245[0] : V.Undef);
r_1254 = ((V)(Min(ToNum(r_1254), (ToNum(w_1252) / 2D), (ToNum(h_1253) / 2D))));
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Add(x_1250, r_1254))).S(" ").V(Call(f1_12, V.Undef, y_1251)).S("H").V(Call(f1_12, V.Undef, ((V)((ToNum(Add(x_1250, w_1252)) - ToNum(r_1254)))))).S("A").V(r_1254).S(" ").V(r_1254).S(" 0 0 1 ").V(Call(f1_12, V.Undef, Add(x_1250, w_1252))).S(" ").V(Call(f1_12, V.Undef, Add(y_1251, r_1254))).S("V").V(Call(f1_12, V.Undef, ((V)((ToNum(Add(y_1251, h_1253)) - ToNum(r_1254)))))).S("A").V(r_1254).S(" ").V(r_1254).S(" 0 0 1 ").V(Call(f1_12, V.Undef, ((V)((ToNum(Add(x_1250, w_1252)) - ToNum(r_1254)))))).S(" ").V(Call(f1_12, V.Undef, Add(y_1251, h_1253))).S("H").V(Call(f1_12, V.Undef, Add(x_1250, r_1254))).S("A").V(r_1254).S(" ").V(r_1254).S(" 0 0 1 ").V(Call(f1_12, V.Undef, x_1250)).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(Add(y_1251, h_1253)) - ToNum(r_1254)))))).S("V").V(Call(f1_12, V.Undef, Add(y_1251, r_1254))).S("A").V(r_1254).S(" ").V(r_1254).S(" 0 0 1 ").V(Call(f1_12, V.Undef, Add(x_1250, r_1254))).S(" ").V(Call(f1_12, V.Undef, y_1251)).S("Z").End()));
return default;
}, 5, "", true);
BL_22 = 100D;
BR_23 = 752D;
WY_24 = Fn((V _arrowThis1262, int _argc1256, V y_450, V _a1259, V _a1260, V _a1261, V[] _rest1257) => {
return ((V)(((652D + (1.235 * (ToNum(y_450) - 100D))) / 652D)));
}, 1, "", true);
sideB_25 = FnTup((V _arrowThis1271, int _argc1263, V s_1269, V t_1270, V _a1267, V _a1268, V[] _rest1264) => {
return (SEqS(s_1269, "L") ? new Tup(((V)((BL_22 - (BL_22 * ToNum(t_1270))))), ((V)((100D + (162D * ToNum(t_1270)))))) : new Tup(((V)((BR_23 + ((852D - BR_23) * ToNum(t_1270))))), ((V)((100D + (162D * ToNum(t_1270)))))));
}, 2, "", true);
lum_26 = Fn((V _arrowThis1279, int _argc1272, V h_1278, V _a1275, V _a1276, V _a1277, V[] _rest1273) => {
double c_1280 = 0;
c_1280 = ParseInt(InvokeC(h_1278, "slice", ref _ic[387], ((V)(1D))), ((V)(16D)));
return ((V)(((((((double)(ToInt32(((double)(ToInt32(c_1280) >> (int)(ToUint32(16D) & 31)))) & ToInt32(255D))) * 0.3) + (((double)(ToInt32(((double)(ToInt32(c_1280) >> (int)(ToUint32(8D) & 31)))) & ToInt32(255D))) * 0.59)) + (((double)(ToInt32(c_1280) & ToInt32(255D))) * 0.11)) / 255D)));
return default;
}, 1, "", true);
SPEC_27 = NewObj(70).Put("w_peel", NewObj(4).Put("pat", ((V)("peel"))).Put("b0", ((V)("#d9c9ae"))).Put("b1", ((V)("#e6d9c2"))).Put("pc", ((V)("#c2ab88"))).V).Put("w_plaster", NewObj(4).Put("pat", ((V)("plaster"))).Put("b0", ((V)("#e8dcc6"))).Put("b1", ((V)("#f1e8d6"))).Put("pc", ((V)("#d8c8aa"))).V).Put("w_daisy", NewObj(4).Put("pat", ((V)("daisy"))).Put("b0", ((V)("#f3ecd2"))).Put("b1", ((V)("#faf4e2"))).Put("pc", ((V)("#e8c860"))).V).Put("w_tile", NewObj(4).Put("pat", ((V)("tile"))).Put("b0", ((V)("#d7ecf3"))).Put("b1", ((V)("#e8f5f9"))).Put("pc", ((V)("#bcdbe6"))).V).Put("w_burst", NewObj(4).Put("pat", ((V)("burst"))).Put("b0", ((V)("#bfe8e0"))).Put("b1", ((V)("#d8f3ee"))).Put("pc", ((V)("#ffffff"))).V).Put("w_linen", NewObj(4).Put("pat", ((V)("linen"))).Put("b0", ((V)("#e6e3dc"))).Put("b1", ((V)("#efede8"))).Put("pc", ((V)("#d4d0c6"))).V).Put("w_candy", NewObj(4).Put("pat", ((V)("candy"))).Put("b0", ((V)("#e6ddff"))).Put("b1", ((V)("#f1ebff"))).Put("pc", ((V)("#fff4c0"))).V).Put("w_damask", NewObj(4).Put("pat", ((V)("damask"))).Put("b0", ((V)("#efe2c4"))).Put("b1", ((V)("#f6ebd3"))).Put("pc", ((V)("#d4ad5a"))).V).Put("f_boards", NewObj(8).Put("ft", ((V)("boards"))).Put("f0", ((V)("#a88a66"))).Put("f1", ((V)("#b89a74"))).Put("f2", ((V)("#c4a882"))).Put("fl", ((V)("#7d6248"))).Put("fd", ((V)("#5e4632"))).Put("fli", ((V)("#cbb08a"))).Put("op", Arr(((V)(0.55)), ((V)(0.18)), ((V)(0.7)))).V).Put("f_lino", NewObj(8).Put("ft", ((V)("lino"))).Put("f0", ((V)("#cfc6a8"))).Put("f1", ((V)("#ddd5ba"))).Put("f2", ((V)("#e8e1ca"))).Put("fl", ((V)("#b5aa8a"))).Put("fd", ((V)("#c2b896"))).Put("fli", ((V)("#efe9d6"))).Put("op", Arr(((V)(0.4)), ((V)(0.4)), ((V)(0.5)))).V).Put("f_oak", NewObj(8).Put("ft", ((V)("wood"))).Put("f0", ((V)("#c98d52"))).Put("f1", ((V)("#e0a96e"))).Put("f2", ((V)("#f0c590"))).Put("fl", ((V)("#a86b36"))).Put("fd", ((V)("#b87a40"))).Put("fli", ((V)("#fff2d8"))).Put("op", Arr(((V)(0.22)), ((V)(0.18)), ((V)(0.42)))).V).Put("f_check", NewObj(8).Put("ft", ((V)("checker"))).Put("f0", ((V)("#f3efe6"))).Put("f1", ((V)("#f8f5ee"))).Put("f2", ((V)("#ffffff"))).Put("fl", ((V)("#d8d0c0"))).Put("fd", ((V)("#3d4048"))).Put("fli", ((V)("#ffffff"))).Put("op", Arr(((V)(0.8)), ((V)(0D)), ((V)(0.2)))).V).Put("f_lightup", NewObj(8).Put("ft", ((V)("dance"))).Put("f0", ((V)("#1c1f4d"))).Put("f1", ((V)("#22265a"))).Put("f2", ((V)("#292e68"))).Put("fl", ((V)("#3d4596"))).Put("fd", ((V)("#2a2e66"))).Put("fli", ((V)("#2a2e66"))).Put("op", Arr(((V)(0D)), ((V)(0D)), ((V)(0.6)))).V).Put("f_herring", NewObj(8).Put("ft", ((V)("herring"))).Put("f0", ((V)("#d6b98e"))).Put("f1", ((V)("#e2c79e"))).Put("f2", ((V)("#ecd5b0"))).Put("fl", ((V)("#b8956a"))).Put("fd", ((V)("#c9a87c"))).Put("fli", ((V)("#f4e2c4"))).Put("op", Arr(((V)(0.3)), ((V)(0.3)), ((V)(0.55)))).V).Put("f_wafer", NewObj(8).Put("ft", ((V)("wafer"))).Put("f0", ((V)("#e8c88e"))).Put("f1", ((V)("#f0d6a2"))).Put("f2", ((V)("#f6e2b8"))).Put("fl", ((V)("#c9a466"))).Put("fd", ((V)("#ddb878"))).Put("fli", ((V)("#fbeecf"))).Put("op", Arr(((V)(0.3)), ((V)(0.3)), ((V)(0.7)))).V).Put("f_marble", NewObj(8).Put("ft", ((V)("marble"))).Put("f0", ((V)("#e8e4dc"))).Put("f1", ((V)("#f2efe8"))).Put("f2", ((V)("#faf8f3"))).Put("fl", ((V)("#cfc8bb"))).Put("fd", ((V)("#ddd6c8"))).Put("fli", ((V)("#ffffff"))).Put("op", Arr(((V)(0.3)), ((V)(0.5)), ((V)(0.6)))).V).Put("f_ballroom", NewObj(8).Put("ft", ((V)("ballroom"))).Put("f0", ((V)("#5e1a26"))).Put("f1", ((V)("#6e2230"))).Put("f2", ((V)("#7f2a3a"))).Put("fl", ((V)("#c9963f"))).Put("fd", ((V)("#521620"))).Put("fli", ((V)("#ffe2a0"))).Put("op", Arr(((V)(0.5)), ((V)(0.9)), ((V)(0.45)))).V).Put("g_patchy", NewObj(8).Put("ft", ((V)("patchy"))).Put("f0", ((V)("#a3b46a"))).Put("f1", ((V)("#b2c27a"))).Put("f2", ((V)("#bccb86"))).Put("fl", ((V)("#7d8c48"))).Put("fd", ((V)("#a88a5c"))).Put("fli", ((V)("#c8d696"))).Put("op", Arr(((V)(0.75)), ((V)(0.3)), ((V)(0.55)))).V).Put("g_clover", NewObj(8).Put("ft", ((V)("grass"))).Put("f0", ((V)("#7fbd5e"))).Put("f1", ((V)("#93cf70"))).Put("f2", ((V)("#a5dc84"))).Put("fl", ((V)("#6fae50"))).Put("fd", ((V)("#86c466"))).Put("fli", ((V)("#b2e494"))).Put("op", Arr(((V)(0D)), ((V)(0.22)), ((V)(0.5)))).V).Put("g_patio", NewObj(8).Put("ft", ((V)("patio"))).Put("f0", ((V)("#cfc8bb"))).Put("f1", ((V)("#dcd6ca"))).Put("f2", ((V)("#e6e1d6"))).Put("fl", ((V)("#aea594"))).Put("fd", ((V)("#c2baa8"))).Put("fli", ((V)("#efebe2"))).Put("op", Arr(((V)(0.3)), ((V)(0.3)), ((V)(0.7)))).V).Put("g_mint", NewObj(8).Put("ft", ((V)("grass"))).Put("f0", ((V)("#9fe0c4"))).Put("f1", ((V)("#b4ead2"))).Put("f2", ((V)("#c6f1de"))).Put("fl", ((V)("#7cc9a8"))).Put("fd", ((V)("#a0dcc0"))).Put("fli", ((V)("#fff4c0"))).Put("op", Arr(((V)(0D)), ((V)(0.3)), ((V)(0.5)))).V).Put("g_cloud", NewObj(8).Put("ft", ((V)("cloud"))).Put("f0", ((V)("#dfeefa"))).Put("f1", ((V)("#eaf4fc"))).Put("f2", ((V)("#f6fbff"))).Put("fl", ((V)("#bcd8ee"))).Put("fd", ((V)("#cfe4f4"))).Put("fli", ((V)("#ffffff"))).Put("op", Arr(((V)(0D)), ((V)(0.9)), ((V)(0.4)))).V).Put("t_scuff", NewObj(3).Put("w0", ((V)("#b9ab92"))).Put("w1", ((V)("#a99a80"))).Put("trim", ((V)("#d9cdb5"))).V).Put("t_ging", NewObj(3).Put("w0", ((V)("#e3946a"))).Put("w1", ((V)("#d4845a"))).Put("trim", ((V)("#fffaf1"))).V).Put("t_pastel", NewObj(3).Put("w0", ((V)("#bfe3d4"))).Put("w1", ((V)("#a3d3c0"))).Put("trim", ((V)("#fffaf1"))).V).Put("t_stripe", NewObj(3).Put("w0", ((V)("#e2554a"))).Put("w1", ((V)("#c9443a"))).Put("trim", ((V)("#fffaf1"))).V).Put("t_min", NewObj(3).Put("w0", ((V)("#3e4046"))).Put("w1", ((V)("#34363b"))).Put("trim", ((V)("#f1eee8"))).V).Put("t_frost", NewObj(3).Put("w0", ((V)("#fff1a0"))).Put("w1", ((V)("#f3e48a"))).Put("trim", ((V)("#ffffff"))).V).Put("t_gold", NewObj(3).Put("w0", ((V)("#7f2030"))).Put("w1", ((V)("#6a1a28"))).Put("trim", ((V)("#e2b14a"))).V).Put("win_crack", NewObj(2).Put("k", ((V)("crack"))).Put("fr", ((V)("#cbbfa6"))).V).Put("win_oil", NewObj(3).Put("k", ((V)("curt"))).Put("fr", ((V)("#e8dcc6"))).Put("cu", ((V)("#c9a85a"))).V).Put("win_lace", NewObj(3).Put("k", ((V)("lace"))).Put("fr", CR_15).Put("cu", WH_16).V).Put("win_flower", NewObj(3).Put("k", ((V)("flower"))).Put("fr", CR_15).Put("cu", ((V)("#e3946a"))).V).Put("win_port", NewObj(2).Put("k", ((V)("port"))).Put("fr", ((V)("#d5dde2"))).V).Put("win_big", NewObj(2).Put("k", ((V)("big"))).Put("fr", ((V)("#2c2d31"))).V).Put("win_bonbon", NewObj(2).Put("k", ((V)("bonbon"))).Put("fr", ((V)("#cdb8f5"))).V).Put("win_arch", NewObj(3).Put("k", ((V)("arch"))).Put("fr", GOLD_17).Put("cu", ((V)("#7a1e2c"))).V).Put("l_none", NewObj(1).Put("k", ((V)("none"))).V).Put("l_bulb", NewObj(1).Put("k", ((V)("bulb"))).V).Put("l_jar", NewObj(1).Put("k", ((V)("jar"))).V).Put("l_wicker", NewObj(1).Put("k", ((V)("wicker"))).V).Put("l_neon", NewObj(1).Put("k", ((V)("neon"))).V).Put("l_disco", NewObj(1).Put("k", ((V)("disco"))).V).Put("l_globe", NewObj(1).Put("k", ((V)("globe"))).V).Put("l_sprinkle", NewObj(1).Put("k", ((V)("sprinkle"))).V).Put("l_chand", NewObj(1).Put("k", ((V)("chand"))).V).Put("a_none", NewObj(1).Put("k", ((V)("none"))).V).Put("a_cards", NewObj(1).Put("k", ((V)("cards"))).V).Put("a_map", NewObj(1).Put("k", ((V)("map"))).V).Put("a_flowers", NewObj(1).Put("k", ((V)("flowers"))).V).Put("a_clock", NewObj(1).Put("k", ((V)("clock"))).V).Put("a_records", NewObj(1).Put("k", ((V)("records"))).V).Put("a_canvas", NewObj(1).Put("k", ((V)("canvas"))).V).Put("a_rainbow", NewObj(1).Put("k", ((V)("rainbow"))).V).Put("a_portrait", NewObj(1).Put("k", ((V)("portrait"))).V).Put("d_scuff", NewObj(3).Put("k", ((V)("scuff"))).Put("c", ((V)("#a89478"))).Put("cl", ((V)("#bfae90"))).V).Put("d_plank", NewObj(3).Put("k", ((V)("plank"))).Put("c", ((V)("#b08a5e"))).Put("cl", ((V)("#c9a576"))).V).Put("d_arch", NewObj(3).Put("k", ((V)("arch"))).Put("c", ((V)("#9ab886"))).Put("cl", ((V)("#c4d8b2"))).V).Put("d_jet", NewObj(3).Put("k", ((V)("jet"))).Put("c", ((V)("#5cc8c0"))).Put("cl", ((V)("#bfeee8"))).V).Put("d_flush", NewObj(3).Put("k", ((V)("flush"))).Put("c", ((V)("#e9e5dc"))).Put("cl", ((V)("#f6f4ef"))).V).Put("d_ginger", NewObj(3).Put("k", ((V)("ginger"))).Put("c", ((V)("#c98d52"))).Put("cl", ((V)("#fffaf1"))).V).Put("d_palace", NewObj(3).Put("k", ((V)("palace"))).Put("c", ((V)("#f3ead6"))).Put("cl", ((V)("#e2b14a"))).V).Put("y_broken", NewObj(2).Put("k", ((V)("broken"))).Put("c", ((V)("#c9b896"))).V).Put("y_picket", NewObj(2).Put("k", ((V)("picket"))).Put("c", CR_15).V).Put("y_slat", NewObj(2).Put("k", ((V)("slat"))).Put("c", ((V)("#9a7550"))).V).Put("y_cane", NewObj(2).Put("k", ((V)("cane"))).Put("c", WH_16).V).Put("y_gold", NewObj(2).Put("k", ((V)("gold"))).Put("c", GOLD_17).V).Put("y_hedge", NewObj(2).Put("k", ((V)("hedge"))).Put("c", CR_15).V).Put("yl_none", NewObj(1).Put("k", ((V)("none"))).V).Put("yl_tiki", NewObj(1).Put("k", ((V)("string"))).V).V;
DEF_28 = NewObj(10).Put("wall", ((V)("w_peel"))).Put("floor", ((V)("f_boards"))).Put("trim", ((V)("t_scuff"))).Put("win", ((V)("win_crack"))).Put("light", ((V)("l_bulb"))).Put("art", ((V)("a_none"))).Put("door", ((V)("d_scuff"))).Put("fence", ((V)("y_broken"))).Put("ground", ((V)("g_patchy"))).Put("ylight", ((V)("yl_none"))).V;
SLOTS_IN_29 = Arr(((V)("wall")), ((V)("floor")), ((V)("trim")), ((V)("win")), ((V)("light")), ((V)("art")));
SLOTS_OUT_30 = Arr(((V)("fence")), ((V)("ground")), ((V)("ylight")));
ROOMS_31 = NewObj(7).Put("living", NewObj(7).Put("name", ((V)("Living Room"))).Put("unlock", ((V)(1D))).Put("doors", Arr(NewObj(2).Put("s", ((V)("L"))).Put("to", ((V)("kitchen"))).V, NewObj(2).Put("s", ((V)("R"))).Put("to", ((V)("bathroom"))).V, NewObj(4).Put("s", ((V)("B"))).Put("x", ((V)(620D))).Put("to", ((V)("dance"))).Put("k", ((V)("up"))).V)).Put("winX", ((V)(270D))).Put("artX", ((V)(470D))).Put("lightX", ((V)(380D))).Put("start", Arr(Arr(((V)("saggySofa")), ((V)(426D)), ((V)(168D))), Arr(((V)("crateTable")), ((V)(426D)), ((V)(238D))), Arr(((V)("boxTV")), ((V)(232D)), ((V)(156D))))).V).Put("kitchen", NewObj(7).Put("name", ((V)("Kitchen"))).Put("unlock", ((V)(2D))).Put("doors", Arr(NewObj(2).Put("s", ((V)("R"))).Put("to", ((V)("living"))).V, NewObj(4).Put("s", ((V)("B"))).Put("x", ((V)(430D))).Put("to", ((V)("backyard"))).Put("k", ((V)("glass"))).V, NewObj(4).Put("s", ((V)("B"))).Put("x", ((V)(612D))).Put("to", ((V)("bedroom"))).Put("k", ((V)("up"))).V)).Put("winX", ((V)(262D))).Put("artX", ((V)(521D))).Put("lightX", ((V)(340D))).Put("start", Arr(Arr(((V)("icebox")), ((V)(176D)), ((V)(150D))), Arr(((V)("wobblyCounter")), ((V)(292D)), ((V)(150D))), Arr(((V)("rustyStove")), ((V)(520D)), ((V)(152D))), Arr(((V)("crateStool")), ((V)(440D)), ((V)(256D))))).V).Put("bathroom", NewObj(9).Put("name", ((V)("Bathroom"))).Put("unlock", ((V)(4D))).Put("doors", Arr(NewObj(2).Put("s", ((V)("L"))).Put("to", ((V)("living"))).V, NewObj(4).Put("s", ((V)("B"))).Put("x", ((V)(640D))).Put("to", ((V)("backyard"))).Put("k", ((V)("door"))).V)).Put("winX", ((V)(290D))).Put("artX", ((V)(412D))).Put("lightX", ((V)(470D))).Put("fixed", Arr(Arr(((V)("mirror")), ((V)(520D))))).Put("start", Arr(Arr(((V)("washtub")), ((V)(300D)), ((V)(176D))), Arr(((V)("chipBasin")), ((V)(520D)), ((V)(152D))), Arr(((V)("oldBasket")), ((V)(690D)), ((V)(250D))))).Put("toys", Arr(Arr(((V)("duck")), ((V)(560D)), ((V)(302D))))).V).Put("bedroom", NewObj(7).Put("name", ((V)("Bedroom"))).Put("unlock", ((V)(6D))).Put("doors", Arr(NewObj(2).Put("s", ((V)("R"))).Put("to", ((V)("dance"))).V, NewObj(4).Put("s", ((V)("B"))).Put("x", ((V)(620D))).Put("to", ((V)("kitchen"))).Put("k", ((V)("down"))).V)).Put("winX", ((V)(330D))).Put("artX", ((V)(474D))).Put("lightX", ((V)(410D))).Put("start", Arr(Arr(((V)("oldMattress")), ((V)(330D)), ((V)(198D))), Arr(((V)("crateStand")), ((V)(432D)), ((V)(150D))), Arr(((V)("rickWard")), ((V)(192D)), ((V)(154D))))).V).Put("backyard", NewObj(7).Put("name", ((V)("Backyard"))).Put("unlock", ((V)(8D))).Put("out", ((V)(1D))).Put("doors", Arr(NewObj(5).Put("s", ((V)("B"))).Put("x", ((V)(200D))).Put("to", ((V)("dance"))).Put("k", ((V)("up"))).Put("lab", ((V)("STAIRS"))).V, NewObj(4).Put("s", ((V)("B"))).Put("x", ((V)(360D))).Put("to", ((V)("bathroom"))).Put("k", ((V)("door"))).V, NewObj(4).Put("s", ((V)("B"))).Put("x", ((V)(600D))).Put("to", ((V)("kitchen"))).Put("k", ((V)("glass"))).V)).Put("fixed", Arr(Arr(((V)("hwin")), ((V)(480D))), Arr(((V)("hwin")), ((V)(690D))))).Put("start", Arr(Arr(((V)("tireSwing")), ((V)(470D)), ((V)(204D))), Arr(((V)("oldSandbox")), ((V)(232D)), ((V)(284D))), Arr(((V)("leakyPool")), ((V)(660D)), ((V)(286D))))).Put("toys", Arr()).V).Put("dance", NewObj(8).Put("name", ((V)("Dance Room"))).Put("unlock", ((V)(11D))).Put("doors", Arr(NewObj(2).Put("s", ((V)("L"))).Put("to", ((V)("bedroom"))).V, NewObj(4).Put("s", ((V)("B"))).Put("x", ((V)(200D))).Put("to", ((V)("living"))).Put("k", ((V)("down"))).V, NewObj(5).Put("s", ((V)("B"))).Put("x", ((V)(640D))).Put("to", ((V)("backyard"))).Put("k", ((V)("down"))).Put("lab", ((V)("BALCONY"))).V, NewObj(2).Put("s", ((V)("R"))).Put("to", ((V)("movie"))).V)).Put("winX", V.Null).Put("artX", ((V)(290D))).Put("lightX", ((V)(540D))).Put("fixed", Arr(Arr(((V)("neon")), ((V)(410D)), ((V)("DANCE"))))).Put("start", Arr(Arr(((V)("crateStage")), ((V)(426D)), ((V)(164D))), Arr(((V)("boombox")), ((V)(318D)), ((V)(150D))), Arr(((V)("recPlayer")), ((V)(226D)), ((V)(198D))))).V).Put("movie", NewObj(6).Put("name", ((V)("Movie Room"))).Put("unlock", ((V)(12D))).Put("doors", Arr(NewObj(2).Put("s", ((V)("L"))).Put("to", ((V)("dance"))).V)).Put("artX", ((V)(470D))).Put("lightX", ((V)(380D))).Put("start", Arr()).V).V;
RKEYS_32 = Arr(((V)("living")), ((V)("kitchen")), ((V)("bathroom")), ((V)("bedroom")), ((V)("backyard")), ((V)("dance")), ((V)("movie")));
NAME_33 = NewObj(7).Put("living", ((V)("LIVING ROOM"))).Put("kitchen", ((V)("KITCHEN"))).Put("bathroom", ((V)("BATHROOM"))).Put("bedroom", ((V)("BEDROOM"))).Put("dance", ((V)("DANCE ROOM"))).Put("backyard", ((V)("BACKYARD"))).Put("movie", ((V)("MOVIE ROOM"))).V;
YARD_34 = NewObj(13).Put("b0", ((V)("#f6e7c4"))).Put("b1", ((V)("#fbf1da"))).Put("l0", ((V)("#9fd2f2"))).Put("l1", ((V)("#d4ecf8"))).Put("r0", ((V)("#9fd2f2"))).Put("r1", ((V)("#d4ecf8"))).Put("w0", ((V)("#e9d6ac"))).Put("w1", ((V)("#dcc594"))).Put("wr0", ((V)("#e9d6ac"))).Put("wr1", ((V)("#dcc594"))).Put("trim", CR_15).Put("pat", ((V)("#e3cfa2"))).Put("edge", ((V)("#2a4a1a"))).V;
slotsOf_35 = Fn((V _arrowThis1288, int _argc1281, V rk_1287, V _a1284, V _a1285, V _a1286, V[] _rest1282) => {
return (Truthy(GetC(GetK(ROOMS_31, rk_1287), "out", ref _ic[388])) ? SLOTS_OUT_30 : SLOTS_IN_29);
}, 1, "", true);
specOf_36 = Fn((V _arrowThis1297, int _argc1289, V slot_1295, V id_1296, V _a1293, V _a1294, V[] _rest1290) => {
return (GetK(SPEC_27, id_1296) is var _t1298 && Truthy(_t1298) ? _t1298 : GetK(SPEC_27, GetK(DEF_28, slot_1295)));
}, 2, "", true);
qb_46 = Fn((V _arrowThis1305, int _argc1299, V t_539, V a_540, V b_541, V c_542, V[] _rest1300) => {
return ((V)((((((1D - ToNum(t_539)) * (1D - ToNum(t_539))) * ToNum(a_540)) + (((2D * (1D - ToNum(t_539))) * ToNum(t_539)) * ToNum(b_541))) + ((ToNum(t_539) * ToNum(t_539)) * ToNum(c_542)))));
}, 4, "", true);
ARROW_48 = NewObj(2).Put("up", ((V)("\u2191 "))).Put("down", ((V)("\u2193 "))).V;
SIGN_49 = NewObj(7).Put("scuff", Arr(((V)("#c9b896")), ((V)("#7d6248")), ((V)("#4a3a28")))).Put("plank", Arr(((V)("#c09a6c")), ((V)("#6b4a2a")), ((V)("#3d2814")))).Put("arch", Arr(((V)("#fff6e2")), ((V)("#5f8a4a")), ((V)("#3f5a30")))).Put("jet", Arr(((V)("#e4eaee")), ((V)("#3d6a6a")), ((V)("#245050")))).Put("flush", Arr(((V)("#2c2d31")), ((V)("#16171a")), ((V)("#f1eee8")))).Put("ginger", Arr(((V)("#c98d52")), ((V)("#7a4a24")), ((V)("#fffaf1")))).Put("palace", Arr(((V)("#f3ead6")), ((V)("#b8862a")), ((V)("#7a1e2c")))).V;
SHAPE_50 = NewObj(7).Put("scuff", ((V)("rect"))).Put("plank", ((V)("rect"))).Put("flush", ((V)("rect"))).Put("jet", ((V)("round"))).Put("arch", ((V)("arch"))).Put("ginger", ((V)("arch"))).Put("palace", ((V)("arch"))).V;
ell2_52 = Fn((V _arrowThis1318, int _argc1306, V cu_1312, V cv_1313, V ru_1314, V rv_1315, V[] _rest1307) => {
V n_1317 = default;
{ V _t1316 = (_argc1306 > 4 ? _rest1307[0] : V.Undef); if (_t1316.IsUndef) _t1316 = ((V)(16D));
n_1317 = _t1316; }
return Array_from(NewObj(1).Put("length", n_1317).V, FnTup((V _arrowThis1327, int _argc1319, V __1325, V i_1326, V _a1323, V _a1324, V[] _rest1320) => {
return new Tup(Add(cu_1312, ((V)((ToNum(ru_1314) * FdLibm.Cos((((ToNum(i_1326) / ToNum(n_1317)) * System.Math.PI) * 2D)))))), Add(cv_1313, ((V)((ToNum(rv_1315) * FdLibm.Sin((((ToNum(i_1326) / ToNum(n_1317)) * System.Math.PI) * 2D)))))));
}, 2, "", true));
}, 5, "", true);
box2_53 = Fn((V _arrowThis1338, int _argc1328, V ua_1334, V ub_1335, V va_1336, V vb_1337, V[] _rest1329) => {
return Arr(Arr(ua_1334, va_1336), Arr(ub_1335, va_1336), Arr(ub_1335, vb_1337), Arr(ua_1334, vb_1337));
}, 4, "", true);
SC_55 = 426D;
ST_56 = NewObj(2).Put("LH", ((V)(40D))).Put("Z", ((V)(22D))).V;
PW_57 = FnTup((V _arrowThis1348, int _argc1339, V px_1345, V z_1346, V h_1347, V _a1344, V[] _rest1340) => {
double s_1349 = 0;
s_1349 = H449(ToNum(Add(((V)(100D)), z_1346)));
return new Tup(((V)((SC_55 + ((ToNum(px_1345) - SC_55) * s_1349)))), ((V)((ToNum(Add(((V)(100D)), z_1346)) - (ToNum(h_1347) * s_1349)))));
return default;
}, 3, "", true);
wp_58 = Fn((V _arrowThis1358, int _argc1350, V pts_1356, V open_1357, V _a1354, V _a1355, V[] _rest1351) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_1356, "map", ref _ic[389], Fn((V _arrowThis1366, int _argc1359, V q_1365, V _a1362, V _a1363, V _a1364, V[] _rest1360) => {
Tup p_1367 = default;
p_1367 = CallT(PW_57, V.Undef, GetIdx(q_1365, 0D), GetIdx(q_1365, 1D), GetIdx(q_1365, 2D));
return ((V)(JsStrBuf.Begin().V(Call(f1_12, V.Undef, p_1367.Get(0))).S(" ").V(Call(f1_12, V.Undef, p_1367.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[390], ((V)("L")))).S((Truthy(open_1357) ? "" : "Z")).End()));
}, 2, "", true);
WT_59 = ((V)("#c98d58"));
WF_60 = ((V)("#a86b36"));
WS_61 = ((V)("#8e5a2c"));
WE_62 = ((V)("#6b4426"));
RL_63 = ((V)("#e2ad74"));
RD_64 = ((V)("#7d5232"));
NOSE_65 = ((V)("#e7b47e"));
rowsK_70 = Fn((V _arrowThis1376, int _argc1368, V A_1374, V k_1375, V _a1372, V _a1373, V[] _rest1369) => {
V o_1377 = default;
if (SEqN(k_1375, 1D)) {
return A_1374;
}
o_1377 = Arr();
{
V p_1378 = default;
p_1378 = ((V)(0D));
while (true) {
if (!(LtN(p_1378, ((ToNum(GetC(A_1374, "length", ref _ic[391])) - 1D) - 0.000001)))) break;
double i_1380 = 0;
double f_1381 = 0;
i_1380 = System.Math.Floor(ToNum(p_1378));
f_1381 = (ToNum(p_1378) - i_1380);
InvokeC(o_1377, "push", ref _ic[392], ((V)(Round(ToNum(Add(GetIdx(A_1374, i_1380), ((V)(((ToNum(GetIdx(A_1374, (i_1380 + 1D))) - ToNum(GetIdx(A_1374, i_1380))) * f_1381)))))))));
p_1378 = Add(p_1378, k_1375);
}
}
InvokeC(o_1377, "push", ref _ic[394], GetIdx(A_1374, (ToNum(GetC(A_1374, "length", ref _ic[393])) - 1D)));
return o_1377;
return default;
}, 2, "", true);
SH_72 = NewObj(0).V;
MOTIF_74 = NewObj(9).Put("stripe", Fn((V _arrowThis1389, int _argc1382, V c_1388, V _a1385, V _a1386, V _a1387, V[] _rest1383) => {
return InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _ic[395], Fn((V _arrowThis1397, int _argc1390, V i_1396, V _a1393, V _a1394, V _a1395, V[] _rest1391) => {
return Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((6D + (ToNum(i_1396) * 18D)))), ((V)(0D)), ((V)(9D)), ((V)(52D)), ((V)(0D))), c_1388, ((V)(0D)), ((V)(0D)), ((V)(0.55)));
}, 1, "", true));
}, 1, "stripe", true)).Put("peel", FnTup((V _arrowThis1405, int _argc1398, V c_1404, V _a1401, V _a1402, V _a1403, V[] _rest1399) => {
return new Tup(Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(22D)), ((V)(18D)), ((V)(10D)), ((V)(7D))), ((V)("#8a6a48")), ((V)(0D)), ((V)(0D)), ((V)(0.15))), Call(pd_20, V.Undef, ((V)("M50 0L54 10L50 18L58 30")), ((V)("none")), c_1404, ((V)(1.4))), Call(pd_20, V.Undef, ((V)("M62 4Q70 8 66 20L74 22L72 2Z")), ((V)("#f1e8d6")), c_1404, ((V)(1D))));
}, 1, "peel", true)).Put("plaster", FnTup((V _arrowThis1413, int _argc1406, V c_1412, V _a1409, V _a1410, V _a1411, V[] _rest1407) => {
return new Tup(Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(10D)), ((V)(8D)), ((V)(22D)), ((V)(16D)), ((V)(2D))), c_1412, ((V)(0D)), ((V)(0D)), ((V)(0.7))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(44D)), ((V)(26D)), ((V)(26D)), ((V)(18D)), ((V)(2D))), c_1412, ((V)(0D)), ((V)(0D)), ((V)(0.7))));
}, 1, "plaster", true)).Put("daisy", Fn((V _arrowThis1421, int _argc1414, V c_1420, V _a1417, V _a1418, V _a1419, V[] _rest1415) => {
return InvokeC(Arr(Arr(((V)(16D)), ((V)(14D))), Arr(((V)(50D)), ((V)(10D))), Arr(((V)(30D)), ((V)(36D))), Arr(((V)(66D)), ((V)(34D)))), "flatMap", ref _ic[398], Fn((V _arrowThis1433, int _argc1422, V _a1424, V _a1425, V _a1426, V _a1427, V[] _rest1423) => {
V x_1430 = default;
V y_1432 = default;
{ V _t1428 = ListOf(_a1424);
{ V _t1429 = GetIdx(_t1428, 0D);
x_1430 = _t1429; }
{ V _t1431 = GetIdx(_t1428, 1D);
y_1432 = _t1431; }
}
return InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D))), "map", ref _ic[396], Fn((V _arrowThis1441, int _argc1434, V i_1440, V _a1437, V _a1438, V _a1439, V[] _rest1435) => {
return Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_1430, ((V)((4D * FdLibm.Cos((ToNum(i_1440) * 1.26)))))), Add(y_1432, ((V)((4D * FdLibm.Sin((ToNum(i_1440) * 1.26)))))), ((V)(2.6))), ((V)("#ffffff")));
}, 1, "", true)), "concat", ref _ic[397], Arr(Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_1430, y_1432, ((V)(2D))), c_1420)));
}, 1, "", true));
}, 1, "daisy", true)).Put("tile", FnTup((V _arrowThis1449, int _argc1442, V c_1448, V _a1445, V _a1446, V _a1447, V[] _rest1443) => {
return new Tup(Call(pd_20, V.Undef, ((V)("M0 13H80M0 26H80M0 39H80M13 0V52M26 0V52M39 0V52M52 0V52M65 0V52")), ((V)("none")), c_1448, ((V)(1.4))));
}, 1, "tile", true)).Put("burst", Fn((V _arrowThis1457, int _argc1450, V c_1456, V _a1453, V _a1454, V _a1455, V[] _rest1451) => {
return InvokeC(Arr(Arr(((V)(18D)), ((V)(14D))), Arr(((V)(56D)), ((V)(24D))), Arr(((V)(30D)), ((V)(40D)))), "map", ref _ic[399], Fn((V _arrowThis1469, int _argc1458, V _a1460, V _a1461, V _a1462, V _a1463, V[] _rest1459) => {
V x_1466 = default;
V y_1468 = default;
{ V _t1464 = ListOf(_a1460);
{ V _t1465 = GetIdx(_t1464, 0D);
x_1466 = _t1465; }
{ V _t1467 = GetIdx(_t1464, 1D);
y_1468 = _t1467; }
}
return Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_1466).S(" ").N((ToNum(y_1468) - 7D)).S("L").V(Add(x_1466, ((V)(1.6)))).S(" ").N((ToNum(y_1468) - 1.6)).S("L").V(Add(x_1466, ((V)(7D)))).S(" ").V(y_1468).S("L").V(Add(x_1466, ((V)(1.6)))).S(" ").V(Add(y_1468, ((V)(1.6)))).S("L").V(x_1466).S(" ").V(Add(y_1468, ((V)(7D)))).S("L").N((ToNum(x_1466) - 1.6)).S(" ").V(Add(y_1468, ((V)(1.6)))).S("L").N((ToNum(x_1466) - 7D)).S(" ").V(y_1468).S("L").N((ToNum(x_1466) - 1.6)).S(" ").N((ToNum(y_1468) - 1.6)).S("Z").End())), c_1456);
}, 1, "", true));
}, 1, "burst", true)).Put("linen", FnTup((V _arrowThis1477, int _argc1470, V c_1476, V _a1473, V _a1474, V _a1475, V[] _rest1471) => {
return new Tup(Call(pd_20, V.Undef, ((V)("M0 6H80M0 14H80M0 22H80M0 30H80M0 38H80M0 46H80")), ((V)("none")), c_1476, ((V)(0.8))));
}, 1, "linen", true)).Put("candy", Fn((V _arrowThis1485, int _argc1478, V c_1484, V _a1481, V _a1482, V _a1483, V[] _rest1479) => {
return InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D)), ((V)(5D))), "map", ref _ic[400], Fn((V _arrowThis1493, int _argc1486, V i_1492, V _a1489, V _a1490, V _a1491, V[] _rest1487) => {
return Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(((ToNum(i_1492) * 18D) - 20D)).S(" 52L").N(((ToNum(i_1492) * 18D) + 2D)).S(" 0H").N(((ToNum(i_1492) * 18D) + 11D)).S("L").N(((ToNum(i_1492) * 18D) - 11D)).S(" 52Z").End())), c_1484, ((V)(0D)), ((V)(0D)), ((V)(0.8)));
}, 1, "", true));
}, 1, "candy", true)).Put("damask", Fn((V _arrowThis1501, int _argc1494, V c_1500, V _a1497, V _a1498, V _a1499, V[] _rest1495) => {
return InvokeC(Arr(Arr(((V)(20D)), ((V)(14D))), Arr(((V)(60D)), ((V)(14D))), Arr(((V)(40D)), ((V)(36D)))), "map", ref _ic[401], Fn((V _arrowThis1513, int _argc1502, V _a1504, V _a1505, V _a1506, V _a1507, V[] _rest1503) => {
V x_1510 = default;
V y_1512 = default;
{ V _t1508 = ListOf(_a1504);
{ V _t1509 = GetIdx(_t1508, 0D);
x_1510 = _t1509; }
{ V _t1511 = GetIdx(_t1508, 1D);
y_1512 = _t1511; }
}
return Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_1510).S(" ").N((ToNum(y_1512) - 10D)).S("Q").V(Add(x_1510, ((V)(8D)))).S(" ").V(y_1512).S(" ").V(x_1510).S(" ").V(Add(y_1512, ((V)(10D)))).S("Q").N((ToNum(x_1510) - 8D)).S(" ").V(y_1512).S(" ").V(x_1510).S(" ").N((ToNum(y_1512) - 10D)).S("Z").End())), c_1500);
}, 1, "", true));
}, 1, "damask", true)).V;
Object_assign(X_8, NewObj(11).Put("ROOMS", ROOMS_31).Put("RKEYS", RKEYS_32).Put("NAME", NAME_33).Put("SPEC", SPEC_27).Put("DEF", DEF_28).Put("SLOTS_IN", SLOTS_IN_29).Put("SLOTS_OUT", SLOTS_OUT_30).Put("slotsOf", slotsOf_35).Put("shell", shell_73).Put("swatch", swatch_75).Put("palette", palette_37).V);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
