// yg-pong.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_pong_js
    {

        // eo (yg-pong.js:35), called directly
        static double H434(double u_435) { return (1D - ((1D - u_435) * (1D - u_435))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(287);
_mc = NewMC(105);
_sh = new Shape[75];
_ln = new string[][] {
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "transform" },
new string[] { "fill" },
new string[] { "fill", "opacity" },
new string[] { "fill" },
new string[] { "d", "stroke", "stroke-width", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "d", "fill", "stroke", "stroke-width" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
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
new string[] { "d", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "d", "fill", "stroke", "stroke-width" },
new string[] { "d", "stroke", "stroke-width" },
new string[] { "d", "stroke", "stroke-width", "fill" },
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
MC[] _mc1008 = _mc;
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
InvokeC(YG_16, "add", ref _mc1008[104], NewObj(11).Put("id", ((V)("pong"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Ping-Pong"))).Put("item", ((V)("Ping-Pong Table"))).Put("color", ((V)("#2f9e6f"))).Put("icon", ICON_24).Put("stars", Arr(((V)(100D)), ((V)(160D)), ((V)(220D)))).Put("coinK", ((V)(0.25))).Put("hint", ((V)("Slide left and right to move \u00b7 first to 7"))).Put("how", Arr(((V)("Slide your finger left and right: your creature runs to the ball and swings by itself.")), ((V)("Hit it on the paddle's edge (or while running) to angle your shot.")), ((V)("First to 7 wins. Long rallies score extra!")))).Put("make", Fn((V _self34, int _argc35, V ctx_41, V _a38, V _a39, V _a40, V[] _rest36) => {
MC[] _mc482 = _mc;
IC[] _ic483 = _ic;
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
a_234 = CallT(gp_166, V.Undef, ((V)((-3.4))), ((V)((GZ_57 - 0.9))));
k_235 = a_234.Get(2);
X_236 = Fn((V _arrowThis245, int _argc238, V v_244, V _a241, V _a242, V _a243, V[] _rest239) => {
return Call(r2_21, V.Undef, Add(a_234.Get(0), ((V)((ToNum(v_244) * ToNum(k_235))))));
}, 1, "", true);
Y_237 = Fn((V _arrowThis253, int _argc246, V v_252, V _a249, V _a250, V _a251, V[] _rest247) => {
return Call(r2_21, V.Undef, ((V)((ToNum(a_234.Get(1)) - (ToNum(v_252) * ToNum(k_235))))));
}, 1, "", true);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], ((V)(JsStrBuf.Begin().S("M").V(Call(X_236, V.Undef, ((V)((-0.8))))).S(" ").V(Call(Y_237, V.Undef, ((V)(0D)))).S("V").V(Call(Y_237, V.Undef, ((V)(1.7)))).S("H").V(Call(X_236, V.Undef, ((V)(0.8)))).S("V").V(Call(Y_237, V.Undef, ((V)(0D)))).S("Z").End())), ((V)("#b9d0e6")), ((V)("#4b3b22")), ((V)(1.6))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[8], _ln[8], ((V)(JsStrBuf.Begin().S("M").V(Call(X_236, V.Undef, ((V)((-0.95))))).S(" ").V(Call(Y_237, V.Undef, ((V)(1.65)))).S("L").V(Call(X_236, V.Undef, ((V)(0D)))).S(" ").V(Call(Y_237, V.Undef, ((V)(2.35)))).S("L").V(Call(X_236, V.Undef, ((V)(0.95)))).S(" ").V(Call(Y_237, V.Undef, ((V)(1.65)))).S("Z").End())), ((V)("#d9826a")), ((V)("#4b3b22")), ((V)(1.6)), ((V)("round"))), sv_164);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[9], _ln[9], Call(X_236, V.Undef, ((V)((-0.32)))), Call(Y_237, V.Undef, ((V)(1.35))), Call(r2_21, V.Undef, ((V)((0.64 * ToNum(k_235))))), Call(r2_21, V.Undef, ((V)((1.35 * ToNum(k_235))))), ((V)("#8faecb")), ((V)("#ffffff")), ((V)(1.2))), sv_164);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[10], _ln[10], Call(X_236, V.Undef, ((V)(0.22))), Call(Y_237, V.Undef, ((V)(0.7))), ((V)(1.3)), ((V)("#e6c060"))), sv_164);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[11], _ln[11], Call(X_236, V.Undef, ((V)((-0.68)))), Call(Y_237, V.Undef, ((V)(1.35))), Call(r2_21, V.Undef, ((V)((0.26 * ToNum(k_235))))), Call(r2_21, V.Undef, ((V)((0.3 * ToNum(k_235))))), ((V)("#3f6a88")), ((V)("#ffffff")), ((V)(1D))), sv_164);
}
{
Tup a_254 = default;
V k_255 = default;
a_254 = CallT(gp_166, V.Undef, ((V)((-1.9))), ((V)((GZ_57 - 0.7))));
k_255 = a_254.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[12], _ln[12], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_254.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_254.Get(1))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_254.Get(1)) - (1.7 * ToNum(k_255))))))).End())), ((V)("#7a5034")), Call(r2_21, V.Undef, ((V)((0.06 * ToNum(k_255)))))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[13], _ln[13], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_254.Get(0)) - (0.2 * ToNum(k_255))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_254.Get(1)) - (1.6 * ToNum(k_255))))))).S("H").V(Call(r2_21, V.Undef, Add(a_254.Get(0), ((V)((0.2 * ToNum(k_255))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_254.Get(1)) - (1.95 * ToNum(k_255))))))).S("L").V(Call(r2_21, V.Undef, a_254.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_254.Get(1)) - (2.15 * ToNum(k_255))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_254.Get(0)) - (0.2 * ToNum(k_255))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_254.Get(1)) - (1.95 * ToNum(k_255))))))).S("Z").End())), ((V)("#e8956a"))), sv_164);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[14], _ln[14], Call(r2_21, V.Undef, a_254.Get(0)), Call(r2_21, V.Undef, ((V)((ToNum(a_254.Get(1)) - (1.82 * ToNum(k_255)))))), Call(r2_21, V.Undef, ((V)((0.05 * ToNum(k_255))))), ((V)("#3a2a20"))), sv_164);
}
{
Tup a_256 = default;
V k_257 = default;
a_256 = CallT(gp_166, V.Undef, ((V)(2.6)), ((V)((GZ_57 - 1D))));
k_257 = a_256.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[15], _ln[15], Call(r2_21, V.Undef, ((V)((ToNum(a_256.Get(0)) - (0.3 * ToNum(k_257)))))), Call(r2_21, V.Undef, a_256.Get(1)), Call(r2_21, V.Undef, ((V)((1D * ToNum(k_257))))), Call(r2_21, V.Undef, ((V)((0.2 * ToNum(k_257))))), ((V)("#2a4a20")), ((V)(0.22))), sv_164);
Invoke(GetC(YG_16, "ST", ref _ic179[23]), "tree", sv_164, a_256.Get(0), a_256.Get(1), ((V)((((3.9 * ToNum(k_257)) / 140D) * 1D))), GetC(GetC(YG_16, "ST", ref _ic179[21]), "LIVE", ref _ic179[22]), ((V)(77D)), ((V)("apple")));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[16], _ln[16], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_256.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_256.Get(1)) - (1.9 * ToNum(k_257))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_256.Get(0)) - (0.9 * ToNum(k_257))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_256.Get(1)) - (2D * ToNum(k_257))))))).End())), ((V)("#7a5034")), Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_257)))))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[17], _ln[17], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_256.Get(0)) - (0.7 * ToNum(k_257))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_256.Get(1)) - (1.98 * ToNum(k_257))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_256.Get(1)) - (0.75 * ToNum(k_257))))))).End())), ((V)("#5a5a5a")), ((V)(1D))), sv_164);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[18], _ln[18], Call(r2_21, V.Undef, ((V)((ToNum(a_256.Get(0)) - (0.7 * ToNum(k_257)))))), Call(r2_21, V.Undef, ((V)((ToNum(a_256.Get(1)) - (0.6 * ToNum(k_257)))))), Call(r2_21, V.Undef, ((V)((0.22 * ToNum(k_257))))), Call(r2_21, V.Undef, ((V)((0.16 * ToNum(k_257))))), ((V)("none")), ((V)("#2a2a32")), Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_257)))))), sv_164);
}
{
double sd_258 = 0;
V rnd_259 = default;
sd_258 = 9D;
rnd_259 = Fn((V _arrowThis266, int _argc260, V _a262, V _a263, V _a264, V _a265, V[] _rest261) => {
return ((V)(((sd_258 = (((sd_258 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_267 = 0;
i_267 = 0D;
while (true) {
if (!((i_267 < 150D))) break;
double x_269 = 0;
double z_270 = 0;
Tup a_271 = default;
double k_272 = 0;
x_269 = ((-6.5) + (ToNum(Call(rnd_259, V.Undef)) * 13D));
z_270 = ((-0.6) + (ToNum(Call(rnd_259, V.Undef)) * (GZ_57 - 1D)));
a_271 = CallT(gp_166, V.Undef, ((V)(x_269)), ((V)(z_270)));
k_272 = (ToNum(a_271.Get(2)) / 100D);
if ((((System.Math.Abs(x_269) < 1.45) && (z_270 > (-0.05))) && (z_270 < 3.75))) {
goto _cont268;
}
if (NumTruthy((i_267 % 6D))) {
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[19], _ln[19], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_271.Get(0)) - (3D * k_272)))))).S(" ").V(Call(r2_21, V.Undef, a_271.Get(1))).S("q").V(Call(r2_21, V.Undef, ((V)(k_272)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-6D) * k_272))))).S(" ").V(Call(r2_21, V.Undef, ((V)((2D * k_272))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-8D) * k_272))))).S("q").V(Call(r2_21, V.Undef, ((V)((0.5 * k_272))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_272))))).S(" ").V(Call(r2_21, V.Undef, ((V)((1.6 * k_272))))).S(" ").V(Call(r2_21, V.Undef, ((V)((8D * k_272))))).S("q").V(Call(r2_21, V.Undef, ((V)(k_272)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-5D) * k_272))))).S(" ").V(Call(r2_21, V.Undef, ((V)((3D * k_272))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-7D) * k_272))))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.6) * k_272))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_272))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.4 * k_272))))).S(" ").V(Call(r2_21, V.Undef, ((V)((7D * k_272))))).S("Z").End())), ((V)("#5fae46"))), sv_164);
} else {
{
double j_273 = 0;
j_273 = 0D;
while (true) {
if (!((j_273 < 5D))) break;
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[20], _ln[20], Call(r2_21, V.Undef, Add(a_271.Get(0), ((V)(((FdLibm.Cos((j_273 * 1.2566)) * 2.4) * k_272))))), Call(r2_21, V.Undef, Add(a_271.Get(1), ((V)(((FdLibm.Sin((j_273 * 1.2566)) * 1.4) * k_272))))), Call(r2_21, V.Undef, ((V)((1.8 * k_272)))), ((V)("#ffffff"))), sv_164);
j_273++;
}
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[21], _ln[21], Call(r2_21, V.Undef, a_271.Get(0)), Call(r2_21, V.Undef, a_271.Get(1)), Call(r2_21, V.Undef, ((V)((1.2 * k_272)))), ((V)("#ffc93a"))), sv_164);
}
_cont268: ;
i_267++;
}
}
}
Call(quad_80, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0.001)), ((V)(3.75)))), Lit(ref _sh[22], _ln[22], ((V)("url(#ppStone)"))), sv_164);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[23], _ln[23], ((V)((-160D))), ((V)(150D)), Add(W_44, ((V)(320D))), ((V)((ToNum(H_45) - 150D))), ((V)("#ffffff")), ((V)("url(#ppGrain)")), ((V)("url(#ppPatioC)")), ((V)(0.8))), sv_164);
{
V cp_275 = default;
cp_275 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[24], _ln[24], ((V)("ppPatioC"))), InvokeC(sv_164, "querySelector", ref _mc196[2], ((V)("defs"))));
Call(quad_80, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0D)), ((V)(3.75)))), NewObj(0).V, cp_275);
}
{
V g_276 = default;
g_276 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[25], _ln[25], ((V)("#9c917f")), ((V)(1.1)), ((V)(0.85))), sv_164);
{
double z_277 = 0;
double r_278 = 0;
z_277 = (-0.05);
r_278 = 0D;
while (true) {
if (!((z_277 < 3.75))) break;
Call(line_81, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.002)), ((V)(z_277))), Arr(((V)(1.45)), ((V)(0.002)), ((V)(z_277)))), NewObj(0).V, g_276);
{
double x_280 = 0;
x_280 = ((-1.45) + (NumTruthy((r_278 % 2D)) ? 0.3 : 0D));
while (true) {
if (!((x_280 < 1.45))) break;
Call(line_81, V.Undef, Arr(Arr(((V)(x_280)), ((V)(0.002)), ((V)(z_277))), Arr(((V)(x_280)), ((V)(0.002)), ((V)(Min(3.75, (z_277 + 0.42)))))), NewObj(0).V, g_276);
x_280 = (x_280 + 0.6);
}
}
z_277 = (z_277 + 0.42);
r_278++;
}
}
}
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(0.5))), Arr(((V)(0.9)), ((V)(2.9))), Arr(((V)((-0.3))), ((V)(3.4))), Arr(((V)(1.25)), ((V)(1.2)))), "forEach", ref _mc196[3], Fn((V _arrowThis293, int _argc282, V _a284, V _a285, V _a286, V _a287, V[] _rest283) => {
Tup a_294 = default;
V k_295 = default;
V x_290 = default;
V z_292 = default;
{ V _t288 = ListOf(_a284);
{ V _t289 = GetIdx(_t288, 0D);
x_290 = _t289; }
{ V _t291 = GetIdx(_t288, 1D);
z_292 = _t291; }
}
a_294 = CallT(gp_166, V.Undef, x_290, z_292);
k_295 = a_294.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[26], _ln[26], Call(r2_21, V.Undef, a_294.Get(0)), Call(r2_21, V.Undef, a_294.Get(1)), Call(r2_21, V.Undef, ((V)((0.12 * ToNum(k_295))))), Call(r2_21, V.Undef, ((V)((0.03 * ToNum(k_295))))), ((V)("#6f9a4a")), ((V)(0.5))), sv_164);
return default;
}, 1, "", true));
Call(quad_80, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.02)))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.02))))), Lit(ref _sh[27], _ln[27], ((V)("#a89e8c"))), sv_164);
Call(quad_80, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.8))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.8)))), Lit(ref _sh[28], _ln[28], ((V)("#a89e8c"))), sv_164);
Call(quad_80, V.Undef, Arr(Arr(((V)(((-TW_48) + 0D))), ((V)(0.004)), ((V)((Z0_49 + 0.35)))), Arr(((V)((TW_48 + 0.25))), ((V)(0.004)), ((V)((Z0_49 + 0.35)))), Arr(((V)((TW_48 + 0.45))), ((V)(0.004)), ((V)((Z1_50 - 0.1)))), Arr(((V)(((-TW_48) + 0.2))), ((V)(0.004)), ((V)((Z1_50 - 0.1))))), Lit(ref _sh[29], _ln[29], ((V)("#2a2018")), ((V)(0.22))), sv_164);
InvokeC(Arr(Arr(((V)((-1.3))), ((V)(3.55))), Arr(((V)(1.3)), ((V)(3.55)))), "forEach", ref _mc196[6], Fn((V _arrowThis307, int _argc296, V _a298, V _a299, V _a300, V _a301, V[] _rest297) => {
MC[] _mc325 = _mc;
Tup a_308 = default;
V k_309 = default;
V x_304 = default;
V z_306 = default;
{ V _t302 = ListOf(_a298);
{ V _t303 = GetIdx(_t302, 0D);
x_304 = _t303; }
{ V _t305 = GetIdx(_t302, 1D);
z_306 = _t305; }
}
a_308 = CallT(gp_166, V.Undef, x_304, z_306);
k_309 = a_308.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_308.Get(0)) - (0.17 * ToNum(k_309))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_308.Get(1)) - (0.36 * ToNum(k_309))))))).S("H").V(Call(r2_21, V.Undef, Add(a_308.Get(0), ((V)((0.17 * ToNum(k_309))))))).S("L").V(Call(r2_21, V.Undef, Add(a_308.Get(0), ((V)((0.13 * ToNum(k_309))))))).S(" ").V(Call(r2_21, V.Undef, a_308.Get(1))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(a_308.Get(0)) - (0.13 * ToNum(k_309))))))).S("Z").End())), ((V)("#c96a44"))), sv_164);
InvokeC(Arr(Arr(((V)((-0.12))), ((V)((-0.5))), ((V)(0.14))), Arr(((V)(0.1)), ((V)((-0.54))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.66))), ((V)(0.15))), Arr(((V)((-0.04))), ((V)((-0.4))), ((V)(0.12)))), "forEach", ref _mc325[4], Fn((V _arrowThis324, int _argc310, V _a312, V i_316, V _a314, V _a315, V[] _rest311) => {
V dx_319 = default;
V dy_321 = default;
V r_323 = default;
{ V _t317 = ListOf(_a312);
{ V _t318 = GetIdx(_t317, 0D);
dx_319 = _t318; }
{ V _t320 = GetIdx(_t317, 1D);
dy_321 = _t320; }
{ V _t322 = GetIdx(_t317, 2D);
r_323 = _t322; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[31], _ln[31], Call(r2_21, V.Undef, Add(a_308.Get(0), ((V)((ToNum(dx_319) * ToNum(k_309)))))), Call(r2_21, V.Undef, Add(a_308.Get(1), ((V)((ToNum(dy_321) * ToNum(k_309)))))), Call(r2_21, V.Undef, ((V)((ToNum(r_323) * ToNum(k_309))))), ((V)((NumTruthy((ToNum(i_316) % 2D)) ? "#4f9a3e" : "#5aa84a")))), sv_164);
}, 2, "", true));
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.58)))), Arr(((V)(0.09)), ((V)((-0.62)))), Arr(((V)(0.02)), ((V)((-0.46))))), "forEach", ref _mc325[5], Fn((V _arrowThis338, int _argc326, V _a328, V i_332, V _a330, V _a331, V[] _rest327) => {
V dx_335 = default;
V dy_337 = default;
{ V _t333 = ListOf(_a328);
{ V _t334 = GetIdx(_t333, 0D);
dx_335 = _t334; }
{ V _t336 = GetIdx(_t333, 1D);
dy_337 = _t336; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[32], _ln[32], Call(r2_21, V.Undef, Add(a_308.Get(0), ((V)((ToNum(dx_335) * ToNum(k_309)))))), Call(r2_21, V.Undef, Add(a_308.Get(1), ((V)((ToNum(dy_337) * ToNum(k_309)))))), Call(r2_21, V.Undef, ((V)(((0.04 * ToNum(k_309)) + 0.4)))), GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_332)), sv_164);
}, 2, "", true));
return default;
}, 1, "", true));
{
Tup a_339 = default;
V k_340 = default;
a_339 = CallT(gp_166, V.Undef, ((V)(1.75)), ((V)(2.4)));
k_340 = a_339.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[33], _ln[33], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_339.Get(0)) - (0.13 * ToNum(k_340))))))).S(" ").V(Call(r2_21, V.Undef, a_339.Get(1))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_339.Get(1)) - (0.22 * ToNum(k_340))))))).S("H").V(Call(r2_21, V.Undef, Add(a_339.Get(0), ((V)((0.13 * ToNum(k_340))))))).S("V").V(Call(r2_21, V.Undef, a_339.Get(1))).S("Z").End())), ((V)("#4fa8e8")), ((V)("#2f78b8")), ((V)(0.8))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[34], _ln[34], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, Add(a_339.Get(0), ((V)((0.13 * ToNum(k_340))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_339.Get(1)) - (0.18 * ToNum(k_340))))))).S("L").V(Call(r2_21, V.Undef, Add(a_339.Get(0), ((V)((0.3 * ToNum(k_340))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_339.Get(1)) - (0.32 * ToNum(k_340))))))).End())), ((V)("#2f78b8")), Call(r2_21, V.Undef, ((V)((0.03 * ToNum(k_340)))))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[35], _ln[35], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_339.Get(0)) - (0.08 * ToNum(k_340))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_339.Get(1)) - (0.22 * ToNum(k_340))))))).S("Q").V(Call(r2_21, V.Undef, a_339.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_339.Get(1)) - (0.36 * ToNum(k_340))))))).S(" ").V(Call(r2_21, V.Undef, Add(a_339.Get(0), ((V)((0.08 * ToNum(k_340))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_339.Get(1)) - (0.22 * ToNum(k_340))))))).End())), ((V)("#2f78b8")), ((V)(1D)), ((V)("none"))), sv_164);
}
return default;
}, 1, "drawScene", false);
newBall_149 = Fn((V _self341, int _argc342, V who_348, V _a345, V _a346, V _a347, V[] _rest343) => {
MC[] _mc349 = _mc;
if (_self341.IsNullish) _self341 = GlobalV;
b_132 = Lit(ref _sh[36], _ln[36], (Truthy(who_348) ? Call(faceOp_117, V.Undef) : Call(faceMe_116, V.Undef)), ((V)((TY_52 + 0.3))), ((V)((Truthy(who_348) ? (ZO_56 - 0.02) : (ZP_55 + 0.02)))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-1D))));
phase_138.Set("serve");
ph0_139 = tNow_140;
serve_136 = who_348;
if (!(Truthy(who_348))) {
InvokeC(ctx_41, "hint", ref _mc349[7], ((V)("Tap to serve \u00b7 slide to move")));
}
return default;
}, 1, "newBall", false);
send_150 = Fn((V _self350, int _argc351, V from_357, V lx_358, V lz_359, V _a356, V[] _rest352) => {
IC[] _ic364 = _ic;
double T_360 = 0;
if (_self350.IsNullish) _self350 = GlobalV;
T_360 = (Max(0.4, (0.62 - (rally_134 * 0.01))) * (Truthy(from_357) ? 1.05 : 1D));
{
double i_361 = 0;
i_361 = 0D;
while (true) {
if (!((i_361 < 12D))) break;
double tn_363 = 0;
SetC(b_132, "vx", ((V)(((ToNum(lx_358) - ToNum(GetC(b_132, "x", ref _ic364[24]))) / T_360))), ref _ic364[25]);
SetC(b_132, "vz", ((V)(((ToNum(lz_359) - ToNum(GetC(b_132, "z", ref _ic364[26]))) / T_360))), ref _ic364[27]);
SetC(b_132, "vy", ((V)(((((TY_52 + BR_54) - ToNum(GetC(b_132, "y", ref _ic364[28]))) + (((0.5 * G_47) * T_360) * T_360)) / T_360))), ref _ic364[29]);
tn_363 = ((ZN_51 - ToNum(GetC(b_132, "z", ref _ic364[30]))) / ToNum(GetC(b_132, "vz", ref _ic364[31])));
if ((!(((tn_363 > 0D) && (tn_363 < T_360))) || ((ToNum(Add(GetC(b_132, "y", ref _ic364[32]), ((V)((ToNum(GetC(b_132, "vy", ref _ic364[33])) * tn_363))))) - (((0.5 * G_47) * tn_363) * tn_363)) >= (((TY_52 + NH_53) + BR_54) + 0.03)))) {
break;
}
T_360 = (T_360 * 1.1);
i_361++;
}
}
SetC(b_132, "bounces", ((V)(0D)), ref _ic364[34]);
SetC(b_132, "side", from_357, ref _ic364[35]);
lastHit_143 = from_357;
return default;
}, 3, "send", false);
hitByMe_151 = Fn((V _self365, int _argc366, V sv_372, V _a369, V _a370, V _a371, V[] _rest367) => {
MC[] _mc378 = _mc;
IC[] _ic377 = _ic;
V off_373 = default;
V lx_374 = default;
double lz_375 = 0;
Tup s_376 = default;
if (_self365.IsNullish) _self365 = GlobalV;
off_373 = (Truthy(sv_372) ? ((V)(0D)) : Call(cl_19, V.Undef, ((V)(((ToNum(GetC(b_132, "x", ref _ic377[36])) - ToNum(pxT_127)) / ToNum(Add(Add(Call(dMe_114, V.Undef, ((V)((GeN(wMe_107, 0.5) ? 1D : (-1D))))), ((V)(RP_66))), ((V)(ASSIST_67))))))), ((V)((-1D))), ((V)(1D))));
lx_374 = Call(cl_19, V.Undef, Add(Add(Add(GetC(b_132, "x", ref _ic377[37]), ((V)((ToNum(off_373) * 0.45)))), ((V)((ToNum(Call(cl_19, V.Undef, ((V)(pv_128)), ((V)((-3D))), ((V)(3D)))) * 0.18)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic377[38]), "random", ref _mc378[8])) - 0.5) * 0.06)))), ((V)(((-TW_48) + 0.06))), ((V)((TW_48 - 0.06))));
lz_375 = (2.25 + (ToNum(InvokeC(GV("Math", ref _ic377[39]), "random", ref _mc378[9])) * 0.5));
Call(send_150, V.Undef, ((V)(0D)), lx_374, ((V)(lz_375)));
rally_134++;
myHitAt_125 = tNow_140;
opSide_111 = 0D;
if (((ToNum(tNow_140) - ToNum(swingP_141)) > 250D)) {
swingP_141 = tNow_140;
}
InvokeC(SFX_23, "pop", ref _mc378[10]);
s_376 = CallT(P_46, V.Undef, GetC(b_132, "x", ref _ic377[40]), GetC(b_132, "y", ref _ic377[41]), GetC(b_132, "z", ref _ic377[42]));
Invoke(ctx_41, "burst", s_376.Get(0), s_376.Get(1), ((V)("spark")), ((V)(5D)), Lit(ref _sh[37], _ln[37], ((V)(70D)), ((V)(0.35))));
if (((rally_134 > 1D) && ((rally_134 % 5D) == 0D))) {
InvokeC(ctx_41, "toast", ref _mc378[11], ((V)(JsStrBuf.Begin().S("Rally ").N(rally_134).S("!").End())), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.3))), ((V)("#ffe36e")));
}
return default;
}, 1, "hitByMe", false);
hitByOpp_152 = Fn((V _self379, int _argc380, V _a382, V _a383, V _a384, V _a385, V[] _rest381) => {
MC[] _mc393 = _mc;
IC[] _ic392 = _ic;
double away_386 = 0;
double aim_387 = 0;
double lz_388 = 0;
double kx_389 = 0;
V lx_390 = default;
V xc_391 = default;
if (_self379.IsNullish) _self379 = GlobalV;
away_386 = ((System.Math.Abs(px_126) < 0.25) ? (LtN(InvokeC(GV("Math", ref _ic392[43]), "random", ref _mc393[12]), 0.5) ? (-1D) : 1D) : (-Sign(px_126)));
aim_387 = (Lt(InvokeC(GV("Math", ref _ic392[46]), "random", ref _mc393[15]), skill_144) ? (away_386 * (0.3 + (ToNum(InvokeC(GV("Math", ref _ic392[44]), "random", ref _mc393[13])) * 0.25))) : ((ToNum(InvokeC(GV("Math", ref _ic392[45]), "random", ref _mc393[14])) - 0.5) * 0.7));
lz_388 = (0.8 + (ToNum(InvokeC(GV("Math", ref _ic392[47]), "random", ref _mc393[16])) * 0.55));
kx_389 = ((ToNum(GetC(b_132, "z", ref _ic392[48])) - ZP_55) / (ToNum(GetC(b_132, "z", ref _ic392[49])) - lz_388));
lx_390 = Call(cl_19, V.Undef, ((V)(aim_387)), ((V)(((-TW_48) + 0.08))), ((V)((TW_48 - 0.08))));
xc_391 = Add(GetC(b_132, "x", ref _ic392[50]), ((V)(((ToNum(lx_390) - ToNum(GetC(b_132, "x", ref _ic392[51]))) * kx_389))));
if ((System.Math.Abs(ToNum(xc_391)) > XCM_69)) {
lx_390 = Add(GetC(b_132, "x", ref _ic392[52]), ((V)((((Sign(ToNum(xc_391)) * XCM_69) - ToNum(GetC(b_132, "x", ref _ic392[53]))) / kx_389))));
}
Call(send_150, V.Undef, ((V)(1D)), Call(cl_19, V.Undef, lx_390, ((V)(((-TW_48) + 0.08))), ((V)((TW_48 - 0.08)))), ((V)(lz_388)));
rally_134++;
if (((ToNum(tNow_140) - ToNum(swingO_142)) > 250D)) {
swingO_142 = tNow_140;
}
InvokeC(SFX_23, "tap", ref _mc393[17]);
return default;
}, 0, "hitByOpp", false);
point_153 = Fn((V _self394, int _argc395, V win_401, V why_402, V _a399, V _a400, V[] _rest396) => {
MC[] _mc404 = _mc;
if (_self394.IsNullish) _self394 = GlobalV;
if (string.Equals(phase_138.Str, "point")) {
return default;
}
phase_138.Set("point");
ph0_139 = tNow_140;
IncK(pts_133, ((V)((Truthy(win_401) ? 0D : 1D))), 1D, false);
best_135 = Max(best_135, rally_134);
Call(say_148, V.Undef);
if (Truthy(win_401)) {
Invoke(ctx_41, "add", ((V)(10D)), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.42))), (why_402 is var _t403 && Truthy(_t403) ? _t403 : ((V)("Point!"))), ((V)("#ffe36e")));
InvokeC(SFX_23, "score", ref _mc404[18]);
InvokeC(me_95, "play", ref _mc404[19], ((V)("happy")));
InvokeC(opp_94, "play", ref _mc404[20], CRY_74);
} else {
InvokeC(ctx_41, "toast", ref _mc404[21], (why_402 is var _t405 && Truthy(_t405) ? _t405 : ((V)(JsStrBuf.Begin().S("Point ").V(okName_93).End()))), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.42))), ((V)("#ffffff")));
InvokeC(SFX_23, "miss", ref _mc404[22]);
InvokeC(me_95, "play", ref _mc404[23], CRY_74);
InvokeC(opp_94, "play", ref _mc404[24], ((V)("happy")));
}
ptWin_112 = (!(!(Truthy(win_401))) ? V.True : V.False);
ptIdle_113 = 0D;
rally_134 = 0D;
skill_144 = Call(cl_19, V.Undef, ((V)(((0.5 + ((ToNum(GetI(pts_133, 0)) - ToNum(GetI(pts_133, 1))) * 0.06)) + (ToNum(Add(GetI(pts_133, 0), GetI(pts_133, 1))) * 0.015)))), ((V)(0.4)), ((V)(0.85)));
return default;
}, 2, "point", false);
swingPose_154 = Fn((V _self406, int _argc407, V wind_413, V since_414, V q_415, V _a412, V[] _rest408) => {
V R_416 = default;
V Bk_417 = default;
V Ht_418 = default;
V mix_419 = default;
V p_420 = default;
if (_self406.IsNullish) _self406 = GlobalV;
R_416 = Lit(ref _sh[38], _ln[38], ((V)(92D)), ((V)(2D)), ((V)(0D)), ((V)(0D)), ((V)(0.2)), ((V)(0D)), ((V)(0.03)), ((V)(0D)), ((V)(10D)));
Bk_417 = Lit(ref _sh[39], _ln[39], ((V)(80D)), ((V)(7D)), ((V)(2D)), ((V)((-9D))), ((V)((-0.4))), ((V)(0D)), ((V)(0.06)), ((V)(14D)), ((V)(35D)));
Ht_418 = Lit(ref _sh[40], _ln[40], ((V)(96D)), ((V)((-2D))), ((V)((-1D))), ((V)(11D)), ((V)(0.9)), ((V)(0.6)), ((V)((-0.02))), ((V)((-18D))), ((V)((-5D))));
mix_419 = Fn((V _arrowThis430, int _argc421, V A_427, V B2_428, V u_429, V _a426, V[] _rest422) => {
V o_431 = default;
o_431 = NewObj(0).V;
{
foreach (V _k432 in ForInKeys(A_427)) {
V k_433 = default;
k_433 = _k432;
SetK(o_431, k_433, Call(lerp_20, V.Undef, GetK(A_427, k_433), GetK(B2_428, k_433), u_429));
}
}
return o_431;
return default;
}, 3, "", true);
p_420 = Call(mix_419, V.Undef, R_416, Bk_417, Call(SM_58, V.Undef, wind_413));
if ((GeN(since_414, 0D) && LtN(since_414, 560D))) {
if (LtN(since_414, 110D)) {
p_420 = Call(mix_419, V.Undef, p_420, Ht_418, ((V)(H434((ToNum(since_414) / 110D)))));
} else {
if (LtN(since_414, 260D)) {
p_420 = Ht_418;
} else {
p_420 = Call(mix_419, V.Undef, Ht_418, R_416, Call(SM_58, V.Undef, ((V)(((ToNum(since_414) - 260D) / 300D)))));
}
}
}
return p_420;
return default;
}, 3, "swingPose", false);
poseCreature_155 = Fn((V _self436, int _argc437, V c_443, V Q_444, V QL_445, V w_446, V[] _rest438) => {
MC[] _mc473 = _mc;
IC[] _ic457 = _ic;
V E_454 = default;
double sd_455 = 0;
V y_456 = default;
V p_447 = default;
V run_448 = default;
V dt_449 = default;
V spin_450 = default;
V yaw0_451 = default;
V extra_452 = default;
V amt_453 = default;
if (_self436.IsNullish) _self436 = GlobalV;
p_447 = (_argc437 > 4 ? _rest438[0] : V.Undef);
run_448 = (_argc437 > 5 ? _rest438[1] : V.Undef);
dt_449 = (_argc437 > 6 ? _rest438[2] : V.Undef);
spin_450 = (_argc437 > 7 ? _rest438[3] : V.Undef);
yaw0_451 = (_argc437 > 8 ? _rest438[4] : V.Undef);
extra_452 = (_argc437 > 9 ? _rest438[5] : V.Undef);
amt_453 = (_argc437 > 10 ? _rest438[6] : V.Undef);
E_454 = Object_assign(Lit(ref _sh[41], _ln[41], ((V)((ToNum(GetC(p_447, "lean", ref _ic457[54])) * ToNum(amt_453)))), ((V)((ToNum(GetC(p_447, "lift", ref _ic457[55])) * ToNum(amt_453)))), ((V)((ToNum(GetC(p_447, "sq", ref _ic457[56])) * ToNum(amt_453))))), (extra_452 is var _t458 && Truthy(_t458) ? _t458 : NewObj(0).V));
InvokeC(Arr(Arr(Q_444, w_446), Arr(QL_445, ((V)((1D - ToNum(w_446)))))), "forEach", ref _mc473[25], Fn((V _arrowThis470, int _argc459, V _a461, V _a462, V _a463, V _a464, V[] _rest460) => {
IC[] _ic472 = _ic;
V l_471 = default;
V q_467 = default;
V f_469 = default;
{ V _t465 = ListOf(_a461);
{ V _t466 = GetIdx(_t465, 0D);
q_467 = _t466; }
{ V _t468 = GetIdx(_t465, 1D);
f_469 = _t468; }
}
f_469 = ((V)((ToNum(f_469) * ToNum(amt_453))));
if (LtN(f_469, 0.001)) {
return default;
}
l_471 = (GtN(GetC(q_467, "side", ref _ic472[57]), 0D) ? V.True : V.False);
SetK(E_454, GetC(q_467, "arm", ref _ic472[59]), ((V)((ToNum(GetC(p_447, "a", ref _ic472[58])) * ToNum(f_469)))));
SetK(E_454, ((V)((Truthy(l_471) ? "hLx" : "hRx"))), ((V)((ToNum((Truthy(l_471) ? GetC(p_447, "hx", ref _ic472[60]) : ((V)((-ToNum(GetC(p_447, "hx", ref _ic472[61]))))))) * ToNum(f_469)))));
SetK(E_454, ((V)((Truthy(l_471) ? "hLy" : "hRy"))), ((V)((ToNum(GetC(p_447, "hy", ref _ic472[62])) * ToNum(f_469)))));
SetK(E_454, ((V)((Truthy(l_471) ? "hLz" : "hRz"))), ((V)((ToNum(GetC(p_447, "hz", ref _ic472[63])) * ToNum(f_469)))));
return default;
}, 1, "", true));
InvokeC(c_443, "pose", ref _mc473[26], E_454);
SetC(GetC(Q_444, "ws", ref _ic457[64]), "run", ((V)((GtN(run_448, 0.55) ? 1D : 0D))), ref _ic457[65]);
if (Truthy((GetC(GV("window", ref _ic457[66]), "HouseWalk", ref _ic457[67]) is var _t474 && !Truthy(_t474) ? _t474 : (GtN(run_448, 0.02) ? V.True : V.False)))) {
try {
Invoke(GetC(GV("window", ref _ic457[71]), "HouseWalk", ref _ic457[72]), "step", GetC(c_443, "key", ref _ic457[68]), GetC(Q_444, "ws", ref _ic457[69]), GetC(c_443, "E", ref _ic457[70]), ((V)(Min(1D, (ToNum(run_448) * 1.3)))), dt_449, ((V)((0.7 + (ToNum(run_448) * 1.6)))), spin_450);
} catch (System.Exception _ex475) {
V e_476 = default;
e_476 = Caught(_ex475);

}
}
sd_455 = ((2D * ToNum(w_446)) - 1D);
y_456 = Add(Add(Call(lerp_20, V.Undef, GetC(QL_445, "yaw0", ref _ic457[73]), GetC(Q_444, "yaw0", ref _ic457[74]), w_446), yaw0_451), ((V)(((ToNum(GetC(p_447, "yaw", ref _ic457[75])) * ToNum(GetC(Q_444, "side", ref _ic457[76]))) * sd_455))));
InvokeC(c_443, "yaw", ref _mc473[27], Add(y_456, ((V)((((GtN(y_456, 180D) ? 360D : 0D) - ToNum(y_456)) * (1D - ToNum(amt_453)))))));
return ((V)((ToNum(Add(GetC(Q_444, "rot0", ref _ic457[77]), ((V)((ToNum(GetC(p_447, "rot", ref _ic457[78])) * ToNum(GetC(Q_444, "side", ref _ic457[79]))))))) * sd_455)));
return default;
}, 11, "poseCreature", false);
{ V _t477 = ctx_41;
if (_t477.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t477));
{ V _t478 = Get(_t477, "bg");
bg_42 = _t478; }
{ V _t479 = Get(_t477, "fg");
fg_43 = _t479; }
{ V _t480 = Get(_t477, "W");
W_44 = _t480; }
{ V _t481 = Get(_t477, "H");
H_45 = _t481; } }
P_46 = InvokeC(YG_16, "cam", ref _mc482[28], ((V)(2D)), ((V)(2.32)), ((V)(14D)), ((V)(262D)));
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
SM_58 = GetC(YG_16, "SM", ref _ic483[80]);
eo_59 = Fn((V _arrowThis490, int _argc484, V u_435, V _a487, V _a488, V _a489, V[] _rest485) => {
return ((V)((1D - ((1D - ToNum(u_435)) * (1D - ToNum(u_435))))));
}, 1, "", true);
stage_60 = GetC(GetC(ctx_41, "crl", ref _ic483[81]), "parentNode", ref _ic483[82]);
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
fingerToPx_75 = Fn((V _arrowThis498, int _argc491, V x_497, V _a494, V _a495, V _a496, V[] _rest492) => {
return Call(cl_19, V.Undef, ((V)((((ToNum(x_497) - (ToNum(W_44) / 2D)) - PAN0_61) / (ToNum(KP_63) - PANK_62)))), ((V)((-PXM_64))), ((V)(PXM_64)));
}, 1, "", true);
svgL_76 = Fn((V _arrowThis505, int _argc499, V _a501, V _a502, V _a503, V _a504, V[] _rest500) => {
MC[] _mc508 = _mc;
IC[] _ic507 = _ic;
V e_506 = default;
e_506 = InvokeC(GV("document", ref _ic507[83]), "createElementNS", ref _mc508[29], ((V)("http://www.w3.org/2000/svg")), ((V)("svg")));
InvokeC(e_506, "setAttribute", ref _mc508[30], ((V)("viewBox")), ((V)(JsStrBuf.Begin().S("0 0 ").V(W_44).S(" ").V(H_45).End())));
InvokeC(e_506, "setAttribute", ref _mc508[31], ((V)("class")), ((V)("yg-layer")));
InvokeC(e_506, "setAttribute", ref _mc508[32], ((V)("preserveAspectRatio")), ((V)("none")));
SetC(GetC(e_506, "style", ref _ic507[84]), "overflow", ((V)("visible")), ref _ic507[85]);
return e_506;
return default;
}, 0, "", true);
scene_77 = Call(svgL_76, V.Undef);
InvokeC(stage_60, "insertBefore", ref _mc482[33], scene_77, bg_42);
oppL_78 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[42], _ln[42], ((V)("yg-layer yg-crl"))));
tbl_79 = Call(svgL_76, V.Undef);
InvokeC(stage_60, "insertBefore", ref _mc482[34], oppL_78, GetC(ctx_41, "crl", ref _ic483[86]));
InvokeC(stage_60, "insertBefore", ref _mc482[35], tbl_79, GetC(ctx_41, "crl", ref _ic483[87]));
quad_80 = Fn((V _arrowThis518, int _argc509, V pts_515, V a_516, V p_517, V _a514, V[] _rest510) => {
MC[] _mc528 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[43], _ln[43], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_515, "map", ref _mc528[36], Fn((V _arrowThis526, int _argc519, V q_525, V _a522, V _a523, V _a524, V[] _rest520) => {
Tup s_527 = default;
s_527 = CallT(P_46, V.Undef, GetI(q_525, 0), GetI(q_525, 1), GetI(q_525, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_527.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_527.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc528[37], ((V)("L")))).S("Z").End()))), a_516), p_517);
}, 3, "", true);
line_81 = Fn((V _arrowThis538, int _argc529, V pts_535, V a_536, V p_537, V _a534, V[] _rest530) => {
MC[] _mc548 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[44], _ln[44], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_535, "map", ref _mc548[38], Fn((V _arrowThis546, int _argc539, V q_545, V _a542, V _a543, V _a544, V[] _rest540) => {
Tup s_547 = default;
s_547 = CallT(P_46, V.Undef, GetI(q_545, 0), GetI(q_545, 1), GetI(q_545, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_547.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_547.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc548[39], ((V)("L")))).End())), ((V)("none"))), a_536), p_537);
}, 3, "", true);
Call(drawScene_82, V.Undef, scene_77);
{
V g0_549 = default;
V ln_550 = default;
g0_549 = Call(P_46, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(((Z0_49 + Z1_50) / 2D))));
InvokeC(Arr(Arr(((V)(((-TW_48) + 0.08))), ((V)((Z1_50 - 0.15)))), Arr(((V)((TW_48 - 0.08))), ((V)((Z1_50 - 0.15))))), "forEach", ref _mc482[40], Fn((V _arrowThis562, int _argc551, V _a553, V _a554, V _a555, V _a556, V[] _rest552) => {
Tup a_563 = default;
Tup b2_564 = default;
Tup w_565 = default;
V x_559 = default;
V z_561 = default;
{ V _t557 = ListOf(_a553);
{ V _t558 = GetIdx(_t557, 0D);
x_559 = _t558; }
{ V _t560 = GetIdx(_t557, 1D);
z_561 = _t560; }
}
a_563 = CallT(P_46, V.Undef, x_559, ((V)(0.05)), z_561);
b2_564 = CallT(P_46, V.Undef, x_559, ((V)((TY_52 - 0.03))), z_561);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[45], _ln[45], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_563.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_563.Get(1))).S("L").V(Call(r2_21, V.Undef, b2_564.Get(0))).S(" ").V(Call(r2_21, V.Undef, b2_564.Get(1))).End())), ((V)("#2a2a34")), Call(r2_21, V.Undef, ((V)((0.045 * ToNum(a_563.Get(2)))))), ((V)("round"))), tbl_79);
w_565 = CallT(P_46, V.Undef, x_559, ((V)(0.03)), z_561);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[46], _ln[46], Call(r2_21, V.Undef, w_565.Get(0)), Call(r2_21, V.Undef, w_565.Get(1)), Call(r2_21, V.Undef, ((V)((0.04 * ToNum(w_565.Get(2)))))), ((V)("#1a1a22"))), tbl_79);
return default;
}, 1, "", true));
Call(line_81, V.Undef, Arr(Arr(((V)(((-TW_48) + 0.08))), ((V)(0.3)), ((V)((Z1_50 - 0.15)))), Arr(((V)((TW_48 - 0.08))), ((V)(0.3)), ((V)((Z1_50 - 0.15))))), Lit(ref _sh[47], _ln[47], ((V)("#2a2a34")), ((V)(2D))), tbl_79);
Call(quad_80, V.Undef, Arr(Arr(((V)((-TW_48))), ((V)((TY_52 - 0.045))), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)((TY_52 - 0.045))), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z0_49))), Arr(((V)((-TW_48))), ((V)(TY_52)), ((V)(Z0_49)))), Lit(ref _sh[48], _ln[48], ((V)("#1d4a86"))), tbl_79);
Call(quad_80, V.Undef, Arr(Arr(((V)(TW_48)), ((V)((TY_52 - 0.045))), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)((TY_52 - 0.045))), ((V)(Z1_50))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z1_50))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z0_49)))), Lit(ref _sh[49], _ln[49], ((V)("#1a4278"))), tbl_79);
Call(quad_80, V.Undef, Arr(Arr(((V)((-TW_48))), ((V)(TY_52)), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z1_50))), Arr(((V)((-TW_48))), ((V)(TY_52)), ((V)(Z1_50)))), Lit(ref _sh[50], _ln[50], ((V)("#2d6cc0"))), tbl_79);
ln_550 = Fn((V _arrowThis575, int _argc566, V a_572, V b2_573, V w_574, V _a571, V[] _rest567) => {
Tup p_576 = default;
Tup q_577 = default;
p_576 = CallT(P_46, V.Undef, GetI(a_572, 0), ((V)((TY_52 + 0.001))), GetI(a_572, 1));
q_577 = CallT(P_46, V.Undef, GetI(b2_573, 0), ((V)((TY_52 + 0.001))), GetI(b2_573, 1));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[51], _ln[51], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, p_576.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_576.Get(1))).S("L").V(Call(r2_21, V.Undef, q_577.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_577.Get(1))).End())), ((V)("#ffffff")), w_574, ((V)(0.92))), tbl_79);
return default;
}, 3, "", true);
Call(ln_550, V.Undef, Arr(((V)(((-TW_48) + 0.015))), ((V)(Z0_49))), Arr(((V)(((-TW_48) + 0.015))), ((V)(Z1_50))), ((V)(2.4)));
Call(ln_550, V.Undef, Arr(((V)((TW_48 - 0.015))), ((V)(Z0_49))), Arr(((V)((TW_48 - 0.015))), ((V)(Z1_50))), ((V)(2.4)));
Call(ln_550, V.Undef, Arr(((V)((-TW_48))), ((V)((Z0_49 + 0.01)))), Arr(((V)(TW_48)), ((V)((Z0_49 + 0.01)))), ((V)(2.4)));
Call(ln_550, V.Undef, Arr(((V)((-TW_48))), ((V)((Z1_50 - 0.01)))), Arr(((V)(TW_48)), ((V)((Z1_50 - 0.01)))), ((V)(1.6)));
Call(ln_550, V.Undef, Arr(((V)(0D)), ((V)(Z0_49))), Arr(((V)(0D)), ((V)(Z1_50))), ((V)(1.2)));
Call(quad_80, V.Undef, Arr(Arr(((V)(((-TW_48) + 0.1))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.15)))), Arr(((V)((-0.05))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.15)))), Arr(((V)((-0.25))), ((V)((TY_52 + 0.001))), ((V)((Z1_50 - 0.2)))), Arr(((V)(((-TW_48) + 0.1))), ((V)((TY_52 + 0.001))), ((V)((Z1_50 - 0.2))))), Lit(ref _sh[52], _ln[52], ((V)("#ffffff")), ((V)(0.07))), tbl_79);
Call(quad_80, V.Undef, Arr(Arr(((V)(0.15)), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.2)))), Arr(((V)((TW_48 - 0.05))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.2)))), Arr(((V)((TW_48 - 0.05))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.6)))), Arr(((V)(0.3)), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.6))))), Lit(ref _sh[53], _ln[53], ((V)("#fff4d0")), ((V)(0.08))), tbl_79);
}
ballFarSh_83 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[54], _ln[54], ((V)("#10203a")), ((V)(0.3))), tbl_79);
ballFar_84 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_79);
netG_85 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_79);
ballNear_86 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_79);
ballBack_87 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_43);
{
V a_578 = default;
V b2_579 = default;
V c_580 = default;
V d_581 = default;
JsStrBuf m_582 = null;
a_578 = Call(P_46, V.Undef, ((V)(((-TW_48) - 0.06))), ((V)(TY_52)), ((V)(ZN_51)));
b2_579 = Call(P_46, V.Undef, ((V)((TW_48 + 0.06))), ((V)(TY_52)), ((V)(ZN_51)));
c_580 = Call(P_46, V.Undef, ((V)((TW_48 + 0.06))), ((V)((TY_52 + NH_53))), ((V)(ZN_51)));
d_581 = Call(P_46, V.Undef, ((V)(((-TW_48) - 0.06))), ((V)((TY_52 + NH_53))), ((V)(ZN_51)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[55], _ln[55], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_578, b2_579, c_580, d_581), "map", ref _mc482[41], Fn((V _arrowThis590, int _argc583, V s_589, V _a586, V _a587, V _a588, V[] _rest584) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetI(s_589, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(s_589, 1))).End()));
}, 1, "", true)), "join", ref _mc482[42], ((V)("L")))).S("Z").End())), ((V)("#eef2f8")), ((V)(0.5))), netG_85);
m_582 = JsStrBuf.Local("");
{
double i_591 = 0;
i_591 = 0D;
while (true) {
if (!((i_591 <= 30D))) break;
double x_593 = 0;
Tup p_594 = default;
Tup q_595 = default;
x_593 = (((-TW_48) - 0.06) + ((((2D * TW_48) + 0.12) * i_591) / 30D));
p_594 = CallT(P_46, V.Undef, ((V)(x_593)), ((V)(TY_52)), ((V)(ZN_51)));
q_595 = CallT(P_46, V.Undef, ((V)(x_593)), ((V)((TY_52 + NH_53))), ((V)(ZN_51)));
m_582.S("M").V(Call(r2_21, V.Undef, p_594.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_594.Get(1))).S("L").V(Call(r2_21, V.Undef, q_595.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_595.Get(1)));
i_591++;
}
}
{
double j_596 = 0;
j_596 = 1D;
while (true) {
if (!((j_596 < 4D))) break;
double y_598 = 0;
Tup p_599 = default;
Tup q_600 = default;
y_598 = (TY_52 + ((NH_53 * j_596) / 4D));
p_599 = CallT(P_46, V.Undef, ((V)(((-TW_48) - 0.06))), ((V)(y_598)), ((V)(ZN_51)));
q_600 = CallT(P_46, V.Undef, ((V)((TW_48 + 0.06))), ((V)(y_598)), ((V)(ZN_51)));
m_582.S("M").V(Call(r2_21, V.Undef, p_599.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_599.Get(1))).S("L").V(Call(r2_21, V.Undef, q_600.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_600.Get(1)));
j_596++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[56], _ln[56], ((V)(m_582.Str)), ((V)("#3a3a44")), ((V)(0.6)), ((V)(0.6))), netG_85);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[57], _ln[57], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetI(d_581, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(d_581, 1))).S("L").V(Call(r2_21, V.Undef, GetI(c_580, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(c_580, 1))).End())), ((V)("#ffffff")), ((V)(3D))), netG_85);
InvokeC(Arr(a_578, b2_579), "forEach", ref _mc482[43], Fn((V _arrowThis609, int _argc601, V s_607, V i_608, V _a605, V _a606, V[] _rest602) => {
V t_610 = default;
t_610 = GetK(Arr(d_581, c_580), i_608);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[58], _ln[58], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetI(s_607, 0))).S(" ").V(Call(r2_21, V.Undef, Add(GetI(s_607, 1), ((V)(3D))))).S("L").V(Call(r2_21, V.Undef, GetI(t_610, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(t_610, 1))).End())), ((V)("#3a3a44")), ((V)(3D))), netG_85);
return default;
}, 2, "", true));
}
ballSh_88 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[59], _ln[59], ((V)("#10203a")), ((V)(0.3))), ballNear_86);
ball_89 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[60], _ln[60], ((V)(5D)), ((V)("#ffffff")), ((V)("#e6dccb")), ((V)(0.8))));
trail_90 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[61], _ln[61], ((V)("none")), ((V)("#ffffff")), ((V)(4D)), ((V)("round")), ((V)(0.35))));
PADDLE_91 = Fn((V _arrowThis619, int _argc611, V col_617, V edge_618, V _a615, V _a616, V[] _rest612) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-0.75\" y=\"0.2\" width=\"1.5\" height=\"4.6\" rx=\"0.6\" fill=\"#c98a52\" stroke=\"#6b4426\" stroke-width=\"0.35\"/><rect x=\"-0.75\" y=\"1.7\" width=\"1.5\" height=\"0.9\" fill=\"#8a5a2c\" opacity=\"0.6\"/>").S("<ellipse cx=\"0\" cy=\"-3.2\" rx=\"3.7\" ry=\"4\" fill=\"").V(col_617).S("\" stroke=\"").V(edge_618).S("\" stroke-width=\"0.5\"/><ellipse cx=\"-1.1\" cy=\"-4.5\" rx=\"1.3\" ry=\"0.8\" fill=\"#ffffff\" opacity=\"0.3\"/>").End()));
}, 2, "", true);
ok_92 = InvokeC(ctx_41, "opponent", ref _mc482[44]);
okName_93 = InvokeC(ctx_41, "nameOf", ref _mc482[45], ok_92);
opp_94 = InvokeC(YG_16, "creature", ref _mc482[46], oppL_78, ok_92, Lit(ref _sh[62], _ln[62], ((V)(0D))));
me_95 = InvokeC(ctx_41, "creature", ref _mc482[47], GetC(ctx_41, "playerKey", ref _ic483[88]), Lit(ref _sh[63], _ln[63], ((V)(150D))));
MESZ_96 = 140D;
OPSZ_97 = 82D;
ME_98 = Lit(ref _sh[64], _ln[64], ((V)("pawL")), ((V)("armL")), ((V)(1D)), NewObj(0).V, Arr(((V)(26D)), ((V)((-36D)))), ((V)(0D)), ((V)(50D)), ((V)(50D)), ((V)(2.5)), ((V)((-0.05))), ((V)(150D)), Call(PADDLE_91, V.Undef, ((V)("#e8483c")), ((V)("#7a1c18"))), ((V)(2.9)));
OP_99 = Lit(ref _sh[65], _ln[65], ((V)("pawR")), ((V)("armR")), ((V)((-1D))), NewObj(0).V, Arr(((V)(24D)), ((V)((-38D)))), ((V)(0D)), ((V)(20D)), ((V)(20D)), ((V)(8D)), Call(PADDLE_91, V.Undef, ((V)("#2f6fe0")), ((V)("#14306e"))), ((V)(2.3)));
MEFX_100 = ((ToNum(GetC(ME_98, "k", ref _ic483[89])) * ToNum(Add(GetC(ME_98, "grip", ref _ic483[90]), ((V)(3.2))))) * FdLibm.Sin(((ToNum(Add(GetC(ME_98, "rot0", ref _ic483[91]), ((V)(10D)))) * System.Math.PI) / 180D)));
MEL_101 = Object_assign(NewObj(0).V, ME_98, Lit(ref _sh[66], _ln[66], ((V)("pawR")), ((V)("armR")), ((V)((-1D))), Arr(((V)((-ToNum(GetI(GetC(ME_98, "off", ref _ic483[92]), 0))))), GetI(GetC(ME_98, "off", ref _ic483[93]), 1)), ((V)((-ToNum(GetC(ME_98, "rot0", ref _ic483[94]))))), ((V)((360D - ToNum(GetC(ME_98, "yaw0", ref _ic483[95])))))));
OPL_102 = Object_assign(NewObj(0).V, OP_99, Lit(ref _sh[67], _ln[67], ((V)("pawL")), ((V)("armL")), ((V)(1D)), Arr(((V)((-ToNum(GetI(GetC(OP_99, "off", ref _ic483[96]), 0))))), GetI(GetC(OP_99, "off", ref _ic483[97]), 1)), ((V)((-ToNum(GetC(OP_99, "rot0", ref _ic483[98]))))), ((V)((-ToNum(GetC(OP_99, "yaw0", ref _ic483[99])))))));
meU_103 = ((V)(1D));
meUT_104 = 1D;
opU_105 = ((V)(1D));
opUT_106 = 1D;
wMe_107 = ((V)(1D));
wOp_108 = ((V)(1D));
rMe_109 = GetC(ME_98, "rot0", ref _ic483[100]);
rOp_110 = GetC(OP_99, "rot0", ref _ic483[101]);
opSide_111 = 0D;
ptWin_112 = (true ? V.True : V.False);
ptIdle_113 = 1D;
dMe_114 = Fn((V _arrowThis627, int _argc620, V s_626, V _a623, V _a624, V _a625, V[] _rest621) => {
IC[] _ic628 = _ic;
return ((V)(((((System.Math.Abs(ToNum(GetI(GetC((GtN(s_626, 0D) ? ME_98 : MEL_101), "off", ref _ic628[102]), 0))) + MEFX_100) * MESZ_96) / 100D) / ToNum(KP_63))));
}, 1, "", true);
dOp_115 = Fn((V _arrowThis636, int _argc629, V s_635, V _a632, V _a633, V _a634, V[] _rest630) => {
IC[] _ic637 = _ic;
return ((V)((((System.Math.Abs(ToNum(GetI(GetC((GtN(s_635, 0D) ? OP_99 : OPL_102), "off", ref _ic637[103]), 0))) * OPSZ_97) / 100D) / ToNum(KO_70))));
}, 1, "", true);
faceMe_116 = Fn((V _arrowThis644, int _argc638, V _a640, V _a641, V _a642, V _a643, V[] _rest639) => {
return Add(((V)(px_126)), Call(lerp_20, V.Undef, ((V)((-ToNum(Call(dMe_114, V.Undef, ((V)((-1D)))))))), Call(dMe_114, V.Undef, ((V)(1D))), wMe_107));
}, 0, "", true);
faceOp_117 = Fn((V _arrowThis651, int _argc645, V _a647, V _a648, V _a649, V _a650, V[] _rest646) => {
return Add(ox_129, Call(lerp_20, V.Undef, ((V)((-ToNum(Call(dOp_115, V.Undef, ((V)((-1D)))))))), Call(dOp_115, V.Undef, ((V)(1D))), wOp_108));
}, 0, "", true);
ptDone_118 = Fn((V _arrowThis658, int _argc652, V _a654, V _a655, V _a656, V _a657, V[] _rest653) => {
return ((GeN(GetI(pts_133, 0), 7D) || GeN(GetI(pts_133, 1), 7D)) ? V.True : V.False);
}, 0, "", true);
stillNow_119 = Fn((V _arrowThis666, int _argc659, V t_665, V _a662, V _a663, V _a664, V[] _rest660) => {
return ((string.Equals(phase_138.Str, "done") ? V.True : V.False) is var _t669 && Truthy(_t669) ? _t669 : ((string.Equals(phase_138.Str, "point") ? V.True : V.False) is var _t668 && !Truthy(_t668) ? _t668 : ((((ToNum(t_665) - ToNum(ph0_139)) < PTB_72) ? V.True : V.False) is var _t667 && Truthy(_t667) ? _t667 : Call(ptDone_118, V.Undef))));
}, 1, "", true);
reactF_120 = Fn((V _arrowThis677, int _argc670, V t_676, V _a673, V _a674, V _a675, V[] _rest671) => {
return (string.Equals(phase_138.Str, "done") ? ((V)(1D)) : (!string.Equals(phase_138.Str, "point") ? ((V)(0D)) : (Truthy(((((ToNum(t_676) - ToNum(ph0_139)) < PTB_72) ? V.True : V.False) is var _t678 && Truthy(_t678) ? _t678 : Call(ptDone_118, V.Undef))) ? Call(SM_58, V.Undef, ((V)(((ToNum(t_676) - ToNum(ph0_139)) / 350D)))) : ((V)((1D - ToNum(Call(SM_58, V.Undef, ((V)((((ToNum(t_676) - ToNum(ph0_139)) - PTB_72) / 400D)))))))))));
}, 1, "", true);
hopY_121 = Fn((V _arrowThis687, int _argc679, V mine_685, V sz_686, V _a683, V _a684, V[] _rest680) => {
double rt_688 = 0;
double i_689 = 0;
double u_690 = 0;
if ((!((string.Equals(phase_138.Str, "point") || string.Equals(phase_138.Str, "done"))) || !SEq(mine_685, ptWin_112))) {
return ((V)(0D));
}
rt_688 = ((ToNum(tNow_140) - ToNum(ph0_139)) - 240D);
i_689 = System.Math.Floor((rt_688 / 660D));
if (((rt_688 < 0D) || (i_689 > 2D))) {
return ((V)(0D));
}
u_690 = ((rt_688 - (i_689 * 660D)) / 400D);
return ((V)(((u_690 < 1D) ? ((((ToNum(sz_686) * 0.2) * 4D) * u_690) * (1D - u_690)) : 0D)));
return default;
}, 2, "", true);
reachMe_122 = Fn((V _arrowThis699, int _argc691, V x_697, V m_698, V _a695, V _a696, V[] _rest692) => {
V r_700 = default;
r_700 = Fn((V _arrowThis708, int _argc701, V s_707, V _a704, V _a705, V _a706, V[] _rest702) => {
double u_709 = 0;
u_709 = ((ToNum(x_697) - px_126) * ToNum(s_707));
return (((u_709 > ((-RB_65) - ToNum((m_698 is var _t710 && Truthy(_t710) ? _t710 : ((V)(0D)))))) && Lt(((V)(u_709)), Add(Add(Call(dMe_114, V.Undef, s_707), ((V)(RP_66))), (m_698 is var _t711 && Truthy(_t711) ? _t711 : ((V)(0D)))))) ? V.True : V.False);
return default;
}, 1, "", true);
return (Call(r_700, V.Undef, ((V)((GeN(wMe_107, 0.5) ? 1D : (-1D))))) is var _t712 && Truthy(_t712) ? _t712 : Call(r_700, V.Undef, ((V)(meUT_104))));
return default;
}, 2, "", true);
InvokeC(Arr(Arr(me_95, ME_98), Arr(opp_94, OP_99)), "forEach", ref _mc482[48], Fn((V _arrowThis724, int _argc713, V _a715, V _a716, V _a717, V _a718, V[] _rest714) => {
IC[] _ic726 = _ic;
V I_725 = default;
V c_721 = default;
V Q_723 = default;
{ V _t719 = ListOf(_a715);
{ V _t720 = GetIdx(_t719, 0D);
c_721 = _t720; }
{ V _t722 = GetIdx(_t719, 1D);
Q_723 = _t722; }
}
I_725 = GetC(c_721, "I", ref _ic726[104]);
if (!(Truthy(I_725))) {
return default;
}
SetC(I_725, "propArm", GetC(Q_723, "arm", ref _ic726[105]), ref _ic726[106]);
if (!GetC(Q_723, "pk", ref _ic726[107]).IsNullish) {
SetC(I_725, "propK", GetC(Q_723, "pk", ref _ic726[108]), ref _ic726[109]);
}
SetC(I_725, "propFn", Fn((V _arrowThis734, int _argc727, V I2_733, V _a730, V _a731, V _a732, V[] _rest728) => {
IC[] _ic739 = _ic;
V m_735 = default;
V A_736 = default;
V B2_737 = default;
V w_738 = default;
m_735 = (SEq(c_721, me_95) ? V.True : V.False);
A_736 = (GetC(I2_733, "W", ref _ic739[110]) is var _t740 && !Truthy(_t740) ? _t740 : GetK(GetC(I2_733, "W", ref _ic739[111]), GetC((Truthy(m_735) ? MEL_101 : OPL_102), "paw", ref _ic739[112])));
B2_737 = (GetC(I2_733, "W", ref _ic739[113]) is var _t741 && !Truthy(_t741) ? _t741 : GetK(GetC(I2_733, "W", ref _ic739[114]), GetC((Truthy(m_735) ? ME_98 : OP_99), "paw", ref _ic739[115])));
w_738 = (Truthy(m_735) ? wMe_107 : wOp_108);
return ((V)((Truthy((A_736 is var _t742 && !Truthy(_t742) ? _t742 : B2_737)) ? JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(r2_21, V.Undef, Call(lerp_20, V.Undef, GetI(A_736, 0), GetI(B2_737, 0), w_738))).S(" ").V(Call(r2_21, V.Undef, Call(lerp_20, V.Undef, GetI(A_736, 1), GetI(B2_737, 1), w_738))).S(") rotate(").V(Call(r2_21, V.Undef, (Truthy(m_735) ? rMe_109 : rOp_110))).S(") scale(").V(GetC(Q_723, "k", ref _ic739[116])).S(")").S((Truthy(GetC(Q_723, "grip", ref _ic739[118])) ? JsStrBuf.Begin().S(" translate(0 ").N((-ToNum(GetC(Q_723, "grip", ref _ic739[117])))).S(")").End() : "")).S("\">").V(GetC(Q_723, "pad", ref _ic739[119])).S("</g>").End() : "")));
return default;
}, 1, "", true), ref _ic726[120]);
return default;
}, 1, "", true));
learn_123 = Fn((V _arrowThis751, int _argc743, V c_749, V Q_750, V _a747, V _a748, V[] _rest744) => {
IC[] _ic754 = _ic;
V p_752 = default;
V o_753 = default;
p_752 = ((GetC(c_749, "I", ref _ic754[121]) is var _t755 && !Truthy(_t755) ? _t755 : GetC(GetC(c_749, "I", ref _ic754[122]), "W", ref _ic754[123])) is var _t756 && !Truthy(_t756) ? _t756 : GetK(GetC(GetC(c_749, "I", ref _ic754[124]), "W", ref _ic754[125]), GetC(Q_750, "paw", ref _ic754[126])));
if (!(Truthy(p_752))) {
return default;
}
o_753 = Arr(((V)((ToNum(GetI(p_752, 0)) - 50D))), ((V)((ToNum(GetI(p_752, 1)) - 93D))));
SetC(Q_750, "off", (Truthy(GetC(Q_750, "offN", ref _ic754[129])) ? Arr(Call(lerp_20, V.Undef, GetI(GetC(Q_750, "off", ref _ic754[127]), 0), GetI(o_753, 0), ((V)(0.5))), Call(lerp_20, V.Undef, GetI(GetC(Q_750, "off", ref _ic754[128]), 1), GetI(o_753, 1), ((V)(0.5)))) : o_753), ref _ic754[130]);
IncM(Q_750, "offN", 1D, false);
return default;
}, 2, "", true);
scoreTx_124 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[68], _ln[68], ((V)("yg-pill")), ((V)("position:absolute;left:50%;top:12.5%;transform:translateX(-50%);font-size:14px;padding:6px 12px;white-space:nowrap;"))), InvokeC(stage_60, "querySelector", ref _mc482[49], ((V)(".yg-hud"))));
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
say_148 = Fn((V _arrowThis763, int _argc757, V _a759, V _a760, V _a761, V _a762, V[] _rest758) => {
MC[] _mc765 = _mc;
IC[] _ic764 = _ic;
SetC(scoreTx_124, "textContent", ((V)(JsStrBuf.Begin().S("You ").V(GetI(pts_133, 0)).S(" \u2013 ").V(GetI(pts_133, 1)).S(" ").V(okName_93).End())), ref _ic764[131]);
InvokeC(ctx_41, "timer", ref _mc765[50], ((V)("")));
return default;
}, 0, "", true);
api_156 = NewObj(10).Put("oppKey", ok_92).Put("start", Fn((V _self766, int _argc767, V _a769, V _a770, V _a771, V _a772, V[] _rest768) => {
MC[] _mc774 = _mc;
IC[] _ic773 = _ic;
if (_self766.IsNullish) _self766 = GlobalV;
SetC(api_156, "_done", (false ? V.True : V.False), ref _ic773[132]);
pts_133 = Arr(((V)(0D)), ((V)(0D)));
rally_134 = 0D;
best_135 = 0D;
serveN_137 = 0D;
InvokeC(ctx_41, "setScore", ref _mc774[51], ((V)(0D)));
Call(say_148, V.Undef);
Call(newBall_149, V.Undef, ((V)(0D)));
InvokeC(me_95, "play", ref _mc774[52], ((V)("idle")));
InvokeC(opp_94, "play", ref _mc774[53], ((V)("idle")));
return default;
}, 0, "start", false)).Put("down", Fn((V _self775, int _argc776, V p_782, V _a779, V _a780, V _a781, V[] _rest777) => {
MC[] _mc784 = _mc;
IC[] _ic783 = _ic;
if (_self775.IsNullish) _self775 = GlobalV;
pxT_127 = Call(fingerToPx_75, V.Undef, GetC(p_782, "x", ref _ic783[133]));
if (((string.Equals(phase_138.Str, "serve") && SEqN(serve_136, 0D)) && ((ToNum(tNow_140) - ToNum(ph0_139)) > 300D))) {
phase_138.Set("play");
InvokeC(ctx_41, "hint", ref _mc784[54], ((V)("")));
SetC(b_132, "x", Call(faceMe_116, V.Undef), ref _ic783[134]);
Call(hitByMe_151, V.Undef, ((V)(1D)));
}
return default;
}, 1, "down", false)).Put("move", Fn((V _self785, int _argc786, V p_792, V _a789, V _a790, V _a791, V[] _rest787) => {
IC[] _ic793 = _ic;
if (_self785.IsNullish) _self785 = GlobalV;
pxT_127 = Call(fingerToPx_75, V.Undef, GetC(p_792, "x", ref _ic793[135]));
return default;
}, 1, "move", false)).Put("key", Fn((V _self794, int _argc795, V k_801, V dn_802, V _a799, V _a800, V[] _rest796) => {
MC[] _mc803 = _mc;
if (_self794.IsNullish) _self794 = GlobalV;
if (!(Truthy(dn_802))) {
return default;
}
if (SEqS(k_801, "ArrowLeft")) {
pxT_127 = Call(cl_19, V.Undef, ((V)((ToNum(pxT_127) - 0.15))), ((V)((-PXM_64))), ((V)(PXM_64)));
return (true ? V.True : V.False);
}
if (SEqS(k_801, "ArrowRight")) {
pxT_127 = Call(cl_19, V.Undef, Add(pxT_127, ((V)(0.15))), ((V)((-PXM_64))), ((V)(PXM_64)));
return (true ? V.True : V.False);
}
if ((SEqS(k_801, " ") || SEqS(k_801, "ArrowUp"))) {
InvokeC(api_156, "down", ref _mc803[55], Lit(ref _sh[69], _ln[69], ((V)((((ToNum(W_44) / 2D) + PAN0_61) + (px_126 * (ToNum(KP_63) - PANK_62)))))));
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis810, int _argc804, V _a806, V _a807, V _a808, V _a809, V[] _rest805) => {
MC[] _mc811 = _mc;
IC[] _ic821 = _ic;
return Lit(ref _sh[70], _ln[70], ((V)(phase_138.Str)), InvokeC(pts_133, "slice", ref _mc811[56]), ((V)(rally_134)), ((V)(best_135)), (b_132 is var _t822 && !Truthy(_t822) ? _t822 : InvokeC(Arr(GetC(b_132, "x", ref _ic821[136]), GetC(b_132, "y", ref _ic821[137]), GetC(b_132, "z", ref _ic821[138])), "map", ref _mc811[58], Fn((V _arrowThis819, int _argc812, V v_818, V _a815, V _a816, V _a817, V[] _rest813) => {
MC[] _mc820 = _mc;
return ((V)(ToNum(InvokeC(v_818, "toFixed", ref _mc820[57], ((V)(2D))))));
}, 1, "", true))), ((V)(ToNum(InvokeC(((V)(px_126)), "toFixed", ref _mc811[59], ((V)(2D)))))), InvokeC(GetC((GeN(wMe_107, 0.5) ? ME_98 : MEL_101), "off", ref _ic821[139]), "map", ref _mc811[61], Fn((V _arrowThis830, int _argc823, V v_829, V _a826, V _a827, V _a828, V[] _rest824) => {
MC[] _mc831 = _mc;
return ((V)(ToNum(InvokeC(v_829, "toFixed", ref _mc831[60], ((V)(1D))))));
}, 1, "", true)), InvokeC(GetC((GeN(wOp_108, 0.5) ? OP_99 : OPL_102), "off", ref _ic821[140]), "map", ref _mc811[63], Fn((V _arrowThis839, int _argc832, V v_838, V _a835, V _a836, V _a837, V[] _rest833) => {
MC[] _mc840 = _mc;
return ((V)(ToNum(InvokeC(v_838, "toFixed", ref _mc840[62], ((V)(1D))))));
}, 1, "", true)), ((V)((GeN(wMe_107, 0.5) ? "right" : "left"))), ((V)((GeN(wOp_108, 0.5) ? "right" : "left"))), ((V)(ToNum(InvokeC(meU_103, "toFixed", ref _mc811[64], ((V)(2D)))))), ((V)(ToNum(InvokeC(opU_105, "toFixed", ref _mc811[65], ((V)(2D)))))), ((V)(ToNum(InvokeC(ox_129, "toFixed", ref _mc811[66], ((V)(2D)))))));
}, 0, "_state", true)).Put("_aimAt", Fn((V _arrowThis847, int _argc841, V _a843, V _a844, V _a845, V _a846, V[] _rest842) => {
IC[] _ic848 = _ic;
if (Truthy((b_132 is var _t849 && !Truthy(_t849) ? _t849 : (LtN(GetC(b_132, "vz", ref _ic848[141]), 0D) ? V.True : V.False)))) {
double tz_850 = 0;
tz_850 = ((ZP_55 - ToNum(GetC(b_132, "z", ref _ic848[142]))) / ToNum(GetC(b_132, "vz", ref _ic848[143])));
pxT_127 = Call(cl_19, V.Undef, Add(GetC(b_132, "x", ref _ic848[144]), ((V)((ToNum(GetC(b_132, "vx", ref _ic848[145])) * tz_850)))), ((V)((-PXM_64))), ((V)(PXM_64)));
}
return default;
}, 0, "_aimAt", true)).Put("celebrate", Fn((V _self851, int _argc852, V st_858, V _a855, V _a856, V _a857, V[] _rest853) => {
MC[] _mc860 = _mc;
IC[] _ic859 = _ic;
if (_self851.IsNullish) _self851 = GlobalV;
SetC(api_156, "_done", (true ? V.True : V.False), ref _ic859[146]);
InvokeC(me_95, "pose", ref _mc860[67], Lit(ref _sh[71], _ln[71], ((V)(60D))));
InvokeC(me_95, "yaw", ref _mc860[68], ((V)(0D)));
InvokeC(me_95, "play", ref _mc860[69], ((V)((GeN(st_858, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self861, int _argc862, V dt_868, V t_869, V _a866, V _a867, V[] _rest863) => {
MC[] _mc898 = _mc;
IC[] _ic880 = _ic;
double px0_870 = 0;
V tgt_871 = default;
double sp_872 = 0;
V ox0_873 = default;
V windMe_874 = default;
V windOp_875 = default;
V runMe_876 = default;
V runOp_877 = default;
V fc_878 = default;
if (_self861.IsNullish) _self861 = GlobalV;
tNow_140 = t_869;
px0_870 = px_126;
tgt_871 = pxT_127;
if (Truthy((((b_132 is var _t879 && !Truthy(_t879) ? _t879 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t881 && !Truthy(_t881) ? _t881 : (LtN(GetC(b_132, "vz", ref _ic880[147]), 0D) ? V.True : V.False)) is var _t882 && !Truthy(_t882) ? _t882 : (GtN(GetC(b_132, "z", ref _ic880[148]), ZP_55) ? V.True : V.False)))) {
double tz_883 = 0;
V gx_884 = default;
double s_885 = 0;
tz_883 = ((ZP_55 - ToNum(GetC(b_132, "z", ref _ic880[149]))) / ToNum(GetC(b_132, "vz", ref _ic880[150])));
gx_884 = Add(GetC(b_132, "x", ref _ic880[151]), ((V)((ToNum(GetC(b_132, "vx", ref _ic880[152])) * tz_883))));
s_885 = ((System.Math.Abs((ToNum(gx_884) - ToNum(pxT_127))) > 0.04) ? Sign((ToNum(gx_884) - ToNum(pxT_127))) : meUT_104);
tgt_871 = Call(cl_19, V.Undef, Add(pxT_127, Call(cl_19, V.Undef, ((V)(((ToNum(gx_884) - (s_885 * ToNum(Call(dMe_114, V.Undef, ((V)(s_885)))))) - ToNum(pxT_127)))), ((V)((-ASSIST_67))), ((V)(ASSIST_67)))), ((V)((-PXM_64))), ((V)(PXM_64)));
}
if (!(Truthy(Call(stillNow_119, V.Undef, t_869)))) {
px_126 = (px_126 + ((ToNum(tgt_871) - px_126) * (1D - FdLibm.Exp(((-ToNum(dt_868)) * 12D)))));
}
pv_128 = ((px_126 - px0_870) / Max(ToNum(dt_868), 0.001));
if (Truthy((((b_132 is var _t886 && !Truthy(_t886) ? _t886 : (string.Equals(phase_138.Str, "serve") ? V.True : V.False)) is var _t887 && !Truthy(_t887) ? _t887 : (SEqN(serve_136, 1D) ? V.True : V.False)) is var _t888 && !Truthy(_t888) ? _t888 : (((ToNum(t_869) - ToNum(ph0_139)) > 900D) ? V.True : V.False)))) {
phase_138.Set("play");
Call(hitByOpp_152, V.Undef);
}
if (Truthy(((b_132 is var _t889 && !Truthy(_t889) ? _t889 : (string.Equals(phase_138.Str, "serve") ? V.True : V.False)) is var _t890 && !Truthy(_t890) ? _t890 : (SEqN(serve_136, 0D) ? V.True : V.False)))) {
SetC(b_132, "x", Call(faceMe_116, V.Undef), ref _ic880[153]);
SetC(b_132, "y", ((V)(((TY_52 + 0.3) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_869) - ToNum(ph0_139)) / 260D))) * 0.15)))), ref _ic880[154]);
SetC(b_132, "z", ((V)((ZP_55 + 0.02))), ref _ic880[155]);
}
if (Truthy((b_132 is var _t891 && !Truthy(_t891) ? _t891 : ((string.Equals(phase_138.Str, "play") || string.Equals(phase_138.Str, "point")) ? V.True : V.False)))) {
double n_892 = 0;
n_892 = 4D;
{
double i_893 = 0;
i_893 = 0D;
while (true) {
if (!((i_893 < n_892))) break;
double h_895 = 0;
V pz_896 = default;
h_895 = (ToNum(dt_868) / n_892);
pz_896 = GetC(b_132, "z", ref _ic880[156]);
OpSetC(b_132, "vy", 1, ((V)((G_47 * h_895))), ref _ic880[157]);
OpSetC(b_132, "x", 0, ((V)((ToNum(GetC(b_132, "vx", ref _ic880[158])) * h_895))), ref _ic880[159]);
OpSetC(b_132, "y", 0, ((V)((ToNum(GetC(b_132, "vy", ref _ic880[160])) * h_895))), ref _ic880[161]);
OpSetC(b_132, "z", 0, ((V)((ToNum(GetC(b_132, "vz", ref _ic880[162])) * h_895))), ref _ic880[163]);
if (((((LeN(GetC(b_132, "y", ref _ic880[164]), (TY_52 + BR_54)) && LtN(GetC(b_132, "vy", ref _ic880[165]), 0D)) && (System.Math.Abs(ToNum(GetC(b_132, "x", ref _ic880[166]))) <= TW_48)) && GeN(GetC(b_132, "z", ref _ic880[167]), Z0_49)) && LeN(GetC(b_132, "z", ref _ic880[168]), Z1_50))) {
double hs_897 = 0;
SetC(b_132, "y", ((V)((TY_52 + BR_54))), ref _ic880[169]);
SetC(b_132, "vy", ((V)(((-ToNum(GetC(b_132, "vy", ref _ic880[170]))) * 0.82))), ref _ic880[171]);
IncM(b_132, "bounces", 1D, false);
InvokeC(SFX_23, "tap", ref _mc898[70]);
hs_897 = (LtN(GetC(b_132, "z", ref _ic880[172]), ZN_51) ? 0D : 1D);
if (string.Equals(phase_138.Str, "play")) {
if (SEqN(lastHit_143, hs_897)) {
Call(point_153, V.Undef, (SEqN(lastHit_143, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_143, 1D) ? "Fault!" : "Fault"))));
} else {
if (GeN(GetC(b_132, "bounces", ref _ic880[173]), 2D)) {
Call(point_153, V.Undef, ((hs_897 == 1D) ? V.True : V.False), ((hs_897 == 1D) ? ((V)("Point!")) : V.Null));
}
}
}
}
if ((((string.Equals(phase_138.Str, "play") && (((ToNum(pz_896) - ZN_51) * (ToNum(GetC(b_132, "z", ref _ic880[174])) - ZN_51)) <= 0D)) && LtN(GetC(b_132, "y", ref _ic880[175]), ((TY_52 + NH_53) + BR_54))) && (System.Math.Abs(ToNum(GetC(b_132, "x", ref _ic880[176]))) < (TW_48 + 0.06)))) {
SetC(b_132, "vz", ((V)(((-ToNum(GetC(b_132, "vz", ref _ic880[177]))) * 0.15))), ref _ic880[178]);
OpSetC(b_132, "vx", 2, ((V)(0.3)), ref _ic880[179]);
InvokeC(SFX_23, "thud", ref _mc898[71]);
Call(point_153, V.Undef, (SEqN(lastHit_143, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_143, 1D) ? "Net!" : "Into the net"))));
}
if (LtN(GetC(b_132, "y", ref _ic880[180]), BR_54)) {
if ((string.Equals(phase_138.Str, "play") && SEqN(GetC(b_132, "bounces", ref _ic880[181]), 0D))) {
Call(point_153, V.Undef, (SEqN(lastHit_143, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_143, 1D) ? "Out!" : "Out"))));
}
SetC(b_132, "y", ((V)(BR_54)), ref _ic880[182]);
SetC(b_132, "vy", ((V)(((-ToNum(GetC(b_132, "vy", ref _ic880[183]))) * 0.5))), ref _ic880[184]);
OpSetC(b_132, "vx", 2, ((V)(0.7)), ref _ic880[185]);
OpSetC(b_132, "vz", 2, ((V)(0.7)), ref _ic880[186]);
}
if (string.Equals(phase_138.Str, "play")) {
if (((LtN(GetC(b_132, "vz", ref _ic880[187]), 0D) && GeN(pz_896, ZP_55)) && LtN(GetC(b_132, "z", ref _ic880[188]), ZP_55))) {
if (SEqN(GetC(b_132, "bounces", ref _ic880[189]), 0D)) {
Call(point_153, V.Undef, (true ? V.True : V.False), ((V)("Out!")));
} else {
if (Truthy(((LtN(GetC(b_132, "y", ref _ic880[190]), (TY_52 + 0.75)) ? V.True : V.False) is var _t899 && !Truthy(_t899) ? _t899 : Call(reachMe_122, V.Undef, GetC(b_132, "x", ref _ic880[191]))))) {
Call(hitByMe_151, V.Undef);
}
}
}
if (LtN(GetC(b_132, "z", ref _ic880[192]), (ZP_55 - 0.35))) {
Call(point_153, V.Undef, (false ? V.True : V.False), V.Null);
}
if (((GtN(GetC(b_132, "vz", ref _ic880[193]), 0D) && LeN(pz_896, ZO_56)) && GtN(GetC(b_132, "z", ref _ic880[194]), ZO_56))) {
if (SEqN(GetC(b_132, "bounces", ref _ic880[195]), 0D)) {
Call(point_153, V.Undef, (false ? V.True : V.False), ((V)("Out")));
} else {
if (LtN(GetC(b_132, "y", ref _ic880[196]), (TY_52 + 0.75))) {
double dx_900 = 0;
V pMiss_901 = default;
dx_900 = System.Math.Abs((ToNum(GetC(b_132, "x", ref _ic880[197])) - ToNum(Call(faceOp_117, V.Undef))));
pMiss_901 = Call(cl_19, V.Undef, ((V)((((0.01 + (rally_134 * 0.002)) + ((dx_900 / 0.13) * 0.15)) - ((ToNum(skill_144) - 0.5) * 0.08)))), ((V)(0.01)), ((V)(0.4)));
if (((dx_900 < 0.13) && Gt(InvokeC(GV("Math", ref _ic880[198]), "random", ref _mc898[72]), pMiss_901))) {
Call(hitByOpp_152, V.Undef);
} else {
if ((dx_900 < 0.2)) {
swingO_142 = tNow_140;
}
}
}
}
}
if (GtN(GetC(b_132, "z", ref _ic880[199]), (ZO_56 + 0.4))) {
Call(point_153, V.Undef, (true ? V.True : V.False), ((V)("Point!")));
}
}
i_893++;
}
}
}
if ((((string.Equals(phase_138.Str, "point") && !(NumTruthy(ptIdle_113))) && ((ToNum(t_869) - ToNum(ph0_139)) >= PTB_72)) && !(Truthy(Call(ptDone_118, V.Undef))))) {
ptIdle_113 = 1D;
InvokeC(me_95, "play", ref _mc898[73], ((V)("idle")));
InvokeC(opp_94, "play", ref _mc898[74], ((V)("idle")));
}
if ((string.Equals(phase_138.Str, "point") && ((ToNum(t_869) - ToNum(ph0_139)) > PTE_73))) {
if ((GeN(GetI(pts_133, 0), 7D) || GeN(GetI(pts_133, 1), 7D))) {
V won_902 = default;
phase_138.Set("done");
won_902 = (Gt(GetI(pts_133, 0), GetI(pts_133, 1)) ? V.True : V.False);
if (Truthy(won_902)) {
Invoke(ctx_41, "add", ((V)((50D + (best_135 * 5D)))), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.46))), ((V)(JsStrBuf.Begin().S("You win! +").N((50D + (best_135 * 5D))).End())), ((V)("#ffe36e")));
} else {
InvokeC(ctx_41, "add", ref _mc898[75], ((V)((best_135 * 5D))));
}
InvokeC(ctx_41, "finish", ref _mc898[76], Lit(ref _sh[72], _ln[72], ((V)((Truthy(won_902) ? "You win!" : JsStrBuf.Begin().V(okName_93).S(" wins").End()))), ((V)(JsStrBuf.Begin().S("You ").V(GetI(pts_133, 0)).S(" \u2013 ").V(GetI(pts_133, 1)).S(" \u00b7 best rally ").N(best_135).End())), ((V)(900D))));
} else {
serveN_137++;
Call(newBall_149, V.Undef, ((V)((System.Math.Floor((serveN_137 / 2D)) % 2D))));
}
}
if (Truthy(((b_132 is var _t903 && !Truthy(_t903) ? _t903 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t904 && !Truthy(_t904) ? _t904 : (GtN(GetC(b_132, "vz", ref _ic880[200]), 0D) ? V.True : V.False)))) {
if (((ToNum(t_869) - ToNum(myHitAt_125)) > ((0.2 - (ToNum(skill_144) * 0.1)) * 1000D))) {
double tz_905 = 0;
V gx_906 = default;
double err_907 = 0;
tz_905 = ((ZO_56 - ToNum(GetC(b_132, "z", ref _ic880[201]))) / ToNum(GetC(b_132, "vz", ref _ic880[202])));
gx_906 = Add(GetC(b_132, "x", ref _ic880[203]), ((V)((ToNum(GetC(b_132, "vx", ref _ic880[204])) * tz_905))));
err_907 = (((1D - ToNum(skill_144)) * 0.16) * FdLibm.Sin(((ToNum(t_869) / 300D) + rally_134)));
if ((System.Math.Abs((ToNum(gx_906) - ToNum(ox_129))) > 0.04)) {
opSide_111 = Sign((ToNum(gx_906) - ToNum(ox_129)));
} else {
if (!(NumTruthy(opSide_111))) {
opSide_111 = opUT_106;
}
}
oxT_130 = Call(cl_19, V.Undef, ((V)(((ToNum(gx_906) - (opSide_111 * ToNum(Call(dOp_115, V.Undef, ((V)(opSide_111)))))) + err_907))), ((V)((-OXM_68))), ((V)(OXM_68)));
}
} else {
if ((!string.Equals(phase_138.Str, "serve") || SEqN(serve_136, 0D))) {
oxT_130 = Call(lerp_20, V.Undef, oxT_130, ((V)(0D)), ((V)((1D - FdLibm.Exp(((-ToNum(dt_868)) * 2D))))));
}
}
sp_872 = (Truthy(Call(stillNow_119, V.Undef, t_869)) ? 0D : (0.7 + (ToNum(skill_144) * 0.7)));
ox0_873 = ox_129;
ox_129 = Add(ox_129, Call(cl_19, V.Undef, ((V)((ToNum(oxT_130) - ToNum(ox_129)))), ((V)(((-sp_872) * ToNum(dt_868)))), ((V)((sp_872 * ToNum(dt_868))))));
if ((string.Equals(phase_138.Str, "serve") && SEqN(serve_136, 1D))) {
ox_129 = Call(lerp_20, V.Undef, ox_129, ((V)(0D)), ((V)(0.1)));
SetC(b_132, "x", Call(faceOp_117, V.Undef), ref _ic880[205]);
SetC(b_132, "y", ((V)(((TY_52 + 0.28) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_869) - ToNum(ph0_139)) / 240D))) * 0.12)))), ref _ic880[206]);
SetC(b_132, "z", ((V)((ZO_56 - 0.02))), ref _ic880[207]);
}
ov_131 = ((ToNum(ox_129) - ToNum(ox0_873)) / Max(ToNum(dt_868), 0.001));
windMe_874 = (Truthy((((b_132 is var _t908 && !Truthy(_t908) ? _t908 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t909 && !Truthy(_t909) ? _t909 : (LtN(GetC(b_132, "vz", ref _ic880[210]), 0D) ? V.True : V.False)) is var _t910 && !Truthy(_t910) ? _t910 : (GtN(GetC(b_132, "z", ref _ic880[211]), ZP_55) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ToNum(GetC(b_132, "z", ref _ic880[208])) - ZP_55) / (-ToNum(GetC(b_132, "vz", ref _ic880[209])))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
windOp_875 = (Truthy((((b_132 is var _t911 && !Truthy(_t911) ? _t911 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t912 && !Truthy(_t912) ? _t912 : (GtN(GetC(b_132, "vz", ref _ic880[214]), 0D) ? V.True : V.False)) is var _t913 && !Truthy(_t913) ? _t913 : (LtN(GetC(b_132, "z", ref _ic880[215]), ZO_56) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ZO_56 - ToNum(GetC(b_132, "z", ref _ic880[212]))) / ToNum(GetC(b_132, "vz", ref _ic880[213]))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
runMe_876 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(pv_128) / 1.6))), ((V)(0D)), ((V)(1D)));
runOp_877 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(ov_131) / 1.4))), ((V)(0D)), ((V)(1D)));
if (Truthy(((((b_132 is var _t914 && !Truthy(_t914) ? _t914 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t915 && !Truthy(_t915) ? _t915 : (LtN(GetC(b_132, "vz", ref _ic880[216]), 0D) ? V.True : V.False)) is var _t916 && !Truthy(_t916) ? _t916 : (GtN(GetC(b_132, "z", ref _ic880[217]), ZP_55) ? V.True : V.False)) is var _t917 && !Truthy(_t917) ? _t917 : (((ToNum(t_869) - ToNum(swingP_141)) > 600D) ? V.True : V.False)))) {
double tz_918 = 0;
V gx_919 = default;
tz_918 = ((ToNum(GetC(b_132, "z", ref _ic880[218])) - ZP_55) / (-ToNum(GetC(b_132, "vz", ref _ic880[219]))));
gx_919 = Add(GetC(b_132, "x", ref _ic880[220]), ((V)((ToNum(GetC(b_132, "vx", ref _ic880[221])) * tz_918))));
if (Truthy((((tz_918 < 0.075) ? V.True : V.False) is var _t920 && !Truthy(_t920) ? _t920 : Call(reachMe_122, V.Undef, gx_919, ((V)(0.08)))))) {
swingP_141 = ((V)((ToNum(Add(t_869, ((V)((tz_918 * 1000D))))) - 60D)));
}
}
if (Truthy(((((b_132 is var _t921 && !Truthy(_t921) ? _t921 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t922 && !Truthy(_t922) ? _t922 : (GtN(GetC(b_132, "vz", ref _ic880[222]), 0D) ? V.True : V.False)) is var _t923 && !Truthy(_t923) ? _t923 : (LtN(GetC(b_132, "z", ref _ic880[223]), ZO_56) ? V.True : V.False)) is var _t924 && !Truthy(_t924) ? _t924 : (((ToNum(t_869) - ToNum(swingO_142)) > 600D) ? V.True : V.False)))) {
double tz_925 = 0;
V gx_926 = default;
tz_925 = ((ZO_56 - ToNum(GetC(b_132, "z", ref _ic880[224]))) / ToNum(GetC(b_132, "vz", ref _ic880[225])));
gx_926 = Add(GetC(b_132, "x", ref _ic880[226]), ((V)((ToNum(GetC(b_132, "vx", ref _ic880[227])) * tz_925))));
if (((tz_925 < 0.075) && (System.Math.Abs((ToNum(gx_926) - ToNum(Call(faceOp_117, V.Undef)))) < 0.2))) {
swingO_142 = ((V)((ToNum(Add(t_869, ((V)((tz_925 * 1000D))))) - 60D)));
}
}
fc_878 = Call(reactF_120, V.Undef, t_869);
{
V swM_927 = default;
V swO_928 = default;
double st_929 = 0;
swM_927 = ((((ToNum(t_869) - ToNum(swingP_141)) > (-60D)) && ((ToNum(t_869) - ToNum(swingP_141)) < 450D)) ? V.True : V.False);
swO_928 = ((((ToNum(t_869) - ToNum(swingO_142)) > (-60D)) && ((ToNum(t_869) - ToNum(swingO_142)) < 450D)) ? V.True : V.False);
if ((!(Truthy(swM_927)) && !(Truthy(GetC(api_156, "_done", ref _ic880[228]))))) {
double s_930 = 0;
s_930 = 0D;
if (Truthy((((b_132 is var _t931 && !Truthy(_t931) ? _t931 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t932 && !Truthy(_t932) ? _t932 : (LtN(GetC(b_132, "vz", ref _ic880[229]), 0D) ? V.True : V.False)) is var _t933 && !Truthy(_t933) ? _t933 : (GtN(GetC(b_132, "z", ref _ic880[230]), ZP_55) ? V.True : V.False)))) {
double tz_934 = 0;
V gx_935 = default;
tz_934 = ((ZP_55 - ToNum(GetC(b_132, "z", ref _ic880[231]))) / ToNum(GetC(b_132, "vz", ref _ic880[232])));
gx_935 = Add(GetC(b_132, "x", ref _ic880[233]), ((V)((ToNum(GetC(b_132, "vx", ref _ic880[234])) * tz_934))));
if (((tz_934 < 0.45) && (System.Math.Abs((ToNum(gx_935) - px_126)) > 0.04))) {
s_930 = Sign((ToNum(gx_935) - px_126));
}
}
if ((!(NumTruthy(s_930)) && (System.Math.Abs(pv_128) > 0.3))) {
s_930 = Sign(pv_128);
}
if (NumTruthy(s_930)) {
meUT_104 = s_930;
}
}
if (!(Truthy(swO_928))) {
double s_936 = 0;
s_936 = (Truthy(((b_132 is var _t937 && !Truthy(_t937) ? _t937 : (string.Equals(phase_138.Str, "play") ? V.True : V.False)) is var _t938 && !Truthy(_t938) ? _t938 : (GtN(GetC(b_132, "vz", ref _ic880[235]), 0D) ? V.True : V.False))) ? opSide_111 : 0D);
if ((!(NumTruthy(s_936)) && (System.Math.Abs(ov_131) > 0.3))) {
s_936 = Sign(ov_131);
}
if (NumTruthy(s_936)) {
opUT_106 = s_936;
}
}
st_929 = ((2D * ToNum(dt_868)) / SWT_71);
meU_103 = Add(meU_103, Call(cl_19, V.Undef, ((V)((meUT_104 - ToNum(meU_103)))), ((V)((-st_929))), ((V)(st_929))));
opU_105 = Add(opU_105, Call(cl_19, V.Undef, ((V)((opUT_106 - ToNum(opU_105)))), ((V)((-st_929))), ((V)(st_929))));
wMe_107 = Call(SM_58, V.Undef, ((V)((ToNum(Add(meU_103, ((V)(1D)))) / 2D))));
wOp_108 = Call(SM_58, V.Undef, ((V)((ToNum(Add(opU_105, ((V)(1D)))) / 2D))));
if (Truthy(GetC(me_95, "I", ref _ic880[236]))) {
SetC(GetC(me_95, "I", ref _ic880[238]), "propArm", GetC((GeN(wMe_107, 0.5) ? ME_98 : MEL_101), "arm", ref _ic880[237]), ref _ic880[239]);
SetC(GetC(me_95, "I", ref _ic880[241]), "propK", (GtN(fc_878, 0.5) ? ((V)((-999D))) : GetC(ME_98, "pk", ref _ic880[240])), ref _ic880[242]);
}
if (Truthy(GetC(opp_94, "I", ref _ic880[243]))) {
SetC(GetC(opp_94, "I", ref _ic880[245]), "propArm", GetC((GeN(wOp_108, 0.5) ? OP_99 : OPL_102), "arm", ref _ic880[244]), ref _ic880[246]);
SetC(GetC(opp_94, "I", ref _ic880[247]), "propK", (GtN(fc_878, 0.5) ? ((V)((-999D))) : V.Null), ref _ic880[248]);
}
}
if (!(Truthy(GetC(api_156, "_done", ref _ic880[249])))) {
rMe_109 = Call(poseCreature_155, V.Undef, me_95, ME_98, MEL_101, wMe_107, Call(swingPose_154, V.Undef, windMe_874, ((V)((ToNum(t_869) - ToNum(swingP_141))))), runMe_876, dt_868, ((V)(180D)), Call(cl_19, V.Undef, ((V)((pv_128 * 6D))), ((V)((-14D))), ((V)(14D))), Lit(ref _sh[73], _ln[73], Call(cl_19, V.Undef, ((V)((pv_128 * 5D))), ((V)((-7D))), ((V)(7D))), ((V)((string.Equals(phase_138.Str, "point") ? 0D : 0.2)))), ((V)((1D - ToNum(fc_878)))));
}
rOp_110 = Call(poseCreature_155, V.Undef, opp_94, OP_99, OPL_102, wOp_108, Call(swingPose_154, V.Undef, windOp_875, ((V)((ToNum(t_869) - ToNum(swingO_142))))), runOp_877, dt_868, ((V)(0D)), Call(cl_19, V.Undef, ((V)(((-ov_131) * 6D))), ((V)((-16D))), ((V)(16D))), Lit(ref _sh[74], _ln[74], Call(cl_19, V.Undef, ((V)(((-ov_131) * 5D))), ((V)((-7D))), ((V)(7D)))), ((V)((1D - ToNum(fc_878)))));
pvPrev_147 = pv_128;
{
V mq_939 = default;
V oq_940 = default;
mq_939 = ((SEqN(meU_103, 1D) && !(Truthy(fc_878))) ? ME_98 : ((SEqN(meU_103, (-1D)) && !(Truthy(fc_878))) ? MEL_101 : V.Null));
oq_940 = ((SEqN(opU_105, 1D) && !(Truthy(fc_878))) ? OP_99 : ((SEqN(opU_105, (-1D)) && !(Truthy(fc_878))) ? OPL_102 : V.Null));
if (Truthy((((((mq_939 is var _t941 && !Truthy(_t941) ? _t941 : (GtN(t_869, 600D) ? V.True : V.False)) is var _t942 && !Truthy(_t942) ? _t942 : (LtN(GetC(mq_939, "offN", ref _ic880[250]), 6D) ? V.True : V.False)) is var _t943 && !Truthy(_t943) ? _t943 : (LtN(windMe_874, 0.05) ? V.True : V.False)) is var _t944 && !Truthy(_t944) ? _t944 : (((ToNum(t_869) - ToNum(swingP_141)) > 700D) ? V.True : V.False)) is var _t945 && !Truthy(_t945) ? _t945 : (LtN(runMe_876, 0.05) ? V.True : V.False)))) {
Call(learn_123, V.Undef, me_95, mq_939);
}
if (Truthy((((((oq_940 is var _t946 && !Truthy(_t946) ? _t946 : (GtN(t_869, 600D) ? V.True : V.False)) is var _t947 && !Truthy(_t947) ? _t947 : (LtN(GetC(oq_940, "offN", ref _ic880[251]), 6D) ? V.True : V.False)) is var _t948 && !Truthy(_t948) ? _t948 : (LtN(windOp_875, 0.05) ? V.True : V.False)) is var _t949 && !Truthy(_t949) ? _t949 : (((ToNum(t_869) - ToNum(swingO_142)) > 700D) ? V.True : V.False)) is var _t950 && !Truthy(_t950) ? _t950 : (LtN(runOp_877, 0.05) ? V.True : V.False)))) {
Call(learn_123, V.Undef, opp_94, oq_940);
}
}
{
Tup g_951 = default;
double k_952 = 0;
g_951 = CallT(P_46, V.Undef, ((V)(px_126)), ((V)((TY_52 + 0.11))), ((V)(ZP_55)));
k_952 = (MESZ_96 / 100D);
InvokeC(me_95, "set", ref _mc898[77], g_951.Get(0), ((V)(((ToNum(g_951.Get(1)) - (ToNum(Call(lerp_20, V.Undef, GetI(GetC(MEL_101, "off", ref _ic880[252]), 1), GetI(GetC(ME_98, "off", ref _ic880[253]), 1), wMe_107)) * k_952)) - ToNum(Call(hopY_121, V.Undef, (true ? V.True : V.False), ((V)(MESZ_96))))))), ((V)(MESZ_96)));
}
{
Tup g_953 = default;
double k_954 = 0;
g_953 = CallT(P_46, V.Undef, ox_129, ((V)((TY_52 + 0.12))), ((V)(ZO_56)));
k_954 = (OPSZ_97 / 100D);
InvokeC(opp_94, "set", ref _mc898[78], g_953.Get(0), ((V)(((ToNum(g_953.Get(1)) - (ToNum(Call(lerp_20, V.Undef, GetI(GetC(OPL_102, "off", ref _ic880[254]), 1), GetI(GetC(OP_99, "off", ref _ic880[255]), 1), wOp_108)) * k_954)) - ToNum(Call(hopY_121, V.Undef, (false ? V.True : V.False), ((V)(OPSZ_97))))))), ((V)(OPSZ_97)));
}
{
double pan_955 = 0;
V tr_956 = default;
pan_955 = (PAN0_61 - (px_126 * PANK_62));
tr_956 = ((V)(JsStrBuf.Begin().S("translateX(").V(Call(r2_21, V.Undef, ((V)(((pan_955 / ToNum(W_44)) * 100D))))).S("%)").End()));
InvokeC(Arr(scene_77, bg_42, oppL_78, tbl_79, GetC(ctx_41, "crl", ref _ic880[260]), fg_43), "forEach", ref _mc898[79], Fn((V _arrowThis964, int _argc957, V e_963, V _a960, V _a961, V _a962, V[] _rest958) => {
IC[] _ic965 = _ic;
if (!SEq(GetC(GetC(e_963, "style", ref _ic965[256]), "transform", ref _ic965[257]), tr_956)) {
SetC(GetC(e_963, "style", ref _ic965[258]), "transform", tr_956, ref _ic965[259]);
}
return default;
}, 1, "", true));
}
if (Truthy(b_132)) {
Tup s_966 = default;
double r_967 = 0;
V lay_968 = default;
V onT_969 = default;
double gy_970 = 0;
Tup g0_971 = default;
V hk_972 = default;
s_966 = CallT(P_46, V.Undef, GetC(b_132, "x", ref _ic880[261]), GetC(b_132, "y", ref _ic880[262]), GetC(b_132, "z", ref _ic880[263]));
r_967 = Max(3.4, ((BR_54 * ToNum(s_966.Get(2))) * 1.4));
InvokeC(ball_89, "setAttribute", ref _mc898[80], ((V)("cx")), Call(r2_21, V.Undef, s_966.Get(0)));
InvokeC(ball_89, "setAttribute", ref _mc898[81], ((V)("cy")), Call(r2_21, V.Undef, s_966.Get(1)));
InvokeC(ball_89, "setAttribute", ref _mc898[82], ((V)("r")), Call(r2_21, V.Undef, ((V)(r_967))));
lay_968 = (GtN(GetC(b_132, "z", ref _ic880[265]), ZN_51) ? ballFar_84 : (GtN(GetC(b_132, "z", ref _ic880[264]), 0.2) ? ballNear_86 : ballBack_87));
if (!SEq(GetC(ball_89, "parentNode", ref _ic880[266]), lay_968)) {
InvokeC(lay_968, "appendChild", ref _mc898[83], trail_90);
InvokeC(lay_968, "appendChild", ref _mc898[84], ball_89);
}
if (!SEq(GetC(ballSh_88, "parentNode", ref _ic880[267]), (GtN(GetC(b_132, "z", ref _ic880[268]), ZN_51) ? tbl_79 : ballNear_86))) {
if (GtN(GetC(b_132, "z", ref _ic880[269]), ZN_51)) {
InvokeC(tbl_79, "insertBefore", ref _mc898[85], ballSh_88, ballFar_84);
} else {
InvokeC(ballNear_86, "insertBefore", ref _mc898[86], ballSh_88, GetC(ballNear_86, "firstChild", ref _ic880[270]));
}
}
onT_969 = ((((System.Math.Abs(ToNum(GetC(b_132, "x", ref _ic880[271]))) <= TW_48) && GeN(GetC(b_132, "z", ref _ic880[272]), Z0_49)) && LeN(GetC(b_132, "z", ref _ic880[273]), Z1_50)) ? V.True : V.False);
gy_970 = (Truthy(onT_969) ? TY_52 : 0D);
g0_971 = CallT(P_46, V.Undef, GetC(b_132, "x", ref _ic880[274]), ((V)(gy_970)), GetC(b_132, "z", ref _ic880[275]));
hk_972 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(b_132, "y", ref _ic880[276])) - gy_970) / 1D)))), ((V)(0.2)), ((V)(1D)));
InvokeC(ballSh_88, "setAttribute", ref _mc898[87], ((V)("cx")), Call(r2_21, V.Undef, g0_971.Get(0)));
InvokeC(ballSh_88, "setAttribute", ref _mc898[88], ((V)("cy")), Call(r2_21, V.Undef, g0_971.Get(1)));
InvokeC(ballSh_88, "setAttribute", ref _mc898[89], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((r_967 * 1.2) * ToNum(hk_972))))));
InvokeC(ballSh_88, "setAttribute", ref _mc898[90], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((r_967 * 0.5) * ToNum(hk_972))))));
InvokeC(ballSh_88, "setAttribute", ref _mc898[91], ((V)("opacity")), Call(r2_21, V.Undef, ((V)((0.35 * ToNum(hk_972))))));
PushC(trailPts_145, ref _mc898[92], Arr(s_966.Get(0), s_966.Get(1)));
if (GtN(GetLen(trailPts_145), 6D)) {
InvokeC(trailPts_145, "shift", ref _mc898[93]);
}
InvokeC(trail_90, "setAttribute", ref _mc898[96], ((V)("d")), ((V)((string.Equals(phase_138.Str, "play") ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(trailPts_145, "map", ref _mc898[94], Fn((V _arrowThis980, int _argc973, V q_979, V _a976, V _a977, V _a978, V[] _rest974) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetI(q_979, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(q_979, 1))).End()));
}, 1, "", true)), "join", ref _mc898[95], ((V)("L")))).End() : ""))));
}
return default;
}, 2, "update", false)).Put("destroy", Fn((V _self981, int _argc982, V _a984, V _a985, V _a986, V _a987, V[] _rest983) => {
MC[] _mc998 = _mc;
IC[] _ic997 = _ic;
if (_self981.IsNullish) _self981 = GlobalV;
InvokeC(Arr(bg_42, GetC(ctx_41, "crl", ref _ic997[279]), fg_43), "forEach", ref _mc998[97], Fn((V _arrowThis995, int _argc988, V e_994, V _a991, V _a992, V _a993, V[] _rest989) => {
IC[] _ic996 = _ic;
SetC(GetC(e_994, "style", ref _ic996[277]), "transform", ((V)("")), ref _ic996[278]);
return default;
}, 1, "", true));
InvokeC(Arr(me_95, opp_94), "forEach", ref _mc998[98], Fn((V _arrowThis1006, int _argc999, V c_1005, V _a1002, V _a1003, V _a1004, V[] _rest1000) => {
IC[] _ic1007 = _ic;
if (Truthy(GetC(c_1005, "I", ref _ic1007[280]))) {
SetC(GetC(c_1005, "I", ref _ic1007[281]), "propFn", V.Null, ref _ic1007[282]);
SetC(GetC(c_1005, "I", ref _ic1007[283]), "propArm", V.Null, ref _ic1007[284]);
SetC(GetC(c_1005, "I", ref _ic1007[285]), "propK", V.Null, ref _ic1007[286]);
}
return default;
}, 1, "", true));
InvokeC(opp_94, "destroy", ref _mc998[99]);
InvokeC(oppL_78, "remove", ref _mc998[100]);
InvokeC(tbl_79, "remove", ref _mc998[101]);
InvokeC(scene_77, "remove", ref _mc998[102]);
return default;
}, 0, "destroy", false)).V;
InvokeC(ballFarSh_83, "remove", ref _mc482[103]);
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
