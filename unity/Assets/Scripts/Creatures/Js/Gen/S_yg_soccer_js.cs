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
_ic = NewIC(338);
_mc = NewMC(104);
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
new string[] { "hz" },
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
MC[] _mc830 = _mc;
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
InvokeC(YG_16, "add", ref _mc830[103], NewObj(11).Put("id", ((V)("soccer"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Penalty Kick"))).Put("item", ((V)("Soccer Goal"))).Put("color", ((V)("#5cc2ff"))).Put("icon", ICON_23).Put("stars", Arr(((V)(250D)), ((V)(450D)), ((V)(700D)))).Put("coinK", ((V)(0.06))).Put("hint", ((V)("Pull back to aim \u00b7 the dots show the shot \u00b7 let go to kick"))).Put("how", Arr(((V)("Pull back from anywhere, like a slingshot. Farther = higher (too far flies over the bar); to the side = aim the other way.")), ((V)("The dotted path shows where the ball will go. Let go and your creature runs up and kicks, but the keeper can still save it!")), ((V)("You have 3 hearts: a save or a miss costs one. Corners and top shots score bonus points.")))).Put("make", Fn((V _self32, int _argc33, V ctx_39, V _a36, V _a37, V _a38, V[] _rest34) => {
MC[] _mc449 = _mc;
IC[] _ic437 = _ic;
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
double D2R_125 = 0;
double PIV_126 = 0;
double REACH_127 = 0;
V pivOf_128 = default;
V pawOf_129 = default;
V segD_130 = default;
V clear_131 = default;
V reachFor_132 = default;
V plan_133 = default;
V rigPaw_134 = default;
V release_135 = default;
V launch_136 = default;
V settle_137 = default;
V kickKey_138 = default;
V api_139 = default;
if (_self32.IsNullish) _self32 = GlobalV;
drawNet_72 = Fn((V _self140, int _argc141, V t_147, V _a144, V _a145, V _a146, V[] _rest142) => {
MC[] _mc195 = _mc;
IC[] _ic152 = _ic;
double k_148 = 0;
V pt_149 = default;
JsStrBuf d_150 = null;
V fb_151 = default;
if (_self140.IsNullish) _self140 = GlobalV;
SetC(netG_57, "innerHTML", ((V)("")), ref _ic152[5]);
k_148 = ((ToNum(GetC(bulge_71, "a", ref _ic152[6])) * FdLibm.Exp(((-(ToNum(t_147) - ToNum(GetC(bulge_71, "t", ref _ic152[7])))) / 420D))) * (1D + (0.2 * FdLibm.Sin(((ToNum(t_147) - ToNum(GetC(bulge_71, "t", ref _ic152[8]))) / 60D)))));
pt_149 = Fn((V _arrowThis161, int _argc153, V x_159, V y_160, V _a157, V _a158, V[] _rest154) => {
IC[] _ic165 = _ic;
double back_162 = 0;
double d_163 = 0;
double push_164 = 0;
back_162 = (ND_70 * (1D - ((ToNum(y_160) / GH_49) * 0.55)));
d_163 = Hypot((ToNum(x_159) - ToNum(GetC(bulge_71, "x", ref _ic165[9]))), (ToNum(y_160) - ToNum(GetC(bulge_71, "y", ref _ic165[10]))));
push_164 = ((k_148 * FdLibm.Exp((((-d_163) * d_163) / 0.3))) * 0.6);
return Call(P_45, V.Undef, x_159, y_160, ((V)(((GZ_47 + back_162) + push_164))));
return default;
}, 2, "", true);
d_150 = JsStrBuf.Local("");
{
double i_166 = 0;
i_166 = 0D;
while (true) {
if (!((i_166 <= NX_68))) break;
double x_168 = 0;
x_168 = ((-GW_48) + (((2D * GW_48) * i_166) / NX_68));
{
double j_169 = 0;
j_169 = 0D;
while (true) {
if (!((j_169 <= NY_69))) break;
double y_171 = 0;
Tup s_172 = default;
y_171 = ((GH_49 * j_169) / NY_69);
s_172 = CallT(pt_149, V.Undef, ((V)(x_168)), ((V)(y_171)));
d_150.S((NumTruthy(j_169) ? "L" : "M")).V(Call(r2_20, V.Undef, s_172.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_172.Get(1)));
j_169++;
}
}
i_166++;
}
}
{
double j_173 = 0;
j_173 = 0D;
while (true) {
if (!((j_173 <= NY_69))) break;
double y_175 = 0;
y_175 = ((GH_49 * j_173) / NY_69);
{
double i_176 = 0;
i_176 = 0D;
while (true) {
if (!((i_176 <= NX_68))) break;
double x_178 = 0;
Tup s_179 = default;
x_178 = ((-GW_48) + (((2D * GW_48) * i_176) / NX_68));
s_179 = CallT(pt_149, V.Undef, ((V)(x_178)), ((V)(y_175)));
d_150.S((NumTruthy(i_176) ? "L" : "M")).V(Call(r2_20, V.Undef, s_179.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_179.Get(1)));
i_176++;
}
}
j_173++;
}
}
{
double j_180 = 0;
j_180 = 0D;
while (true) {
if (!((j_180 <= NY_69))) break;
double y_182 = 0;
Tup a_183 = default;
Tup b_184 = default;
Tup c_185 = default;
Tup e_186 = default;
y_182 = ((GH_49 * j_180) / NY_69);
a_183 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(y_182)), ((V)(GZ_47)));
b_184 = CallT(pt_149, V.Undef, ((V)((-GW_48))), ((V)(y_182)));
c_185 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(y_182)), ((V)(GZ_47)));
e_186 = CallT(pt_149, V.Undef, ((V)(GW_48)), ((V)(y_182)));
d_150.S("M").V(Call(r2_20, V.Undef, a_183.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_183.Get(1))).S("L").V(Call(r2_20, V.Undef, b_184.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_184.Get(1))).S("M").V(Call(r2_20, V.Undef, c_185.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_185.Get(1))).S("L").V(Call(r2_20, V.Undef, e_186.Get(0))).S(" ").V(Call(r2_20, V.Undef, e_186.Get(1)));
j_180++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[0], _ln[0], ((V)(d_150.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.75))), netG_57);
fb_151 = Arr(Call(P_45, V.Undef, ((V)((-GW_48))), ((V)(0D)), ((V)((GZ_47 + ND_70)))), Call(P_45, V.Undef, ((V)((-GW_48))), ((V)((GH_49 * 0.95))), ((V)((GZ_47 + (ND_70 * 0.48))))), Call(P_45, V.Undef, ((V)(GW_48)), ((V)((GH_49 * 0.95))), ((V)((GZ_47 + (ND_70 * 0.48))))), Call(P_45, V.Undef, ((V)(GW_48)), ((V)(0D)), ((V)((GZ_47 + ND_70)))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(fb_151, "map", ref _mc195[0], Fn((V _arrowThis194, int _argc187, V s_193, V _a190, V _a191, V _a192, V[] _rest188) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(s_193, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(s_193, 1))).End()));
}, 1, "", true)), "join", ref _mc195[1], ((V)("L")))).End())), ((V)("none")), ((V)("#dfe6ee")), ((V)(2.6))), netG_57);
return default;
}, 1, "drawNet", false);
drawDots_117 = Fn((V _self196, int _argc197, V _a199, V _a200, V _a201, V _a202, V[] _rest198) => {
MC[] _mc207 = _mc;
IC[] _ic203 = _ic;
if (_self196.IsNullish) _self196 = GlobalV;
SetC(dotsEl_116, "innerHTML", ((V)("")), ref _ic203[11]);
{
double i_204 = 0;
i_204 = 0D;
while (true) {
if (!((i_204 < 5D))) break;
V s_206 = default;
s_206 = InvokeC(GV("document", ref _ic203[12]), "createElement", ref _mc207[2], ((V)("span")));
SetC(s_206, "textContent", ((V)((GetIdx(res_94, i_204).IsNullish ? "\u25cb" : (Truthy(GetIdx(res_94, i_204)) ? "\u25cf" : "\u2715")))), ref _ic203[13]);
SetC(GetC(s_206, "style", ref _ic203[14]), "color", ((V)((GetIdx(res_94, i_204).IsNullish ? "#b9a8d6" : (Truthy(GetIdx(res_94, i_204)) ? "#2fb24a" : "#e8483c")))), ref _ic203[15]);
InvokeC(dotsEl_116, "appendChild", ref _mc207[3], s_206);
i_204++;
}
}
return default;
}, 0, "drawDots", false);
place_118 = Fn((V _self208, int _argc209, V _a211, V _a212, V _a213, V _a214, V[] _rest210) => {
MC[] _mc217 = _mc;
IC[] _ic218 = _ic;
Tup k_215 = default;
Tup kk_216 = default;
if (_self208.IsNullish) _self208 = GlobalV;
k_215 = CallT(P_45, V.Undef, kx_110, ((V)(0D)), ((V)(KZ_52)));
InvokeC(keeper_75, "set", ref _mc217[4], k_215.Get(0), ((V)((ToNum(k_215.Get(1)) - (kH_111 * ToNum(k_215.Get(2)))))), ((V)((1.15 * ToNum(k_215.Get(2))))));
InvokeC(keeper_75, "rot", ref _mc217[5], th_112, ((V)(50D)), ((V)(55D)));
InvokeC(keeper_75, "depth", ref _mc217[6], ((V)(1D)));
InvokeC(kShadow_80, "setAttribute", ref _mc217[7], ((V)("cx")), Call(r2_20, V.Undef, k_215.Get(0)));
InvokeC(kShadow_80, "setAttribute", ref _mc217[8], ((V)("cy")), Call(r2_20, V.Undef, k_215.Get(1)));
InvokeC(kShadow_80, "setAttribute", ref _mc217[9], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((0.36 * ToNum(k_215.Get(2))) * (1D - (0.35 * Min(1D, kH_111))))))));
kk_216 = CallT(P_45, V.Undef, GetC(kick_76, "wx", ref _ic218[16]), ((V)(0D)), GetC(kick_76, "wz", ref _ic218[17]));
InvokeC(kick_76, "set", ref _mc217[10], kk_216.Get(0), kk_216.Get(1), ((V)((KS_79 * ToNum(kk_216.Get(2))))));
InvokeC(kick_76, "depth", ref _mc217[11], ((V)(3D)));
InvokeC(pShadow_81, "setAttribute", ref _mc217[12], ((V)("cx")), Call(r2_20, V.Undef, kk_216.Get(0)));
InvokeC(pShadow_81, "setAttribute", ref _mc217[13], ((V)("cy")), Call(r2_20, V.Undef, kk_216.Get(1)));
InvokeC(pShadow_81, "setAttribute", ref _mc217[14], ((V)("rx")), Call(r2_20, V.Undef, ((V)((0.24 * ToNum(kk_216.Get(2)))))));
return default;
}, 0, "place", false);
resetShot_119 = Fn((V _self219, int _argc220, V _a222, V _a223, V _a224, V _a225, V[] _rest221) => {
MC[] _mc227 = _mc;
IC[] _ic226 = _ic;
if (_self219.IsNullish) _self219 = GlobalV;
ball_99 = Lit(ref _sh[2], _ln[2], B0_51.Get(0), B0_51.Get(1), B0_51.Get(2), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)("rest")), ((V)(0D)));
SetC(kick_76, "wx", RUN0_77.Get(0), ref _ic226[18]);
SetC(kick_76, "wz", RUN0_77.Get(1), ref _ic226[19]);
kx_110 = ((V)(0D));
kH_111 = 0D;
th_112 = ((V)(0D));
dv_114 = V.Null;
InvokeC(keeper_75, "play", ref _mc227[15], ((V)("idle")));
InvokeC(kick_76, "play", ref _mc227[16], ((V)("idle")));
kickReact_115 = 0D;
phase_96.Set("aim");
outcome_103 = V.Null;
shotS_105 = V.Null;
wind_104 = ((V)(0D));
trail_107 = Arr();
SetC(trailG_62, "innerHTML", ((V)("")), ref _ic226[20]);
skill_102 = ((V)(Min(0.85, (0.3 + (shot_95 * 0.12)))));
InvokeC(ctx_39, "timer", ref _mc227[18], ((V)(ToStrS(GetLen(InvokeC(res_94, "filter", ref _mc227[17], GV("Boolean", ref _ic226[21])))))), ((V)("goal")));
Call(drawDots_117, V.Undef);
return default;
}, 0, "resetShot", false);
stepB_120 = Fn((V _self228, int _argc229, V b_235, V h_236, V t_237, V @out_238, V[] _rest230) => {
MC[] _mc242 = _mc;
IC[] _ic240 = _ic;
V pz_239 = default;
if (_self228.IsNullish) _self228 = GlobalV;
pz_239 = GetC(b_235, "z", ref _ic240[22]);
OpSetC(b_235, "vy", 1, ((V)((G_46 * ToNum(h_236)))), ref _ic240[23]);
OpSetC(b_235, "x", 0, ((V)((ToNum(GetC(b_235, "vx", ref _ic240[24])) * ToNum(h_236)))), ref _ic240[25]);
OpSetC(b_235, "y", 0, ((V)((ToNum(GetC(b_235, "vy", ref _ic240[26])) * ToNum(h_236)))), ref _ic240[27]);
OpSetC(b_235, "z", 0, ((V)((ToNum(GetC(b_235, "vz", ref _ic240[28])) * ToNum(h_236)))), ref _ic240[29]);
if (LtN(GetC(b_235, "y", ref _ic240[30]), BR_50)) {
if (Truthy((@out_238 is var _t241 && !Truthy(_t241) ? _t241 : ((System.Math.Abs(ToNum(GetC(b_235, "vy", ref _ic240[31]))) > 1.2) ? V.True : V.False)))) {
PushC(GetC(@out_238, "ev", ref _ic240[32]), ref _mc242[19], Arr(t_237, ((V)("bounce"))));
}
SetC(b_235, "y", ((V)(BR_50)), ref _ic240[33]);
SetC(b_235, "vy", ((V)((System.Math.Abs(ToNum(GetC(b_235, "vy", ref _ic240[34]))) * 0.45))), ref _ic240[35]);
OpSetC(b_235, "vx", 2, ((V)(0.8)), ref _ic240[36]);
OpSetC(b_235, "vz", 2, ((V)(0.8)), ref _ic240[37]);
}
if (Truthy((((@out_238 is var _t243 && !Truthy(_t243) ? _t243 : (!(Truthy(GetC(@out_238, "tK", ref _ic240[38]))) ? V.True : V.False)) is var _t244 && !Truthy(_t244) ? _t244 : (LtN(pz_239, KZ_52) ? V.True : V.False)) is var _t245 && !Truthy(_t245) ? _t245 : (GeN(GetC(b_235, "z", ref _ic240[39]), KZ_52) ? V.True : V.False)))) {
SetC(@out_238, "tK", t_237, ref _ic240[40]);
SetC(@out_238, "kAt", Arr(GetC(b_235, "x", ref _ic240[41]), GetC(b_235, "y", ref _ic240[42])), ref _ic240[43]);
}
if (((SEqS(GetC(b_235, "st", ref _ic240[44]), "fly") && LtN(pz_239, GZ_47)) && GeN(GetC(b_235, "z", ref _ic240[45]), GZ_47))) {
double ax_246 = 0;
ax_246 = System.Math.Abs(ToNum(GetC(b_235, "x", ref _ic240[46])));
if (Truthy(@out_238)) {
SetC(@out_238, "cross", Arr(GetC(b_235, "x", ref _ic240[47]), GetC(b_235, "y", ref _ic240[48])), ref _ic240[49]);
}
if ((((System.Math.Abs((ax_246 - GW_48)) < (BR_50 + 0.05)) && LtN(GetC(b_235, "y", ref _ic240[50]), (GH_49 + 0.06))) || ((System.Math.Abs((ToNum(GetC(b_235, "y", ref _ic240[51])) - GH_49)) < (BR_50 + 0.05)) && (ax_246 < (GW_48 + 0.06))))) {
SetC(b_235, "vz", ((V)(((-System.Math.Abs(ToNum(GetC(b_235, "vz", ref _ic240[52])))) * 0.5))), ref _ic240[53]);
OpSetC(b_235, "vx", 0, ((V)(((((ax_246 < GW_48) ? (-1D) : 1D) * Sign(ToNum(GetC(b_235, "x", ref _ic240[54])))) * 1.4))), ref _ic240[55]);
SetC(b_235, "st", ((V)("out")), ref _ic240[56]);
if (Truthy(@out_238)) {
PushC(GetC(@out_238, "ev", ref _ic240[58]), ref _mc242[20], Arr(t_237, ((V)(((System.Math.Abs((ToNum(GetC(b_235, "y", ref _ic240[57])) - GH_49)) < 0.2) ? "bar" : "post")))));
SetC(@out_238, "res", ((V)("wood")), ref _ic240[59]);
SetC(@out_238, "tEnd", Add(t_237, ((V)(0.3))), ref _ic240[60]);
}
} else {
if (((ax_246 < GW_48) && LtN(GetC(b_235, "y", ref _ic240[61]), GH_49))) {
SetC(b_235, "st", ((V)("net")), ref _ic240[62]);
if (Truthy(@out_238)) {
PushC(GetC(@out_238, "ev", ref _ic240[63]), ref _mc242[21], Arr(t_237, ((V)("goal"))));
SetC(@out_238, "res", ((V)("goal")), ref _ic240[64]);
SetC(@out_238, "tEnd", Add(t_237, ((V)(0.12))), ref _ic240[65]);
}
} else {
SetC(b_235, "st", ((V)("out")), ref _ic240[66]);
if (Truthy(@out_238)) {
PushC(GetC(@out_238, "ev", ref _ic240[68]), ref _mc242[22], Arr(t_237, ((V)((GeN(GetC(b_235, "y", ref _ic240[67]), GH_49) ? "over" : "wide")))));
SetC(@out_238, "res", ((V)((GeN(GetC(b_235, "y", ref _ic240[69]), GH_49) ? "over" : "wide"))), ref _ic240[70]);
SetC(@out_238, "tEnd", Add(t_237, ((V)(0.22))), ref _ic240[71]);
}
}
}
}
if (SEqS(GetC(b_235, "st", ref _ic240[72]), "net")) {
if (GtN(GetC(b_235, "z", ref _ic240[73]), (GZ_47 + 0.7))) {
SetC(b_235, "z", ((V)((GZ_47 + 0.7))), ref _ic240[74]);
SetC(b_235, "vz", ((V)((-0.3))), ref _ic240[75]);
OpSetC(b_235, "vx", 2, ((V)(0.3)), ref _ic240[76]);
}
if ((System.Math.Abs(ToNum(GetC(b_235, "x", ref _ic240[77]))) > (GW_48 - 0.12))) {
SetC(b_235, "x", ((V)((Sign(ToNum(GetC(b_235, "x", ref _ic240[78]))) * (GW_48 - 0.12)))), ref _ic240[79]);
OpSetC(b_235, "vx", 2, ((V)((-0.3))), ref _ic240[80]);
}
if (GtN(GetC(b_235, "y", ref _ic240[81]), (GH_49 - 0.12))) {
SetC(b_235, "y", ((V)((GH_49 - 0.12))), ref _ic240[82]);
SetC(b_235, "vy", ((V)(((-System.Math.Abs(ToNum(GetC(b_235, "vy", ref _ic240[83])))) * 0.3))), ref _ic240[84]);
}
}
return default;
}, 4, "stepB", false);
sim_121 = Fn((V _self247, int _argc248, V k_254, V a_255, V _a252, V _a253, V[] _rest249) => {
MC[] _mc266 = _mc;
IC[] _ic265 = _ic;
double X_256 = 0;
double Y_257 = 0;
double T_258 = 0;
double dz_259 = 0;
V b_260 = default;
V @out_261 = default;
double n_262 = 0;
if (_self247.IsNullish) _self247 = GlobalV;
X_256 = (ToNum(a_255) * 2.4);
Y_257 = (0.15 + (ToNum(k_254) * 2.35));
T_258 = (0.5 - (0.08 * ToNum(k_254)));
dz_259 = ((GZ_47 + 0.05) - ToNum(B0_51.Get(2)));
b_260 = Lit(ref _sh[3], _ln[3], B0_51.Get(0), B0_51.Get(1), B0_51.Get(2), ((V)(((X_256 - ToNum(B0_51.Get(0))) / T_258))), ((V)((dz_259 / T_258))), ((V)((((Y_257 - ToNum(B0_51.Get(1))) + (((0.5 * G_46) * T_258) * T_258)) / T_258))), ((V)("fly")));
@out_261 = Lit(ref _sh[4], _ln[4], Arr(), Arr(), k_254, a_255, V.Null, V.Null, ((V)(1.3)), ((V)(0D)), V.Null);
n_262 = Round((LIFE_92 / DT_91));
{
double i_263 = 0;
i_263 = 0D;
while (true) {
if (!((i_263 <= n_262))) break;
PushC(GetC(@out_261, "pos", ref _ic265[88]), ref _mc266[23], Arr(GetC(b_260, "x", ref _ic265[85]), GetC(b_260, "y", ref _ic265[86]), GetC(b_260, "z", ref _ic265[87])));
Call(stepB_120, V.Undef, b_260, ((V)(DT_91)), ((V)((i_263 * DT_91))), @out_261);
i_263++;
}
}
return @out_261;
return default;
}, 2, "sim", false);
pullOf_123 = Fn((V _self267, int _argc268, V d_274, V _a271, V _a272, V _a273, V[] _rest269) => {
IC[] _ic276 = _ic;
double len_275 = 0;
if (_self267.IsNullish) _self267 = GlobalV;
len_275 = Hypot(ToNum(GetC(d_274, "x", ref _ic276[89])), ToNum(GetC(d_274, "y", ref _ic276[90])));
if ((LtN(GetC(d_274, "y", ref _ic276[91]), 6D) || (len_275 < 16D))) {
return V.Null;
}
return Lit(ref _sh[5], _ln[5], Call(cl_18, V.Undef, ((V)(((len_275 - 16D) / PULL_90))), ((V)(0D)), ((V)(1D))), Call(cl_18, V.Undef, ((V)((((-ToNum(GetC(d_274, "x", ref _ic276[92]))) / Max(60D, ToNum(GetC(d_274, "y", ref _ic276[93])))) * 0.9))), ((V)((-1.2))), ((V)(1.2))));
return default;
}, 1, "pullOf", false);
drawPath_124 = Fn((V _self277, int _argc278, V S1_284, V _a281, V _a282, V _a283, V[] _rest279) => {
IC[] _ic285 = _ic;
if (_self277.IsNullish) _self277 = GlobalV;
SetC(pathG_66, "innerHTML", ((V)("")), ref _ic285[94]);
SetC(bandG_67, "innerHTML", ((V)("")), ref _ic285[95]);
if (!(Truthy(aim_100))) {
return default;
}
if (Truthy(S1_284)) {
V lx_286 = default;
V ly_287 = default;
lx_286 = ((V)((-1000000000D)));
ly_287 = ((V)(0D));
{
double t_288 = 0;
t_288 = 0.02;
while (true) {
if (!(Le(((V)(t_288)), GetC(S1_284, "tEnd", ref _ic285[96])))) break;
Tup p_290 = default;
Tup s_291 = default;
V r_292 = default;
p_290 = CallT(posAt_122, V.Undef, S1_284, ((V)(t_288)));
s_291 = CallT(P_45, V.Undef, p_290.Get(0), p_290.Get(1), p_290.Get(2));
if ((Hypot((ToNum(s_291.Get(0)) - ToNum(lx_286)), (ToNum(s_291.Get(1)) - ToNum(ly_287))) < 11D)) {
goto _cont289;
}
lx_286 = s_291.Get(0);
ly_287 = s_291.Get(1);
r_292 = Call(cl_18, V.Undef, ((V)(((3.4 * ToNum(s_291.Get(2))) / 150D))), ((V)(1.8)), ((V)(3.6)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[6], _ln[6], Call(r2_20, V.Undef, s_291.Get(0)), Call(r2_20, V.Undef, s_291.Get(1)), Call(r2_20, V.Undef, Add(r_292, ((V)(1.1)))), ((V)("#1e1430")), ((V)(0.3))), pathG_66);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[7], _ln[7], Call(r2_20, V.Undef, s_291.Get(0)), Call(r2_20, V.Undef, s_291.Get(1)), Call(r2_20, V.Undef, r_292), ((V)("#ffffff"))), pathG_66);
_cont289: ;
t_288 = (t_288 + (1D / 240D));
}
}
if (Truthy(GetC(S1_284, "cross", ref _ic285[97]))) {
Tup c_293 = default;
double r_294 = 0;
c_293 = CallT(P_45, V.Undef, GetI(GetC(S1_284, "cross", ref _ic285[98]), 0), GetI(GetC(S1_284, "cross", ref _ic285[99]), 1), ((V)(GZ_47)));
r_294 = ((BR_50 * ToNum(c_293.Get(2))) + 3D);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[8], _ln[8], Call(r2_20, V.Undef, c_293.Get(0)), Call(r2_20, V.Undef, c_293.Get(1)), Call(r2_20, V.Undef, ((V)((r_294 + 1.2)))), ((V)("none")), ((V)("#1e1430")), ((V)(3.6)), ((V)(0.25))), pathG_66);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[9], _ln[9], Call(r2_20, V.Undef, c_293.Get(0)), Call(r2_20, V.Undef, c_293.Get(1)), Call(r2_20, V.Undef, ((V)(r_294))), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), pathG_66);
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(aim_100, "x0", ref _ic285[100]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_100, "y0", ref _ic285[101]))).S("L").V(Call(r2_20, V.Undef, GetC(aim_100, "x", ref _ic285[102]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_100, "y", ref _ic285[103]))).End())), ((V)("#ffffff")), ((V)(3D)), ((V)("2 6")), ((V)("round")), ((V)(0.8))), bandG_67);
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[11], _ln[11], Call(r2_20, V.Undef, GetC(aim_100, "x0", ref _ic285[104])), Call(r2_20, V.Undef, GetC(aim_100, "y0", ref _ic285[105])), ((V)(6D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)((Truthy(S1_284) ? 0.85 : 0.6)))), bandG_67);
if (Truthy(S1_284)) {
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[12], _ln[12], Call(r2_20, V.Undef, GetC(aim_100, "x", ref _ic285[106])), Call(r2_20, V.Undef, GetC(aim_100, "y", ref _ic285[107])), ((V)(9D)), ((V)("#5cc2ff")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), bandG_67);
}
return default;
}, 1, "drawPath", false);
segD_130 = Fn((V _self295, int _argc296, V p_302, V a_303, V b_304, V _a301, V[] _rest297) => {
double vx_305 = 0;
double vy_306 = 0;
V u_307 = default;
if (_self295.IsNullish) _self295 = GlobalV;
vx_305 = (ToNum(GetI(b_304, 0)) - ToNum(GetI(a_303, 0)));
vy_306 = (ToNum(GetI(b_304, 1)) - ToNum(GetI(a_303, 1)));
u_307 = Call(cl_18, V.Undef, ((V)(((((ToNum(GetI(p_302, 0)) - ToNum(GetI(a_303, 0))) * vx_305) + ((ToNum(GetI(p_302, 1)) - ToNum(GetI(a_303, 1))) * vy_306)) / ((vx_305 * vx_305) + (vy_306 * vy_306))))), ((V)(0D)), ((V)(1D)));
return ((V)(Hypot(((ToNum(GetI(p_302, 0)) - ToNum(GetI(a_303, 0))) - (vx_305 * ToNum(u_307))), ((ToNum(GetI(p_302, 1)) - ToNum(GetI(a_303, 1))) - (vy_306 * ToNum(u_307))))));
return default;
}, 3, "segD", false);
clear_131 = Fn((V _self308, int _argc309, V bp_315, V x_316, V h_317, V t_318, V[] _rest310) => {
V pv_320 = default;
Tup u_321 = default;
V a_322 = default;
V b_323 = default;
V s_319 = default;
if (_self308.IsNullish) _self308 = GlobalV;
s_319 = (_argc309 > 4 ? _rest310[0] : V.Undef);
pv_320 = Call(pivOf_128, V.Undef, x_316, h_317);
u_321 = new Tup(((V)(FdLibm.Sin((ToNum(t_318) * D2R_125)))), ((V)(FdLibm.Cos((ToNum(t_318) * D2R_125)))));
a_322 = Arr(((V)((ToNum(GetI(pv_320, 0)) - (ToNum(u_321.Get(0)) * PIV_126)))), ((V)((ToNum(GetI(pv_320, 1)) - (ToNum(u_321.Get(1)) * PIV_126)))));
b_323 = Arr(Add(GetI(pv_320, 0), ((V)((ToNum(u_321.Get(0)) * 0.62)))), Add(GetI(pv_320, 1), ((V)((ToNum(u_321.Get(1)) * 0.62)))));
return ((V)((Min((ToNum(Call(segD_130, V.Undef, bp_315, a_322, b_323)) - 0.4), (Truthy(s_319) ? (Hypot((ToNum(GetI(bp_315, 0)) - ToNum(CallT(pawOf_129, V.Undef, pv_320, s_319, t_318).Get(0))), (ToNum(GetI(bp_315, 1)) - ToNum(CallT(pawOf_129, V.Undef, pv_320, s_319, t_318).Get(1)))) - 0.12) : 9D)) - BR_50)));
return default;
}, 5, "clear", false);
reachFor_132 = FnTup((V _self324, int _argc325, V bp_331, V s_332, V _a329, V _a330, V[] _rest326) => {
double pvy_333 = 0;
V dy_334 = default;
double dx_335 = 0;
Tup pv_336 = default;
double t_337 = 0;
double h_338 = 0;
if (_self324.IsNullish) _self324 = GlobalV;
pvy_333 = Max(PIV_126, ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_331, 1)) - 0.3))), ((V)(PIV_126)), ((V)(1.3)))));
dy_334 = Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_331, 1)) - pvy_333))), ((V)((-0.6))), ((V)(REACH_127)));
dx_335 = (ToNum(s_332) * System.Math.Sqrt(((REACH_127 * REACH_127) - (ToNum(dy_334) * ToNum(dy_334)))));
pv_336 = new Tup(((V)((ToNum(GetI(bp_331, 0)) - dx_335))), ((V)(pvy_333)));
t_337 = (FdLibm.Atan2(dx_335, ToNum(dy_334)) / D2R_125);
h_338 = (ToNum(pv_336.Get(1)) - PIV_126);
if ((((System.Math.Abs(t_337) > 105D) || (h_338 > 0.9)) || (System.Math.Abs((ToNum(pv_336.Get(0)) - kx0_113)) > 1.5))) {
return Tup.Of(V.Null);
}
return new Tup(pv_336.Get(0), ((V)(Max(0D, h_338))), ((V)(t_337)));
return default;
}, 2, "reachFor", false);
plan_133 = Fn((V _self339, int _argc340, V S1_346, V _a343, V _a344, V _a345, V[] _rest341) => {
MC[] _mc357 = _mc;
IC[] _ic354 = _ic;
V tK_347 = default;
V bp_348 = default;
V onT_349 = default;
double side_350 = 0;
double corner_351 = 0;
V read_352 = default;
V p_353 = default;
if (_self339.IsNullish) _self339 = GlobalV;
tK_347 = (GetC(S1_346, "tK", ref _ic354[108]) is var _t355 && Truthy(_t355) ? _t355 : ((V)(0.7)));
bp_348 = (GetC(S1_346, "kAt", ref _ic354[109]) is var _t356 && Truthy(_t356) ? _t356 : Arr(((V)((ToNum(GetC(S1_346, "a", ref _ic354[110])) * 2.2))), ((V)(0.8))));
onT_349 = (SEqS(GetC(S1_346, "res", ref _ic354[111]), "goal") ? V.True : V.False);
side_350 = ((System.Math.Abs((ToNum(GetI(bp_348, 0)) - kx0_113)) < 0.32) ? 0D : Sign((ToNum(GetI(bp_348, 0)) - kx0_113)));
corner_351 = ((ToNum(Call(cl_18, V.Undef, ((V)(((System.Math.Abs(ToNum(GetI(bp_348, 0))) - 0.9) / 0.9))), ((V)(0D)), ((V)(1D)))) * 0.5) + (ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(GetI(bp_348, 1)) - 1.1) / 0.6))), ((V)(0D)), ((V)(1D)))) * 0.35));
read_352 = (Lt(InvokeC(GV("Math", ref _ic354[112]), "random", ref _mc357[24]), skill_102) ? V.True : V.False);
p_353 = V.Null;
if (Truthy((read_352 is var _t358 && !Truthy(_t358) ? _t358 : ((V)(side_350))))) {
V r_359 = default;
r_359 = Call(reachFor_132, V.Undef, bp_348, ((V)(side_350)));
if (Truthy((r_359 is var _t360 && !Truthy(_t360) ? _t360 : (GtN(InvokeC(GV("Math", ref _ic354[113]), "random", ref _mc357[25]), corner_351) ? V.True : V.False)))) {
p_353 = Lit(ref _sh[13], _ln[13], ((V)("save")), ((V)(side_350)), GetI(r_359, 0), GetI(r_359, 1), GetI(r_359, 2));
} else {
V r2__361 = default;
r2__361 = ((r_359 is var _t362 && Truthy(_t362) ? _t362 : Call(reachFor_132, V.Undef, Arr(((V)(((kx0_113 + (side_350 * 1.45)) + ((side_350 * REACH_127) * 0.8)))), Call(cl_18, V.Undef, GetI(bp_348, 1), ((V)(0.3)), ((V)(1.6)))), ((V)(side_350)))) is var _t363 && Truthy(_t363) ? _t363 : Arr(((V)((kx0_113 + (side_350 * 1.1)))), ((V)(0.25)), ((V)((side_350 * 70D)))));
p_353 = Lit(ref _sh[14], _ln[14], ((V)("beaten")), ((V)(side_350)), ((V)((ToNum(GetI(r2__361, 0)) - (side_350 * 0.4)))), GetI(r2__361, 1), GetI(r2__361, 2));
}
} else {
if (Truthy((read_352 is var _t364 && Truthy(_t364) ? _t364 : (LtN(InvokeC(GV("Math", ref _ic354[114]), "random", ref _mc357[26]), 0.3) ? V.True : V.False)))) {
p_353 = Lit(ref _sh[15], _ln[15], ((V)("stay")), ((V)(0D)), ((V)((kx0_113 + ((ToNum(GetI(bp_348, 0)) - kx0_113) * 0.3)))), Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_348, 1)) - 0.9))), ((V)(0.05)), ((V)(0.55))), ((V)(0D)));
} else {
double s_365 = 0;
s_365 = (LtN(InvokeC(GV("Math", ref _ic354[115]), "random", ref _mc357[27]), 0.5) ? (-1D) : 1D);
p_353 = Lit(ref _sh[16], _ln[16], ((V)("guess")), ((V)(s_365)), ((V)((kx0_113 + (s_365 * 0.9)))), ((V)(0.25)), ((V)((s_365 * 68D))));
}
}
if (!SEqS(GetC(p_353, "kind", ref _ic354[116]), "save")) {
V c_366 = default;
double n_367 = 0;
c_366 = Call(clear_131, V.Undef, bp_348, GetC(p_353, "x", ref _ic354[117]), GetC(p_353, "h", ref _ic354[118]), GetC(p_353, "t", ref _ic354[119]), GetC(p_353, "s", ref _ic354[120]));
n_367 = 0D;
if (SEqS(GetC(p_353, "kind", ref _ic354[121]), "beaten")) {
while ((LtN(c_366, 0.12) && (n_367++ < 12D))) {
OpSetC(p_353, "x", 1, ((V)((ToNum(GetC(p_353, "s", ref _ic354[122])) * 0.08))), ref _ic354[123]);
c_366 = Call(clear_131, V.Undef, bp_348, GetC(p_353, "x", ref _ic354[124]), GetC(p_353, "h", ref _ic354[125]), GetC(p_353, "t", ref _ic354[126]), GetC(p_353, "s", ref _ic354[127]));
}
} else {
if (LtN(c_366, 0.05)) {
SetC(p_353, "kind", ((V)("block")), ref _ic354[128]);
}
}
}
if ((!(Truthy(onT_349)) && SEqS(GetC(p_353, "kind", ref _ic354[129]), "save"))) {
SetC(p_353, "kind", ((V)("tip")), ref _ic354[130]);
}
SetC(p_353, "tK", tK_347, ref _ic354[131]);
SetC(p_353, "bp", bp_348, ref _ic354[132]);
SetC(p_353, "dur", Call(cl_18, V.Undef, ((V)((ToNum(tK_347) * 0.62))), ((V)(0.2)), ((V)(0.32))), ref _ic354[133]);
SetC(p_353, "t0", ((V)(Max(0.03, ((ToNum(tK_347) - ToNum(GetC(p_353, "dur", ref _ic354[134]))) - (SEqS(GetC(p_353, "kind", ref _ic354[135]), "guess") ? 0.04 : 0D))))), ref _ic354[136]);
return p_353;
return default;
}, 1, "plan", false);
rigPaw_134 = FnTup((V _self368, int _argc369, V s_375, V _a372, V _a373, V _a374, V[] _rest370) => {
IC[] _ic386 = _ic;
V I_376 = default;
V w_377 = default;
V sz_378 = default;
double left_379 = 0;
double top_380 = 0;
Tup q_381 = default;
Tup o_382 = default;
double r_383 = 0;
double dx_384 = 0;
double dy_385 = 0;
if (_self368.IsNullish) _self368 = GlobalV;
I_376 = GetC(keeper_75, "I", ref _ic386[137]);
w_377 = ((I_376 is var _t387 && !Truthy(_t387) ? _t387 : GetC(I_376, "W", ref _ic386[138])) is var _t388 && !Truthy(_t388) ? _t388 : (LtN(s_375, 0D) ? GetC(GetC(I_376, "W", ref _ic386[139]), "pawL", ref _ic386[140]) : (GtN(s_375, 0D) ? GetC(GetC(I_376, "W", ref _ic386[141]), "pawR", ref _ic386[142]) : V.Null)));
sz_378 = GetC(keeper_75, "size", ref _ic386[143]);
left_379 = (ToNum(GetC(keeper_75, "x", ref _ic386[144])) - (ToNum(sz_378) / 2D));
top_380 = (ToNum(GetC(keeper_75, "y", ref _ic386[145])) - (ToNum(sz_378) * 0.93));
q_381 = (Truthy((w_377 is var _t389 && !Truthy(_t389) ? _t389 : (IsFiniteV(GetI(w_377, 0)) ? V.True : V.False))) ? new Tup(((V)((left_379 + ((ToNum(GetI(w_377, 0)) / 100D) * ToNum(sz_378))))), ((V)((top_380 + ((ToNum(GetI(w_377, 1)) / 100D) * ToNum(sz_378)))))) : new Tup(((V)((left_379 + (ToNum(sz_378) * 0.5)))), ((V)((top_380 + (ToNum(sz_378) * 0.55))))));
o_382 = new Tup(((V)((left_379 + (ToNum(sz_378) * 0.5)))), ((V)((top_380 + (ToNum(sz_378) * 0.55)))));
r_383 = (ToNum(th_112) * D2R_125);
dx_384 = (ToNum(q_381.Get(0)) - ToNum(o_382.Get(0)));
dy_385 = (ToNum(q_381.Get(1)) - ToNum(o_382.Get(1)));
return CallT(toW_54, V.Undef, ((V)((ToNum(Add(o_382.Get(0), ((V)((dx_384 * FdLibm.Cos(r_383)))))) - (dy_385 * FdLibm.Sin(r_383))))), Add(Add(o_382.Get(1), ((V)((dx_384 * FdLibm.Sin(r_383))))), ((V)((dy_385 * FdLibm.Cos(r_383))))), ((V)(KZ_52)));
return default;
}, 1, "rigPaw", false);
release_135 = Fn((V _self390, int _argc391, V k_397, V a_398, V S0_399, V _a396, V[] _rest392) => {
MC[] _mc403 = _mc;
IC[] _ic400 = _ic;
if (_self390.IsNullish) _self390 = GlobalV;
if (!string.Equals(phase_96.Str, "aim")) {
return default;
}
shotS_105 = (Truthy(((S0_399 is var _t401 && !Truthy(_t401) ? _t401 : (SEq(GetC(S0_399, "k", ref _ic400[146]), k_397) ? V.True : V.False)) is var _t402 && !Truthy(_t402) ? _t402 : (SEq(GetC(S0_399, "a", ref _ic400[147]), a_398) ? V.True : V.False))) ? S0_399 : Call(sim_121, V.Undef, k_397, a_398));
aim_100 = V.Null;
Call(drawPath_124, V.Undef, V.Null);
phase_96.Set("run");
ph0_97 = tNow_98;
runFrom_101 = Arr(GetC(kick_76, "wx", ref _ic400[148]), GetC(kick_76, "wz", ref _ic400[149]));
InvokeC(SFX_22, "tap", ref _mc403[28]);
return default;
}, 3, "release", false);
launch_136 = Fn((V _self404, int _argc405, V _a407, V _a408, V _a409, V _a410, V[] _rest406) => {
MC[] _mc413 = _mc;
IC[] _ic412 = _ic;
Tup s_411 = default;
if (_self404.IsNullish) _self404 = GlobalV;
SetC(ball_99, "st", ((V)("fly")), ref _ic412[150]);
SetC(ball_99, "S", shotS_105, ref _ic412[151]);
SetC(ball_99, "tl", tNow_98, ref _ic412[152]);
SetC(ball_99, "fired", ((V)(0D)), ref _ic412[153]);
SetC(ball_99, "live", ((V)(0D)), ref _ic412[154]);
SetC(ball_99, "snap", V.Null, ref _ic412[155]);
kickT_108 = tNow_98;
InvokeC(SFX_22, "thud", ref _mc413[29]);
Call(GV("setTimeout", ref _ic412[158]), V.Undef, GetC(SFX_22, "whoosh", ref _ic412[157]), ((V)(40D)));
s_411 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic412[159]), GetC(ball_99, "y", ref _ic412[160]), GetC(ball_99, "z", ref _ic412[161]));
Invoke(ctx_39, "burst", s_411.Get(0), Add(s_411.Get(1), ((V)(4D))), ((V)("dust")), ((V)(7D)), Lit(ref _sh[17], _ln[17], ((V)(70D)), ((V)(0.6)), fxG_64));
Invoke(ctx_39, "burst", s_411.Get(0), s_411.Get(1), ((V)("star")), ((V)(6D)), Lit(ref _sh[18], _ln[18], ((V)(150D)), ((V)(0.45)), fxG_64, ((V)("#fff6c8"))));
dv_114 = Call(plan_133, V.Undef, shotS_105);
SetC(dv_114, "at", tNow_98, ref _ic412[162]);
SetC(dv_114, "from", Arr(kx_110, ((V)(kH_111)), th_112), ref _ic412[163]);
phase_96.Set("fly");
return default;
}, 0, "launch", false);
settle_137 = Fn((V _self414, int _argc415, V goal_421, V txt_422, V col_423, V _a420, V[] _rest416) => {
MC[] _mc425 = _mc;
IC[] _ic424 = _ic;
if (_self414.IsNullish) _self414 = GlobalV;
if (Truthy(outcome_103)) {
return default;
}
outcome_103 = ((V)((Truthy(goal_421) ? "goal" : "miss")));
SetIdx(res_94, shot_95, ((V)((Truthy(goal_421) ? 1D : 0D))));
Call(drawDots_117, V.Undef);
phase_96.Set("after");
ph0_97 = tNow_98;
InvokeC(ctx_39, "timer", ref _mc425[31], ((V)(ToStrS(GetLen(InvokeC(res_94, "filter", ref _mc425[30], GV("Boolean", ref _ic424[164])))))), ((V)("goal")));
if (!(Truthy(goal_421))) {
InvokeC(ctx_39, "hearts", ref _mc425[32], ((V)(Max(0D, (ToNum((GetC(ctx_39, "heartsLeft", ref _ic424[166]).IsNullish ? ((V)(3D)) : GetC(ctx_39, "heartsLeft", ref _ic424[165]))) - 1D)))));
}
if (Truthy(goal_421)) {
double pts_426 = 0;
V corner_427 = default;
V top_428 = default;
Tup g_429 = default;
pts_426 = 100D;
corner_427 = ((System.Math.Abs(ToNum(GetC(ball_99, "x", ref _ic424[167]))) > 1.2) ? V.True : V.False);
top_428 = (GtN(GetC(ball_99, "y", ref _ic424[168]), 1.25) ? V.True : V.False);
if (Truthy(corner_427)) {
pts_426 = (pts_426 + 50D);
}
if (Truthy(top_428)) {
pts_426 = (pts_426 + 50D);
}
g_429 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic424[169]), GetC(ball_99, "y", ref _ic424[170]), ((V)(GZ_47)));
Invoke(ctx_39, "add", ((V)(pts_426)), ((V)((ToNum(W_42) / 2D))), ((V)((ToNum(H_43) * 0.42))), ((V)(JsStrBuf.Begin().S((Truthy((corner_427 is var _t430 && !Truthy(_t430) ? _t430 : top_428)) ? "Top corner! " : (Truthy(corner_427) ? "Corner! " : (Truthy(top_428) ? "Top shelf! " : "Goal! ")))).S("+").N(pts_426).End())), ((V)("#ffe36e")));
Invoke(ctx_39, "burst", g_429.Get(0), g_429.Get(1), ((V)("confetti")), ((V)(22D)), Lit(ref _sh[19], _ln[19], ((V)(170D)), fxG_64));
InvokeC(SFX_22, "score", ref _mc425[33]);
InvokeC(kick_76, "play", ref _mc425[34], ((V)("idle")));
InvokeC(keeper_75, "play", ref _mc425[35], ((V)("surprised")));
} else {
Invoke(ctx_39, "toast", txt_422, ((V)((ToNum(W_42) / 2D))), ((V)((ToNum(H_43) * 0.42))), (col_423 is var _t431 && Truthy(_t431) ? _t431 : ((V)("#ffffff"))), (true ? V.True : V.False));
InvokeC(SFX_22, "miss", ref _mc425[36]);
if (SEqS(txt_422, "Saved!")) {
InvokeC(keeper_75, "play", ref _mc425[37], ((V)("happy")));
}
InvokeC(kick_76, "play", ref _mc425[38], ((V)("idle")));
}
return default;
}, 3, "settle", false);
{ V _t432 = ctx_39;
if (_t432.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t432));
{ V _t433 = Get(_t432, "bg");
bg_40 = _t433; }
{ V _t434 = Get(_t432, "fg");
fg_41 = _t434; }
{ V _t435 = Get(_t432, "W");
W_42 = _t435; }
{ V _t436 = Get(_t432, "H");
H_43 = _t436; } }
CAM_44 = Arr(((V)(4D)), ((V)(0.984)), ((V)(144D)), ((V)(198D)));
P_45 = InvokeSpread(YG_16, "cam", new ArrBuilder().Spread(CAM_44).V);
G_46 = 9.8;
GZ_47 = 7D;
GW_48 = 1.9;
GH_49 = 1.9;
BR_50 = 0.11;
B0_51 = new Tup(((V)(0D)), ((V)(BR_50)), ((V)(1D)));
KZ_52 = (GZ_47 - 0.45);
SM_53 = GetC(YG_16, "SM", ref _ic437[171]);
toW_54 = FnTup((V _arrowThis447, int _argc438, V sx_444, V sy_445, V z_446, V _a443, V[] _rest439) => {
double k_448 = 0;
k_448 = ((ToNum(GetI(CAM_44, 0)) / ToNum(Add(GetI(CAM_44, 0), z_446))) * ToNum(GetI(CAM_44, 3)));
return new Tup(((V)(((ToNum(sx_444) - (ToNum(W_42) / 2D)) / k_448))), ((V)((ToNum(GetI(CAM_44, 1)) - ((ToNum(sy_445) - ToNum(GetI(CAM_44, 2))) / k_448)))));
return default;
}, 3, "", true);
InvokeC(YG_16, "yard", ref _mc449[39], bg_40, Lit(ref _sh[20], _ln[20], GetI(CAM_44, 2)));
line_55 = Fn((V _arrowThis460, int _argc450, V pts_456, V w_457, V p_458, V op_459, V[] _rest451) => {
MC[] _mc470 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[21], _ln[21], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_456, "map", ref _mc470[40], Fn((V _arrowThis468, int _argc461, V q_467, V _a464, V _a465, V _a466, V[] _rest462) => {
Tup s_469 = default;
s_469 = CallT(P_45, V.Undef, GetI(q_467, 0), ((V)(0D)), GetI(q_467, 1));
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_469.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_469.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc470[41], ((V)("L")))).End())), ((V)("none")), ((V)("#ffffff")), (w_457 is var _t471 && Truthy(_t471) ? _t471 : ((V)(2.5))), (op_459 is var _t472 && Truthy(_t472) ? _t472 : ((V)(0.9))), ((V)("round"))), (p_458 is var _t473 && Truthy(_t473) ? _t473 : bg_40));
}, 4, "", true);
{
double i_474 = 0;
i_474 = 0D;
while (true) {
if (!((i_474 < 9D))) break;
double z0_476 = 0;
V a_477 = default;
V b_478 = default;
V c_479 = default;
V d_480 = default;
z0_476 = ((-1.2) + (i_474 * 1.1));
a_477 = Call(P_45, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)(z0_476)));
b_478 = Call(P_45, V.Undef, ((V)(14D)), ((V)(0D)), ((V)(z0_476)));
c_479 = Call(P_45, V.Undef, ((V)(14D)), ((V)(0D)), ((V)((z0_476 + 0.55))));
d_480 = Call(P_45, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)((z0_476 + 0.55))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[22], _ln[22], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_477, b_478, c_479, d_480), "map", ref _mc449[42], Fn((V _arrowThis488, int _argc481, V s_487, V _a484, V _a485, V _a486, V[] _rest482) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(s_487, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(s_487, 1))).End()));
}, 1, "", true)), "join", ref _mc449[43], ((V)("L")))).S("Z").End())), ((V)("#ffffff")), ((V)(0.07))), bg_40);
i_474++;
}
}
Call(line_55, V.Undef, Arr(Arr(((V)((-6D))), ((V)(GZ_47))), Arr(((V)(6D)), ((V)(GZ_47)))));
Call(line_55, V.Undef, Arr(Arr(((V)((-3.1))), ((V)(GZ_47))), Arr(((V)((-3.1))), ((V)((GZ_47 - 2.2)))), Arr(((V)(3.1)), ((V)((GZ_47 - 2.2)))), Arr(((V)(3.1)), ((V)(GZ_47)))));
Call(line_55, V.Undef, Arr(Arr(((V)((-2.4))), ((V)(GZ_47))), Arr(((V)((-2.4))), ((V)((GZ_47 - 0.8)))), Arr(((V)(2.4)), ((V)((GZ_47 - 0.8)))), Arr(((V)(2.4)), ((V)(GZ_47)))), ((V)(2D)), bg_40, ((V)(0.7)));
Call(line_55, V.Undef, Arr(Arr(((V)((-5.2))), ((V)(GZ_47))), Arr(((V)((-5.2))), ((V)((-1.2))))), ((V)(2D)), bg_40, ((V)(0.5)));
Call(line_55, V.Undef, Arr(Arr(((V)(5.2)), ((V)(GZ_47))), Arr(((V)(5.2)), ((V)((-1.2))))), ((V)(2D)), bg_40, ((V)(0.5)));
{
JsStrBuf d_489 = null;
d_489 = JsStrBuf.Local("");
{
double i_490 = 0;
i_490 = 0D;
while (true) {
if (!((i_490 <= 18D))) break;
double a_492 = 0;
Tup s_493 = default;
a_492 = ((System.Math.PI * i_490) / 18D);
s_493 = CallT(P_45, V.Undef, ((V)((FdLibm.Cos(a_492) * 1.1))), ((V)(0D)), ((V)(((GZ_47 - 2.2) - (FdLibm.Sin(a_492) * 0.7)))));
d_489.S((NumTruthy(i_490) ? "L" : "M")).V(Call(r2_20, V.Undef, s_493.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_493.Get(1)));
i_490++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[23], _ln[23], ((V)(d_489.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(2.2)), ((V)(0.8))), bg_40);
}
spot_56 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(0D)), B0_51.Get(2));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[24], _ln[24], spot_56.Get(0), spot_56.Get(1), ((V)(9D)), ((V)(2.6)), ((V)("#ffffff")), ((V)(0.9))), bg_40);
netG_57 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
shG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
postG_59 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_41);
ballSlotBack_60 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
ballL_61 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[25], _ln[25], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_42).S(" ").V(H_43).End())), ((V)("yg-layer")), ((V)("none")), ((V)("pointer-events:none;z-index:2"))), GetC(fg_41, "parentNode", ref _ic437[172]));
trailG_62 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
ballSlot_63 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
fxG_64 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
aimL_65 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[26], _ln[26], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_42).S(" ").V(H_43).End())), ((V)("yg-layer")), ((V)("none")), ((V)("pointer-events:none;z-index:4"))), GetC(fg_41, "parentNode", ref _ic437[173]));
pathG_66 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, aimL_65);
bandG_67 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, aimL_65);
NX_68 = 18D;
NY_69 = 9D;
ND_70 = 1.1;
bulge_71 = Lit(ref _sh[27], _ln[27], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-9D))));
{
Tup a_494 = default;
Tup b_495 = default;
Tup c_496 = default;
Tup d_497 = default;
double w_498 = 0;
V pth_499 = default;
a_494 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(0D)), ((V)(GZ_47)));
b_495 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(GH_49)), ((V)(GZ_47)));
c_496 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(GH_49)), ((V)(GZ_47)));
d_497 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(0D)), ((V)(GZ_47)));
w_498 = (0.08 * ToNum(a_494.Get(2)));
pth_499 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_494.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_494.Get(1))).S("L").V(Call(r2_20, V.Undef, b_495.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_495.Get(1))).S("L").V(Call(r2_20, V.Undef, c_496.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_496.Get(1))).S("L").V(Call(r2_20, V.Undef, d_497.Get(0))).S(" ").V(Call(r2_20, V.Undef, d_497.Get(1))).End()));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[28], _ln[28], pth_499, ((V)("none")), ((V)("#c9d2dc")), Call(r2_20, V.Undef, ((V)((w_498 + 1.6)))), ((V)("round"))), postG_59);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[29], _ln[29], pth_499, ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)(w_498))), ((V)("round"))), postG_59);
}
kp_73 = InvokeC(ctx_39, "opponent", ref _mc449[44]);
kpName_74 = InvokeC(ctx_39, "nameOf", ref _mc449[45], kp_73);
keeper_75 = InvokeC(ctx_39, "creature", ref _mc449[46], kp_73, Lit(ref _sh[30], _ln[30], ((V)(0D))));
kick_76 = InvokeC(ctx_39, "creature", ref _mc449[47], GetC(ctx_39, "playerKey", ref _ic437[174]), Lit(ref _sh[31], _ln[31], ((V)(160D))));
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
InvokeC(Arr(Arr(((V)("0")), ((V)("#ffffff"))), Arr(((V)("0.55")), ((V)("#f2f4f8"))), Arr(((V)("1")), ((V)("#c3cad6")))), "forEach", ref _mc449[48], Fn((V _arrowThis507, int _argc500, V q_506, V _a503, V _a504, V _a505, V[] _rest501) => {
return Call(S_17, V.Undef, ((V)("stop")), Lit(ref _sh[36], _ln[36], GetI(q_506, 0), GetI(q_506, 1)), bGr_85);
}, 1, "", true));
bSh_86 = Call(S_17, V.Undef, ((V)("radialGradient")), Lit(ref _sh[37], _ln[37], ((V)("skBallShade")), ((V)("0.42")), ((V)("0.38")), ((V)("0.68"))), bDefs_83);
InvokeC(Arr(Arr(((V)("0.55")), ((V)("#1e1430")), ((V)("0"))), Arr(((V)("1")), ((V)("#1e1430")), ((V)("0.38")))), "forEach", ref _mc449[49], Fn((V _arrowThis515, int _argc508, V q_514, V _a511, V _a512, V _a513, V[] _rest509) => {
return Call(S_17, V.Undef, ((V)("stop")), Lit(ref _sh[38], _ln[38], GetI(q_514, 0), GetI(q_514, 1), GetI(q_514, 2)), bSh_86);
}, 1, "", true));
pent_87 = Fn((V _arrowThis526, int _argc516, V cx_522, V cy_523, V R_524, V rot_525, V[] _rest517) => {
JsStrBuf d_527 = null;
d_527 = JsStrBuf.Local("");
{
double i_528 = 0;
i_528 = 0D;
while (true) {
if (!((i_528 < 5D))) break;
double a_530 = 0;
a_530 = ((ToNum(Add(rot_525, ((V)((i_528 * 72D))))) * System.Math.PI) / 180D);
d_527.S((NumTruthy(i_528) ? "L" : "M")).V(Call(r2_20, V.Undef, Add(cx_522, ((V)((FdLibm.Cos(a_530) * ToNum(R_524))))))).S(" ").V(Call(r2_20, V.Undef, Add(cy_523, ((V)((FdLibm.Sin(a_530) * ToNum(R_524)))))));
i_528++;
}
}
return ((V)(string.Concat(d_527.Str, "Z")));
return default;
}, 4, "", true);
bG_88 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballSlot_63);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[39], _ln[39], ((V)(10D)), ((V)("url(#skBallBody)"))), bG_88);
bRot_89 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[40], _ln[40], ((V)("url(#skBallClip)"))), bG_88);
{
JsStrBuf seams_531 = null;
V patches_532 = default;
seams_531 = new JsStrBuf("");
patches_532 = Call(pent_87, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(3.5)), ((V)((-90D))));
{
double i_533 = 0;
i_533 = 0D;
while (true) {
if (!((i_533 < 5D))) break;
double a_535 = 0;
double o_536 = 0;
Tup v_537 = default;
Tup m_538 = default;
a_535 = ((((-90D) + (i_533 * 72D)) * System.Math.PI) / 180D);
o_536 = ((((-54D) + (i_533 * 72D)) * System.Math.PI) / 180D);
v_537 = new Tup(((V)((FdLibm.Cos(a_535) * 3.5))), ((V)((FdLibm.Sin(a_535) * 3.5))));
m_538 = new Tup(((V)((FdLibm.Cos(a_535) * 6.3))), ((V)((FdLibm.Sin(a_535) * 6.3))));
patches_532 = Add(patches_532, Call(pent_87, V.Undef, ((V)((FdLibm.Cos(o_536) * 9.9))), ((V)((FdLibm.Sin(o_536) * 9.9))), ((V)(3.4)), ((V)((((-54D) + (i_533 * 72D)) + 180D)))));
seams_531.S("M").V(Call(r2_20, V.Undef, v_537.Get(0))).S(" ").V(Call(r2_20, V.Undef, v_537.Get(1))).S("L").V(Call(r2_20, V.Undef, m_538.Get(0))).S(" ").V(Call(r2_20, V.Undef, m_538.Get(1)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc449[50], Fn((V _arrowThis546, int _argc539, V sd_545, V _a542, V _a543, V _a544, V[] _rest540) => {
double b_547 = 0;
b_547 = (a_535 + (ToNum(sd_545) * 0.42));
seams_531.S("M").V(Call(r2_20, V.Undef, m_538.Get(0))).S(" ").V(Call(r2_20, V.Undef, m_538.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((FdLibm.Cos(b_547) * 8.4))))).S(" ").V(Call(r2_20, V.Undef, ((V)((FdLibm.Sin(b_547) * 8.4)))));
return default;
}, 1, "", true));
i_533++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[41], _ln[41], ((V)(seams_531.Str)), ((V)("none")), ((V)("#8d96a6")), ((V)(0.7)), ((V)("round"))), bRot_89);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[42], _ln[42], patches_532, ((V)("#262433")), ((V)("#262433")), ((V)(0.5)), ((V)("round"))), bRot_89);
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
dotsEl_116 = InvokeC(GV("document", ref _ic437[175]), "createElement", ref _mc449[51], ((V)("div")));
SetC(dotsEl_116, "className", ((V)("yg-pill")), ref _ic437[176]);
SetC(GetC(dotsEl_116, "style", ref _ic437[177]), "cssText", ((V)("position:absolute;left:50%;top:12.5%;transform:translateX(-50%);display:flex;gap:6px;padding:6px 10px;font-size:14px;")), ref _ic437[178]);
posAt_122 = FnTup((V _arrowThis556, int _argc548, V S1_554, V t_555, V _a552, V _a553, V[] _rest549) => {
IC[] _ic562 = _ic;
V f_557 = default;
double i_558 = 0;
double u_559 = 0;
V A_560 = default;
V B_561 = default;
f_557 = Call(cl_18, V.Undef, ((V)((ToNum(t_555) / DT_91))), ((V)(0D)), ((V)((ToNum(GetLen(GetC(S1_554, "pos", ref _ic562[179]))) - 1.001))));
i_558 = System.Math.Floor(ToNum(f_557));
u_559 = (ToNum(f_557) - i_558);
A_560 = GetIdx(GetC(S1_554, "pos", ref _ic562[180]), i_558);
B_561 = GetIdx(GetC(S1_554, "pos", ref _ic562[181]), (i_558 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetI(A_560, 0), GetI(B_561, 0), ((V)(u_559))), Call(lerp_19, V.Undef, GetI(A_560, 1), GetI(B_561, 1), ((V)(u_559))), Call(lerp_19, V.Undef, GetI(A_560, 2), GetI(B_561, 2), ((V)(u_559))));
return default;
}, 2, "", true);
D2R_125 = (System.Math.PI / 180D);
PIV_126 = 0.44;
REACH_127 = 0.8;
pivOf_128 = FnTup((V _arrowThis571, int _argc563, V x_569, V h_570, V _a567, V _a568, V[] _rest564) => {
return new Tup(x_569, Add(h_570, ((V)(PIV_126))));
}, 2, "", true);
pawOf_129 = FnTup((V _arrowThis581, int _argc572, V pv_578, V s_579, V t_580, V _a577, V[] _rest573) => {
return new Tup(Add(GetI(pv_578, 0), ((V)((FdLibm.Sin((ToNum(t_580) * D2R_125)) * REACH_127)))), Add(GetI(pv_578, 1), ((V)((FdLibm.Cos((ToNum(t_580) * D2R_125)) * REACH_127)))));
}, 3, "", true);
kickKey_138 = Fn((V _arrowThis590, int _argc582, V k_588, V a_589, V _a586, V _a587, V[] _rest583) => {
if (string.Equals(phase_96.Str, "aim")) {
Call(release_135, V.Undef, k_588, a_589);
}
return (true ? V.True : V.False);
return default;
}, 2, "", true);
api_139 = NewObj(14).Put("start", Fn((V _self591, int _argc592, V _a594, V _a595, V _a596, V _a597, V[] _rest593) => {
MC[] _mc599 = _mc;
IC[] _ic598 = _ic;
if (_self591.IsNullish) _self591 = GlobalV;
shot_95 = 0D;
SetC(res_94, "length", ((V)(0D)), ref _ic598[182]);
InvokeC(ctx_39, "setScore", ref _mc599[52], ((V)(0D)));
InvokeC(ctx_39, "hearts", ref _mc599[53], ((V)(3D)));
aim_100 = V.Null;
Call(resetShot_119, V.Undef);
return default;
}, 0, "start", false)).Put("down", Fn((V _self600, int _argc601, V p_607, V _a604, V _a605, V _a606, V[] _rest602) => {
IC[] _ic608 = _ic;
if (_self600.IsNullish) _self600 = GlobalV;
if (string.Equals(phase_96.Str, "aim")) {
aim_100 = Lit(ref _sh[46], _ln[46], GetC(p_607, "x", ref _ic608[183]), GetC(p_607, "y", ref _ic608[184]), GetC(p_607, "x", ref _ic608[185]), GetC(p_607, "y", ref _ic608[186]), V.Null, V.Null);
}
return default;
}, 1, "down", false)).Put("move", Fn((V _self609, int _argc610, V p_616, V _a613, V _a614, V _a615, V[] _rest611) => {
IC[] _ic617 = _ic;
if (_self609.IsNullish) _self609 = GlobalV;
if (Truthy(aim_100)) {
SetC(aim_100, "x", GetC(p_616, "x", ref _ic617[187]), ref _ic617[188]);
SetC(aim_100, "y", GetC(p_616, "y", ref _ic617[189]), ref _ic617[190]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self618, int _argc619, V p_625, V _a622, V _a623, V _a624, V[] _rest620) => {
IC[] _ic628 = _ic;
V pp_626 = default;
V S0_627 = default;
if (_self618.IsNullish) _self618 = GlobalV;
if (!(Truthy(aim_100))) {
return default;
}
if (Truthy(p_625)) {
SetC(aim_100, "x", GetC(p_625, "x", ref _ic628[191]), ref _ic628[192]);
SetC(aim_100, "y", GetC(p_625, "y", ref _ic628[193]), ref _ic628[194]);
}
pp_626 = (GetC(aim_100, "force", ref _ic628[195]) is var _t629 && Truthy(_t629) ? _t629 : Call(pullOf_123, V.Undef, Lit(ref _sh[47], _ln[47], ((V)((ToNum(GetC(aim_100, "x", ref _ic628[196])) - ToNum(GetC(aim_100, "x0", ref _ic628[197]))))), ((V)((ToNum(GetC(aim_100, "y", ref _ic628[198])) - ToNum(GetC(aim_100, "y0", ref _ic628[199]))))))));
S0_627 = GetC(aim_100, "S", ref _ic628[200]);
if ((!(Truthy(pp_626)) || !string.Equals(phase_96.Str, "aim"))) {
aim_100 = V.Null;
Call(drawPath_124, V.Undef, V.Null);
return default;
}
Call(release_135, V.Undef, GetC(pp_626, "k", ref _ic628[201]), GetC(pp_626, "a", ref _ic628[202]), S0_627);
return default;
}, 1, "up", false)).Put("key", Fn((V _self630, int _argc631, V k_637, V dn_638, V _a635, V _a636, V[] _rest632) => {
if (_self630.IsNullish) _self630 = GlobalV;
if (!(Truthy(dn_638))) {
return default;
}
if ((SEqS(k_637, "ArrowUp") || SEqS(k_637, " "))) {
return Call(kickKey_138, V.Undef, ((V)(0.3)), ((V)(0D)));
}
if (SEqS(k_637, "ArrowLeft")) {
return Call(kickKey_138, V.Undef, ((V)(0.4)), ((V)((-0.55))));
}
if (SEqS(k_637, "ArrowRight")) {
return Call(kickKey_138, V.Undef, ((V)(0.4)), ((V)(0.55)));
}
return default;
}, 2, "key", false)).Put("_aim", Fn((V _arrowThis647, int _argc639, V k_645, V a_646, V _a643, V _a644, V[] _rest640) => {
aim_100 = Lit(ref _sh[49], _ln[49], ((V)((ToNum(W_42) * 0.6))), ((V)((ToNum(H_43) * 0.35))), ((V)(((ToNum(W_42) * 0.6) - (ToNum(a_646) * 60D)))), ((V)((((ToNum(H_43) * 0.35) + 16D) + (ToNum(k_645) * PULL_90)))), Lit(ref _sh[48], _ln[48], k_645, a_646), V.Null);
return default;
}, 2, "_aim", true)).Put("_shoot", Fn((V _arrowThis656, int _argc648, V k_654, V a_655, V _a652, V _a653, V[] _rest649) => {
if (string.Equals(phase_96.Str, "aim")) {
Call(release_135, V.Undef, k_654, (a_655.IsNullish ? ((V)(0D)) : a_655));
}
return default;
}, 2, "_shoot", true)).Put("_sim", Fn((V _arrowThis665, int _argc657, V k_663, V a_664, V _a661, V _a662, V[] _rest658) => {
MC[] _mc677 = _mc;
IC[] _ic667 = _ic;
V S1_666 = default;
S1_666 = Call(sim_121, V.Undef, k_663, a_664);
return Lit(ref _sh[50], _ln[50], GetC(S1_666, "res", ref _ic667[203]), (GetC(S1_666, "cross", ref _ic667[204]) is var _t678 && !Truthy(_t678) ? _t678 : InvokeC(GetC(S1_666, "cross", ref _ic667[205]), "map", ref _mc677[55], Fn((V _arrowThis675, int _argc668, V v_674, V _a671, V _a672, V _a673, V[] _rest669) => {
MC[] _mc676 = _mc;
return ((V)(ToNum(InvokeC(v_674, "toFixed", ref _mc676[54], ((V)(2D))))));
}, 1, "", true))), (GetC(S1_666, "kAt", ref _ic667[206]) is var _t688 && !Truthy(_t688) ? _t688 : InvokeC(GetC(S1_666, "kAt", ref _ic667[207]), "map", ref _mc677[57], Fn((V _arrowThis686, int _argc679, V v_685, V _a682, V _a683, V _a684, V[] _rest680) => {
MC[] _mc687 = _mc;
return ((V)(ToNum(InvokeC(v_685, "toFixed", ref _mc687[56], ((V)(2D))))));
}, 1, "", true))), ((V)(ToNum(InvokeC(GetC(S1_666, "tK", ref _ic667[208]), "toFixed", ref _mc677[58], ((V)(2D)))))));
return default;
}, 2, "_sim", true)).Put("_skill", Fn((V _arrowThis696, int _argc689, V v_695, V _a692, V _a693, V _a694, V[] _rest690) => {
skill_102 = v_695;
return default;
}, 1, "_skill", true)).Put("_state", Fn((V _arrowThis703, int _argc697, V _a699, V _a700, V _a701, V _a702, V[] _rest698) => {
MC[] _mc704 = _mc;
IC[] _ic714 = _ic;
return Lit(ref _sh[52], _ln[52], ((V)(phase_96.Str)), ((V)(shot_95)), InvokeC(res_94, "slice", ref _mc704[59]), (ball_99 is var _t715 && !Truthy(_t715) ? _t715 : InvokeC(Arr(GetC(ball_99, "x", ref _ic714[209]), GetC(ball_99, "y", ref _ic714[210]), GetC(ball_99, "z", ref _ic714[211])), "map", ref _mc704[61], Fn((V _arrowThis712, int _argc705, V v_711, V _a708, V _a709, V _a710, V[] _rest706) => {
MC[] _mc713 = _mc;
return ((V)(ToNum(InvokeC(v_711, "toFixed", ref _mc713[60], ((V)(2D))))));
}, 1, "", true))), (dv_114 is var _t716 && !Truthy(_t716) ? _t716 : Lit(ref _sh[51], _ln[51], GetC(dv_114, "kind", ref _ic714[212]), GetC(dv_114, "s", ref _ic714[213]), ((V)(ToNum(InvokeC(GetC(dv_114, "x", ref _ic714[214]), "toFixed", ref _mc704[62], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(dv_114, "h", ref _ic714[215]), "toFixed", ref _mc704[63], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(dv_114, "t", ref _ic714[216]), "toFixed", ref _mc704[64], ((V)(1D)))))))));
}, 0, "_state", true)).Put("_ready", Fn((V _arrowThis723, int _argc717, V _a719, V _a720, V _a721, V _a722, V[] _rest718) => {
return ((string.Equals(phase_96.Str, "aim") && !(Truthy(aim_100))) ? V.True : V.False);
}, 0, "_ready", true)).Put("celebrate", Fn((V _self724, int _argc725, V st_731, V _a728, V _a729, V _a730, V[] _rest726) => {
MC[] _mc732 = _mc;
if (_self724.IsNullish) _self724 = GlobalV;
InvokeC(kick_76, "play", ref _mc732[65], ((V)((GeN(st_731, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self733, int _argc734, V _a736, V _a737, V _a738, V _a739, V[] _rest735) => {
MC[] _mc740 = _mc;
if (_self733.IsNullish) _self733 = GlobalV;
InvokeC(aimL_65, "remove", ref _mc740[66]);
InvokeC(ballL_61, "remove", ref _mc740[67]);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self741, int _argc742, V dt_748, V t_749, V _a746, V _a747, V[] _rest743) => {
MC[] _mc764 = _mc;
IC[] _ic760 = _ic;
double ts_750 = 0;
double bo_751 = 0;
V KE_752 = default;
Tup s_753 = default;
double r_754 = 0;
V inG_755 = default;
V front_756 = default;
Tup g0_757 = default;
V hk_758 = default;
if (_self741.IsNullish) _self741 = GlobalV;
tNow_98 = t_749;
ts_750 = (ToNum(t_749) - ToNum(ph0_97));
if (string.Equals(phase_96.Str, "aim")) {
V pp_759 = default;
pp_759 = V.Null;
if (Truthy(aim_100)) {
pp_759 = (GetC(aim_100, "force", ref _ic760[217]) is var _t761 && Truthy(_t761) ? _t761 : Call(pullOf_123, V.Undef, Lit(ref _sh[53], _ln[53], ((V)((ToNum(GetC(aim_100, "x", ref _ic760[218])) - ToNum(GetC(aim_100, "x0", ref _ic760[219]))))), ((V)((ToNum(GetC(aim_100, "y", ref _ic760[220])) - ToNum(GetC(aim_100, "y0", ref _ic760[221]))))))));
SetC(aim_100, "p", pp_759, ref _ic760[222]);
SetC(aim_100, "S", (Truthy(pp_759) ? (Truthy(((GetC(aim_100, "S", ref _ic760[226]) is var _t762 && !Truthy(_t762) ? _t762 : (SEq(GetC(GetC(aim_100, "S", ref _ic760[227]), "k", ref _ic760[228]), GetC(pp_759, "k", ref _ic760[229])) ? V.True : V.False)) is var _t763 && !Truthy(_t763) ? _t763 : (SEq(GetC(GetC(aim_100, "S", ref _ic760[230]), "a", ref _ic760[231]), GetC(pp_759, "a", ref _ic760[232])) ? V.True : V.False))) ? GetC(aim_100, "S", ref _ic760[223]) : Call(sim_121, V.Undef, GetC(pp_759, "k", ref _ic760[224]), GetC(pp_759, "a", ref _ic760[225]))) : V.Null), ref _ic760[233]);
Call(drawPath_124, V.Undef, GetC(aim_100, "S", ref _ic760[234]));
}
wind_104 = Call(lerp_19, V.Undef, wind_104, ((V)((Truthy(pp_759) ? (0.35 + (0.65 * ToNum(GetC(pp_759, "k", ref _ic760[235])))) : 0D))), ((V)((1D - Pow(0.002, ToNum(dt_748))))));
SetC(kick_76, "wx", ((V)((ToNum(RUN0_77.Get(0)) - (0.08 * ToNum(wind_104))))), ref _ic760[236]);
SetC(kick_76, "wz", ((V)((ToNum(RUN0_77.Get(1)) - (0.1 * ToNum(wind_104))))), ref _ic760[237]);
InvokeC(kick_76, "yaw", ref _mc764[68], ((V)((160D + (6D * FdLibm.Sin((ToNum(t_749) / 900D)))))));
InvokeC(kick_76, "pose", ref _mc764[69], Lit(ref _sh[54], _ln[54], ((V)((0.1 * ToNum(wind_104)))), ((V)(((-4D) * ToNum(wind_104)))), ((V)((25D + (45D * ToNum(wind_104))))), ((V)((20D + (35D * ToNum(wind_104))))), ((V)((2D * ToNum(wind_104))))));
} else {
if (string.Equals(phase_96.Str, "run")) {
V u_765 = default;
double PL_766 = 0;
double e_767 = 0;
double ee_768 = 0;
u_765 = Call(cl_18, V.Undef, ((V)((ts_750 / RUN_93))), ((V)(0D)), ((V)(1D)));
PL_766 = 0.78;
e_767 = (LtN(u_765, PL_766) ? (ToNum(u_765) / PL_766) : 1D);
ee_768 = ((e_767 * e_767) * (1.6 - (0.6 * e_767)));
SetC(kick_76, "wx", Call(lerp_19, V.Undef, GetI(runFrom_101, 0), KICKAT_78.Get(0), ((V)(ee_768))), ref _ic760[238]);
SetC(kick_76, "wz", Call(lerp_19, V.Undef, GetI(runFrom_101, 1), KICKAT_78.Get(1), ((V)(ee_768))), ref _ic760[239]);
InvokeC(kick_76, "yaw", ref _mc764[70], Call(lerp_19, V.Undef, ((V)(150D)), ((V)(168D)), ((V)(e_767))));
if (LtN(u_765, PL_766)) {
double ph_769 = 0;
double sn_770 = 0;
double up_771 = 0;
ph_769 = ((e_767 * System.Math.PI) * 3D);
sn_770 = FdLibm.Sin(ph_769);
up_771 = System.Math.Abs(sn_770);
InvokeC(kick_76, "pose", ref _mc764[71], Lit(ref _sh[55], _ln[55], ((V)((9D + (3D * e_767)))), ((V)((0.05 - (0.1 * up_771)))), ((V)((4D * up_771))), ((V)((Max(0D, sn_770) * 7D))), ((V)((Max(0D, (-sn_770)) * 7D))), ((V)((35D - (45D * sn_770)))), ((V)((35D + (45D * sn_770)))), ((V)((4D * sn_770)))));
} else {
V v_772 = default;
v_772 = Call(SM_53, V.Undef, ((V)(((ToNum(u_765) - PL_766) / (1D - PL_766)))));
InvokeC(kick_76, "pose", ref _mc764[72], Lit(ref _sh[56], _ln[56], Call(lerp_19, V.Undef, ((V)(12D)), ((V)((-7D))), v_772), ((V)((0.1 * ToNum(v_772)))), ((V)(0D)), ((V)((10D * ToNum(v_772)))), Call(lerp_19, V.Undef, ((V)(35D)), ((V)(95D)), v_772), Call(lerp_19, V.Undef, ((V)(35D)), ((V)(55D)), v_772), ((V)(((-6D) * ToNum(v_772))))));
}
if (GeN(u_765, 1D)) {
Call(launch_136, V.Undef);
ph0_97 = t_749;
}
} else {
double kt_773 = 0;
double rk_774 = 0;
kt_773 = (ToNum(t_749) - ToNum(kickT_108));
rk_774 = (Truthy(outcome_103) ? (ToNum(t_749) - ToNum(ph0_97)) : 0D);
if ((!(Truthy(outcome_103)) || (rk_774 < 250D))) {
InvokeC(kick_76, "pose", ref _mc764[73], Call(track_21, V.Undef, Arr(Arr(((V)(0D)), Lit(ref _sh[57], _ln[57], ((V)(14D)), ((V)((-0.1))), ((V)(5D)), ((V)(12D)), ((V)(105D)), ((V)((-15D))), ((V)(7D)))), Arr(((V)(110D)), Lit(ref _sh[58], _ln[58], ((V)(10D)), ((V)((-0.04))), ((V)(7D)), ((V)(8D)), ((V)(90D)), ((V)(10D)), ((V)(5D)))), Arr(((V)(300D)), Lit(ref _sh[59], _ln[59], ((V)(4D)), ((V)(0.06)), ((V)(0D)), ((V)(1D)), ((V)(30D)), ((V)(20D)), ((V)(0D)))), Arr(((V)(520D)), Lit(ref _sh[60], _ln[60], ((V)(2D)), ((V)(0D)), ((V)(15D)), ((V)(15D))))), ((V)(kt_773))));
InvokeC(kick_76, "yaw", ref _mc764[74], Call(lerp_19, V.Undef, ((V)(168D)), ((V)(176D)), Call(cl_18, V.Undef, ((V)((kt_773 / 300D))), ((V)(0D)), ((V)(1D)))));
} else {
V tu_775 = default;
double r_776 = 0;
tu_775 = Call(SM_53, V.Undef, Call(cl_18, V.Undef, ((V)(((rk_774 - 250D) / 380D))), ((V)(0D)), ((V)(1D))));
r_776 = (rk_774 - 630D);
InvokeC(kick_76, "yaw", ref _mc764[75], Call(lerp_19, V.Undef, ((V)(176D)), ((V)(360D)), tu_775));
if ((r_776 < 0D)) {
InvokeC(kick_76, "pose", ref _mc764[76], Lit(ref _sh[61], _ln[61], ((V)((3D * FdLibm.Sin((ToNum(tu_775) * System.Math.PI))))), ((V)(20D)), ((V)(20D))));
} else {
if (SEqS(outcome_103, "goal")) {
double J_777 = 0;
double n_778 = 0;
double q_779 = 0;
double sd_780 = 0;
double up_781 = 0;
J_777 = 430D;
n_778 = System.Math.Floor((r_776 / J_777));
q_779 = ((r_776 % J_777) / J_777);
sd_780 = (NumTruthy((n_778 % 2D)) ? 1D : (-1D));
up_781 = FdLibm.Sin((q_779 * System.Math.PI));
SetC(kick_76, "wx", Add(KICKAT_78.Get(0), ((V)((ToNum(Call(lerp_19, V.Undef, ((V)((-sd_780))), ((V)(sd_780)), Call(SM_53, V.Undef, ((V)(q_779))))) * 0.16)))), ref _ic760[240]);
InvokeC(kick_76, "pose", ref _mc764[77], Lit(ref _sh[62], _ln[62], ((V)((20D * up_781))), ((V)((((q_779 < 0.12) || (q_779 > 0.88)) ? 0.12 : ((-0.08) * up_781)))), ((V)(((sd_780 * 9D) * up_781))), ((V)((165D + (10D * FdLibm.Sin((r_776 / 90D)))))), ((V)((165D - (10D * FdLibm.Sin((r_776 / 90D)))))), ((V)((4D * up_781))), ((V)((4D * up_781))), ((V)(1D)), ((V)(1D)), ((V)(0.7))));
} else {
if (!(NumTruthy(kickReact_115))) {
kickReact_115 = 1D;
InvokeC(kick_76, "play", ref _mc764[78], ((V)("sob")));
}
InvokeC(kick_76, "pose", ref _mc764[79], NewObj(0).V);
}
}
}
}
}
bo_751 = System.Math.Abs(FdLibm.Sin((ToNum(t_749) / 170D)));
KE_752 = Lit(ref _sh[63], _ln[63], ((V)((55D + (6D * FdLibm.Sin((ToNum(t_749) / 340D)))))), ((V)((55D + (6D * FdLibm.Sin(((ToNum(t_749) / 340D) + 1D)))))), ((V)((0.1 - (0.06 * bo_751)))), ((V)((2D * bo_751))), ((V)(5D)), ((V)((1.5 * Max(0D, FdLibm.Sin((ToNum(t_749) / 170D)))))), ((V)((1.5 * Max(0D, (-FdLibm.Sin((ToNum(t_749) / 170D))))))));
if (!(Truthy(dv_114))) {
kx0_113 = ToNum((kx_110 = ((V)((FdLibm.Sin((ToNum(t_749) / 650D)) * 0.25)))));
kH_111 = 0D;
th_112 = ((V)(0D));
} else {
double tt_782 = 0;
V u_783 = default;
double e_784 = 0;
V f_785 = default;
V side_786 = default;
V ld_787 = default;
tt_782 = ((ToNum(t_749) - ToNum(GetC(dv_114, "at", ref _ic760[241]))) / 1000D);
u_783 = Call(cl_18, V.Undef, ((V)(((tt_782 - ToNum(GetC(dv_114, "t0", ref _ic760[242]))) / ToNum(GetC(dv_114, "dur", ref _ic760[243]))))), ((V)(0D)), ((V)(1D)));
e_784 = (1D - Pow((1D - ToNum(u_783)), 2.4));
f_785 = Call(cl_18, V.Undef, ((V)(((tt_782 - ToNum(GetC(dv_114, "tK", ref _ic760[244]))) / 0.32))), ((V)(0D)), ((V)(1D)));
side_786 = GetC(dv_114, "s", ref _ic760[245]);
ld_787 = Call(cl_18, V.Undef, ((V)((((tt_782 - ToNum(GetC(dv_114, "t0", ref _ic760[246]))) + 0.09) / 0.09))), ((V)(0D)), ((V)(1D)));
if (Lt(((V)(tt_782)), GetC(dv_114, "t0", ref _ic760[247]))) {
SetC(KE_752, "sq", ((V)((0.1 + (0.12 * ToNum(ld_787))))), ref _ic760[248]);
SetC(KE_752, "lift", ((V)(0D)), ref _ic760[249]);
SetC(KE_752, "armL", ((V)((55D - (15D * ToNum(ld_787))))), ref _ic760[250]);
SetC(KE_752, "armR", ((V)((55D - (15D * ToNum(ld_787))))), ref _ic760[251]);
kx_110 = Call(lerp_19, V.Undef, kx_110, Add(kx_110, ((V)((ToNum((side_786 is var _t788 && Truthy(_t788) ? _t788 : ((V)(0D)))) * 0.04)))), ((V)((ToNum(ld_787) * 0.2))));
} else {
double land_789 = 0;
V ext_790 = default;
kx_110 = Add(Call(lerp_19, V.Undef, GetI(GetC(dv_114, "from", ref _ic760[252]), 0), GetC(dv_114, "x", ref _ic760[253]), ((V)(e_784))), ((V)(((ToNum(side_786) * 0.16) * ToNum(f_785)))));
land_789 = ((GtN(f_785, 0D) && LtN(f_785, 1D)) ? (FdLibm.Sin((ToNum(f_785) * System.Math.PI)) * 0.06) : 0D);
kH_111 = (LtN(u_783, 1D) ? (ToNum(GetC(dv_114, "h", ref _ic760[254])) * FdLibm.Sin(((e_784 * System.Math.PI) / 2D))) : (Max(0D, (ToNum(GetC(dv_114, "h", ref _ic760[255])) * (1D - (ToNum(f_785) * ToNum(f_785))))) + (GtN(f_785, 0.7) ? land_789 : 0D)));
th_112 = (Truthy(side_786) ? Add(Call(lerp_19, V.Undef, ((V)(0D)), GetC(dv_114, "t", ref _ic760[256]), ((V)(e_784))), ((V)((((ToNum(side_786) * 88D) - ToNum(GetC(dv_114, "t", ref _ic760[257]))) * ToNum(Call(SM_53, V.Undef, f_785)))))) : ((V)(0D)));
ext_790 = (Truthy(side_786) ? Lit(ref _sh[64], _ln[64], ((V)((40D + (125D * e_784)))), ((V)((40D + (125D * e_784)))), ((V)(((LtN(side_786, 0D) ? 3D : 7D) * e_784))), ((V)(((LtN(side_786, 0D) ? 7D : 3D) * e_784))), ((V)(((-0.1) * e_784))), ((V)(0D))) : Lit(ref _sh[65], _ln[65], ((V)((40D + (125D * e_784)))), ((V)((40D + (125D * e_784)))), ((V)((5D * e_784))), ((V)((5D * e_784))), ((V)(((-0.07) * e_784)))));
KE_752 = Object_assign(ext_790, ((SEqS(outcome_103, "goal") && GtN(f_785, 0.5)) ? Lit(ref _sh[66], _ln[66], ((V)(1D)), ((V)(0.6))) : ((SEqS(outcome_103, "miss") && GtN(f_785, 0.6)) ? Lit(ref _sh[67], _ln[67], ((V)(1D)), ((V)(0.8))) : Lit(ref _sh[68], _ln[68], ((V)(e_784)), ((V)(e_784))))));
}
if (((Gt(((V)(tt_782)), GetC(dv_114, "t0", ref _ic760[258])) && Lt(((V)(tt_782)), Add(GetC(dv_114, "tK", ref _ic760[259]), ((V)(0.1))))) && Gt(t_749, dropAt_109))) {
double hp_791 = 0;
dropAt_109 = Add(t_749, ((V)(110D)));
hp_791 = (ToNum(GetC(keeper_75, "y", ref _ic760[260])) - (ToNum(GetC(keeper_75, "size", ref _ic760[261])) * 0.8));
Invoke(ctx_39, "burst", Add(GetC(keeper_75, "x", ref _ic760[262]), ((V)((((ToNum(InvokeC(GV("Math", ref _ic760[263]), "random", ref _mc764[80])) - 0.5) * ToNum(GetC(keeper_75, "size", ref _ic760[264]))) * 0.5)))), ((V)(hp_791)), ((V)("drop")), ((V)(1D)), Lit(ref _sh[69], _ln[69], ((V)(50D)), ((V)(0.5)), fxG_64));
}
}
InvokeC(keeper_75, "pose", ref _mc764[81], KE_752);
Call(place_118, V.Undef);
if (Truthy((GetC(ball_99, "S", ref _ic760[265]) is var _t792 && !Truthy(_t792) ? _t792 : (!(Truthy(GetC(ball_99, "live", ref _ic760[266]))) ? V.True : V.False)))) {
double tt_793 = 0;
Tup p_794 = default;
V touch_795 = default;
tt_793 = ((ToNum(t_749) - ToNum(GetC(ball_99, "tl", ref _ic760[267]))) / 1000D);
p_794 = CallT(posAt_122, V.Undef, GetC(ball_99, "S", ref _ic760[268]), ((V)(tt_793)));
SetC(ball_99, "x", p_794.Get(0), ref _ic760[269]);
SetC(ball_99, "y", p_794.Get(1), ref _ic760[270]);
SetC(ball_99, "z", p_794.Get(2), ref _ic760[271]);
SetC(ball_99, "spin", ((V)((tt_793 * 16D))), ref _ic760[272]);
touch_795 = (dv_114 is var _t796 && !Truthy(_t796) ? _t796 : (((SEqS(GetC(dv_114, "kind", ref _ic760[273]), "save") || SEqS(GetC(dv_114, "kind", ref _ic760[274]), "tip")) || SEqS(GetC(dv_114, "kind", ref _ic760[275]), "block")) ? V.True : V.False));
if (Truthy((touch_795 is var _t797 && !Truthy(_t797) ? _t797 : (!(Truthy(outcome_103)) ? V.True : V.False)))) {
double lead_798 = 0;
lead_798 = (ToNum(GetC(dv_114, "tK", ref _ic760[276])) - tt_793);
if ((lead_798 < 0.07)) {
Tup sn_799 = default;
V w_800 = default;
if (!(Truthy(GetC(ball_99, "snap", ref _ic760[277])))) {
SetC(ball_99, "snap", Call(rigPaw_134, V.Undef, (SEqS(GetC(dv_114, "kind", ref _ic760[279]), "block") ? ((V)(0D)) : GetC(dv_114, "s", ref _ic760[278]))), ref _ic760[280]);
}
sn_799 = CallT(rigPaw_134, V.Undef, (SEqS(GetC(dv_114, "kind", ref _ic760[282]), "block") ? ((V)(0D)) : GetC(dv_114, "s", ref _ic760[281])));
w_800 = Call(SM_53, V.Undef, ((V)((1D - (Max(0D, lead_798) / 0.07)))));
SetC(ball_99, "x", Call(lerp_19, V.Undef, GetC(ball_99, "x", ref _ic760[283]), sn_799.Get(0), w_800), ref _ic760[284]);
SetC(ball_99, "y", Call(lerp_19, V.Undef, GetC(ball_99, "y", ref _ic760[285]), sn_799.Get(1), w_800), ref _ic760[286]);
}
if (Ge(((V)(tt_793)), GetC(dv_114, "tK", ref _ic760[287]))) {
V bz_801 = default;
Tup s_802 = default;
bz_801 = GetC(ball_99, "z", ref _ic760[288]);
SetC(ball_99, "live", ((V)(1D)), ref _ic760[289]);
SetC(ball_99, "z", ((V)((KZ_52 - 0.02))), ref _ic760[290]);
SetC(ball_99, "vz", ((V)(((-2.2) - ToNum(InvokeC(GV("Math", ref _ic760[291]), "random", ref _mc764[82]))))), ref _ic760[292]);
SetC(ball_99, "vx", ((V)((ToNum((GetC(dv_114, "s", ref _ic760[293]) is var _t803 && Truthy(_t803) ? _t803 : ((V)((LtN(InvokeC(GV("Math", ref _ic760[294]), "random", ref _mc764[83]), 0.5) ? (-1D) : 1D))))) * ToNum(Add(((V)(1.6)), InvokeC(GV("Math", ref _ic760[295]), "random", ref _mc764[84])))))), ref _ic760[296]);
SetC(ball_99, "vy", ((V)((SEqS(GetC(dv_114, "kind", ref _ic760[297]), "tip") ? 3.2 : 2.2))), ref _ic760[298]);
SetC(ball_99, "st", ((V)("out")), ref _ic760[299]);
Call(settle_137, V.Undef, (false ? V.True : V.False), ((V)("Saved!")), ((V)("#8fe0ff")));
InvokeC(SFX_22, "thud", ref _mc764[85]);
s_802 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic760[300]), GetC(ball_99, "y", ref _ic760[301]), GetC(ball_99, "z", ref _ic760[302]));
Invoke(ctx_39, "burst", s_802.Get(0), s_802.Get(1), ((V)("star")), ((V)(7D)), Lit(ref _sh[70], _ln[70], ((V)(120D)), ((V)(0.4)), fxG_64, ((V)("#ffffff"))));
}
}
while (((!(Truthy(GetC(ball_99, "live", ref _ic760[303]))) && Lt(GetC(ball_99, "fired", ref _ic760[304]), GetLen(GetC(GetC(ball_99, "S", ref _ic760[305]), "ev", ref _ic760[306])))) && LeN(GetI(GetK(GetC(GetC(ball_99, "S", ref _ic760[307]), "ev", ref _ic760[308]), GetC(ball_99, "fired", ref _ic760[309])), 0), tt_793))) {
V e_804 = default;
e_804 = GetI(GetIdx(GetC(GetC(ball_99, "S", ref _ic760[310]), "ev", ref _ic760[311]), IncM(ball_99, "fired", 1D, false)), 1);
if (SEqS(e_804, "goal")) {
SetC(ball_99, "st", ((V)("net")), ref _ic760[312]);
bulge_71 = Lit(ref _sh[71], _ln[71], GetC(ball_99, "x", ref _ic760[313]), GetC(ball_99, "y", ref _ic760[314]), ((V)(1D)), t_749);
InvokeC(SFX_22, "swish", ref _mc764[86]);
Call(settle_137, V.Undef, (true ? V.True : V.False));
} else {
if ((SEqS(e_804, "post") || SEqS(e_804, "bar"))) {
SetC(ball_99, "st", ((V)("out")), ref _ic760[315]);
InvokeC(SFX_22, "clang", ref _mc764[87]);
Call(settle_137, V.Undef, (false ? V.True : V.False), ((V)((SEqS(e_804, "bar") ? "Off the bar!" : "Off the post!"))));
} else {
if ((SEqS(e_804, "wide") || SEqS(e_804, "over"))) {
SetC(ball_99, "st", ((V)("out")), ref _ic760[316]);
Call(settle_137, V.Undef, (false ? V.True : V.False), ((V)((SEqS(e_804, "over") ? "Over the bar!" : "Wide!"))));
} else {
if ((SEqS(e_804, "bounce") && Gt(t_749, quietAt_106))) {
InvokeC(SFX_22, "thud", ref _mc764[88]);
quietAt_106 = Add(t_749, ((V)(150D)));
}
}
}
}
}
} else {
if (Truthy(GetC(ball_99, "live", ref _ic760[317]))) {
double n_805 = 0;
n_805 = 3D;
{
double i_806 = 0;
i_806 = 0D;
while (true) {
if (!((i_806 < n_805))) break;
Call(stepB_120, V.Undef, ball_99, ((V)((ToNum(dt_748) / n_805))), ((V)(0D)), V.Null);
i_806++;
}
}
OpSetC(ball_99, "spin", 0, ((V)((ToNum(dt_748) * 14D))), ref _ic760[318]);
}
}
Call(drawNet_72, V.Undef, t_749);
s_753 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic760[319]), GetC(ball_99, "y", ref _ic760[320]), GetC(ball_99, "z", ref _ic760[321]));
r_754 = (BR_50 * ToNum(s_753.Get(2)));
inG_755 = (GtN(GetC(ball_99, "z", ref _ic760[322]), (GZ_47 - 0.02)) ? V.True : V.False);
front_756 = (LtN(GetC(ball_99, "z", ref _ic760[323]), (KZ_52 - 0.02)) ? V.True : V.False);
if (Truthy(inG_755)) {
if (!SEq(GetC(bG_88, "parentNode", ref _ic760[324]), ballSlotBack_60)) {
InvokeC(ballSlotBack_60, "appendChild", ref _mc764[89], bG_88);
}
} else {
if (!SEq(GetC(bG_88, "parentNode", ref _ic760[325]), ballSlot_63)) {
InvokeC(ballSlot_63, "appendChild", ref _mc764[90], bG_88);
}
}
SetC(GetC(ballL_61, "style", ref _ic760[326]), "zIndex", ((V)((Truthy(front_756) ? 2D : 0D))), ref _ic760[327]);
InvokeC(bG_88, "setAttribute", ref _mc764[92], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, s_753.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_753.Get(1))).S(") scale(").V(InvokeC(((V)((r_754 / 10D))), "toFixed", ref _mc764[91], ((V)(3D)))).S(")").End())));
InvokeC(bRot_89, "setAttribute", ref _mc764[93], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)(((ToNum(GetC(ball_99, "spin", ref _ic760[328])) * 57.3) % 360D))))).S(")").End())));
g0_757 = CallT(P_45, V.Undef, GetC(ball_99, "x", ref _ic760[329]), ((V)(0D)), GetC(ball_99, "z", ref _ic760[330]));
hk_758 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(ball_99, "y", ref _ic760[331])) / 2.5)))), ((V)(0.3)), ((V)(1D)));
InvokeC(bShadow_82, "setAttribute", ref _mc764[94], ((V)("cx")), Call(r2_20, V.Undef, g0_757.Get(0)));
InvokeC(bShadow_82, "setAttribute", ref _mc764[95], ((V)("cy")), Call(r2_20, V.Undef, g0_757.Get(1)));
InvokeC(bShadow_82, "setAttribute", ref _mc764[96], ((V)("rx")), Call(r2_20, V.Undef, ((V)((((BR_50 * ToNum(g0_757.Get(2))) * 1.2) * ToNum(hk_758))))));
InvokeC(bShadow_82, "setAttribute", ref _mc764[97], ((V)("ry")), Call(r2_20, V.Undef, ((V)((((BR_50 * ToNum(g0_757.Get(2))) * 0.35) * ToNum(hk_758))))));
if (Truthy(((GetC(ball_99, "S", ref _ic760[332]) is var _t808 && !Truthy(_t808) ? _t808 : (!(Truthy(inG_755)) ? V.True : V.False)) is var _t809 && !Truthy(_t809) ? _t809 : (((ToNum(t_749) - ToNum(GetC(ball_99, "tl", ref _ic760[333]))) < 1400D) ? V.True : V.False)))) {
PushC(trail_107, ref _mc764[98], Arr(s_753.Get(0), s_753.Get(1), ((V)(r_754)), t_749));
}
trail_107 = InvokeC(trail_107, "filter", ref _mc764[99], Fn((V _arrowThis817, int _argc810, V q_816, V _a813, V _a814, V _a815, V[] _rest811) => {
return (((ToNum(t_749) - ToNum(GetI(q_816, 3))) < 170D) ? V.True : V.False);
}, 1, "", true));
SetC(trailG_62, "innerHTML", ((V)("")), ref _ic760[334]);
if (GtN(GetLen(trail_107), 1D)) {
JsStrBuf d_818 = null;
V rr_819 = default;
d_818 = new JsStrBuf("");
InvokeC(trail_107, "forEach", ref _mc764[100], Fn((V _arrowThis828, int _argc820, V q_826, V i_827, V _a824, V _a825, V[] _rest821) => {
d_818.S((Truthy(i_827) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(q_826, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(q_826, 1)));
return default;
}, 2, "", true));
rr_819 = GetI(GetIdx(trail_107, (ToNum(GetLen(trail_107)) - 1D)), 2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[72], _ln[72], ((V)(d_818.Str)), ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((ToNum(rr_819) * 1.5)))), ((V)("round")), ((V)("round")), ((V)(0.35))), trailG_62);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[73], _ln[73], ((V)(d_818.Str)), ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((ToNum(rr_819) * 0.6)))), ((V)("round")), ((V)(0.6))), trailG_62);
}
if ((string.Equals(phase_96.Str, "after") && (ts_750 > 2700D))) {
shot_95++;
if ((!GetC(ctx_39, "heartsLeft", ref _ic760[335]).IsNullish && LeN(GetC(ctx_39, "heartsLeft", ref _ic760[336]), 0D))) {
V g_829 = default;
phase_96.Set("done");
g_829 = GetLen(InvokeC(res_94, "filter", ref _mc764[101], GV("Boolean", ref _ic760[337])));
InvokeC(ctx_39, "finish", ref _mc764[102], Lit(ref _sh[74], _ln[74], ((V)(JsStrBuf.Begin().V(g_829).S((SEqN(g_829, 1D) ? " goal" : " goals")).S(" vs ").V(kpName_74).End()))));
} else {
Call(resetShot_119, V.Undef);
}
}
return default;
}, 2, "update", false)).V;
Call(resetShot_119, V.Undef);
Call(place_118, V.Undef);
Call(drawNet_72, V.Undef, ((V)(0D)));
return api_139;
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
