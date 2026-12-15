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
_ic = NewIC(96);
_mc = NewMC(63);
_sh = new Shape[47];
_ln = new string[][] {
new string[] { "c", "t", "k" },
new string[] { "c", "t", "k" },
new string[] { "c", "t", "k" },
new string[] { "hop", "split", "leap" },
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
new string[] { "style" },
new string[] { "aria-label", "style" },
new string[] { "style" },
new string[] { "z", "row" },
new string[] { "pf", "gd", "late" },
new string[] { "z", "row" },
new string[] { "lap", "hearts", "mi", "phase", "due", "act" },
new string[] { "sub" },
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
MC[] _mc413 = _mc;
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
InvokeC(YG_16, "add", ref _mc413[62], NewObj(12).Put("id", ((V)("hop"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Hopscotch"))).Put("item", ((V)("Hopscotch Court"))).Put("color", ((V)("#ff7fc0"))).Put("icon", ICON_23).Put("stars", Arr(((V)(180D)), ((V)(420D)), ((V)(700D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Pink = Hop \u00b7 Blue = Split \u00b7 Yellow = Leap over the stone"))).Put("how", Arr(((V)("Press the move as the ring closes on the next square.")), ((V)("Pink Hop for one square, blue Split for the double squares, yellow Leap over the stone.")), ((V)("Keys: \u2190 hop \u00b7 \u2193 split \u00b7 \u2191 leap. 3 hearts: how many laps can you go? The beat speeds up each lap.")))).Put("make", Fn((V _self35, int _argc36, V ctx_42, V _a39, V _a40, V _a41, V[] _rest37) => {
MC[] _mc158 = _mc;
IC[] _ic193 = _ic;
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
V bar_65 = default;
V btn_66 = default;
V lastHop_67 = default;
double lap_68 = 0;
double beat_69 = 0;
double hearts_70 = 0;
V moves_71 = default;
double mi_72 = 0;
V t0_73 = default;
V tNow_74 = default;
V cur_75 = default;
V hopA_76 = default;
JsStrBuf phase_77 = null;
V ph0_78 = default;
V stone_79 = default;
double combo_80 = 0;
double stumbles_81 = 0;
double perfect_82 = 0;
V STONES_83 = default;
V WIN_84 = default;
V plan_85 = default;
V drawStone_86 = default;
V judge_87 = default;
V press_88 = default;
V api_89 = default;
if (_self35.IsNullish) _self35 = GlobalV;
plan_85 = Fn((V _self90, int _argc91, V _a93, V _a94, V _a95, V _a96, V[] _rest92) => {
MC[] _mc99 = _mc;
IC[] _ic98 = _ic;
double r_97 = 0;
if (_self90.IsNullish) _self90 = GlobalV;
stone_79 = (Lt(((V)(lap_68)), GetLen(STONES_83)) ? GetIdx(STONES_83, lap_68) : GetIdx(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(4D))), System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic98[5]), "random", ref _mc99[0])) * 4D))));
moves_71 = Arr();
r_97 = (-1D);
while ((r_97 < 7D)) {
double nx_100 = 0;
V a_101 = default;
nx_100 = (r_97 + 1D);
a_101 = V.Undef;
if (SEqN(stone_79, nx_100)) {
nx_100++;
a_101 = ((V)("leap"));
} else {
a_101 = ((V)((SEqN(GetLen(GetIdx(ROWS_24, nx_100)), 2D) ? "split" : "hop")));
}
PushC(moves_71, ref _mc99[1], Lit(ref _sh[4], _ln[4], ((V)(nx_100)), a_101, ((V)(0D)), ((V)(0D))));
r_97 = nx_100;
}
beat_69 = Max(420D, (950D * Pow(0.87, lap_68)));
t0_73 = Add(tNow_74, ((V)((beat_69 * 2D))));
InvokeC(moves_71, "forEach", ref _mc99[2], Fn((V _arrowThis110, int _argc102, V m_108, V i_109, V _a106, V _a107, V[] _rest103) => {
IC[] _ic111 = _ic;
return SetC(m_108, "due", Add(t0_73, ((V)((beat_69 * ToNum(i_109))))), ref _ic111[6]);
}, 2, "", true));
mi_72 = 0D;
Call(drawStone_86, V.Undef);
InvokeC(ctx_42, "hearts", ref _mc99[3], ((V)(hearts_70)));
InvokeC(ctx_42, "timer", ref _mc99[4], ((V)(ToStrS(((V)(lap_68))))), ((V)("hop")));
return default;
}, 0, "plan", false);
drawStone_86 = Fn((V _self112, int _argc113, V _a115, V _a116, V _a117, V _a118, V[] _rest114) => {
IC[] _ic122 = _ic;
V c_119 = default;
Tup s_120 = default;
double k_121 = 0;
if (_self112.IsNullish) _self112 = GlobalV;
SetC(stoneG_56, "innerHTML", ((V)("")), ref _ic122[7]);
c_119 = GetI(GetK(cells_55, stone_79), 0);
s_120 = CallT(P_47, V.Undef, GetC(c_119, "x", ref _ic122[8]), ((V)(0D)), GetC(c_119, "z", ref _ic122[9]));
k_121 = (ToNum(s_120.Get(2)) / 245.7);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[5], _ln[5], Call(r2_21, V.Undef, s_120.Get(0)), Call(r2_21, V.Undef, Add(s_120.Get(1), ((V)((2D * k_121))))), Call(r2_21, V.Undef, ((V)((11D * k_121)))), Call(r2_21, V.Undef, ((V)((4.2 * k_121)))), ((V)("#6f7480"))), stoneG_56);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[6], _ln[6], Call(r2_21, V.Undef, s_120.Get(0)), Call(r2_21, V.Undef, s_120.Get(1)), Call(r2_21, V.Undef, ((V)((10D * k_121)))), Call(r2_21, V.Undef, ((V)((4.6 * k_121)))), ((V)("#9aa0ab"))), stoneG_56);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[7], _ln[7], Call(r2_21, V.Undef, ((V)((ToNum(s_120.Get(0)) - (3D * k_121))))), Call(r2_21, V.Undef, ((V)((ToNum(s_120.Get(1)) - (1.4 * k_121))))), Call(r2_21, V.Undef, ((V)((4D * k_121)))), Call(r2_21, V.Undef, ((V)((1.6 * k_121)))), ((V)("#c9ced6"))), stoneG_56);
return default;
}, 0, "drawStone", false);
judge_87 = Fn((V _self123, int _argc124, V m_130, V act_131, V dt_132, V _a129, V[] _rest125) => {
MC[] _mc139 = _mc;
IC[] _ic138 = _ic;
V ok_133 = default;
double a_134 = 0;
V txt_135 = default;
V col_136 = default;
double pts_137 = 0;
if (_self123.IsNullish) _self123 = GlobalV;
SetC(m_130, "done", ((V)(1D)), ref _ic138[10]);
mi_72++;
ok_133 = (SEq(act_131, GetC(m_130, "act", ref _ic138[11])) ? V.True : V.False);
a_134 = System.Math.Abs(ToNum(dt_132));
txt_135 = V.Undef;
col_136 = V.Undef;
pts_137 = 0D;
if (!(Truthy(ok_133))) {
txt_135 = ((V)((Truthy(act_131) ? "Oops!" : "Miss!")));
col_136 = ((V)("#ff7a8a"));
hearts_70--;
combo_80 = 0D;
stumbles_81 = 1D;
InvokeC(SFX_22, "miss", ref _mc139[5]);
} else {
if (Lt(((V)(a_134)), GetC(Call(WIN_84, V.Undef), "pf", ref _ic138[12]))) {
txt_135 = ((V)("Perfect!"));
col_136 = ((V)("#ffe36e"));
pts_137 = 30D;
perfect_82++;
} else {
if (Lt(((V)(a_134)), GetC(Call(WIN_84, V.Undef), "gd", ref _ic138[13]))) {
txt_135 = ((V)("Good"));
col_136 = ((V)("#8fe0ff"));
pts_137 = 15D;
} else {
txt_135 = ((V)("OK"));
col_136 = ((V)("#ffffff"));
pts_137 = 5D;
}
}
}
if (Truthy(ok_133)) {
combo_80++;
pts_137 = (pts_137 + Min(20D, (System.Math.Floor((combo_80 / 4D)) * 5D)));
InvokeC(SFX_22, "pop", ref _mc139[6]);
}
if (NumTruthy(pts_137)) {
InvokeC(ctx_42, "add", ref _mc139[7], ((V)(pts_137)));
}
InvokeC(ctx_42, "toast", ref _mc139[8], ((V)(JsStrBuf.Begin().V(txt_135).S((Truthy((ok_133 is var _t140 && !Truthy(_t140) ? _t140 : ((combo_80 >= 8D) ? V.True : V.False))) ? JsStrBuf.Begin().S(" x").N(combo_80).End() : "")).End())), ((V)(JX_61)), ((V)(JY_62)), col_136);
InvokeC(ctx_42, "hearts", ref _mc139[9], ((V)(Max(0D, hearts_70))));
hopA_76 = Lit(ref _sh[8], _ln[8], GetC(cur_75, "z", ref _ic138[14]), GetC(GetI(GetK(cells_55, GetC(m_130, "row", ref _ic138[15])), 0), "z", ref _ic138[16]), GetC(m_130, "row", ref _ic138[17]), GetC(m_130, "act", ref _ic138[18]), tNow_74, ((V)((Min(420D, (beat_69 * 0.7)) * (SEqS(GetC(m_130, "act", ref _ic138[19]), "leap") ? 1.2 : 1D)))), (!(Truthy(ok_133)) ? V.True : V.False));
SetC(cur_75, "row", GetC(m_130, "row", ref _ic138[20]), ref _ic138[21]);
if ((hearts_70 <= 0D)) {
phase_77.Set("over");
ph0_78 = tNow_74;
}
return default;
}, 3, "judge", false);
press_88 = Fn((V _self141, int _argc142, V k_148, V _a145, V _a146, V _a147, V[] _rest143) => {
MC[] _mc152 = _mc;
IC[] _ic151 = _ic;
V m_149 = default;
double dt_150 = 0;
if (_self141.IsNullish) _self141 = GlobalV;
if ((!(Truthy(GetC(ctx_42, "playing", ref _ic151[22]))) || !string.Equals(phase_77.Str, "run"))) {
return default;
}
m_149 = GetIdx(moves_71, mi_72);
if (!(Truthy(m_149))) {
return default;
}
dt_150 = (ToNum(tNow_74) - ToNum(GetC(m_149, "due", ref _ic151[23])));
if ((dt_150 < (-ToNum(GetC(Call(WIN_84, V.Undef), "late", ref _ic151[24]))))) {
InvokeC(SFX_22, "tap", ref _mc152[10]);
return default;
}
Call(judge_87, V.Undef, m_149, k_148, ((V)(dt_150)));
return default;
}, 1, "press", false);
{ V _t153 = ctx_42;
if (_t153.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t153));
{ V _t154 = Get(_t153, "bg");
bg_43 = _t154; }
{ V _t155 = Get(_t153, "fg");
fg_44 = _t155; }
{ V _t156 = Get(_t153, "W");
W_45 = _t156; }
{ V _t157 = Get(_t153, "H");
H_46 = _t157; } }
P_47 = InvokeC(YG_16, "cam", ref _mc158[11], ((V)(2D)), ((V)(2.2)), ((V)(95D)), ((V)(125D)));
Z0_48 = 0.35;
RL_49 = 0.5;
SW_50 = 0.5;
InvokeC(YG_16, "yard", ref _mc158[12], bg_43, Lit(ref _sh[9], _ln[9], ((V)(150D)), (false ? V.True : V.False)));
rowZ_51 = Fn((V _arrowThis166, int _argc159, V i_165, V _a162, V _a163, V _a164, V[] _rest160) => {
return ((V)((Z0_48 + (RL_49 * ToNum(Add(i_165, ((V)(0.5))))))));
}, 1, "", true);
quad_52 = Fn((V _arrowThis176, int _argc167, V pts_173, V a_174, V p_175, V _a172, V[] _rest168) => {
MC[] _mc186 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_173, "map", ref _mc186[13], Fn((V _arrowThis184, int _argc177, V q_183, V _a180, V _a181, V _a182, V[] _rest178) => {
Tup s_185 = default;
s_185 = CallT(P_47, V.Undef, GetI(q_183, 0), ((V)(0D)), GetI(q_183, 1));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_185.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_185.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc186[14], ((V)("L")))).S("Z").End()))), a_174), (p_175 is var _t187 && Truthy(_t187) ? _t187 : bg_43));
}, 3, "", true);
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.95))), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)(5.2))), Arr(((V)((-0.95))), ((V)(5.2)))), Lit(ref _sh[11], _ln[11], ((V)("#e8e1d5"))));
{
double z_188 = 0;
z_188 = (-0.4);
while (true) {
if (!((z_188 < 5.2))) break;
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.86))), ((V)((z_188 + 0.012)))), Arr(((V)(0.86)), ((V)((z_188 + 0.012)))), Arr(((V)(0.86)), ((V)((z_188 + 0.026)))), Arr(((V)((-0.86))), ((V)((z_188 + 0.026))))), Lit(ref _sh[12], _ln[12], ((V)("#faf6ef"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.86))), ((V)(z_188))), Arr(((V)(0.86)), ((V)(z_188))), Arr(((V)(0.86)), ((V)((z_188 + 0.012)))), Arr(((V)((-0.86))), ((V)((z_188 + 0.012))))), Lit(ref _sh[13], _ln[13], ((V)("#9f9483"))));
z_188 = (z_188 + 0.6);
}
}
{
V rnd_190 = default;
JsStrBuf d_191 = null;
JsStrBuf e_192 = null;
rnd_190 = InvokeC(GetC(YG_16, "ST", ref _ic193[25]), "rnd", ref _mc158[15], ((V)(31D)));
d_191 = JsStrBuf.Local("");
e_192 = JsStrBuf.Local("");
{
double i_194 = 0;
i_194 = 0D;
while (true) {
if (!((i_194 < 90D))) break;
Tup s_196 = default;
V r_197 = default;
s_196 = CallT(P_47, V.Undef, ((V)(((-0.84) + (ToNum(Call(rnd_190, V.Undef)) * 1.68)))), ((V)(0D)), ((V)(((-0.3) + (ToNum(Call(rnd_190, V.Undef)) * 5.4)))));
r_197 = Call(r2_21, V.Undef, ((V)((((0.6 + (ToNum(Call(rnd_190, V.Undef)) * 0.8)) * ToNum(s_196.Get(2))) / 245.7))));
if (NumTruthy((i_194 % 3D))) {
d_191.V(InvokeC(GetC(YG_16, "ST", ref _ic193[26]), "C", ref _mc158[16], s_196.Get(0), s_196.Get(1), r_197));
} else {
e_192.V(InvokeC(GetC(YG_16, "ST", ref _ic193[27]), "C", ref _mc158[17], s_196.Get(0), s_196.Get(1), r_197));
}
i_194++;
}
}
InvokeC(GetC(YG_16, "ST", ref _ic193[28]), "P", ref _mc158[18], bg_43, ((V)(d_191.Str)), ((V)("#cbc1b0")));
InvokeC(GetC(YG_16, "ST", ref _ic193[29]), "P", ref _mc158[19], bg_43, ((V)(e_192.Str)), ((V)("#fbf8f2")));
}
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc158[20], Fn((V _arrowThis205, int _argc198, V sd_204, V _a201, V _a202, V _a203, V[] _rest199) => {
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_204) * 0.86))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_204) * 0.95))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_204) * 0.95))), ((V)(5.2))), Arr(((V)((ToNum(sd_204) * 0.86))), ((V)(5.2)))), Lit(ref _sh[14], _ln[14], ((V)("#f8f4ec"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_204) * 0.855))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_204) * 0.875))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_204) * 0.875))), ((V)(5.2))), Arr(((V)((ToNum(sd_204) * 0.855))), ((V)(5.2)))), Lit(ref _sh[15], _ln[15], ((V)("#c3b8a5"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_204) * 0.945))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_204) * 0.965))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_204) * 0.965))), ((V)(5.2))), Arr(((V)((ToNum(sd_204) * 0.945))), ((V)(5.2)))), Lit(ref _sh[16], _ln[16], ((V)("#7d7262"))));
return default;
}, 1, "", true));
court_53 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
chalk_54 = Lit(ref _sh[17], _ln[17], ((V)("none")), ((V)("#ffffff")), ((V)(2.2)), ((V)("round")), ((V)(0.92)));
cells_55 = Arr();
InvokeC(ROWS_24, "forEach", ref _mc158[25], Fn((V _arrowThis214, int _argc206, V r_212, V i_213, V _a210, V _a211, V[] _rest207) => {
MC[] _mc223 = _mc;
double z0_215 = 0;
double z1_216 = 0;
z0_215 = (Z0_48 + (RL_49 * ToNum(i_213)));
z1_216 = (z0_215 + RL_49);
if (SEqS(GetI(r_212, 0), "HOME")) {
JsStrBuf d_217 = null;
double n_218 = 0;
d_217 = JsStrBuf.Local("");
n_218 = 20D;
{
double k_219 = 0;
k_219 = 0D;
while (true) {
if (!((k_219 <= n_218))) break;
double a_221 = 0;
Tup s_222 = default;
a_221 = ((System.Math.PI * k_219) / n_218);
s_222 = CallT(P_47, V.Undef, ((V)((((-FdLibm.Cos(a_221)) * SW_50) * 0.9))), ((V)(0D)), ((V)((z0_215 + ((FdLibm.Sin(a_221) * RL_49) * 1.3)))));
d_217.S((NumTruthy(k_219) ? "L" : "M")).V(Call(r2_21, V.Undef, s_222.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_222.Get(1)));
k_219++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[18], _ln[18], ((V)(string.Concat(d_217.Str, "Z"))), GetK(COL_25, i_213), ((V)(0.75))), court_53);
Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[19], _ln[19], ((V)(string.Concat(d_217.Str, "Z")))), chalk_54), court_53);
PushC(cells_55, ref _mc223[21], Arr(Lit(ref _sh[20], _ln[20], ((V)(0D)), ((V)((z0_215 + (RL_49 * 0.55)))))));
} else {
V xs_224 = default;
xs_224 = (SEqN(GetLen(r_212), 2D) ? Arr(Arr(((V)((-SW_50))), ((V)(0D))), Arr(((V)(0D)), ((V)(SW_50)))) : Arr(Arr(((V)(((-SW_50) / 2D))), ((V)((SW_50 / 2D))))));
PushC(cells_55, ref _mc223[23], InvokeC(xs_224, "map", ref _mc223[22], Fn((V _arrowThis236, int _argc225, V _a227, V _a228, V _a229, V _a230, V[] _rest226) => {
V a_233 = default;
V b_235 = default;
{ V _t231 = ListOf(_a227);
{ V _t232 = GetIdx(_t231, 0D);
a_233 = _t232; }
{ V _t234 = GetIdx(_t231, 1D);
b_235 = _t234; }
}
Call(quad_52, V.Undef, Arr(Arr(a_233, ((V)(z0_215))), Arr(b_235, ((V)(z0_215))), Arr(b_235, ((V)(z1_216))), Arr(a_233, ((V)(z1_216)))), Lit(ref _sh[21], _ln[21], GetK(COL_25, i_213), ((V)(0.75))), court_53);
Call(quad_52, V.Undef, Arr(Arr(a_233, ((V)(z0_215))), Arr(b_235, ((V)(z0_215))), Arr(b_235, ((V)(z1_216))), Arr(a_233, ((V)(z1_216)))), chalk_54, court_53);
return Lit(ref _sh[22], _ln[22], ((V)((ToNum(Add(a_233, b_235)) / 2D))), ((V)(((z0_215 + z1_216) / 2D))));
return default;
}, 1, "", true)));
}
InvokeC(r_212, "forEach", ref _mc223[24], Fn((V _arrowThis245, int _argc237, V lb_243, V j_244, V _a241, V _a242, V[] _rest238) => {
IC[] _ic250 = _ic;
V c_246 = default;
Tup s_247 = default;
double k_248 = 0;
c_246 = (GetK(GetK(cells_55, i_213), j_244) is var _t249 && Truthy(_t249) ? _t249 : GetI(GetK(cells_55, i_213), 0));
s_247 = CallT(P_47, V.Undef, GetC(c_246, "x", ref _ic250[30]), ((V)(0D)), GetC(c_246, "z", ref _ic250[31]));
k_248 = (ToNum(s_247.Get(2)) / 245.7);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[23], _ln[23], ((V)(0D)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, s_247.Get(0))).S(" ").V(Call(r2_21, V.Undef, Add(s_247.Get(1), ((V)((6D * k_248)))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_248 * 1.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((k_248 * 0.62))))).S(")").End())), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)((SEqS(lb_243, "HOME") ? 20D : 30D))), ((V)("#ffffff")), ((V)(0.9))), court_53), "textContent", lb_243, ref _ic250[32]);
return default;
}, 2, "", true));
return default;
}, 2, "", true));
{
double i_251 = 0;
i_251 = 0D;
while (true) {
if (!((i_251 < 8D))) break;
Tup s_253 = default;
s_253 = CallT(P_47, V.Undef, ((V)(((NumTruthy((i_251 % 2D)) ? 1D : (-1D)) * (0.62 + ((i_251 * 0.07) % 0.2))))), ((V)(0D)), ((V)((0.5 + (i_251 * 0.55)))));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[24], _ln[24], Call(r2_21, V.Undef, s_253.Get(0)), Call(r2_21, V.Undef, s_253.Get(1)), Call(r2_21, V.Undef, ((V)(((9D * ToNum(s_253.Get(2))) / 245.7)))), Call(r2_21, V.Undef, ((V)(((3D * ToNum(s_253.Get(2))) / 245.7)))), GetIdx(COL_25, i_251), ((V)(0.4))), court_53);
i_251++;
}
}
{
Tup s_254 = default;
s_254 = CallT(P_47, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(0.15)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[25], _ln[25], Call(r2_21, V.Undef, ((V)((ToNum(s_254.Get(0)) - 9D)))), Call(r2_21, V.Undef, ((V)((ToNum(s_254.Get(1)) - 3D)))), ((V)(18D)), ((V)(6D)), ((V)(3D)), ((V)("#ff8fc8")), ((V)(JsStrBuf.Begin().S("rotate(-20 ").V(Call(r2_21, V.Undef, s_254.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_254.Get(1))).S(")").End()))), court_53);
}
stoneG_56 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
ringG_57 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
shG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
tipG_59 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_44);
CS_60 = 1.25;
JX_61 = (ToNum(W_45) * 0.22);
JY_62 = (ToNum(H_46) * 0.6);
me_63 = InvokeC(ctx_42, "creature", ref _mc158[26], GetC(ctx_42, "playerKey", ref _ic193[33]), Lit(ref _sh[26], _ln[26], ((V)(180D))));
meSh_64 = Invoke(YG_16, "shadow", shG_58, ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(0.2)));
bar_65 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[27], _ln[27], ((V)("position:absolute;left:auto;right:2.5%;width:40%;bottom:4%;display:flex;gap:3%;justify-content:center;pointer-events:none;z-index:6;"))), InvokeC(GetC(GetC(ctx_42, "crl", ref _ic193[34]), "parentNode", ref _ic193[35]), "querySelector", ref _mc158[27], ((V)(".yg-hud"))));
btn_66 = NewObj(0).V;
InvokeC(ctx_42, "hint", ref _mc158[28], ((V)("")));
InvokeC(Object_keys(ACT_26), "forEach", ref _mc158[32], Fn((V _arrowThis262, int _argc255, V k_261, V _a258, V _a259, V _a260, V[] _rest256) => {
MC[] _mc292 = _mc;
IC[] _ic265 = _ic;
V b_263 = default;
V ic_264 = default;
b_263 = Call(D_18, V.Undef, ((V)("button")), Lit(ref _sh[28], _ln[28], GetC(GetK(ACT_26, k_261), "t", ref _ic265[36]), ((V)(JsStrBuf.Begin().S("pointer-events:auto;flex:1;max-width:30%;aspect-ratio:1.65;border:0;border-radius:22%;background:#ffffff;color:").V(GetC(GetK(ACT_26, k_261), "c", ref _ic265[37])).S(";font:700 clamp(12px,4.6cqw,20px)/1 Fredoka,sans-serif;box-shadow:0 1.2cqw 0 ").V(GetC(GetK(ACT_26, k_261), "c", ref _ic265[38])).S(";cursor:pointer;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:4%;touch-action:none;").End()))), bar_65);
ic_264 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[29], _ln[29], ((V)("width:46%;height:46%;"))), b_263);
SetC(ic_264, "innerHTML", ((V)((SEqS(k_261, "hop") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"12\" cy=\"13\" rx=\"4.5\" ry=\"6.5\" fill=\"currentColor\"/><circle cx=\"9\" cy=\"4.5\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"12.5\" cy=\"3.6\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"15.6\" cy=\"4.8\" r=\"1.5\" fill=\"currentColor\"/></svg>" : (SEqS(k_261, "split") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"6.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><ellipse cx=\"17.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><circle cx=\"5\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"8\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"16\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"19\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/></svg>" : "<svg viewBox=\"0 0 24 24\"><path d=\"M3 19Q12 -2 21 19\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><path d=\"M17.5 16.5L21 19.5L22 15\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><ellipse cx=\"12\" cy=\"20\" rx=\"4\" ry=\"2\" fill=\"#8a8f99\"/></svg>")))), ref _ic265[39]);
Call(D_18, V.Undef, ((V)("div")), NewObj(0).V, b_263, GetC(GetK(ACT_26, k_261), "t", ref _ic265[40]));
InvokeC(b_263, "addEventListener", ref _mc292[31], ((V)("pointerdown")), Fn((V _arrowThis273, int _argc266, V e_272, V _a269, V _a270, V _a271, V[] _rest267) => {
MC[] _mc274 = _mc;
IC[] _ic275 = _ic;
InvokeC(e_272, "preventDefault", ref _mc274[29]);
InvokeC(e_272, "stopPropagation", ref _mc274[30]);
Call(press_88, V.Undef, k_261);
SetC(GetC(b_263, "style", ref _ic275[41]), "transform", ((V)("translateY(3px)")), ref _ic275[42]);
Call(GV("setTimeout", ref _ic275[47]), V.Undef, Fn((V _arrowThis290, int _argc284, V _a286, V _a287, V _a288, V _a289, V[] _rest285) => {
IC[] _ic291 = _ic;
return SetC(GetC(b_263, "style", ref _ic291[45]), "transform", ((V)("")), ref _ic291[46]);
}, 0, "", true), ((V)(90D)));
return default;
}, 1, "", true));
SetK(btn_66, k_261, b_263);
return default;
}, 1, "", true));
lastHop_67 = V.Null;
lap_68 = 0D;
beat_69 = 760D;
hearts_70 = 3D;
moves_71 = Arr();
mi_72 = 0D;
t0_73 = ((V)(0D));
tNow_74 = ((V)(0D));
cur_75 = Lit(ref _sh[30], _ln[30], ((V)(0.2)), ((V)((-1D))));
hopA_76 = V.Null;
phase_77 = new JsStrBuf("idle");
ph0_78 = ((V)(0D));
stone_79 = ((V)(0D));
combo_80 = 0D;
stumbles_81 = 0D;
perfect_82 = 0D;
STONES_83 = Arr(((V)(6D)), ((V)(4D)), ((V)(2D)), ((V)(1D)), ((V)(0D)));
WIN_84 = Fn((V _arrowThis299, int _argc293, V _a295, V _a296, V _a297, V _a298, V[] _rest294) => {
return Lit(ref _sh[31], _ln[31], ((V)(Max(70D, (110D - (8D * lap_68))))), ((V)(Max(130D, (200D - (12D * lap_68))))), ((V)(Max(200D, (280D - (15D * lap_68))))));
}, 0, "", true);
api_89 = NewObj(7).Put("start", Fn((V _self300, int _argc301, V _a303, V _a304, V _a305, V _a306, V[] _rest302) => {
MC[] _mc307 = _mc;
if (_self300.IsNullish) _self300 = GlobalV;
lap_68 = 0D;
hearts_70 = 3D;
combo_80 = 0D;
perfect_82 = 0D;
cur_75 = Lit(ref _sh[32], _ln[32], ((V)(0.2)), ((V)((-1D))));
hopA_76 = V.Null;
phase_77.Set("run");
Call(plan_85, V.Undef);
InvokeC(me_63, "yaw", ref _mc307[33], ((V)(180D)));
return default;
}, 0, "start", false)).Put("key", Fn((V _self308, int _argc309, V k_315, V dn_316, V _a313, V _a314, V[] _rest310) => {
MC[] _mc320 = _mc;
IC[] _ic319 = _ic;
if (_self308.IsNullish) _self308 = GlobalV;
if (!(Truthy(dn_316))) {
return default;
}
{
foreach (V _k317 in ForInKeys(ACT_26)) {
V a_318 = default;
a_318 = _k317;
if (Truthy(InvokeC(GetC(GetK(ACT_26, a_318), "k", ref _ic319[48]), "includes", ref _mc320[34], k_315))) {
Call(press_88, V.Undef, a_318);
return (true ? V.True : V.False);
}
}
}
return default;
}, 2, "key", false)).Put("down", Fn((V _self321, int _argc322, V _a324, V _a325, V _a326, V _a327, V[] _rest323) => {
if (_self321.IsNullish) _self321 = GlobalV;

return default;
}, 0, "down", false)).Put("_press", press_88).Put("_state", Fn((V _arrowThis334, int _argc328, V _a330, V _a331, V _a332, V _a333, V[] _rest329) => {
IC[] _ic335 = _ic;
return Lit(ref _sh[33], _ln[33], ((V)(lap_68)), ((V)(hearts_70)), ((V)(mi_72)), ((V)(phase_77.Str)), (GetIdx(moves_71, mi_72) is var _t336 && !Truthy(_t336) ? _t336 : ((V)(Round((ToNum(GetC(GetIdx(moves_71, mi_72), "due", ref _ic335[49])) - ToNum(tNow_74)))))), (GetIdx(moves_71, mi_72) is var _t337 && !Truthy(_t337) ? _t337 : GetC(GetIdx(moves_71, mi_72), "act", ref _ic335[50])));
}, 0, "_state", true)).Put("celebrate", Fn((V _self338, int _argc339, V st_345, V _a342, V _a343, V _a344, V[] _rest340) => {
MC[] _mc346 = _mc;
if (_self338.IsNullish) _self338 = GlobalV;
InvokeC(me_63, "yaw", ref _mc346[35], ((V)(0D)));
InvokeC(me_63, "play", ref _mc346[36], ((V)((GeN(st_345, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self347, int _argc348, V dt_354, V t_355, V _a352, V _a353, V[] _rest349) => {
MC[] _mc366 = _mc;
IC[] _ic364 = _ic;
V z_356 = default;
double lift_357 = 0;
V E_358 = default;
Tup s_359 = default;
Tup g_360 = default;
V m_361 = default;
if (_self347.IsNullish) _self347 = GlobalV;
tNow_74 = t_355;
if (string.Equals(phase_77.Str, "run")) {
V m_362 = default;
double bi_363 = 0;
m_362 = GetIdx(moves_71, mi_72);
if (Truthy((m_362 is var _t365 && !Truthy(_t365) ? _t365 : (Gt(t_355, Add(GetC(m_362, "due", ref _ic364[51]), GetC(Call(WIN_84, V.Undef), "late", ref _ic364[52]))) ? V.True : V.False)))) {
Call(judge_87, V.Undef, m_362, V.Null, ((V)(999D)));
}
bi_363 = System.Math.Floor(((ToNum(t_355) - ToNum(t0_73)) / beat_69));
if ((!SEqN(GetC(api_89, "_bi", ref _ic364[53]), bi_363) && (bi_363 >= (-2D)))) {
SetC(api_89, "_bi", ((V)(bi_363)), ref _ic364[54]);
if ((bi_363 < 0D)) {
InvokeC(SFX_22, "tick", ref _mc366[37]);
}
}
if ((Ge(((V)(mi_72)), GetLen(moves_71)) && !(Truthy(hopA_76)))) {
phase_77.Set("lap");
ph0_78 = t_355;
lap_68++;
InvokeC(ctx_42, "timer", ref _mc366[38], ((V)(ToStrS(((V)(lap_68))))), ((V)("hop")));
InvokeC(ctx_42, "add", ref _mc366[39], ((V)((50D + (lap_68 * 10D)))));
Invoke(ctx_42, "toast", ((V)(JsStrBuf.Begin().S("Lap ").N(lap_68).S("!").End())), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.36))), ((V)("#ffe36e")), (true ? V.True : V.False));
InvokeC(SFX_22, "score", ref _mc366[40]);
InvokeC(me_63, "yaw", ref _mc366[41], ((V)(0D)));
InvokeC(me_63, "play", ref _mc366[42], ((V)("happy")));
}
}
if (string.Equals(phase_77.Str, "lap")) {
double u_367 = 0;
u_367 = ((ToNum(t_355) - ToNum(ph0_78)) / 1000D);
if (((u_367 > 1.2) && (u_367 < 1.95))) {
SetC(cur_75, "z", Call(lerp_20, V.Undef, GetC(GetI(GetI(cells_55, 7), 0), "z", ref _ic364[55]), ((V)(0.2)), InvokeC(YG_16, "SM", ref _mc366[43], ((V)(((u_367 - 1.2) / 0.75))))), ref _ic364[56]);
InvokeC(me_63, "yaw", ref _mc366[44], ((V)(0D)));
InvokeC(me_63, "walk", ref _mc366[45], ((V)((ToNum(dt_354) * 1.8))), ((V)(1D)), ((V)(0D)));
}
if ((u_367 >= 1.95)) {
InvokeC(me_63, "yaw", ref _mc366[46], ((V)(180D)));
InvokeC(me_63, "play", ref _mc366[47], ((V)("idle")));
SetC(cur_75, "z", ((V)(0.2)), ref _ic364[57]);
SetC(cur_75, "row", ((V)((-1D))), ref _ic364[58]);
phase_77.Set("run");
Call(plan_85, V.Undef);
InvokeC(ctx_42, "toast", ref _mc366[48], ((V)(((lap_68 < 6D) ? "Faster!" : "Keep going!"))), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.45))), ((V)("#ffffff")));
}
}
if (((string.Equals(phase_77.Str, "over") && ((ToNum(t_355) - ToNum(ph0_78)) > 300D)) && !(Truthy(GetC(api_89, "_fin", ref _ic364[59]))))) {
SetC(api_89, "_fin", ((V)(1D)), ref _ic364[60]);
if ((hearts_70 <= 0D)) {
InvokeC(me_63, "yaw", ref _mc366[49], ((V)(0D)));
InvokeC(me_63, "play", ref _mc366[50], ((V)("surprised")));
InvokeC(ctx_42, "finish", ref _mc366[51], Lit(ref _sh[34], _ln[34], ((V)(JsStrBuf.Begin().N(lap_68).S(" lap").S(((lap_68 == 1D) ? "" : "s")).S(" \u00b7 ").N(perfect_82).S(" perfect").End()))));
}
}
z_356 = GetC(cur_75, "z", ref _ic364[61]);
lift_357 = 0D;
E_358 = NewObj(0).V;
if (Truthy(hopA_76)) {
V u_368 = default;
double su_369 = 0;
double land_370 = 0;
double hh_371 = 0;
double sq_372 = 0;
u_368 = Call(cl_19, V.Undef, ((V)(((ToNum(t_355) - ToNum(GetC(hopA_76, "t0", ref _ic364[62]))) / ToNum(GetC(hopA_76, "dur", ref _ic364[63]))))), ((V)(0D)), ((V)(1D)));
su_369 = FdLibm.Sin((ToNum(u_368) * System.Math.PI));
land_370 = (GtN(u_368, 0.86) ? ((ToNum(u_368) - 0.86) / 0.14) : 0D);
z_356 = Call(lerp_20, V.Undef, GetC(hopA_76, "from", ref _ic364[64]), GetC(hopA_76, "to", ref _ic364[65]), InvokeC(YG_16, "SM", ref _mc366[52], u_368));
hh_371 = (SEqS(GetC(hopA_76, "act", ref _ic364[67]), "leap") ? 0.5 : (SEqS(GetC(hopA_76, "act", ref _ic364[66]), "split") ? 0.3 : 0.26));
lift_357 = (su_369 * hh_371);
sq_372 = (((-0.1) * su_369) + (0.14 * land_370));
E_358 = (SEqS(GetC(hopA_76, "act", ref _ic364[69]), "split") ? Lit(ref _sh[35], _ln[35], ((V)((40D + (70D * su_369)))), ((V)((40D + (70D * su_369)))), ((V)((0.75 * ToNum(Call(cl_19, V.Undef, ((V)(((ToNum(u_368) - 0.45) / 0.4))), ((V)(0D)), ((V)(1D))))))), ((V)((3D * su_369))), ((V)((3D * su_369))), ((V)(sq_372))) : (SEqS(GetC(hopA_76, "act", ref _ic364[68]), "leap") ? Lit(ref _sh[36], _ln[36], ((V)((40D + (110D * su_369)))), ((V)((40D + (110D * su_369)))), ((V)((9D * su_369))), ((V)((9D * su_369))), ((V)((10D * su_369))), ((V)((((-0.12) * su_369) + (0.16 * land_370))))) : Lit(ref _sh[37], _ln[37], ((V)((30D + (75D * su_369)))), ((V)((30D + (45D * su_369)))), ((V)((8D * su_369))), ((V)((1.5 * su_369))), ((V)((6D * su_369))), ((V)(sq_372)))));
if (Truthy(GetC(hopA_76, "bad", ref _ic364[70]))) {
Object_assign(E_358, Lit(ref _sh[38], _ln[38], ((V)(((FdLibm.Sin((ToNum(u_368) * 18D)) * 9D) * (1D - (ToNum(u_368) * 0.4))))), ((V)(((130D * su_369) + 20D))), ((V)(25D)), ((V)(1D)), ((V)(1D))));
}
if (GeN(u_368, 1D)) {
SetC(cur_75, "z", GetC(hopA_76, "to", ref _ic364[71]), ref _ic364[72]);
SetC(hopA_76, "landT", t_355, ref _ic364[73]);
lastHop_67 = hopA_76;
hopA_76 = V.Null;
}
} else {
if (string.Equals(phase_77.Str, "run")) {
V m_373 = default;
V pre_374 = default;
double bb_375 = 0;
double lt_376 = 0;
double ls_377 = 0;
m_373 = GetIdx(moves_71, mi_72);
pre_374 = (Truthy(m_373) ? Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_373, "due", ref _ic364[74])) - ToNum(t_355)) / beat_69)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
bb_375 = (((((ToNum(t_355) - ToNum(t0_73)) / beat_69) % 1D) + 1D) % 1D);
lt_376 = (Truthy(lastHop_67) ? (ToNum(t_355) - ToNum(GetC(lastHop_67, "landT", ref _ic364[75]))) : 999D);
ls_377 = ((lt_376 < 170D) ? (1D - (lt_376 / 170D)) : 0D);
E_358 = Lit(ref _sh[39], _ln[39], ((V)(((0.02 + ((0.08 * ToNum(pre_374)) * ToNum(pre_374))) + (0.12 * ls_377)))), ((V)(((2.5 * System.Math.Abs(FdLibm.Sin((bb_375 * System.Math.PI)))) * (1D - ToNum(pre_374))))), ((V)(((20D + (30D * ToNum(pre_374))) + (10D * FdLibm.Sin(((bb_375 * System.Math.PI) * 2D)))))), ((V)(((20D + (30D * ToNum(pre_374))) - (10D * FdLibm.Sin(((bb_375 * System.Math.PI) * 2D)))))), ((V)((4D * FdLibm.Sin(((bb_375 * System.Math.PI) * 2D))))));
if (Truthy(((lastHop_67 is var _t378 && !Truthy(_t378) ? _t378 : (SEqS(GetC(lastHop_67, "act", ref _ic364[76]), "split") ? V.True : V.False)) is var _t379 && !Truthy(_t379) ? _t379 : ((lt_376 < 260D) ? V.True : V.False)))) {
SetC(E_358, "sit", ((V)((0.75 * (1D - (lt_376 / 260D))))), ref _ic364[77]);
}
}
}
if ((string.Equals(phase_77.Str, "run") || string.Equals(phase_77.Str, "lap"))) {
InvokeC(me_63, "pose", ref _mc366[53], E_358);
}
if ((string.Equals(phase_77.Str, "lap") && ((ToNum(t_355) - ToNum(ph0_78)) < 1200D))) {
double j_380 = 0;
j_380 = ((ToNum(t_355) - ToNum(ph0_78)) / 1000D);
InvokeC(me_63, "pose", ref _mc366[54], Lit(ref _sh[40], _ln[40], ((V)((14D * System.Math.Abs(FdLibm.Sin(((j_380 * System.Math.PI) * 2.5)))))), ((V)(120D)), ((V)(120D)), ((V)(1D)), ((V)(1D))));
}
s_359 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(lift_357)), z_356);
g_360 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(0D)), z_356);
InvokeC(me_63, "set", ref _mc366[55], s_359.Get(0), s_359.Get(1), ((V)((CS_60 * ToNum(s_359.Get(2))))));
InvokeC(meSh_64, "setAttribute", ref _mc366[56], ((V)("cx")), Call(r2_21, V.Undef, g_360.Get(0)));
InvokeC(meSh_64, "setAttribute", ref _mc366[57], ((V)("cy")), Call(r2_21, V.Undef, g_360.Get(1)));
InvokeC(meSh_64, "setAttribute", ref _mc366[58], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((0.34 * ToNum(g_360.Get(2))) * (1D - lift_357))))));
InvokeC(meSh_64, "setAttribute", ref _mc366[59], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((0.09 * ToNum(g_360.Get(2))) * (1D - lift_357))))));
SetC(ringG_57, "innerHTML", ((V)("")), ref _ic364[78]);
SetC(tipG_59, "innerHTML", ((V)("")), ref _ic364[79]);
m_361 = ((string.Equals(phase_77.Str, "run") ? V.True : V.False) is var _t381 && !Truthy(_t381) ? _t381 : GetIdx(moves_71, mi_72));
if (Truthy(m_361)) {
V u_382 = default;
V A_383 = default;
V rad_384 = default;
V cs_385 = default;
V hx_386 = default;
double hy_387 = 0;
V op_388 = default;
V tip_389 = default;
u_382 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_361, "due", ref _ic364[80])) - ToNum(t_355)) / beat_69)))), ((V)(0D)), ((V)(1.2)));
A_383 = GetK(ACT_26, GetC(m_361, "act", ref _ic364[81]));
rad_384 = Call(lerp_20, V.Undef, ((V)(0.62)), ((V)(0.27)), ((V)(Min(1D, ToNum(u_382)))));
cs_385 = GetK(cells_55, GetC(m_361, "row", ref _ic364[82]));
InvokeC(cs_385, "forEach", ref _mc366[60], Fn((V _arrowThis397, int _argc390, V c_396, V _a393, V _a394, V _a395, V[] _rest391) => {
IC[] _ic403 = _ic;
JsStrBuf d_398 = null;
d_398 = JsStrBuf.Local("");
{
double i_399 = 0;
i_399 = 0D;
while (true) {
if (!((i_399 <= 28D))) break;
double a_401 = 0;
Tup q_402 = default;
a_401 = (((i_399 / 28D) * System.Math.PI) * 2D);
q_402 = CallT(P_47, V.Undef, Add(GetC(c_396, "x", ref _ic403[83]), ((V)(((FdLibm.Cos(a_401) * ToNum(rad_384)) * (SEqN(GetLen(cs_385), 2D) ? 0.55 : 1D))))), ((V)(0D)), Add(GetC(c_396, "z", ref _ic403[84]), ((V)(((FdLibm.Sin(a_401) * ToNum(rad_384)) * 0.8)))));
d_398.S((NumTruthy(i_399) ? "L" : "M")).V(Call(r2_21, V.Undef, q_402.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_402.Get(1)));
i_399++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[41], _ln[41], ((V)(string.Concat(d_398.Str, "Z"))), GetC(A_383, "c", ref _ic403[85]), ((V)((0.15 + (0.25 * ToNum(u_382))))), GetC(A_383, "c", ref _ic403[86]), ((V)(2.4)), Call(cl_19, V.Undef, ((V)((ToNum(u_382) * 2D))), ((V)(0D)), ((V)(1D)))), ringG_57);
return default;
}, 1, "", true));
hx_386 = s_359.Get(0);
hy_387 = ((ToNum(s_359.Get(1)) - ((CS_60 * ToNum(s_359.Get(2))) * 0.95)) - 26D);
op_388 = Call(cl_19, V.Undef, ((V)((ToNum(u_382) * 2.5))), ((V)(0D)), ((V)(1D)));
tip_389 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[42], _ln[42], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, hx_386)).S(" ").V(Call(r2_21, V.Undef, ((V)(hy_387)))).S(")").End())), Call(r2_21, V.Undef, op_388)), tipG_59);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[43], _ln[43], Call(r2_21, V.Undef, Call(lerp_20, V.Undef, ((V)(44D)), ((V)(19D)), ((V)(Min(1D, ToNum(u_382)))))), ((V)("none")), GetC(A_383, "c", ref _ic364[87]), Call(r2_21, V.Undef, Call(lerp_20, V.Undef, ((V)(2D)), ((V)(4D)), ((V)(Min(1D, ToNum(u_382)))))), ((V)(0.9))), tip_389);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[44], _ln[44], ((V)("M-6 16L0 24L6 16Z")), ((V)("#ffffff"))), tip_389);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[45], _ln[45], ((V)(18D)), ((V)("#ffffff")), GetC(A_383, "c", ref _ic364[88]), ((V)(3D))), tip_389);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[46], _ln[46], ((V)(5D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(11.5)), GetC(A_383, "c", ref _ic364[90])), tip_389), "textContent", GetC(A_383, "t", ref _ic364[89]), ref _ic364[91]);
InvokeC(Object_keys(btn_66), "forEach", ref _mc366[61], Fn((V _arrowThis411, int _argc404, V k_410, V _a407, V _a408, V _a409, V[] _rest405) => {
IC[] _ic412 = _ic;
SetC(GetC(GetK(btn_66, k_410), "style", ref _ic412[94]), "background", ((V)(((SEq(k_410, GetC(m_361, "act", ref _ic412[93])) && GtN(u_382, 0.5)) ? JsStrBuf.Begin().V(GetC(A_383, "c", ref _ic412[92])).S("22").End() : "#ffffff"))), ref _ic412[95]);
return default;
}, 1, "", true));
}
return default;
}, 2, "update", false)).V;
Call(plan_85, V.Undef);
return api_89;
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
