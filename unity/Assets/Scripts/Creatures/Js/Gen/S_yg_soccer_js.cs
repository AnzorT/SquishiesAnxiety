// yg-soccer.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_soccer_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(389);
_mc = NewMC(108);
_sh = new Shape[79];
_ln = new string[][] {
new string[] { "d", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width" },
new string[] { "sq", "lift", "lean", "tilt", "footL", "footR", "stL", "stR", "armL", "armR" },
new string[] { "sq", "lift", "lean", "tilt", "footL", "footR", "stL", "stR", "armL", "armR" },
new string[] { "x", "y", "z", "vx", "vy", "vz", "st", "spin" },
new string[] { "x", "y", "z", "vx", "vz", "vy", "st" },
new string[] { "pos", "ev", "k", "a", "res", "cross", "tEnd", "tK", "kAt" },
new string[] { "k", "a" },
new string[] { "cx", "cy", "r", "fill", "opacity" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "d", "stroke", "stroke-width", "stroke-dasharray", "stroke-linecap", "opacity" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "kind", "s", "x", "h", "t" },
new string[] { "kind", "s", "x", "h", "t" },
new string[] { "kind", "s", "x", "h", "t" },
new string[] { "kind", "s", "x", "h", "t" },
new string[] { "v", "life", "layer" },
new string[] { "v", "life", "layer", "col" },
new string[] { "v", "layer" },
new string[] { "hz", "bits" },
new string[] { "d", "fill", "stroke", "stroke-width", "opacity", "stroke-linejoin" },
new string[] { "d", "fill", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "viewBox", "class", "preserveAspectRatio", "style" },
new string[] { "viewBox", "class", "preserveAspectRatio", "style" },
new string[] { "x", "y", "a", "t" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "yaw" },
new string[] { "yaw" },
new string[] { "fill", "opacity" },
new string[] { "id" },
new string[] { "r" },
new string[] { "id", "cx", "cy", "r" },
new string[] { "offset", "stop-color" },
new string[] { "id", "cx", "cy", "r" },
new string[] { "offset", "stop-color", "stop-opacity" },
new string[] { "r", "fill" },
new string[] { "clip-path" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "r", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity", "transform" },
new string[] { "r", "fill", "stroke", "stroke-width" },
new string[] { "at", "x0", "x1", "to", "i", "ms", "on" },
new string[] { "x0", "y0", "x", "y", "p", "S" },
new string[] { "x", "y" },
new string[] { "k", "a" },
new string[] { "x0", "y0", "x", "y", "force", "S" },
new string[] { "res", "cross", "kAt", "tK" },
new string[] { "kind", "s", "x", "h", "t" },
new string[] { "phase", "shot", "res", "ball", "dive" },
new string[] { "x", "y" },
new string[] { "sq", "lean", "armL", "armR", "footR" },
new string[] { "lean", "sq", "lift", "footL", "footR", "armL", "armR", "tilt" },
new string[] { "lean", "sq", "lift", "footR", "armL", "armR", "tilt" },
new string[] { "lean", "sq", "lift", "footR", "armL", "armR", "tilt" },
new string[] { "lean", "sq", "lift", "footR", "armL", "armR", "tilt" },
new string[] { "lean", "sq", "lift", "footR", "armL", "armR", "tilt" },
new string[] { "lean", "sq", "armL", "armR" },
new string[] { "lift", "armL", "armR" },
new string[] { "lift", "sq", "tilt", "armL", "armR", "footL", "footR", "smile", "hap", "open" },
new string[] { "sq", "stL", "stR", "armL", "armR", "footL", "footR" },
new string[] { "sq", "stL", "stR", "armL", "armR" },
new string[] { "armL", "armR", "footL", "footR", "sq", "lift" },
new string[] { "armL", "armR", "footL", "footR", "sq" },
new string[] { "open", "cross" },
new string[] { "smile", "hap" },
new string[] { "teary", "open" },
new string[] { "v", "life", "layer" },
new string[] { "v", "life", "layer", "col" },
new string[] { "x", "y", "a", "t" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-linejoin", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "sub" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc877 = _mc;
IC[] _ic24 = _ic;
V YG_16 = default;
V S_17 = default;
V cl_18 = default;
V lerp_19 = default;
V r2_20 = default;
V track_21 = default;
V SFX_22 = default;
V ICON_23 = default;
YG_16 = GetC(GV("window", ref _ic24[0]), "YardGames", ref _ic24[1]);
if (((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic24[2])))) || !(Truthy(GetC(YG_16, "cam", ref _ic24[3]))))) {
return Call(GV("setTimeout", ref _ic24[4]), V.Undef, go_8, ((V)(30D)));
}
{ V _t25 = YG_16;
if (_t25.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t25));
{ V _t26 = Get(_t25, "S");
S_17 = _t26; }
{ V _t27 = Get(_t25, "cl");
cl_18 = _t27; }
{ V _t28 = Get(_t25, "lerp");
lerp_19 = _t28; }
{ V _t29 = Get(_t25, "r2");
r2_20 = _t29; }
{ V _t30 = Get(_t25, "track");
track_21 = _t30; }
{ V _t31 = Get(_t25, "SFX");
SFX_22 = _t31; } }
ICON_23 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#cfeaff\"/><rect y=\"46\" width=\"120\" height=\"38\" fill=\"#9fdc6e\"/>", "<path d=\"M22 58V22H98V58\" fill=\"none\" stroke=\"#fff\" stroke-width=\"4\" stroke-linejoin=\"round\"/><path d=\"M26 24L34 34V56M94 24L86 34V56M34 34H86\" fill=\"none\" stroke=\"#e8eef5\" stroke-width=\"2\"/>", "<path d=\"M26 26H94M26 32H94M26 38H94M26 44H94M26 50H94M34 24V56M44 24V56M54 24V56M64 24V56M74 24V56M84 24V56\" stroke=\"#ffffff\" stroke-width=\"0.8\" opacity=\"0.6\"/>", "<path d=\"M12 70H108\" stroke=\"#fff\" stroke-width=\"2\"/><circle cx=\"60\" cy=\"68\" r=\"9\" fill=\"#fff\" stroke=\"#3a3a44\" stroke-width=\"1.2\"/><path d=\"M60 63L64 66L62.5 71H57.5L56 66Z\" fill=\"#3a3a44\"/></svg>")));
InvokeC(YG_16, "add", ref _mc877[107], NewObj(12).Put("id", ((V)("soccer"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Penalty Kick"))).Put("item", ((V)("Soccer Goal"))).Put("color", ((V)("#5cc2ff"))).Put("icon", ICON_23).Put("stars", Arr(((V)(250D)), ((V)(450D)), ((V)(700D)))).Put("coinK", ((V)(0.06))).Put("hint", ((V)("Pull back to aim \u00b7 the dots show the shot \u00b7 let go to kick"))).Put("how", Arr(((V)("Pull back from anywhere, like a slingshot. Farther = higher (too far flies over the bar); to the side = aim the other way.")), ((V)("The dotted path shows where the ball will go. Let go and your creature runs up and kicks, but the keeper can still save it!")), ((V)("You have 3 hearts: a save or a miss costs one. A goal is 2 coins, in a corner or up high 4.")))).Put("make", Fn((V _self32, int _argc33, V ctx_39, V _a36, V _a37, V _a38, V[] _rest34) => {
MC[] _mc490 = _mc;
IC[] _ic478 = _ic;
V bg_40 = default;
V fg_41 = default;
V W_42 = default;
V H_43 = default;
V CAM_44 = default;
V P_45 = default;
double G_46 = 0;
double GZ_47 = 0;
double GW_48 = 0;
double GH_49 = 0;
double BR_50 = 0;
Tup B0_51 = default;
double KZ_52 = 0;
V SM_53 = default;
V toW_54 = default;
V line_55 = default;
Tup spot_56 = default;
V netG_57 = default;
V shG_58 = default;
V postG_59 = default;
V ballSlotBack_60 = default;
V ballL_61 = default;
V trailG_62 = default;
V ballSlot_63 = default;
V fxG_64 = default;
V aimL_65 = default;
V pathG_66 = default;
V bandG_67 = default;
double NX_68 = 0;
double NY_69 = 0;
double ND_70 = 0;
V bulge_71 = default;
V drawNet_72 = default;
V kp_73 = default;
V kpName_74 = default;
V keeper_75 = default;
V kick_76 = default;
Tup RUN0_77 = default;
Tup KICKAT_78 = default;
double KS_79 = 0;
V kShadow_80 = default;
V pShadow_81 = default;
V bShadow_82 = default;
V bDefs_83 = default;
V bClip_84 = default;
V bGr_85 = default;
V bSh_86 = default;
V pent_87 = default;
V bG_88 = default;
V bRot_89 = default;
double PULL_90 = 0;
double DT_91 = 0;
double LIFE_92 = 0;
double RUN_93 = 0;
V res_94 = default;
double shot_95 = 0;
JsStrBuf phase_96 = null;
V ph0_97 = default;
V tNow_98 = default;
V ball_99 = default;
V aim_100 = default;
V runFrom_101 = default;
V skill_102 = default;
V outcome_103 = default;
V wind_104 = default;
V shotS_105 = default;
V quietAt_106 = default;
V trail_107 = default;
V kickT_108 = default;
V dropAt_109 = default;
V kx_110 = default;
double kH_111 = 0;
V th_112 = default;
V kx0_113 = default;
V dv_114 = default;
double kickReact_115 = 0;
V dotsEl_116 = default;
V drawDots_117 = default;
V GKM_118 = default;
double STEP_119 = 0;
double STEPMS_120 = 0;
double OPEN_121 = 0;
V gk_122 = default;
V gkStep_123 = default;
V gkPose_124 = default;
V place_125 = default;
V resetShot_126 = default;
V stepB_127 = default;
V sim_128 = default;
V posAt_129 = default;
V pullOf_130 = default;
V drawPath_131 = default;
double BALLK_132 = 0;
double D2R_133 = 0;
double PIV_134 = 0;
double REACH_135 = 0;
V pivOf_136 = default;
V pawOf_137 = default;
V segD_138 = default;
V clear_139 = default;
V reachFor_140 = default;
V plan_141 = default;
V rigPaw_142 = default;
V release_143 = default;
V launch_144 = default;
V settle_145 = default;
V kickKey_146 = default;
V api_147 = default;
if (_self32.IsNullish) _self32 = GlobalV;
drawNet_72 = Fn((V _self148, int _argc149, V t_155, V _a152, V _a153, V _a154, V[] _rest150) => {
MC[] _mc203 = _mc;
IC[] _ic160 = _ic;
double k_156 = 0;
V pt_157 = default;
JsStrBuf d_158 = null;
V fb_159 = default;
if (_self148.IsNullish) _self148 = GlobalV;
SetC(netG_57, "innerHTML", ((V)("")), ref _ic160[5]);
k_156 = ((ToNum(GetC(bulge_71, "a", ref _ic160[6])) * FdLibm.Exp(((-(ToNum(t_155) - ToNum(GetC(bulge_71, "t", ref _ic160[7])))) / 420D))) * (1D + (0.2 * FdLibm.Sin(((ToNum(t_155) - ToNum(GetC(bulge_71, "t", ref _ic160[8]))) / 60D)))));
pt_157 = Fn((V _arrowThis169, int _argc161, V x_167, V y_168, V _a165, V _a166, V[] _rest162) => {
IC[] _ic173 = _ic;
double back_170 = 0;
double d_171 = 0;
double push_172 = 0;
back_170 = (ND_70 * (1D - ((ToNum(y_168) / GH_49) * 0.55)));
d_171 = Hypot((ToNum(x_167) - ToNum(GetC(bulge_71, "x", ref _ic173[9]))), (ToNum(y_168) - ToNum(GetC(bulge_71, "y", ref _ic173[10]))));
push_172 = ((k_156 * FdLibm.Exp((((-d_171) * d_171) / 0.3))) * 0.6);
return Call(P_45, V.Undef, x_167, y_168, ((V)(((GZ_47 + back_170) + push_172))));
return default;
}, 2, "", true);
d_158 = JsStrBuf.Local("");
{
double i_174 = 0;
i_174 = 0D;
while (true) {
if (!((i_174 <= NX_68))) break;
double x_176 = 0;
x_176 = ((-GW_48) + (((2D * GW_48) * i_174) / NX_68));
{
double j_177 = 0;
j_177 = 0D;
while (true) {
if (!((j_177 <= NY_69))) break;
double y_179 = 0;
Tup s_180 = default;
y_179 = ((GH_49 * j_177) / NY_69);
s_180 = CallT(pt_157, V.Undef, ((V)(x_176)), ((V)(y_179)));
d_158.S((NumTruthy(j_177) ? "L" : "M")).V(Call(r2_20, V.Undef, s_180.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_180.Get(1)));
j_177++;
}
}
i_174++;
}
}
{
double j_181 = 0;
j_181 = 0D;
while (true) {
if (!((j_181 <= NY_69))) break;
double y_183 = 0;
y_183 = ((GH_49 * j_181) / NY_69);
{
double i_184 = 0;
i_184 = 0D;
while (true) {
if (!((i_184 <= NX_68))) break;
double x_186 = 0;
Tup s_187 = default;
x_186 = ((-GW_48) + (((2D * GW_48) * i_184) / NX_68));
s_187 = CallT(pt_157, V.Undef, ((V)(x_186)), ((V)(y_183)));
d_158.S((NumTruthy(i_184) ? "L" : "M")).V(Call(r2_20, V.Undef, s_187.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_187.Get(1)));
i_184++;
}
}
j_181++;
}
}
{
double j_188 = 0;
j_188 = 0D;
while (true) {
if (!((j_188 <= NY_69))) break;
double y_190 = 0;
Tup a_191 = default;
Tup b_192 = default;
Tup c_193 = default;
Tup e_194 = default;
y_190 = ((GH_49 * j_188) / NY_69);
a_191 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(y_190)), ((V)(GZ_47)));
b_192 = CallT(pt_157, V.Undef, ((V)((-GW_48))), ((V)(y_190)));
c_193 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(y_190)), ((V)(GZ_47)));
e_194 = CallT(pt_157, V.Undef, ((V)(GW_48)), ((V)(y_190)));
d_158.S("M").V(Call(r2_20, V.Undef, a_191.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_191.Get(1))).S("L").V(Call(r2_20, V.Undef, b_192.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_192.Get(1))).S("M").V(Call(r2_20, V.Undef, c_193.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_193.Get(1))).S("L").V(Call(r2_20, V.Undef, e_194.Get(0))).S(" ").V(Call(r2_20, V.Undef, e_194.Get(1)));
j_188++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[0], _ln[0], ((V)(d_158.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.75))), netG_57);
fb_159 = Arr(Call(P_45, V.Undef, ((V)((-GW_48))), ((V)(0D)), ((V)((GZ_47 + ND_70)))), Call(P_45, V.Undef, ((V)((-GW_48))), ((V)((GH_49 * 0.95))), ((V)((GZ_47 + (ND_70 * 0.48))))), Call(P_45, V.Undef, ((V)(GW_48)), ((V)((GH_49 * 0.95))), ((V)((GZ_47 + (ND_70 * 0.48))))), Call(P_45, V.Undef, ((V)(GW_48)), ((V)(0D)), ((V)((GZ_47 + ND_70)))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(fb_159, "map", ref _mc203[0], Fn((V _arrowThis202, int _argc195, V s_201, V _a198, V _a199, V _a200, V[] _rest196) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(s_201, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(s_201, 1))).End()));
}, 1, "", true)), "join", ref _mc203[1], ((V)("L")))).End())), ((V)("none")), ((V)("#dfe6ee")), ((V)(2.6))), netG_57);
return default;
}, 1, "drawNet", false);
drawDots_117 = Fn((V _self204, int _argc205, V _a207, V _a208, V _a209, V _a210, V[] _rest206) => {
MC[] _mc215 = _mc;
IC[] _ic211 = _ic;
if (_self204.IsNullish) _self204 = GlobalV;
SetC(dotsEl_116, "innerHTML", ((V)("")), ref _ic211[11]);
{
double i_212 = 0;
i_212 = 0D;
while (true) {
if (!((i_212 < 5D))) break;
V s_214 = default;
s_214 = InvokeC(GV("document", ref _ic211[12]), "createElement", ref _mc215[2], ((V)("span")));
SetC(s_214, "textContent", ((V)((GetIdx(res_94, i_212).IsNullish ? "\u25cb" : (Truthy(GetIdx(res_94, i_212)) ? "\u25cf" : "\u2715")))), ref _ic211[13]);
SetC(GetC(s_214, "style", ref _ic211[14]), "color", ((V)((GetIdx(res_94, i_212).IsNullish ? "#b9a8d6" : (Truthy(GetIdx(res_94, i_212)) ? "#2fb24a" : "#e8483c")))), ref _ic211[15]);
InvokeC(dotsEl_116, "appendChild", ref _mc215[3], s_214);
i_212++;
}
}
return default;
}, 0, "drawDots", false);
gkStep_123 = Fn((V _self216, int _argc217, V t_223, V s_224, V ms_225, V _a222, V[] _rest218) => {
IC[] _ic227 = _ic;
double d_226 = 0;
if (_self216.IsNullish) _self216 = GlobalV;
d_226 = (ToNum(GetC(gk_122, "to", ref _ic227[16])) - ToNum(kx_110));
if ((System.Math.Abs(d_226) < 0.01)) {
return (false ? V.True : V.False);
}
SetC(gk_122, "on", ((V)(1D)), ref _ic227[17]);
SetC(gk_122, "at", t_223, ref _ic227[18]);
SetC(gk_122, "x0", kx_110, ref _ic227[19]);
SetC(gk_122, "x1", Add(kx_110, ((V)(((System.Math.Abs(d_226) < (ToNum(s_224) * 1.2)) ? d_226 : (Sign(d_226) * ToNum(s_224)))))), ref _ic227[20]);
SetC(gk_122, "ms", ms_225, ref _ic227[21]);
return (true ? V.True : V.False);
return default;
}, 3, "gkStep", false);
gkPose_124 = Fn((V _self228, int _argc229, V t_235, V _a232, V _a233, V _a234, V[] _rest230) => {
IC[] _ic239 = _ic;
double n_236 = 0;
double o_237 = 0;
double up_238 = 0;
if (_self228.IsNullish) _self228 = GlobalV;
n_236 = (ToNum(t_235) - ToNum(GetC(gk_122, "at", ref _ic239[22])));
if (Truthy(GetC(gk_122, "on", ref _ic239[23]))) {
V u_240 = default;
double d_241 = 0;
double a_242 = 0;
double b_243 = 0;
V far_244 = default;
double m_245 = 0;
double w_246 = 0;
V ld_247 = default;
V cs_248 = default;
u_240 = Call(cl_18, V.Undef, ((V)((n_236 / ToNum(GetC(gk_122, "ms", ref _ic239[24]))))), ((V)(0D)), ((V)(1D)));
d_241 = (Lt(GetC(gk_122, "x1", ref _ic239[25]), GetC(gk_122, "x0", ref _ic239[26])) ? (-1D) : 1D);
a_242 = Max(0D, FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)((ToNum(u_240) / 0.58))), ((V)(0D)), ((V)(1D)))) * System.Math.PI)));
b_243 = Max(0D, FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(u_240) - 0.42) / 0.58))), ((V)(0D)), ((V)(1D)))) * System.Math.PI)));
far_244 = Call(cl_18, V.Undef, ((V)((System.Math.Abs((ToNum(GetC(gk_122, "x1", ref _ic239[27])) - ToNum(GetC(gk_122, "x0", ref _ic239[28])))) / STEP_119))), ((V)(0D)), ((V)(1.6)));
m_245 = FdLibm.Sin((ToNum(u_240) * System.Math.PI));
w_246 = (((ToNum(GetC(gk_122, "x1", ref _ic239[29])) - ToNum(GetC(gk_122, "x0", ref _ic239[30]))) / 1.15) * 100D);
ld_247 = Call(cl_18, V.Undef, ((V)((w_246 * (ToNum(Call(SM_53, V.Undef, Call(cl_18, V.Undef, ((V)((ToNum(u_240) / 0.58))), ((V)(0D)), ((V)(1D))))) - ToNum(u_240))))), ((V)((-9D))), ((V)(9D)));
cs_248 = Call(cl_18, V.Undef, ((V)((w_246 * (ToNum(Call(SM_53, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(u_240) - 0.42) / 0.58))), ((V)(0D)), ((V)(1D))))) - ToNum(u_240))))), ((V)((-9D))), ((V)(9D)));
kx_110 = Call(lerp_19, V.Undef, GetC(gk_122, "x0", ref _ic239[31]), GetC(gk_122, "x1", ref _ic239[32]), u_240);
if (GeN(u_240, 1D)) {
SetC(gk_122, "on", ((V)(0D)), ref _ic239[33]);
}
return Lit(ref _sh[2], _ln[2], ((V)((0.05 + (0.05 * m_245)))), ((V)(((1.2 * m_245) * ToNum(far_244)))), ((V)((((d_241 * 2.4) * m_245) * ToNum(far_244)))), ((V)((((d_241 * 2.2) * (b_243 - a_242)) * ToNum(far_244)))), ((V)(((5D * ToNum(far_244)) * ((d_241 < 0D) ? a_242 : b_243)))), ((V)(((5D * ToNum(far_244)) * ((d_241 < 0D) ? b_243 : a_242)))), Add(((V)((-OPEN_121))), ((d_241 < 0D) ? ld_247 : cs_248)), Add(((V)(OPEN_121)), ((d_241 < 0D) ? cs_248 : ld_247)), ((V)((64D + (((d_241 < 0D) ? 10D : (-6D)) * m_245)))), ((V)((64D + (((d_241 < 0D) ? (-6D) : 10D) * m_245)))));
}
o_237 = FdLibm.Sin(((n_236 / 250D) * System.Math.PI));
up_238 = Max(0D, o_237);
return Lit(ref _sh[3], _ln[3], ((V)((0.1 - (0.07 * up_238)))), ((V)((2D * up_238))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-OPEN_121))), ((V)(OPEN_121)), ((V)((62D + (5D * up_238)))), ((V)((62D + (5D * up_238)))));
return default;
}, 1, "gkPose", false);
place_125 = Fn((V _self249, int _argc250, V _a252, V _a253, V _a254, V _a255, V[] _rest251) => {
MC[] _mc258 = _mc;
IC[] _ic259 = _ic;
Tup k_256 = default;
Tup kk_257 = default;
if (_self249.IsNullish) _self249 = GlobalV;
k_256 = CallT(P_45, V.Undef, kx_110, ((V)(0D)), ((V)(KZ_52)));
InvokeC(keeper_75, "set", ref _mc258[4], k_256.Get(0), ((V)((ToNum(k_256.Get(1)) - (kH_111 * ToNum(k_256.Get(2)))))), ((V)((1.15 * ToNum(k_256.Get(2))))));
InvokeC(keeper_75, "rot", ref _mc258[5], th_112, ((V)(50D)), ((V)(55D)));
InvokeC(keeper_75, "depth", ref _mc258[6], ((V)(1D)));
InvokeC(kShadow_80, "setAttribute", ref _mc258[7], ((V)("cx")), Call(r2_20, V.Undef, k_256.Get(0)));
InvokeC(kShadow_80, "setAttribute", ref _mc258[8], ((V)("cy")), Call(r2_20, V.Undef, k_256.Get(1)));
InvokeC(kShadow_80, "setAttribute", ref _mc258[9], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((0.36 * ToNum(k_256.Get(2))) * (1D - (0.35 * Min(1D, kH_111))))))));
kk_257 = CallT(P_45, V.Undef, GetC(kick_76, "wx", ref _ic259[34]), ((V)(0D)), GetC(kick_76, "wz", ref _ic259[35]));
InvokeC(kick_76, "set", ref _mc258[10], kk_257.Get(0), kk_257.Get(1), ((V)((KS_79 * ToNum(kk_257.Get(2))))));
InvokeC(kick_76, "depth", ref _mc258[11], ((V)(3D)));
InvokeC(pShadow_81, "setAttribute", ref _mc258[12], ((V)("cx")), Call(r2_20, V.Undef, kk_257.Get(0)));
InvokeC(pShadow_81, "setAttribute", ref _mc258[13], ((V)("cy")), Call(r2_20, V.Undef, kk_257.Get(1)));
InvokeC(pShadow_81, "setAttribute", ref _mc258[14], ((V)("rx")), Call(r2_20, V.Undef, ((V)((0.24 * ToNum(kk_257.Get(2)))))));
return default;
}, 0, "place", false);
resetShot_126 = Fn((V _self260, int _argc261, V _a263, V _a264, V _a265, V _a266, V[] _rest262) => {
MC[] _mc268 = _mc;
IC[] _ic267 = _ic;
if (_self260.IsNullish) _self260 = GlobalV;
ball_99 = Lit(ref _sh[4], _ln[4], B0_51.Get(0), B0_51.Get(1), B0_51.Get(2), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)("rest")), ((V)(0D)));
SetC(kick_76, "wx", RUN0_77.Get(0), ref _ic267[36]);
SetC(kick_76, "wz", RUN0_77.Get(1), ref _ic267[37]);
kx_110 = ((V)(0D));
kH_111 = 0D;
th_112 = ((V)(0D));
dv_114 = V.Null;
SetC(gk_122, "on", ((V)(0D)), ref _ic267[38]);
SetC(gk_122, "i", ((V)(((shot_95 % 2D) * 3D))), ref _ic267[39]);
SetC(gk_122, "to", ((V)(0D)), ref _ic267[40]);
SetC(gk_122, "at", tNow_98, ref _ic267[41]);
InvokeC(keeper_75, "play", ref _mc268[15], ((V)("idle")));
InvokeC(kick_76, "play", ref _mc268[16], ((V)("idle")));
kickReact_115 = 0D;
phase_96.Set("aim");
outcome_103 = V.Null;
shotS_105 = V.Null;
wind_104 = ((V)(0D));
trail_107 = Arr();
SetC(trailG_62, "innerHTML", ((V)("")), ref _ic267[42]);
skill_102 = ((V)(Min(0.85, (0.3 + (shot_95 * 0.12)))));
InvokeC(ctx_39, "timer", ref _mc268[18], ((V)(ToStrS(GetLen(InvokeC(res_94, "filter", ref _mc268[17], GV("Boolean", ref _ic267[43])))))), ((V)("goal")));
Call(drawDots_117, V.Undef);
return default;
}, 0, "resetShot", false);
stepB_127 = Fn((V _self269, int _argc270, V b_276, V h_277, V t_278, V @out_279, V[] _rest271) => {
MC[] _mc283 = _mc;
IC[] _ic281 = _ic;
V pz_280 = default;
if (_self269.IsNullish) _self269 = GlobalV;
pz_280 = GetC(b_276, "z", ref _ic281[44]);
OpSetC(b_276, "vy", 1, ((V)((G_46 * ToNum(h_277)))), ref _ic281[45]);
OpSetC(b_276, "x", 0, ((V)((ToNum(GetC(b_276, "vx", ref _ic281[46])) * ToNum(h_277)))), ref _ic281[47]);
OpSetC(b_276, "y", 0, ((V)((ToNum(GetC(b_276, "vy", ref _ic281[48])) * ToNum(h_277)))), ref _ic281[49]);
OpSetC(b_276, "z", 0, ((V)((ToNum(GetC(b_276, "vz", ref _ic281[50])) * ToNum(h_277)))), ref _ic281[51]);
if (LtN(GetC(b_276, "y", ref _ic281[52]), BR_50)) {
if (Truthy((@out_279 is var _t282 && !Truthy(_t282) ? _t282 : ((System.Math.Abs(ToNum(GetC(b_276, "vy", ref _ic281[53]))) > 1.2) ? V.True : V.False)))) {
PushC(GetC(@out_279, "ev", ref _ic281[54]), ref _mc283[19], Arr(t_278, ((V)("bounce"))));
}
SetC(b_276, "y", ((V)(BR_50)), ref _ic281[55]);
SetC(b_276, "vy", ((V)((System.Math.Abs(ToNum(GetC(b_276, "vy", ref _ic281[56]))) * 0.45))), ref _ic281[57]);
OpSetC(b_276, "vx", 2, ((V)(0.8)), ref _ic281[58]);
OpSetC(b_276, "vz", 2, ((V)(0.8)), ref _ic281[59]);
}
if (Truthy((((@out_279 is var _t284 && !Truthy(_t284) ? _t284 : (!(Truthy(GetC(@out_279, "tK", ref _ic281[60]))) ? V.True : V.False)) is var _t285 && !Truthy(_t285) ? _t285 : (LtN(pz_280, KZ_52) ? V.True : V.False)) is var _t286 && !Truthy(_t286) ? _t286 : (GeN(GetC(b_276, "z", ref _ic281[61]), KZ_52) ? V.True : V.False)))) {
SetC(@out_279, "tK", t_278, ref _ic281[62]);
SetC(@out_279, "kAt", Arr(GetC(b_276, "x", ref _ic281[63]), GetC(b_276, "y", ref _ic281[64])), ref _ic281[65]);
}
if (((SEqS(GetC(b_276, "st", ref _ic281[66]), "fly") && LtN(pz_280, GZ_47)) && GeN(GetC(b_276, "z", ref _ic281[67]), GZ_47))) {
double ax_287 = 0;
ax_287 = System.Math.Abs(ToNum(GetC(b_276, "x", ref _ic281[68])));
if (Truthy(@out_279)) {
SetC(@out_279, "cross", Arr(GetC(b_276, "x", ref _ic281[69]), GetC(b_276, "y", ref _ic281[70])), ref _ic281[71]);
}
if ((((System.Math.Abs((ax_287 - GW_48)) < (BR_50 + 0.05)) && LtN(GetC(b_276, "y", ref _ic281[72]), (GH_49 + 0.06))) || ((System.Math.Abs((ToNum(GetC(b_276, "y", ref _ic281[73])) - GH_49)) < (BR_50 + 0.05)) && (ax_287 < (GW_48 + 0.06))))) {
SetC(b_276, "vz", ((V)(((-System.Math.Abs(ToNum(GetC(b_276, "vz", ref _ic281[74])))) * 0.5))), ref _ic281[75]);
OpSetC(b_276, "vx", 0, ((V)(((((ax_287 < GW_48) ? (-1D) : 1D) * Sign(ToNum(GetC(b_276, "x", ref _ic281[76])))) * 1.4))), ref _ic281[77]);
SetC(b_276, "st", ((V)("out")), ref _ic281[78]);
if (Truthy(@out_279)) {
PushC(GetC(@out_279, "ev", ref _ic281[80]), ref _mc283[20], Arr(t_278, ((V)(((System.Math.Abs((ToNum(GetC(b_276, "y", ref _ic281[79])) - GH_49)) < 0.2) ? "bar" : "post")))));
SetC(@out_279, "res", ((V)("wood")), ref _ic281[81]);
SetC(@out_279, "tEnd", Add(t_278, ((V)(0.3))), ref _ic281[82]);
}
} else {
if (((ax_287 < GW_48) && LtN(GetC(b_276, "y", ref _ic281[83]), GH_49))) {
SetC(b_276, "st", ((V)("net")), ref _ic281[84]);
if (Truthy(@out_279)) {
PushC(GetC(@out_279, "ev", ref _ic281[85]), ref _mc283[21], Arr(t_278, ((V)("goal"))));
SetC(@out_279, "res", ((V)("goal")), ref _ic281[86]);
SetC(@out_279, "tEnd", Add(t_278, ((V)(0.12))), ref _ic281[87]);
}
} else {
SetC(b_276, "st", ((V)("out")), ref _ic281[88]);
if (Truthy(@out_279)) {
PushC(GetC(@out_279, "ev", ref _ic281[90]), ref _mc283[22], Arr(t_278, ((V)((GeN(GetC(b_276, "y", ref _ic281[89]), GH_49) ? "over" : "wide")))));
SetC(@out_279, "res", ((V)((GeN(GetC(b_276, "y", ref _ic281[91]), GH_49) ? "over" : "wide"))), ref _ic281[92]);
SetC(@out_279, "tEnd", Add(t_278, ((V)(0.22))), ref _ic281[93]);
}
}
}
}
if (SEqS(GetC(b_276, "st", ref _ic281[94]), "net")) {
if (GtN(GetC(b_276, "z", ref _ic281[95]), (GZ_47 + 0.7))) {
SetC(b_276, "z", ((V)((GZ_47 + 0.7))), ref _ic281[96]);
SetC(b_276, "vz", ((V)((-0.3))), ref _ic281[97]);
OpSetC(b_276, "vx", 2, ((V)(0.3)), ref _ic281[98]);
}
if ((System.Math.Abs(ToNum(GetC(b_276, "x", ref _ic281[99]))) > (GW_48 - 0.12))) {
SetC(b_276, "x", ((V)((Sign(ToNum(GetC(b_276, "x", ref _ic281[100]))) * (GW_48 - 0.12)))), ref _ic281[101]);
OpSetC(b_276, "vx", 2, ((V)((-0.3))), ref _ic281[102]);
}
if (GtN(GetC(b_276, "y", ref _ic281[103]), (GH_49 - 0.12))) {
SetC(b_276, "y", ((V)((GH_49 - 0.12))), ref _ic281[104]);
SetC(b_276, "vy", ((V)(((-System.Math.Abs(ToNum(GetC(b_276, "vy", ref _ic281[105])))) * 0.3))), ref _ic281[106]);
}
}
return default;
}, 4, "stepB", false);
sim_128 = Fn((V _self288, int _argc289, V k_295, V a_296, V _a293, V _a294, V[] _rest290) => {
MC[] _mc307 = _mc;
IC[] _ic306 = _ic;
double X_297 = 0;
double Y_298 = 0;
double T_299 = 0;
double dz_300 = 0;
V b_301 = default;
V @out_302 = default;
double n_303 = 0;
if (_self288.IsNullish) _self288 = GlobalV;
X_297 = (ToNum(a_296) * 2.4);
Y_298 = (0.15 + (ToNum(k_295) * 2.35));
T_299 = (0.5 - (0.08 * ToNum(k_295)));
dz_300 = ((GZ_47 + 0.05) - ToNum(B0_51.Get(2)));
b_301 = Lit(ref _sh[5], _ln[5], B0_51.Get(0), B0_51.Get(1), B0_51.Get(2), ((V)(((X_297 - ToNum(B0_51.Get(0))) / T_299))), ((V)((dz_300 / T_299))), ((V)((((Y_298 - ToNum(B0_51.Get(1))) + (((0.5 * G_46) * T_299) * T_299)) / T_299))), ((V)("fly")));
@out_302 = Lit(ref _sh[6], _ln[6], Arr(), Arr(), k_295, a_296, V.Null, V.Null, ((V)(1.3)), ((V)(0D)), V.Null);
n_303 = Round((LIFE_92 / DT_91));
{
double i_304 = 0;
i_304 = 0D;
while (true) {
if (!((i_304 <= n_303))) break;
PushC(GetC(@out_302, "pos", ref _ic306[110]), ref _mc307[23], Arr(GetC(b_301, "x", ref _ic306[107]), GetC(b_301, "y", ref _ic306[108]), GetC(b_301, "z", ref _ic306[109])));
Call(stepB_127, V.Undef, b_301, ((V)(DT_91)), ((V)((i_304 * DT_91))), @out_302);
i_304++;
}
}
return @out_302;
return default;
}, 2, "sim", false);
pullOf_130 = Fn((V _self308, int _argc309, V d_315, V _a312, V _a313, V _a314, V[] _rest310) => {
IC[] _ic317 = _ic;
double len_316 = 0;
if (_self308.IsNullish) _self308 = GlobalV;
len_316 = Hypot(ToNum(GetC(d_315, "x", ref _ic317[111])), ToNum(GetC(d_315, "y", ref _ic317[112])));
if ((LtN(GetC(d_315, "y", ref _ic317[113]), 6D) || (len_316 < 16D))) {
return V.Null;
}
return Lit(ref _sh[7], _ln[7], Call(cl_18, V.Undef, ((V)(((len_316 - 16D) / PULL_90))), ((V)(0D)), ((V)(1D))), Call(cl_18, V.Undef, ((V)((((-ToNum(GetC(d_315, "x", ref _ic317[114]))) / Max(60D, ToNum(GetC(d_315, "y", ref _ic317[115])))) * 0.9))), ((V)((-1.2))), ((V)(1.2))));
return default;
}, 1, "pullOf", false);
drawPath_131 = Fn((V _self318, int _argc319, V S1_325, V _a322, V _a323, V _a324, V[] _rest320) => {
IC[] _ic326 = _ic;
if (_self318.IsNullish) _self318 = GlobalV;
SetC(pathG_66, "innerHTML", ((V)("")), ref _ic326[116]);
SetC(bandG_67, "innerHTML", ((V)("")), ref _ic326[117]);
if (!(Truthy(aim_100))) {
return default;
}
if (Truthy(S1_325)) {
V lx_327 = default;
V ly_328 = default;
lx_327 = ((V)((-1000000000D)));
ly_328 = ((V)(0D));
{
double t_329 = 0;
t_329 = 0.02;
while (true) {
if (!(Le(((V)(t_329)), GetC(S1_325, "tEnd", ref _ic326[118])))) break;
Tup p_331 = default;
Tup s_332 = default;
V r_333 = default;
p_331 = CallT(posAt_129, V.Undef, S1_325, ((V)(t_329)));
s_332 = CallT(P_45, V.Undef, p_331.Get(0), p_331.Get(1), p_331.Get(2));
if ((Hypot((ToNum(s_332.Get(0)) - ToNum(lx_327)), (ToNum(s_332.Get(1)) - ToNum(ly_328))) < 11D)) {
goto _cont330;
}
lx_327 = s_332.Get(0);
ly_328 = s_332.Get(1);
r_333 = Call(cl_18, V.Undef, ((V)(((3.4 * ToNum(s_332.Get(2))) / 150D))), ((V)(1.8)), ((V)(3.6)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[8], _ln[8], Call(r2_20, V.Undef, s_332.Get(0)), Call(r2_20, V.Undef, s_332.Get(1)), Call(r2_20, V.Undef, Add(r_333, ((V)(1.1)))), ((V)("#1e1430")), ((V)(0.3))), pathG_66);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[9], _ln[9], Call(r2_20, V.Undef, s_332.Get(0)), Call(r2_20, V.Undef, s_332.Get(1)), Call(r2_20, V.Undef, r_333), ((V)("#ffffff"))), pathG_66);
_cont330: ;
t_329 = (t_329 + (1D / 240D));
}
}
if (Truthy(GetC(S1_325, "cross", ref _ic326[119]))) {
Tup c_334 = default;
double r_335 = 0;
c_334 = CallT(P_45, V.Undef, GetI(GetC(S1_325, "cross", ref _ic326[120]), 0), GetI(GetC(S1_325, "cross", ref _ic326[121]), 1), ((V)(GZ_47)));
r_335 = ((BR_50 * ToNum(c_334.Get(2))) + 3D);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[10], _ln[10], Call(r2_20, V.Undef, c_334.Get(0)), Call(r2_20, V.Undef, c_334.Get(1)), Call(r2_20, V.Undef, ((V)((r_335 + 1.2)))), ((V)("none")), ((V)("#1e1430")), ((V)(3.6)), ((V)(0.25))), pathG_66);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[11], _ln[11], Call(r2_20, V.Undef, c_334.Get(0)), Call(r2_20, V.Undef, c_334.Get(1)), Call(r2_20, V.Undef, ((V)(r_335))), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), pathG_66);
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[12], _ln[12], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(aim_100, "x0", ref _ic326[122]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_100, "y0", ref _ic326[123]))).S("L").V(Call(r2_20, V.Undef, GetC(aim_100, "x", ref _ic326[124]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_100, "y", ref _ic326[125]))).End())), ((V)("#ffffff")), ((V)(3D)), ((V)("2 6")), ((V)("round")), ((V)(0.8))), bandG_67);
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[13], _ln[13], Call(r2_20, V.Undef, GetC(aim_100, "x0", ref _ic326[126])), Call(r2_20, V.Undef, GetC(aim_100, "y0", ref _ic326[127])), ((V)(6D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)((Truthy(S1_325) ? 0.85 : 0.6)))), bandG_67);
if (Truthy(S1_325)) {
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[14], _ln[14], Call(r2_20, V.Undef, GetC(aim_100, "x", ref _ic326[128])), Call(r2_20, V.Undef, GetC(aim_100, "y", ref _ic326[129])), ((V)(9D)), ((V)("#5cc2ff")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), bandG_67);
}
return default;
}, 1, "drawPath", false);
segD_138 = Fn((V _self336, int _argc337, V p_343, V a_344, V b_345, V _a342, V[] _rest338) => {
double vx_346 = 0;
double vy_347 = 0;
V u_348 = default;
if (_self336.IsNullish) _self336 = GlobalV;
vx_346 = (ToNum(GetI(b_345, 0)) - ToNum(GetI(a_344, 0)));
vy_347 = (ToNum(GetI(b_345, 1)) - ToNum(GetI(a_344, 1)));
u_348 = Call(cl_18, V.Undef, ((V)(((((ToNum(GetI(p_343, 0)) - ToNum(GetI(a_344, 0))) * vx_346) + ((ToNum(GetI(p_343, 1)) - ToNum(GetI(a_344, 1))) * vy_347)) / ((vx_346 * vx_346) + (vy_347 * vy_347))))), ((V)(0D)), ((V)(1D)));
return ((V)(Hypot(((ToNum(GetI(p_343, 0)) - ToNum(GetI(a_344, 0))) - (vx_346 * ToNum(u_348))), ((ToNum(GetI(p_343, 1)) - ToNum(GetI(a_344, 1))) - (vy_347 * ToNum(u_348))))));
return default;
}, 3, "segD", false);
clear_139 = Fn((V _self349, int _argc350, V bp_356, V x_357, V h_358, V t_359, V[] _rest351) => {
V pv_361 = default;
Tup u_362 = default;
V a_363 = default;
V b_364 = default;
V s_360 = default;
if (_self349.IsNullish) _self349 = GlobalV;
s_360 = (_argc350 > 4 ? _rest351[0] : V.Undef);
pv_361 = Call(pivOf_136, V.Undef, x_357, h_358);
u_362 = new Tup(((V)(FdLibm.Sin((ToNum(t_359) * D2R_133)))), ((V)(FdLibm.Cos((ToNum(t_359) * D2R_133)))));
a_363 = Arr(((V)((ToNum(GetI(pv_361, 0)) - (ToNum(u_362.Get(0)) * PIV_134)))), ((V)((ToNum(GetI(pv_361, 1)) - (ToNum(u_362.Get(1)) * PIV_134)))));
b_364 = Arr(Add(GetI(pv_361, 0), ((V)((ToNum(u_362.Get(0)) * 0.62)))), Add(GetI(pv_361, 1), ((V)((ToNum(u_362.Get(1)) * 0.62)))));
return ((V)((Min((ToNum(Call(segD_138, V.Undef, bp_356, a_363, b_364)) - 0.4), (Truthy(s_360) ? (Hypot((ToNum(GetI(bp_356, 0)) - ToNum(CallT(pawOf_137, V.Undef, pv_361, s_360, t_359).Get(0))), (ToNum(GetI(bp_356, 1)) - ToNum(CallT(pawOf_137, V.Undef, pv_361, s_360, t_359).Get(1)))) - 0.12) : 9D)) - BR_50)));
return default;
}, 5, "clear", false);
reachFor_140 = FnTup((V _self365, int _argc366, V bp_372, V s_373, V _a370, V _a371, V[] _rest367) => {
double pvy_374 = 0;
V dy_375 = default;
double dx_376 = 0;
Tup pv_377 = default;
double t_378 = 0;
double h_379 = 0;
if (_self365.IsNullish) _self365 = GlobalV;
pvy_374 = Max(PIV_134, ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_372, 1)) - 0.3))), ((V)(PIV_134)), ((V)(1.3)))));
dy_375 = Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_372, 1)) - pvy_374))), ((V)((-0.6))), ((V)(REACH_135)));
dx_376 = (ToNum(s_373) * System.Math.Sqrt(((REACH_135 * REACH_135) - (ToNum(dy_375) * ToNum(dy_375)))));
pv_377 = new Tup(((V)((ToNum(GetI(bp_372, 0)) - dx_376))), ((V)(pvy_374)));
t_378 = (FdLibm.Atan2(dx_376, ToNum(dy_375)) / D2R_133);
h_379 = (ToNum(pv_377.Get(1)) - PIV_134);
if ((((System.Math.Abs(t_378) > 105D) || (h_379 > 0.9)) || (System.Math.Abs((ToNum(pv_377.Get(0)) - ToNum(kx0_113))) > 1.5))) {
return Tup.Of(V.Null);
}
return new Tup(pv_377.Get(0), ((V)(Max(0D, h_379))), ((V)(t_378)));
return default;
}, 2, "reachFor", false);
plan_141 = Fn((V _self380, int _argc381, V S1_387, V _a384, V _a385, V _a386, V[] _rest382) => {
MC[] _mc398 = _mc;
IC[] _ic395 = _ic;
V tK_388 = default;
V bp_389 = default;
V onT_390 = default;
double side_391 = 0;
double corner_392 = 0;
V read_393 = default;
V p_394 = default;
if (_self380.IsNullish) _self380 = GlobalV;
tK_388 = (GetC(S1_387, "tK", ref _ic395[130]) is var _t396 && Truthy(_t396) ? _t396 : ((V)(0.7)));
bp_389 = (GetC(S1_387, "kAt", ref _ic395[131]) is var _t397 && Truthy(_t397) ? _t397 : Arr(((V)((ToNum(GetC(S1_387, "a", ref _ic395[132])) * 2.2))), ((V)(0.8))));
onT_390 = (SEqS(GetC(S1_387, "res", ref _ic395[133]), "goal") ? V.True : V.False);
side_391 = ((System.Math.Abs((ToNum(GetI(bp_389, 0)) - ToNum(kx0_113))) < 0.32) ? 0D : Sign((ToNum(GetI(bp_389, 0)) - ToNum(kx0_113))));
corner_392 = ((ToNum(Call(cl_18, V.Undef, ((V)(((System.Math.Abs(ToNum(GetI(bp_389, 0))) - 0.9) / 0.9))), ((V)(0D)), ((V)(1D)))) * 0.5) + (ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(GetI(bp_389, 1)) - 1.1) / 0.6))), ((V)(0D)), ((V)(1D)))) * 0.35));
read_393 = (Lt(InvokeC(GV("Math", ref _ic395[134]), "random", ref _mc398[24]), skill_102) ? V.True : V.False);
p_394 = V.Null;
if (Truthy((read_393 is var _t399 && !Truthy(_t399) ? _t399 : ((V)(side_391))))) {
V r_400 = default;
r_400 = Call(reachFor_140, V.Undef, bp_389, ((V)(side_391)));
if (Truthy((r_400 is var _t401 && !Truthy(_t401) ? _t401 : (GtN(InvokeC(GV("Math", ref _ic395[135]), "random", ref _mc398[25]), corner_392) ? V.True : V.False)))) {
p_394 = Lit(ref _sh[15], _ln[15], ((V)("save")), ((V)(side_391)), GetI(r_400, 0), GetI(r_400, 1), GetI(r_400, 2));
} else {
V r2__402 = default;
r2__402 = ((r_400 is var _t403 && Truthy(_t403) ? _t403 : Call(reachFor_140, V.Undef, Arr(Add(Add(kx0_113, ((V)((side_391 * 1.45)))), ((V)(((side_391 * REACH_135) * 0.8)))), Call(cl_18, V.Undef, GetI(bp_389, 1), ((V)(0.3)), ((V)(1.6)))), ((V)(side_391)))) is var _t404 && Truthy(_t404) ? _t404 : Arr(Add(kx0_113, ((V)((side_391 * 1.1)))), ((V)(0.25)), ((V)((side_391 * 70D)))));
p_394 = Lit(ref _sh[16], _ln[16], ((V)("beaten")), ((V)(side_391)), ((V)((ToNum(GetI(r2__402, 0)) - (side_391 * 0.4)))), GetI(r2__402, 1), GetI(r2__402, 2));
}
} else {
if (Truthy((read_393 is var _t405 && Truthy(_t405) ? _t405 : (LtN(InvokeC(GV("Math", ref _ic395[136]), "random", ref _mc398[26]), 0.3) ? V.True : V.False)))) {
p_394 = Lit(ref _sh[17], _ln[17], ((V)("stay")), ((V)(0D)), Add(kx0_113, ((V)(((ToNum(GetI(bp_389, 0)) - ToNum(kx0_113)) * 0.3)))), Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_389, 1)) - 0.9))), ((V)(0.05)), ((V)(0.55))), ((V)(0D)));
} else {
double s_406 = 0;
s_406 = (LtN(InvokeC(GV("Math", ref _ic395[137]), "random", ref _mc398[27]), 0.5) ? (-1D) : 1D);
p_394 = Lit(ref _sh[18], _ln[18], ((V)("guess")), ((V)(s_406)), Add(kx0_113, ((V)((s_406 * 0.9)))), ((V)(0.25)), ((V)((s_406 * 68D))));
}
}
if (!SEqS(GetC(p_394, "kind", ref _ic395[138]), "save")) {
V c_407 = default;
double n_408 = 0;
c_407 = Call(clear_139, V.Undef, bp_389, GetC(p_394, "x", ref _ic395[139]), GetC(p_394, "h", ref _ic395[140]), GetC(p_394, "t", ref _ic395[141]), GetC(p_394, "s", ref _ic395[142]));
n_408 = 0D;
if (SEqS(GetC(p_394, "kind", ref _ic395[143]), "beaten")) {
while ((LtN(c_407, 0.12) && (n_408++ < 12D))) {
OpSetC(p_394, "x", 1, ((V)((ToNum(GetC(p_394, "s", ref _ic395[144])) * 0.08))), ref _ic395[145]);
c_407 = Call(clear_139, V.Undef, bp_389, GetC(p_394, "x", ref _ic395[146]), GetC(p_394, "h", ref _ic395[147]), GetC(p_394, "t", ref _ic395[148]), GetC(p_394, "s", ref _ic395[149]));
}
} else {
if (LtN(c_407, 0.05)) {
SetC(p_394, "kind", ((V)("block")), ref _ic395[150]);
}
}
}
if ((!(Truthy(onT_390)) && SEqS(GetC(p_394, "kind", ref _ic395[151]), "save"))) {
SetC(p_394, "kind", ((V)("tip")), ref _ic395[152]);
}
SetC(p_394, "tK", tK_388, ref _ic395[153]);
SetC(p_394, "bp", bp_389, ref _ic395[154]);
SetC(p_394, "dur", Call(cl_18, V.Undef, ((V)((ToNum(tK_388) * 0.62))), ((V)(0.2)), ((V)(0.32))), ref _ic395[155]);
SetC(p_394, "t0", ((V)(Max(0.03, ((ToNum(tK_388) - ToNum(GetC(p_394, "dur", ref _ic395[156]))) - (SEqS(GetC(p_394, "kind", ref _ic395[157]), "guess") ? 0.04 : 0D))))), ref _ic395[158]);
return p_394;
return default;
}, 1, "plan", false);
rigPaw_142 = FnTup((V _self409, int _argc410, V s_416, V _a413, V _a414, V _a415, V[] _rest411) => {
IC[] _ic427 = _ic;
V I_417 = default;
V w_418 = default;
V sz_419 = default;
double left_420 = 0;
double top_421 = 0;
Tup q_422 = default;
Tup o_423 = default;
double r_424 = 0;
double dx_425 = 0;
double dy_426 = 0;
if (_self409.IsNullish) _self409 = GlobalV;
I_417 = GetC(keeper_75, "I", ref _ic427[159]);
w_418 = ((I_417 is var _t428 && !Truthy(_t428) ? _t428 : GetC(I_417, "W", ref _ic427[160])) is var _t429 && !Truthy(_t429) ? _t429 : (LtN(s_416, 0D) ? GetC(GetC(I_417, "W", ref _ic427[161]), "pawL", ref _ic427[162]) : (GtN(s_416, 0D) ? GetC(GetC(I_417, "W", ref _ic427[163]), "pawR", ref _ic427[164]) : V.Null)));
sz_419 = GetC(keeper_75, "size", ref _ic427[165]);
left_420 = (ToNum(GetC(keeper_75, "x", ref _ic427[166])) - (ToNum(sz_419) / 2D));
top_421 = (ToNum(GetC(keeper_75, "y", ref _ic427[167])) - (ToNum(sz_419) * 0.93));
q_422 = (Truthy((w_418 is var _t430 && !Truthy(_t430) ? _t430 : (IsFiniteV(GetI(w_418, 0)) ? V.True : V.False))) ? new Tup(((V)((left_420 + ((ToNum(GetI(w_418, 0)) / 100D) * ToNum(sz_419))))), ((V)((top_421 + ((ToNum(GetI(w_418, 1)) / 100D) * ToNum(sz_419)))))) : new Tup(((V)((left_420 + (ToNum(sz_419) * 0.5)))), ((V)((top_421 + (ToNum(sz_419) * 0.55))))));
o_423 = new Tup(((V)((left_420 + (ToNum(sz_419) * 0.5)))), ((V)((top_421 + (ToNum(sz_419) * 0.55)))));
r_424 = (ToNum(th_112) * D2R_133);
dx_425 = (ToNum(q_422.Get(0)) - ToNum(o_423.Get(0)));
dy_426 = (ToNum(q_422.Get(1)) - ToNum(o_423.Get(1)));
return CallT(toW_54, V.Undef, ((V)((ToNum(Add(o_423.Get(0), ((V)((dx_425 * FdLibm.Cos(r_424)))))) - (dy_426 * FdLibm.Sin(r_424))))), Add(Add(o_423.Get(1), ((V)((dx_425 * FdLibm.Sin(r_424))))), ((V)((dy_426 * FdLibm.Cos(r_424))))), ((V)(KZ_52)));
return default;
}, 1, "rigPaw", false);
release_143 = Fn((V _self431, int _argc432, V k_438, V a_439, V S0_440, V _a437, V[] _rest433) => {
MC[] _mc444 = _mc;
IC[] _ic441 = _ic;
if (_self431.IsNullish) _self431 = GlobalV;
if (!string.Equals(phase_96.Str, "aim")) {
return default;
}
shotS_105 = (Truthy(((S0_440 is var _t442 && !Truthy(_t442) ? _t442 : (SEq(GetC(S0_440, "k", ref _ic441[168]), k_438) ? V.True : V.False)) is var _t443 && !Truthy(_t443) ? _t443 : (SEq(GetC(S0_440, "a", ref _ic441[169]), a_439) ? V.True : V.False))) ? S0_440 : Call(sim_128, V.Undef, k_438, a_439));
aim_100 = V.Null;
Call(drawPath_131, V.Undef, V.Null);
phase_96.Set("run");
ph0_97 = tNow_98;
runFrom_101 = Arr(GetC(kick_76, "wx", ref _ic441[170]), GetC(kick_76, "wz", ref _ic441[171]));
InvokeC(SFX_22, "tap", ref _mc444[28]);
return default;
}, 3, "release", false);
launch_144 = Fn((V _self445, int _argc446, V _a448, V _a449, V _a450, V _a451, V[] _rest447) => {
MC[] _mc454 = _mc;
IC[] _ic453 = _ic;
Tup s_452 = default;
if (_self445.IsNullish) _self445 = GlobalV;
SetC(ball_99, "st", ((V)("fly")), ref _ic453[172]);
SetC(ball_99, "S", shotS_105, ref _ic453[173]);
SetC(ball_99, "tl", tNow_98, ref _ic453[174]);
SetC(ball_99, "fired", ((V)(0D)), ref _ic453[175]);
SetC(ball_99, "live", ((V)(0D)), ref _ic453[176]);
SetC(ball_99, "snap", V.Null, ref _ic453[177]);
kickT_108 = tNow_98;
InvokeC(SFX_22, "thud", ref _mc454[29]);
Call(GV("setTimeout", ref _ic453[180]), V.Undef, GetC(SFX_22, "whoosh", ref _ic453[179]), ((V)(40D)));
s_452 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic453[181]), GetC(ball_99, "y", ref _ic453[182]), GetC(ball_99, "z", ref _ic453[183]));
Invoke(ctx_39, "burst", s_452.Get(0), Add(s_452.Get(1), ((V)(4D))), ((V)("dust")), ((V)(7D)), Lit(ref _sh[19], _ln[19], ((V)(70D)), ((V)(0.6)), fxG_64));
Invoke(ctx_39, "burst", s_452.Get(0), s_452.Get(1), ((V)("star")), ((V)(6D)), Lit(ref _sh[20], _ln[20], ((V)(150D)), ((V)(0.45)), fxG_64, ((V)("#fff6c8"))));
dv_114 = Call(plan_141, V.Undef, shotS_105);
SetC(dv_114, "at", tNow_98, ref _ic453[184]);
SetC(dv_114, "from", Arr(kx_110, ((V)(kH_111)), th_112), ref _ic453[185]);
phase_96.Set("fly");
return default;
}, 0, "launch", false);
settle_145 = Fn((V _self455, int _argc456, V goal_462, V txt_463, V col_464, V _a461, V[] _rest457) => {
MC[] _mc466 = _mc;
IC[] _ic465 = _ic;
if (_self455.IsNullish) _self455 = GlobalV;
if (Truthy(outcome_103)) {
return default;
}
outcome_103 = ((V)((Truthy(goal_462) ? "goal" : "miss")));
SetIdx(res_94, shot_95, ((V)((Truthy(goal_462) ? 1D : 0D))));
Call(drawDots_117, V.Undef);
phase_96.Set("after");
ph0_97 = tNow_98;
InvokeC(ctx_39, "timer", ref _mc466[31], ((V)(ToStrS(GetLen(InvokeC(res_94, "filter", ref _mc466[30], GV("Boolean", ref _ic465[186])))))), ((V)("goal")));
if (!(Truthy(goal_462))) {
InvokeC(ctx_39, "hearts", ref _mc466[32], ((V)(Max(0D, (ToNum((GetC(ctx_39, "heartsLeft", ref _ic465[188]).IsNullish ? ((V)(3D)) : GetC(ctx_39, "heartsLeft", ref _ic465[187]))) - 1D)))));
}
if (Truthy(goal_462)) {
double pts_467 = 0;
V corner_468 = default;
V top_469 = default;
Tup g_470 = default;
pts_467 = 100D;
corner_468 = ((System.Math.Abs(ToNum(GetC(ball_99, "x", ref _ic465[189]))) > 1.2) ? V.True : V.False);
top_469 = (GtN(GetC(ball_99, "y", ref _ic465[190]), 1.25) ? V.True : V.False);
if (Truthy(corner_468)) {
pts_467 = (pts_467 + 50D);
}
if (Truthy(top_469)) {
pts_467 = (pts_467 + 50D);
}
g_470 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic465[191]), GetC(ball_99, "y", ref _ic465[192]), ((V)(GZ_47)));
if (Truthy(GetC(YG_16, "pay", ref _ic465[193]))) {
InvokeC(GetC(YG_16, "pay", ref _ic465[194]), "hit", ref _mc466[33], ((V)((Truthy((corner_468 is var _t471 && Truthy(_t471) ? _t471 : top_469)) ? 1D : 0D))), ((V)((ToNum(W_42) / 2D))), ((V)(((ToNum(H_43) * 0.42) + 40D))));
}
InvokeC(ctx_39, "add", ref _mc466[34], ((V)(pts_467)));
Invoke(ctx_39, "toast", ((V)("Goal!")), ((V)((ToNum(W_42) / 2D))), ((V)((ToNum(H_43) * 0.42))), ((V)("#ffe36e")), (true ? V.True : V.False));
Invoke(ctx_39, "burst", g_470.Get(0), g_470.Get(1), ((V)("confetti")), ((V)(22D)), Lit(ref _sh[21], _ln[21], ((V)(170D)), fxG_64));
InvokeC(SFX_22, "score", ref _mc466[35]);
InvokeC(kick_76, "play", ref _mc466[36], ((V)("idle")));
InvokeC(keeper_75, "play", ref _mc466[37], ((V)("surprised")));
} else {
Invoke(ctx_39, "toast", txt_463, ((V)((ToNum(W_42) / 2D))), ((V)((ToNum(H_43) * 0.42))), (col_464 is var _t472 && Truthy(_t472) ? _t472 : ((V)("#ffffff"))), (true ? V.True : V.False));
InvokeC(SFX_22, "miss", ref _mc466[38]);
if (SEqS(txt_463, "Saved!")) {
InvokeC(keeper_75, "play", ref _mc466[39], ((V)("happy")));
}
InvokeC(kick_76, "play", ref _mc466[40], ((V)("idle")));
}
return default;
}, 3, "settle", false);
{ V _t473 = ctx_39;
if (_t473.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t473));
{ V _t474 = Get(_t473, "bg");
bg_40 = _t474; }
{ V _t475 = Get(_t473, "fg");
fg_41 = _t475; }
{ V _t476 = Get(_t473, "W");
W_42 = _t476; }
{ V _t477 = Get(_t473, "H");
H_43 = _t477; } }
CAM_44 = Arr(((V)(4D)), ((V)(0.984)), ((V)(144D)), ((V)(198D)));
P_45 = InvokeSpread(YG_16, "cam", new ArrBuilder().Spread(CAM_44).V);
G_46 = 9.8;
GZ_47 = 7D;
GW_48 = 1.9;
GH_49 = 1.9;
BR_50 = 0.11;
B0_51 = new Tup(((V)(0D)), ((V)(BR_50)), ((V)(1D)));
KZ_52 = (GZ_47 - 0.45);
SM_53 = GetC(YG_16, "SM", ref _ic478[195]);
toW_54 = FnTup((V _arrowThis488, int _argc479, V sx_485, V sy_486, V z_487, V _a484, V[] _rest480) => {
double k_489 = 0;
k_489 = ((ToNum(GetI(CAM_44, 0)) / ToNum(Add(GetI(CAM_44, 0), z_487))) * ToNum(GetI(CAM_44, 3)));
return new Tup(((V)(((ToNum(sx_485) - (ToNum(W_42) / 2D)) / k_489))), ((V)((ToNum(GetI(CAM_44, 1)) - ((ToNum(sy_486) - ToNum(GetI(CAM_44, 2))) / k_489)))));
return default;
}, 3, "", true);
InvokeC(YG_16, "yard", ref _mc490[41], bg_40, Lit(ref _sh[22], _ln[22], GetI(CAM_44, 2), (false ? V.True : V.False)));
line_55 = Fn((V _arrowThis501, int _argc491, V pts_497, V w_498, V p_499, V op_500, V[] _rest492) => {
MC[] _mc511 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[23], _ln[23], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_497, "map", ref _mc511[42], Fn((V _arrowThis509, int _argc502, V q_508, V _a505, V _a506, V _a507, V[] _rest503) => {
Tup s_510 = default;
s_510 = CallT(P_45, V.Undef, GetI(q_508, 0), ((V)(0D)), GetI(q_508, 1));
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_510.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_510.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc511[43], ((V)("L")))).End())), ((V)("none")), ((V)("#ffffff")), (w_498 is var _t512 && Truthy(_t512) ? _t512 : ((V)(2.5))), (op_500 is var _t513 && Truthy(_t513) ? _t513 : ((V)(0.9))), ((V)("round"))), (p_499 is var _t514 && Truthy(_t514) ? _t514 : bg_40));
}, 4, "", true);
{
double i_515 = 0;
i_515 = 0D;
while (true) {
if (!((i_515 < 9D))) break;
double z0_517 = 0;
V a_518 = default;
V b_519 = default;
V c_520 = default;
V d_521 = default;
z0_517 = ((-1.2) + (i_515 * 1.1));
a_518 = Call(P_45, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)(z0_517)));
b_519 = Call(P_45, V.Undef, ((V)(14D)), ((V)(0D)), ((V)(z0_517)));
c_520 = Call(P_45, V.Undef, ((V)(14D)), ((V)(0D)), ((V)((z0_517 + 0.55))));
d_521 = Call(P_45, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)((z0_517 + 0.55))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[24], _ln[24], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_518, b_519, c_520, d_521), "map", ref _mc490[44], Fn((V _arrowThis529, int _argc522, V s_528, V _a525, V _a526, V _a527, V[] _rest523) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(s_528, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(s_528, 1))).End()));
}, 1, "", true)), "join", ref _mc490[45], ((V)("L")))).S("Z").End())), ((V)("#ffffff")), ((V)(0.07))), bg_40);
i_515++;
}
}
Call(line_55, V.Undef, Arr(Arr(((V)((-6D))), ((V)(GZ_47))), Arr(((V)(6D)), ((V)(GZ_47)))));
Call(line_55, V.Undef, Arr(Arr(((V)((-3.1))), ((V)(GZ_47))), Arr(((V)((-3.1))), ((V)((GZ_47 - 2.2)))), Arr(((V)(3.1)), ((V)((GZ_47 - 2.2)))), Arr(((V)(3.1)), ((V)(GZ_47)))));
Call(line_55, V.Undef, Arr(Arr(((V)((-2.4))), ((V)(GZ_47))), Arr(((V)((-2.4))), ((V)((GZ_47 - 0.8)))), Arr(((V)(2.4)), ((V)((GZ_47 - 0.8)))), Arr(((V)(2.4)), ((V)(GZ_47)))), ((V)(2D)), bg_40, ((V)(0.7)));
Call(line_55, V.Undef, Arr(Arr(((V)((-5.2))), ((V)(GZ_47))), Arr(((V)((-5.2))), ((V)((-1.2))))), ((V)(2D)), bg_40, ((V)(0.5)));
Call(line_55, V.Undef, Arr(Arr(((V)(5.2)), ((V)(GZ_47))), Arr(((V)(5.2)), ((V)((-1.2))))), ((V)(2D)), bg_40, ((V)(0.5)));
{
JsStrBuf d_530 = null;
d_530 = JsStrBuf.Local("");
{
double i_531 = 0;
i_531 = 0D;
while (true) {
if (!((i_531 <= 18D))) break;
double a_533 = 0;
Tup s_534 = default;
a_533 = ((System.Math.PI * i_531) / 18D);
s_534 = CallT(P_45, V.Undef, ((V)((FdLibm.Cos(a_533) * 1.1))), ((V)(0D)), ((V)(((GZ_47 - 2.2) - (FdLibm.Sin(a_533) * 0.7)))));
d_530.S((NumTruthy(i_531) ? "L" : "M")).V(Call(r2_20, V.Undef, s_534.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_534.Get(1)));
i_531++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[25], _ln[25], ((V)(d_530.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(2.2)), ((V)(0.8))), bg_40);
}
spot_56 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(0D)), B0_51.Get(2));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[26], _ln[26], spot_56.Get(0), spot_56.Get(1), ((V)(9D)), ((V)(2.6)), ((V)("#ffffff")), ((V)(0.9))), bg_40);
netG_57 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
shG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
postG_59 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_41);
ballSlotBack_60 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
ballL_61 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[27], _ln[27], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_42).S(" ").V(H_43).End())), ((V)("yg-layer")), ((V)("none")), ((V)("pointer-events:none;z-index:2"))), GetC(fg_41, "parentNode", ref _ic478[196]));
trailG_62 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
ballSlot_63 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
fxG_64 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
aimL_65 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[28], _ln[28], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_42).S(" ").V(H_43).End())), ((V)("yg-layer")), ((V)("none")), ((V)("pointer-events:none;z-index:4"))), GetC(fg_41, "parentNode", ref _ic478[197]));
pathG_66 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, aimL_65);
bandG_67 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, aimL_65);
NX_68 = 18D;
NY_69 = 9D;
ND_70 = 1.1;
bulge_71 = Lit(ref _sh[29], _ln[29], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-9D))));
{
Tup a_535 = default;
Tup b_536 = default;
Tup c_537 = default;
Tup d_538 = default;
double w_539 = 0;
V pth_540 = default;
a_535 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(0D)), ((V)(GZ_47)));
b_536 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(GH_49)), ((V)(GZ_47)));
c_537 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(GH_49)), ((V)(GZ_47)));
d_538 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(0D)), ((V)(GZ_47)));
w_539 = (0.08 * ToNum(a_535.Get(2)));
pth_540 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_535.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_535.Get(1))).S("L").V(Call(r2_20, V.Undef, b_536.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_536.Get(1))).S("L").V(Call(r2_20, V.Undef, c_537.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_537.Get(1))).S("L").V(Call(r2_20, V.Undef, d_538.Get(0))).S(" ").V(Call(r2_20, V.Undef, d_538.Get(1))).End()));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[30], _ln[30], pth_540, ((V)("none")), ((V)("#c9d2dc")), Call(r2_20, V.Undef, ((V)((w_539 + 1.6)))), ((V)("round"))), postG_59);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[31], _ln[31], pth_540, ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)(w_539))), ((V)("round"))), postG_59);
}
kp_73 = InvokeC(ctx_39, "opponent", ref _mc490[46]);
kpName_74 = InvokeC(ctx_39, "nameOf", ref _mc490[47], kp_73);
keeper_75 = InvokeC(ctx_39, "creature", ref _mc490[48], kp_73, Lit(ref _sh[32], _ln[32], ((V)(0D))));
kick_76 = InvokeC(ctx_39, "creature", ref _mc490[49], GetC(ctx_39, "playerKey", ref _ic478[198]), Lit(ref _sh[33], _ln[33], ((V)(160D))));
RUN0_77 = new Tup(((V)((-1D))), ((V)((-0.25))));
KICKAT_78 = new Tup(((V)((-0.3))), ((V)(0.82)));
KS_79 = 0.55;
kShadow_80 = Invoke(YG_16, "shadow", shG_58, ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(0.2)));
pShadow_81 = Invoke(YG_16, "shadow", shG_58, ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(0.2)));
bShadow_82 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[34], _ln[34], ((V)("#3a2a55")), ((V)(0.2))), shG_58);
bDefs_83 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, ballL_61);
bClip_84 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[35], _ln[35], ((V)("skBallClip"))), bDefs_83);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[36], _ln[36], ((V)(9.6))), bClip_84);
bGr_85 = Call(S_17, V.Undef, ((V)("radialGradient")), Lit(ref _sh[37], _ln[37], ((V)("skBallBody")), ((V)("0.4")), ((V)("0.35")), ((V)("0.75"))), bDefs_83);
InvokeC(Arr(Arr(((V)("0")), ((V)("#ffffff"))), Arr(((V)("0.55")), ((V)("#f2f4f8"))), Arr(((V)("1")), ((V)("#c3cad6")))), "forEach", ref _mc490[50], Fn((V _arrowThis548, int _argc541, V q_547, V _a544, V _a545, V _a546, V[] _rest542) => {
return Call(S_17, V.Undef, ((V)("stop")), Lit(ref _sh[38], _ln[38], GetI(q_547, 0), GetI(q_547, 1)), bGr_85);
}, 1, "", true));
bSh_86 = Call(S_17, V.Undef, ((V)("radialGradient")), Lit(ref _sh[39], _ln[39], ((V)("skBallShade")), ((V)("0.42")), ((V)("0.38")), ((V)("0.68"))), bDefs_83);
InvokeC(Arr(Arr(((V)("0.55")), ((V)("#1e1430")), ((V)("0"))), Arr(((V)("1")), ((V)("#1e1430")), ((V)("0.38")))), "forEach", ref _mc490[51], Fn((V _arrowThis556, int _argc549, V q_555, V _a552, V _a553, V _a554, V[] _rest550) => {
return Call(S_17, V.Undef, ((V)("stop")), Lit(ref _sh[40], _ln[40], GetI(q_555, 0), GetI(q_555, 1), GetI(q_555, 2)), bSh_86);
}, 1, "", true));
pent_87 = Fn((V _arrowThis567, int _argc557, V cx_563, V cy_564, V R_565, V rot_566, V[] _rest558) => {
JsStrBuf d_568 = null;
d_568 = JsStrBuf.Local("");
{
double i_569 = 0;
i_569 = 0D;
while (true) {
if (!((i_569 < 5D))) break;
double a_571 = 0;
a_571 = ((ToNum(Add(rot_566, ((V)((i_569 * 72D))))) * System.Math.PI) / 180D);
d_568.S((NumTruthy(i_569) ? "L" : "M")).V(Call(r2_20, V.Undef, Add(cx_563, ((V)((FdLibm.Cos(a_571) * ToNum(R_565))))))).S(" ").V(Call(r2_20, V.Undef, Add(cy_564, ((V)((FdLibm.Sin(a_571) * ToNum(R_565)))))));
i_569++;
}
}
return ((V)(string.Concat(d_568.Str, "Z")));
return default;
}, 4, "", true);
bG_88 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballSlot_63);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[41], _ln[41], ((V)(10D)), ((V)("url(#skBallBody)"))), bG_88);
bRot_89 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[42], _ln[42], ((V)("url(#skBallClip)"))), bG_88);
{
JsStrBuf seams_572 = null;
V patches_573 = default;
seams_572 = new JsStrBuf("");
patches_573 = Call(pent_87, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(3.5)), ((V)((-90D))));
{
double i_574 = 0;
i_574 = 0D;
while (true) {
if (!((i_574 < 5D))) break;
double a_576 = 0;
double o_577 = 0;
Tup v_578 = default;
Tup m_579 = default;
a_576 = ((((-90D) + (i_574 * 72D)) * System.Math.PI) / 180D);
o_577 = ((((-54D) + (i_574 * 72D)) * System.Math.PI) / 180D);
v_578 = new Tup(((V)((FdLibm.Cos(a_576) * 3.5))), ((V)((FdLibm.Sin(a_576) * 3.5))));
m_579 = new Tup(((V)((FdLibm.Cos(a_576) * 6.3))), ((V)((FdLibm.Sin(a_576) * 6.3))));
patches_573 = Add(patches_573, Call(pent_87, V.Undef, ((V)((FdLibm.Cos(o_577) * 9.9))), ((V)((FdLibm.Sin(o_577) * 9.9))), ((V)(3.4)), ((V)((((-54D) + (i_574 * 72D)) + 180D)))));
seams_572.S("M").V(Call(r2_20, V.Undef, v_578.Get(0))).S(" ").V(Call(r2_20, V.Undef, v_578.Get(1))).S("L").V(Call(r2_20, V.Undef, m_579.Get(0))).S(" ").V(Call(r2_20, V.Undef, m_579.Get(1)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc490[52], Fn((V _arrowThis587, int _argc580, V sd_586, V _a583, V _a584, V _a585, V[] _rest581) => {
double b_588 = 0;
b_588 = (a_576 + (ToNum(sd_586) * 0.42));
seams_572.S("M").V(Call(r2_20, V.Undef, m_579.Get(0))).S(" ").V(Call(r2_20, V.Undef, m_579.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((FdLibm.Cos(b_588) * 8.4))))).S(" ").V(Call(r2_20, V.Undef, ((V)((FdLibm.Sin(b_588) * 8.4)))));
return default;
}, 1, "", true));
i_574++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[43], _ln[43], ((V)(seams_572.Str)), ((V)("none")), ((V)("#8d96a6")), ((V)(0.7)), ((V)("round"))), bRot_89);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[44], _ln[44], patches_573, ((V)("#262433")), ((V)("#262433")), ((V)(0.5)), ((V)("round"))), bRot_89);
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[45], _ln[45], ((V)(10D)), ((V)("url(#skBallShade)"))), bG_88);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[46], _ln[46], ((V)((-3.4))), ((V)((-4.2))), ((V)(3.2)), ((V)(2.1)), ((V)("#ffffff")), ((V)(0.75)), ((V)("rotate(-30 -3.4 -4.2)"))), bG_88);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[47], _ln[47], ((V)(10D)), ((V)("none")), ((V)("#2b2838")), ((V)(1.1))), bG_88);
PULL_90 = 150D;
DT_91 = (1D / 240D);
LIFE_92 = 2.6;
RUN_93 = 440D;
res_94 = Arr();
shot_95 = 0D;
phase_96 = new JsStrBuf("aim");
ph0_97 = ((V)(0D));
tNow_98 = ((V)(0D));
ball_99 = V.Null;
aim_100 = V.Null;
runFrom_101 = V.Null;
skill_102 = ((V)(0.35));
outcome_103 = V.Null;
wind_104 = ((V)(0D));
shotS_105 = V.Null;
quietAt_106 = ((V)(0D));
trail_107 = Arr();
kickT_108 = ((V)((-9D)));
dropAt_109 = ((V)(0D));
kx_110 = ((V)(0D));
kH_111 = 0D;
th_112 = ((V)(0D));
kx0_113 = ((V)(0D));
dv_114 = V.Null;
kickReact_115 = 0D;
dotsEl_116 = InvokeC(GV("document", ref _ic478[199]), "createElement", ref _mc490[53], ((V)("div")));
SetC(dotsEl_116, "className", ((V)("yg-pill")), ref _ic478[200]);
SetC(GetC(dotsEl_116, "style", ref _ic478[201]), "cssText", ((V)("position:absolute;left:50%;top:12.5%;transform:translateX(-50%);display:flex;gap:6px;padding:6px 10px;font-size:14px;")), ref _ic478[202]);
GKM_118 = Arr(Arr(((V)(380D)), ((V)(0.32))), Arr(((V)(520D)), ((V)((-0.32)))), Arr(((V)(460D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-0.32)))), Arr(((V)(540D)), ((V)(0.32))), Arr(((V)(420D)), ((V)(0D))));
STEP_119 = 0.17;
STEPMS_120 = 235D;
OPEN_121 = 5.5;
gk_122 = Lit(ref _sh[48], _ln[48], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
posAt_129 = FnTup((V _arrowThis597, int _argc589, V S1_595, V t_596, V _a593, V _a594, V[] _rest590) => {
IC[] _ic603 = _ic;
V f_598 = default;
double i_599 = 0;
double u_600 = 0;
V A_601 = default;
V B_602 = default;
f_598 = Call(cl_18, V.Undef, ((V)((ToNum(t_596) / DT_91))), ((V)(0D)), ((V)((ToNum(GetLen(GetC(S1_595, "pos", ref _ic603[203]))) - 1.001))));
i_599 = System.Math.Floor(ToNum(f_598));
u_600 = (ToNum(f_598) - i_599);
A_601 = GetIdx(GetC(S1_595, "pos", ref _ic603[204]), i_599);
B_602 = GetIdx(GetC(S1_595, "pos", ref _ic603[205]), (i_599 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetI(A_601, 0), GetI(B_602, 0), ((V)(u_600))), Call(lerp_19, V.Undef, GetI(A_601, 1), GetI(B_602, 1), ((V)(u_600))), Call(lerp_19, V.Undef, GetI(A_601, 2), GetI(B_602, 2), ((V)(u_600))));
return default;
}, 2, "", true);
BALLK_132 = 0.75;
D2R_133 = (System.Math.PI / 180D);
PIV_134 = 0.44;
REACH_135 = 0.8;
pivOf_136 = FnTup((V _arrowThis612, int _argc604, V x_610, V h_611, V _a608, V _a609, V[] _rest605) => {
return new Tup(x_610, Add(h_611, ((V)(PIV_134))));
}, 2, "", true);
pawOf_137 = FnTup((V _arrowThis622, int _argc613, V pv_619, V s_620, V t_621, V _a618, V[] _rest614) => {
return new Tup(Add(GetI(pv_619, 0), ((V)((FdLibm.Sin((ToNum(t_621) * D2R_133)) * REACH_135)))), Add(GetI(pv_619, 1), ((V)((FdLibm.Cos((ToNum(t_621) * D2R_133)) * REACH_135)))));
}, 3, "", true);
kickKey_146 = Fn((V _arrowThis631, int _argc623, V k_629, V a_630, V _a627, V _a628, V[] _rest624) => {
if (string.Equals(phase_96.Str, "aim")) {
Call(release_143, V.Undef, k_629, a_630);
}
return (true ? V.True : V.False);
return default;
}, 2, "", true);
api_147 = NewObj(14).Put("start", Fn((V _self632, int _argc633, V _a635, V _a636, V _a637, V _a638, V[] _rest634) => {
MC[] _mc640 = _mc;
IC[] _ic639 = _ic;
if (_self632.IsNullish) _self632 = GlobalV;
shot_95 = 0D;
SetC(res_94, "length", ((V)(0D)), ref _ic639[206]);
if (Truthy(GetC(YG_16, "pay", ref _ic639[207]))) {
InvokeC(GetC(YG_16, "pay", ref _ic639[208]), "start", ref _mc640[54], ctx_39, Arr(Arr(((V)("goal")), ((V)("goals")), ((V)(2D))), Arr(((V)("corner or top goal")), ((V)("corner or top goals")), ((V)(4D)))));
}
InvokeC(ctx_39, "setScore", ref _mc640[55], ((V)(0D)));
InvokeC(ctx_39, "hearts", ref _mc640[56], ((V)(3D)));
aim_100 = V.Null;
Call(resetShot_126, V.Undef);
return default;
}, 0, "start", false)).Put("down", Fn((V _self641, int _argc642, V p_648, V _a645, V _a646, V _a647, V[] _rest643) => {
IC[] _ic649 = _ic;
if (_self641.IsNullish) _self641 = GlobalV;
if (string.Equals(phase_96.Str, "aim")) {
aim_100 = Lit(ref _sh[49], _ln[49], GetC(p_648, "x", ref _ic649[209]), GetC(p_648, "y", ref _ic649[210]), GetC(p_648, "x", ref _ic649[211]), GetC(p_648, "y", ref _ic649[212]), V.Null, V.Null);
}
return default;
}, 1, "down", false)).Put("move", Fn((V _self650, int _argc651, V p_657, V _a654, V _a655, V _a656, V[] _rest652) => {
IC[] _ic658 = _ic;
if (_self650.IsNullish) _self650 = GlobalV;
if (Truthy(aim_100)) {
SetC(aim_100, "x", GetC(p_657, "x", ref _ic658[213]), ref _ic658[214]);
SetC(aim_100, "y", GetC(p_657, "y", ref _ic658[215]), ref _ic658[216]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self659, int _argc660, V p_666, V _a663, V _a664, V _a665, V[] _rest661) => {
IC[] _ic669 = _ic;
V pp_667 = default;
V S0_668 = default;
if (_self659.IsNullish) _self659 = GlobalV;
if (!(Truthy(aim_100))) {
return default;
}
if (Truthy(p_666)) {
SetC(aim_100, "x", GetC(p_666, "x", ref _ic669[217]), ref _ic669[218]);
SetC(aim_100, "y", GetC(p_666, "y", ref _ic669[219]), ref _ic669[220]);
}
pp_667 = (GetC(aim_100, "force", ref _ic669[221]) is var _t670 && Truthy(_t670) ? _t670 : Call(pullOf_130, V.Undef, Lit(ref _sh[50], _ln[50], ((V)((ToNum(GetC(aim_100, "x", ref _ic669[222])) - ToNum(GetC(aim_100, "x0", ref _ic669[223]))))), ((V)((ToNum(GetC(aim_100, "y", ref _ic669[224])) - ToNum(GetC(aim_100, "y0", ref _ic669[225]))))))));
S0_668 = GetC(aim_100, "S", ref _ic669[226]);
if ((!(Truthy(pp_667)) || !string.Equals(phase_96.Str, "aim"))) {
aim_100 = V.Null;
Call(drawPath_131, V.Undef, V.Null);
return default;
}
Call(release_143, V.Undef, GetC(pp_667, "k", ref _ic669[227]), GetC(pp_667, "a", ref _ic669[228]), S0_668);
return default;
}, 1, "up", false)).Put("key", Fn((V _self671, int _argc672, V k_678, V dn_679, V _a676, V _a677, V[] _rest673) => {
if (_self671.IsNullish) _self671 = GlobalV;
if (!(Truthy(dn_679))) {
return default;
}
if ((SEqS(k_678, "ArrowUp") || SEqS(k_678, " "))) {
return Call(kickKey_146, V.Undef, ((V)(0.3)), ((V)(0D)));
}
if (SEqS(k_678, "ArrowLeft")) {
return Call(kickKey_146, V.Undef, ((V)(0.4)), ((V)((-0.55))));
}
if (SEqS(k_678, "ArrowRight")) {
return Call(kickKey_146, V.Undef, ((V)(0.4)), ((V)(0.55)));
}
return default;
}, 2, "key", false)).Put("_aim", Fn((V _arrowThis688, int _argc680, V k_686, V a_687, V _a684, V _a685, V[] _rest681) => {
aim_100 = Lit(ref _sh[52], _ln[52], ((V)((ToNum(W_42) * 0.6))), ((V)((ToNum(H_43) * 0.35))), ((V)(((ToNum(W_42) * 0.6) - (ToNum(a_687) * 60D)))), ((V)((((ToNum(H_43) * 0.35) + 16D) + (ToNum(k_686) * PULL_90)))), Lit(ref _sh[51], _ln[51], k_686, a_687), V.Null);
return default;
}, 2, "_aim", true)).Put("_shoot", Fn((V _arrowThis697, int _argc689, V k_695, V a_696, V _a693, V _a694, V[] _rest690) => {
if (string.Equals(phase_96.Str, "aim")) {
Call(release_143, V.Undef, k_695, (a_696.IsNullish ? ((V)(0D)) : a_696));
}
return default;
}, 2, "_shoot", true)).Put("_sim", Fn((V _arrowThis706, int _argc698, V k_704, V a_705, V _a702, V _a703, V[] _rest699) => {
MC[] _mc718 = _mc;
IC[] _ic708 = _ic;
V S1_707 = default;
S1_707 = Call(sim_128, V.Undef, k_704, a_705);
return Lit(ref _sh[53], _ln[53], GetC(S1_707, "res", ref _ic708[229]), (GetC(S1_707, "cross", ref _ic708[230]) is var _t719 && !Truthy(_t719) ? _t719 : InvokeC(GetC(S1_707, "cross", ref _ic708[231]), "map", ref _mc718[58], Fn((V _arrowThis716, int _argc709, V v_715, V _a712, V _a713, V _a714, V[] _rest710) => {
MC[] _mc717 = _mc;
return ((V)(ToNum(InvokeC(v_715, "toFixed", ref _mc717[57], ((V)(2D))))));
}, 1, "", true))), (GetC(S1_707, "kAt", ref _ic708[232]) is var _t729 && !Truthy(_t729) ? _t729 : InvokeC(GetC(S1_707, "kAt", ref _ic708[233]), "map", ref _mc718[60], Fn((V _arrowThis727, int _argc720, V v_726, V _a723, V _a724, V _a725, V[] _rest721) => {
MC[] _mc728 = _mc;
return ((V)(ToNum(InvokeC(v_726, "toFixed", ref _mc728[59], ((V)(2D))))));
}, 1, "", true))), ((V)(ToNum(InvokeC(GetC(S1_707, "tK", ref _ic708[234]), "toFixed", ref _mc718[61], ((V)(2D)))))));
return default;
}, 2, "_sim", true)).Put("_skill", Fn((V _arrowThis737, int _argc730, V v_736, V _a733, V _a734, V _a735, V[] _rest731) => {
skill_102 = v_736;
return default;
}, 1, "_skill", true)).Put("_state", Fn((V _arrowThis744, int _argc738, V _a740, V _a741, V _a742, V _a743, V[] _rest739) => {
MC[] _mc745 = _mc;
IC[] _ic755 = _ic;
return Lit(ref _sh[55], _ln[55], ((V)(phase_96.Str)), ((V)(shot_95)), InvokeC(res_94, "slice", ref _mc745[62]), (ball_99 is var _t756 && !Truthy(_t756) ? _t756 : InvokeC(Arr(GetC(ball_99, "x", ref _ic755[235]), GetC(ball_99, "y", ref _ic755[236]), GetC(ball_99, "z", ref _ic755[237])), "map", ref _mc745[64], Fn((V _arrowThis753, int _argc746, V v_752, V _a749, V _a750, V _a751, V[] _rest747) => {
MC[] _mc754 = _mc;
return ((V)(ToNum(InvokeC(v_752, "toFixed", ref _mc754[63], ((V)(2D))))));
}, 1, "", true))), (dv_114 is var _t757 && !Truthy(_t757) ? _t757 : Lit(ref _sh[54], _ln[54], GetC(dv_114, "kind", ref _ic755[238]), GetC(dv_114, "s", ref _ic755[239]), ((V)(ToNum(InvokeC(GetC(dv_114, "x", ref _ic755[240]), "toFixed", ref _mc745[65], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(dv_114, "h", ref _ic755[241]), "toFixed", ref _mc745[66], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(dv_114, "t", ref _ic755[242]), "toFixed", ref _mc745[67], ((V)(1D)))))))));
}, 0, "_state", true)).Put("_ready", Fn((V _arrowThis764, int _argc758, V _a760, V _a761, V _a762, V _a763, V[] _rest759) => {
return ((string.Equals(phase_96.Str, "aim") && !(Truthy(aim_100))) ? V.True : V.False);
}, 0, "_ready", true)).Put("celebrate", Fn((V _self765, int _argc766, V st_772, V _a769, V _a770, V _a771, V[] _rest767) => {
MC[] _mc773 = _mc;
if (_self765.IsNullish) _self765 = GlobalV;
InvokeC(kick_76, "play", ref _mc773[68], ((V)((GeN(st_772, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self774, int _argc775, V _a777, V _a778, V _a779, V _a780, V[] _rest776) => {
MC[] _mc781 = _mc;
if (_self774.IsNullish) _self774 = GlobalV;
InvokeC(aimL_65, "remove", ref _mc781[69]);
InvokeC(ballL_61, "remove", ref _mc781[70]);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self782, int _argc783, V dt_789, V t_790, V _a787, V _a788, V[] _rest784) => {
MC[] _mc804 = _mc;
IC[] _ic800 = _ic;
double ts_791 = 0;
V KE_792 = default;
Tup s_793 = default;
double r_794 = 0;
V inG_795 = default;
V front_796 = default;
Tup g0_797 = default;
V hk_798 = default;
if (_self782.IsNullish) _self782 = GlobalV;
tNow_98 = t_790;
ts_791 = (ToNum(t_790) - ToNum(ph0_97));
if (string.Equals(phase_96.Str, "aim")) {
V pp_799 = default;
pp_799 = V.Null;
if (Truthy(aim_100)) {
pp_799 = (GetC(aim_100, "force", ref _ic800[243]) is var _t801 && Truthy(_t801) ? _t801 : Call(pullOf_130, V.Undef, Lit(ref _sh[56], _ln[56], ((V)((ToNum(GetC(aim_100, "x", ref _ic800[244])) - ToNum(GetC(aim_100, "x0", ref _ic800[245]))))), ((V)((ToNum(GetC(aim_100, "y", ref _ic800[246])) - ToNum(GetC(aim_100, "y0", ref _ic800[247]))))))));
SetC(aim_100, "p", pp_799, ref _ic800[248]);
SetC(aim_100, "S", (Truthy(pp_799) ? (Truthy(((GetC(aim_100, "S", ref _ic800[252]) is var _t802 && !Truthy(_t802) ? _t802 : (SEq(GetC(GetC(aim_100, "S", ref _ic800[253]), "k", ref _ic800[254]), GetC(pp_799, "k", ref _ic800[255])) ? V.True : V.False)) is var _t803 && !Truthy(_t803) ? _t803 : (SEq(GetC(GetC(aim_100, "S", ref _ic800[256]), "a", ref _ic800[257]), GetC(pp_799, "a", ref _ic800[258])) ? V.True : V.False))) ? GetC(aim_100, "S", ref _ic800[249]) : Call(sim_128, V.Undef, GetC(pp_799, "k", ref _ic800[250]), GetC(pp_799, "a", ref _ic800[251]))) : V.Null), ref _ic800[259]);
Call(drawPath_131, V.Undef, GetC(aim_100, "S", ref _ic800[260]));
}
wind_104 = Call(lerp_19, V.Undef, wind_104, ((V)((Truthy(pp_799) ? (0.35 + (0.65 * ToNum(GetC(pp_799, "k", ref _ic800[261])))) : 0D))), ((V)((1D - Pow(0.002, ToNum(dt_789))))));
SetC(kick_76, "wx", ((V)((ToNum(RUN0_77.Get(0)) - (0.08 * ToNum(wind_104))))), ref _ic800[262]);
SetC(kick_76, "wz", ((V)((ToNum(RUN0_77.Get(1)) - (0.1 * ToNum(wind_104))))), ref _ic800[263]);
InvokeC(kick_76, "yaw", ref _mc804[71], ((V)((160D + (6D * FdLibm.Sin((ToNum(t_790) / 900D)))))));
InvokeC(kick_76, "pose", ref _mc804[72], Lit(ref _sh[57], _ln[57], ((V)((0.1 * ToNum(wind_104)))), ((V)(((-4D) * ToNum(wind_104)))), ((V)((25D + (45D * ToNum(wind_104))))), ((V)((20D + (35D * ToNum(wind_104))))), ((V)((2D * ToNum(wind_104))))));
} else {
if (string.Equals(phase_96.Str, "run")) {
V u_805 = default;
double PL_806 = 0;
double e_807 = 0;
double ee_808 = 0;
u_805 = Call(cl_18, V.Undef, ((V)((ts_791 / RUN_93))), ((V)(0D)), ((V)(1D)));
PL_806 = 0.78;
e_807 = (LtN(u_805, PL_806) ? (ToNum(u_805) / PL_806) : 1D);
ee_808 = ((e_807 * e_807) * (1.6 - (0.6 * e_807)));
SetC(kick_76, "wx", Call(lerp_19, V.Undef, GetI(runFrom_101, 0), KICKAT_78.Get(0), ((V)(ee_808))), ref _ic800[264]);
SetC(kick_76, "wz", Call(lerp_19, V.Undef, GetI(runFrom_101, 1), KICKAT_78.Get(1), ((V)(ee_808))), ref _ic800[265]);
InvokeC(kick_76, "yaw", ref _mc804[73], Call(lerp_19, V.Undef, ((V)(150D)), ((V)(168D)), ((V)(e_807))));
if (LtN(u_805, PL_806)) {
double ph_809 = 0;
double sn_810 = 0;
double up_811 = 0;
ph_809 = ((e_807 * System.Math.PI) * 3D);
sn_810 = FdLibm.Sin(ph_809);
up_811 = System.Math.Abs(sn_810);
InvokeC(kick_76, "pose", ref _mc804[74], Lit(ref _sh[58], _ln[58], ((V)((9D + (3D * e_807)))), ((V)((0.05 - (0.1 * up_811)))), ((V)((4D * up_811))), ((V)((Max(0D, sn_810) * 7D))), ((V)((Max(0D, (-sn_810)) * 7D))), ((V)((35D - (45D * sn_810)))), ((V)((35D + (45D * sn_810)))), ((V)((4D * sn_810)))));
} else {
V v_812 = default;
v_812 = Call(SM_53, V.Undef, ((V)(((ToNum(u_805) - PL_806) / (1D - PL_806)))));
InvokeC(kick_76, "pose", ref _mc804[75], Lit(ref _sh[59], _ln[59], Call(lerp_19, V.Undef, ((V)(12D)), ((V)((-7D))), v_812), ((V)((0.1 * ToNum(v_812)))), ((V)(0D)), ((V)((10D * ToNum(v_812)))), Call(lerp_19, V.Undef, ((V)(35D)), ((V)(95D)), v_812), Call(lerp_19, V.Undef, ((V)(35D)), ((V)(55D)), v_812), ((V)(((-6D) * ToNum(v_812))))));
}
if (GeN(u_805, 1D)) {
Call(launch_144, V.Undef);
ph0_97 = t_790;
}
} else {
double kt_813 = 0;
double rk_814 = 0;
kt_813 = (ToNum(t_790) - ToNum(kickT_108));
rk_814 = (Truthy(outcome_103) ? (ToNum(t_790) - ToNum(ph0_97)) : 0D);
if ((!(Truthy(outcome_103)) || (rk_814 < 250D))) {
InvokeC(kick_76, "pose", ref _mc804[76], Call(track_21, V.Undef, Arr(Arr(((V)(0D)), Lit(ref _sh[60], _ln[60], ((V)(14D)), ((V)((-0.1))), ((V)(5D)), ((V)(12D)), ((V)(105D)), ((V)((-15D))), ((V)(7D)))), Arr(((V)(110D)), Lit(ref _sh[61], _ln[61], ((V)(10D)), ((V)((-0.04))), ((V)(7D)), ((V)(8D)), ((V)(90D)), ((V)(10D)), ((V)(5D)))), Arr(((V)(300D)), Lit(ref _sh[62], _ln[62], ((V)(4D)), ((V)(0.06)), ((V)(0D)), ((V)(1D)), ((V)(30D)), ((V)(20D)), ((V)(0D)))), Arr(((V)(520D)), Lit(ref _sh[63], _ln[63], ((V)(2D)), ((V)(0D)), ((V)(15D)), ((V)(15D))))), ((V)(kt_813))));
InvokeC(kick_76, "yaw", ref _mc804[77], Call(lerp_19, V.Undef, ((V)(168D)), ((V)(176D)), Call(cl_18, V.Undef, ((V)((kt_813 / 300D))), ((V)(0D)), ((V)(1D)))));
} else {
V tu_815 = default;
double r_816 = 0;
tu_815 = Call(SM_53, V.Undef, Call(cl_18, V.Undef, ((V)(((rk_814 - 250D) / 380D))), ((V)(0D)), ((V)(1D))));
r_816 = (rk_814 - 630D);
InvokeC(kick_76, "yaw", ref _mc804[78], Call(lerp_19, V.Undef, ((V)(176D)), ((V)(360D)), tu_815));
if ((r_816 < 0D)) {
InvokeC(kick_76, "pose", ref _mc804[79], Lit(ref _sh[64], _ln[64], ((V)((3D * FdLibm.Sin((ToNum(tu_815) * System.Math.PI))))), ((V)(20D)), ((V)(20D))));
} else {
if (SEqS(outcome_103, "goal")) {
double J_817 = 0;
double n_818 = 0;
double q_819 = 0;
double sd_820 = 0;
double up_821 = 0;
J_817 = 430D;
n_818 = System.Math.Floor((r_816 / J_817));
q_819 = ((r_816 % J_817) / J_817);
sd_820 = (NumTruthy((n_818 % 2D)) ? 1D : (-1D));
up_821 = FdLibm.Sin((q_819 * System.Math.PI));
SetC(kick_76, "wx", Add(KICKAT_78.Get(0), ((V)((ToNum(Call(lerp_19, V.Undef, ((V)((-sd_820))), ((V)(sd_820)), Call(SM_53, V.Undef, ((V)(q_819))))) * 0.16)))), ref _ic800[266]);
InvokeC(kick_76, "pose", ref _mc804[80], Lit(ref _sh[65], _ln[65], ((V)((20D * up_821))), ((V)((((q_819 < 0.12) || (q_819 > 0.88)) ? 0.12 : ((-0.08) * up_821)))), ((V)(((sd_820 * 9D) * up_821))), ((V)((118D + (12D * FdLibm.Sin((r_816 / 90D)))))), ((V)((118D - (12D * FdLibm.Sin((r_816 / 90D)))))), ((V)((4D * up_821))), ((V)((4D * up_821))), ((V)(1D)), ((V)(1D)), ((V)(0.7))));
} else {
if (!(NumTruthy(kickReact_115))) {
kickReact_115 = 1D;
InvokeC(kick_76, "play", ref _mc804[81], ((V)("sob")));
}
InvokeC(kick_76, "pose", ref _mc804[82], NewObj(0).V);
}
}
}
}
}
KE_792 = V.Null;
if (!(Truthy(dv_114))) {
kH_111 = 0D;
th_112 = ((V)(0D));
if (((!(Truthy(GetC(gk_122, "on", ref _ic800[267]))) && string.Equals(phase_96.Str, "aim")) && Ge(((V)((ToNum(t_790) - ToNum(GetC(gk_122, "at", ref _ic800[268]))))), ((System.Math.Abs((ToNum(GetC(gk_122, "to", ref _ic800[270])) - ToNum(kx_110))) < 0.01) ? GetI(GetK(GKM_118, GetC(gk_122, "i", ref _ic800[269])), 0) : ((V)(20D)))))) {
if ((System.Math.Abs((ToNum(GetC(gk_122, "to", ref _ic800[271])) - ToNum(kx_110))) < 0.01)) {
SetC(gk_122, "to", GetI(GetK(GKM_118, GetC(gk_122, "i", ref _ic800[272])), 1), ref _ic800[273]);
SetC(gk_122, "i", ((V)((ToNum(Add(GetC(gk_122, "i", ref _ic800[274]), ((V)(1D)))) % ToNum(GetLen(GKM_118))))), ref _ic800[275]);
}
Call(gkStep_123, V.Undef, t_790, ((V)(STEP_119)), ((V)(STEPMS_120)));
}
KE_792 = Call(gkPose_124, V.Undef, t_790);
kx0_113 = kx_110;
if ((string.Equals(phase_96.Str, "run") && !(Truthy(GetC(gk_122, "on", ref _ic800[276]))))) {
V h_822 = default;
double up_823 = 0;
h_822 = Call(cl_18, V.Undef, ((V)((((ts_791 - RUN_93) + 190D) / 190D))), ((V)(0D)), ((V)(1D)));
up_823 = FdLibm.Sin((ToNum(h_822) * System.Math.PI));
SetC(KE_792, "sq", ((V)(((0.1 + (0.05 * ToNum(h_822))) - (0.12 * up_823)))), ref _ic800[277]);
SetC(KE_792, "lift", ((V)((5D * up_823))), ref _ic800[278]);
SetC(KE_792, "stL", ((V)(((-OPEN_121) - (2D * ToNum(h_822))))), ref _ic800[279]);
SetC(KE_792, "stR", ((V)((OPEN_121 + (2D * ToNum(h_822))))), ref _ic800[280]);
SetC(KE_792, "footL", SetC(KE_792, "footR", ((V)((1.5 * up_823))), ref _ic800[281]), ref _ic800[282]);
SetC(KE_792, "armL", SetC(KE_792, "armR", ((V)((62D + (12D * ToNum(h_822))))), ref _ic800[283]), ref _ic800[284]);
}
} else {
if (Truthy((outcome_103 is var _t824 && !Truthy(_t824) ? _t824 : (((ToNum(t_790) - ToNum(ph0_97)) >= 1350D) ? V.True : V.False)))) {
double g_825 = 0;
V u_826 = default;
V sd_827 = default;
double g0_828 = 0;
g_825 = ((ToNum(t_790) - ToNum(ph0_97)) - 1350D);
u_826 = Call(cl_18, V.Undef, ((V)((g_825 / 480D))), ((V)(0D)), ((V)(1D)));
sd_827 = GetC(dv_114, "s", ref _ic800[285]);
if (GetC(dv_114, "up", ref _ic800[286]).IsNullish) {
SetC(dv_114, "up", kx_110, ref _ic800[287]);
InvokeC(keeper_75, "play", ref _mc804[83], ((V)("idle")));
SetC(gk_122, "on", ((V)(0D)), ref _ic800[288]);
SetC(gk_122, "to", ((V)(0D)), ref _ic800[289]);
SetC(gk_122, "n", ((V)(Max(1D, System.Math.Ceiling((System.Math.Abs(ToNum(kx_110)) / 0.4))))), ref _ic800[290]);
}
g0_828 = (Truthy(sd_827) ? 480D : 0D);
if ((g_825 < g0_828)) {
th_112 = ((V)(((ToNum(sd_827) * 88D) * (1D - ToNum(Call(SM_53, V.Undef, u_826))))));
kH_111 = (0.1 * FdLibm.Sin((ToNum(u_826) * System.Math.PI)));
kx_110 = GetC(dv_114, "up", ref _ic800[291]);
KE_792 = Lit(ref _sh[66], _ln[66], ((V)(((0.22 * FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)((ToNum(u_826) * 1.2))), ((V)(0D)), ((V)(1D)))) * System.Math.PI))) + (0.1 * ToNum(u_826))))), ((V)(((-OPEN_121) * ToNum(u_826)))), ((V)((OPEN_121 * ToNum(u_826)))), Call(lerp_19, V.Undef, ((V)(135D)), ((V)(62D)), u_826), Call(lerp_19, V.Undef, ((V)(135D)), ((V)(62D)), u_826), ((V)((5D * (1D - ToNum(u_826))))), ((V)((5D * (1D - ToNum(u_826))))));
} else {
th_112 = ((V)(0D));
kH_111 = 0D;
if (((!(Truthy(GetC(gk_122, "on", ref _ic800[292]))) && !(Truthy(Call(gkStep_123, V.Undef, t_790, ((V)(0.42)), ((V)(Min(235D, ((1310D - g0_828) / ToNum(GetC(gk_122, "n", ref _ic800[293])))))))))) && Lt(GetC(gk_122, "at", ref _ic800[294]), ph0_97))) {
SetC(gk_122, "at", t_790, ref _ic800[295]);
}
KE_792 = Call(gkPose_124, V.Undef, t_790);
}
} else {
double tt_829 = 0;
V u_830 = default;
double e_831 = 0;
V f_832 = default;
V side_833 = default;
V ld_834 = default;
tt_829 = ((ToNum(t_790) - ToNum(GetC(dv_114, "at", ref _ic800[296]))) / 1000D);
u_830 = Call(cl_18, V.Undef, ((V)(((tt_829 - ToNum(GetC(dv_114, "t0", ref _ic800[297]))) / ToNum(GetC(dv_114, "dur", ref _ic800[298]))))), ((V)(0D)), ((V)(1D)));
e_831 = (1D - Pow((1D - ToNum(u_830)), 2.4));
f_832 = Call(cl_18, V.Undef, ((V)(((tt_829 - ToNum(GetC(dv_114, "tK", ref _ic800[299]))) / 0.32))), ((V)(0D)), ((V)(1D)));
side_833 = GetC(dv_114, "s", ref _ic800[300]);
ld_834 = Call(cl_18, V.Undef, ((V)((((tt_829 - ToNum(GetC(dv_114, "t0", ref _ic800[301]))) + 0.09) / 0.09))), ((V)(0D)), ((V)(1D)));
if (Lt(((V)(tt_829)), GetC(dv_114, "t0", ref _ic800[302]))) {
KE_792 = Lit(ref _sh[67], _ln[67], ((V)((0.15 + (0.09 * ToNum(ld_834))))), ((V)(((-OPEN_121) - 2D))), ((V)((OPEN_121 + 2D))), ((V)((74D - (34D * ToNum(ld_834))))), ((V)((74D - (34D * ToNum(ld_834))))));
kx_110 = Call(lerp_19, V.Undef, kx_110, Add(kx_110, ((V)((ToNum((side_833 is var _t835 && Truthy(_t835) ? _t835 : ((V)(0D)))) * 0.04)))), ((V)((ToNum(ld_834) * 0.2))));
} else {
double land_836 = 0;
V ext_837 = default;
kx_110 = Add(Call(lerp_19, V.Undef, GetI(GetC(dv_114, "from", ref _ic800[303]), 0), GetC(dv_114, "x", ref _ic800[304]), ((V)(e_831))), ((V)(((ToNum(side_833) * 0.16) * ToNum(f_832)))));
land_836 = ((GtN(f_832, 0D) && LtN(f_832, 1D)) ? (FdLibm.Sin((ToNum(f_832) * System.Math.PI)) * 0.06) : 0D);
kH_111 = (LtN(u_830, 1D) ? (ToNum(GetC(dv_114, "h", ref _ic800[305])) * FdLibm.Sin(((e_831 * System.Math.PI) / 2D))) : (Max(0D, (ToNum(GetC(dv_114, "h", ref _ic800[306])) * (1D - (ToNum(f_832) * ToNum(f_832))))) + (GtN(f_832, 0.7) ? land_836 : 0D)));
th_112 = (Truthy(side_833) ? Add(Call(lerp_19, V.Undef, ((V)(0D)), GetC(dv_114, "t", ref _ic800[307]), ((V)(e_831))), ((V)((((ToNum(side_833) * 88D) - ToNum(GetC(dv_114, "t", ref _ic800[308]))) * ToNum(Call(SM_53, V.Undef, f_832)))))) : ((V)(0D)));
ext_837 = (Truthy(side_833) ? Lit(ref _sh[68], _ln[68], ((V)((40D + (95D * e_831)))), ((V)((40D + (95D * e_831)))), ((V)(((LtN(side_833, 0D) ? 3D : 7D) * e_831))), ((V)(((LtN(side_833, 0D) ? 7D : 3D) * e_831))), ((V)(((-0.1) * e_831))), ((V)(0D))) : Lit(ref _sh[69], _ln[69], ((V)((40D + (95D * e_831)))), ((V)((40D + (95D * e_831)))), ((V)((5D * e_831))), ((V)((5D * e_831))), ((V)(((-0.07) * e_831)))));
KE_792 = Object_assign(ext_837, ((SEqS(outcome_103, "goal") && GtN(f_832, 0.5)) ? Lit(ref _sh[70], _ln[70], ((V)(1D)), ((V)(0.6))) : ((SEqS(outcome_103, "miss") && GtN(f_832, 0.6)) ? Lit(ref _sh[71], _ln[71], ((V)(1D)), ((V)(0.8))) : Lit(ref _sh[72], _ln[72], ((V)(e_831)), ((V)(e_831))))));
}
if (((Gt(((V)(tt_829)), GetC(dv_114, "t0", ref _ic800[309])) && Lt(((V)(tt_829)), Add(GetC(dv_114, "tK", ref _ic800[310]), ((V)(0.1))))) && Gt(t_790, dropAt_109))) {
double hp_838 = 0;
dropAt_109 = Add(t_790, ((V)(110D)));
hp_838 = (ToNum(GetC(keeper_75, "y", ref _ic800[311])) - (ToNum(GetC(keeper_75, "size", ref _ic800[312])) * 0.8));
Invoke(ctx_39, "burst", Add(GetC(keeper_75, "x", ref _ic800[313]), ((V)((((ToNum(InvokeC(GV("Math", ref _ic800[314]), "random", ref _mc804[84])) - 0.5) * ToNum(GetC(keeper_75, "size", ref _ic800[315]))) * 0.5)))), ((V)(hp_838)), ((V)("drop")), ((V)(1D)), Lit(ref _sh[73], _ln[73], ((V)(50D)), ((V)(0.5)), fxG_64));
}
}
}
InvokeC(keeper_75, "pose", ref _mc804[85], KE_792);
Call(place_125, V.Undef);
if (Truthy((GetC(ball_99, "S", ref _ic800[316]) is var _t839 && !Truthy(_t839) ? _t839 : (!(Truthy(GetC(ball_99, "live", ref _ic800[317]))) ? V.True : V.False)))) {
double tt_840 = 0;
Tup p_841 = default;
V touch_842 = default;
tt_840 = ((ToNum(t_790) - ToNum(GetC(ball_99, "tl", ref _ic800[318]))) / 1000D);
p_841 = CallT(posAt_129, V.Undef, GetC(ball_99, "S", ref _ic800[319]), ((V)(tt_840)));
SetC(ball_99, "x", p_841.Get(0), ref _ic800[320]);
SetC(ball_99, "y", p_841.Get(1), ref _ic800[321]);
SetC(ball_99, "z", p_841.Get(2), ref _ic800[322]);
SetC(ball_99, "spin", ((V)((tt_840 * 16D))), ref _ic800[323]);
touch_842 = (dv_114 is var _t843 && !Truthy(_t843) ? _t843 : (((SEqS(GetC(dv_114, "kind", ref _ic800[324]), "save") || SEqS(GetC(dv_114, "kind", ref _ic800[325]), "tip")) || SEqS(GetC(dv_114, "kind", ref _ic800[326]), "block")) ? V.True : V.False));
if (Truthy((touch_842 is var _t844 && !Truthy(_t844) ? _t844 : (!(Truthy(outcome_103)) ? V.True : V.False)))) {
double lead_845 = 0;
lead_845 = (ToNum(GetC(dv_114, "tK", ref _ic800[327])) - tt_840);
if ((lead_845 < 0.07)) {
Tup sn_846 = default;
V w_847 = default;
if (!(Truthy(GetC(ball_99, "snap", ref _ic800[328])))) {
SetC(ball_99, "snap", Call(rigPaw_142, V.Undef, (SEqS(GetC(dv_114, "kind", ref _ic800[330]), "block") ? ((V)(0D)) : GetC(dv_114, "s", ref _ic800[329]))), ref _ic800[331]);
}
sn_846 = CallT(rigPaw_142, V.Undef, (SEqS(GetC(dv_114, "kind", ref _ic800[333]), "block") ? ((V)(0D)) : GetC(dv_114, "s", ref _ic800[332])));
w_847 = Call(SM_53, V.Undef, ((V)((1D - (Max(0D, lead_845) / 0.07)))));
SetC(ball_99, "x", Call(lerp_19, V.Undef, GetC(ball_99, "x", ref _ic800[334]), sn_846.Get(0), w_847), ref _ic800[335]);
SetC(ball_99, "y", Call(lerp_19, V.Undef, GetC(ball_99, "y", ref _ic800[336]), sn_846.Get(1), w_847), ref _ic800[337]);
}
if (Ge(((V)(tt_840)), GetC(dv_114, "tK", ref _ic800[338]))) {
V bz_848 = default;
Tup s_849 = default;
bz_848 = GetC(ball_99, "z", ref _ic800[339]);
SetC(ball_99, "live", ((V)(1D)), ref _ic800[340]);
SetC(ball_99, "z", ((V)((KZ_52 - 0.02))), ref _ic800[341]);
SetC(ball_99, "vz", ((V)(((-2.2) - ToNum(InvokeC(GV("Math", ref _ic800[342]), "random", ref _mc804[86]))))), ref _ic800[343]);
SetC(ball_99, "vx", ((V)((ToNum((GetC(dv_114, "s", ref _ic800[344]) is var _t850 && Truthy(_t850) ? _t850 : ((V)((LtN(InvokeC(GV("Math", ref _ic800[345]), "random", ref _mc804[87]), 0.5) ? (-1D) : 1D))))) * ToNum(Add(((V)(1.6)), InvokeC(GV("Math", ref _ic800[346]), "random", ref _mc804[88])))))), ref _ic800[347]);
SetC(ball_99, "vy", ((V)((SEqS(GetC(dv_114, "kind", ref _ic800[348]), "tip") ? 3.2 : 2.2))), ref _ic800[349]);
SetC(ball_99, "st", ((V)("out")), ref _ic800[350]);
Call(settle_145, V.Undef, (false ? V.True : V.False), ((V)("Saved!")), ((V)("#8fe0ff")));
InvokeC(SFX_22, "thud", ref _mc804[89]);
s_849 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic800[351]), GetC(ball_99, "y", ref _ic800[352]), GetC(ball_99, "z", ref _ic800[353]));
Invoke(ctx_39, "burst", s_849.Get(0), s_849.Get(1), ((V)("star")), ((V)(7D)), Lit(ref _sh[74], _ln[74], ((V)(120D)), ((V)(0.4)), fxG_64, ((V)("#ffffff"))));
}
}
while (((!(Truthy(GetC(ball_99, "live", ref _ic800[354]))) && Lt(GetC(ball_99, "fired", ref _ic800[355]), GetLen(GetC(GetC(ball_99, "S", ref _ic800[356]), "ev", ref _ic800[357])))) && LeN(GetI(GetK(GetC(GetC(ball_99, "S", ref _ic800[358]), "ev", ref _ic800[359]), GetC(ball_99, "fired", ref _ic800[360])), 0), tt_840))) {
V e_851 = default;
e_851 = GetI(GetIdx(GetC(GetC(ball_99, "S", ref _ic800[361]), "ev", ref _ic800[362]), IncM(ball_99, "fired", 1D, false)), 1);
if (SEqS(e_851, "goal")) {
SetC(ball_99, "st", ((V)("net")), ref _ic800[363]);
bulge_71 = Lit(ref _sh[75], _ln[75], GetC(ball_99, "x", ref _ic800[364]), GetC(ball_99, "y", ref _ic800[365]), ((V)(1D)), t_790);
InvokeC(SFX_22, "swish", ref _mc804[90]);
Call(settle_145, V.Undef, (true ? V.True : V.False));
} else {
if ((SEqS(e_851, "post") || SEqS(e_851, "bar"))) {
SetC(ball_99, "st", ((V)("out")), ref _ic800[366]);
InvokeC(SFX_22, "clang", ref _mc804[91]);
Call(settle_145, V.Undef, (false ? V.True : V.False), ((V)((SEqS(e_851, "bar") ? "Off the bar!" : "Off the post!"))));
} else {
if ((SEqS(e_851, "wide") || SEqS(e_851, "over"))) {
SetC(ball_99, "st", ((V)("out")), ref _ic800[367]);
Call(settle_145, V.Undef, (false ? V.True : V.False), ((V)((SEqS(e_851, "over") ? "Over the bar!" : "Wide!"))));
} else {
if ((SEqS(e_851, "bounce") && Gt(t_790, quietAt_106))) {
InvokeC(SFX_22, "thud", ref _mc804[92]);
quietAt_106 = Add(t_790, ((V)(150D)));
}
}
}
}
}
} else {
if (Truthy(GetC(ball_99, "live", ref _ic800[368]))) {
double n_852 = 0;
n_852 = 3D;
{
double i_853 = 0;
i_853 = 0D;
while (true) {
if (!((i_853 < n_852))) break;
Call(stepB_127, V.Undef, ball_99, ((V)((ToNum(dt_789) / n_852))), ((V)(0D)), V.Null);
i_853++;
}
}
OpSetC(ball_99, "spin", 0, ((V)((ToNum(dt_789) * 14D))), ref _ic800[369]);
}
}
Call(drawNet_72, V.Undef, t_790);
s_793 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic800[370]), GetC(ball_99, "y", ref _ic800[371]), GetC(ball_99, "z", ref _ic800[372]));
r_794 = ((BR_50 * ToNum(s_793.Get(2))) * BALLK_132);
inG_795 = (GtN(GetC(ball_99, "z", ref _ic800[373]), (GZ_47 - 0.02)) ? V.True : V.False);
front_796 = (LtN(GetC(ball_99, "z", ref _ic800[374]), (KZ_52 - 0.02)) ? V.True : V.False);
if (Truthy(inG_795)) {
if (!SEq(GetC(bG_88, "parentNode", ref _ic800[375]), ballSlotBack_60)) {
InvokeC(ballSlotBack_60, "appendChild", ref _mc804[93], bG_88);
}
} else {
if (!SEq(GetC(bG_88, "parentNode", ref _ic800[376]), ballSlot_63)) {
InvokeC(ballSlot_63, "appendChild", ref _mc804[94], bG_88);
}
}
SetC(GetC(ballL_61, "style", ref _ic800[377]), "zIndex", ((V)((Truthy(front_796) ? 2D : 0D))), ref _ic800[378]);
InvokeC(bG_88, "setAttribute", ref _mc804[96], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, s_793.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_793.Get(1))).S(") scale(").V(InvokeC(((V)((r_794 / 10D))), "toFixed", ref _mc804[95], ((V)(3D)))).S(")").End())));
InvokeC(bRot_89, "setAttribute", ref _mc804[97], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)(((ToNum(GetC(ball_99, "spin", ref _ic800[379])) * 57.3) % 360D))))).S(")").End())));
g0_797 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic800[380]), ((V)(0D)), GetC(ball_99, "z", ref _ic800[381]));
hk_798 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(ball_99, "y", ref _ic800[382])) / 2.5)))), ((V)(0.3)), ((V)(1D)));
InvokeC(bShadow_82, "setAttribute", ref _mc804[98], ((V)("cx")), Call(r2_20, V.Undef, g0_797.Get(0)));
InvokeC(bShadow_82, "setAttribute", ref _mc804[99], ((V)("cy")), Call(r2_20, V.Undef, g0_797.Get(1)));
InvokeC(bShadow_82, "setAttribute", ref _mc804[100], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((((BR_50 * BALLK_132) * ToNum(g0_797.Get(2))) * 1.2) * ToNum(hk_798))))));
InvokeC(bShadow_82, "setAttribute", ref _mc804[101], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((((BR_50 * BALLK_132) * ToNum(g0_797.Get(2))) * 0.35) * ToNum(hk_798))))));
if (Truthy(((GetC(ball_99, "S", ref _ic800[383]) is var _t855 && !Truthy(_t855) ? _t855 : (!(Truthy(inG_795)) ? V.True : V.False)) is var _t856 && !Truthy(_t856) ? _t856 : (((ToNum(t_790) - ToNum(GetC(ball_99, "tl", ref _ic800[384]))) < 1400D) ? V.True : V.False)))) {
PushC(trail_107, ref _mc804[102], Arr(s_793.Get(0), s_793.Get(1), ((V)(r_794)), t_790));
}
trail_107 = InvokeC(trail_107, "filter", ref _mc804[103], Fn((V _arrowThis864, int _argc857, V q_863, V _a860, V _a861, V _a862, V[] _rest858) => {
return (((ToNum(t_790) - ToNum(GetI(q_863, 3))) < 170D) ? V.True : V.False);
}, 1, "", true));
SetC(trailG_62, "innerHTML", ((V)("")), ref _ic800[385]);
if (GtN(GetLen(trail_107), 1D)) {
JsStrBuf d_865 = null;
V rr_866 = default;
d_865 = new JsStrBuf("");
InvokeC(trail_107, "forEach", ref _mc804[104], Fn((V _arrowThis875, int _argc867, V q_873, V i_874, V _a871, V _a872, V[] _rest868) => {
d_865.S((Truthy(i_874) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(q_873, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(q_873, 1)));
return default;
}, 2, "", true));
rr_866 = GetI(GetIdx(trail_107, (ToNum(GetLen(trail_107)) - 1D)), 2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[76], _ln[76], ((V)(d_865.Str)), ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((ToNum(rr_866) * 1.5)))), ((V)("round")), ((V)("round")), ((V)(0.35))), trailG_62);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[77], _ln[77], ((V)(d_865.Str)), ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((ToNum(rr_866) * 0.6)))), ((V)("round")), ((V)(0.6))), trailG_62);
}
if ((string.Equals(phase_96.Str, "after") && (ts_791 > 2700D))) {
shot_95++;
if ((!GetC(ctx_39, "heartsLeft", ref _ic800[386]).IsNullish && LeN(GetC(ctx_39, "heartsLeft", ref _ic800[387]), 0D))) {
V g_876 = default;
phase_96.Set("done");
g_876 = GetLen(InvokeC(res_94, "filter", ref _mc804[105], GV("Boolean", ref _ic800[388])));
InvokeC(ctx_39, "finish", ref _mc804[106], Lit(ref _sh[78], _ln[78], ((V)(JsStrBuf.Begin().V(g_876).S((SEqN(g_876, 1D) ? " goal" : " goals")).S(" vs ").V(kpName_74).End()))));
} else {
Call(resetShot_126, V.Undef);
}
}
return default;
}, 2, "update", false)).V;
Call(resetShot_126, V.Undef);
Call(place_125, V.Undef);
Call(drawNet_72, V.Undef, ((V)(0D)));
return api_147;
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
