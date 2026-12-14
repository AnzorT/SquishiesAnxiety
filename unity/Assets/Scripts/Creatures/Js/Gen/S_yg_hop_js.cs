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
_ic = NewIC(90);
_mc = NewMC(63);
_sh = new Shape[44];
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
MC[] _mc390 = _mc;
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
InvokeC(YG_16, "add", ref _mc390[62], NewObj(11).Put("id", ((V)("hop"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hopscotch"))).Put("item", ((V)("Hopscotch Court"))).Put("color", ((V)("#ff7fc0"))).Put("icon", ICON_23).Put("stars", Arr(((V)(180D)), ((V)(420D)), ((V)(700D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Pink = Hop \u00b7 Blue = Split \u00b7 Yellow = Leap over the stone"))).Put("how", Arr(((V)("Press the move as the ring closes on the next square.")), ((V)("Pink Hop for one square, blue Split for the double squares, yellow Leap over the stone.")), ((V)("Keys: \u2190 hop \u00b7 \u2193 split \u00b7 \u2191 leap. 3 hearts, the beat speeds up each lap.")))).Put("make", Fn((V _self35, int _argc36, V ctx_42, V _a39, V _a40, V _a41, V[] _rest37) => {
MC[] _mc152 = _mc;
IC[] _ic187 = _ic;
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
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.95))), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)(5.2))), Arr(((V)((-0.95))), ((V)(5.2)))), Lit(ref _sh[11], _ln[11], ((V)("#e8e1d5"))));
{
double z_182 = 0;
z_182 = (-0.4);
while (true) {
if (!((z_182 < 5.2))) break;
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.86))), ((V)((z_182 + 0.012)))), Arr(((V)(0.86)), ((V)((z_182 + 0.012)))), Arr(((V)(0.86)), ((V)((z_182 + 0.026)))), Arr(((V)((-0.86))), ((V)((z_182 + 0.026))))), Lit(ref _sh[12], _ln[12], ((V)("#faf6ef"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.86))), ((V)(z_182))), Arr(((V)(0.86)), ((V)(z_182))), Arr(((V)(0.86)), ((V)((z_182 + 0.012)))), Arr(((V)((-0.86))), ((V)((z_182 + 0.012))))), Lit(ref _sh[13], _ln[13], ((V)("#9f9483"))));
z_182 = (z_182 + 0.6);
}
}
{
V rnd_184 = default;
JsStrBuf d_185 = null;
JsStrBuf e_186 = null;
rnd_184 = InvokeC(GetC(YG_16, "ST", ref _ic187[24]), "rnd", ref _mc152[16], ((V)(31D)));
d_185 = JsStrBuf.Local("");
e_186 = JsStrBuf.Local("");
{
double i_188 = 0;
i_188 = 0D;
while (true) {
if (!((i_188 < 90D))) break;
Tup s_190 = default;
V r_191 = default;
s_190 = CallT(P_47, V.Undef, ((V)(((-0.84) + (ToNum(Call(rnd_184, V.Undef)) * 1.68)))), ((V)(0D)), ((V)(((-0.3) + (ToNum(Call(rnd_184, V.Undef)) * 5.4)))));
r_191 = Call(r2_21, V.Undef, ((V)((((0.6 + (ToNum(Call(rnd_184, V.Undef)) * 0.8)) * ToNum(s_190.Get(2))) / 245.7))));
if (NumTruthy((i_188 % 3D))) {
d_185.V(InvokeC(GetC(YG_16, "ST", ref _ic187[25]), "C", ref _mc152[17], s_190.Get(0), s_190.Get(1), r_191));
} else {
e_186.V(InvokeC(GetC(YG_16, "ST", ref _ic187[26]), "C", ref _mc152[18], s_190.Get(0), s_190.Get(1), r_191));
}
i_188++;
}
}
InvokeC(GetC(YG_16, "ST", ref _ic187[27]), "P", ref _mc152[19], bg_43, ((V)(d_185.Str)), ((V)("#cbc1b0")));
InvokeC(GetC(YG_16, "ST", ref _ic187[28]), "P", ref _mc152[20], bg_43, ((V)(e_186.Str)), ((V)("#fbf8f2")));
}
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc152[21], Fn((V _arrowThis199, int _argc192, V sd_198, V _a195, V _a196, V _a197, V[] _rest193) => {
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_198) * 0.86))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_198) * 0.95))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_198) * 0.95))), ((V)(5.2))), Arr(((V)((ToNum(sd_198) * 0.86))), ((V)(5.2)))), Lit(ref _sh[14], _ln[14], ((V)("#f8f4ec"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_198) * 0.855))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_198) * 0.875))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_198) * 0.875))), ((V)(5.2))), Arr(((V)((ToNum(sd_198) * 0.855))), ((V)(5.2)))), Lit(ref _sh[15], _ln[15], ((V)("#c3b8a5"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_198) * 0.945))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_198) * 0.965))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_198) * 0.965))), ((V)(5.2))), Arr(((V)((ToNum(sd_198) * 0.945))), ((V)(5.2)))), Lit(ref _sh[16], _ln[16], ((V)("#7d7262"))));
return default;
}, 1, "", true));
court_53 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
chalk_54 = Lit(ref _sh[17], _ln[17], ((V)("none")), ((V)("#ffffff")), ((V)(2.2)), ((V)("round")), ((V)(0.92)));
cells_55 = Arr();
InvokeC(ROWS_24, "forEach", ref _mc152[26], Fn((V _arrowThis208, int _argc200, V r_206, V i_207, V _a204, V _a205, V[] _rest201) => {
MC[] _mc217 = _mc;
double z0_209 = 0;
double z1_210 = 0;
z0_209 = (Z0_48 + (RL_49 * ToNum(i_207)));
z1_210 = (z0_209 + RL_49);
if (SEqS(GetI(r_206, 0), "HOME")) {
JsStrBuf d_211 = null;
double n_212 = 0;
d_211 = JsStrBuf.Local("");
n_212 = 20D;
{
double k_213 = 0;
k_213 = 0D;
while (true) {
if (!((k_213 <= n_212))) break;
double a_215 = 0;
Tup s_216 = default;
a_215 = ((System.Math.PI * k_213) / n_212);
s_216 = CallT(P_47, V.Undef, ((V)((((-FdLibm.Cos(a_215)) * SW_50) * 0.9))), ((V)(0D)), ((V)((z0_209 + ((FdLibm.Sin(a_215) * RL_49) * 1.3)))));
d_211.S((NumTruthy(k_213) ? "L" : "M")).V(Call(r2_21, V.Undef, s_216.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_216.Get(1)));
k_213++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[18], _ln[18], ((V)(string.Concat(d_211.Str, "Z"))), GetK(COL_25, i_207), ((V)(0.75))), court_53);
Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[19], _ln[19], ((V)(string.Concat(d_211.Str, "Z")))), chalk_54), court_53);
PushC(cells_55, ref _mc217[22], Arr(Lit(ref _sh[20], _ln[20], ((V)(0D)), ((V)((z0_209 + (RL_49 * 0.55)))))));
} else {
V xs_218 = default;
xs_218 = (SEqN(GetLen(r_206), 2D) ? Arr(Arr(((V)((-SW_50))), ((V)(0D))), Arr(((V)(0D)), ((V)(SW_50)))) : Arr(Arr(((V)(((-SW_50) / 2D))), ((V)((SW_50 / 2D))))));
PushC(cells_55, ref _mc217[24], InvokeC(xs_218, "map", ref _mc217[23], Fn((V _arrowThis230, int _argc219, V _a221, V _a222, V _a223, V _a224, V[] _rest220) => {
V a_227 = default;
V b_229 = default;
{ V _t225 = ListOf(_a221);
{ V _t226 = GetIdx(_t225, 0D);
a_227 = _t226; }
{ V _t228 = GetIdx(_t225, 1D);
b_229 = _t228; }
}
Call(quad_52, V.Undef, Arr(Arr(a_227, ((V)(z0_209))), Arr(b_229, ((V)(z0_209))), Arr(b_229, ((V)(z1_210))), Arr(a_227, ((V)(z1_210)))), Lit(ref _sh[21], _ln[21], GetK(COL_25, i_207), ((V)(0.75))), court_53);
Call(quad_52, V.Undef, Arr(Arr(a_227, ((V)(z0_209))), Arr(b_229, ((V)(z0_209))), Arr(b_229, ((V)(z1_210))), Arr(a_227, ((V)(z1_210)))), chalk_54, court_53);
return Lit(ref _sh[22], _ln[22], ((V)((ToNum(Add(a_227, b_229)) / 2D))), ((V)(((z0_209 + z1_210) / 2D))));
return default;
}, 1, "", true)));
}
InvokeC(r_206, "forEach", ref _mc217[25], Fn((V _arrowThis239, int _argc231, V lb_237, V j_238, V _a235, V _a236, V[] _rest232) => {
IC[] _ic244 = _ic;
V c_240 = default;
Tup s_241 = default;
double k_242 = 0;
c_240 = (GetK(GetK(cells_55, i_207), j_238) is var _t243 && Truthy(_t243) ? _t243 : GetI(GetK(cells_55, i_207), 0));
s_241 = CallT(P_47, V.Undef, GetC(c_240, "x", ref _ic244[29]), ((V)(0D)), GetC(c_240, "z", ref _ic244[30]));
k_242 = (ToNum(s_241.Get(2)) / 245.7);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[23], _ln[23], ((V)(0D)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, s_241.Get(0))).S(" ").V(Call(r2_21, V.Undef, Add(s_241.Get(1), ((V)((6D * k_242)))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_242 * 1.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((k_242 * 0.62))))).S(")").End())), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)((SEqS(lb_237, "HOME") ? 20D : 30D))), ((V)("#ffffff")), ((V)(0.9))), court_53), "textContent", lb_237, ref _ic244[31]);
return default;
}, 2, "", true));
return default;
}, 2, "", true));
{
double i_245 = 0;
i_245 = 0D;
while (true) {
if (!((i_245 < 8D))) break;
Tup s_247 = default;
s_247 = CallT(P_47, V.Undef, ((V)(((NumTruthy((i_245 % 2D)) ? 1D : (-1D)) * (0.62 + ((i_245 * 0.07) % 0.2))))), ((V)(0D)), ((V)((0.5 + (i_245 * 0.55)))));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[24], _ln[24], Call(r2_21, V.Undef, s_247.Get(0)), Call(r2_21, V.Undef, s_247.Get(1)), Call(r2_21, V.Undef, ((V)(((9D * ToNum(s_247.Get(2))) / 245.7)))), Call(r2_21, V.Undef, ((V)(((3D * ToNum(s_247.Get(2))) / 245.7)))), GetIdx(COL_25, i_245), ((V)(0.4))), court_53);
i_245++;
}
}
{
Tup s_248 = default;
s_248 = CallT(P_47, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(0.15)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[25], _ln[25], Call(r2_21, V.Undef, ((V)((ToNum(s_248.Get(0)) - 9D)))), Call(r2_21, V.Undef, ((V)((ToNum(s_248.Get(1)) - 3D)))), ((V)(18D)), ((V)(6D)), ((V)(3D)), ((V)("#ff8fc8")), ((V)(JsStrBuf.Begin().S("rotate(-20 ").V(Call(r2_21, V.Undef, s_248.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_248.Get(1))).S(")").End()))), court_53);
}
stoneG_56 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
ringG_57 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
shG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
me_59 = InvokeC(ctx_42, "creature", ref _mc152[27], GetC(ctx_42, "playerKey", ref _ic187[32]), Lit(ref _sh[26], _ln[26], ((V)(180D))));
meSh_60 = Invoke(YG_16, "shadow", shG_58, ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(0.2)));
bar_61 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[27], _ln[27], ((V)("position:absolute;left:auto;right:2.5%;width:40%;bottom:4%;display:flex;gap:3%;justify-content:center;pointer-events:none;z-index:6;"))), InvokeC(GetC(GetC(ctx_42, "crl", ref _ic187[33]), "parentNode", ref _ic187[34]), "querySelector", ref _mc152[28], ((V)(".yg-hud"))));
btn_62 = NewObj(0).V;
InvokeC(ctx_42, "hint", ref _mc152[29], ((V)("")));
InvokeC(Object_keys(ACT_26), "forEach", ref _mc152[33], Fn((V _arrowThis256, int _argc249, V k_255, V _a252, V _a253, V _a254, V[] _rest250) => {
MC[] _mc286 = _mc;
IC[] _ic259 = _ic;
V b_257 = default;
V ic_258 = default;
b_257 = Call(D_18, V.Undef, ((V)("button")), Lit(ref _sh[28], _ln[28], GetC(GetK(ACT_26, k_255), "t", ref _ic259[35]), ((V)(JsStrBuf.Begin().S("pointer-events:auto;flex:1;max-width:30%;aspect-ratio:1.65;border:0;border-radius:22%;background:#ffffff;color:").V(GetC(GetK(ACT_26, k_255), "c", ref _ic259[36])).S(";font:700 clamp(12px,4.6cqw,20px)/1 Fredoka,sans-serif;box-shadow:0 1.2cqw 0 ").V(GetC(GetK(ACT_26, k_255), "c", ref _ic259[37])).S(";cursor:pointer;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:4%;touch-action:none;").End()))), bar_61);
ic_258 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[29], _ln[29], ((V)("width:46%;height:46%;"))), b_257);
SetC(ic_258, "innerHTML", ((V)((SEqS(k_255, "hop") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"12\" cy=\"13\" rx=\"4.5\" ry=\"6.5\" fill=\"currentColor\"/><circle cx=\"9\" cy=\"4.5\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"12.5\" cy=\"3.6\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"15.6\" cy=\"4.8\" r=\"1.5\" fill=\"currentColor\"/></svg>" : (SEqS(k_255, "split") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"6.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><ellipse cx=\"17.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><circle cx=\"5\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"8\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"16\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"19\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/></svg>" : "<svg viewBox=\"0 0 24 24\"><path d=\"M3 19Q12 -2 21 19\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><path d=\"M17.5 16.5L21 19.5L22 15\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><ellipse cx=\"12\" cy=\"20\" rx=\"4\" ry=\"2\" fill=\"#8a8f99\"/></svg>")))), ref _ic259[38]);
Call(D_18, V.Undef, ((V)("div")), NewObj(0).V, b_257, GetC(GetK(ACT_26, k_255), "t", ref _ic259[39]));
InvokeC(b_257, "addEventListener", ref _mc286[32], ((V)("pointerdown")), Fn((V _arrowThis267, int _argc260, V e_266, V _a263, V _a264, V _a265, V[] _rest261) => {
MC[] _mc268 = _mc;
IC[] _ic269 = _ic;
InvokeC(e_266, "preventDefault", ref _mc268[30]);
InvokeC(e_266, "stopPropagation", ref _mc268[31]);
Call(press_82, V.Undef, k_255);
SetC(GetC(b_257, "style", ref _ic269[40]), "transform", ((V)("translateY(3px)")), ref _ic269[41]);
Call(GV("setTimeout", ref _ic269[46]), V.Undef, Fn((V _arrowThis284, int _argc278, V _a280, V _a281, V _a282, V _a283, V[] _rest279) => {
IC[] _ic285 = _ic;
return SetC(GetC(b_257, "style", ref _ic285[44]), "transform", ((V)("")), ref _ic285[45]);
}, 0, "", true), ((V)(90D)));
return default;
}, 1, "", true));
SetK(btn_62, k_255, b_257);
return default;
}, 1, "", true));
lap_63 = 0D;
beat_64 = 760D;
hearts_65 = 3D;
moves_66 = Arr();
mi_67 = 0D;
t0_68 = ((V)(0D));
tNow_69 = ((V)(0D));
cur_70 = Lit(ref _sh[30], _ln[30], ((V)(0.2)), ((V)((-1D))));
hopA_71 = V.Null;
phase_72 = new JsStrBuf("idle");
ph0_73 = ((V)(0D));
stone_74 = ((V)(0D));
combo_75 = 0D;
stumbles_76 = 0D;
perfect_77 = 0D;
STONES_78 = Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(4D)), ((V)(6D)));
api_83 = NewObj(7).Put("start", Fn((V _self287, int _argc288, V _a290, V _a291, V _a292, V _a293, V[] _rest289) => {
MC[] _mc294 = _mc;
if (_self287.IsNullish) _self287 = GlobalV;
lap_63 = 0D;
hearts_65 = 3D;
combo_75 = 0D;
perfect_77 = 0D;
cur_70 = Lit(ref _sh[31], _ln[31], ((V)(0.2)), ((V)((-1D))));
hopA_71 = V.Null;
phase_72.Set("run");
Call(plan_79, V.Undef);
InvokeC(me_59, "yaw", ref _mc294[34], ((V)(180D)));
return default;
}, 0, "start", false)).Put("key", Fn((V _self295, int _argc296, V k_302, V dn_303, V _a300, V _a301, V[] _rest297) => {
MC[] _mc307 = _mc;
IC[] _ic306 = _ic;
if (_self295.IsNullish) _self295 = GlobalV;
if (!(Truthy(dn_303))) {
return default;
}
{
foreach (V _k304 in ForInKeys(ACT_26)) {
V a_305 = default;
a_305 = _k304;
if (Truthy(InvokeC(GetC(GetK(ACT_26, a_305), "k", ref _ic306[47]), "includes", ref _mc307[35], k_302))) {
Call(press_82, V.Undef, a_305);
return (true ? V.True : V.False);
}
}
}
return default;
}, 2, "key", false)).Put("down", Fn((V _self308, int _argc309, V _a311, V _a312, V _a313, V _a314, V[] _rest310) => {
if (_self308.IsNullish) _self308 = GlobalV;

return default;
}, 0, "down", false)).Put("_press", press_82).Put("_state", Fn((V _arrowThis321, int _argc315, V _a317, V _a318, V _a319, V _a320, V[] _rest316) => {
IC[] _ic322 = _ic;
return Lit(ref _sh[32], _ln[32], ((V)(lap_63)), ((V)(hearts_65)), ((V)(mi_67)), ((V)(phase_72.Str)), (GetIdx(moves_66, mi_67) is var _t323 && !Truthy(_t323) ? _t323 : ((V)(Round((ToNum(GetC(GetIdx(moves_66, mi_67), "due", ref _ic322[48])) - ToNum(tNow_69)))))), (GetIdx(moves_66, mi_67) is var _t324 && !Truthy(_t324) ? _t324 : GetC(GetIdx(moves_66, mi_67), "act", ref _ic322[49])));
}, 0, "_state", true)).Put("celebrate", Fn((V _self325, int _argc326, V st_332, V _a329, V _a330, V _a331, V[] _rest327) => {
MC[] _mc333 = _mc;
if (_self325.IsNullish) _self325 = GlobalV;
InvokeC(me_59, "yaw", ref _mc333[36], ((V)(0D)));
InvokeC(me_59, "play", ref _mc333[37], ((V)((GeN(st_332, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self334, int _argc335, V dt_341, V t_342, V _a339, V _a340, V[] _rest336) => {
MC[] _mc353 = _mc;
IC[] _ic351 = _ic;
V z_343 = default;
double lift_344 = 0;
V E_345 = default;
Tup s_346 = default;
Tup g_347 = default;
V m_348 = default;
if (_self334.IsNullish) _self334 = GlobalV;
tNow_69 = t_342;
if (string.Equals(phase_72.Str, "run")) {
V m_349 = default;
double bi_350 = 0;
m_349 = GetIdx(moves_66, mi_67);
if (Truthy((m_349 is var _t352 && !Truthy(_t352) ? _t352 : (Gt(t_342, Add(GetC(m_349, "due", ref _ic351[50]), ((V)(230D)))) ? V.True : V.False)))) {
Call(judge_81, V.Undef, m_349, V.Null, ((V)(999D)));
}
bi_350 = System.Math.Floor(((ToNum(t_342) - ToNum(t0_68)) / beat_64));
if ((!SEqN(GetC(api_83, "_bi", ref _ic351[51]), bi_350) && (bi_350 >= (-2D)))) {
SetC(api_83, "_bi", ((V)(bi_350)), ref _ic351[52]);
if ((bi_350 < 0D)) {
InvokeC(SFX_22, "tick", ref _mc353[38]);
}
}
if ((Ge(((V)(mi_67)), GetLen(moves_66)) && !(Truthy(hopA_71)))) {
phase_72.Set("lap");
ph0_73 = t_342;
lap_63++;
Invoke(ctx_42, "add", ((V)((50D + (lap_63 * 10D)))), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.4))), ((V)(JsStrBuf.Begin().S("Lap ").N(lap_63).S("! +").N((50D + (lap_63 * 10D))).End())), ((V)("#ffe36e")));
InvokeC(SFX_22, "score", ref _mc353[39]);
InvokeC(me_59, "yaw", ref _mc353[40], ((V)(0D)));
InvokeC(me_59, "play", ref _mc353[41], ((V)("happy")));
}
}
if (string.Equals(phase_72.Str, "lap")) {
double u_354 = 0;
u_354 = ((ToNum(t_342) - ToNum(ph0_73)) / 1000D);
if (((u_354 > 1.1) && (u_354 < 2.1))) {
SetC(cur_70, "z", Call(lerp_20, V.Undef, GetC(GetI(GetI(cells_55, 7), 0), "z", ref _ic351[53]), ((V)(0.2)), InvokeC(YG_16, "SM", ref _mc353[42], ((V)(((u_354 - 1.1) / 1D))))), ref _ic351[54]);
InvokeC(me_59, "yaw", ref _mc353[43], ((V)(0D)));
InvokeC(me_59, "walk", ref _mc353[44], dt_341, ((V)(1D)), ((V)(0D)));
}
if ((u_354 >= 2.1)) {
InvokeC(me_59, "yaw", ref _mc353[45], ((V)(180D)));
InvokeC(me_59, "play", ref _mc353[46], ((V)("idle")));
SetC(cur_70, "z", ((V)(0.2)), ref _ic351[55]);
SetC(cur_70, "row", ((V)((-1D))), ref _ic351[56]);
if ((lap_63 >= 6D)) {
phase_72.Set("over");
InvokeC(ctx_42, "finish", ref _mc353[47], Lit(ref _sh[33], _ln[33], ((V)(JsStrBuf.Begin().S("6 laps! ").N(perfect_77).S(" perfect").End())), ((V)("Champion!"))));
} else {
phase_72.Set("run");
Call(plan_79, V.Undef);
InvokeC(ctx_42, "toast", ref _mc353[48], ((V)("Faster!")), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.45))), ((V)("#ffffff")));
}
}
}
if (((string.Equals(phase_72.Str, "over") && ((ToNum(t_342) - ToNum(ph0_73)) > 300D)) && !(Truthy(GetC(api_83, "_fin", ref _ic351[57]))))) {
SetC(api_83, "_fin", ((V)(1D)), ref _ic351[58]);
if ((hearts_65 <= 0D)) {
InvokeC(me_59, "yaw", ref _mc353[49], ((V)(0D)));
InvokeC(me_59, "play", ref _mc353[50], ((V)("surprised")));
InvokeC(ctx_42, "finish", ref _mc353[51], Lit(ref _sh[34], _ln[34], ((V)(JsStrBuf.Begin().N(lap_63).S(" lap").S(((lap_63 == 1D) ? "" : "s")).S(" \u00b7 ").N(perfect_77).S(" perfect").End()))));
}
}
z_343 = GetC(cur_70, "z", ref _ic351[59]);
lift_344 = 0D;
E_345 = NewObj(0).V;
if (Truthy(hopA_71)) {
V u_355 = default;
double hh_356 = 0;
u_355 = Call(cl_19, V.Undef, ((V)(((ToNum(t_342) - ToNum(GetC(hopA_71, "t0", ref _ic351[60]))) / ToNum(GetC(hopA_71, "dur", ref _ic351[61]))))), ((V)(0D)), ((V)(1D)));
z_343 = Call(lerp_20, V.Undef, GetC(hopA_71, "from", ref _ic351[62]), GetC(hopA_71, "to", ref _ic351[63]), InvokeC(YG_16, "SM", ref _mc353[52], u_355));
hh_356 = (SEqS(GetC(hopA_71, "act", ref _ic351[64]), "leap") ? 0.42 : 0.22);
lift_344 = (FdLibm.Sin((ToNum(u_355) * System.Math.PI)) * hh_356);
E_345 = (SEqS(GetC(hopA_71, "act", ref _ic351[66]), "split") ? Lit(ref _sh[35], _ln[35], ((V)(((100D * FdLibm.Sin((ToNum(u_355) * System.Math.PI))) + 30D))), ((V)(((100D * FdLibm.Sin((ToNum(u_355) * System.Math.PI))) + 30D))), ((V)((2D * FdLibm.Sin((ToNum(u_355) * System.Math.PI))))), ((V)((2D * FdLibm.Sin((ToNum(u_355) * System.Math.PI))))), ((V)((GtN(u_355, 0.85) ? 0.12 : (-0.05))))) : (SEqS(GetC(hopA_71, "act", ref _ic351[65]), "leap") ? Lit(ref _sh[36], _ln[36], ((V)((150D * FdLibm.Sin((ToNum(u_355) * System.Math.PI))))), ((V)((150D * FdLibm.Sin((ToNum(u_355) * System.Math.PI))))), ((V)((360D * ToNum(InvokeC(YG_16, "SM", ref _mc353[53], u_355))))), ((V)((GtN(u_355, 0.85) ? 0.1 : (-0.06))))) : Lit(ref _sh[37], _ln[37], ((V)(40D)), ((V)(40D)), ((V)((3D * FdLibm.Sin((ToNum(u_355) * System.Math.PI))))), ((V)((GtN(u_355, 0.85) ? 0.08 : (-0.04)))))));
if (Truthy(GetC(hopA_71, "bad", ref _ic351[67]))) {
SetC(E_345, "tilt", ((V)(((FdLibm.Sin((ToNum(u_355) * 20D)) * 6D) * (1D - (ToNum(u_355) * 0.5))))), ref _ic351[68]);
}
if (GeN(u_355, 1D)) {
SetC(cur_70, "z", GetC(hopA_71, "to", ref _ic351[69]), ref _ic351[70]);
hopA_71 = V.Null;
}
} else {
if (string.Equals(phase_72.Str, "run")) {
V m_357 = default;
V pre_358 = default;
m_357 = GetIdx(moves_66, mi_67);
pre_358 = (Truthy(m_357) ? Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_357, "due", ref _ic351[71])) - ToNum(t_342)) / beat_64)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
E_345 = Lit(ref _sh[38], _ln[38], ((V)((0.06 * ToNum(pre_358)))), ((V)((20D + (25D * ToNum(pre_358))))), ((V)((20D + (25D * ToNum(pre_358))))));
}
}
if ((string.Equals(phase_72.Str, "run") || string.Equals(phase_72.Str, "lap"))) {
InvokeC(me_59, "pose", ref _mc353[54], E_345);
}
s_346 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(lift_344)), z_343);
g_347 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(0D)), z_343);
InvokeC(me_59, "set", ref _mc353[55], s_346.Get(0), s_346.Get(1), ((V)((1D * ToNum(s_346.Get(2))))));
InvokeC(meSh_60, "setAttribute", ref _mc353[56], ((V)("cx")), Call(r2_21, V.Undef, g_347.Get(0)));
InvokeC(meSh_60, "setAttribute", ref _mc353[57], ((V)("cy")), Call(r2_21, V.Undef, g_347.Get(1)));
InvokeC(meSh_60, "setAttribute", ref _mc353[58], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((0.3 * ToNum(g_347.Get(2))) * (1D - lift_344))))));
InvokeC(meSh_60, "setAttribute", ref _mc353[59], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((0.08 * ToNum(g_347.Get(2))) * (1D - lift_344))))));
SetC(ringG_57, "innerHTML", ((V)("")), ref _ic351[72]);
m_348 = ((string.Equals(phase_72.Str, "run") ? V.True : V.False) is var _t359 && !Truthy(_t359) ? _t359 : GetIdx(moves_66, mi_67));
if (Truthy(m_348)) {
V u_360 = default;
V A_361 = default;
V rad_362 = default;
V cs_363 = default;
V c_364 = default;
Tup q_365 = default;
V tag_366 = default;
u_360 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_348, "due", ref _ic351[73])) - ToNum(t_342)) / beat_64)))), ((V)(0D)), ((V)(1.2)));
A_361 = GetK(ACT_26, GetC(m_348, "act", ref _ic351[74]));
rad_362 = Call(lerp_20, V.Undef, ((V)(0.62)), ((V)(0.27)), ((V)(Min(1D, ToNum(u_360)))));
cs_363 = GetK(cells_55, GetC(m_348, "row", ref _ic351[75]));
InvokeC(cs_363, "forEach", ref _mc353[60], Fn((V _arrowThis374, int _argc367, V c_373, V _a370, V _a371, V _a372, V[] _rest368) => {
IC[] _ic380 = _ic;
JsStrBuf d_375 = null;
d_375 = JsStrBuf.Local("");
{
double i_376 = 0;
i_376 = 0D;
while (true) {
if (!((i_376 <= 28D))) break;
double a_378 = 0;
Tup q_379 = default;
a_378 = (((i_376 / 28D) * System.Math.PI) * 2D);
q_379 = CallT(P_47, V.Undef, Add(GetC(c_373, "x", ref _ic380[76]), ((V)(((FdLibm.Cos(a_378) * ToNum(rad_362)) * (SEqN(GetLen(cs_363), 2D) ? 0.55 : 1D))))), ((V)(0D)), Add(GetC(c_373, "z", ref _ic380[77]), ((V)(((FdLibm.Sin(a_378) * ToNum(rad_362)) * 0.8)))));
d_375.S((NumTruthy(i_376) ? "L" : "M")).V(Call(r2_21, V.Undef, q_379.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_379.Get(1)));
i_376++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[39], _ln[39], ((V)(string.Concat(d_375.Str, "Z"))), GetC(A_361, "c", ref _ic380[78]), ((V)((0.12 + (0.2 * ToNum(u_360))))), GetC(A_361, "c", ref _ic380[79]), ((V)(3.2)), Call(cl_19, V.Undef, ((V)((ToNum(u_360) * 2D))), ((V)(0D)), ((V)(1D)))), ringG_57);
return default;
}, 1, "", true));
c_364 = (SEqN(GetLen(cs_363), 2D) ? Lit(ref _sh[40], _ln[40], ((V)(0D)), GetC(GetI(cs_363, 0), "z", ref _ic351[80])) : GetI(cs_363, 0));
q_365 = CallT(P_47, V.Undef, GetC(c_364, "x", ref _ic351[81]), ((V)(0D)), GetC(c_364, "z", ref _ic351[82]));
tag_366 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[41], _ln[41], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, q_365.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)(((ToNum(q_365.Get(1)) - ((22D * ToNum(q_365.Get(2))) / 245.7)) - 8D))))).S(")").End())), Call(cl_19, V.Undef, ((V)((ToNum(u_360) * 2D))), ((V)(0D)), ((V)(1D)))), ringG_57);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[42], _ln[42], ((V)((-22D))), ((V)((-11D))), ((V)(44D)), ((V)(20D)), ((V)(10D)), GetC(A_361, "c", ref _ic351[83])), tag_366);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[43], _ln[43], ((V)(4D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffffff"))), tag_366), "textContent", GetC(A_361, "t", ref _ic351[84]), ref _ic351[85]);
InvokeC(Object_keys(btn_62), "forEach", ref _mc353[61], Fn((V _arrowThis388, int _argc381, V k_387, V _a384, V _a385, V _a386, V[] _rest382) => {
IC[] _ic389 = _ic;
SetC(GetC(GetK(btn_62, k_387), "style", ref _ic389[88]), "background", ((V)(((SEq(k_387, GetC(m_348, "act", ref _ic389[87])) && GtN(u_360, 0.5)) ? JsStrBuf.Begin().V(GetC(A_361, "c", ref _ic389[86])).S("22").End() : "#ffffff"))), ref _ic389[89]);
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
