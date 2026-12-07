// yg-pong.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_pong_js
    {

        // eo (yg-pong.js:35), called directly
        static double H462(double u_463) { return (1D - ((1D - u_463) * (1D - u_463))); }
        static readonly IC[] _ic = new IC[315];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
V YG_16 = default;
V S_17 = default;
V D_18 = default;
V cl_19 = default;
V lerp_20 = default;
V r2_21 = default;
V track_22 = default;
V SFX_23 = default;
V ICON_24 = default;
YG_16 = GetC(G("window"), "YardGames", ref _ic[0]);
if (((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic[1])))) || !(Truthy(GetC(YG_16, "cam", ref _ic[2]))))) {
return Call(G("setTimeout"), V.Undef, go_8, ((V)(30D)));
}
{ V _t25 = YG_16;
if (_t25.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t25));
{ V _t26 = Get(_t25, "S");
S_17 = _t26; }
{ V _t27 = Get(_t25, "D");
D_18 = _t27; }
{ V _t28 = Get(_t25, "cl");
cl_19 = _t28; }
{ V _t29 = Get(_t25, "lerp");
lerp_20 = _t29; }
{ V _t30 = Get(_t25, "r2");
r2_21 = _t30; }
{ V _t31 = Get(_t25, "track");
track_22 = _t31; }
{ V _t32 = Get(_t25, "SFX");
SFX_23 = _t32; } }
ICON_24 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#9fdc6e\"/><path d=\"M22 70L38 22H82L98 70Z\" fill=\"#2f6fc0\"/><path d=\"M22 70H98V75H22Z\" fill=\"#245a9e\"/>", "<path d=\"M60 22V70M24 64L96 64M37 25H83\" stroke=\"#fff\" stroke-width=\"1.6\" opacity=\"0.9\"/><path d=\"M29 47H91\" stroke=\"#e9eef5\" stroke-width=\"5\"/><path d=\"M29 44H91\" stroke=\"#3a3a44\" stroke-width=\"1\"/>", "<circle cx=\"40\" cy=\"62\" r=\"7\" fill=\"#e8483c\"/><rect x=\"38.5\" y=\"67\" width=\"3\" height=\"7\" rx=\"1.5\" fill=\"#8a5a34\"/><circle cx=\"80\" cy=\"28\" r=\"4.6\" fill=\"#3a3a44\"/><circle cx=\"66\" cy=\"38\" r=\"2.4\" fill=\"#fff\"/></svg>")));
InvokeC(YG_16, "add", ref _ic[314], NewObj(11).Put("id", ((V)("pong"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Ping-Pong"))).Put("item", ((V)("Ping-Pong Table"))).Put("color", ((V)("#2f9e6f"))).Put("icon", ICON_24).Put("stars", Arr(((V)(100D)), ((V)(160D)), ((V)(220D)))).Put("coinK", ((V)(0.25))).Put("hint", ((V)("Slide left and right to move \u00b7 first to 7"))).Put("how", Arr(((V)("Slide your finger left and right: your creature runs to the ball and swings by itself.")), ((V)("Hit it on the paddle's edge (or while running) to angle your shot.")), ((V)("First to 7 wins. Long rallies score extra!")))).Put("make", Fn((V _self33, int _argc34, V ctx_40, V _a37, V _a38, V _a39, V[] _rest35) => {
V bg_41 = default;
V fg_42 = default;
V W_43 = default;
V H_44 = default;
V P_45 = default;
double G_46 = 0;
double TW_47 = 0;
double Z0_48 = 0;
double Z1_49 = 0;
double ZN_50 = 0;
double TY_51 = 0;
double NH_52 = 0;
double BR_53 = 0;
double ZP_54 = 0;
double ZO_55 = 0;
double GZ_56 = 0;
V SM_57 = default;
V eo_58 = default;
V stage_59 = default;
double PAN0_60 = 0;
double PANK_61 = 0;
V KP_62 = default;
double PXM_63 = 0;
double REACH_64 = 0;
double ASSIST_65 = 0;
double OXM_66 = 0;
double XCM_67 = 0;
V fingerToPx_68 = default;
V svgL_69 = default;
V scene_70 = default;
V oppL_71 = default;
V tbl_72 = default;
V quad_73 = default;
V line_74 = default;
V drawScene_75 = default;
V ballFarSh_76 = default;
V ballFar_77 = default;
V netG_78 = default;
V ballNear_79 = default;
V ballBack_80 = default;
V ballSh_81 = default;
V ball_82 = default;
V trail_83 = default;
V PADDLE_84 = default;
V ok_85 = default;
V okName_86 = default;
V opp_87 = default;
V me_88 = default;
double MESZ_89 = 0;
double OPSZ_90 = 0;
V ME_91 = default;
V OP_92 = default;
double MEFX_93 = 0;
V MEL_94 = default;
V OPL_95 = default;
V meQ_96 = default;
V opQ_97 = default;
V meYaw_98 = default;
V opYaw_99 = default;
V meOx_100 = default;
V meOy_101 = default;
V opOx_102 = default;
V opOy_103 = default;
V learn_104 = default;
V scoreTx_105 = default;
V myHitAt_106 = default;
double px_107 = 0;
V pxT_108 = default;
double pv_109 = 0;
V ox_110 = default;
V oxT_111 = default;
double ov_112 = 0;
V b_113 = default;
V pts_114 = default;
double rally_115 = 0;
double best_116 = 0;
V serve_117 = default;
double serveN_118 = 0;
JsStrBuf phase_119 = null;
V ph0_120 = default;
V tNow_121 = default;
V swingP_122 = default;
V swingO_123 = default;
V lastHit_124 = default;
V skill_125 = default;
V trailPts_126 = default;
double dustAt_127 = 0;
double pvPrev_128 = 0;
V say_129 = default;
V newBall_130 = default;
V send_131 = default;
V hitByMe_132 = default;
V hitByOpp_133 = default;
V point_134 = default;
V swingPose_135 = default;
V poseCreature_136 = default;
V api_137 = default;
if (_self33.IsNullish) _self33 = GlobalV;
drawScene_75 = Fn((V _self138, int _argc139, V sv_145, V _a142, V _a143, V _a144, V[] _rest140) => {
V k0_146 = default;
V gp_147 = default;
double FT_148 = 0;
V far_149 = default;
V tree_150 = default;
if (_self138.IsNullish) _self138 = GlobalV;
k0_146 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_56))).Get(2);
gp_147 = Fn((V _arrowThis159, int _argc151, V x_157, V z_158, V _a155, V _a156, V[] _rest152) => {
return Call(P_45, V.Undef, x_157, ((V)(0D)), z_158);
}, 2, "", true);
Set(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_145), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"ppSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62b4f0\"/><stop offset=\"0.7\" stop-color=\"#aedcfa\"/><stop offset=\"1\" stop-color=\"#e2f4ff\"/></linearGradient>").S("<radialGradient id=\"ppSunG\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"ppLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8fcf62\"/><stop offset=\"1\" stop-color=\"#4f9a3c\"/></linearGradient>").S("<linearGradient id=\"ppFence\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c98f58\"/><stop offset=\"1\" stop-color=\"#a8703e\"/></linearGradient>").S("<linearGradient id=\"ppStone\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#d8d0c2\"/><stop offset=\"1\" stop-color=\"#bdb3a2\"/></linearGradient>").S("<radialGradient id=\"ppSun\" cx=\"88%\" cy=\"6%\" r=\"90%\"><stop offset=\"0\" stop-color=\"#fff4c8\" stop-opacity=\"0.4\"/><stop offset=\"1\" stop-color=\"#fff4c8\" stop-opacity=\"0\"/></radialGradient>").S("<filter id=\"ppGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.7\" numOctaves=\"3\" seed=\"8\"/><feColorMatrix values=\"0 0 0 0 0.3  0 0 0 0 0.28  0 0 0 0 0.25  0 0 0 0.5 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").End())));
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-160D)))).Put("y", ((V)((-20D)))).Put("width", Add(W_43, ((V)(320D)))).Put("height", ((V)(380D))).Put("fill", ((V)("url(#ppSky)"))).V, sv_145);
FT_148 = (ToNum(CallT(P_45, V.Undef, ((V)(0D)), ((V)(1.45)), ((V)(GZ_56))).Get(1)) - 142D);
far_149 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)(FT_148)))).S(")").End()))).V, sv_145);
InvokeC(Arr(Arr(((V)(40D)), ((V)(96D)), ((V)(0.7))), Arr(((V)(210D)), ((V)(70D)), ((V)(0.55))), Arr(((V)(430D)), ((V)(104D)), ((V)(0.6))), Arr(((V)((-90D))), ((V)(70D)), ((V)(0.5))), Arr(((V)(620D)), ((V)(80D)), ((V)(0.6))), Arr(((V)(760D)), ((V)(60D)), ((V)(0.5)))), "forEach", ref _ic[4], Fn((V _arrowThis173, int _argc160, V _a162, V _a163, V _a164, V _a165, V[] _rest161) => {
V g_174 = default;
V x_168 = default;
V y_170 = default;
V k_172 = default;
{ V _t166 = ListOf(_a162);
{ V _t167 = GetIdx(_t166, 0D);
x_168 = _t167; }
{ V _t169 = GetIdx(_t166, 1D);
y_170 = _t169; }
{ V _t171 = GetIdx(_t166, 2D);
k_172 = _t171; }
}
g_174 = Call(S_17, V.Undef, ((V)("g")), NewObj(2).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(x_168).S(" ").V(y_170).S(") scale(").V(k_172).S(")").End()))).Put("opacity", ((V)(0.92))).V, sv_145);
InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "forEach", ref _ic[3], Fn((V _arrowThis188, int _argc175, V _a177, V _a178, V _a179, V _a180, V[] _rest176) => {
V a_183 = default;
V b2_185 = default;
V r_187 = default;
{ V _t181 = ListOf(_a177);
{ V _t182 = GetIdx(_t181, 0D);
a_183 = _t182; }
{ V _t184 = GetIdx(_t181, 1D);
b2_185 = _t184; }
{ V _t186 = GetIdx(_t181, 2D);
r_187 = _t186; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", a_183).Put("cy", b2_185).Put("r", r_187).Put("fill", ((V)("#ffffff"))).V, g_174);
}, 1, "", true));
return default;
}, 1, "", true));
{
JsStrBuf d_189 = null;
d_189 = JsStrBuf.Local("M-160 150");
{
double x_190 = 0;
x_190 = (-160D);
while (true) {
if (!(Le(((V)(x_190)), Add(W_43, ((V)(160D)))))) break;
d_189.S("Q").N((x_190 + 7D)).S(" ").N((122D - (((x_190 * 37D) + 999D) % 21D))).S(" ").N((x_190 + 14D)).S(" ").N((134D - (((x_190 * 53D) + 999D) % 11D)));
x_190 = (x_190 + 14D);
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(string.Concat(d_189.Str, "V190H-160Z")))).Put("fill", ((V)("#8fbf9a"))).Put("opacity", ((V)(0.8))).V, far_149);
}
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M-40 128L-6 104L28 128V170H-40Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.8))).V, far_149);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M370 124L404 100L438 124V170H370Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.8))).V, far_149);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M600 126L640 98L680 126V170H600Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.8))).V, far_149);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M760 128L792 106L824 128V170H760Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.75))).V, far_149);
tree_150 = Fn((V _arrowThis204, int _argc192, V x_198, V z_199, V h_200, V r_201, V[] _rest193) => {
Tup a_205 = default;
V k_206 = default;
V c1_202 = default;
V c2_203 = default;
c1_202 = (_argc192 > 4 ? _rest193[0] : V.Undef);
c2_203 = (_argc192 > 5 ? _rest193[1] : V.Undef);
a_205 = CallT(gp_147, V.Undef, x_198, z_199);
k_206 = a_205.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_205.Get(0)) - (0.12 * ToNum(k_206))))))).S(" ").V(Call(r2_21, V.Undef, a_205.Get(1))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_205.Get(0)) - (0.07 * ToNum(k_206))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_205.Get(1)) - (ToNum(h_200) * ToNum(k_206))))))).S("L").V(Call(r2_21, V.Undef, Add(a_205.Get(0), ((V)((0.07 * ToNum(k_206))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_205.Get(1)) - (ToNum(h_200) * ToNum(k_206))))))).S("L").V(Call(r2_21, V.Undef, Add(a_205.Get(0), ((V)((0.12 * ToNum(k_206))))))).S(" ").V(Call(r2_21, V.Undef, a_205.Get(1))).S("Z").End()))).Put("fill", ((V)("#7a5034"))).V, sv_145);
InvokeC(Arr(Arr(((V)((-0.7))), ((V)(((-ToNum(h_200)) - 0.1))), ((V)((ToNum(r_201) * 0.8))), c1_202), Arr(((V)(0.65)), ((V)((-ToNum(h_200)))), ((V)((ToNum(r_201) * 0.85))), c1_202), Arr(((V)(0D)), ((V)(((-ToNum(h_200)) - 0.7))), r_201, c2_203), Arr(((V)((-0.35))), ((V)(((-ToNum(h_200)) - 1.1))), ((V)((ToNum(r_201) * 0.7))), c2_203), Arr(((V)(0.4)), ((V)(((-ToNum(h_200)) - 1D))), ((V)((ToNum(r_201) * 0.66))), c2_203), Arr(((V)(0.05)), ((V)(((-ToNum(h_200)) - 0.3))), ((V)((ToNum(r_201) * 0.8))), c2_203)), "forEach", ref _ic[5], Fn((V _arrowThis222, int _argc207, V _a209, V _a210, V _a211, V _a212, V[] _rest208) => {
V dx_215 = default;
V dy_217 = default;
V rr_219 = default;
V c_221 = default;
{ V _t213 = ListOf(_a209);
{ V _t214 = GetIdx(_t213, 0D);
dx_215 = _t214; }
{ V _t216 = GetIdx(_t213, 1D);
dy_217 = _t216; }
{ V _t218 = GetIdx(_t213, 2D);
rr_219 = _t218; }
{ V _t220 = GetIdx(_t213, 3D);
c_221 = _t220; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_205.Get(0), ((V)((ToNum(dx_215) * ToNum(k_206))))))).Put("cy", Call(r2_21, V.Undef, Add(a_205.Get(1), ((V)((ToNum(dy_217) * ToNum(k_206))))))).Put("r", Call(r2_21, V.Undef, ((V)((ToNum(rr_219) * ToNum(k_206)))))).Put("fill", c_221).V, sv_145);
}, 1, "", true));
return default;
}, 6, "", true);
Call(tree_150, V.Undef, ((V)((-2.6))), ((V)((GZ_56 + 1.2))), ((V)(2.2)), ((V)(1D)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_150, V.Undef, ((V)(0.6)), ((V)((GZ_56 + 1.6))), ((V)(2.6)), ((V)(1.1)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_150, V.Undef, ((V)(3.4)), ((V)((GZ_56 + 1D))), ((V)(2D)), ((V)(0.95)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_150, V.Undef, ((V)((-4.8))), ((V)((GZ_56 + 1.4))), ((V)(2.4)), ((V)(1D)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_150, V.Undef, ((V)(5.6)), ((V)((GZ_56 + 1.4))), ((V)(2.3)), ((V)(1D)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_150, V.Undef, ((V)((-7.6))), ((V)((GZ_56 + 1.1))), ((V)(2.1)), ((V)(1D)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_150, V.Undef, ((V)(8.2)), ((V)((GZ_56 + 1.2))), ((V)(2.4)), ((V)(1.05)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(quad_73, V.Undef, Arr(Arr(((V)((-12D))), ((V)(0D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)(0D)), ((V)(GZ_56))), Arr(((V)((-12D))), ((V)(0D)), ((V)(GZ_56)))), NewObj(1).Put("fill", ((V)("url(#ppLawn)"))).V, sv_145);
{
double i_223 = 0;
i_223 = (-12D);
while (true) {
if (!((i_223 <= 12D))) break;
double x0_225 = 0;
x0_225 = (i_223 * 0.8);
Call(quad_73, V.Undef, Arr(Arr(((V)(x0_225)), ((V)(0D)), ((V)((-0.8)))), Arr(((V)((x0_225 + 0.4))), ((V)(0D)), ((V)((-0.8)))), Arr(((V)((x0_225 + 0.4))), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(x0_225)), ((V)(0D)), ((V)(GZ_56)))), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.06))).V, sv_145);
i_223++;
}
}
Call(quad_73, V.Undef, Arr(Arr(((V)((-10D))), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(10D)), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(10D)), ((V)(1.45)), ((V)(GZ_56))), Arr(((V)((-10D))), ((V)(1.45)), ((V)(GZ_56)))), NewObj(1).Put("fill", ((V)("url(#ppFence)"))).V, sv_145);
{
V g_226 = default;
g_226 = Call(S_17, V.Undef, ((V)("g")), NewObj(3).Put("stroke", ((V)("#8a5a30"))).Put("stroke-width", ((V)(0.9))).Put("opacity", ((V)(0.7))).V, sv_145);
{
double x_227 = 0;
x_227 = (-10D);
while (true) {
if (!((x_227 <= 10D))) break;
Call(line_74, V.Undef, Arr(Arr(((V)(x_227)), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(x_227)), ((V)(1.45)), ((V)(GZ_56)))), NewObj(0).V, g_226);
x_227 = (x_227 + 0.16);
}
}
}
InvokeC(Arr(((V)(0.25)), ((V)(1.2))), "forEach", ref _ic[6], Fn((V _arrowThis236, int _argc229, V y_235, V _a232, V _a233, V _a234, V[] _rest230) => {
return Call(quad_73, V.Undef, Arr(Arr(((V)((-10D))), y_235, ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), y_235, ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), Add(y_235, ((V)(0.09))), ((V)((GZ_56 - 0.02)))), Arr(((V)((-10D))), Add(y_235, ((V)(0.09))), ((V)((GZ_56 - 0.02))))), NewObj(1).Put("fill", ((V)("#9a6436"))).V, sv_145);
}, 1, "", true));
{
double x_237 = 0;
x_237 = (-9.8);
while (true) {
if (!((x_237 <= 10D))) break;
Call(quad_73, V.Undef, Arr(Arr(((V)((x_237 - 0.05))), ((V)(0D)), ((V)((GZ_56 - 0.03)))), Arr(((V)((x_237 + 0.05))), ((V)(0D)), ((V)((GZ_56 - 0.03)))), Arr(((V)((x_237 + 0.05))), ((V)(1.52)), ((V)((GZ_56 - 0.03)))), Arr(((V)((x_237 - 0.05))), ((V)(1.52)), ((V)((GZ_56 - 0.03))))), NewObj(1).Put("fill", ((V)("#8a5a30"))).V, sv_145);
x_237 = (x_237 + 1.8);
}
}
Call(quad_73, V.Undef, Arr(Arr(((V)((-10D))), ((V)(0D)), ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), ((V)(0D)), ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), ((V)(0D)), ((V)((GZ_56 - 0.5)))), Arr(((V)((-10D))), ((V)(0D)), ((V)((GZ_56 - 0.5))))), NewObj(1).Put("fill", ((V)("#7a5a3a"))).V, sv_145);
{
double sd_239 = 0;
V rnd_240 = default;
sd_239 = 5D;
rnd_240 = Fn((V _arrowThis247, int _argc241, V _a243, V _a244, V _a245, V _a246, V[] _rest242) => {
return ((V)(((sd_239 = (((sd_239 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_248 = 0;
i_248 = 0D;
while (true) {
if (!((i_248 < 110D))) break;
double x_250 = 0;
double z_251 = 0;
Tup a_252 = default;
V k_253 = default;
double h_254 = 0;
x_250 = ((-9.6) + (ToNum(Call(rnd_240, V.Undef)) * 19.2));
z_251 = ((GZ_56 - 0.08) - (ToNum(Call(rnd_240, V.Undef)) * 0.36));
a_252 = CallT(gp_147, V.Undef, ((V)(x_250)), ((V)(z_251)));
k_253 = a_252.Get(2);
h_254 = ((0.18 + (ToNum(Call(rnd_240, V.Undef)) * 0.22)) * ToNum(k_253));
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_252.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_252.Get(1))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.03) * ToNum(k_253)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-h_254) * 0.6))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.01 * ToNum(k_253)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-h_254))))).End()))).Put("stroke", ((V)("#3f8a34"))).Put("stroke-width", ((V)(1.2))).Put("fill", ((V)("none"))).V, sv_145);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_252.Get(0), ((V)((0.01 * ToNum(k_253))))))).Put("cy", Call(r2_21, V.Undef, ((V)((ToNum(a_252.Get(1)) - h_254))))).Put("r", Call(r2_21, V.Undef, ((V)(((0.05 * ToNum(k_253)) + 0.6))))).Put("fill", GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#c9a0ff")), ((V)("#ff9a4a"))), (i_248 % 5D))).V, sv_145);
i_248++;
}
}
}
{
Tup a_255 = default;
V k_256 = default;
V X_257 = default;
V Y_258 = default;
a_255 = CallT(gp_147, V.Undef, ((V)((-3.4))), ((V)((GZ_56 - 0.9))));
k_256 = a_255.Get(2);
X_257 = Fn((V _arrowThis266, int _argc259, V v_265, V _a262, V _a263, V _a264, V[] _rest260) => {
return Call(r2_21, V.Undef, Add(a_255.Get(0), ((V)((ToNum(v_265) * ToNum(k_256))))));
}, 1, "", true);
Y_258 = Fn((V _arrowThis274, int _argc267, V v_273, V _a270, V _a271, V _a272, V[] _rest268) => {
return Call(r2_21, V.Undef, ((V)((ToNum(a_255.Get(1)) - (ToNum(v_273) * ToNum(k_256))))));
}, 1, "", true);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(X_257, V.Undef, ((V)((-0.8))))).S(" ").V(Call(Y_258, V.Undef, ((V)(0D)))).S("V").V(Call(Y_258, V.Undef, ((V)(1.7)))).S("H").V(Call(X_257, V.Undef, ((V)(0.8)))).S("V").V(Call(Y_258, V.Undef, ((V)(0D)))).S("Z").End()))).Put("fill", ((V)("#b9d0e6"))).V, sv_145);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(X_257, V.Undef, ((V)((-0.95))))).S(" ").V(Call(Y_258, V.Undef, ((V)(1.65)))).S("L").V(Call(X_257, V.Undef, ((V)(0D)))).S(" ").V(Call(Y_258, V.Undef, ((V)(2.35)))).S("L").V(Call(X_257, V.Undef, ((V)(0.95)))).S(" ").V(Call(Y_258, V.Undef, ((V)(1.65)))).S("Z").End()))).Put("fill", ((V)("#b8604a"))).V, sv_145);
Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", Call(X_257, V.Undef, ((V)((-0.32))))).Put("y", Call(Y_258, V.Undef, ((V)(1.35)))).Put("width", Call(r2_21, V.Undef, ((V)((0.64 * ToNum(k_256)))))).Put("height", Call(r2_21, V.Undef, ((V)((1.35 * ToNum(k_256)))))).Put("fill", ((V)("#8faecb"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1.2))).V, sv_145);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(X_257, V.Undef, ((V)(0.22)))).Put("cy", Call(Y_258, V.Undef, ((V)(0.7)))).Put("r", ((V)(1.3))).Put("fill", ((V)("#e6c060"))).V, sv_145);
Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", Call(X_257, V.Undef, ((V)((-0.68))))).Put("y", Call(Y_258, V.Undef, ((V)(1.35)))).Put("width", Call(r2_21, V.Undef, ((V)((0.26 * ToNum(k_256)))))).Put("height", Call(r2_21, V.Undef, ((V)((0.3 * ToNum(k_256)))))).Put("fill", ((V)("#3f6a88"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1D))).V, sv_145);
}
{
Tup a_275 = default;
V k_276 = default;
a_275 = CallT(gp_147, V.Undef, ((V)((-1.9))), ((V)((GZ_56 - 0.7))));
k_276 = a_275.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_275.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_275.Get(1))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_275.Get(1)) - (1.7 * ToNum(k_276))))))).End()))).Put("stroke", ((V)("#7a5034"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.06 * ToNum(k_276)))))).V, sv_145);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_275.Get(0)) - (0.2 * ToNum(k_276))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_275.Get(1)) - (1.6 * ToNum(k_276))))))).S("H").V(Call(r2_21, V.Undef, Add(a_275.Get(0), ((V)((0.2 * ToNum(k_276))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_275.Get(1)) - (1.95 * ToNum(k_276))))))).S("L").V(Call(r2_21, V.Undef, a_275.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_275.Get(1)) - (2.15 * ToNum(k_276))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_275.Get(0)) - (0.2 * ToNum(k_276))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_275.Get(1)) - (1.95 * ToNum(k_276))))))).S("Z").End()))).Put("fill", ((V)("#e8956a"))).V, sv_145);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, a_275.Get(0))).Put("cy", Call(r2_21, V.Undef, ((V)((ToNum(a_275.Get(1)) - (1.82 * ToNum(k_276))))))).Put("r", Call(r2_21, V.Undef, ((V)((0.05 * ToNum(k_276)))))).Put("fill", ((V)("#3a2a20"))).V, sv_145);
}
{
Tup a_277 = default;
V k_278 = default;
a_277 = CallT(gp_147, V.Undef, ((V)(2.6)), ((V)((GZ_56 - 1D))));
k_278 = a_277.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_21, V.Undef, ((V)((ToNum(a_277.Get(0)) - (0.3 * ToNum(k_278))))))).Put("cy", Call(r2_21, V.Undef, a_277.Get(1))).Put("rx", Call(r2_21, V.Undef, ((V)((1D * ToNum(k_278)))))).Put("ry", Call(r2_21, V.Undef, ((V)((0.2 * ToNum(k_278)))))).Put("fill", ((V)("#2a4a20"))).Put("opacity", ((V)(0.22))).V, sv_145);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_277.Get(0)) - (0.14 * ToNum(k_278))))))).S(" ").V(Call(r2_21, V.Undef, a_277.Get(1))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_277.Get(0)) - (0.08 * ToNum(k_278))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_277.Get(1)) - (2.2 * ToNum(k_278))))))).S("L").V(Call(r2_21, V.Undef, Add(a_277.Get(0), ((V)((0.08 * ToNum(k_278))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_277.Get(1)) - (2.2 * ToNum(k_278))))))).S("L").V(Call(r2_21, V.Undef, Add(a_277.Get(0), ((V)((0.14 * ToNum(k_278))))))).S(" ").V(Call(r2_21, V.Undef, a_277.Get(1))).S("Z").End()))).Put("fill", ((V)("#7a5034"))).V, sv_145);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_277.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_277.Get(1)) - (1.9 * ToNum(k_278))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_277.Get(0)) - (0.9 * ToNum(k_278))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_277.Get(1)) - (2D * ToNum(k_278))))))).End()))).Put("stroke", ((V)("#7a5034"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_278)))))).V, sv_145);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_277.Get(0)) - (0.7 * ToNum(k_278))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_277.Get(1)) - (1.98 * ToNum(k_278))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_277.Get(1)) - (0.75 * ToNum(k_278))))))).End()))).Put("stroke", ((V)("#5a5a5a"))).Put("stroke-width", ((V)(1D))).V, sv_145);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(7).Put("cx", Call(r2_21, V.Undef, ((V)((ToNum(a_277.Get(0)) - (0.7 * ToNum(k_278))))))).Put("cy", Call(r2_21, V.Undef, ((V)((ToNum(a_277.Get(1)) - (0.6 * ToNum(k_278))))))).Put("rx", Call(r2_21, V.Undef, ((V)((0.22 * ToNum(k_278)))))).Put("ry", Call(r2_21, V.Undef, ((V)((0.16 * ToNum(k_278)))))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#2a2a32"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_278)))))).V, sv_145);
InvokeC(Arr(Arr(((V)((-0.6))), ((V)((-2.5))), ((V)(0.8)), ((V)("#4f9a3e"))), Arr(((V)(0.55)), ((V)((-2.4))), ((V)(0.75)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-3D))), ((V)(0.9)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.5))), ((V)(0.6)), ((V)("#66b456"))), Arr(((V)(0.4)), ((V)((-3.4))), ((V)(0.55)), ((V)("#66b456")))), "forEach", ref _ic[7], Fn((V _arrowThis294, int _argc279, V _a281, V _a282, V _a283, V _a284, V[] _rest280) => {
V dx_287 = default;
V dy_289 = default;
V r_291 = default;
V c_293 = default;
{ V _t285 = ListOf(_a281);
{ V _t286 = GetIdx(_t285, 0D);
dx_287 = _t286; }
{ V _t288 = GetIdx(_t285, 1D);
dy_289 = _t288; }
{ V _t290 = GetIdx(_t285, 2D);
r_291 = _t290; }
{ V _t292 = GetIdx(_t285, 3D);
c_293 = _t292; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_277.Get(0), ((V)((ToNum(dx_287) * ToNum(k_278))))))).Put("cy", Call(r2_21, V.Undef, Add(a_277.Get(1), ((V)((ToNum(dy_289) * ToNum(k_278))))))).Put("r", Call(r2_21, V.Undef, ((V)((ToNum(r_291) * ToNum(k_278)))))).Put("fill", c_293).V, sv_145);
}, 1, "", true));
}
{
double sd_295 = 0;
V rnd_296 = default;
sd_295 = 9D;
rnd_296 = Fn((V _arrowThis303, int _argc297, V _a299, V _a300, V _a301, V _a302, V[] _rest298) => {
return ((V)(((sd_295 = (((sd_295 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_304 = 0;
i_304 = 0D;
while (true) {
if (!((i_304 < 150D))) break;
double x_306 = 0;
double z_307 = 0;
Tup a_308 = default;
double k_309 = 0;
x_306 = ((-6.5) + (ToNum(Call(rnd_296, V.Undef)) * 13D));
z_307 = ((-0.6) + (ToNum(Call(rnd_296, V.Undef)) * (GZ_56 - 1D)));
a_308 = CallT(gp_147, V.Undef, ((V)(x_306)), ((V)(z_307)));
k_309 = (ToNum(a_308.Get(2)) / 100D);
if ((((System.Math.Abs(x_306) < 1.45) && (z_307 > (-0.05))) && (z_307 < 3.75))) {
goto _cont305;
}
if (NumTruthy((i_304 % 6D))) {
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_308.Get(0)) - (3D * k_309)))))).S(" ").V(Call(r2_21, V.Undef, a_308.Get(1))).S("q").V(Call(r2_21, V.Undef, ((V)(k_309)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-6D) * k_309))))).S(" ").V(Call(r2_21, V.Undef, ((V)((2D * k_309))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-8D) * k_309))))).S("q").V(Call(r2_21, V.Undef, ((V)((0.5 * k_309))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_309))))).S(" ").V(Call(r2_21, V.Undef, ((V)((1.6 * k_309))))).S(" ").V(Call(r2_21, V.Undef, ((V)((8D * k_309))))).S("q").V(Call(r2_21, V.Undef, ((V)(k_309)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-5D) * k_309))))).S(" ").V(Call(r2_21, V.Undef, ((V)((3D * k_309))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-7D) * k_309))))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.6) * k_309))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_309))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.4 * k_309))))).S(" ").V(Call(r2_21, V.Undef, ((V)((7D * k_309))))).S("Z").End()))).Put("fill", ((V)("#3f8a34"))).Put("opacity", ((V)(0.6))).V, sv_145);
} else {
{
double j_310 = 0;
j_310 = 0D;
while (true) {
if (!((j_310 < 5D))) break;
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_308.Get(0), ((V)(((FdLibm.Cos((j_310 * 1.2566)) * 2.4) * k_309)))))).Put("cy", Call(r2_21, V.Undef, Add(a_308.Get(1), ((V)(((FdLibm.Sin((j_310 * 1.2566)) * 1.4) * k_309)))))).Put("r", Call(r2_21, V.Undef, ((V)((1.8 * k_309))))).Put("fill", ((V)("#ffffff"))).V, sv_145);
j_310++;
}
}
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, a_308.Get(0))).Put("cy", Call(r2_21, V.Undef, a_308.Get(1))).Put("r", Call(r2_21, V.Undef, ((V)((1.2 * k_309))))).Put("fill", ((V)("#ffc93a"))).V, sv_145);
}
_cont305: ;
i_304++;
}
}
}
Call(quad_73, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0.001)), ((V)(3.75)))), NewObj(1).Put("fill", ((V)("url(#ppStone)"))).V, sv_145);
Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", ((V)((-160D)))).Put("y", ((V)(150D))).Put("width", Add(W_43, ((V)(320D)))).Put("height", ((V)((ToNum(H_44) - 150D)))).Put("fill", ((V)("#ffffff"))).Put("filter", ((V)("url(#ppGrain)"))).Put("clip-path", ((V)("url(#ppPatioC)"))).Put("opacity", ((V)(0.8))).V, sv_145);
{
V cp_312 = default;
cp_312 = Call(S_17, V.Undef, ((V)("clipPath")), NewObj(1).Put("id", ((V)("ppPatioC"))).V, InvokeC(sv_145, "querySelector", ref _ic[8], ((V)("defs"))));
Call(quad_73, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0D)), ((V)(3.75)))), NewObj(0).V, cp_312);
}
{
V g_313 = default;
g_313 = Call(S_17, V.Undef, ((V)("g")), NewObj(3).Put("stroke", ((V)("#9c917f"))).Put("stroke-width", ((V)(1.1))).Put("opacity", ((V)(0.85))).V, sv_145);
{
double z_314 = 0;
double r_315 = 0;
z_314 = (-0.05);
r_315 = 0D;
while (true) {
if (!((z_314 < 3.75))) break;
Call(line_74, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.002)), ((V)(z_314))), Arr(((V)(1.45)), ((V)(0.002)), ((V)(z_314)))), NewObj(0).V, g_313);
{
double x_317 = 0;
x_317 = ((-1.45) + (NumTruthy((r_315 % 2D)) ? 0.3 : 0D));
while (true) {
if (!((x_317 < 1.45))) break;
Call(line_74, V.Undef, Arr(Arr(((V)(x_317)), ((V)(0.002)), ((V)(z_314))), Arr(((V)(x_317)), ((V)(0.002)), ((V)(Min(3.75, (z_314 + 0.42)))))), NewObj(0).V, g_313);
x_317 = (x_317 + 0.6);
}
}
z_314 = (z_314 + 0.42);
r_315++;
}
}
}
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(0.5))), Arr(((V)(0.9)), ((V)(2.9))), Arr(((V)((-0.3))), ((V)(3.4))), Arr(((V)(1.25)), ((V)(1.2)))), "forEach", ref _ic[9], Fn((V _arrowThis330, int _argc319, V _a321, V _a322, V _a323, V _a324, V[] _rest320) => {
Tup a_331 = default;
V k_332 = default;
V x_327 = default;
V z_329 = default;
{ V _t325 = ListOf(_a321);
{ V _t326 = GetIdx(_t325, 0D);
x_327 = _t326; }
{ V _t328 = GetIdx(_t325, 1D);
z_329 = _t328; }
}
a_331 = CallT(gp_147, V.Undef, x_327, z_329);
k_332 = a_331.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_21, V.Undef, a_331.Get(0))).Put("cy", Call(r2_21, V.Undef, a_331.Get(1))).Put("rx", Call(r2_21, V.Undef, ((V)((0.12 * ToNum(k_332)))))).Put("ry", Call(r2_21, V.Undef, ((V)((0.03 * ToNum(k_332)))))).Put("fill", ((V)("#6f9a4a"))).Put("opacity", ((V)(0.5))).V, sv_145);
return default;
}, 1, "", true));
Call(quad_73, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.02)))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.02))))), NewObj(1).Put("fill", ((V)("#a89e8c"))).V, sv_145);
Call(quad_73, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.8))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.8)))), NewObj(1).Put("fill", ((V)("#a89e8c"))).V, sv_145);
Call(quad_73, V.Undef, Arr(Arr(((V)(((-TW_47) + 0D))), ((V)(0.004)), ((V)((Z0_48 + 0.35)))), Arr(((V)((TW_47 + 0.25))), ((V)(0.004)), ((V)((Z0_48 + 0.35)))), Arr(((V)((TW_47 + 0.45))), ((V)(0.004)), ((V)((Z1_49 - 0.1)))), Arr(((V)(((-TW_47) + 0.2))), ((V)(0.004)), ((V)((Z1_49 - 0.1))))), NewObj(2).Put("fill", ((V)("#2a2018"))).Put("opacity", ((V)(0.22))).V, sv_145);
InvokeC(Arr(Arr(((V)((-1.3))), ((V)(3.55))), Arr(((V)(1.3)), ((V)(3.55)))), "forEach", ref _ic[12], Fn((V _arrowThis344, int _argc333, V _a335, V _a336, V _a337, V _a338, V[] _rest334) => {
Tup a_345 = default;
V k_346 = default;
V x_341 = default;
V z_343 = default;
{ V _t339 = ListOf(_a335);
{ V _t340 = GetIdx(_t339, 0D);
x_341 = _t340; }
{ V _t342 = GetIdx(_t339, 1D);
z_343 = _t342; }
}
a_345 = CallT(gp_147, V.Undef, x_341, z_343);
k_346 = a_345.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_345.Get(0)) - (0.17 * ToNum(k_346))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_345.Get(1)) - (0.36 * ToNum(k_346))))))).S("H").V(Call(r2_21, V.Undef, Add(a_345.Get(0), ((V)((0.17 * ToNum(k_346))))))).S("L").V(Call(r2_21, V.Undef, Add(a_345.Get(0), ((V)((0.13 * ToNum(k_346))))))).S(" ").V(Call(r2_21, V.Undef, a_345.Get(1))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(a_345.Get(0)) - (0.13 * ToNum(k_346))))))).S("Z").End()))).Put("fill", ((V)("#c96a44"))).V, sv_145);
InvokeC(Arr(Arr(((V)((-0.12))), ((V)((-0.5))), ((V)(0.14))), Arr(((V)(0.1)), ((V)((-0.54))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.66))), ((V)(0.15))), Arr(((V)((-0.04))), ((V)((-0.4))), ((V)(0.12)))), "forEach", ref _ic[10], Fn((V _arrowThis361, int _argc347, V _a349, V i_353, V _a351, V _a352, V[] _rest348) => {
V dx_356 = default;
V dy_358 = default;
V r_360 = default;
{ V _t354 = ListOf(_a349);
{ V _t355 = GetIdx(_t354, 0D);
dx_356 = _t355; }
{ V _t357 = GetIdx(_t354, 1D);
dy_358 = _t357; }
{ V _t359 = GetIdx(_t354, 2D);
r_360 = _t359; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_345.Get(0), ((V)((ToNum(dx_356) * ToNum(k_346))))))).Put("cy", Call(r2_21, V.Undef, Add(a_345.Get(1), ((V)((ToNum(dy_358) * ToNum(k_346))))))).Put("r", Call(r2_21, V.Undef, ((V)((ToNum(r_360) * ToNum(k_346)))))).Put("fill", ((V)((NumTruthy((ToNum(i_353) % 2D)) ? "#4f9a3e" : "#5aa84a")))).V, sv_145);
}, 2, "", true));
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.58)))), Arr(((V)(0.09)), ((V)((-0.62)))), Arr(((V)(0.02)), ((V)((-0.46))))), "forEach", ref _ic[11], Fn((V _arrowThis374, int _argc362, V _a364, V i_368, V _a366, V _a367, V[] _rest363) => {
V dx_371 = default;
V dy_373 = default;
{ V _t369 = ListOf(_a364);
{ V _t370 = GetIdx(_t369, 0D);
dx_371 = _t370; }
{ V _t372 = GetIdx(_t369, 1D);
dy_373 = _t372; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_345.Get(0), ((V)((ToNum(dx_371) * ToNum(k_346))))))).Put("cy", Call(r2_21, V.Undef, Add(a_345.Get(1), ((V)((ToNum(dy_373) * ToNum(k_346))))))).Put("r", Call(r2_21, V.Undef, ((V)(((0.04 * ToNum(k_346)) + 0.4))))).Put("fill", GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_368)).V, sv_145);
}, 2, "", true));
return default;
}, 1, "", true));
{
Tup a_375 = default;
V k_376 = default;
a_375 = CallT(gp_147, V.Undef, ((V)(1.75)), ((V)(2.4)));
k_376 = a_375.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_375.Get(0)) - (0.13 * ToNum(k_376))))))).S(" ").V(Call(r2_21, V.Undef, a_375.Get(1))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_375.Get(1)) - (0.22 * ToNum(k_376))))))).S("H").V(Call(r2_21, V.Undef, Add(a_375.Get(0), ((V)((0.13 * ToNum(k_376))))))).S("V").V(Call(r2_21, V.Undef, a_375.Get(1))).S("Z").End()))).Put("fill", ((V)("#4fa8e8"))).Put("stroke", ((V)("#2f78b8"))).Put("stroke-width", ((V)(0.8))).V, sv_145);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, Add(a_375.Get(0), ((V)((0.13 * ToNum(k_376))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_375.Get(1)) - (0.18 * ToNum(k_376))))))).S("L").V(Call(r2_21, V.Undef, Add(a_375.Get(0), ((V)((0.3 * ToNum(k_376))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_375.Get(1)) - (0.32 * ToNum(k_376))))))).End()))).Put("stroke", ((V)("#2f78b8"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.03 * ToNum(k_376)))))).V, sv_145);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_375.Get(0)) - (0.08 * ToNum(k_376))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_375.Get(1)) - (0.22 * ToNum(k_376))))))).S("Q").V(Call(r2_21, V.Undef, a_375.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_375.Get(1)) - (0.36 * ToNum(k_376))))))).S(" ").V(Call(r2_21, V.Undef, Add(a_375.Get(0), ((V)((0.08 * ToNum(k_376))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_375.Get(1)) - (0.22 * ToNum(k_376))))))).End()))).Put("stroke", ((V)("#2f78b8"))).Put("stroke-width", ((V)(1D))).Put("fill", ((V)("none"))).V, sv_145);
}
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-160D)))).Put("y", ((V)((-20D)))).Put("width", Add(W_43, ((V)(320D)))).Put("height", Add(H_44, ((V)(40D)))).Put("fill", ((V)("url(#ppSun)"))).V, sv_145);
return default;
}, 1, "drawScene", false);
newBall_130 = Fn((V _self377, int _argc378, V who_384, V _a381, V _a382, V _a383, V[] _rest379) => {
if (_self377.IsNullish) _self377 = GlobalV;
b_113 = NewObj(8).Put("x", (Truthy(who_384) ? ox_110 : ((V)(px_107)))).Put("y", ((V)((TY_51 + 0.3)))).Put("z", ((V)((Truthy(who_384) ? (ZO_55 - 0.02) : (ZP_54 + 0.02))))).Put("vx", ((V)(0D))).Put("vy", ((V)(0D))).Put("vz", ((V)(0D))).Put("bounces", ((V)(0D))).Put("side", ((V)((-1D)))).V;
phase_119.Set("serve");
ph0_120 = tNow_121;
serve_117 = who_384;
if (!(Truthy(who_384))) {
InvokeC(ctx_40, "hint", ref _ic[13], ((V)("Tap to serve \u00b7 slide to move")));
}
return default;
}, 1, "newBall", false);
send_131 = Fn((V _self385, int _argc386, V from_392, V lx_393, V lz_394, V _a391, V[] _rest387) => {
double T_395 = 0;
if (_self385.IsNullish) _self385 = GlobalV;
T_395 = (Max(0.4, (0.62 - (rally_115 * 0.01))) * (Truthy(from_392) ? 1.05 : 1D));
{
double i_396 = 0;
i_396 = 0D;
while (true) {
if (!((i_396 < 12D))) break;
double tn_398 = 0;
Set(b_113, "vx", ((V)(((ToNum(lx_393) - ToNum(GetC(b_113, "x", ref _ic[14]))) / T_395))));
Set(b_113, "vz", ((V)(((ToNum(lz_394) - ToNum(GetC(b_113, "z", ref _ic[15]))) / T_395))));
Set(b_113, "vy", ((V)(((((TY_51 + BR_53) - ToNum(GetC(b_113, "y", ref _ic[16]))) + (((0.5 * G_46) * T_395) * T_395)) / T_395))));
tn_398 = ((ZN_50 - ToNum(GetC(b_113, "z", ref _ic[17]))) / ToNum(GetC(b_113, "vz", ref _ic[18])));
if ((!(((tn_398 > 0D) && (tn_398 < T_395))) || ((ToNum(Add(GetC(b_113, "y", ref _ic[19]), ((V)((ToNum(GetC(b_113, "vy", ref _ic[20])) * tn_398))))) - (((0.5 * G_46) * tn_398) * tn_398)) >= (((TY_51 + NH_52) + BR_53) + 0.03)))) {
break;
}
T_395 = (T_395 * 1.1);
i_396++;
}
}
Set(b_113, "bounces", ((V)(0D)));
Set(b_113, "side", from_392);
lastHit_124 = from_392;
return default;
}, 3, "send", false);
hitByMe_132 = Fn((V _self399, int _argc400, V _a402, V _a403, V _a404, V _a405, V[] _rest401) => {
V off_406 = default;
V lx_407 = default;
double lz_408 = 0;
Tup s_409 = default;
if (_self399.IsNullish) _self399 = GlobalV;
off_406 = Call(cl_19, V.Undef, ((V)(((ToNum(GetC(b_113, "x", ref _ic[21])) - ToNum(pxT_108)) / (REACH_64 + ASSIST_65)))), ((V)((-1D))), ((V)(1D)));
lx_407 = Call(cl_19, V.Undef, Add(Add(Add(GetC(b_113, "x", ref _ic[22]), ((V)((ToNum(off_406) * 0.45)))), ((V)((ToNum(Call(cl_19, V.Undef, ((V)(pv_109)), ((V)((-3D))), ((V)(3D)))) * 0.18)))), ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[23])) - 0.5) * 0.06)))), ((V)(((-TW_47) + 0.06))), ((V)((TW_47 - 0.06))));
lz_408 = (2.25 + (ToNum(InvokeC(G("Math"), "random", ref _ic[24])) * 0.5));
Call(send_131, V.Undef, ((V)(0D)), lx_407, ((V)(lz_408)));
rally_115++;
myHitAt_106 = tNow_121;
if (((ToNum(tNow_121) - ToNum(swingP_122)) > 250D)) {
swingP_122 = tNow_121;
}
InvokeC(SFX_23, "pop", ref _ic[25]);
s_409 = CallT(P_45, V.Undef, GetC(b_113, "x", ref _ic[26]), GetC(b_113, "y", ref _ic[27]), GetC(b_113, "z", ref _ic[28]));
Invoke(ctx_40, "burst", s_409.Get(0), s_409.Get(1), ((V)("spark")), ((V)(5D)), NewObj(2).Put("v", ((V)(70D))).Put("life", ((V)(0.35))).V);
if (((rally_115 > 1D) && ((rally_115 % 5D) == 0D))) {
InvokeC(ctx_40, "toast", ref _ic[29], ((V)(JsStrBuf.Begin().S("Rally ").N(rally_115).S("!").End())), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.3))), ((V)("#ffe36e")));
}
return default;
}, 0, "hitByMe", false);
hitByOpp_133 = Fn((V _self410, int _argc411, V _a413, V _a414, V _a415, V _a416, V[] _rest412) => {
double away_417 = 0;
double aim_418 = 0;
double lz_419 = 0;
double kx_420 = 0;
V lx_421 = default;
V xc_422 = default;
if (_self410.IsNullish) _self410 = GlobalV;
away_417 = ((System.Math.Abs(px_107) < 0.25) ? (LtN(InvokeC(G("Math"), "random", ref _ic[30]), 0.5) ? (-1D) : 1D) : (-Sign(px_107)));
aim_418 = (Lt(InvokeC(G("Math"), "random", ref _ic[33]), skill_125) ? (away_417 * (0.3 + (ToNum(InvokeC(G("Math"), "random", ref _ic[31])) * 0.25))) : ((ToNum(InvokeC(G("Math"), "random", ref _ic[32])) - 0.5) * 0.7));
lz_419 = (0.8 + (ToNum(InvokeC(G("Math"), "random", ref _ic[34])) * 0.55));
kx_420 = ((ToNum(GetC(b_113, "z", ref _ic[35])) - ZP_54) / (ToNum(GetC(b_113, "z", ref _ic[36])) - lz_419));
lx_421 = Call(cl_19, V.Undef, ((V)(aim_418)), ((V)(((-TW_47) + 0.08))), ((V)((TW_47 - 0.08))));
xc_422 = Add(GetC(b_113, "x", ref _ic[37]), ((V)(((ToNum(lx_421) - ToNum(GetC(b_113, "x", ref _ic[38]))) * kx_420))));
if ((System.Math.Abs(ToNum(xc_422)) > XCM_67)) {
lx_421 = Add(GetC(b_113, "x", ref _ic[39]), ((V)((((Sign(ToNum(xc_422)) * XCM_67) - ToNum(GetC(b_113, "x", ref _ic[40]))) / kx_420))));
}
Call(send_131, V.Undef, ((V)(1D)), Call(cl_19, V.Undef, lx_421, ((V)(((-TW_47) + 0.08))), ((V)((TW_47 - 0.08)))), ((V)(lz_419)));
rally_115++;
if (((ToNum(tNow_121) - ToNum(swingO_123)) > 250D)) {
swingO_123 = tNow_121;
}
InvokeC(SFX_23, "tap", ref _ic[41]);
return default;
}, 0, "hitByOpp", false);
point_134 = Fn((V _self423, int _argc424, V win_430, V why_431, V _a428, V _a429, V[] _rest425) => {
if (_self423.IsNullish) _self423 = GlobalV;
if (string.Equals(phase_119.Str, "point")) {
return default;
}
phase_119.Set("point");
ph0_120 = tNow_121;
IncK(pts_114, ((V)((Truthy(win_430) ? 0D : 1D))), 1D, false);
best_116 = Max(best_116, rally_115);
Call(say_129, V.Undef);
if (Truthy(win_430)) {
Invoke(ctx_40, "add", ((V)(10D)), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.42))), (why_431 is var _t432 && Truthy(_t432) ? _t432 : ((V)("Point!"))), ((V)("#ffe36e")));
InvokeC(SFX_23, "score", ref _ic[42]);
InvokeC(me_88, "play", ref _ic[43], ((V)("happy")));
InvokeC(opp_87, "play", ref _ic[44], ((V)("surprised")));
} else {
InvokeC(ctx_40, "toast", ref _ic[45], (why_431 is var _t433 && Truthy(_t433) ? _t433 : ((V)(JsStrBuf.Begin().S("Point ").V(okName_86).End()))), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.42))), ((V)("#ffffff")));
InvokeC(SFX_23, "miss", ref _ic[46]);
InvokeC(opp_87, "play", ref _ic[47], ((V)("happy")));
}
rally_115 = 0D;
skill_125 = Call(cl_19, V.Undef, ((V)(((0.5 + ((ToNum(GetIdx(pts_114, 0D)) - ToNum(GetIdx(pts_114, 1D))) * 0.06)) + (ToNum(Add(GetIdx(pts_114, 0D), GetIdx(pts_114, 1D))) * 0.015)))), ((V)(0.4)), ((V)(0.85)));
return default;
}, 2, "point", false);
swingPose_135 = Fn((V _self434, int _argc435, V wind_441, V since_442, V q_443, V _a440, V[] _rest436) => {
V R_444 = default;
V Bk_445 = default;
V Ht_446 = default;
V mix_447 = default;
V p_448 = default;
if (_self434.IsNullish) _self434 = GlobalV;
R_444 = NewObj(9).Put("a", ((V)(92D))).Put("hx", ((V)(2D))).Put("hy", ((V)(0D))).Put("hz", ((V)(0D))).Put("lean", ((V)(0.2))).Put("lift", ((V)(0D))).Put("sq", ((V)(0.03))).Put("yaw", ((V)(0D))).Put("rot", ((V)(10D))).V;
Bk_445 = NewObj(9).Put("a", ((V)(80D))).Put("hx", ((V)(7D))).Put("hy", ((V)(2D))).Put("hz", ((V)((-9D)))).Put("lean", ((V)((-0.4)))).Put("lift", ((V)(0D))).Put("sq", ((V)(0.06))).Put("yaw", ((V)(14D))).Put("rot", ((V)(35D))).V;
Ht_446 = NewObj(9).Put("a", ((V)(96D))).Put("hx", ((V)((-2D)))).Put("hy", ((V)((-1D)))).Put("hz", ((V)(11D))).Put("lean", ((V)(0.9))).Put("lift", ((V)(0.6))).Put("sq", ((V)((-0.02)))).Put("yaw", ((V)((-18D)))).Put("rot", ((V)((-5D)))).V;
mix_447 = Fn((V _arrowThis458, int _argc449, V A_455, V B2_456, V u_457, V _a454, V[] _rest450) => {
V o_459 = default;
o_459 = NewObj(0).V;
{
foreach (V _k460 in ForInKeys(A_455)) {
V k_461 = default;
k_461 = _k460;
SetK(o_459, k_461, Call(lerp_20, V.Undef, GetK(A_455, k_461), GetK(B2_456, k_461), u_457));
}
}
return o_459;
return default;
}, 3, "", true);
p_448 = Call(mix_447, V.Undef, R_444, Bk_445, Call(SM_57, V.Undef, wind_441));
if ((GeN(since_442, 0D) && LtN(since_442, 560D))) {
if (LtN(since_442, 110D)) {
p_448 = Call(mix_447, V.Undef, p_448, Ht_446, ((V)(H462((ToNum(since_442) / 110D)))));
} else {
if (LtN(since_442, 260D)) {
p_448 = Ht_446;
} else {
p_448 = Call(mix_447, V.Undef, Ht_446, R_444, Call(SM_57, V.Undef, ((V)(((ToNum(since_442) - 260D) / 300D)))));
}
}
}
return p_448;
return default;
}, 3, "swingPose", false);
poseCreature_136 = Fn((V _self464, int _argc465, V c_471, V Q_472, V p_473, V run_474, V[] _rest466) => {
V E_479 = default;
V dt_475 = default;
V spin_476 = default;
V yaw0_477 = default;
V extra_478 = default;
if (_self464.IsNullish) _self464 = GlobalV;
dt_475 = (_argc465 > 4 ? _rest466[0] : V.Undef);
spin_476 = (_argc465 > 5 ? _rest466[1] : V.Undef);
yaw0_477 = (_argc465 > 6 ? _rest466[2] : V.Undef);
extra_478 = (_argc465 > 7 ? _rest466[3] : V.Undef);
E_479 = Object_assign(NewObj(3).Put("lean", GetC(p_473, "lean", ref _ic[48])).Put("lift", GetC(p_473, "lift", ref _ic[49])).Put("sq", GetC(p_473, "sq", ref _ic[50])).V, (extra_478 is var _t480 && Truthy(_t480) ? _t480 : NewObj(0).V));
SetK(E_479, GetC(Q_472, "arm", ref _ic[52]), GetC(p_473, "a", ref _ic[51]));
SetK(E_479, ((V)((GtN(GetC(Q_472, "side", ref _ic[56]), 0D) ? "hLx" : "hRx"))), (GtN(GetC(Q_472, "side", ref _ic[55]), 0D) ? GetC(p_473, "hx", ref _ic[53]) : ((V)((-ToNum(GetC(p_473, "hx", ref _ic[54])))))));
SetK(E_479, ((V)((GtN(GetC(Q_472, "side", ref _ic[58]), 0D) ? "hLy" : "hRy"))), GetC(p_473, "hy", ref _ic[57]));
SetK(E_479, ((V)((GtN(GetC(Q_472, "side", ref _ic[60]), 0D) ? "hLz" : "hRz"))), GetC(p_473, "hz", ref _ic[59]));
InvokeC(c_471, "pose", ref _ic[61], E_479);
Set(GetC(Q_472, "ws", ref _ic[62]), "run", ((V)((GtN(run_474, 0.55) ? 1D : 0D))));
if (Truthy((GetC(G("window"), "HouseWalk", ref _ic[63]) is var _t481 && !Truthy(_t481) ? _t481 : (GtN(run_474, 0.02) ? V.True : V.False)))) {
try {
Invoke(GetC(G("window"), "HouseWalk", ref _ic[67]), "step", GetC(c_471, "key", ref _ic[64]), GetC(Q_472, "ws", ref _ic[65]), GetC(c_471, "E", ref _ic[66]), ((V)(Min(1D, (ToNum(run_474) * 1.3)))), dt_475, ((V)((0.7 + (ToNum(run_474) * 1.6)))), spin_476);
} catch (System.Exception _ex482) {
V e_483 = default;
e_483 = Caught(_ex482);

}
}
InvokeC(c_471, "yaw", ref _ic[70], Add(yaw0_477, ((V)((ToNum(GetC(p_473, "yaw", ref _ic[68])) * ToNum(GetC(Q_472, "side", ref _ic[69])))))));
Set(Q_472, "rot", Add(GetC(Q_472, "rot0", ref _ic[71]), ((V)((ToNum(GetC(p_473, "rot", ref _ic[72])) * ToNum(GetC(Q_472, "side", ref _ic[73])))))));
return default;
}, 8, "poseCreature", false);
{ V _t484 = ctx_40;
if (_t484.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t484));
{ V _t485 = Get(_t484, "bg");
bg_41 = _t485; }
{ V _t486 = Get(_t484, "fg");
fg_42 = _t486; }
{ V _t487 = Get(_t484, "W");
W_43 = _t487; }
{ V _t488 = Get(_t484, "H");
H_44 = _t488; } }
P_45 = InvokeC(YG_16, "cam", ref _ic[74], ((V)(2D)), ((V)(2.32)), ((V)(14D)), ((V)(262D)));
G_46 = 8.2;
TW_47 = 0.6;
Z0_48 = 0.55;
Z1_49 = 2.95;
ZN_50 = 1.75;
TY_51 = 0.76;
NH_52 = 0.13;
BR_53 = 0.022;
ZP_54 = 0.45;
ZO_55 = 3.06;
GZ_56 = 7D;
SM_57 = GetC(YG_16, "SM", ref _ic[75]);
eo_58 = Fn((V _arrowThis495, int _argc489, V u_463, V _a492, V _a493, V _a494, V[] _rest490) => {
return ((V)((1D - ((1D - ToNum(u_463)) * (1D - ToNum(u_463))))));
}, 1, "", true);
stage_59 = GetC(GetC(ctx_40, "crl", ref _ic[76]), "parentNode", ref _ic[77]);
PAN0_60 = 0D;
PANK_61 = 0D;
KP_62 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(TY_51)), ((V)(ZP_54))).Get(2);
PXM_63 = 1D;
REACH_64 = 0.18;
ASSIST_65 = 0.12;
OXM_66 = 1D;
XCM_67 = 0.95;
fingerToPx_68 = Fn((V _arrowThis503, int _argc496, V x_502, V _a499, V _a500, V _a501, V[] _rest497) => {
return Call(cl_19, V.Undef, ((V)((((ToNum(x_502) - (ToNum(W_43) / 2D)) - PAN0_60) / (ToNum(KP_62) - PANK_61)))), ((V)((-PXM_63))), ((V)(PXM_63)));
}, 1, "", true);
svgL_69 = Fn((V _arrowThis510, int _argc504, V _a506, V _a507, V _a508, V _a509, V[] _rest505) => {
V e_511 = default;
e_511 = InvokeC(G("document"), "createElementNS", ref _ic[78], ((V)("http://www.w3.org/2000/svg")), ((V)("svg")));
InvokeC(e_511, "setAttribute", ref _ic[79], ((V)("viewBox")), ((V)(JsStrBuf.Begin().S("0 0 ").V(W_43).S(" ").V(H_44).End())));
InvokeC(e_511, "setAttribute", ref _ic[80], ((V)("class")), ((V)("yg-layer")));
InvokeC(e_511, "setAttribute", ref _ic[81], ((V)("preserveAspectRatio")), ((V)("none")));
Set(GetC(e_511, "style", ref _ic[82]), "overflow", ((V)("visible")));
return e_511;
return default;
}, 0, "", true);
scene_70 = Call(svgL_69, V.Undef);
InvokeC(stage_59, "insertBefore", ref _ic[83], scene_70, bg_41);
oppL_71 = Call(D_18, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-layer yg-crl"))).V);
tbl_72 = Call(svgL_69, V.Undef);
InvokeC(stage_59, "insertBefore", ref _ic[85], oppL_71, GetC(ctx_40, "crl", ref _ic[84]));
InvokeC(stage_59, "insertBefore", ref _ic[87], tbl_72, GetC(ctx_40, "crl", ref _ic[86]));
quad_73 = Fn((V _arrowThis521, int _argc512, V pts_518, V a_519, V p_520, V _a517, V[] _rest513) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(NewObj(1).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_518, "map", ref _ic[88], Fn((V _arrowThis529, int _argc522, V q_528, V _a525, V _a526, V _a527, V[] _rest523) => {
Tup s_530 = default;
s_530 = CallT(P_45, V.Undef, GetIdx(q_528, 0D), GetIdx(q_528, 1D), GetIdx(q_528, 2D));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_530.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_530.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[89], ((V)("L")))).S("Z").End()))).V, a_519), p_520);
}, 3, "", true);
line_74 = Fn((V _arrowThis540, int _argc531, V pts_537, V a_538, V p_539, V _a536, V[] _rest532) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_537, "map", ref _ic[90], Fn((V _arrowThis548, int _argc541, V q_547, V _a544, V _a545, V _a546, V[] _rest542) => {
Tup s_549 = default;
s_549 = CallT(P_45, V.Undef, GetIdx(q_547, 0D), GetIdx(q_547, 1D), GetIdx(q_547, 2D));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_549.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_549.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[91], ((V)("L")))).End()))).Put("fill", ((V)("none"))).V, a_538), p_539);
}, 3, "", true);
Call(drawScene_75, V.Undef, scene_70);
{
V g0_550 = default;
V ln_551 = default;
g0_550 = Call(P_45, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(((Z0_48 + Z1_49) / 2D))));
InvokeC(Arr(Arr(((V)(((-TW_47) + 0.08))), ((V)((Z1_49 - 0.15)))), Arr(((V)((TW_47 - 0.08))), ((V)((Z1_49 - 0.15))))), "forEach", ref _ic[92], Fn((V _arrowThis563, int _argc552, V _a554, V _a555, V _a556, V _a557, V[] _rest553) => {
Tup a_564 = default;
Tup b2_565 = default;
Tup w_566 = default;
V x_560 = default;
V z_562 = default;
{ V _t558 = ListOf(_a554);
{ V _t559 = GetIdx(_t558, 0D);
x_560 = _t559; }
{ V _t561 = GetIdx(_t558, 1D);
z_562 = _t561; }
}
a_564 = CallT(P_45, V.Undef, x_560, ((V)(0.05)), z_562);
b2_565 = CallT(P_45, V.Undef, x_560, ((V)((TY_51 - 0.03))), z_562);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_564.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_564.Get(1))).S("L").V(Call(r2_21, V.Undef, b2_565.Get(0))).S(" ").V(Call(r2_21, V.Undef, b2_565.Get(1))).End()))).Put("stroke", ((V)("#2a2a34"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.045 * ToNum(a_564.Get(2))))))).Put("stroke-linecap", ((V)("round"))).V, tbl_72);
w_566 = CallT(P_45, V.Undef, x_560, ((V)(0.03)), z_562);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, w_566.Get(0))).Put("cy", Call(r2_21, V.Undef, w_566.Get(1))).Put("r", Call(r2_21, V.Undef, ((V)((0.04 * ToNum(w_566.Get(2))))))).Put("fill", ((V)("#1a1a22"))).V, tbl_72);
return default;
}, 1, "", true));
Call(line_74, V.Undef, Arr(Arr(((V)(((-TW_47) + 0.08))), ((V)(0.3)), ((V)((Z1_49 - 0.15)))), Arr(((V)((TW_47 - 0.08))), ((V)(0.3)), ((V)((Z1_49 - 0.15))))), NewObj(2).Put("stroke", ((V)("#2a2a34"))).Put("stroke-width", ((V)(2D))).V, tbl_72);
Call(quad_73, V.Undef, Arr(Arr(((V)((-TW_47))), ((V)((TY_51 - 0.045))), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)((TY_51 - 0.045))), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z0_48))), Arr(((V)((-TW_47))), ((V)(TY_51)), ((V)(Z0_48)))), NewObj(1).Put("fill", ((V)("#1d4a86"))).V, tbl_72);
Call(quad_73, V.Undef, Arr(Arr(((V)(TW_47)), ((V)((TY_51 - 0.045))), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)((TY_51 - 0.045))), ((V)(Z1_49))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z1_49))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z0_48)))), NewObj(1).Put("fill", ((V)("#1a4278"))).V, tbl_72);
Call(quad_73, V.Undef, Arr(Arr(((V)((-TW_47))), ((V)(TY_51)), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z1_49))), Arr(((V)((-TW_47))), ((V)(TY_51)), ((V)(Z1_49)))), NewObj(1).Put("fill", ((V)("#2d6cc0"))).V, tbl_72);
ln_551 = Fn((V _arrowThis576, int _argc567, V a_573, V b2_574, V w_575, V _a572, V[] _rest568) => {
Tup p_577 = default;
Tup q_578 = default;
p_577 = CallT(P_45, V.Undef, GetIdx(a_573, 0D), ((V)((TY_51 + 0.001))), GetIdx(a_573, 1D));
q_578 = CallT(P_45, V.Undef, GetIdx(b2_574, 0D), ((V)((TY_51 + 0.001))), GetIdx(b2_574, 1D));
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, p_577.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_577.Get(1))).S("L").V(Call(r2_21, V.Undef, q_578.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_578.Get(1))).End()))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", w_575).Put("opacity", ((V)(0.92))).V, tbl_72);
return default;
}, 3, "", true);
Call(ln_551, V.Undef, Arr(((V)(((-TW_47) + 0.015))), ((V)(Z0_48))), Arr(((V)(((-TW_47) + 0.015))), ((V)(Z1_49))), ((V)(2.4)));
Call(ln_551, V.Undef, Arr(((V)((TW_47 - 0.015))), ((V)(Z0_48))), Arr(((V)((TW_47 - 0.015))), ((V)(Z1_49))), ((V)(2.4)));
Call(ln_551, V.Undef, Arr(((V)((-TW_47))), ((V)((Z0_48 + 0.01)))), Arr(((V)(TW_47)), ((V)((Z0_48 + 0.01)))), ((V)(2.4)));
Call(ln_551, V.Undef, Arr(((V)((-TW_47))), ((V)((Z1_49 - 0.01)))), Arr(((V)(TW_47)), ((V)((Z1_49 - 0.01)))), ((V)(1.6)));
Call(ln_551, V.Undef, Arr(((V)(0D)), ((V)(Z0_48))), Arr(((V)(0D)), ((V)(Z1_49))), ((V)(1.2)));
Call(quad_73, V.Undef, Arr(Arr(((V)(((-TW_47) + 0.1))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.15)))), Arr(((V)((-0.05))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.15)))), Arr(((V)((-0.25))), ((V)((TY_51 + 0.001))), ((V)((Z1_49 - 0.2)))), Arr(((V)(((-TW_47) + 0.1))), ((V)((TY_51 + 0.001))), ((V)((Z1_49 - 0.2))))), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.07))).V, tbl_72);
Call(quad_73, V.Undef, Arr(Arr(((V)(0.15)), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.2)))), Arr(((V)((TW_47 - 0.05))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.2)))), Arr(((V)((TW_47 - 0.05))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.6)))), Arr(((V)(0.3)), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.6))))), NewObj(2).Put("fill", ((V)("#fff4d0"))).Put("opacity", ((V)(0.08))).V, tbl_72);
}
ballFarSh_76 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)("#10203a"))).Put("opacity", ((V)(0.3))).V, tbl_72);
ballFar_77 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_72);
netG_78 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_72);
ballNear_79 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_72);
ballBack_80 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_42);
{
V a_579 = default;
V b2_580 = default;
V c_581 = default;
V d_582 = default;
JsStrBuf m_583 = null;
a_579 = Call(P_45, V.Undef, ((V)(((-TW_47) - 0.06))), ((V)(TY_51)), ((V)(ZN_50)));
b2_580 = Call(P_45, V.Undef, ((V)((TW_47 + 0.06))), ((V)(TY_51)), ((V)(ZN_50)));
c_581 = Call(P_45, V.Undef, ((V)((TW_47 + 0.06))), ((V)((TY_51 + NH_52))), ((V)(ZN_50)));
d_582 = Call(P_45, V.Undef, ((V)(((-TW_47) - 0.06))), ((V)((TY_51 + NH_52))), ((V)(ZN_50)));
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_579, b2_580, c_581, d_582), "map", ref _ic[93], Fn((V _arrowThis591, int _argc584, V s_590, V _a587, V _a588, V _a589, V[] _rest585) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetIdx(s_590, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(s_590, 1D))).End()));
}, 1, "", true)), "join", ref _ic[94], ((V)("L")))).S("Z").End()))).Put("fill", ((V)("#eef2f8"))).Put("opacity", ((V)(0.5))).V, netG_78);
m_583 = JsStrBuf.Local("");
{
double i_592 = 0;
i_592 = 0D;
while (true) {
if (!((i_592 <= 30D))) break;
double x_594 = 0;
Tup p_595 = default;
Tup q_596 = default;
x_594 = (((-TW_47) - 0.06) + ((((2D * TW_47) + 0.12) * i_592) / 30D));
p_595 = CallT(P_45, V.Undef, ((V)(x_594)), ((V)(TY_51)), ((V)(ZN_50)));
q_596 = CallT(P_45, V.Undef, ((V)(x_594)), ((V)((TY_51 + NH_52))), ((V)(ZN_50)));
m_583.S("M").V(Call(r2_21, V.Undef, p_595.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_595.Get(1))).S("L").V(Call(r2_21, V.Undef, q_596.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_596.Get(1)));
i_592++;
}
}
{
double j_597 = 0;
j_597 = 1D;
while (true) {
if (!((j_597 < 4D))) break;
double y_599 = 0;
Tup p_600 = default;
Tup q_601 = default;
y_599 = (TY_51 + ((NH_52 * j_597) / 4D));
p_600 = CallT(P_45, V.Undef, ((V)(((-TW_47) - 0.06))), ((V)(y_599)), ((V)(ZN_50)));
q_601 = CallT(P_45, V.Undef, ((V)((TW_47 + 0.06))), ((V)(y_599)), ((V)(ZN_50)));
m_583.S("M").V(Call(r2_21, V.Undef, p_600.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_600.Get(1))).S("L").V(Call(r2_21, V.Undef, q_601.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_601.Get(1)));
j_597++;
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(m_583.Str))).Put("stroke", ((V)("#3a3a44"))).Put("stroke-width", ((V)(0.6))).Put("opacity", ((V)(0.6))).V, netG_78);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetIdx(d_582, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(d_582, 1D))).S("L").V(Call(r2_21, V.Undef, GetIdx(c_581, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(c_581, 1D))).End()))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(3D))).V, netG_78);
InvokeC(Arr(a_579, b2_580), "forEach", ref _ic[95], Fn((V _arrowThis610, int _argc602, V s_608, V i_609, V _a606, V _a607, V[] _rest603) => {
V t_611 = default;
t_611 = GetK(Arr(d_582, c_581), i_609);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetIdx(s_608, 0D))).S(" ").V(Call(r2_21, V.Undef, Add(GetIdx(s_608, 1D), ((V)(3D))))).S("L").V(Call(r2_21, V.Undef, GetIdx(t_611, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(t_611, 1D))).End()))).Put("stroke", ((V)("#3a3a44"))).Put("stroke-width", ((V)(3D))).V, netG_78);
return default;
}, 2, "", true));
}
ballSh_81 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)("#10203a"))).Put("opacity", ((V)(0.3))).V, ballNear_79);
ball_82 = Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("r", ((V)(5D))).Put("fill", ((V)("#ffffff"))).Put("stroke", ((V)("#e6dccb"))).Put("stroke-width", ((V)(0.8))).V);
trail_83 = Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(3D))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.35))).V);
PADDLE_84 = Fn((V _arrowThis620, int _argc612, V col_618, V edge_619, V _a616, V _a617, V[] _rest613) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-0.75\" y=\"0.2\" width=\"1.5\" height=\"4.6\" rx=\"0.6\" fill=\"#c98a52\" stroke=\"#6b4426\" stroke-width=\"0.35\"/><rect x=\"-0.75\" y=\"1.7\" width=\"1.5\" height=\"0.9\" fill=\"#8a5a2c\" opacity=\"0.6\"/>").S("<ellipse cx=\"0\" cy=\"-3.2\" rx=\"3.7\" ry=\"4\" fill=\"").V(col_618).S("\" stroke=\"").V(edge_619).S("\" stroke-width=\"0.5\"/><ellipse cx=\"-1.1\" cy=\"-4.5\" rx=\"1.3\" ry=\"0.8\" fill=\"#ffffff\" opacity=\"0.3\"/>").End()));
}, 2, "", true);
ok_85 = InvokeC(ctx_40, "opponent", ref _ic[96]);
okName_86 = InvokeC(ctx_40, "nameOf", ref _ic[97], ok_85);
opp_87 = InvokeC(YG_16, "creature", ref _ic[98], oppL_71, ok_85, NewObj(1).Put("yaw", ((V)(0D))).V);
me_88 = InvokeC(ctx_40, "creature", ref _ic[100], GetC(ctx_40, "playerKey", ref _ic[99]), NewObj(1).Put("yaw", ((V)(150D))).V);
MESZ_89 = 140D;
OPSZ_90 = 82D;
ME_91 = NewObj(14).Put("paw", ((V)("pawL"))).Put("arm", ((V)("armL"))).Put("side", ((V)(1D))).Put("ws", NewObj(0).V).Put("off", Arr(((V)(26D)), ((V)((-36D))))).Put("offN", ((V)(0D))).Put("rot", ((V)(50D))).Put("rot0", ((V)(50D))).Put("grip", ((V)(2.5))).Put("pk", ((V)((-0.05)))).Put("yaw0", ((V)(150D))).Put("sx", ((V)(1D))).Put("pad", Call(PADDLE_84, V.Undef, ((V)("#e8483c")), ((V)("#7a1c18")))).Put("k", ((V)(2.9))).V;
OP_92 = NewObj(12).Put("paw", ((V)("pawR"))).Put("arm", ((V)("armR"))).Put("side", ((V)((-1D)))).Put("ws", NewObj(0).V).Put("off", Arr(((V)(24D)), ((V)((-38D))))).Put("offN", ((V)(0D))).Put("rot", ((V)(20D))).Put("rot0", ((V)(20D))).Put("yaw0", ((V)(8D))).Put("sx", ((V)(1D))).Put("pad", Call(PADDLE_84, V.Undef, ((V)("#2f6fe0")), ((V)("#14306e")))).Put("k", ((V)(2.3))).V;
MEFX_93 = ((ToNum(GetC(ME_91, "k", ref _ic[101])) * ToNum(Add(GetC(ME_91, "grip", ref _ic[102]), ((V)(3.2))))) * FdLibm.Sin(((ToNum(Add(GetC(ME_91, "rot0", ref _ic[103]), ((V)(10D)))) * System.Math.PI) / 180D)));
MEL_94 = Object_assign(NewObj(0).V, ME_91, NewObj(8).Put("paw", ((V)("pawR"))).Put("arm", ((V)("armR"))).Put("side", ((V)((-1D)))).Put("off", Arr(((V)((-ToNum(GetIdx(GetC(ME_91, "off", ref _ic[104]), 0D))))), GetIdx(GetC(ME_91, "off", ref _ic[105]), 1D))).Put("rot", ((V)((-ToNum(GetC(ME_91, "rot0", ref _ic[106])))))).Put("rot0", ((V)((-ToNum(GetC(ME_91, "rot0", ref _ic[107])))))).Put("yaw0", ((V)((360D - ToNum(GetC(ME_91, "yaw0", ref _ic[108])))))).Put("sx", ((V)((-1D)))).V);
OPL_95 = Object_assign(NewObj(0).V, OP_92, NewObj(8).Put("paw", ((V)("pawL"))).Put("arm", ((V)("armL"))).Put("side", ((V)(1D))).Put("off", Arr(((V)((-ToNum(GetIdx(GetC(OP_92, "off", ref _ic[109]), 0D))))), GetIdx(GetC(OP_92, "off", ref _ic[110]), 1D))).Put("rot", ((V)((-ToNum(GetC(OP_92, "rot0", ref _ic[111])))))).Put("rot0", ((V)((-ToNum(GetC(OP_92, "rot0", ref _ic[112])))))).Put("yaw0", ((V)((-ToNum(GetC(OP_92, "yaw0", ref _ic[113])))))).Put("sx", ((V)((-1D)))).V);
meQ_96 = ME_91;
opQ_97 = OP_92;
meYaw_98 = GetC(ME_91, "yaw0", ref _ic[114]);
opYaw_99 = GetC(OP_92, "yaw0", ref _ic[115]);
meOx_100 = Add(GetIdx(GetC(ME_91, "off", ref _ic[116]), 0D), ((V)(MEFX_93)));
meOy_101 = GetIdx(GetC(ME_91, "off", ref _ic[117]), 1D);
opOx_102 = GetIdx(GetC(OP_92, "off", ref _ic[118]), 0D);
opOy_103 = GetIdx(GetC(OP_92, "off", ref _ic[119]), 1D);
InvokeC(Arr(Arr(me_88, ME_91), Arr(opp_87, OP_92)), "forEach", ref _ic[132], Fn((V _arrowThis632, int _argc621, V _a623, V _a624, V _a625, V _a626, V[] _rest622) => {
V I_633 = default;
V c_629 = default;
V Q_631 = default;
{ V _t627 = ListOf(_a623);
{ V _t628 = GetIdx(_t627, 0D);
c_629 = _t628; }
{ V _t630 = GetIdx(_t627, 1D);
Q_631 = _t630; }
}
I_633 = GetC(c_629, "I", ref _ic[120]);
if (!(Truthy(I_633))) {
return default;
}
Set(I_633, "propArm", GetC(Q_631, "arm", ref _ic[121]));
if (!GetC(Q_631, "pk", ref _ic[122]).IsNullish) {
Set(I_633, "propK", GetC(Q_631, "pk", ref _ic[123]));
}
Set(I_633, "propFn", Fn((V _arrowThis641, int _argc634, V I2_640, V _a637, V _a638, V _a639, V[] _rest635) => {
V Q_642 = default;
V p_643 = default;
Q_642 = (SEq(c_629, me_88) ? meQ_96 : opQ_97);
p_643 = (GetC(I2_640, "W", ref _ic[124]) is var _t644 && !Truthy(_t644) ? _t644 : GetK(GetC(I2_640, "W", ref _ic[125]), GetC(Q_642, "paw", ref _ic[126])));
return ((V)((Truthy(p_643) ? JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(r2_21, V.Undef, GetIdx(p_643, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(p_643, 1D))).S(") rotate(").V(Call(r2_21, V.Undef, GetC(Q_642, "rot", ref _ic[127]))).S(") scale(").V(GetC(Q_642, "k", ref _ic[128])).S(")").S((Truthy(GetC(Q_642, "grip", ref _ic[130])) ? JsStrBuf.Begin().S(" translate(0 ").N((-ToNum(GetC(Q_642, "grip", ref _ic[129])))).S(")").End() : "")).S("\">").V(GetC(Q_642, "pad", ref _ic[131])).S("</g>").End() : "")));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
learn_104 = Fn((V _arrowThis653, int _argc645, V c_651, V Q_652, V _a649, V _a650, V[] _rest646) => {
V p_654 = default;
V o_655 = default;
p_654 = ((GetC(c_651, "I", ref _ic[133]) is var _t656 && !Truthy(_t656) ? _t656 : GetC(GetC(c_651, "I", ref _ic[134]), "W", ref _ic[135])) is var _t657 && !Truthy(_t657) ? _t657 : GetK(GetC(GetC(c_651, "I", ref _ic[136]), "W", ref _ic[137]), GetC(Q_652, "paw", ref _ic[138])));
if (!(Truthy(p_654))) {
return default;
}
o_655 = Arr(((V)((ToNum(GetIdx(p_654, 0D)) - 50D))), ((V)((ToNum(GetIdx(p_654, 1D)) - 93D))));
Set(Q_652, "off", (Truthy(GetC(Q_652, "offN", ref _ic[141])) ? Arr(Call(lerp_20, V.Undef, GetIdx(GetC(Q_652, "off", ref _ic[139]), 0D), GetIdx(o_655, 0D), ((V)(0.5))), Call(lerp_20, V.Undef, GetIdx(GetC(Q_652, "off", ref _ic[140]), 1D), GetIdx(o_655, 1D), ((V)(0.5)))) : o_655));
IncM(Q_652, "offN", 1D, false);
return default;
}, 2, "", true);
scoreTx_105 = Call(D_18, V.Undef, ((V)("div")), NewObj(2).Put("cls", ((V)("yg-pill"))).Put("style", ((V)("position:absolute;left:50%;top:12.5%;transform:translateX(-50%);font-size:14px;padding:6px 12px;white-space:nowrap;"))).V, InvokeC(stage_59, "querySelector", ref _ic[142], ((V)(".yg-hud"))));
myHitAt_106 = ((V)((-9D)));
px_107 = 0D;
pxT_108 = ((V)(0D));
pv_109 = 0D;
ox_110 = ((V)(0D));
oxT_111 = ((V)(0D));
ov_112 = 0D;
b_113 = V.Null;
pts_114 = Arr(((V)(0D)), ((V)(0D)));
rally_115 = 0D;
best_116 = 0D;
serve_117 = ((V)(0D));
serveN_118 = 0D;
phase_119 = new JsStrBuf("serve");
ph0_120 = ((V)(0D));
tNow_121 = ((V)(0D));
swingP_122 = ((V)((-9D)));
swingO_123 = ((V)((-9D)));
lastHit_124 = ((V)(0D));
skill_125 = ((V)(0.55));
trailPts_126 = Arr();
dustAt_127 = 0D;
pvPrev_128 = 0D;
say_129 = Fn((V _arrowThis664, int _argc658, V _a660, V _a661, V _a662, V _a663, V[] _rest659) => {
Set(scoreTx_105, "textContent", ((V)(JsStrBuf.Begin().S("You ").V(GetIdx(pts_114, 0D)).S(" \u2013 ").V(GetIdx(pts_114, 1D)).S(" ").V(okName_86).End())));
InvokeC(ctx_40, "timer", ref _ic[143], ((V)("")));
return default;
}, 0, "", true);
api_137 = NewObj(10).Put("oppKey", ok_85).Put("start", Fn((V _self665, int _argc666, V _a668, V _a669, V _a670, V _a671, V[] _rest667) => {
if (_self665.IsNullish) _self665 = GlobalV;
Set(api_137, "_done", (false ? V.True : V.False));
pts_114 = Arr(((V)(0D)), ((V)(0D)));
rally_115 = 0D;
best_116 = 0D;
serveN_118 = 0D;
InvokeC(ctx_40, "setScore", ref _ic[144], ((V)(0D)));
Call(say_129, V.Undef);
Call(newBall_130, V.Undef, ((V)(0D)));
InvokeC(me_88, "play", ref _ic[145], ((V)("idle")));
InvokeC(opp_87, "play", ref _ic[146], ((V)("idle")));
return default;
}, 0, "start", false)).Put("down", Fn((V _self672, int _argc673, V p_679, V _a676, V _a677, V _a678, V[] _rest674) => {
if (_self672.IsNullish) _self672 = GlobalV;
pxT_108 = Call(fingerToPx_68, V.Undef, GetC(p_679, "x", ref _ic[147]));
if (((string.Equals(phase_119.Str, "serve") && SEqN(serve_117, 0D)) && ((ToNum(tNow_121) - ToNum(ph0_120)) > 300D))) {
phase_119.Set("play");
InvokeC(ctx_40, "hint", ref _ic[148], ((V)("")));
Set(b_113, "x", ((V)(px_107)));
Call(hitByMe_132, V.Undef);
}
return default;
}, 1, "down", false)).Put("move", Fn((V _self680, int _argc681, V p_687, V _a684, V _a685, V _a686, V[] _rest682) => {
if (_self680.IsNullish) _self680 = GlobalV;
pxT_108 = Call(fingerToPx_68, V.Undef, GetC(p_687, "x", ref _ic[149]));
return default;
}, 1, "move", false)).Put("key", Fn((V _self688, int _argc689, V k_695, V dn_696, V _a693, V _a694, V[] _rest690) => {
if (_self688.IsNullish) _self688 = GlobalV;
if (!(Truthy(dn_696))) {
return default;
}
if (SEqS(k_695, "ArrowLeft")) {
pxT_108 = Call(cl_19, V.Undef, ((V)((ToNum(pxT_108) - 0.15))), ((V)((-PXM_63))), ((V)(PXM_63)));
return (true ? V.True : V.False);
}
if (SEqS(k_695, "ArrowRight")) {
pxT_108 = Call(cl_19, V.Undef, Add(pxT_108, ((V)(0.15))), ((V)((-PXM_63))), ((V)(PXM_63)));
return (true ? V.True : V.False);
}
if ((SEqS(k_695, " ") || SEqS(k_695, "ArrowUp"))) {
InvokeC(api_137, "down", ref _ic[150], NewObj(1).Put("x", ((V)((((ToNum(W_43) / 2D) + PAN0_60) + (px_107 * (ToNum(KP_62) - PANK_61)))))).V);
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis703, int _argc697, V _a699, V _a700, V _a701, V _a702, V[] _rest698) => {
return NewObj(10).Put("phase", ((V)(phase_119.Str))).Put("pts", InvokeC(pts_114, "slice", ref _ic[151])).Put("rally", ((V)(rally_115))).Put("best", ((V)(best_116))).Put("b", (b_113 is var _t712 && !Truthy(_t712) ? _t712 : InvokeC(Arr(GetC(b_113, "x", ref _ic[153]), GetC(b_113, "y", ref _ic[154]), GetC(b_113, "z", ref _ic[155])), "map", ref _ic[156], Fn((V _arrowThis711, int _argc704, V v_710, V _a707, V _a708, V _a709, V[] _rest705) => {
return ((V)(ToNum(InvokeC(v_710, "toFixed", ref _ic[152], ((V)(2D))))));
}, 1, "", true)))).Put("px", ((V)(ToNum(InvokeC(((V)(px_107)), "toFixed", ref _ic[157], ((V)(2D))))))).Put("off", InvokeC(GetC(meQ_96, "off", ref _ic[159]), "map", ref _ic[160], Fn((V _arrowThis720, int _argc713, V v_719, V _a716, V _a717, V _a718, V[] _rest714) => {
return ((V)(ToNum(InvokeC(v_719, "toFixed", ref _ic[158], ((V)(1D))))));
}, 1, "", true))).Put("offO", InvokeC(GetC(opQ_97, "off", ref _ic[162]), "map", ref _ic[163], Fn((V _arrowThis728, int _argc721, V v_727, V _a724, V _a725, V _a726, V[] _rest722) => {
return ((V)(ToNum(InvokeC(v_727, "toFixed", ref _ic[161], ((V)(1D))))));
}, 1, "", true))).Put("hand", ((V)((SEq(meQ_96, ME_91) ? "right" : "left")))).Put("handO", ((V)((SEq(opQ_97, OP_92) ? "right" : "left")))).V;
}, 0, "_state", true)).Put("_aimAt", Fn((V _arrowThis735, int _argc729, V _a731, V _a732, V _a733, V _a734, V[] _rest730) => {
if (Truthy((b_113 is var _t736 && !Truthy(_t736) ? _t736 : (LtN(GetC(b_113, "vz", ref _ic[164]), 0D) ? V.True : V.False)))) {
double tz_737 = 0;
tz_737 = ((ZP_54 - ToNum(GetC(b_113, "z", ref _ic[165]))) / ToNum(GetC(b_113, "vz", ref _ic[166])));
pxT_108 = Call(cl_19, V.Undef, Add(GetC(b_113, "x", ref _ic[167]), ((V)((ToNum(GetC(b_113, "vx", ref _ic[168])) * tz_737)))), ((V)((-PXM_63))), ((V)(PXM_63)));
}
return default;
}, 0, "_aimAt", true)).Put("celebrate", Fn((V _self738, int _argc739, V st_745, V _a742, V _a743, V _a744, V[] _rest740) => {
if (_self738.IsNullish) _self738 = GlobalV;
Set(api_137, "_done", (true ? V.True : V.False));
InvokeC(me_88, "pose", ref _ic[169], NewObj(1).Put("armL", ((V)(60D))).V);
InvokeC(me_88, "yaw", ref _ic[170], ((V)(0D)));
InvokeC(me_88, "play", ref _ic[171], ((V)((GeN(st_745, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self746, int _argc747, V dt_753, V t_754, V _a751, V _a752, V[] _rest748) => {
double px0_755 = 0;
V tgt_756 = default;
double sp_757 = 0;
V ox0_758 = default;
V windMe_759 = default;
V windOp_760 = default;
V runMe_761 = default;
V runOp_762 = default;
if (_self746.IsNullish) _self746 = GlobalV;
tNow_121 = t_754;
px0_755 = px_107;
tgt_756 = pxT_108;
if (Truthy((((b_113 is var _t763 && !Truthy(_t763) ? _t763 : (string.Equals(phase_119.Str, "play") ? V.True : V.False)) is var _t764 && !Truthy(_t764) ? _t764 : (LtN(GetC(b_113, "vz", ref _ic[172]), 0D) ? V.True : V.False)) is var _t765 && !Truthy(_t765) ? _t765 : (GtN(GetC(b_113, "z", ref _ic[173]), ZP_54) ? V.True : V.False)))) {
double tz_766 = 0;
tz_766 = ((ZP_54 - ToNum(GetC(b_113, "z", ref _ic[174]))) / ToNum(GetC(b_113, "vz", ref _ic[175])));
tgt_756 = Call(cl_19, V.Undef, Add(pxT_108, Call(cl_19, V.Undef, ((V)((ToNum(Add(GetC(b_113, "x", ref _ic[176]), ((V)((ToNum(GetC(b_113, "vx", ref _ic[177])) * tz_766))))) - ToNum(pxT_108)))), ((V)((-ASSIST_65))), ((V)(ASSIST_65)))), ((V)((-PXM_63))), ((V)(PXM_63)));
}
px_107 = (px_107 + ((ToNum(tgt_756) - px_107) * (1D - FdLibm.Exp(((-ToNum(dt_753)) * 12D)))));
pv_109 = ((px_107 - px0_755) / Max(ToNum(dt_753), 0.001));
if (Truthy((((b_113 is var _t767 && !Truthy(_t767) ? _t767 : (string.Equals(phase_119.Str, "serve") ? V.True : V.False)) is var _t768 && !Truthy(_t768) ? _t768 : (SEqN(serve_117, 1D) ? V.True : V.False)) is var _t769 && !Truthy(_t769) ? _t769 : (((ToNum(t_754) - ToNum(ph0_120)) > 900D) ? V.True : V.False)))) {
phase_119.Set("play");
Call(hitByOpp_133, V.Undef);
}
if (Truthy(((b_113 is var _t770 && !Truthy(_t770) ? _t770 : (string.Equals(phase_119.Str, "serve") ? V.True : V.False)) is var _t771 && !Truthy(_t771) ? _t771 : (SEqN(serve_117, 0D) ? V.True : V.False)))) {
Set(b_113, "x", ((V)(px_107)));
Set(b_113, "y", ((V)(((TY_51 + 0.3) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_754) - ToNum(ph0_120)) / 260D))) * 0.15)))));
Set(b_113, "z", ((V)((ZP_54 + 0.02))));
}
if (Truthy((b_113 is var _t772 && !Truthy(_t772) ? _t772 : ((string.Equals(phase_119.Str, "play") || string.Equals(phase_119.Str, "point")) ? V.True : V.False)))) {
double n_773 = 0;
n_773 = 4D;
{
double i_774 = 0;
i_774 = 0D;
while (true) {
if (!((i_774 < n_773))) break;
double h_776 = 0;
V pz_777 = default;
h_776 = (ToNum(dt_753) / n_773);
pz_777 = GetC(b_113, "z", ref _ic[178]);
OpSet(b_113, "vy", 1, ((V)((G_46 * h_776))));
OpSet(b_113, "x", 0, ((V)((ToNum(GetC(b_113, "vx", ref _ic[179])) * h_776))));
OpSet(b_113, "y", 0, ((V)((ToNum(GetC(b_113, "vy", ref _ic[180])) * h_776))));
OpSet(b_113, "z", 0, ((V)((ToNum(GetC(b_113, "vz", ref _ic[181])) * h_776))));
if (((((LeN(GetC(b_113, "y", ref _ic[182]), (TY_51 + BR_53)) && LtN(GetC(b_113, "vy", ref _ic[183]), 0D)) && (System.Math.Abs(ToNum(GetC(b_113, "x", ref _ic[184]))) <= TW_47)) && GeN(GetC(b_113, "z", ref _ic[185]), Z0_48)) && LeN(GetC(b_113, "z", ref _ic[186]), Z1_49))) {
double hs_778 = 0;
Set(b_113, "y", ((V)((TY_51 + BR_53))));
Set(b_113, "vy", ((V)(((-ToNum(GetC(b_113, "vy", ref _ic[187]))) * 0.82))));
IncM(b_113, "bounces", 1D, false);
InvokeC(SFX_23, "tap", ref _ic[188]);
hs_778 = (LtN(GetC(b_113, "z", ref _ic[189]), ZN_50) ? 0D : 1D);
if (string.Equals(phase_119.Str, "play")) {
if (SEqN(lastHit_124, hs_778)) {
Call(point_134, V.Undef, (SEqN(lastHit_124, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_124, 1D) ? "Fault!" : "Fault"))));
} else {
if (GeN(GetC(b_113, "bounces", ref _ic[190]), 2D)) {
Call(point_134, V.Undef, ((hs_778 == 1D) ? V.True : V.False), ((hs_778 == 1D) ? ((V)("Point!")) : V.Null));
}
}
}
}
if ((((string.Equals(phase_119.Str, "play") && (((ToNum(pz_777) - ZN_50) * (ToNum(GetC(b_113, "z", ref _ic[191])) - ZN_50)) <= 0D)) && LtN(GetC(b_113, "y", ref _ic[192]), ((TY_51 + NH_52) + BR_53))) && (System.Math.Abs(ToNum(GetC(b_113, "x", ref _ic[193]))) < (TW_47 + 0.06)))) {
Set(b_113, "vz", ((V)(((-ToNum(GetC(b_113, "vz", ref _ic[194]))) * 0.15))));
OpSet(b_113, "vx", 2, ((V)(0.3)));
InvokeC(SFX_23, "thud", ref _ic[195]);
Call(point_134, V.Undef, (SEqN(lastHit_124, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_124, 1D) ? "Net!" : "Into the net"))));
}
if (LtN(GetC(b_113, "y", ref _ic[196]), BR_53)) {
if ((string.Equals(phase_119.Str, "play") && SEqN(GetC(b_113, "bounces", ref _ic[197]), 0D))) {
Call(point_134, V.Undef, (SEqN(lastHit_124, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_124, 1D) ? "Out!" : "Out"))));
}
Set(b_113, "y", ((V)(BR_53)));
Set(b_113, "vy", ((V)(((-ToNum(GetC(b_113, "vy", ref _ic[198]))) * 0.5))));
OpSet(b_113, "vx", 2, ((V)(0.7)));
OpSet(b_113, "vz", 2, ((V)(0.7)));
}
if (string.Equals(phase_119.Str, "play")) {
if (((LtN(GetC(b_113, "vz", ref _ic[199]), 0D) && GeN(pz_777, ZP_54)) && LtN(GetC(b_113, "z", ref _ic[200]), ZP_54))) {
if (SEqN(GetC(b_113, "bounces", ref _ic[201]), 0D)) {
Call(point_134, V.Undef, (true ? V.True : V.False), ((V)("Out!")));
} else {
if ((LtN(GetC(b_113, "y", ref _ic[202]), (TY_51 + 0.75)) && (System.Math.Abs((ToNum(GetC(b_113, "x", ref _ic[203])) - px_107)) < REACH_64))) {
Call(hitByMe_132, V.Undef);
}
}
}
if (LtN(GetC(b_113, "z", ref _ic[204]), (ZP_54 - 0.35))) {
Call(point_134, V.Undef, (false ? V.True : V.False), V.Null);
}
if (((GtN(GetC(b_113, "vz", ref _ic[205]), 0D) && LeN(pz_777, ZO_55)) && GtN(GetC(b_113, "z", ref _ic[206]), ZO_55))) {
if (SEqN(GetC(b_113, "bounces", ref _ic[207]), 0D)) {
Call(point_134, V.Undef, (false ? V.True : V.False), ((V)("Out")));
} else {
if (LtN(GetC(b_113, "y", ref _ic[208]), (TY_51 + 0.75))) {
V pMiss_779 = default;
pMiss_779 = Call(cl_19, V.Undef, ((V)((((0.01 + (rally_115 * 0.002)) + ((System.Math.Abs((ToNum(GetC(b_113, "x", ref _ic[209])) - ToNum(ox_110))) / 0.13) * 0.15)) - ((ToNum(skill_125) - 0.5) * 0.08)))), ((V)(0.01)), ((V)(0.4)));
if (((System.Math.Abs((ToNum(GetC(b_113, "x", ref _ic[210])) - ToNum(ox_110))) < 0.13) && Gt(InvokeC(G("Math"), "random", ref _ic[211]), pMiss_779))) {
Call(hitByOpp_133, V.Undef);
} else {
if ((System.Math.Abs((ToNum(GetC(b_113, "x", ref _ic[212])) - ToNum(ox_110))) < 0.2)) {
swingO_123 = tNow_121;
}
}
}
}
}
if (GtN(GetC(b_113, "z", ref _ic[213]), (ZO_55 + 0.4))) {
Call(point_134, V.Undef, (true ? V.True : V.False), ((V)("Point!")));
}
}
i_774++;
}
}
}
if ((string.Equals(phase_119.Str, "point") && ((ToNum(t_754) - ToNum(ph0_120)) > 1200D))) {
if ((GeN(GetIdx(pts_114, 0D), 7D) || GeN(GetIdx(pts_114, 1D), 7D))) {
V won_780 = default;
phase_119.Set("done");
won_780 = (Gt(GetIdx(pts_114, 0D), GetIdx(pts_114, 1D)) ? V.True : V.False);
if (Truthy(won_780)) {
Invoke(ctx_40, "add", ((V)((50D + (best_116 * 5D)))), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.46))), ((V)(JsStrBuf.Begin().S("You win! +").N((50D + (best_116 * 5D))).End())), ((V)("#ffe36e")));
} else {
InvokeC(ctx_40, "add", ref _ic[214], ((V)((best_116 * 5D))));
}
InvokeC(ctx_40, "finish", ref _ic[215], NewObj(3).Put("title", ((V)((Truthy(won_780) ? "You win!" : JsStrBuf.Begin().V(okName_86).S(" wins").End())))).Put("sub", ((V)(JsStrBuf.Begin().S("You ").V(GetIdx(pts_114, 0D)).S(" \u2013 ").V(GetIdx(pts_114, 1D)).S(" \u00b7 best rally ").N(best_116).End()))).Put("delay", ((V)(900D))).V);
} else {
serveN_118++;
Call(newBall_130, V.Undef, ((V)((System.Math.Floor((serveN_118 / 2D)) % 2D))));
}
}
if (Truthy(((b_113 is var _t781 && !Truthy(_t781) ? _t781 : (string.Equals(phase_119.Str, "play") ? V.True : V.False)) is var _t782 && !Truthy(_t782) ? _t782 : (GtN(GetC(b_113, "vz", ref _ic[216]), 0D) ? V.True : V.False)))) {
if (((ToNum(t_754) - ToNum(myHitAt_106)) > ((0.2 - (ToNum(skill_125) * 0.1)) * 1000D))) {
double tz_783 = 0;
V gx_784 = default;
double err_785 = 0;
tz_783 = ((ZO_55 - ToNum(GetC(b_113, "z", ref _ic[217]))) / ToNum(GetC(b_113, "vz", ref _ic[218])));
gx_784 = Add(GetC(b_113, "x", ref _ic[219]), ((V)((ToNum(GetC(b_113, "vx", ref _ic[220])) * tz_783))));
err_785 = (((1D - ToNum(skill_125)) * 0.16) * FdLibm.Sin(((ToNum(t_754) / 300D) + rally_115)));
oxT_111 = Call(cl_19, V.Undef, Add(gx_784, ((V)(err_785))), ((V)((-OXM_66))), ((V)(OXM_66)));
}
} else {
if ((!string.Equals(phase_119.Str, "serve") || SEqN(serve_117, 0D))) {
oxT_111 = Call(lerp_20, V.Undef, oxT_111, ((V)(0D)), ((V)((1D - FdLibm.Exp(((-ToNum(dt_753)) * 2D))))));
}
}
sp_757 = (0.8 + (ToNum(skill_125) * 0.8));
ox0_758 = ox_110;
ox_110 = Add(ox_110, Call(cl_19, V.Undef, ((V)((ToNum(oxT_111) - ToNum(ox_110)))), ((V)(((-sp_757) * ToNum(dt_753)))), ((V)((sp_757 * ToNum(dt_753))))));
if ((string.Equals(phase_119.Str, "serve") && SEqN(serve_117, 1D))) {
ox_110 = Call(lerp_20, V.Undef, ox_110, ((V)(0D)), ((V)(0.1)));
Set(b_113, "x", ox_110);
Set(b_113, "y", ((V)(((TY_51 + 0.28) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_754) - ToNum(ph0_120)) / 240D))) * 0.12)))));
Set(b_113, "z", ((V)((ZO_55 - 0.02))));
}
ov_112 = ((ToNum(ox_110) - ToNum(ox0_758)) / Max(ToNum(dt_753), 0.001));
windMe_759 = (Truthy((((b_113 is var _t786 && !Truthy(_t786) ? _t786 : (string.Equals(phase_119.Str, "play") ? V.True : V.False)) is var _t787 && !Truthy(_t787) ? _t787 : (LtN(GetC(b_113, "vz", ref _ic[223]), 0D) ? V.True : V.False)) is var _t788 && !Truthy(_t788) ? _t788 : (GtN(GetC(b_113, "z", ref _ic[224]), ZP_54) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ToNum(GetC(b_113, "z", ref _ic[221])) - ZP_54) / (-ToNum(GetC(b_113, "vz", ref _ic[222])))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
windOp_760 = (Truthy((((b_113 is var _t789 && !Truthy(_t789) ? _t789 : (string.Equals(phase_119.Str, "play") ? V.True : V.False)) is var _t790 && !Truthy(_t790) ? _t790 : (GtN(GetC(b_113, "vz", ref _ic[227]), 0D) ? V.True : V.False)) is var _t791 && !Truthy(_t791) ? _t791 : (LtN(GetC(b_113, "z", ref _ic[228]), ZO_55) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ZO_55 - ToNum(GetC(b_113, "z", ref _ic[225]))) / ToNum(GetC(b_113, "vz", ref _ic[226]))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
runMe_761 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(pv_109) / 1.6))), ((V)(0D)), ((V)(1D)));
runOp_762 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(ov_112) / 1.4))), ((V)(0D)), ((V)(1D)));
if (Truthy(((((b_113 is var _t792 && !Truthy(_t792) ? _t792 : (string.Equals(phase_119.Str, "play") ? V.True : V.False)) is var _t793 && !Truthy(_t793) ? _t793 : (LtN(GetC(b_113, "vz", ref _ic[229]), 0D) ? V.True : V.False)) is var _t794 && !Truthy(_t794) ? _t794 : (GtN(GetC(b_113, "z", ref _ic[230]), ZP_54) ? V.True : V.False)) is var _t795 && !Truthy(_t795) ? _t795 : (((ToNum(t_754) - ToNum(swingP_122)) > 600D) ? V.True : V.False)))) {
double tz_796 = 0;
V gx_797 = default;
tz_796 = ((ToNum(GetC(b_113, "z", ref _ic[231])) - ZP_54) / (-ToNum(GetC(b_113, "vz", ref _ic[232]))));
gx_797 = Add(GetC(b_113, "x", ref _ic[233]), ((V)((ToNum(GetC(b_113, "vx", ref _ic[234])) * tz_796))));
if (((tz_796 < 0.075) && (System.Math.Abs((ToNum(gx_797) - px_107)) < (REACH_64 + 0.08)))) {
swingP_122 = ((V)((ToNum(Add(t_754, ((V)((tz_796 * 1000D))))) - 60D)));
}
}
if (Truthy(((((b_113 is var _t798 && !Truthy(_t798) ? _t798 : (string.Equals(phase_119.Str, "play") ? V.True : V.False)) is var _t799 && !Truthy(_t799) ? _t799 : (GtN(GetC(b_113, "vz", ref _ic[235]), 0D) ? V.True : V.False)) is var _t800 && !Truthy(_t800) ? _t800 : (LtN(GetC(b_113, "z", ref _ic[236]), ZO_55) ? V.True : V.False)) is var _t801 && !Truthy(_t801) ? _t801 : (((ToNum(t_754) - ToNum(swingO_123)) > 600D) ? V.True : V.False)))) {
double tz_802 = 0;
V gx_803 = default;
tz_802 = ((ZO_55 - ToNum(GetC(b_113, "z", ref _ic[237]))) / ToNum(GetC(b_113, "vz", ref _ic[238])));
gx_803 = Add(GetC(b_113, "x", ref _ic[239]), ((V)((ToNum(GetC(b_113, "vx", ref _ic[240])) * tz_802))));
if (((tz_802 < 0.075) && (System.Math.Abs((ToNum(gx_803) - ToNum(ox_110))) < 0.2))) {
swingO_123 = ((V)((ToNum(Add(t_754, ((V)((tz_802 * 1000D))))) - 60D)));
}
}
{
V busyMe_804 = default;
V busyOp_805 = default;
V nm_806 = default;
V no_807 = default;
double ez_808 = 0;
busyMe_804 = ((((ToNum(t_754) - ToNum(swingP_122)) > (-200D)) && ((ToNum(t_754) - ToNum(swingP_122)) < 600D)) ? V.True : V.False);
busyOp_805 = ((((ToNum(t_754) - ToNum(swingO_123)) > (-200D)) && ((ToNum(t_754) - ToNum(swingO_123)) < 600D)) ? V.True : V.False);
nm_806 = ((px_107 < (-0.1)) ? MEL_94 : ((px_107 > 0.1) ? ME_91 : meQ_96));
no_807 = (LtN(ox_110, (-0.1)) ? OPL_95 : (GtN(ox_110, 0.1) ? OP_92 : opQ_97));
if (((!SEq(nm_806, meQ_96) && !(Truthy(busyMe_804))) && !(Truthy(GetC(api_137, "_done", ref _ic[241]))))) {
meQ_96 = nm_806;
if (Truthy(GetC(me_88, "I", ref _ic[242]))) {
Set(GetC(me_88, "I", ref _ic[244]), "propArm", GetC(meQ_96, "arm", ref _ic[243]));
}
}
if ((!SEq(no_807, opQ_97) && !(Truthy(busyOp_805)))) {
opQ_97 = no_807;
if (Truthy(GetC(opp_87, "I", ref _ic[245]))) {
Set(GetC(opp_87, "I", ref _ic[247]), "propArm", GetC(opQ_97, "arm", ref _ic[246]));
}
}
ez_808 = (1D - FdLibm.Exp(((-ToNum(dt_753)) * 14D)));
meYaw_98 = Add(meYaw_98, ((V)(((ToNum(GetC(meQ_96, "yaw0", ref _ic[248])) - ToNum(meYaw_98)) * ez_808))));
opYaw_99 = Add(opYaw_99, ((V)(((ToNum(GetC(opQ_97, "yaw0", ref _ic[249])) - ToNum(opYaw_99)) * ez_808))));
}
if (!(Truthy(GetC(api_137, "_done", ref _ic[250])))) {
Call(poseCreature_136, V.Undef, me_88, meQ_96, Call(swingPose_135, V.Undef, windMe_759, ((V)((ToNum(t_754) - ToNum(swingP_122))))), runMe_761, dt_753, ((V)(180D)), Add(meYaw_98, Call(cl_19, V.Undef, ((V)((pv_109 * 6D))), ((V)((-14D))), ((V)(14D)))), NewObj(2).Put("tilt", Call(cl_19, V.Undef, ((V)((pv_109 * 5D))), ((V)((-7D))), ((V)(7D)))).Put("smile", ((V)((string.Equals(phase_119.Str, "point") ? 0D : 0.2)))).V);
}
Call(poseCreature_136, V.Undef, opp_87, opQ_97, Call(swingPose_135, V.Undef, windOp_760, ((V)((ToNum(t_754) - ToNum(swingO_123))))), runOp_762, dt_753, ((V)(0D)), Add(Call(cl_19, V.Undef, ((V)(((-ov_112) * 6D))), ((V)((-16D))), ((V)(16D))), opYaw_99), NewObj(1).Put("tilt", Call(cl_19, V.Undef, ((V)(((-ov_112) * 5D))), ((V)((-7D))), ((V)(7D)))).V);
pvPrev_128 = pv_109;
if ((((((GtN(t_754, 600D) && LtN(GetC(meQ_96, "offN", ref _ic[251]), 6D)) && LtN(windMe_759, 0.05)) && ((ToNum(t_754) - ToNum(swingP_122)) > 700D)) && LtN(runMe_761, 0.05)) && (System.Math.Abs((ToNum(meYaw_98) - ToNum(GetC(meQ_96, "yaw0", ref _ic[252])))) < 3D))) {
Call(learn_104, V.Undef, me_88, meQ_96);
}
if ((((((GtN(t_754, 600D) && LtN(GetC(opQ_97, "offN", ref _ic[253]), 6D)) && LtN(windOp_760, 0.05)) && ((ToNum(t_754) - ToNum(swingO_123)) > 700D)) && LtN(runOp_762, 0.05)) && (System.Math.Abs((ToNum(opYaw_99) - ToNum(GetC(opQ_97, "yaw0", ref _ic[254])))) < 3D))) {
Call(learn_104, V.Undef, opp_87, opQ_97);
}
{
Tup g_809 = default;
double k_810 = 0;
double ez_811 = 0;
g_809 = CallT(P_45, V.Undef, ((V)(px_107)), ((V)((TY_51 + 0.11))), ((V)(ZP_54)));
k_810 = (MESZ_89 / 100D);
ez_811 = (1D - FdLibm.Exp(((-ToNum(dt_753)) * 16D)));
meOx_100 = Add(meOx_100, ((V)(((ToNum(Add(GetIdx(GetC(meQ_96, "off", ref _ic[255]), 0D), ((V)((ToNum(GetC(meQ_96, "sx", ref _ic[256])) * MEFX_93))))) - ToNum(meOx_100)) * ez_811))));
meOy_101 = Add(meOy_101, ((V)(((ToNum(GetIdx(GetC(meQ_96, "off", ref _ic[257]), 1D)) - ToNum(meOy_101)) * ez_811))));
InvokeC(me_88, "set", ref _ic[258], ((V)((ToNum(g_809.Get(0)) - (ToNum(meOx_100) * k_810)))), ((V)((ToNum(g_809.Get(1)) - (ToNum(meOy_101) * k_810)))), ((V)(MESZ_89)));
}
{
Tup g_812 = default;
double k_813 = 0;
double ez_814 = 0;
g_812 = CallT(P_45, V.Undef, ox_110, ((V)((TY_51 + 0.12))), ((V)(ZO_55)));
k_813 = (OPSZ_90 / 100D);
ez_814 = (1D - FdLibm.Exp(((-ToNum(dt_753)) * 16D)));
opOx_102 = Add(opOx_102, ((V)(((ToNum(GetIdx(GetC(opQ_97, "off", ref _ic[259]), 0D)) - ToNum(opOx_102)) * ez_814))));
opOy_103 = Add(opOy_103, ((V)(((ToNum(GetIdx(GetC(opQ_97, "off", ref _ic[260]), 1D)) - ToNum(opOy_103)) * ez_814))));
InvokeC(opp_87, "set", ref _ic[261], ((V)((ToNum(g_812.Get(0)) - (ToNum(opOx_102) * k_813)))), ((V)((ToNum(g_812.Get(1)) - (ToNum(opOy_103) * k_813)))), ((V)(OPSZ_90)));
}
{
double pan_815 = 0;
V tr_816 = default;
pan_815 = (PAN0_60 - (px_107 * PANK_61));
tr_816 = ((V)(JsStrBuf.Begin().S("translateX(").V(Call(r2_21, V.Undef, ((V)(((pan_815 / ToNum(W_43)) * 100D))))).S("%)").End()));
InvokeC(Arr(scene_70, bg_41, oppL_71, tbl_72, GetC(ctx_40, "crl", ref _ic[265]), fg_42), "forEach", ref _ic[266], Fn((V _arrowThis824, int _argc817, V e_823, V _a820, V _a821, V _a822, V[] _rest818) => {
if (!SEq(GetC(GetC(e_823, "style", ref _ic[262]), "transform", ref _ic[263]), tr_816)) {
Set(GetC(e_823, "style", ref _ic[264]), "transform", tr_816);
}
return default;
}, 1, "", true));
}
if (Truthy(b_113)) {
Tup s_825 = default;
double r_826 = 0;
V lay_827 = default;
V onT_828 = default;
double gy_829 = 0;
Tup g0_830 = default;
V hk_831 = default;
s_825 = CallT(P_45, V.Undef, GetC(b_113, "x", ref _ic[267]), GetC(b_113, "y", ref _ic[268]), GetC(b_113, "z", ref _ic[269]));
r_826 = Max(2.4, (BR_53 * ToNum(s_825.Get(2))));
InvokeC(ball_82, "setAttribute", ref _ic[270], ((V)("cx")), Call(r2_21, V.Undef, s_825.Get(0)));
InvokeC(ball_82, "setAttribute", ref _ic[271], ((V)("cy")), Call(r2_21, V.Undef, s_825.Get(1)));
InvokeC(ball_82, "setAttribute", ref _ic[272], ((V)("r")), Call(r2_21, V.Undef, ((V)(r_826))));
lay_827 = (GtN(GetC(b_113, "z", ref _ic[274]), ZN_50) ? ballFar_77 : (GtN(GetC(b_113, "z", ref _ic[273]), 0.2) ? ballNear_79 : ballBack_80));
if (!SEq(GetC(ball_82, "parentNode", ref _ic[275]), lay_827)) {
InvokeC(lay_827, "appendChild", ref _ic[276], trail_83);
InvokeC(lay_827, "appendChild", ref _ic[277], ball_82);
}
if (!SEq(GetC(ballSh_81, "parentNode", ref _ic[278]), (GtN(GetC(b_113, "z", ref _ic[279]), ZN_50) ? tbl_72 : ballNear_79))) {
if (GtN(GetC(b_113, "z", ref _ic[280]), ZN_50)) {
InvokeC(tbl_72, "insertBefore", ref _ic[281], ballSh_81, ballFar_77);
} else {
InvokeC(ballNear_79, "insertBefore", ref _ic[283], ballSh_81, GetC(ballNear_79, "firstChild", ref _ic[282]));
}
}
onT_828 = ((((System.Math.Abs(ToNum(GetC(b_113, "x", ref _ic[284]))) <= TW_47) && GeN(GetC(b_113, "z", ref _ic[285]), Z0_48)) && LeN(GetC(b_113, "z", ref _ic[286]), Z1_49)) ? V.True : V.False);
gy_829 = (Truthy(onT_828) ? TY_51 : 0D);
g0_830 = CallT(P_45, V.Undef, GetC(b_113, "x", ref _ic[287]), ((V)(gy_829)), GetC(b_113, "z", ref _ic[288]));
hk_831 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(b_113, "y", ref _ic[289])) - gy_829) / 1D)))), ((V)(0.2)), ((V)(1D)));
InvokeC(ballSh_81, "setAttribute", ref _ic[290], ((V)("cx")), Call(r2_21, V.Undef, g0_830.Get(0)));
InvokeC(ballSh_81, "setAttribute", ref _ic[291], ((V)("cy")), Call(r2_21, V.Undef, g0_830.Get(1)));
InvokeC(ballSh_81, "setAttribute", ref _ic[292], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((r_826 * 1.2) * ToNum(hk_831))))));
InvokeC(ballSh_81, "setAttribute", ref _ic[293], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((r_826 * 0.5) * ToNum(hk_831))))));
InvokeC(ballSh_81, "setAttribute", ref _ic[294], ((V)("opacity")), Call(r2_21, V.Undef, ((V)((0.35 * ToNum(hk_831))))));
InvokeC(trailPts_126, "push", ref _ic[295], Arr(s_825.Get(0), s_825.Get(1)));
if (GtN(GetC(trailPts_126, "length", ref _ic[296]), 6D)) {
InvokeC(trailPts_126, "shift", ref _ic[297]);
}
InvokeC(trail_83, "setAttribute", ref _ic[300], ((V)("d")), ((V)((string.Equals(phase_119.Str, "play") ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(trailPts_126, "map", ref _ic[298], Fn((V _arrowThis839, int _argc832, V q_838, V _a835, V _a836, V _a837, V[] _rest833) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetIdx(q_838, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(q_838, 1D))).End()));
}, 1, "", true)), "join", ref _ic[299], ((V)("L")))).End() : ""))));
}
return default;
}, 2, "update", false)).Put("destroy", Fn((V _self840, int _argc841, V _a843, V _a844, V _a845, V _a846, V[] _rest842) => {
if (_self840.IsNullish) _self840 = GlobalV;
InvokeC(Arr(bg_41, GetC(ctx_40, "crl", ref _ic[302]), fg_42), "forEach", ref _ic[303], Fn((V _arrowThis854, int _argc847, V e_853, V _a850, V _a851, V _a852, V[] _rest848) => {
Set(GetC(e_853, "style", ref _ic[301]), "transform", ((V)("")));
return default;
}, 1, "", true));
InvokeC(Arr(me_88, opp_87), "forEach", ref _ic[308], Fn((V _arrowThis862, int _argc855, V c_861, V _a858, V _a859, V _a860, V[] _rest856) => {
if (Truthy(GetC(c_861, "I", ref _ic[304]))) {
Set(GetC(c_861, "I", ref _ic[305]), "propFn", V.Null);
Set(GetC(c_861, "I", ref _ic[306]), "propArm", V.Null);
Set(GetC(c_861, "I", ref _ic[307]), "propK", V.Null);
}
return default;
}, 1, "", true));
InvokeC(opp_87, "destroy", ref _ic[309]);
InvokeC(oppL_71, "remove", ref _ic[310]);
InvokeC(tbl_72, "remove", ref _ic[311]);
InvokeC(scene_70, "remove", ref _ic[312]);
return default;
}, 0, "destroy", false)).V;
InvokeC(ballFarSh_76, "remove", ref _ic[313]);
Call(newBall_130, V.Undef, ((V)(0D)));
Call(say_129, V.Undef);
return api_137;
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
