// yg-pong.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_pong_js
    {

        // eo (yg-pong.js:35), called directly
        static double H472(double u_473) { return (1D - ((1D - u_473) * (1D - u_473))); }
        static readonly IC[] _ic = new IC[316];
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
InvokeC(YG_16, "add", ref _ic[315], NewObj(11).Put("id", ((V)("pong"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Ping-Pong"))).Put("item", ((V)("Ping-Pong Table"))).Put("color", ((V)("#2f9e6f"))).Put("icon", ICON_24).Put("stars", Arr(((V)(100D)), ((V)(160D)), ((V)(220D)))).Put("coinK", ((V)(0.25))).Put("hint", ((V)("Slide left and right to move \u00b7 first to 7"))).Put("how", Arr(((V)("Slide your finger left and right: your creature runs to the ball and swings by itself.")), ((V)("Hit it on the paddle's edge (or while running) to angle your shot.")), ((V)("First to 7 wins. Long rallies score extra!")))).Put("make", Fn((V _self33, int _argc34, V ctx_40, V _a37, V _a38, V _a39, V[] _rest35) => {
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
V fingerToPx_71 = default;
V svgL_72 = default;
V scene_73 = default;
V oppL_74 = default;
V tbl_75 = default;
V quad_76 = default;
V line_77 = default;
V drawScene_78 = default;
V ballFarSh_79 = default;
V ballFar_80 = default;
V netG_81 = default;
V ballNear_82 = default;
V ballBack_83 = default;
V ballSh_84 = default;
V ball_85 = default;
V trail_86 = default;
V PADDLE_87 = default;
V ok_88 = default;
V okName_89 = default;
V opp_90 = default;
V me_91 = default;
double MESZ_92 = 0;
double OPSZ_93 = 0;
V ME_94 = default;
V OP_95 = default;
double MEFX_96 = 0;
V MEL_97 = default;
V OPL_98 = default;
V meU_99 = default;
double meUT_100 = 0;
V opU_101 = default;
double opUT_102 = 0;
V wMe_103 = default;
V wOp_104 = default;
V rMe_105 = default;
V rOp_106 = default;
double opSide_107 = 0;
V dMe_108 = default;
V dOp_109 = default;
V faceMe_110 = default;
V faceOp_111 = default;
V reachMe_112 = default;
V learn_113 = default;
V scoreTx_114 = default;
V myHitAt_115 = default;
double px_116 = 0;
V pxT_117 = default;
double pv_118 = 0;
V ox_119 = default;
V oxT_120 = default;
double ov_121 = 0;
V b_122 = default;
V pts_123 = default;
double rally_124 = 0;
double best_125 = 0;
V serve_126 = default;
double serveN_127 = 0;
JsStrBuf phase_128 = null;
V ph0_129 = default;
V tNow_130 = default;
V swingP_131 = default;
V swingO_132 = default;
V lastHit_133 = default;
V skill_134 = default;
V trailPts_135 = default;
double dustAt_136 = 0;
double pvPrev_137 = 0;
V say_138 = default;
V newBall_139 = default;
V send_140 = default;
V hitByMe_141 = default;
V hitByOpp_142 = default;
V point_143 = default;
V swingPose_144 = default;
V poseCreature_145 = default;
V api_146 = default;
if (_self33.IsNullish) _self33 = GlobalV;
drawScene_78 = Fn((V _self147, int _argc148, V sv_154, V _a151, V _a152, V _a153, V[] _rest149) => {
V k0_155 = default;
V gp_156 = default;
double FT_157 = 0;
V far_158 = default;
V tree_159 = default;
if (_self147.IsNullish) _self147 = GlobalV;
k0_155 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_56))).Get(2);
gp_156 = Fn((V _arrowThis168, int _argc160, V x_166, V z_167, V _a164, V _a165, V[] _rest161) => {
return Call(P_45, V.Undef, x_166, ((V)(0D)), z_167);
}, 2, "", true);
Set(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_154), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"ppSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62b4f0\"/><stop offset=\"0.7\" stop-color=\"#aedcfa\"/><stop offset=\"1\" stop-color=\"#e2f4ff\"/></linearGradient>").S("<radialGradient id=\"ppSunG\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"ppLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8fcf62\"/><stop offset=\"1\" stop-color=\"#4f9a3c\"/></linearGradient>").S("<linearGradient id=\"ppFence\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c98f58\"/><stop offset=\"1\" stop-color=\"#a8703e\"/></linearGradient>").S("<linearGradient id=\"ppStone\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#d8d0c2\"/><stop offset=\"1\" stop-color=\"#bdb3a2\"/></linearGradient>").S("<radialGradient id=\"ppSun\" cx=\"88%\" cy=\"6%\" r=\"90%\"><stop offset=\"0\" stop-color=\"#fff4c8\" stop-opacity=\"0.4\"/><stop offset=\"1\" stop-color=\"#fff4c8\" stop-opacity=\"0\"/></radialGradient>").S("<filter id=\"ppGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.7\" numOctaves=\"3\" seed=\"8\"/><feColorMatrix values=\"0 0 0 0 0.3  0 0 0 0 0.28  0 0 0 0 0.25  0 0 0 0.5 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").End())));
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-160D)))).Put("y", ((V)((-20D)))).Put("width", Add(W_43, ((V)(320D)))).Put("height", ((V)(380D))).Put("fill", ((V)("url(#ppSky)"))).V, sv_154);
FT_157 = (ToNum(CallT(P_45, V.Undef, ((V)(0D)), ((V)(1.45)), ((V)(GZ_56))).Get(1)) - 142D);
far_158 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)(FT_157)))).S(")").End()))).V, sv_154);
InvokeC(Arr(Arr(((V)(40D)), ((V)(96D)), ((V)(0.7))), Arr(((V)(210D)), ((V)(70D)), ((V)(0.55))), Arr(((V)(430D)), ((V)(104D)), ((V)(0.6))), Arr(((V)((-90D))), ((V)(70D)), ((V)(0.5))), Arr(((V)(620D)), ((V)(80D)), ((V)(0.6))), Arr(((V)(760D)), ((V)(60D)), ((V)(0.5)))), "forEach", ref _ic[4], Fn((V _arrowThis182, int _argc169, V _a171, V _a172, V _a173, V _a174, V[] _rest170) => {
V g_183 = default;
V x_177 = default;
V y_179 = default;
V k_181 = default;
{ V _t175 = ListOf(_a171);
{ V _t176 = GetIdx(_t175, 0D);
x_177 = _t176; }
{ V _t178 = GetIdx(_t175, 1D);
y_179 = _t178; }
{ V _t180 = GetIdx(_t175, 2D);
k_181 = _t180; }
}
g_183 = Call(S_17, V.Undef, ((V)("g")), NewObj(2).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(x_177).S(" ").V(y_179).S(") scale(").V(k_181).S(")").End()))).Put("opacity", ((V)(0.92))).V, sv_154);
InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "forEach", ref _ic[3], Fn((V _arrowThis197, int _argc184, V _a186, V _a187, V _a188, V _a189, V[] _rest185) => {
V a_192 = default;
V b2_194 = default;
V r_196 = default;
{ V _t190 = ListOf(_a186);
{ V _t191 = GetIdx(_t190, 0D);
a_192 = _t191; }
{ V _t193 = GetIdx(_t190, 1D);
b2_194 = _t193; }
{ V _t195 = GetIdx(_t190, 2D);
r_196 = _t195; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", a_192).Put("cy", b2_194).Put("r", r_196).Put("fill", ((V)("#ffffff"))).V, g_183);
}, 1, "", true));
return default;
}, 1, "", true));
{
JsStrBuf d_198 = null;
d_198 = JsStrBuf.Local("M-160 150");
{
double x_199 = 0;
x_199 = (-160D);
while (true) {
if (!(Le(((V)(x_199)), Add(W_43, ((V)(160D)))))) break;
d_198.S("Q").N((x_199 + 7D)).S(" ").N((122D - (((x_199 * 37D) + 999D) % 21D))).S(" ").N((x_199 + 14D)).S(" ").N((134D - (((x_199 * 53D) + 999D) % 11D)));
x_199 = (x_199 + 14D);
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(string.Concat(d_198.Str, "V190H-160Z")))).Put("fill", ((V)("#8fbf9a"))).Put("opacity", ((V)(0.8))).V, far_158);
}
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M-40 128L-6 104L28 128V170H-40Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.8))).V, far_158);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M370 124L404 100L438 124V170H370Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.8))).V, far_158);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M600 126L640 98L680 126V170H600Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.8))).V, far_158);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M760 128L792 106L824 128V170H760Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.75))).V, far_158);
tree_159 = Fn((V _arrowThis213, int _argc201, V x_207, V z_208, V h_209, V r_210, V[] _rest202) => {
Tup a_214 = default;
V k_215 = default;
V c1_211 = default;
V c2_212 = default;
c1_211 = (_argc201 > 4 ? _rest202[0] : V.Undef);
c2_212 = (_argc201 > 5 ? _rest202[1] : V.Undef);
a_214 = CallT(gp_156, V.Undef, x_207, z_208);
k_215 = a_214.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_214.Get(0)) - (0.12 * ToNum(k_215))))))).S(" ").V(Call(r2_21, V.Undef, a_214.Get(1))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_214.Get(0)) - (0.07 * ToNum(k_215))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_214.Get(1)) - (ToNum(h_209) * ToNum(k_215))))))).S("L").V(Call(r2_21, V.Undef, Add(a_214.Get(0), ((V)((0.07 * ToNum(k_215))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_214.Get(1)) - (ToNum(h_209) * ToNum(k_215))))))).S("L").V(Call(r2_21, V.Undef, Add(a_214.Get(0), ((V)((0.12 * ToNum(k_215))))))).S(" ").V(Call(r2_21, V.Undef, a_214.Get(1))).S("Z").End()))).Put("fill", ((V)("#7a5034"))).V, sv_154);
InvokeC(Arr(Arr(((V)((-0.7))), ((V)(((-ToNum(h_209)) - 0.1))), ((V)((ToNum(r_210) * 0.8))), c1_211), Arr(((V)(0.65)), ((V)((-ToNum(h_209)))), ((V)((ToNum(r_210) * 0.85))), c1_211), Arr(((V)(0D)), ((V)(((-ToNum(h_209)) - 0.7))), r_210, c2_212), Arr(((V)((-0.35))), ((V)(((-ToNum(h_209)) - 1.1))), ((V)((ToNum(r_210) * 0.7))), c2_212), Arr(((V)(0.4)), ((V)(((-ToNum(h_209)) - 1D))), ((V)((ToNum(r_210) * 0.66))), c2_212), Arr(((V)(0.05)), ((V)(((-ToNum(h_209)) - 0.3))), ((V)((ToNum(r_210) * 0.8))), c2_212)), "forEach", ref _ic[5], Fn((V _arrowThis231, int _argc216, V _a218, V _a219, V _a220, V _a221, V[] _rest217) => {
V dx_224 = default;
V dy_226 = default;
V rr_228 = default;
V c_230 = default;
{ V _t222 = ListOf(_a218);
{ V _t223 = GetIdx(_t222, 0D);
dx_224 = _t223; }
{ V _t225 = GetIdx(_t222, 1D);
dy_226 = _t225; }
{ V _t227 = GetIdx(_t222, 2D);
rr_228 = _t227; }
{ V _t229 = GetIdx(_t222, 3D);
c_230 = _t229; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_214.Get(0), ((V)((ToNum(dx_224) * ToNum(k_215))))))).Put("cy", Call(r2_21, V.Undef, Add(a_214.Get(1), ((V)((ToNum(dy_226) * ToNum(k_215))))))).Put("r", Call(r2_21, V.Undef, ((V)((ToNum(rr_228) * ToNum(k_215)))))).Put("fill", c_230).V, sv_154);
}, 1, "", true));
return default;
}, 6, "", true);
Call(tree_159, V.Undef, ((V)((-2.6))), ((V)((GZ_56 + 1.2))), ((V)(2.2)), ((V)(1D)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_159, V.Undef, ((V)(0.6)), ((V)((GZ_56 + 1.6))), ((V)(2.6)), ((V)(1.1)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_159, V.Undef, ((V)(3.4)), ((V)((GZ_56 + 1D))), ((V)(2D)), ((V)(0.95)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_159, V.Undef, ((V)((-4.8))), ((V)((GZ_56 + 1.4))), ((V)(2.4)), ((V)(1D)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_159, V.Undef, ((V)(5.6)), ((V)((GZ_56 + 1.4))), ((V)(2.3)), ((V)(1D)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_159, V.Undef, ((V)((-7.6))), ((V)((GZ_56 + 1.1))), ((V)(2.1)), ((V)(1D)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_159, V.Undef, ((V)(8.2)), ((V)((GZ_56 + 1.2))), ((V)(2.4)), ((V)(1.05)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(quad_76, V.Undef, Arr(Arr(((V)((-12D))), ((V)(0D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)(0D)), ((V)(GZ_56))), Arr(((V)((-12D))), ((V)(0D)), ((V)(GZ_56)))), NewObj(1).Put("fill", ((V)("url(#ppLawn)"))).V, sv_154);
{
double i_232 = 0;
i_232 = (-12D);
while (true) {
if (!((i_232 <= 12D))) break;
double x0_234 = 0;
x0_234 = (i_232 * 0.8);
Call(quad_76, V.Undef, Arr(Arr(((V)(x0_234)), ((V)(0D)), ((V)((-0.8)))), Arr(((V)((x0_234 + 0.4))), ((V)(0D)), ((V)((-0.8)))), Arr(((V)((x0_234 + 0.4))), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(x0_234)), ((V)(0D)), ((V)(GZ_56)))), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.06))).V, sv_154);
i_232++;
}
}
Call(quad_76, V.Undef, Arr(Arr(((V)((-10D))), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(10D)), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(10D)), ((V)(1.45)), ((V)(GZ_56))), Arr(((V)((-10D))), ((V)(1.45)), ((V)(GZ_56)))), NewObj(1).Put("fill", ((V)("url(#ppFence)"))).V, sv_154);
{
V g_235 = default;
g_235 = Call(S_17, V.Undef, ((V)("g")), NewObj(3).Put("stroke", ((V)("#8a5a30"))).Put("stroke-width", ((V)(0.9))).Put("opacity", ((V)(0.7))).V, sv_154);
{
double x_236 = 0;
x_236 = (-10D);
while (true) {
if (!((x_236 <= 10D))) break;
Call(line_77, V.Undef, Arr(Arr(((V)(x_236)), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(x_236)), ((V)(1.45)), ((V)(GZ_56)))), NewObj(0).V, g_235);
x_236 = (x_236 + 0.16);
}
}
}
InvokeC(Arr(((V)(0.25)), ((V)(1.2))), "forEach", ref _ic[6], Fn((V _arrowThis245, int _argc238, V y_244, V _a241, V _a242, V _a243, V[] _rest239) => {
return Call(quad_76, V.Undef, Arr(Arr(((V)((-10D))), y_244, ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), y_244, ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), Add(y_244, ((V)(0.09))), ((V)((GZ_56 - 0.02)))), Arr(((V)((-10D))), Add(y_244, ((V)(0.09))), ((V)((GZ_56 - 0.02))))), NewObj(1).Put("fill", ((V)("#9a6436"))).V, sv_154);
}, 1, "", true));
{
double x_246 = 0;
x_246 = (-9.8);
while (true) {
if (!((x_246 <= 10D))) break;
Call(quad_76, V.Undef, Arr(Arr(((V)((x_246 - 0.05))), ((V)(0D)), ((V)((GZ_56 - 0.03)))), Arr(((V)((x_246 + 0.05))), ((V)(0D)), ((V)((GZ_56 - 0.03)))), Arr(((V)((x_246 + 0.05))), ((V)(1.52)), ((V)((GZ_56 - 0.03)))), Arr(((V)((x_246 - 0.05))), ((V)(1.52)), ((V)((GZ_56 - 0.03))))), NewObj(1).Put("fill", ((V)("#8a5a30"))).V, sv_154);
x_246 = (x_246 + 1.8);
}
}
Call(quad_76, V.Undef, Arr(Arr(((V)((-10D))), ((V)(0D)), ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), ((V)(0D)), ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), ((V)(0D)), ((V)((GZ_56 - 0.5)))), Arr(((V)((-10D))), ((V)(0D)), ((V)((GZ_56 - 0.5))))), NewObj(1).Put("fill", ((V)("#7a5a3a"))).V, sv_154);
{
double sd_248 = 0;
V rnd_249 = default;
sd_248 = 5D;
rnd_249 = Fn((V _arrowThis256, int _argc250, V _a252, V _a253, V _a254, V _a255, V[] _rest251) => {
return ((V)(((sd_248 = (((sd_248 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_257 = 0;
i_257 = 0D;
while (true) {
if (!((i_257 < 110D))) break;
double x_259 = 0;
double z_260 = 0;
Tup a_261 = default;
V k_262 = default;
double h_263 = 0;
x_259 = ((-9.6) + (ToNum(Call(rnd_249, V.Undef)) * 19.2));
z_260 = ((GZ_56 - 0.08) - (ToNum(Call(rnd_249, V.Undef)) * 0.36));
a_261 = CallT(gp_156, V.Undef, ((V)(x_259)), ((V)(z_260)));
k_262 = a_261.Get(2);
h_263 = ((0.18 + (ToNum(Call(rnd_249, V.Undef)) * 0.22)) * ToNum(k_262));
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_261.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_261.Get(1))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.03) * ToNum(k_262)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-h_263) * 0.6))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.01 * ToNum(k_262)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-h_263))))).End()))).Put("stroke", ((V)("#3f8a34"))).Put("stroke-width", ((V)(1.2))).Put("fill", ((V)("none"))).V, sv_154);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_261.Get(0), ((V)((0.01 * ToNum(k_262))))))).Put("cy", Call(r2_21, V.Undef, ((V)((ToNum(a_261.Get(1)) - h_263))))).Put("r", Call(r2_21, V.Undef, ((V)(((0.05 * ToNum(k_262)) + 0.6))))).Put("fill", GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#c9a0ff")), ((V)("#ff9a4a"))), (i_257 % 5D))).V, sv_154);
i_257++;
}
}
}
{
Tup a_264 = default;
V k_265 = default;
V X_266 = default;
V Y_267 = default;
a_264 = CallT(gp_156, V.Undef, ((V)((-3.4))), ((V)((GZ_56 - 0.9))));
k_265 = a_264.Get(2);
X_266 = Fn((V _arrowThis275, int _argc268, V v_274, V _a271, V _a272, V _a273, V[] _rest269) => {
return Call(r2_21, V.Undef, Add(a_264.Get(0), ((V)((ToNum(v_274) * ToNum(k_265))))));
}, 1, "", true);
Y_267 = Fn((V _arrowThis283, int _argc276, V v_282, V _a279, V _a280, V _a281, V[] _rest277) => {
return Call(r2_21, V.Undef, ((V)((ToNum(a_264.Get(1)) - (ToNum(v_282) * ToNum(k_265))))));
}, 1, "", true);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(X_266, V.Undef, ((V)((-0.8))))).S(" ").V(Call(Y_267, V.Undef, ((V)(0D)))).S("V").V(Call(Y_267, V.Undef, ((V)(1.7)))).S("H").V(Call(X_266, V.Undef, ((V)(0.8)))).S("V").V(Call(Y_267, V.Undef, ((V)(0D)))).S("Z").End()))).Put("fill", ((V)("#b9d0e6"))).V, sv_154);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(X_266, V.Undef, ((V)((-0.95))))).S(" ").V(Call(Y_267, V.Undef, ((V)(1.65)))).S("L").V(Call(X_266, V.Undef, ((V)(0D)))).S(" ").V(Call(Y_267, V.Undef, ((V)(2.35)))).S("L").V(Call(X_266, V.Undef, ((V)(0.95)))).S(" ").V(Call(Y_267, V.Undef, ((V)(1.65)))).S("Z").End()))).Put("fill", ((V)("#b8604a"))).V, sv_154);
Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", Call(X_266, V.Undef, ((V)((-0.32))))).Put("y", Call(Y_267, V.Undef, ((V)(1.35)))).Put("width", Call(r2_21, V.Undef, ((V)((0.64 * ToNum(k_265)))))).Put("height", Call(r2_21, V.Undef, ((V)((1.35 * ToNum(k_265)))))).Put("fill", ((V)("#8faecb"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1.2))).V, sv_154);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(X_266, V.Undef, ((V)(0.22)))).Put("cy", Call(Y_267, V.Undef, ((V)(0.7)))).Put("r", ((V)(1.3))).Put("fill", ((V)("#e6c060"))).V, sv_154);
Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", Call(X_266, V.Undef, ((V)((-0.68))))).Put("y", Call(Y_267, V.Undef, ((V)(1.35)))).Put("width", Call(r2_21, V.Undef, ((V)((0.26 * ToNum(k_265)))))).Put("height", Call(r2_21, V.Undef, ((V)((0.3 * ToNum(k_265)))))).Put("fill", ((V)("#3f6a88"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1D))).V, sv_154);
}
{
Tup a_284 = default;
V k_285 = default;
a_284 = CallT(gp_156, V.Undef, ((V)((-1.9))), ((V)((GZ_56 - 0.7))));
k_285 = a_284.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_284.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_284.Get(1))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_284.Get(1)) - (1.7 * ToNum(k_285))))))).End()))).Put("stroke", ((V)("#7a5034"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.06 * ToNum(k_285)))))).V, sv_154);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_284.Get(0)) - (0.2 * ToNum(k_285))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_284.Get(1)) - (1.6 * ToNum(k_285))))))).S("H").V(Call(r2_21, V.Undef, Add(a_284.Get(0), ((V)((0.2 * ToNum(k_285))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_284.Get(1)) - (1.95 * ToNum(k_285))))))).S("L").V(Call(r2_21, V.Undef, a_284.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_284.Get(1)) - (2.15 * ToNum(k_285))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_284.Get(0)) - (0.2 * ToNum(k_285))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_284.Get(1)) - (1.95 * ToNum(k_285))))))).S("Z").End()))).Put("fill", ((V)("#e8956a"))).V, sv_154);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, a_284.Get(0))).Put("cy", Call(r2_21, V.Undef, ((V)((ToNum(a_284.Get(1)) - (1.82 * ToNum(k_285))))))).Put("r", Call(r2_21, V.Undef, ((V)((0.05 * ToNum(k_285)))))).Put("fill", ((V)("#3a2a20"))).V, sv_154);
}
{
Tup a_286 = default;
V k_287 = default;
a_286 = CallT(gp_156, V.Undef, ((V)(2.6)), ((V)((GZ_56 - 1D))));
k_287 = a_286.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_21, V.Undef, ((V)((ToNum(a_286.Get(0)) - (0.3 * ToNum(k_287))))))).Put("cy", Call(r2_21, V.Undef, a_286.Get(1))).Put("rx", Call(r2_21, V.Undef, ((V)((1D * ToNum(k_287)))))).Put("ry", Call(r2_21, V.Undef, ((V)((0.2 * ToNum(k_287)))))).Put("fill", ((V)("#2a4a20"))).Put("opacity", ((V)(0.22))).V, sv_154);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_286.Get(0)) - (0.14 * ToNum(k_287))))))).S(" ").V(Call(r2_21, V.Undef, a_286.Get(1))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_286.Get(0)) - (0.08 * ToNum(k_287))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_286.Get(1)) - (2.2 * ToNum(k_287))))))).S("L").V(Call(r2_21, V.Undef, Add(a_286.Get(0), ((V)((0.08 * ToNum(k_287))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_286.Get(1)) - (2.2 * ToNum(k_287))))))).S("L").V(Call(r2_21, V.Undef, Add(a_286.Get(0), ((V)((0.14 * ToNum(k_287))))))).S(" ").V(Call(r2_21, V.Undef, a_286.Get(1))).S("Z").End()))).Put("fill", ((V)("#7a5034"))).V, sv_154);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_286.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_286.Get(1)) - (1.9 * ToNum(k_287))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_286.Get(0)) - (0.9 * ToNum(k_287))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_286.Get(1)) - (2D * ToNum(k_287))))))).End()))).Put("stroke", ((V)("#7a5034"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_287)))))).V, sv_154);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_286.Get(0)) - (0.7 * ToNum(k_287))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_286.Get(1)) - (1.98 * ToNum(k_287))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_286.Get(1)) - (0.75 * ToNum(k_287))))))).End()))).Put("stroke", ((V)("#5a5a5a"))).Put("stroke-width", ((V)(1D))).V, sv_154);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(7).Put("cx", Call(r2_21, V.Undef, ((V)((ToNum(a_286.Get(0)) - (0.7 * ToNum(k_287))))))).Put("cy", Call(r2_21, V.Undef, ((V)((ToNum(a_286.Get(1)) - (0.6 * ToNum(k_287))))))).Put("rx", Call(r2_21, V.Undef, ((V)((0.22 * ToNum(k_287)))))).Put("ry", Call(r2_21, V.Undef, ((V)((0.16 * ToNum(k_287)))))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#2a2a32"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_287)))))).V, sv_154);
InvokeC(Arr(Arr(((V)((-0.6))), ((V)((-2.5))), ((V)(0.8)), ((V)("#4f9a3e"))), Arr(((V)(0.55)), ((V)((-2.4))), ((V)(0.75)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-3D))), ((V)(0.9)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.5))), ((V)(0.6)), ((V)("#66b456"))), Arr(((V)(0.4)), ((V)((-3.4))), ((V)(0.55)), ((V)("#66b456")))), "forEach", ref _ic[7], Fn((V _arrowThis303, int _argc288, V _a290, V _a291, V _a292, V _a293, V[] _rest289) => {
V dx_296 = default;
V dy_298 = default;
V r_300 = default;
V c_302 = default;
{ V _t294 = ListOf(_a290);
{ V _t295 = GetIdx(_t294, 0D);
dx_296 = _t295; }
{ V _t297 = GetIdx(_t294, 1D);
dy_298 = _t297; }
{ V _t299 = GetIdx(_t294, 2D);
r_300 = _t299; }
{ V _t301 = GetIdx(_t294, 3D);
c_302 = _t301; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_286.Get(0), ((V)((ToNum(dx_296) * ToNum(k_287))))))).Put("cy", Call(r2_21, V.Undef, Add(a_286.Get(1), ((V)((ToNum(dy_298) * ToNum(k_287))))))).Put("r", Call(r2_21, V.Undef, ((V)((ToNum(r_300) * ToNum(k_287)))))).Put("fill", c_302).V, sv_154);
}, 1, "", true));
}
{
double sd_304 = 0;
V rnd_305 = default;
sd_304 = 9D;
rnd_305 = Fn((V _arrowThis312, int _argc306, V _a308, V _a309, V _a310, V _a311, V[] _rest307) => {
return ((V)(((sd_304 = (((sd_304 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_313 = 0;
i_313 = 0D;
while (true) {
if (!((i_313 < 150D))) break;
double x_315 = 0;
double z_316 = 0;
Tup a_317 = default;
double k_318 = 0;
x_315 = ((-6.5) + (ToNum(Call(rnd_305, V.Undef)) * 13D));
z_316 = ((-0.6) + (ToNum(Call(rnd_305, V.Undef)) * (GZ_56 - 1D)));
a_317 = CallT(gp_156, V.Undef, ((V)(x_315)), ((V)(z_316)));
k_318 = (ToNum(a_317.Get(2)) / 100D);
if ((((System.Math.Abs(x_315) < 1.45) && (z_316 > (-0.05))) && (z_316 < 3.75))) {
goto _cont314;
}
if (NumTruthy((i_313 % 6D))) {
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_317.Get(0)) - (3D * k_318)))))).S(" ").V(Call(r2_21, V.Undef, a_317.Get(1))).S("q").V(Call(r2_21, V.Undef, ((V)(k_318)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-6D) * k_318))))).S(" ").V(Call(r2_21, V.Undef, ((V)((2D * k_318))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-8D) * k_318))))).S("q").V(Call(r2_21, V.Undef, ((V)((0.5 * k_318))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_318))))).S(" ").V(Call(r2_21, V.Undef, ((V)((1.6 * k_318))))).S(" ").V(Call(r2_21, V.Undef, ((V)((8D * k_318))))).S("q").V(Call(r2_21, V.Undef, ((V)(k_318)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-5D) * k_318))))).S(" ").V(Call(r2_21, V.Undef, ((V)((3D * k_318))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-7D) * k_318))))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.6) * k_318))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_318))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.4 * k_318))))).S(" ").V(Call(r2_21, V.Undef, ((V)((7D * k_318))))).S("Z").End()))).Put("fill", ((V)("#3f8a34"))).Put("opacity", ((V)(0.6))).V, sv_154);
} else {
{
double j_319 = 0;
j_319 = 0D;
while (true) {
if (!((j_319 < 5D))) break;
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_317.Get(0), ((V)(((FdLibm.Cos((j_319 * 1.2566)) * 2.4) * k_318)))))).Put("cy", Call(r2_21, V.Undef, Add(a_317.Get(1), ((V)(((FdLibm.Sin((j_319 * 1.2566)) * 1.4) * k_318)))))).Put("r", Call(r2_21, V.Undef, ((V)((1.8 * k_318))))).Put("fill", ((V)("#ffffff"))).V, sv_154);
j_319++;
}
}
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, a_317.Get(0))).Put("cy", Call(r2_21, V.Undef, a_317.Get(1))).Put("r", Call(r2_21, V.Undef, ((V)((1.2 * k_318))))).Put("fill", ((V)("#ffc93a"))).V, sv_154);
}
_cont314: ;
i_313++;
}
}
}
Call(quad_76, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0.001)), ((V)(3.75)))), NewObj(1).Put("fill", ((V)("url(#ppStone)"))).V, sv_154);
Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", ((V)((-160D)))).Put("y", ((V)(150D))).Put("width", Add(W_43, ((V)(320D)))).Put("height", ((V)((ToNum(H_44) - 150D)))).Put("fill", ((V)("#ffffff"))).Put("filter", ((V)("url(#ppGrain)"))).Put("clip-path", ((V)("url(#ppPatioC)"))).Put("opacity", ((V)(0.8))).V, sv_154);
{
V cp_321 = default;
cp_321 = Call(S_17, V.Undef, ((V)("clipPath")), NewObj(1).Put("id", ((V)("ppPatioC"))).V, InvokeC(sv_154, "querySelector", ref _ic[8], ((V)("defs"))));
Call(quad_76, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0D)), ((V)(3.75)))), NewObj(0).V, cp_321);
}
{
V g_322 = default;
g_322 = Call(S_17, V.Undef, ((V)("g")), NewObj(3).Put("stroke", ((V)("#9c917f"))).Put("stroke-width", ((V)(1.1))).Put("opacity", ((V)(0.85))).V, sv_154);
{
double z_323 = 0;
double r_324 = 0;
z_323 = (-0.05);
r_324 = 0D;
while (true) {
if (!((z_323 < 3.75))) break;
Call(line_77, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.002)), ((V)(z_323))), Arr(((V)(1.45)), ((V)(0.002)), ((V)(z_323)))), NewObj(0).V, g_322);
{
double x_326 = 0;
x_326 = ((-1.45) + (NumTruthy((r_324 % 2D)) ? 0.3 : 0D));
while (true) {
if (!((x_326 < 1.45))) break;
Call(line_77, V.Undef, Arr(Arr(((V)(x_326)), ((V)(0.002)), ((V)(z_323))), Arr(((V)(x_326)), ((V)(0.002)), ((V)(Min(3.75, (z_323 + 0.42)))))), NewObj(0).V, g_322);
x_326 = (x_326 + 0.6);
}
}
z_323 = (z_323 + 0.42);
r_324++;
}
}
}
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(0.5))), Arr(((V)(0.9)), ((V)(2.9))), Arr(((V)((-0.3))), ((V)(3.4))), Arr(((V)(1.25)), ((V)(1.2)))), "forEach", ref _ic[9], Fn((V _arrowThis339, int _argc328, V _a330, V _a331, V _a332, V _a333, V[] _rest329) => {
Tup a_340 = default;
V k_341 = default;
V x_336 = default;
V z_338 = default;
{ V _t334 = ListOf(_a330);
{ V _t335 = GetIdx(_t334, 0D);
x_336 = _t335; }
{ V _t337 = GetIdx(_t334, 1D);
z_338 = _t337; }
}
a_340 = CallT(gp_156, V.Undef, x_336, z_338);
k_341 = a_340.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_21, V.Undef, a_340.Get(0))).Put("cy", Call(r2_21, V.Undef, a_340.Get(1))).Put("rx", Call(r2_21, V.Undef, ((V)((0.12 * ToNum(k_341)))))).Put("ry", Call(r2_21, V.Undef, ((V)((0.03 * ToNum(k_341)))))).Put("fill", ((V)("#6f9a4a"))).Put("opacity", ((V)(0.5))).V, sv_154);
return default;
}, 1, "", true));
Call(quad_76, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.02)))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.02))))), NewObj(1).Put("fill", ((V)("#a89e8c"))).V, sv_154);
Call(quad_76, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.8))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.8)))), NewObj(1).Put("fill", ((V)("#a89e8c"))).V, sv_154);
Call(quad_76, V.Undef, Arr(Arr(((V)(((-TW_47) + 0D))), ((V)(0.004)), ((V)((Z0_48 + 0.35)))), Arr(((V)((TW_47 + 0.25))), ((V)(0.004)), ((V)((Z0_48 + 0.35)))), Arr(((V)((TW_47 + 0.45))), ((V)(0.004)), ((V)((Z1_49 - 0.1)))), Arr(((V)(((-TW_47) + 0.2))), ((V)(0.004)), ((V)((Z1_49 - 0.1))))), NewObj(2).Put("fill", ((V)("#2a2018"))).Put("opacity", ((V)(0.22))).V, sv_154);
InvokeC(Arr(Arr(((V)((-1.3))), ((V)(3.55))), Arr(((V)(1.3)), ((V)(3.55)))), "forEach", ref _ic[12], Fn((V _arrowThis353, int _argc342, V _a344, V _a345, V _a346, V _a347, V[] _rest343) => {
Tup a_354 = default;
V k_355 = default;
V x_350 = default;
V z_352 = default;
{ V _t348 = ListOf(_a344);
{ V _t349 = GetIdx(_t348, 0D);
x_350 = _t349; }
{ V _t351 = GetIdx(_t348, 1D);
z_352 = _t351; }
}
a_354 = CallT(gp_156, V.Undef, x_350, z_352);
k_355 = a_354.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_354.Get(0)) - (0.17 * ToNum(k_355))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_354.Get(1)) - (0.36 * ToNum(k_355))))))).S("H").V(Call(r2_21, V.Undef, Add(a_354.Get(0), ((V)((0.17 * ToNum(k_355))))))).S("L").V(Call(r2_21, V.Undef, Add(a_354.Get(0), ((V)((0.13 * ToNum(k_355))))))).S(" ").V(Call(r2_21, V.Undef, a_354.Get(1))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(a_354.Get(0)) - (0.13 * ToNum(k_355))))))).S("Z").End()))).Put("fill", ((V)("#c96a44"))).V, sv_154);
InvokeC(Arr(Arr(((V)((-0.12))), ((V)((-0.5))), ((V)(0.14))), Arr(((V)(0.1)), ((V)((-0.54))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.66))), ((V)(0.15))), Arr(((V)((-0.04))), ((V)((-0.4))), ((V)(0.12)))), "forEach", ref _ic[10], Fn((V _arrowThis370, int _argc356, V _a358, V i_362, V _a360, V _a361, V[] _rest357) => {
V dx_365 = default;
V dy_367 = default;
V r_369 = default;
{ V _t363 = ListOf(_a358);
{ V _t364 = GetIdx(_t363, 0D);
dx_365 = _t364; }
{ V _t366 = GetIdx(_t363, 1D);
dy_367 = _t366; }
{ V _t368 = GetIdx(_t363, 2D);
r_369 = _t368; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_354.Get(0), ((V)((ToNum(dx_365) * ToNum(k_355))))))).Put("cy", Call(r2_21, V.Undef, Add(a_354.Get(1), ((V)((ToNum(dy_367) * ToNum(k_355))))))).Put("r", Call(r2_21, V.Undef, ((V)((ToNum(r_369) * ToNum(k_355)))))).Put("fill", ((V)((NumTruthy((ToNum(i_362) % 2D)) ? "#4f9a3e" : "#5aa84a")))).V, sv_154);
}, 2, "", true));
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.58)))), Arr(((V)(0.09)), ((V)((-0.62)))), Arr(((V)(0.02)), ((V)((-0.46))))), "forEach", ref _ic[11], Fn((V _arrowThis383, int _argc371, V _a373, V i_377, V _a375, V _a376, V[] _rest372) => {
V dx_380 = default;
V dy_382 = default;
{ V _t378 = ListOf(_a373);
{ V _t379 = GetIdx(_t378, 0D);
dx_380 = _t379; }
{ V _t381 = GetIdx(_t378, 1D);
dy_382 = _t381; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_354.Get(0), ((V)((ToNum(dx_380) * ToNum(k_355))))))).Put("cy", Call(r2_21, V.Undef, Add(a_354.Get(1), ((V)((ToNum(dy_382) * ToNum(k_355))))))).Put("r", Call(r2_21, V.Undef, ((V)(((0.04 * ToNum(k_355)) + 0.4))))).Put("fill", GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_377)).V, sv_154);
}, 2, "", true));
return default;
}, 1, "", true));
{
Tup a_384 = default;
V k_385 = default;
a_384 = CallT(gp_156, V.Undef, ((V)(1.75)), ((V)(2.4)));
k_385 = a_384.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_384.Get(0)) - (0.13 * ToNum(k_385))))))).S(" ").V(Call(r2_21, V.Undef, a_384.Get(1))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_384.Get(1)) - (0.22 * ToNum(k_385))))))).S("H").V(Call(r2_21, V.Undef, Add(a_384.Get(0), ((V)((0.13 * ToNum(k_385))))))).S("V").V(Call(r2_21, V.Undef, a_384.Get(1))).S("Z").End()))).Put("fill", ((V)("#4fa8e8"))).Put("stroke", ((V)("#2f78b8"))).Put("stroke-width", ((V)(0.8))).V, sv_154);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, Add(a_384.Get(0), ((V)((0.13 * ToNum(k_385))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_384.Get(1)) - (0.18 * ToNum(k_385))))))).S("L").V(Call(r2_21, V.Undef, Add(a_384.Get(0), ((V)((0.3 * ToNum(k_385))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_384.Get(1)) - (0.32 * ToNum(k_385))))))).End()))).Put("stroke", ((V)("#2f78b8"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.03 * ToNum(k_385)))))).V, sv_154);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_384.Get(0)) - (0.08 * ToNum(k_385))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_384.Get(1)) - (0.22 * ToNum(k_385))))))).S("Q").V(Call(r2_21, V.Undef, a_384.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_384.Get(1)) - (0.36 * ToNum(k_385))))))).S(" ").V(Call(r2_21, V.Undef, Add(a_384.Get(0), ((V)((0.08 * ToNum(k_385))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_384.Get(1)) - (0.22 * ToNum(k_385))))))).End()))).Put("stroke", ((V)("#2f78b8"))).Put("stroke-width", ((V)(1D))).Put("fill", ((V)("none"))).V, sv_154);
}
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-160D)))).Put("y", ((V)((-20D)))).Put("width", Add(W_43, ((V)(320D)))).Put("height", Add(H_44, ((V)(40D)))).Put("fill", ((V)("url(#ppSun)"))).V, sv_154);
return default;
}, 1, "drawScene", false);
newBall_139 = Fn((V _self386, int _argc387, V who_393, V _a390, V _a391, V _a392, V[] _rest388) => {
if (_self386.IsNullish) _self386 = GlobalV;
b_122 = NewObj(8).Put("x", (Truthy(who_393) ? Call(faceOp_111, V.Undef) : Call(faceMe_110, V.Undef))).Put("y", ((V)((TY_51 + 0.3)))).Put("z", ((V)((Truthy(who_393) ? (ZO_55 - 0.02) : (ZP_54 + 0.02))))).Put("vx", ((V)(0D))).Put("vy", ((V)(0D))).Put("vz", ((V)(0D))).Put("bounces", ((V)(0D))).Put("side", ((V)((-1D)))).V;
phase_128.Set("serve");
ph0_129 = tNow_130;
serve_126 = who_393;
if (!(Truthy(who_393))) {
InvokeC(ctx_40, "hint", ref _ic[13], ((V)("Tap to serve \u00b7 slide to move")));
}
return default;
}, 1, "newBall", false);
send_140 = Fn((V _self394, int _argc395, V from_401, V lx_402, V lz_403, V _a400, V[] _rest396) => {
double T_404 = 0;
if (_self394.IsNullish) _self394 = GlobalV;
T_404 = (Max(0.4, (0.62 - (rally_124 * 0.01))) * (Truthy(from_401) ? 1.05 : 1D));
{
double i_405 = 0;
i_405 = 0D;
while (true) {
if (!((i_405 < 12D))) break;
double tn_407 = 0;
Set(b_122, "vx", ((V)(((ToNum(lx_402) - ToNum(GetC(b_122, "x", ref _ic[14]))) / T_404))));
Set(b_122, "vz", ((V)(((ToNum(lz_403) - ToNum(GetC(b_122, "z", ref _ic[15]))) / T_404))));
Set(b_122, "vy", ((V)(((((TY_51 + BR_53) - ToNum(GetC(b_122, "y", ref _ic[16]))) + (((0.5 * G_46) * T_404) * T_404)) / T_404))));
tn_407 = ((ZN_50 - ToNum(GetC(b_122, "z", ref _ic[17]))) / ToNum(GetC(b_122, "vz", ref _ic[18])));
if ((!(((tn_407 > 0D) && (tn_407 < T_404))) || ((ToNum(Add(GetC(b_122, "y", ref _ic[19]), ((V)((ToNum(GetC(b_122, "vy", ref _ic[20])) * tn_407))))) - (((0.5 * G_46) * tn_407) * tn_407)) >= (((TY_51 + NH_52) + BR_53) + 0.03)))) {
break;
}
T_404 = (T_404 * 1.1);
i_405++;
}
}
Set(b_122, "bounces", ((V)(0D)));
Set(b_122, "side", from_401);
lastHit_133 = from_401;
return default;
}, 3, "send", false);
hitByMe_141 = Fn((V _self408, int _argc409, V sv_415, V _a412, V _a413, V _a414, V[] _rest410) => {
V off_416 = default;
V lx_417 = default;
double lz_418 = 0;
Tup s_419 = default;
if (_self408.IsNullish) _self408 = GlobalV;
off_416 = (Truthy(sv_415) ? ((V)(0D)) : Call(cl_19, V.Undef, ((V)(((ToNum(GetC(b_122, "x", ref _ic[21])) - ToNum(pxT_117)) / ToNum(Add(Add(Call(dMe_108, V.Undef, ((V)((GeN(wMe_103, 0.5) ? 1D : (-1D))))), ((V)(RP_65))), ((V)(ASSIST_66))))))), ((V)((-1D))), ((V)(1D))));
lx_417 = Call(cl_19, V.Undef, Add(Add(Add(GetC(b_122, "x", ref _ic[22]), ((V)((ToNum(off_416) * 0.45)))), ((V)((ToNum(Call(cl_19, V.Undef, ((V)(pv_118)), ((V)((-3D))), ((V)(3D)))) * 0.18)))), ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[23])) - 0.5) * 0.06)))), ((V)(((-TW_47) + 0.06))), ((V)((TW_47 - 0.06))));
lz_418 = (2.25 + (ToNum(InvokeC(G("Math"), "random", ref _ic[24])) * 0.5));
Call(send_140, V.Undef, ((V)(0D)), lx_417, ((V)(lz_418)));
rally_124++;
myHitAt_115 = tNow_130;
opSide_107 = 0D;
if (((ToNum(tNow_130) - ToNum(swingP_131)) > 250D)) {
swingP_131 = tNow_130;
}
InvokeC(SFX_23, "pop", ref _ic[25]);
s_419 = CallT(P_45, V.Undef, GetC(b_122, "x", ref _ic[26]), GetC(b_122, "y", ref _ic[27]), GetC(b_122, "z", ref _ic[28]));
Invoke(ctx_40, "burst", s_419.Get(0), s_419.Get(1), ((V)("spark")), ((V)(5D)), NewObj(2).Put("v", ((V)(70D))).Put("life", ((V)(0.35))).V);
if (((rally_124 > 1D) && ((rally_124 % 5D) == 0D))) {
InvokeC(ctx_40, "toast", ref _ic[29], ((V)(JsStrBuf.Begin().S("Rally ").N(rally_124).S("!").End())), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.3))), ((V)("#ffe36e")));
}
return default;
}, 1, "hitByMe", false);
hitByOpp_142 = Fn((V _self420, int _argc421, V _a423, V _a424, V _a425, V _a426, V[] _rest422) => {
double away_427 = 0;
double aim_428 = 0;
double lz_429 = 0;
double kx_430 = 0;
V lx_431 = default;
V xc_432 = default;
if (_self420.IsNullish) _self420 = GlobalV;
away_427 = ((System.Math.Abs(px_116) < 0.25) ? (LtN(InvokeC(G("Math"), "random", ref _ic[30]), 0.5) ? (-1D) : 1D) : (-Sign(px_116)));
aim_428 = (Lt(InvokeC(G("Math"), "random", ref _ic[33]), skill_134) ? (away_427 * (0.3 + (ToNum(InvokeC(G("Math"), "random", ref _ic[31])) * 0.25))) : ((ToNum(InvokeC(G("Math"), "random", ref _ic[32])) - 0.5) * 0.7));
lz_429 = (0.8 + (ToNum(InvokeC(G("Math"), "random", ref _ic[34])) * 0.55));
kx_430 = ((ToNum(GetC(b_122, "z", ref _ic[35])) - ZP_54) / (ToNum(GetC(b_122, "z", ref _ic[36])) - lz_429));
lx_431 = Call(cl_19, V.Undef, ((V)(aim_428)), ((V)(((-TW_47) + 0.08))), ((V)((TW_47 - 0.08))));
xc_432 = Add(GetC(b_122, "x", ref _ic[37]), ((V)(((ToNum(lx_431) - ToNum(GetC(b_122, "x", ref _ic[38]))) * kx_430))));
if ((System.Math.Abs(ToNum(xc_432)) > XCM_68)) {
lx_431 = Add(GetC(b_122, "x", ref _ic[39]), ((V)((((Sign(ToNum(xc_432)) * XCM_68) - ToNum(GetC(b_122, "x", ref _ic[40]))) / kx_430))));
}
Call(send_140, V.Undef, ((V)(1D)), Call(cl_19, V.Undef, lx_431, ((V)(((-TW_47) + 0.08))), ((V)((TW_47 - 0.08)))), ((V)(lz_429)));
rally_124++;
if (((ToNum(tNow_130) - ToNum(swingO_132)) > 250D)) {
swingO_132 = tNow_130;
}
InvokeC(SFX_23, "tap", ref _ic[41]);
return default;
}, 0, "hitByOpp", false);
point_143 = Fn((V _self433, int _argc434, V win_440, V why_441, V _a438, V _a439, V[] _rest435) => {
if (_self433.IsNullish) _self433 = GlobalV;
if (string.Equals(phase_128.Str, "point")) {
return default;
}
phase_128.Set("point");
ph0_129 = tNow_130;
IncK(pts_123, ((V)((Truthy(win_440) ? 0D : 1D))), 1D, false);
best_125 = Max(best_125, rally_124);
Call(say_138, V.Undef);
if (Truthy(win_440)) {
Invoke(ctx_40, "add", ((V)(10D)), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.42))), (why_441 is var _t442 && Truthy(_t442) ? _t442 : ((V)("Point!"))), ((V)("#ffe36e")));
InvokeC(SFX_23, "score", ref _ic[42]);
InvokeC(me_91, "play", ref _ic[43], ((V)("happy")));
InvokeC(opp_90, "play", ref _ic[44], ((V)("surprised")));
} else {
InvokeC(ctx_40, "toast", ref _ic[45], (why_441 is var _t443 && Truthy(_t443) ? _t443 : ((V)(JsStrBuf.Begin().S("Point ").V(okName_89).End()))), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.42))), ((V)("#ffffff")));
InvokeC(SFX_23, "miss", ref _ic[46]);
InvokeC(opp_90, "play", ref _ic[47], ((V)("happy")));
}
rally_124 = 0D;
skill_134 = Call(cl_19, V.Undef, ((V)(((0.5 + ((ToNum(GetIdx(pts_123, 0D)) - ToNum(GetIdx(pts_123, 1D))) * 0.06)) + (ToNum(Add(GetIdx(pts_123, 0D), GetIdx(pts_123, 1D))) * 0.015)))), ((V)(0.4)), ((V)(0.85)));
return default;
}, 2, "point", false);
swingPose_144 = Fn((V _self444, int _argc445, V wind_451, V since_452, V q_453, V _a450, V[] _rest446) => {
V R_454 = default;
V Bk_455 = default;
V Ht_456 = default;
V mix_457 = default;
V p_458 = default;
if (_self444.IsNullish) _self444 = GlobalV;
R_454 = NewObj(9).Put("a", ((V)(92D))).Put("hx", ((V)(2D))).Put("hy", ((V)(0D))).Put("hz", ((V)(0D))).Put("lean", ((V)(0.2))).Put("lift", ((V)(0D))).Put("sq", ((V)(0.03))).Put("yaw", ((V)(0D))).Put("rot", ((V)(10D))).V;
Bk_455 = NewObj(9).Put("a", ((V)(80D))).Put("hx", ((V)(7D))).Put("hy", ((V)(2D))).Put("hz", ((V)((-9D)))).Put("lean", ((V)((-0.4)))).Put("lift", ((V)(0D))).Put("sq", ((V)(0.06))).Put("yaw", ((V)(14D))).Put("rot", ((V)(35D))).V;
Ht_456 = NewObj(9).Put("a", ((V)(96D))).Put("hx", ((V)((-2D)))).Put("hy", ((V)((-1D)))).Put("hz", ((V)(11D))).Put("lean", ((V)(0.9))).Put("lift", ((V)(0.6))).Put("sq", ((V)((-0.02)))).Put("yaw", ((V)((-18D)))).Put("rot", ((V)((-5D)))).V;
mix_457 = Fn((V _arrowThis468, int _argc459, V A_465, V B2_466, V u_467, V _a464, V[] _rest460) => {
V o_469 = default;
o_469 = NewObj(0).V;
{
foreach (V _k470 in ForInKeys(A_465)) {
V k_471 = default;
k_471 = _k470;
SetK(o_469, k_471, Call(lerp_20, V.Undef, GetK(A_465, k_471), GetK(B2_466, k_471), u_467));
}
}
return o_469;
return default;
}, 3, "", true);
p_458 = Call(mix_457, V.Undef, R_454, Bk_455, Call(SM_57, V.Undef, wind_451));
if ((GeN(since_452, 0D) && LtN(since_452, 560D))) {
if (LtN(since_452, 110D)) {
p_458 = Call(mix_457, V.Undef, p_458, Ht_456, ((V)(H472((ToNum(since_452) / 110D)))));
} else {
if (LtN(since_452, 260D)) {
p_458 = Ht_456;
} else {
p_458 = Call(mix_457, V.Undef, Ht_456, R_454, Call(SM_57, V.Undef, ((V)(((ToNum(since_452) - 260D) / 300D)))));
}
}
}
return p_458;
return default;
}, 3, "swingPose", false);
poseCreature_145 = Fn((V _self474, int _argc475, V c_481, V Q_482, V QL_483, V w_484, V[] _rest476) => {
V E_491 = default;
double sd_492 = 0;
V p_485 = default;
V run_486 = default;
V dt_487 = default;
V spin_488 = default;
V yaw0_489 = default;
V extra_490 = default;
if (_self474.IsNullish) _self474 = GlobalV;
p_485 = (_argc475 > 4 ? _rest476[0] : V.Undef);
run_486 = (_argc475 > 5 ? _rest476[1] : V.Undef);
dt_487 = (_argc475 > 6 ? _rest476[2] : V.Undef);
spin_488 = (_argc475 > 7 ? _rest476[3] : V.Undef);
yaw0_489 = (_argc475 > 8 ? _rest476[4] : V.Undef);
extra_490 = (_argc475 > 9 ? _rest476[5] : V.Undef);
E_491 = Object_assign(NewObj(3).Put("lean", GetC(p_485, "lean", ref _ic[48])).Put("lift", GetC(p_485, "lift", ref _ic[49])).Put("sq", GetC(p_485, "sq", ref _ic[50])).V, (extra_490 is var _t493 && Truthy(_t493) ? _t493 : NewObj(0).V));
InvokeC(Arr(Arr(Q_482, w_484), Arr(QL_483, ((V)((1D - ToNum(w_484)))))), "forEach", ref _ic[58], Fn((V _arrowThis505, int _argc494, V _a496, V _a497, V _a498, V _a499, V[] _rest495) => {
V l_506 = default;
V q_502 = default;
V f_504 = default;
{ V _t500 = ListOf(_a496);
{ V _t501 = GetIdx(_t500, 0D);
q_502 = _t501; }
{ V _t503 = GetIdx(_t500, 1D);
f_504 = _t503; }
}
if (LtN(f_504, 0.001)) {
return default;
}
l_506 = (GtN(GetC(q_502, "side", ref _ic[51]), 0D) ? V.True : V.False);
SetK(E_491, GetC(q_502, "arm", ref _ic[53]), ((V)((ToNum(GetC(p_485, "a", ref _ic[52])) * ToNum(f_504)))));
SetK(E_491, ((V)((Truthy(l_506) ? "hLx" : "hRx"))), ((V)((ToNum((Truthy(l_506) ? GetC(p_485, "hx", ref _ic[54]) : ((V)((-ToNum(GetC(p_485, "hx", ref _ic[55]))))))) * ToNum(f_504)))));
SetK(E_491, ((V)((Truthy(l_506) ? "hLy" : "hRy"))), ((V)((ToNum(GetC(p_485, "hy", ref _ic[56])) * ToNum(f_504)))));
SetK(E_491, ((V)((Truthy(l_506) ? "hLz" : "hRz"))), ((V)((ToNum(GetC(p_485, "hz", ref _ic[57])) * ToNum(f_504)))));
return default;
}, 1, "", true));
InvokeC(c_481, "pose", ref _ic[59], E_491);
Set(GetC(Q_482, "ws", ref _ic[60]), "run", ((V)((GtN(run_486, 0.55) ? 1D : 0D))));
if (Truthy((GetC(G("window"), "HouseWalk", ref _ic[61]) is var _t507 && !Truthy(_t507) ? _t507 : (GtN(run_486, 0.02) ? V.True : V.False)))) {
try {
Invoke(GetC(G("window"), "HouseWalk", ref _ic[65]), "step", GetC(c_481, "key", ref _ic[62]), GetC(Q_482, "ws", ref _ic[63]), GetC(c_481, "E", ref _ic[64]), ((V)(Min(1D, (ToNum(run_486) * 1.3)))), dt_487, ((V)((0.7 + (ToNum(run_486) * 1.6)))), spin_488);
} catch (System.Exception _ex508) {
V e_509 = default;
e_509 = Caught(_ex508);

}
}
sd_492 = ((2D * ToNum(w_484)) - 1D);
InvokeC(c_481, "yaw", ref _ic[70], Add(Add(Call(lerp_20, V.Undef, GetC(QL_483, "yaw0", ref _ic[66]), GetC(Q_482, "yaw0", ref _ic[67]), w_484), yaw0_489), ((V)(((ToNum(GetC(p_485, "yaw", ref _ic[68])) * ToNum(GetC(Q_482, "side", ref _ic[69]))) * sd_492)))));
return ((V)((ToNum(Add(GetC(Q_482, "rot0", ref _ic[71]), ((V)((ToNum(GetC(p_485, "rot", ref _ic[72])) * ToNum(GetC(Q_482, "side", ref _ic[73]))))))) * sd_492)));
return default;
}, 10, "poseCreature", false);
{ V _t510 = ctx_40;
if (_t510.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t510));
{ V _t511 = Get(_t510, "bg");
bg_41 = _t511; }
{ V _t512 = Get(_t510, "fg");
fg_42 = _t512; }
{ V _t513 = Get(_t510, "W");
W_43 = _t513; }
{ V _t514 = Get(_t510, "H");
H_44 = _t514; } }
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
eo_58 = Fn((V _arrowThis521, int _argc515, V u_473, V _a518, V _a519, V _a520, V[] _rest516) => {
return ((V)((1D - ((1D - ToNum(u_473)) * (1D - ToNum(u_473))))));
}, 1, "", true);
stage_59 = GetC(GetC(ctx_40, "crl", ref _ic[76]), "parentNode", ref _ic[77]);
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
fingerToPx_71 = Fn((V _arrowThis529, int _argc522, V x_528, V _a525, V _a526, V _a527, V[] _rest523) => {
return Call(cl_19, V.Undef, ((V)((((ToNum(x_528) - (ToNum(W_43) / 2D)) - PAN0_60) / (ToNum(KP_62) - PANK_61)))), ((V)((-PXM_63))), ((V)(PXM_63)));
}, 1, "", true);
svgL_72 = Fn((V _arrowThis536, int _argc530, V _a532, V _a533, V _a534, V _a535, V[] _rest531) => {
V e_537 = default;
e_537 = InvokeC(G("document"), "createElementNS", ref _ic[78], ((V)("http://www.w3.org/2000/svg")), ((V)("svg")));
InvokeC(e_537, "setAttribute", ref _ic[79], ((V)("viewBox")), ((V)(JsStrBuf.Begin().S("0 0 ").V(W_43).S(" ").V(H_44).End())));
InvokeC(e_537, "setAttribute", ref _ic[80], ((V)("class")), ((V)("yg-layer")));
InvokeC(e_537, "setAttribute", ref _ic[81], ((V)("preserveAspectRatio")), ((V)("none")));
Set(GetC(e_537, "style", ref _ic[82]), "overflow", ((V)("visible")));
return e_537;
return default;
}, 0, "", true);
scene_73 = Call(svgL_72, V.Undef);
InvokeC(stage_59, "insertBefore", ref _ic[83], scene_73, bg_41);
oppL_74 = Call(D_18, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-layer yg-crl"))).V);
tbl_75 = Call(svgL_72, V.Undef);
InvokeC(stage_59, "insertBefore", ref _ic[85], oppL_74, GetC(ctx_40, "crl", ref _ic[84]));
InvokeC(stage_59, "insertBefore", ref _ic[87], tbl_75, GetC(ctx_40, "crl", ref _ic[86]));
quad_76 = Fn((V _arrowThis547, int _argc538, V pts_544, V a_545, V p_546, V _a543, V[] _rest539) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(NewObj(1).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_544, "map", ref _ic[88], Fn((V _arrowThis555, int _argc548, V q_554, V _a551, V _a552, V _a553, V[] _rest549) => {
Tup s_556 = default;
s_556 = CallT(P_45, V.Undef, GetIdx(q_554, 0D), GetIdx(q_554, 1D), GetIdx(q_554, 2D));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_556.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_556.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[89], ((V)("L")))).S("Z").End()))).V, a_545), p_546);
}, 3, "", true);
line_77 = Fn((V _arrowThis566, int _argc557, V pts_563, V a_564, V p_565, V _a562, V[] _rest558) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_563, "map", ref _ic[90], Fn((V _arrowThis574, int _argc567, V q_573, V _a570, V _a571, V _a572, V[] _rest568) => {
Tup s_575 = default;
s_575 = CallT(P_45, V.Undef, GetIdx(q_573, 0D), GetIdx(q_573, 1D), GetIdx(q_573, 2D));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_575.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_575.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[91], ((V)("L")))).End()))).Put("fill", ((V)("none"))).V, a_564), p_565);
}, 3, "", true);
Call(drawScene_78, V.Undef, scene_73);
{
V g0_576 = default;
V ln_577 = default;
g0_576 = Call(P_45, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(((Z0_48 + Z1_49) / 2D))));
InvokeC(Arr(Arr(((V)(((-TW_47) + 0.08))), ((V)((Z1_49 - 0.15)))), Arr(((V)((TW_47 - 0.08))), ((V)((Z1_49 - 0.15))))), "forEach", ref _ic[92], Fn((V _arrowThis589, int _argc578, V _a580, V _a581, V _a582, V _a583, V[] _rest579) => {
Tup a_590 = default;
Tup b2_591 = default;
Tup w_592 = default;
V x_586 = default;
V z_588 = default;
{ V _t584 = ListOf(_a580);
{ V _t585 = GetIdx(_t584, 0D);
x_586 = _t585; }
{ V _t587 = GetIdx(_t584, 1D);
z_588 = _t587; }
}
a_590 = CallT(P_45, V.Undef, x_586, ((V)(0.05)), z_588);
b2_591 = CallT(P_45, V.Undef, x_586, ((V)((TY_51 - 0.03))), z_588);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_590.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_590.Get(1))).S("L").V(Call(r2_21, V.Undef, b2_591.Get(0))).S(" ").V(Call(r2_21, V.Undef, b2_591.Get(1))).End()))).Put("stroke", ((V)("#2a2a34"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.045 * ToNum(a_590.Get(2))))))).Put("stroke-linecap", ((V)("round"))).V, tbl_75);
w_592 = CallT(P_45, V.Undef, x_586, ((V)(0.03)), z_588);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, w_592.Get(0))).Put("cy", Call(r2_21, V.Undef, w_592.Get(1))).Put("r", Call(r2_21, V.Undef, ((V)((0.04 * ToNum(w_592.Get(2))))))).Put("fill", ((V)("#1a1a22"))).V, tbl_75);
return default;
}, 1, "", true));
Call(line_77, V.Undef, Arr(Arr(((V)(((-TW_47) + 0.08))), ((V)(0.3)), ((V)((Z1_49 - 0.15)))), Arr(((V)((TW_47 - 0.08))), ((V)(0.3)), ((V)((Z1_49 - 0.15))))), NewObj(2).Put("stroke", ((V)("#2a2a34"))).Put("stroke-width", ((V)(2D))).V, tbl_75);
Call(quad_76, V.Undef, Arr(Arr(((V)((-TW_47))), ((V)((TY_51 - 0.045))), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)((TY_51 - 0.045))), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z0_48))), Arr(((V)((-TW_47))), ((V)(TY_51)), ((V)(Z0_48)))), NewObj(1).Put("fill", ((V)("#1d4a86"))).V, tbl_75);
Call(quad_76, V.Undef, Arr(Arr(((V)(TW_47)), ((V)((TY_51 - 0.045))), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)((TY_51 - 0.045))), ((V)(Z1_49))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z1_49))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z0_48)))), NewObj(1).Put("fill", ((V)("#1a4278"))).V, tbl_75);
Call(quad_76, V.Undef, Arr(Arr(((V)((-TW_47))), ((V)(TY_51)), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z1_49))), Arr(((V)((-TW_47))), ((V)(TY_51)), ((V)(Z1_49)))), NewObj(1).Put("fill", ((V)("#2d6cc0"))).V, tbl_75);
ln_577 = Fn((V _arrowThis602, int _argc593, V a_599, V b2_600, V w_601, V _a598, V[] _rest594) => {
Tup p_603 = default;
Tup q_604 = default;
p_603 = CallT(P_45, V.Undef, GetIdx(a_599, 0D), ((V)((TY_51 + 0.001))), GetIdx(a_599, 1D));
q_604 = CallT(P_45, V.Undef, GetIdx(b2_600, 0D), ((V)((TY_51 + 0.001))), GetIdx(b2_600, 1D));
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, p_603.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_603.Get(1))).S("L").V(Call(r2_21, V.Undef, q_604.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_604.Get(1))).End()))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", w_601).Put("opacity", ((V)(0.92))).V, tbl_75);
return default;
}, 3, "", true);
Call(ln_577, V.Undef, Arr(((V)(((-TW_47) + 0.015))), ((V)(Z0_48))), Arr(((V)(((-TW_47) + 0.015))), ((V)(Z1_49))), ((V)(2.4)));
Call(ln_577, V.Undef, Arr(((V)((TW_47 - 0.015))), ((V)(Z0_48))), Arr(((V)((TW_47 - 0.015))), ((V)(Z1_49))), ((V)(2.4)));
Call(ln_577, V.Undef, Arr(((V)((-TW_47))), ((V)((Z0_48 + 0.01)))), Arr(((V)(TW_47)), ((V)((Z0_48 + 0.01)))), ((V)(2.4)));
Call(ln_577, V.Undef, Arr(((V)((-TW_47))), ((V)((Z1_49 - 0.01)))), Arr(((V)(TW_47)), ((V)((Z1_49 - 0.01)))), ((V)(1.6)));
Call(ln_577, V.Undef, Arr(((V)(0D)), ((V)(Z0_48))), Arr(((V)(0D)), ((V)(Z1_49))), ((V)(1.2)));
Call(quad_76, V.Undef, Arr(Arr(((V)(((-TW_47) + 0.1))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.15)))), Arr(((V)((-0.05))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.15)))), Arr(((V)((-0.25))), ((V)((TY_51 + 0.001))), ((V)((Z1_49 - 0.2)))), Arr(((V)(((-TW_47) + 0.1))), ((V)((TY_51 + 0.001))), ((V)((Z1_49 - 0.2))))), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.07))).V, tbl_75);
Call(quad_76, V.Undef, Arr(Arr(((V)(0.15)), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.2)))), Arr(((V)((TW_47 - 0.05))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.2)))), Arr(((V)((TW_47 - 0.05))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.6)))), Arr(((V)(0.3)), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.6))))), NewObj(2).Put("fill", ((V)("#fff4d0"))).Put("opacity", ((V)(0.08))).V, tbl_75);
}
ballFarSh_79 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)("#10203a"))).Put("opacity", ((V)(0.3))).V, tbl_75);
ballFar_80 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_75);
netG_81 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_75);
ballNear_82 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_75);
ballBack_83 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_42);
{
V a_605 = default;
V b2_606 = default;
V c_607 = default;
V d_608 = default;
JsStrBuf m_609 = null;
a_605 = Call(P_45, V.Undef, ((V)(((-TW_47) - 0.06))), ((V)(TY_51)), ((V)(ZN_50)));
b2_606 = Call(P_45, V.Undef, ((V)((TW_47 + 0.06))), ((V)(TY_51)), ((V)(ZN_50)));
c_607 = Call(P_45, V.Undef, ((V)((TW_47 + 0.06))), ((V)((TY_51 + NH_52))), ((V)(ZN_50)));
d_608 = Call(P_45, V.Undef, ((V)(((-TW_47) - 0.06))), ((V)((TY_51 + NH_52))), ((V)(ZN_50)));
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_605, b2_606, c_607, d_608), "map", ref _ic[93], Fn((V _arrowThis617, int _argc610, V s_616, V _a613, V _a614, V _a615, V[] _rest611) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetIdx(s_616, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(s_616, 1D))).End()));
}, 1, "", true)), "join", ref _ic[94], ((V)("L")))).S("Z").End()))).Put("fill", ((V)("#eef2f8"))).Put("opacity", ((V)(0.5))).V, netG_81);
m_609 = JsStrBuf.Local("");
{
double i_618 = 0;
i_618 = 0D;
while (true) {
if (!((i_618 <= 30D))) break;
double x_620 = 0;
Tup p_621 = default;
Tup q_622 = default;
x_620 = (((-TW_47) - 0.06) + ((((2D * TW_47) + 0.12) * i_618) / 30D));
p_621 = CallT(P_45, V.Undef, ((V)(x_620)), ((V)(TY_51)), ((V)(ZN_50)));
q_622 = CallT(P_45, V.Undef, ((V)(x_620)), ((V)((TY_51 + NH_52))), ((V)(ZN_50)));
m_609.S("M").V(Call(r2_21, V.Undef, p_621.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_621.Get(1))).S("L").V(Call(r2_21, V.Undef, q_622.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_622.Get(1)));
i_618++;
}
}
{
double j_623 = 0;
j_623 = 1D;
while (true) {
if (!((j_623 < 4D))) break;
double y_625 = 0;
Tup p_626 = default;
Tup q_627 = default;
y_625 = (TY_51 + ((NH_52 * j_623) / 4D));
p_626 = CallT(P_45, V.Undef, ((V)(((-TW_47) - 0.06))), ((V)(y_625)), ((V)(ZN_50)));
q_627 = CallT(P_45, V.Undef, ((V)((TW_47 + 0.06))), ((V)(y_625)), ((V)(ZN_50)));
m_609.S("M").V(Call(r2_21, V.Undef, p_626.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_626.Get(1))).S("L").V(Call(r2_21, V.Undef, q_627.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_627.Get(1)));
j_623++;
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(m_609.Str))).Put("stroke", ((V)("#3a3a44"))).Put("stroke-width", ((V)(0.6))).Put("opacity", ((V)(0.6))).V, netG_81);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetIdx(d_608, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(d_608, 1D))).S("L").V(Call(r2_21, V.Undef, GetIdx(c_607, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(c_607, 1D))).End()))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(3D))).V, netG_81);
InvokeC(Arr(a_605, b2_606), "forEach", ref _ic[95], Fn((V _arrowThis636, int _argc628, V s_634, V i_635, V _a632, V _a633, V[] _rest629) => {
V t_637 = default;
t_637 = GetK(Arr(d_608, c_607), i_635);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetIdx(s_634, 0D))).S(" ").V(Call(r2_21, V.Undef, Add(GetIdx(s_634, 1D), ((V)(3D))))).S("L").V(Call(r2_21, V.Undef, GetIdx(t_637, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(t_637, 1D))).End()))).Put("stroke", ((V)("#3a3a44"))).Put("stroke-width", ((V)(3D))).V, netG_81);
return default;
}, 2, "", true));
}
ballSh_84 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)("#10203a"))).Put("opacity", ((V)(0.3))).V, ballNear_82);
ball_85 = Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("r", ((V)(5D))).Put("fill", ((V)("#ffffff"))).Put("stroke", ((V)("#e6dccb"))).Put("stroke-width", ((V)(0.8))).V);
trail_86 = Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(4D))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.35))).V);
PADDLE_87 = Fn((V _arrowThis646, int _argc638, V col_644, V edge_645, V _a642, V _a643, V[] _rest639) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-0.75\" y=\"0.2\" width=\"1.5\" height=\"4.6\" rx=\"0.6\" fill=\"#c98a52\" stroke=\"#6b4426\" stroke-width=\"0.35\"/><rect x=\"-0.75\" y=\"1.7\" width=\"1.5\" height=\"0.9\" fill=\"#8a5a2c\" opacity=\"0.6\"/>").S("<ellipse cx=\"0\" cy=\"-3.2\" rx=\"3.7\" ry=\"4\" fill=\"").V(col_644).S("\" stroke=\"").V(edge_645).S("\" stroke-width=\"0.5\"/><ellipse cx=\"-1.1\" cy=\"-4.5\" rx=\"1.3\" ry=\"0.8\" fill=\"#ffffff\" opacity=\"0.3\"/>").End()));
}, 2, "", true);
ok_88 = InvokeC(ctx_40, "opponent", ref _ic[96]);
okName_89 = InvokeC(ctx_40, "nameOf", ref _ic[97], ok_88);
opp_90 = InvokeC(YG_16, "creature", ref _ic[98], oppL_74, ok_88, NewObj(1).Put("yaw", ((V)(0D))).V);
me_91 = InvokeC(ctx_40, "creature", ref _ic[100], GetC(ctx_40, "playerKey", ref _ic[99]), NewObj(1).Put("yaw", ((V)(150D))).V);
MESZ_92 = 140D;
OPSZ_93 = 82D;
ME_94 = NewObj(13).Put("paw", ((V)("pawL"))).Put("arm", ((V)("armL"))).Put("side", ((V)(1D))).Put("ws", NewObj(0).V).Put("off", Arr(((V)(26D)), ((V)((-36D))))).Put("offN", ((V)(0D))).Put("rot", ((V)(50D))).Put("rot0", ((V)(50D))).Put("grip", ((V)(2.5))).Put("pk", ((V)((-0.05)))).Put("yaw0", ((V)(150D))).Put("pad", Call(PADDLE_87, V.Undef, ((V)("#e8483c")), ((V)("#7a1c18")))).Put("k", ((V)(2.9))).V;
OP_95 = NewObj(11).Put("paw", ((V)("pawR"))).Put("arm", ((V)("armR"))).Put("side", ((V)((-1D)))).Put("ws", NewObj(0).V).Put("off", Arr(((V)(24D)), ((V)((-38D))))).Put("offN", ((V)(0D))).Put("rot", ((V)(20D))).Put("rot0", ((V)(20D))).Put("yaw0", ((V)(8D))).Put("pad", Call(PADDLE_87, V.Undef, ((V)("#2f6fe0")), ((V)("#14306e")))).Put("k", ((V)(2.3))).V;
MEFX_96 = ((ToNum(GetC(ME_94, "k", ref _ic[101])) * ToNum(Add(GetC(ME_94, "grip", ref _ic[102]), ((V)(3.2))))) * FdLibm.Sin(((ToNum(Add(GetC(ME_94, "rot0", ref _ic[103]), ((V)(10D)))) * System.Math.PI) / 180D)));
MEL_97 = Object_assign(NewObj(0).V, ME_94, NewObj(6).Put("paw", ((V)("pawR"))).Put("arm", ((V)("armR"))).Put("side", ((V)((-1D)))).Put("off", Arr(((V)((-ToNum(GetIdx(GetC(ME_94, "off", ref _ic[104]), 0D))))), GetIdx(GetC(ME_94, "off", ref _ic[105]), 1D))).Put("rot0", ((V)((-ToNum(GetC(ME_94, "rot0", ref _ic[106])))))).Put("yaw0", ((V)((360D - ToNum(GetC(ME_94, "yaw0", ref _ic[107])))))).V);
OPL_98 = Object_assign(NewObj(0).V, OP_95, NewObj(6).Put("paw", ((V)("pawL"))).Put("arm", ((V)("armL"))).Put("side", ((V)(1D))).Put("off", Arr(((V)((-ToNum(GetIdx(GetC(OP_95, "off", ref _ic[108]), 0D))))), GetIdx(GetC(OP_95, "off", ref _ic[109]), 1D))).Put("rot0", ((V)((-ToNum(GetC(OP_95, "rot0", ref _ic[110])))))).Put("yaw0", ((V)((-ToNum(GetC(OP_95, "yaw0", ref _ic[111])))))).V);
meU_99 = ((V)(1D));
meUT_100 = 1D;
opU_101 = ((V)(1D));
opUT_102 = 1D;
wMe_103 = ((V)(1D));
wOp_104 = ((V)(1D));
rMe_105 = GetC(ME_94, "rot0", ref _ic[112]);
rOp_106 = GetC(OP_95, "rot0", ref _ic[113]);
opSide_107 = 0D;
dMe_108 = Fn((V _arrowThis654, int _argc647, V s_653, V _a650, V _a651, V _a652, V[] _rest648) => {
return ((V)(((((System.Math.Abs(ToNum(GetIdx(GetC((GtN(s_653, 0D) ? ME_94 : MEL_97), "off", ref _ic[114]), 0D))) + MEFX_96) * MESZ_92) / 100D) / ToNum(KP_62))));
}, 1, "", true);
dOp_109 = Fn((V _arrowThis662, int _argc655, V s_661, V _a658, V _a659, V _a660, V[] _rest656) => {
return ((V)((((System.Math.Abs(ToNum(GetIdx(GetC((GtN(s_661, 0D) ? OP_95 : OPL_98), "off", ref _ic[115]), 0D))) * OPSZ_93) / 100D) / ToNum(KO_69))));
}, 1, "", true);
faceMe_110 = Fn((V _arrowThis669, int _argc663, V _a665, V _a666, V _a667, V _a668, V[] _rest664) => {
return Add(((V)(px_116)), Call(lerp_20, V.Undef, ((V)((-ToNum(Call(dMe_108, V.Undef, ((V)((-1D)))))))), Call(dMe_108, V.Undef, ((V)(1D))), wMe_103));
}, 0, "", true);
faceOp_111 = Fn((V _arrowThis676, int _argc670, V _a672, V _a673, V _a674, V _a675, V[] _rest671) => {
return Add(ox_119, Call(lerp_20, V.Undef, ((V)((-ToNum(Call(dOp_109, V.Undef, ((V)((-1D)))))))), Call(dOp_109, V.Undef, ((V)(1D))), wOp_104));
}, 0, "", true);
reachMe_112 = Fn((V _arrowThis685, int _argc677, V x_683, V m_684, V _a681, V _a682, V[] _rest678) => {
V r_686 = default;
r_686 = Fn((V _arrowThis694, int _argc687, V s_693, V _a690, V _a691, V _a692, V[] _rest688) => {
double u_695 = 0;
u_695 = ((ToNum(x_683) - px_116) * ToNum(s_693));
return (((u_695 > ((-RB_64) - ToNum((m_684 is var _t696 && Truthy(_t696) ? _t696 : ((V)(0D)))))) && Lt(((V)(u_695)), Add(Add(Call(dMe_108, V.Undef, s_693), ((V)(RP_65))), (m_684 is var _t697 && Truthy(_t697) ? _t697 : ((V)(0D)))))) ? V.True : V.False);
return default;
}, 1, "", true);
return (Call(r_686, V.Undef, ((V)((GeN(wMe_103, 0.5) ? 1D : (-1D))))) is var _t698 && Truthy(_t698) ? _t698 : Call(r_686, V.Undef, ((V)(meUT_100))));
return default;
}, 2, "", true);
InvokeC(Arr(Arr(me_91, ME_94), Arr(opp_90, OP_95)), "forEach", ref _ic[130], Fn((V _arrowThis710, int _argc699, V _a701, V _a702, V _a703, V _a704, V[] _rest700) => {
V I_711 = default;
V c_707 = default;
V Q_709 = default;
{ V _t705 = ListOf(_a701);
{ V _t706 = GetIdx(_t705, 0D);
c_707 = _t706; }
{ V _t708 = GetIdx(_t705, 1D);
Q_709 = _t708; }
}
I_711 = GetC(c_707, "I", ref _ic[116]);
if (!(Truthy(I_711))) {
return default;
}
Set(I_711, "propArm", GetC(Q_709, "arm", ref _ic[117]));
if (!GetC(Q_709, "pk", ref _ic[118]).IsNullish) {
Set(I_711, "propK", GetC(Q_709, "pk", ref _ic[119]));
}
Set(I_711, "propFn", Fn((V _arrowThis719, int _argc712, V I2_718, V _a715, V _a716, V _a717, V[] _rest713) => {
V m_720 = default;
V A_721 = default;
V B2_722 = default;
V w_723 = default;
m_720 = (SEq(c_707, me_91) ? V.True : V.False);
A_721 = (GetC(I2_718, "W", ref _ic[120]) is var _t724 && !Truthy(_t724) ? _t724 : GetK(GetC(I2_718, "W", ref _ic[121]), GetC((Truthy(m_720) ? MEL_97 : OPL_98), "paw", ref _ic[122])));
B2_722 = (GetC(I2_718, "W", ref _ic[123]) is var _t725 && !Truthy(_t725) ? _t725 : GetK(GetC(I2_718, "W", ref _ic[124]), GetC((Truthy(m_720) ? ME_94 : OP_95), "paw", ref _ic[125])));
w_723 = (Truthy(m_720) ? wMe_103 : wOp_104);
return ((V)((Truthy((A_721 is var _t726 && !Truthy(_t726) ? _t726 : B2_722)) ? JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(r2_21, V.Undef, Call(lerp_20, V.Undef, GetIdx(A_721, 0D), GetIdx(B2_722, 0D), w_723))).S(" ").V(Call(r2_21, V.Undef, Call(lerp_20, V.Undef, GetIdx(A_721, 1D), GetIdx(B2_722, 1D), w_723))).S(") rotate(").V(Call(r2_21, V.Undef, (Truthy(m_720) ? rMe_105 : rOp_106))).S(") scale(").V(GetC(Q_709, "k", ref _ic[126])).S(")").S((Truthy(GetC(Q_709, "grip", ref _ic[128])) ? JsStrBuf.Begin().S(" translate(0 ").N((-ToNum(GetC(Q_709, "grip", ref _ic[127])))).S(")").End() : "")).S("\">").V(GetC(Q_709, "pad", ref _ic[129])).S("</g>").End() : "")));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
learn_113 = Fn((V _arrowThis735, int _argc727, V c_733, V Q_734, V _a731, V _a732, V[] _rest728) => {
V p_736 = default;
V o_737 = default;
p_736 = ((GetC(c_733, "I", ref _ic[131]) is var _t738 && !Truthy(_t738) ? _t738 : GetC(GetC(c_733, "I", ref _ic[132]), "W", ref _ic[133])) is var _t739 && !Truthy(_t739) ? _t739 : GetK(GetC(GetC(c_733, "I", ref _ic[134]), "W", ref _ic[135]), GetC(Q_734, "paw", ref _ic[136])));
if (!(Truthy(p_736))) {
return default;
}
o_737 = Arr(((V)((ToNum(GetIdx(p_736, 0D)) - 50D))), ((V)((ToNum(GetIdx(p_736, 1D)) - 93D))));
Set(Q_734, "off", (Truthy(GetC(Q_734, "offN", ref _ic[139])) ? Arr(Call(lerp_20, V.Undef, GetIdx(GetC(Q_734, "off", ref _ic[137]), 0D), GetIdx(o_737, 0D), ((V)(0.5))), Call(lerp_20, V.Undef, GetIdx(GetC(Q_734, "off", ref _ic[138]), 1D), GetIdx(o_737, 1D), ((V)(0.5)))) : o_737));
IncM(Q_734, "offN", 1D, false);
return default;
}, 2, "", true);
scoreTx_114 = Call(D_18, V.Undef, ((V)("div")), NewObj(2).Put("cls", ((V)("yg-pill"))).Put("style", ((V)("position:absolute;left:50%;top:12.5%;transform:translateX(-50%);font-size:14px;padding:6px 12px;white-space:nowrap;"))).V, InvokeC(stage_59, "querySelector", ref _ic[140], ((V)(".yg-hud"))));
myHitAt_115 = ((V)((-9D)));
px_116 = 0D;
pxT_117 = ((V)(0D));
pv_118 = 0D;
ox_119 = ((V)(0D));
oxT_120 = ((V)(0D));
ov_121 = 0D;
b_122 = V.Null;
pts_123 = Arr(((V)(0D)), ((V)(0D)));
rally_124 = 0D;
best_125 = 0D;
serve_126 = ((V)(0D));
serveN_127 = 0D;
phase_128 = new JsStrBuf("serve");
ph0_129 = ((V)(0D));
tNow_130 = ((V)(0D));
swingP_131 = ((V)((-9D)));
swingO_132 = ((V)((-9D)));
lastHit_133 = ((V)(0D));
skill_134 = ((V)(0.55));
trailPts_135 = Arr();
dustAt_136 = 0D;
pvPrev_137 = 0D;
say_138 = Fn((V _arrowThis746, int _argc740, V _a742, V _a743, V _a744, V _a745, V[] _rest741) => {
Set(scoreTx_114, "textContent", ((V)(JsStrBuf.Begin().S("You ").V(GetIdx(pts_123, 0D)).S(" \u2013 ").V(GetIdx(pts_123, 1D)).S(" ").V(okName_89).End())));
InvokeC(ctx_40, "timer", ref _ic[141], ((V)("")));
return default;
}, 0, "", true);
api_146 = NewObj(10).Put("oppKey", ok_88).Put("start", Fn((V _self747, int _argc748, V _a750, V _a751, V _a752, V _a753, V[] _rest749) => {
if (_self747.IsNullish) _self747 = GlobalV;
Set(api_146, "_done", (false ? V.True : V.False));
pts_123 = Arr(((V)(0D)), ((V)(0D)));
rally_124 = 0D;
best_125 = 0D;
serveN_127 = 0D;
InvokeC(ctx_40, "setScore", ref _ic[142], ((V)(0D)));
Call(say_138, V.Undef);
Call(newBall_139, V.Undef, ((V)(0D)));
InvokeC(me_91, "play", ref _ic[143], ((V)("idle")));
InvokeC(opp_90, "play", ref _ic[144], ((V)("idle")));
return default;
}, 0, "start", false)).Put("down", Fn((V _self754, int _argc755, V p_761, V _a758, V _a759, V _a760, V[] _rest756) => {
if (_self754.IsNullish) _self754 = GlobalV;
pxT_117 = Call(fingerToPx_71, V.Undef, GetC(p_761, "x", ref _ic[145]));
if (((string.Equals(phase_128.Str, "serve") && SEqN(serve_126, 0D)) && ((ToNum(tNow_130) - ToNum(ph0_129)) > 300D))) {
phase_128.Set("play");
InvokeC(ctx_40, "hint", ref _ic[146], ((V)("")));
Set(b_122, "x", Call(faceMe_110, V.Undef));
Call(hitByMe_141, V.Undef, ((V)(1D)));
}
return default;
}, 1, "down", false)).Put("move", Fn((V _self762, int _argc763, V p_769, V _a766, V _a767, V _a768, V[] _rest764) => {
if (_self762.IsNullish) _self762 = GlobalV;
pxT_117 = Call(fingerToPx_71, V.Undef, GetC(p_769, "x", ref _ic[147]));
return default;
}, 1, "move", false)).Put("key", Fn((V _self770, int _argc771, V k_777, V dn_778, V _a775, V _a776, V[] _rest772) => {
if (_self770.IsNullish) _self770 = GlobalV;
if (!(Truthy(dn_778))) {
return default;
}
if (SEqS(k_777, "ArrowLeft")) {
pxT_117 = Call(cl_19, V.Undef, ((V)((ToNum(pxT_117) - 0.15))), ((V)((-PXM_63))), ((V)(PXM_63)));
return (true ? V.True : V.False);
}
if (SEqS(k_777, "ArrowRight")) {
pxT_117 = Call(cl_19, V.Undef, Add(pxT_117, ((V)(0.15))), ((V)((-PXM_63))), ((V)(PXM_63)));
return (true ? V.True : V.False);
}
if ((SEqS(k_777, " ") || SEqS(k_777, "ArrowUp"))) {
InvokeC(api_146, "down", ref _ic[148], NewObj(1).Put("x", ((V)((((ToNum(W_43) / 2D) + PAN0_60) + (px_116 * (ToNum(KP_62) - PANK_61)))))).V);
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis785, int _argc779, V _a781, V _a782, V _a783, V _a784, V[] _rest780) => {
return NewObj(13).Put("phase", ((V)(phase_128.Str))).Put("pts", InvokeC(pts_123, "slice", ref _ic[149])).Put("rally", ((V)(rally_124))).Put("best", ((V)(best_125))).Put("b", (b_122 is var _t794 && !Truthy(_t794) ? _t794 : InvokeC(Arr(GetC(b_122, "x", ref _ic[151]), GetC(b_122, "y", ref _ic[152]), GetC(b_122, "z", ref _ic[153])), "map", ref _ic[154], Fn((V _arrowThis793, int _argc786, V v_792, V _a789, V _a790, V _a791, V[] _rest787) => {
return ((V)(ToNum(InvokeC(v_792, "toFixed", ref _ic[150], ((V)(2D))))));
}, 1, "", true)))).Put("px", ((V)(ToNum(InvokeC(((V)(px_116)), "toFixed", ref _ic[155], ((V)(2D))))))).Put("off", InvokeC(GetC((GeN(wMe_103, 0.5) ? ME_94 : MEL_97), "off", ref _ic[157]), "map", ref _ic[158], Fn((V _arrowThis802, int _argc795, V v_801, V _a798, V _a799, V _a800, V[] _rest796) => {
return ((V)(ToNum(InvokeC(v_801, "toFixed", ref _ic[156], ((V)(1D))))));
}, 1, "", true))).Put("offO", InvokeC(GetC((GeN(wOp_104, 0.5) ? OP_95 : OPL_98), "off", ref _ic[160]), "map", ref _ic[161], Fn((V _arrowThis810, int _argc803, V v_809, V _a806, V _a807, V _a808, V[] _rest804) => {
return ((V)(ToNum(InvokeC(v_809, "toFixed", ref _ic[159], ((V)(1D))))));
}, 1, "", true))).Put("hand", ((V)((GeN(wMe_103, 0.5) ? "right" : "left")))).Put("handO", ((V)((GeN(wOp_104, 0.5) ? "right" : "left")))).Put("u", ((V)(ToNum(InvokeC(meU_99, "toFixed", ref _ic[162], ((V)(2D))))))).Put("uO", ((V)(ToNum(InvokeC(opU_101, "toFixed", ref _ic[163], ((V)(2D))))))).Put("ox", ((V)(ToNum(InvokeC(ox_119, "toFixed", ref _ic[164], ((V)(2D))))))).V;
}, 0, "_state", true)).Put("_aimAt", Fn((V _arrowThis817, int _argc811, V _a813, V _a814, V _a815, V _a816, V[] _rest812) => {
if (Truthy((b_122 is var _t818 && !Truthy(_t818) ? _t818 : (LtN(GetC(b_122, "vz", ref _ic[165]), 0D) ? V.True : V.False)))) {
double tz_819 = 0;
tz_819 = ((ZP_54 - ToNum(GetC(b_122, "z", ref _ic[166]))) / ToNum(GetC(b_122, "vz", ref _ic[167])));
pxT_117 = Call(cl_19, V.Undef, Add(GetC(b_122, "x", ref _ic[168]), ((V)((ToNum(GetC(b_122, "vx", ref _ic[169])) * tz_819)))), ((V)((-PXM_63))), ((V)(PXM_63)));
}
return default;
}, 0, "_aimAt", true)).Put("celebrate", Fn((V _self820, int _argc821, V st_827, V _a824, V _a825, V _a826, V[] _rest822) => {
if (_self820.IsNullish) _self820 = GlobalV;
Set(api_146, "_done", (true ? V.True : V.False));
InvokeC(me_91, "pose", ref _ic[170], NewObj(1).Put("armL", ((V)(60D))).V);
InvokeC(me_91, "yaw", ref _ic[171], ((V)(0D)));
InvokeC(me_91, "play", ref _ic[172], ((V)((GeN(st_827, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self828, int _argc829, V dt_835, V t_836, V _a833, V _a834, V[] _rest830) => {
double px0_837 = 0;
V tgt_838 = default;
double sp_839 = 0;
V ox0_840 = default;
V windMe_841 = default;
V windOp_842 = default;
V runMe_843 = default;
V runOp_844 = default;
if (_self828.IsNullish) _self828 = GlobalV;
tNow_130 = t_836;
px0_837 = px_116;
tgt_838 = pxT_117;
if (Truthy((((b_122 is var _t845 && !Truthy(_t845) ? _t845 : (string.Equals(phase_128.Str, "play") ? V.True : V.False)) is var _t846 && !Truthy(_t846) ? _t846 : (LtN(GetC(b_122, "vz", ref _ic[173]), 0D) ? V.True : V.False)) is var _t847 && !Truthy(_t847) ? _t847 : (GtN(GetC(b_122, "z", ref _ic[174]), ZP_54) ? V.True : V.False)))) {
double tz_848 = 0;
V gx_849 = default;
double s_850 = 0;
tz_848 = ((ZP_54 - ToNum(GetC(b_122, "z", ref _ic[175]))) / ToNum(GetC(b_122, "vz", ref _ic[176])));
gx_849 = Add(GetC(b_122, "x", ref _ic[177]), ((V)((ToNum(GetC(b_122, "vx", ref _ic[178])) * tz_848))));
s_850 = ((System.Math.Abs((ToNum(gx_849) - ToNum(pxT_117))) > 0.04) ? Sign((ToNum(gx_849) - ToNum(pxT_117))) : meUT_100);
tgt_838 = Call(cl_19, V.Undef, Add(pxT_117, Call(cl_19, V.Undef, ((V)(((ToNum(gx_849) - (s_850 * ToNum(Call(dMe_108, V.Undef, ((V)(s_850)))))) - ToNum(pxT_117)))), ((V)((-ASSIST_66))), ((V)(ASSIST_66)))), ((V)((-PXM_63))), ((V)(PXM_63)));
}
px_116 = (px_116 + ((ToNum(tgt_838) - px_116) * (1D - FdLibm.Exp(((-ToNum(dt_835)) * 12D)))));
pv_118 = ((px_116 - px0_837) / Max(ToNum(dt_835), 0.001));
if (Truthy((((b_122 is var _t851 && !Truthy(_t851) ? _t851 : (string.Equals(phase_128.Str, "serve") ? V.True : V.False)) is var _t852 && !Truthy(_t852) ? _t852 : (SEqN(serve_126, 1D) ? V.True : V.False)) is var _t853 && !Truthy(_t853) ? _t853 : (((ToNum(t_836) - ToNum(ph0_129)) > 900D) ? V.True : V.False)))) {
phase_128.Set("play");
Call(hitByOpp_142, V.Undef);
}
if (Truthy(((b_122 is var _t854 && !Truthy(_t854) ? _t854 : (string.Equals(phase_128.Str, "serve") ? V.True : V.False)) is var _t855 && !Truthy(_t855) ? _t855 : (SEqN(serve_126, 0D) ? V.True : V.False)))) {
Set(b_122, "x", Call(faceMe_110, V.Undef));
Set(b_122, "y", ((V)(((TY_51 + 0.3) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_836) - ToNum(ph0_129)) / 260D))) * 0.15)))));
Set(b_122, "z", ((V)((ZP_54 + 0.02))));
}
if (Truthy((b_122 is var _t856 && !Truthy(_t856) ? _t856 : ((string.Equals(phase_128.Str, "play") || string.Equals(phase_128.Str, "point")) ? V.True : V.False)))) {
double n_857 = 0;
n_857 = 4D;
{
double i_858 = 0;
i_858 = 0D;
while (true) {
if (!((i_858 < n_857))) break;
double h_860 = 0;
V pz_861 = default;
h_860 = (ToNum(dt_835) / n_857);
pz_861 = GetC(b_122, "z", ref _ic[179]);
OpSet(b_122, "vy", 1, ((V)((G_46 * h_860))));
OpSet(b_122, "x", 0, ((V)((ToNum(GetC(b_122, "vx", ref _ic[180])) * h_860))));
OpSet(b_122, "y", 0, ((V)((ToNum(GetC(b_122, "vy", ref _ic[181])) * h_860))));
OpSet(b_122, "z", 0, ((V)((ToNum(GetC(b_122, "vz", ref _ic[182])) * h_860))));
if (((((LeN(GetC(b_122, "y", ref _ic[183]), (TY_51 + BR_53)) && LtN(GetC(b_122, "vy", ref _ic[184]), 0D)) && (System.Math.Abs(ToNum(GetC(b_122, "x", ref _ic[185]))) <= TW_47)) && GeN(GetC(b_122, "z", ref _ic[186]), Z0_48)) && LeN(GetC(b_122, "z", ref _ic[187]), Z1_49))) {
double hs_862 = 0;
Set(b_122, "y", ((V)((TY_51 + BR_53))));
Set(b_122, "vy", ((V)(((-ToNum(GetC(b_122, "vy", ref _ic[188]))) * 0.82))));
IncM(b_122, "bounces", 1D, false);
InvokeC(SFX_23, "tap", ref _ic[189]);
hs_862 = (LtN(GetC(b_122, "z", ref _ic[190]), ZN_50) ? 0D : 1D);
if (string.Equals(phase_128.Str, "play")) {
if (SEqN(lastHit_133, hs_862)) {
Call(point_143, V.Undef, (SEqN(lastHit_133, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_133, 1D) ? "Fault!" : "Fault"))));
} else {
if (GeN(GetC(b_122, "bounces", ref _ic[191]), 2D)) {
Call(point_143, V.Undef, ((hs_862 == 1D) ? V.True : V.False), ((hs_862 == 1D) ? ((V)("Point!")) : V.Null));
}
}
}
}
if ((((string.Equals(phase_128.Str, "play") && (((ToNum(pz_861) - ZN_50) * (ToNum(GetC(b_122, "z", ref _ic[192])) - ZN_50)) <= 0D)) && LtN(GetC(b_122, "y", ref _ic[193]), ((TY_51 + NH_52) + BR_53))) && (System.Math.Abs(ToNum(GetC(b_122, "x", ref _ic[194]))) < (TW_47 + 0.06)))) {
Set(b_122, "vz", ((V)(((-ToNum(GetC(b_122, "vz", ref _ic[195]))) * 0.15))));
OpSet(b_122, "vx", 2, ((V)(0.3)));
InvokeC(SFX_23, "thud", ref _ic[196]);
Call(point_143, V.Undef, (SEqN(lastHit_133, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_133, 1D) ? "Net!" : "Into the net"))));
}
if (LtN(GetC(b_122, "y", ref _ic[197]), BR_53)) {
if ((string.Equals(phase_128.Str, "play") && SEqN(GetC(b_122, "bounces", ref _ic[198]), 0D))) {
Call(point_143, V.Undef, (SEqN(lastHit_133, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_133, 1D) ? "Out!" : "Out"))));
}
Set(b_122, "y", ((V)(BR_53)));
Set(b_122, "vy", ((V)(((-ToNum(GetC(b_122, "vy", ref _ic[199]))) * 0.5))));
OpSet(b_122, "vx", 2, ((V)(0.7)));
OpSet(b_122, "vz", 2, ((V)(0.7)));
}
if (string.Equals(phase_128.Str, "play")) {
if (((LtN(GetC(b_122, "vz", ref _ic[200]), 0D) && GeN(pz_861, ZP_54)) && LtN(GetC(b_122, "z", ref _ic[201]), ZP_54))) {
if (SEqN(GetC(b_122, "bounces", ref _ic[202]), 0D)) {
Call(point_143, V.Undef, (true ? V.True : V.False), ((V)("Out!")));
} else {
if (Truthy(((LtN(GetC(b_122, "y", ref _ic[203]), (TY_51 + 0.75)) ? V.True : V.False) is var _t863 && !Truthy(_t863) ? _t863 : Call(reachMe_112, V.Undef, GetC(b_122, "x", ref _ic[204]))))) {
Call(hitByMe_141, V.Undef);
}
}
}
if (LtN(GetC(b_122, "z", ref _ic[205]), (ZP_54 - 0.35))) {
Call(point_143, V.Undef, (false ? V.True : V.False), V.Null);
}
if (((GtN(GetC(b_122, "vz", ref _ic[206]), 0D) && LeN(pz_861, ZO_55)) && GtN(GetC(b_122, "z", ref _ic[207]), ZO_55))) {
if (SEqN(GetC(b_122, "bounces", ref _ic[208]), 0D)) {
Call(point_143, V.Undef, (false ? V.True : V.False), ((V)("Out")));
} else {
if (LtN(GetC(b_122, "y", ref _ic[209]), (TY_51 + 0.75))) {
double dx_864 = 0;
V pMiss_865 = default;
dx_864 = System.Math.Abs((ToNum(GetC(b_122, "x", ref _ic[210])) - ToNum(Call(faceOp_111, V.Undef))));
pMiss_865 = Call(cl_19, V.Undef, ((V)((((0.01 + (rally_124 * 0.002)) + ((dx_864 / 0.13) * 0.15)) - ((ToNum(skill_134) - 0.5) * 0.08)))), ((V)(0.01)), ((V)(0.4)));
if (((dx_864 < 0.13) && Gt(InvokeC(G("Math"), "random", ref _ic[211]), pMiss_865))) {
Call(hitByOpp_142, V.Undef);
} else {
if ((dx_864 < 0.2)) {
swingO_132 = tNow_130;
}
}
}
}
}
if (GtN(GetC(b_122, "z", ref _ic[212]), (ZO_55 + 0.4))) {
Call(point_143, V.Undef, (true ? V.True : V.False), ((V)("Point!")));
}
}
i_858++;
}
}
}
if ((string.Equals(phase_128.Str, "point") && ((ToNum(t_836) - ToNum(ph0_129)) > 1200D))) {
if ((GeN(GetIdx(pts_123, 0D), 7D) || GeN(GetIdx(pts_123, 1D), 7D))) {
V won_866 = default;
phase_128.Set("done");
won_866 = (Gt(GetIdx(pts_123, 0D), GetIdx(pts_123, 1D)) ? V.True : V.False);
if (Truthy(won_866)) {
Invoke(ctx_40, "add", ((V)((50D + (best_125 * 5D)))), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.46))), ((V)(JsStrBuf.Begin().S("You win! +").N((50D + (best_125 * 5D))).End())), ((V)("#ffe36e")));
} else {
InvokeC(ctx_40, "add", ref _ic[213], ((V)((best_125 * 5D))));
}
InvokeC(ctx_40, "finish", ref _ic[214], NewObj(3).Put("title", ((V)((Truthy(won_866) ? "You win!" : JsStrBuf.Begin().V(okName_89).S(" wins").End())))).Put("sub", ((V)(JsStrBuf.Begin().S("You ").V(GetIdx(pts_123, 0D)).S(" \u2013 ").V(GetIdx(pts_123, 1D)).S(" \u00b7 best rally ").N(best_125).End()))).Put("delay", ((V)(900D))).V);
} else {
serveN_127++;
Call(newBall_139, V.Undef, ((V)((System.Math.Floor((serveN_127 / 2D)) % 2D))));
}
}
if (Truthy(((b_122 is var _t867 && !Truthy(_t867) ? _t867 : (string.Equals(phase_128.Str, "play") ? V.True : V.False)) is var _t868 && !Truthy(_t868) ? _t868 : (GtN(GetC(b_122, "vz", ref _ic[215]), 0D) ? V.True : V.False)))) {
if (((ToNum(t_836) - ToNum(myHitAt_115)) > ((0.2 - (ToNum(skill_134) * 0.1)) * 1000D))) {
double tz_869 = 0;
V gx_870 = default;
double err_871 = 0;
tz_869 = ((ZO_55 - ToNum(GetC(b_122, "z", ref _ic[216]))) / ToNum(GetC(b_122, "vz", ref _ic[217])));
gx_870 = Add(GetC(b_122, "x", ref _ic[218]), ((V)((ToNum(GetC(b_122, "vx", ref _ic[219])) * tz_869))));
err_871 = (((1D - ToNum(skill_134)) * 0.16) * FdLibm.Sin(((ToNum(t_836) / 300D) + rally_124)));
if ((System.Math.Abs((ToNum(gx_870) - ToNum(ox_119))) > 0.04)) {
opSide_107 = Sign((ToNum(gx_870) - ToNum(ox_119)));
} else {
if (!(NumTruthy(opSide_107))) {
opSide_107 = opUT_102;
}
}
oxT_120 = Call(cl_19, V.Undef, ((V)(((ToNum(gx_870) - (opSide_107 * ToNum(Call(dOp_109, V.Undef, ((V)(opSide_107)))))) + err_871))), ((V)((-OXM_67))), ((V)(OXM_67)));
}
} else {
if ((!string.Equals(phase_128.Str, "serve") || SEqN(serve_126, 0D))) {
oxT_120 = Call(lerp_20, V.Undef, oxT_120, ((V)(0D)), ((V)((1D - FdLibm.Exp(((-ToNum(dt_835)) * 2D))))));
}
}
sp_839 = (0.7 + (ToNum(skill_134) * 0.7));
ox0_840 = ox_119;
ox_119 = Add(ox_119, Call(cl_19, V.Undef, ((V)((ToNum(oxT_120) - ToNum(ox_119)))), ((V)(((-sp_839) * ToNum(dt_835)))), ((V)((sp_839 * ToNum(dt_835))))));
if ((string.Equals(phase_128.Str, "serve") && SEqN(serve_126, 1D))) {
ox_119 = Call(lerp_20, V.Undef, ox_119, ((V)(0D)), ((V)(0.1)));
Set(b_122, "x", Call(faceOp_111, V.Undef));
Set(b_122, "y", ((V)(((TY_51 + 0.28) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_836) - ToNum(ph0_129)) / 240D))) * 0.12)))));
Set(b_122, "z", ((V)((ZO_55 - 0.02))));
}
ov_121 = ((ToNum(ox_119) - ToNum(ox0_840)) / Max(ToNum(dt_835), 0.001));
windMe_841 = (Truthy((((b_122 is var _t872 && !Truthy(_t872) ? _t872 : (string.Equals(phase_128.Str, "play") ? V.True : V.False)) is var _t873 && !Truthy(_t873) ? _t873 : (LtN(GetC(b_122, "vz", ref _ic[222]), 0D) ? V.True : V.False)) is var _t874 && !Truthy(_t874) ? _t874 : (GtN(GetC(b_122, "z", ref _ic[223]), ZP_54) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ToNum(GetC(b_122, "z", ref _ic[220])) - ZP_54) / (-ToNum(GetC(b_122, "vz", ref _ic[221])))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
windOp_842 = (Truthy((((b_122 is var _t875 && !Truthy(_t875) ? _t875 : (string.Equals(phase_128.Str, "play") ? V.True : V.False)) is var _t876 && !Truthy(_t876) ? _t876 : (GtN(GetC(b_122, "vz", ref _ic[226]), 0D) ? V.True : V.False)) is var _t877 && !Truthy(_t877) ? _t877 : (LtN(GetC(b_122, "z", ref _ic[227]), ZO_55) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ZO_55 - ToNum(GetC(b_122, "z", ref _ic[224]))) / ToNum(GetC(b_122, "vz", ref _ic[225]))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
runMe_843 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(pv_118) / 1.6))), ((V)(0D)), ((V)(1D)));
runOp_844 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(ov_121) / 1.4))), ((V)(0D)), ((V)(1D)));
if (Truthy(((((b_122 is var _t878 && !Truthy(_t878) ? _t878 : (string.Equals(phase_128.Str, "play") ? V.True : V.False)) is var _t879 && !Truthy(_t879) ? _t879 : (LtN(GetC(b_122, "vz", ref _ic[228]), 0D) ? V.True : V.False)) is var _t880 && !Truthy(_t880) ? _t880 : (GtN(GetC(b_122, "z", ref _ic[229]), ZP_54) ? V.True : V.False)) is var _t881 && !Truthy(_t881) ? _t881 : (((ToNum(t_836) - ToNum(swingP_131)) > 600D) ? V.True : V.False)))) {
double tz_882 = 0;
V gx_883 = default;
tz_882 = ((ToNum(GetC(b_122, "z", ref _ic[230])) - ZP_54) / (-ToNum(GetC(b_122, "vz", ref _ic[231]))));
gx_883 = Add(GetC(b_122, "x", ref _ic[232]), ((V)((ToNum(GetC(b_122, "vx", ref _ic[233])) * tz_882))));
if (Truthy((((tz_882 < 0.075) ? V.True : V.False) is var _t884 && !Truthy(_t884) ? _t884 : Call(reachMe_112, V.Undef, gx_883, ((V)(0.08)))))) {
swingP_131 = ((V)((ToNum(Add(t_836, ((V)((tz_882 * 1000D))))) - 60D)));
}
}
if (Truthy(((((b_122 is var _t885 && !Truthy(_t885) ? _t885 : (string.Equals(phase_128.Str, "play") ? V.True : V.False)) is var _t886 && !Truthy(_t886) ? _t886 : (GtN(GetC(b_122, "vz", ref _ic[234]), 0D) ? V.True : V.False)) is var _t887 && !Truthy(_t887) ? _t887 : (LtN(GetC(b_122, "z", ref _ic[235]), ZO_55) ? V.True : V.False)) is var _t888 && !Truthy(_t888) ? _t888 : (((ToNum(t_836) - ToNum(swingO_132)) > 600D) ? V.True : V.False)))) {
double tz_889 = 0;
V gx_890 = default;
tz_889 = ((ZO_55 - ToNum(GetC(b_122, "z", ref _ic[236]))) / ToNum(GetC(b_122, "vz", ref _ic[237])));
gx_890 = Add(GetC(b_122, "x", ref _ic[238]), ((V)((ToNum(GetC(b_122, "vx", ref _ic[239])) * tz_889))));
if (((tz_889 < 0.075) && (System.Math.Abs((ToNum(gx_890) - ToNum(Call(faceOp_111, V.Undef)))) < 0.2))) {
swingO_132 = ((V)((ToNum(Add(t_836, ((V)((tz_889 * 1000D))))) - 60D)));
}
}
{
V swM_891 = default;
V swO_892 = default;
double st_893 = 0;
swM_891 = ((((ToNum(t_836) - ToNum(swingP_131)) > (-60D)) && ((ToNum(t_836) - ToNum(swingP_131)) < 450D)) ? V.True : V.False);
swO_892 = ((((ToNum(t_836) - ToNum(swingO_132)) > (-60D)) && ((ToNum(t_836) - ToNum(swingO_132)) < 450D)) ? V.True : V.False);
if ((!(Truthy(swM_891)) && !(Truthy(GetC(api_146, "_done", ref _ic[240]))))) {
double s_894 = 0;
s_894 = 0D;
if (Truthy((((b_122 is var _t895 && !Truthy(_t895) ? _t895 : (string.Equals(phase_128.Str, "play") ? V.True : V.False)) is var _t896 && !Truthy(_t896) ? _t896 : (LtN(GetC(b_122, "vz", ref _ic[241]), 0D) ? V.True : V.False)) is var _t897 && !Truthy(_t897) ? _t897 : (GtN(GetC(b_122, "z", ref _ic[242]), ZP_54) ? V.True : V.False)))) {
double tz_898 = 0;
V gx_899 = default;
tz_898 = ((ZP_54 - ToNum(GetC(b_122, "z", ref _ic[243]))) / ToNum(GetC(b_122, "vz", ref _ic[244])));
gx_899 = Add(GetC(b_122, "x", ref _ic[245]), ((V)((ToNum(GetC(b_122, "vx", ref _ic[246])) * tz_898))));
if (((tz_898 < 0.45) && (System.Math.Abs((ToNum(gx_899) - px_116)) > 0.04))) {
s_894 = Sign((ToNum(gx_899) - px_116));
}
}
if ((!(NumTruthy(s_894)) && (System.Math.Abs(pv_118) > 0.3))) {
s_894 = Sign(pv_118);
}
if (NumTruthy(s_894)) {
meUT_100 = s_894;
}
}
if (!(Truthy(swO_892))) {
double s_900 = 0;
s_900 = (Truthy(((b_122 is var _t901 && !Truthy(_t901) ? _t901 : (string.Equals(phase_128.Str, "play") ? V.True : V.False)) is var _t902 && !Truthy(_t902) ? _t902 : (GtN(GetC(b_122, "vz", ref _ic[247]), 0D) ? V.True : V.False))) ? opSide_107 : 0D);
if ((!(NumTruthy(s_900)) && (System.Math.Abs(ov_121) > 0.3))) {
s_900 = Sign(ov_121);
}
if (NumTruthy(s_900)) {
opUT_102 = s_900;
}
}
st_893 = ((2D * ToNum(dt_835)) / SWT_70);
meU_99 = Add(meU_99, Call(cl_19, V.Undef, ((V)((meUT_100 - ToNum(meU_99)))), ((V)((-st_893))), ((V)(st_893))));
opU_101 = Add(opU_101, Call(cl_19, V.Undef, ((V)((opUT_102 - ToNum(opU_101)))), ((V)((-st_893))), ((V)(st_893))));
wMe_103 = Call(SM_57, V.Undef, ((V)((ToNum(Add(meU_99, ((V)(1D)))) / 2D))));
wOp_104 = Call(SM_57, V.Undef, ((V)((ToNum(Add(opU_101, ((V)(1D)))) / 2D))));
if (Truthy(GetC(me_91, "I", ref _ic[248]))) {
Set(GetC(me_91, "I", ref _ic[250]), "propArm", GetC((GeN(wMe_103, 0.5) ? ME_94 : MEL_97), "arm", ref _ic[249]));
}
if (Truthy(GetC(opp_90, "I", ref _ic[251]))) {
Set(GetC(opp_90, "I", ref _ic[253]), "propArm", GetC((GeN(wOp_104, 0.5) ? OP_95 : OPL_98), "arm", ref _ic[252]));
}
}
if (!(Truthy(GetC(api_146, "_done", ref _ic[254])))) {
rMe_105 = Call(poseCreature_145, V.Undef, me_91, ME_94, MEL_97, wMe_103, Call(swingPose_144, V.Undef, windMe_841, ((V)((ToNum(t_836) - ToNum(swingP_131))))), runMe_843, dt_835, ((V)(180D)), Call(cl_19, V.Undef, ((V)((pv_118 * 6D))), ((V)((-14D))), ((V)(14D))), NewObj(2).Put("tilt", Call(cl_19, V.Undef, ((V)((pv_118 * 5D))), ((V)((-7D))), ((V)(7D)))).Put("smile", ((V)((string.Equals(phase_128.Str, "point") ? 0D : 0.2)))).V);
}
rOp_106 = Call(poseCreature_145, V.Undef, opp_90, OP_95, OPL_98, wOp_104, Call(swingPose_144, V.Undef, windOp_842, ((V)((ToNum(t_836) - ToNum(swingO_132))))), runOp_844, dt_835, ((V)(0D)), Call(cl_19, V.Undef, ((V)(((-ov_121) * 6D))), ((V)((-16D))), ((V)(16D))), NewObj(1).Put("tilt", Call(cl_19, V.Undef, ((V)(((-ov_121) * 5D))), ((V)((-7D))), ((V)(7D)))).V);
pvPrev_137 = pv_118;
{
V mq_903 = default;
V oq_904 = default;
mq_903 = (SEqN(meU_99, 1D) ? ME_94 : (SEqN(meU_99, (-1D)) ? MEL_97 : V.Null));
oq_904 = (SEqN(opU_101, 1D) ? OP_95 : (SEqN(opU_101, (-1D)) ? OPL_98 : V.Null));
if (Truthy((((((mq_903 is var _t905 && !Truthy(_t905) ? _t905 : (GtN(t_836, 600D) ? V.True : V.False)) is var _t906 && !Truthy(_t906) ? _t906 : (LtN(GetC(mq_903, "offN", ref _ic[255]), 6D) ? V.True : V.False)) is var _t907 && !Truthy(_t907) ? _t907 : (LtN(windMe_841, 0.05) ? V.True : V.False)) is var _t908 && !Truthy(_t908) ? _t908 : (((ToNum(t_836) - ToNum(swingP_131)) > 700D) ? V.True : V.False)) is var _t909 && !Truthy(_t909) ? _t909 : (LtN(runMe_843, 0.05) ? V.True : V.False)))) {
Call(learn_113, V.Undef, me_91, mq_903);
}
if (Truthy((((((oq_904 is var _t910 && !Truthy(_t910) ? _t910 : (GtN(t_836, 600D) ? V.True : V.False)) is var _t911 && !Truthy(_t911) ? _t911 : (LtN(GetC(oq_904, "offN", ref _ic[256]), 6D) ? V.True : V.False)) is var _t912 && !Truthy(_t912) ? _t912 : (LtN(windOp_842, 0.05) ? V.True : V.False)) is var _t913 && !Truthy(_t913) ? _t913 : (((ToNum(t_836) - ToNum(swingO_132)) > 700D) ? V.True : V.False)) is var _t914 && !Truthy(_t914) ? _t914 : (LtN(runOp_844, 0.05) ? V.True : V.False)))) {
Call(learn_113, V.Undef, opp_90, oq_904);
}
}
{
Tup g_915 = default;
double k_916 = 0;
g_915 = CallT(P_45, V.Undef, ((V)(px_116)), ((V)((TY_51 + 0.11))), ((V)(ZP_54)));
k_916 = (MESZ_92 / 100D);
InvokeC(me_91, "set", ref _ic[259], g_915.Get(0), ((V)((ToNum(g_915.Get(1)) - (ToNum(Call(lerp_20, V.Undef, GetIdx(GetC(MEL_97, "off", ref _ic[257]), 1D), GetIdx(GetC(ME_94, "off", ref _ic[258]), 1D), wMe_103)) * k_916)))), ((V)(MESZ_92)));
}
{
Tup g_917 = default;
double k_918 = 0;
g_917 = CallT(P_45, V.Undef, ox_119, ((V)((TY_51 + 0.12))), ((V)(ZO_55)));
k_918 = (OPSZ_93 / 100D);
InvokeC(opp_90, "set", ref _ic[262], g_917.Get(0), ((V)((ToNum(g_917.Get(1)) - (ToNum(Call(lerp_20, V.Undef, GetIdx(GetC(OPL_98, "off", ref _ic[260]), 1D), GetIdx(GetC(OP_95, "off", ref _ic[261]), 1D), wOp_104)) * k_918)))), ((V)(OPSZ_93)));
}
{
double pan_919 = 0;
V tr_920 = default;
pan_919 = (PAN0_60 - (px_116 * PANK_61));
tr_920 = ((V)(JsStrBuf.Begin().S("translateX(").V(Call(r2_21, V.Undef, ((V)(((pan_919 / ToNum(W_43)) * 100D))))).S("%)").End()));
InvokeC(Arr(scene_73, bg_41, oppL_74, tbl_75, GetC(ctx_40, "crl", ref _ic[266]), fg_42), "forEach", ref _ic[267], Fn((V _arrowThis928, int _argc921, V e_927, V _a924, V _a925, V _a926, V[] _rest922) => {
if (!SEq(GetC(GetC(e_927, "style", ref _ic[263]), "transform", ref _ic[264]), tr_920)) {
Set(GetC(e_927, "style", ref _ic[265]), "transform", tr_920);
}
return default;
}, 1, "", true));
}
if (Truthy(b_122)) {
Tup s_929 = default;
double r_930 = 0;
V lay_931 = default;
V onT_932 = default;
double gy_933 = 0;
Tup g0_934 = default;
V hk_935 = default;
s_929 = CallT(P_45, V.Undef, GetC(b_122, "x", ref _ic[268]), GetC(b_122, "y", ref _ic[269]), GetC(b_122, "z", ref _ic[270]));
r_930 = Max(3.4, ((BR_53 * ToNum(s_929.Get(2))) * 1.4));
InvokeC(ball_85, "setAttribute", ref _ic[271], ((V)("cx")), Call(r2_21, V.Undef, s_929.Get(0)));
InvokeC(ball_85, "setAttribute", ref _ic[272], ((V)("cy")), Call(r2_21, V.Undef, s_929.Get(1)));
InvokeC(ball_85, "setAttribute", ref _ic[273], ((V)("r")), Call(r2_21, V.Undef, ((V)(r_930))));
lay_931 = (GtN(GetC(b_122, "z", ref _ic[275]), ZN_50) ? ballFar_80 : (GtN(GetC(b_122, "z", ref _ic[274]), 0.2) ? ballNear_82 : ballBack_83));
if (!SEq(GetC(ball_85, "parentNode", ref _ic[276]), lay_931)) {
InvokeC(lay_931, "appendChild", ref _ic[277], trail_86);
InvokeC(lay_931, "appendChild", ref _ic[278], ball_85);
}
if (!SEq(GetC(ballSh_84, "parentNode", ref _ic[279]), (GtN(GetC(b_122, "z", ref _ic[280]), ZN_50) ? tbl_75 : ballNear_82))) {
if (GtN(GetC(b_122, "z", ref _ic[281]), ZN_50)) {
InvokeC(tbl_75, "insertBefore", ref _ic[282], ballSh_84, ballFar_80);
} else {
InvokeC(ballNear_82, "insertBefore", ref _ic[284], ballSh_84, GetC(ballNear_82, "firstChild", ref _ic[283]));
}
}
onT_932 = ((((System.Math.Abs(ToNum(GetC(b_122, "x", ref _ic[285]))) <= TW_47) && GeN(GetC(b_122, "z", ref _ic[286]), Z0_48)) && LeN(GetC(b_122, "z", ref _ic[287]), Z1_49)) ? V.True : V.False);
gy_933 = (Truthy(onT_932) ? TY_51 : 0D);
g0_934 = CallT(P_45, V.Undef, GetC(b_122, "x", ref _ic[288]), ((V)(gy_933)), GetC(b_122, "z", ref _ic[289]));
hk_935 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(b_122, "y", ref _ic[290])) - gy_933) / 1D)))), ((V)(0.2)), ((V)(1D)));
InvokeC(ballSh_84, "setAttribute", ref _ic[291], ((V)("cx")), Call(r2_21, V.Undef, g0_934.Get(0)));
InvokeC(ballSh_84, "setAttribute", ref _ic[292], ((V)("cy")), Call(r2_21, V.Undef, g0_934.Get(1)));
InvokeC(ballSh_84, "setAttribute", ref _ic[293], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((r_930 * 1.2) * ToNum(hk_935))))));
InvokeC(ballSh_84, "setAttribute", ref _ic[294], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((r_930 * 0.5) * ToNum(hk_935))))));
InvokeC(ballSh_84, "setAttribute", ref _ic[295], ((V)("opacity")), Call(r2_21, V.Undef, ((V)((0.35 * ToNum(hk_935))))));
InvokeC(trailPts_135, "push", ref _ic[296], Arr(s_929.Get(0), s_929.Get(1)));
if (GtN(GetC(trailPts_135, "length", ref _ic[297]), 6D)) {
InvokeC(trailPts_135, "shift", ref _ic[298]);
}
InvokeC(trail_86, "setAttribute", ref _ic[301], ((V)("d")), ((V)((string.Equals(phase_128.Str, "play") ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(trailPts_135, "map", ref _ic[299], Fn((V _arrowThis943, int _argc936, V q_942, V _a939, V _a940, V _a941, V[] _rest937) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetIdx(q_942, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(q_942, 1D))).End()));
}, 1, "", true)), "join", ref _ic[300], ((V)("L")))).End() : ""))));
}
return default;
}, 2, "update", false)).Put("destroy", Fn((V _self944, int _argc945, V _a947, V _a948, V _a949, V _a950, V[] _rest946) => {
if (_self944.IsNullish) _self944 = GlobalV;
InvokeC(Arr(bg_41, GetC(ctx_40, "crl", ref _ic[303]), fg_42), "forEach", ref _ic[304], Fn((V _arrowThis958, int _argc951, V e_957, V _a954, V _a955, V _a956, V[] _rest952) => {
Set(GetC(e_957, "style", ref _ic[302]), "transform", ((V)("")));
return default;
}, 1, "", true));
InvokeC(Arr(me_91, opp_90), "forEach", ref _ic[309], Fn((V _arrowThis966, int _argc959, V c_965, V _a962, V _a963, V _a964, V[] _rest960) => {
if (Truthy(GetC(c_965, "I", ref _ic[305]))) {
Set(GetC(c_965, "I", ref _ic[306]), "propFn", V.Null);
Set(GetC(c_965, "I", ref _ic[307]), "propArm", V.Null);
Set(GetC(c_965, "I", ref _ic[308]), "propK", V.Null);
}
return default;
}, 1, "", true));
InvokeC(opp_90, "destroy", ref _ic[310]);
InvokeC(oppL_74, "remove", ref _ic[311]);
InvokeC(tbl_75, "remove", ref _ic[312]);
InvokeC(scene_73, "remove", ref _ic[313]);
return default;
}, 0, "destroy", false)).V;
InvokeC(ballFarSh_79, "remove", ref _ic[314]);
Call(newBall_139, V.Undef, ((V)(0D)));
Call(say_138, V.Undef);
return api_146;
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
