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
_mc = NewMC(102);
_sh = new Shape[64];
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
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill" },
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
MC[] _mc783 = _mc;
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
InvokeC(YG_16, "add", ref _mc783[101], NewObj(11).Put("id", ((V)("soccer"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Penalty Kick"))).Put("item", ((V)("Soccer Goal"))).Put("color", ((V)("#5cc2ff"))).Put("icon", ICON_23).Put("stars", Arr(((V)(250D)), ((V)(450D)), ((V)(700D)))).Put("coinK", ((V)(0.06))).Put("hint", ((V)("Pull back to aim \u00b7 the dots show the shot \u00b7 let go to kick"))).Put("how", Arr(((V)("Pull back from anywhere, like a slingshot. Farther = higher (too far flies over the bar); to the side = aim the other way.")), ((V)("The dotted path shows where the ball will go. Let go and your creature runs up and kicks, but the keeper can still save it!")), ((V)("You have 3 hearts: a save or a miss costs one. Corners and top shots score bonus points.")))).Put("make", Fn((V _self32, int _argc33, V ctx_39, V _a36, V _a37, V _a38, V[] _rest34) => {
MC[] _mc445 = _mc;
IC[] _ic433 = _ic;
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
V bG_83 = default;
V bC_84 = default;
V bP_85 = default;
double PULL_86 = 0;
double DT_87 = 0;
double LIFE_88 = 0;
double RUN_89 = 0;
V res_90 = default;
double shot_91 = 0;
JsStrBuf phase_92 = null;
V ph0_93 = default;
V tNow_94 = default;
V ball_95 = default;
V aim_96 = default;
V runFrom_97 = default;
V skill_98 = default;
V outcome_99 = default;
V wind_100 = default;
V shotS_101 = default;
V quietAt_102 = default;
V trail_103 = default;
V kickT_104 = default;
V dropAt_105 = default;
V kx_106 = default;
double kH_107 = 0;
V th_108 = default;
double kx0_109 = 0;
V dv_110 = default;
double kickReact_111 = 0;
V dotsEl_112 = default;
V drawDots_113 = default;
V place_114 = default;
V resetShot_115 = default;
V stepB_116 = default;
V sim_117 = default;
V posAt_118 = default;
V pullOf_119 = default;
V drawPath_120 = default;
double D2R_121 = 0;
double PIV_122 = 0;
double REACH_123 = 0;
V pivOf_124 = default;
V pawOf_125 = default;
V segD_126 = default;
V clear_127 = default;
V reachFor_128 = default;
V plan_129 = default;
V rigPaw_130 = default;
V release_131 = default;
V launch_132 = default;
V settle_133 = default;
V kickKey_134 = default;
V api_135 = default;
if (_self32.IsNullish) _self32 = GlobalV;
drawNet_72 = Fn((V _self136, int _argc137, V t_143, V _a140, V _a141, V _a142, V[] _rest138) => {
MC[] _mc191 = _mc;
IC[] _ic148 = _ic;
double k_144 = 0;
V pt_145 = default;
JsStrBuf d_146 = null;
V fb_147 = default;
if (_self136.IsNullish) _self136 = GlobalV;
SetC(netG_57, "innerHTML", ((V)("")), ref _ic148[5]);
k_144 = ((ToNum(GetC(bulge_71, "a", ref _ic148[6])) * FdLibm.Exp(((-(ToNum(t_143) - ToNum(GetC(bulge_71, "t", ref _ic148[7])))) / 420D))) * (1D + (0.2 * FdLibm.Sin(((ToNum(t_143) - ToNum(GetC(bulge_71, "t", ref _ic148[8]))) / 60D)))));
pt_145 = Fn((V _arrowThis157, int _argc149, V x_155, V y_156, V _a153, V _a154, V[] _rest150) => {
IC[] _ic161 = _ic;
double back_158 = 0;
double d_159 = 0;
double push_160 = 0;
back_158 = (ND_70 * (1D - ((ToNum(y_156) / GH_49) * 0.55)));
d_159 = Hypot((ToNum(x_155) - ToNum(GetC(bulge_71, "x", ref _ic161[9]))), (ToNum(y_156) - ToNum(GetC(bulge_71, "y", ref _ic161[10]))));
push_160 = ((k_144 * FdLibm.Exp((((-d_159) * d_159) / 0.3))) * 0.6);
return Call(P_45, V.Undef, x_155, y_156, ((V)(((GZ_47 + back_158) + push_160))));
return default;
}, 2, "", true);
d_146 = JsStrBuf.Local("");
{
double i_162 = 0;
i_162 = 0D;
while (true) {
if (!((i_162 <= NX_68))) break;
double x_164 = 0;
x_164 = ((-GW_48) + (((2D * GW_48) * i_162) / NX_68));
{
double j_165 = 0;
j_165 = 0D;
while (true) {
if (!((j_165 <= NY_69))) break;
double y_167 = 0;
Tup s_168 = default;
y_167 = ((GH_49 * j_165) / NY_69);
s_168 = CallT(pt_145, V.Undef, ((V)(x_164)), ((V)(y_167)));
d_146.S((NumTruthy(j_165) ? "L" : "M")).V(Call(r2_20, V.Undef, s_168.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_168.Get(1)));
j_165++;
}
}
i_162++;
}
}
{
double j_169 = 0;
j_169 = 0D;
while (true) {
if (!((j_169 <= NY_69))) break;
double y_171 = 0;
y_171 = ((GH_49 * j_169) / NY_69);
{
double i_172 = 0;
i_172 = 0D;
while (true) {
if (!((i_172 <= NX_68))) break;
double x_174 = 0;
Tup s_175 = default;
x_174 = ((-GW_48) + (((2D * GW_48) * i_172) / NX_68));
s_175 = CallT(pt_145, V.Undef, ((V)(x_174)), ((V)(y_171)));
d_146.S((NumTruthy(i_172) ? "L" : "M")).V(Call(r2_20, V.Undef, s_175.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_175.Get(1)));
i_172++;
}
}
j_169++;
}
}
{
double j_176 = 0;
j_176 = 0D;
while (true) {
if (!((j_176 <= NY_69))) break;
double y_178 = 0;
Tup a_179 = default;
Tup b_180 = default;
Tup c_181 = default;
Tup e_182 = default;
y_178 = ((GH_49 * j_176) / NY_69);
a_179 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(y_178)), ((V)(GZ_47)));
b_180 = CallT(pt_145, V.Undef, ((V)((-GW_48))), ((V)(y_178)));
c_181 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(y_178)), ((V)(GZ_47)));
e_182 = CallT(pt_145, V.Undef, ((V)(GW_48)), ((V)(y_178)));
d_146.S("M").V(Call(r2_20, V.Undef, a_179.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_179.Get(1))).S("L").V(Call(r2_20, V.Undef, b_180.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_180.Get(1))).S("M").V(Call(r2_20, V.Undef, c_181.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_181.Get(1))).S("L").V(Call(r2_20, V.Undef, e_182.Get(0))).S(" ").V(Call(r2_20, V.Undef, e_182.Get(1)));
j_176++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[0], _ln[0], ((V)(d_146.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.75))), netG_57);
fb_147 = Arr(Call(P_45, V.Undef, ((V)((-GW_48))), ((V)(0D)), ((V)((GZ_47 + ND_70)))), Call(P_45, V.Undef, ((V)((-GW_48))), ((V)((GH_49 * 0.95))), ((V)((GZ_47 + (ND_70 * 0.48))))), Call(P_45, V.Undef, ((V)(GW_48)), ((V)((GH_49 * 0.95))), ((V)((GZ_47 + (ND_70 * 0.48))))), Call(P_45, V.Undef, ((V)(GW_48)), ((V)(0D)), ((V)((GZ_47 + ND_70)))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(fb_147, "map", ref _mc191[0], Fn((V _arrowThis190, int _argc183, V s_189, V _a186, V _a187, V _a188, V[] _rest184) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(s_189, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(s_189, 1))).End()));
}, 1, "", true)), "join", ref _mc191[1], ((V)("L")))).End())), ((V)("none")), ((V)("#dfe6ee")), ((V)(2.6))), netG_57);
return default;
}, 1, "drawNet", false);
drawDots_113 = Fn((V _self192, int _argc193, V _a195, V _a196, V _a197, V _a198, V[] _rest194) => {
MC[] _mc203 = _mc;
IC[] _ic199 = _ic;
if (_self192.IsNullish) _self192 = GlobalV;
SetC(dotsEl_112, "innerHTML", ((V)("")), ref _ic199[11]);
{
double i_200 = 0;
i_200 = 0D;
while (true) {
if (!((i_200 < 5D))) break;
V s_202 = default;
s_202 = InvokeC(GV("document", ref _ic199[12]), "createElement", ref _mc203[2], ((V)("span")));
SetC(s_202, "textContent", ((V)((GetIdx(res_90, i_200).IsNullish ? "\u25cb" : (Truthy(GetIdx(res_90, i_200)) ? "\u25cf" : "\u2715")))), ref _ic199[13]);
SetC(GetC(s_202, "style", ref _ic199[14]), "color", ((V)((GetIdx(res_90, i_200).IsNullish ? "#b9a8d6" : (Truthy(GetIdx(res_90, i_200)) ? "#2fb24a" : "#e8483c")))), ref _ic199[15]);
InvokeC(dotsEl_112, "appendChild", ref _mc203[3], s_202);
i_200++;
}
}
return default;
}, 0, "drawDots", false);
place_114 = Fn((V _self204, int _argc205, V _a207, V _a208, V _a209, V _a210, V[] _rest206) => {
MC[] _mc213 = _mc;
IC[] _ic214 = _ic;
Tup k_211 = default;
Tup kk_212 = default;
if (_self204.IsNullish) _self204 = GlobalV;
k_211 = CallT(P_45, V.Undef, kx_106, ((V)(0D)), ((V)(KZ_52)));
InvokeC(keeper_75, "set", ref _mc213[4], k_211.Get(0), ((V)((ToNum(k_211.Get(1)) - (kH_107 * ToNum(k_211.Get(2)))))), ((V)((1.15 * ToNum(k_211.Get(2))))));
InvokeC(keeper_75, "rot", ref _mc213[5], th_108, ((V)(50D)), ((V)(55D)));
InvokeC(keeper_75, "depth", ref _mc213[6], ((V)(1D)));
InvokeC(kShadow_80, "setAttribute", ref _mc213[7], ((V)("cx")), Call(r2_20, V.Undef, k_211.Get(0)));
InvokeC(kShadow_80, "setAttribute", ref _mc213[8], ((V)("cy")), Call(r2_20, V.Undef, k_211.Get(1)));
InvokeC(kShadow_80, "setAttribute", ref _mc213[9], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((0.36 * ToNum(k_211.Get(2))) * (1D - (0.35 * Min(1D, kH_107))))))));
kk_212 = CallT(P_45, V.Undef, GetC(kick_76, "wx", ref _ic214[16]), ((V)(0D)), GetC(kick_76, "wz", ref _ic214[17]));
InvokeC(kick_76, "set", ref _mc213[10], kk_212.Get(0), kk_212.Get(1), ((V)((KS_79 * ToNum(kk_212.Get(2))))));
InvokeC(kick_76, "depth", ref _mc213[11], ((V)(3D)));
InvokeC(pShadow_81, "setAttribute", ref _mc213[12], ((V)("cx")), Call(r2_20, V.Undef, kk_212.Get(0)));
InvokeC(pShadow_81, "setAttribute", ref _mc213[13], ((V)("cy")), Call(r2_20, V.Undef, kk_212.Get(1)));
InvokeC(pShadow_81, "setAttribute", ref _mc213[14], ((V)("rx")), Call(r2_20, V.Undef, ((V)((0.24 * ToNum(kk_212.Get(2)))))));
return default;
}, 0, "place", false);
resetShot_115 = Fn((V _self215, int _argc216, V _a218, V _a219, V _a220, V _a221, V[] _rest217) => {
MC[] _mc223 = _mc;
IC[] _ic222 = _ic;
if (_self215.IsNullish) _self215 = GlobalV;
ball_95 = Lit(ref _sh[2], _ln[2], B0_51.Get(0), B0_51.Get(1), B0_51.Get(2), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)("rest")), ((V)(0D)));
SetC(kick_76, "wx", RUN0_77.Get(0), ref _ic222[18]);
SetC(kick_76, "wz", RUN0_77.Get(1), ref _ic222[19]);
kx_106 = ((V)(0D));
kH_107 = 0D;
th_108 = ((V)(0D));
dv_110 = V.Null;
InvokeC(keeper_75, "play", ref _mc223[15], ((V)("idle")));
InvokeC(kick_76, "play", ref _mc223[16], ((V)("idle")));
kickReact_111 = 0D;
phase_92.Set("aim");
outcome_99 = V.Null;
shotS_101 = V.Null;
wind_100 = ((V)(0D));
trail_103 = Arr();
SetC(trailG_62, "innerHTML", ((V)("")), ref _ic222[20]);
skill_98 = ((V)(Min(0.85, (0.3 + (shot_91 * 0.12)))));
InvokeC(ctx_39, "timer", ref _mc223[18], ((V)(ToStrS(GetLen(InvokeC(res_90, "filter", ref _mc223[17], GV("Boolean", ref _ic222[21])))))), ((V)("goal")));
Call(drawDots_113, V.Undef);
return default;
}, 0, "resetShot", false);
stepB_116 = Fn((V _self224, int _argc225, V b_231, V h_232, V t_233, V @out_234, V[] _rest226) => {
MC[] _mc238 = _mc;
IC[] _ic236 = _ic;
V pz_235 = default;
if (_self224.IsNullish) _self224 = GlobalV;
pz_235 = GetC(b_231, "z", ref _ic236[22]);
OpSetC(b_231, "vy", 1, ((V)((G_46 * ToNum(h_232)))), ref _ic236[23]);
OpSetC(b_231, "x", 0, ((V)((ToNum(GetC(b_231, "vx", ref _ic236[24])) * ToNum(h_232)))), ref _ic236[25]);
OpSetC(b_231, "y", 0, ((V)((ToNum(GetC(b_231, "vy", ref _ic236[26])) * ToNum(h_232)))), ref _ic236[27]);
OpSetC(b_231, "z", 0, ((V)((ToNum(GetC(b_231, "vz", ref _ic236[28])) * ToNum(h_232)))), ref _ic236[29]);
if (LtN(GetC(b_231, "y", ref _ic236[30]), BR_50)) {
if (Truthy((@out_234 is var _t237 && !Truthy(_t237) ? _t237 : ((System.Math.Abs(ToNum(GetC(b_231, "vy", ref _ic236[31]))) > 1.2) ? V.True : V.False)))) {
PushC(GetC(@out_234, "ev", ref _ic236[32]), ref _mc238[19], Arr(t_233, ((V)("bounce"))));
}
SetC(b_231, "y", ((V)(BR_50)), ref _ic236[33]);
SetC(b_231, "vy", ((V)((System.Math.Abs(ToNum(GetC(b_231, "vy", ref _ic236[34]))) * 0.45))), ref _ic236[35]);
OpSetC(b_231, "vx", 2, ((V)(0.8)), ref _ic236[36]);
OpSetC(b_231, "vz", 2, ((V)(0.8)), ref _ic236[37]);
}
if (Truthy((((@out_234 is var _t239 && !Truthy(_t239) ? _t239 : (!(Truthy(GetC(@out_234, "tK", ref _ic236[38]))) ? V.True : V.False)) is var _t240 && !Truthy(_t240) ? _t240 : (LtN(pz_235, KZ_52) ? V.True : V.False)) is var _t241 && !Truthy(_t241) ? _t241 : (GeN(GetC(b_231, "z", ref _ic236[39]), KZ_52) ? V.True : V.False)))) {
SetC(@out_234, "tK", t_233, ref _ic236[40]);
SetC(@out_234, "kAt", Arr(GetC(b_231, "x", ref _ic236[41]), GetC(b_231, "y", ref _ic236[42])), ref _ic236[43]);
}
if (((SEqS(GetC(b_231, "st", ref _ic236[44]), "fly") && LtN(pz_235, GZ_47)) && GeN(GetC(b_231, "z", ref _ic236[45]), GZ_47))) {
double ax_242 = 0;
ax_242 = System.Math.Abs(ToNum(GetC(b_231, "x", ref _ic236[46])));
if (Truthy(@out_234)) {
SetC(@out_234, "cross", Arr(GetC(b_231, "x", ref _ic236[47]), GetC(b_231, "y", ref _ic236[48])), ref _ic236[49]);
}
if ((((System.Math.Abs((ax_242 - GW_48)) < (BR_50 + 0.05)) && LtN(GetC(b_231, "y", ref _ic236[50]), (GH_49 + 0.06))) || ((System.Math.Abs((ToNum(GetC(b_231, "y", ref _ic236[51])) - GH_49)) < (BR_50 + 0.05)) && (ax_242 < (GW_48 + 0.06))))) {
SetC(b_231, "vz", ((V)(((-System.Math.Abs(ToNum(GetC(b_231, "vz", ref _ic236[52])))) * 0.5))), ref _ic236[53]);
OpSetC(b_231, "vx", 0, ((V)(((((ax_242 < GW_48) ? (-1D) : 1D) * Sign(ToNum(GetC(b_231, "x", ref _ic236[54])))) * 1.4))), ref _ic236[55]);
SetC(b_231, "st", ((V)("out")), ref _ic236[56]);
if (Truthy(@out_234)) {
PushC(GetC(@out_234, "ev", ref _ic236[58]), ref _mc238[20], Arr(t_233, ((V)(((System.Math.Abs((ToNum(GetC(b_231, "y", ref _ic236[57])) - GH_49)) < 0.2) ? "bar" : "post")))));
SetC(@out_234, "res", ((V)("wood")), ref _ic236[59]);
SetC(@out_234, "tEnd", Add(t_233, ((V)(0.3))), ref _ic236[60]);
}
} else {
if (((ax_242 < GW_48) && LtN(GetC(b_231, "y", ref _ic236[61]), GH_49))) {
SetC(b_231, "st", ((V)("net")), ref _ic236[62]);
if (Truthy(@out_234)) {
PushC(GetC(@out_234, "ev", ref _ic236[63]), ref _mc238[21], Arr(t_233, ((V)("goal"))));
SetC(@out_234, "res", ((V)("goal")), ref _ic236[64]);
SetC(@out_234, "tEnd", Add(t_233, ((V)(0.12))), ref _ic236[65]);
}
} else {
SetC(b_231, "st", ((V)("out")), ref _ic236[66]);
if (Truthy(@out_234)) {
PushC(GetC(@out_234, "ev", ref _ic236[68]), ref _mc238[22], Arr(t_233, ((V)((GeN(GetC(b_231, "y", ref _ic236[67]), GH_49) ? "over" : "wide")))));
SetC(@out_234, "res", ((V)((GeN(GetC(b_231, "y", ref _ic236[69]), GH_49) ? "over" : "wide"))), ref _ic236[70]);
SetC(@out_234, "tEnd", Add(t_233, ((V)(0.22))), ref _ic236[71]);
}
}
}
}
if (SEqS(GetC(b_231, "st", ref _ic236[72]), "net")) {
if (GtN(GetC(b_231, "z", ref _ic236[73]), (GZ_47 + 0.7))) {
SetC(b_231, "z", ((V)((GZ_47 + 0.7))), ref _ic236[74]);
SetC(b_231, "vz", ((V)((-0.3))), ref _ic236[75]);
OpSetC(b_231, "vx", 2, ((V)(0.3)), ref _ic236[76]);
}
if ((System.Math.Abs(ToNum(GetC(b_231, "x", ref _ic236[77]))) > (GW_48 - 0.12))) {
SetC(b_231, "x", ((V)((Sign(ToNum(GetC(b_231, "x", ref _ic236[78]))) * (GW_48 - 0.12)))), ref _ic236[79]);
OpSetC(b_231, "vx", 2, ((V)((-0.3))), ref _ic236[80]);
}
if (GtN(GetC(b_231, "y", ref _ic236[81]), (GH_49 - 0.12))) {
SetC(b_231, "y", ((V)((GH_49 - 0.12))), ref _ic236[82]);
SetC(b_231, "vy", ((V)(((-System.Math.Abs(ToNum(GetC(b_231, "vy", ref _ic236[83])))) * 0.3))), ref _ic236[84]);
}
}
return default;
}, 4, "stepB", false);
sim_117 = Fn((V _self243, int _argc244, V k_250, V a_251, V _a248, V _a249, V[] _rest245) => {
MC[] _mc262 = _mc;
IC[] _ic261 = _ic;
double X_252 = 0;
double Y_253 = 0;
double T_254 = 0;
double dz_255 = 0;
V b_256 = default;
V @out_257 = default;
double n_258 = 0;
if (_self243.IsNullish) _self243 = GlobalV;
X_252 = (ToNum(a_251) * 2.4);
Y_253 = (0.15 + (ToNum(k_250) * 2.35));
T_254 = (0.5 - (0.08 * ToNum(k_250)));
dz_255 = ((GZ_47 + 0.05) - ToNum(B0_51.Get(2)));
b_256 = Lit(ref _sh[3], _ln[3], B0_51.Get(0), B0_51.Get(1), B0_51.Get(2), ((V)(((X_252 - ToNum(B0_51.Get(0))) / T_254))), ((V)((dz_255 / T_254))), ((V)((((Y_253 - ToNum(B0_51.Get(1))) + (((0.5 * G_46) * T_254) * T_254)) / T_254))), ((V)("fly")));
@out_257 = Lit(ref _sh[4], _ln[4], Arr(), Arr(), k_250, a_251, V.Null, V.Null, ((V)(1.3)), ((V)(0D)), V.Null);
n_258 = Round((LIFE_88 / DT_87));
{
double i_259 = 0;
i_259 = 0D;
while (true) {
if (!((i_259 <= n_258))) break;
PushC(GetC(@out_257, "pos", ref _ic261[88]), ref _mc262[23], Arr(GetC(b_256, "x", ref _ic261[85]), GetC(b_256, "y", ref _ic261[86]), GetC(b_256, "z", ref _ic261[87])));
Call(stepB_116, V.Undef, b_256, ((V)(DT_87)), ((V)((i_259 * DT_87))), @out_257);
i_259++;
}
}
return @out_257;
return default;
}, 2, "sim", false);
pullOf_119 = Fn((V _self263, int _argc264, V d_270, V _a267, V _a268, V _a269, V[] _rest265) => {
IC[] _ic272 = _ic;
double len_271 = 0;
if (_self263.IsNullish) _self263 = GlobalV;
len_271 = Hypot(ToNum(GetC(d_270, "x", ref _ic272[89])), ToNum(GetC(d_270, "y", ref _ic272[90])));
if ((LtN(GetC(d_270, "y", ref _ic272[91]), 6D) || (len_271 < 16D))) {
return V.Null;
}
return Lit(ref _sh[5], _ln[5], Call(cl_18, V.Undef, ((V)(((len_271 - 16D) / PULL_86))), ((V)(0D)), ((V)(1D))), Call(cl_18, V.Undef, ((V)((((-ToNum(GetC(d_270, "x", ref _ic272[92]))) / Max(60D, ToNum(GetC(d_270, "y", ref _ic272[93])))) * 0.9))), ((V)((-1.2))), ((V)(1.2))));
return default;
}, 1, "pullOf", false);
drawPath_120 = Fn((V _self273, int _argc274, V S1_280, V _a277, V _a278, V _a279, V[] _rest275) => {
IC[] _ic281 = _ic;
if (_self273.IsNullish) _self273 = GlobalV;
SetC(pathG_66, "innerHTML", ((V)("")), ref _ic281[94]);
SetC(bandG_67, "innerHTML", ((V)("")), ref _ic281[95]);
if (!(Truthy(aim_96))) {
return default;
}
if (Truthy(S1_280)) {
V lx_282 = default;
V ly_283 = default;
lx_282 = ((V)((-1000000000D)));
ly_283 = ((V)(0D));
{
double t_284 = 0;
t_284 = 0.02;
while (true) {
if (!(Le(((V)(t_284)), GetC(S1_280, "tEnd", ref _ic281[96])))) break;
Tup p_286 = default;
Tup s_287 = default;
V r_288 = default;
p_286 = CallT(posAt_118, V.Undef, S1_280, ((V)(t_284)));
s_287 = CallT(P_45, V.Undef, p_286.Get(0), p_286.Get(1), p_286.Get(2));
if ((Hypot((ToNum(s_287.Get(0)) - ToNum(lx_282)), (ToNum(s_287.Get(1)) - ToNum(ly_283))) < 11D)) {
goto _cont285;
}
lx_282 = s_287.Get(0);
ly_283 = s_287.Get(1);
r_288 = Call(cl_18, V.Undef, ((V)(((3.4 * ToNum(s_287.Get(2))) / 150D))), ((V)(1.8)), ((V)(3.6)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[6], _ln[6], Call(r2_20, V.Undef, s_287.Get(0)), Call(r2_20, V.Undef, s_287.Get(1)), Call(r2_20, V.Undef, Add(r_288, ((V)(1.1)))), ((V)("#1e1430")), ((V)(0.3))), pathG_66);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[7], _ln[7], Call(r2_20, V.Undef, s_287.Get(0)), Call(r2_20, V.Undef, s_287.Get(1)), Call(r2_20, V.Undef, r_288), ((V)("#ffffff"))), pathG_66);
_cont285: ;
t_284 = (t_284 + (1D / 240D));
}
}
if (Truthy(GetC(S1_280, "cross", ref _ic281[97]))) {
Tup c_289 = default;
double r_290 = 0;
c_289 = CallT(P_45, V.Undef, GetI(GetC(S1_280, "cross", ref _ic281[98]), 0), GetI(GetC(S1_280, "cross", ref _ic281[99]), 1), ((V)(GZ_47)));
r_290 = ((BR_50 * ToNum(c_289.Get(2))) + 3D);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[8], _ln[8], Call(r2_20, V.Undef, c_289.Get(0)), Call(r2_20, V.Undef, c_289.Get(1)), Call(r2_20, V.Undef, ((V)((r_290 + 1.2)))), ((V)("none")), ((V)("#1e1430")), ((V)(3.6)), ((V)(0.25))), pathG_66);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[9], _ln[9], Call(r2_20, V.Undef, c_289.Get(0)), Call(r2_20, V.Undef, c_289.Get(1)), Call(r2_20, V.Undef, ((V)(r_290))), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), pathG_66);
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(aim_96, "x0", ref _ic281[100]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_96, "y0", ref _ic281[101]))).S("L").V(Call(r2_20, V.Undef, GetC(aim_96, "x", ref _ic281[102]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_96, "y", ref _ic281[103]))).End())), ((V)("#ffffff")), ((V)(3D)), ((V)("2 6")), ((V)("round")), ((V)(0.8))), bandG_67);
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[11], _ln[11], Call(r2_20, V.Undef, GetC(aim_96, "x0", ref _ic281[104])), Call(r2_20, V.Undef, GetC(aim_96, "y0", ref _ic281[105])), ((V)(6D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)((Truthy(S1_280) ? 0.85 : 0.6)))), bandG_67);
if (Truthy(S1_280)) {
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[12], _ln[12], Call(r2_20, V.Undef, GetC(aim_96, "x", ref _ic281[106])), Call(r2_20, V.Undef, GetC(aim_96, "y", ref _ic281[107])), ((V)(9D)), ((V)("#5cc2ff")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), bandG_67);
}
return default;
}, 1, "drawPath", false);
segD_126 = Fn((V _self291, int _argc292, V p_298, V a_299, V b_300, V _a297, V[] _rest293) => {
double vx_301 = 0;
double vy_302 = 0;
V u_303 = default;
if (_self291.IsNullish) _self291 = GlobalV;
vx_301 = (ToNum(GetI(b_300, 0)) - ToNum(GetI(a_299, 0)));
vy_302 = (ToNum(GetI(b_300, 1)) - ToNum(GetI(a_299, 1)));
u_303 = Call(cl_18, V.Undef, ((V)(((((ToNum(GetI(p_298, 0)) - ToNum(GetI(a_299, 0))) * vx_301) + ((ToNum(GetI(p_298, 1)) - ToNum(GetI(a_299, 1))) * vy_302)) / ((vx_301 * vx_301) + (vy_302 * vy_302))))), ((V)(0D)), ((V)(1D)));
return ((V)(Hypot(((ToNum(GetI(p_298, 0)) - ToNum(GetI(a_299, 0))) - (vx_301 * ToNum(u_303))), ((ToNum(GetI(p_298, 1)) - ToNum(GetI(a_299, 1))) - (vy_302 * ToNum(u_303))))));
return default;
}, 3, "segD", false);
clear_127 = Fn((V _self304, int _argc305, V bp_311, V x_312, V h_313, V t_314, V[] _rest306) => {
V pv_316 = default;
Tup u_317 = default;
V a_318 = default;
V b_319 = default;
V s_315 = default;
if (_self304.IsNullish) _self304 = GlobalV;
s_315 = (_argc305 > 4 ? _rest306[0] : V.Undef);
pv_316 = Call(pivOf_124, V.Undef, x_312, h_313);
u_317 = new Tup(((V)(FdLibm.Sin((ToNum(t_314) * D2R_121)))), ((V)(FdLibm.Cos((ToNum(t_314) * D2R_121)))));
a_318 = Arr(((V)((ToNum(GetI(pv_316, 0)) - (ToNum(u_317.Get(0)) * PIV_122)))), ((V)((ToNum(GetI(pv_316, 1)) - (ToNum(u_317.Get(1)) * PIV_122)))));
b_319 = Arr(Add(GetI(pv_316, 0), ((V)((ToNum(u_317.Get(0)) * 0.62)))), Add(GetI(pv_316, 1), ((V)((ToNum(u_317.Get(1)) * 0.62)))));
return ((V)((Min((ToNum(Call(segD_126, V.Undef, bp_311, a_318, b_319)) - 0.4), (Truthy(s_315) ? (Hypot((ToNum(GetI(bp_311, 0)) - ToNum(CallT(pawOf_125, V.Undef, pv_316, s_315, t_314).Get(0))), (ToNum(GetI(bp_311, 1)) - ToNum(CallT(pawOf_125, V.Undef, pv_316, s_315, t_314).Get(1)))) - 0.12) : 9D)) - BR_50)));
return default;
}, 5, "clear", false);
reachFor_128 = FnTup((V _self320, int _argc321, V bp_327, V s_328, V _a325, V _a326, V[] _rest322) => {
double pvy_329 = 0;
V dy_330 = default;
double dx_331 = 0;
Tup pv_332 = default;
double t_333 = 0;
double h_334 = 0;
if (_self320.IsNullish) _self320 = GlobalV;
pvy_329 = Max(PIV_122, ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_327, 1)) - 0.3))), ((V)(PIV_122)), ((V)(1.3)))));
dy_330 = Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_327, 1)) - pvy_329))), ((V)((-0.6))), ((V)(REACH_123)));
dx_331 = (ToNum(s_328) * System.Math.Sqrt(((REACH_123 * REACH_123) - (ToNum(dy_330) * ToNum(dy_330)))));
pv_332 = new Tup(((V)((ToNum(GetI(bp_327, 0)) - dx_331))), ((V)(pvy_329)));
t_333 = (FdLibm.Atan2(dx_331, ToNum(dy_330)) / D2R_121);
h_334 = (ToNum(pv_332.Get(1)) - PIV_122);
if ((((System.Math.Abs(t_333) > 105D) || (h_334 > 0.9)) || (System.Math.Abs((ToNum(pv_332.Get(0)) - kx0_109)) > 1.5))) {
return Tup.Of(V.Null);
}
return new Tup(pv_332.Get(0), ((V)(Max(0D, h_334))), ((V)(t_333)));
return default;
}, 2, "reachFor", false);
plan_129 = Fn((V _self335, int _argc336, V S1_342, V _a339, V _a340, V _a341, V[] _rest337) => {
MC[] _mc353 = _mc;
IC[] _ic350 = _ic;
V tK_343 = default;
V bp_344 = default;
V onT_345 = default;
double side_346 = 0;
double corner_347 = 0;
V read_348 = default;
V p_349 = default;
if (_self335.IsNullish) _self335 = GlobalV;
tK_343 = (GetC(S1_342, "tK", ref _ic350[108]) is var _t351 && Truthy(_t351) ? _t351 : ((V)(0.7)));
bp_344 = (GetC(S1_342, "kAt", ref _ic350[109]) is var _t352 && Truthy(_t352) ? _t352 : Arr(((V)((ToNum(GetC(S1_342, "a", ref _ic350[110])) * 2.2))), ((V)(0.8))));
onT_345 = (SEqS(GetC(S1_342, "res", ref _ic350[111]), "goal") ? V.True : V.False);
side_346 = ((System.Math.Abs((ToNum(GetI(bp_344, 0)) - kx0_109)) < 0.32) ? 0D : Sign((ToNum(GetI(bp_344, 0)) - kx0_109)));
corner_347 = ((ToNum(Call(cl_18, V.Undef, ((V)(((System.Math.Abs(ToNum(GetI(bp_344, 0))) - 0.9) / 0.9))), ((V)(0D)), ((V)(1D)))) * 0.5) + (ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(GetI(bp_344, 1)) - 1.1) / 0.6))), ((V)(0D)), ((V)(1D)))) * 0.35));
read_348 = (Lt(InvokeC(GV("Math", ref _ic350[112]), "random", ref _mc353[24]), skill_98) ? V.True : V.False);
p_349 = V.Null;
if (Truthy((read_348 is var _t354 && !Truthy(_t354) ? _t354 : ((V)(side_346))))) {
V r_355 = default;
r_355 = Call(reachFor_128, V.Undef, bp_344, ((V)(side_346)));
if (Truthy((r_355 is var _t356 && !Truthy(_t356) ? _t356 : (GtN(InvokeC(GV("Math", ref _ic350[113]), "random", ref _mc353[25]), corner_347) ? V.True : V.False)))) {
p_349 = Lit(ref _sh[13], _ln[13], ((V)("save")), ((V)(side_346)), GetI(r_355, 0), GetI(r_355, 1), GetI(r_355, 2));
} else {
V r2__357 = default;
r2__357 = ((r_355 is var _t358 && Truthy(_t358) ? _t358 : Call(reachFor_128, V.Undef, Arr(((V)(((kx0_109 + (side_346 * 1.45)) + ((side_346 * REACH_123) * 0.8)))), Call(cl_18, V.Undef, GetI(bp_344, 1), ((V)(0.3)), ((V)(1.6)))), ((V)(side_346)))) is var _t359 && Truthy(_t359) ? _t359 : Arr(((V)((kx0_109 + (side_346 * 1.1)))), ((V)(0.25)), ((V)((side_346 * 70D)))));
p_349 = Lit(ref _sh[14], _ln[14], ((V)("beaten")), ((V)(side_346)), ((V)((ToNum(GetI(r2__357, 0)) - (side_346 * 0.4)))), GetI(r2__357, 1), GetI(r2__357, 2));
}
} else {
if (Truthy((read_348 is var _t360 && Truthy(_t360) ? _t360 : (LtN(InvokeC(GV("Math", ref _ic350[114]), "random", ref _mc353[26]), 0.3) ? V.True : V.False)))) {
p_349 = Lit(ref _sh[15], _ln[15], ((V)("stay")), ((V)(0D)), ((V)((kx0_109 + ((ToNum(GetI(bp_344, 0)) - kx0_109) * 0.3)))), Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_344, 1)) - 0.9))), ((V)(0.05)), ((V)(0.55))), ((V)(0D)));
} else {
double s_361 = 0;
s_361 = (LtN(InvokeC(GV("Math", ref _ic350[115]), "random", ref _mc353[27]), 0.5) ? (-1D) : 1D);
p_349 = Lit(ref _sh[16], _ln[16], ((V)("guess")), ((V)(s_361)), ((V)((kx0_109 + (s_361 * 0.9)))), ((V)(0.25)), ((V)((s_361 * 68D))));
}
}
if (!SEqS(GetC(p_349, "kind", ref _ic350[116]), "save")) {
V c_362 = default;
double n_363 = 0;
c_362 = Call(clear_127, V.Undef, bp_344, GetC(p_349, "x", ref _ic350[117]), GetC(p_349, "h", ref _ic350[118]), GetC(p_349, "t", ref _ic350[119]), GetC(p_349, "s", ref _ic350[120]));
n_363 = 0D;
if (SEqS(GetC(p_349, "kind", ref _ic350[121]), "beaten")) {
while ((LtN(c_362, 0.12) && (n_363++ < 12D))) {
OpSetC(p_349, "x", 1, ((V)((ToNum(GetC(p_349, "s", ref _ic350[122])) * 0.08))), ref _ic350[123]);
c_362 = Call(clear_127, V.Undef, bp_344, GetC(p_349, "x", ref _ic350[124]), GetC(p_349, "h", ref _ic350[125]), GetC(p_349, "t", ref _ic350[126]), GetC(p_349, "s", ref _ic350[127]));
}
} else {
if (LtN(c_362, 0.05)) {
SetC(p_349, "kind", ((V)("block")), ref _ic350[128]);
}
}
}
if ((!(Truthy(onT_345)) && SEqS(GetC(p_349, "kind", ref _ic350[129]), "save"))) {
SetC(p_349, "kind", ((V)("tip")), ref _ic350[130]);
}
SetC(p_349, "tK", tK_343, ref _ic350[131]);
SetC(p_349, "bp", bp_344, ref _ic350[132]);
SetC(p_349, "dur", Call(cl_18, V.Undef, ((V)((ToNum(tK_343) * 0.62))), ((V)(0.2)), ((V)(0.32))), ref _ic350[133]);
SetC(p_349, "t0", ((V)(Max(0.03, ((ToNum(tK_343) - ToNum(GetC(p_349, "dur", ref _ic350[134]))) - (SEqS(GetC(p_349, "kind", ref _ic350[135]), "guess") ? 0.04 : 0D))))), ref _ic350[136]);
return p_349;
return default;
}, 1, "plan", false);
rigPaw_130 = FnTup((V _self364, int _argc365, V s_371, V _a368, V _a369, V _a370, V[] _rest366) => {
IC[] _ic382 = _ic;
V I_372 = default;
V w_373 = default;
V sz_374 = default;
double left_375 = 0;
double top_376 = 0;
Tup q_377 = default;
Tup o_378 = default;
double r_379 = 0;
double dx_380 = 0;
double dy_381 = 0;
if (_self364.IsNullish) _self364 = GlobalV;
I_372 = GetC(keeper_75, "I", ref _ic382[137]);
w_373 = ((I_372 is var _t383 && !Truthy(_t383) ? _t383 : GetC(I_372, "W", ref _ic382[138])) is var _t384 && !Truthy(_t384) ? _t384 : (LtN(s_371, 0D) ? GetC(GetC(I_372, "W", ref _ic382[139]), "pawL", ref _ic382[140]) : (GtN(s_371, 0D) ? GetC(GetC(I_372, "W", ref _ic382[141]), "pawR", ref _ic382[142]) : V.Null)));
sz_374 = GetC(keeper_75, "size", ref _ic382[143]);
left_375 = (ToNum(GetC(keeper_75, "x", ref _ic382[144])) - (ToNum(sz_374) / 2D));
top_376 = (ToNum(GetC(keeper_75, "y", ref _ic382[145])) - (ToNum(sz_374) * 0.93));
q_377 = (Truthy((w_373 is var _t385 && !Truthy(_t385) ? _t385 : (IsFiniteV(GetI(w_373, 0)) ? V.True : V.False))) ? new Tup(((V)((left_375 + ((ToNum(GetI(w_373, 0)) / 100D) * ToNum(sz_374))))), ((V)((top_376 + ((ToNum(GetI(w_373, 1)) / 100D) * ToNum(sz_374)))))) : new Tup(((V)((left_375 + (ToNum(sz_374) * 0.5)))), ((V)((top_376 + (ToNum(sz_374) * 0.55))))));
o_378 = new Tup(((V)((left_375 + (ToNum(sz_374) * 0.5)))), ((V)((top_376 + (ToNum(sz_374) * 0.55)))));
r_379 = (ToNum(th_108) * D2R_121);
dx_380 = (ToNum(q_377.Get(0)) - ToNum(o_378.Get(0)));
dy_381 = (ToNum(q_377.Get(1)) - ToNum(o_378.Get(1)));
return CallT(toW_54, V.Undef, ((V)((ToNum(Add(o_378.Get(0), ((V)((dx_380 * FdLibm.Cos(r_379)))))) - (dy_381 * FdLibm.Sin(r_379))))), Add(Add(o_378.Get(1), ((V)((dx_380 * FdLibm.Sin(r_379))))), ((V)((dy_381 * FdLibm.Cos(r_379))))), ((V)(KZ_52)));
return default;
}, 1, "rigPaw", false);
release_131 = Fn((V _self386, int _argc387, V k_393, V a_394, V S0_395, V _a392, V[] _rest388) => {
MC[] _mc399 = _mc;
IC[] _ic396 = _ic;
if (_self386.IsNullish) _self386 = GlobalV;
if (!string.Equals(phase_92.Str, "aim")) {
return default;
}
shotS_101 = (Truthy(((S0_395 is var _t397 && !Truthy(_t397) ? _t397 : (SEq(GetC(S0_395, "k", ref _ic396[146]), k_393) ? V.True : V.False)) is var _t398 && !Truthy(_t398) ? _t398 : (SEq(GetC(S0_395, "a", ref _ic396[147]), a_394) ? V.True : V.False))) ? S0_395 : Call(sim_117, V.Undef, k_393, a_394));
aim_96 = V.Null;
Call(drawPath_120, V.Undef, V.Null);
phase_92.Set("run");
ph0_93 = tNow_94;
runFrom_97 = Arr(GetC(kick_76, "wx", ref _ic396[148]), GetC(kick_76, "wz", ref _ic396[149]));
InvokeC(SFX_22, "tap", ref _mc399[28]);
return default;
}, 3, "release", false);
launch_132 = Fn((V _self400, int _argc401, V _a403, V _a404, V _a405, V _a406, V[] _rest402) => {
MC[] _mc409 = _mc;
IC[] _ic408 = _ic;
Tup s_407 = default;
if (_self400.IsNullish) _self400 = GlobalV;
SetC(ball_95, "st", ((V)("fly")), ref _ic408[150]);
SetC(ball_95, "S", shotS_101, ref _ic408[151]);
SetC(ball_95, "tl", tNow_94, ref _ic408[152]);
SetC(ball_95, "fired", ((V)(0D)), ref _ic408[153]);
SetC(ball_95, "live", ((V)(0D)), ref _ic408[154]);
SetC(ball_95, "snap", V.Null, ref _ic408[155]);
kickT_104 = tNow_94;
InvokeC(SFX_22, "thud", ref _mc409[29]);
Call(GV("setTimeout", ref _ic408[158]), V.Undef, GetC(SFX_22, "whoosh", ref _ic408[157]), ((V)(40D)));
s_407 = CallT(P_45, V.Undef, GetC(ball_95, "x", ref _ic408[159]), GetC(ball_95, "y", ref _ic408[160]), GetC(ball_95, "z", ref _ic408[161]));
Invoke(ctx_39, "burst", s_407.Get(0), Add(s_407.Get(1), ((V)(4D))), ((V)("dust")), ((V)(7D)), Lit(ref _sh[17], _ln[17], ((V)(70D)), ((V)(0.6)), fxG_64));
Invoke(ctx_39, "burst", s_407.Get(0), s_407.Get(1), ((V)("star")), ((V)(6D)), Lit(ref _sh[18], _ln[18], ((V)(150D)), ((V)(0.45)), fxG_64, ((V)("#fff6c8"))));
dv_110 = Call(plan_129, V.Undef, shotS_101);
SetC(dv_110, "at", tNow_94, ref _ic408[162]);
SetC(dv_110, "from", Arr(kx_106, ((V)(kH_107)), th_108), ref _ic408[163]);
phase_92.Set("fly");
return default;
}, 0, "launch", false);
settle_133 = Fn((V _self410, int _argc411, V goal_417, V txt_418, V col_419, V _a416, V[] _rest412) => {
MC[] _mc421 = _mc;
IC[] _ic420 = _ic;
if (_self410.IsNullish) _self410 = GlobalV;
if (Truthy(outcome_99)) {
return default;
}
outcome_99 = ((V)((Truthy(goal_417) ? "goal" : "miss")));
SetIdx(res_90, shot_91, ((V)((Truthy(goal_417) ? 1D : 0D))));
Call(drawDots_113, V.Undef);
phase_92.Set("after");
ph0_93 = tNow_94;
InvokeC(ctx_39, "timer", ref _mc421[31], ((V)(ToStrS(GetLen(InvokeC(res_90, "filter", ref _mc421[30], GV("Boolean", ref _ic420[164])))))), ((V)("goal")));
if (!(Truthy(goal_417))) {
InvokeC(ctx_39, "hearts", ref _mc421[32], ((V)(Max(0D, (ToNum((GetC(ctx_39, "heartsLeft", ref _ic420[166]).IsNullish ? ((V)(3D)) : GetC(ctx_39, "heartsLeft", ref _ic420[165]))) - 1D)))));
}
if (Truthy(goal_417)) {
double pts_422 = 0;
V corner_423 = default;
V top_424 = default;
Tup g_425 = default;
pts_422 = 100D;
corner_423 = ((System.Math.Abs(ToNum(GetC(ball_95, "x", ref _ic420[167]))) > 1.2) ? V.True : V.False);
top_424 = (GtN(GetC(ball_95, "y", ref _ic420[168]), 1.25) ? V.True : V.False);
if (Truthy(corner_423)) {
pts_422 = (pts_422 + 50D);
}
if (Truthy(top_424)) {
pts_422 = (pts_422 + 50D);
}
g_425 = CallT(P_45, V.Undef, GetC(ball_95, "x", ref _ic420[169]), GetC(ball_95, "y", ref _ic420[170]), ((V)(GZ_47)));
Invoke(ctx_39, "add", ((V)(pts_422)), ((V)((ToNum(W_42) / 2D))), ((V)((ToNum(H_43) * 0.42))), ((V)(JsStrBuf.Begin().S((Truthy((corner_423 is var _t426 && !Truthy(_t426) ? _t426 : top_424)) ? "Top corner! " : (Truthy(corner_423) ? "Corner! " : (Truthy(top_424) ? "Top shelf! " : "Goal! ")))).S("+").N(pts_422).End())), ((V)("#ffe36e")));
Invoke(ctx_39, "burst", g_425.Get(0), g_425.Get(1), ((V)("confetti")), ((V)(22D)), Lit(ref _sh[19], _ln[19], ((V)(170D)), fxG_64));
InvokeC(SFX_22, "score", ref _mc421[33]);
InvokeC(kick_76, "play", ref _mc421[34], ((V)("idle")));
InvokeC(keeper_75, "play", ref _mc421[35], ((V)("surprised")));
} else {
Invoke(ctx_39, "toast", txt_418, ((V)((ToNum(W_42) / 2D))), ((V)((ToNum(H_43) * 0.42))), (col_419 is var _t427 && Truthy(_t427) ? _t427 : ((V)("#ffffff"))), (true ? V.True : V.False));
InvokeC(SFX_22, "miss", ref _mc421[36]);
if (SEqS(txt_418, "Saved!")) {
InvokeC(keeper_75, "play", ref _mc421[37], ((V)("happy")));
}
InvokeC(kick_76, "play", ref _mc421[38], ((V)("idle")));
}
return default;
}, 3, "settle", false);
{ V _t428 = ctx_39;
if (_t428.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t428));
{ V _t429 = Get(_t428, "bg");
bg_40 = _t429; }
{ V _t430 = Get(_t428, "fg");
fg_41 = _t430; }
{ V _t431 = Get(_t428, "W");
W_42 = _t431; }
{ V _t432 = Get(_t428, "H");
H_43 = _t432; } }
CAM_44 = Arr(((V)(4D)), ((V)(0.984)), ((V)(144D)), ((V)(198D)));
P_45 = InvokeSpread(YG_16, "cam", new ArrBuilder().Spread(CAM_44).V);
G_46 = 9.8;
GZ_47 = 7D;
GW_48 = 1.9;
GH_49 = 1.9;
BR_50 = 0.11;
B0_51 = new Tup(((V)(0D)), ((V)(BR_50)), ((V)(1D)));
KZ_52 = (GZ_47 - 0.45);
SM_53 = GetC(YG_16, "SM", ref _ic433[171]);
toW_54 = FnTup((V _arrowThis443, int _argc434, V sx_440, V sy_441, V z_442, V _a439, V[] _rest435) => {
double k_444 = 0;
k_444 = ((ToNum(GetI(CAM_44, 0)) / ToNum(Add(GetI(CAM_44, 0), z_442))) * ToNum(GetI(CAM_44, 3)));
return new Tup(((V)(((ToNum(sx_440) - (ToNum(W_42) / 2D)) / k_444))), ((V)((ToNum(GetI(CAM_44, 1)) - ((ToNum(sy_441) - ToNum(GetI(CAM_44, 2))) / k_444)))));
return default;
}, 3, "", true);
InvokeC(YG_16, "yard", ref _mc445[39], bg_40, Lit(ref _sh[20], _ln[20], GetI(CAM_44, 2)));
line_55 = Fn((V _arrowThis456, int _argc446, V pts_452, V w_453, V p_454, V op_455, V[] _rest447) => {
MC[] _mc466 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[21], _ln[21], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_452, "map", ref _mc466[40], Fn((V _arrowThis464, int _argc457, V q_463, V _a460, V _a461, V _a462, V[] _rest458) => {
Tup s_465 = default;
s_465 = CallT(P_45, V.Undef, GetI(q_463, 0), ((V)(0D)), GetI(q_463, 1));
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_465.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_465.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc466[41], ((V)("L")))).End())), ((V)("none")), ((V)("#ffffff")), (w_453 is var _t467 && Truthy(_t467) ? _t467 : ((V)(2.5))), (op_455 is var _t468 && Truthy(_t468) ? _t468 : ((V)(0.9))), ((V)("round"))), (p_454 is var _t469 && Truthy(_t469) ? _t469 : bg_40));
}, 4, "", true);
{
double i_470 = 0;
i_470 = 0D;
while (true) {
if (!((i_470 < 9D))) break;
double z0_472 = 0;
V a_473 = default;
V b_474 = default;
V c_475 = default;
V d_476 = default;
z0_472 = ((-1.2) + (i_470 * 1.1));
a_473 = Call(P_45, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)(z0_472)));
b_474 = Call(P_45, V.Undef, ((V)(14D)), ((V)(0D)), ((V)(z0_472)));
c_475 = Call(P_45, V.Undef, ((V)(14D)), ((V)(0D)), ((V)((z0_472 + 0.55))));
d_476 = Call(P_45, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)((z0_472 + 0.55))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[22], _ln[22], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_473, b_474, c_475, d_476), "map", ref _mc445[42], Fn((V _arrowThis484, int _argc477, V s_483, V _a480, V _a481, V _a482, V[] _rest478) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(s_483, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(s_483, 1))).End()));
}, 1, "", true)), "join", ref _mc445[43], ((V)("L")))).S("Z").End())), ((V)("#ffffff")), ((V)(0.07))), bg_40);
i_470++;
}
}
Call(line_55, V.Undef, Arr(Arr(((V)((-6D))), ((V)(GZ_47))), Arr(((V)(6D)), ((V)(GZ_47)))));
Call(line_55, V.Undef, Arr(Arr(((V)((-3.1))), ((V)(GZ_47))), Arr(((V)((-3.1))), ((V)((GZ_47 - 2.2)))), Arr(((V)(3.1)), ((V)((GZ_47 - 2.2)))), Arr(((V)(3.1)), ((V)(GZ_47)))));
Call(line_55, V.Undef, Arr(Arr(((V)((-2.4))), ((V)(GZ_47))), Arr(((V)((-2.4))), ((V)((GZ_47 - 0.8)))), Arr(((V)(2.4)), ((V)((GZ_47 - 0.8)))), Arr(((V)(2.4)), ((V)(GZ_47)))), ((V)(2D)), bg_40, ((V)(0.7)));
Call(line_55, V.Undef, Arr(Arr(((V)((-5.2))), ((V)(GZ_47))), Arr(((V)((-5.2))), ((V)((-1.2))))), ((V)(2D)), bg_40, ((V)(0.5)));
Call(line_55, V.Undef, Arr(Arr(((V)(5.2)), ((V)(GZ_47))), Arr(((V)(5.2)), ((V)((-1.2))))), ((V)(2D)), bg_40, ((V)(0.5)));
{
JsStrBuf d_485 = null;
d_485 = JsStrBuf.Local("");
{
double i_486 = 0;
i_486 = 0D;
while (true) {
if (!((i_486 <= 18D))) break;
double a_488 = 0;
Tup s_489 = default;
a_488 = ((System.Math.PI * i_486) / 18D);
s_489 = CallT(P_45, V.Undef, ((V)((FdLibm.Cos(a_488) * 1.1))), ((V)(0D)), ((V)(((GZ_47 - 2.2) - (FdLibm.Sin(a_488) * 0.7)))));
d_485.S((NumTruthy(i_486) ? "L" : "M")).V(Call(r2_20, V.Undef, s_489.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_489.Get(1)));
i_486++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[23], _ln[23], ((V)(d_485.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(2.2)), ((V)(0.8))), bg_40);
}
spot_56 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(0D)), B0_51.Get(2));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[24], _ln[24], spot_56.Get(0), spot_56.Get(1), ((V)(9D)), ((V)(2.6)), ((V)("#ffffff")), ((V)(0.9))), bg_40);
netG_57 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
shG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
postG_59 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_41);
ballSlotBack_60 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
ballL_61 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[25], _ln[25], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_42).S(" ").V(H_43).End())), ((V)("yg-layer")), ((V)("none")), ((V)("pointer-events:none;z-index:2"))), GetC(fg_41, "parentNode", ref _ic433[172]));
trailG_62 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
ballSlot_63 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
fxG_64 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
aimL_65 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[26], _ln[26], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_42).S(" ").V(H_43).End())), ((V)("yg-layer")), ((V)("none")), ((V)("pointer-events:none;z-index:4"))), GetC(fg_41, "parentNode", ref _ic433[173]));
pathG_66 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, aimL_65);
bandG_67 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, aimL_65);
NX_68 = 18D;
NY_69 = 9D;
ND_70 = 1.1;
bulge_71 = Lit(ref _sh[27], _ln[27], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-9D))));
{
Tup a_490 = default;
Tup b_491 = default;
Tup c_492 = default;
Tup d_493 = default;
double w_494 = 0;
V pth_495 = default;
a_490 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(0D)), ((V)(GZ_47)));
b_491 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(GH_49)), ((V)(GZ_47)));
c_492 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(GH_49)), ((V)(GZ_47)));
d_493 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(0D)), ((V)(GZ_47)));
w_494 = (0.08 * ToNum(a_490.Get(2)));
pth_495 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_490.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_490.Get(1))).S("L").V(Call(r2_20, V.Undef, b_491.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_491.Get(1))).S("L").V(Call(r2_20, V.Undef, c_492.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_492.Get(1))).S("L").V(Call(r2_20, V.Undef, d_493.Get(0))).S(" ").V(Call(r2_20, V.Undef, d_493.Get(1))).End()));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[28], _ln[28], pth_495, ((V)("none")), ((V)("#c9d2dc")), Call(r2_20, V.Undef, ((V)((w_494 + 1.6)))), ((V)("round"))), postG_59);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[29], _ln[29], pth_495, ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)(w_494))), ((V)("round"))), postG_59);
}
kp_73 = InvokeC(ctx_39, "opponent", ref _mc445[44]);
kpName_74 = InvokeC(ctx_39, "nameOf", ref _mc445[45], kp_73);
keeper_75 = InvokeC(ctx_39, "creature", ref _mc445[46], kp_73, Lit(ref _sh[30], _ln[30], ((V)(0D))));
kick_76 = InvokeC(ctx_39, "creature", ref _mc445[47], GetC(ctx_39, "playerKey", ref _ic433[174]), Lit(ref _sh[31], _ln[31], ((V)(160D))));
RUN0_77 = new Tup(((V)((-1D))), ((V)((-0.25))));
KICKAT_78 = new Tup(((V)((-0.3))), ((V)(0.82)));
KS_79 = 0.55;
kShadow_80 = Invoke(YG_16, "shadow", shG_58, ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(0.2)));
pShadow_81 = Invoke(YG_16, "shadow", shG_58, ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(0.2)));
bShadow_82 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[32], _ln[32], ((V)("#3a2a55")), ((V)(0.2))), shG_58);
bG_83 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballSlot_63);
bC_84 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[33], _ln[33], ((V)("url(#ygWhite)")), ((V)("#3a3a44")), ((V)(1D))), bG_83);
bP_85 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[34], _ln[34], ((V)("#3a3a44"))), bG_83);
PULL_86 = 150D;
DT_87 = (1D / 240D);
LIFE_88 = 2.6;
RUN_89 = 440D;
res_90 = Arr();
shot_91 = 0D;
phase_92 = new JsStrBuf("aim");
ph0_93 = ((V)(0D));
tNow_94 = ((V)(0D));
ball_95 = V.Null;
aim_96 = V.Null;
runFrom_97 = V.Null;
skill_98 = ((V)(0.35));
outcome_99 = V.Null;
wind_100 = ((V)(0D));
shotS_101 = V.Null;
quietAt_102 = ((V)(0D));
trail_103 = Arr();
kickT_104 = ((V)((-9D)));
dropAt_105 = ((V)(0D));
kx_106 = ((V)(0D));
kH_107 = 0D;
th_108 = ((V)(0D));
kx0_109 = 0D;
dv_110 = V.Null;
kickReact_111 = 0D;
dotsEl_112 = InvokeC(GV("document", ref _ic433[175]), "createElement", ref _mc445[48], ((V)("div")));
SetC(dotsEl_112, "className", ((V)("yg-pill")), ref _ic433[176]);
SetC(GetC(dotsEl_112, "style", ref _ic433[177]), "cssText", ((V)("position:absolute;left:50%;top:12.5%;transform:translateX(-50%);display:flex;gap:6px;padding:6px 10px;font-size:14px;")), ref _ic433[178]);
posAt_118 = FnTup((V _arrowThis504, int _argc496, V S1_502, V t_503, V _a500, V _a501, V[] _rest497) => {
IC[] _ic510 = _ic;
V f_505 = default;
double i_506 = 0;
double u_507 = 0;
V A_508 = default;
V B_509 = default;
f_505 = Call(cl_18, V.Undef, ((V)((ToNum(t_503) / DT_87))), ((V)(0D)), ((V)((ToNum(GetLen(GetC(S1_502, "pos", ref _ic510[179]))) - 1.001))));
i_506 = System.Math.Floor(ToNum(f_505));
u_507 = (ToNum(f_505) - i_506);
A_508 = GetIdx(GetC(S1_502, "pos", ref _ic510[180]), i_506);
B_509 = GetIdx(GetC(S1_502, "pos", ref _ic510[181]), (i_506 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetI(A_508, 0), GetI(B_509, 0), ((V)(u_507))), Call(lerp_19, V.Undef, GetI(A_508, 1), GetI(B_509, 1), ((V)(u_507))), Call(lerp_19, V.Undef, GetI(A_508, 2), GetI(B_509, 2), ((V)(u_507))));
return default;
}, 2, "", true);
D2R_121 = (System.Math.PI / 180D);
PIV_122 = 0.44;
REACH_123 = 0.8;
pivOf_124 = FnTup((V _arrowThis519, int _argc511, V x_517, V h_518, V _a515, V _a516, V[] _rest512) => {
return new Tup(x_517, Add(h_518, ((V)(PIV_122))));
}, 2, "", true);
pawOf_125 = FnTup((V _arrowThis529, int _argc520, V pv_526, V s_527, V t_528, V _a525, V[] _rest521) => {
return new Tup(Add(GetI(pv_526, 0), ((V)((FdLibm.Sin((ToNum(t_528) * D2R_121)) * REACH_123)))), Add(GetI(pv_526, 1), ((V)((FdLibm.Cos((ToNum(t_528) * D2R_121)) * REACH_123)))));
}, 3, "", true);
kickKey_134 = Fn((V _arrowThis538, int _argc530, V k_536, V a_537, V _a534, V _a535, V[] _rest531) => {
if (string.Equals(phase_92.Str, "aim")) {
Call(release_131, V.Undef, k_536, a_537);
}
return (true ? V.True : V.False);
return default;
}, 2, "", true);
api_135 = NewObj(14).Put("start", Fn((V _self539, int _argc540, V _a542, V _a543, V _a544, V _a545, V[] _rest541) => {
MC[] _mc547 = _mc;
IC[] _ic546 = _ic;
if (_self539.IsNullish) _self539 = GlobalV;
shot_91 = 0D;
SetC(res_90, "length", ((V)(0D)), ref _ic546[182]);
InvokeC(ctx_39, "setScore", ref _mc547[49], ((V)(0D)));
InvokeC(ctx_39, "hearts", ref _mc547[50], ((V)(3D)));
aim_96 = V.Null;
Call(resetShot_115, V.Undef);
return default;
}, 0, "start", false)).Put("down", Fn((V _self548, int _argc549, V p_555, V _a552, V _a553, V _a554, V[] _rest550) => {
IC[] _ic556 = _ic;
if (_self548.IsNullish) _self548 = GlobalV;
if (string.Equals(phase_92.Str, "aim")) {
aim_96 = Lit(ref _sh[35], _ln[35], GetC(p_555, "x", ref _ic556[183]), GetC(p_555, "y", ref _ic556[184]), GetC(p_555, "x", ref _ic556[185]), GetC(p_555, "y", ref _ic556[186]), V.Null, V.Null);
}
return default;
}, 1, "down", false)).Put("move", Fn((V _self557, int _argc558, V p_564, V _a561, V _a562, V _a563, V[] _rest559) => {
IC[] _ic565 = _ic;
if (_self557.IsNullish) _self557 = GlobalV;
if (Truthy(aim_96)) {
SetC(aim_96, "x", GetC(p_564, "x", ref _ic565[187]), ref _ic565[188]);
SetC(aim_96, "y", GetC(p_564, "y", ref _ic565[189]), ref _ic565[190]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self566, int _argc567, V p_573, V _a570, V _a571, V _a572, V[] _rest568) => {
IC[] _ic576 = _ic;
V pp_574 = default;
V S0_575 = default;
if (_self566.IsNullish) _self566 = GlobalV;
if (!(Truthy(aim_96))) {
return default;
}
if (Truthy(p_573)) {
SetC(aim_96, "x", GetC(p_573, "x", ref _ic576[191]), ref _ic576[192]);
SetC(aim_96, "y", GetC(p_573, "y", ref _ic576[193]), ref _ic576[194]);
}
pp_574 = (GetC(aim_96, "force", ref _ic576[195]) is var _t577 && Truthy(_t577) ? _t577 : Call(pullOf_119, V.Undef, Lit(ref _sh[36], _ln[36], ((V)((ToNum(GetC(aim_96, "x", ref _ic576[196])) - ToNum(GetC(aim_96, "x0", ref _ic576[197]))))), ((V)((ToNum(GetC(aim_96, "y", ref _ic576[198])) - ToNum(GetC(aim_96, "y0", ref _ic576[199]))))))));
S0_575 = GetC(aim_96, "S", ref _ic576[200]);
if ((!(Truthy(pp_574)) || !string.Equals(phase_92.Str, "aim"))) {
aim_96 = V.Null;
Call(drawPath_120, V.Undef, V.Null);
return default;
}
Call(release_131, V.Undef, GetC(pp_574, "k", ref _ic576[201]), GetC(pp_574, "a", ref _ic576[202]), S0_575);
return default;
}, 1, "up", false)).Put("key", Fn((V _self578, int _argc579, V k_585, V dn_586, V _a583, V _a584, V[] _rest580) => {
if (_self578.IsNullish) _self578 = GlobalV;
if (!(Truthy(dn_586))) {
return default;
}
if ((SEqS(k_585, "ArrowUp") || SEqS(k_585, " "))) {
return Call(kickKey_134, V.Undef, ((V)(0.3)), ((V)(0D)));
}
if (SEqS(k_585, "ArrowLeft")) {
return Call(kickKey_134, V.Undef, ((V)(0.4)), ((V)((-0.55))));
}
if (SEqS(k_585, "ArrowRight")) {
return Call(kickKey_134, V.Undef, ((V)(0.4)), ((V)(0.55)));
}
return default;
}, 2, "key", false)).Put("_aim", Fn((V _arrowThis595, int _argc587, V k_593, V a_594, V _a591, V _a592, V[] _rest588) => {
aim_96 = Lit(ref _sh[38], _ln[38], ((V)((ToNum(W_42) * 0.6))), ((V)((ToNum(H_43) * 0.35))), ((V)(((ToNum(W_42) * 0.6) - (ToNum(a_594) * 60D)))), ((V)((((ToNum(H_43) * 0.35) + 16D) + (ToNum(k_593) * PULL_86)))), Lit(ref _sh[37], _ln[37], k_593, a_594), V.Null);
return default;
}, 2, "_aim", true)).Put("_shoot", Fn((V _arrowThis604, int _argc596, V k_602, V a_603, V _a600, V _a601, V[] _rest597) => {
if (string.Equals(phase_92.Str, "aim")) {
Call(release_131, V.Undef, k_602, (a_603.IsNullish ? ((V)(0D)) : a_603));
}
return default;
}, 2, "_shoot", true)).Put("_sim", Fn((V _arrowThis613, int _argc605, V k_611, V a_612, V _a609, V _a610, V[] _rest606) => {
MC[] _mc625 = _mc;
IC[] _ic615 = _ic;
V S1_614 = default;
S1_614 = Call(sim_117, V.Undef, k_611, a_612);
return Lit(ref _sh[39], _ln[39], GetC(S1_614, "res", ref _ic615[203]), (GetC(S1_614, "cross", ref _ic615[204]) is var _t626 && !Truthy(_t626) ? _t626 : InvokeC(GetC(S1_614, "cross", ref _ic615[205]), "map", ref _mc625[52], Fn((V _arrowThis623, int _argc616, V v_622, V _a619, V _a620, V _a621, V[] _rest617) => {
MC[] _mc624 = _mc;
return ((V)(ToNum(InvokeC(v_622, "toFixed", ref _mc624[51], ((V)(2D))))));
}, 1, "", true))), (GetC(S1_614, "kAt", ref _ic615[206]) is var _t636 && !Truthy(_t636) ? _t636 : InvokeC(GetC(S1_614, "kAt", ref _ic615[207]), "map", ref _mc625[54], Fn((V _arrowThis634, int _argc627, V v_633, V _a630, V _a631, V _a632, V[] _rest628) => {
MC[] _mc635 = _mc;
return ((V)(ToNum(InvokeC(v_633, "toFixed", ref _mc635[53], ((V)(2D))))));
}, 1, "", true))), ((V)(ToNum(InvokeC(GetC(S1_614, "tK", ref _ic615[208]), "toFixed", ref _mc625[55], ((V)(2D)))))));
return default;
}, 2, "_sim", true)).Put("_skill", Fn((V _arrowThis644, int _argc637, V v_643, V _a640, V _a641, V _a642, V[] _rest638) => {
skill_98 = v_643;
return default;
}, 1, "_skill", true)).Put("_state", Fn((V _arrowThis651, int _argc645, V _a647, V _a648, V _a649, V _a650, V[] _rest646) => {
MC[] _mc652 = _mc;
IC[] _ic662 = _ic;
return Lit(ref _sh[41], _ln[41], ((V)(phase_92.Str)), ((V)(shot_91)), InvokeC(res_90, "slice", ref _mc652[56]), (ball_95 is var _t663 && !Truthy(_t663) ? _t663 : InvokeC(Arr(GetC(ball_95, "x", ref _ic662[209]), GetC(ball_95, "y", ref _ic662[210]), GetC(ball_95, "z", ref _ic662[211])), "map", ref _mc652[58], Fn((V _arrowThis660, int _argc653, V v_659, V _a656, V _a657, V _a658, V[] _rest654) => {
MC[] _mc661 = _mc;
return ((V)(ToNum(InvokeC(v_659, "toFixed", ref _mc661[57], ((V)(2D))))));
}, 1, "", true))), (dv_110 is var _t664 && !Truthy(_t664) ? _t664 : Lit(ref _sh[40], _ln[40], GetC(dv_110, "kind", ref _ic662[212]), GetC(dv_110, "s", ref _ic662[213]), ((V)(ToNum(InvokeC(GetC(dv_110, "x", ref _ic662[214]), "toFixed", ref _mc652[59], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(dv_110, "h", ref _ic662[215]), "toFixed", ref _mc652[60], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(dv_110, "t", ref _ic662[216]), "toFixed", ref _mc652[61], ((V)(1D)))))))));
}, 0, "_state", true)).Put("_ready", Fn((V _arrowThis671, int _argc665, V _a667, V _a668, V _a669, V _a670, V[] _rest666) => {
return ((string.Equals(phase_92.Str, "aim") && !(Truthy(aim_96))) ? V.True : V.False);
}, 0, "_ready", true)).Put("celebrate", Fn((V _self672, int _argc673, V st_679, V _a676, V _a677, V _a678, V[] _rest674) => {
MC[] _mc680 = _mc;
if (_self672.IsNullish) _self672 = GlobalV;
InvokeC(kick_76, "play", ref _mc680[62], ((V)((GeN(st_679, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self681, int _argc682, V _a684, V _a685, V _a686, V _a687, V[] _rest683) => {
MC[] _mc688 = _mc;
if (_self681.IsNullish) _self681 = GlobalV;
InvokeC(aimL_65, "remove", ref _mc688[63]);
InvokeC(ballL_61, "remove", ref _mc688[64]);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self689, int _argc690, V dt_696, V t_697, V _a694, V _a695, V[] _rest691) => {
MC[] _mc714 = _mc;
IC[] _ic710 = _ic;
double ts_698 = 0;
double bo_699 = 0;
V KE_700 = default;
Tup s_701 = default;
double r_702 = 0;
V inG_703 = default;
V front_704 = default;
V sp_705 = default;
JsStrBuf pd_706 = null;
Tup g0_707 = default;
V hk_708 = default;
if (_self689.IsNullish) _self689 = GlobalV;
tNow_94 = t_697;
ts_698 = (ToNum(t_697) - ToNum(ph0_93));
if (string.Equals(phase_92.Str, "aim")) {
V pp_709 = default;
pp_709 = V.Null;
if (Truthy(aim_96)) {
pp_709 = (GetC(aim_96, "force", ref _ic710[217]) is var _t711 && Truthy(_t711) ? _t711 : Call(pullOf_119, V.Undef, Lit(ref _sh[42], _ln[42], ((V)((ToNum(GetC(aim_96, "x", ref _ic710[218])) - ToNum(GetC(aim_96, "x0", ref _ic710[219]))))), ((V)((ToNum(GetC(aim_96, "y", ref _ic710[220])) - ToNum(GetC(aim_96, "y0", ref _ic710[221]))))))));
SetC(aim_96, "p", pp_709, ref _ic710[222]);
SetC(aim_96, "S", (Truthy(pp_709) ? (Truthy(((GetC(aim_96, "S", ref _ic710[226]) is var _t712 && !Truthy(_t712) ? _t712 : (SEq(GetC(GetC(aim_96, "S", ref _ic710[227]), "k", ref _ic710[228]), GetC(pp_709, "k", ref _ic710[229])) ? V.True : V.False)) is var _t713 && !Truthy(_t713) ? _t713 : (SEq(GetC(GetC(aim_96, "S", ref _ic710[230]), "a", ref _ic710[231]), GetC(pp_709, "a", ref _ic710[232])) ? V.True : V.False))) ? GetC(aim_96, "S", ref _ic710[223]) : Call(sim_117, V.Undef, GetC(pp_709, "k", ref _ic710[224]), GetC(pp_709, "a", ref _ic710[225]))) : V.Null), ref _ic710[233]);
Call(drawPath_120, V.Undef, GetC(aim_96, "S", ref _ic710[234]));
}
wind_100 = Call(lerp_19, V.Undef, wind_100, ((V)((Truthy(pp_709) ? (0.35 + (0.65 * ToNum(GetC(pp_709, "k", ref _ic710[235])))) : 0D))), ((V)((1D - Pow(0.002, ToNum(dt_696))))));
SetC(kick_76, "wx", ((V)((ToNum(RUN0_77.Get(0)) - (0.08 * ToNum(wind_100))))), ref _ic710[236]);
SetC(kick_76, "wz", ((V)((ToNum(RUN0_77.Get(1)) - (0.1 * ToNum(wind_100))))), ref _ic710[237]);
InvokeC(kick_76, "yaw", ref _mc714[65], ((V)((160D + (6D * FdLibm.Sin((ToNum(t_697) / 900D)))))));
InvokeC(kick_76, "pose", ref _mc714[66], Lit(ref _sh[43], _ln[43], ((V)((0.1 * ToNum(wind_100)))), ((V)(((-4D) * ToNum(wind_100)))), ((V)((25D + (45D * ToNum(wind_100))))), ((V)((20D + (35D * ToNum(wind_100))))), ((V)((2D * ToNum(wind_100))))));
} else {
if (string.Equals(phase_92.Str, "run")) {
V u_715 = default;
double PL_716 = 0;
double e_717 = 0;
double ee_718 = 0;
u_715 = Call(cl_18, V.Undef, ((V)((ts_698 / RUN_89))), ((V)(0D)), ((V)(1D)));
PL_716 = 0.78;
e_717 = (LtN(u_715, PL_716) ? (ToNum(u_715) / PL_716) : 1D);
ee_718 = ((e_717 * e_717) * (1.6 - (0.6 * e_717)));
SetC(kick_76, "wx", Call(lerp_19, V.Undef, GetI(runFrom_97, 0), KICKAT_78.Get(0), ((V)(ee_718))), ref _ic710[238]);
SetC(kick_76, "wz", Call(lerp_19, V.Undef, GetI(runFrom_97, 1), KICKAT_78.Get(1), ((V)(ee_718))), ref _ic710[239]);
InvokeC(kick_76, "yaw", ref _mc714[67], Call(lerp_19, V.Undef, ((V)(150D)), ((V)(168D)), ((V)(e_717))));
if (LtN(u_715, PL_716)) {
double ph_719 = 0;
double sn_720 = 0;
double up_721 = 0;
ph_719 = ((e_717 * System.Math.PI) * 3D);
sn_720 = FdLibm.Sin(ph_719);
up_721 = System.Math.Abs(sn_720);
InvokeC(kick_76, "pose", ref _mc714[68], Lit(ref _sh[44], _ln[44], ((V)((9D + (3D * e_717)))), ((V)((0.05 - (0.1 * up_721)))), ((V)((4D * up_721))), ((V)((Max(0D, sn_720) * 7D))), ((V)((Max(0D, (-sn_720)) * 7D))), ((V)((35D - (45D * sn_720)))), ((V)((35D + (45D * sn_720)))), ((V)((4D * sn_720)))));
} else {
V v_722 = default;
v_722 = Call(SM_53, V.Undef, ((V)(((ToNum(u_715) - PL_716) / (1D - PL_716)))));
InvokeC(kick_76, "pose", ref _mc714[69], Lit(ref _sh[45], _ln[45], Call(lerp_19, V.Undef, ((V)(12D)), ((V)((-7D))), v_722), ((V)((0.1 * ToNum(v_722)))), ((V)(0D)), ((V)((10D * ToNum(v_722)))), Call(lerp_19, V.Undef, ((V)(35D)), ((V)(95D)), v_722), Call(lerp_19, V.Undef, ((V)(35D)), ((V)(55D)), v_722), ((V)(((-6D) * ToNum(v_722))))));
}
if (GeN(u_715, 1D)) {
Call(launch_132, V.Undef);
ph0_93 = t_697;
}
} else {
double kt_723 = 0;
double rk_724 = 0;
kt_723 = (ToNum(t_697) - ToNum(kickT_104));
rk_724 = (Truthy(outcome_99) ? (ToNum(t_697) - ToNum(ph0_93)) : 0D);
if ((!(Truthy(outcome_99)) || (rk_724 < 250D))) {
InvokeC(kick_76, "pose", ref _mc714[70], Call(track_21, V.Undef, Arr(Arr(((V)(0D)), Lit(ref _sh[46], _ln[46], ((V)(14D)), ((V)((-0.1))), ((V)(5D)), ((V)(12D)), ((V)(105D)), ((V)((-15D))), ((V)(7D)))), Arr(((V)(110D)), Lit(ref _sh[47], _ln[47], ((V)(10D)), ((V)((-0.04))), ((V)(7D)), ((V)(8D)), ((V)(90D)), ((V)(10D)), ((V)(5D)))), Arr(((V)(300D)), Lit(ref _sh[48], _ln[48], ((V)(4D)), ((V)(0.06)), ((V)(0D)), ((V)(1D)), ((V)(30D)), ((V)(20D)), ((V)(0D)))), Arr(((V)(520D)), Lit(ref _sh[49], _ln[49], ((V)(2D)), ((V)(0D)), ((V)(15D)), ((V)(15D))))), ((V)(kt_723))));
InvokeC(kick_76, "yaw", ref _mc714[71], Call(lerp_19, V.Undef, ((V)(168D)), ((V)(176D)), Call(cl_18, V.Undef, ((V)((kt_723 / 300D))), ((V)(0D)), ((V)(1D)))));
} else {
V tu_725 = default;
double r_726 = 0;
tu_725 = Call(SM_53, V.Undef, Call(cl_18, V.Undef, ((V)(((rk_724 - 250D) / 380D))), ((V)(0D)), ((V)(1D))));
r_726 = (rk_724 - 630D);
InvokeC(kick_76, "yaw", ref _mc714[72], Call(lerp_19, V.Undef, ((V)(176D)), ((V)(360D)), tu_725));
if ((r_726 < 0D)) {
InvokeC(kick_76, "pose", ref _mc714[73], Lit(ref _sh[50], _ln[50], ((V)((3D * FdLibm.Sin((ToNum(tu_725) * System.Math.PI))))), ((V)(20D)), ((V)(20D))));
} else {
if (SEqS(outcome_99, "goal")) {
double J_727 = 0;
double n_728 = 0;
double q_729 = 0;
double sd_730 = 0;
double up_731 = 0;
J_727 = 430D;
n_728 = System.Math.Floor((r_726 / J_727));
q_729 = ((r_726 % J_727) / J_727);
sd_730 = (NumTruthy((n_728 % 2D)) ? 1D : (-1D));
up_731 = FdLibm.Sin((q_729 * System.Math.PI));
SetC(kick_76, "wx", Add(KICKAT_78.Get(0), ((V)((ToNum(Call(lerp_19, V.Undef, ((V)((-sd_730))), ((V)(sd_730)), Call(SM_53, V.Undef, ((V)(q_729))))) * 0.16)))), ref _ic710[240]);
InvokeC(kick_76, "pose", ref _mc714[74], Lit(ref _sh[51], _ln[51], ((V)((20D * up_731))), ((V)((((q_729 < 0.12) || (q_729 > 0.88)) ? 0.12 : ((-0.08) * up_731)))), ((V)(((sd_730 * 9D) * up_731))), ((V)((165D + (10D * FdLibm.Sin((r_726 / 90D)))))), ((V)((165D - (10D * FdLibm.Sin((r_726 / 90D)))))), ((V)((4D * up_731))), ((V)((4D * up_731))), ((V)(1D)), ((V)(1D)), ((V)(0.7))));
} else {
if (!(NumTruthy(kickReact_111))) {
kickReact_111 = 1D;
InvokeC(kick_76, "play", ref _mc714[75], ((V)("sob")));
}
InvokeC(kick_76, "pose", ref _mc714[76], NewObj(0).V);
}
}
}
}
}
bo_699 = System.Math.Abs(FdLibm.Sin((ToNum(t_697) / 170D)));
KE_700 = Lit(ref _sh[52], _ln[52], ((V)((55D + (6D * FdLibm.Sin((ToNum(t_697) / 340D)))))), ((V)((55D + (6D * FdLibm.Sin(((ToNum(t_697) / 340D) + 1D)))))), ((V)((0.1 - (0.06 * bo_699)))), ((V)((2D * bo_699))), ((V)(5D)), ((V)((1.5 * Max(0D, FdLibm.Sin((ToNum(t_697) / 170D)))))), ((V)((1.5 * Max(0D, (-FdLibm.Sin((ToNum(t_697) / 170D))))))));
if (!(Truthy(dv_110))) {
kx0_109 = ToNum((kx_106 = ((V)((FdLibm.Sin((ToNum(t_697) / 650D)) * 0.25)))));
kH_107 = 0D;
th_108 = ((V)(0D));
} else {
double tt_732 = 0;
V u_733 = default;
double e_734 = 0;
V f_735 = default;
V side_736 = default;
V ld_737 = default;
tt_732 = ((ToNum(t_697) - ToNum(GetC(dv_110, "at", ref _ic710[241]))) / 1000D);
u_733 = Call(cl_18, V.Undef, ((V)(((tt_732 - ToNum(GetC(dv_110, "t0", ref _ic710[242]))) / ToNum(GetC(dv_110, "dur", ref _ic710[243]))))), ((V)(0D)), ((V)(1D)));
e_734 = (1D - Pow((1D - ToNum(u_733)), 2.4));
f_735 = Call(cl_18, V.Undef, ((V)(((tt_732 - ToNum(GetC(dv_110, "tK", ref _ic710[244]))) / 0.32))), ((V)(0D)), ((V)(1D)));
side_736 = GetC(dv_110, "s", ref _ic710[245]);
ld_737 = Call(cl_18, V.Undef, ((V)((((tt_732 - ToNum(GetC(dv_110, "t0", ref _ic710[246]))) + 0.09) / 0.09))), ((V)(0D)), ((V)(1D)));
if (Lt(((V)(tt_732)), GetC(dv_110, "t0", ref _ic710[247]))) {
SetC(KE_700, "sq", ((V)((0.1 + (0.12 * ToNum(ld_737))))), ref _ic710[248]);
SetC(KE_700, "lift", ((V)(0D)), ref _ic710[249]);
SetC(KE_700, "armL", ((V)((55D - (15D * ToNum(ld_737))))), ref _ic710[250]);
SetC(KE_700, "armR", ((V)((55D - (15D * ToNum(ld_737))))), ref _ic710[251]);
kx_106 = Call(lerp_19, V.Undef, kx_106, Add(kx_106, ((V)((ToNum((side_736 is var _t738 && Truthy(_t738) ? _t738 : ((V)(0D)))) * 0.04)))), ((V)((ToNum(ld_737) * 0.2))));
} else {
double land_739 = 0;
V ext_740 = default;
kx_106 = Add(Call(lerp_19, V.Undef, GetI(GetC(dv_110, "from", ref _ic710[252]), 0), GetC(dv_110, "x", ref _ic710[253]), ((V)(e_734))), ((V)(((ToNum(side_736) * 0.16) * ToNum(f_735)))));
land_739 = ((GtN(f_735, 0D) && LtN(f_735, 1D)) ? (FdLibm.Sin((ToNum(f_735) * System.Math.PI)) * 0.06) : 0D);
kH_107 = (LtN(u_733, 1D) ? (ToNum(GetC(dv_110, "h", ref _ic710[254])) * FdLibm.Sin(((e_734 * System.Math.PI) / 2D))) : (Max(0D, (ToNum(GetC(dv_110, "h", ref _ic710[255])) * (1D - (ToNum(f_735) * ToNum(f_735))))) + (GtN(f_735, 0.7) ? land_739 : 0D)));
th_108 = (Truthy(side_736) ? Add(Call(lerp_19, V.Undef, ((V)(0D)), GetC(dv_110, "t", ref _ic710[256]), ((V)(e_734))), ((V)((((ToNum(side_736) * 88D) - ToNum(GetC(dv_110, "t", ref _ic710[257]))) * ToNum(Call(SM_53, V.Undef, f_735)))))) : ((V)(0D)));
ext_740 = (Truthy(side_736) ? Lit(ref _sh[53], _ln[53], ((V)((40D + (125D * e_734)))), ((V)((40D + (125D * e_734)))), ((V)(((LtN(side_736, 0D) ? 3D : 7D) * e_734))), ((V)(((LtN(side_736, 0D) ? 7D : 3D) * e_734))), ((V)(((-0.1) * e_734))), ((V)(0D))) : Lit(ref _sh[54], _ln[54], ((V)((40D + (125D * e_734)))), ((V)((40D + (125D * e_734)))), ((V)((5D * e_734))), ((V)((5D * e_734))), ((V)(((-0.07) * e_734)))));
KE_700 = Object_assign(ext_740, ((SEqS(outcome_99, "goal") && GtN(f_735, 0.5)) ? Lit(ref _sh[55], _ln[55], ((V)(1D)), ((V)(0.6))) : ((SEqS(outcome_99, "miss") && GtN(f_735, 0.6)) ? Lit(ref _sh[56], _ln[56], ((V)(1D)), ((V)(0.8))) : Lit(ref _sh[57], _ln[57], ((V)(e_734)), ((V)(e_734))))));
}
if (((Gt(((V)(tt_732)), GetC(dv_110, "t0", ref _ic710[258])) && Lt(((V)(tt_732)), Add(GetC(dv_110, "tK", ref _ic710[259]), ((V)(0.1))))) && Gt(t_697, dropAt_105))) {
double hp_741 = 0;
dropAt_105 = Add(t_697, ((V)(110D)));
hp_741 = (ToNum(GetC(keeper_75, "y", ref _ic710[260])) - (ToNum(GetC(keeper_75, "size", ref _ic710[261])) * 0.8));
Invoke(ctx_39, "burst", Add(GetC(keeper_75, "x", ref _ic710[262]), ((V)((((ToNum(InvokeC(GV("Math", ref _ic710[263]), "random", ref _mc714[77])) - 0.5) * ToNum(GetC(keeper_75, "size", ref _ic710[264]))) * 0.5)))), ((V)(hp_741)), ((V)("drop")), ((V)(1D)), Lit(ref _sh[58], _ln[58], ((V)(50D)), ((V)(0.5)), fxG_64));
}
}
InvokeC(keeper_75, "pose", ref _mc714[78], KE_700);
Call(place_114, V.Undef);
if (Truthy((GetC(ball_95, "S", ref _ic710[265]) is var _t742 && !Truthy(_t742) ? _t742 : (!(Truthy(GetC(ball_95, "live", ref _ic710[266]))) ? V.True : V.False)))) {
double tt_743 = 0;
Tup p_744 = default;
V touch_745 = default;
tt_743 = ((ToNum(t_697) - ToNum(GetC(ball_95, "tl", ref _ic710[267]))) / 1000D);
p_744 = CallT(posAt_118, V.Undef, GetC(ball_95, "S", ref _ic710[268]), ((V)(tt_743)));
SetC(ball_95, "x", p_744.Get(0), ref _ic710[269]);
SetC(ball_95, "y", p_744.Get(1), ref _ic710[270]);
SetC(ball_95, "z", p_744.Get(2), ref _ic710[271]);
SetC(ball_95, "spin", ((V)((tt_743 * 16D))), ref _ic710[272]);
touch_745 = (dv_110 is var _t746 && !Truthy(_t746) ? _t746 : (((SEqS(GetC(dv_110, "kind", ref _ic710[273]), "save") || SEqS(GetC(dv_110, "kind", ref _ic710[274]), "tip")) || SEqS(GetC(dv_110, "kind", ref _ic710[275]), "block")) ? V.True : V.False));
if (Truthy((touch_745 is var _t747 && !Truthy(_t747) ? _t747 : (!(Truthy(outcome_99)) ? V.True : V.False)))) {
double lead_748 = 0;
lead_748 = (ToNum(GetC(dv_110, "tK", ref _ic710[276])) - tt_743);
if ((lead_748 < 0.07)) {
Tup sn_749 = default;
V w_750 = default;
if (!(Truthy(GetC(ball_95, "snap", ref _ic710[277])))) {
SetC(ball_95, "snap", Call(rigPaw_130, V.Undef, (SEqS(GetC(dv_110, "kind", ref _ic710[279]), "block") ? ((V)(0D)) : GetC(dv_110, "s", ref _ic710[278]))), ref _ic710[280]);
}
sn_749 = CallT(rigPaw_130, V.Undef, (SEqS(GetC(dv_110, "kind", ref _ic710[282]), "block") ? ((V)(0D)) : GetC(dv_110, "s", ref _ic710[281])));
w_750 = Call(SM_53, V.Undef, ((V)((1D - (Max(0D, lead_748) / 0.07)))));
SetC(ball_95, "x", Call(lerp_19, V.Undef, GetC(ball_95, "x", ref _ic710[283]), sn_749.Get(0), w_750), ref _ic710[284]);
SetC(ball_95, "y", Call(lerp_19, V.Undef, GetC(ball_95, "y", ref _ic710[285]), sn_749.Get(1), w_750), ref _ic710[286]);
}
if (Ge(((V)(tt_743)), GetC(dv_110, "tK", ref _ic710[287]))) {
V bz_751 = default;
Tup s_752 = default;
bz_751 = GetC(ball_95, "z", ref _ic710[288]);
SetC(ball_95, "live", ((V)(1D)), ref _ic710[289]);
SetC(ball_95, "z", ((V)((KZ_52 - 0.02))), ref _ic710[290]);
SetC(ball_95, "vz", ((V)(((-2.2) - ToNum(InvokeC(GV("Math", ref _ic710[291]), "random", ref _mc714[79]))))), ref _ic710[292]);
SetC(ball_95, "vx", ((V)((ToNum((GetC(dv_110, "s", ref _ic710[293]) is var _t753 && Truthy(_t753) ? _t753 : ((V)((LtN(InvokeC(GV("Math", ref _ic710[294]), "random", ref _mc714[80]), 0.5) ? (-1D) : 1D))))) * ToNum(Add(((V)(1.6)), InvokeC(GV("Math", ref _ic710[295]), "random", ref _mc714[81])))))), ref _ic710[296]);
SetC(ball_95, "vy", ((V)((SEqS(GetC(dv_110, "kind", ref _ic710[297]), "tip") ? 3.2 : 2.2))), ref _ic710[298]);
SetC(ball_95, "st", ((V)("out")), ref _ic710[299]);
Call(settle_133, V.Undef, (false ? V.True : V.False), ((V)("Saved!")), ((V)("#8fe0ff")));
InvokeC(SFX_22, "thud", ref _mc714[82]);
s_752 = CallT(P_45, V.Undef, GetC(ball_95, "x", ref _ic710[300]), GetC(ball_95, "y", ref _ic710[301]), GetC(ball_95, "z", ref _ic710[302]));
Invoke(ctx_39, "burst", s_752.Get(0), s_752.Get(1), ((V)("star")), ((V)(7D)), Lit(ref _sh[59], _ln[59], ((V)(120D)), ((V)(0.4)), fxG_64, ((V)("#ffffff"))));
}
}
while (((!(Truthy(GetC(ball_95, "live", ref _ic710[303]))) && Lt(GetC(ball_95, "fired", ref _ic710[304]), GetLen(GetC(GetC(ball_95, "S", ref _ic710[305]), "ev", ref _ic710[306])))) && LeN(GetI(GetK(GetC(GetC(ball_95, "S", ref _ic710[307]), "ev", ref _ic710[308]), GetC(ball_95, "fired", ref _ic710[309])), 0), tt_743))) {
V e_754 = default;
e_754 = GetI(GetIdx(GetC(GetC(ball_95, "S", ref _ic710[310]), "ev", ref _ic710[311]), IncM(ball_95, "fired", 1D, false)), 1);
if (SEqS(e_754, "goal")) {
SetC(ball_95, "st", ((V)("net")), ref _ic710[312]);
bulge_71 = Lit(ref _sh[60], _ln[60], GetC(ball_95, "x", ref _ic710[313]), GetC(ball_95, "y", ref _ic710[314]), ((V)(1D)), t_697);
InvokeC(SFX_22, "swish", ref _mc714[83]);
Call(settle_133, V.Undef, (true ? V.True : V.False));
} else {
if ((SEqS(e_754, "post") || SEqS(e_754, "bar"))) {
SetC(ball_95, "st", ((V)("out")), ref _ic710[315]);
InvokeC(SFX_22, "clang", ref _mc714[84]);
Call(settle_133, V.Undef, (false ? V.True : V.False), ((V)((SEqS(e_754, "bar") ? "Off the bar!" : "Off the post!"))));
} else {
if ((SEqS(e_754, "wide") || SEqS(e_754, "over"))) {
SetC(ball_95, "st", ((V)("out")), ref _ic710[316]);
Call(settle_133, V.Undef, (false ? V.True : V.False), ((V)((SEqS(e_754, "over") ? "Over the bar!" : "Wide!"))));
} else {
if ((SEqS(e_754, "bounce") && Gt(t_697, quietAt_102))) {
InvokeC(SFX_22, "thud", ref _mc714[85]);
quietAt_102 = Add(t_697, ((V)(150D)));
}
}
}
}
}
} else {
if (Truthy(GetC(ball_95, "live", ref _ic710[317]))) {
double n_755 = 0;
n_755 = 3D;
{
double i_756 = 0;
i_756 = 0D;
while (true) {
if (!((i_756 < n_755))) break;
Call(stepB_116, V.Undef, ball_95, ((V)((ToNum(dt_696) / n_755))), ((V)(0D)), V.Null);
i_756++;
}
}
OpSetC(ball_95, "spin", 0, ((V)((ToNum(dt_696) * 14D))), ref _ic710[318]);
}
}
Call(drawNet_72, V.Undef, t_697);
s_701 = CallT(P_45, V.Undef, GetC(ball_95, "x", ref _ic710[319]), GetC(ball_95, "y", ref _ic710[320]), GetC(ball_95, "z", ref _ic710[321]));
r_702 = (BR_50 * ToNum(s_701.Get(2)));
inG_703 = (GtN(GetC(ball_95, "z", ref _ic710[322]), (GZ_47 - 0.02)) ? V.True : V.False);
front_704 = (LtN(GetC(ball_95, "z", ref _ic710[323]), (KZ_52 - 0.02)) ? V.True : V.False);
if (Truthy(inG_703)) {
if (!SEq(GetC(bG_83, "parentNode", ref _ic710[324]), ballSlotBack_60)) {
InvokeC(ballSlotBack_60, "appendChild", ref _mc714[86], bG_83);
}
} else {
if (!SEq(GetC(bG_83, "parentNode", ref _ic710[325]), ballSlot_63)) {
InvokeC(ballSlot_63, "appendChild", ref _mc714[87], bG_83);
}
}
SetC(GetC(ballL_61, "style", ref _ic710[326]), "zIndex", ((V)((Truthy(front_704) ? 2D : 0D))), ref _ic710[327]);
InvokeC(bC_84, "setAttribute", ref _mc714[88], ((V)("cx")), Call(r2_20, V.Undef, s_701.Get(0)));
InvokeC(bC_84, "setAttribute", ref _mc714[89], ((V)("cy")), Call(r2_20, V.Undef, s_701.Get(1)));
InvokeC(bC_84, "setAttribute", ref _mc714[90], ((V)("r")), Call(r2_20, V.Undef, ((V)(r_702))));
sp_705 = GetC(ball_95, "spin", ref _ic710[328]);
pd_706 = JsStrBuf.Local("");
{
double i_758 = 0;
i_758 = 0D;
while (true) {
if (!((i_758 < 5D))) break;
V a_760 = default;
a_760 = Add(sp_705, ((V)((i_758 * 1.2566))));
pd_706.S((NumTruthy(i_758) ? "L" : "M")).V(Call(r2_20, V.Undef, Add(s_701.Get(0), ((V)(((FdLibm.Cos(ToNum(a_760)) * r_702) * 0.42)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_701.Get(1), ((V)(((FdLibm.Sin(ToNum(a_760)) * r_702) * 0.42))))));
i_758++;
}
}
InvokeC(bP_85, "setAttribute", ref _mc714[91], ((V)("d")), ((V)(string.Concat(pd_706.Str, "Z"))));
g0_707 = CallT(P_45, V.Undef, GetC(ball_95, "x", ref _ic710[329]), ((V)(0D)), GetC(ball_95, "z", ref _ic710[330]));
hk_708 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(ball_95, "y", ref _ic710[331])) / 2.5)))), ((V)(0.3)), ((V)(1D)));
InvokeC(bShadow_82, "setAttribute", ref _mc714[92], ((V)("cx")), Call(r2_20, V.Undef, g0_707.Get(0)));
InvokeC(bShadow_82, "setAttribute", ref _mc714[93], ((V)("cy")), Call(r2_20, V.Undef, g0_707.Get(1)));
InvokeC(bShadow_82, "setAttribute", ref _mc714[94], ((V)("rx")), Call(r2_20, V.Undef, ((V)((((BR_50 * ToNum(g0_707.Get(2))) * 1.2) * ToNum(hk_708))))));
InvokeC(bShadow_82, "setAttribute", ref _mc714[95], ((V)("ry")), Call(r2_20, V.Undef, ((V)((((BR_50 * ToNum(g0_707.Get(2))) * 0.35) * ToNum(hk_708))))));
if (Truthy(((GetC(ball_95, "S", ref _ic710[332]) is var _t761 && !Truthy(_t761) ? _t761 : (!(Truthy(inG_703)) ? V.True : V.False)) is var _t762 && !Truthy(_t762) ? _t762 : (((ToNum(t_697) - ToNum(GetC(ball_95, "tl", ref _ic710[333]))) < 1400D) ? V.True : V.False)))) {
PushC(trail_103, ref _mc714[96], Arr(s_701.Get(0), s_701.Get(1), ((V)(r_702)), t_697));
}
trail_103 = InvokeC(trail_103, "filter", ref _mc714[97], Fn((V _arrowThis770, int _argc763, V q_769, V _a766, V _a767, V _a768, V[] _rest764) => {
return (((ToNum(t_697) - ToNum(GetI(q_769, 3))) < 170D) ? V.True : V.False);
}, 1, "", true));
SetC(trailG_62, "innerHTML", ((V)("")), ref _ic710[334]);
if (GtN(GetLen(trail_103), 1D)) {
JsStrBuf d_771 = null;
V rr_772 = default;
d_771 = new JsStrBuf("");
InvokeC(trail_103, "forEach", ref _mc714[98], Fn((V _arrowThis781, int _argc773, V q_779, V i_780, V _a777, V _a778, V[] _rest774) => {
d_771.S((Truthy(i_780) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(q_779, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(q_779, 1)));
return default;
}, 2, "", true));
rr_772 = GetI(GetIdx(trail_103, (ToNum(GetLen(trail_103)) - 1D)), 2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[61], _ln[61], ((V)(d_771.Str)), ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((ToNum(rr_772) * 1.5)))), ((V)("round")), ((V)("round")), ((V)(0.35))), trailG_62);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[62], _ln[62], ((V)(d_771.Str)), ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((ToNum(rr_772) * 0.6)))), ((V)("round")), ((V)(0.6))), trailG_62);
}
if ((string.Equals(phase_92.Str, "after") && (ts_698 > 2700D))) {
shot_91++;
if ((!GetC(ctx_39, "heartsLeft", ref _ic710[335]).IsNullish && LeN(GetC(ctx_39, "heartsLeft", ref _ic710[336]), 0D))) {
V g_782 = default;
phase_92.Set("done");
g_782 = GetLen(InvokeC(res_90, "filter", ref _mc714[99], GV("Boolean", ref _ic710[337])));
InvokeC(ctx_39, "finish", ref _mc714[100], Lit(ref _sh[63], _ln[63], ((V)(JsStrBuf.Begin().V(g_782).S((SEqN(g_782, 1D) ? " goal" : " goals")).S(" vs ").V(kpName_74).End()))));
} else {
Call(resetShot_115, V.Undef);
}
}
return default;
}, 2, "update", false)).V;
Call(resetShot_115, V.Undef);
Call(place_114, V.Undef);
Call(drawNet_72, V.Undef, ((V)(0D)));
return api_135;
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
