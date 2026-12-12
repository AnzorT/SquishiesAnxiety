// yg-pong.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_pong_js
    {

        // eo (yg-pong.js:35), called directly
        static double H494(double u_495) { return (1D - ((1D - u_495) * (1D - u_495))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(269);
_mc = NewMC(108);
_sh = new Shape[91];
_ln = new string[][] {
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "transform" },
new string[] { "transform", "opacity" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "d", "fill", "opacity" },
new string[] { "d", "fill", "opacity" },
new string[] { "d", "fill", "opacity" },
new string[] { "d", "fill", "opacity" },
new string[] { "d", "fill", "opacity" },
new string[] { "d", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "fill" },
new string[] { "fill", "opacity" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width", "opacity" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "d", "stroke", "stroke-width", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "d", "fill" },
new string[] { "d", "fill" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "d", "stroke", "stroke-width" },
new string[] { "d", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "fill" },
new string[] { "d", "stroke", "stroke-width" },
new string[] { "d", "stroke", "stroke-width" },
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "d", "fill", "opacity" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "fill" },
new string[] { "x", "y", "width", "height", "fill", "filter", "clip-path", "opacity" },
new string[] { "id" },
new string[] { "stroke", "stroke-width", "opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "opacity" },
new string[] { "d", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "d", "fill", "stroke", "stroke-width" },
new string[] { "d", "stroke", "stroke-width" },
new string[] { "d", "stroke", "stroke-width", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "x", "y", "z", "vx", "vy", "vz", "bounces", "side" },
new string[] { "v", "life" },
new string[] { "a", "hx", "hy", "hz", "lean", "lift", "sq", "yaw", "rot" },
new string[] { "a", "hx", "hy", "hz", "lean", "lift", "sq", "yaw", "rot" },
new string[] { "a", "hx", "hy", "hz", "lean", "lift", "sq", "yaw", "rot" },
new string[] { "lean", "lift", "sq" },
new string[] { "cls" },
new string[] { "d" },
new string[] { "d", "fill" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "stroke", "stroke-width" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "d", "stroke", "stroke-width", "opacity" },
new string[] { "fill", "opacity" },
new string[] { "fill", "opacity" },
new string[] { "fill", "opacity" },
new string[] { "d", "fill", "opacity" },
new string[] { "d", "stroke", "stroke-width", "opacity" },
new string[] { "d", "stroke", "stroke-width" },
new string[] { "d", "stroke", "stroke-width" },
new string[] { "fill", "opacity" },
new string[] { "r", "fill", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "yaw" },
new string[] { "yaw" },
new string[] { "paw", "arm", "side", "ws", "off", "offN", "rot", "rot0", "grip", "pk", "yaw0", "pad", "k" },
new string[] { "paw", "arm", "side", "ws", "off", "offN", "rot", "rot0", "yaw0", "pad", "k" },
new string[] { "paw", "arm", "side", "off", "rot0", "yaw0" },
new string[] { "paw", "arm", "side", "off", "rot0", "yaw0" },
new string[] { "cls", "style" },
new string[] { "x" },
new string[] { "phase", "pts", "rally", "best", "b", "px", "off", "offO", "hand", "handO", "u", "uO", "ox" },
new string[] { "armL" },
new string[] { "title", "sub", "delay" },
new string[] { "tilt", "smile" },
new string[] { "tilt" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc1068 = _mc;
IC[] _ic25 = _ic;
V YG_16 = default;
V S_17 = default;
V D_18 = default;
V cl_19 = default;
V lerp_20 = default;
V r2_21 = default;
V track_22 = default;
V SFX_23 = default;
V ICON_24 = default;
YG_16 = GetC(GV("window", ref _ic25[0]), "YardGames", ref _ic25[1]);
if (((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic25[2])))) || !(Truthy(GetC(YG_16, "cam", ref _ic25[3]))))) {
return Call(GV("setTimeout", ref _ic25[4]), V.Undef, go_8, ((V)(30D)));
}
{ V _t26 = YG_16;
if (_t26.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t26));
{ V _t27 = Get(_t26, "S");
S_17 = _t27; }
{ V _t28 = Get(_t26, "D");
D_18 = _t28; }
{ V _t29 = Get(_t26, "cl");
cl_19 = _t29; }
{ V _t30 = Get(_t26, "lerp");
lerp_20 = _t30; }
{ V _t31 = Get(_t26, "r2");
r2_21 = _t31; }
{ V _t32 = Get(_t26, "track");
track_22 = _t32; }
{ V _t33 = Get(_t26, "SFX");
SFX_23 = _t33; } }
ICON_24 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#9fdc6e\"/><path d=\"M22 70L38 22H82L98 70Z\" fill=\"#2f6fc0\"/><path d=\"M22 70H98V75H22Z\" fill=\"#245a9e\"/>", "<path d=\"M60 22V70M24 64L96 64M37 25H83\" stroke=\"#fff\" stroke-width=\"1.6\" opacity=\"0.9\"/><path d=\"M29 47H91\" stroke=\"#e9eef5\" stroke-width=\"5\"/><path d=\"M29 44H91\" stroke=\"#3a3a44\" stroke-width=\"1\"/>", "<circle cx=\"40\" cy=\"62\" r=\"7\" fill=\"#e8483c\"/><rect x=\"38.5\" y=\"67\" width=\"3\" height=\"7\" rx=\"1.5\" fill=\"#8a5a34\"/><circle cx=\"80\" cy=\"28\" r=\"4.6\" fill=\"#3a3a44\"/><circle cx=\"66\" cy=\"38\" r=\"2.4\" fill=\"#fff\"/></svg>")));
InvokeC(YG_16, "add", ref _mc1068[107], NewObj(11).Put("id", ((V)("pong"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Ping-Pong"))).Put("item", ((V)("Ping-Pong Table"))).Put("color", ((V)("#2f9e6f"))).Put("icon", ICON_24).Put("stars", Arr(((V)(100D)), ((V)(160D)), ((V)(220D)))).Put("coinK", ((V)(0.25))).Put("hint", ((V)("Slide left and right to move \u00b7 first to 7"))).Put("how", Arr(((V)("Slide your finger left and right: your creature runs to the ball and swings by itself.")), ((V)("Hit it on the paddle's edge (or while running) to angle your shot.")), ((V)("First to 7 wins. Long rallies score extra!")))).Put("make", Fn((V _self34, int _argc35, V ctx_41, V _a38, V _a39, V _a40, V[] _rest36) => {
MC[] _mc542 = _mc;
IC[] _ic543 = _ic;
V bg_42 = default;
V fg_43 = default;
V W_44 = default;
V H_45 = default;
V P_46 = default;
double G_47 = 0;
double TW_48 = 0;
double Z0_49 = 0;
double Z1_50 = 0;
double ZN_51 = 0;
double TY_52 = 0;
double NH_53 = 0;
double BR_54 = 0;
double ZP_55 = 0;
double ZO_56 = 0;
double GZ_57 = 0;
V SM_58 = default;
V eo_59 = default;
V stage_60 = default;
double PAN0_61 = 0;
double PANK_62 = 0;
V KP_63 = default;
double PXM_64 = 0;
double RB_65 = 0;
double RP_66 = 0;
double ASSIST_67 = 0;
double OXM_68 = 0;
double XCM_69 = 0;
V KO_70 = default;
double SWT_71 = 0;
double PTB_72 = 0;
double PTE_73 = 0;
V CRY_74 = default;
V fingerToPx_75 = default;
V svgL_76 = default;
V scene_77 = default;
V oppL_78 = default;
V tbl_79 = default;
V quad_80 = default;
V line_81 = default;
V drawScene_82 = default;
V ballFarSh_83 = default;
V ballFar_84 = default;
V netG_85 = default;
V ballNear_86 = default;
V ballBack_87 = default;
V ballSh_88 = default;
V ball_89 = default;
V trail_90 = default;
V PADDLE_91 = default;
V ok_92 = default;
V okName_93 = default;
V opp_94 = default;
V me_95 = default;
double MESZ_96 = 0;
double OPSZ_97 = 0;
V ME_98 = default;
V OP_99 = default;
double MEFX_100 = 0;
V MEL_101 = default;
V OPL_102 = default;
V meU_103 = default;
double meUT_104 = 0;
V opU_105 = default;
double opUT_106 = 0;
V wMe_107 = default;
V wOp_108 = default;
V rMe_109 = default;
V rOp_110 = default;
double opSide_111 = 0;
V ptWin_112 = default;
double ptIdle_113 = 0;
V dMe_114 = default;
V dOp_115 = default;
V faceMe_116 = default;
V faceOp_117 = default;
V ptDone_118 = default;
V stillNow_119 = default;
V reactF_120 = default;
V hopY_121 = default;
V reachMe_122 = default;
V learn_123 = default;
V scoreTx_124 = default;
V myHitAt_125 = default;
double px_126 = 0;
V pxT_127 = default;
double pv_128 = 0;
V ox_129 = default;
V oxT_130 = default;
double ov_131 = 0;
V b_132 = default;
V pts_133 = default;
double rally_134 = 0;
double best_135 = 0;
V serve_136 = default;
double serveN_137 = 0;
JsStrBuf phase_138 = null;
V ph0_139 = default;
V tNow_140 = default;
V swingP_141 = default;
V swingO_142 = default;
V lastHit_143 = default;
V skill_144 = default;
V trailPts_145 = default;
double dustAt_146 = 0;
double pvPrev_147 = 0;
V say_148 = default;
V newBall_149 = default;
V send_150 = default;
V hitByMe_151 = default;
V hitByOpp_152 = default;
V point_153 = default;
V swingPose_154 = default;
V poseCreature_155 = default;
V api_156 = default;
if (_self34.IsNullish) _self34 = GlobalV;
drawScene_82 = Fn((V _self157, int _argc158, V sv_164, V _a161, V _a162, V _a163, V[] _rest159) => {
MC[] _mc210 = _mc;
IC[] _ic179 = _ic;
V k0_165 = default;
V gp_166 = default;
double FT_167 = 0;
V far_168 = default;
V tree_169 = default;
if (_self157.IsNullish) _self157 = GlobalV;
k0_165 = CallT(P_46, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_57))).Get(2);
gp_166 = Fn((V _arrowThis178, int _argc170, V x_176, V z_177, V _a174, V _a175, V[] _rest171) => {
return Call(P_46, V.Undef, x_176, ((V)(0D)), z_177);
}, 2, "", true);
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_164), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"ppSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62b4f0\"/><stop offset=\"0.7\" stop-color=\"#aedcfa\"/><stop offset=\"1\" stop-color=\"#e2f4ff\"/></linearGradient>").S("<radialGradient id=\"ppSunG\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"ppLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8fcf62\"/><stop offset=\"1\" stop-color=\"#4f9a3c\"/></linearGradient>").S("<linearGradient id=\"ppFence\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c98f58\"/><stop offset=\"1\" stop-color=\"#a8703e\"/></linearGradient>").S("<linearGradient id=\"ppStone\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#d8d0c2\"/><stop offset=\"1\" stop-color=\"#bdb3a2\"/></linearGradient>").S("<radialGradient id=\"ppSun\" cx=\"88%\" cy=\"6%\" r=\"90%\"><stop offset=\"0\" stop-color=\"#fff4c8\" stop-opacity=\"0.4\"/><stop offset=\"1\" stop-color=\"#fff4c8\" stop-opacity=\"0\"/></radialGradient>").S("<filter id=\"ppGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.7\" numOctaves=\"3\" seed=\"8\"/><feColorMatrix values=\"0 0 0 0 0.3  0 0 0 0 0.28  0 0 0 0 0.25  0 0 0 0.5 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").End())), ref _ic179[5]);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[0], _ln[0], ((V)((-160D))), ((V)((-20D))), Add(W_44, ((V)(320D))), ((V)(380D)), ((V)("url(#ppSky)"))), sv_164);
FT_167 = (ToNum(CallT(P_46, V.Undef, ((V)(0D)), ((V)(1.45)), ((V)(GZ_57))).Get(1)) - 142D);
far_168 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)(FT_167)))).S(")").End()))), sv_164);
InvokeC(Arr(Arr(((V)(40D)), ((V)(96D)), ((V)(0.7))), Arr(((V)(210D)), ((V)(70D)), ((V)(0.55))), Arr(((V)(430D)), ((V)(104D)), ((V)(0.6))), Arr(((V)((-90D))), ((V)(70D)), ((V)(0.5))), Arr(((V)(620D)), ((V)(80D)), ((V)(0.6))), Arr(((V)(760D)), ((V)(60D)), ((V)(0.5)))), "forEach", ref _mc210[1], Fn((V _arrowThis193, int _argc180, V _a182, V _a183, V _a184, V _a185, V[] _rest181) => {
MC[] _mc209 = _mc;
V g_194 = default;
V x_188 = default;
V y_190 = default;
V k_192 = default;
{ V _t186 = ListOf(_a182);
{ V _t187 = GetIdx(_t186, 0D);
x_188 = _t187; }
{ V _t189 = GetIdx(_t186, 1D);
y_190 = _t189; }
{ V _t191 = GetIdx(_t186, 2D);
k_192 = _t191; }
}
g_194 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[2], _ln[2], ((V)(JsStrBuf.Begin().S("translate(").V(x_188).S(" ").V(y_190).S(") scale(").V(k_192).S(")").End())), ((V)(0.92))), sv_164);
InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "forEach", ref _mc209[0], Fn((V _arrowThis208, int _argc195, V _a197, V _a198, V _a199, V _a200, V[] _rest196) => {
V a_203 = default;
V b2_205 = default;
V r_207 = default;
{ V _t201 = ListOf(_a197);
{ V _t202 = GetIdx(_t201, 0D);
a_203 = _t202; }
{ V _t204 = GetIdx(_t201, 1D);
b2_205 = _t204; }
{ V _t206 = GetIdx(_t201, 2D);
r_207 = _t206; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[3], _ln[3], a_203, b2_205, r_207, ((V)("#ffffff"))), g_194);
}, 1, "", true));
return default;
}, 1, "", true));
{
JsStrBuf d_211 = null;
d_211 = JsStrBuf.Local("M-160 150");
{
double x_212 = 0;
x_212 = (-160D);
while (true) {
if (!(Le(((V)(x_212)), Add(W_44, ((V)(160D)))))) break;
d_211.S("Q").N((x_212 + 7D)).S(" ").N((122D - (((x_212 * 37D) + 999D) % 21D))).S(" ").N((x_212 + 14D)).S(" ").N((134D - (((x_212 * 53D) + 999D) % 11D)));
x_212 = (x_212 + 14D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[4], _ln[4], ((V)(string.Concat(d_211.Str, "V190H-160Z"))), ((V)("#8fbf9a")), ((V)(0.8))), far_168);
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[5], _ln[5], ((V)("M-40 128L-6 104L28 128V170H-40Z")), ((V)("#c9a596")), ((V)(0.8))), far_168);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[6], _ln[6], ((V)("M370 124L404 100L438 124V170H370Z")), ((V)("#c9a596")), ((V)(0.8))), far_168);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], ((V)("M600 126L640 98L680 126V170H600Z")), ((V)("#c9a596")), ((V)(0.8))), far_168);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[8], _ln[8], ((V)("M760 128L792 106L824 128V170H760Z")), ((V)("#c9a596")), ((V)(0.75))), far_168);
tree_169 = Fn((V _arrowThis226, int _argc214, V x_220, V z_221, V h_222, V r_223, V[] _rest215) => {
MC[] _mc245 = _mc;
Tup a_227 = default;
V k_228 = default;
V c1_224 = default;
V c2_225 = default;
c1_224 = (_argc214 > 4 ? _rest215[0] : V.Undef);
c2_225 = (_argc214 > 5 ? _rest215[1] : V.Undef);
a_227 = CallT(gp_166, V.Undef, x_220, z_221);
k_228 = a_227.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[9], _ln[9], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_227.Get(0)) - (0.12 * ToNum(k_228))))))).S(" ").V(Call(r2_21, V.Undef, a_227.Get(1))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_227.Get(0)) - (0.07 * ToNum(k_228))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_227.Get(1)) - (ToNum(h_222) * ToNum(k_228))))))).S("L").V(Call(r2_21, V.Undef, Add(a_227.Get(0), ((V)((0.07 * ToNum(k_228))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_227.Get(1)) - (ToNum(h_222) * ToNum(k_228))))))).S("L").V(Call(r2_21, V.Undef, Add(a_227.Get(0), ((V)((0.12 * ToNum(k_228))))))).S(" ").V(Call(r2_21, V.Undef, a_227.Get(1))).S("Z").End())), ((V)("#7a5034"))), sv_164);
InvokeC(Arr(Arr(((V)((-0.7))), ((V)(((-ToNum(h_222)) - 0.1))), ((V)((ToNum(r_223) * 0.8))), c1_224), Arr(((V)(0.65)), ((V)((-ToNum(h_222)))), ((V)((ToNum(r_223) * 0.85))), c1_224), Arr(((V)(0D)), ((V)(((-ToNum(h_222)) - 0.7))), r_223, c2_225), Arr(((V)((-0.35))), ((V)(((-ToNum(h_222)) - 1.1))), ((V)((ToNum(r_223) * 0.7))), c2_225), Arr(((V)(0.4)), ((V)(((-ToNum(h_222)) - 1D))), ((V)((ToNum(r_223) * 0.66))), c2_225), Arr(((V)(0.05)), ((V)(((-ToNum(h_222)) - 0.3))), ((V)((ToNum(r_223) * 0.8))), c2_225)), "forEach", ref _mc245[2], Fn((V _arrowThis244, int _argc229, V _a231, V _a232, V _a233, V _a234, V[] _rest230) => {
V dx_237 = default;
V dy_239 = default;
V rr_241 = default;
V c_243 = default;
{ V _t235 = ListOf(_a231);
{ V _t236 = GetIdx(_t235, 0D);
dx_237 = _t236; }
{ V _t238 = GetIdx(_t235, 1D);
dy_239 = _t238; }
{ V _t240 = GetIdx(_t235, 2D);
rr_241 = _t240; }
{ V _t242 = GetIdx(_t235, 3D);
c_243 = _t242; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[10], _ln[10], Call(r2_21, V.Undef, Add(a_227.Get(0), ((V)((ToNum(dx_237) * ToNum(k_228)))))), Call(r2_21, V.Undef, Add(a_227.Get(1), ((V)((ToNum(dy_239) * ToNum(k_228)))))), Call(r2_21, V.Undef, ((V)((ToNum(rr_241) * ToNum(k_228))))), c_243), sv_164);
}, 1, "", true));
return default;
}, 6, "", true);
Call(tree_169, V.Undef, ((V)((-2.6))), ((V)((GZ_57 + 1.2))), ((V)(2.2)), ((V)(1D)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_169, V.Undef, ((V)(0.6)), ((V)((GZ_57 + 1.6))), ((V)(2.6)), ((V)(1.1)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_169, V.Undef, ((V)(3.4)), ((V)((GZ_57 + 1D))), ((V)(2D)), ((V)(0.95)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_169, V.Undef, ((V)((-4.8))), ((V)((GZ_57 + 1.4))), ((V)(2.4)), ((V)(1D)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_169, V.Undef, ((V)(5.6)), ((V)((GZ_57 + 1.4))), ((V)(2.3)), ((V)(1D)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_169, V.Undef, ((V)((-7.6))), ((V)((GZ_57 + 1.1))), ((V)(2.1)), ((V)(1D)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_169, V.Undef, ((V)(8.2)), ((V)((GZ_57 + 1.2))), ((V)(2.4)), ((V)(1.05)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(quad_80, V.Undef, Arr(Arr(((V)((-12D))), ((V)(0D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)(0D)), ((V)(GZ_57))), Arr(((V)((-12D))), ((V)(0D)), ((V)(GZ_57)))), Lit(ref _sh[11], _ln[11], ((V)("url(#ppLawn)"))), sv_164);
{
double i_246 = 0;
i_246 = (-12D);
while (true) {
if (!((i_246 <= 12D))) break;
double x0_248 = 0;
x0_248 = (i_246 * 0.8);
Call(quad_80, V.Undef, Arr(Arr(((V)(x0_248)), ((V)(0D)), ((V)((-0.8)))), Arr(((V)((x0_248 + 0.4))), ((V)(0D)), ((V)((-0.8)))), Arr(((V)((x0_248 + 0.4))), ((V)(0D)), ((V)(GZ_57))), Arr(((V)(x0_248)), ((V)(0D)), ((V)(GZ_57)))), Lit(ref _sh[12], _ln[12], ((V)("#ffffff")), ((V)(0.06))), sv_164);
i_246++;
}
}
Call(quad_80, V.Undef, Arr(Arr(((V)((-10D))), ((V)(0D)), ((V)(GZ_57))), Arr(((V)(10D)), ((V)(0D)), ((V)(GZ_57))), Arr(((V)(10D)), ((V)(1.45)), ((V)(GZ_57))), Arr(((V)((-10D))), ((V)(1.45)), ((V)(GZ_57)))), Lit(ref _sh[13], _ln[13], ((V)("url(#ppFence)"))), sv_164);
{
V g_249 = default;
g_249 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[14], _ln[14], ((V)("#8a5a30")), ((V)(0.9)), ((V)(0.7))), sv_164);
{
double x_250 = 0;
x_250 = (-10D);
while (true) {
if (!((x_250 <= 10D))) break;
Call(line_81, V.Undef, Arr(Arr(((V)(x_250)), ((V)(0D)), ((V)(GZ_57))), Arr(((V)(x_250)), ((V)(1.45)), ((V)(GZ_57)))), NewObj(0).V, g_249);
x_250 = (x_250 + 0.16);
}
}
}
InvokeC(Arr(((V)(0.25)), ((V)(1.2))), "forEach", ref _mc210[3], Fn((V _arrowThis259, int _argc252, V y_258, V _a255, V _a256, V _a257, V[] _rest253) => {
return Call(quad_80, V.Undef, Arr(Arr(((V)((-10D))), y_258, ((V)((GZ_57 - 0.02)))), Arr(((V)(10D)), y_258, ((V)((GZ_57 - 0.02)))), Arr(((V)(10D)), Add(y_258, ((V)(0.09))), ((V)((GZ_57 - 0.02)))), Arr(((V)((-10D))), Add(y_258, ((V)(0.09))), ((V)((GZ_57 - 0.02))))), Lit(ref _sh[15], _ln[15], ((V)("#9a6436"))), sv_164);
}, 1, "", true));
{
double x_260 = 0;
x_260 = (-9.8);
while (true) {
if (!((x_260 <= 10D))) break;
Call(quad_80, V.Undef, Arr(Arr(((V)((x_260 - 0.05))), ((V)(0D)), ((V)((GZ_57 - 0.03)))), Arr(((V)((x_260 + 0.05))), ((V)(0D)), ((V)((GZ_57 - 0.03)))), Arr(((V)((x_260 + 0.05))), ((V)(1.52)), ((V)((GZ_57 - 0.03)))), Arr(((V)((x_260 - 0.05))), ((V)(1.52)), ((V)((GZ_57 - 0.03))))), Lit(ref _sh[16], _ln[16], ((V)("#8a5a30"))), sv_164);
x_260 = (x_260 + 1.8);
}
}
Call(quad_80, V.Undef, Arr(Arr(((V)((-10D))), ((V)(0D)), ((V)((GZ_57 - 0.02)))), Arr(((V)(10D)), ((V)(0D)), ((V)((GZ_57 - 0.02)))), Arr(((V)(10D)), ((V)(0D)), ((V)((GZ_57 - 0.5)))), Arr(((V)((-10D))), ((V)(0D)), ((V)((GZ_57 - 0.5))))), Lit(ref _sh[17], _ln[17], ((V)("#7a5a3a"))), sv_164);
{
double sd_262 = 0;
V rnd_263 = default;
sd_262 = 5D;
rnd_263 = Fn((V _arrowThis270, int _argc264, V _a266, V _a267, V _a268, V _a269, V[] _rest265) => {
return ((V)(((sd_262 = (((sd_262 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_271 = 0;
i_271 = 0D;
while (true) {
if (!((i_271 < 110D))) break;
double x_273 = 0;
double z_274 = 0;
Tup a_275 = default;
V k_276 = default;
double h_277 = 0;
x_273 = ((-9.6) + (ToNum(Call(rnd_263, V.Undef)) * 19.2));
z_274 = ((GZ_57 - 0.08) - (ToNum(Call(rnd_263, V.Undef)) * 0.36));
a_275 = CallT(gp_166, V.Undef, ((V)(x_273)), ((V)(z_274)));
k_276 = a_275.Get(2);
h_277 = ((0.18 + (ToNum(Call(rnd_263, V.Undef)) * 0.22)) * ToNum(k_276));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[18], _ln[18], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_275.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_275.Get(1))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.03) * ToNum(k_276)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-h_277) * 0.6))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.01 * ToNum(k_276)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-h_277))))).End())), ((V)("#3f8a34")), ((V)(1.2)), ((V)("none"))), sv_164);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[19], _ln[19], Call(r2_21, V.Undef, Add(a_275.Get(0), ((V)((0.01 * ToNum(k_276)))))), Call(r2_21, V.Undef, ((V)((ToNum(a_275.Get(1)) - h_277)))), Call(r2_21, V.Undef, ((V)(((0.05 * ToNum(k_276)) + 0.6)))), GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#c9a0ff")), ((V)("#ff9a4a"))), (i_271 % 5D))), sv_164);
i_271++;
}
}
}
{
Tup a_278 = default;
V k_279 = default;
V X_280 = default;
V Y_281 = default;
a_278 = CallT(gp_166, V.Undef, ((V)((-3.4))), ((V)((GZ_57 - 0.9))));
k_279 = a_278.Get(2);
X_280 = Fn((V _arrowThis289, int _argc282, V v_288, V _a285, V _a286, V _a287, V[] _rest283) => {
return Call(r2_21, V.Undef, Add(a_278.Get(0), ((V)((ToNum(v_288) * ToNum(k_279))))));
}, 1, "", true);
Y_281 = Fn((V _arrowThis297, int _argc290, V v_296, V _a293, V _a294, V _a295, V[] _rest291) => {
return Call(r2_21, V.Undef, ((V)((ToNum(a_278.Get(1)) - (ToNum(v_296) * ToNum(k_279))))));
}, 1, "", true);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[20], _ln[20], ((V)(JsStrBuf.Begin().S("M").V(Call(X_280, V.Undef, ((V)((-0.8))))).S(" ").V(Call(Y_281, V.Undef, ((V)(0D)))).S("V").V(Call(Y_281, V.Undef, ((V)(1.7)))).S("H").V(Call(X_280, V.Undef, ((V)(0.8)))).S("V").V(Call(Y_281, V.Undef, ((V)(0D)))).S("Z").End())), ((V)("#b9d0e6"))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[21], _ln[21], ((V)(JsStrBuf.Begin().S("M").V(Call(X_280, V.Undef, ((V)((-0.95))))).S(" ").V(Call(Y_281, V.Undef, ((V)(1.65)))).S("L").V(Call(X_280, V.Undef, ((V)(0D)))).S(" ").V(Call(Y_281, V.Undef, ((V)(2.35)))).S("L").V(Call(X_280, V.Undef, ((V)(0.95)))).S(" ").V(Call(Y_281, V.Undef, ((V)(1.65)))).S("Z").End())), ((V)("#b8604a"))), sv_164);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[22], _ln[22], Call(X_280, V.Undef, ((V)((-0.32)))), Call(Y_281, V.Undef, ((V)(1.35))), Call(r2_21, V.Undef, ((V)((0.64 * ToNum(k_279))))), Call(r2_21, V.Undef, ((V)((1.35 * ToNum(k_279))))), ((V)("#8faecb")), ((V)("#ffffff")), ((V)(1.2))), sv_164);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[23], _ln[23], Call(X_280, V.Undef, ((V)(0.22))), Call(Y_281, V.Undef, ((V)(0.7))), ((V)(1.3)), ((V)("#e6c060"))), sv_164);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[24], _ln[24], Call(X_280, V.Undef, ((V)((-0.68)))), Call(Y_281, V.Undef, ((V)(1.35))), Call(r2_21, V.Undef, ((V)((0.26 * ToNum(k_279))))), Call(r2_21, V.Undef, ((V)((0.3 * ToNum(k_279))))), ((V)("#3f6a88")), ((V)("#ffffff")), ((V)(1D))), sv_164);
}
{
Tup a_298 = default;
V k_299 = default;
a_298 = CallT(gp_166, V.Undef, ((V)((-1.9))), ((V)((GZ_57 - 0.7))));
k_299 = a_298.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[25], _ln[25], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_298.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_298.Get(1))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_298.Get(1)) - (1.7 * ToNum(k_299))))))).End())), ((V)("#7a5034")), Call(r2_21, V.Undef, ((V)((0.06 * ToNum(k_299)))))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[26], _ln[26], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_298.Get(0)) - (0.2 * ToNum(k_299))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_298.Get(1)) - (1.6 * ToNum(k_299))))))).S("H").V(Call(r2_21, V.Undef, Add(a_298.Get(0), ((V)((0.2 * ToNum(k_299))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_298.Get(1)) - (1.95 * ToNum(k_299))))))).S("L").V(Call(r2_21, V.Undef, a_298.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_298.Get(1)) - (2.15 * ToNum(k_299))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_298.Get(0)) - (0.2 * ToNum(k_299))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_298.Get(1)) - (1.95 * ToNum(k_299))))))).S("Z").End())), ((V)("#e8956a"))), sv_164);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[27], _ln[27], Call(r2_21, V.Undef, a_298.Get(0)), Call(r2_21, V.Undef, ((V)((ToNum(a_298.Get(1)) - (1.82 * ToNum(k_299)))))), Call(r2_21, V.Undef, ((V)((0.05 * ToNum(k_299))))), ((V)("#3a2a20"))), sv_164);
}
{
Tup a_300 = default;
V k_301 = default;
a_300 = CallT(gp_166, V.Undef, ((V)(2.6)), ((V)((GZ_57 - 1D))));
k_301 = a_300.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[28], _ln[28], Call(r2_21, V.Undef, ((V)((ToNum(a_300.Get(0)) - (0.3 * ToNum(k_301)))))), Call(r2_21, V.Undef, a_300.Get(1)), Call(r2_21, V.Undef, ((V)((1D * ToNum(k_301))))), Call(r2_21, V.Undef, ((V)((0.2 * ToNum(k_301))))), ((V)("#2a4a20")), ((V)(0.22))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[29], _ln[29], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_300.Get(0)) - (0.14 * ToNum(k_301))))))).S(" ").V(Call(r2_21, V.Undef, a_300.Get(1))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_300.Get(0)) - (0.08 * ToNum(k_301))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_300.Get(1)) - (2.2 * ToNum(k_301))))))).S("L").V(Call(r2_21, V.Undef, Add(a_300.Get(0), ((V)((0.08 * ToNum(k_301))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_300.Get(1)) - (2.2 * ToNum(k_301))))))).S("L").V(Call(r2_21, V.Undef, Add(a_300.Get(0), ((V)((0.14 * ToNum(k_301))))))).S(" ").V(Call(r2_21, V.Undef, a_300.Get(1))).S("Z").End())), ((V)("#7a5034"))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_300.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_300.Get(1)) - (1.9 * ToNum(k_301))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_300.Get(0)) - (0.9 * ToNum(k_301))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_300.Get(1)) - (2D * ToNum(k_301))))))).End())), ((V)("#7a5034")), Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_301)))))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[31], _ln[31], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_300.Get(0)) - (0.7 * ToNum(k_301))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_300.Get(1)) - (1.98 * ToNum(k_301))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_300.Get(1)) - (0.75 * ToNum(k_301))))))).End())), ((V)("#5a5a5a")), ((V)(1D))), sv_164);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[32], _ln[32], Call(r2_21, V.Undef, ((V)((ToNum(a_300.Get(0)) - (0.7 * ToNum(k_301)))))), Call(r2_21, V.Undef, ((V)((ToNum(a_300.Get(1)) - (0.6 * ToNum(k_301)))))), Call(r2_21, V.Undef, ((V)((0.22 * ToNum(k_301))))), Call(r2_21, V.Undef, ((V)((0.16 * ToNum(k_301))))), ((V)("none")), ((V)("#2a2a32")), Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_301)))))), sv_164);
InvokeC(Arr(Arr(((V)((-0.6))), ((V)((-2.5))), ((V)(0.8)), ((V)("#4f9a3e"))), Arr(((V)(0.55)), ((V)((-2.4))), ((V)(0.75)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-3D))), ((V)(0.9)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.5))), ((V)(0.6)), ((V)("#66b456"))), Arr(((V)(0.4)), ((V)((-3.4))), ((V)(0.55)), ((V)("#66b456")))), "forEach", ref _mc210[4], Fn((V _arrowThis317, int _argc302, V _a304, V _a305, V _a306, V _a307, V[] _rest303) => {
V dx_310 = default;
V dy_312 = default;
V r_314 = default;
V c_316 = default;
{ V _t308 = ListOf(_a304);
{ V _t309 = GetIdx(_t308, 0D);
dx_310 = _t309; }
{ V _t311 = GetIdx(_t308, 1D);
dy_312 = _t311; }
{ V _t313 = GetIdx(_t308, 2D);
r_314 = _t313; }
{ V _t315 = GetIdx(_t308, 3D);
c_316 = _t315; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[33], _ln[33], Call(r2_21, V.Undef, Add(a_300.Get(0), ((V)((ToNum(dx_310) * ToNum(k_301)))))), Call(r2_21, V.Undef, Add(a_300.Get(1), ((V)((ToNum(dy_312) * ToNum(k_301)))))), Call(r2_21, V.Undef, ((V)((ToNum(r_314) * ToNum(k_301))))), c_316), sv_164);
}, 1, "", true));
}
{
double sd_318 = 0;
V rnd_319 = default;
sd_318 = 9D;
rnd_319 = Fn((V _arrowThis326, int _argc320, V _a322, V _a323, V _a324, V _a325, V[] _rest321) => {
return ((V)(((sd_318 = (((sd_318 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_327 = 0;
i_327 = 0D;
while (true) {
if (!((i_327 < 150D))) break;
double x_329 = 0;
double z_330 = 0;
Tup a_331 = default;
double k_332 = 0;
x_329 = ((-6.5) + (ToNum(Call(rnd_319, V.Undef)) * 13D));
z_330 = ((-0.6) + (ToNum(Call(rnd_319, V.Undef)) * (GZ_57 - 1D)));
a_331 = CallT(gp_166, V.Undef, ((V)(x_329)), ((V)(z_330)));
k_332 = (ToNum(a_331.Get(2)) / 100D);
if ((((System.Math.Abs(x_329) < 1.45) && (z_330 > (-0.05))) && (z_330 < 3.75))) {
goto _cont328;
}
if (NumTruthy((i_327 % 6D))) {
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[34], _ln[34], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_331.Get(0)) - (3D * k_332)))))).S(" ").V(Call(r2_21, V.Undef, a_331.Get(1))).S("q").V(Call(r2_21, V.Undef, ((V)(k_332)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-6D) * k_332))))).S(" ").V(Call(r2_21, V.Undef, ((V)((2D * k_332))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-8D) * k_332))))).S("q").V(Call(r2_21, V.Undef, ((V)((0.5 * k_332))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_332))))).S(" ").V(Call(r2_21, V.Undef, ((V)((1.6 * k_332))))).S(" ").V(Call(r2_21, V.Undef, ((V)((8D * k_332))))).S("q").V(Call(r2_21, V.Undef, ((V)(k_332)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-5D) * k_332))))).S(" ").V(Call(r2_21, V.Undef, ((V)((3D * k_332))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-7D) * k_332))))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.6) * k_332))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_332))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.4 * k_332))))).S(" ").V(Call(r2_21, V.Undef, ((V)((7D * k_332))))).S("Z").End())), ((V)("#3f8a34")), ((V)(0.6))), sv_164);
} else {
{
double j_333 = 0;
j_333 = 0D;
while (true) {
if (!((j_333 < 5D))) break;
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[35], _ln[35], Call(r2_21, V.Undef, Add(a_331.Get(0), ((V)(((FdLibm.Cos((j_333 * 1.2566)) * 2.4) * k_332))))), Call(r2_21, V.Undef, Add(a_331.Get(1), ((V)(((FdLibm.Sin((j_333 * 1.2566)) * 1.4) * k_332))))), Call(r2_21, V.Undef, ((V)((1.8 * k_332)))), ((V)("#ffffff"))), sv_164);
j_333++;
}
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[36], _ln[36], Call(r2_21, V.Undef, a_331.Get(0)), Call(r2_21, V.Undef, a_331.Get(1)), Call(r2_21, V.Undef, ((V)((1.2 * k_332)))), ((V)("#ffc93a"))), sv_164);
}
_cont328: ;
i_327++;
}
}
}
Call(quad_80, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0.001)), ((V)(3.75)))), Lit(ref _sh[37], _ln[37], ((V)("url(#ppStone)"))), sv_164);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[38], _ln[38], ((V)((-160D))), ((V)(150D)), Add(W_44, ((V)(320D))), ((V)((ToNum(H_45) - 150D))), ((V)("#ffffff")), ((V)("url(#ppGrain)")), ((V)("url(#ppPatioC)")), ((V)(0.8))), sv_164);
{
V cp_335 = default;
cp_335 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[39], _ln[39], ((V)("ppPatioC"))), InvokeC(sv_164, "querySelector", ref _mc210[5], ((V)("defs"))));
Call(quad_80, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0D)), ((V)(3.75)))), NewObj(0).V, cp_335);
}
{
V g_336 = default;
g_336 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[40], _ln[40], ((V)("#9c917f")), ((V)(1.1)), ((V)(0.85))), sv_164);
{
double z_337 = 0;
double r_338 = 0;
z_337 = (-0.05);
r_338 = 0D;
while (true) {
if (!((z_337 < 3.75))) break;
Call(line_81, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.002)), ((V)(z_337))), Arr(((V)(1.45)), ((V)(0.002)), ((V)(z_337)))), NewObj(0).V, g_336);
{
double x_340 = 0;
x_340 = ((-1.45) + (NumTruthy((r_338 % 2D)) ? 0.3 : 0D));
while (true) {
if (!((x_340 < 1.45))) break;
Call(line_81, V.Undef, Arr(Arr(((V)(x_340)), ((V)(0.002)), ((V)(z_337))), Arr(((V)(x_340)), ((V)(0.002)), ((V)(Min(3.75, (z_337 + 0.42)))))), NewObj(0).V, g_336);
x_340 = (x_340 + 0.6);
}
}
z_337 = (z_337 + 0.42);
r_338++;
}
}
}
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(0.5))), Arr(((V)(0.9)), ((V)(2.9))), Arr(((V)((-0.3))), ((V)(3.4))), Arr(((V)(1.25)), ((V)(1.2)))), "forEach", ref _mc210[6], Fn((V _arrowThis353, int _argc342, V _a344, V _a345, V _a346, V _a347, V[] _rest343) => {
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
a_354 = CallT(gp_166, V.Undef, x_350, z_352);
k_355 = a_354.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[41], _ln[41], Call(r2_21, V.Undef, a_354.Get(0)), Call(r2_21, V.Undef, a_354.Get(1)), Call(r2_21, V.Undef, ((V)((0.12 * ToNum(k_355))))), Call(r2_21, V.Undef, ((V)((0.03 * ToNum(k_355))))), ((V)("#6f9a4a")), ((V)(0.5))), sv_164);
return default;
}, 1, "", true));
Call(quad_80, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.02)))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.02))))), Lit(ref _sh[42], _ln[42], ((V)("#a89e8c"))), sv_164);
Call(quad_80, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.8))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.8)))), Lit(ref _sh[43], _ln[43], ((V)("#a89e8c"))), sv_164);
Call(quad_80, V.Undef, Arr(Arr(((V)(((-TW_48) + 0D))), ((V)(0.004)), ((V)((Z0_49 + 0.35)))), Arr(((V)((TW_48 + 0.25))), ((V)(0.004)), ((V)((Z0_49 + 0.35)))), Arr(((V)((TW_48 + 0.45))), ((V)(0.004)), ((V)((Z1_50 - 0.1)))), Arr(((V)(((-TW_48) + 0.2))), ((V)(0.004)), ((V)((Z1_50 - 0.1))))), Lit(ref _sh[44], _ln[44], ((V)("#2a2018")), ((V)(0.22))), sv_164);
InvokeC(Arr(Arr(((V)((-1.3))), ((V)(3.55))), Arr(((V)(1.3)), ((V)(3.55)))), "forEach", ref _mc210[9], Fn((V _arrowThis367, int _argc356, V _a358, V _a359, V _a360, V _a361, V[] _rest357) => {
MC[] _mc385 = _mc;
Tup a_368 = default;
V k_369 = default;
V x_364 = default;
V z_366 = default;
{ V _t362 = ListOf(_a358);
{ V _t363 = GetIdx(_t362, 0D);
x_364 = _t363; }
{ V _t365 = GetIdx(_t362, 1D);
z_366 = _t365; }
}
a_368 = CallT(gp_166, V.Undef, x_364, z_366);
k_369 = a_368.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[45], _ln[45], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_368.Get(0)) - (0.17 * ToNum(k_369))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_368.Get(1)) - (0.36 * ToNum(k_369))))))).S("H").V(Call(r2_21, V.Undef, Add(a_368.Get(0), ((V)((0.17 * ToNum(k_369))))))).S("L").V(Call(r2_21, V.Undef, Add(a_368.Get(0), ((V)((0.13 * ToNum(k_369))))))).S(" ").V(Call(r2_21, V.Undef, a_368.Get(1))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(a_368.Get(0)) - (0.13 * ToNum(k_369))))))).S("Z").End())), ((V)("#c96a44"))), sv_164);
InvokeC(Arr(Arr(((V)((-0.12))), ((V)((-0.5))), ((V)(0.14))), Arr(((V)(0.1)), ((V)((-0.54))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.66))), ((V)(0.15))), Arr(((V)((-0.04))), ((V)((-0.4))), ((V)(0.12)))), "forEach", ref _mc385[7], Fn((V _arrowThis384, int _argc370, V _a372, V i_376, V _a374, V _a375, V[] _rest371) => {
V dx_379 = default;
V dy_381 = default;
V r_383 = default;
{ V _t377 = ListOf(_a372);
{ V _t378 = GetIdx(_t377, 0D);
dx_379 = _t378; }
{ V _t380 = GetIdx(_t377, 1D);
dy_381 = _t380; }
{ V _t382 = GetIdx(_t377, 2D);
r_383 = _t382; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[46], _ln[46], Call(r2_21, V.Undef, Add(a_368.Get(0), ((V)((ToNum(dx_379) * ToNum(k_369)))))), Call(r2_21, V.Undef, Add(a_368.Get(1), ((V)((ToNum(dy_381) * ToNum(k_369)))))), Call(r2_21, V.Undef, ((V)((ToNum(r_383) * ToNum(k_369))))), ((V)((NumTruthy((ToNum(i_376) % 2D)) ? "#4f9a3e" : "#5aa84a")))), sv_164);
}, 2, "", true));
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.58)))), Arr(((V)(0.09)), ((V)((-0.62)))), Arr(((V)(0.02)), ((V)((-0.46))))), "forEach", ref _mc385[8], Fn((V _arrowThis398, int _argc386, V _a388, V i_392, V _a390, V _a391, V[] _rest387) => {
V dx_395 = default;
V dy_397 = default;
{ V _t393 = ListOf(_a388);
{ V _t394 = GetIdx(_t393, 0D);
dx_395 = _t394; }
{ V _t396 = GetIdx(_t393, 1D);
dy_397 = _t396; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[47], _ln[47], Call(r2_21, V.Undef, Add(a_368.Get(0), ((V)((ToNum(dx_395) * ToNum(k_369)))))), Call(r2_21, V.Undef, Add(a_368.Get(1), ((V)((ToNum(dy_397) * ToNum(k_369)))))), Call(r2_21, V.Undef, ((V)(((0.04 * ToNum(k_369)) + 0.4)))), GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_392)), sv_164);
}, 2, "", true));
return default;
}, 1, "", true));
{
Tup a_399 = default;
V k_400 = default;
a_399 = CallT(gp_166, V.Undef, ((V)(1.75)), ((V)(2.4)));
k_400 = a_399.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[48], _ln[48], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_399.Get(0)) - (0.13 * ToNum(k_400))))))).S(" ").V(Call(r2_21, V.Undef, a_399.Get(1))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_399.Get(1)) - (0.22 * ToNum(k_400))))))).S("H").V(Call(r2_21, V.Undef, Add(a_399.Get(0), ((V)((0.13 * ToNum(k_400))))))).S("V").V(Call(r2_21, V.Undef, a_399.Get(1))).S("Z").End())), ((V)("#4fa8e8")), ((V)("#2f78b8")), ((V)(0.8))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, Add(a_399.Get(0), ((V)((0.13 * ToNum(k_400))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_399.Get(1)) - (0.18 * ToNum(k_400))))))).S("L").V(Call(r2_21, V.Undef, Add(a_399.Get(0), ((V)((0.3 * ToNum(k_400))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_399.Get(1)) - (0.32 * ToNum(k_400))))))).End())), ((V)("#2f78b8")), Call(r2_21, V.Undef, ((V)((0.03 * ToNum(k_400)))))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[50], _ln[50], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_399.Get(0)) - (0.08 * ToNum(k_400))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_399.Get(1)) - (0.22 * ToNum(k_400))))))).S("Q").V(Call(r2_21, V.Undef, a_399.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_399.Get(1)) - (0.36 * ToNum(k_400))))))).S(" ").V(Call(r2_21, V.Undef, Add(a_399.Get(0), ((V)((0.08 * ToNum(k_400))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_399.Get(1)) - (0.22 * ToNum(k_400))))))).End())), ((V)("#2f78b8")), ((V)(1D)), ((V)("none"))), sv_164);
}
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[51], _ln[51], ((V)((-160D))), ((V)((-20D))), Add(W_44, ((V)(320D))), Add(H_45, ((V)(40D))), ((V)("url(#ppSun)"))), sv_164);
return default;
}, 1, "drawScene", false);
newBall_149 = Fn((V _self401, int _argc402, V who_408, V _a405, V _a406, V _a407, V[] _rest403) => {
MC[] _mc409 = _mc;
if (_self401.IsNullish) _self401 = GlobalV;
b_132 = Lit(ref _sh[52], _ln[52], (Truthy(who_408) ? Call(faceOp_117, V.Undef) : Call(faceMe_116, V.Undef)), ((V)((TY_52 + 0.3))), ((V)((Truthy(who_408) ? (ZO_56 - 0.02) : (ZP_55 + 0.02)))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-1D))));
phase_138.Set("serve");
ph0_139 = tNow_140;
serve_136 = who_408;
if (!(Truthy(who_408))) {
InvokeC(ctx_41, "hint", ref _mc409[10], ((V)("Tap to serve \u00b7 slide to move")));
}
return default;
}, 1, "newBall", false);
send_150 = Fn((V _self410, int _argc411, V from_417, V lx_418, V lz_419, V _a416, V[] _rest412) => {
IC[] _ic424 = _ic;
double T_420 = 0;
if (_self410.IsNullish) _self410 = GlobalV;
T_420 = (Max(0.4, (0.62 - (rally_134 * 0.01))) * (Truthy(from_417) ? 1.05 : 1D));
{
double i_421 = 0;
i_421 = 0D;
while (true) {
if (!((i_421 < 12D))) break;
double tn_423 = 0;
SetC(b_132, "vx", ((V)(((ToNum(lx_418) - ToNum(GetC(b_132, "x", ref _ic424[6]))) / T_420))), ref _ic424[7]);
SetC(b_132, "vz", ((V)(((ToNum(lz_419) - ToNum(GetC(b_132, "z", ref _ic424[8]))) / T_420))), ref _ic424[9]);
SetC(b_132, "vy", ((V)(((((TY_52 + BR_54) - ToNum(GetC(b_132, "y", ref _ic424[10]))) + (((0.5 * G_47) * T_420) * T_420)) / T_420))), ref _ic424[11]);
tn_423 = ((ZN_51 - ToNum(GetC(b_132, "z", ref _ic424[12]))) / ToNum(GetC(b_132, "vz", ref _ic424[13])));
if ((!(((tn_423 > 0D) && (tn_423 < T_420))) || ((ToNum(Add(GetC(b_132, "y", ref _ic424[14]), ((V)((ToNum(GetC(b_132, "vy", ref _ic424[15])) * tn_423))))) - (((0.5 * G_47) * tn_423) * tn_423)) >= (((TY_52 + NH_53) + BR_54) + 0.03)))) {
break;
}
T_420 = (T_420 * 1.1);
i_421++;
}
}
SetC(b_132, "bounces", ((V)(0D)), ref _ic424[16]);
SetC(b_132, "side", from_417, ref _ic424[17]);
lastHit_143 = from_417;
return default;
}, 3, "send", false);
hitByMe_151 = Fn((V _self425, int _argc426, V sv_432, V _a429, V _a430, V _a431, V[] _rest427) => {
MC[] _mc438 = _mc;
IC[] _ic437 = _ic;
V off_433 = default;
V lx_434 = default;
double lz_435 = 0;
Tup s_436 = default;
if (_self425.IsNullish) _self425 = GlobalV;
off_433 = (Truthy(sv_432) ? ((V)(0D)) : Call(cl_19, V.Undef, ((V)(((ToNum(GetC(b_132, "x", ref _ic437[18])) - ToNum(pxT_127)) / ToNum(Add(Add(Call(dMe_114, V.Undef, ((V)((GeN(wMe_107, 0.5) ? 1D : (-1D))))), ((V)(RP_66))), ((V)(ASSIST_67))))))), ((V)((-1D))), ((V)(1D))));
lx_434 = Call(cl_19, V.Undef, Add(Add(Add(GetC(b_132, "x", ref _ic437[19]), ((V)((ToNum(off_433) * 0.45)))), ((V)((ToNum(Call(cl_19, V.Undef, ((V)(pv_128)), ((V)((-3D))), ((V)(3D)))) * 0.18)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic437[20]), "random", ref _mc438[11])) - 0.5) * 0.06)))), ((V)(((-TW_48) + 0.06))), ((V)((TW_48 - 0.06))));
lz_435 = (2.25 + (ToNum(InvokeC(GV("Math", ref _ic437[21]), "random", ref _mc438[12])) * 0.5));
Call(send_150, V.Undef, ((V)(0D)), lx_434, ((V)(lz_435)));
rally_134++;
myHitAt_125 = tNow_140;
opSide_111 = 0D;
if (((ToNum(tNow_140) - ToNum(swingP_141)) > 250D)) {
swingP_141 = tNow_140;
}
InvokeC(SFX_23, "pop", ref _mc438[13]);
s_436 = CallT(P_46, V.Undef, GetC(b_132, "x", ref _ic437[22]), GetC(b_132, "y", ref _ic437[23]), GetC(b_132, "z", ref _ic437[24]));
Invoke(ctx_41, "burst", s_436.Get(0), s_436.Get(1), ((V)("spark")), ((V)(5D)), Lit(ref _sh[53], _ln[53], ((V)(70D)), ((V)(0.35))));
if (((rally_134 > 1D) && ((rally_134 % 5D) == 0D))) {
InvokeC(ctx_41, "toast", ref _mc438[14], ((V)(JsStrBuf.Begin().S("Rally ").N(rally_134).S("!").End())), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.3))), ((V)("#ffe36e")));
}
return default;
}, 1, "hitByMe", false);
hitByOpp_152 = Fn((V _self439, int _argc440, V _a442, V _a443, V _a444, V _a445, V[] _rest441) => {
MC[] _mc453 = _mc;
IC[] _ic452 = _ic;
double away_446 = 0;
double aim_447 = 0;
double lz_448 = 0;
double kx_449 = 0;
V lx_450 = default;
V xc_451 = default;
if (_self439.IsNullish) _self439 = GlobalV;
away_446 = ((System.Math.Abs(px_126) < 0.25) ? (LtN(InvokeC(GV("Math", ref _ic452[25]), "random", ref _mc453[15]), 0.5) ? (-1D) : 1D) : (-Sign(px_126)));
aim_447 = (Lt(InvokeC(GV("Math", ref _ic452[28]), "random", ref _mc453[18]), skill_144) ? (away_446 * (0.3 + (ToNum(InvokeC(GV("Math", ref _ic452[26]), "random", ref _mc453[16])) * 0.25))) : ((ToNum(InvokeC(GV("Math", ref _ic452[27]), "random", ref _mc453[17])) - 0.5) * 0.7));
lz_448 = (0.8 + (ToNum(InvokeC(GV("Math", ref _ic452[29]), "random", ref _mc453[19])) * 0.55));
kx_449 = ((ToNum(GetC(b_132, "z", ref _ic452[30])) - ZP_55) / (ToNum(GetC(b_132, "z", ref _ic452[31])) - lz_448));
lx_450 = Call(cl_19, V.Undef, ((V)(aim_447)), ((V)(((-TW_48) + 0.08))), ((V)((TW_48 - 0.08))));
xc_451 = Add(GetC(b_132, "x", ref _ic452[32]), ((V)(((ToNum(lx_450) - ToNum(GetC(b_132, "x", ref _ic452[33]))) * kx_449))));
if ((System.Math.Abs(ToNum(xc_451)) > XCM_69)) {
lx_450 = Add(GetC(b_132, "x", ref _ic452[34]), ((V)((((Sign(ToNum(xc_451)) * XCM_69) - ToNum(GetC(b_132, "x", ref _ic452[35]))) / kx_449))));
}
Call(send_150, V.Undef, ((V)(1D)), Call(cl_19, V.Undef, lx_450, ((V)(((-TW_48) + 0.08))), ((V)((TW_48 - 0.08)))), ((V)(lz_448)));
rally_134++;
if (((ToNum(tNow_140) - ToNum(swingO_142)) > 250D)) {
swingO_142 = tNow_140;
}
InvokeC(SFX_23, "tap", ref _mc453[20]);
return default;
}, 0, "hitByOpp", false);
point_153 = Fn((V _self454, int _argc455, V win_461, V why_462, V _a459, V _a460, V[] _rest456) => {
MC[] _mc464 = _mc;
if (_self454.IsNullish) _self454 = GlobalV;
if (string.Equals(phase_138.Str, "point")) {
return default;
}
phase_138.Set("point");
ph0_139 = tNow_140;
IncK(pts_133, ((V)((Truthy(win_461) ? 0D : 1D))), 1D, false);
best_135 = Max(best_135, rally_134);
Call(say_148, V.Undef);
if (Truthy(win_461)) {
Invoke(ctx_41, "add", ((V)(10D)), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.42))), (why_462 is var _t463 && Truthy(_t463) ? _t463 : ((V)("Point!"))), ((V)("#ffe36e")));
InvokeC(SFX_23, "score", ref _mc464[21]);
InvokeC(me_95, "play", ref _mc464[22], ((V)("happy")));
InvokeC(opp_94, "play", ref _mc464[23], CRY_74);
} else {
InvokeC(ctx_41, "toast", ref _mc464[24], (why_462 is var _t465 && Truthy(_t465) ? _t465 : ((V)(JsStrBuf.Begin().S("Point ").V(okName_93).End()))), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.42))), ((V)("#ffffff")));
InvokeC(SFX_23, "miss", ref _mc464[25]);
InvokeC(me_95, "play", ref _mc464[26], CRY_74);
InvokeC(opp_94, "play", ref _mc464[27], ((V)("happy")));
}
ptWin_112 = (!(!(Truthy(win_461))) ? V.True : V.False);
ptIdle_113 = 0D;
rally_134 = 0D;
skill_144 = Call(cl_19, V.Undef, ((V)(((0.5 + ((ToNum(GetI(pts_133, 0)) - ToNum(GetI(pts_133, 1))) * 0.06)) + (ToNum(Add(GetI(pts_133, 0), GetI(pts_133, 1))) * 0.015)))), ((V)(0.4)), ((V)(0.85)));
return default;
}, 2, "point", false);
swingPose_154 = Fn((V _self466, int _argc467, V wind_473, V since_474, V q_475, V _a472, V[] _rest468) => {
V R_476 = default;
V Bk_477 = default;
V Ht_478 = default;
V mix_479 = default;
V p_480 = default;
if (_self466.IsNullish) _self466 = GlobalV;
R_476 = Lit(ref _sh[54], _ln[54], ((V)(92D)), ((V)(2D)), ((V)(0D)), ((V)(0D)), ((V)(0.2)), ((V)(0D)), ((V)(0.03)), ((V)(0D)), ((V)(10D)));
Bk_477 = Lit(ref _sh[55], _ln[55], ((V)(80D)), ((V)(7D)), ((V)(2D)), ((V)((-9D))), ((V)((-0.4))), ((V)(0D)), ((V)(0.06)), ((V)(14D)), ((V)(35D)));
Ht_478 = Lit(ref _sh[56], _ln[56], ((V)(96D)), ((V)((-2D))), ((V)((-1D))), ((V)(11D)), ((V)(0.9)), ((V)(0.6)), ((V)((-0.02))), ((V)((-18D))), ((V)((-5D))));
mix_479 = Fn((V _arrowThis490, int _argc481, V A_487, V B2_488, V u_489, V _a486, V[] _rest482) => {
V o_491 = default;
o_491 = NewObj(0).V;
{
foreach (V _k492 in ForInKeys(A_487)) {
V k_493 = default;
k_493 = _k492;
SetK(o_491, k_493, Call(lerp_20, V.Undef, GetK(A_487, k_493), GetK(B2_488, k_493), u_489));
}
}
return o_491;
return default;
}, 3, "", true);
p_480 = Call(mix_479, V.Undef, R_476, Bk_477, Call(SM_58, V.Undef, wind_473));
if ((GeN(since_474, 0D) && LtN(since_474, 560D))) {
if (LtN(since_474, 110D)) {
p_480 = Call(mix_479, V.Undef, p_480, Ht_478, ((V)(H494((ToNum(since_474) / 110D)))));
} else {
if (LtN(since_474, 260D)) {
p_480 = Ht_478;
} else {
p_480 = Call(mix_479, V.Undef, Ht_478, R_476, Call(SM_58, V.Undef, ((V)(((ToNum(since_474) - 260D) / 300D)))));
}
}
}
return p_480;
return default;
}, 3, "swingPose", false);
poseCreature_155 = Fn((V _self496, int _argc497, V c_503, V Q_504, V QL_505, V w_506, V[] _rest498) => {
MC[] _mc533 = _mc;
IC[] _ic517 = _ic;
V E_514 = default;
double sd_515 = 0;
V y_516 = default;
V p_507 = default;
V run_508 = default;
V dt_509 = default;
V spin_510 = default;
V yaw0_511 = default;
V extra_512 = default;
V amt_513 = default;
if (_self496.IsNullish) _self496 = GlobalV;
p_507 = (_argc497 > 4 ? _rest498[0] : V.Undef);
run_508 = (_argc497 > 5 ? _rest498[1] : V.Undef);
dt_509 = (_argc497 > 6 ? _rest498[2] : V.Undef);
spin_510 = (_argc497 > 7 ? _rest498[3] : V.Undef);
yaw0_511 = (_argc497 > 8 ? _rest498[4] : V.Undef);
extra_512 = (_argc497 > 9 ? _rest498[5] : V.Undef);
amt_513 = (_argc497 > 10 ? _rest498[6] : V.Undef);
E_514 = Object_assign(Lit(ref _sh[57], _ln[57], ((V)((ToNum(GetC(p_507, "lean", ref _ic517[36])) * ToNum(amt_513)))), ((V)((ToNum(GetC(p_507, "lift", ref _ic517[37])) * ToNum(amt_513)))), ((V)((ToNum(GetC(p_507, "sq", ref _ic517[38])) * ToNum(amt_513))))), (extra_512 is var _t518 && Truthy(_t518) ? _t518 : NewObj(0).V));
InvokeC(Arr(Arr(Q_504, w_506), Arr(QL_505, ((V)((1D - ToNum(w_506)))))), "forEach", ref _mc533[28], Fn((V _arrowThis530, int _argc519, V _a521, V _a522, V _a523, V _a524, V[] _rest520) => {
IC[] _ic532 = _ic;
V l_531 = default;
V q_527 = default;
V f_529 = default;
{ V _t525 = ListOf(_a521);
{ V _t526 = GetIdx(_t525, 0D);
q_527 = _t526; }
{ V _t528 = GetIdx(_t525, 1D);
f_529 = _t528; }
}
f_529 = ((V)((ToNum(f_529) * ToNum(amt_513))));
if (LtN(f_529, 0.001)) {
return default;
}
l_531 = (GtN(GetC(q_527, "side", ref _ic532[39]), 0D) ? V.True : V.False);
SetK(E_514, GetC(q_527, "arm", ref _ic532[41]), ((V)((ToNum(GetC(p_507, "a", ref _ic532[40])) * ToNum(f_529)))));
SetK(E_514, ((V)((Truthy(l_531) ? "hLx" : "hRx"))), ((V)((ToNum((Truthy(l_531) ? GetC(p_507, "hx", ref _ic532[42]) : ((V)((-ToNum(GetC(p_507, "hx", ref _ic532[43]))))))) * ToNum(f_529)))));
SetK(E_514, ((V)((Truthy(l_531) ? "hLy" : "hRy"))), ((V)((ToNum(GetC(p_507, "hy", ref _ic532[44])) * ToNum(f_529)))));
SetK(E_514, ((V)((Truthy(l_531) ? "hLz" : "hRz"))), ((V)((ToNum(GetC(p_507, "hz", ref _ic532[45])) * ToNum(f_529)))));
return default;
}, 1, "", true));
InvokeC(c_503, "pose", ref _mc533[29], E_514);
SetC(GetC(Q_504, "ws", ref _ic517[46]), "run", ((V)((GtN(run_508, 0.55) ? 1D : 0D))), ref _ic517[47]);
if (Truthy((GetC(GV("window", ref _ic517[48]), "HouseWalk", ref _ic517[49]) is var _t534 && !Truthy(_t534) ? _t534 : (GtN(run_508, 0.02) ? V.True : V.False)))) {
try {
Invoke(GetC(GV("window", ref _ic517[53]), "HouseWalk", ref _ic517[54]), "step", GetC(c_503, "key", ref _ic517[50]), GetC(Q_504, "ws", ref _ic517[51]), GetC(c_503, "E", ref _ic517[52]), ((V)(Min(1D, (ToNum(run_508) * 1.3)))), dt_509, ((V)((0.7 + (ToNum(run_508) * 1.6)))), spin_510);
} catch (System.Exception _ex535) {
V e_536 = default;
e_536 = Caught(_ex535);

}
}
sd_515 = ((2D * ToNum(w_506)) - 1D);
y_516 = Add(Add(Call(lerp_20, V.Undef, GetC(QL_505, "yaw0", ref _ic517[55]), GetC(Q_504, "yaw0", ref _ic517[56]), w_506), yaw0_511), ((V)(((ToNum(GetC(p_507, "yaw", ref _ic517[57])) * ToNum(GetC(Q_504, "side", ref _ic517[58]))) * sd_515))));
InvokeC(c_503, "yaw", ref _mc533[30], Add(y_516, ((V)((((GtN(y_516, 180D) ? 360D : 0D) - ToNum(y_516)) * (1D - ToNum(amt_513)))))));
return ((V)((ToNum(Add(GetC(Q_504, "rot0", ref _ic517[59]), ((V)((ToNum(GetC(p_507, "rot", ref _ic517[60])) * ToNum(GetC(Q_504, "side", ref _ic517[61]))))))) * sd_515)));
return default;
}, 11, "poseCreature", false);
{ V _t537 = ctx_41;
if (_t537.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t537));
{ V _t538 = Get(_t537, "bg");
bg_42 = _t538; }
{ V _t539 = Get(_t537, "fg");
fg_43 = _t539; }
{ V _t540 = Get(_t537, "W");
W_44 = _t540; }
{ V _t541 = Get(_t537, "H");
H_45 = _t541; } }
P_46 = InvokeC(YG_16, "cam", ref _mc542[31], ((V)(2D)), ((V)(2.32)), ((V)(14D)), ((V)(262D)));
G_47 = 8.2;
TW_48 = 0.6;
Z0_49 = 0.55;
Z1_50 = 2.95;
ZN_51 = 1.75;
TY_52 = 0.76;
NH_53 = 0.13;
BR_54 = 0.022;
ZP_55 = 0.45;
ZO_56 = 3.06;
GZ_57 = 7D;
SM_58 = GetC(YG_16, "SM", ref _ic543[62]);
eo_59 = Fn((V _arrowThis550, int _argc544, V u_495, V _a547, V _a548, V _a549, V[] _rest545) => {
return ((V)((1D - ((1D - ToNum(u_495)) * (1D - ToNum(u_495))))));
}, 1, "", true);
stage_60 = GetC(GetC(ctx_41, "crl", ref _ic543[63]), "parentNode", ref _ic543[64]);
PAN0_61 = 0D;
PANK_62 = 0D;
KP_63 = CallT(P_46, V.Undef, ((V)(0D)), ((V)(TY_52)), ((V)(ZP_55))).Get(2);
PXM_64 = 1D;
RB_65 = 0.15;
RP_66 = 0.14;
ASSIST_67 = 0.12;
OXM_68 = 1D;
XCM_69 = 0.95;
KO_70 = CallT(P_46, V.Undef, ((V)(0D)), ((V)(TY_52)), ((V)(ZO_56))).Get(2);
SWT_71 = 0.28;
PTB_72 = 2000D;
PTE_73 = 2400D;
CRY_74 = ((V)("cry"));
fingerToPx_75 = Fn((V _arrowThis558, int _argc551, V x_557, V _a554, V _a555, V _a556, V[] _rest552) => {
return Call(cl_19, V.Undef, ((V)((((ToNum(x_557) - (ToNum(W_44) / 2D)) - PAN0_61) / (ToNum(KP_63) - PANK_62)))), ((V)((-PXM_64))), ((V)(PXM_64)));
}, 1, "", true);
svgL_76 = Fn((V _arrowThis565, int _argc559, V _a561, V _a562, V _a563, V _a564, V[] _rest560) => {
MC[] _mc568 = _mc;
IC[] _ic567 = _ic;
V e_566 = default;
e_566 = InvokeC(GV("document", ref _ic567[65]), "createElementNS", ref _mc568[32], ((V)("http://www.w3.org/2000/svg")), ((V)("svg")));
InvokeC(e_566, "setAttribute", ref _mc568[33], ((V)("viewBox")), ((V)(JsStrBuf.Begin().S("0 0 ").V(W_44).S(" ").V(H_45).End())));
InvokeC(e_566, "setAttribute", ref _mc568[34], ((V)("class")), ((V)("yg-layer")));
InvokeC(e_566, "setAttribute", ref _mc568[35], ((V)("preserveAspectRatio")), ((V)("none")));
SetC(GetC(e_566, "style", ref _ic567[66]), "overflow", ((V)("visible")), ref _ic567[67]);
return e_566;
return default;
}, 0, "", true);
scene_77 = Call(svgL_76, V.Undef);
InvokeC(stage_60, "insertBefore", ref _mc542[36], scene_77, bg_42);
oppL_78 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[58], _ln[58], ((V)("yg-layer yg-crl"))));
tbl_79 = Call(svgL_76, V.Undef);
InvokeC(stage_60, "insertBefore", ref _mc542[37], oppL_78, GetC(ctx_41, "crl", ref _ic543[68]));
InvokeC(stage_60, "insertBefore", ref _mc542[38], tbl_79, GetC(ctx_41, "crl", ref _ic543[69]));
quad_80 = Fn((V _arrowThis578, int _argc569, V pts_575, V a_576, V p_577, V _a574, V[] _rest570) => {
MC[] _mc588 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[59], _ln[59], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_575, "map", ref _mc588[39], Fn((V _arrowThis586, int _argc579, V q_585, V _a582, V _a583, V _a584, V[] _rest580) => {
Tup s_587 = default;
s_587 = CallT(P_46, V.Undef, GetI(q_585, 0), GetI(q_585, 1), GetI(q_585, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_587.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_587.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc588[40], ((V)("L")))).S("Z").End()))), a_576), p_577);
}, 3, "", true);
line_81 = Fn((V _arrowThis598, int _argc589, V pts_595, V a_596, V p_597, V _a594, V[] _rest590) => {
MC[] _mc608 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[60], _ln[60], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_595, "map", ref _mc608[41], Fn((V _arrowThis606, int _argc599, V q_605, V _a602, V _a603, V _a604, V[] _rest600) => {
Tup s_607 = default;
s_607 = CallT(P_46, V.Undef, GetI(q_605, 0), GetI(q_605, 1), GetI(q_605, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_607.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_607.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc608[42], ((V)("L")))).End())), ((V)("none"))), a_596), p_597);
}, 3, "", true);
Call(drawScene_82, V.Undef, scene_77);
{
V g0_609 = default;
V ln_610 = default;
g0_609 = Call(P_46, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(((Z0_49 + Z1_50) / 2D))));
InvokeC(Arr(Arr(((V)(((-TW_48) + 0.08))), ((V)((Z1_50 - 0.15)))), Arr(((V)((TW_48 - 0.08))), ((V)((Z1_50 - 0.15))))), "forEach", ref _mc542[43], Fn((V _arrowThis622, int _argc611, V _a613, V _a614, V _a615, V _a616, V[] _rest612) => {
Tup a_623 = default;
Tup b2_624 = default;
Tup w_625 = default;
V x_619 = default;
V z_621 = default;
{ V _t617 = ListOf(_a613);
{ V _t618 = GetIdx(_t617, 0D);
x_619 = _t618; }
{ V _t620 = GetIdx(_t617, 1D);
z_621 = _t620; }
}
a_623 = CallT(P_46, V.Undef, x_619, ((V)(0.05)), z_621);
b2_624 = CallT(P_46, V.Undef, x_619, ((V)((TY_52 - 0.03))), z_621);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[61], _ln[61], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_623.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_623.Get(1))).S("L").V(Call(r2_21, V.Undef, b2_624.Get(0))).S(" ").V(Call(r2_21, V.Undef, b2_624.Get(1))).End())), ((V)("#2a2a34")), Call(r2_21, V.Undef, ((V)((0.045 * ToNum(a_623.Get(2)))))), ((V)("round"))), tbl_79);
w_625 = CallT(P_46, V.Undef, x_619, ((V)(0.03)), z_621);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[62], _ln[62], Call(r2_21, V.Undef, w_625.Get(0)), Call(r2_21, V.Undef, w_625.Get(1)), Call(r2_21, V.Undef, ((V)((0.04 * ToNum(w_625.Get(2)))))), ((V)("#1a1a22"))), tbl_79);
return default;
}, 1, "", true));
Call(line_81, V.Undef, Arr(Arr(((V)(((-TW_48) + 0.08))), ((V)(0.3)), ((V)((Z1_50 - 0.15)))), Arr(((V)((TW_48 - 0.08))), ((V)(0.3)), ((V)((Z1_50 - 0.15))))), Lit(ref _sh[63], _ln[63], ((V)("#2a2a34")), ((V)(2D))), tbl_79);
Call(quad_80, V.Undef, Arr(Arr(((V)((-TW_48))), ((V)((TY_52 - 0.045))), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)((TY_52 - 0.045))), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z0_49))), Arr(((V)((-TW_48))), ((V)(TY_52)), ((V)(Z0_49)))), Lit(ref _sh[64], _ln[64], ((V)("#1d4a86"))), tbl_79);
Call(quad_80, V.Undef, Arr(Arr(((V)(TW_48)), ((V)((TY_52 - 0.045))), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)((TY_52 - 0.045))), ((V)(Z1_50))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z1_50))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z0_49)))), Lit(ref _sh[65], _ln[65], ((V)("#1a4278"))), tbl_79);
Call(quad_80, V.Undef, Arr(Arr(((V)((-TW_48))), ((V)(TY_52)), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z1_50))), Arr(((V)((-TW_48))), ((V)(TY_52)), ((V)(Z1_50)))), Lit(ref _sh[66], _ln[66], ((V)("#2d6cc0"))), tbl_79);
ln_610 = Fn((V _arrowThis635, int _argc626, V a_632, V b2_633, V w_634, V _a631, V[] _rest627) => {
Tup p_636 = default;
Tup q_637 = default;
p_636 = CallT(P_46, V.Undef, GetI(a_632, 0), ((V)((TY_52 + 0.001))), GetI(a_632, 1));
q_637 = CallT(P_46, V.Undef, GetI(b2_633, 0), ((V)((TY_52 + 0.001))), GetI(b2_633, 1));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[67], _ln[67], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, p_636.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_636.Get(1))).S("L").V(Call(r2_21, V.Undef, q_637.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_637.Get(1))).End())), ((V)("#ffffff")), w_634, ((V)(0.92))), tbl_79);
return default;
}, 3, "", true);
Call(ln_610, V.Undef, Arr(((V)(((-TW_48) + 0.015))), ((V)(Z0_49))), Arr(((V)(((-TW_48) + 0.015))), ((V)(Z1_50))), ((V)(2.4)));
Call(ln_610, V.Undef, Arr(((V)((TW_48 - 0.015))), ((V)(Z0_49))), Arr(((V)((TW_48 - 0.015))), ((V)(Z1_50))), ((V)(2.4)));
Call(ln_610, V.Undef, Arr(((V)((-TW_48))), ((V)((Z0_49 + 0.01)))), Arr(((V)(TW_48)), ((V)((Z0_49 + 0.01)))), ((V)(2.4)));
Call(ln_610, V.Undef, Arr(((V)((-TW_48))), ((V)((Z1_50 - 0.01)))), Arr(((V)(TW_48)), ((V)((Z1_50 - 0.01)))), ((V)(1.6)));
Call(ln_610, V.Undef, Arr(((V)(0D)), ((V)(Z0_49))), Arr(((V)(0D)), ((V)(Z1_50))), ((V)(1.2)));
Call(quad_80, V.Undef, Arr(Arr(((V)(((-TW_48) + 0.1))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.15)))), Arr(((V)((-0.05))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.15)))), Arr(((V)((-0.25))), ((V)((TY_52 + 0.001))), ((V)((Z1_50 - 0.2)))), Arr(((V)(((-TW_48) + 0.1))), ((V)((TY_52 + 0.001))), ((V)((Z1_50 - 0.2))))), Lit(ref _sh[68], _ln[68], ((V)("#ffffff")), ((V)(0.07))), tbl_79);
Call(quad_80, V.Undef, Arr(Arr(((V)(0.15)), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.2)))), Arr(((V)((TW_48 - 0.05))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.2)))), Arr(((V)((TW_48 - 0.05))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.6)))), Arr(((V)(0.3)), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.6))))), Lit(ref _sh[69], _ln[69], ((V)("#fff4d0")), ((V)(0.08))), tbl_79);
}
ballFarSh_83 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[70], _ln[70], ((V)("#10203a")), ((V)(0.3))), tbl_79);
ballFar_84 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_79);
netG_85 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_79);
ballNear_86 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_79);
ballBack_87 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_43);
{
V a_638 = default;
V b2_639 = default;
V c_640 = default;
V d_641 = default;
JsStrBuf m_642 = null;
a_638 = Call(P_46, V.Undef, ((V)(((-TW_48) - 0.06))), ((V)(TY_52)), ((V)(ZN_51)));
b2_639 = Call(P_46, V.Undef, ((V)((TW_48 + 0.06))), ((V)(TY_52)), ((V)(ZN_51)));
c_640 = Call(P_46, V.Undef, ((V)((TW_48 + 0.06))), ((V)((TY_52 + NH_53))), ((V)(ZN_51)));
d_641 = Call(P_46, V.Undef, ((V)(((-TW_48) - 0.06))), ((V)((TY_52 + NH_53))), ((V)(ZN_51)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[71], _ln[71], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_638, b2_639, c_640, d_641), "map", ref _mc542[44], Fn((V _arrowThis650, int _argc643, V s_649, V _a646, V _a647, V _a648, V[] _rest644) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetI(s_649, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(s_649, 1))).End()));
}, 1, "", true)), "join", ref _mc542[45], ((V)("L")))).S("Z").End())), ((V)("#eef2f8")), ((V)(0.5))), netG_85);
m_642 = JsStrBuf.Local("");
{
double i_651 = 0;
i_651 = 0D;
while (true) {
if (!((i_651 <= 30D))) break;
double x_653 = 0;
Tup p_654 = default;
Tup q_655 = default;
x_653 = (((-TW_48) - 0.06) + ((((2D * TW_48) + 0.12) * i_651) / 30D));
p_654 = CallT(P_46, V.Undef, ((V)(x_653)), ((V)(TY_52)), ((V)(ZN_51)));
q_655 = CallT(P_46, V.Undef, ((V)(x_653)), ((V)((TY_52 + NH_53))), ((V)(ZN_51)));
m_642.S("M").V(Call(r2_21, V.Undef, p_654.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_654.Get(1))).S("L").V(Call(r2_21, V.Undef, q_655.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_655.Get(1)));
i_651++;
}
}
{
double j_656 = 0;
j_656 = 1D;
while (true) {
if (!((j_656 < 4D))) break;
double y_658 = 0;
Tup p_659 = default;
Tup q_660 = default;
y_658 = (TY_52 + ((NH_53 * j_656) / 4D));
p_659 = CallT(P_46, V.Undef, ((V)(((-TW_48) - 0.06))), ((V)(y_658)), ((V)(ZN_51)));
q_660 = CallT(P_46, V.Undef, ((V)((TW_48 + 0.06))), ((V)(y_658)), ((V)(ZN_51)));
m_642.S("M").V(Call(r2_21, V.Undef, p_659.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_659.Get(1))).S("L").V(Call(r2_21, V.Undef, q_660.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_660.Get(1)));
j_656++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[72], _ln[72], ((V)(m_642.Str)), ((V)("#3a3a44")), ((V)(0.6)), ((V)(0.6))), netG_85);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[73], _ln[73], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetI(d_641, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(d_641, 1))).S("L").V(Call(r2_21, V.Undef, GetI(c_640, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(c_640, 1))).End())), ((V)("#ffffff")), ((V)(3D))), netG_85);
InvokeC(Arr(a_638, b2_639), "forEach", ref _mc542[46], Fn((V _arrowThis669, int _argc661, V s_667, V i_668, V _a665, V _a666, V[] _rest662) => {
V t_670 = default;
t_670 = GetK(Arr(d_641, c_640), i_668);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[74], _ln[74], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetI(s_667, 0))).S(" ").V(Call(r2_21, V.Undef, Add(GetI(s_667, 1), ((V)(3D))))).S("L").V(Call(r2_21, V.Undef, GetI(t_670, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(t_670, 1))).End())), ((V)("#3a3a44")), ((V)(3D))), netG_85);
return default;
}, 2, "", true));
}
ballSh_88 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[75], _ln[75], ((V)("#10203a")), ((V)(0.3))), ballNear_86);
ball_89 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[76], _ln[76], ((V)(5D)), ((V)("#ffffff")), ((V)("#e6dccb")), ((V)(0.8))));
trail_90 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[77], _ln[77], ((V)("none")), ((V)("#ffffff")), ((V)(4D)), ((V)("round")), ((V)(0.35))));
PADDLE_91 = Fn((V _arrowThis679, int _argc671, V col_677, V edge_678, V _a675, V _a676, V[] _rest672) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-0.75\" y=\"0.2\" width=\"1.5\" height=\"4.6\" rx=\"0.6\" fill=\"#c98a52\" stroke=\"#6b4426\" stroke-width=\"0.35\"/><rect x=\"-0.75\" y=\"1.7\" width=\"1.5\" height=\"0.9\" fill=\"#8a5a2c\" opacity=\"0.6\"/>").S("<ellipse cx=\"0\" cy=\"-3.2\" rx=\"3.7\" ry=\"4\" fill=\"").V(col_677).S("\" stroke=\"").V(edge_678).S("\" stroke-width=\"0.5\"/><ellipse cx=\"-1.1\" cy=\"-4.5\" rx=\"1.3\" ry=\"0.8\" fill=\"#ffffff\" opacity=\"0.3\"/>").End()));
}, 2, "", true);
ok_92 = InvokeC(ctx_41, "opponent", ref _mc542[47]);
okName_93 = InvokeC(ctx_41, "nameOf", ref _mc542[48], ok_92);
opp_94 = InvokeC(YG_16, "creature", ref _mc542[49], oppL_78, ok_92, Lit(ref _sh[78], _ln[78], ((V)(0D))));
me_95 = InvokeC(ctx_41, "creature", ref _mc542[50], GetC(ctx_41, "playerKey", ref _ic543[70]), Lit(ref _sh[79], _ln[79], ((V)(150D))));
MESZ_96 = 140D;
OPSZ_97 = 82D;
ME_98 = Lit(ref _sh[80], _ln[80], ((V)("pawL")), ((V)("armL")), ((V)(1D)), NewObj(0).V, Arr(((V)(26D)), ((V)((-36D)))), ((V)(0D)), ((V)(50D)), ((V)(50D)), ((V)(2.5)), ((V)((-0.05))), ((V)(150D)), Call(PADDLE_91, V.Undef, ((V)("#e8483c")), ((V)("#7a1c18"))), ((V)(2.9)));
OP_99 = Lit(ref _sh[81], _ln[81], ((V)("pawR")), ((V)("armR")), ((V)((-1D))), NewObj(0).V, Arr(((V)(24D)), ((V)((-38D)))), ((V)(0D)), ((V)(20D)), ((V)(20D)), ((V)(8D)), Call(PADDLE_91, V.Undef, ((V)("#2f6fe0")), ((V)("#14306e"))), ((V)(2.3)));
MEFX_100 = ((ToNum(GetC(ME_98, "k", ref _ic543[71])) * ToNum(Add(GetC(ME_98, "grip", ref _ic543[72]), ((V)(3.2))))) * FdLibm.Sin(((ToNum(Add(GetC(ME_98, "rot0", ref _ic543[73]), ((V)(10D)))) * System.Math.PI) / 180D)));
MEL_101 = Object_assign(NewObj(0).V, ME_98, Lit(ref _sh[82], _ln[82], ((V)("pawR")), ((V)("armR")), ((V)((-1D))), Arr(((V)((-ToNum(GetI(GetC(ME_98, "off", ref _ic543[74]), 0))))), GetI(GetC(ME_98, "off", ref _ic543[75]), 1)), ((V)((-ToNum(GetC(ME_98, "rot0", ref _ic543[76]))))), ((V)((360D - ToNum(GetC(ME_98, "yaw0", ref _ic543[77])))))));
OPL_102 = Object_assign(NewObj(0).V, OP_99, Lit(ref _sh[83], _ln[83], ((V)("pawL")), ((V)("armL")), ((V)(1D)), Arr(((V)((-ToNum(GetI(GetC(OP_99, "off", ref _ic543[78]), 0))))), GetI(GetC(OP_99, "off", ref _ic543[79]), 1)), ((V)((-ToNum(GetC(OP_99, "rot0", ref _ic543[80]))))), ((V)((-ToNum(GetC(OP_99, "yaw0", ref _ic543[81])))))));
meU_103 = ((V)(1D));
meUT_104 = 1D;
opU_105 = ((V)(1D));
opUT_106 = 1D;
wMe_107 = ((V)(1D));
wOp_108 = ((V)(1D));
rMe_109 = GetC(ME_98, "rot0", ref _ic543[82]);
rOp_110 = GetC(OP_99, "rot0", ref _ic543[83]);
opSide_111 = 0D;
ptWin_112 = (true ? V.True : V.False);
ptIdle_113 = 1D;
dMe_114 = Fn((V _arrowThis687, int _argc680, V s_686, V _a683, V _a684, V _a685, V[] _rest681) => {
IC[] _ic688 = _ic;
return ((V)(((((System.Math.Abs(ToNum(GetI(GetC((GtN(s_686, 0D) ? ME_98 : MEL_101), "off", ref _ic688[84]), 0))) + MEFX_100) * MESZ_96) / 100D) / ToNum(KP_63))));
}, 1, "", true);
dOp_115 = Fn((V _arrowThis696, int _argc689, V s_695, V _a692, V _a693, V _a694, V[] _rest690) => {
IC[] _ic697 = _ic;
return ((V)((((System.Math.Abs(ToNum(GetI(GetC((GtN(s_695, 0D) ? OP_99 : OPL_102), "off", ref _ic697[85]), 0))) * OPSZ_97) / 100D) / ToNum(KO_70))));
}, 1, "", true);
faceMe_116 = Fn((V _arrowThis704, int _argc698, V _a700, V _a701, V _a702, V _a703, V[] _rest699) => {
return Add(((V)(px_126)), Call(lerp_20, V.Undef, ((V)((-ToNum(Call(dMe_114, V.Undef, ((V)((-1D)))))))), Call(dMe_114, V.Undef, ((V)(1D))), wMe_107));
}, 0, "", true);
faceOp_117 = Fn((V _arrowThis711, int _argc705, V _a707, V _a708, V _a709, V _a710, V[] _rest706) => {
return Add(ox_129, Call(lerp_20, V.Undef, ((V)((-ToNum(Call(dOp_115, V.Undef, ((V)((-1D)))))))), Call(dOp_115, V.Undef, ((V)(1D))), wOp_108));
}, 0, "", true);
ptDone_118 = Fn((V _arrowThis718, int _argc712, V _a714, V _a715, V _a716, V _a717, V[] _rest713) => {
return ((GeN(GetI(pts_133, 0), 7D) || GeN(GetI(pts_133, 1), 7D)) ? V.True : V.False);
}, 0, "", true);
stillNow_119 = Fn((V _arrowThis726, int _argc719, V t_725, V _a722, V _a723, V _a724, V[] _rest720) => {
return ((string.Equals(phase_138.Str, "done") ? V.True : V.False) is var _t729 && Truthy(_t729) ? _t729 : ((string.Equals(phase_138.Str, "point") ? V.True : V.False) is var _t728 && !Truthy(_t728) ? _t728 : ((((ToNum(t_725) - ToNum(ph0_139)) < PTB_72) ? V.True : V.False) is var _t727 && Truthy(_t727) ? _t727 : Call(ptDone_118, V.Undef))));
}, 1, "", true);
reactF_120 = Fn((V _arrowThis737, int _argc730, V t_736, V _a733, V _a734, V _a735, V[] _rest731) => {
return (string.Equals(phase_138.Str, "done") ? ((V)(1D)) : (!string.Equals(phase_138.Str, "point") ? ((V)(0D)) : (Truthy(((((ToNum(t_736) - ToNum(ph0_139)) < PTB_72) ? V.True : V.False) is var _t738 && Truthy(_t738) ? _t738 : Call(ptDone_118, V.Undef))) ? Call(SM_58, V.Undef, ((V)(((ToNum(t_736) - ToNum(ph0_139)) / 350D)))) : ((V)((1D - ToNum(Call(SM_58, V.Undef, ((V)((((ToNum(t_736) - ToNum(ph0_139)) - PTB_72) / 400D)))))))))));
}, 1, "", true);
hopY_121 = Fn((V _arrowThis747, int _argc739, V mine_745, V sz_746, V _a743, V _a744, V[] _rest740) => {
double rt_748 = 0;
double i_749 = 0;
double u_750 = 0;
if ((!((string.Equals(phase_138.Str, "point") || string.Equals(phase_138.Str, "done"))) || !SEq(mine_745, ptWin_112))) {
return ((V)(0D));
}
rt_748 = ((ToNum(tNow_140) - ToNum(ph0_139)) - 240D);
i_749 = System.Math.Floor((rt_748 / 660D));
if (((rt_748 < 0D) || (i_749 > 2D))) {
return ((V)(0D));
}
u_750 = ((rt_748 - (i_749 * 660D)) / 400D);
return ((V)(((u_750 < 1D) ? ((((ToNum(sz_746) * 0.2) * 4D) * u_750) * (1D - u_750)) : 0D)));
return default;
}, 2, "", true);
reachMe_122 = Fn((V _arrowThis759, int _argc751, V x_757, V m_758, V _a755, V _a756, V[] _rest752) => {
V r_760 = default;
r_760 = Fn((V _arrowThis768, int _argc761, V s_767, V _a764, V _a765, V _a766, V[] _rest762) => {
double u_769 = 0;
u_769 = ((ToNum(x_757) - px_126) * ToNum(s_767));
return (((u_769 > ((-RB_65) - ToNum((m_758 is var _t770 && Truthy(_t770) ? _t770 : ((V)(0D)))))) && Lt(((V)(u_769)), Add(Add(Call(dMe_114, V.Undef, s_767), ((V)(RP_66))), (m_758 is var _t771 && Truthy(_t771) ? _t771 : ((V)(0D)))))) ? V.True : V.False);
return default;
}, 1, "", true);
return (Call(r_760, V.Undef, ((V)((GeN(wMe_107, 0.5) ? 1D : (-1D))))) is var _t772 && Truthy(_t772) ? _t772 : Call(r_760, V.Undef, ((V)(meUT_104))));
return default;
}, 2, "", true);
InvokeC(Arr(Arr(me_95, ME_98), Arr(opp_94, OP_99)), "forEach", ref _mc542[51], Fn((V _arrowThis784, int _argc773, V _a775, V _a776, V _a777, V _a778, V[] _rest774) => {
IC[] _ic786 = _ic;
V I_785 = default;
V c_781 = default;
V Q_783 = default;
{ V _t779 = ListOf(_a775);
{ V _t780 = GetIdx(_t779, 0D);
c_781 = _t780; }
{ V _t782 = GetIdx(_t779, 1D);
Q_783 = _t782; }
}
I_785 = GetC(c_781, "I", ref _ic786[86]);
if (!(Truthy(I_785))) {
return default;
}
SetC(I_785, "propArm", GetC(Q_783, "arm", ref _ic786[87]), ref _ic786[88]);
if (!GetC(Q_783, "pk", ref _ic786[89]).IsNullish) {
SetC(I_785, "propK", GetC(Q_783, "pk", ref _ic786[90]), ref _ic786[91]);
}
SetC(I_785, "propFn", Fn((V _arrowThis794, int _argc787, V I2_793, V _a790, V _a791, V _a792, V[] _rest788) => {
IC[] _ic799 = _ic;
V m_795 = default;
V A_796 = default;
V B2_797 = default;
V w_798 = default;
m_795 = (SEq(c_781, me_95) ? V.True : V.False);
A_796 = (GetC(I2_793, "W", ref _ic799[92]) is var _t800 && !Truthy(_t800) ? _t800 : GetK(GetC(I2_793, "W", ref _ic799[93]), GetC((Truthy(m_795) ? MEL_101 : OPL_102), "paw", ref _ic799[94])));
B2_797 = (GetC(I2_793, "W", ref _ic799[95]) is var _t801 && !Truthy(_t801) ? _t801 : GetK(GetC(I2_793, "W", ref _ic799[96]), GetC((Truthy(m_795) ? ME_98 : OP_99), "paw", ref _ic799[97])));
w_798 = (Truthy(m_795) ? wMe_107 : wOp_108);
return ((V)((Truthy((A_796 is var _t802 && !Truthy(_t802) ? _t802 : B2_797)) ? JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(r2_21, V.Undef, Call(lerp_20, V.Undef, GetI(A_796, 0), GetI(B2_797, 0), w_798))).S(" ").V(Call(r2_21, V.Undef, Call(lerp_20, V.Undef, GetI(A_796, 1), GetI(B2_797, 1), w_798))).S(") rotate(").V(Call(r2_21, V.Undef, (Truthy(m_795) ? rMe_109 : rOp_110))).S(") scale(").V(GetC(Q_783, "k", ref _ic799[98])).S(")").S((Truthy(GetC(Q_783, "grip", ref _ic799[100])) ? JsStrBuf.Begin().S(" translate(0 ").N((-ToNum(GetC(Q_783, "grip", ref _ic799[99])))).S(")").End() : "")).S("\">").V(GetC(Q_783, "pad", ref _ic799[101])).S("</g>").End() : "")));
return default;
}, 1, "", true), ref _ic786[102]);
return default;
}, 1, "", true));
learn_123 = Fn((V _arrowThis811, int _argc803, V c_809, V Q_810, V _a807, V _a808, V[] _rest804) => {
IC[] _ic814 = _ic;
V p_812 = default;
V o_813 = default;
p_812 = ((GetC(c_809, "I", ref _ic814[103]) is var _t815 && !Truthy(_t815) ? _t815 : GetC(GetC(c_809, "I", ref _ic814[104]), "W", ref _ic814[105])) is var _t816 && !Truthy(_t816) ? _t816 : GetK(GetC(GetC(c_809, "I", ref _ic814[106]), "W", ref _ic814[107]), GetC(Q_810, "paw", ref _ic814[108])));
if (!(Truthy(p_812))) {
return default;
}
o_813 = Arr(((V)((ToNum(GetI(p_812, 0)) - 50D))), ((V)((ToNum(GetI(p_812, 1)) - 93D))));
SetC(Q_810, "off", (Truthy(GetC(Q_810, "offN", ref _ic814[111])) ? Arr(Call(lerp_20, V.Undef, GetI(GetC(Q_810, "off", ref _ic814[109]), 0), GetI(o_813, 0), ((V)(0.5))), Call(lerp_20, V.Undef, GetI(GetC(Q_810, "off", ref _ic814[110]), 1), GetI(o_813, 1), ((V)(0.5)))) : o_813), ref _ic814[112]);
IncM(Q_810, "offN", 1D, false);
return default;
}, 2, "", true);
scoreTx_124 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[84], _ln[84], ((V)("yg-pill")), ((V)("position:absolute;left:50%;top:12.5%;transform:translateX(-50%);font-size:14px;padding:6px 12px;white-space:nowrap;"))), InvokeC(stage_60, "querySelector", ref _mc542[52], ((V)(".yg-hud"))));
myHitAt_125 = ((V)((-9D)));
px_126 = 0D;
pxT_127 = ((V)(0D));
pv_128 = 0D;
ox_129 = ((V)(0D));
oxT_130 = ((V)(0D));
ov_131 = 0D;
b_132 = V.Null;
pts_133 = Arr(((V)(0D)), ((V)(0D)));
rally_134 = 0D;
best_135 = 0D;
serve_136 = ((V)(0D));
serveN_137 = 0D;
phase_138 = new JsStrBuf("serve");
ph0_139 = ((V)(0D));
tNow_140 = ((V)(0D));
swingP_141 = ((V)((-9D)));
swingO_142 = ((V)((-9D)));
lastHit_143 = ((V)(0D));
skill_144 = ((V)(0.55));
trailPts_145 = Arr();
dustAt_146 = 0D;
pvPrev_147 = 0D;
say_148 = Fn((V _arrowThis823, int _argc817, V _a819, V _a820, V _a821, V _a822, V[] _rest818) => {
MC[] _mc825 = _mc;
IC[] _ic824 = _ic;
SetC(scoreTx_124, "textContent", ((V)(JsStrBuf.Begin().S("You ").V(GetI(pts_133, 0)).S(" \u2013 ").V(GetI(pts_133, 1)).S(" ").V(okName_93).End())), ref _ic824[113]);
InvokeC(ctx_41, "timer", ref _mc825[53], ((V)("")));
return default;
}, 0, "", true);
api_156 = NewObj(10).Put("oppKey", ok_92).Put("start", Fn((V _self826, int _argc827, V _a829, V _a830, V _a831, V _a832, V[] _rest828) => {
MC[] _mc834 = _mc;
IC[] _ic833 = _ic;
if (_self826.IsNullish) _self826 = GlobalV;
SetC(api_156, "_done", (false ? V.True : V.False), ref _ic833[114]);
pts_133 = Arr(((V)(0D)), ((V)(0D)));
rally_134 = 0D;
best_135 = 0D;
serveN_137 = 0D;
InvokeC(ctx_41, "setScore", ref _mc834[54], ((V)(0D)));
Call(say_148, V.Undef);
Call(newBall_149, V.Undef, ((V)(0D)));
InvokeC(me_95, "play", ref _mc834[55], ((V)("idle")));
InvokeC(opp_94, "play", ref _mc834[56], ((V)("idle")));
return default;
}, 0, "start", false)).Put("down", Fn((V _self835, int _argc836, V p_842, V _a839, V _a840, V _a841, V[] _rest837) => {
MC[] _mc844 = _mc;
IC[] _ic843 = _ic;
if (_self835.IsNullish) _self835 = GlobalV;
pxT_127 = Call(fingerToPx_75, V.Undef, GetC(p_842, "x", ref _ic843[115]));
if (((string.Equals(phase_138.Str, "serve") && SEqN(serve_136, 0D)) && ((ToNum(tNow_140) - ToNum(ph0_139)) > 300D))) {
phase_138.Set("play");
InvokeC(ctx_41, "hint", ref _mc844[57], ((V)("")));
SetC(b_132, "x", Call(faceMe_116, V.Undef), ref _ic843[116]);
Call(hitByMe_151, V.Undef, ((V)(1D)));
}
return default;
}, 1, "down", false)).Put("move", Fn((V _self845, int _argc846, V p_852, V _a849, V _a850, V _a851, V[] _rest847) => {
IC[] _ic853 = _ic;
if (_self845.IsNullish) _self845 = GlobalV;
pxT_127 = Call(fingerToPx_75, V.Undef, GetC(p_852, "x", ref _ic853[117]));
return default;
}, 1, "move", false)).Put("key", Fn((V _self854, int _argc855, V k_861, V dn_862, V _a859, V _a860, V[] _rest856) => {
MC[] _mc863 = _mc;
if (_self854.IsNullish) _self854 = GlobalV;
if (!(Truthy(dn_862))) {
return default;
}
if (SEqS(k_861, "ArrowLeft")) {
pxT_127 = Call(cl_19, V.Undef, ((V)((ToNum(pxT_127) - 0.15))), ((V)((-PXM_64))), ((V)(PXM_64)));
return (true ? V.True : V.False);
}
if (SEqS(k_861, "ArrowRight")) {
pxT_127 = Call(cl_19, V.Undef, Add(pxT_127, ((V)(0.15))), ((V)((-PXM_64))), ((V)(PXM_64)));
return (true ? V.True : V.False);
}
if ((SEqS(k_861, " ") || SEqS(k_861, "ArrowUp"))) {
InvokeC(api_156, "down", ref _mc863[58], Lit(ref _sh[85], _ln[85], ((V)((((ToNum(W_44) / 2D) + PAN0_61) + (px_126 * (ToNum(KP_63) - PANK_62)))))));
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis870, int _argc864, V _a866, V _a867, V _a868, V _a869, V[] _rest865) => {
MC[] _mc871 = _mc;
IC[] _ic881 = _ic;
return Lit(ref _sh[86], _ln[86], ((V)(phase_138.Str)), InvokeC(pts_133, "slice", ref _mc871[59]), ((V)(rally_134)), ((V)(best_135)), (b_132 is var _t882 && !Truthy(_t882) ? _t882 : InvokeC(Arr(GetC(b_132, "x", ref _ic881[118]), GetC(b_132, "y", ref _ic881[119]), GetC(b_132, "z", ref _ic881[120])), "map", ref _mc871[61], Fn((V _arrowThis879, int _argc872, V v_878, V _a875, V _a876, V _a877, V[] _rest873) => {
MC[] _mc880 = _mc;
return ((V)(ToNum(InvokeC(v_878, "toFixed", ref _mc880[60], ((V)(2D))))));
}, 1, "", true))), ((V)(ToNum(InvokeC(((V)(px_126)), "toFixed", ref _mc871[62], ((V)(2D)))))), InvokeC(GetC((GeN(wMe_107, 0.5) ? ME_98 : MEL_101), "off", ref _ic881[121]), "map", ref _mc871[64], Fn((V _arrowThis890, int _argc883, V v_889, V _a886, V _a887, V _a888, V[] _rest884) => {
MC[] _mc891 = _mc;
return ((V)(ToNum(InvokeC(v_889, "toFixed", ref _mc891[63], ((V)(1D))))));
}, 1, "", true)), InvokeC(GetC((GeN(wOp_108, 0.5) ? OP_99 : OPL_102), "off", ref _ic881[122]), "map", ref _mc871[66], Fn((V _arrowThis899, int _argc892, V v_898, V _a895, V _a896, V _a897, V[] _rest893) => {
MC[] _mc900 = _mc;
return ((V)(ToNum(InvokeC(v_898, "toFixed", ref _mc900[65], ((V)(1D))))));
}, 1, "", true)), ((V)((GeN(wMe_107, 0.5) ? "right" : "left"))), ((V)((GeN(wOp_108, 0.5) ? "right" : "left"))), ((V)(ToNum(InvokeC(meU_103, "toFixed", ref _mc871[67], ((V)(2D)))))), ((V)(ToNum(InvokeC(opU_105, "toFixed", ref _mc871[68], ((V)(2D)))))), ((V)(ToNum(InvokeC(ox_129, "toFixed", ref _mc871[69], ((V)(2D)))))));
}, 0, "_state", true)).Put("_aimAt", Fn((V _arrowThis907, int _argc901, V _a903, V _a904, V _a905, V _a906, V[] _rest902) => {
IC[] _ic908 = _ic;
if (Truthy((b_132 is var _t909 && !Truthy(_t909) ? _t909 : (LtN(GetC(b_132, "vz", ref _ic908[123]), 0D) ? V.True : V.False)))) {
double tz_910 = 0;
tz_910 = ((ZP_55 - ToNum(GetC(b_132, "z", ref _ic908[124]))) / ToNum(GetC(b_132, "vz", ref _ic908[125])));
pxT_127 = Call(cl_19, V.Undef, Add(GetC(b_132, "x", ref _ic908[126]), ((V)((ToNum(GetC(b_132, "vx", ref _ic908[127])) * tz_910)))), ((V)((-PXM_64))), ((V)(PXM_64)));
}
return default;
}, 0, "_aimAt", true)).Put("celebrate", Fn((V _self911, int _argc912, V st_918, V _a915, V _a916, V _a917, V[] _rest913) => {
MC[] _mc920 = _mc;
IC[] _ic919 = _ic;
if (_self911.IsNullish) _self911 = GlobalV;
SetC(api_156, "_done", (true ? V.True : V.False), ref _ic919[128]);
InvokeC(me_95, "pose", ref _mc920[70], Lit(ref _sh[87], _ln[87], ((V)(60D))));
InvokeC(me_95, "yaw", ref _mc920[71], ((V)(0D)));
InvokeC(me_95, "play", ref _mc920[72], ((V)((GeN(st_918, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self921, int _argc922, V dt_928, V t_929, V _a926, V _a927, V[] _rest923) => {
MC[] _mc958 = _mc;
IC[] _ic940 = _ic;
double px0_930 = 0;
V tgt_931 = default;
double sp_932 = 0;
V ox0_933 = default;
V windMe_934 = default;
V windOp_935 = default;
V runMe_936 = default;
V runOp_937 = default;
V fc_938 = default;
if (_self921.IsNullish) _self921 = GlobalV;
tNow_140 = t_929;
px0_930 = px_126;
tgt_931 = pxT_127;
if (Truthy((((b_132 is var _t939 && !Truthy(_t939) ? _t939 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t941 && !Truthy(_t941) ? _t941 : (LtN(GetC(b_132, "vz", ref _ic940[129]), 0D) ? V.True : V.False)) is var _t942 && !Truthy(_t942) ? _t942 : (GtN(GetC(b_132, "z", ref _ic940[130]), ZP_55) ? V.True : V.False)))) {
double tz_943 = 0;
V gx_944 = default;
double s_945 = 0;
tz_943 = ((ZP_55 - ToNum(GetC(b_132, "z", ref _ic940[131]))) / ToNum(GetC(b_132, "vz", ref _ic940[132])));
gx_944 = Add(GetC(b_132, "x", ref _ic940[133]), ((V)((ToNum(GetC(b_132, "vx", ref _ic940[134])) * tz_943))));
s_945 = ((System.Math.Abs((ToNum(gx_944) - ToNum(pxT_127))) > 0.04) ? Sign((ToNum(gx_944) - ToNum(pxT_127))) : meUT_104);
tgt_931 = Call(cl_19, V.Undef, Add(pxT_127, Call(cl_19, V.Undef, ((V)(((ToNum(gx_944) - (s_945 * ToNum(Call(dMe_114, V.Undef, ((V)(s_945)))))) - ToNum(pxT_127)))), ((V)((-ASSIST_67))), ((V)(ASSIST_67)))), ((V)((-PXM_64))), ((V)(PXM_64)));
}
if (!(Truthy(Call(stillNow_119, V.Undef, t_929)))) {
px_126 = (px_126 + ((ToNum(tgt_931) - px_126) * (1D - FdLibm.Exp(((-ToNum(dt_928)) * 12D)))));
}
pv_128 = ((px_126 - px0_930) / Max(ToNum(dt_928), 0.001));
if (Truthy((((b_132 is var _t946 && !Truthy(_t946) ? _t946 : (string.Equals(phase_138.Str, "serve") ? V.True : V.False)) is var _t947 && !Truthy(_t947) ? _t947 : (SEqN(serve_136, 1D) ? V.True : V.False)) is var _t948 && !Truthy(_t948) ? _t948 : (((ToNum(t_929) - ToNum(ph0_139)) > 900D) ? V.True : V.False)))) {
phase_138.Set("play");
Call(hitByOpp_152, V.Undef);
}
if (Truthy(((b_132 is var _t949 && !Truthy(_t949) ? _t949 : (string.Equals(phase_138.Str, "serve") ? V.True : V.False)) is var _t950 && !Truthy(_t950) ? _t950 : (SEqN(serve_136, 0D) ? V.True : V.False)))) {
SetC(b_132, "x", Call(faceMe_116, V.Undef), ref _ic940[135]);
SetC(b_132, "y", ((V)(((TY_52 + 0.3) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_929) - ToNum(ph0_139)) / 260D))) * 0.15)))), ref _ic940[136]);
SetC(b_132, "z", ((V)((ZP_55 + 0.02))), ref _ic940[137]);
}
if (Truthy((b_132 is var _t951 && !Truthy(_t951) ? _t951 : ((string.Equals(phase_138.Str, "play") || string.Equals(phase_138.Str, "point")) ? V.True : V.False)))) {
double n_952 = 0;
n_952 = 4D;
{
double i_953 = 0;
i_953 = 0D;
while (true) {
if (!((i_953 < n_952))) break;
double h_955 = 0;
V pz_956 = default;
h_955 = (ToNum(dt_928) / n_952);
pz_956 = GetC(b_132, "z", ref _ic940[138]);
OpSetC(b_132, "vy", 1, ((V)((G_47 * h_955))), ref _ic940[139]);
OpSetC(b_132, "x", 0, ((V)((ToNum(GetC(b_132, "vx", ref _ic940[140])) * h_955))), ref _ic940[141]);
OpSetC(b_132, "y", 0, ((V)((ToNum(GetC(b_132, "vy", ref _ic940[142])) * h_955))), ref _ic940[143]);
OpSetC(b_132, "z", 0, ((V)((ToNum(GetC(b_132, "vz", ref _ic940[144])) * h_955))), ref _ic940[145]);
if (((((LeN(GetC(b_132, "y", ref _ic940[146]), (TY_52 + BR_54)) && LtN(GetC(b_132, "vy", ref _ic940[147]), 0D)) && (System.Math.Abs(ToNum(GetC(b_132, "x", ref _ic940[148]))) <= TW_48)) && GeN(GetC(b_132, "z", ref _ic940[149]), Z0_49)) && LeN(GetC(b_132, "z", ref _ic940[150]), Z1_50))) {
double hs_957 = 0;
SetC(b_132, "y", ((V)((TY_52 + BR_54))), ref _ic940[151]);
SetC(b_132, "vy", ((V)(((-ToNum(GetC(b_132, "vy", ref _ic940[152]))) * 0.82))), ref _ic940[153]);
IncM(b_132, "bounces", 1D, false);
InvokeC(SFX_23, "tap", ref _mc958[73]);
hs_957 = (LtN(GetC(b_132, "z", ref _ic940[154]), ZN_51) ? 0D : 1D);
if (string.Equals(phase_138.Str, "play")) {
if (SEqN(lastHit_143, hs_957)) {
Call(point_153, V.Undef, (SEqN(lastHit_143, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_143, 1D) ? "Fault!" : "Fault"))));
} else {
if (GeN(GetC(b_132, "bounces", ref _ic940[155]), 2D)) {
Call(point_153, V.Undef, ((hs_957 == 1D) ? V.True : V.False), ((hs_957 == 1D) ? ((V)("Point!")) : V.Null));
}
}
}
}
if ((((string.Equals(phase_138.Str, "play") && (((ToNum(pz_956) - ZN_51) * (ToNum(GetC(b_132, "z", ref _ic940[156])) - ZN_51)) <= 0D)) && LtN(GetC(b_132, "y", ref _ic940[157]), ((TY_52 + NH_53) + BR_54))) && (System.Math.Abs(ToNum(GetC(b_132, "x", ref _ic940[158]))) < (TW_48 + 0.06)))) {
SetC(b_132, "vz", ((V)(((-ToNum(GetC(b_132, "vz", ref _ic940[159]))) * 0.15))), ref _ic940[160]);
OpSetC(b_132, "vx", 2, ((V)(0.3)), ref _ic940[161]);
InvokeC(SFX_23, "thud", ref _mc958[74]);
Call(point_153, V.Undef, (SEqN(lastHit_143, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_143, 1D) ? "Net!" : "Into the net"))));
}
if (LtN(GetC(b_132, "y", ref _ic940[162]), BR_54)) {
if ((string.Equals(phase_138.Str, "play") && SEqN(GetC(b_132, "bounces", ref _ic940[163]), 0D))) {
Call(point_153, V.Undef, (SEqN(lastHit_143, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_143, 1D) ? "Out!" : "Out"))));
}
SetC(b_132, "y", ((V)(BR_54)), ref _ic940[164]);
SetC(b_132, "vy", ((V)(((-ToNum(GetC(b_132, "vy", ref _ic940[165]))) * 0.5))), ref _ic940[166]);
OpSetC(b_132, "vx", 2, ((V)(0.7)), ref _ic940[167]);
OpSetC(b_132, "vz", 2, ((V)(0.7)), ref _ic940[168]);
}
if (string.Equals(phase_138.Str, "play")) {
if (((LtN(GetC(b_132, "vz", ref _ic940[169]), 0D) && GeN(pz_956, ZP_55)) && LtN(GetC(b_132, "z", ref _ic940[170]), ZP_55))) {
if (SEqN(GetC(b_132, "bounces", ref _ic940[171]), 0D)) {
Call(point_153, V.Undef, (true ? V.True : V.False), ((V)("Out!")));
} else {
if (Truthy(((LtN(GetC(b_132, "y", ref _ic940[172]), (TY_52 + 0.75)) ? V.True : V.False) is var _t959 && !Truthy(_t959) ? _t959 : Call(reachMe_122, V.Undef, GetC(b_132, "x", ref _ic940[173]))))) {
Call(hitByMe_151, V.Undef);
}
}
}
if (LtN(GetC(b_132, "z", ref _ic940[174]), (ZP_55 - 0.35))) {
Call(point_153, V.Undef, (false ? V.True : V.False), V.Null);
}
if (((GtN(GetC(b_132, "vz", ref _ic940[175]), 0D) && LeN(pz_956, ZO_56)) && GtN(GetC(b_132, "z", ref _ic940[176]), ZO_56))) {
if (SEqN(GetC(b_132, "bounces", ref _ic940[177]), 0D)) {
Call(point_153, V.Undef, (false ? V.True : V.False), ((V)("Out")));
} else {
if (LtN(GetC(b_132, "y", ref _ic940[178]), (TY_52 + 0.75))) {
double dx_960 = 0;
V pMiss_961 = default;
dx_960 = System.Math.Abs((ToNum(GetC(b_132, "x", ref _ic940[179])) - ToNum(Call(faceOp_117, V.Undef))));
pMiss_961 = Call(cl_19, V.Undef, ((V)((((0.01 + (rally_134 * 0.002)) + ((dx_960 / 0.13) * 0.15)) - ((ToNum(skill_144) - 0.5) * 0.08)))), ((V)(0.01)), ((V)(0.4)));
if (((dx_960 < 0.13) && Gt(InvokeC(GV("Math", ref _ic940[180]), "random", ref _mc958[75]), pMiss_961))) {
Call(hitByOpp_152, V.Undef);
} else {
if ((dx_960 < 0.2)) {
swingO_142 = tNow_140;
}
}
}
}
}
if (GtN(GetC(b_132, "z", ref _ic940[181]), (ZO_56 + 0.4))) {
Call(point_153, V.Undef, (true ? V.True : V.False), ((V)("Point!")));
}
}
i_953++;
}
}
}
if ((((string.Equals(phase_138.Str, "point") && !(NumTruthy(ptIdle_113))) && ((ToNum(t_929) - ToNum(ph0_139)) >= PTB_72)) && !(Truthy(Call(ptDone_118, V.Undef))))) {
ptIdle_113 = 1D;
InvokeC(me_95, "play", ref _mc958[76], ((V)("idle")));
InvokeC(opp_94, "play", ref _mc958[77], ((V)("idle")));
}
if ((string.Equals(phase_138.Str, "point") && ((ToNum(t_929) - ToNum(ph0_139)) > PTE_73))) {
if ((GeN(GetI(pts_133, 0), 7D) || GeN(GetI(pts_133, 1), 7D))) {
V won_962 = default;
phase_138.Set("done");
won_962 = (Gt(GetI(pts_133, 0), GetI(pts_133, 1)) ? V.True : V.False);
if (Truthy(won_962)) {
Invoke(ctx_41, "add", ((V)((50D + (best_135 * 5D)))), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.46))), ((V)(JsStrBuf.Begin().S("You win! +").N((50D + (best_135 * 5D))).End())), ((V)("#ffe36e")));
} else {
InvokeC(ctx_41, "add", ref _mc958[78], ((V)((best_135 * 5D))));
}
InvokeC(ctx_41, "finish", ref _mc958[79], Lit(ref _sh[88], _ln[88], ((V)((Truthy(won_962) ? "You win!" : JsStrBuf.Begin().V(okName_93).S(" wins").End()))), ((V)(JsStrBuf.Begin().S("You ").V(GetI(pts_133, 0)).S(" \u2013 ").V(GetI(pts_133, 1)).S(" \u00b7 best rally ").N(best_135).End())), ((V)(900D))));
} else {
serveN_137++;
Call(newBall_149, V.Undef, ((V)((System.Math.Floor((serveN_137 / 2D)) % 2D))));
}
}
if (Truthy(((b_132 is var _t963 && !Truthy(_t963) ? _t963 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t964 && !Truthy(_t964) ? _t964 : (GtN(GetC(b_132, "vz", ref _ic940[182]), 0D) ? V.True : V.False)))) {
if (((ToNum(t_929) - ToNum(myHitAt_125)) > ((0.2 - (ToNum(skill_144) * 0.1)) * 1000D))) {
double tz_965 = 0;
V gx_966 = default;
double err_967 = 0;
tz_965 = ((ZO_56 - ToNum(GetC(b_132, "z", ref _ic940[183]))) / ToNum(GetC(b_132, "vz", ref _ic940[184])));
gx_966 = Add(GetC(b_132, "x", ref _ic940[185]), ((V)((ToNum(GetC(b_132, "vx", ref _ic940[186])) * tz_965))));
err_967 = (((1D - ToNum(skill_144)) * 0.16) * FdLibm.Sin(((ToNum(t_929) / 300D) + rally_134)));
if ((System.Math.Abs((ToNum(gx_966) - ToNum(ox_129))) > 0.04)) {
opSide_111 = Sign((ToNum(gx_966) - ToNum(ox_129)));
} else {
if (!(NumTruthy(opSide_111))) {
opSide_111 = opUT_106;
}
}
oxT_130 = Call(cl_19, V.Undef, ((V)(((ToNum(gx_966) - (opSide_111 * ToNum(Call(dOp_115, V.Undef, ((V)(opSide_111)))))) + err_967))), ((V)((-OXM_68))), ((V)(OXM_68)));
}
} else {
if ((!string.Equals(phase_138.Str, "serve") || SEqN(serve_136, 0D))) {
oxT_130 = Call(lerp_20, V.Undef, oxT_130, ((V)(0D)), ((V)((1D - FdLibm.Exp(((-ToNum(dt_928)) * 2D))))));
}
}
sp_932 = (Truthy(Call(stillNow_119, V.Undef, t_929)) ? 0D : (0.7 + (ToNum(skill_144) * 0.7)));
ox0_933 = ox_129;
ox_129 = Add(ox_129, Call(cl_19, V.Undef, ((V)((ToNum(oxT_130) - ToNum(ox_129)))), ((V)(((-sp_932) * ToNum(dt_928)))), ((V)((sp_932 * ToNum(dt_928))))));
if ((string.Equals(phase_138.Str, "serve") && SEqN(serve_136, 1D))) {
ox_129 = Call(lerp_20, V.Undef, ox_129, ((V)(0D)), ((V)(0.1)));
SetC(b_132, "x", Call(faceOp_117, V.Undef), ref _ic940[187]);
SetC(b_132, "y", ((V)(((TY_52 + 0.28) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_929) - ToNum(ph0_139)) / 240D))) * 0.12)))), ref _ic940[188]);
SetC(b_132, "z", ((V)((ZO_56 - 0.02))), ref _ic940[189]);
}
ov_131 = ((ToNum(ox_129) - ToNum(ox0_933)) / Max(ToNum(dt_928), 0.001));
windMe_934 = (Truthy((((b_132 is var _t968 && !Truthy(_t968) ? _t968 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t969 && !Truthy(_t969) ? _t969 : (LtN(GetC(b_132, "vz", ref _ic940[192]), 0D) ? V.True : V.False)) is var _t970 && !Truthy(_t970) ? _t970 : (GtN(GetC(b_132, "z", ref _ic940[193]), ZP_55) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ToNum(GetC(b_132, "z", ref _ic940[190])) - ZP_55) / (-ToNum(GetC(b_132, "vz", ref _ic940[191])))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
windOp_935 = (Truthy((((b_132 is var _t971 && !Truthy(_t971) ? _t971 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t972 && !Truthy(_t972) ? _t972 : (GtN(GetC(b_132, "vz", ref _ic940[196]), 0D) ? V.True : V.False)) is var _t973 && !Truthy(_t973) ? _t973 : (LtN(GetC(b_132, "z", ref _ic940[197]), ZO_56) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ZO_56 - ToNum(GetC(b_132, "z", ref _ic940[194]))) / ToNum(GetC(b_132, "vz", ref _ic940[195]))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
runMe_936 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(pv_128) / 1.6))), ((V)(0D)), ((V)(1D)));
runOp_937 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(ov_131) / 1.4))), ((V)(0D)), ((V)(1D)));
if (Truthy(((((b_132 is var _t974 && !Truthy(_t974) ? _t974 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t975 && !Truthy(_t975) ? _t975 : (LtN(GetC(b_132, "vz", ref _ic940[198]), 0D) ? V.True : V.False)) is var _t976 && !Truthy(_t976) ? _t976 : (GtN(GetC(b_132, "z", ref _ic940[199]), ZP_55) ? V.True : V.False)) is var _t977 && !Truthy(_t977) ? _t977 : (((ToNum(t_929) - ToNum(swingP_141)) > 600D) ? V.True : V.False)))) {
double tz_978 = 0;
V gx_979 = default;
tz_978 = ((ToNum(GetC(b_132, "z", ref _ic940[200])) - ZP_55) / (-ToNum(GetC(b_132, "vz", ref _ic940[201]))));
gx_979 = Add(GetC(b_132, "x", ref _ic940[202]), ((V)((ToNum(GetC(b_132, "vx", ref _ic940[203])) * tz_978))));
if (Truthy((((tz_978 < 0.075) ? V.True : V.False) is var _t980 && !Truthy(_t980) ? _t980 : Call(reachMe_122, V.Undef, gx_979, ((V)(0.08)))))) {
swingP_141 = ((V)((ToNum(Add(t_929, ((V)((tz_978 * 1000D))))) - 60D)));
}
}
if (Truthy(((((b_132 is var _t981 && !Truthy(_t981) ? _t981 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t982 && !Truthy(_t982) ? _t982 : (GtN(GetC(b_132, "vz", ref _ic940[204]), 0D) ? V.True : V.False)) is var _t983 && !Truthy(_t983) ? _t983 : (LtN(GetC(b_132, "z", ref _ic940[205]), ZO_56) ? V.True : V.False)) is var _t984 && !Truthy(_t984) ? _t984 : (((ToNum(t_929) - ToNum(swingO_142)) > 600D) ? V.True : V.False)))) {
double tz_985 = 0;
V gx_986 = default;
tz_985 = ((ZO_56 - ToNum(GetC(b_132, "z", ref _ic940[206]))) / ToNum(GetC(b_132, "vz", ref _ic940[207])));
gx_986 = Add(GetC(b_132, "x", ref _ic940[208]), ((V)((ToNum(GetC(b_132, "vx", ref _ic940[209])) * tz_985))));
if (((tz_985 < 0.075) && (System.Math.Abs((ToNum(gx_986) - ToNum(Call(faceOp_117, V.Undef)))) < 0.2))) {
swingO_142 = ((V)((ToNum(Add(t_929, ((V)((tz_985 * 1000D))))) - 60D)));
}
}
fc_938 = Call(reactF_120, V.Undef, t_929);
{
V swM_987 = default;
V swO_988 = default;
double st_989 = 0;
swM_987 = ((((ToNum(t_929) - ToNum(swingP_141)) > (-60D)) && ((ToNum(t_929) - ToNum(swingP_141)) < 450D)) ? V.True : V.False);
swO_988 = ((((ToNum(t_929) - ToNum(swingO_142)) > (-60D)) && ((ToNum(t_929) - ToNum(swingO_142)) < 450D)) ? V.True : V.False);
if ((!(Truthy(swM_987)) && !(Truthy(GetC(api_156, "_done", ref _ic940[210]))))) {
double s_990 = 0;
s_990 = 0D;
if (Truthy((((b_132 is var _t991 && !Truthy(_t991) ? _t991 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t992 && !Truthy(_t992) ? _t992 : (LtN(GetC(b_132, "vz", ref _ic940[211]), 0D) ? V.True : V.False)) is var _t993 && !Truthy(_t993) ? _t993 : (GtN(GetC(b_132, "z", ref _ic940[212]), ZP_55) ? V.True : V.False)))) {
double tz_994 = 0;
V gx_995 = default;
tz_994 = ((ZP_55 - ToNum(GetC(b_132, "z", ref _ic940[213]))) / ToNum(GetC(b_132, "vz", ref _ic940[214])));
gx_995 = Add(GetC(b_132, "x", ref _ic940[215]), ((V)((ToNum(GetC(b_132, "vx", ref _ic940[216])) * tz_994))));
if (((tz_994 < 0.45) && (System.Math.Abs((ToNum(gx_995) - px_126)) > 0.04))) {
s_990 = Sign((ToNum(gx_995) - px_126));
}
}
if ((!(NumTruthy(s_990)) && (System.Math.Abs(pv_128) > 0.3))) {
s_990 = Sign(pv_128);
}
if (NumTruthy(s_990)) {
meUT_104 = s_990;
}
}
if (!(Truthy(swO_988))) {
double s_996 = 0;
s_996 = (Truthy(((b_132 is var _t997 && !Truthy(_t997) ? _t997 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t998 && !Truthy(_t998) ? _t998 : (GtN(GetC(b_132, "vz", ref _ic940[217]), 0D) ? V.True : V.False))) ? opSide_111 : 0D);
if ((!(NumTruthy(s_996)) && (System.Math.Abs(ov_131) > 0.3))) {
s_996 = Sign(ov_131);
}
if (NumTruthy(s_996)) {
opUT_106 = s_996;
}
}
st_989 = ((2D * ToNum(dt_928)) / SWT_71);
meU_103 = Add(meU_103, Call(cl_19, V.Undef, ((V)((meUT_104 - ToNum(meU_103)))), ((V)((-st_989))), ((V)(st_989))));
opU_105 = Add(opU_105, Call(cl_19, V.Undef, ((V)((opUT_106 - ToNum(opU_105)))), ((V)((-st_989))), ((V)(st_989))));
wMe_107 = Call(SM_58, V.Undef, ((V)((ToNum(Add(meU_103, ((V)(1D)))) / 2D))));
wOp_108 = Call(SM_58, V.Undef, ((V)((ToNum(Add(opU_105, ((V)(1D)))) / 2D))));
if (Truthy(GetC(me_95, "I", ref _ic940[218]))) {
SetC(GetC(me_95, "I", ref _ic940[220]), "propArm", GetC((GeN(wMe_107, 0.5) ? ME_98 : MEL_101), "arm", ref _ic940[219]), ref _ic940[221]);
SetC(GetC(me_95, "I", ref _ic940[223]), "propK", (GtN(fc_938, 0.5) ? ((V)((-999D))) : GetC(ME_98, "pk", ref _ic940[222])), ref _ic940[224]);
}
if (Truthy(GetC(opp_94, "I", ref _ic940[225]))) {
SetC(GetC(opp_94, "I", ref _ic940[227]), "propArm", GetC((GeN(wOp_108, 0.5) ? OP_99 : OPL_102), "arm", ref _ic940[226]), ref _ic940[228]);
SetC(GetC(opp_94, "I", ref _ic940[229]), "propK", (GtN(fc_938, 0.5) ? ((V)((-999D))) : V.Null), ref _ic940[230]);
}
}
if (!(Truthy(GetC(api_156, "_done", ref _ic940[231])))) {
rMe_109 = Call(poseCreature_155, V.Undef, me_95, ME_98, MEL_101, wMe_107, Call(swingPose_154, V.Undef, windMe_934, ((V)((ToNum(t_929) - ToNum(swingP_141))))), runMe_936, dt_928, ((V)(180D)), Call(cl_19, V.Undef, ((V)((pv_128 * 6D))), ((V)((-14D))), ((V)(14D))), Lit(ref _sh[89], _ln[89], Call(cl_19, V.Undef, ((V)((pv_128 * 5D))), ((V)((-7D))), ((V)(7D))), ((V)((string.Equals(phase_138.Str, "point") ? 0D : 0.2)))), ((V)((1D - ToNum(fc_938)))));
}
rOp_110 = Call(poseCreature_155, V.Undef, opp_94, OP_99, OPL_102, wOp_108, Call(swingPose_154, V.Undef, windOp_935, ((V)((ToNum(t_929) - ToNum(swingO_142))))), runOp_937, dt_928, ((V)(0D)), Call(cl_19, V.Undef, ((V)(((-ov_131) * 6D))), ((V)((-16D))), ((V)(16D))), Lit(ref _sh[90], _ln[90], Call(cl_19, V.Undef, ((V)(((-ov_131) * 5D))), ((V)((-7D))), ((V)(7D)))), ((V)((1D - ToNum(fc_938)))));
pvPrev_147 = pv_128;
{
V mq_999 = default;
V oq_1000 = default;
mq_999 = ((SEqN(meU_103, 1D) && !(Truthy(fc_938))) ? ME_98 : ((SEqN(meU_103, (-1D)) && !(Truthy(fc_938))) ? MEL_101 : V.Null));
oq_1000 = ((SEqN(opU_105, 1D) && !(Truthy(fc_938))) ? OP_99 : ((SEqN(opU_105, (-1D)) && !(Truthy(fc_938))) ? OPL_102 : V.Null));
if (Truthy((((((mq_999 is var _t1001 && !Truthy(_t1001) ? _t1001 : (GtN(t_929, 600D) ? V.True : V.False)) is var _t1002 && !Truthy(_t1002) ? _t1002 : (LtN(GetC(mq_999, "offN", ref _ic940[232]), 6D) ? V.True : V.False)) is var _t1003 && !Truthy(_t1003) ? _t1003 : (LtN(windMe_934, 0.05) ? V.True : V.False)) is var _t1004 && !Truthy(_t1004) ? _t1004 : (((ToNum(t_929) - ToNum(swingP_141)) > 700D) ? V.True : V.False)) is var _t1005 && !Truthy(_t1005) ? _t1005 : (LtN(runMe_936, 0.05) ? V.True : V.False)))) {
Call(learn_123, V.Undef, me_95, mq_999);
}
if (Truthy((((((oq_1000 is var _t1006 && !Truthy(_t1006) ? _t1006 : (GtN(t_929, 600D) ? V.True : V.False)) is var _t1007 && !Truthy(_t1007) ? _t1007 : (LtN(GetC(oq_1000, "offN", ref _ic940[233]), 6D) ? V.True : V.False)) is var _t1008 && !Truthy(_t1008) ? _t1008 : (LtN(windOp_935, 0.05) ? V.True : V.False)) is var _t1009 && !Truthy(_t1009) ? _t1009 : (((ToNum(t_929) - ToNum(swingO_142)) > 700D) ? V.True : V.False)) is var _t1010 && !Truthy(_t1010) ? _t1010 : (LtN(runOp_937, 0.05) ? V.True : V.False)))) {
Call(learn_123, V.Undef, opp_94, oq_1000);
}
}
{
Tup g_1011 = default;
double k_1012 = 0;
g_1011 = CallT(P_46, V.Undef, ((V)(px_126)), ((V)((TY_52 + 0.11))), ((V)(ZP_55)));
k_1012 = (MESZ_96 / 100D);
InvokeC(me_95, "set", ref _mc958[80], g_1011.Get(0), ((V)(((ToNum(g_1011.Get(1)) - (ToNum(Call(lerp_20, V.Undef, GetI(GetC(MEL_101, "off", ref _ic940[234]), 1), GetI(GetC(ME_98, "off", ref _ic940[235]), 1), wMe_107)) * k_1012)) - ToNum(Call(hopY_121, V.Undef, (true ? V.True : V.False), ((V)(MESZ_96))))))), ((V)(MESZ_96)));
}
{
Tup g_1013 = default;
double k_1014 = 0;
g_1013 = CallT(P_46, V.Undef, ox_129, ((V)((TY_52 + 0.12))), ((V)(ZO_56)));
k_1014 = (OPSZ_97 / 100D);
InvokeC(opp_94, "set", ref _mc958[81], g_1013.Get(0), ((V)(((ToNum(g_1013.Get(1)) - (ToNum(Call(lerp_20, V.Undef, GetI(GetC(OPL_102, "off", ref _ic940[236]), 1), GetI(GetC(OP_99, "off", ref _ic940[237]), 1), wOp_108)) * k_1014)) - ToNum(Call(hopY_121, V.Undef, (false ? V.True : V.False), ((V)(OPSZ_97))))))), ((V)(OPSZ_97)));
}
{
double pan_1015 = 0;
V tr_1016 = default;
pan_1015 = (PAN0_61 - (px_126 * PANK_62));
tr_1016 = ((V)(JsStrBuf.Begin().S("translateX(").V(Call(r2_21, V.Undef, ((V)(((pan_1015 / ToNum(W_44)) * 100D))))).S("%)").End()));
InvokeC(Arr(scene_77, bg_42, oppL_78, tbl_79, GetC(ctx_41, "crl", ref _ic940[242]), fg_43), "forEach", ref _mc958[82], Fn((V _arrowThis1024, int _argc1017, V e_1023, V _a1020, V _a1021, V _a1022, V[] _rest1018) => {
IC[] _ic1025 = _ic;
if (!SEq(GetC(GetC(e_1023, "style", ref _ic1025[238]), "transform", ref _ic1025[239]), tr_1016)) {
SetC(GetC(e_1023, "style", ref _ic1025[240]), "transform", tr_1016, ref _ic1025[241]);
}
return default;
}, 1, "", true));
}
if (Truthy(b_132)) {
Tup s_1026 = default;
double r_1027 = 0;
V lay_1028 = default;
V onT_1029 = default;
double gy_1030 = 0;
Tup g0_1031 = default;
V hk_1032 = default;
s_1026 = CallT(P_46, V.Undef, GetC(b_132, "x", ref _ic940[243]), GetC(b_132, "y", ref _ic940[244]), GetC(b_132, "z", ref _ic940[245]));
r_1027 = Max(3.4, ((BR_54 * ToNum(s_1026.Get(2))) * 1.4));
InvokeC(ball_89, "setAttribute", ref _mc958[83], ((V)("cx")), Call(r2_21, V.Undef, s_1026.Get(0)));
InvokeC(ball_89, "setAttribute", ref _mc958[84], ((V)("cy")), Call(r2_21, V.Undef, s_1026.Get(1)));
InvokeC(ball_89, "setAttribute", ref _mc958[85], ((V)("r")), Call(r2_21, V.Undef, ((V)(r_1027))));
lay_1028 = (GtN(GetC(b_132, "z", ref _ic940[247]), ZN_51) ? ballFar_84 : (GtN(GetC(b_132, "z", ref _ic940[246]), 0.2) ? ballNear_86 : ballBack_87));
if (!SEq(GetC(ball_89, "parentNode", ref _ic940[248]), lay_1028)) {
InvokeC(lay_1028, "appendChild", ref _mc958[86], trail_90);
InvokeC(lay_1028, "appendChild", ref _mc958[87], ball_89);
}
if (!SEq(GetC(ballSh_88, "parentNode", ref _ic940[249]), (GtN(GetC(b_132, "z", ref _ic940[250]), ZN_51) ? tbl_79 : ballNear_86))) {
if (GtN(GetC(b_132, "z", ref _ic940[251]), ZN_51)) {
InvokeC(tbl_79, "insertBefore", ref _mc958[88], ballSh_88, ballFar_84);
} else {
InvokeC(ballNear_86, "insertBefore", ref _mc958[89], ballSh_88, GetC(ballNear_86, "firstChild", ref _ic940[252]));
}
}
onT_1029 = ((((System.Math.Abs(ToNum(GetC(b_132, "x", ref _ic940[253]))) <= TW_48) && GeN(GetC(b_132, "z", ref _ic940[254]), Z0_49)) && LeN(GetC(b_132, "z", ref _ic940[255]), Z1_50)) ? V.True : V.False);
gy_1030 = (Truthy(onT_1029) ? TY_52 : 0D);
g0_1031 = CallT(P_46, V.Undef, GetC(b_132, "x", ref _ic940[256]), ((V)(gy_1030)), GetC(b_132, "z", ref _ic940[257]));
hk_1032 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(b_132, "y", ref _ic940[258])) - gy_1030) / 1D)))), ((V)(0.2)), ((V)(1D)));
InvokeC(ballSh_88, "setAttribute", ref _mc958[90], ((V)("cx")), Call(r2_21, V.Undef, g0_1031.Get(0)));
InvokeC(ballSh_88, "setAttribute", ref _mc958[91], ((V)("cy")), Call(r2_21, V.Undef, g0_1031.Get(1)));
InvokeC(ballSh_88, "setAttribute", ref _mc958[92], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((r_1027 * 1.2) * ToNum(hk_1032))))));
InvokeC(ballSh_88, "setAttribute", ref _mc958[93], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((r_1027 * 0.5) * ToNum(hk_1032))))));
InvokeC(ballSh_88, "setAttribute", ref _mc958[94], ((V)("opacity")), Call(r2_21, V.Undef, ((V)((0.35 * ToNum(hk_1032))))));
PushC(trailPts_145, ref _mc958[95], Arr(s_1026.Get(0), s_1026.Get(1)));
if (GtN(GetLen(trailPts_145), 6D)) {
InvokeC(trailPts_145, "shift", ref _mc958[96]);
}
InvokeC(trail_90, "setAttribute", ref _mc958[99], ((V)("d")), ((V)((string.Equals(phase_138.Str, "play") ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(trailPts_145, "map", ref _mc958[97], Fn((V _arrowThis1040, int _argc1033, V q_1039, V _a1036, V _a1037, V _a1038, V[] _rest1034) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetI(q_1039, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(q_1039, 1))).End()));
}, 1, "", true)), "join", ref _mc958[98], ((V)("L")))).End() : ""))));
}
return default;
}, 2, "update", false)).Put("destroy", Fn((V _self1041, int _argc1042, V _a1044, V _a1045, V _a1046, V _a1047, V[] _rest1043) => {
MC[] _mc1058 = _mc;
IC[] _ic1057 = _ic;
if (_self1041.IsNullish) _self1041 = GlobalV;
InvokeC(Arr(bg_42, GetC(ctx_41, "crl", ref _ic1057[261]), fg_43), "forEach", ref _mc1058[100], Fn((V _arrowThis1055, int _argc1048, V e_1054, V _a1051, V _a1052, V _a1053, V[] _rest1049) => {
IC[] _ic1056 = _ic;
SetC(GetC(e_1054, "style", ref _ic1056[259]), "transform", ((V)("")), ref _ic1056[260]);
return default;
}, 1, "", true));
InvokeC(Arr(me_95, opp_94), "forEach", ref _mc1058[101], Fn((V _arrowThis1066, int _argc1059, V c_1065, V _a1062, V _a1063, V _a1064, V[] _rest1060) => {
IC[] _ic1067 = _ic;
if (Truthy(GetC(c_1065, "I", ref _ic1067[262]))) {
SetC(GetC(c_1065, "I", ref _ic1067[263]), "propFn", V.Null, ref _ic1067[264]);
SetC(GetC(c_1065, "I", ref _ic1067[265]), "propArm", V.Null, ref _ic1067[266]);
SetC(GetC(c_1065, "I", ref _ic1067[267]), "propK", V.Null, ref _ic1067[268]);
}
return default;
}, 1, "", true));
InvokeC(opp_94, "destroy", ref _mc1058[102]);
InvokeC(oppL_78, "remove", ref _mc1058[103]);
InvokeC(tbl_79, "remove", ref _mc1058[104]);
InvokeC(scene_77, "remove", ref _mc1058[105]);
return default;
}, 0, "destroy", false)).V;
InvokeC(ballFarSh_83, "remove", ref _mc542[106]);
Call(newBall_149, V.Undef, ((V)(0D)));
Call(say_148, V.Undef);
return api_156;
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
