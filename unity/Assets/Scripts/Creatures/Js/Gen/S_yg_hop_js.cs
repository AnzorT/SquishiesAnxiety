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
_ic = NewIC(95);
_mc = NewMC(63);
_sh = new Shape[48];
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
new string[] { "sub", "title" },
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
MC[] _mc412 = _mc;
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
InvokeC(YG_16, "add", ref _mc412[62], NewObj(12).Put("id", ((V)("hop"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Hopscotch"))).Put("item", ((V)("Hopscotch Court"))).Put("color", ((V)("#ff7fc0"))).Put("icon", ICON_23).Put("stars", Arr(((V)(180D)), ((V)(420D)), ((V)(700D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Pink = Hop \u00b7 Blue = Split \u00b7 Yellow = Leap over the stone"))).Put("how", Arr(((V)("Press the move as the ring closes on the next square.")), ((V)("Pink Hop for one square, blue Split for the double squares, yellow Leap over the stone.")), ((V)("Keys: \u2190 hop \u00b7 \u2193 split \u00b7 \u2191 leap. 3 hearts, the beat speeds up each lap.")))).Put("make", Fn((V _self35, int _argc36, V ctx_42, V _a39, V _a40, V _a41, V[] _rest37) => {
MC[] _mc157 = _mc;
IC[] _ic192 = _ic;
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
MC[] _mc100 = _mc;
double r_97 = 0;
if (_self90.IsNullish) _self90 = GlobalV;
stone_79 = GetIdx(STONES_83, (lap_68 % ToNum(GetLen(STONES_83))));
moves_71 = Arr();
r_97 = (-1D);
while ((r_97 < 7D)) {
double nx_98 = 0;
V a_99 = default;
nx_98 = (r_97 + 1D);
a_99 = V.Undef;
if (SEqN(stone_79, nx_98)) {
nx_98++;
a_99 = ((V)("leap"));
} else {
a_99 = ((V)((SEqN(GetLen(GetIdx(ROWS_24, nx_98)), 2D) ? "split" : "hop")));
}
PushC(moves_71, ref _mc100[0], Lit(ref _sh[4], _ln[4], ((V)(nx_98)), a_99, ((V)(0D)), ((V)(0D))));
r_97 = nx_98;
}
beat_69 = Max(420D, (950D * Pow(0.87, lap_68)));
t0_73 = Add(tNow_74, ((V)((beat_69 * 2D))));
InvokeC(moves_71, "forEach", ref _mc100[1], Fn((V _arrowThis109, int _argc101, V m_107, V i_108, V _a105, V _a106, V[] _rest102) => {
IC[] _ic110 = _ic;
return SetC(m_107, "due", Add(t0_73, ((V)((beat_69 * ToNum(i_108))))), ref _ic110[5]);
}, 2, "", true));
mi_72 = 0D;
Call(drawStone_86, V.Undef);
InvokeC(ctx_42, "hearts", ref _mc100[2], ((V)(hearts_70)));
InvokeC(ctx_42, "timer", ref _mc100[3], ((V)(ToStrS(((V)(lap_68))))), ((V)("hop")));
return default;
}, 0, "plan", false);
drawStone_86 = Fn((V _self111, int _argc112, V _a114, V _a115, V _a116, V _a117, V[] _rest113) => {
IC[] _ic121 = _ic;
V c_118 = default;
Tup s_119 = default;
double k_120 = 0;
if (_self111.IsNullish) _self111 = GlobalV;
SetC(stoneG_56, "innerHTML", ((V)("")), ref _ic121[6]);
c_118 = GetI(GetK(cells_55, stone_79), 0);
s_119 = CallT(P_47, V.Undef, GetC(c_118, "x", ref _ic121[7]), ((V)(0D)), GetC(c_118, "z", ref _ic121[8]));
k_120 = (ToNum(s_119.Get(2)) / 245.7);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[5], _ln[5], Call(r2_21, V.Undef, s_119.Get(0)), Call(r2_21, V.Undef, Add(s_119.Get(1), ((V)((2D * k_120))))), Call(r2_21, V.Undef, ((V)((11D * k_120)))), Call(r2_21, V.Undef, ((V)((4.2 * k_120)))), ((V)("#6f7480"))), stoneG_56);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[6], _ln[6], Call(r2_21, V.Undef, s_119.Get(0)), Call(r2_21, V.Undef, s_119.Get(1)), Call(r2_21, V.Undef, ((V)((10D * k_120)))), Call(r2_21, V.Undef, ((V)((4.6 * k_120)))), ((V)("#9aa0ab"))), stoneG_56);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[7], _ln[7], Call(r2_21, V.Undef, ((V)((ToNum(s_119.Get(0)) - (3D * k_120))))), Call(r2_21, V.Undef, ((V)((ToNum(s_119.Get(1)) - (1.4 * k_120))))), Call(r2_21, V.Undef, ((V)((4D * k_120)))), Call(r2_21, V.Undef, ((V)((1.6 * k_120)))), ((V)("#c9ced6"))), stoneG_56);
return default;
}, 0, "drawStone", false);
judge_87 = Fn((V _self122, int _argc123, V m_129, V act_130, V dt_131, V _a128, V[] _rest124) => {
MC[] _mc138 = _mc;
IC[] _ic137 = _ic;
V ok_132 = default;
double a_133 = 0;
V txt_134 = default;
V col_135 = default;
double pts_136 = 0;
if (_self122.IsNullish) _self122 = GlobalV;
SetC(m_129, "done", ((V)(1D)), ref _ic137[9]);
mi_72++;
ok_132 = (SEq(act_130, GetC(m_129, "act", ref _ic137[10])) ? V.True : V.False);
a_133 = System.Math.Abs(ToNum(dt_131));
txt_134 = V.Undef;
col_135 = V.Undef;
pts_136 = 0D;
if (!(Truthy(ok_132))) {
txt_134 = ((V)((Truthy(act_130) ? "Oops!" : "Miss!")));
col_135 = ((V)("#ff7a8a"));
hearts_70--;
combo_80 = 0D;
stumbles_81 = 1D;
InvokeC(SFX_22, "miss", ref _mc138[4]);
} else {
if (Lt(((V)(a_133)), GetC(Call(WIN_84, V.Undef), "pf", ref _ic137[11]))) {
txt_134 = ((V)("Perfect!"));
col_135 = ((V)("#ffe36e"));
pts_136 = 30D;
perfect_82++;
} else {
if (Lt(((V)(a_133)), GetC(Call(WIN_84, V.Undef), "gd", ref _ic137[12]))) {
txt_134 = ((V)("Good"));
col_135 = ((V)("#8fe0ff"));
pts_136 = 15D;
} else {
txt_134 = ((V)("OK"));
col_135 = ((V)("#ffffff"));
pts_136 = 5D;
}
}
}
if (Truthy(ok_132)) {
combo_80++;
pts_136 = (pts_136 + Min(20D, (System.Math.Floor((combo_80 / 4D)) * 5D)));
InvokeC(SFX_22, "pop", ref _mc138[5]);
}
if (NumTruthy(pts_136)) {
InvokeC(ctx_42, "add", ref _mc138[6], ((V)(pts_136)));
}
InvokeC(ctx_42, "toast", ref _mc138[7], ((V)(JsStrBuf.Begin().V(txt_134).S((Truthy((ok_132 is var _t139 && !Truthy(_t139) ? _t139 : ((combo_80 >= 8D) ? V.True : V.False))) ? JsStrBuf.Begin().S(" x").N(combo_80).End() : "")).End())), ((V)(JX_61)), ((V)(JY_62)), col_135);
InvokeC(ctx_42, "hearts", ref _mc138[8], ((V)(Max(0D, hearts_70))));
hopA_76 = Lit(ref _sh[8], _ln[8], GetC(cur_75, "z", ref _ic137[13]), GetC(GetI(GetK(cells_55, GetC(m_129, "row", ref _ic137[14])), 0), "z", ref _ic137[15]), GetC(m_129, "row", ref _ic137[16]), GetC(m_129, "act", ref _ic137[17]), tNow_74, ((V)((Min(420D, (beat_69 * 0.7)) * (SEqS(GetC(m_129, "act", ref _ic137[18]), "leap") ? 1.2 : 1D)))), (!(Truthy(ok_132)) ? V.True : V.False));
SetC(cur_75, "row", GetC(m_129, "row", ref _ic137[19]), ref _ic137[20]);
if ((hearts_70 <= 0D)) {
phase_77.Set("over");
ph0_78 = tNow_74;
}
return default;
}, 3, "judge", false);
press_88 = Fn((V _self140, int _argc141, V k_147, V _a144, V _a145, V _a146, V[] _rest142) => {
MC[] _mc151 = _mc;
IC[] _ic150 = _ic;
V m_148 = default;
double dt_149 = 0;
if (_self140.IsNullish) _self140 = GlobalV;
if ((!(Truthy(GetC(ctx_42, "playing", ref _ic150[21]))) || !string.Equals(phase_77.Str, "run"))) {
return default;
}
m_148 = GetIdx(moves_71, mi_72);
if (!(Truthy(m_148))) {
return default;
}
dt_149 = (ToNum(tNow_74) - ToNum(GetC(m_148, "due", ref _ic150[22])));
if ((dt_149 < (-ToNum(GetC(Call(WIN_84, V.Undef), "late", ref _ic150[23]))))) {
InvokeC(SFX_22, "tap", ref _mc151[9]);
return default;
}
Call(judge_87, V.Undef, m_148, k_147, ((V)(dt_149)));
return default;
}, 1, "press", false);
{ V _t152 = ctx_42;
if (_t152.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t152));
{ V _t153 = Get(_t152, "bg");
bg_43 = _t153; }
{ V _t154 = Get(_t152, "fg");
fg_44 = _t154; }
{ V _t155 = Get(_t152, "W");
W_45 = _t155; }
{ V _t156 = Get(_t152, "H");
H_46 = _t156; } }
P_47 = InvokeC(YG_16, "cam", ref _mc157[10], ((V)(2D)), ((V)(2.2)), ((V)(95D)), ((V)(125D)));
Z0_48 = 0.35;
RL_49 = 0.5;
SW_50 = 0.5;
InvokeC(YG_16, "yard", ref _mc157[11], bg_43, Lit(ref _sh[9], _ln[9], ((V)(150D)), (false ? V.True : V.False)));
rowZ_51 = Fn((V _arrowThis165, int _argc158, V i_164, V _a161, V _a162, V _a163, V[] _rest159) => {
return ((V)((Z0_48 + (RL_49 * ToNum(Add(i_164, ((V)(0.5))))))));
}, 1, "", true);
quad_52 = Fn((V _arrowThis175, int _argc166, V pts_172, V a_173, V p_174, V _a171, V[] _rest167) => {
MC[] _mc185 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_172, "map", ref _mc185[12], Fn((V _arrowThis183, int _argc176, V q_182, V _a179, V _a180, V _a181, V[] _rest177) => {
Tup s_184 = default;
s_184 = CallT(P_47, V.Undef, GetI(q_182, 0), ((V)(0D)), GetI(q_182, 1));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_184.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_184.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc185[13], ((V)("L")))).S("Z").End()))), a_173), (p_174 is var _t186 && Truthy(_t186) ? _t186 : bg_43));
}, 3, "", true);
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.95))), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)(5.2))), Arr(((V)((-0.95))), ((V)(5.2)))), Lit(ref _sh[11], _ln[11], ((V)("#e8e1d5"))));
{
double z_187 = 0;
z_187 = (-0.4);
while (true) {
if (!((z_187 < 5.2))) break;
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.86))), ((V)((z_187 + 0.012)))), Arr(((V)(0.86)), ((V)((z_187 + 0.012)))), Arr(((V)(0.86)), ((V)((z_187 + 0.026)))), Arr(((V)((-0.86))), ((V)((z_187 + 0.026))))), Lit(ref _sh[12], _ln[12], ((V)("#faf6ef"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.86))), ((V)(z_187))), Arr(((V)(0.86)), ((V)(z_187))), Arr(((V)(0.86)), ((V)((z_187 + 0.012)))), Arr(((V)((-0.86))), ((V)((z_187 + 0.012))))), Lit(ref _sh[13], _ln[13], ((V)("#9f9483"))));
z_187 = (z_187 + 0.6);
}
}
{
V rnd_189 = default;
JsStrBuf d_190 = null;
JsStrBuf e_191 = null;
rnd_189 = InvokeC(GetC(YG_16, "ST", ref _ic192[24]), "rnd", ref _mc157[14], ((V)(31D)));
d_190 = JsStrBuf.Local("");
e_191 = JsStrBuf.Local("");
{
double i_193 = 0;
i_193 = 0D;
while (true) {
if (!((i_193 < 90D))) break;
Tup s_195 = default;
V r_196 = default;
s_195 = CallT(P_47, V.Undef, ((V)(((-0.84) + (ToNum(Call(rnd_189, V.Undef)) * 1.68)))), ((V)(0D)), ((V)(((-0.3) + (ToNum(Call(rnd_189, V.Undef)) * 5.4)))));
r_196 = Call(r2_21, V.Undef, ((V)((((0.6 + (ToNum(Call(rnd_189, V.Undef)) * 0.8)) * ToNum(s_195.Get(2))) / 245.7))));
if (NumTruthy((i_193 % 3D))) {
d_190.V(InvokeC(GetC(YG_16, "ST", ref _ic192[25]), "C", ref _mc157[15], s_195.Get(0), s_195.Get(1), r_196));
} else {
e_191.V(InvokeC(GetC(YG_16, "ST", ref _ic192[26]), "C", ref _mc157[16], s_195.Get(0), s_195.Get(1), r_196));
}
i_193++;
}
}
InvokeC(GetC(YG_16, "ST", ref _ic192[27]), "P", ref _mc157[17], bg_43, ((V)(d_190.Str)), ((V)("#cbc1b0")));
InvokeC(GetC(YG_16, "ST", ref _ic192[28]), "P", ref _mc157[18], bg_43, ((V)(e_191.Str)), ((V)("#fbf8f2")));
}
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc157[19], Fn((V _arrowThis204, int _argc197, V sd_203, V _a200, V _a201, V _a202, V[] _rest198) => {
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_203) * 0.86))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_203) * 0.95))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_203) * 0.95))), ((V)(5.2))), Arr(((V)((ToNum(sd_203) * 0.86))), ((V)(5.2)))), Lit(ref _sh[14], _ln[14], ((V)("#f8f4ec"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_203) * 0.855))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_203) * 0.875))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_203) * 0.875))), ((V)(5.2))), Arr(((V)((ToNum(sd_203) * 0.855))), ((V)(5.2)))), Lit(ref _sh[15], _ln[15], ((V)("#c3b8a5"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_203) * 0.945))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_203) * 0.965))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_203) * 0.965))), ((V)(5.2))), Arr(((V)((ToNum(sd_203) * 0.945))), ((V)(5.2)))), Lit(ref _sh[16], _ln[16], ((V)("#7d7262"))));
return default;
}, 1, "", true));
court_53 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
chalk_54 = Lit(ref _sh[17], _ln[17], ((V)("none")), ((V)("#ffffff")), ((V)(2.2)), ((V)("round")), ((V)(0.92)));
cells_55 = Arr();
InvokeC(ROWS_24, "forEach", ref _mc157[24], Fn((V _arrowThis213, int _argc205, V r_211, V i_212, V _a209, V _a210, V[] _rest206) => {
MC[] _mc222 = _mc;
double z0_214 = 0;
double z1_215 = 0;
z0_214 = (Z0_48 + (RL_49 * ToNum(i_212)));
z1_215 = (z0_214 + RL_49);
if (SEqS(GetI(r_211, 0), "HOME")) {
JsStrBuf d_216 = null;
double n_217 = 0;
d_216 = JsStrBuf.Local("");
n_217 = 20D;
{
double k_218 = 0;
k_218 = 0D;
while (true) {
if (!((k_218 <= n_217))) break;
double a_220 = 0;
Tup s_221 = default;
a_220 = ((System.Math.PI * k_218) / n_217);
s_221 = CallT(P_47, V.Undef, ((V)((((-FdLibm.Cos(a_220)) * SW_50) * 0.9))), ((V)(0D)), ((V)((z0_214 + ((FdLibm.Sin(a_220) * RL_49) * 1.3)))));
d_216.S((NumTruthy(k_218) ? "L" : "M")).V(Call(r2_21, V.Undef, s_221.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_221.Get(1)));
k_218++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[18], _ln[18], ((V)(string.Concat(d_216.Str, "Z"))), GetK(COL_25, i_212), ((V)(0.75))), court_53);
Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[19], _ln[19], ((V)(string.Concat(d_216.Str, "Z")))), chalk_54), court_53);
PushC(cells_55, ref _mc222[20], Arr(Lit(ref _sh[20], _ln[20], ((V)(0D)), ((V)((z0_214 + (RL_49 * 0.55)))))));
} else {
V xs_223 = default;
xs_223 = (SEqN(GetLen(r_211), 2D) ? Arr(Arr(((V)((-SW_50))), ((V)(0D))), Arr(((V)(0D)), ((V)(SW_50)))) : Arr(Arr(((V)(((-SW_50) / 2D))), ((V)((SW_50 / 2D))))));
PushC(cells_55, ref _mc222[22], InvokeC(xs_223, "map", ref _mc222[21], Fn((V _arrowThis235, int _argc224, V _a226, V _a227, V _a228, V _a229, V[] _rest225) => {
V a_232 = default;
V b_234 = default;
{ V _t230 = ListOf(_a226);
{ V _t231 = GetIdx(_t230, 0D);
a_232 = _t231; }
{ V _t233 = GetIdx(_t230, 1D);
b_234 = _t233; }
}
Call(quad_52, V.Undef, Arr(Arr(a_232, ((V)(z0_214))), Arr(b_234, ((V)(z0_214))), Arr(b_234, ((V)(z1_215))), Arr(a_232, ((V)(z1_215)))), Lit(ref _sh[21], _ln[21], GetK(COL_25, i_212), ((V)(0.75))), court_53);
Call(quad_52, V.Undef, Arr(Arr(a_232, ((V)(z0_214))), Arr(b_234, ((V)(z0_214))), Arr(b_234, ((V)(z1_215))), Arr(a_232, ((V)(z1_215)))), chalk_54, court_53);
return Lit(ref _sh[22], _ln[22], ((V)((ToNum(Add(a_232, b_234)) / 2D))), ((V)(((z0_214 + z1_215) / 2D))));
return default;
}, 1, "", true)));
}
InvokeC(r_211, "forEach", ref _mc222[23], Fn((V _arrowThis244, int _argc236, V lb_242, V j_243, V _a240, V _a241, V[] _rest237) => {
IC[] _ic249 = _ic;
V c_245 = default;
Tup s_246 = default;
double k_247 = 0;
c_245 = (GetK(GetK(cells_55, i_212), j_243) is var _t248 && Truthy(_t248) ? _t248 : GetI(GetK(cells_55, i_212), 0));
s_246 = CallT(P_47, V.Undef, GetC(c_245, "x", ref _ic249[29]), ((V)(0D)), GetC(c_245, "z", ref _ic249[30]));
k_247 = (ToNum(s_246.Get(2)) / 245.7);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[23], _ln[23], ((V)(0D)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, s_246.Get(0))).S(" ").V(Call(r2_21, V.Undef, Add(s_246.Get(1), ((V)((6D * k_247)))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_247 * 1.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((k_247 * 0.62))))).S(")").End())), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)((SEqS(lb_242, "HOME") ? 20D : 30D))), ((V)("#ffffff")), ((V)(0.9))), court_53), "textContent", lb_242, ref _ic249[31]);
return default;
}, 2, "", true));
return default;
}, 2, "", true));
{
double i_250 = 0;
i_250 = 0D;
while (true) {
if (!((i_250 < 8D))) break;
Tup s_252 = default;
s_252 = CallT(P_47, V.Undef, ((V)(((NumTruthy((i_250 % 2D)) ? 1D : (-1D)) * (0.62 + ((i_250 * 0.07) % 0.2))))), ((V)(0D)), ((V)((0.5 + (i_250 * 0.55)))));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[24], _ln[24], Call(r2_21, V.Undef, s_252.Get(0)), Call(r2_21, V.Undef, s_252.Get(1)), Call(r2_21, V.Undef, ((V)(((9D * ToNum(s_252.Get(2))) / 245.7)))), Call(r2_21, V.Undef, ((V)(((3D * ToNum(s_252.Get(2))) / 245.7)))), GetIdx(COL_25, i_250), ((V)(0.4))), court_53);
i_250++;
}
}
{
Tup s_253 = default;
s_253 = CallT(P_47, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(0.15)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[25], _ln[25], Call(r2_21, V.Undef, ((V)((ToNum(s_253.Get(0)) - 9D)))), Call(r2_21, V.Undef, ((V)((ToNum(s_253.Get(1)) - 3D)))), ((V)(18D)), ((V)(6D)), ((V)(3D)), ((V)("#ff8fc8")), ((V)(JsStrBuf.Begin().S("rotate(-20 ").V(Call(r2_21, V.Undef, s_253.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_253.Get(1))).S(")").End()))), court_53);
}
stoneG_56 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
ringG_57 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
shG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
tipG_59 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_44);
CS_60 = 1.25;
JX_61 = (ToNum(W_45) * 0.22);
JY_62 = (ToNum(H_46) * 0.6);
me_63 = InvokeC(ctx_42, "creature", ref _mc157[25], GetC(ctx_42, "playerKey", ref _ic192[32]), Lit(ref _sh[26], _ln[26], ((V)(180D))));
meSh_64 = Invoke(YG_16, "shadow", shG_58, ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(0.2)));
bar_65 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[27], _ln[27], ((V)("position:absolute;left:auto;right:2.5%;width:40%;bottom:4%;display:flex;gap:3%;justify-content:center;pointer-events:none;z-index:6;"))), InvokeC(GetC(GetC(ctx_42, "crl", ref _ic192[33]), "parentNode", ref _ic192[34]), "querySelector", ref _mc157[26], ((V)(".yg-hud"))));
btn_66 = NewObj(0).V;
InvokeC(ctx_42, "hint", ref _mc157[27], ((V)("")));
InvokeC(Object_keys(ACT_26), "forEach", ref _mc157[31], Fn((V _arrowThis261, int _argc254, V k_260, V _a257, V _a258, V _a259, V[] _rest255) => {
MC[] _mc291 = _mc;
IC[] _ic264 = _ic;
V b_262 = default;
V ic_263 = default;
b_262 = Call(D_18, V.Undef, ((V)("button")), Lit(ref _sh[28], _ln[28], GetC(GetK(ACT_26, k_260), "t", ref _ic264[35]), ((V)(JsStrBuf.Begin().S("pointer-events:auto;flex:1;max-width:30%;aspect-ratio:1.65;border:0;border-radius:22%;background:#ffffff;color:").V(GetC(GetK(ACT_26, k_260), "c", ref _ic264[36])).S(";font:700 clamp(12px,4.6cqw,20px)/1 Fredoka,sans-serif;box-shadow:0 1.2cqw 0 ").V(GetC(GetK(ACT_26, k_260), "c", ref _ic264[37])).S(";cursor:pointer;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:4%;touch-action:none;").End()))), bar_65);
ic_263 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[29], _ln[29], ((V)("width:46%;height:46%;"))), b_262);
SetC(ic_263, "innerHTML", ((V)((SEqS(k_260, "hop") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"12\" cy=\"13\" rx=\"4.5\" ry=\"6.5\" fill=\"currentColor\"/><circle cx=\"9\" cy=\"4.5\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"12.5\" cy=\"3.6\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"15.6\" cy=\"4.8\" r=\"1.5\" fill=\"currentColor\"/></svg>" : (SEqS(k_260, "split") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"6.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><ellipse cx=\"17.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><circle cx=\"5\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"8\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"16\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"19\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/></svg>" : "<svg viewBox=\"0 0 24 24\"><path d=\"M3 19Q12 -2 21 19\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><path d=\"M17.5 16.5L21 19.5L22 15\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><ellipse cx=\"12\" cy=\"20\" rx=\"4\" ry=\"2\" fill=\"#8a8f99\"/></svg>")))), ref _ic264[38]);
Call(D_18, V.Undef, ((V)("div")), NewObj(0).V, b_262, GetC(GetK(ACT_26, k_260), "t", ref _ic264[39]));
InvokeC(b_262, "addEventListener", ref _mc291[30], ((V)("pointerdown")), Fn((V _arrowThis272, int _argc265, V e_271, V _a268, V _a269, V _a270, V[] _rest266) => {
MC[] _mc273 = _mc;
IC[] _ic274 = _ic;
InvokeC(e_271, "preventDefault", ref _mc273[28]);
InvokeC(e_271, "stopPropagation", ref _mc273[29]);
Call(press_88, V.Undef, k_260);
SetC(GetC(b_262, "style", ref _ic274[40]), "transform", ((V)("translateY(3px)")), ref _ic274[41]);
Call(GV("setTimeout", ref _ic274[46]), V.Undef, Fn((V _arrowThis289, int _argc283, V _a285, V _a286, V _a287, V _a288, V[] _rest284) => {
IC[] _ic290 = _ic;
return SetC(GetC(b_262, "style", ref _ic290[44]), "transform", ((V)("")), ref _ic290[45]);
}, 0, "", true), ((V)(90D)));
return default;
}, 1, "", true));
SetK(btn_66, k_260, b_262);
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
WIN_84 = Fn((V _arrowThis298, int _argc292, V _a294, V _a295, V _a296, V _a297, V[] _rest293) => {
return Lit(ref _sh[31], _ln[31], ((V)(Max(70D, (110D - (8D * lap_68))))), ((V)(Max(130D, (200D - (12D * lap_68))))), ((V)(Max(200D, (280D - (15D * lap_68))))));
}, 0, "", true);
api_89 = NewObj(7).Put("start", Fn((V _self299, int _argc300, V _a302, V _a303, V _a304, V _a305, V[] _rest301) => {
MC[] _mc306 = _mc;
if (_self299.IsNullish) _self299 = GlobalV;
lap_68 = 0D;
hearts_70 = 3D;
combo_80 = 0D;
perfect_82 = 0D;
cur_75 = Lit(ref _sh[32], _ln[32], ((V)(0.2)), ((V)((-1D))));
hopA_76 = V.Null;
phase_77.Set("run");
Call(plan_85, V.Undef);
InvokeC(me_63, "yaw", ref _mc306[32], ((V)(180D)));
return default;
}, 0, "start", false)).Put("key", Fn((V _self307, int _argc308, V k_314, V dn_315, V _a312, V _a313, V[] _rest309) => {
MC[] _mc319 = _mc;
IC[] _ic318 = _ic;
if (_self307.IsNullish) _self307 = GlobalV;
if (!(Truthy(dn_315))) {
return default;
}
{
foreach (V _k316 in ForInKeys(ACT_26)) {
V a_317 = default;
a_317 = _k316;
if (Truthy(InvokeC(GetC(GetK(ACT_26, a_317), "k", ref _ic318[47]), "includes", ref _mc319[33], k_314))) {
Call(press_88, V.Undef, a_317);
return (true ? V.True : V.False);
}
}
}
return default;
}, 2, "key", false)).Put("down", Fn((V _self320, int _argc321, V _a323, V _a324, V _a325, V _a326, V[] _rest322) => {
if (_self320.IsNullish) _self320 = GlobalV;

return default;
}, 0, "down", false)).Put("_press", press_88).Put("_state", Fn((V _arrowThis333, int _argc327, V _a329, V _a330, V _a331, V _a332, V[] _rest328) => {
IC[] _ic334 = _ic;
return Lit(ref _sh[33], _ln[33], ((V)(lap_68)), ((V)(hearts_70)), ((V)(mi_72)), ((V)(phase_77.Str)), (GetIdx(moves_71, mi_72) is var _t335 && !Truthy(_t335) ? _t335 : ((V)(Round((ToNum(GetC(GetIdx(moves_71, mi_72), "due", ref _ic334[48])) - ToNum(tNow_74)))))), (GetIdx(moves_71, mi_72) is var _t336 && !Truthy(_t336) ? _t336 : GetC(GetIdx(moves_71, mi_72), "act", ref _ic334[49])));
}, 0, "_state", true)).Put("celebrate", Fn((V _self337, int _argc338, V st_344, V _a341, V _a342, V _a343, V[] _rest339) => {
MC[] _mc345 = _mc;
if (_self337.IsNullish) _self337 = GlobalV;
InvokeC(me_63, "yaw", ref _mc345[34], ((V)(0D)));
InvokeC(me_63, "play", ref _mc345[35], ((V)((GeN(st_344, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self346, int _argc347, V dt_353, V t_354, V _a351, V _a352, V[] _rest348) => {
MC[] _mc365 = _mc;
IC[] _ic363 = _ic;
V z_355 = default;
double lift_356 = 0;
V E_357 = default;
Tup s_358 = default;
Tup g_359 = default;
V m_360 = default;
if (_self346.IsNullish) _self346 = GlobalV;
tNow_74 = t_354;
if (string.Equals(phase_77.Str, "run")) {
V m_361 = default;
double bi_362 = 0;
m_361 = GetIdx(moves_71, mi_72);
if (Truthy((m_361 is var _t364 && !Truthy(_t364) ? _t364 : (Gt(t_354, Add(GetC(m_361, "due", ref _ic363[50]), GetC(Call(WIN_84, V.Undef), "late", ref _ic363[51]))) ? V.True : V.False)))) {
Call(judge_87, V.Undef, m_361, V.Null, ((V)(999D)));
}
bi_362 = System.Math.Floor(((ToNum(t_354) - ToNum(t0_73)) / beat_69));
if ((!SEqN(GetC(api_89, "_bi", ref _ic363[52]), bi_362) && (bi_362 >= (-2D)))) {
SetC(api_89, "_bi", ((V)(bi_362)), ref _ic363[53]);
if ((bi_362 < 0D)) {
InvokeC(SFX_22, "tick", ref _mc365[36]);
}
}
if ((Ge(((V)(mi_72)), GetLen(moves_71)) && !(Truthy(hopA_76)))) {
phase_77.Set("lap");
ph0_78 = t_354;
lap_68++;
InvokeC(ctx_42, "timer", ref _mc365[37], ((V)(ToStrS(((V)(lap_68))))), ((V)("hop")));
InvokeC(ctx_42, "add", ref _mc365[38], ((V)((50D + (lap_68 * 10D)))));
Invoke(ctx_42, "toast", ((V)(JsStrBuf.Begin().S("Lap ").N(lap_68).S("!").End())), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.36))), ((V)("#ffe36e")), (true ? V.True : V.False));
InvokeC(SFX_22, "score", ref _mc365[39]);
InvokeC(me_63, "yaw", ref _mc365[40], ((V)(0D)));
InvokeC(me_63, "play", ref _mc365[41], ((V)("happy")));
}
}
if (string.Equals(phase_77.Str, "lap")) {
double u_366 = 0;
u_366 = ((ToNum(t_354) - ToNum(ph0_78)) / 1000D);
if (((u_366 > 1.2) && (u_366 < 1.95))) {
SetC(cur_75, "z", Call(lerp_20, V.Undef, GetC(GetI(GetI(cells_55, 7), 0), "z", ref _ic363[54]), ((V)(0.2)), InvokeC(YG_16, "SM", ref _mc365[42], ((V)(((u_366 - 1.2) / 0.75))))), ref _ic363[55]);
InvokeC(me_63, "yaw", ref _mc365[43], ((V)(0D)));
InvokeC(me_63, "walk", ref _mc365[44], ((V)((ToNum(dt_353) * 1.8))), ((V)(1D)), ((V)(0D)));
}
if ((u_366 >= 1.95)) {
InvokeC(me_63, "yaw", ref _mc365[45], ((V)(180D)));
InvokeC(me_63, "play", ref _mc365[46], ((V)("idle")));
SetC(cur_75, "z", ((V)(0.2)), ref _ic363[56]);
SetC(cur_75, "row", ((V)((-1D))), ref _ic363[57]);
if ((lap_68 >= 6D)) {
phase_77.Set("over");
InvokeC(ctx_42, "finish", ref _mc365[47], Lit(ref _sh[34], _ln[34], ((V)(JsStrBuf.Begin().S("6 laps! ").N(perfect_82).S(" perfect").End())), ((V)("Champion!"))));
} else {
phase_77.Set("run");
Call(plan_85, V.Undef);
InvokeC(ctx_42, "toast", ref _mc365[48], ((V)("Faster!")), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.45))), ((V)("#ffffff")));
}
}
}
if (((string.Equals(phase_77.Str, "over") && ((ToNum(t_354) - ToNum(ph0_78)) > 300D)) && !(Truthy(GetC(api_89, "_fin", ref _ic363[58]))))) {
SetC(api_89, "_fin", ((V)(1D)), ref _ic363[59]);
if ((hearts_70 <= 0D)) {
InvokeC(me_63, "yaw", ref _mc365[49], ((V)(0D)));
InvokeC(me_63, "play", ref _mc365[50], ((V)("surprised")));
InvokeC(ctx_42, "finish", ref _mc365[51], Lit(ref _sh[35], _ln[35], ((V)(JsStrBuf.Begin().N(lap_68).S(" lap").S(((lap_68 == 1D) ? "" : "s")).S(" \u00b7 ").N(perfect_82).S(" perfect").End()))));
}
}
z_355 = GetC(cur_75, "z", ref _ic363[60]);
lift_356 = 0D;
E_357 = NewObj(0).V;
if (Truthy(hopA_76)) {
V u_367 = default;
double su_368 = 0;
double land_369 = 0;
double hh_370 = 0;
double sq_371 = 0;
u_367 = Call(cl_19, V.Undef, ((V)(((ToNum(t_354) - ToNum(GetC(hopA_76, "t0", ref _ic363[61]))) / ToNum(GetC(hopA_76, "dur", ref _ic363[62]))))), ((V)(0D)), ((V)(1D)));
su_368 = FdLibm.Sin((ToNum(u_367) * System.Math.PI));
land_369 = (GtN(u_367, 0.86) ? ((ToNum(u_367) - 0.86) / 0.14) : 0D);
z_355 = Call(lerp_20, V.Undef, GetC(hopA_76, "from", ref _ic363[63]), GetC(hopA_76, "to", ref _ic363[64]), InvokeC(YG_16, "SM", ref _mc365[52], u_367));
hh_370 = (SEqS(GetC(hopA_76, "act", ref _ic363[66]), "leap") ? 0.5 : (SEqS(GetC(hopA_76, "act", ref _ic363[65]), "split") ? 0.3 : 0.26));
lift_356 = (su_368 * hh_370);
sq_371 = (((-0.1) * su_368) + (0.14 * land_369));
E_357 = (SEqS(GetC(hopA_76, "act", ref _ic363[68]), "split") ? Lit(ref _sh[36], _ln[36], ((V)((40D + (70D * su_368)))), ((V)((40D + (70D * su_368)))), ((V)((0.75 * ToNum(Call(cl_19, V.Undef, ((V)(((ToNum(u_367) - 0.45) / 0.4))), ((V)(0D)), ((V)(1D))))))), ((V)((3D * su_368))), ((V)((3D * su_368))), ((V)(sq_371))) : (SEqS(GetC(hopA_76, "act", ref _ic363[67]), "leap") ? Lit(ref _sh[37], _ln[37], ((V)((40D + (110D * su_368)))), ((V)((40D + (110D * su_368)))), ((V)((9D * su_368))), ((V)((9D * su_368))), ((V)((10D * su_368))), ((V)((((-0.12) * su_368) + (0.16 * land_369))))) : Lit(ref _sh[38], _ln[38], ((V)((30D + (75D * su_368)))), ((V)((30D + (45D * su_368)))), ((V)((8D * su_368))), ((V)((1.5 * su_368))), ((V)((6D * su_368))), ((V)(sq_371)))));
if (Truthy(GetC(hopA_76, "bad", ref _ic363[69]))) {
Object_assign(E_357, Lit(ref _sh[39], _ln[39], ((V)(((FdLibm.Sin((ToNum(u_367) * 18D)) * 9D) * (1D - (ToNum(u_367) * 0.4))))), ((V)(((130D * su_368) + 20D))), ((V)(25D)), ((V)(1D)), ((V)(1D))));
}
if (GeN(u_367, 1D)) {
SetC(cur_75, "z", GetC(hopA_76, "to", ref _ic363[70]), ref _ic363[71]);
SetC(hopA_76, "landT", t_354, ref _ic363[72]);
lastHop_67 = hopA_76;
hopA_76 = V.Null;
}
} else {
if (string.Equals(phase_77.Str, "run")) {
V m_372 = default;
V pre_373 = default;
double bb_374 = 0;
double lt_375 = 0;
double ls_376 = 0;
m_372 = GetIdx(moves_71, mi_72);
pre_373 = (Truthy(m_372) ? Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_372, "due", ref _ic363[73])) - ToNum(t_354)) / beat_69)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
bb_374 = (((((ToNum(t_354) - ToNum(t0_73)) / beat_69) % 1D) + 1D) % 1D);
lt_375 = (Truthy(lastHop_67) ? (ToNum(t_354) - ToNum(GetC(lastHop_67, "landT", ref _ic363[74]))) : 999D);
ls_376 = ((lt_375 < 170D) ? (1D - (lt_375 / 170D)) : 0D);
E_357 = Lit(ref _sh[40], _ln[40], ((V)(((0.02 + ((0.08 * ToNum(pre_373)) * ToNum(pre_373))) + (0.12 * ls_376)))), ((V)(((2.5 * System.Math.Abs(FdLibm.Sin((bb_374 * System.Math.PI)))) * (1D - ToNum(pre_373))))), ((V)(((20D + (30D * ToNum(pre_373))) + (10D * FdLibm.Sin(((bb_374 * System.Math.PI) * 2D)))))), ((V)(((20D + (30D * ToNum(pre_373))) - (10D * FdLibm.Sin(((bb_374 * System.Math.PI) * 2D)))))), ((V)((4D * FdLibm.Sin(((bb_374 * System.Math.PI) * 2D))))));
if (Truthy(((lastHop_67 is var _t377 && !Truthy(_t377) ? _t377 : (SEqS(GetC(lastHop_67, "act", ref _ic363[75]), "split") ? V.True : V.False)) is var _t378 && !Truthy(_t378) ? _t378 : ((lt_375 < 260D) ? V.True : V.False)))) {
SetC(E_357, "sit", ((V)((0.75 * (1D - (lt_375 / 260D))))), ref _ic363[76]);
}
}
}
if ((string.Equals(phase_77.Str, "run") || string.Equals(phase_77.Str, "lap"))) {
InvokeC(me_63, "pose", ref _mc365[53], E_357);
}
if ((string.Equals(phase_77.Str, "lap") && ((ToNum(t_354) - ToNum(ph0_78)) < 1200D))) {
double j_379 = 0;
j_379 = ((ToNum(t_354) - ToNum(ph0_78)) / 1000D);
InvokeC(me_63, "pose", ref _mc365[54], Lit(ref _sh[41], _ln[41], ((V)((14D * System.Math.Abs(FdLibm.Sin(((j_379 * System.Math.PI) * 2.5)))))), ((V)(120D)), ((V)(120D)), ((V)(1D)), ((V)(1D))));
}
s_358 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(lift_356)), z_355);
g_359 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(0D)), z_355);
InvokeC(me_63, "set", ref _mc365[55], s_358.Get(0), s_358.Get(1), ((V)((CS_60 * ToNum(s_358.Get(2))))));
InvokeC(meSh_64, "setAttribute", ref _mc365[56], ((V)("cx")), Call(r2_21, V.Undef, g_359.Get(0)));
InvokeC(meSh_64, "setAttribute", ref _mc365[57], ((V)("cy")), Call(r2_21, V.Undef, g_359.Get(1)));
InvokeC(meSh_64, "setAttribute", ref _mc365[58], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((0.34 * ToNum(g_359.Get(2))) * (1D - lift_356))))));
InvokeC(meSh_64, "setAttribute", ref _mc365[59], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((0.09 * ToNum(g_359.Get(2))) * (1D - lift_356))))));
SetC(ringG_57, "innerHTML", ((V)("")), ref _ic363[77]);
SetC(tipG_59, "innerHTML", ((V)("")), ref _ic363[78]);
m_360 = ((string.Equals(phase_77.Str, "run") ? V.True : V.False) is var _t380 && !Truthy(_t380) ? _t380 : GetIdx(moves_71, mi_72));
if (Truthy(m_360)) {
V u_381 = default;
V A_382 = default;
V rad_383 = default;
V cs_384 = default;
V hx_385 = default;
double hy_386 = 0;
V op_387 = default;
V tip_388 = default;
u_381 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_360, "due", ref _ic363[79])) - ToNum(t_354)) / beat_69)))), ((V)(0D)), ((V)(1.2)));
A_382 = GetK(ACT_26, GetC(m_360, "act", ref _ic363[80]));
rad_383 = Call(lerp_20, V.Undef, ((V)(0.62)), ((V)(0.27)), ((V)(Min(1D, ToNum(u_381)))));
cs_384 = GetK(cells_55, GetC(m_360, "row", ref _ic363[81]));
InvokeC(cs_384, "forEach", ref _mc365[60], Fn((V _arrowThis396, int _argc389, V c_395, V _a392, V _a393, V _a394, V[] _rest390) => {
IC[] _ic402 = _ic;
JsStrBuf d_397 = null;
d_397 = JsStrBuf.Local("");
{
double i_398 = 0;
i_398 = 0D;
while (true) {
if (!((i_398 <= 28D))) break;
double a_400 = 0;
Tup q_401 = default;
a_400 = (((i_398 / 28D) * System.Math.PI) * 2D);
q_401 = CallT(P_47, V.Undef, Add(GetC(c_395, "x", ref _ic402[82]), ((V)(((FdLibm.Cos(a_400) * ToNum(rad_383)) * (SEqN(GetLen(cs_384), 2D) ? 0.55 : 1D))))), ((V)(0D)), Add(GetC(c_395, "z", ref _ic402[83]), ((V)(((FdLibm.Sin(a_400) * ToNum(rad_383)) * 0.8)))));
d_397.S((NumTruthy(i_398) ? "L" : "M")).V(Call(r2_21, V.Undef, q_401.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_401.Get(1)));
i_398++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[42], _ln[42], ((V)(string.Concat(d_397.Str, "Z"))), GetC(A_382, "c", ref _ic402[84]), ((V)((0.15 + (0.25 * ToNum(u_381))))), GetC(A_382, "c", ref _ic402[85]), ((V)(2.4)), Call(cl_19, V.Undef, ((V)((ToNum(u_381) * 2D))), ((V)(0D)), ((V)(1D)))), ringG_57);
return default;
}, 1, "", true));
hx_385 = s_358.Get(0);
hy_386 = ((ToNum(s_358.Get(1)) - ((CS_60 * ToNum(s_358.Get(2))) * 0.95)) - 26D);
op_387 = Call(cl_19, V.Undef, ((V)((ToNum(u_381) * 2.5))), ((V)(0D)), ((V)(1D)));
tip_388 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[43], _ln[43], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, hx_385)).S(" ").V(Call(r2_21, V.Undef, ((V)(hy_386)))).S(")").End())), Call(r2_21, V.Undef, op_387)), tipG_59);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[44], _ln[44], Call(r2_21, V.Undef, Call(lerp_20, V.Undef, ((V)(44D)), ((V)(19D)), ((V)(Min(1D, ToNum(u_381)))))), ((V)("none")), GetC(A_382, "c", ref _ic363[86]), Call(r2_21, V.Undef, Call(lerp_20, V.Undef, ((V)(2D)), ((V)(4D)), ((V)(Min(1D, ToNum(u_381)))))), ((V)(0.9))), tip_388);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[45], _ln[45], ((V)("M-6 16L0 24L6 16Z")), ((V)("#ffffff"))), tip_388);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[46], _ln[46], ((V)(18D)), ((V)("#ffffff")), GetC(A_382, "c", ref _ic363[87]), ((V)(3D))), tip_388);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[47], _ln[47], ((V)(5D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(11.5)), GetC(A_382, "c", ref _ic363[89])), tip_388), "textContent", GetC(A_382, "t", ref _ic363[88]), ref _ic363[90]);
InvokeC(Object_keys(btn_66), "forEach", ref _mc365[61], Fn((V _arrowThis410, int _argc403, V k_409, V _a406, V _a407, V _a408, V[] _rest404) => {
IC[] _ic411 = _ic;
SetC(GetC(GetK(btn_66, k_409), "style", ref _ic411[93]), "background", ((V)(((SEq(k_409, GetC(m_360, "act", ref _ic411[92])) && GtN(u_381, 0.5)) ? JsStrBuf.Begin().V(GetC(A_382, "c", ref _ic411[91])).S("22").End() : "#ffffff"))), ref _ic411[94]);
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
