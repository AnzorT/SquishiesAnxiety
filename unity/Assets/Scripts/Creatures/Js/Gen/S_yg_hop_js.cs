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
_ic = NewIC(156);
_mc = NewMC(93);
_sh = new Shape[51];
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
new string[] { "from", "to", "row", "act", "t0", "dur", "bad" },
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
new string[] { "c", "sd", "x", "z", "x0", "on", "t0", "yaw", "re", "sh" },
new string[] { "kind", "t" },
new string[] { "style" },
new string[] { "aria-label", "style" },
new string[] { "style" },
new string[] { "z", "row" },
new string[] { "pf", "gd", "late" },
new string[] { "z", "row" },
new string[] { "lap", "hearts", "mi", "phase", "due", "act" },
new string[] { "sub", "delay", "title" },
new string[] { "armL", "armR", "sit", "footL", "footR", "sq" },
new string[] { "armL", "armR", "footL", "footR", "lean", "sq" },
new string[] { "armL", "armR", "footR", "footL", "lean", "sq" },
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
MC[] _mc533 = _mc;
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
InvokeC(YG_16, "add", ref _mc533[92], NewObj(11).Put("id", ((V)("hop"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Hopscotch"))).Put("item", ((V)("Hopscotch Court"))).Put("color", ((V)("#ff7fc0"))).Put("icon", ICON_23).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Pink = Hop \u00b7 Blue = Split \u00b7 Yellow = Leap over the stone"))).Put("how", Arr(((V)("Press the move as the ring closes on the next square.")), ((V)("Pink Hop for one square, blue Split for the double squares, yellow Leap over the stone.")), ((V)("Keys: \u2190 hop \u00b7 \u2193 split \u00b7 \u2191 leap. 3 hearts: how many laps can you go? The beat speeds up each lap.")))).Put("make", Fn((V _self35, int _argc36, V ctx_42, V _a39, V _a40, V _a41, V[] _rest37) => {
MC[] _mc226 = _mc;
IC[] _ic261 = _ic;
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
V FAN_65 = default;
V fans_66 = default;
V react_67 = default;
V fansStep_68 = default;
V fanIn_69 = default;
V bar_70 = default;
V btn_71 = default;
V lastHop_72 = default;
double lap_73 = 0;
double beat_74 = 0;
double hearts_75 = 0;
V moves_76 = default;
double mi_77 = 0;
V t0_78 = default;
V tNow_79 = default;
V cur_80 = default;
V hopA_81 = default;
JsStrBuf phase_82 = null;
V ph0_83 = default;
V stone_84 = default;
double combo_85 = 0;
double stumbles_86 = 0;
double perfect_87 = 0;
V STONES_88 = default;
V WIN_89 = default;
V plan_90 = default;
V drawStone_91 = default;
V judge_92 = default;
V press_93 = default;
V api_94 = default;
if (_self35.IsNullish) _self35 = GlobalV;
fansStep_68 = Fn((V _self95, int _argc96, V dt_102, V t_103, V pz_104, V _a101, V[] _rest97) => {
MC[] _mc128 = _mc;
if (_self95.IsNullish) _self95 = GlobalV;
InvokeC(fans_66, "forEach", ref _mc128[13], Fn((V _arrowThis112, int _argc105, V f_111, V _a108, V _a109, V _a110, V[] _rest106) => {
MC[] _mc119 = _mc;
IC[] _ic118 = _ic;
V u_113 = default;
V x_114 = default;
Tup g_115 = default;
double lift_116 = 0;
V E_117 = default;
if (!(Truthy(GetC(f_111, "on", ref _ic118[5])))) {
return default;
}
u_113 = Call(cl_19, V.Undef, ((V)(((ToNum(t_103) - ToNum(GetC(f_111, "t0", ref _ic118[6]))) / 900D))), ((V)(0D)), ((V)(1D)));
x_114 = Call(lerp_20, V.Undef, GetC(f_111, "x0", ref _ic118[7]), GetC(f_111, "x", ref _ic118[8]), InvokeC(YG_16, "SM", ref _mc119[0], u_113));
g_115 = CallT(P_47, V.Undef, x_114, ((V)(0D)), GetC(f_111, "z", ref _ic118[9]));
lift_116 = 0D;
E_117 = NewObj(0).V;
if (LtN(u_113, 1D)) {
InvokeC(GetC(f_111, "c", ref _ic118[10]), "walk", ref _mc119[1], dt_102, ((V)(1D)), ((V)(0D)));
SetC(f_111, "yaw", ((V)((LtN(GetC(f_111, "sd", ref _ic118[11]), 0D) ? 62D : (-62D)))), ref _ic118[12]);
} else {
double a0_120 = 0;
double aa_121 = 0;
double want_122 = 0;
V re_123 = default;
double a_124 = 0;
a0_120 = ((FdLibm.Atan2((0D - ToNum(x_114)), (ToNum(GetC(f_111, "z", ref _ic118[13])) - ToNum(pz_104))) * 180D) / System.Math.PI);
aa_121 = System.Math.Abs(a0_120);
want_122 = (Sign(a0_120) * ((aa_121 < 90D) ? (aa_121 * 0.72) : (180D - ((180D - aa_121) * 0.72))));
OpSetC(f_111, "yaw", 0, ((V)(((((((want_122 - ToNum(GetC(f_111, "yaw", ref _ic118[14]))) % 360D) + 540D) % 360D) - 180D) * (1D - Pow(0.004, (ToNum(dt_102) / 1000D)))))), ref _ic118[15]);
re_123 = GetC(f_111, "re", ref _ic118[16]);
a_124 = (Truthy(re_123) ? (ToNum(t_103) - ToNum(GetC(re_123, "t", ref _ic118[17]))) : (-1D));
if (Truthy((re_123 is var _t125 && !Truthy(_t125) ? _t125 : ((a_124 >= 0D) ? V.True : V.False)))) {
if ((SEqS(GetC(re_123, "kind", ref _ic118[18]), "cheer") || SEqS(GetC(re_123, "kind", ref _ic118[19]), "lap"))) {
double L_126 = 0;
double q_127 = 0;
L_126 = (SEqS(GetC(re_123, "kind", ref _ic118[20]), "lap") ? 1300D : 600D);
q_127 = (a_124 / L_126);
if ((q_127 < 1D)) {
E_117 = Lit(ref _sh[4], _ln[4], ((V)(((SEqS(GetC(re_123, "kind", ref _ic118[21]), "lap") ? 14D : 8D) * System.Math.Abs(FdLibm.Sin(((q_127 * System.Math.PI) * (SEqS(GetC(re_123, "kind", ref _ic118[22]), "lap") ? 3D : 1D))))))), ((V)(120D)), ((V)(120D)), ((V)(1D)), ((V)(1D)));
} else {
SetC(f_111, "re", V.Null, ref _ic118[23]);
}
} else {
if (SEqS(GetC(re_123, "kind", ref _ic118[24]), "gulp")) {
if (!(Truthy(GetC(re_123, "p", ref _ic118[25])))) {
SetC(re_123, "p", ((V)(1D)), ref _ic118[26]);
InvokeC(GetC(f_111, "c", ref _ic118[27]), "play", ref _mc119[2], ((V)("surprised")));
}
if ((a_124 > 1400D)) {
InvokeC(GetC(f_111, "c", ref _ic118[28]), "play", ref _mc119[3], ((V)("idle")));
SetC(f_111, "re", V.Null, ref _ic118[29]);
}
} else {
if (SEqS(GetC(re_123, "kind", ref _ic118[30]), "sob")) {
if (!(Truthy(GetC(re_123, "p", ref _ic118[31])))) {
SetC(re_123, "p", ((V)(1D)), ref _ic118[32]);
InvokeC(GetC(f_111, "c", ref _ic118[33]), "play", ref _mc119[4], ((V)("sob")));
}
}
}
}
}
}
InvokeC(GetC(f_111, "c", ref _ic118[35]), "yaw", ref _mc119[5], ((V)((((ToNum(GetC(f_111, "yaw", ref _ic118[34])) % 360D) + 360D) % 360D))));
InvokeC(GetC(f_111, "c", ref _ic118[36]), "pose", ref _mc119[6], E_117);
InvokeC(GetC(f_111, "c", ref _ic118[37]), "set", ref _mc119[7], g_115.Get(0), g_115.Get(1), ((V)((1.05 * ToNum(g_115.Get(2))))));
InvokeC(GetC(f_111, "c", ref _ic118[39]), "depth", ref _mc119[8], ((V)(Round((40D - (ToNum(GetC(f_111, "z", ref _ic118[38])) * 6D))))));
InvokeC(GetC(f_111, "sh", ref _ic118[40]), "setAttribute", ref _mc119[9], ((V)("cx")), Call(r2_21, V.Undef, g_115.Get(0)));
InvokeC(GetC(f_111, "sh", ref _ic118[41]), "setAttribute", ref _mc119[10], ((V)("cy")), Call(r2_21, V.Undef, g_115.Get(1)));
InvokeC(GetC(f_111, "sh", ref _ic118[42]), "setAttribute", ref _mc119[11], ((V)("rx")), Call(r2_21, V.Undef, ((V)((0.3 * ToNum(g_115.Get(2)))))));
InvokeC(GetC(f_111, "sh", ref _ic118[43]), "setAttribute", ref _mc119[12], ((V)("ry")), Call(r2_21, V.Undef, ((V)((0.08 * ToNum(g_115.Get(2)))))));
return default;
}, 1, "", true));
return default;
}, 3, "fansStep", false);
fanIn_69 = Fn((V _self129, int _argc130, V t_136, V _a133, V _a134, V _a135, V[] _rest131) => {
MC[] _mc147 = _mc;
IC[] _ic157 = _ic;
V f_137 = default;
if (_self129.IsNullish) _self129 = GlobalV;
if (GtN(GetLen(InvokeC(fans_66, "filter", ref _mc147[14], Fn((V _arrowThis145, int _argc138, V q_144, V _a141, V _a142, V _a143, V[] _rest139) => {
IC[] _ic146 = _ic;
return GetC(q_144, "on", ref _ic146[44]);
}, 1, "", true))), lap_73)) {
return default;
}
f_137 = InvokeC(fans_66, "find", ref _mc147[15], Fn((V _arrowThis155, int _argc148, V q_154, V _a151, V _a152, V _a153, V[] _rest149) => {
IC[] _ic156 = _ic;
return (!(Truthy(GetC(q_154, "on", ref _ic156[45]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(f_137))) {
return default;
}
SetC(f_137, "on", ((V)(1D)), ref _ic157[46]);
SetC(f_137, "t0", t_136, ref _ic157[47]);
SetC(f_137, "re", V.Null, ref _ic157[48]);
InvokeC(GetC(f_137, "c", ref _ic157[49]), "hide", ref _mc147[16], (false ? V.True : V.False));
InvokeC(GetC(f_137, "c", ref _ic157[50]), "play", ref _mc147[17], ((V)("idle")));
return default;
}, 1, "fanIn", false);
plan_90 = Fn((V _self158, int _argc159, V _a161, V _a162, V _a163, V _a164, V[] _rest160) => {
MC[] _mc167 = _mc;
IC[] _ic166 = _ic;
double r_165 = 0;
if (_self158.IsNullish) _self158 = GlobalV;
Call(fanIn_69, V.Undef, tNow_79);
stone_84 = (Lt(((V)(lap_73)), GetLen(STONES_88)) ? GetIdx(STONES_88, lap_73) : GetIdx(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(4D))), System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic166[51]), "random", ref _mc167[18])) * 4D))));
moves_76 = Arr();
r_165 = (-1D);
while ((r_165 < 7D)) {
double nx_168 = 0;
V a_169 = default;
nx_168 = (r_165 + 1D);
a_169 = V.Undef;
if (SEqN(stone_84, nx_168)) {
nx_168++;
a_169 = ((V)("leap"));
} else {
a_169 = ((V)((SEqN(GetLen(GetIdx(ROWS_24, nx_168)), 2D) ? "split" : "hop")));
}
PushC(moves_76, ref _mc167[19], Lit(ref _sh[5], _ln[5], ((V)(nx_168)), a_169, ((V)(0D)), ((V)(0D))));
r_165 = nx_168;
}
beat_74 = Max(420D, (950D * Pow(0.87, lap_73)));
t0_78 = Add(tNow_79, ((V)((beat_74 * 2D))));
InvokeC(moves_76, "forEach", ref _mc167[20], Fn((V _arrowThis178, int _argc170, V m_176, V i_177, V _a174, V _a175, V[] _rest171) => {
IC[] _ic179 = _ic;
return SetC(m_176, "due", Add(t0_78, ((V)((beat_74 * ToNum(i_177))))), ref _ic179[52]);
}, 2, "", true));
mi_77 = 0D;
Call(drawStone_91, V.Undef);
InvokeC(ctx_42, "hearts", ref _mc167[21], ((V)(hearts_75)));
InvokeC(ctx_42, "timer", ref _mc167[22], ((V)(ToStrS(((V)(lap_73))))), ((V)("hop")));
return default;
}, 0, "plan", false);
drawStone_91 = Fn((V _self180, int _argc181, V _a183, V _a184, V _a185, V _a186, V[] _rest182) => {
IC[] _ic190 = _ic;
V c_187 = default;
Tup s_188 = default;
double k_189 = 0;
if (_self180.IsNullish) _self180 = GlobalV;
SetC(stoneG_56, "innerHTML", ((V)("")), ref _ic190[53]);
c_187 = GetI(GetK(cells_55, stone_84), 0);
s_188 = CallT(P_47, V.Undef, GetC(c_187, "x", ref _ic190[54]), ((V)(0D)), GetC(c_187, "z", ref _ic190[55]));
k_189 = (ToNum(s_188.Get(2)) / 245.7);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[6], _ln[6], Call(r2_21, V.Undef, s_188.Get(0)), Call(r2_21, V.Undef, Add(s_188.Get(1), ((V)((2D * k_189))))), Call(r2_21, V.Undef, ((V)((11D * k_189)))), Call(r2_21, V.Undef, ((V)((4.2 * k_189)))), ((V)("#6f7480"))), stoneG_56);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[7], _ln[7], Call(r2_21, V.Undef, s_188.Get(0)), Call(r2_21, V.Undef, s_188.Get(1)), Call(r2_21, V.Undef, ((V)((10D * k_189)))), Call(r2_21, V.Undef, ((V)((4.6 * k_189)))), ((V)("#9aa0ab"))), stoneG_56);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[8], _ln[8], Call(r2_21, V.Undef, ((V)((ToNum(s_188.Get(0)) - (3D * k_189))))), Call(r2_21, V.Undef, ((V)((ToNum(s_188.Get(1)) - (1.4 * k_189))))), Call(r2_21, V.Undef, ((V)((4D * k_189)))), Call(r2_21, V.Undef, ((V)((1.6 * k_189)))), ((V)("#c9ced6"))), stoneG_56);
return default;
}, 0, "drawStone", false);
judge_92 = Fn((V _self191, int _argc192, V m_198, V act_199, V dt_200, V _a197, V[] _rest193) => {
MC[] _mc207 = _mc;
IC[] _ic206 = _ic;
V ok_201 = default;
double a_202 = 0;
V txt_203 = default;
V col_204 = default;
double pts_205 = 0;
if (_self191.IsNullish) _self191 = GlobalV;
SetC(m_198, "done", ((V)(1D)), ref _ic206[56]);
mi_77++;
ok_201 = (SEq(act_199, GetC(m_198, "act", ref _ic206[57])) ? V.True : V.False);
a_202 = System.Math.Abs(ToNum(dt_200));
txt_203 = V.Undef;
col_204 = V.Undef;
pts_205 = 0D;
if (!(Truthy(ok_201))) {
txt_203 = ((V)((Truthy(act_199) ? "Oops!" : "Miss!")));
col_204 = ((V)("#ff7a8a"));
hearts_75--;
combo_85 = 0D;
stumbles_86 = 1D;
InvokeC(SFX_22, "miss", ref _mc207[23]);
} else {
if (Lt(((V)(a_202)), GetC(Call(WIN_89, V.Undef), "pf", ref _ic206[58]))) {
txt_203 = ((V)("Perfect!"));
col_204 = ((V)("#ffe36e"));
pts_205 = 30D;
perfect_87++;
} else {
if (Lt(((V)(a_202)), GetC(Call(WIN_89, V.Undef), "gd", ref _ic206[59]))) {
txt_203 = ((V)("Good"));
col_204 = ((V)("#8fe0ff"));
pts_205 = 15D;
} else {
txt_203 = ((V)("OK"));
col_204 = ((V)("#ffffff"));
pts_205 = 5D;
}
}
}
if (Truthy(ok_201)) {
combo_85++;
pts_205 = (pts_205 + Min(20D, (System.Math.Floor((combo_85 / 4D)) * 5D)));
InvokeC(SFX_22, "pop", ref _mc207[24]);
}
Call(react_67, V.Undef, ((V)((Truthy(ok_201) ? "cheer" : "gulp"))), tNow_79);
if (NumTruthy(pts_205)) {
InvokeC(ctx_42, "add", ref _mc207[25], ((V)(pts_205)));
}
InvokeC(ctx_42, "toast", ref _mc207[26], ((V)(JsStrBuf.Begin().V(txt_203).S((Truthy((ok_201 is var _t208 && !Truthy(_t208) ? _t208 : ((combo_85 >= 8D) ? V.True : V.False))) ? JsStrBuf.Begin().S(" x").N(combo_85).End() : "")).End())), ((V)(JX_61)), ((V)(JY_62)), col_204);
InvokeC(ctx_42, "hearts", ref _mc207[27], ((V)(Max(0D, hearts_75))));
hopA_81 = Lit(ref _sh[9], _ln[9], GetC(cur_80, "z", ref _ic206[60]), GetC(GetI(GetK(cells_55, GetC(m_198, "row", ref _ic206[61])), 0), "z", ref _ic206[62]), GetC(m_198, "row", ref _ic206[63]), GetC(m_198, "act", ref _ic206[64]), tNow_79, ((V)((Min(420D, (beat_74 * 0.7)) * (SEqS(GetC(m_198, "act", ref _ic206[65]), "leap") ? 1.2 : 1D)))), (!(Truthy(ok_201)) ? V.True : V.False));
SetC(cur_80, "row", GetC(m_198, "row", ref _ic206[66]), ref _ic206[67]);
if ((hearts_75 <= 0D)) {
phase_82.Set("over");
ph0_83 = tNow_79;
}
return default;
}, 3, "judge", false);
press_93 = Fn((V _self209, int _argc210, V k_216, V _a213, V _a214, V _a215, V[] _rest211) => {
MC[] _mc220 = _mc;
IC[] _ic219 = _ic;
V m_217 = default;
double dt_218 = 0;
if (_self209.IsNullish) _self209 = GlobalV;
if ((!(Truthy(GetC(ctx_42, "playing", ref _ic219[68]))) || !string.Equals(phase_82.Str, "run"))) {
return default;
}
m_217 = GetIdx(moves_76, mi_77);
if (!(Truthy(m_217))) {
return default;
}
dt_218 = (ToNum(tNow_79) - ToNum(GetC(m_217, "due", ref _ic219[69])));
if ((dt_218 < (-ToNum(GetC(Call(WIN_89, V.Undef), "late", ref _ic219[70]))))) {
InvokeC(SFX_22, "tap", ref _mc220[28]);
return default;
}
Call(judge_92, V.Undef, m_217, k_216, ((V)(dt_218)));
return default;
}, 1, "press", false);
{ V _t221 = ctx_42;
if (_t221.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t221));
{ V _t222 = Get(_t221, "bg");
bg_43 = _t222; }
{ V _t223 = Get(_t221, "fg");
fg_44 = _t223; }
{ V _t224 = Get(_t221, "W");
W_45 = _t224; }
{ V _t225 = Get(_t221, "H");
H_46 = _t225; } }
P_47 = InvokeC(YG_16, "cam", ref _mc226[29], ((V)(2D)), ((V)(2.2)), ((V)(95D)), ((V)(125D)));
Z0_48 = 0.35;
RL_49 = 0.5;
SW_50 = 0.5;
InvokeC(YG_16, "yard", ref _mc226[30], bg_43, Lit(ref _sh[10], _ln[10], ((V)(150D)), (false ? V.True : V.False)));
rowZ_51 = Fn((V _arrowThis234, int _argc227, V i_233, V _a230, V _a231, V _a232, V[] _rest228) => {
return ((V)((Z0_48 + (RL_49 * ToNum(Add(i_233, ((V)(0.5))))))));
}, 1, "", true);
quad_52 = Fn((V _arrowThis244, int _argc235, V pts_241, V a_242, V p_243, V _a240, V[] _rest236) => {
MC[] _mc254 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[11], _ln[11], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_241, "map", ref _mc254[31], Fn((V _arrowThis252, int _argc245, V q_251, V _a248, V _a249, V _a250, V[] _rest246) => {
Tup s_253 = default;
s_253 = CallT(P_47, V.Undef, GetI(q_251, 0), ((V)(0D)), GetI(q_251, 1));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_253.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_253.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc254[32], ((V)("L")))).S("Z").End()))), a_242), (p_243 is var _t255 && Truthy(_t255) ? _t255 : bg_43));
}, 3, "", true);
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.95))), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)(5.2))), Arr(((V)((-0.95))), ((V)(5.2)))), Lit(ref _sh[12], _ln[12], ((V)("#e8e1d5"))));
{
double z_256 = 0;
z_256 = (-0.4);
while (true) {
if (!((z_256 < 5.2))) break;
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.86))), ((V)((z_256 + 0.012)))), Arr(((V)(0.86)), ((V)((z_256 + 0.012)))), Arr(((V)(0.86)), ((V)((z_256 + 0.026)))), Arr(((V)((-0.86))), ((V)((z_256 + 0.026))))), Lit(ref _sh[13], _ln[13], ((V)("#faf6ef"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.86))), ((V)(z_256))), Arr(((V)(0.86)), ((V)(z_256))), Arr(((V)(0.86)), ((V)((z_256 + 0.012)))), Arr(((V)((-0.86))), ((V)((z_256 + 0.012))))), Lit(ref _sh[14], _ln[14], ((V)("#9f9483"))));
z_256 = (z_256 + 0.6);
}
}
{
V rnd_258 = default;
JsStrBuf d_259 = null;
JsStrBuf e_260 = null;
rnd_258 = InvokeC(GetC(YG_16, "ST", ref _ic261[71]), "rnd", ref _mc226[33], ((V)(31D)));
d_259 = JsStrBuf.Local("");
e_260 = JsStrBuf.Local("");
{
double i_262 = 0;
i_262 = 0D;
while (true) {
if (!((i_262 < 90D))) break;
Tup s_264 = default;
V r_265 = default;
s_264 = CallT(P_47, V.Undef, ((V)(((-0.84) + (ToNum(Call(rnd_258, V.Undef)) * 1.68)))), ((V)(0D)), ((V)(((-0.3) + (ToNum(Call(rnd_258, V.Undef)) * 5.4)))));
r_265 = Call(r2_21, V.Undef, ((V)((((0.6 + (ToNum(Call(rnd_258, V.Undef)) * 0.8)) * ToNum(s_264.Get(2))) / 245.7))));
if (NumTruthy((i_262 % 3D))) {
d_259.V(InvokeC(GetC(YG_16, "ST", ref _ic261[72]), "C", ref _mc226[34], s_264.Get(0), s_264.Get(1), r_265));
} else {
e_260.V(InvokeC(GetC(YG_16, "ST", ref _ic261[73]), "C", ref _mc226[35], s_264.Get(0), s_264.Get(1), r_265));
}
i_262++;
}
}
InvokeC(GetC(YG_16, "ST", ref _ic261[74]), "P", ref _mc226[36], bg_43, ((V)(d_259.Str)), ((V)("#cbc1b0")));
InvokeC(GetC(YG_16, "ST", ref _ic261[75]), "P", ref _mc226[37], bg_43, ((V)(e_260.Str)), ((V)("#fbf8f2")));
}
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc226[38], Fn((V _arrowThis273, int _argc266, V sd_272, V _a269, V _a270, V _a271, V[] _rest267) => {
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_272) * 0.86))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_272) * 0.95))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_272) * 0.95))), ((V)(5.2))), Arr(((V)((ToNum(sd_272) * 0.86))), ((V)(5.2)))), Lit(ref _sh[15], _ln[15], ((V)("#f8f4ec"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_272) * 0.855))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_272) * 0.875))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_272) * 0.875))), ((V)(5.2))), Arr(((V)((ToNum(sd_272) * 0.855))), ((V)(5.2)))), Lit(ref _sh[16], _ln[16], ((V)("#c3b8a5"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_272) * 0.945))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_272) * 0.965))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_272) * 0.965))), ((V)(5.2))), Arr(((V)((ToNum(sd_272) * 0.945))), ((V)(5.2)))), Lit(ref _sh[17], _ln[17], ((V)("#7d7262"))));
return default;
}, 1, "", true));
court_53 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
chalk_54 = Lit(ref _sh[18], _ln[18], ((V)("none")), ((V)("#ffffff")), ((V)(2.2)), ((V)("round")), ((V)(0.92)));
cells_55 = Arr();
InvokeC(ROWS_24, "forEach", ref _mc226[43], Fn((V _arrowThis282, int _argc274, V r_280, V i_281, V _a278, V _a279, V[] _rest275) => {
MC[] _mc291 = _mc;
double z0_283 = 0;
double z1_284 = 0;
z0_283 = (Z0_48 + (RL_49 * ToNum(i_281)));
z1_284 = (z0_283 + RL_49);
if (SEqS(GetI(r_280, 0), "HOME")) {
JsStrBuf d_285 = null;
double n_286 = 0;
d_285 = JsStrBuf.Local("");
n_286 = 20D;
{
double k_287 = 0;
k_287 = 0D;
while (true) {
if (!((k_287 <= n_286))) break;
double a_289 = 0;
Tup s_290 = default;
a_289 = ((System.Math.PI * k_287) / n_286);
s_290 = CallT(P_47, V.Undef, ((V)((((-FdLibm.Cos(a_289)) * SW_50) * 0.9))), ((V)(0D)), ((V)((z0_283 + ((FdLibm.Sin(a_289) * RL_49) * 1.3)))));
d_285.S((NumTruthy(k_287) ? "L" : "M")).V(Call(r2_21, V.Undef, s_290.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_290.Get(1)));
k_287++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[19], _ln[19], ((V)(string.Concat(d_285.Str, "Z"))), GetK(COL_25, i_281), ((V)(0.75))), court_53);
Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[20], _ln[20], ((V)(string.Concat(d_285.Str, "Z")))), chalk_54), court_53);
PushC(cells_55, ref _mc291[39], Arr(Lit(ref _sh[21], _ln[21], ((V)(0D)), ((V)((z0_283 + (RL_49 * 0.55)))))));
} else {
V xs_292 = default;
xs_292 = (SEqN(GetLen(r_280), 2D) ? Arr(Arr(((V)((-SW_50))), ((V)(0D))), Arr(((V)(0D)), ((V)(SW_50)))) : Arr(Arr(((V)(((-SW_50) / 2D))), ((V)((SW_50 / 2D))))));
PushC(cells_55, ref _mc291[41], InvokeC(xs_292, "map", ref _mc291[40], Fn((V _arrowThis304, int _argc293, V _a295, V _a296, V _a297, V _a298, V[] _rest294) => {
V a_301 = default;
V b_303 = default;
{ V _t299 = ListOf(_a295);
{ V _t300 = GetIdx(_t299, 0D);
a_301 = _t300; }
{ V _t302 = GetIdx(_t299, 1D);
b_303 = _t302; }
}
Call(quad_52, V.Undef, Arr(Arr(a_301, ((V)(z0_283))), Arr(b_303, ((V)(z0_283))), Arr(b_303, ((V)(z1_284))), Arr(a_301, ((V)(z1_284)))), Lit(ref _sh[22], _ln[22], GetK(COL_25, i_281), ((V)(0.75))), court_53);
Call(quad_52, V.Undef, Arr(Arr(a_301, ((V)(z0_283))), Arr(b_303, ((V)(z0_283))), Arr(b_303, ((V)(z1_284))), Arr(a_301, ((V)(z1_284)))), chalk_54, court_53);
return Lit(ref _sh[23], _ln[23], ((V)((ToNum(Add(a_301, b_303)) / 2D))), ((V)(((z0_283 + z1_284) / 2D))));
return default;
}, 1, "", true)));
}
InvokeC(r_280, "forEach", ref _mc291[42], Fn((V _arrowThis313, int _argc305, V lb_311, V j_312, V _a309, V _a310, V[] _rest306) => {
IC[] _ic318 = _ic;
V c_314 = default;
Tup s_315 = default;
double k_316 = 0;
c_314 = (GetK(GetK(cells_55, i_281), j_312) is var _t317 && Truthy(_t317) ? _t317 : GetI(GetK(cells_55, i_281), 0));
s_315 = CallT(P_47, V.Undef, GetC(c_314, "x", ref _ic318[76]), ((V)(0D)), GetC(c_314, "z", ref _ic318[77]));
k_316 = (ToNum(s_315.Get(2)) / 245.7);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[24], _ln[24], ((V)(0D)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, s_315.Get(0))).S(" ").V(Call(r2_21, V.Undef, Add(s_315.Get(1), ((V)((6D * k_316)))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_316 * 1.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((k_316 * 0.62))))).S(")").End())), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)((SEqS(lb_311, "HOME") ? 20D : 30D))), ((V)("#ffffff")), ((V)(0.9))), court_53), "textContent", lb_311, ref _ic318[78]);
return default;
}, 2, "", true));
return default;
}, 2, "", true));
{
double i_319 = 0;
i_319 = 0D;
while (true) {
if (!((i_319 < 8D))) break;
Tup s_321 = default;
s_321 = CallT(P_47, V.Undef, ((V)(((NumTruthy((i_319 % 2D)) ? 1D : (-1D)) * (0.62 + ((i_319 * 0.07) % 0.2))))), ((V)(0D)), ((V)((0.5 + (i_319 * 0.55)))));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[25], _ln[25], Call(r2_21, V.Undef, s_321.Get(0)), Call(r2_21, V.Undef, s_321.Get(1)), Call(r2_21, V.Undef, ((V)(((9D * ToNum(s_321.Get(2))) / 245.7)))), Call(r2_21, V.Undef, ((V)(((3D * ToNum(s_321.Get(2))) / 245.7)))), GetIdx(COL_25, i_319), ((V)(0.4))), court_53);
i_319++;
}
}
{
Tup s_322 = default;
s_322 = CallT(P_47, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(0.15)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[26], _ln[26], Call(r2_21, V.Undef, ((V)((ToNum(s_322.Get(0)) - 9D)))), Call(r2_21, V.Undef, ((V)((ToNum(s_322.Get(1)) - 3D)))), ((V)(18D)), ((V)(6D)), ((V)(3D)), ((V)("#ff8fc8")), ((V)(JsStrBuf.Begin().S("rotate(-20 ").V(Call(r2_21, V.Undef, s_322.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_322.Get(1))).S(")").End()))), court_53);
}
stoneG_56 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
ringG_57 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
shG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
tipG_59 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_44);
CS_60 = 1.25;
JX_61 = (ToNum(W_45) * 0.22);
JY_62 = (ToNum(H_46) * 0.6);
me_63 = InvokeC(ctx_42, "creature", ref _mc226[44], GetC(ctx_42, "playerKey", ref _ic261[79]), Lit(ref _sh[27], _ln[27], ((V)(180D))));
meSh_64 = Invoke(YG_16, "shadow", shG_58, ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(0.2)));
FAN_65 = Arr(Arr(((V)((-1D))), ((V)(0.9)), ((V)(1.35))), Arr(((V)(1D)), ((V)(1.45)), ((V)(1.4))), Arr(((V)((-1D))), ((V)(2.7)), ((V)(2.6))), Arr(((V)(1D)), ((V)(3.3)), ((V)(2.75))), Arr(((V)((-1D))), ((V)(4.3)), ((V)(1.45))), Arr(((V)(1D)), ((V)(4.9)), ((V)(1.55))));
fans_66 = Arr();
{
V ks_323 = default;
ks_323 = InvokeC(ctx_42, "opponent", ref _mc226[45], GetLen(FAN_65));
ks_323 = (ks_323.IsArr ? ks_323 : Arr(ks_323));
InvokeC(FAN_65, "forEach", ref _mc226[49], Fn((V _arrowThis338, int _argc324, V _a326, V i_330, V _a328, V _a329, V[] _rest325) => {
MC[] _mc341 = _mc;
V k_339 = default;
V c_340 = default;
V sd_333 = default;
V z_335 = default;
V ox_337 = default;
{ V _t331 = ListOf(_a326);
{ V _t332 = GetIdx(_t331, 0D);
sd_333 = _t332; }
{ V _t334 = GetIdx(_t331, 1D);
z_335 = _t334; }
{ V _t336 = GetIdx(_t331, 2D);
ox_337 = _t336; }
}
k_339 = GetIdx(ks_323, (ToNum(i_330) % Max(1D, ToNum(GetLen(ks_323)))));
if (!(Truthy(k_339))) {
return default;
}
c_340 = InvokeC(ctx_42, "creature", ref _mc341[46], k_339, Lit(ref _sh[28], _ln[28], ((V)((LtN(sd_333, 0D) ? 62D : (-62D))))));
InvokeC(c_340, "hide", ref _mc341[47], (true ? V.True : V.False));
PushC(fans_66, ref _mc341[48], Lit(ref _sh[29], _ln[29], c_340, sd_333, ((V)((ToNum(sd_333) * ToNum(ox_337)))), z_335, ((V)((ToNum(sd_333) * 3.4))), ((V)(0D)), ((V)(0D)), ((V)((LtN(sd_333, 0D) ? 62D : (-62D)))), V.Null, Invoke(YG_16, "shadow", shG_58, ((V)((-99D))), ((V)((-99D))), ((V)(0D)), ((V)(0.18)))));
return default;
}, 2, "", true));
}
react_67 = Fn((V _arrowThis350, int _argc342, V kind_348, V t_349, V _a346, V _a347, V[] _rest343) => {
MC[] _mc362 = _mc;
return InvokeC(fans_66, "forEach", ref _mc362[51], Fn((V _arrowThis359, int _argc351, V f_357, V i_358, V _a355, V _a356, V[] _rest352) => {
MC[] _mc361 = _mc;
IC[] _ic360 = _ic;
if (Truthy(GetC(f_357, "on", ref _ic360[80]))) {
SetC(f_357, "re", Lit(ref _sh[30], _ln[30], kind_348, Add(Add(t_349, ((V)((ToNum(i_358) * 45D)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic360[81]), "random", ref _mc361[50])) * 60D))))), ref _ic360[82]);
}
return default;
}, 2, "", true));
}, 2, "", true);
bar_70 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[31], _ln[31], ((V)("position:absolute;left:auto;right:2.5%;width:40%;bottom:4%;display:flex;gap:3%;justify-content:center;pointer-events:none;z-index:6;"))), InvokeC(GetC(GetC(ctx_42, "crl", ref _ic261[83]), "parentNode", ref _ic261[84]), "querySelector", ref _mc226[52], ((V)(".yg-hud"))));
btn_71 = NewObj(0).V;
InvokeC(ctx_42, "hint", ref _mc226[53], ((V)("")));
InvokeC(Object_keys(ACT_26), "forEach", ref _mc226[57], Fn((V _arrowThis370, int _argc363, V k_369, V _a366, V _a367, V _a368, V[] _rest364) => {
MC[] _mc400 = _mc;
IC[] _ic373 = _ic;
V b_371 = default;
V ic_372 = default;
b_371 = Call(D_18, V.Undef, ((V)("button")), Lit(ref _sh[32], _ln[32], GetC(GetK(ACT_26, k_369), "t", ref _ic373[85]), ((V)(JsStrBuf.Begin().S("pointer-events:auto;flex:1;max-width:30%;aspect-ratio:1.65;border:0;border-radius:22%;background:#ffffff;color:").V(GetC(GetK(ACT_26, k_369), "c", ref _ic373[86])).S(";font:700 clamp(12px,4.6cqw,20px)/1 Fredoka,sans-serif;box-shadow:0 1.2cqw 0 ").V(GetC(GetK(ACT_26, k_369), "c", ref _ic373[87])).S(";cursor:pointer;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:4%;touch-action:none;").End()))), bar_70);
ic_372 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[33], _ln[33], ((V)("width:46%;height:46%;"))), b_371);
SetC(ic_372, "innerHTML", ((V)((SEqS(k_369, "hop") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"12\" cy=\"13\" rx=\"4.5\" ry=\"6.5\" fill=\"currentColor\"/><circle cx=\"9\" cy=\"4.5\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"12.5\" cy=\"3.6\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"15.6\" cy=\"4.8\" r=\"1.5\" fill=\"currentColor\"/></svg>" : (SEqS(k_369, "split") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"6.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><ellipse cx=\"17.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><circle cx=\"5\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"8\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"16\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"19\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/></svg>" : "<svg viewBox=\"0 0 24 24\"><path d=\"M3 19Q12 -2 21 19\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><path d=\"M17.5 16.5L21 19.5L22 15\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><ellipse cx=\"12\" cy=\"20\" rx=\"4\" ry=\"2\" fill=\"#8a8f99\"/></svg>")))), ref _ic373[88]);
Call(D_18, V.Undef, ((V)("div")), NewObj(0).V, b_371, GetC(GetK(ACT_26, k_369), "t", ref _ic373[89]));
InvokeC(b_371, "addEventListener", ref _mc400[56], ((V)("pointerdown")), Fn((V _arrowThis381, int _argc374, V e_380, V _a377, V _a378, V _a379, V[] _rest375) => {
MC[] _mc382 = _mc;
IC[] _ic383 = _ic;
InvokeC(e_380, "preventDefault", ref _mc382[54]);
InvokeC(e_380, "stopPropagation", ref _mc382[55]);
Call(press_93, V.Undef, k_369);
SetC(GetC(b_371, "style", ref _ic383[90]), "transform", ((V)("translateY(3px)")), ref _ic383[91]);
Call(GV("setTimeout", ref _ic383[96]), V.Undef, Fn((V _arrowThis398, int _argc392, V _a394, V _a395, V _a396, V _a397, V[] _rest393) => {
IC[] _ic399 = _ic;
return SetC(GetC(b_371, "style", ref _ic399[94]), "transform", ((V)("")), ref _ic399[95]);
}, 0, "", true), ((V)(90D)));
return default;
}, 1, "", true));
SetK(btn_71, k_369, b_371);
return default;
}, 1, "", true));
lastHop_72 = V.Null;
lap_73 = 0D;
beat_74 = 760D;
hearts_75 = 3D;
moves_76 = Arr();
mi_77 = 0D;
t0_78 = ((V)(0D));
tNow_79 = ((V)(0D));
cur_80 = Lit(ref _sh[34], _ln[34], ((V)(0.2)), ((V)((-1D))));
hopA_81 = V.Null;
phase_82 = new JsStrBuf("idle");
ph0_83 = ((V)(0D));
stone_84 = ((V)(0D));
combo_85 = 0D;
stumbles_86 = 0D;
perfect_87 = 0D;
STONES_88 = Arr(((V)(6D)), ((V)(4D)), ((V)(2D)), ((V)(1D)), ((V)(0D)));
WIN_89 = Fn((V _arrowThis407, int _argc401, V _a403, V _a404, V _a405, V _a406, V[] _rest402) => {
return Lit(ref _sh[35], _ln[35], ((V)(Max(70D, (110D - (8D * lap_73))))), ((V)(Max(130D, (200D - (12D * lap_73))))), ((V)(Max(200D, (280D - (15D * lap_73))))));
}, 0, "", true);
api_94 = NewObj(7).Put("start", Fn((V _self408, int _argc409, V _a411, V _a412, V _a413, V _a414, V[] _rest410) => {
MC[] _mc426 = _mc;
IC[] _ic415 = _ic;
if (_self408.IsNullish) _self408 = GlobalV;
SetC(api_94, "_sad", SetC(api_94, "_sob", SetC(api_94, "_fin", ((V)(0D)), ref _ic415[97]), ref _ic415[98]), ref _ic415[99]);
InvokeC(fans_66, "forEach", ref _mc426[60], Fn((V _arrowThis423, int _argc416, V f_422, V _a419, V _a420, V _a421, V[] _rest417) => {
MC[] _mc425 = _mc;
IC[] _ic424 = _ic;
SetC(f_422, "on", ((V)(0D)), ref _ic424[100]);
SetC(f_422, "re", V.Null, ref _ic424[101]);
InvokeC(GetC(f_422, "c", ref _ic424[102]), "hide", ref _mc425[58], (true ? V.True : V.False));
InvokeC(GetC(f_422, "sh", ref _ic424[103]), "setAttribute", ref _mc425[59], ((V)("cx")), ((V)((-99D))));
return default;
}, 1, "", true));
lap_73 = 0D;
hearts_75 = 3D;
combo_85 = 0D;
perfect_87 = 0D;
cur_80 = Lit(ref _sh[36], _ln[36], ((V)(0.2)), ((V)((-1D))));
hopA_81 = V.Null;
phase_82.Set("run");
Call(plan_90, V.Undef);
InvokeC(me_63, "yaw", ref _mc426[61], ((V)(180D)));
return default;
}, 0, "start", false)).Put("key", Fn((V _self427, int _argc428, V k_434, V dn_435, V _a432, V _a433, V[] _rest429) => {
MC[] _mc439 = _mc;
IC[] _ic438 = _ic;
if (_self427.IsNullish) _self427 = GlobalV;
if (!(Truthy(dn_435))) {
return default;
}
{
foreach (V _k436 in ForInKeys(ACT_26)) {
V a_437 = default;
a_437 = _k436;
if (Truthy(InvokeC(GetC(GetK(ACT_26, a_437), "k", ref _ic438[104]), "includes", ref _mc439[62], k_434))) {
Call(press_93, V.Undef, a_437);
return (true ? V.True : V.False);
}
}
}
return default;
}, 2, "key", false)).Put("down", Fn((V _self440, int _argc441, V _a443, V _a444, V _a445, V _a446, V[] _rest442) => {
if (_self440.IsNullish) _self440 = GlobalV;

return default;
}, 0, "down", false)).Put("_press", press_93).Put("_state", Fn((V _arrowThis453, int _argc447, V _a449, V _a450, V _a451, V _a452, V[] _rest448) => {
IC[] _ic454 = _ic;
return Lit(ref _sh[37], _ln[37], ((V)(lap_73)), ((V)(hearts_75)), ((V)(mi_77)), ((V)(phase_82.Str)), (GetIdx(moves_76, mi_77) is var _t455 && !Truthy(_t455) ? _t455 : ((V)(Round((ToNum(GetC(GetIdx(moves_76, mi_77), "due", ref _ic454[105])) - ToNum(tNow_79)))))), (GetIdx(moves_76, mi_77) is var _t456 && !Truthy(_t456) ? _t456 : GetC(GetIdx(moves_76, mi_77), "act", ref _ic454[106])));
}, 0, "_state", true)).Put("celebrate", Fn((V _self457, int _argc458, V st_464, V _a461, V _a462, V _a463, V[] _rest459) => {
MC[] _mc465 = _mc;
if (_self457.IsNullish) _self457 = GlobalV;
InvokeC(me_63, "yaw", ref _mc465[63], ((V)(0D)));
InvokeC(me_63, "play", ref _mc465[64], ((V)((GeN(st_464, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self466, int _argc467, V dt_473, V t_474, V _a471, V _a472, V[] _rest468) => {
MC[] _mc485 = _mc;
IC[] _ic483 = _ic;
V z_475 = default;
double lift_476 = 0;
V E_477 = default;
Tup s_478 = default;
Tup g_479 = default;
V m_480 = default;
if (_self466.IsNullish) _self466 = GlobalV;
tNow_79 = t_474;
if (string.Equals(phase_82.Str, "run")) {
V m_481 = default;
double bi_482 = 0;
m_481 = GetIdx(moves_76, mi_77);
if (Truthy((m_481 is var _t484 && !Truthy(_t484) ? _t484 : (Gt(t_474, Add(GetC(m_481, "due", ref _ic483[107]), GetC(Call(WIN_89, V.Undef), "late", ref _ic483[108]))) ? V.True : V.False)))) {
Call(judge_92, V.Undef, m_481, V.Null, ((V)(999D)));
}
bi_482 = System.Math.Floor(((ToNum(t_474) - ToNum(t0_78)) / beat_74));
if ((!SEqN(GetC(api_94, "_bi", ref _ic483[109]), bi_482) && (bi_482 >= (-2D)))) {
SetC(api_94, "_bi", ((V)(bi_482)), ref _ic483[110]);
if ((bi_482 < 0D)) {
InvokeC(SFX_22, "tick", ref _mc485[65]);
}
}
if ((Ge(((V)(mi_77)), GetLen(moves_76)) && !(Truthy(hopA_81)))) {
phase_82.Set("lap");
ph0_83 = t_474;
lap_73++;
Call(react_67, V.Undef, ((V)("lap")), t_474);
InvokeC(ctx_42, "timer", ref _mc485[66], ((V)(ToStrS(((V)(lap_73))))), ((V)("hop")));
InvokeC(ctx_42, "add", ref _mc485[67], ((V)((50D + (lap_73 * 10D)))));
Invoke(ctx_42, "toast", ((V)(JsStrBuf.Begin().S("Lap ").N(lap_73).S("!").End())), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.36))), ((V)("#ffe36e")), (true ? V.True : V.False));
InvokeC(SFX_22, "score", ref _mc485[68]);
InvokeC(me_63, "yaw", ref _mc485[69], ((V)(0D)));
InvokeC(me_63, "play", ref _mc485[70], ((V)("happy")));
}
}
if (string.Equals(phase_82.Str, "lap")) {
double u_486 = 0;
u_486 = ((ToNum(t_474) - ToNum(ph0_83)) / 1000D);
if (((u_486 > 1.2) && (u_486 < 1.95))) {
SetC(cur_80, "z", Call(lerp_20, V.Undef, GetC(GetI(GetI(cells_55, 7), 0), "z", ref _ic483[111]), ((V)(0.2)), InvokeC(YG_16, "SM", ref _mc485[71], ((V)(((u_486 - 1.2) / 0.75))))), ref _ic483[112]);
InvokeC(me_63, "yaw", ref _mc485[72], ((V)(0D)));
InvokeC(me_63, "walk", ref _mc485[73], ((V)((ToNum(dt_473) * 1.8))), ((V)(1D)), ((V)(0D)));
}
if ((u_486 >= 1.95)) {
InvokeC(me_63, "yaw", ref _mc485[74], ((V)(180D)));
InvokeC(me_63, "play", ref _mc485[75], ((V)("idle")));
SetC(cur_80, "z", ((V)(0.2)), ref _ic483[113]);
SetC(cur_80, "row", ((V)((-1D))), ref _ic483[114]);
phase_82.Set("run");
Call(plan_90, V.Undef);
InvokeC(ctx_42, "toast", ref _mc485[76], ((V)(((lap_73 < 6D) ? "Faster!" : "Keep going!"))), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.45))), ((V)("#ffffff")));
}
}
if ((string.Equals(phase_82.Str, "over") && (hearts_75 <= 0D))) {
double a_487 = 0;
a_487 = (ToNum(t_474) - ToNum(ph0_83));
if (((a_487 > 300D) && !(Truthy(GetC(api_94, "_sad", ref _ic483[115]))))) {
SetC(api_94, "_sad", ((V)(1D)), ref _ic483[116]);
InvokeC(me_63, "pose", ref _mc485[77], NewObj(0).V);
InvokeC(me_63, "yaw", ref _mc485[78], ((V)(0D)));
InvokeC(me_63, "play", ref _mc485[79], ((V)("cry")));
}
if (((a_487 > 900D) && !(Truthy(GetC(api_94, "_sob", ref _ic483[117]))))) {
SetC(api_94, "_sob", ((V)(1D)), ref _ic483[118]);
Call(react_67, V.Undef, ((V)("sob")), t_474);
}
if (((a_487 > 2600D) && !(Truthy(GetC(api_94, "_fin", ref _ic483[119]))))) {
SetC(api_94, "_fin", ((V)(1D)), ref _ic483[120]);
InvokeC(ctx_42, "finish", ref _mc485[80], Lit(ref _sh[38], _ln[38], ((V)(JsStrBuf.Begin().N(lap_73).S(" lap").S(((lap_73 == 1D) ? "" : "s")).S(" \u00b7 ").N(perfect_87).S(" perfect").End())), ((V)(200D)), ((V)(((lap_73 >= 6D) ? "Amazing!" : ((lap_73 >= 3D) ? "Great job!" : ((lap_73 >= 1D) ? "Nice!" : "Good try!")))))));
}
}
z_475 = GetC(cur_80, "z", ref _ic483[121]);
lift_476 = 0D;
E_477 = NewObj(0).V;
if (Truthy(hopA_81)) {
V u_488 = default;
double su_489 = 0;
double land_490 = 0;
double hh_491 = 0;
double sq_492 = 0;
u_488 = Call(cl_19, V.Undef, ((V)(((ToNum(t_474) - ToNum(GetC(hopA_81, "t0", ref _ic483[122]))) / ToNum(GetC(hopA_81, "dur", ref _ic483[123]))))), ((V)(0D)), ((V)(1D)));
su_489 = FdLibm.Sin((ToNum(u_488) * System.Math.PI));
land_490 = (GtN(u_488, 0.86) ? ((ToNum(u_488) - 0.86) / 0.14) : 0D);
z_475 = Call(lerp_20, V.Undef, GetC(hopA_81, "from", ref _ic483[124]), GetC(hopA_81, "to", ref _ic483[125]), InvokeC(YG_16, "SM", ref _mc485[81], u_488));
hh_491 = (SEqS(GetC(hopA_81, "act", ref _ic483[127]), "leap") ? 0.5 : (SEqS(GetC(hopA_81, "act", ref _ic483[126]), "split") ? 0.3 : 0.26));
lift_476 = (su_489 * hh_491);
sq_492 = (((-0.1) * su_489) + (0.14 * land_490));
E_477 = (SEqS(GetC(hopA_81, "act", ref _ic483[129]), "split") ? Lit(ref _sh[39], _ln[39], ((V)((40D + (70D * su_489)))), ((V)((40D + (70D * su_489)))), ((V)((0.75 * ToNum(Call(cl_19, V.Undef, ((V)(((ToNum(u_488) - 0.45) / 0.4))), ((V)(0D)), ((V)(1D))))))), ((V)((3D * su_489))), ((V)((3D * su_489))), ((V)(sq_492))) : (SEqS(GetC(hopA_81, "act", ref _ic483[128]), "leap") ? Lit(ref _sh[40], _ln[40], ((V)((40D + (110D * su_489)))), ((V)((40D + (110D * su_489)))), ((V)((9D * su_489))), ((V)((9D * su_489))), ((V)((10D * su_489))), ((V)((((-0.12) * su_489) + (0.16 * land_490))))) : Lit(ref _sh[41], _ln[41], ((V)((30D + (75D * su_489)))), ((V)((30D + (45D * su_489)))), ((V)((8D * su_489))), ((V)((1.5 * su_489))), ((V)((6D * su_489))), ((V)(sq_492)))));
if (Truthy(GetC(hopA_81, "bad", ref _ic483[130]))) {
Object_assign(E_477, Lit(ref _sh[42], _ln[42], ((V)(((FdLibm.Sin((ToNum(u_488) * 18D)) * 9D) * (1D - (ToNum(u_488) * 0.4))))), ((V)(((130D * su_489) + 20D))), ((V)(25D)), ((V)(1D)), ((V)(1D))));
}
if (GeN(u_488, 1D)) {
SetC(cur_80, "z", GetC(hopA_81, "to", ref _ic483[131]), ref _ic483[132]);
SetC(hopA_81, "landT", t_474, ref _ic483[133]);
lastHop_72 = hopA_81;
hopA_81 = V.Null;
}
} else {
if (string.Equals(phase_82.Str, "run")) {
V m_493 = default;
V pre_494 = default;
double bb_495 = 0;
double lt_496 = 0;
double ls_497 = 0;
m_493 = GetIdx(moves_76, mi_77);
pre_494 = (Truthy(m_493) ? Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_493, "due", ref _ic483[134])) - ToNum(t_474)) / beat_74)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
bb_495 = (((((ToNum(t_474) - ToNum(t0_78)) / beat_74) % 1D) + 1D) % 1D);
lt_496 = (Truthy(lastHop_72) ? (ToNum(t_474) - ToNum(GetC(lastHop_72, "landT", ref _ic483[135]))) : 999D);
ls_497 = ((lt_496 < 170D) ? (1D - (lt_496 / 170D)) : 0D);
E_477 = Lit(ref _sh[43], _ln[43], ((V)(((0.02 + ((0.08 * ToNum(pre_494)) * ToNum(pre_494))) + (0.12 * ls_497)))), ((V)(((2.5 * System.Math.Abs(FdLibm.Sin((bb_495 * System.Math.PI)))) * (1D - ToNum(pre_494))))), ((V)(((20D + (30D * ToNum(pre_494))) + (10D * FdLibm.Sin(((bb_495 * System.Math.PI) * 2D)))))), ((V)(((20D + (30D * ToNum(pre_494))) - (10D * FdLibm.Sin(((bb_495 * System.Math.PI) * 2D)))))), ((V)((4D * FdLibm.Sin(((bb_495 * System.Math.PI) * 2D))))));
if (Truthy(((lastHop_72 is var _t498 && !Truthy(_t498) ? _t498 : (SEqS(GetC(lastHop_72, "act", ref _ic483[136]), "split") ? V.True : V.False)) is var _t499 && !Truthy(_t499) ? _t499 : ((lt_496 < 260D) ? V.True : V.False)))) {
SetC(E_477, "sit", ((V)((0.75 * (1D - (lt_496 / 260D))))), ref _ic483[137]);
}
}
}
if ((string.Equals(phase_82.Str, "run") || string.Equals(phase_82.Str, "lap"))) {
InvokeC(me_63, "pose", ref _mc485[82], E_477);
}
if ((string.Equals(phase_82.Str, "lap") && ((ToNum(t_474) - ToNum(ph0_83)) < 1200D))) {
double j_500 = 0;
j_500 = ((ToNum(t_474) - ToNum(ph0_83)) / 1000D);
InvokeC(me_63, "pose", ref _mc485[83], Lit(ref _sh[44], _ln[44], ((V)((14D * System.Math.Abs(FdLibm.Sin(((j_500 * System.Math.PI) * 2.5)))))), ((V)(120D)), ((V)(120D)), ((V)(1D)), ((V)(1D))));
}
s_478 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(lift_476)), z_475);
g_479 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(0D)), z_475);
InvokeC(me_63, "set", ref _mc485[84], s_478.Get(0), s_478.Get(1), ((V)((CS_60 * ToNum(s_478.Get(2))))));
InvokeC(me_63, "depth", ref _mc485[85], ((V)(Round((40D - (ToNum(z_475) * 6D))))));
Call(fansStep_68, V.Undef, dt_473, t_474, z_475);
InvokeC(meSh_64, "setAttribute", ref _mc485[86], ((V)("cx")), Call(r2_21, V.Undef, g_479.Get(0)));
InvokeC(meSh_64, "setAttribute", ref _mc485[87], ((V)("cy")), Call(r2_21, V.Undef, g_479.Get(1)));
InvokeC(meSh_64, "setAttribute", ref _mc485[88], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((0.34 * ToNum(g_479.Get(2))) * (1D - lift_476))))));
InvokeC(meSh_64, "setAttribute", ref _mc485[89], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((0.09 * ToNum(g_479.Get(2))) * (1D - lift_476))))));
SetC(ringG_57, "innerHTML", ((V)("")), ref _ic483[138]);
SetC(tipG_59, "innerHTML", ((V)("")), ref _ic483[139]);
m_480 = ((string.Equals(phase_82.Str, "run") ? V.True : V.False) is var _t501 && !Truthy(_t501) ? _t501 : GetIdx(moves_76, mi_77));
if (Truthy(m_480)) {
V u_502 = default;
V A_503 = default;
V rad_504 = default;
V cs_505 = default;
V hx_506 = default;
double hy_507 = 0;
V op_508 = default;
V tip_509 = default;
u_502 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_480, "due", ref _ic483[140])) - ToNum(t_474)) / beat_74)))), ((V)(0D)), ((V)(1.2)));
A_503 = GetK(ACT_26, GetC(m_480, "act", ref _ic483[141]));
rad_504 = Call(lerp_20, V.Undef, ((V)(0.62)), ((V)(0.27)), ((V)(Min(1D, ToNum(u_502)))));
cs_505 = GetK(cells_55, GetC(m_480, "row", ref _ic483[142]));
InvokeC(cs_505, "forEach", ref _mc485[90], Fn((V _arrowThis517, int _argc510, V c_516, V _a513, V _a514, V _a515, V[] _rest511) => {
IC[] _ic523 = _ic;
JsStrBuf d_518 = null;
d_518 = JsStrBuf.Local("");
{
double i_519 = 0;
i_519 = 0D;
while (true) {
if (!((i_519 <= 28D))) break;
double a_521 = 0;
Tup q_522 = default;
a_521 = (((i_519 / 28D) * System.Math.PI) * 2D);
q_522 = CallT(P_47, V.Undef, Add(GetC(c_516, "x", ref _ic523[143]), ((V)(((FdLibm.Cos(a_521) * ToNum(rad_504)) * (SEqN(GetLen(cs_505), 2D) ? 0.55 : 1D))))), ((V)(0D)), Add(GetC(c_516, "z", ref _ic523[144]), ((V)(((FdLibm.Sin(a_521) * ToNum(rad_504)) * 0.8)))));
d_518.S((NumTruthy(i_519) ? "L" : "M")).V(Call(r2_21, V.Undef, q_522.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_522.Get(1)));
i_519++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[45], _ln[45], ((V)(string.Concat(d_518.Str, "Z"))), GetC(A_503, "c", ref _ic523[145]), ((V)((0.15 + (0.25 * ToNum(u_502))))), GetC(A_503, "c", ref _ic523[146]), ((V)(2.4)), Call(cl_19, V.Undef, ((V)((ToNum(u_502) * 2D))), ((V)(0D)), ((V)(1D)))), ringG_57);
return default;
}, 1, "", true));
hx_506 = s_478.Get(0);
hy_507 = ((ToNum(s_478.Get(1)) - ((CS_60 * ToNum(s_478.Get(2))) * 0.95)) - 26D);
op_508 = Call(cl_19, V.Undef, ((V)((ToNum(u_502) * 2.5))), ((V)(0D)), ((V)(1D)));
tip_509 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[46], _ln[46], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, hx_506)).S(" ").V(Call(r2_21, V.Undef, ((V)(hy_507)))).S(")").End())), Call(r2_21, V.Undef, op_508)), tipG_59);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[47], _ln[47], Call(r2_21, V.Undef, Call(lerp_20, V.Undef, ((V)(44D)), ((V)(19D)), ((V)(Min(1D, ToNum(u_502)))))), ((V)("none")), GetC(A_503, "c", ref _ic483[147]), Call(r2_21, V.Undef, Call(lerp_20, V.Undef, ((V)(2D)), ((V)(4D)), ((V)(Min(1D, ToNum(u_502)))))), ((V)(0.9))), tip_509);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[48], _ln[48], ((V)("M-6 16L0 24L6 16Z")), ((V)("#ffffff"))), tip_509);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[49], _ln[49], ((V)(18D)), ((V)("#ffffff")), GetC(A_503, "c", ref _ic483[148]), ((V)(3D))), tip_509);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[50], _ln[50], ((V)(5D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(11.5)), GetC(A_503, "c", ref _ic483[150])), tip_509), "textContent", GetC(A_503, "t", ref _ic483[149]), ref _ic483[151]);
InvokeC(Object_keys(btn_71), "forEach", ref _mc485[91], Fn((V _arrowThis531, int _argc524, V k_530, V _a527, V _a528, V _a529, V[] _rest525) => {
IC[] _ic532 = _ic;
SetC(GetC(GetK(btn_71, k_530), "style", ref _ic532[154]), "background", ((V)(((SEq(k_530, GetC(m_480, "act", ref _ic532[153])) && GtN(u_502, 0.5)) ? JsStrBuf.Begin().V(GetC(A_503, "c", ref _ic532[152])).S("22").End() : "#ffffff"))), ref _ic532[155]);
return default;
}, 1, "", true));
}
return default;
}, 2, "update", false)).V;
Call(plan_90, V.Undef);
return api_94;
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
