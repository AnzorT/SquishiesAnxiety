// yg-pong.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_pong_js
    {

        // eo (yg-pong.js:35), called directly
        static double H452(double u_453) { return (1D - ((1D - u_453) * (1D - u_453))); }
        static readonly IC[] _ic = new IC[287];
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
InvokeC(YG_16, "add", ref _ic[286], NewObj(11).Put("id", ((V)("pong"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Ping-Pong"))).Put("item", ((V)("Ping-Pong Table"))).Put("color", ((V)("#2f9e6f"))).Put("icon", ICON_24).Put("stars", Arr(((V)(100D)), ((V)(160D)), ((V)(220D)))).Put("coinK", ((V)(0.25))).Put("hint", ((V)("Slide left and right to move \u00b7 first to 7"))).Put("how", Arr(((V)("Slide your finger left and right: your creature runs to the ball and swings by itself.")), ((V)("Hit it on the paddle's edge (or while running) to angle your shot.")), ((V)("First to 7 wins. Long rallies score extra!")))).Put("make", Fn((V _self33, int _argc34, V ctx_40, V _a37, V _a38, V _a39, V[] _rest35) => {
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
V learn_94 = default;
V scoreTx_95 = default;
V myHitAt_96 = default;
double px_97 = 0;
V pxT_98 = default;
double pv_99 = 0;
V ox_100 = default;
V oxT_101 = default;
double ov_102 = 0;
V b_103 = default;
V pts_104 = default;
double rally_105 = 0;
double best_106 = 0;
V serve_107 = default;
double serveN_108 = 0;
JsStrBuf phase_109 = null;
V ph0_110 = default;
V tNow_111 = default;
V swingP_112 = default;
V swingO_113 = default;
V lastHit_114 = default;
V skill_115 = default;
V trailPts_116 = default;
double dustAt_117 = 0;
double pvPrev_118 = 0;
V say_119 = default;
V newBall_120 = default;
V send_121 = default;
V hitByMe_122 = default;
V hitByOpp_123 = default;
V point_124 = default;
V swingPose_125 = default;
V poseCreature_126 = default;
V api_127 = default;
if (_self33.IsNullish) _self33 = GlobalV;
drawScene_75 = Fn((V _self128, int _argc129, V sv_135, V _a132, V _a133, V _a134, V[] _rest130) => {
V k0_136 = default;
V gp_137 = default;
double FT_138 = 0;
V far_139 = default;
V tree_140 = default;
if (_self128.IsNullish) _self128 = GlobalV;
k0_136 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_56))).Get(2);
gp_137 = Fn((V _arrowThis149, int _argc141, V x_147, V z_148, V _a145, V _a146, V[] _rest142) => {
return Call(P_45, V.Undef, x_147, ((V)(0D)), z_148);
}, 2, "", true);
Set(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_135), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"ppSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62b4f0\"/><stop offset=\"0.7\" stop-color=\"#aedcfa\"/><stop offset=\"1\" stop-color=\"#e2f4ff\"/></linearGradient>").S("<radialGradient id=\"ppSunG\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"ppLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8fcf62\"/><stop offset=\"1\" stop-color=\"#4f9a3c\"/></linearGradient>").S("<linearGradient id=\"ppFence\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c98f58\"/><stop offset=\"1\" stop-color=\"#a8703e\"/></linearGradient>").S("<linearGradient id=\"ppStone\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#d8d0c2\"/><stop offset=\"1\" stop-color=\"#bdb3a2\"/></linearGradient>").S("<radialGradient id=\"ppSun\" cx=\"88%\" cy=\"6%\" r=\"90%\"><stop offset=\"0\" stop-color=\"#fff4c8\" stop-opacity=\"0.4\"/><stop offset=\"1\" stop-color=\"#fff4c8\" stop-opacity=\"0\"/></radialGradient>").S("<filter id=\"ppGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.7\" numOctaves=\"3\" seed=\"8\"/><feColorMatrix values=\"0 0 0 0 0.3  0 0 0 0 0.28  0 0 0 0 0.25  0 0 0 0.5 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").End())));
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-160D)))).Put("y", ((V)((-20D)))).Put("width", Add(W_43, ((V)(320D)))).Put("height", ((V)(380D))).Put("fill", ((V)("url(#ppSky)"))).V, sv_135);
FT_138 = (ToNum(CallT(P_45, V.Undef, ((V)(0D)), ((V)(1.45)), ((V)(GZ_56))).Get(1)) - 142D);
far_139 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)(FT_138)))).S(")").End()))).V, sv_135);
InvokeC(Arr(Arr(((V)(40D)), ((V)(96D)), ((V)(0.7))), Arr(((V)(210D)), ((V)(70D)), ((V)(0.55))), Arr(((V)(430D)), ((V)(104D)), ((V)(0.6))), Arr(((V)((-90D))), ((V)(70D)), ((V)(0.5))), Arr(((V)(620D)), ((V)(80D)), ((V)(0.6))), Arr(((V)(760D)), ((V)(60D)), ((V)(0.5)))), "forEach", ref _ic[4], Fn((V _arrowThis163, int _argc150, V _a152, V _a153, V _a154, V _a155, V[] _rest151) => {
V g_164 = default;
V x_158 = default;
V y_160 = default;
V k_162 = default;
{ V _t156 = ListOf(_a152);
{ V _t157 = GetIdx(_t156, 0D);
x_158 = _t157; }
{ V _t159 = GetIdx(_t156, 1D);
y_160 = _t159; }
{ V _t161 = GetIdx(_t156, 2D);
k_162 = _t161; }
}
g_164 = Call(S_17, V.Undef, ((V)("g")), NewObj(2).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(x_158).S(" ").V(y_160).S(") scale(").V(k_162).S(")").End()))).Put("opacity", ((V)(0.92))).V, sv_135);
InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "forEach", ref _ic[3], Fn((V _arrowThis178, int _argc165, V _a167, V _a168, V _a169, V _a170, V[] _rest166) => {
V a_173 = default;
V b2_175 = default;
V r_177 = default;
{ V _t171 = ListOf(_a167);
{ V _t172 = GetIdx(_t171, 0D);
a_173 = _t172; }
{ V _t174 = GetIdx(_t171, 1D);
b2_175 = _t174; }
{ V _t176 = GetIdx(_t171, 2D);
r_177 = _t176; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", a_173).Put("cy", b2_175).Put("r", r_177).Put("fill", ((V)("#ffffff"))).V, g_164);
}, 1, "", true));
return default;
}, 1, "", true));
{
JsStrBuf d_179 = null;
d_179 = JsStrBuf.Local("M-160 150");
{
double x_180 = 0;
x_180 = (-160D);
while (true) {
if (!(Le(((V)(x_180)), Add(W_43, ((V)(160D)))))) break;
d_179.S("Q").N((x_180 + 7D)).S(" ").N((122D - (((x_180 * 37D) + 999D) % 21D))).S(" ").N((x_180 + 14D)).S(" ").N((134D - (((x_180 * 53D) + 999D) % 11D)));
x_180 = (x_180 + 14D);
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(string.Concat(d_179.Str, "V190H-160Z")))).Put("fill", ((V)("#8fbf9a"))).Put("opacity", ((V)(0.8))).V, far_139);
}
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M-40 128L-6 104L28 128V170H-40Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.8))).V, far_139);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M370 124L404 100L438 124V170H370Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.8))).V, far_139);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M600 126L640 98L680 126V170H600Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.8))).V, far_139);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M760 128L792 106L824 128V170H760Z"))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.75))).V, far_139);
tree_140 = Fn((V _arrowThis194, int _argc182, V x_188, V z_189, V h_190, V r_191, V[] _rest183) => {
Tup a_195 = default;
V k_196 = default;
V c1_192 = default;
V c2_193 = default;
c1_192 = (_argc182 > 4 ? _rest183[0] : V.Undef);
c2_193 = (_argc182 > 5 ? _rest183[1] : V.Undef);
a_195 = CallT(gp_137, V.Undef, x_188, z_189);
k_196 = a_195.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_195.Get(0)) - (0.12 * ToNum(k_196))))))).S(" ").V(Call(r2_21, V.Undef, a_195.Get(1))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_195.Get(0)) - (0.07 * ToNum(k_196))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_195.Get(1)) - (ToNum(h_190) * ToNum(k_196))))))).S("L").V(Call(r2_21, V.Undef, Add(a_195.Get(0), ((V)((0.07 * ToNum(k_196))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_195.Get(1)) - (ToNum(h_190) * ToNum(k_196))))))).S("L").V(Call(r2_21, V.Undef, Add(a_195.Get(0), ((V)((0.12 * ToNum(k_196))))))).S(" ").V(Call(r2_21, V.Undef, a_195.Get(1))).S("Z").End()))).Put("fill", ((V)("#7a5034"))).V, sv_135);
InvokeC(Arr(Arr(((V)((-0.7))), ((V)(((-ToNum(h_190)) - 0.1))), ((V)((ToNum(r_191) * 0.8))), c1_192), Arr(((V)(0.65)), ((V)((-ToNum(h_190)))), ((V)((ToNum(r_191) * 0.85))), c1_192), Arr(((V)(0D)), ((V)(((-ToNum(h_190)) - 0.7))), r_191, c2_193), Arr(((V)((-0.35))), ((V)(((-ToNum(h_190)) - 1.1))), ((V)((ToNum(r_191) * 0.7))), c2_193), Arr(((V)(0.4)), ((V)(((-ToNum(h_190)) - 1D))), ((V)((ToNum(r_191) * 0.66))), c2_193), Arr(((V)(0.05)), ((V)(((-ToNum(h_190)) - 0.3))), ((V)((ToNum(r_191) * 0.8))), c2_193)), "forEach", ref _ic[5], Fn((V _arrowThis212, int _argc197, V _a199, V _a200, V _a201, V _a202, V[] _rest198) => {
V dx_205 = default;
V dy_207 = default;
V rr_209 = default;
V c_211 = default;
{ V _t203 = ListOf(_a199);
{ V _t204 = GetIdx(_t203, 0D);
dx_205 = _t204; }
{ V _t206 = GetIdx(_t203, 1D);
dy_207 = _t206; }
{ V _t208 = GetIdx(_t203, 2D);
rr_209 = _t208; }
{ V _t210 = GetIdx(_t203, 3D);
c_211 = _t210; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_195.Get(0), ((V)((ToNum(dx_205) * ToNum(k_196))))))).Put("cy", Call(r2_21, V.Undef, Add(a_195.Get(1), ((V)((ToNum(dy_207) * ToNum(k_196))))))).Put("r", Call(r2_21, V.Undef, ((V)((ToNum(rr_209) * ToNum(k_196)))))).Put("fill", c_211).V, sv_135);
}, 1, "", true));
return default;
}, 6, "", true);
Call(tree_140, V.Undef, ((V)((-2.6))), ((V)((GZ_56 + 1.2))), ((V)(2.2)), ((V)(1D)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_140, V.Undef, ((V)(0.6)), ((V)((GZ_56 + 1.6))), ((V)(2.6)), ((V)(1.1)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_140, V.Undef, ((V)(3.4)), ((V)((GZ_56 + 1D))), ((V)(2D)), ((V)(0.95)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_140, V.Undef, ((V)((-4.8))), ((V)((GZ_56 + 1.4))), ((V)(2.4)), ((V)(1D)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_140, V.Undef, ((V)(5.6)), ((V)((GZ_56 + 1.4))), ((V)(2.3)), ((V)(1D)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_140, V.Undef, ((V)((-7.6))), ((V)((GZ_56 + 1.1))), ((V)(2.1)), ((V)(1D)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_140, V.Undef, ((V)(8.2)), ((V)((GZ_56 + 1.2))), ((V)(2.4)), ((V)(1.05)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(quad_73, V.Undef, Arr(Arr(((V)((-12D))), ((V)(0D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)(0D)), ((V)(GZ_56))), Arr(((V)((-12D))), ((V)(0D)), ((V)(GZ_56)))), NewObj(1).Put("fill", ((V)("url(#ppLawn)"))).V, sv_135);
{
double i_213 = 0;
i_213 = (-12D);
while (true) {
if (!((i_213 <= 12D))) break;
double x0_215 = 0;
x0_215 = (i_213 * 0.8);
Call(quad_73, V.Undef, Arr(Arr(((V)(x0_215)), ((V)(0D)), ((V)((-0.8)))), Arr(((V)((x0_215 + 0.4))), ((V)(0D)), ((V)((-0.8)))), Arr(((V)((x0_215 + 0.4))), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(x0_215)), ((V)(0D)), ((V)(GZ_56)))), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.06))).V, sv_135);
i_213++;
}
}
Call(quad_73, V.Undef, Arr(Arr(((V)((-10D))), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(10D)), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(10D)), ((V)(1.45)), ((V)(GZ_56))), Arr(((V)((-10D))), ((V)(1.45)), ((V)(GZ_56)))), NewObj(1).Put("fill", ((V)("url(#ppFence)"))).V, sv_135);
{
V g_216 = default;
g_216 = Call(S_17, V.Undef, ((V)("g")), NewObj(3).Put("stroke", ((V)("#8a5a30"))).Put("stroke-width", ((V)(0.9))).Put("opacity", ((V)(0.7))).V, sv_135);
{
double x_217 = 0;
x_217 = (-10D);
while (true) {
if (!((x_217 <= 10D))) break;
Call(line_74, V.Undef, Arr(Arr(((V)(x_217)), ((V)(0D)), ((V)(GZ_56))), Arr(((V)(x_217)), ((V)(1.45)), ((V)(GZ_56)))), NewObj(0).V, g_216);
x_217 = (x_217 + 0.16);
}
}
}
InvokeC(Arr(((V)(0.25)), ((V)(1.2))), "forEach", ref _ic[6], Fn((V _arrowThis226, int _argc219, V y_225, V _a222, V _a223, V _a224, V[] _rest220) => {
return Call(quad_73, V.Undef, Arr(Arr(((V)((-10D))), y_225, ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), y_225, ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), Add(y_225, ((V)(0.09))), ((V)((GZ_56 - 0.02)))), Arr(((V)((-10D))), Add(y_225, ((V)(0.09))), ((V)((GZ_56 - 0.02))))), NewObj(1).Put("fill", ((V)("#9a6436"))).V, sv_135);
}, 1, "", true));
{
double x_227 = 0;
x_227 = (-9.8);
while (true) {
if (!((x_227 <= 10D))) break;
Call(quad_73, V.Undef, Arr(Arr(((V)((x_227 - 0.05))), ((V)(0D)), ((V)((GZ_56 - 0.03)))), Arr(((V)((x_227 + 0.05))), ((V)(0D)), ((V)((GZ_56 - 0.03)))), Arr(((V)((x_227 + 0.05))), ((V)(1.52)), ((V)((GZ_56 - 0.03)))), Arr(((V)((x_227 - 0.05))), ((V)(1.52)), ((V)((GZ_56 - 0.03))))), NewObj(1).Put("fill", ((V)("#8a5a30"))).V, sv_135);
x_227 = (x_227 + 1.8);
}
}
Call(quad_73, V.Undef, Arr(Arr(((V)((-10D))), ((V)(0D)), ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), ((V)(0D)), ((V)((GZ_56 - 0.02)))), Arr(((V)(10D)), ((V)(0D)), ((V)((GZ_56 - 0.5)))), Arr(((V)((-10D))), ((V)(0D)), ((V)((GZ_56 - 0.5))))), NewObj(1).Put("fill", ((V)("#7a5a3a"))).V, sv_135);
{
double sd_229 = 0;
V rnd_230 = default;
sd_229 = 5D;
rnd_230 = Fn((V _arrowThis237, int _argc231, V _a233, V _a234, V _a235, V _a236, V[] _rest232) => {
return ((V)(((sd_229 = (((sd_229 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_238 = 0;
i_238 = 0D;
while (true) {
if (!((i_238 < 110D))) break;
double x_240 = 0;
double z_241 = 0;
Tup a_242 = default;
V k_243 = default;
double h_244 = 0;
x_240 = ((-9.6) + (ToNum(Call(rnd_230, V.Undef)) * 19.2));
z_241 = ((GZ_56 - 0.08) - (ToNum(Call(rnd_230, V.Undef)) * 0.36));
a_242 = CallT(gp_137, V.Undef, ((V)(x_240)), ((V)(z_241)));
k_243 = a_242.Get(2);
h_244 = ((0.18 + (ToNum(Call(rnd_230, V.Undef)) * 0.22)) * ToNum(k_243));
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_242.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_242.Get(1))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.03) * ToNum(k_243)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-h_244) * 0.6))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.01 * ToNum(k_243)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-h_244))))).End()))).Put("stroke", ((V)("#3f8a34"))).Put("stroke-width", ((V)(1.2))).Put("fill", ((V)("none"))).V, sv_135);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_242.Get(0), ((V)((0.01 * ToNum(k_243))))))).Put("cy", Call(r2_21, V.Undef, ((V)((ToNum(a_242.Get(1)) - h_244))))).Put("r", Call(r2_21, V.Undef, ((V)(((0.05 * ToNum(k_243)) + 0.6))))).Put("fill", GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#c9a0ff")), ((V)("#ff9a4a"))), (i_238 % 5D))).V, sv_135);
i_238++;
}
}
}
{
Tup a_245 = default;
V k_246 = default;
V X_247 = default;
V Y_248 = default;
a_245 = CallT(gp_137, V.Undef, ((V)((-3.4))), ((V)((GZ_56 - 0.9))));
k_246 = a_245.Get(2);
X_247 = Fn((V _arrowThis256, int _argc249, V v_255, V _a252, V _a253, V _a254, V[] _rest250) => {
return Call(r2_21, V.Undef, Add(a_245.Get(0), ((V)((ToNum(v_255) * ToNum(k_246))))));
}, 1, "", true);
Y_248 = Fn((V _arrowThis264, int _argc257, V v_263, V _a260, V _a261, V _a262, V[] _rest258) => {
return Call(r2_21, V.Undef, ((V)((ToNum(a_245.Get(1)) - (ToNum(v_263) * ToNum(k_246))))));
}, 1, "", true);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(X_247, V.Undef, ((V)((-0.8))))).S(" ").V(Call(Y_248, V.Undef, ((V)(0D)))).S("V").V(Call(Y_248, V.Undef, ((V)(1.7)))).S("H").V(Call(X_247, V.Undef, ((V)(0.8)))).S("V").V(Call(Y_248, V.Undef, ((V)(0D)))).S("Z").End()))).Put("fill", ((V)("#b9d0e6"))).V, sv_135);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(X_247, V.Undef, ((V)((-0.95))))).S(" ").V(Call(Y_248, V.Undef, ((V)(1.65)))).S("L").V(Call(X_247, V.Undef, ((V)(0D)))).S(" ").V(Call(Y_248, V.Undef, ((V)(2.35)))).S("L").V(Call(X_247, V.Undef, ((V)(0.95)))).S(" ").V(Call(Y_248, V.Undef, ((V)(1.65)))).S("Z").End()))).Put("fill", ((V)("#b8604a"))).V, sv_135);
Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", Call(X_247, V.Undef, ((V)((-0.32))))).Put("y", Call(Y_248, V.Undef, ((V)(1.35)))).Put("width", Call(r2_21, V.Undef, ((V)((0.64 * ToNum(k_246)))))).Put("height", Call(r2_21, V.Undef, ((V)((1.35 * ToNum(k_246)))))).Put("fill", ((V)("#8faecb"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1.2))).V, sv_135);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(X_247, V.Undef, ((V)(0.22)))).Put("cy", Call(Y_248, V.Undef, ((V)(0.7)))).Put("r", ((V)(1.3))).Put("fill", ((V)("#e6c060"))).V, sv_135);
Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", Call(X_247, V.Undef, ((V)((-0.68))))).Put("y", Call(Y_248, V.Undef, ((V)(1.35)))).Put("width", Call(r2_21, V.Undef, ((V)((0.26 * ToNum(k_246)))))).Put("height", Call(r2_21, V.Undef, ((V)((0.3 * ToNum(k_246)))))).Put("fill", ((V)("#3f6a88"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1D))).V, sv_135);
}
{
Tup a_265 = default;
V k_266 = default;
a_265 = CallT(gp_137, V.Undef, ((V)((-1.9))), ((V)((GZ_56 - 0.7))));
k_266 = a_265.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_265.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_265.Get(1))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(1)) - (1.7 * ToNum(k_266))))))).End()))).Put("stroke", ((V)("#7a5034"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.06 * ToNum(k_266)))))).V, sv_135);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(0)) - (0.2 * ToNum(k_266))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(1)) - (1.6 * ToNum(k_266))))))).S("H").V(Call(r2_21, V.Undef, Add(a_265.Get(0), ((V)((0.2 * ToNum(k_266))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(1)) - (1.95 * ToNum(k_266))))))).S("L").V(Call(r2_21, V.Undef, a_265.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(1)) - (2.15 * ToNum(k_266))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(0)) - (0.2 * ToNum(k_266))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(1)) - (1.95 * ToNum(k_266))))))).S("Z").End()))).Put("fill", ((V)("#e8956a"))).V, sv_135);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, a_265.Get(0))).Put("cy", Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(1)) - (1.82 * ToNum(k_266))))))).Put("r", Call(r2_21, V.Undef, ((V)((0.05 * ToNum(k_266)))))).Put("fill", ((V)("#3a2a20"))).V, sv_135);
}
{
Tup a_267 = default;
V k_268 = default;
a_267 = CallT(gp_137, V.Undef, ((V)(2.6)), ((V)((GZ_56 - 1D))));
k_268 = a_267.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_21, V.Undef, ((V)((ToNum(a_267.Get(0)) - (0.3 * ToNum(k_268))))))).Put("cy", Call(r2_21, V.Undef, a_267.Get(1))).Put("rx", Call(r2_21, V.Undef, ((V)((1D * ToNum(k_268)))))).Put("ry", Call(r2_21, V.Undef, ((V)((0.2 * ToNum(k_268)))))).Put("fill", ((V)("#2a4a20"))).Put("opacity", ((V)(0.22))).V, sv_135);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_267.Get(0)) - (0.14 * ToNum(k_268))))))).S(" ").V(Call(r2_21, V.Undef, a_267.Get(1))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_267.Get(0)) - (0.08 * ToNum(k_268))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_267.Get(1)) - (2.2 * ToNum(k_268))))))).S("L").V(Call(r2_21, V.Undef, Add(a_267.Get(0), ((V)((0.08 * ToNum(k_268))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_267.Get(1)) - (2.2 * ToNum(k_268))))))).S("L").V(Call(r2_21, V.Undef, Add(a_267.Get(0), ((V)((0.14 * ToNum(k_268))))))).S(" ").V(Call(r2_21, V.Undef, a_267.Get(1))).S("Z").End()))).Put("fill", ((V)("#7a5034"))).V, sv_135);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_267.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_267.Get(1)) - (1.9 * ToNum(k_268))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_267.Get(0)) - (0.9 * ToNum(k_268))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_267.Get(1)) - (2D * ToNum(k_268))))))).End()))).Put("stroke", ((V)("#7a5034"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_268)))))).V, sv_135);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_267.Get(0)) - (0.7 * ToNum(k_268))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_267.Get(1)) - (1.98 * ToNum(k_268))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_267.Get(1)) - (0.75 * ToNum(k_268))))))).End()))).Put("stroke", ((V)("#5a5a5a"))).Put("stroke-width", ((V)(1D))).V, sv_135);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(7).Put("cx", Call(r2_21, V.Undef, ((V)((ToNum(a_267.Get(0)) - (0.7 * ToNum(k_268))))))).Put("cy", Call(r2_21, V.Undef, ((V)((ToNum(a_267.Get(1)) - (0.6 * ToNum(k_268))))))).Put("rx", Call(r2_21, V.Undef, ((V)((0.22 * ToNum(k_268)))))).Put("ry", Call(r2_21, V.Undef, ((V)((0.16 * ToNum(k_268)))))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#2a2a32"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_268)))))).V, sv_135);
InvokeC(Arr(Arr(((V)((-0.6))), ((V)((-2.5))), ((V)(0.8)), ((V)("#4f9a3e"))), Arr(((V)(0.55)), ((V)((-2.4))), ((V)(0.75)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-3D))), ((V)(0.9)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.5))), ((V)(0.6)), ((V)("#66b456"))), Arr(((V)(0.4)), ((V)((-3.4))), ((V)(0.55)), ((V)("#66b456")))), "forEach", ref _ic[7], Fn((V _arrowThis284, int _argc269, V _a271, V _a272, V _a273, V _a274, V[] _rest270) => {
V dx_277 = default;
V dy_279 = default;
V r_281 = default;
V c_283 = default;
{ V _t275 = ListOf(_a271);
{ V _t276 = GetIdx(_t275, 0D);
dx_277 = _t276; }
{ V _t278 = GetIdx(_t275, 1D);
dy_279 = _t278; }
{ V _t280 = GetIdx(_t275, 2D);
r_281 = _t280; }
{ V _t282 = GetIdx(_t275, 3D);
c_283 = _t282; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_267.Get(0), ((V)((ToNum(dx_277) * ToNum(k_268))))))).Put("cy", Call(r2_21, V.Undef, Add(a_267.Get(1), ((V)((ToNum(dy_279) * ToNum(k_268))))))).Put("r", Call(r2_21, V.Undef, ((V)((ToNum(r_281) * ToNum(k_268)))))).Put("fill", c_283).V, sv_135);
}, 1, "", true));
}
{
double sd_285 = 0;
V rnd_286 = default;
sd_285 = 9D;
rnd_286 = Fn((V _arrowThis293, int _argc287, V _a289, V _a290, V _a291, V _a292, V[] _rest288) => {
return ((V)(((sd_285 = (((sd_285 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_294 = 0;
i_294 = 0D;
while (true) {
if (!((i_294 < 150D))) break;
double x_296 = 0;
double z_297 = 0;
Tup a_298 = default;
double k_299 = 0;
x_296 = ((-6.5) + (ToNum(Call(rnd_286, V.Undef)) * 13D));
z_297 = ((-0.6) + (ToNum(Call(rnd_286, V.Undef)) * (GZ_56 - 1D)));
a_298 = CallT(gp_137, V.Undef, ((V)(x_296)), ((V)(z_297)));
k_299 = (ToNum(a_298.Get(2)) / 100D);
if ((((System.Math.Abs(x_296) < 1.45) && (z_297 > (-0.05))) && (z_297 < 3.75))) {
goto _cont295;
}
if (NumTruthy((i_294 % 6D))) {
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_298.Get(0)) - (3D * k_299)))))).S(" ").V(Call(r2_21, V.Undef, a_298.Get(1))).S("q").V(Call(r2_21, V.Undef, ((V)(k_299)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-6D) * k_299))))).S(" ").V(Call(r2_21, V.Undef, ((V)((2D * k_299))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-8D) * k_299))))).S("q").V(Call(r2_21, V.Undef, ((V)((0.5 * k_299))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_299))))).S(" ").V(Call(r2_21, V.Undef, ((V)((1.6 * k_299))))).S(" ").V(Call(r2_21, V.Undef, ((V)((8D * k_299))))).S("q").V(Call(r2_21, V.Undef, ((V)(k_299)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-5D) * k_299))))).S(" ").V(Call(r2_21, V.Undef, ((V)((3D * k_299))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-7D) * k_299))))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.6) * k_299))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_299))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.4 * k_299))))).S(" ").V(Call(r2_21, V.Undef, ((V)((7D * k_299))))).S("Z").End()))).Put("fill", ((V)("#3f8a34"))).Put("opacity", ((V)(0.6))).V, sv_135);
} else {
{
double j_300 = 0;
j_300 = 0D;
while (true) {
if (!((j_300 < 5D))) break;
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_298.Get(0), ((V)(((FdLibm.Cos((j_300 * 1.2566)) * 2.4) * k_299)))))).Put("cy", Call(r2_21, V.Undef, Add(a_298.Get(1), ((V)(((FdLibm.Sin((j_300 * 1.2566)) * 1.4) * k_299)))))).Put("r", Call(r2_21, V.Undef, ((V)((1.8 * k_299))))).Put("fill", ((V)("#ffffff"))).V, sv_135);
j_300++;
}
}
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, a_298.Get(0))).Put("cy", Call(r2_21, V.Undef, a_298.Get(1))).Put("r", Call(r2_21, V.Undef, ((V)((1.2 * k_299))))).Put("fill", ((V)("#ffc93a"))).V, sv_135);
}
_cont295: ;
i_294++;
}
}
}
Call(quad_73, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0.001)), ((V)(3.75)))), NewObj(1).Put("fill", ((V)("url(#ppStone)"))).V, sv_135);
Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", ((V)((-160D)))).Put("y", ((V)(150D))).Put("width", Add(W_43, ((V)(320D)))).Put("height", ((V)((ToNum(H_44) - 150D)))).Put("fill", ((V)("#ffffff"))).Put("filter", ((V)("url(#ppGrain)"))).Put("clip-path", ((V)("url(#ppPatioC)"))).Put("opacity", ((V)(0.8))).V, sv_135);
{
V cp_302 = default;
cp_302 = Call(S_17, V.Undef, ((V)("clipPath")), NewObj(1).Put("id", ((V)("ppPatioC"))).V, InvokeC(sv_135, "querySelector", ref _ic[8], ((V)("defs"))));
Call(quad_73, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0D)), ((V)(3.75)))), NewObj(0).V, cp_302);
}
{
V g_303 = default;
g_303 = Call(S_17, V.Undef, ((V)("g")), NewObj(3).Put("stroke", ((V)("#9c917f"))).Put("stroke-width", ((V)(1.1))).Put("opacity", ((V)(0.85))).V, sv_135);
{
double z_304 = 0;
double r_305 = 0;
z_304 = (-0.05);
r_305 = 0D;
while (true) {
if (!((z_304 < 3.75))) break;
Call(line_74, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.002)), ((V)(z_304))), Arr(((V)(1.45)), ((V)(0.002)), ((V)(z_304)))), NewObj(0).V, g_303);
{
double x_307 = 0;
x_307 = ((-1.45) + (NumTruthy((r_305 % 2D)) ? 0.3 : 0D));
while (true) {
if (!((x_307 < 1.45))) break;
Call(line_74, V.Undef, Arr(Arr(((V)(x_307)), ((V)(0.002)), ((V)(z_304))), Arr(((V)(x_307)), ((V)(0.002)), ((V)(Min(3.75, (z_304 + 0.42)))))), NewObj(0).V, g_303);
x_307 = (x_307 + 0.6);
}
}
z_304 = (z_304 + 0.42);
r_305++;
}
}
}
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(0.5))), Arr(((V)(0.9)), ((V)(2.9))), Arr(((V)((-0.3))), ((V)(3.4))), Arr(((V)(1.25)), ((V)(1.2)))), "forEach", ref _ic[9], Fn((V _arrowThis320, int _argc309, V _a311, V _a312, V _a313, V _a314, V[] _rest310) => {
Tup a_321 = default;
V k_322 = default;
V x_317 = default;
V z_319 = default;
{ V _t315 = ListOf(_a311);
{ V _t316 = GetIdx(_t315, 0D);
x_317 = _t316; }
{ V _t318 = GetIdx(_t315, 1D);
z_319 = _t318; }
}
a_321 = CallT(gp_137, V.Undef, x_317, z_319);
k_322 = a_321.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_21, V.Undef, a_321.Get(0))).Put("cy", Call(r2_21, V.Undef, a_321.Get(1))).Put("rx", Call(r2_21, V.Undef, ((V)((0.12 * ToNum(k_322)))))).Put("ry", Call(r2_21, V.Undef, ((V)((0.03 * ToNum(k_322)))))).Put("fill", ((V)("#6f9a4a"))).Put("opacity", ((V)(0.5))).V, sv_135);
return default;
}, 1, "", true));
Call(quad_73, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.02)))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.02))))), NewObj(1).Put("fill", ((V)("#a89e8c"))).V, sv_135);
Call(quad_73, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.8))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.8)))), NewObj(1).Put("fill", ((V)("#a89e8c"))).V, sv_135);
Call(quad_73, V.Undef, Arr(Arr(((V)(((-TW_47) + 0D))), ((V)(0.004)), ((V)((Z0_48 + 0.35)))), Arr(((V)((TW_47 + 0.25))), ((V)(0.004)), ((V)((Z0_48 + 0.35)))), Arr(((V)((TW_47 + 0.45))), ((V)(0.004)), ((V)((Z1_49 - 0.1)))), Arr(((V)(((-TW_47) + 0.2))), ((V)(0.004)), ((V)((Z1_49 - 0.1))))), NewObj(2).Put("fill", ((V)("#2a2018"))).Put("opacity", ((V)(0.22))).V, sv_135);
InvokeC(Arr(Arr(((V)((-1.3))), ((V)(3.55))), Arr(((V)(1.3)), ((V)(3.55)))), "forEach", ref _ic[12], Fn((V _arrowThis334, int _argc323, V _a325, V _a326, V _a327, V _a328, V[] _rest324) => {
Tup a_335 = default;
V k_336 = default;
V x_331 = default;
V z_333 = default;
{ V _t329 = ListOf(_a325);
{ V _t330 = GetIdx(_t329, 0D);
x_331 = _t330; }
{ V _t332 = GetIdx(_t329, 1D);
z_333 = _t332; }
}
a_335 = CallT(gp_137, V.Undef, x_331, z_333);
k_336 = a_335.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_335.Get(0)) - (0.17 * ToNum(k_336))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_335.Get(1)) - (0.36 * ToNum(k_336))))))).S("H").V(Call(r2_21, V.Undef, Add(a_335.Get(0), ((V)((0.17 * ToNum(k_336))))))).S("L").V(Call(r2_21, V.Undef, Add(a_335.Get(0), ((V)((0.13 * ToNum(k_336))))))).S(" ").V(Call(r2_21, V.Undef, a_335.Get(1))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(a_335.Get(0)) - (0.13 * ToNum(k_336))))))).S("Z").End()))).Put("fill", ((V)("#c96a44"))).V, sv_135);
InvokeC(Arr(Arr(((V)((-0.12))), ((V)((-0.5))), ((V)(0.14))), Arr(((V)(0.1)), ((V)((-0.54))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.66))), ((V)(0.15))), Arr(((V)((-0.04))), ((V)((-0.4))), ((V)(0.12)))), "forEach", ref _ic[10], Fn((V _arrowThis351, int _argc337, V _a339, V i_343, V _a341, V _a342, V[] _rest338) => {
V dx_346 = default;
V dy_348 = default;
V r_350 = default;
{ V _t344 = ListOf(_a339);
{ V _t345 = GetIdx(_t344, 0D);
dx_346 = _t345; }
{ V _t347 = GetIdx(_t344, 1D);
dy_348 = _t347; }
{ V _t349 = GetIdx(_t344, 2D);
r_350 = _t349; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_335.Get(0), ((V)((ToNum(dx_346) * ToNum(k_336))))))).Put("cy", Call(r2_21, V.Undef, Add(a_335.Get(1), ((V)((ToNum(dy_348) * ToNum(k_336))))))).Put("r", Call(r2_21, V.Undef, ((V)((ToNum(r_350) * ToNum(k_336)))))).Put("fill", ((V)((NumTruthy((ToNum(i_343) % 2D)) ? "#4f9a3e" : "#5aa84a")))).V, sv_135);
}, 2, "", true));
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.58)))), Arr(((V)(0.09)), ((V)((-0.62)))), Arr(((V)(0.02)), ((V)((-0.46))))), "forEach", ref _ic[11], Fn((V _arrowThis364, int _argc352, V _a354, V i_358, V _a356, V _a357, V[] _rest353) => {
V dx_361 = default;
V dy_363 = default;
{ V _t359 = ListOf(_a354);
{ V _t360 = GetIdx(_t359, 0D);
dx_361 = _t360; }
{ V _t362 = GetIdx(_t359, 1D);
dy_363 = _t362; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(a_335.Get(0), ((V)((ToNum(dx_361) * ToNum(k_336))))))).Put("cy", Call(r2_21, V.Undef, Add(a_335.Get(1), ((V)((ToNum(dy_363) * ToNum(k_336))))))).Put("r", Call(r2_21, V.Undef, ((V)(((0.04 * ToNum(k_336)) + 0.4))))).Put("fill", GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_358)).V, sv_135);
}, 2, "", true));
return default;
}, 1, "", true));
{
Tup a_365 = default;
V k_366 = default;
a_365 = CallT(gp_137, V.Undef, ((V)(1.75)), ((V)(2.4)));
k_366 = a_365.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(0)) - (0.13 * ToNum(k_366))))))).S(" ").V(Call(r2_21, V.Undef, a_365.Get(1))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(1)) - (0.22 * ToNum(k_366))))))).S("H").V(Call(r2_21, V.Undef, Add(a_365.Get(0), ((V)((0.13 * ToNum(k_366))))))).S("V").V(Call(r2_21, V.Undef, a_365.Get(1))).S("Z").End()))).Put("fill", ((V)("#4fa8e8"))).Put("stroke", ((V)("#2f78b8"))).Put("stroke-width", ((V)(0.8))).V, sv_135);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, Add(a_365.Get(0), ((V)((0.13 * ToNum(k_366))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(1)) - (0.18 * ToNum(k_366))))))).S("L").V(Call(r2_21, V.Undef, Add(a_365.Get(0), ((V)((0.3 * ToNum(k_366))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(1)) - (0.32 * ToNum(k_366))))))).End()))).Put("stroke", ((V)("#2f78b8"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.03 * ToNum(k_366)))))).V, sv_135);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(0)) - (0.08 * ToNum(k_366))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(1)) - (0.22 * ToNum(k_366))))))).S("Q").V(Call(r2_21, V.Undef, a_365.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(1)) - (0.36 * ToNum(k_366))))))).S(" ").V(Call(r2_21, V.Undef, Add(a_365.Get(0), ((V)((0.08 * ToNum(k_366))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(1)) - (0.22 * ToNum(k_366))))))).End()))).Put("stroke", ((V)("#2f78b8"))).Put("stroke-width", ((V)(1D))).Put("fill", ((V)("none"))).V, sv_135);
}
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-160D)))).Put("y", ((V)((-20D)))).Put("width", Add(W_43, ((V)(320D)))).Put("height", Add(H_44, ((V)(40D)))).Put("fill", ((V)("url(#ppSun)"))).V, sv_135);
return default;
}, 1, "drawScene", false);
newBall_120 = Fn((V _self367, int _argc368, V who_374, V _a371, V _a372, V _a373, V[] _rest369) => {
if (_self367.IsNullish) _self367 = GlobalV;
b_103 = NewObj(8).Put("x", (Truthy(who_374) ? ox_100 : ((V)(px_97)))).Put("y", ((V)((TY_51 + 0.3)))).Put("z", ((V)((Truthy(who_374) ? (ZO_55 - 0.02) : (ZP_54 + 0.02))))).Put("vx", ((V)(0D))).Put("vy", ((V)(0D))).Put("vz", ((V)(0D))).Put("bounces", ((V)(0D))).Put("side", ((V)((-1D)))).V;
phase_109.Set("serve");
ph0_110 = tNow_111;
serve_107 = who_374;
if (!(Truthy(who_374))) {
InvokeC(ctx_40, "hint", ref _ic[13], ((V)("Tap to serve \u00b7 slide to move")));
}
return default;
}, 1, "newBall", false);
send_121 = Fn((V _self375, int _argc376, V from_382, V lx_383, V lz_384, V _a381, V[] _rest377) => {
double T_385 = 0;
if (_self375.IsNullish) _self375 = GlobalV;
T_385 = (Max(0.4, (0.62 - (rally_105 * 0.01))) * (Truthy(from_382) ? 1.05 : 1D));
{
double i_386 = 0;
i_386 = 0D;
while (true) {
if (!((i_386 < 12D))) break;
double tn_388 = 0;
Set(b_103, "vx", ((V)(((ToNum(lx_383) - ToNum(GetC(b_103, "x", ref _ic[14]))) / T_385))));
Set(b_103, "vz", ((V)(((ToNum(lz_384) - ToNum(GetC(b_103, "z", ref _ic[15]))) / T_385))));
Set(b_103, "vy", ((V)(((((TY_51 + BR_53) - ToNum(GetC(b_103, "y", ref _ic[16]))) + (((0.5 * G_46) * T_385) * T_385)) / T_385))));
tn_388 = ((ZN_50 - ToNum(GetC(b_103, "z", ref _ic[17]))) / ToNum(GetC(b_103, "vz", ref _ic[18])));
if ((!(((tn_388 > 0D) && (tn_388 < T_385))) || ((ToNum(Add(GetC(b_103, "y", ref _ic[19]), ((V)((ToNum(GetC(b_103, "vy", ref _ic[20])) * tn_388))))) - (((0.5 * G_46) * tn_388) * tn_388)) >= (((TY_51 + NH_52) + BR_53) + 0.03)))) {
break;
}
T_385 = (T_385 * 1.1);
i_386++;
}
}
Set(b_103, "bounces", ((V)(0D)));
Set(b_103, "side", from_382);
lastHit_114 = from_382;
return default;
}, 3, "send", false);
hitByMe_122 = Fn((V _self389, int _argc390, V _a392, V _a393, V _a394, V _a395, V[] _rest391) => {
V off_396 = default;
V lx_397 = default;
double lz_398 = 0;
Tup s_399 = default;
if (_self389.IsNullish) _self389 = GlobalV;
off_396 = Call(cl_19, V.Undef, ((V)(((ToNum(GetC(b_103, "x", ref _ic[21])) - ToNum(pxT_98)) / (REACH_64 + ASSIST_65)))), ((V)((-1D))), ((V)(1D)));
lx_397 = Call(cl_19, V.Undef, Add(Add(Add(GetC(b_103, "x", ref _ic[22]), ((V)((ToNum(off_396) * 0.45)))), ((V)((ToNum(Call(cl_19, V.Undef, ((V)(pv_99)), ((V)((-3D))), ((V)(3D)))) * 0.18)))), ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[23])) - 0.5) * 0.06)))), ((V)(((-TW_47) + 0.06))), ((V)((TW_47 - 0.06))));
lz_398 = (2.25 + (ToNum(InvokeC(G("Math"), "random", ref _ic[24])) * 0.5));
Call(send_121, V.Undef, ((V)(0D)), lx_397, ((V)(lz_398)));
rally_105++;
myHitAt_96 = tNow_111;
if (((ToNum(tNow_111) - ToNum(swingP_112)) > 250D)) {
swingP_112 = tNow_111;
}
InvokeC(SFX_23, "pop", ref _ic[25]);
s_399 = CallT(P_45, V.Undef, GetC(b_103, "x", ref _ic[26]), GetC(b_103, "y", ref _ic[27]), GetC(b_103, "z", ref _ic[28]));
Invoke(ctx_40, "burst", s_399.Get(0), s_399.Get(1), ((V)("spark")), ((V)(5D)), NewObj(2).Put("v", ((V)(70D))).Put("life", ((V)(0.35))).V);
if (((rally_105 > 1D) && ((rally_105 % 5D) == 0D))) {
InvokeC(ctx_40, "toast", ref _ic[29], ((V)(JsStrBuf.Begin().S("Rally ").N(rally_105).S("!").End())), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.3))), ((V)("#ffe36e")));
}
return default;
}, 0, "hitByMe", false);
hitByOpp_123 = Fn((V _self400, int _argc401, V _a403, V _a404, V _a405, V _a406, V[] _rest402) => {
double away_407 = 0;
double aim_408 = 0;
double lz_409 = 0;
double kx_410 = 0;
V lx_411 = default;
V xc_412 = default;
if (_self400.IsNullish) _self400 = GlobalV;
away_407 = ((System.Math.Abs(px_97) < 0.25) ? (LtN(InvokeC(G("Math"), "random", ref _ic[30]), 0.5) ? (-1D) : 1D) : (-Sign(px_97)));
aim_408 = (Lt(InvokeC(G("Math"), "random", ref _ic[33]), skill_115) ? (away_407 * (0.3 + (ToNum(InvokeC(G("Math"), "random", ref _ic[31])) * 0.25))) : ((ToNum(InvokeC(G("Math"), "random", ref _ic[32])) - 0.5) * 0.7));
lz_409 = (0.8 + (ToNum(InvokeC(G("Math"), "random", ref _ic[34])) * 0.55));
kx_410 = ((ToNum(GetC(b_103, "z", ref _ic[35])) - ZP_54) / (ToNum(GetC(b_103, "z", ref _ic[36])) - lz_409));
lx_411 = Call(cl_19, V.Undef, ((V)(aim_408)), ((V)(((-TW_47) + 0.08))), ((V)((TW_47 - 0.08))));
xc_412 = Add(GetC(b_103, "x", ref _ic[37]), ((V)(((ToNum(lx_411) - ToNum(GetC(b_103, "x", ref _ic[38]))) * kx_410))));
if ((System.Math.Abs(ToNum(xc_412)) > XCM_67)) {
lx_411 = Add(GetC(b_103, "x", ref _ic[39]), ((V)((((Sign(ToNum(xc_412)) * XCM_67) - ToNum(GetC(b_103, "x", ref _ic[40]))) / kx_410))));
}
Call(send_121, V.Undef, ((V)(1D)), Call(cl_19, V.Undef, lx_411, ((V)(((-TW_47) + 0.08))), ((V)((TW_47 - 0.08)))), ((V)(lz_409)));
rally_105++;
if (((ToNum(tNow_111) - ToNum(swingO_113)) > 250D)) {
swingO_113 = tNow_111;
}
InvokeC(SFX_23, "tap", ref _ic[41]);
return default;
}, 0, "hitByOpp", false);
point_124 = Fn((V _self413, int _argc414, V win_420, V why_421, V _a418, V _a419, V[] _rest415) => {
if (_self413.IsNullish) _self413 = GlobalV;
if (string.Equals(phase_109.Str, "point")) {
return default;
}
phase_109.Set("point");
ph0_110 = tNow_111;
IncK(pts_104, ((V)((Truthy(win_420) ? 0D : 1D))), 1D, false);
best_106 = Max(best_106, rally_105);
Call(say_119, V.Undef);
if (Truthy(win_420)) {
Invoke(ctx_40, "add", ((V)(10D)), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.42))), (why_421 is var _t422 && Truthy(_t422) ? _t422 : ((V)("Point!"))), ((V)("#ffe36e")));
InvokeC(SFX_23, "score", ref _ic[42]);
InvokeC(me_88, "play", ref _ic[43], ((V)("happy")));
InvokeC(opp_87, "play", ref _ic[44], ((V)("surprised")));
} else {
InvokeC(ctx_40, "toast", ref _ic[45], (why_421 is var _t423 && Truthy(_t423) ? _t423 : ((V)(JsStrBuf.Begin().S("Point ").V(okName_86).End()))), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.42))), ((V)("#ffffff")));
InvokeC(SFX_23, "miss", ref _ic[46]);
InvokeC(opp_87, "play", ref _ic[47], ((V)("happy")));
}
rally_105 = 0D;
skill_115 = Call(cl_19, V.Undef, ((V)(((0.5 + ((ToNum(GetIdx(pts_104, 0D)) - ToNum(GetIdx(pts_104, 1D))) * 0.06)) + (ToNum(Add(GetIdx(pts_104, 0D), GetIdx(pts_104, 1D))) * 0.015)))), ((V)(0.4)), ((V)(0.85)));
return default;
}, 2, "point", false);
swingPose_125 = Fn((V _self424, int _argc425, V wind_431, V since_432, V q_433, V _a430, V[] _rest426) => {
V R_434 = default;
V Bk_435 = default;
V Ht_436 = default;
V mix_437 = default;
V p_438 = default;
if (_self424.IsNullish) _self424 = GlobalV;
R_434 = NewObj(9).Put("a", ((V)(92D))).Put("hx", ((V)(2D))).Put("hy", ((V)(0D))).Put("hz", ((V)(0D))).Put("lean", ((V)(0.2))).Put("lift", ((V)(0D))).Put("sq", ((V)(0.03))).Put("yaw", ((V)(0D))).Put("rot", ((V)(10D))).V;
Bk_435 = NewObj(9).Put("a", ((V)(80D))).Put("hx", ((V)(7D))).Put("hy", ((V)(2D))).Put("hz", ((V)((-9D)))).Put("lean", ((V)((-0.4)))).Put("lift", ((V)(0D))).Put("sq", ((V)(0.06))).Put("yaw", ((V)(14D))).Put("rot", ((V)(35D))).V;
Ht_436 = NewObj(9).Put("a", ((V)(96D))).Put("hx", ((V)((-2D)))).Put("hy", ((V)((-1D)))).Put("hz", ((V)(11D))).Put("lean", ((V)(0.9))).Put("lift", ((V)(0.6))).Put("sq", ((V)((-0.02)))).Put("yaw", ((V)((-18D)))).Put("rot", ((V)((-5D)))).V;
mix_437 = Fn((V _arrowThis448, int _argc439, V A_445, V B2_446, V u_447, V _a444, V[] _rest440) => {
V o_449 = default;
o_449 = NewObj(0).V;
{
foreach (V _k450 in ForInKeys(A_445)) {
V k_451 = default;
k_451 = _k450;
SetK(o_449, k_451, Call(lerp_20, V.Undef, GetK(A_445, k_451), GetK(B2_446, k_451), u_447));
}
}
return o_449;
return default;
}, 3, "", true);
p_438 = Call(mix_437, V.Undef, R_434, Bk_435, Call(SM_57, V.Undef, wind_431));
if ((GeN(since_432, 0D) && LtN(since_432, 560D))) {
if (LtN(since_432, 110D)) {
p_438 = Call(mix_437, V.Undef, p_438, Ht_436, ((V)(H452((ToNum(since_432) / 110D)))));
} else {
if (LtN(since_432, 260D)) {
p_438 = Ht_436;
} else {
p_438 = Call(mix_437, V.Undef, Ht_436, R_434, Call(SM_57, V.Undef, ((V)(((ToNum(since_432) - 260D) / 300D)))));
}
}
}
return p_438;
return default;
}, 3, "swingPose", false);
poseCreature_126 = Fn((V _self454, int _argc455, V c_461, V Q_462, V p_463, V run_464, V[] _rest456) => {
V E_469 = default;
V dt_465 = default;
V spin_466 = default;
V yaw0_467 = default;
V extra_468 = default;
if (_self454.IsNullish) _self454 = GlobalV;
dt_465 = (_argc455 > 4 ? _rest456[0] : V.Undef);
spin_466 = (_argc455 > 5 ? _rest456[1] : V.Undef);
yaw0_467 = (_argc455 > 6 ? _rest456[2] : V.Undef);
extra_468 = (_argc455 > 7 ? _rest456[3] : V.Undef);
E_469 = Object_assign(NewObj(3).Put("lean", GetC(p_463, "lean", ref _ic[48])).Put("lift", GetC(p_463, "lift", ref _ic[49])).Put("sq", GetC(p_463, "sq", ref _ic[50])).V, (extra_468 is var _t470 && Truthy(_t470) ? _t470 : NewObj(0).V));
SetK(E_469, GetC(Q_462, "arm", ref _ic[52]), GetC(p_463, "a", ref _ic[51]));
SetK(E_469, ((V)((GtN(GetC(Q_462, "side", ref _ic[56]), 0D) ? "hLx" : "hRx"))), (GtN(GetC(Q_462, "side", ref _ic[55]), 0D) ? GetC(p_463, "hx", ref _ic[53]) : ((V)((-ToNum(GetC(p_463, "hx", ref _ic[54])))))));
SetK(E_469, ((V)((GtN(GetC(Q_462, "side", ref _ic[58]), 0D) ? "hLy" : "hRy"))), GetC(p_463, "hy", ref _ic[57]));
SetK(E_469, ((V)((GtN(GetC(Q_462, "side", ref _ic[60]), 0D) ? "hLz" : "hRz"))), GetC(p_463, "hz", ref _ic[59]));
InvokeC(c_461, "pose", ref _ic[61], E_469);
Set(GetC(Q_462, "ws", ref _ic[62]), "run", ((V)((GtN(run_464, 0.55) ? 1D : 0D))));
if (Truthy((GetC(G("window"), "HouseWalk", ref _ic[63]) is var _t471 && !Truthy(_t471) ? _t471 : (GtN(run_464, 0.02) ? V.True : V.False)))) {
try {
Invoke(GetC(G("window"), "HouseWalk", ref _ic[67]), "step", GetC(c_461, "key", ref _ic[64]), GetC(Q_462, "ws", ref _ic[65]), GetC(c_461, "E", ref _ic[66]), ((V)(Min(1D, (ToNum(run_464) * 1.3)))), dt_465, ((V)((0.7 + (ToNum(run_464) * 1.6)))), spin_466);
} catch (System.Exception _ex472) {
V e_473 = default;
e_473 = Caught(_ex472);

}
}
InvokeC(c_461, "yaw", ref _ic[70], Add(yaw0_467, ((V)((ToNum(GetC(p_463, "yaw", ref _ic[68])) * ToNum(GetC(Q_462, "side", ref _ic[69])))))));
Set(Q_462, "rot", Add(GetC(Q_462, "rot0", ref _ic[71]), ((V)((ToNum(GetC(p_463, "rot", ref _ic[72])) * ToNum(GetC(Q_462, "side", ref _ic[73])))))));
return default;
}, 8, "poseCreature", false);
{ V _t474 = ctx_40;
if (_t474.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t474));
{ V _t475 = Get(_t474, "bg");
bg_41 = _t475; }
{ V _t476 = Get(_t474, "fg");
fg_42 = _t476; }
{ V _t477 = Get(_t474, "W");
W_43 = _t477; }
{ V _t478 = Get(_t474, "H");
H_44 = _t478; } }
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
eo_58 = Fn((V _arrowThis485, int _argc479, V u_453, V _a482, V _a483, V _a484, V[] _rest480) => {
return ((V)((1D - ((1D - ToNum(u_453)) * (1D - ToNum(u_453))))));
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
fingerToPx_68 = Fn((V _arrowThis493, int _argc486, V x_492, V _a489, V _a490, V _a491, V[] _rest487) => {
return Call(cl_19, V.Undef, ((V)((((ToNum(x_492) - (ToNum(W_43) / 2D)) - PAN0_60) / (ToNum(KP_62) - PANK_61)))), ((V)((-PXM_63))), ((V)(PXM_63)));
}, 1, "", true);
svgL_69 = Fn((V _arrowThis500, int _argc494, V _a496, V _a497, V _a498, V _a499, V[] _rest495) => {
V e_501 = default;
e_501 = InvokeC(G("document"), "createElementNS", ref _ic[78], ((V)("http://www.w3.org/2000/svg")), ((V)("svg")));
InvokeC(e_501, "setAttribute", ref _ic[79], ((V)("viewBox")), ((V)(JsStrBuf.Begin().S("0 0 ").V(W_43).S(" ").V(H_44).End())));
InvokeC(e_501, "setAttribute", ref _ic[80], ((V)("class")), ((V)("yg-layer")));
InvokeC(e_501, "setAttribute", ref _ic[81], ((V)("preserveAspectRatio")), ((V)("none")));
Set(GetC(e_501, "style", ref _ic[82]), "overflow", ((V)("visible")));
return e_501;
return default;
}, 0, "", true);
scene_70 = Call(svgL_69, V.Undef);
InvokeC(stage_59, "insertBefore", ref _ic[83], scene_70, bg_41);
oppL_71 = Call(D_18, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-layer yg-crl"))).V);
tbl_72 = Call(svgL_69, V.Undef);
InvokeC(stage_59, "insertBefore", ref _ic[85], oppL_71, GetC(ctx_40, "crl", ref _ic[84]));
InvokeC(stage_59, "insertBefore", ref _ic[87], tbl_72, GetC(ctx_40, "crl", ref _ic[86]));
quad_73 = Fn((V _arrowThis511, int _argc502, V pts_508, V a_509, V p_510, V _a507, V[] _rest503) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(NewObj(1).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_508, "map", ref _ic[88], Fn((V _arrowThis519, int _argc512, V q_518, V _a515, V _a516, V _a517, V[] _rest513) => {
Tup s_520 = default;
s_520 = CallT(P_45, V.Undef, GetIdx(q_518, 0D), GetIdx(q_518, 1D), GetIdx(q_518, 2D));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_520.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_520.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[89], ((V)("L")))).S("Z").End()))).V, a_509), p_510);
}, 3, "", true);
line_74 = Fn((V _arrowThis530, int _argc521, V pts_527, V a_528, V p_529, V _a526, V[] _rest522) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_527, "map", ref _ic[90], Fn((V _arrowThis538, int _argc531, V q_537, V _a534, V _a535, V _a536, V[] _rest532) => {
Tup s_539 = default;
s_539 = CallT(P_45, V.Undef, GetIdx(q_537, 0D), GetIdx(q_537, 1D), GetIdx(q_537, 2D));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_539.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_539.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[91], ((V)("L")))).End()))).Put("fill", ((V)("none"))).V, a_528), p_529);
}, 3, "", true);
Call(drawScene_75, V.Undef, scene_70);
{
V g0_540 = default;
V ln_541 = default;
g0_540 = Call(P_45, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(((Z0_48 + Z1_49) / 2D))));
InvokeC(Arr(Arr(((V)(((-TW_47) + 0.08))), ((V)((Z1_49 - 0.15)))), Arr(((V)((TW_47 - 0.08))), ((V)((Z1_49 - 0.15))))), "forEach", ref _ic[92], Fn((V _arrowThis553, int _argc542, V _a544, V _a545, V _a546, V _a547, V[] _rest543) => {
Tup a_554 = default;
Tup b2_555 = default;
Tup w_556 = default;
V x_550 = default;
V z_552 = default;
{ V _t548 = ListOf(_a544);
{ V _t549 = GetIdx(_t548, 0D);
x_550 = _t549; }
{ V _t551 = GetIdx(_t548, 1D);
z_552 = _t551; }
}
a_554 = CallT(P_45, V.Undef, x_550, ((V)(0.05)), z_552);
b2_555 = CallT(P_45, V.Undef, x_550, ((V)((TY_51 - 0.03))), z_552);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_554.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_554.Get(1))).S("L").V(Call(r2_21, V.Undef, b2_555.Get(0))).S(" ").V(Call(r2_21, V.Undef, b2_555.Get(1))).End()))).Put("stroke", ((V)("#2a2a34"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((0.045 * ToNum(a_554.Get(2))))))).Put("stroke-linecap", ((V)("round"))).V, tbl_72);
w_556 = CallT(P_45, V.Undef, x_550, ((V)(0.03)), z_552);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, w_556.Get(0))).Put("cy", Call(r2_21, V.Undef, w_556.Get(1))).Put("r", Call(r2_21, V.Undef, ((V)((0.04 * ToNum(w_556.Get(2))))))).Put("fill", ((V)("#1a1a22"))).V, tbl_72);
return default;
}, 1, "", true));
Call(line_74, V.Undef, Arr(Arr(((V)(((-TW_47) + 0.08))), ((V)(0.3)), ((V)((Z1_49 - 0.15)))), Arr(((V)((TW_47 - 0.08))), ((V)(0.3)), ((V)((Z1_49 - 0.15))))), NewObj(2).Put("stroke", ((V)("#2a2a34"))).Put("stroke-width", ((V)(2D))).V, tbl_72);
Call(quad_73, V.Undef, Arr(Arr(((V)((-TW_47))), ((V)((TY_51 - 0.045))), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)((TY_51 - 0.045))), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z0_48))), Arr(((V)((-TW_47))), ((V)(TY_51)), ((V)(Z0_48)))), NewObj(1).Put("fill", ((V)("#1d4a86"))).V, tbl_72);
Call(quad_73, V.Undef, Arr(Arr(((V)(TW_47)), ((V)((TY_51 - 0.045))), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)((TY_51 - 0.045))), ((V)(Z1_49))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z1_49))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z0_48)))), NewObj(1).Put("fill", ((V)("#1a4278"))).V, tbl_72);
Call(quad_73, V.Undef, Arr(Arr(((V)((-TW_47))), ((V)(TY_51)), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z0_48))), Arr(((V)(TW_47)), ((V)(TY_51)), ((V)(Z1_49))), Arr(((V)((-TW_47))), ((V)(TY_51)), ((V)(Z1_49)))), NewObj(1).Put("fill", ((V)("#2d6cc0"))).V, tbl_72);
ln_541 = Fn((V _arrowThis566, int _argc557, V a_563, V b2_564, V w_565, V _a562, V[] _rest558) => {
Tup p_567 = default;
Tup q_568 = default;
p_567 = CallT(P_45, V.Undef, GetIdx(a_563, 0D), ((V)((TY_51 + 0.001))), GetIdx(a_563, 1D));
q_568 = CallT(P_45, V.Undef, GetIdx(b2_564, 0D), ((V)((TY_51 + 0.001))), GetIdx(b2_564, 1D));
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, p_567.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_567.Get(1))).S("L").V(Call(r2_21, V.Undef, q_568.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_568.Get(1))).End()))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", w_565).Put("opacity", ((V)(0.92))).V, tbl_72);
return default;
}, 3, "", true);
Call(ln_541, V.Undef, Arr(((V)(((-TW_47) + 0.015))), ((V)(Z0_48))), Arr(((V)(((-TW_47) + 0.015))), ((V)(Z1_49))), ((V)(2.4)));
Call(ln_541, V.Undef, Arr(((V)((TW_47 - 0.015))), ((V)(Z0_48))), Arr(((V)((TW_47 - 0.015))), ((V)(Z1_49))), ((V)(2.4)));
Call(ln_541, V.Undef, Arr(((V)((-TW_47))), ((V)((Z0_48 + 0.01)))), Arr(((V)(TW_47)), ((V)((Z0_48 + 0.01)))), ((V)(2.4)));
Call(ln_541, V.Undef, Arr(((V)((-TW_47))), ((V)((Z1_49 - 0.01)))), Arr(((V)(TW_47)), ((V)((Z1_49 - 0.01)))), ((V)(1.6)));
Call(ln_541, V.Undef, Arr(((V)(0D)), ((V)(Z0_48))), Arr(((V)(0D)), ((V)(Z1_49))), ((V)(1.2)));
Call(quad_73, V.Undef, Arr(Arr(((V)(((-TW_47) + 0.1))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.15)))), Arr(((V)((-0.05))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.15)))), Arr(((V)((-0.25))), ((V)((TY_51 + 0.001))), ((V)((Z1_49 - 0.2)))), Arr(((V)(((-TW_47) + 0.1))), ((V)((TY_51 + 0.001))), ((V)((Z1_49 - 0.2))))), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.07))).V, tbl_72);
Call(quad_73, V.Undef, Arr(Arr(((V)(0.15)), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.2)))), Arr(((V)((TW_47 - 0.05))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.2)))), Arr(((V)((TW_47 - 0.05))), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.6)))), Arr(((V)(0.3)), ((V)((TY_51 + 0.001))), ((V)((Z0_48 + 0.6))))), NewObj(2).Put("fill", ((V)("#fff4d0"))).Put("opacity", ((V)(0.08))).V, tbl_72);
}
ballFarSh_76 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)("#10203a"))).Put("opacity", ((V)(0.3))).V, tbl_72);
ballFar_77 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_72);
netG_78 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_72);
ballNear_79 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_72);
ballBack_80 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_42);
{
V a_569 = default;
V b2_570 = default;
V c_571 = default;
V d_572 = default;
JsStrBuf m_573 = null;
a_569 = Call(P_45, V.Undef, ((V)(((-TW_47) - 0.06))), ((V)(TY_51)), ((V)(ZN_50)));
b2_570 = Call(P_45, V.Undef, ((V)((TW_47 + 0.06))), ((V)(TY_51)), ((V)(ZN_50)));
c_571 = Call(P_45, V.Undef, ((V)((TW_47 + 0.06))), ((V)((TY_51 + NH_52))), ((V)(ZN_50)));
d_572 = Call(P_45, V.Undef, ((V)(((-TW_47) - 0.06))), ((V)((TY_51 + NH_52))), ((V)(ZN_50)));
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_569, b2_570, c_571, d_572), "map", ref _ic[93], Fn((V _arrowThis581, int _argc574, V s_580, V _a577, V _a578, V _a579, V[] _rest575) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetIdx(s_580, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(s_580, 1D))).End()));
}, 1, "", true)), "join", ref _ic[94], ((V)("L")))).S("Z").End()))).Put("fill", ((V)("#eef2f8"))).Put("opacity", ((V)(0.5))).V, netG_78);
m_573 = JsStrBuf.Local("");
{
double i_582 = 0;
i_582 = 0D;
while (true) {
if (!((i_582 <= 30D))) break;
double x_584 = 0;
Tup p_585 = default;
Tup q_586 = default;
x_584 = (((-TW_47) - 0.06) + ((((2D * TW_47) + 0.12) * i_582) / 30D));
p_585 = CallT(P_45, V.Undef, ((V)(x_584)), ((V)(TY_51)), ((V)(ZN_50)));
q_586 = CallT(P_45, V.Undef, ((V)(x_584)), ((V)((TY_51 + NH_52))), ((V)(ZN_50)));
m_573.S("M").V(Call(r2_21, V.Undef, p_585.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_585.Get(1))).S("L").V(Call(r2_21, V.Undef, q_586.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_586.Get(1)));
i_582++;
}
}
{
double j_587 = 0;
j_587 = 1D;
while (true) {
if (!((j_587 < 4D))) break;
double y_589 = 0;
Tup p_590 = default;
Tup q_591 = default;
y_589 = (TY_51 + ((NH_52 * j_587) / 4D));
p_590 = CallT(P_45, V.Undef, ((V)(((-TW_47) - 0.06))), ((V)(y_589)), ((V)(ZN_50)));
q_591 = CallT(P_45, V.Undef, ((V)((TW_47 + 0.06))), ((V)(y_589)), ((V)(ZN_50)));
m_573.S("M").V(Call(r2_21, V.Undef, p_590.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_590.Get(1))).S("L").V(Call(r2_21, V.Undef, q_591.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_591.Get(1)));
j_587++;
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(m_573.Str))).Put("stroke", ((V)("#3a3a44"))).Put("stroke-width", ((V)(0.6))).Put("opacity", ((V)(0.6))).V, netG_78);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetIdx(d_572, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(d_572, 1D))).S("L").V(Call(r2_21, V.Undef, GetIdx(c_571, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(c_571, 1D))).End()))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(3D))).V, netG_78);
InvokeC(Arr(a_569, b2_570), "forEach", ref _ic[95], Fn((V _arrowThis600, int _argc592, V s_598, V i_599, V _a596, V _a597, V[] _rest593) => {
V t_601 = default;
t_601 = GetK(Arr(d_572, c_571), i_599);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetIdx(s_598, 0D))).S(" ").V(Call(r2_21, V.Undef, Add(GetIdx(s_598, 1D), ((V)(3D))))).S("L").V(Call(r2_21, V.Undef, GetIdx(t_601, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(t_601, 1D))).End()))).Put("stroke", ((V)("#3a3a44"))).Put("stroke-width", ((V)(3D))).V, netG_78);
return default;
}, 2, "", true));
}
ballSh_81 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)("#10203a"))).Put("opacity", ((V)(0.3))).V, ballNear_79);
ball_82 = Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("r", ((V)(5D))).Put("fill", ((V)("#ffffff"))).Put("stroke", ((V)("#e6dccb"))).Put("stroke-width", ((V)(0.8))).V);
trail_83 = Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(3D))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.35))).V);
PADDLE_84 = Fn((V _arrowThis610, int _argc602, V col_608, V edge_609, V _a606, V _a607, V[] _rest603) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-0.75\" y=\"0.2\" width=\"1.5\" height=\"4.6\" rx=\"0.6\" fill=\"#c98a52\" stroke=\"#6b4426\" stroke-width=\"0.35\"/><rect x=\"-0.75\" y=\"1.7\" width=\"1.5\" height=\"0.9\" fill=\"#8a5a2c\" opacity=\"0.6\"/>").S("<ellipse cx=\"0\" cy=\"-3.2\" rx=\"3.7\" ry=\"4\" fill=\"").V(col_608).S("\" stroke=\"").V(edge_609).S("\" stroke-width=\"0.5\"/><ellipse cx=\"-1.1\" cy=\"-4.5\" rx=\"1.3\" ry=\"0.8\" fill=\"#ffffff\" opacity=\"0.3\"/>").End()));
}, 2, "", true);
ok_85 = InvokeC(ctx_40, "opponent", ref _ic[96]);
okName_86 = InvokeC(ctx_40, "nameOf", ref _ic[97], ok_85);
opp_87 = InvokeC(YG_16, "creature", ref _ic[98], oppL_71, ok_85, NewObj(1).Put("yaw", ((V)(0D))).V);
me_88 = InvokeC(ctx_40, "creature", ref _ic[100], GetC(ctx_40, "playerKey", ref _ic[99]), NewObj(1).Put("yaw", ((V)(150D))).V);
MESZ_89 = 140D;
OPSZ_90 = 82D;
ME_91 = NewObj(12).Put("paw", ((V)("pawL"))).Put("arm", ((V)("armL"))).Put("side", ((V)(1D))).Put("ws", NewObj(0).V).Put("off", Arr(((V)(26D)), ((V)((-36D))))).Put("offN", ((V)(0D))).Put("rot", ((V)(50D))).Put("rot0", ((V)(50D))).Put("grip", ((V)(2.5))).Put("pk", ((V)((-0.05)))).Put("pad", Call(PADDLE_84, V.Undef, ((V)("#e8483c")), ((V)("#7a1c18")))).Put("k", ((V)(2.9))).V;
OP_92 = NewObj(10).Put("paw", ((V)("pawR"))).Put("arm", ((V)("armR"))).Put("side", ((V)((-1D)))).Put("ws", NewObj(0).V).Put("off", Arr(((V)(24D)), ((V)((-38D))))).Put("offN", ((V)(0D))).Put("rot", ((V)(20D))).Put("rot0", ((V)(20D))).Put("pad", Call(PADDLE_84, V.Undef, ((V)("#2f6fe0")), ((V)("#14306e")))).Put("k", ((V)(2.3))).V;
MEFX_93 = ((ToNum(GetC(ME_91, "k", ref _ic[101])) * ToNum(Add(GetC(ME_91, "grip", ref _ic[102]), ((V)(3.2))))) * FdLibm.Sin(((ToNum(Add(GetC(ME_91, "rot0", ref _ic[103]), ((V)(10D)))) * System.Math.PI) / 180D)));
InvokeC(Arr(Arr(me_88, ME_91), Arr(opp_87, OP_92)), "forEach", ref _ic[116], Fn((V _arrowThis622, int _argc611, V _a613, V _a614, V _a615, V _a616, V[] _rest612) => {
V I_623 = default;
V c_619 = default;
V Q_621 = default;
{ V _t617 = ListOf(_a613);
{ V _t618 = GetIdx(_t617, 0D);
c_619 = _t618; }
{ V _t620 = GetIdx(_t617, 1D);
Q_621 = _t620; }
}
I_623 = GetC(c_619, "I", ref _ic[104]);
if (!(Truthy(I_623))) {
return default;
}
Set(I_623, "propArm", GetC(Q_621, "arm", ref _ic[105]));
if (!GetC(Q_621, "pk", ref _ic[106]).IsNullish) {
Set(I_623, "propK", GetC(Q_621, "pk", ref _ic[107]));
}
Set(I_623, "propFn", Fn((V _arrowThis631, int _argc624, V I2_630, V _a627, V _a628, V _a629, V[] _rest625) => {
V p_632 = default;
p_632 = (GetC(I2_630, "W", ref _ic[108]) is var _t633 && !Truthy(_t633) ? _t633 : GetK(GetC(I2_630, "W", ref _ic[109]), GetC(Q_621, "paw", ref _ic[110])));
return ((V)((Truthy(p_632) ? JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(r2_21, V.Undef, GetIdx(p_632, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(p_632, 1D))).S(") rotate(").V(Call(r2_21, V.Undef, GetC(Q_621, "rot", ref _ic[111]))).S(") scale(").V(GetC(Q_621, "k", ref _ic[112])).S(")").S((Truthy(GetC(Q_621, "grip", ref _ic[114])) ? JsStrBuf.Begin().S(" translate(0 ").N((-ToNum(GetC(Q_621, "grip", ref _ic[113])))).S(")").End() : "")).S("\">").V(GetC(Q_621, "pad", ref _ic[115])).S("</g>").End() : "")));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
learn_94 = Fn((V _arrowThis642, int _argc634, V c_640, V Q_641, V _a638, V _a639, V[] _rest635) => {
V p_643 = default;
V o_644 = default;
p_643 = ((GetC(c_640, "I", ref _ic[117]) is var _t645 && !Truthy(_t645) ? _t645 : GetC(GetC(c_640, "I", ref _ic[118]), "W", ref _ic[119])) is var _t646 && !Truthy(_t646) ? _t646 : GetK(GetC(GetC(c_640, "I", ref _ic[120]), "W", ref _ic[121]), GetC(Q_641, "paw", ref _ic[122])));
if (!(Truthy(p_643))) {
return default;
}
o_644 = Arr(((V)((ToNum(GetIdx(p_643, 0D)) - 50D))), ((V)((ToNum(GetIdx(p_643, 1D)) - 93D))));
Set(Q_641, "off", (Truthy(GetC(Q_641, "offN", ref _ic[125])) ? Arr(Call(lerp_20, V.Undef, GetIdx(GetC(Q_641, "off", ref _ic[123]), 0D), GetIdx(o_644, 0D), ((V)(0.5))), Call(lerp_20, V.Undef, GetIdx(GetC(Q_641, "off", ref _ic[124]), 1D), GetIdx(o_644, 1D), ((V)(0.5)))) : o_644));
IncM(Q_641, "offN", 1D, false);
return default;
}, 2, "", true);
scoreTx_95 = Call(D_18, V.Undef, ((V)("div")), NewObj(2).Put("cls", ((V)("yg-pill"))).Put("style", ((V)("position:absolute;left:50%;top:12.5%;transform:translateX(-50%);font-size:14px;padding:6px 12px;white-space:nowrap;"))).V, InvokeC(stage_59, "querySelector", ref _ic[126], ((V)(".yg-hud"))));
myHitAt_96 = ((V)((-9D)));
px_97 = 0D;
pxT_98 = ((V)(0D));
pv_99 = 0D;
ox_100 = ((V)(0D));
oxT_101 = ((V)(0D));
ov_102 = 0D;
b_103 = V.Null;
pts_104 = Arr(((V)(0D)), ((V)(0D)));
rally_105 = 0D;
best_106 = 0D;
serve_107 = ((V)(0D));
serveN_108 = 0D;
phase_109 = new JsStrBuf("serve");
ph0_110 = ((V)(0D));
tNow_111 = ((V)(0D));
swingP_112 = ((V)((-9D)));
swingO_113 = ((V)((-9D)));
lastHit_114 = ((V)(0D));
skill_115 = ((V)(0.55));
trailPts_116 = Arr();
dustAt_117 = 0D;
pvPrev_118 = 0D;
say_119 = Fn((V _arrowThis653, int _argc647, V _a649, V _a650, V _a651, V _a652, V[] _rest648) => {
Set(scoreTx_95, "textContent", ((V)(JsStrBuf.Begin().S("You ").V(GetIdx(pts_104, 0D)).S(" \u2013 ").V(GetIdx(pts_104, 1D)).S(" ").V(okName_86).End())));
InvokeC(ctx_40, "timer", ref _ic[127], ((V)("")));
return default;
}, 0, "", true);
api_127 = NewObj(10).Put("oppKey", ok_85).Put("start", Fn((V _self654, int _argc655, V _a657, V _a658, V _a659, V _a660, V[] _rest656) => {
if (_self654.IsNullish) _self654 = GlobalV;
Set(api_127, "_done", (false ? V.True : V.False));
pts_104 = Arr(((V)(0D)), ((V)(0D)));
rally_105 = 0D;
best_106 = 0D;
serveN_108 = 0D;
InvokeC(ctx_40, "setScore", ref _ic[128], ((V)(0D)));
Call(say_119, V.Undef);
Call(newBall_120, V.Undef, ((V)(0D)));
InvokeC(me_88, "play", ref _ic[129], ((V)("idle")));
InvokeC(opp_87, "play", ref _ic[130], ((V)("idle")));
return default;
}, 0, "start", false)).Put("down", Fn((V _self661, int _argc662, V p_668, V _a665, V _a666, V _a667, V[] _rest663) => {
if (_self661.IsNullish) _self661 = GlobalV;
pxT_98 = Call(fingerToPx_68, V.Undef, GetC(p_668, "x", ref _ic[131]));
if (((string.Equals(phase_109.Str, "serve") && SEqN(serve_107, 0D)) && ((ToNum(tNow_111) - ToNum(ph0_110)) > 300D))) {
phase_109.Set("play");
InvokeC(ctx_40, "hint", ref _ic[132], ((V)("")));
Set(b_103, "x", ((V)(px_97)));
Call(hitByMe_122, V.Undef);
}
return default;
}, 1, "down", false)).Put("move", Fn((V _self669, int _argc670, V p_676, V _a673, V _a674, V _a675, V[] _rest671) => {
if (_self669.IsNullish) _self669 = GlobalV;
pxT_98 = Call(fingerToPx_68, V.Undef, GetC(p_676, "x", ref _ic[133]));
return default;
}, 1, "move", false)).Put("key", Fn((V _self677, int _argc678, V k_684, V dn_685, V _a682, V _a683, V[] _rest679) => {
if (_self677.IsNullish) _self677 = GlobalV;
if (!(Truthy(dn_685))) {
return default;
}
if (SEqS(k_684, "ArrowLeft")) {
pxT_98 = Call(cl_19, V.Undef, ((V)((ToNum(pxT_98) - 0.15))), ((V)((-PXM_63))), ((V)(PXM_63)));
return (true ? V.True : V.False);
}
if (SEqS(k_684, "ArrowRight")) {
pxT_98 = Call(cl_19, V.Undef, Add(pxT_98, ((V)(0.15))), ((V)((-PXM_63))), ((V)(PXM_63)));
return (true ? V.True : V.False);
}
if ((SEqS(k_684, " ") || SEqS(k_684, "ArrowUp"))) {
InvokeC(api_127, "down", ref _ic[134], NewObj(1).Put("x", ((V)((((ToNum(W_43) / 2D) + PAN0_60) + (px_97 * (ToNum(KP_62) - PANK_61)))))).V);
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis692, int _argc686, V _a688, V _a689, V _a690, V _a691, V[] _rest687) => {
return NewObj(8).Put("phase", ((V)(phase_109.Str))).Put("pts", InvokeC(pts_104, "slice", ref _ic[135])).Put("rally", ((V)(rally_105))).Put("best", ((V)(best_106))).Put("b", (b_103 is var _t701 && !Truthy(_t701) ? _t701 : InvokeC(Arr(GetC(b_103, "x", ref _ic[137]), GetC(b_103, "y", ref _ic[138]), GetC(b_103, "z", ref _ic[139])), "map", ref _ic[140], Fn((V _arrowThis700, int _argc693, V v_699, V _a696, V _a697, V _a698, V[] _rest694) => {
return ((V)(ToNum(InvokeC(v_699, "toFixed", ref _ic[136], ((V)(2D))))));
}, 1, "", true)))).Put("px", ((V)(ToNum(InvokeC(((V)(px_97)), "toFixed", ref _ic[141], ((V)(2D))))))).Put("off", InvokeC(GetC(ME_91, "off", ref _ic[143]), "map", ref _ic[144], Fn((V _arrowThis709, int _argc702, V v_708, V _a705, V _a706, V _a707, V[] _rest703) => {
return ((V)(ToNum(InvokeC(v_708, "toFixed", ref _ic[142], ((V)(1D))))));
}, 1, "", true))).Put("offO", InvokeC(GetC(OP_92, "off", ref _ic[146]), "map", ref _ic[147], Fn((V _arrowThis717, int _argc710, V v_716, V _a713, V _a714, V _a715, V[] _rest711) => {
return ((V)(ToNum(InvokeC(v_716, "toFixed", ref _ic[145], ((V)(1D))))));
}, 1, "", true))).V;
}, 0, "_state", true)).Put("_aimAt", Fn((V _arrowThis724, int _argc718, V _a720, V _a721, V _a722, V _a723, V[] _rest719) => {
if (Truthy((b_103 is var _t725 && !Truthy(_t725) ? _t725 : (LtN(GetC(b_103, "vz", ref _ic[148]), 0D) ? V.True : V.False)))) {
double tz_726 = 0;
tz_726 = ((ZP_54 - ToNum(GetC(b_103, "z", ref _ic[149]))) / ToNum(GetC(b_103, "vz", ref _ic[150])));
pxT_98 = Call(cl_19, V.Undef, Add(GetC(b_103, "x", ref _ic[151]), ((V)((ToNum(GetC(b_103, "vx", ref _ic[152])) * tz_726)))), ((V)((-PXM_63))), ((V)(PXM_63)));
}
return default;
}, 0, "_aimAt", true)).Put("celebrate", Fn((V _self727, int _argc728, V st_734, V _a731, V _a732, V _a733, V[] _rest729) => {
if (_self727.IsNullish) _self727 = GlobalV;
Set(api_127, "_done", (true ? V.True : V.False));
InvokeC(me_88, "pose", ref _ic[153], NewObj(1).Put("armL", ((V)(60D))).V);
InvokeC(me_88, "yaw", ref _ic[154], ((V)(0D)));
InvokeC(me_88, "play", ref _ic[155], ((V)((GeN(st_734, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self735, int _argc736, V dt_742, V t_743, V _a740, V _a741, V[] _rest737) => {
double px0_744 = 0;
V tgt_745 = default;
double sp_746 = 0;
V ox0_747 = default;
V windMe_748 = default;
V windOp_749 = default;
V runMe_750 = default;
V runOp_751 = default;
if (_self735.IsNullish) _self735 = GlobalV;
tNow_111 = t_743;
px0_744 = px_97;
tgt_745 = pxT_98;
if (Truthy((((b_103 is var _t752 && !Truthy(_t752) ? _t752 : (string.Equals(phase_109.Str, "play") ? V.True : V.False)) is var _t753 && !Truthy(_t753) ? _t753 : (LtN(GetC(b_103, "vz", ref _ic[156]), 0D) ? V.True : V.False)) is var _t754 && !Truthy(_t754) ? _t754 : (GtN(GetC(b_103, "z", ref _ic[157]), ZP_54) ? V.True : V.False)))) {
double tz_755 = 0;
tz_755 = ((ZP_54 - ToNum(GetC(b_103, "z", ref _ic[158]))) / ToNum(GetC(b_103, "vz", ref _ic[159])));
tgt_745 = Call(cl_19, V.Undef, Add(pxT_98, Call(cl_19, V.Undef, ((V)((ToNum(Add(GetC(b_103, "x", ref _ic[160]), ((V)((ToNum(GetC(b_103, "vx", ref _ic[161])) * tz_755))))) - ToNum(pxT_98)))), ((V)((-ASSIST_65))), ((V)(ASSIST_65)))), ((V)((-PXM_63))), ((V)(PXM_63)));
}
px_97 = (px_97 + ((ToNum(tgt_745) - px_97) * (1D - FdLibm.Exp(((-ToNum(dt_742)) * 12D)))));
pv_99 = ((px_97 - px0_744) / Max(ToNum(dt_742), 0.001));
if (Truthy((((b_103 is var _t756 && !Truthy(_t756) ? _t756 : (string.Equals(phase_109.Str, "serve") ? V.True : V.False)) is var _t757 && !Truthy(_t757) ? _t757 : (SEqN(serve_107, 1D) ? V.True : V.False)) is var _t758 && !Truthy(_t758) ? _t758 : (((ToNum(t_743) - ToNum(ph0_110)) > 900D) ? V.True : V.False)))) {
phase_109.Set("play");
Call(hitByOpp_123, V.Undef);
}
if (Truthy(((b_103 is var _t759 && !Truthy(_t759) ? _t759 : (string.Equals(phase_109.Str, "serve") ? V.True : V.False)) is var _t760 && !Truthy(_t760) ? _t760 : (SEqN(serve_107, 0D) ? V.True : V.False)))) {
Set(b_103, "x", ((V)(px_97)));
Set(b_103, "y", ((V)(((TY_51 + 0.3) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_743) - ToNum(ph0_110)) / 260D))) * 0.15)))));
Set(b_103, "z", ((V)((ZP_54 + 0.02))));
}
if (Truthy((b_103 is var _t761 && !Truthy(_t761) ? _t761 : ((string.Equals(phase_109.Str, "play") || string.Equals(phase_109.Str, "point")) ? V.True : V.False)))) {
double n_762 = 0;
n_762 = 4D;
{
double i_763 = 0;
i_763 = 0D;
while (true) {
if (!((i_763 < n_762))) break;
double h_765 = 0;
V pz_766 = default;
h_765 = (ToNum(dt_742) / n_762);
pz_766 = GetC(b_103, "z", ref _ic[162]);
OpSet(b_103, "vy", 1, ((V)((G_46 * h_765))));
OpSet(b_103, "x", 0, ((V)((ToNum(GetC(b_103, "vx", ref _ic[163])) * h_765))));
OpSet(b_103, "y", 0, ((V)((ToNum(GetC(b_103, "vy", ref _ic[164])) * h_765))));
OpSet(b_103, "z", 0, ((V)((ToNum(GetC(b_103, "vz", ref _ic[165])) * h_765))));
if (((((LeN(GetC(b_103, "y", ref _ic[166]), (TY_51 + BR_53)) && LtN(GetC(b_103, "vy", ref _ic[167]), 0D)) && (System.Math.Abs(ToNum(GetC(b_103, "x", ref _ic[168]))) <= TW_47)) && GeN(GetC(b_103, "z", ref _ic[169]), Z0_48)) && LeN(GetC(b_103, "z", ref _ic[170]), Z1_49))) {
double hs_767 = 0;
Set(b_103, "y", ((V)((TY_51 + BR_53))));
Set(b_103, "vy", ((V)(((-ToNum(GetC(b_103, "vy", ref _ic[171]))) * 0.82))));
IncM(b_103, "bounces", 1D, false);
InvokeC(SFX_23, "tap", ref _ic[172]);
hs_767 = (LtN(GetC(b_103, "z", ref _ic[173]), ZN_50) ? 0D : 1D);
if (string.Equals(phase_109.Str, "play")) {
if (SEqN(lastHit_114, hs_767)) {
Call(point_124, V.Undef, (SEqN(lastHit_114, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_114, 1D) ? "Fault!" : "Fault"))));
} else {
if (GeN(GetC(b_103, "bounces", ref _ic[174]), 2D)) {
Call(point_124, V.Undef, ((hs_767 == 1D) ? V.True : V.False), ((hs_767 == 1D) ? ((V)("Point!")) : V.Null));
}
}
}
}
if ((((string.Equals(phase_109.Str, "play") && (((ToNum(pz_766) - ZN_50) * (ToNum(GetC(b_103, "z", ref _ic[175])) - ZN_50)) <= 0D)) && LtN(GetC(b_103, "y", ref _ic[176]), ((TY_51 + NH_52) + BR_53))) && (System.Math.Abs(ToNum(GetC(b_103, "x", ref _ic[177]))) < (TW_47 + 0.06)))) {
Set(b_103, "vz", ((V)(((-ToNum(GetC(b_103, "vz", ref _ic[178]))) * 0.15))));
OpSet(b_103, "vx", 2, ((V)(0.3)));
InvokeC(SFX_23, "thud", ref _ic[179]);
Call(point_124, V.Undef, (SEqN(lastHit_114, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_114, 1D) ? "Net!" : "Into the net"))));
}
if (LtN(GetC(b_103, "y", ref _ic[180]), BR_53)) {
if ((string.Equals(phase_109.Str, "play") && SEqN(GetC(b_103, "bounces", ref _ic[181]), 0D))) {
Call(point_124, V.Undef, (SEqN(lastHit_114, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_114, 1D) ? "Out!" : "Out"))));
}
Set(b_103, "y", ((V)(BR_53)));
Set(b_103, "vy", ((V)(((-ToNum(GetC(b_103, "vy", ref _ic[182]))) * 0.5))));
OpSet(b_103, "vx", 2, ((V)(0.7)));
OpSet(b_103, "vz", 2, ((V)(0.7)));
}
if (string.Equals(phase_109.Str, "play")) {
if (((LtN(GetC(b_103, "vz", ref _ic[183]), 0D) && GeN(pz_766, ZP_54)) && LtN(GetC(b_103, "z", ref _ic[184]), ZP_54))) {
if (SEqN(GetC(b_103, "bounces", ref _ic[185]), 0D)) {
Call(point_124, V.Undef, (true ? V.True : V.False), ((V)("Out!")));
} else {
if ((LtN(GetC(b_103, "y", ref _ic[186]), (TY_51 + 0.75)) && (System.Math.Abs((ToNum(GetC(b_103, "x", ref _ic[187])) - px_97)) < REACH_64))) {
Call(hitByMe_122, V.Undef);
}
}
}
if (LtN(GetC(b_103, "z", ref _ic[188]), (ZP_54 - 0.35))) {
Call(point_124, V.Undef, (false ? V.True : V.False), V.Null);
}
if (((GtN(GetC(b_103, "vz", ref _ic[189]), 0D) && LeN(pz_766, ZO_55)) && GtN(GetC(b_103, "z", ref _ic[190]), ZO_55))) {
if (SEqN(GetC(b_103, "bounces", ref _ic[191]), 0D)) {
Call(point_124, V.Undef, (false ? V.True : V.False), ((V)("Out")));
} else {
if (LtN(GetC(b_103, "y", ref _ic[192]), (TY_51 + 0.75))) {
V pMiss_768 = default;
pMiss_768 = Call(cl_19, V.Undef, ((V)((((0.01 + (rally_105 * 0.002)) + ((System.Math.Abs((ToNum(GetC(b_103, "x", ref _ic[193])) - ToNum(ox_100))) / 0.13) * 0.15)) - ((ToNum(skill_115) - 0.5) * 0.08)))), ((V)(0.01)), ((V)(0.4)));
if (((System.Math.Abs((ToNum(GetC(b_103, "x", ref _ic[194])) - ToNum(ox_100))) < 0.13) && Gt(InvokeC(G("Math"), "random", ref _ic[195]), pMiss_768))) {
Call(hitByOpp_123, V.Undef);
} else {
if ((System.Math.Abs((ToNum(GetC(b_103, "x", ref _ic[196])) - ToNum(ox_100))) < 0.2)) {
swingO_113 = tNow_111;
}
}
}
}
}
if (GtN(GetC(b_103, "z", ref _ic[197]), (ZO_55 + 0.4))) {
Call(point_124, V.Undef, (true ? V.True : V.False), ((V)("Point!")));
}
}
i_763++;
}
}
}
if ((string.Equals(phase_109.Str, "point") && ((ToNum(t_743) - ToNum(ph0_110)) > 1200D))) {
if ((GeN(GetIdx(pts_104, 0D), 7D) || GeN(GetIdx(pts_104, 1D), 7D))) {
V won_769 = default;
phase_109.Set("done");
won_769 = (Gt(GetIdx(pts_104, 0D), GetIdx(pts_104, 1D)) ? V.True : V.False);
if (Truthy(won_769)) {
Invoke(ctx_40, "add", ((V)((50D + (best_106 * 5D)))), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.46))), ((V)(JsStrBuf.Begin().S("You win! +").N((50D + (best_106 * 5D))).End())), ((V)("#ffe36e")));
} else {
InvokeC(ctx_40, "add", ref _ic[198], ((V)((best_106 * 5D))));
}
InvokeC(ctx_40, "finish", ref _ic[199], NewObj(3).Put("title", ((V)((Truthy(won_769) ? "You win!" : JsStrBuf.Begin().V(okName_86).S(" wins").End())))).Put("sub", ((V)(JsStrBuf.Begin().S("You ").V(GetIdx(pts_104, 0D)).S(" \u2013 ").V(GetIdx(pts_104, 1D)).S(" \u00b7 best rally ").N(best_106).End()))).Put("delay", ((V)(900D))).V);
} else {
serveN_108++;
Call(newBall_120, V.Undef, ((V)((System.Math.Floor((serveN_108 / 2D)) % 2D))));
}
}
if (Truthy(((b_103 is var _t770 && !Truthy(_t770) ? _t770 : (string.Equals(phase_109.Str, "play") ? V.True : V.False)) is var _t771 && !Truthy(_t771) ? _t771 : (GtN(GetC(b_103, "vz", ref _ic[200]), 0D) ? V.True : V.False)))) {
if (((ToNum(t_743) - ToNum(myHitAt_96)) > ((0.2 - (ToNum(skill_115) * 0.1)) * 1000D))) {
double tz_772 = 0;
V gx_773 = default;
double err_774 = 0;
tz_772 = ((ZO_55 - ToNum(GetC(b_103, "z", ref _ic[201]))) / ToNum(GetC(b_103, "vz", ref _ic[202])));
gx_773 = Add(GetC(b_103, "x", ref _ic[203]), ((V)((ToNum(GetC(b_103, "vx", ref _ic[204])) * tz_772))));
err_774 = (((1D - ToNum(skill_115)) * 0.16) * FdLibm.Sin(((ToNum(t_743) / 300D) + rally_105)));
oxT_101 = Call(cl_19, V.Undef, Add(gx_773, ((V)(err_774))), ((V)((-OXM_66))), ((V)(OXM_66)));
}
} else {
if ((!string.Equals(phase_109.Str, "serve") || SEqN(serve_107, 0D))) {
oxT_101 = Call(lerp_20, V.Undef, oxT_101, ((V)(0D)), ((V)((1D - FdLibm.Exp(((-ToNum(dt_742)) * 2D))))));
}
}
sp_746 = (0.8 + (ToNum(skill_115) * 0.8));
ox0_747 = ox_100;
ox_100 = Add(ox_100, Call(cl_19, V.Undef, ((V)((ToNum(oxT_101) - ToNum(ox_100)))), ((V)(((-sp_746) * ToNum(dt_742)))), ((V)((sp_746 * ToNum(dt_742))))));
if ((string.Equals(phase_109.Str, "serve") && SEqN(serve_107, 1D))) {
ox_100 = Call(lerp_20, V.Undef, ox_100, ((V)(0D)), ((V)(0.1)));
Set(b_103, "x", ox_100);
Set(b_103, "y", ((V)(((TY_51 + 0.28) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_743) - ToNum(ph0_110)) / 240D))) * 0.12)))));
Set(b_103, "z", ((V)((ZO_55 - 0.02))));
}
ov_102 = ((ToNum(ox_100) - ToNum(ox0_747)) / Max(ToNum(dt_742), 0.001));
windMe_748 = (Truthy((((b_103 is var _t775 && !Truthy(_t775) ? _t775 : (string.Equals(phase_109.Str, "play") ? V.True : V.False)) is var _t776 && !Truthy(_t776) ? _t776 : (LtN(GetC(b_103, "vz", ref _ic[207]), 0D) ? V.True : V.False)) is var _t777 && !Truthy(_t777) ? _t777 : (GtN(GetC(b_103, "z", ref _ic[208]), ZP_54) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ToNum(GetC(b_103, "z", ref _ic[205])) - ZP_54) / (-ToNum(GetC(b_103, "vz", ref _ic[206])))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
windOp_749 = (Truthy((((b_103 is var _t778 && !Truthy(_t778) ? _t778 : (string.Equals(phase_109.Str, "play") ? V.True : V.False)) is var _t779 && !Truthy(_t779) ? _t779 : (GtN(GetC(b_103, "vz", ref _ic[211]), 0D) ? V.True : V.False)) is var _t780 && !Truthy(_t780) ? _t780 : (LtN(GetC(b_103, "z", ref _ic[212]), ZO_55) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ZO_55 - ToNum(GetC(b_103, "z", ref _ic[209]))) / ToNum(GetC(b_103, "vz", ref _ic[210]))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
runMe_750 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(pv_99) / 1.6))), ((V)(0D)), ((V)(1D)));
runOp_751 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(ov_102) / 1.4))), ((V)(0D)), ((V)(1D)));
if (Truthy(((((b_103 is var _t781 && !Truthy(_t781) ? _t781 : (string.Equals(phase_109.Str, "play") ? V.True : V.False)) is var _t782 && !Truthy(_t782) ? _t782 : (LtN(GetC(b_103, "vz", ref _ic[213]), 0D) ? V.True : V.False)) is var _t783 && !Truthy(_t783) ? _t783 : (GtN(GetC(b_103, "z", ref _ic[214]), ZP_54) ? V.True : V.False)) is var _t784 && !Truthy(_t784) ? _t784 : (((ToNum(t_743) - ToNum(swingP_112)) > 600D) ? V.True : V.False)))) {
double tz_785 = 0;
V gx_786 = default;
tz_785 = ((ToNum(GetC(b_103, "z", ref _ic[215])) - ZP_54) / (-ToNum(GetC(b_103, "vz", ref _ic[216]))));
gx_786 = Add(GetC(b_103, "x", ref _ic[217]), ((V)((ToNum(GetC(b_103, "vx", ref _ic[218])) * tz_785))));
if (((tz_785 < 0.075) && (System.Math.Abs((ToNum(gx_786) - px_97)) < (REACH_64 + 0.08)))) {
swingP_112 = ((V)((ToNum(Add(t_743, ((V)((tz_785 * 1000D))))) - 60D)));
}
}
if (Truthy(((((b_103 is var _t787 && !Truthy(_t787) ? _t787 : (string.Equals(phase_109.Str, "play") ? V.True : V.False)) is var _t788 && !Truthy(_t788) ? _t788 : (GtN(GetC(b_103, "vz", ref _ic[219]), 0D) ? V.True : V.False)) is var _t789 && !Truthy(_t789) ? _t789 : (LtN(GetC(b_103, "z", ref _ic[220]), ZO_55) ? V.True : V.False)) is var _t790 && !Truthy(_t790) ? _t790 : (((ToNum(t_743) - ToNum(swingO_113)) > 600D) ? V.True : V.False)))) {
double tz_791 = 0;
V gx_792 = default;
tz_791 = ((ZO_55 - ToNum(GetC(b_103, "z", ref _ic[221]))) / ToNum(GetC(b_103, "vz", ref _ic[222])));
gx_792 = Add(GetC(b_103, "x", ref _ic[223]), ((V)((ToNum(GetC(b_103, "vx", ref _ic[224])) * tz_791))));
if (((tz_791 < 0.075) && (System.Math.Abs((ToNum(gx_792) - ToNum(ox_100))) < 0.2))) {
swingO_113 = ((V)((ToNum(Add(t_743, ((V)((tz_791 * 1000D))))) - 60D)));
}
}
if (!(Truthy(GetC(api_127, "_done", ref _ic[225])))) {
Call(poseCreature_126, V.Undef, me_88, ME_91, Call(swingPose_125, V.Undef, windMe_748, ((V)((ToNum(t_743) - ToNum(swingP_112))))), runMe_750, dt_742, ((V)(180D)), Add(((V)(150D)), Call(cl_19, V.Undef, ((V)((pv_99 * 6D))), ((V)((-14D))), ((V)(14D)))), NewObj(2).Put("tilt", Call(cl_19, V.Undef, ((V)((pv_99 * 5D))), ((V)((-7D))), ((V)(7D)))).Put("smile", ((V)((string.Equals(phase_109.Str, "point") ? 0D : 0.2)))).V);
}
Call(poseCreature_126, V.Undef, opp_87, OP_92, Call(swingPose_125, V.Undef, windOp_749, ((V)((ToNum(t_743) - ToNum(swingO_113))))), runOp_751, dt_742, ((V)(0D)), Add(Call(cl_19, V.Undef, ((V)(((-ov_102) * 6D))), ((V)((-16D))), ((V)(16D))), ((V)(8D))), NewObj(1).Put("tilt", Call(cl_19, V.Undef, ((V)(((-ov_102) * 5D))), ((V)((-7D))), ((V)(7D)))).V);
pvPrev_118 = pv_99;
if (((((GtN(t_743, 600D) && LtN(GetC(ME_91, "offN", ref _ic[226]), 6D)) && LtN(windMe_748, 0.05)) && ((ToNum(t_743) - ToNum(swingP_112)) > 700D)) && LtN(runMe_750, 0.05))) {
Call(learn_94, V.Undef, me_88, ME_91);
}
if (((((GtN(t_743, 600D) && LtN(GetC(OP_92, "offN", ref _ic[227]), 6D)) && LtN(windOp_749, 0.05)) && ((ToNum(t_743) - ToNum(swingO_113)) > 700D)) && LtN(runOp_751, 0.05))) {
Call(learn_94, V.Undef, opp_87, OP_92);
}
{
Tup g_793 = default;
double k_794 = 0;
g_793 = CallT(P_45, V.Undef, ((V)(px_97)), ((V)((TY_51 + 0.11))), ((V)(ZP_54)));
k_794 = (MESZ_89 / 100D);
InvokeC(me_88, "set", ref _ic[230], ((V)((ToNum(g_793.Get(0)) - (ToNum(Add(GetIdx(GetC(ME_91, "off", ref _ic[228]), 0D), ((V)(MEFX_93)))) * k_794)))), ((V)((ToNum(g_793.Get(1)) - (ToNum(GetIdx(GetC(ME_91, "off", ref _ic[229]), 1D)) * k_794)))), ((V)(MESZ_89)));
}
{
Tup g_795 = default;
double k_796 = 0;
g_795 = CallT(P_45, V.Undef, ox_100, ((V)((TY_51 + 0.12))), ((V)(ZO_55)));
k_796 = (OPSZ_90 / 100D);
InvokeC(opp_87, "set", ref _ic[233], ((V)((ToNum(g_795.Get(0)) - (ToNum(GetIdx(GetC(OP_92, "off", ref _ic[231]), 0D)) * k_796)))), ((V)((ToNum(g_795.Get(1)) - (ToNum(GetIdx(GetC(OP_92, "off", ref _ic[232]), 1D)) * k_796)))), ((V)(OPSZ_90)));
}
{
double pan_797 = 0;
V tr_798 = default;
pan_797 = (PAN0_60 - (px_97 * PANK_61));
tr_798 = ((V)(JsStrBuf.Begin().S("translateX(").V(Call(r2_21, V.Undef, ((V)(((pan_797 / ToNum(W_43)) * 100D))))).S("%)").End()));
InvokeC(Arr(scene_70, bg_41, oppL_71, tbl_72, GetC(ctx_40, "crl", ref _ic[237]), fg_42), "forEach", ref _ic[238], Fn((V _arrowThis806, int _argc799, V e_805, V _a802, V _a803, V _a804, V[] _rest800) => {
if (!SEq(GetC(GetC(e_805, "style", ref _ic[234]), "transform", ref _ic[235]), tr_798)) {
Set(GetC(e_805, "style", ref _ic[236]), "transform", tr_798);
}
return default;
}, 1, "", true));
}
if (Truthy(b_103)) {
Tup s_807 = default;
double r_808 = 0;
V lay_809 = default;
V onT_810 = default;
double gy_811 = 0;
Tup g0_812 = default;
V hk_813 = default;
s_807 = CallT(P_45, V.Undef, GetC(b_103, "x", ref _ic[239]), GetC(b_103, "y", ref _ic[240]), GetC(b_103, "z", ref _ic[241]));
r_808 = Max(2.4, (BR_53 * ToNum(s_807.Get(2))));
InvokeC(ball_82, "setAttribute", ref _ic[242], ((V)("cx")), Call(r2_21, V.Undef, s_807.Get(0)));
InvokeC(ball_82, "setAttribute", ref _ic[243], ((V)("cy")), Call(r2_21, V.Undef, s_807.Get(1)));
InvokeC(ball_82, "setAttribute", ref _ic[244], ((V)("r")), Call(r2_21, V.Undef, ((V)(r_808))));
lay_809 = (GtN(GetC(b_103, "z", ref _ic[246]), ZN_50) ? ballFar_77 : (GtN(GetC(b_103, "z", ref _ic[245]), 0.2) ? ballNear_79 : ballBack_80));
if (!SEq(GetC(ball_82, "parentNode", ref _ic[247]), lay_809)) {
InvokeC(lay_809, "appendChild", ref _ic[248], trail_83);
InvokeC(lay_809, "appendChild", ref _ic[249], ball_82);
}
if (!SEq(GetC(ballSh_81, "parentNode", ref _ic[250]), (GtN(GetC(b_103, "z", ref _ic[251]), ZN_50) ? tbl_72 : ballNear_79))) {
if (GtN(GetC(b_103, "z", ref _ic[252]), ZN_50)) {
InvokeC(tbl_72, "insertBefore", ref _ic[253], ballSh_81, ballFar_77);
} else {
InvokeC(ballNear_79, "insertBefore", ref _ic[255], ballSh_81, GetC(ballNear_79, "firstChild", ref _ic[254]));
}
}
onT_810 = ((((System.Math.Abs(ToNum(GetC(b_103, "x", ref _ic[256]))) <= TW_47) && GeN(GetC(b_103, "z", ref _ic[257]), Z0_48)) && LeN(GetC(b_103, "z", ref _ic[258]), Z1_49)) ? V.True : V.False);
gy_811 = (Truthy(onT_810) ? TY_51 : 0D);
g0_812 = CallT(P_45, V.Undef, GetC(b_103, "x", ref _ic[259]), ((V)(gy_811)), GetC(b_103, "z", ref _ic[260]));
hk_813 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(b_103, "y", ref _ic[261])) - gy_811) / 1D)))), ((V)(0.2)), ((V)(1D)));
InvokeC(ballSh_81, "setAttribute", ref _ic[262], ((V)("cx")), Call(r2_21, V.Undef, g0_812.Get(0)));
InvokeC(ballSh_81, "setAttribute", ref _ic[263], ((V)("cy")), Call(r2_21, V.Undef, g0_812.Get(1)));
InvokeC(ballSh_81, "setAttribute", ref _ic[264], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((r_808 * 1.2) * ToNum(hk_813))))));
InvokeC(ballSh_81, "setAttribute", ref _ic[265], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((r_808 * 0.5) * ToNum(hk_813))))));
InvokeC(ballSh_81, "setAttribute", ref _ic[266], ((V)("opacity")), Call(r2_21, V.Undef, ((V)((0.35 * ToNum(hk_813))))));
InvokeC(trailPts_116, "push", ref _ic[267], Arr(s_807.Get(0), s_807.Get(1)));
if (GtN(GetC(trailPts_116, "length", ref _ic[268]), 6D)) {
InvokeC(trailPts_116, "shift", ref _ic[269]);
}
InvokeC(trail_83, "setAttribute", ref _ic[272], ((V)("d")), ((V)((string.Equals(phase_109.Str, "play") ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(trailPts_116, "map", ref _ic[270], Fn((V _arrowThis821, int _argc814, V q_820, V _a817, V _a818, V _a819, V[] _rest815) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetIdx(q_820, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(q_820, 1D))).End()));
}, 1, "", true)), "join", ref _ic[271], ((V)("L")))).End() : ""))));
}
return default;
}, 2, "update", false)).Put("destroy", Fn((V _self822, int _argc823, V _a825, V _a826, V _a827, V _a828, V[] _rest824) => {
if (_self822.IsNullish) _self822 = GlobalV;
InvokeC(Arr(bg_41, GetC(ctx_40, "crl", ref _ic[274]), fg_42), "forEach", ref _ic[275], Fn((V _arrowThis836, int _argc829, V e_835, V _a832, V _a833, V _a834, V[] _rest830) => {
Set(GetC(e_835, "style", ref _ic[273]), "transform", ((V)("")));
return default;
}, 1, "", true));
InvokeC(Arr(me_88, opp_87), "forEach", ref _ic[280], Fn((V _arrowThis844, int _argc837, V c_843, V _a840, V _a841, V _a842, V[] _rest838) => {
if (Truthy(GetC(c_843, "I", ref _ic[276]))) {
Set(GetC(c_843, "I", ref _ic[277]), "propFn", V.Null);
Set(GetC(c_843, "I", ref _ic[278]), "propArm", V.Null);
Set(GetC(c_843, "I", ref _ic[279]), "propK", V.Null);
}
return default;
}, 1, "", true));
InvokeC(opp_87, "destroy", ref _ic[281]);
InvokeC(oppL_71, "remove", ref _ic[282]);
InvokeC(tbl_72, "remove", ref _ic[283]);
InvokeC(scene_70, "remove", ref _ic[284]);
return default;
}, 0, "destroy", false)).V;
InvokeC(ballFarSh_76, "remove", ref _ic[285]);
Call(newBall_120, V.Undef, ((V)(0D)));
Call(say_119, V.Undef);
return api_127;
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
