// yg-hoop.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_hoop_js
    {

        // offA (yg-hoop.js:268), called directly
        static double H1201(double a_1202) { return ((FdLibm.Tan(a_1202) * 2.4) * 112D); }
        // eo (yg-hoop.js:41), called directly
        static double H1278(double u_1279) { return (1D - ((1D - u_1279) * (1D - u_1279))); }
        // ei (yg-hoop.js:41), called directly
        static double H1640(double u_1371) { return (u_1371 * u_1371); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(425);
_mc = NewMC(120);
_sh = new Shape[149];
_ln = new string[][] {
new string[] { "a", "d", "c", "s" },
new string[] { "d" },
new string[] { "d", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "transform", "opacity" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d" },
new string[] { "fill", "opacity" },
new string[] { "d", "fill", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width", "opacity" },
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
new string[] { "stroke", "stroke-width", "opacity" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width", "opacity" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width", "opacity" },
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
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "d", "stroke", "stroke-width", "opacity" },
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
new string[] { "t0", "a0", "d0", "a1", "d1", "dir", "old", "lt" },
new string[] { "viewBox", "class", "preserveAspectRatio", "style" },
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
new string[] { "spot", "atSpot", "a", "d", "moving" },
new string[] { "x", "y" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "v", "life", "g", "col" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc1666 = _mc;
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
InvokeC(YG_16, "add", ref _mc1666[119], NewObj(12).Put("id", ((V)("hoop"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hoop Shot"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff9a4a"))).Put("icon", ICON_22).Put("dur", ((V)(45D))).Put("stars", Arr(((V)(30D)), ((V)(60D)), ((V)(100D)))).Put("coinK", ((V)(0.35))).Put("hint", ((V)("Pull back to aim \u00b7 green = it goes in \u00b7 let go to throw"))).Put("how", Arr(((V)("Pull back from anywhere, like a slingshot. Farther = harder; to the side = aim the other way.")), ((V)("GREEN path = it goes in, RED = it misses. Let go to throw!")), ((V)("Swish 3, rim or bank 2. Every basket adds 10 seconds! Three in a row = on fire.")), ((V)("Every 3 baskets you move to a new spot round the arc. At 20 points the hoop starts to move.")))).Put("make", Fn((V _self30, int _argc31, V ctx_37, V _a34, V _a35, V _a36, V[] _rest32) => {
MC[] _mc1323 = _mc;
IC[] _ic1357 = _ic;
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
double courtN_80 = 0;
V court_81 = default;
V drawCourt_82 = default;
V shG_83 = default;
V hoopG_84 = default;
V backG_85 = default;
V slotB_86 = default;
V frontG_87 = default;
V pathG_88 = default;
V slotH_89 = default;
V bandG_90 = default;
V hx_91 = default;
double netSw_92 = 0;
V netAt_93 = default;
V lastHx_94 = default;
V drawHoop_95 = default;
V stepB_96 = default;
V sim_97 = default;
V posAt_98 = default;
V me_99 = default;
Tup f0_100 = default;
V meSh_101 = default;
V balls_102 = default;
V held_103 = default;
V nextAt_104 = default;
double streak_105 = 0;
double fire_106 = 0;
V cheerT_107 = default;
V missT_108 = default;
double made_109 = 0;
V tNow_110 = default;
V aim_111 = default;
V thr_112 = default;
V lastThrow_113 = default;
V clangAt_114 = default;
V mkBall_115 = default;
V drawBall_116 = default;
V pullOf_117 = default;
V drawPath_118 = default;
V release_119 = default;
V launch_120 = default;
V basket_121 = default;
V missed_122 = default;
V schedule_123 = default;
V SPOTS_124 = default;
double MOVE_125 = 0;
double spot_126 = 0;
double atSpot_127 = 0;
V wantMove_128 = default;
V mv_129 = default;
V offA_130 = default;
V scD_131 = default;
V place_132 = default;
V startMove_133 = default;
V stepMove_134 = default;
V goSpot_135 = default;
V poseMe_136 = default;
V pawsAt_137 = default;
V api_138 = default;
if (_self30.IsNullish) _self30 = GlobalV;
setView_73 = Fn((V _self139, int _argc140, V a_146, V d_147, V _a144, V _a145, V[] _rest141) => {
IC[] _ic155 = _ic;
double fx_148 = 0;
double fz_149 = 0;
double ux_150 = 0;
V uz_151 = default;
V dz_152 = default;
double dy_153 = 0;
double ct_154 = 0;
if (_self139.IsNullish) _self139 = GlobalV;
Object_assign(V_54, Lit(ref _sh[0], _ln[0], a_146, d_147, ((V)(FdLibm.Cos(ToNum(a_146)))), ((V)(FdLibm.Sin(ToNum(a_146))))));
fx_148 = (ToNum(d_147) * ToNum(GetC(V_54, "s", ref _ic155[5])));
fz_149 = (RZ_48 - (ToNum(d_147) * ToNum(GetC(V_54, "c", ref _ic155[6]))));
ux_150 = (-ToNum(GetC(V_54, "s", ref _ic155[7])));
uz_151 = GetC(V_54, "c", ref _ic155[8]);
HOLD_68 = Arr(((V)((fx_148 + (ux_150 * 0.11)))), ((V)(1D)), ((V)((fz_149 + (ToNum(uz_151) * 0.11)))));
REL_69 = Arr(((V)((fx_148 + (ux_150 * 0.19)))), ((V)(1.34)), ((V)((fz_149 + (ToNum(uz_151) * 0.19)))));
L0_70 = ((V)(Hypot((0D - ToNum(GetI(REL_69, 0))), ((RZ_48 + 0.03) - ToNum(GetI(REL_69, 2))))));
PH0_71 = ((V)(FdLibm.Atan2((0D - ToNum(GetI(REL_69, 0))), ((RZ_48 + 0.03) - ToNum(GetI(REL_69, 2))))));
dz_152 = L0_70;
dy_153 = (RY_47 - ToNum(GetI(REL_69, 1)));
ct_154 = FdLibm.Cos(TH_60);
vMid_72 = ((V)(System.Math.Sqrt((((G_43 * ToNum(dz_152)) * ToNum(dz_152)) / (((2D * ct_154) * ct_154) * ((ToNum(dz_152) * FdLibm.Tan(TH_60)) - dy_153))))));
return default;
}, 2, "setView", false);
drawCourt_82 = Fn((V _self156, int _argc157, V sv_163, V _a160, V _a161, V _a162, V[] _rest158) => {
MC[] _mc364 = _mc;
IC[] _ic343 = _ic;
double NEAR_164 = 0;
V cpt_165 = default;
V spt_166 = default;
V clipP_167 = default;
V clipL_168 = default;
V q_169 = default;
V ln_170 = default;
V wp_171 = default;
V wr_172 = default;
V k0_173 = default;
V kAt_174 = default;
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
V hills_186 = default;
V pa_187 = default;
V fence_188 = default;
if (_self156.IsNullish) _self156 = GlobalV;
NEAR_164 = (0.3 - 2.4);
cpt_165 = FnTup((V _arrowThis202, int _argc189, V _a191, V _a192, V _a193, V _a194, V[] _rest190) => {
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
spt_166 = Fn((V _arrowThis212, int _argc205, V c_211, V _a208, V _a209, V _a210, V[] _rest206) => {
Tup s_213 = default;
s_213 = CallT(P0_42, V.Undef, GetI(c_211, 0), GetI(c_211, 1), GetI(c_211, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_213.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_213.Get(1))).End()));
return default;
}, 1, "", true);
clipP_167 = Fn((V _arrowThis221, int _argc214, V ps_220, V _a217, V _a218, V _a219, V[] _rest215) => {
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
ia_227 = (GtN(GetI(A_225, 2), NEAR_164) ? V.True : V.False);
ib_228 = (GtN(GetI(B_226, 2), NEAR_164) ? V.True : V.False);
if (Truthy(ia_227)) {
PushC(o_222, ref _mc229[0], A_225);
}
if (!SEq(ia_227, ib_228)) {
double u_230 = 0;
u_230 = ((NEAR_164 - ToNum(GetI(A_225, 2))) / (ToNum(GetI(B_226, 2)) - ToNum(GetI(A_225, 2))));
PushC(o_222, ref _mc229[1], Arr(Add(GetI(A_225, 0), ((V)(((ToNum(GetI(B_226, 0)) - ToNum(GetI(A_225, 0))) * u_230)))), Add(GetI(A_225, 1), ((V)(((ToNum(GetI(B_226, 1)) - ToNum(GetI(A_225, 1))) * u_230)))), ((V)(NEAR_164))));
}
i_223++;
}
}
return o_222;
return default;
}, 1, "", true);
clipL_168 = Fn((V _arrowThis238, int _argc231, V ps_237, V _a234, V _a235, V _a236, V[] _rest232) => {
MC[] _mc255 = _mc;
V @out_239 = default;
V cur_240 = default;
@out_239 = Arr();
cur_240 = Arr();
InvokeC(ps_237, "forEach", ref _mc255[5], Fn((V _arrowThis249, int _argc241, V A_247, V i_248, V _a245, V _a246, V[] _rest242) => {
MC[] _mc254 = _mc;
V ia_250 = default;
ia_250 = (GtN(GetI(A_247, 2), NEAR_164) ? V.True : V.False);
if (GtN(i_248, 0D)) {
V B_251 = default;
V ib_252 = default;
B_251 = GetIdx(ps_237, (ToNum(i_248) - 1D));
ib_252 = (GtN(GetI(B_251, 2), NEAR_164) ? V.True : V.False);
if (!SEq(ia_250, ib_252)) {
double u_253 = 0;
u_253 = ((NEAR_164 - ToNum(GetI(B_251, 2))) / (ToNum(GetI(A_247, 2)) - ToNum(GetI(B_251, 2))));
PushC(cur_240, ref _mc254[2], Arr(Add(GetI(B_251, 0), ((V)(((ToNum(GetI(A_247, 0)) - ToNum(GetI(B_251, 0))) * u_253)))), Add(GetI(B_251, 1), ((V)(((ToNum(GetI(A_247, 1)) - ToNum(GetI(B_251, 1))) * u_253)))), ((V)(NEAR_164))));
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
q_169 = Fn((V _arrowThis273, int _argc264, V pts_270, V a_271, V p_272, V _a269, V[] _rest265) => {
MC[] _mc275 = _mc;
V c_274 = default;
c_274 = Call(clipP_167, V.Undef, InvokeC(pts_270, "map", ref _mc275[8], cpt_165));
return (LtN(GetLen(c_274), 3D) ? V.Null : Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_274, "map", ref _mc275[9], spt_166), "join", ref _mc275[10], ((V)("L")))).S("Z").End()))), a_271), (p_272 is var _t276 && Truthy(_t276) ? _t276 : sv_163)));
return default;
}, 3, "", true);
ln_170 = Fn((V _arrowThis286, int _argc277, V pts_283, V a_284, V p_285, V _a282, V[] _rest278) => {
MC[] _mc288 = _mc;
V r_287 = default;
r_287 = Call(clipL_168, V.Undef, InvokeC(pts_283, "map", ref _mc288[11], cpt_165));
return (Truthy(GetLen(r_287)) ? Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[2], _ln[2], InvokeC(InvokeC(r_287, "map", ref _mc288[14], Fn((V _arrowThis296, int _argc289, V c_295, V _a292, V _a293, V _a294, V[] _rest290) => {
MC[] _mc297 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_295, "map", ref _mc297[12], spt_166), "join", ref _mc297[13], ((V)("L")))).End()));
}, 1, "", true)), "join", ref _mc288[15], ((V)(""))), ((V)("none"))), a_284), (p_285 is var _t298 && Truthy(_t298) ? _t298 : sv_163)) : V.Null);
return default;
}, 3, "", true);
wp_171 = Fn((V _arrowThis307, int _argc299, V x_305, V y_306, V _a303, V _a304, V[] _rest300) => {
return Call(P_57, V.Undef, x_305, y_306, ((V)(GZ_51)));
}, 2, "", true);
wr_172 = Fn((V _arrowThis320, int _argc308, V x0_314, V y0_315, V x1_316, V y1_317, V[] _rest309) => {
V a_318 = default;
V p_319 = default;
a_318 = (_argc308 > 4 ? _rest309[0] : V.Undef);
p_319 = (_argc308 > 5 ? _rest309[1] : V.Undef);
return Call(q_169, V.Undef, Arr(Arr(x0_314, ((V)(GZ_51)), y0_315), Arr(x1_316, ((V)(GZ_51)), y0_315), Arr(x1_316, ((V)(GZ_51)), y1_317), Arr(x0_314, ((V)(GZ_51)), y1_317)), a_318, p_319);
}, 6, "", true);
k0_173 = CallT(P_57, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_51))).Get(2);
kAt_174 = Fn((V _arrowThis329, int _argc321, V x_327, V z_328, V _a325, V _a326, V[] _rest322) => {
Tup c_330 = default;
c_330 = CallT(toC_55, V.Undef, x_327, z_328);
return (GtN(c_330.Get(1), NEAR_164) ? CallT(P0_42, V.Undef, c_330.Get(0), ((V)(0D)), c_330.Get(1)).Get(2) : ((V)(300D)));
return default;
}, 2, "", true);
props_175 = Arr();
prop_176 = Fn((V _arrowThis340, int _argc331, V x_337, V z_338, V f_339, V _a336, V[] _rest332) => {
MC[] _mc342 = _mc;
V d_341 = default;
d_341 = CallT(toC_55, V.Undef, x_337, z_338).Get(1);
if (GtN(d_341, (NEAR_164 + 0.6))) {
PushC(props_175, ref _mc342[16], Arr(d_341, f_339));
}
return default;
}, 3, "", true);
cam_177 = CallT(fromC_56, V.Undef, ((V)(0D)), ((V)((-2.4))));
off_178 = ((FdLibm.Tan(ToNum(GetC(V_54, "a", ref _ic343[9]))) * 2.4) * 112D);
XM_179 = (ToNum(W_40) / 2D);
wrap_180 = Fn((V _arrowThis351, int _argc344, V v_350, V _a347, V _a348, V _a349, V[] _rest345) => {
return ((V)(((ToNum(Add(Add(((V)((ToNum(Add(v_350, ((V)(XM_179)))) % ToNum(Add(W_40, ((V)((2D * XM_179)))))))), W_40), ((V)((2D * XM_179))))) % ToNum(Add(W_40, ((V)((2D * XM_179)))))) - XM_179)));
}, 1, "", true);
pad_181 = Call(clipP_167, V.Undef, InvokeC(Arr(Arr(((V)((-DW_52))), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)(GZ_51))), Arr(((V)((-DW_52))), ((V)(GZ_51)))), "map", ref _mc364[17], FnTup((V _arrowThis363, int _argc352, V _a354, V _a355, V _a356, V _a357, V[] _rest353) => {
V x_360 = default;
V z_362 = default;
{ V _t358 = ListOf(_a354);
{ V _t359 = GetIdx(_t358, 0D);
x_360 = _t359; }
{ V _t361 = GetIdx(_t358, 1D);
z_362 = _t361; }
}
return CallT(cpt_165, V.Undef, Arr(x_360, z_362, ((V)(0D))));
}, 1, "", true)));
clipId_182 = ((V)(JsStrBuf.Begin().S("hcDrive").N(++courtN_80).End()));
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_163), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"hcSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fbaf2\"/><stop offset=\"0.6\" stop-color=\"#b6e0fb\"/><stop offset=\"1\" stop-color=\"#e8f6ff\"/></linearGradient>").S("<radialGradient id=\"hcSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"hcCon\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e9e4dc\"/><stop offset=\"1\" stop-color=\"#cdc5b8\"/></linearGradient>").S("<linearGradient id=\"hcLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8fcf62\"/><stop offset=\"1\" stop-color=\"#4f9a3c\"/></linearGradient>").S("<linearGradient id=\"hcWall\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f6eedf\"/><stop offset=\"1\" stop-color=\"#e9dcc6\"/></linearGradient>").S("<linearGradient id=\"hcDoor\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fdfaf3\"/><stop offset=\"1\" stop-color=\"#e8e0d0\"/></linearGradient>").S("<linearGradient id=\"hcRoof\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9a4e3e\"/><stop offset=\"1\" stop-color=\"#c0664e\"/></linearGradient>").S("<linearGradient id=\"hcGlass\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9d6f2\"/><stop offset=\"0.5\" stop-color=\"#6aa8d8\"/><stop offset=\"1\" stop-color=\"#3f7fb8\"/></linearGradient>").S("<linearGradient id=\"hcAO\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3a2a3a\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#3a2a3a\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"hcBall\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffb070\"/><stop offset=\"0.55\" stop-color=\"#f07a2e\"/><stop offset=\"1\" stop-color=\"#b44a14\"/></radialGradient>").S("<filter id=\"hcGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.85\" numOctaves=\"3\" seed=\"11\"/><feColorMatrix values=\"0 0 0 0 0.35  0 0 0 0 0.32  0 0 0 0 0.3  0 0 0 0.55 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").S("<filter id=\"hcBlur\" x=\"-20%\" y=\"-20%\" width=\"140%\" height=\"140%\"><feGaussianBlur stdDeviation=\"2\"/></filter>").S("<clipPath id=\"").V(clipId_182).S("\"><path d=\"M").V(InvokeC(InvokeC(pad_181, "map", ref _mc364[18], spt_166), "join", ref _mc364[19], ((V)("L")))).S("Z\"/></clipPath>").End())), ref _ic343[10]);
yAt_183 = Fn((V _arrowThis372, int _argc365, V z_371, V _a368, V _a369, V _a370, V[] _rest366) => {
return CallT(P0_42, V.Undef, ((V)(0D)), ((V)(0D)), z_371).Get(1);
}, 1, "", true);
yF_184 = Call(yAt_183, V.Undef, ((V)(26D)));
yT_185 = Call(yAt_183, V.Undef, ((V)(14D)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], ((V)((-XM_179))), ((V)((-20D))), Add(W_40, ((V)((2D * XM_179)))), Add(yT_185, ((V)(40D))), ((V)("url(#hcSky)"))), sv_163);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[4], _ln[4], ((V)(90D)), ((V)(40D)), ((V)(130D)), ((V)("url(#hcSun)"))), sv_163);
InvokeC(Arr(Arr(((V)(110D)), ((V)(52D)), ((V)(0.8))), Arr(((V)(300D)), ((V)(34D)), ((V)(0.6))), Arr(((V)(560D)), ((V)(50D)), ((V)(0.75))), Arr(((V)(700D)), ((V)(24D)), ((V)(0.5))), Arr(((V)(450D)), ((V)(92D)), ((V)(0.42))), Arr(((V)(190D)), ((V)(104D)), ((V)(0.4)))), "forEach", ref _mc364[21], Fn((V _arrowThis386, int _argc373, V _a375, V _a376, V _a377, V _a378, V[] _rest374) => {
MC[] _mc402 = _mc;
V g_387 = default;
V x_381 = default;
V y_383 = default;
V k_385 = default;
{ V _t379 = ListOf(_a375);
{ V _t380 = GetIdx(_t379, 0D);
x_381 = _t380; }
{ V _t382 = GetIdx(_t379, 1D);
y_383 = _t382; }
{ V _t384 = GetIdx(_t379, 2D);
k_385 = _t384; }
}
g_387 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[5], _ln[5], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Call(wrap_180, V.Undef, Add(x_381, ((V)(off_178)))))).S(" ").V(y_383).S(") scale(").V(k_385).S(")").End())), ((V)(0.9))), sv_163);
InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "forEach", ref _mc402[20], Fn((V _arrowThis401, int _argc388, V _a390, V _a391, V _a392, V _a393, V[] _rest389) => {
V a_396 = default;
V b_398 = default;
V r_400 = default;
{ V _t394 = ListOf(_a390);
{ V _t395 = GetIdx(_t394, 0D);
a_396 = _t395; }
{ V _t397 = GetIdx(_t394, 1D);
b_398 = _t397; }
{ V _t399 = GetIdx(_t394, 2D);
r_400 = _t399; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[6], _ln[6], a_396, b_398, r_400, ((V)("#ffffff"))), g_387);
}, 1, "", true));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], ((V)("M-44 18H52")), ((V)("#dcefff")), ((V)(6D)), ((V)("round"))), g_387);
return default;
}, 1, "", true));
hills_186 = Fn((V _arrowThis419, int _argc403, V yb_409, V y1_410, V y2_411, V st_412, V[] _rest404) => {
double o_420 = 0;
double x0_421 = 0;
JsStrBuf d_422 = null;
V m1_413 = default;
V d1_414 = default;
V m2_415 = default;
V d2_416 = default;
V yEnd_417 = default;
V a_418 = default;
m1_413 = (_argc403 > 4 ? _rest404[0] : V.Undef);
d1_414 = (_argc403 > 5 ? _rest404[1] : V.Undef);
m2_415 = (_argc403 > 6 ? _rest404[2] : V.Undef);
d2_416 = (_argc403 > 7 ? _rest404[3] : V.Undef);
yEnd_417 = (_argc403 > 8 ? _rest404[4] : V.Undef);
a_418 = (_argc403 > 9 ? _rest404[5] : V.Undef);
o_420 = (ToNum(Add(((V)((off_178 % ToNum(st_412)))), st_412)) % ToNum(st_412));
x0_421 = (((-XM_179) - ToNum(st_412)) + o_420);
d_422 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)(x0_421)))).S(" ").V(Call(r2_20, V.Undef, yb_409)).End());
{
V x_423 = default;
x_423 = ((V)(x0_421));
while (true) {
if (!(Le(x_423, Add(W_40, ((V)(XM_179)))))) break;
double u_425 = 0;
u_425 = Round((ToNum(x_423) - off_178));
d_422.S("Q").V(Call(r2_20, V.Undef, Add(x_423, ((V)((ToNum(st_412) / 2D)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y1_410) - ((u_425 * ToNum(m1_413)) % ToNum(d1_414))))))).S(" ").V(Call(r2_20, V.Undef, Add(x_423, st_412))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y2_411) - ((u_425 * ToNum(m2_415)) % ToNum(d2_416)))))));
x_423 = Add(x_423, st_412);
}
}
Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[8], _ln[8], ((V)(JsStrBuf.Begin().S(d_422.Str).S("V").V(Call(r2_20, V.Undef, yEnd_417)).S("H").V(Call(r2_20, V.Undef, ((V)(x0_421)))).S("Z").End()))), a_418), sv_163);
return default;
}, 10, "", true);
Call(hills_186, V.Undef, Add(yF_184, ((V)(6D))), ((V)((ToNum(yF_184) - 22D))), ((V)((ToNum(yF_184) - 12D))), ((V)(14D)), ((V)(37D)), ((V)(23D)), ((V)(53D)), ((V)(11D)), Add(yT_185, ((V)(10D))), Lit(ref _sh[9], _ln[9], ((V)("#8fbf9a")), ((V)(0.75))));
InvokeC(Arr(Arr(((V)(40D)), ((V)(1D))), Arr(((V)(150D)), ((V)(0.8))), Arr(((V)(640D)), ((V)(1.1))), Arr(((V)(745D)), ((V)(0.85)))), "forEach", ref _mc364[22], Fn((V _arrowThis437, int _argc426, V _a428, V _a429, V _a430, V _a431, V[] _rest427) => {
V x_438 = default;
V y_439 = default;
V x0_434 = default;
V k_436 = default;
{ V _t432 = ListOf(_a428);
{ V _t433 = GetIdx(_t432, 0D);
x0_434 = _t433; }
{ V _t435 = GetIdx(_t432, 1D);
k_436 = _t435; }
}
x_438 = Call(r2_20, V.Undef, Call(wrap_180, V.Undef, Add(x0_434, ((V)(off_178)))));
y_439 = Add(yF_184, ((V)(4D)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_438) - (34D * ToNum(k_436)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_439) - (22D * ToNum(k_436))))))).S("L").V(x_438).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_439) - (44D * ToNum(k_436))))))).S("L").V(Add(x_438, ((V)((34D * ToNum(k_436)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_439) - (22D * ToNum(k_436))))))).S("V").V(Call(r2_20, V.Undef, y_439)).S("H").N((ToNum(x_438) - (34D * ToNum(k_436)))).S("Z").End())), ((V)("#c9a596")), ((V)(0.8))), sv_163);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[11], _ln[11], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_438) - (40D * ToNum(k_436)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_439) - (18D * ToNum(k_436))))))).S("L").V(x_438).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_439) - (48D * ToNum(k_436))))))).S("L").V(Add(x_438, ((V)((40D * ToNum(k_436)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_439) - (18D * ToNum(k_436))))))).End())), ((V)("none")), ((V)("#a87a6a")), ((V)(3D)), ((V)(0.8))), sv_163);
return default;
}, 1, "", true));
Call(hills_186, V.Undef, Add(yT_185, ((V)(8D))), ((V)((ToNum(yT_185) - 18D))), ((V)((ToNum(yT_185) - 6D))), ((V)(18D)), ((V)(29D)), ((V)(19D)), ((V)(41D)), ((V)(9D)), Add(yT_185, ((V)(26D))), Lit(ref _sh[12], _ln[12], ((V)("#5f9e5a"))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[13], _ln[13], ((V)((-XM_179))), Call(r2_20, V.Undef, yT_185), Add(W_40, ((V)((2D * XM_179)))), H_41, ((V)("url(#hcLawn)"))), sv_163);
{
double i_440 = 0;
i_440 = (-30D);
while (true) {
if (!((i_440 <= 30D))) break;
double x0_442 = 0;
x0_442 = (i_440 * 0.9);
Call(q_169, V.Undef, Arr(Arr(((V)(x0_442)), ((V)((-9D)))), Arr(((V)((x0_442 + 0.45))), ((V)((-9D)))), Arr(((V)((x0_442 + 0.45))), ((V)(GZ_51))), Arr(((V)(x0_442)), ((V)(GZ_51)))), Lit(ref _sh[14], _ln[14], ((V)("#ffffff")), ((V)(0.06))));
i_440++;
}
}
Call(q_169, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51))), Arr(((V)(3.5)), ((V)(GZ_51))), Arr(((V)(3.5)), ((V)((GZ_51 - 0.5)))), Arr(((V)((-7D))), ((V)((GZ_51 - 0.5))))), Lit(ref _sh[15], _ln[15], ((V)("url(#hcAO)"))));
Call(q_169, V.Undef, Arr(Arr(((V)((-DW_52))), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)(GZ_51))), Arr(((V)((-DW_52))), ((V)(GZ_51)))), Lit(ref _sh[16], _ln[16], ((V)("url(#hcCon)"))));
{
double y0_443 = 0;
y0_443 = (ToNum(InvokeSpread(GV("Math", ref _ic343[11]), "min", new ArrBuilder().Spread(InvokeC(pad_181, "map", ref _mc364[23], Fn((V _arrowThis451, int _argc444, V c_450, V _a447, V _a448, V _a449, V[] _rest445) => {
return CallT(P0_42, V.Undef, GetI(c_450, 0), GetI(c_450, 1), GetI(c_450, 2)).Get(1);
}, 1, "", true))).V)) - 6D);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[17], _ln[17], ((V)((-XM_179))), Call(r2_20, V.Undef, ((V)(y0_443))), Add(W_40, ((V)((2D * XM_179)))), Call(r2_20, V.Undef, ((V)((ToNum(H_41) - y0_443)))), ((V)("#ffffff")), ((V)("url(#hcGrain)")), ((V)(JsStrBuf.Begin().S("url(#").V(clipId_182).S(")").End())), ((V)(0.9))), sv_163);
}
Call(q_169, V.Undef, Arr(Arr(((V)((-DW_52))), ((V)((-1D)))), Arr(((V)(((-DW_52) + 0.06))), ((V)((-1D)))), Arr(((V)(((-DW_52) + 0.06))), ((V)(GZ_51))), Arr(((V)((-DW_52))), ((V)(GZ_51)))), Lit(ref _sh[18], _ln[18], ((V)("#b8b0a2"))));
Call(q_169, V.Undef, Arr(Arr(((V)((DW_52 - 0.06))), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)(GZ_51))), Arr(((V)((DW_52 - 0.06))), ((V)(GZ_51)))), Lit(ref _sh[19], _ln[19], ((V)("#b8b0a2"))));
InvokeC(Arr(((V)(1.4)), ((V)(3D)), ((V)(4.6)), ((V)(6.2))), "forEach", ref _mc364[24], Fn((V _arrowThis459, int _argc452, V z_458, V _a455, V _a456, V _a457, V[] _rest453) => {
Call(ln_170, V.Undef, Arr(Arr(((V)((-DW_52))), z_458), Arr(((V)(DW_52)), z_458)), Lit(ref _sh[20], _ln[20], ((V)("#a89e90")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.6 * ToNum(Call(kAt_174, V.Undef, ((V)(0D)), z_458))) / 100D))), ((V)(0.5)), ((V)(3D))))));
Call(ln_170, V.Undef, Arr(Arr(((V)((-DW_52))), Add(z_458, ((V)(0.03)))), Arr(((V)(DW_52)), Add(z_458, ((V)(0.03))))), Lit(ref _sh[21], _ln[21], ((V)("#f4f0ea")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.2 * ToNum(Call(kAt_174, V.Undef, ((V)(0D)), z_458))) / 100D))), ((V)(0.4)), ((V)(2.4)))), ((V)(0.8))));
return default;
}, 1, "", true));
Call(ln_170, V.Undef, Arr(Arr(((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)(GZ_51)))), Lit(ref _sh[22], _ln[22], ((V)("#b5ab9c")), ((V)(1D)), ((V)(0.6))));
Call(ln_170, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(2.3))), Arr(((V)((-1.28))), ((V)(2.55))), Arr(((V)((-1.36))), ((V)(2.8))), Arr(((V)((-1.1))), ((V)(3D)))), Lit(ref _sh[23], _ln[23], ((V)("#8f8578")), ((V)(1.1)), ((V)(0.7))));
Call(ln_170, V.Undef, Arr(Arr(((V)(1.2)), ((V)(5.1))), Arr(((V)(1.36)), ((V)(5.4))), Arr(((V)(1.25)), ((V)(5.7)))), Lit(ref _sh[24], _ln[24], ((V)("#8f8578")), ((V)(0.9)), ((V)(0.6))));
{
Tup p_460 = default;
V k_461 = default;
p_460 = CallT(P_57, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(6.9)));
k_461 = p_460.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[25], _ln[25], Call(r2_20, V.Undef, p_460.Get(0)), Call(r2_20, V.Undef, p_460.Get(1)), Call(r2_20, V.Undef, ((V)((0.45 * ToNum(k_461))))), Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_461))))), ((V)("#5a5450")), ((V)(0.22)), ((V)("url(#hcBlur)"))), sv_163);
}
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(1.9)), ((V)("#d9883a")), ((V)(20D))), Arr(((V)(1.5)), ((V)(2.4)), ((V)("#c8642e")), ((V)((-30D)))), Arr(((V)((-0.4))), ((V)(4D)), ((V)("#e0a040")), ((V)(60D))), Arr(((V)(1.1)), ((V)(0.8)), ((V)("#c8642e")), ((V)(10D))), Arr(((V)((-1.6))), ((V)(5.6)), ((V)("#d9883a")), ((V)((-50D))))), "forEach", ref _mc364[25], Fn((V _arrowThis477, int _argc462, V _a464, V _a465, V _a466, V _a467, V[] _rest463) => {
Tup p_478 = default;
double k_479 = 0;
V x_470 = default;
V z_472 = default;
V c_474 = default;
V r_476 = default;
{ V _t468 = ListOf(_a464);
{ V _t469 = GetIdx(_t468, 0D);
x_470 = _t469; }
{ V _t471 = GetIdx(_t468, 1D);
z_472 = _t471; }
{ V _t473 = GetIdx(_t468, 2D);
c_474 = _t473; }
{ V _t475 = GetIdx(_t468, 3D);
r_476 = _t475; }
}
if (LtN(CallT(toC_55, V.Undef, x_470, z_472).Get(1), (NEAR_164 + 0.4))) {
return default;
}
p_478 = CallT(P_57, V.Undef, x_470, ((V)(0D)), z_472);
k_479 = (ToNum(p_478.Get(2)) / 100D);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[26], _ln[26], ((V)("M0 -6Q5 -2 0 6Q-5 -2 0 -6Z")), c_474, ((V)(0.85)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, p_478.Get(0))).S(" ").V(Call(r2_20, V.Undef, p_478.Get(1))).S(") rotate(").V(r_476).S(") scale(").V(Call(r2_20, V.Undef, ((V)((k_479 * 1.4))))).S(" ").V(Call(r2_20, V.Undef, ((V)((k_479 * 0.7))))).S(")").End()))), sv_163);
return default;
}, 1, "", true));
pa_187 = Lit(ref _sh[27], _ln[27], ((V)("#ffffff")), ((V)(2.4)), ((V)(0.82)), ((V)("round")));
Call(ln_170, V.Undef, Arr(Arr(((V)((-0.9))), ((V)((BZ_49 - 0.02)))), Arr(((V)((-0.9))), ((V)(2.3))), Arr(((V)(0.9)), ((V)(2.3))), Arr(((V)(0.9)), ((V)((BZ_49 - 0.02))))), pa_187);
Call(ln_170, V.Undef, Arr(Arr(((V)(((-DW_52) + 0.08))), ((V)(BZ_49))), Arr(((V)((DW_52 - 0.08))), ((V)(BZ_49)))), pa_187);
{
V pts_480 = default;
V p2_481 = default;
pts_480 = Arr();
{
double i_482 = 0;
i_482 = 0D;
while (true) {
if (!((i_482 <= 24D))) break;
double a_484 = 0;
a_484 = ((System.Math.PI * i_482) / 24D);
PushC(pts_480, ref _mc364[26], Arr(((V)((FdLibm.Cos(a_484) * 0.9))), ((V)((2.3 - (FdLibm.Sin(a_484) * 0.9))))));
i_482++;
}
}
Call(ln_170, V.Undef, pts_480, pa_187);
p2_481 = Arr();
{
double i_485 = 0;
i_485 = 0D;
while (true) {
if (!((i_485 <= 24D))) break;
double a_487 = 0;
a_487 = ((System.Math.PI * i_485) / 24D);
PushC(p2_481, ref _mc364[27], Arr(((V)((FdLibm.Cos(a_487) * 0.9))), ((V)((2.3 + (FdLibm.Sin(a_487) * 0.9))))));
i_485++;
}
}
Call(ln_170, V.Undef, p2_481, Object_assign(NewObj(0).V, pa_187, Lit(ref _sh[28], _ln[28], ((V)("5 6")), ((V)(0.6)))));
}
{
V pts_488 = default;
double R_489 = 0;
pts_488 = Arr();
R_489 = 3.6;
PushC(pts_488, ref _mc364[28], Arr(((V)((-R_489))), ((V)(BZ_49))));
{
double i_490 = 0;
i_490 = 0D;
while (true) {
if (!((i_490 <= 48D))) break;
double a_492 = 0;
a_492 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_490) / 48D));
PushC(pts_488, ref _mc364[29], Arr(((V)((FdLibm.Sin(a_492) * R_489))), ((V)((RZ_48 - (FdLibm.Cos(a_492) * R_489))))));
i_490++;
}
}
PushC(pts_488, ref _mc364[30], Arr(((V)(R_489)), ((V)(BZ_49))));
Call(ln_170, V.Undef, pts_488, pa_187);
}
fence_188 = Fn((V _arrowThis503, int _argc493, V x0_499, V z0_500, V x1_501, V z1_502, V[] _rest494) => {
double n_504 = 0;
n_504 = Max(1D, Round((Hypot((ToNum(x1_501) - ToNum(x0_499)), (ToNum(z1_502) - ToNum(z0_500))) / 2D)));
{
double i_505 = 0;
i_505 = 0D;
while (true) {
if (!((i_505 < n_504))) break;
V ax_507 = default;
V az_508 = default;
V bx_509 = default;
V bz_510 = default;
ax_507 = Add(x0_499, ((V)((((ToNum(x1_501) - ToNum(x0_499)) * i_505) / n_504))));
az_508 = Add(z0_500, ((V)((((ToNum(z1_502) - ToNum(z0_500)) * i_505) / n_504))));
bx_509 = Add(x0_499, ((V)((((ToNum(x1_501) - ToNum(x0_499)) * (i_505 + 1D)) / n_504))));
bz_510 = Add(z0_500, ((V)((((ToNum(z1_502) - ToNum(z0_500)) * (i_505 + 1D)) / n_504))));
Call(prop_176, V.Undef, ((V)((ToNum(Add(ax_507, bx_509)) / 2D))), ((V)((ToNum(Add(az_508, bz_510)) / 2D))), Fn((V _arrowThis517, int _argc511, V _a513, V _a514, V _a515, V _a516, V[] _rest512) => {
double m_518 = 0;
V g_519 = default;
Call(q_169, V.Undef, Arr(Arr(ax_507, az_508, ((V)(0D))), Arr(bx_509, bz_510, ((V)(0D))), Arr(bx_509, bz_510, ((V)(1.7))), Arr(ax_507, az_508, ((V)(1.7)))), Lit(ref _sh[29], _ln[29], ((V)("#e9d8bd"))));
m_518 = Round((Hypot((ToNum(bx_509) - ToNum(ax_507)), (ToNum(bz_510) - ToNum(az_508))) / 0.36));
g_519 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)("#cdb796")), ((V)(1D))), sv_163);
{
double j_520 = 0;
j_520 = 0D;
while (true) {
if (!((j_520 <= m_518))) break;
V x_522 = default;
V z_523 = default;
x_522 = Add(ax_507, ((V)((((ToNum(bx_509) - ToNum(ax_507)) * j_520) / m_518))));
z_523 = Add(az_508, ((V)((((ToNum(bz_510) - ToNum(az_508)) * j_520) / m_518))));
Call(ln_170, V.Undef, Arr(Arr(x_522, z_523, ((V)(0D))), Arr(x_522, z_523, ((V)(1.72)))), NewObj(0).V, g_519);
j_520++;
}
}
Call(ln_170, V.Undef, Arr(Arr(ax_507, az_508, ((V)(1.3))), Arr(bx_509, bz_510, ((V)(1.3)))), Lit(ref _sh[31], _ln[31], ((V)("#cdb796")), ((V)(1.6))));
Call(ln_170, V.Undef, Arr(Arr(ax_507, az_508, ((V)(1.7))), Arr(bx_509, bz_510, ((V)(1.7)))), Lit(ref _sh[32], _ln[32], ((V)("#fff4e0")), ((V)(2D))));
return default;
}, 0, "", true));
i_505++;
}
}
return default;
}, 4, "", true);
Call(fence_188, V.Undef, ((V)((-16D))), ((V)((GZ_51 + 0.4))), ((V)((-7D))), ((V)((GZ_51 + 0.4))));
Call(fence_188, V.Undef, ((V)(3.5)), ((V)((GZ_51 + 0.4))), ((V)(16D)), ((V)((GZ_51 + 0.4))));
Call(fence_188, V.Undef, ((V)((-16D))), ((V)((-9D))), ((V)((-16D))), ((V)((GZ_51 + 0.4))));
Call(fence_188, V.Undef, ((V)(16D)), ((V)((-9D))), ((V)(16D)), ((V)((GZ_51 + 0.4))));
InvokeC(Arr(Arr(((V)((-11.5))), ((V)((GZ_51 + 2.2))), ((V)(1.15))), Arr(((V)((-7.8))), ((V)((GZ_51 + 3.4))), ((V)(0.9))), Arr(((V)(7.2)), ((V)((GZ_51 + 2.6))), ((V)(1.2))), Arr(((V)(11.8)), ((V)((GZ_51 + 1.6))), ((V)(0.95)))), "forEach", ref _mc364[32], Fn((V _arrowThis537, int _argc524, V _a526, V _a527, V _a528, V _a529, V[] _rest525) => {
V x_532 = default;
V z_534 = default;
V kk_536 = default;
{ V _t530 = ListOf(_a526);
{ V _t531 = GetIdx(_t530, 0D);
x_532 = _t531; }
{ V _t533 = GetIdx(_t530, 1D);
z_534 = _t533; }
{ V _t535 = GetIdx(_t530, 2D);
kk_536 = _t535; }
}
return Call(prop_176, V.Undef, x_532, z_534, Fn((V _arrowThis544, int _argc538, V _a540, V _a541, V _a542, V _a543, V[] _rest539) => {
MC[] _mc563 = _mc;
Tup p_545 = default;
double k_546 = 0;
p_545 = CallT(P_57, V.Undef, x_532, ((V)(0D)), z_534);
k_546 = (ToNum(p_545.Get(2)) * ToNum(kk_536));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[33], _ln[33], Call(r2_20, V.Undef, ((V)((ToNum(p_545.Get(0)) - (0.12 * k_546))))), Call(r2_20, V.Undef, ((V)((ToNum(p_545.Get(1)) - (2.2 * k_546))))), Call(r2_20, V.Undef, ((V)((0.24 * k_546)))), Call(r2_20, V.Undef, ((V)((2.2 * k_546)))), ((V)("#7a5034"))), sv_163);
InvokeC(Arr(Arr(((V)((-0.7))), ((V)((-2.4))), ((V)(0.75)), ((V)("#4f9a3e"))), Arr(((V)(0.6)), ((V)((-2.5))), ((V)(0.8)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-3.2))), ((V)(0.9)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.7))), ((V)(0.55)), ((V)("#66b456")))), "forEach", ref _mc563[31], Fn((V _arrowThis562, int _argc547, V _a549, V _a550, V _a551, V _a552, V[] _rest548) => {
V a_555 = default;
V b_557 = default;
V r_559 = default;
V c_561 = default;
{ V _t553 = ListOf(_a549);
{ V _t554 = GetIdx(_t553, 0D);
a_555 = _t554; }
{ V _t556 = GetIdx(_t553, 1D);
b_557 = _t556; }
{ V _t558 = GetIdx(_t553, 2D);
r_559 = _t558; }
{ V _t560 = GetIdx(_t553, 3D);
c_561 = _t560; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[34], _ln[34], Call(r2_20, V.Undef, Add(p_545.Get(0), ((V)((ToNum(a_555) * k_546))))), Call(r2_20, V.Undef, Add(p_545.Get(1), ((V)((ToNum(b_557) * k_546))))), Call(r2_20, V.Undef, ((V)((ToNum(r_559) * k_546)))), c_561), sv_163);
}, 1, "", true));
return default;
}, 0, "", true));
}, 1, "", true));
Call(prop_176, V.Undef, ((V)((-1.75))), ((V)(GZ_51)), Fn((V _arrowThis570, int _argc564, V _a566, V _a567, V _a568, V _a569, V[] _rest565) => {
MC[] _mc586 = _mc;
InvokeC(Arr(Arr(((V)(3.5)), ((V)(1D))), Arr(((V)((-7D))), ((V)((-1D))))), "forEach", ref _mc586[33], Fn((V _arrowThis582, int _argc571, V _a573, V _a574, V _a575, V _a576, V[] _rest572) => {
V g_583 = default;
V x_579 = default;
V sd_581 = default;
{ V _t577 = ListOf(_a573);
{ V _t578 = GetIdx(_t577, 0D);
x_579 = _t578; }
{ V _t580 = GetIdx(_t577, 1D);
sd_581 = _t580; }
}
if ((((ToNum(cam_177.Get(0)) - ToNum(x_579)) * ToNum(sd_581)) <= 0.05)) {
return default;
}
Call(q_169, V.Undef, Arr(Arr(x_579, ((V)(GZ_51)), ((V)(0D))), Arr(x_579, ((V)((GZ_51 + 6.4))), ((V)(0D))), Arr(x_579, ((V)((GZ_51 + 6.4))), ((V)(2.75))), Arr(x_579, ((V)((GZ_51 + 3.2))), ((V)(4.1))), Arr(x_579, ((V)(GZ_51)), ((V)(2.75)))), Lit(ref _sh[35], _ln[35], ((V)("#eadcc4"))));
g_583 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[36], _ln[36], ((V)("#d6c6aa")), ((V)(0.8)), ((V)(0.9))), sv_163);
{
double y_584 = 0;
y_584 = 0.25;
while (true) {
if (!((y_584 < 2.7))) break;
Call(ln_170, V.Undef, Arr(Arr(x_579, ((V)(GZ_51)), ((V)(y_584))), Arr(x_579, ((V)((GZ_51 + 6.4))), ((V)(y_584)))), NewObj(0).V, g_583);
y_584 = (y_584 + 0.24);
}
}
Call(q_169, V.Undef, Arr(Arr(x_579, ((V)(GZ_51)), ((V)(0D))), Arr(x_579, ((V)((GZ_51 + 6.4))), ((V)(0D))), Arr(x_579, ((V)((GZ_51 + 6.4))), ((V)(0.16))), Arr(x_579, ((V)(GZ_51)), ((V)(0.16)))), Lit(ref _sh[37], _ln[37], ((V)("#b5ab9e"))));
return default;
}, 1, "", true));
Call(q_169, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(2.75))), Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(2.75)))), Lit(ref _sh[38], _ln[38], ((V)("url(#hcWall)"))));
{
V g_587 = default;
g_587 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[39], _ln[39], ((V)("#dccdb3")), ((V)(0.8)), ((V)(0.9))), sv_163);
{
double y_588 = 0;
y_588 = 0.25;
while (true) {
if (!((y_588 < 2.7))) break;
Call(ln_170, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(y_588))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(y_588)))), NewObj(0).V, g_587);
y_588 = (y_588 + 0.24);
}
}
}
Call(q_169, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(0.16))), Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(0.16)))), Lit(ref _sh[40], _ln[40], ((V)("#bdb3a6"))));
Call(q_169, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_51 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_51 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_51 + 3.2))), ((V)(4.1))), Arr(((V)((-7.2))), ((V)((GZ_51 + 3.2))), ((V)(4.1)))), Lit(ref _sh[41], _ln[41], ((V)("url(#hcRoof)"))));
{
V g_590 = default;
g_590 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[42], _ln[42], ((V)("#8a4434")), ((V)(0.9)), ((V)(0.55))), sv_163);
{
double f_591 = 0;
f_591 = 0.14;
while (true) {
if (!((f_591 < 1D))) break;
Call(ln_170, V.Undef, Arr(Arr(((V)((-7.1))), ((V)(((GZ_51 - 0.15) + (3.35 * f_591)))), ((V)((2.72 + (1.38 * f_591))))), Arr(((V)(3.6)), ((V)(((GZ_51 - 0.15) + (3.35 * f_591)))), ((V)((2.72 + (1.38 * f_591)))))), NewObj(0).V, g_590);
f_591 = (f_591 + 0.16);
}
}
}
Call(ln_170, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_51 + 3.2))), ((V)(4.1))), Arr(((V)(3.7)), ((V)((GZ_51 + 3.2))), ((V)(4.1)))), Lit(ref _sh[43], _ln[43], ((V)("#8a4434")), ((V)(2.2))));
Call(ln_170, V.Undef, Arr(Arr(((V)(3.7)), ((V)((GZ_51 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_51 + 3.2))), ((V)(4.1)))), Lit(ref _sh[44], _ln[44], ((V)("#8a4434")), ((V)(1.6))));
Call(ln_170, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_51 - 0.15))), ((V)(2.72))), Arr(((V)((-7.2))), ((V)((GZ_51 + 3.2))), ((V)(4.1)))), Lit(ref _sh[45], _ln[45], ((V)("#8a4434")), ((V)(1.6))));
Call(q_169, V.Undef, Arr(Arr(((V)((-7.2))), ((V)(GZ_51)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_51)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_51)), ((V)(2.76))), Arr(((V)((-7.2))), ((V)(GZ_51)), ((V)(2.76)))), Lit(ref _sh[46], _ln[46], ((V)("#e7e2d8"))));
Call(wr_172, V.Undef, ((V)((-7D))), ((V)(2.5)), ((V)(3.5)), ((V)(2.68)), Lit(ref _sh[47], _ln[47], ((V)("#3a2a3a")), ((V)(0.08))));
Call(q_169, V.Undef, Arr(Arr(((V)((-1.9))), ((V)(GZ_51)), ((V)(2.7))), Arr(((V)(1.9)), ((V)(GZ_51)), ((V)(2.7))), Arr(((V)(0D)), ((V)(GZ_51)), ((V)(4.05)))), Lit(ref _sh[48], _ln[48], ((V)("#f6eedf")), ((V)("#dccdb3")), ((V)(1D))));
{
Tup a_593 = default;
Tup b_594 = default;
Tup c_595 = default;
a_593 = CallT(wp_171, V.Undef, ((V)((-2.05))), ((V)(2.62)));
b_594 = CallT(wp_171, V.Undef, ((V)(0D)), ((V)(4.2)));
c_595 = CallT(wp_171, V.Undef, ((V)(2.05)), ((V)(2.62)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_593.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_593.Get(1))).S("L").V(Call(r2_20, V.Undef, b_594.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_594.Get(1))).S("L").V(Call(r2_20, V.Undef, c_595.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_595.Get(1))).End())), ((V)("none")), ((V)("#9a4e3e")), ((V)(4.5)), ((V)("round"))), sv_163);
}
{
Tup v_596 = default;
v_596 = CallT(wp_171, V.Undef, ((V)(0D)), ((V)(3.35)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[50], _ln[50], Call(r2_20, V.Undef, v_596.Get(0)), Call(r2_20, V.Undef, v_596.Get(1)), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(k0_173))))), ((V)("#e4d6bf")), ((V)("#c9b89c")), ((V)(1D))), sv_163);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[51], _ln[51], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(v_596.Get(0)) - (0.16 * ToNum(k0_173))))))).S(" ").V(Call(r2_20, V.Undef, v_596.Get(1))).S("H").V(Call(r2_20, V.Undef, Add(v_596.Get(0), ((V)((0.16 * ToNum(k0_173))))))).S("M").V(Call(r2_20, V.Undef, v_596.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(v_596.Get(1)) - (0.16 * ToNum(k0_173))))))).S("V").V(Call(r2_20, V.Undef, Add(v_596.Get(1), ((V)((0.16 * ToNum(k0_173))))))).End())), ((V)("#c9b89c")), ((V)(1D))), sv_163);
}
Call(wr_172, V.Undef, ((V)(3.18)), ((V)(0.1)), ((V)(3.3)), ((V)(2.7)), Lit(ref _sh[52], _ln[52], ((V)("#e2ddd2")), ((V)("#c9c2b4")), ((V)(0.6))));
Call(wr_172, V.Undef, ((V)((-1.35))), ((V)(0D)), ((V)(1.35)), ((V)(2.22)), Lit(ref _sh[53], _ln[53], ((V)("#e6dccb"))));
Call(wr_172, V.Undef, ((V)((-1.25))), ((V)(0D)), ((V)(1.25)), ((V)(2.12)), Lit(ref _sh[54], _ln[54], ((V)("url(#hcDoor)"))));
{
double r_597 = 0;
r_597 = 0D;
while (true) {
if (!((r_597 < 4D))) break;
double y0_599 = 0;
double y1_600 = 0;
y0_599 = (r_597 * 0.53);
y1_600 = (y0_599 + 0.53);
Call(ln_170, V.Undef, Arr(Arr(((V)((-1.25))), ((V)(GZ_51)), ((V)(y1_600))), Arr(((V)(1.25)), ((V)(GZ_51)), ((V)(y1_600)))), Lit(ref _sh[55], _ln[55], ((V)("#d3c8b4")), ((V)(1.2))));
{
double c_601 = 0;
c_601 = 0D;
while (true) {
if (!((c_601 < 4D))) break;
double x0_603 = 0;
x0_603 = ((-1.18) + (c_601 * 0.6));
if ((r_597 == 3D)) {
Call(wr_172, V.Undef, ((V)((x0_603 + 0.05))), ((V)((y0_599 + 0.14))), ((V)((x0_603 + 0.5))), ((V)((y0_599 + 0.42))), Lit(ref _sh[56], _ln[56], ((V)("url(#hcGlass)")), ((V)("#cfc4b0")), ((V)(1D))));
} else {
Call(wr_172, V.Undef, ((V)((x0_603 + 0.05))), ((V)((y0_599 + 0.1))), ((V)((x0_603 + 0.5))), ((V)((y0_599 + 0.42))), Lit(ref _sh[57], _ln[57], ((V)("none")), ((V)("#d8cdb9")), ((V)(1D))));
}
c_601++;
}
}
r_597++;
}
}
Call(wr_172, V.Undef, ((V)((-0.16))), ((V)(0.5)), ((V)(0.16)), ((V)(0.55)), Lit(ref _sh[58], _ln[58], ((V)("#9a9488")), ((V)(1D))));
Call(wr_172, V.Undef, ((V)((-2.45))), ((V)(0D)), ((V)((-1.75))), ((V)(2.08)), Lit(ref _sh[59], _ln[59], ((V)("#7fa3c4"))));
Call(wr_172, V.Undef, ((V)((-2.4))), ((V)(0D)), ((V)((-1.8))), ((V)(2.03)), Lit(ref _sh[60], _ln[60], ((V)("#8fb2d2"))));
Call(wr_172, V.Undef, ((V)((-2.3))), ((V)(1.3)), ((V)((-1.9))), ((V)(1.9)), Lit(ref _sh[61], _ln[61], ((V)("url(#hcGlass)"))));
{
Tup k_604 = default;
k_604 = CallT(wp_171, V.Undef, ((V)((-1.88))), ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[62], _ln[62], Call(r2_20, V.Undef, k_604.Get(0)), Call(r2_20, V.Undef, k_604.Get(1)), ((V)(1.6)), ((V)("#e6c060"))), sv_163);
}
Call(wr_172, V.Undef, ((V)((-4.9))), ((V)(0.95)), ((V)((-3.5))), ((V)(2.05)), Lit(ref _sh[63], _ln[63], ((V)("#ffffff"))));
Call(wr_172, V.Undef, ((V)((-4.83))), ((V)(1.02)), ((V)((-3.57))), ((V)(1.98)), Lit(ref _sh[64], _ln[64], ((V)("url(#hcGlass)"))));
Call(ln_170, V.Undef, Arr(Arr(((V)((-4.2))), ((V)(GZ_51)), ((V)(1.02))), Arr(((V)((-4.2))), ((V)(GZ_51)), ((V)(1.98)))), Lit(ref _sh[65], _ln[65], ((V)("#ffffff")), ((V)(1.6))));
Call(ln_170, V.Undef, Arr(Arr(((V)((-4.83))), ((V)(GZ_51)), ((V)(1.5))), Arr(((V)((-3.57))), ((V)(GZ_51)), ((V)(1.5)))), Lit(ref _sh[66], _ln[66], ((V)("#ffffff")), ((V)(1.6))));
Call(wr_172, V.Undef, ((V)((-5.25))), ((V)(0.95)), ((V)((-4.95))), ((V)(2.05)), Lit(ref _sh[67], _ln[67], ((V)("#6f8fb0"))));
Call(wr_172, V.Undef, ((V)((-3.45))), ((V)(0.95)), ((V)((-3.15))), ((V)(2.05)), Lit(ref _sh[68], _ln[68], ((V)("#6f8fb0"))));
Call(wr_172, V.Undef, ((V)((-4.95))), ((V)(0.8)), ((V)((-3.45))), ((V)(0.95)), Lit(ref _sh[69], _ln[69], ((V)("#a8764a"))));
InvokeC(Arr(Arr(((V)((-4.8))), ((V)("#ff6f91"))), Arr(((V)((-4.55))), ((V)("#ffd84a"))), Arr(((V)((-4.3))), ((V)("#ff9fd0"))), Arr(((V)((-4.05))), ((V)("#ffffff"))), Arr(((V)((-3.8))), ((V)("#ff6f91"))), Arr(((V)((-3.6))), ((V)("#ffd84a")))), "forEach", ref _mc586[34], Fn((V _arrowThis616, int _argc605, V _a607, V _a608, V _a609, V _a610, V[] _rest606) => {
Tup p_617 = default;
V x_613 = default;
V col_615 = default;
{ V _t611 = ListOf(_a607);
{ V _t612 = GetIdx(_t611, 0D);
x_613 = _t612; }
{ V _t614 = GetIdx(_t611, 1D);
col_615 = _t614; }
}
p_617 = CallT(wp_171, V.Undef, x_613, ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[70], _ln[70], Call(r2_20, V.Undef, p_617.Get(0)), Call(r2_20, V.Undef, p_617.Get(1)), ((V)(2.4)), ((V)("#5fa84c"))), sv_163);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[71], _ln[71], Call(r2_20, V.Undef, p_617.Get(0)), Call(r2_20, V.Undef, ((V)((ToNum(p_617.Get(1)) - 1.5)))), ((V)(1.7)), col_615), sv_163);
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc586[35], Fn((V _arrowThis625, int _argc618, V x_624, V _a621, V _a622, V _a623, V[] _rest619) => {
Tup p_626 = default;
p_626 = CallT(wp_171, V.Undef, x_624, ((V)(1.95)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[72], _ln[72], Call(r2_20, V.Undef, ((V)((ToNum(p_626.Get(0)) - 2.2)))), Call(r2_20, V.Undef, ((V)((ToNum(p_626.Get(1)) - 4D)))), ((V)(4.4)), ((V)(7D)), ((V)(1.4)), ((V)("#3a3a44"))), sv_163);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[73], _ln[73], Call(r2_20, V.Undef, ((V)((ToNum(p_626.Get(0)) - 1.4)))), Call(r2_20, V.Undef, ((V)((ToNum(p_626.Get(1)) - 3D)))), ((V)(2.8)), ((V)(4.6)), ((V)(0.8)), ((V)("#fff2c4"))), sv_163);
return default;
}, 1, "", true));
return default;
}, 0, "", true));
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc364[38], Fn((V _arrowThis634, int _argc627, V x_633, V _a630, V _a631, V _a632, V[] _rest628) => {
return Call(prop_176, V.Undef, x_633, ((V)((GZ_51 - 0.25))), Fn((V _arrowThis641, int _argc635, V _a637, V _a638, V _a639, V _a640, V[] _rest636) => {
MC[] _mc658 = _mc;
Tup p_642 = default;
V k_643 = default;
p_642 = CallT(P_57, V.Undef, x_633, ((V)(0D)), ((V)((GZ_51 - 0.25))));
k_643 = p_642.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[74], _ln[74], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_642.Get(0)) - (0.16 * ToNum(k_643))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_642.Get(1)) - (0.3 * ToNum(k_643))))))).S("L").V(Call(r2_20, V.Undef, Add(p_642.Get(0), ((V)((0.16 * ToNum(k_643))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_642.Get(1)) - (0.3 * ToNum(k_643))))))).S("L").V(Call(r2_20, V.Undef, Add(p_642.Get(0), ((V)((0.12 * ToNum(k_643))))))).S(" ").V(Call(r2_20, V.Undef, p_642.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_642.Get(0)) - (0.12 * ToNum(k_643))))))).S(" ").V(Call(r2_20, V.Undef, p_642.Get(1))).S("Z").End())), ((V)("#c96a44"))), sv_163);
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.42))), ((V)(0.14))), Arr(((V)(0.08)), ((V)((-0.46))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.55))), ((V)(0.13)))), "forEach", ref _mc658[36], Fn((V _arrowThis657, int _argc644, V _a646, V _a647, V _a648, V _a649, V[] _rest645) => {
V a_652 = default;
V b_654 = default;
V r_656 = default;
{ V _t650 = ListOf(_a646);
{ V _t651 = GetIdx(_t650, 0D);
a_652 = _t651; }
{ V _t653 = GetIdx(_t650, 1D);
b_654 = _t653; }
{ V _t655 = GetIdx(_t650, 2D);
r_656 = _t655; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[75], _ln[75], Call(r2_20, V.Undef, Add(p_642.Get(0), ((V)((ToNum(a_652) * ToNum(k_643)))))), Call(r2_20, V.Undef, Add(p_642.Get(1), ((V)((ToNum(b_654) * ToNum(k_643)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_656) * ToNum(k_643))))), ((V)("#58a64a"))), sv_163);
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-0.08))), ((V)((-0.5)))), Arr(((V)(0.07)), ((V)((-0.56)))), Arr(((V)(0.02)), ((V)((-0.44))))), "forEach", ref _mc658[37], Fn((V _arrowThis671, int _argc659, V _a661, V i_665, V _a663, V _a664, V[] _rest660) => {
V a_668 = default;
V b_670 = default;
{ V _t666 = ListOf(_a661);
{ V _t667 = GetIdx(_t666, 0D);
a_668 = _t667; }
{ V _t669 = GetIdx(_t666, 1D);
b_670 = _t669; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[76], _ln[76], Call(r2_20, V.Undef, Add(p_642.Get(0), ((V)((ToNum(a_668) * ToNum(k_643)))))), Call(r2_20, V.Undef, Add(p_642.Get(1), ((V)((ToNum(b_670) * ToNum(k_643)))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_643))))), GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_665)), sv_163);
}, 2, "", true));
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-4.5))), ((V)((-16D)))), Arr(((V)(4.5)), ((V)(16D)))), "forEach", ref _mc364[40], Fn((V _arrowThis683, int _argc672, V _a674, V _a675, V _a676, V _a677, V[] _rest673) => {
V x0_680 = default;
V x1_682 = default;
{ V _t678 = ListOf(_a674);
{ V _t679 = GetIdx(_t678, 0D);
x0_680 = _t679; }
{ V _t681 = GetIdx(_t678, 1D);
x1_682 = _t681; }
}
{
double x_684 = 0;
x_684 = Min(ToNum(x0_680), ToNum(x1_682));
while (true) {
if (!((x_684 < Max(ToNum(x0_680), ToNum(x1_682))))) break;
double x2_686 = 0;
x2_686 = (x_684 + 0.2);
Call(prop_176, V.Undef, ((V)(x2_686)), ((V)((GZ_51 - 0.35))), Fn((V _arrowThis693, int _argc687, V _a689, V _a690, V _a691, V _a692, V[] _rest688) => {
MC[] _mc712 = _mc;
Tup p_694 = default;
V k_695 = default;
V g_696 = default;
p_694 = CallT(P_57, V.Undef, ((V)(x2_686)), ((V)(0D)), ((V)((GZ_51 - 0.35))));
k_695 = p_694.Get(2);
g_696 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, sv_163);
InvokeC(Arr(Arr(((V)((-0.24))), ((V)((-0.34))), ((V)(0.3))), Arr(((V)(0.04)), ((V)((-0.46))), ((V)(0.34))), Arr(((V)(0.26)), ((V)((-0.32))), ((V)(0.28)))), "forEach", ref _mc712[39], Fn((V _arrowThis711, int _argc697, V _a699, V i_703, V _a701, V _a702, V[] _rest698) => {
V a_706 = default;
V b_708 = default;
V r_710 = default;
{ V _t704 = ListOf(_a699);
{ V _t705 = GetIdx(_t704, 0D);
a_706 = _t705; }
{ V _t707 = GetIdx(_t704, 1D);
b_708 = _t707; }
{ V _t709 = GetIdx(_t704, 2D);
r_710 = _t709; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[77], _ln[77], Call(r2_20, V.Undef, Add(p_694.Get(0), ((V)((ToNum(a_706) * ToNum(k_695)))))), Call(r2_20, V.Undef, Add(p_694.Get(1), ((V)((ToNum(b_708) * ToNum(k_695)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_710) * ToNum(k_695))))), ((V)((SEqN(i_703, 1D) ? "#5aa24c" : "#4c9140")))), g_696);
}, 2, "", true));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[78], _ln[78], Call(r2_20, V.Undef, ((V)((ToNum(p_694.Get(0)) - (0.05 * ToNum(k_695)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_694.Get(1)) - (0.6 * ToNum(k_695)))))), Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_695))))), ((V)("#7cc46a")), ((V)(0.7))), g_696);
return default;
}, 0, "", true));
x_684 = (x_684 + 0.42);
}
}
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(5.6)), ((V)(6.5))), Arr(((V)((-5.8))), ((V)(5.6))), Arr(((V)((-12.4))), ((V)(2.2))), Arr(((V)(12.6)), ((V)(0.6))), Arr(((V)((-10.6))), ((V)((-4.4)))), Arr(((V)(11.2)), ((V)((-5.4)))), Arr(((V)((-13.4))), ((V)((-1.4)))), Arr(((V)(13.2)), ((V)(4.6)))), "forEach", ref _mc364[42], Fn((V _arrowThis724, int _argc713, V _a715, V _a716, V _a717, V _a718, V[] _rest714) => {
V tx_721 = default;
V tz_723 = default;
{ V _t719 = ListOf(_a715);
{ V _t720 = GetIdx(_t719, 0D);
tx_721 = _t720; }
{ V _t722 = GetIdx(_t719, 1D);
tz_723 = _t722; }
}
return Call(prop_176, V.Undef, tx_721, tz_723, Fn((V _arrowThis731, int _argc725, V _a727, V _a728, V _a729, V _a730, V[] _rest726) => {
MC[] _mc750 = _mc;
Tup p_732 = default;
V k_733 = default;
p_732 = CallT(P_57, V.Undef, tx_721, ((V)(0D)), tz_723);
k_733 = p_732.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[79], _ln[79], Call(r2_20, V.Undef, ((V)((ToNum(p_732.Get(0)) - (0.4 * ToNum(k_733)))))), Call(r2_20, V.Undef, Add(p_732.Get(1), ((V)((0.05 * ToNum(k_733)))))), Call(r2_20, V.Undef, ((V)((1.1 * ToNum(k_733))))), Call(r2_20, V.Undef, ((V)((0.25 * ToNum(k_733))))), ((V)("#2a4a20")), ((V)(0.25))), sv_163);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[80], _ln[80], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_732.Get(0)) - (0.1 * ToNum(k_733))))))).S(" ").V(Call(r2_20, V.Undef, p_732.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_732.Get(0)) - (0.06 * ToNum(k_733))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_732.Get(1)) - (2D * ToNum(k_733))))))).S("L").V(Call(r2_20, V.Undef, Add(p_732.Get(0), ((V)((0.06 * ToNum(k_733))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_732.Get(1)) - (2D * ToNum(k_733))))))).S("L").V(Call(r2_20, V.Undef, Add(p_732.Get(0), ((V)((0.12 * ToNum(k_733))))))).S(" ").V(Call(r2_20, V.Undef, p_732.Get(1))).S("Z").End())), ((V)("#7a5034"))), sv_163);
InvokeC(Arr(Arr(((V)((-0.6))), ((V)((-2.2))), ((V)(0.62)), ((V)("#4f9a3e"))), Arr(((V)(0.55)), ((V)((-2.3))), ((V)(0.66)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-2.9))), ((V)(0.75)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.3))), ((V)(0.5)), ((V)("#66b456"))), Arr(((V)(0.35)), ((V)((-3.2))), ((V)(0.48)), ((V)("#66b456"))), Arr(((V)(0.1)), ((V)((-2.5))), ((V)(0.6)), ((V)("#5aa84a")))), "forEach", ref _mc750[41], Fn((V _arrowThis749, int _argc734, V _a736, V _a737, V _a738, V _a739, V[] _rest735) => {
V a_742 = default;
V b_744 = default;
V r_746 = default;
V c_748 = default;
{ V _t740 = ListOf(_a736);
{ V _t741 = GetIdx(_t740, 0D);
a_742 = _t741; }
{ V _t743 = GetIdx(_t740, 1D);
b_744 = _t743; }
{ V _t745 = GetIdx(_t740, 2D);
r_746 = _t745; }
{ V _t747 = GetIdx(_t740, 3D);
c_748 = _t747; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[81], _ln[81], Call(r2_20, V.Undef, Add(p_732.Get(0), ((V)((ToNum(a_742) * ToNum(k_733)))))), Call(r2_20, V.Undef, Add(p_732.Get(1), ((V)((ToNum(b_744) * ToNum(k_733)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_746) * ToNum(k_733))))), c_748), sv_163);
}, 1, "", true));
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-5.4))), ((V)(1.6))), Arr(((V)(5.2)), ((V)(1.2))), Arr(((V)((-6.8))), ((V)(3.4))), Arr(((V)(6.4)), ((V)(3.6))), Arr(((V)((-9.5))), ((V)(0.2))), Arr(((V)(9.8)), ((V)((-1.2))))), "forEach", ref _mc364[43], Fn((V _arrowThis763, int _argc751, V _a753, V i_757, V _a755, V _a756, V[] _rest752) => {
V x_760 = default;
V z_762 = default;
{ V _t758 = ListOf(_a753);
{ V _t759 = GetIdx(_t758, 0D);
x_760 = _t759; }
{ V _t761 = GetIdx(_t758, 1D);
z_762 = _t761; }
}
return Call(prop_176, V.Undef, x_760, z_762, Fn((V _arrowThis770, int _argc764, V _a766, V _a767, V _a768, V _a769, V[] _rest765) => {
Tup p_771 = default;
V k_772 = default;
p_771 = CallT(P_57, V.Undef, x_760, ((V)(0D)), z_762);
k_772 = p_771.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[82], _ln[82], Call(r2_20, V.Undef, p_771.Get(0)), Call(r2_20, V.Undef, p_771.Get(1)), Call(r2_20, V.Undef, ((V)((0.7 * ToNum(k_772))))), Call(r2_20, V.Undef, ((V)((0.16 * ToNum(k_772))))), ((V)("#8a5a34")), ((V)(0.85))), sv_163);
{
double j_773 = 0;
j_773 = 0D;
while (true) {
if (!((j_773 < 7D))) break;
double a_775 = 0;
V c_776 = default;
a_775 = ((-0.55) + (j_773 * 0.18));
c_776 = GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#ff9fd0"))), (ToNum(Add(i_757, ((V)(j_773)))) % 4D));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[83], _ln[83], Call(r2_20, V.Undef, Add(p_771.Get(0), ((V)((a_775 * ToNum(k_772)))))), Call(r2_20, V.Undef, ((V)(((ToNum(p_771.Get(1)) - (0.12 * ToNum(k_772))) - ((System.Math.Abs(FdLibm.Sin((j_773 * 1.7))) * 0.1) * ToNum(k_772)))))), Call(r2_20, V.Undef, ((V)((0.07 * ToNum(k_772))))), ((V)("#58a64a"))), sv_163);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[84], _ln[84], Call(r2_20, V.Undef, Add(p_771.Get(0), ((V)((a_775 * ToNum(k_772)))))), Call(r2_20, V.Undef, ((V)(((ToNum(p_771.Get(1)) - (0.2 * ToNum(k_772))) - ((System.Math.Abs(FdLibm.Sin((j_773 * 1.7))) * 0.1) * ToNum(k_772)))))), Call(r2_20, V.Undef, ((V)((0.055 * ToNum(k_772))))), c_776), sv_163);
j_773++;
}
}
return default;
}, 0, "", true));
}, 2, "", true));
Call(prop_176, V.Undef, ((V)(4.9)), ((V)(4.6)), Fn((V _arrowThis783, int _argc777, V _a779, V _a780, V _a781, V _a782, V[] _rest778) => {
Tup p_784 = default;
V k_785 = default;
V b_786 = default;
p_784 = CallT(P_57, V.Undef, ((V)(4.9)), ((V)(0D)), ((V)(4.6)));
k_785 = p_784.Get(2);
b_786 = Fn((V _arrowThis795, int _argc787, V dx_793, V dy_794, V _a791, V _a792, V[] _rest788) => {
V cx_796 = default;
V cy_797 = default;
double r_798 = 0;
cx_796 = Add(p_784.Get(0), ((V)((ToNum(dx_793) * ToNum(k_785)))));
cy_797 = Add(p_784.Get(1), ((V)((ToNum(dy_794) * ToNum(k_785)))));
r_798 = (0.12 * ToNum(k_785));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[85], _ln[85], Call(r2_20, V.Undef, cx_796), Call(r2_20, V.Undef, cy_797), Call(r2_20, V.Undef, ((V)(r_798))), ((V)("url(#hcBall)"))), sv_163);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(cx_796) - r_798))))).S(" ").V(Call(r2_20, V.Undef, cy_797)).S("H").V(Call(r2_20, V.Undef, Add(cx_796, ((V)(r_798))))).S("M").V(Call(r2_20, V.Undef, cx_796)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(cy_797) - r_798))))).S("V").V(Call(r2_20, V.Undef, Add(cy_797, ((V)(r_798))))).End())), ((V)("#7a3410")), ((V)(0.7)), ((V)(0.8))), sv_163);
return default;
}, 2, "", true);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[87], _ln[87], Call(r2_20, V.Undef, ((V)((ToNum(p_784.Get(0)) - (0.1 * ToNum(k_785)))))), Call(r2_20, V.Undef, p_784.Get(1)), Call(r2_20, V.Undef, ((V)((0.4 * ToNum(k_785))))), Call(r2_20, V.Undef, ((V)((0.07 * ToNum(k_785))))), ((V)("#2a4a20")), ((V)(0.25))), sv_163);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[88], _ln[88], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_784.Get(0)) - (0.3 * ToNum(k_785))))))).S(" ").V(Call(r2_20, V.Undef, p_784.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_784.Get(1)) - (0.55 * ToNum(k_785))))))).S("M").V(Call(r2_20, V.Undef, Add(p_784.Get(0), ((V)((0.3 * ToNum(k_785))))))).S(" ").V(Call(r2_20, V.Undef, p_784.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_784.Get(1)) - (0.55 * ToNum(k_785))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_784.Get(0)) - (0.32 * ToNum(k_785))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_784.Get(1)) - (0.3 * ToNum(k_785))))))).S("H").V(Call(r2_20, V.Undef, Add(p_784.Get(0), ((V)((0.32 * ToNum(k_785))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_784.Get(0)) - (0.32 * ToNum(k_785))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_784.Get(1)) - (0.55 * ToNum(k_785))))))).S("H").V(Call(r2_20, V.Undef, Add(p_784.Get(0), ((V)((0.32 * ToNum(k_785))))))).End())), ((V)("#4a4a56")), ((V)(1.4)), ((V)("round"))), sv_163);
Call(b_786, V.Undef, ((V)((-0.14))), ((V)((-0.43))));
Call(b_786, V.Undef, ((V)(0.14)), ((V)((-0.43))));
Call(b_786, V.Undef, ((V)(0.02)), ((V)((-0.15))));
return default;
}, 0, "", true));
Call(prop_176, V.Undef, ((V)((-5D))), ((V)(5.2)), Fn((V _arrowThis805, int _argc799, V _a801, V _a802, V _a803, V _a804, V[] _rest800) => {
Tup p_806 = default;
V k_807 = default;
p_806 = CallT(P_57, V.Undef, ((V)((-5D))), ((V)(0D)), ((V)(5.2)));
k_807 = p_806.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[89], _ln[89], Call(r2_20, V.Undef, p_806.Get(0)), Call(r2_20, V.Undef, p_806.Get(1)), Call(r2_20, V.Undef, ((V)((0.3 * ToNum(k_807))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_807))))), ((V)("#2a4a20")), ((V)(0.22))), sv_163);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(0)) - (0.28 * ToNum(k_807))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(1)) - (0.02 * ToNum(k_807))))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(0)) - (0.1 * ToNum(k_807))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(1)) - (0.1 * ToNum(k_807))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_806.Get(0), ((V)((0.02 * ToNum(k_807))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(1)) - (0.04 * ToNum(k_807))))))).S("L").V(Call(r2_20, V.Undef, Add(p_806.Get(0), ((V)((0.06 * ToNum(k_807))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_806.Get(1), ((V)((0.02 * ToNum(k_807))))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(0)) - (0.3 * ToNum(k_807))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_806.Get(1), ((V)((0.04 * ToNum(k_807))))))).S("Z").End())), ((V)("#ff8fb8")), ((V)("#e0608e")), ((V)(0.8))), sv_163);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[91], _ln[91], Call(r2_20, V.Undef, Add(p_806.Get(0), ((V)((0.1 * ToNum(k_807)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(1)) - (0.24 * ToNum(k_807)))))), Call(r2_20, V.Undef, ((V)((0.08 * ToNum(k_807))))), Call(r2_20, V.Undef, ((V)((0.24 * ToNum(k_807))))), ((V)(1.2)), ((V)("#5cc2ff")), ((V)("#2f86c8")), ((V)(0.7))), sv_163);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[92], _ln[92], Call(r2_20, V.Undef, Add(p_806.Get(0), ((V)((0.11 * ToNum(k_807)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_806.Get(1)) - (0.29 * ToNum(k_807)))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_807))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_807))))), ((V)(0.8)), ((V)("#f0f4f8"))), sv_163);
return default;
}, 0, "", true));
InvokeC(InvokeC(props_175, "sort", ref _mc364[44], Fn((V _arrowThis824, int _argc816, V a_822, V b_823, V _a820, V _a821, V[] _rest817) => {
return ((V)((ToNum(GetI(b_823, 0)) - ToNum(GetI(a_822, 0)))));
}, 2, "", true)), "forEach", ref _mc364[45], Fn((V _arrowThis815, int _argc808, V p_814, V _a811, V _a812, V _a813, V[] _rest809) => {
return InvokeK(p_814, ((V)(1D)));
}, 1, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[93], _ln[93], ((V)((-XM_179))), ((V)((-20D))), Add(W_40, ((V)((2D * XM_179)))), Add(H_41, ((V)(40D))), ((V)("url(#hcSun)")), ((V)(0.25)), ((V)("translate(-180 -300) scale(2.2)"))), sv_163);
return default;
}, 1, "drawCourt", false);
drawHoop_95 = Fn((V _self825, int _argc826, V t_832, V _a829, V _a830, V _a831, V[] _rest827) => {
MC[] _mc867 = _mc;
IC[] _ic857 = _ic;
V moving_833 = default;
V swaying_834 = default;
V sun_835 = default;
V gq_836 = default;
Tup pb_837 = default;
Tup pt_838 = default;
double pw_839 = 0;
Tup pd_840 = default;
Tup a1_841 = default;
Tup a2_842 = default;
Tup a3_843 = default;
Tup a4_844 = default;
V bp_845 = default;
V bq_846 = default;
V box_847 = default;
Tup br_848 = default;
Tup c_849 = default;
V arc_850 = default;
double sw_851 = 0;
JsStrBuf nd_852 = null;
V ring_853 = default;
V r0_854 = default;
V r1_855 = default;
V r2b_856 = default;
if (_self825.IsNullish) _self825 = GlobalV;
moving_833 = ((System.Math.Abs((ToNum(hx_91) - ToNum((lastHx_94.IsNullish ? ((V)(1000000000D)) : lastHx_94)))) > 0.0001) ? V.True : V.False);
swaying_834 = (((ToNum(t_832) - ToNum(netAt_93)) < 1600D) ? V.True : V.False);
if (((!(Truthy(moving_833)) && !(Truthy(swaying_834))) && !lastHx_94.IsNullish)) {
return default;
}
lastHx_94 = hx_91;
SetC(backG_85, "innerHTML", ((V)("")), ref _ic857[12]);
SetC(frontG_87, "innerHTML", ((V)("")), ref _ic857[13]);
InvokeC(InvokeC(shG_83, "querySelectorAll", ref _mc867[47], ((V)(".hs"))), "forEach", ref _mc867[48], Fn((V _arrowThis865, int _argc858, V e_864, V _a861, V _a862, V _a863, V[] _rest859) => {
MC[] _mc866 = _mc;
return InvokeC(e_864, "remove", ref _mc866[46]);
}, 1, "", true));
sun_835 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[94], _ln[94], ((V)("hs")), ((V)(0.2))), shG_83);
InvokeC(shG_83, "insertBefore", ref _mc867[49], sun_835, GetC(shG_83, "firstChild", ref _ic857[14]));
gq_836 = Fn((V _arrowThis875, int _argc868, V pts_874, V _a871, V _a872, V _a873, V[] _rest869) => {
MC[] _mc889 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_874, "map", ref _mc889[50], Fn((V _arrowThis887, int _argc876, V _a878, V _a879, V _a880, V _a881, V[] _rest877) => {
Tup s_888 = default;
V x_884 = default;
V z_886 = default;
{ V _t882 = ListOf(_a878);
{ V _t883 = GetIdx(_t882, 0D);
x_884 = _t883; }
{ V _t885 = GetIdx(_t882, 1D);
z_886 = _t885; }
}
s_888 = CallT(P_57, V.Undef, x_884, ((V)(0D)), z_886);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_888.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_888.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc889[51], ((V)("L")))).S("Z").End())), ((V)("#2a2034"))), sun_835);
}, 1, "", true);
Call(gq_836, V.Undef, Arr(Arr(((V)((ToNum(hx_91) - 0.06))), ((V)(PZ_50))), Arr(Add(hx_91, ((V)(0.06))), ((V)(PZ_50))), Arr(Add(hx_91, ((V)(1.05))), ((V)((PZ_50 - 3.2)))), Arr(Add(hx_91, ((V)(0.93))), ((V)((PZ_50 - 3.2))))));
Call(gq_836, V.Undef, Arr(Arr(Add(hx_91, ((V)(0.95))), ((V)((PZ_50 - 2.95)))), Arr(Add(hx_91, ((V)(2.55))), ((V)((PZ_50 - 2.95)))), Arr(Add(hx_91, ((V)(2.75))), ((V)((PZ_50 - 4.05)))), Arr(Add(hx_91, ((V)(1.15))), ((V)((PZ_50 - 4.05))))));
pb_837 = CallT(P_57, V.Undef, hx_91, ((V)(0D)), ((V)(PZ_50)));
pt_838 = CallT(P_57, V.Undef, hx_91, ((V)(3.6)), ((V)(PZ_50)));
pw_839 = (0.11 * ToNum(pb_837.Get(2)));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[96], _ln[96], Call(r2_20, V.Undef, pb_837.Get(0)), Call(r2_20, V.Undef, pb_837.Get(1)), Call(r2_20, V.Undef, ((V)((0.55 * ToNum(pb_837.Get(2)))))), Call(r2_20, V.Undef, ((V)((0.1 * ToNum(pb_837.Get(2)))))), ((V)("#2a2034")), ((V)(0.28))), backG_85);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_837.Get(0)) - (0.42 * ToNum(pb_837.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_837.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_837.Get(0)) - (0.36 * ToNum(pb_837.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_837.Get(1)) - (0.22 * ToNum(pb_837.Get(2)))))))).S("H").V(Call(r2_20, V.Undef, Add(pb_837.Get(0), ((V)((0.36 * ToNum(pb_837.Get(2)))))))).S("L").V(Call(r2_20, V.Undef, Add(pb_837.Get(0), ((V)((0.42 * ToNum(pb_837.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_837.Get(1))).S("Z").End())), ((V)("#3a3a46"))), backG_85);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[98], _ln[98], Call(r2_20, V.Undef, ((V)((ToNum(pb_837.Get(0)) - (pw_839 / 2D))))), Call(r2_20, V.Undef, pt_838.Get(1)), Call(r2_20, V.Undef, ((V)(pw_839))), Call(r2_20, V.Undef, ((V)((ToNum(pb_837.Get(1)) - ToNum(pt_838.Get(1)))))), ((V)("url(#hcPole)"))), backG_85);
pd_840 = CallT(P_57, V.Undef, hx_91, ((V)(1.5)), ((V)(PZ_50)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[99], _ln[99], Call(r2_20, V.Undef, ((V)((ToNum(pb_837.Get(0)) - (pw_839 * 0.9))))), Call(r2_20, V.Undef, pd_840.Get(1)), Call(r2_20, V.Undef, ((V)((pw_839 * 1.8)))), Call(r2_20, V.Undef, ((V)(((ToNum(pb_837.Get(1)) - (0.22 * ToNum(pb_837.Get(2)))) - ToNum(pd_840.Get(1)))))), ((V)(3D)), ((V)("url(#hcPad)"))), backG_85);
a1_841 = CallT(P_57, V.Undef, hx_91, ((V)(3.5)), ((V)(PZ_50)));
a2_842 = CallT(P_57, V.Undef, hx_91, ((V)(3.42)), ((V)((BZ_49 + 0.05))));
a3_843 = CallT(P_57, V.Undef, hx_91, ((V)(3.1)), ((V)(PZ_50)));
a4_844 = CallT(P_57, V.Undef, hx_91, ((V)(3D)), ((V)((BZ_49 + 0.05))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[100], _ln[100], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a1_841.Get(0))).S(" ").V(Call(r2_20, V.Undef, a1_841.Get(1))).S("L").V(Call(r2_20, V.Undef, a2_842.Get(0))).S(" ").V(Call(r2_20, V.Undef, a2_842.Get(1))).S("M").V(Call(r2_20, V.Undef, a3_843.Get(0))).S(" ").V(Call(r2_20, V.Undef, a3_843.Get(1))).S("L").V(Call(r2_20, V.Undef, a4_844.Get(0))).S(" ").V(Call(r2_20, V.Undef, a4_844.Get(1))).End())), ((V)("#3a3a46")), ((V)(4D)), ((V)("round"))), backG_85);
bp_845 = Fn((V _arrowThis898, int _argc890, V u_896, V v_897, V _a894, V _a895, V[] _rest891) => {
return Call(P_57, V.Undef, ((V)(((ToNum(hx_91) - 0.9) + (1.8 * ToNum(u_896))))), ((V)((3.85 - (1.07 * ToNum(v_897))))), ((V)(BZ_49)));
}, 2, "", true);
bq_846 = Fn((V _arrowThis909, int _argc899, V pts_905, V a_906, V dx_907, V dy_908, V[] _rest900) => {
MC[] _mc926 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[101], _ln[101], ((V)(JsStrBuf.Begin().V(InvokeC(InvokeC(pts_905, "map", ref _mc926[52], Fn((V _arrowThis922, int _argc910, V _a912, V i_916, V _a914, V _a915, V[] _rest911) => {
Tup p_923 = default;
V u_919 = default;
V v_921 = default;
{ V _t917 = ListOf(_a912);
{ V _t918 = GetIdx(_t917, 0D);
u_919 = _t918; }
{ V _t920 = GetIdx(_t917, 1D);
v_921 = _t920; }
}
p_923 = CallT(bp_845, V.Undef, u_919, v_921);
return ((V)(JsStrBuf.Begin().S((Truthy(i_916) ? "L" : "M")).V(Call(r2_20, V.Undef, Add(p_923.Get(0), (dx_907 is var _t924 && Truthy(_t924) ? _t924 : ((V)(0D)))))).S(" ").V(Call(r2_20, V.Undef, Add(p_923.Get(1), (dy_908 is var _t925 && Truthy(_t925) ? _t925 : ((V)(0D)))))).End()));
return default;
}, 2, "", true)), "join", ref _mc926[53], ((V)("")))).S("Z").End()))), a_906), backG_85);
}, 4, "", true);
box_847 = Fn((V _arrowThis937, int _argc927, V u0_933, V v0_934, V u1_935, V v1_936, V[] _rest928) => {
return Arr(Arr(u0_933, v0_934), Arr(u1_935, v0_934), Arr(u1_935, v1_936), Arr(u0_933, v1_936));
}, 4, "", true);
Call(bq_846, V.Undef, Call(box_847, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[102], _ln[102], ((V)("#2a2034")), ((V)(0.25))), ((V)(2D)), ((V)(3D)));
Call(bq_846, V.Undef, Call(box_847, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[103], _ln[103], ((V)("url(#hcBoard)")), ((V)("#f4f6fa")), ((V)(4D)), ((V)("round"))));
Call(bq_846, V.Undef, Call(box_847, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[104], _ln[104], ((V)("none")), ((V)("#9aa4b4")), ((V)(1D))));
Call(bq_846, V.Undef, Arr(Arr(((V)(0.12)), ((V)(0.03))), Arr(((V)(0.3)), ((V)(0.03))), Arr(((V)(0.12)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.4)))), Lit(ref _sh[105], _ln[105], ((V)("#ffffff")), ((V)(0.6))));
Call(bq_846, V.Undef, Call(box_847, V.Undef, ((V)((1D / 3D))), ((V)(0.327)), ((V)((2D / 3D))), ((V)(0.72))), Lit(ref _sh[106], _ln[106], ((V)("none")), ((V)("#e8483c")), ((V)(2.4))));
Call(bq_846, V.Undef, Call(box_847, V.Undef, ((V)(0D)), ((V)(0.965)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[107], _ln[107], ((V)("#e8483c"))));
br_848 = CallT(P_57, V.Undef, hx_91, ((V)((RY_47 - 0.02))), ((V)((BZ_49 - 0.01))));
c_849 = CallT(P_57, V.Undef, hx_91, ((V)(RY_47)), ((V)(RZ_48)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(br_848.Get(0)) - 3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_848.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(br_848.Get(0), ((V)(3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_848.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(c_849.Get(0), ((V)(2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_849.Get(1)) - 1D) - ((RR_45 * ToNum(c_849.Get(2))) * 0.3)))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(c_849.Get(0)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_849.Get(1)) - 1D) - ((RR_45 * ToNum(c_849.Get(2))) * 0.3)))))).S("Z").End())), ((V)("#c8501e"))), backG_85);
arc_850 = Fn((V _arrowThis949, int _argc938, V a0_944, V a1_945, V w_946, V col_947, V[] _rest939) => {
JsStrBuf d_950 = null;
V g_948 = default;
g_948 = (_argc938 > 4 ? _rest939[0] : V.Undef);
d_950 = JsStrBuf.Local("");
{
double i_951 = 0;
i_951 = 0D;
while (true) {
if (!((i_951 <= 16D))) break;
V a_953 = default;
Tup s_954 = default;
a_953 = Add(a0_944, ((V)((((ToNum(a1_945) - ToNum(a0_944)) * i_951) / 16D))));
s_954 = CallT(P_57, V.Undef, Add(hx_91, ((V)((FdLibm.Cos(ToNum(a_953)) * RR_45)))), ((V)(RY_47)), ((V)((RZ_48 + (FdLibm.Sin(ToNum(a_953)) * RR_45)))));
d_950.S((NumTruthy(i_951) ? "L" : "M")).V(Call(r2_20, V.Undef, s_954.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_954.Get(1)));
i_951++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[109], _ln[109], ((V)(d_950.Str)), ((V)("none")), col_947, w_946, ((V)("round"))), g_948);
return default;
}, 5, "", true);
Call(arc_850, V.Undef, GetC(V_54, "a", ref _ic857[15]), Add(GetC(V_54, "a", ref _ic857[16]), ((V)(System.Math.PI))), ((V)(2.6)), ((V)("#c8501e")), backG_85);
sw_851 = ((netSw_92 * FdLibm.Sin(((ToNum(t_832) - ToNum(netAt_93)) / 70D))) * FdLibm.Exp(((-(ToNum(t_832) - ToNum(netAt_93))) / 500D)));
nd_852 = JsStrBuf.Local("");
ring_853 = Fn((V _arrowThis964, int _argc955, V yy_961, V rr_962, V k_963, V _a960, V[] _rest956) => {
MC[] _mc976 = _mc;
IC[] _ic975 = _ic;
return InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic975[17]), V.Undef, ((V)(12D)))).V, "map", ref _mc976[54], Fn((V _arrowThis973, int _argc965, V __971, V i_972, V _a969, V _a970, V[] _rest966) => {
double a_974 = 0;
a_974 = (((ToNum(i_972) / 12D) * System.Math.PI) * 2D);
return Call(P_57, V.Undef, Add(Add(hx_91, ((V)((FdLibm.Cos(a_974) * ToNum(rr_962))))), ((V)(((sw_851 * 0.05) * ToNum(k_963))))), yy_961, ((V)((RZ_48 + (FdLibm.Sin(a_974) * ToNum(rr_962))))));
return default;
}, 2, "", true));
}, 3, "", true);
r0_854 = Call(ring_853, V.Undef, ((V)(RY_47)), ((V)(RR_45)), ((V)(0D)));
r1_855 = Call(ring_853, V.Undef, ((V)((RY_47 - 0.22))), ((V)((RR_45 * 0.82))), ((V)(1D)));
r2b_856 = Call(ring_853, V.Undef, ((V)((RY_47 - 0.42))), ((V)((RR_45 * 0.6))), ((V)(2D)));
{
double i_977 = 0;
i_977 = 0D;
while (true) {
if (!((i_977 < 12D))) break;
double j_979 = 0;
j_979 = ((i_977 + 1D) % 12D);
nd_852.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_854, i_977), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_854, i_977), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_855, j_979), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_855, j_979), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_856, i_977), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_856, i_977), 1)));
nd_852.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_854, j_979), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_854, j_979), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_855, i_977), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_855, i_977), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_856, j_979), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_856, j_979), 1)));
i_977++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[110], _ln[110], ((V)(nd_852.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.95))), frontG_87);
Call(arc_850, V.Undef, Add(GetC(V_54, "a", ref _ic857[18]), ((V)(System.Math.PI))), Add(GetC(V_54, "a", ref _ic857[19]), ((V)((System.Math.PI * 2D)))), ((V)(3D)), ((V)("#f07a2e")), frontG_87);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[111], _ln[111], Call(r2_20, V.Undef, c_849.Get(0)), Call(r2_20, V.Undef, c_849.Get(1)), Call(r2_20, V.Undef, ((V)((RR_45 * ToNum(c_849.Get(2)))))), Call(r2_20, V.Undef, ((V)(((RR_45 * ToNum(c_849.Get(2))) * 0.3)))), ((V)("none")), ((V)("#ffb070")), ((V)(0.8)), ((V)(0.6))), frontG_87);
return default;
}, 1, "drawHoop", false);
stepB_96 = Fn((V _self980, int _argc981, V b_987, V dt_988, V h_989, V t_990, V[] _rest982) => {
MC[] _mc1010 = _mc;
IC[] _ic1004 = _ic;
V py_992 = default;
double ins0_993 = 0;
double rx_994 = 0;
double rz_995 = 0;
V d_996 = default;
V qx_997 = default;
double qz_998 = 0;
double ex_999 = 0;
double ey_1000 = 0;
double ez_1001 = 0;
double dist_1002 = 0;
double din_1003 = 0;
V @out_991 = default;
if (_self980.IsNullish) _self980 = GlobalV;
@out_991 = (_argc981 > 4 ? _rest982[0] : V.Undef);
py_992 = GetC(b_987, "y", ref _ic1004[20]);
ins0_993 = Hypot((ToNum(GetC(b_987, "x", ref _ic1004[21])) - ToNum(h_989)), (ToNum(GetC(b_987, "z", ref _ic1004[22])) - RZ_48));
OpSetC(b_987, "vy", 1, ((V)((G_43 * ToNum(dt_988)))), ref _ic1004[23]);
OpSetC(b_987, "x", 0, ((V)((ToNum(GetC(b_987, "vx", ref _ic1004[24])) * ToNum(dt_988)))), ref _ic1004[25]);
OpSetC(b_987, "y", 0, ((V)((ToNum(GetC(b_987, "vy", ref _ic1004[26])) * ToNum(dt_988)))), ref _ic1004[27]);
OpSetC(b_987, "z", 0, ((V)((ToNum(GetC(b_987, "vz", ref _ic1004[28])) * ToNum(dt_988)))), ref _ic1004[29]);
rx_994 = (ToNum(GetC(b_987, "x", ref _ic1004[30])) - ToNum(h_989));
rz_995 = (ToNum(GetC(b_987, "z", ref _ic1004[31])) - RZ_48);
d_996 = (((V)(Hypot(rx_994, rz_995))) is var _t1005 && Truthy(_t1005) ? _t1005 : ((V)(0.000001)));
qx_997 = Add(h_989, ((V)(((RR_45 * rx_994) / ToNum(d_996)))));
qz_998 = (RZ_48 + ((RR_45 * rz_995) / ToNum(d_996)));
ex_999 = (ToNum(GetC(b_987, "x", ref _ic1004[32])) - ToNum(qx_997));
ey_1000 = (ToNum(GetC(b_987, "y", ref _ic1004[33])) - RY_47);
ez_1001 = (ToNum(GetC(b_987, "z", ref _ic1004[34])) - qz_998);
dist_1002 = Hypot(ex_999, ey_1000, ez_1001);
if ((dist_1002 < (BR_44 + RT_46))) {
double nx_1006 = 0;
double ny_1007 = 0;
double nz_1008 = 0;
double vn_1009 = 0;
nx_1006 = (ex_999 / dist_1002);
ny_1007 = (ey_1000 / dist_1002);
nz_1008 = (ez_1001 / dist_1002);
vn_1009 = (((ToNum(GetC(b_987, "vx", ref _ic1004[35])) * nx_1006) + (ToNum(GetC(b_987, "vy", ref _ic1004[36])) * ny_1007)) + (ToNum(GetC(b_987, "vz", ref _ic1004[37])) * nz_1008));
if ((vn_1009 < 0D)) {
OpSetC(b_987, "vx", 1, ((V)(((1.55 * vn_1009) * nx_1006))), ref _ic1004[38]);
OpSetC(b_987, "vy", 1, ((V)(((1.55 * vn_1009) * ny_1007))), ref _ic1004[39]);
OpSetC(b_987, "vz", 1, ((V)(((1.55 * vn_1009) * nz_1008))), ref _ic1004[40]);
OpSetC(b_987, "vx", 2, ((V)(0.92)), ref _ic1004[41]);
OpSetC(b_987, "vz", 2, ((V)(0.92)), ref _ic1004[42]);
IncM(b_987, "rim", 1D, false);
PushC(GetC(@out_991, "ev", ref _ic1004[43]), ref _mc1010[55], Arr(t_990, ((V)("rim"))));
}
SetC(b_987, "x", Add(qx_997, ((V)((nx_1006 * (BR_44 + RT_46))))), ref _ic1004[44]);
SetC(b_987, "y", ((V)((RY_47 + (ny_1007 * (BR_44 + RT_46))))), ref _ic1004[45]);
SetC(b_987, "z", ((V)((qz_998 + (nz_1008 * (BR_44 + RT_46))))), ref _ic1004[46]);
}
if ((((((GtN(GetC(b_987, "vz", ref _ic1004[47]), 0D) && GtN(Add(GetC(b_987, "z", ref _ic1004[48]), ((V)(BR_44))), BZ_49)) && LtN(GetC(b_987, "z", ref _ic1004[49]), (BZ_49 + 0.08))) && (System.Math.Abs((ToNum(GetC(b_987, "x", ref _ic1004[50])) - ToNum(h_989))) < (0.9 + (BR_44 * 0.5)))) && GtN(GetC(b_987, "y", ref _ic1004[51]), (2.78 - (BR_44 * 0.5)))) && LtN(GetC(b_987, "y", ref _ic1004[52]), (3.85 + (BR_44 * 0.5))))) {
SetC(b_987, "vz", ((V)(((-ToNum(GetC(b_987, "vz", ref _ic1004[53]))) * 0.6))), ref _ic1004[54]);
OpSetC(b_987, "vx", 2, ((V)(0.9)), ref _ic1004[55]);
SetC(b_987, "z", ((V)((BZ_49 - BR_44))), ref _ic1004[56]);
IncM(b_987, "board", 1D, false);
PushC(GetC(@out_991, "ev", ref _ic1004[57]), ref _mc1010[56], Arr(t_990, ((V)("board"))));
}
din_1003 = Hypot((ToNum(GetC(b_987, "x", ref _ic1004[58])) - ToNum(h_989)), (ToNum(GetC(b_987, "z", ref _ic1004[59])) - RZ_48));
if ((((LtN(GetC(b_987, "y", ref _ic1004[60]), RY_47) && GtN(GetC(b_987, "y", ref _ic1004[61]), (RY_47 - 0.45))) && (ins0_993 < RR_45)) && GeN(py_992, (RY_47 - 0.45)))) {
if ((din_1003 > ((RR_45 * 0.78) - (BR_44 * 0.4)))) {
double k_1011 = 0;
k_1011 = (((RR_45 * 0.78) - (BR_44 * 0.4)) / din_1003);
SetC(b_987, "x", Add(h_989, ((V)(((ToNum(GetC(b_987, "x", ref _ic1004[62])) - ToNum(h_989)) * k_1011)))), ref _ic1004[63]);
SetC(b_987, "z", ((V)((RZ_48 + ((ToNum(GetC(b_987, "z", ref _ic1004[64])) - RZ_48) * k_1011)))), ref _ic1004[65]);
}
OpSetC(b_987, "vx", 2, ((V)(0.9)), ref _ic1004[66]);
OpSetC(b_987, "vz", 2, ((V)(0.9)), ref _ic1004[67]);
OpSetC(b_987, "vy", 2, ((V)(0.97)), ref _ic1004[68]);
}
if (((((!(Truthy(GetC(b_987, "scored", ref _ic1004[69]))) && GeN(py_992, RY_47)) && LtN(GetC(b_987, "y", ref _ic1004[70]), RY_47)) && LtN(GetC(b_987, "vy", ref _ic1004[71]), 0D)) && (Hypot((ToNum(GetC(b_987, "x", ref _ic1004[72])) - ToNum(h_989)), (ToNum(GetC(b_987, "z", ref _ic1004[73])) - RZ_48)) < (RR_45 - 0.02)))) {
SetC(b_987, "scored", ((V)(1D)), ref _ic1004[74]);
SetC(@out_991, "scored", ((V)(1D)), ref _ic1004[75]);
SetC(@out_991, "swish", ((V)(((!(Truthy(GetC(b_987, "rim", ref _ic1004[76]))) && !(Truthy(GetC(b_987, "board", ref _ic1004[77])))) ? 1D : 0D))), ref _ic1004[78]);
SetC(@out_991, "tScore", t_990, ref _ic1004[79]);
PushC(GetC(@out_991, "ev", ref _ic1004[80]), ref _mc1010[57], Arr(t_990, ((V)("basket"))));
}
if (LtN(GetC(b_987, "y", ref _ic1004[81]), BR_44)) {
SetC(b_987, "y", ((V)(BR_44)), ref _ic1004[82]);
if ((System.Math.Abs(ToNum(GetC(b_987, "vy", ref _ic1004[83]))) > 1.2)) {
IncM(b_987, "bounces", 1D, false);
PushC(GetC(@out_991, "ev", ref _ic1004[84]), ref _mc1010[58], Arr(t_990, ((V)("ground"))));
if (LtN(GetC(@out_991, "tGround", ref _ic1004[85]), 0D)) {
SetC(@out_991, "tGround", t_990, ref _ic1004[86]);
}
}
SetC(b_987, "vy", ((V)(((-ToNum(GetC(b_987, "vy", ref _ic1004[87]))) * 0.55))), ref _ic1004[88]);
OpSetC(b_987, "vx", 2, ((V)(0.8)), ref _ic1004[89]);
OpSetC(b_987, "vz", 2, ((V)(0.8)), ref _ic1004[90]);
if ((System.Math.Abs(ToNum(GetC(b_987, "vy", ref _ic1004[91]))) < 0.6)) {
SetC(b_987, "vy", ((V)(0D)), ref _ic1004[92]);
}
}
return default;
}, 5, "stepB", false);
sim_97 = Fn((V _self1012, int _argc1013, V k_1019, V a_1020, V tL_1021, V _a1018, V[] _rest1014) => {
MC[] _mc1032 = _mc;
IC[] _ic1031 = _ic;
V v_1022 = default;
V ph_1023 = default;
double ct_1024 = 0;
V b_1025 = default;
V @out_1026 = default;
double n_1027 = 0;
if (_self1012.IsNullish) _self1012 = GlobalV;
v_1022 = Call(vOf_74, V.Undef, k_1019);
ph_1023 = Add(PH0_71, ((V)(((Sign(ToNum(a_1020)) * Pow(System.Math.Abs(ToNum(a_1020)), 1.8)) * 0.16))));
ct_1024 = FdLibm.Cos(TH_60);
b_1025 = Lit(ref _sh[112], _ln[112], GetI(REL_69, 0), GetI(REL_69, 1), GetI(REL_69, 2), ((V)(((FdLibm.Sin(ToNum(ph_1023)) * ToNum(v_1022)) * ct_1024))), ((V)(((FdLibm.Cos(ToNum(ph_1023)) * ToNum(v_1022)) * ct_1024))), ((V)((ToNum(v_1022) * FdLibm.Sin(TH_60)))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
@out_1026 = Lit(ref _sh[113], _ln[113], Arr(), Arr(), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)((-1D))), k_1019, a_1020, tL_1021);
n_1027 = Round((LIFE_64 / DT_63));
{
double i_1028 = 0;
i_1028 = 0D;
while (true) {
if (!((i_1028 <= n_1027))) break;
double t_1030 = 0;
t_1030 = (i_1028 * DT_63);
PushC(GetC(@out_1026, "pos", ref _ic1031[96]), ref _mc1032[59], Arr(GetC(b_1025, "x", ref _ic1031[93]), GetC(b_1025, "y", ref _ic1031[94]), GetC(b_1025, "z", ref _ic1031[95])));
Call(stepB_96, V.Undef, b_1025, ((V)(DT_63)), Call(hxAt_79, V.Undef, Add(tL_1021, ((V)((t_1030 * 1000D))))), ((V)(t_1030)), @out_1026);
i_1028++;
}
}
return @out_1026;
return default;
}, 3, "sim", false);
mkBall_115 = Fn((V _self1033, int _argc1034, V layer_1040, V _a1037, V _a1038, V _a1039, V[] _rest1035) => {
V g_1041 = default;
V sh_1042 = default;
V b_1043 = default;
V sm_1044 = default;
V hl_1045 = default;
V fl_1046 = default;
if (_self1033.IsNullish) _self1033 = GlobalV;
g_1041 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, (layer_1040 is var _t1047 && Truthy(_t1047) ? _t1047 : slotH_89));
sh_1042 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[114], _ln[114], ((V)("#2a2034")), ((V)(0.18))), shG_83);
b_1043 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[115], _ln[115], ((V)(10D)), ((V)("url(#ygBall)"))), g_1041);
sm_1044 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], ((V)("none")), ((V)("#7a3410")), ((V)(1.4)), ((V)("round")), ((V)(0.85))), g_1041);
hl_1045 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[117], _ln[117], ((V)("#ffffff")), ((V)(0.35))), g_1041);
fl_1046 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[118], _ln[118], ((V)("none")), ((V)("#ffd84a")), ((V)(2D)), ((V)(0D))), g_1041);
return Lit(ref _sh[119], _ln[119], g_1041, sh_1042, b_1043, sm_1044, hl_1045, fl_1046, GetI(HOLD_68, 0), GetI(HOLD_68, 1), GetI(HOLD_68, 2), ((V)(0D)), tNow_110, ((V)(0D)));
return default;
}, 1, "mkBall", false);
drawBall_116 = Fn((V _self1048, int _argc1049, V o_1055, V t_1056, V _a1053, V _a1054, V[] _rest1050) => {
MC[] _mc1065 = _mc;
IC[] _ic1064 = _ic;
Tup s_1057 = default;
double r_1058 = 0;
V sp_1059 = default;
double c_1060 = 0;
double sn_1061 = 0;
Tup g0_1062 = default;
V hgt_1063 = default;
if (_self1048.IsNullish) _self1048 = GlobalV;
s_1057 = CallT(P_57, V.Undef, GetC(o_1055, "x", ref _ic1064[97]), GetC(o_1055, "y", ref _ic1064[98]), GetC(o_1055, "z", ref _ic1064[99]));
r_1058 = ((BR_44 * ToNum(s_1057.Get(2))) * ToNum((GetC(o_1055, "pop", ref _ic1064[101]).IsNullish ? ((V)(1D)) : GetC(o_1055, "pop", ref _ic1064[100]))));
InvokeC(GetC(o_1055, "b", ref _ic1064[102]), "setAttribute", ref _mc1065[60], ((V)("cx")), Call(r2_20, V.Undef, s_1057.Get(0)));
InvokeC(GetC(o_1055, "b", ref _ic1064[103]), "setAttribute", ref _mc1065[61], ((V)("cy")), Call(r2_20, V.Undef, s_1057.Get(1)));
InvokeC(GetC(o_1055, "b", ref _ic1064[104]), "setAttribute", ref _mc1065[62], ((V)("r")), Call(r2_20, V.Undef, ((V)(r_1058))));
sp_1059 = GetC(o_1055, "spin", ref _ic1064[105]);
c_1060 = FdLibm.Cos(ToNum(sp_1059));
sn_1061 = FdLibm.Sin(ToNum(sp_1059));
InvokeC(GetC(o_1055, "sm", ref _ic1064[106]), "setAttribute", ref _mc1065[63], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1057.Get(0)) - (r_1058 * c_1060)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1057.Get(1)) - (r_1058 * sn_1061)))))).S("L").V(Call(r2_20, V.Undef, Add(s_1057.Get(0), ((V)((r_1058 * c_1060)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1057.Get(1), ((V)((r_1058 * sn_1061)))))).S("M").V(Call(r2_20, V.Undef, Add(s_1057.Get(0), ((V)((r_1058 * sn_1061)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1057.Get(1)) - (r_1058 * c_1060)))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1057.Get(0)) - ((r_1058 * 0.25) * c_1060)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1057.Get(1)) - ((r_1058 * 0.25) * sn_1061)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1057.Get(0)) - (r_1058 * sn_1061)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1057.Get(1), ((V)((r_1058 * c_1060)))))).End())));
InvokeC(GetC(o_1055, "hl", ref _ic1064[107]), "setAttribute", ref _mc1065[64], ((V)("cx")), Call(r2_20, V.Undef, ((V)((ToNum(s_1057.Get(0)) - (r_1058 * 0.35))))));
InvokeC(GetC(o_1055, "hl", ref _ic1064[108]), "setAttribute", ref _mc1065[65], ((V)("cy")), Call(r2_20, V.Undef, ((V)((ToNum(s_1057.Get(1)) - (r_1058 * 0.4))))));
InvokeC(GetC(o_1055, "hl", ref _ic1064[109]), "setAttribute", ref _mc1065[66], ((V)("rx")), Call(r2_20, V.Undef, ((V)((r_1058 * 0.4)))));
InvokeC(GetC(o_1055, "hl", ref _ic1064[110]), "setAttribute", ref _mc1065[67], ((V)("ry")), Call(r2_20, V.Undef, ((V)((r_1058 * 0.25)))));
InvokeC(GetC(o_1055, "fl", ref _ic1064[111]), "setAttribute", ref _mc1065[68], ((V)("cx")), Call(r2_20, V.Undef, s_1057.Get(0)));
InvokeC(GetC(o_1055, "fl", ref _ic1064[112]), "setAttribute", ref _mc1065[69], ((V)("cy")), Call(r2_20, V.Undef, s_1057.Get(1)));
InvokeC(GetC(o_1055, "fl", ref _ic1064[113]), "setAttribute", ref _mc1065[70], ((V)("r")), Call(r2_20, V.Undef, ((V)((r_1058 + 2D)))));
InvokeC(GetC(o_1055, "fl", ref _ic1064[115]), "setAttribute", ref _mc1065[71], ((V)("opacity")), ((V)((Truthy(GetC(o_1055, "fire", ref _ic1064[114])) ? (0.5 + (0.4 * FdLibm.Sin((ToNum(t_1056) / 60D)))) : 0D))));
g0_1062 = CallT(P_57, V.Undef, GetC(o_1055, "x", ref _ic1064[116]), ((V)(0D)), GetC(o_1055, "z", ref _ic1064[117]));
hgt_1063 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(o_1055, "y", ref _ic1064[118])) / 4D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(GetC(o_1055, "sh", ref _ic1064[120]), "setAttribute", ref _mc1065[72], ((V)("cx")), Call(r2_20, V.Undef, Add(g0_1062.Get(0), ((V)((ToNum(GetC(o_1055, "y", ref _ic1064[119])) * 3D))))));
InvokeC(GetC(o_1055, "sh", ref _ic1064[121]), "setAttribute", ref _mc1065[73], ((V)("cy")), Call(r2_20, V.Undef, g0_1062.Get(1)));
InvokeC(GetC(o_1055, "sh", ref _ic1064[122]), "setAttribute", ref _mc1065[74], ((V)("rx")), Call(r2_20, V.Undef, ((V)((((BR_44 * ToNum(g0_1062.Get(2))) * 1.1) * ToNum(hgt_1063))))));
InvokeC(GetC(o_1055, "sh", ref _ic1064[123]), "setAttribute", ref _mc1065[75], ((V)("ry")), Call(r2_20, V.Undef, ((V)((((BR_44 * ToNum(g0_1062.Get(2))) * 0.3) * ToNum(hgt_1063))))));
InvokeC(GetC(o_1055, "sh", ref _ic1064[124]), "setAttribute", ref _mc1065[76], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.2 * ToNum(hgt_1063))))));
return default;
}, 2, "drawBall", false);
pullOf_117 = Fn((V _self1066, int _argc1067, V d_1073, V _a1070, V _a1071, V _a1072, V[] _rest1068) => {
IC[] _ic1075 = _ic;
double len_1074 = 0;
if (_self1066.IsNullish) _self1066 = GlobalV;
len_1074 = Hypot(ToNum(GetC(d_1073, "x", ref _ic1075[125])), ToNum(GetC(d_1073, "y", ref _ic1075[126])));
if ((LtN(GetC(d_1073, "y", ref _ic1075[127]), 6D) || (len_1074 < 16D))) {
return V.Null;
}
return Lit(ref _sh[120], _ln[120], Call(cl_18, V.Undef, ((V)(((len_1074 - 16D) / PULL_62))), ((V)(0D)), ((V)(1D))), Call(cl_18, V.Undef, ((V)((((-ToNum(GetC(d_1073, "x", ref _ic1075[128]))) / Max(60D, ToNum(GetC(d_1073, "y", ref _ic1075[129])))) * 0.9))), ((V)((-1.2))), ((V)(1.2))));
return default;
}, 1, "pullOf", false);
drawPath_118 = Fn((V _self1076, int _argc1077, V S1_1083, V _a1080, V _a1081, V _a1082, V[] _rest1078) => {
MC[] _mc1097 = _mc;
IC[] _ic1088 = _ic;
V ok_1084 = default;
V col_1085 = default;
V end_1086 = default;
Tup c_1087 = default;
if (_self1076.IsNullish) _self1076 = GlobalV;
SetC(pathG_88, "innerHTML", ((V)("")), ref _ic1088[130]);
SetC(bandG_90, "innerHTML", ((V)("")), ref _ic1088[131]);
if ((!(Truthy(S1_1083)) || !(Truthy(aim_111)))) {
return default;
}
ok_1084 = GetC(S1_1083, "scored", ref _ic1088[132]);
col_1085 = ((V)((Truthy(ok_1084) ? "#38d96a" : "#ff4d5e")));
end_1086 = (Truthy(ok_1084) ? Add(GetC(S1_1083, "tScore", ref _ic1088[133]), ((V)(0.14))) : ((V)(Min(1.7, ToNum((GtN(GetC(S1_1083, "tGround", ref _ic1088[135]), 0D) ? GetC(S1_1083, "tGround", ref _ic1088[134]) : ((V)(1.7)))), ToNum(Add(GetI((InvokeC(GetC(S1_1083, "ev", ref _ic1088[136]), "find", ref _mc1097[77], Fn((V _arrowThis1096, int _argc1089, V e_1095, V _a1092, V _a1093, V _a1094, V[] _rest1090) => {
return ((SEqS(GetI(e_1095, 1), "rim") || SEqS(GetI(e_1095, 1), "board")) ? V.True : V.False);
}, 1, "", true)) is var _t1098 && Truthy(_t1098) ? _t1098 : Arr(((V)(9D)))), 0), ((V)(0.35))))))));
{
double t_1099 = 0;
double i_1100 = 0;
t_1099 = 0.03;
i_1100 = 0D;
while (true) {
if (!(Le(((V)(t_1099)), end_1086))) break;
Tup p_1102 = default;
Tup s_1103 = default;
V r_1104 = default;
p_1102 = CallT(posAt_98, V.Undef, S1_1083, ((V)(t_1099)));
s_1103 = CallT(P_57, V.Undef, p_1102.Get(0), p_1102.Get(1), p_1102.Get(2));
r_1104 = Call(cl_18, V.Undef, ((V)(((2.9 * ToNum(s_1103.Get(2))) / 170D))), ((V)(1.4)), ((V)(3.2)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[121], _ln[121], Call(r2_20, V.Undef, s_1103.Get(0)), Call(r2_20, V.Undef, s_1103.Get(1)), Call(r2_20, V.Undef, Add(r_1104, ((V)(1.1)))), ((V)("#1e1430")), ((V)(0.32))), pathG_88);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[122], _ln[122], Call(r2_20, V.Undef, s_1103.Get(0)), Call(r2_20, V.Undef, s_1103.Get(1)), Call(r2_20, V.Undef, r_1104), col_1085), pathG_88);
t_1099 = (t_1099 + (1D / 30D));
i_1100++;
}
}
c_1087 = CallT(P_57, V.Undef, Call(hxAt_79, V.Undef, Add(GetC(S1_1083, "tL", ref _ic1088[137]), ((V)((ToNum(GetC(S1_1083, "tScore", ref _ic1088[138])) * 1000D))))), ((V)(RY_47)), ((V)(RZ_48)));
if (Truthy(ok_1084)) {
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[123], _ln[123], Call(r2_20, V.Undef, c_1087.Get(0)), Call(r2_20, V.Undef, c_1087.Get(1)), Call(r2_20, V.Undef, ((V)(((RR_45 * ToNum(c_1087.Get(2))) + 4D)))), Call(r2_20, V.Undef, ((V)((((RR_45 * ToNum(c_1087.Get(2))) * 0.3) + 3D)))), ((V)("none")), col_1085, ((V)(2.4)), ((V)(0.9))), pathG_88);
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(aim_111, "x0", ref _ic1088[139]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_111, "y0", ref _ic1088[140]))).S("L").V(Call(r2_20, V.Undef, GetC(aim_111, "x", ref _ic1088[141]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_111, "y", ref _ic1088[142]))).End())), ((V)("#ffffff")), ((V)(3D)), ((V)("2 6")), ((V)("round")), ((V)(0.8))), bandG_90);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[125], _ln[125], Call(r2_20, V.Undef, GetC(aim_111, "x0", ref _ic1088[143])), Call(r2_20, V.Undef, GetC(aim_111, "y0", ref _ic1088[144])), ((V)(6D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.85))), bandG_90);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[126], _ln[126], Call(r2_20, V.Undef, GetC(aim_111, "x", ref _ic1088[145])), Call(r2_20, V.Undef, GetC(aim_111, "y", ref _ic1088[146])), ((V)(9D)), col_1085, ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), bandG_90);
return default;
}, 1, "drawPath", false);
release_119 = Fn((V _self1105, int _argc1106, V k_1112, V a_1113, V S0_1114, V _a1111, V[] _rest1107) => {
MC[] _mc1120 = _mc;
IC[] _ic1118 = _ic;
V tL_1115 = default;
V S1_1116 = default;
if (_self1105.IsNullish) _self1105 = GlobalV;
if (Truthy(((!(Truthy(held_103)) ? V.True : V.False) is var _t1117 && Truthy(_t1117) ? _t1117 : thr_112))) {
return default;
}
tL_1115 = (Truthy(S0_1114) ? GetC(S0_1114, "tL", ref _ic1118[147]) : Add(tNow_110, ((V)(THROW_61))));
S1_1116 = (Truthy((S0_1114 is var _t1119 && !Truthy(_t1119) ? _t1119 : ((System.Math.Abs((ToNum(GetC(S0_1114, "tL", ref _ic1118[148])) - ToNum(tL_1115))) < 1D) ? V.True : V.False))) ? S0_1114 : Call(sim_97, V.Undef, k_1112, a_1113, tL_1115));
thr_112 = Lit(ref _sh[127], _ln[127], tNow_110, tL_1115, k_1112, a_1113, S1_1116, Arr(GetC(held_103, "x", ref _ic1118[149]), GetC(held_103, "y", ref _ic1118[150]), GetC(held_103, "z", ref _ic1118[151])));
aim_111 = V.Null;
Call(drawPath_118, V.Undef, V.Null);
InvokeC(SFX_21, "whoosh", ref _mc1120[78]);
return default;
}, 3, "release", false);
launch_120 = Fn((V _self1121, int _argc1122, V _a1124, V _a1125, V _a1126, V _a1127, V[] _rest1123) => {
MC[] _mc1130 = _mc;
IC[] _ic1129 = _ic;
V b_1128 = default;
if (_self1121.IsNullish) _self1121 = GlobalV;
b_1128 = held_103;
held_103 = V.Null;
SetC(b_1128, "S", GetC(thr_112, "S", ref _ic1129[152]), ref _ic1129[153]);
SetC(b_1128, "tl", GetC(thr_112, "tL", ref _ic1129[154]), ref _ic1129[155]);
SetC(b_1128, "fired", ((V)(0D)), ref _ic1129[156]);
SetC(b_1128, "fire", ((V)(((fire_106 > 0D) ? 1D : 0D))), ref _ic1129[157]);
SetC(b_1128, "missed", ((V)(0D)), ref _ic1129[158]);
PushC(balls_102, ref _mc1130[79], b_1128);
lastThrow_113 = Lit(ref _sh[128], _ln[128], GetC(thr_112, "tL", ref _ic1129[159]), GetC(thr_112, "k", ref _ic1129[160]));
thr_112 = V.Null;
nextAt_104 = Add(tNow_110, ((V)(640D)));
return default;
}, 0, "launch", false);
basket_121 = Fn((V _self1131, int _argc1132, V b_1138, V _a1135, V _a1136, V _a1137, V[] _rest1133) => {
MC[] _mc1143 = _mc;
IC[] _ic1142 = _ic;
V sw_1139 = default;
double pts_1140 = 0;
Tup c_1141 = default;
if (_self1131.IsNullish) _self1131 = GlobalV;
made_109++;
if ((++atSpot_127 >= 3D)) {
wantMove_128 = (true ? V.True : V.False);
}
sw_1139 = GetC(GetC(b_1138, "S", ref _ic1142[161]), "swish", ref _ic1142[162]);
streak_105++;
if (((streak_105 >= 3D) && !(NumTruthy(fire_106)))) {
fire_106 = 1D;
Invoke(ctx_37, "toast", ((V)("On fire!")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.34))), ((V)("#ffb03a")), (true ? V.True : V.False));
InvokeC(SFX_21, "win", ref _mc1143[80]);
}
pts_1140 = ((Truthy(sw_1139) ? 3D : 2D) * (NumTruthy(fire_106) ? 2D : 1D));
c_1141 = CallT(P_57, V.Undef, hx_91, ((V)(RY_47)), ((V)(RZ_48)));
Invoke(ctx_37, "add", ((V)(pts_1140)), c_1141.Get(0), ((V)((ToNum(c_1141.Get(1)) - 30D))), ((V)(JsStrBuf.Begin().S((Truthy(sw_1139) ? "Swish! +" : "+")).N(pts_1140).End())), ((V)((Truthy(sw_1139) ? "#8fe0ff" : "#ffffff"))));
Invoke(ctx_37, "burst", c_1141.Get(0), Add(c_1141.Get(1), ((V)(8D))), ((V)("confetti")), ((V)(14D)), Lit(ref _sh[129], _ln[129], ((V)(120D)), ((V)(0.9))));
netSw_92 = 1D;
netAt_93 = tNow_110;
cheerT_107 = tNow_110;
InvokeC(SFX_21, "swish", ref _mc1143[81]);
Call(GV("setTimeout", ref _ic1142[165]), V.Undef, GetC(SFX_21, "score", ref _ic1142[164]), ((V)(80D)));
if (Truthy((GetC(ctx_37, "addTime", ref _ic1142[166]) is var _t1144 && !Truthy(_t1144) ? _t1144 : GetC(ctx_37, "playing", ref _ic1142[167])))) {
InvokeC(ctx_37, "addTime", ref _mc1143[82], ((V)(10D)));
InvokeC(ctx_37, "toast", ref _mc1143[83], ((V)("+10s")), ((V)((ToNum(W_40) - 64D))), ((V)(78D)), ((V)("#9dffb0")));
}
return default;
}, 1, "basket", false);
missed_122 = Fn((V _self1145, int _argc1146, V _a1148, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
MC[] _mc1152 = _mc;
if (_self1145.IsNullish) _self1145 = GlobalV;
missT_108 = tNow_110;
if (NumTruthy(streak_105)) {
streak_105 = 0D;
if (NumTruthy(fire_106)) {
fire_106 = 0D;
InvokeC(ctx_37, "toast", ref _mc1152[84], ((V)("Fire out")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.34))), ((V)("#ffffff")));
}
}
return default;
}, 0, "missed", false);
schedule_123 = Fn((V _self1153, int _argc1154, V _a1156, V _a1157, V _a1158, V _a1159, V[] _rest1155) => {
MC[] _mc1170 = _mc;
IC[] _ic1171 = _ic;
V busyTo_1160 = default;
if (_self1153.IsNullish) _self1153 = GlobalV;
busyTo_1160 = Add(InvokeSpread(GV("Math", ref _ic1171[170]), "max", new ArrBuilder().Add(tNow_110).Spread(InvokeC(balls_102, "map", ref _mc1170[85], Fn((V _arrowThis1168, int _argc1161, V b_1167, V _a1164, V _a1165, V _a1166, V[] _rest1162) => {
IC[] _ic1169 = _ic;
return Add(GetC(b_1167, "tl", ref _ic1169[168]), ((V)(2400D)));
}, 1, "", true))).Add((Truthy(thr_112) ? Add(GetC(thr_112, "tL", ref _ic1171[169]), ((V)(2400D))) : ((V)(0D)))).Add((Truthy(aim_111) ? Add(Add(tNow_110, ((V)(THROW_61))), ((V)(2400D))) : ((V)(0D)))).V), ((V)(300D)));
if (((GeN(GetC(ctx_37, "score", ref _ic1171[171]), 20D) && SEqN(GetC(M_78, "t1", ref _ic1171[172]), double.PositiveInfinity)) && !(Truthy(GetC(api_138, "_still", ref _ic1171[173]))))) {
SetC(M_78, "t1", busyTo_1160, ref _ic1171[174]);
Call(GV("setTimeout", ref _ic1171[179]), V.Undef, Fn((V _arrowThis1187, int _argc1181, V _a1183, V _a1184, V _a1185, V _a1186, V[] _rest1182) => {
MC[] _mc1189 = _mc;
IC[] _ic1188 = _ic;
if (Truthy(GetC(ctx_37, "playing", ref _ic1188[177]))) {
InvokeC(ctx_37, "toast", ref _mc1189[87], ((V)("The hoop moves!")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.34))), ((V)("#ffe36e")));
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(M_78, "t1", ref _ic1171[178])) - ToNum(tNow_110))))));
}
if (((GeN(GetC(ctx_37, "score", ref _ic1171[180]), 50D) && LtN(GetC(M_78, "t1", ref _ic1171[181]), double.PositiveInfinity)) && SEqN(GetC(M_78, "t2", ref _ic1171[182]), double.PositiveInfinity))) {
SetC(M_78, "t2", ((V)(Max(ToNum(busyTo_1160), ToNum(Add(GetC(M_78, "t1", ref _ic1171[183]), ((V)(1500D))))))), ref _ic1171[184]);
}
return default;
}, 0, "schedule", false);
place_132 = Fn((V _self1190, int _argc1191, V el_1197, V a_1198, V d_1199, V _a1196, V[] _rest1192) => {
IC[] _ic1200 = _ic;
if (_self1190.IsNullish) _self1190 = GlobalV;
SetC(GetC(el_1197, "style", ref _ic1200[185]), "transformOrigin", ((V)(JsStrBuf.Begin().S("50% ").V(Call(r2_20, V.Undef, ((V)(((166D / ToNum(H_41)) * 100D))))).S("%").End())), ref _ic1200[186]);
SetC(GetC(el_1197, "style", ref _ic1200[189]), "transform", ((V)(JsStrBuf.Begin().S("translateX(").V(Call(r2_20, V.Undef, ((V)((((H1201(ToNum(GetC(V_54, "a", ref _ic1200[187]))) - H1201(ToNum(a_1198))) / ToNum(W_40)) * 100D))))).S("%) scale(").V(Call(r2_20, V.Undef, ((V)((ToNum(Call(scD_131, V.Undef, GetC(V_54, "d", ref _ic1200[188]))) / ToNum(Call(scD_131, V.Undef, d_1199))))))).S(")").End())), ref _ic1200[190]);
return default;
}, 3, "place", false);
startMove_133 = Fn((V _self1203, int _argc1204, V t_1210, V _a1207, V _a1208, V _a1209, V[] _rest1205) => {
MC[] _mc1230 = _mc;
IC[] _ic1231 = _ic;
double to_1211 = 0;
V a1_1212 = default;
V d1_1213 = default;
V sa_1214 = default;
V sd_1215 = default;
if (_self1203.IsNullish) _self1203 = GlobalV;
to_1211 = ((spot_126 + 1D) % ToNum(GetLen(SPOTS_124)));
{ V _t1216 = GetIdx(SPOTS_124, to_1211);
{ V _t1217 = ListOf(_t1216);
{ V _t1218 = GetIdx(_t1217, 0D);
a1_1212 = _t1218; }
{ V _t1219 = GetIdx(_t1217, 1D);
d1_1213 = _t1219; }
} }
InvokeC(balls_102, "forEach", ref _mc1230[90], Fn((V _arrowThis1227, int _argc1220, V b_1226, V _a1223, V _a1224, V _a1225, V[] _rest1221) => {
MC[] _mc1229 = _mc;
IC[] _ic1228 = _ic;
InvokeC(GetC(b_1226, "g", ref _ic1228[191]), "remove", ref _mc1229[88]);
InvokeC(GetC(b_1226, "sh", ref _ic1228[192]), "remove", ref _mc1229[89]);
return default;
}, 1, "", true));
balls_102 = Arr();
mv_129 = Lit(ref _sh[130], _ln[130], t_1210, GetC(V_54, "a", ref _ic1231[193]), GetC(V_54, "d", ref _ic1231[194]), a1_1212, d1_1213, ((V)(Sign((ToNum(a1_1212) - ToNum(GetC(V_54, "a", ref _ic1231[195])))))), court_81, ((V)(0D)));
spot_126 = to_1211;
atSpot_127 = 0D;
wantMove_128 = (false ? V.True : V.False);
sa_1214 = GetC(V_54, "a", ref _ic1231[196]);
sd_1215 = GetC(V_54, "d", ref _ic1231[197]);
Call(setView_73, V.Undef, a1_1212, d1_1213);
court_81 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[131], _ln[131], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_40).S(" ").V(H_41).End())), ((V)("yg-layer")), ((V)("none")), ((V)("overflow:visible"))));
InvokeC(GetC(bg_38, "parentNode", ref _ic1231[198]), "insertBefore", ref _mc1230[91], court_81, bg_38);
Call(drawCourt_82, V.Undef, court_81);
Call(setView_73, V.Undef, sa_1214, sd_1215);
SetC(GetC(court_81, "style", ref _ic1231[199]), "opacity", ((V)(0D)), ref _ic1231[200]);
if (Truthy((GetC(ctx_37, "addTime", ref _ic1231[201]) is var _t1232 && !Truthy(_t1232) ? _t1232 : GetC(ctx_37, "playing", ref _ic1231[202])))) {
InvokeC(ctx_37, "addTime", ref _mc1230[92], ((V)((MOVE_125 / 1000D))));
}
InvokeC(ctx_37, "toast", ref _mc1230[93], ((V)("New spot!")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.6))), ((V)("#ffe36e")));
return default;
}, 1, "startMove", false);
stepMove_134 = Fn((V _self1233, int _argc1234, V t_1240, V _a1237, V _a1238, V _a1239, V[] _rest1235) => {
MC[] _mc1245 = _mc;
IC[] _ic1244 = _ic;
V u_1241 = default;
V e_1242 = default;
V f_1243 = default;
if (_self1233.IsNullish) _self1233 = GlobalV;
if (!(Truthy(mv_129))) {
return default;
}
u_1241 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1240) - ToNum(GetC(mv_129, "t0", ref _ic1244[203]))) / MOVE_125))), ((V)(0D)), ((V)(1D)));
e_1242 = Call(SM_65, V.Undef, u_1241);
f_1243 = Call(SM_65, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(u_1241) - 0.15) / 0.6))), ((V)(0D)), ((V)(1D))));
Call(setView_73, V.Undef, Call(lerp_19, V.Undef, GetC(mv_129, "a0", ref _ic1244[204]), GetC(mv_129, "a1", ref _ic1244[205]), e_1242), Call(lerp_19, V.Undef, GetC(mv_129, "d0", ref _ic1244[206]), GetC(mv_129, "d1", ref _ic1244[207]), e_1242));
lastHx_94 = V.Null;
Call(place_132, V.Undef, GetC(mv_129, "old", ref _ic1244[208]), GetC(mv_129, "a0", ref _ic1244[209]), GetC(mv_129, "d0", ref _ic1244[210]));
SetC(GetC(GetC(mv_129, "old", ref _ic1244[211]), "style", ref _ic1244[212]), "opacity", Call(r2_20, V.Undef, ((V)((1D - ToNum(f_1243))))), ref _ic1244[213]);
Call(place_132, V.Undef, court_81, GetC(mv_129, "a1", ref _ic1244[214]), GetC(mv_129, "d1", ref _ic1244[215]));
SetC(GetC(court_81, "style", ref _ic1244[216]), "opacity", Call(r2_20, V.Undef, f_1243), ref _ic1244[217]);
if (GeN(u_1241, 1D)) {
InvokeC(GetC(mv_129, "old", ref _ic1244[218]), "remove", ref _mc1245[94]);
SetC(GetC(court_81, "style", ref _ic1244[219]), "transform", ((V)("")), ref _ic1244[220]);
SetC(GetC(court_81, "style", ref _ic1244[221]), "opacity", ((V)("")), ref _ic1244[222]);
mv_129 = V.Null;
}
return default;
}, 1, "stepMove", false);
goSpot_135 = Fn((V _self1246, int _argc1247, V i_1253, V _a1250, V _a1251, V _a1252, V[] _rest1248) => {
MC[] _mc1257 = _mc;
IC[] _ic1256 = _ic;
V a_1254 = default;
V d_1255 = default;
if (_self1246.IsNullish) _self1246 = GlobalV;
if (Truthy(mv_129)) {
InvokeC(GetC(mv_129, "old", ref _ic1256[223]), "remove", ref _mc1257[95]);
mv_129 = V.Null;
}
spot_126 = (ToNum(i_1253) % ToNum(GetLen(SPOTS_124)));
atSpot_127 = 0D;
wantMove_128 = (false ? V.True : V.False);
{ V _t1258 = GetIdx(SPOTS_124, spot_126);
{ V _t1259 = ListOf(_t1258);
{ V _t1260 = GetIdx(_t1259, 0D);
a_1254 = _t1260; }
{ V _t1261 = GetIdx(_t1259, 1D);
d_1255 = _t1261; }
} }
if ((SEq(a_1254, GetC(V_54, "a", ref _ic1256[224])) && SEq(d_1255, GetC(V_54, "d", ref _ic1256[225])))) {
return default;
}
Call(setView_73, V.Undef, a_1254, d_1255);
lastHx_94 = V.Null;
SetC(court_81, "innerHTML", ((V)("")), ref _ic1256[226]);
SetC(GetC(court_81, "style", ref _ic1256[227]), "transform", ((V)("")), ref _ic1256[228]);
SetC(GetC(court_81, "style", ref _ic1256[229]), "opacity", ((V)("")), ref _ic1256[230]);
Call(drawCourt_82, V.Undef, court_81);
return default;
}, 1, "goSpot", false);
poseMe_136 = Fn((V _self1262, int _argc1263, V t_1269, V _a1266, V _a1267, V _a1268, V[] _rest1264) => {
MC[] _mc1293 = _mc;
IC[] _ic1277 = _ic;
V E_1270 = default;
double tc_1271 = 0;
double tm_1272 = 0;
double yw_1273 = 0;
if (_self1262.IsNullish) _self1262 = GlobalV;
E_1270 = Lit(ref _sh[132], _ln[132], ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
if (Truthy(thr_112)) {
V u_1274 = default;
V k_1275 = default;
V w_1276 = default;
u_1274 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1269) - ToNum(GetC(thr_112, "t0", ref _ic1277[231]))) / Max(1D, (ToNum(GetC(thr_112, "tL", ref _ic1277[232])) - ToNum(GetC(thr_112, "t0", ref _ic1277[233]))))))), ((V)(0D)), ((V)(1D)));
k_1275 = GetC(thr_112, "k", ref _ic1277[234]);
w_1276 = Lit(ref _sh[133], _ln[133], ((V)((128D - (34D * ToNum(k_1275))))), ((V)((128D - (34D * ToNum(k_1275))))), ((V)(((-1.6) * ToNum(k_1275)))), ((V)((0.12 * ToNum(k_1275)))));
E_1270 = Lit(ref _sh[134], _ln[134], Call(lerp_19, V.Undef, GetC(w_1276, "armL", ref _ic1277[235]), ((V)(172D)), ((V)(H1278(ToNum(u_1274))))), Call(lerp_19, V.Undef, GetC(w_1276, "armR", ref _ic1277[236]), ((V)(172D)), ((V)(H1278(ToNum(u_1274))))), Call(lerp_19, V.Undef, GetC(w_1276, "lift", ref _ic1277[237]), ((V)(7D)), ((V)(H1278(ToNum(u_1274))))), Call(lerp_19, V.Undef, GetC(w_1276, "sq", ref _ic1277[238]), ((V)((-0.1))), ((V)(H1278(ToNum(u_1274))))), ((V)(((ToNum(GetC(thr_112, "a", ref _ic1277[239])) * 6D) * (1D - ToNum(u_1274))))), ((V)(0D)));
} else {
if (Truthy((lastThrow_113 is var _t1280 && !Truthy(_t1280) ? _t1280 : (((ToNum(t_1269) - ToNum(GetC(lastThrow_113, "tL", ref _ic1277[240]))) < 900D) ? V.True : V.False)))) {
double tt_1281 = 0;
double up_1282 = 0;
tt_1281 = (ToNum(t_1269) - ToNum(GetC(lastThrow_113, "tL", ref _ic1277[241])));
up_1282 = ((tt_1281 < 360D) ? 1D : (1D - ToNum(Call(SM_65, V.Undef, ((V)(((tt_1281 - 360D) / 360D)))))));
SetC(E_1270, "armL", SetC(E_1270, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(172D)), ((V)(up_1282))), ref _ic1277[242]), ref _ic1277[243]);
SetC(E_1270, "lift", ((V)(((tt_1281 < 380D) ? ((7D + (FdLibm.Sin((Min(1D, (tt_1281 / 380D)) * System.Math.PI)) * 5D)) - (7D * ToNum(Call(SM_65, V.Undef, ((V)((tt_1281 / 380D))))))) : 0D))), ref _ic1277[244]);
SetC(E_1270, "sq", ((V)(((tt_1281 < 380D) ? ((-0.1) * (1D - (tt_1281 / 380D))) : (0.08 * FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)(((tt_1281 - 380D) / 260D))), ((V)(0D)), ((V)(1D)))) * System.Math.PI)))))), ref _ic1277[245]);
}
}
if (Truthy((held_103 is var _t1283 && !Truthy(_t1283) ? _t1283 : (!(Truthy(thr_112)) ? V.True : V.False)))) {
V k_1284 = default;
V kk_1285 = default;
V born_1286 = default;
k_1284 = (Truthy((aim_111 is var _t1287 && !Truthy(_t1287) ? _t1287 : GetC(aim_111, "p", ref _ic1277[248]))) ? GetC(GetC(aim_111, "p", ref _ic1277[246]), "k", ref _ic1277[247]) : ((V)(0D)));
kk_1285 = SetC(held_103, "kk", Call(lerp_19, V.Undef, (GetC(held_103, "kk", ref _ic1277[249]) is var _t1288 && Truthy(_t1288) ? _t1288 : ((V)(0D))), k_1284, ((V)(0.35))), ref _ic1277[250]);
born_1286 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1269) - ToNum(GetC(held_103, "born", ref _ic1277[251]))) / 260D))), ((V)(0D)), ((V)(1D)));
SetC(E_1270, "armL", Call(lerp_19, V.Undef, GetC(E_1270, "armL", ref _ic1277[252]), ((V)((128D - (34D * ToNum(kk_1285))))), born_1286), ref _ic1277[253]);
SetC(E_1270, "armR", Call(lerp_19, V.Undef, GetC(E_1270, "armR", ref _ic1277[254]), ((V)((128D - (34D * ToNum(kk_1285))))), born_1286), ref _ic1277[255]);
OpSetC(E_1270, "sq", 0, ((V)((0.12 * ToNum(kk_1285)))), ref _ic1277[256]);
OpSetC(E_1270, "lift", 0, ((V)(((-1.6) * ToNum(kk_1285)))), ref _ic1277[257]);
OpSetC(E_1270, "tilt", 0, ((V)((Truthy((aim_111 is var _t1289 && !Truthy(_t1289) ? _t1289 : GetC(aim_111, "p", ref _ic1277[260]))) ? ((ToNum(GetC(GetC(aim_111, "p", ref _ic1277[258]), "a", ref _ic1277[259])) * 6D) * ToNum(kk_1285)) : 0D))), ref _ic1277[261]);
}
tc_1271 = (ToNum(t_1269) - ToNum(cheerT_107));
if ((tc_1271 < 700D)) {
double u_1290 = 0;
double s_1291 = 0;
u_1290 = (tc_1271 / 700D);
s_1291 = FdLibm.Sin((u_1290 * System.Math.PI));
OpSetC(E_1270, "lift", 0, ((V)((s_1291 * 9D))), ref _ic1277[262]);
SetC(E_1270, "armL", Call(lerp_19, V.Undef, GetC(E_1270, "armL", ref _ic1277[263]), ((V)((150D + (20D * FdLibm.Sin((tc_1271 / 60D)))))), ((V)(s_1291))), ref _ic1277[264]);
SetC(E_1270, "armR", Call(lerp_19, V.Undef, GetC(E_1270, "armR", ref _ic1277[265]), ((V)((150D - (20D * FdLibm.Sin((tc_1271 / 60D)))))), ((V)(s_1291))), ref _ic1277[266]);
SetC(E_1270, "smile", ((V)(s_1291)), ref _ic1277[267]);
}
tm_1272 = (ToNum(t_1269) - ToNum(missT_108));
if (((tm_1272 < 600D) && (tc_1271 > 700D))) {
double s_1292 = 0;
s_1292 = FdLibm.Sin(((tm_1272 / 600D) * System.Math.PI));
OpSetC(E_1270, "sq", 0, ((V)((0.05 * s_1292))), ref _ic1277[268]);
OpSetC(E_1270, "armL", 1, ((V)((14D * s_1292))), ref _ic1277[269]);
OpSetC(E_1270, "armR", 1, ((V)((14D * s_1292))), ref _ic1277[270]);
}
InvokeC(me_99, "pose", ref _mc1293[96], E_1270);
yw_1273 = (((180D - ((ToNum(Add(PH0_71, GetC(V_54, "a", ref _ic1277[271]))) * 57.3) * 0.8)) + (FdLibm.Sin((ToNum(t_1269) / 900D)) * 4D)) + (ToNum(GetC(E_1270, "tilt", ref _ic1277[272])) * 0.6));
if (Truthy(mv_129)) {
V u_1294 = default;
double w_1295 = 0;
u_1294 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1269) - ToNum(GetC(mv_129, "t0", ref _ic1277[273]))) / MOVE_125))), ((V)(0D)), ((V)(1D)));
w_1295 = FdLibm.Sin((System.Math.PI * ToNum(u_1294)));
yw_1273 = (yw_1273 - ((ToNum(GetC(mv_129, "dir", ref _ic1277[274])) * 72D) * w_1295));
InvokeC(me_99, "walk", ref _mc1293[97], ((V)((ToNum(t_1269) - ToNum((GetC(mv_129, "lt", ref _ic1277[275]) is var _t1296 && Truthy(_t1296) ? _t1296 : t_1269))))), ((V)((0.4 + (0.6 * w_1295)))), ((V)(0D)));
SetC(mv_129, "lt", t_1269, ref _ic1277[276]);
}
InvokeC(me_99, "yaw", ref _mc1293[98], ((V)(yw_1273)));
return default;
}, 1, "poseMe", false);
pawsAt_137 = FnTup((V _self1297, int _argc1298, V _a1300, V _a1301, V _a1302, V _a1303, V[] _rest1299) => {
IC[] _ic1313 = _ic;
V I_1304 = default;
V L_1305 = default;
V R_1306 = default;
V sz_1307 = default;
double sx_1308 = 0;
double sy_1309 = 0;
V zc_1310 = default;
Tup p0_1311 = default;
Tup w_1312 = default;
if (_self1297.IsNullish) _self1297 = GlobalV;
I_1304 = GetC(me_99, "I", ref _ic1313[277]);
L_1305 = ((I_1304 is var _t1314 && !Truthy(_t1314) ? _t1314 : GetC(I_1304, "W", ref _ic1313[278])) is var _t1315 && !Truthy(_t1315) ? _t1315 : GetC(GetC(I_1304, "W", ref _ic1313[279]), "pawL", ref _ic1313[280]));
R_1306 = ((I_1304 is var _t1316 && !Truthy(_t1316) ? _t1316 : GetC(I_1304, "W", ref _ic1313[281])) is var _t1317 && !Truthy(_t1317) ? _t1317 : GetC(GetC(I_1304, "W", ref _ic1313[282]), "pawR", ref _ic1313[283]));
if (((!(Truthy(L_1305)) || !(Truthy(R_1306))) || !(IsFiniteV(Add(Add(Add(GetI(L_1305, 0), GetI(L_1305, 1)), GetI(R_1306, 0)), GetI(R_1306, 1)))))) {
return Tup.Of(V.Null);
}
sz_1307 = GetC(me_99, "size", ref _ic1313[284]);
sx_1308 = ((ToNum(GetC(me_99, "x", ref _ic1313[285])) - (ToNum(sz_1307) / 2D)) + ((ToNum(Add(GetI(L_1305, 0), GetI(R_1306, 0))) / 200D) * ToNum(sz_1307)));
sy_1309 = ((ToNum(GetC(me_99, "y", ref _ic1313[286])) - (ToNum(sz_1307) * 0.93)) + ((ToNum(Add(GetI(L_1305, 1), GetI(R_1306, 1))) / 200D) * ToNum(sz_1307)));
zc_1310 = CallT(toC_55, V.Undef, GetI(HOLD_68, 0), GetI(HOLD_68, 2)).Get(1);
p0_1311 = CallT(P0_42, V.Undef, ((V)(0D)), ((V)(0D)), zc_1310);
w_1312 = CallT(fromC_56, V.Undef, ((V)(((sx_1308 - ToNum(p0_1311.Get(0))) / ToNum(p0_1311.Get(2))))), zc_1310);
return new Tup(w_1312.Get(0), ((V)((((ToNum(p0_1311.Get(1)) - sy_1309) / ToNum(p0_1311.Get(2))) + (BR_44 * 0.3)))), w_1312.Get(1));
return default;
}, 0, "pawsAt", false);
{ V _t1318 = ctx_37;
if (_t1318.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1318));
{ V _t1319 = Get(_t1318, "bg");
bg_38 = _t1319; }
{ V _t1320 = Get(_t1318, "fg");
fg_39 = _t1320; }
{ V _t1321 = Get(_t1318, "W");
W_40 = _t1321; }
{ V _t1322 = Get(_t1318, "H");
H_41 = _t1322; } }
P0_42 = InvokeC(YG_16, "cam", ref _mc1323[99], ((V)(2.4)), ((V)(1.9)), ((V)(166D)), ((V)(112D)));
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
toC_55 = FnTup((V _arrowThis1332, int _argc1324, V x_1330, V z_1331, V _a1328, V _a1329, V[] _rest1325) => {
IC[] _ic1334 = _ic;
double dz_1333 = 0;
dz_1333 = (ToNum(z_1331) - RZ_48);
return new Tup(((V)(((ToNum(x_1330) * ToNum(GetC(V_54, "c", ref _ic1334[287]))) + (dz_1333 * ToNum(GetC(V_54, "s", ref _ic1334[288])))))), ((V)((((ToNum(Add(((V)(RZ_48)), GetC(V_54, "d", ref _ic1334[289]))) - D0_53) - (ToNum(x_1330) * ToNum(GetC(V_54, "s", ref _ic1334[290])))) + (dz_1333 * ToNum(GetC(V_54, "c", ref _ic1334[291])))))));
return default;
}, 2, "", true);
fromC_56 = FnTup((V _arrowThis1343, int _argc1335, V x_1341, V z_1342, V _a1339, V _a1340, V[] _rest1336) => {
IC[] _ic1345 = _ic;
double zr_1344 = 0;
zr_1344 = (((ToNum(z_1342) - RZ_48) - ToNum(GetC(V_54, "d", ref _ic1345[292]))) + D0_53);
return new Tup(((V)(((ToNum(x_1341) * ToNum(GetC(V_54, "c", ref _ic1345[293]))) - (zr_1344 * ToNum(GetC(V_54, "s", ref _ic1345[294])))))), ((V)(((RZ_48 + (ToNum(x_1341) * ToNum(GetC(V_54, "s", ref _ic1345[295])))) + (zr_1344 * ToNum(GetC(V_54, "c", ref _ic1345[296])))))));
return default;
}, 2, "", true);
P_57 = Fn((V _arrowThis1355, int _argc1346, V x_1352, V y_1353, V z_1354, V _a1351, V[] _rest1347) => {
Tup c_1356 = default;
c_1356 = CallT(toC_55, V.Undef, x_1352, z_1354);
return Call(P0_42, V.Undef, c_1356.Get(0), y_1353, c_1356.Get(1));
return default;
}, 3, "", true);
FZ_58 = 0.95;
PX_59 = 0D;
TH_60 = ((62D * System.Math.PI) / 180D);
THROW_61 = 120D;
PULL_62 = 95D;
DT_63 = (1D / 240D);
LIFE_64 = 3.2;
SM_65 = GetC(YG_16, "SM", ref _ic1357[297]);
eo_66 = Fn((V _arrowThis1364, int _argc1358, V u_1279, V _a1361, V _a1362, V _a1363, V[] _rest1359) => {
return ((V)((1D - ((1D - ToNum(u_1279)) * (1D - ToNum(u_1279))))));
}, 1, "", true);
ei_67 = Fn((V _arrowThis1372, int _argc1365, V u_1371, V _a1368, V _a1369, V _a1370, V[] _rest1366) => {
return ((V)((ToNum(u_1371) * ToNum(u_1371))));
}, 1, "", true);
HOLD_68 = V.Undef;
REL_69 = V.Undef;
L0_70 = V.Undef;
PH0_71 = V.Undef;
vMid_72 = V.Undef;
Call(setView_73, V.Undef, ((V)(0D)), ((V)(D0_53)));
vOf_74 = Fn((V _arrowThis1380, int _argc1373, V k_1379, V _a1376, V _a1377, V _a1378, V[] _rest1374) => {
return ((V)((ToNum(vMid_72) * (0.94 + (0.12 * ToNum(k_1379))))));
}, 1, "", true);
AMP_75 = 0.75;
W1_76 = 0.9;
W2_77 = 1.35;
M_78 = Lit(ref _sh[136], _ln[136], ((V)(double.PositiveInfinity)), ((V)(double.PositiveInfinity)));
hxAt_79 = Fn((V _arrowThis1388, int _argc1381, V t_1387, V _a1384, V _a1385, V _a1386, V[] _rest1382) => {
IC[] _ic1391 = _ic;
double a_1389 = 0;
double ph_1390 = 0;
if (Truthy((GetC(api_138, "_still", ref _ic1391[298]) is var _t1392 && Truthy(_t1392) ? _t1392 : (Le(t_1387, GetC(M_78, "t1", ref _ic1391[299])) ? V.True : V.False)))) {
return ((V)(0D));
}
a_1389 = (AMP_75 * Min(1D, ((ToNum(t_1387) - ToNum(GetC(M_78, "t1", ref _ic1391[300]))) / 1500D)));
ph_1390 = (Le(t_1387, GetC(M_78, "t2", ref _ic1391[305])) ? (((ToNum(t_1387) - ToNum(GetC(M_78, "t1", ref _ic1391[301]))) / 1000D) * W1_76) : ((((ToNum(GetC(M_78, "t2", ref _ic1391[302])) - ToNum(GetC(M_78, "t1", ref _ic1391[303]))) / 1000D) * W1_76) + (((ToNum(t_1387) - ToNum(GetC(M_78, "t2", ref _ic1391[304]))) / 1000D) * W2_77)));
return ((V)((FdLibm.Sin(ph_1390) * a_1389)));
return default;
}, 1, "", true);
courtN_80 = 0D;
court_81 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[137], _ln[137], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_40).S(" ").V(H_41).End())), ((V)("yg-layer")), ((V)("none")), ((V)("overflow:visible"))));
InvokeC(GetC(bg_38, "parentNode", ref _ic1357[306]), "insertBefore", ref _mc1323[100], court_81, bg_38);
Call(drawCourt_82, V.Undef, court_81);
shG_83 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
hoopG_84 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
backG_85 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_84);
slotB_86 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_84);
frontG_87 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_84);
pathG_88 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
slotH_89 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
bandG_90 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_39);
{
V d_1393 = default;
d_1393 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_38);
SetC(d_1393, "innerHTML", ((V)(string.Concat("<linearGradient id=\"hcPole\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#2c2c36\"/><stop offset=\"0.45\" stop-color=\"#6a6a7a\"/><stop offset=\"1\" stop-color=\"#2c2c36\"/></linearGradient>", "<linearGradient id=\"hcPad\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#1f4fa8\"/><stop offset=\"0.45\" stop-color=\"#3f7fe0\"/><stop offset=\"1\" stop-color=\"#1f4fa8\"/></linearGradient>", "<linearGradient id=\"hcBoard\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.92\"/><stop offset=\"1\" stop-color=\"#d9ecf8\" stop-opacity=\"0.92\"/></linearGradient>"))), ref _ic1357[307]);
}
hx_91 = ((V)(0D));
netSw_92 = 0D;
netAt_93 = ((V)((-9D)));
lastHx_94 = V.Null;
posAt_98 = FnTup((V _arrowThis1402, int _argc1394, V S1_1400, V t_1401, V _a1398, V _a1399, V[] _rest1395) => {
IC[] _ic1408 = _ic;
V f_1403 = default;
double i_1404 = 0;
double u_1405 = 0;
V A_1406 = default;
V B_1407 = default;
f_1403 = Call(cl_18, V.Undef, ((V)((ToNum(t_1401) / DT_63))), ((V)(0D)), ((V)((ToNum(GetLen(GetC(S1_1400, "pos", ref _ic1408[308]))) - 1.001))));
i_1404 = System.Math.Floor(ToNum(f_1403));
u_1405 = (ToNum(f_1403) - i_1404);
A_1406 = GetIdx(GetC(S1_1400, "pos", ref _ic1408[309]), i_1404);
B_1407 = GetIdx(GetC(S1_1400, "pos", ref _ic1408[310]), (i_1404 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetI(A_1406, 0), GetI(B_1407, 0), ((V)(u_1405))), Call(lerp_19, V.Undef, GetI(A_1406, 1), GetI(B_1407, 1), ((V)(u_1405))), Call(lerp_19, V.Undef, GetI(A_1406, 2), GetI(B_1407, 2), ((V)(u_1405))));
return default;
}, 2, "", true);
me_99 = InvokeC(ctx_37, "creature", ref _mc1323[101], GetC(ctx_37, "playerKey", ref _ic1357[311]), Lit(ref _sh[138], _ln[138], ((V)(180D))));
f0_100 = CallT(P_57, V.Undef, ((V)(PX_59)), ((V)(0D)), ((V)((0.25 + FZ_58))));
InvokeC(me_99, "set", ref _mc1323[102], f0_100.Get(0), f0_100.Get(1), ((V)((1.12 * ToNum(f0_100.Get(2))))));
meSh_101 = Invoke(YG_16, "shadow", shG_83, Add(f0_100.Get(0), ((V)(((10D * ToNum(f0_100.Get(2))) / 101.4)))), ((V)((ToNum(f0_100.Get(1)) - 2D))), ((V)(((46D * ToNum(f0_100.Get(2))) / 101.4))), ((V)(0.2)));
balls_102 = Arr();
held_103 = V.Null;
nextAt_104 = ((V)(0D));
streak_105 = 0D;
fire_106 = 0D;
cheerT_107 = ((V)((-9D)));
missT_108 = ((V)((-9D)));
made_109 = 0D;
tNow_110 = ((V)(0D));
aim_111 = V.Null;
thr_112 = V.Null;
lastThrow_113 = V.Null;
clangAt_114 = ((V)(0D));
SPOTS_124 = InvokeC(Arr(Arr(((V)(0D)), ((V)(D0_53))), Arr(((V)(32D)), ((V)(D0_53))), Arr(((V)(52D)), ((V)((D0_53 - 0.1)))), Arr(((V)(0D)), ((V)((D0_53 + 0.8)))), Arr(((V)((-52D))), ((V)((D0_53 - 0.1)))), Arr(((V)((-32D))), ((V)(D0_53)))), "map", ref _mc1323[103], FnTup((V _arrowThis1420, int _argc1409, V _a1411, V _a1412, V _a1413, V _a1414, V[] _rest1410) => {
V a_1417 = default;
V d_1419 = default;
{ V _t1415 = ListOf(_a1411);
{ V _t1416 = GetIdx(_t1415, 0D);
a_1417 = _t1416; }
{ V _t1418 = GetIdx(_t1415, 1D);
d_1419 = _t1418; }
}
return new Tup(((V)(((ToNum(a_1417) * System.Math.PI) / 180D))), d_1419);
}, 1, "", true));
MOVE_125 = 1100D;
spot_126 = 0D;
atSpot_127 = 0D;
wantMove_128 = (false ? V.True : V.False);
mv_129 = V.Null;
offA_130 = Fn((V _arrowThis1427, int _argc1421, V a_1202, V _a1424, V _a1425, V _a1426, V[] _rest1422) => {
return ((V)(((FdLibm.Tan(ToNum(a_1202)) * 2.4) * 112D)));
}, 1, "", true);
scD_131 = Fn((V _arrowThis1435, int _argc1428, V d_1434, V _a1431, V _a1432, V _a1433, V[] _rest1429) => {
return ((V)((1D / (ToNum(Add(((V)((2.4 + GZ_51))), d_1434)) - D0_53))));
}, 1, "", true);
api_138 = NewObj(20).Put("start", Fn((V _self1436, int _argc1437, V _a1439, V _a1440, V _a1441, V _a1442, V[] _rest1438) => {
MC[] _mc1453 = _mc;
IC[] _ic1454 = _ic;
if (_self1436.IsNullish) _self1436 = GlobalV;
Call(goSpot_135, V.Undef, ((V)(0D)));
if (!(Truthy(held_103))) {
held_103 = Call(mkBall_115, V.Undef);
}
InvokeC(balls_102, "forEach", ref _mc1453[106], Fn((V _arrowThis1450, int _argc1443, V b_1449, V _a1446, V _a1447, V _a1448, V[] _rest1444) => {
MC[] _mc1452 = _mc;
IC[] _ic1451 = _ic;
InvokeC(GetC(b_1449, "g", ref _ic1451[312]), "remove", ref _mc1452[104]);
InvokeC(GetC(b_1449, "sh", ref _ic1451[313]), "remove", ref _mc1452[105]);
return default;
}, 1, "", true));
balls_102 = Arr();
streak_105 = 0D;
fire_106 = 0D;
made_109 = 0D;
SetC(M_78, "t1", SetC(M_78, "t2", ((V)(double.PositiveInfinity)), ref _ic1454[314]), ref _ic1454[315]);
hx_91 = ((V)(0D));
lastHx_94 = V.Null;
aim_111 = V.Null;
thr_112 = V.Null;
Call(drawPath_118, V.Undef, V.Null);
return default;
}, 0, "start", false)).Put("down", Fn((V _self1455, int _argc1456, V p_1462, V _a1459, V _a1460, V _a1461, V[] _rest1457) => {
IC[] _ic1463 = _ic;
if (_self1455.IsNullish) _self1455 = GlobalV;
if (Truthy(mv_129)) {
return default;
}
aim_111 = Lit(ref _sh[139], _ln[139], GetC(p_1462, "x", ref _ic1463[316]), GetC(p_1462, "y", ref _ic1463[317]), GetC(p_1462, "x", ref _ic1463[318]), GetC(p_1462, "y", ref _ic1463[319]), V.Null, V.Null);
return default;
}, 1, "down", false)).Put("move", Fn((V _self1464, int _argc1465, V p_1471, V _a1468, V _a1469, V _a1470, V[] _rest1466) => {
IC[] _ic1472 = _ic;
if (_self1464.IsNullish) _self1464 = GlobalV;
if (!(Truthy(aim_111))) {
return default;
}
SetC(aim_111, "x", GetC(p_1471, "x", ref _ic1472[320]), ref _ic1472[321]);
SetC(aim_111, "y", GetC(p_1471, "y", ref _ic1472[322]), ref _ic1472[323]);
return default;
}, 1, "move", false)).Put("up", Fn((V _self1473, int _argc1474, V p_1480, V _a1477, V _a1478, V _a1479, V[] _rest1475) => {
IC[] _ic1483 = _ic;
V pp_1481 = default;
V S0_1482 = default;
if (_self1473.IsNullish) _self1473 = GlobalV;
if (!(Truthy(aim_111))) {
return default;
}
if (Truthy(p_1480)) {
SetC(aim_111, "x", GetC(p_1480, "x", ref _ic1483[324]), ref _ic1483[325]);
SetC(aim_111, "y", GetC(p_1480, "y", ref _ic1483[326]), ref _ic1483[327]);
}
if (Truthy(((!(Truthy(held_103)) ? V.True : V.False) is var _t1484 && Truthy(_t1484) ? _t1484 : thr_112))) {
aim_111 = V.Null;
Call(drawPath_118, V.Undef, V.Null);
return default;
}
pp_1481 = Call(pullOf_117, V.Undef, Lit(ref _sh[140], _ln[140], ((V)((ToNum(GetC(aim_111, "x", ref _ic1483[328])) - ToNum(GetC(aim_111, "x0", ref _ic1483[329]))))), ((V)((ToNum(GetC(aim_111, "y", ref _ic1483[330])) - ToNum(GetC(aim_111, "y0", ref _ic1483[331])))))));
S0_1482 = GetC(aim_111, "S", ref _ic1483[332]);
if (!(Truthy(pp_1481))) {
aim_111 = V.Null;
Call(drawPath_118, V.Undef, V.Null);
return default;
}
Call(release_119, V.Undef, GetC(pp_1481, "k", ref _ic1483[333]), GetC(pp_1481, "a", ref _ic1483[334]), S0_1482);
return default;
}, 1, "up", false)).Put("key", Fn((V _self1485, int _argc1486, V k_1492, V dn_1493, V _a1490, V _a1491, V[] _rest1487) => {
if (_self1485.IsNullish) _self1485 = GlobalV;
if (Truthy((dn_1493 is var _t1494 && !Truthy(_t1494) ? _t1494 : ((SEqS(k_1492, " ") || SEqS(k_1492, "ArrowUp")) ? V.True : V.False)))) {
if (Truthy((held_103 is var _t1495 && !Truthy(_t1495) ? _t1495 : (!(Truthy(thr_112)) ? V.True : V.False)))) {
Call(release_119, V.Undef, ((V)(0.5)), ((V)(0D)));
}
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_aim", Fn((V _arrowThis1504, int _argc1496, V k_1502, V a_1503, V _a1500, V _a1501, V[] _rest1497) => {
aim_111 = Lit(ref _sh[142], _ln[142], ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.45))), ((V)(((ToNum(W_40) / 2D) - (ToNum(a_1503) * 60D)))), ((V)((((ToNum(H_41) * 0.45) + 16D) + (ToNum(k_1502) * PULL_62)))), Lit(ref _sh[141], _ln[141], k_1502, a_1503), V.Null);
return default;
}, 2, "_aim", true)).Put("_shoot", Fn((V _arrowThis1513, int _argc1505, V k_1511, V a_1512, V _a1509, V _a1510, V[] _rest1506) => {
if (Truthy((held_103 is var _t1514 && !Truthy(_t1514) ? _t1514 : (!(Truthy(thr_112)) ? V.True : V.False)))) {
Call(release_119, V.Undef, k_1511, (a_1512.IsNullish ? ((V)(0D)) : a_1512));
}
return default;
}, 2, "_shoot", true)).Put("_sim", Fn((V _arrowThis1524, int _argc1515, V k_1521, V a_1522, V tL_1523, V _a1520, V[] _rest1516) => {
IC[] _ic1526 = _ic;
V S1_1525 = default;
S1_1525 = Call(sim_97, V.Undef, k_1521, a_1522, (tL_1523.IsNullish ? tNow_110 : tL_1523));
return Lit(ref _sh[143], _ln[143], GetC(S1_1525, "scored", ref _ic1526[335]), GetC(S1_1525, "swish", ref _ic1526[336]));
return default;
}, 3, "_sim", true)).Put("_balls", Fn((V _arrowThis1533, int _argc1527, V _a1529, V _a1530, V _a1531, V _a1532, V[] _rest1528) => {
MC[] _mc1543 = _mc;
return InvokeC(balls_102, "map", ref _mc1543[107], FnTup((V _arrowThis1541, int _argc1534, V b_1540, V _a1537, V _a1538, V _a1539, V[] _rest1535) => {
IC[] _ic1542 = _ic;
return new Tup(GetC(GetC(b_1540, "S", ref _ic1542[337]), "scored", ref _ic1542[338]), GetC(b_1540, "fired", ref _ic1542[339]));
}, 1, "", true));
}, 0, "_balls", true)).Put("_M", M_78).Put("_still", (false ? V.True : V.False)).Put("_ready", Fn((V _arrowThis1550, int _argc1544, V _a1546, V _a1547, V _a1548, V _a1549, V[] _rest1545) => {
return (((!(!(Truthy(held_103))) && !(Truthy(thr_112))) && !(Truthy(aim_111))) ? V.True : V.False);
}, 0, "_ready", true)).Put("timeUp", Fn((V _self1551, int _argc1552, V _a1554, V _a1555, V _a1556, V _a1557, V[] _rest1553) => {
MC[] _mc1558 = _mc;
if (_self1551.IsNullish) _self1551 = GlobalV;
aim_111 = V.Null;
Call(drawPath_118, V.Undef, V.Null);
InvokeC(ctx_37, "finish", ref _mc1558[108], Lit(ref _sh[144], _ln[144], ((V)(JsStrBuf.Begin().N(made_109).S(" basket").S(((made_109 == 1D) ? "" : "s")).End()))));
return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1559, int _argc1560, V st_1566, V _a1563, V _a1564, V _a1565, V[] _rest1561) => {
if (_self1559.IsNullish) _self1559 = GlobalV;
if (GeN(st_1566, 2D)) {
cheerT_107 = tNow_110;
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self1567, int _argc1568, V _a1570, V _a1571, V _a1572, V _a1573, V[] _rest1569) => {
MC[] _mc1574 = _mc;
IC[] _ic1575 = _ic;
if (_self1567.IsNullish) _self1567 = GlobalV;
InvokeC(court_81, "remove", ref _mc1574[109]);
if (Truthy(mv_129)) {
InvokeC(GetC(mv_129, "old", ref _ic1575[340]), "remove", ref _mc1574[110]);
}
return default;
}, 0, "destroy", false)).Put("_spot", Fn((V _arrowThis1582, int _argc1576, V _a1578, V _a1579, V _a1580, V _a1581, V[] _rest1577) => {
IC[] _ic1583 = _ic;
return Lit(ref _sh[145], _ln[145], ((V)(spot_126)), ((V)(atSpot_127)), GetC(V_54, "a", ref _ic1583[341]), GetC(V_54, "d", ref _ic1583[342]), (!(!(Truthy(mv_129))) ? V.True : V.False));
}, 0, "_spot", true)).Put("_goSpot", Fn((V _arrowThis1591, int _argc1584, V i_1590, V _a1587, V _a1588, V _a1589, V[] _rest1585) => {
return Call(goSpot_135, V.Undef, i_1590);
}, 1, "_goSpot", true)).Put("_walk", Fn((V _arrowThis1598, int _argc1592, V _a1594, V _a1595, V _a1596, V _a1597, V[] _rest1593) => {
if (!(Truthy(mv_129))) {
Call(startMove_133, V.Undef, tNow_110);
}
return default;
}, 0, "_walk", true)).Put("_now", Fn((V _arrowThis1605, int _argc1599, V _a1601, V _a1602, V _a1603, V _a1604, V[] _rest1600) => {
return tNow_110;
}, 0, "_now", true)).Put("update", Fn((V _self1606, int _argc1607, V dt_1613, V t_1614, V _a1611, V _a1612, V[] _rest1608) => {
MC[] _mc1629 = _mc;
IC[] _ic1618 = _ic;
if (_self1606.IsNullish) _self1606 = GlobalV;
tNow_110 = t_1614;
hx_91 = Call(hxAt_79, V.Undef, t_1614);
Call(schedule_123, V.Undef);
if (Truthy((((((wantMove_128 is var _t1615 && !Truthy(_t1615) ? _t1615 : (!(Truthy(mv_129)) ? V.True : V.False)) is var _t1616 && !Truthy(_t1616) ? _t1616 : (!(Truthy(thr_112)) ? V.True : V.False)) is var _t1617 && !Truthy(_t1617) ? _t1617 : (!(Truthy(aim_111)) ? V.True : V.False)) is var _t1619 && !Truthy(_t1619) ? _t1619 : GetC(ctx_37, "playing", ref _ic1618[343])) is var _t1630 && !Truthy(_t1630) ? _t1630 : InvokeC(balls_102, "every", ref _mc1629[111], Fn((V _arrowThis1627, int _argc1620, V b_1626, V _a1623, V _a1624, V _a1625, V[] _rest1621) => {
IC[] _ic1628 = _ic;
return (Truthy(GetC(GetC(b_1626, "S", ref _ic1628[348]), "scored", ref _ic1628[349])) ? (Gt(((V)(((ToNum(t_1614) - ToNum(GetC(b_1626, "tl", ref _ic1628[344]))) / 1000D))), Add(GetC(GetC(b_1626, "S", ref _ic1628[345]), "tScore", ref _ic1628[346]), ((V)(0.45)))) ? V.True : V.False) : GetC(b_1626, "missed", ref _ic1628[347]));
}, 1, "", true))))) {
Call(startMove_133, V.Undef, t_1614);
}
Call(stepMove_134, V.Undef, t_1614);
if (Truthy(((((!(Truthy(held_103)) && !(Truthy(thr_112))) && Gt(t_1614, nextAt_104)) ? V.True : V.False) is var _t1631 && !Truthy(_t1631) ? _t1631 : GetC(ctx_37, "playing", ref _ic1618[350])))) {
held_103 = Call(mkBall_115, V.Undef);
SetC(held_103, "pop", ((V)(0D)), ref _ic1618[351]);
}
if (Truthy((held_103 is var _t1632 && !Truthy(_t1632) ? _t1632 : (!GetC(held_103, "pop", ref _ic1618[352]).IsNullish ? V.True : V.False)))) {
SetC(held_103, "pop", ((V)(Min(1D, ((ToNum(t_1614) - ToNum(GetC(held_103, "born", ref _ic1618[353]))) / 220D)))), ref _ic1618[354]);
if (GeN(GetC(held_103, "pop", ref _ic1618[355]), 1D)) {
SetC(held_103, "pop", V.Null, ref _ic1618[356]);
}
}
if (Truthy((((aim_111 is var _t1633 && !Truthy(_t1633) ? _t1633 : held_103) is var _t1634 && !Truthy(_t1634) ? _t1634 : (!(Truthy(thr_112)) ? V.True : V.False)) is var _t1635 && !Truthy(_t1635) ? _t1635 : (!(Truthy(mv_129)) ? V.True : V.False)))) {
V pp_1636 = default;
pp_1636 = Call(pullOf_117, V.Undef, Lit(ref _sh[146], _ln[146], ((V)((ToNum(GetC(aim_111, "x", ref _ic1618[357])) - ToNum(GetC(aim_111, "x0", ref _ic1618[358]))))), ((V)((ToNum(GetC(aim_111, "y", ref _ic1618[359])) - ToNum(GetC(aim_111, "y0", ref _ic1618[360])))))));
SetC(aim_111, "p", pp_1636, ref _ic1618[361]);
if (Truthy(pp_1636)) {
SetC(aim_111, "S", Call(sim_97, V.Undef, GetC(pp_1636, "k", ref _ic1618[362]), GetC(pp_1636, "a", ref _ic1618[363]), Add(t_1614, ((V)(THROW_61)))), ref _ic1618[364]);
Call(drawPath_118, V.Undef, GetC(aim_111, "S", ref _ic1618[365]));
} else {
SetC(aim_111, "S", V.Null, ref _ic1618[366]);
SetC(pathG_88, "innerHTML", ((V)("")), ref _ic1618[367]);
SetC(bandG_90, "innerHTML", ((V)("")), ref _ic1618[368]);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[147], _ln[147], Call(r2_20, V.Undef, GetC(aim_111, "x0", ref _ic1618[369])), Call(r2_20, V.Undef, GetC(aim_111, "y0", ref _ic1618[370])), ((V)(6D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.6))), bandG_90);
}
}
if (Truthy((thr_112 is var _t1637 && !Truthy(_t1637) ? _t1637 : (Ge(t_1614, GetC(thr_112, "tL", ref _ic1618[371])) ? V.True : V.False)))) {
Call(launch_120, V.Undef);
}
if (Truthy(held_103)) {
if (Truthy(thr_112)) {
V u_1638 = default;
double e_1639 = 0;
u_1638 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1614) - ToNum(GetC(thr_112, "t0", ref _ic1618[372]))) / Max(1D, (ToNum(GetC(thr_112, "tL", ref _ic1618[373])) - ToNum(GetC(thr_112, "t0", ref _ic1618[374]))))))), ((V)(0D)), ((V)(1D)));
e_1639 = H1640(ToNum(u_1638));
SetC(held_103, "x", Call(lerp_19, V.Undef, GetI(GetC(thr_112, "from", ref _ic1618[375]), 0), GetI(REL_69, 0), ((V)(e_1639))), ref _ic1618[376]);
SetC(held_103, "y", Call(lerp_19, V.Undef, GetI(GetC(thr_112, "from", ref _ic1618[377]), 1), GetI(REL_69, 1), ((V)(e_1639))), ref _ic1618[378]);
SetC(held_103, "z", Call(lerp_19, V.Undef, GetI(GetC(thr_112, "from", ref _ic1618[379]), 2), GetI(REL_69, 2), ((V)(e_1639))), ref _ic1618[380]);
} else {
V kk_1641 = default;
V pw_1642 = default;
kk_1641 = (GetC(held_103, "kk", ref _ic1618[381]) is var _t1643 && Truthy(_t1643) ? _t1643 : ((V)(0D)));
pw_1642 = Call(pawsAt_137, V.Undef);
if (Truthy(pw_1642)) {
SetC(held_103, "x", GetI(pw_1642, 0), ref _ic1618[382]);
SetC(held_103, "y", GetI(pw_1642, 1), ref _ic1618[383]);
SetC(held_103, "z", GetI(pw_1642, 2), ref _ic1618[384]);
} else {
SetC(held_103, "x", GetI(HOLD_68, 0), ref _ic1618[385]);
SetC(held_103, "y", ((V)(((ToNum(GetI(HOLD_68, 1)) - (0.22 * ToNum(kk_1641))) + ((FdLibm.Sin((ToNum(t_1614) / 400D)) * 0.012) * (1D - ToNum(kk_1641)))))), ref _ic1618[386]);
SetC(held_103, "z", ((V)((ToNum(GetI(HOLD_68, 2)) - (0.05 * ToNum(kk_1641))))), ref _ic1618[387]);
}
SetC(held_103, "fire", ((V)(((fire_106 > 0D) ? 1D : 0D))), ref _ic1618[388]);
}
}
{
foreach (V _k1644 in new JsIter(balls_102)) {
V b_1645 = default;
b_1645 = _k1644;
double tt_1646 = 0;
Tup p_1647 = default;
V behind_1648 = default;
V lay_1649 = default;
tt_1646 = ((ToNum(t_1614) - ToNum(GetC(b_1645, "tl", ref _ic1618[389]))) / 1000D);
p_1647 = CallT(posAt_98, V.Undef, GetC(b_1645, "S", ref _ic1618[390]), ((V)(tt_1646)));
SetC(b_1645, "x", p_1647.Get(0), ref _ic1618[391]);
SetC(b_1645, "y", p_1647.Get(1), ref _ic1618[392]);
SetC(b_1645, "z", p_1647.Get(2), ref _ic1618[393]);
SetC(b_1645, "spin", ((V)((tt_1646 * 9D))), ref _ic1618[394]);
while ((Lt(GetC(b_1645, "fired", ref _ic1618[395]), GetLen(GetC(GetC(b_1645, "S", ref _ic1618[396]), "ev", ref _ic1618[397]))) && LeN(GetI(GetK(GetC(GetC(b_1645, "S", ref _ic1618[398]), "ev", ref _ic1618[399]), GetC(b_1645, "fired", ref _ic1618[400])), 0), tt_1646))) {
V e_1650 = default;
e_1650 = GetI(GetIdx(GetC(GetC(b_1645, "S", ref _ic1618[401]), "ev", ref _ic1618[402]), IncM(b_1645, "fired", 1D, false)), 1);
if (SEqS(e_1650, "rim")) {
if (((ToNum(t_1614) - ToNum(clangAt_114)) > 120D)) {
InvokeC(SFX_21, "clang", ref _mc1629[112]);
clangAt_114 = t_1614;
}
} else {
if ((SEqS(e_1650, "board") || SEqS(e_1650, "ground"))) {
InvokeC(SFX_21, "thud", ref _mc1629[113]);
} else {
if (SEqS(e_1650, "basket")) {
Call(basket_121, V.Undef, b_1645);
}
}
}
}
if (((!(Truthy(GetC(GetC(b_1645, "S", ref _ic1618[403]), "scored", ref _ic1618[404]))) && !(Truthy(GetC(b_1645, "missed", ref _ic1618[405])))) && ((tt_1646 >= 2.2) || (GeN(GetC(GetC(b_1645, "S", ref _ic1618[406]), "tGround", ref _ic1618[407]), 0D) && Ge(((V)(tt_1646)), GetC(GetC(b_1645, "S", ref _ic1618[408]), "tGround", ref _ic1618[409])))))) {
SetC(b_1645, "missed", ((V)(1D)), ref _ic1618[410]);
Call(missed_122, V.Undef);
}
behind_1648 = ((GtN(CallT(toC_55, V.Undef, GetC(b_1645, "x", ref _ic1618[411]), GetC(b_1645, "z", ref _ic1618[412])).Get(1), (ToNum(CallT(toC_55, V.Undef, ((V)(0D)), ((V)(RZ_48))).Get(1)) - 0.3)) && LtN(GetC(b_1645, "y", ref _ic1618[413]), (RY_47 + 0.9))) ? V.True : V.False);
lay_1649 = (Truthy(behind_1648) ? slotB_86 : slotH_89);
if (!SEq(GetC(GetC(b_1645, "g", ref _ic1618[414]), "parentNode", ref _ic1618[415]), lay_1649)) {
InvokeC(lay_1649, "appendChild", ref _mc1629[114], GetC(b_1645, "g", ref _ic1618[416]));
}
if (Truthy(((GetC(b_1645, "fire", ref _ic1618[417]) is var _t1651 && !Truthy(_t1651) ? _t1651 : (LtN(InvokeC(GV("Math", ref _ic1618[418]), "random", ref _mc1629[115]), 0.5) ? V.True : V.False)) is var _t1652 && !Truthy(_t1652) ? _t1652 : ((tt_1646 < 1.2) ? V.True : V.False)))) {
Tup s_1653 = default;
s_1653 = CallT(P_57, V.Undef, GetC(b_1645, "x", ref _ic1618[419]), GetC(b_1645, "y", ref _ic1618[420]), GetC(b_1645, "z", ref _ic1618[421]));
Invoke(ctx_37, "burst", s_1653.Get(0), s_1653.Get(1), ((V)("spark")), ((V)(1D)), Lit(ref _sh[148], _ln[148], ((V)(30D)), ((V)(0.4)), ((V)((-40D))), ((V)("#ffb03a"))));
}
}
}
balls_102 = InvokeC(balls_102, "filter", ref _mc1629[118], Fn((V _arrowThis1661, int _argc1654, V b_1660, V _a1657, V _a1658, V _a1659, V[] _rest1655) => {
MC[] _mc1663 = _mc;
IC[] _ic1662 = _ic;
if ((((ToNum(t_1614) - ToNum(GetC(b_1660, "tl", ref _ic1662[422]))) / 1000D) > LIFE_64)) {
InvokeC(GetC(b_1660, "g", ref _ic1662[423]), "remove", ref _mc1663[116]);
InvokeC(GetC(b_1660, "sh", ref _ic1662[424]), "remove", ref _mc1663[117]);
return (false ? V.True : V.False);
}
return (true ? V.True : V.False);
return default;
}, 1, "", true));
Call(poseMe_136, V.Undef, t_1614);
Call(drawHoop_95, V.Undef, t_1614);
{
foreach (V _k1664 in new JsIter(new ArrBuilder().Add(held_103).Spread(balls_102).V)) {
V b_1665 = default;
b_1665 = _k1664;
if (Truthy(b_1665)) {
Call(drawBall_116, V.Undef, b_1665, t_1614);
}
}
}
return default;
}, 2, "update", false)).V;
Call(drawHoop_95, V.Undef, ((V)(0D)));
held_103 = Call(mkBall_115, V.Undef);
return api_138;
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
