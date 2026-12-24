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
_ic = NewIC(342);
_mc = NewMC(107);
_sh = new Shape[75];
_ln = new string[][] {
new string[] { "d", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width" },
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
new string[] { "armL", "armR", "sq", "lift", "lean", "footL", "footR" },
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
MC[] _mc831 = _mc;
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
InvokeC(YG_16, "add", ref _mc831[106], NewObj(12).Put("id", ((V)("soccer"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Penalty Kick"))).Put("item", ((V)("Soccer Goal"))).Put("color", ((V)("#5cc2ff"))).Put("icon", ICON_23).Put("stars", Arr(((V)(250D)), ((V)(450D)), ((V)(700D)))).Put("coinK", ((V)(0.06))).Put("hint", ((V)("Pull back to aim \u00b7 the dots show the shot \u00b7 let go to kick"))).Put("how", Arr(((V)("Pull back from anywhere, like a slingshot. Farther = higher (too far flies over the bar); to the side = aim the other way.")), ((V)("The dotted path shows where the ball will go. Let go and your creature runs up and kicks, but the keeper can still save it!")), ((V)("You have 3 hearts: a save or a miss costs one. A goal is 2 coins, in a corner or up high 4.")))).Put("make", Fn((V _self32, int _argc33, V ctx_39, V _a36, V _a37, V _a38, V[] _rest34) => {
MC[] _mc450 = _mc;
IC[] _ic438 = _ic;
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
double kx0_113 = 0;
V dv_114 = default;
double kickReact_115 = 0;
V dotsEl_116 = default;
V drawDots_117 = default;
V place_118 = default;
V resetShot_119 = default;
V stepB_120 = default;
V sim_121 = default;
V posAt_122 = default;
V pullOf_123 = default;
V drawPath_124 = default;
double BALLK_125 = 0;
double D2R_126 = 0;
double PIV_127 = 0;
double REACH_128 = 0;
V pivOf_129 = default;
V pawOf_130 = default;
V segD_131 = default;
V clear_132 = default;
V reachFor_133 = default;
V plan_134 = default;
V rigPaw_135 = default;
V release_136 = default;
V launch_137 = default;
V settle_138 = default;
V kickKey_139 = default;
V api_140 = default;
if (_self32.IsNullish) _self32 = GlobalV;
drawNet_72 = Fn((V _self141, int _argc142, V t_148, V _a145, V _a146, V _a147, V[] _rest143) => {
MC[] _mc196 = _mc;
IC[] _ic153 = _ic;
double k_149 = 0;
V pt_150 = default;
JsStrBuf d_151 = null;
V fb_152 = default;
if (_self141.IsNullish) _self141 = GlobalV;
SetC(netG_57, "innerHTML", ((V)("")), ref _ic153[5]);
k_149 = ((ToNum(GetC(bulge_71, "a", ref _ic153[6])) * FdLibm.Exp(((-(ToNum(t_148) - ToNum(GetC(bulge_71, "t", ref _ic153[7])))) / 420D))) * (1D + (0.2 * FdLibm.Sin(((ToNum(t_148) - ToNum(GetC(bulge_71, "t", ref _ic153[8]))) / 60D)))));
pt_150 = Fn((V _arrowThis162, int _argc154, V x_160, V y_161, V _a158, V _a159, V[] _rest155) => {
IC[] _ic166 = _ic;
double back_163 = 0;
double d_164 = 0;
double push_165 = 0;
back_163 = (ND_70 * (1D - ((ToNum(y_161) / GH_49) * 0.55)));
d_164 = Hypot((ToNum(x_160) - ToNum(GetC(bulge_71, "x", ref _ic166[9]))), (ToNum(y_161) - ToNum(GetC(bulge_71, "y", ref _ic166[10]))));
push_165 = ((k_149 * FdLibm.Exp((((-d_164) * d_164) / 0.3))) * 0.6);
return Call(P_45, V.Undef, x_160, y_161, ((V)(((GZ_47 + back_163) + push_165))));
return default;
}, 2, "", true);
d_151 = JsStrBuf.Local("");
{
double i_167 = 0;
i_167 = 0D;
while (true) {
if (!((i_167 <= NX_68))) break;
double x_169 = 0;
x_169 = ((-GW_48) + (((2D * GW_48) * i_167) / NX_68));
{
double j_170 = 0;
j_170 = 0D;
while (true) {
if (!((j_170 <= NY_69))) break;
double y_172 = 0;
Tup s_173 = default;
y_172 = ((GH_49 * j_170) / NY_69);
s_173 = CallT(pt_150, V.Undef, ((V)(x_169)), ((V)(y_172)));
d_151.S((NumTruthy(j_170) ? "L" : "M")).V(Call(r2_20, V.Undef, s_173.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_173.Get(1)));
j_170++;
}
}
i_167++;
}
}
{
double j_174 = 0;
j_174 = 0D;
while (true) {
if (!((j_174 <= NY_69))) break;
double y_176 = 0;
y_176 = ((GH_49 * j_174) / NY_69);
{
double i_177 = 0;
i_177 = 0D;
while (true) {
if (!((i_177 <= NX_68))) break;
double x_179 = 0;
Tup s_180 = default;
x_179 = ((-GW_48) + (((2D * GW_48) * i_177) / NX_68));
s_180 = CallT(pt_150, V.Undef, ((V)(x_179)), ((V)(y_176)));
d_151.S((NumTruthy(i_177) ? "L" : "M")).V(Call(r2_20, V.Undef, s_180.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_180.Get(1)));
i_177++;
}
}
j_174++;
}
}
{
double j_181 = 0;
j_181 = 0D;
while (true) {
if (!((j_181 <= NY_69))) break;
double y_183 = 0;
Tup a_184 = default;
Tup b_185 = default;
Tup c_186 = default;
Tup e_187 = default;
y_183 = ((GH_49 * j_181) / NY_69);
a_184 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(y_183)), ((V)(GZ_47)));
b_185 = CallT(pt_150, V.Undef, ((V)((-GW_48))), ((V)(y_183)));
c_186 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(y_183)), ((V)(GZ_47)));
e_187 = CallT(pt_150, V.Undef, ((V)(GW_48)), ((V)(y_183)));
d_151.S("M").V(Call(r2_20, V.Undef, a_184.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_184.Get(1))).S("L").V(Call(r2_20, V.Undef, b_185.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_185.Get(1))).S("M").V(Call(r2_20, V.Undef, c_186.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_186.Get(1))).S("L").V(Call(r2_20, V.Undef, e_187.Get(0))).S(" ").V(Call(r2_20, V.Undef, e_187.Get(1)));
j_181++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[0], _ln[0], ((V)(d_151.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.75))), netG_57);
fb_152 = Arr(Call(P_45, V.Undef, ((V)((-GW_48))), ((V)(0D)), ((V)((GZ_47 + ND_70)))), Call(P_45, V.Undef, ((V)((-GW_48))), ((V)((GH_49 * 0.95))), ((V)((GZ_47 + (ND_70 * 0.48))))), Call(P_45, V.Undef, ((V)(GW_48)), ((V)((GH_49 * 0.95))), ((V)((GZ_47 + (ND_70 * 0.48))))), Call(P_45, V.Undef, ((V)(GW_48)), ((V)(0D)), ((V)((GZ_47 + ND_70)))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(fb_152, "map", ref _mc196[0], Fn((V _arrowThis195, int _argc188, V s_194, V _a191, V _a192, V _a193, V[] _rest189) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(s_194, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(s_194, 1))).End()));
}, 1, "", true)), "join", ref _mc196[1], ((V)("L")))).End())), ((V)("none")), ((V)("#dfe6ee")), ((V)(2.6))), netG_57);
return default;
}, 1, "drawNet", false);
drawDots_117 = Fn((V _self197, int _argc198, V _a200, V _a201, V _a202, V _a203, V[] _rest199) => {
MC[] _mc208 = _mc;
IC[] _ic204 = _ic;
if (_self197.IsNullish) _self197 = GlobalV;
SetC(dotsEl_116, "innerHTML", ((V)("")), ref _ic204[11]);
{
double i_205 = 0;
i_205 = 0D;
while (true) {
if (!((i_205 < 5D))) break;
V s_207 = default;
s_207 = InvokeC(GV("document", ref _ic204[12]), "createElement", ref _mc208[2], ((V)("span")));
SetC(s_207, "textContent", ((V)((GetIdx(res_94, i_205).IsNullish ? "\u25cb" : (Truthy(GetIdx(res_94, i_205)) ? "\u25cf" : "\u2715")))), ref _ic204[13]);
SetC(GetC(s_207, "style", ref _ic204[14]), "color", ((V)((GetIdx(res_94, i_205).IsNullish ? "#b9a8d6" : (Truthy(GetIdx(res_94, i_205)) ? "#2fb24a" : "#e8483c")))), ref _ic204[15]);
InvokeC(dotsEl_116, "appendChild", ref _mc208[3], s_207);
i_205++;
}
}
return default;
}, 0, "drawDots", false);
place_118 = Fn((V _self209, int _argc210, V _a212, V _a213, V _a214, V _a215, V[] _rest211) => {
MC[] _mc218 = _mc;
IC[] _ic219 = _ic;
Tup k_216 = default;
Tup kk_217 = default;
if (_self209.IsNullish) _self209 = GlobalV;
k_216 = CallT(P_45, V.Undef, kx_110, ((V)(0D)), ((V)(KZ_52)));
InvokeC(keeper_75, "set", ref _mc218[4], k_216.Get(0), ((V)((ToNum(k_216.Get(1)) - (kH_111 * ToNum(k_216.Get(2)))))), ((V)((1.15 * ToNum(k_216.Get(2))))));
InvokeC(keeper_75, "rot", ref _mc218[5], th_112, ((V)(50D)), ((V)(55D)));
InvokeC(keeper_75, "depth", ref _mc218[6], ((V)(1D)));
InvokeC(kShadow_80, "setAttribute", ref _mc218[7], ((V)("cx")), Call(r2_20, V.Undef, k_216.Get(0)));
InvokeC(kShadow_80, "setAttribute", ref _mc218[8], ((V)("cy")), Call(r2_20, V.Undef, k_216.Get(1)));
InvokeC(kShadow_80, "setAttribute", ref _mc218[9], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((0.36 * ToNum(k_216.Get(2))) * (1D - (0.35 * Min(1D, kH_111))))))));
kk_217 = CallT(P_45, V.Undef, GetC(kick_76, "wx", ref _ic219[16]), ((V)(0D)), GetC(kick_76, "wz", ref _ic219[17]));
InvokeC(kick_76, "set", ref _mc218[10], kk_217.Get(0), kk_217.Get(1), ((V)((KS_79 * ToNum(kk_217.Get(2))))));
InvokeC(kick_76, "depth", ref _mc218[11], ((V)(3D)));
InvokeC(pShadow_81, "setAttribute", ref _mc218[12], ((V)("cx")), Call(r2_20, V.Undef, kk_217.Get(0)));
InvokeC(pShadow_81, "setAttribute", ref _mc218[13], ((V)("cy")), Call(r2_20, V.Undef, kk_217.Get(1)));
InvokeC(pShadow_81, "setAttribute", ref _mc218[14], ((V)("rx")), Call(r2_20, V.Undef, ((V)((0.24 * ToNum(kk_217.Get(2)))))));
return default;
}, 0, "place", false);
resetShot_119 = Fn((V _self220, int _argc221, V _a223, V _a224, V _a225, V _a226, V[] _rest222) => {
MC[] _mc228 = _mc;
IC[] _ic227 = _ic;
if (_self220.IsNullish) _self220 = GlobalV;
ball_99 = Lit(ref _sh[2], _ln[2], B0_51.Get(0), B0_51.Get(1), B0_51.Get(2), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)("rest")), ((V)(0D)));
SetC(kick_76, "wx", RUN0_77.Get(0), ref _ic227[18]);
SetC(kick_76, "wz", RUN0_77.Get(1), ref _ic227[19]);
kx_110 = ((V)(0D));
kH_111 = 0D;
th_112 = ((V)(0D));
dv_114 = V.Null;
InvokeC(keeper_75, "play", ref _mc228[15], ((V)("idle")));
InvokeC(kick_76, "play", ref _mc228[16], ((V)("idle")));
kickReact_115 = 0D;
phase_96.Set("aim");
outcome_103 = V.Null;
shotS_105 = V.Null;
wind_104 = ((V)(0D));
trail_107 = Arr();
SetC(trailG_62, "innerHTML", ((V)("")), ref _ic227[20]);
skill_102 = ((V)(Min(0.85, (0.3 + (shot_95 * 0.12)))));
InvokeC(ctx_39, "timer", ref _mc228[18], ((V)(ToStrS(GetLen(InvokeC(res_94, "filter", ref _mc228[17], GV("Boolean", ref _ic227[21])))))), ((V)("goal")));
Call(drawDots_117, V.Undef);
return default;
}, 0, "resetShot", false);
stepB_120 = Fn((V _self229, int _argc230, V b_236, V h_237, V t_238, V @out_239, V[] _rest231) => {
MC[] _mc243 = _mc;
IC[] _ic241 = _ic;
V pz_240 = default;
if (_self229.IsNullish) _self229 = GlobalV;
pz_240 = GetC(b_236, "z", ref _ic241[22]);
OpSetC(b_236, "vy", 1, ((V)((G_46 * ToNum(h_237)))), ref _ic241[23]);
OpSetC(b_236, "x", 0, ((V)((ToNum(GetC(b_236, "vx", ref _ic241[24])) * ToNum(h_237)))), ref _ic241[25]);
OpSetC(b_236, "y", 0, ((V)((ToNum(GetC(b_236, "vy", ref _ic241[26])) * ToNum(h_237)))), ref _ic241[27]);
OpSetC(b_236, "z", 0, ((V)((ToNum(GetC(b_236, "vz", ref _ic241[28])) * ToNum(h_237)))), ref _ic241[29]);
if (LtN(GetC(b_236, "y", ref _ic241[30]), BR_50)) {
if (Truthy((@out_239 is var _t242 && !Truthy(_t242) ? _t242 : ((System.Math.Abs(ToNum(GetC(b_236, "vy", ref _ic241[31]))) > 1.2) ? V.True : V.False)))) {
PushC(GetC(@out_239, "ev", ref _ic241[32]), ref _mc243[19], Arr(t_238, ((V)("bounce"))));
}
SetC(b_236, "y", ((V)(BR_50)), ref _ic241[33]);
SetC(b_236, "vy", ((V)((System.Math.Abs(ToNum(GetC(b_236, "vy", ref _ic241[34]))) * 0.45))), ref _ic241[35]);
OpSetC(b_236, "vx", 2, ((V)(0.8)), ref _ic241[36]);
OpSetC(b_236, "vz", 2, ((V)(0.8)), ref _ic241[37]);
}
if (Truthy((((@out_239 is var _t244 && !Truthy(_t244) ? _t244 : (!(Truthy(GetC(@out_239, "tK", ref _ic241[38]))) ? V.True : V.False)) is var _t245 && !Truthy(_t245) ? _t245 : (LtN(pz_240, KZ_52) ? V.True : V.False)) is var _t246 && !Truthy(_t246) ? _t246 : (GeN(GetC(b_236, "z", ref _ic241[39]), KZ_52) ? V.True : V.False)))) {
SetC(@out_239, "tK", t_238, ref _ic241[40]);
SetC(@out_239, "kAt", Arr(GetC(b_236, "x", ref _ic241[41]), GetC(b_236, "y", ref _ic241[42])), ref _ic241[43]);
}
if (((SEqS(GetC(b_236, "st", ref _ic241[44]), "fly") && LtN(pz_240, GZ_47)) && GeN(GetC(b_236, "z", ref _ic241[45]), GZ_47))) {
double ax_247 = 0;
ax_247 = System.Math.Abs(ToNum(GetC(b_236, "x", ref _ic241[46])));
if (Truthy(@out_239)) {
SetC(@out_239, "cross", Arr(GetC(b_236, "x", ref _ic241[47]), GetC(b_236, "y", ref _ic241[48])), ref _ic241[49]);
}
if ((((System.Math.Abs((ax_247 - GW_48)) < (BR_50 + 0.05)) && LtN(GetC(b_236, "y", ref _ic241[50]), (GH_49 + 0.06))) || ((System.Math.Abs((ToNum(GetC(b_236, "y", ref _ic241[51])) - GH_49)) < (BR_50 + 0.05)) && (ax_247 < (GW_48 + 0.06))))) {
SetC(b_236, "vz", ((V)(((-System.Math.Abs(ToNum(GetC(b_236, "vz", ref _ic241[52])))) * 0.5))), ref _ic241[53]);
OpSetC(b_236, "vx", 0, ((V)(((((ax_247 < GW_48) ? (-1D) : 1D) * Sign(ToNum(GetC(b_236, "x", ref _ic241[54])))) * 1.4))), ref _ic241[55]);
SetC(b_236, "st", ((V)("out")), ref _ic241[56]);
if (Truthy(@out_239)) {
PushC(GetC(@out_239, "ev", ref _ic241[58]), ref _mc243[20], Arr(t_238, ((V)(((System.Math.Abs((ToNum(GetC(b_236, "y", ref _ic241[57])) - GH_49)) < 0.2) ? "bar" : "post")))));
SetC(@out_239, "res", ((V)("wood")), ref _ic241[59]);
SetC(@out_239, "tEnd", Add(t_238, ((V)(0.3))), ref _ic241[60]);
}
} else {
if (((ax_247 < GW_48) && LtN(GetC(b_236, "y", ref _ic241[61]), GH_49))) {
SetC(b_236, "st", ((V)("net")), ref _ic241[62]);
if (Truthy(@out_239)) {
PushC(GetC(@out_239, "ev", ref _ic241[63]), ref _mc243[21], Arr(t_238, ((V)("goal"))));
SetC(@out_239, "res", ((V)("goal")), ref _ic241[64]);
SetC(@out_239, "tEnd", Add(t_238, ((V)(0.12))), ref _ic241[65]);
}
} else {
SetC(b_236, "st", ((V)("out")), ref _ic241[66]);
if (Truthy(@out_239)) {
PushC(GetC(@out_239, "ev", ref _ic241[68]), ref _mc243[22], Arr(t_238, ((V)((GeN(GetC(b_236, "y", ref _ic241[67]), GH_49) ? "over" : "wide")))));
SetC(@out_239, "res", ((V)((GeN(GetC(b_236, "y", ref _ic241[69]), GH_49) ? "over" : "wide"))), ref _ic241[70]);
SetC(@out_239, "tEnd", Add(t_238, ((V)(0.22))), ref _ic241[71]);
}
}
}
}
if (SEqS(GetC(b_236, "st", ref _ic241[72]), "net")) {
if (GtN(GetC(b_236, "z", ref _ic241[73]), (GZ_47 + 0.7))) {
SetC(b_236, "z", ((V)((GZ_47 + 0.7))), ref _ic241[74]);
SetC(b_236, "vz", ((V)((-0.3))), ref _ic241[75]);
OpSetC(b_236, "vx", 2, ((V)(0.3)), ref _ic241[76]);
}
if ((System.Math.Abs(ToNum(GetC(b_236, "x", ref _ic241[77]))) > (GW_48 - 0.12))) {
SetC(b_236, "x", ((V)((Sign(ToNum(GetC(b_236, "x", ref _ic241[78]))) * (GW_48 - 0.12)))), ref _ic241[79]);
OpSetC(b_236, "vx", 2, ((V)((-0.3))), ref _ic241[80]);
}
if (GtN(GetC(b_236, "y", ref _ic241[81]), (GH_49 - 0.12))) {
SetC(b_236, "y", ((V)((GH_49 - 0.12))), ref _ic241[82]);
SetC(b_236, "vy", ((V)(((-System.Math.Abs(ToNum(GetC(b_236, "vy", ref _ic241[83])))) * 0.3))), ref _ic241[84]);
}
}
return default;
}, 4, "stepB", false);
sim_121 = Fn((V _self248, int _argc249, V k_255, V a_256, V _a253, V _a254, V[] _rest250) => {
MC[] _mc267 = _mc;
IC[] _ic266 = _ic;
double X_257 = 0;
double Y_258 = 0;
double T_259 = 0;
double dz_260 = 0;
V b_261 = default;
V @out_262 = default;
double n_263 = 0;
if (_self248.IsNullish) _self248 = GlobalV;
X_257 = (ToNum(a_256) * 2.4);
Y_258 = (0.15 + (ToNum(k_255) * 2.35));
T_259 = (0.5 - (0.08 * ToNum(k_255)));
dz_260 = ((GZ_47 + 0.05) - ToNum(B0_51.Get(2)));
b_261 = Lit(ref _sh[3], _ln[3], B0_51.Get(0), B0_51.Get(1), B0_51.Get(2), ((V)(((X_257 - ToNum(B0_51.Get(0))) / T_259))), ((V)((dz_260 / T_259))), ((V)((((Y_258 - ToNum(B0_51.Get(1))) + (((0.5 * G_46) * T_259) * T_259)) / T_259))), ((V)("fly")));
@out_262 = Lit(ref _sh[4], _ln[4], Arr(), Arr(), k_255, a_256, V.Null, V.Null, ((V)(1.3)), ((V)(0D)), V.Null);
n_263 = Round((LIFE_92 / DT_91));
{
double i_264 = 0;
i_264 = 0D;
while (true) {
if (!((i_264 <= n_263))) break;
PushC(GetC(@out_262, "pos", ref _ic266[88]), ref _mc267[23], Arr(GetC(b_261, "x", ref _ic266[85]), GetC(b_261, "y", ref _ic266[86]), GetC(b_261, "z", ref _ic266[87])));
Call(stepB_120, V.Undef, b_261, ((V)(DT_91)), ((V)((i_264 * DT_91))), @out_262);
i_264++;
}
}
return @out_262;
return default;
}, 2, "sim", false);
pullOf_123 = Fn((V _self268, int _argc269, V d_275, V _a272, V _a273, V _a274, V[] _rest270) => {
IC[] _ic277 = _ic;
double len_276 = 0;
if (_self268.IsNullish) _self268 = GlobalV;
len_276 = Hypot(ToNum(GetC(d_275, "x", ref _ic277[89])), ToNum(GetC(d_275, "y", ref _ic277[90])));
if ((LtN(GetC(d_275, "y", ref _ic277[91]), 6D) || (len_276 < 16D))) {
return V.Null;
}
return Lit(ref _sh[5], _ln[5], Call(cl_18, V.Undef, ((V)(((len_276 - 16D) / PULL_90))), ((V)(0D)), ((V)(1D))), Call(cl_18, V.Undef, ((V)((((-ToNum(GetC(d_275, "x", ref _ic277[92]))) / Max(60D, ToNum(GetC(d_275, "y", ref _ic277[93])))) * 0.9))), ((V)((-1.2))), ((V)(1.2))));
return default;
}, 1, "pullOf", false);
drawPath_124 = Fn((V _self278, int _argc279, V S1_285, V _a282, V _a283, V _a284, V[] _rest280) => {
IC[] _ic286 = _ic;
if (_self278.IsNullish) _self278 = GlobalV;
SetC(pathG_66, "innerHTML", ((V)("")), ref _ic286[94]);
SetC(bandG_67, "innerHTML", ((V)("")), ref _ic286[95]);
if (!(Truthy(aim_100))) {
return default;
}
if (Truthy(S1_285)) {
V lx_287 = default;
V ly_288 = default;
lx_287 = ((V)((-1000000000D)));
ly_288 = ((V)(0D));
{
double t_289 = 0;
t_289 = 0.02;
while (true) {
if (!(Le(((V)(t_289)), GetC(S1_285, "tEnd", ref _ic286[96])))) break;
Tup p_291 = default;
Tup s_292 = default;
V r_293 = default;
p_291 = CallT(posAt_122, V.Undef, S1_285, ((V)(t_289)));
s_292 = CallT(P_45, V.Undef, p_291.Get(0), p_291.Get(1), p_291.Get(2));
if ((Hypot((ToNum(s_292.Get(0)) - ToNum(lx_287)), (ToNum(s_292.Get(1)) - ToNum(ly_288))) < 11D)) {
goto _cont290;
}
lx_287 = s_292.Get(0);
ly_288 = s_292.Get(1);
r_293 = Call(cl_18, V.Undef, ((V)(((3.4 * ToNum(s_292.Get(2))) / 150D))), ((V)(1.8)), ((V)(3.6)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[6], _ln[6], Call(r2_20, V.Undef, s_292.Get(0)), Call(r2_20, V.Undef, s_292.Get(1)), Call(r2_20, V.Undef, Add(r_293, ((V)(1.1)))), ((V)("#1e1430")), ((V)(0.3))), pathG_66);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[7], _ln[7], Call(r2_20, V.Undef, s_292.Get(0)), Call(r2_20, V.Undef, s_292.Get(1)), Call(r2_20, V.Undef, r_293), ((V)("#ffffff"))), pathG_66);
_cont290: ;
t_289 = (t_289 + (1D / 240D));
}
}
if (Truthy(GetC(S1_285, "cross", ref _ic286[97]))) {
Tup c_294 = default;
double r_295 = 0;
c_294 = CallT(P_45, V.Undef, GetI(GetC(S1_285, "cross", ref _ic286[98]), 0), GetI(GetC(S1_285, "cross", ref _ic286[99]), 1), ((V)(GZ_47)));
r_295 = ((BR_50 * ToNum(c_294.Get(2))) + 3D);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[8], _ln[8], Call(r2_20, V.Undef, c_294.Get(0)), Call(r2_20, V.Undef, c_294.Get(1)), Call(r2_20, V.Undef, ((V)((r_295 + 1.2)))), ((V)("none")), ((V)("#1e1430")), ((V)(3.6)), ((V)(0.25))), pathG_66);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[9], _ln[9], Call(r2_20, V.Undef, c_294.Get(0)), Call(r2_20, V.Undef, c_294.Get(1)), Call(r2_20, V.Undef, ((V)(r_295))), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), pathG_66);
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(aim_100, "x0", ref _ic286[100]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_100, "y0", ref _ic286[101]))).S("L").V(Call(r2_20, V.Undef, GetC(aim_100, "x", ref _ic286[102]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_100, "y", ref _ic286[103]))).End())), ((V)("#ffffff")), ((V)(3D)), ((V)("2 6")), ((V)("round")), ((V)(0.8))), bandG_67);
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[11], _ln[11], Call(r2_20, V.Undef, GetC(aim_100, "x0", ref _ic286[104])), Call(r2_20, V.Undef, GetC(aim_100, "y0", ref _ic286[105])), ((V)(6D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)((Truthy(S1_285) ? 0.85 : 0.6)))), bandG_67);
if (Truthy(S1_285)) {
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[12], _ln[12], Call(r2_20, V.Undef, GetC(aim_100, "x", ref _ic286[106])), Call(r2_20, V.Undef, GetC(aim_100, "y", ref _ic286[107])), ((V)(9D)), ((V)("#5cc2ff")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), bandG_67);
}
return default;
}, 1, "drawPath", false);
segD_131 = Fn((V _self296, int _argc297, V p_303, V a_304, V b_305, V _a302, V[] _rest298) => {
double vx_306 = 0;
double vy_307 = 0;
V u_308 = default;
if (_self296.IsNullish) _self296 = GlobalV;
vx_306 = (ToNum(GetI(b_305, 0)) - ToNum(GetI(a_304, 0)));
vy_307 = (ToNum(GetI(b_305, 1)) - ToNum(GetI(a_304, 1)));
u_308 = Call(cl_18, V.Undef, ((V)(((((ToNum(GetI(p_303, 0)) - ToNum(GetI(a_304, 0))) * vx_306) + ((ToNum(GetI(p_303, 1)) - ToNum(GetI(a_304, 1))) * vy_307)) / ((vx_306 * vx_306) + (vy_307 * vy_307))))), ((V)(0D)), ((V)(1D)));
return ((V)(Hypot(((ToNum(GetI(p_303, 0)) - ToNum(GetI(a_304, 0))) - (vx_306 * ToNum(u_308))), ((ToNum(GetI(p_303, 1)) - ToNum(GetI(a_304, 1))) - (vy_307 * ToNum(u_308))))));
return default;
}, 3, "segD", false);
clear_132 = Fn((V _self309, int _argc310, V bp_316, V x_317, V h_318, V t_319, V[] _rest311) => {
V pv_321 = default;
Tup u_322 = default;
V a_323 = default;
V b_324 = default;
V s_320 = default;
if (_self309.IsNullish) _self309 = GlobalV;
s_320 = (_argc310 > 4 ? _rest311[0] : V.Undef);
pv_321 = Call(pivOf_129, V.Undef, x_317, h_318);
u_322 = new Tup(((V)(FdLibm.Sin((ToNum(t_319) * D2R_126)))), ((V)(FdLibm.Cos((ToNum(t_319) * D2R_126)))));
a_323 = Arr(((V)((ToNum(GetI(pv_321, 0)) - (ToNum(u_322.Get(0)) * PIV_127)))), ((V)((ToNum(GetI(pv_321, 1)) - (ToNum(u_322.Get(1)) * PIV_127)))));
b_324 = Arr(Add(GetI(pv_321, 0), ((V)((ToNum(u_322.Get(0)) * 0.62)))), Add(GetI(pv_321, 1), ((V)((ToNum(u_322.Get(1)) * 0.62)))));
return ((V)((Min((ToNum(Call(segD_131, V.Undef, bp_316, a_323, b_324)) - 0.4), (Truthy(s_320) ? (Hypot((ToNum(GetI(bp_316, 0)) - ToNum(CallT(pawOf_130, V.Undef, pv_321, s_320, t_319).Get(0))), (ToNum(GetI(bp_316, 1)) - ToNum(CallT(pawOf_130, V.Undef, pv_321, s_320, t_319).Get(1)))) - 0.12) : 9D)) - BR_50)));
return default;
}, 5, "clear", false);
reachFor_133 = FnTup((V _self325, int _argc326, V bp_332, V s_333, V _a330, V _a331, V[] _rest327) => {
double pvy_334 = 0;
V dy_335 = default;
double dx_336 = 0;
Tup pv_337 = default;
double t_338 = 0;
double h_339 = 0;
if (_self325.IsNullish) _self325 = GlobalV;
pvy_334 = Max(PIV_127, ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_332, 1)) - 0.3))), ((V)(PIV_127)), ((V)(1.3)))));
dy_335 = Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_332, 1)) - pvy_334))), ((V)((-0.6))), ((V)(REACH_128)));
dx_336 = (ToNum(s_333) * System.Math.Sqrt(((REACH_128 * REACH_128) - (ToNum(dy_335) * ToNum(dy_335)))));
pv_337 = new Tup(((V)((ToNum(GetI(bp_332, 0)) - dx_336))), ((V)(pvy_334)));
t_338 = (FdLibm.Atan2(dx_336, ToNum(dy_335)) / D2R_126);
h_339 = (ToNum(pv_337.Get(1)) - PIV_127);
if ((((System.Math.Abs(t_338) > 105D) || (h_339 > 0.9)) || (System.Math.Abs((ToNum(pv_337.Get(0)) - kx0_113)) > 1.5))) {
return Tup.Of(V.Null);
}
return new Tup(pv_337.Get(0), ((V)(Max(0D, h_339))), ((V)(t_338)));
return default;
}, 2, "reachFor", false);
plan_134 = Fn((V _self340, int _argc341, V S1_347, V _a344, V _a345, V _a346, V[] _rest342) => {
MC[] _mc358 = _mc;
IC[] _ic355 = _ic;
V tK_348 = default;
V bp_349 = default;
V onT_350 = default;
double side_351 = 0;
double corner_352 = 0;
V read_353 = default;
V p_354 = default;
if (_self340.IsNullish) _self340 = GlobalV;
tK_348 = (GetC(S1_347, "tK", ref _ic355[108]) is var _t356 && Truthy(_t356) ? _t356 : ((V)(0.7)));
bp_349 = (GetC(S1_347, "kAt", ref _ic355[109]) is var _t357 && Truthy(_t357) ? _t357 : Arr(((V)((ToNum(GetC(S1_347, "a", ref _ic355[110])) * 2.2))), ((V)(0.8))));
onT_350 = (SEqS(GetC(S1_347, "res", ref _ic355[111]), "goal") ? V.True : V.False);
side_351 = ((System.Math.Abs((ToNum(GetI(bp_349, 0)) - kx0_113)) < 0.32) ? 0D : Sign((ToNum(GetI(bp_349, 0)) - kx0_113)));
corner_352 = ((ToNum(Call(cl_18, V.Undef, ((V)(((System.Math.Abs(ToNum(GetI(bp_349, 0))) - 0.9) / 0.9))), ((V)(0D)), ((V)(1D)))) * 0.5) + (ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(GetI(bp_349, 1)) - 1.1) / 0.6))), ((V)(0D)), ((V)(1D)))) * 0.35));
read_353 = (Lt(InvokeC(GV("Math", ref _ic355[112]), "random", ref _mc358[24]), skill_102) ? V.True : V.False);
p_354 = V.Null;
if (Truthy((read_353 is var _t359 && !Truthy(_t359) ? _t359 : ((V)(side_351))))) {
V r_360 = default;
r_360 = Call(reachFor_133, V.Undef, bp_349, ((V)(side_351)));
if (Truthy((r_360 is var _t361 && !Truthy(_t361) ? _t361 : (GtN(InvokeC(GV("Math", ref _ic355[113]), "random", ref _mc358[25]), corner_352) ? V.True : V.False)))) {
p_354 = Lit(ref _sh[13], _ln[13], ((V)("save")), ((V)(side_351)), GetI(r_360, 0), GetI(r_360, 1), GetI(r_360, 2));
} else {
V r2__362 = default;
r2__362 = ((r_360 is var _t363 && Truthy(_t363) ? _t363 : Call(reachFor_133, V.Undef, Arr(((V)(((kx0_113 + (side_351 * 1.45)) + ((side_351 * REACH_128) * 0.8)))), Call(cl_18, V.Undef, GetI(bp_349, 1), ((V)(0.3)), ((V)(1.6)))), ((V)(side_351)))) is var _t364 && Truthy(_t364) ? _t364 : Arr(((V)((kx0_113 + (side_351 * 1.1)))), ((V)(0.25)), ((V)((side_351 * 70D)))));
p_354 = Lit(ref _sh[14], _ln[14], ((V)("beaten")), ((V)(side_351)), ((V)((ToNum(GetI(r2__362, 0)) - (side_351 * 0.4)))), GetI(r2__362, 1), GetI(r2__362, 2));
}
} else {
if (Truthy((read_353 is var _t365 && Truthy(_t365) ? _t365 : (LtN(InvokeC(GV("Math", ref _ic355[114]), "random", ref _mc358[26]), 0.3) ? V.True : V.False)))) {
p_354 = Lit(ref _sh[15], _ln[15], ((V)("stay")), ((V)(0D)), ((V)((kx0_113 + ((ToNum(GetI(bp_349, 0)) - kx0_113) * 0.3)))), Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_349, 1)) - 0.9))), ((V)(0.05)), ((V)(0.55))), ((V)(0D)));
} else {
double s_366 = 0;
s_366 = (LtN(InvokeC(GV("Math", ref _ic355[115]), "random", ref _mc358[27]), 0.5) ? (-1D) : 1D);
p_354 = Lit(ref _sh[16], _ln[16], ((V)("guess")), ((V)(s_366)), ((V)((kx0_113 + (s_366 * 0.9)))), ((V)(0.25)), ((V)((s_366 * 68D))));
}
}
if (!SEqS(GetC(p_354, "kind", ref _ic355[116]), "save")) {
V c_367 = default;
double n_368 = 0;
c_367 = Call(clear_132, V.Undef, bp_349, GetC(p_354, "x", ref _ic355[117]), GetC(p_354, "h", ref _ic355[118]), GetC(p_354, "t", ref _ic355[119]), GetC(p_354, "s", ref _ic355[120]));
n_368 = 0D;
if (SEqS(GetC(p_354, "kind", ref _ic355[121]), "beaten")) {
while ((LtN(c_367, 0.12) && (n_368++ < 12D))) {
OpSetC(p_354, "x", 1, ((V)((ToNum(GetC(p_354, "s", ref _ic355[122])) * 0.08))), ref _ic355[123]);
c_367 = Call(clear_132, V.Undef, bp_349, GetC(p_354, "x", ref _ic355[124]), GetC(p_354, "h", ref _ic355[125]), GetC(p_354, "t", ref _ic355[126]), GetC(p_354, "s", ref _ic355[127]));
}
} else {
if (LtN(c_367, 0.05)) {
SetC(p_354, "kind", ((V)("block")), ref _ic355[128]);
}
}
}
if ((!(Truthy(onT_350)) && SEqS(GetC(p_354, "kind", ref _ic355[129]), "save"))) {
SetC(p_354, "kind", ((V)("tip")), ref _ic355[130]);
}
SetC(p_354, "tK", tK_348, ref _ic355[131]);
SetC(p_354, "bp", bp_349, ref _ic355[132]);
SetC(p_354, "dur", Call(cl_18, V.Undef, ((V)((ToNum(tK_348) * 0.62))), ((V)(0.2)), ((V)(0.32))), ref _ic355[133]);
SetC(p_354, "t0", ((V)(Max(0.03, ((ToNum(tK_348) - ToNum(GetC(p_354, "dur", ref _ic355[134]))) - (SEqS(GetC(p_354, "kind", ref _ic355[135]), "guess") ? 0.04 : 0D))))), ref _ic355[136]);
return p_354;
return default;
}, 1, "plan", false);
rigPaw_135 = FnTup((V _self369, int _argc370, V s_376, V _a373, V _a374, V _a375, V[] _rest371) => {
IC[] _ic387 = _ic;
V I_377 = default;
V w_378 = default;
V sz_379 = default;
double left_380 = 0;
double top_381 = 0;
Tup q_382 = default;
Tup o_383 = default;
double r_384 = 0;
double dx_385 = 0;
double dy_386 = 0;
if (_self369.IsNullish) _self369 = GlobalV;
I_377 = GetC(keeper_75, "I", ref _ic387[137]);
w_378 = ((I_377 is var _t388 && !Truthy(_t388) ? _t388 : GetC(I_377, "W", ref _ic387[138])) is var _t389 && !Truthy(_t389) ? _t389 : (LtN(s_376, 0D) ? GetC(GetC(I_377, "W", ref _ic387[139]), "pawL", ref _ic387[140]) : (GtN(s_376, 0D) ? GetC(GetC(I_377, "W", ref _ic387[141]), "pawR", ref _ic387[142]) : V.Null)));
sz_379 = GetC(keeper_75, "size", ref _ic387[143]);
left_380 = (ToNum(GetC(keeper_75, "x", ref _ic387[144])) - (ToNum(sz_379) / 2D));
top_381 = (ToNum(GetC(keeper_75, "y", ref _ic387[145])) - (ToNum(sz_379) * 0.93));
q_382 = (Truthy((w_378 is var _t390 && !Truthy(_t390) ? _t390 : (IsFiniteV(GetI(w_378, 0)) ? V.True : V.False))) ? new Tup(((V)((left_380 + ((ToNum(GetI(w_378, 0)) / 100D) * ToNum(sz_379))))), ((V)((top_381 + ((ToNum(GetI(w_378, 1)) / 100D) * ToNum(sz_379)))))) : new Tup(((V)((left_380 + (ToNum(sz_379) * 0.5)))), ((V)((top_381 + (ToNum(sz_379) * 0.55))))));
o_383 = new Tup(((V)((left_380 + (ToNum(sz_379) * 0.5)))), ((V)((top_381 + (ToNum(sz_379) * 0.55)))));
r_384 = (ToNum(th_112) * D2R_126);
dx_385 = (ToNum(q_382.Get(0)) - ToNum(o_383.Get(0)));
dy_386 = (ToNum(q_382.Get(1)) - ToNum(o_383.Get(1)));
return CallT(toW_54, V.Undef, ((V)((ToNum(Add(o_383.Get(0), ((V)((dx_385 * FdLibm.Cos(r_384)))))) - (dy_386 * FdLibm.Sin(r_384))))), Add(Add(o_383.Get(1), ((V)((dx_385 * FdLibm.Sin(r_384))))), ((V)((dy_386 * FdLibm.Cos(r_384))))), ((V)(KZ_52)));
return default;
}, 1, "rigPaw", false);
release_136 = Fn((V _self391, int _argc392, V k_398, V a_399, V S0_400, V _a397, V[] _rest393) => {
MC[] _mc404 = _mc;
IC[] _ic401 = _ic;
if (_self391.IsNullish) _self391 = GlobalV;
if (!string.Equals(phase_96.Str, "aim")) {
return default;
}
shotS_105 = (Truthy(((S0_400 is var _t402 && !Truthy(_t402) ? _t402 : (SEq(GetC(S0_400, "k", ref _ic401[146]), k_398) ? V.True : V.False)) is var _t403 && !Truthy(_t403) ? _t403 : (SEq(GetC(S0_400, "a", ref _ic401[147]), a_399) ? V.True : V.False))) ? S0_400 : Call(sim_121, V.Undef, k_398, a_399));
aim_100 = V.Null;
Call(drawPath_124, V.Undef, V.Null);
phase_96.Set("run");
ph0_97 = tNow_98;
runFrom_101 = Arr(GetC(kick_76, "wx", ref _ic401[148]), GetC(kick_76, "wz", ref _ic401[149]));
InvokeC(SFX_22, "tap", ref _mc404[28]);
return default;
}, 3, "release", false);
launch_137 = Fn((V _self405, int _argc406, V _a408, V _a409, V _a410, V _a411, V[] _rest407) => {
MC[] _mc414 = _mc;
IC[] _ic413 = _ic;
Tup s_412 = default;
if (_self405.IsNullish) _self405 = GlobalV;
SetC(ball_99, "st", ((V)("fly")), ref _ic413[150]);
SetC(ball_99, "S", shotS_105, ref _ic413[151]);
SetC(ball_99, "tl", tNow_98, ref _ic413[152]);
SetC(ball_99, "fired", ((V)(0D)), ref _ic413[153]);
SetC(ball_99, "live", ((V)(0D)), ref _ic413[154]);
SetC(ball_99, "snap", V.Null, ref _ic413[155]);
kickT_108 = tNow_98;
InvokeC(SFX_22, "thud", ref _mc414[29]);
Call(GV("setTimeout", ref _ic413[158]), V.Undef, GetC(SFX_22, "whoosh", ref _ic413[157]), ((V)(40D)));
s_412 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic413[159]), GetC(ball_99, "y", ref _ic413[160]), GetC(ball_99, "z", ref _ic413[161]));
Invoke(ctx_39, "burst", s_412.Get(0), Add(s_412.Get(1), ((V)(4D))), ((V)("dust")), ((V)(7D)), Lit(ref _sh[17], _ln[17], ((V)(70D)), ((V)(0.6)), fxG_64));
Invoke(ctx_39, "burst", s_412.Get(0), s_412.Get(1), ((V)("star")), ((V)(6D)), Lit(ref _sh[18], _ln[18], ((V)(150D)), ((V)(0.45)), fxG_64, ((V)("#fff6c8"))));
dv_114 = Call(plan_134, V.Undef, shotS_105);
SetC(dv_114, "at", tNow_98, ref _ic413[162]);
SetC(dv_114, "from", Arr(kx_110, ((V)(kH_111)), th_112), ref _ic413[163]);
phase_96.Set("fly");
return default;
}, 0, "launch", false);
settle_138 = Fn((V _self415, int _argc416, V goal_422, V txt_423, V col_424, V _a421, V[] _rest417) => {
MC[] _mc426 = _mc;
IC[] _ic425 = _ic;
if (_self415.IsNullish) _self415 = GlobalV;
if (Truthy(outcome_103)) {
return default;
}
outcome_103 = ((V)((Truthy(goal_422) ? "goal" : "miss")));
SetIdx(res_94, shot_95, ((V)((Truthy(goal_422) ? 1D : 0D))));
Call(drawDots_117, V.Undef);
phase_96.Set("after");
ph0_97 = tNow_98;
InvokeC(ctx_39, "timer", ref _mc426[31], ((V)(ToStrS(GetLen(InvokeC(res_94, "filter", ref _mc426[30], GV("Boolean", ref _ic425[164])))))), ((V)("goal")));
if (!(Truthy(goal_422))) {
InvokeC(ctx_39, "hearts", ref _mc426[32], ((V)(Max(0D, (ToNum((GetC(ctx_39, "heartsLeft", ref _ic425[166]).IsNullish ? ((V)(3D)) : GetC(ctx_39, "heartsLeft", ref _ic425[165]))) - 1D)))));
}
if (Truthy(goal_422)) {
double pts_427 = 0;
V corner_428 = default;
V top_429 = default;
Tup g_430 = default;
pts_427 = 100D;
corner_428 = ((System.Math.Abs(ToNum(GetC(ball_99, "x", ref _ic425[167]))) > 1.2) ? V.True : V.False);
top_429 = (GtN(GetC(ball_99, "y", ref _ic425[168]), 1.25) ? V.True : V.False);
if (Truthy(corner_428)) {
pts_427 = (pts_427 + 50D);
}
if (Truthy(top_429)) {
pts_427 = (pts_427 + 50D);
}
g_430 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic425[169]), GetC(ball_99, "y", ref _ic425[170]), ((V)(GZ_47)));
if (Truthy(GetC(YG_16, "pay", ref _ic425[171]))) {
InvokeC(GetC(YG_16, "pay", ref _ic425[172]), "hit", ref _mc426[33], ((V)((Truthy((corner_428 is var _t431 && Truthy(_t431) ? _t431 : top_429)) ? 1D : 0D))), ((V)((ToNum(W_42) / 2D))), ((V)(((ToNum(H_43) * 0.42) + 40D))));
}
InvokeC(ctx_39, "add", ref _mc426[34], ((V)(pts_427)));
Invoke(ctx_39, "toast", ((V)("Goal!")), ((V)((ToNum(W_42) / 2D))), ((V)((ToNum(H_43) * 0.42))), ((V)("#ffe36e")), (true ? V.True : V.False));
Invoke(ctx_39, "burst", g_430.Get(0), g_430.Get(1), ((V)("confetti")), ((V)(22D)), Lit(ref _sh[19], _ln[19], ((V)(170D)), fxG_64));
InvokeC(SFX_22, "score", ref _mc426[35]);
InvokeC(kick_76, "play", ref _mc426[36], ((V)("idle")));
InvokeC(keeper_75, "play", ref _mc426[37], ((V)("surprised")));
} else {
Invoke(ctx_39, "toast", txt_423, ((V)((ToNum(W_42) / 2D))), ((V)((ToNum(H_43) * 0.42))), (col_424 is var _t432 && Truthy(_t432) ? _t432 : ((V)("#ffffff"))), (true ? V.True : V.False));
InvokeC(SFX_22, "miss", ref _mc426[38]);
if (SEqS(txt_423, "Saved!")) {
InvokeC(keeper_75, "play", ref _mc426[39], ((V)("happy")));
}
InvokeC(kick_76, "play", ref _mc426[40], ((V)("idle")));
}
return default;
}, 3, "settle", false);
{ V _t433 = ctx_39;
if (_t433.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t433));
{ V _t434 = Get(_t433, "bg");
bg_40 = _t434; }
{ V _t435 = Get(_t433, "fg");
fg_41 = _t435; }
{ V _t436 = Get(_t433, "W");
W_42 = _t436; }
{ V _t437 = Get(_t433, "H");
H_43 = _t437; } }
CAM_44 = Arr(((V)(4D)), ((V)(0.984)), ((V)(144D)), ((V)(198D)));
P_45 = InvokeSpread(YG_16, "cam", new ArrBuilder().Spread(CAM_44).V);
G_46 = 9.8;
GZ_47 = 7D;
GW_48 = 1.9;
GH_49 = 1.9;
BR_50 = 0.11;
B0_51 = new Tup(((V)(0D)), ((V)(BR_50)), ((V)(1D)));
KZ_52 = (GZ_47 - 0.45);
SM_53 = GetC(YG_16, "SM", ref _ic438[173]);
toW_54 = FnTup((V _arrowThis448, int _argc439, V sx_445, V sy_446, V z_447, V _a444, V[] _rest440) => {
double k_449 = 0;
k_449 = ((ToNum(GetI(CAM_44, 0)) / ToNum(Add(GetI(CAM_44, 0), z_447))) * ToNum(GetI(CAM_44, 3)));
return new Tup(((V)(((ToNum(sx_445) - (ToNum(W_42) / 2D)) / k_449))), ((V)((ToNum(GetI(CAM_44, 1)) - ((ToNum(sy_446) - ToNum(GetI(CAM_44, 2))) / k_449)))));
return default;
}, 3, "", true);
InvokeC(YG_16, "yard", ref _mc450[41], bg_40, Lit(ref _sh[20], _ln[20], GetI(CAM_44, 2), (false ? V.True : V.False)));
line_55 = Fn((V _arrowThis461, int _argc451, V pts_457, V w_458, V p_459, V op_460, V[] _rest452) => {
MC[] _mc471 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[21], _ln[21], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_457, "map", ref _mc471[42], Fn((V _arrowThis469, int _argc462, V q_468, V _a465, V _a466, V _a467, V[] _rest463) => {
Tup s_470 = default;
s_470 = CallT(P_45, V.Undef, GetI(q_468, 0), ((V)(0D)), GetI(q_468, 1));
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_470.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_470.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc471[43], ((V)("L")))).End())), ((V)("none")), ((V)("#ffffff")), (w_458 is var _t472 && Truthy(_t472) ? _t472 : ((V)(2.5))), (op_460 is var _t473 && Truthy(_t473) ? _t473 : ((V)(0.9))), ((V)("round"))), (p_459 is var _t474 && Truthy(_t474) ? _t474 : bg_40));
}, 4, "", true);
{
double i_475 = 0;
i_475 = 0D;
while (true) {
if (!((i_475 < 9D))) break;
double z0_477 = 0;
V a_478 = default;
V b_479 = default;
V c_480 = default;
V d_481 = default;
z0_477 = ((-1.2) + (i_475 * 1.1));
a_478 = Call(P_45, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)(z0_477)));
b_479 = Call(P_45, V.Undef, ((V)(14D)), ((V)(0D)), ((V)(z0_477)));
c_480 = Call(P_45, V.Undef, ((V)(14D)), ((V)(0D)), ((V)((z0_477 + 0.55))));
d_481 = Call(P_45, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)((z0_477 + 0.55))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[22], _ln[22], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_478, b_479, c_480, d_481), "map", ref _mc450[44], Fn((V _arrowThis489, int _argc482, V s_488, V _a485, V _a486, V _a487, V[] _rest483) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(s_488, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(s_488, 1))).End()));
}, 1, "", true)), "join", ref _mc450[45], ((V)("L")))).S("Z").End())), ((V)("#ffffff")), ((V)(0.07))), bg_40);
i_475++;
}
}
Call(line_55, V.Undef, Arr(Arr(((V)((-6D))), ((V)(GZ_47))), Arr(((V)(6D)), ((V)(GZ_47)))));
Call(line_55, V.Undef, Arr(Arr(((V)((-3.1))), ((V)(GZ_47))), Arr(((V)((-3.1))), ((V)((GZ_47 - 2.2)))), Arr(((V)(3.1)), ((V)((GZ_47 - 2.2)))), Arr(((V)(3.1)), ((V)(GZ_47)))));
Call(line_55, V.Undef, Arr(Arr(((V)((-2.4))), ((V)(GZ_47))), Arr(((V)((-2.4))), ((V)((GZ_47 - 0.8)))), Arr(((V)(2.4)), ((V)((GZ_47 - 0.8)))), Arr(((V)(2.4)), ((V)(GZ_47)))), ((V)(2D)), bg_40, ((V)(0.7)));
Call(line_55, V.Undef, Arr(Arr(((V)((-5.2))), ((V)(GZ_47))), Arr(((V)((-5.2))), ((V)((-1.2))))), ((V)(2D)), bg_40, ((V)(0.5)));
Call(line_55, V.Undef, Arr(Arr(((V)(5.2)), ((V)(GZ_47))), Arr(((V)(5.2)), ((V)((-1.2))))), ((V)(2D)), bg_40, ((V)(0.5)));
{
JsStrBuf d_490 = null;
d_490 = JsStrBuf.Local("");
{
double i_491 = 0;
i_491 = 0D;
while (true) {
if (!((i_491 <= 18D))) break;
double a_493 = 0;
Tup s_494 = default;
a_493 = ((System.Math.PI * i_491) / 18D);
s_494 = CallT(P_45, V.Undef, ((V)((FdLibm.Cos(a_493) * 1.1))), ((V)(0D)), ((V)(((GZ_47 - 2.2) - (FdLibm.Sin(a_493) * 0.7)))));
d_490.S((NumTruthy(i_491) ? "L" : "M")).V(Call(r2_20, V.Undef, s_494.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_494.Get(1)));
i_491++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[23], _ln[23], ((V)(d_490.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(2.2)), ((V)(0.8))), bg_40);
}
spot_56 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(0D)), B0_51.Get(2));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[24], _ln[24], spot_56.Get(0), spot_56.Get(1), ((V)(9D)), ((V)(2.6)), ((V)("#ffffff")), ((V)(0.9))), bg_40);
netG_57 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
shG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
postG_59 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_41);
ballSlotBack_60 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
ballL_61 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[25], _ln[25], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_42).S(" ").V(H_43).End())), ((V)("yg-layer")), ((V)("none")), ((V)("pointer-events:none;z-index:2"))), GetC(fg_41, "parentNode", ref _ic438[174]));
trailG_62 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
ballSlot_63 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
fxG_64 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
aimL_65 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[26], _ln[26], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_42).S(" ").V(H_43).End())), ((V)("yg-layer")), ((V)("none")), ((V)("pointer-events:none;z-index:4"))), GetC(fg_41, "parentNode", ref _ic438[175]));
pathG_66 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, aimL_65);
bandG_67 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, aimL_65);
NX_68 = 18D;
NY_69 = 9D;
ND_70 = 1.1;
bulge_71 = Lit(ref _sh[27], _ln[27], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-9D))));
{
Tup a_495 = default;
Tup b_496 = default;
Tup c_497 = default;
Tup d_498 = default;
double w_499 = 0;
V pth_500 = default;
a_495 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(0D)), ((V)(GZ_47)));
b_496 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(GH_49)), ((V)(GZ_47)));
c_497 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(GH_49)), ((V)(GZ_47)));
d_498 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(0D)), ((V)(GZ_47)));
w_499 = (0.08 * ToNum(a_495.Get(2)));
pth_500 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_495.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_495.Get(1))).S("L").V(Call(r2_20, V.Undef, b_496.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_496.Get(1))).S("L").V(Call(r2_20, V.Undef, c_497.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_497.Get(1))).S("L").V(Call(r2_20, V.Undef, d_498.Get(0))).S(" ").V(Call(r2_20, V.Undef, d_498.Get(1))).End()));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[28], _ln[28], pth_500, ((V)("none")), ((V)("#c9d2dc")), Call(r2_20, V.Undef, ((V)((w_499 + 1.6)))), ((V)("round"))), postG_59);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[29], _ln[29], pth_500, ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)(w_499))), ((V)("round"))), postG_59);
}
kp_73 = InvokeC(ctx_39, "opponent", ref _mc450[46]);
kpName_74 = InvokeC(ctx_39, "nameOf", ref _mc450[47], kp_73);
keeper_75 = InvokeC(ctx_39, "creature", ref _mc450[48], kp_73, Lit(ref _sh[30], _ln[30], ((V)(0D))));
kick_76 = InvokeC(ctx_39, "creature", ref _mc450[49], GetC(ctx_39, "playerKey", ref _ic438[176]), Lit(ref _sh[31], _ln[31], ((V)(160D))));
RUN0_77 = new Tup(((V)((-1D))), ((V)((-0.25))));
KICKAT_78 = new Tup(((V)((-0.3))), ((V)(0.82)));
KS_79 = 0.55;
kShadow_80 = Invoke(YG_16, "shadow", shG_58, ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(0.2)));
pShadow_81 = Invoke(YG_16, "shadow", shG_58, ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(0.2)));
bShadow_82 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[32], _ln[32], ((V)("#3a2a55")), ((V)(0.2))), shG_58);
bDefs_83 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, ballL_61);
bClip_84 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[33], _ln[33], ((V)("skBallClip"))), bDefs_83);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[34], _ln[34], ((V)(9.6))), bClip_84);
bGr_85 = Call(S_17, V.Undef, ((V)("radialGradient")), Lit(ref _sh[35], _ln[35], ((V)("skBallBody")), ((V)("0.4")), ((V)("0.35")), ((V)("0.75"))), bDefs_83);
InvokeC(Arr(Arr(((V)("0")), ((V)("#ffffff"))), Arr(((V)("0.55")), ((V)("#f2f4f8"))), Arr(((V)("1")), ((V)("#c3cad6")))), "forEach", ref _mc450[50], Fn((V _arrowThis508, int _argc501, V q_507, V _a504, V _a505, V _a506, V[] _rest502) => {
return Call(S_17, V.Undef, ((V)("stop")), Lit(ref _sh[36], _ln[36], GetI(q_507, 0), GetI(q_507, 1)), bGr_85);
}, 1, "", true));
bSh_86 = Call(S_17, V.Undef, ((V)("radialGradient")), Lit(ref _sh[37], _ln[37], ((V)("skBallShade")), ((V)("0.42")), ((V)("0.38")), ((V)("0.68"))), bDefs_83);
InvokeC(Arr(Arr(((V)("0.55")), ((V)("#1e1430")), ((V)("0"))), Arr(((V)("1")), ((V)("#1e1430")), ((V)("0.38")))), "forEach", ref _mc450[51], Fn((V _arrowThis516, int _argc509, V q_515, V _a512, V _a513, V _a514, V[] _rest510) => {
return Call(S_17, V.Undef, ((V)("stop")), Lit(ref _sh[38], _ln[38], GetI(q_515, 0), GetI(q_515, 1), GetI(q_515, 2)), bSh_86);
}, 1, "", true));
pent_87 = Fn((V _arrowThis527, int _argc517, V cx_523, V cy_524, V R_525, V rot_526, V[] _rest518) => {
JsStrBuf d_528 = null;
d_528 = JsStrBuf.Local("");
{
double i_529 = 0;
i_529 = 0D;
while (true) {
if (!((i_529 < 5D))) break;
double a_531 = 0;
a_531 = ((ToNum(Add(rot_526, ((V)((i_529 * 72D))))) * System.Math.PI) / 180D);
d_528.S((NumTruthy(i_529) ? "L" : "M")).V(Call(r2_20, V.Undef, Add(cx_523, ((V)((FdLibm.Cos(a_531) * ToNum(R_525))))))).S(" ").V(Call(r2_20, V.Undef, Add(cy_524, ((V)((FdLibm.Sin(a_531) * ToNum(R_525)))))));
i_529++;
}
}
return ((V)(string.Concat(d_528.Str, "Z")));
return default;
}, 4, "", true);
bG_88 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballSlot_63);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[39], _ln[39], ((V)(10D)), ((V)("url(#skBallBody)"))), bG_88);
bRot_89 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[40], _ln[40], ((V)("url(#skBallClip)"))), bG_88);
{
JsStrBuf seams_532 = null;
V patches_533 = default;
seams_532 = new JsStrBuf("");
patches_533 = Call(pent_87, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(3.5)), ((V)((-90D))));
{
double i_534 = 0;
i_534 = 0D;
while (true) {
if (!((i_534 < 5D))) break;
double a_536 = 0;
double o_537 = 0;
Tup v_538 = default;
Tup m_539 = default;
a_536 = ((((-90D) + (i_534 * 72D)) * System.Math.PI) / 180D);
o_537 = ((((-54D) + (i_534 * 72D)) * System.Math.PI) / 180D);
v_538 = new Tup(((V)((FdLibm.Cos(a_536) * 3.5))), ((V)((FdLibm.Sin(a_536) * 3.5))));
m_539 = new Tup(((V)((FdLibm.Cos(a_536) * 6.3))), ((V)((FdLibm.Sin(a_536) * 6.3))));
patches_533 = Add(patches_533, Call(pent_87, V.Undef, ((V)((FdLibm.Cos(o_537) * 9.9))), ((V)((FdLibm.Sin(o_537) * 9.9))), ((V)(3.4)), ((V)((((-54D) + (i_534 * 72D)) + 180D)))));
seams_532.S("M").V(Call(r2_20, V.Undef, v_538.Get(0))).S(" ").V(Call(r2_20, V.Undef, v_538.Get(1))).S("L").V(Call(r2_20, V.Undef, m_539.Get(0))).S(" ").V(Call(r2_20, V.Undef, m_539.Get(1)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc450[52], Fn((V _arrowThis547, int _argc540, V sd_546, V _a543, V _a544, V _a545, V[] _rest541) => {
double b_548 = 0;
b_548 = (a_536 + (ToNum(sd_546) * 0.42));
seams_532.S("M").V(Call(r2_20, V.Undef, m_539.Get(0))).S(" ").V(Call(r2_20, V.Undef, m_539.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((FdLibm.Cos(b_548) * 8.4))))).S(" ").V(Call(r2_20, V.Undef, ((V)((FdLibm.Sin(b_548) * 8.4)))));
return default;
}, 1, "", true));
i_534++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[41], _ln[41], ((V)(seams_532.Str)), ((V)("none")), ((V)("#8d96a6")), ((V)(0.7)), ((V)("round"))), bRot_89);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[42], _ln[42], patches_533, ((V)("#262433")), ((V)("#262433")), ((V)(0.5)), ((V)("round"))), bRot_89);
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[43], _ln[43], ((V)(10D)), ((V)("url(#skBallShade)"))), bG_88);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[44], _ln[44], ((V)((-3.4))), ((V)((-4.2))), ((V)(3.2)), ((V)(2.1)), ((V)("#ffffff")), ((V)(0.75)), ((V)("rotate(-30 -3.4 -4.2)"))), bG_88);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[45], _ln[45], ((V)(10D)), ((V)("none")), ((V)("#2b2838")), ((V)(1.1))), bG_88);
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
kx0_113 = 0D;
dv_114 = V.Null;
kickReact_115 = 0D;
dotsEl_116 = InvokeC(GV("document", ref _ic438[177]), "createElement", ref _mc450[53], ((V)("div")));
SetC(dotsEl_116, "className", ((V)("yg-pill")), ref _ic438[178]);
SetC(GetC(dotsEl_116, "style", ref _ic438[179]), "cssText", ((V)("position:absolute;left:50%;top:12.5%;transform:translateX(-50%);display:flex;gap:6px;padding:6px 10px;font-size:14px;")), ref _ic438[180]);
posAt_122 = FnTup((V _arrowThis557, int _argc549, V S1_555, V t_556, V _a553, V _a554, V[] _rest550) => {
IC[] _ic563 = _ic;
V f_558 = default;
double i_559 = 0;
double u_560 = 0;
V A_561 = default;
V B_562 = default;
f_558 = Call(cl_18, V.Undef, ((V)((ToNum(t_556) / DT_91))), ((V)(0D)), ((V)((ToNum(GetLen(GetC(S1_555, "pos", ref _ic563[181]))) - 1.001))));
i_559 = System.Math.Floor(ToNum(f_558));
u_560 = (ToNum(f_558) - i_559);
A_561 = GetIdx(GetC(S1_555, "pos", ref _ic563[182]), i_559);
B_562 = GetIdx(GetC(S1_555, "pos", ref _ic563[183]), (i_559 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetI(A_561, 0), GetI(B_562, 0), ((V)(u_560))), Call(lerp_19, V.Undef, GetI(A_561, 1), GetI(B_562, 1), ((V)(u_560))), Call(lerp_19, V.Undef, GetI(A_561, 2), GetI(B_562, 2), ((V)(u_560))));
return default;
}, 2, "", true);
BALLK_125 = 0.75;
D2R_126 = (System.Math.PI / 180D);
PIV_127 = 0.44;
REACH_128 = 0.8;
pivOf_129 = FnTup((V _arrowThis572, int _argc564, V x_570, V h_571, V _a568, V _a569, V[] _rest565) => {
return new Tup(x_570, Add(h_571, ((V)(PIV_127))));
}, 2, "", true);
pawOf_130 = FnTup((V _arrowThis582, int _argc573, V pv_579, V s_580, V t_581, V _a578, V[] _rest574) => {
return new Tup(Add(GetI(pv_579, 0), ((V)((FdLibm.Sin((ToNum(t_581) * D2R_126)) * REACH_128)))), Add(GetI(pv_579, 1), ((V)((FdLibm.Cos((ToNum(t_581) * D2R_126)) * REACH_128)))));
}, 3, "", true);
kickKey_139 = Fn((V _arrowThis591, int _argc583, V k_589, V a_590, V _a587, V _a588, V[] _rest584) => {
if (string.Equals(phase_96.Str, "aim")) {
Call(release_136, V.Undef, k_589, a_590);
}
return (true ? V.True : V.False);
return default;
}, 2, "", true);
api_140 = NewObj(14).Put("start", Fn((V _self592, int _argc593, V _a595, V _a596, V _a597, V _a598, V[] _rest594) => {
MC[] _mc600 = _mc;
IC[] _ic599 = _ic;
if (_self592.IsNullish) _self592 = GlobalV;
shot_95 = 0D;
SetC(res_94, "length", ((V)(0D)), ref _ic599[184]);
if (Truthy(GetC(YG_16, "pay", ref _ic599[185]))) {
InvokeC(GetC(YG_16, "pay", ref _ic599[186]), "start", ref _mc600[54], ctx_39, Arr(Arr(((V)("goal")), ((V)("goals")), ((V)(2D))), Arr(((V)("corner or top goal")), ((V)("corner or top goals")), ((V)(4D)))));
}
InvokeC(ctx_39, "setScore", ref _mc600[55], ((V)(0D)));
InvokeC(ctx_39, "hearts", ref _mc600[56], ((V)(3D)));
aim_100 = V.Null;
Call(resetShot_119, V.Undef);
return default;
}, 0, "start", false)).Put("down", Fn((V _self601, int _argc602, V p_608, V _a605, V _a606, V _a607, V[] _rest603) => {
IC[] _ic609 = _ic;
if (_self601.IsNullish) _self601 = GlobalV;
if (string.Equals(phase_96.Str, "aim")) {
aim_100 = Lit(ref _sh[46], _ln[46], GetC(p_608, "x", ref _ic609[187]), GetC(p_608, "y", ref _ic609[188]), GetC(p_608, "x", ref _ic609[189]), GetC(p_608, "y", ref _ic609[190]), V.Null, V.Null);
}
return default;
}, 1, "down", false)).Put("move", Fn((V _self610, int _argc611, V p_617, V _a614, V _a615, V _a616, V[] _rest612) => {
IC[] _ic618 = _ic;
if (_self610.IsNullish) _self610 = GlobalV;
if (Truthy(aim_100)) {
SetC(aim_100, "x", GetC(p_617, "x", ref _ic618[191]), ref _ic618[192]);
SetC(aim_100, "y", GetC(p_617, "y", ref _ic618[193]), ref _ic618[194]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self619, int _argc620, V p_626, V _a623, V _a624, V _a625, V[] _rest621) => {
IC[] _ic629 = _ic;
V pp_627 = default;
V S0_628 = default;
if (_self619.IsNullish) _self619 = GlobalV;
if (!(Truthy(aim_100))) {
return default;
}
if (Truthy(p_626)) {
SetC(aim_100, "x", GetC(p_626, "x", ref _ic629[195]), ref _ic629[196]);
SetC(aim_100, "y", GetC(p_626, "y", ref _ic629[197]), ref _ic629[198]);
}
pp_627 = (GetC(aim_100, "force", ref _ic629[199]) is var _t630 && Truthy(_t630) ? _t630 : Call(pullOf_123, V.Undef, Lit(ref _sh[47], _ln[47], ((V)((ToNum(GetC(aim_100, "x", ref _ic629[200])) - ToNum(GetC(aim_100, "x0", ref _ic629[201]))))), ((V)((ToNum(GetC(aim_100, "y", ref _ic629[202])) - ToNum(GetC(aim_100, "y0", ref _ic629[203]))))))));
S0_628 = GetC(aim_100, "S", ref _ic629[204]);
if ((!(Truthy(pp_627)) || !string.Equals(phase_96.Str, "aim"))) {
aim_100 = V.Null;
Call(drawPath_124, V.Undef, V.Null);
return default;
}
Call(release_136, V.Undef, GetC(pp_627, "k", ref _ic629[205]), GetC(pp_627, "a", ref _ic629[206]), S0_628);
return default;
}, 1, "up", false)).Put("key", Fn((V _self631, int _argc632, V k_638, V dn_639, V _a636, V _a637, V[] _rest633) => {
if (_self631.IsNullish) _self631 = GlobalV;
if (!(Truthy(dn_639))) {
return default;
}
if ((SEqS(k_638, "ArrowUp") || SEqS(k_638, " "))) {
return Call(kickKey_139, V.Undef, ((V)(0.3)), ((V)(0D)));
}
if (SEqS(k_638, "ArrowLeft")) {
return Call(kickKey_139, V.Undef, ((V)(0.4)), ((V)((-0.55))));
}
if (SEqS(k_638, "ArrowRight")) {
return Call(kickKey_139, V.Undef, ((V)(0.4)), ((V)(0.55)));
}
return default;
}, 2, "key", false)).Put("_aim", Fn((V _arrowThis648, int _argc640, V k_646, V a_647, V _a644, V _a645, V[] _rest641) => {
aim_100 = Lit(ref _sh[49], _ln[49], ((V)((ToNum(W_42) * 0.6))), ((V)((ToNum(H_43) * 0.35))), ((V)(((ToNum(W_42) * 0.6) - (ToNum(a_647) * 60D)))), ((V)((((ToNum(H_43) * 0.35) + 16D) + (ToNum(k_646) * PULL_90)))), Lit(ref _sh[48], _ln[48], k_646, a_647), V.Null);
return default;
}, 2, "_aim", true)).Put("_shoot", Fn((V _arrowThis657, int _argc649, V k_655, V a_656, V _a653, V _a654, V[] _rest650) => {
if (string.Equals(phase_96.Str, "aim")) {
Call(release_136, V.Undef, k_655, (a_656.IsNullish ? ((V)(0D)) : a_656));
}
return default;
}, 2, "_shoot", true)).Put("_sim", Fn((V _arrowThis666, int _argc658, V k_664, V a_665, V _a662, V _a663, V[] _rest659) => {
MC[] _mc678 = _mc;
IC[] _ic668 = _ic;
V S1_667 = default;
S1_667 = Call(sim_121, V.Undef, k_664, a_665);
return Lit(ref _sh[50], _ln[50], GetC(S1_667, "res", ref _ic668[207]), (GetC(S1_667, "cross", ref _ic668[208]) is var _t679 && !Truthy(_t679) ? _t679 : InvokeC(GetC(S1_667, "cross", ref _ic668[209]), "map", ref _mc678[58], Fn((V _arrowThis676, int _argc669, V v_675, V _a672, V _a673, V _a674, V[] _rest670) => {
MC[] _mc677 = _mc;
return ((V)(ToNum(InvokeC(v_675, "toFixed", ref _mc677[57], ((V)(2D))))));
}, 1, "", true))), (GetC(S1_667, "kAt", ref _ic668[210]) is var _t689 && !Truthy(_t689) ? _t689 : InvokeC(GetC(S1_667, "kAt", ref _ic668[211]), "map", ref _mc678[60], Fn((V _arrowThis687, int _argc680, V v_686, V _a683, V _a684, V _a685, V[] _rest681) => {
MC[] _mc688 = _mc;
return ((V)(ToNum(InvokeC(v_686, "toFixed", ref _mc688[59], ((V)(2D))))));
}, 1, "", true))), ((V)(ToNum(InvokeC(GetC(S1_667, "tK", ref _ic668[212]), "toFixed", ref _mc678[61], ((V)(2D)))))));
return default;
}, 2, "_sim", true)).Put("_skill", Fn((V _arrowThis697, int _argc690, V v_696, V _a693, V _a694, V _a695, V[] _rest691) => {
skill_102 = v_696;
return default;
}, 1, "_skill", true)).Put("_state", Fn((V _arrowThis704, int _argc698, V _a700, V _a701, V _a702, V _a703, V[] _rest699) => {
MC[] _mc705 = _mc;
IC[] _ic715 = _ic;
return Lit(ref _sh[52], _ln[52], ((V)(phase_96.Str)), ((V)(shot_95)), InvokeC(res_94, "slice", ref _mc705[62]), (ball_99 is var _t716 && !Truthy(_t716) ? _t716 : InvokeC(Arr(GetC(ball_99, "x", ref _ic715[213]), GetC(ball_99, "y", ref _ic715[214]), GetC(ball_99, "z", ref _ic715[215])), "map", ref _mc705[64], Fn((V _arrowThis713, int _argc706, V v_712, V _a709, V _a710, V _a711, V[] _rest707) => {
MC[] _mc714 = _mc;
return ((V)(ToNum(InvokeC(v_712, "toFixed", ref _mc714[63], ((V)(2D))))));
}, 1, "", true))), (dv_114 is var _t717 && !Truthy(_t717) ? _t717 : Lit(ref _sh[51], _ln[51], GetC(dv_114, "kind", ref _ic715[216]), GetC(dv_114, "s", ref _ic715[217]), ((V)(ToNum(InvokeC(GetC(dv_114, "x", ref _ic715[218]), "toFixed", ref _mc705[65], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(dv_114, "h", ref _ic715[219]), "toFixed", ref _mc705[66], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(dv_114, "t", ref _ic715[220]), "toFixed", ref _mc705[67], ((V)(1D)))))))));
}, 0, "_state", true)).Put("_ready", Fn((V _arrowThis724, int _argc718, V _a720, V _a721, V _a722, V _a723, V[] _rest719) => {
return ((string.Equals(phase_96.Str, "aim") && !(Truthy(aim_100))) ? V.True : V.False);
}, 0, "_ready", true)).Put("celebrate", Fn((V _self725, int _argc726, V st_732, V _a729, V _a730, V _a731, V[] _rest727) => {
MC[] _mc733 = _mc;
if (_self725.IsNullish) _self725 = GlobalV;
InvokeC(kick_76, "play", ref _mc733[68], ((V)((GeN(st_732, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self734, int _argc735, V _a737, V _a738, V _a739, V _a740, V[] _rest736) => {
MC[] _mc741 = _mc;
if (_self734.IsNullish) _self734 = GlobalV;
InvokeC(aimL_65, "remove", ref _mc741[69]);
InvokeC(ballL_61, "remove", ref _mc741[70]);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self742, int _argc743, V dt_749, V t_750, V _a747, V _a748, V[] _rest744) => {
MC[] _mc765 = _mc;
IC[] _ic761 = _ic;
double ts_751 = 0;
double bo_752 = 0;
V KE_753 = default;
Tup s_754 = default;
double r_755 = 0;
V inG_756 = default;
V front_757 = default;
Tup g0_758 = default;
V hk_759 = default;
if (_self742.IsNullish) _self742 = GlobalV;
tNow_98 = t_750;
ts_751 = (ToNum(t_750) - ToNum(ph0_97));
if (string.Equals(phase_96.Str, "aim")) {
V pp_760 = default;
pp_760 = V.Null;
if (Truthy(aim_100)) {
pp_760 = (GetC(aim_100, "force", ref _ic761[221]) is var _t762 && Truthy(_t762) ? _t762 : Call(pullOf_123, V.Undef, Lit(ref _sh[53], _ln[53], ((V)((ToNum(GetC(aim_100, "x", ref _ic761[222])) - ToNum(GetC(aim_100, "x0", ref _ic761[223]))))), ((V)((ToNum(GetC(aim_100, "y", ref _ic761[224])) - ToNum(GetC(aim_100, "y0", ref _ic761[225]))))))));
SetC(aim_100, "p", pp_760, ref _ic761[226]);
SetC(aim_100, "S", (Truthy(pp_760) ? (Truthy(((GetC(aim_100, "S", ref _ic761[230]) is var _t763 && !Truthy(_t763) ? _t763 : (SEq(GetC(GetC(aim_100, "S", ref _ic761[231]), "k", ref _ic761[232]), GetC(pp_760, "k", ref _ic761[233])) ? V.True : V.False)) is var _t764 && !Truthy(_t764) ? _t764 : (SEq(GetC(GetC(aim_100, "S", ref _ic761[234]), "a", ref _ic761[235]), GetC(pp_760, "a", ref _ic761[236])) ? V.True : V.False))) ? GetC(aim_100, "S", ref _ic761[227]) : Call(sim_121, V.Undef, GetC(pp_760, "k", ref _ic761[228]), GetC(pp_760, "a", ref _ic761[229]))) : V.Null), ref _ic761[237]);
Call(drawPath_124, V.Undef, GetC(aim_100, "S", ref _ic761[238]));
}
wind_104 = Call(lerp_19, V.Undef, wind_104, ((V)((Truthy(pp_760) ? (0.35 + (0.65 * ToNum(GetC(pp_760, "k", ref _ic761[239])))) : 0D))), ((V)((1D - Pow(0.002, ToNum(dt_749))))));
SetC(kick_76, "wx", ((V)((ToNum(RUN0_77.Get(0)) - (0.08 * ToNum(wind_104))))), ref _ic761[240]);
SetC(kick_76, "wz", ((V)((ToNum(RUN0_77.Get(1)) - (0.1 * ToNum(wind_104))))), ref _ic761[241]);
InvokeC(kick_76, "yaw", ref _mc765[71], ((V)((160D + (6D * FdLibm.Sin((ToNum(t_750) / 900D)))))));
InvokeC(kick_76, "pose", ref _mc765[72], Lit(ref _sh[54], _ln[54], ((V)((0.1 * ToNum(wind_104)))), ((V)(((-4D) * ToNum(wind_104)))), ((V)((25D + (45D * ToNum(wind_104))))), ((V)((20D + (35D * ToNum(wind_104))))), ((V)((2D * ToNum(wind_104))))));
} else {
if (string.Equals(phase_96.Str, "run")) {
V u_766 = default;
double PL_767 = 0;
double e_768 = 0;
double ee_769 = 0;
u_766 = Call(cl_18, V.Undef, ((V)((ts_751 / RUN_93))), ((V)(0D)), ((V)(1D)));
PL_767 = 0.78;
e_768 = (LtN(u_766, PL_767) ? (ToNum(u_766) / PL_767) : 1D);
ee_769 = ((e_768 * e_768) * (1.6 - (0.6 * e_768)));
SetC(kick_76, "wx", Call(lerp_19, V.Undef, GetI(runFrom_101, 0), KICKAT_78.Get(0), ((V)(ee_769))), ref _ic761[242]);
SetC(kick_76, "wz", Call(lerp_19, V.Undef, GetI(runFrom_101, 1), KICKAT_78.Get(1), ((V)(ee_769))), ref _ic761[243]);
InvokeC(kick_76, "yaw", ref _mc765[73], Call(lerp_19, V.Undef, ((V)(150D)), ((V)(168D)), ((V)(e_768))));
if (LtN(u_766, PL_767)) {
double ph_770 = 0;
double sn_771 = 0;
double up_772 = 0;
ph_770 = ((e_768 * System.Math.PI) * 3D);
sn_771 = FdLibm.Sin(ph_770);
up_772 = System.Math.Abs(sn_771);
InvokeC(kick_76, "pose", ref _mc765[74], Lit(ref _sh[55], _ln[55], ((V)((9D + (3D * e_768)))), ((V)((0.05 - (0.1 * up_772)))), ((V)((4D * up_772))), ((V)((Max(0D, sn_771) * 7D))), ((V)((Max(0D, (-sn_771)) * 7D))), ((V)((35D - (45D * sn_771)))), ((V)((35D + (45D * sn_771)))), ((V)((4D * sn_771)))));
} else {
V v_773 = default;
v_773 = Call(SM_53, V.Undef, ((V)(((ToNum(u_766) - PL_767) / (1D - PL_767)))));
InvokeC(kick_76, "pose", ref _mc765[75], Lit(ref _sh[56], _ln[56], Call(lerp_19, V.Undef, ((V)(12D)), ((V)((-7D))), v_773), ((V)((0.1 * ToNum(v_773)))), ((V)(0D)), ((V)((10D * ToNum(v_773)))), Call(lerp_19, V.Undef, ((V)(35D)), ((V)(95D)), v_773), Call(lerp_19, V.Undef, ((V)(35D)), ((V)(55D)), v_773), ((V)(((-6D) * ToNum(v_773))))));
}
if (GeN(u_766, 1D)) {
Call(launch_137, V.Undef);
ph0_97 = t_750;
}
} else {
double kt_774 = 0;
double rk_775 = 0;
kt_774 = (ToNum(t_750) - ToNum(kickT_108));
rk_775 = (Truthy(outcome_103) ? (ToNum(t_750) - ToNum(ph0_97)) : 0D);
if ((!(Truthy(outcome_103)) || (rk_775 < 250D))) {
InvokeC(kick_76, "pose", ref _mc765[76], Call(track_21, V.Undef, Arr(Arr(((V)(0D)), Lit(ref _sh[57], _ln[57], ((V)(14D)), ((V)((-0.1))), ((V)(5D)), ((V)(12D)), ((V)(105D)), ((V)((-15D))), ((V)(7D)))), Arr(((V)(110D)), Lit(ref _sh[58], _ln[58], ((V)(10D)), ((V)((-0.04))), ((V)(7D)), ((V)(8D)), ((V)(90D)), ((V)(10D)), ((V)(5D)))), Arr(((V)(300D)), Lit(ref _sh[59], _ln[59], ((V)(4D)), ((V)(0.06)), ((V)(0D)), ((V)(1D)), ((V)(30D)), ((V)(20D)), ((V)(0D)))), Arr(((V)(520D)), Lit(ref _sh[60], _ln[60], ((V)(2D)), ((V)(0D)), ((V)(15D)), ((V)(15D))))), ((V)(kt_774))));
InvokeC(kick_76, "yaw", ref _mc765[77], Call(lerp_19, V.Undef, ((V)(168D)), ((V)(176D)), Call(cl_18, V.Undef, ((V)((kt_774 / 300D))), ((V)(0D)), ((V)(1D)))));
} else {
V tu_776 = default;
double r_777 = 0;
tu_776 = Call(SM_53, V.Undef, Call(cl_18, V.Undef, ((V)(((rk_775 - 250D) / 380D))), ((V)(0D)), ((V)(1D))));
r_777 = (rk_775 - 630D);
InvokeC(kick_76, "yaw", ref _mc765[78], Call(lerp_19, V.Undef, ((V)(176D)), ((V)(360D)), tu_776));
if ((r_777 < 0D)) {
InvokeC(kick_76, "pose", ref _mc765[79], Lit(ref _sh[61], _ln[61], ((V)((3D * FdLibm.Sin((ToNum(tu_776) * System.Math.PI))))), ((V)(20D)), ((V)(20D))));
} else {
if (SEqS(outcome_103, "goal")) {
double J_778 = 0;
double n_779 = 0;
double q_780 = 0;
double sd_781 = 0;
double up_782 = 0;
J_778 = 430D;
n_779 = System.Math.Floor((r_777 / J_778));
q_780 = ((r_777 % J_778) / J_778);
sd_781 = (NumTruthy((n_779 % 2D)) ? 1D : (-1D));
up_782 = FdLibm.Sin((q_780 * System.Math.PI));
SetC(kick_76, "wx", Add(KICKAT_78.Get(0), ((V)((ToNum(Call(lerp_19, V.Undef, ((V)((-sd_781))), ((V)(sd_781)), Call(SM_53, V.Undef, ((V)(q_780))))) * 0.16)))), ref _ic761[244]);
InvokeC(kick_76, "pose", ref _mc765[80], Lit(ref _sh[62], _ln[62], ((V)((20D * up_782))), ((V)((((q_780 < 0.12) || (q_780 > 0.88)) ? 0.12 : ((-0.08) * up_782)))), ((V)(((sd_781 * 9D) * up_782))), ((V)((118D + (12D * FdLibm.Sin((r_777 / 90D)))))), ((V)((118D - (12D * FdLibm.Sin((r_777 / 90D)))))), ((V)((4D * up_782))), ((V)((4D * up_782))), ((V)(1D)), ((V)(1D)), ((V)(0.7))));
} else {
if (!(NumTruthy(kickReact_115))) {
kickReact_115 = 1D;
InvokeC(kick_76, "play", ref _mc765[81], ((V)("sob")));
}
InvokeC(kick_76, "pose", ref _mc765[82], NewObj(0).V);
}
}
}
}
}
bo_752 = System.Math.Abs(FdLibm.Sin((ToNum(t_750) / 170D)));
KE_753 = Lit(ref _sh[63], _ln[63], ((V)((55D + (6D * FdLibm.Sin((ToNum(t_750) / 340D)))))), ((V)((55D + (6D * FdLibm.Sin(((ToNum(t_750) / 340D) + 1D)))))), ((V)((0.1 - (0.06 * bo_752)))), ((V)((2D * bo_752))), ((V)(5D)), ((V)((1.5 * Max(0D, FdLibm.Sin((ToNum(t_750) / 170D)))))), ((V)((1.5 * Max(0D, (-FdLibm.Sin((ToNum(t_750) / 170D))))))));
if (!(Truthy(dv_114))) {
kx0_113 = ToNum((kx_110 = ((V)((FdLibm.Sin((ToNum(t_750) / 650D)) * 0.25)))));
kH_111 = 0D;
th_112 = ((V)(0D));
} else {
double tt_783 = 0;
V u_784 = default;
double e_785 = 0;
V f_786 = default;
V side_787 = default;
V ld_788 = default;
tt_783 = ((ToNum(t_750) - ToNum(GetC(dv_114, "at", ref _ic761[245]))) / 1000D);
u_784 = Call(cl_18, V.Undef, ((V)(((tt_783 - ToNum(GetC(dv_114, "t0", ref _ic761[246]))) / ToNum(GetC(dv_114, "dur", ref _ic761[247]))))), ((V)(0D)), ((V)(1D)));
e_785 = (1D - Pow((1D - ToNum(u_784)), 2.4));
f_786 = Call(cl_18, V.Undef, ((V)(((tt_783 - ToNum(GetC(dv_114, "tK", ref _ic761[248]))) / 0.32))), ((V)(0D)), ((V)(1D)));
side_787 = GetC(dv_114, "s", ref _ic761[249]);
ld_788 = Call(cl_18, V.Undef, ((V)((((tt_783 - ToNum(GetC(dv_114, "t0", ref _ic761[250]))) + 0.09) / 0.09))), ((V)(0D)), ((V)(1D)));
if (Lt(((V)(tt_783)), GetC(dv_114, "t0", ref _ic761[251]))) {
SetC(KE_753, "sq", ((V)((0.1 + (0.12 * ToNum(ld_788))))), ref _ic761[252]);
SetC(KE_753, "lift", ((V)(0D)), ref _ic761[253]);
SetC(KE_753, "armL", ((V)((55D - (15D * ToNum(ld_788))))), ref _ic761[254]);
SetC(KE_753, "armR", ((V)((55D - (15D * ToNum(ld_788))))), ref _ic761[255]);
kx_110 = Call(lerp_19, V.Undef, kx_110, Add(kx_110, ((V)((ToNum((side_787 is var _t789 && Truthy(_t789) ? _t789 : ((V)(0D)))) * 0.04)))), ((V)((ToNum(ld_788) * 0.2))));
} else {
double land_790 = 0;
V ext_791 = default;
kx_110 = Add(Call(lerp_19, V.Undef, GetI(GetC(dv_114, "from", ref _ic761[256]), 0), GetC(dv_114, "x", ref _ic761[257]), ((V)(e_785))), ((V)(((ToNum(side_787) * 0.16) * ToNum(f_786)))));
land_790 = ((GtN(f_786, 0D) && LtN(f_786, 1D)) ? (FdLibm.Sin((ToNum(f_786) * System.Math.PI)) * 0.06) : 0D);
kH_111 = (LtN(u_784, 1D) ? (ToNum(GetC(dv_114, "h", ref _ic761[258])) * FdLibm.Sin(((e_785 * System.Math.PI) / 2D))) : (Max(0D, (ToNum(GetC(dv_114, "h", ref _ic761[259])) * (1D - (ToNum(f_786) * ToNum(f_786))))) + (GtN(f_786, 0.7) ? land_790 : 0D)));
th_112 = (Truthy(side_787) ? Add(Call(lerp_19, V.Undef, ((V)(0D)), GetC(dv_114, "t", ref _ic761[260]), ((V)(e_785))), ((V)((((ToNum(side_787) * 88D) - ToNum(GetC(dv_114, "t", ref _ic761[261]))) * ToNum(Call(SM_53, V.Undef, f_786)))))) : ((V)(0D)));
ext_791 = (Truthy(side_787) ? Lit(ref _sh[64], _ln[64], ((V)((40D + (95D * e_785)))), ((V)((40D + (95D * e_785)))), ((V)(((LtN(side_787, 0D) ? 3D : 7D) * e_785))), ((V)(((LtN(side_787, 0D) ? 7D : 3D) * e_785))), ((V)(((-0.1) * e_785))), ((V)(0D))) : Lit(ref _sh[65], _ln[65], ((V)((40D + (95D * e_785)))), ((V)((40D + (95D * e_785)))), ((V)((5D * e_785))), ((V)((5D * e_785))), ((V)(((-0.07) * e_785)))));
KE_753 = Object_assign(ext_791, ((SEqS(outcome_103, "goal") && GtN(f_786, 0.5)) ? Lit(ref _sh[66], _ln[66], ((V)(1D)), ((V)(0.6))) : ((SEqS(outcome_103, "miss") && GtN(f_786, 0.6)) ? Lit(ref _sh[67], _ln[67], ((V)(1D)), ((V)(0.8))) : Lit(ref _sh[68], _ln[68], ((V)(e_785)), ((V)(e_785))))));
}
if (((Gt(((V)(tt_783)), GetC(dv_114, "t0", ref _ic761[262])) && Lt(((V)(tt_783)), Add(GetC(dv_114, "tK", ref _ic761[263]), ((V)(0.1))))) && Gt(t_750, dropAt_109))) {
double hp_792 = 0;
dropAt_109 = Add(t_750, ((V)(110D)));
hp_792 = (ToNum(GetC(keeper_75, "y", ref _ic761[264])) - (ToNum(GetC(keeper_75, "size", ref _ic761[265])) * 0.8));
Invoke(ctx_39, "burst", Add(GetC(keeper_75, "x", ref _ic761[266]), ((V)((((ToNum(InvokeC(GV("Math", ref _ic761[267]), "random", ref _mc765[83])) - 0.5) * ToNum(GetC(keeper_75, "size", ref _ic761[268]))) * 0.5)))), ((V)(hp_792)), ((V)("drop")), ((V)(1D)), Lit(ref _sh[69], _ln[69], ((V)(50D)), ((V)(0.5)), fxG_64));
}
}
InvokeC(keeper_75, "pose", ref _mc765[84], KE_753);
Call(place_118, V.Undef);
if (Truthy((GetC(ball_99, "S", ref _ic761[269]) is var _t793 && !Truthy(_t793) ? _t793 : (!(Truthy(GetC(ball_99, "live", ref _ic761[270]))) ? V.True : V.False)))) {
double tt_794 = 0;
Tup p_795 = default;
V touch_796 = default;
tt_794 = ((ToNum(t_750) - ToNum(GetC(ball_99, "tl", ref _ic761[271]))) / 1000D);
p_795 = CallT(posAt_122, V.Undef, GetC(ball_99, "S", ref _ic761[272]), ((V)(tt_794)));
SetC(ball_99, "x", p_795.Get(0), ref _ic761[273]);
SetC(ball_99, "y", p_795.Get(1), ref _ic761[274]);
SetC(ball_99, "z", p_795.Get(2), ref _ic761[275]);
SetC(ball_99, "spin", ((V)((tt_794 * 16D))), ref _ic761[276]);
touch_796 = (dv_114 is var _t797 && !Truthy(_t797) ? _t797 : (((SEqS(GetC(dv_114, "kind", ref _ic761[277]), "save") || SEqS(GetC(dv_114, "kind", ref _ic761[278]), "tip")) || SEqS(GetC(dv_114, "kind", ref _ic761[279]), "block")) ? V.True : V.False));
if (Truthy((touch_796 is var _t798 && !Truthy(_t798) ? _t798 : (!(Truthy(outcome_103)) ? V.True : V.False)))) {
double lead_799 = 0;
lead_799 = (ToNum(GetC(dv_114, "tK", ref _ic761[280])) - tt_794);
if ((lead_799 < 0.07)) {
Tup sn_800 = default;
V w_801 = default;
if (!(Truthy(GetC(ball_99, "snap", ref _ic761[281])))) {
SetC(ball_99, "snap", Call(rigPaw_135, V.Undef, (SEqS(GetC(dv_114, "kind", ref _ic761[283]), "block") ? ((V)(0D)) : GetC(dv_114, "s", ref _ic761[282]))), ref _ic761[284]);
}
sn_800 = CallT(rigPaw_135, V.Undef, (SEqS(GetC(dv_114, "kind", ref _ic761[286]), "block") ? ((V)(0D)) : GetC(dv_114, "s", ref _ic761[285])));
w_801 = Call(SM_53, V.Undef, ((V)((1D - (Max(0D, lead_799) / 0.07)))));
SetC(ball_99, "x", Call(lerp_19, V.Undef, GetC(ball_99, "x", ref _ic761[287]), sn_800.Get(0), w_801), ref _ic761[288]);
SetC(ball_99, "y", Call(lerp_19, V.Undef, GetC(ball_99, "y", ref _ic761[289]), sn_800.Get(1), w_801), ref _ic761[290]);
}
if (Ge(((V)(tt_794)), GetC(dv_114, "tK", ref _ic761[291]))) {
V bz_802 = default;
Tup s_803 = default;
bz_802 = GetC(ball_99, "z", ref _ic761[292]);
SetC(ball_99, "live", ((V)(1D)), ref _ic761[293]);
SetC(ball_99, "z", ((V)((KZ_52 - 0.02))), ref _ic761[294]);
SetC(ball_99, "vz", ((V)(((-2.2) - ToNum(InvokeC(GV("Math", ref _ic761[295]), "random", ref _mc765[85]))))), ref _ic761[296]);
SetC(ball_99, "vx", ((V)((ToNum((GetC(dv_114, "s", ref _ic761[297]) is var _t804 && Truthy(_t804) ? _t804 : ((V)((LtN(InvokeC(GV("Math", ref _ic761[298]), "random", ref _mc765[86]), 0.5) ? (-1D) : 1D))))) * ToNum(Add(((V)(1.6)), InvokeC(GV("Math", ref _ic761[299]), "random", ref _mc765[87])))))), ref _ic761[300]);
SetC(ball_99, "vy", ((V)((SEqS(GetC(dv_114, "kind", ref _ic761[301]), "tip") ? 3.2 : 2.2))), ref _ic761[302]);
SetC(ball_99, "st", ((V)("out")), ref _ic761[303]);
Call(settle_138, V.Undef, (false ? V.True : V.False), ((V)("Saved!")), ((V)("#8fe0ff")));
InvokeC(SFX_22, "thud", ref _mc765[88]);
s_803 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic761[304]), GetC(ball_99, "y", ref _ic761[305]), GetC(ball_99, "z", ref _ic761[306]));
Invoke(ctx_39, "burst", s_803.Get(0), s_803.Get(1), ((V)("star")), ((V)(7D)), Lit(ref _sh[70], _ln[70], ((V)(120D)), ((V)(0.4)), fxG_64, ((V)("#ffffff"))));
}
}
while (((!(Truthy(GetC(ball_99, "live", ref _ic761[307]))) && Lt(GetC(ball_99, "fired", ref _ic761[308]), GetLen(GetC(GetC(ball_99, "S", ref _ic761[309]), "ev", ref _ic761[310])))) && LeN(GetI(GetK(GetC(GetC(ball_99, "S", ref _ic761[311]), "ev", ref _ic761[312]), GetC(ball_99, "fired", ref _ic761[313])), 0), tt_794))) {
V e_805 = default;
e_805 = GetI(GetIdx(GetC(GetC(ball_99, "S", ref _ic761[314]), "ev", ref _ic761[315]), IncM(ball_99, "fired", 1D, false)), 1);
if (SEqS(e_805, "goal")) {
SetC(ball_99, "st", ((V)("net")), ref _ic761[316]);
bulge_71 = Lit(ref _sh[71], _ln[71], GetC(ball_99, "x", ref _ic761[317]), GetC(ball_99, "y", ref _ic761[318]), ((V)(1D)), t_750);
InvokeC(SFX_22, "swish", ref _mc765[89]);
Call(settle_138, V.Undef, (true ? V.True : V.False));
} else {
if ((SEqS(e_805, "post") || SEqS(e_805, "bar"))) {
SetC(ball_99, "st", ((V)("out")), ref _ic761[319]);
InvokeC(SFX_22, "clang", ref _mc765[90]);
Call(settle_138, V.Undef, (false ? V.True : V.False), ((V)((SEqS(e_805, "bar") ? "Off the bar!" : "Off the post!"))));
} else {
if ((SEqS(e_805, "wide") || SEqS(e_805, "over"))) {
SetC(ball_99, "st", ((V)("out")), ref _ic761[320]);
Call(settle_138, V.Undef, (false ? V.True : V.False), ((V)((SEqS(e_805, "over") ? "Over the bar!" : "Wide!"))));
} else {
if ((SEqS(e_805, "bounce") && Gt(t_750, quietAt_106))) {
InvokeC(SFX_22, "thud", ref _mc765[91]);
quietAt_106 = Add(t_750, ((V)(150D)));
}
}
}
}
}
} else {
if (Truthy(GetC(ball_99, "live", ref _ic761[321]))) {
double n_806 = 0;
n_806 = 3D;
{
double i_807 = 0;
i_807 = 0D;
while (true) {
if (!((i_807 < n_806))) break;
Call(stepB_120, V.Undef, ball_99, ((V)((ToNum(dt_749) / n_806))), ((V)(0D)), V.Null);
i_807++;
}
}
OpSetC(ball_99, "spin", 0, ((V)((ToNum(dt_749) * 14D))), ref _ic761[322]);
}
}
Call(drawNet_72, V.Undef, t_750);
s_754 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic761[323]), GetC(ball_99, "y", ref _ic761[324]), GetC(ball_99, "z", ref _ic761[325]));
r_755 = ((BR_50 * ToNum(s_754.Get(2))) * BALLK_125);
inG_756 = (GtN(GetC(ball_99, "z", ref _ic761[326]), (GZ_47 - 0.02)) ? V.True : V.False);
front_757 = (LtN(GetC(ball_99, "z", ref _ic761[327]), (KZ_52 - 0.02)) ? V.True : V.False);
if (Truthy(inG_756)) {
if (!SEq(GetC(bG_88, "parentNode", ref _ic761[328]), ballSlotBack_60)) {
InvokeC(ballSlotBack_60, "appendChild", ref _mc765[92], bG_88);
}
} else {
if (!SEq(GetC(bG_88, "parentNode", ref _ic761[329]), ballSlot_63)) {
InvokeC(ballSlot_63, "appendChild", ref _mc765[93], bG_88);
}
}
SetC(GetC(ballL_61, "style", ref _ic761[330]), "zIndex", ((V)((Truthy(front_757) ? 2D : 0D))), ref _ic761[331]);
InvokeC(bG_88, "setAttribute", ref _mc765[95], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, s_754.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_754.Get(1))).S(") scale(").V(InvokeC(((V)((r_755 / 10D))), "toFixed", ref _mc765[94], ((V)(3D)))).S(")").End())));
InvokeC(bRot_89, "setAttribute", ref _mc765[96], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)(((ToNum(GetC(ball_99, "spin", ref _ic761[332])) * 57.3) % 360D))))).S(")").End())));
g0_758 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic761[333]), ((V)(0D)), GetC(ball_99, "z", ref _ic761[334]));
hk_759 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(ball_99, "y", ref _ic761[335])) / 2.5)))), ((V)(0.3)), ((V)(1D)));
InvokeC(bShadow_82, "setAttribute", ref _mc765[97], ((V)("cx")), Call(r2_20, V.Undef, g0_758.Get(0)));
InvokeC(bShadow_82, "setAttribute", ref _mc765[98], ((V)("cy")), Call(r2_20, V.Undef, g0_758.Get(1)));
InvokeC(bShadow_82, "setAttribute", ref _mc765[99], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((((BR_50 * BALLK_125) * ToNum(g0_758.Get(2))) * 1.2) * ToNum(hk_759))))));
InvokeC(bShadow_82, "setAttribute", ref _mc765[100], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((((BR_50 * BALLK_125) * ToNum(g0_758.Get(2))) * 0.35) * ToNum(hk_759))))));
if (Truthy(((GetC(ball_99, "S", ref _ic761[336]) is var _t809 && !Truthy(_t809) ? _t809 : (!(Truthy(inG_756)) ? V.True : V.False)) is var _t810 && !Truthy(_t810) ? _t810 : (((ToNum(t_750) - ToNum(GetC(ball_99, "tl", ref _ic761[337]))) < 1400D) ? V.True : V.False)))) {
PushC(trail_107, ref _mc765[101], Arr(s_754.Get(0), s_754.Get(1), ((V)(r_755)), t_750));
}
trail_107 = InvokeC(trail_107, "filter", ref _mc765[102], Fn((V _arrowThis818, int _argc811, V q_817, V _a814, V _a815, V _a816, V[] _rest812) => {
return (((ToNum(t_750) - ToNum(GetI(q_817, 3))) < 170D) ? V.True : V.False);
}, 1, "", true));
SetC(trailG_62, "innerHTML", ((V)("")), ref _ic761[338]);
if (GtN(GetLen(trail_107), 1D)) {
JsStrBuf d_819 = null;
V rr_820 = default;
d_819 = new JsStrBuf("");
InvokeC(trail_107, "forEach", ref _mc765[103], Fn((V _arrowThis829, int _argc821, V q_827, V i_828, V _a825, V _a826, V[] _rest822) => {
d_819.S((Truthy(i_828) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(q_827, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(q_827, 1)));
return default;
}, 2, "", true));
rr_820 = GetI(GetIdx(trail_107, (ToNum(GetLen(trail_107)) - 1D)), 2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[72], _ln[72], ((V)(d_819.Str)), ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((ToNum(rr_820) * 1.5)))), ((V)("round")), ((V)("round")), ((V)(0.35))), trailG_62);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[73], _ln[73], ((V)(d_819.Str)), ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((ToNum(rr_820) * 0.6)))), ((V)("round")), ((V)(0.6))), trailG_62);
}
if ((string.Equals(phase_96.Str, "after") && (ts_751 > 2700D))) {
shot_95++;
if ((!GetC(ctx_39, "heartsLeft", ref _ic761[339]).IsNullish && LeN(GetC(ctx_39, "heartsLeft", ref _ic761[340]), 0D))) {
V g_830 = default;
phase_96.Set("done");
g_830 = GetLen(InvokeC(res_94, "filter", ref _mc765[104], GV("Boolean", ref _ic761[341])));
InvokeC(ctx_39, "finish", ref _mc765[105], Lit(ref _sh[74], _ln[74], ((V)(JsStrBuf.Begin().V(g_830).S((SEqN(g_830, 1D) ? " goal" : " goals")).S(" vs ").V(kpName_74).End()))));
} else {
Call(resetShot_119, V.Undef);
}
}
return default;
}, 2, "update", false)).V;
Call(resetShot_119, V.Undef);
Call(place_118, V.Undef);
Call(drawNet_72, V.Undef, ((V)(0D)));
return api_140;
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
