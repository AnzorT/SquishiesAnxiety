// house4-rooms.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house4_rooms_js
    {

        // WY (house4-rooms.js:7), called directly
        static double H473(double y_474) { return ((652D + (1.235 * (y_474 - 100D))) / 652D); }
        // qb (house4-rooms.js:150), called directly
        static double H567(double t_568, double a_569, double b_570, double c_571) { return (((((1D - t_568) * (1D - t_568)) * a_569) + (((2D * (1D - t_568)) * t_568) * b_570)) + ((t_568 * t_568) * c_571)); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(190);
_mc = NewMC(203);
_sh = new Shape[140];
_ln = new string[][] {
new string[] { "f0", "f1", "f2", "fl", "fd", "fli", "op", "door", "doorL" },
new string[] { "b0", "b1", "l0", "l1", "r0", "r1", "pat", "w0", "w1", "wr0", "wr1", "trim", "f0", "f1", "f2", "fl", "fd", "fli", "op", "door", "doorL", "edge" },
new string[] { "x", "y", "t", "f", "s", "sz", "glow" },
new string[] { "x", "y", "t", "f", "sz" },
new string[] { "hit", "spawn", "walk" },
new string[] { "hit", "spawn", "walk" },
new string[] { "hit", "spawn", "walk" },
new string[] { "hit", "foot" },
new string[] { "hit", "foot" },
new string[] { "i", "r", "d" },
new string[] { "lines", "dark", "light", "tiles" },
new string[] { "dark" },
new string[] { "tf" },
new string[] { "P", "decor", "texts", "doors", "floor", "fop", "wall", "out", "dark", "rusty", "name", "light" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "f1" },
new string[] { "wood", "boards", "checker", "dance", "tile", "lino", "marble", "herring", "wafer", "ballroom", "grass", "patchy", "patio", "cloud" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "door", "doorL", "trim" },
new string[] { "s", "x", "to", "k" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "d", "f", "s", "w", "o" },
new string[] { "pat", "b0", "b1", "pc" },
new string[] { "pat", "b0", "b1", "pc" },
new string[] { "pat", "b0", "b1", "pc" },
new string[] { "pat", "b0", "b1", "pc" },
new string[] { "pat", "b0", "b1", "pc" },
new string[] { "pat", "b0", "b1", "pc" },
new string[] { "pat", "b0", "b1", "pc" },
new string[] { "pat", "b0", "b1", "pc" },
new string[] { "ft", "f0", "f1", "f2", "fl", "fd", "fli", "op" },
new string[] { "ft", "f0", "f1", "f2", "fl", "fd", "fli", "op" },
new string[] { "ft", "f0", "f1", "f2", "fl", "fd", "fli", "op" },
new string[] { "ft", "f0", "f1", "f2", "fl", "fd", "fli", "op" },
new string[] { "ft", "f0", "f1", "f2", "fl", "fd", "fli", "op" },
new string[] { "ft", "f0", "f1", "f2", "fl", "fd", "fli", "op" },
new string[] { "ft", "f0", "f1", "f2", "fl", "fd", "fli", "op" },
new string[] { "ft", "f0", "f1", "f2", "fl", "fd", "fli", "op" },
new string[] { "ft", "f0", "f1", "f2", "fl", "fd", "fli", "op" },
new string[] { "ft", "f0", "f1", "f2", "fl", "fd", "fli", "op" },
new string[] { "ft", "f0", "f1", "f2", "fl", "fd", "fli", "op" },
new string[] { "ft", "f0", "f1", "f2", "fl", "fd", "fli", "op" },
new string[] { "ft", "f0", "f1", "f2", "fl", "fd", "fli", "op" },
new string[] { "ft", "f0", "f1", "f2", "fl", "fd", "fli", "op" },
new string[] { "w0", "w1", "trim" },
new string[] { "w0", "w1", "trim" },
new string[] { "w0", "w1", "trim" },
new string[] { "w0", "w1", "trim" },
new string[] { "w0", "w1", "trim" },
new string[] { "w0", "w1", "trim" },
new string[] { "w0", "w1", "trim" },
new string[] { "k", "fr" },
new string[] { "k", "fr", "cu" },
new string[] { "k", "fr", "cu" },
new string[] { "k", "fr", "cu" },
new string[] { "k", "fr" },
new string[] { "k", "fr" },
new string[] { "k", "fr" },
new string[] { "k", "fr", "cu" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k", "c", "cl" },
new string[] { "k", "c", "cl" },
new string[] { "k", "c", "cl" },
new string[] { "k", "c", "cl" },
new string[] { "k", "c", "cl" },
new string[] { "k", "c", "cl" },
new string[] { "k", "c", "cl" },
new string[] { "k", "c" },
new string[] { "k", "c" },
new string[] { "k", "c" },
new string[] { "k", "c" },
new string[] { "k", "c" },
new string[] { "k", "c" },
new string[] { "k" },
new string[] { "k" },
new string[] { "wall", "floor", "trim", "win", "light", "art", "door", "fence", "ground", "ylight" },
new string[] { "s", "to" },
new string[] { "s", "to" },
new string[] { "s", "x", "to", "k" },
new string[] { "name", "unlock", "doors", "winX", "artX", "lightX", "start" },
new string[] { "s", "to" },
new string[] { "s", "x", "to", "k" },
new string[] { "s", "x", "to", "k" },
new string[] { "name", "unlock", "doors", "winX", "artX", "lightX", "start" },
new string[] { "s", "to" },
new string[] { "s", "x", "to", "k" },
new string[] { "name", "unlock", "doors", "winX", "artX", "lightX", "fixed", "start", "toys" },
new string[] { "s", "to" },
new string[] { "s", "x", "to", "k" },
new string[] { "name", "unlock", "doors", "winX", "artX", "lightX", "start" },
new string[] { "s", "x", "to", "k", "lab" },
new string[] { "s", "x", "to", "k" },
new string[] { "s", "x", "to", "k" },
new string[] { "name", "unlock", "out", "doors", "fixed", "start", "toys" },
new string[] { "s", "to" },
new string[] { "s", "x", "to", "k" },
new string[] { "s", "x", "to", "k", "lab" },
new string[] { "s", "to" },
new string[] { "name", "unlock", "doors", "winX", "artX", "lightX", "fixed", "start" },
new string[] { "s", "to" },
new string[] { "name", "unlock", "doors", "artX", "lightX", "start" },
new string[] { "living", "kitchen", "bathroom", "bedroom", "backyard", "dance", "movie" },
new string[] { "living", "kitchen", "bathroom", "bedroom", "dance", "backyard", "movie" },
new string[] { "b0", "b1", "l0", "l1", "r0", "r1", "w0", "w1", "wr0", "wr1", "trim", "pat", "edge" },
new string[] { "up", "down" },
new string[] { "scuff", "plank", "arch", "jet", "flush", "ginger", "palace" },
new string[] { "scuff", "plank", "flush", "jet", "arch", "ginger", "palace" },
new string[] { "length" },
new string[] { "LH", "Z" },
new string[] { "stripe", "peel", "plaster", "daisy", "tile", "burst", "linen", "candy", "damask" },
new string[] { "ROOMS", "RKEYS", "NAME", "SPEC", "DEF", "SLOTS_IN", "SLOTS_OUT", "slotsOf", "shell", "swatch", "palette" }
};
Call(Named(boot_1283 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic1280 = _ic;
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
IC[] _ic89 = _ic;
V w_85 = default;
V t_86 = default;
V f_87 = default;
V d_88 = default;
if (_self76.IsNullish) _self76 = GlobalV;
if (Truthy(GetC(GetK(ROOMS_31, rk_83), "out", ref _ic89[0]))) {
V g_90 = default;
g_90 = Call(specOf_36, V.Undef, ((V)("ground")), GetC(sf_84, "ground", ref _ic89[1]));
return Object_assign(NewObj(0).V, YARD_34, Lit(ref _sh[0], _ln[0], GetC(g_90, "f0", ref _ic89[2]), GetC(g_90, "f1", ref _ic89[3]), GetC(g_90, "f2", ref _ic89[4]), GetC(g_90, "fl", ref _ic89[5]), GetC(g_90, "fd", ref _ic89[6]), GetC(g_90, "fli", ref _ic89[7]), GetC(g_90, "op", ref _ic89[8]), ((V)("#84b6c9")), ((V)("#b4d6e2"))));
}
w_85 = Call(specOf_36, V.Undef, ((V)("wall")), GetC(sf_84, "wall", ref _ic89[9]));
t_86 = Call(specOf_36, V.Undef, ((V)("trim")), GetC(sf_84, "trim", ref _ic89[10]));
f_87 = Call(specOf_36, V.Undef, ((V)("floor")), GetC(sf_84, "floor", ref _ic89[11]));
d_88 = Call(specOf_36, V.Undef, ((V)("door")), GetC(sf_84, "door", ref _ic89[12]));
return Lit(ref _sh[1], _ln[1], GetC(w_85, "b0", ref _ic89[13]), GetC(w_85, "b1", ref _ic89[14]), Call(mix_10, V.Undef, GetC(w_85, "b0", ref _ic89[15]), ((V)("#ffffff")), ((V)(0.12))), GetC(w_85, "b0", ref _ic89[16]), Call(shade_11, V.Undef, GetC(w_85, "b0", ref _ic89[17]), ((V)(0.88))), Call(shade_11, V.Undef, GetC(w_85, "b0", ref _ic89[18]), ((V)(0.94))), GetC(w_85, "pc", ref _ic89[19]), GetC(t_86, "w0", ref _ic89[20]), GetC(t_86, "w1", ref _ic89[21]), Call(shade_11, V.Undef, GetC(t_86, "w0", ref _ic89[22]), ((V)(0.9))), Call(shade_11, V.Undef, GetC(t_86, "w1", ref _ic89[23]), ((V)(0.9))), GetC(t_86, "trim", ref _ic89[24]), GetC(f_87, "f0", ref _ic89[25]), GetC(f_87, "f1", ref _ic89[26]), GetC(f_87, "f2", ref _ic89[27]), GetC(f_87, "fl", ref _ic89[28]), GetC(f_87, "fd", ref _ic89[29]), GetC(f_87, "fli", ref _ic89[30]), GetC(f_87, "op", ref _ic89[31]), GetC(d_88, "c", ref _ic89[32]), GetC(d_88, "cl", ref _ic89[33]), (LtN(Call(lum_26, V.Undef, GetC(f_87, "f1", ref _ic89[35])), 0.35) ? ((V)("#000000")) : Call(shade_11, V.Undef, GetC(f_87, "f0", ref _ic89[34]), ((V)(0.45)))));
return default;
}, 2, "palette", false);
curtains_38 = Fn((V _self91, int _argc92, V o_98, V x_99, V y_100, V w_101, V[] _rest93) => {
MC[] _mc116 = _mc;
V D_104 = default;
V h_102 = default;
V c_103 = default;
if (_self91.IsNullish) _self91 = GlobalV;
h_102 = (_argc92 > 4 ? _rest93[0] : V.Undef);
c_103 = (_argc92 > 5 ? _rest93[1] : V.Undef);
D_104 = Call(shade_11, V.Undef, c_103, ((V)(0.85)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc116[1], Fn((V _arrowThis112, int _argc105, V s_111, V _a108, V _a109, V _a110, V[] _rest106) => {
MC[] _mc115 = _mc;
V a_113 = default;
V b_114 = default;
a_113 = Add(x_99, ((V)((ToNum(s_111) * ((ToNum(w_101) / 2D) + 16D)))));
b_114 = Add(x_99, ((V)((ToNum(s_111) * ((ToNum(w_101) / 2D) - 6D)))));
InvokeC(o_98, "push", ref _mc115[0], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(a_113).S(" ").N((ToNum(y_100) - 8D)).S("H").V(b_114).S("Q").V(Add(b_114, ((V)((ToNum(s_111) * 7D))))).S(" ").V(Add(y_100, ((V)((ToNum(h_102) / 2D))))).S(" ").N((ToNum(b_114) - (ToNum(s_111) * 2D))).S(" ").V(Add(Add(y_100, h_102), ((V)(10D)))).S("H").V(Add(a_113, ((V)((ToNum(s_111) * 3D))))).S("Q").N((ToNum(a_113) - (ToNum(s_111) * 4D))).S(" ").V(Add(y_100, ((V)((ToNum(h_102) / 2D))))).S(" ").V(a_113).S(" ").N((ToNum(y_100) - 8D)).S("Z").End())), c_103, D_104, ((V)(1D))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, ((V)((ToNum(Add(a_113, b_114)) / 2D))))).S(" ").N((ToNum(y_100) - 6D)).S("Q").V(Call(f1_12, V.Undef, ((V)(((ToNum(Add(a_113, b_114)) / 2D) + (ToNum(s_111) * 2D)))))).S(" ").V(Add(y_100, ((V)((ToNum(h_102) / 2D))))).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(Add(a_113, b_114)) / 2D))))).S(" ").V(Add(Add(y_100, h_102), ((V)(8D)))).End())), ((V)("none")), D_104, ((V)(1.4)), ((V)(0.8))));
return default;
}, 1, "", true));
PushC(o_98, ref _mc116[2], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_99) - (ToNum(w_101) / 2D)) - 22D))), ((V)((ToNum(y_100) - 11D))), Add(w_101, ((V)(44D))), ((V)(5D)), ((V)(2.5))), ((V)("#b97a42"))));
return default;
}, 6, "curtains", false);
hill_39 = Fn((V _self117, int _argc118, V o_124, V x_125, V y_126, V w_127, V[] _rest119) => {
MC[] _mc129 = _mc;
V h_128 = default;
if (_self117.IsNullish) _self117 = GlobalV;
h_128 = (_argc118 > 4 ? _rest119[0] : V.Undef);
PushC(o_124, ref _mc129[3], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_125) - (ToNum(w_127) / 2D))).S(" ").V(Add(y_126, ((V)((ToNum(h_128) * 0.78))))).S("Q").V(Call(f1_12, V.Undef, ((V)((ToNum(x_125) - (ToNum(w_127) / 6D)))))).S(" ").V(Call(f1_12, V.Undef, Add(y_126, ((V)((ToNum(h_128) * 0.52)))))).S(" ").V(Call(f1_12, V.Undef, Add(x_125, ((V)((ToNum(w_127) / 8D)))))).S(" ").V(Call(f1_12, V.Undef, Add(y_126, ((V)((ToNum(h_128) * 0.7)))))).S("T").V(Add(x_125, ((V)((ToNum(w_127) / 2D))))).S(" ").V(Call(f1_12, V.Undef, Add(y_126, ((V)((ToNum(h_128) * 0.64)))))).S("V").V(Add(y_126, h_128)).S("H").N((ToNum(x_125) - (ToNum(w_127) / 2D))).S("Z").End())), ((V)("#a8d08a"))));
return default;
}, 5, "hill", false);
window__40 = Fn((V _self130, int _argc131, V o_137, V x_138, V S_139, V _a136, V[] _rest132) => {
MC[] _mc155 = _mc;
IC[] _ic144 = _ic;
V k_140 = default;
double w_141 = 0;
double h_142 = 0;
double y_143 = 0;
if (_self130.IsNullish) _self130 = GlobalV;
k_140 = GetC(S_139, "k", ref _ic144[36]);
w_141 = (SEqS(k_140, "big") ? 140D : 76D);
h_142 = 46D;
y_143 = 12D;
if (Truthy(GetC(S_139, "ir", ref _ic144[37]))) {
V a_145 = default;
V b_146 = default;
V iw_147 = default;
V ih_148 = default;
{ V _t149 = GetC(S_139, "ir", ref _ic144[38]);
{ V _t150 = ListOf(_t149);
{ V _t151 = GetIdx(_t150, 0D);
a_145 = _t151; }
{ V _t152 = GetIdx(_t150, 1D);
b_146 = _t152; }
{ V _t153 = GetIdx(_t150, 2D);
iw_147 = _t153; }
{ V _t154 = GetIdx(_t150, 3D);
ih_148 = _t154; }
} }
PushC(o_137, ref _mc155[4], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Add(x_138, a_145))).S(" ").V(b_146).S("h").V(iw_147).S("v").V(ih_148).S("h").N((-ToNum(iw_147))).S("Z").End())), ((V)("url(#rnWin)"))));
return default;
}
if (SEqS(k_140, "port")) {
InvokeC(o_137, "push", ref _mc155[5], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_138, ((V)(36D)), ((V)(28D))), GetC(S_139, "fr", ref _ic144[39]), Call(shade_11, V.Undef, GetC(S_139, "fr", ref _ic144[40]), ((V)(0.7))), ((V)(1.5))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_138, ((V)(36D)), ((V)(22D))), ((V)("url(#hsSky)"))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)((ToNum(x_138) - 2D))), ((V)(40D)), ((V)(12D)), ((V)(4D))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_138) - 22D)).S(" 46Q").V(x_138).S(" 34 ").V(Add(x_138, ((V)(22D)))).S(" 44").End())), ((V)("none")), ((V)("#a8d08a")), ((V)(6D)), ((V)(0.9))));
{
double i_156 = 0;
i_156 = 0D;
while (true) {
if (!((i_156 < 8D))) break;
double a_158 = 0;
a_158 = (((i_156 / 8D) * System.Math.PI) * 2D);
PushC(o_137, ref _mc155[6], Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_138, ((V)((25D * FdLibm.Cos(a_158))))), ((V)((36D + (25D * FdLibm.Sin(a_158))))), ((V)(1.8))), ((V)("#8a949a"))));
i_156++;
}
}
return default;
}
if (SEqS(k_140, "bonbon")) {
V C_159 = default;
C_159 = Arr(((V)("#cdb8f5")), WH_16, ((V)("#bff0dc")), WH_16, ((V)("#fff1a0")), WH_16, ((V)("#bfe4ff")), WH_16);
InvokeC(C_159, "forEach", ref _mc155[8], Fn((V _arrowThis168, int _argc160, V c_166, V i_167, V _a164, V _a165, V[] _rest161) => {
MC[] _mc171 = _mc;
double a0_169 = 0;
double a1_170 = 0;
a0_169 = (((ToNum(i_167) / 8D) * System.Math.PI) * 2D);
a1_170 = (((ToNum(Add(i_167, ((V)(1D)))) / 8D) * System.Math.PI) * 2D);
PushC(o_137, ref _mc171[7], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_138).S(" 36L").V(Call(f1_12, V.Undef, Add(x_138, ((V)((30D * FdLibm.Cos(a0_169))))))).S(" ").V(Call(f1_12, V.Undef, ((V)((36D + (30D * FdLibm.Sin(a0_169))))))).S("A30 30 0 0 1 ").V(Call(f1_12, V.Undef, Add(x_138, ((V)((30D * FdLibm.Cos(a1_170))))))).S(" ").V(Call(f1_12, V.Undef, ((V)((36D + (30D * FdLibm.Sin(a1_170))))))).S("Z").End())), c_166));
return default;
}, 2, "", true));
InvokeC(o_137, "push", ref _mc155[9], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_138, ((V)(36D)), ((V)(23D))), ((V)("url(#hsSky)"))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)((ToNum(x_138) - 6D))), ((V)(30D)), ((V)(9D)), ((V)(4D))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_138) - 23D)).S(" 44Q").V(x_138).S(" 34 ").V(Add(x_138, ((V)(23D)))).S(" 42").End())), ((V)("none")), ((V)("#b4ead2")), ((V)(7D)), ((V)(0.9))));
return default;
}
if (SEqS(k_140, "arch")) {
V a_172 = default;
V b_173 = default;
a_172 = ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_138) - 34D)).S(" 62V36Q").N((ToNum(x_138) - 34D)).S(" 4 ").V(x_138).S(" 4Q").V(Add(x_138, ((V)(34D)))).S(" 4 ").V(Add(x_138, ((V)(34D)))).S(" 36V62Z").End()));
b_173 = ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_138) - 28D)).S(" 58V37Q").N((ToNum(x_138) - 28D)).S(" 10 ").V(x_138).S(" 10Q").V(Add(x_138, ((V)(28D)))).S(" 10 ").V(Add(x_138, ((V)(28D)))).S(" 37V58Z").End()));
InvokeC(o_137, "push", ref _mc155[10], Call(pd_20, V.Undef, a_172, ((V)("url(#hsGold)")), ((V)("#c9961f")), ((V)(1.4))), Call(pd_20, V.Undef, b_173, ((V)("url(#hsSky)"))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, Add(x_138, ((V)(10D))), ((V)(24D)), ((V)(9D)), ((V)(4D))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_138).S(" 10V58M").N((ToNum(x_138) - 28D)).S(" 36H").V(Add(x_138, ((V)(28D)))).End())), ((V)("none")), GOLD_17, ((V)(3D))));
Call(curtains_38, V.Undef, o_137, x_138, ((V)(6D)), ((V)(64D)), ((V)(52D)), GetC(S_139, "cu", ref _ic144[41]));
InvokeC(o_137, "push", ref _mc155[11], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_138) - 46D))), ((V)(40D)), ((V)(3.5))), ((V)("url(#hsGold)"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_138, ((V)(46D))), ((V)(40D)), ((V)(3.5))), ((V)("url(#hsGold)"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_138) - 40D))), ((V)(62D)), ((V)(80D)), ((V)(6D)), ((V)(3D))), GOLD_17));
return default;
}
InvokeC(o_137, "push", ref _mc155[12], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_138) - (w_141 / 2D)) - 5D))), ((V)((y_143 - 5D))), ((V)((w_141 + 10D))), ((V)((h_142 + 10D))), ((V)((SEqS(k_140, "big") ? 3D : 8D)))), GetC(S_139, "fr", ref _ic144[42]), Call(shade_11, V.Undef, GetC(S_139, "fr", ref _ic144[43]), ((V)(0.75))), ((V)(1D))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_138) - (w_141 / 2D)))), ((V)(y_143)), ((V)(w_141)), ((V)(h_142)), ((V)((SEqS(k_140, "big") ? 2D : 5D)))), ((V)("url(#hsSky)"))));
if (!SEqS(k_140, "crack")) {
InvokeC(o_137, "push", ref _mc155[13], Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_138, ((V)((w_141 * 0.28)))), ((V)((y_143 + 12D))), ((V)(6D))), ((V)("#fff1a8"))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)((ToNum(x_138) - (w_141 * 0.2)))), ((V)((y_143 + 14D))), ((V)(11D)), ((V)(4.5))), WH_16));
}
Call(hill_39, V.Undef, o_137, x_138, ((V)(y_143)), ((V)(w_141)), ((V)(h_142)));
if (SEqS(k_140, "crack")) {
InvokeC(o_137, "push", ref _mc155[14], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_138) - (w_141 / 2D)))), ((V)(y_143)), ((V)(w_141)), ((V)(h_142)), ((V)(5D))), ((V)("#8a7454")), ((V)(0D)), ((V)(0D)), ((V)(0.28))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_138) - 30D)).S(" ").N((y_143 + 6D)).S("L").N((ToNum(x_138) - 16D)).S(" ").N((y_143 + 18D)).S("L").N((ToNum(x_138) - 22D)).S(" ").N((y_143 + 26D)).S("L").N((ToNum(x_138) - 6D)).S(" ").N((y_143 + 38D)).S("M").N((ToNum(x_138) - 16D)).S(" ").N((y_143 + 18D)).S("L").N((ToNum(x_138) - 4D)).S(" ").N((y_143 + 14D)).End())), ((V)("none")), WH_16, ((V)(1.4)), ((V)(0.9))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Add(x_138, ((V)(6D)))).S(" ").N((y_143 + 4D)).S("L").V(Add(x_138, ((V)(34D)))).S(" ").N((y_143 + 40D)).End())), ((V)("none")), ((V)("#e8dcc0")), ((V)(7D)), ((V)(0.95))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Add(x_138, ((V)(34D)))).S(" ").N((y_143 + 4D)).S("L").V(Add(x_138, ((V)(6D)))).S(" ").N((y_143 + 40D)).End())), ((V)("none")), ((V)("#e8dcc0")), ((V)(7D)), ((V)(0.95))));
}
if (!SEqS(k_140, "big")) {
InvokeC(o_137, "push", ref _mc155[15], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_138) - 2D))), ((V)(y_143)), ((V)(4D)), ((V)(h_142)), ((V)(1D))), GetC(S_139, "fr", ref _ic144[44])), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_138) - (w_141 / 2D)))), ((V)(((y_143 + (h_142 / 2D)) - 2D))), ((V)(w_141)), ((V)(4D)), ((V)(1D))), GetC(S_139, "fr", ref _ic144[45])));
} else {
InvokeC(o_137, "push", ref _mc155[16], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_138) - (w_141 / 6D)) - 1.5))), ((V)(y_143)), ((V)(3D)), ((V)(h_142)), ((V)(1D))), GetC(S_139, "fr", ref _ic144[46])), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(Add(x_138, ((V)((w_141 / 6D))))) - 1.5))), ((V)(y_143)), ((V)(3D)), ((V)(h_142)), ((V)(1D))), GetC(S_139, "fr", ref _ic144[47])));
}
PushC(o_137, ref _mc155[17], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_138) - (w_141 / 2D)) - 9D))), ((V)(((y_143 + h_142) + 4D))), ((V)((w_141 + 18D))), ((V)(6D)), ((V)(3D))), (SEqS(k_140, "crack") ? ((V)("#b9ab92")) : GetC(S_139, "fr", ref _ic144[48]))));
if ((SEqS(k_140, "curt") || SEqS(k_140, "flower"))) {
Call(curtains_38, V.Undef, o_137, x_138, ((V)(y_143)), ((V)(w_141)), ((V)(h_142)), GetC(S_139, "cu", ref _ic144[49]));
}
if (SEqS(k_140, "lace")) {
Call(curtains_38, V.Undef, o_137, x_138, ((V)(y_143)), ((V)(w_141)), ((V)(h_142)), ((V)("#ffffff")));
{
double i_174 = 0;
i_174 = 0D;
while (true) {
if (!((i_174 < 5D))) break;
InvokeC(o_137, "push", ref _mc155[18], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((((ToNum(x_138) - (w_141 / 2D)) - 10D) + ((i_174 % 2D) * 6D)))), ((V)(((y_143 + 6D) + (i_174 * 9D)))), ((V)(1.6))), ((V)("#e6e0d2"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(Add(Add(x_138, ((V)((w_141 / 2D)))), ((V)(6D))), ((V)(((i_174 % 2D) * 4D)))), ((V)(((y_143 + 6D) + (i_174 * 9D)))), ((V)(1.6))), ((V)("#e6e0d2"))));
i_174++;
}
}
}
if (SEqS(k_140, "flower")) {
PushC(o_137, ref _mc155[19], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_138) - (w_141 / 2D)) - 4D))), ((V)(((y_143 + h_142) + 6D))), ((V)((w_141 + 8D))), ((V)(12D)), ((V)(3D))), ((V)("#b97a42"))));
InvokeC(Arr(((V)("#e3946a")), ((V)("#f2c255")), CR_15, ((V)("#c4a0e0")), ((V)("#e3946a")), ((V)("#f2c255"))), "forEach", ref _mc155[21], Fn((V _arrowThis184, int _argc176, V c_182, V i_183, V _a180, V _a181, V[] _rest177) => {
MC[] _mc186 = _mc;
double fx_185 = 0;
fx_185 = (((ToNum(x_138) - (w_141 / 2D)) + 6D) + ((ToNum(i_183) * (w_141 - 12D)) / 5D));
InvokeC(o_137, "push", ref _mc186[20], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(fx_185)), ((V)(((y_143 + h_142) + 4D))), ((V)(5.5))), ((V)("#7ab45c"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(fx_185)), ((V)(((y_143 + h_142) + 2D))), ((V)(3.4))), c_182));
return default;
}, 2, "", true));
}
return default;
}, 3, "window_", false);
light_41 = Fn((V _self187, int _argc188, V o_194, V x_195, V S_196, V sw_197, V[] _rest189) => {
MC[] _mc210 = _mc;
IC[] _ic200 = _ic;
V k_198 = default;
V cord_199 = default;
if (_self187.IsNullish) _self187 = GlobalV;
k_198 = GetC(S_196, "k", ref _ic200[50]);
cord_199 = Fn((V _arrowThis208, int _argc201, V y_207, V _a204, V _a205, V _a206, V[] _rest202) => {
MC[] _mc209 = _mc;
return PushC(o_194, ref _mc209[22], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_195).S(" 0V").V(y_207).End())), ((V)("none")), ((V)("#6a5a4a")), ((V)(1.6))));
}, 1, "", true);
if (SEqS(k_198, "none")) {
return default;
}
if (SEqS(k_198, "halo")) {
PushC(o_194, ref _mc210[23], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_195) - 30D)).S(" 0V30M").V(Add(x_195, ((V)(30D)))).S(" 0V30M").V(x_195).S(" 0V48").End())), ((V)("none")), ((V)("#8a8fa8")), ((V)(1D))));
InvokeC(Arr(Arr(((V)(30D)), ((V)(42D)), ((V)(11D)), ((V)("#4fe0d0")), ((V)("#d6fffa"))), Arr(((V)(40D)), ((V)(30D)), ((V)(8D)), ((V)("#8f7bff")), ((V)("#e6e0ff"))), Arr(((V)(48D)), ((V)(18D)), ((V)(5D)), ((V)("#ff4fd8")), ((V)("#ffe0f6")))), "forEach", ref _mc210[25], Fn((V _arrowThis228, int _argc211, V _a213, V _a214, V _a215, V _a216, V[] _rest212) => {
MC[] _mc229 = _mc;
V y_219 = default;
V rx_221 = default;
V ry_223 = default;
V c_225 = default;
V h_227 = default;
{ V _t217 = ListOf(_a213);
{ V _t218 = GetIdx(_t217, 0D);
y_219 = _t218; }
{ V _t220 = GetIdx(_t217, 1D);
rx_221 = _t220; }
{ V _t222 = GetIdx(_t217, 2D);
ry_223 = _t222; }
{ V _t224 = GetIdx(_t217, 3D);
c_225 = _t224; }
{ V _t226 = GetIdx(_t217, 4D);
h_227 = _t226; }
}
return InvokeC(o_194, "push", ref _mc229[24], Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_195, y_219, rx_221, ry_223), ((V)("none")), c_225, ((V)(12D)), ((V)(0.2))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_195, y_219, rx_221, ry_223), ((V)("none")), c_225, ((V)(4.4))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_195, y_219, rx_221, ry_223), ((V)("none")), h_227, ((V)(1.6))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)((ToNum(x_195) - (ToNum(rx_221) * 0.45)))), ((V)((ToNum(y_219) - (ToNum(ry_223) * 0.75)))), ((V)((ToNum(rx_221) * 0.22))), ((V)(1D))), ((V)("#ffffff")), ((V)(0D)), ((V)(0D)), ((V)(0.8))));
}, 1, "", true));
return default;
}
if (SEqS(k_198, "laser")) {
double W_230 = 0;
double Ln_231 = 0;
V C_232 = default;
W_230 = (Truthy(sw_197) ? 36D : 90D);
Ln_231 = (Truthy(sw_197) ? 40D : 230D);
C_232 = Arr(((V)("#ff3b6b")), ((V)("#4fe0d0")), ((V)("#a6f06a")), ((V)("#8f7bff")), ((V)("#ffd66b")));
InvokeC(o_194, "push", ref _mc210[26], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_195) - W_230)).S(" 0V8M").V(Add(x_195, ((V)(W_230)))).S(" 0V8").End())), ((V)("none")), ((V)("#6a6f80")), ((V)(1.4))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_195) - W_230) - 6D))), ((V)(8D)), ((V)(((2D * W_230) + 12D))), ((V)(7D)), ((V)(2D))), ((V)("#3a3d4a")), ((V)("#22242e")), ((V)(1D))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(((ToNum(x_195) - W_230) - 4D)).S(" 11.5H").V(Add(Add(x_195, ((V)(W_230))), ((V)(4D)))).End())), ((V)("none")), ((V)("#6a6f80")), ((V)(0.8))));
{
double i_233 = 0;
i_233 = 0D;
while (true) {
if (!((i_233 < 5D))) break;
double h0_235 = 0;
V c_236 = default;
h0_235 = ((ToNum(x_195) - W_230) + ((i_233 * W_230) / 2D));
c_236 = GetIdx(C_232, i_233);
{
double j_237 = 0;
j_237 = (-1D);
while (true) {
if (!((j_237 <= 1D))) break;
double ex_239 = 0;
double ey_240 = 0;
V dl_241 = default;
ex_239 = ((h0_235 + (j_237 * (Truthy(sw_197) ? 9D : 70D))) + ((i_233 - 2D) * (Truthy(sw_197) ? 3D : 24D)));
ey_240 = (15D + Ln_231);
dl_241 = ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, ((V)(h0_235)))).S(" 18L").V(Call(f1_12, V.Undef, ((V)(ex_239)))).S(" ").V(Call(f1_12, V.Undef, ((V)(ey_240)))).End()));
InvokeC(o_194, "push", ref _mc210[27], Call(pd_20, V.Undef, dl_241, ((V)("none")), c_236, ((V)(3.6)), ((V)(0.16))), Call(pd_20, V.Undef, dl_241, ((V)("none")), c_236, ((V)(1D)), ((V)(0.8))));
if (!(Truthy(sw_197))) {
PushC(o_194, ref _mc210[28], Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(ex_239)), ((V)(ey_240)), ((V)(5D)), ((V)(2D))), c_236, ((V)(0D)), ((V)(0D)), ((V)(0.5))));
}
j_237++;
}
}
InvokeC(o_194, "push", ref _mc210[29], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((h0_235 - 5D))), ((V)(14D)), ((V)(10D)), ((V)(6D)), ((V)(2D))), ((V)("#22242e"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(h0_235)), ((V)(19D)), ((V)(2.2))), c_236));
i_233++;
}
}
return default;
}
if (SEqS(k_198, "truss")) {
double W_242 = 0;
double Ln_243 = 0;
V C_244 = default;
double n_245 = 0;
JsStrBuf z_246 = null;
W_242 = (Truthy(sw_197) ? 40D : 110D);
Ln_243 = (Truthy(sw_197) ? 36D : 170D);
C_244 = Arr(((V)("#ff9d4a")), ((V)("#4fe0d0")), ((V)("#ff4fd8")), ((V)("#ffd66b")), ((V)("#6ac8ff")));
n_245 = (Truthy(sw_197) ? 3D : 5D);
InvokeC(o_194, "push", ref _mc210[30], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(((ToNum(x_195) - W_242) + 10D)).S(" 0V6M").N((ToNum(Add(x_195, ((V)(W_242)))) - 10D)).S(" 0V6").End())), ((V)("none")), ((V)("#9aa0ae")), ((V)(1.4))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_195) - W_242))), ((V)(6D)), ((V)((2D * W_242))), ((V)(10D)), ((V)(1.5))), ((V)("#c9cfd8")), ((V)("#7a8090")), ((V)(1D))));
z_246 = JsStrBuf.Local("");
{
double i_247 = 0;
i_247 = 0D;
while (true) {
if (!((i_247 <= (2D * W_242)))) break;
z_246.S((NumTruthy(i_247) ? "L" : "M")).V(Call(f1_12, V.Undef, ((V)(((ToNum(x_195) - W_242) + i_247))))).S(" ").N((NumTruthy(((i_247 / 8D) % 2D)) ? 15D : 7D));
i_247 = (i_247 + 8D);
}
}
PushC(o_194, ref _mc210[31], Call(pd_20, V.Undef, ((V)(z_246.Str)), ((V)("none")), ((V)("#7a8090")), ((V)(1D))));
{
double i_249 = 0;
i_249 = 0D;
while (true) {
if (!((i_249 < n_245))) break;
double h0_251 = 0;
V c_252 = default;
double tx_253 = 0;
double sp_254 = 0;
h0_251 = (((ToNum(x_195) - W_242) + 14D) + ((i_249 * ((2D * W_242) - 28D)) / (n_245 - 1D)));
c_252 = GetIdx(C_244, i_249);
tx_253 = (h0_251 + ((i_249 - ((n_245 - 1D) / 2D)) * (Truthy(sw_197) ? 6D : 34D)));
sp_254 = (Truthy(sw_197) ? 9D : 34D);
Invoke(o_194, "push", Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, ((V)((h0_251 - 4D))))).S(" 26L").V(Call(f1_12, V.Undef, ((V)((tx_253 - sp_254))))).S(" ").N((26D + Ln_243)).S("L").V(Call(f1_12, V.Undef, ((V)((tx_253 + sp_254))))).S(" ").N((26D + Ln_243)).S("L").V(Call(f1_12, V.Undef, ((V)((h0_251 + 4D))))).S(" 26Z").End())), c_252, ((V)(0D)), ((V)(0D)), ((V)(0.14))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, ((V)((h0_251 - 7D))))).S(" 16V24M").V(Call(f1_12, V.Undef, ((V)((h0_251 + 7D))))).S(" 16V24").End())), ((V)("none")), ((V)("#2c2e38")), ((V)(2D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(h0_251)), ((V)(23D)), ((V)(6.5))), ((V)("#2c2e38")), ((V)("#1a1b22")), ((V)(1D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(h0_251)), ((V)(24.5)), ((V)(3.6))), c_252), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((h0_251 - 1.2))), ((V)(23.4)), ((V)(1.2))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.9))));
i_249++;
}
}
return default;
}
if (SEqS(k_198, "crys")) {
V R_255 = default;
Call(cord_199, V.Undef, ((V)(8D)));
R_255 = Arr(((V)("#bff0ff")), ((V)("#e6d9ff")), ((V)("#ffe0f6")), ((V)("#fff1b8")), ((V)("#c8ffe6")));
InvokeC(o_194, "push", ref _mc210[32], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_195, ((V)(34D)), ((V)(46D))), ((V)("url(#gNeon)")), ((V)(0D)), ((V)(0D)), ((V)(0.7))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_195, ((V)(22D)), ((V)(34D)), ((V)(7D))), ((V)("none")), GOLD_17, ((V)(3D))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_195, ((V)(34D)), ((V)(22D)), ((V)(5D))), ((V)("none")), GOLD_17, ((V)(2.4))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_195).S(" 8V40").End())), ((V)("none")), GOLD_17, ((V)(2.4))));
{
double i_256 = 0;
i_256 = 0D;
while (true) {
if (!((i_256 < 9D))) break;
double a_258 = 0;
double dx_259 = 0;
double dy_260 = 0;
double Lq_261 = 0;
a_258 = (((i_256 / 9D) * System.Math.PI) * 2D);
dx_259 = (FdLibm.Cos(a_258) * 34D);
dy_260 = (22D + (FdLibm.Sin(a_258) * 7D));
Lq_261 = (10D + ((i_256 % 3D) * 5D));
InvokeC(o_194, "push", ref _mc210[33], Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_195, ((V)(dx_259))), ((V)((dy_260 + (Lq_261 * 0.5)))), ((V)(5.5))), GetIdx(R_255, (i_256 % 5D)), ((V)(0D)), ((V)(0D)), ((V)(0.35))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Add(x_195, ((V)(dx_259))))).S(" ").V(Call(f1_12, V.Undef, ((V)(dy_260)))).S("l-3 ").V(Call(f1_12, V.Undef, ((V)((Lq_261 * 0.5))))).S("l3 ").V(Call(f1_12, V.Undef, ((V)((Lq_261 * 0.5))))).S("l3 -").V(Call(f1_12, V.Undef, ((V)((Lq_261 * 0.5))))).S("z").End())), GetIdx(R_255, (i_256 % 5D)), WH_16, ((V)(0.8)), ((V)(0.95))));
i_256++;
}
}
{
double i_262 = 0;
i_262 = 0D;
while (true) {
if (!((i_262 < 5D))) break;
double dx_264 = 0;
dx_264 = ((i_262 - 2D) * 9D);
PushC(o_194, ref _mc210[34], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Add(x_195, ((V)(dx_264))))).S(" 36l-2.6 8l2.6 9l2.6-9z").End())), GetIdx(R_255, ((i_262 + 2D) % 5D)), WH_16, ((V)(0.8))));
i_262++;
}
}
return default;
}
if ((!SEqS(k_198, "neon") && !SEqS(k_198, "disco"))) {
PushC(o_194, ref _mc210[35], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_195, ((V)((SEqS(k_198, "chand") ? 40D : 44D))), ((V)(44D))), ((V)("url(#gWarm)")), ((V)(0D)), ((V)(0D)), ((V)(0.8))));
}
if (SEqS(k_198, "bulb")) {
Call(cord_199, V.Undef, ((V)(22D)));
InvokeC(o_194, "push", ref _mc210[36], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_195) - 4D))), ((V)(20D)), ((V)(8D)), ((V)(7D)), ((V)(2D))), ((V)("#6a625c"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_195, ((V)(32D)), ((V)(6.5))), ((V)("#fff6c8")), ((V)("#d9c48a")), ((V)(1D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_195) - 2D))), ((V)(30D)), ((V)(2D))), WH_16));
} else {
if (SEqS(k_198, "jar")) {
Call(cord_199, V.Undef, ((V)(14D)));
InvokeC(o_194, "push", ref _mc210[37], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_195) - 9D))), ((V)(14D)), ((V)(18D)), ((V)(4D)), ((V)(1.5))), ((V)("#a9b0b4"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_195) - 10D))), ((V)(18D)), ((V)(20D)), ((V)(24D)), ((V)(6D))), ((V)("#fff4c8")), ((V)("#c9b48e")), ((V)(1.2))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_195, ((V)(30D)), ((V)(4D))), ((V)("#ffd66b"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_195) - 7D))), ((V)(21D)), ((V)(4D)), ((V)(14D)), ((V)(2D))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.7))));
} else {
if (SEqS(k_198, "wicker")) {
Call(cord_199, V.Undef, ((V)(16D)));
InvokeC(o_194, "push", ref _mc210[38], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_195) - 24D)).S(" 40Q").N((ToNum(x_195) - 24D)).S(" 16 ").V(x_195).S(" 16Q").V(Add(x_195, ((V)(24D)))).S(" 16 ").V(Add(x_195, ((V)(24D)))).S(" 40Z").End())), ((V)("#d9b47a")), ((V)("#a8824e")), ((V)(1.2))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_195) - 22D)).S(" 32H").V(Add(x_195, ((V)(22D)))).S("M").N((ToNum(x_195) - 18D)).S(" 24H").V(Add(x_195, ((V)(18D)))).S("M").N((ToNum(x_195) - 10D)).S(" 17V40M").V(x_195).S(" 16V40M").V(Add(x_195, ((V)(10D)))).S(" 17V40").End())), ((V)("none")), ((V)("#b8925a")), ((V)(1D))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_195, ((V)(41D)), ((V)(14D)), ((V)(3.5))), ((V)("#fff6c8"))));
} else {
if (SEqS(k_198, "neon")) {
Call(cord_199, V.Undef, ((V)(10D)));
InvokeC(o_194, "push", ref _mc210[39], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_195, ((V)(32D)), ((V)(20D))), ((V)("none")), ((V)("#4fe0d0")), ((V)(9D)), ((V)(0.3))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_195, ((V)(32D)), ((V)(20D))), ((V)("none")), ((V)("#bffcf4")), ((V)(3D))));
InvokeC(o_194, "push", ref _mc210[40], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_195, ((V)(32D)), ((V)(13D))), ((V)("none")), ((V)("#ff9d4a")), ((V)(7D)), ((V)(0.3))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_195, ((V)(32D)), ((V)(13D))), ((V)("none")), ((V)("#ffe0c0")), ((V)(2.4))));
} else {
if (SEqS(k_198, "disco")) {
InvokeC(o_194, "push", ref _mc210[41], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_195).S(" 0V14").End())), ((V)("none")), ((V)("#c9cde8")), ((V)(2D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_195, ((V)(34D)), ((V)(22D))), ((V)("url(#dBall)"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_195) - 22D)).S(" 26H").V(Add(x_195, ((V)(22D)))).S("M").N((ToNum(x_195) - 22D)).S(" 34H").V(Add(x_195, ((V)(22D)))).S("M").N((ToNum(x_195) - 21D)).S(" 42H").V(Add(x_195, ((V)(21D)))).S("M").N((ToNum(x_195) - 8D)).S(" 13V55M").V(Add(x_195, ((V)(8D)))).S(" 13V55").End())), ((V)("none")), ((V)("#5a5f96")), ((V)(1D)), ((V)(0.6))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_195) - 13D))), ((V)(21D)), ((V)(8D)), ((V)(7D)), ((V)(1D))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.85))));
} else {
if (SEqS(k_198, "globe")) {
Call(cord_199, V.Undef, ((V)(14D)));
InvokeC(o_194, "push", ref _mc210[42], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_195) - 5D))), ((V)(12D)), ((V)(10D)), ((V)(5D)), ((V)(2D))), ((V)("#2c2d31"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_195, ((V)(32D)), ((V)(16D))), ((V)("#f6f1e2")), ((V)("#d6cdb6")), ((V)(1D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_195) - 5D))), ((V)(26D)), ((V)(5D))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_195, ((V)(34D)), ((V)(6D))), ((V)("#fff1a8")), ((V)(0D)), ((V)(0D)), ((V)(0.8))));
} else {
if (SEqS(k_198, "sprinkle")) {
Call(cord_199, V.Undef, ((V)(14D)));
PushC(o_194, ref _mc210[43], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_195) - 22D)).S(" 36Q").N((ToNum(x_195) - 20D)).S(" 14 ").V(x_195).S(" 14Q").V(Add(x_195, ((V)(20D)))).S(" 14 ").V(Add(x_195, ((V)(22D)))).S(" 36Z").End())), ((V)("#cdb8f5")), ((V)("#a98be8")), ((V)(1.2))));
InvokeC(Arr(((V)("#4fe0d0")), ((V)("#ffd66b")), ((V)("#ff9d4a")), ((V)("#a6f06a")), ((V)("#6ac8ff"))), "forEach", ref _mc210[45], Fn((V _arrowThis273, int _argc265, V c_271, V i_272, V _a269, V _a270, V[] _rest266) => {
MC[] _mc274 = _mc;
return PushC(o_194, ref _mc274[44], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_195) - 15D) + (ToNum(i_272) * 7D)))), ((V)((20D + ((ToNum(i_272) % 2D) * 7D)))), ((V)(5D)), ((V)(2.4)), ((V)(1.2))), c_271));
}, 2, "", true));
{
double i_275 = 0;
i_275 = 0D;
while (true) {
if (!((i_275 < 5D))) break;
PushC(o_194, ref _mc210[46], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(((ToNum(x_195) - 22D) + (i_275 * 11D))).S(" 36q2 6 0 8").End())), ((V)("none")), ((V)("#bff0dc")), ((V)(4D))));
i_275++;
}
}
PushC(o_194, ref _mc210[47], Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_195, ((V)(37D)), ((V)(12D)), ((V)(3D))), ((V)("#fff6c8"))));
} else {
if (SEqS(k_198, "chand")) {
Call(cord_199, V.Undef, ((V)(10D)));
InvokeC(o_194, "push", ref _mc210[48], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_195, ((V)(12D)), ((V)(4D))), ((V)("url(#hsGold)"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_195) - 34D)).S(" 34Q").V(x_195).S(" 50 ").V(Add(x_195, ((V)(34D)))).S(" 34").End())), ((V)("none")), GOLD_17, ((V)(3D))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_195) - 20D)).S(" 28Q").V(x_195).S(" 40 ").V(Add(x_195, ((V)(20D)))).S(" 28").End())), ((V)("none")), GOLD_17, ((V)(2.4))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_195).S(" 12V44").End())), ((V)("none")), GOLD_17, ((V)(3D))));
InvokeC(Arr(((V)((-34D))), ((V)((-20D))), ((V)(0D)), ((V)(20D)), ((V)(34D))), "forEach", ref _mc210[50], Fn((V _arrowThis285, int _argc277, V dx_283, V i_284, V _a281, V _a282, V[] _rest278) => {
MC[] _mc287 = _mc;
double yy_286 = 0;
yy_286 = (SEqN(i_284, 2D) ? 44D : ((System.Math.Abs(ToNum(dx_283)) > 30D) ? 34D : 28D));
InvokeC(o_194, "push", ref _mc287[49], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(Add(x_195, dx_283)) - 2.4))), ((V)((yy_286 - 10D))), ((V)(4.8)), ((V)(10D)), ((V)(1.5))), CR_15), Call(pd_20, V.Undef, Call(ell_14, V.Undef, Add(x_195, dx_283), ((V)((yy_286 - 13D))), ((V)(2.4)), ((V)(3.6))), ((V)("#ffb347"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Add(x_195, dx_283)).S(" ").N((yy_286 + 2D)).S("l-3 6l3 5l3-5z").End())), ((V)("#e9f7fd")), ((V)("#bfe4ff")), ((V)(0.8))));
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
art_42 = Fn((V _self288, int _argc289, V o_295, V x_296, V S_297, V T_298, V[] _rest290) => {
MC[] _mc348 = _mc;
IC[] _ic300 = _ic;
V k_299 = default;
if (_self288.IsNullish) _self288 = GlobalV;
k_299 = GetC(S_297, "k", ref _ic300[51]);
if (SEqS(k_299, "none")) {
return default;
}
if (SEqS(k_299, "cards")) {
InvokeC(Arr(Arr(((V)((-20D))), ((V)(22D)), ((V)((-0.12))), ((V)("#f2c255"))), Arr(((V)(6D)), ((V)(18D)), ((V)(0.1)), ((V)("#84b6c9"))), Arr(((V)((-6D))), ((V)(40D)), ((V)(0.06)), ((V)("#e3946a"))), Arr(((V)(20D)), ((V)(38D)), ((V)((-0.08))), ((V)("#9fc684")))), "forEach", ref _mc348[56], Fn((V _arrowThis316, int _argc301, V _a303, V _a304, V _a305, V _a306, V[] _rest302) => {
MC[] _mc335 = _mc;
V cx_317 = default;
double w_318 = 0;
double h_319 = 0;
double co_320 = 0;
double si_321 = 0;
V P_322 = default;
V dx_309 = default;
V y_311 = default;
V r_313 = default;
V c_315 = default;
{ V _t307 = ListOf(_a303);
{ V _t308 = GetIdx(_t307, 0D);
dx_309 = _t308; }
{ V _t310 = GetIdx(_t307, 1D);
y_311 = _t310; }
{ V _t312 = GetIdx(_t307, 2D);
r_313 = _t312; }
{ V _t314 = GetIdx(_t307, 3D);
c_315 = _t314; }
}
cx_317 = Add(x_296, dx_309);
w_318 = 22D;
h_319 = 15D;
co_320 = FdLibm.Cos(ToNum(r_313));
si_321 = FdLibm.Sin(ToNum(r_313));
P_322 = InvokeC(Arr(Arr(((V)(((-w_318) / 2D))), ((V)(((-h_319) / 2D)))), Arr(((V)((w_318 / 2D))), ((V)(((-h_319) / 2D)))), Arr(((V)((w_318 / 2D))), ((V)((h_319 / 2D)))), Arr(((V)(((-w_318) / 2D))), ((V)((h_319 / 2D))))), "map", ref _mc335[51], FnTup((V _arrowThis334, int _argc323, V _a325, V _a326, V _a327, V _a328, V[] _rest324) => {
V a_331 = default;
V b_333 = default;
{ V _t329 = ListOf(_a325);
{ V _t330 = GetIdx(_t329, 0D);
a_331 = _t330; }
{ V _t332 = GetIdx(_t329, 1D);
b_333 = _t332; }
}
return new Tup(((V)((ToNum(Add(cx_317, ((V)((ToNum(a_331) * co_320))))) - (ToNum(b_333) * si_321)))), Add(Add(y_311, ((V)((ToNum(a_331) * si_321)))), ((V)((ToNum(b_333) * co_320)))));
}, 1, "", true));
InvokeC(o_295, "push", ref _mc335[55], Call(pd_20, V.Undef, InvokeC(K_9, "pathOf", ref _mc335[52], P_322), WH_16, ((V)("#c9bfa8")), ((V)(1D))), Call(pd_20, V.Undef, InvokeC(K_9, "pathOf", ref _mc335[54], InvokeC(P_322, "map", ref _mc335[53], FnTup((V _arrowThis347, int _argc336, V _a338, V _a339, V _a340, V _a341, V[] _rest337) => {
V a_344 = default;
V b_346 = default;
{ V _t342 = ListOf(_a338);
{ V _t343 = GetIdx(_t342, 0D);
a_344 = _t343; }
{ V _t345 = GetIdx(_t342, 1D);
b_346 = _t345; }
}
return new Tup(Add(cx_317, ((V)(((ToNum(a_344) - ToNum(cx_317)) * 0.7)))), Add(y_311, ((V)(((ToNum(b_346) - ToNum(y_311)) * 0.6)))));
}, 1, "", true))), c_315, ((V)(0D)), ((V)(0D)), ((V)(0.8))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, cx_317, ((V)(((ToNum(y_311) - (h_319 / 2D)) + 1D))), ((V)(1.8))), ((V)("#e2554a"))));
return default;
}, 1, "", true));
} else {
if (SEqS(k_299, "map")) {
Invoke(o_295, "push", Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_296) - 32D))), ((V)(14D)), ((V)(64D)), ((V)(44D)), ((V)(2D))), ((V)("#efe0bc")), ((V)("#c9b48e")), ((V)(1.2))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_296) - 22D)).S(" 30q8-10 16-2t14 4q4 10-8 12t-18-4z").End())), ((V)("#a8c88a")), ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Add(x_296, ((V)(8D)))).S(" 22q10-4 16 4t-4 10z").End())), ((V)("#a8c88a")), ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_296) - 14D)).S(" 48l8-6l8 4l10-8").End())), ((V)("none")), ((V)("#e2554a")), ((V)(1.4))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Add(x_296, ((V)(14D)))).S(" 36l3 3m0-3l-3 3").End())), ((V)("none")), ((V)("#e2554a")), ((V)(1.6))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_296) - 32D))), ((V)(14D)), ((V)(2.4))), ((V)("#b8714a"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_296, ((V)(32D))), ((V)(14D)), ((V)(2.4))), ((V)("#b8714a"))));
} else {
if (SEqS(k_299, "flowers")) {
InvokeC(o_295, "push", ref _mc348[57], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_296) - 26D))), ((V)(12D)), ((V)(52D)), ((V)(50D)), ((V)(4D))), ((V)("url(#hsWood)"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_296) - 21D))), ((V)(17D)), ((V)(42D)), ((V)(40D)), ((V)(2D))), ((V)("#fbf6e8"))));
InvokeC(Arr(Arr(((V)((-8D))), ((V)(30D)), ((V)("#e3946a"))), Arr(((V)(8D)), ((V)(26D)), ((V)("#c4a0e0"))), Arr(((V)(0D)), ((V)(42D)), ((V)("#f2c255")))), "forEach", ref _mc348[61], Fn((V _arrowThis362, int _argc349, V _a351, V _a352, V _a353, V _a354, V[] _rest350) => {
MC[] _mc363 = _mc;
V dx_357 = default;
V y_359 = default;
V c_361 = default;
{ V _t355 = ListOf(_a351);
{ V _t356 = GetIdx(_t355, 0D);
dx_357 = _t356; }
{ V _t358 = GetIdx(_t355, 1D);
y_359 = _t358; }
{ V _t360 = GetIdx(_t355, 2D);
c_361 = _t360; }
}
PushC(o_295, ref _mc363[58], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Add(x_296, dx_357)).S(" ").V(Add(y_359, ((V)(4D)))).S("Q").V(Add(Add(x_296, dx_357), ((V)(2D)))).S(" ").V(Add(y_359, ((V)(12D)))).S(" ").V(x_296).S(" 54").End())), ((V)("none")), ((V)("#7ab45c")), ((V)(1.4))));
{
double i_364 = 0;
i_364 = 0D;
while (true) {
if (!((i_364 < 5D))) break;
double a_366 = 0;
a_366 = (((i_364 / 5D) * System.Math.PI) * 2D);
PushC(o_295, ref _mc363[59], Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(Add(x_296, dx_357), ((V)((4D * FdLibm.Cos(a_366))))), Add(y_359, ((V)((4D * FdLibm.Sin(a_366))))), ((V)(3D))), c_361));
i_364++;
}
}
PushC(o_295, ref _mc363[60], Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_296, dx_357), y_359, ((V)(2D))), ((V)("#fff1a8"))));
return default;
}, 1, "", true));
} else {
if (SEqS(k_299, "clock")) {
{
double i_367 = 0;
i_367 = 0D;
while (true) {
if (!((i_367 < 12D))) break;
double a_369 = 0;
double r_370 = 0;
a_369 = (((i_367 / 12D) * System.Math.PI) * 2D);
r_370 = (NumTruthy((i_367 % 2D)) ? 26D : 32D);
PushC(o_295, ref _mc348[62], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Add(x_296, ((V)((18D * FdLibm.Cos(a_369))))))).S(" ").V(Call(f1_12, V.Undef, ((V)((36D + (18D * FdLibm.Sin(a_369))))))).S("L").V(Call(f1_12, V.Undef, Add(x_296, ((V)((r_370 * FdLibm.Cos(a_369))))))).S(" ").V(Call(f1_12, V.Undef, ((V)((36D + (r_370 * FdLibm.Sin(a_369))))))).End())), ((V)("none")), (NumTruthy((i_367 % 2D)) ? ((V)("#e2554a")) : GOLD_17), ((V)(2.4))));
PushC(o_295, ref _mc348[63], Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_296, ((V)((r_370 * FdLibm.Cos(a_369))))), ((V)((36D + (r_370 * FdLibm.Sin(a_369))))), ((V)(2.6))), ((V)((NumTruthy((i_367 % 2D)) ? "#e2554a" : "#5cc8c0")))));
i_367++;
}
}
InvokeC(o_295, "push", ref _mc348[64], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_296, ((V)(36D)), ((V)(17D))), ((V)("url(#hsClock)")), ((V)("#c9b48e")), ((V)(1.2))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_296).S(" 36L").N((ToNum(x_296) - 6D)).S(" 30").End())), ((V)("none")), ((V)("#3b2e28")), ((V)(2.4))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_296).S(" 36L").V(Add(x_296, ((V)(8D)))).S(" 27").End())), ((V)("none")), ((V)("#3b2e28")), ((V)(1.6))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_296, ((V)(36D)), ((V)(2D))), ((V)("#e2554a"))));
} else {
if (SEqS(k_299, "records")) {
InvokeC(Arr(Arr(((V)((-24D))), ((V)(28D))), Arr(((V)(2D)), ((V)(22D))), Arr(((V)(26D)), ((V)(34D)))), "forEach", ref _mc348[65], Fn((V _arrowThis383, int _argc371, V _a373, V i_377, V _a375, V _a376, V[] _rest372) => {
V dx_380 = default;
V y_382 = default;
{ V _t378 = ListOf(_a373);
{ V _t379 = GetIdx(_t378, 0D);
dx_380 = _t379; }
{ V _t381 = GetIdx(_t378, 1D);
y_382 = _t381; }
}
return Invoke(o_295, "push", Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_296, dx_380), Add(y_382, ((V)(8D))), ((V)(14D))), ((V)("#2b2b33"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_296, dx_380), Add(y_382, ((V)(8D))), ((V)(9D))), ((V)("none")), ((V)("#4a4a56")), ((V)(1D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_296, dx_380), Add(y_382, ((V)(8D))), ((V)(5D))), GetK(Arr(((V)("#e2554a")), ((V)("#ffd23f")), ((V)("#5cc8c0"))), i_377)), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_296, dx_380), Add(y_382, ((V)(8D))), ((V)(1.2))), ((V)("#2b2b33"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(Add(x_296, dx_380)) - 8D)).S(" ").V(Add(y_382, ((V)(2D)))).S("A10 10 0 0 1 ").V(Add(Add(x_296, dx_380), ((V)(2D)))).S(" ").N((ToNum(y_382) - 2D)).End())), ((V)("none")), WH_16, ((V)(1.4)), ((V)(0.5))));
}, 2, "", true));
} else {
if (SEqS(k_299, "canvas")) {
InvokeC(o_295, "push", ref _mc348[66], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_296) - 28D))), ((V)(12D)), ((V)(56D)), ((V)(50D)), ((V)(1D))), ((V)("#fbfaf6")), ((V)("#d4d0c6")), ((V)(1.2))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_296) - 8D))), ((V)(32D)), ((V)(12D))), ((V)("#e8b04a"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_296) - 2D))), ((V)(26D)), ((V)(22D)), ((V)(26D)), ((V)(1D))), ((V)("#c46a4a")), ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_296) - 24D)).S(" 54Q").V(x_296).S(" 40 ").V(Add(x_296, ((V)(24D)))).S(" 50").End())), ((V)("none")), ((V)("#5a6270")), ((V)(3D))));
} else {
if (SEqS(k_299, "rainbow")) {
InvokeC(Arr(((V)("#ff9d4a")), ((V)("#ffd66b")), ((V)("#a6f06a")), ((V)("#6ac8ff")), ((V)("#8f7bff"))), "forEach", ref _mc348[68], Fn((V _arrowThis392, int _argc384, V c_390, V i_391, V _a388, V _a389, V[] _rest385) => {
MC[] _mc394 = _mc;
double r_393 = 0;
r_393 = (30D - (ToNum(i_391) * 5.5));
PushC(o_295, ref _mc394[67], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_296) - r_393)).S(" 58A").N(r_393).S(" ").N(r_393).S(" 0 0 1 ").V(Add(x_296, ((V)(r_393)))).S(" 58").End())), ((V)("none")), c_390, ((V)(5.5))));
return default;
}, 2, "", true));
InvokeC(o_295, "push", ref _mc348[69], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_296) - 30D))), ((V)(56D)), ((V)(8D))), WH_16), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_296) - 22D))), ((V)(54D)), ((V)(9D))), WH_16), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_296, ((V)(22D))), ((V)(54D)), ((V)(9D))), WH_16), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_296, ((V)(30D))), ((V)(56D)), ((V)(8D))), WH_16));
} else {
if (SEqS(k_299, "portrait")) {
Invoke(o_295, "push", Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_296, ((V)(36D)), ((V)(26D)), ((V)(30D))), ((V)("url(#hsGold)")), ((V)("#c9961f")), ((V)(1.2))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_296, ((V)(36D)), ((V)(20D)), ((V)(24D))), ((V)("#7a1e2c"))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, x_296, ((V)(44D)), ((V)(12D)), ((V)(11D))), ((V)("#fbe3c4"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((ToNum(x_296) - 4D))), ((V)(42D)), ((V)(1.6))), ((V)("#3b2e28"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_296, ((V)(4D))), ((V)(42D)), ((V)(1.6))), ((V)("#3b2e28"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_296) - 9D)).S(" 33L").N((ToNum(x_296) - 9D)).S(" 24L").N((ToNum(x_296) - 4D)).S(" 29L").V(x_296).S(" 22L").V(Add(x_296, ((V)(4D)))).S(" 29L").V(Add(x_296, ((V)(9D)))).S(" 24L").V(Add(x_296, ((V)(9D)))).S(" 33Z").End())), GOLD_17, ((V)("#c9961f")), ((V)(1D))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_296) - 4D)).S(" 48q4 3 8 0").End())), ((V)("none")), ((V)("#c4651f")), ((V)(1.4))));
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
rust_43 = Fn((V _self395, int _argc396, V o_402, V P_403, V _a400, V _a401, V[] _rest397) => {
MC[] _mc418 = _mc;
IC[] _ic419 = _ic;
V web_404 = default;
if (_self395.IsNullish) _self395 = GlobalV;
web_404 = Fn((V _arrowThis413, int _argc405, V x_411, V s_412, V _a409, V _a410, V[] _rest406) => {
MC[] _mc417 = _mc;
JsStrBuf d_414 = null;
d_414 = JsStrBuf.Local("");
{
double i_415 = 0;
i_415 = 1D;
while (true) {
if (!((i_415 <= 3D))) break;
d_414.S("M").V(x_411).S(" ").N((i_415 * 9D)).S("Q").V(Add(x_411, ((V)(((ToNum(s_412) * i_415) * 5D))))).S(" ").N((i_415 * 6D)).S(" ").V(Add(x_411, ((V)(((ToNum(s_412) * i_415) * 9D))))).S(" 0");
i_415++;
}
}
d_414.S("M").V(x_411).S(" 0L").V(Add(x_411, ((V)((ToNum(s_412) * 30D))))).S(" 30M").V(x_411).S(" 0L").V(Add(x_411, ((V)((ToNum(s_412) * 14D))))).S(" 34M").V(x_411).S(" 0L").V(Add(x_411, ((V)((ToNum(s_412) * 34D))))).S(" 12");
PushC(o_402, ref _mc417[70], Call(pd_20, V.Undef, ((V)(d_414.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(1D)), ((V)(0.7))));
return default;
}, 2, "", true);
Call(web_404, V.Undef, ((V)(BL_22)), ((V)(1D)));
Call(web_404, V.Undef, ((V)(BR_23)), ((V)((-1D))));
InvokeC(o_402, "push", ref _mc418[71], Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(214D)), ((V)(40D)), ((V)(18D)), ((V)(12D))), ((V)("#8a6a48")), ((V)(0D)), ((V)(0D)), ((V)(0.12))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(600D)), ((V)(26D)), ((V)(14D)), ((V)(20D))), ((V)("#8a6a48")), ((V)(0D)), ((V)(0D)), ((V)(0.1))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(60D)), ((V)(120D)), ((V)(16D)), ((V)(24D))), ((V)("#8a6a48")), ((V)(0D)), ((V)(0D)), ((V)(0.1))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(790D)), ((V)(110D)), ((V)(18D)), ((V)(22D))), ((V)("#8a6a48")), ((V)(0D)), ((V)(0D)), ((V)(0.1))));
InvokeC(o_402, "push", ref _mc418[72], Call(pd_20, V.Undef, ((V)("M380 0L386 10L382 18L390 30L386 40")), ((V)("none")), Call(shade_11, V.Undef, GetC(P_403, "b0", ref _ic419[52]), ((V)(0.7))), ((V)(1.4))), Call(pd_20, V.Undef, ((V)("M660 66L652 54L656 46L648 36")), ((V)("none")), Call(shade_11, V.Undef, GetC(P_403, "b0", ref _ic419[53]), ((V)(0.7))), ((V)(1.4))), Call(pd_20, V.Undef, ((V)("M30 160L42 150L38 138L50 128")), ((V)("none")), Call(shade_11, V.Undef, GetC(P_403, "b0", ref _ic419[54]), ((V)(0.7))), ((V)(1.4))));
InvokeC(o_402, "push", ref _mc418[73], Call(pd_20, V.Undef, ((V)("M540 4Q552 8 548 22Q546 30 556 34L560 4Z")), ((V)("#f1e8d6")), Call(shade_11, V.Undef, GetC(P_403, "b0", ref _ic419[55]), ((V)(0.8))), ((V)(1D))), Call(pd_20, V.Undef, ((V)("M170 70Q176 60 186 66L190 52L172 54Z")), ((V)("#f1e8d6")), Call(shade_11, V.Undef, GetC(P_403, "b0", ref _ic419[56]), ((V)(0.8))), ((V)(1D))));
return default;
}, 2, "rust", false);
@fixed_44 = Fn((V _self420, int _argc421, V k_427, V a_428, V P_429, V o_430, V[] _rest422) => {
MC[] _mc436 = _mc;
V x_432 = default;
V T_431 = default;
if (_self420.IsNullish) _self420 = GlobalV;
T_431 = (_argc421 > 4 ? _rest422[0] : V.Undef);
x_432 = GetI(a_428, 1);
if (SEqS(k_427, "hwin")) {
double w_433 = 0;
double h_434 = 0;
double y_435 = 0;
w_433 = 54D;
h_434 = 44D;
y_435 = 22D;
Invoke(o_430, "push", Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_432) - (w_433 / 2D)) - 16D))), ((V)((y_435 - 2D))), ((V)(13D)), ((V)((h_434 + 4D))), ((V)(3D))), ((V)("#84b6c9"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, Add(Add(x_432, ((V)((w_433 / 2D)))), ((V)(3D))), ((V)((y_435 - 2D))), ((V)(13D)), ((V)((h_434 + 4D))), ((V)(3D))), ((V)("#84b6c9"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_432) - (w_433 / 2D)) - 5D))), ((V)((y_435 - 5D))), ((V)((w_433 + 10D))), ((V)((h_434 + 10D))), ((V)(8D))), CR_15), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_432) - (w_433 / 2D)))), ((V)(y_435)), ((V)(w_433)), ((V)(h_434)), ((V)(5D))), ((V)("url(#hsSky)"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_432) - 2D))), ((V)(y_435)), ((V)(4D)), ((V)(h_434)), ((V)(1D))), CR_15), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_432) - (w_433 / 2D)))), ((V)(((y_435 + (h_434 / 2D)) - 2D))), ((V)(w_433)), ((V)(4D)), ((V)(1D))), CR_15));
} else {
if (SEqS(k_427, "mirror")) {
InvokeC(o_430, "push", ref _mc436[74], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_432, ((V)(36D)), ((V)(26D))), ((V)("url(#hsWood)"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_432, ((V)(36D)), ((V)(21D))), ((V)("url(#bMirror)"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_432) - 12D)).S(" 30L").N((ToNum(x_432) - 2D)).S(" 20M").N((ToNum(x_432) - 9D)).S(" 42L").V(Add(x_432, ((V)(9D)))).S(" 24").End())), ((V)("none")), WH_16, ((V)(4D)), ((V)(0.8))));
} else {
if (SEqS(k_427, "neon")) {
PushC(T_431, ref _mc436[75], Lit(ref _sh[2], _ln[2], x_432, ((V)(54D)), GetI(a_428, 2), ((V)("#eafffb")), ((V)("#4fe0d0")), ((V)(36D)), ((V)(1D))));
}
}
}
return default;
}, 5, "fixed", false);
fence_45 = Fn((V _self437, int _argc438, V o_444, V S_445, V _a442, V _a443, V[] _rest439) => {
MC[] _mc508 = _mc;
IC[] _ic451 = _ic;
V k_446 = default;
V c_447 = default;
V posts_448 = default;
V rail_449 = default;
V hedge_450 = default;
if (_self437.IsNullish) _self437 = GlobalV;
k_446 = GetC(S_445, "k", ref _ic451[57]);
c_447 = GetC(S_445, "c", ref _ic451[58]);
posts_448 = Fn((V _arrowThis459, int _argc452, V s_458, V _a455, V _a456, V _a457, V[] _rest453) => {
JsStrBuf d_460 = null;
double N_461 = 0;
d_460 = JsStrBuf.Local("");
N_461 = (SEqS(k_446, "slat") ? 30D : 15D);
{
double i_462 = 0;
i_462 = 0D;
while (true) {
if (!((i_462 < N_461))) break;
double t0_464 = 0;
double t1_465 = 0;
Tup p_466 = default;
Tup q_467 = default;
double H_468 = 0;
double tilt_469 = 0;
double hp_470 = 0;
double hq_471 = 0;
double tip_472 = 0;
if ((SEqS(k_446, "broken") && (((i_462 == 4D) || (i_462 == 9D)) || (i_462 == 12D)))) {
goto _cont463;
}
t0_464 = ((i_462 / N_461) + (SEqS(k_446, "slat") ? 0.004 : 0.012));
t1_465 = (((i_462 + 1D) / N_461) - (SEqS(k_446, "slat") ? 0.004 : 0.012));
p_466 = CallT(sideB_25, V.Undef, s_458, ((V)(t0_464)));
q_467 = CallT(sideB_25, V.Undef, s_458, ((V)(t1_465)));
H_468 = (SEqS(k_446, "gold") ? 54D : (SEqS(k_446, "slat") ? 50D : 40D));
tilt_469 = ((SEqS(k_446, "broken") && ((i_462 % 3D) == 1D)) ? 6D : 0D);
hp_470 = (H_468 * H473(ToNum(p_466.Get(1))));
hq_471 = ((H_468 * H473(ToNum(q_467.Get(1)))) - tilt_469);
tip_472 = (SEqS(k_446, "slat") ? 0D : (SEqS(k_446, "gold") ? 12D : 7D));
d_460.S("M").V(Call(f1_12, V.Undef, p_466.Get(0))).S(" ").V(Call(f1_12, V.Undef, p_466.Get(1))).S("L").V(Call(f1_12, V.Undef, q_467.Get(0))).S(" ").V(Call(f1_12, V.Undef, q_467.Get(1))).S("L").V(Call(f1_12, V.Undef, q_467.Get(0))).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(q_467.Get(1)) - hq_471))))).S("L").V(Call(f1_12, V.Undef, ((V)((ToNum(Add(p_466.Get(0), q_467.Get(0))) / 2D))))).S(" ").V(Call(f1_12, V.Undef, ((V)((((ToNum(Add(p_466.Get(1), q_467.Get(1))) / 2D) - ((hp_470 + hq_471) / 2D)) - tip_472))))).S("L").V(Call(f1_12, V.Undef, p_466.Get(0))).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(p_466.Get(1)) - hp_470))))).S("Z");
_cont463: ;
i_462++;
}
}
return ((V)(d_460.Str));
return default;
}, 1, "", true);
rail_449 = Fn((V _arrowThis483, int _argc475, V s_481, V f_482, V _a479, V _a480, V[] _rest476) => {
Tup p_484 = default;
Tup q_485 = default;
p_484 = CallT(sideB_25, V.Undef, s_481, ((V)(0D)));
q_485 = CallT(sideB_25, V.Undef, s_481, ((V)(1D)));
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, p_484.Get(0))).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(p_484.Get(1)) - ((40D * ToNum(f_482)) * H473(ToNum(p_484.Get(1))))))))).S("L").V(Call(f1_12, V.Undef, q_485.Get(0))).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(q_485.Get(1)) - ((40D * ToNum(f_482)) * H473(ToNum(q_485.Get(1))))))))).End()));
return default;
}, 2, "", true);
hedge_450 = Fn((V _arrowThis493, int _argc486, V s_492, V _a489, V _a490, V _a491, V[] _rest487) => {
JsStrBuf d_494 = null;
d_494 = JsStrBuf.Local("");
{
double i_495 = 0;
i_495 = 0D;
while (true) {
if (!((i_495 < 7D))) break;
Tup p_497 = default;
double r_498 = 0;
p_497 = CallT(sideB_25, V.Undef, s_492, ((V)(((i_495 + 0.5) / 7D))));
r_498 = (18D * H473(ToNum(p_497.Get(1))));
d_494.V(Call(circ_13, V.Undef, Add(p_497.Get(0), ((V)((SEqS(s_492, "L") ? ((-r_498) * 0.4) : (r_498 * 0.4))))), ((V)((ToNum(p_497.Get(1)) - (46D * H473(ToNum(p_497.Get(1))))))), ((V)(r_498))));
i_495++;
}
}
return ((V)(d_494.Str));
return default;
}, 1, "", true);
if (SEqS(k_446, "hedge")) {
InvokeC(Arr(((V)("L")), ((V)("R"))), "forEach", ref _mc508[77], Fn((V _arrowThis506, int _argc499, V s_505, V _a502, V _a503, V _a504, V[] _rest500) => {
MC[] _mc507 = _mc;
return PushC(o_444, ref _mc507[76], Call(pd_20, V.Undef, Call(hedge_450, V.Undef, s_505), ((V)("#7ab45c")), ((V)("#4f8a40")), ((V)(2.5))));
}, 1, "", true));
InvokeC(o_444, "push", ref _mc508[78], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(95D)), ((V)(0D)), ((V)(662D)), ((V)(9D)), ((V)(0D))), ((V)("#c4651f"))), Call(pd_20, V.Undef, ((V)("M95 9H757")), ((V)("none")), ((V)("#9a4a14")), ((V)(2D))));
return default;
}
InvokeC(Arr(((V)("L")), ((V)("R"))), "forEach", ref _mc508[84], Fn((V _arrowThis516, int _argc509, V s_515, V _a512, V _a513, V _a514, V[] _rest510) => {
MC[] _mc517 = _mc;
PushC(o_444, ref _mc517[79], Call(pd_20, V.Undef, Call(hedge_450, V.Undef, s_515), ((V)((SEqS(k_446, "broken") ? "#93a86a" : "#7ab45c"))), ((V)((SEqS(k_446, "broken") ? "#6c7f48" : "#4f8a40"))), ((V)(2.5))));
if (!SEqS(k_446, "slat")) {
PushC(o_444, ref _mc517[80], Call(pd_20, V.Undef, Add(Call(rail_449, V.Undef, s_515, ((V)(0.35))), Call(rail_449, V.Undef, s_515, ((V)(0.7)))), ((V)("none")), Call(shade_11, V.Undef, c_447, ((V)(0.78))), ((V)(4D))));
}
PushC(o_444, ref _mc517[81], Call(pd_20, V.Undef, Call(posts_448, V.Undef, s_515), c_447, Call(shade_11, V.Undef, c_447, ((V)(0.75))), ((V)(1.2))));
if (SEqS(k_446, "cane")) {
JsStrBuf d_518 = null;
d_518 = JsStrBuf.Local("");
{
double i_519 = 0;
i_519 = 0D;
while (true) {
if (!((i_519 < 15D))) break;
Tup p_521 = default;
p_521 = CallT(sideB_25, V.Undef, s_515, ((V)(((i_519 + 0.5) / 15D))));
{
double j_522 = 0;
j_522 = 1D;
while (true) {
if (!((j_522 < 4D))) break;
d_518.S("M").V(Call(f1_12, V.Undef, ((V)((ToNum(p_521.Get(0)) - 4D))))).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(p_521.Get(1)) - ((j_522 * 11D) * H473(ToNum(p_521.Get(1))))))))).S("l8 -4");
j_522++;
}
}
i_519++;
}
}
PushC(o_444, ref _mc517[82], Call(pd_20, V.Undef, ((V)(d_518.Str)), ((V)("none")), ((V)("#e2554a")), ((V)(3D))));
}
if (SEqS(k_446, "gold")) {
JsStrBuf d_524 = null;
d_524 = JsStrBuf.Local("");
{
double i_525 = 0;
i_525 = 0D;
while (true) {
if (!((i_525 < 15D))) break;
Tup p_527 = default;
p_527 = CallT(sideB_25, V.Undef, s_515, ((V)(((i_525 + 0.5) / 15D))));
d_524.V(Call(circ_13, V.Undef, p_527.Get(0), ((V)((ToNum(p_527.Get(1)) - (62D * H473(ToNum(p_527.Get(1))))))), ((V)((3.4 * H473(ToNum(p_527.Get(1))))))));
i_525++;
}
}
PushC(o_444, ref _mc517[83], Call(pd_20, V.Undef, ((V)(d_524.Str)), ((V)("url(#hsGold)"))));
}
return default;
}, 1, "", true));
if (SEqS(k_446, "broken")) {
InvokeC(o_444, "push", ref _mc508[85], Call(pd_20, V.Undef, ((V)("M40 230l20 -6l4 4l-20 7z")), Call(shade_11, V.Undef, c_447, ((V)(0.85))), Call(shade_11, V.Undef, c_447, ((V)(0.6))), ((V)(1D))), Call(pd_20, V.Undef, ((V)("M800 220l-22 -4l-2 5l22 5z")), Call(shade_11, V.Undef, c_447, ((V)(0.85))), Call(shade_11, V.Undef, c_447, ((V)(0.6))), ((V)(1D))));
}
InvokeC(o_444, "push", ref _mc508[86], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(95D)), ((V)(0D)), ((V)(662D)), ((V)(9D)), ((V)(0D))), ((V)("#c4651f"))), Call(pd_20, V.Undef, ((V)("M95 9H757")), ((V)("none")), ((V)("#9a4a14")), ((V)(2D))));
return default;
}, 2, "fence", false);
ylights_47 = Fn((V _self528, int _argc529, V o_535, V S_536, V _a533, V _a534, V[] _rest530) => {
MC[] _mc572 = _mc;
IC[] _ic539 = _ic;
V C_537 = default;
V W_538 = default;
if (_self528.IsNullish) _self528 = GlobalV;
if (SEqS(GetC(S_536, "k", ref _ic539[59]), "none")) {
return default;
}
C_537 = Arr(((V)("#ff9d4a")), ((V)("#ffd66b")), ((V)("#a6f06a")), ((V)("#6ac8ff")), ((V)("#8f7bff")), ((V)("#4fe0d0")));
W_538 = ((V)("#5a4a40"));
if (SEqS(GetC(S_536, "k", ref _ic539[60]), "fairy")) {
InvokeC(Arr(Arr(((V)(105D)), ((V)(8D)), ((V)(30D)), ((V)(747D)), ((V)(8D))), Arr(((V)(105D)), ((V)(20D)), ((V)(46D)), ((V)(747D)), ((V)(20D))), Arr(((V)(0D)), ((V)(60D)), ((V)(90D)), ((V)(100D)), ((V)(30D))), Arr(((V)(852D)), ((V)(60D)), ((V)(90D)), ((V)(752D)), ((V)(30D)))), "forEach", ref _mc572[89], Fn((V _arrowThis558, int _argc540, V _a542, V r_546, V _a544, V _a545, V[] _rest541) => {
MC[] _mc561 = _mc;
double xm_559 = 0;
double N_560 = 0;
V x0_549 = default;
V y0_551 = default;
V ym_553 = default;
V x1_555 = default;
V y1_557 = default;
{ V _t547 = ListOf(_a542);
{ V _t548 = GetIdx(_t547, 0D);
x0_549 = _t548; }
{ V _t550 = GetIdx(_t547, 1D);
y0_551 = _t550; }
{ V _t552 = GetIdx(_t547, 2D);
ym_553 = _t552; }
{ V _t554 = GetIdx(_t547, 3D);
x1_555 = _t554; }
{ V _t556 = GetIdx(_t547, 4D);
y1_557 = _t556; }
}
xm_559 = (ToNum(Add(x0_549, x1_555)) / 2D);
PushC(o_535, ref _mc561[87], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x0_549).S(" ").V(y0_551).S("Q").N(xm_559).S(" ").V(ym_553).S(" ").V(x1_555).S(" ").V(y1_557).End())), ((V)("none")), ((V)("#6a5a4a")), ((V)(0.8)), ((V)(0.7))));
N_560 = (LtN(r_546, 2D) ? 34D : 8D);
{
double n_562 = 0;
n_562 = 0D;
while (true) {
if (!((n_562 < N_560))) break;
double t_564 = 0;
double bx_565 = 0;
double by_566 = 0;
t_564 = ((n_562 + 0.5) / N_560);
bx_565 = H567(t_564, ToNum(x0_549), xm_559, ToNum(x1_555));
by_566 = (H567(t_564, ToNum(y0_551), ToNum(ym_553), ToNum(y1_557)) + 1.5);
InvokeC(o_535, "push", ref _mc561[88], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(bx_565)), ((V)(by_566)), ((V)(5D))), ((V)("#fff4c8")), ((V)(0D)), ((V)(0D)), ((V)(0.22))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(bx_565)), ((V)(by_566)), ((V)(1.7))), ((V)("#fffbe6"))));
n_562++;
}
}
return default;
}, 2, "", true));
return default;
}
if (SEqS(GetC(S_536, "k", ref _ic539[61]), "festoon")) {
InvokeC(Arr(Arr(((V)(105D)), ((V)(6D)), ((V)(50D)), ((V)(520D)), ((V)(10D))), Arr(((V)(332D)), ((V)(10D)), ((V)(54D)), ((V)(747D)), ((V)(6D)))), "forEach", ref _mc572[91], Fn((V _arrowThis590, int _argc573, V _a575, V _a576, V _a577, V _a578, V[] _rest574) => {
MC[] _mc592 = _mc;
double xm_591 = 0;
V x0_581 = default;
V y0_583 = default;
V ym_585 = default;
V x1_587 = default;
V y1_589 = default;
{ V _t579 = ListOf(_a575);
{ V _t580 = GetIdx(_t579, 0D);
x0_581 = _t580; }
{ V _t582 = GetIdx(_t579, 1D);
y0_583 = _t582; }
{ V _t584 = GetIdx(_t579, 2D);
ym_585 = _t584; }
{ V _t586 = GetIdx(_t579, 3D);
x1_587 = _t586; }
{ V _t588 = GetIdx(_t579, 4D);
y1_589 = _t588; }
}
xm_591 = (ToNum(Add(x0_581, x1_587)) / 2D);
PushC(o_535, ref _mc592[90], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x0_581).S(" ").V(y0_583).S("Q").N(xm_591).S(" ").V(ym_585).S(" ").V(x1_587).S(" ").V(y1_589).End())), ((V)("none")), ((V)("#2c2d31")), ((V)(1.4))));
{
double n_593 = 0;
n_593 = 0D;
while (true) {
if (!((n_593 < 10D))) break;
double t_595 = 0;
double bx_596 = 0;
double by_597 = 0;
t_595 = ((n_593 + 0.5) / 10D);
bx_596 = H567(t_595, ToNum(x0_581), xm_591, ToNum(x1_587));
by_597 = H567(t_595, ToNum(y0_583), ToNum(ym_585), ToNum(y1_589));
Invoke(o_535, "push", Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, ((V)(bx_596)))).S(" ").V(Call(f1_12, V.Undef, ((V)(by_597)))).S("v4").End())), ((V)("none")), ((V)("#2c2d31")), ((V)(1.4))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((bx_596 - 2.4))), ((V)((by_597 + 3D))), ((V)(4.8)), ((V)(4D)), ((V)(1D))), ((V)("#2c2d31"))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(bx_596)), ((V)((by_597 + 12D))), ((V)(12D))), ((V)("#ffe9a0")), ((V)(0D)), ((V)(0D)), ((V)(0.2))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(bx_596)), ((V)((by_597 + 12D))), ((V)(4.2)), ((V)(5.6))), ((V)("#fff1b8")), ((V)("#e2b14a")), ((V)(0.8))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)((bx_596 - 1.4))), ((V)((by_597 + 10D))), ((V)(1.2)), ((V)(2D))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.85))));
n_593++;
}
}
return default;
}, 1, "", true));
return default;
}
if (SEqS(GetC(S_536, "k", ref _ic539[62]), "lantern")) {
PushC(o_535, ref _mc572[92], Call(pd_20, V.Undef, ((V)("M105 10Q426 40 747 10")), ((V)("none")), W_538, ((V)(1.2))));
{
double n_598 = 0;
n_598 = 0D;
while (true) {
if (!((n_598 < 9D))) break;
double t_600 = 0;
double bx_601 = 0;
double by_602 = 0;
V c_603 = default;
double h_604 = 0;
t_600 = ((n_598 + 0.5) / 9D);
bx_601 = H567(t_600, 105D, 426D, 747D);
by_602 = H567(t_600, 10D, 40D, 10D);
c_603 = GetIdx(C_537, (n_598 % 6D));
h_604 = (13D + ((n_598 % 3D) * 3D));
Invoke(o_535, "push", Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, ((V)(bx_601)))).S(" ").V(Call(f1_12, V.Undef, ((V)(by_602)))).S("v5").End())), ((V)("none")), W_538, ((V)(1D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(bx_601)), ((V)(((by_602 + 6D) + h_604))), ((V)((h_604 + 8D)))), c_603, ((V)(0D)), ((V)(0D)), ((V)(0.18))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(bx_601)), ((V)(((by_602 + 6D) + h_604))), ((V)((h_604 * 0.9))), ((V)(h_604))), c_603, Call(shade_11, V.Undef, c_603, ((V)(0.7))), ((V)(1D))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, ((V)((bx_601 - (h_604 * 0.9)))))).S(" ").V(Call(f1_12, V.Undef, ((V)(((by_602 + 6D) + h_604))))).S("H").V(Call(f1_12, V.Undef, ((V)((bx_601 + (h_604 * 0.9)))))).S("M").V(Call(f1_12, V.Undef, ((V)((bx_601 - (h_604 * 0.8)))))).S(" ").V(Call(f1_12, V.Undef, ((V)(((by_602 + 6D) + (h_604 * 0.55)))))).S("H").V(Call(f1_12, V.Undef, ((V)((bx_601 + (h_604 * 0.8)))))).S("M").V(Call(f1_12, V.Undef, ((V)((bx_601 - (h_604 * 0.8)))))).S(" ").V(Call(f1_12, V.Undef, ((V)(((by_602 + 6D) + (h_604 * 1.45)))))).S("H").V(Call(f1_12, V.Undef, ((V)((bx_601 + (h_604 * 0.8)))))).End())), ((V)("none")), Call(shade_11, V.Undef, c_603, ((V)(0.75))), ((V)(0.8))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((bx_601 - 4D))), ((V)((by_602 + 4D))), ((V)(8D)), ((V)(3D)), ((V)(1D))), ((V)("#2c2d31"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((bx_601 - 4D))), ((V)(((by_602 + 5D) + (h_604 * 2D)))), ((V)(8D)), ((V)(3D)), ((V)(1D))), ((V)("#2c2d31"))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)((bx_601 - (h_604 * 0.35)))), ((V)(((by_602 + 6D) + (h_604 * 0.6)))), ((V)((h_604 * 0.22))), ((V)((h_604 * 0.3)))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.45))));
n_598++;
}
}
return default;
}
if (SEqS(GetC(S_536, "k", ref _ic539[63]), "torch")) {
InvokeC(Arr(Arr(((V)(30D)), ((V)(150D))), Arr(((V)(70D)), ((V)(92D))), Arr(((V)(782D)), ((V)(92D))), Arr(((V)(822D)), ((V)(150D))), Arr(((V)(140D)), ((V)(30D))), Arr(((V)(712D)), ((V)(30D)))), "forEach", ref _mc572[93], Fn((V _arrowThis616, int _argc605, V _a607, V _a608, V _a609, V _a610, V[] _rest606) => {
V x_613 = default;
V y_615 = default;
{ V _t611 = ListOf(_a607);
{ V _t612 = GetIdx(_t611, 0D);
x_613 = _t612; }
{ V _t614 = GetIdx(_t611, 1D);
y_615 = _t614; }
}
Invoke(o_535, "push", Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_613) - 2D))), ((V)((ToNum(y_615) - 10D))), ((V)(4D)), ((V)(74D)), ((V)(2D))), ((V)("#8a6a3e")), ((V)("#5a4020")), ((V)(0.8))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_613) - 2D)).S(" ").V(Add(y_615, ((V)(6D)))).S("h4M").N((ToNum(x_613) - 2D)).S(" ").V(Add(y_615, ((V)(24D)))).S("h4").End())), ((V)("none")), ((V)("#5a4020")), ((V)(1D))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_613) - 7D)).S(" ").N((ToNum(y_615) - 22D)).S("L").V(Add(x_613, ((V)(7D)))).S(" ").N((ToNum(y_615) - 22D)).S("L").V(Add(x_613, ((V)(4D)))).S(" ").N((ToNum(y_615) - 8D)).S("L").N((ToNum(x_613) - 4D)).S(" ").N((ToNum(y_615) - 8D)).S("Z").End())), GOLD_17, ((V)("#8a5d00")), ((V)(1D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_613, ((V)((ToNum(y_615) - 34D))), ((V)(22D))), ((V)("#ffb340")), ((V)(0D)), ((V)(0D)), ((V)(0.18))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_613).S(" ").N((ToNum(y_615) - 46D)).S("C").V(Add(x_613, ((V)(9D)))).S(" ").N((ToNum(y_615) - 34D)).S(" ").V(Add(x_613, ((V)(7D)))).S(" ").N((ToNum(y_615) - 24D)).S(" ").V(x_613).S(" ").N((ToNum(y_615) - 22D)).S("C").N((ToNum(x_613) - 7D)).S(" ").N((ToNum(y_615) - 24D)).S(" ").N((ToNum(x_613) - 9D)).S(" ").N((ToNum(y_615) - 34D)).S(" ").V(x_613).S(" ").N((ToNum(y_615) - 46D)).S("Z").End())), ((V)("#ff9d2a"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_613).S(" ").N((ToNum(y_615) - 38D)).S("C").V(Add(x_613, ((V)(4D)))).S(" ").N((ToNum(y_615) - 31D)).S(" ").V(Add(x_613, ((V)(3D)))).S(" ").N((ToNum(y_615) - 25D)).S(" ").V(x_613).S(" ").N((ToNum(y_615) - 24D)).S("C").N((ToNum(x_613) - 3D)).S(" ").N((ToNum(y_615) - 25D)).S(" ").N((ToNum(x_613) - 4D)).S(" ").N((ToNum(y_615) - 31D)).S(" ").V(x_613).S(" ").N((ToNum(y_615) - 38D)).S("Z").End())), ((V)("#ffe9a0"))));
return default;
}, 1, "", true));
return default;
}
InvokeC(o_535, "push", ref _mc572[94], Call(pd_20, V.Undef, ((V)("M105 14Q426 44 747 14")), ((V)("none")), ((V)("#5a4a40")), ((V)(1.6))), Call(pd_20, V.Undef, ((V)("M0 70Q50 96 100 40")), ((V)("none")), ((V)("#5a4a40")), ((V)(1.6))), Call(pd_20, V.Undef, ((V)("M852 70Q802 96 752 40")), ((V)("none")), ((V)("#5a4a40")), ((V)(1.6))));
{
double n_617 = 0;
n_617 = 0D;
while (true) {
if (!((n_617 < 18D))) break;
double t_619 = 0;
double bx_620 = 0;
double by_621 = 0;
t_619 = ((n_617 + 0.5) / 18D);
bx_620 = (((((1D - t_619) * (1D - t_619)) * 105D) + (((2D * (1D - t_619)) * t_619) * 426D)) + ((t_619 * t_619) * 747D));
by_621 = ((((((1D - t_619) * (1D - t_619)) * 14D) + (((2D * (1D - t_619)) * t_619) * 44D)) + ((t_619 * t_619) * 14D)) + 6D);
InvokeC(o_535, "push", ref _mc572[95], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(bx_620)), ((V)(by_621)), ((V)(9D))), GetIdx(C_537, (n_617 % 6D)), ((V)(0D)), ((V)(0D)), ((V)(0.25))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(bx_620)), ((V)(by_621)), ((V)(3.6)), ((V)(5D))), GetIdx(C_537, (n_617 % 6D)), Call(shade_11, V.Undef, GetIdx(C_537, (n_617 % 6D)), ((V)(0.75))), ((V)(0.8))));
n_617++;
}
}
return default;
}, 2, "ylights", false);
outl_51 = Fn((V _self622, int _argc623, V sh_629, V ua_630, V ub_631, V vb_632, V[] _rest624) => {
MC[] _mc638 = _mc;
V P_634 = default;
double m_635 = 0;
double hw_636 = 0;
V vt_633 = default;
if (_self622.IsNullish) _self622 = GlobalV;
vt_633 = (_argc623 > 4 ? _rest624[0] : V.Undef);
P_634 = Arr(Arr(ua_630, vb_632), Arr(ub_631, vb_632));
m_635 = (ToNum(Add(ua_630, ub_631)) / 2D);
hw_636 = ((ToNum(ub_631) - ToNum(ua_630)) / 2D);
if (SEqS(sh_629, "arch")) {
V vs_637 = default;
vs_637 = Add(vb_632, ((V)(((ToNum(vt_633) - ToNum(vb_632)) * 0.64))));
PushC(P_634, ref _mc638[96], Arr(ub_631, vs_637));
{
double i_639 = 0;
i_639 = 1D;
while (true) {
if (!((i_639 < 14D))) break;
double an_641 = 0;
an_641 = ((i_639 / 14D) * System.Math.PI);
PushC(P_634, ref _mc638[97], Arr(((V)((m_635 + (hw_636 * FdLibm.Cos(an_641))))), Add(vs_637, ((V)(((ToNum(vt_633) - ToNum(vs_637)) * FdLibm.Sin(an_641)))))));
i_639++;
}
}
PushC(P_634, ref _mc638[98], Arr(ua_630, vs_637));
} else {
if (SEqS(sh_629, "round")) {
double ru_642 = 0;
double rv_643 = 0;
ru_642 = (hw_636 * 0.42);
rv_643 = ((ToNum(vt_633) - ToNum(vb_632)) * 0.16);
{
double i_644 = 0;
i_644 = 0D;
while (true) {
if (!((i_644 <= 5D))) break;
double an_646 = 0;
an_646 = (((i_644 / 5D) * System.Math.PI) / 2D);
PushC(P_634, ref _mc638[99], Arr(((V)(((ToNum(ub_631) - ru_642) + (ru_642 * FdLibm.Cos(an_646))))), ((V)(((ToNum(vt_633) - rv_643) + (rv_643 * FdLibm.Sin(an_646)))))));
i_644++;
}
}
{
double i_647 = 0;
i_647 = 0D;
while (true) {
if (!((i_647 <= 5D))) break;
double an_649 = 0;
an_649 = ((System.Math.PI / 2D) + (((i_647 / 5D) * System.Math.PI) / 2D));
PushC(P_634, ref _mc638[100], Arr(Add(Add(ua_630, ((V)(ru_642))), ((V)((ru_642 * FdLibm.Cos(an_649))))), ((V)(((ToNum(vt_633) - rv_643) + (rv_643 * FdLibm.Sin(an_649)))))));
i_647++;
}
}
} else {
InvokeC(P_634, "push", ref _mc638[101], Arr(ub_631, vt_633), Arr(ua_630, vt_633));
}
}
return P_634;
return default;
}, 5, "outl", false);
door_54 = Fn((V _self650, int _argc651, V dd_657, V P_658, V o_659, V T_660, V[] _rest652) => {
MC[] _mc742 = _mc;
IC[] _ic690 = _ic;
V dark_665 = default;
V k_666 = default;
V side_667 = default;
V x_668 = default;
V isUp_669 = default;
V isDn_670 = default;
double @base_671 = 0;
double vh_672 = 0;
double t0_673 = 0;
double t1_674 = 0;
V M_675 = default;
V pth_676 = default;
V ln_677 = default;
V special_678 = default;
V sh_679 = default;
double du_680 = 0;
double vt_681 = 0;
double fT_682 = 0;
V frame_683 = default;
V inner_684 = default;
double sc_685 = 0;
V st_686 = default;
double tm_687 = 0;
double y_688 = 0;
V ex_689 = default;
V R_661 = default;
V sp_662 = default;
V lockLv_663 = default;
V noLab_664 = default;
if (_self650.IsNullish) _self650 = GlobalV;
R_661 = (_argc651 > 4 ? _rest652[0] : V.Undef);
sp_662 = (_argc651 > 5 ? _rest652[1] : V.Undef);
lockLv_663 = (_argc651 > 6 ? _rest652[2] : V.Undef);
noLab_664 = (_argc651 > 7 ? _rest652[3] : V.Undef);
dark_665 = GetC(R_661, "dark", ref _ic690[64]);
k_666 = (GetC(sp_662, "k", ref _ic690[65]) is var _t691 && Truthy(_t691) ? _t691 : ((V)("arch")));
side_667 = (!SEqS(GetC(dd_657, "s", ref _ic690[66]), "B") ? V.True : V.False);
x_668 = GetC(dd_657, "x", ref _ic690[67]);
isUp_669 = ((!(Truthy(side_667)) && SEqS(GetC(dd_657, "k", ref _ic690[68]), "up")) ? V.True : V.False);
isDn_670 = ((!(Truthy(side_667)) && SEqS(GetC(dd_657, "k", ref _ic690[69]), "down")) ? V.True : V.False);
@base_671 = 100D;
vh_672 = 74D;
t0_673 = 0.4;
t1_674 = 0.68;
M_675 = (Truthy(side_667) ? FnTup((V _arrowThis700, int _argc692, V u_698, V v_699, V _a696, V _a697, V[] _rest693) => {
IC[] _ic702 = _ic;
Tup p_701 = default;
p_701 = CallT(sideB_25, V.Undef, GetC(dd_657, "s", ref _ic702[70]), ((V)((t0_673 + ((t1_674 - t0_673) * ToNum(u_698))))));
return new Tup(p_701.Get(0), ((V)((ToNum(p_701.Get(1)) - ((72D * H473(ToNum(p_701.Get(1)))) * ToNum(v_699))))));
return default;
}, 2, "", true) : FnTup((V _arrowThis711, int _argc703, V u_709, V v_710, V _a707, V _a708, V[] _rest704) => {
return new Tup(((V)(((ToNum(x_668) - 31D) + (62D * ToNum(u_709))))), ((V)((@base_671 - (vh_672 * ToNum(v_710))))));
}, 2, "", true));
pth_676 = Fn((V _arrowThis719, int _argc712, V pts_718, V _a715, V _a716, V _a717, V[] _rest713) => {
MC[] _mc729 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_718, "map", ref _mc729[102], Fn((V _arrowThis727, int _argc720, V q_726, V _a723, V _a724, V _a725, V[] _rest721) => {
Tup p_728 = default;
p_728 = CallT(M_675, V.Undef, GetI(q_726, 0), GetI(q_726, 1));
return ((V)(JsStrBuf.Begin().V(Call(f1_12, V.Undef, p_728.Get(0))).S(" ").V(Call(f1_12, V.Undef, p_728.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc729[103], ((V)("L")))).S("Z").End()));
}, 1, "", true);
ln_677 = Fn((V _arrowThis738, int _argc730, V a_736, V b_737, V _a734, V _a735, V[] _rest731) => {
Tup p_739 = default;
Tup q_740 = default;
p_739 = CallT(M_675, V.Undef, GetI(a_736, 0), GetI(a_736, 1));
q_740 = CallT(M_675, V.Undef, GetI(b_737, 0), GetI(b_737, 1));
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, p_739.Get(0))).S(" ").V(Call(f1_12, V.Undef, p_739.Get(1))).S("L").V(Call(f1_12, V.Undef, q_740.Get(0))).S(" ").V(Call(f1_12, V.Undef, q_740.Get(1))).End()));
return default;
}, 2, "", true);
special_678 = ((!(Truthy(side_667)) && ((SEqS(GetC(dd_657, "k", ref _ic690[71]), "up") || SEqS(GetC(dd_657, "k", ref _ic690[72]), "down")) || SEqS(GetC(dd_657, "k", ref _ic690[73]), "glass"))) ? V.True : V.False);
sh_679 = (Truthy(special_678) ? ((V)("arch")) : (GetK(SHAPE_50, k_666) is var _t741 && Truthy(_t741) ? _t741 : ((V)("arch"))));
du_680 = (Truthy(side_667) ? (0.03 / 0.28) : (5D / 62D));
vt_681 = (Truthy(side_667) ? 1D : 1D);
fT_682 = (Truthy(side_667) ? 1.08 : (80D / 74D));
frame_683 = Call(pth_676, V.Undef, Call(outl_51, V.Undef, sh_679, ((V)((-du_680))), ((V)((1D + du_680))), ((V)(0D)), ((V)(fT_682))));
inner_684 = Call(pth_676, V.Undef, Call(outl_51, V.Undef, sh_679, ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(vt_681))));
sc_685 = (Truthy(side_667) ? H473(ToNum(CallT(M_675, V.Undef, ((V)(0.5)), ((V)(0D))).Get(1))) : 1D);
st_686 = V.Null;
if (Truthy(isDn_670)) {
st_686 = Call(downStairs_67, V.Undef, o_659, x_668, lockLv_663, dark_665);
} else {
if (Truthy(dark_665)) {
PushC(o_659, ref _mc742[104], Call(pd_20, V.Undef, frame_683, ((V)("#4fe0d0")), ((V)("#4fe0d0")), ((V)(6D)), ((V)(0.35))));
}
PushC(o_659, ref _mc742[105], Call(pd_20, V.Undef, frame_683, (SEqS(k_666, "palace") ? GOLD_17 : GetC(P_658, "trim", ref _ic690[74])), Call(shade_11, V.Undef, (Truthy(dark_665) ? ((V)("#4fe0d0")) : GetC(P_658, "trim", ref _ic690[75])), ((V)(0.8))), ((V)(1.5))));
}
if (Truthy(special_678)) {
if (Truthy(isUp_669)) {
PushC(o_659, ref _mc742[106], Call(pd_20, V.Undef, inner_684, ((V)("#3a2414"))));
{
double i_743 = 0;
i_743 = 0D;
while (true) {
if (!((i_743 < 5D))) break;
PushC(o_659, ref _mc742[107], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(x_668) - 27D) + (i_743 * 3D)))), ((V)((@base_671 - ((i_743 + 1D) * 8.5)))), ((V)((54D - (i_743 * 6D)))), ((V)(8.5)), ((V)(1D))), Call(shade_11, V.Undef, ((V)((NumTruthy((i_743 % 2D)) ? "#a86b36" : "#c98d58"))), ((V)((1D - (i_743 * 0.1)))))));
i_743++;
}
}
} else {
if (Truthy(isDn_670)) {

} else {
if (SEqS(GetC(dd_657, "k", ref _ic690[76]), "glass")) {
InvokeC(o_659, "push", ref _mc742[108], Call(pd_20, V.Undef, inner_684, ((V)("url(#hsSky)"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_668) - 31D)).S(" 84Q").N((ToNum(x_668) - 10D)).S(" 72 ").V(Add(x_668, ((V)(8D)))).S(" 80T").V(Add(x_668, ((V)(31D)))).S(" 78V100H").N((ToNum(x_668) - 31D)).S("Z").End())), ((V)("#a8d08a"))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_668).S(" 26V100M").N((ToNum(x_668) - 31D)).S(" 62H").V(Add(x_668, ((V)(31D)))).End())), ((V)("none")), GetC(P_658, "trim", ref _ic690[77]), ((V)(4D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_668, ((V)(24D))), ((V)(66D)), ((V)(3.5))), ((V)("url(#hsGold)"))));
}
}
}
} else {
V D_745 = default;
V DL_746 = default;
D_745 = GetC(P_658, "door", ref _ic690[78]);
DL_746 = GetC(P_658, "doorL", ref _ic690[79]);
PushC(o_659, ref _mc742[109], Call(pd_20, V.Undef, inner_684, D_745));
if ((SEqS(k_666, "plank") || SEqS(k_666, "scuff"))) {
InvokeC(o_659, "push", ref _mc742[110], Call(pd_20, V.Undef, Add(Add(Call(ln_677, V.Undef, Arr(((V)(0.25)), ((V)(0D))), Arr(((V)(0.25)), ((V)(1D)))), Call(ln_677, V.Undef, Arr(((V)(0.5)), ((V)(0D))), Arr(((V)(0.5)), ((V)(1D))))), Call(ln_677, V.Undef, Arr(((V)(0.75)), ((V)(0D))), Arr(((V)(0.75)), ((V)(1D))))), ((V)("none")), Call(shade_11, V.Undef, D_745, ((V)(0.78))), ((V)(1.4))), Call(pd_20, V.Undef, Call(pth_676, V.Undef, Call(box2_53, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0.27)), ((V)(0.35)))), Call(shade_11, V.Undef, D_745, ((V)(0.85)))), Call(pd_20, V.Undef, Call(pth_676, V.Undef, Call(box2_53, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0.68)), ((V)(0.76)))), Call(shade_11, V.Undef, D_745, ((V)(0.85)))), Call(pd_20, V.Undef, Call(ln_677, V.Undef, Arr(((V)(0D)), ((V)(0.31))), Arr(((V)(1D)), ((V)(0.72)))), ((V)("none")), Call(shade_11, V.Undef, D_745, ((V)(0.82))), ((V)(3D))));
if (SEqS(k_666, "scuff")) {
PushC(o_659, ref _mc742[111], Call(pd_20, V.Undef, Add(Call(ln_677, V.Undef, Arr(((V)(0.15)), ((V)(0.5))), Arr(((V)(0.32)), ((V)(0.46)))), Call(ln_677, V.Undef, Arr(((V)(0.6)), ((V)(0.15))), Arr(((V)(0.8)), ((V)(0.19))))), ((V)("none")), Call(shade_11, V.Undef, D_745, ((V)(0.62))), ((V)(1.4))));
}
} else {
if (SEqS(k_666, "jet")) {
InvokeC(o_659, "push", ref _mc742[112], Call(pd_20, V.Undef, Call(pth_676, V.Undef, Call(ell2_52, V.Undef, ((V)(0.5)), ((V)(0.66)), ((V)(0.24)), ((V)(0.16)))), ((V)("url(#hsSky)")), ((V)("#d5dde2")), ((V)((3D * sc_685)))), Call(pd_20, V.Undef, Call(pth_676, V.Undef, Call(box2_53, V.Undef, ((V)(0.14)), ((V)(0.86)), ((V)(0.3)), ((V)(0.34)))), DL_746), Call(pd_20, V.Undef, Call(pth_676, V.Undef, Call(box2_53, V.Undef, ((V)(0.14)), ((V)(0.86)), ((V)(0.2)), ((V)(0.24)))), DL_746));
} else {
if (SEqS(k_666, "flush")) {
InvokeC(o_659, "push", ref _mc742[113], Call(pd_20, V.Undef, Call(ln_677, V.Undef, Arr(((V)(0.12)), ((V)(0.02))), Arr(((V)(0.12)), ((V)(0.98)))), ((V)("none")), Call(shade_11, V.Undef, D_745, ((V)(0.9))), ((V)(1D))), Call(pd_20, V.Undef, Call(pth_676, V.Undef, Call(box2_53, V.Undef, ((V)(0.8)), ((V)(0.86)), ((V)(0.38)), ((V)(0.64)))), ((V)("#2c2d31"))));
} else {
if (SEqS(k_666, "ginger")) {
JsStrBuf z_747 = null;
PushC(o_659, ref _mc742[114], Call(pd_20, V.Undef, Call(pth_676, V.Undef, Call(outl_51, V.Undef, ((V)("arch")), ((V)(0.08)), ((V)(0.92)), ((V)(0.06)), ((V)(0.92)))), ((V)("none")), CR_15, ((V)((2.4 * sc_685)))));
InvokeC(Arr(Arr(((V)(0.3)), ((V)(0.6)), ((V)("#e2554a"))), Arr(((V)(0.7)), ((V)(0.6)), ((V)("#a6f06a"))), Arr(((V)(0.5)), ((V)(0.36)), ((V)("#6ac8ff")))), "forEach", ref _mc742[116], Fn((V _arrowThis761, int _argc748, V _a750, V _a751, V _a752, V _a753, V[] _rest749) => {
MC[] _mc762 = _mc;
V u_756 = default;
V v_758 = default;
V c_760 = default;
{ V _t754 = ListOf(_a750);
{ V _t755 = GetIdx(_t754, 0D);
u_756 = _t755; }
{ V _t757 = GetIdx(_t754, 1D);
v_758 = _t757; }
{ V _t759 = GetIdx(_t754, 2D);
c_760 = _t759; }
}
return InvokeC(o_659, "push", ref _mc762[115], Call(pd_20, V.Undef, Call(pth_676, V.Undef, Call(ell2_52, V.Undef, u_756, v_758, ((V)(0.08)), ((V)(0.06)), ((V)(12D)))), c_760), Call(pd_20, V.Undef, Call(pth_676, V.Undef, Call(ell2_52, V.Undef, ((V)((ToNum(u_756) - 0.025))), Add(v_758, ((V)(0.02))), ((V)(0.025)), ((V)(0.02)), ((V)(8D)))), WH_16, ((V)(0D)), ((V)(0D)), ((V)(0.7))));
}, 1, "", true));
z_747 = JsStrBuf.Local("");
{
double i_763 = 0;
i_763 = 0D;
while (true) {
if (!((i_763 <= 8D))) break;
Tup p_765 = default;
p_765 = CallT(M_675, V.Undef, ((V)((0.12 + (i_763 * 0.095)))), ((V)((0.16 + ((i_763 % 2D) * 0.05)))));
z_747.S((NumTruthy(i_763) ? "L" : "M")).V(Call(f1_12, V.Undef, p_765.Get(0))).S(" ").V(Call(f1_12, V.Undef, p_765.Get(1)));
i_763++;
}
}
PushC(o_659, ref _mc742[117], Call(pd_20, V.Undef, ((V)(z_747.Str)), ((V)("none")), CR_15, ((V)((2.4 * sc_685)))));
} else {
double pc_766 = 0;
pc_766 = (SEqS(k_666, "palace") ? 1D : 0.75);
InvokeC(o_659, "push", ref _mc742[118], Call(pd_20, V.Undef, Call(pth_676, V.Undef, Call(box2_53, V.Undef, ((V)(0.15)), ((V)(0.85)), ((V)(0.08)), ((V)(0.42)))), DL_746, ((V)(0D)), ((V)(0D)), ((V)(pc_766))), Call(pd_20, V.Undef, Call(pth_676, V.Undef, Call(outl_51, V.Undef, ((V)("arch")), ((V)(0.15)), ((V)(0.85)), ((V)(0.5)), ((V)(0.9)))), DL_746, ((V)(0D)), ((V)(0D)), ((V)(pc_766))));
if (SEqS(k_666, "palace")) {
InvokeC(o_659, "push", ref _mc742[119], Call(pd_20, V.Undef, Call(pth_676, V.Undef, Call(box2_53, V.Undef, ((V)(0.22)), ((V)(0.78)), ((V)(0.13)), ((V)(0.37)))), D_745), Call(pd_20, V.Undef, Call(pth_676, V.Undef, Call(outl_51, V.Undef, ((V)("arch")), ((V)(0.22)), ((V)(0.78)), ((V)(0.55)), ((V)(0.84)))), D_745), Call(pd_20, V.Undef, Call(pth_676, V.Undef, Call(box2_53, V.Undef, ((V)(0.15)), ((V)(0.85)), ((V)(0.08)), ((V)(0.42)))), ((V)("none")), GOLD_17, ((V)((1.4 * sc_685)))));
}
}
}
}
}
if (!SEqS(k_666, "flush")) {
Tup kp_767 = default;
kp_767 = CallT(M_675, V.Undef, ((V)(0.86)), ((V)(0.46)));
PushC(o_659, ref _mc742[120], Call(pd_20, V.Undef, Call(circ_13, V.Undef, kp_767.Get(0), kp_767.Get(1), ((V)((4D * sc_685)))), ((V)("url(#hsGold)"))));
}
}
if (Truthy((lockLv_663 is var _t768 && !Truthy(_t768) ? _t768 : (!(Truthy(isDn_670)) ? V.True : V.False)))) {
Tup m_769 = default;
InvokeC(Arr(Arr(((V)(0.18)), ((V)(0.3))), Arr(((V)(0.52)), ((V)(0.64))), Arr(((V)(0.82)), ((V)(0.94)))), "forEach", ref _mc742[122], Fn((V _arrowThis782, int _argc770, V _a772, V i_776, V _a774, V _a775, V[] _rest771) => {
MC[] _mc783 = _mc;
V a_779 = default;
V b_781 = default;
{ V _t777 = ListOf(_a772);
{ V _t778 = GetIdx(_t777, 0D);
a_779 = _t778; }
{ V _t780 = GetIdx(_t777, 1D);
b_781 = _t780; }
}
return PushC(o_659, ref _mc783[121], Call(pd_20, V.Undef, Call(pth_676, V.Undef, Call(box2_53, V.Undef, ((V)((-0.05))), ((V)(1.05)), a_779, b_781)), ((V)((NumTruthy((ToNum(i_776) % 2D)) ? "#a07a50" : "#b08a5e"))), ((V)("#7d6248")), ((V)(1D))));
}, 2, "", true));
m_769 = CallT(M_675, V.Undef, ((V)(0.5)), ((V)(0.58)));
Call(@lock_68, V.Undef, o_659, m_769.Get(0), m_769.Get(1));
}
if (!(Truthy(noLab_664))) {
V lab_784 = default;
V S3_785 = default;
Tup top_786 = default;
V cx_787 = default;
double w_788 = 0;
double h_789 = 0;
double cy_790 = 0;
double ny_791 = 0;
lab_784 = ((V)((Truthy(lockLv_663) ? JsStrBuf.Begin().S("Lv ").V(lockLv_663).S(" \u00b7 ").V(GetK(NAME_33, GetC(dd_657, "to", ref _ic690[80]))).End() : JsStrBuf.Begin().V((GetK(ARROW_48, GetC(dd_657, "k", ref _ic690[81])) is var _t792 && Truthy(_t792) ? _t792 : ((V)("")))).S((Truthy(GetC(dd_657, "lab", ref _ic690[83])) ? JsStrBuf.Begin().V(GetC(dd_657, "lab", ref _ic690[82])).S(" \u00b7 ").End() : "")).V(GetK(NAME_33, GetC(dd_657, "to", ref _ic690[84]))).End())));
S3_785 = (Truthy(lockLv_663) ? GetC(SIGN_49, "scuff", ref _ic690[85]) : (GetK(SIGN_49, k_666) is var _t793 && Truthy(_t793) ? _t793 : GetC(SIGN_49, "arch", ref _ic690[86])));
top_786 = (Truthy(isDn_670) ? new Tup(x_668, ((V)(74D))) : CallT(M_675, V.Undef, ((V)(0.5)), ((V)(fT_682))));
cx_787 = top_786.Get(0);
w_788 = (14D + (ToNum(GetLen(lab_784)) * 5.1));
h_789 = 15D;
cy_790 = ((ToNum(top_786.Get(1)) - 6D) - (h_789 / 2D));
ny_791 = ((cy_790 - (h_789 / 2D)) - 7D);
PushC(o_659, ref _mc742[123], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, cx_787)).S(" ").V(Call(f1_12, V.Undef, ((V)(ny_791)))).S("L").V(Call(f1_12, V.Undef, ((V)((ToNum(cx_787) - (w_788 * 0.32)))))).S(" ").V(Call(f1_12, V.Undef, ((V)((cy_790 - (h_789 / 2D)))))).S("M").V(Call(f1_12, V.Undef, cx_787)).S(" ").V(Call(f1_12, V.Undef, ((V)(ny_791)))).S("L").V(Call(f1_12, V.Undef, Add(cx_787, ((V)((w_788 * 0.32)))))).S(" ").V(Call(f1_12, V.Undef, ((V)((cy_790 - (h_789 / 2D)))))).End())), ((V)("none")), ((V)("#6b4426")), ((V)(1.2))));
InvokeC(o_659, "push", ref _mc742[124], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(cx_787) - (w_788 / 2D)))), ((V)(((cy_790 - (h_789 / 2D)) + 1.5))), ((V)(w_788)), ((V)(h_789)), ((V)(3D))), ((V)("rgba(60,30,10,0.25)"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(cx_787) - (w_788 / 2D)))), ((V)((cy_790 - (h_789 / 2D)))), ((V)(w_788)), ((V)(h_789)), ((V)(3D))), (Truthy((dark_665 is var _t794 && !Truthy(_t794) ? _t794 : (!(Truthy(lockLv_663)) ? V.True : V.False))) ? ((V)("#1c1f4d")) : GetI(S3_785, 0)), (Truthy((dark_665 is var _t795 && !Truthy(_t795) ? _t795 : (!(Truthy(lockLv_663)) ? V.True : V.False))) ? ((V)("#4fe0d0")) : GetI(S3_785, 1)), ((V)(1.8))));
if ((SEqS(k_666, "palace") && !(Truthy(lockLv_663)))) {
PushC(o_659, ref _mc742[125], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(cx_787) - (w_788 / 2D)) + 2.5))), ((V)(((cy_790 - (h_789 / 2D)) + 2.5))), ((V)((w_788 - 5D))), ((V)((h_789 - 5D))), ((V)(2D))), ((V)("none")), GOLD_17, ((V)(1D))));
}
if ((SEqS(k_666, "ginger") && !(Truthy(lockLv_663)))) {
PushC(o_659, ref _mc742[126], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(((ToNum(cx_787) - (w_788 / 2D)) + 2.5))), ((V)(((cy_790 - (h_789 / 2D)) + 2.5))), ((V)((w_788 - 5D))), ((V)((h_789 - 5D))), ((V)(2D))), ((V)("none")), CR_15, ((V)(1.2))));
}
PushC(o_659, ref _mc742[127], Call(pd_20, V.Undef, Call(circ_13, V.Undef, cx_787, ((V)(ny_791)), ((V)(2.2))), ((V)("url(#hsGold)")), ((V)("#6b4426")), ((V)(0.8))));
PushC(T_660, ref _mc742[128], Lit(ref _sh[3], _ln[3], cx_787, ((V)((cy_790 + 3.6))), lab_784, (Truthy(lockLv_663) ? ((V)("#b23a2e")) : (Truthy(dark_665) ? ((V)("#bffcf4")) : GetI(S3_785, 2))), ((V)(8.8))));
}
if (Truthy(st_686)) {
return Lit(ref _sh[4], _ln[4], Add((Truthy(isDn_670) ? ((V)("")) : frame_683), GetC(st_686, "hit", ref _ic690[87])), Arr(GetC(st_686, "foot", ref _ic690[88]), ((V)(134D))), Arr(GetC(st_686, "foot", ref _ic690[89]), ((V)(176D))));
}
if (!(Truthy(side_667))) {
return Lit(ref _sh[5], _ln[5], frame_683, Arr(x_668, ((V)(134D))), Arr(x_668, ((V)(176D))));
}
tm_687 = ((t0_673 + t1_674) / 2D);
y_688 = Max(ToNum(Add(FY0_19, ((V)(6D)))), ((100D + (162D * tm_687)) + 10D));
ex_689 = Add(InvokeC(X_8, "edge", ref _mc742[129], ((V)(y_688))), ((V)(30D)));
return Lit(ref _sh[6], _ln[6], frame_683, Arr((SEqS(GetC(dd_657, "s", ref _ic690[90]), "L") ? ex_689 : ((V)((VW_18 - ToNum(ex_689))))), ((V)(y_688))), Arr((SEqS(GetC(dd_657, "s", ref _ic690[91]), "L") ? Add(ex_689, ((V)(90D))) : ((V)(((VW_18 - ToNum(ex_689)) - 90D)))), ((V)((y_688 + 10D)))));
return default;
}, 8, "door", false);
upStairs_66 = Fn((V _self796, int _argc797, V o_803, V x_804, V _a801, V _a802, V[] _rest798) => {
MC[] _mc833 = _mc;
IC[] _ic828 = _ic;
double dir_805 = 0;
V Z_806 = default;
V LH_807 = default;
double hw_808 = 0;
double n_809 = 0;
double sw_810 = 0;
double rise_811 = 0;
V ex_812 = default;
double far_813 = 0;
V foot_814 = default;
double hl_815 = 0;
V blocks_816 = default;
double lo_817 = 0;
double hi_818 = 0;
V wr_819 = default;
JsStrBuf br_820 = null;
double RH_821 = 0;
double zr_822 = 0;
double nx_823 = 0;
JsStrBuf posts_824 = null;
V rail_825 = default;
Tup k_826 = default;
V hit_827 = default;
if (_self796.IsNullish) _self796 = GlobalV;
dir_805 = (GtN(x_804, SC_55) ? (-1D) : 1D);
Z_806 = GetC(ST_56, "Z", ref _ic828[92]);
LH_807 = GetC(ST_56, "LH", ref _ic828[93]);
hw_808 = 34D;
n_809 = 4D;
sw_810 = 14D;
rise_811 = 8D;
ex_812 = Add(x_804, ((V)((dir_805 * hw_808))));
far_813 = (ToNum(x_804) - (dir_805 * hw_808));
foot_814 = Add(ex_812, ((V)(((dir_805 * sw_810) * n_809))));
hl_815 = (ToNum(LH_807) - (rise_811 * n_809));
blocks_816 = Arr(Arr(((V)((ToNum(x_804) - hw_808))), Add(x_804, ((V)(hw_808))), LH_807));
{
double j_829 = 0;
j_829 = 0D;
while (true) {
if (!((j_829 < n_809))) break;
V a_831 = default;
V b_832 = default;
a_831 = Add(ex_812, ((V)(((dir_805 * sw_810) * j_829))));
b_832 = Add(ex_812, ((V)(((dir_805 * sw_810) * (j_829 + 1D)))));
PushC(blocks_816, ref _mc833[130], Arr(((V)(Min(ToNum(a_831), ToNum(b_832)))), ((V)(Max(ToNum(a_831), ToNum(b_832)))), ((V)((ToNum(LH_807) - (rise_811 * (j_829 + 1D)))))));
j_829++;
}
}
lo_817 = Min(ToNum(foot_814), far_813);
hi_818 = Max(ToNum(foot_814), far_813);
PushC(o_803, ref _mc833[131], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)((lo_817 - 3D))), ((V)((ToNum(Z_806) - 4D))), ((V)(0D))), Arr(((V)((hi_818 + 3D))), ((V)((ToNum(Z_806) - 4D))), ((V)(0D))), Arr(((V)((hi_818 + 6D))), Add(Z_806, ((V)(5D))), ((V)(0D))), Arr(((V)((lo_817 - 6D))), Add(Z_806, ((V)(5D))), ((V)(0D))))), ((V)("#2a1608")), ((V)(0D)), ((V)(0D)), ((V)(0.18))));
wr_819 = Call(wp_58, V.Undef, Arr(Arr(foot_814, ((V)(1D)), ((V)((hl_815 + 15D)))), Arr(ex_812, ((V)(1D)), Add(LH_807, ((V)(15D))))), ((V)(1D)));
br_820 = JsStrBuf.Local("");
{
double j_834 = 0;
j_834 = 1D;
while (true) {
if (!((j_834 < n_809))) break;
V bx_836 = default;
double h_837 = 0;
bx_836 = Add(ex_812, ((V)(((dir_805 * sw_810) * (j_834 + 0.5)))));
h_837 = ((ToNum(LH_807) - (rise_811 * (j_834 + 1D))) + 15D);
br_820.V(Call(wp_58, V.Undef, Arr(Arr(bx_836, ((V)(1D)), ((V)(h_837))), Arr(bx_836, ((V)(1D)), ((V)((h_837 - 6D))))), ((V)(1D))));
j_834 = (j_834 + 2D);
}
}
InvokeC(o_803, "push", ref _mc833[132], Call(pd_20, V.Undef, ((V)(br_820.Str)), ((V)("none")), RD_64, ((V)(1.4))), Call(pd_20, V.Undef, wr_819, ((V)("none")), RD_64, ((V)(3.4))), Call(pd_20, V.Undef, wr_819, ((V)("none")), RL_63, ((V)(1.6))));
InvokeC(blocks_816, "forEach", ref _mc833[138], Fn((V _arrowThis851, int _argc838, V _a840, V _a841, V _a842, V _a843, V[] _rest839) => {
MC[] _mc853 = _mc;
V xs_852 = default;
V a_846 = default;
V b_848 = default;
V h_850 = default;
{ V _t844 = ListOf(_a840);
{ V _t845 = GetIdx(_t844, 0D);
a_846 = _t845; }
{ V _t847 = GetIdx(_t844, 1D);
b_848 = _t847; }
{ V _t849 = GetIdx(_t844, 2D);
h_850 = _t849; }
}
xs_852 = ((dir_805 < 0D) ? a_846 : b_848);
PushC(o_803, ref _mc853[133], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(xs_852, ((V)(0D)), h_850), Arr(xs_852, Z_806, h_850), Arr(xs_852, Z_806, ((V)(0D))), Arr(xs_852, ((V)(0D)), ((V)(0D))))), WS_61, WE_62, ((V)(1D))));
PushC(o_803, ref _mc853[134], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(a_846, Z_806, h_850), Arr(b_848, Z_806, h_850), Arr(b_848, Z_806, ((V)(0D))), Arr(a_846, Z_806, ((V)(0D))))), WF_60, WE_62, ((V)(1D))));
PushC(o_803, ref _mc853[135], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(a_846, ((V)(0D)), h_850), Arr(b_848, ((V)(0D)), h_850), Arr(b_848, Z_806, h_850), Arr(a_846, Z_806, h_850))), WT_59, WE_62, ((V)(1D))));
PushC(o_803, ref _mc853[136], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(Add(a_846, ((V)(1D))), Z_806, h_850), Arr(((V)((ToNum(b_848) - 1D))), Z_806, h_850)), ((V)(1D))), ((V)("none")), NOSE_65, ((V)(1.4))));
if (Lt(h_850, LH_807)) {
PushC(o_803, ref _mc853[137], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(Add(a_846, ((V)(1D))), Z_806, ((V)((ToNum(h_850) - 2.5)))), Arr(((V)((ToNum(b_848) - 1D))), Z_806, ((V)((ToNum(h_850) - 2.5))))), ((V)(1D))), ((V)("none")), WE_62, ((V)(0.8)), ((V)(0.5))));
}
return default;
}, 1, "", true));
PushC(o_803, ref _mc833[139], Call(pd_20, V.Undef, Add(Call(wp_58, V.Undef, Arr(Arr(((V)(((ToNum(x_804) - hw_808) + 4D))), Z_806, ((V)((ToNum(LH_807) - 10D)))), Arr(((V)((ToNum(Add(x_804, ((V)(hw_808)))) - 4D))), Z_806, ((V)((ToNum(LH_807) - 10D))))), ((V)(1D))), Call(wp_58, V.Undef, Arr(Arr(((V)(((ToNum(x_804) - hw_808) + 4D))), Z_806, ((V)((ToNum(LH_807) - 22D)))), Arr(((V)((ToNum(Add(x_804, ((V)(hw_808)))) - 4D))), Z_806, ((V)((ToNum(LH_807) - 22D))))), ((V)(1D)))), ((V)("none")), WE_62, ((V)(0.8)), ((V)(0.45))));
RH_821 = 17D;
zr_822 = (ToNum(Z_806) - 2.5);
nx_823 = (ToNum(foot_814) - (dir_805 * 3D));
posts_824 = JsStrBuf.Local("");
{
double j_854 = 0;
j_854 = 0D;
while (true) {
if (!((j_854 < (n_809 - 1D)))) break;
V px_856 = default;
double h_857 = 0;
px_856 = Add(ex_812, ((V)(((dir_805 * sw_810) * (j_854 + 0.5)))));
h_857 = (ToNum(LH_807) - (rise_811 * (j_854 + 1D)));
posts_824.V(Call(wp_58, V.Undef, Arr(Arr(px_856, ((V)(zr_822)), ((V)(h_857))), Arr(px_856, ((V)(zr_822)), ((V)((h_857 + RH_821))))), ((V)(1D))));
j_854++;
}
}
{
double i_858 = 0;
i_858 = 0D;
while (true) {
if (!((i_858 <= 5D))) break;
double px_860 = 0;
px_860 = (ToNum(ex_812) - (((dir_805 * ((2D * hw_808) - 3D)) * i_858) / 5D));
posts_824.V(Call(wp_58, V.Undef, Arr(Arr(((V)(px_860)), ((V)(zr_822)), LH_807), Arr(((V)(px_860)), ((V)(zr_822)), Add(LH_807, ((V)(RH_821))))), ((V)(1D))));
i_858++;
}
}
{
double i_861 = 0;
i_861 = 1D;
while (true) {
if (!((i_861 < 3D))) break;
double z_863 = 0;
z_863 = ((zr_822 * i_861) / 3D);
posts_824.V(Call(wp_58, V.Undef, Arr(Arr(((V)((far_813 + (dir_805 * 3D)))), ((V)(z_863)), LH_807), Arr(((V)((far_813 + (dir_805 * 3D)))), ((V)(z_863)), Add(LH_807, ((V)(RH_821))))), ((V)(1D))));
i_861++;
}
}
rail_825 = Call(wp_58, V.Undef, Arr(Arr(((V)(nx_823)), ((V)(zr_822)), ((V)(((hl_815 + RH_821) + 2D)))), Arr(ex_812, ((V)(zr_822)), Add(LH_807, ((V)(RH_821)))), Arr(((V)((far_813 + (dir_805 * 3D)))), ((V)(zr_822)), Add(LH_807, ((V)(RH_821)))), Arr(((V)((far_813 + (dir_805 * 3D)))), ((V)(1D)), Add(LH_807, ((V)(RH_821))))), ((V)(1D)));
InvokeC(o_803, "push", ref _mc833[140], Call(pd_20, V.Undef, ((V)(posts_824.Str)), ((V)("none")), RD_64, ((V)(1.6))), Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(nx_823)), ((V)(zr_822)), ((V)(hl_815))), Arr(((V)(nx_823)), ((V)(zr_822)), ((V)(((hl_815 + RH_821) + 3D))))), ((V)(1D))), ((V)("none")), RD_64, ((V)(4.4))), Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(nx_823)), ((V)(zr_822)), ((V)(hl_815))), Arr(((V)(nx_823)), ((V)(zr_822)), ((V)(((hl_815 + RH_821) + 3D))))), ((V)(1D))), ((V)("none")), RL_63, ((V)(2D))));
InvokeC(o_803, "push", ref _mc833[141], Call(pd_20, V.Undef, rail_825, ((V)("none")), RD_64, ((V)(4.4))), Call(pd_20, V.Undef, rail_825, ((V)("none")), RL_63, ((V)(2.2))));
k_826 = CallT(PW_57, V.Undef, ((V)(nx_823)), ((V)(zr_822)), ((V)(((hl_815 + RH_821) + 4D))));
PushC(o_803, ref _mc833[142], Call(pd_20, V.Undef, Call(circ_13, V.Undef, k_826.Get(0), k_826.Get(1), ((V)(3D))), RL_63, RD_64, ((V)(1.2))));
hit_827 = Add(Call(wp_58, V.Undef, Arr(Arr(((V)((lo_817 - 4D))), ((V)(0D)), ((V)(0D))), Arr(((V)((hi_818 + 4D))), ((V)(0D)), ((V)(0D))), Arr(((V)((hi_818 + 4D))), Add(Z_806, ((V)(4D))), ((V)(0D))), Arr(((V)((lo_817 - 4D))), Add(Z_806, ((V)(4D))), ((V)(0D))))), Call(wp_58, V.Undef, Arr(Arr(((V)((ToNum(x_804) - hw_808))), Z_806, Add(LH_807, ((V)(RH_821)))), Arr(Add(x_804, ((V)(hw_808))), Z_806, Add(LH_807, ((V)(RH_821)))), Arr(Add(x_804, ((V)(hw_808))), Z_806, ((V)(0D))), Arr(((V)(lo_817)), Z_806, ((V)(0D))), Arr(((V)(lo_817)), Z_806, ((V)((hl_815 + RH_821)))))));
return Lit(ref _sh[7], _ln[7], hit_827, Add(foot_814, ((V)((dir_805 * 10D)))));
return default;
}, 2, "upStairs", false);
downStairs_67 = Fn((V _self864, int _argc865, V o_871, V x_872, V lockLv_873, V dark_874, V[] _rest866) => {
MC[] _mc894 = _mc;
double dir_875 = 0;
double Z_876 = 0;
double hw_877 = 0;
double n_878 = 0;
double d_879 = 0;
double sw_880 = 0;
double a_881 = 0;
V b_882 = default;
V ent_883 = default;
double far_884 = 0;
V pit_885 = default;
double RH_886 = 0;
double zr_887 = 0;
double s0_888 = 0;
double s1_889 = 0;
JsStrBuf posts_890 = null;
V rail_891 = default;
Tup k_892 = default;
V hit_893 = default;
if (_self864.IsNullish) _self864 = GlobalV;
dir_875 = (GtN(x_872, SC_55) ? (-1D) : 1D);
Z_876 = 34D;
hw_877 = 46D;
n_878 = 5D;
d_879 = 6.4;
sw_880 = ((2D * hw_877) / n_878);
a_881 = (ToNum(x_872) - hw_877);
b_882 = Add(x_872, ((V)(hw_877)));
ent_883 = ((dir_875 < 0D) ? ((V)(a_881)) : b_882);
far_884 = (ToNum(ent_883) - ((dir_875 * 2D) * hw_877));
pit_885 = Call(wp_58, V.Undef, Arr(Arr(((V)(a_881)), ((V)(0D)), ((V)(0D))), Arr(b_882, ((V)(0D)), ((V)(0D))), Arr(b_882, ((V)(Z_876)), ((V)(0D))), Arr(((V)(a_881)), ((V)(Z_876)), ((V)(0D)))));
PushC(o_871, ref _mc894[143], Call(pd_20, V.Undef, pit_885, ((V)((Truthy(dark_874) ? "#0e0b20" : "#2a1a10")))));
{
double j_895 = 0;
j_895 = 0D;
while (true) {
if (!((j_895 < n_878))) break;
double dj_897 = 0;
double x0_898 = 0;
double x1_899 = 0;
V tc_900 = default;
double zc_901 = 0;
dj_897 = (d_879 * (j_895 + 1D));
if ((dj_897 >= Z_876)) {
break;
}
x0_898 = (ToNum(ent_883) - ((dir_875 * sw_880) * j_895));
x1_899 = (ToNum(ent_883) - ((dir_875 * sw_880) * (j_895 + 1D)));
tc_900 = Call(shade_11, V.Undef, WT_59, ((V)((1D - (j_895 * 0.16)))));
zc_901 = (Z_876 - dj_897);
PushC(o_871, ref _mc894[144], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(x0_898)), ((V)(0D)), ((V)((-dj_897)))), Arr(((V)(x1_899)), ((V)(0D)), ((V)((-dj_897)))), Arr(((V)(x1_899)), ((V)(zc_901)), ((V)((-dj_897)))), Arr(((V)(x0_898)), ((V)(zc_901)), ((V)((-dj_897)))))), tc_900));
PushC(o_871, ref _mc894[145], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(x0_898)), ((V)(0D)), ((V)((-dj_897)))), Arr(((V)(x1_899)), ((V)(0D)), ((V)((-dj_897))))), ((V)(1D))), ((V)("none")), ((V)("#1a0e06")), ((V)(1.6)), ((V)(0.6))));
if ((j_895 < (n_878 - 1D))) {
PushC(o_871, ref _mc894[146], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(x1_899)), ((V)(0D)), ((V)((-dj_897)))), Arr(((V)(x1_899)), ((V)(zc_901)), ((V)((-dj_897))))), ((V)(1D))), ((V)("none")), NOSE_65, ((V)(1.6)), ((V)((0.85 - (j_895 * 0.15))))));
}
j_895++;
}
}
PushC(o_871, ref _mc894[147], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(a_881)), ((V)(0D)), ((V)(0D))), Arr(b_882, ((V)(0D)), ((V)(0D))), Arr(b_882, ((V)(7D)), ((V)(0D))), Arr(((V)(a_881)), ((V)(7D)), ((V)(0D))))), ((V)("#000000")), ((V)(0D)), ((V)(0D)), ((V)(0.22))));
InvokeC(o_871, "push", ref _mc894[148], Call(pd_20, V.Undef, pit_885, ((V)("none")), WE_62, ((V)(2D))), Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(a_881)), ((V)(Z_876)), ((V)(0D))), Arr(b_882, ((V)(Z_876)), ((V)(0D)))), ((V)(1D))), ((V)("none")), NOSE_65, ((V)(1.2)), ((V)(0.6))));
if (Truthy(lockLv_873)) {
Tup m_902 = default;
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc894[150], Fn((V _arrowThis910, int _argc903, V i_909, V _a906, V _a907, V _a908, V[] _rest904) => {
MC[] _mc911 = _mc;
return PushC(o_871, ref _mc911[149], Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)((a_881 - 5D))), ((V)((2D + (ToNum(i_909) * 8.6)))), ((V)(0D))), Arr(Add(b_882, ((V)(5D))), ((V)((2D + (ToNum(i_909) * 8.6)))), ((V)(0D))), Arr(Add(b_882, ((V)(5D))), ((V)((8.5 + (ToNum(i_909) * 8.6)))), ((V)(0D))), Arr(((V)((a_881 - 5D))), ((V)((8.5 + (ToNum(i_909) * 8.6)))), ((V)(0D))))), ((V)((NumTruthy((ToNum(i_909) % 2D)) ? "#a07a50" : "#b08a5e"))), ((V)("#7d6248")), ((V)(1D))));
}, 1, "", true));
m_902 = CallT(PW_57, V.Undef, x_872, ((V)((Z_876 / 2D))), ((V)(0D)));
Call(@lock_68, V.Undef, o_871, m_902.Get(0), ((V)((ToNum(m_902.Get(1)) - 4D))));
}
RH_886 = 15D;
zr_887 = (Z_876 + 1.5);
s0_888 = (ToNum(ent_883) - (dir_875 * 3D));
s1_889 = (far_884 + (dir_875 * 2D));
posts_890 = JsStrBuf.Local("");
{
double i_912 = 0;
i_912 = 1D;
while (true) {
if (!((i_912 <= 4D))) break;
double px_914 = 0;
px_914 = (s0_888 + (((s1_889 - s0_888) * i_912) / 4D));
posts_890.V(Call(wp_58, V.Undef, Arr(Arr(((V)(px_914)), ((V)(zr_887)), ((V)(0D))), Arr(((V)(px_914)), ((V)(zr_887)), ((V)(RH_886)))), ((V)(1D))));
i_912++;
}
}
{
double i_915 = 0;
i_915 = 1D;
while (true) {
if (!((i_915 < 3D))) break;
double z_917 = 0;
z_917 = ((zr_887 * i_915) / 3D);
posts_890.V(Call(wp_58, V.Undef, Arr(Arr(((V)(s1_889)), ((V)(z_917)), ((V)(0D))), Arr(((V)(s1_889)), ((V)(z_917)), ((V)(RH_886)))), ((V)(1D))));
i_915++;
}
}
rail_891 = Call(wp_58, V.Undef, Arr(Arr(((V)(s0_888)), ((V)(zr_887)), ((V)((RH_886 + 1D)))), Arr(((V)(s1_889)), ((V)(zr_887)), ((V)(RH_886))), Arr(((V)(s1_889)), ((V)(1D)), ((V)(RH_886)))), ((V)(1D)));
InvokeC(o_871, "push", ref _mc894[151], Call(pd_20, V.Undef, ((V)(posts_890.Str)), ((V)("none")), RD_64, ((V)(1.6))), Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(s0_888)), ((V)(zr_887)), ((V)(0D))), Arr(((V)(s0_888)), ((V)(zr_887)), ((V)((RH_886 + 3D))))), ((V)(1D))), ((V)("none")), RD_64, ((V)(4.4))), Call(pd_20, V.Undef, Call(wp_58, V.Undef, Arr(Arr(((V)(s0_888)), ((V)(zr_887)), ((V)(0D))), Arr(((V)(s0_888)), ((V)(zr_887)), ((V)((RH_886 + 3D))))), ((V)(1D))), ((V)("none")), RL_63, ((V)(2D))));
InvokeC(o_871, "push", ref _mc894[152], Call(pd_20, V.Undef, rail_891, ((V)("none")), RD_64, ((V)(4.4))), Call(pd_20, V.Undef, rail_891, ((V)("none")), RL_63, ((V)(2.2))));
k_892 = CallT(PW_57, V.Undef, ((V)(s0_888)), ((V)(zr_887)), ((V)((RH_886 + 4D))));
PushC(o_871, ref _mc894[153], Call(pd_20, V.Undef, Call(circ_13, V.Undef, k_892.Get(0), k_892.Get(1), ((V)(3D))), RL_63, RD_64, ((V)(1.2))));
hit_893 = Call(wp_58, V.Undef, Arr(Arr(((V)((a_881 - 4D))), ((V)(0D)), ((V)(RH_886))), Arr(Add(b_882, ((V)(4D))), ((V)(0D)), ((V)(RH_886))), Arr(Add(b_882, ((V)(4D))), ((V)((Z_876 + 5D))), ((V)(0D))), Arr(((V)((a_881 - 4D))), ((V)((Z_876 + 5D))), ((V)(0D)))));
return Lit(ref _sh[8], _ln[8], hit_893, Add(ent_883, ((V)((dir_875 * 14D)))));
return default;
}, 4, "downStairs", false);
@lock_68 = Fn((V _self918, int _argc919, V o_925, V x_926, V y_927, V _a924, V[] _rest920) => {
MC[] _mc928 = _mc;
if (_self918.IsNullish) _self918 = GlobalV;
InvokeC(o_925, "push", ref _mc928[154], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_926) - 5D)).S(" ").N((ToNum(y_927) - 2D)).S("V").N((ToNum(y_927) - 7D)).S("a5 5 0 0 1 10 0V").N((ToNum(y_927) - 2D)).End())), ((V)("none")), ((V)("#5a5450")), ((V)(2.6))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_926) - 8D))), ((V)((ToNum(y_927) - 2D))), ((V)(16D)), ((V)(13D)), ((V)(3D))), ((V)("url(#hsGold)")), ((V)("#a87a1a")), ((V)(1D))), Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_926, Add(y_927, ((V)(4D))), ((V)(1.8))), ((V)("#7a5a10"))));
return default;
}, 3, "lock", false);
boards_69 = Fn((V _self929, int _argc930, V o_936, V x_937, V y_938, V w_939, V[] _rest931) => {
MC[] _mc941 = _mc;
V h_940 = default;
if (_self929.IsNullish) _self929 = GlobalV;
h_940 = (_argc930 > 4 ? _rest931[0] : V.Undef);
InvokeC(o_936, "push", ref _mc941[155], Call(pd_20, V.Undef, Call(rr_21, V.Undef, x_937, Add(y_938, ((V)((ToNum(h_940) * 0.18)))), w_939, ((V)(11D)), ((V)(2D))), ((V)("#b08a5e")), ((V)("#7d6248")), ((V)(1D))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, x_937, Add(y_938, ((V)((ToNum(h_940) * 0.55)))), w_939, ((V)(11D)), ((V)(2D))), ((V)("#a07a50")), ((V)("#7d6248")), ((V)(1D))), Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_937).S(" ").V(Add(y_938, h_940)).S("L").V(Add(x_937, ((V)(8D)))).S(" ").V(Add(Add(y_938, h_940), ((V)(6D)))).S("L").V(Add(x_937, w_939)).S(" ").V(Add(y_938, ((V)(6D)))).S("L").N((ToNum(Add(x_937, w_939)) - 8D)).S(" ").V(y_938).S("Z").End())), ((V)("#c09a6c")), ((V)("#7d6248")), ((V)(1D))));
InvokeC(Arr(Arr(Add(x_937, ((V)(4D))), Add(Add(y_938, ((V)((ToNum(h_940) * 0.18)))), ((V)(5D)))), Arr(((V)((ToNum(Add(x_937, w_939)) - 4D))), Add(Add(y_938, ((V)((ToNum(h_940) * 0.18)))), ((V)(5D)))), Arr(Add(x_937, ((V)(4D))), Add(Add(y_938, ((V)((ToNum(h_940) * 0.55)))), ((V)(5D)))), Arr(((V)((ToNum(Add(x_937, w_939)) - 4D))), Add(Add(y_938, ((V)((ToNum(h_940) * 0.55)))), ((V)(5D))))), "forEach", ref _mc941[157], Fn((V _arrowThis953, int _argc942, V _a944, V _a945, V _a946, V _a947, V[] _rest943) => {
MC[] _mc954 = _mc;
V a_950 = default;
V b_952 = default;
{ V _t948 = ListOf(_a944);
{ V _t949 = GetIdx(_t948, 0D);
a_950 = _t949; }
{ V _t951 = GetIdx(_t948, 1D);
b_952 = _t951; }
}
return PushC(o_936, ref _mc954[156], Call(pd_20, V.Undef, Call(circ_13, V.Undef, a_950, b_952, ((V)(1.4))), ((V)("#5a5450"))));
}, 1, "", true));
Call(@lock_68, V.Undef, o_936, Add(x_937, ((V)((ToNum(w_939) / 2D)))), Add(y_938, ((V)((ToNum(h_940) * 0.42)))));
return default;
}, 5, "boards", false);
floor_71 = Fn((V _self955, int _argc956, V type_962, V k_963, V _a960, V _a961, V[] _rest957) => {
MC[] _mc1025 = _mc;
double H_964 = 0;
double sp0_965 = 0;
double sp1_966 = 0;
V xb_967 = default;
V quad_968 = default;
V RW_969 = default;
V RB_970 = default;
V RT_971 = default;
JsStrBuf lines_972 = null;
JsStrBuf dark_973 = null;
JsStrBuf light_974 = null;
V tiles_975 = default;
V vl_976 = default;
if (_self955.IsNullish) _self955 = GlobalV;
k_963 = (k_963 is var _t977 && Truthy(_t977) ? _t977 : ((V)(1D)));
H_964 = 100D;
sp0_965 = ((562D / 16.5) * ToNum(k_963));
sp1_966 = (sp0_965 * H473(393D));
xb_967 = Fn((V _arrowThis986, int _argc978, V j_984, V y_985, V _a982, V _a983, V[] _rest979) => {
return ((V)((426D + (ToNum(j_984) * (sp0_965 + (((sp1_966 - sp0_965) * (ToNum(y_985) - H_964)) / 293D))))));
}, 2, "", true);
quad_968 = Fn((V _arrowThis997, int _argc987, V j_993, V a_994, V b_995, V step_996, V[] _rest988) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, j_993, a_994))).S(" ").V(a_994).S("L").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, Add(j_993, step_996), a_994))).S(" ").V(a_994).S("L").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, Add(j_993, step_996), b_995))).S(" ").V(b_995).S("L").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, j_993, b_995))).S(" ").V(b_995).S("Z").End()));
}, 4, "", true);
RW_969 = Call(rowsK_70, V.Undef, Arr(((V)(100D)), ((V)(114D)), ((V)(130D)), ((V)(149D)), ((V)(171D)), ((V)(197D)), ((V)(228D)), ((V)(265D)), ((V)(310D)), ((V)(393D))), k_963);
RB_970 = Call(rowsK_70, V.Undef, Arr(((V)(100D)), ((V)(122D)), ((V)(148D)), ((V)(180D)), ((V)(218D)), ((V)(264D)), ((V)(320D)), ((V)(393D))), k_963);
RT_971 = Call(rowsK_70, V.Undef, Arr(((V)(100D)), ((V)(113D)), ((V)(128D)), ((V)(145D)), ((V)(165D)), ((V)(188D)), ((V)(215D)), ((V)(246D)), ((V)(283D)), ((V)(330D)), ((V)(393D))), k_963);
lines_972 = new JsStrBuf("");
dark_973 = JsStrBuf.Local("");
light_974 = JsStrBuf.Local("");
tiles_975 = Arr();
vl_976 = Fn((V _arrowThis1007, int _argc998, V a_1004, V b_1005, V st_1006, V _a1003, V[] _rest999) => {
{
V j_1008 = default;
j_1008 = a_1004;
while (true) {
if (!(Le(j_1008, b_1005))) break;
lines_972.S("M").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, j_1008, ((V)(H_964))))).S(" ").N(H_964).S("L").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, j_1008, ((V)(393D))))).S(" 393");
j_1008 = Add(j_1008, st_1006);
}
}
return default;
}, 3, "", true);
if ((SEqS(type_962, "wood") || SEqS(type_962, "boards"))) {
double st_1010 = 0;
st_1010 = (SEqS(type_962, "boards") ? 2D : 1D);
Call(vl_976, V.Undef, ((V)((-24D))), ((V)(24D)), ((V)(st_1010)));
{
double r_1011 = 0;
r_1011 = 1D;
while (true) {
if (!((r_1011 < (ToNum(GetLen(RW_969)) - 1D)))) break;
{
double j_1013 = 0;
j_1013 = (-24D);
while (true) {
if (!((j_1013 < 24D))) break;
if (((((((j_1013 * 2D) + r_1011) % 3D) + 3D) % 3D) == 0D)) {
lines_972.S("M").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, ((V)(j_1013)), GetIdx(RW_969, r_1011)))).S(" ").V(GetIdx(RW_969, r_1011)).S("L").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, ((V)((j_1013 + st_1010))), GetIdx(RW_969, r_1011)))).S(" ").V(GetIdx(RW_969, r_1011));
}
j_1013 = (j_1013 + st_1010);
}
}
r_1011++;
}
}
{
double r_1015 = 0;
r_1015 = 0D;
while (true) {
if (!((r_1015 < (ToNum(GetLen(RW_969)) - 1D)))) break;
{
double j_1017 = 0;
j_1017 = (-24D);
while (true) {
if (!((j_1017 < 24D))) break;
double m_1019 = 0;
m_1019 = (((((j_1017 * 7D) + (r_1015 * 3D)) % (SEqS(type_962, "boards") ? 9D : 5D)) + 9D) % (SEqS(type_962, "boards") ? 9D : 5D));
if ((m_1019 == 0D)) {
dark_973.V((SEqS(type_962, "boards") ? Call(quad_968, V.Undef, ((V)((j_1017 + 0.7))), GetIdx(RW_969, r_1015), GetIdx(RW_969, (r_1015 + 1D)), ((V)(0.6))) : Call(quad_968, V.Undef, ((V)(j_1017)), GetIdx(RW_969, r_1015), GetIdx(RW_969, (r_1015 + 1D)), ((V)(1D)))));
} else {
if ((m_1019 == 2D)) {
light_974.V(Call(quad_968, V.Undef, ((V)(j_1017)), GetIdx(RW_969, r_1015), GetIdx(RW_969, (r_1015 + 1D)), ((V)(st_1010))));
}
}
j_1017 = (j_1017 + st_1010);
}
}
r_1015++;
}
}
} else {
if ((SEqS(type_962, "checker") || SEqS(type_962, "dance"))) {
{
double r_1020 = 0;
r_1020 = 0D;
while (true) {
if (!((r_1020 < (ToNum(GetLen(RB_970)) - 1D)))) break;
{
double j_1022 = 0;
j_1022 = (-14D);
while (true) {
if (!((j_1022 < 14D))) break;
V q_1024 = default;
q_1024 = Call(quad_968, V.Undef, ((V)(j_1022)), GetIdx(RB_970, r_1020), GetIdx(RB_970, (r_1020 + 1D)), ((V)(2D)));
if (SEqS(type_962, "dance")) {
PushC(tiles_975, ref _mc1025[158], Lit(ref _sh[9], _ln[9], ((V)((j_1022 / 2D))), ((V)(r_1020)), q_1024));
} else {
if (((((((j_1022 / 2D) + r_1020) % 2D) + 2D) % 2D) == 0D)) {
dark_973.V(q_1024);
}
}
j_1022 = (j_1022 + 2D);
}
}
r_1020++;
}
}
if (SEqS(type_962, "dance")) {
Call(vl_976, V.Undef, ((V)((-14D))), ((V)(14D)), ((V)(2D)));
InvokeC(RB_970, "forEach", ref _mc1025[159], Fn((V _arrowThis1033, int _argc1026, V y_1032, V _a1029, V _a1030, V _a1031, V[] _rest1027) => {
return ((V)(lines_972.S("M0 ").V(y_1032).S("H852").Str));
}, 1, "", true));
}
} else {
if (SEqS(type_962, "tile")) {
Call(vl_976, V.Undef, ((V)((-24D))), ((V)(24D)), ((V)(1D)));
InvokeC(RT_971, "forEach", ref _mc1025[160], Fn((V _arrowThis1041, int _argc1034, V y_1040, V _a1037, V _a1038, V _a1039, V[] _rest1035) => {
return ((V)(lines_972.S("M0 ").V(y_1040).S("H852").Str));
}, 1, "", true));
{
double r_1042 = 0;
r_1042 = 0D;
while (true) {
if (!((r_1042 < (ToNum(GetLen(RT_971)) - 1D)))) break;
{
double j_1044 = 0;
j_1044 = (-24D);
while (true) {
if (!((j_1044 < 24D))) break;
if (((((((j_1044 * 3D) + (r_1042 * 5D)) % 7D) + 7D) % 7D) == 0D)) {
light_974.V(Call(quad_968, V.Undef, ((V)(j_1044)), GetIdx(RT_971, r_1042), GetIdx(RT_971, (r_1042 + 1D)), ((V)(1D))));
}
j_1044++;
}
}
r_1042++;
}
}
} else {
if (((SEqS(type_962, "lino") || SEqS(type_962, "marble")) || SEqS(type_962, "ballroom"))) {
V R_1046 = default;
R_1046 = Call(rowsK_70, V.Undef, Arr(((V)(100D)), ((V)(130D)), ((V)(170D)), ((V)(222D)), ((V)(290D)), ((V)(393D))), k_963);
Call(vl_976, V.Undef, ((V)((-15D))), ((V)(15D)), ((V)(3D)));
InvokeC(R_1046, "forEach", ref _mc1025[161], Fn((V _arrowThis1054, int _argc1047, V y_1053, V _a1050, V _a1051, V _a1052, V[] _rest1048) => {
return ((V)(lines_972.S("M0 ").V(y_1053).S("H852").Str));
}, 1, "", true));
{
double r_1055 = 0;
r_1055 = 0D;
while (true) {
if (!((r_1055 < (ToNum(GetLen(R_1046)) - 1D)))) break;
{
double j_1057 = 0;
j_1057 = (-15D);
while (true) {
if (!((j_1057 < 15D))) break;
double odd_1059 = 0;
odd_1059 = (((((j_1057 / 3D) + r_1055) % 2D) + 2D) % 2D);
if (NumTruthy(odd_1059)) {
if (SEqS(type_962, "marble")) {
light_974.V(Call(quad_968, V.Undef, ((V)(j_1057)), GetIdx(R_1046, r_1055), GetIdx(R_1046, (r_1055 + 1D)), ((V)(3D))));
} else {
dark_973.V(Call(quad_968, V.Undef, ((V)(j_1057)), GetIdx(R_1046, r_1055), GetIdx(R_1046, (r_1055 + 1D)), ((V)(3D))));
}
}
j_1057 = (j_1057 + 3D);
}
}
r_1055++;
}
}
if (SEqS(type_962, "marble")) {
{
double n_1060 = 0;
n_1060 = 0D;
while (true) {
if (!((n_1060 < 9D))) break;
double y_1062 = 0;
double x_1063 = 0;
y_1062 = (112D + (n_1060 * 30D));
x_1063 = (140D + ((n_1060 * 211D) % 560D));
lines_972.S("M").N(x_1063).S(" ").N(y_1062).S("q30 8 50 -2t44 10");
n_1060++;
}
}
}
if (SEqS(type_962, "lino")) {
{
double n_1064 = 0;
n_1064 = 0D;
while (true) {
if (!((n_1064 < 6D))) break;
dark_973.V(Call(circ_13, V.Undef, ((V)((160D + ((n_1064 * 173D) % 540D)))), ((V)((150D + (n_1064 * 38D)))), ((V)((10D + ((n_1064 % 3D) * 5D))))));
n_1064++;
}
}
}
if (SEqS(type_962, "ballroom")) {
{
double n_1066 = 0;
n_1066 = 0D;
while (true) {
if (!((n_1066 < 40D))) break;
double y_1068 = 0;
double x_1069 = 0;
double s_1070 = 0;
y_1068 = (108D + ((n_1066 * 47D) % 280D));
x_1069 = (426D + ((((((n_1066 * 97D) % 160D) - 80D) * 9D) * H473(y_1068)) * 0.6));
s_1070 = (2D + (n_1066 % 3D));
light_974.S("M").V(Call(f1_12, V.Undef, ((V)(x_1069)))).S(" ").V(Call(f1_12, V.Undef, ((V)((y_1068 - (s_1070 * 2D)))))).S("L").V(Call(f1_12, V.Undef, ((V)((x_1069 + (s_1070 * 0.6)))))).S(" ").V(Call(f1_12, V.Undef, ((V)((y_1068 - (s_1070 * 0.6)))))).S("L").V(Call(f1_12, V.Undef, ((V)((x_1069 + (s_1070 * 2D)))))).S(" ").N(y_1068).S("L").V(Call(f1_12, V.Undef, ((V)((x_1069 + (s_1070 * 0.6)))))).S(" ").V(Call(f1_12, V.Undef, ((V)((y_1068 + (s_1070 * 0.6)))))).S("L").V(Call(f1_12, V.Undef, ((V)(x_1069)))).S(" ").V(Call(f1_12, V.Undef, ((V)((y_1068 + (s_1070 * 2D)))))).S("L").V(Call(f1_12, V.Undef, ((V)((x_1069 - (s_1070 * 0.6)))))).S(" ").V(Call(f1_12, V.Undef, ((V)((y_1068 + (s_1070 * 0.6)))))).S("L").V(Call(f1_12, V.Undef, ((V)((x_1069 - (s_1070 * 2D)))))).S(" ").N(y_1068).S("L").V(Call(f1_12, V.Undef, ((V)((x_1069 - (s_1070 * 0.6)))))).S(" ").V(Call(f1_12, V.Undef, ((V)((y_1068 - (s_1070 * 0.6)))))).S("Z");
n_1066++;
}
}
}
} else {
if (SEqS(type_962, "herring")) {
{
double r_1071 = 0;
r_1071 = 0D;
while (true) {
if (!((r_1071 < (ToNum(GetLen(RW_969)) - 1D)))) break;
{
double j_1073 = 0;
j_1073 = (-24D);
while (true) {
if (!((j_1073 < 24D))) break;
V a_1075 = default;
V b_1076 = default;
a_1075 = GetIdx(RW_969, r_1071);
b_1076 = GetIdx(RW_969, (r_1071 + 1D));
lines_972.S((NumTruthy(((j_1073 + r_1071) % 2D)) ? JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, ((V)(j_1073)), a_1075))).S(" ").V(a_1075).S("L").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, ((V)((j_1073 + 1D))), b_1076))).S(" ").V(b_1076).End() : JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, ((V)((j_1073 + 1D))), a_1075))).S(" ").V(a_1075).S("L").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, ((V)(j_1073)), b_1076))).S(" ").V(b_1076).End()));
if (((((((j_1073 * 5D) + (r_1071 * 3D)) % 6D) + 6D) % 6D) == 0D)) {
dark_973.V(Call(quad_968, V.Undef, ((V)(j_1073)), a_1075, b_1076, ((V)(1D))));
}
j_1073++;
}
}
r_1071++;
}
}
InvokeC(RW_969, "forEach", ref _mc1025[162], Fn((V _arrowThis1084, int _argc1077, V y_1083, V _a1080, V _a1081, V _a1082, V[] _rest1078) => {
return ((V)(lines_972.S("M0 ").V(y_1083).S("H852").Str));
}, 1, "", true));
} else {
if (SEqS(type_962, "wafer")) {
{
double j_1085 = 0;
j_1085 = (-40D);
while (true) {
if (!((j_1085 <= 40D))) break;
lines_972.S("M").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, ((V)(j_1085)), ((V)(H_964))))).S(" ").N(H_964).S("L").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, ((V)((j_1085 + 8D))), ((V)(393D))))).S(" 393M").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, ((V)(j_1085)), ((V)(H_964))))).S(" ").N(H_964).S("L").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, ((V)((j_1085 - 8D))), ((V)(393D))))).S(" 393");
j_1085 = (j_1085 + 2D);
}
}
{
double n_1087 = 0;
n_1087 = 0D;
while (true) {
if (!((n_1087 < 30D))) break;
light_974.V(Call(circ_13, V.Undef, ((V)((150D + ((n_1087 * 131D) % 560D)))), ((V)((112D + ((n_1087 * 59D) % 270D)))), ((V)(2.4))));
n_1087++;
}
}
} else {
if ((SEqS(type_962, "grass") || SEqS(type_962, "patchy"))) {
{
double j_1089 = 0;
j_1089 = (-14D);
while (true) {
if (!((j_1089 < 14D))) break;
if ((((((j_1089 / 2D) % 2D) + 2D) % 2D) == 0D)) {
light_974.V(Call(quad_968, V.Undef, ((V)(j_1089)), ((V)(H_964)), ((V)(393D)), ((V)(2D))));
}
j_1089 = (j_1089 + 2D);
}
}
{
double n_1091 = 0;
n_1091 = 0D;
while (true) {
if (!((n_1091 < 70D))) break;
double y_1093 = 0;
double x_1094 = 0;
double k_1095 = 0;
y_1093 = (110D + ((n_1091 * 53D) % 280D));
x_1094 = (426D + ((((((n_1091 * 97D) % 160D) - 80D) * 10D) * H473(y_1093)) * 0.6));
k_1095 = (H473(y_1093) * 3D);
lines_972.S("M").V(Call(f1_12, V.Undef, ((V)(x_1094)))).S(" ").N(y_1093).S("l").V(Call(f1_12, V.Undef, ((V)((-k_1095))))).S(" ").V(Call(f1_12, V.Undef, ((V)(((-k_1095) * 2D))))).S("M").V(Call(f1_12, V.Undef, ((V)((x_1094 + 3D))))).S(" ").N(y_1093).S("l").V(Call(f1_12, V.Undef, ((V)((k_1095 * 0.4))))).S(" ").V(Call(f1_12, V.Undef, ((V)(((-k_1095) * 2.4)))));
n_1091++;
}
}
if (SEqS(type_962, "patchy")) {
{
double n_1096 = 0;
n_1096 = 0D;
while (true) {
if (!((n_1096 < 9D))) break;
double y_1098 = 0;
double x_1099 = 0;
y_1098 = (140D + ((n_1096 * 71D) % 230D));
x_1099 = (120D + ((n_1096 * 197D) % 620D));
dark_973.V(Call(ell_14, V.Undef, ((V)(x_1099)), ((V)(y_1098)), ((V)((30D * H473(y_1098)))), ((V)((11D * H473(y_1098))))));
n_1096++;
}
}
}
} else {
if (SEqS(type_962, "patio")) {
V R_1100 = default;
R_1100 = Call(rowsK_70, V.Undef, Arr(((V)(100D)), ((V)(126D)), ((V)(158D)), ((V)(198D)), ((V)(248D)), ((V)(312D)), ((V)(393D))), k_963);
InvokeC(R_1100, "forEach", ref _mc1025[163], Fn((V _arrowThis1108, int _argc1101, V y_1107, V _a1104, V _a1105, V _a1106, V[] _rest1102) => {
return ((V)(lines_972.S("M0 ").V(y_1107).S("H852").Str));
}, 1, "", true));
{
double r_1109 = 0;
r_1109 = 0D;
while (true) {
if (!((r_1109 < (ToNum(GetLen(R_1100)) - 1D)))) break;
{
double j_1111 = 0;
j_1111 = ((-18D) + ((r_1109 % 2D) * 1.5));
while (true) {
if (!((j_1111 < 18D))) break;
lines_972.S("M").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, ((V)(j_1111)), GetIdx(R_1100, r_1109)))).S(" ").V(GetIdx(R_1100, r_1109)).S("L").V(Call(f1_12, V.Undef, Call(xb_967, V.Undef, ((V)(j_1111)), GetIdx(R_1100, (r_1109 + 1D))))).S(" ").V(GetIdx(R_1100, (r_1109 + 1D)));
if (((((((Round(j_1111) * 3D) + r_1109) % 4D) + 4D) % 4D) == 0D)) {
light_974.V(Call(quad_968, V.Undef, ((V)(j_1111)), GetIdx(R_1100, r_1109), GetIdx(R_1100, (r_1109 + 1D)), ((V)(3D))));
}
j_1111 = (j_1111 + 3D);
}
}
r_1109++;
}
}
} else {
if (SEqS(type_962, "cloud")) {
{
double n_1113 = 0;
n_1113 = 0D;
while (true) {
if (!((n_1113 < 26D))) break;
double y_1115 = 0;
double x_1116 = 0;
double s_1117 = 0;
y_1115 = (120D + ((n_1113 * 53D) % 260D));
x_1116 = (120D + ((n_1113 * 211D) % 620D));
s_1117 = H473(y_1115);
light_974.V(Add(Call(ell_14, V.Undef, ((V)(x_1116)), ((V)(y_1115)), ((V)((34D * s_1117))), ((V)((12D * s_1117)))), Call(ell_14, V.Undef, ((V)((x_1116 + (24D * s_1117)))), ((V)((y_1115 - (6D * s_1117)))), ((V)((20D * s_1117))), ((V)((10D * s_1117))))));
n_1113++;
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
return Lit(ref _sh[10], _ln[10], ((V)(lines_972.Str)), ((V)(dark_973.Str)), ((V)(light_974.Str)), tiles_975);
return default;
}, 2, "floor", false);
shell_73 = Fn((V _self1118, int _argc1119, V rk_1125, V sf_1126, V lockOf_1127, V _a1124, V[] _rest1120) => {
MC[] _mc1154 = _mc;
IC[] _ic1153 = _ic;
V R_1128 = default;
V locks_1129 = default;
V kf_1130 = default;
V key_1131 = default;
V P_1132 = default;
V o_1133 = default;
V T_1134 = default;
V @out_1135 = default;
V junk_1136 = default;
V dark_1137 = default;
V Rr_1138 = default;
V doors_1139 = default;
V top_1140 = default;
V fs_1141 = default;
V fl_1142 = default;
if (_self1118.IsNullish) _self1118 = GlobalV;
R_1128 = GetK(ROOMS_31, rk_1125);
sf_1126 = (sf_1126 is var _t1143 && Truthy(_t1143) ? _t1143 : NewObj(0).V);
locks_1129 = InvokeC(GetC(R_1128, "doors", ref _ic1153[95]), "map", ref _mc1154[164], Fn((V _arrowThis1151, int _argc1144, V d_1150, V _a1147, V _a1148, V _a1149, V[] _rest1145) => {
IC[] _ic1152 = _ic;
return (Truthy(lockOf_1127) ? Call(lockOf_1127, V.Undef, GetC(d_1150, "to", ref _ic1152[94])) : ((V)(0D)));
}, 1, "", true));
kf_1130 = ((GetC(X_8, "BIG", ref _ic1153[96]) is var _t1155 && !Truthy(_t1155) ? _t1155 : GetK(GetC(X_8, "BIG", ref _ic1153[97]), rk_1125)) is var _t1156 && Truthy(_t1156) ? _t1156 : ((V)(1D)));
key_1131 = ((V)(JsStrBuf.Begin().V(rk_1125).S("|").V(InvokeC(InvokeC(Call(slotsOf_35, V.Undef, rk_1125), "map", ref _mc1154[165], Fn((V _arrowThis1164, int _argc1157, V s_1163, V _a1160, V _a1161, V _a1162, V[] _rest1158) => {
return (GetK(sf_1126, s_1163) is var _t1165 && Truthy(_t1165) ? _t1165 : GetK(DEF_28, s_1163));
}, 1, "", true)), "join", ref _mc1154[166], ((V)(",")))).S("|").V(InvokeC(locks_1129, "join", ref _mc1154[167], ((V)(",")))).S("|").V(kf_1130).S("|").V((!GetC(sf_1126, "lx", ref _ic1153[99]).IsNullish ? GetC(sf_1126, "lx", ref _ic1153[98]) : ((V)("")))).S("|").V((GetC(sf_1126, "lz", ref _ic1153[100]) is var _t1166 && Truthy(_t1166) ? _t1166 : ((V)(1D)))).S("|").S((Truthy((GetK(SPEC_27, GetC(sf_1126, "win", ref _ic1153[101])) is var _t1167 && !Truthy(_t1167) ? _t1167 : GetC(GetK(SPEC_27, GetC(sf_1126, "win", ref _ic1153[102])), "ir", ref _ic1153[103]))) ? "ir" : "")).End()));
if (Truthy(GetK(SH_72, key_1131))) {
return GetK(SH_72, key_1131);
}
P_1132 = Call(palette_37, V.Undef, rk_1125, sf_1126);
o_1133 = Arr();
T_1134 = Arr();
@out_1135 = (!(!(Truthy(GetC(R_1128, "out", ref _ic1153[104])))) ? V.True : V.False);
junk_1136 = ((((!(Truthy(@out_1135)) && SEqS(GetC(Call(specOf_36, V.Undef, ((V)("wall")), GetC(sf_1126, "wall", ref _ic1153[105])), "pat", ref _ic1153[106]), "peel")) && SEqS((GetC(sf_1126, "trim", ref _ic1153[107]) is var _t1168 && Truthy(_t1168) ? _t1168 : GetC(DEF_28, "trim", ref _ic1153[108])), "t_scuff")) && SEqS((GetC(sf_1126, "floor", ref _ic1153[109]) is var _t1169 && Truthy(_t1169) ? _t1169 : GetC(DEF_28, "floor", ref _ic1153[110])), "f_boards")) ? V.True : V.False);
dark_1137 = ((((!(Truthy(@out_1135)) && LtN(Call(lum_26, V.Undef, GetC(P_1132, "b0", ref _ic1153[111])), 0.4)) && SEqS(rk_1125, "dance")) || ((!(Truthy(@out_1135)) && SEqS(GetC(Call(specOf_36, V.Undef, ((V)("floor")), GetC(sf_1126, "floor", ref _ic1153[112])), "ft", ref _ic1153[113]), "dance")) && LtN(Call(lum_26, V.Undef, GetC(P_1132, "b0", ref _ic1153[114])), 0.5))) ? V.True : V.False);
Rr_1138 = Lit(ref _sh[11], _ln[11], dark_1137);
if (Truthy(@out_1135)) {
Call(fence_45, V.Undef, o_1133, Call(specOf_36, V.Undef, ((V)("fence")), GetC(sf_1126, "fence", ref _ic1153[115])));
} else {
if (Truthy(junk_1136)) {
Call(rust_43, V.Undef, o_1133, P_1132);
}
}
InvokeC((GetC(R_1128, "fixed", ref _ic1153[116]) is var _t1178 && Truthy(_t1178) ? _t1178 : Arr()), "forEach", ref _mc1154[168], Fn((V _arrowThis1177, int _argc1170, V a_1176, V _a1173, V _a1174, V _a1175, V[] _rest1171) => {
return Call(@fixed_44, V.Undef, GetI(a_1176, 0), a_1176, P_1132, o_1133, T_1134);
}, 1, "", true));
if (!(Truthy(@out_1135))) {
if (!GetC(R_1128, "winX", ref _ic1153[117]).IsNullish) {
Call(window__40, V.Undef, o_1133, GetC(R_1128, "winX", ref _ic1153[118]), Call(specOf_36, V.Undef, ((V)("win")), GetC(sf_1126, "win", ref _ic1153[119])));
}
if (!GetC(R_1128, "artX", ref _ic1153[120]).IsNullish) {
Call(art_42, V.Undef, o_1133, GetC(R_1128, "artX", ref _ic1153[121]), Call(specOf_36, V.Undef, ((V)("art")), GetC(sf_1126, "art", ref _ic1153[122])), T_1134);
}
}
doors_1139 = Arr();
top_1140 = Arr();
if (Truthy(@out_1135)) {
Call(ylights_47, V.Undef, top_1140, Call(specOf_36, V.Undef, ((V)("ylight")), GetC(sf_1126, "ylight", ref _ic1153[123])));
} else {
V LX_1179 = default;
V LS_1180 = default;
V lz_1181 = default;
V n0_1182 = default;
LX_1179 = ((!GetC(R_1128, "lightX", ref _ic1153[126]).IsNullish && !GetC(sf_1126, "lx", ref _ic1153[127]).IsNullish) ? ((V)(ToNum(GetC(sf_1126, "lx", ref _ic1153[124])))) : GetC(R_1128, "lightX", ref _ic1153[125]));
LS_1180 = Call(specOf_36, V.Undef, ((V)("light")), GetC(sf_1126, "light", ref _ic1153[128]));
lz_1181 = (((V)(ToNum(GetC(sf_1126, "lz", ref _ic1153[129])))) is var _t1183 && Truthy(_t1183) ? _t1183 : ((V)(1D)));
if ((!LX_1179.IsNullish && !SEqS(GetC(LS_1180, "k", ref _ic1153[130]), "none"))) {
PushC(top_1140, ref _mc1154[169], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(LX_1179).S(" -72V4").End())), ((V)("none")), ((V)("#7a6a58")), ((V)(1.6))));
}
n0_1182 = GetLen(top_1140);
Call(light_41, V.Undef, top_1140, LX_1179, LS_1180);
if ((!SEqN(lz_1181, 1D) && !LX_1179.IsNullish)) {
{
V i_1184 = default;
i_1184 = n0_1182;
while (true) {
if (!(Lt(i_1184, GetLen(top_1140)))) break;
SetC(GetK(top_1140, i_1184), "tf", ((V)(JsStrBuf.Begin().S("matrix(").V(lz_1181).S(" 0 0 ").V(lz_1181).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(LX_1179) * (1D - ToNum(lz_1181))))))).S(" 0)").End())), ref _ic1153[131]);
PostInc(ref i_1184, 1D);
}
}
}
}
fs_1141 = (Truthy(@out_1135) ? Call(specOf_36, V.Undef, ((V)("ground")), GetC(sf_1126, "ground", ref _ic1153[132])) : Call(specOf_36, V.Undef, ((V)("floor")), GetC(sf_1126, "floor", ref _ic1153[133])));
fl_1142 = Call(floor_71, V.Undef, GetC(fs_1141, "ft", ref _ic1153[134]), kf_1130);
SetK(SH_72, key_1131, Lit(ref _sh[13], _ln[13], P_1132, InvokeC(InvokeC(o_1133, "concat", ref _mc1154[170], top_1140), "map", ref _mc1154[171], Fn((V _arrowThis1193, int _argc1186, V p_1192, V _a1189, V _a1190, V _a1191, V[] _rest1187) => {
IC[] _ic1194 = _ic;
return (GetC(p_1192, "tf", ref _ic1194[135]).IsNullish ? Object_assign(p_1192, Lit(ref _sh[12], _ln[12], ((V)("")))) : p_1192);
}, 1, "", true)), T_1134, doors_1139, fl_1142, GetC(fs_1141, "op", ref _ic1153[136]), (Truthy(@out_1135) ? ((V)("siding")) : GetC(Call(specOf_36, V.Undef, ((V)("wall")), GetC(sf_1126, "wall", ref _ic1153[137])), "pat", ref _ic1153[138])), @out_1135, dark_1137, junk_1136, GetC(R_1128, "name", ref _ic1153[139]), (Truthy(@out_1135) ? V.Null : GetC(Call(specOf_36, V.Undef, ((V)("light")), GetC(sf_1126, "light", ref _ic1153[140])), "k", ref _ic1153[141]))));
return GetK(SH_72, key_1131);
return default;
}, 3, "shell", false);
swatch_75 = Fn((V _self1195, int _argc1196, V id_1202, V _a1199, V _a1200, V _a1201, V[] _rest1197) => {
MC[] _mc1209 = _mc;
IC[] _ic1208 = _ic;
V M_1203 = default;
V S_1204 = default;
V o_1205 = default;
V T_1206 = default;
V sl_1207 = default;
if (_self1195.IsNullish) _self1195 = GlobalV;
M_1203 = GetK(GetC(X_8, "SURF", ref _ic1208[142]), id_1202);
S_1204 = GetK(SPEC_27, id_1202);
if ((!(Truthy(M_1203)) || !(Truthy(S_1204)))) {
return Lit(ref _sh[14], _ln[14], ((V)("0 0 80 56")), Arr());
}
o_1205 = Arr();
T_1206 = Arr();
sl_1207 = GetC(M_1203, "arch", ref _ic1208[143]);
if (SEqS(sl_1207, "wall")) {
PushC(o_1205, ref _mc1209[172], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(56D)), ((V)(6D))), GetC(S_1204, "b0", ref _ic1208[144])));
InvokeC(Call((GetK(MOTIF_74, GetC(S_1204, "pat", ref _ic1208[146])) is var _t1226 && Truthy(_t1226) ? _t1226 : Fn((V _arrowThis1225, int _argc1219, V _a1221, V _a1222, V _a1223, V _a1224, V[] _rest1220) => {
return Arr();
}, 0, "", true)), V.Undef, GetC(S_1204, "pc", ref _ic1208[145])), "forEach", ref _mc1209[174], Fn((V _arrowThis1217, int _argc1210, V p_1216, V _a1213, V _a1214, V _a1215, V[] _rest1211) => {
MC[] _mc1218 = _mc;
return PushC(o_1205, ref _mc1218[173], p_1216);
}, 1, "", true));
PushC(o_1205, ref _mc1209[175], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(80D)), ((V)(16D)), ((V)(0D))), ((V)("#d8cbb4")), ((V)(0D)), ((V)(0D)), ((V)(0D))));
return Lit(ref _sh[15], _ln[15], ((V)("0 0 80 56")), o_1205);
}
if (SEqS(sl_1207, "trim")) {
InvokeC(o_1205, "push", ref _mc1209[176], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(56D)), ((V)(6D))), ((V)("#efe6d6"))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(80D)), ((V)(30D)), ((V)(0D))), GetC(S_1204, "w0", ref _ic1208[147])), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(80D)), ((V)(4D)), ((V)(0D))), GetC(S_1204, "trim", ref _ic1208[148])));
return Lit(ref _sh[16], _ln[16], ((V)("0 0 80 56")), o_1205);
}
if ((SEqS(sl_1207, "floor") || SEqS(sl_1207, "ground"))) {
V P_1227 = default;
V L_1228 = default;
P_1227 = Lit(ref _sh[17], _ln[17], GetC(S_1204, "f1", ref _ic1208[149]));
PushC(o_1205, ref _mc1209[177], Call(pd_20, V.Undef, ((V)("M14 0H66L80 56H0Z")), GetC(S_1204, "f1", ref _ic1208[150])));
L_1228 = (GetK(Lit(ref _sh[18], _ln[18], ((V)("M22 0L14 56M34 0L30 56M46 0L50 56M58 0L66 56")), ((V)("M28 0L22 56M52 0L58 56")), ((V)("")), ((V)("")), ((V)("M28 0L24 56M40 0V56M52 0L56 56M0 28H80")), ((V)("M40 0V56M0 26H80")), ((V)("M40 0V56M0 26H80M10 40q14 -6 24 2")), ((V)("M20 6l10 10l10 -10l10 10l10 -10M16 26l10 10l10 -10l10 10l10 -10M12 46l10 10l10 -10l10 10l10 -10")), ((V)("M14 0L40 56M40 0L66 56M66 0L40 56M40 0L14 56")), ((V)("")), ((V)("M20 30l-2 -5M24 30l1 -6M50 18l-2 -5M54 18l1 -6M40 46l-2 -5M44 46l1 -6")), ((V)("M20 30l-2 -5M24 30l1 -6M56 40l-2 -5")), ((V)("M0 18H80M0 38H80M30 0V18M54 18V38M24 38V56")), ((V)(""))), GetC(S_1204, "ft", ref _ic1208[151])) is var _t1229 && Truthy(_t1229) ? _t1229 : ((V)("")));
if ((SEqS(GetC(S_1204, "ft", ref _ic1208[152]), "checker") || SEqS(GetC(S_1204, "ft", ref _ic1208[153]), "dance"))) {
InvokeC(Arr(Arr(((V)(14D)), ((V)(0D))), Arr(((V)(40D)), ((V)(14D))), Arr(((V)(14D)), ((V)(28D))), Arr(((V)(40D)), ((V)(42D))), Arr(((V)(66D)), ((V)(28D)))), "forEach", ref _mc1209[179], Fn((V _arrowThis1242, int _argc1230, V _a1232, V i_1236, V _a1234, V _a1235, V[] _rest1231) => {
MC[] _mc1244 = _mc;
IC[] _ic1243 = _ic;
V x_1239 = default;
V y_1241 = default;
{ V _t1237 = ListOf(_a1232);
{ V _t1238 = GetIdx(_t1237, 0D);
x_1239 = _t1238; }
{ V _t1240 = GetIdx(_t1237, 1D);
y_1241 = _t1240; }
}
return PushC(o_1205, ref _mc1244[178], Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((ToNum(x_1239) - 4D))), y_1241, ((V)(22D)), ((V)(14D)), ((V)(0D))), (SEqS(GetC(S_1204, "ft", ref _ic1243[156]), "dance") ? GetK(GetC(K_9, "NEON", ref _ic1243[154]), i_1236) : GetC(S_1204, "fd", ref _ic1243[155])), ((V)(0D)), ((V)(0D)), ((V)((SEqS(GetC(S_1204, "ft", ref _ic1243[157]), "dance") ? 0.9 : 0.85)))));
}, 2, "", true));
}
if (SEqS(GetC(S_1204, "ft", ref _ic1208[158]), "ballroom")) {
InvokeC(Arr(Arr(((V)(24D)), ((V)(14D))), Arr(((V)(52D)), ((V)(30D))), Arr(((V)(34D)), ((V)(44D))), Arr(((V)(62D)), ((V)(12D)))), "forEach", ref _mc1209[181], Fn((V _arrowThis1256, int _argc1245, V _a1247, V _a1248, V _a1249, V _a1250, V[] _rest1246) => {
MC[] _mc1258 = _mc;
IC[] _ic1257 = _ic;
V x_1253 = default;
V y_1255 = default;
{ V _t1251 = ListOf(_a1247);
{ V _t1252 = GetIdx(_t1251, 0D);
x_1253 = _t1252; }
{ V _t1254 = GetIdx(_t1251, 1D);
y_1255 = _t1254; }
}
return PushC(o_1205, ref _mc1258[180], Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_1253, y_1255, ((V)(2.4))), GetC(S_1204, "fli", ref _ic1257[159])));
}, 1, "", true));
}
if (SEqS(GetC(S_1204, "ft", ref _ic1208[160]), "patchy")) {
PushC(o_1205, ref _mc1209[182], Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(50D)), ((V)(36D)), ((V)(14D)), ((V)(6D))), GetC(S_1204, "fd", ref _ic1208[161]), ((V)(0D)), ((V)(0D)), ((V)(0.8))));
}
if (SEqS(GetC(S_1204, "ft", ref _ic1208[162]), "cloud")) {
InvokeC(o_1205, "push", ref _mc1209[183], Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(30D)), ((V)(22D)), ((V)(14D)), ((V)(6D))), WH_16), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(52D)), ((V)(40D)), ((V)(16D)), ((V)(6D))), WH_16));
}
if (Truthy(L_1228)) {
PushC(o_1205, ref _mc1209[184], Call(pd_20, V.Undef, L_1228, ((V)("none")), GetC(S_1204, "fl", ref _ic1208[163]), ((V)(1.4))));
}
return Lit(ref _sh[19], _ln[19], ((V)("0 0 80 56")), o_1205);
}
if (SEqS(sl_1207, "win")) {
Call(window__40, V.Undef, o_1205, ((V)(0D)), S_1204);
return Lit(ref _sh[20], _ln[20], ((V)("-56 -12 112 92")), o_1205);
}
if (SEqS(sl_1207, "light")) {
if (SEqS(GetC(S_1204, "k", ref _ic1208[164]), "none")) {
return Lit(ref _sh[21], _ln[21], ((V)("0 0 80 56")), Arr());
}
Call(light_41, V.Undef, o_1205, ((V)(0D)), S_1204, ((V)(1D)));
return Lit(ref _sh[22], _ln[22], ((V)(((SEqS(GetC(S_1204, "k", ref _ic1208[165]), "laser") || SEqS(GetC(S_1204, "k", ref _ic1208[166]), "truss")) ? "-50 -4 100 70" : "-46 -4 92 64"))), o_1205);
}
if (SEqS(sl_1207, "art")) {
Call(art_42, V.Undef, o_1205, ((V)(0D)), S_1204, T_1206);
return Lit(ref _sh[23], _ln[23], ((V)("-40 6 80 62")), o_1205);
}
if (SEqS(sl_1207, "door")) {
V P_1259 = default;
P_1259 = Lit(ref _sh[24], _ln[24], GetC(S_1204, "c", ref _ic1208[167]), GetC(S_1204, "cl", ref _ic1208[168]), CR_15);
Call(door_54, V.Undef, Lit(ref _sh[25], _ln[25], ((V)("B")), ((V)(0D)), ((V)("living")), ((V)("door"))), P_1259, o_1205, Arr(), NewObj(0).V, S_1204, ((V)(0D)), ((V)(1D)));
return Lit(ref _sh[26], _ln[26], ((V)("-40 16 80 86")), o_1205);
}
if (SEqS(sl_1207, "fence")) {
V c_1260 = default;
V d_1261 = default;
c_1260 = GetC(S_1204, "c", ref _ic1208[169]);
d_1261 = Call(shade_11, V.Undef, c_1260, ((V)(0.75)));
{
double i_1262 = 0;
i_1262 = 0D;
while (true) {
if (!((i_1262 < 5D))) break;
double x_1264 = 0;
double h_1265 = 0;
double tilt_1266 = 0;
x_1264 = (6D + (i_1262 * 15D));
h_1265 = (SEqS(GetC(S_1204, "k", ref _ic1208[171]), "gold") ? 46D : (SEqS(GetC(S_1204, "k", ref _ic1208[170]), "slat") ? 44D : 38D));
tilt_1266 = ((SEqS(GetC(S_1204, "k", ref _ic1208[172]), "broken") && (i_1262 == 2D)) ? 8D : 0D);
if ((SEqS(GetC(S_1204, "k", ref _ic1208[173]), "broken") && (i_1262 == 3D))) {
goto _cont1263;
}
PushC(o_1205, ref _mc1209[185], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(x_1264).S(" 56V").N(((56D - h_1265) + tilt_1266)).S("L").N((x_1264 + 6D)).S(" ").N((((56D - h_1265) - (SEqS(GetC(S_1204, "k", ref _ic1208[174]), "slat") ? 0D : 7D)) + tilt_1266)).S("L").N((x_1264 + 12D)).S(" ").N(((56D - h_1265) + tilt_1266)).S("V56Z").End())), c_1260, d_1261, ((V)(1.2))));
if (SEqS(GetC(S_1204, "k", ref _ic1208[175]), "cane")) {
PushC(o_1205, ref _mc1209[186], Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((x_1264 + 1D)).S(" 30l10 -4M").N((x_1264 + 1D)).S(" 42l10 -4").End())), ((V)("none")), ((V)("#e2554a")), ((V)(3D))));
}
if (SEqS(GetC(S_1204, "k", ref _ic1208[176]), "gold")) {
PushC(o_1205, ref _mc1209[187], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)((x_1264 + 6D))), ((V)(6D)), ((V)(3D))), ((V)("url(#hsGold)"))));
}
_cont1263: ;
i_1262++;
}
}
return Lit(ref _sh[27], _ln[27], ((V)("0 0 80 56")), o_1205);
}
if ((SEqS(sl_1207, "ylight") && !SEqS(GetC(S_1204, "k", ref _ic1208[177]), "string"))) {
if (SEqS(GetC(S_1204, "k", ref _ic1208[178]), "none")) {
return Lit(ref _sh[28], _ln[28], ((V)("0 0 80 56")), Arr());
}
Call(ylights_47, V.Undef, o_1205, S_1204);
return Lit(ref _sh[29], _ln[29], ((V)((SEqS(GetC(S_1204, "k", ref _ic1208[179]), "torch") ? "0 40 200 140" : "230 -4 300 110"))), o_1205);
}
if (SEqS(sl_1207, "ylight")) {
if (SEqS(GetC(S_1204, "k", ref _ic1208[180]), "none")) {
return Lit(ref _sh[30], _ln[30], ((V)("0 0 80 56")), Arr());
}
PushC(o_1205, ref _mc1209[188], Call(pd_20, V.Undef, ((V)("M0 10Q40 40 80 10")), ((V)("none")), ((V)("#5a4a40")), ((V)(1.6))));
InvokeC(Arr(((V)("#ff9d4a")), ((V)("#ffd66b")), ((V)("#a6f06a")), ((V)("#6ac8ff")), ((V)("#8f7bff"))), "forEach", ref _mc1209[190], Fn((V _arrowThis1275, int _argc1267, V c_1273, V i_1274, V _a1271, V _a1272, V[] _rest1268) => {
MC[] _mc1279 = _mc;
double t_1276 = 0;
double x_1277 = 0;
double y_1278 = 0;
t_1276 = (ToNum(Add(i_1274, ((V)(0.5)))) / 5D);
x_1277 = (t_1276 * 80D);
y_1278 = ((10D + ((((30D * 4D) * t_1276) * (1D - t_1276)) * 0.5)) + 6D);
InvokeC(o_1205, "push", ref _mc1279[189], Call(pd_20, V.Undef, Call(circ_13, V.Undef, ((V)(x_1277)), ((V)(y_1278)), ((V)(8D))), c_1273, ((V)(0D)), ((V)(0D)), ((V)(0.3))), Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(x_1277)), ((V)(y_1278)), ((V)(4D)), ((V)(5.5))), c_1273));
return default;
}, 2, "", true));
return Lit(ref _sh[31], _ln[31], ((V)("0 0 80 56")), o_1205);
}
return Lit(ref _sh[32], _ln[32], ((V)("0 0 80 56")), Arr());
return default;
}, 1, "swatch", false);
X_8 = GetC(GV("window", ref _ic1280[181]), "House3D", ref _ic1280[182]);
if (!(Truthy(((X_8 is var _t1281 && !Truthy(_t1281) ? _t1281 : GetC(X_8, "K", ref _ic1280[183])) is var _t1282 && !Truthy(_t1282) ? _t1282 : GetC(X_8, "CAT", ref _ic1280[184]))))) {
Call(GV("setTimeout", ref _ic1280[185]), V.Undef, boot_1283.v, ((V)(20D)));
return default;
}
if (Truthy(GetC(X_8, "SPEC", ref _ic1280[186]))) {
return default;
}
K_9 = GetC(X_8, "K", ref _ic1280[187]);
{ V _t1284 = K_9;
if (_t1284.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1284));
{ V _t1285 = Get(_t1284, "mix");
mix_10 = _t1285; }
{ V _t1286 = Get(_t1284, "shade");
shade_11 = _t1286; }
{ V _t1287 = Get(_t1284, "f1");
f1_12 = _t1287; }
{ V _t1288 = Get(_t1284, "circ");
circ_13 = _t1288; }
{ V _t1289 = Get(_t1284, "ell");
ell_14 = _t1289; } }
CR_15 = ((V)("#fffaf1"));
WH_16 = ((V)("#ffffff"));
GOLD_17 = ((V)("#e2b14a"));
VW_18 = 852D;
FY0_19 = GetC(X_8, "FY0", ref _ic1280[188]);
pd_20 = Fn((V _arrowThis1301, int _argc1290, V d_1296, V f_1297, V s_1298, V w_1299, V[] _rest1291) => {
V o_1300 = default;
o_1300 = (_argc1290 > 4 ? _rest1291[0] : V.Undef);
return Lit(ref _sh[33], _ln[33], d_1296, f_1297, (s_1298 is var _t1302 && Truthy(_t1302) ? _t1302 : ((V)("none"))), (w_1299 is var _t1303 && Truthy(_t1303) ? _t1303 : ((V)(0D))), (o_1300.IsNullish ? ((V)(1D)) : o_1300));
}, 5, "", true);
rr_21 = Fn((V _arrowThis1315, int _argc1304, V x_1310, V y_1311, V w_1312, V h_1313, V[] _rest1305) => {
V r_1314 = default;
r_1314 = (_argc1304 > 4 ? _rest1305[0] : V.Undef);
r_1314 = ((V)(Min(ToNum(r_1314), (ToNum(w_1312) / 2D), (ToNum(h_1313) / 2D))));
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_12, V.Undef, Add(x_1310, r_1314))).S(" ").V(Call(f1_12, V.Undef, y_1311)).S("H").V(Call(f1_12, V.Undef, ((V)((ToNum(Add(x_1310, w_1312)) - ToNum(r_1314)))))).S("A").V(r_1314).S(" ").V(r_1314).S(" 0 0 1 ").V(Call(f1_12, V.Undef, Add(x_1310, w_1312))).S(" ").V(Call(f1_12, V.Undef, Add(y_1311, r_1314))).S("V").V(Call(f1_12, V.Undef, ((V)((ToNum(Add(y_1311, h_1313)) - ToNum(r_1314)))))).S("A").V(r_1314).S(" ").V(r_1314).S(" 0 0 1 ").V(Call(f1_12, V.Undef, ((V)((ToNum(Add(x_1310, w_1312)) - ToNum(r_1314)))))).S(" ").V(Call(f1_12, V.Undef, Add(y_1311, h_1313))).S("H").V(Call(f1_12, V.Undef, Add(x_1310, r_1314))).S("A").V(r_1314).S(" ").V(r_1314).S(" 0 0 1 ").V(Call(f1_12, V.Undef, x_1310)).S(" ").V(Call(f1_12, V.Undef, ((V)((ToNum(Add(y_1311, h_1313)) - ToNum(r_1314)))))).S("V").V(Call(f1_12, V.Undef, Add(y_1311, r_1314))).S("A").V(r_1314).S(" ").V(r_1314).S(" 0 0 1 ").V(Call(f1_12, V.Undef, Add(x_1310, r_1314))).S(" ").V(Call(f1_12, V.Undef, y_1311)).S("Z").End()));
return default;
}, 5, "", true);
BL_22 = 100D;
BR_23 = 752D;
WY_24 = Fn((V _arrowThis1322, int _argc1316, V y_474, V _a1319, V _a1320, V _a1321, V[] _rest1317) => {
return ((V)(((652D + (1.235 * (ToNum(y_474) - 100D))) / 652D)));
}, 1, "", true);
sideB_25 = FnTup((V _arrowThis1331, int _argc1323, V s_1329, V t_1330, V _a1327, V _a1328, V[] _rest1324) => {
return (SEqS(s_1329, "L") ? new Tup(((V)((BL_22 - (BL_22 * ToNum(t_1330))))), ((V)((100D + (162D * ToNum(t_1330)))))) : new Tup(((V)((BR_23 + ((852D - BR_23) * ToNum(t_1330))))), ((V)((100D + (162D * ToNum(t_1330)))))));
}, 2, "", true);
lum_26 = Fn((V _arrowThis1339, int _argc1332, V h_1338, V _a1335, V _a1336, V _a1337, V[] _rest1333) => {
MC[] _mc1341 = _mc;
double c_1340 = 0;
c_1340 = ParseInt(InvokeC(h_1338, "slice", ref _mc1341[191], ((V)(1D))), ((V)(16D)));
return ((V)(((((((double)(ToInt32(((double)(ToInt32(c_1340) >> (int)(ToUint32(16D) & 31)))) & ToInt32(255D))) * 0.3) + (((double)(ToInt32(((double)(ToInt32(c_1340) >> (int)(ToUint32(8D) & 31)))) & ToInt32(255D))) * 0.59)) + (((double)(ToInt32(c_1340) & ToInt32(255D))) * 0.11)) / 255D)));
return default;
}, 1, "", true);
SPEC_27 = NewObj(70).Put("w_peel", Lit(ref _sh[34], _ln[34], ((V)("peel")), ((V)("#d9c9ae")), ((V)("#e6d9c2")), ((V)("#c2ab88")))).Put("w_plaster", Lit(ref _sh[35], _ln[35], ((V)("plaster")), ((V)("#e8dcc6")), ((V)("#f1e8d6")), ((V)("#d8c8aa")))).Put("w_daisy", Lit(ref _sh[36], _ln[36], ((V)("daisy")), ((V)("#f3ecd2")), ((V)("#faf4e2")), ((V)("#e8c860")))).Put("w_tile", Lit(ref _sh[37], _ln[37], ((V)("tile")), ((V)("#d7ecf3")), ((V)("#e8f5f9")), ((V)("#bcdbe6")))).Put("w_burst", Lit(ref _sh[38], _ln[38], ((V)("burst")), ((V)("#bfe8e0")), ((V)("#d8f3ee")), ((V)("#ffffff")))).Put("w_linen", Lit(ref _sh[39], _ln[39], ((V)("linen")), ((V)("#e6e3dc")), ((V)("#efede8")), ((V)("#d4d0c6")))).Put("w_candy", Lit(ref _sh[40], _ln[40], ((V)("candy")), ((V)("#e6ddff")), ((V)("#f1ebff")), ((V)("#fff4c0")))).Put("w_damask", Lit(ref _sh[41], _ln[41], ((V)("damask")), ((V)("#efe2c4")), ((V)("#f6ebd3")), ((V)("#d4ad5a")))).Put("f_boards", Lit(ref _sh[42], _ln[42], ((V)("boards")), ((V)("#a88a66")), ((V)("#b89a74")), ((V)("#c4a882")), ((V)("#7d6248")), ((V)("#5e4632")), ((V)("#cbb08a")), Arr(((V)(0.55)), ((V)(0.18)), ((V)(0.7))))).Put("f_lino", Lit(ref _sh[43], _ln[43], ((V)("lino")), ((V)("#cfc6a8")), ((V)("#ddd5ba")), ((V)("#e8e1ca")), ((V)("#b5aa8a")), ((V)("#c2b896")), ((V)("#efe9d6")), Arr(((V)(0.4)), ((V)(0.4)), ((V)(0.5))))).Put("f_oak", Lit(ref _sh[44], _ln[44], ((V)("wood")), ((V)("#c98d52")), ((V)("#e0a96e")), ((V)("#f0c590")), ((V)("#a86b36")), ((V)("#b87a40")), ((V)("#fff2d8")), Arr(((V)(0.22)), ((V)(0.18)), ((V)(0.42))))).Put("f_check", Lit(ref _sh[45], _ln[45], ((V)("checker")), ((V)("#f3efe6")), ((V)("#f8f5ee")), ((V)("#ffffff")), ((V)("#d8d0c0")), ((V)("#3d4048")), ((V)("#ffffff")), Arr(((V)(0.8)), ((V)(0D)), ((V)(0.2))))).Put("f_lightup", Lit(ref _sh[46], _ln[46], ((V)("dance")), ((V)("#1c1f4d")), ((V)("#22265a")), ((V)("#292e68")), ((V)("#3d4596")), ((V)("#2a2e66")), ((V)("#2a2e66")), Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))))).Put("f_herring", Lit(ref _sh[47], _ln[47], ((V)("herring")), ((V)("#d6b98e")), ((V)("#e2c79e")), ((V)("#ecd5b0")), ((V)("#b8956a")), ((V)("#c9a87c")), ((V)("#f4e2c4")), Arr(((V)(0.3)), ((V)(0.3)), ((V)(0.55))))).Put("f_wafer", Lit(ref _sh[48], _ln[48], ((V)("wafer")), ((V)("#e8c88e")), ((V)("#f0d6a2")), ((V)("#f6e2b8")), ((V)("#c9a466")), ((V)("#ddb878")), ((V)("#fbeecf")), Arr(((V)(0.3)), ((V)(0.3)), ((V)(0.7))))).Put("f_marble", Lit(ref _sh[49], _ln[49], ((V)("marble")), ((V)("#e8e4dc")), ((V)("#f2efe8")), ((V)("#faf8f3")), ((V)("#cfc8bb")), ((V)("#ddd6c8")), ((V)("#ffffff")), Arr(((V)(0.3)), ((V)(0.5)), ((V)(0.6))))).Put("f_ballroom", Lit(ref _sh[50], _ln[50], ((V)("ballroom")), ((V)("#5e1a26")), ((V)("#6e2230")), ((V)("#7f2a3a")), ((V)("#c9963f")), ((V)("#521620")), ((V)("#ffe2a0")), Arr(((V)(0.5)), ((V)(0.9)), ((V)(0.45))))).Put("g_patchy", Lit(ref _sh[51], _ln[51], ((V)("patchy")), ((V)("#a3b46a")), ((V)("#b2c27a")), ((V)("#bccb86")), ((V)("#7d8c48")), ((V)("#a88a5c")), ((V)("#c8d696")), Arr(((V)(0.75)), ((V)(0.3)), ((V)(0.55))))).Put("g_clover", Lit(ref _sh[52], _ln[52], ((V)("grass")), ((V)("#7fbd5e")), ((V)("#93cf70")), ((V)("#a5dc84")), ((V)("#6fae50")), ((V)("#86c466")), ((V)("#b2e494")), Arr(((V)(0D)), ((V)(0.22)), ((V)(0.5))))).Put("g_patio", Lit(ref _sh[53], _ln[53], ((V)("patio")), ((V)("#cfc8bb")), ((V)("#dcd6ca")), ((V)("#e6e1d6")), ((V)("#aea594")), ((V)("#c2baa8")), ((V)("#efebe2")), Arr(((V)(0.3)), ((V)(0.3)), ((V)(0.7))))).Put("g_mint", Lit(ref _sh[54], _ln[54], ((V)("grass")), ((V)("#9fe0c4")), ((V)("#b4ead2")), ((V)("#c6f1de")), ((V)("#7cc9a8")), ((V)("#a0dcc0")), ((V)("#fff4c0")), Arr(((V)(0D)), ((V)(0.3)), ((V)(0.5))))).Put("g_cloud", Lit(ref _sh[55], _ln[55], ((V)("cloud")), ((V)("#dfeefa")), ((V)("#eaf4fc")), ((V)("#f6fbff")), ((V)("#bcd8ee")), ((V)("#cfe4f4")), ((V)("#ffffff")), Arr(((V)(0D)), ((V)(0.9)), ((V)(0.4))))).Put("t_scuff", Lit(ref _sh[56], _ln[56], ((V)("#b9ab92")), ((V)("#a99a80")), ((V)("#d9cdb5")))).Put("t_ging", Lit(ref _sh[57], _ln[57], ((V)("#e3946a")), ((V)("#d4845a")), ((V)("#fffaf1")))).Put("t_pastel", Lit(ref _sh[58], _ln[58], ((V)("#bfe3d4")), ((V)("#a3d3c0")), ((V)("#fffaf1")))).Put("t_stripe", Lit(ref _sh[59], _ln[59], ((V)("#e2554a")), ((V)("#c9443a")), ((V)("#fffaf1")))).Put("t_min", Lit(ref _sh[60], _ln[60], ((V)("#3e4046")), ((V)("#34363b")), ((V)("#f1eee8")))).Put("t_frost", Lit(ref _sh[61], _ln[61], ((V)("#fff1a0")), ((V)("#f3e48a")), ((V)("#ffffff")))).Put("t_gold", Lit(ref _sh[62], _ln[62], ((V)("#7f2030")), ((V)("#6a1a28")), ((V)("#e2b14a")))).Put("win_crack", Lit(ref _sh[63], _ln[63], ((V)("crack")), ((V)("#cbbfa6")))).Put("win_oil", Lit(ref _sh[64], _ln[64], ((V)("curt")), ((V)("#e8dcc6")), ((V)("#c9a85a")))).Put("win_lace", Lit(ref _sh[65], _ln[65], ((V)("lace")), CR_15, WH_16)).Put("win_flower", Lit(ref _sh[66], _ln[66], ((V)("flower")), CR_15, ((V)("#e3946a")))).Put("win_port", Lit(ref _sh[67], _ln[67], ((V)("port")), ((V)("#d5dde2")))).Put("win_big", Lit(ref _sh[68], _ln[68], ((V)("big")), ((V)("#2c2d31")))).Put("win_bonbon", Lit(ref _sh[69], _ln[69], ((V)("bonbon")), ((V)("#cdb8f5")))).Put("win_arch", Lit(ref _sh[70], _ln[70], ((V)("arch")), GOLD_17, ((V)("#7a1e2c")))).Put("l_none", Lit(ref _sh[71], _ln[71], ((V)("none")))).Put("l_bulb", Lit(ref _sh[72], _ln[72], ((V)("bulb")))).Put("l_jar", Lit(ref _sh[73], _ln[73], ((V)("jar")))).Put("l_wicker", Lit(ref _sh[74], _ln[74], ((V)("wicker")))).Put("l_neon", Lit(ref _sh[75], _ln[75], ((V)("neon")))).Put("l_disco", Lit(ref _sh[76], _ln[76], ((V)("disco")))).Put("l_globe", Lit(ref _sh[77], _ln[77], ((V)("globe")))).Put("l_sprinkle", Lit(ref _sh[78], _ln[78], ((V)("sprinkle")))).Put("l_chand", Lit(ref _sh[79], _ln[79], ((V)("chand")))).Put("a_none", Lit(ref _sh[80], _ln[80], ((V)("none")))).Put("a_cards", Lit(ref _sh[81], _ln[81], ((V)("cards")))).Put("a_map", Lit(ref _sh[82], _ln[82], ((V)("map")))).Put("a_flowers", Lit(ref _sh[83], _ln[83], ((V)("flowers")))).Put("a_clock", Lit(ref _sh[84], _ln[84], ((V)("clock")))).Put("a_records", Lit(ref _sh[85], _ln[85], ((V)("records")))).Put("a_canvas", Lit(ref _sh[86], _ln[86], ((V)("canvas")))).Put("a_rainbow", Lit(ref _sh[87], _ln[87], ((V)("rainbow")))).Put("a_portrait", Lit(ref _sh[88], _ln[88], ((V)("portrait")))).Put("d_scuff", Lit(ref _sh[89], _ln[89], ((V)("scuff")), ((V)("#a89478")), ((V)("#bfae90")))).Put("d_plank", Lit(ref _sh[90], _ln[90], ((V)("plank")), ((V)("#b08a5e")), ((V)("#c9a576")))).Put("d_arch", Lit(ref _sh[91], _ln[91], ((V)("arch")), ((V)("#9ab886")), ((V)("#c4d8b2")))).Put("d_jet", Lit(ref _sh[92], _ln[92], ((V)("jet")), ((V)("#5cc8c0")), ((V)("#bfeee8")))).Put("d_flush", Lit(ref _sh[93], _ln[93], ((V)("flush")), ((V)("#e9e5dc")), ((V)("#f6f4ef")))).Put("d_ginger", Lit(ref _sh[94], _ln[94], ((V)("ginger")), ((V)("#c98d52")), ((V)("#fffaf1")))).Put("d_palace", Lit(ref _sh[95], _ln[95], ((V)("palace")), ((V)("#f3ead6")), ((V)("#e2b14a")))).Put("y_broken", Lit(ref _sh[96], _ln[96], ((V)("broken")), ((V)("#c9b896")))).Put("y_picket", Lit(ref _sh[97], _ln[97], ((V)("picket")), CR_15)).Put("y_slat", Lit(ref _sh[98], _ln[98], ((V)("slat")), ((V)("#9a7550")))).Put("y_cane", Lit(ref _sh[99], _ln[99], ((V)("cane")), WH_16)).Put("y_gold", Lit(ref _sh[100], _ln[100], ((V)("gold")), GOLD_17)).Put("y_hedge", Lit(ref _sh[101], _ln[101], ((V)("hedge")), CR_15)).Put("yl_none", Lit(ref _sh[102], _ln[102], ((V)("none")))).Put("yl_tiki", Lit(ref _sh[103], _ln[103], ((V)("string")))).V;
DEF_28 = Lit(ref _sh[104], _ln[104], ((V)("w_peel")), ((V)("f_boards")), ((V)("t_scuff")), ((V)("win_crack")), ((V)("l_bulb")), ((V)("a_none")), ((V)("d_scuff")), ((V)("y_broken")), ((V)("g_patchy")), ((V)("yl_none")));
SLOTS_IN_29 = Arr(((V)("wall")), ((V)("floor")), ((V)("trim")), ((V)("win")), ((V)("light")), ((V)("art")));
SLOTS_OUT_30 = Arr(((V)("fence")), ((V)("ground")), ((V)("ylight")));
ROOMS_31 = Lit(ref _sh[130], _ln[130], Lit(ref _sh[108], _ln[108], ((V)("Living Room")), ((V)(1D)), Arr(Lit(ref _sh[105], _ln[105], ((V)("L")), ((V)("kitchen"))), Lit(ref _sh[106], _ln[106], ((V)("R")), ((V)("bathroom"))), Lit(ref _sh[107], _ln[107], ((V)("B")), ((V)(620D)), ((V)("dance")), ((V)("up")))), ((V)(270D)), ((V)(470D)), ((V)(380D)), Arr(Arr(((V)("saggySofa")), ((V)(426D)), ((V)(168D))), Arr(((V)("crateTable")), ((V)(426D)), ((V)(238D))), Arr(((V)("boxTV")), ((V)(232D)), ((V)(156D))))), Lit(ref _sh[112], _ln[112], ((V)("Kitchen")), ((V)(2D)), Arr(Lit(ref _sh[109], _ln[109], ((V)("R")), ((V)("living"))), Lit(ref _sh[110], _ln[110], ((V)("B")), ((V)(430D)), ((V)("backyard")), ((V)("glass"))), Lit(ref _sh[111], _ln[111], ((V)("B")), ((V)(612D)), ((V)("bedroom")), ((V)("up")))), ((V)(262D)), ((V)(521D)), ((V)(340D)), Arr(Arr(((V)("icebox")), ((V)(176D)), ((V)(150D))), Arr(((V)("wobblyCounter")), ((V)(292D)), ((V)(150D))), Arr(((V)("rustyStove")), ((V)(520D)), ((V)(152D))), Arr(((V)("crateStool")), ((V)(440D)), ((V)(256D))))), Lit(ref _sh[115], _ln[115], ((V)("Bathroom")), ((V)(4D)), Arr(Lit(ref _sh[113], _ln[113], ((V)("L")), ((V)("living"))), Lit(ref _sh[114], _ln[114], ((V)("B")), ((V)(640D)), ((V)("backyard")), ((V)("door")))), ((V)(290D)), ((V)(412D)), ((V)(470D)), Arr(Arr(((V)("mirror")), ((V)(520D)))), Arr(Arr(((V)("washtub")), ((V)(300D)), ((V)(176D))), Arr(((V)("chipBasin")), ((V)(520D)), ((V)(152D))), Arr(((V)("oldBasket")), ((V)(690D)), ((V)(250D)))), Arr(Arr(((V)("duck")), ((V)(560D)), ((V)(302D))))), Lit(ref _sh[118], _ln[118], ((V)("Bedroom")), ((V)(6D)), Arr(Lit(ref _sh[116], _ln[116], ((V)("R")), ((V)("dance"))), Lit(ref _sh[117], _ln[117], ((V)("B")), ((V)(620D)), ((V)("kitchen")), ((V)("down")))), ((V)(330D)), ((V)(474D)), ((V)(410D)), Arr(Arr(((V)("oldMattress")), ((V)(330D)), ((V)(198D))), Arr(((V)("crateStand")), ((V)(432D)), ((V)(150D))), Arr(((V)("rickWard")), ((V)(192D)), ((V)(154D))))), Lit(ref _sh[122], _ln[122], ((V)("Backyard")), ((V)(8D)), ((V)(1D)), Arr(Lit(ref _sh[119], _ln[119], ((V)("B")), ((V)(200D)), ((V)("dance")), ((V)("up")), ((V)("STAIRS"))), Lit(ref _sh[120], _ln[120], ((V)("B")), ((V)(360D)), ((V)("bathroom")), ((V)("door"))), Lit(ref _sh[121], _ln[121], ((V)("B")), ((V)(600D)), ((V)("kitchen")), ((V)("glass")))), Arr(Arr(((V)("hwin")), ((V)(480D))), Arr(((V)("hwin")), ((V)(690D)))), Arr(Arr(((V)("tireSwing")), ((V)(470D)), ((V)(204D))), Arr(((V)("oldSandbox")), ((V)(232D)), ((V)(284D))), Arr(((V)("leakyPool")), ((V)(660D)), ((V)(286D)))), Arr()), Lit(ref _sh[127], _ln[127], ((V)("Dance Room")), ((V)(11D)), Arr(Lit(ref _sh[123], _ln[123], ((V)("L")), ((V)("bedroom"))), Lit(ref _sh[124], _ln[124], ((V)("B")), ((V)(200D)), ((V)("living")), ((V)("down"))), Lit(ref _sh[125], _ln[125], ((V)("B")), ((V)(640D)), ((V)("backyard")), ((V)("down")), ((V)("BALCONY"))), Lit(ref _sh[126], _ln[126], ((V)("R")), ((V)("movie")))), V.Null, ((V)(290D)), ((V)(540D)), Arr(Arr(((V)("neon")), ((V)(410D)), ((V)("DANCE")))), Arr(Arr(((V)("crateStage")), ((V)(426D)), ((V)(164D))), Arr(((V)("boombox")), ((V)(318D)), ((V)(150D))), Arr(((V)("recPlayer")), ((V)(226D)), ((V)(198D))))), Lit(ref _sh[129], _ln[129], ((V)("Movie Room")), ((V)(12D)), Arr(Lit(ref _sh[128], _ln[128], ((V)("L")), ((V)("dance")))), ((V)(470D)), ((V)(380D)), Arr()));
RKEYS_32 = Arr(((V)("living")), ((V)("kitchen")), ((V)("bathroom")), ((V)("bedroom")), ((V)("backyard")), ((V)("dance")), ((V)("movie")));
NAME_33 = Lit(ref _sh[131], _ln[131], ((V)("LIVING ROOM")), ((V)("KITCHEN")), ((V)("BATHROOM")), ((V)("BEDROOM")), ((V)("DANCE ROOM")), ((V)("BACKYARD")), ((V)("MOVIE ROOM")));
YARD_34 = Lit(ref _sh[132], _ln[132], ((V)("#f6e7c4")), ((V)("#fbf1da")), ((V)("#9fd2f2")), ((V)("#d4ecf8")), ((V)("#9fd2f2")), ((V)("#d4ecf8")), ((V)("#e9d6ac")), ((V)("#dcc594")), ((V)("#e9d6ac")), ((V)("#dcc594")), CR_15, ((V)("#e3cfa2")), ((V)("#2a4a1a")));
slotsOf_35 = Fn((V _arrowThis1349, int _argc1342, V rk_1348, V _a1345, V _a1346, V _a1347, V[] _rest1343) => {
IC[] _ic1350 = _ic;
return (Truthy(GetC(GetK(ROOMS_31, rk_1348), "out", ref _ic1350[189])) ? SLOTS_OUT_30 : SLOTS_IN_29);
}, 1, "", true);
specOf_36 = Fn((V _arrowThis1359, int _argc1351, V slot_1357, V id_1358, V _a1355, V _a1356, V[] _rest1352) => {
return (GetK(SPEC_27, id_1358) is var _t1360 && Truthy(_t1360) ? _t1360 : GetK(SPEC_27, GetK(DEF_28, slot_1357)));
}, 2, "", true);
qb_46 = Fn((V _arrowThis1367, int _argc1361, V t_568, V a_569, V b_570, V c_571, V[] _rest1362) => {
return ((V)((((((1D - ToNum(t_568)) * (1D - ToNum(t_568))) * ToNum(a_569)) + (((2D * (1D - ToNum(t_568))) * ToNum(t_568)) * ToNum(b_570))) + ((ToNum(t_568) * ToNum(t_568)) * ToNum(c_571)))));
}, 4, "", true);
ARROW_48 = Lit(ref _sh[133], _ln[133], ((V)("\u2191 ")), ((V)("\u2193 ")));
SIGN_49 = Lit(ref _sh[134], _ln[134], Arr(((V)("#c9b896")), ((V)("#7d6248")), ((V)("#4a3a28"))), Arr(((V)("#c09a6c")), ((V)("#6b4a2a")), ((V)("#3d2814"))), Arr(((V)("#fff6e2")), ((V)("#5f8a4a")), ((V)("#3f5a30"))), Arr(((V)("#e4eaee")), ((V)("#3d6a6a")), ((V)("#245050"))), Arr(((V)("#2c2d31")), ((V)("#16171a")), ((V)("#f1eee8"))), Arr(((V)("#c98d52")), ((V)("#7a4a24")), ((V)("#fffaf1"))), Arr(((V)("#f3ead6")), ((V)("#b8862a")), ((V)("#7a1e2c"))));
SHAPE_50 = Lit(ref _sh[135], _ln[135], ((V)("rect")), ((V)("rect")), ((V)("rect")), ((V)("round")), ((V)("arch")), ((V)("arch")), ((V)("arch")));
ell2_52 = Fn((V _arrowThis1380, int _argc1368, V cu_1374, V cv_1375, V ru_1376, V rv_1377, V[] _rest1369) => {
V n_1379 = default;
{ V _t1378 = (_argc1368 > 4 ? _rest1369[0] : V.Undef); if (_t1378.IsUndef) _t1378 = ((V)(16D));
n_1379 = _t1378; }
return Array_from(Lit(ref _sh[136], _ln[136], n_1379), FnTup((V _arrowThis1389, int _argc1381, V __1387, V i_1388, V _a1385, V _a1386, V[] _rest1382) => {
return new Tup(Add(cu_1374, ((V)((ToNum(ru_1376) * FdLibm.Cos((((ToNum(i_1388) / ToNum(n_1379)) * System.Math.PI) * 2D)))))), Add(cv_1375, ((V)((ToNum(rv_1377) * FdLibm.Sin((((ToNum(i_1388) / ToNum(n_1379)) * System.Math.PI) * 2D)))))));
}, 2, "", true));
}, 5, "", true);
box2_53 = Fn((V _arrowThis1400, int _argc1390, V ua_1396, V ub_1397, V va_1398, V vb_1399, V[] _rest1391) => {
return Arr(Arr(ua_1396, va_1398), Arr(ub_1397, va_1398), Arr(ub_1397, vb_1399), Arr(ua_1396, vb_1399));
}, 4, "", true);
SC_55 = 426D;
ST_56 = Lit(ref _sh[137], _ln[137], ((V)(40D)), ((V)(22D)));
PW_57 = FnTup((V _arrowThis1410, int _argc1401, V px_1407, V z_1408, V h_1409, V _a1406, V[] _rest1402) => {
double s_1411 = 0;
s_1411 = H473(ToNum(Add(((V)(100D)), z_1408)));
return new Tup(((V)((SC_55 + ((ToNum(px_1407) - SC_55) * s_1411)))), ((V)((ToNum(Add(((V)(100D)), z_1408)) - (ToNum(h_1409) * s_1411)))));
return default;
}, 3, "", true);
wp_58 = Fn((V _arrowThis1420, int _argc1412, V pts_1418, V open_1419, V _a1416, V _a1417, V[] _rest1413) => {
MC[] _mc1430 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_1418, "map", ref _mc1430[192], Fn((V _arrowThis1428, int _argc1421, V q_1427, V _a1424, V _a1425, V _a1426, V[] _rest1422) => {
Tup p_1429 = default;
p_1429 = CallT(PW_57, V.Undef, GetI(q_1427, 0), GetI(q_1427, 1), GetI(q_1427, 2));
return ((V)(JsStrBuf.Begin().V(Call(f1_12, V.Undef, p_1429.Get(0))).S(" ").V(Call(f1_12, V.Undef, p_1429.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc1430[193], ((V)("L")))).S((Truthy(open_1419) ? "" : "Z")).End()));
}, 2, "", true);
WT_59 = ((V)("#c98d58"));
WF_60 = ((V)("#a86b36"));
WS_61 = ((V)("#8e5a2c"));
WE_62 = ((V)("#6b4426"));
RL_63 = ((V)("#e2ad74"));
RD_64 = ((V)("#7d5232"));
NOSE_65 = ((V)("#e7b47e"));
rowsK_70 = Fn((V _arrowThis1439, int _argc1431, V A_1437, V k_1438, V _a1435, V _a1436, V[] _rest1432) => {
MC[] _mc1445 = _mc;
V o_1440 = default;
if (SEqN(k_1438, 1D)) {
return A_1437;
}
o_1440 = Arr();
{
V p_1441 = default;
p_1441 = ((V)(0D));
while (true) {
if (!(LtN(p_1441, ((ToNum(GetLen(A_1437)) - 1D) - 0.000001)))) break;
double i_1443 = 0;
double f_1444 = 0;
i_1443 = System.Math.Floor(ToNum(p_1441));
f_1444 = (ToNum(p_1441) - i_1443);
PushC(o_1440, ref _mc1445[194], ((V)(Round(ToNum(Add(GetIdx(A_1437, i_1443), ((V)(((ToNum(GetIdx(A_1437, (i_1443 + 1D))) - ToNum(GetIdx(A_1437, i_1443))) * f_1444)))))))));
p_1441 = Add(p_1441, k_1438);
}
}
PushC(o_1440, ref _mc1445[195], GetIdx(A_1437, (ToNum(GetLen(A_1437)) - 1D)));
return o_1440;
return default;
}, 2, "", true);
SH_72 = NewObj(0).V;
MOTIF_74 = Lit(ref _sh[138], _ln[138], Fn((V _arrowThis1453, int _argc1446, V c_1452, V _a1449, V _a1450, V _a1451, V[] _rest1447) => {
MC[] _mc1462 = _mc;
return InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _mc1462[196], Fn((V _arrowThis1461, int _argc1454, V i_1460, V _a1457, V _a1458, V _a1459, V[] _rest1455) => {
return Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)((6D + (ToNum(i_1460) * 18D)))), ((V)(0D)), ((V)(9D)), ((V)(52D)), ((V)(0D))), c_1452, ((V)(0D)), ((V)(0D)), ((V)(0.55)));
}, 1, "", true));
}, 1, "stripe", true), FnTup((V _arrowThis1470, int _argc1463, V c_1469, V _a1466, V _a1467, V _a1468, V[] _rest1464) => {
return new Tup(Call(pd_20, V.Undef, Call(ell_14, V.Undef, ((V)(22D)), ((V)(18D)), ((V)(10D)), ((V)(7D))), ((V)("#8a6a48")), ((V)(0D)), ((V)(0D)), ((V)(0.15))), Call(pd_20, V.Undef, ((V)("M50 0L54 10L50 18L58 30")), ((V)("none")), c_1469, ((V)(1.4))), Call(pd_20, V.Undef, ((V)("M62 4Q70 8 66 20L74 22L72 2Z")), ((V)("#f1e8d6")), c_1469, ((V)(1D))));
}, 1, "peel", true), FnTup((V _arrowThis1478, int _argc1471, V c_1477, V _a1474, V _a1475, V _a1476, V[] _rest1472) => {
return new Tup(Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(10D)), ((V)(8D)), ((V)(22D)), ((V)(16D)), ((V)(2D))), c_1477, ((V)(0D)), ((V)(0D)), ((V)(0.7))), Call(pd_20, V.Undef, Call(rr_21, V.Undef, ((V)(44D)), ((V)(26D)), ((V)(26D)), ((V)(18D)), ((V)(2D))), c_1477, ((V)(0D)), ((V)(0D)), ((V)(0.7))));
}, 1, "plaster", true), Fn((V _arrowThis1486, int _argc1479, V c_1485, V _a1482, V _a1483, V _a1484, V[] _rest1480) => {
MC[] _mc1508 = _mc;
return InvokeC(Arr(Arr(((V)(16D)), ((V)(14D))), Arr(((V)(50D)), ((V)(10D))), Arr(((V)(30D)), ((V)(36D))), Arr(((V)(66D)), ((V)(34D)))), "flatMap", ref _mc1508[199], Fn((V _arrowThis1498, int _argc1487, V _a1489, V _a1490, V _a1491, V _a1492, V[] _rest1488) => {
MC[] _mc1507 = _mc;
V x_1495 = default;
V y_1497 = default;
{ V _t1493 = ListOf(_a1489);
{ V _t1494 = GetIdx(_t1493, 0D);
x_1495 = _t1494; }
{ V _t1496 = GetIdx(_t1493, 1D);
y_1497 = _t1496; }
}
return InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D))), "map", ref _mc1507[197], Fn((V _arrowThis1506, int _argc1499, V i_1505, V _a1502, V _a1503, V _a1504, V[] _rest1500) => {
return Call(pd_20, V.Undef, Call(circ_13, V.Undef, Add(x_1495, ((V)((4D * FdLibm.Cos((ToNum(i_1505) * 1.26)))))), Add(y_1497, ((V)((4D * FdLibm.Sin((ToNum(i_1505) * 1.26)))))), ((V)(2.6))), ((V)("#ffffff")));
}, 1, "", true)), "concat", ref _mc1507[198], Arr(Call(pd_20, V.Undef, Call(circ_13, V.Undef, x_1495, y_1497, ((V)(2D))), c_1485)));
}, 1, "", true));
}, 1, "daisy", true), FnTup((V _arrowThis1516, int _argc1509, V c_1515, V _a1512, V _a1513, V _a1514, V[] _rest1510) => {
return new Tup(Call(pd_20, V.Undef, ((V)("M0 13H80M0 26H80M0 39H80M13 0V52M26 0V52M39 0V52M52 0V52M65 0V52")), ((V)("none")), c_1515, ((V)(1.4))));
}, 1, "tile", true), Fn((V _arrowThis1524, int _argc1517, V c_1523, V _a1520, V _a1521, V _a1522, V[] _rest1518) => {
MC[] _mc1537 = _mc;
return InvokeC(Arr(Arr(((V)(18D)), ((V)(14D))), Arr(((V)(56D)), ((V)(24D))), Arr(((V)(30D)), ((V)(40D)))), "map", ref _mc1537[200], Fn((V _arrowThis1536, int _argc1525, V _a1527, V _a1528, V _a1529, V _a1530, V[] _rest1526) => {
V x_1533 = default;
V y_1535 = default;
{ V _t1531 = ListOf(_a1527);
{ V _t1532 = GetIdx(_t1531, 0D);
x_1533 = _t1532; }
{ V _t1534 = GetIdx(_t1531, 1D);
y_1535 = _t1534; }
}
return Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_1533).S(" ").N((ToNum(y_1535) - 7D)).S("L").V(Add(x_1533, ((V)(1.6)))).S(" ").N((ToNum(y_1535) - 1.6)).S("L").V(Add(x_1533, ((V)(7D)))).S(" ").V(y_1535).S("L").V(Add(x_1533, ((V)(1.6)))).S(" ").V(Add(y_1535, ((V)(1.6)))).S("L").V(x_1533).S(" ").V(Add(y_1535, ((V)(7D)))).S("L").N((ToNum(x_1533) - 1.6)).S(" ").V(Add(y_1535, ((V)(1.6)))).S("L").N((ToNum(x_1533) - 7D)).S(" ").V(y_1535).S("L").N((ToNum(x_1533) - 1.6)).S(" ").N((ToNum(y_1535) - 1.6)).S("Z").End())), c_1523);
}, 1, "", true));
}, 1, "burst", true), FnTup((V _arrowThis1545, int _argc1538, V c_1544, V _a1541, V _a1542, V _a1543, V[] _rest1539) => {
return new Tup(Call(pd_20, V.Undef, ((V)("M0 6H80M0 14H80M0 22H80M0 30H80M0 38H80M0 46H80")), ((V)("none")), c_1544, ((V)(0.8))));
}, 1, "linen", true), Fn((V _arrowThis1553, int _argc1546, V c_1552, V _a1549, V _a1550, V _a1551, V[] _rest1547) => {
MC[] _mc1562 = _mc;
return InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D)), ((V)(5D))), "map", ref _mc1562[201], Fn((V _arrowThis1561, int _argc1554, V i_1560, V _a1557, V _a1558, V _a1559, V[] _rest1555) => {
return Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(((ToNum(i_1560) * 18D) - 20D)).S(" 52L").N(((ToNum(i_1560) * 18D) + 2D)).S(" 0H").N(((ToNum(i_1560) * 18D) + 11D)).S("L").N(((ToNum(i_1560) * 18D) - 11D)).S(" 52Z").End())), c_1552, ((V)(0D)), ((V)(0D)), ((V)(0.8)));
}, 1, "", true));
}, 1, "candy", true), Fn((V _arrowThis1570, int _argc1563, V c_1569, V _a1566, V _a1567, V _a1568, V[] _rest1564) => {
MC[] _mc1583 = _mc;
return InvokeC(Arr(Arr(((V)(20D)), ((V)(14D))), Arr(((V)(60D)), ((V)(14D))), Arr(((V)(40D)), ((V)(36D)))), "map", ref _mc1583[202], Fn((V _arrowThis1582, int _argc1571, V _a1573, V _a1574, V _a1575, V _a1576, V[] _rest1572) => {
V x_1579 = default;
V y_1581 = default;
{ V _t1577 = ListOf(_a1573);
{ V _t1578 = GetIdx(_t1577, 0D);
x_1579 = _t1578; }
{ V _t1580 = GetIdx(_t1577, 1D);
y_1581 = _t1580; }
}
return Call(pd_20, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_1579).S(" ").N((ToNum(y_1581) - 10D)).S("Q").V(Add(x_1579, ((V)(8D)))).S(" ").V(y_1581).S(" ").V(x_1579).S(" ").V(Add(y_1581, ((V)(10D)))).S("Q").N((ToNum(x_1579) - 8D)).S(" ").V(y_1581).S(" ").V(x_1579).S(" ").N((ToNum(y_1581) - 10D)).S("Z").End())), c_1569);
}, 1, "", true));
}, 1, "damask", true));
Object_assign(X_8, Lit(ref _sh[139], _ln[139], ROOMS_31, RKEYS_32, NAME_33, SPEC_27, DEF_28, SLOTS_IN_29, SLOTS_OUT_30, slotsOf_35, shell_73, swatch_75, palette_37));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
