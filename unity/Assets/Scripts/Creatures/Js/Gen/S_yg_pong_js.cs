// yg-pong.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_pong_js
    {

        // eo (yg-pong.js:35), called directly
        static double H526(double u_527) { return (1D - ((1D - u_527) * (1D - u_527))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(303);
_mc = NewMC(115);
_sh = new Shape[87];
_ln = new string[][] {
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "transform" },
new string[] { "fill" },
new string[] { "fill", "opacity" },
new string[] { "fill" },
new string[] { "d", "stroke", "stroke-width", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "d", "stroke", "stroke-width" },
new string[] { "d", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "stroke", "stroke-width" },
new string[] { "d", "stroke", "stroke-width" },
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width" },
new string[] { "d", "fill" },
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
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
new string[] { "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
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
MC[] _mc1100 = _mc;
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
InvokeC(YG_16, "add", ref _mc1100[114], NewObj(12).Put("id", ((V)("pong"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Ping-Pong"))).Put("item", ((V)("Ping-Pong Table"))).Put("color", ((V)("#2f9e6f"))).Put("icon", ICON_24).Put("stars", Arr(((V)(100D)), ((V)(160D)), ((V)(220D)))).Put("coinK", ((V)(0.25))).Put("hint", ((V)("Slide left and right to move \u00b7 first to 7"))).Put("how", Arr(((V)("Slide your finger left and right: your creature runs to the ball and swings by itself.")), ((V)("Hit it on the paddle's edge (or while running) to angle your shot.")), ((V)("First to 7 wins. Long rallies pay extra coins!")))).Put("make", Fn((V _self34, int _argc35, V ctx_41, V _a38, V _a39, V _a40, V[] _rest36) => {
MC[] _mc574 = _mc;
IC[] _ic575 = _ic;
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
MC[] _mc196 = _mc;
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
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_164), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"ppSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#5f9fd5\"/><stop offset=\"0.6\" stop-color=\"#9dcff0\"/><stop offset=\"1\" stop-color=\"#d6edf2\"/></linearGradient>").S("<radialGradient id=\"ppSunG\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"ppLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#b2df8a\"/><stop offset=\"1\" stop-color=\"#8ccc66\"/></linearGradient>").S("<linearGradient id=\"ppFence\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c98f58\"/><stop offset=\"1\" stop-color=\"#a8703e\"/></linearGradient>").S("<linearGradient id=\"ppStone\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#d8d0c2\"/><stop offset=\"1\" stop-color=\"#bdb3a2\"/></linearGradient>").S("<radialGradient id=\"ppSun\" cx=\"88%\" cy=\"6%\" r=\"90%\"><stop offset=\"0\" stop-color=\"#fff4c8\" stop-opacity=\"0.4\"/><stop offset=\"1\" stop-color=\"#fff4c8\" stop-opacity=\"0\"/></radialGradient>").S("<filter id=\"ppGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.7\" numOctaves=\"3\" seed=\"8\"/><feColorMatrix values=\"0 0 0 0 0.3  0 0 0 0 0.28  0 0 0 0 0.25  0 0 0 0.5 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").End())), ref _ic179[5]);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[0], _ln[0], ((V)((-160D))), ((V)((-20D))), Add(W_44, ((V)(320D))), ((V)(380D)), ((V)("url(#ppSky)"))), sv_164);
FT_167 = (ToNum(CallT(P_46, V.Undef, ((V)(0D)), ((V)(1.45)), ((V)(GZ_57))).Get(1)) - 142D);
far_168 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)(FT_167)))).S(")").End()))), sv_164);
Invoke(GetC(YG_16, "ST", ref _ic179[6]), "sky", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, sv_164), ((V)(0D)), ((V)(0D)), ((V)(560D)), ((V)(40D)), ((V)(0.9)));
InvokeC(Arr(Arr(((V)(40D)), ((V)(96D)), ((V)(0.7))), Arr(((V)(210D)), ((V)(70D)), ((V)(0.55))), Arr(((V)(430D)), ((V)(104D)), ((V)(0.6))), Arr(((V)((-90D))), ((V)(70D)), ((V)(0.5))), Arr(((V)(620D)), ((V)(80D)), ((V)(0.6))), Arr(((V)(760D)), ((V)(60D)), ((V)(0.5)))), "forEach", ref _mc196[1], Fn((V _arrowThis193, int _argc180, V _a182, V _a183, V _a184, V _a185, V[] _rest181) => {
MC[] _mc195 = _mc;
IC[] _ic194 = _ic;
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
return InvokeC(GetC(YG_16, "ST", ref _ic194[7]), "cloud", ref _mc195[0], sv_164, x_188, y_190, k_192);
}, 1, "", true));
Invoke(GetC(YG_16, "ST", ref _ic179[10]), "trees", far_168, ((V)((-130D))), Add(W_44, ((V)(160D))), ((V)(152D)), ((V)(105D)), ((V)(0.42)), GetC(GetC(YG_16, "ST", ref _ic179[8]), "PALE", ref _ic179[9]), ((V)(11D)));
Invoke(GetC(YG_16, "ST", ref _ic179[13]), "house", far_168, ((V)(40D)), ((V)(150D)), ((V)(0.55)), GetI(GetC(GetC(YG_16, "ST", ref _ic179[11]), "HOUSES", ref _ic179[12]), 0));
Invoke(GetC(YG_16, "ST", ref _ic179[16]), "house", far_168, ((V)(640D)), ((V)(150D)), ((V)(0.5)), GetI(GetC(GetC(YG_16, "ST", ref _ic179[14]), "HOUSES", ref _ic179[15]), 1));
tree_169 = Fn((V _arrowThis209, int _argc197, V x_203, V z_204, V h_205, V r_206, V[] _rest198) => {
IC[] _ic211 = _ic;
Tup a_210 = default;
V c1_207 = default;
V c2_208 = default;
c1_207 = (_argc197 > 4 ? _rest198[0] : V.Undef);
c2_208 = (_argc197 > 5 ? _rest198[1] : V.Undef);
a_210 = CallT(gp_166, V.Undef, x_203, z_204);
Invoke(GetC(YG_16, "ST", ref _ic211[19]), "tree", sv_164, a_210.Get(0), a_210.Get(1), ((V)(((ToNum(Add(h_205, ((V)(1.6)))) * ToNum(a_210.Get(2))) / 200D))), GetC(GetC(YG_16, "ST", ref _ic211[17]), "LIVE", ref _ic211[18]), ((V)(Round(((ToNum(x_203) * 7D) + 50D)))), GetIdx(Arr(((V)("white")), ((V)("apple")), ((V)("pink"))), (System.Math.Abs(Round(ToNum(x_203))) % 3D)));
return default;
}, 6, "", true);
Call(tree_169, V.Undef, ((V)((-2.6))), ((V)((GZ_57 + 1.2))), ((V)(2.2)), ((V)(1D)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_169, V.Undef, ((V)(0.6)), ((V)((GZ_57 + 1.6))), ((V)(2.6)), ((V)(1.1)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_169, V.Undef, ((V)(3.4)), ((V)((GZ_57 + 1D))), ((V)(2D)), ((V)(0.95)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_169, V.Undef, ((V)((-4.8))), ((V)((GZ_57 + 1.4))), ((V)(2.4)), ((V)(1D)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_169, V.Undef, ((V)(5.6)), ((V)((GZ_57 + 1.4))), ((V)(2.3)), ((V)(1D)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_169, V.Undef, ((V)((-7.6))), ((V)((GZ_57 + 1.1))), ((V)(2.1)), ((V)(1D)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_169, V.Undef, ((V)(8.2)), ((V)((GZ_57 + 1.2))), ((V)(2.4)), ((V)(1.05)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(quad_80, V.Undef, Arr(Arr(((V)((-12D))), ((V)(0D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)(0D)), ((V)(GZ_57))), Arr(((V)((-12D))), ((V)(0D)), ((V)(GZ_57)))), Lit(ref _sh[2], _ln[2], ((V)("url(#ppLawn)"))), sv_164);
{
double i_212 = 0;
i_212 = (-12D);
while (true) {
if (!((i_212 <= 12D))) break;
double x0_214 = 0;
x0_214 = (i_212 * 0.8);
Call(quad_80, V.Undef, Arr(Arr(((V)(x0_214)), ((V)(0D)), ((V)((-0.8)))), Arr(((V)((x0_214 + 0.4))), ((V)(0D)), ((V)((-0.8)))), Arr(((V)((x0_214 + 0.4))), ((V)(0D)), ((V)(GZ_57))), Arr(((V)(x0_214)), ((V)(0D)), ((V)(GZ_57)))), Lit(ref _sh[3], _ln[3], ((V)("#ffffff")), ((V)(0.06))), sv_164);
i_212++;
}
}
{
Tup a_215 = default;
Tup b_216 = default;
double fh_217 = 0;
a_215 = CallT(gp_166, V.Undef, ((V)((-10D))), ((V)(GZ_57)));
b_216 = CallT(gp_166, V.Undef, ((V)(10D)), ((V)(GZ_57)));
fh_217 = (1.45 * ToNum(a_215.Get(2)));
Invoke(GetC(YG_16, "ST", ref _ic179[20]), "fence", sv_164, a_215.Get(0), b_216.Get(0), ((V)((ToNum(a_215.Get(1)) - fh_217))), ((V)(fh_217)));
}
Call(quad_80, V.Undef, Arr(Arr(((V)((-10D))), ((V)(0D)), ((V)((GZ_57 - 0.02)))), Arr(((V)(10D)), ((V)(0D)), ((V)((GZ_57 - 0.02)))), Arr(((V)(10D)), ((V)(0D)), ((V)((GZ_57 - 0.5)))), Arr(((V)((-10D))), ((V)(0D)), ((V)((GZ_57 - 0.5))))), Lit(ref _sh[4], _ln[4], ((V)("#7a5a3a"))), sv_164);
{
double sd_218 = 0;
V rnd_219 = default;
sd_218 = 5D;
rnd_219 = Fn((V _arrowThis226, int _argc220, V _a222, V _a223, V _a224, V _a225, V[] _rest221) => {
return ((V)(((sd_218 = (((sd_218 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_227 = 0;
i_227 = 0D;
while (true) {
if (!((i_227 < 110D))) break;
double x_229 = 0;
double z_230 = 0;
Tup a_231 = default;
V k_232 = default;
double h_233 = 0;
x_229 = ((-9.6) + (ToNum(Call(rnd_219, V.Undef)) * 19.2));
z_230 = ((GZ_57 - 0.08) - (ToNum(Call(rnd_219, V.Undef)) * 0.36));
a_231 = CallT(gp_166, V.Undef, ((V)(x_229)), ((V)(z_230)));
k_232 = a_231.Get(2);
h_233 = ((0.18 + (ToNum(Call(rnd_219, V.Undef)) * 0.22)) * ToNum(k_232));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[5], _ln[5], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_231.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_231.Get(1))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.03) * ToNum(k_232)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-h_233) * 0.6))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.01 * ToNum(k_232)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-h_233))))).End())), ((V)("#3f8a34")), ((V)(1.2)), ((V)("none"))), sv_164);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[6], _ln[6], Call(r2_21, V.Undef, Add(a_231.Get(0), ((V)((0.01 * ToNum(k_232)))))), Call(r2_21, V.Undef, ((V)((ToNum(a_231.Get(1)) - h_233)))), Call(r2_21, V.Undef, ((V)(((0.05 * ToNum(k_232)) + 0.6)))), GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#c9a0ff")), ((V)("#ff9a4a"))), (i_227 % 5D))), sv_164);
i_227++;
}
}
}
{
Tup a_234 = default;
V k_235 = default;
V X_236 = default;
V Y_237 = default;
V INK_238 = default;
V P2_239 = default;
JsStrBuf bd_240 = null;
double wx_241 = 0;
double wy_242 = 0;
double ww_243 = 0;
double wh_244 = 0;
a_234 = CallT(gp_166, V.Undef, ((V)((-3.4))), ((V)((GZ_57 - 0.9))));
k_235 = a_234.Get(2);
X_236 = Fn((V _arrowThis252, int _argc245, V v_251, V _a248, V _a249, V _a250, V[] _rest246) => {
return Call(r2_21, V.Undef, Add(a_234.Get(0), ((V)((ToNum(v_251) * ToNum(k_235))))));
}, 1, "", true);
Y_237 = Fn((V _arrowThis260, int _argc253, V v_259, V _a256, V _a257, V _a258, V[] _rest254) => {
return Call(r2_21, V.Undef, ((V)((ToNum(a_234.Get(1)) - (ToNum(v_259) * ToNum(k_235))))));
}, 1, "", true);
INK_238 = GetC(GetC(YG_16, "ST", ref _ic179[21]), "INK", ref _ic179[22]);
P2_239 = GetC(GetC(YG_16, "ST", ref _ic179[23]), "P", ref _ic179[24]);
Call(P2_239, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_236, V.Undef, ((V)((-0.8))))).S(" ").V(Call(Y_237, V.Undef, ((V)(0D)))).S("V").V(Call(Y_237, V.Undef, ((V)(1.7)))).S("H").V(Call(X_236, V.Undef, ((V)(0.8)))).S("V").V(Call(Y_237, V.Undef, ((V)(0D)))).S("Z").End())), ((V)("#cfe3ef")), Lit(ref _sh[7], _ln[7], INK_238, ((V)(1.6))));
bd_240 = JsStrBuf.Local("");
{
double u_261 = 0;
u_261 = (-0.6);
while (true) {
if (!((u_261 < 0.79))) break;
bd_240.S("M").V(Call(X_236, V.Undef, ((V)(u_261)))).S(" ").V(Call(Y_237, V.Undef, ((V)(0.02)))).S("V").V(Call(Y_237, V.Undef, ((V)(1.66))));
u_261 = (u_261 + 0.2);
}
}
Call(P2_239, V.Undef, sv_164, ((V)(bd_240.Str)), ((V)("none")), Lit(ref _sh[8], _ln[8], ((V)("#b3cde0")), ((V)(1D))));
Call(P2_239, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_236, V.Undef, ((V)((-0.86))))).S(" ").V(Call(Y_237, V.Undef, ((V)(1.7)))).S("H").V(Call(X_236, V.Undef, ((V)(0.86)))).S("V").V(Call(Y_237, V.Undef, ((V)(1.6)))).S("H").V(Call(X_236, V.Undef, ((V)((-0.86))))).S("Z").End())), ((V)("#d8691f")), Lit(ref _sh[9], _ln[9], INK_238, ((V)(1.2))));
Call(P2_239, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_236, V.Undef, ((V)((-1D))))).S(" ").V(Call(Y_237, V.Undef, ((V)(1.68)))).S("L").V(Call(X_236, V.Undef, ((V)(0D)))).S(" ").V(Call(Y_237, V.Undef, ((V)(2.38)))).S("L").V(Call(X_236, V.Undef, ((V)(1D)))).S(" ").V(Call(Y_237, V.Undef, ((V)(1.68)))).S("Z").End())), ((V)("#d9826a")), Lit(ref _sh[10], _ln[10], INK_238, ((V)(1.6)), ((V)("round"))));
Call(P2_239, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_236, V.Undef, ((V)((-0.6))))).S(" ").V(Call(Y_237, V.Undef, ((V)(1.86)))).S("H").V(Call(X_236, V.Undef, ((V)(0.6)))).S("M").V(Call(X_236, V.Undef, ((V)((-0.34))))).S(" ").V(Call(Y_237, V.Undef, ((V)(2.04)))).S("H").V(Call(X_236, V.Undef, ((V)(0.34)))).S("M").V(Call(X_236, V.Undef, ((V)((-0.1))))).S(" ").V(Call(Y_237, V.Undef, ((V)(2.2)))).S("H").V(Call(X_236, V.Undef, ((V)(0.1)))).End())), ((V)("none")), Lit(ref _sh[11], _ln[11], ((V)("#e9a28c")), ((V)(1.3)), ((V)("round"))));
Call(P2_239, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_236, V.Undef, ((V)((-0.36))))).S(" ").V(Call(Y_237, V.Undef, ((V)(0D)))).S("V").V(Call(Y_237, V.Undef, ((V)(1.3)))).S("H").V(Call(X_236, V.Undef, ((V)(0.36)))).S("V").V(Call(Y_237, V.Undef, ((V)(0D)))).S("Z").End())), ((V)("#ecdcbc")), Lit(ref _sh[12], _ln[12], ((V)("#6e5236")), ((V)(1.3))));
Call(P2_239, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_236, V.Undef, ((V)(0D)))).S(" ").V(Call(Y_237, V.Undef, ((V)(0.02)))).S("V").V(Call(Y_237, V.Undef, ((V)(1.28)))).S("M").V(Call(X_236, V.Undef, ((V)((-0.33))))).S(" ").V(Call(Y_237, V.Undef, ((V)(0.08)))).S("L").V(Call(X_236, V.Undef, ((V)((-0.03))))).S(" ").V(Call(Y_237, V.Undef, ((V)(1.22)))).S("M").V(Call(X_236, V.Undef, ((V)(0.33)))).S(" ").V(Call(Y_237, V.Undef, ((V)(0.08)))).S("L").V(Call(X_236, V.Undef, ((V)(0.03)))).S(" ").V(Call(Y_237, V.Undef, ((V)(1.22)))).End())), ((V)("none")), Lit(ref _sh[13], _ln[13], ((V)("#b8986a")), ((V)(1.2))));
Call(P2_239, V.Undef, sv_164, Add(InvokeC(GetC(YG_16, "ST", ref _ic179[25]), "C", ref _mc196[2], ((V)((ToNum(a_234.Get(0)) - (0.08 * ToNum(k_235))))), ((V)((ToNum(a_234.Get(1)) - (0.66 * ToNum(k_235))))), ((V)(1.4))), InvokeC(GetC(YG_16, "ST", ref _ic179[26]), "C", ref _mc196[3], Add(a_234.Get(0), ((V)((0.08 * ToNum(k_235))))), ((V)((ToNum(a_234.Get(1)) - (0.66 * ToNum(k_235))))), ((V)(1.4)))), ((V)("#e6b53a")), Lit(ref _sh[14], _ln[14], INK_238, ((V)(0.6))));
wx_241 = (-0.6);
wy_242 = 1.08;
ww_243 = 0.22;
wh_244 = 0.26;
Call(P2_239, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_236, V.Undef, ((V)((wx_241 - 0.1))))).S(" ").V(Call(Y_237, V.Undef, ((V)(wy_242)))).S("h").V(Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_235)))))).S("v").V(Call(r2_21, V.Undef, ((V)((wh_244 * ToNum(k_235)))))).S("h").V(Call(r2_21, V.Undef, ((V)(((-0.08) * ToNum(k_235)))))).S("Z").S("M").V(Call(X_236, V.Undef, ((V)(((wx_241 + ww_243) + 0.02))))).S(" ").V(Call(Y_237, V.Undef, ((V)(wy_242)))).S("h").V(Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_235)))))).S("v").V(Call(r2_21, V.Undef, ((V)((wh_244 * ToNum(k_235)))))).S("h").V(Call(r2_21, V.Undef, ((V)(((-0.08) * ToNum(k_235)))))).S("Z").End())), ((V)("#7cb6d3")), Lit(ref _sh[15], _ln[15], INK_238, ((V)(1D))));
Call(P2_239, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_236, V.Undef, ((V)(wx_241)))).S(" ").V(Call(Y_237, V.Undef, ((V)(wy_242)))).S("h").V(Call(r2_21, V.Undef, ((V)((ww_243 * ToNum(k_235)))))).S("v").V(Call(r2_21, V.Undef, ((V)((wh_244 * ToNum(k_235)))))).S("h").V(Call(r2_21, V.Undef, ((V)(((-ww_243) * ToNum(k_235)))))).S("Z").End())), ((V)("#bfe3f2")), Lit(ref _sh[16], _ln[16], INK_238, ((V)(1D))));
Call(P2_239, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_236, V.Undef, ((V)((wx_241 + (ww_243 / 2D)))))).S(" ").V(Call(Y_237, V.Undef, ((V)(wy_242)))).S("v").V(Call(r2_21, V.Undef, ((V)((wh_244 * ToNum(k_235)))))).S("M").V(Call(X_236, V.Undef, ((V)(wx_241)))).S(" ").V(Call(Y_237, V.Undef, ((V)((wy_242 - (wh_244 / 2D)))))).S("h").V(Call(r2_21, V.Undef, ((V)((ww_243 * ToNum(k_235)))))).End())), ((V)("none")), Lit(ref _sh[17], _ln[17], ((V)("#ffffff")), ((V)(1.4))));
}
{
Tup a_263 = default;
V k_264 = default;
a_263 = CallT(gp_166, V.Undef, ((V)((-1.9))), ((V)((GZ_57 - 0.7))));
k_264 = a_263.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[18], _ln[18], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_263.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_263.Get(1))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_263.Get(1)) - (1.7 * ToNum(k_264))))))).End())), ((V)("#7a5034")), Call(r2_21, V.Undef, ((V)((0.06 * ToNum(k_264)))))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[19], _ln[19], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_263.Get(0)) - (0.2 * ToNum(k_264))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_263.Get(1)) - (1.6 * ToNum(k_264))))))).S("H").V(Call(r2_21, V.Undef, Add(a_263.Get(0), ((V)((0.2 * ToNum(k_264))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_263.Get(1)) - (1.95 * ToNum(k_264))))))).S("L").V(Call(r2_21, V.Undef, a_263.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_263.Get(1)) - (2.15 * ToNum(k_264))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_263.Get(0)) - (0.2 * ToNum(k_264))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_263.Get(1)) - (1.95 * ToNum(k_264))))))).S("Z").End())), ((V)("#e8956a"))), sv_164);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[20], _ln[20], Call(r2_21, V.Undef, a_263.Get(0)), Call(r2_21, V.Undef, ((V)((ToNum(a_263.Get(1)) - (1.82 * ToNum(k_264)))))), Call(r2_21, V.Undef, ((V)((0.05 * ToNum(k_264))))), ((V)("#3a2a20"))), sv_164);
}
{
Tup a_265 = default;
V k_266 = default;
a_265 = CallT(gp_166, V.Undef, ((V)(2.6)), ((V)((GZ_57 - 1D))));
k_266 = a_265.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[21], _ln[21], Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(0)) - (0.3 * ToNum(k_266)))))), Call(r2_21, V.Undef, a_265.Get(1)), Call(r2_21, V.Undef, ((V)((1D * ToNum(k_266))))), Call(r2_21, V.Undef, ((V)((0.2 * ToNum(k_266))))), ((V)("#2a4a20")), ((V)(0.22))), sv_164);
Invoke(GetC(YG_16, "ST", ref _ic179[29]), "tree", sv_164, a_265.Get(0), a_265.Get(1), ((V)((((3.9 * ToNum(k_266)) / 140D) * 1D))), GetC(GetC(YG_16, "ST", ref _ic179[27]), "LIVE", ref _ic179[28]), ((V)(77D)), ((V)("apple")));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[22], _ln[22], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_265.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(1)) - (1.9 * ToNum(k_266))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(0)) - (0.9 * ToNum(k_266))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(1)) - (2D * ToNum(k_266))))))).End())), ((V)("#7a5034")), Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_266)))))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[23], _ln[23], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(0)) - (0.7 * ToNum(k_266))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(1)) - (1.98 * ToNum(k_266))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(1)) - (0.75 * ToNum(k_266))))))).End())), ((V)("#5a5a5a")), ((V)(1D))), sv_164);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[24], _ln[24], Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(0)) - (0.7 * ToNum(k_266)))))), Call(r2_21, V.Undef, ((V)((ToNum(a_265.Get(1)) - (0.6 * ToNum(k_266)))))), Call(r2_21, V.Undef, ((V)((0.22 * ToNum(k_266))))), Call(r2_21, V.Undef, ((V)((0.16 * ToNum(k_266))))), ((V)("none")), ((V)("#2a2a32")), Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_266)))))), sv_164);
}
{
double sd_267 = 0;
V rnd_268 = default;
sd_267 = 9D;
rnd_268 = Fn((V _arrowThis275, int _argc269, V _a271, V _a272, V _a273, V _a274, V[] _rest270) => {
return ((V)(((sd_267 = (((sd_267 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_276 = 0;
i_276 = 0D;
while (true) {
if (!((i_276 < 150D))) break;
double x_278 = 0;
double z_279 = 0;
Tup a_280 = default;
double k_281 = 0;
x_278 = ((-6.5) + (ToNum(Call(rnd_268, V.Undef)) * 13D));
z_279 = ((-0.6) + (ToNum(Call(rnd_268, V.Undef)) * (GZ_57 - 1D)));
a_280 = CallT(gp_166, V.Undef, ((V)(x_278)), ((V)(z_279)));
k_281 = (ToNum(a_280.Get(2)) / 100D);
if ((((System.Math.Abs(x_278) < 1.45) && (z_279 > (-0.05))) && (z_279 < 3.75))) {
goto _cont277;
}
if (NumTruthy((i_276 % 6D))) {
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[25], _ln[25], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_280.Get(0)) - (3D * k_281)))))).S(" ").V(Call(r2_21, V.Undef, a_280.Get(1))).S("q").V(Call(r2_21, V.Undef, ((V)(k_281)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-6D) * k_281))))).S(" ").V(Call(r2_21, V.Undef, ((V)((2D * k_281))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-8D) * k_281))))).S("q").V(Call(r2_21, V.Undef, ((V)((0.5 * k_281))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_281))))).S(" ").V(Call(r2_21, V.Undef, ((V)((1.6 * k_281))))).S(" ").V(Call(r2_21, V.Undef, ((V)((8D * k_281))))).S("q").V(Call(r2_21, V.Undef, ((V)(k_281)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-5D) * k_281))))).S(" ").V(Call(r2_21, V.Undef, ((V)((3D * k_281))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-7D) * k_281))))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.6) * k_281))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_281))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.4 * k_281))))).S(" ").V(Call(r2_21, V.Undef, ((V)((7D * k_281))))).S("Z").End())), ((V)("#5fae46"))), sv_164);
} else {
{
double j_282 = 0;
j_282 = 0D;
while (true) {
if (!((j_282 < 5D))) break;
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[26], _ln[26], Call(r2_21, V.Undef, Add(a_280.Get(0), ((V)(((FdLibm.Cos((j_282 * 1.2566)) * 2.4) * k_281))))), Call(r2_21, V.Undef, Add(a_280.Get(1), ((V)(((FdLibm.Sin((j_282 * 1.2566)) * 1.4) * k_281))))), Call(r2_21, V.Undef, ((V)((1.8 * k_281)))), ((V)("#ffffff"))), sv_164);
j_282++;
}
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[27], _ln[27], Call(r2_21, V.Undef, a_280.Get(0)), Call(r2_21, V.Undef, a_280.Get(1)), Call(r2_21, V.Undef, ((V)((1.2 * k_281)))), ((V)("#ffc93a"))), sv_164);
}
_cont277: ;
i_276++;
}
}
}
Call(quad_80, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0.001)), ((V)(3.75)))), Lit(ref _sh[28], _ln[28], ((V)("url(#ppStone)"))), sv_164);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[29], _ln[29], ((V)((-160D))), ((V)(150D)), Add(W_44, ((V)(320D))), ((V)((ToNum(H_45) - 150D))), ((V)("#ffffff")), ((V)("url(#ppGrain)")), ((V)("url(#ppPatioC)")), ((V)(0.8))), sv_164);
{
V cp_284 = default;
cp_284 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[30], _ln[30], ((V)("ppPatioC"))), InvokeC(sv_164, "querySelector", ref _mc196[4], ((V)("defs"))));
Call(quad_80, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0D)), ((V)(3.75)))), NewObj(0).V, cp_284);
}
{
V g_285 = default;
g_285 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[31], _ln[31], ((V)("#9c917f")), ((V)(1.1)), ((V)(0.85))), sv_164);
{
double z_286 = 0;
double r_287 = 0;
z_286 = (-0.05);
r_287 = 0D;
while (true) {
if (!((z_286 < 3.75))) break;
Call(line_81, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.002)), ((V)(z_286))), Arr(((V)(1.45)), ((V)(0.002)), ((V)(z_286)))), NewObj(0).V, g_285);
{
double x_289 = 0;
x_289 = ((-1.45) + (NumTruthy((r_287 % 2D)) ? 0.3 : 0D));
while (true) {
if (!((x_289 < 1.45))) break;
Call(line_81, V.Undef, Arr(Arr(((V)(x_289)), ((V)(0.002)), ((V)(z_286))), Arr(((V)(x_289)), ((V)(0.002)), ((V)(Min(3.75, (z_286 + 0.42)))))), NewObj(0).V, g_285);
x_289 = (x_289 + 0.6);
}
}
z_286 = (z_286 + 0.42);
r_287++;
}
}
}
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(0.5))), Arr(((V)(0.9)), ((V)(2.9))), Arr(((V)((-0.3))), ((V)(3.4))), Arr(((V)(1.25)), ((V)(1.2)))), "forEach", ref _mc196[5], Fn((V _arrowThis302, int _argc291, V _a293, V _a294, V _a295, V _a296, V[] _rest292) => {
Tup a_303 = default;
V k_304 = default;
V x_299 = default;
V z_301 = default;
{ V _t297 = ListOf(_a293);
{ V _t298 = GetIdx(_t297, 0D);
x_299 = _t298; }
{ V _t300 = GetIdx(_t297, 1D);
z_301 = _t300; }
}
a_303 = CallT(gp_166, V.Undef, x_299, z_301);
k_304 = a_303.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[32], _ln[32], Call(r2_21, V.Undef, a_303.Get(0)), Call(r2_21, V.Undef, a_303.Get(1)), Call(r2_21, V.Undef, ((V)((0.12 * ToNum(k_304))))), Call(r2_21, V.Undef, ((V)((0.03 * ToNum(k_304))))), ((V)("#6f9a4a")), ((V)(0.5))), sv_164);
return default;
}, 1, "", true));
Call(quad_80, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.02)))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.02))))), Lit(ref _sh[33], _ln[33], ((V)("#a89e8c"))), sv_164);
Call(quad_80, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.8))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.8)))), Lit(ref _sh[34], _ln[34], ((V)("#a89e8c"))), sv_164);
Call(quad_80, V.Undef, Arr(Arr(((V)(((-TW_48) + 0D))), ((V)(0.004)), ((V)((Z0_49 + 0.35)))), Arr(((V)((TW_48 + 0.25))), ((V)(0.004)), ((V)((Z0_49 + 0.35)))), Arr(((V)((TW_48 + 0.45))), ((V)(0.004)), ((V)((Z1_50 - 0.1)))), Arr(((V)(((-TW_48) + 0.2))), ((V)(0.004)), ((V)((Z1_50 - 0.1))))), Lit(ref _sh[35], _ln[35], ((V)("#2a2018")), ((V)(0.22))), sv_164);
InvokeC(Arr(Arr(((V)((-1.3))), ((V)(3.55))), Arr(((V)(1.3)), ((V)(3.55)))), "forEach", ref _mc196[16], Fn((V _arrowThis317, int _argc305, V _a307, V pi_311, V _a309, V _a310, V[] _rest306) => {
MC[] _mc339 = _mc;
IC[] _ic324 = _ic;
Tup a_318 = default;
V k_319 = default;
V INK_320 = default;
V P2_321 = default;
V C_322 = default;
V bl_323 = default;
V x_314 = default;
V z_316 = default;
{ V _t312 = ListOf(_a307);
{ V _t313 = GetIdx(_t312, 0D);
x_314 = _t313; }
{ V _t315 = GetIdx(_t312, 1D);
z_316 = _t315; }
}
a_318 = CallT(gp_166, V.Undef, x_314, z_316);
k_319 = a_318.Get(2);
INK_320 = GetC(GetC(YG_16, "ST", ref _ic324[30]), "INK", ref _ic324[31]);
P2_321 = GetC(GetC(YG_16, "ST", ref _ic324[32]), "P", ref _ic324[33]);
C_322 = GetC(GetC(YG_16, "ST", ref _ic324[34]), "C", ref _ic324[35]);
bl_323 = Arr(Arr(((V)((-0.12))), ((V)((-0.48))), ((V)(0.14))), Arr(((V)(0.11)), ((V)((-0.5))), ((V)(0.14))), Arr(((V)(0D)), ((V)((-0.64))), ((V)(0.15))), Arr(((V)((-0.05))), ((V)((-0.38))), ((V)(0.12))), Arr(((V)(0.09)), ((V)((-0.38))), ((V)(0.11))));
Call(P2_321, V.Undef, sv_164, InvokeC(InvokeC(bl_323, "map", ref _mc339[6], Fn((V _arrowThis338, int _argc325, V _a327, V _a328, V _a329, V _a330, V[] _rest326) => {
V dx_333 = default;
V dy_335 = default;
V r_337 = default;
{ V _t331 = ListOf(_a327);
{ V _t332 = GetIdx(_t331, 0D);
dx_333 = _t332; }
{ V _t334 = GetIdx(_t331, 1D);
dy_335 = _t334; }
{ V _t336 = GetIdx(_t331, 2D);
r_337 = _t336; }
}
return Call(C_322, V.Undef, Add(a_318.Get(0), ((V)((ToNum(dx_333) * ToNum(k_319))))), Add(a_318.Get(1), ((V)((ToNum(dy_335) * ToNum(k_319))))), ((V)(((ToNum(r_337) * ToNum(k_319)) + 1.4))));
}, 1, "", true)), "join", ref _mc339[7], ((V)(""))), INK_320);
Call(P2_321, V.Undef, sv_164, InvokeC(InvokeC(bl_323, "map", ref _mc339[8], Fn((V _arrowThis353, int _argc340, V _a342, V _a343, V _a344, V _a345, V[] _rest341) => {
V dx_348 = default;
V dy_350 = default;
V r_352 = default;
{ V _t346 = ListOf(_a342);
{ V _t347 = GetIdx(_t346, 0D);
dx_348 = _t347; }
{ V _t349 = GetIdx(_t346, 1D);
dy_350 = _t349; }
{ V _t351 = GetIdx(_t346, 2D);
r_352 = _t351; }
}
return Call(C_322, V.Undef, Add(a_318.Get(0), ((V)((ToNum(dx_348) * ToNum(k_319))))), Add(a_318.Get(1), ((V)((ToNum(dy_350) * ToNum(k_319))))), ((V)((ToNum(r_352) * ToNum(k_319)))));
}, 1, "", true)), "join", ref _mc339[9], ((V)(""))), ((V)("#3f9e37")));
Call(P2_321, V.Undef, sv_164, InvokeC(InvokeC(bl_323, "map", ref _mc339[10], Fn((V _arrowThis367, int _argc354, V _a356, V _a357, V _a358, V _a359, V[] _rest355) => {
V dx_362 = default;
V dy_364 = default;
V r_366 = default;
{ V _t360 = ListOf(_a356);
{ V _t361 = GetIdx(_t360, 0D);
dx_362 = _t361; }
{ V _t363 = GetIdx(_t360, 1D);
dy_364 = _t363; }
{ V _t365 = GetIdx(_t360, 2D);
r_366 = _t365; }
}
return Call(C_322, V.Undef, Add(a_318.Get(0), ((V)(((ToNum(dx_362) - 0.03) * ToNum(k_319))))), Add(a_318.Get(1), ((V)(((ToNum(dy_364) - 0.03) * ToNum(k_319))))), ((V)(((ToNum(r_366) * ToNum(k_319)) * 0.72))));
}, 1, "", true)), "join", ref _mc339[11], ((V)(""))), ((V)("#6cc24f")));
Call(P2_321, V.Undef, sv_164, InvokeC(InvokeC(InvokeC(bl_323, "filter", ref _mc339[12], Fn((V _arrowThis390, int _argc382, V __388, V i_389, V _a386, V _a387, V[] _rest383) => {
return (((ToNum(i_389) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true)), "map", ref _mc339[13], Fn((V _arrowThis381, int _argc368, V _a370, V _a371, V _a372, V _a373, V[] _rest369) => {
V dx_376 = default;
V dy_378 = default;
V r_380 = default;
{ V _t374 = ListOf(_a370);
{ V _t375 = GetIdx(_t374, 0D);
dx_376 = _t375; }
{ V _t377 = GetIdx(_t374, 1D);
dy_378 = _t377; }
{ V _t379 = GetIdx(_t374, 2D);
r_380 = _t379; }
}
return Call(C_322, V.Undef, Add(a_318.Get(0), ((V)(((ToNum(dx_376) - 0.06) * ToNum(k_319))))), Add(a_318.Get(1), ((V)(((ToNum(dy_378) - 0.06) * ToNum(k_319))))), ((V)(((ToNum(r_380) * ToNum(k_319)) * 0.3))));
}, 1, "", true)), "join", ref _mc339[14], ((V)(""))), ((V)("#aee87c")));
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.56)))), Arr(((V)(0.1)), ((V)((-0.6)))), Arr(((V)(0.02)), ((V)((-0.44)))), Arr(((V)((-0.14))), ((V)((-0.4))))), "forEach", ref _mc339[15], Fn((V _arrowThis403, int _argc391, V _a393, V i_397, V _a395, V _a396, V[] _rest392) => {
V fx_404 = default;
V fy_405 = default;
double fr_406 = 0;
V col_407 = default;
JsStrBuf f_408 = null;
V dx_400 = default;
V dy_402 = default;
{ V _t398 = ListOf(_a393);
{ V _t399 = GetIdx(_t398, 0D);
dx_400 = _t399; }
{ V _t401 = GetIdx(_t398, 1D);
dy_402 = _t401; }
}
fx_404 = Add(a_318.Get(0), ((V)((ToNum(dx_400) * ToNum(k_319)))));
fy_405 = Add(a_318.Get(1), ((V)((ToNum(dy_402) * ToNum(k_319)))));
fr_406 = ((0.022 * ToNum(k_319)) + 0.6);
col_407 = GetK(Arr(((V)((Truthy(pi_311) ? "#ffd1e8" : "#fff3a8"))), ((V)("#ffffff")), ((V)((Truthy(pi_311) ? "#fff3a8" : "#ffd1e8"))), ((V)("#d9c8ff"))), i_397);
f_408 = JsStrBuf.Local("");
{
double j_409 = 0;
j_409 = 0D;
while (true) {
if (!((j_409 < 5D))) break;
f_408.V(Call(C_322, V.Undef, Add(fx_404, ((V)(((FdLibm.Cos((j_409 * 1.2566)) * fr_406) * 1.3)))), Add(fy_405, ((V)(((FdLibm.Sin((j_409 * 1.2566)) * fr_406) * 1.3)))), ((V)(fr_406))));
j_409++;
}
}
Call(P2_321, V.Undef, sv_164, ((V)(f_408.Str)), col_407, Lit(ref _sh[36], _ln[36], INK_320, ((V)(0.5))));
Call(P2_321, V.Undef, sv_164, Call(C_322, V.Undef, fx_404, fy_405, ((V)((fr_406 * 0.7)))), ((V)("#ffb84a")));
return default;
}, 2, "", true));
Call(P2_321, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_318.Get(0)) - (0.16 * ToNum(k_319))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_318.Get(1)) - (0.3 * ToNum(k_319))))))).S("H").V(Call(r2_21, V.Undef, Add(a_318.Get(0), ((V)((0.16 * ToNum(k_319))))))).S("L").V(Call(r2_21, V.Undef, Add(a_318.Get(0), ((V)((0.12 * ToNum(k_319))))))).S(" ").V(Call(r2_21, V.Undef, a_318.Get(1))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(a_318.Get(0)) - (0.12 * ToNum(k_319))))))).S("Z").End())), ((V)("#d9826a")), Lit(ref _sh[37], _ln[37], INK_320, ((V)(1.4)), ((V)("round"))));
Call(P2_321, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_318.Get(0)) - (0.19 * ToNum(k_319))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_318.Get(1)) - (0.38 * ToNum(k_319))))))).S("H").V(Call(r2_21, V.Undef, Add(a_318.Get(0), ((V)((0.19 * ToNum(k_319))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_318.Get(1)) - (0.29 * ToNum(k_319))))))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(a_318.Get(0)) - (0.19 * ToNum(k_319))))))).S("Z").End())), ((V)("#c56a4f")), Lit(ref _sh[38], _ln[38], INK_320, ((V)(1.4)), ((V)("round"))));
Call(P2_321, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_318.Get(0)) - (0.1 * ToNum(k_319))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_318.Get(1)) - (0.24 * ToNum(k_319))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_318.Get(0)) - (0.08 * ToNum(k_319))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_318.Get(1)) - (0.05 * ToNum(k_319))))))).End())), ((V)("none")), Lit(ref _sh[39], _ln[39], ((V)("#e9a28c")), ((V)(1.6)), ((V)("round"))));
return default;
}, 2, "", true));
{
Tup a_411 = default;
V k_412 = default;
V INK_413 = default;
V P2_414 = default;
V X_415 = default;
V Y_416 = default;
a_411 = CallT(gp_166, V.Undef, ((V)(1.75)), ((V)(2.4)));
k_412 = a_411.Get(2);
INK_413 = GetC(GetC(YG_16, "ST", ref _ic179[36]), "INK", ref _ic179[37]);
P2_414 = GetC(GetC(YG_16, "ST", ref _ic179[38]), "P", ref _ic179[39]);
X_415 = Fn((V _arrowThis424, int _argc417, V v_423, V _a420, V _a421, V _a422, V[] _rest418) => {
return Call(r2_21, V.Undef, Add(a_411.Get(0), ((V)((ToNum(v_423) * ToNum(k_412))))));
}, 1, "", true);
Y_416 = Fn((V _arrowThis432, int _argc425, V v_431, V _a428, V _a429, V _a430, V[] _rest426) => {
return Call(r2_21, V.Undef, ((V)((ToNum(a_411.Get(1)) - (ToNum(v_431) * ToNum(k_412))))));
}, 1, "", true);
Call(P2_414, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_415, V.Undef, ((V)((-0.07))))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.24)))).S("Q").V(Call(X_415, V.Undef, ((V)(0D)))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.4)))).S(" ").V(Call(X_415, V.Undef, ((V)(0.07)))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.24)))).End())), ((V)("none")), Lit(ref _sh[40], _ln[40], INK_413, Call(r2_21, V.Undef, ((V)(((0.035 * ToNum(k_412)) + 2.2)))), ((V)("round"))));
Call(P2_414, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_415, V.Undef, ((V)((-0.07))))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.24)))).S("Q").V(Call(X_415, V.Undef, ((V)(0D)))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.4)))).S(" ").V(Call(X_415, V.Undef, ((V)(0.07)))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.24)))).End())), ((V)("none")), Lit(ref _sh[41], _ln[41], ((V)("#4fa8e8")), Call(r2_21, V.Undef, ((V)((0.035 * ToNum(k_412))))), ((V)("round"))));
Call(P2_414, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_415, V.Undef, ((V)(0.1)))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.08)))).S("L").V(Call(X_415, V.Undef, ((V)(0.3)))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.26)))).End())), ((V)("none")), Lit(ref _sh[42], _ln[42], INK_413, Call(r2_21, V.Undef, ((V)(((0.04 * ToNum(k_412)) + 2.2)))), ((V)("round"))));
Call(P2_414, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_415, V.Undef, ((V)(0.1)))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.08)))).S("L").V(Call(X_415, V.Undef, ((V)(0.3)))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.26)))).End())), ((V)("none")), Lit(ref _sh[43], _ln[43], ((V)("#4fa8e8")), Call(r2_21, V.Undef, ((V)((0.04 * ToNum(k_412))))), ((V)("round"))));
Call(P2_414, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_415, V.Undef, ((V)(0.27)))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.22)))).S("L").V(Call(X_415, V.Undef, ((V)(0.35)))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.33)))).S("L").V(Call(X_415, V.Undef, ((V)(0.38)))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.25)))).S("Z").End())), ((V)("#ffcf33")), Lit(ref _sh[44], _ln[44], INK_413, ((V)(1D)), ((V)("round"))));
Call(P2_414, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_415, V.Undef, ((V)((-0.14))))).S(" ").V(Call(Y_416, V.Undef, ((V)(0D)))).S("V").V(Call(Y_416, V.Undef, ((V)(0.18)))).S("Q").V(Call(X_415, V.Undef, ((V)((-0.14))))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.25)))).S(" ").V(Call(X_415, V.Undef, ((V)((-0.07))))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.25)))).S("H").V(Call(X_415, V.Undef, ((V)(0.07)))).S("Q").V(Call(X_415, V.Undef, ((V)(0.14)))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.25)))).S(" ").V(Call(X_415, V.Undef, ((V)(0.14)))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.18)))).S("V").V(Call(Y_416, V.Undef, ((V)(0D)))).S("Z").End())), ((V)("#4fa8e8")), Lit(ref _sh[45], _ln[45], INK_413, ((V)(1.4)), ((V)("round"))));
Call(P2_414, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_415, V.Undef, ((V)((-0.14))))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.06)))).S("H").V(Call(X_415, V.Undef, ((V)(0.14)))).End())), ((V)("none")), Lit(ref _sh[46], _ln[46], ((V)("#2f78b8")), ((V)(1.2))));
Call(P2_414, V.Undef, sv_164, ((V)(JsStrBuf.Begin().S("M").V(Call(X_415, V.Undef, ((V)((-0.09))))).S(" ").V(Call(Y_416, V.Undef, ((V)(0.08)))).S("V").V(Call(Y_416, V.Undef, ((V)(0.19)))).End())), ((V)("none")), Lit(ref _sh[47], _ln[47], ((V)("#bfe3ff")), Call(r2_21, V.Undef, ((V)(((0.025 * ToNum(k_412)) + 0.6)))), ((V)("round"))));
}
return default;
}, 1, "drawScene", false);
newBall_149 = Fn((V _self433, int _argc434, V who_440, V _a437, V _a438, V _a439, V[] _rest435) => {
MC[] _mc441 = _mc;
if (_self433.IsNullish) _self433 = GlobalV;
b_132 = Lit(ref _sh[48], _ln[48], (Truthy(who_440) ? Call(faceOp_117, V.Undef) : Call(faceMe_116, V.Undef)), ((V)((TY_52 + 0.3))), ((V)((Truthy(who_440) ? (ZO_56 - 0.02) : (ZP_55 + 0.02)))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-1D))));
phase_138.Set("serve");
ph0_139 = tNow_140;
serve_136 = who_440;
if (!(Truthy(who_440))) {
InvokeC(ctx_41, "hint", ref _mc441[17], ((V)("Tap to serve \u00b7 slide to move")));
}
return default;
}, 1, "newBall", false);
send_150 = Fn((V _self442, int _argc443, V from_449, V lx_450, V lz_451, V _a448, V[] _rest444) => {
IC[] _ic456 = _ic;
double T_452 = 0;
if (_self442.IsNullish) _self442 = GlobalV;
T_452 = (Max(0.4, (0.62 - (rally_134 * 0.01))) * (Truthy(from_449) ? 1.05 : 1D));
{
double i_453 = 0;
i_453 = 0D;
while (true) {
if (!((i_453 < 12D))) break;
double tn_455 = 0;
SetC(b_132, "vx", ((V)(((ToNum(lx_450) - ToNum(GetC(b_132, "x", ref _ic456[40]))) / T_452))), ref _ic456[41]);
SetC(b_132, "vz", ((V)(((ToNum(lz_451) - ToNum(GetC(b_132, "z", ref _ic456[42]))) / T_452))), ref _ic456[43]);
SetC(b_132, "vy", ((V)(((((TY_52 + BR_54) - ToNum(GetC(b_132, "y", ref _ic456[44]))) + (((0.5 * G_47) * T_452) * T_452)) / T_452))), ref _ic456[45]);
tn_455 = ((ZN_51 - ToNum(GetC(b_132, "z", ref _ic456[46]))) / ToNum(GetC(b_132, "vz", ref _ic456[47])));
if ((!(((tn_455 > 0D) && (tn_455 < T_452))) || ((ToNum(Add(GetC(b_132, "y", ref _ic456[48]), ((V)((ToNum(GetC(b_132, "vy", ref _ic456[49])) * tn_455))))) - (((0.5 * G_47) * tn_455) * tn_455)) >= (((TY_52 + NH_53) + BR_54) + 0.03)))) {
break;
}
T_452 = (T_452 * 1.1);
i_453++;
}
}
SetC(b_132, "bounces", ((V)(0D)), ref _ic456[50]);
SetC(b_132, "side", from_449, ref _ic456[51]);
lastHit_143 = from_449;
return default;
}, 3, "send", false);
hitByMe_151 = Fn((V _self457, int _argc458, V sv_464, V _a461, V _a462, V _a463, V[] _rest459) => {
MC[] _mc470 = _mc;
IC[] _ic469 = _ic;
V off_465 = default;
V lx_466 = default;
double lz_467 = 0;
Tup s_468 = default;
if (_self457.IsNullish) _self457 = GlobalV;
off_465 = (Truthy(sv_464) ? ((V)(0D)) : Call(cl_19, V.Undef, ((V)(((ToNum(GetC(b_132, "x", ref _ic469[52])) - ToNum(pxT_127)) / ToNum(Add(Add(Call(dMe_114, V.Undef, ((V)((GeN(wMe_107, 0.5) ? 1D : (-1D))))), ((V)(RP_66))), ((V)(ASSIST_67))))))), ((V)((-1D))), ((V)(1D))));
lx_466 = Call(cl_19, V.Undef, Add(Add(Add(GetC(b_132, "x", ref _ic469[53]), ((V)((ToNum(off_465) * 0.45)))), ((V)((ToNum(Call(cl_19, V.Undef, ((V)(pv_128)), ((V)((-3D))), ((V)(3D)))) * 0.18)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic469[54]), "random", ref _mc470[18])) - 0.5) * 0.06)))), ((V)(((-TW_48) + 0.06))), ((V)((TW_48 - 0.06))));
lz_467 = (2.25 + (ToNum(InvokeC(GV("Math", ref _ic469[55]), "random", ref _mc470[19])) * 0.5));
Call(send_150, V.Undef, ((V)(0D)), lx_466, ((V)(lz_467)));
rally_134++;
myHitAt_125 = tNow_140;
opSide_111 = 0D;
if (((ToNum(tNow_140) - ToNum(swingP_141)) > 250D)) {
swingP_141 = tNow_140;
}
InvokeC(SFX_23, "pop", ref _mc470[20]);
s_468 = CallT(P_46, V.Undef, GetC(b_132, "x", ref _ic469[56]), GetC(b_132, "y", ref _ic469[57]), GetC(b_132, "z", ref _ic469[58]));
Invoke(ctx_41, "burst", s_468.Get(0), s_468.Get(1), ((V)("spark")), ((V)(5D)), Lit(ref _sh[49], _ln[49], ((V)(70D)), ((V)(0.35))));
if (((rally_134 > 1D) && ((rally_134 % 5D) == 0D))) {
InvokeC(ctx_41, "toast", ref _mc470[21], ((V)(JsStrBuf.Begin().S("Rally ").N(rally_134).S("!").End())), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.3))), ((V)("#ffe36e")));
if (Truthy(Get(YG_16, "pay"))) Invoke(Get(YG_16, "pay"), "hit", ((V)(1D)), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.3 + 26D))));
}
return default;
}, 1, "hitByMe", false);
hitByOpp_152 = Fn((V _self471, int _argc472, V _a474, V _a475, V _a476, V _a477, V[] _rest473) => {
MC[] _mc485 = _mc;
IC[] _ic484 = _ic;
double away_478 = 0;
double aim_479 = 0;
double lz_480 = 0;
double kx_481 = 0;
V lx_482 = default;
V xc_483 = default;
if (_self471.IsNullish) _self471 = GlobalV;
away_478 = ((System.Math.Abs(px_126) < 0.25) ? (LtN(InvokeC(GV("Math", ref _ic484[59]), "random", ref _mc485[22]), 0.5) ? (-1D) : 1D) : (-Sign(px_126)));
aim_479 = (Lt(InvokeC(GV("Math", ref _ic484[62]), "random", ref _mc485[25]), skill_144) ? (away_478 * (0.3 + (ToNum(InvokeC(GV("Math", ref _ic484[60]), "random", ref _mc485[23])) * 0.25))) : ((ToNum(InvokeC(GV("Math", ref _ic484[61]), "random", ref _mc485[24])) - 0.5) * 0.7));
lz_480 = (0.8 + (ToNum(InvokeC(GV("Math", ref _ic484[63]), "random", ref _mc485[26])) * 0.55));
kx_481 = ((ToNum(GetC(b_132, "z", ref _ic484[64])) - ZP_55) / (ToNum(GetC(b_132, "z", ref _ic484[65])) - lz_480));
lx_482 = Call(cl_19, V.Undef, ((V)(aim_479)), ((V)(((-TW_48) + 0.08))), ((V)((TW_48 - 0.08))));
xc_483 = Add(GetC(b_132, "x", ref _ic484[66]), ((V)(((ToNum(lx_482) - ToNum(GetC(b_132, "x", ref _ic484[67]))) * kx_481))));
if ((System.Math.Abs(ToNum(xc_483)) > XCM_69)) {
lx_482 = Add(GetC(b_132, "x", ref _ic484[68]), ((V)((((Sign(ToNum(xc_483)) * XCM_69) - ToNum(GetC(b_132, "x", ref _ic484[69]))) / kx_481))));
}
Call(send_150, V.Undef, ((V)(1D)), Call(cl_19, V.Undef, lx_482, ((V)(((-TW_48) + 0.08))), ((V)((TW_48 - 0.08)))), ((V)(lz_480)));
rally_134++;
if (((ToNum(tNow_140) - ToNum(swingO_142)) > 250D)) {
swingO_142 = tNow_140;
}
InvokeC(SFX_23, "tap", ref _mc485[27]);
return default;
}, 0, "hitByOpp", false);
point_153 = Fn((V _self486, int _argc487, V win_493, V why_494, V _a491, V _a492, V[] _rest488) => {
MC[] _mc496 = _mc;
if (_self486.IsNullish) _self486 = GlobalV;
if (string.Equals(phase_138.Str, "point")) {
return default;
}
phase_138.Set("point");
ph0_139 = tNow_140;
IncK(pts_133, ((V)((Truthy(win_493) ? 0D : 1D))), 1D, false);
best_135 = Max(best_135, rally_134);
Call(say_148, V.Undef);
if (Truthy(win_493)) {
Invoke(ctx_41, "add", ((V)(10D)), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.42))), (why_494 is var _t495 && Truthy(_t495) ? _t495 : ((V)("Point!"))), ((V)("#ffe36e")));
if (Truthy(Get(YG_16, "pay"))) Invoke(Get(YG_16, "pay"), "hit", ((V)(0D)), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.42 + 26D))));   // (2026-12-23, the user: 2 coins each)
InvokeC(SFX_23, "score", ref _mc496[28]);
InvokeC(me_95, "play", ref _mc496[29], ((V)("happy")));
InvokeC(opp_94, "play", ref _mc496[30], CRY_74);
} else {
InvokeC(ctx_41, "toast", ref _mc496[31], (why_494 is var _t497 && Truthy(_t497) ? _t497 : ((V)(JsStrBuf.Begin().S("Point ").V(okName_93).End()))), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.42))), ((V)("#ffffff")));
InvokeC(SFX_23, "miss", ref _mc496[32]);
InvokeC(me_95, "play", ref _mc496[33], CRY_74);
InvokeC(opp_94, "play", ref _mc496[34], ((V)("happy")));
}
ptWin_112 = (!(!(Truthy(win_493))) ? V.True : V.False);
ptIdle_113 = 0D;
rally_134 = 0D;
skill_144 = Call(cl_19, V.Undef, ((V)(((0.5 + ((ToNum(GetI(pts_133, 0)) - ToNum(GetI(pts_133, 1))) * 0.06)) + (ToNum(Add(GetI(pts_133, 0), GetI(pts_133, 1))) * 0.015)))), ((V)(0.4)), ((V)(0.85)));
return default;
}, 2, "point", false);
swingPose_154 = Fn((V _self498, int _argc499, V wind_505, V since_506, V q_507, V _a504, V[] _rest500) => {
V R_508 = default;
V Bk_509 = default;
V Ht_510 = default;
V mix_511 = default;
V p_512 = default;
if (_self498.IsNullish) _self498 = GlobalV;
R_508 = Lit(ref _sh[50], _ln[50], ((V)(92D)), ((V)(2D)), ((V)(0D)), ((V)(0D)), ((V)(0.2)), ((V)(0D)), ((V)(0.03)), ((V)(0D)), ((V)(10D)));
Bk_509 = Lit(ref _sh[51], _ln[51], ((V)(80D)), ((V)(7D)), ((V)(2D)), ((V)((-9D))), ((V)((-0.4))), ((V)(0D)), ((V)(0.06)), ((V)(14D)), ((V)(35D)));
Ht_510 = Lit(ref _sh[52], _ln[52], ((V)(96D)), ((V)((-2D))), ((V)((-1D))), ((V)(11D)), ((V)(0.9)), ((V)(0.6)), ((V)((-0.02))), ((V)((-18D))), ((V)((-5D))));
mix_511 = Fn((V _arrowThis522, int _argc513, V A_519, V B2_520, V u_521, V _a518, V[] _rest514) => {
V o_523 = default;
o_523 = NewObj(0).V;
{
foreach (V _k524 in ForInKeys(A_519)) {
V k_525 = default;
k_525 = _k524;
SetK(o_523, k_525, Call(lerp_20, V.Undef, GetK(A_519, k_525), GetK(B2_520, k_525), u_521));
}
}
return o_523;
return default;
}, 3, "", true);
p_512 = Call(mix_511, V.Undef, R_508, Bk_509, Call(SM_58, V.Undef, wind_505));
if ((GeN(since_506, 0D) && LtN(since_506, 560D))) {
if (LtN(since_506, 110D)) {
p_512 = Call(mix_511, V.Undef, p_512, Ht_510, ((V)(H526((ToNum(since_506) / 110D)))));
} else {
if (LtN(since_506, 260D)) {
p_512 = Ht_510;
} else {
p_512 = Call(mix_511, V.Undef, Ht_510, R_508, Call(SM_58, V.Undef, ((V)(((ToNum(since_506) - 260D) / 300D)))));
}
}
}
return p_512;
return default;
}, 3, "swingPose", false);
poseCreature_155 = Fn((V _self528, int _argc529, V c_535, V Q_536, V QL_537, V w_538, V[] _rest530) => {
MC[] _mc565 = _mc;
IC[] _ic549 = _ic;
V E_546 = default;
double sd_547 = 0;
V y_548 = default;
V p_539 = default;
V run_540 = default;
V dt_541 = default;
V spin_542 = default;
V yaw0_543 = default;
V extra_544 = default;
V amt_545 = default;
if (_self528.IsNullish) _self528 = GlobalV;
p_539 = (_argc529 > 4 ? _rest530[0] : V.Undef);
run_540 = (_argc529 > 5 ? _rest530[1] : V.Undef);
dt_541 = (_argc529 > 6 ? _rest530[2] : V.Undef);
spin_542 = (_argc529 > 7 ? _rest530[3] : V.Undef);
yaw0_543 = (_argc529 > 8 ? _rest530[4] : V.Undef);
extra_544 = (_argc529 > 9 ? _rest530[5] : V.Undef);
amt_545 = (_argc529 > 10 ? _rest530[6] : V.Undef);
E_546 = Object_assign(Lit(ref _sh[53], _ln[53], ((V)((ToNum(GetC(p_539, "lean", ref _ic549[70])) * ToNum(amt_545)))), ((V)((ToNum(GetC(p_539, "lift", ref _ic549[71])) * ToNum(amt_545)))), ((V)((ToNum(GetC(p_539, "sq", ref _ic549[72])) * ToNum(amt_545))))), (extra_544 is var _t550 && Truthy(_t550) ? _t550 : NewObj(0).V));
InvokeC(Arr(Arr(Q_536, w_538), Arr(QL_537, ((V)((1D - ToNum(w_538)))))), "forEach", ref _mc565[35], Fn((V _arrowThis562, int _argc551, V _a553, V _a554, V _a555, V _a556, V[] _rest552) => {
IC[] _ic564 = _ic;
V l_563 = default;
V q_559 = default;
V f_561 = default;
{ V _t557 = ListOf(_a553);
{ V _t558 = GetIdx(_t557, 0D);
q_559 = _t558; }
{ V _t560 = GetIdx(_t557, 1D);
f_561 = _t560; }
}
f_561 = ((V)((ToNum(f_561) * ToNum(amt_545))));
if (LtN(f_561, 0.001)) {
return default;
}
l_563 = (GtN(GetC(q_559, "side", ref _ic564[73]), 0D) ? V.True : V.False);
SetK(E_546, GetC(q_559, "arm", ref _ic564[75]), ((V)((ToNum(GetC(p_539, "a", ref _ic564[74])) * ToNum(f_561)))));
SetK(E_546, ((V)((Truthy(l_563) ? "hLx" : "hRx"))), ((V)((ToNum((Truthy(l_563) ? GetC(p_539, "hx", ref _ic564[76]) : ((V)((-ToNum(GetC(p_539, "hx", ref _ic564[77]))))))) * ToNum(f_561)))));
SetK(E_546, ((V)((Truthy(l_563) ? "hLy" : "hRy"))), ((V)((ToNum(GetC(p_539, "hy", ref _ic564[78])) * ToNum(f_561)))));
SetK(E_546, ((V)((Truthy(l_563) ? "hLz" : "hRz"))), ((V)((ToNum(GetC(p_539, "hz", ref _ic564[79])) * ToNum(f_561)))));
return default;
}, 1, "", true));
InvokeC(c_535, "pose", ref _mc565[36], E_546);
SetC(GetC(Q_536, "ws", ref _ic549[80]), "run", ((V)((GtN(run_540, 0.55) ? 1D : 0D))), ref _ic549[81]);
if (Truthy((GetC(GV("window", ref _ic549[82]), "HouseWalk", ref _ic549[83]) is var _t566 && !Truthy(_t566) ? _t566 : (GtN(run_540, 0.02) ? V.True : V.False)))) {
try {
Invoke(GetC(GV("window", ref _ic549[87]), "HouseWalk", ref _ic549[88]), "step", GetC(c_535, "key", ref _ic549[84]), GetC(Q_536, "ws", ref _ic549[85]), GetC(c_535, "E", ref _ic549[86]), ((V)(Min(1D, (ToNum(run_540) * 1.3)))), dt_541, ((V)((0.7 + (ToNum(run_540) * 1.6)))), spin_542);
} catch (System.Exception _ex567) {
V e_568 = default;
e_568 = Caught(_ex567);

}
}
sd_547 = ((2D * ToNum(w_538)) - 1D);
y_548 = Add(Add(Call(lerp_20, V.Undef, GetC(QL_537, "yaw0", ref _ic549[89]), GetC(Q_536, "yaw0", ref _ic549[90]), w_538), yaw0_543), ((V)(((ToNum(GetC(p_539, "yaw", ref _ic549[91])) * ToNum(GetC(Q_536, "side", ref _ic549[92]))) * sd_547))));
InvokeC(c_535, "yaw", ref _mc565[37], Add(y_548, ((V)((((GtN(y_548, 180D) ? 360D : 0D) - ToNum(y_548)) * (1D - ToNum(amt_545)))))));
return ((V)((ToNum(Add(GetC(Q_536, "rot0", ref _ic549[93]), ((V)((ToNum(GetC(p_539, "rot", ref _ic549[94])) * ToNum(GetC(Q_536, "side", ref _ic549[95]))))))) * sd_547)));
return default;
}, 11, "poseCreature", false);
{ V _t569 = ctx_41;
if (_t569.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t569));
{ V _t570 = Get(_t569, "bg");
bg_42 = _t570; }
{ V _t571 = Get(_t569, "fg");
fg_43 = _t571; }
{ V _t572 = Get(_t569, "W");
W_44 = _t572; }
{ V _t573 = Get(_t569, "H");
H_45 = _t573; } }
P_46 = InvokeC(YG_16, "cam", ref _mc574[38], ((V)(2D)), ((V)(2.32)), ((V)(14D)), ((V)(262D)));
G_47 = 8.2;
TW_48 = 0.72;
Z0_49 = 0.55;
Z1_50 = 2.95;
ZN_51 = 1.75;
TY_52 = 0.76;
NH_53 = 0.13;
BR_54 = 0.022;
ZP_55 = 0.45;
ZO_56 = 3.06;
GZ_57 = 7D;
SM_58 = GetC(YG_16, "SM", ref _ic575[96]);
eo_59 = Fn((V _arrowThis582, int _argc576, V u_527, V _a579, V _a580, V _a581, V[] _rest577) => {
return ((V)((1D - ((1D - ToNum(u_527)) * (1D - ToNum(u_527))))));
}, 1, "", true);
stage_60 = GetC(GetC(ctx_41, "crl", ref _ic575[97]), "parentNode", ref _ic575[98]);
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
fingerToPx_75 = Fn((V _arrowThis590, int _argc583, V x_589, V _a586, V _a587, V _a588, V[] _rest584) => {
return Call(cl_19, V.Undef, ((V)((((ToNum(x_589) - (ToNum(W_44) / 2D)) - PAN0_61) / (ToNum(KP_63) - PANK_62)))), ((V)((-PXM_64))), ((V)(PXM_64)));
}, 1, "", true);
svgL_76 = Fn((V _arrowThis597, int _argc591, V _a593, V _a594, V _a595, V _a596, V[] _rest592) => {
MC[] _mc600 = _mc;
IC[] _ic599 = _ic;
V e_598 = default;
e_598 = InvokeC(GV("document", ref _ic599[99]), "createElementNS", ref _mc600[39], ((V)("http://www.w3.org/2000/svg")), ((V)("svg")));
InvokeC(e_598, "setAttribute", ref _mc600[40], ((V)("viewBox")), ((V)(JsStrBuf.Begin().S("0 0 ").V(W_44).S(" ").V(H_45).End())));
InvokeC(e_598, "setAttribute", ref _mc600[41], ((V)("class")), ((V)("yg-layer")));
InvokeC(e_598, "setAttribute", ref _mc600[42], ((V)("preserveAspectRatio")), ((V)("none")));
SetC(GetC(e_598, "style", ref _ic599[100]), "overflow", ((V)("visible")), ref _ic599[101]);
return e_598;
return default;
}, 0, "", true);
scene_77 = Call(svgL_76, V.Undef);
InvokeC(stage_60, "insertBefore", ref _mc574[43], scene_77, bg_42);
oppL_78 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[54], _ln[54], ((V)("yg-layer yg-crl"))));
tbl_79 = Call(svgL_76, V.Undef);
InvokeC(stage_60, "insertBefore", ref _mc574[44], oppL_78, GetC(ctx_41, "crl", ref _ic575[102]));
InvokeC(stage_60, "insertBefore", ref _mc574[45], tbl_79, GetC(ctx_41, "crl", ref _ic575[103]));
quad_80 = Fn((V _arrowThis610, int _argc601, V pts_607, V a_608, V p_609, V _a606, V[] _rest602) => {
MC[] _mc620 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[55], _ln[55], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_607, "map", ref _mc620[46], Fn((V _arrowThis618, int _argc611, V q_617, V _a614, V _a615, V _a616, V[] _rest612) => {
Tup s_619 = default;
s_619 = CallT(P_46, V.Undef, GetI(q_617, 0), GetI(q_617, 1), GetI(q_617, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_619.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_619.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc620[47], ((V)("L")))).S("Z").End()))), a_608), p_609);
}, 3, "", true);
line_81 = Fn((V _arrowThis630, int _argc621, V pts_627, V a_628, V p_629, V _a626, V[] _rest622) => {
MC[] _mc640 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[56], _ln[56], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_627, "map", ref _mc640[48], Fn((V _arrowThis638, int _argc631, V q_637, V _a634, V _a635, V _a636, V[] _rest632) => {
Tup s_639 = default;
s_639 = CallT(P_46, V.Undef, GetI(q_637, 0), GetI(q_637, 1), GetI(q_637, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_639.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_639.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc640[49], ((V)("L")))).End())), ((V)("none"))), a_628), p_629);
}, 3, "", true);
Call(drawScene_82, V.Undef, scene_77);
{
V g0_641 = default;
V ln_642 = default;
g0_641 = Call(P_46, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(((Z0_49 + Z1_50) / 2D))));
InvokeC(Arr(Arr(((V)(((-TW_48) + 0.08))), ((V)((Z1_50 - 0.15)))), Arr(((V)((TW_48 - 0.08))), ((V)((Z1_50 - 0.15))))), "forEach", ref _mc574[50], Fn((V _arrowThis654, int _argc643, V _a645, V _a646, V _a647, V _a648, V[] _rest644) => {
Tup a_655 = default;
Tup b2_656 = default;
Tup w_657 = default;
V x_651 = default;
V z_653 = default;
{ V _t649 = ListOf(_a645);
{ V _t650 = GetIdx(_t649, 0D);
x_651 = _t650; }
{ V _t652 = GetIdx(_t649, 1D);
z_653 = _t652; }
}
a_655 = CallT(P_46, V.Undef, x_651, ((V)(0.05)), z_653);
b2_656 = CallT(P_46, V.Undef, x_651, ((V)((TY_52 - 0.03))), z_653);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[57], _ln[57], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_655.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_655.Get(1))).S("L").V(Call(r2_21, V.Undef, b2_656.Get(0))).S(" ").V(Call(r2_21, V.Undef, b2_656.Get(1))).End())), ((V)("#2a2a34")), Call(r2_21, V.Undef, ((V)((0.045 * ToNum(a_655.Get(2)))))), ((V)("round"))), tbl_79);
w_657 = CallT(P_46, V.Undef, x_651, ((V)(0.03)), z_653);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[58], _ln[58], Call(r2_21, V.Undef, w_657.Get(0)), Call(r2_21, V.Undef, w_657.Get(1)), Call(r2_21, V.Undef, ((V)((0.04 * ToNum(w_657.Get(2)))))), ((V)("#1a1a22"))), tbl_79);
return default;
}, 1, "", true));
Call(line_81, V.Undef, Arr(Arr(((V)(((-TW_48) + 0.08))), ((V)(0.3)), ((V)((Z1_50 - 0.15)))), Arr(((V)((TW_48 - 0.08))), ((V)(0.3)), ((V)((Z1_50 - 0.15))))), Lit(ref _sh[59], _ln[59], ((V)("#2a2a34")), ((V)(2D))), tbl_79);
Call(quad_80, V.Undef, Arr(Arr(((V)((-TW_48))), ((V)((TY_52 - 0.045))), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)((TY_52 - 0.045))), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z0_49))), Arr(((V)((-TW_48))), ((V)(TY_52)), ((V)(Z0_49)))), Lit(ref _sh[60], _ln[60], ((V)("#1d4a86"))), tbl_79);
Call(quad_80, V.Undef, Arr(Arr(((V)(TW_48)), ((V)((TY_52 - 0.045))), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)((TY_52 - 0.045))), ((V)(Z1_50))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z1_50))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z0_49)))), Lit(ref _sh[61], _ln[61], ((V)("#1a4278"))), tbl_79);
Call(quad_80, V.Undef, Arr(Arr(((V)((-TW_48))), ((V)(TY_52)), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z1_50))), Arr(((V)((-TW_48))), ((V)(TY_52)), ((V)(Z1_50)))), Lit(ref _sh[62], _ln[62], ((V)("#2d6cc0"))), tbl_79);
ln_642 = Fn((V _arrowThis667, int _argc658, V a_664, V b2_665, V w_666, V _a663, V[] _rest659) => {
Tup p_668 = default;
Tup q_669 = default;
p_668 = CallT(P_46, V.Undef, GetI(a_664, 0), ((V)((TY_52 + 0.001))), GetI(a_664, 1));
q_669 = CallT(P_46, V.Undef, GetI(b2_665, 0), ((V)((TY_52 + 0.001))), GetI(b2_665, 1));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[63], _ln[63], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, p_668.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_668.Get(1))).S("L").V(Call(r2_21, V.Undef, q_669.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_669.Get(1))).End())), ((V)("#ffffff")), w_666, ((V)(0.92))), tbl_79);
return default;
}, 3, "", true);
Call(ln_642, V.Undef, Arr(((V)(((-TW_48) + 0.015))), ((V)(Z0_49))), Arr(((V)(((-TW_48) + 0.015))), ((V)(Z1_50))), ((V)(2.4)));
Call(ln_642, V.Undef, Arr(((V)((TW_48 - 0.015))), ((V)(Z0_49))), Arr(((V)((TW_48 - 0.015))), ((V)(Z1_50))), ((V)(2.4)));
Call(ln_642, V.Undef, Arr(((V)((-TW_48))), ((V)((Z0_49 + 0.01)))), Arr(((V)(TW_48)), ((V)((Z0_49 + 0.01)))), ((V)(2.4)));
Call(ln_642, V.Undef, Arr(((V)((-TW_48))), ((V)((Z1_50 - 0.01)))), Arr(((V)(TW_48)), ((V)((Z1_50 - 0.01)))), ((V)(1.6)));
Call(ln_642, V.Undef, Arr(((V)(0D)), ((V)(Z0_49))), Arr(((V)(0D)), ((V)(Z1_50))), ((V)(1.2)));
Call(quad_80, V.Undef, Arr(Arr(((V)(((-TW_48) + 0.1))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.15)))), Arr(((V)((-0.05))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.15)))), Arr(((V)((-0.25))), ((V)((TY_52 + 0.001))), ((V)((Z1_50 - 0.2)))), Arr(((V)(((-TW_48) + 0.1))), ((V)((TY_52 + 0.001))), ((V)((Z1_50 - 0.2))))), Lit(ref _sh[64], _ln[64], ((V)("#ffffff")), ((V)(0.07))), tbl_79);
Call(quad_80, V.Undef, Arr(Arr(((V)(0.15)), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.2)))), Arr(((V)((TW_48 - 0.05))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.2)))), Arr(((V)((TW_48 - 0.05))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.6)))), Arr(((V)(0.3)), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.6))))), Lit(ref _sh[65], _ln[65], ((V)("#fff4d0")), ((V)(0.08))), tbl_79);
}
ballFarSh_83 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[66], _ln[66], ((V)("#10203a")), ((V)(0.3))), tbl_79);
ballFar_84 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_79);
netG_85 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_79);
ballNear_86 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_79);
ballBack_87 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_43);
{
V a_670 = default;
V b2_671 = default;
V c_672 = default;
V d_673 = default;
JsStrBuf m_674 = null;
a_670 = Call(P_46, V.Undef, ((V)((-TW_48))), ((V)(TY_52)), ((V)(ZN_51)));
b2_671 = Call(P_46, V.Undef, ((V)(TW_48)), ((V)(TY_52)), ((V)(ZN_51)));
c_672 = Call(P_46, V.Undef, ((V)(TW_48)), ((V)((TY_52 + NH_53))), ((V)(ZN_51)));
d_673 = Call(P_46, V.Undef, ((V)((-TW_48))), ((V)((TY_52 + NH_53))), ((V)(ZN_51)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[67], _ln[67], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_670, b2_671, c_672, d_673), "map", ref _mc574[51], Fn((V _arrowThis682, int _argc675, V s_681, V _a678, V _a679, V _a680, V[] _rest676) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetI(s_681, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(s_681, 1))).End()));
}, 1, "", true)), "join", ref _mc574[52], ((V)("L")))).S("Z").End())), ((V)("#eef2f8")), ((V)(0.5))), netG_85);
m_674 = JsStrBuf.Local("");
{
double i_683 = 0;
i_683 = 0D;
while (true) {
if (!((i_683 <= 30D))) break;
double x_685 = 0;
Tup p_686 = default;
Tup q_687 = default;
x_685 = ((-TW_48) + (((2D * TW_48) * i_683) / 30D));
p_686 = CallT(P_46, V.Undef, ((V)(x_685)), ((V)(TY_52)), ((V)(ZN_51)));
q_687 = CallT(P_46, V.Undef, ((V)(x_685)), ((V)((TY_52 + NH_53))), ((V)(ZN_51)));
m_674.S("M").V(Call(r2_21, V.Undef, p_686.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_686.Get(1))).S("L").V(Call(r2_21, V.Undef, q_687.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_687.Get(1)));
i_683++;
}
}
{
double j_688 = 0;
j_688 = 1D;
while (true) {
if (!((j_688 < 4D))) break;
double y_690 = 0;
Tup p_691 = default;
Tup q_692 = default;
y_690 = (TY_52 + ((NH_53 * j_688) / 4D));
p_691 = CallT(P_46, V.Undef, ((V)((-TW_48))), ((V)(y_690)), ((V)(ZN_51)));
q_692 = CallT(P_46, V.Undef, ((V)(TW_48)), ((V)(y_690)), ((V)(ZN_51)));
m_674.S("M").V(Call(r2_21, V.Undef, p_691.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_691.Get(1))).S("L").V(Call(r2_21, V.Undef, q_692.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_692.Get(1)));
j_688++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[68], _ln[68], ((V)(m_674.Str)), ((V)("#3a3a44")), ((V)(0.6)), ((V)(0.6))), netG_85);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[69], _ln[69], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetI(d_673, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(d_673, 1))).S("L").V(Call(r2_21, V.Undef, GetI(c_672, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(c_672, 1))).End())), ((V)("#ffffff")), ((V)(3D))), netG_85);
InvokeC(Arr(a_670, b2_671), "forEach", ref _mc574[53], Fn((V _arrowThis701, int _argc693, V s_699, V i_700, V _a697, V _a698, V[] _rest694) => {
V t_702 = default;
t_702 = GetK(Arr(d_673, c_672), i_700);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[70], _ln[70], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetI(s_699, 0))).S(" ").V(Call(r2_21, V.Undef, Add(GetI(s_699, 1), ((V)(3D))))).S("L").V(Call(r2_21, V.Undef, GetI(t_702, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(t_702, 1))).End())), ((V)("#3a3a44")), ((V)(3D))), netG_85);
return default;
}, 2, "", true));
}
ballSh_88 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[71], _ln[71], ((V)("#10203a")), ((V)(0.3))), ballNear_86);
ball_89 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[72], _ln[72], ((V)(5D)), ((V)("#ffffff")), ((V)("#e6dccb")), ((V)(0.8))));
trail_90 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[73], _ln[73], ((V)("none")), ((V)("#ffffff")), ((V)(4D)), ((V)("round")), ((V)(0.35))));
PADDLE_91 = Fn((V _arrowThis711, int _argc703, V col_709, V edge_710, V _a707, V _a708, V[] _rest704) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-0.75\" y=\"0.2\" width=\"1.5\" height=\"4.6\" rx=\"0.6\" fill=\"#c98a52\" stroke=\"#6b4426\" stroke-width=\"0.35\"/><rect x=\"-0.75\" y=\"1.7\" width=\"1.5\" height=\"0.9\" fill=\"#8a5a2c\" opacity=\"0.6\"/>").S("<ellipse cx=\"0\" cy=\"-3.2\" rx=\"3.7\" ry=\"4\" fill=\"").V(col_709).S("\" stroke=\"").V(edge_710).S("\" stroke-width=\"0.5\"/><ellipse cx=\"-1.1\" cy=\"-4.5\" rx=\"1.3\" ry=\"0.8\" fill=\"#ffffff\" opacity=\"0.3\"/>").End()));
}, 2, "", true);
ok_92 = InvokeC(ctx_41, "opponent", ref _mc574[54]);
okName_93 = InvokeC(ctx_41, "nameOf", ref _mc574[55], ok_92);
opp_94 = InvokeC(YG_16, "creature", ref _mc574[56], oppL_78, ok_92, Lit(ref _sh[74], _ln[74], ((V)(0D))));
me_95 = InvokeC(ctx_41, "creature", ref _mc574[57], GetC(ctx_41, "playerKey", ref _ic575[104]), Lit(ref _sh[75], _ln[75], ((V)(150D))));
MESZ_96 = 140D;
OPSZ_97 = 82D;
ME_98 = Lit(ref _sh[76], _ln[76], ((V)("pawL")), ((V)("armL")), ((V)(1D)), NewObj(0).V, Arr(((V)(26D)), ((V)((-36D)))), ((V)(0D)), ((V)(50D)), ((V)(50D)), ((V)(2.5)), ((V)((-0.05))), ((V)(150D)), Call(PADDLE_91, V.Undef, ((V)("#e8483c")), ((V)("#7a1c18"))), ((V)(2.9)));
OP_99 = Lit(ref _sh[77], _ln[77], ((V)("pawR")), ((V)("armR")), ((V)((-1D))), NewObj(0).V, Arr(((V)(24D)), ((V)((-38D)))), ((V)(0D)), ((V)(20D)), ((V)(20D)), ((V)(8D)), Call(PADDLE_91, V.Undef, ((V)("#2f6fe0")), ((V)("#14306e"))), ((V)(2.3)));
MEFX_100 = ((ToNum(GetC(ME_98, "k", ref _ic575[105])) * ToNum(Add(GetC(ME_98, "grip", ref _ic575[106]), ((V)(3.2))))) * FdLibm.Sin(((ToNum(Add(GetC(ME_98, "rot0", ref _ic575[107]), ((V)(10D)))) * System.Math.PI) / 180D)));
MEL_101 = Object_assign(NewObj(0).V, ME_98, Lit(ref _sh[78], _ln[78], ((V)("pawR")), ((V)("armR")), ((V)((-1D))), Arr(((V)((-ToNum(GetI(GetC(ME_98, "off", ref _ic575[108]), 0))))), GetI(GetC(ME_98, "off", ref _ic575[109]), 1)), ((V)((-ToNum(GetC(ME_98, "rot0", ref _ic575[110]))))), ((V)((360D - ToNum(GetC(ME_98, "yaw0", ref _ic575[111])))))));
OPL_102 = Object_assign(NewObj(0).V, OP_99, Lit(ref _sh[79], _ln[79], ((V)("pawL")), ((V)("armL")), ((V)(1D)), Arr(((V)((-ToNum(GetI(GetC(OP_99, "off", ref _ic575[112]), 0))))), GetI(GetC(OP_99, "off", ref _ic575[113]), 1)), ((V)((-ToNum(GetC(OP_99, "rot0", ref _ic575[114]))))), ((V)((-ToNum(GetC(OP_99, "yaw0", ref _ic575[115])))))));
meU_103 = ((V)(1D));
meUT_104 = 1D;
opU_105 = ((V)(1D));
opUT_106 = 1D;
wMe_107 = ((V)(1D));
wOp_108 = ((V)(1D));
rMe_109 = GetC(ME_98, "rot0", ref _ic575[116]);
rOp_110 = GetC(OP_99, "rot0", ref _ic575[117]);
opSide_111 = 0D;
ptWin_112 = (true ? V.True : V.False);
ptIdle_113 = 1D;
dMe_114 = Fn((V _arrowThis719, int _argc712, V s_718, V _a715, V _a716, V _a717, V[] _rest713) => {
IC[] _ic720 = _ic;
return ((V)(((((System.Math.Abs(ToNum(GetI(GetC((GtN(s_718, 0D) ? ME_98 : MEL_101), "off", ref _ic720[118]), 0))) + MEFX_100) * MESZ_96) / 100D) / ToNum(KP_63))));
}, 1, "", true);
dOp_115 = Fn((V _arrowThis728, int _argc721, V s_727, V _a724, V _a725, V _a726, V[] _rest722) => {
IC[] _ic729 = _ic;
return ((V)((((System.Math.Abs(ToNum(GetI(GetC((GtN(s_727, 0D) ? OP_99 : OPL_102), "off", ref _ic729[119]), 0))) * OPSZ_97) / 100D) / ToNum(KO_70))));
}, 1, "", true);
faceMe_116 = Fn((V _arrowThis736, int _argc730, V _a732, V _a733, V _a734, V _a735, V[] _rest731) => {
return Add(((V)(px_126)), Call(lerp_20, V.Undef, ((V)((-ToNum(Call(dMe_114, V.Undef, ((V)((-1D)))))))), Call(dMe_114, V.Undef, ((V)(1D))), wMe_107));
}, 0, "", true);
faceOp_117 = Fn((V _arrowThis743, int _argc737, V _a739, V _a740, V _a741, V _a742, V[] _rest738) => {
return Add(ox_129, Call(lerp_20, V.Undef, ((V)((-ToNum(Call(dOp_115, V.Undef, ((V)((-1D)))))))), Call(dOp_115, V.Undef, ((V)(1D))), wOp_108));
}, 0, "", true);
ptDone_118 = Fn((V _arrowThis750, int _argc744, V _a746, V _a747, V _a748, V _a749, V[] _rest745) => {
return ((GeN(GetI(pts_133, 0), 7D) || GeN(GetI(pts_133, 1), 7D)) ? V.True : V.False);
}, 0, "", true);
stillNow_119 = Fn((V _arrowThis758, int _argc751, V t_757, V _a754, V _a755, V _a756, V[] _rest752) => {
return ((string.Equals(phase_138.Str, "done") ? V.True : V.False) is var _t761 && Truthy(_t761) ? _t761 : ((string.Equals(phase_138.Str, "point") ? V.True : V.False) is var _t760 && !Truthy(_t760) ? _t760 : ((((ToNum(t_757) - ToNum(ph0_139)) < PTB_72) ? V.True : V.False) is var _t759 && Truthy(_t759) ? _t759 : Call(ptDone_118, V.Undef))));
}, 1, "", true);
reactF_120 = Fn((V _arrowThis769, int _argc762, V t_768, V _a765, V _a766, V _a767, V[] _rest763) => {
return (string.Equals(phase_138.Str, "done") ? ((V)(1D)) : (!string.Equals(phase_138.Str, "point") ? ((V)(0D)) : (Truthy(((((ToNum(t_768) - ToNum(ph0_139)) < PTB_72) ? V.True : V.False) is var _t770 && Truthy(_t770) ? _t770 : Call(ptDone_118, V.Undef))) ? Call(SM_58, V.Undef, ((V)(((ToNum(t_768) - ToNum(ph0_139)) / 350D)))) : ((V)((1D - ToNum(Call(SM_58, V.Undef, ((V)((((ToNum(t_768) - ToNum(ph0_139)) - PTB_72) / 400D)))))))))));
}, 1, "", true);
hopY_121 = Fn((V _arrowThis779, int _argc771, V mine_777, V sz_778, V _a775, V _a776, V[] _rest772) => {
double rt_780 = 0;
double i_781 = 0;
double u_782 = 0;
if ((!((string.Equals(phase_138.Str, "point") || string.Equals(phase_138.Str, "done"))) || !SEq(mine_777, ptWin_112))) {
return ((V)(0D));
}
rt_780 = ((ToNum(tNow_140) - ToNum(ph0_139)) - 240D);
i_781 = System.Math.Floor((rt_780 / 660D));
if (((rt_780 < 0D) || (i_781 > 2D))) {
return ((V)(0D));
}
u_782 = ((rt_780 - (i_781 * 660D)) / 400D);
return ((V)(((u_782 < 1D) ? ((((ToNum(sz_778) * 0.2) * 4D) * u_782) * (1D - u_782)) : 0D)));
return default;
}, 2, "", true);
reachMe_122 = Fn((V _arrowThis791, int _argc783, V x_789, V m_790, V _a787, V _a788, V[] _rest784) => {
V r_792 = default;
r_792 = Fn((V _arrowThis800, int _argc793, V s_799, V _a796, V _a797, V _a798, V[] _rest794) => {
double u_801 = 0;
u_801 = ((ToNum(x_789) - px_126) * ToNum(s_799));
return (((u_801 > ((-RB_65) - ToNum((m_790 is var _t802 && Truthy(_t802) ? _t802 : ((V)(0D)))))) && Lt(((V)(u_801)), Add(Add(Call(dMe_114, V.Undef, s_799), ((V)(RP_66))), (m_790 is var _t803 && Truthy(_t803) ? _t803 : ((V)(0D)))))) ? V.True : V.False);
return default;
}, 1, "", true);
return (Call(r_792, V.Undef, ((V)((GeN(wMe_107, 0.5) ? 1D : (-1D))))) is var _t804 && Truthy(_t804) ? _t804 : Call(r_792, V.Undef, ((V)(meUT_104))));
return default;
}, 2, "", true);
InvokeC(Arr(Arr(me_95, ME_98), Arr(opp_94, OP_99)), "forEach", ref _mc574[58], Fn((V _arrowThis816, int _argc805, V _a807, V _a808, V _a809, V _a810, V[] _rest806) => {
IC[] _ic818 = _ic;
V I_817 = default;
V c_813 = default;
V Q_815 = default;
{ V _t811 = ListOf(_a807);
{ V _t812 = GetIdx(_t811, 0D);
c_813 = _t812; }
{ V _t814 = GetIdx(_t811, 1D);
Q_815 = _t814; }
}
I_817 = GetC(c_813, "I", ref _ic818[120]);
if (!(Truthy(I_817))) {
return default;
}
SetC(I_817, "propArm", GetC(Q_815, "arm", ref _ic818[121]), ref _ic818[122]);
if (!GetC(Q_815, "pk", ref _ic818[123]).IsNullish) {
SetC(I_817, "propK", GetC(Q_815, "pk", ref _ic818[124]), ref _ic818[125]);
}
SetC(I_817, "propFn", Fn((V _arrowThis826, int _argc819, V I2_825, V _a822, V _a823, V _a824, V[] _rest820) => {
IC[] _ic831 = _ic;
V m_827 = default;
V A_828 = default;
V B2_829 = default;
V w_830 = default;
m_827 = (SEq(c_813, me_95) ? V.True : V.False);
A_828 = (GetC(I2_825, "W", ref _ic831[126]) is var _t832 && !Truthy(_t832) ? _t832 : GetK(GetC(I2_825, "W", ref _ic831[127]), GetC((Truthy(m_827) ? MEL_101 : OPL_102), "paw", ref _ic831[128])));
B2_829 = (GetC(I2_825, "W", ref _ic831[129]) is var _t833 && !Truthy(_t833) ? _t833 : GetK(GetC(I2_825, "W", ref _ic831[130]), GetC((Truthy(m_827) ? ME_98 : OP_99), "paw", ref _ic831[131])));
w_830 = (Truthy(m_827) ? wMe_107 : wOp_108);
return ((V)((Truthy((A_828 is var _t834 && !Truthy(_t834) ? _t834 : B2_829)) ? JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(r2_21, V.Undef, Call(lerp_20, V.Undef, GetI(A_828, 0), GetI(B2_829, 0), w_830))).S(" ").V(Call(r2_21, V.Undef, Call(lerp_20, V.Undef, GetI(A_828, 1), GetI(B2_829, 1), w_830))).S(") rotate(").V(Call(r2_21, V.Undef, (Truthy(m_827) ? rMe_109 : rOp_110))).S(") scale(").V(GetC(Q_815, "k", ref _ic831[132])).S(")").S((Truthy(GetC(Q_815, "grip", ref _ic831[134])) ? JsStrBuf.Begin().S(" translate(0 ").N((-ToNum(GetC(Q_815, "grip", ref _ic831[133])))).S(")").End() : "")).S("\">").V(GetC(Q_815, "pad", ref _ic831[135])).S("</g>").End() : "")));
return default;
}, 1, "", true), ref _ic818[136]);
return default;
}, 1, "", true));
learn_123 = Fn((V _arrowThis843, int _argc835, V c_841, V Q_842, V _a839, V _a840, V[] _rest836) => {
IC[] _ic846 = _ic;
V p_844 = default;
V o_845 = default;
p_844 = ((GetC(c_841, "I", ref _ic846[137]) is var _t847 && !Truthy(_t847) ? _t847 : GetC(GetC(c_841, "I", ref _ic846[138]), "W", ref _ic846[139])) is var _t848 && !Truthy(_t848) ? _t848 : GetK(GetC(GetC(c_841, "I", ref _ic846[140]), "W", ref _ic846[141]), GetC(Q_842, "paw", ref _ic846[142])));
if (!(Truthy(p_844))) {
return default;
}
o_845 = Arr(((V)((ToNum(GetI(p_844, 0)) - 50D))), ((V)((ToNum(GetI(p_844, 1)) - 93D))));
SetC(Q_842, "off", (Truthy(GetC(Q_842, "offN", ref _ic846[145])) ? Arr(Call(lerp_20, V.Undef, GetI(GetC(Q_842, "off", ref _ic846[143]), 0), GetI(o_845, 0), ((V)(0.5))), Call(lerp_20, V.Undef, GetI(GetC(Q_842, "off", ref _ic846[144]), 1), GetI(o_845, 1), ((V)(0.5)))) : o_845), ref _ic846[146]);
IncM(Q_842, "offN", 1D, false);
return default;
}, 2, "", true);
scoreTx_124 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[80], _ln[80], ((V)("yg-pill")), ((V)("position:absolute;left:50%;top:3.4%;transform:translateX(-50%);font-size:14px;padding:6px 12px;white-space:nowrap;"))), InvokeC(stage_60, "querySelector", ref _mc574[59], ((V)(".yg-hud"))));
myHitAt_125 = ((V)((-9D)));
px_126 = 0D;
pxT_127 = ((V)(0D));
pv_128 = 0D;
ox_129 = ((V)(0D));
oxT_130 = ((V)(0D));
ov_131 = 0D;
b_132 = V.Null;
pts_133 = Arr(((V)(0D)), ((V)(0D)));
if (Truthy(Get(YG_16, "pay"))) Invoke(Get(YG_16, "pay"), "start", ctx_41, Arr(Arr(((V)("point")), ((V)("points")), ((V)(2D))), Arr(((V)("long rally")), ((V)("long rallies")), ((V)(4D)))));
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
say_148 = Fn((V _arrowThis855, int _argc849, V _a851, V _a852, V _a853, V _a854, V[] _rest850) => {
MC[] _mc857 = _mc;
IC[] _ic856 = _ic;
SetC(scoreTx_124, "textContent", ((V)(JsStrBuf.Begin().S("You ").V(GetI(pts_133, 0)).S(" \u2013 ").V(GetI(pts_133, 1)).S(" ").V(okName_93).End())), ref _ic856[147]);
InvokeC(ctx_41, "timer", ref _mc857[60], ((V)("")));
return default;
}, 0, "", true);
api_156 = NewObj(10).Put("oppKey", ok_92).Put("start", Fn((V _self858, int _argc859, V _a861, V _a862, V _a863, V _a864, V[] _rest860) => {
MC[] _mc866 = _mc;
IC[] _ic865 = _ic;
if (_self858.IsNullish) _self858 = GlobalV;
SetC(api_156, "_done", (false ? V.True : V.False), ref _ic865[148]);
pts_133 = Arr(((V)(0D)), ((V)(0D)));
if (Truthy(Get(YG_16, "pay"))) Invoke(Get(YG_16, "pay"), "start", ctx_41, Arr(Arr(((V)("point")), ((V)("points")), ((V)(2D))), Arr(((V)("long rally")), ((V)("long rallies")), ((V)(4D)))));
rally_134 = 0D;
best_135 = 0D;
serveN_137 = 0D;
InvokeC(ctx_41, "setScore", ref _mc866[61], ((V)(0D)));
Call(say_148, V.Undef);
Call(newBall_149, V.Undef, ((V)(0D)));
InvokeC(me_95, "play", ref _mc866[62], ((V)("idle")));
InvokeC(opp_94, "play", ref _mc866[63], ((V)("idle")));
return default;
}, 0, "start", false)).Put("down", Fn((V _self867, int _argc868, V p_874, V _a871, V _a872, V _a873, V[] _rest869) => {
MC[] _mc876 = _mc;
IC[] _ic875 = _ic;
if (_self867.IsNullish) _self867 = GlobalV;
pxT_127 = Call(fingerToPx_75, V.Undef, GetC(p_874, "x", ref _ic875[149]));
if (((string.Equals(phase_138.Str, "serve") && SEqN(serve_136, 0D)) && ((ToNum(tNow_140) - ToNum(ph0_139)) > 300D))) {
phase_138.Set("play");
InvokeC(ctx_41, "hint", ref _mc876[64], ((V)("")));
SetC(b_132, "x", Call(faceMe_116, V.Undef), ref _ic875[150]);
Call(hitByMe_151, V.Undef, ((V)(1D)));
}
return default;
}, 1, "down", false)).Put("move", Fn((V _self877, int _argc878, V p_884, V _a881, V _a882, V _a883, V[] _rest879) => {
IC[] _ic885 = _ic;
if (_self877.IsNullish) _self877 = GlobalV;
pxT_127 = Call(fingerToPx_75, V.Undef, GetC(p_884, "x", ref _ic885[151]));
return default;
}, 1, "move", false)).Put("key", Fn((V _self886, int _argc887, V k_893, V dn_894, V _a891, V _a892, V[] _rest888) => {
MC[] _mc895 = _mc;
if (_self886.IsNullish) _self886 = GlobalV;
if (!(Truthy(dn_894))) {
return default;
}
if (SEqS(k_893, "ArrowLeft")) {
pxT_127 = Call(cl_19, V.Undef, ((V)((ToNum(pxT_127) - 0.15))), ((V)((-PXM_64))), ((V)(PXM_64)));
return (true ? V.True : V.False);
}
if (SEqS(k_893, "ArrowRight")) {
pxT_127 = Call(cl_19, V.Undef, Add(pxT_127, ((V)(0.15))), ((V)((-PXM_64))), ((V)(PXM_64)));
return (true ? V.True : V.False);
}
if ((SEqS(k_893, " ") || SEqS(k_893, "ArrowUp"))) {
InvokeC(api_156, "down", ref _mc895[65], Lit(ref _sh[81], _ln[81], ((V)((((ToNum(W_44) / 2D) + PAN0_61) + (px_126 * (ToNum(KP_63) - PANK_62)))))));
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis902, int _argc896, V _a898, V _a899, V _a900, V _a901, V[] _rest897) => {
MC[] _mc903 = _mc;
IC[] _ic913 = _ic;
return Lit(ref _sh[82], _ln[82], ((V)(phase_138.Str)), InvokeC(pts_133, "slice", ref _mc903[66]), ((V)(rally_134)), ((V)(best_135)), (b_132 is var _t914 && !Truthy(_t914) ? _t914 : InvokeC(Arr(GetC(b_132, "x", ref _ic913[152]), GetC(b_132, "y", ref _ic913[153]), GetC(b_132, "z", ref _ic913[154])), "map", ref _mc903[68], Fn((V _arrowThis911, int _argc904, V v_910, V _a907, V _a908, V _a909, V[] _rest905) => {
MC[] _mc912 = _mc;
return ((V)(ToNum(InvokeC(v_910, "toFixed", ref _mc912[67], ((V)(2D))))));
}, 1, "", true))), ((V)(ToNum(InvokeC(((V)(px_126)), "toFixed", ref _mc903[69], ((V)(2D)))))), InvokeC(GetC((GeN(wMe_107, 0.5) ? ME_98 : MEL_101), "off", ref _ic913[155]), "map", ref _mc903[71], Fn((V _arrowThis922, int _argc915, V v_921, V _a918, V _a919, V _a920, V[] _rest916) => {
MC[] _mc923 = _mc;
return ((V)(ToNum(InvokeC(v_921, "toFixed", ref _mc923[70], ((V)(1D))))));
}, 1, "", true)), InvokeC(GetC((GeN(wOp_108, 0.5) ? OP_99 : OPL_102), "off", ref _ic913[156]), "map", ref _mc903[73], Fn((V _arrowThis931, int _argc924, V v_930, V _a927, V _a928, V _a929, V[] _rest925) => {
MC[] _mc932 = _mc;
return ((V)(ToNum(InvokeC(v_930, "toFixed", ref _mc932[72], ((V)(1D))))));
}, 1, "", true)), ((V)((GeN(wMe_107, 0.5) ? "right" : "left"))), ((V)((GeN(wOp_108, 0.5) ? "right" : "left"))), ((V)(ToNum(InvokeC(meU_103, "toFixed", ref _mc903[74], ((V)(2D)))))), ((V)(ToNum(InvokeC(opU_105, "toFixed", ref _mc903[75], ((V)(2D)))))), ((V)(ToNum(InvokeC(ox_129, "toFixed", ref _mc903[76], ((V)(2D)))))));
}, 0, "_state", true)).Put("_aimAt", Fn((V _arrowThis939, int _argc933, V _a935, V _a936, V _a937, V _a938, V[] _rest934) => {
IC[] _ic940 = _ic;
if (Truthy((b_132 is var _t941 && !Truthy(_t941) ? _t941 : (LtN(GetC(b_132, "vz", ref _ic940[157]), 0D) ? V.True : V.False)))) {
double tz_942 = 0;
tz_942 = ((ZP_55 - ToNum(GetC(b_132, "z", ref _ic940[158]))) / ToNum(GetC(b_132, "vz", ref _ic940[159])));
pxT_127 = Call(cl_19, V.Undef, Add(GetC(b_132, "x", ref _ic940[160]), ((V)((ToNum(GetC(b_132, "vx", ref _ic940[161])) * tz_942)))), ((V)((-PXM_64))), ((V)(PXM_64)));
}
return default;
}, 0, "_aimAt", true)).Put("celebrate", Fn((V _self943, int _argc944, V st_950, V _a947, V _a948, V _a949, V[] _rest945) => {
MC[] _mc952 = _mc;
IC[] _ic951 = _ic;
if (_self943.IsNullish) _self943 = GlobalV;
SetC(api_156, "_done", (true ? V.True : V.False), ref _ic951[162]);
InvokeC(me_95, "pose", ref _mc952[77], Lit(ref _sh[83], _ln[83], ((V)(60D))));
InvokeC(me_95, "yaw", ref _mc952[78], ((V)(0D)));
InvokeC(me_95, "play", ref _mc952[79], ((V)((GeN(st_950, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self953, int _argc954, V dt_960, V t_961, V _a958, V _a959, V[] _rest955) => {
MC[] _mc990 = _mc;
IC[] _ic972 = _ic;
double px0_962 = 0;
V tgt_963 = default;
double sp_964 = 0;
V ox0_965 = default;
V windMe_966 = default;
V windOp_967 = default;
V runMe_968 = default;
V runOp_969 = default;
V fc_970 = default;
if (_self953.IsNullish) _self953 = GlobalV;
tNow_140 = t_961;
px0_962 = px_126;
tgt_963 = pxT_127;
if (Truthy((((b_132 is var _t971 && !Truthy(_t971) ? _t971 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t973 && !Truthy(_t973) ? _t973 : (LtN(GetC(b_132, "vz", ref _ic972[163]), 0D) ? V.True : V.False)) is var _t974 && !Truthy(_t974) ? _t974 : (GtN(GetC(b_132, "z", ref _ic972[164]), ZP_55) ? V.True : V.False)))) {
double tz_975 = 0;
V gx_976 = default;
double s_977 = 0;
tz_975 = ((ZP_55 - ToNum(GetC(b_132, "z", ref _ic972[165]))) / ToNum(GetC(b_132, "vz", ref _ic972[166])));
gx_976 = Add(GetC(b_132, "x", ref _ic972[167]), ((V)((ToNum(GetC(b_132, "vx", ref _ic972[168])) * tz_975))));
s_977 = ((System.Math.Abs((ToNum(gx_976) - ToNum(pxT_127))) > 0.04) ? Sign((ToNum(gx_976) - ToNum(pxT_127))) : meUT_104);
tgt_963 = Call(cl_19, V.Undef, Add(pxT_127, Call(cl_19, V.Undef, ((V)(((ToNum(gx_976) - (s_977 * ToNum(Call(dMe_114, V.Undef, ((V)(s_977)))))) - ToNum(pxT_127)))), ((V)((-ASSIST_67))), ((V)(ASSIST_67)))), ((V)((-PXM_64))), ((V)(PXM_64)));
}
if (!(Truthy(Call(stillNow_119, V.Undef, t_961)))) {
px_126 = (px_126 + ((ToNum(tgt_963) - px_126) * (1D - FdLibm.Exp(((-ToNum(dt_960)) * 12D)))));
}
pv_128 = ((px_126 - px0_962) / Max(ToNum(dt_960), 0.001));
if (Truthy((((b_132 is var _t978 && !Truthy(_t978) ? _t978 : (string.Equals(phase_138.Str, "serve") ? V.True : V.False)) is var _t979 && !Truthy(_t979) ? _t979 : (SEqN(serve_136, 1D) ? V.True : V.False)) is var _t980 && !Truthy(_t980) ? _t980 : (((ToNum(t_961) - ToNum(ph0_139)) > 900D) ? V.True : V.False)))) {
phase_138.Set("play");
Call(hitByOpp_152, V.Undef);
}
if (Truthy(((b_132 is var _t981 && !Truthy(_t981) ? _t981 : (string.Equals(phase_138.Str, "serve") ? V.True : V.False)) is var _t982 && !Truthy(_t982) ? _t982 : (SEqN(serve_136, 0D) ? V.True : V.False)))) {
SetC(b_132, "x", Call(faceMe_116, V.Undef), ref _ic972[169]);
SetC(b_132, "y", ((V)(((TY_52 + 0.3) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_961) - ToNum(ph0_139)) / 260D))) * 0.15)))), ref _ic972[170]);
SetC(b_132, "z", ((V)((ZP_55 + 0.02))), ref _ic972[171]);
}
if (Truthy((b_132 is var _t983 && !Truthy(_t983) ? _t983 : ((string.Equals(phase_138.Str, "play") || string.Equals(phase_138.Str, "point")) ? V.True : V.False)))) {
double n_984 = 0;
n_984 = 4D;
{
double i_985 = 0;
i_985 = 0D;
while (true) {
if (!((i_985 < n_984))) break;
double h_987 = 0;
V pz_988 = default;
h_987 = (ToNum(dt_960) / n_984);
pz_988 = GetC(b_132, "z", ref _ic972[172]);
OpSetC(b_132, "vy", 1, ((V)((G_47 * h_987))), ref _ic972[173]);
OpSetC(b_132, "x", 0, ((V)((ToNum(GetC(b_132, "vx", ref _ic972[174])) * h_987))), ref _ic972[175]);
OpSetC(b_132, "y", 0, ((V)((ToNum(GetC(b_132, "vy", ref _ic972[176])) * h_987))), ref _ic972[177]);
OpSetC(b_132, "z", 0, ((V)((ToNum(GetC(b_132, "vz", ref _ic972[178])) * h_987))), ref _ic972[179]);
if (((((LeN(GetC(b_132, "y", ref _ic972[180]), (TY_52 + BR_54)) && LtN(GetC(b_132, "vy", ref _ic972[181]), 0D)) && (System.Math.Abs(ToNum(GetC(b_132, "x", ref _ic972[182]))) <= TW_48)) && GeN(GetC(b_132, "z", ref _ic972[183]), Z0_49)) && LeN(GetC(b_132, "z", ref _ic972[184]), Z1_50))) {
double hs_989 = 0;
SetC(b_132, "y", ((V)((TY_52 + BR_54))), ref _ic972[185]);
SetC(b_132, "vy", ((V)(((-ToNum(GetC(b_132, "vy", ref _ic972[186]))) * 0.82))), ref _ic972[187]);
IncM(b_132, "bounces", 1D, false);
InvokeC(SFX_23, "tap", ref _mc990[80]);
hs_989 = (LtN(GetC(b_132, "z", ref _ic972[188]), ZN_51) ? 0D : 1D);
if (string.Equals(phase_138.Str, "play")) {
if (SEqN(lastHit_143, hs_989)) {
Call(point_153, V.Undef, (SEqN(lastHit_143, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_143, 1D) ? "Fault!" : "Fault"))));
} else {
if (GeN(GetC(b_132, "bounces", ref _ic972[189]), 2D)) {
Call(point_153, V.Undef, ((hs_989 == 1D) ? V.True : V.False), ((hs_989 == 1D) ? ((V)("Point!")) : V.Null));
}
}
}
}
if ((((string.Equals(phase_138.Str, "play") && (((ToNum(pz_988) - ZN_51) * (ToNum(GetC(b_132, "z", ref _ic972[190])) - ZN_51)) <= 0D)) && LtN(GetC(b_132, "y", ref _ic972[191]), ((TY_52 + NH_53) + BR_54))) && (System.Math.Abs(ToNum(GetC(b_132, "x", ref _ic972[192]))) < TW_48))) {
SetC(b_132, "vz", ((V)(((-ToNum(GetC(b_132, "vz", ref _ic972[193]))) * 0.15))), ref _ic972[194]);
OpSetC(b_132, "vx", 2, ((V)(0.3)), ref _ic972[195]);
InvokeC(SFX_23, "thud", ref _mc990[81]);
Call(point_153, V.Undef, (SEqN(lastHit_143, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_143, 1D) ? "Net!" : "Into the net"))));
}
if (LtN(GetC(b_132, "y", ref _ic972[196]), BR_54)) {
if ((string.Equals(phase_138.Str, "play") && SEqN(GetC(b_132, "bounces", ref _ic972[197]), 0D))) {
Call(point_153, V.Undef, (SEqN(lastHit_143, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_143, 1D) ? "Out!" : "Out"))));
}
SetC(b_132, "y", ((V)(BR_54)), ref _ic972[198]);
SetC(b_132, "vy", ((V)(((-ToNum(GetC(b_132, "vy", ref _ic972[199]))) * 0.5))), ref _ic972[200]);
OpSetC(b_132, "vx", 2, ((V)(0.7)), ref _ic972[201]);
OpSetC(b_132, "vz", 2, ((V)(0.7)), ref _ic972[202]);
}
if (string.Equals(phase_138.Str, "play")) {
if (((LtN(GetC(b_132, "vz", ref _ic972[203]), 0D) && GeN(pz_988, ZP_55)) && LtN(GetC(b_132, "z", ref _ic972[204]), ZP_55))) {
if (SEqN(GetC(b_132, "bounces", ref _ic972[205]), 0D)) {
Call(point_153, V.Undef, (true ? V.True : V.False), ((V)("Out!")));
} else {
if (Truthy(((LtN(GetC(b_132, "y", ref _ic972[206]), (TY_52 + 0.75)) ? V.True : V.False) is var _t991 && !Truthy(_t991) ? _t991 : Call(reachMe_122, V.Undef, GetC(b_132, "x", ref _ic972[207]))))) {
Call(hitByMe_151, V.Undef);
}
}
}
if (LtN(GetC(b_132, "z", ref _ic972[208]), (ZP_55 - 0.35))) {
Call(point_153, V.Undef, (false ? V.True : V.False), V.Null);
}
if (((GtN(GetC(b_132, "vz", ref _ic972[209]), 0D) && LeN(pz_988, ZO_56)) && GtN(GetC(b_132, "z", ref _ic972[210]), ZO_56))) {
if (SEqN(GetC(b_132, "bounces", ref _ic972[211]), 0D)) {
Call(point_153, V.Undef, (false ? V.True : V.False), ((V)("Out")));
} else {
if (LtN(GetC(b_132, "y", ref _ic972[212]), (TY_52 + 0.75))) {
double dx_992 = 0;
V pMiss_993 = default;
dx_992 = System.Math.Abs((ToNum(GetC(b_132, "x", ref _ic972[213])) - ToNum(Call(faceOp_117, V.Undef))));
pMiss_993 = Call(cl_19, V.Undef, ((V)((((0.01 + (rally_134 * 0.002)) + ((dx_992 / 0.13) * 0.15)) - ((ToNum(skill_144) - 0.5) * 0.08)))), ((V)(0.01)), ((V)(0.4)));
if (((dx_992 < 0.13) && Gt(InvokeC(GV("Math", ref _ic972[214]), "random", ref _mc990[82]), pMiss_993))) {
Call(hitByOpp_152, V.Undef);
} else {
if ((dx_992 < 0.2)) {
swingO_142 = tNow_140;
}
}
}
}
}
if (GtN(GetC(b_132, "z", ref _ic972[215]), (ZO_56 + 0.4))) {
Call(point_153, V.Undef, (true ? V.True : V.False), ((V)("Point!")));
}
}
i_985++;
}
}
}
if ((((string.Equals(phase_138.Str, "point") && !(NumTruthy(ptIdle_113))) && ((ToNum(t_961) - ToNum(ph0_139)) >= PTB_72)) && !(Truthy(Call(ptDone_118, V.Undef))))) {
ptIdle_113 = 1D;
InvokeC(me_95, "play", ref _mc990[83], ((V)("idle")));
InvokeC(opp_94, "play", ref _mc990[84], ((V)("idle")));
}
if ((string.Equals(phase_138.Str, "point") && ((ToNum(t_961) - ToNum(ph0_139)) > PTE_73))) {
if ((GeN(GetI(pts_133, 0), 7D) || GeN(GetI(pts_133, 1), 7D))) {
V won_994 = default;
phase_138.Set("done");
won_994 = (Gt(GetI(pts_133, 0), GetI(pts_133, 1)) ? V.True : V.False);
if (Truthy(won_994)) {
Invoke(ctx_41, "add", ((V)((50D + (best_135 * 5D)))), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.46))), ((V)("You win!")), ((V)("#ffe36e")));
} else {
InvokeC(ctx_41, "add", ref _mc990[85], ((V)((best_135 * 5D))));
}
InvokeC(ctx_41, "finish", ref _mc990[86], Lit(ref _sh[84], _ln[84], ((V)((Truthy(won_994) ? "You win!" : JsStrBuf.Begin().V(okName_93).S(" wins").End()))), ((V)(JsStrBuf.Begin().S("You ").V(GetI(pts_133, 0)).S(" \u2013 ").V(GetI(pts_133, 1)).S(" \u00b7 best rally ").N(best_135).End())), ((V)(900D))));
} else {
serveN_137++;
Call(newBall_149, V.Undef, ((V)((System.Math.Floor((serveN_137 / 2D)) % 2D))));
}
}
if (Truthy(((b_132 is var _t995 && !Truthy(_t995) ? _t995 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t996 && !Truthy(_t996) ? _t996 : (GtN(GetC(b_132, "vz", ref _ic972[216]), 0D) ? V.True : V.False)))) {
if (((ToNum(t_961) - ToNum(myHitAt_125)) > ((0.2 - (ToNum(skill_144) * 0.1)) * 1000D))) {
double tz_997 = 0;
V gx_998 = default;
double err_999 = 0;
tz_997 = ((ZO_56 - ToNum(GetC(b_132, "z", ref _ic972[217]))) / ToNum(GetC(b_132, "vz", ref _ic972[218])));
gx_998 = Add(GetC(b_132, "x", ref _ic972[219]), ((V)((ToNum(GetC(b_132, "vx", ref _ic972[220])) * tz_997))));
err_999 = (((1D - ToNum(skill_144)) * 0.16) * FdLibm.Sin(((ToNum(t_961) / 300D) + rally_134)));
if ((System.Math.Abs((ToNum(gx_998) - ToNum(ox_129))) > 0.04)) {
opSide_111 = Sign((ToNum(gx_998) - ToNum(ox_129)));
} else {
if (!(NumTruthy(opSide_111))) {
opSide_111 = opUT_106;
}
}
oxT_130 = Call(cl_19, V.Undef, ((V)(((ToNum(gx_998) - (opSide_111 * ToNum(Call(dOp_115, V.Undef, ((V)(opSide_111)))))) + err_999))), ((V)((-OXM_68))), ((V)(OXM_68)));
}
} else {
if ((!string.Equals(phase_138.Str, "serve") || SEqN(serve_136, 0D))) {
oxT_130 = Call(lerp_20, V.Undef, oxT_130, ((V)(0D)), ((V)((1D - FdLibm.Exp(((-ToNum(dt_960)) * 2D))))));
}
}
sp_964 = (Truthy(Call(stillNow_119, V.Undef, t_961)) ? 0D : (0.7 + (ToNum(skill_144) * 0.7)));
ox0_965 = ox_129;
ox_129 = Add(ox_129, Call(cl_19, V.Undef, ((V)((ToNum(oxT_130) - ToNum(ox_129)))), ((V)(((-sp_964) * ToNum(dt_960)))), ((V)((sp_964 * ToNum(dt_960))))));
if ((string.Equals(phase_138.Str, "serve") && SEqN(serve_136, 1D))) {
ox_129 = Call(lerp_20, V.Undef, ox_129, ((V)(0D)), ((V)(0.1)));
SetC(b_132, "x", Call(faceOp_117, V.Undef), ref _ic972[221]);
SetC(b_132, "y", ((V)(((TY_52 + 0.28) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_961) - ToNum(ph0_139)) / 240D))) * 0.12)))), ref _ic972[222]);
SetC(b_132, "z", ((V)((ZO_56 - 0.02))), ref _ic972[223]);
}
ov_131 = ((ToNum(ox_129) - ToNum(ox0_965)) / Max(ToNum(dt_960), 0.001));
windMe_966 = (Truthy((((b_132 is var _t1000 && !Truthy(_t1000) ? _t1000 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t1001 && !Truthy(_t1001) ? _t1001 : (LtN(GetC(b_132, "vz", ref _ic972[226]), 0D) ? V.True : V.False)) is var _t1002 && !Truthy(_t1002) ? _t1002 : (GtN(GetC(b_132, "z", ref _ic972[227]), ZP_55) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ToNum(GetC(b_132, "z", ref _ic972[224])) - ZP_55) / (-ToNum(GetC(b_132, "vz", ref _ic972[225])))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
windOp_967 = (Truthy((((b_132 is var _t1003 && !Truthy(_t1003) ? _t1003 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t1004 && !Truthy(_t1004) ? _t1004 : (GtN(GetC(b_132, "vz", ref _ic972[230]), 0D) ? V.True : V.False)) is var _t1005 && !Truthy(_t1005) ? _t1005 : (LtN(GetC(b_132, "z", ref _ic972[231]), ZO_56) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ZO_56 - ToNum(GetC(b_132, "z", ref _ic972[228]))) / ToNum(GetC(b_132, "vz", ref _ic972[229]))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
runMe_968 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(pv_128) / 1.6))), ((V)(0D)), ((V)(1D)));
runOp_969 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(ov_131) / 1.4))), ((V)(0D)), ((V)(1D)));
if (Truthy(((((b_132 is var _t1006 && !Truthy(_t1006) ? _t1006 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t1007 && !Truthy(_t1007) ? _t1007 : (LtN(GetC(b_132, "vz", ref _ic972[232]), 0D) ? V.True : V.False)) is var _t1008 && !Truthy(_t1008) ? _t1008 : (GtN(GetC(b_132, "z", ref _ic972[233]), ZP_55) ? V.True : V.False)) is var _t1009 && !Truthy(_t1009) ? _t1009 : (((ToNum(t_961) - ToNum(swingP_141)) > 600D) ? V.True : V.False)))) {
double tz_1010 = 0;
V gx_1011 = default;
tz_1010 = ((ToNum(GetC(b_132, "z", ref _ic972[234])) - ZP_55) / (-ToNum(GetC(b_132, "vz", ref _ic972[235]))));
gx_1011 = Add(GetC(b_132, "x", ref _ic972[236]), ((V)((ToNum(GetC(b_132, "vx", ref _ic972[237])) * tz_1010))));
if (Truthy((((tz_1010 < 0.075) ? V.True : V.False) is var _t1012 && !Truthy(_t1012) ? _t1012 : Call(reachMe_122, V.Undef, gx_1011, ((V)(0.08)))))) {
swingP_141 = ((V)((ToNum(Add(t_961, ((V)((tz_1010 * 1000D))))) - 60D)));
}
}
if (Truthy(((((b_132 is var _t1013 && !Truthy(_t1013) ? _t1013 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t1014 && !Truthy(_t1014) ? _t1014 : (GtN(GetC(b_132, "vz", ref _ic972[238]), 0D) ? V.True : V.False)) is var _t1015 && !Truthy(_t1015) ? _t1015 : (LtN(GetC(b_132, "z", ref _ic972[239]), ZO_56) ? V.True : V.False)) is var _t1016 && !Truthy(_t1016) ? _t1016 : (((ToNum(t_961) - ToNum(swingO_142)) > 600D) ? V.True : V.False)))) {
double tz_1017 = 0;
V gx_1018 = default;
tz_1017 = ((ZO_56 - ToNum(GetC(b_132, "z", ref _ic972[240]))) / ToNum(GetC(b_132, "vz", ref _ic972[241])));
gx_1018 = Add(GetC(b_132, "x", ref _ic972[242]), ((V)((ToNum(GetC(b_132, "vx", ref _ic972[243])) * tz_1017))));
if (((tz_1017 < 0.075) && (System.Math.Abs((ToNum(gx_1018) - ToNum(Call(faceOp_117, V.Undef)))) < 0.2))) {
swingO_142 = ((V)((ToNum(Add(t_961, ((V)((tz_1017 * 1000D))))) - 60D)));
}
}
fc_970 = Call(reactF_120, V.Undef, t_961);
{
V swM_1019 = default;
V swO_1020 = default;
double st_1021 = 0;
swM_1019 = ((((ToNum(t_961) - ToNum(swingP_141)) > (-60D)) && ((ToNum(t_961) - ToNum(swingP_141)) < 450D)) ? V.True : V.False);
swO_1020 = ((((ToNum(t_961) - ToNum(swingO_142)) > (-60D)) && ((ToNum(t_961) - ToNum(swingO_142)) < 450D)) ? V.True : V.False);
if ((!(Truthy(swM_1019)) && !(Truthy(GetC(api_156, "_done", ref _ic972[244]))))) {
double s_1022 = 0;
s_1022 = 0D;
if (Truthy((((b_132 is var _t1023 && !Truthy(_t1023) ? _t1023 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t1024 && !Truthy(_t1024) ? _t1024 : (LtN(GetC(b_132, "vz", ref _ic972[245]), 0D) ? V.True : V.False)) is var _t1025 && !Truthy(_t1025) ? _t1025 : (GtN(GetC(b_132, "z", ref _ic972[246]), ZP_55) ? V.True : V.False)))) {
double tz_1026 = 0;
V gx_1027 = default;
tz_1026 = ((ZP_55 - ToNum(GetC(b_132, "z", ref _ic972[247]))) / ToNum(GetC(b_132, "vz", ref _ic972[248])));
gx_1027 = Add(GetC(b_132, "x", ref _ic972[249]), ((V)((ToNum(GetC(b_132, "vx", ref _ic972[250])) * tz_1026))));
if (((tz_1026 < 0.45) && (System.Math.Abs((ToNum(gx_1027) - px_126)) > 0.04))) {
s_1022 = Sign((ToNum(gx_1027) - px_126));
}
}
if ((!(NumTruthy(s_1022)) && (System.Math.Abs(pv_128) > 0.3))) {
s_1022 = Sign(pv_128);
}
if (NumTruthy(s_1022)) {
meUT_104 = s_1022;
}
}
if (!(Truthy(swO_1020))) {
double s_1028 = 0;
s_1028 = (Truthy(((b_132 is var _t1029 && !Truthy(_t1029) ? _t1029 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t1030 && !Truthy(_t1030) ? _t1030 : (GtN(GetC(b_132, "vz", ref _ic972[251]), 0D) ? V.True : V.False))) ? opSide_111 : 0D);
if ((!(NumTruthy(s_1028)) && (System.Math.Abs(ov_131) > 0.3))) {
s_1028 = Sign(ov_131);
}
if (NumTruthy(s_1028)) {
opUT_106 = s_1028;
}
}
st_1021 = ((2D * ToNum(dt_960)) / SWT_71);
meU_103 = Add(meU_103, Call(cl_19, V.Undef, ((V)((meUT_104 - ToNum(meU_103)))), ((V)((-st_1021))), ((V)(st_1021))));
opU_105 = Add(opU_105, Call(cl_19, V.Undef, ((V)((opUT_106 - ToNum(opU_105)))), ((V)((-st_1021))), ((V)(st_1021))));
wMe_107 = Call(SM_58, V.Undef, ((V)((ToNum(Add(meU_103, ((V)(1D)))) / 2D))));
wOp_108 = Call(SM_58, V.Undef, ((V)((ToNum(Add(opU_105, ((V)(1D)))) / 2D))));
if (Truthy(GetC(me_95, "I", ref _ic972[252]))) {
SetC(GetC(me_95, "I", ref _ic972[254]), "propArm", GetC((GeN(wMe_107, 0.5) ? ME_98 : MEL_101), "arm", ref _ic972[253]), ref _ic972[255]);
SetC(GetC(me_95, "I", ref _ic972[257]), "propK", (GtN(fc_970, 0.5) ? ((V)((-999D))) : GetC(ME_98, "pk", ref _ic972[256])), ref _ic972[258]);
}
if (Truthy(GetC(opp_94, "I", ref _ic972[259]))) {
SetC(GetC(opp_94, "I", ref _ic972[261]), "propArm", GetC((GeN(wOp_108, 0.5) ? OP_99 : OPL_102), "arm", ref _ic972[260]), ref _ic972[262]);
SetC(GetC(opp_94, "I", ref _ic972[263]), "propK", (GtN(fc_970, 0.5) ? ((V)((-999D))) : V.Null), ref _ic972[264]);
}
}
if (!(Truthy(GetC(api_156, "_done", ref _ic972[265])))) {
rMe_109 = Call(poseCreature_155, V.Undef, me_95, ME_98, MEL_101, wMe_107, Call(swingPose_154, V.Undef, windMe_966, ((V)((ToNum(t_961) - ToNum(swingP_141))))), runMe_968, dt_960, ((V)(180D)), Call(cl_19, V.Undef, ((V)((pv_128 * 6D))), ((V)((-14D))), ((V)(14D))), Lit(ref _sh[85], _ln[85], Call(cl_19, V.Undef, ((V)((pv_128 * 5D))), ((V)((-7D))), ((V)(7D))), ((V)((string.Equals(phase_138.Str, "point") ? 0D : 0.2)))), ((V)((1D - ToNum(fc_970)))));
}
rOp_110 = Call(poseCreature_155, V.Undef, opp_94, OP_99, OPL_102, wOp_108, Call(swingPose_154, V.Undef, windOp_967, ((V)((ToNum(t_961) - ToNum(swingO_142))))), runOp_969, dt_960, ((V)(0D)), Call(cl_19, V.Undef, ((V)(((-ov_131) * 6D))), ((V)((-16D))), ((V)(16D))), Lit(ref _sh[86], _ln[86], Call(cl_19, V.Undef, ((V)(((-ov_131) * 5D))), ((V)((-7D))), ((V)(7D)))), ((V)((1D - ToNum(fc_970)))));
pvPrev_147 = pv_128;
{
V mq_1031 = default;
V oq_1032 = default;
mq_1031 = ((SEqN(meU_103, 1D) && !(Truthy(fc_970))) ? ME_98 : ((SEqN(meU_103, (-1D)) && !(Truthy(fc_970))) ? MEL_101 : V.Null));
oq_1032 = ((SEqN(opU_105, 1D) && !(Truthy(fc_970))) ? OP_99 : ((SEqN(opU_105, (-1D)) && !(Truthy(fc_970))) ? OPL_102 : V.Null));
if (Truthy((((((mq_1031 is var _t1033 && !Truthy(_t1033) ? _t1033 : (GtN(t_961, 600D) ? V.True : V.False)) is var _t1034 && !Truthy(_t1034) ? _t1034 : (LtN(GetC(mq_1031, "offN", ref _ic972[266]), 6D) ? V.True : V.False)) is var _t1035 && !Truthy(_t1035) ? _t1035 : (LtN(windMe_966, 0.05) ? V.True : V.False)) is var _t1036 && !Truthy(_t1036) ? _t1036 : (((ToNum(t_961) - ToNum(swingP_141)) > 700D) ? V.True : V.False)) is var _t1037 && !Truthy(_t1037) ? _t1037 : (LtN(runMe_968, 0.05) ? V.True : V.False)))) {
Call(learn_123, V.Undef, me_95, mq_1031);
}
if (Truthy((((((oq_1032 is var _t1038 && !Truthy(_t1038) ? _t1038 : (GtN(t_961, 600D) ? V.True : V.False)) is var _t1039 && !Truthy(_t1039) ? _t1039 : (LtN(GetC(oq_1032, "offN", ref _ic972[267]), 6D) ? V.True : V.False)) is var _t1040 && !Truthy(_t1040) ? _t1040 : (LtN(windOp_967, 0.05) ? V.True : V.False)) is var _t1041 && !Truthy(_t1041) ? _t1041 : (((ToNum(t_961) - ToNum(swingO_142)) > 700D) ? V.True : V.False)) is var _t1042 && !Truthy(_t1042) ? _t1042 : (LtN(runOp_969, 0.05) ? V.True : V.False)))) {
Call(learn_123, V.Undef, opp_94, oq_1032);
}
}
{
Tup g_1043 = default;
double k_1044 = 0;
g_1043 = CallT(P_46, V.Undef, ((V)(px_126)), ((V)((TY_52 + 0.11))), ((V)(ZP_55)));
k_1044 = (MESZ_96 / 100D);
InvokeC(me_95, "set", ref _mc990[87], g_1043.Get(0), ((V)(((ToNum(g_1043.Get(1)) - (ToNum(Call(lerp_20, V.Undef, GetI(GetC(MEL_101, "off", ref _ic972[268]), 1), GetI(GetC(ME_98, "off", ref _ic972[269]), 1), wMe_107)) * k_1044)) - ToNum(Call(hopY_121, V.Undef, (true ? V.True : V.False), ((V)(MESZ_96))))))), ((V)(MESZ_96)));
}
{
Tup g_1045 = default;
double k_1046 = 0;
g_1045 = CallT(P_46, V.Undef, ox_129, ((V)((TY_52 + 0.12))), ((V)(ZO_56)));
k_1046 = (OPSZ_97 / 100D);
InvokeC(opp_94, "set", ref _mc990[88], g_1045.Get(0), ((V)(((ToNum(g_1045.Get(1)) - (ToNum(Call(lerp_20, V.Undef, GetI(GetC(OPL_102, "off", ref _ic972[270]), 1), GetI(GetC(OP_99, "off", ref _ic972[271]), 1), wOp_108)) * k_1046)) - ToNum(Call(hopY_121, V.Undef, (false ? V.True : V.False), ((V)(OPSZ_97))))))), ((V)(OPSZ_97)));
}
{
double pan_1047 = 0;
V tr_1048 = default;
pan_1047 = (PAN0_61 - (px_126 * PANK_62));
tr_1048 = ((V)(JsStrBuf.Begin().S("translateX(").V(Call(r2_21, V.Undef, ((V)(((pan_1047 / ToNum(W_44)) * 100D))))).S("%)").End()));
InvokeC(Arr(scene_77, bg_42, oppL_78, tbl_79, GetC(ctx_41, "crl", ref _ic972[276]), fg_43), "forEach", ref _mc990[89], Fn((V _arrowThis1056, int _argc1049, V e_1055, V _a1052, V _a1053, V _a1054, V[] _rest1050) => {
IC[] _ic1057 = _ic;
if (!SEq(GetC(GetC(e_1055, "style", ref _ic1057[272]), "transform", ref _ic1057[273]), tr_1048)) {
SetC(GetC(e_1055, "style", ref _ic1057[274]), "transform", tr_1048, ref _ic1057[275]);
}
return default;
}, 1, "", true));
}
if (Truthy(b_132)) {
Tup s_1058 = default;
double r_1059 = 0;
V lay_1060 = default;
V onT_1061 = default;
double gy_1062 = 0;
Tup g0_1063 = default;
V hk_1064 = default;
s_1058 = CallT(P_46, V.Undef, GetC(b_132, "x", ref _ic972[277]), GetC(b_132, "y", ref _ic972[278]), GetC(b_132, "z", ref _ic972[279]));
r_1059 = Max(3.4, ((BR_54 * ToNum(s_1058.Get(2))) * 1.4));
InvokeC(ball_89, "setAttribute", ref _mc990[90], ((V)("cx")), Call(r2_21, V.Undef, s_1058.Get(0)));
InvokeC(ball_89, "setAttribute", ref _mc990[91], ((V)("cy")), Call(r2_21, V.Undef, s_1058.Get(1)));
InvokeC(ball_89, "setAttribute", ref _mc990[92], ((V)("r")), Call(r2_21, V.Undef, ((V)(r_1059))));
lay_1060 = (GtN(GetC(b_132, "z", ref _ic972[281]), ZN_51) ? ballFar_84 : (GtN(GetC(b_132, "z", ref _ic972[280]), 0.2) ? ballNear_86 : ballBack_87));
if (!SEq(GetC(ball_89, "parentNode", ref _ic972[282]), lay_1060)) {
InvokeC(lay_1060, "appendChild", ref _mc990[93], trail_90);
InvokeC(lay_1060, "appendChild", ref _mc990[94], ball_89);
}
if (!SEq(GetC(ballSh_88, "parentNode", ref _ic972[283]), (GtN(GetC(b_132, "z", ref _ic972[284]), ZN_51) ? tbl_79 : ballNear_86))) {
if (GtN(GetC(b_132, "z", ref _ic972[285]), ZN_51)) {
InvokeC(tbl_79, "insertBefore", ref _mc990[95], ballSh_88, ballFar_84);
} else {
InvokeC(ballNear_86, "insertBefore", ref _mc990[96], ballSh_88, GetC(ballNear_86, "firstChild", ref _ic972[286]));
}
}
onT_1061 = ((((System.Math.Abs(ToNum(GetC(b_132, "x", ref _ic972[287]))) <= TW_48) && GeN(GetC(b_132, "z", ref _ic972[288]), Z0_49)) && LeN(GetC(b_132, "z", ref _ic972[289]), Z1_50)) ? V.True : V.False);
gy_1062 = (Truthy(onT_1061) ? TY_52 : 0D);
g0_1063 = CallT(P_46, V.Undef, GetC(b_132, "x", ref _ic972[290]), ((V)(gy_1062)), GetC(b_132, "z", ref _ic972[291]));
hk_1064 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(b_132, "y", ref _ic972[292])) - gy_1062) / 1D)))), ((V)(0.2)), ((V)(1D)));
InvokeC(ballSh_88, "setAttribute", ref _mc990[97], ((V)("cx")), Call(r2_21, V.Undef, g0_1063.Get(0)));
InvokeC(ballSh_88, "setAttribute", ref _mc990[98], ((V)("cy")), Call(r2_21, V.Undef, g0_1063.Get(1)));
InvokeC(ballSh_88, "setAttribute", ref _mc990[99], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((r_1059 * 1.2) * ToNum(hk_1064))))));
InvokeC(ballSh_88, "setAttribute", ref _mc990[100], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((r_1059 * 0.5) * ToNum(hk_1064))))));
InvokeC(ballSh_88, "setAttribute", ref _mc990[101], ((V)("opacity")), Call(r2_21, V.Undef, ((V)((0.35 * ToNum(hk_1064))))));
PushC(trailPts_145, ref _mc990[102], Arr(s_1058.Get(0), s_1058.Get(1)));
if (GtN(GetLen(trailPts_145), 6D)) {
InvokeC(trailPts_145, "shift", ref _mc990[103]);
}
InvokeC(trail_90, "setAttribute", ref _mc990[106], ((V)("d")), ((V)((string.Equals(phase_138.Str, "play") ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(trailPts_145, "map", ref _mc990[104], Fn((V _arrowThis1072, int _argc1065, V q_1071, V _a1068, V _a1069, V _a1070, V[] _rest1066) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetI(q_1071, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(q_1071, 1))).End()));
}, 1, "", true)), "join", ref _mc990[105], ((V)("L")))).End() : ""))));
}
return default;
}, 2, "update", false)).Put("destroy", Fn((V _self1073, int _argc1074, V _a1076, V _a1077, V _a1078, V _a1079, V[] _rest1075) => {
MC[] _mc1090 = _mc;
IC[] _ic1089 = _ic;
if (_self1073.IsNullish) _self1073 = GlobalV;
InvokeC(Arr(bg_42, GetC(ctx_41, "crl", ref _ic1089[295]), fg_43), "forEach", ref _mc1090[107], Fn((V _arrowThis1087, int _argc1080, V e_1086, V _a1083, V _a1084, V _a1085, V[] _rest1081) => {
IC[] _ic1088 = _ic;
SetC(GetC(e_1086, "style", ref _ic1088[293]), "transform", ((V)("")), ref _ic1088[294]);
return default;
}, 1, "", true));
InvokeC(Arr(me_95, opp_94), "forEach", ref _mc1090[108], Fn((V _arrowThis1098, int _argc1091, V c_1097, V _a1094, V _a1095, V _a1096, V[] _rest1092) => {
IC[] _ic1099 = _ic;
if (Truthy(GetC(c_1097, "I", ref _ic1099[296]))) {
SetC(GetC(c_1097, "I", ref _ic1099[297]), "propFn", V.Null, ref _ic1099[298]);
SetC(GetC(c_1097, "I", ref _ic1099[299]), "propArm", V.Null, ref _ic1099[300]);
SetC(GetC(c_1097, "I", ref _ic1099[301]), "propK", V.Null, ref _ic1099[302]);
}
return default;
}, 1, "", true));
InvokeC(opp_94, "destroy", ref _mc1090[109]);
InvokeC(oppL_78, "remove", ref _mc1090[110]);
InvokeC(tbl_79, "remove", ref _mc1090[111]);
InvokeC(scene_77, "remove", ref _mc1090[112]);
return default;
}, 0, "destroy", false)).V;
InvokeC(ballFarSh_83, "remove", ref _mc574[113]);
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
