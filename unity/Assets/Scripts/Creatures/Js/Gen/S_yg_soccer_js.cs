// yg-soccer.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_soccer_js
    {
        static System.Text.RegularExpressions.Regex RX0;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("#l(sg|hg)", "");
_ic = NewIC(429);
_mc = NewMC(121);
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
MC[] _mc998 = _mc;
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
InvokeC(YG_16, "add", ref _mc998[120], NewObj(12).Put("id", ((V)("soccer"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Penalty Kick"))).Put("item", ((V)("Soccer Goal"))).Put("color", ((V)("#5cc2ff"))).Put("icon", ICON_23).Put("stars", Arr(((V)(250D)), ((V)(450D)), ((V)(700D)))).Put("coinK", ((V)(0.06))).Put("hint", ((V)("Pull back to aim \u00b7 the dots show the shot \u00b7 let go to kick"))).Put("how", Arr(((V)("Pull back from anywhere, like a slingshot. Farther = higher (too far flies over the bar); to the side = aim the other way.")), ((V)("The dotted path shows where the ball will go. Let go and your creature runs up and kicks, but the keeper can still save it!")), ((V)("You have 3 hearts: a save or a miss costs one. A goal is 2 coins, in a corner or up high 4.")))).Put("make", Fn((V _self32, int _argc33, V ctx_39, V _a36, V _a37, V _a38, V[] _rest34) => {
MC[] _mc578 = _mc;
IC[] _ic566 = _ic;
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
V kH_111 = default;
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
V LX_125 = default;
V sides_126 = default;
V lieH_127 = default;
V place_128 = default;
V resetShot_129 = default;
V stepB_130 = default;
V sim_131 = default;
V posAt_132 = default;
V pullOf_133 = default;
V drawPath_134 = default;
double BALLK_135 = 0;
double D2R_136 = 0;
double PIV_137 = 0;
double REACH_138 = 0;
V pivOf_139 = default;
V pawOf_140 = default;
V segD_141 = default;
V clear_142 = default;
V reachFor_143 = default;
V plan_144 = default;
V rigPaw_145 = default;
V release_146 = default;
V launch_147 = default;
V settle_148 = default;
V kickKey_149 = default;
V api_150 = default;
if (_self32.IsNullish) _self32 = GlobalV;
drawNet_72 = Fn((V _self151, int _argc152, V t_158, V _a155, V _a156, V _a157, V[] _rest153) => {
MC[] _mc206 = _mc;
IC[] _ic163 = _ic;
double k_159 = 0;
V pt_160 = default;
JsStrBuf d_161 = null;
V fb_162 = default;
if (_self151.IsNullish) _self151 = GlobalV;
SetC(netG_57, "innerHTML", ((V)("")), ref _ic163[5]);
k_159 = ((ToNum(GetC(bulge_71, "a", ref _ic163[6])) * FdLibm.Exp(((-(ToNum(t_158) - ToNum(GetC(bulge_71, "t", ref _ic163[7])))) / 420D))) * (1D + (0.2 * FdLibm.Sin(((ToNum(t_158) - ToNum(GetC(bulge_71, "t", ref _ic163[8]))) / 60D)))));
pt_160 = Fn((V _arrowThis172, int _argc164, V x_170, V y_171, V _a168, V _a169, V[] _rest165) => {
IC[] _ic176 = _ic;
double back_173 = 0;
double d_174 = 0;
double push_175 = 0;
back_173 = (ND_70 * (1D - ((ToNum(y_171) / GH_49) * 0.55)));
d_174 = Hypot((ToNum(x_170) - ToNum(GetC(bulge_71, "x", ref _ic176[9]))), (ToNum(y_171) - ToNum(GetC(bulge_71, "y", ref _ic176[10]))));
push_175 = ((k_159 * FdLibm.Exp((((-d_174) * d_174) / 0.3))) * 0.6);
return Call(P_45, V.Undef, x_170, y_171, ((V)(((GZ_47 + back_173) + push_175))));
return default;
}, 2, "", true);
d_161 = JsStrBuf.Local("");
{
double i_177 = 0;
i_177 = 0D;
while (true) {
if (!((i_177 <= NX_68))) break;
double x_179 = 0;
x_179 = ((-GW_48) + (((2D * GW_48) * i_177) / NX_68));
{
double j_180 = 0;
j_180 = 0D;
while (true) {
if (!((j_180 <= NY_69))) break;
double y_182 = 0;
Tup s_183 = default;
y_182 = ((GH_49 * j_180) / NY_69);
s_183 = CallT(pt_160, V.Undef, ((V)(x_179)), ((V)(y_182)));
d_161.S((NumTruthy(j_180) ? "L" : "M")).V(Call(r2_20, V.Undef, s_183.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_183.Get(1)));
j_180++;
}
}
i_177++;
}
}
{
double j_184 = 0;
j_184 = 0D;
while (true) {
if (!((j_184 <= NY_69))) break;
double y_186 = 0;
y_186 = ((GH_49 * j_184) / NY_69);
{
double i_187 = 0;
i_187 = 0D;
while (true) {
if (!((i_187 <= NX_68))) break;
double x_189 = 0;
Tup s_190 = default;
x_189 = ((-GW_48) + (((2D * GW_48) * i_187) / NX_68));
s_190 = CallT(pt_160, V.Undef, ((V)(x_189)), ((V)(y_186)));
d_161.S((NumTruthy(i_187) ? "L" : "M")).V(Call(r2_20, V.Undef, s_190.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_190.Get(1)));
i_187++;
}
}
j_184++;
}
}
{
double j_191 = 0;
j_191 = 0D;
while (true) {
if (!((j_191 <= NY_69))) break;
double y_193 = 0;
Tup a_194 = default;
Tup b_195 = default;
Tup c_196 = default;
Tup e_197 = default;
y_193 = ((GH_49 * j_191) / NY_69);
a_194 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(y_193)), ((V)(GZ_47)));
b_195 = CallT(pt_160, V.Undef, ((V)((-GW_48))), ((V)(y_193)));
c_196 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(y_193)), ((V)(GZ_47)));
e_197 = CallT(pt_160, V.Undef, ((V)(GW_48)), ((V)(y_193)));
d_161.S("M").V(Call(r2_20, V.Undef, a_194.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_194.Get(1))).S("L").V(Call(r2_20, V.Undef, b_195.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_195.Get(1))).S("M").V(Call(r2_20, V.Undef, c_196.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_196.Get(1))).S("L").V(Call(r2_20, V.Undef, e_197.Get(0))).S(" ").V(Call(r2_20, V.Undef, e_197.Get(1)));
j_191++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[0], _ln[0], ((V)(d_161.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.75))), netG_57);
fb_162 = Arr(Call(P_45, V.Undef, ((V)((-GW_48))), ((V)(0D)), ((V)((GZ_47 + ND_70)))), Call(P_45, V.Undef, ((V)((-GW_48))), ((V)((GH_49 * 0.95))), ((V)((GZ_47 + (ND_70 * 0.48))))), Call(P_45, V.Undef, ((V)(GW_48)), ((V)((GH_49 * 0.95))), ((V)((GZ_47 + (ND_70 * 0.48))))), Call(P_45, V.Undef, ((V)(GW_48)), ((V)(0D)), ((V)((GZ_47 + ND_70)))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(fb_162, "map", ref _mc206[0], Fn((V _arrowThis205, int _argc198, V s_204, V _a201, V _a202, V _a203, V[] _rest199) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(s_204, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(s_204, 1))).End()));
}, 1, "", true)), "join", ref _mc206[1], ((V)("L")))).End())), ((V)("none")), ((V)("#dfe6ee")), ((V)(2.6))), netG_57);
return default;
}, 1, "drawNet", false);
drawDots_117 = Fn((V _self207, int _argc208, V _a210, V _a211, V _a212, V _a213, V[] _rest209) => {
MC[] _mc218 = _mc;
IC[] _ic214 = _ic;
if (_self207.IsNullish) _self207 = GlobalV;
SetC(dotsEl_116, "innerHTML", ((V)("")), ref _ic214[11]);
{
double i_215 = 0;
i_215 = 0D;
while (true) {
if (!((i_215 < 5D))) break;
V s_217 = default;
s_217 = InvokeC(GV("document", ref _ic214[12]), "createElement", ref _mc218[2], ((V)("span")));
SetC(s_217, "textContent", ((V)((GetIdx(res_94, i_215).IsNullish ? "\u25cb" : (Truthy(GetIdx(res_94, i_215)) ? "\u25cf" : "\u2715")))), ref _ic214[13]);
SetC(GetC(s_217, "style", ref _ic214[14]), "color", ((V)((GetIdx(res_94, i_215).IsNullish ? "#b9a8d6" : (Truthy(GetIdx(res_94, i_215)) ? "#2fb24a" : "#e8483c")))), ref _ic214[15]);
InvokeC(dotsEl_116, "appendChild", ref _mc218[3], s_217);
i_215++;
}
}
return default;
}, 0, "drawDots", false);
gkStep_123 = Fn((V _self219, int _argc220, V t_226, V s_227, V ms_228, V _a225, V[] _rest221) => {
IC[] _ic230 = _ic;
double d_229 = 0;
if (_self219.IsNullish) _self219 = GlobalV;
d_229 = (ToNum(GetC(gk_122, "to", ref _ic230[16])) - ToNum(kx_110));
if ((System.Math.Abs(d_229) < 0.01)) {
return (false ? V.True : V.False);
}
SetC(gk_122, "on", ((V)(1D)), ref _ic230[17]);
SetC(gk_122, "at", t_226, ref _ic230[18]);
SetC(gk_122, "x0", kx_110, ref _ic230[19]);
SetC(gk_122, "x1", Add(kx_110, ((V)(((System.Math.Abs(d_229) < (ToNum(s_227) * 1.2)) ? d_229 : (Sign(d_229) * ToNum(s_227)))))), ref _ic230[20]);
SetC(gk_122, "ms", ms_228, ref _ic230[21]);
return (true ? V.True : V.False);
return default;
}, 3, "gkStep", false);
gkPose_124 = Fn((V _self231, int _argc232, V t_238, V _a235, V _a236, V _a237, V[] _rest233) => {
IC[] _ic242 = _ic;
double n_239 = 0;
double o_240 = 0;
double up_241 = 0;
if (_self231.IsNullish) _self231 = GlobalV;
n_239 = (ToNum(t_238) - ToNum(GetC(gk_122, "at", ref _ic242[22])));
if (Truthy(GetC(gk_122, "on", ref _ic242[23]))) {
V u_243 = default;
double d_244 = 0;
double a_245 = 0;
double b_246 = 0;
V far_247 = default;
double m_248 = 0;
double w_249 = 0;
V ld_250 = default;
V cs_251 = default;
u_243 = Call(cl_18, V.Undef, ((V)((n_239 / ToNum(GetC(gk_122, "ms", ref _ic242[24]))))), ((V)(0D)), ((V)(1D)));
d_244 = (Lt(GetC(gk_122, "x1", ref _ic242[25]), GetC(gk_122, "x0", ref _ic242[26])) ? (-1D) : 1D);
a_245 = Max(0D, FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)((ToNum(u_243) / 0.58))), ((V)(0D)), ((V)(1D)))) * System.Math.PI)));
b_246 = Max(0D, FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(u_243) - 0.42) / 0.58))), ((V)(0D)), ((V)(1D)))) * System.Math.PI)));
far_247 = Call(cl_18, V.Undef, ((V)((System.Math.Abs((ToNum(GetC(gk_122, "x1", ref _ic242[27])) - ToNum(GetC(gk_122, "x0", ref _ic242[28])))) / STEP_119))), ((V)(0D)), ((V)(1.2)));
m_248 = FdLibm.Sin((ToNum(u_243) * System.Math.PI));
w_249 = (((ToNum(GetC(gk_122, "x1", ref _ic242[29])) - ToNum(GetC(gk_122, "x0", ref _ic242[30]))) / 1.15) * 100D);
ld_250 = Call(cl_18, V.Undef, ((V)((w_249 * (ToNum(Call(SM_53, V.Undef, Call(cl_18, V.Undef, ((V)((ToNum(u_243) / 0.58))), ((V)(0D)), ((V)(1D))))) - ToNum(u_243))))), ((V)((-3.5))), ((V)(3.5)));
cs_251 = Call(cl_18, V.Undef, ((V)((w_249 * (ToNum(Call(SM_53, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(u_243) - 0.42) / 0.58))), ((V)(0D)), ((V)(1D))))) - ToNum(u_243))))), ((V)((-3.5))), ((V)(3.5)));
kx_110 = Call(lerp_19, V.Undef, GetC(gk_122, "x0", ref _ic242[31]), GetC(gk_122, "x1", ref _ic242[32]), u_243);
if (GeN(u_243, 1D)) {
SetC(gk_122, "on", ((V)(0D)), ref _ic242[33]);
}
return Lit(ref _sh[2], _ln[2], ((V)((0.05 + (0.05 * m_248)))), ((V)(((1.2 * m_248) * ToNum(far_247)))), ((V)((((d_244 * 2.4) * m_248) * ToNum(far_247)))), ((V)((((d_244 * 2.2) * (b_246 - a_245)) * ToNum(far_247)))), ((V)(((4D * ToNum(far_247)) * ((d_244 < 0D) ? a_245 : b_246)))), ((V)(((4D * ToNum(far_247)) * ((d_244 < 0D) ? b_246 : a_245)))), Add(((V)((-OPEN_121))), ((d_244 < 0D) ? ld_250 : cs_251)), Add(((V)(OPEN_121)), ((d_244 < 0D) ? cs_251 : ld_250)), ((V)((64D + (((d_244 < 0D) ? 10D : (-6D)) * m_248)))), ((V)((64D + (((d_244 < 0D) ? (-6D) : 10D) * m_248)))));
}
o_240 = FdLibm.Sin(((n_239 / 250D) * System.Math.PI));
up_241 = Max(0D, o_240);
return Lit(ref _sh[3], _ln[3], ((V)((0.1 - (0.07 * up_241)))), ((V)((2D * up_241))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-OPEN_121))), ((V)(OPEN_121)), ((V)((62D + (5D * up_241)))), ((V)((62D + (5D * up_241)))));
return default;
}, 1, "gkPose", false);
sides_126 = Fn((V _self252, int _argc253, V _a255, V _a256, V _a257, V _a258, V[] _rest254) => {
MC[] _mc288 = _mc;
IC[] _ic267 = _ic;
V I_259 = default;
V g_260 = default;
double a_261 = 0;
double b_262 = 0;
double ea_263 = 0;
double eb_264 = 0;
V arms_265 = default;
V ears_266 = default;
if (_self252.IsNullish) _self252 = GlobalV;
I_259 = GetC(keeper_75, "I", ref _ic267[34]);
g_260 = (I_259 is var _t268 && !Truthy(_t268) ? _t268 : (Truthy(GetC(I_259, "generic", ref _ic267[37])) ? GetC(I_259, "art", ref _ic267[35]) : GetC(I_259, "root", ref _ic267[36])));
if (!(Truthy(g_260))) {
return default;
}
a_261 = 99D;
b_262 = (-99D);
ea_263 = 99D;
eb_264 = (-99D);
arms_265 = (Truthy(GetC(I_259, "generic", ref _ic267[47])) ? InvokeC(InvokeC((GetC(I_259, "items", ref _ic267[41]) is var _t287 && Truthy(_t287) ? _t287 : Arr()), "filter", ref _mc288[4], Fn((V _arrowThis285, int _argc278, V q_284, V _a281, V _a282, V _a283, V[] _rest279) => {
IC[] _ic286 = _ic;
return ((SEqS(GetC(q_284, "role", ref _ic286[39]), "arm") || SEqS(GetC(q_284, "role", ref _ic286[40]), "hand")) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc288[5], Fn((V _arrowThis276, int _argc269, V q_275, V _a272, V _a273, V _a274, V[] _rest270) => {
IC[] _ic277 = _ic;
return GetC(q_275, "e", ref _ic277[38]);
}, 1, "", true)) : (Truthy(GetC(I_259, "pg", ref _ic267[46])) ? Arr(GetC(GetC(I_259, "pg", ref _ic267[42]), "armL", ref _ic267[43]), GetC(GetC(I_259, "pg", ref _ic267[44]), "armR", ref _ic267[45])) : Arr()));
ears_266 = (Truthy(GetC(I_259, "generic", ref _ic267[57])) ? InvokeC(InvokeC((GetC(I_259, "items", ref _ic267[51]) is var _t307 && Truthy(_t307) ? _t307 : Arr()), "filter", ref _mc288[6], Fn((V _arrowThis305, int _argc298, V q_304, V _a301, V _a302, V _a303, V[] _rest299) => {
IC[] _ic306 = _ic;
return ((SEqS(GetC(q_304, "role", ref _ic306[49]), "earP") || SEqS(GetC(q_304, "role", ref _ic306[50]), "earF")) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc288[7], Fn((V _arrowThis296, int _argc289, V q_295, V _a292, V _a293, V _a294, V[] _rest290) => {
IC[] _ic297 = _ic;
return GetC(q_295, "e", ref _ic297[48]);
}, 1, "", true)) : (Truthy(GetC(I_259, "pg", ref _ic267[56])) ? Arr(GetC(GetC(I_259, "pg", ref _ic267[52]), "earL", ref _ic267[53]), GetC(GetC(I_259, "pg", ref _ic267[54]), "earR", ref _ic267[55])) : Arr()));
Call(Named(walk_331 => Fn((V _self308, int _argc309, V e_315, V er_316, V _a313, V _a314, V[] _rest310) => {
MC[] _mc322 = _mc;
IC[] _ic324 = _ic;
V st_317 = default;
V op_318 = default;
V n_319 = default;
V fl_320 = default;
V q_321 = default;
if (_self308.IsNullish) _self308 = GlobalV;
er_316 = (er_316 is var _t323 && Truthy(_t323) ? _t323 : (GeN(InvokeC(ears_266, "indexOf", ref _mc322[8], e_315), 0D) ? V.True : V.False));
st_317 = (GetC(e_315, "style", ref _ic324[58]) is var _t325 && !Truthy(_t325) ? _t325 : GetC(GetC(e_315, "style", ref _ic324[59]), "display", ref _ic324[60]));
op_318 = InvokeC(e_315, "getAttribute", ref _mc322[9], ((V)("opacity")));
if (Truthy(((((GeN(InvokeC(arms_265, "indexOf", ref _mc322[10], e_315), 0D) || SEqS(st_317, "none")) || ((!op_318.IsNullish && !SEqS(op_318, "")) && (ToNum(op_318) < 0.3))) ? V.True : V.False) is var _t326 && Truthy(_t326) ? _t326 : InvokeC(e_315, "getAttribute", ref _mc322[11], ((V)("clip-path")))))) {
return default;
}
n_319 = InvokeC((GetC(e_315, "tagName", ref _ic324[61]) is var _t327 && Truthy(_t327) ? _t327 : ((V)(""))), "toLowerCase", ref _mc322[12]);
if ((((SEqS(n_319, "defs") || SEqS(n_319, "clippath")) || SEqS(n_319, "mask")) || SEqS(n_319, "filter"))) {
return default;
}
if (SEqS(n_319, "g")) {
V c_328 = default;
c_328 = GetC(e_315, "children", ref _ic324[62]);
{
double i_329 = 0;
i_329 = 0D;
while (true) {
if (!(Lt(((V)(i_329)), GetLen(c_328)))) break;
Call(walk_331.v, V.Undef, GetIdx(c_328, i_329), er_316);
i_329++;
}
}
return default;
}
fl_320 = (InvokeC(e_315, "getAttribute", ref _mc322[13], ((V)("fill"))) is var _t332 && Truthy(_t332) ? _t332 : ((V)("")));
if (Truthy((((SEqS(fl_320, "none") ? V.True : V.False) is var _t333 && Truthy(_t333) ? _t333 : InvokeC(NewRegExp(RX0, "#l(sg|hg)", ""), "test", ref _mc322[14], fl_320)) is var _t334 && Truthy(_t334) ? _t334 : ((SEqS(n_319, "path") && !(Truthy(InvokeC(e_315, "getAttribute", ref _mc322[15], ((V)("d")))))) ? V.True : V.False)))) {
return default;
}
q_321 = V.Null;
try {
q_321 = InvokeC(e_315, "getBBox", ref _mc322[16]);
} catch (System.Exception _ex335) {
V x_336 = default;
x_336 = Caught(_ex335);
return default;
}
if ((!(GtN(GetC(q_321, "width", ref _ic324[63]), 0.5)) || !(GtN(GetC(q_321, "height", ref _ic324[64]), 5D)))) {
return default;
}
if (Truthy(er_316)) {
ea_263 = Min(ea_263, ToNum(GetC(q_321, "x", ref _ic324[65])));
eb_264 = Max(eb_264, ToNum(Add(GetC(q_321, "x", ref _ic324[66]), GetC(q_321, "width", ref _ic324[67]))));
} else {
a_261 = Min(a_261, ToNum(GetC(q_321, "x", ref _ic324[68])));
b_262 = Max(b_262, ToNum(Add(GetC(q_321, "x", ref _ic324[69]), GetC(q_321, "width", ref _ic324[70]))));
}
return default;
}, 2, "walk", false)), V.Undef, g_260, (false ? V.True : V.False));
if ((((b_262 - a_261) > 15D) && ((b_262 - a_261) < 130D))) {
LX_125 = Arr(((V)((50D - Max(Min(a_261, ea_263), (a_261 - 3D))))), ((V)((Min(Max(b_262, eb_264), (b_262 + 3D)) - 50D))));
}
return default;
}, 0, "sides", false);
place_128 = Fn((V _self337, int _argc338, V _a340, V _a341, V _a342, V _a343, V[] _rest339) => {
MC[] _mc346 = _mc;
IC[] _ic347 = _ic;
Tup k_344 = default;
Tup kk_345 = default;
if (_self337.IsNullish) _self337 = GlobalV;
k_344 = CallT(P_45, V.Undef, kx_110, ((V)(0D)), ((V)(KZ_52)));
InvokeC(keeper_75, "set", ref _mc346[17], k_344.Get(0), ((V)((ToNum(k_344.Get(1)) - (ToNum(kH_111) * ToNum(k_344.Get(2)))))), ((V)((1.15 * ToNum(k_344.Get(2))))));
InvokeC(keeper_75, "rot", ref _mc346[18], th_112, ((V)(50D)), ((V)(55D)));
InvokeC(keeper_75, "depth", ref _mc346[19], ((V)(1D)));
InvokeC(kShadow_80, "setAttribute", ref _mc346[20], ((V)("cx")), Call(r2_20, V.Undef, k_344.Get(0)));
InvokeC(kShadow_80, "setAttribute", ref _mc346[21], ((V)("cy")), Call(r2_20, V.Undef, k_344.Get(1)));
InvokeC(kShadow_80, "setAttribute", ref _mc346[22], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((0.36 * ToNum(k_344.Get(2))) * (1D - (0.35 * Min(1D, ToNum(kH_111)))))))));
kk_345 = CallT(P_45, V.Undef, GetC(kick_76, "wx", ref _ic347[71]), ((V)(0D)), GetC(kick_76, "wz", ref _ic347[72]));
InvokeC(kick_76, "set", ref _mc346[23], kk_345.Get(0), kk_345.Get(1), ((V)((KS_79 * ToNum(kk_345.Get(2))))));
InvokeC(kick_76, "depth", ref _mc346[24], ((V)(3D)));
InvokeC(pShadow_81, "setAttribute", ref _mc346[25], ((V)("cx")), Call(r2_20, V.Undef, kk_345.Get(0)));
InvokeC(pShadow_81, "setAttribute", ref _mc346[26], ((V)("cy")), Call(r2_20, V.Undef, kk_345.Get(1)));
InvokeC(pShadow_81, "setAttribute", ref _mc346[27], ((V)("rx")), Call(r2_20, V.Undef, ((V)((0.24 * ToNum(kk_345.Get(2)))))));
return default;
}, 0, "place", false);
resetShot_129 = Fn((V _self348, int _argc349, V _a351, V _a352, V _a353, V _a354, V[] _rest350) => {
MC[] _mc356 = _mc;
IC[] _ic355 = _ic;
if (_self348.IsNullish) _self348 = GlobalV;
ball_99 = Lit(ref _sh[4], _ln[4], B0_51.Get(0), B0_51.Get(1), B0_51.Get(2), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)("rest")), ((V)(0D)));
SetC(kick_76, "wx", RUN0_77.Get(0), ref _ic355[73]);
SetC(kick_76, "wz", RUN0_77.Get(1), ref _ic355[74]);
kx_110 = ((V)(0D));
kH_111 = ((V)(0D));
th_112 = ((V)(0D));
dv_114 = V.Null;
SetC(gk_122, "on", ((V)(0D)), ref _ic355[75]);
SetC(gk_122, "i", ((V)(((shot_95 % 2D) * 3D))), ref _ic355[76]);
SetC(gk_122, "to", ((V)(0D)), ref _ic355[77]);
SetC(gk_122, "at", tNow_98, ref _ic355[78]);
InvokeC(keeper_75, "play", ref _mc356[28], ((V)("idle")));
InvokeC(kick_76, "play", ref _mc356[29], ((V)("idle")));
kickReact_115 = 0D;
phase_96.Set("aim");
outcome_103 = V.Null;
shotS_105 = V.Null;
wind_104 = ((V)(0D));
trail_107 = Arr();
SetC(trailG_62, "innerHTML", ((V)("")), ref _ic355[79]);
skill_102 = ((V)(Min(0.85, (0.3 + (shot_95 * 0.12)))));
InvokeC(ctx_39, "timer", ref _mc356[31], ((V)(ToStrS(GetLen(InvokeC(res_94, "filter", ref _mc356[30], GV("Boolean", ref _ic355[80])))))), ((V)("goal")));
Call(drawDots_117, V.Undef);
return default;
}, 0, "resetShot", false);
stepB_130 = Fn((V _self357, int _argc358, V b_364, V h_365, V t_366, V @out_367, V[] _rest359) => {
MC[] _mc371 = _mc;
IC[] _ic369 = _ic;
V pz_368 = default;
if (_self357.IsNullish) _self357 = GlobalV;
pz_368 = GetC(b_364, "z", ref _ic369[81]);
OpSetC(b_364, "vy", 1, ((V)((G_46 * ToNum(h_365)))), ref _ic369[82]);
OpSetC(b_364, "x", 0, ((V)((ToNum(GetC(b_364, "vx", ref _ic369[83])) * ToNum(h_365)))), ref _ic369[84]);
OpSetC(b_364, "y", 0, ((V)((ToNum(GetC(b_364, "vy", ref _ic369[85])) * ToNum(h_365)))), ref _ic369[86]);
OpSetC(b_364, "z", 0, ((V)((ToNum(GetC(b_364, "vz", ref _ic369[87])) * ToNum(h_365)))), ref _ic369[88]);
if (LtN(GetC(b_364, "y", ref _ic369[89]), BR_50)) {
if (Truthy((@out_367 is var _t370 && !Truthy(_t370) ? _t370 : ((System.Math.Abs(ToNum(GetC(b_364, "vy", ref _ic369[90]))) > 1.2) ? V.True : V.False)))) {
PushC(GetC(@out_367, "ev", ref _ic369[91]), ref _mc371[32], Arr(t_366, ((V)("bounce"))));
}
SetC(b_364, "y", ((V)(BR_50)), ref _ic369[92]);
SetC(b_364, "vy", ((V)((System.Math.Abs(ToNum(GetC(b_364, "vy", ref _ic369[93]))) * 0.45))), ref _ic369[94]);
OpSetC(b_364, "vx", 2, ((V)(0.8)), ref _ic369[95]);
OpSetC(b_364, "vz", 2, ((V)(0.8)), ref _ic369[96]);
}
if (Truthy((((@out_367 is var _t372 && !Truthy(_t372) ? _t372 : (!(Truthy(GetC(@out_367, "tK", ref _ic369[97]))) ? V.True : V.False)) is var _t373 && !Truthy(_t373) ? _t373 : (LtN(pz_368, KZ_52) ? V.True : V.False)) is var _t374 && !Truthy(_t374) ? _t374 : (GeN(GetC(b_364, "z", ref _ic369[98]), KZ_52) ? V.True : V.False)))) {
SetC(@out_367, "tK", t_366, ref _ic369[99]);
SetC(@out_367, "kAt", Arr(GetC(b_364, "x", ref _ic369[100]), GetC(b_364, "y", ref _ic369[101])), ref _ic369[102]);
}
if (((SEqS(GetC(b_364, "st", ref _ic369[103]), "fly") && LtN(pz_368, GZ_47)) && GeN(GetC(b_364, "z", ref _ic369[104]), GZ_47))) {
double ax_375 = 0;
ax_375 = System.Math.Abs(ToNum(GetC(b_364, "x", ref _ic369[105])));
if (Truthy(@out_367)) {
SetC(@out_367, "cross", Arr(GetC(b_364, "x", ref _ic369[106]), GetC(b_364, "y", ref _ic369[107])), ref _ic369[108]);
}
if ((((System.Math.Abs((ax_375 - GW_48)) < (BR_50 + 0.05)) && LtN(GetC(b_364, "y", ref _ic369[109]), (GH_49 + 0.06))) || ((System.Math.Abs((ToNum(GetC(b_364, "y", ref _ic369[110])) - GH_49)) < (BR_50 + 0.05)) && (ax_375 < (GW_48 + 0.06))))) {
SetC(b_364, "vz", ((V)(((-System.Math.Abs(ToNum(GetC(b_364, "vz", ref _ic369[111])))) * 0.5))), ref _ic369[112]);
OpSetC(b_364, "vx", 0, ((V)(((((ax_375 < GW_48) ? (-1D) : 1D) * Sign(ToNum(GetC(b_364, "x", ref _ic369[113])))) * 1.4))), ref _ic369[114]);
SetC(b_364, "st", ((V)("out")), ref _ic369[115]);
if (Truthy(@out_367)) {
PushC(GetC(@out_367, "ev", ref _ic369[117]), ref _mc371[33], Arr(t_366, ((V)(((System.Math.Abs((ToNum(GetC(b_364, "y", ref _ic369[116])) - GH_49)) < 0.2) ? "bar" : "post")))));
SetC(@out_367, "res", ((V)("wood")), ref _ic369[118]);
SetC(@out_367, "tEnd", Add(t_366, ((V)(0.3))), ref _ic369[119]);
}
} else {
if (((ax_375 < GW_48) && LtN(GetC(b_364, "y", ref _ic369[120]), GH_49))) {
SetC(b_364, "st", ((V)("net")), ref _ic369[121]);
if (Truthy(@out_367)) {
PushC(GetC(@out_367, "ev", ref _ic369[122]), ref _mc371[34], Arr(t_366, ((V)("goal"))));
SetC(@out_367, "res", ((V)("goal")), ref _ic369[123]);
SetC(@out_367, "tEnd", Add(t_366, ((V)(0.12))), ref _ic369[124]);
}
} else {
SetC(b_364, "st", ((V)("out")), ref _ic369[125]);
if (Truthy(@out_367)) {
PushC(GetC(@out_367, "ev", ref _ic369[127]), ref _mc371[35], Arr(t_366, ((V)((GeN(GetC(b_364, "y", ref _ic369[126]), GH_49) ? "over" : "wide")))));
SetC(@out_367, "res", ((V)((GeN(GetC(b_364, "y", ref _ic369[128]), GH_49) ? "over" : "wide"))), ref _ic369[129]);
SetC(@out_367, "tEnd", Add(t_366, ((V)(0.22))), ref _ic369[130]);
}
}
}
}
if (SEqS(GetC(b_364, "st", ref _ic369[131]), "net")) {
if (GtN(GetC(b_364, "z", ref _ic369[132]), (GZ_47 + 0.7))) {
SetC(b_364, "z", ((V)((GZ_47 + 0.7))), ref _ic369[133]);
SetC(b_364, "vz", ((V)((-0.3))), ref _ic369[134]);
OpSetC(b_364, "vx", 2, ((V)(0.3)), ref _ic369[135]);
}
if ((System.Math.Abs(ToNum(GetC(b_364, "x", ref _ic369[136]))) > (GW_48 - 0.12))) {
SetC(b_364, "x", ((V)((Sign(ToNum(GetC(b_364, "x", ref _ic369[137]))) * (GW_48 - 0.12)))), ref _ic369[138]);
OpSetC(b_364, "vx", 2, ((V)((-0.3))), ref _ic369[139]);
}
if (GtN(GetC(b_364, "y", ref _ic369[140]), (GH_49 - 0.12))) {
SetC(b_364, "y", ((V)((GH_49 - 0.12))), ref _ic369[141]);
SetC(b_364, "vy", ((V)(((-System.Math.Abs(ToNum(GetC(b_364, "vy", ref _ic369[142])))) * 0.3))), ref _ic369[143]);
}
}
return default;
}, 4, "stepB", false);
sim_131 = Fn((V _self376, int _argc377, V k_383, V a_384, V _a381, V _a382, V[] _rest378) => {
MC[] _mc395 = _mc;
IC[] _ic394 = _ic;
double X_385 = 0;
double Y_386 = 0;
double T_387 = 0;
double dz_388 = 0;
V b_389 = default;
V @out_390 = default;
double n_391 = 0;
if (_self376.IsNullish) _self376 = GlobalV;
X_385 = (ToNum(a_384) * 2.4);
Y_386 = (0.15 + (ToNum(k_383) * 2.35));
T_387 = (0.5 - (0.08 * ToNum(k_383)));
dz_388 = ((GZ_47 + 0.05) - ToNum(B0_51.Get(2)));
b_389 = Lit(ref _sh[5], _ln[5], B0_51.Get(0), B0_51.Get(1), B0_51.Get(2), ((V)(((X_385 - ToNum(B0_51.Get(0))) / T_387))), ((V)((dz_388 / T_387))), ((V)((((Y_386 - ToNum(B0_51.Get(1))) + (((0.5 * G_46) * T_387) * T_387)) / T_387))), ((V)("fly")));
@out_390 = Lit(ref _sh[6], _ln[6], Arr(), Arr(), k_383, a_384, V.Null, V.Null, ((V)(1.3)), ((V)(0D)), V.Null);
n_391 = Round((LIFE_92 / DT_91));
{
double i_392 = 0;
i_392 = 0D;
while (true) {
if (!((i_392 <= n_391))) break;
PushC(GetC(@out_390, "pos", ref _ic394[147]), ref _mc395[36], Arr(GetC(b_389, "x", ref _ic394[144]), GetC(b_389, "y", ref _ic394[145]), GetC(b_389, "z", ref _ic394[146])));
Call(stepB_130, V.Undef, b_389, ((V)(DT_91)), ((V)((i_392 * DT_91))), @out_390);
i_392++;
}
}
return @out_390;
return default;
}, 2, "sim", false);
pullOf_133 = Fn((V _self396, int _argc397, V d_403, V _a400, V _a401, V _a402, V[] _rest398) => {
IC[] _ic405 = _ic;
double len_404 = 0;
if (_self396.IsNullish) _self396 = GlobalV;
len_404 = Hypot(ToNum(GetC(d_403, "x", ref _ic405[148])), ToNum(GetC(d_403, "y", ref _ic405[149])));
if ((LtN(GetC(d_403, "y", ref _ic405[150]), 6D) || (len_404 < 16D))) {
return V.Null;
}
return Lit(ref _sh[7], _ln[7], Call(cl_18, V.Undef, ((V)(((len_404 - 16D) / PULL_90))), ((V)(0D)), ((V)(1D))), Call(cl_18, V.Undef, ((V)((((-ToNum(GetC(d_403, "x", ref _ic405[151]))) / Max(60D, ToNum(GetC(d_403, "y", ref _ic405[152])))) * 0.9))), ((V)((-1.2))), ((V)(1.2))));
return default;
}, 1, "pullOf", false);
drawPath_134 = Fn((V _self406, int _argc407, V S1_413, V _a410, V _a411, V _a412, V[] _rest408) => {
IC[] _ic414 = _ic;
if (_self406.IsNullish) _self406 = GlobalV;
SetC(pathG_66, "innerHTML", ((V)("")), ref _ic414[153]);
SetC(bandG_67, "innerHTML", ((V)("")), ref _ic414[154]);
if (!(Truthy(aim_100))) {
return default;
}
if (Truthy(S1_413)) {
V lx_415 = default;
V ly_416 = default;
lx_415 = ((V)((-1000000000D)));
ly_416 = ((V)(0D));
{
double t_417 = 0;
t_417 = 0.02;
while (true) {
if (!(Le(((V)(t_417)), GetC(S1_413, "tEnd", ref _ic414[155])))) break;
Tup p_419 = default;
Tup s_420 = default;
V r_421 = default;
p_419 = CallT(posAt_132, V.Undef, S1_413, ((V)(t_417)));
s_420 = CallT(P_45, V.Undef, p_419.Get(0), p_419.Get(1), p_419.Get(2));
if ((Hypot((ToNum(s_420.Get(0)) - ToNum(lx_415)), (ToNum(s_420.Get(1)) - ToNum(ly_416))) < 11D)) {
goto _cont418;
}
lx_415 = s_420.Get(0);
ly_416 = s_420.Get(1);
r_421 = Call(cl_18, V.Undef, ((V)(((3.4 * ToNum(s_420.Get(2))) / 150D))), ((V)(1.8)), ((V)(3.6)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[8], _ln[8], Call(r2_20, V.Undef, s_420.Get(0)), Call(r2_20, V.Undef, s_420.Get(1)), Call(r2_20, V.Undef, Add(r_421, ((V)(1.1)))), ((V)("#1e1430")), ((V)(0.3))), pathG_66);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[9], _ln[9], Call(r2_20, V.Undef, s_420.Get(0)), Call(r2_20, V.Undef, s_420.Get(1)), Call(r2_20, V.Undef, r_421), ((V)("#ffffff"))), pathG_66);
_cont418: ;
t_417 = (t_417 + (1D / 240D));
}
}
if (Truthy(GetC(S1_413, "cross", ref _ic414[156]))) {
Tup c_422 = default;
double r_423 = 0;
c_422 = CallT(P_45, V.Undef, GetI(GetC(S1_413, "cross", ref _ic414[157]), 0), GetI(GetC(S1_413, "cross", ref _ic414[158]), 1), ((V)(GZ_47)));
r_423 = ((BR_50 * ToNum(c_422.Get(2))) + 3D);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[10], _ln[10], Call(r2_20, V.Undef, c_422.Get(0)), Call(r2_20, V.Undef, c_422.Get(1)), Call(r2_20, V.Undef, ((V)((r_423 + 1.2)))), ((V)("none")), ((V)("#1e1430")), ((V)(3.6)), ((V)(0.25))), pathG_66);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[11], _ln[11], Call(r2_20, V.Undef, c_422.Get(0)), Call(r2_20, V.Undef, c_422.Get(1)), Call(r2_20, V.Undef, ((V)(r_423))), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), pathG_66);
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[12], _ln[12], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(aim_100, "x0", ref _ic414[159]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_100, "y0", ref _ic414[160]))).S("L").V(Call(r2_20, V.Undef, GetC(aim_100, "x", ref _ic414[161]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_100, "y", ref _ic414[162]))).End())), ((V)("#ffffff")), ((V)(3D)), ((V)("2 6")), ((V)("round")), ((V)(0.8))), bandG_67);
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[13], _ln[13], Call(r2_20, V.Undef, GetC(aim_100, "x0", ref _ic414[163])), Call(r2_20, V.Undef, GetC(aim_100, "y0", ref _ic414[164])), ((V)(6D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)((Truthy(S1_413) ? 0.85 : 0.6)))), bandG_67);
if (Truthy(S1_413)) {
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[14], _ln[14], Call(r2_20, V.Undef, GetC(aim_100, "x", ref _ic414[165])), Call(r2_20, V.Undef, GetC(aim_100, "y", ref _ic414[166])), ((V)(9D)), ((V)("#5cc2ff")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), bandG_67);
}
return default;
}, 1, "drawPath", false);
segD_141 = Fn((V _self424, int _argc425, V p_431, V a_432, V b_433, V _a430, V[] _rest426) => {
double vx_434 = 0;
double vy_435 = 0;
V u_436 = default;
if (_self424.IsNullish) _self424 = GlobalV;
vx_434 = (ToNum(GetI(b_433, 0)) - ToNum(GetI(a_432, 0)));
vy_435 = (ToNum(GetI(b_433, 1)) - ToNum(GetI(a_432, 1)));
u_436 = Call(cl_18, V.Undef, ((V)(((((ToNum(GetI(p_431, 0)) - ToNum(GetI(a_432, 0))) * vx_434) + ((ToNum(GetI(p_431, 1)) - ToNum(GetI(a_432, 1))) * vy_435)) / ((vx_434 * vx_434) + (vy_435 * vy_435))))), ((V)(0D)), ((V)(1D)));
return ((V)(Hypot(((ToNum(GetI(p_431, 0)) - ToNum(GetI(a_432, 0))) - (vx_434 * ToNum(u_436))), ((ToNum(GetI(p_431, 1)) - ToNum(GetI(a_432, 1))) - (vy_435 * ToNum(u_436))))));
return default;
}, 3, "segD", false);
clear_142 = Fn((V _self437, int _argc438, V bp_444, V x_445, V h_446, V t_447, V[] _rest439) => {
V pv_449 = default;
Tup u_450 = default;
V a_451 = default;
V b_452 = default;
V s_448 = default;
if (_self437.IsNullish) _self437 = GlobalV;
s_448 = (_argc438 > 4 ? _rest439[0] : V.Undef);
pv_449 = Call(pivOf_139, V.Undef, x_445, h_446);
u_450 = new Tup(((V)(FdLibm.Sin((ToNum(t_447) * D2R_136)))), ((V)(FdLibm.Cos((ToNum(t_447) * D2R_136)))));
a_451 = Arr(((V)((ToNum(GetI(pv_449, 0)) - (ToNum(u_450.Get(0)) * PIV_137)))), ((V)((ToNum(GetI(pv_449, 1)) - (ToNum(u_450.Get(1)) * PIV_137)))));
b_452 = Arr(Add(GetI(pv_449, 0), ((V)((ToNum(u_450.Get(0)) * 0.62)))), Add(GetI(pv_449, 1), ((V)((ToNum(u_450.Get(1)) * 0.62)))));
return ((V)((Min((ToNum(Call(segD_141, V.Undef, bp_444, a_451, b_452)) - 0.4), (Truthy(s_448) ? (Hypot((ToNum(GetI(bp_444, 0)) - ToNum(CallT(pawOf_140, V.Undef, pv_449, s_448, t_447).Get(0))), (ToNum(GetI(bp_444, 1)) - ToNum(CallT(pawOf_140, V.Undef, pv_449, s_448, t_447).Get(1)))) - 0.12) : 9D)) - BR_50)));
return default;
}, 5, "clear", false);
reachFor_143 = FnTup((V _self453, int _argc454, V bp_460, V s_461, V _a458, V _a459, V[] _rest455) => {
double pvy_462 = 0;
V dy_463 = default;
double dx_464 = 0;
Tup pv_465 = default;
double t_466 = 0;
double h_467 = 0;
if (_self453.IsNullish) _self453 = GlobalV;
pvy_462 = Max(PIV_137, ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_460, 1)) - 0.3))), ((V)(PIV_137)), ((V)(1.3)))));
dy_463 = Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_460, 1)) - pvy_462))), ((V)((-0.6))), ((V)(REACH_138)));
dx_464 = (ToNum(s_461) * System.Math.Sqrt(((REACH_138 * REACH_138) - (ToNum(dy_463) * ToNum(dy_463)))));
pv_465 = new Tup(((V)((ToNum(GetI(bp_460, 0)) - dx_464))), ((V)(pvy_462)));
t_466 = (FdLibm.Atan2(dx_464, ToNum(dy_463)) / D2R_136);
h_467 = (ToNum(pv_465.Get(1)) - PIV_137);
if ((((System.Math.Abs(t_466) > 105D) || (h_467 > 0.9)) || (System.Math.Abs((ToNum(pv_465.Get(0)) - ToNum(kx0_113))) > 1.5))) {
return Tup.Of(V.Null);
}
return new Tup(pv_465.Get(0), ((V)(Max(0D, h_467))), ((V)(t_466)));
return default;
}, 2, "reachFor", false);
plan_144 = Fn((V _self468, int _argc469, V S1_475, V _a472, V _a473, V _a474, V[] _rest470) => {
MC[] _mc486 = _mc;
IC[] _ic483 = _ic;
V tK_476 = default;
V bp_477 = default;
V onT_478 = default;
double side_479 = 0;
double corner_480 = 0;
V read_481 = default;
V p_482 = default;
if (_self468.IsNullish) _self468 = GlobalV;
tK_476 = (GetC(S1_475, "tK", ref _ic483[167]) is var _t484 && Truthy(_t484) ? _t484 : ((V)(0.7)));
bp_477 = (GetC(S1_475, "kAt", ref _ic483[168]) is var _t485 && Truthy(_t485) ? _t485 : Arr(((V)((ToNum(GetC(S1_475, "a", ref _ic483[169])) * 2.2))), ((V)(0.8))));
onT_478 = (SEqS(GetC(S1_475, "res", ref _ic483[170]), "goal") ? V.True : V.False);
side_479 = ((System.Math.Abs((ToNum(GetI(bp_477, 0)) - ToNum(kx0_113))) < 0.32) ? 0D : Sign((ToNum(GetI(bp_477, 0)) - ToNum(kx0_113))));
corner_480 = ((ToNum(Call(cl_18, V.Undef, ((V)(((System.Math.Abs(ToNum(GetI(bp_477, 0))) - 0.9) / 0.9))), ((V)(0D)), ((V)(1D)))) * 0.5) + (ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(GetI(bp_477, 1)) - 1.1) / 0.6))), ((V)(0D)), ((V)(1D)))) * 0.35));
read_481 = (Lt(InvokeC(GV("Math", ref _ic483[171]), "random", ref _mc486[37]), skill_102) ? V.True : V.False);
p_482 = V.Null;
if (Truthy((read_481 is var _t487 && !Truthy(_t487) ? _t487 : ((V)(side_479))))) {
V r_488 = default;
r_488 = Call(reachFor_143, V.Undef, bp_477, ((V)(side_479)));
if (Truthy((r_488 is var _t489 && !Truthy(_t489) ? _t489 : (GtN(InvokeC(GV("Math", ref _ic483[172]), "random", ref _mc486[38]), corner_480) ? V.True : V.False)))) {
p_482 = Lit(ref _sh[15], _ln[15], ((V)("save")), ((V)(side_479)), GetI(r_488, 0), GetI(r_488, 1), GetI(r_488, 2));
} else {
V r2__490 = default;
r2__490 = ((r_488 is var _t491 && Truthy(_t491) ? _t491 : Call(reachFor_143, V.Undef, Arr(Add(Add(kx0_113, ((V)((side_479 * 1.45)))), ((V)(((side_479 * REACH_138) * 0.8)))), Call(cl_18, V.Undef, GetI(bp_477, 1), ((V)(0.3)), ((V)(1.6)))), ((V)(side_479)))) is var _t492 && Truthy(_t492) ? _t492 : Arr(Add(kx0_113, ((V)((side_479 * 1.1)))), ((V)(0.25)), ((V)((side_479 * 70D)))));
p_482 = Lit(ref _sh[16], _ln[16], ((V)("beaten")), ((V)(side_479)), ((V)((ToNum(GetI(r2__490, 0)) - (side_479 * 0.4)))), GetI(r2__490, 1), GetI(r2__490, 2));
}
} else {
if (Truthy((read_481 is var _t493 && Truthy(_t493) ? _t493 : (LtN(InvokeC(GV("Math", ref _ic483[173]), "random", ref _mc486[39]), 0.3) ? V.True : V.False)))) {
p_482 = Lit(ref _sh[17], _ln[17], ((V)("stay")), ((V)(0D)), Add(kx0_113, ((V)(((ToNum(GetI(bp_477, 0)) - ToNum(kx0_113)) * 0.3)))), Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_477, 1)) - 0.9))), ((V)(0.05)), ((V)(0.55))), ((V)(0D)));
} else {
double s_494 = 0;
s_494 = (LtN(InvokeC(GV("Math", ref _ic483[174]), "random", ref _mc486[40]), 0.5) ? (-1D) : 1D);
p_482 = Lit(ref _sh[18], _ln[18], ((V)("guess")), ((V)(s_494)), Add(kx0_113, ((V)((s_494 * 0.9)))), ((V)(0.25)), ((V)((s_494 * 68D))));
}
}
if (!SEqS(GetC(p_482, "kind", ref _ic483[175]), "save")) {
V c_495 = default;
double n_496 = 0;
c_495 = Call(clear_142, V.Undef, bp_477, GetC(p_482, "x", ref _ic483[176]), GetC(p_482, "h", ref _ic483[177]), GetC(p_482, "t", ref _ic483[178]), GetC(p_482, "s", ref _ic483[179]));
n_496 = 0D;
if (SEqS(GetC(p_482, "kind", ref _ic483[180]), "beaten")) {
while ((LtN(c_495, 0.12) && (n_496++ < 12D))) {
OpSetC(p_482, "x", 1, ((V)((ToNum(GetC(p_482, "s", ref _ic483[181])) * 0.08))), ref _ic483[182]);
c_495 = Call(clear_142, V.Undef, bp_477, GetC(p_482, "x", ref _ic483[183]), GetC(p_482, "h", ref _ic483[184]), GetC(p_482, "t", ref _ic483[185]), GetC(p_482, "s", ref _ic483[186]));
}
} else {
if (LtN(c_495, 0.05)) {
SetC(p_482, "kind", ((V)("block")), ref _ic483[187]);
}
}
}
if ((!(Truthy(onT_478)) && SEqS(GetC(p_482, "kind", ref _ic483[188]), "save"))) {
SetC(p_482, "kind", ((V)("tip")), ref _ic483[189]);
}
SetC(p_482, "tK", tK_476, ref _ic483[190]);
SetC(p_482, "bp", bp_477, ref _ic483[191]);
SetC(p_482, "dur", Call(cl_18, V.Undef, ((V)((ToNum(tK_476) * 0.62))), ((V)(0.2)), ((V)(0.32))), ref _ic483[192]);
SetC(p_482, "t0", ((V)(Max(0.03, ((ToNum(tK_476) - ToNum(GetC(p_482, "dur", ref _ic483[193]))) - (SEqS(GetC(p_482, "kind", ref _ic483[194]), "guess") ? 0.04 : 0D))))), ref _ic483[195]);
return p_482;
return default;
}, 1, "plan", false);
rigPaw_145 = FnTup((V _self497, int _argc498, V s_504, V _a501, V _a502, V _a503, V[] _rest499) => {
IC[] _ic515 = _ic;
V I_505 = default;
V w_506 = default;
V sz_507 = default;
double left_508 = 0;
double top_509 = 0;
Tup q_510 = default;
Tup o_511 = default;
double r_512 = 0;
double dx_513 = 0;
double dy_514 = 0;
if (_self497.IsNullish) _self497 = GlobalV;
I_505 = GetC(keeper_75, "I", ref _ic515[196]);
w_506 = ((I_505 is var _t516 && !Truthy(_t516) ? _t516 : GetC(I_505, "W", ref _ic515[197])) is var _t517 && !Truthy(_t517) ? _t517 : (LtN(s_504, 0D) ? GetC(GetC(I_505, "W", ref _ic515[198]), "pawL", ref _ic515[199]) : (GtN(s_504, 0D) ? GetC(GetC(I_505, "W", ref _ic515[200]), "pawR", ref _ic515[201]) : V.Null)));
sz_507 = GetC(keeper_75, "size", ref _ic515[202]);
left_508 = (ToNum(GetC(keeper_75, "x", ref _ic515[203])) - (ToNum(sz_507) / 2D));
top_509 = (ToNum(GetC(keeper_75, "y", ref _ic515[204])) - (ToNum(sz_507) * 0.93));
q_510 = (Truthy((w_506 is var _t518 && !Truthy(_t518) ? _t518 : (IsFiniteV(GetI(w_506, 0)) ? V.True : V.False))) ? new Tup(((V)((left_508 + ((ToNum(GetI(w_506, 0)) / 100D) * ToNum(sz_507))))), ((V)((top_509 + ((ToNum(GetI(w_506, 1)) / 100D) * ToNum(sz_507)))))) : new Tup(((V)((left_508 + (ToNum(sz_507) * 0.5)))), ((V)((top_509 + (ToNum(sz_507) * 0.55))))));
o_511 = new Tup(((V)((left_508 + (ToNum(sz_507) * 0.5)))), ((V)((top_509 + (ToNum(sz_507) * 0.55)))));
r_512 = (ToNum(th_112) * D2R_136);
dx_513 = (ToNum(q_510.Get(0)) - ToNum(o_511.Get(0)));
dy_514 = (ToNum(q_510.Get(1)) - ToNum(o_511.Get(1)));
return CallT(toW_54, V.Undef, ((V)((ToNum(Add(o_511.Get(0), ((V)((dx_513 * FdLibm.Cos(r_512)))))) - (dy_514 * FdLibm.Sin(r_512))))), Add(Add(o_511.Get(1), ((V)((dx_513 * FdLibm.Sin(r_512))))), ((V)((dy_514 * FdLibm.Cos(r_512))))), ((V)(KZ_52)));
return default;
}, 1, "rigPaw", false);
release_146 = Fn((V _self519, int _argc520, V k_526, V a_527, V S0_528, V _a525, V[] _rest521) => {
MC[] _mc532 = _mc;
IC[] _ic529 = _ic;
if (_self519.IsNullish) _self519 = GlobalV;
if (!string.Equals(phase_96.Str, "aim")) {
return default;
}
shotS_105 = (Truthy(((S0_528 is var _t530 && !Truthy(_t530) ? _t530 : (SEq(GetC(S0_528, "k", ref _ic529[205]), k_526) ? V.True : V.False)) is var _t531 && !Truthy(_t531) ? _t531 : (SEq(GetC(S0_528, "a", ref _ic529[206]), a_527) ? V.True : V.False))) ? S0_528 : Call(sim_131, V.Undef, k_526, a_527));
aim_100 = V.Null;
Call(drawPath_134, V.Undef, V.Null);
phase_96.Set("run");
ph0_97 = tNow_98;
runFrom_101 = Arr(GetC(kick_76, "wx", ref _ic529[207]), GetC(kick_76, "wz", ref _ic529[208]));
InvokeC(SFX_22, "tap", ref _mc532[41]);
return default;
}, 3, "release", false);
launch_147 = Fn((V _self533, int _argc534, V _a536, V _a537, V _a538, V _a539, V[] _rest535) => {
MC[] _mc542 = _mc;
IC[] _ic541 = _ic;
Tup s_540 = default;
if (_self533.IsNullish) _self533 = GlobalV;
SetC(ball_99, "st", ((V)("fly")), ref _ic541[209]);
SetC(ball_99, "S", shotS_105, ref _ic541[210]);
SetC(ball_99, "tl", tNow_98, ref _ic541[211]);
SetC(ball_99, "fired", ((V)(0D)), ref _ic541[212]);
SetC(ball_99, "live", ((V)(0D)), ref _ic541[213]);
SetC(ball_99, "snap", V.Null, ref _ic541[214]);
kickT_108 = tNow_98;
InvokeC(SFX_22, "thud", ref _mc542[42]);
Call(GV("setTimeout", ref _ic541[217]), V.Undef, GetC(SFX_22, "whoosh", ref _ic541[216]), ((V)(40D)));
s_540 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic541[218]), GetC(ball_99, "y", ref _ic541[219]), GetC(ball_99, "z", ref _ic541[220]));
Invoke(ctx_39, "burst", s_540.Get(0), Add(s_540.Get(1), ((V)(4D))), ((V)("dust")), ((V)(7D)), Lit(ref _sh[19], _ln[19], ((V)(70D)), ((V)(0.6)), fxG_64));
Invoke(ctx_39, "burst", s_540.Get(0), s_540.Get(1), ((V)("star")), ((V)(6D)), Lit(ref _sh[20], _ln[20], ((V)(150D)), ((V)(0.45)), fxG_64, ((V)("#fff6c8"))));
dv_114 = Call(plan_144, V.Undef, shotS_105);
SetC(dv_114, "at", tNow_98, ref _ic541[221]);
SetC(dv_114, "from", Arr(kx_110, kH_111, th_112), ref _ic541[222]);
phase_96.Set("fly");
return default;
}, 0, "launch", false);
settle_148 = Fn((V _self543, int _argc544, V goal_550, V txt_551, V col_552, V _a549, V[] _rest545) => {
MC[] _mc554 = _mc;
IC[] _ic553 = _ic;
if (_self543.IsNullish) _self543 = GlobalV;
if (Truthy(outcome_103)) {
return default;
}
outcome_103 = ((V)((Truthy(goal_550) ? "goal" : "miss")));
SetIdx(res_94, shot_95, ((V)((Truthy(goal_550) ? 1D : 0D))));
Call(drawDots_117, V.Undef);
phase_96.Set("after");
ph0_97 = tNow_98;
InvokeC(ctx_39, "timer", ref _mc554[44], ((V)(ToStrS(GetLen(InvokeC(res_94, "filter", ref _mc554[43], GV("Boolean", ref _ic553[223])))))), ((V)("goal")));
if (!(Truthy(goal_550))) {
InvokeC(ctx_39, "hearts", ref _mc554[45], ((V)(Max(0D, (ToNum((GetC(ctx_39, "heartsLeft", ref _ic553[225]).IsNullish ? ((V)(3D)) : GetC(ctx_39, "heartsLeft", ref _ic553[224]))) - 1D)))));
}
if (Truthy(goal_550)) {
double pts_555 = 0;
V corner_556 = default;
V top_557 = default;
Tup g_558 = default;
pts_555 = 100D;
corner_556 = ((System.Math.Abs(ToNum(GetC(ball_99, "x", ref _ic553[226]))) > 1.2) ? V.True : V.False);
top_557 = (GtN(GetC(ball_99, "y", ref _ic553[227]), 1.25) ? V.True : V.False);
if (Truthy(corner_556)) {
pts_555 = (pts_555 + 50D);
}
if (Truthy(top_557)) {
pts_555 = (pts_555 + 50D);
}
g_558 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic553[228]), GetC(ball_99, "y", ref _ic553[229]), ((V)(GZ_47)));
if (Truthy(GetC(YG_16, "pay", ref _ic553[230]))) {
InvokeC(GetC(YG_16, "pay", ref _ic553[231]), "hit", ref _mc554[46], ((V)((Truthy((corner_556 is var _t559 && Truthy(_t559) ? _t559 : top_557)) ? 1D : 0D))), ((V)((ToNum(W_42) / 2D))), ((V)(((ToNum(H_43) * 0.42) + 40D))));
}
InvokeC(ctx_39, "add", ref _mc554[47], ((V)(pts_555)));
Invoke(ctx_39, "toast", ((V)("Goal!")), ((V)((ToNum(W_42) / 2D))), ((V)((ToNum(H_43) * 0.42))), ((V)("#ffe36e")), (true ? V.True : V.False));
Invoke(ctx_39, "burst", g_558.Get(0), g_558.Get(1), ((V)("confetti")), ((V)(22D)), Lit(ref _sh[21], _ln[21], ((V)(170D)), fxG_64));
InvokeC(SFX_22, "score", ref _mc554[48]);
InvokeC(kick_76, "play", ref _mc554[49], ((V)("idle")));
InvokeC(keeper_75, "play", ref _mc554[50], ((V)("surprised")));
} else {
Invoke(ctx_39, "toast", txt_551, ((V)((ToNum(W_42) / 2D))), ((V)((ToNum(H_43) * 0.42))), (col_552 is var _t560 && Truthy(_t560) ? _t560 : ((V)("#ffffff"))), (true ? V.True : V.False));
InvokeC(SFX_22, "miss", ref _mc554[51]);
if (SEqS(txt_551, "Saved!")) {
InvokeC(keeper_75, "play", ref _mc554[52], ((V)("happy")));
}
InvokeC(kick_76, "play", ref _mc554[53], ((V)("idle")));
}
return default;
}, 3, "settle", false);
{ V _t561 = ctx_39;
if (_t561.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t561));
{ V _t562 = Get(_t561, "bg");
bg_40 = _t562; }
{ V _t563 = Get(_t561, "fg");
fg_41 = _t563; }
{ V _t564 = Get(_t561, "W");
W_42 = _t564; }
{ V _t565 = Get(_t561, "H");
H_43 = _t565; } }
CAM_44 = Arr(((V)(4D)), ((V)(0.984)), ((V)(144D)), ((V)(198D)));
P_45 = InvokeSpread(YG_16, "cam", new ArrBuilder().Spread(CAM_44).V);
G_46 = 9.8;
GZ_47 = 7D;
GW_48 = 1.9;
GH_49 = 1.9;
BR_50 = 0.11;
B0_51 = new Tup(((V)(0D)), ((V)(BR_50)), ((V)(1D)));
KZ_52 = (GZ_47 - 0.45);
SM_53 = GetC(YG_16, "SM", ref _ic566[232]);
toW_54 = FnTup((V _arrowThis576, int _argc567, V sx_573, V sy_574, V z_575, V _a572, V[] _rest568) => {
double k_577 = 0;
k_577 = ((ToNum(GetI(CAM_44, 0)) / ToNum(Add(GetI(CAM_44, 0), z_575))) * ToNum(GetI(CAM_44, 3)));
return new Tup(((V)(((ToNum(sx_573) - (ToNum(W_42) / 2D)) / k_577))), ((V)((ToNum(GetI(CAM_44, 1)) - ((ToNum(sy_574) - ToNum(GetI(CAM_44, 2))) / k_577)))));
return default;
}, 3, "", true);
InvokeC(YG_16, "yard", ref _mc578[54], bg_40, Lit(ref _sh[22], _ln[22], GetI(CAM_44, 2), (false ? V.True : V.False)));
line_55 = Fn((V _arrowThis589, int _argc579, V pts_585, V w_586, V p_587, V op_588, V[] _rest580) => {
MC[] _mc599 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[23], _ln[23], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_585, "map", ref _mc599[55], Fn((V _arrowThis597, int _argc590, V q_596, V _a593, V _a594, V _a595, V[] _rest591) => {
Tup s_598 = default;
s_598 = CallT(P_45, V.Undef, GetI(q_596, 0), ((V)(0D)), GetI(q_596, 1));
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_598.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_598.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc599[56], ((V)("L")))).End())), ((V)("none")), ((V)("#ffffff")), (w_586 is var _t600 && Truthy(_t600) ? _t600 : ((V)(2.5))), (op_588 is var _t601 && Truthy(_t601) ? _t601 : ((V)(0.9))), ((V)("round"))), (p_587 is var _t602 && Truthy(_t602) ? _t602 : bg_40));
}, 4, "", true);
{
double i_603 = 0;
i_603 = 0D;
while (true) {
if (!((i_603 < 9D))) break;
double z0_605 = 0;
V a_606 = default;
V b_607 = default;
V c_608 = default;
V d_609 = default;
z0_605 = ((-1.2) + (i_603 * 1.1));
a_606 = Call(P_45, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)(z0_605)));
b_607 = Call(P_45, V.Undef, ((V)(14D)), ((V)(0D)), ((V)(z0_605)));
c_608 = Call(P_45, V.Undef, ((V)(14D)), ((V)(0D)), ((V)((z0_605 + 0.55))));
d_609 = Call(P_45, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)((z0_605 + 0.55))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[24], _ln[24], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_606, b_607, c_608, d_609), "map", ref _mc578[57], Fn((V _arrowThis617, int _argc610, V s_616, V _a613, V _a614, V _a615, V[] _rest611) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(s_616, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(s_616, 1))).End()));
}, 1, "", true)), "join", ref _mc578[58], ((V)("L")))).S("Z").End())), ((V)("#ffffff")), ((V)(0.07))), bg_40);
i_603++;
}
}
Call(line_55, V.Undef, Arr(Arr(((V)((-6D))), ((V)(GZ_47))), Arr(((V)(6D)), ((V)(GZ_47)))));
Call(line_55, V.Undef, Arr(Arr(((V)((-3.1))), ((V)(GZ_47))), Arr(((V)((-3.1))), ((V)((GZ_47 - 2.2)))), Arr(((V)(3.1)), ((V)((GZ_47 - 2.2)))), Arr(((V)(3.1)), ((V)(GZ_47)))));
Call(line_55, V.Undef, Arr(Arr(((V)((-2.4))), ((V)(GZ_47))), Arr(((V)((-2.4))), ((V)((GZ_47 - 0.8)))), Arr(((V)(2.4)), ((V)((GZ_47 - 0.8)))), Arr(((V)(2.4)), ((V)(GZ_47)))), ((V)(2D)), bg_40, ((V)(0.7)));
Call(line_55, V.Undef, Arr(Arr(((V)((-5.2))), ((V)(GZ_47))), Arr(((V)((-5.2))), ((V)((-1.2))))), ((V)(2D)), bg_40, ((V)(0.5)));
Call(line_55, V.Undef, Arr(Arr(((V)(5.2)), ((V)(GZ_47))), Arr(((V)(5.2)), ((V)((-1.2))))), ((V)(2D)), bg_40, ((V)(0.5)));
{
JsStrBuf d_618 = null;
d_618 = JsStrBuf.Local("");
{
double i_619 = 0;
i_619 = 0D;
while (true) {
if (!((i_619 <= 18D))) break;
double a_621 = 0;
Tup s_622 = default;
a_621 = ((System.Math.PI * i_619) / 18D);
s_622 = CallT(P_45, V.Undef, ((V)((FdLibm.Cos(a_621) * 1.1))), ((V)(0D)), ((V)(((GZ_47 - 2.2) - (FdLibm.Sin(a_621) * 0.7)))));
d_618.S((NumTruthy(i_619) ? "L" : "M")).V(Call(r2_20, V.Undef, s_622.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_622.Get(1)));
i_619++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[25], _ln[25], ((V)(d_618.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(2.2)), ((V)(0.8))), bg_40);
}
spot_56 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(0D)), B0_51.Get(2));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[26], _ln[26], spot_56.Get(0), spot_56.Get(1), ((V)(9D)), ((V)(2.6)), ((V)("#ffffff")), ((V)(0.9))), bg_40);
netG_57 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
shG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
postG_59 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_41);
ballSlotBack_60 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
ballL_61 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[27], _ln[27], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_42).S(" ").V(H_43).End())), ((V)("yg-layer")), ((V)("none")), ((V)("pointer-events:none;z-index:2"))), GetC(fg_41, "parentNode", ref _ic566[233]));
trailG_62 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
ballSlot_63 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
fxG_64 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
aimL_65 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[28], _ln[28], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_42).S(" ").V(H_43).End())), ((V)("yg-layer")), ((V)("none")), ((V)("pointer-events:none;z-index:4"))), GetC(fg_41, "parentNode", ref _ic566[234]));
pathG_66 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, aimL_65);
bandG_67 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, aimL_65);
NX_68 = 18D;
NY_69 = 9D;
ND_70 = 1.1;
bulge_71 = Lit(ref _sh[29], _ln[29], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-9D))));
{
Tup a_623 = default;
Tup b_624 = default;
Tup c_625 = default;
Tup d_626 = default;
double w_627 = 0;
V pth_628 = default;
a_623 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(0D)), ((V)(GZ_47)));
b_624 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(GH_49)), ((V)(GZ_47)));
c_625 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(GH_49)), ((V)(GZ_47)));
d_626 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(0D)), ((V)(GZ_47)));
w_627 = (0.08 * ToNum(a_623.Get(2)));
pth_628 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_623.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_623.Get(1))).S("L").V(Call(r2_20, V.Undef, b_624.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_624.Get(1))).S("L").V(Call(r2_20, V.Undef, c_625.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_625.Get(1))).S("L").V(Call(r2_20, V.Undef, d_626.Get(0))).S(" ").V(Call(r2_20, V.Undef, d_626.Get(1))).End()));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[30], _ln[30], pth_628, ((V)("none")), ((V)("#c9d2dc")), Call(r2_20, V.Undef, ((V)((w_627 + 1.6)))), ((V)("round"))), postG_59);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[31], _ln[31], pth_628, ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)(w_627))), ((V)("round"))), postG_59);
}
kp_73 = InvokeC(ctx_39, "opponent", ref _mc578[59]);
kpName_74 = InvokeC(ctx_39, "nameOf", ref _mc578[60], kp_73);
keeper_75 = InvokeC(ctx_39, "creature", ref _mc578[61], kp_73, Lit(ref _sh[32], _ln[32], ((V)(0D))));
kick_76 = InvokeC(ctx_39, "creature", ref _mc578[62], GetC(ctx_39, "playerKey", ref _ic566[235]), Lit(ref _sh[33], _ln[33], ((V)(160D))));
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
InvokeC(Arr(Arr(((V)("0")), ((V)("#ffffff"))), Arr(((V)("0.55")), ((V)("#f2f4f8"))), Arr(((V)("1")), ((V)("#c3cad6")))), "forEach", ref _mc578[63], Fn((V _arrowThis636, int _argc629, V q_635, V _a632, V _a633, V _a634, V[] _rest630) => {
return Call(S_17, V.Undef, ((V)("stop")), Lit(ref _sh[38], _ln[38], GetI(q_635, 0), GetI(q_635, 1)), bGr_85);
}, 1, "", true));
bSh_86 = Call(S_17, V.Undef, ((V)("radialGradient")), Lit(ref _sh[39], _ln[39], ((V)("skBallShade")), ((V)("0.42")), ((V)("0.38")), ((V)("0.68"))), bDefs_83);
InvokeC(Arr(Arr(((V)("0.55")), ((V)("#1e1430")), ((V)("0"))), Arr(((V)("1")), ((V)("#1e1430")), ((V)("0.38")))), "forEach", ref _mc578[64], Fn((V _arrowThis644, int _argc637, V q_643, V _a640, V _a641, V _a642, V[] _rest638) => {
return Call(S_17, V.Undef, ((V)("stop")), Lit(ref _sh[40], _ln[40], GetI(q_643, 0), GetI(q_643, 1), GetI(q_643, 2)), bSh_86);
}, 1, "", true));
pent_87 = Fn((V _arrowThis655, int _argc645, V cx_651, V cy_652, V R_653, V rot_654, V[] _rest646) => {
JsStrBuf d_656 = null;
d_656 = JsStrBuf.Local("");
{
double i_657 = 0;
i_657 = 0D;
while (true) {
if (!((i_657 < 5D))) break;
double a_659 = 0;
a_659 = ((ToNum(Add(rot_654, ((V)((i_657 * 72D))))) * System.Math.PI) / 180D);
d_656.S((NumTruthy(i_657) ? "L" : "M")).V(Call(r2_20, V.Undef, Add(cx_651, ((V)((FdLibm.Cos(a_659) * ToNum(R_653))))))).S(" ").V(Call(r2_20, V.Undef, Add(cy_652, ((V)((FdLibm.Sin(a_659) * ToNum(R_653)))))));
i_657++;
}
}
return ((V)(string.Concat(d_656.Str, "Z")));
return default;
}, 4, "", true);
bG_88 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballSlot_63);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[41], _ln[41], ((V)(10D)), ((V)("url(#skBallBody)"))), bG_88);
bRot_89 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[42], _ln[42], ((V)("url(#skBallClip)"))), bG_88);
{
JsStrBuf seams_660 = null;
V patches_661 = default;
seams_660 = new JsStrBuf("");
patches_661 = Call(pent_87, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(3.5)), ((V)((-90D))));
{
double i_662 = 0;
i_662 = 0D;
while (true) {
if (!((i_662 < 5D))) break;
double a_664 = 0;
double o_665 = 0;
Tup v_666 = default;
Tup m_667 = default;
a_664 = ((((-90D) + (i_662 * 72D)) * System.Math.PI) / 180D);
o_665 = ((((-54D) + (i_662 * 72D)) * System.Math.PI) / 180D);
v_666 = new Tup(((V)((FdLibm.Cos(a_664) * 3.5))), ((V)((FdLibm.Sin(a_664) * 3.5))));
m_667 = new Tup(((V)((FdLibm.Cos(a_664) * 6.3))), ((V)((FdLibm.Sin(a_664) * 6.3))));
patches_661 = Add(patches_661, Call(pent_87, V.Undef, ((V)((FdLibm.Cos(o_665) * 9.9))), ((V)((FdLibm.Sin(o_665) * 9.9))), ((V)(3.4)), ((V)((((-54D) + (i_662 * 72D)) + 180D)))));
seams_660.S("M").V(Call(r2_20, V.Undef, v_666.Get(0))).S(" ").V(Call(r2_20, V.Undef, v_666.Get(1))).S("L").V(Call(r2_20, V.Undef, m_667.Get(0))).S(" ").V(Call(r2_20, V.Undef, m_667.Get(1)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc578[65], Fn((V _arrowThis675, int _argc668, V sd_674, V _a671, V _a672, V _a673, V[] _rest669) => {
double b_676 = 0;
b_676 = (a_664 + (ToNum(sd_674) * 0.42));
seams_660.S("M").V(Call(r2_20, V.Undef, m_667.Get(0))).S(" ").V(Call(r2_20, V.Undef, m_667.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((FdLibm.Cos(b_676) * 8.4))))).S(" ").V(Call(r2_20, V.Undef, ((V)((FdLibm.Sin(b_676) * 8.4)))));
return default;
}, 1, "", true));
i_662++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[43], _ln[43], ((V)(seams_660.Str)), ((V)("none")), ((V)("#8d96a6")), ((V)(0.7)), ((V)("round"))), bRot_89);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[44], _ln[44], patches_661, ((V)("#262433")), ((V)("#262433")), ((V)(0.5)), ((V)("round"))), bRot_89);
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
kH_111 = ((V)(0D));
th_112 = ((V)(0D));
kx0_113 = ((V)(0D));
dv_114 = V.Null;
kickReact_115 = 0D;
dotsEl_116 = InvokeC(GV("document", ref _ic566[236]), "createElement", ref _mc578[66], ((V)("div")));
SetC(dotsEl_116, "className", ((V)("yg-pill")), ref _ic566[237]);
SetC(GetC(dotsEl_116, "style", ref _ic566[238]), "cssText", ((V)("position:absolute;left:50%;top:12.5%;transform:translateX(-50%);display:flex;gap:6px;padding:6px 10px;font-size:14px;")), ref _ic566[239]);
GKM_118 = Arr(Arr(((V)(380D)), ((V)(0.32))), Arr(((V)(520D)), ((V)((-0.32)))), Arr(((V)(460D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-0.32)))), Arr(((V)(540D)), ((V)(0.32))), Arr(((V)(420D)), ((V)(0D))));
STEP_119 = 0.17;
STEPMS_120 = 235D;
OPEN_121 = 2D;
gk_122 = Lit(ref _sh[48], _ln[48], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
LX_125 = V.Null;
lieH_127 = Fn((V _arrowThis684, int _argc677, V s_683, V _a680, V _a681, V _a682, V[] _rest678) => {
if (!(Truthy(LX_125))) {
Call(sides_126, V.Undef);
}
return ((V)((Truthy(LX_125) ? ((((ToNum(GetIdx(LX_125, (LtN(s_683, 0D) ? 0D : 1D))) / 100D) - 0.38) * 1.15) - 0.03) : 0D)));
return default;
}, 1, "", true);
Call(GV("setTimeout", ref _ic566[242]), V.Undef, Fn((V _arrowThis700, int _argc694, V _a696, V _a697, V _a698, V _a699, V[] _rest695) => {
IC[] _ic701 = _ic;
if (Truthy(((!(Truthy(LX_125)) ? V.True : V.False) is var _t702 && !Truthy(_t702) ? _t702 : GetC(keeper_75, "I", ref _ic701[241])))) {
Call(sides_126, V.Undef);
}
return default;
}, 0, "", true), ((V)(120D)));
posAt_132 = FnTup((V _arrowThis711, int _argc703, V S1_709, V t_710, V _a707, V _a708, V[] _rest704) => {
IC[] _ic717 = _ic;
V f_712 = default;
double i_713 = 0;
double u_714 = 0;
V A_715 = default;
V B_716 = default;
f_712 = Call(cl_18, V.Undef, ((V)((ToNum(t_710) / DT_91))), ((V)(0D)), ((V)((ToNum(GetLen(GetC(S1_709, "pos", ref _ic717[243]))) - 1.001))));
i_713 = System.Math.Floor(ToNum(f_712));
u_714 = (ToNum(f_712) - i_713);
A_715 = GetIdx(GetC(S1_709, "pos", ref _ic717[244]), i_713);
B_716 = GetIdx(GetC(S1_709, "pos", ref _ic717[245]), (i_713 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetI(A_715, 0), GetI(B_716, 0), ((V)(u_714))), Call(lerp_19, V.Undef, GetI(A_715, 1), GetI(B_716, 1), ((V)(u_714))), Call(lerp_19, V.Undef, GetI(A_715, 2), GetI(B_716, 2), ((V)(u_714))));
return default;
}, 2, "", true);
BALLK_135 = 0.75;
D2R_136 = (System.Math.PI / 180D);
PIV_137 = 0.44;
REACH_138 = 0.8;
pivOf_139 = FnTup((V _arrowThis726, int _argc718, V x_724, V h_725, V _a722, V _a723, V[] _rest719) => {
return new Tup(x_724, Add(h_725, ((V)(PIV_137))));
}, 2, "", true);
pawOf_140 = FnTup((V _arrowThis736, int _argc727, V pv_733, V s_734, V t_735, V _a732, V[] _rest728) => {
return new Tup(Add(GetI(pv_733, 0), ((V)((FdLibm.Sin((ToNum(t_735) * D2R_136)) * REACH_138)))), Add(GetI(pv_733, 1), ((V)((FdLibm.Cos((ToNum(t_735) * D2R_136)) * REACH_138)))));
}, 3, "", true);
kickKey_149 = Fn((V _arrowThis745, int _argc737, V k_743, V a_744, V _a741, V _a742, V[] _rest738) => {
if (string.Equals(phase_96.Str, "aim")) {
Call(release_146, V.Undef, k_743, a_744);
}
return (true ? V.True : V.False);
return default;
}, 2, "", true);
api_150 = NewObj(15).Put("start", Fn((V _self746, int _argc747, V _a749, V _a750, V _a751, V _a752, V[] _rest748) => {
MC[] _mc754 = _mc;
IC[] _ic753 = _ic;
if (_self746.IsNullish) _self746 = GlobalV;
shot_95 = 0D;
SetC(res_94, "length", ((V)(0D)), ref _ic753[246]);
if (Truthy(GetC(YG_16, "pay", ref _ic753[247]))) {
InvokeC(GetC(YG_16, "pay", ref _ic753[248]), "start", ref _mc754[67], ctx_39, Arr(Arr(((V)("goal")), ((V)("goals")), ((V)(2D))), Arr(((V)("corner or top goal")), ((V)("corner or top goals")), ((V)(4D)))));
}
InvokeC(ctx_39, "setScore", ref _mc754[68], ((V)(0D)));
InvokeC(ctx_39, "hearts", ref _mc754[69], ((V)(3D)));
aim_100 = V.Null;
Call(resetShot_129, V.Undef);
return default;
}, 0, "start", false)).Put("down", Fn((V _self755, int _argc756, V p_762, V _a759, V _a760, V _a761, V[] _rest757) => {
IC[] _ic763 = _ic;
if (_self755.IsNullish) _self755 = GlobalV;
if (string.Equals(phase_96.Str, "aim")) {
aim_100 = Lit(ref _sh[49], _ln[49], GetC(p_762, "x", ref _ic763[249]), GetC(p_762, "y", ref _ic763[250]), GetC(p_762, "x", ref _ic763[251]), GetC(p_762, "y", ref _ic763[252]), V.Null, V.Null);
}
return default;
}, 1, "down", false)).Put("move", Fn((V _self764, int _argc765, V p_771, V _a768, V _a769, V _a770, V[] _rest766) => {
IC[] _ic772 = _ic;
if (_self764.IsNullish) _self764 = GlobalV;
if (Truthy(aim_100)) {
SetC(aim_100, "x", GetC(p_771, "x", ref _ic772[253]), ref _ic772[254]);
SetC(aim_100, "y", GetC(p_771, "y", ref _ic772[255]), ref _ic772[256]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self773, int _argc774, V p_780, V _a777, V _a778, V _a779, V[] _rest775) => {
IC[] _ic783 = _ic;
V pp_781 = default;
V S0_782 = default;
if (_self773.IsNullish) _self773 = GlobalV;
if (!(Truthy(aim_100))) {
return default;
}
if (Truthy(p_780)) {
SetC(aim_100, "x", GetC(p_780, "x", ref _ic783[257]), ref _ic783[258]);
SetC(aim_100, "y", GetC(p_780, "y", ref _ic783[259]), ref _ic783[260]);
}
pp_781 = (GetC(aim_100, "force", ref _ic783[261]) is var _t784 && Truthy(_t784) ? _t784 : Call(pullOf_133, V.Undef, Lit(ref _sh[50], _ln[50], ((V)((ToNum(GetC(aim_100, "x", ref _ic783[262])) - ToNum(GetC(aim_100, "x0", ref _ic783[263]))))), ((V)((ToNum(GetC(aim_100, "y", ref _ic783[264])) - ToNum(GetC(aim_100, "y0", ref _ic783[265]))))))));
S0_782 = GetC(aim_100, "S", ref _ic783[266]);
if ((!(Truthy(pp_781)) || !string.Equals(phase_96.Str, "aim"))) {
aim_100 = V.Null;
Call(drawPath_134, V.Undef, V.Null);
return default;
}
Call(release_146, V.Undef, GetC(pp_781, "k", ref _ic783[267]), GetC(pp_781, "a", ref _ic783[268]), S0_782);
return default;
}, 1, "up", false)).Put("key", Fn((V _self785, int _argc786, V k_792, V dn_793, V _a790, V _a791, V[] _rest787) => {
if (_self785.IsNullish) _self785 = GlobalV;
if (!(Truthy(dn_793))) {
return default;
}
if ((SEqS(k_792, "ArrowUp") || SEqS(k_792, " "))) {
return Call(kickKey_149, V.Undef, ((V)(0.3)), ((V)(0D)));
}
if (SEqS(k_792, "ArrowLeft")) {
return Call(kickKey_149, V.Undef, ((V)(0.4)), ((V)((-0.55))));
}
if (SEqS(k_792, "ArrowRight")) {
return Call(kickKey_149, V.Undef, ((V)(0.4)), ((V)(0.55)));
}
return default;
}, 2, "key", false)).Put("_aim", Fn((V _arrowThis802, int _argc794, V k_800, V a_801, V _a798, V _a799, V[] _rest795) => {
aim_100 = Lit(ref _sh[52], _ln[52], ((V)((ToNum(W_42) * 0.6))), ((V)((ToNum(H_43) * 0.35))), ((V)(((ToNum(W_42) * 0.6) - (ToNum(a_801) * 60D)))), ((V)((((ToNum(H_43) * 0.35) + 16D) + (ToNum(k_800) * PULL_90)))), Lit(ref _sh[51], _ln[51], k_800, a_801), V.Null);
return default;
}, 2, "_aim", true)).Put("_shoot", Fn((V _arrowThis811, int _argc803, V k_809, V a_810, V _a807, V _a808, V[] _rest804) => {
if (string.Equals(phase_96.Str, "aim")) {
Call(release_146, V.Undef, k_809, (a_810.IsNullish ? ((V)(0D)) : a_810));
}
return default;
}, 2, "_shoot", true)).Put("_sim", Fn((V _arrowThis820, int _argc812, V k_818, V a_819, V _a816, V _a817, V[] _rest813) => {
MC[] _mc832 = _mc;
IC[] _ic822 = _ic;
V S1_821 = default;
S1_821 = Call(sim_131, V.Undef, k_818, a_819);
return Lit(ref _sh[53], _ln[53], GetC(S1_821, "res", ref _ic822[269]), (GetC(S1_821, "cross", ref _ic822[270]) is var _t833 && !Truthy(_t833) ? _t833 : InvokeC(GetC(S1_821, "cross", ref _ic822[271]), "map", ref _mc832[71], Fn((V _arrowThis830, int _argc823, V v_829, V _a826, V _a827, V _a828, V[] _rest824) => {
MC[] _mc831 = _mc;
return ((V)(ToNum(InvokeC(v_829, "toFixed", ref _mc831[70], ((V)(2D))))));
}, 1, "", true))), (GetC(S1_821, "kAt", ref _ic822[272]) is var _t843 && !Truthy(_t843) ? _t843 : InvokeC(GetC(S1_821, "kAt", ref _ic822[273]), "map", ref _mc832[73], Fn((V _arrowThis841, int _argc834, V v_840, V _a837, V _a838, V _a839, V[] _rest835) => {
MC[] _mc842 = _mc;
return ((V)(ToNum(InvokeC(v_840, "toFixed", ref _mc842[72], ((V)(2D))))));
}, 1, "", true))), ((V)(ToNum(InvokeC(GetC(S1_821, "tK", ref _ic822[274]), "toFixed", ref _mc832[74], ((V)(2D)))))));
return default;
}, 2, "_sim", true)).Put("_skill", Fn((V _arrowThis851, int _argc844, V v_850, V _a847, V _a848, V _a849, V[] _rest845) => {
skill_102 = v_850;
return default;
}, 1, "_skill", true)).Put("_state", Fn((V _arrowThis858, int _argc852, V _a854, V _a855, V _a856, V _a857, V[] _rest853) => {
MC[] _mc859 = _mc;
IC[] _ic869 = _ic;
return Lit(ref _sh[55], _ln[55], ((V)(phase_96.Str)), ((V)(shot_95)), InvokeC(res_94, "slice", ref _mc859[75]), (ball_99 is var _t870 && !Truthy(_t870) ? _t870 : InvokeC(Arr(GetC(ball_99, "x", ref _ic869[275]), GetC(ball_99, "y", ref _ic869[276]), GetC(ball_99, "z", ref _ic869[277])), "map", ref _mc859[77], Fn((V _arrowThis867, int _argc860, V v_866, V _a863, V _a864, V _a865, V[] _rest861) => {
MC[] _mc868 = _mc;
return ((V)(ToNum(InvokeC(v_866, "toFixed", ref _mc868[76], ((V)(2D))))));
}, 1, "", true))), (dv_114 is var _t871 && !Truthy(_t871) ? _t871 : Lit(ref _sh[54], _ln[54], GetC(dv_114, "kind", ref _ic869[278]), GetC(dv_114, "s", ref _ic869[279]), ((V)(ToNum(InvokeC(GetC(dv_114, "x", ref _ic869[280]), "toFixed", ref _mc859[78], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(dv_114, "h", ref _ic869[281]), "toFixed", ref _mc859[79], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(dv_114, "t", ref _ic869[282]), "toFixed", ref _mc859[80], ((V)(1D)))))))));
}, 0, "_state", true)).Put("_ready", Fn((V _arrowThis878, int _argc872, V _a874, V _a875, V _a876, V _a877, V[] _rest873) => {
return ((string.Equals(phase_96.Str, "aim") && !(Truthy(aim_100))) ? V.True : V.False);
}, 0, "_ready", true)).Put("_sides", Fn((V _arrowThis885, int _argc879, V _a881, V _a882, V _a883, V _a884, V[] _rest880) => {
return LX_125;
}, 0, "_sides", true)).Put("celebrate", Fn((V _self886, int _argc887, V st_893, V _a890, V _a891, V _a892, V[] _rest888) => {
MC[] _mc894 = _mc;
if (_self886.IsNullish) _self886 = GlobalV;
InvokeC(kick_76, "play", ref _mc894[81], ((V)((GeN(st_893, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self895, int _argc896, V _a898, V _a899, V _a900, V _a901, V[] _rest897) => {
MC[] _mc902 = _mc;
if (_self895.IsNullish) _self895 = GlobalV;
InvokeC(aimL_65, "remove", ref _mc902[82]);
InvokeC(ballL_61, "remove", ref _mc902[83]);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self903, int _argc904, V dt_910, V t_911, V _a908, V _a909, V[] _rest905) => {
MC[] _mc925 = _mc;
IC[] _ic921 = _ic;
double ts_912 = 0;
V KE_913 = default;
Tup s_914 = default;
double r_915 = 0;
V inG_916 = default;
V front_917 = default;
Tup g0_918 = default;
V hk_919 = default;
if (_self903.IsNullish) _self903 = GlobalV;
tNow_98 = t_911;
ts_912 = (ToNum(t_911) - ToNum(ph0_97));
if (string.Equals(phase_96.Str, "aim")) {
V pp_920 = default;
pp_920 = V.Null;
if (Truthy(aim_100)) {
pp_920 = (GetC(aim_100, "force", ref _ic921[283]) is var _t922 && Truthy(_t922) ? _t922 : Call(pullOf_133, V.Undef, Lit(ref _sh[56], _ln[56], ((V)((ToNum(GetC(aim_100, "x", ref _ic921[284])) - ToNum(GetC(aim_100, "x0", ref _ic921[285]))))), ((V)((ToNum(GetC(aim_100, "y", ref _ic921[286])) - ToNum(GetC(aim_100, "y0", ref _ic921[287]))))))));
SetC(aim_100, "p", pp_920, ref _ic921[288]);
SetC(aim_100, "S", (Truthy(pp_920) ? (Truthy(((GetC(aim_100, "S", ref _ic921[292]) is var _t923 && !Truthy(_t923) ? _t923 : (SEq(GetC(GetC(aim_100, "S", ref _ic921[293]), "k", ref _ic921[294]), GetC(pp_920, "k", ref _ic921[295])) ? V.True : V.False)) is var _t924 && !Truthy(_t924) ? _t924 : (SEq(GetC(GetC(aim_100, "S", ref _ic921[296]), "a", ref _ic921[297]), GetC(pp_920, "a", ref _ic921[298])) ? V.True : V.False))) ? GetC(aim_100, "S", ref _ic921[289]) : Call(sim_131, V.Undef, GetC(pp_920, "k", ref _ic921[290]), GetC(pp_920, "a", ref _ic921[291]))) : V.Null), ref _ic921[299]);
Call(drawPath_134, V.Undef, GetC(aim_100, "S", ref _ic921[300]));
}
wind_104 = Call(lerp_19, V.Undef, wind_104, ((V)((Truthy(pp_920) ? (0.35 + (0.65 * ToNum(GetC(pp_920, "k", ref _ic921[301])))) : 0D))), ((V)((1D - Pow(0.002, ToNum(dt_910))))));
SetC(kick_76, "wx", ((V)((ToNum(RUN0_77.Get(0)) - (0.08 * ToNum(wind_104))))), ref _ic921[302]);
SetC(kick_76, "wz", ((V)((ToNum(RUN0_77.Get(1)) - (0.1 * ToNum(wind_104))))), ref _ic921[303]);
InvokeC(kick_76, "yaw", ref _mc925[84], ((V)((160D + (6D * FdLibm.Sin((ToNum(t_911) / 900D)))))));
InvokeC(kick_76, "pose", ref _mc925[85], Lit(ref _sh[57], _ln[57], ((V)((0.1 * ToNum(wind_104)))), ((V)(((-4D) * ToNum(wind_104)))), ((V)((25D + (45D * ToNum(wind_104))))), ((V)((20D + (35D * ToNum(wind_104))))), ((V)((2D * ToNum(wind_104))))));
} else {
if (string.Equals(phase_96.Str, "run")) {
V u_926 = default;
double PL_927 = 0;
double e_928 = 0;
double ee_929 = 0;
u_926 = Call(cl_18, V.Undef, ((V)((ts_912 / RUN_93))), ((V)(0D)), ((V)(1D)));
PL_927 = 0.78;
e_928 = (LtN(u_926, PL_927) ? (ToNum(u_926) / PL_927) : 1D);
ee_929 = ((e_928 * e_928) * (1.6 - (0.6 * e_928)));
SetC(kick_76, "wx", Call(lerp_19, V.Undef, GetI(runFrom_101, 0), KICKAT_78.Get(0), ((V)(ee_929))), ref _ic921[304]);
SetC(kick_76, "wz", Call(lerp_19, V.Undef, GetI(runFrom_101, 1), KICKAT_78.Get(1), ((V)(ee_929))), ref _ic921[305]);
InvokeC(kick_76, "yaw", ref _mc925[86], Call(lerp_19, V.Undef, ((V)(150D)), ((V)(168D)), ((V)(e_928))));
if (LtN(u_926, PL_927)) {
double ph_930 = 0;
double sn_931 = 0;
double up_932 = 0;
ph_930 = ((e_928 * System.Math.PI) * 3D);
sn_931 = FdLibm.Sin(ph_930);
up_932 = System.Math.Abs(sn_931);
InvokeC(kick_76, "pose", ref _mc925[87], Lit(ref _sh[58], _ln[58], ((V)((9D + (3D * e_928)))), ((V)((0.05 - (0.1 * up_932)))), ((V)((4D * up_932))), ((V)((Max(0D, sn_931) * 7D))), ((V)((Max(0D, (-sn_931)) * 7D))), ((V)((35D - (45D * sn_931)))), ((V)((35D + (45D * sn_931)))), ((V)((4D * sn_931)))));
} else {
V v_933 = default;
v_933 = Call(SM_53, V.Undef, ((V)(((ToNum(u_926) - PL_927) / (1D - PL_927)))));
InvokeC(kick_76, "pose", ref _mc925[88], Lit(ref _sh[59], _ln[59], Call(lerp_19, V.Undef, ((V)(12D)), ((V)((-7D))), v_933), ((V)((0.1 * ToNum(v_933)))), ((V)(0D)), ((V)((10D * ToNum(v_933)))), Call(lerp_19, V.Undef, ((V)(35D)), ((V)(95D)), v_933), Call(lerp_19, V.Undef, ((V)(35D)), ((V)(55D)), v_933), ((V)(((-6D) * ToNum(v_933))))));
}
if (GeN(u_926, 1D)) {
Call(launch_147, V.Undef);
ph0_97 = t_911;
}
} else {
double kt_934 = 0;
double rk_935 = 0;
kt_934 = (ToNum(t_911) - ToNum(kickT_108));
rk_935 = (Truthy(outcome_103) ? (ToNum(t_911) - ToNum(ph0_97)) : 0D);
if ((!(Truthy(outcome_103)) || (rk_935 < 250D))) {
InvokeC(kick_76, "pose", ref _mc925[89], Call(track_21, V.Undef, Arr(Arr(((V)(0D)), Lit(ref _sh[60], _ln[60], ((V)(14D)), ((V)((-0.1))), ((V)(5D)), ((V)(12D)), ((V)(105D)), ((V)((-15D))), ((V)(7D)))), Arr(((V)(110D)), Lit(ref _sh[61], _ln[61], ((V)(10D)), ((V)((-0.04))), ((V)(7D)), ((V)(8D)), ((V)(90D)), ((V)(10D)), ((V)(5D)))), Arr(((V)(300D)), Lit(ref _sh[62], _ln[62], ((V)(4D)), ((V)(0.06)), ((V)(0D)), ((V)(1D)), ((V)(30D)), ((V)(20D)), ((V)(0D)))), Arr(((V)(520D)), Lit(ref _sh[63], _ln[63], ((V)(2D)), ((V)(0D)), ((V)(15D)), ((V)(15D))))), ((V)(kt_934))));
InvokeC(kick_76, "yaw", ref _mc925[90], Call(lerp_19, V.Undef, ((V)(168D)), ((V)(176D)), Call(cl_18, V.Undef, ((V)((kt_934 / 300D))), ((V)(0D)), ((V)(1D)))));
} else {
V tu_936 = default;
double r_937 = 0;
tu_936 = Call(SM_53, V.Undef, Call(cl_18, V.Undef, ((V)(((rk_935 - 250D) / 380D))), ((V)(0D)), ((V)(1D))));
r_937 = (rk_935 - 630D);
InvokeC(kick_76, "yaw", ref _mc925[91], Call(lerp_19, V.Undef, ((V)(176D)), ((V)(360D)), tu_936));
if ((r_937 < 0D)) {
InvokeC(kick_76, "pose", ref _mc925[92], Lit(ref _sh[64], _ln[64], ((V)((3D * FdLibm.Sin((ToNum(tu_936) * System.Math.PI))))), ((V)(20D)), ((V)(20D))));
} else {
if (SEqS(outcome_103, "goal")) {
double J_938 = 0;
double n_939 = 0;
double q_940 = 0;
double sd_941 = 0;
double up_942 = 0;
J_938 = 430D;
n_939 = System.Math.Floor((r_937 / J_938));
q_940 = ((r_937 % J_938) / J_938);
sd_941 = (NumTruthy((n_939 % 2D)) ? 1D : (-1D));
up_942 = FdLibm.Sin((q_940 * System.Math.PI));
SetC(kick_76, "wx", Add(KICKAT_78.Get(0), ((V)((ToNum(Call(lerp_19, V.Undef, ((V)((-sd_941))), ((V)(sd_941)), Call(SM_53, V.Undef, ((V)(q_940))))) * 0.16)))), ref _ic921[306]);
InvokeC(kick_76, "pose", ref _mc925[93], Lit(ref _sh[65], _ln[65], ((V)((20D * up_942))), ((V)((((q_940 < 0.12) || (q_940 > 0.88)) ? 0.12 : ((-0.08) * up_942)))), ((V)(((sd_941 * 9D) * up_942))), ((V)((118D + (12D * FdLibm.Sin((r_937 / 90D)))))), ((V)((118D - (12D * FdLibm.Sin((r_937 / 90D)))))), ((V)((4D * up_942))), ((V)((4D * up_942))), ((V)(1D)), ((V)(1D)), ((V)(0.7))));
} else {
if (!(NumTruthy(kickReact_115))) {
kickReact_115 = 1D;
InvokeC(kick_76, "play", ref _mc925[94], ((V)("sob")));
}
InvokeC(kick_76, "pose", ref _mc925[95], NewObj(0).V);
}
}
}
}
}
KE_913 = V.Null;
if (!(Truthy(dv_114))) {
kH_111 = ((V)(0D));
th_112 = ((V)(0D));
if (((!(Truthy(GetC(gk_122, "on", ref _ic921[307]))) && string.Equals(phase_96.Str, "aim")) && Ge(((V)((ToNum(t_911) - ToNum(GetC(gk_122, "at", ref _ic921[308]))))), ((System.Math.Abs((ToNum(GetC(gk_122, "to", ref _ic921[310])) - ToNum(kx_110))) < 0.01) ? GetI(GetK(GKM_118, GetC(gk_122, "i", ref _ic921[309])), 0) : ((V)(20D)))))) {
if ((System.Math.Abs((ToNum(GetC(gk_122, "to", ref _ic921[311])) - ToNum(kx_110))) < 0.01)) {
SetC(gk_122, "to", GetI(GetK(GKM_118, GetC(gk_122, "i", ref _ic921[312])), 1), ref _ic921[313]);
SetC(gk_122, "i", ((V)((ToNum(Add(GetC(gk_122, "i", ref _ic921[314]), ((V)(1D)))) % ToNum(GetLen(GKM_118))))), ref _ic921[315]);
}
Call(gkStep_123, V.Undef, t_911, ((V)(STEP_119)), ((V)(STEPMS_120)));
}
KE_913 = Call(gkPose_124, V.Undef, t_911);
kx0_113 = kx_110;
if ((string.Equals(phase_96.Str, "run") && !(Truthy(GetC(gk_122, "on", ref _ic921[316]))))) {
V h_943 = default;
double up_944 = 0;
h_943 = Call(cl_18, V.Undef, ((V)((((ts_912 - RUN_93) + 190D) / 190D))), ((V)(0D)), ((V)(1D)));
up_944 = FdLibm.Sin((ToNum(h_943) * System.Math.PI));
SetC(KE_913, "sq", ((V)(((0.1 + (0.05 * ToNum(h_943))) - (0.12 * up_944)))), ref _ic921[317]);
SetC(KE_913, "lift", ((V)((5D * up_944))), ref _ic921[318]);
SetC(KE_913, "stL", ((V)(((-OPEN_121) - ToNum(h_943)))), ref _ic921[319]);
SetC(KE_913, "stR", Add(((V)(OPEN_121)), h_943), ref _ic921[320]);
SetC(KE_913, "footL", SetC(KE_913, "footR", ((V)((1.5 * up_944))), ref _ic921[321]), ref _ic921[322]);
SetC(KE_913, "armL", SetC(KE_913, "armR", ((V)((62D + (12D * ToNum(h_943))))), ref _ic921[323]), ref _ic921[324]);
}
} else {
if (Truthy((outcome_103 is var _t945 && !Truthy(_t945) ? _t945 : (((ToNum(t_911) - ToNum(ph0_97)) >= 1350D) ? V.True : V.False)))) {
double g_946 = 0;
V u_947 = default;
V sd_948 = default;
double g0_949 = 0;
g_946 = ((ToNum(t_911) - ToNum(ph0_97)) - 1350D);
u_947 = Call(cl_18, V.Undef, ((V)((g_946 / 480D))), ((V)(0D)), ((V)(1D)));
sd_948 = GetC(dv_114, "s", ref _ic921[325]);
if (GetC(dv_114, "up", ref _ic921[326]).IsNullish) {
SetC(dv_114, "up", kx_110, ref _ic921[327]);
InvokeC(keeper_75, "play", ref _mc925[96], ((V)("idle")));
SetC(gk_122, "on", ((V)(0D)), ref _ic921[328]);
SetC(gk_122, "to", ((V)(0D)), ref _ic921[329]);
SetC(gk_122, "n", ((V)(Max(1D, System.Math.Ceiling((System.Math.Abs(ToNum(kx_110)) / 0.4))))), ref _ic921[330]);
}
g0_949 = (Truthy(sd_948) ? 480D : 0D);
if ((g_946 < g0_949)) {
th_112 = ((V)(((ToNum(sd_948) * 88D) * (1D - ToNum(Call(SM_53, V.Undef, u_947))))));
kH_111 = ((V)(((ToNum(Call(lieH_127, V.Undef, sd_948)) * (1D - ToNum(Call(SM_53, V.Undef, u_947)))) + (0.05 * FdLibm.Sin((ToNum(u_947) * System.Math.PI))))));
kx_110 = GetC(dv_114, "up", ref _ic921[331]);
KE_913 = Lit(ref _sh[66], _ln[66], ((V)(((0.22 * FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)((ToNum(u_947) * 1.2))), ((V)(0D)), ((V)(1D)))) * System.Math.PI))) + (0.1 * ToNum(u_947))))), ((V)(((-OPEN_121) * ToNum(u_947)))), ((V)((OPEN_121 * ToNum(u_947)))), Call(lerp_19, V.Undef, ((V)(135D)), ((V)(62D)), u_947), Call(lerp_19, V.Undef, ((V)(135D)), ((V)(62D)), u_947), ((V)((5D * (1D - ToNum(u_947))))), ((V)((5D * (1D - ToNum(u_947))))));
} else {
th_112 = ((V)(0D));
kH_111 = ((V)(0D));
if (((!(Truthy(GetC(gk_122, "on", ref _ic921[332]))) && !(Truthy(Call(gkStep_123, V.Undef, t_911, ((V)(0.42)), ((V)(Min(235D, ((1310D - g0_949) / ToNum(GetC(gk_122, "n", ref _ic921[333])))))))))) && Lt(GetC(gk_122, "at", ref _ic921[334]), ph0_97))) {
SetC(gk_122, "at", t_911, ref _ic921[335]);
}
KE_913 = Call(gkPose_124, V.Undef, t_911);
}
} else {
double tt_950 = 0;
V u_951 = default;
double e_952 = 0;
V f_953 = default;
V side_954 = default;
V ld_955 = default;
tt_950 = ((ToNum(t_911) - ToNum(GetC(dv_114, "at", ref _ic921[336]))) / 1000D);
u_951 = Call(cl_18, V.Undef, ((V)(((tt_950 - ToNum(GetC(dv_114, "t0", ref _ic921[337]))) / ToNum(GetC(dv_114, "dur", ref _ic921[338]))))), ((V)(0D)), ((V)(1D)));
e_952 = (1D - Pow((1D - ToNum(u_951)), 2.4));
f_953 = Call(cl_18, V.Undef, ((V)(((tt_950 - ToNum(GetC(dv_114, "tK", ref _ic921[339]))) / 0.32))), ((V)(0D)), ((V)(1D)));
side_954 = GetC(dv_114, "s", ref _ic921[340]);
ld_955 = Call(cl_18, V.Undef, ((V)((((tt_950 - ToNum(GetC(dv_114, "t0", ref _ic921[341]))) + 0.09) / 0.09))), ((V)(0D)), ((V)(1D)));
if (Lt(((V)(tt_950)), GetC(dv_114, "t0", ref _ic921[342]))) {
KE_913 = Lit(ref _sh[67], _ln[67], ((V)((0.15 + (0.09 * ToNum(ld_955))))), ((V)(((-OPEN_121) - 1D))), ((V)((OPEN_121 + 1D))), ((V)((74D - (34D * ToNum(ld_955))))), ((V)((74D - (34D * ToNum(ld_955))))));
kx_110 = Call(lerp_19, V.Undef, kx_110, Add(kx_110, ((V)((ToNum((side_954 is var _t956 && Truthy(_t956) ? _t956 : ((V)(0D)))) * 0.04)))), ((V)((ToNum(ld_955) * 0.2))));
} else {
double land_957 = 0;
V ext_958 = default;
kx_110 = Add(Call(lerp_19, V.Undef, GetI(GetC(dv_114, "from", ref _ic921[343]), 0), GetC(dv_114, "x", ref _ic921[344]), ((V)(e_952))), ((V)(((ToNum(side_954) * 0.16) * ToNum(f_953)))));
land_957 = ((GtN(f_953, 0D) && LtN(f_953, 1D)) ? (FdLibm.Sin((ToNum(f_953) * System.Math.PI)) * 0.06) : 0D);
kH_111 = (LtN(u_951, 1D) ? ((V)((ToNum(GetC(dv_114, "h", ref _ic921[345])) * FdLibm.Sin(((e_952 * System.Math.PI) / 2D))))) : Add(Call(lerp_19, V.Undef, GetC(dv_114, "h", ref _ic921[346]), (Truthy(side_954) ? Call(lieH_127, V.Undef, side_954) : ((V)(0D))), ((V)((ToNum(f_953) * ToNum(f_953))))), ((V)((GtN(f_953, 0.7) ? land_957 : 0D)))));
th_112 = (Truthy(side_954) ? Add(Call(lerp_19, V.Undef, ((V)(0D)), GetC(dv_114, "t", ref _ic921[347]), ((V)(e_952))), ((V)((((ToNum(side_954) * 88D) - ToNum(GetC(dv_114, "t", ref _ic921[348]))) * ToNum(Call(SM_53, V.Undef, f_953)))))) : ((V)(0D)));
ext_958 = (Truthy(side_954) ? Lit(ref _sh[68], _ln[68], ((V)((40D + (95D * e_952)))), ((V)((40D + (95D * e_952)))), ((V)(((LtN(side_954, 0D) ? 3D : 7D) * e_952))), ((V)(((LtN(side_954, 0D) ? 7D : 3D) * e_952))), ((V)(((-0.1) * e_952))), ((V)(0D))) : Lit(ref _sh[69], _ln[69], ((V)((40D + (95D * e_952)))), ((V)((40D + (95D * e_952)))), ((V)((5D * e_952))), ((V)((5D * e_952))), ((V)(((-0.07) * e_952)))));
KE_913 = Object_assign(ext_958, ((SEqS(outcome_103, "goal") && GtN(f_953, 0.5)) ? Lit(ref _sh[70], _ln[70], ((V)(1D)), ((V)(0.6))) : ((SEqS(outcome_103, "miss") && GtN(f_953, 0.6)) ? Lit(ref _sh[71], _ln[71], ((V)(1D)), ((V)(0.8))) : Lit(ref _sh[72], _ln[72], ((V)(e_952)), ((V)(e_952))))));
}
if (((Gt(((V)(tt_950)), GetC(dv_114, "t0", ref _ic921[349])) && Lt(((V)(tt_950)), Add(GetC(dv_114, "tK", ref _ic921[350]), ((V)(0.1))))) && Gt(t_911, dropAt_109))) {
double hp_959 = 0;
dropAt_109 = Add(t_911, ((V)(110D)));
hp_959 = (ToNum(GetC(keeper_75, "y", ref _ic921[351])) - (ToNum(GetC(keeper_75, "size", ref _ic921[352])) * 0.8));
Invoke(ctx_39, "burst", Add(GetC(keeper_75, "x", ref _ic921[353]), ((V)((((ToNum(InvokeC(GV("Math", ref _ic921[354]), "random", ref _mc925[97])) - 0.5) * ToNum(GetC(keeper_75, "size", ref _ic921[355]))) * 0.5)))), ((V)(hp_959)), ((V)("drop")), ((V)(1D)), Lit(ref _sh[73], _ln[73], ((V)(50D)), ((V)(0.5)), fxG_64));
}
}
}
InvokeC(keeper_75, "pose", ref _mc925[98], KE_913);
Call(place_128, V.Undef);
if (Truthy((GetC(ball_99, "S", ref _ic921[356]) is var _t960 && !Truthy(_t960) ? _t960 : (!(Truthy(GetC(ball_99, "live", ref _ic921[357]))) ? V.True : V.False)))) {
double tt_961 = 0;
Tup p_962 = default;
V touch_963 = default;
tt_961 = ((ToNum(t_911) - ToNum(GetC(ball_99, "tl", ref _ic921[358]))) / 1000D);
p_962 = CallT(posAt_132, V.Undef, GetC(ball_99, "S", ref _ic921[359]), ((V)(tt_961)));
SetC(ball_99, "x", p_962.Get(0), ref _ic921[360]);
SetC(ball_99, "y", p_962.Get(1), ref _ic921[361]);
SetC(ball_99, "z", p_962.Get(2), ref _ic921[362]);
SetC(ball_99, "spin", ((V)((tt_961 * 16D))), ref _ic921[363]);
touch_963 = (dv_114 is var _t964 && !Truthy(_t964) ? _t964 : (((SEqS(GetC(dv_114, "kind", ref _ic921[364]), "save") || SEqS(GetC(dv_114, "kind", ref _ic921[365]), "tip")) || SEqS(GetC(dv_114, "kind", ref _ic921[366]), "block")) ? V.True : V.False));
if (Truthy((touch_963 is var _t965 && !Truthy(_t965) ? _t965 : (!(Truthy(outcome_103)) ? V.True : V.False)))) {
double lead_966 = 0;
lead_966 = (ToNum(GetC(dv_114, "tK", ref _ic921[367])) - tt_961);
if ((lead_966 < 0.07)) {
Tup sn_967 = default;
V w_968 = default;
if (!(Truthy(GetC(ball_99, "snap", ref _ic921[368])))) {
SetC(ball_99, "snap", Call(rigPaw_145, V.Undef, (SEqS(GetC(dv_114, "kind", ref _ic921[370]), "block") ? ((V)(0D)) : GetC(dv_114, "s", ref _ic921[369]))), ref _ic921[371]);
}
sn_967 = CallT(rigPaw_145, V.Undef, (SEqS(GetC(dv_114, "kind", ref _ic921[373]), "block") ? ((V)(0D)) : GetC(dv_114, "s", ref _ic921[372])));
w_968 = Call(SM_53, V.Undef, ((V)((1D - (Max(0D, lead_966) / 0.07)))));
SetC(ball_99, "x", Call(lerp_19, V.Undef, GetC(ball_99, "x", ref _ic921[374]), sn_967.Get(0), w_968), ref _ic921[375]);
SetC(ball_99, "y", Call(lerp_19, V.Undef, GetC(ball_99, "y", ref _ic921[376]), sn_967.Get(1), w_968), ref _ic921[377]);
}
if (Ge(((V)(tt_961)), GetC(dv_114, "tK", ref _ic921[378]))) {
V bz_969 = default;
Tup s_970 = default;
bz_969 = GetC(ball_99, "z", ref _ic921[379]);
SetC(ball_99, "live", ((V)(1D)), ref _ic921[380]);
SetC(ball_99, "z", ((V)((KZ_52 - 0.02))), ref _ic921[381]);
SetC(ball_99, "vz", ((V)(((-2.2) - ToNum(InvokeC(GV("Math", ref _ic921[382]), "random", ref _mc925[99]))))), ref _ic921[383]);
SetC(ball_99, "vx", ((V)((ToNum((GetC(dv_114, "s", ref _ic921[384]) is var _t971 && Truthy(_t971) ? _t971 : ((V)((LtN(InvokeC(GV("Math", ref _ic921[385]), "random", ref _mc925[100]), 0.5) ? (-1D) : 1D))))) * ToNum(Add(((V)(1.6)), InvokeC(GV("Math", ref _ic921[386]), "random", ref _mc925[101])))))), ref _ic921[387]);
SetC(ball_99, "vy", ((V)((SEqS(GetC(dv_114, "kind", ref _ic921[388]), "tip") ? 3.2 : 2.2))), ref _ic921[389]);
SetC(ball_99, "st", ((V)("out")), ref _ic921[390]);
Call(settle_148, V.Undef, (false ? V.True : V.False), ((V)("Saved!")), ((V)("#8fe0ff")));
InvokeC(SFX_22, "thud", ref _mc925[102]);
s_970 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic921[391]), GetC(ball_99, "y", ref _ic921[392]), GetC(ball_99, "z", ref _ic921[393]));
Invoke(ctx_39, "burst", s_970.Get(0), s_970.Get(1), ((V)("star")), ((V)(7D)), Lit(ref _sh[74], _ln[74], ((V)(120D)), ((V)(0.4)), fxG_64, ((V)("#ffffff"))));
}
}
while (((!(Truthy(GetC(ball_99, "live", ref _ic921[394]))) && Lt(GetC(ball_99, "fired", ref _ic921[395]), GetLen(GetC(GetC(ball_99, "S", ref _ic921[396]), "ev", ref _ic921[397])))) && LeN(GetI(GetK(GetC(GetC(ball_99, "S", ref _ic921[398]), "ev", ref _ic921[399]), GetC(ball_99, "fired", ref _ic921[400])), 0), tt_961))) {
V e_972 = default;
e_972 = GetI(GetIdx(GetC(GetC(ball_99, "S", ref _ic921[401]), "ev", ref _ic921[402]), IncM(ball_99, "fired", 1D, false)), 1);
if (SEqS(e_972, "goal")) {
SetC(ball_99, "st", ((V)("net")), ref _ic921[403]);
bulge_71 = Lit(ref _sh[75], _ln[75], GetC(ball_99, "x", ref _ic921[404]), GetC(ball_99, "y", ref _ic921[405]), ((V)(1D)), t_911);
InvokeC(SFX_22, "swish", ref _mc925[103]);
Call(settle_148, V.Undef, (true ? V.True : V.False));
} else {
if ((SEqS(e_972, "post") || SEqS(e_972, "bar"))) {
SetC(ball_99, "st", ((V)("out")), ref _ic921[406]);
InvokeC(SFX_22, "clang", ref _mc925[104]);
Call(settle_148, V.Undef, (false ? V.True : V.False), ((V)((SEqS(e_972, "bar") ? "Off the bar!" : "Off the post!"))));
} else {
if ((SEqS(e_972, "wide") || SEqS(e_972, "over"))) {
SetC(ball_99, "st", ((V)("out")), ref _ic921[407]);
Call(settle_148, V.Undef, (false ? V.True : V.False), ((V)((SEqS(e_972, "over") ? "Over the bar!" : "Wide!"))));
} else {
if ((SEqS(e_972, "bounce") && Gt(t_911, quietAt_106))) {
InvokeC(SFX_22, "thud", ref _mc925[105]);
quietAt_106 = Add(t_911, ((V)(150D)));
}
}
}
}
}
} else {
if (Truthy(GetC(ball_99, "live", ref _ic921[408]))) {
double n_973 = 0;
n_973 = 3D;
{
double i_974 = 0;
i_974 = 0D;
while (true) {
if (!((i_974 < n_973))) break;
Call(stepB_130, V.Undef, ball_99, ((V)((ToNum(dt_910) / n_973))), ((V)(0D)), V.Null);
i_974++;
}
}
OpSetC(ball_99, "spin", 0, ((V)((ToNum(dt_910) * 14D))), ref _ic921[409]);
}
}
Call(drawNet_72, V.Undef, t_911);
s_914 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic921[410]), GetC(ball_99, "y", ref _ic921[411]), GetC(ball_99, "z", ref _ic921[412]));
r_915 = ((BR_50 * ToNum(s_914.Get(2))) * BALLK_135);
inG_916 = (GtN(GetC(ball_99, "z", ref _ic921[413]), (GZ_47 - 0.02)) ? V.True : V.False);
front_917 = (LtN(GetC(ball_99, "z", ref _ic921[414]), (KZ_52 - 0.02)) ? V.True : V.False);
if (Truthy(inG_916)) {
if (!SEq(GetC(bG_88, "parentNode", ref _ic921[415]), ballSlotBack_60)) {
InvokeC(ballSlotBack_60, "appendChild", ref _mc925[106], bG_88);
}
} else {
if (!SEq(GetC(bG_88, "parentNode", ref _ic921[416]), ballSlot_63)) {
InvokeC(ballSlot_63, "appendChild", ref _mc925[107], bG_88);
}
}
SetC(GetC(ballL_61, "style", ref _ic921[417]), "zIndex", ((V)((Truthy(front_917) ? 2D : 0D))), ref _ic921[418]);
InvokeC(bG_88, "setAttribute", ref _mc925[109], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, s_914.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_914.Get(1))).S(") scale(").V(InvokeC(((V)((r_915 / 10D))), "toFixed", ref _mc925[108], ((V)(3D)))).S(")").End())));
InvokeC(bRot_89, "setAttribute", ref _mc925[110], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)(((ToNum(GetC(ball_99, "spin", ref _ic921[419])) * 57.3) % 360D))))).S(")").End())));
g0_918 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic921[420]), ((V)(0D)), GetC(ball_99, "z", ref _ic921[421]));
hk_919 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(ball_99, "y", ref _ic921[422])) / 2.5)))), ((V)(0.3)), ((V)(1D)));
InvokeC(bShadow_82, "setAttribute", ref _mc925[111], ((V)("cx")), Call(r2_20, V.Undef, g0_918.Get(0)));
InvokeC(bShadow_82, "setAttribute", ref _mc925[112], ((V)("cy")), Call(r2_20, V.Undef, g0_918.Get(1)));
InvokeC(bShadow_82, "setAttribute", ref _mc925[113], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((((BR_50 * BALLK_135) * ToNum(g0_918.Get(2))) * 1.2) * ToNum(hk_919))))));
InvokeC(bShadow_82, "setAttribute", ref _mc925[114], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((((BR_50 * BALLK_135) * ToNum(g0_918.Get(2))) * 0.35) * ToNum(hk_919))))));
if (Truthy(((GetC(ball_99, "S", ref _ic921[423]) is var _t976 && !Truthy(_t976) ? _t976 : (!(Truthy(inG_916)) ? V.True : V.False)) is var _t977 && !Truthy(_t977) ? _t977 : (((ToNum(t_911) - ToNum(GetC(ball_99, "tl", ref _ic921[424]))) < 1400D) ? V.True : V.False)))) {
PushC(trail_107, ref _mc925[115], Arr(s_914.Get(0), s_914.Get(1), ((V)(r_915)), t_911));
}
trail_107 = InvokeC(trail_107, "filter", ref _mc925[116], Fn((V _arrowThis985, int _argc978, V q_984, V _a981, V _a982, V _a983, V[] _rest979) => {
return (((ToNum(t_911) - ToNum(GetI(q_984, 3))) < 170D) ? V.True : V.False);
}, 1, "", true));
SetC(trailG_62, "innerHTML", ((V)("")), ref _ic921[425]);
if (GtN(GetLen(trail_107), 1D)) {
JsStrBuf d_986 = null;
V rr_987 = default;
d_986 = new JsStrBuf("");
InvokeC(trail_107, "forEach", ref _mc925[117], Fn((V _arrowThis996, int _argc988, V q_994, V i_995, V _a992, V _a993, V[] _rest989) => {
d_986.S((Truthy(i_995) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(q_994, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(q_994, 1)));
return default;
}, 2, "", true));
rr_987 = GetI(GetIdx(trail_107, (ToNum(GetLen(trail_107)) - 1D)), 2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[76], _ln[76], ((V)(d_986.Str)), ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((ToNum(rr_987) * 1.5)))), ((V)("round")), ((V)("round")), ((V)(0.35))), trailG_62);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[77], _ln[77], ((V)(d_986.Str)), ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((ToNum(rr_987) * 0.6)))), ((V)("round")), ((V)(0.6))), trailG_62);
}
if ((string.Equals(phase_96.Str, "after") && (ts_912 > 2700D))) {
shot_95++;
if ((!GetC(ctx_39, "heartsLeft", ref _ic921[426]).IsNullish && LeN(GetC(ctx_39, "heartsLeft", ref _ic921[427]), 0D))) {
V g_997 = default;
phase_96.Set("done");
g_997 = GetLen(InvokeC(res_94, "filter", ref _mc925[118], GV("Boolean", ref _ic921[428])));
InvokeC(ctx_39, "finish", ref _mc925[119], Lit(ref _sh[78], _ln[78], ((V)(JsStrBuf.Begin().V(g_997).S((SEqN(g_997, 1D) ? " goal" : " goals")).S(" vs ").V(kpName_74).End()))));
} else {
Call(resetShot_129, V.Undef);
}
}
return default;
}, 2, "update", false)).V;
Call(resetShot_129, V.Undef);
Call(place_128, V.Undef);
Call(drawNet_72, V.Undef, ((V)(0D)));
return api_150;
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
