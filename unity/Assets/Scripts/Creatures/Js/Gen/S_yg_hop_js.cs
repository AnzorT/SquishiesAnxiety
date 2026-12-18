// yg-hop.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_hop_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(173);
_mc = NewMC(96);
_sh = new Shape[49];
_ln = new string[][] {
new string[] { "c", "t", "k" },
new string[] { "c", "t", "k" },
new string[] { "c", "t", "k" },
new string[] { "hop", "split", "leap" },
new string[] { "lift", "armL", "armR", "smile", "hap" },
new string[] { "row", "act", "due", "done" },
new string[] { "cx", "cy", "rx", "ry", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill" },
new string[] { "from", "to", "row", "fromRow", "act", "t0", "dur", "bad" },
new string[] { "hz", "bits" },
new string[] { "d" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linejoin", "opacity" },
new string[] { "d", "fill", "opacity" },
new string[] { "d" },
new string[] { "x", "z" },
new string[] { "fill", "opacity" },
new string[] { "x", "z" },
new string[] { "x", "y", "transform", "text-anchor", "font-family", "font-weight", "font-size", "fill", "opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "x", "y", "width", "height", "rx", "fill", "transform" },
new string[] { "yaw" },
new string[] { "yaw" },
new string[] { "c", "sd", "x", "z", "x0", "dur", "on", "t0", "yaw", "re", "sh" },
new string[] { "kind", "t" },
new string[] { "style" },
new string[] { "aria-label", "style" },
new string[] { "style" },
new string[] { "z", "row" },
new string[] { "pf", "gd", "late" },
new string[] { "z", "row" },
new string[] { "lap", "hearts", "mi", "phase", "due", "act", "fy" },
new string[] { "sub", "delay", "title" },
new string[] { "armL", "armR", "sit", "footL", "footR", "sq" },
new string[] { "tilt", "armL", "armR", "teary", "open" },
new string[] { "sq", "lift", "armL", "armR", "htilt" },
new string[] { "lift", "armL", "armR", "smile", "hap" },
new string[] { "d", "fill", "fill-opacity", "stroke", "stroke-width", "opacity" },
new string[] { "transform", "opacity" },
new string[] { "r", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "d", "fill" },
new string[] { "r", "fill", "stroke", "stroke-width" },
new string[] { "y", "text-anchor", "font-family", "font-weight", "font-size", "fill" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc571 = _mc;
IC[] _ic27 = _ic;
V YG_16 = default;
V S_17 = default;
V D_18 = default;
V cl_19 = default;
V lerp_20 = default;
V r2_21 = default;
V SFX_22 = default;
V ICON_23 = default;
V ROWS_24 = default;
V COL_25 = default;
V ACT_26 = default;
YG_16 = GetC(GV("window", ref _ic27[0]), "YardGames", ref _ic27[1]);
if (((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic27[2])))) || !(Truthy(GetC(YG_16, "cam", ref _ic27[3]))))) {
return Call(GV("setTimeout", ref _ic27[4]), V.Undef, go_8, ((V)(30D)));
}
{ V _t28 = YG_16;
if (_t28.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t28));
{ V _t29 = Get(_t28, "S");
S_17 = _t29; }
{ V _t30 = Get(_t28, "D");
D_18 = _t30; }
{ V _t31 = Get(_t28, "cl");
cl_19 = _t31; }
{ V _t32 = Get(_t28, "lerp");
lerp_20 = _t32; }
{ V _t33 = Get(_t28, "r2");
r2_21 = _t33; }
{ V _t34 = Get(_t28, "SFX");
SFX_22 = _t34; } }
ICON_23 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#9fdc6e\"/><path d=\"M30 84L44 6H76L90 84Z\" fill=\"#d9d4cc\"/>", "<g stroke=\"#fff\" stroke-width=\"1.6\"><path d=\"M50 74H70V84H50Z\" fill=\"#ffd1e8\"/><path d=\"M51 62H69V74H51Z\" fill=\"#fff3a8\"/><path d=\"M52 51H68V62H52Z\" fill=\"#c8f0b6\"/><path d=\"M45 41H60V51H45ZM60 41H75V51H60Z\" fill=\"#cfe6ff\"/><path d=\"M53 32H67V41H53Z\" fill=\"#ffd9b8\"/><path d=\"M47 23H60V32H47ZM60 23H73V32H60Z\" fill=\"#e4d4ff\"/><path d=\"M54 15H66V23H54Z\" fill=\"#ffd1e8\"/><path d=\"M53 15Q60 4 67 15Z\" fill=\"#fff3a8\"/></g>", "<ellipse cx=\"60\" cy=\"57\" rx=\"4\" ry=\"2\" fill=\"#8a8f99\"/></svg>")));
ROWS_24 = Arr(Arr(((V)(1D))), Arr(((V)(2D))), Arr(((V)(3D))), Arr(((V)(4D)), ((V)(5D))), Arr(((V)(6D))), Arr(((V)(7D)), ((V)(8D))), Arr(((V)(9D))), Arr(((V)("HOME"))));
COL_25 = Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#c8f0b6")), ((V)("#cfe6ff")), ((V)("#ffd9b8")), ((V)("#e4d4ff")), ((V)("#ffd1e8")), ((V)("#fff3a8")));
ACT_26 = Lit(ref _sh[3], _ln[3], Lit(ref _sh[0], _ln[0], ((V)("#ff5cae")), ((V)("Hop")), Arr(((V)("ArrowLeft")), ((V)("a")), ((V)("A")))), Lit(ref _sh[1], _ln[1], ((V)("#3d9bff")), ((V)("Split")), Arr(((V)("ArrowDown")), ((V)("s")), ((V)("S")))), Lit(ref _sh[2], _ln[2], ((V)("#ffb020")), ((V)("Leap")), Arr(((V)("ArrowUp")), ((V)("w")), ((V)("W")), ((V)(" ")))));
InvokeC(YG_16, "add", ref _mc571[95], NewObj(11).Put("id", ((V)("hop"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Hopscotch"))).Put("item", ((V)("Hopscotch Court"))).Put("color", ((V)("#ff7fc0"))).Put("icon", ICON_23).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Pink = Hop \u00b7 Blue = Split \u00b7 Yellow = Leap over the stone"))).Put("how", Arr(((V)("Press the move as the ring closes on the next square.")), ((V)("Pink Hop for one square, blue Split for the double squares, yellow Leap over the stone.")), ((V)("Keys: \u2190 hop \u00b7 \u2193 split \u00b7 \u2191 leap. 3 hearts: how many laps can you go? The beat speeds up each lap.")))).Put("make", Fn((V _self35, int _argc36, V ctx_42, V _a39, V _a40, V _a41, V[] _rest37) => {
MC[] _mc229 = _mc;
IC[] _ic264 = _ic;
V bg_43 = default;
V fg_44 = default;
V W_45 = default;
V H_46 = default;
V P_47 = default;
double Z0_48 = 0;
double RL_49 = 0;
double SW_50 = 0;
V rowZ_51 = default;
V quad_52 = default;
V court_53 = default;
V chalk_54 = default;
V cells_55 = default;
V stoneG_56 = default;
V ringG_57 = default;
V shG_58 = default;
V tipG_59 = default;
double CS_60 = 0;
double JX_61 = 0;
double JY_62 = 0;
V me_63 = default;
V meSh_64 = default;
V ONE_65 = default;
V FAN_66 = default;
V fans_67 = default;
V react_68 = default;
V fansStep_69 = default;
V fanIn_70 = default;
V bar_71 = default;
V btn_72 = default;
double leg_73 = 0;
V lastHop_74 = default;
double lap_75 = 0;
double beat_76 = 0;
double hearts_77 = 0;
V moves_78 = default;
double mi_79 = 0;
V t0_80 = default;
V tNow_81 = default;
V cur_82 = default;
V hopA_83 = default;
JsStrBuf phase_84 = null;
V ph0_85 = default;
V stone_86 = default;
double combo_87 = 0;
double stumbles_88 = 0;
double perfect_89 = 0;
V STONES_90 = default;
V WIN_91 = default;
V plan_92 = default;
V drawStone_93 = default;
V judge_94 = default;
V press_95 = default;
V api_96 = default;
if (_self35.IsNullish) _self35 = GlobalV;
fansStep_69 = Fn((V _self97, int _argc98, V dt_104, V t_105, V pz_106, V _a103, V[] _rest99) => {
MC[] _mc131 = _mc;
if (_self97.IsNullish) _self97 = GlobalV;
InvokeC(fans_67, "forEach", ref _mc131[12], Fn((V _arrowThis114, int _argc107, V f_113, V _a110, V _a111, V _a112, V[] _rest108) => {
MC[] _mc121 = _mc;
IC[] _ic120 = _ic;
V u_115 = default;
V x_116 = default;
Tup g_117 = default;
double lift_118 = 0;
V E_119 = default;
if (!(Truthy(GetC(f_113, "on", ref _ic120[5])))) {
return default;
}
u_115 = Call(cl_19, V.Undef, ((V)(((ToNum(t_105) - ToNum(GetC(f_113, "t0", ref _ic120[6]))) / ToNum(GetC(f_113, "dur", ref _ic120[7]))))), ((V)(0D)), ((V)(1D)));
x_116 = Call(lerp_20, V.Undef, GetC(f_113, "x0", ref _ic120[8]), GetC(f_113, "x", ref _ic120[9]), ((V)((1D - ((1D - ToNum(u_115)) * (1D - ToNum(u_115)))))));
g_117 = CallT(P_47, V.Undef, x_116, ((V)(0D)), GetC(f_113, "z", ref _ic120[10]));
lift_118 = 0D;
E_119 = NewObj(0).V;
if (LtN(u_115, 1D)) {
InvokeC(GetC(f_113, "c", ref _ic120[11]), "walk", ref _mc121[0], dt_104, ((V)(1D)), ((V)(0D)));
SetC(f_113, "yaw", ((V)((LtN(GetC(f_113, "sd", ref _ic120[12]), 0D) ? 62D : (-62D)))), ref _ic120[13]);
} else {
double a0_122 = 0;
double aa_123 = 0;
double want_124 = 0;
V re_125 = default;
double a_126 = 0;
a0_122 = ((FdLibm.Atan2((0D - ToNum(x_116)), (ToNum(GetC(f_113, "z", ref _ic120[14])) - ToNum(pz_106))) * 180D) / System.Math.PI);
aa_123 = System.Math.Abs(a0_122);
want_124 = (Truthy((GetC(f_113, "re", ref _ic120[15]) is var _t127 && !Truthy(_t127) ? _t127 : (SEqS(GetC(GetC(f_113, "re", ref _ic120[16]), "kind", ref _ic120[17]), "sob") ? V.True : V.False))) ? (Sign(a0_122) * 25D) : (Sign(a0_122) * ((aa_123 < 90D) ? (aa_123 * 0.72) : (180D - ((180D - aa_123) * 0.72)))));
OpSetC(f_113, "yaw", 0, ((V)(((((((want_124 - ToNum(GetC(f_113, "yaw", ref _ic120[18]))) % 360D) + 540D) % 360D) - 180D) * (1D - Pow(0.02, ToNum(dt_104)))))), ref _ic120[19]);
re_125 = GetC(f_113, "re", ref _ic120[20]);
a_126 = (Truthy(re_125) ? (ToNum(t_105) - ToNum(GetC(re_125, "t", ref _ic120[21]))) : (-1D));
if (Truthy((re_125 is var _t128 && !Truthy(_t128) ? _t128 : ((a_126 >= 0D) ? V.True : V.False)))) {
if ((SEqS(GetC(re_125, "kind", ref _ic120[22]), "cheer") || SEqS(GetC(re_125, "kind", ref _ic120[23]), "lap"))) {
double L_129 = 0;
double q_130 = 0;
L_129 = (SEqS(GetC(re_125, "kind", ref _ic120[24]), "lap") ? 1300D : 600D);
q_130 = (a_126 / L_129);
if ((q_130 < 1D)) {
E_119 = Lit(ref _sh[4], _ln[4], ((V)(((SEqS(GetC(re_125, "kind", ref _ic120[25]), "lap") ? 14D : 8D) * System.Math.Abs(FdLibm.Sin(((q_130 * System.Math.PI) * (SEqS(GetC(re_125, "kind", ref _ic120[26]), "lap") ? 3D : 1D))))))), ((V)(120D)), ((V)(120D)), ((V)(1D)), ((V)(1D)));
} else {
SetC(f_113, "re", V.Null, ref _ic120[27]);
}
} else {
if (SEqS(GetC(re_125, "kind", ref _ic120[28]), "gulp")) {
if (!(Truthy(GetC(re_125, "p", ref _ic120[29])))) {
SetC(re_125, "p", ((V)(1D)), ref _ic120[30]);
InvokeC(GetC(f_113, "c", ref _ic120[31]), "play", ref _mc121[1], ((V)("surprised")));
}
if ((a_126 > 1400D)) {
InvokeC(GetC(f_113, "c", ref _ic120[32]), "play", ref _mc121[2], ((V)("idle")));
SetC(f_113, "re", V.Null, ref _ic120[33]);
}
} else {
if (SEqS(GetC(re_125, "kind", ref _ic120[34]), "sob")) {
if (!(Truthy(GetC(re_125, "p", ref _ic120[35])))) {
SetC(re_125, "p", ((V)(1D)), ref _ic120[36]);
InvokeC(GetC(f_113, "c", ref _ic120[37]), "play", ref _mc121[3], ((V)("sob")));
}
}
}
}
}
}
InvokeC(GetC(f_113, "c", ref _ic120[39]), "yaw", ref _mc121[4], ((V)((((ToNum(GetC(f_113, "yaw", ref _ic120[38])) % 360D) + 360D) % 360D))));
InvokeC(GetC(f_113, "c", ref _ic120[40]), "pose", ref _mc121[5], E_119);
InvokeC(GetC(f_113, "c", ref _ic120[41]), "set", ref _mc121[6], g_117.Get(0), g_117.Get(1), ((V)((1.05 * ToNum(g_117.Get(2))))));
InvokeC(GetC(f_113, "c", ref _ic120[43]), "depth", ref _mc121[7], ((V)(Round((40D - (ToNum(GetC(f_113, "z", ref _ic120[42])) * 6D))))));
InvokeC(GetC(f_113, "sh", ref _ic120[44]), "setAttribute", ref _mc121[8], ((V)("cx")), Call(r2_21, V.Undef, g_117.Get(0)));
InvokeC(GetC(f_113, "sh", ref _ic120[45]), "setAttribute", ref _mc121[9], ((V)("cy")), Call(r2_21, V.Undef, g_117.Get(1)));
InvokeC(GetC(f_113, "sh", ref _ic120[46]), "setAttribute", ref _mc121[10], ((V)("rx")), Call(r2_21, V.Undef, ((V)((0.3 * ToNum(g_117.Get(2)))))));
InvokeC(GetC(f_113, "sh", ref _ic120[47]), "setAttribute", ref _mc121[11], ((V)("ry")), Call(r2_21, V.Undef, ((V)((0.08 * ToNum(g_117.Get(2)))))));
return default;
}, 1, "", true));
return default;
}, 3, "fansStep", false);
fanIn_70 = Fn((V _self132, int _argc133, V t_139, V _a136, V _a137, V _a138, V[] _rest134) => {
MC[] _mc150 = _mc;
IC[] _ic160 = _ic;
V f_140 = default;
if (_self132.IsNullish) _self132 = GlobalV;
if (GtN(GetLen(InvokeC(fans_67, "filter", ref _mc150[13], Fn((V _arrowThis148, int _argc141, V q_147, V _a144, V _a145, V _a146, V[] _rest142) => {
IC[] _ic149 = _ic;
return GetC(q_147, "on", ref _ic149[48]);
}, 1, "", true))), lap_75)) {
return default;
}
f_140 = InvokeC(fans_67, "find", ref _mc150[14], Fn((V _arrowThis158, int _argc151, V q_157, V _a154, V _a155, V _a156, V[] _rest152) => {
IC[] _ic159 = _ic;
return (!(Truthy(GetC(q_157, "on", ref _ic159[49]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(f_140))) {
return default;
}
SetC(f_140, "on", ((V)(1D)), ref _ic160[50]);
SetC(f_140, "t0", t_139, ref _ic160[51]);
SetC(f_140, "dur", ((V)(Max(1100D, (System.Math.Abs((ToNum(GetC(f_140, "x0", ref _ic160[52])) - ToNum(GetC(f_140, "x", ref _ic160[53])))) * 520D)))), ref _ic160[54]);
SetC(f_140, "re", V.Null, ref _ic160[55]);
InvokeC(GetC(f_140, "c", ref _ic160[56]), "hide", ref _mc150[15], (false ? V.True : V.False));
InvokeC(GetC(f_140, "c", ref _ic160[57]), "play", ref _mc150[16], ((V)("idle")));
return default;
}, 1, "fanIn", false);
plan_92 = Fn((V _self161, int _argc162, V _a164, V _a165, V _a166, V _a167, V[] _rest163) => {
MC[] _mc170 = _mc;
IC[] _ic169 = _ic;
double r_168 = 0;
if (_self161.IsNullish) _self161 = GlobalV;
Call(fanIn_70, V.Undef, tNow_81);
stone_86 = (Lt(((V)(lap_75)), GetLen(STONES_90)) ? GetIdx(STONES_90, lap_75) : GetIdx(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(4D))), System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic169[58]), "random", ref _mc170[17])) * 4D))));
moves_78 = Arr();
r_168 = (-1D);
while ((r_168 < 7D)) {
double nx_171 = 0;
V a_172 = default;
nx_171 = (r_168 + 1D);
a_172 = V.Undef;
if (SEqN(stone_86, nx_171)) {
nx_171++;
a_172 = ((V)("leap"));
} else {
a_172 = ((V)((SEqN(GetLen(GetIdx(ROWS_24, nx_171)), 2D) ? "split" : "hop")));
}
PushC(moves_78, ref _mc170[18], Lit(ref _sh[5], _ln[5], ((V)(nx_171)), a_172, ((V)(0D)), ((V)(0D))));
r_168 = nx_171;
}
beat_76 = Max(420D, (950D * Pow(0.87, lap_75)));
t0_80 = Add(tNow_81, ((V)((beat_76 * 2D))));
InvokeC(moves_78, "forEach", ref _mc170[19], Fn((V _arrowThis181, int _argc173, V m_179, V i_180, V _a177, V _a178, V[] _rest174) => {
IC[] _ic182 = _ic;
return SetC(m_179, "due", Add(t0_80, ((V)((beat_76 * ToNum(i_180))))), ref _ic182[59]);
}, 2, "", true));
mi_79 = 0D;
Call(drawStone_93, V.Undef);
InvokeC(ctx_42, "hearts", ref _mc170[20], ((V)(hearts_77)));
InvokeC(ctx_42, "timer", ref _mc170[21], ((V)(ToStrS(((V)(lap_75))))), ((V)("hop")));
return default;
}, 0, "plan", false);
drawStone_93 = Fn((V _self183, int _argc184, V _a186, V _a187, V _a188, V _a189, V[] _rest185) => {
IC[] _ic193 = _ic;
V c_190 = default;
Tup s_191 = default;
double k_192 = 0;
if (_self183.IsNullish) _self183 = GlobalV;
SetC(stoneG_56, "innerHTML", ((V)("")), ref _ic193[60]);
c_190 = GetI(GetK(cells_55, stone_86), 0);
s_191 = CallT(P_47, V.Undef, GetC(c_190, "x", ref _ic193[61]), ((V)(0D)), GetC(c_190, "z", ref _ic193[62]));
k_192 = (ToNum(s_191.Get(2)) / 245.7);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[6], _ln[6], Call(r2_21, V.Undef, s_191.Get(0)), Call(r2_21, V.Undef, Add(s_191.Get(1), ((V)((2D * k_192))))), Call(r2_21, V.Undef, ((V)((11D * k_192)))), Call(r2_21, V.Undef, ((V)((4.2 * k_192)))), ((V)("#6f7480"))), stoneG_56);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[7], _ln[7], Call(r2_21, V.Undef, s_191.Get(0)), Call(r2_21, V.Undef, s_191.Get(1)), Call(r2_21, V.Undef, ((V)((10D * k_192)))), Call(r2_21, V.Undef, ((V)((4.6 * k_192)))), ((V)("#9aa0ab"))), stoneG_56);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[8], _ln[8], Call(r2_21, V.Undef, ((V)((ToNum(s_191.Get(0)) - (3D * k_192))))), Call(r2_21, V.Undef, ((V)((ToNum(s_191.Get(1)) - (1.4 * k_192))))), Call(r2_21, V.Undef, ((V)((4D * k_192)))), Call(r2_21, V.Undef, ((V)((1.6 * k_192)))), ((V)("#c9ced6"))), stoneG_56);
return default;
}, 0, "drawStone", false);
judge_94 = Fn((V _self194, int _argc195, V m_201, V act_202, V dt_203, V _a200, V[] _rest196) => {
MC[] _mc210 = _mc;
IC[] _ic209 = _ic;
V ok_204 = default;
double a_205 = 0;
V txt_206 = default;
V col_207 = default;
double pts_208 = 0;
if (_self194.IsNullish) _self194 = GlobalV;
SetC(m_201, "done", ((V)(1D)), ref _ic209[63]);
mi_79++;
ok_204 = (SEq(act_202, GetC(m_201, "act", ref _ic209[64])) ? V.True : V.False);
a_205 = System.Math.Abs(ToNum(dt_203));
txt_206 = V.Undef;
col_207 = V.Undef;
pts_208 = 0D;
if (!(Truthy(ok_204))) {
txt_206 = ((V)((Truthy(act_202) ? "Oops!" : "Miss!")));
col_207 = ((V)("#ff7a8a"));
if (!Rt.Truthy(Rt.Get(Rt.GlobalV, "__ygGod"))) hearts_77--;   // (window.__ygGod: Developer mode's god mode)
combo_87 = 0D;
stumbles_88 = 1D;
InvokeC(SFX_22, "miss", ref _mc210[22]);
} else {
if (Lt(((V)(a_205)), GetC(Call(WIN_91, V.Undef), "pf", ref _ic209[65]))) {
txt_206 = ((V)("Perfect!"));
col_207 = ((V)("#ffe36e"));
pts_208 = 30D;
perfect_89++;
} else {
if (Lt(((V)(a_205)), GetC(Call(WIN_91, V.Undef), "gd", ref _ic209[66]))) {
txt_206 = ((V)("Good"));
col_207 = ((V)("#8fe0ff"));
pts_208 = 15D;
} else {
txt_206 = ((V)("OK"));
col_207 = ((V)("#ffffff"));
pts_208 = 5D;
}
}
}
if (Truthy(ok_204)) {
combo_87++;
pts_208 = (pts_208 + Min(20D, (System.Math.Floor((combo_87 / 4D)) * 5D)));
InvokeC(SFX_22, "pop", ref _mc210[23]);
}
Call(react_68, V.Undef, ((V)((Truthy(ok_204) ? "cheer" : "gulp"))), tNow_81);
if (NumTruthy(pts_208)) {
InvokeC(ctx_42, "add", ref _mc210[24], ((V)(pts_208)));
}
InvokeC(ctx_42, "toast", ref _mc210[25], ((V)(JsStrBuf.Begin().V(txt_206).S((Truthy((ok_204 is var _t211 && !Truthy(_t211) ? _t211 : ((combo_87 >= 8D) ? V.True : V.False))) ? JsStrBuf.Begin().S(" x").N(combo_87).End() : "")).End())), ((V)(JX_61)), ((V)(JY_62)), col_207);
InvokeC(ctx_42, "hearts", ref _mc210[26], ((V)(Max(0D, hearts_77))));
hopA_83 = Lit(ref _sh[9], _ln[9], GetC(cur_82, "z", ref _ic209[67]), GetC(GetI(GetK(cells_55, GetC(m_201, "row", ref _ic209[68])), 0), "z", ref _ic209[69]), GetC(m_201, "row", ref _ic209[70]), GetC(cur_82, "row", ref _ic209[71]), GetC(m_201, "act", ref _ic209[72]), tNow_81, ((V)((Min(420D, (beat_76 * 0.7)) * (SEqS(GetC(m_201, "act", ref _ic209[73]), "leap") ? 1.2 : 1D)))), (!(Truthy(ok_204)) ? V.True : V.False));
SetC(cur_82, "row", GetC(m_201, "row", ref _ic209[74]), ref _ic209[75]);
if ((hearts_77 <= 0D)) {
phase_84.Set("over");
ph0_85 = tNow_81;
}
return default;
}, 3, "judge", false);
press_95 = Fn((V _self212, int _argc213, V k_219, V _a216, V _a217, V _a218, V[] _rest214) => {
MC[] _mc223 = _mc;
IC[] _ic222 = _ic;
V m_220 = default;
double dt_221 = 0;
if (_self212.IsNullish) _self212 = GlobalV;
if ((!(Truthy(GetC(ctx_42, "playing", ref _ic222[76]))) || !string.Equals(phase_84.Str, "run"))) {
return default;
}
m_220 = GetIdx(moves_78, mi_79);
if (!(Truthy(m_220))) {
return default;
}
dt_221 = (ToNum(tNow_81) - ToNum(GetC(m_220, "due", ref _ic222[77])));
if ((dt_221 < (-ToNum(GetC(Call(WIN_91, V.Undef), "late", ref _ic222[78]))))) {
InvokeC(SFX_22, "tap", ref _mc223[27]);
return default;
}
Call(judge_94, V.Undef, m_220, k_219, ((V)(dt_221)));
return default;
}, 1, "press", false);
{ V _t224 = ctx_42;
if (_t224.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t224));
{ V _t225 = Get(_t224, "bg");
bg_43 = _t225; }
{ V _t226 = Get(_t224, "fg");
fg_44 = _t226; }
{ V _t227 = Get(_t224, "W");
W_45 = _t227; }
{ V _t228 = Get(_t224, "H");
H_46 = _t228; } }
P_47 = InvokeC(YG_16, "cam", ref _mc229[28], ((V)(2D)), ((V)(2.2)), ((V)(95D)), ((V)(125D)));
Z0_48 = 0.35;
RL_49 = 0.5;
SW_50 = 0.5;
InvokeC(YG_16, "yard", ref _mc229[29], bg_43, Lit(ref _sh[10], _ln[10], ((V)(150D)), (false ? V.True : V.False)));
rowZ_51 = Fn((V _arrowThis237, int _argc230, V i_236, V _a233, V _a234, V _a235, V[] _rest231) => {
return ((V)((Z0_48 + (RL_49 * ToNum(Add(i_236, ((V)(0.5))))))));
}, 1, "", true);
quad_52 = Fn((V _arrowThis247, int _argc238, V pts_244, V a_245, V p_246, V _a243, V[] _rest239) => {
MC[] _mc257 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[11], _ln[11], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_244, "map", ref _mc257[30], Fn((V _arrowThis255, int _argc248, V q_254, V _a251, V _a252, V _a253, V[] _rest249) => {
Tup s_256 = default;
s_256 = CallT(P_47, V.Undef, GetI(q_254, 0), ((V)(0D)), GetI(q_254, 1));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_256.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_256.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc257[31], ((V)("L")))).S("Z").End()))), a_245), (p_246 is var _t258 && Truthy(_t258) ? _t258 : bg_43));
}, 3, "", true);
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.95))), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)(5.2))), Arr(((V)((-0.95))), ((V)(5.2)))), Lit(ref _sh[12], _ln[12], ((V)("#e8e1d5"))));
{
double z_259 = 0;
z_259 = (-0.4);
while (true) {
if (!((z_259 < 5.2))) break;
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.86))), ((V)((z_259 + 0.012)))), Arr(((V)(0.86)), ((V)((z_259 + 0.012)))), Arr(((V)(0.86)), ((V)((z_259 + 0.026)))), Arr(((V)((-0.86))), ((V)((z_259 + 0.026))))), Lit(ref _sh[13], _ln[13], ((V)("#faf6ef"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.86))), ((V)(z_259))), Arr(((V)(0.86)), ((V)(z_259))), Arr(((V)(0.86)), ((V)((z_259 + 0.012)))), Arr(((V)((-0.86))), ((V)((z_259 + 0.012))))), Lit(ref _sh[14], _ln[14], ((V)("#9f9483"))));
z_259 = (z_259 + 0.6);
}
}
{
V rnd_261 = default;
JsStrBuf d_262 = null;
JsStrBuf e_263 = null;
rnd_261 = InvokeC(GetC(YG_16, "ST", ref _ic264[79]), "rnd", ref _mc229[32], ((V)(31D)));
d_262 = JsStrBuf.Local("");
e_263 = JsStrBuf.Local("");
{
double i_265 = 0;
i_265 = 0D;
while (true) {
if (!((i_265 < 90D))) break;
Tup s_267 = default;
V r_268 = default;
s_267 = CallT(P_47, V.Undef, ((V)(((-0.84) + (ToNum(Call(rnd_261, V.Undef)) * 1.68)))), ((V)(0D)), ((V)(((-0.3) + (ToNum(Call(rnd_261, V.Undef)) * 5.4)))));
r_268 = Call(r2_21, V.Undef, ((V)((((0.6 + (ToNum(Call(rnd_261, V.Undef)) * 0.8)) * ToNum(s_267.Get(2))) / 245.7))));
if (NumTruthy((i_265 % 3D))) {
d_262.V(InvokeC(GetC(YG_16, "ST", ref _ic264[80]), "C", ref _mc229[33], s_267.Get(0), s_267.Get(1), r_268));
} else {
e_263.V(InvokeC(GetC(YG_16, "ST", ref _ic264[81]), "C", ref _mc229[34], s_267.Get(0), s_267.Get(1), r_268));
}
i_265++;
}
}
InvokeC(GetC(YG_16, "ST", ref _ic264[82]), "P", ref _mc229[35], bg_43, ((V)(d_262.Str)), ((V)("#cbc1b0")));
InvokeC(GetC(YG_16, "ST", ref _ic264[83]), "P", ref _mc229[36], bg_43, ((V)(e_263.Str)), ((V)("#fbf8f2")));
}
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc229[37], Fn((V _arrowThis276, int _argc269, V sd_275, V _a272, V _a273, V _a274, V[] _rest270) => {
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_275) * 0.86))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_275) * 0.95))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_275) * 0.95))), ((V)(5.2))), Arr(((V)((ToNum(sd_275) * 0.86))), ((V)(5.2)))), Lit(ref _sh[15], _ln[15], ((V)("#f8f4ec"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_275) * 0.855))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_275) * 0.875))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_275) * 0.875))), ((V)(5.2))), Arr(((V)((ToNum(sd_275) * 0.855))), ((V)(5.2)))), Lit(ref _sh[16], _ln[16], ((V)("#c3b8a5"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_275) * 0.945))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_275) * 0.965))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_275) * 0.965))), ((V)(5.2))), Arr(((V)((ToNum(sd_275) * 0.945))), ((V)(5.2)))), Lit(ref _sh[17], _ln[17], ((V)("#7d7262"))));
return default;
}, 1, "", true));
court_53 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
chalk_54 = Lit(ref _sh[18], _ln[18], ((V)("none")), ((V)("#ffffff")), ((V)(2.2)), ((V)("round")), ((V)(0.92)));
cells_55 = Arr();
InvokeC(ROWS_24, "forEach", ref _mc229[42], Fn((V _arrowThis285, int _argc277, V r_283, V i_284, V _a281, V _a282, V[] _rest278) => {
MC[] _mc294 = _mc;
double z0_286 = 0;
double z1_287 = 0;
z0_286 = (Z0_48 + (RL_49 * ToNum(i_284)));
z1_287 = (z0_286 + RL_49);
if (SEqS(GetI(r_283, 0), "HOME")) {
JsStrBuf d_288 = null;
double n_289 = 0;
d_288 = JsStrBuf.Local("");
n_289 = 20D;
{
double k_290 = 0;
k_290 = 0D;
while (true) {
if (!((k_290 <= n_289))) break;
double a_292 = 0;
Tup s_293 = default;
a_292 = ((System.Math.PI * k_290) / n_289);
s_293 = CallT(P_47, V.Undef, ((V)((((-FdLibm.Cos(a_292)) * SW_50) * 0.9))), ((V)(0D)), ((V)((z0_286 + ((FdLibm.Sin(a_292) * RL_49) * 1.3)))));
d_288.S((NumTruthy(k_290) ? "L" : "M")).V(Call(r2_21, V.Undef, s_293.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_293.Get(1)));
k_290++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[19], _ln[19], ((V)(string.Concat(d_288.Str, "Z"))), GetK(COL_25, i_284), ((V)(0.75))), court_53);
Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[20], _ln[20], ((V)(string.Concat(d_288.Str, "Z")))), chalk_54), court_53);
PushC(cells_55, ref _mc294[38], Arr(Lit(ref _sh[21], _ln[21], ((V)(0D)), ((V)((z0_286 + (RL_49 * 0.55)))))));
} else {
V xs_295 = default;
xs_295 = (SEqN(GetLen(r_283), 2D) ? Arr(Arr(((V)((-SW_50))), ((V)(0D))), Arr(((V)(0D)), ((V)(SW_50)))) : Arr(Arr(((V)(((-SW_50) / 2D))), ((V)((SW_50 / 2D))))));
PushC(cells_55, ref _mc294[40], InvokeC(xs_295, "map", ref _mc294[39], Fn((V _arrowThis307, int _argc296, V _a298, V _a299, V _a300, V _a301, V[] _rest297) => {
V a_304 = default;
V b_306 = default;
{ V _t302 = ListOf(_a298);
{ V _t303 = GetIdx(_t302, 0D);
a_304 = _t303; }
{ V _t305 = GetIdx(_t302, 1D);
b_306 = _t305; }
}
Call(quad_52, V.Undef, Arr(Arr(a_304, ((V)(z0_286))), Arr(b_306, ((V)(z0_286))), Arr(b_306, ((V)(z1_287))), Arr(a_304, ((V)(z1_287)))), Lit(ref _sh[22], _ln[22], GetK(COL_25, i_284), ((V)(0.75))), court_53);
Call(quad_52, V.Undef, Arr(Arr(a_304, ((V)(z0_286))), Arr(b_306, ((V)(z0_286))), Arr(b_306, ((V)(z1_287))), Arr(a_304, ((V)(z1_287)))), chalk_54, court_53);
return Lit(ref _sh[23], _ln[23], ((V)((ToNum(Add(a_304, b_306)) / 2D))), ((V)(((z0_286 + z1_287) / 2D))));
return default;
}, 1, "", true)));
}
InvokeC(r_283, "forEach", ref _mc294[41], Fn((V _arrowThis316, int _argc308, V lb_314, V j_315, V _a312, V _a313, V[] _rest309) => {
IC[] _ic321 = _ic;
V c_317 = default;
Tup s_318 = default;
double k_319 = 0;
c_317 = (GetK(GetK(cells_55, i_284), j_315) is var _t320 && Truthy(_t320) ? _t320 : GetI(GetK(cells_55, i_284), 0));
s_318 = CallT(P_47, V.Undef, GetC(c_317, "x", ref _ic321[84]), ((V)(0D)), GetC(c_317, "z", ref _ic321[85]));
k_319 = (ToNum(s_318.Get(2)) / 245.7);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[24], _ln[24], ((V)(0D)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, s_318.Get(0))).S(" ").V(Call(r2_21, V.Undef, Add(s_318.Get(1), ((V)((6D * k_319)))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_319 * 1.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((k_319 * 0.62))))).S(")").End())), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)((SEqS(lb_314, "HOME") ? 20D : 30D))), ((V)("#ffffff")), ((V)(0.9))), court_53), "textContent", lb_314, ref _ic321[86]);
return default;
}, 2, "", true));
return default;
}, 2, "", true));
{
double i_322 = 0;
i_322 = 0D;
while (true) {
if (!((i_322 < 8D))) break;
Tup s_324 = default;
s_324 = CallT(P_47, V.Undef, ((V)(((NumTruthy((i_322 % 2D)) ? 1D : (-1D)) * (0.62 + ((i_322 * 0.07) % 0.2))))), ((V)(0D)), ((V)((0.5 + (i_322 * 0.55)))));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[25], _ln[25], Call(r2_21, V.Undef, s_324.Get(0)), Call(r2_21, V.Undef, s_324.Get(1)), Call(r2_21, V.Undef, ((V)(((9D * ToNum(s_324.Get(2))) / 245.7)))), Call(r2_21, V.Undef, ((V)(((3D * ToNum(s_324.Get(2))) / 245.7)))), GetIdx(COL_25, i_322), ((V)(0.4))), court_53);
i_322++;
}
}
{
Tup s_325 = default;
s_325 = CallT(P_47, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(0.15)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[26], _ln[26], Call(r2_21, V.Undef, ((V)((ToNum(s_325.Get(0)) - 9D)))), Call(r2_21, V.Undef, ((V)((ToNum(s_325.Get(1)) - 3D)))), ((V)(18D)), ((V)(6D)), ((V)(3D)), ((V)("#ff8fc8")), ((V)(JsStrBuf.Begin().S("rotate(-20 ").V(Call(r2_21, V.Undef, s_325.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_325.Get(1))).S(")").End()))), court_53);
}
stoneG_56 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
ringG_57 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
shG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
tipG_59 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_44);
CS_60 = 1.25;
JX_61 = (ToNum(W_45) * 0.22);
JY_62 = (ToNum(H_46) * 0.6);
me_63 = InvokeC(ctx_42, "creature", ref _mc229[43], GetC(ctx_42, "playerKey", ref _ic264[87]), Lit(ref _sh[27], _ln[27], ((V)(180D))));
meSh_64 = Invoke(YG_16, "shadow", shG_58, ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(0.2)));
ONE_65 = Fn((V _arrowThis333, int _argc326, V r_332, V _a329, V _a330, V _a331, V[] _rest327) => {
return (((GeN(r_332, 0D) && LtN(r_332, 7D)) && SEqN(GetLen(GetK(ROWS_24, r_332)), 1D)) ? V.True : V.False);
}, 1, "", true);
FAN_66 = Arr(Arr(((V)((-1D))), ((V)(0.9)), ((V)(1.35))), Arr(((V)(1D)), ((V)(1.45)), ((V)(1.4))), Arr(((V)((-1D))), ((V)(2.7)), ((V)(2.6))), Arr(((V)(1D)), ((V)(3.3)), ((V)(2.75))), Arr(((V)((-1D))), ((V)(4.3)), ((V)(1.45))), Arr(((V)(1D)), ((V)(4.9)), ((V)(1.55))));
fans_67 = Arr();
{
V ks_334 = default;
ks_334 = InvokeC(ctx_42, "opponent", ref _mc229[44], GetLen(FAN_66));
ks_334 = (ks_334.IsArr ? ks_334 : Arr(ks_334));
InvokeC(FAN_66, "forEach", ref _mc229[48], Fn((V _arrowThis349, int _argc335, V _a337, V i_341, V _a339, V _a340, V[] _rest336) => {
MC[] _mc352 = _mc;
V k_350 = default;
V c_351 = default;
V sd_344 = default;
V z_346 = default;
V ox_348 = default;
{ V _t342 = ListOf(_a337);
{ V _t343 = GetIdx(_t342, 0D);
sd_344 = _t343; }
{ V _t345 = GetIdx(_t342, 1D);
z_346 = _t345; }
{ V _t347 = GetIdx(_t342, 2D);
ox_348 = _t347; }
}
k_350 = GetIdx(ks_334, (ToNum(i_341) % Max(1D, ToNum(GetLen(ks_334)))));
if (!(Truthy(k_350))) {
return default;
}
c_351 = InvokeC(ctx_42, "creature", ref _mc352[45], k_350, Lit(ref _sh[28], _ln[28], ((V)((LtN(sd_344, 0D) ? 62D : (-62D))))));
InvokeC(c_351, "hide", ref _mc352[46], (true ? V.True : V.False));
PushC(fans_67, ref _mc352[47], Lit(ref _sh[29], _ln[29], c_351, sd_344, ((V)((ToNum(sd_344) * ToNum(ox_348)))), z_346, ((V)((ToNum(sd_344) * (((ToNum(W_45) / 2D) / ToNum(CallT(P_47, V.Undef, ((V)(0D)), ((V)(0D)), z_346).Get(2))) + 0.75)))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((LtN(sd_344, 0D) ? 62D : (-62D)))), V.Null, Invoke(YG_16, "shadow", shG_58, ((V)((-99D))), ((V)((-99D))), ((V)(0D)), ((V)(0.18)))));
return default;
}, 2, "", true));
}
react_68 = Fn((V _arrowThis361, int _argc353, V kind_359, V t_360, V _a357, V _a358, V[] _rest354) => {
MC[] _mc373 = _mc;
return InvokeC(fans_67, "forEach", ref _mc373[50], Fn((V _arrowThis370, int _argc362, V f_368, V i_369, V _a366, V _a367, V[] _rest363) => {
MC[] _mc372 = _mc;
IC[] _ic371 = _ic;
if (Truthy(GetC(f_368, "on", ref _ic371[88]))) {
SetC(f_368, "re", Lit(ref _sh[30], _ln[30], kind_359, Add(Add(t_360, ((V)((ToNum(i_369) * 45D)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic371[89]), "random", ref _mc372[49])) * 60D))))), ref _ic371[90]);
}
return default;
}, 2, "", true));
}, 2, "", true);
bar_71 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[31], _ln[31], ((V)("position:absolute;left:auto;right:2.5%;width:40%;bottom:4%;display:flex;gap:3%;justify-content:center;pointer-events:none;z-index:6;"))), InvokeC(GetC(GetC(ctx_42, "crl", ref _ic264[91]), "parentNode", ref _ic264[92]), "querySelector", ref _mc229[51], ((V)(".yg-hud"))));
btn_72 = NewObj(0).V;
InvokeC(ctx_42, "hint", ref _mc229[52], ((V)("")));
InvokeC(Object_keys(ACT_26), "forEach", ref _mc229[56], Fn((V _arrowThis381, int _argc374, V k_380, V _a377, V _a378, V _a379, V[] _rest375) => {
MC[] _mc411 = _mc;
IC[] _ic384 = _ic;
V b_382 = default;
V ic_383 = default;
b_382 = Call(D_18, V.Undef, ((V)("button")), Lit(ref _sh[32], _ln[32], GetC(GetK(ACT_26, k_380), "t", ref _ic384[93]), ((V)(JsStrBuf.Begin().S("pointer-events:auto;flex:1;max-width:30%;aspect-ratio:1.65;border:0;border-radius:22%;background:#ffffff;color:").V(GetC(GetK(ACT_26, k_380), "c", ref _ic384[94])).S(";font:700 clamp(12px,4.6cqw,20px)/1 Fredoka,sans-serif;box-shadow:0 1.2cqw 0 ").V(GetC(GetK(ACT_26, k_380), "c", ref _ic384[95])).S(";cursor:pointer;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:4%;touch-action:none;").End()))), bar_71);
ic_383 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[33], _ln[33], ((V)("width:46%;height:46%;"))), b_382);
SetC(ic_383, "innerHTML", ((V)((SEqS(k_380, "hop") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"12\" cy=\"13\" rx=\"4.5\" ry=\"6.5\" fill=\"currentColor\"/><circle cx=\"9\" cy=\"4.5\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"12.5\" cy=\"3.6\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"15.6\" cy=\"4.8\" r=\"1.5\" fill=\"currentColor\"/></svg>" : (SEqS(k_380, "split") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"6.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><ellipse cx=\"17.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><circle cx=\"5\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"8\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"16\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"19\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/></svg>" : "<svg viewBox=\"0 0 24 24\"><path d=\"M3 19Q12 -2 21 19\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><path d=\"M17.5 16.5L21 19.5L22 15\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><ellipse cx=\"12\" cy=\"20\" rx=\"4\" ry=\"2\" fill=\"#8a8f99\"/></svg>")))), ref _ic384[96]);
Call(D_18, V.Undef, ((V)("div")), NewObj(0).V, b_382, GetC(GetK(ACT_26, k_380), "t", ref _ic384[97]));
InvokeC(b_382, "addEventListener", ref _mc411[55], ((V)("pointerdown")), Fn((V _arrowThis392, int _argc385, V e_391, V _a388, V _a389, V _a390, V[] _rest386) => {
MC[] _mc393 = _mc;
IC[] _ic394 = _ic;
InvokeC(e_391, "preventDefault", ref _mc393[53]);
InvokeC(e_391, "stopPropagation", ref _mc393[54]);
Call(press_95, V.Undef, k_380);
SetC(GetC(b_382, "style", ref _ic394[98]), "transform", ((V)("translateY(3px)")), ref _ic394[99]);
Call(GV("setTimeout", ref _ic394[104]), V.Undef, Fn((V _arrowThis409, int _argc403, V _a405, V _a406, V _a407, V _a408, V[] _rest404) => {
IC[] _ic410 = _ic;
return SetC(GetC(b_382, "style", ref _ic410[102]), "transform", ((V)("")), ref _ic410[103]);
}, 0, "", true), ((V)(90D)));
return default;
}, 1, "", true));
SetK(btn_72, k_380, b_382);
return default;
}, 1, "", true));
leg_73 = 0D;
lastHop_74 = V.Null;
lap_75 = 0D;
beat_76 = 760D;
hearts_77 = 3D;
moves_78 = Arr();
mi_79 = 0D;
t0_80 = ((V)(0D));
tNow_81 = ((V)(0D));
cur_82 = Lit(ref _sh[34], _ln[34], ((V)(0.2)), ((V)((-1D))));
hopA_83 = V.Null;
phase_84 = new JsStrBuf("idle");
ph0_85 = ((V)(0D));
stone_86 = ((V)(0D));
combo_87 = 0D;
stumbles_88 = 0D;
perfect_89 = 0D;
STONES_90 = Arr(((V)(6D)), ((V)(4D)), ((V)(2D)), ((V)(1D)), ((V)(0D)));
WIN_91 = Fn((V _arrowThis418, int _argc412, V _a414, V _a415, V _a416, V _a417, V[] _rest413) => {
return Lit(ref _sh[35], _ln[35], ((V)(Max(70D, (110D - (8D * lap_75))))), ((V)(Max(130D, (200D - (12D * lap_75))))), ((V)(Max(200D, (280D - (15D * lap_75))))));
}, 0, "", true);
api_96 = NewObj(7).Put("start", Fn((V _self419, int _argc420, V _a422, V _a423, V _a424, V _a425, V[] _rest421) => {
MC[] _mc427 = _mc;
IC[] _ic426 = _ic;
if (_self419.IsNullish) _self419 = GlobalV;
SetC(api_96, "_sad", SetC(api_96, "_sob", SetC(api_96, "_fin", ((V)(0D)), ref _ic426[105]), ref _ic426[106]), ref _ic426[107]);
leg_73 = (LtN(InvokeC(GV("Math", ref _ic426[108]), "random", ref _mc427[57]), 0.5) ? 1D : 0D);
InvokeC(fans_67, "forEach", ref _mc427[60], Fn((V _arrowThis435, int _argc428, V f_434, V _a431, V _a432, V _a433, V[] _rest429) => {
MC[] _mc437 = _mc;
IC[] _ic436 = _ic;
SetC(f_434, "on", ((V)(0D)), ref _ic436[109]);
SetC(f_434, "re", V.Null, ref _ic436[110]);
InvokeC(GetC(f_434, "c", ref _ic436[111]), "hide", ref _mc437[58], (true ? V.True : V.False));
InvokeC(GetC(f_434, "sh", ref _ic436[112]), "setAttribute", ref _mc437[59], ((V)("cx")), ((V)((-99D))));
return default;
}, 1, "", true));
lap_75 = 0D;
hearts_77 = 3D;
combo_87 = 0D;
perfect_89 = 0D;
cur_82 = Lit(ref _sh[36], _ln[36], ((V)(0.2)), ((V)((-1D))));
hopA_83 = V.Null;
phase_84.Set("run");
Call(plan_92, V.Undef);
InvokeC(me_63, "yaw", ref _mc427[61], ((V)(180D)));
return default;
}, 0, "start", false)).Put("key", Fn((V _self438, int _argc439, V k_445, V dn_446, V _a443, V _a444, V[] _rest440) => {
MC[] _mc450 = _mc;
IC[] _ic449 = _ic;
if (_self438.IsNullish) _self438 = GlobalV;
if (!(Truthy(dn_446))) {
return default;
}
{
foreach (V _k447 in ForInKeys(ACT_26)) {
V a_448 = default;
a_448 = _k447;
if (Truthy(InvokeC(GetC(GetK(ACT_26, a_448), "k", ref _ic449[113]), "includes", ref _mc450[62], k_445))) {
Call(press_95, V.Undef, a_448);
return (true ? V.True : V.False);
}
}
}
return default;
}, 2, "key", false)).Put("down", Fn((V _self451, int _argc452, V _a454, V _a455, V _a456, V _a457, V[] _rest453) => {
if (_self451.IsNullish) _self451 = GlobalV;

return default;
}, 0, "down", false)).Put("_press", press_95).Put("_state", Fn((V _arrowThis464, int _argc458, V _a460, V _a461, V _a462, V _a463, V[] _rest459) => {
MC[] _mc486 = _mc;
IC[] _ic465 = _ic;
return Lit(ref _sh[37], _ln[37], ((V)(lap_75)), ((V)(hearts_77)), ((V)(mi_79)), ((V)(phase_84.Str)), (GetIdx(moves_78, mi_79) is var _t466 && !Truthy(_t466) ? _t466 : ((V)(Round((ToNum(GetC(GetIdx(moves_78, mi_79), "due", ref _ic465[114])) - ToNum(tNow_81)))))), (GetIdx(moves_78, mi_79) is var _t467 && !Truthy(_t467) ? _t467 : GetC(GetIdx(moves_78, mi_79), "act", ref _ic465[115])), InvokeC(InvokeC(fans_67, "filter", ref _mc486[63], Fn((V _arrowThis484, int _argc477, V f_483, V _a480, V _a481, V _a482, V[] _rest478) => {
IC[] _ic485 = _ic;
return GetC(f_483, "on", ref _ic485[117]);
}, 1, "", true)), "map", ref _mc486[64], Fn((V _arrowThis475, int _argc468, V f_474, V _a471, V _a472, V _a473, V[] _rest469) => {
IC[] _ic476 = _ic;
return ((V)(Round(ToNum(GetC(f_474, "yaw", ref _ic476[116])))));
}, 1, "", true)));
}, 0, "_state", true)).Put("celebrate", Fn((V _self487, int _argc488, V st_494, V _a491, V _a492, V _a493, V[] _rest489) => {
MC[] _mc495 = _mc;
if (_self487.IsNullish) _self487 = GlobalV;
InvokeC(me_63, "yaw", ref _mc495[65], ((V)(0D)));
InvokeC(me_63, "play", ref _mc495[66], ((V)((GeN(st_494, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self496, int _argc497, V dt_503, V t_504, V _a501, V _a502, V[] _rest498) => {
MC[] _mc515 = _mc;
IC[] _ic513 = _ic;
V z_505 = default;
double lift_506 = 0;
V E_507 = default;
Tup s_508 = default;
Tup g_509 = default;
V m_510 = default;
if (_self496.IsNullish) _self496 = GlobalV;
tNow_81 = t_504;
if (string.Equals(phase_84.Str, "run")) {
V m_511 = default;
double bi_512 = 0;
m_511 = GetIdx(moves_78, mi_79);
if (Truthy((m_511 is var _t514 && !Truthy(_t514) ? _t514 : (Gt(t_504, Add(GetC(m_511, "due", ref _ic513[118]), GetC(Call(WIN_91, V.Undef), "late", ref _ic513[119]))) ? V.True : V.False)))) {
Call(judge_94, V.Undef, m_511, V.Null, ((V)(999D)));
}
bi_512 = System.Math.Floor(((ToNum(t_504) - ToNum(t0_80)) / beat_76));
if ((!SEqN(GetC(api_96, "_bi", ref _ic513[120]), bi_512) && (bi_512 >= (-2D)))) {
SetC(api_96, "_bi", ((V)(bi_512)), ref _ic513[121]);
if ((bi_512 < 0D)) {
InvokeC(SFX_22, "tick", ref _mc515[67]);
}
}
if ((Ge(((V)(mi_79)), GetLen(moves_78)) && !(Truthy(hopA_83)))) {
phase_84.Set("lap");
ph0_85 = t_504;
lap_75++;
if (LtN(InvokeC(GV("Math", ref _ic513[122]), "random", ref _mc515[68]), 0.5)) {
leg_73 = ((double)(ToInt32(leg_73) ^ ToInt32(1D)));
}
Call(react_68, V.Undef, ((V)("lap")), t_504);
InvokeC(ctx_42, "timer", ref _mc515[69], ((V)(ToStrS(((V)(lap_75))))), ((V)("hop")));
InvokeC(ctx_42, "add", ref _mc515[70], ((V)((50D + (lap_75 * 10D)))));
Invoke(ctx_42, "toast", ((V)(JsStrBuf.Begin().S("Lap ").N(lap_75).S("!").End())), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.36))), ((V)("#ffe36e")), (true ? V.True : V.False));
InvokeC(SFX_22, "score", ref _mc515[71]);
InvokeC(me_63, "yaw", ref _mc515[72], ((V)(0D)));
InvokeC(me_63, "play", ref _mc515[73], ((V)("happy")));
}
}
if (string.Equals(phase_84.Str, "lap")) {
double u_516 = 0;
u_516 = ((ToNum(t_504) - ToNum(ph0_85)) / 1000D);
if (((u_516 > 1.2) && (u_516 < 1.95))) {
SetC(cur_82, "z", Call(lerp_20, V.Undef, GetC(GetI(GetI(cells_55, 7), 0), "z", ref _ic513[123]), ((V)(0.2)), InvokeC(YG_16, "SM", ref _mc515[74], ((V)(((u_516 - 1.2) / 0.75))))), ref _ic513[124]);
InvokeC(me_63, "yaw", ref _mc515[75], ((V)(0D)));
InvokeC(me_63, "walk", ref _mc515[76], ((V)((ToNum(dt_503) * 1.8))), ((V)(1D)), ((V)(0D)));
}
if ((u_516 >= 1.95)) {
InvokeC(me_63, "yaw", ref _mc515[77], ((V)(180D)));
InvokeC(me_63, "play", ref _mc515[78], ((V)("idle")));
SetC(cur_82, "z", ((V)(0.2)), ref _ic513[125]);
SetC(cur_82, "row", ((V)((-1D))), ref _ic513[126]);
phase_84.Set("run");
Call(plan_92, V.Undef);
InvokeC(ctx_42, "toast", ref _mc515[79], ((V)(((lap_75 < 6D) ? "Faster!" : "Keep going!"))), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.45))), ((V)("#ffffff")));
}
}
if ((string.Equals(phase_84.Str, "over") && (hearts_77 <= 0D))) {
double a_517 = 0;
a_517 = (ToNum(t_504) - ToNum(ph0_85));
if (((a_517 > 300D) && !(Truthy(GetC(api_96, "_sad", ref _ic513[127]))))) {
SetC(api_96, "_sad", ((V)(1D)), ref _ic513[128]);
InvokeC(me_63, "pose", ref _mc515[80], NewObj(0).V);
InvokeC(me_63, "yaw", ref _mc515[81], ((V)(0D)));
InvokeC(me_63, "play", ref _mc515[82], ((V)("cry")));
}
if (((a_517 > 900D) && !(Truthy(GetC(api_96, "_sob", ref _ic513[129]))))) {
SetC(api_96, "_sob", ((V)(1D)), ref _ic513[130]);
Call(react_68, V.Undef, ((V)("sob")), t_504);
}
if (((a_517 > 2600D) && !(Truthy(GetC(api_96, "_fin", ref _ic513[131]))))) {
SetC(api_96, "_fin", ((V)(1D)), ref _ic513[132]);
InvokeC(ctx_42, "finish", ref _mc515[83], Lit(ref _sh[38], _ln[38], ((V)(JsStrBuf.Begin().N(lap_75).S(" lap").S(((lap_75 == 1D) ? "" : "s")).S(" \u00b7 ").N(perfect_89).S(" perfect").End())), ((V)(200D)), ((V)(((lap_75 >= 6D) ? "Amazing!" : ((lap_75 >= 3D) ? "Great job!" : ((lap_75 >= 1D) ? "Nice!" : "Good try!")))))));
}
}
z_505 = GetC(cur_82, "z", ref _ic513[133]);
lift_506 = 0D;
E_507 = NewObj(0).V;
if (Truthy(hopA_83)) {
V u_518 = default;
double su_519 = 0;
double land_520 = 0;
double hh_521 = 0;
double sq_522 = 0;
V UP_523 = default;
V DN_524 = default;
double SD_525 = 0;
V fO_526 = default;
V tO_527 = default;
V ft_528 = default;
double FT_529 = 0;
u_518 = Call(cl_19, V.Undef, ((V)(((ToNum(t_504) - ToNum(GetC(hopA_83, "t0", ref _ic513[134]))) / ToNum(GetC(hopA_83, "dur", ref _ic513[135]))))), ((V)(0D)), ((V)(1D)));
su_519 = FdLibm.Sin((ToNum(u_518) * System.Math.PI));
land_520 = (GtN(u_518, 0.86) ? ((ToNum(u_518) - 0.86) / 0.14) : 0D);
z_505 = Call(lerp_20, V.Undef, GetC(hopA_83, "from", ref _ic513[136]), GetC(hopA_83, "to", ref _ic513[137]), InvokeC(YG_16, "SM", ref _mc515[84], u_518));
hh_521 = (SEqS(GetC(hopA_83, "act", ref _ic513[139]), "leap") ? 0.5 : (SEqS(GetC(hopA_83, "act", ref _ic513[138]), "split") ? 0.3 : 0.26));
lift_506 = (su_519 * hh_521);
sq_522 = (((-0.1) * su_519) + (0.14 * land_520));
UP_523 = ((V)((NumTruthy(leg_73) ? "footL" : "footR")));
DN_524 = ((V)((NumTruthy(leg_73) ? "footR" : "footL")));
SD_525 = (NumTruthy(leg_73) ? (-1D) : 1D);
fO_526 = Call(ONE_65, V.Undef, GetC(hopA_83, "fromRow", ref _ic513[140]));
tO_527 = Call(ONE_65, V.Undef, GetC(hopA_83, "row", ref _ic513[141]));
ft_528 = (Truthy((fO_526 is var _t530 && !Truthy(_t530) ? _t530 : tO_527)) ? ((V)(1D)) : (Truthy(fO_526) ? ((V)((1D - ToNum(Call(cl_19, V.Undef, ((V)(((ToNum(u_518) - 0.55) / 0.35))), ((V)(0D)), ((V)(1D))))))) : (Truthy(tO_527) ? Call(cl_19, V.Undef, ((V)(((ToNum(u_518) - 0.15) / 0.35))), ((V)(0D)), ((V)(1D))) : ((V)(su_519)))));
FT_529 = (22D * ToNum(ft_528));
E_507 = (SEqS(GetC(hopA_83, "act", ref _ic513[143]), "split") ? Lit(ref _sh[39], _ln[39], ((V)((40D + (70D * su_519)))), ((V)((40D + (70D * su_519)))), ((V)((0.75 * ToNum(Call(cl_19, V.Undef, ((V)(((ToNum(u_518) - 0.45) / 0.4))), ((V)(0D)), ((V)(1D))))))), ((V)((3D * su_519))), ((V)((3D * su_519))), ((V)(sq_522))) : (SEqS(GetC(hopA_83, "act", ref _ic513[142]), "leap") ? NewObj(6).Put("armL", ((V)((40D + (110D * su_519))))).Put("armR", ((V)((40D + (110D * su_519))))).PutK(DN_524, ((V)(((9D * su_519) * (1D - land_520))))).PutK(UP_523, ((V)(Max((9D * su_519), FT_529)))).Put("lean", ((V)((10D * su_519)))).Put("sq", ((V)((((-0.12) * su_519) + (0.16 * land_520))))).V : NewObj(7).Put("armL", ((V)((40D + (65D * su_519))))).Put("armR", ((V)((40D + (45D * su_519))))).PutK(UP_523, ((V)(Max(FT_529, (4D * su_519))))).PutK(DN_524, ((V)((2.5 * su_519)))).Put("lean", ((V)((6D * su_519)))).Put("tilt", ((V)((((-6D) * SD_525) * ToNum(ft_528))))).Put("sq", ((V)(sq_522))).V));
if (Truthy(GetC(hopA_83, "bad", ref _ic513[144]))) {
Object_assign(E_507, Lit(ref _sh[40], _ln[40], ((V)(((FdLibm.Sin((ToNum(u_518) * 18D)) * 9D) * (1D - (ToNum(u_518) * 0.4))))), ((V)(((130D * su_519) + 20D))), ((V)(25D)), ((V)(1D)), ((V)(1D))));
}
if (GeN(u_518, 1D)) {
SetC(cur_82, "z", GetC(hopA_83, "to", ref _ic513[145]), ref _ic513[146]);
SetC(hopA_83, "landT", t_504, ref _ic513[147]);
lastHop_74 = hopA_83;
hopA_83 = V.Null;
}
} else {
if (string.Equals(phase_84.Str, "run")) {
V m_531 = default;
V pre_532 = default;
double bb_533 = 0;
double lt_534 = 0;
double ls_535 = 0;
m_531 = GetIdx(moves_78, mi_79);
pre_532 = (Truthy(m_531) ? Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_531, "due", ref _ic513[148])) - ToNum(t_504)) / beat_76)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
bb_533 = (((((ToNum(t_504) - ToNum(t0_80)) / beat_76) % 1D) + 1D) % 1D);
lt_534 = (Truthy(lastHop_74) ? (ToNum(t_504) - ToNum(GetC(lastHop_74, "landT", ref _ic513[149]))) : 999D);
ls_535 = ((lt_534 < 170D) ? (1D - (lt_534 / 170D)) : 0D);
E_507 = Lit(ref _sh[41], _ln[41], ((V)(((0.02 + ((0.08 * ToNum(pre_532)) * ToNum(pre_532))) + (0.12 * ls_535)))), ((V)(((2.5 * System.Math.Abs(FdLibm.Sin((bb_533 * System.Math.PI)))) * (1D - ToNum(pre_532))))), ((V)(((20D + (30D * ToNum(pre_532))) + (10D * FdLibm.Sin(((bb_533 * System.Math.PI) * 2D)))))), ((V)(((20D + (30D * ToNum(pre_532))) - (10D * FdLibm.Sin(((bb_533 * System.Math.PI) * 2D)))))), ((V)((4D * FdLibm.Sin(((bb_533 * System.Math.PI) * 2D))))));
if (Truthy(((lastHop_74 is var _t536 && !Truthy(_t536) ? _t536 : (SEqS(GetC(lastHop_74, "act", ref _ic513[150]), "split") ? V.True : V.False)) is var _t537 && !Truthy(_t537) ? _t537 : ((lt_534 < 260D) ? V.True : V.False)))) {
SetC(E_507, "sit", ((V)((0.75 * (1D - (lt_534 / 260D))))), ref _ic513[151]);
}
if (Truthy(Call(ONE_65, V.Undef, GetC(cur_82, "row", ref _ic513[152])))) {
Object_assign(E_507, NewObj(4).PutK(((V)((NumTruthy(leg_73) ? "footL" : "footR"))), ((V)(22D))).Put("armL", Add(GetC(E_507, "armL", ref _ic513[153]), ((V)(25D)))).Put("armR", Add(GetC(E_507, "armR", ref _ic513[154]), ((V)(25D)))).Put("tilt", ((V)((((-6D) * (NumTruthy(leg_73) ? (-1D) : 1D)) + (2.5 * FdLibm.Sin((ToNum(t_504) / 260D))))))).V);
}
}
}
if ((string.Equals(phase_84.Str, "run") || string.Equals(phase_84.Str, "lap"))) {
InvokeC(me_63, "pose", ref _mc515[85], E_507);
}
if ((string.Equals(phase_84.Str, "lap") && ((ToNum(t_504) - ToNum(ph0_85)) < 1200D))) {
double j_538 = 0;
j_538 = ((ToNum(t_504) - ToNum(ph0_85)) / 1000D);
InvokeC(me_63, "pose", ref _mc515[86], Lit(ref _sh[42], _ln[42], ((V)((14D * System.Math.Abs(FdLibm.Sin(((j_538 * System.Math.PI) * 2.5)))))), ((V)(120D)), ((V)(120D)), ((V)(1D)), ((V)(1D))));
}
s_508 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(lift_506)), z_505);
g_509 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(0D)), z_505);
InvokeC(me_63, "set", ref _mc515[87], s_508.Get(0), s_508.Get(1), ((V)((CS_60 * ToNum(s_508.Get(2))))));
InvokeC(me_63, "depth", ref _mc515[88], ((V)(Round((40D - (ToNum(z_505) * 6D))))));
Call(fansStep_69, V.Undef, dt_503, t_504, z_505);
InvokeC(meSh_64, "setAttribute", ref _mc515[89], ((V)("cx")), Call(r2_21, V.Undef, g_509.Get(0)));
InvokeC(meSh_64, "setAttribute", ref _mc515[90], ((V)("cy")), Call(r2_21, V.Undef, g_509.Get(1)));
InvokeC(meSh_64, "setAttribute", ref _mc515[91], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((0.34 * ToNum(g_509.Get(2))) * (1D - lift_506))))));
InvokeC(meSh_64, "setAttribute", ref _mc515[92], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((0.09 * ToNum(g_509.Get(2))) * (1D - lift_506))))));
SetC(ringG_57, "innerHTML", ((V)("")), ref _ic513[155]);
SetC(tipG_59, "innerHTML", ((V)("")), ref _ic513[156]);
m_510 = ((string.Equals(phase_84.Str, "run") ? V.True : V.False) is var _t539 && !Truthy(_t539) ? _t539 : GetIdx(moves_78, mi_79));
if (Truthy(m_510)) {
V u_540 = default;
V A_541 = default;
V rad_542 = default;
V cs_543 = default;
V hx_544 = default;
double hy_545 = 0;
V op_546 = default;
V tip_547 = default;
u_540 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_510, "due", ref _ic513[157])) - ToNum(t_504)) / beat_76)))), ((V)(0D)), ((V)(1.2)));
A_541 = GetK(ACT_26, GetC(m_510, "act", ref _ic513[158]));
rad_542 = Call(lerp_20, V.Undef, ((V)(0.62)), ((V)(0.27)), ((V)(Min(1D, ToNum(u_540)))));
cs_543 = GetK(cells_55, GetC(m_510, "row", ref _ic513[159]));
InvokeC(cs_543, "forEach", ref _mc515[93], Fn((V _arrowThis555, int _argc548, V c_554, V _a551, V _a552, V _a553, V[] _rest549) => {
IC[] _ic561 = _ic;
JsStrBuf d_556 = null;
d_556 = JsStrBuf.Local("");
{
double i_557 = 0;
i_557 = 0D;
while (true) {
if (!((i_557 <= 28D))) break;
double a_559 = 0;
Tup q_560 = default;
a_559 = (((i_557 / 28D) * System.Math.PI) * 2D);
q_560 = CallT(P_47, V.Undef, Add(GetC(c_554, "x", ref _ic561[160]), ((V)(((FdLibm.Cos(a_559) * ToNum(rad_542)) * (SEqN(GetLen(cs_543), 2D) ? 0.55 : 1D))))), ((V)(0D)), Add(GetC(c_554, "z", ref _ic561[161]), ((V)(((FdLibm.Sin(a_559) * ToNum(rad_542)) * 0.8)))));
d_556.S((NumTruthy(i_557) ? "L" : "M")).V(Call(r2_21, V.Undef, q_560.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_560.Get(1)));
i_557++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[43], _ln[43], ((V)(string.Concat(d_556.Str, "Z"))), GetC(A_541, "c", ref _ic561[162]), ((V)((0.15 + (0.25 * ToNum(u_540))))), GetC(A_541, "c", ref _ic561[163]), ((V)(2.4)), Call(cl_19, V.Undef, ((V)((ToNum(u_540) * 2D))), ((V)(0D)), ((V)(1D)))), ringG_57);
return default;
}, 1, "", true));
hx_544 = s_508.Get(0);
hy_545 = ((ToNum(s_508.Get(1)) - ((CS_60 * ToNum(s_508.Get(2))) * 0.95)) - 26D);
op_546 = Call(cl_19, V.Undef, ((V)((ToNum(u_540) * 2.5))), ((V)(0D)), ((V)(1D)));
tip_547 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[44], _ln[44], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, hx_544)).S(" ").V(Call(r2_21, V.Undef, ((V)(hy_545)))).S(")").End())), Call(r2_21, V.Undef, op_546)), tipG_59);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[45], _ln[45], Call(r2_21, V.Undef, Call(lerp_20, V.Undef, ((V)(44D)), ((V)(19D)), ((V)(Min(1D, ToNum(u_540)))))), ((V)("none")), GetC(A_541, "c", ref _ic513[164]), Call(r2_21, V.Undef, Call(lerp_20, V.Undef, ((V)(2D)), ((V)(4D)), ((V)(Min(1D, ToNum(u_540)))))), ((V)(0.9))), tip_547);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[46], _ln[46], ((V)("M-6 16L0 24L6 16Z")), ((V)("#ffffff"))), tip_547);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[47], _ln[47], ((V)(18D)), ((V)("#ffffff")), GetC(A_541, "c", ref _ic513[165]), ((V)(3D))), tip_547);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[48], _ln[48], ((V)(5D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(11.5)), GetC(A_541, "c", ref _ic513[167])), tip_547), "textContent", GetC(A_541, "t", ref _ic513[166]), ref _ic513[168]);
InvokeC(Object_keys(btn_72), "forEach", ref _mc515[94], Fn((V _arrowThis569, int _argc562, V k_568, V _a565, V _a566, V _a567, V[] _rest563) => {
IC[] _ic570 = _ic;
SetC(GetC(GetK(btn_72, k_568), "style", ref _ic570[171]), "background", ((V)(((SEq(k_568, GetC(m_510, "act", ref _ic570[170])) && GtN(u_540, 0.5)) ? JsStrBuf.Begin().V(GetC(A_541, "c", ref _ic570[169])).S("22").End() : "#ffffff"))), ref _ic570[172]);
return default;
}, 1, "", true));
}
return default;
}, 2, "update", false)).V;
Call(plan_92, V.Undef);
return api_96;
return default;
}, 1, "make", false)).V);
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
