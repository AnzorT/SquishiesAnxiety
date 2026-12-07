// yg-pong.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_pong_js
    {

        // eo (yg-pong.js:35), called directly
        static double H481(double u_482) { return (1D - ((1D - u_482) * (1D - u_482))); }
        static readonly IC[] _ic = new IC[322];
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
InvokeC(YG_16, "add", ref _ic[321], NewObj(11).Put("id", ((V)("pong"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Ping-Pong"))).Put("item", ((V)("Ping-Pong Table"))).Put("color", ((V)("#2f9e6f"))).Put("icon", ICON_24).Put("stars", Arr(((V)(100D)), ((V)(160D)), ((V)(220D)))).Put("coinK", ((V)(0.25))).Put("hint", ((V)("Slide left and right to move \u00b7 first to 7"))).Put("how", Arr(((V)("Slide your finger left and right: your creature runs to the ball and swings by itself.")), ((V)("Hit it on the paddle's edge (or while running) to angle your shot.")), ((V)("First to 7 wins. Long rallies score extra!")))).Put("make", Fn((V _self33, int _argc34, V ctx_40, V _a37, V _a38, V _a39, V[] _rest35) => {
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
double RB_64 = 0;
double RP_65 = 0;
double ASSIST_66 = 0;
double OXM_67 = 0;
double XCM_68 = 0;
V KO_69 = default;
double SWT_70 = 0;
double PTB_71 = 0;
double PTE_72 = 0;
V CRY_73 = default;
V fingerToPx_74 = default;
V svgL_75 = default;
V scene_76 = default;
V oppL_77 = default;
V tbl_78 = default;
V quad_79 = default;
V line_80 = default;
V drawScene_81 = default;
V ballFarSh_82 = default;
V ballFar_83 = default;
V netG_84 = default;
V ballNear_85 = default;
V ballBack_86 = default;
V ballSh_87 = default;
V ball_88 = default;
V trail_89 = default;
V PADDLE_90 = default;
V ok_91 = default;
V okName_92 = default;
V opp_93 = default;
V me_94 = default;
double MESZ_95 = 0;
double OPSZ_96 = 0;
V ME_97 = default;
V OP_98 = default;
double MEFX_99 = 0;
V MEL_100 = default;
V OPL_101 = default;
V meU_102 = default;
double meUT_103 = 0;
V opU_104 = default;
double opUT_105 = 0;
V wMe_106 = default;
V wOp_107 = default;
V rMe_108 = default;
V rOp_109 = default;
double opSide_110 = 0;
V ptWin_111 = default;
double ptIdle_112 = 0;
V dMe_113 = default;
V dOp_114 = default;
V faceMe_115 = default;
V faceOp_116 = default;
V ptDone_117 = default;
V stillNow_118 = default;
V reactF_119 = default;
V hopY_120 = default;
V reachMe_121 = default;
V learn_122 = default;
V scoreTx_123 = default;
V myHitAt_124 = default;
double px_125 = 0;
V pxT_126 = default;
double pv_127 = 0;
V ox_128 = default;
V oxT_129 = default;
double ov_130 = 0;
V b_131 = default;
V pts_132 = default;
double rally_133 = 0;
double best_134 = 0;
V serve_135 = default;
double serveN_136 = 0;
JsStrBuf phase_137 = null;
V ph0_138 = default;
V tNow_139 = default;
V swingP_140 = default;
V swingO_141 = default;
V lastHit_142 = default;
V skill_143 = default;
V trailPts_144 = default;
double dustAt_145 = 0;
double pvPrev_146 = 0;
V say_147 = default;
V newBall_148 = default;
V send_149 = default;
V hitByMe_150 = default;
V hitByOpp_151 = default;
V point_152 = default;
V swingPose_153 = default;
V poseCreature_154 = default;
V api_155 = default;
if (_self33.IsNullish) _self33 = GlobalV;
drawScene_81 = Fn((V _self156, int _argc157, V sv_163, V _a160, V _a161, V _a162, V[] _rest158) => {
V k0_164 = default;
V gp_165 = default;
double FT_166 = 0;
V far_167 = default;
V tree_168 = default;
if (_self156.IsNullish) _self156 = GlobalV;
k0_164 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_56))).Get(2);
gp_165 = Fn((V _arrowThis177, int _argc169, V x_175, V z_176, V _a173, V _a174, V[] _rest170) => {
return Call(P_45, V.Undef, x_175, ((V)(0D)), z_176);
}, 2, "", true);
Set(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_163), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"ppSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62b4f0\"/><stop offset=\"0.7\" stop-color=\"#aedcfa\"/><stop offset=\"1\" stop-color=\"#e2f4ff\"/></linearGradient>").S("<radialGradient id=\"ppSunG\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"ppLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8fcf62\"/><stop offset=\"1\" stop-color=\"#4f9a3c\"/></linearGradient>").S("<linearGradient id=\"ppFence\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c98f58\"/><stop offset=\"1\" stop-color=\"#a8703e\"/></linearGradient>").S("<linearGradient id=\"ppStone\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#d8d0c2\"/><stop offset=\"1\" stop-color=\"#bdb3a2\"/></linearGradient>").S("<radialGradient id=\"ppSun\" cx=\"88%\" cy=\"6%\" r=\"90%\"><stop offset=\"0\" stop-color=\"#fff4c8\" stop-opacity=\"0.4\"/><stop offset=\"1\" stop-color=\"#fff4c8\" stop-opacity=\"0\"/></radialGradient>").S("<filter id=\"ppGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.7\" numOctaves=\"3\" seed=\"8\"/><feColorMatrix values=\"0 0 0 0 0.3  0 0 0 0 0.28  0 0 0 0 0.25  0 0 0 0.5 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").End())));
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-160D)))).Put("y", ((V)((-20D)))).Put("width", Add(W_43, ((V)(320D)))).Put("height", ((V)(380D))).Put("fill", ((V)("url(#ppSky)"))).V, sv_163);
FT_166 = (ToNum(CallT(P_45, V.Undef, ((V)(0D)), ((V)(1.45)), ((V)(GZ_56))).Get(1)) - 142D);
far_167 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)(FT_166)))).S(")").End()))).V, sv_163);
InvokeC(Arr(Arr(((V)(40D)), ((V)(96D)), ((V)(0.7))), Arr(((V)(210D)), ((V)(70D)), ((V)(0.55))), Arr(((V)(430D)), ((V)(104D)), ((V)(0.6))), Arr(((V)((-90D))), ((V)(70D)), ((V)(0.5))), Arr(((V)(620D)), ((V)(80D)), ((V)(0.6))), Arr(((V)(760D)), ((V)(60D)), ((V)(0.5)))), "forEach", ref _ic[4], Fn((V _arrowThis191, int _argc178, V _a180, V _a181, V _a182, V _a183, V[] _rest179) => {
V g_192 = default;
V x_186 = default;
V y_188 = default;
V k_190 = default;
{ V _t184 = ListOf(_a180);
{ V _t185 = GetIdx(_t184, 0D);
x_186 = _t185; }
{ V _t187 = GetIdx(_t184, 1D);
y_188 = _t187; }
{ V _t189 = GetIdx(_t184, 2D);
k_190 = _t189; }
}
g_192 = Call(S_17, V.Undef, ((V)("g")), NewObj(2).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(x_186).S(" ").V(y_188).S(") scale(").V(k_190).S(")").End()))).Put("opacity", ((V)(0.92))).V, sv_163);
InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "forEach", ref _ic[3], Fn((V _arrowThis206, int _argc193, V _a195, V _a196, V _a197, V _a198, V[] _rest194) => {
V a_201 = default;
V b2_203 = default;
V r_205 = default;
{ V _t199 = ListOf(_a195);
{ V _t200 = GetIdx(_t199, 0D);
a_201 = _t200; }
{ V _t202 = GetIdx(_t199, 1D);
b2_203 = _t202; }
{ V _t204 = GetIdx(_t199, 2D);
r_205 = _t204; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", a_201).Put("cy", b2_203).Put("r", r_205).Put("fill", ((V)("#ffffff"))).V, g_192);
}, 1, "", true));
return default;
}, 1, "", true));
{
JsStrBuf d_207 = null;
d_207 = JsStrBuf.Local("M-160 150");
{
double x_208 = 0;
x_208 = (-160D);
while (true) {
if (!(Le(((V)(x_208)), Add(W_43, ((V)(160D)))))) break;
d_207.S("Q").N((x_208 + 7D)).S(" ").N((122D - (((x_208 * 37D) + 999D) % 21D))).S(" ").N((x_208 + 14D)).S(" ").N((134D - (((x_208 * 53D) + 999D) % 11D)));
x_208 = (x_208 + 14D);
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(string.Concat(d_207.Str, "V190H-160Z")))).Put("fill", ((V)("#8fbf9a"))).Put("opacity", ((V)(0.8))).V, far_167);
}
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M-40 128L-6 104L28 128V170H-40Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.8))).V, far_167);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M370 124L404 100L438 124V170H370Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.8))).V, far_167);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M600 126L640 98L680 126V170H600Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.8))).V, far_167);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M760 128L792 106L824 128V170H760Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.75))).V, far_167);
tree_168 = Fn((V _arrowThis222, int _argc210, V x_216, V z_217, V h_218, V r_219, V[] _rest211) => {
Tup a_223 = default;
V k_224 = default;
V c1_220 = default;
V c2_221 = default;
c1_220 = (_argc210 > 4 ? _rest211[0] : V.Undef);
c2_221 = (_argc210 > 5 ? _rest211[1] : V.Undef);
a_223 = CallT(gp_165, V.Undef, x_216, z_217);
k_224 = a_223.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_223.Get(0)) - (0.12 * ToNum(k_224))))))).S(" ").V(Call(r2_21, V.Undef, a_223.Get(1))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_223.Get(0)) - (0.07 * ToNum(k_224))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_223.Get(1)) - (ToNum(h_218) * ToNum(k_224))))))).S("L").V(Call(r2_21, V.Undef, Add(a_223.Get(0), ((V)((0.07 * ToNum(k_224))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_223.Get(1)) - (ToNum(h_218) * ToNum(k_224))))))).S("L").V(Call(r2_21, V.Undef, Add(a_223.Get(0), ((V)((0.12 * ToNum(k_224))))))).S(" ").V(Call(r2_21, V.Undef, a_223.Get(1))).S("Z").End()))).Put("fill", ((V)("#7a5034"))).V, sv_163);
InvokeC(Arr(Arr(((V)((-0.7))), ((V)(((-ToNum(h_218)) - 0.1))), ((V)((ToNum(r_219) * 0.8))), c1_220), Arr(((V)(0.65)), ((V)((-ToNum(h_218)))), ((V)((ToNum(r_219) * 0.85))), c1_220), Arr(((V)(0D)), ((V)(((-ToNum(h_218)) - 0.7))), r_219, c2_221), Arr(((V)((-0.35))), ((V)(((-ToNum(h_218)) - 1.1))), ((V)((ToNum(r_219) * 0.7))), c2_221), Arr(((V)(0.4)), ((V)(((-ToNum(h_218)) - 1D))), ((V)((ToNum(r_219) * 0.66))), c2_221), Arr(((V)(0.05)), ((V)(((-ToNum(h_218)) - 0.3))), ((V)((ToNum(r_219) * 0.8))), c2_221)), "forEach", ref _ic[5], Fn((V _arrowThis240, int _argc225, V _a227, V _a228, V _a229, V _a230, V[] _rest226) => {
V dx_233 = default;
V dy_235 = default;
V rr_237 = default;
V c_239 = default;
{ V _t231 = ListOf(_a227);
{ V _t232 = GetIdx(_t231, 0D);
dx_233 = _t232; }
{ V _t234 = GetIdx(_t231, 1D);
dy_235 = _t234; }
{ V _t236 = GetIdx(_t231, 2D);
rr_237 = _t236; }
{ V _t238 = GetIdx(_t231, 3D);
c_239 = _t238; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_223.Get(0), ((V)((ToNum(dx_233) * ToNum(k_224))))))).Put("cy", Call(r2_21, V.Undef, Add(a_223.Get(1), ((V)((ToNum(dy_235) * ToNum(k_224))))))).Put("r", Call(r2_21, V.Undef, ((V)((ToNum(rr_237) * ToNum(k_224)))))).Put("fill", c_239).V, sv_163);
}, 1, "", true));
return default;
}, 6, "", true);
Call(tree_168, V.Undef, ((V)((-2.6))), ((V)((GZ_56 + 1.2))), ((V)(2.2)), ((V)(1D)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_168, V.Undef, ((V)(0.6)), ((V)((GZ_56 + 1.6))), ((V)(2.6)), ((V)(1.1)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_168, V.Undef, ((V)(3.4)), ((V)((GZ_56 + 1D))), ((V)(2D)), ((V)(0.95)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_168, V.Undef, ((V)((-4.8))), ((V)((GZ_56 + 1.4))), ((V)(2.4)), ((V)(1D)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_168, V.Undef, ((V)(5.6)), ((V)((GZ_56 + 1.4))), ((V)(2.3)), ((V)(1D)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_168, V.Undef, ((V)((-7.6))), ((V)((GZ_56 + 1.1))), ((V)(2.1)), ((V)(1D)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_168, V.Undef, ((V)(8.2)), ((V)((GZ_56 + 1.2))), ((V)(2.4)), ((V)(1.05)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(quad_79, V.Undef, Arr(Arr(((V)((-12D))), ((V)(0D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)(0D)), ((V)(GZ_56))), Arr(((V)((-12D))), ((V)(0D)), ((V)(GZ_56)))), NewObj(1).Put("fill", ((V)("url(#ppLawn)"))).V, sv_163);
{
double i_241 = 0;
i_241 = (-12D);
while (true) {
if (!((i_241 <= 12D))) break;
double x0_243 = 0;
x0_243 = (i_241 * 0.8);
Call(quad_79, V.Undef, Arr(Arr(((V)(x0_243)), ((V)(0D)), ((V)((-0.8)))), Arr(((V)((x0_243 + 0.4))), ((V)(0D)), ((V)((-0.8)))), Arr(((V)((x0_243 + 0.4))), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(x0_243)), ((V)(0D)), ((V)(GZ_56)))), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.06))).V, sv_163);
i_241++;
}
}
Call(quad_79, V.Undef, Arr(Arr(((V)((-10D))), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(10D)), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(10D)), ((V)(1.45)), ((V)(GZ_56))), Arr(((V)((-10D))), ((V)(1.45)), ((V)(GZ_56)))), NewObj(1).Put("fill", ((V)("url(#ppFence)"))).V, sv_163);
{
V g_244 = default;
g_244 = Call(S_17, V.Undef, ((V)("g")), NewObj(3).Put("stroke", ((V)("#8a5a30"))).Put("stroke-width", ((V)(0.9))).Put("opacity", ((V)(0.7))).V, sv_163);
{
double x_245 = 0;
x_245 = (-10D);
while (true) {
if (!((x_245 <= 10D))) break;
Call(line_80, V.Undef, Arr(Arr(((V)(x_245)), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(x_245)), ((V)(1.45)), ((V)(GZ_56)))), NewObj(0).V, g_244);
x_245 = (x_245 + 0.16);
}
}
}
InvokeC(Arr(((V)(0.25)), ((V)(1.2))), "forEach", ref _ic[6], Fn((V _arrowThis254, int _argc247, V y_253, V _a250, V _a251, V _a252, V[] _rest248) => {
return Call(quad_79, V.Undef, Arr(Arr(((V)((-10D))), y_253, ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), y_253, ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), Add(y_253, ((V)(0.09))), ((V)((GZ_56 - 0.02)))), Arr(((V)((-10D))), Add(y_253, ((V)(0.09))), ((V)((GZ_56 - 0.02))))), NewObj(1).Put("fill", ((V)("#9a6436"))).V, sv_163);
}, 1, "", true));
{
double x_255 = 0;
x_255 = (-9.8);
while (true) {
if (!((x_255 <= 10D))) break;
Call(quad_79, V.Undef, Arr(Arr(((V)((x_255 - 0.05))), ((V)(0D)), ((V)((GZ_56 - 0.03)))), Arr(((V)((x_255 + 0.05))), ((V)(0D)), ((V)((GZ_56 - 0.03)))), Arr(((V)((x_255 + 0.05))), ((V)(1.52)), ((V)((GZ_56 - 0.03)))), Arr(((V)((x_255 - 0.05))), ((V)(1.52)), ((V)((GZ_56 - 0.03))))), NewObj(1).Put("fill", ((V)("#8a5a30"))).V, sv_163);
x_255 = (x_255 + 1.8);
}
}
Call(quad_79, V.Undef, Arr(Arr(((V)((-10D))), ((V)(0D)), ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), ((V)(0D)), ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), ((V)(0D)), ((V)((GZ_56 - 0.5)))), Arr(((V)((-10D))), ((V)(0D)), ((V)((GZ_56 - 0.5))))), NewObj(1).Put("fill", ((V)("#7a5a3a"))).V, sv_163);
{
double sd_257 = 0;
V rnd_258 = default;
sd_257 = 5D;
rnd_258 = Fn((V _arrowThis265, int _argc259, V _a261, V _a262, V _a263, V _a264, V[] _rest260) => {
return ((V)(((sd_257 = (((sd_257 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_266 = 0;
i_266 = 0D;
while (true) {
if (!((i_266 < 110D))) break;
double x_268 = 0;
double z_269 = 0;
Tup a_270 = default;
V k_271 = default;
double h_272 = 0;
x_268 = ((-9.6) + (ToNum(Call(rnd_258, V.Undef)) * 19.2));
z_269 = ((GZ_56 - 0.08) - (ToNum(Call(rnd_258, V.Undef)) * 0.36));
a_270 = CallT(gp_165, V.Undef, ((V)(x_268)), ((V)(z_269)));
k_271 = a_270.Get(2);
h_272 = ((0.18 + (ToNum(Call(rnd_258, V.Undef)) * 0.22)) * ToNum(k_271));
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_270.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_270.Get(1))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.03) * ToNum(k_271)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-h_272) * 0.6))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.01 * ToNum(k_271)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-h_272))))).End()))).Put("stroke", ((V)("#3f8a34"))).Put("stroke-width", ((V)(1.2))).Put("fill", ((V)("none"))).V, sv_163);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_270.Get(0), ((V)((0.01 * ToNum(k_271))))))).Put("cy", Call(r2_21, V.Undef, ((V)((ToNum(a_270.Get(1)) - h_272))))).Put("r", Call(r2_21, V.Undef, ((V)(((0.05 * ToNum(k_271)) + 0.6))))).Put("fill", GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#c9a0ff")), ((V)("#ff9a4a"))), (i_266 % 5D))).V, sv_163);
i_266++;
}
}
}
{
Tup a_273 = default;
V k_274 = default;
V X_275 = default;
V Y_276 = default;
a_273 = CallT(gp_165, V.Undef, ((V)((-3.4))), ((V)((GZ_56 - 0.9))));
k_274 = a_273.Get(2);
X_275 = Fn((V _arrowThis284, int _argc277, V v_283, V _a280, V _a281, V _a282, V[] _rest278) => {
return Call(r2_21, V.Undef, Add(a_273.Get(0), ((V)((ToNum(v_283) * ToNum(k_274))))));
}, 1, "", true);
Y_276 = Fn((V _arrowThis292, int _argc285, V v_291, V _a288, V _a289, V _a290, V[] _rest286) => {
return Call(r2_21, V.Undef, ((V)((ToNum(a_273.Get(1)) - (ToNum(v_291) * ToNum(k_274))))));
}, 1, "", true);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(X_275, V.Undef, ((V)((-0.8))))).S(" ").V(Call(Y_276, V.Undef, ((V)(0D)))).S("V").V(Call(Y_276, V.Undef, ((V)(1.7)))).S("H").V(Call(X_275, V.Undef, ((V)(0.8)))).S("V").V(Call(Y_276, V.Undef, ((V)(0D)))).S("Z").End()))).Put("fill", ((V)("#b9d0e6"))).V, sv_163);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(X_275, V.Undef, ((V)((-0.95))))).S(" ").V(Call(Y_276, V.Undef, ((V)(1.65)))).S("L").V(Call(X_275, V.Undef, ((V)(0D)))).S(" ").V(Call(Y_276, V.Undef, ((V)(2.35)))).S("L").V(Call(X_275, V.Undef, ((V)(0.95)))).S(" ").V(Call(Y_276, V.Undef, ((V)(1.65)))).S("Z").End()))).Put("fill", ((V)("#b8604a"))).V, sv_163);
Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", Call(X_275, V.Undef, ((V)((-0.32))))).Put("y", Call(Y_276, V.Undef, ((V)(1.35)))).Put("width", Call(r2_21, V.Undef, ((V)((0.64 * ToNum(k_274)))))).Put("height", Call(r2_21, V.Undef, ((V)((1.35 * ToNum(k_274)))))).Put("fill", ((V)("#8faecb"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1.2))).V, sv_163);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(X_275, V.Undef, ((V)(0.22)))).Put("cy", Call(Y_276, V.Undef, ((V)(0.7)))).Put("r", ((V)(1.3))).Put("fill", ((V)("#e6c060"))).V, sv_163);
Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", Call(X_275, V.Undef, ((V)((-0.68))))).Put("y", Call(Y_276, V.Undef, ((V)(1.35)))).Put("width", Call(r2_21, V.Undef, ((V)((0.26 * ToNum(k_274)))))).Put("height", Call(r2_21, V.Undef, ((V)((0.3 * ToNum(k_274)))))).Put("fill", ((V)("#3f6a88"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1D))).V, sv_163);
}
{
Tup a_293 = default;
V k_294 = default;
a_293 = CallT(gp_165, V.Undef, ((V)((-1.9))), ((V)((GZ_56 - 0.7))));
k_294 = a_293.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_293.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_293.Get(1))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_293.Get(1)) - (1.7 * ToNum(k_294))))))).End()))).Put("stroke", ((V)("#7a5034"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.06 * ToNum(k_294)))))).V, sv_163);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_293.Get(0)) - (0.2 * ToNum(k_294))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_293.Get(1)) - (1.6 * ToNum(k_294))))))).S("H").V(Call(r2_21, V.Undef, Add(a_293.Get(0), ((V)((0.2 * ToNum(k_294))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_293.Get(1)) - (1.95 * ToNum(k_294))))))).S("L").V(Call(r2_21, V.Undef, a_293.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_293.Get(1)) - (2.15 * ToNum(k_294))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_293.Get(0)) - (0.2 * ToNum(k_294))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_293.Get(1)) - (1.95 * ToNum(k_294))))))).S("Z").End()))).Put("fill", ((V)("#e8956a"))).V, sv_163);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, a_293.Get(0))).Put("cy", Call(r2_21, V.Undef, ((V)((ToNum(a_293.Get(1)) - (1.82 * ToNum(k_294))))))).Put("r", Call(r2_21, V.Undef, ((V)((0.05 * ToNum(k_294)))))).Put("fill", ((V)("#3a2a20"))).V, sv_163);
}
{
Tup a_295 = default;
V k_296 = default;
a_295 = CallT(gp_165, V.Undef, ((V)(2.6)), ((V)((GZ_56 - 1D))));
k_296 = a_295.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_21, V.Undef, ((V)((ToNum(a_295.Get(0)) - (0.3 * ToNum(k_296))))))).Put("cy", Call(r2_21, V.Undef, a_295.Get(1))).Put("rx", Call(r2_21, V.Undef, ((V)((1D * ToNum(k_296)))))).Put("ry", Call(r2_21, V.Undef, ((V)((0.2 * ToNum(k_296)))))).Put("fill", ((V)("#2a4a20"))).Put("opacity", ((V)(0.22))).V, sv_163);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_295.Get(0)) - (0.14 * ToNum(k_296))))))).S(" ").V(Call(r2_21, V.Undef, a_295.Get(1))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_295.Get(0)) - (0.08 * ToNum(k_296))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_295.Get(1)) - (2.2 * ToNum(k_296))))))).S("L").V(Call(r2_21, V.Undef, Add(a_295.Get(0), ((V)((0.08 * ToNum(k_296))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_295.Get(1)) - (2.2 * ToNum(k_296))))))).S("L").V(Call(r2_21, V.Undef, Add(a_295.Get(0), ((V)((0.14 * ToNum(k_296))))))).S(" ").V(Call(r2_21, V.Undef, a_295.Get(1))).S("Z").End()))).Put("fill", ((V)("#7a5034"))).V, sv_163);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_295.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_295.Get(1)) - (1.9 * ToNum(k_296))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_295.Get(0)) - (0.9 * ToNum(k_296))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_295.Get(1)) - (2D * ToNum(k_296))))))).End()))).Put("stroke", ((V)("#7a5034"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_296)))))).V, sv_163);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_295.Get(0)) - (0.7 * ToNum(k_296))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_295.Get(1)) - (1.98 * ToNum(k_296))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_295.Get(1)) - (0.75 * ToNum(k_296))))))).End()))).Put("stroke", ((V)("#5a5a5a"))).Put("stroke-width", ((V)(1D))).V, sv_163);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(7).Put("cx", Call(r2_21, V.Undef, ((V)((ToNum(a_295.Get(0)) - (0.7 * ToNum(k_296))))))).Put("cy", Call(r2_21, V.Undef, ((V)((ToNum(a_295.Get(1)) - (0.6 * ToNum(k_296))))))).Put("rx", Call(r2_21, V.Undef, ((V)((0.22 * ToNum(k_296)))))).Put("ry", Call(r2_21, V.Undef, ((V)((0.16 * ToNum(k_296)))))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#2a2a32"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_296)))))).V, sv_163);
InvokeC(Arr(Arr(((V)((-0.6))), ((V)((-2.5))), ((V)(0.8)), ((V)("#4f9a3e"))), Arr(((V)(0.55)), ((V)((-2.4))), ((V)(0.75)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-3D))), ((V)(0.9)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.5))), ((V)(0.6)), ((V)("#66b456"))), Arr(((V)(0.4)), ((V)((-3.4))), ((V)(0.55)), ((V)("#66b456")))), "forEach", ref _ic[7], Fn((V _arrowThis312, int _argc297, V _a299, V _a300, V _a301, V _a302, V[] _rest298) => {
V dx_305 = default;
V dy_307 = default;
V r_309 = default;
V c_311 = default;
{ V _t303 = ListOf(_a299);
{ V _t304 = GetIdx(_t303, 0D);
dx_305 = _t304; }
{ V _t306 = GetIdx(_t303, 1D);
dy_307 = _t306; }
{ V _t308 = GetIdx(_t303, 2D);
r_309 = _t308; }
{ V _t310 = GetIdx(_t303, 3D);
c_311 = _t310; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_295.Get(0), ((V)((ToNum(dx_305) * ToNum(k_296))))))).Put("cy", Call(r2_21, V.Undef, Add(a_295.Get(1), ((V)((ToNum(dy_307) * ToNum(k_296))))))).Put("r", Call(r2_21, V.Undef, ((V)((ToNum(r_309) * ToNum(k_296)))))).Put("fill", c_311).V, sv_163);
}, 1, "", true));
}
{
double sd_313 = 0;
V rnd_314 = default;
sd_313 = 9D;
rnd_314 = Fn((V _arrowThis321, int _argc315, V _a317, V _a318, V _a319, V _a320, V[] _rest316) => {
return ((V)(((sd_313 = (((sd_313 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_322 = 0;
i_322 = 0D;
while (true) {
if (!((i_322 < 150D))) break;
double x_324 = 0;
double z_325 = 0;
Tup a_326 = default;
double k_327 = 0;
x_324 = ((-6.5) + (ToNum(Call(rnd_314, V.Undef)) * 13D));
z_325 = ((-0.6) + (ToNum(Call(rnd_314, V.Undef)) * (GZ_56 - 1D)));
a_326 = CallT(gp_165, V.Undef, ((V)(x_324)), ((V)(z_325)));
k_327 = (ToNum(a_326.Get(2)) / 100D);
if ((((System.Math.Abs(x_324) < 1.45) && (z_325 > (-0.05))) && (z_325 < 3.75))) {
goto _cont323;
}
if (NumTruthy((i_322 % 6D))) {
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_326.Get(0)) - (3D * k_327)))))).S(" ").V(Call(r2_21, V.Undef, a_326.Get(1))).S("q").V(Call(r2_21, V.Undef, ((V)(k_327)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-6D) * k_327))))).S(" ").V(Call(r2_21, V.Undef, ((V)((2D * k_327))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-8D) * k_327))))).S("q").V(Call(r2_21, V.Undef, ((V)((0.5 * k_327))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_327))))).S(" ").V(Call(r2_21, V.Undef, ((V)((1.6 * k_327))))).S(" ").V(Call(r2_21, V.Undef, ((V)((8D * k_327))))).S("q").V(Call(r2_21, V.Undef, ((V)(k_327)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-5D) * k_327))))).S(" ").V(Call(r2_21, V.Undef, ((V)((3D * k_327))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-7D) * k_327))))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.6) * k_327))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_327))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.4 * k_327))))).S(" ").V(Call(r2_21, V.Undef, ((V)((7D * k_327))))).S("Z").End()))).Put("fill", ((V)("#3f8a34"))).Put("opacity", ((V)(0.6))).V, sv_163);
} else {
{
double j_328 = 0;
j_328 = 0D;
while (true) {
if (!((j_328 < 5D))) break;
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_326.Get(0), ((V)(((FdLibm.Cos((j_328 * 1.2566)) * 2.4) * k_327)))))).Put("cy", Call(r2_21, V.Undef, Add(a_326.Get(1), ((V)(((FdLibm.Sin((j_328 * 1.2566)) * 1.4) * k_327)))))).Put("r", Call(r2_21, V.Undef, ((V)((1.8 * k_327))))).Put("fill", ((V)("#ffffff"))).V, sv_163);
j_328++;
}
}
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, a_326.Get(0))).Put("cy", Call(r2_21, V.Undef, a_326.Get(1))).Put("r", Call(r2_21, V.Undef, ((V)((1.2 * k_327))))).Put("fill", ((V)("#ffc93a"))).V, sv_163);
}
_cont323: ;
i_322++;
}
}
}
Call(quad_79, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0.001)), ((V)(3.75)))), NewObj(1).Put("fill", ((V)("url(#ppStone)"))).V, sv_163);
Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", ((V)((-160D)))).Put("y", ((V)(150D))).Put("width", Add(W_43, ((V)(320D)))).Put("height", ((V)((ToNum(H_44) - 150D)))).Put("fill", ((V)("#ffffff"))).Put("filter", ((V)("url(#ppGrain)"))).Put("clip-path", ((V)("url(#ppPatioC)"))).Put("opacity", ((V)(0.8))).V, sv_163);
{
V cp_330 = default;
cp_330 = Call(S_17, V.Undef, ((V)("clipPath")), NewObj(1).Put("id", ((V)("ppPatioC"))).V, InvokeC(sv_163, "querySelector", ref _ic[8], ((V)("defs"))));
Call(quad_79, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0D)), ((V)(3.75)))), NewObj(0).V, cp_330);
}
{
V g_331 = default;
g_331 = Call(S_17, V.Undef, ((V)("g")), NewObj(3).Put("stroke", ((V)("#9c917f"))).Put("stroke-width", ((V)(1.1))).Put("opacity", ((V)(0.85))).V, sv_163);
{
double z_332 = 0;
double r_333 = 0;
z_332 = (-0.05);
r_333 = 0D;
while (true) {
if (!((z_332 < 3.75))) break;
Call(line_80, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.002)), ((V)(z_332))), Arr(((V)(1.45)), ((V)(0.002)), ((V)(z_332)))), NewObj(0).V, g_331);
{
double x_335 = 0;
x_335 = ((-1.45) + (NumTruthy((r_333 % 2D)) ? 0.3 : 0D));
while (true) {
if (!((x_335 < 1.45))) break;
Call(line_80, V.Undef, Arr(Arr(((V)(x_335)), ((V)(0.002)), ((V)(z_332))), Arr(((V)(x_335)), ((V)(0.002)), ((V)(Min(3.75, (z_332 + 0.42)))))), NewObj(0).V, g_331);
x_335 = (x_335 + 0.6);
}
}
z_332 = (z_332 + 0.42);
r_333++;
}
}
}
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(0.5))), Arr(((V)(0.9)), ((V)(2.9))), Arr(((V)((-0.3))), ((V)(3.4))), Arr(((V)(1.25)), ((V)(1.2)))), "forEach", ref _ic[9], Fn((V _arrowThis348, int _argc337, V _a339, V _a340, V _a341, V _a342, V[] _rest338) => {
Tup a_349 = default;
V k_350 = default;
V x_345 = default;
V z_347 = default;
{ V _t343 = ListOf(_a339);
{ V _t344 = GetIdx(_t343, 0D);
x_345 = _t344; }
{ V _t346 = GetIdx(_t343, 1D);
z_347 = _t346; }
}
a_349 = CallT(gp_165, V.Undef, x_345, z_347);
k_350 = a_349.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_21, V.Undef, a_349.Get(0))).Put("cy", Call(r2_21, V.Undef, a_349.Get(1))).Put("rx", Call(r2_21, V.Undef, ((V)((0.12 * ToNum(k_350)))))).Put("ry", Call(r2_21, V.Undef, ((V)((0.03 * ToNum(k_350)))))).Put("fill", ((V)("#6f9a4a"))).Put("opacity", ((V)(0.5))).V, sv_163);
return default;
}, 1, "", true));
Call(quad_79, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.02)))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.02))))), NewObj(1).Put("fill", ((V)("#a89e8c"))).V, sv_163);
Call(quad_79, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.8))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.8)))), NewObj(1).Put("fill", ((V)("#a89e8c"))).V, sv_163);
Call(quad_79, V.Undef, Arr(Arr(((V)(((-TW_47) + 0D))), ((V)(0.004)), ((V)((Z0_48 + 0.35)))), Arr(((V)((TW_47 + 0.25))), ((V)(0.004)), ((V)((Z0_48 + 0.35)))), Arr(((V)((TW_47 + 0.45))), ((V)(0.004)), ((V)((Z1_49 - 0.1)))), Arr(((V)(((-TW_47) + 0.2))), ((V)(0.004)), ((V)((Z1_49 - 0.1))))), NewObj(2).Put("fill", ((V)("#2a2018"))).Put("opacity", ((V)(0.22))).V, sv_163);
InvokeC(Arr(Arr(((V)((-1.3))), ((V)(3.55))), Arr(((V)(1.3)), ((V)(3.55)))), "forEach", ref _ic[12], Fn((V _arrowThis362, int _argc351, V _a353, V _a354, V _a355, V _a356, V[] _rest352) => {
Tup a_363 = default;
V k_364 = default;
V x_359 = default;
V z_361 = default;
{ V _t357 = ListOf(_a353);
{ V _t358 = GetIdx(_t357, 0D);
x_359 = _t358; }
{ V _t360 = GetIdx(_t357, 1D);
z_361 = _t360; }
}
a_363 = CallT(gp_165, V.Undef, x_359, z_361);
k_364 = a_363.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_363.Get(0)) - (0.17 * ToNum(k_364))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_363.Get(1)) - (0.36 * ToNum(k_364))))))).S("H").V(Call(r2_21, V.Undef, Add(a_363.Get(0), ((V)((0.17 * ToNum(k_364))))))).S("L").V(Call(r2_21, V.Undef, Add(a_363.Get(0), ((V)((0.13 * ToNum(k_364))))))).S(" ").V(Call(r2_21, V.Undef, a_363.Get(1))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(a_363.Get(0)) - (0.13 * ToNum(k_364))))))).S("Z").End()))).Put("fill", ((V)("#c96a44"))).V, sv_163);
InvokeC(Arr(Arr(((V)((-0.12))), ((V)((-0.5))), ((V)(0.14))), Arr(((V)(0.1)), ((V)((-0.54))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.66))), ((V)(0.15))), Arr(((V)((-0.04))), ((V)((-0.4))), ((V)(0.12)))), "forEach", ref _ic[10], Fn((V _arrowThis379, int _argc365, V _a367, V i_371, V _a369, V _a370, V[] _rest366) => {
V dx_374 = default;
V dy_376 = default;
V r_378 = default;
{ V _t372 = ListOf(_a367);
{ V _t373 = GetIdx(_t372, 0D);
dx_374 = _t373; }
{ V _t375 = GetIdx(_t372, 1D);
dy_376 = _t375; }
{ V _t377 = GetIdx(_t372, 2D);
r_378 = _t377; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_363.Get(0), ((V)((ToNum(dx_374) * ToNum(k_364))))))).Put("cy", Call(r2_21, V.Undef, Add(a_363.Get(1), ((V)((ToNum(dy_376) * ToNum(k_364))))))).Put("r", Call(r2_21, V.Undef, ((V)((ToNum(r_378) * ToNum(k_364)))))).Put("fill", ((V)((NumTruthy((ToNum(i_371) % 2D)) ? "#4f9a3e" : "#5aa84a")))).V, sv_163);
}, 2, "", true));
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.58)))), Arr(((V)(0.09)), ((V)((-0.62)))), Arr(((V)(0.02)), ((V)((-0.46))))), "forEach", ref _ic[11], Fn((V _arrowThis392, int _argc380, V _a382, V i_386, V _a384, V _a385, V[] _rest381) => {
V dx_389 = default;
V dy_391 = default;
{ V _t387 = ListOf(_a382);
{ V _t388 = GetIdx(_t387, 0D);
dx_389 = _t388; }
{ V _t390 = GetIdx(_t387, 1D);
dy_391 = _t390; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_363.Get(0), ((V)((ToNum(dx_389) * ToNum(k_364))))))).Put("cy", Call(r2_21, V.Undef, Add(a_363.Get(1), ((V)((ToNum(dy_391) * ToNum(k_364))))))).Put("r", Call(r2_21, V.Undef, ((V)(((0.04 * ToNum(k_364)) + 0.4))))).Put("fill", GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_386)).V, sv_163);
}, 2, "", true));
return default;
}, 1, "", true));
{
Tup a_393 = default;
V k_394 = default;
a_393 = CallT(gp_165, V.Undef, ((V)(1.75)), ((V)(2.4)));
k_394 = a_393.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_393.Get(0)) - (0.13 * ToNum(k_394))))))).S(" ").V(Call(r2_21, V.Undef, a_393.Get(1))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_393.Get(1)) - (0.22 * ToNum(k_394))))))).S("H").V(Call(r2_21, V.Undef, Add(a_393.Get(0), ((V)((0.13 * ToNum(k_394))))))).S("V").V(Call(r2_21, V.Undef, a_393.Get(1))).S("Z").End()))).Put("fill", ((V)("#4fa8e8"))).Put("stroke", ((V)("#2f78b8"))).Put("stroke-width", ((V)(0.8))).V, sv_163);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, Add(a_393.Get(0), ((V)((0.13 * ToNum(k_394))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_393.Get(1)) - (0.18 * ToNum(k_394))))))).S("L").V(Call(r2_21, V.Undef, Add(a_393.Get(0), ((V)((0.3 * ToNum(k_394))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_393.Get(1)) - (0.32 * ToNum(k_394))))))).End()))).Put("stroke", ((V)("#2f78b8"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.03 * ToNum(k_394)))))).V, sv_163);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_393.Get(0)) - (0.08 * ToNum(k_394))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_393.Get(1)) - (0.22 * ToNum(k_394))))))).S("Q").V(Call(r2_21, V.Undef, a_393.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_393.Get(1)) - (0.36 * ToNum(k_394))))))).S(" ").V(Call(r2_21, V.Undef, Add(a_393.Get(0), ((V)((0.08 * ToNum(k_394))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_393.Get(1)) - (0.22 * ToNum(k_394))))))).End()))).Put("stroke", ((V)("#2f78b8"))).Put("stroke-width", ((V)(1D))).Put("fill", ((V)("none"))).V, sv_163);
}
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-160D)))).Put("y", ((V)((-20D)))).Put("width", Add(W_43, ((V)(320D)))).Put("height", Add(H_44, ((V)(40D)))).Put("fill", ((V)("url(#ppSun)"))).V, sv_163);
return default;
}, 1, "drawScene", false);
newBall_148 = Fn((V _self395, int _argc396, V who_402, V _a399, V _a400, V _a401, V[] _rest397) => {
if (_self395.IsNullish) _self395 = GlobalV;
b_131 = NewObj(8).Put("x", (Truthy(who_402) ? Call(faceOp_116, V.Undef) : Call(faceMe_115, V.Undef))).Put("y", ((V)((TY_51 + 0.3)))).Put("z", ((V)((Truthy(who_402) ? (ZO_55 - 0.02) : (ZP_54 + 0.02))))).Put("vx", ((V)(0D))).Put("vy", ((V)(0D))).Put("vz", ((V)(0D))).Put("bounces", ((V)(0D))).Put("side", ((V)((-1D)))).V;
phase_137.Set("serve");
ph0_138 = tNow_139;
serve_135 = who_402;
if (!(Truthy(who_402))) {
InvokeC(ctx_40, "hint", ref _ic[13], ((V)("Tap to serve \u00b7 slide to move")));
}
return default;
}, 1, "newBall", false);
send_149 = Fn((V _self403, int _argc404, V from_410, V lx_411, V lz_412, V _a409, V[] _rest405) => {
double T_413 = 0;
if (_self403.IsNullish) _self403 = GlobalV;
T_413 = (Max(0.4, (0.62 - (rally_133 * 0.01))) * (Truthy(from_410) ? 1.05 : 1D));
{
double i_414 = 0;
i_414 = 0D;
while (true) {
if (!((i_414 < 12D))) break;
double tn_416 = 0;
Set(b_131, "vx", ((V)(((ToNum(lx_411) - ToNum(GetC(b_131, "x", ref _ic[14]))) / T_413))));
Set(b_131, "vz", ((V)(((ToNum(lz_412) - ToNum(GetC(b_131, "z", ref _ic[15]))) / T_413))));
Set(b_131, "vy", ((V)(((((TY_51 + BR_53) - ToNum(GetC(b_131, "y", ref _ic[16]))) + (((0.5 * G_46) * T_413) * T_413)) / T_413))));
tn_416 = ((ZN_50 - ToNum(GetC(b_131, "z", ref _ic[17]))) / ToNum(GetC(b_131, "vz", ref _ic[18])));
if ((!(((tn_416 > 0D) && (tn_416 < T_413))) || ((ToNum(Add(GetC(b_131, "y", ref _ic[19]), ((V)((ToNum(GetC(b_131, "vy", ref _ic[20])) * tn_416))))) - (((0.5 * G_46) * tn_416) * tn_416)) >= (((TY_51 + NH_52) + BR_53) + 0.03)))) {
break;
}
T_413 = (T_413 * 1.1);
i_414++;
}
}
Set(b_131, "bounces", ((V)(0D)));
Set(b_131, "side", from_410);
lastHit_142 = from_410;
return default;
}, 3, "send", false);
hitByMe_150 = Fn((V _self417, int _argc418, V sv_424, V _a421, V _a422, V _a423, V[] _rest419) => {
V off_425 = default;
V lx_426 = default;
double lz_427 = 0;
Tup s_428 = default;
if (_self417.IsNullish) _self417 = GlobalV;
off_425 = (Truthy(sv_424) ? ((V)(0D)) : Call(cl_19, V.Undef, ((V)(((ToNum(GetC(b_131, "x", ref _ic[21])) - ToNum(pxT_126)) / ToNum(Add(Add(Call(dMe_113, V.Undef, ((V)((GeN(wMe_106, 0.5) ? 1D : (-1D))))), ((V)(RP_65))), ((V)(ASSIST_66))))))), ((V)((-1D))), ((V)(1D))));
lx_426 = Call(cl_19, V.Undef, Add(Add(Add(GetC(b_131, "x", ref _ic[22]), ((V)((ToNum(off_425) * 0.45)))), ((V)((ToNum(Call(cl_19, V.Undef, ((V)(pv_127)), ((V)((-3D))), ((V)(3D)))) * 0.18)))), ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[23])) - 0.5) * 0.06)))), ((V)(((-TW_47) + 0.06))), ((V)((TW_47 - 0.06))));
lz_427 = (2.25 + (ToNum(InvokeC(G("Math"), "random", ref _ic[24])) * 0.5));
Call(send_149, V.Undef, ((V)(0D)), lx_426, ((V)(lz_427)));
rally_133++;
myHitAt_124 = tNow_139;
opSide_110 = 0D;
if (((ToNum(tNow_139) - ToNum(swingP_140)) > 250D)) {
swingP_140 = tNow_139;
}
InvokeC(SFX_23, "pop", ref _ic[25]);
s_428 = CallT(P_45, V.Undef, GetC(b_131, "x", ref _ic[26]), GetC(b_131, "y", ref _ic[27]), GetC(b_131, "z", ref _ic[28]));
Invoke(ctx_40, "burst", s_428.Get(0), s_428.Get(1), ((V)("spark")), ((V)(5D)), NewObj(2).Put("v", ((V)(70D))).Put("life", ((V)(0.35))).V);
if (((rally_133 > 1D) && ((rally_133 % 5D) == 0D))) {
InvokeC(ctx_40, "toast", ref _ic[29], ((V)(JsStrBuf.Begin().S("Rally ").N(rally_133).S("!").End())), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.3))), ((V)("#ffe36e")));
}
return default;
}, 1, "hitByMe", false);
hitByOpp_151 = Fn((V _self429, int _argc430, V _a432, V _a433, V _a434, V _a435, V[] _rest431) => {
double away_436 = 0;
double aim_437 = 0;
double lz_438 = 0;
double kx_439 = 0;
V lx_440 = default;
V xc_441 = default;
if (_self429.IsNullish) _self429 = GlobalV;
away_436 = ((System.Math.Abs(px_125) < 0.25) ? (LtN(InvokeC(G("Math"), "random", ref _ic[30]), 0.5) ? (-1D) : 1D) : (-Sign(px_125)));
aim_437 = (Lt(InvokeC(G("Math"), "random", ref _ic[33]), skill_143) ? (away_436 * (0.3 + (ToNum(InvokeC(G("Math"), "random", ref _ic[31])) * 0.25))) : ((ToNum(InvokeC(G("Math"), "random", ref _ic[32])) - 0.5) * 0.7));
lz_438 = (0.8 + (ToNum(InvokeC(G("Math"), "random", ref _ic[34])) * 0.55));
kx_439 = ((ToNum(GetC(b_131, "z", ref _ic[35])) - ZP_54) / (ToNum(GetC(b_131, "z", ref _ic[36])) - lz_438));
lx_440 = Call(cl_19, V.Undef, ((V)(aim_437)), ((V)(((-TW_47) + 0.08))), ((V)((TW_47 - 0.08))));
xc_441 = Add(GetC(b_131, "x", ref _ic[37]), ((V)(((ToNum(lx_440) - ToNum(GetC(b_131, "x", ref _ic[38]))) * kx_439))));
if ((System.Math.Abs(ToNum(xc_441)) > XCM_68)) {
lx_440 = Add(GetC(b_131, "x", ref _ic[39]), ((V)((((Sign(ToNum(xc_441)) * XCM_68) - ToNum(GetC(b_131, "x", ref _ic[40]))) / kx_439))));
}
Call(send_149, V.Undef, ((V)(1D)), Call(cl_19, V.Undef, lx_440, ((V)(((-TW_47) + 0.08))), ((V)((TW_47 - 0.08)))), ((V)(lz_438)));
rally_133++;
if (((ToNum(tNow_139) - ToNum(swingO_141)) > 250D)) {
swingO_141 = tNow_139;
}
InvokeC(SFX_23, "tap", ref _ic[41]);
return default;
}, 0, "hitByOpp", false);
point_152 = Fn((V _self442, int _argc443, V win_449, V why_450, V _a447, V _a448, V[] _rest444) => {
if (_self442.IsNullish) _self442 = GlobalV;
if (string.Equals(phase_137.Str, "point")) {
return default;
}
phase_137.Set("point");
ph0_138 = tNow_139;
IncK(pts_132, ((V)((Truthy(win_449) ? 0D : 1D))), 1D, false);
best_134 = Max(best_134, rally_133);
Call(say_147, V.Undef);
if (Truthy(win_449)) {
Invoke(ctx_40, "add", ((V)(10D)), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.42))), (why_450 is var _t451 && Truthy(_t451) ? _t451 : ((V)("Point!"))), ((V)("#ffe36e")));
InvokeC(SFX_23, "score", ref _ic[42]);
InvokeC(me_94, "play", ref _ic[43], ((V)("happy")));
InvokeC(opp_93, "play", ref _ic[44], CRY_73);
} else {
InvokeC(ctx_40, "toast", ref _ic[45], (why_450 is var _t452 && Truthy(_t452) ? _t452 : ((V)(JsStrBuf.Begin().S("Point ").V(okName_92).End()))), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.42))), ((V)("#ffffff")));
InvokeC(SFX_23, "miss", ref _ic[46]);
InvokeC(me_94, "play", ref _ic[47], CRY_73);
InvokeC(opp_93, "play", ref _ic[48], ((V)("happy")));
}
ptWin_111 = (!(!(Truthy(win_449))) ? V.True : V.False);
ptIdle_112 = 0D;
rally_133 = 0D;
skill_143 = Call(cl_19, V.Undef, ((V)(((0.5 + ((ToNum(GetIdx(pts_132, 0D)) - ToNum(GetIdx(pts_132, 1D))) * 0.06)) + (ToNum(Add(GetIdx(pts_132, 0D), GetIdx(pts_132, 1D))) * 0.015)))), ((V)(0.4)), ((V)(0.85)));
return default;
}, 2, "point", false);
swingPose_153 = Fn((V _self453, int _argc454, V wind_460, V since_461, V q_462, V _a459, V[] _rest455) => {
V R_463 = default;
V Bk_464 = default;
V Ht_465 = default;
V mix_466 = default;
V p_467 = default;
if (_self453.IsNullish) _self453 = GlobalV;
R_463 = NewObj(9).Put("a", ((V)(92D))).Put("hx", ((V)(2D))).Put("hy", ((V)(0D))).Put("hz", ((V)(0D))).Put("lean", ((V)(0.2))).Put("lift", ((V)(0D))).Put("sq", ((V)(0.03))).Put("yaw", ((V)(0D))).Put("rot", ((V)(10D))).V;
Bk_464 = NewObj(9).Put("a", ((V)(80D))).Put("hx", ((V)(7D))).Put("hy", ((V)(2D))).Put("hz", ((V)((-9D)))).Put("lean", ((V)((-0.4)))).Put("lift", ((V)(0D))).Put("sq", ((V)(0.06))).Put("yaw", ((V)(14D))).Put("rot", ((V)(35D))).V;
Ht_465 = NewObj(9).Put("a", ((V)(96D))).Put("hx", ((V)((-2D)))).Put("hy", ((V)((-1D)))).Put("hz", ((V)(11D))).Put("lean", ((V)(0.9))).Put("lift", ((V)(0.6))).Put("sq", ((V)((-0.02)))).Put("yaw", ((V)((-18D)))).Put("rot", ((V)((-5D)))).V;
mix_466 = Fn((V _arrowThis477, int _argc468, V A_474, V B2_475, V u_476, V _a473, V[] _rest469) => {
V o_478 = default;
o_478 = NewObj(0).V;
{
foreach (V _k479 in ForInKeys(A_474)) {
V k_480 = default;
k_480 = _k479;
SetK(o_478, k_480, Call(lerp_20, V.Undef, GetK(A_474, k_480), GetK(B2_475, k_480), u_476));
}
}
return o_478;
return default;
}, 3, "", true);
p_467 = Call(mix_466, V.Undef, R_463, Bk_464, Call(SM_57, V.Undef, wind_460));
if ((GeN(since_461, 0D) && LtN(since_461, 560D))) {
if (LtN(since_461, 110D)) {
p_467 = Call(mix_466, V.Undef, p_467, Ht_465, ((V)(H481((ToNum(since_461) / 110D)))));
} else {
if (LtN(since_461, 260D)) {
p_467 = Ht_465;
} else {
p_467 = Call(mix_466, V.Undef, Ht_465, R_463, Call(SM_57, V.Undef, ((V)(((ToNum(since_461) - 260D) / 300D)))));
}
}
}
return p_467;
return default;
}, 3, "swingPose", false);
poseCreature_154 = Fn((V _self483, int _argc484, V c_490, V Q_491, V QL_492, V w_493, V[] _rest485) => {
V E_501 = default;
double sd_502 = 0;
V y_503 = default;
V p_494 = default;
V run_495 = default;
V dt_496 = default;
V spin_497 = default;
V yaw0_498 = default;
V extra_499 = default;
V amt_500 = default;
if (_self483.IsNullish) _self483 = GlobalV;
p_494 = (_argc484 > 4 ? _rest485[0] : V.Undef);
run_495 = (_argc484 > 5 ? _rest485[1] : V.Undef);
dt_496 = (_argc484 > 6 ? _rest485[2] : V.Undef);
spin_497 = (_argc484 > 7 ? _rest485[3] : V.Undef);
yaw0_498 = (_argc484 > 8 ? _rest485[4] : V.Undef);
extra_499 = (_argc484 > 9 ? _rest485[5] : V.Undef);
amt_500 = (_argc484 > 10 ? _rest485[6] : V.Undef);
E_501 = Object_assign(NewObj(3).Put("lean", ((V)((ToNum(GetC(p_494, "lean", ref _ic[49])) * ToNum(amt_500))))).Put("lift", ((V)((ToNum(GetC(p_494, "lift", ref _ic[50])) * ToNum(amt_500))))).Put("sq", ((V)((ToNum(GetC(p_494, "sq", ref _ic[51])) * ToNum(amt_500))))).V, (extra_499 is var _t504 && Truthy(_t504) ? _t504 : NewObj(0).V));
InvokeC(Arr(Arr(Q_491, w_493), Arr(QL_492, ((V)((1D - ToNum(w_493)))))), "forEach", ref _ic[59], Fn((V _arrowThis516, int _argc505, V _a507, V _a508, V _a509, V _a510, V[] _rest506) => {
V l_517 = default;
V q_513 = default;
V f_515 = default;
{ V _t511 = ListOf(_a507);
{ V _t512 = GetIdx(_t511, 0D);
q_513 = _t512; }
{ V _t514 = GetIdx(_t511, 1D);
f_515 = _t514; }
}
f_515 = ((V)((ToNum(f_515) * ToNum(amt_500))));
if (LtN(f_515, 0.001)) {
return default;
}
l_517 = (GtN(GetC(q_513, "side", ref _ic[52]), 0D) ? V.True : V.False);
SetK(E_501, GetC(q_513, "arm", ref _ic[54]), ((V)((ToNum(GetC(p_494, "a", ref _ic[53])) * ToNum(f_515)))));
SetK(E_501, ((V)((Truthy(l_517) ? "hLx" : "hRx"))), ((V)((ToNum((Truthy(l_517) ? GetC(p_494, "hx", ref _ic[55]) : ((V)((-ToNum(GetC(p_494, "hx", ref _ic[56]))))))) * ToNum(f_515)))));
SetK(E_501, ((V)((Truthy(l_517) ? "hLy" : "hRy"))), ((V)((ToNum(GetC(p_494, "hy", ref _ic[57])) * ToNum(f_515)))));
SetK(E_501, ((V)((Truthy(l_517) ? "hLz" : "hRz"))), ((V)((ToNum(GetC(p_494, "hz", ref _ic[58])) * ToNum(f_515)))));
return default;
}, 1, "", true));
InvokeC(c_490, "pose", ref _ic[60], E_501);
Set(GetC(Q_491, "ws", ref _ic[61]), "run", ((V)((GtN(run_495, 0.55) ? 1D : 0D))));
if (Truthy((GetC(G("window"), "HouseWalk", ref _ic[62]) is var _t518 && !Truthy(_t518) ? _t518 : (GtN(run_495, 0.02) ? V.True : V.False)))) {
try {
Invoke(GetC(G("window"), "HouseWalk", ref _ic[66]), "step", GetC(c_490, "key", ref _ic[63]), GetC(Q_491, "ws", ref _ic[64]), GetC(c_490, "E", ref _ic[65]), ((V)(Min(1D, (ToNum(run_495) * 1.3)))), dt_496, ((V)((0.7 + (ToNum(run_495) * 1.6)))), spin_497);
} catch (System.Exception _ex519) {
V e_520 = default;
e_520 = Caught(_ex519);

}
}
sd_502 = ((2D * ToNum(w_493)) - 1D);
y_503 = Add(Add(Call(lerp_20, V.Undef, GetC(QL_492, "yaw0", ref _ic[67]), GetC(Q_491, "yaw0", ref _ic[68]), w_493), yaw0_498), ((V)(((ToNum(GetC(p_494, "yaw", ref _ic[69])) * ToNum(GetC(Q_491, "side", ref _ic[70]))) * sd_502))));
InvokeC(c_490, "yaw", ref _ic[71], Add(y_503, ((V)((((GtN(y_503, 180D) ? 360D : 0D) - ToNum(y_503)) * (1D - ToNum(amt_500)))))));
return ((V)((ToNum(Add(GetC(Q_491, "rot0", ref _ic[72]), ((V)((ToNum(GetC(p_494, "rot", ref _ic[73])) * ToNum(GetC(Q_491, "side", ref _ic[74]))))))) * sd_502)));
return default;
}, 11, "poseCreature", false);
{ V _t521 = ctx_40;
if (_t521.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t521));
{ V _t522 = Get(_t521, "bg");
bg_41 = _t522; }
{ V _t523 = Get(_t521, "fg");
fg_42 = _t523; }
{ V _t524 = Get(_t521, "W");
W_43 = _t524; }
{ V _t525 = Get(_t521, "H");
H_44 = _t525; } }
P_45 = InvokeC(YG_16, "cam", ref _ic[75], ((V)(2D)), ((V)(2.32)), ((V)(14D)), ((V)(262D)));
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
SM_57 = GetC(YG_16, "SM", ref _ic[76]);
eo_58 = Fn((V _arrowThis532, int _argc526, V u_482, V _a529, V _a530, V _a531, V[] _rest527) => {
return ((V)((1D - ((1D - ToNum(u_482)) * (1D - ToNum(u_482))))));
}, 1, "", true);
stage_59 = GetC(GetC(ctx_40, "crl", ref _ic[77]), "parentNode", ref _ic[78]);
PAN0_60 = 0D;
PANK_61 = 0D;
KP_62 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(TY_51)), ((V)(ZP_54))).Get(2);
PXM_63 = 1D;
RB_64 = 0.15;
RP_65 = 0.14;
ASSIST_66 = 0.12;
OXM_67 = 1D;
XCM_68 = 0.95;
KO_69 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(TY_51)), ((V)(ZO_55))).Get(2);
SWT_70 = 0.28;
PTB_71 = 2000D;
PTE_72 = 2400D;
CRY_73 = ((V)("cry"));
fingerToPx_74 = Fn((V _arrowThis540, int _argc533, V x_539, V _a536, V _a537, V _a538, V[] _rest534) => {
return Call(cl_19, V.Undef, ((V)((((ToNum(x_539) - (ToNum(W_43) / 2D)) - PAN0_60) / (ToNum(KP_62) - PANK_61)))), ((V)((-PXM_63))), ((V)(PXM_63)));
}, 1, "", true);
svgL_75 = Fn((V _arrowThis547, int _argc541, V _a543, V _a544, V _a545, V _a546, V[] _rest542) => {
V e_548 = default;
e_548 = InvokeC(G("document"), "createElementNS", ref _ic[79], ((V)("http://www.w3.org/2000/svg")), ((V)("svg")));
InvokeC(e_548, "setAttribute", ref _ic[80], ((V)("viewBox")), ((V)(JsStrBuf.Begin().S("0 0 ").V(W_43).S(" ").V(H_44).End())));
InvokeC(e_548, "setAttribute", ref _ic[81], ((V)("class")), ((V)("yg-layer")));
InvokeC(e_548, "setAttribute", ref _ic[82], ((V)("preserveAspectRatio")), ((V)("none")));
Set(GetC(e_548, "style", ref _ic[83]), "overflow", ((V)("visible")));
return e_548;
return default;
}, 0, "", true);
scene_76 = Call(svgL_75, V.Undef);
InvokeC(stage_59, "insertBefore", ref _ic[84], scene_76, bg_41);
oppL_77 = Call(D_18, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-layer yg-crl"))).V);
tbl_78 = Call(svgL_75, V.Undef);
InvokeC(stage_59, "insertBefore", ref _ic[86], oppL_77, GetC(ctx_40, "crl", ref _ic[85]));
InvokeC(stage_59, "insertBefore", ref _ic[88], tbl_78, GetC(ctx_40, "crl", ref _ic[87]));
quad_79 = Fn((V _arrowThis558, int _argc549, V pts_555, V a_556, V p_557, V _a554, V[] _rest550) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(NewObj(1).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_555, "map", ref _ic[89], Fn((V _arrowThis566, int _argc559, V q_565, V _a562, V _a563, V _a564, V[] _rest560) => {
Tup s_567 = default;
s_567 = CallT(P_45, V.Undef, GetIdx(q_565, 0D), GetIdx(q_565, 1D), GetIdx(q_565, 2D));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_567.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_567.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[90], ((V)("L")))).S("Z").End()))).V, a_556), p_557);
}, 3, "", true);
line_80 = Fn((V _arrowThis577, int _argc568, V pts_574, V a_575, V p_576, V _a573, V[] _rest569) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_574, "map", ref _ic[91], Fn((V _arrowThis585, int _argc578, V q_584, V _a581, V _a582, V _a583, V[] _rest579) => {
Tup s_586 = default;
s_586 = CallT(P_45, V.Undef, GetIdx(q_584, 0D), GetIdx(q_584, 1D), GetIdx(q_584, 2D));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_586.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_586.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[92], ((V)("L")))).End()))).Put("fill", ((V)("none"))).V, a_575), p_576);
}, 3, "", true);
Call(drawScene_81, V.Undef, scene_76);
{
V g0_587 = default;
V ln_588 = default;
g0_587 = Call(P_45, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(((Z0_48 + Z1_49) / 2D))));
InvokeC(Arr(Arr(((V)(((-TW_47) + 0.08))), ((V)((Z1_49 - 0.15)))), Arr(((V)((TW_47 - 0.08))), ((V)((Z1_49 - 0.15))))), "forEach", ref _ic[93], Fn((V _arrowThis600, int _argc589, V _a591, V _a592, V _a593, V _a594, V[] _rest590) => {
Tup a_601 = default;
Tup b2_602 = default;
Tup w_603 = default;
V x_597 = default;
V z_599 = default;
{ V _t595 = ListOf(_a591);
{ V _t596 = GetIdx(_t595, 0D);
x_597 = _t596; }
{ V _t598 = GetIdx(_t595, 1D);
z_599 = _t598; }
}
a_601 = CallT(P_45, V.Undef, x_597, ((V)(0.05)), z_599);
b2_602 = CallT(P_45, V.Undef, x_597, ((V)((TY_51 - 0.03))), z_599);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_601.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_601.Get(1))).S("L").V(Call(r2_21, V.Undef, b2_602.Get(0))).S(" ").V(Call(r2_21, V.Undef, b2_602.Get(1))).End()))).Put("stroke", ((V)("#2a2a34"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.045 * ToNum(a_601.Get(2))))))).Put("stroke-linecap", ((V)("round"))).V, tbl_78);
w_603 = CallT(P_45, V.Undef, x_597, ((V)(0.03)), z_599);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, w_603.Get(0))).Put("cy", Call(r2_21, V.Undef, w_603.Get(1))).Put("r", Call(r2_21, V.Undef, ((V)((0.04 * ToNum(w_603.Get(2))))))).Put("fill", ((V)("#1a1a22"))).V, tbl_78);
return default;
}, 1, "", true));
Call(line_80, V.Undef, Arr(Arr(((V)(((-TW_47) + 0.08))), ((V)(0.3)), ((V)((Z1_49 - 0.15)))), Arr(((V)((TW_47 - 0.08))), ((V)(0.3)), ((V)((Z1_49 - 0.15))))), NewObj(2).Put("stroke", ((V)("#2a2a34"))).Put("stroke-width", ((V)(2D))).V, tbl_78);
Call(quad_79, V.Undef, Arr(Arr(((V)((-TW_47))), ((V)((TY_51 - 0.045))), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)((TY_51 - 0.045))), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z0_48))), Arr(((V)((-TW_47))), ((V)(TY_51)), ((V)(Z0_48)))), NewObj(1).Put("fill", ((V)("#1d4a86"))).V, tbl_78);
Call(quad_79, V.Undef, Arr(Arr(((V)(TW_47)), ((V)((TY_51 - 0.045))), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)((TY_51 - 0.045))), ((V)(Z1_49))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z1_49))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z0_48)))), NewObj(1).Put("fill", ((V)("#1a4278"))).V, tbl_78);
Call(quad_79, V.Undef, Arr(Arr(((V)((-TW_47))), ((V)(TY_51)), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z1_49))), Arr(((V)((-TW_47))), ((V)(TY_51)), ((V)(Z1_49)))), NewObj(1).Put("fill", ((V)("#2d6cc0"))).V, tbl_78);
ln_588 = Fn((V _arrowThis613, int _argc604, V a_610, V b2_611, V w_612, V _a609, V[] _rest605) => {
Tup p_614 = default;
Tup q_615 = default;
p_614 = CallT(P_45, V.Undef, GetIdx(a_610, 0D), ((V)((TY_51 + 0.001))), GetIdx(a_610, 1D));
q_615 = CallT(P_45, V.Undef, GetIdx(b2_611, 0D), ((V)((TY_51 + 0.001))), GetIdx(b2_611, 1D));
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, p_614.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_614.Get(1))).S("L").V(Call(r2_21, V.Undef, q_615.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_615.Get(1))).End()))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", w_612).Put("opacity", ((V)(0.92))).V, tbl_78);
return default;
}, 3, "", true);
Call(ln_588, V.Undef, Arr(((V)(((-TW_47) + 0.015))), ((V)(Z0_48))), Arr(((V)(((-TW_47) + 0.015))), ((V)(Z1_49))), ((V)(2.4)));
Call(ln_588, V.Undef, Arr(((V)((TW_47 - 0.015))), ((V)(Z0_48))), Arr(((V)((TW_47 - 0.015))), ((V)(Z1_49))), ((V)(2.4)));
Call(ln_588, V.Undef, Arr(((V)((-TW_47))), ((V)((Z0_48 + 0.01)))), Arr(((V)(TW_47)), ((V)((Z0_48 + 0.01)))), ((V)(2.4)));
Call(ln_588, V.Undef, Arr(((V)((-TW_47))), ((V)((Z1_49 - 0.01)))), Arr(((V)(TW_47)), ((V)((Z1_49 - 0.01)))), ((V)(1.6)));
Call(ln_588, V.Undef, Arr(((V)(0D)), ((V)(Z0_48))), Arr(((V)(0D)), ((V)(Z1_49))), ((V)(1.2)));
Call(quad_79, V.Undef, Arr(Arr(((V)(((-TW_47) + 0.1))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.15)))), Arr(((V)((-0.05))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.15)))), Arr(((V)((-0.25))), ((V)((TY_51 + 0.001))), ((V)((Z1_49 - 0.2)))), Arr(((V)(((-TW_47) + 0.1))), ((V)((TY_51 + 0.001))), ((V)((Z1_49 - 0.2))))), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.07))).V, tbl_78);
Call(quad_79, V.Undef, Arr(Arr(((V)(0.15)), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.2)))), Arr(((V)((TW_47 - 0.05))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.2)))), Arr(((V)((TW_47 - 0.05))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.6)))), Arr(((V)(0.3)), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.6))))), NewObj(2).Put("fill", ((V)("#fff4d0"))).Put("opacity", ((V)(0.08))).V, tbl_78);
}
ballFarSh_82 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)("#10203a"))).Put("opacity", ((V)(0.3))).V, tbl_78);
ballFar_83 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_78);
netG_84 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_78);
ballNear_85 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_78);
ballBack_86 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_42);
{
V a_616 = default;
V b2_617 = default;
V c_618 = default;
V d_619 = default;
JsStrBuf m_620 = null;
a_616 = Call(P_45, V.Undef, ((V)(((-TW_47) - 0.06))), ((V)(TY_51)), ((V)(ZN_50)));
b2_617 = Call(P_45, V.Undef, ((V)((TW_47 + 0.06))), ((V)(TY_51)), ((V)(ZN_50)));
c_618 = Call(P_45, V.Undef, ((V)((TW_47 + 0.06))), ((V)((TY_51 + NH_52))), ((V)(ZN_50)));
d_619 = Call(P_45, V.Undef, ((V)(((-TW_47) - 0.06))), ((V)((TY_51 + NH_52))), ((V)(ZN_50)));
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_616, b2_617, c_618, d_619), "map", ref _ic[94], Fn((V _arrowThis628, int _argc621, V s_627, V _a624, V _a625, V _a626, V[] _rest622) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetIdx(s_627, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(s_627, 1D))).End()));
}, 1, "", true)), "join", ref _ic[95], ((V)("L")))).S("Z").End()))).Put("fill", ((V)("#eef2f8"))).Put("opacity", ((V)(0.5))).V, netG_84);
m_620 = JsStrBuf.Local("");
{
double i_629 = 0;
i_629 = 0D;
while (true) {
if (!((i_629 <= 30D))) break;
double x_631 = 0;
Tup p_632 = default;
Tup q_633 = default;
x_631 = (((-TW_47) - 0.06) + ((((2D * TW_47) + 0.12) * i_629) / 30D));
p_632 = CallT(P_45, V.Undef, ((V)(x_631)), ((V)(TY_51)), ((V)(ZN_50)));
q_633 = CallT(P_45, V.Undef, ((V)(x_631)), ((V)((TY_51 + NH_52))), ((V)(ZN_50)));
m_620.S("M").V(Call(r2_21, V.Undef, p_632.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_632.Get(1))).S("L").V(Call(r2_21, V.Undef, q_633.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_633.Get(1)));
i_629++;
}
}
{
double j_634 = 0;
j_634 = 1D;
while (true) {
if (!((j_634 < 4D))) break;
double y_636 = 0;
Tup p_637 = default;
Tup q_638 = default;
y_636 = (TY_51 + ((NH_52 * j_634) / 4D));
p_637 = CallT(P_45, V.Undef, ((V)(((-TW_47) - 0.06))), ((V)(y_636)), ((V)(ZN_50)));
q_638 = CallT(P_45, V.Undef, ((V)((TW_47 + 0.06))), ((V)(y_636)), ((V)(ZN_50)));
m_620.S("M").V(Call(r2_21, V.Undef, p_637.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_637.Get(1))).S("L").V(Call(r2_21, V.Undef, q_638.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_638.Get(1)));
j_634++;
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(m_620.Str))).Put("stroke", ((V)("#3a3a44"))).Put("stroke-width", ((V)(0.6))).Put("opacity", ((V)(0.6))).V, netG_84);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetIdx(d_619, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(d_619, 1D))).S("L").V(Call(r2_21, V.Undef, GetIdx(c_618, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(c_618, 1D))).End()))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(3D))).V, netG_84);
InvokeC(Arr(a_616, b2_617), "forEach", ref _ic[96], Fn((V _arrowThis647, int _argc639, V s_645, V i_646, V _a643, V _a644, V[] _rest640) => {
V t_648 = default;
t_648 = GetK(Arr(d_619, c_618), i_646);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetIdx(s_645, 0D))).S(" ").V(Call(r2_21, V.Undef, Add(GetIdx(s_645, 1D), ((V)(3D))))).S("L").V(Call(r2_21, V.Undef, GetIdx(t_648, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(t_648, 1D))).End()))).Put("stroke", ((V)("#3a3a44"))).Put("stroke-width", ((V)(3D))).V, netG_84);
return default;
}, 2, "", true));
}
ballSh_87 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)("#10203a"))).Put("opacity", ((V)(0.3))).V, ballNear_85);
ball_88 = Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("r", ((V)(5D))).Put("fill", ((V)("#ffffff"))).Put("stroke", ((V)("#e6dccb"))).Put("stroke-width", ((V)(0.8))).V);
trail_89 = Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(4D))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.35))).V);
PADDLE_90 = Fn((V _arrowThis657, int _argc649, V col_655, V edge_656, V _a653, V _a654, V[] _rest650) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-0.75\" y=\"0.2\" width=\"1.5\" height=\"4.6\" rx=\"0.6\" fill=\"#c98a52\" stroke=\"#6b4426\" stroke-width=\"0.35\"/><rect x=\"-0.75\" y=\"1.7\" width=\"1.5\" height=\"0.9\" fill=\"#8a5a2c\" opacity=\"0.6\"/>").S("<ellipse cx=\"0\" cy=\"-3.2\" rx=\"3.7\" ry=\"4\" fill=\"").V(col_655).S("\" stroke=\"").V(edge_656).S("\" stroke-width=\"0.5\"/><ellipse cx=\"-1.1\" cy=\"-4.5\" rx=\"1.3\" ry=\"0.8\" fill=\"#ffffff\" opacity=\"0.3\"/>").End()));
}, 2, "", true);
ok_91 = InvokeC(ctx_40, "opponent", ref _ic[97]);
okName_92 = InvokeC(ctx_40, "nameOf", ref _ic[98], ok_91);
opp_93 = InvokeC(YG_16, "creature", ref _ic[99], oppL_77, ok_91, NewObj(1).Put("yaw", ((V)(0D))).V);
me_94 = InvokeC(ctx_40, "creature", ref _ic[101], GetC(ctx_40, "playerKey", ref _ic[100]), NewObj(1).Put("yaw", ((V)(150D))).V);
MESZ_95 = 140D;
OPSZ_96 = 82D;
ME_97 = NewObj(13).Put("paw", ((V)("pawL"))).Put("arm", ((V)("armL"))).Put("side", ((V)(1D))).Put("ws", NewObj(0).V).Put("off", Arr(((V)(26D)), ((V)((-36D))))).Put("offN", ((V)(0D))).Put("rot", ((V)(50D))).Put("rot0", ((V)(50D))).Put("grip", ((V)(2.5))).Put("pk", ((V)((-0.05)))).Put("yaw0", ((V)(150D))).Put("pad", Call(PADDLE_90, V.Undef, ((V)("#e8483c")), ((V)("#7a1c18")))).Put("k", ((V)(2.9))).V;
OP_98 = NewObj(11).Put("paw", ((V)("pawR"))).Put("arm", ((V)("armR"))).Put("side", ((V)((-1D)))).Put("ws", NewObj(0).V).Put("off", Arr(((V)(24D)), ((V)((-38D))))).Put("offN", ((V)(0D))).Put("rot", ((V)(20D))).Put("rot0", ((V)(20D))).Put("yaw0", ((V)(8D))).Put("pad", Call(PADDLE_90, V.Undef, ((V)("#2f6fe0")), ((V)("#14306e")))).Put("k", ((V)(2.3))).V;
MEFX_99 = ((ToNum(GetC(ME_97, "k", ref _ic[102])) * ToNum(Add(GetC(ME_97, "grip", ref _ic[103]), ((V)(3.2))))) * FdLibm.Sin(((ToNum(Add(GetC(ME_97, "rot0", ref _ic[104]), ((V)(10D)))) * System.Math.PI) / 180D)));
MEL_100 = Object_assign(NewObj(0).V, ME_97, NewObj(6).Put("paw", ((V)("pawR"))).Put("arm", ((V)("armR"))).Put("side", ((V)((-1D)))).Put("off", Arr(((V)((-ToNum(GetIdx(GetC(ME_97, "off", ref _ic[105]), 0D))))), GetIdx(GetC(ME_97, "off", ref _ic[106]), 1D))).Put("rot0", ((V)((-ToNum(GetC(ME_97, "rot0", ref _ic[107])))))).Put("yaw0", ((V)((360D - ToNum(GetC(ME_97, "yaw0", ref _ic[108])))))).V);
OPL_101 = Object_assign(NewObj(0).V, OP_98, NewObj(6).Put("paw", ((V)("pawL"))).Put("arm", ((V)("armL"))).Put("side", ((V)(1D))).Put("off", Arr(((V)((-ToNum(GetIdx(GetC(OP_98, "off", ref _ic[109]), 0D))))), GetIdx(GetC(OP_98, "off", ref _ic[110]), 1D))).Put("rot0", ((V)((-ToNum(GetC(OP_98, "rot0", ref _ic[111])))))).Put("yaw0", ((V)((-ToNum(GetC(OP_98, "yaw0", ref _ic[112])))))).V);
meU_102 = ((V)(1D));
meUT_103 = 1D;
opU_104 = ((V)(1D));
opUT_105 = 1D;
wMe_106 = ((V)(1D));
wOp_107 = ((V)(1D));
rMe_108 = GetC(ME_97, "rot0", ref _ic[113]);
rOp_109 = GetC(OP_98, "rot0", ref _ic[114]);
opSide_110 = 0D;
ptWin_111 = (true ? V.True : V.False);
ptIdle_112 = 1D;
dMe_113 = Fn((V _arrowThis665, int _argc658, V s_664, V _a661, V _a662, V _a663, V[] _rest659) => {
return ((V)(((((System.Math.Abs(ToNum(GetIdx(GetC((GtN(s_664, 0D) ? ME_97 : MEL_100), "off", ref _ic[115]), 0D))) + MEFX_99) * MESZ_95) / 100D) / ToNum(KP_62))));
}, 1, "", true);
dOp_114 = Fn((V _arrowThis673, int _argc666, V s_672, V _a669, V _a670, V _a671, V[] _rest667) => {
return ((V)((((System.Math.Abs(ToNum(GetIdx(GetC((GtN(s_672, 0D) ? OP_98 : OPL_101), "off", ref _ic[116]), 0D))) * OPSZ_96) / 100D) / ToNum(KO_69))));
}, 1, "", true);
faceMe_115 = Fn((V _arrowThis680, int _argc674, V _a676, V _a677, V _a678, V _a679, V[] _rest675) => {
return Add(((V)(px_125)), Call(lerp_20, V.Undef, ((V)((-ToNum(Call(dMe_113, V.Undef, ((V)((-1D)))))))), Call(dMe_113, V.Undef, ((V)(1D))), wMe_106));
}, 0, "", true);
faceOp_116 = Fn((V _arrowThis687, int _argc681, V _a683, V _a684, V _a685, V _a686, V[] _rest682) => {
return Add(ox_128, Call(lerp_20, V.Undef, ((V)((-ToNum(Call(dOp_114, V.Undef, ((V)((-1D)))))))), Call(dOp_114, V.Undef, ((V)(1D))), wOp_107));
}, 0, "", true);
ptDone_117 = Fn((V _arrowThis694, int _argc688, V _a690, V _a691, V _a692, V _a693, V[] _rest689) => {
return ((GeN(GetIdx(pts_132, 0D), 7D) || GeN(GetIdx(pts_132, 1D), 7D)) ? V.True : V.False);
}, 0, "", true);
stillNow_118 = Fn((V _arrowThis702, int _argc695, V t_701, V _a698, V _a699, V _a700, V[] _rest696) => {
return ((string.Equals(phase_137.Str, "done") ? V.True : V.False) is var _t705 && Truthy(_t705) ? _t705 : ((string.Equals(phase_137.Str, "point") ? V.True : V.False) is var _t704 && !Truthy(_t704) ? _t704 : ((((ToNum(t_701) - ToNum(ph0_138)) < PTB_71) ? V.True : V.False) is var _t703 && Truthy(_t703) ? _t703 : Call(ptDone_117, V.Undef))));
}, 1, "", true);
reactF_119 = Fn((V _arrowThis713, int _argc706, V t_712, V _a709, V _a710, V _a711, V[] _rest707) => {
return (string.Equals(phase_137.Str, "done") ? ((V)(1D)) : (!string.Equals(phase_137.Str, "point") ? ((V)(0D)) : (Truthy(((((ToNum(t_712) - ToNum(ph0_138)) < PTB_71) ? V.True : V.False) is var _t714 && Truthy(_t714) ? _t714 : Call(ptDone_117, V.Undef))) ? Call(SM_57, V.Undef, ((V)(((ToNum(t_712) - ToNum(ph0_138)) / 350D)))) : ((V)((1D - ToNum(Call(SM_57, V.Undef, ((V)((((ToNum(t_712) - ToNum(ph0_138)) - PTB_71) / 400D)))))))))));
}, 1, "", true);
hopY_120 = Fn((V _arrowThis723, int _argc715, V mine_721, V sz_722, V _a719, V _a720, V[] _rest716) => {
double rt_724 = 0;
double i_725 = 0;
double u_726 = 0;
if ((!((string.Equals(phase_137.Str, "point") || string.Equals(phase_137.Str, "done"))) || !SEq(mine_721, ptWin_111))) {
return ((V)(0D));
}
rt_724 = ((ToNum(tNow_139) - ToNum(ph0_138)) - 240D);
i_725 = System.Math.Floor((rt_724 / 660D));
if (((rt_724 < 0D) || (i_725 > 2D))) {
return ((V)(0D));
}
u_726 = ((rt_724 - (i_725 * 660D)) / 400D);
return ((V)(((u_726 < 1D) ? ((((ToNum(sz_722) * 0.2) * 4D) * u_726) * (1D - u_726)) : 0D)));
return default;
}, 2, "", true);
reachMe_121 = Fn((V _arrowThis735, int _argc727, V x_733, V m_734, V _a731, V _a732, V[] _rest728) => {
V r_736 = default;
r_736 = Fn((V _arrowThis744, int _argc737, V s_743, V _a740, V _a741, V _a742, V[] _rest738) => {
double u_745 = 0;
u_745 = ((ToNum(x_733) - px_125) * ToNum(s_743));
return (((u_745 > ((-RB_64) - ToNum((m_734 is var _t746 && Truthy(_t746) ? _t746 : ((V)(0D)))))) && Lt(((V)(u_745)), Add(Add(Call(dMe_113, V.Undef, s_743), ((V)(RP_65))), (m_734 is var _t747 && Truthy(_t747) ? _t747 : ((V)(0D)))))) ? V.True : V.False);
return default;
}, 1, "", true);
return (Call(r_736, V.Undef, ((V)((GeN(wMe_106, 0.5) ? 1D : (-1D))))) is var _t748 && Truthy(_t748) ? _t748 : Call(r_736, V.Undef, ((V)(meUT_103))));
return default;
}, 2, "", true);
InvokeC(Arr(Arr(me_94, ME_97), Arr(opp_93, OP_98)), "forEach", ref _ic[131], Fn((V _arrowThis760, int _argc749, V _a751, V _a752, V _a753, V _a754, V[] _rest750) => {
V I_761 = default;
V c_757 = default;
V Q_759 = default;
{ V _t755 = ListOf(_a751);
{ V _t756 = GetIdx(_t755, 0D);
c_757 = _t756; }
{ V _t758 = GetIdx(_t755, 1D);
Q_759 = _t758; }
}
I_761 = GetC(c_757, "I", ref _ic[117]);
if (!(Truthy(I_761))) {
return default;
}
Set(I_761, "propArm", GetC(Q_759, "arm", ref _ic[118]));
if (!GetC(Q_759, "pk", ref _ic[119]).IsNullish) {
Set(I_761, "propK", GetC(Q_759, "pk", ref _ic[120]));
}
Set(I_761, "propFn", Fn((V _arrowThis769, int _argc762, V I2_768, V _a765, V _a766, V _a767, V[] _rest763) => {
V m_770 = default;
V A_771 = default;
V B2_772 = default;
V w_773 = default;
m_770 = (SEq(c_757, me_94) ? V.True : V.False);
A_771 = (GetC(I2_768, "W", ref _ic[121]) is var _t774 && !Truthy(_t774) ? _t774 : GetK(GetC(I2_768, "W", ref _ic[122]), GetC((Truthy(m_770) ? MEL_100 : OPL_101), "paw", ref _ic[123])));
B2_772 = (GetC(I2_768, "W", ref _ic[124]) is var _t775 && !Truthy(_t775) ? _t775 : GetK(GetC(I2_768, "W", ref _ic[125]), GetC((Truthy(m_770) ? ME_97 : OP_98), "paw", ref _ic[126])));
w_773 = (Truthy(m_770) ? wMe_106 : wOp_107);
return ((V)((Truthy((A_771 is var _t776 && !Truthy(_t776) ? _t776 : B2_772)) ? JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(r2_21, V.Undef, Call(lerp_20, V.Undef, GetIdx(A_771, 0D), GetIdx(B2_772, 0D), w_773))).S(" ").V(Call(r2_21, V.Undef, Call(lerp_20, V.Undef, GetIdx(A_771, 1D), GetIdx(B2_772, 1D), w_773))).S(") rotate(").V(Call(r2_21, V.Undef, (Truthy(m_770) ? rMe_108 : rOp_109))).S(") scale(").V(GetC(Q_759, "k", ref _ic[127])).S(")").S((Truthy(GetC(Q_759, "grip", ref _ic[129])) ? JsStrBuf.Begin().S(" translate(0 ").N((-ToNum(GetC(Q_759, "grip", ref _ic[128])))).S(")").End() : "")).S("\">").V(GetC(Q_759, "pad", ref _ic[130])).S("</g>").End() : "")));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
learn_122 = Fn((V _arrowThis785, int _argc777, V c_783, V Q_784, V _a781, V _a782, V[] _rest778) => {
V p_786 = default;
V o_787 = default;
p_786 = ((GetC(c_783, "I", ref _ic[132]) is var _t788 && !Truthy(_t788) ? _t788 : GetC(GetC(c_783, "I", ref _ic[133]), "W", ref _ic[134])) is var _t789 && !Truthy(_t789) ? _t789 : GetK(GetC(GetC(c_783, "I", ref _ic[135]), "W", ref _ic[136]), GetC(Q_784, "paw", ref _ic[137])));
if (!(Truthy(p_786))) {
return default;
}
o_787 = Arr(((V)((ToNum(GetIdx(p_786, 0D)) - 50D))), ((V)((ToNum(GetIdx(p_786, 1D)) - 93D))));
Set(Q_784, "off", (Truthy(GetC(Q_784, "offN", ref _ic[140])) ? Arr(Call(lerp_20, V.Undef, GetIdx(GetC(Q_784, "off", ref _ic[138]), 0D), GetIdx(o_787, 0D), ((V)(0.5))), Call(lerp_20, V.Undef, GetIdx(GetC(Q_784, "off", ref _ic[139]), 1D), GetIdx(o_787, 1D), ((V)(0.5)))) : o_787));
IncM(Q_784, "offN", 1D, false);
return default;
}, 2, "", true);
scoreTx_123 = Call(D_18, V.Undef, ((V)("div")), NewObj(2).Put("cls", ((V)("yg-pill"))).Put("style", ((V)("position:absolute;left:50%;top:12.5%;transform:translateX(-50%);font-size:14px;padding:6px 12px;white-space:nowrap;"))).V, InvokeC(stage_59, "querySelector", ref _ic[141], ((V)(".yg-hud"))));
myHitAt_124 = ((V)((-9D)));
px_125 = 0D;
pxT_126 = ((V)(0D));
pv_127 = 0D;
ox_128 = ((V)(0D));
oxT_129 = ((V)(0D));
ov_130 = 0D;
b_131 = V.Null;
pts_132 = Arr(((V)(0D)), ((V)(0D)));
rally_133 = 0D;
best_134 = 0D;
serve_135 = ((V)(0D));
serveN_136 = 0D;
phase_137 = new JsStrBuf("serve");
ph0_138 = ((V)(0D));
tNow_139 = ((V)(0D));
swingP_140 = ((V)((-9D)));
swingO_141 = ((V)((-9D)));
lastHit_142 = ((V)(0D));
skill_143 = ((V)(0.55));
trailPts_144 = Arr();
dustAt_145 = 0D;
pvPrev_146 = 0D;
say_147 = Fn((V _arrowThis796, int _argc790, V _a792, V _a793, V _a794, V _a795, V[] _rest791) => {
Set(scoreTx_123, "textContent", ((V)(JsStrBuf.Begin().S("You ").V(GetIdx(pts_132, 0D)).S(" \u2013 ").V(GetIdx(pts_132, 1D)).S(" ").V(okName_92).End())));
InvokeC(ctx_40, "timer", ref _ic[142], ((V)("")));
return default;
}, 0, "", true);
api_155 = NewObj(10).Put("oppKey", ok_91).Put("start", Fn((V _self797, int _argc798, V _a800, V _a801, V _a802, V _a803, V[] _rest799) => {
if (_self797.IsNullish) _self797 = GlobalV;
Set(api_155, "_done", (false ? V.True : V.False));
pts_132 = Arr(((V)(0D)), ((V)(0D)));
rally_133 = 0D;
best_134 = 0D;
serveN_136 = 0D;
InvokeC(ctx_40, "setScore", ref _ic[143], ((V)(0D)));
Call(say_147, V.Undef);
Call(newBall_148, V.Undef, ((V)(0D)));
InvokeC(me_94, "play", ref _ic[144], ((V)("idle")));
InvokeC(opp_93, "play", ref _ic[145], ((V)("idle")));
return default;
}, 0, "start", false)).Put("down", Fn((V _self804, int _argc805, V p_811, V _a808, V _a809, V _a810, V[] _rest806) => {
if (_self804.IsNullish) _self804 = GlobalV;
pxT_126 = Call(fingerToPx_74, V.Undef, GetC(p_811, "x", ref _ic[146]));
if (((string.Equals(phase_137.Str, "serve") && SEqN(serve_135, 0D)) && ((ToNum(tNow_139) - ToNum(ph0_138)) > 300D))) {
phase_137.Set("play");
InvokeC(ctx_40, "hint", ref _ic[147], ((V)("")));
Set(b_131, "x", Call(faceMe_115, V.Undef));
Call(hitByMe_150, V.Undef, ((V)(1D)));
}
return default;
}, 1, "down", false)).Put("move", Fn((V _self812, int _argc813, V p_819, V _a816, V _a817, V _a818, V[] _rest814) => {
if (_self812.IsNullish) _self812 = GlobalV;
pxT_126 = Call(fingerToPx_74, V.Undef, GetC(p_819, "x", ref _ic[148]));
return default;
}, 1, "move", false)).Put("key", Fn((V _self820, int _argc821, V k_827, V dn_828, V _a825, V _a826, V[] _rest822) => {
if (_self820.IsNullish) _self820 = GlobalV;
if (!(Truthy(dn_828))) {
return default;
}
if (SEqS(k_827, "ArrowLeft")) {
pxT_126 = Call(cl_19, V.Undef, ((V)((ToNum(pxT_126) - 0.15))), ((V)((-PXM_63))), ((V)(PXM_63)));
return (true ? V.True : V.False);
}
if (SEqS(k_827, "ArrowRight")) {
pxT_126 = Call(cl_19, V.Undef, Add(pxT_126, ((V)(0.15))), ((V)((-PXM_63))), ((V)(PXM_63)));
return (true ? V.True : V.False);
}
if ((SEqS(k_827, " ") || SEqS(k_827, "ArrowUp"))) {
InvokeC(api_155, "down", ref _ic[149], NewObj(1).Put("x", ((V)((((ToNum(W_43) / 2D) + PAN0_60) + (px_125 * (ToNum(KP_62) - PANK_61)))))).V);
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis835, int _argc829, V _a831, V _a832, V _a833, V _a834, V[] _rest830) => {
return NewObj(13).Put("phase", ((V)(phase_137.Str))).Put("pts", InvokeC(pts_132, "slice", ref _ic[150])).Put("rally", ((V)(rally_133))).Put("best", ((V)(best_134))).Put("b", (b_131 is var _t844 && !Truthy(_t844) ? _t844 : InvokeC(Arr(GetC(b_131, "x", ref _ic[152]), GetC(b_131, "y", ref _ic[153]), GetC(b_131, "z", ref _ic[154])), "map", ref _ic[155], Fn((V _arrowThis843, int _argc836, V v_842, V _a839, V _a840, V _a841, V[] _rest837) => {
return ((V)(ToNum(InvokeC(v_842, "toFixed", ref _ic[151], ((V)(2D))))));
}, 1, "", true)))).Put("px", ((V)(ToNum(InvokeC(((V)(px_125)), "toFixed", ref _ic[156], ((V)(2D))))))).Put("off", InvokeC(GetC((GeN(wMe_106, 0.5) ? ME_97 : MEL_100), "off", ref _ic[158]), "map", ref _ic[159], Fn((V _arrowThis852, int _argc845, V v_851, V _a848, V _a849, V _a850, V[] _rest846) => {
return ((V)(ToNum(InvokeC(v_851, "toFixed", ref _ic[157], ((V)(1D))))));
}, 1, "", true))).Put("offO", InvokeC(GetC((GeN(wOp_107, 0.5) ? OP_98 : OPL_101), "off", ref _ic[161]), "map", ref _ic[162], Fn((V _arrowThis860, int _argc853, V v_859, V _a856, V _a857, V _a858, V[] _rest854) => {
return ((V)(ToNum(InvokeC(v_859, "toFixed", ref _ic[160], ((V)(1D))))));
}, 1, "", true))).Put("hand", ((V)((GeN(wMe_106, 0.5) ? "right" : "left")))).Put("handO", ((V)((GeN(wOp_107, 0.5) ? "right" : "left")))).Put("u", ((V)(ToNum(InvokeC(meU_102, "toFixed", ref _ic[163], ((V)(2D))))))).Put("uO", ((V)(ToNum(InvokeC(opU_104, "toFixed", ref _ic[164], ((V)(2D))))))).Put("ox", ((V)(ToNum(InvokeC(ox_128, "toFixed", ref _ic[165], ((V)(2D))))))).V;
}, 0, "_state", true)).Put("_aimAt", Fn((V _arrowThis867, int _argc861, V _a863, V _a864, V _a865, V _a866, V[] _rest862) => {
if (Truthy((b_131 is var _t868 && !Truthy(_t868) ? _t868 : (LtN(GetC(b_131, "vz", ref _ic[166]), 0D) ? V.True : V.False)))) {
double tz_869 = 0;
tz_869 = ((ZP_54 - ToNum(GetC(b_131, "z", ref _ic[167]))) / ToNum(GetC(b_131, "vz", ref _ic[168])));
pxT_126 = Call(cl_19, V.Undef, Add(GetC(b_131, "x", ref _ic[169]), ((V)((ToNum(GetC(b_131, "vx", ref _ic[170])) * tz_869)))), ((V)((-PXM_63))), ((V)(PXM_63)));
}
return default;
}, 0, "_aimAt", true)).Put("celebrate", Fn((V _self870, int _argc871, V st_877, V _a874, V _a875, V _a876, V[] _rest872) => {
if (_self870.IsNullish) _self870 = GlobalV;
Set(api_155, "_done", (true ? V.True : V.False));
InvokeC(me_94, "pose", ref _ic[171], NewObj(1).Put("armL", ((V)(60D))).V);
InvokeC(me_94, "yaw", ref _ic[172], ((V)(0D)));
InvokeC(me_94, "play", ref _ic[173], ((V)((GeN(st_877, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self878, int _argc879, V dt_885, V t_886, V _a883, V _a884, V[] _rest880) => {
double px0_887 = 0;
V tgt_888 = default;
double sp_889 = 0;
V ox0_890 = default;
V windMe_891 = default;
V windOp_892 = default;
V runMe_893 = default;
V runOp_894 = default;
V fc_895 = default;
if (_self878.IsNullish) _self878 = GlobalV;
tNow_139 = t_886;
px0_887 = px_125;
tgt_888 = pxT_126;
if (Truthy((((b_131 is var _t896 && !Truthy(_t896) ? _t896 : (string.Equals(phase_137.Str, "play") ? V.True : V.False)) is var _t897 && !Truthy(_t897) ? _t897 : (LtN(GetC(b_131, "vz", ref _ic[174]), 0D) ? V.True : V.False)) is var _t898 && !Truthy(_t898) ? _t898 : (GtN(GetC(b_131, "z", ref _ic[175]), ZP_54) ? V.True : V.False)))) {
double tz_899 = 0;
V gx_900 = default;
double s_901 = 0;
tz_899 = ((ZP_54 - ToNum(GetC(b_131, "z", ref _ic[176]))) / ToNum(GetC(b_131, "vz", ref _ic[177])));
gx_900 = Add(GetC(b_131, "x", ref _ic[178]), ((V)((ToNum(GetC(b_131, "vx", ref _ic[179])) * tz_899))));
s_901 = ((System.Math.Abs((ToNum(gx_900) - ToNum(pxT_126))) > 0.04) ? Sign((ToNum(gx_900) - ToNum(pxT_126))) : meUT_103);
tgt_888 = Call(cl_19, V.Undef, Add(pxT_126, Call(cl_19, V.Undef, ((V)(((ToNum(gx_900) - (s_901 * ToNum(Call(dMe_113, V.Undef, ((V)(s_901)))))) - ToNum(pxT_126)))), ((V)((-ASSIST_66))), ((V)(ASSIST_66)))), ((V)((-PXM_63))), ((V)(PXM_63)));
}
if (!(Truthy(Call(stillNow_118, V.Undef, t_886)))) {
px_125 = (px_125 + ((ToNum(tgt_888) - px_125) * (1D - FdLibm.Exp(((-ToNum(dt_885)) * 12D)))));
}
pv_127 = ((px_125 - px0_887) / Max(ToNum(dt_885), 0.001));
if (Truthy((((b_131 is var _t902 && !Truthy(_t902) ? _t902 : (string.Equals(phase_137.Str, "serve") ? V.True : V.False)) is var _t903 && !Truthy(_t903) ? _t903 : (SEqN(serve_135, 1D) ? V.True : V.False)) is var _t904 && !Truthy(_t904) ? _t904 : (((ToNum(t_886) - ToNum(ph0_138)) > 900D) ? V.True : V.False)))) {
phase_137.Set("play");
Call(hitByOpp_151, V.Undef);
}
if (Truthy(((b_131 is var _t905 && !Truthy(_t905) ? _t905 : (string.Equals(phase_137.Str, "serve") ? V.True : V.False)) is var _t906 && !Truthy(_t906) ? _t906 : (SEqN(serve_135, 0D) ? V.True : V.False)))) {
Set(b_131, "x", Call(faceMe_115, V.Undef));
Set(b_131, "y", ((V)(((TY_51 + 0.3) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_886) - ToNum(ph0_138)) / 260D))) * 0.15)))));
Set(b_131, "z", ((V)((ZP_54 + 0.02))));
}
if (Truthy((b_131 is var _t907 && !Truthy(_t907) ? _t907 : ((string.Equals(phase_137.Str, "play") || string.Equals(phase_137.Str, "point")) ? V.True : V.False)))) {
double n_908 = 0;
n_908 = 4D;
{
double i_909 = 0;
i_909 = 0D;
while (true) {
if (!((i_909 < n_908))) break;
double h_911 = 0;
V pz_912 = default;
h_911 = (ToNum(dt_885) / n_908);
pz_912 = GetC(b_131, "z", ref _ic[180]);
OpSet(b_131, "vy", 1, ((V)((G_46 * h_911))));
OpSet(b_131, "x", 0, ((V)((ToNum(GetC(b_131, "vx", ref _ic[181])) * h_911))));
OpSet(b_131, "y", 0, ((V)((ToNum(GetC(b_131, "vy", ref _ic[182])) * h_911))));
OpSet(b_131, "z", 0, ((V)((ToNum(GetC(b_131, "vz", ref _ic[183])) * h_911))));
if (((((LeN(GetC(b_131, "y", ref _ic[184]), (TY_51 + BR_53)) && LtN(GetC(b_131, "vy", ref _ic[185]), 0D)) && (System.Math.Abs(ToNum(GetC(b_131, "x", ref _ic[186]))) <= TW_47)) && GeN(GetC(b_131, "z", ref _ic[187]), Z0_48)) && LeN(GetC(b_131, "z", ref _ic[188]), Z1_49))) {
double hs_913 = 0;
Set(b_131, "y", ((V)((TY_51 + BR_53))));
Set(b_131, "vy", ((V)(((-ToNum(GetC(b_131, "vy", ref _ic[189]))) * 0.82))));
IncM(b_131, "bounces", 1D, false);
InvokeC(SFX_23, "tap", ref _ic[190]);
hs_913 = (LtN(GetC(b_131, "z", ref _ic[191]), ZN_50) ? 0D : 1D);
if (string.Equals(phase_137.Str, "play")) {
if (SEqN(lastHit_142, hs_913)) {
Call(point_152, V.Undef, (SEqN(lastHit_142, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_142, 1D) ? "Fault!" : "Fault"))));
} else {
if (GeN(GetC(b_131, "bounces", ref _ic[192]), 2D)) {
Call(point_152, V.Undef, ((hs_913 == 1D) ? V.True : V.False), ((hs_913 == 1D) ? ((V)("Point!")) : V.Null));
}
}
}
}
if ((((string.Equals(phase_137.Str, "play") && (((ToNum(pz_912) - ZN_50) * (ToNum(GetC(b_131, "z", ref _ic[193])) - ZN_50)) <= 0D)) && LtN(GetC(b_131, "y", ref _ic[194]), ((TY_51 + NH_52) + BR_53))) && (System.Math.Abs(ToNum(GetC(b_131, "x", ref _ic[195]))) < (TW_47 + 0.06)))) {
Set(b_131, "vz", ((V)(((-ToNum(GetC(b_131, "vz", ref _ic[196]))) * 0.15))));
OpSet(b_131, "vx", 2, ((V)(0.3)));
InvokeC(SFX_23, "thud", ref _ic[197]);
Call(point_152, V.Undef, (SEqN(lastHit_142, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_142, 1D) ? "Net!" : "Into the net"))));
}
if (LtN(GetC(b_131, "y", ref _ic[198]), BR_53)) {
if ((string.Equals(phase_137.Str, "play") && SEqN(GetC(b_131, "bounces", ref _ic[199]), 0D))) {
Call(point_152, V.Undef, (SEqN(lastHit_142, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_142, 1D) ? "Out!" : "Out"))));
}
Set(b_131, "y", ((V)(BR_53)));
Set(b_131, "vy", ((V)(((-ToNum(GetC(b_131, "vy", ref _ic[200]))) * 0.5))));
OpSet(b_131, "vx", 2, ((V)(0.7)));
OpSet(b_131, "vz", 2, ((V)(0.7)));
}
if (string.Equals(phase_137.Str, "play")) {
if (((LtN(GetC(b_131, "vz", ref _ic[201]), 0D) && GeN(pz_912, ZP_54)) && LtN(GetC(b_131, "z", ref _ic[202]), ZP_54))) {
if (SEqN(GetC(b_131, "bounces", ref _ic[203]), 0D)) {
Call(point_152, V.Undef, (true ? V.True : V.False), ((V)("Out!")));
} else {
if (Truthy(((LtN(GetC(b_131, "y", ref _ic[204]), (TY_51 + 0.75)) ? V.True : V.False) is var _t914 && !Truthy(_t914) ? _t914 : Call(reachMe_121, V.Undef, GetC(b_131, "x", ref _ic[205]))))) {
Call(hitByMe_150, V.Undef);
}
}
}
if (LtN(GetC(b_131, "z", ref _ic[206]), (ZP_54 - 0.35))) {
Call(point_152, V.Undef, (false ? V.True : V.False), V.Null);
}
if (((GtN(GetC(b_131, "vz", ref _ic[207]), 0D) && LeN(pz_912, ZO_55)) && GtN(GetC(b_131, "z", ref _ic[208]), ZO_55))) {
if (SEqN(GetC(b_131, "bounces", ref _ic[209]), 0D)) {
Call(point_152, V.Undef, (false ? V.True : V.False), ((V)("Out")));
} else {
if (LtN(GetC(b_131, "y", ref _ic[210]), (TY_51 + 0.75))) {
double dx_915 = 0;
V pMiss_916 = default;
dx_915 = System.Math.Abs((ToNum(GetC(b_131, "x", ref _ic[211])) - ToNum(Call(faceOp_116, V.Undef))));
pMiss_916 = Call(cl_19, V.Undef, ((V)((((0.01 + (rally_133 * 0.002)) + ((dx_915 / 0.13) * 0.15)) - ((ToNum(skill_143) - 0.5) * 0.08)))), ((V)(0.01)), ((V)(0.4)));
if (((dx_915 < 0.13) && Gt(InvokeC(G("Math"), "random", ref _ic[212]), pMiss_916))) {
Call(hitByOpp_151, V.Undef);
} else {
if ((dx_915 < 0.2)) {
swingO_141 = tNow_139;
}
}
}
}
}
if (GtN(GetC(b_131, "z", ref _ic[213]), (ZO_55 + 0.4))) {
Call(point_152, V.Undef, (true ? V.True : V.False), ((V)("Point!")));
}
}
i_909++;
}
}
}
if ((((string.Equals(phase_137.Str, "point") && !(NumTruthy(ptIdle_112))) && ((ToNum(t_886) - ToNum(ph0_138)) >= PTB_71)) && !(Truthy(Call(ptDone_117, V.Undef))))) {
ptIdle_112 = 1D;
InvokeC(me_94, "play", ref _ic[214], ((V)("idle")));
InvokeC(opp_93, "play", ref _ic[215], ((V)("idle")));
}
if ((string.Equals(phase_137.Str, "point") && ((ToNum(t_886) - ToNum(ph0_138)) > PTE_72))) {
if ((GeN(GetIdx(pts_132, 0D), 7D) || GeN(GetIdx(pts_132, 1D), 7D))) {
V won_917 = default;
phase_137.Set("done");
won_917 = (Gt(GetIdx(pts_132, 0D), GetIdx(pts_132, 1D)) ? V.True : V.False);
if (Truthy(won_917)) {
Invoke(ctx_40, "add", ((V)((50D + (best_134 * 5D)))), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.46))), ((V)(JsStrBuf.Begin().S("You win! +").N((50D + (best_134 * 5D))).End())), ((V)("#ffe36e")));
} else {
InvokeC(ctx_40, "add", ref _ic[216], ((V)((best_134 * 5D))));
}
InvokeC(ctx_40, "finish", ref _ic[217], NewObj(3).Put("title", ((V)((Truthy(won_917) ? "You win!" : JsStrBuf.Begin().V(okName_92).S(" wins").End())))).Put("sub", ((V)(JsStrBuf.Begin().S("You ").V(GetIdx(pts_132, 0D)).S(" \u2013 ").V(GetIdx(pts_132, 1D)).S(" \u00b7 best rally ").N(best_134).End()))).Put("delay", ((V)(900D))).V);
} else {
serveN_136++;
Call(newBall_148, V.Undef, ((V)((System.Math.Floor((serveN_136 / 2D)) % 2D))));
}
}
if (Truthy(((b_131 is var _t918 && !Truthy(_t918) ? _t918 : (string.Equals(phase_137.Str, "play") ? V.True : V.False)) is var _t919 && !Truthy(_t919) ? _t919 : (GtN(GetC(b_131, "vz", ref _ic[218]), 0D) ? V.True : V.False)))) {
if (((ToNum(t_886) - ToNum(myHitAt_124)) > ((0.2 - (ToNum(skill_143) * 0.1)) * 1000D))) {
double tz_920 = 0;
V gx_921 = default;
double err_922 = 0;
tz_920 = ((ZO_55 - ToNum(GetC(b_131, "z", ref _ic[219]))) / ToNum(GetC(b_131, "vz", ref _ic[220])));
gx_921 = Add(GetC(b_131, "x", ref _ic[221]), ((V)((ToNum(GetC(b_131, "vx", ref _ic[222])) * tz_920))));
err_922 = (((1D - ToNum(skill_143)) * 0.16) * FdLibm.Sin(((ToNum(t_886) / 300D) + rally_133)));
if ((System.Math.Abs((ToNum(gx_921) - ToNum(ox_128))) > 0.04)) {
opSide_110 = Sign((ToNum(gx_921) - ToNum(ox_128)));
} else {
if (!(NumTruthy(opSide_110))) {
opSide_110 = opUT_105;
}
}
oxT_129 = Call(cl_19, V.Undef, ((V)(((ToNum(gx_921) - (opSide_110 * ToNum(Call(dOp_114, V.Undef, ((V)(opSide_110)))))) + err_922))), ((V)((-OXM_67))), ((V)(OXM_67)));
}
} else {
if ((!string.Equals(phase_137.Str, "serve") || SEqN(serve_135, 0D))) {
oxT_129 = Call(lerp_20, V.Undef, oxT_129, ((V)(0D)), ((V)((1D - FdLibm.Exp(((-ToNum(dt_885)) * 2D))))));
}
}
sp_889 = (Truthy(Call(stillNow_118, V.Undef, t_886)) ? 0D : (0.7 + (ToNum(skill_143) * 0.7)));
ox0_890 = ox_128;
ox_128 = Add(ox_128, Call(cl_19, V.Undef, ((V)((ToNum(oxT_129) - ToNum(ox_128)))), ((V)(((-sp_889) * ToNum(dt_885)))), ((V)((sp_889 * ToNum(dt_885))))));
if ((string.Equals(phase_137.Str, "serve") && SEqN(serve_135, 1D))) {
ox_128 = Call(lerp_20, V.Undef, ox_128, ((V)(0D)), ((V)(0.1)));
Set(b_131, "x", Call(faceOp_116, V.Undef));
Set(b_131, "y", ((V)(((TY_51 + 0.28) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_886) - ToNum(ph0_138)) / 240D))) * 0.12)))));
Set(b_131, "z", ((V)((ZO_55 - 0.02))));
}
ov_130 = ((ToNum(ox_128) - ToNum(ox0_890)) / Max(ToNum(dt_885), 0.001));
windMe_891 = (Truthy((((b_131 is var _t923 && !Truthy(_t923) ? _t923 : (string.Equals(phase_137.Str, "play") ? V.True : V.False)) is var _t924 && !Truthy(_t924) ? _t924 : (LtN(GetC(b_131, "vz", ref _ic[225]), 0D) ? V.True : V.False)) is var _t925 && !Truthy(_t925) ? _t925 : (GtN(GetC(b_131, "z", ref _ic[226]), ZP_54) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ToNum(GetC(b_131, "z", ref _ic[223])) - ZP_54) / (-ToNum(GetC(b_131, "vz", ref _ic[224])))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
windOp_892 = (Truthy((((b_131 is var _t926 && !Truthy(_t926) ? _t926 : (string.Equals(phase_137.Str, "play") ? V.True : V.False)) is var _t927 && !Truthy(_t927) ? _t927 : (GtN(GetC(b_131, "vz", ref _ic[229]), 0D) ? V.True : V.False)) is var _t928 && !Truthy(_t928) ? _t928 : (LtN(GetC(b_131, "z", ref _ic[230]), ZO_55) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ZO_55 - ToNum(GetC(b_131, "z", ref _ic[227]))) / ToNum(GetC(b_131, "vz", ref _ic[228]))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
runMe_893 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(pv_127) / 1.6))), ((V)(0D)), ((V)(1D)));
runOp_894 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(ov_130) / 1.4))), ((V)(0D)), ((V)(1D)));
if (Truthy(((((b_131 is var _t929 && !Truthy(_t929) ? _t929 : (string.Equals(phase_137.Str, "play") ? V.True : V.False)) is var _t930 && !Truthy(_t930) ? _t930 : (LtN(GetC(b_131, "vz", ref _ic[231]), 0D) ? V.True : V.False)) is var _t931 && !Truthy(_t931) ? _t931 : (GtN(GetC(b_131, "z", ref _ic[232]), ZP_54) ? V.True : V.False)) is var _t932 && !Truthy(_t932) ? _t932 : (((ToNum(t_886) - ToNum(swingP_140)) > 600D) ? V.True : V.False)))) {
double tz_933 = 0;
V gx_934 = default;
tz_933 = ((ToNum(GetC(b_131, "z", ref _ic[233])) - ZP_54) / (-ToNum(GetC(b_131, "vz", ref _ic[234]))));
gx_934 = Add(GetC(b_131, "x", ref _ic[235]), ((V)((ToNum(GetC(b_131, "vx", ref _ic[236])) * tz_933))));
if (Truthy((((tz_933 < 0.075) ? V.True : V.False) is var _t935 && !Truthy(_t935) ? _t935 : Call(reachMe_121, V.Undef, gx_934, ((V)(0.08)))))) {
swingP_140 = ((V)((ToNum(Add(t_886, ((V)((tz_933 * 1000D))))) - 60D)));
}
}
if (Truthy(((((b_131 is var _t936 && !Truthy(_t936) ? _t936 : (string.Equals(phase_137.Str, "play") ? V.True : V.False)) is var _t937 && !Truthy(_t937) ? _t937 : (GtN(GetC(b_131, "vz", ref _ic[237]), 0D) ? V.True : V.False)) is var _t938 && !Truthy(_t938) ? _t938 : (LtN(GetC(b_131, "z", ref _ic[238]), ZO_55) ? V.True : V.False)) is var _t939 && !Truthy(_t939) ? _t939 : (((ToNum(t_886) - ToNum(swingO_141)) > 600D) ? V.True : V.False)))) {
double tz_940 = 0;
V gx_941 = default;
tz_940 = ((ZO_55 - ToNum(GetC(b_131, "z", ref _ic[239]))) / ToNum(GetC(b_131, "vz", ref _ic[240])));
gx_941 = Add(GetC(b_131, "x", ref _ic[241]), ((V)((ToNum(GetC(b_131, "vx", ref _ic[242])) * tz_940))));
if (((tz_940 < 0.075) && (System.Math.Abs((ToNum(gx_941) - ToNum(Call(faceOp_116, V.Undef)))) < 0.2))) {
swingO_141 = ((V)((ToNum(Add(t_886, ((V)((tz_940 * 1000D))))) - 60D)));
}
}
fc_895 = Call(reactF_119, V.Undef, t_886);
{
V swM_942 = default;
V swO_943 = default;
double st_944 = 0;
swM_942 = ((((ToNum(t_886) - ToNum(swingP_140)) > (-60D)) && ((ToNum(t_886) - ToNum(swingP_140)) < 450D)) ? V.True : V.False);
swO_943 = ((((ToNum(t_886) - ToNum(swingO_141)) > (-60D)) && ((ToNum(t_886) - ToNum(swingO_141)) < 450D)) ? V.True : V.False);
if ((!(Truthy(swM_942)) && !(Truthy(GetC(api_155, "_done", ref _ic[243]))))) {
double s_945 = 0;
s_945 = 0D;
if (Truthy((((b_131 is var _t946 && !Truthy(_t946) ? _t946 : (string.Equals(phase_137.Str, "play") ? V.True : V.False)) is var _t947 && !Truthy(_t947) ? _t947 : (LtN(GetC(b_131, "vz", ref _ic[244]), 0D) ? V.True : V.False)) is var _t948 && !Truthy(_t948) ? _t948 : (GtN(GetC(b_131, "z", ref _ic[245]), ZP_54) ? V.True : V.False)))) {
double tz_949 = 0;
V gx_950 = default;
tz_949 = ((ZP_54 - ToNum(GetC(b_131, "z", ref _ic[246]))) / ToNum(GetC(b_131, "vz", ref _ic[247])));
gx_950 = Add(GetC(b_131, "x", ref _ic[248]), ((V)((ToNum(GetC(b_131, "vx", ref _ic[249])) * tz_949))));
if (((tz_949 < 0.45) && (System.Math.Abs((ToNum(gx_950) - px_125)) > 0.04))) {
s_945 = Sign((ToNum(gx_950) - px_125));
}
}
if ((!(NumTruthy(s_945)) && (System.Math.Abs(pv_127) > 0.3))) {
s_945 = Sign(pv_127);
}
if (NumTruthy(s_945)) {
meUT_103 = s_945;
}
}
if (!(Truthy(swO_943))) {
double s_951 = 0;
s_951 = (Truthy(((b_131 is var _t952 && !Truthy(_t952) ? _t952 : (string.Equals(phase_137.Str, "play") ? V.True : V.False)) is var _t953 && !Truthy(_t953) ? _t953 : (GtN(GetC(b_131, "vz", ref _ic[250]), 0D) ? V.True : V.False))) ? opSide_110 : 0D);
if ((!(NumTruthy(s_951)) && (System.Math.Abs(ov_130) > 0.3))) {
s_951 = Sign(ov_130);
}
if (NumTruthy(s_951)) {
opUT_105 = s_951;
}
}
st_944 = ((2D * ToNum(dt_885)) / SWT_70);
meU_102 = Add(meU_102, Call(cl_19, V.Undef, ((V)((meUT_103 - ToNum(meU_102)))), ((V)((-st_944))), ((V)(st_944))));
opU_104 = Add(opU_104, Call(cl_19, V.Undef, ((V)((opUT_105 - ToNum(opU_104)))), ((V)((-st_944))), ((V)(st_944))));
wMe_106 = Call(SM_57, V.Undef, ((V)((ToNum(Add(meU_102, ((V)(1D)))) / 2D))));
wOp_107 = Call(SM_57, V.Undef, ((V)((ToNum(Add(opU_104, ((V)(1D)))) / 2D))));
if (Truthy(GetC(me_94, "I", ref _ic[251]))) {
Set(GetC(me_94, "I", ref _ic[253]), "propArm", GetC((GeN(wMe_106, 0.5) ? ME_97 : MEL_100), "arm", ref _ic[252]));
Set(GetC(me_94, "I", ref _ic[255]), "propK", (GtN(fc_895, 0.5) ? ((V)((-999D))) : GetC(ME_97, "pk", ref _ic[254])));
}
if (Truthy(GetC(opp_93, "I", ref _ic[256]))) {
Set(GetC(opp_93, "I", ref _ic[258]), "propArm", GetC((GeN(wOp_107, 0.5) ? OP_98 : OPL_101), "arm", ref _ic[257]));
Set(GetC(opp_93, "I", ref _ic[259]), "propK", (GtN(fc_895, 0.5) ? ((V)((-999D))) : V.Null));
}
}
if (!(Truthy(GetC(api_155, "_done", ref _ic[260])))) {
rMe_108 = Call(poseCreature_154, V.Undef, me_94, ME_97, MEL_100, wMe_106, Call(swingPose_153, V.Undef, windMe_891, ((V)((ToNum(t_886) - ToNum(swingP_140))))), runMe_893, dt_885, ((V)(180D)), Call(cl_19, V.Undef, ((V)((pv_127 * 6D))), ((V)((-14D))), ((V)(14D))), NewObj(2).Put("tilt", Call(cl_19, V.Undef, ((V)((pv_127 * 5D))), ((V)((-7D))), ((V)(7D)))).Put("smile", ((V)((string.Equals(phase_137.Str, "point") ? 0D : 0.2)))).V, ((V)((1D - ToNum(fc_895)))));
}
rOp_109 = Call(poseCreature_154, V.Undef, opp_93, OP_98, OPL_101, wOp_107, Call(swingPose_153, V.Undef, windOp_892, ((V)((ToNum(t_886) - ToNum(swingO_141))))), runOp_894, dt_885, ((V)(0D)), Call(cl_19, V.Undef, ((V)(((-ov_130) * 6D))), ((V)((-16D))), ((V)(16D))), NewObj(1).Put("tilt", Call(cl_19, V.Undef, ((V)(((-ov_130) * 5D))), ((V)((-7D))), ((V)(7D)))).V, ((V)((1D - ToNum(fc_895)))));
pvPrev_146 = pv_127;
{
V mq_954 = default;
V oq_955 = default;
mq_954 = ((SEqN(meU_102, 1D) && !(Truthy(fc_895))) ? ME_97 : ((SEqN(meU_102, (-1D)) && !(Truthy(fc_895))) ? MEL_100 : V.Null));
oq_955 = ((SEqN(opU_104, 1D) && !(Truthy(fc_895))) ? OP_98 : ((SEqN(opU_104, (-1D)) && !(Truthy(fc_895))) ? OPL_101 : V.Null));
if (Truthy((((((mq_954 is var _t956 && !Truthy(_t956) ? _t956 : (GtN(t_886, 600D) ? V.True : V.False)) is var _t957 && !Truthy(_t957) ? _t957 : (LtN(GetC(mq_954, "offN", ref _ic[261]), 6D) ? V.True : V.False)) is var _t958 && !Truthy(_t958) ? _t958 : (LtN(windMe_891, 0.05) ? V.True : V.False)) is var _t959 && !Truthy(_t959) ? _t959 : (((ToNum(t_886) - ToNum(swingP_140)) > 700D) ? V.True : V.False)) is var _t960 && !Truthy(_t960) ? _t960 : (LtN(runMe_893, 0.05) ? V.True : V.False)))) {
Call(learn_122, V.Undef, me_94, mq_954);
}
if (Truthy((((((oq_955 is var _t961 && !Truthy(_t961) ? _t961 : (GtN(t_886, 600D) ? V.True : V.False)) is var _t962 && !Truthy(_t962) ? _t962 : (LtN(GetC(oq_955, "offN", ref _ic[262]), 6D) ? V.True : V.False)) is var _t963 && !Truthy(_t963) ? _t963 : (LtN(windOp_892, 0.05) ? V.True : V.False)) is var _t964 && !Truthy(_t964) ? _t964 : (((ToNum(t_886) - ToNum(swingO_141)) > 700D) ? V.True : V.False)) is var _t965 && !Truthy(_t965) ? _t965 : (LtN(runOp_894, 0.05) ? V.True : V.False)))) {
Call(learn_122, V.Undef, opp_93, oq_955);
}
}
{
Tup g_966 = default;
double k_967 = 0;
g_966 = CallT(P_45, V.Undef, ((V)(px_125)), ((V)((TY_51 + 0.11))), ((V)(ZP_54)));
k_967 = (MESZ_95 / 100D);
InvokeC(me_94, "set", ref _ic[265], g_966.Get(0), ((V)(((ToNum(g_966.Get(1)) - (ToNum(Call(lerp_20, V.Undef, GetIdx(GetC(MEL_100, "off", ref _ic[263]), 1D), GetIdx(GetC(ME_97, "off", ref _ic[264]), 1D), wMe_106)) * k_967)) - ToNum(Call(hopY_120, V.Undef, (true ? V.True : V.False), ((V)(MESZ_95))))))), ((V)(MESZ_95)));
}
{
Tup g_968 = default;
double k_969 = 0;
g_968 = CallT(P_45, V.Undef, ox_128, ((V)((TY_51 + 0.12))), ((V)(ZO_55)));
k_969 = (OPSZ_96 / 100D);
InvokeC(opp_93, "set", ref _ic[268], g_968.Get(0), ((V)(((ToNum(g_968.Get(1)) - (ToNum(Call(lerp_20, V.Undef, GetIdx(GetC(OPL_101, "off", ref _ic[266]), 1D), GetIdx(GetC(OP_98, "off", ref _ic[267]), 1D), wOp_107)) * k_969)) - ToNum(Call(hopY_120, V.Undef, (false ? V.True : V.False), ((V)(OPSZ_96))))))), ((V)(OPSZ_96)));
}
{
double pan_970 = 0;
V tr_971 = default;
pan_970 = (PAN0_60 - (px_125 * PANK_61));
tr_971 = ((V)(JsStrBuf.Begin().S("translateX(").V(Call(r2_21, V.Undef, ((V)(((pan_970 / ToNum(W_43)) * 100D))))).S("%)").End()));
InvokeC(Arr(scene_76, bg_41, oppL_77, tbl_78, GetC(ctx_40, "crl", ref _ic[272]), fg_42), "forEach", ref _ic[273], Fn((V _arrowThis979, int _argc972, V e_978, V _a975, V _a976, V _a977, V[] _rest973) => {
if (!SEq(GetC(GetC(e_978, "style", ref _ic[269]), "transform", ref _ic[270]), tr_971)) {
Set(GetC(e_978, "style", ref _ic[271]), "transform", tr_971);
}
return default;
}, 1, "", true));
}
if (Truthy(b_131)) {
Tup s_980 = default;
double r_981 = 0;
V lay_982 = default;
V onT_983 = default;
double gy_984 = 0;
Tup g0_985 = default;
V hk_986 = default;
s_980 = CallT(P_45, V.Undef, GetC(b_131, "x", ref _ic[274]), GetC(b_131, "y", ref _ic[275]), GetC(b_131, "z", ref _ic[276]));
r_981 = Max(3.4, ((BR_53 * ToNum(s_980.Get(2))) * 1.4));
InvokeC(ball_88, "setAttribute", ref _ic[277], ((V)("cx")), Call(r2_21, V.Undef, s_980.Get(0)));
InvokeC(ball_88, "setAttribute", ref _ic[278], ((V)("cy")), Call(r2_21, V.Undef, s_980.Get(1)));
InvokeC(ball_88, "setAttribute", ref _ic[279], ((V)("r")), Call(r2_21, V.Undef, ((V)(r_981))));
lay_982 = (GtN(GetC(b_131, "z", ref _ic[281]), ZN_50) ? ballFar_83 : (GtN(GetC(b_131, "z", ref _ic[280]), 0.2) ? ballNear_85 : ballBack_86));
if (!SEq(GetC(ball_88, "parentNode", ref _ic[282]), lay_982)) {
InvokeC(lay_982, "appendChild", ref _ic[283], trail_89);
InvokeC(lay_982, "appendChild", ref _ic[284], ball_88);
}
if (!SEq(GetC(ballSh_87, "parentNode", ref _ic[285]), (GtN(GetC(b_131, "z", ref _ic[286]), ZN_50) ? tbl_78 : ballNear_85))) {
if (GtN(GetC(b_131, "z", ref _ic[287]), ZN_50)) {
InvokeC(tbl_78, "insertBefore", ref _ic[288], ballSh_87, ballFar_83);
} else {
InvokeC(ballNear_85, "insertBefore", ref _ic[290], ballSh_87, GetC(ballNear_85, "firstChild", ref _ic[289]));
}
}
onT_983 = ((((System.Math.Abs(ToNum(GetC(b_131, "x", ref _ic[291]))) <= TW_47) && GeN(GetC(b_131, "z", ref _ic[292]), Z0_48)) && LeN(GetC(b_131, "z", ref _ic[293]), Z1_49)) ? V.True : V.False);
gy_984 = (Truthy(onT_983) ? TY_51 : 0D);
g0_985 = CallT(P_45, V.Undef, GetC(b_131, "x", ref _ic[294]), ((V)(gy_984)), GetC(b_131, "z", ref _ic[295]));
hk_986 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(b_131, "y", ref _ic[296])) - gy_984) / 1D)))), ((V)(0.2)), ((V)(1D)));
InvokeC(ballSh_87, "setAttribute", ref _ic[297], ((V)("cx")), Call(r2_21, V.Undef, g0_985.Get(0)));
InvokeC(ballSh_87, "setAttribute", ref _ic[298], ((V)("cy")), Call(r2_21, V.Undef, g0_985.Get(1)));
InvokeC(ballSh_87, "setAttribute", ref _ic[299], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((r_981 * 1.2) * ToNum(hk_986))))));
InvokeC(ballSh_87, "setAttribute", ref _ic[300], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((r_981 * 0.5) * ToNum(hk_986))))));
InvokeC(ballSh_87, "setAttribute", ref _ic[301], ((V)("opacity")), Call(r2_21, V.Undef, ((V)((0.35 * ToNum(hk_986))))));
InvokeC(trailPts_144, "push", ref _ic[302], Arr(s_980.Get(0), s_980.Get(1)));
if (GtN(GetC(trailPts_144, "length", ref _ic[303]), 6D)) {
InvokeC(trailPts_144, "shift", ref _ic[304]);
}
InvokeC(trail_89, "setAttribute", ref _ic[307], ((V)("d")), ((V)((string.Equals(phase_137.Str, "play") ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(trailPts_144, "map", ref _ic[305], Fn((V _arrowThis994, int _argc987, V q_993, V _a990, V _a991, V _a992, V[] _rest988) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetIdx(q_993, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(q_993, 1D))).End()));
}, 1, "", true)), "join", ref _ic[306], ((V)("L")))).End() : ""))));
}
return default;
}, 2, "update", false)).Put("destroy", Fn((V _self995, int _argc996, V _a998, V _a999, V _a1000, V _a1001, V[] _rest997) => {
if (_self995.IsNullish) _self995 = GlobalV;
InvokeC(Arr(bg_41, GetC(ctx_40, "crl", ref _ic[309]), fg_42), "forEach", ref _ic[310], Fn((V _arrowThis1009, int _argc1002, V e_1008, V _a1005, V _a1006, V _a1007, V[] _rest1003) => {
Set(GetC(e_1008, "style", ref _ic[308]), "transform", ((V)("")));
return default;
}, 1, "", true));
InvokeC(Arr(me_94, opp_93), "forEach", ref _ic[315], Fn((V _arrowThis1017, int _argc1010, V c_1016, V _a1013, V _a1014, V _a1015, V[] _rest1011) => {
if (Truthy(GetC(c_1016, "I", ref _ic[311]))) {
Set(GetC(c_1016, "I", ref _ic[312]), "propFn", V.Null);
Set(GetC(c_1016, "I", ref _ic[313]), "propArm", V.Null);
Set(GetC(c_1016, "I", ref _ic[314]), "propK", V.Null);
}
return default;
}, 1, "", true));
InvokeC(opp_93, "destroy", ref _ic[316]);
InvokeC(oppL_77, "remove", ref _ic[317]);
InvokeC(tbl_78, "remove", ref _ic[318]);
InvokeC(scene_76, "remove", ref _ic[319]);
return default;
}, 0, "destroy", false)).V;
InvokeC(ballFarSh_82, "remove", ref _ic[320]);
Call(newBall_148, V.Undef, ((V)(0D)));
Call(say_147, V.Undef);
return api_155;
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
