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
_ic = NewIC(91);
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
MC[] _mc404 = _mc;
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
InvokeC(YG_16, "add", ref _mc404[62], NewObj(12).Put("id", ((V)("hop"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Hopscotch"))).Put("item", ((V)("Hopscotch Court"))).Put("color", ((V)("#ff7fc0"))).Put("icon", ICON_23).Put("stars", Arr(((V)(180D)), ((V)(420D)), ((V)(700D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Pink = Hop \u00b7 Blue = Split \u00b7 Yellow = Leap over the stone"))).Put("how", Arr(((V)("Press the move as the ring closes on the next square.")), ((V)("Pink Hop for one square, blue Split for the double squares, yellow Leap over the stone.")), ((V)("Keys: \u2190 hop \u00b7 \u2193 split \u00b7 \u2191 leap. 3 hearts, the beat speeds up each lap.")))).Put("make", Fn((V _self35, int _argc36, V ctx_42, V _a39, V _a40, V _a41, V[] _rest37) => {
MC[] _mc156 = _mc;
IC[] _ic191 = _ic;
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
V plan_84 = default;
V drawStone_85 = default;
V judge_86 = default;
V press_87 = default;
V api_88 = default;
if (_self35.IsNullish) _self35 = GlobalV;
plan_84 = Fn((V _self89, int _argc90, V _a92, V _a93, V _a94, V _a95, V[] _rest91) => {
MC[] _mc99 = _mc;
double r_96 = 0;
if (_self89.IsNullish) _self89 = GlobalV;
stone_79 = GetIdx(STONES_83, (lap_68 % ToNum(GetLen(STONES_83))));
moves_71 = Arr();
r_96 = (-1D);
while ((r_96 < 7D)) {
double nx_97 = 0;
V a_98 = default;
nx_97 = (r_96 + 1D);
a_98 = V.Undef;
if (SEqN(stone_79, nx_97)) {
nx_97++;
a_98 = ((V)("leap"));
} else {
a_98 = ((V)((SEqN(GetLen(GetIdx(ROWS_24, nx_97)), 2D) ? "split" : "hop")));
}
PushC(moves_71, ref _mc99[0], Lit(ref _sh[4], _ln[4], ((V)(nx_97)), a_98, ((V)(0D)), ((V)(0D))));
r_96 = nx_97;
}
beat_69 = Max(430D, (760D * Pow(0.92, lap_68)));
t0_73 = Add(tNow_74, ((V)((beat_69 * 2D))));
InvokeC(moves_71, "forEach", ref _mc99[1], Fn((V _arrowThis108, int _argc100, V m_106, V i_107, V _a104, V _a105, V[] _rest101) => {
IC[] _ic109 = _ic;
return SetC(m_106, "due", Add(t0_73, ((V)((beat_69 * ToNum(i_107))))), ref _ic109[5]);
}, 2, "", true));
mi_72 = 0D;
Call(drawStone_85, V.Undef);
InvokeC(ctx_42, "hearts", ref _mc99[2], ((V)(hearts_70)));
InvokeC(ctx_42, "timer", ref _mc99[3], ((V)(ToStrS(((V)(lap_68))))), ((V)("hop")));
return default;
}, 0, "plan", false);
drawStone_85 = Fn((V _self110, int _argc111, V _a113, V _a114, V _a115, V _a116, V[] _rest112) => {
IC[] _ic120 = _ic;
V c_117 = default;
Tup s_118 = default;
double k_119 = 0;
if (_self110.IsNullish) _self110 = GlobalV;
SetC(stoneG_56, "innerHTML", ((V)("")), ref _ic120[6]);
c_117 = GetI(GetK(cells_55, stone_79), 0);
s_118 = CallT(P_47, V.Undef, GetC(c_117, "x", ref _ic120[7]), ((V)(0D)), GetC(c_117, "z", ref _ic120[8]));
k_119 = (ToNum(s_118.Get(2)) / 245.7);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[5], _ln[5], Call(r2_21, V.Undef, s_118.Get(0)), Call(r2_21, V.Undef, Add(s_118.Get(1), ((V)((2D * k_119))))), Call(r2_21, V.Undef, ((V)((11D * k_119)))), Call(r2_21, V.Undef, ((V)((4.2 * k_119)))), ((V)("#6f7480"))), stoneG_56);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[6], _ln[6], Call(r2_21, V.Undef, s_118.Get(0)), Call(r2_21, V.Undef, s_118.Get(1)), Call(r2_21, V.Undef, ((V)((10D * k_119)))), Call(r2_21, V.Undef, ((V)((4.6 * k_119)))), ((V)("#9aa0ab"))), stoneG_56);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[7], _ln[7], Call(r2_21, V.Undef, ((V)((ToNum(s_118.Get(0)) - (3D * k_119))))), Call(r2_21, V.Undef, ((V)((ToNum(s_118.Get(1)) - (1.4 * k_119))))), Call(r2_21, V.Undef, ((V)((4D * k_119)))), Call(r2_21, V.Undef, ((V)((1.6 * k_119)))), ((V)("#c9ced6"))), stoneG_56);
return default;
}, 0, "drawStone", false);
judge_86 = Fn((V _self121, int _argc122, V m_128, V act_129, V dt_130, V _a127, V[] _rest123) => {
MC[] _mc137 = _mc;
IC[] _ic136 = _ic;
V ok_131 = default;
double a_132 = 0;
V txt_133 = default;
V col_134 = default;
double pts_135 = 0;
if (_self121.IsNullish) _self121 = GlobalV;
SetC(m_128, "done", ((V)(1D)), ref _ic136[9]);
mi_72++;
ok_131 = (SEq(act_129, GetC(m_128, "act", ref _ic136[10])) ? V.True : V.False);
a_132 = System.Math.Abs(ToNum(dt_130));
txt_133 = V.Undef;
col_134 = V.Undef;
pts_135 = 0D;
if (!(Truthy(ok_131))) {
txt_133 = ((V)((Truthy(act_129) ? "Oops!" : "Miss!")));
col_134 = ((V)("#ff7a8a"));
hearts_70--;
combo_80 = 0D;
stumbles_81 = 1D;
InvokeC(SFX_22, "miss", ref _mc137[4]);
} else {
if ((a_132 < 85D)) {
txt_133 = ((V)("Perfect!"));
col_134 = ((V)("#ffe36e"));
pts_135 = 30D;
perfect_82++;
} else {
if ((a_132 < 165D)) {
txt_133 = ((V)("Good"));
col_134 = ((V)("#8fe0ff"));
pts_135 = 15D;
} else {
txt_133 = ((V)("OK"));
col_134 = ((V)("#ffffff"));
pts_135 = 5D;
}
}
}
if (Truthy(ok_131)) {
combo_80++;
pts_135 = (pts_135 + Min(20D, (System.Math.Floor((combo_80 / 4D)) * 5D)));
InvokeC(SFX_22, "pop", ref _mc137[5]);
}
if (NumTruthy(pts_135)) {
InvokeC(ctx_42, "add", ref _mc137[6], ((V)(pts_135)));
}
InvokeC(ctx_42, "toast", ref _mc137[7], ((V)(JsStrBuf.Begin().V(txt_133).S((Truthy((ok_131 is var _t138 && !Truthy(_t138) ? _t138 : ((combo_80 >= 8D) ? V.True : V.False))) ? JsStrBuf.Begin().S(" x").N(combo_80).End() : "")).End())), ((V)(JX_61)), ((V)(JY_62)), col_134);
InvokeC(ctx_42, "hearts", ref _mc137[8], ((V)(Max(0D, hearts_70))));
hopA_76 = Lit(ref _sh[8], _ln[8], GetC(cur_75, "z", ref _ic136[11]), GetC(GetI(GetK(cells_55, GetC(m_128, "row", ref _ic136[12])), 0), "z", ref _ic136[13]), GetC(m_128, "row", ref _ic136[14]), GetC(m_128, "act", ref _ic136[15]), tNow_74, ((V)((Min(420D, (beat_69 * 0.7)) * (SEqS(GetC(m_128, "act", ref _ic136[16]), "leap") ? 1.2 : 1D)))), (!(Truthy(ok_131)) ? V.True : V.False));
SetC(cur_75, "row", GetC(m_128, "row", ref _ic136[17]), ref _ic136[18]);
if ((hearts_70 <= 0D)) {
phase_77.Set("over");
ph0_78 = tNow_74;
}
return default;
}, 3, "judge", false);
press_87 = Fn((V _self139, int _argc140, V k_146, V _a143, V _a144, V _a145, V[] _rest141) => {
MC[] _mc150 = _mc;
IC[] _ic149 = _ic;
V m_147 = default;
double dt_148 = 0;
if (_self139.IsNullish) _self139 = GlobalV;
if ((!(Truthy(GetC(ctx_42, "playing", ref _ic149[19]))) || !string.Equals(phase_77.Str, "run"))) {
return default;
}
m_147 = GetIdx(moves_71, mi_72);
if (!(Truthy(m_147))) {
return default;
}
dt_148 = (ToNum(tNow_74) - ToNum(GetC(m_147, "due", ref _ic149[20])));
if ((dt_148 < (-230D))) {
InvokeC(SFX_22, "tap", ref _mc150[9]);
return default;
}
Call(judge_86, V.Undef, m_147, k_146, ((V)(dt_148)));
return default;
}, 1, "press", false);
{ V _t151 = ctx_42;
if (_t151.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t151));
{ V _t152 = Get(_t151, "bg");
bg_43 = _t152; }
{ V _t153 = Get(_t151, "fg");
fg_44 = _t153; }
{ V _t154 = Get(_t151, "W");
W_45 = _t154; }
{ V _t155 = Get(_t151, "H");
H_46 = _t155; } }
P_47 = InvokeC(YG_16, "cam", ref _mc156[10], ((V)(2D)), ((V)(2.2)), ((V)(95D)), ((V)(125D)));
Z0_48 = 0.35;
RL_49 = 0.5;
SW_50 = 0.5;
InvokeC(YG_16, "yard", ref _mc156[11], bg_43, Lit(ref _sh[9], _ln[9], ((V)(150D)), (false ? V.True : V.False)));
rowZ_51 = Fn((V _arrowThis164, int _argc157, V i_163, V _a160, V _a161, V _a162, V[] _rest158) => {
return ((V)((Z0_48 + (RL_49 * ToNum(Add(i_163, ((V)(0.5))))))));
}, 1, "", true);
quad_52 = Fn((V _arrowThis174, int _argc165, V pts_171, V a_172, V p_173, V _a170, V[] _rest166) => {
MC[] _mc184 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_171, "map", ref _mc184[12], Fn((V _arrowThis182, int _argc175, V q_181, V _a178, V _a179, V _a180, V[] _rest176) => {
Tup s_183 = default;
s_183 = CallT(P_47, V.Undef, GetI(q_181, 0), ((V)(0D)), GetI(q_181, 1));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_183.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_183.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc184[13], ((V)("L")))).S("Z").End()))), a_172), (p_173 is var _t185 && Truthy(_t185) ? _t185 : bg_43));
}, 3, "", true);
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.95))), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)((-0.4)))), Arr(((V)(0.95)), ((V)(5.2))), Arr(((V)((-0.95))), ((V)(5.2)))), Lit(ref _sh[11], _ln[11], ((V)("#e8e1d5"))));
{
double z_186 = 0;
z_186 = (-0.4);
while (true) {
if (!((z_186 < 5.2))) break;
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.86))), ((V)((z_186 + 0.012)))), Arr(((V)(0.86)), ((V)((z_186 + 0.012)))), Arr(((V)(0.86)), ((V)((z_186 + 0.026)))), Arr(((V)((-0.86))), ((V)((z_186 + 0.026))))), Lit(ref _sh[12], _ln[12], ((V)("#faf6ef"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((-0.86))), ((V)(z_186))), Arr(((V)(0.86)), ((V)(z_186))), Arr(((V)(0.86)), ((V)((z_186 + 0.012)))), Arr(((V)((-0.86))), ((V)((z_186 + 0.012))))), Lit(ref _sh[13], _ln[13], ((V)("#9f9483"))));
z_186 = (z_186 + 0.6);
}
}
{
V rnd_188 = default;
JsStrBuf d_189 = null;
JsStrBuf e_190 = null;
rnd_188 = InvokeC(GetC(YG_16, "ST", ref _ic191[21]), "rnd", ref _mc156[14], ((V)(31D)));
d_189 = JsStrBuf.Local("");
e_190 = JsStrBuf.Local("");
{
double i_192 = 0;
i_192 = 0D;
while (true) {
if (!((i_192 < 90D))) break;
Tup s_194 = default;
V r_195 = default;
s_194 = CallT(P_47, V.Undef, ((V)(((-0.84) + (ToNum(Call(rnd_188, V.Undef)) * 1.68)))), ((V)(0D)), ((V)(((-0.3) + (ToNum(Call(rnd_188, V.Undef)) * 5.4)))));
r_195 = Call(r2_21, V.Undef, ((V)((((0.6 + (ToNum(Call(rnd_188, V.Undef)) * 0.8)) * ToNum(s_194.Get(2))) / 245.7))));
if (NumTruthy((i_192 % 3D))) {
d_189.V(InvokeC(GetC(YG_16, "ST", ref _ic191[22]), "C", ref _mc156[15], s_194.Get(0), s_194.Get(1), r_195));
} else {
e_190.V(InvokeC(GetC(YG_16, "ST", ref _ic191[23]), "C", ref _mc156[16], s_194.Get(0), s_194.Get(1), r_195));
}
i_192++;
}
}
InvokeC(GetC(YG_16, "ST", ref _ic191[24]), "P", ref _mc156[17], bg_43, ((V)(d_189.Str)), ((V)("#cbc1b0")));
InvokeC(GetC(YG_16, "ST", ref _ic191[25]), "P", ref _mc156[18], bg_43, ((V)(e_190.Str)), ((V)("#fbf8f2")));
}
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc156[19], Fn((V _arrowThis203, int _argc196, V sd_202, V _a199, V _a200, V _a201, V[] _rest197) => {
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_202) * 0.86))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_202) * 0.95))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_202) * 0.95))), ((V)(5.2))), Arr(((V)((ToNum(sd_202) * 0.86))), ((V)(5.2)))), Lit(ref _sh[14], _ln[14], ((V)("#f8f4ec"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_202) * 0.855))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_202) * 0.875))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_202) * 0.875))), ((V)(5.2))), Arr(((V)((ToNum(sd_202) * 0.855))), ((V)(5.2)))), Lit(ref _sh[15], _ln[15], ((V)("#c3b8a5"))));
Call(quad_52, V.Undef, Arr(Arr(((V)((ToNum(sd_202) * 0.945))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_202) * 0.965))), ((V)((-0.4)))), Arr(((V)((ToNum(sd_202) * 0.965))), ((V)(5.2))), Arr(((V)((ToNum(sd_202) * 0.945))), ((V)(5.2)))), Lit(ref _sh[16], _ln[16], ((V)("#7d7262"))));
return default;
}, 1, "", true));
court_53 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
chalk_54 = Lit(ref _sh[17], _ln[17], ((V)("none")), ((V)("#ffffff")), ((V)(2.2)), ((V)("round")), ((V)(0.92)));
cells_55 = Arr();
InvokeC(ROWS_24, "forEach", ref _mc156[24], Fn((V _arrowThis212, int _argc204, V r_210, V i_211, V _a208, V _a209, V[] _rest205) => {
MC[] _mc221 = _mc;
double z0_213 = 0;
double z1_214 = 0;
z0_213 = (Z0_48 + (RL_49 * ToNum(i_211)));
z1_214 = (z0_213 + RL_49);
if (SEqS(GetI(r_210, 0), "HOME")) {
JsStrBuf d_215 = null;
double n_216 = 0;
d_215 = JsStrBuf.Local("");
n_216 = 20D;
{
double k_217 = 0;
k_217 = 0D;
while (true) {
if (!((k_217 <= n_216))) break;
double a_219 = 0;
Tup s_220 = default;
a_219 = ((System.Math.PI * k_217) / n_216);
s_220 = CallT(P_47, V.Undef, ((V)((((-FdLibm.Cos(a_219)) * SW_50) * 0.9))), ((V)(0D)), ((V)((z0_213 + ((FdLibm.Sin(a_219) * RL_49) * 1.3)))));
d_215.S((NumTruthy(k_217) ? "L" : "M")).V(Call(r2_21, V.Undef, s_220.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_220.Get(1)));
k_217++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[18], _ln[18], ((V)(string.Concat(d_215.Str, "Z"))), GetK(COL_25, i_211), ((V)(0.75))), court_53);
Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[19], _ln[19], ((V)(string.Concat(d_215.Str, "Z")))), chalk_54), court_53);
PushC(cells_55, ref _mc221[20], Arr(Lit(ref _sh[20], _ln[20], ((V)(0D)), ((V)((z0_213 + (RL_49 * 0.55)))))));
} else {
V xs_222 = default;
xs_222 = (SEqN(GetLen(r_210), 2D) ? Arr(Arr(((V)((-SW_50))), ((V)(0D))), Arr(((V)(0D)), ((V)(SW_50)))) : Arr(Arr(((V)(((-SW_50) / 2D))), ((V)((SW_50 / 2D))))));
PushC(cells_55, ref _mc221[22], InvokeC(xs_222, "map", ref _mc221[21], Fn((V _arrowThis234, int _argc223, V _a225, V _a226, V _a227, V _a228, V[] _rest224) => {
V a_231 = default;
V b_233 = default;
{ V _t229 = ListOf(_a225);
{ V _t230 = GetIdx(_t229, 0D);
a_231 = _t230; }
{ V _t232 = GetIdx(_t229, 1D);
b_233 = _t232; }
}
Call(quad_52, V.Undef, Arr(Arr(a_231, ((V)(z0_213))), Arr(b_233, ((V)(z0_213))), Arr(b_233, ((V)(z1_214))), Arr(a_231, ((V)(z1_214)))), Lit(ref _sh[21], _ln[21], GetK(COL_25, i_211), ((V)(0.75))), court_53);
Call(quad_52, V.Undef, Arr(Arr(a_231, ((V)(z0_213))), Arr(b_233, ((V)(z0_213))), Arr(b_233, ((V)(z1_214))), Arr(a_231, ((V)(z1_214)))), chalk_54, court_53);
return Lit(ref _sh[22], _ln[22], ((V)((ToNum(Add(a_231, b_233)) / 2D))), ((V)(((z0_213 + z1_214) / 2D))));
return default;
}, 1, "", true)));
}
InvokeC(r_210, "forEach", ref _mc221[23], Fn((V _arrowThis243, int _argc235, V lb_241, V j_242, V _a239, V _a240, V[] _rest236) => {
IC[] _ic248 = _ic;
V c_244 = default;
Tup s_245 = default;
double k_246 = 0;
c_244 = (GetK(GetK(cells_55, i_211), j_242) is var _t247 && Truthy(_t247) ? _t247 : GetI(GetK(cells_55, i_211), 0));
s_245 = CallT(P_47, V.Undef, GetC(c_244, "x", ref _ic248[26]), ((V)(0D)), GetC(c_244, "z", ref _ic248[27]));
k_246 = (ToNum(s_245.Get(2)) / 245.7);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[23], _ln[23], ((V)(0D)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, s_245.Get(0))).S(" ").V(Call(r2_21, V.Undef, Add(s_245.Get(1), ((V)((6D * k_246)))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_246 * 1.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((k_246 * 0.62))))).S(")").End())), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)((SEqS(lb_241, "HOME") ? 20D : 30D))), ((V)("#ffffff")), ((V)(0.9))), court_53), "textContent", lb_241, ref _ic248[28]);
return default;
}, 2, "", true));
return default;
}, 2, "", true));
{
double i_249 = 0;
i_249 = 0D;
while (true) {
if (!((i_249 < 8D))) break;
Tup s_251 = default;
s_251 = CallT(P_47, V.Undef, ((V)(((NumTruthy((i_249 % 2D)) ? 1D : (-1D)) * (0.62 + ((i_249 * 0.07) % 0.2))))), ((V)(0D)), ((V)((0.5 + (i_249 * 0.55)))));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[24], _ln[24], Call(r2_21, V.Undef, s_251.Get(0)), Call(r2_21, V.Undef, s_251.Get(1)), Call(r2_21, V.Undef, ((V)(((9D * ToNum(s_251.Get(2))) / 245.7)))), Call(r2_21, V.Undef, ((V)(((3D * ToNum(s_251.Get(2))) / 245.7)))), GetIdx(COL_25, i_249), ((V)(0.4))), court_53);
i_249++;
}
}
{
Tup s_252 = default;
s_252 = CallT(P_47, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(0.15)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[25], _ln[25], Call(r2_21, V.Undef, ((V)((ToNum(s_252.Get(0)) - 9D)))), Call(r2_21, V.Undef, ((V)((ToNum(s_252.Get(1)) - 3D)))), ((V)(18D)), ((V)(6D)), ((V)(3D)), ((V)("#ff8fc8")), ((V)(JsStrBuf.Begin().S("rotate(-20 ").V(Call(r2_21, V.Undef, s_252.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_252.Get(1))).S(")").End()))), court_53);
}
stoneG_56 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
ringG_57 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
shG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_43);
tipG_59 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_44);
CS_60 = 1.25;
JX_61 = (ToNum(W_45) * 0.2);
JY_62 = (ToNum(H_46) * 0.42);
me_63 = InvokeC(ctx_42, "creature", ref _mc156[25], GetC(ctx_42, "playerKey", ref _ic191[29]), Lit(ref _sh[26], _ln[26], ((V)(180D))));
meSh_64 = Invoke(YG_16, "shadow", shG_58, ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(0.2)));
bar_65 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[27], _ln[27], ((V)("position:absolute;left:auto;right:2.5%;width:40%;bottom:4%;display:flex;gap:3%;justify-content:center;pointer-events:none;z-index:6;"))), InvokeC(GetC(GetC(ctx_42, "crl", ref _ic191[30]), "parentNode", ref _ic191[31]), "querySelector", ref _mc156[26], ((V)(".yg-hud"))));
btn_66 = NewObj(0).V;
InvokeC(ctx_42, "hint", ref _mc156[27], ((V)("")));
InvokeC(Object_keys(ACT_26), "forEach", ref _mc156[31], Fn((V _arrowThis260, int _argc253, V k_259, V _a256, V _a257, V _a258, V[] _rest254) => {
MC[] _mc290 = _mc;
IC[] _ic263 = _ic;
V b_261 = default;
V ic_262 = default;
b_261 = Call(D_18, V.Undef, ((V)("button")), Lit(ref _sh[28], _ln[28], GetC(GetK(ACT_26, k_259), "t", ref _ic263[32]), ((V)(JsStrBuf.Begin().S("pointer-events:auto;flex:1;max-width:30%;aspect-ratio:1.65;border:0;border-radius:22%;background:#ffffff;color:").V(GetC(GetK(ACT_26, k_259), "c", ref _ic263[33])).S(";font:700 clamp(12px,4.6cqw,20px)/1 Fredoka,sans-serif;box-shadow:0 1.2cqw 0 ").V(GetC(GetK(ACT_26, k_259), "c", ref _ic263[34])).S(";cursor:pointer;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:4%;touch-action:none;").End()))), bar_65);
ic_262 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[29], _ln[29], ((V)("width:46%;height:46%;"))), b_261);
SetC(ic_262, "innerHTML", ((V)((SEqS(k_259, "hop") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"12\" cy=\"13\" rx=\"4.5\" ry=\"6.5\" fill=\"currentColor\"/><circle cx=\"9\" cy=\"4.5\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"12.5\" cy=\"3.6\" r=\"1.6\" fill=\"currentColor\"/><circle cx=\"15.6\" cy=\"4.8\" r=\"1.5\" fill=\"currentColor\"/></svg>" : (SEqS(k_259, "split") ? "<svg viewBox=\"0 0 24 24\"><ellipse cx=\"6.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><ellipse cx=\"17.5\" cy=\"14\" rx=\"3.6\" ry=\"5.6\" fill=\"currentColor\"/><circle cx=\"5\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"8\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"16\" cy=\"5.6\" r=\"1.3\" fill=\"currentColor\"/><circle cx=\"19\" cy=\"6.2\" r=\"1.3\" fill=\"currentColor\"/></svg>" : "<svg viewBox=\"0 0 24 24\"><path d=\"M3 19Q12 -2 21 19\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><path d=\"M17.5 16.5L21 19.5L22 15\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><ellipse cx=\"12\" cy=\"20\" rx=\"4\" ry=\"2\" fill=\"#8a8f99\"/></svg>")))), ref _ic263[35]);
Call(D_18, V.Undef, ((V)("div")), NewObj(0).V, b_261, GetC(GetK(ACT_26, k_259), "t", ref _ic263[36]));
InvokeC(b_261, "addEventListener", ref _mc290[30], ((V)("pointerdown")), Fn((V _arrowThis271, int _argc264, V e_270, V _a267, V _a268, V _a269, V[] _rest265) => {
MC[] _mc272 = _mc;
IC[] _ic273 = _ic;
InvokeC(e_270, "preventDefault", ref _mc272[28]);
InvokeC(e_270, "stopPropagation", ref _mc272[29]);
Call(press_87, V.Undef, k_259);
SetC(GetC(b_261, "style", ref _ic273[37]), "transform", ((V)("translateY(3px)")), ref _ic273[38]);
Call(GV("setTimeout", ref _ic273[43]), V.Undef, Fn((V _arrowThis288, int _argc282, V _a284, V _a285, V _a286, V _a287, V[] _rest283) => {
IC[] _ic289 = _ic;
return SetC(GetC(b_261, "style", ref _ic289[41]), "transform", ((V)("")), ref _ic289[42]);
}, 0, "", true), ((V)(90D)));
return default;
}, 1, "", true));
SetK(btn_66, k_259, b_261);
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
STONES_83 = Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(4D)), ((V)(6D)));
api_88 = NewObj(7).Put("start", Fn((V _self291, int _argc292, V _a294, V _a295, V _a296, V _a297, V[] _rest293) => {
MC[] _mc298 = _mc;
if (_self291.IsNullish) _self291 = GlobalV;
lap_68 = 0D;
hearts_70 = 3D;
combo_80 = 0D;
perfect_82 = 0D;
cur_75 = Lit(ref _sh[31], _ln[31], ((V)(0.2)), ((V)((-1D))));
hopA_76 = V.Null;
phase_77.Set("run");
Call(plan_84, V.Undef);
InvokeC(me_63, "yaw", ref _mc298[32], ((V)(180D)));
return default;
}, 0, "start", false)).Put("key", Fn((V _self299, int _argc300, V k_306, V dn_307, V _a304, V _a305, V[] _rest301) => {
MC[] _mc311 = _mc;
IC[] _ic310 = _ic;
if (_self299.IsNullish) _self299 = GlobalV;
if (!(Truthy(dn_307))) {
return default;
}
{
foreach (V _k308 in ForInKeys(ACT_26)) {
V a_309 = default;
a_309 = _k308;
if (Truthy(InvokeC(GetC(GetK(ACT_26, a_309), "k", ref _ic310[44]), "includes", ref _mc311[33], k_306))) {
Call(press_87, V.Undef, a_309);
return (true ? V.True : V.False);
}
}
}
return default;
}, 2, "key", false)).Put("down", Fn((V _self312, int _argc313, V _a315, V _a316, V _a317, V _a318, V[] _rest314) => {
if (_self312.IsNullish) _self312 = GlobalV;

return default;
}, 0, "down", false)).Put("_press", press_87).Put("_state", Fn((V _arrowThis325, int _argc319, V _a321, V _a322, V _a323, V _a324, V[] _rest320) => {
IC[] _ic326 = _ic;
return Lit(ref _sh[32], _ln[32], ((V)(lap_68)), ((V)(hearts_70)), ((V)(mi_72)), ((V)(phase_77.Str)), (GetIdx(moves_71, mi_72) is var _t327 && !Truthy(_t327) ? _t327 : ((V)(Round((ToNum(GetC(GetIdx(moves_71, mi_72), "due", ref _ic326[45])) - ToNum(tNow_74)))))), (GetIdx(moves_71, mi_72) is var _t328 && !Truthy(_t328) ? _t328 : GetC(GetIdx(moves_71, mi_72), "act", ref _ic326[46])));
}, 0, "_state", true)).Put("celebrate", Fn((V _self329, int _argc330, V st_336, V _a333, V _a334, V _a335, V[] _rest331) => {
MC[] _mc337 = _mc;
if (_self329.IsNullish) _self329 = GlobalV;
InvokeC(me_63, "yaw", ref _mc337[34], ((V)(0D)));
InvokeC(me_63, "play", ref _mc337[35], ((V)((GeN(st_336, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self338, int _argc339, V dt_345, V t_346, V _a343, V _a344, V[] _rest340) => {
MC[] _mc357 = _mc;
IC[] _ic355 = _ic;
V z_347 = default;
double lift_348 = 0;
V E_349 = default;
Tup s_350 = default;
Tup g_351 = default;
V m_352 = default;
if (_self338.IsNullish) _self338 = GlobalV;
tNow_74 = t_346;
if (string.Equals(phase_77.Str, "run")) {
V m_353 = default;
double bi_354 = 0;
m_353 = GetIdx(moves_71, mi_72);
if (Truthy((m_353 is var _t356 && !Truthy(_t356) ? _t356 : (Gt(t_346, Add(GetC(m_353, "due", ref _ic355[47]), ((V)(230D)))) ? V.True : V.False)))) {
Call(judge_86, V.Undef, m_353, V.Null, ((V)(999D)));
}
bi_354 = System.Math.Floor(((ToNum(t_346) - ToNum(t0_73)) / beat_69));
if ((!SEqN(GetC(api_88, "_bi", ref _ic355[48]), bi_354) && (bi_354 >= (-2D)))) {
SetC(api_88, "_bi", ((V)(bi_354)), ref _ic355[49]);
if ((bi_354 < 0D)) {
InvokeC(SFX_22, "tick", ref _mc357[36]);
}
}
if ((Ge(((V)(mi_72)), GetLen(moves_71)) && !(Truthy(hopA_76)))) {
phase_77.Set("lap");
ph0_78 = t_346;
lap_68++;
InvokeC(ctx_42, "timer", ref _mc357[37], ((V)(ToStrS(((V)(lap_68))))), ((V)("hop")));
InvokeC(ctx_42, "add", ref _mc357[38], ((V)((50D + (lap_68 * 10D)))));
Invoke(ctx_42, "toast", ((V)(JsStrBuf.Begin().S("Lap ").N(lap_68).S("!").End())), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.36))), ((V)("#ffe36e")), (true ? V.True : V.False));
InvokeC(SFX_22, "score", ref _mc357[39]);
InvokeC(me_63, "yaw", ref _mc357[40], ((V)(0D)));
InvokeC(me_63, "play", ref _mc357[41], ((V)("happy")));
}
}
if (string.Equals(phase_77.Str, "lap")) {
double u_358 = 0;
u_358 = ((ToNum(t_346) - ToNum(ph0_78)) / 1000D);
if (((u_358 > 1.2) && (u_358 < 1.95))) {
SetC(cur_75, "z", Call(lerp_20, V.Undef, GetC(GetI(GetI(cells_55, 7), 0), "z", ref _ic355[50]), ((V)(0.2)), InvokeC(YG_16, "SM", ref _mc357[42], ((V)(((u_358 - 1.2) / 0.75))))), ref _ic355[51]);
InvokeC(me_63, "yaw", ref _mc357[43], ((V)(0D)));
InvokeC(me_63, "walk", ref _mc357[44], ((V)((ToNum(dt_345) * 1.8))), ((V)(1D)), ((V)(0D)));
}
if ((u_358 >= 1.95)) {
InvokeC(me_63, "yaw", ref _mc357[45], ((V)(180D)));
InvokeC(me_63, "play", ref _mc357[46], ((V)("idle")));
SetC(cur_75, "z", ((V)(0.2)), ref _ic355[52]);
SetC(cur_75, "row", ((V)((-1D))), ref _ic355[53]);
if ((lap_68 >= 6D)) {
phase_77.Set("over");
InvokeC(ctx_42, "finish", ref _mc357[47], Lit(ref _sh[33], _ln[33], ((V)(JsStrBuf.Begin().S("6 laps! ").N(perfect_82).S(" perfect").End())), ((V)("Champion!"))));
} else {
phase_77.Set("run");
Call(plan_84, V.Undef);
InvokeC(ctx_42, "toast", ref _mc357[48], ((V)("Faster!")), ((V)((ToNum(W_45) / 2D))), ((V)((ToNum(H_46) * 0.45))), ((V)("#ffffff")));
}
}
}
if (((string.Equals(phase_77.Str, "over") && ((ToNum(t_346) - ToNum(ph0_78)) > 300D)) && !(Truthy(GetC(api_88, "_fin", ref _ic355[54]))))) {
SetC(api_88, "_fin", ((V)(1D)), ref _ic355[55]);
if ((hearts_70 <= 0D)) {
InvokeC(me_63, "yaw", ref _mc357[49], ((V)(0D)));
InvokeC(me_63, "play", ref _mc357[50], ((V)("surprised")));
InvokeC(ctx_42, "finish", ref _mc357[51], Lit(ref _sh[34], _ln[34], ((V)(JsStrBuf.Begin().N(lap_68).S(" lap").S(((lap_68 == 1D) ? "" : "s")).S(" \u00b7 ").N(perfect_82).S(" perfect").End()))));
}
}
z_347 = GetC(cur_75, "z", ref _ic355[56]);
lift_348 = 0D;
E_349 = NewObj(0).V;
if (Truthy(hopA_76)) {
V u_359 = default;
double su_360 = 0;
double land_361 = 0;
double hh_362 = 0;
double sq_363 = 0;
u_359 = Call(cl_19, V.Undef, ((V)(((ToNum(t_346) - ToNum(GetC(hopA_76, "t0", ref _ic355[57]))) / ToNum(GetC(hopA_76, "dur", ref _ic355[58]))))), ((V)(0D)), ((V)(1D)));
su_360 = FdLibm.Sin((ToNum(u_359) * System.Math.PI));
land_361 = (GtN(u_359, 0.86) ? ((ToNum(u_359) - 0.86) / 0.14) : 0D);
z_347 = Call(lerp_20, V.Undef, GetC(hopA_76, "from", ref _ic355[59]), GetC(hopA_76, "to", ref _ic355[60]), InvokeC(YG_16, "SM", ref _mc357[52], u_359));
hh_362 = (SEqS(GetC(hopA_76, "act", ref _ic355[62]), "leap") ? 0.5 : (SEqS(GetC(hopA_76, "act", ref _ic355[61]), "split") ? 0.3 : 0.26));
lift_348 = (su_360 * hh_362);
sq_363 = (((-0.1) * su_360) + (0.14 * land_361));
E_349 = (SEqS(GetC(hopA_76, "act", ref _ic355[64]), "split") ? Lit(ref _sh[35], _ln[35], ((V)((40D + (70D * su_360)))), ((V)((40D + (70D * su_360)))), ((V)((0.75 * ToNum(Call(cl_19, V.Undef, ((V)(((ToNum(u_359) - 0.45) / 0.4))), ((V)(0D)), ((V)(1D))))))), ((V)((3D * su_360))), ((V)((3D * su_360))), ((V)(sq_363))) : (SEqS(GetC(hopA_76, "act", ref _ic355[63]), "leap") ? Lit(ref _sh[36], _ln[36], ((V)((40D + (110D * su_360)))), ((V)((40D + (110D * su_360)))), ((V)((9D * su_360))), ((V)((9D * su_360))), ((V)((10D * su_360))), ((V)((((-0.12) * su_360) + (0.16 * land_361))))) : Lit(ref _sh[37], _ln[37], ((V)((30D + (75D * su_360)))), ((V)((30D + (45D * su_360)))), ((V)((8D * su_360))), ((V)((1.5 * su_360))), ((V)((6D * su_360))), ((V)(sq_363)))));
if (Truthy(GetC(hopA_76, "bad", ref _ic355[65]))) {
Object_assign(E_349, Lit(ref _sh[38], _ln[38], ((V)(((FdLibm.Sin((ToNum(u_359) * 18D)) * 9D) * (1D - (ToNum(u_359) * 0.4))))), ((V)(((130D * su_360) + 20D))), ((V)(25D)), ((V)(1D)), ((V)(1D))));
}
if (GeN(u_359, 1D)) {
SetC(cur_75, "z", GetC(hopA_76, "to", ref _ic355[66]), ref _ic355[67]);
SetC(hopA_76, "landT", t_346, ref _ic355[68]);
lastHop_67 = hopA_76;
hopA_76 = V.Null;
}
} else {
if (string.Equals(phase_77.Str, "run")) {
V m_364 = default;
V pre_365 = default;
double bb_366 = 0;
double lt_367 = 0;
double ls_368 = 0;
m_364 = GetIdx(moves_71, mi_72);
pre_365 = (Truthy(m_364) ? Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_364, "due", ref _ic355[69])) - ToNum(t_346)) / beat_69)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
bb_366 = (((((ToNum(t_346) - ToNum(t0_73)) / beat_69) % 1D) + 1D) % 1D);
lt_367 = (Truthy(lastHop_67) ? (ToNum(t_346) - ToNum(GetC(lastHop_67, "landT", ref _ic355[70]))) : 999D);
ls_368 = ((lt_367 < 170D) ? (1D - (lt_367 / 170D)) : 0D);
E_349 = Lit(ref _sh[39], _ln[39], ((V)(((0.02 + ((0.08 * ToNum(pre_365)) * ToNum(pre_365))) + (0.12 * ls_368)))), ((V)(((2.5 * System.Math.Abs(FdLibm.Sin((bb_366 * System.Math.PI)))) * (1D - ToNum(pre_365))))), ((V)(((20D + (30D * ToNum(pre_365))) + (10D * FdLibm.Sin(((bb_366 * System.Math.PI) * 2D)))))), ((V)(((20D + (30D * ToNum(pre_365))) - (10D * FdLibm.Sin(((bb_366 * System.Math.PI) * 2D)))))), ((V)((4D * FdLibm.Sin(((bb_366 * System.Math.PI) * 2D))))));
if (Truthy(((lastHop_67 is var _t369 && !Truthy(_t369) ? _t369 : (SEqS(GetC(lastHop_67, "act", ref _ic355[71]), "split") ? V.True : V.False)) is var _t370 && !Truthy(_t370) ? _t370 : ((lt_367 < 260D) ? V.True : V.False)))) {
SetC(E_349, "sit", ((V)((0.75 * (1D - (lt_367 / 260D))))), ref _ic355[72]);
}
}
}
if ((string.Equals(phase_77.Str, "run") || string.Equals(phase_77.Str, "lap"))) {
InvokeC(me_63, "pose", ref _mc357[53], E_349);
}
if ((string.Equals(phase_77.Str, "lap") && ((ToNum(t_346) - ToNum(ph0_78)) < 1200D))) {
double j_371 = 0;
j_371 = ((ToNum(t_346) - ToNum(ph0_78)) / 1000D);
InvokeC(me_63, "pose", ref _mc357[54], Lit(ref _sh[40], _ln[40], ((V)((14D * System.Math.Abs(FdLibm.Sin(((j_371 * System.Math.PI) * 2.5)))))), ((V)(120D)), ((V)(120D)), ((V)(1D)), ((V)(1D))));
}
s_350 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(lift_348)), z_347);
g_351 = CallT(P_47, V.Undef, ((V)(0D)), ((V)(0D)), z_347);
InvokeC(me_63, "set", ref _mc357[55], s_350.Get(0), s_350.Get(1), ((V)((CS_60 * ToNum(s_350.Get(2))))));
InvokeC(meSh_64, "setAttribute", ref _mc357[56], ((V)("cx")), Call(r2_21, V.Undef, g_351.Get(0)));
InvokeC(meSh_64, "setAttribute", ref _mc357[57], ((V)("cy")), Call(r2_21, V.Undef, g_351.Get(1)));
InvokeC(meSh_64, "setAttribute", ref _mc357[58], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((0.34 * ToNum(g_351.Get(2))) * (1D - lift_348))))));
InvokeC(meSh_64, "setAttribute", ref _mc357[59], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((0.09 * ToNum(g_351.Get(2))) * (1D - lift_348))))));
SetC(ringG_57, "innerHTML", ((V)("")), ref _ic355[73]);
SetC(tipG_59, "innerHTML", ((V)("")), ref _ic355[74]);
m_352 = ((string.Equals(phase_77.Str, "run") ? V.True : V.False) is var _t372 && !Truthy(_t372) ? _t372 : GetIdx(moves_71, mi_72));
if (Truthy(m_352)) {
V u_373 = default;
V A_374 = default;
V rad_375 = default;
V cs_376 = default;
V hx_377 = default;
double hy_378 = 0;
V op_379 = default;
V tip_380 = default;
u_373 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(m_352, "due", ref _ic355[75])) - ToNum(t_346)) / beat_69)))), ((V)(0D)), ((V)(1.2)));
A_374 = GetK(ACT_26, GetC(m_352, "act", ref _ic355[76]));
rad_375 = Call(lerp_20, V.Undef, ((V)(0.62)), ((V)(0.27)), ((V)(Min(1D, ToNum(u_373)))));
cs_376 = GetK(cells_55, GetC(m_352, "row", ref _ic355[77]));
InvokeC(cs_376, "forEach", ref _mc357[60], Fn((V _arrowThis388, int _argc381, V c_387, V _a384, V _a385, V _a386, V[] _rest382) => {
IC[] _ic394 = _ic;
JsStrBuf d_389 = null;
d_389 = JsStrBuf.Local("");
{
double i_390 = 0;
i_390 = 0D;
while (true) {
if (!((i_390 <= 28D))) break;
double a_392 = 0;
Tup q_393 = default;
a_392 = (((i_390 / 28D) * System.Math.PI) * 2D);
q_393 = CallT(P_47, V.Undef, Add(GetC(c_387, "x", ref _ic394[78]), ((V)(((FdLibm.Cos(a_392) * ToNum(rad_375)) * (SEqN(GetLen(cs_376), 2D) ? 0.55 : 1D))))), ((V)(0D)), Add(GetC(c_387, "z", ref _ic394[79]), ((V)(((FdLibm.Sin(a_392) * ToNum(rad_375)) * 0.8)))));
d_389.S((NumTruthy(i_390) ? "L" : "M")).V(Call(r2_21, V.Undef, q_393.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_393.Get(1)));
i_390++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[41], _ln[41], ((V)(string.Concat(d_389.Str, "Z"))), GetC(A_374, "c", ref _ic394[80]), ((V)((0.15 + (0.25 * ToNum(u_373))))), GetC(A_374, "c", ref _ic394[81]), ((V)(2.4)), Call(cl_19, V.Undef, ((V)((ToNum(u_373) * 2D))), ((V)(0D)), ((V)(1D)))), ringG_57);
return default;
}, 1, "", true));
hx_377 = s_350.Get(0);
hy_378 = ((ToNum(s_350.Get(1)) - ((CS_60 * ToNum(s_350.Get(2))) * 0.95)) - 26D);
op_379 = Call(cl_19, V.Undef, ((V)((ToNum(u_373) * 2.5))), ((V)(0D)), ((V)(1D)));
tip_380 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[42], _ln[42], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, hx_377)).S(" ").V(Call(r2_21, V.Undef, ((V)(hy_378)))).S(")").End())), Call(r2_21, V.Undef, op_379)), tipG_59);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[43], _ln[43], Call(r2_21, V.Undef, Call(lerp_20, V.Undef, ((V)(44D)), ((V)(19D)), ((V)(Min(1D, ToNum(u_373)))))), ((V)("none")), GetC(A_374, "c", ref _ic355[82]), Call(r2_21, V.Undef, Call(lerp_20, V.Undef, ((V)(2D)), ((V)(4D)), ((V)(Min(1D, ToNum(u_373)))))), ((V)(0.9))), tip_380);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[44], _ln[44], ((V)("M-6 16L0 24L6 16Z")), ((V)("#ffffff"))), tip_380);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[45], _ln[45], ((V)(18D)), ((V)("#ffffff")), GetC(A_374, "c", ref _ic355[83]), ((V)(3D))), tip_380);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[46], _ln[46], ((V)(5D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(11.5)), GetC(A_374, "c", ref _ic355[85])), tip_380), "textContent", GetC(A_374, "t", ref _ic355[84]), ref _ic355[86]);
InvokeC(Object_keys(btn_66), "forEach", ref _mc357[61], Fn((V _arrowThis402, int _argc395, V k_401, V _a398, V _a399, V _a400, V[] _rest396) => {
IC[] _ic403 = _ic;
SetC(GetC(GetK(btn_66, k_401), "style", ref _ic403[89]), "background", ((V)(((SEq(k_401, GetC(m_352, "act", ref _ic403[88])) && GtN(u_373, 0.5)) ? JsStrBuf.Begin().V(GetC(A_374, "c", ref _ic403[87])).S("22").End() : "#ffffff"))), ref _ic403[90]);
return default;
}, 1, "", true));
}
return default;
}, 2, "update", false)).V;
Call(plan_84, V.Undef);
return api_88;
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
