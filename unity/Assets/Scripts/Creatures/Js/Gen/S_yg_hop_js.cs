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
_ic = NewIC(161);
_mc = NewMC(95);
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
new string[] { "lap", "hearts", "mi", "phase", "due", "act", "fy" },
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
MC[] _mc553 = _mc;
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
InvokeC(YG_16, "add", ref _mc553[94], NewObj(11).Put("id", ((V)("hop"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Hopscotch"))).Put("item", ((V)("Hopscotch Court"))).Put("color", ((V)("#ff7fc0"))).Put("icon", ICON_23).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Pink = Hop \u00b7 Blue = Split \u00b7 Yellow = Leap over the stone"))).Put("how", Arr(((V)("Press the move as the ring closes on the next square.")), ((V)("Pink Hop for one square, blue Split for the double squares, yellow Leap over the stone.")), ((V)("Keys: \u2190 hop \u00b7 \u2193 split \u00b7 \u2191 leap. 3 hearts: how many laps can you go? The beat speeds up each lap.")))).Put("make", Fn((V _self35, int _argc36, V ctx_42, V _a39, V _a40, V _a41, V[] _rest37) => {
MC[] _mc227 = _mc;
IC[] _ic262 = _ic;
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
MC[] _mc129 = _mc;
if (_self95.IsNullish) _self95 = GlobalV;
InvokeC(fans_66, "forEach", ref _mc129[13], Fn((V _arrowThis112, int _argc105, V f_111, V _a108, V _a109, V _a110, V[] _rest106) => {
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
want_122 = (Truthy((GetC(f_111, "re", ref _ic118[14]) is var _t125 && !Truthy(_t125) ? _t125 : (SEqS(GetC(GetC(f_111, "re", ref _ic118[15]), "kind", ref _ic118[16]), "sob") ? V.True : V.False))) ? (Sign(a0_120) * 25D) : (Sign(a0_120) * ((aa_121 < 90D) ? (aa_121 * 0.72) : (180D - ((180D - aa_121) * 0.72)))));
OpSetC(f_111, "yaw", 0, ((V)(((((((want_122 - ToNum(GetC(f_111, "yaw", ref _ic118[17]))) % 360D) + 540D) % 360D) - 180D) * (1D - Pow(0.02, ToNum(dt_102)))))), ref _ic118[18]);
re_123 = GetC(f_111, "re", ref _ic118[19]);
a_124 = (Truthy(re_123) ? (ToNum(t_103) - ToNum(GetC(re_123, "t", ref _ic118[20]))) : (-1D));
if (Truthy((re_123 is var _t126 && !Truthy(_t126) ? _t126 : ((a_124 >= 0D) ? V.True : V.False)))) {
if ((SEqS(GetC(re_123, "kind", ref _ic118[21]), "cheer") || SEqS(GetC(re_123, "kind", ref _ic118[22]), "lap"))) {
double L_127 = 0;
double q_128 = 0;
L_127 = (SEqS(GetC(re_123, "kind", ref _ic118[23]), "lap") ? 1300D : 600D);
q_128 = (a_124 / L_127);
if ((q_128 < 1D)) {
E_117 = Lit(ref _sh[4], _ln[4], ((V)(((SEqS(GetC(re_123, "kind", ref _ic118[24]), "lap") ? 14D : 8D) * System.Math.Abs(FdLibm.Sin(((q_128 * System.Math.PI) * (SEqS(GetC(re_123, "kind", ref _ic118[25]), "lap") ? 3D : 1D))))))), ((V)(120D)), ((V)(120D)), ((V)(1D)), ((V)(1D)));
} else {
SetC(f_111, "re", V.Null, ref _ic118[26]);
}
} else {
if (SEqS(GetC(re_123, "kind", ref _ic118[27]), "gulp")) {
if (!(Truthy(GetC(re_123, "p", ref _ic118[28])))) {
SetC(re_123, "p", ((V)(1D)), ref _ic118[29]);
InvokeC(GetC(f_111, "c", ref _ic118[30]), "play", ref _mc119[2], ((V)("surprised")));
}
if ((a_124 > 1400D)) {
InvokeC(GetC(f_111, "c", ref _ic118[31]), "play", ref _mc119[3], ((V)("idle")));
SetC(f_111, "re", V.Null, ref _ic118[32]);
}
} else {
if (SEqS(GetC(re_123, "kind", ref _ic118[33]), "sob")) {
if (!(Truthy(GetC(re_123, "p", ref _ic118[34])))) {
SetC(re_123, "p", ((V)(1D)), ref _ic118[35]);
InvokeC(GetC(f_111, "c", ref _ic118[36]), "play", ref _mc119[4], ((V)("sob")));
}
}
}
}
}
}
InvokeC(GetC(f_111, "c", ref _ic118[38]), "yaw", ref _mc119[5], ((V)((((ToNum(GetC(f_111, "yaw", ref _ic118[37])) % 360D) + 360D) % 360D))));
InvokeC(GetC(f_111, "c", ref _ic118[39]), "pose", ref _mc119[6], E_117);
InvokeC(GetC(f_111, "c", ref _ic118[40]), "set", ref _mc119[7], g_115.Get(0), g_115.Get(1), ((V)((1.05 * ToNum(g_115.Get(2))))));
InvokeC(GetC(f_111, "c", ref _ic118[42]), "depth", ref _mc119[8], ((V)(Round((40D - (ToNum(GetC(f_111, "z", ref _ic118[41])) * 6D))))));
InvokeC(GetC(f_111, "sh", ref _ic118[43]), "setAttribute", ref _mc119[9], ((V)("cx")), Call(r2_21, V.Undef, g_115.Get(0)));
InvokeC(GetC(f_111, "sh", ref _ic118[44]), "setAttribute", ref _mc119[10], ((V)("cy")), Call(r2_21, V.Undef, g_115.Get(1)));
InvokeC(GetC(f_111, "sh", ref _ic118[45]), "setAttribute", ref _mc119[11], ((V)("rx")), Call(r2_21, V.Undef, ((V)((0.3 * ToNum(g_115.Get(2)))))));
InvokeC(GetC(f_111, "sh", ref _ic118[46]), "setAttribute", ref _mc119[12], ((V)("ry")), Call(r2_21, V.Undef, ((V)((0.08 * ToNum(g_115.Get(2)))))));
return default;
}, 1, "", true));
return default;
}, 3, "fansStep", false);
fanIn_69 = Fn((V _self130, int _argc131, V t_137, V _a134, V _a135, V _a136, V[] _rest132) => {
MC[] _mc148 = _mc;
IC[] _ic158 = _ic;
V f_138 = default;
if (_self130.IsNullish) _self130 = GlobalV;
if (GtN(GetLen(InvokeC(fans_66, "filter", ref _mc148[14], Fn((V _arrowThis146, int _argc139, V q_145, V _a142, V _a143, V _a144, V[] _rest140) => {
IC[] _ic147 = _ic;
return GetC(q_145, "on", ref _ic147[47]);
}, 1, "", true))), lap_73)) {
return default;
}
f_138 = InvokeC(fans_66, "find", ref _mc148[15], Fn((V _arrowThis156, int _argc149, V q_155, V _a152, V _a153, V _a154, V[] _rest150) => {
IC[] _ic157 = _ic;
return (!(Truthy(GetC(q_155, "on", ref _ic157[48]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(f_138))) {
return default;
}
SetC(f_138, "on", ((V)(1D)), ref _ic158[49]);
SetC(f_138, "t0", t_137, ref _ic158[50]);
SetC(f_138, "re", V.Null, ref _ic158[51]);
InvokeC(GetC(f_138, "c", ref _ic158[52]), "hide", ref _mc148[16], (false ? V.True : V.False));
InvokeC(GetC(f_138, "c", ref _ic158[53]), "play", ref _mc148[17], ((V)("idle")));
return default;
}, 1, "fanIn", false);
plan_90 = Fn((V _self159, int _argc160, V _a162, V _a163, V _a164, V _a165, V[] _rest161) => {
MC[] _mc168 = _mc;
IC[] _ic167 = _ic;
double r_166 = 0;
if (_self159.IsNullish) _self159 = GlobalV;
Call(fanIn_69, V.Undef, tNow_79);
stone_84 = (Lt(((V)(lap_73)), GetLen(STONES_88)) ? GetIdx(STONES_88, lap_73) : GetIdx(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(4D))), System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic167[54]), "random", ref _mc168[18])) * 4D))));
moves_76 = Arr();
r_166 = (-1D);
while ((r_166 < 7D)) {
double nx_169 = 0;
V a_170 = default;
nx_169 = (r_166 + 1D);
a_170 = V.Undef;
if (SEqN(stone_84, nx_169)) {
nx_169++;
a_170 = ((V)("leap"));
} else {
a_170 = ((V)((SEqN(GetLen(GetIdx(ROWS_24, nx_169)), 2D) ? "split" : "hop")));
}
PushC(moves_76, ref _mc168[19], Lit(ref _sh[5], _ln[5], ((V)(nx_169)), a_170, ((V)(0D)), ((V)(0D))));
r_166 = nx_169;
}
beat_74 = Max(420D, (950D * Pow(0.87, lap_73)));
t0_78 = Add(tNow_79, ((V)((beat_74 * 2D))));
InvokeC(moves_76, "forEach", ref _mc168[20], Fn((V _arrowThis179, int _argc171, V m_177, V i_178, V _a175, V _a176, V[] _rest172) => {
IC[] _ic180 = _ic;
return SetC(m_177, "due", Add(t0_78, ((V)((beat_74 * ToNum(i_178))))), ref _ic180[55]);
}, 2, "", true));
mi_77 = 0D;
Call(drawStone_91, V.Undef);
InvokeC(ctx_42, "hearts", ref _mc168[21], ((V)(hearts_75)));
InvokeC(ctx_42, "timer", ref _mc168[22], ((V)(ToStrS(((V)(lap_73))))), ((V)("hop")));
return default;
}, 0, "plan", false);
drawStone_91 = Fn((V _self181, int _argc182, V _a184, V _a185, V _a186, V _a187, V[] _rest183) => {
IC[] _ic191 = _ic;
V c_188 = default;
Tup s_189 = default;
double k_190 = 0;
if (_self181.IsNullish) _self181 = GlobalV;
SetC(stoneG_56, "innerHTML", ((V)("")), ref _ic191[56]);
c_188 = GetI(GetK(cells_55, stone_84), 0);
s_189 = CallT(P_47, V.Undef, GetC(c_188, "x", ref _ic191[57]), ((V)(0D)), GetC(c_188, "z", ref _ic191[58]));
k_190 = (ToNum(s_189.Get(2)) / 245.7);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[6], _ln[6], Call(r2_21, V.Undef, s_189.Get(0)), Call(r2_21, V.Undef, Add(s_189.Get(1), ((V)((2D * k_190))))), Call(r2_21, V.Undef, ((V)((11D * k_190)))), Call(r2_21, V.Undef, ((V)((4.2 * k_190)))), ((V)("#6f7480"))), stoneG_56);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[7], _ln[7], Call(r2_21, V.Undef, s_189.Get(0)), Call(r2_21, V.Undef, s_189.Get(1)), Call(r2_21, V.Undef, ((V)((10D * k_190)))), Call(r2_21, V.Undef, ((V)((4.6 * k_190)))), ((V)("#9aa0ab"))), stoneG_56);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[8], _ln[8], Call(r2_21, V.Undef, ((V)((ToNum(s_189.Get(0)) - (3D * k_190))))), Call(r2_21, V.Undef, ((V)((ToNum(s_189.Get(1)) - (1.4 * k_190))))), Call(r2_21, V.Undef, ((V)((4D * k_190)))), Call(r2_21, V.Undef, ((V)((1.6 * k_190)))), ((V)("#c9ced6"))), stoneG_56);
return default;
}, 0, "drawStone", false);
judge_92 = Fn((V _self192, int _argc193, V m_199, V act_200, V dt_201, V _a198, V[] _rest194) => {
MC[] _mc208 = _mc;
IC[] _ic207 = _ic;
V ok_202 = default;
double a_203 = 0;
V txt_204 = default;
V col_205 = default;
double pts_206 = 0;
if (_self192.IsNullish) _self192 = GlobalV;
SetC(m_199, "done", ((V)(1D)), ref _ic207[59]);
mi_77++;
ok_202 = (SEq(act_200, GetC(m_199, "act", ref _ic207[60])) ? V.True : V.False);
a_203 = System.Math.Abs(ToNum(dt_201));
txt_204 = V.Undef;
col_205 = V.Undef;
pts_206 = 0D;
if (!(Truthy(ok_202))) {
txt_204 = ((V)((Truthy(act_200) ? "Oops!" : "Miss!")));
col_205 = ((V)("#ff7a8a"));
hearts_75--;
combo_85 = 0D;
stumbles_86 = 1D;
InvokeC(SFX_22, "miss", ref _mc208[23]);
} else {
if (Lt(((V)(a_203)), GetC(Call(WIN_89, V.Undef), "pf", ref _ic207[61]))) {
txt_204 = ((V)("Perfect!"));
col_205 = ((V)("#ffe36e"));
pts_206 = 30D;
perfect_87++;
} else {
if (Lt(((V)(a_203)), GetC(Call(WIN_89, V.Undef), "gd", ref _ic207[62]))) {
txt_204 = ((V)("Good"));
col_205 = ((V)("#8fe0ff"));
pts_206 = 15D;
} else {
txt_204 = ((V)("OK"));
col_205 = ((V)("#ffffff"));
pts_206 = 5D;
}
}
}
if (Truthy(ok_202)) {
combo_85++;
pts_206 = (pts_206 + Min(20D, (System.Math.Floor((combo_85 / 4D)) * 5D)));
InvokeC(SFX_22, "pop", ref _mc208[24]);
}
Call(react_67, V.Undef, ((V)((Truthy(ok_202) ? "cheer" : "gulp"))), tNow_79);
if (NumTruthy(pts_206)) {
InvokeC(ctx_42, "add", ref _mc208[25], ((V)(pts_206)));
}
InvokeC(ctx_42, "toast", ref _mc208[26], ((V)(JsStrBuf.Begin().V(txt_204).S((Truthy((ok_202 is var _t209 && !Truthy(_t209) ? _t209 : ((combo_85 >= 8D) ? V.True : V.False))) ? JsStrBuf.Begin().S(" x").N(combo_85).End() : "")).End())), ((V)(JX_61)), ((V)(JY_62)), col_205);
InvokeC(ctx_42, "hearts", ref _mc208[27], ((V)(Max(0D, hearts_75))));
hopA_81 = Lit(ref _sh[9], _ln[9], GetC(cur_80, "z", ref _ic207[63]), GetC(GetI(GetK(cells_55, GetC(m_199, "row", ref _ic207[64])), 0), "z", ref _ic207[65]), GetC(m_199, "row", ref _ic207[66]), GetC(m_199, "act", ref _ic207[67]), tNow_79, ((V)((Min(420D, (beat_74 * 0.7)) * (SEqS(GetC(m_199, "act", ref _ic207[68]), "leap") ? 1.2 : 1D)))), (!(Truthy(ok_202)) ? V.True : V.False));
SetC(cur_80, "row", GetC(m_199, "row", ref _ic207[69]), ref _ic207[70]);
if ((hearts_75 <= 0D)) {
phase_82.Set("over");
ph0_83 = tNow_79;
}
return default;
}, 3, "judge", false);
press_93 = Fn((V _self210, int _argc211, V k_217, V _a214, V _a215, V _a216, V[] _rest212) => {
MC[] _mc221 = _mc;
IC[] _ic220 = _ic;
V m_218 = default;
double dt_219 = 0;
if (_self210.IsNullish) _self210 = GlobalV;
if ((!(Truthy(GetC(ctx_42, "playing", ref _ic220[71]))) || !string.Equals(phase_82.Str, "run"))) {
return default;
}
m_218 = GetIdx(moves_76, mi_77);
if (!(Truthy(m_218))) {
return default;
}
dt_219 = (ToNum(tNow_79) - ToNum(GetC(m_218, "due", ref _ic220[72])));
if ((dt_219 < (-ToNum(GetC(Call(WIN_89, V.Undef), "late", ref _ic220[73]))))) {
InvokeC(SFX_22, "tap", ref _mc221[28]);
return default;
}
Call(judge_92, V.Undef, m_218, k_217, ((V)(dt_219)));
return default;
}, 1, "press", false);
{ V _t222 = ctx_42;
if (_t222.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t222));
{ V _t223 = Get(_t222, "bg");
bg_43 = _t223; }
{ V _t224 = Get(_t222, "fg");
fg_44 = _t224; }
{ V _t225 = Get(_t222, "W");
W_45 = _t225; }
{ V _t226 = Get(_t222, "H");
H_46 = _t226; } }
P_47 = InvokeC(YG_16, "cam", ref _mc227[29], ((V)(2D)), ((V)(2.2)), ((V)(95D)), ((V)(125D)));
Z0_48 = 0.35;
RL_49 = 0.5;
SW_50 = 0.5;
InvokeC(YG_16, "yard", ref _mc227[30], bg_43, Lit(ref _sh[10], _ln[10], ((V)(150D)), (false ? V.True : V.False)));
rowZ_51 = Fn((V _arrowThis235, int _argc228, V i_234, V _a231, V _a232, V _a233, V[] _rest229) => {
return ((V)((Z0_48 + (RL_49 * ToNum(Add(i_234, ((V)(0.5))))))));
}, 1, "", true);
quad_52 = Fn((V _arrowThis245, int _argc236, V pts_242, V a_243, V p_244, V _a241, V[] _rest237) => {
MC[] _mc255 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[11], _ln[11], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_242, "map", ref _mc255[31], Fn((V _arrowThis253, int _argc246, V q_252, V _a249, V _a250, V _a251, V[] _rest247) => {
Tup s_254 = default;
s_254 = CallT(P_47, V.Undef, GetI(q_252, 0), ((V)(0D)), GetI(q_252, 1));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_254.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_254.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc255[32], ((V)("L")))).S("Z").End()))), a_243), (p_244 is var _t256 && Truthy(_t256) ? _t256 : bg_43));
}, 3, "", true);
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.95))), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)(5.2))), Arr(((V)((-0.95))), ((V)(5.2)))), Lit(ref _sh[12], _ln[12], ((V)("#e8e1d5"))));
{
double z_257 = 0;
z_257 = (-0.4);
while (true) {
if (!((z_257 < 5.2))) break;
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.86))), ((V)((z_257 + 0.012)))), Arr(((V)(0.86)), ((V)((z_257 + 0.012)))), Arr(((V)(0.86)), ((V)((z_257 + 0.026)))), Arr(((V)((-0.86))), ((V)((z_257 + 0.026))))), Lit(ref _sh[13], _ln[13], ((V)("#faf6ef"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.86))), ((V)(z_257))), Arr(((V)(0.86)), ((V)(z_257))), Arr(((V)(0.86)), ((V)((z_257 + 0.012)))), Arr(((V)((-0.86))), ((V)((z_257 + 0.012))))), Lit(ref _sh[14], _ln[14], ((V)("#9f9483"))));
z_257 = (z_257 + 0.6);
}
}
{
V rnd_259 = default;
JsStrBuf d_260 = null;
JsStrBuf e_261 = null;
rnd_259 = InvokeC(GetC(YG_16, "ST", ref _ic262[74]), "rnd", ref _mc227[33], ((V)(31D)));
d_260 = JsStrBuf.Local("");
e_261 = JsStrBuf.Local("");
{
double i_263 = 0;
i_263 = 0D;
while (true) {
if (!((i_263 < 90D))) break;
Tup s_265 = default;
V r_266 = default;
s_265 = CallT(P_47, V.Undef, ((V)(((-0.84) + (ToNum(Call(rnd_259, V.Undef)) * 1.68)))), ((V)(0D)), ((V)(((-0.3) + (ToNum(Call(rnd_259, V.Undef)) * 5.4)))));
r_266 = Call(r2_21, V.Undef, ((V)((((0.6 + (ToNum(Call(rnd_259, V.Undef)) * 0.8)) * ToNum(s_265.Get(2))) / 245.7))));
if (NumTruthy((i_263 % 3D))) {
d_260.V(InvokeC(GetC(YG_16, "ST", ref _ic262[75]), "C", ref _mc227[34], s_265.Get(0), s_265.Get(1), r_266));
} else {
e_261.V(InvokeC(GetC(YG_16, "ST", ref _ic262[76]), "C", ref _mc227[35], s_265.Get(0), s_265.Get(1), r_266));
}
i_263++;
}
}
InvokeC(GetC(YG_16, "ST", ref _ic262[77]), "P", ref _mc227[36], bg_43, ((V)(d_260.Str)), ((V)("#cbc1b0")));
InvokeC(GetC(YG_16, "ST", ref _ic262[78]), "P", ref _mc227[37], bg_43, ((V)(e_261.Str)), ((V)("#fbf8f2")));
}
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc227[38], Fn((V _arrowThis274, int _argc267, V sd_273, V _a270, V _a271, V _a272, V[] _rest268) => {
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_273) * 0.86))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_273) * 0.95))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_273) * 0.95))), ((V)(5.2))), Arr(((V)((ToNum(sd_273) * 0.86))), ((V)(5.2)))), Lit(ref _sh[15], _ln[15], ((V)("#f8f4ec"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_273) * 0.855))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_273) * 0.875))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_273) * 0.875))), ((V)(5.2))), Arr(((V)((ToNum(sd_273) * 0.855))), ((V)(5.2)))), Lit(ref _sh[16], _ln[16], ((V)("#c3b8a5"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_273) * 0.945))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_273) * 0.965))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_273) * 0.965))), ((V)(5.2))), Arr(((V)((ToNum(sd_273) * 0.945))), ((V)(5.2)))), Lit(ref _sh[17], _ln[17], ((V)("#7d7262"))));
return default;
}, 1, "", true));
court_53 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
chalk_54 = Lit(ref _sh[18], _ln[18], ((V)("none")), ((V)("#ffffff")), ((V)(2.2)), ((V)("round")), ((V)(0.92)));
cells_55 = Arr();
InvokeC(ROWS_24, "forEach", ref _mc227[43], Fn((V _arrowThis283, int _argc275, V r_281, V i_282, V _a279, V _a280, V[] _rest276) => {
MC[] _mc292 = _mc;
double z0_284 = 0;
double z1_285 = 0;
z0_284 = (Z0_48 + (RL_49 * ToNum(i_282)));
z1_285 = (z0_284 + RL_49);
if (SEqS(GetI(r_281, 0), "HOME")) {
JsStrBuf d_286 = null;
double n_287 = 0;
d_286 = JsStrBuf.Local("");
n_287 = 20D;
{
double k_288 = 0;
k_288 = 0D;
while (true) {
if (!((k_288 <= n_287))) break;
double a_290 = 0;
Tup s_291 = default;
a_290 = ((System.Math.PI * k_288) / n_287);
s_291 = CallT(P_47, V.Undef, ((V)((((-FdLibm.Cos(a_290)) * SW_50) * 0.9))), ((V)(0D)), ((V)((z0_284 + ((FdLibm.Sin(a_290) * RL_49) * 1.3)))));
d_286.S((NumTruthy(k_288) ? "L" : "M")).V(Call(r2_21, V.Undef, s_291.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_291.Get(1)));
k_288++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[19], _ln[19], ((V)(string.Concat(d_286.Str, "Z"))), GetK(COL_25, i_282), ((V)(0.75))), court_53);
Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[20], _ln[20], ((V)(string.Concat(d_286.Str, "Z")))), chalk_54), court_53);
PushC(cells_55, ref _mc292[39], Arr(Lit(ref _sh[21], _ln[21], ((V)(0D)), ((V)((z0_284 + (RL_49 * 0.55)))))));
} else {
V xs_293 = default;
xs_293 = (SEqN(GetLen(r_281), 2D) ? Arr(Arr(((V)((-SW_50))), ((V)(0D))), Arr(((V)(0D)), ((V)(SW_50)))) : Arr(Arr(((V)(((-SW_50) / 2D))), ((V)((SW_50 / 2D))))));
PushC(cells_55, ref _mc292[41], InvokeC(xs_293, "map", ref _mc292[40], Fn((V _arrowThis305, int _argc294, V _a296, V _a297, V _a298, V _a299, V[] _rest295) => {
V a_302 = default;
V b_304 = default;
{ V _t300 = ListOf(_a296);
{ V _t301 = GetIdx(_t300, 0D);
a_302 = _t301; }
{ V _t303 = GetIdx(_t300, 1D);
b_304 = _t303; }
}
Call(quad_52, V.Undef, Arr(Arr(a_302, ((V)(z0_284))), Arr(b_304, ((V)(z0_284))), Arr(b_304, ((V)(z1_285))), Arr(a_302, ((V)(z1_285)))), Lit(ref _sh[22], _ln[22], GetK(COL_25, i_282), ((V)(0.75))), court_53);
Call(quad_52, V.Undef, Arr(Arr(a_302, ((V)(z0_284))), Arr(b_304, ((V)(z0_284))), Arr(b_304, ((V)(z1_285))), Arr(a_302, ((V)(z1_285)))), chalk_54, court_53);
return Lit(ref _sh[23], _ln[23], ((V)((ToNum(Add(a_302, b_304)) / 2D))), ((V)(((z0_284 + z1_285) / 2D))));
return default;
}, 1, "", true)));
}
InvokeC(r_281, "forEach", ref _mc292[42], Fn((V _arrowThis314, int _argc306, V lb_312, V j_313, V _a310, V _a311, V[] _rest307) => {
IC[] _ic319 = _ic;
V c_315 = default;
Tup s_316 = default;
double k_317 = 0;
c_315 = (GetK(GetK(cells_55, i_282), j_313) is var _t318 && Truthy(_t318) ? _t318 : GetI(GetK(cells_55, i_282), 0));
s_316 = CallT(P_47, V.Undef, GetC(c_315, "x", ref _ic319[79]), ((V)(0D)), GetC(c_315, "z", ref _ic319[80]));
k_317 = (ToNum(s_316.Get(2)) / 245.7);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[24], _ln[24], ((V)(0D)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, s_316.Get(0))).S(" ").V(Call(r2_21, V.Undef, Add(s_316.Get(1), ((V)((6D * k_317)))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_317 * 1.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((k_317 * 0.62))))).S(")").End())), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)((SEqS(lb_312, "HOME") ? 20D : 30D))), ((V)("#ffffff")), ((V)(0.9))), court_53), "textContent", lb_312, ref _ic319[81]);
return default;
}, 2, "", true));
return default;
}, 2, "", true));
{
double i_320 = 0;
i_320 = 0D;
while (true) {
if (!((i_320 < 8D))) break;
Tup s_322 = default;
s_322 = CallT(P_47, V.Undef, ((V)(((NumTruthy((i_320 % 2D)) ? 1D : (-1D)) * (0.62 + ((i_320 * 0.07) % 0.2))))), ((V)(0D)), ((V)((0.5 + (i_320 * 0.55)))));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[25], _ln[25], Call(r2_21, V.Undef, s_322.Get(0)), Call(r2_21, V.Undef, s_322.Get(1)), Call(r2_21, V.Undef, ((V)(((9D * ToNum(s_322.Get(2))) / 245.7)))), Call(r2_21, V.Undef, ((V)(((3D * ToNum(s_322.Get(2))) / 245.7)))), GetIdx(COL_25, i_320), ((V)(0.4))), court_53);
i_320++;
}
}
{
Tup s_323 = default;
s_323 = CallT(P_47, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(0.15)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[26], _ln[26], Call(r2_21, V.Undef, ((V)((ToNum(s_323.Get(0)) - 9D)))), Call(r2_21, V.Undef, ((V)((ToNum(s_323.Get(1)) - 3D)))), ((V)(18D)), ((V)(6D)), ((V)(3D)), ((V)("#ff8fc8")), ((V)(JsStrBuf.Begin().S("rotate(-20 ").V(Call(r2_21, V.Undef, s_323.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_323.Get(1))).S(")").End()))), court_53);
}
stoneG_56 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
ringG_57 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
shG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
tipG_59 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_44);
CS_60 = 1.25;
JX_61 = (ToNum(W_45) * 0.22);
JY_62 = (ToNum(H_46) * 0.6);
me_63 = InvokeC(ctx_42, "creature", ref _mc227[44], GetC(ctx_42, "playerKey", ref _ic262[82]), Lit(ref _sh[27], _ln[27], ((V)(180D))));
meSh_64 = Invoke(YG_16, "shadow", shG_58, ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(0.2)));
FAN_65 = Arr(Arr(((V)((-1D))), ((V)(0.9)), ((V)(1.35))), Arr(((V)(1D)), ((V)(1.45)), ((V)(1.4))), Arr(((V)((-1D))), ((V)(2.7)), ((V)(2.6))), Arr(((V)(1D)), ((V)(3.3)), ((V)(2.75))), Arr(((V)((-1D))), ((V)(4.3)), ((V)(1.45))), Arr(((V)(1D)), ((V)(4.9)), ((V)(1.55))));
fans_66 = Arr();
{
V ks_324 = default;
ks_324 = InvokeC(ctx_42, "opponent", ref _mc227[45], GetLen(FAN_65));
ks_324 = (ks_324.IsArr ? ks_324 : Arr(ks_324));
InvokeC(FAN_65, "forEach", ref _mc227[49], Fn((V _arrowThis339, int _argc325, V _a327, V i_331, V _a329, V _a330, V[] _rest326) => {
MC[] _mc342 = _mc;
V k_340 = default;
V c_341 = default;
V sd_334 = default;
V z_336 = default;
V ox_338 = default;
{ V _t332 = ListOf(_a327);
{ V _t333 = GetIdx(_t332, 0D);
sd_334 = _t333; }
{ V _t335 = GetIdx(_t332, 1D);
z_336 = _t335; }
{ V _t337 = GetIdx(_t332, 2D);
ox_338 = _t337; }
}
k_340 = GetIdx(ks_324, (ToNum(i_331) % Max(1D, ToNum(GetLen(ks_324)))));
if (!(Truthy(k_340))) {
return default;
}
c_341 = InvokeC(ctx_42, "creature", ref _mc342[46], k_340, Lit(ref _sh[28], _ln[28], ((V)((LtN(sd_334, 0D) ? 62D : (-62D))))));
InvokeC(c_341, "hide", ref _mc342[47], (true ? V.True : V.False));
PushC(fans_66, ref _mc342[48], Lit(ref _sh[29], _ln[29], c_341, sd_334, ((V)((ToNum(sd_334) * ToNum(ox_338)))), z_336, ((V)((ToNum(sd_334) * 3.4))), ((V)(0D)), ((V)(0D)), ((V)((LtN(sd_334, 0D) ? 62D : (-62D)))), V.Null, Invoke(YG_16, "shadow", shG_58, ((V)((-99D))), ((V)((-99D))), ((V)(0D)), ((V)(0.18)))));
return default;
}, 2, "", true));
}
react_67 = Fn((V _arrowThis351, int _argc343, V kind_349, V t_350, V _a347, V _a348, V[] _rest344) => {
MC[] _mc363 = _mc;
return InvokeC(fans_66, "forEach", ref _mc363[51], Fn((V _arrowThis360, int _argc352, V f_358, V i_359, V _a356, V _a357, V[] _rest353) => {
MC[] _mc362 = _mc;
IC[] _ic361 = _ic;
if (Truthy(GetC(f_358, "on", ref _ic361[83]))) {
SetC(f_358, "re", Lit(ref _sh[30], _ln[30], kind_349, Add(Add(t_350, ((V)((ToNum(i_359) * 45D)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic361[84]), "random", ref _mc362[50])) * 60D))))), ref _ic361[85]);
}
return default;
}, 2, "", true));
}, 2, "", true);
bar_70 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[31], _ln[31], ((V)("position:absolute;left:auto;right:2.5%;width:40%;bottom:4%;display:flex;gap:3%;justify-content:center;pointer-events:none;z-index:6;"))), InvokeC(GetC(GetC(ctx_42, "crl", ref _ic262[86]), "parentNode", ref _ic262[87]), "querySelector", ref _mc227[52], ((V)(".yg-hud"))));
btn_71 = NewObj(0).V;
InvokeC(ctx_42, "hint", ref _mc227[53], ((V)("")));
InvokeC(Object_keys(ACT_26), "forEach", ref _mc227[57], Fn((V _arrowThis371, int _argc364, V k_370, V _a367, V _a368, V _a369, V[] _rest365) => {
MC[] _mc401 = _mc;
IC[] _ic374 = _ic;
V b_372 = default;
V ic_373 = default;
b_372 = Call(D_18, V.Undef, ((V)("button")), Lit(ref _sh[32], _ln[32], GetC(GetK(ACT_26, k_370), "t", ref _ic374[88]), ((V)(JsStrBuf.Begin().S("pointer-events:auto;flex:1;max-width:30%;aspect-ratio:1.65;border:0;border-radius:22%;background:#ffffff;color:").V(GetC(GetK(ACT_26, k_370), "c", ref _ic374[89])).S(";font:700 clamp(12px,4.6cqw,20px)/1 Fredoka,sans-serif;box-shadow:0 1.2cqw 0 ").V(GetC(GetK(ACT_26, k_370), "c", ref _ic374[90])).S(";cursor:pointer;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:4%;touch-action:none;").End()))), bar_70);
ic_373 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[33], _ln[33], ((V)("width:46%;height:46%;"))), b_372);
SetC(ic_373, "innerHTML", ((V)((SEqS(k_370, "hop") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"12\" cy=\"13\" rx=\"4.5\" ry=\"6.5\" fill=\"currentColor\"/><circle cx=\"9\" cy=\"4.5\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"12.5\" cy=\"3.6\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"15.6\" cy=\"4.8\" r=\"1.5\" fill=\"currentColor\"/></svg>" : (SEqS(k_370, "split") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"6.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><ellipse cx=\"17.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><circle cx=\"5\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"8\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"16\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"19\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/></svg>" : "<svg viewBox=\"0 0 24 24\"><path d=\"M3 19Q12 -2 21 19\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><path d=\"M17.5 16.5L21 19.5L22 15\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><ellipse cx=\"12\" cy=\"20\" rx=\"4\" ry=\"2\" fill=\"#8a8f99\"/></svg>")))), ref _ic374[91]);
Call(D_18, V.Undef, ((V)("div")), NewObj(0).V, b_372, GetC(GetK(ACT_26, k_370), "t", ref _ic374[92]));
InvokeC(b_372, "addEventListener", ref _mc401[56], ((V)("pointerdown")), Fn((V _arrowThis382, int _argc375, V e_381, V _a378, V _a379, V _a380, V[] _rest376) => {
MC[] _mc383 = _mc;
IC[] _ic384 = _ic;
InvokeC(e_381, "preventDefault", ref _mc383[54]);
InvokeC(e_381, "stopPropagation", ref _mc383[55]);
Call(press_93, V.Undef, k_370);
SetC(GetC(b_372, "style", ref _ic384[93]), "transform", ((V)("translateY(3px)")), ref _ic384[94]);
Call(GV("setTimeout", ref _ic384[99]), V.Undef, Fn((V _arrowThis399, int _argc393, V _a395, V _a396, V _a397, V _a398, V[] _rest394) => {
IC[] _ic400 = _ic;
return SetC(GetC(b_372, "style", ref _ic400[97]), "transform", ((V)("")), ref _ic400[98]);
}, 0, "", true), ((V)(90D)));
return default;
}, 1, "", true));
SetK(btn_71, k_370, b_372);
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
WIN_89 = Fn((V _arrowThis408, int _argc402, V _a404, V _a405, V _a406, V _a407, V[] _rest403) => {
return Lit(ref _sh[35], _ln[35], ((V)(Max(70D, (110D - (8D * lap_73))))), ((V)(Max(130D, (200D - (12D * lap_73))))), ((V)(Max(200D, (280D - (15D * lap_73))))));
}, 0, "", true);
api_94 = NewObj(7).Put("start", Fn((V _self409, int _argc410, V _a412, V _a413, V _a414, V _a415, V[] _rest411) => {
MC[] _mc427 = _mc;
IC[] _ic416 = _ic;
if (_self409.IsNullish) _self409 = GlobalV;
SetC(api_94, "_sad", SetC(api_94, "_sob", SetC(api_94, "_fin", ((V)(0D)), ref _ic416[100]), ref _ic416[101]), ref _ic416[102]);
InvokeC(fans_66, "forEach", ref _mc427[60], Fn((V _arrowThis424, int _argc417, V f_423, V _a420, V _a421, V _a422, V[] _rest418) => {
MC[] _mc426 = _mc;
IC[] _ic425 = _ic;
SetC(f_423, "on", ((V)(0D)), ref _ic425[103]);
SetC(f_423, "re", V.Null, ref _ic425[104]);
InvokeC(GetC(f_423, "c", ref _ic425[105]), "hide", ref _mc426[58], (true ? V.True : V.False));
InvokeC(GetC(f_423, "sh", ref _ic425[106]), "setAttribute", ref _mc426[59], ((V)("cx")), ((V)((-99D))));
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
InvokeC(me_63, "yaw", ref _mc427[61], ((V)(180D)));
return default;
}, 0, "start", false)).Put("key", Fn((V _self428, int _argc429, V k_435, V dn_436, V _a433, V _a434, V[] _rest430) => {
MC[] _mc440 = _mc;
IC[] _ic439 = _ic;
if (_self428.IsNullish) _self428 = GlobalV;
if (!(Truthy(dn_436))) {
return default;
}
{
foreach (V _k437 in ForInKeys(ACT_26)) {
V a_438 = default;
a_438 = _k437;
if (Truthy(InvokeC(GetC(GetK(ACT_26, a_438), "k", ref _ic439[107]), "includes", ref _mc440[62], k_435))) {
Call(press_93, V.Undef, a_438);
return (true ? V.True : V.False);
}
}
}
return default;
}, 2, "key", false)).Put("down", Fn((V _self441, int _argc442, V _a444, V _a445, V _a446, V _a447, V[] _rest443) => {
if (_self441.IsNullish) _self441 = GlobalV;

return default;
}, 0, "down", false)).Put("_press", press_93).Put("_state", Fn((V _arrowThis454, int _argc448, V _a450, V _a451, V _a452, V _a453, V[] _rest449) => {
MC[] _mc476 = _mc;
IC[] _ic455 = _ic;
return Lit(ref _sh[37], _ln[37], ((V)(lap_73)), ((V)(hearts_75)), ((V)(mi_77)), ((V)(phase_82.Str)), (GetIdx(moves_76, mi_77) is var _t456 && !Truthy(_t456) ? _t456 : ((V)(Round((ToNum(GetC(GetIdx(moves_76, mi_77), "due", ref _ic455[108])) - ToNum(tNow_79)))))), (GetIdx(moves_76, mi_77) is var _t457 && !Truthy(_t457) ? _t457 : GetC(GetIdx(moves_76, mi_77), "act", ref _ic455[109])), InvokeC(InvokeC(fans_66, "filter", ref _mc476[63], Fn((V _arrowThis474, int _argc467, V f_473, V _a470, V _a471, V _a472, V[] _rest468) => {
IC[] _ic475 = _ic;
return GetC(f_473, "on", ref _ic475[111]);
}, 1, "", true)), "map", ref _mc476[64], Fn((V _arrowThis465, int _argc458, V f_464, V _a461, V _a462, V _a463, V[] _rest459) => {
IC[] _ic466 = _ic;
return ((V)(Round(ToNum(GetC(f_464, "yaw", ref _ic466[110])))));
}, 1, "", true)));
}, 0, "_state", true)).Put("celebrate", Fn((V _self477, int _argc478, V st_484, V _a481, V _a482, V _a483, V[] _rest479) => {
MC[] _mc485 = _mc;
if (_self477.IsNullish) _self477 = GlobalV;
InvokeC(me_63, "yaw", ref _mc485[65], ((V)(0D)));
InvokeC(me_63, "play", ref _mc485[66], ((V)((GeN(st_484, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self486, int _argc487, V dt_493, V t_494, V _a491, V _a492, V[] _rest488) => {
MC[] _mc505 = _mc;
IC[] _ic503 = _ic;
V z_495 = default;
double lift_496 = 0;
V E_497 = default;
Tup s_498 = default;
Tup g_499 = default;
V m_500 = default;
if (_self486.IsNullish) _self486 = GlobalV;
tNow_79 = t_494;
if (string.Equals(phase_82.Str, "run")) {
V m_501 = default;
double bi_502 = 0;
m_501 = GetIdx(moves_76, mi_77);
if (Truthy((m_501 is var _t504 && !Truthy(_t504) ? _t504 : (Gt(t_494, Add(GetC(m_501, "due", ref _ic503[112]), GetC(Call(WIN_89, V.Undef), "late", ref _ic503[113]))) ? V.True : V.False)))) {
Call(judge_92, V.Undef, m_501, V.Null, ((V)(999D)));
}
bi_502 = System.Math.Floor(((ToNum(t_494) - ToNum(t0_78)) / beat_74));
if ((!SEqN(GetC(api_94, "_bi", ref _ic503[114]), bi_502) && (bi_502 >= (-2D)))) {
SetC(api_94, "_bi", ((V)(bi_502)), ref _ic503[115]);
if ((bi_502 < 0D)) {
InvokeC(SFX_22, "tick", ref _mc505[67]);
}
}
if ((Ge(((V)(mi_77)), GetLen(moves_76)) && !(Truthy(hopA_81)))) {
phase_82.Set("lap");
ph0_83 = t_494;
lap_73++;
Call(react_67, V.Undef, ((V)("lap")), t_494);
InvokeC(ctx_42, "timer", ref _mc505[68], ((V)(ToStrS(((V)(lap_73))))), ((V)("hop")));
InvokeC(ctx_42, "add", ref _mc505[69], ((V)((50D + (lap_73 * 10D)))));
Invoke(ctx_42, "toast", ((V)(JsStrBuf.Begin().S("Lap ").N(lap_73).S("!").End())), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.36))), ((V)("#ffe36e")), (true ? V.True : V.False));
InvokeC(SFX_22, "score", ref _mc505[70]);
InvokeC(me_63, "yaw", ref _mc505[71], ((V)(0D)));
InvokeC(me_63, "play", ref _mc505[72], ((V)("happy")));
}
}
if (string.Equals(phase_82.Str, "lap")) {
double u_506 = 0;
u_506 = ((ToNum(t_494) - ToNum(ph0_83)) / 1000D);
if (((u_506 > 1.2) && (u_506 < 1.95))) {
SetC(cur_80, "z", Call(lerp_20, V.Undef, GetC(GetI(GetI(cells_55, 7), 0), "z", ref _ic503[116]), ((V)(0.2)), InvokeC(YG_16, "SM", ref _mc505[73], ((V)(((u_506 - 1.2) / 0.75))))), ref _ic503[117]);
InvokeC(me_63, "yaw", ref _mc505[74], ((V)(0D)));
InvokeC(me_63, "walk", ref _mc505[75], ((V)((ToNum(dt_493) * 1.8))), ((V)(1D)), ((V)(0D)));
}
if ((u_506 >= 1.95)) {
InvokeC(me_63, "yaw", ref _mc505[76], ((V)(180D)));
InvokeC(me_63, "play", ref _mc505[77], ((V)("idle")));
SetC(cur_80, "z", ((V)(0.2)), ref _ic503[118]);
SetC(cur_80, "row", ((V)((-1D))), ref _ic503[119]);
phase_82.Set("run");
Call(plan_90, V.Undef);
InvokeC(ctx_42, "toast", ref _mc505[78], ((V)(((lap_73 < 6D) ? "Faster!" : "Keep going!"))), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.45))), ((V)("#ffffff")));
}
}
if ((string.Equals(phase_82.Str, "over") && (hearts_75 <= 0D))) {
double a_507 = 0;
a_507 = (ToNum(t_494) - ToNum(ph0_83));
if (((a_507 > 300D) && !(Truthy(GetC(api_94, "_sad", ref _ic503[120]))))) {
SetC(api_94, "_sad", ((V)(1D)), ref _ic503[121]);
InvokeC(me_63, "pose", ref _mc505[79], NewObj(0).V);
InvokeC(me_63, "yaw", ref _mc505[80], ((V)(0D)));
InvokeC(me_63, "play", ref _mc505[81], ((V)("cry")));
}
if (((a_507 > 900D) && !(Truthy(GetC(api_94, "_sob", ref _ic503[122]))))) {
SetC(api_94, "_sob", ((V)(1D)), ref _ic503[123]);
Call(react_67, V.Undef, ((V)("sob")), t_494);
}
if (((a_507 > 2600D) && !(Truthy(GetC(api_94, "_fin", ref _ic503[124]))))) {
SetC(api_94, "_fin", ((V)(1D)), ref _ic503[125]);
InvokeC(ctx_42, "finish", ref _mc505[82], Lit(ref _sh[38], _ln[38], ((V)(JsStrBuf.Begin().N(lap_73).S(" lap").S(((lap_73 == 1D) ? "" : "s")).S(" \u00b7 ").N(perfect_87).S(" perfect").End())), ((V)(200D)), ((V)(((lap_73 >= 6D) ? "Amazing!" : ((lap_73 >= 3D) ? "Great job!" : ((lap_73 >= 1D) ? "Nice!" : "Good try!")))))));
}
}
z_495 = GetC(cur_80, "z", ref _ic503[126]);
lift_496 = 0D;
E_497 = NewObj(0).V;
if (Truthy(hopA_81)) {
V u_508 = default;
double su_509 = 0;
double land_510 = 0;
double hh_511 = 0;
double sq_512 = 0;
u_508 = Call(cl_19, V.Undef, ((V)(((ToNum(t_494) - ToNum(GetC(hopA_81, "t0", ref _ic503[127]))) / ToNum(GetC(hopA_81, "dur", ref _ic503[128]))))), ((V)(0D)), ((V)(1D)));
su_509 = FdLibm.Sin((ToNum(u_508) * System.Math.PI));
land_510 = (GtN(u_508, 0.86) ? ((ToNum(u_508) - 0.86) / 0.14) : 0D);
z_495 = Call(lerp_20, V.Undef, GetC(hopA_81, "from", ref _ic503[129]), GetC(hopA_81, "to", ref _ic503[130]), InvokeC(YG_16, "SM", ref _mc505[83], u_508));
hh_511 = (SEqS(GetC(hopA_81, "act", ref _ic503[132]), "leap") ? 0.5 : (SEqS(GetC(hopA_81, "act", ref _ic503[131]), "split") ? 0.3 : 0.26));
lift_496 = (su_509 * hh_511);
sq_512 = (((-0.1) * su_509) + (0.14 * land_510));
E_497 = (SEqS(GetC(hopA_81, "act", ref _ic503[134]), "split") ? Lit(ref _sh[39], _ln[39], ((V)((40D + (70D * su_509)))), ((V)((40D + (70D * su_509)))), ((V)((0.75 * ToNum(Call(cl_19, V.Undef, ((V)(((ToNum(u_508) - 0.45) / 0.4))), ((V)(0D)), ((V)(1D))))))), ((V)((3D * su_509))), ((V)((3D * su_509))), ((V)(sq_512))) : (SEqS(GetC(hopA_81, "act", ref _ic503[133]), "leap") ? Lit(ref _sh[40], _ln[40], ((V)((40D + (110D * su_509)))), ((V)((40D + (110D * su_509)))), ((V)((9D * su_509))), ((V)((9D * su_509))), ((V)((10D * su_509))), ((V)((((-0.12) * su_509) + (0.16 * land_510))))) : Lit(ref _sh[41], _ln[41], ((V)((30D + (75D * su_509)))), ((V)((30D + (45D * su_509)))), ((V)((8D * su_509))), ((V)((1.5 * su_509))), ((V)((6D * su_509))), ((V)(sq_512)))));
if (Truthy(GetC(hopA_81, "bad", ref _ic503[135]))) {
Object_assign(E_497, Lit(ref _sh[42], _ln[42], ((V)(((FdLibm.Sin((ToNum(u_508) * 18D)) * 9D) * (1D - (ToNum(u_508) * 0.4))))), ((V)(((130D * su_509) + 20D))), ((V)(25D)), ((V)(1D)), ((V)(1D))));
}
if (GeN(u_508, 1D)) {
SetC(cur_80, "z", GetC(hopA_81, "to", ref _ic503[136]), ref _ic503[137]);
SetC(hopA_81, "landT", t_494, ref _ic503[138]);
lastHop_72 = hopA_81;
hopA_81 = V.Null;
}
} else {
if (string.Equals(phase_82.Str, "run")) {
V m_513 = default;
V pre_514 = default;
double bb_515 = 0;
double lt_516 = 0;
double ls_517 = 0;
m_513 = GetIdx(moves_76, mi_77);
pre_514 = (Truthy(m_513) ? Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_513, "due", ref _ic503[139])) - ToNum(t_494)) / beat_74)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
bb_515 = (((((ToNum(t_494) - ToNum(t0_78)) / beat_74) % 1D) + 1D) % 1D);
lt_516 = (Truthy(lastHop_72) ? (ToNum(t_494) - ToNum(GetC(lastHop_72, "landT", ref _ic503[140]))) : 999D);
ls_517 = ((lt_516 < 170D) ? (1D - (lt_516 / 170D)) : 0D);
E_497 = Lit(ref _sh[43], _ln[43], ((V)(((0.02 + ((0.08 * ToNum(pre_514)) * ToNum(pre_514))) + (0.12 * ls_517)))), ((V)(((2.5 * System.Math.Abs(FdLibm.Sin((bb_515 * System.Math.PI)))) * (1D - ToNum(pre_514))))), ((V)(((20D + (30D * ToNum(pre_514))) + (10D * FdLibm.Sin(((bb_515 * System.Math.PI) * 2D)))))), ((V)(((20D + (30D * ToNum(pre_514))) - (10D * FdLibm.Sin(((bb_515 * System.Math.PI) * 2D)))))), ((V)((4D * FdLibm.Sin(((bb_515 * System.Math.PI) * 2D))))));
if (Truthy(((lastHop_72 is var _t518 && !Truthy(_t518) ? _t518 : (SEqS(GetC(lastHop_72, "act", ref _ic503[141]), "split") ? V.True : V.False)) is var _t519 && !Truthy(_t519) ? _t519 : ((lt_516 < 260D) ? V.True : V.False)))) {
SetC(E_497, "sit", ((V)((0.75 * (1D - (lt_516 / 260D))))), ref _ic503[142]);
}
}
}
if ((string.Equals(phase_82.Str, "run") || string.Equals(phase_82.Str, "lap"))) {
InvokeC(me_63, "pose", ref _mc505[84], E_497);
}
if ((string.Equals(phase_82.Str, "lap") && ((ToNum(t_494) - ToNum(ph0_83)) < 1200D))) {
double j_520 = 0;
j_520 = ((ToNum(t_494) - ToNum(ph0_83)) / 1000D);
InvokeC(me_63, "pose", ref _mc505[85], Lit(ref _sh[44], _ln[44], ((V)((14D * System.Math.Abs(FdLibm.Sin(((j_520 * System.Math.PI) * 2.5)))))), ((V)(120D)), ((V)(120D)), ((V)(1D)), ((V)(1D))));
}
s_498 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(lift_496)), z_495);
g_499 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(0D)), z_495);
InvokeC(me_63, "set", ref _mc505[86], s_498.Get(0), s_498.Get(1), ((V)((CS_60 * ToNum(s_498.Get(2))))));
InvokeC(me_63, "depth", ref _mc505[87], ((V)(Round((40D - (ToNum(z_495) * 6D))))));
Call(fansStep_68, V.Undef, dt_493, t_494, z_495);
InvokeC(meSh_64, "setAttribute", ref _mc505[88], ((V)("cx")), Call(r2_21, V.Undef, g_499.Get(0)));
InvokeC(meSh_64, "setAttribute", ref _mc505[89], ((V)("cy")), Call(r2_21, V.Undef, g_499.Get(1)));
InvokeC(meSh_64, "setAttribute", ref _mc505[90], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((0.34 * ToNum(g_499.Get(2))) * (1D - lift_496))))));
InvokeC(meSh_64, "setAttribute", ref _mc505[91], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((0.09 * ToNum(g_499.Get(2))) * (1D - lift_496))))));
SetC(ringG_57, "innerHTML", ((V)("")), ref _ic503[143]);
SetC(tipG_59, "innerHTML", ((V)("")), ref _ic503[144]);
m_500 = ((string.Equals(phase_82.Str, "run") ? V.True : V.False) is var _t521 && !Truthy(_t521) ? _t521 : GetIdx(moves_76, mi_77));
if (Truthy(m_500)) {
V u_522 = default;
V A_523 = default;
V rad_524 = default;
V cs_525 = default;
V hx_526 = default;
double hy_527 = 0;
V op_528 = default;
V tip_529 = default;
u_522 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_500, "due", ref _ic503[145])) - ToNum(t_494)) / beat_74)))), ((V)(0D)), ((V)(1.2)));
A_523 = GetK(ACT_26, GetC(m_500, "act", ref _ic503[146]));
rad_524 = Call(lerp_20, V.Undef, ((V)(0.62)), ((V)(0.27)), ((V)(Min(1D, ToNum(u_522)))));
cs_525 = GetK(cells_55, GetC(m_500, "row", ref _ic503[147]));
InvokeC(cs_525, "forEach", ref _mc505[92], Fn((V _arrowThis537, int _argc530, V c_536, V _a533, V _a534, V _a535, V[] _rest531) => {
IC[] _ic543 = _ic;
JsStrBuf d_538 = null;
d_538 = JsStrBuf.Local("");
{
double i_539 = 0;
i_539 = 0D;
while (true) {
if (!((i_539 <= 28D))) break;
double a_541 = 0;
Tup q_542 = default;
a_541 = (((i_539 / 28D) * System.Math.PI) * 2D);
q_542 = CallT(P_47, V.Undef, Add(GetC(c_536, "x", ref _ic543[148]), ((V)(((FdLibm.Cos(a_541) * ToNum(rad_524)) * (SEqN(GetLen(cs_525), 2D) ? 0.55 : 1D))))), ((V)(0D)), Add(GetC(c_536, "z", ref _ic543[149]), ((V)(((FdLibm.Sin(a_541) * ToNum(rad_524)) * 0.8)))));
d_538.S((NumTruthy(i_539) ? "L" : "M")).V(Call(r2_21, V.Undef, q_542.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_542.Get(1)));
i_539++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[45], _ln[45], ((V)(string.Concat(d_538.Str, "Z"))), GetC(A_523, "c", ref _ic543[150]), ((V)((0.15 + (0.25 * ToNum(u_522))))), GetC(A_523, "c", ref _ic543[151]), ((V)(2.4)), Call(cl_19, V.Undef, ((V)((ToNum(u_522) * 2D))), ((V)(0D)), ((V)(1D)))), ringG_57);
return default;
}, 1, "", true));
hx_526 = s_498.Get(0);
hy_527 = ((ToNum(s_498.Get(1)) - ((CS_60 * ToNum(s_498.Get(2))) * 0.95)) - 26D);
op_528 = Call(cl_19, V.Undef, ((V)((ToNum(u_522) * 2.5))), ((V)(0D)), ((V)(1D)));
tip_529 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[46], _ln[46], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, hx_526)).S(" ").V(Call(r2_21, V.Undef, ((V)(hy_527)))).S(")").End())), Call(r2_21, V.Undef, op_528)), tipG_59);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[47], _ln[47], Call(r2_21, V.Undef, Call(lerp_20, V.Undef, ((V)(44D)), ((V)(19D)), ((V)(Min(1D, ToNum(u_522)))))), ((V)("none")), GetC(A_523, "c", ref _ic503[152]), Call(r2_21, V.Undef, Call(lerp_20, V.Undef, ((V)(2D)), ((V)(4D)), ((V)(Min(1D, ToNum(u_522)))))), ((V)(0.9))), tip_529);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[48], _ln[48], ((V)("M-6 16L0 24L6 16Z")), ((V)("#ffffff"))), tip_529);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[49], _ln[49], ((V)(18D)), ((V)("#ffffff")), GetC(A_523, "c", ref _ic503[153]), ((V)(3D))), tip_529);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[50], _ln[50], ((V)(5D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(11.5)), GetC(A_523, "c", ref _ic503[155])), tip_529), "textContent", GetC(A_523, "t", ref _ic503[154]), ref _ic503[156]);
InvokeC(Object_keys(btn_71), "forEach", ref _mc505[93], Fn((V _arrowThis551, int _argc544, V k_550, V _a547, V _a548, V _a549, V[] _rest545) => {
IC[] _ic552 = _ic;
SetC(GetC(GetK(btn_71, k_550), "style", ref _ic552[159]), "background", ((V)(((SEq(k_550, GetC(m_500, "act", ref _ic552[158])) && GtN(u_522, 0.5)) ? JsStrBuf.Begin().V(GetC(A_523, "c", ref _ic552[157])).S("22").End() : "#ffffff"))), ref _ic552[160]);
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
