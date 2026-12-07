// yg-hoop.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_hoop_js
    {

        // moveMs (yg-hoop.js:282), called directly
        static double H1243(double a0_1245, double a1_1244) { return Round((700D + (((14D * System.Math.Abs((a1_1244 - a0_1245))) * 180D) / System.Math.PI))); }
        // eo (yg-hoop.js:46), called directly
        static double H1292(double u_1293) { return (1D - ((1D - u_1293) * (1D - u_1293))); }
        // ei (yg-hoop.js:46), called directly
        static double H1645(double u_1385) { return (u_1385 * u_1385); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(403);
_mc = NewMC(124);
_sh = new Shape[148];
_ln = new string[][] {
new string[] { "a", "d", "c", "s" },
new string[] { "d" },
new string[] { "d", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "transform" },
new string[] { "d", "fill", "opacity" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d" },
new string[] { "fill", "opacity" },
new string[] { "d", "fill", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-opacity" },
new string[] { "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "fill", "opacity" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "x", "y", "width", "height", "fill", "filter", "clip-path", "opacity" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "opacity" },
new string[] { "stroke", "stroke-width", "opacity" },
new string[] { "stroke", "stroke-width", "opacity" },
new string[] { "stroke", "stroke-width", "opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity", "filter" },
new string[] { "d", "fill", "opacity", "transform" },
new string[] { "stroke", "stroke-width", "opacity", "stroke-linejoin" },
new string[] { "stroke-dasharray", "opacity" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width", "stroke-opacity" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width", "stroke-opacity" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width", "stroke-opacity" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "fill" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width" },
new string[] { "d", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "rx" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "d", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill", "opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "fill" },
new string[] { "d", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "d", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "x", "y", "width", "height", "fill", "opacity", "transform" },
new string[] { "class", "opacity" },
new string[] { "d", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill" },
new string[] { "d", "fill" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "x", "y", "z", "vx", "vz", "vy", "rim", "board", "scored", "bounces" },
new string[] { "pos", "ev", "scored", "swish", "tScore", "tGround", "k", "a", "tL" },
new string[] { "fill", "opacity" },
new string[] { "r", "fill" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "opacity" },
new string[] { "g", "sh", "b", "sm", "hl", "fl", "x", "y", "z", "spin", "born", "fire" },
new string[] { "k", "a" },
new string[] { "cx", "cy", "r", "fill", "opacity" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "d", "stroke", "stroke-width", "stroke-dasharray", "stroke-linecap", "opacity" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "t0", "tL", "k", "a", "S", "from" },
new string[] { "tL", "k" },
new string[] { "v", "life" },
new string[] { "t0", "a0", "d0", "a1", "d1", "dir", "ms", "lt" },
new string[] { "armL", "armR", "lift", "sq", "tilt", "lean" },
new string[] { "armL", "armR", "lift", "sq" },
new string[] { "armL", "armR", "lift", "sq", "tilt", "lean" },
new string[] { "a", "d", "c", "s" },
new string[] { "t1", "t2" },
new string[] { "viewBox", "class", "preserveAspectRatio", "style" },
new string[] { "yaw" },
new string[] { "x0", "y0", "x", "y", "p", "S" },
new string[] { "x", "y" },
new string[] { "k", "a" },
new string[] { "x0", "y0", "x", "y", "p", "S" },
new string[] { "scored", "swish" },
new string[] { "sub" },
new string[] { "spot", "atSpot", "a", "d", "moving", "ms" },
new string[] { "x", "y" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "v", "life", "g", "col" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc1671 = _mc;
IC[] _ic23 = _ic;
V YG_16 = default;
V S_17 = default;
V cl_18 = default;
V lerp_19 = default;
V r2_20 = default;
V SFX_21 = default;
V ICON_22 = default;
YG_16 = GetC(GV("window", ref _ic23[0]), "YardGames", ref _ic23[1]);
if (((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic23[2])))) || !(Truthy(GetC(YG_16, "cam", ref _ic23[3]))))) {
return Call(GV("setTimeout", ref _ic23[4]), V.Undef, go_8, ((V)(30D)));
}
{ V _t24 = YG_16;
if (_t24.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t24));
{ V _t25 = Get(_t24, "S");
S_17 = _t25; }
{ V _t26 = Get(_t24, "cl");
cl_18 = _t26; }
{ V _t27 = Get(_t24, "lerp");
lerp_19 = _t27; }
{ V _t28 = Get(_t24, "r2");
r2_20 = _t28; }
{ V _t29 = Get(_t24, "SFX");
SFX_21 = _t29; } }
ICON_22 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#cfeaff\"/><rect y=\"58\" width=\"120\" height=\"26\" fill=\"#9fdc6e\"/><path d=\"M14 84L36 58H84L106 84Z\" fill=\"#d9d4cc\"/>", "<rect x=\"57\" y=\"22\" width=\"5\" height=\"40\" rx=\"2\" fill=\"#3a3a44\"/><rect x=\"38\" y=\"8\" width=\"44\" height=\"28\" rx=\"3\" fill=\"#fff\" stroke=\"#e8483c\" stroke-width=\"2.5\"/><rect x=\"51\" y=\"18\" width=\"18\" height=\"12\" fill=\"none\" stroke=\"#e8483c\" stroke-width=\"2\"/>", "<ellipse cx=\"60\" cy=\"34\" rx=\"10\" ry=\"3\" fill=\"none\" stroke=\"#f07a2e\" stroke-width=\"2.4\"/><path d=\"M51 35L54 46H66L69 35M55 35L57 46M65 35L63 46M60 35V46\" stroke=\"#fff\" stroke-width=\"1.2\" fill=\"none\"/>", "<circle cx=\"34\" cy=\"40\" r=\"9\" fill=\"#f07a2e\"/><path d=\"M25 40H43M34 31V49M27.5 33.5Q34 40 27.5 46.5M40.5 33.5Q34 40 40.5 46.5\" stroke=\"#7a3410\" stroke-width=\"1.2\" fill=\"none\"/></svg>")));
InvokeC(YG_16, "add", ref _mc1671[123], NewObj(12).Put("id", ((V)("hoop"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hoop Shot"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff9a4a"))).Put("icon", ICON_22).Put("dur", ((V)(45D))).Put("stars", Arr(((V)(30D)), ((V)(60D)), ((V)(100D)))).Put("coinK", ((V)(0.35))).Put("hint", ((V)("Pull back to aim \u00b7 green = it goes in \u00b7 let go to throw"))).Put("how", Arr(((V)("Pull back from anywhere, like a slingshot. Farther = harder; to the side = aim the other way.")), ((V)("GREEN path = it goes in, RED = it misses. Let go to throw!")), ((V)("Swish 3, rim or bank 2. Every basket adds 10 seconds! Three in a row = on fire.")), ((V)("Every 3 baskets you move to a new spot round the arc. At 20 points the hoop starts to move.")))).Put("make", Fn((V _self30, int _argc31, V ctx_37, V _a34, V _a35, V _a36, V[] _rest32) => {
MC[] _mc1337 = _mc;
IC[] _ic1371 = _ic;
V bg_38 = default;
V fg_39 = default;
V W_40 = default;
V H_41 = default;
V P0_42 = default;
double G_43 = 0;
double BR_44 = 0;
double RR_45 = 0;
double RT_46 = 0;
double RY_47 = 0;
double RZ_48 = 0;
double BZ_49 = 0;
double PZ_50 = 0;
double GZ_51 = 0;
double DW_52 = 0;
double D0_53 = 0;
V V_54 = default;
V toC_55 = default;
V fromC_56 = default;
V P_57 = default;
double FZ_58 = 0;
double PX_59 = 0;
double TH_60 = 0;
double THROW_61 = 0;
double PULL_62 = 0;
double DT_63 = 0;
double LIFE_64 = 0;
V SM_65 = default;
V eo_66 = default;
V ei_67 = default;
V HOLD_68 = default;
V REL_69 = default;
V L0_70 = default;
V PH0_71 = default;
V vMid_72 = default;
V setView_73 = default;
V vOf_74 = default;
double AMP_75 = 0;
double W1_76 = 0;
double W2_77 = 0;
V M_78 = default;
V hxAt_79 = default;
V court_80 = default;
V drawCourt_81 = default;
V shG_82 = default;
V hoopG_83 = default;
V backG_84 = default;
V slotB_85 = default;
V frontG_86 = default;
V pathG_87 = default;
V slotH_88 = default;
V bandG_89 = default;
V hx_90 = default;
double netSw_91 = 0;
V netAt_92 = default;
V lastHx_93 = default;
V drawHoop_94 = default;
V stepB_95 = default;
V sim_96 = default;
V posAt_97 = default;
V me_98 = default;
Tup f0_99 = default;
V meSh_100 = default;
V balls_101 = default;
V held_102 = default;
V nextAt_103 = default;
double streak_104 = 0;
double fire_105 = 0;
V cheerT_106 = default;
V missT_107 = default;
double made_108 = 0;
V tNow_109 = default;
V aim_110 = default;
V thr_111 = default;
V lastThrow_112 = default;
V clangAt_113 = default;
V mkBall_114 = default;
V drawBall_115 = default;
V pullOf_116 = default;
V drawPath_117 = default;
V release_118 = default;
V launch_119 = default;
V basket_120 = default;
V missed_121 = default;
V schedule_122 = default;
V SPOTS_123 = default;
V moveMs_124 = default;
double spot_125 = 0;
double atSpot_126 = 0;
V wantMove_127 = default;
V mv_128 = default;
V redraw_129 = default;
V startMove_130 = default;
V stepMove_131 = default;
V goSpot_132 = default;
V poseMe_133 = default;
V pawsAt_134 = default;
V api_135 = default;
if (_self30.IsNullish) _self30 = GlobalV;
setView_73 = Fn((V _self136, int _argc137, V a_143, V d_144, V _a141, V _a142, V[] _rest138) => {
IC[] _ic152 = _ic;
double fx_145 = 0;
double fz_146 = 0;
double ux_147 = 0;
V uz_148 = default;
V dz_149 = default;
double dy_150 = 0;
double ct_151 = 0;
if (_self136.IsNullish) _self136 = GlobalV;
Object_assign(V_54, Lit(ref _sh[0], _ln[0], a_143, d_144, ((V)(FdLibm.Cos(ToNum(a_143)))), ((V)(FdLibm.Sin(ToNum(a_143))))));
fx_145 = (ToNum(d_144) * ToNum(GetC(V_54, "s", ref _ic152[5])));
fz_146 = (RZ_48 - (ToNum(d_144) * ToNum(GetC(V_54, "c", ref _ic152[6]))));
ux_147 = (-ToNum(GetC(V_54, "s", ref _ic152[7])));
uz_148 = GetC(V_54, "c", ref _ic152[8]);
HOLD_68 = Arr(((V)((fx_145 + (ux_147 * 0.11)))), ((V)(1D)), ((V)((fz_146 + (ToNum(uz_148) * 0.11)))));
REL_69 = Arr(((V)((fx_145 + (ux_147 * 0.19)))), ((V)(1.34)), ((V)((fz_146 + (ToNum(uz_148) * 0.19)))));
L0_70 = ((V)(Hypot((0D - ToNum(GetI(REL_69, 0))), ((RZ_48 + 0.03) - ToNum(GetI(REL_69, 2))))));
PH0_71 = ((V)(FdLibm.Atan2((0D - ToNum(GetI(REL_69, 0))), ((RZ_48 + 0.03) - ToNum(GetI(REL_69, 2))))));
dz_149 = L0_70;
dy_150 = (RY_47 - ToNum(GetI(REL_69, 1)));
ct_151 = FdLibm.Cos(TH_60);
vMid_72 = ((V)(System.Math.Sqrt((((G_43 * ToNum(dz_149)) * ToNum(dz_149)) / (((2D * ct_151) * ct_151) * ((ToNum(dz_149) * FdLibm.Tan(TH_60)) - dy_150))))));
return default;
}, 2, "setView", false);
drawCourt_81 = Fn((V _self153, int _argc154, V sv_160, V lo_161, V _a158, V _a159, V[] _rest155) => {
MC[] _mc374 = _mc;
IC[] _ic353 = _ic;
double NEAR_162 = 0;
V cpt_163 = default;
V spt_164 = default;
V clipP_165 = default;
V clipL_166 = default;
V q_167 = default;
V ln_168 = default;
V wp_169 = default;
V wr_170 = default;
V k0_171 = default;
V kAt_172 = default;
V circ_173 = default;
V props_174 = default;
V prop_175 = default;
Tup cam_176 = default;
double off_177 = 0;
double XM_178 = 0;
V wrap_179 = default;
V pad_180 = default;
V clipId_181 = default;
V yAt_182 = default;
V yF_183 = default;
V yT_184 = default;
V puffs_185 = default;
V hills_186 = default;
V pa_187 = default;
V fence_188 = default;
if (_self153.IsNullish) _self153 = GlobalV;
NEAR_162 = (0.3 - 2.4);
cpt_163 = FnTup((V _arrowThis202, int _argc189, V _a191, V _a192, V _a193, V _a194, V[] _rest190) => {
Tup c_203 = default;
V x_197 = default;
V z_199 = default;
V y_201 = default;
{ V _t195 = ListOf(_a191);
{ V _t196 = GetIdx(_t195, 0D);
x_197 = _t196; }
{ V _t198 = GetIdx(_t195, 1D);
z_199 = _t198; }
{ V _t200 = GetIdx(_t195, 2D);
y_201 = _t200; }
}
c_203 = CallT(toC_55, V.Undef, x_197, z_199);
return new Tup(c_203.Get(0), (y_201 is var _t204 && Truthy(_t204) ? _t204 : ((V)(0D))), c_203.Get(1));
return default;
}, 1, "", true);
spt_164 = Fn((V _arrowThis212, int _argc205, V c_211, V _a208, V _a209, V _a210, V[] _rest206) => {
Tup s_213 = default;
s_213 = CallT(P0_42, V.Undef, GetI(c_211, 0), GetI(c_211, 1), GetI(c_211, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_213.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_213.Get(1))).End()));
return default;
}, 1, "", true);
clipP_165 = Fn((V _arrowThis221, int _argc214, V ps_220, V _a217, V _a218, V _a219, V[] _rest215) => {
MC[] _mc229 = _mc;
V o_222 = default;
o_222 = Arr();
{
double i_223 = 0;
i_223 = 0D;
while (true) {
if (!(Lt(((V)(i_223)), GetLen(ps_220)))) break;
V A_225 = default;
V B_226 = default;
V ia_227 = default;
V ib_228 = default;
A_225 = GetIdx(ps_220, i_223);
B_226 = GetIdx(ps_220, ((i_223 + 1D) % ToNum(GetLen(ps_220))));
ia_227 = (GtN(GetI(A_225, 2), NEAR_162) ? V.True : V.False);
ib_228 = (GtN(GetI(B_226, 2), NEAR_162) ? V.True : V.False);
if (Truthy(ia_227)) {
PushC(o_222, ref _mc229[0], A_225);
}
if (!SEq(ia_227, ib_228)) {
double u_230 = 0;
u_230 = ((NEAR_162 - ToNum(GetI(A_225, 2))) / (ToNum(GetI(B_226, 2)) - ToNum(GetI(A_225, 2))));
PushC(o_222, ref _mc229[1], Arr(Add(GetI(A_225, 0), ((V)(((ToNum(GetI(B_226, 0)) - ToNum(GetI(A_225, 0))) * u_230)))), Add(GetI(A_225, 1), ((V)(((ToNum(GetI(B_226, 1)) - ToNum(GetI(A_225, 1))) * u_230)))), ((V)(NEAR_162))));
}
i_223++;
}
}
return o_222;
return default;
}, 1, "", true);
clipL_166 = Fn((V _arrowThis238, int _argc231, V ps_237, V _a234, V _a235, V _a236, V[] _rest232) => {
MC[] _mc255 = _mc;
V @out_239 = default;
V cur_240 = default;
@out_239 = Arr();
cur_240 = Arr();
InvokeC(ps_237, "forEach", ref _mc255[5], Fn((V _arrowThis249, int _argc241, V A_247, V i_248, V _a245, V _a246, V[] _rest242) => {
MC[] _mc254 = _mc;
V ia_250 = default;
ia_250 = (GtN(GetI(A_247, 2), NEAR_162) ? V.True : V.False);
if (GtN(i_248, 0D)) {
V B_251 = default;
V ib_252 = default;
B_251 = GetIdx(ps_237, (ToNum(i_248) - 1D));
ib_252 = (GtN(GetI(B_251, 2), NEAR_162) ? V.True : V.False);
if (!SEq(ia_250, ib_252)) {
double u_253 = 0;
u_253 = ((NEAR_162 - ToNum(GetI(B_251, 2))) / (ToNum(GetI(A_247, 2)) - ToNum(GetI(B_251, 2))));
PushC(cur_240, ref _mc254[2], Arr(Add(GetI(B_251, 0), ((V)(((ToNum(GetI(A_247, 0)) - ToNum(GetI(B_251, 0))) * u_253)))), Add(GetI(B_251, 1), ((V)(((ToNum(GetI(A_247, 1)) - ToNum(GetI(B_251, 1))) * u_253)))), ((V)(NEAR_162))));
if (!(Truthy(ia_250))) {
PushC(@out_239, ref _mc254[3], cur_240);
cur_240 = Arr();
}
}
}
if (Truthy(ia_250)) {
PushC(cur_240, ref _mc254[4], A_247);
}
return default;
}, 2, "", true));
if (GtN(GetLen(cur_240), 1D)) {
PushC(@out_239, ref _mc255[6], cur_240);
}
return InvokeC(@out_239, "filter", ref _mc255[7], Fn((V _arrowThis263, int _argc256, V c_262, V _a259, V _a260, V _a261, V[] _rest257) => {
return (GtN(GetLen(c_262), 1D) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true);
q_167 = Fn((V _arrowThis273, int _argc264, V pts_270, V a_271, V p_272, V _a269, V[] _rest265) => {
MC[] _mc275 = _mc;
V c_274 = default;
c_274 = Call(clipP_165, V.Undef, InvokeC(pts_270, "map", ref _mc275[8], cpt_163));
return (LtN(GetLen(c_274), 3D) ? V.Null : Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_274, "map", ref _mc275[9], spt_164), "join", ref _mc275[10], ((V)("L")))).S("Z").End()))), a_271), (p_272 is var _t276 && Truthy(_t276) ? _t276 : sv_160)));
return default;
}, 3, "", true);
ln_168 = Fn((V _arrowThis286, int _argc277, V pts_283, V a_284, V p_285, V _a282, V[] _rest278) => {
MC[] _mc288 = _mc;
V r_287 = default;
r_287 = Call(clipL_166, V.Undef, InvokeC(pts_283, "map", ref _mc288[11], cpt_163));
return (Truthy(GetLen(r_287)) ? Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[2], _ln[2], InvokeC(InvokeC(r_287, "map", ref _mc288[14], Fn((V _arrowThis296, int _argc289, V c_295, V _a292, V _a293, V _a294, V[] _rest290) => {
MC[] _mc297 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_295, "map", ref _mc297[12], spt_164), "join", ref _mc297[13], ((V)("L")))).End()));
}, 1, "", true)), "join", ref _mc288[15], ((V)(""))), ((V)("none"))), a_284), (p_285 is var _t298 && Truthy(_t298) ? _t298 : sv_160)) : V.Null);
return default;
}, 3, "", true);
wp_169 = Fn((V _arrowThis307, int _argc299, V x_305, V y_306, V _a303, V _a304, V[] _rest300) => {
return Call(P_57, V.Undef, x_305, y_306, ((V)(GZ_51)));
}, 2, "", true);
wr_170 = Fn((V _arrowThis320, int _argc308, V x0_314, V y0_315, V x1_316, V y1_317, V[] _rest309) => {
V a_318 = default;
V p_319 = default;
a_318 = (_argc308 > 4 ? _rest309[0] : V.Undef);
p_319 = (_argc308 > 5 ? _rest309[1] : V.Undef);
return Call(q_167, V.Undef, Arr(Arr(x0_314, ((V)(GZ_51)), y0_315), Arr(x1_316, ((V)(GZ_51)), y0_315), Arr(x1_316, ((V)(GZ_51)), y1_317), Arr(x0_314, ((V)(GZ_51)), y1_317)), a_318, p_319);
}, 6, "", true);
k0_171 = CallT(P_57, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_51))).Get(2);
kAt_172 = Fn((V _arrowThis329, int _argc321, V x_327, V z_328, V _a325, V _a326, V[] _rest322) => {
Tup c_330 = default;
c_330 = CallT(toC_55, V.Undef, x_327, z_328);
return (GtN(c_330.Get(1), NEAR_162) ? CallT(P0_42, V.Undef, c_330.Get(0), ((V)(0D)), c_330.Get(1)).Get(2) : ((V)(300D)));
return default;
}, 2, "", true);
circ_173 = Fn((V _arrowThis340, int _argc331, V x_337, V y_338, V r_339, V _a336, V[] _rest332) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(x_337) - ToNum(r_339)))))).S(" ").V(Call(r2_20, V.Undef, y_338)).S("a").V(Call(r2_20, V.Undef, r_339)).S(" ").V(Call(r2_20, V.Undef, r_339)).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * ToNum(r_339)))))).S(" 0a").V(Call(r2_20, V.Undef, r_339)).S(" ").V(Call(r2_20, V.Undef, r_339)).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * ToNum(r_339)))))).S(" 0Z").End()));
}, 3, "", true);
props_174 = Arr();
prop_175 = Fn((V _arrowThis350, int _argc341, V x_347, V z_348, V f_349, V _a346, V[] _rest342) => {
MC[] _mc352 = _mc;
V d_351 = default;
d_351 = CallT(toC_55, V.Undef, x_347, z_348).Get(1);
if (GtN(d_351, (NEAR_162 + 0.6))) {
PushC(props_174, ref _mc352[16], Arr(d_351, f_349));
}
return default;
}, 3, "", true);
cam_176 = CallT(fromC_56, V.Undef, ((V)(0D)), ((V)((-2.4))));
off_177 = ((FdLibm.Tan(ToNum(GetC(V_54, "a", ref _ic353[9]))) * 2.4) * 112D);
XM_178 = (ToNum(W_40) / 2D);
wrap_179 = Fn((V _arrowThis361, int _argc354, V v_360, V _a357, V _a358, V _a359, V[] _rest355) => {
return ((V)(((ToNum(Add(Add(((V)((ToNum(Add(v_360, ((V)(XM_178)))) % ToNum(Add(W_40, ((V)((2D * XM_178)))))))), W_40), ((V)((2D * XM_178))))) % ToNum(Add(W_40, ((V)((2D * XM_178)))))) - XM_178)));
}, 1, "", true);
pad_180 = Call(clipP_165, V.Undef, InvokeC(Arr(Arr(((V)((-DW_52))), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)(GZ_51))), Arr(((V)((-DW_52))), ((V)(GZ_51)))), "map", ref _mc374[17], FnTup((V _arrowThis373, int _argc362, V _a364, V _a365, V _a366, V _a367, V[] _rest363) => {
V x_370 = default;
V z_372 = default;
{ V _t368 = ListOf(_a364);
{ V _t369 = GetIdx(_t368, 0D);
x_370 = _t369; }
{ V _t371 = GetIdx(_t368, 1D);
z_372 = _t371; }
}
return CallT(cpt_163, V.Undef, Arr(x_370, z_372, ((V)(0D))));
}, 1, "", true)));
clipId_181 = ((V)("hcDrive"));
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_160), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"hcSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fbaf2\"/><stop offset=\"0.6\" stop-color=\"#b6e0fb\"/><stop offset=\"1\" stop-color=\"#e8f6ff\"/></linearGradient>").S("<radialGradient id=\"hcSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"hcCon\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e9e4dc\"/><stop offset=\"1\" stop-color=\"#cdc5b8\"/></linearGradient>").S("<linearGradient id=\"hcLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8fcf62\"/><stop offset=\"1\" stop-color=\"#4f9a3c\"/></linearGradient>").S("<linearGradient id=\"hcWall\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f6eedf\"/><stop offset=\"1\" stop-color=\"#e9dcc6\"/></linearGradient>").S("<linearGradient id=\"hcDoor\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fdfaf3\"/><stop offset=\"1\" stop-color=\"#e8e0d0\"/></linearGradient>").S("<linearGradient id=\"hcRoof\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9a4e3e\"/><stop offset=\"1\" stop-color=\"#c0664e\"/></linearGradient>").S("<linearGradient id=\"hcGlass\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9d6f2\"/><stop offset=\"0.5\" stop-color=\"#6aa8d8\"/><stop offset=\"1\" stop-color=\"#3f7fb8\"/></linearGradient>").S("<linearGradient id=\"hcAO\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3a2a3a\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#3a2a3a\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"hcBall\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffb070\"/><stop offset=\"0.55\" stop-color=\"#f07a2e\"/><stop offset=\"1\" stop-color=\"#b44a14\"/></radialGradient>").S("<filter id=\"hcGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.85\" numOctaves=\"3\" seed=\"11\"/><feColorMatrix values=\"0 0 0 0 0.35  0 0 0 0 0.32  0 0 0 0 0.3  0 0 0 0.55 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").S("<filter id=\"hcBlur\" x=\"-20%\" y=\"-20%\" width=\"140%\" height=\"140%\"><feGaussianBlur stdDeviation=\"2\"/></filter>").S((Truthy(lo_161) ? "" : JsStrBuf.Begin().S("<clipPath id=\"").V(clipId_181).S("\"><path d=\"M").V(InvokeC(InvokeC(pad_180, "map", ref _mc374[18], spt_164), "join", ref _mc374[19], ((V)("L")))).S("Z\"/></clipPath>").End())).End())), ref _ic353[10]);
yAt_182 = Fn((V _arrowThis382, int _argc375, V z_381, V _a378, V _a379, V _a380, V[] _rest376) => {
return CallT(P0_42, V.Undef, ((V)(0D)), ((V)(0D)), z_381).Get(1);
}, 1, "", true);
yF_183 = Call(yAt_182, V.Undef, ((V)(26D)));
yT_184 = Call(yAt_182, V.Undef, ((V)(14D)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], ((V)((-XM_178))), ((V)((-20D))), Add(W_40, ((V)((2D * XM_178)))), Add(yT_184, ((V)(40D))), ((V)("url(#hcSky)"))), sv_160);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[4], _ln[4], ((V)(90D)), ((V)(40D)), ((V)(130D)), ((V)("url(#hcSun)"))), sv_160);
puffs_185 = InvokeC(InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "map", ref _mc374[20], Fn((V _arrowThis396, int _argc383, V _a385, V _a386, V _a387, V _a388, V[] _rest384) => {
V a_391 = default;
V b_393 = default;
V r_395 = default;
{ V _t389 = ListOf(_a385);
{ V _t390 = GetIdx(_t389, 0D);
a_391 = _t390; }
{ V _t392 = GetIdx(_t389, 1D);
b_393 = _t392; }
{ V _t394 = GetIdx(_t389, 2D);
r_395 = _t394; }
}
return ((V)(JsStrBuf.Begin().S("M").N((ToNum(a_391) - ToNum(r_395))).S(" ").V(b_393).S("a").V(r_395).S(" ").V(r_395).S(" 0 1 0 ").N((2D * ToNum(r_395))).S(" 0a").V(r_395).S(" ").V(r_395).S(" 0 1 0 ").N(((-2D) * ToNum(r_395))).S(" 0Z").End()));
}, 1, "", true)), "join", ref _mc374[21], ((V)("")));
InvokeC(Arr(Arr(((V)(110D)), ((V)(52D)), ((V)(0.8))), Arr(((V)(300D)), ((V)(34D)), ((V)(0.6))), Arr(((V)(560D)), ((V)(50D)), ((V)(0.75))), Arr(((V)(700D)), ((V)(24D)), ((V)(0.5))), Arr(((V)(450D)), ((V)(92D)), ((V)(0.42))), Arr(((V)(190D)), ((V)(104D)), ((V)(0.4)))), "forEach", ref _mc374[22], Fn((V _arrowThis410, int _argc397, V _a399, V _a400, V _a401, V _a402, V[] _rest398) => {
V g_411 = default;
V x_405 = default;
V y_407 = default;
V k_409 = default;
{ V _t403 = ListOf(_a399);
{ V _t404 = GetIdx(_t403, 0D);
x_405 = _t404; }
{ V _t406 = GetIdx(_t403, 1D);
y_407 = _t406; }
{ V _t408 = GetIdx(_t403, 2D);
k_409 = _t408; }
}
g_411 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[5], _ln[5], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Call(wrap_179, V.Undef, Add(x_405, ((V)(off_177)))))).S(" ").V(y_407).S(") scale(").V(k_409).S(")").End()))), sv_160);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[6], _ln[6], puffs_185, ((V)("#ffffff")), ((V)(0.9))), g_411);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], ((V)("M-44 18H52")), ((V)("#d6ecfe")), ((V)(6D)), ((V)("round"))), g_411);
return default;
}, 1, "", true));
hills_186 = Fn((V _arrowThis428, int _argc412, V yb_418, V y1_419, V y2_420, V st_421, V[] _rest413) => {
double o_429 = 0;
double x0_430 = 0;
JsStrBuf d_431 = null;
V m1_422 = default;
V d1_423 = default;
V m2_424 = default;
V d2_425 = default;
V yEnd_426 = default;
V a_427 = default;
m1_422 = (_argc412 > 4 ? _rest413[0] : V.Undef);
d1_423 = (_argc412 > 5 ? _rest413[1] : V.Undef);
m2_424 = (_argc412 > 6 ? _rest413[2] : V.Undef);
d2_425 = (_argc412 > 7 ? _rest413[3] : V.Undef);
yEnd_426 = (_argc412 > 8 ? _rest413[4] : V.Undef);
a_427 = (_argc412 > 9 ? _rest413[5] : V.Undef);
o_429 = (ToNum(Add(((V)((off_177 % ToNum(st_421)))), st_421)) % ToNum(st_421));
x0_430 = (((-XM_178) - ToNum(st_421)) + o_429);
d_431 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)(x0_430)))).S(" ").V(Call(r2_20, V.Undef, yb_418)).End());
{
V x_432 = default;
x_432 = ((V)(x0_430));
while (true) {
if (!(Le(x_432, Add(W_40, ((V)(XM_178)))))) break;
double u_434 = 0;
u_434 = Round((ToNum(x_432) - off_177));
d_431.S("Q").V(Call(r2_20, V.Undef, Add(x_432, ((V)((ToNum(st_421) / 2D)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y1_419) - ((u_434 * ToNum(m1_422)) % ToNum(d1_423))))))).S(" ").V(Call(r2_20, V.Undef, Add(x_432, st_421))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y2_420) - ((u_434 * ToNum(m2_424)) % ToNum(d2_425)))))));
x_432 = Add(x_432, st_421);
}
}
Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[8], _ln[8], ((V)(JsStrBuf.Begin().S(d_431.Str).S("V").V(Call(r2_20, V.Undef, yEnd_426)).S("H").V(Call(r2_20, V.Undef, ((V)(x0_430)))).S("Z").End()))), a_427), sv_160);
return default;
}, 10, "", true);
Call(hills_186, V.Undef, Add(yF_183, ((V)(6D))), ((V)((ToNum(yF_183) - 22D))), ((V)((ToNum(yF_183) - 12D))), ((V)(14D)), ((V)(37D)), ((V)(23D)), ((V)(53D)), ((V)(11D)), Add(yT_184, ((V)(10D))), Lit(ref _sh[9], _ln[9], ((V)("#8fbf9a")), ((V)(0.75))));
InvokeC(Arr(Arr(((V)(40D)), ((V)(1D))), Arr(((V)(150D)), ((V)(0.8))), Arr(((V)(640D)), ((V)(1.1))), Arr(((V)(745D)), ((V)(0.85)))), "forEach", ref _mc374[23], Fn((V _arrowThis446, int _argc435, V _a437, V _a438, V _a439, V _a440, V[] _rest436) => {
V x_447 = default;
V y_448 = default;
V x0_443 = default;
V k_445 = default;
{ V _t441 = ListOf(_a437);
{ V _t442 = GetIdx(_t441, 0D);
x0_443 = _t442; }
{ V _t444 = GetIdx(_t441, 1D);
k_445 = _t444; }
}
x_447 = Call(r2_20, V.Undef, Call(wrap_179, V.Undef, Add(x0_443, ((V)(off_177)))));
y_448 = Add(yF_183, ((V)(4D)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_447) - (34D * ToNum(k_445)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_448) - (22D * ToNum(k_445))))))).S("L").V(x_447).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_448) - (44D * ToNum(k_445))))))).S("L").V(Add(x_447, ((V)((34D * ToNum(k_445)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_448) - (22D * ToNum(k_445))))))).S("V").V(Call(r2_20, V.Undef, y_448)).S("H").N((ToNum(x_447) - (34D * ToNum(k_445)))).S("Z").End())), ((V)("#c9a596")), ((V)(0.8))), sv_160);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[11], _ln[11], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_447) - (40D * ToNum(k_445)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_448) - (18D * ToNum(k_445))))))).S("L").V(x_447).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_448) - (48D * ToNum(k_445))))))).S("L").V(Add(x_447, ((V)((40D * ToNum(k_445)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_448) - (18D * ToNum(k_445))))))).End())), ((V)("none")), ((V)("#a87a6a")), ((V)(3D)), ((V)(0.8))), sv_160);
return default;
}, 1, "", true));
Call(hills_186, V.Undef, Add(yT_184, ((V)(8D))), ((V)((ToNum(yT_184) - 18D))), ((V)((ToNum(yT_184) - 6D))), ((V)(18D)), ((V)(29D)), ((V)(19D)), ((V)(41D)), ((V)(9D)), Add(yT_184, ((V)(26D))), Lit(ref _sh[12], _ln[12], ((V)("#5f9e5a"))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[13], _ln[13], ((V)((-XM_178))), Call(r2_20, V.Undef, yT_184), Add(W_40, ((V)((2D * XM_178)))), H_41, ((V)("url(#hcLawn)"))), sv_160);
if (!(Truthy(lo_161))) {
{
double i_449 = 0;
i_449 = (-30D);
while (true) {
if (!((i_449 <= 30D))) break;
double x0_451 = 0;
x0_451 = (i_449 * 0.9);
Call(q_167, V.Undef, Arr(Arr(((V)(x0_451)), ((V)((-9D)))), Arr(((V)((x0_451 + 0.45))), ((V)((-9D)))), Arr(((V)((x0_451 + 0.45))), ((V)(GZ_51))), Arr(((V)(x0_451)), ((V)(GZ_51)))), Lit(ref _sh[14], _ln[14], ((V)("#ffffff")), ((V)(0.06))));
i_449++;
}
}
}
Call(q_167, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51))), Arr(((V)(3.5)), ((V)(GZ_51))), Arr(((V)(3.5)), ((V)((GZ_51 - 0.5)))), Arr(((V)((-7D))), ((V)((GZ_51 - 0.5))))), Lit(ref _sh[15], _ln[15], ((V)("url(#hcAO)"))));
Call(q_167, V.Undef, Arr(Arr(((V)((-DW_52))), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)(GZ_51))), Arr(((V)((-DW_52))), ((V)(GZ_51)))), Lit(ref _sh[16], _ln[16], ((V)("url(#hcCon)"))));
if (!(Truthy(lo_161))) {
double y0_452 = 0;
y0_452 = (ToNum(InvokeSpread(GV("Math", ref _ic353[11]), "min", new ArrBuilder().Spread(InvokeC(pad_180, "map", ref _mc374[24], Fn((V _arrowThis460, int _argc453, V c_459, V _a456, V _a457, V _a458, V[] _rest454) => {
return CallT(P0_42, V.Undef, GetI(c_459, 0), GetI(c_459, 1), GetI(c_459, 2)).Get(1);
}, 1, "", true))).V)) - 6D);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[17], _ln[17], ((V)((-XM_178))), Call(r2_20, V.Undef, ((V)(y0_452))), Add(W_40, ((V)((2D * XM_178)))), Call(r2_20, V.Undef, ((V)((ToNum(H_41) - y0_452)))), ((V)("#ffffff")), ((V)("url(#hcGrain)")), ((V)(JsStrBuf.Begin().S("url(#").V(clipId_181).S(")").End())), ((V)(0.9))), sv_160);
}
Call(q_167, V.Undef, Arr(Arr(((V)((-DW_52))), ((V)((-1D)))), Arr(((V)(((-DW_52) + 0.06))), ((V)((-1D)))), Arr(((V)(((-DW_52) + 0.06))), ((V)(GZ_51))), Arr(((V)((-DW_52))), ((V)(GZ_51)))), Lit(ref _sh[18], _ln[18], ((V)("#b8b0a2"))));
Call(q_167, V.Undef, Arr(Arr(((V)((DW_52 - 0.06))), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)(GZ_51))), Arr(((V)((DW_52 - 0.06))), ((V)(GZ_51)))), Lit(ref _sh[19], _ln[19], ((V)("#b8b0a2"))));
InvokeC(Arr(((V)(1.4)), ((V)(3D)), ((V)(4.6)), ((V)(6.2))), "forEach", ref _mc374[25], Fn((V _arrowThis468, int _argc461, V z_467, V _a464, V _a465, V _a466, V[] _rest462) => {
Call(ln_168, V.Undef, Arr(Arr(((V)((-DW_52))), z_467), Arr(((V)(DW_52)), z_467)), Lit(ref _sh[20], _ln[20], ((V)("#a89e90")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.6 * ToNum(Call(kAt_172, V.Undef, ((V)(0D)), z_467))) / 100D))), ((V)(0.5)), ((V)(3D))))));
if (!(Truthy(lo_161))) {
Call(ln_168, V.Undef, Arr(Arr(((V)((-DW_52))), Add(z_467, ((V)(0.03)))), Arr(((V)(DW_52)), Add(z_467, ((V)(0.03))))), Lit(ref _sh[21], _ln[21], ((V)("#f4f0ea")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.2 * ToNum(Call(kAt_172, V.Undef, ((V)(0D)), z_467))) / 100D))), ((V)(0.4)), ((V)(2.4)))), ((V)(0.8))));
}
return default;
}, 1, "", true));
if (!(Truthy(lo_161))) {
Call(ln_168, V.Undef, Arr(Arr(((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)(GZ_51)))), Lit(ref _sh[22], _ln[22], ((V)("#b5ab9c")), ((V)(1D)), ((V)(0.6))));
}
if (!(Truthy(lo_161))) {
Call(ln_168, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(2.3))), Arr(((V)((-1.28))), ((V)(2.55))), Arr(((V)((-1.36))), ((V)(2.8))), Arr(((V)((-1.1))), ((V)(3D)))), Lit(ref _sh[23], _ln[23], ((V)("#8f8578")), ((V)(1.1)), ((V)(0.7))));
Call(ln_168, V.Undef, Arr(Arr(((V)(1.2)), ((V)(5.1))), Arr(((V)(1.36)), ((V)(5.4))), Arr(((V)(1.25)), ((V)(5.7)))), Lit(ref _sh[24], _ln[24], ((V)("#8f8578")), ((V)(0.9)), ((V)(0.6))));
}
if (!(Truthy(lo_161))) {
Tup p_469 = default;
V k_470 = default;
p_469 = CallT(P_57, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(6.9)));
k_470 = p_469.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[25], _ln[25], Call(r2_20, V.Undef, p_469.Get(0)), Call(r2_20, V.Undef, p_469.Get(1)), Call(r2_20, V.Undef, ((V)((0.45 * ToNum(k_470))))), Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_470))))), ((V)("#5a5450")), ((V)(0.22)), ((V)("url(#hcBlur)"))), sv_160);
}
if (!(Truthy(lo_161))) {
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(1.9)), ((V)("#d9883a")), ((V)(20D))), Arr(((V)(1.5)), ((V)(2.4)), ((V)("#c8642e")), ((V)((-30D)))), Arr(((V)((-0.4))), ((V)(4D)), ((V)("#e0a040")), ((V)(60D))), Arr(((V)(1.1)), ((V)(0.8)), ((V)("#c8642e")), ((V)(10D))), Arr(((V)((-1.6))), ((V)(5.6)), ((V)("#d9883a")), ((V)((-50D))))), "forEach", ref _mc374[26], Fn((V _arrowThis486, int _argc471, V _a473, V _a474, V _a475, V _a476, V[] _rest472) => {
Tup p_487 = default;
double k_488 = 0;
V x_479 = default;
V z_481 = default;
V c_483 = default;
V r_485 = default;
{ V _t477 = ListOf(_a473);
{ V _t478 = GetIdx(_t477, 0D);
x_479 = _t478; }
{ V _t480 = GetIdx(_t477, 1D);
z_481 = _t480; }
{ V _t482 = GetIdx(_t477, 2D);
c_483 = _t482; }
{ V _t484 = GetIdx(_t477, 3D);
r_485 = _t484; }
}
if (LtN(CallT(toC_55, V.Undef, x_479, z_481).Get(1), (NEAR_162 + 0.4))) {
return default;
}
p_487 = CallT(P_57, V.Undef, x_479, ((V)(0D)), z_481);
k_488 = (ToNum(p_487.Get(2)) / 100D);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[26], _ln[26], ((V)("M0 -6Q5 -2 0 6Q-5 -2 0 -6Z")), c_483, ((V)(0.85)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, p_487.Get(0))).S(" ").V(Call(r2_20, V.Undef, p_487.Get(1))).S(") rotate(").V(r_485).S(") scale(").V(Call(r2_20, V.Undef, ((V)((k_488 * 1.4))))).S(" ").V(Call(r2_20, V.Undef, ((V)((k_488 * 0.7))))).S(")").End()))), sv_160);
return default;
}, 1, "", true));
}
pa_187 = Lit(ref _sh[27], _ln[27], ((V)("#ffffff")), ((V)(2.4)), ((V)(0.82)), ((V)("round")));
Call(ln_168, V.Undef, Arr(Arr(((V)((-0.9))), ((V)((BZ_49 - 0.02)))), Arr(((V)((-0.9))), ((V)(2.3))), Arr(((V)(0.9)), ((V)(2.3))), Arr(((V)(0.9)), ((V)((BZ_49 - 0.02))))), pa_187);
Call(ln_168, V.Undef, Arr(Arr(((V)(((-DW_52) + 0.08))), ((V)(BZ_49))), Arr(((V)((DW_52 - 0.08))), ((V)(BZ_49)))), pa_187);
{
V pts_489 = default;
V p2_490 = default;
pts_489 = Arr();
{
double i_491 = 0;
i_491 = 0D;
while (true) {
if (!((i_491 <= 24D))) break;
double a_493 = 0;
a_493 = ((System.Math.PI * i_491) / 24D);
PushC(pts_489, ref _mc374[27], Arr(((V)((FdLibm.Cos(a_493) * 0.9))), ((V)((2.3 - (FdLibm.Sin(a_493) * 0.9))))));
i_491++;
}
}
Call(ln_168, V.Undef, pts_489, pa_187);
p2_490 = Arr();
{
double i_494 = 0;
i_494 = 0D;
while (true) {
if (!((i_494 <= 24D))) break;
double a_496 = 0;
a_496 = ((System.Math.PI * i_494) / 24D);
PushC(p2_490, ref _mc374[28], Arr(((V)((FdLibm.Cos(a_496) * 0.9))), ((V)((2.3 + (FdLibm.Sin(a_496) * 0.9))))));
i_494++;
}
}
Call(ln_168, V.Undef, p2_490, Object_assign(NewObj(0).V, pa_187, Lit(ref _sh[28], _ln[28], ((V)("5 6")), ((V)(0.6)))));
}
{
V pts_497 = default;
double R_498 = 0;
pts_497 = Arr();
R_498 = 3.6;
PushC(pts_497, ref _mc374[29], Arr(((V)((-R_498))), ((V)(BZ_49))));
{
double i_499 = 0;
i_499 = 0D;
while (true) {
if (!((i_499 <= 48D))) break;
double a_501 = 0;
a_501 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_499) / 48D));
PushC(pts_497, ref _mc374[30], Arr(((V)((FdLibm.Sin(a_501) * R_498))), ((V)((RZ_48 - (FdLibm.Cos(a_501) * R_498))))));
i_499++;
}
}
PushC(pts_497, ref _mc374[31], Arr(((V)(R_498)), ((V)(BZ_49))));
Call(ln_168, V.Undef, pts_497, pa_187);
}
fence_188 = Fn((V _arrowThis512, int _argc502, V x0_508, V z0_509, V x1_510, V z1_511, V[] _rest503) => {
double n_513 = 0;
n_513 = Max(1D, Round((Hypot((ToNum(x1_510) - ToNum(x0_508)), (ToNum(z1_511) - ToNum(z0_509))) / 2D)));
{
double i_514 = 0;
i_514 = 0D;
while (true) {
if (!((i_514 < n_513))) break;
V ax_516 = default;
V az_517 = default;
V bx_518 = default;
V bz_519 = default;
ax_516 = Add(x0_508, ((V)((((ToNum(x1_510) - ToNum(x0_508)) * i_514) / n_513))));
az_517 = Add(z0_509, ((V)((((ToNum(z1_511) - ToNum(z0_509)) * i_514) / n_513))));
bx_518 = Add(x0_508, ((V)((((ToNum(x1_510) - ToNum(x0_508)) * (i_514 + 1D)) / n_513))));
bz_519 = Add(z0_509, ((V)((((ToNum(z1_511) - ToNum(z0_509)) * (i_514 + 1D)) / n_513))));
Call(prop_175, V.Undef, ((V)((ToNum(Add(ax_516, bx_518)) / 2D))), ((V)((ToNum(Add(az_517, bz_519)) / 2D))), Fn((V _arrowThis526, int _argc520, V _a522, V _a523, V _a524, V _a525, V[] _rest521) => {
double m_527 = 0;
V g_528 = default;
Call(q_167, V.Undef, Arr(Arr(ax_516, az_517, ((V)(0D))), Arr(bx_518, bz_519, ((V)(0D))), Arr(bx_518, bz_519, ((V)(1.7))), Arr(ax_516, az_517, ((V)(1.7)))), Lit(ref _sh[29], _ln[29], ((V)("#e9d8bd"))));
m_527 = (Truthy(lo_161) ? (-1D) : Round((Hypot((ToNum(bx_518) - ToNum(ax_516)), (ToNum(bz_519) - ToNum(az_517))) / 0.36)));
g_528 = (Truthy(lo_161) ? V.Null : Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)("#cdb796")), ((V)(1D))), sv_160));
{
double j_529 = 0;
j_529 = 0D;
while (true) {
if (!((j_529 <= m_527))) break;
V x_531 = default;
V z_532 = default;
x_531 = Add(ax_516, ((V)((((ToNum(bx_518) - ToNum(ax_516)) * j_529) / m_527))));
z_532 = Add(az_517, ((V)((((ToNum(bz_519) - ToNum(az_517)) * j_529) / m_527))));
Call(ln_168, V.Undef, Arr(Arr(x_531, z_532, ((V)(0D))), Arr(x_531, z_532, ((V)(1.72)))), NewObj(0).V, g_528);
j_529++;
}
}
Call(ln_168, V.Undef, Arr(Arr(ax_516, az_517, ((V)(1.3))), Arr(bx_518, bz_519, ((V)(1.3)))), Lit(ref _sh[31], _ln[31], ((V)("#cdb796")), ((V)(1.6))));
Call(ln_168, V.Undef, Arr(Arr(ax_516, az_517, ((V)(1.7))), Arr(bx_518, bz_519, ((V)(1.7)))), Lit(ref _sh[32], _ln[32], ((V)("#fff4e0")), ((V)(2D))));
return default;
}, 0, "", true));
i_514++;
}
}
return default;
}, 4, "", true);
Call(fence_188, V.Undef, ((V)((-16D))), ((V)((GZ_51 + 0.4))), ((V)((-7D))), ((V)((GZ_51 + 0.4))));
Call(fence_188, V.Undef, ((V)(3.5)), ((V)((GZ_51 + 0.4))), ((V)(16D)), ((V)((GZ_51 + 0.4))));
Call(fence_188, V.Undef, ((V)((-16D))), ((V)((-9D))), ((V)((-16D))), ((V)((GZ_51 + 0.4))));
Call(fence_188, V.Undef, ((V)(16D)), ((V)((-9D))), ((V)(16D)), ((V)((GZ_51 + 0.4))));
InvokeC(Arr(Arr(((V)((-11.5))), ((V)((GZ_51 + 2.2))), ((V)(1.15))), Arr(((V)((-7.8))), ((V)((GZ_51 + 3.4))), ((V)(0.9))), Arr(((V)(7.2)), ((V)((GZ_51 + 2.6))), ((V)(1.2))), Arr(((V)(11.8)), ((V)((GZ_51 + 1.6))), ((V)(0.95)))), "forEach", ref _mc374[33], Fn((V _arrowThis546, int _argc533, V _a535, V _a536, V _a537, V _a538, V[] _rest534) => {
V x_541 = default;
V z_543 = default;
V kk_545 = default;
{ V _t539 = ListOf(_a535);
{ V _t540 = GetIdx(_t539, 0D);
x_541 = _t540; }
{ V _t542 = GetIdx(_t539, 1D);
z_543 = _t542; }
{ V _t544 = GetIdx(_t539, 2D);
kk_545 = _t544; }
}
return Call(prop_175, V.Undef, x_541, z_543, Fn((V _arrowThis553, int _argc547, V _a549, V _a550, V _a551, V _a552, V[] _rest548) => {
MC[] _mc572 = _mc;
Tup p_554 = default;
double k_555 = 0;
p_554 = CallT(P_57, V.Undef, x_541, ((V)(0D)), z_543);
k_555 = (ToNum(p_554.Get(2)) * ToNum(kk_545));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[33], _ln[33], Call(r2_20, V.Undef, ((V)((ToNum(p_554.Get(0)) - (0.12 * k_555))))), Call(r2_20, V.Undef, ((V)((ToNum(p_554.Get(1)) - (2.2 * k_555))))), Call(r2_20, V.Undef, ((V)((0.24 * k_555)))), Call(r2_20, V.Undef, ((V)((2.2 * k_555)))), ((V)("#7a5034"))), sv_160);
InvokeC(Arr(Arr(((V)((-0.7))), ((V)((-2.4))), ((V)(0.75)), ((V)("#4f9a3e"))), Arr(((V)(0.6)), ((V)((-2.5))), ((V)(0.8)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-3.2))), ((V)(0.9)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.7))), ((V)(0.55)), ((V)("#66b456")))), "forEach", ref _mc572[32], Fn((V _arrowThis571, int _argc556, V _a558, V _a559, V _a560, V _a561, V[] _rest557) => {
V a_564 = default;
V b_566 = default;
V r_568 = default;
V c_570 = default;
{ V _t562 = ListOf(_a558);
{ V _t563 = GetIdx(_t562, 0D);
a_564 = _t563; }
{ V _t565 = GetIdx(_t562, 1D);
b_566 = _t565; }
{ V _t567 = GetIdx(_t562, 2D);
r_568 = _t567; }
{ V _t569 = GetIdx(_t562, 3D);
c_570 = _t569; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[34], _ln[34], Call(r2_20, V.Undef, Add(p_554.Get(0), ((V)((ToNum(a_564) * k_555))))), Call(r2_20, V.Undef, Add(p_554.Get(1), ((V)((ToNum(b_566) * k_555))))), Call(r2_20, V.Undef, ((V)((ToNum(r_568) * k_555)))), c_570), sv_160);
}, 1, "", true));
return default;
}, 0, "", true));
}, 1, "", true));
Call(prop_175, V.Undef, ((V)((-1.75))), ((V)(GZ_51)), Fn((V _arrowThis579, int _argc573, V _a575, V _a576, V _a577, V _a578, V[] _rest574) => {
MC[] _mc595 = _mc;
InvokeC(Arr(Arr(((V)(3.5)), ((V)(1D))), Arr(((V)((-7D))), ((V)((-1D))))), "forEach", ref _mc595[34], Fn((V _arrowThis591, int _argc580, V _a582, V _a583, V _a584, V _a585, V[] _rest581) => {
V g_592 = default;
V x_588 = default;
V sd_590 = default;
{ V _t586 = ListOf(_a582);
{ V _t587 = GetIdx(_t586, 0D);
x_588 = _t587; }
{ V _t589 = GetIdx(_t586, 1D);
sd_590 = _t589; }
}
if ((((ToNum(cam_176.Get(0)) - ToNum(x_588)) * ToNum(sd_590)) <= 0.05)) {
return default;
}
Call(q_167, V.Undef, Arr(Arr(x_588, ((V)(GZ_51)), ((V)(0D))), Arr(x_588, ((V)((GZ_51 + 6.4))), ((V)(0D))), Arr(x_588, ((V)((GZ_51 + 6.4))), ((V)(2.75))), Arr(x_588, ((V)((GZ_51 + 3.2))), ((V)(4.1))), Arr(x_588, ((V)(GZ_51)), ((V)(2.75)))), Lit(ref _sh[35], _ln[35], ((V)("#eadcc4"))));
g_592 = (Truthy(lo_161) ? V.Null : Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[36], _ln[36], ((V)("#d6c6aa")), ((V)(0.8)), ((V)(0.9))), sv_160));
if (Truthy(g_592)) {
{
double y_593 = 0;
y_593 = 0.25;
while (true) {
if (!((y_593 < 2.7))) break;
Call(ln_168, V.Undef, Arr(Arr(x_588, ((V)(GZ_51)), ((V)(y_593))), Arr(x_588, ((V)((GZ_51 + 6.4))), ((V)(y_593)))), NewObj(0).V, g_592);
y_593 = (y_593 + 0.24);
}
}
}
Call(q_167, V.Undef, Arr(Arr(x_588, ((V)(GZ_51)), ((V)(0D))), Arr(x_588, ((V)((GZ_51 + 6.4))), ((V)(0D))), Arr(x_588, ((V)((GZ_51 + 6.4))), ((V)(0.16))), Arr(x_588, ((V)(GZ_51)), ((V)(0.16)))), Lit(ref _sh[37], _ln[37], ((V)("#b5ab9e"))));
return default;
}, 1, "", true));
Call(q_167, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(2.75))), Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(2.75)))), Lit(ref _sh[38], _ln[38], ((V)("url(#hcWall)"))));
if (!(Truthy(lo_161))) {
V g_596 = default;
g_596 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[39], _ln[39], ((V)("#dccdb3")), ((V)(0.8)), ((V)(0.9))), sv_160);
{
double y_597 = 0;
y_597 = 0.25;
while (true) {
if (!((y_597 < 2.7))) break;
Call(ln_168, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(y_597))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(y_597)))), NewObj(0).V, g_596);
y_597 = (y_597 + 0.24);
}
}
}
Call(q_167, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(0.16))), Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(0.16)))), Lit(ref _sh[40], _ln[40], ((V)("#bdb3a6"))));
Call(q_167, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_51 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_51 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_51 + 3.2))), ((V)(4.1))), Arr(((V)((-7.2))), ((V)((GZ_51 + 3.2))), ((V)(4.1)))), Lit(ref _sh[41], _ln[41], ((V)("url(#hcRoof)"))));
if (!(Truthy(lo_161))) {
V g_599 = default;
g_599 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[42], _ln[42], ((V)("#8a4434")), ((V)(0.9)), ((V)(0.55))), sv_160);
{
double f_600 = 0;
f_600 = 0.14;
while (true) {
if (!((f_600 < 1D))) break;
Call(ln_168, V.Undef, Arr(Arr(((V)((-7.1))), ((V)(((GZ_51 - 0.15) + (3.35 * f_600)))), ((V)((2.72 + (1.38 * f_600))))), Arr(((V)(3.6)), ((V)(((GZ_51 - 0.15) + (3.35 * f_600)))), ((V)((2.72 + (1.38 * f_600)))))), NewObj(0).V, g_599);
f_600 = (f_600 + 0.16);
}
}
}
Call(ln_168, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_51 + 3.2))), ((V)(4.1))), Arr(((V)(3.7)), ((V)((GZ_51 + 3.2))), ((V)(4.1)))), Lit(ref _sh[43], _ln[43], ((V)("#8a4434")), ((V)(2.2))));
Call(ln_168, V.Undef, Arr(Arr(((V)(3.7)), ((V)((GZ_51 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_51 + 3.2))), ((V)(4.1)))), Lit(ref _sh[44], _ln[44], ((V)("#8a4434")), ((V)(1.6))));
Call(ln_168, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_51 - 0.15))), ((V)(2.72))), Arr(((V)((-7.2))), ((V)((GZ_51 + 3.2))), ((V)(4.1)))), Lit(ref _sh[45], _ln[45], ((V)("#8a4434")), ((V)(1.6))));
Call(q_167, V.Undef, Arr(Arr(((V)((-7.2))), ((V)(GZ_51)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_51)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_51)), ((V)(2.76))), Arr(((V)((-7.2))), ((V)(GZ_51)), ((V)(2.76)))), Lit(ref _sh[46], _ln[46], ((V)("#e7e2d8"))));
Call(wr_170, V.Undef, ((V)((-7D))), ((V)(2.5)), ((V)(3.5)), ((V)(2.68)), Lit(ref _sh[47], _ln[47], ((V)("#3a2a3a")), ((V)(0.08))));
Call(q_167, V.Undef, Arr(Arr(((V)((-1.9))), ((V)(GZ_51)), ((V)(2.7))), Arr(((V)(1.9)), ((V)(GZ_51)), ((V)(2.7))), Arr(((V)(0D)), ((V)(GZ_51)), ((V)(4.05)))), Lit(ref _sh[48], _ln[48], ((V)("#f6eedf")), ((V)("#dccdb3")), ((V)(1D))));
{
Tup a_602 = default;
Tup b_603 = default;
Tup c_604 = default;
a_602 = CallT(wp_169, V.Undef, ((V)((-2.05))), ((V)(2.62)));
b_603 = CallT(wp_169, V.Undef, ((V)(0D)), ((V)(4.2)));
c_604 = CallT(wp_169, V.Undef, ((V)(2.05)), ((V)(2.62)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_602.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_602.Get(1))).S("L").V(Call(r2_20, V.Undef, b_603.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_603.Get(1))).S("L").V(Call(r2_20, V.Undef, c_604.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_604.Get(1))).End())), ((V)("none")), ((V)("#9a4e3e")), ((V)(4.5)), ((V)("round"))), sv_160);
}
if (!(Truthy(lo_161))) {
Tup v_605 = default;
v_605 = CallT(wp_169, V.Undef, ((V)(0D)), ((V)(3.35)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[50], _ln[50], Call(r2_20, V.Undef, v_605.Get(0)), Call(r2_20, V.Undef, v_605.Get(1)), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(k0_171))))), ((V)("#e4d6bf")), ((V)("#c9b89c")), ((V)(1D))), sv_160);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[51], _ln[51], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(v_605.Get(0)) - (0.16 * ToNum(k0_171))))))).S(" ").V(Call(r2_20, V.Undef, v_605.Get(1))).S("H").V(Call(r2_20, V.Undef, Add(v_605.Get(0), ((V)((0.16 * ToNum(k0_171))))))).S("M").V(Call(r2_20, V.Undef, v_605.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(v_605.Get(1)) - (0.16 * ToNum(k0_171))))))).S("V").V(Call(r2_20, V.Undef, Add(v_605.Get(1), ((V)((0.16 * ToNum(k0_171))))))).End())), ((V)("#c9b89c")), ((V)(1D))), sv_160);
}
Call(wr_170, V.Undef, ((V)(3.18)), ((V)(0.1)), ((V)(3.3)), ((V)(2.7)), Lit(ref _sh[52], _ln[52], ((V)("#e2ddd2")), ((V)("#c9c2b4")), ((V)(0.6))));
Call(wr_170, V.Undef, ((V)((-1.35))), ((V)(0D)), ((V)(1.35)), ((V)(2.22)), Lit(ref _sh[53], _ln[53], ((V)("#e6dccb"))));
Call(wr_170, V.Undef, ((V)((-1.25))), ((V)(0D)), ((V)(1.25)), ((V)(2.12)), Lit(ref _sh[54], _ln[54], ((V)("url(#hcDoor)"))));
{
double r_606 = 0;
r_606 = 0D;
while (true) {
if (!((r_606 < 4D))) break;
double y0_608 = 0;
double y1_609 = 0;
y0_608 = (r_606 * 0.53);
y1_609 = (y0_608 + 0.53);
if (Truthy((lo_161 is var _t610 && !Truthy(_t610) ? _t610 : ((r_606 < 3D) ? V.True : V.False)))) {
goto _cont607;
}
if (!(Truthy(lo_161))) {
Call(ln_168, V.Undef, Arr(Arr(((V)((-1.25))), ((V)(GZ_51)), ((V)(y1_609))), Arr(((V)(1.25)), ((V)(GZ_51)), ((V)(y1_609)))), Lit(ref _sh[55], _ln[55], ((V)("#d3c8b4")), ((V)(1.2))));
}
{
double c_611 = 0;
c_611 = 0D;
while (true) {
if (!((c_611 < 4D))) break;
double x0_613 = 0;
x0_613 = ((-1.18) + (c_611 * 0.6));
if ((r_606 == 3D)) {
Call(wr_170, V.Undef, ((V)((x0_613 + 0.05))), ((V)((y0_608 + 0.14))), ((V)((x0_613 + 0.5))), ((V)((y0_608 + 0.42))), Lit(ref _sh[56], _ln[56], ((V)("url(#hcGlass)")), ((V)("#cfc4b0")), ((V)(1D))));
} else {
Call(wr_170, V.Undef, ((V)((x0_613 + 0.05))), ((V)((y0_608 + 0.1))), ((V)((x0_613 + 0.5))), ((V)((y0_608 + 0.42))), Lit(ref _sh[57], _ln[57], ((V)("none")), ((V)("#d8cdb9")), ((V)(1D))));
}
c_611++;
}
}
_cont607: ;
r_606++;
}
}
if (!(Truthy(lo_161))) {
Call(wr_170, V.Undef, ((V)((-0.16))), ((V)(0.5)), ((V)(0.16)), ((V)(0.55)), Lit(ref _sh[58], _ln[58], ((V)("#9a9488")), ((V)(1D))));
}
Call(wr_170, V.Undef, ((V)((-2.45))), ((V)(0D)), ((V)((-1.75))), ((V)(2.08)), Lit(ref _sh[59], _ln[59], ((V)("#7fa3c4"))));
Call(wr_170, V.Undef, ((V)((-2.4))), ((V)(0D)), ((V)((-1.8))), ((V)(2.03)), Lit(ref _sh[60], _ln[60], ((V)("#8fb2d2"))));
Call(wr_170, V.Undef, ((V)((-2.3))), ((V)(1.3)), ((V)((-1.9))), ((V)(1.9)), Lit(ref _sh[61], _ln[61], ((V)("url(#hcGlass)"))));
{
Tup k_614 = default;
k_614 = CallT(wp_169, V.Undef, ((V)((-1.88))), ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[62], _ln[62], Call(r2_20, V.Undef, k_614.Get(0)), Call(r2_20, V.Undef, k_614.Get(1)), ((V)(1.6)), ((V)("#e6c060"))), sv_160);
}
Call(wr_170, V.Undef, ((V)((-4.9))), ((V)(0.95)), ((V)((-3.5))), ((V)(2.05)), Lit(ref _sh[63], _ln[63], ((V)("#ffffff"))));
Call(wr_170, V.Undef, ((V)((-4.83))), ((V)(1.02)), ((V)((-3.57))), ((V)(1.98)), Lit(ref _sh[64], _ln[64], ((V)("url(#hcGlass)"))));
Call(ln_168, V.Undef, Arr(Arr(((V)((-4.2))), ((V)(GZ_51)), ((V)(1.02))), Arr(((V)((-4.2))), ((V)(GZ_51)), ((V)(1.98)))), Lit(ref _sh[65], _ln[65], ((V)("#ffffff")), ((V)(1.6))));
Call(ln_168, V.Undef, Arr(Arr(((V)((-4.83))), ((V)(GZ_51)), ((V)(1.5))), Arr(((V)((-3.57))), ((V)(GZ_51)), ((V)(1.5)))), Lit(ref _sh[66], _ln[66], ((V)("#ffffff")), ((V)(1.6))));
Call(wr_170, V.Undef, ((V)((-5.25))), ((V)(0.95)), ((V)((-4.95))), ((V)(2.05)), Lit(ref _sh[67], _ln[67], ((V)("#6f8fb0"))));
Call(wr_170, V.Undef, ((V)((-3.45))), ((V)(0.95)), ((V)((-3.15))), ((V)(2.05)), Lit(ref _sh[68], _ln[68], ((V)("#6f8fb0"))));
Call(wr_170, V.Undef, ((V)((-4.95))), ((V)(0.8)), ((V)((-3.45))), ((V)(0.95)), Lit(ref _sh[69], _ln[69], ((V)("#a8764a"))));
if (!(Truthy(lo_161))) {
InvokeC(Arr(Arr(((V)((-4.8))), ((V)("#ff6f91"))), Arr(((V)((-4.55))), ((V)("#ffd84a"))), Arr(((V)((-4.3))), ((V)("#ff9fd0"))), Arr(((V)((-4.05))), ((V)("#ffffff"))), Arr(((V)((-3.8))), ((V)("#ff6f91"))), Arr(((V)((-3.6))), ((V)("#ffd84a")))), "forEach", ref _mc595[35], Fn((V _arrowThis626, int _argc615, V _a617, V _a618, V _a619, V _a620, V[] _rest616) => {
Tup p_627 = default;
V x_623 = default;
V col_625 = default;
{ V _t621 = ListOf(_a617);
{ V _t622 = GetIdx(_t621, 0D);
x_623 = _t622; }
{ V _t624 = GetIdx(_t621, 1D);
col_625 = _t624; }
}
p_627 = CallT(wp_169, V.Undef, x_623, ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[70], _ln[70], Call(r2_20, V.Undef, p_627.Get(0)), Call(r2_20, V.Undef, p_627.Get(1)), ((V)(2.4)), ((V)("#5fa84c"))), sv_160);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[71], _ln[71], Call(r2_20, V.Undef, p_627.Get(0)), Call(r2_20, V.Undef, ((V)((ToNum(p_627.Get(1)) - 1.5)))), ((V)(1.7)), col_625), sv_160);
return default;
}, 1, "", true));
}
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc595[36], Fn((V _arrowThis635, int _argc628, V x_634, V _a631, V _a632, V _a633, V[] _rest629) => {
Tup p_636 = default;
p_636 = CallT(wp_169, V.Undef, x_634, ((V)(1.95)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[72], _ln[72], Call(r2_20, V.Undef, ((V)((ToNum(p_636.Get(0)) - 2.2)))), Call(r2_20, V.Undef, ((V)((ToNum(p_636.Get(1)) - 4D)))), ((V)(4.4)), ((V)(7D)), ((V)(1.4)), ((V)("#3a3a44"))), sv_160);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[73], _ln[73], Call(r2_20, V.Undef, ((V)((ToNum(p_636.Get(0)) - 1.4)))), Call(r2_20, V.Undef, ((V)((ToNum(p_636.Get(1)) - 3D)))), ((V)(2.8)), ((V)(4.6)), ((V)(0.8)), ((V)("#fff2c4"))), sv_160);
return default;
}, 1, "", true));
return default;
}, 0, "", true));
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc374[39], Fn((V _arrowThis644, int _argc637, V x_643, V _a640, V _a641, V _a642, V[] _rest638) => {
return Call(prop_175, V.Undef, x_643, ((V)((GZ_51 - 0.25))), Fn((V _arrowThis651, int _argc645, V _a647, V _a648, V _a649, V _a650, V[] _rest646) => {
MC[] _mc668 = _mc;
Tup p_652 = default;
V k_653 = default;
p_652 = CallT(P_57, V.Undef, x_643, ((V)(0D)), ((V)((GZ_51 - 0.25))));
k_653 = p_652.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[74], _ln[74], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_652.Get(0)) - (0.16 * ToNum(k_653))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_652.Get(1)) - (0.3 * ToNum(k_653))))))).S("L").V(Call(r2_20, V.Undef, Add(p_652.Get(0), ((V)((0.16 * ToNum(k_653))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_652.Get(1)) - (0.3 * ToNum(k_653))))))).S("L").V(Call(r2_20, V.Undef, Add(p_652.Get(0), ((V)((0.12 * ToNum(k_653))))))).S(" ").V(Call(r2_20, V.Undef, p_652.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_652.Get(0)) - (0.12 * ToNum(k_653))))))).S(" ").V(Call(r2_20, V.Undef, p_652.Get(1))).S("Z").End())), ((V)("#c96a44"))), sv_160);
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.42))), ((V)(0.14))), Arr(((V)(0.08)), ((V)((-0.46))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.55))), ((V)(0.13)))), "forEach", ref _mc668[37], Fn((V _arrowThis667, int _argc654, V _a656, V _a657, V _a658, V _a659, V[] _rest655) => {
V a_662 = default;
V b_664 = default;
V r_666 = default;
{ V _t660 = ListOf(_a656);
{ V _t661 = GetIdx(_t660, 0D);
a_662 = _t661; }
{ V _t663 = GetIdx(_t660, 1D);
b_664 = _t663; }
{ V _t665 = GetIdx(_t660, 2D);
r_666 = _t665; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[75], _ln[75], Call(r2_20, V.Undef, Add(p_652.Get(0), ((V)((ToNum(a_662) * ToNum(k_653)))))), Call(r2_20, V.Undef, Add(p_652.Get(1), ((V)((ToNum(b_664) * ToNum(k_653)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_666) * ToNum(k_653))))), ((V)("#58a64a"))), sv_160);
}, 1, "", true));
if (!(Truthy(lo_161))) {
InvokeC(Arr(Arr(((V)((-0.08))), ((V)((-0.5)))), Arr(((V)(0.07)), ((V)((-0.56)))), Arr(((V)(0.02)), ((V)((-0.44))))), "forEach", ref _mc668[38], Fn((V _arrowThis681, int _argc669, V _a671, V i_675, V _a673, V _a674, V[] _rest670) => {
V a_678 = default;
V b_680 = default;
{ V _t676 = ListOf(_a671);
{ V _t677 = GetIdx(_t676, 0D);
a_678 = _t677; }
{ V _t679 = GetIdx(_t676, 1D);
b_680 = _t679; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[76], _ln[76], Call(r2_20, V.Undef, Add(p_652.Get(0), ((V)((ToNum(a_678) * ToNum(k_653)))))), Call(r2_20, V.Undef, Add(p_652.Get(1), ((V)((ToNum(b_680) * ToNum(k_653)))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_653))))), GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_675)), sv_160);
}, 2, "", true));
}
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-4.5))), ((V)((-16D)))), Arr(((V)(4.5)), ((V)(16D)))), "forEach", ref _mc374[41], Fn((V _arrowThis693, int _argc682, V _a684, V _a685, V _a686, V _a687, V[] _rest683) => {
V x0_690 = default;
V x1_692 = default;
{ V _t688 = ListOf(_a684);
{ V _t689 = GetIdx(_t688, 0D);
x0_690 = _t689; }
{ V _t691 = GetIdx(_t688, 1D);
x1_692 = _t691; }
}
{
double x_694 = 0;
x_694 = Min(ToNum(x0_690), ToNum(x1_692));
while (true) {
if (!((x_694 < Max(ToNum(x0_690), ToNum(x1_692))))) break;
double x2_696 = 0;
x2_696 = (x_694 + 0.2);
Call(prop_175, V.Undef, ((V)(x2_696)), ((V)((GZ_51 - 0.35))), Fn((V _arrowThis703, int _argc697, V _a699, V _a700, V _a701, V _a702, V[] _rest698) => {
MC[] _mc722 = _mc;
Tup p_704 = default;
V k_705 = default;
V g_706 = default;
p_704 = CallT(P_57, V.Undef, ((V)(x2_696)), ((V)(0D)), ((V)((GZ_51 - 0.35))));
k_705 = p_704.Get(2);
g_706 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, sv_160);
InvokeC(Arr(Arr(((V)((-0.24))), ((V)((-0.34))), ((V)(0.3))), Arr(((V)(0.04)), ((V)((-0.46))), ((V)(0.34))), Arr(((V)(0.26)), ((V)((-0.32))), ((V)(0.28)))), "forEach", ref _mc722[40], Fn((V _arrowThis721, int _argc707, V _a709, V i_713, V _a711, V _a712, V[] _rest708) => {
V a_716 = default;
V b_718 = default;
V r_720 = default;
{ V _t714 = ListOf(_a709);
{ V _t715 = GetIdx(_t714, 0D);
a_716 = _t715; }
{ V _t717 = GetIdx(_t714, 1D);
b_718 = _t717; }
{ V _t719 = GetIdx(_t714, 2D);
r_720 = _t719; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[77], _ln[77], Call(r2_20, V.Undef, Add(p_704.Get(0), ((V)((ToNum(a_716) * ToNum(k_705)))))), Call(r2_20, V.Undef, Add(p_704.Get(1), ((V)((ToNum(b_718) * ToNum(k_705)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_720) * ToNum(k_705))))), ((V)((SEqN(i_713, 1D) ? "#5aa24c" : "#4c9140")))), g_706);
}, 2, "", true));
if (!(Truthy(lo_161))) {
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[78], _ln[78], Call(r2_20, V.Undef, ((V)((ToNum(p_704.Get(0)) - (0.05 * ToNum(k_705)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_704.Get(1)) - (0.6 * ToNum(k_705)))))), Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_705))))), ((V)("#7cc46a")), ((V)(0.7))), g_706);
}
return default;
}, 0, "", true));
x_694 = (x_694 + 0.42);
}
}
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(5.6)), ((V)(6.5))), Arr(((V)((-5.8))), ((V)(5.6))), Arr(((V)((-12.4))), ((V)(2.2))), Arr(((V)(12.6)), ((V)(0.6))), Arr(((V)((-10.6))), ((V)((-4.4)))), Arr(((V)(11.2)), ((V)((-5.4)))), Arr(((V)((-13.4))), ((V)((-1.4)))), Arr(((V)(13.2)), ((V)(4.6)))), "forEach", ref _mc374[43], Fn((V _arrowThis734, int _argc723, V _a725, V _a726, V _a727, V _a728, V[] _rest724) => {
V tx_731 = default;
V tz_733 = default;
{ V _t729 = ListOf(_a725);
{ V _t730 = GetIdx(_t729, 0D);
tx_731 = _t730; }
{ V _t732 = GetIdx(_t729, 1D);
tz_733 = _t732; }
}
return Call(prop_175, V.Undef, tx_731, tz_733, Fn((V _arrowThis741, int _argc735, V _a737, V _a738, V _a739, V _a740, V[] _rest736) => {
MC[] _mc760 = _mc;
Tup p_742 = default;
V k_743 = default;
p_742 = CallT(P_57, V.Undef, tx_731, ((V)(0D)), tz_733);
k_743 = p_742.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[79], _ln[79], Call(r2_20, V.Undef, ((V)((ToNum(p_742.Get(0)) - (0.4 * ToNum(k_743)))))), Call(r2_20, V.Undef, Add(p_742.Get(1), ((V)((0.05 * ToNum(k_743)))))), Call(r2_20, V.Undef, ((V)((1.1 * ToNum(k_743))))), Call(r2_20, V.Undef, ((V)((0.25 * ToNum(k_743))))), ((V)("#2a4a20")), ((V)(0.25))), sv_160);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[80], _ln[80], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_742.Get(0)) - (0.1 * ToNum(k_743))))))).S(" ").V(Call(r2_20, V.Undef, p_742.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_742.Get(0)) - (0.06 * ToNum(k_743))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_742.Get(1)) - (2D * ToNum(k_743))))))).S("L").V(Call(r2_20, V.Undef, Add(p_742.Get(0), ((V)((0.06 * ToNum(k_743))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_742.Get(1)) - (2D * ToNum(k_743))))))).S("L").V(Call(r2_20, V.Undef, Add(p_742.Get(0), ((V)((0.12 * ToNum(k_743))))))).S(" ").V(Call(r2_20, V.Undef, p_742.Get(1))).S("Z").End())), ((V)("#7a5034"))), sv_160);
InvokeC(Arr(Arr(((V)((-0.6))), ((V)((-2.2))), ((V)(0.62)), ((V)("#4f9a3e"))), Arr(((V)(0.55)), ((V)((-2.3))), ((V)(0.66)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-2.9))), ((V)(0.75)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.3))), ((V)(0.5)), ((V)("#66b456"))), Arr(((V)(0.35)), ((V)((-3.2))), ((V)(0.48)), ((V)("#66b456"))), Arr(((V)(0.1)), ((V)((-2.5))), ((V)(0.6)), ((V)("#5aa84a")))), "forEach", ref _mc760[42], Fn((V _arrowThis759, int _argc744, V _a746, V _a747, V _a748, V _a749, V[] _rest745) => {
V a_752 = default;
V b_754 = default;
V r_756 = default;
V c_758 = default;
{ V _t750 = ListOf(_a746);
{ V _t751 = GetIdx(_t750, 0D);
a_752 = _t751; }
{ V _t753 = GetIdx(_t750, 1D);
b_754 = _t753; }
{ V _t755 = GetIdx(_t750, 2D);
r_756 = _t755; }
{ V _t757 = GetIdx(_t750, 3D);
c_758 = _t757; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[81], _ln[81], Call(r2_20, V.Undef, Add(p_742.Get(0), ((V)((ToNum(a_752) * ToNum(k_743)))))), Call(r2_20, V.Undef, Add(p_742.Get(1), ((V)((ToNum(b_754) * ToNum(k_743)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_756) * ToNum(k_743))))), c_758), sv_160);
}, 1, "", true));
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-5.4))), ((V)(1.6))), Arr(((V)(5.2)), ((V)(1.2))), Arr(((V)((-6.8))), ((V)(3.4))), Arr(((V)(6.4)), ((V)(3.6))), Arr(((V)((-9.5))), ((V)(0.2))), Arr(((V)(9.8)), ((V)((-1.2))))), "forEach", ref _mc374[48], Fn((V _arrowThis773, int _argc761, V _a763, V i_767, V _a765, V _a766, V[] _rest762) => {
V x_770 = default;
V z_772 = default;
{ V _t768 = ListOf(_a763);
{ V _t769 = GetIdx(_t768, 0D);
x_770 = _t769; }
{ V _t771 = GetIdx(_t768, 1D);
z_772 = _t771; }
}
return Call(prop_175, V.Undef, x_770, z_772, Fn((V _arrowThis780, int _argc774, V _a776, V _a777, V _a778, V _a779, V[] _rest775) => {
MC[] _mc790 = _mc;
Tup p_781 = default;
V k_782 = default;
V st_783 = default;
V fl_784 = default;
p_781 = CallT(P_57, V.Undef, x_770, ((V)(0D)), z_772);
k_782 = p_781.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[82], _ln[82], Call(r2_20, V.Undef, p_781.Get(0)), Call(r2_20, V.Undef, p_781.Get(1)), Call(r2_20, V.Undef, ((V)((0.7 * ToNum(k_782))))), Call(r2_20, V.Undef, ((V)((0.16 * ToNum(k_782))))), ((V)("#8a5a34")), ((V)(0.85))), sv_160);
st_783 = Arr();
fl_784 = NewObj(0).V;
{
double j_785 = 0;
j_785 = 0D;
while (true) {
if (!((j_785 < 7D))) break;
double a_787 = 0;
V c_788 = default;
double h_789 = 0;
a_787 = ((-0.55) + (j_785 * 0.18));
c_788 = GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#ff9fd0"))), (ToNum(Add(i_767, ((V)(j_785)))) % 4D));
h_789 = ((System.Math.Abs(FdLibm.Sin((j_785 * 1.7))) * 0.1) * ToNum(k_782));
PushC(st_783, ref _mc790[44], Call(circ_173, V.Undef, Add(p_781.Get(0), ((V)((a_787 * ToNum(k_782))))), ((V)(((ToNum(p_781.Get(1)) - (0.12 * ToNum(k_782))) - h_789))), ((V)((0.07 * ToNum(k_782))))));
PushC(SetK(fl_784, c_788, (GetK(fl_784, c_788) is var _t791 && Truthy(_t791) ? _t791 : Arr())), ref _mc790[45], Call(circ_173, V.Undef, Add(p_781.Get(0), ((V)((a_787 * ToNum(k_782))))), ((V)(((ToNum(p_781.Get(1)) - (0.2 * ToNum(k_782))) - h_789))), ((V)((0.055 * ToNum(k_782))))));
j_785++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], InvokeC(st_783, "join", ref _mc790[46], ((V)(""))), ((V)("#58a64a"))), sv_160);
{
foreach (V _k792 in ForInKeys(fl_784)) {
V c_793 = default;
c_793 = _k792;
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[84], _ln[84], InvokeC(GetK(fl_784, c_793), "join", ref _mc790[47], ((V)(""))), c_793), sv_160);
}
}
return default;
}, 0, "", true));
}, 2, "", true));
Call(prop_175, V.Undef, ((V)(4.9)), ((V)(4.6)), Fn((V _arrowThis800, int _argc794, V _a796, V _a797, V _a798, V _a799, V[] _rest795) => {
Tup p_801 = default;
V k_802 = default;
V b_803 = default;
p_801 = CallT(P_57, V.Undef, ((V)(4.9)), ((V)(0D)), ((V)(4.6)));
k_802 = p_801.Get(2);
b_803 = Fn((V _arrowThis812, int _argc804, V dx_810, V dy_811, V _a808, V _a809, V[] _rest805) => {
V cx_813 = default;
V cy_814 = default;
double r_815 = 0;
cx_813 = Add(p_801.Get(0), ((V)((ToNum(dx_810) * ToNum(k_802)))));
cy_814 = Add(p_801.Get(1), ((V)((ToNum(dy_811) * ToNum(k_802)))));
r_815 = (0.12 * ToNum(k_802));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[85], _ln[85], Call(r2_20, V.Undef, cx_813), Call(r2_20, V.Undef, cy_814), Call(r2_20, V.Undef, ((V)(r_815))), ((V)("url(#hcBall)"))), sv_160);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(cx_813) - r_815))))).S(" ").V(Call(r2_20, V.Undef, cy_814)).S("H").V(Call(r2_20, V.Undef, Add(cx_813, ((V)(r_815))))).S("M").V(Call(r2_20, V.Undef, cx_813)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(cy_814) - r_815))))).S("V").V(Call(r2_20, V.Undef, Add(cy_814, ((V)(r_815))))).End())), ((V)("none")), ((V)("#7a3410")), ((V)(0.7)), ((V)(0.8))), sv_160);
return default;
}, 2, "", true);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[87], _ln[87], Call(r2_20, V.Undef, ((V)((ToNum(p_801.Get(0)) - (0.1 * ToNum(k_802)))))), Call(r2_20, V.Undef, p_801.Get(1)), Call(r2_20, V.Undef, ((V)((0.4 * ToNum(k_802))))), Call(r2_20, V.Undef, ((V)((0.07 * ToNum(k_802))))), ((V)("#2a4a20")), ((V)(0.25))), sv_160);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[88], _ln[88], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_801.Get(0)) - (0.3 * ToNum(k_802))))))).S(" ").V(Call(r2_20, V.Undef, p_801.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_801.Get(1)) - (0.55 * ToNum(k_802))))))).S("M").V(Call(r2_20, V.Undef, Add(p_801.Get(0), ((V)((0.3 * ToNum(k_802))))))).S(" ").V(Call(r2_20, V.Undef, p_801.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_801.Get(1)) - (0.55 * ToNum(k_802))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_801.Get(0)) - (0.32 * ToNum(k_802))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_801.Get(1)) - (0.3 * ToNum(k_802))))))).S("H").V(Call(r2_20, V.Undef, Add(p_801.Get(0), ((V)((0.32 * ToNum(k_802))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_801.Get(0)) - (0.32 * ToNum(k_802))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_801.Get(1)) - (0.55 * ToNum(k_802))))))).S("H").V(Call(r2_20, V.Undef, Add(p_801.Get(0), ((V)((0.32 * ToNum(k_802))))))).End())), ((V)("#4a4a56")), ((V)(1.4)), ((V)("round"))), sv_160);
Call(b_803, V.Undef, ((V)((-0.14))), ((V)((-0.43))));
Call(b_803, V.Undef, ((V)(0.14)), ((V)((-0.43))));
Call(b_803, V.Undef, ((V)(0.02)), ((V)((-0.15))));
return default;
}, 0, "", true));
Call(prop_175, V.Undef, ((V)((-5D))), ((V)(5.2)), Fn((V _arrowThis822, int _argc816, V _a818, V _a819, V _a820, V _a821, V[] _rest817) => {
Tup p_823 = default;
V k_824 = default;
p_823 = CallT(P_57, V.Undef, ((V)((-5D))), ((V)(0D)), ((V)(5.2)));
k_824 = p_823.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[89], _ln[89], Call(r2_20, V.Undef, p_823.Get(0)), Call(r2_20, V.Undef, p_823.Get(1)), Call(r2_20, V.Undef, ((V)((0.3 * ToNum(k_824))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_824))))), ((V)("#2a4a20")), ((V)(0.22))), sv_160);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_823.Get(0)) - (0.28 * ToNum(k_824))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_823.Get(1)) - (0.02 * ToNum(k_824))))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(p_823.Get(0)) - (0.1 * ToNum(k_824))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_823.Get(1)) - (0.1 * ToNum(k_824))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_823.Get(0), ((V)((0.02 * ToNum(k_824))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_823.Get(1)) - (0.04 * ToNum(k_824))))))).S("L").V(Call(r2_20, V.Undef, Add(p_823.Get(0), ((V)((0.06 * ToNum(k_824))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_823.Get(1), ((V)((0.02 * ToNum(k_824))))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_823.Get(0)) - (0.3 * ToNum(k_824))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_823.Get(1), ((V)((0.04 * ToNum(k_824))))))).S("Z").End())), ((V)("#ff8fb8")), ((V)("#e0608e")), ((V)(0.8))), sv_160);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[91], _ln[91], Call(r2_20, V.Undef, Add(p_823.Get(0), ((V)((0.1 * ToNum(k_824)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_823.Get(1)) - (0.24 * ToNum(k_824)))))), Call(r2_20, V.Undef, ((V)((0.08 * ToNum(k_824))))), Call(r2_20, V.Undef, ((V)((0.24 * ToNum(k_824))))), ((V)(1.2)), ((V)("#5cc2ff")), ((V)("#2f86c8")), ((V)(0.7))), sv_160);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[92], _ln[92], Call(r2_20, V.Undef, Add(p_823.Get(0), ((V)((0.11 * ToNum(k_824)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_823.Get(1)) - (0.29 * ToNum(k_824)))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_824))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_824))))), ((V)(0.8)), ((V)("#f0f4f8"))), sv_160);
return default;
}, 0, "", true));
InvokeC(InvokeC(props_174, "sort", ref _mc374[49], Fn((V _arrowThis841, int _argc833, V a_839, V b_840, V _a837, V _a838, V[] _rest834) => {
return ((V)((ToNum(GetI(b_840, 0)) - ToNum(GetI(a_839, 0)))));
}, 2, "", true)), "forEach", ref _mc374[50], Fn((V _arrowThis832, int _argc825, V p_831, V _a828, V _a829, V _a830, V[] _rest826) => {
return InvokeK(p_831, ((V)(1D)));
}, 1, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[93], _ln[93], ((V)((-XM_178))), ((V)((-20D))), Add(W_40, ((V)((2D * XM_178)))), Add(H_41, ((V)(40D))), ((V)("url(#hcSun)")), ((V)(0.25)), ((V)("translate(-180 -300) scale(2.2)"))), sv_160);
return default;
}, 2, "drawCourt", false);
drawHoop_94 = Fn((V _self842, int _argc843, V t_849, V _a846, V _a847, V _a848, V[] _rest844) => {
MC[] _mc884 = _mc;
IC[] _ic874 = _ic;
V moving_850 = default;
V swaying_851 = default;
V sun_852 = default;
V gq_853 = default;
Tup pb_854 = default;
Tup pt_855 = default;
double pw_856 = 0;
Tup pd_857 = default;
Tup a1_858 = default;
Tup a2_859 = default;
Tup a3_860 = default;
Tup a4_861 = default;
V bp_862 = default;
V bq_863 = default;
V box_864 = default;
Tup br_865 = default;
Tup c_866 = default;
V arc_867 = default;
double sw_868 = 0;
JsStrBuf nd_869 = null;
V ring_870 = default;
V r0_871 = default;
V r1_872 = default;
V r2b_873 = default;
if (_self842.IsNullish) _self842 = GlobalV;
moving_850 = ((System.Math.Abs((ToNum(hx_90) - ToNum((lastHx_93.IsNullish ? ((V)(1000000000D)) : lastHx_93)))) > 0.0001) ? V.True : V.False);
swaying_851 = (((ToNum(t_849) - ToNum(netAt_92)) < 1600D) ? V.True : V.False);
if (((!(Truthy(moving_850)) && !(Truthy(swaying_851))) && !lastHx_93.IsNullish)) {
return default;
}
lastHx_93 = hx_90;
SetC(backG_84, "innerHTML", ((V)("")), ref _ic874[12]);
SetC(frontG_86, "innerHTML", ((V)("")), ref _ic874[13]);
InvokeC(InvokeC(shG_82, "querySelectorAll", ref _mc884[52], ((V)(".hs"))), "forEach", ref _mc884[53], Fn((V _arrowThis882, int _argc875, V e_881, V _a878, V _a879, V _a880, V[] _rest876) => {
MC[] _mc883 = _mc;
return InvokeC(e_881, "remove", ref _mc883[51]);
}, 1, "", true));
sun_852 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[94], _ln[94], ((V)("hs")), ((V)(0.2))), shG_82);
InvokeC(shG_82, "insertBefore", ref _mc884[54], sun_852, GetC(shG_82, "firstChild", ref _ic874[14]));
gq_853 = Fn((V _arrowThis892, int _argc885, V pts_891, V _a888, V _a889, V _a890, V[] _rest886) => {
MC[] _mc906 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_891, "map", ref _mc906[55], Fn((V _arrowThis904, int _argc893, V _a895, V _a896, V _a897, V _a898, V[] _rest894) => {
Tup s_905 = default;
V x_901 = default;
V z_903 = default;
{ V _t899 = ListOf(_a895);
{ V _t900 = GetIdx(_t899, 0D);
x_901 = _t900; }
{ V _t902 = GetIdx(_t899, 1D);
z_903 = _t902; }
}
s_905 = CallT(P_57, V.Undef, x_901, ((V)(0D)), z_903);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_905.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_905.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc906[56], ((V)("L")))).S("Z").End())), ((V)("#2a2034"))), sun_852);
}, 1, "", true);
Call(gq_853, V.Undef, Arr(Arr(((V)((ToNum(hx_90) - 0.06))), ((V)(PZ_50))), Arr(Add(hx_90, ((V)(0.06))), ((V)(PZ_50))), Arr(Add(hx_90, ((V)(1.05))), ((V)((PZ_50 - 3.2)))), Arr(Add(hx_90, ((V)(0.93))), ((V)((PZ_50 - 3.2))))));
Call(gq_853, V.Undef, Arr(Arr(Add(hx_90, ((V)(0.95))), ((V)((PZ_50 - 2.95)))), Arr(Add(hx_90, ((V)(2.55))), ((V)((PZ_50 - 2.95)))), Arr(Add(hx_90, ((V)(2.75))), ((V)((PZ_50 - 4.05)))), Arr(Add(hx_90, ((V)(1.15))), ((V)((PZ_50 - 4.05))))));
pb_854 = CallT(P_57, V.Undef, hx_90, ((V)(0D)), ((V)(PZ_50)));
pt_855 = CallT(P_57, V.Undef, hx_90, ((V)(3.6)), ((V)(PZ_50)));
pw_856 = (0.11 * ToNum(pb_854.Get(2)));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[96], _ln[96], Call(r2_20, V.Undef, pb_854.Get(0)), Call(r2_20, V.Undef, pb_854.Get(1)), Call(r2_20, V.Undef, ((V)((0.55 * ToNum(pb_854.Get(2)))))), Call(r2_20, V.Undef, ((V)((0.1 * ToNum(pb_854.Get(2)))))), ((V)("#2a2034")), ((V)(0.28))), backG_84);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_854.Get(0)) - (0.42 * ToNum(pb_854.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_854.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_854.Get(0)) - (0.36 * ToNum(pb_854.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_854.Get(1)) - (0.22 * ToNum(pb_854.Get(2)))))))).S("H").V(Call(r2_20, V.Undef, Add(pb_854.Get(0), ((V)((0.36 * ToNum(pb_854.Get(2)))))))).S("L").V(Call(r2_20, V.Undef, Add(pb_854.Get(0), ((V)((0.42 * ToNum(pb_854.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_854.Get(1))).S("Z").End())), ((V)("#3a3a46"))), backG_84);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[98], _ln[98], Call(r2_20, V.Undef, ((V)((ToNum(pb_854.Get(0)) - (pw_856 / 2D))))), Call(r2_20, V.Undef, pt_855.Get(1)), Call(r2_20, V.Undef, ((V)(pw_856))), Call(r2_20, V.Undef, ((V)((ToNum(pb_854.Get(1)) - ToNum(pt_855.Get(1)))))), ((V)("url(#hcPole)"))), backG_84);
pd_857 = CallT(P_57, V.Undef, hx_90, ((V)(1.5)), ((V)(PZ_50)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[99], _ln[99], Call(r2_20, V.Undef, ((V)((ToNum(pb_854.Get(0)) - (pw_856 * 0.9))))), Call(r2_20, V.Undef, pd_857.Get(1)), Call(r2_20, V.Undef, ((V)((pw_856 * 1.8)))), Call(r2_20, V.Undef, ((V)(((ToNum(pb_854.Get(1)) - (0.22 * ToNum(pb_854.Get(2)))) - ToNum(pd_857.Get(1)))))), ((V)(3D)), ((V)("url(#hcPad)"))), backG_84);
a1_858 = CallT(P_57, V.Undef, hx_90, ((V)(3.5)), ((V)(PZ_50)));
a2_859 = CallT(P_57, V.Undef, hx_90, ((V)(3.42)), ((V)((BZ_49 + 0.05))));
a3_860 = CallT(P_57, V.Undef, hx_90, ((V)(3.1)), ((V)(PZ_50)));
a4_861 = CallT(P_57, V.Undef, hx_90, ((V)(3D)), ((V)((BZ_49 + 0.05))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[100], _ln[100], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a1_858.Get(0))).S(" ").V(Call(r2_20, V.Undef, a1_858.Get(1))).S("L").V(Call(r2_20, V.Undef, a2_859.Get(0))).S(" ").V(Call(r2_20, V.Undef, a2_859.Get(1))).S("M").V(Call(r2_20, V.Undef, a3_860.Get(0))).S(" ").V(Call(r2_20, V.Undef, a3_860.Get(1))).S("L").V(Call(r2_20, V.Undef, a4_861.Get(0))).S(" ").V(Call(r2_20, V.Undef, a4_861.Get(1))).End())), ((V)("#3a3a46")), ((V)(4D)), ((V)("round"))), backG_84);
bp_862 = Fn((V _arrowThis915, int _argc907, V u_913, V v_914, V _a911, V _a912, V[] _rest908) => {
return Call(P_57, V.Undef, ((V)(((ToNum(hx_90) - 0.9) + (1.8 * ToNum(u_913))))), ((V)((3.85 - (1.07 * ToNum(v_914))))), ((V)(BZ_49)));
}, 2, "", true);
bq_863 = Fn((V _arrowThis926, int _argc916, V pts_922, V a_923, V dx_924, V dy_925, V[] _rest917) => {
MC[] _mc943 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[101], _ln[101], ((V)(JsStrBuf.Begin().V(InvokeC(InvokeC(pts_922, "map", ref _mc943[57], Fn((V _arrowThis939, int _argc927, V _a929, V i_933, V _a931, V _a932, V[] _rest928) => {
Tup p_940 = default;
V u_936 = default;
V v_938 = default;
{ V _t934 = ListOf(_a929);
{ V _t935 = GetIdx(_t934, 0D);
u_936 = _t935; }
{ V _t937 = GetIdx(_t934, 1D);
v_938 = _t937; }
}
p_940 = CallT(bp_862, V.Undef, u_936, v_938);
return ((V)(JsStrBuf.Begin().S((Truthy(i_933) ? "L" : "M")).V(Call(r2_20, V.Undef, Add(p_940.Get(0), (dx_924 is var _t941 && Truthy(_t941) ? _t941 : ((V)(0D)))))).S(" ").V(Call(r2_20, V.Undef, Add(p_940.Get(1), (dy_925 is var _t942 && Truthy(_t942) ? _t942 : ((V)(0D)))))).End()));
return default;
}, 2, "", true)), "join", ref _mc943[58], ((V)("")))).S("Z").End()))), a_923), backG_84);
}, 4, "", true);
box_864 = Fn((V _arrowThis954, int _argc944, V u0_950, V v0_951, V u1_952, V v1_953, V[] _rest945) => {
return Arr(Arr(u0_950, v0_951), Arr(u1_952, v0_951), Arr(u1_952, v1_953), Arr(u0_950, v1_953));
}, 4, "", true);
Call(bq_863, V.Undef, Call(box_864, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[102], _ln[102], ((V)("#2a2034")), ((V)(0.25))), ((V)(2D)), ((V)(3D)));
Call(bq_863, V.Undef, Call(box_864, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[103], _ln[103], ((V)("url(#hcBoard)")), ((V)("#f4f6fa")), ((V)(4D)), ((V)("round"))));
Call(bq_863, V.Undef, Call(box_864, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[104], _ln[104], ((V)("none")), ((V)("#9aa4b4")), ((V)(1D))));
Call(bq_863, V.Undef, Arr(Arr(((V)(0.12)), ((V)(0.03))), Arr(((V)(0.3)), ((V)(0.03))), Arr(((V)(0.12)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.4)))), Lit(ref _sh[105], _ln[105], ((V)("#ffffff")), ((V)(0.6))));
Call(bq_863, V.Undef, Call(box_864, V.Undef, ((V)((1D / 3D))), ((V)(0.327)), ((V)((2D / 3D))), ((V)(0.72))), Lit(ref _sh[106], _ln[106], ((V)("none")), ((V)("#e8483c")), ((V)(2.4))));
Call(bq_863, V.Undef, Call(box_864, V.Undef, ((V)(0D)), ((V)(0.965)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[107], _ln[107], ((V)("#e8483c"))));
br_865 = CallT(P_57, V.Undef, hx_90, ((V)((RY_47 - 0.02))), ((V)((BZ_49 - 0.01))));
c_866 = CallT(P_57, V.Undef, hx_90, ((V)(RY_47)), ((V)(RZ_48)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(br_865.Get(0)) - 3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_865.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(br_865.Get(0), ((V)(3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_865.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(c_866.Get(0), ((V)(2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_866.Get(1)) - 1D) - ((RR_45 * ToNum(c_866.Get(2))) * 0.3)))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(c_866.Get(0)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_866.Get(1)) - 1D) - ((RR_45 * ToNum(c_866.Get(2))) * 0.3)))))).S("Z").End())), ((V)("#c8501e"))), backG_84);
arc_867 = Fn((V _arrowThis966, int _argc955, V a0_961, V a1_962, V w_963, V col_964, V[] _rest956) => {
JsStrBuf d_967 = null;
V g_965 = default;
g_965 = (_argc955 > 4 ? _rest956[0] : V.Undef);
d_967 = JsStrBuf.Local("");
{
double i_968 = 0;
i_968 = 0D;
while (true) {
if (!((i_968 <= 16D))) break;
V a_970 = default;
Tup s_971 = default;
a_970 = Add(a0_961, ((V)((((ToNum(a1_962) - ToNum(a0_961)) * i_968) / 16D))));
s_971 = CallT(P_57, V.Undef, Add(hx_90, ((V)((FdLibm.Cos(ToNum(a_970)) * RR_45)))), ((V)(RY_47)), ((V)((RZ_48 + (FdLibm.Sin(ToNum(a_970)) * RR_45)))));
d_967.S((NumTruthy(i_968) ? "L" : "M")).V(Call(r2_20, V.Undef, s_971.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_971.Get(1)));
i_968++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[109], _ln[109], ((V)(d_967.Str)), ((V)("none")), col_964, w_963, ((V)("round"))), g_965);
return default;
}, 5, "", true);
Call(arc_867, V.Undef, GetC(V_54, "a", ref _ic874[15]), Add(GetC(V_54, "a", ref _ic874[16]), ((V)(System.Math.PI))), ((V)(2.6)), ((V)("#c8501e")), backG_84);
sw_868 = ((netSw_91 * FdLibm.Sin(((ToNum(t_849) - ToNum(netAt_92)) / 70D))) * FdLibm.Exp(((-(ToNum(t_849) - ToNum(netAt_92))) / 500D)));
nd_869 = JsStrBuf.Local("");
ring_870 = Fn((V _arrowThis981, int _argc972, V yy_978, V rr_979, V k_980, V _a977, V[] _rest973) => {
MC[] _mc993 = _mc;
IC[] _ic992 = _ic;
return InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic992[17]), V.Undef, ((V)(12D)))).V, "map", ref _mc993[59], Fn((V _arrowThis990, int _argc982, V __988, V i_989, V _a986, V _a987, V[] _rest983) => {
double a_991 = 0;
a_991 = (((ToNum(i_989) / 12D) * System.Math.PI) * 2D);
return Call(P_57, V.Undef, Add(Add(hx_90, ((V)((FdLibm.Cos(a_991) * ToNum(rr_979))))), ((V)(((sw_868 * 0.05) * ToNum(k_980))))), yy_978, ((V)((RZ_48 + (FdLibm.Sin(a_991) * ToNum(rr_979))))));
return default;
}, 2, "", true));
}, 3, "", true);
r0_871 = Call(ring_870, V.Undef, ((V)(RY_47)), ((V)(RR_45)), ((V)(0D)));
r1_872 = Call(ring_870, V.Undef, ((V)((RY_47 - 0.22))), ((V)((RR_45 * 0.82))), ((V)(1D)));
r2b_873 = Call(ring_870, V.Undef, ((V)((RY_47 - 0.42))), ((V)((RR_45 * 0.6))), ((V)(2D)));
{
double i_994 = 0;
i_994 = 0D;
while (true) {
if (!((i_994 < 12D))) break;
double j_996 = 0;
j_996 = ((i_994 + 1D) % 12D);
nd_869.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_871, i_994), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_871, i_994), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_872, j_996), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_872, j_996), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_873, i_994), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_873, i_994), 1)));
nd_869.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_871, j_996), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_871, j_996), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_872, i_994), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_872, i_994), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_873, j_996), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_873, j_996), 1)));
i_994++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[110], _ln[110], ((V)(nd_869.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.95))), frontG_86);
Call(arc_867, V.Undef, Add(GetC(V_54, "a", ref _ic874[18]), ((V)(System.Math.PI))), Add(GetC(V_54, "a", ref _ic874[19]), ((V)((System.Math.PI * 2D)))), ((V)(3D)), ((V)("#f07a2e")), frontG_86);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[111], _ln[111], Call(r2_20, V.Undef, c_866.Get(0)), Call(r2_20, V.Undef, c_866.Get(1)), Call(r2_20, V.Undef, ((V)((RR_45 * ToNum(c_866.Get(2)))))), Call(r2_20, V.Undef, ((V)(((RR_45 * ToNum(c_866.Get(2))) * 0.3)))), ((V)("none")), ((V)("#ffb070")), ((V)(0.8)), ((V)(0.6))), frontG_86);
return default;
}, 1, "drawHoop", false);
stepB_95 = Fn((V _self997, int _argc998, V b_1004, V dt_1005, V h_1006, V t_1007, V[] _rest999) => {
MC[] _mc1027 = _mc;
IC[] _ic1021 = _ic;
V py_1009 = default;
double ins0_1010 = 0;
double rx_1011 = 0;
double rz_1012 = 0;
V d_1013 = default;
V qx_1014 = default;
double qz_1015 = 0;
double ex_1016 = 0;
double ey_1017 = 0;
double ez_1018 = 0;
double dist_1019 = 0;
double din_1020 = 0;
V @out_1008 = default;
if (_self997.IsNullish) _self997 = GlobalV;
@out_1008 = (_argc998 > 4 ? _rest999[0] : V.Undef);
py_1009 = GetC(b_1004, "y", ref _ic1021[20]);
ins0_1010 = Hypot((ToNum(GetC(b_1004, "x", ref _ic1021[21])) - ToNum(h_1006)), (ToNum(GetC(b_1004, "z", ref _ic1021[22])) - RZ_48));
OpSetC(b_1004, "vy", 1, ((V)((G_43 * ToNum(dt_1005)))), ref _ic1021[23]);
OpSetC(b_1004, "x", 0, ((V)((ToNum(GetC(b_1004, "vx", ref _ic1021[24])) * ToNum(dt_1005)))), ref _ic1021[25]);
OpSetC(b_1004, "y", 0, ((V)((ToNum(GetC(b_1004, "vy", ref _ic1021[26])) * ToNum(dt_1005)))), ref _ic1021[27]);
OpSetC(b_1004, "z", 0, ((V)((ToNum(GetC(b_1004, "vz", ref _ic1021[28])) * ToNum(dt_1005)))), ref _ic1021[29]);
rx_1011 = (ToNum(GetC(b_1004, "x", ref _ic1021[30])) - ToNum(h_1006));
rz_1012 = (ToNum(GetC(b_1004, "z", ref _ic1021[31])) - RZ_48);
d_1013 = (((V)(Hypot(rx_1011, rz_1012))) is var _t1022 && Truthy(_t1022) ? _t1022 : ((V)(0.000001)));
qx_1014 = Add(h_1006, ((V)(((RR_45 * rx_1011) / ToNum(d_1013)))));
qz_1015 = (RZ_48 + ((RR_45 * rz_1012) / ToNum(d_1013)));
ex_1016 = (ToNum(GetC(b_1004, "x", ref _ic1021[32])) - ToNum(qx_1014));
ey_1017 = (ToNum(GetC(b_1004, "y", ref _ic1021[33])) - RY_47);
ez_1018 = (ToNum(GetC(b_1004, "z", ref _ic1021[34])) - qz_1015);
dist_1019 = Hypot(ex_1016, ey_1017, ez_1018);
if ((dist_1019 < (BR_44 + RT_46))) {
double nx_1023 = 0;
double ny_1024 = 0;
double nz_1025 = 0;
double vn_1026 = 0;
nx_1023 = (ex_1016 / dist_1019);
ny_1024 = (ey_1017 / dist_1019);
nz_1025 = (ez_1018 / dist_1019);
vn_1026 = (((ToNum(GetC(b_1004, "vx", ref _ic1021[35])) * nx_1023) + (ToNum(GetC(b_1004, "vy", ref _ic1021[36])) * ny_1024)) + (ToNum(GetC(b_1004, "vz", ref _ic1021[37])) * nz_1025));
if ((vn_1026 < 0D)) {
OpSetC(b_1004, "vx", 1, ((V)(((1.55 * vn_1026) * nx_1023))), ref _ic1021[38]);
OpSetC(b_1004, "vy", 1, ((V)(((1.55 * vn_1026) * ny_1024))), ref _ic1021[39]);
OpSetC(b_1004, "vz", 1, ((V)(((1.55 * vn_1026) * nz_1025))), ref _ic1021[40]);
OpSetC(b_1004, "vx", 2, ((V)(0.92)), ref _ic1021[41]);
OpSetC(b_1004, "vz", 2, ((V)(0.92)), ref _ic1021[42]);
IncM(b_1004, "rim", 1D, false);
PushC(GetC(@out_1008, "ev", ref _ic1021[43]), ref _mc1027[60], Arr(t_1007, ((V)("rim"))));
}
SetC(b_1004, "x", Add(qx_1014, ((V)((nx_1023 * (BR_44 + RT_46))))), ref _ic1021[44]);
SetC(b_1004, "y", ((V)((RY_47 + (ny_1024 * (BR_44 + RT_46))))), ref _ic1021[45]);
SetC(b_1004, "z", ((V)((qz_1015 + (nz_1025 * (BR_44 + RT_46))))), ref _ic1021[46]);
}
if ((((((GtN(GetC(b_1004, "vz", ref _ic1021[47]), 0D) && GtN(Add(GetC(b_1004, "z", ref _ic1021[48]), ((V)(BR_44))), BZ_49)) && LtN(GetC(b_1004, "z", ref _ic1021[49]), (BZ_49 + 0.08))) && (System.Math.Abs((ToNum(GetC(b_1004, "x", ref _ic1021[50])) - ToNum(h_1006))) < (0.9 + (BR_44 * 0.5)))) && GtN(GetC(b_1004, "y", ref _ic1021[51]), (2.78 - (BR_44 * 0.5)))) && LtN(GetC(b_1004, "y", ref _ic1021[52]), (3.85 + (BR_44 * 0.5))))) {
SetC(b_1004, "vz", ((V)(((-ToNum(GetC(b_1004, "vz", ref _ic1021[53]))) * 0.6))), ref _ic1021[54]);
OpSetC(b_1004, "vx", 2, ((V)(0.9)), ref _ic1021[55]);
SetC(b_1004, "z", ((V)((BZ_49 - BR_44))), ref _ic1021[56]);
IncM(b_1004, "board", 1D, false);
PushC(GetC(@out_1008, "ev", ref _ic1021[57]), ref _mc1027[61], Arr(t_1007, ((V)("board"))));
}
din_1020 = Hypot((ToNum(GetC(b_1004, "x", ref _ic1021[58])) - ToNum(h_1006)), (ToNum(GetC(b_1004, "z", ref _ic1021[59])) - RZ_48));
if ((((LtN(GetC(b_1004, "y", ref _ic1021[60]), RY_47) && GtN(GetC(b_1004, "y", ref _ic1021[61]), (RY_47 - 0.45))) && (ins0_1010 < RR_45)) && GeN(py_1009, (RY_47 - 0.45)))) {
if ((din_1020 > ((RR_45 * 0.78) - (BR_44 * 0.4)))) {
double k_1028 = 0;
k_1028 = (((RR_45 * 0.78) - (BR_44 * 0.4)) / din_1020);
SetC(b_1004, "x", Add(h_1006, ((V)(((ToNum(GetC(b_1004, "x", ref _ic1021[62])) - ToNum(h_1006)) * k_1028)))), ref _ic1021[63]);
SetC(b_1004, "z", ((V)((RZ_48 + ((ToNum(GetC(b_1004, "z", ref _ic1021[64])) - RZ_48) * k_1028)))), ref _ic1021[65]);
}
OpSetC(b_1004, "vx", 2, ((V)(0.9)), ref _ic1021[66]);
OpSetC(b_1004, "vz", 2, ((V)(0.9)), ref _ic1021[67]);
OpSetC(b_1004, "vy", 2, ((V)(0.97)), ref _ic1021[68]);
}
if (((((!(Truthy(GetC(b_1004, "scored", ref _ic1021[69]))) && GeN(py_1009, RY_47)) && LtN(GetC(b_1004, "y", ref _ic1021[70]), RY_47)) && LtN(GetC(b_1004, "vy", ref _ic1021[71]), 0D)) && (Hypot((ToNum(GetC(b_1004, "x", ref _ic1021[72])) - ToNum(h_1006)), (ToNum(GetC(b_1004, "z", ref _ic1021[73])) - RZ_48)) < (RR_45 - 0.02)))) {
SetC(b_1004, "scored", ((V)(1D)), ref _ic1021[74]);
SetC(@out_1008, "scored", ((V)(1D)), ref _ic1021[75]);
SetC(@out_1008, "swish", ((V)(((!(Truthy(GetC(b_1004, "rim", ref _ic1021[76]))) && !(Truthy(GetC(b_1004, "board", ref _ic1021[77])))) ? 1D : 0D))), ref _ic1021[78]);
SetC(@out_1008, "tScore", t_1007, ref _ic1021[79]);
PushC(GetC(@out_1008, "ev", ref _ic1021[80]), ref _mc1027[62], Arr(t_1007, ((V)("basket"))));
}
if (LtN(GetC(b_1004, "y", ref _ic1021[81]), BR_44)) {
SetC(b_1004, "y", ((V)(BR_44)), ref _ic1021[82]);
if ((System.Math.Abs(ToNum(GetC(b_1004, "vy", ref _ic1021[83]))) > 1.2)) {
IncM(b_1004, "bounces", 1D, false);
PushC(GetC(@out_1008, "ev", ref _ic1021[84]), ref _mc1027[63], Arr(t_1007, ((V)("ground"))));
if (LtN(GetC(@out_1008, "tGround", ref _ic1021[85]), 0D)) {
SetC(@out_1008, "tGround", t_1007, ref _ic1021[86]);
}
}
SetC(b_1004, "vy", ((V)(((-ToNum(GetC(b_1004, "vy", ref _ic1021[87]))) * 0.55))), ref _ic1021[88]);
OpSetC(b_1004, "vx", 2, ((V)(0.8)), ref _ic1021[89]);
OpSetC(b_1004, "vz", 2, ((V)(0.8)), ref _ic1021[90]);
if ((System.Math.Abs(ToNum(GetC(b_1004, "vy", ref _ic1021[91]))) < 0.6)) {
SetC(b_1004, "vy", ((V)(0D)), ref _ic1021[92]);
}
}
return default;
}, 5, "stepB", false);
sim_96 = Fn((V _self1029, int _argc1030, V k_1036, V a_1037, V tL_1038, V _a1035, V[] _rest1031) => {
MC[] _mc1049 = _mc;
IC[] _ic1048 = _ic;
V v_1039 = default;
V ph_1040 = default;
double ct_1041 = 0;
V b_1042 = default;
V @out_1043 = default;
double n_1044 = 0;
if (_self1029.IsNullish) _self1029 = GlobalV;
v_1039 = Call(vOf_74, V.Undef, k_1036);
ph_1040 = Add(PH0_71, ((V)(((Sign(ToNum(a_1037)) * Pow(System.Math.Abs(ToNum(a_1037)), 1.8)) * 0.16))));
ct_1041 = FdLibm.Cos(TH_60);
b_1042 = Lit(ref _sh[112], _ln[112], GetI(REL_69, 0), GetI(REL_69, 1), GetI(REL_69, 2), ((V)(((FdLibm.Sin(ToNum(ph_1040)) * ToNum(v_1039)) * ct_1041))), ((V)(((FdLibm.Cos(ToNum(ph_1040)) * ToNum(v_1039)) * ct_1041))), ((V)((ToNum(v_1039) * FdLibm.Sin(TH_60)))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
@out_1043 = Lit(ref _sh[113], _ln[113], Arr(), Arr(), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)((-1D))), k_1036, a_1037, tL_1038);
n_1044 = Round((LIFE_64 / DT_63));
{
double i_1045 = 0;
i_1045 = 0D;
while (true) {
if (!((i_1045 <= n_1044))) break;
double t_1047 = 0;
t_1047 = (i_1045 * DT_63);
PushC(GetC(@out_1043, "pos", ref _ic1048[96]), ref _mc1049[64], Arr(GetC(b_1042, "x", ref _ic1048[93]), GetC(b_1042, "y", ref _ic1048[94]), GetC(b_1042, "z", ref _ic1048[95])));
Call(stepB_95, V.Undef, b_1042, ((V)(DT_63)), Call(hxAt_79, V.Undef, Add(tL_1038, ((V)((t_1047 * 1000D))))), ((V)(t_1047)), @out_1043);
i_1045++;
}
}
return @out_1043;
return default;
}, 3, "sim", false);
mkBall_114 = Fn((V _self1050, int _argc1051, V layer_1057, V _a1054, V _a1055, V _a1056, V[] _rest1052) => {
V g_1058 = default;
V sh_1059 = default;
V b_1060 = default;
V sm_1061 = default;
V hl_1062 = default;
V fl_1063 = default;
if (_self1050.IsNullish) _self1050 = GlobalV;
g_1058 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, (layer_1057 is var _t1064 && Truthy(_t1064) ? _t1064 : slotH_88));
sh_1059 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[114], _ln[114], ((V)("#2a2034")), ((V)(0.18))), shG_82);
b_1060 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[115], _ln[115], ((V)(10D)), ((V)("url(#ygBall)"))), g_1058);
sm_1061 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], ((V)("none")), ((V)("#7a3410")), ((V)(1.4)), ((V)("round")), ((V)(0.85))), g_1058);
hl_1062 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[117], _ln[117], ((V)("#ffffff")), ((V)(0.35))), g_1058);
fl_1063 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[118], _ln[118], ((V)("none")), ((V)("#ffd84a")), ((V)(2D)), ((V)(0D))), g_1058);
return Lit(ref _sh[119], _ln[119], g_1058, sh_1059, b_1060, sm_1061, hl_1062, fl_1063, GetI(HOLD_68, 0), GetI(HOLD_68, 1), GetI(HOLD_68, 2), ((V)(0D)), tNow_109, ((V)(0D)));
return default;
}, 1, "mkBall", false);
drawBall_115 = Fn((V _self1065, int _argc1066, V o_1072, V t_1073, V _a1070, V _a1071, V[] _rest1067) => {
MC[] _mc1082 = _mc;
IC[] _ic1081 = _ic;
Tup s_1074 = default;
double r_1075 = 0;
V sp_1076 = default;
double c_1077 = 0;
double sn_1078 = 0;
Tup g0_1079 = default;
V hgt_1080 = default;
if (_self1065.IsNullish) _self1065 = GlobalV;
s_1074 = CallT(P_57, V.Undef, GetC(o_1072, "x", ref _ic1081[97]), GetC(o_1072, "y", ref _ic1081[98]), GetC(o_1072, "z", ref _ic1081[99]));
r_1075 = ((BR_44 * ToNum(s_1074.Get(2))) * ToNum((GetC(o_1072, "pop", ref _ic1081[101]).IsNullish ? ((V)(1D)) : GetC(o_1072, "pop", ref _ic1081[100]))));
InvokeC(GetC(o_1072, "b", ref _ic1081[102]), "setAttribute", ref _mc1082[65], ((V)("cx")), Call(r2_20, V.Undef, s_1074.Get(0)));
InvokeC(GetC(o_1072, "b", ref _ic1081[103]), "setAttribute", ref _mc1082[66], ((V)("cy")), Call(r2_20, V.Undef, s_1074.Get(1)));
InvokeC(GetC(o_1072, "b", ref _ic1081[104]), "setAttribute", ref _mc1082[67], ((V)("r")), Call(r2_20, V.Undef, ((V)(r_1075))));
sp_1076 = GetC(o_1072, "spin", ref _ic1081[105]);
c_1077 = FdLibm.Cos(ToNum(sp_1076));
sn_1078 = FdLibm.Sin(ToNum(sp_1076));
InvokeC(GetC(o_1072, "sm", ref _ic1081[106]), "setAttribute", ref _mc1082[68], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1074.Get(0)) - (r_1075 * c_1077)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1074.Get(1)) - (r_1075 * sn_1078)))))).S("L").V(Call(r2_20, V.Undef, Add(s_1074.Get(0), ((V)((r_1075 * c_1077)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1074.Get(1), ((V)((r_1075 * sn_1078)))))).S("M").V(Call(r2_20, V.Undef, Add(s_1074.Get(0), ((V)((r_1075 * sn_1078)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1074.Get(1)) - (r_1075 * c_1077)))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1074.Get(0)) - ((r_1075 * 0.25) * c_1077)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1074.Get(1)) - ((r_1075 * 0.25) * sn_1078)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1074.Get(0)) - (r_1075 * sn_1078)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1074.Get(1), ((V)((r_1075 * c_1077)))))).End())));
InvokeC(GetC(o_1072, "hl", ref _ic1081[107]), "setAttribute", ref _mc1082[69], ((V)("cx")), Call(r2_20, V.Undef, ((V)((ToNum(s_1074.Get(0)) - (r_1075 * 0.35))))));
InvokeC(GetC(o_1072, "hl", ref _ic1081[108]), "setAttribute", ref _mc1082[70], ((V)("cy")), Call(r2_20, V.Undef, ((V)((ToNum(s_1074.Get(1)) - (r_1075 * 0.4))))));
InvokeC(GetC(o_1072, "hl", ref _ic1081[109]), "setAttribute", ref _mc1082[71], ((V)("rx")), Call(r2_20, V.Undef, ((V)((r_1075 * 0.4)))));
InvokeC(GetC(o_1072, "hl", ref _ic1081[110]), "setAttribute", ref _mc1082[72], ((V)("ry")), Call(r2_20, V.Undef, ((V)((r_1075 * 0.25)))));
InvokeC(GetC(o_1072, "fl", ref _ic1081[111]), "setAttribute", ref _mc1082[73], ((V)("cx")), Call(r2_20, V.Undef, s_1074.Get(0)));
InvokeC(GetC(o_1072, "fl", ref _ic1081[112]), "setAttribute", ref _mc1082[74], ((V)("cy")), Call(r2_20, V.Undef, s_1074.Get(1)));
InvokeC(GetC(o_1072, "fl", ref _ic1081[113]), "setAttribute", ref _mc1082[75], ((V)("r")), Call(r2_20, V.Undef, ((V)((r_1075 + 2D)))));
InvokeC(GetC(o_1072, "fl", ref _ic1081[115]), "setAttribute", ref _mc1082[76], ((V)("opacity")), ((V)((Truthy(GetC(o_1072, "fire", ref _ic1081[114])) ? (0.5 + (0.4 * FdLibm.Sin((ToNum(t_1073) / 60D)))) : 0D))));
g0_1079 = CallT(P_57, V.Undef, GetC(o_1072, "x", ref _ic1081[116]), ((V)(0D)), GetC(o_1072, "z", ref _ic1081[117]));
hgt_1080 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(o_1072, "y", ref _ic1081[118])) / 4D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(GetC(o_1072, "sh", ref _ic1081[120]), "setAttribute", ref _mc1082[77], ((V)("cx")), Call(r2_20, V.Undef, Add(g0_1079.Get(0), ((V)((ToNum(GetC(o_1072, "y", ref _ic1081[119])) * 3D))))));
InvokeC(GetC(o_1072, "sh", ref _ic1081[121]), "setAttribute", ref _mc1082[78], ((V)("cy")), Call(r2_20, V.Undef, g0_1079.Get(1)));
InvokeC(GetC(o_1072, "sh", ref _ic1081[122]), "setAttribute", ref _mc1082[79], ((V)("rx")), Call(r2_20, V.Undef, ((V)((((BR_44 * ToNum(g0_1079.Get(2))) * 1.1) * ToNum(hgt_1080))))));
InvokeC(GetC(o_1072, "sh", ref _ic1081[123]), "setAttribute", ref _mc1082[80], ((V)("ry")), Call(r2_20, V.Undef, ((V)((((BR_44 * ToNum(g0_1079.Get(2))) * 0.3) * ToNum(hgt_1080))))));
InvokeC(GetC(o_1072, "sh", ref _ic1081[124]), "setAttribute", ref _mc1082[81], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.2 * ToNum(hgt_1080))))));
return default;
}, 2, "drawBall", false);
pullOf_116 = Fn((V _self1083, int _argc1084, V d_1090, V _a1087, V _a1088, V _a1089, V[] _rest1085) => {
IC[] _ic1092 = _ic;
double len_1091 = 0;
if (_self1083.IsNullish) _self1083 = GlobalV;
len_1091 = Hypot(ToNum(GetC(d_1090, "x", ref _ic1092[125])), ToNum(GetC(d_1090, "y", ref _ic1092[126])));
if ((LtN(GetC(d_1090, "y", ref _ic1092[127]), 6D) || (len_1091 < 16D))) {
return V.Null;
}
return Lit(ref _sh[120], _ln[120], Call(cl_18, V.Undef, ((V)(((len_1091 - 16D) / PULL_62))), ((V)(0D)), ((V)(1D))), Call(cl_18, V.Undef, ((V)((((-ToNum(GetC(d_1090, "x", ref _ic1092[128]))) / Max(60D, ToNum(GetC(d_1090, "y", ref _ic1092[129])))) * 0.9))), ((V)((-1.2))), ((V)(1.2))));
return default;
}, 1, "pullOf", false);
drawPath_117 = Fn((V _self1093, int _argc1094, V S1_1100, V _a1097, V _a1098, V _a1099, V[] _rest1095) => {
MC[] _mc1114 = _mc;
IC[] _ic1105 = _ic;
V ok_1101 = default;
V col_1102 = default;
V end_1103 = default;
Tup c_1104 = default;
if (_self1093.IsNullish) _self1093 = GlobalV;
SetC(pathG_87, "innerHTML", ((V)("")), ref _ic1105[130]);
SetC(bandG_89, "innerHTML", ((V)("")), ref _ic1105[131]);
if ((!(Truthy(S1_1100)) || !(Truthy(aim_110)))) {
return default;
}
ok_1101 = GetC(S1_1100, "scored", ref _ic1105[132]);
col_1102 = ((V)((Truthy(ok_1101) ? "#38d96a" : "#ff4d5e")));
end_1103 = (Truthy(ok_1101) ? Add(GetC(S1_1100, "tScore", ref _ic1105[133]), ((V)(0.14))) : ((V)(Min(1.7, ToNum((GtN(GetC(S1_1100, "tGround", ref _ic1105[135]), 0D) ? GetC(S1_1100, "tGround", ref _ic1105[134]) : ((V)(1.7)))), ToNum(Add(GetI((InvokeC(GetC(S1_1100, "ev", ref _ic1105[136]), "find", ref _mc1114[82], Fn((V _arrowThis1113, int _argc1106, V e_1112, V _a1109, V _a1110, V _a1111, V[] _rest1107) => {
return ((SEqS(GetI(e_1112, 1), "rim") || SEqS(GetI(e_1112, 1), "board")) ? V.True : V.False);
}, 1, "", true)) is var _t1115 && Truthy(_t1115) ? _t1115 : Arr(((V)(9D)))), 0), ((V)(0.35))))))));
{
double t_1116 = 0;
double i_1117 = 0;
t_1116 = 0.03;
i_1117 = 0D;
while (true) {
if (!(Le(((V)(t_1116)), end_1103))) break;
Tup p_1119 = default;
Tup s_1120 = default;
V r_1121 = default;
p_1119 = CallT(posAt_97, V.Undef, S1_1100, ((V)(t_1116)));
s_1120 = CallT(P_57, V.Undef, p_1119.Get(0), p_1119.Get(1), p_1119.Get(2));
r_1121 = Call(cl_18, V.Undef, ((V)(((2.9 * ToNum(s_1120.Get(2))) / 170D))), ((V)(1.4)), ((V)(3.2)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[121], _ln[121], Call(r2_20, V.Undef, s_1120.Get(0)), Call(r2_20, V.Undef, s_1120.Get(1)), Call(r2_20, V.Undef, Add(r_1121, ((V)(1.1)))), ((V)("#1e1430")), ((V)(0.32))), pathG_87);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[122], _ln[122], Call(r2_20, V.Undef, s_1120.Get(0)), Call(r2_20, V.Undef, s_1120.Get(1)), Call(r2_20, V.Undef, r_1121), col_1102), pathG_87);
t_1116 = (t_1116 + (1D / 30D));
i_1117++;
}
}
c_1104 = CallT(P_57, V.Undef, Call(hxAt_79, V.Undef, Add(GetC(S1_1100, "tL", ref _ic1105[137]), ((V)((ToNum(GetC(S1_1100, "tScore", ref _ic1105[138])) * 1000D))))), ((V)(RY_47)), ((V)(RZ_48)));
if (Truthy(ok_1101)) {
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[123], _ln[123], Call(r2_20, V.Undef, c_1104.Get(0)), Call(r2_20, V.Undef, c_1104.Get(1)), Call(r2_20, V.Undef, ((V)(((RR_45 * ToNum(c_1104.Get(2))) + 4D)))), Call(r2_20, V.Undef, ((V)((((RR_45 * ToNum(c_1104.Get(2))) * 0.3) + 3D)))), ((V)("none")), col_1102, ((V)(2.4)), ((V)(0.9))), pathG_87);
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(aim_110, "x0", ref _ic1105[139]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_110, "y0", ref _ic1105[140]))).S("L").V(Call(r2_20, V.Undef, GetC(aim_110, "x", ref _ic1105[141]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_110, "y", ref _ic1105[142]))).End())), ((V)("#ffffff")), ((V)(3D)), ((V)("2 6")), ((V)("round")), ((V)(0.8))), bandG_89);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[125], _ln[125], Call(r2_20, V.Undef, GetC(aim_110, "x0", ref _ic1105[143])), Call(r2_20, V.Undef, GetC(aim_110, "y0", ref _ic1105[144])), ((V)(6D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.85))), bandG_89);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[126], _ln[126], Call(r2_20, V.Undef, GetC(aim_110, "x", ref _ic1105[145])), Call(r2_20, V.Undef, GetC(aim_110, "y", ref _ic1105[146])), ((V)(9D)), col_1102, ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), bandG_89);
return default;
}, 1, "drawPath", false);
release_118 = Fn((V _self1122, int _argc1123, V k_1129, V a_1130, V S0_1131, V _a1128, V[] _rest1124) => {
MC[] _mc1137 = _mc;
IC[] _ic1135 = _ic;
V tL_1132 = default;
V S1_1133 = default;
if (_self1122.IsNullish) _self1122 = GlobalV;
if (Truthy(((!(Truthy(held_102)) ? V.True : V.False) is var _t1134 && Truthy(_t1134) ? _t1134 : thr_111))) {
return default;
}
tL_1132 = (Truthy(S0_1131) ? GetC(S0_1131, "tL", ref _ic1135[147]) : Add(tNow_109, ((V)(THROW_61))));
S1_1133 = (Truthy((S0_1131 is var _t1136 && !Truthy(_t1136) ? _t1136 : ((System.Math.Abs((ToNum(GetC(S0_1131, "tL", ref _ic1135[148])) - ToNum(tL_1132))) < 1D) ? V.True : V.False))) ? S0_1131 : Call(sim_96, V.Undef, k_1129, a_1130, tL_1132));
thr_111 = Lit(ref _sh[127], _ln[127], tNow_109, tL_1132, k_1129, a_1130, S1_1133, Arr(GetC(held_102, "x", ref _ic1135[149]), GetC(held_102, "y", ref _ic1135[150]), GetC(held_102, "z", ref _ic1135[151])));
aim_110 = V.Null;
Call(drawPath_117, V.Undef, V.Null);
InvokeC(SFX_21, "whoosh", ref _mc1137[83]);
return default;
}, 3, "release", false);
launch_119 = Fn((V _self1138, int _argc1139, V _a1141, V _a1142, V _a1143, V _a1144, V[] _rest1140) => {
MC[] _mc1147 = _mc;
IC[] _ic1146 = _ic;
V b_1145 = default;
if (_self1138.IsNullish) _self1138 = GlobalV;
b_1145 = held_102;
held_102 = V.Null;
SetC(b_1145, "S", GetC(thr_111, "S", ref _ic1146[152]), ref _ic1146[153]);
SetC(b_1145, "tl", GetC(thr_111, "tL", ref _ic1146[154]), ref _ic1146[155]);
SetC(b_1145, "fired", ((V)(0D)), ref _ic1146[156]);
SetC(b_1145, "fire", ((V)(((fire_105 > 0D) ? 1D : 0D))), ref _ic1146[157]);
SetC(b_1145, "missed", ((V)(0D)), ref _ic1146[158]);
PushC(balls_101, ref _mc1147[84], b_1145);
lastThrow_112 = Lit(ref _sh[128], _ln[128], GetC(thr_111, "tL", ref _ic1146[159]), GetC(thr_111, "k", ref _ic1146[160]));
thr_111 = V.Null;
nextAt_103 = Add(tNow_109, ((V)(640D)));
return default;
}, 0, "launch", false);
basket_120 = Fn((V _self1148, int _argc1149, V b_1155, V _a1152, V _a1153, V _a1154, V[] _rest1150) => {
MC[] _mc1160 = _mc;
IC[] _ic1159 = _ic;
V sw_1156 = default;
double pts_1157 = 0;
Tup c_1158 = default;
if (_self1148.IsNullish) _self1148 = GlobalV;
made_108++;
if ((++atSpot_126 >= 3D)) {
wantMove_127 = (true ? V.True : V.False);
}
sw_1156 = GetC(GetC(b_1155, "S", ref _ic1159[161]), "swish", ref _ic1159[162]);
streak_104++;
if (((streak_104 >= 3D) && !(NumTruthy(fire_105)))) {
fire_105 = 1D;
Invoke(ctx_37, "toast", ((V)("On fire!")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.34))), ((V)("#ffb03a")), (true ? V.True : V.False));
InvokeC(SFX_21, "win", ref _mc1160[85]);
}
pts_1157 = ((Truthy(sw_1156) ? 3D : 2D) * (NumTruthy(fire_105) ? 2D : 1D));
c_1158 = CallT(P_57, V.Undef, hx_90, ((V)(RY_47)), ((V)(RZ_48)));
Invoke(ctx_37, "add", ((V)(pts_1157)), c_1158.Get(0), ((V)((ToNum(c_1158.Get(1)) - 30D))), ((V)(JsStrBuf.Begin().S((Truthy(sw_1156) ? "Swish! +" : "+")).N(pts_1157).End())), ((V)((Truthy(sw_1156) ? "#8fe0ff" : "#ffffff"))));
Invoke(ctx_37, "burst", c_1158.Get(0), Add(c_1158.Get(1), ((V)(8D))), ((V)("confetti")), ((V)(14D)), Lit(ref _sh[129], _ln[129], ((V)(120D)), ((V)(0.9))));
netSw_91 = 1D;
netAt_92 = tNow_109;
cheerT_106 = tNow_109;
InvokeC(SFX_21, "swish", ref _mc1160[86]);
Call(GV("setTimeout", ref _ic1159[165]), V.Undef, GetC(SFX_21, "score", ref _ic1159[164]), ((V)(80D)));
if (Truthy((GetC(ctx_37, "addTime", ref _ic1159[166]) is var _t1161 && !Truthy(_t1161) ? _t1161 : GetC(ctx_37, "playing", ref _ic1159[167])))) {
InvokeC(ctx_37, "addTime", ref _mc1160[87], ((V)(10D)));
InvokeC(ctx_37, "toast", ref _mc1160[88], ((V)("+10s")), ((V)((ToNum(W_40) - 64D))), ((V)(78D)), ((V)("#9dffb0")));
}
return default;
}, 1, "basket", false);
missed_121 = Fn((V _self1162, int _argc1163, V _a1165, V _a1166, V _a1167, V _a1168, V[] _rest1164) => {
MC[] _mc1169 = _mc;
if (_self1162.IsNullish) _self1162 = GlobalV;
missT_107 = tNow_109;
if (NumTruthy(streak_104)) {
streak_104 = 0D;
if (NumTruthy(fire_105)) {
fire_105 = 0D;
InvokeC(ctx_37, "toast", ref _mc1169[89], ((V)("Fire out")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.34))), ((V)("#ffffff")));
}
}
return default;
}, 0, "missed", false);
schedule_122 = Fn((V _self1170, int _argc1171, V _a1173, V _a1174, V _a1175, V _a1176, V[] _rest1172) => {
MC[] _mc1187 = _mc;
IC[] _ic1188 = _ic;
V busyTo_1177 = default;
if (_self1170.IsNullish) _self1170 = GlobalV;
busyTo_1177 = Add(InvokeSpread(GV("Math", ref _ic1188[170]), "max", new ArrBuilder().Add(tNow_109).Spread(InvokeC(balls_101, "map", ref _mc1187[90], Fn((V _arrowThis1185, int _argc1178, V b_1184, V _a1181, V _a1182, V _a1183, V[] _rest1179) => {
IC[] _ic1186 = _ic;
return Add(GetC(b_1184, "tl", ref _ic1186[168]), ((V)(2400D)));
}, 1, "", true))).Add((Truthy(thr_111) ? Add(GetC(thr_111, "tL", ref _ic1188[169]), ((V)(2400D))) : ((V)(0D)))).Add((Truthy(aim_110) ? Add(Add(tNow_109, ((V)(THROW_61))), ((V)(2400D))) : ((V)(0D)))).V), ((V)(300D)));
if (((GeN(GetC(ctx_37, "score", ref _ic1188[171]), 20D) && SEqN(GetC(M_78, "t1", ref _ic1188[172]), double.PositiveInfinity)) && !(Truthy(GetC(api_135, "_still", ref _ic1188[173]))))) {
SetC(M_78, "t1", busyTo_1177, ref _ic1188[174]);
Call(GV("setTimeout", ref _ic1188[179]), V.Undef, Fn((V _arrowThis1204, int _argc1198, V _a1200, V _a1201, V _a1202, V _a1203, V[] _rest1199) => {
MC[] _mc1206 = _mc;
IC[] _ic1205 = _ic;
if (Truthy(GetC(ctx_37, "playing", ref _ic1205[177]))) {
InvokeC(ctx_37, "toast", ref _mc1206[92], ((V)("The hoop moves!")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.34))), ((V)("#ffe36e")));
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(M_78, "t1", ref _ic1188[178])) - ToNum(tNow_109))))));
}
if (((GeN(GetC(ctx_37, "score", ref _ic1188[180]), 50D) && LtN(GetC(M_78, "t1", ref _ic1188[181]), double.PositiveInfinity)) && SEqN(GetC(M_78, "t2", ref _ic1188[182]), double.PositiveInfinity))) {
SetC(M_78, "t2", ((V)(Max(ToNum(busyTo_1177), ToNum(Add(GetC(M_78, "t1", ref _ic1188[183]), ((V)(1500D))))))), ref _ic1188[184]);
}
return default;
}, 0, "schedule", false);
redraw_129 = Fn((V _self1207, int _argc1208, V lo_1214, V _a1211, V _a1212, V _a1213, V[] _rest1209) => {
IC[] _ic1215 = _ic;
if (_self1207.IsNullish) _self1207 = GlobalV;
SetC(court_80, "innerHTML", ((V)("")), ref _ic1215[185]);
Call(drawCourt_81, V.Undef, court_80, lo_1214);
return default;
}, 1, "redraw", false);
startMove_130 = Fn((V _self1216, int _argc1217, V t_1223, V _a1220, V _a1221, V _a1222, V[] _rest1218) => {
MC[] _mc1241 = _mc;
IC[] _ic1242 = _ic;
double to_1224 = 0;
V a1_1225 = default;
V d1_1226 = default;
if (_self1216.IsNullish) _self1216 = GlobalV;
to_1224 = ((spot_125 + 1D) % ToNum(GetLen(SPOTS_123)));
{ V _t1227 = GetIdx(SPOTS_123, to_1224);
{ V _t1228 = ListOf(_t1227);
{ V _t1229 = GetIdx(_t1228, 0D);
a1_1225 = _t1229; }
{ V _t1230 = GetIdx(_t1228, 1D);
d1_1226 = _t1230; }
} }
InvokeC(balls_101, "forEach", ref _mc1241[95], Fn((V _arrowThis1238, int _argc1231, V b_1237, V _a1234, V _a1235, V _a1236, V[] _rest1232) => {
MC[] _mc1240 = _mc;
IC[] _ic1239 = _ic;
InvokeC(GetC(b_1237, "g", ref _ic1239[186]), "remove", ref _mc1240[93]);
InvokeC(GetC(b_1237, "sh", ref _ic1239[187]), "remove", ref _mc1240[94]);
return default;
}, 1, "", true));
balls_101 = Arr();
mv_128 = Lit(ref _sh[130], _ln[130], t_1223, GetC(V_54, "a", ref _ic1242[188]), GetC(V_54, "d", ref _ic1242[189]), a1_1225, d1_1226, ((V)(Sign((ToNum(a1_1225) - ToNum(GetC(V_54, "a", ref _ic1242[190])))))), ((V)(H1243(ToNum(GetC(V_54, "a", ref _ic1242[191])), ToNum(a1_1225)))), ((V)(0D)));
spot_125 = to_1224;
atSpot_126 = 0D;
wantMove_127 = (false ? V.True : V.False);
InvokeC(GetC(court_80, "classList", ref _ic1242[192]), "add", ref _mc1241[96], ((V)("yg-cam")));
if (Truthy((GetC(ctx_37, "addTime", ref _ic1242[193]) is var _t1246 && !Truthy(_t1246) ? _t1246 : GetC(ctx_37, "playing", ref _ic1242[194])))) {
InvokeC(ctx_37, "addTime", ref _mc1241[97], ((V)((ToNum(GetC(mv_128, "ms", ref _ic1242[195])) / 1000D))));
}
InvokeC(ctx_37, "toast", ref _mc1241[98], ((V)("New spot!")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.6))), ((V)("#ffe36e")));
return default;
}, 1, "startMove", false);
stepMove_131 = Fn((V _self1247, int _argc1248, V t_1254, V _a1251, V _a1252, V _a1253, V[] _rest1249) => {
MC[] _mc1258 = _mc;
IC[] _ic1257 = _ic;
V u_1255 = default;
V e_1256 = default;
if (_self1247.IsNullish) _self1247 = GlobalV;
if (!(Truthy(mv_128))) {
return default;
}
u_1255 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1254) - ToNum(GetC(mv_128, "t0", ref _ic1257[196]))) / ToNum(GetC(mv_128, "ms", ref _ic1257[197]))))), ((V)(0D)), ((V)(1D)));
e_1256 = Call(SM_65, V.Undef, u_1255);
Call(setView_73, V.Undef, Call(lerp_19, V.Undef, GetC(mv_128, "a0", ref _ic1257[198]), GetC(mv_128, "a1", ref _ic1257[199]), e_1256), Call(lerp_19, V.Undef, GetC(mv_128, "d0", ref _ic1257[200]), GetC(mv_128, "d1", ref _ic1257[201]), e_1256));
lastHx_93 = V.Null;
if (GeN(u_1255, 1D)) {
mv_128 = V.Null;
InvokeC(GetC(court_80, "classList", ref _ic1257[202]), "remove", ref _mc1258[99], ((V)("yg-cam")));
Call(redraw_129, V.Undef, (false ? V.True : V.False));
} else {
Call(redraw_129, V.Undef, (!(!(Truthy(GetC(YG_16, "camLite", ref _ic1257[203])))) ? V.True : V.False));
}
return default;
}, 1, "stepMove", false);
goSpot_132 = Fn((V _self1259, int _argc1260, V i_1266, V _a1263, V _a1264, V _a1265, V[] _rest1261) => {
MC[] _mc1270 = _mc;
IC[] _ic1269 = _ic;
V a_1267 = default;
V d_1268 = default;
if (_self1259.IsNullish) _self1259 = GlobalV;
if (Truthy(mv_128)) {
mv_128 = V.Null;
InvokeC(GetC(court_80, "classList", ref _ic1269[204]), "remove", ref _mc1270[100], ((V)("yg-cam")));
}
spot_125 = (ToNum(i_1266) % ToNum(GetLen(SPOTS_123)));
atSpot_126 = 0D;
wantMove_127 = (false ? V.True : V.False);
{ V _t1271 = GetIdx(SPOTS_123, spot_125);
{ V _t1272 = ListOf(_t1271);
{ V _t1273 = GetIdx(_t1272, 0D);
a_1267 = _t1273; }
{ V _t1274 = GetIdx(_t1272, 1D);
d_1268 = _t1274; }
} }
if (Truthy((((SEq(a_1267, GetC(V_54, "a", ref _ic1269[205])) && SEq(d_1268, GetC(V_54, "d", ref _ic1269[206]))) ? V.True : V.False) is var _t1275 && !Truthy(_t1275) ? _t1275 : GetC(court_80, "firstChild", ref _ic1269[207])))) {
return default;
}
Call(setView_73, V.Undef, a_1267, d_1268);
lastHx_93 = V.Null;
Call(redraw_129, V.Undef, (false ? V.True : V.False));
return default;
}, 1, "goSpot", false);
poseMe_133 = Fn((V _self1276, int _argc1277, V t_1283, V _a1280, V _a1281, V _a1282, V[] _rest1278) => {
MC[] _mc1307 = _mc;
IC[] _ic1291 = _ic;
V E_1284 = default;
double tc_1285 = 0;
double tm_1286 = 0;
double yw_1287 = 0;
if (_self1276.IsNullish) _self1276 = GlobalV;
E_1284 = Lit(ref _sh[131], _ln[131], ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
if (Truthy(thr_111)) {
V u_1288 = default;
V k_1289 = default;
V w_1290 = default;
u_1288 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1283) - ToNum(GetC(thr_111, "t0", ref _ic1291[208]))) / Max(1D, (ToNum(GetC(thr_111, "tL", ref _ic1291[209])) - ToNum(GetC(thr_111, "t0", ref _ic1291[210]))))))), ((V)(0D)), ((V)(1D)));
k_1289 = GetC(thr_111, "k", ref _ic1291[211]);
w_1290 = Lit(ref _sh[132], _ln[132], ((V)((128D - (34D * ToNum(k_1289))))), ((V)((128D - (34D * ToNum(k_1289))))), ((V)(((-1.6) * ToNum(k_1289)))), ((V)((0.12 * ToNum(k_1289)))));
E_1284 = Lit(ref _sh[133], _ln[133], Call(lerp_19, V.Undef, GetC(w_1290, "armL", ref _ic1291[212]), ((V)(172D)), ((V)(H1292(ToNum(u_1288))))), Call(lerp_19, V.Undef, GetC(w_1290, "armR", ref _ic1291[213]), ((V)(172D)), ((V)(H1292(ToNum(u_1288))))), Call(lerp_19, V.Undef, GetC(w_1290, "lift", ref _ic1291[214]), ((V)(7D)), ((V)(H1292(ToNum(u_1288))))), Call(lerp_19, V.Undef, GetC(w_1290, "sq", ref _ic1291[215]), ((V)((-0.1))), ((V)(H1292(ToNum(u_1288))))), ((V)(((ToNum(GetC(thr_111, "a", ref _ic1291[216])) * 6D) * (1D - ToNum(u_1288))))), ((V)(0D)));
} else {
if (Truthy((lastThrow_112 is var _t1294 && !Truthy(_t1294) ? _t1294 : (((ToNum(t_1283) - ToNum(GetC(lastThrow_112, "tL", ref _ic1291[217]))) < 900D) ? V.True : V.False)))) {
double tt_1295 = 0;
double up_1296 = 0;
tt_1295 = (ToNum(t_1283) - ToNum(GetC(lastThrow_112, "tL", ref _ic1291[218])));
up_1296 = ((tt_1295 < 360D) ? 1D : (1D - ToNum(Call(SM_65, V.Undef, ((V)(((tt_1295 - 360D) / 360D)))))));
SetC(E_1284, "armL", SetC(E_1284, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(172D)), ((V)(up_1296))), ref _ic1291[219]), ref _ic1291[220]);
SetC(E_1284, "lift", ((V)(((tt_1295 < 380D) ? ((7D + (FdLibm.Sin((Min(1D, (tt_1295 / 380D)) * System.Math.PI)) * 5D)) - (7D * ToNum(Call(SM_65, V.Undef, ((V)((tt_1295 / 380D))))))) : 0D))), ref _ic1291[221]);
SetC(E_1284, "sq", ((V)(((tt_1295 < 380D) ? ((-0.1) * (1D - (tt_1295 / 380D))) : (0.08 * FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)(((tt_1295 - 380D) / 260D))), ((V)(0D)), ((V)(1D)))) * System.Math.PI)))))), ref _ic1291[222]);
}
}
if (Truthy((held_102 is var _t1297 && !Truthy(_t1297) ? _t1297 : (!(Truthy(thr_111)) ? V.True : V.False)))) {
V k_1298 = default;
V kk_1299 = default;
V born_1300 = default;
k_1298 = (Truthy((aim_110 is var _t1301 && !Truthy(_t1301) ? _t1301 : GetC(aim_110, "p", ref _ic1291[225]))) ? GetC(GetC(aim_110, "p", ref _ic1291[223]), "k", ref _ic1291[224]) : ((V)(0D)));
kk_1299 = SetC(held_102, "kk", Call(lerp_19, V.Undef, (GetC(held_102, "kk", ref _ic1291[226]) is var _t1302 && Truthy(_t1302) ? _t1302 : ((V)(0D))), k_1298, ((V)(0.35))), ref _ic1291[227]);
born_1300 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1283) - ToNum(GetC(held_102, "born", ref _ic1291[228]))) / 260D))), ((V)(0D)), ((V)(1D)));
SetC(E_1284, "armL", Call(lerp_19, V.Undef, GetC(E_1284, "armL", ref _ic1291[229]), ((V)((128D - (34D * ToNum(kk_1299))))), born_1300), ref _ic1291[230]);
SetC(E_1284, "armR", Call(lerp_19, V.Undef, GetC(E_1284, "armR", ref _ic1291[231]), ((V)((128D - (34D * ToNum(kk_1299))))), born_1300), ref _ic1291[232]);
OpSetC(E_1284, "sq", 0, ((V)((0.12 * ToNum(kk_1299)))), ref _ic1291[233]);
OpSetC(E_1284, "lift", 0, ((V)(((-1.6) * ToNum(kk_1299)))), ref _ic1291[234]);
OpSetC(E_1284, "tilt", 0, ((V)((Truthy((aim_110 is var _t1303 && !Truthy(_t1303) ? _t1303 : GetC(aim_110, "p", ref _ic1291[237]))) ? ((ToNum(GetC(GetC(aim_110, "p", ref _ic1291[235]), "a", ref _ic1291[236])) * 6D) * ToNum(kk_1299)) : 0D))), ref _ic1291[238]);
}
tc_1285 = (ToNum(t_1283) - ToNum(cheerT_106));
if ((tc_1285 < 700D)) {
double u_1304 = 0;
double s_1305 = 0;
u_1304 = (tc_1285 / 700D);
s_1305 = FdLibm.Sin((u_1304 * System.Math.PI));
OpSetC(E_1284, "lift", 0, ((V)((s_1305 * 9D))), ref _ic1291[239]);
SetC(E_1284, "armL", Call(lerp_19, V.Undef, GetC(E_1284, "armL", ref _ic1291[240]), ((V)((150D + (20D * FdLibm.Sin((tc_1285 / 60D)))))), ((V)(s_1305))), ref _ic1291[241]);
SetC(E_1284, "armR", Call(lerp_19, V.Undef, GetC(E_1284, "armR", ref _ic1291[242]), ((V)((150D - (20D * FdLibm.Sin((tc_1285 / 60D)))))), ((V)(s_1305))), ref _ic1291[243]);
SetC(E_1284, "smile", ((V)(s_1305)), ref _ic1291[244]);
}
tm_1286 = (ToNum(t_1283) - ToNum(missT_107));
if (((tm_1286 < 600D) && (tc_1285 > 700D))) {
double s_1306 = 0;
s_1306 = FdLibm.Sin(((tm_1286 / 600D) * System.Math.PI));
OpSetC(E_1284, "sq", 0, ((V)((0.05 * s_1306))), ref _ic1291[245]);
OpSetC(E_1284, "armL", 1, ((V)((14D * s_1306))), ref _ic1291[246]);
OpSetC(E_1284, "armR", 1, ((V)((14D * s_1306))), ref _ic1291[247]);
}
InvokeC(me_98, "pose", ref _mc1307[101], E_1284);
yw_1287 = (((180D - ((ToNum(Add(PH0_71, GetC(V_54, "a", ref _ic1291[248]))) * 57.3) * 0.8)) + (FdLibm.Sin((ToNum(t_1283) / 900D)) * 4D)) + (ToNum(GetC(E_1284, "tilt", ref _ic1291[249])) * 0.6));
if (Truthy(mv_128)) {
V u_1308 = default;
double w_1309 = 0;
u_1308 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1283) - ToNum(GetC(mv_128, "t0", ref _ic1291[250]))) / ToNum(GetC(mv_128, "ms", ref _ic1291[251]))))), ((V)(0D)), ((V)(1D)));
w_1309 = FdLibm.Sin((System.Math.PI * ToNum(u_1308)));
yw_1287 = (yw_1287 - ((ToNum(GetC(mv_128, "dir", ref _ic1291[252])) * 72D) * w_1309));
InvokeC(me_98, "walk", ref _mc1307[102], ((V)((ToNum(t_1283) - ToNum((GetC(mv_128, "lt", ref _ic1291[253]) is var _t1310 && Truthy(_t1310) ? _t1310 : t_1283))))), ((V)((0.4 + (0.6 * w_1309)))), ((V)(0D)));
SetC(mv_128, "lt", t_1283, ref _ic1291[254]);
}
InvokeC(me_98, "yaw", ref _mc1307[103], ((V)(yw_1287)));
return default;
}, 1, "poseMe", false);
pawsAt_134 = FnTup((V _self1311, int _argc1312, V _a1314, V _a1315, V _a1316, V _a1317, V[] _rest1313) => {
IC[] _ic1327 = _ic;
V I_1318 = default;
V L_1319 = default;
V R_1320 = default;
V sz_1321 = default;
double sx_1322 = 0;
double sy_1323 = 0;
V zc_1324 = default;
Tup p0_1325 = default;
Tup w_1326 = default;
if (_self1311.IsNullish) _self1311 = GlobalV;
I_1318 = GetC(me_98, "I", ref _ic1327[255]);
L_1319 = ((I_1318 is var _t1328 && !Truthy(_t1328) ? _t1328 : GetC(I_1318, "W", ref _ic1327[256])) is var _t1329 && !Truthy(_t1329) ? _t1329 : GetC(GetC(I_1318, "W", ref _ic1327[257]), "pawL", ref _ic1327[258]));
R_1320 = ((I_1318 is var _t1330 && !Truthy(_t1330) ? _t1330 : GetC(I_1318, "W", ref _ic1327[259])) is var _t1331 && !Truthy(_t1331) ? _t1331 : GetC(GetC(I_1318, "W", ref _ic1327[260]), "pawR", ref _ic1327[261]));
if (((!(Truthy(L_1319)) || !(Truthy(R_1320))) || !(IsFiniteV(Add(Add(Add(GetI(L_1319, 0), GetI(L_1319, 1)), GetI(R_1320, 0)), GetI(R_1320, 1)))))) {
return Tup.Of(V.Null);
}
sz_1321 = GetC(me_98, "size", ref _ic1327[262]);
sx_1322 = ((ToNum(GetC(me_98, "x", ref _ic1327[263])) - (ToNum(sz_1321) / 2D)) + ((ToNum(Add(GetI(L_1319, 0), GetI(R_1320, 0))) / 200D) * ToNum(sz_1321)));
sy_1323 = ((ToNum(GetC(me_98, "y", ref _ic1327[264])) - (ToNum(sz_1321) * 0.93)) + ((ToNum(Add(GetI(L_1319, 1), GetI(R_1320, 1))) / 200D) * ToNum(sz_1321)));
zc_1324 = CallT(toC_55, V.Undef, GetI(HOLD_68, 0), GetI(HOLD_68, 2)).Get(1);
p0_1325 = CallT(P0_42, V.Undef, ((V)(0D)), ((V)(0D)), zc_1324);
w_1326 = CallT(fromC_56, V.Undef, ((V)(((sx_1322 - ToNum(p0_1325.Get(0))) / ToNum(p0_1325.Get(2))))), zc_1324);
return new Tup(w_1326.Get(0), ((V)((((ToNum(p0_1325.Get(1)) - sy_1323) / ToNum(p0_1325.Get(2))) + (BR_44 * 0.3)))), w_1326.Get(1));
return default;
}, 0, "pawsAt", false);
{ V _t1332 = ctx_37;
if (_t1332.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1332));
{ V _t1333 = Get(_t1332, "bg");
bg_38 = _t1333; }
{ V _t1334 = Get(_t1332, "fg");
fg_39 = _t1334; }
{ V _t1335 = Get(_t1332, "W");
W_40 = _t1335; }
{ V _t1336 = Get(_t1332, "H");
H_41 = _t1336; } }
P0_42 = InvokeC(YG_16, "cam", ref _mc1337[104], ((V)(2.4)), ((V)(1.9)), ((V)(166D)), ((V)(112D)));
G_43 = 9.8;
BR_44 = 0.12;
RR_45 = 0.23;
RT_46 = 0.018;
RY_47 = 3.05;
RZ_48 = 5D;
BZ_49 = 5.38;
PZ_50 = 5.72;
GZ_51 = 7.6;
DW_52 = 4.2;
D0_53 = (RZ_48 - 1.2);
V_54 = Lit(ref _sh[134], _ln[134], ((V)(0D)), ((V)(D0_53)), ((V)(1D)), ((V)(0D)));
toC_55 = FnTup((V _arrowThis1346, int _argc1338, V x_1344, V z_1345, V _a1342, V _a1343, V[] _rest1339) => {
IC[] _ic1348 = _ic;
double dz_1347 = 0;
dz_1347 = (ToNum(z_1345) - RZ_48);
return new Tup(((V)(((ToNum(x_1344) * ToNum(GetC(V_54, "c", ref _ic1348[265]))) + (dz_1347 * ToNum(GetC(V_54, "s", ref _ic1348[266])))))), ((V)((((ToNum(Add(((V)(RZ_48)), GetC(V_54, "d", ref _ic1348[267]))) - D0_53) - (ToNum(x_1344) * ToNum(GetC(V_54, "s", ref _ic1348[268])))) + (dz_1347 * ToNum(GetC(V_54, "c", ref _ic1348[269])))))));
return default;
}, 2, "", true);
fromC_56 = FnTup((V _arrowThis1357, int _argc1349, V x_1355, V z_1356, V _a1353, V _a1354, V[] _rest1350) => {
IC[] _ic1359 = _ic;
double zr_1358 = 0;
zr_1358 = (((ToNum(z_1356) - RZ_48) - ToNum(GetC(V_54, "d", ref _ic1359[270]))) + D0_53);
return new Tup(((V)(((ToNum(x_1355) * ToNum(GetC(V_54, "c", ref _ic1359[271]))) - (zr_1358 * ToNum(GetC(V_54, "s", ref _ic1359[272])))))), ((V)(((RZ_48 + (ToNum(x_1355) * ToNum(GetC(V_54, "s", ref _ic1359[273])))) + (zr_1358 * ToNum(GetC(V_54, "c", ref _ic1359[274])))))));
return default;
}, 2, "", true);
P_57 = Fn((V _arrowThis1369, int _argc1360, V x_1366, V y_1367, V z_1368, V _a1365, V[] _rest1361) => {
Tup c_1370 = default;
c_1370 = CallT(toC_55, V.Undef, x_1366, z_1368);
return Call(P0_42, V.Undef, c_1370.Get(0), y_1367, c_1370.Get(1));
return default;
}, 3, "", true);
FZ_58 = 0.95;
PX_59 = 0D;
TH_60 = ((62D * System.Math.PI) / 180D);
THROW_61 = 120D;
PULL_62 = 95D;
DT_63 = (1D / 240D);
LIFE_64 = 3.2;
SM_65 = GetC(YG_16, "SM", ref _ic1371[275]);
eo_66 = Fn((V _arrowThis1378, int _argc1372, V u_1293, V _a1375, V _a1376, V _a1377, V[] _rest1373) => {
return ((V)((1D - ((1D - ToNum(u_1293)) * (1D - ToNum(u_1293))))));
}, 1, "", true);
ei_67 = Fn((V _arrowThis1386, int _argc1379, V u_1385, V _a1382, V _a1383, V _a1384, V[] _rest1380) => {
return ((V)((ToNum(u_1385) * ToNum(u_1385))));
}, 1, "", true);
HOLD_68 = V.Undef;
REL_69 = V.Undef;
L0_70 = V.Undef;
PH0_71 = V.Undef;
vMid_72 = V.Undef;
Call(setView_73, V.Undef, ((V)(0D)), ((V)(D0_53)));
vOf_74 = Fn((V _arrowThis1394, int _argc1387, V k_1393, V _a1390, V _a1391, V _a1392, V[] _rest1388) => {
return ((V)((ToNum(vMid_72) * (0.94 + (0.12 * ToNum(k_1393))))));
}, 1, "", true);
AMP_75 = 0.75;
W1_76 = 0.9;
W2_77 = 1.35;
M_78 = Lit(ref _sh[135], _ln[135], ((V)(double.PositiveInfinity)), ((V)(double.PositiveInfinity)));
hxAt_79 = Fn((V _arrowThis1402, int _argc1395, V t_1401, V _a1398, V _a1399, V _a1400, V[] _rest1396) => {
IC[] _ic1405 = _ic;
double a_1403 = 0;
double ph_1404 = 0;
if (Truthy((GetC(api_135, "_still", ref _ic1405[276]) is var _t1406 && Truthy(_t1406) ? _t1406 : (Le(t_1401, GetC(M_78, "t1", ref _ic1405[277])) ? V.True : V.False)))) {
return ((V)(0D));
}
a_1403 = (AMP_75 * Min(1D, ((ToNum(t_1401) - ToNum(GetC(M_78, "t1", ref _ic1405[278]))) / 1500D)));
ph_1404 = (Le(t_1401, GetC(M_78, "t2", ref _ic1405[283])) ? (((ToNum(t_1401) - ToNum(GetC(M_78, "t1", ref _ic1405[279]))) / 1000D) * W1_76) : ((((ToNum(GetC(M_78, "t2", ref _ic1405[280])) - ToNum(GetC(M_78, "t1", ref _ic1405[281]))) / 1000D) * W1_76) + (((ToNum(t_1401) - ToNum(GetC(M_78, "t2", ref _ic1405[282]))) / 1000D) * W2_77)));
return ((V)((FdLibm.Sin(ph_1404) * a_1403)));
return default;
}, 1, "", true);
court_80 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[136], _ln[136], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_40).S(" ").V(H_41).End())), ((V)("yg-layer")), ((V)("none")), ((V)("overflow:visible"))));
InvokeC(GetC(bg_38, "parentNode", ref _ic1371[284]), "insertBefore", ref _mc1337[105], court_80, bg_38);
Call(drawCourt_81, V.Undef, court_80);
shG_82 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
hoopG_83 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
backG_84 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_83);
slotB_85 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_83);
frontG_86 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_83);
pathG_87 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
slotH_88 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
bandG_89 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_39);
{
V d_1407 = default;
d_1407 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_38);
SetC(d_1407, "innerHTML", ((V)(string.Concat("<linearGradient id=\"hcPole\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#2c2c36\"/><stop offset=\"0.45\" stop-color=\"#6a6a7a\"/><stop offset=\"1\" stop-color=\"#2c2c36\"/></linearGradient>", "<linearGradient id=\"hcPad\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#1f4fa8\"/><stop offset=\"0.45\" stop-color=\"#3f7fe0\"/><stop offset=\"1\" stop-color=\"#1f4fa8\"/></linearGradient>", "<linearGradient id=\"hcBoard\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.92\"/><stop offset=\"1\" stop-color=\"#d9ecf8\" stop-opacity=\"0.92\"/></linearGradient>"))), ref _ic1371[285]);
}
hx_90 = ((V)(0D));
netSw_91 = 0D;
netAt_92 = ((V)((-9D)));
lastHx_93 = V.Null;
posAt_97 = FnTup((V _arrowThis1416, int _argc1408, V S1_1414, V t_1415, V _a1412, V _a1413, V[] _rest1409) => {
IC[] _ic1422 = _ic;
V f_1417 = default;
double i_1418 = 0;
double u_1419 = 0;
V A_1420 = default;
V B_1421 = default;
f_1417 = Call(cl_18, V.Undef, ((V)((ToNum(t_1415) / DT_63))), ((V)(0D)), ((V)((ToNum(GetLen(GetC(S1_1414, "pos", ref _ic1422[286]))) - 1.001))));
i_1418 = System.Math.Floor(ToNum(f_1417));
u_1419 = (ToNum(f_1417) - i_1418);
A_1420 = GetIdx(GetC(S1_1414, "pos", ref _ic1422[287]), i_1418);
B_1421 = GetIdx(GetC(S1_1414, "pos", ref _ic1422[288]), (i_1418 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetI(A_1420, 0), GetI(B_1421, 0), ((V)(u_1419))), Call(lerp_19, V.Undef, GetI(A_1420, 1), GetI(B_1421, 1), ((V)(u_1419))), Call(lerp_19, V.Undef, GetI(A_1420, 2), GetI(B_1421, 2), ((V)(u_1419))));
return default;
}, 2, "", true);
me_98 = InvokeC(ctx_37, "creature", ref _mc1337[106], GetC(ctx_37, "playerKey", ref _ic1371[289]), Lit(ref _sh[137], _ln[137], ((V)(180D))));
f0_99 = CallT(P_57, V.Undef, ((V)(PX_59)), ((V)(0D)), ((V)((0.25 + FZ_58))));
InvokeC(me_98, "set", ref _mc1337[107], f0_99.Get(0), f0_99.Get(1), ((V)((1.12 * ToNum(f0_99.Get(2))))));
meSh_100 = Invoke(YG_16, "shadow", shG_82, Add(f0_99.Get(0), ((V)(((10D * ToNum(f0_99.Get(2))) / 101.4)))), ((V)((ToNum(f0_99.Get(1)) - 2D))), ((V)(((46D * ToNum(f0_99.Get(2))) / 101.4))), ((V)(0.2)));
balls_101 = Arr();
held_102 = V.Null;
nextAt_103 = ((V)(0D));
streak_104 = 0D;
fire_105 = 0D;
cheerT_106 = ((V)((-9D)));
missT_107 = ((V)((-9D)));
made_108 = 0D;
tNow_109 = ((V)(0D));
aim_110 = V.Null;
thr_111 = V.Null;
lastThrow_112 = V.Null;
clangAt_113 = ((V)(0D));
SPOTS_123 = InvokeC(Arr(Arr(((V)(0D)), ((V)(D0_53))), Arr(((V)(32D)), ((V)(D0_53))), Arr(((V)(52D)), ((V)((D0_53 - 0.1)))), Arr(((V)(0D)), ((V)((D0_53 + 0.8)))), Arr(((V)((-52D))), ((V)((D0_53 - 0.1)))), Arr(((V)((-32D))), ((V)(D0_53)))), "map", ref _mc1337[108], FnTup((V _arrowThis1434, int _argc1423, V _a1425, V _a1426, V _a1427, V _a1428, V[] _rest1424) => {
V a_1431 = default;
V d_1433 = default;
{ V _t1429 = ListOf(_a1425);
{ V _t1430 = GetIdx(_t1429, 0D);
a_1431 = _t1430; }
{ V _t1432 = GetIdx(_t1429, 1D);
d_1433 = _t1432; }
}
return new Tup(((V)(((ToNum(a_1431) * System.Math.PI) / 180D))), d_1433);
}, 1, "", true));
moveMs_124 = Fn((V _arrowThis1441, int _argc1435, V a0_1245, V a1_1244, V _a1439, V _a1440, V[] _rest1436) => {
return ((V)(Round((700D + (((14D * System.Math.Abs((ToNum(a1_1244) - ToNum(a0_1245)))) * 180D) / System.Math.PI)))));
}, 2, "", true);
spot_125 = 0D;
atSpot_126 = 0D;
wantMove_127 = (false ? V.True : V.False);
mv_128 = V.Null;
api_135 = NewObj(20).Put("start", Fn((V _self1442, int _argc1443, V _a1445, V _a1446, V _a1447, V _a1448, V[] _rest1444) => {
MC[] _mc1459 = _mc;
IC[] _ic1460 = _ic;
if (_self1442.IsNullish) _self1442 = GlobalV;
Call(goSpot_132, V.Undef, ((V)(0D)));
if (!(Truthy(held_102))) {
held_102 = Call(mkBall_114, V.Undef);
}
InvokeC(balls_101, "forEach", ref _mc1459[111], Fn((V _arrowThis1456, int _argc1449, V b_1455, V _a1452, V _a1453, V _a1454, V[] _rest1450) => {
MC[] _mc1458 = _mc;
IC[] _ic1457 = _ic;
InvokeC(GetC(b_1455, "g", ref _ic1457[290]), "remove", ref _mc1458[109]);
InvokeC(GetC(b_1455, "sh", ref _ic1457[291]), "remove", ref _mc1458[110]);
return default;
}, 1, "", true));
balls_101 = Arr();
streak_104 = 0D;
fire_105 = 0D;
made_108 = 0D;
SetC(M_78, "t1", SetC(M_78, "t2", ((V)(double.PositiveInfinity)), ref _ic1460[292]), ref _ic1460[293]);
hx_90 = ((V)(0D));
lastHx_93 = V.Null;
aim_110 = V.Null;
thr_111 = V.Null;
Call(drawPath_117, V.Undef, V.Null);
return default;
}, 0, "start", false)).Put("down", Fn((V _self1461, int _argc1462, V p_1468, V _a1465, V _a1466, V _a1467, V[] _rest1463) => {
IC[] _ic1469 = _ic;
if (_self1461.IsNullish) _self1461 = GlobalV;
if (Truthy(mv_128)) {
return default;
}
aim_110 = Lit(ref _sh[138], _ln[138], GetC(p_1468, "x", ref _ic1469[294]), GetC(p_1468, "y", ref _ic1469[295]), GetC(p_1468, "x", ref _ic1469[296]), GetC(p_1468, "y", ref _ic1469[297]), V.Null, V.Null);
return default;
}, 1, "down", false)).Put("move", Fn((V _self1470, int _argc1471, V p_1477, V _a1474, V _a1475, V _a1476, V[] _rest1472) => {
IC[] _ic1478 = _ic;
if (_self1470.IsNullish) _self1470 = GlobalV;
if (!(Truthy(aim_110))) {
return default;
}
SetC(aim_110, "x", GetC(p_1477, "x", ref _ic1478[298]), ref _ic1478[299]);
SetC(aim_110, "y", GetC(p_1477, "y", ref _ic1478[300]), ref _ic1478[301]);
return default;
}, 1, "move", false)).Put("up", Fn((V _self1479, int _argc1480, V p_1486, V _a1483, V _a1484, V _a1485, V[] _rest1481) => {
IC[] _ic1489 = _ic;
V pp_1487 = default;
V S0_1488 = default;
if (_self1479.IsNullish) _self1479 = GlobalV;
if (!(Truthy(aim_110))) {
return default;
}
if (Truthy(p_1486)) {
SetC(aim_110, "x", GetC(p_1486, "x", ref _ic1489[302]), ref _ic1489[303]);
SetC(aim_110, "y", GetC(p_1486, "y", ref _ic1489[304]), ref _ic1489[305]);
}
if (Truthy(((!(Truthy(held_102)) ? V.True : V.False) is var _t1490 && Truthy(_t1490) ? _t1490 : thr_111))) {
aim_110 = V.Null;
Call(drawPath_117, V.Undef, V.Null);
return default;
}
pp_1487 = Call(pullOf_116, V.Undef, Lit(ref _sh[139], _ln[139], ((V)((ToNum(GetC(aim_110, "x", ref _ic1489[306])) - ToNum(GetC(aim_110, "x0", ref _ic1489[307]))))), ((V)((ToNum(GetC(aim_110, "y", ref _ic1489[308])) - ToNum(GetC(aim_110, "y0", ref _ic1489[309])))))));
S0_1488 = GetC(aim_110, "S", ref _ic1489[310]);
if (!(Truthy(pp_1487))) {
aim_110 = V.Null;
Call(drawPath_117, V.Undef, V.Null);
return default;
}
Call(release_118, V.Undef, GetC(pp_1487, "k", ref _ic1489[311]), GetC(pp_1487, "a", ref _ic1489[312]), S0_1488);
return default;
}, 1, "up", false)).Put("key", Fn((V _self1491, int _argc1492, V k_1498, V dn_1499, V _a1496, V _a1497, V[] _rest1493) => {
if (_self1491.IsNullish) _self1491 = GlobalV;
if (Truthy((dn_1499 is var _t1500 && !Truthy(_t1500) ? _t1500 : ((SEqS(k_1498, " ") || SEqS(k_1498, "ArrowUp")) ? V.True : V.False)))) {
if (Truthy((held_102 is var _t1501 && !Truthy(_t1501) ? _t1501 : (!(Truthy(thr_111)) ? V.True : V.False)))) {
Call(release_118, V.Undef, ((V)(0.5)), ((V)(0D)));
}
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_aim", Fn((V _arrowThis1510, int _argc1502, V k_1508, V a_1509, V _a1506, V _a1507, V[] _rest1503) => {
aim_110 = Lit(ref _sh[141], _ln[141], ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.45))), ((V)(((ToNum(W_40) / 2D) - (ToNum(a_1509) * 60D)))), ((V)((((ToNum(H_41) * 0.45) + 16D) + (ToNum(k_1508) * PULL_62)))), Lit(ref _sh[140], _ln[140], k_1508, a_1509), V.Null);
return default;
}, 2, "_aim", true)).Put("_shoot", Fn((V _arrowThis1519, int _argc1511, V k_1517, V a_1518, V _a1515, V _a1516, V[] _rest1512) => {
if (Truthy((held_102 is var _t1520 && !Truthy(_t1520) ? _t1520 : (!(Truthy(thr_111)) ? V.True : V.False)))) {
Call(release_118, V.Undef, k_1517, (a_1518.IsNullish ? ((V)(0D)) : a_1518));
}
return default;
}, 2, "_shoot", true)).Put("_sim", Fn((V _arrowThis1530, int _argc1521, V k_1527, V a_1528, V tL_1529, V _a1526, V[] _rest1522) => {
IC[] _ic1532 = _ic;
V S1_1531 = default;
S1_1531 = Call(sim_96, V.Undef, k_1527, a_1528, (tL_1529.IsNullish ? tNow_109 : tL_1529));
return Lit(ref _sh[142], _ln[142], GetC(S1_1531, "scored", ref _ic1532[313]), GetC(S1_1531, "swish", ref _ic1532[314]));
return default;
}, 3, "_sim", true)).Put("_balls", Fn((V _arrowThis1539, int _argc1533, V _a1535, V _a1536, V _a1537, V _a1538, V[] _rest1534) => {
MC[] _mc1549 = _mc;
return InvokeC(balls_101, "map", ref _mc1549[112], FnTup((V _arrowThis1547, int _argc1540, V b_1546, V _a1543, V _a1544, V _a1545, V[] _rest1541) => {
IC[] _ic1548 = _ic;
return new Tup(GetC(GetC(b_1546, "S", ref _ic1548[315]), "scored", ref _ic1548[316]), GetC(b_1546, "fired", ref _ic1548[317]));
}, 1, "", true));
}, 0, "_balls", true)).Put("_M", M_78).Put("_still", (false ? V.True : V.False)).Put("_ready", Fn((V _arrowThis1556, int _argc1550, V _a1552, V _a1553, V _a1554, V _a1555, V[] _rest1551) => {
return (((!(!(Truthy(held_102))) && !(Truthy(thr_111))) && !(Truthy(aim_110))) ? V.True : V.False);
}, 0, "_ready", true)).Put("timeUp", Fn((V _self1557, int _argc1558, V _a1560, V _a1561, V _a1562, V _a1563, V[] _rest1559) => {
MC[] _mc1564 = _mc;
if (_self1557.IsNullish) _self1557 = GlobalV;
aim_110 = V.Null;
Call(drawPath_117, V.Undef, V.Null);
InvokeC(ctx_37, "finish", ref _mc1564[113], Lit(ref _sh[143], _ln[143], ((V)(JsStrBuf.Begin().N(made_108).S(" basket").S(((made_108 == 1D) ? "" : "s")).End()))));
return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1565, int _argc1566, V st_1572, V _a1569, V _a1570, V _a1571, V[] _rest1567) => {
if (_self1565.IsNullish) _self1565 = GlobalV;
if (GeN(st_1572, 2D)) {
cheerT_106 = tNow_109;
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self1573, int _argc1574, V _a1576, V _a1577, V _a1578, V _a1579, V[] _rest1575) => {
MC[] _mc1580 = _mc;
if (_self1573.IsNullish) _self1573 = GlobalV;
InvokeC(court_80, "remove", ref _mc1580[114]);
return default;
}, 0, "destroy", false)).Put("_spot", Fn((V _arrowThis1587, int _argc1581, V _a1583, V _a1584, V _a1585, V _a1586, V[] _rest1582) => {
IC[] _ic1588 = _ic;
return Lit(ref _sh[144], _ln[144], ((V)(spot_125)), ((V)(atSpot_126)), GetC(V_54, "a", ref _ic1588[318]), GetC(V_54, "d", ref _ic1588[319]), (!(!(Truthy(mv_128))) ? V.True : V.False), (Truthy(mv_128) ? GetC(mv_128, "ms", ref _ic1588[320]) : ((V)(0D))));
}, 0, "_spot", true)).Put("_goSpot", Fn((V _arrowThis1596, int _argc1589, V i_1595, V _a1592, V _a1593, V _a1594, V[] _rest1590) => {
return Call(goSpot_132, V.Undef, i_1595);
}, 1, "_goSpot", true)).Put("_walk", Fn((V _arrowThis1603, int _argc1597, V _a1599, V _a1600, V _a1601, V _a1602, V[] _rest1598) => {
if (!(Truthy(mv_128))) {
Call(startMove_130, V.Undef, tNow_109);
Call(stepMove_131, V.Undef, tNow_109);
}
return default;
}, 0, "_walk", true)).Put("_now", Fn((V _arrowThis1610, int _argc1604, V _a1606, V _a1607, V _a1608, V _a1609, V[] _rest1605) => {
return tNow_109;
}, 0, "_now", true)).Put("update", Fn((V _self1611, int _argc1612, V dt_1618, V t_1619, V _a1616, V _a1617, V[] _rest1613) => {
MC[] _mc1634 = _mc;
IC[] _ic1623 = _ic;
if (_self1611.IsNullish) _self1611 = GlobalV;
tNow_109 = t_1619;
hx_90 = Call(hxAt_79, V.Undef, t_1619);
Call(schedule_122, V.Undef);
if (Truthy((((((wantMove_127 is var _t1620 && !Truthy(_t1620) ? _t1620 : (!(Truthy(mv_128)) ? V.True : V.False)) is var _t1621 && !Truthy(_t1621) ? _t1621 : (!(Truthy(thr_111)) ? V.True : V.False)) is var _t1622 && !Truthy(_t1622) ? _t1622 : (!(Truthy(aim_110)) ? V.True : V.False)) is var _t1624 && !Truthy(_t1624) ? _t1624 : GetC(ctx_37, "playing", ref _ic1623[321])) is var _t1635 && !Truthy(_t1635) ? _t1635 : InvokeC(balls_101, "every", ref _mc1634[115], Fn((V _arrowThis1632, int _argc1625, V b_1631, V _a1628, V _a1629, V _a1630, V[] _rest1626) => {
IC[] _ic1633 = _ic;
return (Truthy(GetC(GetC(b_1631, "S", ref _ic1633[326]), "scored", ref _ic1633[327])) ? (Gt(((V)(((ToNum(t_1619) - ToNum(GetC(b_1631, "tl", ref _ic1633[322]))) / 1000D))), Add(GetC(GetC(b_1631, "S", ref _ic1633[323]), "tScore", ref _ic1633[324]), ((V)(0.45)))) ? V.True : V.False) : GetC(b_1631, "missed", ref _ic1633[325]));
}, 1, "", true))))) {
Call(startMove_130, V.Undef, t_1619);
}
Call(stepMove_131, V.Undef, t_1619);
if (Truthy(((((!(Truthy(held_102)) && !(Truthy(thr_111))) && Gt(t_1619, nextAt_103)) ? V.True : V.False) is var _t1636 && !Truthy(_t1636) ? _t1636 : GetC(ctx_37, "playing", ref _ic1623[328])))) {
held_102 = Call(mkBall_114, V.Undef);
SetC(held_102, "pop", ((V)(0D)), ref _ic1623[329]);
}
if (Truthy((held_102 is var _t1637 && !Truthy(_t1637) ? _t1637 : (!GetC(held_102, "pop", ref _ic1623[330]).IsNullish ? V.True : V.False)))) {
SetC(held_102, "pop", ((V)(Min(1D, ((ToNum(t_1619) - ToNum(GetC(held_102, "born", ref _ic1623[331]))) / 220D)))), ref _ic1623[332]);
if (GeN(GetC(held_102, "pop", ref _ic1623[333]), 1D)) {
SetC(held_102, "pop", V.Null, ref _ic1623[334]);
}
}
if (Truthy((((aim_110 is var _t1638 && !Truthy(_t1638) ? _t1638 : held_102) is var _t1639 && !Truthy(_t1639) ? _t1639 : (!(Truthy(thr_111)) ? V.True : V.False)) is var _t1640 && !Truthy(_t1640) ? _t1640 : (!(Truthy(mv_128)) ? V.True : V.False)))) {
V pp_1641 = default;
pp_1641 = Call(pullOf_116, V.Undef, Lit(ref _sh[145], _ln[145], ((V)((ToNum(GetC(aim_110, "x", ref _ic1623[335])) - ToNum(GetC(aim_110, "x0", ref _ic1623[336]))))), ((V)((ToNum(GetC(aim_110, "y", ref _ic1623[337])) - ToNum(GetC(aim_110, "y0", ref _ic1623[338])))))));
SetC(aim_110, "p", pp_1641, ref _ic1623[339]);
if (Truthy(pp_1641)) {
SetC(aim_110, "S", Call(sim_96, V.Undef, GetC(pp_1641, "k", ref _ic1623[340]), GetC(pp_1641, "a", ref _ic1623[341]), Add(t_1619, ((V)(THROW_61)))), ref _ic1623[342]);
Call(drawPath_117, V.Undef, GetC(aim_110, "S", ref _ic1623[343]));
} else {
SetC(aim_110, "S", V.Null, ref _ic1623[344]);
SetC(pathG_87, "innerHTML", ((V)("")), ref _ic1623[345]);
SetC(bandG_89, "innerHTML", ((V)("")), ref _ic1623[346]);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[146], _ln[146], Call(r2_20, V.Undef, GetC(aim_110, "x0", ref _ic1623[347])), Call(r2_20, V.Undef, GetC(aim_110, "y0", ref _ic1623[348])), ((V)(6D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.6))), bandG_89);
}
}
if (Truthy((thr_111 is var _t1642 && !Truthy(_t1642) ? _t1642 : (Ge(t_1619, GetC(thr_111, "tL", ref _ic1623[349])) ? V.True : V.False)))) {
Call(launch_119, V.Undef);
}
if (Truthy(held_102)) {
if (Truthy(thr_111)) {
V u_1643 = default;
double e_1644 = 0;
u_1643 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1619) - ToNum(GetC(thr_111, "t0", ref _ic1623[350]))) / Max(1D, (ToNum(GetC(thr_111, "tL", ref _ic1623[351])) - ToNum(GetC(thr_111, "t0", ref _ic1623[352]))))))), ((V)(0D)), ((V)(1D)));
e_1644 = H1645(ToNum(u_1643));
SetC(held_102, "x", Call(lerp_19, V.Undef, GetI(GetC(thr_111, "from", ref _ic1623[353]), 0), GetI(REL_69, 0), ((V)(e_1644))), ref _ic1623[354]);
SetC(held_102, "y", Call(lerp_19, V.Undef, GetI(GetC(thr_111, "from", ref _ic1623[355]), 1), GetI(REL_69, 1), ((V)(e_1644))), ref _ic1623[356]);
SetC(held_102, "z", Call(lerp_19, V.Undef, GetI(GetC(thr_111, "from", ref _ic1623[357]), 2), GetI(REL_69, 2), ((V)(e_1644))), ref _ic1623[358]);
} else {
V kk_1646 = default;
V pw_1647 = default;
kk_1646 = (GetC(held_102, "kk", ref _ic1623[359]) is var _t1648 && Truthy(_t1648) ? _t1648 : ((V)(0D)));
pw_1647 = Call(pawsAt_134, V.Undef);
if (Truthy(pw_1647)) {
SetC(held_102, "x", GetI(pw_1647, 0), ref _ic1623[360]);
SetC(held_102, "y", GetI(pw_1647, 1), ref _ic1623[361]);
SetC(held_102, "z", GetI(pw_1647, 2), ref _ic1623[362]);
} else {
SetC(held_102, "x", GetI(HOLD_68, 0), ref _ic1623[363]);
SetC(held_102, "y", ((V)(((ToNum(GetI(HOLD_68, 1)) - (0.22 * ToNum(kk_1646))) + ((FdLibm.Sin((ToNum(t_1619) / 400D)) * 0.012) * (1D - ToNum(kk_1646)))))), ref _ic1623[364]);
SetC(held_102, "z", ((V)((ToNum(GetI(HOLD_68, 2)) - (0.05 * ToNum(kk_1646))))), ref _ic1623[365]);
}
SetC(held_102, "fire", ((V)(((fire_105 > 0D) ? 1D : 0D))), ref _ic1623[366]);
}
}
{
foreach (V _k1649 in new JsIter(balls_101)) {
V b_1650 = default;
b_1650 = _k1649;
double tt_1651 = 0;
Tup p_1652 = default;
V behind_1653 = default;
V lay_1654 = default;
tt_1651 = ((ToNum(t_1619) - ToNum(GetC(b_1650, "tl", ref _ic1623[367]))) / 1000D);
p_1652 = CallT(posAt_97, V.Undef, GetC(b_1650, "S", ref _ic1623[368]), ((V)(tt_1651)));
SetC(b_1650, "x", p_1652.Get(0), ref _ic1623[369]);
SetC(b_1650, "y", p_1652.Get(1), ref _ic1623[370]);
SetC(b_1650, "z", p_1652.Get(2), ref _ic1623[371]);
SetC(b_1650, "spin", ((V)((tt_1651 * 9D))), ref _ic1623[372]);
while ((Lt(GetC(b_1650, "fired", ref _ic1623[373]), GetLen(GetC(GetC(b_1650, "S", ref _ic1623[374]), "ev", ref _ic1623[375]))) && LeN(GetI(GetK(GetC(GetC(b_1650, "S", ref _ic1623[376]), "ev", ref _ic1623[377]), GetC(b_1650, "fired", ref _ic1623[378])), 0), tt_1651))) {
V e_1655 = default;
e_1655 = GetI(GetIdx(GetC(GetC(b_1650, "S", ref _ic1623[379]), "ev", ref _ic1623[380]), IncM(b_1650, "fired", 1D, false)), 1);
if (SEqS(e_1655, "rim")) {
if (((ToNum(t_1619) - ToNum(clangAt_113)) > 120D)) {
InvokeC(SFX_21, "clang", ref _mc1634[116]);
clangAt_113 = t_1619;
}
} else {
if ((SEqS(e_1655, "board") || SEqS(e_1655, "ground"))) {
InvokeC(SFX_21, "thud", ref _mc1634[117]);
} else {
if (SEqS(e_1655, "basket")) {
Call(basket_120, V.Undef, b_1650);
}
}
}
}
if (((!(Truthy(GetC(GetC(b_1650, "S", ref _ic1623[381]), "scored", ref _ic1623[382]))) && !(Truthy(GetC(b_1650, "missed", ref _ic1623[383])))) && ((tt_1651 >= 2.2) || (GeN(GetC(GetC(b_1650, "S", ref _ic1623[384]), "tGround", ref _ic1623[385]), 0D) && Ge(((V)(tt_1651)), GetC(GetC(b_1650, "S", ref _ic1623[386]), "tGround", ref _ic1623[387])))))) {
SetC(b_1650, "missed", ((V)(1D)), ref _ic1623[388]);
Call(missed_121, V.Undef);
}
behind_1653 = ((GtN(CallT(toC_55, V.Undef, GetC(b_1650, "x", ref _ic1623[389]), GetC(b_1650, "z", ref _ic1623[390])).Get(1), (ToNum(CallT(toC_55, V.Undef, ((V)(0D)), ((V)(RZ_48))).Get(1)) - 0.3)) && LtN(GetC(b_1650, "y", ref _ic1623[391]), (RY_47 + 0.9))) ? V.True : V.False);
lay_1654 = (Truthy(behind_1653) ? slotB_85 : slotH_88);
if (!SEq(GetC(GetC(b_1650, "g", ref _ic1623[392]), "parentNode", ref _ic1623[393]), lay_1654)) {
InvokeC(lay_1654, "appendChild", ref _mc1634[118], GetC(b_1650, "g", ref _ic1623[394]));
}
if (Truthy(((GetC(b_1650, "fire", ref _ic1623[395]) is var _t1656 && !Truthy(_t1656) ? _t1656 : (LtN(InvokeC(GV("Math", ref _ic1623[396]), "random", ref _mc1634[119]), 0.5) ? V.True : V.False)) is var _t1657 && !Truthy(_t1657) ? _t1657 : ((tt_1651 < 1.2) ? V.True : V.False)))) {
Tup s_1658 = default;
s_1658 = CallT(P_57, V.Undef, GetC(b_1650, "x", ref _ic1623[397]), GetC(b_1650, "y", ref _ic1623[398]), GetC(b_1650, "z", ref _ic1623[399]));
Invoke(ctx_37, "burst", s_1658.Get(0), s_1658.Get(1), ((V)("spark")), ((V)(1D)), Lit(ref _sh[147], _ln[147], ((V)(30D)), ((V)(0.4)), ((V)((-40D))), ((V)("#ffb03a"))));
}
}
}
balls_101 = InvokeC(balls_101, "filter", ref _mc1634[122], Fn((V _arrowThis1666, int _argc1659, V b_1665, V _a1662, V _a1663, V _a1664, V[] _rest1660) => {
MC[] _mc1668 = _mc;
IC[] _ic1667 = _ic;
if ((((ToNum(t_1619) - ToNum(GetC(b_1665, "tl", ref _ic1667[400]))) / 1000D) > LIFE_64)) {
InvokeC(GetC(b_1665, "g", ref _ic1667[401]), "remove", ref _mc1668[120]);
InvokeC(GetC(b_1665, "sh", ref _ic1667[402]), "remove", ref _mc1668[121]);
return (false ? V.True : V.False);
}
return (true ? V.True : V.False);
return default;
}, 1, "", true));
Call(poseMe_133, V.Undef, t_1619);
Call(drawHoop_94, V.Undef, t_1619);
{
foreach (V _k1669 in new JsIter(new ArrBuilder().Add(held_102).Spread(balls_101).V)) {
V b_1670 = default;
b_1670 = _k1669;
if (Truthy(b_1670)) {
Call(drawBall_115, V.Undef, b_1670, t_1619);
}
}
}
return default;
}, 2, "update", false)).V;
Call(drawHoop_94, V.Undef, ((V)(0D)));
held_102 = Call(mkBall_114, V.Undef);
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
