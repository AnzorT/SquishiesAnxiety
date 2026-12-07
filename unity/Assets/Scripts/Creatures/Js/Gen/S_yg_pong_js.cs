// yg-pong.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_pong_js
    {

        // eo (yg-pong.js:35), called directly
        static double H454(double u_455) { return (1D - ((1D - u_455) * (1D - u_455))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(218);
_mc = NewMC(101);
_sh = new Shape[90];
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
new string[] { "paw", "arm", "side", "ws", "off", "offN", "rot", "pad", "k" },
new string[] { "paw", "arm", "side", "ws", "off", "offN", "rot", "pad", "k" },
new string[] { "cls", "style" },
new string[] { "x" },
new string[] { "phase", "pts", "rally", "best", "b", "px", "off", "offO" },
new string[] { "armL" },
new string[] { "title", "sub", "delay" },
new string[] { "tilt", "smile" },
new string[] { "tilt" },
new string[] { "v", "life", "layer" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc877 = _mc;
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
InvokeC(YG_16, "add", ref _mc877[100], NewObj(11).Put("id", ((V)("pong"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Ping-Pong"))).Put("item", ((V)("Ping-Pong Table"))).Put("color", ((V)("#2f9e6f"))).Put("icon", ICON_24).Put("stars", Arr(((V)(100D)), ((V)(160D)), ((V)(220D)))).Put("coinK", ((V)(0.25))).Put("hint", ((V)("Slide left and right to move \u00b7 first to 7"))).Put("how", Arr(((V)("Slide your finger left and right: your creature runs to the ball and swings by itself.")), ((V)("Hit it on the paddle's edge (or while running) to angle your shot.")), ((V)("First to 7 wins. Long rallies score extra!")))).Put("make", Fn((V _self34, int _argc35, V ctx_41, V _a38, V _a39, V _a40, V[] _rest36) => {
MC[] _mc483 = _mc;
IC[] _ic484 = _ic;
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
V fingerToPx_65 = default;
V svgL_66 = default;
V scene_67 = default;
V oppL_68 = default;
V tbl_69 = default;
V quad_70 = default;
V line_71 = default;
V drawScene_72 = default;
V ballFarSh_73 = default;
V ballFar_74 = default;
V netG_75 = default;
V ballNear_76 = default;
V ballBack_77 = default;
V ballSh_78 = default;
V ball_79 = default;
V trail_80 = default;
V PADDLE_81 = default;
V ok_82 = default;
V okName_83 = default;
V opp_84 = default;
V me_85 = default;
double MESZ_86 = 0;
double OPSZ_87 = 0;
V ME_88 = default;
V OP_89 = default;
V learn_90 = default;
V scoreTx_91 = default;
double px_92 = 0;
V pxT_93 = default;
double pv_94 = 0;
V ox_95 = default;
V oxT_96 = default;
double ov_97 = 0;
V b_98 = default;
V pts_99 = default;
double rally_100 = 0;
double best_101 = 0;
V serve_102 = default;
double serveN_103 = 0;
JsStrBuf phase_104 = null;
V ph0_105 = default;
V tNow_106 = default;
V swingP_107 = default;
V swingO_108 = default;
V lastHit_109 = default;
V skill_110 = default;
V trailPts_111 = default;
V dustAt_112 = default;
double pvPrev_113 = 0;
V say_114 = default;
V newBall_115 = default;
V send_116 = default;
V hitByMe_117 = default;
V hitByOpp_118 = default;
V point_119 = default;
V swingPose_120 = default;
V poseCreature_121 = default;
V api_122 = default;
if (_self34.IsNullish) _self34 = GlobalV;
drawScene_72 = Fn((V _self123, int _argc124, V sv_130, V _a127, V _a128, V _a129, V[] _rest125) => {
MC[] _mc176 = _mc;
IC[] _ic145 = _ic;
V k0_131 = default;
V gp_132 = default;
double FT_133 = 0;
V far_134 = default;
V tree_135 = default;
if (_self123.IsNullish) _self123 = GlobalV;
k0_131 = CallT(P_46, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_57))).Get(2);
gp_132 = Fn((V _arrowThis144, int _argc136, V x_142, V z_143, V _a140, V _a141, V[] _rest137) => {
return Call(P_46, V.Undef, x_142, ((V)(0D)), z_143);
}, 2, "", true);
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_130), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"ppSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62b4f0\"/><stop offset=\"0.7\" stop-color=\"#aedcfa\"/><stop offset=\"1\" stop-color=\"#e2f4ff\"/></linearGradient>").S("<radialGradient id=\"ppSunG\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"ppLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8fcf62\"/><stop offset=\"1\" stop-color=\"#4f9a3c\"/></linearGradient>").S("<linearGradient id=\"ppFence\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c98f58\"/><stop offset=\"1\" stop-color=\"#a8703e\"/></linearGradient>").S("<linearGradient id=\"ppStone\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#d8d0c2\"/><stop offset=\"1\" stop-color=\"#bdb3a2\"/></linearGradient>").S("<radialGradient id=\"ppSun\" cx=\"88%\" cy=\"6%\" r=\"90%\"><stop offset=\"0\" stop-color=\"#fff4c8\" stop-opacity=\"0.4\"/><stop offset=\"1\" stop-color=\"#fff4c8\" stop-opacity=\"0\"/></radialGradient>").S("<filter id=\"ppGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.7\" numOctaves=\"3\" seed=\"8\"/><feColorMatrix values=\"0 0 0 0 0.3  0 0 0 0 0.28  0 0 0 0 0.25  0 0 0 0.5 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").End())), ref _ic145[5]);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[0], _ln[0], ((V)((-160D))), ((V)((-20D))), Add(W_44, ((V)(320D))), ((V)(380D)), ((V)("url(#ppSky)"))), sv_130);
FT_133 = (ToNum(CallT(P_46, V.Undef, ((V)(0D)), ((V)(1.45)), ((V)(GZ_57))).Get(1)) - 142D);
far_134 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)(FT_133)))).S(")").End()))), sv_130);
InvokeC(Arr(Arr(((V)(40D)), ((V)(96D)), ((V)(0.7))), Arr(((V)(210D)), ((V)(70D)), ((V)(0.55))), Arr(((V)(430D)), ((V)(104D)), ((V)(0.6))), Arr(((V)((-90D))), ((V)(70D)), ((V)(0.5))), Arr(((V)(620D)), ((V)(80D)), ((V)(0.6))), Arr(((V)(760D)), ((V)(60D)), ((V)(0.5)))), "forEach", ref _mc176[1], Fn((V _arrowThis159, int _argc146, V _a148, V _a149, V _a150, V _a151, V[] _rest147) => {
MC[] _mc175 = _mc;
V g_160 = default;
V x_154 = default;
V y_156 = default;
V k_158 = default;
{ V _t152 = ListOf(_a148);
{ V _t153 = GetIdx(_t152, 0D);
x_154 = _t153; }
{ V _t155 = GetIdx(_t152, 1D);
y_156 = _t155; }
{ V _t157 = GetIdx(_t152, 2D);
k_158 = _t157; }
}
g_160 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[2], _ln[2], ((V)(JsStrBuf.Begin().S("translate(").V(x_154).S(" ").V(y_156).S(") scale(").V(k_158).S(")").End())), ((V)(0.92))), sv_130);
InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "forEach", ref _mc175[0], Fn((V _arrowThis174, int _argc161, V _a163, V _a164, V _a165, V _a166, V[] _rest162) => {
V a_169 = default;
V b2_171 = default;
V r_173 = default;
{ V _t167 = ListOf(_a163);
{ V _t168 = GetIdx(_t167, 0D);
a_169 = _t168; }
{ V _t170 = GetIdx(_t167, 1D);
b2_171 = _t170; }
{ V _t172 = GetIdx(_t167, 2D);
r_173 = _t172; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[3], _ln[3], a_169, b2_171, r_173, ((V)("#ffffff"))), g_160);
}, 1, "", true));
return default;
}, 1, "", true));
{
JsStrBuf d_177 = null;
d_177 = JsStrBuf.Local("M-160 150");
{
double x_178 = 0;
x_178 = (-160D);
while (true) {
if (!(Le(((V)(x_178)), Add(W_44, ((V)(160D)))))) break;
d_177.S("Q").N((x_178 + 7D)).S(" ").N((122D - (((x_178 * 37D) + 999D) % 21D))).S(" ").N((x_178 + 14D)).S(" ").N((134D - (((x_178 * 53D) + 999D) % 11D)));
x_178 = (x_178 + 14D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[4], _ln[4], ((V)(string.Concat(d_177.Str, "V190H-160Z"))), ((V)("#8fbf9a")), ((V)(0.8))), far_134);
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[5], _ln[5], ((V)("M-40 128L-6 104L28 128V170H-40Z")), ((V)("#c9a596")), ((V)(0.8))), far_134);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[6], _ln[6], ((V)("M370 124L404 100L438 124V170H370Z")), ((V)("#c9a596")), ((V)(0.8))), far_134);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], ((V)("M600 126L640 98L680 126V170H600Z")), ((V)("#c9a596")), ((V)(0.8))), far_134);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[8], _ln[8], ((V)("M760 128L792 106L824 128V170H760Z")), ((V)("#c9a596")), ((V)(0.75))), far_134);
tree_135 = Fn((V _arrowThis192, int _argc180, V x_186, V z_187, V h_188, V r_189, V[] _rest181) => {
MC[] _mc211 = _mc;
Tup a_193 = default;
V k_194 = default;
V c1_190 = default;
V c2_191 = default;
c1_190 = (_argc180 > 4 ? _rest181[0] : V.Undef);
c2_191 = (_argc180 > 5 ? _rest181[1] : V.Undef);
a_193 = CallT(gp_132, V.Undef, x_186, z_187);
k_194 = a_193.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[9], _ln[9], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_193.Get(0)) - (0.12 * ToNum(k_194))))))).S(" ").V(Call(r2_21, V.Undef, a_193.Get(1))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_193.Get(0)) - (0.07 * ToNum(k_194))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_193.Get(1)) - (ToNum(h_188) * ToNum(k_194))))))).S("L").V(Call(r2_21, V.Undef, Add(a_193.Get(0), ((V)((0.07 * ToNum(k_194))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_193.Get(1)) - (ToNum(h_188) * ToNum(k_194))))))).S("L").V(Call(r2_21, V.Undef, Add(a_193.Get(0), ((V)((0.12 * ToNum(k_194))))))).S(" ").V(Call(r2_21, V.Undef, a_193.Get(1))).S("Z").End())), ((V)("#7a5034"))), sv_130);
InvokeC(Arr(Arr(((V)((-0.7))), ((V)(((-ToNum(h_188)) - 0.1))), ((V)((ToNum(r_189) * 0.8))), c1_190), Arr(((V)(0.65)), ((V)((-ToNum(h_188)))), ((V)((ToNum(r_189) * 0.85))), c1_190), Arr(((V)(0D)), ((V)(((-ToNum(h_188)) - 0.7))), r_189, c2_191), Arr(((V)((-0.35))), ((V)(((-ToNum(h_188)) - 1.1))), ((V)((ToNum(r_189) * 0.7))), c2_191), Arr(((V)(0.4)), ((V)(((-ToNum(h_188)) - 1D))), ((V)((ToNum(r_189) * 0.66))), c2_191), Arr(((V)(0.05)), ((V)(((-ToNum(h_188)) - 0.3))), ((V)((ToNum(r_189) * 0.8))), c2_191)), "forEach", ref _mc211[2], Fn((V _arrowThis210, int _argc195, V _a197, V _a198, V _a199, V _a200, V[] _rest196) => {
V dx_203 = default;
V dy_205 = default;
V rr_207 = default;
V c_209 = default;
{ V _t201 = ListOf(_a197);
{ V _t202 = GetIdx(_t201, 0D);
dx_203 = _t202; }
{ V _t204 = GetIdx(_t201, 1D);
dy_205 = _t204; }
{ V _t206 = GetIdx(_t201, 2D);
rr_207 = _t206; }
{ V _t208 = GetIdx(_t201, 3D);
c_209 = _t208; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[10], _ln[10], Call(r2_21, V.Undef, Add(a_193.Get(0), ((V)((ToNum(dx_203) * ToNum(k_194)))))), Call(r2_21, V.Undef, Add(a_193.Get(1), ((V)((ToNum(dy_205) * ToNum(k_194)))))), Call(r2_21, V.Undef, ((V)((ToNum(rr_207) * ToNum(k_194))))), c_209), sv_130);
}, 1, "", true));
return default;
}, 6, "", true);
Call(tree_135, V.Undef, ((V)((-2.6))), ((V)((GZ_57 + 1.2))), ((V)(2.2)), ((V)(1D)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_135, V.Undef, ((V)(0.6)), ((V)((GZ_57 + 1.6))), ((V)(2.6)), ((V)(1.1)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_135, V.Undef, ((V)(3.4)), ((V)((GZ_57 + 1D))), ((V)(2D)), ((V)(0.95)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_135, V.Undef, ((V)((-4.8))), ((V)((GZ_57 + 1.4))), ((V)(2.4)), ((V)(1D)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_135, V.Undef, ((V)(5.6)), ((V)((GZ_57 + 1.4))), ((V)(2.3)), ((V)(1D)), ((V)("#4f9a3e")), ((V)("#62ad52")));
Call(tree_135, V.Undef, ((V)((-7.6))), ((V)((GZ_57 + 1.1))), ((V)(2.1)), ((V)(1D)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(tree_135, V.Undef, ((V)(8.2)), ((V)((GZ_57 + 1.2))), ((V)(2.4)), ((V)(1.05)), ((V)("#4c9140")), ((V)("#5aa84a")));
Call(quad_70, V.Undef, Arr(Arr(((V)((-12D))), ((V)(0D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)(0D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)(0D)), ((V)(GZ_57))), Arr(((V)((-12D))), ((V)(0D)), ((V)(GZ_57)))), Lit(ref _sh[11], _ln[11], ((V)("url(#ppLawn)"))), sv_130);
{
double i_212 = 0;
i_212 = (-12D);
while (true) {
if (!((i_212 <= 12D))) break;
double x0_214 = 0;
x0_214 = (i_212 * 0.8);
Call(quad_70, V.Undef, Arr(Arr(((V)(x0_214)), ((V)(0D)), ((V)((-0.8)))), Arr(((V)((x0_214 + 0.4))), ((V)(0D)), ((V)((-0.8)))), Arr(((V)((x0_214 + 0.4))), ((V)(0D)), ((V)(GZ_57))), Arr(((V)(x0_214)), ((V)(0D)), ((V)(GZ_57)))), Lit(ref _sh[12], _ln[12], ((V)("#ffffff")), ((V)(0.06))), sv_130);
i_212++;
}
}
Call(quad_70, V.Undef, Arr(Arr(((V)((-10D))), ((V)(0D)), ((V)(GZ_57))), Arr(((V)(10D)), ((V)(0D)), ((V)(GZ_57))), Arr(((V)(10D)), ((V)(1.45)), ((V)(GZ_57))), Arr(((V)((-10D))), ((V)(1.45)), ((V)(GZ_57)))), Lit(ref _sh[13], _ln[13], ((V)("url(#ppFence)"))), sv_130);
{
V g_215 = default;
g_215 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[14], _ln[14], ((V)("#8a5a30")), ((V)(0.9)), ((V)(0.7))), sv_130);
{
double x_216 = 0;
x_216 = (-10D);
while (true) {
if (!((x_216 <= 10D))) break;
Call(line_71, V.Undef, Arr(Arr(((V)(x_216)), ((V)(0D)), ((V)(GZ_57))), Arr(((V)(x_216)), ((V)(1.45)), ((V)(GZ_57)))), NewObj(0).V, g_215);
x_216 = (x_216 + 0.16);
}
}
}
InvokeC(Arr(((V)(0.25)), ((V)(1.2))), "forEach", ref _mc176[3], Fn((V _arrowThis225, int _argc218, V y_224, V _a221, V _a222, V _a223, V[] _rest219) => {
return Call(quad_70, V.Undef, Arr(Arr(((V)((-10D))), y_224, ((V)((GZ_57 - 0.02)))), Arr(((V)(10D)), y_224, ((V)((GZ_57 - 0.02)))), Arr(((V)(10D)), Add(y_224, ((V)(0.09))), ((V)((GZ_57 - 0.02)))), Arr(((V)((-10D))), Add(y_224, ((V)(0.09))), ((V)((GZ_57 - 0.02))))), Lit(ref _sh[15], _ln[15], ((V)("#9a6436"))), sv_130);
}, 1, "", true));
{
double x_226 = 0;
x_226 = (-9.8);
while (true) {
if (!((x_226 <= 10D))) break;
Call(quad_70, V.Undef, Arr(Arr(((V)((x_226 - 0.05))), ((V)(0D)), ((V)((GZ_57 - 0.03)))), Arr(((V)((x_226 + 0.05))), ((V)(0D)), ((V)((GZ_57 - 0.03)))), Arr(((V)((x_226 + 0.05))), ((V)(1.52)), ((V)((GZ_57 - 0.03)))), Arr(((V)((x_226 - 0.05))), ((V)(1.52)), ((V)((GZ_57 - 0.03))))), Lit(ref _sh[16], _ln[16], ((V)("#8a5a30"))), sv_130);
x_226 = (x_226 + 1.8);
}
}
Call(quad_70, V.Undef, Arr(Arr(((V)((-10D))), ((V)(0D)), ((V)((GZ_57 - 0.02)))), Arr(((V)(10D)), ((V)(0D)), ((V)((GZ_57 - 0.02)))), Arr(((V)(10D)), ((V)(0D)), ((V)((GZ_57 - 0.5)))), Arr(((V)((-10D))), ((V)(0D)), ((V)((GZ_57 - 0.5))))), Lit(ref _sh[17], _ln[17], ((V)("#7a5a3a"))), sv_130);
{
double sd_228 = 0;
V rnd_229 = default;
sd_228 = 5D;
rnd_229 = Fn((V _arrowThis236, int _argc230, V _a232, V _a233, V _a234, V _a235, V[] _rest231) => {
return ((V)(((sd_228 = (((sd_228 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_237 = 0;
i_237 = 0D;
while (true) {
if (!((i_237 < 110D))) break;
double x_239 = 0;
double z_240 = 0;
Tup a_241 = default;
V k_242 = default;
double h_243 = 0;
x_239 = ((-9.6) + (ToNum(Call(rnd_229, V.Undef)) * 19.2));
z_240 = ((GZ_57 - 0.08) - (ToNum(Call(rnd_229, V.Undef)) * 0.36));
a_241 = CallT(gp_132, V.Undef, ((V)(x_239)), ((V)(z_240)));
k_242 = a_241.Get(2);
h_243 = ((0.18 + (ToNum(Call(rnd_229, V.Undef)) * 0.22)) * ToNum(k_242));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[18], _ln[18], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_241.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_241.Get(1))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.03) * ToNum(k_242)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-h_243) * 0.6))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.01 * ToNum(k_242)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-h_243))))).End())), ((V)("#3f8a34")), ((V)(1.2)), ((V)("none"))), sv_130);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[19], _ln[19], Call(r2_21, V.Undef, Add(a_241.Get(0), ((V)((0.01 * ToNum(k_242)))))), Call(r2_21, V.Undef, ((V)((ToNum(a_241.Get(1)) - h_243)))), Call(r2_21, V.Undef, ((V)(((0.05 * ToNum(k_242)) + 0.6)))), GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#c9a0ff")), ((V)("#ff9a4a"))), (i_237 % 5D))), sv_130);
i_237++;
}
}
}
{
Tup a_244 = default;
V k_245 = default;
V X_246 = default;
V Y_247 = default;
a_244 = CallT(gp_132, V.Undef, ((V)((-3.4))), ((V)((GZ_57 - 0.9))));
k_245 = a_244.Get(2);
X_246 = Fn((V _arrowThis255, int _argc248, V v_254, V _a251, V _a252, V _a253, V[] _rest249) => {
return Call(r2_21, V.Undef, Add(a_244.Get(0), ((V)((ToNum(v_254) * ToNum(k_245))))));
}, 1, "", true);
Y_247 = Fn((V _arrowThis263, int _argc256, V v_262, V _a259, V _a260, V _a261, V[] _rest257) => {
return Call(r2_21, V.Undef, ((V)((ToNum(a_244.Get(1)) - (ToNum(v_262) * ToNum(k_245))))));
}, 1, "", true);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[20], _ln[20], ((V)(JsStrBuf.Begin().S("M").V(Call(X_246, V.Undef, ((V)((-0.8))))).S(" ").V(Call(Y_247, V.Undef, ((V)(0D)))).S("V").V(Call(Y_247, V.Undef, ((V)(1.7)))).S("H").V(Call(X_246, V.Undef, ((V)(0.8)))).S("V").V(Call(Y_247, V.Undef, ((V)(0D)))).S("Z").End())), ((V)("#b9d0e6"))), sv_130);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[21], _ln[21], ((V)(JsStrBuf.Begin().S("M").V(Call(X_246, V.Undef, ((V)((-0.95))))).S(" ").V(Call(Y_247, V.Undef, ((V)(1.65)))).S("L").V(Call(X_246, V.Undef, ((V)(0D)))).S(" ").V(Call(Y_247, V.Undef, ((V)(2.35)))).S("L").V(Call(X_246, V.Undef, ((V)(0.95)))).S(" ").V(Call(Y_247, V.Undef, ((V)(1.65)))).S("Z").End())), ((V)("#b8604a"))), sv_130);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[22], _ln[22], Call(X_246, V.Undef, ((V)((-0.32)))), Call(Y_247, V.Undef, ((V)(1.35))), Call(r2_21, V.Undef, ((V)((0.64 * ToNum(k_245))))), Call(r2_21, V.Undef, ((V)((1.35 * ToNum(k_245))))), ((V)("#8faecb")), ((V)("#ffffff")), ((V)(1.2))), sv_130);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[23], _ln[23], Call(X_246, V.Undef, ((V)(0.22))), Call(Y_247, V.Undef, ((V)(0.7))), ((V)(1.3)), ((V)("#e6c060"))), sv_130);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[24], _ln[24], Call(X_246, V.Undef, ((V)((-0.68)))), Call(Y_247, V.Undef, ((V)(1.35))), Call(r2_21, V.Undef, ((V)((0.26 * ToNum(k_245))))), Call(r2_21, V.Undef, ((V)((0.3 * ToNum(k_245))))), ((V)("#3f6a88")), ((V)("#ffffff")), ((V)(1D))), sv_130);
}
{
Tup a_264 = default;
V k_265 = default;
a_264 = CallT(gp_132, V.Undef, ((V)((-1.9))), ((V)((GZ_57 - 0.7))));
k_265 = a_264.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[25], _ln[25], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_264.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_264.Get(1))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_264.Get(1)) - (1.7 * ToNum(k_265))))))).End())), ((V)("#7a5034")), Call(r2_21, V.Undef, ((V)((0.06 * ToNum(k_265)))))), sv_130);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[26], _ln[26], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_264.Get(0)) - (0.2 * ToNum(k_265))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_264.Get(1)) - (1.6 * ToNum(k_265))))))).S("H").V(Call(r2_21, V.Undef, Add(a_264.Get(0), ((V)((0.2 * ToNum(k_265))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_264.Get(1)) - (1.95 * ToNum(k_265))))))).S("L").V(Call(r2_21, V.Undef, a_264.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_264.Get(1)) - (2.15 * ToNum(k_265))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_264.Get(0)) - (0.2 * ToNum(k_265))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_264.Get(1)) - (1.95 * ToNum(k_265))))))).S("Z").End())), ((V)("#e8956a"))), sv_130);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[27], _ln[27], Call(r2_21, V.Undef, a_264.Get(0)), Call(r2_21, V.Undef, ((V)((ToNum(a_264.Get(1)) - (1.82 * ToNum(k_265)))))), Call(r2_21, V.Undef, ((V)((0.05 * ToNum(k_265))))), ((V)("#3a2a20"))), sv_130);
}
{
Tup a_266 = default;
V k_267 = default;
a_266 = CallT(gp_132, V.Undef, ((V)(2.6)), ((V)((GZ_57 - 1D))));
k_267 = a_266.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[28], _ln[28], Call(r2_21, V.Undef, ((V)((ToNum(a_266.Get(0)) - (0.3 * ToNum(k_267)))))), Call(r2_21, V.Undef, a_266.Get(1)), Call(r2_21, V.Undef, ((V)((1D * ToNum(k_267))))), Call(r2_21, V.Undef, ((V)((0.2 * ToNum(k_267))))), ((V)("#2a4a20")), ((V)(0.22))), sv_130);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[29], _ln[29], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_266.Get(0)) - (0.14 * ToNum(k_267))))))).S(" ").V(Call(r2_21, V.Undef, a_266.Get(1))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_266.Get(0)) - (0.08 * ToNum(k_267))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_266.Get(1)) - (2.2 * ToNum(k_267))))))).S("L").V(Call(r2_21, V.Undef, Add(a_266.Get(0), ((V)((0.08 * ToNum(k_267))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_266.Get(1)) - (2.2 * ToNum(k_267))))))).S("L").V(Call(r2_21, V.Undef, Add(a_266.Get(0), ((V)((0.14 * ToNum(k_267))))))).S(" ").V(Call(r2_21, V.Undef, a_266.Get(1))).S("Z").End())), ((V)("#7a5034"))), sv_130);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_266.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_266.Get(1)) - (1.9 * ToNum(k_267))))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(a_266.Get(0)) - (0.9 * ToNum(k_267))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_266.Get(1)) - (2D * ToNum(k_267))))))).End())), ((V)("#7a5034")), Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_267)))))), sv_130);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[31], _ln[31], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_266.Get(0)) - (0.7 * ToNum(k_267))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_266.Get(1)) - (1.98 * ToNum(k_267))))))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_266.Get(1)) - (0.75 * ToNum(k_267))))))).End())), ((V)("#5a5a5a")), ((V)(1D))), sv_130);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[32], _ln[32], Call(r2_21, V.Undef, ((V)((ToNum(a_266.Get(0)) - (0.7 * ToNum(k_267)))))), Call(r2_21, V.Undef, ((V)((ToNum(a_266.Get(1)) - (0.6 * ToNum(k_267)))))), Call(r2_21, V.Undef, ((V)((0.22 * ToNum(k_267))))), Call(r2_21, V.Undef, ((V)((0.16 * ToNum(k_267))))), ((V)("none")), ((V)("#2a2a32")), Call(r2_21, V.Undef, ((V)((0.08 * ToNum(k_267)))))), sv_130);
InvokeC(Arr(Arr(((V)((-0.6))), ((V)((-2.5))), ((V)(0.8)), ((V)("#4f9a3e"))), Arr(((V)(0.55)), ((V)((-2.4))), ((V)(0.75)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-3D))), ((V)(0.9)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.5))), ((V)(0.6)), ((V)("#66b456"))), Arr(((V)(0.4)), ((V)((-3.4))), ((V)(0.55)), ((V)("#66b456")))), "forEach", ref _mc176[4], Fn((V _arrowThis283, int _argc268, V _a270, V _a271, V _a272, V _a273, V[] _rest269) => {
V dx_276 = default;
V dy_278 = default;
V r_280 = default;
V c_282 = default;
{ V _t274 = ListOf(_a270);
{ V _t275 = GetIdx(_t274, 0D);
dx_276 = _t275; }
{ V _t277 = GetIdx(_t274, 1D);
dy_278 = _t277; }
{ V _t279 = GetIdx(_t274, 2D);
r_280 = _t279; }
{ V _t281 = GetIdx(_t274, 3D);
c_282 = _t281; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[33], _ln[33], Call(r2_21, V.Undef, Add(a_266.Get(0), ((V)((ToNum(dx_276) * ToNum(k_267)))))), Call(r2_21, V.Undef, Add(a_266.Get(1), ((V)((ToNum(dy_278) * ToNum(k_267)))))), Call(r2_21, V.Undef, ((V)((ToNum(r_280) * ToNum(k_267))))), c_282), sv_130);
}, 1, "", true));
}
{
double sd_284 = 0;
V rnd_285 = default;
sd_284 = 9D;
rnd_285 = Fn((V _arrowThis292, int _argc286, V _a288, V _a289, V _a290, V _a291, V[] _rest287) => {
return ((V)(((sd_284 = (((sd_284 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_293 = 0;
i_293 = 0D;
while (true) {
if (!((i_293 < 150D))) break;
double x_295 = 0;
double z_296 = 0;
Tup a_297 = default;
double k_298 = 0;
x_295 = ((-6.5) + (ToNum(Call(rnd_285, V.Undef)) * 13D));
z_296 = ((-0.6) + (ToNum(Call(rnd_285, V.Undef)) * (GZ_57 - 1D)));
a_297 = CallT(gp_132, V.Undef, ((V)(x_295)), ((V)(z_296)));
k_298 = (ToNum(a_297.Get(2)) / 100D);
if ((((System.Math.Abs(x_295) < 1.45) && (z_296 > (-0.05))) && (z_296 < 3.75))) {
goto _cont294;
}
if (NumTruthy((i_293 % 6D))) {
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[34], _ln[34], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_297.Get(0)) - (3D * k_298)))))).S(" ").V(Call(r2_21, V.Undef, a_297.Get(1))).S("q").V(Call(r2_21, V.Undef, ((V)(k_298)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-6D) * k_298))))).S(" ").V(Call(r2_21, V.Undef, ((V)((2D * k_298))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-8D) * k_298))))).S("q").V(Call(r2_21, V.Undef, ((V)((0.5 * k_298))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_298))))).S(" ").V(Call(r2_21, V.Undef, ((V)((1.6 * k_298))))).S(" ").V(Call(r2_21, V.Undef, ((V)((8D * k_298))))).S("q").V(Call(r2_21, V.Undef, ((V)(k_298)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-5D) * k_298))))).S(" ").V(Call(r2_21, V.Undef, ((V)((3D * k_298))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-7D) * k_298))))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.6) * k_298))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_298))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.4 * k_298))))).S(" ").V(Call(r2_21, V.Undef, ((V)((7D * k_298))))).S("Z").End())), ((V)("#3f8a34")), ((V)(0.6))), sv_130);
} else {
{
double j_299 = 0;
j_299 = 0D;
while (true) {
if (!((j_299 < 5D))) break;
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[35], _ln[35], Call(r2_21, V.Undef, Add(a_297.Get(0), ((V)(((FdLibm.Cos((j_299 * 1.2566)) * 2.4) * k_298))))), Call(r2_21, V.Undef, Add(a_297.Get(1), ((V)(((FdLibm.Sin((j_299 * 1.2566)) * 1.4) * k_298))))), Call(r2_21, V.Undef, ((V)((1.8 * k_298)))), ((V)("#ffffff"))), sv_130);
j_299++;
}
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[36], _ln[36], Call(r2_21, V.Undef, a_297.Get(0)), Call(r2_21, V.Undef, a_297.Get(1)), Call(r2_21, V.Undef, ((V)((1.2 * k_298)))), ((V)("#ffc93a"))), sv_130);
}
_cont294: ;
i_293++;
}
}
}
Call(quad_70, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0.001)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0.001)), ((V)(3.75)))), Lit(ref _sh[37], _ln[37], ((V)("url(#ppStone)"))), sv_130);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[38], _ln[38], ((V)((-160D))), ((V)(150D)), Add(W_44, ((V)(320D))), ((V)((ToNum(H_45) - 150D))), ((V)("#ffffff")), ((V)("url(#ppGrain)")), ((V)("url(#ppPatioC)")), ((V)(0.8))), sv_130);
{
V cp_301 = default;
cp_301 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[39], _ln[39], ((V)("ppPatioC"))), InvokeC(sv_130, "querySelector", ref _mc176[5], ((V)("defs"))));
Call(quad_70, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)((-0.05)))), Arr(((V)(1.45)), ((V)(0D)), ((V)(3.75))), Arr(((V)((-1.45))), ((V)(0D)), ((V)(3.75)))), NewObj(0).V, cp_301);
}
{
V g_302 = default;
g_302 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[40], _ln[40], ((V)("#9c917f")), ((V)(1.1)), ((V)(0.85))), sv_130);
{
double z_303 = 0;
double r_304 = 0;
z_303 = (-0.05);
r_304 = 0D;
while (true) {
if (!((z_303 < 3.75))) break;
Call(line_71, V.Undef, Arr(Arr(((V)((-1.45))), ((V)(0.002)), ((V)(z_303))), Arr(((V)(1.45)), ((V)(0.002)), ((V)(z_303)))), NewObj(0).V, g_302);
{
double x_306 = 0;
x_306 = ((-1.45) + (NumTruthy((r_304 % 2D)) ? 0.3 : 0D));
while (true) {
if (!((x_306 < 1.45))) break;
Call(line_71, V.Undef, Arr(Arr(((V)(x_306)), ((V)(0.002)), ((V)(z_303))), Arr(((V)(x_306)), ((V)(0.002)), ((V)(Min(3.75, (z_303 + 0.42)))))), NewObj(0).V, g_302);
x_306 = (x_306 + 0.6);
}
}
z_303 = (z_303 + 0.42);
r_304++;
}
}
}
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(0.5))), Arr(((V)(0.9)), ((V)(2.9))), Arr(((V)((-0.3))), ((V)(3.4))), Arr(((V)(1.25)), ((V)(1.2)))), "forEach", ref _mc176[6], Fn((V _arrowThis319, int _argc308, V _a310, V _a311, V _a312, V _a313, V[] _rest309) => {
Tup a_320 = default;
V k_321 = default;
V x_316 = default;
V z_318 = default;
{ V _t314 = ListOf(_a310);
{ V _t315 = GetIdx(_t314, 0D);
x_316 = _t315; }
{ V _t317 = GetIdx(_t314, 1D);
z_318 = _t317; }
}
a_320 = CallT(gp_132, V.Undef, x_316, z_318);
k_321 = a_320.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[41], _ln[41], Call(r2_21, V.Undef, a_320.Get(0)), Call(r2_21, V.Undef, a_320.Get(1)), Call(r2_21, V.Undef, ((V)((0.12 * ToNum(k_321))))), Call(r2_21, V.Undef, ((V)((0.03 * ToNum(k_321))))), ((V)("#6f9a4a")), ((V)(0.5))), sv_130);
return default;
}, 1, "", true));
Call(quad_70, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.1)))), Arr(((V)(1.5)), ((V)(0.003)), ((V)((-0.02)))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)((-0.02))))), Lit(ref _sh[42], _ln[42], ((V)("#a89e8c"))), sv_130);
Call(quad_70, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.72))), Arr(((V)(1.5)), ((V)(0.003)), ((V)(3.8))), Arr(((V)((-1.5))), ((V)(0.003)), ((V)(3.8)))), Lit(ref _sh[43], _ln[43], ((V)("#a89e8c"))), sv_130);
Call(quad_70, V.Undef, Arr(Arr(((V)(((-TW_48) + 0D))), ((V)(0.004)), ((V)((Z0_49 + 0.35)))), Arr(((V)((TW_48 + 0.25))), ((V)(0.004)), ((V)((Z0_49 + 0.35)))), Arr(((V)((TW_48 + 0.45))), ((V)(0.004)), ((V)((Z1_50 - 0.1)))), Arr(((V)(((-TW_48) + 0.2))), ((V)(0.004)), ((V)((Z1_50 - 0.1))))), Lit(ref _sh[44], _ln[44], ((V)("#2a2018")), ((V)(0.22))), sv_130);
InvokeC(Arr(Arr(((V)((-1.3))), ((V)(3.55))), Arr(((V)(1.3)), ((V)(3.55)))), "forEach", ref _mc176[9], Fn((V _arrowThis333, int _argc322, V _a324, V _a325, V _a326, V _a327, V[] _rest323) => {
MC[] _mc351 = _mc;
Tup a_334 = default;
V k_335 = default;
V x_330 = default;
V z_332 = default;
{ V _t328 = ListOf(_a324);
{ V _t329 = GetIdx(_t328, 0D);
x_330 = _t329; }
{ V _t331 = GetIdx(_t328, 1D);
z_332 = _t331; }
}
a_334 = CallT(gp_132, V.Undef, x_330, z_332);
k_335 = a_334.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[45], _ln[45], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_334.Get(0)) - (0.17 * ToNum(k_335))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_334.Get(1)) - (0.36 * ToNum(k_335))))))).S("H").V(Call(r2_21, V.Undef, Add(a_334.Get(0), ((V)((0.17 * ToNum(k_335))))))).S("L").V(Call(r2_21, V.Undef, Add(a_334.Get(0), ((V)((0.13 * ToNum(k_335))))))).S(" ").V(Call(r2_21, V.Undef, a_334.Get(1))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(a_334.Get(0)) - (0.13 * ToNum(k_335))))))).S("Z").End())), ((V)("#c96a44"))), sv_130);
InvokeC(Arr(Arr(((V)((-0.12))), ((V)((-0.5))), ((V)(0.14))), Arr(((V)(0.1)), ((V)((-0.54))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.66))), ((V)(0.15))), Arr(((V)((-0.04))), ((V)((-0.4))), ((V)(0.12)))), "forEach", ref _mc351[7], Fn((V _arrowThis350, int _argc336, V _a338, V i_342, V _a340, V _a341, V[] _rest337) => {
V dx_345 = default;
V dy_347 = default;
V r_349 = default;
{ V _t343 = ListOf(_a338);
{ V _t344 = GetIdx(_t343, 0D);
dx_345 = _t344; }
{ V _t346 = GetIdx(_t343, 1D);
dy_347 = _t346; }
{ V _t348 = GetIdx(_t343, 2D);
r_349 = _t348; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[46], _ln[46], Call(r2_21, V.Undef, Add(a_334.Get(0), ((V)((ToNum(dx_345) * ToNum(k_335)))))), Call(r2_21, V.Undef, Add(a_334.Get(1), ((V)((ToNum(dy_347) * ToNum(k_335)))))), Call(r2_21, V.Undef, ((V)((ToNum(r_349) * ToNum(k_335))))), ((V)((NumTruthy((ToNum(i_342) % 2D)) ? "#4f9a3e" : "#5aa84a")))), sv_130);
}, 2, "", true));
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.58)))), Arr(((V)(0.09)), ((V)((-0.62)))), Arr(((V)(0.02)), ((V)((-0.46))))), "forEach", ref _mc351[8], Fn((V _arrowThis364, int _argc352, V _a354, V i_358, V _a356, V _a357, V[] _rest353) => {
V dx_361 = default;
V dy_363 = default;
{ V _t359 = ListOf(_a354);
{ V _t360 = GetIdx(_t359, 0D);
dx_361 = _t360; }
{ V _t362 = GetIdx(_t359, 1D);
dy_363 = _t362; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[47], _ln[47], Call(r2_21, V.Undef, Add(a_334.Get(0), ((V)((ToNum(dx_361) * ToNum(k_335)))))), Call(r2_21, V.Undef, Add(a_334.Get(1), ((V)((ToNum(dy_363) * ToNum(k_335)))))), Call(r2_21, V.Undef, ((V)(((0.04 * ToNum(k_335)) + 0.4)))), GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_358)), sv_130);
}, 2, "", true));
return default;
}, 1, "", true));
{
Tup a_365 = default;
V k_366 = default;
a_365 = CallT(gp_132, V.Undef, ((V)(1.75)), ((V)(2.4)));
k_366 = a_365.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[48], _ln[48], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(0)) - (0.13 * ToNum(k_366))))))).S(" ").V(Call(r2_21, V.Undef, a_365.Get(1))).S("V").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(1)) - (0.22 * ToNum(k_366))))))).S("H").V(Call(r2_21, V.Undef, Add(a_365.Get(0), ((V)((0.13 * ToNum(k_366))))))).S("V").V(Call(r2_21, V.Undef, a_365.Get(1))).S("Z").End())), ((V)("#4fa8e8")), ((V)("#2f78b8")), ((V)(0.8))), sv_130);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, Add(a_365.Get(0), ((V)((0.13 * ToNum(k_366))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(1)) - (0.18 * ToNum(k_366))))))).S("L").V(Call(r2_21, V.Undef, Add(a_365.Get(0), ((V)((0.3 * ToNum(k_366))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(1)) - (0.32 * ToNum(k_366))))))).End())), ((V)("#2f78b8")), Call(r2_21, V.Undef, ((V)((0.03 * ToNum(k_366)))))), sv_130);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[50], _ln[50], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(0)) - (0.08 * ToNum(k_366))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(1)) - (0.22 * ToNum(k_366))))))).S("Q").V(Call(r2_21, V.Undef, a_365.Get(0))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(1)) - (0.36 * ToNum(k_366))))))).S(" ").V(Call(r2_21, V.Undef, Add(a_365.Get(0), ((V)((0.08 * ToNum(k_366))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(a_365.Get(1)) - (0.22 * ToNum(k_366))))))).End())), ((V)("#2f78b8")), ((V)(1D)), ((V)("none"))), sv_130);
}
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[51], _ln[51], ((V)((-160D))), ((V)((-20D))), Add(W_44, ((V)(320D))), Add(H_45, ((V)(40D))), ((V)("url(#ppSun)"))), sv_130);
return default;
}, 1, "drawScene", false);
newBall_115 = Fn((V _self367, int _argc368, V who_374, V _a371, V _a372, V _a373, V[] _rest369) => {
MC[] _mc375 = _mc;
if (_self367.IsNullish) _self367 = GlobalV;
b_98 = Lit(ref _sh[52], _ln[52], (Truthy(who_374) ? ox_95 : ((V)((px_92 + 0.04)))), ((V)((TY_52 + 0.3))), ((V)((Truthy(who_374) ? (ZO_56 - 0.02) : (ZP_55 + 0.02)))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-1D))));
phase_104.Set("serve");
ph0_105 = tNow_106;
serve_102 = who_374;
if (!(Truthy(who_374))) {
InvokeC(ctx_41, "hint", ref _mc375[10], ((V)("Tap to serve \u00b7 slide to move")));
}
return default;
}, 1, "newBall", false);
send_116 = Fn((V _self376, int _argc377, V from_383, V lx_384, V lz_385, V _a382, V[] _rest378) => {
IC[] _ic388 = _ic;
double T_386 = 0;
double tn_387 = 0;
if (_self376.IsNullish) _self376 = GlobalV;
T_386 = (Max(0.34, (0.6 - (rally_100 * 0.012))) * (Truthy(from_383) ? 1.05 : 1D));
SetC(b_98, "vx", ((V)(((ToNum(lx_384) - ToNum(GetC(b_98, "x", ref _ic388[6]))) / T_386))), ref _ic388[7]);
SetC(b_98, "vz", ((V)(((ToNum(lz_385) - ToNum(GetC(b_98, "z", ref _ic388[8]))) / T_386))), ref _ic388[9]);
SetC(b_98, "vy", ((V)(((((TY_52 + BR_54) - ToNum(GetC(b_98, "y", ref _ic388[10]))) + (((0.5 * G_47) * T_386) * T_386)) / T_386))), ref _ic388[11]);
tn_387 = ((ZN_51 - ToNum(GetC(b_98, "z", ref _ic388[12]))) / ToNum(GetC(b_98, "vz", ref _ic388[13])));
if (((tn_387 > 0D) && (tn_387 < T_386))) {
double yn_389 = 0;
yn_389 = (ToNum(Add(GetC(b_98, "y", ref _ic388[14]), ((V)((ToNum(GetC(b_98, "vy", ref _ic388[15])) * tn_387))))) - (((0.5 * G_47) * tn_387) * tn_387));
if ((yn_389 < (((TY_52 + NH_53) + BR_54) + 0.03))) {
OpSetC(b_98, "vy", 0, ((V)((((((TY_52 + NH_53) + BR_54) + 0.05) - yn_389) / tn_387))), ref _ic388[16]);
}
}
SetC(b_98, "bounces", ((V)(0D)), ref _ic388[17]);
SetC(b_98, "side", from_383, ref _ic388[18]);
lastHit_109 = from_383;
return default;
}, 3, "send", false);
hitByMe_117 = Fn((V _self390, int _argc391, V _a393, V _a394, V _a395, V _a396, V[] _rest392) => {
MC[] _mc402 = _mc;
IC[] _ic401 = _ic;
double off_397 = 0;
V lx_398 = default;
double lz_399 = 0;
Tup s_400 = default;
if (_self390.IsNullish) _self390 = GlobalV;
off_397 = ((ToNum(GetC(b_98, "x", ref _ic401[19])) - px_92) / 0.11);
lx_398 = Call(cl_19, V.Undef, Add(Add(Add(GetC(b_98, "x", ref _ic401[20]), ((V)((off_397 * 0.35)))), ((V)((pv_94 * 0.18)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic401[21]), "random", ref _mc402[11])) - 0.5) * 0.06)))), ((V)(((-TW_48) + 0.06))), ((V)((TW_48 - 0.06))));
lz_399 = (2.25 + (ToNum(InvokeC(GV("Math", ref _ic401[22]), "random", ref _mc402[12])) * 0.5));
Call(send_116, V.Undef, ((V)(0D)), lx_398, ((V)(lz_399)));
rally_100++;
if (((ToNum(tNow_106) - ToNum(swingP_107)) > 250D)) {
swingP_107 = tNow_106;
}
InvokeC(SFX_23, "pop", ref _mc402[13]);
s_400 = CallT(P_46, V.Undef, GetC(b_98, "x", ref _ic401[23]), GetC(b_98, "y", ref _ic401[24]), GetC(b_98, "z", ref _ic401[25]));
Invoke(ctx_41, "burst", s_400.Get(0), s_400.Get(1), ((V)("spark")), ((V)(5D)), Lit(ref _sh[53], _ln[53], ((V)(70D)), ((V)(0.35))));
if (((rally_100 > 1D) && ((rally_100 % 5D) == 0D))) {
InvokeC(ctx_41, "toast", ref _mc402[14], ((V)(JsStrBuf.Begin().S("Rally ").N(rally_100).S("!").End())), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.3))), ((V)("#ffe36e")));
}
return default;
}, 0, "hitByMe", false);
hitByOpp_118 = Fn((V _self403, int _argc404, V _a406, V _a407, V _a408, V _a409, V[] _rest405) => {
MC[] _mc413 = _mc;
IC[] _ic412 = _ic;
double away_410 = 0;
double aim_411 = 0;
if (_self403.IsNullish) _self403 = GlobalV;
away_410 = ((System.Math.Abs(px_92) < 0.25) ? (LtN(InvokeC(GV("Math", ref _ic412[26]), "random", ref _mc413[15]), 0.5) ? (-1D) : 1D) : (-Sign(px_92)));
aim_411 = (LtN(InvokeC(GV("Math", ref _ic412[29]), "random", ref _mc413[18]), (ToNum(skill_110) * 0.6)) ? (away_410 * (0.3 + (ToNum(InvokeC(GV("Math", ref _ic412[27]), "random", ref _mc413[16])) * 0.25))) : ((ToNum(InvokeC(GV("Math", ref _ic412[28]), "random", ref _mc413[17])) - 0.5) * 0.7));
Call(send_116, V.Undef, ((V)(1D)), Call(cl_19, V.Undef, ((V)(aim_411)), ((V)(((-TW_48) + 0.08))), ((V)((TW_48 - 0.08)))), ((V)((0.8 + (ToNum(InvokeC(GV("Math", ref _ic412[30]), "random", ref _mc413[19])) * 0.55)))));
rally_100++;
if (((ToNum(tNow_106) - ToNum(swingO_108)) > 250D)) {
swingO_108 = tNow_106;
}
InvokeC(SFX_23, "tap", ref _mc413[20]);
return default;
}, 0, "hitByOpp", false);
point_119 = Fn((V _self414, int _argc415, V win_421, V why_422, V _a419, V _a420, V[] _rest416) => {
MC[] _mc424 = _mc;
if (_self414.IsNullish) _self414 = GlobalV;
if (string.Equals(phase_104.Str, "point")) {
return default;
}
phase_104.Set("point");
ph0_105 = tNow_106;
IncK(pts_99, ((V)((Truthy(win_421) ? 0D : 1D))), 1D, false);
best_101 = Max(best_101, rally_100);
Call(say_114, V.Undef);
if (Truthy(win_421)) {
Invoke(ctx_41, "add", ((V)(10D)), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.42))), (why_422 is var _t423 && Truthy(_t423) ? _t423 : ((V)("Point!"))), ((V)("#ffe36e")));
InvokeC(SFX_23, "score", ref _mc424[21]);
InvokeC(me_85, "play", ref _mc424[22], ((V)("happy")));
InvokeC(opp_84, "play", ref _mc424[23], ((V)("surprised")));
} else {
InvokeC(ctx_41, "toast", ref _mc424[24], (why_422 is var _t425 && Truthy(_t425) ? _t425 : ((V)(JsStrBuf.Begin().S("Point ").V(okName_83).End()))), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.42))), ((V)("#ffffff")));
InvokeC(SFX_23, "miss", ref _mc424[25]);
InvokeC(opp_84, "play", ref _mc424[26], ((V)("happy")));
}
rally_100 = 0D;
skill_110 = Call(cl_19, V.Undef, ((V)(((0.5 + ((ToNum(GetI(pts_99, 0)) - ToNum(GetI(pts_99, 1))) * 0.06)) + (ToNum(Add(GetI(pts_99, 0), GetI(pts_99, 1))) * 0.015)))), ((V)(0.4)), ((V)(0.85)));
return default;
}, 2, "point", false);
swingPose_120 = Fn((V _self426, int _argc427, V wind_433, V since_434, V q_435, V _a432, V[] _rest428) => {
V R_436 = default;
V Bk_437 = default;
V Ht_438 = default;
V mix_439 = default;
V p_440 = default;
if (_self426.IsNullish) _self426 = GlobalV;
R_436 = Lit(ref _sh[54], _ln[54], ((V)(92D)), ((V)(2D)), ((V)(0D)), ((V)(0D)), ((V)(0.2)), ((V)(0D)), ((V)(0.03)), ((V)(0D)), ((V)(10D)));
Bk_437 = Lit(ref _sh[55], _ln[55], ((V)(80D)), ((V)(7D)), ((V)(2D)), ((V)((-9D))), ((V)((-0.4))), ((V)(0D)), ((V)(0.06)), ((V)(14D)), ((V)(35D)));
Ht_438 = Lit(ref _sh[56], _ln[56], ((V)(96D)), ((V)((-2D))), ((V)((-1D))), ((V)(11D)), ((V)(0.9)), ((V)(0.6)), ((V)((-0.02))), ((V)((-18D))), ((V)((-5D))));
mix_439 = Fn((V _arrowThis450, int _argc441, V A_447, V B2_448, V u_449, V _a446, V[] _rest442) => {
V o_451 = default;
o_451 = NewObj(0).V;
{
foreach (V _k452 in ForInKeys(A_447)) {
V k_453 = default;
k_453 = _k452;
SetK(o_451, k_453, Call(lerp_20, V.Undef, GetK(A_447, k_453), GetK(B2_448, k_453), u_449));
}
}
return o_451;
return default;
}, 3, "", true);
p_440 = Call(mix_439, V.Undef, R_436, Bk_437, Call(SM_58, V.Undef, wind_433));
if ((GeN(since_434, 0D) && LtN(since_434, 560D))) {
if (LtN(since_434, 110D)) {
p_440 = Call(mix_439, V.Undef, p_440, Ht_438, ((V)(H454((ToNum(since_434) / 110D)))));
} else {
if (LtN(since_434, 260D)) {
p_440 = Ht_438;
} else {
p_440 = Call(mix_439, V.Undef, Ht_438, R_436, Call(SM_58, V.Undef, ((V)(((ToNum(since_434) - 260D) / 300D)))));
}
}
}
return p_440;
return default;
}, 3, "swingPose", false);
poseCreature_121 = Fn((V _self456, int _argc457, V c_463, V Q_464, V p_465, V run_466, V[] _rest458) => {
MC[] _mc474 = _mc;
IC[] _ic472 = _ic;
V E_471 = default;
V dt_467 = default;
V spin_468 = default;
V yaw0_469 = default;
V extra_470 = default;
if (_self456.IsNullish) _self456 = GlobalV;
dt_467 = (_argc457 > 4 ? _rest458[0] : V.Undef);
spin_468 = (_argc457 > 5 ? _rest458[1] : V.Undef);
yaw0_469 = (_argc457 > 6 ? _rest458[2] : V.Undef);
extra_470 = (_argc457 > 7 ? _rest458[3] : V.Undef);
E_471 = Object_assign(Lit(ref _sh[57], _ln[57], GetC(p_465, "lean", ref _ic472[31]), GetC(p_465, "lift", ref _ic472[32]), GetC(p_465, "sq", ref _ic472[33])), (extra_470 is var _t473 && Truthy(_t473) ? _t473 : NewObj(0).V));
SetK(E_471, GetC(Q_464, "arm", ref _ic472[35]), GetC(p_465, "a", ref _ic472[34]));
SetK(E_471, ((V)((GtN(GetC(Q_464, "side", ref _ic472[39]), 0D) ? "hLx" : "hRx"))), (GtN(GetC(Q_464, "side", ref _ic472[38]), 0D) ? GetC(p_465, "hx", ref _ic472[36]) : ((V)((-ToNum(GetC(p_465, "hx", ref _ic472[37])))))));
SetK(E_471, ((V)((GtN(GetC(Q_464, "side", ref _ic472[41]), 0D) ? "hLy" : "hRy"))), GetC(p_465, "hy", ref _ic472[40]));
SetK(E_471, ((V)((GtN(GetC(Q_464, "side", ref _ic472[43]), 0D) ? "hLz" : "hRz"))), GetC(p_465, "hz", ref _ic472[42]));
InvokeC(c_463, "pose", ref _mc474[27], E_471);
SetC(GetC(Q_464, "ws", ref _ic472[44]), "run", ((V)((GtN(run_466, 0.55) ? 1D : 0D))), ref _ic472[45]);
if (Truthy((GetC(GV("window", ref _ic472[46]), "HouseWalk", ref _ic472[47]) is var _t475 && !Truthy(_t475) ? _t475 : (GtN(run_466, 0.02) ? V.True : V.False)))) {
try {
Invoke(GetC(GV("window", ref _ic472[51]), "HouseWalk", ref _ic472[52]), "step", GetC(c_463, "key", ref _ic472[48]), GetC(Q_464, "ws", ref _ic472[49]), GetC(c_463, "E", ref _ic472[50]), ((V)(Min(1D, (ToNum(run_466) * 1.3)))), dt_467, ((V)((0.7 + (ToNum(run_466) * 1.6)))), spin_468);
} catch (System.Exception _ex476) {
V e_477 = default;
e_477 = Caught(_ex476);

}
}
InvokeC(c_463, "yaw", ref _mc474[28], Add(yaw0_469, ((V)((ToNum(GetC(p_465, "yaw", ref _ic472[53])) * ToNum(GetC(Q_464, "side", ref _ic472[54])))))));
SetC(Q_464, "rot", ((V)(((GtN(GetC(Q_464, "side", ref _ic472[55]), 0D) ? (-25D) : 20D) + (ToNum(GetC(p_465, "rot", ref _ic472[56])) * ToNum(GetC(Q_464, "side", ref _ic472[57])))))), ref _ic472[58]);
return default;
}, 8, "poseCreature", false);
{ V _t478 = ctx_41;
if (_t478.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t478));
{ V _t479 = Get(_t478, "bg");
bg_42 = _t479; }
{ V _t480 = Get(_t478, "fg");
fg_43 = _t480; }
{ V _t481 = Get(_t478, "W");
W_44 = _t481; }
{ V _t482 = Get(_t478, "H");
H_45 = _t482; } }
P_46 = InvokeC(YG_16, "cam", ref _mc483[29], ((V)(2D)), ((V)(2.32)), ((V)(14D)), ((V)(262D)));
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
SM_58 = GetC(YG_16, "SM", ref _ic484[59]);
eo_59 = Fn((V _arrowThis491, int _argc485, V u_455, V _a488, V _a489, V _a490, V[] _rest486) => {
return ((V)((1D - ((1D - ToNum(u_455)) * (1D - ToNum(u_455))))));
}, 1, "", true);
stage_60 = GetC(GetC(ctx_41, "crl", ref _ic484[60]), "parentNode", ref _ic484[61]);
PAN0_61 = 0D;
PANK_62 = 0D;
KP_63 = CallT(P_46, V.Undef, ((V)(0D)), ((V)(TY_52)), ((V)(ZP_55))).Get(2);
PXM_64 = (TW_48 + 0.04);
fingerToPx_65 = Fn((V _arrowThis499, int _argc492, V x_498, V _a495, V _a496, V _a497, V[] _rest493) => {
return Call(cl_19, V.Undef, ((V)((((ToNum(x_498) - (ToNum(W_44) / 2D)) - PAN0_61) / (ToNum(KP_63) - PANK_62)))), ((V)((-PXM_64))), ((V)(PXM_64)));
}, 1, "", true);
svgL_66 = Fn((V _arrowThis506, int _argc500, V _a502, V _a503, V _a504, V _a505, V[] _rest501) => {
MC[] _mc509 = _mc;
IC[] _ic508 = _ic;
V e_507 = default;
e_507 = InvokeC(GV("document", ref _ic508[62]), "createElementNS", ref _mc509[30], ((V)("http://www.w3.org/2000/svg")), ((V)("svg")));
InvokeC(e_507, "setAttribute", ref _mc509[31], ((V)("viewBox")), ((V)(JsStrBuf.Begin().S("0 0 ").V(W_44).S(" ").V(H_45).End())));
InvokeC(e_507, "setAttribute", ref _mc509[32], ((V)("class")), ((V)("yg-layer")));
InvokeC(e_507, "setAttribute", ref _mc509[33], ((V)("preserveAspectRatio")), ((V)("none")));
SetC(GetC(e_507, "style", ref _ic508[63]), "overflow", ((V)("visible")), ref _ic508[64]);
return e_507;
return default;
}, 0, "", true);
scene_67 = Call(svgL_66, V.Undef);
InvokeC(stage_60, "insertBefore", ref _mc483[34], scene_67, bg_42);
oppL_68 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[58], _ln[58], ((V)("yg-layer yg-crl"))));
tbl_69 = Call(svgL_66, V.Undef);
InvokeC(stage_60, "insertBefore", ref _mc483[35], oppL_68, GetC(ctx_41, "crl", ref _ic484[65]));
InvokeC(stage_60, "insertBefore", ref _mc483[36], tbl_69, GetC(ctx_41, "crl", ref _ic484[66]));
quad_70 = Fn((V _arrowThis519, int _argc510, V pts_516, V a_517, V p_518, V _a515, V[] _rest511) => {
MC[] _mc529 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[59], _ln[59], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_516, "map", ref _mc529[37], Fn((V _arrowThis527, int _argc520, V q_526, V _a523, V _a524, V _a525, V[] _rest521) => {
Tup s_528 = default;
s_528 = CallT(P_46, V.Undef, GetI(q_526, 0), GetI(q_526, 1), GetI(q_526, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_528.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_528.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc529[38], ((V)("L")))).S("Z").End()))), a_517), p_518);
}, 3, "", true);
line_71 = Fn((V _arrowThis539, int _argc530, V pts_536, V a_537, V p_538, V _a535, V[] _rest531) => {
MC[] _mc549 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[60], _ln[60], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_536, "map", ref _mc549[39], Fn((V _arrowThis547, int _argc540, V q_546, V _a543, V _a544, V _a545, V[] _rest541) => {
Tup s_548 = default;
s_548 = CallT(P_46, V.Undef, GetI(q_546, 0), GetI(q_546, 1), GetI(q_546, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_548.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_548.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc549[40], ((V)("L")))).End())), ((V)("none"))), a_537), p_538);
}, 3, "", true);
Call(drawScene_72, V.Undef, scene_67);
{
V g0_550 = default;
V ln_551 = default;
g0_550 = Call(P_46, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(((Z0_49 + Z1_50) / 2D))));
InvokeC(Arr(Arr(((V)(((-TW_48) + 0.08))), ((V)((Z1_50 - 0.15)))), Arr(((V)((TW_48 - 0.08))), ((V)((Z1_50 - 0.15))))), "forEach", ref _mc483[41], Fn((V _arrowThis563, int _argc552, V _a554, V _a555, V _a556, V _a557, V[] _rest553) => {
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
a_564 = CallT(P_46, V.Undef, x_560, ((V)(0.05)), z_562);
b2_565 = CallT(P_46, V.Undef, x_560, ((V)((TY_52 - 0.03))), z_562);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[61], _ln[61], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, a_564.Get(0))).S(" ").V(Call(r2_21, V.Undef, a_564.Get(1))).S("L").V(Call(r2_21, V.Undef, b2_565.Get(0))).S(" ").V(Call(r2_21, V.Undef, b2_565.Get(1))).End())), ((V)("#2a2a34")), Call(r2_21, V.Undef, ((V)((0.045 * ToNum(a_564.Get(2)))))), ((V)("round"))), tbl_69);
w_566 = CallT(P_46, V.Undef, x_560, ((V)(0.03)), z_562);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[62], _ln[62], Call(r2_21, V.Undef, w_566.Get(0)), Call(r2_21, V.Undef, w_566.Get(1)), Call(r2_21, V.Undef, ((V)((0.04 * ToNum(w_566.Get(2)))))), ((V)("#1a1a22"))), tbl_69);
return default;
}, 1, "", true));
Call(line_71, V.Undef, Arr(Arr(((V)(((-TW_48) + 0.08))), ((V)(0.3)), ((V)((Z1_50 - 0.15)))), Arr(((V)((TW_48 - 0.08))), ((V)(0.3)), ((V)((Z1_50 - 0.15))))), Lit(ref _sh[63], _ln[63], ((V)("#2a2a34")), ((V)(2D))), tbl_69);
Call(quad_70, V.Undef, Arr(Arr(((V)((-TW_48))), ((V)((TY_52 - 0.045))), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)((TY_52 - 0.045))), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z0_49))), Arr(((V)((-TW_48))), ((V)(TY_52)), ((V)(Z0_49)))), Lit(ref _sh[64], _ln[64], ((V)("#1d4a86"))), tbl_69);
Call(quad_70, V.Undef, Arr(Arr(((V)(TW_48)), ((V)((TY_52 - 0.045))), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)((TY_52 - 0.045))), ((V)(Z1_50))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z1_50))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z0_49)))), Lit(ref _sh[65], _ln[65], ((V)("#1a4278"))), tbl_69);
Call(quad_70, V.Undef, Arr(Arr(((V)((-TW_48))), ((V)(TY_52)), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z0_49))), Arr(((V)(TW_48)), ((V)(TY_52)), ((V)(Z1_50))), Arr(((V)((-TW_48))), ((V)(TY_52)), ((V)(Z1_50)))), Lit(ref _sh[66], _ln[66], ((V)("#2d6cc0"))), tbl_69);
ln_551 = Fn((V _arrowThis576, int _argc567, V a_573, V b2_574, V w_575, V _a572, V[] _rest568) => {
Tup p_577 = default;
Tup q_578 = default;
p_577 = CallT(P_46, V.Undef, GetI(a_573, 0), ((V)((TY_52 + 0.001))), GetI(a_573, 1));
q_578 = CallT(P_46, V.Undef, GetI(b2_574, 0), ((V)((TY_52 + 0.001))), GetI(b2_574, 1));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[67], _ln[67], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, p_577.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_577.Get(1))).S("L").V(Call(r2_21, V.Undef, q_578.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_578.Get(1))).End())), ((V)("#ffffff")), w_575, ((V)(0.92))), tbl_69);
return default;
}, 3, "", true);
Call(ln_551, V.Undef, Arr(((V)(((-TW_48) + 0.015))), ((V)(Z0_49))), Arr(((V)(((-TW_48) + 0.015))), ((V)(Z1_50))), ((V)(2.4)));
Call(ln_551, V.Undef, Arr(((V)((TW_48 - 0.015))), ((V)(Z0_49))), Arr(((V)((TW_48 - 0.015))), ((V)(Z1_50))), ((V)(2.4)));
Call(ln_551, V.Undef, Arr(((V)((-TW_48))), ((V)((Z0_49 + 0.01)))), Arr(((V)(TW_48)), ((V)((Z0_49 + 0.01)))), ((V)(2.4)));
Call(ln_551, V.Undef, Arr(((V)((-TW_48))), ((V)((Z1_50 - 0.01)))), Arr(((V)(TW_48)), ((V)((Z1_50 - 0.01)))), ((V)(1.6)));
Call(ln_551, V.Undef, Arr(((V)(0D)), ((V)(Z0_49))), Arr(((V)(0D)), ((V)(Z1_50))), ((V)(1.2)));
Call(quad_70, V.Undef, Arr(Arr(((V)(((-TW_48) + 0.1))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.15)))), Arr(((V)((-0.05))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.15)))), Arr(((V)((-0.25))), ((V)((TY_52 + 0.001))), ((V)((Z1_50 - 0.2)))), Arr(((V)(((-TW_48) + 0.1))), ((V)((TY_52 + 0.001))), ((V)((Z1_50 - 0.2))))), Lit(ref _sh[68], _ln[68], ((V)("#ffffff")), ((V)(0.07))), tbl_69);
Call(quad_70, V.Undef, Arr(Arr(((V)(0.15)), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.2)))), Arr(((V)((TW_48 - 0.05))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.2)))), Arr(((V)((TW_48 - 0.05))), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.6)))), Arr(((V)(0.3)), ((V)((TY_52 + 0.001))), ((V)((Z0_49 + 0.6))))), Lit(ref _sh[69], _ln[69], ((V)("#fff4d0")), ((V)(0.08))), tbl_69);
}
ballFarSh_73 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[70], _ln[70], ((V)("#10203a")), ((V)(0.3))), tbl_69);
ballFar_74 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_69);
netG_75 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_69);
ballNear_76 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tbl_69);
ballBack_77 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_43);
{
V a_579 = default;
V b2_580 = default;
V c_581 = default;
V d_582 = default;
JsStrBuf m_583 = null;
a_579 = Call(P_46, V.Undef, ((V)(((-TW_48) - 0.06))), ((V)(TY_52)), ((V)(ZN_51)));
b2_580 = Call(P_46, V.Undef, ((V)((TW_48 + 0.06))), ((V)(TY_52)), ((V)(ZN_51)));
c_581 = Call(P_46, V.Undef, ((V)((TW_48 + 0.06))), ((V)((TY_52 + NH_53))), ((V)(ZN_51)));
d_582 = Call(P_46, V.Undef, ((V)(((-TW_48) - 0.06))), ((V)((TY_52 + NH_53))), ((V)(ZN_51)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[71], _ln[71], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_579, b2_580, c_581, d_582), "map", ref _mc483[42], Fn((V _arrowThis591, int _argc584, V s_590, V _a587, V _a588, V _a589, V[] _rest585) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetI(s_590, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(s_590, 1))).End()));
}, 1, "", true)), "join", ref _mc483[43], ((V)("L")))).S("Z").End())), ((V)("#eef2f8")), ((V)(0.5))), netG_75);
m_583 = JsStrBuf.Local("");
{
double i_592 = 0;
i_592 = 0D;
while (true) {
if (!((i_592 <= 30D))) break;
double x_594 = 0;
Tup p_595 = default;
Tup q_596 = default;
x_594 = (((-TW_48) - 0.06) + ((((2D * TW_48) + 0.12) * i_592) / 30D));
p_595 = CallT(P_46, V.Undef, ((V)(x_594)), ((V)(TY_52)), ((V)(ZN_51)));
q_596 = CallT(P_46, V.Undef, ((V)(x_594)), ((V)((TY_52 + NH_53))), ((V)(ZN_51)));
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
y_599 = (TY_52 + ((NH_53 * j_597) / 4D));
p_600 = CallT(P_46, V.Undef, ((V)(((-TW_48) - 0.06))), ((V)(y_599)), ((V)(ZN_51)));
q_601 = CallT(P_46, V.Undef, ((V)((TW_48 + 0.06))), ((V)(y_599)), ((V)(ZN_51)));
m_583.S("M").V(Call(r2_21, V.Undef, p_600.Get(0))).S(" ").V(Call(r2_21, V.Undef, p_600.Get(1))).S("L").V(Call(r2_21, V.Undef, q_601.Get(0))).S(" ").V(Call(r2_21, V.Undef, q_601.Get(1)));
j_597++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[72], _ln[72], ((V)(m_583.Str)), ((V)("#3a3a44")), ((V)(0.6)), ((V)(0.6))), netG_75);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[73], _ln[73], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetI(d_582, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(d_582, 1))).S("L").V(Call(r2_21, V.Undef, GetI(c_581, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(c_581, 1))).End())), ((V)("#ffffff")), ((V)(3D))), netG_75);
InvokeC(Arr(a_579, b2_580), "forEach", ref _mc483[44], Fn((V _arrowThis610, int _argc602, V s_608, V i_609, V _a606, V _a607, V[] _rest603) => {
V t_611 = default;
t_611 = GetK(Arr(d_582, c_581), i_609);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[74], _ln[74], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetI(s_608, 0))).S(" ").V(Call(r2_21, V.Undef, Add(GetI(s_608, 1), ((V)(3D))))).S("L").V(Call(r2_21, V.Undef, GetI(t_611, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(t_611, 1))).End())), ((V)("#3a3a44")), ((V)(3D))), netG_75);
return default;
}, 2, "", true));
}
ballSh_78 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[75], _ln[75], ((V)("#10203a")), ((V)(0.3))), ballNear_76);
ball_79 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[76], _ln[76], ((V)(5D)), ((V)("#ffffff")), ((V)("#e6dccb")), ((V)(0.8))));
trail_80 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[77], _ln[77], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.35))));
PADDLE_81 = Fn((V _arrowThis620, int _argc612, V col_618, V edge_619, V _a616, V _a617, V[] _rest613) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-0.75\" y=\"0.2\" width=\"1.5\" height=\"4.6\" rx=\"0.6\" fill=\"#c98a52\" stroke=\"#6b4426\" stroke-width=\"0.35\"/><rect x=\"-0.75\" y=\"1.7\" width=\"1.5\" height=\"0.9\" fill=\"#8a5a2c\" opacity=\"0.6\"/>").S("<ellipse cx=\"0\" cy=\"-3.2\" rx=\"3.7\" ry=\"4\" fill=\"").V(col_618).S("\" stroke=\"").V(edge_619).S("\" stroke-width=\"0.5\"/><ellipse cx=\"-1.1\" cy=\"-4.5\" rx=\"1.3\" ry=\"0.8\" fill=\"#ffffff\" opacity=\"0.3\"/>").End()));
}, 2, "", true);
ok_82 = InvokeC(ctx_41, "opponent", ref _mc483[45]);
okName_83 = InvokeC(ctx_41, "nameOf", ref _mc483[46], ok_82);
opp_84 = InvokeC(YG_16, "creature", ref _mc483[47], oppL_68, ok_82, Lit(ref _sh[78], _ln[78], ((V)(0D))));
me_85 = InvokeC(ctx_41, "creature", ref _mc483[48], GetC(ctx_41, "playerKey", ref _ic484[67]), Lit(ref _sh[79], _ln[79], ((V)(150D))));
MESZ_86 = 140D;
OPSZ_87 = 82D;
ME_88 = Lit(ref _sh[80], _ln[80], ((V)("pawL")), ((V)("armL")), ((V)(1D)), NewObj(0).V, Arr(((V)(26D)), ((V)((-36D)))), ((V)(0D)), ((V)((-25D))), Call(PADDLE_81, V.Undef, ((V)("#e8483c")), ((V)("#7a1c18"))), ((V)(2.9)));
OP_89 = Lit(ref _sh[81], _ln[81], ((V)("pawR")), ((V)("armR")), ((V)((-1D))), NewObj(0).V, Arr(((V)(24D)), ((V)((-38D)))), ((V)(0D)), ((V)(20D)), Call(PADDLE_81, V.Undef, ((V)("#2f6fe0")), ((V)("#14306e"))), ((V)(2.3)));
InvokeC(Arr(Arr(me_85, ME_88), Arr(opp_84, OP_89)), "forEach", ref _mc483[49], Fn((V _arrowThis632, int _argc621, V _a623, V _a624, V _a625, V _a626, V[] _rest622) => {
IC[] _ic634 = _ic;
V I_633 = default;
V c_629 = default;
V Q_631 = default;
{ V _t627 = ListOf(_a623);
{ V _t628 = GetIdx(_t627, 0D);
c_629 = _t628; }
{ V _t630 = GetIdx(_t627, 1D);
Q_631 = _t630; }
}
I_633 = GetC(c_629, "I", ref _ic634[68]);
if (!(Truthy(I_633))) {
return default;
}
SetC(I_633, "propArm", GetC(Q_631, "arm", ref _ic634[69]), ref _ic634[70]);
SetC(I_633, "propFn", Fn((V _arrowThis642, int _argc635, V I2_641, V _a638, V _a639, V _a640, V[] _rest636) => {
IC[] _ic644 = _ic;
V p_643 = default;
p_643 = (GetC(I2_641, "W", ref _ic644[71]) is var _t645 && !Truthy(_t645) ? _t645 : GetK(GetC(I2_641, "W", ref _ic644[72]), GetC(Q_631, "paw", ref _ic644[73])));
return ((V)((Truthy(p_643) ? JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(r2_21, V.Undef, GetI(p_643, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(p_643, 1))).S(") rotate(").V(Call(r2_21, V.Undef, GetC(Q_631, "rot", ref _ic644[74]))).S(") scale(").V(GetC(Q_631, "k", ref _ic644[75])).S(")\">").V(GetC(Q_631, "pad", ref _ic644[76])).S("</g>").End() : "")));
return default;
}, 1, "", true), ref _ic634[77]);
return default;
}, 1, "", true));
learn_90 = Fn((V _arrowThis654, int _argc646, V c_652, V Q_653, V _a650, V _a651, V[] _rest647) => {
IC[] _ic657 = _ic;
V p_655 = default;
V o_656 = default;
p_655 = ((GetC(c_652, "I", ref _ic657[78]) is var _t658 && !Truthy(_t658) ? _t658 : GetC(GetC(c_652, "I", ref _ic657[79]), "W", ref _ic657[80])) is var _t659 && !Truthy(_t659) ? _t659 : GetK(GetC(GetC(c_652, "I", ref _ic657[81]), "W", ref _ic657[82]), GetC(Q_653, "paw", ref _ic657[83])));
if (!(Truthy(p_655))) {
return default;
}
o_656 = Arr(((V)((ToNum(GetI(p_655, 0)) - 50D))), ((V)((ToNum(GetI(p_655, 1)) - 93D))));
SetC(Q_653, "off", (Truthy(GetC(Q_653, "offN", ref _ic657[86])) ? Arr(Call(lerp_20, V.Undef, GetI(GetC(Q_653, "off", ref _ic657[84]), 0), GetI(o_656, 0), ((V)(0.5))), Call(lerp_20, V.Undef, GetI(GetC(Q_653, "off", ref _ic657[85]), 1), GetI(o_656, 1), ((V)(0.5)))) : o_656), ref _ic657[87]);
IncM(Q_653, "offN", 1D, false);
return default;
}, 2, "", true);
scoreTx_91 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[82], _ln[82], ((V)("yg-pill")), ((V)("position:absolute;left:50%;top:12.5%;transform:translateX(-50%);font-size:14px;padding:6px 12px;white-space:nowrap;"))), InvokeC(stage_60, "querySelector", ref _mc483[50], ((V)(".yg-hud"))));
px_92 = 0D;
pxT_93 = ((V)(0D));
pv_94 = 0D;
ox_95 = ((V)(0D));
oxT_96 = ((V)(0D));
ov_97 = 0D;
b_98 = V.Null;
pts_99 = Arr(((V)(0D)), ((V)(0D)));
rally_100 = 0D;
best_101 = 0D;
serve_102 = ((V)(0D));
serveN_103 = 0D;
phase_104 = new JsStrBuf("serve");
ph0_105 = ((V)(0D));
tNow_106 = ((V)(0D));
swingP_107 = ((V)((-9D)));
swingO_108 = ((V)((-9D)));
lastHit_109 = ((V)(0D));
skill_110 = ((V)(0.55));
trailPts_111 = Arr();
dustAt_112 = ((V)(0D));
pvPrev_113 = 0D;
say_114 = Fn((V _arrowThis666, int _argc660, V _a662, V _a663, V _a664, V _a665, V[] _rest661) => {
MC[] _mc668 = _mc;
IC[] _ic667 = _ic;
SetC(scoreTx_91, "textContent", ((V)(JsStrBuf.Begin().S("You ").V(GetI(pts_99, 0)).S(" \u2013 ").V(GetI(pts_99, 1)).S(" ").V(okName_83).End())), ref _ic667[88]);
InvokeC(ctx_41, "timer", ref _mc668[51], ((V)("")));
return default;
}, 0, "", true);
api_122 = NewObj(10).Put("oppKey", ok_82).Put("start", Fn((V _self669, int _argc670, V _a672, V _a673, V _a674, V _a675, V[] _rest671) => {
MC[] _mc677 = _mc;
IC[] _ic676 = _ic;
if (_self669.IsNullish) _self669 = GlobalV;
SetC(api_122, "_done", (false ? V.True : V.False), ref _ic676[89]);
pts_99 = Arr(((V)(0D)), ((V)(0D)));
rally_100 = 0D;
best_101 = 0D;
serveN_103 = 0D;
InvokeC(ctx_41, "setScore", ref _mc677[52], ((V)(0D)));
Call(say_114, V.Undef);
Call(newBall_115, V.Undef, ((V)(0D)));
InvokeC(me_85, "play", ref _mc677[53], ((V)("idle")));
InvokeC(opp_84, "play", ref _mc677[54], ((V)("idle")));
return default;
}, 0, "start", false)).Put("down", Fn((V _self678, int _argc679, V p_685, V _a682, V _a683, V _a684, V[] _rest680) => {
MC[] _mc687 = _mc;
IC[] _ic686 = _ic;
if (_self678.IsNullish) _self678 = GlobalV;
pxT_93 = Call(fingerToPx_65, V.Undef, GetC(p_685, "x", ref _ic686[90]));
if (((string.Equals(phase_104.Str, "serve") && SEqN(serve_102, 0D)) && ((ToNum(tNow_106) - ToNum(ph0_105)) > 300D))) {
phase_104.Set("play");
InvokeC(ctx_41, "hint", ref _mc687[55], ((V)("")));
SetC(b_98, "x", ((V)((px_92 + 0.04))), ref _ic686[91]);
Call(hitByMe_117, V.Undef);
}
return default;
}, 1, "down", false)).Put("move", Fn((V _self688, int _argc689, V p_695, V _a692, V _a693, V _a694, V[] _rest690) => {
IC[] _ic696 = _ic;
if (_self688.IsNullish) _self688 = GlobalV;
pxT_93 = Call(fingerToPx_65, V.Undef, GetC(p_695, "x", ref _ic696[92]));
return default;
}, 1, "move", false)).Put("key", Fn((V _self697, int _argc698, V k_704, V dn_705, V _a702, V _a703, V[] _rest699) => {
MC[] _mc706 = _mc;
if (_self697.IsNullish) _self697 = GlobalV;
if (!(Truthy(dn_705))) {
return default;
}
if (SEqS(k_704, "ArrowLeft")) {
pxT_93 = Call(cl_19, V.Undef, ((V)((ToNum(pxT_93) - 0.15))), ((V)((-PXM_64))), ((V)(PXM_64)));
return (true ? V.True : V.False);
}
if (SEqS(k_704, "ArrowRight")) {
pxT_93 = Call(cl_19, V.Undef, Add(pxT_93, ((V)(0.15))), ((V)((-PXM_64))), ((V)(PXM_64)));
return (true ? V.True : V.False);
}
if ((SEqS(k_704, " ") || SEqS(k_704, "ArrowUp"))) {
InvokeC(api_122, "down", ref _mc706[56], Lit(ref _sh[83], _ln[83], ((V)((((ToNum(W_44) / 2D) + PAN0_61) + (px_92 * (ToNum(KP_63) - PANK_62)))))));
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis713, int _argc707, V _a709, V _a710, V _a711, V _a712, V[] _rest708) => {
MC[] _mc714 = _mc;
IC[] _ic724 = _ic;
return Lit(ref _sh[84], _ln[84], ((V)(phase_104.Str)), InvokeC(pts_99, "slice", ref _mc714[57]), ((V)(rally_100)), ((V)(best_101)), (b_98 is var _t725 && !Truthy(_t725) ? _t725 : InvokeC(Arr(GetC(b_98, "x", ref _ic724[93]), GetC(b_98, "y", ref _ic724[94]), GetC(b_98, "z", ref _ic724[95])), "map", ref _mc714[59], Fn((V _arrowThis722, int _argc715, V v_721, V _a718, V _a719, V _a720, V[] _rest716) => {
MC[] _mc723 = _mc;
return ((V)(ToNum(InvokeC(v_721, "toFixed", ref _mc723[58], ((V)(2D))))));
}, 1, "", true))), ((V)(ToNum(InvokeC(((V)(px_92)), "toFixed", ref _mc714[60], ((V)(2D)))))), InvokeC(GetC(ME_88, "off", ref _ic724[96]), "map", ref _mc714[62], Fn((V _arrowThis733, int _argc726, V v_732, V _a729, V _a730, V _a731, V[] _rest727) => {
MC[] _mc734 = _mc;
return ((V)(ToNum(InvokeC(v_732, "toFixed", ref _mc734[61], ((V)(1D))))));
}, 1, "", true)), InvokeC(GetC(OP_89, "off", ref _ic724[97]), "map", ref _mc714[64], Fn((V _arrowThis742, int _argc735, V v_741, V _a738, V _a739, V _a740, V[] _rest736) => {
MC[] _mc743 = _mc;
return ((V)(ToNum(InvokeC(v_741, "toFixed", ref _mc743[63], ((V)(1D))))));
}, 1, "", true)));
}, 0, "_state", true)).Put("_aimAt", Fn((V _arrowThis750, int _argc744, V _a746, V _a747, V _a748, V _a749, V[] _rest745) => {
IC[] _ic751 = _ic;
if (Truthy((b_98 is var _t752 && !Truthy(_t752) ? _t752 : (LtN(GetC(b_98, "vz", ref _ic751[98]), 0D) ? V.True : V.False)))) {
double tz_753 = 0;
tz_753 = ((ZP_55 - ToNum(GetC(b_98, "z", ref _ic751[99]))) / ToNum(GetC(b_98, "vz", ref _ic751[100])));
pxT_93 = Call(cl_19, V.Undef, ((V)((ToNum(Add(GetC(b_98, "x", ref _ic751[101]), ((V)((ToNum(GetC(b_98, "vx", ref _ic751[102])) * tz_753))))) - 0.04))), ((V)((-PXM_64))), ((V)(PXM_64)));
}
return default;
}, 0, "_aimAt", true)).Put("celebrate", Fn((V _self754, int _argc755, V st_761, V _a758, V _a759, V _a760, V[] _rest756) => {
MC[] _mc763 = _mc;
IC[] _ic762 = _ic;
if (_self754.IsNullish) _self754 = GlobalV;
SetC(api_122, "_done", (true ? V.True : V.False), ref _ic762[103]);
InvokeC(me_85, "pose", ref _mc763[65], Lit(ref _sh[85], _ln[85], ((V)(60D))));
InvokeC(me_85, "yaw", ref _mc763[66], ((V)(0D)));
InvokeC(me_85, "play", ref _mc763[67], ((V)((GeN(st_761, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self764, int _argc765, V dt_771, V t_772, V _a769, V _a770, V[] _rest766) => {
MC[] _mc793 = _mc;
IC[] _ic785 = _ic;
double px0_773 = 0;
double sp_774 = 0;
V ox0_775 = default;
V windMe_776 = default;
V windOp_777 = default;
V runMe_778 = default;
V runOp_779 = default;
if (_self764.IsNullish) _self764 = GlobalV;
tNow_106 = t_772;
px0_773 = px_92;
px_92 = (px_92 + ((ToNum(pxT_93) - px_92) * (1D - FdLibm.Exp(((-ToNum(dt_771)) * 12D)))));
pv_94 = ((px_92 - px0_773) / Max(ToNum(dt_771), 0.001));
if (Truthy((((b_98 is var _t780 && !Truthy(_t780) ? _t780 : (string.Equals(phase_104.Str, "serve") ? V.True : V.False)) is var _t781 && !Truthy(_t781) ? _t781 : (SEqN(serve_102, 1D) ? V.True : V.False)) is var _t782 && !Truthy(_t782) ? _t782 : (((ToNum(t_772) - ToNum(ph0_105)) > 900D) ? V.True : V.False)))) {
phase_104.Set("play");
Call(hitByOpp_118, V.Undef);
}
if (Truthy(((b_98 is var _t783 && !Truthy(_t783) ? _t783 : (string.Equals(phase_104.Str, "serve") ? V.True : V.False)) is var _t784 && !Truthy(_t784) ? _t784 : (SEqN(serve_102, 0D) ? V.True : V.False)))) {
SetC(b_98, "x", ((V)((px_92 + 0.04))), ref _ic785[104]);
SetC(b_98, "y", ((V)(((TY_52 + 0.3) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_772) - ToNum(ph0_105)) / 260D))) * 0.15)))), ref _ic785[105]);
SetC(b_98, "z", ((V)((ZP_55 + 0.02))), ref _ic785[106]);
}
if (Truthy((b_98 is var _t786 && !Truthy(_t786) ? _t786 : ((string.Equals(phase_104.Str, "play") || string.Equals(phase_104.Str, "point")) ? V.True : V.False)))) {
double n_787 = 0;
n_787 = 4D;
{
double i_788 = 0;
i_788 = 0D;
while (true) {
if (!((i_788 < n_787))) break;
double h_790 = 0;
V pz_791 = default;
h_790 = (ToNum(dt_771) / n_787);
pz_791 = GetC(b_98, "z", ref _ic785[107]);
OpSetC(b_98, "vy", 1, ((V)((G_47 * h_790))), ref _ic785[108]);
OpSetC(b_98, "x", 0, ((V)((ToNum(GetC(b_98, "vx", ref _ic785[109])) * h_790))), ref _ic785[110]);
OpSetC(b_98, "y", 0, ((V)((ToNum(GetC(b_98, "vy", ref _ic785[111])) * h_790))), ref _ic785[112]);
OpSetC(b_98, "z", 0, ((V)((ToNum(GetC(b_98, "vz", ref _ic785[113])) * h_790))), ref _ic785[114]);
if (((((LeN(GetC(b_98, "y", ref _ic785[115]), (TY_52 + BR_54)) && LtN(GetC(b_98, "vy", ref _ic785[116]), 0D)) && (System.Math.Abs(ToNum(GetC(b_98, "x", ref _ic785[117]))) <= TW_48)) && GeN(GetC(b_98, "z", ref _ic785[118]), Z0_49)) && LeN(GetC(b_98, "z", ref _ic785[119]), Z1_50))) {
double hs_792 = 0;
SetC(b_98, "y", ((V)((TY_52 + BR_54))), ref _ic785[120]);
SetC(b_98, "vy", ((V)(((-ToNum(GetC(b_98, "vy", ref _ic785[121]))) * 0.82))), ref _ic785[122]);
IncM(b_98, "bounces", 1D, false);
InvokeC(SFX_23, "tap", ref _mc793[68]);
hs_792 = (LtN(GetC(b_98, "z", ref _ic785[123]), ZN_51) ? 0D : 1D);
if (string.Equals(phase_104.Str, "play")) {
if (SEqN(lastHit_109, hs_792)) {
Call(point_119, V.Undef, (SEqN(lastHit_109, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_109, 1D) ? "Fault!" : "Fault"))));
} else {
if (GeN(GetC(b_98, "bounces", ref _ic785[124]), 2D)) {
Call(point_119, V.Undef, ((hs_792 == 1D) ? V.True : V.False), ((hs_792 == 1D) ? ((V)("Point!")) : V.Null));
}
}
}
}
if ((((string.Equals(phase_104.Str, "play") && (((ToNum(pz_791) - ZN_51) * (ToNum(GetC(b_98, "z", ref _ic785[125])) - ZN_51)) <= 0D)) && LtN(GetC(b_98, "y", ref _ic785[126]), ((TY_52 + NH_53) + BR_54))) && (System.Math.Abs(ToNum(GetC(b_98, "x", ref _ic785[127]))) < (TW_48 + 0.06)))) {
SetC(b_98, "vz", ((V)(((-ToNum(GetC(b_98, "vz", ref _ic785[128]))) * 0.15))), ref _ic785[129]);
OpSetC(b_98, "vx", 2, ((V)(0.3)), ref _ic785[130]);
InvokeC(SFX_23, "thud", ref _mc793[69]);
Call(point_119, V.Undef, (SEqN(lastHit_109, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_109, 1D) ? "Net!" : "Into the net"))));
}
if (LtN(GetC(b_98, "y", ref _ic785[131]), BR_54)) {
if ((string.Equals(phase_104.Str, "play") && SEqN(GetC(b_98, "bounces", ref _ic785[132]), 0D))) {
Call(point_119, V.Undef, (SEqN(lastHit_109, 1D) ? V.True : V.False), ((V)((SEqN(lastHit_109, 1D) ? "Out!" : "Out"))));
}
SetC(b_98, "y", ((V)(BR_54)), ref _ic785[133]);
SetC(b_98, "vy", ((V)(((-ToNum(GetC(b_98, "vy", ref _ic785[134]))) * 0.5))), ref _ic785[135]);
OpSetC(b_98, "vx", 2, ((V)(0.7)), ref _ic785[136]);
OpSetC(b_98, "vz", 2, ((V)(0.7)), ref _ic785[137]);
}
if (string.Equals(phase_104.Str, "play")) {
if ((((LtN(GetC(b_98, "vz", ref _ic785[138]), 0D) && GeN(pz_791, ZP_55)) && LtN(GetC(b_98, "z", ref _ic785[139]), ZP_55)) && LtN(GetC(b_98, "y", ref _ic785[140]), (TY_52 + 0.75)))) {
if ((System.Math.Abs((ToNum(GetC(b_98, "x", ref _ic785[141])) - px_92)) < 0.13)) {
if ((SEqN(GetC(b_98, "bounces", ref _ic785[142]), 1D) || (SEqN(GetC(b_98, "side", ref _ic785[143]), 1D) && GeN(GetC(b_98, "bounces", ref _ic785[144]), 1D)))) {
Call(hitByMe_117, V.Undef);
} else {
if (SEqN(GetC(b_98, "bounces", ref _ic785[145]), 0D)) {
Call(hitByMe_117, V.Undef);
}
}
}
}
if (LtN(GetC(b_98, "z", ref _ic785[146]), (ZP_55 - 0.35))) {
Call(point_119, V.Undef, (false ? V.True : V.False), V.Null);
}
if ((((GtN(GetC(b_98, "vz", ref _ic785[147]), 0D) && LeN(pz_791, ZO_56)) && GtN(GetC(b_98, "z", ref _ic785[148]), ZO_56)) && LtN(GetC(b_98, "y", ref _ic785[149]), (TY_52 + 0.75)))) {
V pMiss_794 = default;
pMiss_794 = Call(cl_19, V.Undef, ((V)(((0.05 + (rally_100 * 0.012)) - ((ToNum(skill_110) - 0.5) * 0.12)))), ((V)(0.03)), ((V)(0.32)));
if (((System.Math.Abs((ToNum(GetC(b_98, "x", ref _ic785[150])) - ToNum(ox_95))) < 0.13) && Gt(InvokeC(GV("Math", ref _ic785[151]), "random", ref _mc793[70]), pMiss_794))) {
Call(hitByOpp_118, V.Undef);
} else {
if ((System.Math.Abs((ToNum(GetC(b_98, "x", ref _ic785[152])) - ToNum(ox_95))) < 0.2)) {
swingO_108 = tNow_106;
}
}
}
if (GtN(GetC(b_98, "z", ref _ic785[153]), (ZO_56 + 0.4))) {
Call(point_119, V.Undef, (true ? V.True : V.False), ((V)("Point!")));
}
}
i_788++;
}
}
}
if ((string.Equals(phase_104.Str, "point") && ((ToNum(t_772) - ToNum(ph0_105)) > 1200D))) {
if ((GeN(GetI(pts_99, 0), 7D) || GeN(GetI(pts_99, 1), 7D))) {
V won_795 = default;
phase_104.Set("done");
won_795 = (Gt(GetI(pts_99, 0), GetI(pts_99, 1)) ? V.True : V.False);
if (Truthy(won_795)) {
Invoke(ctx_41, "add", ((V)((50D + (best_101 * 5D)))), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.46))), ((V)(JsStrBuf.Begin().S("You win! +").N((50D + (best_101 * 5D))).End())), ((V)("#ffe36e")));
} else {
InvokeC(ctx_41, "add", ref _mc793[71], ((V)((best_101 * 5D))));
}
InvokeC(ctx_41, "finish", ref _mc793[72], Lit(ref _sh[86], _ln[86], ((V)((Truthy(won_795) ? "You win!" : JsStrBuf.Begin().V(okName_83).S(" wins").End()))), ((V)(JsStrBuf.Begin().S("You ").V(GetI(pts_99, 0)).S(" \u2013 ").V(GetI(pts_99, 1)).S(" \u00b7 best rally ").N(best_101).End())), ((V)(900D))));
} else {
serveN_103++;
Call(newBall_115, V.Undef, ((V)((System.Math.Floor((serveN_103 / 2D)) % 2D))));
}
}
if (Truthy(((b_98 is var _t796 && !Truthy(_t796) ? _t796 : (string.Equals(phase_104.Str, "play") ? V.True : V.False)) is var _t797 && !Truthy(_t797) ? _t797 : (GtN(GetC(b_98, "vz", ref _ic785[154]), 0D) ? V.True : V.False)))) {
double tz_798 = 0;
V gx_799 = default;
double err_800 = 0;
tz_798 = ((ZO_56 - ToNum(GetC(b_98, "z", ref _ic785[155]))) / ToNum(GetC(b_98, "vz", ref _ic785[156])));
gx_799 = Add(GetC(b_98, "x", ref _ic785[157]), ((V)((ToNum(GetC(b_98, "vx", ref _ic785[158])) * tz_798))));
err_800 = (((1D - ToNum(skill_110)) * 0.16) * FdLibm.Sin(((ToNum(t_772) / 300D) + rally_100)));
oxT_96 = Call(cl_19, V.Undef, Add(gx_799, ((V)(err_800))), ((V)((-TW_48))), ((V)(TW_48)));
} else {
if ((!string.Equals(phase_104.Str, "serve") || SEqN(serve_102, 0D))) {
oxT_96 = Call(lerp_20, V.Undef, oxT_96, ((V)(0D)), ((V)((1D - FdLibm.Exp(((-ToNum(dt_771)) * 2D))))));
}
}
sp_774 = (0.9 + (ToNum(skill_110) * 1.4));
ox0_775 = ox_95;
ox_95 = Add(ox_95, Call(cl_19, V.Undef, ((V)((ToNum(oxT_96) - ToNum(ox_95)))), ((V)(((-sp_774) * ToNum(dt_771)))), ((V)((sp_774 * ToNum(dt_771))))));
if ((string.Equals(phase_104.Str, "serve") && SEqN(serve_102, 1D))) {
ox_95 = Call(lerp_20, V.Undef, ox_95, ((V)(0D)), ((V)(0.1)));
SetC(b_98, "x", ox_95, ref _ic785[159]);
SetC(b_98, "y", ((V)(((TY_52 + 0.28) + (System.Math.Abs(FdLibm.Sin(((ToNum(t_772) - ToNum(ph0_105)) / 240D))) * 0.12)))), ref _ic785[160]);
SetC(b_98, "z", ((V)((ZO_56 - 0.02))), ref _ic785[161]);
}
ov_97 = ((ToNum(ox_95) - ToNum(ox0_775)) / Max(ToNum(dt_771), 0.001));
windMe_776 = (Truthy((((b_98 is var _t801 && !Truthy(_t801) ? _t801 : (string.Equals(phase_104.Str, "play") ? V.True : V.False)) is var _t802 && !Truthy(_t802) ? _t802 : (LtN(GetC(b_98, "vz", ref _ic785[164]), 0D) ? V.True : V.False)) is var _t803 && !Truthy(_t803) ? _t803 : (GtN(GetC(b_98, "z", ref _ic785[165]), ZP_55) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ToNum(GetC(b_98, "z", ref _ic785[162])) - ZP_55) / (-ToNum(GetC(b_98, "vz", ref _ic785[163])))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
windOp_777 = (Truthy((((b_98 is var _t804 && !Truthy(_t804) ? _t804 : (string.Equals(phase_104.Str, "play") ? V.True : V.False)) is var _t805 && !Truthy(_t805) ? _t805 : (GtN(GetC(b_98, "vz", ref _ic785[168]), 0D) ? V.True : V.False)) is var _t806 && !Truthy(_t806) ? _t806 : (LtN(GetC(b_98, "z", ref _ic785[169]), ZO_56) ? V.True : V.False))) ? Call(cl_19, V.Undef, ((V)((1D - ((((ZO_56 - ToNum(GetC(b_98, "z", ref _ic785[166]))) / ToNum(GetC(b_98, "vz", ref _ic785[167]))) - 0.06) / 0.42)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
runMe_778 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(pv_94) / 1.6))), ((V)(0D)), ((V)(1D)));
runOp_779 = Call(cl_19, V.Undef, ((V)((System.Math.Abs(ov_97) / 1.4))), ((V)(0D)), ((V)(1D)));
if (Truthy(((((b_98 is var _t807 && !Truthy(_t807) ? _t807 : (string.Equals(phase_104.Str, "play") ? V.True : V.False)) is var _t808 && !Truthy(_t808) ? _t808 : (LtN(GetC(b_98, "vz", ref _ic785[170]), 0D) ? V.True : V.False)) is var _t809 && !Truthy(_t809) ? _t809 : (GtN(GetC(b_98, "z", ref _ic785[171]), ZP_55) ? V.True : V.False)) is var _t810 && !Truthy(_t810) ? _t810 : (((ToNum(t_772) - ToNum(swingP_107)) > 600D) ? V.True : V.False)))) {
double tz_811 = 0;
V gx_812 = default;
tz_811 = ((ToNum(GetC(b_98, "z", ref _ic785[172])) - ZP_55) / (-ToNum(GetC(b_98, "vz", ref _ic785[173]))));
gx_812 = Add(GetC(b_98, "x", ref _ic785[174]), ((V)((ToNum(GetC(b_98, "vx", ref _ic785[175])) * tz_811))));
if (((tz_811 < 0.075) && (System.Math.Abs((ToNum(gx_812) - px_92)) < 0.2))) {
swingP_107 = ((V)((ToNum(Add(t_772, ((V)((tz_811 * 1000D))))) - 60D)));
}
}
if (Truthy(((((b_98 is var _t813 && !Truthy(_t813) ? _t813 : (string.Equals(phase_104.Str, "play") ? V.True : V.False)) is var _t814 && !Truthy(_t814) ? _t814 : (GtN(GetC(b_98, "vz", ref _ic785[176]), 0D) ? V.True : V.False)) is var _t815 && !Truthy(_t815) ? _t815 : (LtN(GetC(b_98, "z", ref _ic785[177]), ZO_56) ? V.True : V.False)) is var _t816 && !Truthy(_t816) ? _t816 : (((ToNum(t_772) - ToNum(swingO_108)) > 600D) ? V.True : V.False)))) {
double tz_817 = 0;
V gx_818 = default;
tz_817 = ((ZO_56 - ToNum(GetC(b_98, "z", ref _ic785[178]))) / ToNum(GetC(b_98, "vz", ref _ic785[179])));
gx_818 = Add(GetC(b_98, "x", ref _ic785[180]), ((V)((ToNum(GetC(b_98, "vx", ref _ic785[181])) * tz_817))));
if (((tz_817 < 0.075) && (System.Math.Abs((ToNum(gx_818) - ToNum(ox_95))) < 0.2))) {
swingO_108 = ((V)((ToNum(Add(t_772, ((V)((tz_817 * 1000D))))) - 60D)));
}
}
if (!(Truthy(GetC(api_122, "_done", ref _ic785[182])))) {
Call(poseCreature_121, V.Undef, me_85, ME_88, Call(swingPose_120, V.Undef, windMe_776, ((V)((ToNum(t_772) - ToNum(swingP_107))))), runMe_778, dt_771, ((V)(180D)), Add(((V)(150D)), Call(cl_19, V.Undef, ((V)((pv_94 * 6D))), ((V)((-14D))), ((V)(14D)))), Lit(ref _sh[87], _ln[87], Call(cl_19, V.Undef, ((V)((pv_94 * 5D))), ((V)((-7D))), ((V)(7D))), ((V)((string.Equals(phase_104.Str, "point") ? 0D : 0.2)))));
}
Call(poseCreature_121, V.Undef, opp_84, OP_89, Call(swingPose_120, V.Undef, windOp_777, ((V)((ToNum(t_772) - ToNum(swingO_108))))), runOp_779, dt_771, ((V)(0D)), Add(Call(cl_19, V.Undef, ((V)(((-ov_97) * 6D))), ((V)((-16D))), ((V)(16D))), ((V)(8D))), Lit(ref _sh[88], _ln[88], Call(cl_19, V.Undef, ((V)(((-ov_97) * 5D))), ((V)((-7D))), ((V)(7D)))));
if ((((System.Math.Abs((pv_94 - pvPrev_113)) > (((9D * ToNum(dt_771)) * 60D) * 0.05)) && (System.Math.Abs(pv_94) > 1.2)) && Gt(t_772, dustAt_112))) {
Tup f_819 = default;
dustAt_112 = Add(t_772, ((V)(260D)));
f_819 = CallT(P_46, V.Undef, ((V)((px_92 - 0.2))), ((V)(0D)), ((V)(0.2)));
Invoke(ctx_41, "burst", f_819.Get(0), ((V)(Min((ToNum(H_45) - 40D), ToNum(f_819.Get(1))))), ((V)("dust")), ((V)(4D)), Lit(ref _sh[89], _ln[89], ((V)(50D)), ((V)(0.5)), fg_43));
}
pvPrev_113 = pv_94;
if (((((GtN(t_772, 600D) && LtN(GetC(ME_88, "offN", ref _ic785[183]), 6D)) && LtN(windMe_776, 0.05)) && ((ToNum(t_772) - ToNum(swingP_107)) > 700D)) && LtN(runMe_778, 0.05))) {
Call(learn_90, V.Undef, me_85, ME_88);
}
if (((((GtN(t_772, 600D) && LtN(GetC(OP_89, "offN", ref _ic785[184]), 6D)) && LtN(windOp_777, 0.05)) && ((ToNum(t_772) - ToNum(swingO_108)) > 700D)) && LtN(runOp_779, 0.05))) {
Call(learn_90, V.Undef, opp_84, OP_89);
}
{
Tup g_820 = default;
double k_821 = 0;
g_820 = CallT(P_46, V.Undef, ((V)(px_92)), ((V)((TY_52 + 0.11))), ((V)(ZP_55)));
k_821 = (MESZ_86 / 100D);
InvokeC(me_85, "set", ref _mc793[73], ((V)((ToNum(g_820.Get(0)) - (ToNum(GetI(GetC(ME_88, "off", ref _ic785[185]), 0)) * k_821)))), ((V)((ToNum(g_820.Get(1)) - (ToNum(GetI(GetC(ME_88, "off", ref _ic785[186]), 1)) * k_821)))), ((V)(MESZ_86)));
}
{
Tup g_822 = default;
double k_823 = 0;
g_822 = CallT(P_46, V.Undef, ox_95, ((V)((TY_52 + 0.12))), ((V)(ZO_56)));
k_823 = (OPSZ_87 / 100D);
InvokeC(opp_84, "set", ref _mc793[74], ((V)((ToNum(g_822.Get(0)) - (ToNum(GetI(GetC(OP_89, "off", ref _ic785[187]), 0)) * k_823)))), ((V)((ToNum(g_822.Get(1)) - (ToNum(GetI(GetC(OP_89, "off", ref _ic785[188]), 1)) * k_823)))), ((V)(OPSZ_87)));
}
{
double pan_824 = 0;
V tr_825 = default;
pan_824 = (PAN0_61 - (px_92 * PANK_62));
tr_825 = ((V)(JsStrBuf.Begin().S("translateX(").V(Call(r2_21, V.Undef, ((V)(((pan_824 / ToNum(W_44)) * 100D))))).S("%)").End()));
InvokeC(Arr(scene_67, bg_42, oppL_68, tbl_69, GetC(ctx_41, "crl", ref _ic785[193]), fg_43), "forEach", ref _mc793[75], Fn((V _arrowThis833, int _argc826, V e_832, V _a829, V _a830, V _a831, V[] _rest827) => {
IC[] _ic834 = _ic;
if (!SEq(GetC(GetC(e_832, "style", ref _ic834[189]), "transform", ref _ic834[190]), tr_825)) {
SetC(GetC(e_832, "style", ref _ic834[191]), "transform", tr_825, ref _ic834[192]);
}
return default;
}, 1, "", true));
}
if (Truthy(b_98)) {
Tup s_835 = default;
double r_836 = 0;
V lay_837 = default;
V onT_838 = default;
double gy_839 = 0;
Tup g0_840 = default;
V hk_841 = default;
s_835 = CallT(P_46, V.Undef, GetC(b_98, "x", ref _ic785[194]), GetC(b_98, "y", ref _ic785[195]), GetC(b_98, "z", ref _ic785[196]));
r_836 = Max(2.4, (BR_54 * ToNum(s_835.Get(2))));
InvokeC(ball_79, "setAttribute", ref _mc793[76], ((V)("cx")), Call(r2_21, V.Undef, s_835.Get(0)));
InvokeC(ball_79, "setAttribute", ref _mc793[77], ((V)("cy")), Call(r2_21, V.Undef, s_835.Get(1)));
InvokeC(ball_79, "setAttribute", ref _mc793[78], ((V)("r")), Call(r2_21, V.Undef, ((V)(r_836))));
lay_837 = (GtN(GetC(b_98, "z", ref _ic785[198]), ZN_51) ? ballFar_74 : (GtN(GetC(b_98, "z", ref _ic785[197]), 0.2) ? ballNear_76 : ballBack_77));
if (!SEq(GetC(ball_79, "parentNode", ref _ic785[199]), lay_837)) {
InvokeC(lay_837, "appendChild", ref _mc793[79], trail_80);
InvokeC(lay_837, "appendChild", ref _mc793[80], ball_79);
}
if (!SEq(GetC(ballSh_78, "parentNode", ref _ic785[200]), (GtN(GetC(b_98, "z", ref _ic785[201]), ZN_51) ? tbl_69 : ballNear_76))) {
if (GtN(GetC(b_98, "z", ref _ic785[202]), ZN_51)) {
InvokeC(tbl_69, "insertBefore", ref _mc793[81], ballSh_78, ballFar_74);
} else {
InvokeC(ballNear_76, "insertBefore", ref _mc793[82], ballSh_78, GetC(ballNear_76, "firstChild", ref _ic785[203]));
}
}
onT_838 = ((((System.Math.Abs(ToNum(GetC(b_98, "x", ref _ic785[204]))) <= TW_48) && GeN(GetC(b_98, "z", ref _ic785[205]), Z0_49)) && LeN(GetC(b_98, "z", ref _ic785[206]), Z1_50)) ? V.True : V.False);
gy_839 = (Truthy(onT_838) ? TY_52 : 0D);
g0_840 = CallT(P_46, V.Undef, GetC(b_98, "x", ref _ic785[207]), ((V)(gy_839)), GetC(b_98, "z", ref _ic785[208]));
hk_841 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(b_98, "y", ref _ic785[209])) - gy_839) / 1D)))), ((V)(0.2)), ((V)(1D)));
InvokeC(ballSh_78, "setAttribute", ref _mc793[83], ((V)("cx")), Call(r2_21, V.Undef, g0_840.Get(0)));
InvokeC(ballSh_78, "setAttribute", ref _mc793[84], ((V)("cy")), Call(r2_21, V.Undef, g0_840.Get(1)));
InvokeC(ballSh_78, "setAttribute", ref _mc793[85], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((r_836 * 1.2) * ToNum(hk_841))))));
InvokeC(ballSh_78, "setAttribute", ref _mc793[86], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((r_836 * 0.5) * ToNum(hk_841))))));
InvokeC(ballSh_78, "setAttribute", ref _mc793[87], ((V)("opacity")), Call(r2_21, V.Undef, ((V)((0.35 * ToNum(hk_841))))));
PushC(trailPts_111, ref _mc793[88], Arr(s_835.Get(0), s_835.Get(1)));
if (GtN(GetLen(trailPts_111), 6D)) {
InvokeC(trailPts_111, "shift", ref _mc793[89]);
}
InvokeC(trail_80, "setAttribute", ref _mc793[92], ((V)("d")), ((V)((string.Equals(phase_104.Str, "play") ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(trailPts_111, "map", ref _mc793[90], Fn((V _arrowThis849, int _argc842, V q_848, V _a845, V _a846, V _a847, V[] _rest843) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, GetI(q_848, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(q_848, 1))).End()));
}, 1, "", true)), "join", ref _mc793[91], ((V)("L")))).End() : ""))));
}
return default;
}, 2, "update", false)).Put("destroy", Fn((V _self850, int _argc851, V _a853, V _a854, V _a855, V _a856, V[] _rest852) => {
MC[] _mc867 = _mc;
IC[] _ic866 = _ic;
if (_self850.IsNullish) _self850 = GlobalV;
InvokeC(Arr(bg_42, GetC(ctx_41, "crl", ref _ic866[212]), fg_43), "forEach", ref _mc867[93], Fn((V _arrowThis864, int _argc857, V e_863, V _a860, V _a861, V _a862, V[] _rest858) => {
IC[] _ic865 = _ic;
SetC(GetC(e_863, "style", ref _ic865[210]), "transform", ((V)("")), ref _ic865[211]);
return default;
}, 1, "", true));
InvokeC(Arr(me_85, opp_84), "forEach", ref _mc867[94], Fn((V _arrowThis875, int _argc868, V c_874, V _a871, V _a872, V _a873, V[] _rest869) => {
IC[] _ic876 = _ic;
if (Truthy(GetC(c_874, "I", ref _ic876[213]))) {
SetC(GetC(c_874, "I", ref _ic876[214]), "propFn", V.Null, ref _ic876[215]);
SetC(GetC(c_874, "I", ref _ic876[216]), "propArm", V.Null, ref _ic876[217]);
}
return default;
}, 1, "", true));
InvokeC(opp_84, "destroy", ref _mc867[95]);
InvokeC(oppL_68, "remove", ref _mc867[96]);
InvokeC(tbl_69, "remove", ref _mc867[97]);
InvokeC(scene_67, "remove", ref _mc867[98]);
return default;
}, 0, "destroy", false)).V;
InvokeC(ballFarSh_73, "remove", ref _mc483[99]);
Call(newBall_115, V.Undef, ((V)(0D)));
Call(say_114, V.Undef);
return api_122;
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
