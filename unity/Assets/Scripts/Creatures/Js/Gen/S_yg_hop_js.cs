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
_ic = NewIC(85);
_mc = NewMC(57);
_sh = new Shape[42];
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
new string[] { "hz", "trees" },
new string[] { "d" },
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
new string[] { "z", "row" },
new string[] { "lap", "hearts", "mi", "phase", "due", "act" },
new string[] { "sub", "title" },
new string[] { "sub" },
new string[] { "armL", "armR", "footL", "footR", "sq" },
new string[] { "armL", "armR", "spin", "sq" },
new string[] { "armL", "armR", "footR", "sq" },
new string[] { "sq", "armL", "armR" },
new string[] { "d", "fill", "fill-opacity", "stroke", "stroke-width", "opacity" },
new string[] { "x", "z" },
new string[] { "transform", "opacity" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "y", "text-anchor", "font-family", "font-weight", "font-size", "fill" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc375 = _mc;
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
InvokeC(YG_16, "add", ref _mc375[56], NewObj(11).Put("id", ((V)("hop"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hopscotch"))).Put("item", ((V)("Hopscotch Court"))).Put("color", ((V)("#ff7fc0"))).Put("icon", ICON_23).Put("stars", Arr(((V)(180D)), ((V)(420D)), ((V)(700D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Pink = Hop \u00b7 Blue = Split \u00b7 Yellow = Leap over the stone"))).Put("how", Arr(((V)("Press the move as the ring closes on the next square.")), ((V)("Pink Hop for one square, blue Split for the double squares, yellow Leap over the stone.")), ((V)("Keys: \u2190 hop \u00b7 \u2193 split \u00b7 \u2191 leap. 3 hearts, the beat speeds up each lap.")))).Put("make", Fn((V _self35, int _argc36, V ctx_42, V _a39, V _a40, V _a41, V[] _rest37) => {
MC[] _mc152 = _mc;
IC[] _ic233 = _ic;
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
V me_59 = default;
V meSh_60 = default;
V bar_61 = default;
V btn_62 = default;
double lap_63 = 0;
double beat_64 = 0;
double hearts_65 = 0;
V moves_66 = default;
double mi_67 = 0;
V t0_68 = default;
V tNow_69 = default;
V cur_70 = default;
V hopA_71 = default;
JsStrBuf phase_72 = null;
V ph0_73 = default;
V stone_74 = default;
double combo_75 = 0;
double stumbles_76 = 0;
double perfect_77 = 0;
V STONES_78 = default;
V plan_79 = default;
V drawStone_80 = default;
V judge_81 = default;
V press_82 = default;
V api_83 = default;
if (_self35.IsNullish) _self35 = GlobalV;
plan_79 = Fn((V _self84, int _argc85, V _a87, V _a88, V _a89, V _a90, V[] _rest86) => {
MC[] _mc94 = _mc;
double r_91 = 0;
if (_self84.IsNullish) _self84 = GlobalV;
stone_74 = GetIdx(STONES_78, (lap_63 % ToNum(GetLen(STONES_78))));
moves_66 = Arr();
r_91 = (-1D);
while ((r_91 < 7D)) {
double nx_92 = 0;
V a_93 = default;
nx_92 = (r_91 + 1D);
a_93 = V.Undef;
if (SEqN(stone_74, nx_92)) {
nx_92++;
a_93 = ((V)("leap"));
} else {
a_93 = ((V)((SEqN(GetLen(GetIdx(ROWS_24, nx_92)), 2D) ? "split" : "hop")));
}
PushC(moves_66, ref _mc94[0], Lit(ref _sh[4], _ln[4], ((V)(nx_92)), a_93, ((V)(0D)), ((V)(0D))));
r_91 = nx_92;
}
beat_64 = Max(430D, (760D * Pow(0.92, lap_63)));
t0_68 = Add(tNow_69, ((V)((beat_64 * 2D))));
InvokeC(moves_66, "forEach", ref _mc94[1], Fn((V _arrowThis103, int _argc95, V m_101, V i_102, V _a99, V _a100, V[] _rest96) => {
IC[] _ic104 = _ic;
return SetC(m_101, "due", Add(t0_68, ((V)((beat_64 * ToNum(i_102))))), ref _ic104[5]);
}, 2, "", true));
mi_67 = 0D;
Call(drawStone_80, V.Undef);
InvokeC(ctx_42, "timer", ref _mc94[4], Add(InvokeC(((V)("\u2665")), "repeat", ref _mc94[2], ((V)(hearts_65))), InvokeC(((V)("\u2661")), "repeat", ref _mc94[3], ((V)((3D - hearts_65))))));
return default;
}, 0, "plan", false);
drawStone_80 = Fn((V _self105, int _argc106, V _a108, V _a109, V _a110, V _a111, V[] _rest107) => {
IC[] _ic115 = _ic;
V c_112 = default;
Tup s_113 = default;
double k_114 = 0;
if (_self105.IsNullish) _self105 = GlobalV;
SetC(stoneG_56, "innerHTML", ((V)("")), ref _ic115[6]);
c_112 = GetI(GetK(cells_55, stone_74), 0);
s_113 = CallT(P_47, V.Undef, GetC(c_112, "x", ref _ic115[7]), ((V)(0D)), GetC(c_112, "z", ref _ic115[8]));
k_114 = (ToNum(s_113.Get(2)) / 245.7);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[5], _ln[5], Call(r2_21, V.Undef, s_113.Get(0)), Call(r2_21, V.Undef, Add(s_113.Get(1), ((V)((2D * k_114))))), Call(r2_21, V.Undef, ((V)((11D * k_114)))), Call(r2_21, V.Undef, ((V)((4.2 * k_114)))), ((V)("#6f7480"))), stoneG_56);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[6], _ln[6], Call(r2_21, V.Undef, s_113.Get(0)), Call(r2_21, V.Undef, s_113.Get(1)), Call(r2_21, V.Undef, ((V)((10D * k_114)))), Call(r2_21, V.Undef, ((V)((4.6 * k_114)))), ((V)("#9aa0ab"))), stoneG_56);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[7], _ln[7], Call(r2_21, V.Undef, ((V)((ToNum(s_113.Get(0)) - (3D * k_114))))), Call(r2_21, V.Undef, ((V)((ToNum(s_113.Get(1)) - (1.4 * k_114))))), Call(r2_21, V.Undef, ((V)((4D * k_114)))), Call(r2_21, V.Undef, ((V)((1.6 * k_114)))), ((V)("#c9ced6"))), stoneG_56);
return default;
}, 0, "drawStone", false);
judge_81 = Fn((V _self116, int _argc117, V m_123, V act_124, V dt_125, V _a122, V[] _rest118) => {
MC[] _mc134 = _mc;
IC[] _ic133 = _ic;
V ok_126 = default;
double a_127 = 0;
V txt_128 = default;
V col_129 = default;
double pts_130 = 0;
V c_131 = default;
Tup s_132 = default;
if (_self116.IsNullish) _self116 = GlobalV;
SetC(m_123, "done", ((V)(1D)), ref _ic133[9]);
mi_67++;
ok_126 = (SEq(act_124, GetC(m_123, "act", ref _ic133[10])) ? V.True : V.False);
a_127 = System.Math.Abs(ToNum(dt_125));
txt_128 = V.Undef;
col_129 = V.Undef;
pts_130 = 0D;
if (!(Truthy(ok_126))) {
txt_128 = ((V)((Truthy(act_124) ? "Oops!" : "Miss!")));
col_129 = ((V)("#ff7a8a"));
hearts_65--;
combo_75 = 0D;
stumbles_76 = 1D;
InvokeC(SFX_22, "miss", ref _mc134[5]);
} else {
if ((a_127 < 85D)) {
txt_128 = ((V)("Perfect!"));
col_129 = ((V)("#ffe36e"));
pts_130 = 30D;
perfect_77++;
} else {
if ((a_127 < 165D)) {
txt_128 = ((V)("Good"));
col_129 = ((V)("#8fe0ff"));
pts_130 = 15D;
} else {
txt_128 = ((V)("OK"));
col_129 = ((V)("#ffffff"));
pts_130 = 5D;
}
}
}
if (Truthy(ok_126)) {
combo_75++;
pts_130 = (pts_130 + Min(20D, (System.Math.Floor((combo_75 / 4D)) * 5D)));
InvokeC(SFX_22, "pop", ref _mc134[6]);
}
c_131 = GetI(GetK(cells_55, GetC(m_123, "row", ref _ic133[11])), 0);
s_132 = CallT(P_47, V.Undef, GetC(c_131, "x", ref _ic133[12]), ((V)(0D)), GetC(c_131, "z", ref _ic133[13]));
if (NumTruthy(pts_130)) {
Invoke(ctx_42, "add", ((V)(pts_130)), s_132.Get(0), ((V)((ToNum(s_132.Get(1)) - 50D))), ((V)(JsStrBuf.Begin().V(txt_128).S(((combo_75 >= 8D) ? JsStrBuf.Begin().S(" x").N(combo_75).End() : "")).End())), col_129);
} else {
InvokeC(ctx_42, "toast", ref _mc134[7], txt_128, s_132.Get(0), ((V)((ToNum(s_132.Get(1)) - 50D))), col_129);
}
InvokeC(ctx_42, "timer", ref _mc134[10], Add(InvokeC(((V)("\u2665")), "repeat", ref _mc134[8], ((V)(Max(0D, hearts_65)))), InvokeC(((V)("\u2661")), "repeat", ref _mc134[9], ((V)((3D - Max(0D, hearts_65)))))));
hopA_71 = Lit(ref _sh[8], _ln[8], GetC(cur_70, "z", ref _ic133[14]), GetC(GetI(GetK(cells_55, GetC(m_123, "row", ref _ic133[15])), 0), "z", ref _ic133[16]), GetC(m_123, "row", ref _ic133[17]), GetC(m_123, "act", ref _ic133[18]), tNow_69, ((V)((Min(400D, (beat_64 * 0.72)) * (SEqS(GetC(m_123, "act", ref _ic133[19]), "leap") ? 1.25 : 1D)))), (!(Truthy(ok_126)) ? V.True : V.False));
SetC(cur_70, "row", GetC(m_123, "row", ref _ic133[20]), ref _ic133[21]);
if ((hearts_65 <= 0D)) {
phase_72.Set("over");
ph0_73 = tNow_69;
}
return default;
}, 3, "judge", false);
press_82 = Fn((V _self135, int _argc136, V k_142, V _a139, V _a140, V _a141, V[] _rest137) => {
MC[] _mc146 = _mc;
IC[] _ic145 = _ic;
V m_143 = default;
double dt_144 = 0;
if (_self135.IsNullish) _self135 = GlobalV;
if ((!(Truthy(GetC(ctx_42, "playing", ref _ic145[22]))) || !string.Equals(phase_72.Str, "run"))) {
return default;
}
m_143 = GetIdx(moves_66, mi_67);
if (!(Truthy(m_143))) {
return default;
}
dt_144 = (ToNum(tNow_69) - ToNum(GetC(m_143, "due", ref _ic145[23])));
if ((dt_144 < (-230D))) {
InvokeC(SFX_22, "tap", ref _mc146[11]);
return default;
}
Call(judge_81, V.Undef, m_143, k_142, ((V)(dt_144)));
return default;
}, 1, "press", false);
{ V _t147 = ctx_42;
if (_t147.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t147));
{ V _t148 = Get(_t147, "bg");
bg_43 = _t148; }
{ V _t149 = Get(_t147, "fg");
fg_44 = _t149; }
{ V _t150 = Get(_t147, "W");
W_45 = _t150; }
{ V _t151 = Get(_t147, "H");
H_46 = _t151; } }
P_47 = InvokeC(YG_16, "cam", ref _mc152[12], ((V)(2D)), ((V)(2.2)), ((V)(24D)), ((V)(160D)));
Z0_48 = 0.35;
RL_49 = 0.5;
SW_50 = 0.5;
InvokeC(YG_16, "yard", ref _mc152[13], bg_43, Lit(ref _sh[9], _ln[9], ((V)(24D)), (false ? V.True : V.False)));
rowZ_51 = Fn((V _arrowThis160, int _argc153, V i_159, V _a156, V _a157, V _a158, V[] _rest154) => {
return ((V)((Z0_48 + (RL_49 * ToNum(Add(i_159, ((V)(0.5))))))));
}, 1, "", true);
quad_52 = Fn((V _arrowThis170, int _argc161, V pts_167, V a_168, V p_169, V _a166, V[] _rest162) => {
MC[] _mc180 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_167, "map", ref _mc180[14], Fn((V _arrowThis178, int _argc171, V q_177, V _a174, V _a175, V _a176, V[] _rest172) => {
Tup s_179 = default;
s_179 = CallT(P_47, V.Undef, GetI(q_177, 0), ((V)(0D)), GetI(q_177, 1));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_179.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_179.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc180[15], ((V)("L")))).S("Z").End()))), a_168), (p_169 is var _t181 && Truthy(_t181) ? _t181 : bg_43));
}, 3, "", true);
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.95))), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)(5.2))), Arr(((V)((-0.95))), ((V)(5.2)))), Lit(ref _sh[11], _ln[11], ((V)("#dcd6cc"))));
{
double z_182 = 0;
z_182 = (-0.4);
while (true) {
if (!((z_182 < 5.2))) break;
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.95))), ((V)(z_182))), Arr(((V)(0.95)), ((V)(z_182))), Arr(((V)(0.95)), ((V)((z_182 + 0.012)))), Arr(((V)((-0.95))), ((V)((z_182 + 0.012))))), Lit(ref _sh[12], _ln[12], ((V)("#c7c0b4"))));
z_182 = (z_182 + 0.6);
}
}
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.95))), ((V)((-0.4)))), Arr(((V)((-0.9))), ((V)((-0.4)))), Arr(((V)((-0.9))), ((V)(5.2))), Arr(((V)((-0.95))), ((V)(5.2)))), Lit(ref _sh[13], _ln[13], ((V)("#c2bbae"))));
Call(quad_52, V.Undef, Arr(Arr(((V)(0.9)), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)(5.2))), Arr(((V)(0.9)), ((V)(5.2)))), Lit(ref _sh[14], _ln[14], ((V)("#c2bbae"))));
court_53 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
chalk_54 = Lit(ref _sh[15], _ln[15], ((V)("none")), ((V)("#ffffff")), ((V)(2.2)), ((V)("round")), ((V)(0.92)));
cells_55 = Arr();
InvokeC(ROWS_24, "forEach", ref _mc152[20], Fn((V _arrowThis192, int _argc184, V r_190, V i_191, V _a188, V _a189, V[] _rest185) => {
MC[] _mc201 = _mc;
double z0_193 = 0;
double z1_194 = 0;
z0_193 = (Z0_48 + (RL_49 * ToNum(i_191)));
z1_194 = (z0_193 + RL_49);
if (SEqS(GetI(r_190, 0), "HOME")) {
JsStrBuf d_195 = null;
double n_196 = 0;
d_195 = JsStrBuf.Local("");
n_196 = 20D;
{
double k_197 = 0;
k_197 = 0D;
while (true) {
if (!((k_197 <= n_196))) break;
double a_199 = 0;
Tup s_200 = default;
a_199 = ((System.Math.PI * k_197) / n_196);
s_200 = CallT(P_47, V.Undef, ((V)((((-FdLibm.Cos(a_199)) * SW_50) * 0.9))), ((V)(0D)), ((V)((z0_193 + ((FdLibm.Sin(a_199) * RL_49) * 1.3)))));
d_195.S((NumTruthy(k_197) ? "L" : "M")).V(Call(r2_21, V.Undef, s_200.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_200.Get(1)));
k_197++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[16], _ln[16], ((V)(string.Concat(d_195.Str, "Z"))), GetK(COL_25, i_191), ((V)(0.75))), court_53);
Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[17], _ln[17], ((V)(string.Concat(d_195.Str, "Z")))), chalk_54), court_53);
PushC(cells_55, ref _mc201[16], Arr(Lit(ref _sh[18], _ln[18], ((V)(0D)), ((V)((z0_193 + (RL_49 * 0.55)))))));
} else {
V xs_202 = default;
xs_202 = (SEqN(GetLen(r_190), 2D) ? Arr(Arr(((V)((-SW_50))), ((V)(0D))), Arr(((V)(0D)), ((V)(SW_50)))) : Arr(Arr(((V)(((-SW_50) / 2D))), ((V)((SW_50 / 2D))))));
PushC(cells_55, ref _mc201[18], InvokeC(xs_202, "map", ref _mc201[17], Fn((V _arrowThis214, int _argc203, V _a205, V _a206, V _a207, V _a208, V[] _rest204) => {
V a_211 = default;
V b_213 = default;
{ V _t209 = ListOf(_a205);
{ V _t210 = GetIdx(_t209, 0D);
a_211 = _t210; }
{ V _t212 = GetIdx(_t209, 1D);
b_213 = _t212; }
}
Call(quad_52, V.Undef, Arr(Arr(a_211, ((V)(z0_193))), Arr(b_213, ((V)(z0_193))), Arr(b_213, ((V)(z1_194))), Arr(a_211, ((V)(z1_194)))), Lit(ref _sh[19], _ln[19], GetK(COL_25, i_191), ((V)(0.75))), court_53);
Call(quad_52, V.Undef, Arr(Arr(a_211, ((V)(z0_193))), Arr(b_213, ((V)(z0_193))), Arr(b_213, ((V)(z1_194))), Arr(a_211, ((V)(z1_194)))), chalk_54, court_53);
return Lit(ref _sh[20], _ln[20], ((V)((ToNum(Add(a_211, b_213)) / 2D))), ((V)(((z0_193 + z1_194) / 2D))));
return default;
}, 1, "", true)));
}
InvokeC(r_190, "forEach", ref _mc201[19], Fn((V _arrowThis223, int _argc215, V lb_221, V j_222, V _a219, V _a220, V[] _rest216) => {
IC[] _ic228 = _ic;
V c_224 = default;
Tup s_225 = default;
double k_226 = 0;
c_224 = (GetK(GetK(cells_55, i_191), j_222) is var _t227 && Truthy(_t227) ? _t227 : GetI(GetK(cells_55, i_191), 0));
s_225 = CallT(P_47, V.Undef, GetC(c_224, "x", ref _ic228[24]), ((V)(0D)), GetC(c_224, "z", ref _ic228[25]));
k_226 = (ToNum(s_225.Get(2)) / 245.7);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[21], _ln[21], ((V)(0D)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, s_225.Get(0))).S(" ").V(Call(r2_21, V.Undef, Add(s_225.Get(1), ((V)((6D * k_226)))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_226 * 1.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((k_226 * 0.62))))).S(")").End())), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)((SEqS(lb_221, "HOME") ? 20D : 30D))), ((V)("#ffffff")), ((V)(0.9))), court_53), "textContent", lb_221, ref _ic228[26]);
return default;
}, 2, "", true));
return default;
}, 2, "", true));
{
double i_229 = 0;
i_229 = 0D;
while (true) {
if (!((i_229 < 8D))) break;
Tup s_231 = default;
s_231 = CallT(P_47, V.Undef, ((V)(((NumTruthy((i_229 % 2D)) ? 1D : (-1D)) * (0.62 + ((i_229 * 0.07) % 0.2))))), ((V)(0D)), ((V)((0.5 + (i_229 * 0.55)))));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[22], _ln[22], Call(r2_21, V.Undef, s_231.Get(0)), Call(r2_21, V.Undef, s_231.Get(1)), Call(r2_21, V.Undef, ((V)(((9D * ToNum(s_231.Get(2))) / 245.7)))), Call(r2_21, V.Undef, ((V)(((3D * ToNum(s_231.Get(2))) / 245.7)))), GetIdx(COL_25, i_229), ((V)(0.4))), court_53);
i_229++;
}
}
{
Tup s_232 = default;
s_232 = CallT(P_47, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(0.15)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[23], _ln[23], Call(r2_21, V.Undef, ((V)((ToNum(s_232.Get(0)) - 9D)))), Call(r2_21, V.Undef, ((V)((ToNum(s_232.Get(1)) - 3D)))), ((V)(18D)), ((V)(6D)), ((V)(3D)), ((V)("#ff8fc8")), ((V)(JsStrBuf.Begin().S("rotate(-20 ").V(Call(r2_21, V.Undef, s_232.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_232.Get(1))).S(")").End()))), court_53);
}
stoneG_56 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
ringG_57 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
shG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
me_59 = InvokeC(ctx_42, "creature", ref _mc152[21], GetC(ctx_42, "playerKey", ref _ic233[27]), Lit(ref _sh[24], _ln[24], ((V)(180D))));
meSh_60 = Invoke(YG_16, "shadow", shG_58, ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(0.2)));
bar_61 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[25], _ln[25], ((V)("position:absolute;left:auto;right:2.5%;width:40%;bottom:4%;display:flex;gap:3%;justify-content:center;pointer-events:none;z-index:6;"))), InvokeC(GetC(GetC(ctx_42, "crl", ref _ic233[28]), "parentNode", ref _ic233[29]), "querySelector", ref _mc152[22], ((V)(".yg-hud"))));
btn_62 = NewObj(0).V;
InvokeC(ctx_42, "hint", ref _mc152[23], ((V)("")));
InvokeC(Object_keys(ACT_26), "forEach", ref _mc152[27], Fn((V _arrowThis241, int _argc234, V k_240, V _a237, V _a238, V _a239, V[] _rest235) => {
MC[] _mc271 = _mc;
IC[] _ic244 = _ic;
V b_242 = default;
V ic_243 = default;
b_242 = Call(D_18, V.Undef, ((V)("button")), Lit(ref _sh[26], _ln[26], GetC(GetK(ACT_26, k_240), "t", ref _ic244[30]), ((V)(JsStrBuf.Begin().S("pointer-events:auto;flex:1;max-width:30%;aspect-ratio:1.65;border:0;border-radius:22%;background:#ffffff;color:").V(GetC(GetK(ACT_26, k_240), "c", ref _ic244[31])).S(";font:700 clamp(12px,4.6cqw,20px)/1 Fredoka,sans-serif;box-shadow:0 1.2cqw 0 ").V(GetC(GetK(ACT_26, k_240), "c", ref _ic244[32])).S(";cursor:pointer;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:4%;touch-action:none;").End()))), bar_61);
ic_243 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[27], _ln[27], ((V)("width:46%;height:46%;"))), b_242);
SetC(ic_243, "innerHTML", ((V)((SEqS(k_240, "hop") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"12\" cy=\"13\" rx=\"4.5\" ry=\"6.5\" fill=\"currentColor\"/><circle cx=\"9\" cy=\"4.5\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"12.5\" cy=\"3.6\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"15.6\" cy=\"4.8\" r=\"1.5\" fill=\"currentColor\"/></svg>" : (SEqS(k_240, "split") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"6.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><ellipse cx=\"17.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><circle cx=\"5\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"8\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"16\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"19\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/></svg>" : "<svg viewBox=\"0 0 24 24\"><path d=\"M3 19Q12 -2 21 19\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><path d=\"M17.5 16.5L21 19.5L22 15\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><ellipse cx=\"12\" cy=\"20\" rx=\"4\" ry=\"2\" fill=\"#8a8f99\"/></svg>")))), ref _ic244[33]);
Call(D_18, V.Undef, ((V)("div")), NewObj(0).V, b_242, GetC(GetK(ACT_26, k_240), "t", ref _ic244[34]));
InvokeC(b_242, "addEventListener", ref _mc271[26], ((V)("pointerdown")), Fn((V _arrowThis252, int _argc245, V e_251, V _a248, V _a249, V _a250, V[] _rest246) => {
MC[] _mc253 = _mc;
IC[] _ic254 = _ic;
InvokeC(e_251, "preventDefault", ref _mc253[24]);
InvokeC(e_251, "stopPropagation", ref _mc253[25]);
Call(press_82, V.Undef, k_240);
SetC(GetC(b_242, "style", ref _ic254[35]), "transform", ((V)("translateY(3px)")), ref _ic254[36]);
Call(GV("setTimeout", ref _ic254[41]), V.Undef, Fn((V _arrowThis269, int _argc263, V _a265, V _a266, V _a267, V _a268, V[] _rest264) => {
IC[] _ic270 = _ic;
return SetC(GetC(b_242, "style", ref _ic270[39]), "transform", ((V)("")), ref _ic270[40]);
}, 0, "", true), ((V)(90D)));
return default;
}, 1, "", true));
SetK(btn_62, k_240, b_242);
return default;
}, 1, "", true));
lap_63 = 0D;
beat_64 = 760D;
hearts_65 = 3D;
moves_66 = Arr();
mi_67 = 0D;
t0_68 = ((V)(0D));
tNow_69 = ((V)(0D));
cur_70 = Lit(ref _sh[28], _ln[28], ((V)(0.2)), ((V)((-1D))));
hopA_71 = V.Null;
phase_72 = new JsStrBuf("idle");
ph0_73 = ((V)(0D));
stone_74 = ((V)(0D));
combo_75 = 0D;
stumbles_76 = 0D;
perfect_77 = 0D;
STONES_78 = Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(4D)), ((V)(6D)));
api_83 = NewObj(7).Put("start", Fn((V _self272, int _argc273, V _a275, V _a276, V _a277, V _a278, V[] _rest274) => {
MC[] _mc279 = _mc;
if (_self272.IsNullish) _self272 = GlobalV;
lap_63 = 0D;
hearts_65 = 3D;
combo_75 = 0D;
perfect_77 = 0D;
cur_70 = Lit(ref _sh[29], _ln[29], ((V)(0.2)), ((V)((-1D))));
hopA_71 = V.Null;
phase_72.Set("run");
Call(plan_79, V.Undef);
InvokeC(me_59, "yaw", ref _mc279[28], ((V)(180D)));
return default;
}, 0, "start", false)).Put("key", Fn((V _self280, int _argc281, V k_287, V dn_288, V _a285, V _a286, V[] _rest282) => {
MC[] _mc292 = _mc;
IC[] _ic291 = _ic;
if (_self280.IsNullish) _self280 = GlobalV;
if (!(Truthy(dn_288))) {
return default;
}
{
foreach (V _k289 in ForInKeys(ACT_26)) {
V a_290 = default;
a_290 = _k289;
if (Truthy(InvokeC(GetC(GetK(ACT_26, a_290), "k", ref _ic291[42]), "includes", ref _mc292[29], k_287))) {
Call(press_82, V.Undef, a_290);
return (true ? V.True : V.False);
}
}
}
return default;
}, 2, "key", false)).Put("down", Fn((V _self293, int _argc294, V _a296, V _a297, V _a298, V _a299, V[] _rest295) => {
if (_self293.IsNullish) _self293 = GlobalV;

return default;
}, 0, "down", false)).Put("_press", press_82).Put("_state", Fn((V _arrowThis306, int _argc300, V _a302, V _a303, V _a304, V _a305, V[] _rest301) => {
IC[] _ic307 = _ic;
return Lit(ref _sh[30], _ln[30], ((V)(lap_63)), ((V)(hearts_65)), ((V)(mi_67)), ((V)(phase_72.Str)), (GetIdx(moves_66, mi_67) is var _t308 && !Truthy(_t308) ? _t308 : ((V)(Round((ToNum(GetC(GetIdx(moves_66, mi_67), "due", ref _ic307[43])) - ToNum(tNow_69)))))), (GetIdx(moves_66, mi_67) is var _t309 && !Truthy(_t309) ? _t309 : GetC(GetIdx(moves_66, mi_67), "act", ref _ic307[44])));
}, 0, "_state", true)).Put("celebrate", Fn((V _self310, int _argc311, V st_317, V _a314, V _a315, V _a316, V[] _rest312) => {
MC[] _mc318 = _mc;
if (_self310.IsNullish) _self310 = GlobalV;
InvokeC(me_59, "yaw", ref _mc318[30], ((V)(0D)));
InvokeC(me_59, "play", ref _mc318[31], ((V)((GeN(st_317, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self319, int _argc320, V dt_326, V t_327, V _a324, V _a325, V[] _rest321) => {
MC[] _mc338 = _mc;
IC[] _ic336 = _ic;
V z_328 = default;
double lift_329 = 0;
V E_330 = default;
Tup s_331 = default;
Tup g_332 = default;
V m_333 = default;
if (_self319.IsNullish) _self319 = GlobalV;
tNow_69 = t_327;
if (string.Equals(phase_72.Str, "run")) {
V m_334 = default;
double bi_335 = 0;
m_334 = GetIdx(moves_66, mi_67);
if (Truthy((m_334 is var _t337 && !Truthy(_t337) ? _t337 : (Gt(t_327, Add(GetC(m_334, "due", ref _ic336[45]), ((V)(230D)))) ? V.True : V.False)))) {
Call(judge_81, V.Undef, m_334, V.Null, ((V)(999D)));
}
bi_335 = System.Math.Floor(((ToNum(t_327) - ToNum(t0_68)) / beat_64));
if ((!SEqN(GetC(api_83, "_bi", ref _ic336[46]), bi_335) && (bi_335 >= (-2D)))) {
SetC(api_83, "_bi", ((V)(bi_335)), ref _ic336[47]);
if ((bi_335 < 0D)) {
InvokeC(SFX_22, "tick", ref _mc338[32]);
}
}
if ((Ge(((V)(mi_67)), GetLen(moves_66)) && !(Truthy(hopA_71)))) {
phase_72.Set("lap");
ph0_73 = t_327;
lap_63++;
Invoke(ctx_42, "add", ((V)((50D + (lap_63 * 10D)))), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.4))), ((V)(JsStrBuf.Begin().S("Lap ").N(lap_63).S("! +").N((50D + (lap_63 * 10D))).End())), ((V)("#ffe36e")));
InvokeC(SFX_22, "score", ref _mc338[33]);
InvokeC(me_59, "yaw", ref _mc338[34], ((V)(0D)));
InvokeC(me_59, "play", ref _mc338[35], ((V)("happy")));
}
}
if (string.Equals(phase_72.Str, "lap")) {
double u_339 = 0;
u_339 = ((ToNum(t_327) - ToNum(ph0_73)) / 1000D);
if (((u_339 > 1.1) && (u_339 < 2.1))) {
SetC(cur_70, "z", Call(lerp_20, V.Undef, GetC(GetI(GetI(cells_55, 7), 0), "z", ref _ic336[48]), ((V)(0.2)), InvokeC(YG_16, "SM", ref _mc338[36], ((V)(((u_339 - 1.1) / 1D))))), ref _ic336[49]);
InvokeC(me_59, "yaw", ref _mc338[37], ((V)(0D)));
InvokeC(me_59, "walk", ref _mc338[38], dt_326, ((V)(1D)), ((V)(0D)));
}
if ((u_339 >= 2.1)) {
InvokeC(me_59, "yaw", ref _mc338[39], ((V)(180D)));
InvokeC(me_59, "play", ref _mc338[40], ((V)("idle")));
SetC(cur_70, "z", ((V)(0.2)), ref _ic336[50]);
SetC(cur_70, "row", ((V)((-1D))), ref _ic336[51]);
if ((lap_63 >= 6D)) {
phase_72.Set("over");
InvokeC(ctx_42, "finish", ref _mc338[41], Lit(ref _sh[31], _ln[31], ((V)(JsStrBuf.Begin().S("6 laps! ").N(perfect_77).S(" perfect").End())), ((V)("Champion!"))));
} else {
phase_72.Set("run");
Call(plan_79, V.Undef);
InvokeC(ctx_42, "toast", ref _mc338[42], ((V)("Faster!")), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.45))), ((V)("#ffffff")));
}
}
}
if (((string.Equals(phase_72.Str, "over") && ((ToNum(t_327) - ToNum(ph0_73)) > 300D)) && !(Truthy(GetC(api_83, "_fin", ref _ic336[52]))))) {
SetC(api_83, "_fin", ((V)(1D)), ref _ic336[53]);
if ((hearts_65 <= 0D)) {
InvokeC(me_59, "yaw", ref _mc338[43], ((V)(0D)));
InvokeC(me_59, "play", ref _mc338[44], ((V)("surprised")));
InvokeC(ctx_42, "finish", ref _mc338[45], Lit(ref _sh[32], _ln[32], ((V)(JsStrBuf.Begin().N(lap_63).S(" lap").S(((lap_63 == 1D) ? "" : "s")).S(" \u00b7 ").N(perfect_77).S(" perfect").End()))));
}
}
z_328 = GetC(cur_70, "z", ref _ic336[54]);
lift_329 = 0D;
E_330 = NewObj(0).V;
if (Truthy(hopA_71)) {
V u_340 = default;
double hh_341 = 0;
u_340 = Call(cl_19, V.Undef, ((V)(((ToNum(t_327) - ToNum(GetC(hopA_71, "t0", ref _ic336[55]))) / ToNum(GetC(hopA_71, "dur", ref _ic336[56]))))), ((V)(0D)), ((V)(1D)));
z_328 = Call(lerp_20, V.Undef, GetC(hopA_71, "from", ref _ic336[57]), GetC(hopA_71, "to", ref _ic336[58]), InvokeC(YG_16, "SM", ref _mc338[46], u_340));
hh_341 = (SEqS(GetC(hopA_71, "act", ref _ic336[59]), "leap") ? 0.42 : 0.22);
lift_329 = (FdLibm.Sin((ToNum(u_340) * System.Math.PI)) * hh_341);
E_330 = (SEqS(GetC(hopA_71, "act", ref _ic336[61]), "split") ? Lit(ref _sh[33], _ln[33], ((V)(((100D * FdLibm.Sin((ToNum(u_340) * System.Math.PI))) + 30D))), ((V)(((100D * FdLibm.Sin((ToNum(u_340) * System.Math.PI))) + 30D))), ((V)((2D * FdLibm.Sin((ToNum(u_340) * System.Math.PI))))), ((V)((2D * FdLibm.Sin((ToNum(u_340) * System.Math.PI))))), ((V)((GtN(u_340, 0.85) ? 0.12 : (-0.05))))) : (SEqS(GetC(hopA_71, "act", ref _ic336[60]), "leap") ? Lit(ref _sh[34], _ln[34], ((V)((150D * FdLibm.Sin((ToNum(u_340) * System.Math.PI))))), ((V)((150D * FdLibm.Sin((ToNum(u_340) * System.Math.PI))))), ((V)((360D * ToNum(InvokeC(YG_16, "SM", ref _mc338[47], u_340))))), ((V)((GtN(u_340, 0.85) ? 0.1 : (-0.06))))) : Lit(ref _sh[35], _ln[35], ((V)(40D)), ((V)(40D)), ((V)((3D * FdLibm.Sin((ToNum(u_340) * System.Math.PI))))), ((V)((GtN(u_340, 0.85) ? 0.08 : (-0.04)))))));
if (Truthy(GetC(hopA_71, "bad", ref _ic336[62]))) {
SetC(E_330, "tilt", ((V)(((FdLibm.Sin((ToNum(u_340) * 20D)) * 6D) * (1D - (ToNum(u_340) * 0.5))))), ref _ic336[63]);
}
if (GeN(u_340, 1D)) {
SetC(cur_70, "z", GetC(hopA_71, "to", ref _ic336[64]), ref _ic336[65]);
hopA_71 = V.Null;
}
} else {
if (string.Equals(phase_72.Str, "run")) {
V m_342 = default;
V pre_343 = default;
m_342 = GetIdx(moves_66, mi_67);
pre_343 = (Truthy(m_342) ? Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_342, "due", ref _ic336[66])) - ToNum(t_327)) / beat_64)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
E_330 = Lit(ref _sh[36], _ln[36], ((V)((0.06 * ToNum(pre_343)))), ((V)((20D + (25D * ToNum(pre_343))))), ((V)((20D + (25D * ToNum(pre_343))))));
}
}
if ((string.Equals(phase_72.Str, "run") || string.Equals(phase_72.Str, "lap"))) {
InvokeC(me_59, "pose", ref _mc338[48], E_330);
}
s_331 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(lift_329)), z_328);
g_332 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(0D)), z_328);
InvokeC(me_59, "set", ref _mc338[49], s_331.Get(0), s_331.Get(1), ((V)((1D * ToNum(s_331.Get(2))))));
InvokeC(meSh_60, "setAttribute", ref _mc338[50], ((V)("cx")), Call(r2_21, V.Undef, g_332.Get(0)));
InvokeC(meSh_60, "setAttribute", ref _mc338[51], ((V)("cy")), Call(r2_21, V.Undef, g_332.Get(1)));
InvokeC(meSh_60, "setAttribute", ref _mc338[52], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((0.3 * ToNum(g_332.Get(2))) * (1D - lift_329))))));
InvokeC(meSh_60, "setAttribute", ref _mc338[53], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((0.08 * ToNum(g_332.Get(2))) * (1D - lift_329))))));
SetC(ringG_57, "innerHTML", ((V)("")), ref _ic336[67]);
m_333 = ((string.Equals(phase_72.Str, "run") ? V.True : V.False) is var _t344 && !Truthy(_t344) ? _t344 : GetIdx(moves_66, mi_67));
if (Truthy(m_333)) {
V u_345 = default;
V A_346 = default;
V rad_347 = default;
V cs_348 = default;
V c_349 = default;
Tup q_350 = default;
V tag_351 = default;
u_345 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_333, "due", ref _ic336[68])) - ToNum(t_327)) / beat_64)))), ((V)(0D)), ((V)(1.2)));
A_346 = GetK(ACT_26, GetC(m_333, "act", ref _ic336[69]));
rad_347 = Call(lerp_20, V.Undef, ((V)(0.62)), ((V)(0.27)), ((V)(Min(1D, ToNum(u_345)))));
cs_348 = GetK(cells_55, GetC(m_333, "row", ref _ic336[70]));
InvokeC(cs_348, "forEach", ref _mc338[54], Fn((V _arrowThis359, int _argc352, V c_358, V _a355, V _a356, V _a357, V[] _rest353) => {
IC[] _ic365 = _ic;
JsStrBuf d_360 = null;
d_360 = JsStrBuf.Local("");
{
double i_361 = 0;
i_361 = 0D;
while (true) {
if (!((i_361 <= 28D))) break;
double a_363 = 0;
Tup q_364 = default;
a_363 = (((i_361 / 28D) * System.Math.PI) * 2D);
q_364 = CallT(P_47, V.Undef, Add(GetC(c_358, "x", ref _ic365[71]), ((V)(((FdLibm.Cos(a_363) * ToNum(rad_347)) * (SEqN(GetLen(cs_348), 2D) ? 0.55 : 1D))))), ((V)(0D)), Add(GetC(c_358, "z", ref _ic365[72]), ((V)(((FdLibm.Sin(a_363) * ToNum(rad_347)) * 0.8)))));
d_360.S((NumTruthy(i_361) ? "L" : "M")).V(Call(r2_21, V.Undef, q_364.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_364.Get(1)));
i_361++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[37], _ln[37], ((V)(string.Concat(d_360.Str, "Z"))), GetC(A_346, "c", ref _ic365[73]), ((V)((0.12 + (0.2 * ToNum(u_345))))), GetC(A_346, "c", ref _ic365[74]), ((V)(3.2)), Call(cl_19, V.Undef, ((V)((ToNum(u_345) * 2D))), ((V)(0D)), ((V)(1D)))), ringG_57);
return default;
}, 1, "", true));
c_349 = (SEqN(GetLen(cs_348), 2D) ? Lit(ref _sh[38], _ln[38], ((V)(0D)), GetC(GetI(cs_348, 0), "z", ref _ic336[75])) : GetI(cs_348, 0));
q_350 = CallT(P_47, V.Undef, GetC(c_349, "x", ref _ic336[76]), ((V)(0D)), GetC(c_349, "z", ref _ic336[77]));
tag_351 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[39], _ln[39], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, q_350.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)(((ToNum(q_350.Get(1)) - ((22D * ToNum(q_350.Get(2))) / 245.7)) - 8D))))).S(")").End())), Call(cl_19, V.Undef, ((V)((ToNum(u_345) * 2D))), ((V)(0D)), ((V)(1D)))), ringG_57);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[40], _ln[40], ((V)((-22D))), ((V)((-11D))), ((V)(44D)), ((V)(20D)), ((V)(10D)), GetC(A_346, "c", ref _ic336[78])), tag_351);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[41], _ln[41], ((V)(4D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffffff"))), tag_351), "textContent", GetC(A_346, "t", ref _ic336[79]), ref _ic336[80]);
InvokeC(Object_keys(btn_62), "forEach", ref _mc338[55], Fn((V _arrowThis373, int _argc366, V k_372, V _a369, V _a370, V _a371, V[] _rest367) => {
IC[] _ic374 = _ic;
SetC(GetC(GetK(btn_62, k_372), "style", ref _ic374[83]), "background", ((V)(((SEq(k_372, GetC(m_333, "act", ref _ic374[82])) && GtN(u_345, 0.5)) ? JsStrBuf.Begin().V(GetC(A_346, "c", ref _ic374[81])).S("22").End() : "#ffffff"))), ref _ic374[84]);
return default;
}, 1, "", true));
}
return default;
}, 2, "update", false)).V;
Call(plan_79, V.Undef);
return api_83;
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
