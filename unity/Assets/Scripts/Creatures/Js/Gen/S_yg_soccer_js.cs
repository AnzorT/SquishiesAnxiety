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
_ic = NewIC(335);
_mc = NewMC(99);
_sh = new Shape[62];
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
new string[] { "lean", "sq" },
new string[] { "lean", "sq", "footR", "armL", "armR" },
new string[] { "lean", "sq", "footR", "armL", "armR" },
new string[] { "lean", "sq", "footR", "armL", "armR" },
new string[] { "lean", "sq", "footR", "armL", "armR" },
new string[] { "armL", "armR", "sq", "lean" },
new string[] { "armL", "armR", "hLx", "hLy", "footR" },
new string[] { "armR", "armL", "hRx", "hRy", "footL" },
new string[] { "armL", "armR", "footL", "sq" },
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
MC[] _mc766 = _mc;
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
InvokeC(YG_16, "add", ref _mc766[98], NewObj(11).Put("id", ((V)("soccer"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Penalty Kick"))).Put("item", ((V)("Soccer Goal"))).Put("color", ((V)("#5cc2ff"))).Put("icon", ICON_23).Put("stars", Arr(((V)(250D)), ((V)(450D)), ((V)(700D)))).Put("coinK", ((V)(0.06))).Put("hint", ((V)("Pull back to aim \u00b7 the dots show the shot \u00b7 let go to kick"))).Put("how", Arr(((V)("Pull back from anywhere, like a slingshot. Farther = higher (too far flies over the bar); to the side = aim the other way.")), ((V)("The dotted path shows where the ball will go. Let go and your creature runs up and kicks, but the keeper can still save it!")), ((V)("You have 3 hearts: a save or a miss costs one. Corners and top shots score bonus points.")))).Put("make", Fn((V _self32, int _argc33, V ctx_39, V _a36, V _a37, V _a38, V[] _rest34) => {
MC[] _mc444 = _mc;
IC[] _ic432 = _ic;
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
V dotsEl_111 = default;
V drawDots_112 = default;
V place_113 = default;
V resetShot_114 = default;
V stepB_115 = default;
V sim_116 = default;
V posAt_117 = default;
V pullOf_118 = default;
V drawPath_119 = default;
double D2R_120 = 0;
double PIV_121 = 0;
double REACH_122 = 0;
V pivOf_123 = default;
V pawOf_124 = default;
V segD_125 = default;
V clear_126 = default;
V reachFor_127 = default;
V plan_128 = default;
V rigPaw_129 = default;
V release_130 = default;
V launch_131 = default;
V settle_132 = default;
V kickKey_133 = default;
V api_134 = default;
if (_self32.IsNullish) _self32 = GlobalV;
drawNet_72 = Fn((V _self135, int _argc136, V t_142, V _a139, V _a140, V _a141, V[] _rest137) => {
MC[] _mc190 = _mc;
IC[] _ic147 = _ic;
double k_143 = 0;
V pt_144 = default;
JsStrBuf d_145 = null;
V fb_146 = default;
if (_self135.IsNullish) _self135 = GlobalV;
SetC(netG_57, "innerHTML", ((V)("")), ref _ic147[5]);
k_143 = ((ToNum(GetC(bulge_71, "a", ref _ic147[6])) * FdLibm.Exp(((-(ToNum(t_142) - ToNum(GetC(bulge_71, "t", ref _ic147[7])))) / 420D))) * (1D + (0.2 * FdLibm.Sin(((ToNum(t_142) - ToNum(GetC(bulge_71, "t", ref _ic147[8]))) / 60D)))));
pt_144 = Fn((V _arrowThis156, int _argc148, V x_154, V y_155, V _a152, V _a153, V[] _rest149) => {
IC[] _ic160 = _ic;
double back_157 = 0;
double d_158 = 0;
double push_159 = 0;
back_157 = (ND_70 * (1D - ((ToNum(y_155) / GH_49) * 0.55)));
d_158 = Hypot((ToNum(x_154) - ToNum(GetC(bulge_71, "x", ref _ic160[9]))), (ToNum(y_155) - ToNum(GetC(bulge_71, "y", ref _ic160[10]))));
push_159 = ((k_143 * FdLibm.Exp((((-d_158) * d_158) / 0.3))) * 0.6);
return Call(P_45, V.Undef, x_154, y_155, ((V)(((GZ_47 + back_157) + push_159))));
return default;
}, 2, "", true);
d_145 = JsStrBuf.Local("");
{
double i_161 = 0;
i_161 = 0D;
while (true) {
if (!((i_161 <= NX_68))) break;
double x_163 = 0;
x_163 = ((-GW_48) + (((2D * GW_48) * i_161) / NX_68));
{
double j_164 = 0;
j_164 = 0D;
while (true) {
if (!((j_164 <= NY_69))) break;
double y_166 = 0;
Tup s_167 = default;
y_166 = ((GH_49 * j_164) / NY_69);
s_167 = CallT(pt_144, V.Undef, ((V)(x_163)), ((V)(y_166)));
d_145.S((NumTruthy(j_164) ? "L" : "M")).V(Call(r2_20, V.Undef, s_167.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_167.Get(1)));
j_164++;
}
}
i_161++;
}
}
{
double j_168 = 0;
j_168 = 0D;
while (true) {
if (!((j_168 <= NY_69))) break;
double y_170 = 0;
y_170 = ((GH_49 * j_168) / NY_69);
{
double i_171 = 0;
i_171 = 0D;
while (true) {
if (!((i_171 <= NX_68))) break;
double x_173 = 0;
Tup s_174 = default;
x_173 = ((-GW_48) + (((2D * GW_48) * i_171) / NX_68));
s_174 = CallT(pt_144, V.Undef, ((V)(x_173)), ((V)(y_170)));
d_145.S((NumTruthy(i_171) ? "L" : "M")).V(Call(r2_20, V.Undef, s_174.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_174.Get(1)));
i_171++;
}
}
j_168++;
}
}
{
double j_175 = 0;
j_175 = 0D;
while (true) {
if (!((j_175 <= NY_69))) break;
double y_177 = 0;
Tup a_178 = default;
Tup b_179 = default;
Tup c_180 = default;
Tup e_181 = default;
y_177 = ((GH_49 * j_175) / NY_69);
a_178 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(y_177)), ((V)(GZ_47)));
b_179 = CallT(pt_144, V.Undef, ((V)((-GW_48))), ((V)(y_177)));
c_180 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(y_177)), ((V)(GZ_47)));
e_181 = CallT(pt_144, V.Undef, ((V)(GW_48)), ((V)(y_177)));
d_145.S("M").V(Call(r2_20, V.Undef, a_178.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_178.Get(1))).S("L").V(Call(r2_20, V.Undef, b_179.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_179.Get(1))).S("M").V(Call(r2_20, V.Undef, c_180.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_180.Get(1))).S("L").V(Call(r2_20, V.Undef, e_181.Get(0))).S(" ").V(Call(r2_20, V.Undef, e_181.Get(1)));
j_175++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[0], _ln[0], ((V)(d_145.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.75))), netG_57);
fb_146 = Arr(Call(P_45, V.Undef, ((V)((-GW_48))), ((V)(0D)), ((V)((GZ_47 + ND_70)))), Call(P_45, V.Undef, ((V)((-GW_48))), ((V)((GH_49 * 0.95))), ((V)((GZ_47 + (ND_70 * 0.48))))), Call(P_45, V.Undef, ((V)(GW_48)), ((V)((GH_49 * 0.95))), ((V)((GZ_47 + (ND_70 * 0.48))))), Call(P_45, V.Undef, ((V)(GW_48)), ((V)(0D)), ((V)((GZ_47 + ND_70)))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(fb_146, "map", ref _mc190[0], Fn((V _arrowThis189, int _argc182, V s_188, V _a185, V _a186, V _a187, V[] _rest183) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(s_188, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(s_188, 1))).End()));
}, 1, "", true)), "join", ref _mc190[1], ((V)("L")))).End())), ((V)("none")), ((V)("#dfe6ee")), ((V)(2.6))), netG_57);
return default;
}, 1, "drawNet", false);
drawDots_112 = Fn((V _self191, int _argc192, V _a194, V _a195, V _a196, V _a197, V[] _rest193) => {
MC[] _mc202 = _mc;
IC[] _ic198 = _ic;
if (_self191.IsNullish) _self191 = GlobalV;
SetC(dotsEl_111, "innerHTML", ((V)("")), ref _ic198[11]);
{
double i_199 = 0;
i_199 = 0D;
while (true) {
if (!((i_199 < 5D))) break;
V s_201 = default;
s_201 = InvokeC(GV("document", ref _ic198[12]), "createElement", ref _mc202[2], ((V)("span")));
SetC(s_201, "textContent", ((V)((GetIdx(res_90, i_199).IsNullish ? "\u25cb" : (Truthy(GetIdx(res_90, i_199)) ? "\u25cf" : "\u2715")))), ref _ic198[13]);
SetC(GetC(s_201, "style", ref _ic198[14]), "color", ((V)((GetIdx(res_90, i_199).IsNullish ? "#b9a8d6" : (Truthy(GetIdx(res_90, i_199)) ? "#2fb24a" : "#e8483c")))), ref _ic198[15]);
InvokeC(dotsEl_111, "appendChild", ref _mc202[3], s_201);
i_199++;
}
}
return default;
}, 0, "drawDots", false);
place_113 = Fn((V _self203, int _argc204, V _a206, V _a207, V _a208, V _a209, V[] _rest205) => {
MC[] _mc212 = _mc;
IC[] _ic213 = _ic;
Tup k_210 = default;
Tup kk_211 = default;
if (_self203.IsNullish) _self203 = GlobalV;
k_210 = CallT(P_45, V.Undef, kx_106, ((V)(0D)), ((V)(KZ_52)));
InvokeC(keeper_75, "set", ref _mc212[4], k_210.Get(0), ((V)((ToNum(k_210.Get(1)) - (kH_107 * ToNum(k_210.Get(2)))))), ((V)((1.15 * ToNum(k_210.Get(2))))));
InvokeC(keeper_75, "rot", ref _mc212[5], th_108, ((V)(50D)), ((V)(55D)));
InvokeC(keeper_75, "depth", ref _mc212[6], ((V)(1D)));
InvokeC(kShadow_80, "setAttribute", ref _mc212[7], ((V)("cx")), Call(r2_20, V.Undef, k_210.Get(0)));
InvokeC(kShadow_80, "setAttribute", ref _mc212[8], ((V)("cy")), Call(r2_20, V.Undef, k_210.Get(1)));
InvokeC(kShadow_80, "setAttribute", ref _mc212[9], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((0.36 * ToNum(k_210.Get(2))) * (1D - (0.35 * Min(1D, kH_107))))))));
kk_211 = CallT(P_45, V.Undef, GetC(kick_76, "wx", ref _ic213[16]), ((V)(0D)), GetC(kick_76, "wz", ref _ic213[17]));
InvokeC(kick_76, "set", ref _mc212[10], kk_211.Get(0), kk_211.Get(1), ((V)((KS_79 * ToNum(kk_211.Get(2))))));
InvokeC(kick_76, "depth", ref _mc212[11], ((V)(3D)));
InvokeC(pShadow_81, "setAttribute", ref _mc212[12], ((V)("cx")), Call(r2_20, V.Undef, kk_211.Get(0)));
InvokeC(pShadow_81, "setAttribute", ref _mc212[13], ((V)("cy")), Call(r2_20, V.Undef, kk_211.Get(1)));
InvokeC(pShadow_81, "setAttribute", ref _mc212[14], ((V)("rx")), Call(r2_20, V.Undef, ((V)((0.24 * ToNum(kk_211.Get(2)))))));
return default;
}, 0, "place", false);
resetShot_114 = Fn((V _self214, int _argc215, V _a217, V _a218, V _a219, V _a220, V[] _rest216) => {
MC[] _mc222 = _mc;
IC[] _ic221 = _ic;
if (_self214.IsNullish) _self214 = GlobalV;
ball_95 = Lit(ref _sh[2], _ln[2], B0_51.Get(0), B0_51.Get(1), B0_51.Get(2), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)("rest")), ((V)(0D)));
SetC(kick_76, "wx", RUN0_77.Get(0), ref _ic221[18]);
SetC(kick_76, "wz", RUN0_77.Get(1), ref _ic221[19]);
kx_106 = ((V)(0D));
kH_107 = 0D;
th_108 = ((V)(0D));
dv_110 = V.Null;
InvokeC(keeper_75, "play", ref _mc222[15], ((V)("idle")));
InvokeC(kick_76, "play", ref _mc222[16], ((V)("idle")));
phase_92.Set("aim");
outcome_99 = V.Null;
shotS_101 = V.Null;
wind_100 = ((V)(0D));
trail_103 = Arr();
SetC(trailG_62, "innerHTML", ((V)("")), ref _ic221[20]);
skill_98 = ((V)(Min(0.85, (0.3 + (shot_91 * 0.12)))));
InvokeC(ctx_39, "timer", ref _mc222[18], ((V)(ToStrS(GetLen(InvokeC(res_90, "filter", ref _mc222[17], GV("Boolean", ref _ic221[21])))))), ((V)("goal")));
Call(drawDots_112, V.Undef);
return default;
}, 0, "resetShot", false);
stepB_115 = Fn((V _self223, int _argc224, V b_230, V h_231, V t_232, V @out_233, V[] _rest225) => {
MC[] _mc237 = _mc;
IC[] _ic235 = _ic;
V pz_234 = default;
if (_self223.IsNullish) _self223 = GlobalV;
pz_234 = GetC(b_230, "z", ref _ic235[22]);
OpSetC(b_230, "vy", 1, ((V)((G_46 * ToNum(h_231)))), ref _ic235[23]);
OpSetC(b_230, "x", 0, ((V)((ToNum(GetC(b_230, "vx", ref _ic235[24])) * ToNum(h_231)))), ref _ic235[25]);
OpSetC(b_230, "y", 0, ((V)((ToNum(GetC(b_230, "vy", ref _ic235[26])) * ToNum(h_231)))), ref _ic235[27]);
OpSetC(b_230, "z", 0, ((V)((ToNum(GetC(b_230, "vz", ref _ic235[28])) * ToNum(h_231)))), ref _ic235[29]);
if (LtN(GetC(b_230, "y", ref _ic235[30]), BR_50)) {
if (Truthy((@out_233 is var _t236 && !Truthy(_t236) ? _t236 : ((System.Math.Abs(ToNum(GetC(b_230, "vy", ref _ic235[31]))) > 1.2) ? V.True : V.False)))) {
PushC(GetC(@out_233, "ev", ref _ic235[32]), ref _mc237[19], Arr(t_232, ((V)("bounce"))));
}
SetC(b_230, "y", ((V)(BR_50)), ref _ic235[33]);
SetC(b_230, "vy", ((V)((System.Math.Abs(ToNum(GetC(b_230, "vy", ref _ic235[34]))) * 0.45))), ref _ic235[35]);
OpSetC(b_230, "vx", 2, ((V)(0.8)), ref _ic235[36]);
OpSetC(b_230, "vz", 2, ((V)(0.8)), ref _ic235[37]);
}
if (Truthy((((@out_233 is var _t238 && !Truthy(_t238) ? _t238 : (!(Truthy(GetC(@out_233, "tK", ref _ic235[38]))) ? V.True : V.False)) is var _t239 && !Truthy(_t239) ? _t239 : (LtN(pz_234, KZ_52) ? V.True : V.False)) is var _t240 && !Truthy(_t240) ? _t240 : (GeN(GetC(b_230, "z", ref _ic235[39]), KZ_52) ? V.True : V.False)))) {
SetC(@out_233, "tK", t_232, ref _ic235[40]);
SetC(@out_233, "kAt", Arr(GetC(b_230, "x", ref _ic235[41]), GetC(b_230, "y", ref _ic235[42])), ref _ic235[43]);
}
if (((SEqS(GetC(b_230, "st", ref _ic235[44]), "fly") && LtN(pz_234, GZ_47)) && GeN(GetC(b_230, "z", ref _ic235[45]), GZ_47))) {
double ax_241 = 0;
ax_241 = System.Math.Abs(ToNum(GetC(b_230, "x", ref _ic235[46])));
if (Truthy(@out_233)) {
SetC(@out_233, "cross", Arr(GetC(b_230, "x", ref _ic235[47]), GetC(b_230, "y", ref _ic235[48])), ref _ic235[49]);
}
if ((((System.Math.Abs((ax_241 - GW_48)) < (BR_50 + 0.05)) && LtN(GetC(b_230, "y", ref _ic235[50]), (GH_49 + 0.06))) || ((System.Math.Abs((ToNum(GetC(b_230, "y", ref _ic235[51])) - GH_49)) < (BR_50 + 0.05)) && (ax_241 < (GW_48 + 0.06))))) {
SetC(b_230, "vz", ((V)(((-System.Math.Abs(ToNum(GetC(b_230, "vz", ref _ic235[52])))) * 0.5))), ref _ic235[53]);
OpSetC(b_230, "vx", 0, ((V)(((((ax_241 < GW_48) ? (-1D) : 1D) * Sign(ToNum(GetC(b_230, "x", ref _ic235[54])))) * 1.4))), ref _ic235[55]);
SetC(b_230, "st", ((V)("out")), ref _ic235[56]);
if (Truthy(@out_233)) {
PushC(GetC(@out_233, "ev", ref _ic235[58]), ref _mc237[20], Arr(t_232, ((V)(((System.Math.Abs((ToNum(GetC(b_230, "y", ref _ic235[57])) - GH_49)) < 0.2) ? "bar" : "post")))));
SetC(@out_233, "res", ((V)("wood")), ref _ic235[59]);
SetC(@out_233, "tEnd", Add(t_232, ((V)(0.3))), ref _ic235[60]);
}
} else {
if (((ax_241 < GW_48) && LtN(GetC(b_230, "y", ref _ic235[61]), GH_49))) {
SetC(b_230, "st", ((V)("net")), ref _ic235[62]);
if (Truthy(@out_233)) {
PushC(GetC(@out_233, "ev", ref _ic235[63]), ref _mc237[21], Arr(t_232, ((V)("goal"))));
SetC(@out_233, "res", ((V)("goal")), ref _ic235[64]);
SetC(@out_233, "tEnd", Add(t_232, ((V)(0.12))), ref _ic235[65]);
}
} else {
SetC(b_230, "st", ((V)("out")), ref _ic235[66]);
if (Truthy(@out_233)) {
PushC(GetC(@out_233, "ev", ref _ic235[68]), ref _mc237[22], Arr(t_232, ((V)((GeN(GetC(b_230, "y", ref _ic235[67]), GH_49) ? "over" : "wide")))));
SetC(@out_233, "res", ((V)((GeN(GetC(b_230, "y", ref _ic235[69]), GH_49) ? "over" : "wide"))), ref _ic235[70]);
SetC(@out_233, "tEnd", Add(t_232, ((V)(0.22))), ref _ic235[71]);
}
}
}
}
if (SEqS(GetC(b_230, "st", ref _ic235[72]), "net")) {
if (GtN(GetC(b_230, "z", ref _ic235[73]), (GZ_47 + 0.7))) {
SetC(b_230, "z", ((V)((GZ_47 + 0.7))), ref _ic235[74]);
SetC(b_230, "vz", ((V)((-0.3))), ref _ic235[75]);
OpSetC(b_230, "vx", 2, ((V)(0.3)), ref _ic235[76]);
}
if ((System.Math.Abs(ToNum(GetC(b_230, "x", ref _ic235[77]))) > (GW_48 - 0.12))) {
SetC(b_230, "x", ((V)((Sign(ToNum(GetC(b_230, "x", ref _ic235[78]))) * (GW_48 - 0.12)))), ref _ic235[79]);
OpSetC(b_230, "vx", 2, ((V)((-0.3))), ref _ic235[80]);
}
if (GtN(GetC(b_230, "y", ref _ic235[81]), (GH_49 - 0.12))) {
SetC(b_230, "y", ((V)((GH_49 - 0.12))), ref _ic235[82]);
SetC(b_230, "vy", ((V)(((-System.Math.Abs(ToNum(GetC(b_230, "vy", ref _ic235[83])))) * 0.3))), ref _ic235[84]);
}
}
return default;
}, 4, "stepB", false);
sim_116 = Fn((V _self242, int _argc243, V k_249, V a_250, V _a247, V _a248, V[] _rest244) => {
MC[] _mc261 = _mc;
IC[] _ic260 = _ic;
double X_251 = 0;
double Y_252 = 0;
double T_253 = 0;
double dz_254 = 0;
V b_255 = default;
V @out_256 = default;
double n_257 = 0;
if (_self242.IsNullish) _self242 = GlobalV;
X_251 = (ToNum(a_250) * 2.4);
Y_252 = (0.15 + (ToNum(k_249) * 2.35));
T_253 = (0.88 - (0.2 * ToNum(k_249)));
dz_254 = ((GZ_47 + 0.05) - ToNum(B0_51.Get(2)));
b_255 = Lit(ref _sh[3], _ln[3], B0_51.Get(0), B0_51.Get(1), B0_51.Get(2), ((V)(((X_251 - ToNum(B0_51.Get(0))) / T_253))), ((V)((dz_254 / T_253))), ((V)((((Y_252 - ToNum(B0_51.Get(1))) + (((0.5 * G_46) * T_253) * T_253)) / T_253))), ((V)("fly")));
@out_256 = Lit(ref _sh[4], _ln[4], Arr(), Arr(), k_249, a_250, V.Null, V.Null, ((V)(1.3)), ((V)(0D)), V.Null);
n_257 = Round((LIFE_88 / DT_87));
{
double i_258 = 0;
i_258 = 0D;
while (true) {
if (!((i_258 <= n_257))) break;
PushC(GetC(@out_256, "pos", ref _ic260[88]), ref _mc261[23], Arr(GetC(b_255, "x", ref _ic260[85]), GetC(b_255, "y", ref _ic260[86]), GetC(b_255, "z", ref _ic260[87])));
Call(stepB_115, V.Undef, b_255, ((V)(DT_87)), ((V)((i_258 * DT_87))), @out_256);
i_258++;
}
}
return @out_256;
return default;
}, 2, "sim", false);
pullOf_118 = Fn((V _self262, int _argc263, V d_269, V _a266, V _a267, V _a268, V[] _rest264) => {
IC[] _ic271 = _ic;
double len_270 = 0;
if (_self262.IsNullish) _self262 = GlobalV;
len_270 = Hypot(ToNum(GetC(d_269, "x", ref _ic271[89])), ToNum(GetC(d_269, "y", ref _ic271[90])));
if ((LtN(GetC(d_269, "y", ref _ic271[91]), 6D) || (len_270 < 16D))) {
return V.Null;
}
return Lit(ref _sh[5], _ln[5], Call(cl_18, V.Undef, ((V)(((len_270 - 16D) / PULL_86))), ((V)(0D)), ((V)(1D))), Call(cl_18, V.Undef, ((V)((((-ToNum(GetC(d_269, "x", ref _ic271[92]))) / Max(60D, ToNum(GetC(d_269, "y", ref _ic271[93])))) * 0.9))), ((V)((-1.2))), ((V)(1.2))));
return default;
}, 1, "pullOf", false);
drawPath_119 = Fn((V _self272, int _argc273, V S1_279, V _a276, V _a277, V _a278, V[] _rest274) => {
IC[] _ic280 = _ic;
if (_self272.IsNullish) _self272 = GlobalV;
SetC(pathG_66, "innerHTML", ((V)("")), ref _ic280[94]);
SetC(bandG_67, "innerHTML", ((V)("")), ref _ic280[95]);
if (!(Truthy(aim_96))) {
return default;
}
if (Truthy(S1_279)) {
V lx_281 = default;
V ly_282 = default;
lx_281 = ((V)((-1000000000D)));
ly_282 = ((V)(0D));
{
double t_283 = 0;
t_283 = 0.02;
while (true) {
if (!(Le(((V)(t_283)), GetC(S1_279, "tEnd", ref _ic280[96])))) break;
Tup p_285 = default;
Tup s_286 = default;
V r_287 = default;
p_285 = CallT(posAt_117, V.Undef, S1_279, ((V)(t_283)));
s_286 = CallT(P_45, V.Undef, p_285.Get(0), p_285.Get(1), p_285.Get(2));
if ((Hypot((ToNum(s_286.Get(0)) - ToNum(lx_281)), (ToNum(s_286.Get(1)) - ToNum(ly_282))) < 11D)) {
goto _cont284;
}
lx_281 = s_286.Get(0);
ly_282 = s_286.Get(1);
r_287 = Call(cl_18, V.Undef, ((V)(((3.4 * ToNum(s_286.Get(2))) / 150D))), ((V)(1.8)), ((V)(3.6)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[6], _ln[6], Call(r2_20, V.Undef, s_286.Get(0)), Call(r2_20, V.Undef, s_286.Get(1)), Call(r2_20, V.Undef, Add(r_287, ((V)(1.1)))), ((V)("#1e1430")), ((V)(0.3))), pathG_66);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[7], _ln[7], Call(r2_20, V.Undef, s_286.Get(0)), Call(r2_20, V.Undef, s_286.Get(1)), Call(r2_20, V.Undef, r_287), ((V)("#ffffff"))), pathG_66);
_cont284: ;
t_283 = (t_283 + (1D / 240D));
}
}
if (Truthy(GetC(S1_279, "cross", ref _ic280[97]))) {
Tup c_288 = default;
double r_289 = 0;
c_288 = CallT(P_45, V.Undef, GetI(GetC(S1_279, "cross", ref _ic280[98]), 0), GetI(GetC(S1_279, "cross", ref _ic280[99]), 1), ((V)(GZ_47)));
r_289 = ((BR_50 * ToNum(c_288.Get(2))) + 3D);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[8], _ln[8], Call(r2_20, V.Undef, c_288.Get(0)), Call(r2_20, V.Undef, c_288.Get(1)), Call(r2_20, V.Undef, ((V)((r_289 + 1.2)))), ((V)("none")), ((V)("#1e1430")), ((V)(3.6)), ((V)(0.25))), pathG_66);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[9], _ln[9], Call(r2_20, V.Undef, c_288.Get(0)), Call(r2_20, V.Undef, c_288.Get(1)), Call(r2_20, V.Undef, ((V)(r_289))), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), pathG_66);
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(aim_96, "x0", ref _ic280[100]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_96, "y0", ref _ic280[101]))).S("L").V(Call(r2_20, V.Undef, GetC(aim_96, "x", ref _ic280[102]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_96, "y", ref _ic280[103]))).End())), ((V)("#ffffff")), ((V)(3D)), ((V)("2 6")), ((V)("round")), ((V)(0.8))), bandG_67);
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[11], _ln[11], Call(r2_20, V.Undef, GetC(aim_96, "x0", ref _ic280[104])), Call(r2_20, V.Undef, GetC(aim_96, "y0", ref _ic280[105])), ((V)(6D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)((Truthy(S1_279) ? 0.85 : 0.6)))), bandG_67);
if (Truthy(S1_279)) {
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[12], _ln[12], Call(r2_20, V.Undef, GetC(aim_96, "x", ref _ic280[106])), Call(r2_20, V.Undef, GetC(aim_96, "y", ref _ic280[107])), ((V)(9D)), ((V)("#5cc2ff")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), bandG_67);
}
return default;
}, 1, "drawPath", false);
segD_125 = Fn((V _self290, int _argc291, V p_297, V a_298, V b_299, V _a296, V[] _rest292) => {
double vx_300 = 0;
double vy_301 = 0;
V u_302 = default;
if (_self290.IsNullish) _self290 = GlobalV;
vx_300 = (ToNum(GetI(b_299, 0)) - ToNum(GetI(a_298, 0)));
vy_301 = (ToNum(GetI(b_299, 1)) - ToNum(GetI(a_298, 1)));
u_302 = Call(cl_18, V.Undef, ((V)(((((ToNum(GetI(p_297, 0)) - ToNum(GetI(a_298, 0))) * vx_300) + ((ToNum(GetI(p_297, 1)) - ToNum(GetI(a_298, 1))) * vy_301)) / ((vx_300 * vx_300) + (vy_301 * vy_301))))), ((V)(0D)), ((V)(1D)));
return ((V)(Hypot(((ToNum(GetI(p_297, 0)) - ToNum(GetI(a_298, 0))) - (vx_300 * ToNum(u_302))), ((ToNum(GetI(p_297, 1)) - ToNum(GetI(a_298, 1))) - (vy_301 * ToNum(u_302))))));
return default;
}, 3, "segD", false);
clear_126 = Fn((V _self303, int _argc304, V bp_310, V x_311, V h_312, V t_313, V[] _rest305) => {
V pv_315 = default;
Tup u_316 = default;
V a_317 = default;
V b_318 = default;
V s_314 = default;
if (_self303.IsNullish) _self303 = GlobalV;
s_314 = (_argc304 > 4 ? _rest305[0] : V.Undef);
pv_315 = Call(pivOf_123, V.Undef, x_311, h_312);
u_316 = new Tup(((V)(FdLibm.Sin((ToNum(t_313) * D2R_120)))), ((V)(FdLibm.Cos((ToNum(t_313) * D2R_120)))));
a_317 = Arr(((V)((ToNum(GetI(pv_315, 0)) - (ToNum(u_316.Get(0)) * PIV_121)))), ((V)((ToNum(GetI(pv_315, 1)) - (ToNum(u_316.Get(1)) * PIV_121)))));
b_318 = Arr(Add(GetI(pv_315, 0), ((V)((ToNum(u_316.Get(0)) * 0.62)))), Add(GetI(pv_315, 1), ((V)((ToNum(u_316.Get(1)) * 0.62)))));
return ((V)((Min((ToNum(Call(segD_125, V.Undef, bp_310, a_317, b_318)) - 0.4), (Truthy(s_314) ? (Hypot((ToNum(GetI(bp_310, 0)) - ToNum(CallT(pawOf_124, V.Undef, pv_315, s_314, t_313).Get(0))), (ToNum(GetI(bp_310, 1)) - ToNum(CallT(pawOf_124, V.Undef, pv_315, s_314, t_313).Get(1)))) - 0.12) : 9D)) - BR_50)));
return default;
}, 5, "clear", false);
reachFor_127 = FnTup((V _self319, int _argc320, V bp_326, V s_327, V _a324, V _a325, V[] _rest321) => {
V dy_328 = default;
double dx_329 = 0;
Tup pv_330 = default;
double phi_331 = 0;
double t_332 = 0;
double h_333 = 0;
if (_self319.IsNullish) _self319 = GlobalV;
dy_328 = Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_326, 1)) - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_326, 1)) - 0.12))), ((V)((PIV_121 + 0.06))), ((V)(1.34))))))), ((V)((-0.5))), ((V)(0.38)));
dx_329 = (ToNum(s_327) * System.Math.Sqrt(((REACH_122 * REACH_122) - (ToNum(dy_328) * ToNum(dy_328)))));
pv_330 = new Tup(((V)((ToNum(GetI(bp_326, 0)) - dx_329))), ((V)((ToNum(GetI(bp_326, 1)) - ToNum(dy_328)))));
phi_331 = (FdLibm.Atan2(ToNum(dy_328), dx_329) / D2R_120);
t_332 = (LtN(s_327, 0D) ? (180D - phi_331) : (-phi_331));
t_332 = (((t_332 + 540D) % 360D) - 180D);
h_333 = (ToNum(pv_330.Get(1)) - PIV_121);
if (((((System.Math.Abs(t_332) > 56D) || (h_333 < (-0.01))) || (h_333 > 0.92)) || (System.Math.Abs((ToNum(pv_330.Get(0)) - kx0_109)) > 1.45))) {
return Tup.Of(V.Null);
}
return new Tup(pv_330.Get(0), ((V)(Max(0D, h_333))), ((V)(t_332)));
return default;
}, 2, "reachFor", false);
plan_128 = Fn((V _self334, int _argc335, V S1_341, V _a338, V _a339, V _a340, V[] _rest336) => {
MC[] _mc352 = _mc;
IC[] _ic349 = _ic;
V tK_342 = default;
V bp_343 = default;
V onT_344 = default;
double side_345 = 0;
double corner_346 = 0;
V read_347 = default;
V p_348 = default;
if (_self334.IsNullish) _self334 = GlobalV;
tK_342 = (GetC(S1_341, "tK", ref _ic349[108]) is var _t350 && Truthy(_t350) ? _t350 : ((V)(0.7)));
bp_343 = (GetC(S1_341, "kAt", ref _ic349[109]) is var _t351 && Truthy(_t351) ? _t351 : Arr(((V)((ToNum(GetC(S1_341, "a", ref _ic349[110])) * 2.2))), ((V)(0.8))));
onT_344 = (SEqS(GetC(S1_341, "res", ref _ic349[111]), "goal") ? V.True : V.False);
side_345 = ((System.Math.Abs((ToNum(GetI(bp_343, 0)) - kx0_109)) < 0.32) ? 0D : Sign((ToNum(GetI(bp_343, 0)) - kx0_109)));
corner_346 = ((ToNum(Call(cl_18, V.Undef, ((V)(((System.Math.Abs(ToNum(GetI(bp_343, 0))) - 0.9) / 0.9))), ((V)(0D)), ((V)(1D)))) * 0.5) + (ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(GetI(bp_343, 1)) - 1.1) / 0.6))), ((V)(0D)), ((V)(1D)))) * 0.35));
read_347 = (Lt(InvokeC(GV("Math", ref _ic349[112]), "random", ref _mc352[24]), skill_98) ? V.True : V.False);
p_348 = V.Null;
if (Truthy((read_347 is var _t353 && !Truthy(_t353) ? _t353 : ((V)(side_345))))) {
V r_354 = default;
r_354 = Call(reachFor_127, V.Undef, bp_343, ((V)(side_345)));
if (Truthy((r_354 is var _t355 && !Truthy(_t355) ? _t355 : (GtN(InvokeC(GV("Math", ref _ic349[113]), "random", ref _mc352[25]), corner_346) ? V.True : V.False)))) {
p_348 = Lit(ref _sh[13], _ln[13], ((V)("save")), ((V)(side_345)), GetI(r_354, 0), GetI(r_354, 1), GetI(r_354, 2));
} else {
V r2__356 = default;
r2__356 = ((r_354 is var _t357 && Truthy(_t357) ? _t357 : Call(reachFor_127, V.Undef, Arr(((V)(((kx0_109 + (side_345 * 1.45)) + ((side_345 * REACH_122) * 0.8)))), Call(cl_18, V.Undef, GetI(bp_343, 1), ((V)(0.3)), ((V)(1.6)))), ((V)(side_345)))) is var _t358 && Truthy(_t358) ? _t358 : Arr(((V)((kx0_109 + (side_345 * 1.1)))), ((V)(0.25)), ((V)((side_345 * 30D)))));
p_348 = Lit(ref _sh[14], _ln[14], ((V)("beaten")), ((V)(side_345)), ((V)((ToNum(GetI(r2__356, 0)) - (side_345 * 0.55)))), GetI(r2__356, 1), GetI(r2__356, 2));
}
} else {
if (Truthy((read_347 is var _t359 && Truthy(_t359) ? _t359 : (LtN(InvokeC(GV("Math", ref _ic349[114]), "random", ref _mc352[26]), 0.3) ? V.True : V.False)))) {
p_348 = Lit(ref _sh[15], _ln[15], ((V)("stay")), ((V)(0D)), ((V)((kx0_109 + ((ToNum(GetI(bp_343, 0)) - kx0_109) * 0.3)))), Call(cl_18, V.Undef, ((V)((ToNum(GetI(bp_343, 1)) - 0.9))), ((V)(0.05)), ((V)(0.55))), ((V)(0D)));
} else {
double s_360 = 0;
s_360 = (LtN(InvokeC(GV("Math", ref _ic349[115]), "random", ref _mc352[27]), 0.5) ? (-1D) : 1D);
p_348 = Lit(ref _sh[16], _ln[16], ((V)("guess")), ((V)(s_360)), ((V)((kx0_109 + (s_360 * 1D)))), ((V)(0.22)), ((V)((s_360 * 34D))));
}
}
if (!SEqS(GetC(p_348, "kind", ref _ic349[116]), "save")) {
V c_361 = default;
double n_362 = 0;
c_361 = Call(clear_126, V.Undef, bp_343, GetC(p_348, "x", ref _ic349[117]), GetC(p_348, "h", ref _ic349[118]), GetC(p_348, "t", ref _ic349[119]), GetC(p_348, "s", ref _ic349[120]));
n_362 = 0D;
if (SEqS(GetC(p_348, "kind", ref _ic349[121]), "beaten")) {
while ((LtN(c_361, 0.12) && (n_362++ < 12D))) {
OpSetC(p_348, "x", 1, ((V)((ToNum(GetC(p_348, "s", ref _ic349[122])) * 0.08))), ref _ic349[123]);
c_361 = Call(clear_126, V.Undef, bp_343, GetC(p_348, "x", ref _ic349[124]), GetC(p_348, "h", ref _ic349[125]), GetC(p_348, "t", ref _ic349[126]), GetC(p_348, "s", ref _ic349[127]));
}
} else {
if (LtN(c_361, 0.05)) {
SetC(p_348, "kind", ((V)("block")), ref _ic349[128]);
}
}
}
if ((!(Truthy(onT_344)) && SEqS(GetC(p_348, "kind", ref _ic349[129]), "save"))) {
SetC(p_348, "kind", ((V)("tip")), ref _ic349[130]);
}
SetC(p_348, "tK", tK_342, ref _ic349[131]);
SetC(p_348, "bp", bp_343, ref _ic349[132]);
SetC(p_348, "t0", ((V)((0.12 + (ToNum(InvokeC(GV("Math", ref _ic349[133]), "random", ref _mc352[28])) * 0.08)))), ref _ic349[134]);
SetC(p_348, "dur", ((V)(Max(0.28, (ToNum(tK_342) - ToNum(GetC(p_348, "t0", ref _ic349[135])))))), ref _ic349[136]);
return p_348;
return default;
}, 1, "plan", false);
rigPaw_129 = FnTup((V _self363, int _argc364, V s_370, V _a367, V _a368, V _a369, V[] _rest365) => {
IC[] _ic381 = _ic;
V I_371 = default;
V w_372 = default;
V sz_373 = default;
double left_374 = 0;
double top_375 = 0;
Tup q_376 = default;
Tup o_377 = default;
double r_378 = 0;
double dx_379 = 0;
double dy_380 = 0;
if (_self363.IsNullish) _self363 = GlobalV;
I_371 = GetC(keeper_75, "I", ref _ic381[137]);
w_372 = ((I_371 is var _t382 && !Truthy(_t382) ? _t382 : GetC(I_371, "W", ref _ic381[138])) is var _t383 && !Truthy(_t383) ? _t383 : (LtN(s_370, 0D) ? GetC(GetC(I_371, "W", ref _ic381[139]), "pawL", ref _ic381[140]) : (GtN(s_370, 0D) ? GetC(GetC(I_371, "W", ref _ic381[141]), "pawR", ref _ic381[142]) : V.Null)));
sz_373 = GetC(keeper_75, "size", ref _ic381[143]);
left_374 = (ToNum(GetC(keeper_75, "x", ref _ic381[144])) - (ToNum(sz_373) / 2D));
top_375 = (ToNum(GetC(keeper_75, "y", ref _ic381[145])) - (ToNum(sz_373) * 0.93));
q_376 = (Truthy((w_372 is var _t384 && !Truthy(_t384) ? _t384 : (IsFiniteV(GetI(w_372, 0)) ? V.True : V.False))) ? new Tup(((V)((left_374 + ((ToNum(GetI(w_372, 0)) / 100D) * ToNum(sz_373))))), ((V)((top_375 + ((ToNum(GetI(w_372, 1)) / 100D) * ToNum(sz_373)))))) : new Tup(((V)((left_374 + (ToNum(sz_373) * 0.5)))), ((V)((top_375 + (ToNum(sz_373) * 0.55))))));
o_377 = new Tup(((V)((left_374 + (ToNum(sz_373) * 0.5)))), ((V)((top_375 + (ToNum(sz_373) * 0.55)))));
r_378 = (ToNum(th_108) * D2R_120);
dx_379 = (ToNum(q_376.Get(0)) - ToNum(o_377.Get(0)));
dy_380 = (ToNum(q_376.Get(1)) - ToNum(o_377.Get(1)));
return CallT(toW_54, V.Undef, ((V)((ToNum(Add(o_377.Get(0), ((V)((dx_379 * FdLibm.Cos(r_378)))))) - (dy_380 * FdLibm.Sin(r_378))))), Add(Add(o_377.Get(1), ((V)((dx_379 * FdLibm.Sin(r_378))))), ((V)((dy_380 * FdLibm.Cos(r_378))))), ((V)(KZ_52)));
return default;
}, 1, "rigPaw", false);
release_130 = Fn((V _self385, int _argc386, V k_392, V a_393, V S0_394, V _a391, V[] _rest387) => {
MC[] _mc398 = _mc;
IC[] _ic395 = _ic;
if (_self385.IsNullish) _self385 = GlobalV;
if (!string.Equals(phase_92.Str, "aim")) {
return default;
}
shotS_101 = (Truthy(((S0_394 is var _t396 && !Truthy(_t396) ? _t396 : (SEq(GetC(S0_394, "k", ref _ic395[146]), k_392) ? V.True : V.False)) is var _t397 && !Truthy(_t397) ? _t397 : (SEq(GetC(S0_394, "a", ref _ic395[147]), a_393) ? V.True : V.False))) ? S0_394 : Call(sim_116, V.Undef, k_392, a_393));
aim_96 = V.Null;
Call(drawPath_119, V.Undef, V.Null);
phase_92.Set("run");
ph0_93 = tNow_94;
runFrom_97 = Arr(GetC(kick_76, "wx", ref _ic395[148]), GetC(kick_76, "wz", ref _ic395[149]));
InvokeC(SFX_22, "tap", ref _mc398[29]);
return default;
}, 3, "release", false);
launch_131 = Fn((V _self399, int _argc400, V _a402, V _a403, V _a404, V _a405, V[] _rest401) => {
MC[] _mc408 = _mc;
IC[] _ic407 = _ic;
Tup s_406 = default;
if (_self399.IsNullish) _self399 = GlobalV;
SetC(ball_95, "st", ((V)("fly")), ref _ic407[150]);
SetC(ball_95, "S", shotS_101, ref _ic407[151]);
SetC(ball_95, "tl", tNow_94, ref _ic407[152]);
SetC(ball_95, "fired", ((V)(0D)), ref _ic407[153]);
SetC(ball_95, "live", ((V)(0D)), ref _ic407[154]);
SetC(ball_95, "snap", V.Null, ref _ic407[155]);
kickT_104 = tNow_94;
InvokeC(SFX_22, "thud", ref _mc408[30]);
Call(GV("setTimeout", ref _ic407[158]), V.Undef, GetC(SFX_22, "whoosh", ref _ic407[157]), ((V)(40D)));
s_406 = CallT(P_45, V.Undef, GetC(ball_95, "x", ref _ic407[159]), GetC(ball_95, "y", ref _ic407[160]), GetC(ball_95, "z", ref _ic407[161]));
Invoke(ctx_39, "burst", s_406.Get(0), Add(s_406.Get(1), ((V)(4D))), ((V)("dust")), ((V)(7D)), Lit(ref _sh[17], _ln[17], ((V)(70D)), ((V)(0.6)), fxG_64));
Invoke(ctx_39, "burst", s_406.Get(0), s_406.Get(1), ((V)("star")), ((V)(6D)), Lit(ref _sh[18], _ln[18], ((V)(150D)), ((V)(0.45)), fxG_64, ((V)("#fff6c8"))));
dv_110 = Call(plan_128, V.Undef, shotS_101);
SetC(dv_110, "at", tNow_94, ref _ic407[162]);
SetC(dv_110, "from", Arr(kx_106, ((V)(kH_107)), th_108), ref _ic407[163]);
phase_92.Set("fly");
return default;
}, 0, "launch", false);
settle_132 = Fn((V _self409, int _argc410, V goal_416, V txt_417, V col_418, V _a415, V[] _rest411) => {
MC[] _mc420 = _mc;
IC[] _ic419 = _ic;
if (_self409.IsNullish) _self409 = GlobalV;
if (Truthy(outcome_99)) {
return default;
}
outcome_99 = ((V)((Truthy(goal_416) ? "goal" : "miss")));
SetIdx(res_90, shot_91, ((V)((Truthy(goal_416) ? 1D : 0D))));
Call(drawDots_112, V.Undef);
phase_92.Set("after");
ph0_93 = tNow_94;
InvokeC(ctx_39, "timer", ref _mc420[32], ((V)(ToStrS(GetLen(InvokeC(res_90, "filter", ref _mc420[31], GV("Boolean", ref _ic419[164])))))), ((V)("goal")));
if (!(Truthy(goal_416))) {
InvokeC(ctx_39, "hearts", ref _mc420[33], ((V)(Max(0D, (ToNum((GetC(ctx_39, "heartsLeft", ref _ic419[166]).IsNullish ? ((V)(3D)) : GetC(ctx_39, "heartsLeft", ref _ic419[165]))) - 1D)))));
}
if (Truthy(goal_416)) {
double pts_421 = 0;
V corner_422 = default;
V top_423 = default;
Tup g_424 = default;
pts_421 = 100D;
corner_422 = ((System.Math.Abs(ToNum(GetC(ball_95, "x", ref _ic419[167]))) > 1.2) ? V.True : V.False);
top_423 = (GtN(GetC(ball_95, "y", ref _ic419[168]), 1.25) ? V.True : V.False);
if (Truthy(corner_422)) {
pts_421 = (pts_421 + 50D);
}
if (Truthy(top_423)) {
pts_421 = (pts_421 + 50D);
}
g_424 = CallT(P_45, V.Undef, GetC(ball_95, "x", ref _ic419[169]), GetC(ball_95, "y", ref _ic419[170]), ((V)(GZ_47)));
Invoke(ctx_39, "add", ((V)(pts_421)), ((V)((ToNum(W_42) / 2D))), ((V)((ToNum(H_43) * 0.42))), ((V)(JsStrBuf.Begin().S((Truthy((corner_422 is var _t425 && !Truthy(_t425) ? _t425 : top_423)) ? "Top corner! " : (Truthy(corner_422) ? "Corner! " : (Truthy(top_423) ? "Top shelf! " : "Goal! ")))).S("+").N(pts_421).End())), ((V)("#ffe36e")));
Invoke(ctx_39, "burst", g_424.Get(0), g_424.Get(1), ((V)("confetti")), ((V)(22D)), Lit(ref _sh[19], _ln[19], ((V)(170D)), fxG_64));
InvokeC(SFX_22, "score", ref _mc420[34]);
InvokeC(kick_76, "play", ref _mc420[35], ((V)("happy")));
InvokeC(keeper_75, "play", ref _mc420[36], ((V)("surprised")));
} else {
Invoke(ctx_39, "toast", txt_417, ((V)((ToNum(W_42) / 2D))), ((V)((ToNum(H_43) * 0.42))), (col_418 is var _t426 && Truthy(_t426) ? _t426 : ((V)("#ffffff"))), (true ? V.True : V.False));
InvokeC(SFX_22, "miss", ref _mc420[37]);
if (SEqS(txt_417, "Saved!")) {
InvokeC(keeper_75, "play", ref _mc420[38], ((V)("happy")));
}
InvokeC(kick_76, "play", ref _mc420[39], ((V)("surprised")));
}
return default;
}, 3, "settle", false);
{ V _t427 = ctx_39;
if (_t427.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t427));
{ V _t428 = Get(_t427, "bg");
bg_40 = _t428; }
{ V _t429 = Get(_t427, "fg");
fg_41 = _t429; }
{ V _t430 = Get(_t427, "W");
W_42 = _t430; }
{ V _t431 = Get(_t427, "H");
H_43 = _t431; } }
CAM_44 = Arr(((V)(4D)), ((V)(0.984)), ((V)(144D)), ((V)(198D)));
P_45 = InvokeSpread(YG_16, "cam", new ArrBuilder().Spread(CAM_44).V);
G_46 = 9.8;
GZ_47 = 7D;
GW_48 = 1.9;
GH_49 = 1.9;
BR_50 = 0.11;
B0_51 = new Tup(((V)(0D)), ((V)(BR_50)), ((V)(1D)));
KZ_52 = (GZ_47 - 0.45);
SM_53 = GetC(YG_16, "SM", ref _ic432[171]);
toW_54 = FnTup((V _arrowThis442, int _argc433, V sx_439, V sy_440, V z_441, V _a438, V[] _rest434) => {
double k_443 = 0;
k_443 = ((ToNum(GetI(CAM_44, 0)) / ToNum(Add(GetI(CAM_44, 0), z_441))) * ToNum(GetI(CAM_44, 3)));
return new Tup(((V)(((ToNum(sx_439) - (ToNum(W_42) / 2D)) / k_443))), ((V)((ToNum(GetI(CAM_44, 1)) - ((ToNum(sy_440) - ToNum(GetI(CAM_44, 2))) / k_443)))));
return default;
}, 3, "", true);
InvokeC(YG_16, "yard", ref _mc444[40], bg_40, Lit(ref _sh[20], _ln[20], GetI(CAM_44, 2)));
line_55 = Fn((V _arrowThis455, int _argc445, V pts_451, V w_452, V p_453, V op_454, V[] _rest446) => {
MC[] _mc465 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[21], _ln[21], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_451, "map", ref _mc465[41], Fn((V _arrowThis463, int _argc456, V q_462, V _a459, V _a460, V _a461, V[] _rest457) => {
Tup s_464 = default;
s_464 = CallT(P_45, V.Undef, GetI(q_462, 0), ((V)(0D)), GetI(q_462, 1));
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_464.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_464.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc465[42], ((V)("L")))).End())), ((V)("none")), ((V)("#ffffff")), (w_452 is var _t466 && Truthy(_t466) ? _t466 : ((V)(2.5))), (op_454 is var _t467 && Truthy(_t467) ? _t467 : ((V)(0.9))), ((V)("round"))), (p_453 is var _t468 && Truthy(_t468) ? _t468 : bg_40));
}, 4, "", true);
{
double i_469 = 0;
i_469 = 0D;
while (true) {
if (!((i_469 < 9D))) break;
double z0_471 = 0;
V a_472 = default;
V b_473 = default;
V c_474 = default;
V d_475 = default;
z0_471 = ((-1.2) + (i_469 * 1.1));
a_472 = Call(P_45, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)(z0_471)));
b_473 = Call(P_45, V.Undef, ((V)(14D)), ((V)(0D)), ((V)(z0_471)));
c_474 = Call(P_45, V.Undef, ((V)(14D)), ((V)(0D)), ((V)((z0_471 + 0.55))));
d_475 = Call(P_45, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)((z0_471 + 0.55))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[22], _ln[22], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_472, b_473, c_474, d_475), "map", ref _mc444[43], Fn((V _arrowThis483, int _argc476, V s_482, V _a479, V _a480, V _a481, V[] _rest477) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(s_482, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(s_482, 1))).End()));
}, 1, "", true)), "join", ref _mc444[44], ((V)("L")))).S("Z").End())), ((V)("#ffffff")), ((V)(0.07))), bg_40);
i_469++;
}
}
Call(line_55, V.Undef, Arr(Arr(((V)((-6D))), ((V)(GZ_47))), Arr(((V)(6D)), ((V)(GZ_47)))));
Call(line_55, V.Undef, Arr(Arr(((V)((-3.1))), ((V)(GZ_47))), Arr(((V)((-3.1))), ((V)((GZ_47 - 2.2)))), Arr(((V)(3.1)), ((V)((GZ_47 - 2.2)))), Arr(((V)(3.1)), ((V)(GZ_47)))));
Call(line_55, V.Undef, Arr(Arr(((V)((-2.4))), ((V)(GZ_47))), Arr(((V)((-2.4))), ((V)((GZ_47 - 0.8)))), Arr(((V)(2.4)), ((V)((GZ_47 - 0.8)))), Arr(((V)(2.4)), ((V)(GZ_47)))), ((V)(2D)), bg_40, ((V)(0.7)));
Call(line_55, V.Undef, Arr(Arr(((V)((-5.2))), ((V)(GZ_47))), Arr(((V)((-5.2))), ((V)((-1.2))))), ((V)(2D)), bg_40, ((V)(0.5)));
Call(line_55, V.Undef, Arr(Arr(((V)(5.2)), ((V)(GZ_47))), Arr(((V)(5.2)), ((V)((-1.2))))), ((V)(2D)), bg_40, ((V)(0.5)));
{
JsStrBuf d_484 = null;
d_484 = JsStrBuf.Local("");
{
double i_485 = 0;
i_485 = 0D;
while (true) {
if (!((i_485 <= 18D))) break;
double a_487 = 0;
Tup s_488 = default;
a_487 = ((System.Math.PI * i_485) / 18D);
s_488 = CallT(P_45, V.Undef, ((V)((FdLibm.Cos(a_487) * 1.1))), ((V)(0D)), ((V)(((GZ_47 - 2.2) - (FdLibm.Sin(a_487) * 0.7)))));
d_484.S((NumTruthy(i_485) ? "L" : "M")).V(Call(r2_20, V.Undef, s_488.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_488.Get(1)));
i_485++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[23], _ln[23], ((V)(d_484.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(2.2)), ((V)(0.8))), bg_40);
}
spot_56 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(0D)), B0_51.Get(2));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[24], _ln[24], spot_56.Get(0), spot_56.Get(1), ((V)(9D)), ((V)(2.6)), ((V)("#ffffff")), ((V)(0.9))), bg_40);
netG_57 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
shG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
postG_59 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_41);
ballSlotBack_60 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_40);
ballL_61 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[25], _ln[25], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_42).S(" ").V(H_43).End())), ((V)("yg-layer")), ((V)("none")), ((V)("pointer-events:none;z-index:2"))), GetC(fg_41, "parentNode", ref _ic432[172]));
trailG_62 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
ballSlot_63 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
fxG_64 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, ballL_61);
aimL_65 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[26], _ln[26], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_42).S(" ").V(H_43).End())), ((V)("yg-layer")), ((V)("none")), ((V)("pointer-events:none;z-index:4"))), GetC(fg_41, "parentNode", ref _ic432[173]));
pathG_66 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, aimL_65);
bandG_67 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, aimL_65);
NX_68 = 18D;
NY_69 = 9D;
ND_70 = 1.1;
bulge_71 = Lit(ref _sh[27], _ln[27], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-9D))));
{
Tup a_489 = default;
Tup b_490 = default;
Tup c_491 = default;
Tup d_492 = default;
double w_493 = 0;
V pth_494 = default;
a_489 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(0D)), ((V)(GZ_47)));
b_490 = CallT(P_45, V.Undef, ((V)((-GW_48))), ((V)(GH_49)), ((V)(GZ_47)));
c_491 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(GH_49)), ((V)(GZ_47)));
d_492 = CallT(P_45, V.Undef, ((V)(GW_48)), ((V)(0D)), ((V)(GZ_47)));
w_493 = (0.08 * ToNum(a_489.Get(2)));
pth_494 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_489.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_489.Get(1))).S("L").V(Call(r2_20, V.Undef, b_490.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_490.Get(1))).S("L").V(Call(r2_20, V.Undef, c_491.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_491.Get(1))).S("L").V(Call(r2_20, V.Undef, d_492.Get(0))).S(" ").V(Call(r2_20, V.Undef, d_492.Get(1))).End()));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[28], _ln[28], pth_494, ((V)("none")), ((V)("#c9d2dc")), Call(r2_20, V.Undef, ((V)((w_493 + 1.6)))), ((V)("round"))), postG_59);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[29], _ln[29], pth_494, ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)(w_493))), ((V)("round"))), postG_59);
}
kp_73 = InvokeC(ctx_39, "opponent", ref _mc444[45]);
kpName_74 = InvokeC(ctx_39, "nameOf", ref _mc444[46], kp_73);
keeper_75 = InvokeC(ctx_39, "creature", ref _mc444[47], kp_73, Lit(ref _sh[30], _ln[30], ((V)(0D))));
kick_76 = InvokeC(ctx_39, "creature", ref _mc444[48], GetC(ctx_39, "playerKey", ref _ic432[174]), Lit(ref _sh[31], _ln[31], ((V)(160D))));
RUN0_77 = new Tup(((V)((-1D))), ((V)((-0.25))));
KICKAT_78 = new Tup(((V)((-0.45))), ((V)(0.8)));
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
RUN_89 = 760D;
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
dotsEl_111 = InvokeC(GV("document", ref _ic432[175]), "createElement", ref _mc444[49], ((V)("div")));
SetC(dotsEl_111, "className", ((V)("yg-pill")), ref _ic432[176]);
SetC(GetC(dotsEl_111, "style", ref _ic432[177]), "cssText", ((V)("position:absolute;left:50%;top:12.5%;transform:translateX(-50%);display:flex;gap:6px;padding:6px 10px;font-size:14px;")), ref _ic432[178]);
posAt_117 = FnTup((V _arrowThis503, int _argc495, V S1_501, V t_502, V _a499, V _a500, V[] _rest496) => {
IC[] _ic509 = _ic;
V f_504 = default;
double i_505 = 0;
double u_506 = 0;
V A_507 = default;
V B_508 = default;
f_504 = Call(cl_18, V.Undef, ((V)((ToNum(t_502) / DT_87))), ((V)(0D)), ((V)((ToNum(GetLen(GetC(S1_501, "pos", ref _ic509[179]))) - 1.001))));
i_505 = System.Math.Floor(ToNum(f_504));
u_506 = (ToNum(f_504) - i_505);
A_507 = GetIdx(GetC(S1_501, "pos", ref _ic509[180]), i_505);
B_508 = GetIdx(GetC(S1_501, "pos", ref _ic509[181]), (i_505 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetI(A_507, 0), GetI(B_508, 0), ((V)(u_506))), Call(lerp_19, V.Undef, GetI(A_507, 1), GetI(B_508, 1), ((V)(u_506))), Call(lerp_19, V.Undef, GetI(A_507, 2), GetI(B_508, 2), ((V)(u_506))));
return default;
}, 2, "", true);
D2R_120 = (System.Math.PI / 180D);
PIV_121 = 0.44;
REACH_122 = 0.7;
pivOf_123 = FnTup((V _arrowThis518, int _argc510, V x_516, V h_517, V _a514, V _a515, V[] _rest511) => {
return new Tup(x_516, Add(h_517, ((V)(PIV_121))));
}, 2, "", true);
pawOf_124 = FnTup((V _arrowThis528, int _argc519, V pv_525, V s_526, V t_527, V _a524, V[] _rest520) => {
double ph_529 = 0;
ph_529 = ((LtN(s_526, 0D) ? (180D - ToNum(t_527)) : (-ToNum(t_527))) * D2R_120);
return new Tup(Add(GetI(pv_525, 0), ((V)((FdLibm.Cos(ph_529) * REACH_122)))), Add(GetI(pv_525, 1), ((V)((FdLibm.Sin(ph_529) * REACH_122)))));
return default;
}, 3, "", true);
kickKey_133 = Fn((V _arrowThis538, int _argc530, V k_536, V a_537, V _a534, V _a535, V[] _rest531) => {
if (string.Equals(phase_92.Str, "aim")) {
Call(release_130, V.Undef, k_536, a_537);
}
return (true ? V.True : V.False);
return default;
}, 2, "", true);
api_134 = NewObj(14).Put("start", Fn((V _self539, int _argc540, V _a542, V _a543, V _a544, V _a545, V[] _rest541) => {
MC[] _mc547 = _mc;
IC[] _ic546 = _ic;
if (_self539.IsNullish) _self539 = GlobalV;
shot_91 = 0D;
SetC(res_90, "length", ((V)(0D)), ref _ic546[182]);
InvokeC(ctx_39, "setScore", ref _mc547[50], ((V)(0D)));
InvokeC(ctx_39, "hearts", ref _mc547[51], ((V)(3D)));
aim_96 = V.Null;
Call(resetShot_114, V.Undef);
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
pp_574 = (GetC(aim_96, "force", ref _ic576[195]) is var _t577 && Truthy(_t577) ? _t577 : Call(pullOf_118, V.Undef, Lit(ref _sh[36], _ln[36], ((V)((ToNum(GetC(aim_96, "x", ref _ic576[196])) - ToNum(GetC(aim_96, "x0", ref _ic576[197]))))), ((V)((ToNum(GetC(aim_96, "y", ref _ic576[198])) - ToNum(GetC(aim_96, "y0", ref _ic576[199]))))))));
S0_575 = GetC(aim_96, "S", ref _ic576[200]);
if ((!(Truthy(pp_574)) || !string.Equals(phase_92.Str, "aim"))) {
aim_96 = V.Null;
Call(drawPath_119, V.Undef, V.Null);
return default;
}
Call(release_130, V.Undef, GetC(pp_574, "k", ref _ic576[201]), GetC(pp_574, "a", ref _ic576[202]), S0_575);
return default;
}, 1, "up", false)).Put("key", Fn((V _self578, int _argc579, V k_585, V dn_586, V _a583, V _a584, V[] _rest580) => {
if (_self578.IsNullish) _self578 = GlobalV;
if (!(Truthy(dn_586))) {
return default;
}
if ((SEqS(k_585, "ArrowUp") || SEqS(k_585, " "))) {
return Call(kickKey_133, V.Undef, ((V)(0.3)), ((V)(0D)));
}
if (SEqS(k_585, "ArrowLeft")) {
return Call(kickKey_133, V.Undef, ((V)(0.4)), ((V)((-0.55))));
}
if (SEqS(k_585, "ArrowRight")) {
return Call(kickKey_133, V.Undef, ((V)(0.4)), ((V)(0.55)));
}
return default;
}, 2, "key", false)).Put("_aim", Fn((V _arrowThis595, int _argc587, V k_593, V a_594, V _a591, V _a592, V[] _rest588) => {
aim_96 = Lit(ref _sh[38], _ln[38], ((V)((ToNum(W_42) * 0.6))), ((V)((ToNum(H_43) * 0.35))), ((V)(((ToNum(W_42) * 0.6) - (ToNum(a_594) * 60D)))), ((V)((((ToNum(H_43) * 0.35) + 16D) + (ToNum(k_593) * PULL_86)))), Lit(ref _sh[37], _ln[37], k_593, a_594), V.Null);
return default;
}, 2, "_aim", true)).Put("_shoot", Fn((V _arrowThis604, int _argc596, V k_602, V a_603, V _a600, V _a601, V[] _rest597) => {
if (string.Equals(phase_92.Str, "aim")) {
Call(release_130, V.Undef, k_602, (a_603.IsNullish ? ((V)(0D)) : a_603));
}
return default;
}, 2, "_shoot", true)).Put("_sim", Fn((V _arrowThis613, int _argc605, V k_611, V a_612, V _a609, V _a610, V[] _rest606) => {
MC[] _mc625 = _mc;
IC[] _ic615 = _ic;
V S1_614 = default;
S1_614 = Call(sim_116, V.Undef, k_611, a_612);
return Lit(ref _sh[39], _ln[39], GetC(S1_614, "res", ref _ic615[203]), (GetC(S1_614, "cross", ref _ic615[204]) is var _t626 && !Truthy(_t626) ? _t626 : InvokeC(GetC(S1_614, "cross", ref _ic615[205]), "map", ref _mc625[53], Fn((V _arrowThis623, int _argc616, V v_622, V _a619, V _a620, V _a621, V[] _rest617) => {
MC[] _mc624 = _mc;
return ((V)(ToNum(InvokeC(v_622, "toFixed", ref _mc624[52], ((V)(2D))))));
}, 1, "", true))), (GetC(S1_614, "kAt", ref _ic615[206]) is var _t636 && !Truthy(_t636) ? _t636 : InvokeC(GetC(S1_614, "kAt", ref _ic615[207]), "map", ref _mc625[55], Fn((V _arrowThis634, int _argc627, V v_633, V _a630, V _a631, V _a632, V[] _rest628) => {
MC[] _mc635 = _mc;
return ((V)(ToNum(InvokeC(v_633, "toFixed", ref _mc635[54], ((V)(2D))))));
}, 1, "", true))), ((V)(ToNum(InvokeC(GetC(S1_614, "tK", ref _ic615[208]), "toFixed", ref _mc625[56], ((V)(2D)))))));
return default;
}, 2, "_sim", true)).Put("_skill", Fn((V _arrowThis644, int _argc637, V v_643, V _a640, V _a641, V _a642, V[] _rest638) => {
skill_98 = v_643;
return default;
}, 1, "_skill", true)).Put("_state", Fn((V _arrowThis651, int _argc645, V _a647, V _a648, V _a649, V _a650, V[] _rest646) => {
MC[] _mc652 = _mc;
IC[] _ic662 = _ic;
return Lit(ref _sh[41], _ln[41], ((V)(phase_92.Str)), ((V)(shot_91)), InvokeC(res_90, "slice", ref _mc652[57]), (ball_95 is var _t663 && !Truthy(_t663) ? _t663 : InvokeC(Arr(GetC(ball_95, "x", ref _ic662[209]), GetC(ball_95, "y", ref _ic662[210]), GetC(ball_95, "z", ref _ic662[211])), "map", ref _mc652[59], Fn((V _arrowThis660, int _argc653, V v_659, V _a656, V _a657, V _a658, V[] _rest654) => {
MC[] _mc661 = _mc;
return ((V)(ToNum(InvokeC(v_659, "toFixed", ref _mc661[58], ((V)(2D))))));
}, 1, "", true))), (dv_110 is var _t664 && !Truthy(_t664) ? _t664 : Lit(ref _sh[40], _ln[40], GetC(dv_110, "kind", ref _ic662[212]), GetC(dv_110, "s", ref _ic662[213]), ((V)(ToNum(InvokeC(GetC(dv_110, "x", ref _ic662[214]), "toFixed", ref _mc652[60], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(dv_110, "h", ref _ic662[215]), "toFixed", ref _mc652[61], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(dv_110, "t", ref _ic662[216]), "toFixed", ref _mc652[62], ((V)(1D)))))))));
}, 0, "_state", true)).Put("_ready", Fn((V _arrowThis671, int _argc665, V _a667, V _a668, V _a669, V _a670, V[] _rest666) => {
return ((string.Equals(phase_92.Str, "aim") && !(Truthy(aim_96))) ? V.True : V.False);
}, 0, "_ready", true)).Put("celebrate", Fn((V _self672, int _argc673, V st_679, V _a676, V _a677, V _a678, V[] _rest674) => {
MC[] _mc680 = _mc;
if (_self672.IsNullish) _self672 = GlobalV;
InvokeC(kick_76, "play", ref _mc680[63], ((V)((GeN(st_679, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self681, int _argc682, V _a684, V _a685, V _a686, V _a687, V[] _rest683) => {
MC[] _mc688 = _mc;
if (_self681.IsNullish) _self681 = GlobalV;
InvokeC(aimL_65, "remove", ref _mc688[64]);
InvokeC(ballL_61, "remove", ref _mc688[65]);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self689, int _argc690, V dt_696, V t_697, V _a694, V _a695, V[] _rest691) => {
MC[] _mc713 = _mc;
IC[] _ic709 = _ic;
double ts_698 = 0;
V KE_699 = default;
Tup s_700 = default;
double r_701 = 0;
V inG_702 = default;
V front_703 = default;
V sp_704 = default;
JsStrBuf pd_705 = null;
Tup g0_706 = default;
V hk_707 = default;
if (_self689.IsNullish) _self689 = GlobalV;
tNow_94 = t_697;
ts_698 = (ToNum(t_697) - ToNum(ph0_93));
if (string.Equals(phase_92.Str, "aim")) {
V pp_708 = default;
pp_708 = V.Null;
if (Truthy(aim_96)) {
pp_708 = (GetC(aim_96, "force", ref _ic709[217]) is var _t710 && Truthy(_t710) ? _t710 : Call(pullOf_118, V.Undef, Lit(ref _sh[42], _ln[42], ((V)((ToNum(GetC(aim_96, "x", ref _ic709[218])) - ToNum(GetC(aim_96, "x0", ref _ic709[219]))))), ((V)((ToNum(GetC(aim_96, "y", ref _ic709[220])) - ToNum(GetC(aim_96, "y0", ref _ic709[221]))))))));
SetC(aim_96, "p", pp_708, ref _ic709[222]);
SetC(aim_96, "S", (Truthy(pp_708) ? (Truthy(((GetC(aim_96, "S", ref _ic709[226]) is var _t711 && !Truthy(_t711) ? _t711 : (SEq(GetC(GetC(aim_96, "S", ref _ic709[227]), "k", ref _ic709[228]), GetC(pp_708, "k", ref _ic709[229])) ? V.True : V.False)) is var _t712 && !Truthy(_t712) ? _t712 : (SEq(GetC(GetC(aim_96, "S", ref _ic709[230]), "a", ref _ic709[231]), GetC(pp_708, "a", ref _ic709[232])) ? V.True : V.False))) ? GetC(aim_96, "S", ref _ic709[223]) : Call(sim_116, V.Undef, GetC(pp_708, "k", ref _ic709[224]), GetC(pp_708, "a", ref _ic709[225]))) : V.Null), ref _ic709[233]);
Call(drawPath_119, V.Undef, GetC(aim_96, "S", ref _ic709[234]));
}
wind_100 = Call(lerp_19, V.Undef, wind_100, ((V)((Truthy(pp_708) ? (0.35 + (0.65 * ToNum(GetC(pp_708, "k", ref _ic709[235])))) : 0D))), ((V)((1D - Pow(0.002, ToNum(dt_696))))));
SetC(kick_76, "wx", ((V)((ToNum(RUN0_77.Get(0)) - (0.08 * ToNum(wind_100))))), ref _ic709[236]);
SetC(kick_76, "wz", ((V)((ToNum(RUN0_77.Get(1)) - (0.1 * ToNum(wind_100))))), ref _ic709[237]);
InvokeC(kick_76, "yaw", ref _mc713[66], ((V)((160D + (6D * FdLibm.Sin((ToNum(t_697) / 900D)))))));
InvokeC(kick_76, "pose", ref _mc713[67], Lit(ref _sh[43], _ln[43], ((V)((0.1 * ToNum(wind_100)))), ((V)(((-4D) * ToNum(wind_100)))), ((V)((25D + (45D * ToNum(wind_100))))), ((V)((20D + (35D * ToNum(wind_100))))), ((V)((2D * ToNum(wind_100))))));
} else {
if (string.Equals(phase_92.Str, "run")) {
V u_714 = default;
double e_715 = 0;
u_714 = Call(cl_18, V.Undef, ((V)((ts_698 / RUN_89))), ((V)(0D)), ((V)(1D)));
e_715 = (LtN(u_714, 0.85) ? (ToNum(u_714) / 0.85) : 1D);
SetC(kick_76, "wx", Call(lerp_19, V.Undef, GetI(runFrom_97, 0), KICKAT_78.Get(0), ((V)(((ToNum(Call(SM_53, V.Undef, ((V)(e_715)))) * 0.2) + (e_715 * 0.8))))), ref _ic709[238]);
SetC(kick_76, "wz", Call(lerp_19, V.Undef, GetI(runFrom_97, 1), KICKAT_78.Get(1), ((V)(((ToNum(Call(SM_53, V.Undef, ((V)(e_715)))) * 0.2) + (e_715 * 0.8))))), ref _ic709[239]);
InvokeC(kick_76, "yaw", ref _mc713[68], Call(lerp_19, V.Undef, ((V)(150D)), ((V)(172D)), u_714));
if (LtN(u_714, 0.82)) {
InvokeC(kick_76, "pose", ref _mc713[69], Lit(ref _sh[44], _ln[44], ((V)(4D)), ((V)(0.02))));
InvokeC(kick_76, "walk", ref _mc713[70], ((V)((ToNum(dt_696) * 1.7))), ((V)(1D)), ((V)(160D)));
} else {
double v_716 = 0;
v_716 = ((ToNum(u_714) - 0.82) / 0.18);
InvokeC(kick_76, "pose", ref _mc713[71], Lit(ref _sh[45], _ln[45], Call(lerp_19, V.Undef, ((V)(4D)), ((V)((-3D))), ((V)(v_716))), ((V)((0.06 * v_716))), Call(lerp_19, V.Undef, ((V)(0D)), ((V)((-4D))), ((V)(v_716))), ((V)((40D * v_716))), ((V)((70D * v_716)))));
}
if (GeN(u_714, 1D)) {
Call(launch_131, V.Undef);
ph0_93 = t_697;
}
} else {
double kt_717 = 0;
kt_717 = (ToNum(t_697) - ToNum(kickT_104));
InvokeC(kick_76, "pose", ref _mc713[72], Call(track_21, V.Undef, Arr(Arr(((V)(0D)), Lit(ref _sh[46], _ln[46], ((V)(9D)), ((V)((-0.06))), ((V)(9D)), ((V)(70D)), ((V)((-10D))))), Arr(((V)(140D)), Lit(ref _sh[47], _ln[47], ((V)(6D)), ((V)(0.03)), ((V)(6D)), ((V)(80D)), ((V)(20D)))), Arr(((V)(520D)), Lit(ref _sh[48], _ln[48], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))))), ((V)(kt_717))));
InvokeC(kick_76, "yaw", ref _mc713[73], ((V)(172D)));
}
}
KE_699 = Lit(ref _sh[49], _ln[49], ((V)((40D + (10D * FdLibm.Sin((ToNum(t_697) / 300D)))))), ((V)((40D + (10D * FdLibm.Sin(((ToNum(t_697) / 300D) + 1D)))))), ((V)((0.06 + (0.02 * FdLibm.Sin((ToNum(t_697) / 150D)))))), ((V)((FdLibm.Sin((ToNum(t_697) / 700D)) * 3D))));
if (!(Truthy(dv_110))) {
kx0_109 = ToNum((kx_106 = ((V)((FdLibm.Sin((ToNum(t_697) / 800D)) * 0.22)))));
kH_107 = 0D;
th_108 = ((V)(0D));
} else {
double tt_718 = 0;
V u_719 = default;
V e_720 = default;
V f_721 = default;
V side_722 = default;
V ext_723 = default;
tt_718 = ((ToNum(t_697) - ToNum(GetC(dv_110, "at", ref _ic709[240]))) / 1000D);
u_719 = Call(cl_18, V.Undef, ((V)(((tt_718 - ToNum(GetC(dv_110, "t0", ref _ic709[241]))) / ToNum(GetC(dv_110, "dur", ref _ic709[242]))))), ((V)(0D)), ((V)(1D)));
e_720 = Call(SM_53, V.Undef, u_719);
f_721 = Call(cl_18, V.Undef, ((V)(((tt_718 - ToNum(GetC(dv_110, "tK", ref _ic709[243]))) / 0.38))), ((V)(0D)), ((V)(1D)));
side_722 = GetC(dv_110, "s", ref _ic709[244]);
kx_106 = Add(Call(lerp_19, V.Undef, GetI(GetC(dv_110, "from", ref _ic709[245]), 0), GetC(dv_110, "x", ref _ic709[246]), e_720), ((V)(((ToNum(side_722) * 0.18) * ToNum(f_721)))));
kH_107 = ((LtN(u_719, 1D) ? (ToNum(GetC(dv_110, "h", ref _ic709[247])) * FdLibm.Sin(((ToNum(e_720) * System.Math.PI) / 2D))) : (ToNum(GetC(dv_110, "h", ref _ic709[248])) * (1D - (ToNum(f_721) * ToNum(f_721))))) * ((SEqS(GetC(dv_110, "kind", ref _ic709[249]), "stay") || SEqS(GetC(dv_110, "kind", ref _ic709[250]), "block")) ? 1D : 1D));
th_108 = (Truthy(side_722) ? Add(Call(lerp_19, V.Undef, ((V)(0D)), GetC(dv_110, "t", ref _ic709[251]), e_720), ((V)(((((ToNum(side_722) * 72D) - ToNum(GetC(dv_110, "t", ref _ic709[252]))) * ToNum(Call(SM_53, V.Undef, f_721))) * ((GtN(GetC(dv_110, "h", ref _ic709[253]), 0.12) || (System.Math.Abs(ToNum(GetC(dv_110, "t", ref _ic709[254]))) > 20D)) ? 1D : 0D))))) : ((V)(0D)));
ext_723 = (LtN(side_722, 0D) ? Lit(ref _sh[50], _ln[50], ((V)(130D)), ((V)(150D)), ((V)(((-14D) * ToNum(e_720)))), ((V)(((-28D) * ToNum(e_720)))), ((V)((5D * ToNum(e_720))))) : (GtN(side_722, 0D) ? Lit(ref _sh[51], _ln[51], ((V)(130D)), ((V)(150D)), ((V)((14D * ToNum(e_720)))), ((V)(((-28D) * ToNum(e_720)))), ((V)((5D * ToNum(e_720))))) : Lit(ref _sh[52], _ln[52], ((V)((165D * ToNum(e_720)))), ((V)((165D * ToNum(e_720)))), ((V)((3D * ToNum(e_720)))), ((V)(((-0.05) * ToNum(e_720)))))));
KE_699 = Object_assign(ext_723, ((SEqS(outcome_99, "goal") && GtN(f_721, 0.5)) ? Lit(ref _sh[53], _ln[53], ((V)(1D)), ((V)(0.6))) : ((SEqS(outcome_99, "miss") && GtN(f_721, 0.6)) ? Lit(ref _sh[54], _ln[54], ((V)(1D)), ((V)(0.8))) : Lit(ref _sh[55], _ln[55], e_720, e_720))));
if (((Gt(((V)(tt_718)), GetC(dv_110, "t0", ref _ic709[255])) && Lt(((V)(tt_718)), Add(GetC(dv_110, "tK", ref _ic709[256]), ((V)(0.1))))) && Gt(t_697, dropAt_105))) {
double hp_724 = 0;
dropAt_105 = Add(t_697, ((V)(110D)));
hp_724 = (ToNum(GetC(keeper_75, "y", ref _ic709[257])) - (ToNum(GetC(keeper_75, "size", ref _ic709[258])) * 0.8));
Invoke(ctx_39, "burst", Add(GetC(keeper_75, "x", ref _ic709[259]), ((V)((((ToNum(InvokeC(GV("Math", ref _ic709[260]), "random", ref _mc713[74])) - 0.5) * ToNum(GetC(keeper_75, "size", ref _ic709[261]))) * 0.5)))), ((V)(hp_724)), ((V)("drop")), ((V)(1D)), Lit(ref _sh[56], _ln[56], ((V)(50D)), ((V)(0.5)), fxG_64));
}
}
InvokeC(keeper_75, "pose", ref _mc713[75], KE_699);
Call(place_113, V.Undef);
if (Truthy((GetC(ball_95, "S", ref _ic709[262]) is var _t725 && !Truthy(_t725) ? _t725 : (!(Truthy(GetC(ball_95, "live", ref _ic709[263]))) ? V.True : V.False)))) {
double tt_726 = 0;
Tup p_727 = default;
V touch_728 = default;
tt_726 = ((ToNum(t_697) - ToNum(GetC(ball_95, "tl", ref _ic709[264]))) / 1000D);
p_727 = CallT(posAt_117, V.Undef, GetC(ball_95, "S", ref _ic709[265]), ((V)(tt_726)));
SetC(ball_95, "x", p_727.Get(0), ref _ic709[266]);
SetC(ball_95, "y", p_727.Get(1), ref _ic709[267]);
SetC(ball_95, "z", p_727.Get(2), ref _ic709[268]);
SetC(ball_95, "spin", ((V)((tt_726 * 16D))), ref _ic709[269]);
touch_728 = (dv_110 is var _t729 && !Truthy(_t729) ? _t729 : (((SEqS(GetC(dv_110, "kind", ref _ic709[270]), "save") || SEqS(GetC(dv_110, "kind", ref _ic709[271]), "tip")) || SEqS(GetC(dv_110, "kind", ref _ic709[272]), "block")) ? V.True : V.False));
if (Truthy((touch_728 is var _t730 && !Truthy(_t730) ? _t730 : (!(Truthy(outcome_99)) ? V.True : V.False)))) {
double lead_731 = 0;
lead_731 = (ToNum(GetC(dv_110, "tK", ref _ic709[273])) - tt_726);
if ((lead_731 < 0.11)) {
Tup sn_732 = default;
V w_733 = default;
if (!(Truthy(GetC(ball_95, "snap", ref _ic709[274])))) {
SetC(ball_95, "snap", Call(rigPaw_129, V.Undef, (SEqS(GetC(dv_110, "kind", ref _ic709[276]), "block") ? ((V)(0D)) : GetC(dv_110, "s", ref _ic709[275]))), ref _ic709[277]);
}
sn_732 = CallT(rigPaw_129, V.Undef, (SEqS(GetC(dv_110, "kind", ref _ic709[279]), "block") ? ((V)(0D)) : GetC(dv_110, "s", ref _ic709[278])));
w_733 = Call(SM_53, V.Undef, ((V)((1D - (Max(0D, lead_731) / 0.11)))));
SetC(ball_95, "x", Call(lerp_19, V.Undef, GetC(ball_95, "x", ref _ic709[280]), sn_732.Get(0), w_733), ref _ic709[281]);
SetC(ball_95, "y", Call(lerp_19, V.Undef, GetC(ball_95, "y", ref _ic709[282]), sn_732.Get(1), w_733), ref _ic709[283]);
}
if (Ge(((V)(tt_726)), GetC(dv_110, "tK", ref _ic709[284]))) {
V bz_734 = default;
Tup s_735 = default;
bz_734 = GetC(ball_95, "z", ref _ic709[285]);
SetC(ball_95, "live", ((V)(1D)), ref _ic709[286]);
SetC(ball_95, "z", ((V)((KZ_52 - 0.02))), ref _ic709[287]);
SetC(ball_95, "vz", ((V)(((-2.2) - ToNum(InvokeC(GV("Math", ref _ic709[288]), "random", ref _mc713[76]))))), ref _ic709[289]);
SetC(ball_95, "vx", ((V)((ToNum((GetC(dv_110, "s", ref _ic709[290]) is var _t736 && Truthy(_t736) ? _t736 : ((V)((LtN(InvokeC(GV("Math", ref _ic709[291]), "random", ref _mc713[77]), 0.5) ? (-1D) : 1D))))) * ToNum(Add(((V)(1.6)), InvokeC(GV("Math", ref _ic709[292]), "random", ref _mc713[78])))))), ref _ic709[293]);
SetC(ball_95, "vy", ((V)((SEqS(GetC(dv_110, "kind", ref _ic709[294]), "tip") ? 3.2 : 2.2))), ref _ic709[295]);
SetC(ball_95, "st", ((V)("out")), ref _ic709[296]);
Call(settle_132, V.Undef, (false ? V.True : V.False), ((V)("Saved!")), ((V)("#8fe0ff")));
InvokeC(SFX_22, "thud", ref _mc713[79]);
s_735 = CallT(P_45, V.Undef, GetC(ball_95, "x", ref _ic709[297]), GetC(ball_95, "y", ref _ic709[298]), GetC(ball_95, "z", ref _ic709[299]));
Invoke(ctx_39, "burst", s_735.Get(0), s_735.Get(1), ((V)("star")), ((V)(7D)), Lit(ref _sh[57], _ln[57], ((V)(120D)), ((V)(0.4)), fxG_64, ((V)("#ffffff"))));
}
}
while (((!(Truthy(GetC(ball_95, "live", ref _ic709[300]))) && Lt(GetC(ball_95, "fired", ref _ic709[301]), GetLen(GetC(GetC(ball_95, "S", ref _ic709[302]), "ev", ref _ic709[303])))) && LeN(GetI(GetK(GetC(GetC(ball_95, "S", ref _ic709[304]), "ev", ref _ic709[305]), GetC(ball_95, "fired", ref _ic709[306])), 0), tt_726))) {
V e_737 = default;
e_737 = GetI(GetIdx(GetC(GetC(ball_95, "S", ref _ic709[307]), "ev", ref _ic709[308]), IncM(ball_95, "fired", 1D, false)), 1);
if (SEqS(e_737, "goal")) {
SetC(ball_95, "st", ((V)("net")), ref _ic709[309]);
bulge_71 = Lit(ref _sh[58], _ln[58], GetC(ball_95, "x", ref _ic709[310]), GetC(ball_95, "y", ref _ic709[311]), ((V)(1D)), t_697);
InvokeC(SFX_22, "swish", ref _mc713[80]);
Call(settle_132, V.Undef, (true ? V.True : V.False));
} else {
if ((SEqS(e_737, "post") || SEqS(e_737, "bar"))) {
SetC(ball_95, "st", ((V)("out")), ref _ic709[312]);
InvokeC(SFX_22, "clang", ref _mc713[81]);
Call(settle_132, V.Undef, (false ? V.True : V.False), ((V)((SEqS(e_737, "bar") ? "Off the bar!" : "Off the post!"))));
} else {
if ((SEqS(e_737, "wide") || SEqS(e_737, "over"))) {
SetC(ball_95, "st", ((V)("out")), ref _ic709[313]);
Call(settle_132, V.Undef, (false ? V.True : V.False), ((V)((SEqS(e_737, "over") ? "Over the bar!" : "Wide!"))));
} else {
if ((SEqS(e_737, "bounce") && Gt(t_697, quietAt_102))) {
InvokeC(SFX_22, "thud", ref _mc713[82]);
quietAt_102 = Add(t_697, ((V)(150D)));
}
}
}
}
}
} else {
if (Truthy(GetC(ball_95, "live", ref _ic709[314]))) {
double n_738 = 0;
n_738 = 3D;
{
double i_739 = 0;
i_739 = 0D;
while (true) {
if (!((i_739 < n_738))) break;
Call(stepB_115, V.Undef, ball_95, ((V)((ToNum(dt_696) / n_738))), ((V)(0D)), V.Null);
i_739++;
}
}
OpSetC(ball_95, "spin", 0, ((V)((ToNum(dt_696) * 14D))), ref _ic709[315]);
}
}
Call(drawNet_72, V.Undef, t_697);
s_700 = CallT(P_45, V.Undef, GetC(ball_95, "x", ref _ic709[316]), GetC(ball_95, "y", ref _ic709[317]), GetC(ball_95, "z", ref _ic709[318]));
r_701 = (BR_50 * ToNum(s_700.Get(2)));
inG_702 = (GtN(GetC(ball_95, "z", ref _ic709[319]), (GZ_47 - 0.02)) ? V.True : V.False);
front_703 = (LtN(GetC(ball_95, "z", ref _ic709[320]), (KZ_52 - 0.02)) ? V.True : V.False);
if (Truthy(inG_702)) {
if (!SEq(GetC(bG_83, "parentNode", ref _ic709[321]), ballSlotBack_60)) {
InvokeC(ballSlotBack_60, "appendChild", ref _mc713[83], bG_83);
}
} else {
if (!SEq(GetC(bG_83, "parentNode", ref _ic709[322]), ballSlot_63)) {
InvokeC(ballSlot_63, "appendChild", ref _mc713[84], bG_83);
}
}
SetC(GetC(ballL_61, "style", ref _ic709[323]), "zIndex", ((V)((Truthy(front_703) ? 2D : 0D))), ref _ic709[324]);
InvokeC(bC_84, "setAttribute", ref _mc713[85], ((V)("cx")), Call(r2_20, V.Undef, s_700.Get(0)));
InvokeC(bC_84, "setAttribute", ref _mc713[86], ((V)("cy")), Call(r2_20, V.Undef, s_700.Get(1)));
InvokeC(bC_84, "setAttribute", ref _mc713[87], ((V)("r")), Call(r2_20, V.Undef, ((V)(r_701))));
sp_704 = GetC(ball_95, "spin", ref _ic709[325]);
pd_705 = JsStrBuf.Local("");
{
double i_741 = 0;
i_741 = 0D;
while (true) {
if (!((i_741 < 5D))) break;
V a_743 = default;
a_743 = Add(sp_704, ((V)((i_741 * 1.2566))));
pd_705.S((NumTruthy(i_741) ? "L" : "M")).V(Call(r2_20, V.Undef, Add(s_700.Get(0), ((V)(((FdLibm.Cos(ToNum(a_743)) * r_701) * 0.42)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_700.Get(1), ((V)(((FdLibm.Sin(ToNum(a_743)) * r_701) * 0.42))))));
i_741++;
}
}
InvokeC(bP_85, "setAttribute", ref _mc713[88], ((V)("d")), ((V)(string.Concat(pd_705.Str, "Z"))));
g0_706 = CallT(P_45, V.Undef, GetC(ball_95, "x", ref _ic709[326]), ((V)(0D)), GetC(ball_95, "z", ref _ic709[327]));
hk_707 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(ball_95, "y", ref _ic709[328])) / 2.5)))), ((V)(0.3)), ((V)(1D)));
InvokeC(bShadow_82, "setAttribute", ref _mc713[89], ((V)("cx")), Call(r2_20, V.Undef, g0_706.Get(0)));
InvokeC(bShadow_82, "setAttribute", ref _mc713[90], ((V)("cy")), Call(r2_20, V.Undef, g0_706.Get(1)));
InvokeC(bShadow_82, "setAttribute", ref _mc713[91], ((V)("rx")), Call(r2_20, V.Undef, ((V)((((BR_50 * ToNum(g0_706.Get(2))) * 1.2) * ToNum(hk_707))))));
InvokeC(bShadow_82, "setAttribute", ref _mc713[92], ((V)("ry")), Call(r2_20, V.Undef, ((V)((((BR_50 * ToNum(g0_706.Get(2))) * 0.35) * ToNum(hk_707))))));
if (Truthy(((GetC(ball_95, "S", ref _ic709[329]) is var _t744 && !Truthy(_t744) ? _t744 : (!(Truthy(inG_702)) ? V.True : V.False)) is var _t745 && !Truthy(_t745) ? _t745 : (((ToNum(t_697) - ToNum(GetC(ball_95, "tl", ref _ic709[330]))) < 1400D) ? V.True : V.False)))) {
PushC(trail_103, ref _mc713[93], Arr(s_700.Get(0), s_700.Get(1), ((V)(r_701)), t_697));
}
trail_103 = InvokeC(trail_103, "filter", ref _mc713[94], Fn((V _arrowThis753, int _argc746, V q_752, V _a749, V _a750, V _a751, V[] _rest747) => {
return (((ToNum(t_697) - ToNum(GetI(q_752, 3))) < 170D) ? V.True : V.False);
}, 1, "", true));
SetC(trailG_62, "innerHTML", ((V)("")), ref _ic709[331]);
if (GtN(GetLen(trail_103), 1D)) {
JsStrBuf d_754 = null;
V rr_755 = default;
d_754 = new JsStrBuf("");
InvokeC(trail_103, "forEach", ref _mc713[95], Fn((V _arrowThis764, int _argc756, V q_762, V i_763, V _a760, V _a761, V[] _rest757) => {
d_754.S((Truthy(i_763) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(q_762, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(q_762, 1)));
return default;
}, 2, "", true));
rr_755 = GetI(GetIdx(trail_103, (ToNum(GetLen(trail_103)) - 1D)), 2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[59], _ln[59], ((V)(d_754.Str)), ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((ToNum(rr_755) * 1.5)))), ((V)("round")), ((V)("round")), ((V)(0.35))), trailG_62);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[60], _ln[60], ((V)(d_754.Str)), ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((ToNum(rr_755) * 0.6)))), ((V)("round")), ((V)(0.6))), trailG_62);
}
if ((string.Equals(phase_92.Str, "after") && (ts_698 > 1900D))) {
shot_91++;
if ((!GetC(ctx_39, "heartsLeft", ref _ic709[332]).IsNullish && LeN(GetC(ctx_39, "heartsLeft", ref _ic709[333]), 0D))) {
V g_765 = default;
phase_92.Set("done");
g_765 = GetLen(InvokeC(res_90, "filter", ref _mc713[96], GV("Boolean", ref _ic709[334])));
InvokeC(ctx_39, "finish", ref _mc713[97], Lit(ref _sh[61], _ln[61], ((V)(JsStrBuf.Begin().V(g_765).S((SEqN(g_765, 1D) ? " goal" : " goals")).S(" vs ").V(kpName_74).End()))));
} else {
Call(resetShot_114, V.Undef);
}
}
return default;
}, 2, "update", false)).V;
Call(resetShot_114, V.Undef);
Call(place_113, V.Undef);
Call(drawNet_72, V.Undef, ((V)(0D)));
return api_134;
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
