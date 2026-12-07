// yg-hoop.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_hoop_js
    {

        // moveMs (yg-hoop.js:289), called directly
        static double H1263(double a0_1265, double a1_1264) { return Round((700D + (((14D * System.Math.Abs((a1_1264 - a0_1265))) * 180D) / System.Math.PI))); }
        // eo (yg-hoop.js:48), called directly
        static double H1312(double u_1313) { return (1D - ((1D - u_1313) * (1D - u_1313))); }
        // ei (yg-hoop.js:48), called directly
        static double H1665(double u_1405) { return (u_1405 * u_1405); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(407);
_mc = NewMC(124);
_sh = new Shape[149];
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
new string[] { "cx", "cy", "rx", "ry", "fill", "fill-opacity", "stroke", "stroke-width", "stroke-opacity" },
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
MC[] _mc1691 = _mc;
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
InvokeC(YG_16, "add", ref _mc1691[123], NewObj(12).Put("id", ((V)("hoop"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hoop Shot"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff9a4a"))).Put("icon", ICON_22).Put("dur", ((V)(45D))).Put("stars", Arr(((V)(30D)), ((V)(60D)), ((V)(100D)))).Put("coinK", ((V)(0.35))).Put("hint", ((V)("Pull back to aim \u00b7 green = it goes in \u00b7 let go to throw"))).Put("how", Arr(((V)("Pull back from anywhere, like a slingshot. Farther = harder; to the side = aim the other way.")), ((V)("GREEN path = it goes in, RED = it misses. Let go to throw!")), ((V)("Swish 3, rim or bank 2. Every basket adds 10 seconds! Three in a row = on fire.")), ((V)("Every 3 baskets you move to a new spot. From 20 points the hoop moves: aim for the ring.")))).Put("make", Fn((V _self30, int _argc31, V ctx_37, V _a34, V _a35, V _a36, V[] _rest32) => {
MC[] _mc1357 = _mc;
IC[] _ic1391 = _ic;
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
V arriveT_117 = default;
V drawPath_118 = default;
V release_119 = default;
V launch_120 = default;
V basket_121 = default;
V missed_122 = default;
V schedule_123 = default;
V SPOTS_124 = default;
V moveMs_125 = default;
double spot_126 = 0;
double atSpot_127 = 0;
V wantMove_128 = default;
V mv_129 = default;
V redraw_130 = default;
V startMove_131 = default;
V stepMove_132 = default;
V goSpot_133 = default;
V poseMe_134 = default;
V pawsAt_135 = default;
V api_136 = default;
if (_self30.IsNullish) _self30 = GlobalV;
setView_73 = Fn((V _self137, int _argc138, V a_144, V d_145, V _a142, V _a143, V[] _rest139) => {
IC[] _ic153 = _ic;
double fx_146 = 0;
double fz_147 = 0;
double ux_148 = 0;
V uz_149 = default;
V dz_150 = default;
double dy_151 = 0;
double ct_152 = 0;
if (_self137.IsNullish) _self137 = GlobalV;
Object_assign(V_54, Lit(ref _sh[0], _ln[0], a_144, d_145, ((V)(FdLibm.Cos(ToNum(a_144)))), ((V)(FdLibm.Sin(ToNum(a_144))))));
fx_146 = (ToNum(d_145) * ToNum(GetC(V_54, "s", ref _ic153[5])));
fz_147 = (RZ_48 - (ToNum(d_145) * ToNum(GetC(V_54, "c", ref _ic153[6]))));
ux_148 = (-ToNum(GetC(V_54, "s", ref _ic153[7])));
uz_149 = GetC(V_54, "c", ref _ic153[8]);
HOLD_68 = Arr(((V)((fx_146 + (ux_148 * 0.11)))), ((V)(1D)), ((V)((fz_147 + (ToNum(uz_149) * 0.11)))));
REL_69 = Arr(((V)((fx_146 + (ux_148 * 0.19)))), ((V)(1.34)), ((V)((fz_147 + (ToNum(uz_149) * 0.19)))));
L0_70 = ((V)(Hypot((0D - ToNum(GetI(REL_69, 0))), ((RZ_48 + 0.03) - ToNum(GetI(REL_69, 2))))));
PH0_71 = ((V)(FdLibm.Atan2((0D - ToNum(GetI(REL_69, 0))), ((RZ_48 + 0.03) - ToNum(GetI(REL_69, 2))))));
dz_150 = L0_70;
dy_151 = (RY_47 - ToNum(GetI(REL_69, 1)));
ct_152 = FdLibm.Cos(TH_60);
vMid_72 = ((V)(System.Math.Sqrt((((G_43 * ToNum(dz_150)) * ToNum(dz_150)) / (((2D * ct_152) * ct_152) * ((ToNum(dz_150) * FdLibm.Tan(TH_60)) - dy_151))))));
return default;
}, 2, "setView", false);
drawCourt_81 = Fn((V _self154, int _argc155, V sv_161, V lo_162, V _a159, V _a160, V[] _rest156) => {
MC[] _mc375 = _mc;
IC[] _ic354 = _ic;
double NEAR_163 = 0;
V cpt_164 = default;
V spt_165 = default;
V clipP_166 = default;
V clipL_167 = default;
V q_168 = default;
V ln_169 = default;
V wp_170 = default;
V wr_171 = default;
V k0_172 = default;
V kAt_173 = default;
V circ_174 = default;
V props_175 = default;
V prop_176 = default;
Tup cam_177 = default;
double off_178 = 0;
double XM_179 = 0;
V wrap_180 = default;
V pad_181 = default;
V clipId_182 = default;
V yAt_183 = default;
V yF_184 = default;
V yT_185 = default;
V puffs_186 = default;
V hills_187 = default;
V pa_188 = default;
V fence_189 = default;
if (_self154.IsNullish) _self154 = GlobalV;
NEAR_163 = (0.3 - 2.4);
cpt_164 = FnTup((V _arrowThis203, int _argc190, V _a192, V _a193, V _a194, V _a195, V[] _rest191) => {
Tup c_204 = default;
V x_198 = default;
V z_200 = default;
V y_202 = default;
{ V _t196 = ListOf(_a192);
{ V _t197 = GetIdx(_t196, 0D);
x_198 = _t197; }
{ V _t199 = GetIdx(_t196, 1D);
z_200 = _t199; }
{ V _t201 = GetIdx(_t196, 2D);
y_202 = _t201; }
}
c_204 = CallT(toC_55, V.Undef, x_198, z_200);
return new Tup(c_204.Get(0), (y_202 is var _t205 && Truthy(_t205) ? _t205 : ((V)(0D))), c_204.Get(1));
return default;
}, 1, "", true);
spt_165 = Fn((V _arrowThis213, int _argc206, V c_212, V _a209, V _a210, V _a211, V[] _rest207) => {
Tup s_214 = default;
s_214 = CallT(P0_42, V.Undef, GetI(c_212, 0), GetI(c_212, 1), GetI(c_212, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_214.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_214.Get(1))).End()));
return default;
}, 1, "", true);
clipP_166 = Fn((V _arrowThis222, int _argc215, V ps_221, V _a218, V _a219, V _a220, V[] _rest216) => {
MC[] _mc230 = _mc;
V o_223 = default;
o_223 = Arr();
{
double i_224 = 0;
i_224 = 0D;
while (true) {
if (!(Lt(((V)(i_224)), GetLen(ps_221)))) break;
V A_226 = default;
V B_227 = default;
V ia_228 = default;
V ib_229 = default;
A_226 = GetIdx(ps_221, i_224);
B_227 = GetIdx(ps_221, ((i_224 + 1D) % ToNum(GetLen(ps_221))));
ia_228 = (GtN(GetI(A_226, 2), NEAR_163) ? V.True : V.False);
ib_229 = (GtN(GetI(B_227, 2), NEAR_163) ? V.True : V.False);
if (Truthy(ia_228)) {
PushC(o_223, ref _mc230[0], A_226);
}
if (!SEq(ia_228, ib_229)) {
double u_231 = 0;
u_231 = ((NEAR_163 - ToNum(GetI(A_226, 2))) / (ToNum(GetI(B_227, 2)) - ToNum(GetI(A_226, 2))));
PushC(o_223, ref _mc230[1], Arr(Add(GetI(A_226, 0), ((V)(((ToNum(GetI(B_227, 0)) - ToNum(GetI(A_226, 0))) * u_231)))), Add(GetI(A_226, 1), ((V)(((ToNum(GetI(B_227, 1)) - ToNum(GetI(A_226, 1))) * u_231)))), ((V)(NEAR_163))));
}
i_224++;
}
}
return o_223;
return default;
}, 1, "", true);
clipL_167 = Fn((V _arrowThis239, int _argc232, V ps_238, V _a235, V _a236, V _a237, V[] _rest233) => {
MC[] _mc256 = _mc;
V @out_240 = default;
V cur_241 = default;
@out_240 = Arr();
cur_241 = Arr();
InvokeC(ps_238, "forEach", ref _mc256[5], Fn((V _arrowThis250, int _argc242, V A_248, V i_249, V _a246, V _a247, V[] _rest243) => {
MC[] _mc255 = _mc;
V ia_251 = default;
ia_251 = (GtN(GetI(A_248, 2), NEAR_163) ? V.True : V.False);
if (GtN(i_249, 0D)) {
V B_252 = default;
V ib_253 = default;
B_252 = GetIdx(ps_238, (ToNum(i_249) - 1D));
ib_253 = (GtN(GetI(B_252, 2), NEAR_163) ? V.True : V.False);
if (!SEq(ia_251, ib_253)) {
double u_254 = 0;
u_254 = ((NEAR_163 - ToNum(GetI(B_252, 2))) / (ToNum(GetI(A_248, 2)) - ToNum(GetI(B_252, 2))));
PushC(cur_241, ref _mc255[2], Arr(Add(GetI(B_252, 0), ((V)(((ToNum(GetI(A_248, 0)) - ToNum(GetI(B_252, 0))) * u_254)))), Add(GetI(B_252, 1), ((V)(((ToNum(GetI(A_248, 1)) - ToNum(GetI(B_252, 1))) * u_254)))), ((V)(NEAR_163))));
if (!(Truthy(ia_251))) {
PushC(@out_240, ref _mc255[3], cur_241);
cur_241 = Arr();
}
}
}
if (Truthy(ia_251)) {
PushC(cur_241, ref _mc255[4], A_248);
}
return default;
}, 2, "", true));
if (GtN(GetLen(cur_241), 1D)) {
PushC(@out_240, ref _mc256[6], cur_241);
}
return InvokeC(@out_240, "filter", ref _mc256[7], Fn((V _arrowThis264, int _argc257, V c_263, V _a260, V _a261, V _a262, V[] _rest258) => {
return (GtN(GetLen(c_263), 1D) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true);
q_168 = Fn((V _arrowThis274, int _argc265, V pts_271, V a_272, V p_273, V _a270, V[] _rest266) => {
MC[] _mc276 = _mc;
V c_275 = default;
c_275 = Call(clipP_166, V.Undef, InvokeC(pts_271, "map", ref _mc276[8], cpt_164));
return (LtN(GetLen(c_275), 3D) ? V.Null : Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_275, "map", ref _mc276[9], spt_165), "join", ref _mc276[10], ((V)("L")))).S("Z").End()))), a_272), (p_273 is var _t277 && Truthy(_t277) ? _t277 : sv_161)));
return default;
}, 3, "", true);
ln_169 = Fn((V _arrowThis287, int _argc278, V pts_284, V a_285, V p_286, V _a283, V[] _rest279) => {
MC[] _mc289 = _mc;
V r_288 = default;
r_288 = Call(clipL_167, V.Undef, InvokeC(pts_284, "map", ref _mc289[11], cpt_164));
return (Truthy(GetLen(r_288)) ? Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[2], _ln[2], InvokeC(InvokeC(r_288, "map", ref _mc289[14], Fn((V _arrowThis297, int _argc290, V c_296, V _a293, V _a294, V _a295, V[] _rest291) => {
MC[] _mc298 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_296, "map", ref _mc298[12], spt_165), "join", ref _mc298[13], ((V)("L")))).End()));
}, 1, "", true)), "join", ref _mc289[15], ((V)(""))), ((V)("none"))), a_285), (p_286 is var _t299 && Truthy(_t299) ? _t299 : sv_161)) : V.Null);
return default;
}, 3, "", true);
wp_170 = Fn((V _arrowThis308, int _argc300, V x_306, V y_307, V _a304, V _a305, V[] _rest301) => {
return Call(P_57, V.Undef, x_306, y_307, ((V)(GZ_51)));
}, 2, "", true);
wr_171 = Fn((V _arrowThis321, int _argc309, V x0_315, V y0_316, V x1_317, V y1_318, V[] _rest310) => {
V a_319 = default;
V p_320 = default;
a_319 = (_argc309 > 4 ? _rest310[0] : V.Undef);
p_320 = (_argc309 > 5 ? _rest310[1] : V.Undef);
return Call(q_168, V.Undef, Arr(Arr(x0_315, ((V)(GZ_51)), y0_316), Arr(x1_317, ((V)(GZ_51)), y0_316), Arr(x1_317, ((V)(GZ_51)), y1_318), Arr(x0_315, ((V)(GZ_51)), y1_318)), a_319, p_320);
}, 6, "", true);
k0_172 = CallT(P_57, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_51))).Get(2);
kAt_173 = Fn((V _arrowThis330, int _argc322, V x_328, V z_329, V _a326, V _a327, V[] _rest323) => {
Tup c_331 = default;
c_331 = CallT(toC_55, V.Undef, x_328, z_329);
return (GtN(c_331.Get(1), NEAR_163) ? CallT(P0_42, V.Undef, c_331.Get(0), ((V)(0D)), c_331.Get(1)).Get(2) : ((V)(300D)));
return default;
}, 2, "", true);
circ_174 = Fn((V _arrowThis341, int _argc332, V x_338, V y_339, V r_340, V _a337, V[] _rest333) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(x_338) - ToNum(r_340)))))).S(" ").V(Call(r2_20, V.Undef, y_339)).S("a").V(Call(r2_20, V.Undef, r_340)).S(" ").V(Call(r2_20, V.Undef, r_340)).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * ToNum(r_340)))))).S(" 0a").V(Call(r2_20, V.Undef, r_340)).S(" ").V(Call(r2_20, V.Undef, r_340)).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * ToNum(r_340)))))).S(" 0Z").End()));
}, 3, "", true);
props_175 = Arr();
prop_176 = Fn((V _arrowThis351, int _argc342, V x_348, V z_349, V f_350, V _a347, V[] _rest343) => {
MC[] _mc353 = _mc;
V d_352 = default;
d_352 = CallT(toC_55, V.Undef, x_348, z_349).Get(1);
if (GtN(d_352, (NEAR_163 + 0.6))) {
PushC(props_175, ref _mc353[16], Arr(d_352, f_350));
}
return default;
}, 3, "", true);
cam_177 = CallT(fromC_56, V.Undef, ((V)(0D)), ((V)((-2.4))));
off_178 = ((FdLibm.Tan(ToNum(GetC(V_54, "a", ref _ic354[9]))) * 2.4) * 112D);
XM_179 = (ToNum(W_40) / 2D);
wrap_180 = Fn((V _arrowThis362, int _argc355, V v_361, V _a358, V _a359, V _a360, V[] _rest356) => {
return ((V)(((ToNum(Add(Add(((V)((ToNum(Add(v_361, ((V)(XM_179)))) % ToNum(Add(W_40, ((V)((2D * XM_179)))))))), W_40), ((V)((2D * XM_179))))) % ToNum(Add(W_40, ((V)((2D * XM_179)))))) - XM_179)));
}, 1, "", true);
pad_181 = Call(clipP_166, V.Undef, InvokeC(Arr(Arr(((V)((-DW_52))), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)(GZ_51))), Arr(((V)((-DW_52))), ((V)(GZ_51)))), "map", ref _mc375[17], FnTup((V _arrowThis374, int _argc363, V _a365, V _a366, V _a367, V _a368, V[] _rest364) => {
V x_371 = default;
V z_373 = default;
{ V _t369 = ListOf(_a365);
{ V _t370 = GetIdx(_t369, 0D);
x_371 = _t370; }
{ V _t372 = GetIdx(_t369, 1D);
z_373 = _t372; }
}
return CallT(cpt_164, V.Undef, Arr(x_371, z_373, ((V)(0D))));
}, 1, "", true)));
clipId_182 = ((V)("hcDrive"));
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_161), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"hcSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fbaf2\"/><stop offset=\"0.6\" stop-color=\"#b6e0fb\"/><stop offset=\"1\" stop-color=\"#e8f6ff\"/></linearGradient>").S("<radialGradient id=\"hcSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"hcCon\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e9e4dc\"/><stop offset=\"1\" stop-color=\"#cdc5b8\"/></linearGradient>").S("<linearGradient id=\"hcLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8fcf62\"/><stop offset=\"1\" stop-color=\"#4f9a3c\"/></linearGradient>").S("<linearGradient id=\"hcWall\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f6eedf\"/><stop offset=\"1\" stop-color=\"#e9dcc6\"/></linearGradient>").S("<linearGradient id=\"hcDoor\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fdfaf3\"/><stop offset=\"1\" stop-color=\"#e8e0d0\"/></linearGradient>").S("<linearGradient id=\"hcRoof\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9a4e3e\"/><stop offset=\"1\" stop-color=\"#c0664e\"/></linearGradient>").S("<linearGradient id=\"hcGlass\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9d6f2\"/><stop offset=\"0.5\" stop-color=\"#6aa8d8\"/><stop offset=\"1\" stop-color=\"#3f7fb8\"/></linearGradient>").S("<linearGradient id=\"hcAO\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3a2a3a\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#3a2a3a\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"hcBall\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffb070\"/><stop offset=\"0.55\" stop-color=\"#f07a2e\"/><stop offset=\"1\" stop-color=\"#b44a14\"/></radialGradient>").S("<filter id=\"hcGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.85\" numOctaves=\"3\" seed=\"11\"/><feColorMatrix values=\"0 0 0 0 0.35  0 0 0 0 0.32  0 0 0 0 0.3  0 0 0 0.55 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").S("<filter id=\"hcBlur\" x=\"-20%\" y=\"-20%\" width=\"140%\" height=\"140%\"><feGaussianBlur stdDeviation=\"2\"/></filter>").S((Truthy(lo_162) ? "" : JsStrBuf.Begin().S("<clipPath id=\"").V(clipId_182).S("\"><path d=\"M").V(InvokeC(InvokeC(pad_181, "map", ref _mc375[18], spt_165), "join", ref _mc375[19], ((V)("L")))).S("Z\"/></clipPath>").End())).End())), ref _ic354[10]);
yAt_183 = Fn((V _arrowThis383, int _argc376, V z_382, V _a379, V _a380, V _a381, V[] _rest377) => {
return CallT(P0_42, V.Undef, ((V)(0D)), ((V)(0D)), z_382).Get(1);
}, 1, "", true);
yF_184 = Call(yAt_183, V.Undef, ((V)(26D)));
yT_185 = Call(yAt_183, V.Undef, ((V)(14D)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], ((V)((-XM_179))), ((V)((-20D))), Add(W_40, ((V)((2D * XM_179)))), Add(yT_185, ((V)(40D))), ((V)("url(#hcSky)"))), sv_161);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[4], _ln[4], ((V)(90D)), ((V)(40D)), ((V)(130D)), ((V)("url(#hcSun)"))), sv_161);
puffs_186 = InvokeC(InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "map", ref _mc375[20], Fn((V _arrowThis397, int _argc384, V _a386, V _a387, V _a388, V _a389, V[] _rest385) => {
V a_392 = default;
V b_394 = default;
V r_396 = default;
{ V _t390 = ListOf(_a386);
{ V _t391 = GetIdx(_t390, 0D);
a_392 = _t391; }
{ V _t393 = GetIdx(_t390, 1D);
b_394 = _t393; }
{ V _t395 = GetIdx(_t390, 2D);
r_396 = _t395; }
}
return ((V)(JsStrBuf.Begin().S("M").N((ToNum(a_392) - ToNum(r_396))).S(" ").V(b_394).S("a").V(r_396).S(" ").V(r_396).S(" 0 1 0 ").N((2D * ToNum(r_396))).S(" 0a").V(r_396).S(" ").V(r_396).S(" 0 1 0 ").N(((-2D) * ToNum(r_396))).S(" 0Z").End()));
}, 1, "", true)), "join", ref _mc375[21], ((V)("")));
InvokeC(Arr(Arr(((V)(110D)), ((V)(52D)), ((V)(0.8))), Arr(((V)(300D)), ((V)(34D)), ((V)(0.6))), Arr(((V)(560D)), ((V)(50D)), ((V)(0.75))), Arr(((V)(700D)), ((V)(24D)), ((V)(0.5))), Arr(((V)(450D)), ((V)(92D)), ((V)(0.42))), Arr(((V)(190D)), ((V)(104D)), ((V)(0.4)))), "forEach", ref _mc375[22], Fn((V _arrowThis411, int _argc398, V _a400, V _a401, V _a402, V _a403, V[] _rest399) => {
V g_412 = default;
V x_406 = default;
V y_408 = default;
V k_410 = default;
{ V _t404 = ListOf(_a400);
{ V _t405 = GetIdx(_t404, 0D);
x_406 = _t405; }
{ V _t407 = GetIdx(_t404, 1D);
y_408 = _t407; }
{ V _t409 = GetIdx(_t404, 2D);
k_410 = _t409; }
}
g_412 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[5], _ln[5], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Call(wrap_180, V.Undef, Add(x_406, ((V)(off_178)))))).S(" ").V(y_408).S(") scale(").V(k_410).S(")").End()))), sv_161);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[6], _ln[6], puffs_186, ((V)("#ffffff")), ((V)(0.9))), g_412);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], ((V)("M-44 18H52")), ((V)("#d6ecfe")), ((V)(6D)), ((V)("round"))), g_412);
return default;
}, 1, "", true));
hills_187 = Fn((V _arrowThis429, int _argc413, V yb_419, V y1_420, V y2_421, V st_422, V[] _rest414) => {
double o_430 = 0;
double x0_431 = 0;
JsStrBuf d_432 = null;
V m1_423 = default;
V d1_424 = default;
V m2_425 = default;
V d2_426 = default;
V yEnd_427 = default;
V a_428 = default;
m1_423 = (_argc413 > 4 ? _rest414[0] : V.Undef);
d1_424 = (_argc413 > 5 ? _rest414[1] : V.Undef);
m2_425 = (_argc413 > 6 ? _rest414[2] : V.Undef);
d2_426 = (_argc413 > 7 ? _rest414[3] : V.Undef);
yEnd_427 = (_argc413 > 8 ? _rest414[4] : V.Undef);
a_428 = (_argc413 > 9 ? _rest414[5] : V.Undef);
o_430 = (ToNum(Add(((V)((off_178 % ToNum(st_422)))), st_422)) % ToNum(st_422));
x0_431 = (((-XM_179) - ToNum(st_422)) + o_430);
d_432 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)(x0_431)))).S(" ").V(Call(r2_20, V.Undef, yb_419)).End());
{
V x_433 = default;
x_433 = ((V)(x0_431));
while (true) {
if (!(Le(x_433, Add(W_40, ((V)(XM_179)))))) break;
double u_435 = 0;
u_435 = Round((ToNum(x_433) - off_178));
d_432.S("Q").V(Call(r2_20, V.Undef, Add(x_433, ((V)((ToNum(st_422) / 2D)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y1_420) - ((u_435 * ToNum(m1_423)) % ToNum(d1_424))))))).S(" ").V(Call(r2_20, V.Undef, Add(x_433, st_422))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y2_421) - ((u_435 * ToNum(m2_425)) % ToNum(d2_426)))))));
x_433 = Add(x_433, st_422);
}
}
Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[8], _ln[8], ((V)(JsStrBuf.Begin().S(d_432.Str).S("V").V(Call(r2_20, V.Undef, yEnd_427)).S("H").V(Call(r2_20, V.Undef, ((V)(x0_431)))).S("Z").End()))), a_428), sv_161);
return default;
}, 10, "", true);
Call(hills_187, V.Undef, Add(yF_184, ((V)(6D))), ((V)((ToNum(yF_184) - 22D))), ((V)((ToNum(yF_184) - 12D))), ((V)(14D)), ((V)(37D)), ((V)(23D)), ((V)(53D)), ((V)(11D)), Add(yT_185, ((V)(10D))), Lit(ref _sh[9], _ln[9], ((V)("#8fbf9a")), ((V)(0.75))));
InvokeC(Arr(Arr(((V)(40D)), ((V)(1D))), Arr(((V)(150D)), ((V)(0.8))), Arr(((V)(640D)), ((V)(1.1))), Arr(((V)(745D)), ((V)(0.85)))), "forEach", ref _mc375[23], Fn((V _arrowThis447, int _argc436, V _a438, V _a439, V _a440, V _a441, V[] _rest437) => {
V x_448 = default;
V y_449 = default;
V x0_444 = default;
V k_446 = default;
{ V _t442 = ListOf(_a438);
{ V _t443 = GetIdx(_t442, 0D);
x0_444 = _t443; }
{ V _t445 = GetIdx(_t442, 1D);
k_446 = _t445; }
}
x_448 = Call(r2_20, V.Undef, Call(wrap_180, V.Undef, Add(x0_444, ((V)(off_178)))));
y_449 = Add(yF_184, ((V)(4D)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_448) - (34D * ToNum(k_446)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_449) - (22D * ToNum(k_446))))))).S("L").V(x_448).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_449) - (44D * ToNum(k_446))))))).S("L").V(Add(x_448, ((V)((34D * ToNum(k_446)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_449) - (22D * ToNum(k_446))))))).S("V").V(Call(r2_20, V.Undef, y_449)).S("H").N((ToNum(x_448) - (34D * ToNum(k_446)))).S("Z").End())), ((V)("#c9a596")), ((V)(0.8))), sv_161);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[11], _ln[11], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_448) - (40D * ToNum(k_446)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_449) - (18D * ToNum(k_446))))))).S("L").V(x_448).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_449) - (48D * ToNum(k_446))))))).S("L").V(Add(x_448, ((V)((40D * ToNum(k_446)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_449) - (18D * ToNum(k_446))))))).End())), ((V)("none")), ((V)("#a87a6a")), ((V)(3D)), ((V)(0.8))), sv_161);
return default;
}, 1, "", true));
Call(hills_187, V.Undef, Add(yT_185, ((V)(8D))), ((V)((ToNum(yT_185) - 18D))), ((V)((ToNum(yT_185) - 6D))), ((V)(18D)), ((V)(29D)), ((V)(19D)), ((V)(41D)), ((V)(9D)), Add(yT_185, ((V)(26D))), Lit(ref _sh[12], _ln[12], ((V)("#5f9e5a"))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[13], _ln[13], ((V)((-XM_179))), Call(r2_20, V.Undef, yT_185), Add(W_40, ((V)((2D * XM_179)))), H_41, ((V)("url(#hcLawn)"))), sv_161);
if (!(Truthy(lo_162))) {
{
double i_450 = 0;
i_450 = (-30D);
while (true) {
if (!((i_450 <= 30D))) break;
double x0_452 = 0;
x0_452 = (i_450 * 0.9);
Call(q_168, V.Undef, Arr(Arr(((V)(x0_452)), ((V)((-9D)))), Arr(((V)((x0_452 + 0.45))), ((V)((-9D)))), Arr(((V)((x0_452 + 0.45))), ((V)(GZ_51))), Arr(((V)(x0_452)), ((V)(GZ_51)))), Lit(ref _sh[14], _ln[14], ((V)("#ffffff")), ((V)(0.06))));
i_450++;
}
}
}
Call(q_168, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51))), Arr(((V)(3.5)), ((V)(GZ_51))), Arr(((V)(3.5)), ((V)((GZ_51 - 0.5)))), Arr(((V)((-7D))), ((V)((GZ_51 - 0.5))))), Lit(ref _sh[15], _ln[15], ((V)("url(#hcAO)"))));
Call(q_168, V.Undef, Arr(Arr(((V)((-DW_52))), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)(GZ_51))), Arr(((V)((-DW_52))), ((V)(GZ_51)))), Lit(ref _sh[16], _ln[16], ((V)("url(#hcCon)"))));
if (!(Truthy(lo_162))) {
double y0_453 = 0;
y0_453 = (ToNum(InvokeSpread(GV("Math", ref _ic354[11]), "min", new ArrBuilder().Spread(InvokeC(pad_181, "map", ref _mc375[24], Fn((V _arrowThis461, int _argc454, V c_460, V _a457, V _a458, V _a459, V[] _rest455) => {
return CallT(P0_42, V.Undef, GetI(c_460, 0), GetI(c_460, 1), GetI(c_460, 2)).Get(1);
}, 1, "", true))).V)) - 6D);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[17], _ln[17], ((V)((-XM_179))), Call(r2_20, V.Undef, ((V)(y0_453))), Add(W_40, ((V)((2D * XM_179)))), Call(r2_20, V.Undef, ((V)((ToNum(H_41) - y0_453)))), ((V)("#ffffff")), ((V)("url(#hcGrain)")), ((V)(JsStrBuf.Begin().S("url(#").V(clipId_182).S(")").End())), ((V)(0.9))), sv_161);
}
Call(q_168, V.Undef, Arr(Arr(((V)((-DW_52))), ((V)((-1D)))), Arr(((V)(((-DW_52) + 0.06))), ((V)((-1D)))), Arr(((V)(((-DW_52) + 0.06))), ((V)(GZ_51))), Arr(((V)((-DW_52))), ((V)(GZ_51)))), Lit(ref _sh[18], _ln[18], ((V)("#b8b0a2"))));
Call(q_168, V.Undef, Arr(Arr(((V)((DW_52 - 0.06))), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)(GZ_51))), Arr(((V)((DW_52 - 0.06))), ((V)(GZ_51)))), Lit(ref _sh[19], _ln[19], ((V)("#b8b0a2"))));
InvokeC(Arr(((V)(1.4)), ((V)(3D)), ((V)(4.6)), ((V)(6.2))), "forEach", ref _mc375[25], Fn((V _arrowThis469, int _argc462, V z_468, V _a465, V _a466, V _a467, V[] _rest463) => {
Call(ln_169, V.Undef, Arr(Arr(((V)((-DW_52))), z_468), Arr(((V)(DW_52)), z_468)), Lit(ref _sh[20], _ln[20], ((V)("#a89e90")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.6 * ToNum(Call(kAt_173, V.Undef, ((V)(0D)), z_468))) / 100D))), ((V)(0.5)), ((V)(3D))))));
if (!(Truthy(lo_162))) {
Call(ln_169, V.Undef, Arr(Arr(((V)((-DW_52))), Add(z_468, ((V)(0.03)))), Arr(((V)(DW_52)), Add(z_468, ((V)(0.03))))), Lit(ref _sh[21], _ln[21], ((V)("#f4f0ea")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.2 * ToNum(Call(kAt_173, V.Undef, ((V)(0D)), z_468))) / 100D))), ((V)(0.4)), ((V)(2.4)))), ((V)(0.8))));
}
return default;
}, 1, "", true));
if (!(Truthy(lo_162))) {
Call(ln_169, V.Undef, Arr(Arr(((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)(GZ_51)))), Lit(ref _sh[22], _ln[22], ((V)("#b5ab9c")), ((V)(1D)), ((V)(0.6))));
}
if (!(Truthy(lo_162))) {
Call(ln_169, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(2.3))), Arr(((V)((-1.28))), ((V)(2.55))), Arr(((V)((-1.36))), ((V)(2.8))), Arr(((V)((-1.1))), ((V)(3D)))), Lit(ref _sh[23], _ln[23], ((V)("#8f8578")), ((V)(1.1)), ((V)(0.7))));
Call(ln_169, V.Undef, Arr(Arr(((V)(1.2)), ((V)(5.1))), Arr(((V)(1.36)), ((V)(5.4))), Arr(((V)(1.25)), ((V)(5.7)))), Lit(ref _sh[24], _ln[24], ((V)("#8f8578")), ((V)(0.9)), ((V)(0.6))));
}
if (!(Truthy(lo_162))) {
Tup p_470 = default;
V k_471 = default;
p_470 = CallT(P_57, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(6.9)));
k_471 = p_470.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[25], _ln[25], Call(r2_20, V.Undef, p_470.Get(0)), Call(r2_20, V.Undef, p_470.Get(1)), Call(r2_20, V.Undef, ((V)((0.45 * ToNum(k_471))))), Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_471))))), ((V)("#5a5450")), ((V)(0.22)), ((V)("url(#hcBlur)"))), sv_161);
}
if (!(Truthy(lo_162))) {
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(1.9)), ((V)("#d9883a")), ((V)(20D))), Arr(((V)(1.5)), ((V)(2.4)), ((V)("#c8642e")), ((V)((-30D)))), Arr(((V)((-0.4))), ((V)(4D)), ((V)("#e0a040")), ((V)(60D))), Arr(((V)(1.1)), ((V)(0.8)), ((V)("#c8642e")), ((V)(10D))), Arr(((V)((-1.6))), ((V)(5.6)), ((V)("#d9883a")), ((V)((-50D))))), "forEach", ref _mc375[26], Fn((V _arrowThis487, int _argc472, V _a474, V _a475, V _a476, V _a477, V[] _rest473) => {
Tup p_488 = default;
double k_489 = 0;
V x_480 = default;
V z_482 = default;
V c_484 = default;
V r_486 = default;
{ V _t478 = ListOf(_a474);
{ V _t479 = GetIdx(_t478, 0D);
x_480 = _t479; }
{ V _t481 = GetIdx(_t478, 1D);
z_482 = _t481; }
{ V _t483 = GetIdx(_t478, 2D);
c_484 = _t483; }
{ V _t485 = GetIdx(_t478, 3D);
r_486 = _t485; }
}
if (LtN(CallT(toC_55, V.Undef, x_480, z_482).Get(1), (NEAR_163 + 0.4))) {
return default;
}
p_488 = CallT(P_57, V.Undef, x_480, ((V)(0D)), z_482);
k_489 = (ToNum(p_488.Get(2)) / 100D);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[26], _ln[26], ((V)("M0 -6Q5 -2 0 6Q-5 -2 0 -6Z")), c_484, ((V)(0.85)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, p_488.Get(0))).S(" ").V(Call(r2_20, V.Undef, p_488.Get(1))).S(") rotate(").V(r_486).S(") scale(").V(Call(r2_20, V.Undef, ((V)((k_489 * 1.4))))).S(" ").V(Call(r2_20, V.Undef, ((V)((k_489 * 0.7))))).S(")").End()))), sv_161);
return default;
}, 1, "", true));
}
pa_188 = Lit(ref _sh[27], _ln[27], ((V)("#ffffff")), ((V)(2.4)), ((V)(0.82)), ((V)("round")));
Call(ln_169, V.Undef, Arr(Arr(((V)((-0.9))), ((V)((BZ_49 - 0.02)))), Arr(((V)((-0.9))), ((V)(2.3))), Arr(((V)(0.9)), ((V)(2.3))), Arr(((V)(0.9)), ((V)((BZ_49 - 0.02))))), pa_188);
Call(ln_169, V.Undef, Arr(Arr(((V)(((-DW_52) + 0.08))), ((V)(BZ_49))), Arr(((V)((DW_52 - 0.08))), ((V)(BZ_49)))), pa_188);
{
V pts_490 = default;
V p2_491 = default;
pts_490 = Arr();
{
double i_492 = 0;
i_492 = 0D;
while (true) {
if (!((i_492 <= 24D))) break;
double a_494 = 0;
a_494 = ((System.Math.PI * i_492) / 24D);
PushC(pts_490, ref _mc375[27], Arr(((V)((FdLibm.Cos(a_494) * 0.9))), ((V)((2.3 - (FdLibm.Sin(a_494) * 0.9))))));
i_492++;
}
}
Call(ln_169, V.Undef, pts_490, pa_188);
p2_491 = Arr();
{
double i_495 = 0;
i_495 = 0D;
while (true) {
if (!((i_495 <= 24D))) break;
double a_497 = 0;
a_497 = ((System.Math.PI * i_495) / 24D);
PushC(p2_491, ref _mc375[28], Arr(((V)((FdLibm.Cos(a_497) * 0.9))), ((V)((2.3 + (FdLibm.Sin(a_497) * 0.9))))));
i_495++;
}
}
Call(ln_169, V.Undef, p2_491, Object_assign(NewObj(0).V, pa_188, Lit(ref _sh[28], _ln[28], ((V)("5 6")), ((V)(0.6)))));
}
{
V pts_498 = default;
double R_499 = 0;
pts_498 = Arr();
R_499 = 3.6;
PushC(pts_498, ref _mc375[29], Arr(((V)((-R_499))), ((V)(BZ_49))));
{
double i_500 = 0;
i_500 = 0D;
while (true) {
if (!((i_500 <= 48D))) break;
double a_502 = 0;
a_502 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_500) / 48D));
PushC(pts_498, ref _mc375[30], Arr(((V)((FdLibm.Sin(a_502) * R_499))), ((V)((RZ_48 - (FdLibm.Cos(a_502) * R_499))))));
i_500++;
}
}
PushC(pts_498, ref _mc375[31], Arr(((V)(R_499)), ((V)(BZ_49))));
Call(ln_169, V.Undef, pts_498, pa_188);
}
fence_189 = Fn((V _arrowThis513, int _argc503, V x0_509, V z0_510, V x1_511, V z1_512, V[] _rest504) => {
double n_514 = 0;
n_514 = Max(1D, Round((Hypot((ToNum(x1_511) - ToNum(x0_509)), (ToNum(z1_512) - ToNum(z0_510))) / 2D)));
{
double i_515 = 0;
i_515 = 0D;
while (true) {
if (!((i_515 < n_514))) break;
V ax_517 = default;
V az_518 = default;
V bx_519 = default;
V bz_520 = default;
ax_517 = Add(x0_509, ((V)((((ToNum(x1_511) - ToNum(x0_509)) * i_515) / n_514))));
az_518 = Add(z0_510, ((V)((((ToNum(z1_512) - ToNum(z0_510)) * i_515) / n_514))));
bx_519 = Add(x0_509, ((V)((((ToNum(x1_511) - ToNum(x0_509)) * (i_515 + 1D)) / n_514))));
bz_520 = Add(z0_510, ((V)((((ToNum(z1_512) - ToNum(z0_510)) * (i_515 + 1D)) / n_514))));
Call(prop_176, V.Undef, ((V)((ToNum(Add(ax_517, bx_519)) / 2D))), ((V)((ToNum(Add(az_518, bz_520)) / 2D))), Fn((V _arrowThis527, int _argc521, V _a523, V _a524, V _a525, V _a526, V[] _rest522) => {
double m_528 = 0;
V g_529 = default;
Call(q_168, V.Undef, Arr(Arr(ax_517, az_518, ((V)(0D))), Arr(bx_519, bz_520, ((V)(0D))), Arr(bx_519, bz_520, ((V)(1.7))), Arr(ax_517, az_518, ((V)(1.7)))), Lit(ref _sh[29], _ln[29], ((V)("#e9d8bd"))));
m_528 = (Truthy(lo_162) ? (-1D) : Round((Hypot((ToNum(bx_519) - ToNum(ax_517)), (ToNum(bz_520) - ToNum(az_518))) / 0.36)));
g_529 = (Truthy(lo_162) ? V.Null : Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)("#cdb796")), ((V)(1D))), sv_161));
{
double j_530 = 0;
j_530 = 0D;
while (true) {
if (!((j_530 <= m_528))) break;
V x_532 = default;
V z_533 = default;
x_532 = Add(ax_517, ((V)((((ToNum(bx_519) - ToNum(ax_517)) * j_530) / m_528))));
z_533 = Add(az_518, ((V)((((ToNum(bz_520) - ToNum(az_518)) * j_530) / m_528))));
Call(ln_169, V.Undef, Arr(Arr(x_532, z_533, ((V)(0D))), Arr(x_532, z_533, ((V)(1.72)))), NewObj(0).V, g_529);
j_530++;
}
}
Call(ln_169, V.Undef, Arr(Arr(ax_517, az_518, ((V)(1.3))), Arr(bx_519, bz_520, ((V)(1.3)))), Lit(ref _sh[31], _ln[31], ((V)("#cdb796")), ((V)(1.6))));
Call(ln_169, V.Undef, Arr(Arr(ax_517, az_518, ((V)(1.7))), Arr(bx_519, bz_520, ((V)(1.7)))), Lit(ref _sh[32], _ln[32], ((V)("#fff4e0")), ((V)(2D))));
return default;
}, 0, "", true));
i_515++;
}
}
return default;
}, 4, "", true);
Call(fence_189, V.Undef, ((V)((-16D))), ((V)((GZ_51 + 0.4))), ((V)((-7D))), ((V)((GZ_51 + 0.4))));
Call(fence_189, V.Undef, ((V)(3.5)), ((V)((GZ_51 + 0.4))), ((V)(16D)), ((V)((GZ_51 + 0.4))));
Call(fence_189, V.Undef, ((V)((-16D))), ((V)((-9D))), ((V)((-16D))), ((V)((GZ_51 + 0.4))));
Call(fence_189, V.Undef, ((V)(16D)), ((V)((-9D))), ((V)(16D)), ((V)((GZ_51 + 0.4))));
InvokeC(Arr(Arr(((V)((-11.5))), ((V)((GZ_51 + 2.2))), ((V)(1.15))), Arr(((V)((-7.8))), ((V)((GZ_51 + 3.4))), ((V)(0.9))), Arr(((V)(7.2)), ((V)((GZ_51 + 2.6))), ((V)(1.2))), Arr(((V)(11.8)), ((V)((GZ_51 + 1.6))), ((V)(0.95)))), "forEach", ref _mc375[33], Fn((V _arrowThis547, int _argc534, V _a536, V _a537, V _a538, V _a539, V[] _rest535) => {
V x_542 = default;
V z_544 = default;
V kk_546 = default;
{ V _t540 = ListOf(_a536);
{ V _t541 = GetIdx(_t540, 0D);
x_542 = _t541; }
{ V _t543 = GetIdx(_t540, 1D);
z_544 = _t543; }
{ V _t545 = GetIdx(_t540, 2D);
kk_546 = _t545; }
}
return Call(prop_176, V.Undef, x_542, z_544, Fn((V _arrowThis554, int _argc548, V _a550, V _a551, V _a552, V _a553, V[] _rest549) => {
MC[] _mc573 = _mc;
Tup p_555 = default;
double k_556 = 0;
p_555 = CallT(P_57, V.Undef, x_542, ((V)(0D)), z_544);
k_556 = (ToNum(p_555.Get(2)) * ToNum(kk_546));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[33], _ln[33], Call(r2_20, V.Undef, ((V)((ToNum(p_555.Get(0)) - (0.12 * k_556))))), Call(r2_20, V.Undef, ((V)((ToNum(p_555.Get(1)) - (2.2 * k_556))))), Call(r2_20, V.Undef, ((V)((0.24 * k_556)))), Call(r2_20, V.Undef, ((V)((2.2 * k_556)))), ((V)("#7a5034"))), sv_161);
InvokeC(Arr(Arr(((V)((-0.7))), ((V)((-2.4))), ((V)(0.75)), ((V)("#4f9a3e"))), Arr(((V)(0.6)), ((V)((-2.5))), ((V)(0.8)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-3.2))), ((V)(0.9)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.7))), ((V)(0.55)), ((V)("#66b456")))), "forEach", ref _mc573[32], Fn((V _arrowThis572, int _argc557, V _a559, V _a560, V _a561, V _a562, V[] _rest558) => {
V a_565 = default;
V b_567 = default;
V r_569 = default;
V c_571 = default;
{ V _t563 = ListOf(_a559);
{ V _t564 = GetIdx(_t563, 0D);
a_565 = _t564; }
{ V _t566 = GetIdx(_t563, 1D);
b_567 = _t566; }
{ V _t568 = GetIdx(_t563, 2D);
r_569 = _t568; }
{ V _t570 = GetIdx(_t563, 3D);
c_571 = _t570; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[34], _ln[34], Call(r2_20, V.Undef, Add(p_555.Get(0), ((V)((ToNum(a_565) * k_556))))), Call(r2_20, V.Undef, Add(p_555.Get(1), ((V)((ToNum(b_567) * k_556))))), Call(r2_20, V.Undef, ((V)((ToNum(r_569) * k_556)))), c_571), sv_161);
}, 1, "", true));
return default;
}, 0, "", true));
}, 1, "", true));
Call(prop_176, V.Undef, ((V)((-1.75))), ((V)(GZ_51)), Fn((V _arrowThis580, int _argc574, V _a576, V _a577, V _a578, V _a579, V[] _rest575) => {
MC[] _mc596 = _mc;
InvokeC(Arr(Arr(((V)(3.5)), ((V)(1D))), Arr(((V)((-7D))), ((V)((-1D))))), "forEach", ref _mc596[34], Fn((V _arrowThis592, int _argc581, V _a583, V _a584, V _a585, V _a586, V[] _rest582) => {
V g_593 = default;
V x_589 = default;
V sd_591 = default;
{ V _t587 = ListOf(_a583);
{ V _t588 = GetIdx(_t587, 0D);
x_589 = _t588; }
{ V _t590 = GetIdx(_t587, 1D);
sd_591 = _t590; }
}
if ((((ToNum(cam_177.Get(0)) - ToNum(x_589)) * ToNum(sd_591)) <= 0.05)) {
return default;
}
Call(q_168, V.Undef, Arr(Arr(x_589, ((V)(GZ_51)), ((V)(0D))), Arr(x_589, ((V)((GZ_51 + 6.4))), ((V)(0D))), Arr(x_589, ((V)((GZ_51 + 6.4))), ((V)(2.75))), Arr(x_589, ((V)((GZ_51 + 3.2))), ((V)(4.1))), Arr(x_589, ((V)(GZ_51)), ((V)(2.75)))), Lit(ref _sh[35], _ln[35], ((V)("#eadcc4"))));
g_593 = (Truthy(lo_162) ? V.Null : Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[36], _ln[36], ((V)("#d6c6aa")), ((V)(0.8)), ((V)(0.9))), sv_161));
if (Truthy(g_593)) {
{
double y_594 = 0;
y_594 = 0.25;
while (true) {
if (!((y_594 < 2.7))) break;
Call(ln_169, V.Undef, Arr(Arr(x_589, ((V)(GZ_51)), ((V)(y_594))), Arr(x_589, ((V)((GZ_51 + 6.4))), ((V)(y_594)))), NewObj(0).V, g_593);
y_594 = (y_594 + 0.24);
}
}
}
Call(q_168, V.Undef, Arr(Arr(x_589, ((V)(GZ_51)), ((V)(0D))), Arr(x_589, ((V)((GZ_51 + 6.4))), ((V)(0D))), Arr(x_589, ((V)((GZ_51 + 6.4))), ((V)(0.16))), Arr(x_589, ((V)(GZ_51)), ((V)(0.16)))), Lit(ref _sh[37], _ln[37], ((V)("#b5ab9e"))));
return default;
}, 1, "", true));
Call(q_168, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(2.75))), Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(2.75)))), Lit(ref _sh[38], _ln[38], ((V)("url(#hcWall)"))));
if (!(Truthy(lo_162))) {
V g_597 = default;
g_597 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[39], _ln[39], ((V)("#dccdb3")), ((V)(0.8)), ((V)(0.9))), sv_161);
{
double y_598 = 0;
y_598 = 0.25;
while (true) {
if (!((y_598 < 2.7))) break;
Call(ln_169, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(y_598))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(y_598)))), NewObj(0).V, g_597);
y_598 = (y_598 + 0.24);
}
}
}
Call(q_168, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(0.16))), Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(0.16)))), Lit(ref _sh[40], _ln[40], ((V)("#bdb3a6"))));
Call(q_168, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_51 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_51 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_51 + 3.2))), ((V)(4.1))), Arr(((V)((-7.2))), ((V)((GZ_51 + 3.2))), ((V)(4.1)))), Lit(ref _sh[41], _ln[41], ((V)("url(#hcRoof)"))));
if (!(Truthy(lo_162))) {
V g_600 = default;
g_600 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[42], _ln[42], ((V)("#8a4434")), ((V)(0.9)), ((V)(0.55))), sv_161);
{
double f_601 = 0;
f_601 = 0.14;
while (true) {
if (!((f_601 < 1D))) break;
Call(ln_169, V.Undef, Arr(Arr(((V)((-7.1))), ((V)(((GZ_51 - 0.15) + (3.35 * f_601)))), ((V)((2.72 + (1.38 * f_601))))), Arr(((V)(3.6)), ((V)(((GZ_51 - 0.15) + (3.35 * f_601)))), ((V)((2.72 + (1.38 * f_601)))))), NewObj(0).V, g_600);
f_601 = (f_601 + 0.16);
}
}
}
Call(ln_169, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_51 + 3.2))), ((V)(4.1))), Arr(((V)(3.7)), ((V)((GZ_51 + 3.2))), ((V)(4.1)))), Lit(ref _sh[43], _ln[43], ((V)("#8a4434")), ((V)(2.2))));
Call(ln_169, V.Undef, Arr(Arr(((V)(3.7)), ((V)((GZ_51 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_51 + 3.2))), ((V)(4.1)))), Lit(ref _sh[44], _ln[44], ((V)("#8a4434")), ((V)(1.6))));
Call(ln_169, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_51 - 0.15))), ((V)(2.72))), Arr(((V)((-7.2))), ((V)((GZ_51 + 3.2))), ((V)(4.1)))), Lit(ref _sh[45], _ln[45], ((V)("#8a4434")), ((V)(1.6))));
Call(q_168, V.Undef, Arr(Arr(((V)((-7.2))), ((V)(GZ_51)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_51)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_51)), ((V)(2.76))), Arr(((V)((-7.2))), ((V)(GZ_51)), ((V)(2.76)))), Lit(ref _sh[46], _ln[46], ((V)("#e7e2d8"))));
Call(wr_171, V.Undef, ((V)((-7D))), ((V)(2.5)), ((V)(3.5)), ((V)(2.68)), Lit(ref _sh[47], _ln[47], ((V)("#3a2a3a")), ((V)(0.08))));
Call(q_168, V.Undef, Arr(Arr(((V)((-1.9))), ((V)(GZ_51)), ((V)(2.7))), Arr(((V)(1.9)), ((V)(GZ_51)), ((V)(2.7))), Arr(((V)(0D)), ((V)(GZ_51)), ((V)(4.05)))), Lit(ref _sh[48], _ln[48], ((V)("#f6eedf")), ((V)("#dccdb3")), ((V)(1D))));
{
Tup a_603 = default;
Tup b_604 = default;
Tup c_605 = default;
a_603 = CallT(wp_170, V.Undef, ((V)((-2.05))), ((V)(2.62)));
b_604 = CallT(wp_170, V.Undef, ((V)(0D)), ((V)(4.2)));
c_605 = CallT(wp_170, V.Undef, ((V)(2.05)), ((V)(2.62)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_603.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_603.Get(1))).S("L").V(Call(r2_20, V.Undef, b_604.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_604.Get(1))).S("L").V(Call(r2_20, V.Undef, c_605.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_605.Get(1))).End())), ((V)("none")), ((V)("#9a4e3e")), ((V)(4.5)), ((V)("round"))), sv_161);
}
if (!(Truthy(lo_162))) {
Tup v_606 = default;
v_606 = CallT(wp_170, V.Undef, ((V)(0D)), ((V)(3.35)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[50], _ln[50], Call(r2_20, V.Undef, v_606.Get(0)), Call(r2_20, V.Undef, v_606.Get(1)), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(k0_172))))), ((V)("#e4d6bf")), ((V)("#c9b89c")), ((V)(1D))), sv_161);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[51], _ln[51], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(v_606.Get(0)) - (0.16 * ToNum(k0_172))))))).S(" ").V(Call(r2_20, V.Undef, v_606.Get(1))).S("H").V(Call(r2_20, V.Undef, Add(v_606.Get(0), ((V)((0.16 * ToNum(k0_172))))))).S("M").V(Call(r2_20, V.Undef, v_606.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(v_606.Get(1)) - (0.16 * ToNum(k0_172))))))).S("V").V(Call(r2_20, V.Undef, Add(v_606.Get(1), ((V)((0.16 * ToNum(k0_172))))))).End())), ((V)("#c9b89c")), ((V)(1D))), sv_161);
}
Call(wr_171, V.Undef, ((V)(3.18)), ((V)(0.1)), ((V)(3.3)), ((V)(2.7)), Lit(ref _sh[52], _ln[52], ((V)("#e2ddd2")), ((V)("#c9c2b4")), ((V)(0.6))));
Call(wr_171, V.Undef, ((V)((-1.35))), ((V)(0D)), ((V)(1.35)), ((V)(2.22)), Lit(ref _sh[53], _ln[53], ((V)("#e6dccb"))));
Call(wr_171, V.Undef, ((V)((-1.25))), ((V)(0D)), ((V)(1.25)), ((V)(2.12)), Lit(ref _sh[54], _ln[54], ((V)("url(#hcDoor)"))));
{
double r_607 = 0;
r_607 = 0D;
while (true) {
if (!((r_607 < 4D))) break;
double y0_609 = 0;
double y1_610 = 0;
y0_609 = (r_607 * 0.53);
y1_610 = (y0_609 + 0.53);
if (Truthy((lo_162 is var _t611 && !Truthy(_t611) ? _t611 : ((r_607 < 3D) ? V.True : V.False)))) {
goto _cont608;
}
if (!(Truthy(lo_162))) {
Call(ln_169, V.Undef, Arr(Arr(((V)((-1.25))), ((V)(GZ_51)), ((V)(y1_610))), Arr(((V)(1.25)), ((V)(GZ_51)), ((V)(y1_610)))), Lit(ref _sh[55], _ln[55], ((V)("#d3c8b4")), ((V)(1.2))));
}
{
double c_612 = 0;
c_612 = 0D;
while (true) {
if (!((c_612 < 4D))) break;
double x0_614 = 0;
x0_614 = ((-1.18) + (c_612 * 0.6));
if ((r_607 == 3D)) {
Call(wr_171, V.Undef, ((V)((x0_614 + 0.05))), ((V)((y0_609 + 0.14))), ((V)((x0_614 + 0.5))), ((V)((y0_609 + 0.42))), Lit(ref _sh[56], _ln[56], ((V)("url(#hcGlass)")), ((V)("#cfc4b0")), ((V)(1D))));
} else {
Call(wr_171, V.Undef, ((V)((x0_614 + 0.05))), ((V)((y0_609 + 0.1))), ((V)((x0_614 + 0.5))), ((V)((y0_609 + 0.42))), Lit(ref _sh[57], _ln[57], ((V)("none")), ((V)("#d8cdb9")), ((V)(1D))));
}
c_612++;
}
}
_cont608: ;
r_607++;
}
}
if (!(Truthy(lo_162))) {
Call(wr_171, V.Undef, ((V)((-0.16))), ((V)(0.5)), ((V)(0.16)), ((V)(0.55)), Lit(ref _sh[58], _ln[58], ((V)("#9a9488")), ((V)(1D))));
}
Call(wr_171, V.Undef, ((V)((-2.45))), ((V)(0D)), ((V)((-1.75))), ((V)(2.08)), Lit(ref _sh[59], _ln[59], ((V)("#7fa3c4"))));
Call(wr_171, V.Undef, ((V)((-2.4))), ((V)(0D)), ((V)((-1.8))), ((V)(2.03)), Lit(ref _sh[60], _ln[60], ((V)("#8fb2d2"))));
Call(wr_171, V.Undef, ((V)((-2.3))), ((V)(1.3)), ((V)((-1.9))), ((V)(1.9)), Lit(ref _sh[61], _ln[61], ((V)("url(#hcGlass)"))));
{
Tup k_615 = default;
k_615 = CallT(wp_170, V.Undef, ((V)((-1.88))), ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[62], _ln[62], Call(r2_20, V.Undef, k_615.Get(0)), Call(r2_20, V.Undef, k_615.Get(1)), ((V)(1.6)), ((V)("#e6c060"))), sv_161);
}
Call(wr_171, V.Undef, ((V)((-4.9))), ((V)(0.95)), ((V)((-3.5))), ((V)(2.05)), Lit(ref _sh[63], _ln[63], ((V)("#ffffff"))));
Call(wr_171, V.Undef, ((V)((-4.83))), ((V)(1.02)), ((V)((-3.57))), ((V)(1.98)), Lit(ref _sh[64], _ln[64], ((V)("url(#hcGlass)"))));
Call(ln_169, V.Undef, Arr(Arr(((V)((-4.2))), ((V)(GZ_51)), ((V)(1.02))), Arr(((V)((-4.2))), ((V)(GZ_51)), ((V)(1.98)))), Lit(ref _sh[65], _ln[65], ((V)("#ffffff")), ((V)(1.6))));
Call(ln_169, V.Undef, Arr(Arr(((V)((-4.83))), ((V)(GZ_51)), ((V)(1.5))), Arr(((V)((-3.57))), ((V)(GZ_51)), ((V)(1.5)))), Lit(ref _sh[66], _ln[66], ((V)("#ffffff")), ((V)(1.6))));
Call(wr_171, V.Undef, ((V)((-5.25))), ((V)(0.95)), ((V)((-4.95))), ((V)(2.05)), Lit(ref _sh[67], _ln[67], ((V)("#6f8fb0"))));
Call(wr_171, V.Undef, ((V)((-3.45))), ((V)(0.95)), ((V)((-3.15))), ((V)(2.05)), Lit(ref _sh[68], _ln[68], ((V)("#6f8fb0"))));
Call(wr_171, V.Undef, ((V)((-4.95))), ((V)(0.8)), ((V)((-3.45))), ((V)(0.95)), Lit(ref _sh[69], _ln[69], ((V)("#a8764a"))));
if (!(Truthy(lo_162))) {
InvokeC(Arr(Arr(((V)((-4.8))), ((V)("#ff6f91"))), Arr(((V)((-4.55))), ((V)("#ffd84a"))), Arr(((V)((-4.3))), ((V)("#ff9fd0"))), Arr(((V)((-4.05))), ((V)("#ffffff"))), Arr(((V)((-3.8))), ((V)("#ff6f91"))), Arr(((V)((-3.6))), ((V)("#ffd84a")))), "forEach", ref _mc596[35], Fn((V _arrowThis627, int _argc616, V _a618, V _a619, V _a620, V _a621, V[] _rest617) => {
Tup p_628 = default;
V x_624 = default;
V col_626 = default;
{ V _t622 = ListOf(_a618);
{ V _t623 = GetIdx(_t622, 0D);
x_624 = _t623; }
{ V _t625 = GetIdx(_t622, 1D);
col_626 = _t625; }
}
p_628 = CallT(wp_170, V.Undef, x_624, ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[70], _ln[70], Call(r2_20, V.Undef, p_628.Get(0)), Call(r2_20, V.Undef, p_628.Get(1)), ((V)(2.4)), ((V)("#5fa84c"))), sv_161);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[71], _ln[71], Call(r2_20, V.Undef, p_628.Get(0)), Call(r2_20, V.Undef, ((V)((ToNum(p_628.Get(1)) - 1.5)))), ((V)(1.7)), col_626), sv_161);
return default;
}, 1, "", true));
}
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc596[36], Fn((V _arrowThis636, int _argc629, V x_635, V _a632, V _a633, V _a634, V[] _rest630) => {
Tup p_637 = default;
p_637 = CallT(wp_170, V.Undef, x_635, ((V)(1.95)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[72], _ln[72], Call(r2_20, V.Undef, ((V)((ToNum(p_637.Get(0)) - 2.2)))), Call(r2_20, V.Undef, ((V)((ToNum(p_637.Get(1)) - 4D)))), ((V)(4.4)), ((V)(7D)), ((V)(1.4)), ((V)("#3a3a44"))), sv_161);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[73], _ln[73], Call(r2_20, V.Undef, ((V)((ToNum(p_637.Get(0)) - 1.4)))), Call(r2_20, V.Undef, ((V)((ToNum(p_637.Get(1)) - 3D)))), ((V)(2.8)), ((V)(4.6)), ((V)(0.8)), ((V)("#fff2c4"))), sv_161);
return default;
}, 1, "", true));
return default;
}, 0, "", true));
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc375[39], Fn((V _arrowThis645, int _argc638, V x_644, V _a641, V _a642, V _a643, V[] _rest639) => {
return Call(prop_176, V.Undef, x_644, ((V)((GZ_51 - 0.25))), Fn((V _arrowThis652, int _argc646, V _a648, V _a649, V _a650, V _a651, V[] _rest647) => {
MC[] _mc669 = _mc;
Tup p_653 = default;
V k_654 = default;
p_653 = CallT(P_57, V.Undef, x_644, ((V)(0D)), ((V)((GZ_51 - 0.25))));
k_654 = p_653.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[74], _ln[74], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_653.Get(0)) - (0.16 * ToNum(k_654))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_653.Get(1)) - (0.3 * ToNum(k_654))))))).S("L").V(Call(r2_20, V.Undef, Add(p_653.Get(0), ((V)((0.16 * ToNum(k_654))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_653.Get(1)) - (0.3 * ToNum(k_654))))))).S("L").V(Call(r2_20, V.Undef, Add(p_653.Get(0), ((V)((0.12 * ToNum(k_654))))))).S(" ").V(Call(r2_20, V.Undef, p_653.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_653.Get(0)) - (0.12 * ToNum(k_654))))))).S(" ").V(Call(r2_20, V.Undef, p_653.Get(1))).S("Z").End())), ((V)("#c96a44"))), sv_161);
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.42))), ((V)(0.14))), Arr(((V)(0.08)), ((V)((-0.46))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.55))), ((V)(0.13)))), "forEach", ref _mc669[37], Fn((V _arrowThis668, int _argc655, V _a657, V _a658, V _a659, V _a660, V[] _rest656) => {
V a_663 = default;
V b_665 = default;
V r_667 = default;
{ V _t661 = ListOf(_a657);
{ V _t662 = GetIdx(_t661, 0D);
a_663 = _t662; }
{ V _t664 = GetIdx(_t661, 1D);
b_665 = _t664; }
{ V _t666 = GetIdx(_t661, 2D);
r_667 = _t666; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[75], _ln[75], Call(r2_20, V.Undef, Add(p_653.Get(0), ((V)((ToNum(a_663) * ToNum(k_654)))))), Call(r2_20, V.Undef, Add(p_653.Get(1), ((V)((ToNum(b_665) * ToNum(k_654)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_667) * ToNum(k_654))))), ((V)("#58a64a"))), sv_161);
}, 1, "", true));
if (!(Truthy(lo_162))) {
InvokeC(Arr(Arr(((V)((-0.08))), ((V)((-0.5)))), Arr(((V)(0.07)), ((V)((-0.56)))), Arr(((V)(0.02)), ((V)((-0.44))))), "forEach", ref _mc669[38], Fn((V _arrowThis682, int _argc670, V _a672, V i_676, V _a674, V _a675, V[] _rest671) => {
V a_679 = default;
V b_681 = default;
{ V _t677 = ListOf(_a672);
{ V _t678 = GetIdx(_t677, 0D);
a_679 = _t678; }
{ V _t680 = GetIdx(_t677, 1D);
b_681 = _t680; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[76], _ln[76], Call(r2_20, V.Undef, Add(p_653.Get(0), ((V)((ToNum(a_679) * ToNum(k_654)))))), Call(r2_20, V.Undef, Add(p_653.Get(1), ((V)((ToNum(b_681) * ToNum(k_654)))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_654))))), GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_676)), sv_161);
}, 2, "", true));
}
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-4.5))), ((V)((-16D)))), Arr(((V)(4.5)), ((V)(16D)))), "forEach", ref _mc375[41], Fn((V _arrowThis694, int _argc683, V _a685, V _a686, V _a687, V _a688, V[] _rest684) => {
V x0_691 = default;
V x1_693 = default;
{ V _t689 = ListOf(_a685);
{ V _t690 = GetIdx(_t689, 0D);
x0_691 = _t690; }
{ V _t692 = GetIdx(_t689, 1D);
x1_693 = _t692; }
}
{
double x_695 = 0;
x_695 = Min(ToNum(x0_691), ToNum(x1_693));
while (true) {
if (!((x_695 < Max(ToNum(x0_691), ToNum(x1_693))))) break;
double x2_697 = 0;
x2_697 = (x_695 + 0.2);
Call(prop_176, V.Undef, ((V)(x2_697)), ((V)((GZ_51 - 0.35))), Fn((V _arrowThis704, int _argc698, V _a700, V _a701, V _a702, V _a703, V[] _rest699) => {
MC[] _mc723 = _mc;
Tup p_705 = default;
V k_706 = default;
V g_707 = default;
p_705 = CallT(P_57, V.Undef, ((V)(x2_697)), ((V)(0D)), ((V)((GZ_51 - 0.35))));
k_706 = p_705.Get(2);
g_707 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, sv_161);
InvokeC(Arr(Arr(((V)((-0.24))), ((V)((-0.34))), ((V)(0.3))), Arr(((V)(0.04)), ((V)((-0.46))), ((V)(0.34))), Arr(((V)(0.26)), ((V)((-0.32))), ((V)(0.28)))), "forEach", ref _mc723[40], Fn((V _arrowThis722, int _argc708, V _a710, V i_714, V _a712, V _a713, V[] _rest709) => {
V a_717 = default;
V b_719 = default;
V r_721 = default;
{ V _t715 = ListOf(_a710);
{ V _t716 = GetIdx(_t715, 0D);
a_717 = _t716; }
{ V _t718 = GetIdx(_t715, 1D);
b_719 = _t718; }
{ V _t720 = GetIdx(_t715, 2D);
r_721 = _t720; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[77], _ln[77], Call(r2_20, V.Undef, Add(p_705.Get(0), ((V)((ToNum(a_717) * ToNum(k_706)))))), Call(r2_20, V.Undef, Add(p_705.Get(1), ((V)((ToNum(b_719) * ToNum(k_706)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_721) * ToNum(k_706))))), ((V)((SEqN(i_714, 1D) ? "#5aa24c" : "#4c9140")))), g_707);
}, 2, "", true));
if (!(Truthy(lo_162))) {
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[78], _ln[78], Call(r2_20, V.Undef, ((V)((ToNum(p_705.Get(0)) - (0.05 * ToNum(k_706)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_705.Get(1)) - (0.6 * ToNum(k_706)))))), Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_706))))), ((V)("#7cc46a")), ((V)(0.7))), g_707);
}
return default;
}, 0, "", true));
x_695 = (x_695 + 0.42);
}
}
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(5.6)), ((V)(6.5))), Arr(((V)((-5.8))), ((V)(5.6))), Arr(((V)((-12.4))), ((V)(2.2))), Arr(((V)(12.6)), ((V)(0.6))), Arr(((V)((-10.6))), ((V)((-4.4)))), Arr(((V)(11.2)), ((V)((-5.4)))), Arr(((V)((-13.4))), ((V)((-1.4)))), Arr(((V)(13.2)), ((V)(4.6)))), "forEach", ref _mc375[43], Fn((V _arrowThis735, int _argc724, V _a726, V _a727, V _a728, V _a729, V[] _rest725) => {
V tx_732 = default;
V tz_734 = default;
{ V _t730 = ListOf(_a726);
{ V _t731 = GetIdx(_t730, 0D);
tx_732 = _t731; }
{ V _t733 = GetIdx(_t730, 1D);
tz_734 = _t733; }
}
return Call(prop_176, V.Undef, tx_732, tz_734, Fn((V _arrowThis742, int _argc736, V _a738, V _a739, V _a740, V _a741, V[] _rest737) => {
MC[] _mc761 = _mc;
Tup p_743 = default;
V k_744 = default;
p_743 = CallT(P_57, V.Undef, tx_732, ((V)(0D)), tz_734);
k_744 = p_743.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[79], _ln[79], Call(r2_20, V.Undef, ((V)((ToNum(p_743.Get(0)) - (0.4 * ToNum(k_744)))))), Call(r2_20, V.Undef, Add(p_743.Get(1), ((V)((0.05 * ToNum(k_744)))))), Call(r2_20, V.Undef, ((V)((1.1 * ToNum(k_744))))), Call(r2_20, V.Undef, ((V)((0.25 * ToNum(k_744))))), ((V)("#2a4a20")), ((V)(0.25))), sv_161);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[80], _ln[80], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_743.Get(0)) - (0.1 * ToNum(k_744))))))).S(" ").V(Call(r2_20, V.Undef, p_743.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_743.Get(0)) - (0.06 * ToNum(k_744))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_743.Get(1)) - (2D * ToNum(k_744))))))).S("L").V(Call(r2_20, V.Undef, Add(p_743.Get(0), ((V)((0.06 * ToNum(k_744))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_743.Get(1)) - (2D * ToNum(k_744))))))).S("L").V(Call(r2_20, V.Undef, Add(p_743.Get(0), ((V)((0.12 * ToNum(k_744))))))).S(" ").V(Call(r2_20, V.Undef, p_743.Get(1))).S("Z").End())), ((V)("#7a5034"))), sv_161);
InvokeC(Arr(Arr(((V)((-0.6))), ((V)((-2.2))), ((V)(0.62)), ((V)("#4f9a3e"))), Arr(((V)(0.55)), ((V)((-2.3))), ((V)(0.66)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-2.9))), ((V)(0.75)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.3))), ((V)(0.5)), ((V)("#66b456"))), Arr(((V)(0.35)), ((V)((-3.2))), ((V)(0.48)), ((V)("#66b456"))), Arr(((V)(0.1)), ((V)((-2.5))), ((V)(0.6)), ((V)("#5aa84a")))), "forEach", ref _mc761[42], Fn((V _arrowThis760, int _argc745, V _a747, V _a748, V _a749, V _a750, V[] _rest746) => {
V a_753 = default;
V b_755 = default;
V r_757 = default;
V c_759 = default;
{ V _t751 = ListOf(_a747);
{ V _t752 = GetIdx(_t751, 0D);
a_753 = _t752; }
{ V _t754 = GetIdx(_t751, 1D);
b_755 = _t754; }
{ V _t756 = GetIdx(_t751, 2D);
r_757 = _t756; }
{ V _t758 = GetIdx(_t751, 3D);
c_759 = _t758; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[81], _ln[81], Call(r2_20, V.Undef, Add(p_743.Get(0), ((V)((ToNum(a_753) * ToNum(k_744)))))), Call(r2_20, V.Undef, Add(p_743.Get(1), ((V)((ToNum(b_755) * ToNum(k_744)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_757) * ToNum(k_744))))), c_759), sv_161);
}, 1, "", true));
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-5.4))), ((V)(1.6))), Arr(((V)(5.2)), ((V)(1.2))), Arr(((V)((-6.8))), ((V)(3.4))), Arr(((V)(6.4)), ((V)(3.6))), Arr(((V)((-9.5))), ((V)(0.2))), Arr(((V)(9.8)), ((V)((-1.2))))), "forEach", ref _mc375[48], Fn((V _arrowThis774, int _argc762, V _a764, V i_768, V _a766, V _a767, V[] _rest763) => {
V x_771 = default;
V z_773 = default;
{ V _t769 = ListOf(_a764);
{ V _t770 = GetIdx(_t769, 0D);
x_771 = _t770; }
{ V _t772 = GetIdx(_t769, 1D);
z_773 = _t772; }
}
return Call(prop_176, V.Undef, x_771, z_773, Fn((V _arrowThis781, int _argc775, V _a777, V _a778, V _a779, V _a780, V[] _rest776) => {
MC[] _mc791 = _mc;
Tup p_782 = default;
V k_783 = default;
V st_784 = default;
V fl_785 = default;
p_782 = CallT(P_57, V.Undef, x_771, ((V)(0D)), z_773);
k_783 = p_782.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[82], _ln[82], Call(r2_20, V.Undef, p_782.Get(0)), Call(r2_20, V.Undef, p_782.Get(1)), Call(r2_20, V.Undef, ((V)((0.7 * ToNum(k_783))))), Call(r2_20, V.Undef, ((V)((0.16 * ToNum(k_783))))), ((V)("#8a5a34")), ((V)(0.85))), sv_161);
st_784 = Arr();
fl_785 = NewObj(0).V;
{
double j_786 = 0;
j_786 = 0D;
while (true) {
if (!((j_786 < 7D))) break;
double a_788 = 0;
V c_789 = default;
double h_790 = 0;
a_788 = ((-0.55) + (j_786 * 0.18));
c_789 = GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#ff9fd0"))), (ToNum(Add(i_768, ((V)(j_786)))) % 4D));
h_790 = ((System.Math.Abs(FdLibm.Sin((j_786 * 1.7))) * 0.1) * ToNum(k_783));
PushC(st_784, ref _mc791[44], Call(circ_174, V.Undef, Add(p_782.Get(0), ((V)((a_788 * ToNum(k_783))))), ((V)(((ToNum(p_782.Get(1)) - (0.12 * ToNum(k_783))) - h_790))), ((V)((0.07 * ToNum(k_783))))));
PushC(SetK(fl_785, c_789, (GetK(fl_785, c_789) is var _t792 && Truthy(_t792) ? _t792 : Arr())), ref _mc791[45], Call(circ_174, V.Undef, Add(p_782.Get(0), ((V)((a_788 * ToNum(k_783))))), ((V)(((ToNum(p_782.Get(1)) - (0.2 * ToNum(k_783))) - h_790))), ((V)((0.055 * ToNum(k_783))))));
j_786++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], InvokeC(st_784, "join", ref _mc791[46], ((V)(""))), ((V)("#58a64a"))), sv_161);
{
foreach (V _k793 in ForInKeys(fl_785)) {
V c_794 = default;
c_794 = _k793;
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[84], _ln[84], InvokeC(GetK(fl_785, c_794), "join", ref _mc791[47], ((V)(""))), c_794), sv_161);
}
}
return default;
}, 0, "", true));
}, 2, "", true));
Call(prop_176, V.Undef, ((V)(4.9)), ((V)(4.6)), Fn((V _arrowThis801, int _argc795, V _a797, V _a798, V _a799, V _a800, V[] _rest796) => {
Tup p_802 = default;
V k_803 = default;
V b_804 = default;
p_802 = CallT(P_57, V.Undef, ((V)(4.9)), ((V)(0D)), ((V)(4.6)));
k_803 = p_802.Get(2);
b_804 = Fn((V _arrowThis813, int _argc805, V dx_811, V dy_812, V _a809, V _a810, V[] _rest806) => {
V cx_814 = default;
V cy_815 = default;
double r_816 = 0;
cx_814 = Add(p_802.Get(0), ((V)((ToNum(dx_811) * ToNum(k_803)))));
cy_815 = Add(p_802.Get(1), ((V)((ToNum(dy_812) * ToNum(k_803)))));
r_816 = (0.12 * ToNum(k_803));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[85], _ln[85], Call(r2_20, V.Undef, cx_814), Call(r2_20, V.Undef, cy_815), Call(r2_20, V.Undef, ((V)(r_816))), ((V)("url(#hcBall)"))), sv_161);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(cx_814) - r_816))))).S(" ").V(Call(r2_20, V.Undef, cy_815)).S("H").V(Call(r2_20, V.Undef, Add(cx_814, ((V)(r_816))))).S("M").V(Call(r2_20, V.Undef, cx_814)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(cy_815) - r_816))))).S("V").V(Call(r2_20, V.Undef, Add(cy_815, ((V)(r_816))))).End())), ((V)("none")), ((V)("#7a3410")), ((V)(0.7)), ((V)(0.8))), sv_161);
return default;
}, 2, "", true);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[87], _ln[87], Call(r2_20, V.Undef, ((V)((ToNum(p_802.Get(0)) - (0.1 * ToNum(k_803)))))), Call(r2_20, V.Undef, p_802.Get(1)), Call(r2_20, V.Undef, ((V)((0.4 * ToNum(k_803))))), Call(r2_20, V.Undef, ((V)((0.07 * ToNum(k_803))))), ((V)("#2a4a20")), ((V)(0.25))), sv_161);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[88], _ln[88], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_802.Get(0)) - (0.3 * ToNum(k_803))))))).S(" ").V(Call(r2_20, V.Undef, p_802.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_802.Get(1)) - (0.55 * ToNum(k_803))))))).S("M").V(Call(r2_20, V.Undef, Add(p_802.Get(0), ((V)((0.3 * ToNum(k_803))))))).S(" ").V(Call(r2_20, V.Undef, p_802.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_802.Get(1)) - (0.55 * ToNum(k_803))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_802.Get(0)) - (0.32 * ToNum(k_803))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_802.Get(1)) - (0.3 * ToNum(k_803))))))).S("H").V(Call(r2_20, V.Undef, Add(p_802.Get(0), ((V)((0.32 * ToNum(k_803))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_802.Get(0)) - (0.32 * ToNum(k_803))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_802.Get(1)) - (0.55 * ToNum(k_803))))))).S("H").V(Call(r2_20, V.Undef, Add(p_802.Get(0), ((V)((0.32 * ToNum(k_803))))))).End())), ((V)("#4a4a56")), ((V)(1.4)), ((V)("round"))), sv_161);
Call(b_804, V.Undef, ((V)((-0.14))), ((V)((-0.43))));
Call(b_804, V.Undef, ((V)(0.14)), ((V)((-0.43))));
Call(b_804, V.Undef, ((V)(0.02)), ((V)((-0.15))));
return default;
}, 0, "", true));
Call(prop_176, V.Undef, ((V)((-5D))), ((V)(5.2)), Fn((V _arrowThis823, int _argc817, V _a819, V _a820, V _a821, V _a822, V[] _rest818) => {
Tup p_824 = default;
V k_825 = default;
p_824 = CallT(P_57, V.Undef, ((V)((-5D))), ((V)(0D)), ((V)(5.2)));
k_825 = p_824.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[89], _ln[89], Call(r2_20, V.Undef, p_824.Get(0)), Call(r2_20, V.Undef, p_824.Get(1)), Call(r2_20, V.Undef, ((V)((0.3 * ToNum(k_825))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_825))))), ((V)("#2a4a20")), ((V)(0.22))), sv_161);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_824.Get(0)) - (0.28 * ToNum(k_825))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_824.Get(1)) - (0.02 * ToNum(k_825))))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(p_824.Get(0)) - (0.1 * ToNum(k_825))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_824.Get(1)) - (0.1 * ToNum(k_825))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_824.Get(0), ((V)((0.02 * ToNum(k_825))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_824.Get(1)) - (0.04 * ToNum(k_825))))))).S("L").V(Call(r2_20, V.Undef, Add(p_824.Get(0), ((V)((0.06 * ToNum(k_825))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_824.Get(1), ((V)((0.02 * ToNum(k_825))))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_824.Get(0)) - (0.3 * ToNum(k_825))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_824.Get(1), ((V)((0.04 * ToNum(k_825))))))).S("Z").End())), ((V)("#ff8fb8")), ((V)("#e0608e")), ((V)(0.8))), sv_161);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[91], _ln[91], Call(r2_20, V.Undef, Add(p_824.Get(0), ((V)((0.1 * ToNum(k_825)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_824.Get(1)) - (0.24 * ToNum(k_825)))))), Call(r2_20, V.Undef, ((V)((0.08 * ToNum(k_825))))), Call(r2_20, V.Undef, ((V)((0.24 * ToNum(k_825))))), ((V)(1.2)), ((V)("#5cc2ff")), ((V)("#2f86c8")), ((V)(0.7))), sv_161);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[92], _ln[92], Call(r2_20, V.Undef, Add(p_824.Get(0), ((V)((0.11 * ToNum(k_825)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_824.Get(1)) - (0.29 * ToNum(k_825)))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_825))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_825))))), ((V)(0.8)), ((V)("#f0f4f8"))), sv_161);
return default;
}, 0, "", true));
InvokeC(InvokeC(props_175, "sort", ref _mc375[49], Fn((V _arrowThis842, int _argc834, V a_840, V b_841, V _a838, V _a839, V[] _rest835) => {
return ((V)((ToNum(GetI(b_841, 0)) - ToNum(GetI(a_840, 0)))));
}, 2, "", true)), "forEach", ref _mc375[50], Fn((V _arrowThis833, int _argc826, V p_832, V _a829, V _a830, V _a831, V[] _rest827) => {
return InvokeK(p_832, ((V)(1D)));
}, 1, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[93], _ln[93], ((V)((-XM_179))), ((V)((-20D))), Add(W_40, ((V)((2D * XM_179)))), Add(H_41, ((V)(40D))), ((V)("url(#hcSun)")), ((V)(0.25)), ((V)("translate(-180 -300) scale(2.2)"))), sv_161);
return default;
}, 2, "drawCourt", false);
drawHoop_94 = Fn((V _self843, int _argc844, V t_850, V _a847, V _a848, V _a849, V[] _rest845) => {
MC[] _mc885 = _mc;
IC[] _ic875 = _ic;
V moving_851 = default;
V swaying_852 = default;
V sun_853 = default;
V gq_854 = default;
Tup pb_855 = default;
Tup pt_856 = default;
double pw_857 = 0;
Tup pd_858 = default;
Tup a1_859 = default;
Tup a2_860 = default;
Tup a3_861 = default;
Tup a4_862 = default;
V bp_863 = default;
V bq_864 = default;
V box_865 = default;
Tup br_866 = default;
Tup c_867 = default;
V arc_868 = default;
double sw_869 = 0;
JsStrBuf nd_870 = null;
V ring_871 = default;
V r0_872 = default;
V r1_873 = default;
V r2b_874 = default;
if (_self843.IsNullish) _self843 = GlobalV;
moving_851 = ((System.Math.Abs((ToNum(hx_90) - ToNum((lastHx_93.IsNullish ? ((V)(1000000000D)) : lastHx_93)))) > 0.0001) ? V.True : V.False);
swaying_852 = (((ToNum(t_850) - ToNum(netAt_92)) < 1600D) ? V.True : V.False);
if (((!(Truthy(moving_851)) && !(Truthy(swaying_852))) && !lastHx_93.IsNullish)) {
return default;
}
lastHx_93 = hx_90;
SetC(backG_84, "innerHTML", ((V)("")), ref _ic875[12]);
SetC(frontG_86, "innerHTML", ((V)("")), ref _ic875[13]);
InvokeC(InvokeC(shG_82, "querySelectorAll", ref _mc885[52], ((V)(".hs"))), "forEach", ref _mc885[53], Fn((V _arrowThis883, int _argc876, V e_882, V _a879, V _a880, V _a881, V[] _rest877) => {
MC[] _mc884 = _mc;
return InvokeC(e_882, "remove", ref _mc884[51]);
}, 1, "", true));
sun_853 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[94], _ln[94], ((V)("hs")), ((V)(0.2))), shG_82);
InvokeC(shG_82, "insertBefore", ref _mc885[54], sun_853, GetC(shG_82, "firstChild", ref _ic875[14]));
gq_854 = Fn((V _arrowThis893, int _argc886, V pts_892, V _a889, V _a890, V _a891, V[] _rest887) => {
MC[] _mc907 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_892, "map", ref _mc907[55], Fn((V _arrowThis905, int _argc894, V _a896, V _a897, V _a898, V _a899, V[] _rest895) => {
Tup s_906 = default;
V x_902 = default;
V z_904 = default;
{ V _t900 = ListOf(_a896);
{ V _t901 = GetIdx(_t900, 0D);
x_902 = _t901; }
{ V _t903 = GetIdx(_t900, 1D);
z_904 = _t903; }
}
s_906 = CallT(P_57, V.Undef, x_902, ((V)(0D)), z_904);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_906.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_906.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc907[56], ((V)("L")))).S("Z").End())), ((V)("#2a2034"))), sun_853);
}, 1, "", true);
Call(gq_854, V.Undef, Arr(Arr(((V)((ToNum(hx_90) - 0.06))), ((V)(PZ_50))), Arr(Add(hx_90, ((V)(0.06))), ((V)(PZ_50))), Arr(Add(hx_90, ((V)(1.05))), ((V)((PZ_50 - 3.2)))), Arr(Add(hx_90, ((V)(0.93))), ((V)((PZ_50 - 3.2))))));
Call(gq_854, V.Undef, Arr(Arr(Add(hx_90, ((V)(0.95))), ((V)((PZ_50 - 2.95)))), Arr(Add(hx_90, ((V)(2.55))), ((V)((PZ_50 - 2.95)))), Arr(Add(hx_90, ((V)(2.75))), ((V)((PZ_50 - 4.05)))), Arr(Add(hx_90, ((V)(1.15))), ((V)((PZ_50 - 4.05))))));
pb_855 = CallT(P_57, V.Undef, hx_90, ((V)(0D)), ((V)(PZ_50)));
pt_856 = CallT(P_57, V.Undef, hx_90, ((V)(3.6)), ((V)(PZ_50)));
pw_857 = (0.11 * ToNum(pb_855.Get(2)));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[96], _ln[96], Call(r2_20, V.Undef, pb_855.Get(0)), Call(r2_20, V.Undef, pb_855.Get(1)), Call(r2_20, V.Undef, ((V)((0.55 * ToNum(pb_855.Get(2)))))), Call(r2_20, V.Undef, ((V)((0.1 * ToNum(pb_855.Get(2)))))), ((V)("#2a2034")), ((V)(0.28))), backG_84);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_855.Get(0)) - (0.42 * ToNum(pb_855.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_855.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_855.Get(0)) - (0.36 * ToNum(pb_855.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_855.Get(1)) - (0.22 * ToNum(pb_855.Get(2)))))))).S("H").V(Call(r2_20, V.Undef, Add(pb_855.Get(0), ((V)((0.36 * ToNum(pb_855.Get(2)))))))).S("L").V(Call(r2_20, V.Undef, Add(pb_855.Get(0), ((V)((0.42 * ToNum(pb_855.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_855.Get(1))).S("Z").End())), ((V)("#3a3a46"))), backG_84);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[98], _ln[98], Call(r2_20, V.Undef, ((V)((ToNum(pb_855.Get(0)) - (pw_857 / 2D))))), Call(r2_20, V.Undef, pt_856.Get(1)), Call(r2_20, V.Undef, ((V)(pw_857))), Call(r2_20, V.Undef, ((V)((ToNum(pb_855.Get(1)) - ToNum(pt_856.Get(1)))))), ((V)("url(#hcPole)"))), backG_84);
pd_858 = CallT(P_57, V.Undef, hx_90, ((V)(1.5)), ((V)(PZ_50)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[99], _ln[99], Call(r2_20, V.Undef, ((V)((ToNum(pb_855.Get(0)) - (pw_857 * 0.9))))), Call(r2_20, V.Undef, pd_858.Get(1)), Call(r2_20, V.Undef, ((V)((pw_857 * 1.8)))), Call(r2_20, V.Undef, ((V)(((ToNum(pb_855.Get(1)) - (0.22 * ToNum(pb_855.Get(2)))) - ToNum(pd_858.Get(1)))))), ((V)(3D)), ((V)("url(#hcPad)"))), backG_84);
a1_859 = CallT(P_57, V.Undef, hx_90, ((V)(3.5)), ((V)(PZ_50)));
a2_860 = CallT(P_57, V.Undef, hx_90, ((V)(3.42)), ((V)((BZ_49 + 0.05))));
a3_861 = CallT(P_57, V.Undef, hx_90, ((V)(3.1)), ((V)(PZ_50)));
a4_862 = CallT(P_57, V.Undef, hx_90, ((V)(3D)), ((V)((BZ_49 + 0.05))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[100], _ln[100], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a1_859.Get(0))).S(" ").V(Call(r2_20, V.Undef, a1_859.Get(1))).S("L").V(Call(r2_20, V.Undef, a2_860.Get(0))).S(" ").V(Call(r2_20, V.Undef, a2_860.Get(1))).S("M").V(Call(r2_20, V.Undef, a3_861.Get(0))).S(" ").V(Call(r2_20, V.Undef, a3_861.Get(1))).S("L").V(Call(r2_20, V.Undef, a4_862.Get(0))).S(" ").V(Call(r2_20, V.Undef, a4_862.Get(1))).End())), ((V)("#3a3a46")), ((V)(4D)), ((V)("round"))), backG_84);
bp_863 = Fn((V _arrowThis916, int _argc908, V u_914, V v_915, V _a912, V _a913, V[] _rest909) => {
return Call(P_57, V.Undef, ((V)(((ToNum(hx_90) - 0.9) + (1.8 * ToNum(u_914))))), ((V)((3.85 - (1.07 * ToNum(v_915))))), ((V)(BZ_49)));
}, 2, "", true);
bq_864 = Fn((V _arrowThis927, int _argc917, V pts_923, V a_924, V dx_925, V dy_926, V[] _rest918) => {
MC[] _mc944 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[101], _ln[101], ((V)(JsStrBuf.Begin().V(InvokeC(InvokeC(pts_923, "map", ref _mc944[57], Fn((V _arrowThis940, int _argc928, V _a930, V i_934, V _a932, V _a933, V[] _rest929) => {
Tup p_941 = default;
V u_937 = default;
V v_939 = default;
{ V _t935 = ListOf(_a930);
{ V _t936 = GetIdx(_t935, 0D);
u_937 = _t936; }
{ V _t938 = GetIdx(_t935, 1D);
v_939 = _t938; }
}
p_941 = CallT(bp_863, V.Undef, u_937, v_939);
return ((V)(JsStrBuf.Begin().S((Truthy(i_934) ? "L" : "M")).V(Call(r2_20, V.Undef, Add(p_941.Get(0), (dx_925 is var _t942 && Truthy(_t942) ? _t942 : ((V)(0D)))))).S(" ").V(Call(r2_20, V.Undef, Add(p_941.Get(1), (dy_926 is var _t943 && Truthy(_t943) ? _t943 : ((V)(0D)))))).End()));
return default;
}, 2, "", true)), "join", ref _mc944[58], ((V)("")))).S("Z").End()))), a_924), backG_84);
}, 4, "", true);
box_865 = Fn((V _arrowThis955, int _argc945, V u0_951, V v0_952, V u1_953, V v1_954, V[] _rest946) => {
return Arr(Arr(u0_951, v0_952), Arr(u1_953, v0_952), Arr(u1_953, v1_954), Arr(u0_951, v1_954));
}, 4, "", true);
Call(bq_864, V.Undef, Call(box_865, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[102], _ln[102], ((V)("#2a2034")), ((V)(0.25))), ((V)(2D)), ((V)(3D)));
Call(bq_864, V.Undef, Call(box_865, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[103], _ln[103], ((V)("url(#hcBoard)")), ((V)("#f4f6fa")), ((V)(4D)), ((V)("round"))));
Call(bq_864, V.Undef, Call(box_865, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[104], _ln[104], ((V)("none")), ((V)("#9aa4b4")), ((V)(1D))));
Call(bq_864, V.Undef, Arr(Arr(((V)(0.12)), ((V)(0.03))), Arr(((V)(0.3)), ((V)(0.03))), Arr(((V)(0.12)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.4)))), Lit(ref _sh[105], _ln[105], ((V)("#ffffff")), ((V)(0.6))));
Call(bq_864, V.Undef, Call(box_865, V.Undef, ((V)((1D / 3D))), ((V)(0.327)), ((V)((2D / 3D))), ((V)(0.72))), Lit(ref _sh[106], _ln[106], ((V)("none")), ((V)("#e8483c")), ((V)(2.4))));
Call(bq_864, V.Undef, Call(box_865, V.Undef, ((V)(0D)), ((V)(0.965)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[107], _ln[107], ((V)("#e8483c"))));
br_866 = CallT(P_57, V.Undef, hx_90, ((V)((RY_47 - 0.02))), ((V)((BZ_49 - 0.01))));
c_867 = CallT(P_57, V.Undef, hx_90, ((V)(RY_47)), ((V)(RZ_48)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(br_866.Get(0)) - 3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_866.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(br_866.Get(0), ((V)(3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_866.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(c_867.Get(0), ((V)(2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_867.Get(1)) - 1D) - ((RR_45 * ToNum(c_867.Get(2))) * 0.3)))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(c_867.Get(0)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_867.Get(1)) - 1D) - ((RR_45 * ToNum(c_867.Get(2))) * 0.3)))))).S("Z").End())), ((V)("#c8501e"))), backG_84);
arc_868 = Fn((V _arrowThis967, int _argc956, V a0_962, V a1_963, V w_964, V col_965, V[] _rest957) => {
JsStrBuf d_968 = null;
V g_966 = default;
g_966 = (_argc956 > 4 ? _rest957[0] : V.Undef);
d_968 = JsStrBuf.Local("");
{
double i_969 = 0;
i_969 = 0D;
while (true) {
if (!((i_969 <= 16D))) break;
V a_971 = default;
Tup s_972 = default;
a_971 = Add(a0_962, ((V)((((ToNum(a1_963) - ToNum(a0_962)) * i_969) / 16D))));
s_972 = CallT(P_57, V.Undef, Add(hx_90, ((V)((FdLibm.Cos(ToNum(a_971)) * RR_45)))), ((V)(RY_47)), ((V)((RZ_48 + (FdLibm.Sin(ToNum(a_971)) * RR_45)))));
d_968.S((NumTruthy(i_969) ? "L" : "M")).V(Call(r2_20, V.Undef, s_972.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_972.Get(1)));
i_969++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[109], _ln[109], ((V)(d_968.Str)), ((V)("none")), col_965, w_964, ((V)("round"))), g_966);
return default;
}, 5, "", true);
Call(arc_868, V.Undef, GetC(V_54, "a", ref _ic875[15]), Add(GetC(V_54, "a", ref _ic875[16]), ((V)(System.Math.PI))), ((V)(2.6)), ((V)("#c8501e")), backG_84);
sw_869 = ((netSw_91 * FdLibm.Sin(((ToNum(t_850) - ToNum(netAt_92)) / 70D))) * FdLibm.Exp(((-(ToNum(t_850) - ToNum(netAt_92))) / 500D)));
nd_870 = JsStrBuf.Local("");
ring_871 = Fn((V _arrowThis982, int _argc973, V yy_979, V rr_980, V k_981, V _a978, V[] _rest974) => {
MC[] _mc994 = _mc;
IC[] _ic993 = _ic;
return InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic993[17]), V.Undef, ((V)(12D)))).V, "map", ref _mc994[59], Fn((V _arrowThis991, int _argc983, V __989, V i_990, V _a987, V _a988, V[] _rest984) => {
double a_992 = 0;
a_992 = (((ToNum(i_990) / 12D) * System.Math.PI) * 2D);
return Call(P_57, V.Undef, Add(Add(hx_90, ((V)((FdLibm.Cos(a_992) * ToNum(rr_980))))), ((V)(((sw_869 * 0.05) * ToNum(k_981))))), yy_979, ((V)((RZ_48 + (FdLibm.Sin(a_992) * ToNum(rr_980))))));
return default;
}, 2, "", true));
}, 3, "", true);
r0_872 = Call(ring_871, V.Undef, ((V)(RY_47)), ((V)(RR_45)), ((V)(0D)));
r1_873 = Call(ring_871, V.Undef, ((V)((RY_47 - 0.22))), ((V)((RR_45 * 0.82))), ((V)(1D)));
r2b_874 = Call(ring_871, V.Undef, ((V)((RY_47 - 0.42))), ((V)((RR_45 * 0.6))), ((V)(2D)));
{
double i_995 = 0;
i_995 = 0D;
while (true) {
if (!((i_995 < 12D))) break;
double j_997 = 0;
j_997 = ((i_995 + 1D) % 12D);
nd_870.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_872, i_995), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_872, i_995), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_873, j_997), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_873, j_997), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_874, i_995), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_874, i_995), 1)));
nd_870.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_872, j_997), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_872, j_997), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_873, i_995), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_873, i_995), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_874, j_997), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_874, j_997), 1)));
i_995++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[110], _ln[110], ((V)(nd_870.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.95))), frontG_86);
Call(arc_868, V.Undef, Add(GetC(V_54, "a", ref _ic875[18]), ((V)(System.Math.PI))), Add(GetC(V_54, "a", ref _ic875[19]), ((V)((System.Math.PI * 2D)))), ((V)(3D)), ((V)("#f07a2e")), frontG_86);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[111], _ln[111], Call(r2_20, V.Undef, c_867.Get(0)), Call(r2_20, V.Undef, c_867.Get(1)), Call(r2_20, V.Undef, ((V)((RR_45 * ToNum(c_867.Get(2)))))), Call(r2_20, V.Undef, ((V)(((RR_45 * ToNum(c_867.Get(2))) * 0.3)))), ((V)("none")), ((V)("#ffb070")), ((V)(0.8)), ((V)(0.6))), frontG_86);
return default;
}, 1, "drawHoop", false);
stepB_95 = Fn((V _self998, int _argc999, V b_1005, V dt_1006, V h_1007, V t_1008, V[] _rest1000) => {
MC[] _mc1028 = _mc;
IC[] _ic1022 = _ic;
V py_1010 = default;
double ins0_1011 = 0;
double rx_1012 = 0;
double rz_1013 = 0;
V d_1014 = default;
V qx_1015 = default;
double qz_1016 = 0;
double ex_1017 = 0;
double ey_1018 = 0;
double ez_1019 = 0;
double dist_1020 = 0;
double din_1021 = 0;
V @out_1009 = default;
if (_self998.IsNullish) _self998 = GlobalV;
@out_1009 = (_argc999 > 4 ? _rest1000[0] : V.Undef);
py_1010 = GetC(b_1005, "y", ref _ic1022[20]);
ins0_1011 = Hypot((ToNum(GetC(b_1005, "x", ref _ic1022[21])) - ToNum(h_1007)), (ToNum(GetC(b_1005, "z", ref _ic1022[22])) - RZ_48));
OpSetC(b_1005, "vy", 1, ((V)((G_43 * ToNum(dt_1006)))), ref _ic1022[23]);
OpSetC(b_1005, "x", 0, ((V)((ToNum(GetC(b_1005, "vx", ref _ic1022[24])) * ToNum(dt_1006)))), ref _ic1022[25]);
OpSetC(b_1005, "y", 0, ((V)((ToNum(GetC(b_1005, "vy", ref _ic1022[26])) * ToNum(dt_1006)))), ref _ic1022[27]);
OpSetC(b_1005, "z", 0, ((V)((ToNum(GetC(b_1005, "vz", ref _ic1022[28])) * ToNum(dt_1006)))), ref _ic1022[29]);
rx_1012 = (ToNum(GetC(b_1005, "x", ref _ic1022[30])) - ToNum(h_1007));
rz_1013 = (ToNum(GetC(b_1005, "z", ref _ic1022[31])) - RZ_48);
d_1014 = (((V)(Hypot(rx_1012, rz_1013))) is var _t1023 && Truthy(_t1023) ? _t1023 : ((V)(0.000001)));
qx_1015 = Add(h_1007, ((V)(((RR_45 * rx_1012) / ToNum(d_1014)))));
qz_1016 = (RZ_48 + ((RR_45 * rz_1013) / ToNum(d_1014)));
ex_1017 = (ToNum(GetC(b_1005, "x", ref _ic1022[32])) - ToNum(qx_1015));
ey_1018 = (ToNum(GetC(b_1005, "y", ref _ic1022[33])) - RY_47);
ez_1019 = (ToNum(GetC(b_1005, "z", ref _ic1022[34])) - qz_1016);
dist_1020 = Hypot(ex_1017, ey_1018, ez_1019);
if ((dist_1020 < (BR_44 + RT_46))) {
double nx_1024 = 0;
double ny_1025 = 0;
double nz_1026 = 0;
double vn_1027 = 0;
nx_1024 = (ex_1017 / dist_1020);
ny_1025 = (ey_1018 / dist_1020);
nz_1026 = (ez_1019 / dist_1020);
vn_1027 = (((ToNum(GetC(b_1005, "vx", ref _ic1022[35])) * nx_1024) + (ToNum(GetC(b_1005, "vy", ref _ic1022[36])) * ny_1025)) + (ToNum(GetC(b_1005, "vz", ref _ic1022[37])) * nz_1026));
if ((vn_1027 < 0D)) {
OpSetC(b_1005, "vx", 1, ((V)(((1.55 * vn_1027) * nx_1024))), ref _ic1022[38]);
OpSetC(b_1005, "vy", 1, ((V)(((1.55 * vn_1027) * ny_1025))), ref _ic1022[39]);
OpSetC(b_1005, "vz", 1, ((V)(((1.55 * vn_1027) * nz_1026))), ref _ic1022[40]);
OpSetC(b_1005, "vx", 2, ((V)(0.92)), ref _ic1022[41]);
OpSetC(b_1005, "vz", 2, ((V)(0.92)), ref _ic1022[42]);
IncM(b_1005, "rim", 1D, false);
PushC(GetC(@out_1009, "ev", ref _ic1022[43]), ref _mc1028[60], Arr(t_1008, ((V)("rim"))));
}
SetC(b_1005, "x", Add(qx_1015, ((V)((nx_1024 * (BR_44 + RT_46))))), ref _ic1022[44]);
SetC(b_1005, "y", ((V)((RY_47 + (ny_1025 * (BR_44 + RT_46))))), ref _ic1022[45]);
SetC(b_1005, "z", ((V)((qz_1016 + (nz_1026 * (BR_44 + RT_46))))), ref _ic1022[46]);
}
if ((((((GtN(GetC(b_1005, "vz", ref _ic1022[47]), 0D) && GtN(Add(GetC(b_1005, "z", ref _ic1022[48]), ((V)(BR_44))), BZ_49)) && LtN(GetC(b_1005, "z", ref _ic1022[49]), (BZ_49 + 0.08))) && (System.Math.Abs((ToNum(GetC(b_1005, "x", ref _ic1022[50])) - ToNum(h_1007))) < (0.9 + (BR_44 * 0.5)))) && GtN(GetC(b_1005, "y", ref _ic1022[51]), (2.78 - (BR_44 * 0.5)))) && LtN(GetC(b_1005, "y", ref _ic1022[52]), (3.85 + (BR_44 * 0.5))))) {
SetC(b_1005, "vz", ((V)(((-ToNum(GetC(b_1005, "vz", ref _ic1022[53]))) * 0.6))), ref _ic1022[54]);
OpSetC(b_1005, "vx", 2, ((V)(0.9)), ref _ic1022[55]);
SetC(b_1005, "z", ((V)((BZ_49 - BR_44))), ref _ic1022[56]);
IncM(b_1005, "board", 1D, false);
PushC(GetC(@out_1009, "ev", ref _ic1022[57]), ref _mc1028[61], Arr(t_1008, ((V)("board"))));
}
din_1021 = Hypot((ToNum(GetC(b_1005, "x", ref _ic1022[58])) - ToNum(h_1007)), (ToNum(GetC(b_1005, "z", ref _ic1022[59])) - RZ_48));
if ((((LtN(GetC(b_1005, "y", ref _ic1022[60]), RY_47) && GtN(GetC(b_1005, "y", ref _ic1022[61]), (RY_47 - 0.45))) && (ins0_1011 < RR_45)) && GeN(py_1010, (RY_47 - 0.45)))) {
if ((din_1021 > ((RR_45 * 0.78) - (BR_44 * 0.4)))) {
double k_1029 = 0;
k_1029 = (((RR_45 * 0.78) - (BR_44 * 0.4)) / din_1021);
SetC(b_1005, "x", Add(h_1007, ((V)(((ToNum(GetC(b_1005, "x", ref _ic1022[62])) - ToNum(h_1007)) * k_1029)))), ref _ic1022[63]);
SetC(b_1005, "z", ((V)((RZ_48 + ((ToNum(GetC(b_1005, "z", ref _ic1022[64])) - RZ_48) * k_1029)))), ref _ic1022[65]);
}
OpSetC(b_1005, "vx", 2, ((V)(0.9)), ref _ic1022[66]);
OpSetC(b_1005, "vz", 2, ((V)(0.9)), ref _ic1022[67]);
OpSetC(b_1005, "vy", 2, ((V)(0.97)), ref _ic1022[68]);
}
if (((((!(Truthy(GetC(b_1005, "scored", ref _ic1022[69]))) && GeN(py_1010, RY_47)) && LtN(GetC(b_1005, "y", ref _ic1022[70]), RY_47)) && LtN(GetC(b_1005, "vy", ref _ic1022[71]), 0D)) && (Hypot((ToNum(GetC(b_1005, "x", ref _ic1022[72])) - ToNum(h_1007)), (ToNum(GetC(b_1005, "z", ref _ic1022[73])) - RZ_48)) < (RR_45 - 0.02)))) {
SetC(b_1005, "scored", ((V)(1D)), ref _ic1022[74]);
SetC(@out_1009, "scored", ((V)(1D)), ref _ic1022[75]);
SetC(@out_1009, "swish", ((V)(((!(Truthy(GetC(b_1005, "rim", ref _ic1022[76]))) && !(Truthy(GetC(b_1005, "board", ref _ic1022[77])))) ? 1D : 0D))), ref _ic1022[78]);
SetC(@out_1009, "tScore", t_1008, ref _ic1022[79]);
PushC(GetC(@out_1009, "ev", ref _ic1022[80]), ref _mc1028[62], Arr(t_1008, ((V)("basket"))));
}
if (LtN(GetC(b_1005, "y", ref _ic1022[81]), BR_44)) {
SetC(b_1005, "y", ((V)(BR_44)), ref _ic1022[82]);
if ((System.Math.Abs(ToNum(GetC(b_1005, "vy", ref _ic1022[83]))) > 1.2)) {
IncM(b_1005, "bounces", 1D, false);
PushC(GetC(@out_1009, "ev", ref _ic1022[84]), ref _mc1028[63], Arr(t_1008, ((V)("ground"))));
if (LtN(GetC(@out_1009, "tGround", ref _ic1022[85]), 0D)) {
SetC(@out_1009, "tGround", t_1008, ref _ic1022[86]);
}
}
SetC(b_1005, "vy", ((V)(((-ToNum(GetC(b_1005, "vy", ref _ic1022[87]))) * 0.55))), ref _ic1022[88]);
OpSetC(b_1005, "vx", 2, ((V)(0.8)), ref _ic1022[89]);
OpSetC(b_1005, "vz", 2, ((V)(0.8)), ref _ic1022[90]);
if ((System.Math.Abs(ToNum(GetC(b_1005, "vy", ref _ic1022[91]))) < 0.6)) {
SetC(b_1005, "vy", ((V)(0D)), ref _ic1022[92]);
}
}
return default;
}, 5, "stepB", false);
sim_96 = Fn((V _self1030, int _argc1031, V k_1037, V a_1038, V tL_1039, V _a1036, V[] _rest1032) => {
MC[] _mc1050 = _mc;
IC[] _ic1049 = _ic;
V v_1040 = default;
V ph_1041 = default;
double ct_1042 = 0;
V b_1043 = default;
V @out_1044 = default;
double n_1045 = 0;
if (_self1030.IsNullish) _self1030 = GlobalV;
v_1040 = Call(vOf_74, V.Undef, k_1037);
ph_1041 = Add(PH0_71, ((V)(((Sign(ToNum(a_1038)) * Pow(System.Math.Abs(ToNum(a_1038)), 1.8)) * 0.16))));
ct_1042 = FdLibm.Cos(TH_60);
b_1043 = Lit(ref _sh[112], _ln[112], GetI(REL_69, 0), GetI(REL_69, 1), GetI(REL_69, 2), ((V)(((FdLibm.Sin(ToNum(ph_1041)) * ToNum(v_1040)) * ct_1042))), ((V)(((FdLibm.Cos(ToNum(ph_1041)) * ToNum(v_1040)) * ct_1042))), ((V)((ToNum(v_1040) * FdLibm.Sin(TH_60)))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
@out_1044 = Lit(ref _sh[113], _ln[113], Arr(), Arr(), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)((-1D))), k_1037, a_1038, tL_1039);
n_1045 = Round((LIFE_64 / DT_63));
{
double i_1046 = 0;
i_1046 = 0D;
while (true) {
if (!((i_1046 <= n_1045))) break;
double t_1048 = 0;
t_1048 = (i_1046 * DT_63);
PushC(GetC(@out_1044, "pos", ref _ic1049[96]), ref _mc1050[64], Arr(GetC(b_1043, "x", ref _ic1049[93]), GetC(b_1043, "y", ref _ic1049[94]), GetC(b_1043, "z", ref _ic1049[95])));
Call(stepB_95, V.Undef, b_1043, ((V)(DT_63)), Call(hxAt_79, V.Undef, Add(tL_1039, ((V)((t_1048 * 1000D))))), ((V)(t_1048)), @out_1044);
i_1046++;
}
}
return @out_1044;
return default;
}, 3, "sim", false);
mkBall_114 = Fn((V _self1051, int _argc1052, V layer_1058, V _a1055, V _a1056, V _a1057, V[] _rest1053) => {
V g_1059 = default;
V sh_1060 = default;
V b_1061 = default;
V sm_1062 = default;
V hl_1063 = default;
V fl_1064 = default;
if (_self1051.IsNullish) _self1051 = GlobalV;
g_1059 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, (layer_1058 is var _t1065 && Truthy(_t1065) ? _t1065 : slotH_88));
sh_1060 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[114], _ln[114], ((V)("#2a2034")), ((V)(0.18))), shG_82);
b_1061 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[115], _ln[115], ((V)(10D)), ((V)("url(#ygBall)"))), g_1059);
sm_1062 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], ((V)("none")), ((V)("#7a3410")), ((V)(1.4)), ((V)("round")), ((V)(0.85))), g_1059);
hl_1063 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[117], _ln[117], ((V)("#ffffff")), ((V)(0.35))), g_1059);
fl_1064 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[118], _ln[118], ((V)("none")), ((V)("#ffd84a")), ((V)(2D)), ((V)(0D))), g_1059);
return Lit(ref _sh[119], _ln[119], g_1059, sh_1060, b_1061, sm_1062, hl_1063, fl_1064, GetI(HOLD_68, 0), GetI(HOLD_68, 1), GetI(HOLD_68, 2), ((V)(0D)), tNow_109, ((V)(0D)));
return default;
}, 1, "mkBall", false);
drawBall_115 = Fn((V _self1066, int _argc1067, V o_1073, V t_1074, V _a1071, V _a1072, V[] _rest1068) => {
MC[] _mc1083 = _mc;
IC[] _ic1082 = _ic;
Tup s_1075 = default;
double r_1076 = 0;
V sp_1077 = default;
double c_1078 = 0;
double sn_1079 = 0;
Tup g0_1080 = default;
V hgt_1081 = default;
if (_self1066.IsNullish) _self1066 = GlobalV;
s_1075 = CallT(P_57, V.Undef, GetC(o_1073, "x", ref _ic1082[97]), GetC(o_1073, "y", ref _ic1082[98]), GetC(o_1073, "z", ref _ic1082[99]));
r_1076 = ((BR_44 * ToNum(s_1075.Get(2))) * ToNum((GetC(o_1073, "pop", ref _ic1082[101]).IsNullish ? ((V)(1D)) : GetC(o_1073, "pop", ref _ic1082[100]))));
InvokeC(GetC(o_1073, "b", ref _ic1082[102]), "setAttribute", ref _mc1083[65], ((V)("cx")), Call(r2_20, V.Undef, s_1075.Get(0)));
InvokeC(GetC(o_1073, "b", ref _ic1082[103]), "setAttribute", ref _mc1083[66], ((V)("cy")), Call(r2_20, V.Undef, s_1075.Get(1)));
InvokeC(GetC(o_1073, "b", ref _ic1082[104]), "setAttribute", ref _mc1083[67], ((V)("r")), Call(r2_20, V.Undef, ((V)(r_1076))));
sp_1077 = GetC(o_1073, "spin", ref _ic1082[105]);
c_1078 = FdLibm.Cos(ToNum(sp_1077));
sn_1079 = FdLibm.Sin(ToNum(sp_1077));
InvokeC(GetC(o_1073, "sm", ref _ic1082[106]), "setAttribute", ref _mc1083[68], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1075.Get(0)) - (r_1076 * c_1078)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1075.Get(1)) - (r_1076 * sn_1079)))))).S("L").V(Call(r2_20, V.Undef, Add(s_1075.Get(0), ((V)((r_1076 * c_1078)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1075.Get(1), ((V)((r_1076 * sn_1079)))))).S("M").V(Call(r2_20, V.Undef, Add(s_1075.Get(0), ((V)((r_1076 * sn_1079)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1075.Get(1)) - (r_1076 * c_1078)))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1075.Get(0)) - ((r_1076 * 0.25) * c_1078)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1075.Get(1)) - ((r_1076 * 0.25) * sn_1079)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1075.Get(0)) - (r_1076 * sn_1079)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1075.Get(1), ((V)((r_1076 * c_1078)))))).End())));
InvokeC(GetC(o_1073, "hl", ref _ic1082[107]), "setAttribute", ref _mc1083[69], ((V)("cx")), Call(r2_20, V.Undef, ((V)((ToNum(s_1075.Get(0)) - (r_1076 * 0.35))))));
InvokeC(GetC(o_1073, "hl", ref _ic1082[108]), "setAttribute", ref _mc1083[70], ((V)("cy")), Call(r2_20, V.Undef, ((V)((ToNum(s_1075.Get(1)) - (r_1076 * 0.4))))));
InvokeC(GetC(o_1073, "hl", ref _ic1082[109]), "setAttribute", ref _mc1083[71], ((V)("rx")), Call(r2_20, V.Undef, ((V)((r_1076 * 0.4)))));
InvokeC(GetC(o_1073, "hl", ref _ic1082[110]), "setAttribute", ref _mc1083[72], ((V)("ry")), Call(r2_20, V.Undef, ((V)((r_1076 * 0.25)))));
InvokeC(GetC(o_1073, "fl", ref _ic1082[111]), "setAttribute", ref _mc1083[73], ((V)("cx")), Call(r2_20, V.Undef, s_1075.Get(0)));
InvokeC(GetC(o_1073, "fl", ref _ic1082[112]), "setAttribute", ref _mc1083[74], ((V)("cy")), Call(r2_20, V.Undef, s_1075.Get(1)));
InvokeC(GetC(o_1073, "fl", ref _ic1082[113]), "setAttribute", ref _mc1083[75], ((V)("r")), Call(r2_20, V.Undef, ((V)((r_1076 + 2D)))));
InvokeC(GetC(o_1073, "fl", ref _ic1082[115]), "setAttribute", ref _mc1083[76], ((V)("opacity")), ((V)((Truthy(GetC(o_1073, "fire", ref _ic1082[114])) ? (0.5 + (0.4 * FdLibm.Sin((ToNum(t_1074) / 60D)))) : 0D))));
g0_1080 = CallT(P_57, V.Undef, GetC(o_1073, "x", ref _ic1082[116]), ((V)(0D)), GetC(o_1073, "z", ref _ic1082[117]));
hgt_1081 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(o_1073, "y", ref _ic1082[118])) / 4D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(GetC(o_1073, "sh", ref _ic1082[120]), "setAttribute", ref _mc1083[77], ((V)("cx")), Call(r2_20, V.Undef, Add(g0_1080.Get(0), ((V)((ToNum(GetC(o_1073, "y", ref _ic1082[119])) * 3D))))));
InvokeC(GetC(o_1073, "sh", ref _ic1082[121]), "setAttribute", ref _mc1083[78], ((V)("cy")), Call(r2_20, V.Undef, g0_1080.Get(1)));
InvokeC(GetC(o_1073, "sh", ref _ic1082[122]), "setAttribute", ref _mc1083[79], ((V)("rx")), Call(r2_20, V.Undef, ((V)((((BR_44 * ToNum(g0_1080.Get(2))) * 1.1) * ToNum(hgt_1081))))));
InvokeC(GetC(o_1073, "sh", ref _ic1082[123]), "setAttribute", ref _mc1083[80], ((V)("ry")), Call(r2_20, V.Undef, ((V)((((BR_44 * ToNum(g0_1080.Get(2))) * 0.3) * ToNum(hgt_1081))))));
InvokeC(GetC(o_1073, "sh", ref _ic1082[124]), "setAttribute", ref _mc1083[81], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.2 * ToNum(hgt_1081))))));
return default;
}, 2, "drawBall", false);
pullOf_116 = Fn((V _self1084, int _argc1085, V d_1091, V _a1088, V _a1089, V _a1090, V[] _rest1086) => {
IC[] _ic1093 = _ic;
double len_1092 = 0;
if (_self1084.IsNullish) _self1084 = GlobalV;
len_1092 = Hypot(ToNum(GetC(d_1091, "x", ref _ic1093[125])), ToNum(GetC(d_1091, "y", ref _ic1093[126])));
if ((LtN(GetC(d_1091, "y", ref _ic1093[127]), 6D) || (len_1092 < 16D))) {
return V.Null;
}
return Lit(ref _sh[120], _ln[120], Call(cl_18, V.Undef, ((V)(((len_1092 - 16D) / PULL_62))), ((V)(0D)), ((V)(1D))), Call(cl_18, V.Undef, ((V)((((-ToNum(GetC(d_1091, "x", ref _ic1093[128]))) / Max(60D, ToNum(GetC(d_1091, "y", ref _ic1093[129])))) * 0.9))), ((V)((-1.2))), ((V)(1.2))));
return default;
}, 1, "pullOf", false);
arriveT_117 = Fn((V _self1094, int _argc1095, V S1_1101, V _a1098, V _a1099, V _a1100, V[] _rest1096) => {
IC[] _ic1104 = _ic;
V ps_1102 = default;
double top_1103 = 0;
if (_self1094.IsNullish) _self1094 = GlobalV;
if (Truthy(GetC(S1_1101, "scored", ref _ic1104[130]))) {
return GetC(S1_1101, "tScore", ref _ic1104[131]);
}
ps_1102 = GetC(S1_1101, "pos", ref _ic1104[132]);
top_1103 = 0D;
{
double i_1105 = 0;
i_1105 = 1D;
while (true) {
if (!(Lt(((V)(i_1105)), GetLen(ps_1102)))) break;
if (Gt(GetI(GetIdx(ps_1102, i_1105), 1), GetI(GetIdx(ps_1102, top_1103), 1))) {
top_1103 = i_1105;
}
if ((GeN(GetI(GetIdx(ps_1102, (i_1105 - 1D)), 1), RY_47) && LtN(GetI(GetIdx(ps_1102, i_1105), 1), RY_47))) {
return ((V)((i_1105 * DT_63)));
}
i_1105++;
}
}
return ((V)((top_1103 * DT_63)));
return default;
}, 1, "arriveT", false);
drawPath_118 = Fn((V _self1107, int _argc1108, V S1_1114, V _a1111, V _a1112, V _a1113, V[] _rest1109) => {
MC[] _mc1133 = _mc;
IC[] _ic1124 = _ic;
V ok_1115 = default;
V col_1116 = default;
V end_1117 = default;
V tA_1118 = default;
V tH_1119 = default;
V moving_1120 = default;
Tup c_1121 = default;
V rx_1122 = default;
V ry_1123 = default;
if (_self1107.IsNullish) _self1107 = GlobalV;
SetC(pathG_87, "innerHTML", ((V)("")), ref _ic1124[133]);
SetC(bandG_89, "innerHTML", ((V)("")), ref _ic1124[134]);
if ((!(Truthy(S1_1114)) || !(Truthy(aim_110)))) {
return default;
}
ok_1115 = GetC(S1_1114, "scored", ref _ic1124[135]);
col_1116 = ((V)((Truthy(ok_1115) ? "#38d96a" : "#ff4d5e")));
end_1117 = (Truthy(ok_1115) ? Add(GetC(S1_1114, "tScore", ref _ic1124[136]), ((V)(0.14))) : ((V)(Min(1.7, ToNum((GtN(GetC(S1_1114, "tGround", ref _ic1124[138]), 0D) ? GetC(S1_1114, "tGround", ref _ic1124[137]) : ((V)(1.7)))), ToNum(Add(GetI((InvokeC(GetC(S1_1114, "ev", ref _ic1124[139]), "find", ref _mc1133[82], Fn((V _arrowThis1132, int _argc1125, V e_1131, V _a1128, V _a1129, V _a1130, V[] _rest1126) => {
return ((SEqS(GetI(e_1131, 1), "rim") || SEqS(GetI(e_1131, 1), "board")) ? V.True : V.False);
}, 1, "", true)) is var _t1134 && Truthy(_t1134) ? _t1134 : Arr(((V)(9D)))), 0), ((V)(0.35))))))));
{
double t_1135 = 0;
double i_1136 = 0;
t_1135 = 0.03;
i_1136 = 0D;
while (true) {
if (!(Le(((V)(t_1135)), end_1117))) break;
Tup p_1138 = default;
Tup s_1139 = default;
V r_1140 = default;
p_1138 = CallT(posAt_97, V.Undef, S1_1114, ((V)(t_1135)));
s_1139 = CallT(P_57, V.Undef, p_1138.Get(0), p_1138.Get(1), p_1138.Get(2));
r_1140 = Call(cl_18, V.Undef, ((V)(((2.9 * ToNum(s_1139.Get(2))) / 170D))), ((V)(1.4)), ((V)(3.2)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[121], _ln[121], Call(r2_20, V.Undef, s_1139.Get(0)), Call(r2_20, V.Undef, s_1139.Get(1)), Call(r2_20, V.Undef, Add(r_1140, ((V)(1.1)))), ((V)("#1e1430")), ((V)(0.32))), pathG_87);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[122], _ln[122], Call(r2_20, V.Undef, s_1139.Get(0)), Call(r2_20, V.Undef, s_1139.Get(1)), Call(r2_20, V.Undef, r_1140), col_1116), pathG_87);
t_1135 = (t_1135 + (1D / 30D));
i_1136++;
}
}
tA_1118 = Call(arriveT_117, V.Undef, S1_1114);
tH_1119 = Add(GetC(S1_1114, "tL", ref _ic1124[140]), ((V)((ToNum(tA_1118) * 1000D))));
moving_1120 = ((!(Truthy(GetC(api_136, "_still", ref _ic1124[141]))) && Gt(tH_1119, GetC(M_78, "t1", ref _ic1124[142]))) ? V.True : V.False);
c_1121 = CallT(P_57, V.Undef, Call(hxAt_79, V.Undef, tH_1119), ((V)(RY_47)), ((V)(RZ_48)));
rx_1122 = Call(r2_20, V.Undef, ((V)(((RR_45 * ToNum(c_1121.Get(2))) + 4D))));
ry_1123 = Call(r2_20, V.Undef, ((V)((((RR_45 * ToNum(c_1121.Get(2))) * 0.3) + 3D))));
if (Truthy((ok_1115 is var _t1141 && Truthy(_t1141) ? _t1141 : moving_1120))) {
if (Truthy(moving_1120)) {
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[123], _ln[123], Call(r2_20, V.Undef, c_1121.Get(0)), Call(r2_20, V.Undef, c_1121.Get(1)), rx_1122, ry_1123, col_1116, ((V)(0.2)), ((V)("#1e1430")), ((V)(5D)), ((V)(0.3))), pathG_87);
}
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[124], _ln[124], Call(r2_20, V.Undef, c_1121.Get(0)), Call(r2_20, V.Undef, c_1121.Get(1)), rx_1122, ry_1123, ((V)("none")), col_1116, ((V)((Truthy(moving_1120) ? 3D : 2.4))), ((V)(0.9))), pathG_87);
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[125], _ln[125], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(aim_110, "x0", ref _ic1124[143]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_110, "y0", ref _ic1124[144]))).S("L").V(Call(r2_20, V.Undef, GetC(aim_110, "x", ref _ic1124[145]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_110, "y", ref _ic1124[146]))).End())), ((V)("#ffffff")), ((V)(3D)), ((V)("2 6")), ((V)("round")), ((V)(0.8))), bandG_89);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[126], _ln[126], Call(r2_20, V.Undef, GetC(aim_110, "x0", ref _ic1124[147])), Call(r2_20, V.Undef, GetC(aim_110, "y0", ref _ic1124[148])), ((V)(6D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.85))), bandG_89);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[127], _ln[127], Call(r2_20, V.Undef, GetC(aim_110, "x", ref _ic1124[149])), Call(r2_20, V.Undef, GetC(aim_110, "y", ref _ic1124[150])), ((V)(9D)), col_1116, ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), bandG_89);
return default;
}, 1, "drawPath", false);
release_119 = Fn((V _self1142, int _argc1143, V k_1149, V a_1150, V S0_1151, V _a1148, V[] _rest1144) => {
MC[] _mc1157 = _mc;
IC[] _ic1155 = _ic;
V tL_1152 = default;
V S1_1153 = default;
if (_self1142.IsNullish) _self1142 = GlobalV;
if (Truthy(((!(Truthy(held_102)) ? V.True : V.False) is var _t1154 && Truthy(_t1154) ? _t1154 : thr_111))) {
return default;
}
tL_1152 = (Truthy(S0_1151) ? GetC(S0_1151, "tL", ref _ic1155[151]) : Add(tNow_109, ((V)(THROW_61))));
S1_1153 = (Truthy((S0_1151 is var _t1156 && !Truthy(_t1156) ? _t1156 : ((System.Math.Abs((ToNum(GetC(S0_1151, "tL", ref _ic1155[152])) - ToNum(tL_1152))) < 1D) ? V.True : V.False))) ? S0_1151 : Call(sim_96, V.Undef, k_1149, a_1150, tL_1152));
thr_111 = Lit(ref _sh[128], _ln[128], tNow_109, tL_1152, k_1149, a_1150, S1_1153, Arr(GetC(held_102, "x", ref _ic1155[153]), GetC(held_102, "y", ref _ic1155[154]), GetC(held_102, "z", ref _ic1155[155])));
aim_110 = V.Null;
Call(drawPath_118, V.Undef, V.Null);
InvokeC(SFX_21, "whoosh", ref _mc1157[83]);
return default;
}, 3, "release", false);
launch_120 = Fn((V _self1158, int _argc1159, V _a1161, V _a1162, V _a1163, V _a1164, V[] _rest1160) => {
MC[] _mc1167 = _mc;
IC[] _ic1166 = _ic;
V b_1165 = default;
if (_self1158.IsNullish) _self1158 = GlobalV;
b_1165 = held_102;
held_102 = V.Null;
SetC(b_1165, "S", GetC(thr_111, "S", ref _ic1166[156]), ref _ic1166[157]);
SetC(b_1165, "tl", GetC(thr_111, "tL", ref _ic1166[158]), ref _ic1166[159]);
SetC(b_1165, "fired", ((V)(0D)), ref _ic1166[160]);
SetC(b_1165, "fire", ((V)(((fire_105 > 0D) ? 1D : 0D))), ref _ic1166[161]);
SetC(b_1165, "missed", ((V)(0D)), ref _ic1166[162]);
PushC(balls_101, ref _mc1167[84], b_1165);
lastThrow_112 = Lit(ref _sh[129], _ln[129], GetC(thr_111, "tL", ref _ic1166[163]), GetC(thr_111, "k", ref _ic1166[164]));
thr_111 = V.Null;
nextAt_103 = Add(tNow_109, ((V)(640D)));
return default;
}, 0, "launch", false);
basket_121 = Fn((V _self1168, int _argc1169, V b_1175, V _a1172, V _a1173, V _a1174, V[] _rest1170) => {
MC[] _mc1180 = _mc;
IC[] _ic1179 = _ic;
V sw_1176 = default;
double pts_1177 = 0;
Tup c_1178 = default;
if (_self1168.IsNullish) _self1168 = GlobalV;
made_108++;
if ((++atSpot_127 >= 3D)) {
wantMove_128 = (true ? V.True : V.False);
}
sw_1176 = GetC(GetC(b_1175, "S", ref _ic1179[165]), "swish", ref _ic1179[166]);
streak_104++;
if (((streak_104 >= 3D) && !(NumTruthy(fire_105)))) {
fire_105 = 1D;
Invoke(ctx_37, "toast", ((V)("On fire!")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.34))), ((V)("#ffb03a")), (true ? V.True : V.False));
InvokeC(SFX_21, "win", ref _mc1180[85]);
}
pts_1177 = ((Truthy(sw_1176) ? 3D : 2D) * (NumTruthy(fire_105) ? 2D : 1D));
c_1178 = CallT(P_57, V.Undef, hx_90, ((V)(RY_47)), ((V)(RZ_48)));
Invoke(ctx_37, "add", ((V)(pts_1177)), c_1178.Get(0), ((V)((ToNum(c_1178.Get(1)) - 30D))), ((V)(JsStrBuf.Begin().S((Truthy(sw_1176) ? "Swish! +" : "+")).N(pts_1177).End())), ((V)((Truthy(sw_1176) ? "#8fe0ff" : "#ffffff"))));
Invoke(ctx_37, "burst", c_1178.Get(0), Add(c_1178.Get(1), ((V)(8D))), ((V)("confetti")), ((V)(14D)), Lit(ref _sh[130], _ln[130], ((V)(120D)), ((V)(0.9))));
netSw_91 = 1D;
netAt_92 = tNow_109;
cheerT_106 = tNow_109;
InvokeC(SFX_21, "swish", ref _mc1180[86]);
Call(GV("setTimeout", ref _ic1179[169]), V.Undef, GetC(SFX_21, "score", ref _ic1179[168]), ((V)(80D)));
if (Truthy((GetC(ctx_37, "addTime", ref _ic1179[170]) is var _t1181 && !Truthy(_t1181) ? _t1181 : GetC(ctx_37, "playing", ref _ic1179[171])))) {
InvokeC(ctx_37, "addTime", ref _mc1180[87], ((V)(10D)));
InvokeC(ctx_37, "toast", ref _mc1180[88], ((V)("+10s")), ((V)((ToNum(W_40) - 64D))), ((V)(78D)), ((V)("#9dffb0")));
}
return default;
}, 1, "basket", false);
missed_122 = Fn((V _self1182, int _argc1183, V _a1185, V _a1186, V _a1187, V _a1188, V[] _rest1184) => {
MC[] _mc1189 = _mc;
if (_self1182.IsNullish) _self1182 = GlobalV;
missT_107 = tNow_109;
if (NumTruthy(streak_104)) {
streak_104 = 0D;
if (NumTruthy(fire_105)) {
fire_105 = 0D;
InvokeC(ctx_37, "toast", ref _mc1189[89], ((V)("Fire out")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.34))), ((V)("#ffffff")));
}
}
return default;
}, 0, "missed", false);
schedule_123 = Fn((V _self1190, int _argc1191, V _a1193, V _a1194, V _a1195, V _a1196, V[] _rest1192) => {
MC[] _mc1207 = _mc;
IC[] _ic1208 = _ic;
V busyTo_1197 = default;
if (_self1190.IsNullish) _self1190 = GlobalV;
busyTo_1197 = Add(InvokeSpread(GV("Math", ref _ic1208[174]), "max", new ArrBuilder().Add(tNow_109).Spread(InvokeC(balls_101, "map", ref _mc1207[90], Fn((V _arrowThis1205, int _argc1198, V b_1204, V _a1201, V _a1202, V _a1203, V[] _rest1199) => {
IC[] _ic1206 = _ic;
return Add(GetC(b_1204, "tl", ref _ic1206[172]), ((V)(2400D)));
}, 1, "", true))).Add((Truthy(thr_111) ? Add(GetC(thr_111, "tL", ref _ic1208[173]), ((V)(2400D))) : ((V)(0D)))).Add((Truthy(aim_110) ? Add(Add(tNow_109, ((V)(THROW_61))), ((V)(2400D))) : ((V)(0D)))).V), ((V)(300D)));
if (((GeN(GetC(ctx_37, "score", ref _ic1208[175]), 20D) && SEqN(GetC(M_78, "t1", ref _ic1208[176]), double.PositiveInfinity)) && !(Truthy(GetC(api_136, "_still", ref _ic1208[177]))))) {
SetC(M_78, "t1", busyTo_1197, ref _ic1208[178]);
Call(GV("setTimeout", ref _ic1208[183]), V.Undef, Fn((V _arrowThis1224, int _argc1218, V _a1220, V _a1221, V _a1222, V _a1223, V[] _rest1219) => {
MC[] _mc1226 = _mc;
IC[] _ic1225 = _ic;
if (Truthy(GetC(ctx_37, "playing", ref _ic1225[181]))) {
InvokeC(ctx_37, "toast", ref _mc1226[92], ((V)("The hoop moves! Aim for the ring")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.34))), ((V)("#ffe36e")));
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(M_78, "t1", ref _ic1208[182])) - ToNum(tNow_109))))));
}
if (((GeN(GetC(ctx_37, "score", ref _ic1208[184]), 50D) && LtN(GetC(M_78, "t1", ref _ic1208[185]), double.PositiveInfinity)) && SEqN(GetC(M_78, "t2", ref _ic1208[186]), double.PositiveInfinity))) {
SetC(M_78, "t2", ((V)(Max(ToNum(busyTo_1197), ToNum(Add(GetC(M_78, "t1", ref _ic1208[187]), ((V)(1500D))))))), ref _ic1208[188]);
}
return default;
}, 0, "schedule", false);
redraw_130 = Fn((V _self1227, int _argc1228, V lo_1234, V _a1231, V _a1232, V _a1233, V[] _rest1229) => {
IC[] _ic1235 = _ic;
if (_self1227.IsNullish) _self1227 = GlobalV;
SetC(court_80, "innerHTML", ((V)("")), ref _ic1235[189]);
Call(drawCourt_81, V.Undef, court_80, lo_1234);
return default;
}, 1, "redraw", false);
startMove_131 = Fn((V _self1236, int _argc1237, V t_1243, V _a1240, V _a1241, V _a1242, V[] _rest1238) => {
MC[] _mc1261 = _mc;
IC[] _ic1262 = _ic;
double to_1244 = 0;
V a1_1245 = default;
V d1_1246 = default;
if (_self1236.IsNullish) _self1236 = GlobalV;
to_1244 = ((spot_126 + 1D) % ToNum(GetLen(SPOTS_124)));
{ V _t1247 = GetIdx(SPOTS_124, to_1244);
{ V _t1248 = ListOf(_t1247);
{ V _t1249 = GetIdx(_t1248, 0D);
a1_1245 = _t1249; }
{ V _t1250 = GetIdx(_t1248, 1D);
d1_1246 = _t1250; }
} }
InvokeC(balls_101, "forEach", ref _mc1261[95], Fn((V _arrowThis1258, int _argc1251, V b_1257, V _a1254, V _a1255, V _a1256, V[] _rest1252) => {
MC[] _mc1260 = _mc;
IC[] _ic1259 = _ic;
InvokeC(GetC(b_1257, "g", ref _ic1259[190]), "remove", ref _mc1260[93]);
InvokeC(GetC(b_1257, "sh", ref _ic1259[191]), "remove", ref _mc1260[94]);
return default;
}, 1, "", true));
balls_101 = Arr();
mv_129 = Lit(ref _sh[131], _ln[131], t_1243, GetC(V_54, "a", ref _ic1262[192]), GetC(V_54, "d", ref _ic1262[193]), a1_1245, d1_1246, ((V)(Sign((ToNum(a1_1245) - ToNum(GetC(V_54, "a", ref _ic1262[194])))))), ((V)(H1263(ToNum(GetC(V_54, "a", ref _ic1262[195])), ToNum(a1_1245)))), ((V)(0D)));
spot_126 = to_1244;
atSpot_127 = 0D;
wantMove_128 = (false ? V.True : V.False);
InvokeC(GetC(court_80, "classList", ref _ic1262[196]), "add", ref _mc1261[96], ((V)("yg-cam")));
if (Truthy((GetC(ctx_37, "addTime", ref _ic1262[197]) is var _t1266 && !Truthy(_t1266) ? _t1266 : GetC(ctx_37, "playing", ref _ic1262[198])))) {
InvokeC(ctx_37, "addTime", ref _mc1261[97], ((V)((ToNum(GetC(mv_129, "ms", ref _ic1262[199])) / 1000D))));
}
InvokeC(ctx_37, "toast", ref _mc1261[98], ((V)("New spot!")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.6))), ((V)("#ffe36e")));
return default;
}, 1, "startMove", false);
stepMove_132 = Fn((V _self1267, int _argc1268, V t_1274, V _a1271, V _a1272, V _a1273, V[] _rest1269) => {
MC[] _mc1278 = _mc;
IC[] _ic1277 = _ic;
V u_1275 = default;
V e_1276 = default;
if (_self1267.IsNullish) _self1267 = GlobalV;
if (!(Truthy(mv_129))) {
return default;
}
u_1275 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1274) - ToNum(GetC(mv_129, "t0", ref _ic1277[200]))) / ToNum(GetC(mv_129, "ms", ref _ic1277[201]))))), ((V)(0D)), ((V)(1D)));
e_1276 = Call(SM_65, V.Undef, u_1275);
Call(setView_73, V.Undef, Call(lerp_19, V.Undef, GetC(mv_129, "a0", ref _ic1277[202]), GetC(mv_129, "a1", ref _ic1277[203]), e_1276), Call(lerp_19, V.Undef, GetC(mv_129, "d0", ref _ic1277[204]), GetC(mv_129, "d1", ref _ic1277[205]), e_1276));
lastHx_93 = V.Null;
if (GeN(u_1275, 1D)) {
mv_129 = V.Null;
InvokeC(GetC(court_80, "classList", ref _ic1277[206]), "remove", ref _mc1278[99], ((V)("yg-cam")));
Call(redraw_130, V.Undef, (false ? V.True : V.False));
} else {
Call(redraw_130, V.Undef, (!(!(Truthy(GetC(YG_16, "camLite", ref _ic1277[207])))) ? V.True : V.False));
}
return default;
}, 1, "stepMove", false);
goSpot_133 = Fn((V _self1279, int _argc1280, V i_1286, V _a1283, V _a1284, V _a1285, V[] _rest1281) => {
MC[] _mc1290 = _mc;
IC[] _ic1289 = _ic;
V a_1287 = default;
V d_1288 = default;
if (_self1279.IsNullish) _self1279 = GlobalV;
if (Truthy(mv_129)) {
mv_129 = V.Null;
InvokeC(GetC(court_80, "classList", ref _ic1289[208]), "remove", ref _mc1290[100], ((V)("yg-cam")));
}
spot_126 = (ToNum(i_1286) % ToNum(GetLen(SPOTS_124)));
atSpot_127 = 0D;
wantMove_128 = (false ? V.True : V.False);
{ V _t1291 = GetIdx(SPOTS_124, spot_126);
{ V _t1292 = ListOf(_t1291);
{ V _t1293 = GetIdx(_t1292, 0D);
a_1287 = _t1293; }
{ V _t1294 = GetIdx(_t1292, 1D);
d_1288 = _t1294; }
} }
if (Truthy((((SEq(a_1287, GetC(V_54, "a", ref _ic1289[209])) && SEq(d_1288, GetC(V_54, "d", ref _ic1289[210]))) ? V.True : V.False) is var _t1295 && !Truthy(_t1295) ? _t1295 : GetC(court_80, "firstChild", ref _ic1289[211])))) {
return default;
}
Call(setView_73, V.Undef, a_1287, d_1288);
lastHx_93 = V.Null;
Call(redraw_130, V.Undef, (false ? V.True : V.False));
return default;
}, 1, "goSpot", false);
poseMe_134 = Fn((V _self1296, int _argc1297, V t_1303, V _a1300, V _a1301, V _a1302, V[] _rest1298) => {
MC[] _mc1327 = _mc;
IC[] _ic1311 = _ic;
V E_1304 = default;
double tc_1305 = 0;
double tm_1306 = 0;
double yw_1307 = 0;
if (_self1296.IsNullish) _self1296 = GlobalV;
E_1304 = Lit(ref _sh[132], _ln[132], ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
if (Truthy(thr_111)) {
V u_1308 = default;
V k_1309 = default;
V w_1310 = default;
u_1308 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1303) - ToNum(GetC(thr_111, "t0", ref _ic1311[212]))) / Max(1D, (ToNum(GetC(thr_111, "tL", ref _ic1311[213])) - ToNum(GetC(thr_111, "t0", ref _ic1311[214]))))))), ((V)(0D)), ((V)(1D)));
k_1309 = GetC(thr_111, "k", ref _ic1311[215]);
w_1310 = Lit(ref _sh[133], _ln[133], ((V)((128D - (34D * ToNum(k_1309))))), ((V)((128D - (34D * ToNum(k_1309))))), ((V)(((-1.6) * ToNum(k_1309)))), ((V)((0.12 * ToNum(k_1309)))));
E_1304 = Lit(ref _sh[134], _ln[134], Call(lerp_19, V.Undef, GetC(w_1310, "armL", ref _ic1311[216]), ((V)(172D)), ((V)(H1312(ToNum(u_1308))))), Call(lerp_19, V.Undef, GetC(w_1310, "armR", ref _ic1311[217]), ((V)(172D)), ((V)(H1312(ToNum(u_1308))))), Call(lerp_19, V.Undef, GetC(w_1310, "lift", ref _ic1311[218]), ((V)(7D)), ((V)(H1312(ToNum(u_1308))))), Call(lerp_19, V.Undef, GetC(w_1310, "sq", ref _ic1311[219]), ((V)((-0.1))), ((V)(H1312(ToNum(u_1308))))), ((V)(((ToNum(GetC(thr_111, "a", ref _ic1311[220])) * 6D) * (1D - ToNum(u_1308))))), ((V)(0D)));
} else {
if (Truthy((lastThrow_112 is var _t1314 && !Truthy(_t1314) ? _t1314 : (((ToNum(t_1303) - ToNum(GetC(lastThrow_112, "tL", ref _ic1311[221]))) < 900D) ? V.True : V.False)))) {
double tt_1315 = 0;
double up_1316 = 0;
tt_1315 = (ToNum(t_1303) - ToNum(GetC(lastThrow_112, "tL", ref _ic1311[222])));
up_1316 = ((tt_1315 < 360D) ? 1D : (1D - ToNum(Call(SM_65, V.Undef, ((V)(((tt_1315 - 360D) / 360D)))))));
SetC(E_1304, "armL", SetC(E_1304, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(172D)), ((V)(up_1316))), ref _ic1311[223]), ref _ic1311[224]);
SetC(E_1304, "lift", ((V)(((tt_1315 < 380D) ? ((7D + (FdLibm.Sin((Min(1D, (tt_1315 / 380D)) * System.Math.PI)) * 5D)) - (7D * ToNum(Call(SM_65, V.Undef, ((V)((tt_1315 / 380D))))))) : 0D))), ref _ic1311[225]);
SetC(E_1304, "sq", ((V)(((tt_1315 < 380D) ? ((-0.1) * (1D - (tt_1315 / 380D))) : (0.08 * FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)(((tt_1315 - 380D) / 260D))), ((V)(0D)), ((V)(1D)))) * System.Math.PI)))))), ref _ic1311[226]);
}
}
if (Truthy((held_102 is var _t1317 && !Truthy(_t1317) ? _t1317 : (!(Truthy(thr_111)) ? V.True : V.False)))) {
V k_1318 = default;
V kk_1319 = default;
V born_1320 = default;
k_1318 = (Truthy((aim_110 is var _t1321 && !Truthy(_t1321) ? _t1321 : GetC(aim_110, "p", ref _ic1311[229]))) ? GetC(GetC(aim_110, "p", ref _ic1311[227]), "k", ref _ic1311[228]) : ((V)(0D)));
kk_1319 = SetC(held_102, "kk", Call(lerp_19, V.Undef, (GetC(held_102, "kk", ref _ic1311[230]) is var _t1322 && Truthy(_t1322) ? _t1322 : ((V)(0D))), k_1318, ((V)(0.35))), ref _ic1311[231]);
born_1320 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1303) - ToNum(GetC(held_102, "born", ref _ic1311[232]))) / 260D))), ((V)(0D)), ((V)(1D)));
SetC(E_1304, "armL", Call(lerp_19, V.Undef, GetC(E_1304, "armL", ref _ic1311[233]), ((V)((128D - (34D * ToNum(kk_1319))))), born_1320), ref _ic1311[234]);
SetC(E_1304, "armR", Call(lerp_19, V.Undef, GetC(E_1304, "armR", ref _ic1311[235]), ((V)((128D - (34D * ToNum(kk_1319))))), born_1320), ref _ic1311[236]);
OpSetC(E_1304, "sq", 0, ((V)((0.12 * ToNum(kk_1319)))), ref _ic1311[237]);
OpSetC(E_1304, "lift", 0, ((V)(((-1.6) * ToNum(kk_1319)))), ref _ic1311[238]);
OpSetC(E_1304, "tilt", 0, ((V)((Truthy((aim_110 is var _t1323 && !Truthy(_t1323) ? _t1323 : GetC(aim_110, "p", ref _ic1311[241]))) ? ((ToNum(GetC(GetC(aim_110, "p", ref _ic1311[239]), "a", ref _ic1311[240])) * 6D) * ToNum(kk_1319)) : 0D))), ref _ic1311[242]);
}
tc_1305 = (ToNum(t_1303) - ToNum(cheerT_106));
if ((tc_1305 < 700D)) {
double u_1324 = 0;
double s_1325 = 0;
u_1324 = (tc_1305 / 700D);
s_1325 = FdLibm.Sin((u_1324 * System.Math.PI));
OpSetC(E_1304, "lift", 0, ((V)((s_1325 * 9D))), ref _ic1311[243]);
SetC(E_1304, "armL", Call(lerp_19, V.Undef, GetC(E_1304, "armL", ref _ic1311[244]), ((V)((150D + (20D * FdLibm.Sin((tc_1305 / 60D)))))), ((V)(s_1325))), ref _ic1311[245]);
SetC(E_1304, "armR", Call(lerp_19, V.Undef, GetC(E_1304, "armR", ref _ic1311[246]), ((V)((150D - (20D * FdLibm.Sin((tc_1305 / 60D)))))), ((V)(s_1325))), ref _ic1311[247]);
SetC(E_1304, "smile", ((V)(s_1325)), ref _ic1311[248]);
}
tm_1306 = (ToNum(t_1303) - ToNum(missT_107));
if (((tm_1306 < 600D) && (tc_1305 > 700D))) {
double s_1326 = 0;
s_1326 = FdLibm.Sin(((tm_1306 / 600D) * System.Math.PI));
OpSetC(E_1304, "sq", 0, ((V)((0.05 * s_1326))), ref _ic1311[249]);
OpSetC(E_1304, "armL", 1, ((V)((14D * s_1326))), ref _ic1311[250]);
OpSetC(E_1304, "armR", 1, ((V)((14D * s_1326))), ref _ic1311[251]);
}
InvokeC(me_98, "pose", ref _mc1327[101], E_1304);
yw_1307 = (((180D - ((ToNum(Add(PH0_71, GetC(V_54, "a", ref _ic1311[252]))) * 57.3) * 0.8)) + (FdLibm.Sin((ToNum(t_1303) / 900D)) * 4D)) + (ToNum(GetC(E_1304, "tilt", ref _ic1311[253])) * 0.6));
if (Truthy(mv_129)) {
V u_1328 = default;
double w_1329 = 0;
u_1328 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1303) - ToNum(GetC(mv_129, "t0", ref _ic1311[254]))) / ToNum(GetC(mv_129, "ms", ref _ic1311[255]))))), ((V)(0D)), ((V)(1D)));
w_1329 = FdLibm.Sin((System.Math.PI * ToNum(u_1328)));
yw_1307 = (yw_1307 - ((ToNum(GetC(mv_129, "dir", ref _ic1311[256])) * 72D) * w_1329));
InvokeC(me_98, "walk", ref _mc1327[102], ((V)((ToNum(t_1303) - ToNum((GetC(mv_129, "lt", ref _ic1311[257]) is var _t1330 && Truthy(_t1330) ? _t1330 : t_1303))))), ((V)((0.4 + (0.6 * w_1329)))), ((V)(0D)));
SetC(mv_129, "lt", t_1303, ref _ic1311[258]);
}
InvokeC(me_98, "yaw", ref _mc1327[103], ((V)(yw_1307)));
return default;
}, 1, "poseMe", false);
pawsAt_135 = FnTup((V _self1331, int _argc1332, V _a1334, V _a1335, V _a1336, V _a1337, V[] _rest1333) => {
IC[] _ic1347 = _ic;
V I_1338 = default;
V L_1339 = default;
V R_1340 = default;
V sz_1341 = default;
double sx_1342 = 0;
double sy_1343 = 0;
V zc_1344 = default;
Tup p0_1345 = default;
Tup w_1346 = default;
if (_self1331.IsNullish) _self1331 = GlobalV;
I_1338 = GetC(me_98, "I", ref _ic1347[259]);
L_1339 = ((I_1338 is var _t1348 && !Truthy(_t1348) ? _t1348 : GetC(I_1338, "W", ref _ic1347[260])) is var _t1349 && !Truthy(_t1349) ? _t1349 : GetC(GetC(I_1338, "W", ref _ic1347[261]), "pawL", ref _ic1347[262]));
R_1340 = ((I_1338 is var _t1350 && !Truthy(_t1350) ? _t1350 : GetC(I_1338, "W", ref _ic1347[263])) is var _t1351 && !Truthy(_t1351) ? _t1351 : GetC(GetC(I_1338, "W", ref _ic1347[264]), "pawR", ref _ic1347[265]));
if (((!(Truthy(L_1339)) || !(Truthy(R_1340))) || !(IsFiniteV(Add(Add(Add(GetI(L_1339, 0), GetI(L_1339, 1)), GetI(R_1340, 0)), GetI(R_1340, 1)))))) {
return Tup.Of(V.Null);
}
sz_1341 = GetC(me_98, "size", ref _ic1347[266]);
sx_1342 = ((ToNum(GetC(me_98, "x", ref _ic1347[267])) - (ToNum(sz_1341) / 2D)) + ((ToNum(Add(GetI(L_1339, 0), GetI(R_1340, 0))) / 200D) * ToNum(sz_1341)));
sy_1343 = ((ToNum(GetC(me_98, "y", ref _ic1347[268])) - (ToNum(sz_1341) * 0.93)) + ((ToNum(Add(GetI(L_1339, 1), GetI(R_1340, 1))) / 200D) * ToNum(sz_1341)));
zc_1344 = CallT(toC_55, V.Undef, GetI(HOLD_68, 0), GetI(HOLD_68, 2)).Get(1);
p0_1345 = CallT(P0_42, V.Undef, ((V)(0D)), ((V)(0D)), zc_1344);
w_1346 = CallT(fromC_56, V.Undef, ((V)(((sx_1342 - ToNum(p0_1345.Get(0))) / ToNum(p0_1345.Get(2))))), zc_1344);
return new Tup(w_1346.Get(0), ((V)((((ToNum(p0_1345.Get(1)) - sy_1343) / ToNum(p0_1345.Get(2))) + (BR_44 * 0.3)))), w_1346.Get(1));
return default;
}, 0, "pawsAt", false);
{ V _t1352 = ctx_37;
if (_t1352.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1352));
{ V _t1353 = Get(_t1352, "bg");
bg_38 = _t1353; }
{ V _t1354 = Get(_t1352, "fg");
fg_39 = _t1354; }
{ V _t1355 = Get(_t1352, "W");
W_40 = _t1355; }
{ V _t1356 = Get(_t1352, "H");
H_41 = _t1356; } }
P0_42 = InvokeC(YG_16, "cam", ref _mc1357[104], ((V)(2.4)), ((V)(1.9)), ((V)(166D)), ((V)(112D)));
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
V_54 = Lit(ref _sh[135], _ln[135], ((V)(0D)), ((V)(D0_53)), ((V)(1D)), ((V)(0D)));
toC_55 = FnTup((V _arrowThis1366, int _argc1358, V x_1364, V z_1365, V _a1362, V _a1363, V[] _rest1359) => {
IC[] _ic1368 = _ic;
double dz_1367 = 0;
dz_1367 = (ToNum(z_1365) - RZ_48);
return new Tup(((V)(((ToNum(x_1364) * ToNum(GetC(V_54, "c", ref _ic1368[269]))) + (dz_1367 * ToNum(GetC(V_54, "s", ref _ic1368[270])))))), ((V)((((ToNum(Add(((V)(RZ_48)), GetC(V_54, "d", ref _ic1368[271]))) - D0_53) - (ToNum(x_1364) * ToNum(GetC(V_54, "s", ref _ic1368[272])))) + (dz_1367 * ToNum(GetC(V_54, "c", ref _ic1368[273])))))));
return default;
}, 2, "", true);
fromC_56 = FnTup((V _arrowThis1377, int _argc1369, V x_1375, V z_1376, V _a1373, V _a1374, V[] _rest1370) => {
IC[] _ic1379 = _ic;
double zr_1378 = 0;
zr_1378 = (((ToNum(z_1376) - RZ_48) - ToNum(GetC(V_54, "d", ref _ic1379[274]))) + D0_53);
return new Tup(((V)(((ToNum(x_1375) * ToNum(GetC(V_54, "c", ref _ic1379[275]))) - (zr_1378 * ToNum(GetC(V_54, "s", ref _ic1379[276])))))), ((V)(((RZ_48 + (ToNum(x_1375) * ToNum(GetC(V_54, "s", ref _ic1379[277])))) + (zr_1378 * ToNum(GetC(V_54, "c", ref _ic1379[278])))))));
return default;
}, 2, "", true);
P_57 = Fn((V _arrowThis1389, int _argc1380, V x_1386, V y_1387, V z_1388, V _a1385, V[] _rest1381) => {
Tup c_1390 = default;
c_1390 = CallT(toC_55, V.Undef, x_1386, z_1388);
return Call(P0_42, V.Undef, c_1390.Get(0), y_1387, c_1390.Get(1));
return default;
}, 3, "", true);
FZ_58 = 0.95;
PX_59 = 0D;
TH_60 = ((62D * System.Math.PI) / 180D);
THROW_61 = 120D;
PULL_62 = 95D;
DT_63 = (1D / 240D);
LIFE_64 = 3.2;
SM_65 = GetC(YG_16, "SM", ref _ic1391[279]);
eo_66 = Fn((V _arrowThis1398, int _argc1392, V u_1313, V _a1395, V _a1396, V _a1397, V[] _rest1393) => {
return ((V)((1D - ((1D - ToNum(u_1313)) * (1D - ToNum(u_1313))))));
}, 1, "", true);
ei_67 = Fn((V _arrowThis1406, int _argc1399, V u_1405, V _a1402, V _a1403, V _a1404, V[] _rest1400) => {
return ((V)((ToNum(u_1405) * ToNum(u_1405))));
}, 1, "", true);
HOLD_68 = V.Undef;
REL_69 = V.Undef;
L0_70 = V.Undef;
PH0_71 = V.Undef;
vMid_72 = V.Undef;
Call(setView_73, V.Undef, ((V)(0D)), ((V)(D0_53)));
vOf_74 = Fn((V _arrowThis1414, int _argc1407, V k_1413, V _a1410, V _a1411, V _a1412, V[] _rest1408) => {
return ((V)((ToNum(vMid_72) * (0.94 + (0.12 * ToNum(k_1413))))));
}, 1, "", true);
AMP_75 = 0.75;
W1_76 = 0.9;
W2_77 = 1.35;
M_78 = Lit(ref _sh[136], _ln[136], ((V)(double.PositiveInfinity)), ((V)(double.PositiveInfinity)));
hxAt_79 = Fn((V _arrowThis1422, int _argc1415, V t_1421, V _a1418, V _a1419, V _a1420, V[] _rest1416) => {
IC[] _ic1425 = _ic;
double a_1423 = 0;
double ph_1424 = 0;
if (Truthy((GetC(api_136, "_still", ref _ic1425[280]) is var _t1426 && Truthy(_t1426) ? _t1426 : (Le(t_1421, GetC(M_78, "t1", ref _ic1425[281])) ? V.True : V.False)))) {
return ((V)(0D));
}
a_1423 = (AMP_75 * Min(1D, ((ToNum(t_1421) - ToNum(GetC(M_78, "t1", ref _ic1425[282]))) / 1500D)));
ph_1424 = (Le(t_1421, GetC(M_78, "t2", ref _ic1425[287])) ? (((ToNum(t_1421) - ToNum(GetC(M_78, "t1", ref _ic1425[283]))) / 1000D) * W1_76) : ((((ToNum(GetC(M_78, "t2", ref _ic1425[284])) - ToNum(GetC(M_78, "t1", ref _ic1425[285]))) / 1000D) * W1_76) + (((ToNum(t_1421) - ToNum(GetC(M_78, "t2", ref _ic1425[286]))) / 1000D) * W2_77)));
return ((V)((FdLibm.Sin(ph_1424) * a_1423)));
return default;
}, 1, "", true);
court_80 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[137], _ln[137], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_40).S(" ").V(H_41).End())), ((V)("yg-layer")), ((V)("none")), ((V)("overflow:visible"))));
InvokeC(GetC(bg_38, "parentNode", ref _ic1391[288]), "insertBefore", ref _mc1357[105], court_80, bg_38);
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
V d_1427 = default;
d_1427 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_38);
SetC(d_1427, "innerHTML", ((V)(string.Concat("<linearGradient id=\"hcPole\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#2c2c36\"/><stop offset=\"0.45\" stop-color=\"#6a6a7a\"/><stop offset=\"1\" stop-color=\"#2c2c36\"/></linearGradient>", "<linearGradient id=\"hcPad\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#1f4fa8\"/><stop offset=\"0.45\" stop-color=\"#3f7fe0\"/><stop offset=\"1\" stop-color=\"#1f4fa8\"/></linearGradient>", "<linearGradient id=\"hcBoard\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.92\"/><stop offset=\"1\" stop-color=\"#d9ecf8\" stop-opacity=\"0.92\"/></linearGradient>"))), ref _ic1391[289]);
}
hx_90 = ((V)(0D));
netSw_91 = 0D;
netAt_92 = ((V)((-9D)));
lastHx_93 = V.Null;
posAt_97 = FnTup((V _arrowThis1436, int _argc1428, V S1_1434, V t_1435, V _a1432, V _a1433, V[] _rest1429) => {
IC[] _ic1442 = _ic;
V f_1437 = default;
double i_1438 = 0;
double u_1439 = 0;
V A_1440 = default;
V B_1441 = default;
f_1437 = Call(cl_18, V.Undef, ((V)((ToNum(t_1435) / DT_63))), ((V)(0D)), ((V)((ToNum(GetLen(GetC(S1_1434, "pos", ref _ic1442[290]))) - 1.001))));
i_1438 = System.Math.Floor(ToNum(f_1437));
u_1439 = (ToNum(f_1437) - i_1438);
A_1440 = GetIdx(GetC(S1_1434, "pos", ref _ic1442[291]), i_1438);
B_1441 = GetIdx(GetC(S1_1434, "pos", ref _ic1442[292]), (i_1438 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetI(A_1440, 0), GetI(B_1441, 0), ((V)(u_1439))), Call(lerp_19, V.Undef, GetI(A_1440, 1), GetI(B_1441, 1), ((V)(u_1439))), Call(lerp_19, V.Undef, GetI(A_1440, 2), GetI(B_1441, 2), ((V)(u_1439))));
return default;
}, 2, "", true);
me_98 = InvokeC(ctx_37, "creature", ref _mc1357[106], GetC(ctx_37, "playerKey", ref _ic1391[293]), Lit(ref _sh[138], _ln[138], ((V)(180D))));
f0_99 = CallT(P_57, V.Undef, ((V)(PX_59)), ((V)(0D)), ((V)((0.25 + FZ_58))));
InvokeC(me_98, "set", ref _mc1357[107], f0_99.Get(0), f0_99.Get(1), ((V)((1.12 * ToNum(f0_99.Get(2))))));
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
SPOTS_124 = InvokeC(Arr(Arr(((V)(0D)), ((V)(D0_53))), Arr(((V)(32D)), ((V)(D0_53))), Arr(((V)(52D)), ((V)((D0_53 - 0.1)))), Arr(((V)(0D)), ((V)((D0_53 + 0.8)))), Arr(((V)((-52D))), ((V)((D0_53 - 0.1)))), Arr(((V)((-32D))), ((V)(D0_53)))), "map", ref _mc1357[108], FnTup((V _arrowThis1454, int _argc1443, V _a1445, V _a1446, V _a1447, V _a1448, V[] _rest1444) => {
V a_1451 = default;
V d_1453 = default;
{ V _t1449 = ListOf(_a1445);
{ V _t1450 = GetIdx(_t1449, 0D);
a_1451 = _t1450; }
{ V _t1452 = GetIdx(_t1449, 1D);
d_1453 = _t1452; }
}
return new Tup(((V)(((ToNum(a_1451) * System.Math.PI) / 180D))), d_1453);
}, 1, "", true));
moveMs_125 = Fn((V _arrowThis1461, int _argc1455, V a0_1265, V a1_1264, V _a1459, V _a1460, V[] _rest1456) => {
return ((V)(Round((700D + (((14D * System.Math.Abs((ToNum(a1_1264) - ToNum(a0_1265)))) * 180D) / System.Math.PI)))));
}, 2, "", true);
spot_126 = 0D;
atSpot_127 = 0D;
wantMove_128 = (false ? V.True : V.False);
mv_129 = V.Null;
api_136 = NewObj(20).Put("start", Fn((V _self1462, int _argc1463, V _a1465, V _a1466, V _a1467, V _a1468, V[] _rest1464) => {
MC[] _mc1479 = _mc;
IC[] _ic1480 = _ic;
if (_self1462.IsNullish) _self1462 = GlobalV;
Call(goSpot_133, V.Undef, ((V)(0D)));
if (!(Truthy(held_102))) {
held_102 = Call(mkBall_114, V.Undef);
}
InvokeC(balls_101, "forEach", ref _mc1479[111], Fn((V _arrowThis1476, int _argc1469, V b_1475, V _a1472, V _a1473, V _a1474, V[] _rest1470) => {
MC[] _mc1478 = _mc;
IC[] _ic1477 = _ic;
InvokeC(GetC(b_1475, "g", ref _ic1477[294]), "remove", ref _mc1478[109]);
InvokeC(GetC(b_1475, "sh", ref _ic1477[295]), "remove", ref _mc1478[110]);
return default;
}, 1, "", true));
balls_101 = Arr();
streak_104 = 0D;
fire_105 = 0D;
made_108 = 0D;
SetC(M_78, "t1", SetC(M_78, "t2", ((V)(double.PositiveInfinity)), ref _ic1480[296]), ref _ic1480[297]);
hx_90 = ((V)(0D));
lastHx_93 = V.Null;
aim_110 = V.Null;
thr_111 = V.Null;
Call(drawPath_118, V.Undef, V.Null);
return default;
}, 0, "start", false)).Put("down", Fn((V _self1481, int _argc1482, V p_1488, V _a1485, V _a1486, V _a1487, V[] _rest1483) => {
IC[] _ic1489 = _ic;
if (_self1481.IsNullish) _self1481 = GlobalV;
if (Truthy(mv_129)) {
return default;
}
aim_110 = Lit(ref _sh[139], _ln[139], GetC(p_1488, "x", ref _ic1489[298]), GetC(p_1488, "y", ref _ic1489[299]), GetC(p_1488, "x", ref _ic1489[300]), GetC(p_1488, "y", ref _ic1489[301]), V.Null, V.Null);
return default;
}, 1, "down", false)).Put("move", Fn((V _self1490, int _argc1491, V p_1497, V _a1494, V _a1495, V _a1496, V[] _rest1492) => {
IC[] _ic1498 = _ic;
if (_self1490.IsNullish) _self1490 = GlobalV;
if (!(Truthy(aim_110))) {
return default;
}
SetC(aim_110, "x", GetC(p_1497, "x", ref _ic1498[302]), ref _ic1498[303]);
SetC(aim_110, "y", GetC(p_1497, "y", ref _ic1498[304]), ref _ic1498[305]);
return default;
}, 1, "move", false)).Put("up", Fn((V _self1499, int _argc1500, V p_1506, V _a1503, V _a1504, V _a1505, V[] _rest1501) => {
IC[] _ic1509 = _ic;
V pp_1507 = default;
V S0_1508 = default;
if (_self1499.IsNullish) _self1499 = GlobalV;
if (!(Truthy(aim_110))) {
return default;
}
if (Truthy(p_1506)) {
SetC(aim_110, "x", GetC(p_1506, "x", ref _ic1509[306]), ref _ic1509[307]);
SetC(aim_110, "y", GetC(p_1506, "y", ref _ic1509[308]), ref _ic1509[309]);
}
if (Truthy(((!(Truthy(held_102)) ? V.True : V.False) is var _t1510 && Truthy(_t1510) ? _t1510 : thr_111))) {
aim_110 = V.Null;
Call(drawPath_118, V.Undef, V.Null);
return default;
}
pp_1507 = Call(pullOf_116, V.Undef, Lit(ref _sh[140], _ln[140], ((V)((ToNum(GetC(aim_110, "x", ref _ic1509[310])) - ToNum(GetC(aim_110, "x0", ref _ic1509[311]))))), ((V)((ToNum(GetC(aim_110, "y", ref _ic1509[312])) - ToNum(GetC(aim_110, "y0", ref _ic1509[313])))))));
S0_1508 = GetC(aim_110, "S", ref _ic1509[314]);
if (!(Truthy(pp_1507))) {
aim_110 = V.Null;
Call(drawPath_118, V.Undef, V.Null);
return default;
}
Call(release_119, V.Undef, GetC(pp_1507, "k", ref _ic1509[315]), GetC(pp_1507, "a", ref _ic1509[316]), S0_1508);
return default;
}, 1, "up", false)).Put("key", Fn((V _self1511, int _argc1512, V k_1518, V dn_1519, V _a1516, V _a1517, V[] _rest1513) => {
if (_self1511.IsNullish) _self1511 = GlobalV;
if (Truthy((dn_1519 is var _t1520 && !Truthy(_t1520) ? _t1520 : ((SEqS(k_1518, " ") || SEqS(k_1518, "ArrowUp")) ? V.True : V.False)))) {
if (Truthy((held_102 is var _t1521 && !Truthy(_t1521) ? _t1521 : (!(Truthy(thr_111)) ? V.True : V.False)))) {
Call(release_119, V.Undef, ((V)(0.5)), ((V)(0D)));
}
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_aim", Fn((V _arrowThis1530, int _argc1522, V k_1528, V a_1529, V _a1526, V _a1527, V[] _rest1523) => {
aim_110 = Lit(ref _sh[142], _ln[142], ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.45))), ((V)(((ToNum(W_40) / 2D) - (ToNum(a_1529) * 60D)))), ((V)((((ToNum(H_41) * 0.45) + 16D) + (ToNum(k_1528) * PULL_62)))), Lit(ref _sh[141], _ln[141], k_1528, a_1529), V.Null);
return default;
}, 2, "_aim", true)).Put("_shoot", Fn((V _arrowThis1539, int _argc1531, V k_1537, V a_1538, V _a1535, V _a1536, V[] _rest1532) => {
if (Truthy((held_102 is var _t1540 && !Truthy(_t1540) ? _t1540 : (!(Truthy(thr_111)) ? V.True : V.False)))) {
Call(release_119, V.Undef, k_1537, (a_1538.IsNullish ? ((V)(0D)) : a_1538));
}
return default;
}, 2, "_shoot", true)).Put("_sim", Fn((V _arrowThis1550, int _argc1541, V k_1547, V a_1548, V tL_1549, V _a1546, V[] _rest1542) => {
IC[] _ic1552 = _ic;
V S1_1551 = default;
S1_1551 = Call(sim_96, V.Undef, k_1547, a_1548, (tL_1549.IsNullish ? tNow_109 : tL_1549));
return Lit(ref _sh[143], _ln[143], GetC(S1_1551, "scored", ref _ic1552[317]), GetC(S1_1551, "swish", ref _ic1552[318]));
return default;
}, 3, "_sim", true)).Put("_balls", Fn((V _arrowThis1559, int _argc1553, V _a1555, V _a1556, V _a1557, V _a1558, V[] _rest1554) => {
MC[] _mc1569 = _mc;
return InvokeC(balls_101, "map", ref _mc1569[112], FnTup((V _arrowThis1567, int _argc1560, V b_1566, V _a1563, V _a1564, V _a1565, V[] _rest1561) => {
IC[] _ic1568 = _ic;
return new Tup(GetC(GetC(b_1566, "S", ref _ic1568[319]), "scored", ref _ic1568[320]), GetC(b_1566, "fired", ref _ic1568[321]));
}, 1, "", true));
}, 0, "_balls", true)).Put("_M", M_78).Put("_still", (false ? V.True : V.False)).Put("_ready", Fn((V _arrowThis1576, int _argc1570, V _a1572, V _a1573, V _a1574, V _a1575, V[] _rest1571) => {
return (((!(!(Truthy(held_102))) && !(Truthy(thr_111))) && !(Truthy(aim_110))) ? V.True : V.False);
}, 0, "_ready", true)).Put("timeUp", Fn((V _self1577, int _argc1578, V _a1580, V _a1581, V _a1582, V _a1583, V[] _rest1579) => {
MC[] _mc1584 = _mc;
if (_self1577.IsNullish) _self1577 = GlobalV;
aim_110 = V.Null;
Call(drawPath_118, V.Undef, V.Null);
InvokeC(ctx_37, "finish", ref _mc1584[113], Lit(ref _sh[144], _ln[144], ((V)(JsStrBuf.Begin().N(made_108).S(" basket").S(((made_108 == 1D) ? "" : "s")).End()))));
return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1585, int _argc1586, V st_1592, V _a1589, V _a1590, V _a1591, V[] _rest1587) => {
if (_self1585.IsNullish) _self1585 = GlobalV;
if (GeN(st_1592, 2D)) {
cheerT_106 = tNow_109;
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self1593, int _argc1594, V _a1596, V _a1597, V _a1598, V _a1599, V[] _rest1595) => {
MC[] _mc1600 = _mc;
if (_self1593.IsNullish) _self1593 = GlobalV;
InvokeC(court_80, "remove", ref _mc1600[114]);
return default;
}, 0, "destroy", false)).Put("_spot", Fn((V _arrowThis1607, int _argc1601, V _a1603, V _a1604, V _a1605, V _a1606, V[] _rest1602) => {
IC[] _ic1608 = _ic;
return Lit(ref _sh[145], _ln[145], ((V)(spot_126)), ((V)(atSpot_127)), GetC(V_54, "a", ref _ic1608[322]), GetC(V_54, "d", ref _ic1608[323]), (!(!(Truthy(mv_129))) ? V.True : V.False), (Truthy(mv_129) ? GetC(mv_129, "ms", ref _ic1608[324]) : ((V)(0D))));
}, 0, "_spot", true)).Put("_goSpot", Fn((V _arrowThis1616, int _argc1609, V i_1615, V _a1612, V _a1613, V _a1614, V[] _rest1610) => {
return Call(goSpot_133, V.Undef, i_1615);
}, 1, "_goSpot", true)).Put("_walk", Fn((V _arrowThis1623, int _argc1617, V _a1619, V _a1620, V _a1621, V _a1622, V[] _rest1618) => {
if (!(Truthy(mv_129))) {
Call(startMove_131, V.Undef, tNow_109);
Call(stepMove_132, V.Undef, tNow_109);
}
return default;
}, 0, "_walk", true)).Put("_now", Fn((V _arrowThis1630, int _argc1624, V _a1626, V _a1627, V _a1628, V _a1629, V[] _rest1625) => {
return tNow_109;
}, 0, "_now", true)).Put("update", Fn((V _self1631, int _argc1632, V dt_1638, V t_1639, V _a1636, V _a1637, V[] _rest1633) => {
MC[] _mc1654 = _mc;
IC[] _ic1643 = _ic;
if (_self1631.IsNullish) _self1631 = GlobalV;
tNow_109 = t_1639;
hx_90 = Call(hxAt_79, V.Undef, t_1639);
Call(schedule_123, V.Undef);
if (Truthy((((((wantMove_128 is var _t1640 && !Truthy(_t1640) ? _t1640 : (!(Truthy(mv_129)) ? V.True : V.False)) is var _t1641 && !Truthy(_t1641) ? _t1641 : (!(Truthy(thr_111)) ? V.True : V.False)) is var _t1642 && !Truthy(_t1642) ? _t1642 : (!(Truthy(aim_110)) ? V.True : V.False)) is var _t1644 && !Truthy(_t1644) ? _t1644 : GetC(ctx_37, "playing", ref _ic1643[325])) is var _t1655 && !Truthy(_t1655) ? _t1655 : InvokeC(balls_101, "every", ref _mc1654[115], Fn((V _arrowThis1652, int _argc1645, V b_1651, V _a1648, V _a1649, V _a1650, V[] _rest1646) => {
IC[] _ic1653 = _ic;
return (Truthy(GetC(GetC(b_1651, "S", ref _ic1653[330]), "scored", ref _ic1653[331])) ? (Gt(((V)(((ToNum(t_1639) - ToNum(GetC(b_1651, "tl", ref _ic1653[326]))) / 1000D))), Add(GetC(GetC(b_1651, "S", ref _ic1653[327]), "tScore", ref _ic1653[328]), ((V)(0.45)))) ? V.True : V.False) : GetC(b_1651, "missed", ref _ic1653[329]));
}, 1, "", true))))) {
Call(startMove_131, V.Undef, t_1639);
}
Call(stepMove_132, V.Undef, t_1639);
if (Truthy(((((!(Truthy(held_102)) && !(Truthy(thr_111))) && Gt(t_1639, nextAt_103)) ? V.True : V.False) is var _t1656 && !Truthy(_t1656) ? _t1656 : GetC(ctx_37, "playing", ref _ic1643[332])))) {
held_102 = Call(mkBall_114, V.Undef);
SetC(held_102, "pop", ((V)(0D)), ref _ic1643[333]);
}
if (Truthy((held_102 is var _t1657 && !Truthy(_t1657) ? _t1657 : (!GetC(held_102, "pop", ref _ic1643[334]).IsNullish ? V.True : V.False)))) {
SetC(held_102, "pop", ((V)(Min(1D, ((ToNum(t_1639) - ToNum(GetC(held_102, "born", ref _ic1643[335]))) / 220D)))), ref _ic1643[336]);
if (GeN(GetC(held_102, "pop", ref _ic1643[337]), 1D)) {
SetC(held_102, "pop", V.Null, ref _ic1643[338]);
}
}
if (Truthy((((aim_110 is var _t1658 && !Truthy(_t1658) ? _t1658 : held_102) is var _t1659 && !Truthy(_t1659) ? _t1659 : (!(Truthy(thr_111)) ? V.True : V.False)) is var _t1660 && !Truthy(_t1660) ? _t1660 : (!(Truthy(mv_129)) ? V.True : V.False)))) {
V pp_1661 = default;
pp_1661 = Call(pullOf_116, V.Undef, Lit(ref _sh[146], _ln[146], ((V)((ToNum(GetC(aim_110, "x", ref _ic1643[339])) - ToNum(GetC(aim_110, "x0", ref _ic1643[340]))))), ((V)((ToNum(GetC(aim_110, "y", ref _ic1643[341])) - ToNum(GetC(aim_110, "y0", ref _ic1643[342])))))));
SetC(aim_110, "p", pp_1661, ref _ic1643[343]);
if (Truthy(pp_1661)) {
SetC(aim_110, "S", Call(sim_96, V.Undef, GetC(pp_1661, "k", ref _ic1643[344]), GetC(pp_1661, "a", ref _ic1643[345]), Add(t_1639, ((V)(THROW_61)))), ref _ic1643[346]);
Call(drawPath_118, V.Undef, GetC(aim_110, "S", ref _ic1643[347]));
} else {
SetC(aim_110, "S", V.Null, ref _ic1643[348]);
SetC(pathG_87, "innerHTML", ((V)("")), ref _ic1643[349]);
SetC(bandG_89, "innerHTML", ((V)("")), ref _ic1643[350]);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[147], _ln[147], Call(r2_20, V.Undef, GetC(aim_110, "x0", ref _ic1643[351])), Call(r2_20, V.Undef, GetC(aim_110, "y0", ref _ic1643[352])), ((V)(6D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.6))), bandG_89);
}
}
if (Truthy((thr_111 is var _t1662 && !Truthy(_t1662) ? _t1662 : (Ge(t_1639, GetC(thr_111, "tL", ref _ic1643[353])) ? V.True : V.False)))) {
Call(launch_120, V.Undef);
}
if (Truthy(held_102)) {
if (Truthy(thr_111)) {
V u_1663 = default;
double e_1664 = 0;
u_1663 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1639) - ToNum(GetC(thr_111, "t0", ref _ic1643[354]))) / Max(1D, (ToNum(GetC(thr_111, "tL", ref _ic1643[355])) - ToNum(GetC(thr_111, "t0", ref _ic1643[356]))))))), ((V)(0D)), ((V)(1D)));
e_1664 = H1665(ToNum(u_1663));
SetC(held_102, "x", Call(lerp_19, V.Undef, GetI(GetC(thr_111, "from", ref _ic1643[357]), 0), GetI(REL_69, 0), ((V)(e_1664))), ref _ic1643[358]);
SetC(held_102, "y", Call(lerp_19, V.Undef, GetI(GetC(thr_111, "from", ref _ic1643[359]), 1), GetI(REL_69, 1), ((V)(e_1664))), ref _ic1643[360]);
SetC(held_102, "z", Call(lerp_19, V.Undef, GetI(GetC(thr_111, "from", ref _ic1643[361]), 2), GetI(REL_69, 2), ((V)(e_1664))), ref _ic1643[362]);
} else {
V kk_1666 = default;
V pw_1667 = default;
kk_1666 = (GetC(held_102, "kk", ref _ic1643[363]) is var _t1668 && Truthy(_t1668) ? _t1668 : ((V)(0D)));
pw_1667 = Call(pawsAt_135, V.Undef);
if (Truthy(pw_1667)) {
SetC(held_102, "x", GetI(pw_1667, 0), ref _ic1643[364]);
SetC(held_102, "y", GetI(pw_1667, 1), ref _ic1643[365]);
SetC(held_102, "z", GetI(pw_1667, 2), ref _ic1643[366]);
} else {
SetC(held_102, "x", GetI(HOLD_68, 0), ref _ic1643[367]);
SetC(held_102, "y", ((V)(((ToNum(GetI(HOLD_68, 1)) - (0.22 * ToNum(kk_1666))) + ((FdLibm.Sin((ToNum(t_1639) / 400D)) * 0.012) * (1D - ToNum(kk_1666)))))), ref _ic1643[368]);
SetC(held_102, "z", ((V)((ToNum(GetI(HOLD_68, 2)) - (0.05 * ToNum(kk_1666))))), ref _ic1643[369]);
}
SetC(held_102, "fire", ((V)(((fire_105 > 0D) ? 1D : 0D))), ref _ic1643[370]);
}
}
{
foreach (V _k1669 in new JsIter(balls_101)) {
V b_1670 = default;
b_1670 = _k1669;
double tt_1671 = 0;
Tup p_1672 = default;
V behind_1673 = default;
V lay_1674 = default;
tt_1671 = ((ToNum(t_1639) - ToNum(GetC(b_1670, "tl", ref _ic1643[371]))) / 1000D);
p_1672 = CallT(posAt_97, V.Undef, GetC(b_1670, "S", ref _ic1643[372]), ((V)(tt_1671)));
SetC(b_1670, "x", p_1672.Get(0), ref _ic1643[373]);
SetC(b_1670, "y", p_1672.Get(1), ref _ic1643[374]);
SetC(b_1670, "z", p_1672.Get(2), ref _ic1643[375]);
SetC(b_1670, "spin", ((V)((tt_1671 * 9D))), ref _ic1643[376]);
while ((Lt(GetC(b_1670, "fired", ref _ic1643[377]), GetLen(GetC(GetC(b_1670, "S", ref _ic1643[378]), "ev", ref _ic1643[379]))) && LeN(GetI(GetK(GetC(GetC(b_1670, "S", ref _ic1643[380]), "ev", ref _ic1643[381]), GetC(b_1670, "fired", ref _ic1643[382])), 0), tt_1671))) {
V e_1675 = default;
e_1675 = GetI(GetIdx(GetC(GetC(b_1670, "S", ref _ic1643[383]), "ev", ref _ic1643[384]), IncM(b_1670, "fired", 1D, false)), 1);
if (SEqS(e_1675, "rim")) {
if (((ToNum(t_1639) - ToNum(clangAt_113)) > 120D)) {
InvokeC(SFX_21, "clang", ref _mc1654[116]);
clangAt_113 = t_1639;
}
} else {
if ((SEqS(e_1675, "board") || SEqS(e_1675, "ground"))) {
InvokeC(SFX_21, "thud", ref _mc1654[117]);
} else {
if (SEqS(e_1675, "basket")) {
Call(basket_121, V.Undef, b_1670);
}
}
}
}
if (((!(Truthy(GetC(GetC(b_1670, "S", ref _ic1643[385]), "scored", ref _ic1643[386]))) && !(Truthy(GetC(b_1670, "missed", ref _ic1643[387])))) && ((tt_1671 >= 2.2) || (GeN(GetC(GetC(b_1670, "S", ref _ic1643[388]), "tGround", ref _ic1643[389]), 0D) && Ge(((V)(tt_1671)), GetC(GetC(b_1670, "S", ref _ic1643[390]), "tGround", ref _ic1643[391])))))) {
SetC(b_1670, "missed", ((V)(1D)), ref _ic1643[392]);
Call(missed_122, V.Undef);
}
behind_1673 = ((GtN(CallT(toC_55, V.Undef, GetC(b_1670, "x", ref _ic1643[393]), GetC(b_1670, "z", ref _ic1643[394])).Get(1), (ToNum(CallT(toC_55, V.Undef, ((V)(0D)), ((V)(RZ_48))).Get(1)) - 0.3)) && LtN(GetC(b_1670, "y", ref _ic1643[395]), (RY_47 + 0.9))) ? V.True : V.False);
lay_1674 = (Truthy(behind_1673) ? slotB_85 : slotH_88);
if (!SEq(GetC(GetC(b_1670, "g", ref _ic1643[396]), "parentNode", ref _ic1643[397]), lay_1674)) {
InvokeC(lay_1674, "appendChild", ref _mc1654[118], GetC(b_1670, "g", ref _ic1643[398]));
}
if (Truthy(((GetC(b_1670, "fire", ref _ic1643[399]) is var _t1676 && !Truthy(_t1676) ? _t1676 : (LtN(InvokeC(GV("Math", ref _ic1643[400]), "random", ref _mc1654[119]), 0.5) ? V.True : V.False)) is var _t1677 && !Truthy(_t1677) ? _t1677 : ((tt_1671 < 1.2) ? V.True : V.False)))) {
Tup s_1678 = default;
s_1678 = CallT(P_57, V.Undef, GetC(b_1670, "x", ref _ic1643[401]), GetC(b_1670, "y", ref _ic1643[402]), GetC(b_1670, "z", ref _ic1643[403]));
Invoke(ctx_37, "burst", s_1678.Get(0), s_1678.Get(1), ((V)("spark")), ((V)(1D)), Lit(ref _sh[148], _ln[148], ((V)(30D)), ((V)(0.4)), ((V)((-40D))), ((V)("#ffb03a"))));
}
}
}
balls_101 = InvokeC(balls_101, "filter", ref _mc1654[122], Fn((V _arrowThis1686, int _argc1679, V b_1685, V _a1682, V _a1683, V _a1684, V[] _rest1680) => {
MC[] _mc1688 = _mc;
IC[] _ic1687 = _ic;
if ((((ToNum(t_1639) - ToNum(GetC(b_1685, "tl", ref _ic1687[404]))) / 1000D) > LIFE_64)) {
InvokeC(GetC(b_1685, "g", ref _ic1687[405]), "remove", ref _mc1688[120]);
InvokeC(GetC(b_1685, "sh", ref _ic1687[406]), "remove", ref _mc1688[121]);
return (false ? V.True : V.False);
}
return (true ? V.True : V.False);
return default;
}, 1, "", true));
Call(poseMe_134, V.Undef, t_1639);
Call(drawHoop_94, V.Undef, t_1639);
{
foreach (V _k1689 in new JsIter(new ArrBuilder().Add(held_102).Spread(balls_101).V)) {
V b_1690 = default;
b_1690 = _k1689;
if (Truthy(b_1690)) {
Call(drawBall_115, V.Undef, b_1690, t_1639);
}
}
}
return default;
}, 2, "update", false)).V;
Call(drawHoop_94, V.Undef, ((V)(0D)));
held_102 = Call(mkBall_114, V.Undef);
return api_136;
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
