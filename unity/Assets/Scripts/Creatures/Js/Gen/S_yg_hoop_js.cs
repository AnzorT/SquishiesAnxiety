// yg-hoop.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_hoop_js
    {

        // moveMs (yg-hoop.js:320), called directly
        static double H1261(double a0_1263, double a1_1262) { return Round((700D + (((14D * System.Math.Abs((a1_1262 - a0_1263))) * 180D) / System.Math.PI))); }
        // eo (yg-hoop.js:62), called directly
        static double H1310(double u_1311) { return (1D - ((1D - u_1311) * (1D - u_1311))); }
        // ei (yg-hoop.js:62), called directly
        static double H1664(double u_1400) { return (u_1400 * u_1400); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(430);
_mc = NewMC(135);
_sh = new Shape[139];
_ln = new string[][] {
new string[] { "a", "d", "c", "s" },
new string[] { "d" },
new string[] { "d", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "transform" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill" },
new string[] { "d" },
new string[] { "fill" },
new string[] { "d", "fill", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linejoin" },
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
new string[] { "stroke", "stroke-width" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width", "stroke-opacity" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-opacity" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linejoin" },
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
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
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
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "d", "fill", "stroke", "stroke-width" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "x", "y", "z", "vx", "vz", "vy", "rim", "board", "scored", "bounces" },
new string[] { "pos", "ev", "scored", "swish", "tScore", "tGround", "tL" },
new string[] { "v", "ph" },
new string[] { "fill", "opacity" },
new string[] { "r", "fill" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "opacity" },
new string[] { "g", "sh", "b", "sm", "hl", "fl", "x", "y", "z", "spin", "born", "fire" },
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
new string[] { "u", "dir", "lt", "ok", "d", "tL", "stop", "st" },
new string[] { "visibility" },
new string[] { "cy", "rx", "ry", "fill", "opacity" },
new string[] { "visibility" },
new string[] { "r", "fill", "stroke", "stroke-width" },
new string[] { "r", "fill" },
new string[] { "x", "d", "ok", "dir" },
new string[] { "scored", "swish" },
new string[] { "sub" },
new string[] { "spot", "atSpot", "a", "d", "moving", "ms" },
new string[] { "v", "life", "g", "col" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc1690 = _mc;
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
InvokeC(YG_16, "add", ref _mc1690[134], NewObj(12).Put("id", ((V)("hoop"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hoop Shot"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff9a4a"))).Put("icon", ICON_22).Put("dur", ((V)(45D))).Put("stars", Arr(((V)(30D)), ((V)(60D)), ((V)(100D)))).Put("coinK", ((V)(0.35))).Put("hint", ((V)("Tap when the target turns green"))).Put("how", Arr(((V)("A red and white target slides across the hoop. It turns GREEN when a shot would go in.")), ((V)("Tap anywhere while it's green: it stops and the ball comes down on it! Right in the middle = swish.")), ((V)("Swish 3, rim or bank 2. Every basket adds 10 seconds! Three in a row = on fire.")), ((V)("Every 3 baskets you move to a new spot. From 20 points the hoop moves too: keep shooting!")))).Put("make", Fn((V _self30, int _argc31, V ctx_37, V _a34, V _a35, V _a36, V[] _rest32) => {
MC[] _mc1352 = _mc;
IC[] _ic1386 = _ic;
V bg_38 = default;
V W_39 = default;
V H_40 = default;
V P0_41 = default;
double G_42 = 0;
double BR_43 = 0;
double RR_44 = 0;
double RT_45 = 0;
double RY_46 = 0;
double RZ_47 = 0;
double BZ_48 = 0;
double PZ_49 = 0;
double GZ_50 = 0;
double DW_51 = 0;
double D0_52 = 0;
V V_53 = default;
V toC_54 = default;
V fromC_55 = default;
V P_56 = default;
double FZ_57 = 0;
double PX_58 = 0;
double TH_59 = 0;
double THROW_60 = 0;
double READY_61 = 0;
double DT_62 = 0;
double LIFE_63 = 0;
V SM_64 = default;
V eo_65 = default;
V ei_66 = default;
V HOLD_67 = default;
V REL_68 = default;
V L0_69 = default;
V PH0_70 = default;
V vMid_71 = default;
V setView_72 = default;
double AMP_73 = 0;
double W1_74 = 0;
double W2_75 = 0;
V M_76 = default;
V hxAt_77 = default;
V court_78 = default;
V drawCourt_79 = default;
V shG_80 = default;
V hoopG_81 = default;
V backG_82 = default;
V tgL_83 = default;
V slotB_84 = default;
V frontG_85 = default;
V slotH_86 = default;
V hx_87 = default;
double netSw_88 = 0;
V netAt_89 = default;
V lastHx_90 = default;
V drawHoop_91 = default;
V stepB_92 = default;
V sim_93 = default;
V aimAt_94 = default;
V posAt_95 = default;
V me_96 = default;
Tup f0_97 = default;
V meSh_98 = default;
V balls_99 = default;
V held_100 = default;
double nextAt_101 = 0;
double streak_102 = 0;
double fire_103 = 0;
V cheerT_104 = default;
V missT_105 = default;
double made_106 = 0;
V tNow_107 = default;
V thr_108 = default;
V lastThrow_109 = default;
V clangAt_110 = default;
V mkBall_111 = default;
V drawBall_112 = default;
V tg_113 = default;
double TA_114 = 0;
V TV_115 = default;
V slideTarget_116 = default;
V judge_117 = default;
V tgG_118 = default;
V tRed_119 = default;
V tGreen_120 = default;
V drawTarget_121 = default;
V shoot_122 = default;
V launch_123 = default;
V basket_124 = default;
V missed_125 = default;
V schedule_126 = default;
V SPOTS_127 = default;
V moveMs_128 = default;
double spot_129 = 0;
double atSpot_130 = 0;
V wantMove_131 = default;
V mv_132 = default;
V redraw_133 = default;
V startMove_134 = default;
V stepMove_135 = default;
V goSpot_136 = default;
V poseMe_137 = default;
V pawsAt_138 = default;
V api_139 = default;
if (_self30.IsNullish) _self30 = GlobalV;
setView_72 = Fn((V _self140, int _argc141, V a_147, V d_148, V _a145, V _a146, V[] _rest142) => {
IC[] _ic156 = _ic;
double fx_149 = 0;
double fz_150 = 0;
double ux_151 = 0;
V uz_152 = default;
V dz_153 = default;
double dy_154 = 0;
double ct_155 = 0;
if (_self140.IsNullish) _self140 = GlobalV;
Object_assign(V_53, Lit(ref _sh[0], _ln[0], a_147, d_148, ((V)(FdLibm.Cos(ToNum(a_147)))), ((V)(FdLibm.Sin(ToNum(a_147))))));
fx_149 = (ToNum(d_148) * ToNum(GetC(V_53, "s", ref _ic156[5])));
fz_150 = (RZ_47 - (ToNum(d_148) * ToNum(GetC(V_53, "c", ref _ic156[6]))));
ux_151 = (-ToNum(GetC(V_53, "s", ref _ic156[7])));
uz_152 = GetC(V_53, "c", ref _ic156[8]);
HOLD_67 = Arr(((V)((fx_149 + (ux_151 * 0.11)))), ((V)(1D)), ((V)((fz_150 + (ToNum(uz_152) * 0.11)))));
REL_68 = Arr(((V)((fx_149 + (ux_151 * 0.19)))), ((V)(1.34)), ((V)((fz_150 + (ToNum(uz_152) * 0.19)))));
L0_69 = ((V)(Hypot((0D - ToNum(GetI(REL_68, 0))), ((RZ_47 + 0.03) - ToNum(GetI(REL_68, 2))))));
PH0_70 = ((V)(FdLibm.Atan2((0D - ToNum(GetI(REL_68, 0))), ((RZ_47 + 0.03) - ToNum(GetI(REL_68, 2))))));
dz_153 = L0_69;
dy_154 = (RY_46 - ToNum(GetI(REL_68, 1)));
ct_155 = FdLibm.Cos(TH_59);
vMid_71 = ((V)(System.Math.Sqrt((((G_42 * ToNum(dz_153)) * ToNum(dz_153)) / (((2D * ct_155) * ct_155) * ((ToNum(dz_153) * FdLibm.Tan(TH_59)) - dy_154))))));
return default;
}, 2, "setView", false);
drawCourt_79 = Fn((V _self157, int _argc158, V sv_164, V lo_165, V _a162, V _a163, V[] _rest159) => {
MC[] _mc378 = _mc;
IC[] _ic357 = _ic;
double NEAR_166 = 0;
V cpt_167 = default;
V spt_168 = default;
V clipP_169 = default;
V clipL_170 = default;
V q_171 = default;
V ln_172 = default;
V wp_173 = default;
V wr_174 = default;
V k0_175 = default;
V kAt_176 = default;
V circ_177 = default;
V props_178 = default;
V prop_179 = default;
Tup cam_180 = default;
double off_181 = 0;
double XM_182 = 0;
V wrap_183 = default;
V pad_184 = default;
V clipId_185 = default;
V yAt_186 = default;
V yF_187 = default;
V yT_188 = default;
V puffs_189 = default;
V hills_190 = default;
V pa_191 = default;
V fence_192 = default;
if (_self157.IsNullish) _self157 = GlobalV;
NEAR_166 = (0.3 - 2.4);
cpt_167 = FnTup((V _arrowThis206, int _argc193, V _a195, V _a196, V _a197, V _a198, V[] _rest194) => {
Tup c_207 = default;
V x_201 = default;
V z_203 = default;
V y_205 = default;
{ V _t199 = ListOf(_a195);
{ V _t200 = GetIdx(_t199, 0D);
x_201 = _t200; }
{ V _t202 = GetIdx(_t199, 1D);
z_203 = _t202; }
{ V _t204 = GetIdx(_t199, 2D);
y_205 = _t204; }
}
c_207 = CallT(toC_54, V.Undef, x_201, z_203);
return new Tup(c_207.Get(0), (y_205 is var _t208 && Truthy(_t208) ? _t208 : ((V)(0D))), c_207.Get(1));
return default;
}, 1, "", true);
spt_168 = Fn((V _arrowThis216, int _argc209, V c_215, V _a212, V _a213, V _a214, V[] _rest210) => {
Tup s_217 = default;
s_217 = CallT(P0_41, V.Undef, GetI(c_215, 0), GetI(c_215, 1), GetI(c_215, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_217.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_217.Get(1))).End()));
return default;
}, 1, "", true);
clipP_169 = Fn((V _arrowThis225, int _argc218, V ps_224, V _a221, V _a222, V _a223, V[] _rest219) => {
MC[] _mc233 = _mc;
V o_226 = default;
o_226 = Arr();
{
double i_227 = 0;
i_227 = 0D;
while (true) {
if (!(Lt(((V)(i_227)), GetLen(ps_224)))) break;
V A_229 = default;
V B_230 = default;
V ia_231 = default;
V ib_232 = default;
A_229 = GetIdx(ps_224, i_227);
B_230 = GetIdx(ps_224, ((i_227 + 1D) % ToNum(GetLen(ps_224))));
ia_231 = (GtN(GetI(A_229, 2), NEAR_166) ? V.True : V.False);
ib_232 = (GtN(GetI(B_230, 2), NEAR_166) ? V.True : V.False);
if (Truthy(ia_231)) {
PushC(o_226, ref _mc233[0], A_229);
}
if (!SEq(ia_231, ib_232)) {
double u_234 = 0;
u_234 = ((NEAR_166 - ToNum(GetI(A_229, 2))) / (ToNum(GetI(B_230, 2)) - ToNum(GetI(A_229, 2))));
PushC(o_226, ref _mc233[1], Arr(Add(GetI(A_229, 0), ((V)(((ToNum(GetI(B_230, 0)) - ToNum(GetI(A_229, 0))) * u_234)))), Add(GetI(A_229, 1), ((V)(((ToNum(GetI(B_230, 1)) - ToNum(GetI(A_229, 1))) * u_234)))), ((V)(NEAR_166))));
}
i_227++;
}
}
return o_226;
return default;
}, 1, "", true);
clipL_170 = Fn((V _arrowThis242, int _argc235, V ps_241, V _a238, V _a239, V _a240, V[] _rest236) => {
MC[] _mc259 = _mc;
V @out_243 = default;
V cur_244 = default;
@out_243 = Arr();
cur_244 = Arr();
InvokeC(ps_241, "forEach", ref _mc259[5], Fn((V _arrowThis253, int _argc245, V A_251, V i_252, V _a249, V _a250, V[] _rest246) => {
MC[] _mc258 = _mc;
V ia_254 = default;
ia_254 = (GtN(GetI(A_251, 2), NEAR_166) ? V.True : V.False);
if (GtN(i_252, 0D)) {
V B_255 = default;
V ib_256 = default;
B_255 = GetIdx(ps_241, (ToNum(i_252) - 1D));
ib_256 = (GtN(GetI(B_255, 2), NEAR_166) ? V.True : V.False);
if (!SEq(ia_254, ib_256)) {
double u_257 = 0;
u_257 = ((NEAR_166 - ToNum(GetI(B_255, 2))) / (ToNum(GetI(A_251, 2)) - ToNum(GetI(B_255, 2))));
PushC(cur_244, ref _mc258[2], Arr(Add(GetI(B_255, 0), ((V)(((ToNum(GetI(A_251, 0)) - ToNum(GetI(B_255, 0))) * u_257)))), Add(GetI(B_255, 1), ((V)(((ToNum(GetI(A_251, 1)) - ToNum(GetI(B_255, 1))) * u_257)))), ((V)(NEAR_166))));
if (!(Truthy(ia_254))) {
PushC(@out_243, ref _mc258[3], cur_244);
cur_244 = Arr();
}
}
}
if (Truthy(ia_254)) {
PushC(cur_244, ref _mc258[4], A_251);
}
return default;
}, 2, "", true));
if (GtN(GetLen(cur_244), 1D)) {
PushC(@out_243, ref _mc259[6], cur_244);
}
return InvokeC(@out_243, "filter", ref _mc259[7], Fn((V _arrowThis267, int _argc260, V c_266, V _a263, V _a264, V _a265, V[] _rest261) => {
return (GtN(GetLen(c_266), 1D) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true);
q_171 = Fn((V _arrowThis277, int _argc268, V pts_274, V a_275, V p_276, V _a273, V[] _rest269) => {
MC[] _mc279 = _mc;
V c_278 = default;
c_278 = Call(clipP_169, V.Undef, InvokeC(pts_274, "map", ref _mc279[8], cpt_167));
return (LtN(GetLen(c_278), 3D) ? V.Null : Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_278, "map", ref _mc279[9], spt_168), "join", ref _mc279[10], ((V)("L")))).S("Z").End()))), a_275), (p_276 is var _t280 && Truthy(_t280) ? _t280 : sv_164)));
return default;
}, 3, "", true);
ln_172 = Fn((V _arrowThis290, int _argc281, V pts_287, V a_288, V p_289, V _a286, V[] _rest282) => {
MC[] _mc292 = _mc;
V r_291 = default;
r_291 = Call(clipL_170, V.Undef, InvokeC(pts_287, "map", ref _mc292[11], cpt_167));
return (Truthy(GetLen(r_291)) ? Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[2], _ln[2], InvokeC(InvokeC(r_291, "map", ref _mc292[14], Fn((V _arrowThis300, int _argc293, V c_299, V _a296, V _a297, V _a298, V[] _rest294) => {
MC[] _mc301 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(c_299, "map", ref _mc301[12], spt_168), "join", ref _mc301[13], ((V)("L")))).End()));
}, 1, "", true)), "join", ref _mc292[15], ((V)(""))), ((V)("none"))), a_288), (p_289 is var _t302 && Truthy(_t302) ? _t302 : sv_164)) : V.Null);
return default;
}, 3, "", true);
wp_173 = Fn((V _arrowThis311, int _argc303, V x_309, V y_310, V _a307, V _a308, V[] _rest304) => {
return Call(P_56, V.Undef, x_309, y_310, ((V)(GZ_50)));
}, 2, "", true);
wr_174 = Fn((V _arrowThis324, int _argc312, V x0_318, V y0_319, V x1_320, V y1_321, V[] _rest313) => {
V a_322 = default;
V p_323 = default;
a_322 = (_argc312 > 4 ? _rest313[0] : V.Undef);
p_323 = (_argc312 > 5 ? _rest313[1] : V.Undef);
return Call(q_171, V.Undef, Arr(Arr(x0_318, ((V)(GZ_50)), y0_319), Arr(x1_320, ((V)(GZ_50)), y0_319), Arr(x1_320, ((V)(GZ_50)), y1_321), Arr(x0_318, ((V)(GZ_50)), y1_321)), a_322, p_323);
}, 6, "", true);
k0_175 = CallT(P_56, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_50))).Get(2);
kAt_176 = Fn((V _arrowThis333, int _argc325, V x_331, V z_332, V _a329, V _a330, V[] _rest326) => {
Tup c_334 = default;
c_334 = CallT(toC_54, V.Undef, x_331, z_332);
return (GtN(c_334.Get(1), NEAR_166) ? CallT(P0_41, V.Undef, c_334.Get(0), ((V)(0D)), c_334.Get(1)).Get(2) : ((V)(300D)));
return default;
}, 2, "", true);
circ_177 = Fn((V _arrowThis344, int _argc335, V x_341, V y_342, V r_343, V _a340, V[] _rest336) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(x_341) - ToNum(r_343)))))).S(" ").V(Call(r2_20, V.Undef, y_342)).S("a").V(Call(r2_20, V.Undef, r_343)).S(" ").V(Call(r2_20, V.Undef, r_343)).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * ToNum(r_343)))))).S(" 0a").V(Call(r2_20, V.Undef, r_343)).S(" ").V(Call(r2_20, V.Undef, r_343)).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * ToNum(r_343)))))).S(" 0Z").End()));
}, 3, "", true);
props_178 = Arr();
prop_179 = Fn((V _arrowThis354, int _argc345, V x_351, V z_352, V f_353, V _a350, V[] _rest346) => {
MC[] _mc356 = _mc;
V d_355 = default;
d_355 = CallT(toC_54, V.Undef, x_351, z_352).Get(1);
if (GtN(d_355, (NEAR_166 + 0.6))) {
PushC(props_178, ref _mc356[16], Arr(d_355, f_353));
}
return default;
}, 3, "", true);
cam_180 = CallT(fromC_55, V.Undef, ((V)(0D)), ((V)((-2.4))));
off_181 = ((FdLibm.Tan(ToNum(GetC(V_53, "a", ref _ic357[9]))) * 2.4) * 112D);
XM_182 = (ToNum(W_39) / 2D);
wrap_183 = Fn((V _arrowThis365, int _argc358, V v_364, V _a361, V _a362, V _a363, V[] _rest359) => {
return ((V)(((ToNum(Add(Add(((V)((ToNum(Add(v_364, ((V)(XM_182)))) % ToNum(Add(W_39, ((V)((2D * XM_182)))))))), W_39), ((V)((2D * XM_182))))) % ToNum(Add(W_39, ((V)((2D * XM_182)))))) - XM_182)));
}, 1, "", true);
pad_184 = Call(clipP_169, V.Undef, InvokeC(Arr(Arr(((V)((-DW_51))), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)(GZ_50))), Arr(((V)((-DW_51))), ((V)(GZ_50)))), "map", ref _mc378[17], FnTup((V _arrowThis377, int _argc366, V _a368, V _a369, V _a370, V _a371, V[] _rest367) => {
V x_374 = default;
V z_376 = default;
{ V _t372 = ListOf(_a368);
{ V _t373 = GetIdx(_t372, 0D);
x_374 = _t373; }
{ V _t375 = GetIdx(_t372, 1D);
z_376 = _t375; }
}
return CallT(cpt_167, V.Undef, Arr(x_374, z_376, ((V)(0D))));
}, 1, "", true)));
clipId_185 = ((V)("hcDrive"));
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_164), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"hcSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#5f9fd5\"/><stop offset=\"0.6\" stop-color=\"#9dcff0\"/><stop offset=\"1\" stop-color=\"#d6edf2\"/></linearGradient>").S("<radialGradient id=\"hcSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"hcCon\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e9e4dc\"/><stop offset=\"1\" stop-color=\"#cdc5b8\"/></linearGradient>").S("<linearGradient id=\"hcLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#b2df8a\"/><stop offset=\"1\" stop-color=\"#8ccc66\"/></linearGradient>").S("<linearGradient id=\"hcWall\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f6eedf\"/><stop offset=\"1\" stop-color=\"#e9dcc6\"/></linearGradient>").S("<linearGradient id=\"hcDoor\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fdfaf3\"/><stop offset=\"1\" stop-color=\"#e8e0d0\"/></linearGradient>").S("<linearGradient id=\"hcRoof\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9a4e3e\"/><stop offset=\"1\" stop-color=\"#c0664e\"/></linearGradient>").S("<linearGradient id=\"hcGlass\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9d6f2\"/><stop offset=\"0.5\" stop-color=\"#6aa8d8\"/><stop offset=\"1\" stop-color=\"#3f7fb8\"/></linearGradient>").S("<linearGradient id=\"hcAO\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3a2a3a\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#3a2a3a\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"hcBall\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffb070\"/><stop offset=\"0.55\" stop-color=\"#f07a2e\"/><stop offset=\"1\" stop-color=\"#b44a14\"/></radialGradient>").S("<filter id=\"hcGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.85\" numOctaves=\"3\" seed=\"11\"/><feColorMatrix values=\"0 0 0 0 0.35  0 0 0 0 0.32  0 0 0 0 0.3  0 0 0 0.55 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").S("<filter id=\"hcBlur\" x=\"-20%\" y=\"-20%\" width=\"140%\" height=\"140%\"><feGaussianBlur stdDeviation=\"2\"/></filter>").S((Truthy(lo_165) ? "" : JsStrBuf.Begin().S("<clipPath id=\"").V(clipId_185).S("\"><path d=\"M").V(InvokeC(InvokeC(pad_184, "map", ref _mc378[18], spt_168), "join", ref _mc378[19], ((V)("L")))).S("Z\"/></clipPath>").End())).End())), ref _ic357[10]);
yAt_186 = Fn((V _arrowThis386, int _argc379, V z_385, V _a382, V _a383, V _a384, V[] _rest380) => {
return CallT(P0_41, V.Undef, ((V)(0D)), ((V)(0D)), z_385).Get(1);
}, 1, "", true);
yF_187 = Call(yAt_186, V.Undef, ((V)(26D)));
yT_188 = Call(yAt_186, V.Undef, ((V)(14D)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], ((V)((-XM_182))), ((V)((-20D))), Add(W_39, ((V)((2D * XM_182)))), Add(yT_188, ((V)(40D))), ((V)("url(#hcSky)"))), sv_164);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[4], _ln[4], ((V)(90D)), ((V)(40D)), ((V)(130D)), ((V)("url(#hcSun)"))), sv_164);
puffs_189 = InvokeC(InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "map", ref _mc378[20], Fn((V _arrowThis400, int _argc387, V _a389, V _a390, V _a391, V _a392, V[] _rest388) => {
V a_395 = default;
V b_397 = default;
V r_399 = default;
{ V _t393 = ListOf(_a389);
{ V _t394 = GetIdx(_t393, 0D);
a_395 = _t394; }
{ V _t396 = GetIdx(_t393, 1D);
b_397 = _t396; }
{ V _t398 = GetIdx(_t393, 2D);
r_399 = _t398; }
}
return ((V)(JsStrBuf.Begin().S("M").N((ToNum(a_395) - ToNum(r_399))).S(" ").V(b_397).S("a").V(r_399).S(" ").V(r_399).S(" 0 1 0 ").N((2D * ToNum(r_399))).S(" 0a").V(r_399).S(" ").V(r_399).S(" 0 1 0 ").N(((-2D) * ToNum(r_399))).S(" 0Z").End()));
}, 1, "", true)), "join", ref _mc378[21], ((V)("")));
InvokeC(Arr(Arr(((V)(110D)), ((V)(52D)), ((V)(0.8))), Arr(((V)(300D)), ((V)(34D)), ((V)(0.6))), Arr(((V)(560D)), ((V)(50D)), ((V)(0.75))), Arr(((V)(700D)), ((V)(24D)), ((V)(0.5))), Arr(((V)(450D)), ((V)(92D)), ((V)(0.42))), Arr(((V)(190D)), ((V)(104D)), ((V)(0.4)))), "forEach", ref _mc378[22], Fn((V _arrowThis414, int _argc401, V _a403, V _a404, V _a405, V _a406, V[] _rest402) => {
V g_415 = default;
V x_409 = default;
V y_411 = default;
V k_413 = default;
{ V _t407 = ListOf(_a403);
{ V _t408 = GetIdx(_t407, 0D);
x_409 = _t408; }
{ V _t410 = GetIdx(_t407, 1D);
y_411 = _t410; }
{ V _t412 = GetIdx(_t407, 2D);
k_413 = _t412; }
}
g_415 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[5], _ln[5], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Call(wrap_183, V.Undef, Add(x_409, ((V)(off_181)))))).S(" ").V(y_411).S(") scale(").V(k_413).S(")").End()))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[6], _ln[6], ((V)("M-46 20H54")), ((V)("#d5e3ef")), ((V)(9D)), ((V)("round"))), g_415);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], puffs_189, ((V)("#f5f6fa"))), g_415);
return default;
}, 1, "", true));
hills_190 = Fn((V _arrowThis432, int _argc416, V yb_422, V y1_423, V y2_424, V st_425, V[] _rest417) => {
double o_433 = 0;
double x0_434 = 0;
JsStrBuf d_435 = null;
V m1_426 = default;
V d1_427 = default;
V m2_428 = default;
V d2_429 = default;
V yEnd_430 = default;
V a_431 = default;
m1_426 = (_argc416 > 4 ? _rest417[0] : V.Undef);
d1_427 = (_argc416 > 5 ? _rest417[1] : V.Undef);
m2_428 = (_argc416 > 6 ? _rest417[2] : V.Undef);
d2_429 = (_argc416 > 7 ? _rest417[3] : V.Undef);
yEnd_430 = (_argc416 > 8 ? _rest417[4] : V.Undef);
a_431 = (_argc416 > 9 ? _rest417[5] : V.Undef);
o_433 = (ToNum(Add(((V)((off_181 % ToNum(st_425)))), st_425)) % ToNum(st_425));
x0_434 = (((-XM_182) - ToNum(st_425)) + o_433);
d_435 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)(x0_434)))).S(" ").V(Call(r2_20, V.Undef, yb_422)).End());
{
V x_436 = default;
x_436 = ((V)(x0_434));
while (true) {
if (!(Le(x_436, Add(W_39, ((V)(XM_182)))))) break;
double u_438 = 0;
u_438 = Round((ToNum(x_436) - off_181));
d_435.S("Q").V(Call(r2_20, V.Undef, Add(x_436, ((V)((ToNum(st_425) / 2D)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y1_423) - ((u_438 * ToNum(m1_426)) % ToNum(d1_427))))))).S(" ").V(Call(r2_20, V.Undef, Add(x_436, st_425))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y2_424) - ((u_438 * ToNum(m2_428)) % ToNum(d2_429)))))));
x_436 = Add(x_436, st_425);
}
}
Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[8], _ln[8], ((V)(JsStrBuf.Begin().S(d_435.Str).S("V").V(Call(r2_20, V.Undef, yEnd_430)).S("H").V(Call(r2_20, V.Undef, ((V)(x0_434)))).S("Z").End()))), a_431), sv_164);
return default;
}, 10, "", true);
Call(hills_190, V.Undef, Add(yF_187, ((V)(6D))), ((V)((ToNum(yF_187) - 22D))), ((V)((ToNum(yF_187) - 12D))), ((V)(14D)), ((V)(37D)), ((V)(23D)), ((V)(53D)), ((V)(11D)), Add(yT_188, ((V)(10D))), Lit(ref _sh[9], _ln[9], ((V)("#c6e1b6"))));
InvokeC(Arr(Arr(((V)(40D)), ((V)(1D))), Arr(((V)(150D)), ((V)(0.8))), Arr(((V)(640D)), ((V)(1.1))), Arr(((V)(745D)), ((V)(0.85)))), "forEach", ref _mc378[23], Fn((V _arrowThis450, int _argc439, V _a441, V _a442, V _a443, V _a444, V[] _rest440) => {
V x_451 = default;
V y_452 = default;
V x0_447 = default;
V k_449 = default;
{ V _t445 = ListOf(_a441);
{ V _t446 = GetIdx(_t445, 0D);
x0_447 = _t446; }
{ V _t448 = GetIdx(_t445, 1D);
k_449 = _t448; }
}
x_451 = Call(r2_20, V.Undef, Call(wrap_183, V.Undef, Add(x0_447, ((V)(off_181)))));
y_452 = Add(yF_187, ((V)(4D)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_451) - (34D * ToNum(k_449)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_452) - (22D * ToNum(k_449))))))).S("L").V(x_451).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_452) - (44D * ToNum(k_449))))))).S("L").V(Add(x_451, ((V)((34D * ToNum(k_449)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_452) - (22D * ToNum(k_449))))))).S("V").V(Call(r2_20, V.Undef, y_452)).S("H").N((ToNum(x_451) - (34D * ToNum(k_449)))).S("Z").End())), ((V)("#c9a596")), ((V)(0.8))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[11], _ln[11], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_451) - (40D * ToNum(k_449)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_452) - (18D * ToNum(k_449))))))).S("L").V(x_451).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_452) - (48D * ToNum(k_449))))))).S("L").V(Add(x_451, ((V)((40D * ToNum(k_449)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_452) - (18D * ToNum(k_449))))))).End())), ((V)("none")), ((V)("#a87a6a")), ((V)(3D)), ((V)(0.8))), sv_164);
return default;
}, 1, "", true));
Call(hills_190, V.Undef, Add(yT_188, ((V)(8D))), ((V)((ToNum(yT_188) - 18D))), ((V)((ToNum(yT_188) - 6D))), ((V)(18D)), ((V)(29D)), ((V)(19D)), ((V)(41D)), ((V)(9D)), Add(yT_188, ((V)(26D))), Lit(ref _sh[12], _ln[12], ((V)("#3f9e37")), ((V)("#4b3b22")), ((V)(2.2)), ((V)("round"))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[13], _ln[13], ((V)((-XM_182))), Call(r2_20, V.Undef, yT_188), Add(W_39, ((V)((2D * XM_182)))), H_40, ((V)("url(#hcLawn)"))), sv_164);
if (!(Truthy(lo_165))) {
{
double i_453 = 0;
i_453 = (-30D);
while (true) {
if (!((i_453 <= 30D))) break;
double x0_455 = 0;
x0_455 = (i_453 * 0.9);
Call(q_171, V.Undef, Arr(Arr(((V)(x0_455)), ((V)((-9D)))), Arr(((V)((x0_455 + 0.45))), ((V)((-9D)))), Arr(((V)((x0_455 + 0.45))), ((V)(GZ_50))), Arr(((V)(x0_455)), ((V)(GZ_50)))), Lit(ref _sh[14], _ln[14], ((V)("#ffffff")), ((V)(0.06))));
i_453++;
}
}
}
Call(q_171, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50))), Arr(((V)(3.5)), ((V)(GZ_50))), Arr(((V)(3.5)), ((V)((GZ_50 - 0.5)))), Arr(((V)((-7D))), ((V)((GZ_50 - 0.5))))), Lit(ref _sh[15], _ln[15], ((V)("url(#hcAO)"))));
Call(q_171, V.Undef, Arr(Arr(((V)((-DW_51))), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)(GZ_50))), Arr(((V)((-DW_51))), ((V)(GZ_50)))), Lit(ref _sh[16], _ln[16], ((V)("url(#hcCon)"))));
if (!(Truthy(lo_165))) {
double y0_456 = 0;
y0_456 = (ToNum(InvokeSpread(GV("Math", ref _ic357[11]), "min", new ArrBuilder().Spread(InvokeC(pad_184, "map", ref _mc378[24], Fn((V _arrowThis464, int _argc457, V c_463, V _a460, V _a461, V _a462, V[] _rest458) => {
return CallT(P0_41, V.Undef, GetI(c_463, 0), GetI(c_463, 1), GetI(c_463, 2)).Get(1);
}, 1, "", true))).V)) - 6D);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[17], _ln[17], ((V)((-XM_182))), Call(r2_20, V.Undef, ((V)(y0_456))), Add(W_39, ((V)((2D * XM_182)))), Call(r2_20, V.Undef, ((V)((ToNum(H_40) - y0_456)))), ((V)("#ffffff")), ((V)("url(#hcGrain)")), ((V)(JsStrBuf.Begin().S("url(#").V(clipId_185).S(")").End())), ((V)(0.9))), sv_164);
}
Call(q_171, V.Undef, Arr(Arr(((V)((-DW_51))), ((V)((-1D)))), Arr(((V)(((-DW_51) + 0.06))), ((V)((-1D)))), Arr(((V)(((-DW_51) + 0.06))), ((V)(GZ_50))), Arr(((V)((-DW_51))), ((V)(GZ_50)))), Lit(ref _sh[18], _ln[18], ((V)("#b8b0a2"))));
Call(q_171, V.Undef, Arr(Arr(((V)((DW_51 - 0.06))), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)(GZ_50))), Arr(((V)((DW_51 - 0.06))), ((V)(GZ_50)))), Lit(ref _sh[19], _ln[19], ((V)("#b8b0a2"))));
InvokeC(Arr(((V)(1.4)), ((V)(3D)), ((V)(4.6)), ((V)(6.2))), "forEach", ref _mc378[25], Fn((V _arrowThis472, int _argc465, V z_471, V _a468, V _a469, V _a470, V[] _rest466) => {
Call(ln_172, V.Undef, Arr(Arr(((V)((-DW_51))), z_471), Arr(((V)(DW_51)), z_471)), Lit(ref _sh[20], _ln[20], ((V)("#a89e90")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.6 * ToNum(Call(kAt_176, V.Undef, ((V)(0D)), z_471))) / 100D))), ((V)(0.5)), ((V)(3D))))));
if (!(Truthy(lo_165))) {
Call(ln_172, V.Undef, Arr(Arr(((V)((-DW_51))), Add(z_471, ((V)(0.03)))), Arr(((V)(DW_51)), Add(z_471, ((V)(0.03))))), Lit(ref _sh[21], _ln[21], ((V)("#f4f0ea")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((1.2 * ToNum(Call(kAt_176, V.Undef, ((V)(0D)), z_471))) / 100D))), ((V)(0.4)), ((V)(2.4)))), ((V)(0.8))));
}
return default;
}, 1, "", true));
if (!(Truthy(lo_165))) {
Call(ln_172, V.Undef, Arr(Arr(((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)(GZ_50)))), Lit(ref _sh[22], _ln[22], ((V)("#b5ab9c")), ((V)(1D)), ((V)(0.6))));
}
if (!(Truthy(lo_165))) {
Call(ln_172, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(2.3))), Arr(((V)((-1.28))), ((V)(2.55))), Arr(((V)((-1.36))), ((V)(2.8))), Arr(((V)((-1.1))), ((V)(3D)))), Lit(ref _sh[23], _ln[23], ((V)("#8f8578")), ((V)(1.1)), ((V)(0.7))));
Call(ln_172, V.Undef, Arr(Arr(((V)(1.2)), ((V)(5.1))), Arr(((V)(1.36)), ((V)(5.4))), Arr(((V)(1.25)), ((V)(5.7)))), Lit(ref _sh[24], _ln[24], ((V)("#8f8578")), ((V)(0.9)), ((V)(0.6))));
}
if (!(Truthy(lo_165))) {
Tup p_473 = default;
V k_474 = default;
p_473 = CallT(P_56, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(6.9)));
k_474 = p_473.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[25], _ln[25], Call(r2_20, V.Undef, p_473.Get(0)), Call(r2_20, V.Undef, p_473.Get(1)), Call(r2_20, V.Undef, ((V)((0.45 * ToNum(k_474))))), Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_474))))), ((V)("#5a5450")), ((V)(0.22)), ((V)("url(#hcBlur)"))), sv_164);
}
if (!(Truthy(lo_165))) {
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(1.9)), ((V)("#d9883a")), ((V)(20D))), Arr(((V)(1.5)), ((V)(2.4)), ((V)("#c8642e")), ((V)((-30D)))), Arr(((V)((-0.4))), ((V)(4D)), ((V)("#e0a040")), ((V)(60D))), Arr(((V)(1.1)), ((V)(0.8)), ((V)("#c8642e")), ((V)(10D))), Arr(((V)((-1.6))), ((V)(5.6)), ((V)("#d9883a")), ((V)((-50D))))), "forEach", ref _mc378[26], Fn((V _arrowThis490, int _argc475, V _a477, V _a478, V _a479, V _a480, V[] _rest476) => {
Tup p_491 = default;
double k_492 = 0;
V x_483 = default;
V z_485 = default;
V c_487 = default;
V r_489 = default;
{ V _t481 = ListOf(_a477);
{ V _t482 = GetIdx(_t481, 0D);
x_483 = _t482; }
{ V _t484 = GetIdx(_t481, 1D);
z_485 = _t484; }
{ V _t486 = GetIdx(_t481, 2D);
c_487 = _t486; }
{ V _t488 = GetIdx(_t481, 3D);
r_489 = _t488; }
}
if (LtN(CallT(toC_54, V.Undef, x_483, z_485).Get(1), (NEAR_166 + 0.4))) {
return default;
}
p_491 = CallT(P_56, V.Undef, x_483, ((V)(0D)), z_485);
k_492 = (ToNum(p_491.Get(2)) / 100D);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[26], _ln[26], ((V)("M0 -6Q5 -2 0 6Q-5 -2 0 -6Z")), c_487, ((V)(0.85)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, p_491.Get(0))).S(" ").V(Call(r2_20, V.Undef, p_491.Get(1))).S(") rotate(").V(r_489).S(") scale(").V(Call(r2_20, V.Undef, ((V)((k_492 * 1.4))))).S(" ").V(Call(r2_20, V.Undef, ((V)((k_492 * 0.7))))).S(")").End()))), sv_164);
return default;
}, 1, "", true));
}
pa_191 = Lit(ref _sh[27], _ln[27], ((V)("#ffffff")), ((V)(2.4)), ((V)(0.82)), ((V)("round")));
Call(ln_172, V.Undef, Arr(Arr(((V)((-0.9))), ((V)((BZ_48 - 0.02)))), Arr(((V)((-0.9))), ((V)(2.3))), Arr(((V)(0.9)), ((V)(2.3))), Arr(((V)(0.9)), ((V)((BZ_48 - 0.02))))), pa_191);
Call(ln_172, V.Undef, Arr(Arr(((V)(((-DW_51) + 0.08))), ((V)(BZ_48))), Arr(((V)((DW_51 - 0.08))), ((V)(BZ_48)))), pa_191);
{
V pts_493 = default;
V p2_494 = default;
pts_493 = Arr();
{
double i_495 = 0;
i_495 = 0D;
while (true) {
if (!((i_495 <= 24D))) break;
double a_497 = 0;
a_497 = ((System.Math.PI * i_495) / 24D);
PushC(pts_493, ref _mc378[27], Arr(((V)((FdLibm.Cos(a_497) * 0.9))), ((V)((2.3 - (FdLibm.Sin(a_497) * 0.9))))));
i_495++;
}
}
Call(ln_172, V.Undef, pts_493, pa_191);
p2_494 = Arr();
{
double i_498 = 0;
i_498 = 0D;
while (true) {
if (!((i_498 <= 24D))) break;
double a_500 = 0;
a_500 = ((System.Math.PI * i_498) / 24D);
PushC(p2_494, ref _mc378[28], Arr(((V)((FdLibm.Cos(a_500) * 0.9))), ((V)((2.3 + (FdLibm.Sin(a_500) * 0.9))))));
i_498++;
}
}
Call(ln_172, V.Undef, p2_494, Object_assign(NewObj(0).V, pa_191, Lit(ref _sh[28], _ln[28], ((V)("5 6")), ((V)(0.6)))));
}
{
V pts_501 = default;
double R_502 = 0;
pts_501 = Arr();
R_502 = 3.6;
PushC(pts_501, ref _mc378[29], Arr(((V)((-R_502))), ((V)(BZ_48))));
{
double i_503 = 0;
i_503 = 0D;
while (true) {
if (!((i_503 <= 48D))) break;
double a_505 = 0;
a_505 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_503) / 48D));
PushC(pts_501, ref _mc378[30], Arr(((V)((FdLibm.Sin(a_505) * R_502))), ((V)((RZ_47 - (FdLibm.Cos(a_505) * R_502))))));
i_503++;
}
}
PushC(pts_501, ref _mc378[31], Arr(((V)(R_502)), ((V)(BZ_48))));
Call(ln_172, V.Undef, pts_501, pa_191);
}
fence_192 = Fn((V _arrowThis516, int _argc506, V x0_512, V z0_513, V x1_514, V z1_515, V[] _rest507) => {
double n_517 = 0;
n_517 = Max(1D, Round((Hypot((ToNum(x1_514) - ToNum(x0_512)), (ToNum(z1_515) - ToNum(z0_513))) / 2D)));
{
double i_518 = 0;
i_518 = 0D;
while (true) {
if (!((i_518 < n_517))) break;
V ax_520 = default;
V az_521 = default;
V bx_522 = default;
V bz_523 = default;
ax_520 = Add(x0_512, ((V)((((ToNum(x1_514) - ToNum(x0_512)) * i_518) / n_517))));
az_521 = Add(z0_513, ((V)((((ToNum(z1_515) - ToNum(z0_513)) * i_518) / n_517))));
bx_522 = Add(x0_512, ((V)((((ToNum(x1_514) - ToNum(x0_512)) * (i_518 + 1D)) / n_517))));
bz_523 = Add(z0_513, ((V)((((ToNum(z1_515) - ToNum(z0_513)) * (i_518 + 1D)) / n_517))));
Call(prop_179, V.Undef, ((V)((ToNum(Add(ax_520, bx_522)) / 2D))), ((V)((ToNum(Add(az_521, bz_523)) / 2D))), Fn((V _arrowThis530, int _argc524, V _a526, V _a527, V _a528, V _a529, V[] _rest525) => {
double m_531 = 0;
V g_532 = default;
Call(q_171, V.Undef, Arr(Arr(ax_520, az_521, ((V)(0D))), Arr(bx_522, bz_523, ((V)(0D))), Arr(bx_522, bz_523, ((V)(1.7))), Arr(ax_520, az_521, ((V)(1.7)))), Lit(ref _sh[29], _ln[29], ((V)("#ecdcbc"))));
m_531 = (Truthy(lo_165) ? (-1D) : Round((Hypot((ToNum(bx_522) - ToNum(ax_520)), (ToNum(bz_523) - ToNum(az_521))) / 0.36)));
g_532 = (Truthy(lo_165) ? V.Null : Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)("#6e5236")), ((V)(1D))), sv_164));
{
double j_533 = 0;
j_533 = 0D;
while (true) {
if (!((j_533 <= m_531))) break;
V x_535 = default;
V z_536 = default;
x_535 = Add(ax_520, ((V)((((ToNum(bx_522) - ToNum(ax_520)) * j_533) / m_531))));
z_536 = Add(az_521, ((V)((((ToNum(bz_523) - ToNum(az_521)) * j_533) / m_531))));
Call(ln_172, V.Undef, Arr(Arr(x_535, z_536, ((V)(0D))), Arr(x_535, z_536, ((V)(1.72)))), NewObj(0).V, g_532);
j_533++;
}
}
Call(ln_172, V.Undef, Arr(Arr(ax_520, az_521, ((V)(1.3))), Arr(bx_522, bz_523, ((V)(1.3)))), Lit(ref _sh[31], _ln[31], ((V)("#d8bf94")), ((V)(2.4))));
Call(ln_172, V.Undef, Arr(Arr(ax_520, az_521, ((V)(0.45))), Arr(bx_522, bz_523, ((V)(0.45)))), Lit(ref _sh[32], _ln[32], ((V)("#d8bf94")), ((V)(2.4))));
Call(ln_172, V.Undef, Arr(Arr(ax_520, az_521, ((V)(1.7))), Arr(bx_522, bz_523, ((V)(1.7)))), Lit(ref _sh[33], _ln[33], ((V)("#6e5236")), ((V)(1.6))));
return default;
}, 0, "", true));
i_518++;
}
}
return default;
}, 4, "", true);
Call(fence_192, V.Undef, ((V)((-16D))), ((V)((GZ_50 + 0.4))), ((V)((-7D))), ((V)((GZ_50 + 0.4))));
Call(fence_192, V.Undef, ((V)(3.5)), ((V)((GZ_50 + 0.4))), ((V)(16D)), ((V)((GZ_50 + 0.4))));
Call(fence_192, V.Undef, ((V)((-16D))), ((V)((-9D))), ((V)((-16D))), ((V)((GZ_50 + 0.4))));
Call(fence_192, V.Undef, ((V)(16D)), ((V)((-9D))), ((V)(16D)), ((V)((GZ_50 + 0.4))));
InvokeC(Arr(Arr(((V)((-11.5))), ((V)((GZ_50 + 2.2))), ((V)(1.15))), Arr(((V)((-7.8))), ((V)((GZ_50 + 3.4))), ((V)(0.9))), Arr(((V)(7.2)), ((V)((GZ_50 + 2.6))), ((V)(1.2))), Arr(((V)(11.8)), ((V)((GZ_50 + 1.6))), ((V)(0.95)))), "forEach", ref _mc378[32], Fn((V _arrowThis550, int _argc537, V _a539, V _a540, V _a541, V _a542, V[] _rest538) => {
V x_545 = default;
V z_547 = default;
V kk_549 = default;
{ V _t543 = ListOf(_a539);
{ V _t544 = GetIdx(_t543, 0D);
x_545 = _t544; }
{ V _t546 = GetIdx(_t543, 1D);
z_547 = _t546; }
{ V _t548 = GetIdx(_t543, 2D);
kk_549 = _t548; }
}
return Call(prop_179, V.Undef, x_545, z_547, Fn((V _arrowThis557, int _argc551, V _a553, V _a554, V _a555, V _a556, V[] _rest552) => {
IC[] _ic560 = _ic;
Tup p_558 = default;
double k_559 = 0;
p_558 = CallT(P_56, V.Undef, x_545, ((V)(0D)), z_547);
k_559 = (ToNum(p_558.Get(2)) * ToNum(kk_549));
Invoke(GetC(YG_16, "ST", ref _ic560[14]), "tree", sv_164, p_558.Get(0), p_558.Get(1), ((V)(((4.1 * k_559) / 140D))), GetC(GetC(YG_16, "ST", ref _ic560[12]), "LIVE", ref _ic560[13]), ((V)(Round(((ToNum(x_545) * 9D) + 200D)))), GetIdx(Arr(((V)("white")), ((V)("apple")), ((V)("pink")), ((V)("white"))), (Round(System.Math.Abs(ToNum(x_545))) % 4D)));
return default;
}, 0, "", true));
}, 1, "", true));
Call(prop_179, V.Undef, ((V)((-1.75))), ((V)(GZ_50)), Fn((V _arrowThis567, int _argc561, V _a563, V _a564, V _a565, V _a566, V[] _rest562) => {
MC[] _mc583 = _mc;
InvokeC(Arr(Arr(((V)(3.5)), ((V)(1D))), Arr(((V)((-7D))), ((V)((-1D))))), "forEach", ref _mc583[33], Fn((V _arrowThis579, int _argc568, V _a570, V _a571, V _a572, V _a573, V[] _rest569) => {
V g_580 = default;
V x_576 = default;
V sd_578 = default;
{ V _t574 = ListOf(_a570);
{ V _t575 = GetIdx(_t574, 0D);
x_576 = _t575; }
{ V _t577 = GetIdx(_t574, 1D);
sd_578 = _t577; }
}
if ((((ToNum(cam_180.Get(0)) - ToNum(x_576)) * ToNum(sd_578)) <= 0.05)) {
return default;
}
Call(q_171, V.Undef, Arr(Arr(x_576, ((V)(GZ_50)), ((V)(0D))), Arr(x_576, ((V)((GZ_50 + 6.4))), ((V)(0D))), Arr(x_576, ((V)((GZ_50 + 6.4))), ((V)(2.75))), Arr(x_576, ((V)((GZ_50 + 3.2))), ((V)(4.1))), Arr(x_576, ((V)(GZ_50)), ((V)(2.75)))), Lit(ref _sh[34], _ln[34], ((V)("#eadcc4"))));
g_580 = (Truthy(lo_165) ? V.Null : Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[35], _ln[35], ((V)("#d6c6aa")), ((V)(0.8)), ((V)(0.9))), sv_164));
if (Truthy(g_580)) {
{
double y_581 = 0;
y_581 = 0.25;
while (true) {
if (!((y_581 < 2.7))) break;
Call(ln_172, V.Undef, Arr(Arr(x_576, ((V)(GZ_50)), ((V)(y_581))), Arr(x_576, ((V)((GZ_50 + 6.4))), ((V)(y_581)))), NewObj(0).V, g_580);
y_581 = (y_581 + 0.24);
}
}
}
Call(q_171, V.Undef, Arr(Arr(x_576, ((V)(GZ_50)), ((V)(0D))), Arr(x_576, ((V)((GZ_50 + 6.4))), ((V)(0D))), Arr(x_576, ((V)((GZ_50 + 6.4))), ((V)(0.16))), Arr(x_576, ((V)(GZ_50)), ((V)(0.16)))), Lit(ref _sh[36], _ln[36], ((V)("#b5ab9e"))));
return default;
}, 1, "", true));
Call(q_171, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(2.75))), Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(2.75)))), Lit(ref _sh[37], _ln[37], ((V)("url(#hcWall)")), ((V)("#4b3b22")), ((V)(1.6))));
if (!(Truthy(lo_165))) {
V g_584 = default;
g_584 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[38], _ln[38], ((V)("#dccdb3")), ((V)(0.8)), ((V)(0.9))), sv_164);
{
double y_585 = 0;
y_585 = 0.25;
while (true) {
if (!((y_585 < 2.7))) break;
Call(ln_172, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(y_585))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(y_585)))), NewObj(0).V, g_584);
y_585 = (y_585 + 0.24);
}
}
}
Call(q_171, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0.16))), Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0.16)))), Lit(ref _sh[39], _ln[39], ((V)("#bdb3a6"))));
Call(q_171, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_50 + 3.2))), ((V)(4.1))), Arr(((V)((-7.2))), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[40], _ln[40], ((V)("url(#hcRoof)")), ((V)("#4b3b22")), ((V)(1.6)), ((V)("round"))));
if (!(Truthy(lo_165))) {
V g_587 = default;
g_587 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[41], _ln[41], ((V)("#8a4434")), ((V)(0.9)), ((V)(0.55))), sv_164);
{
double f_588 = 0;
f_588 = 0.14;
while (true) {
if (!((f_588 < 1D))) break;
Call(ln_172, V.Undef, Arr(Arr(((V)((-7.1))), ((V)(((GZ_50 - 0.15) + (3.35 * f_588)))), ((V)((2.72 + (1.38 * f_588))))), Arr(((V)(3.6)), ((V)(((GZ_50 - 0.15) + (3.35 * f_588)))), ((V)((2.72 + (1.38 * f_588)))))), NewObj(0).V, g_587);
f_588 = (f_588 + 0.16);
}
}
}
Call(ln_172, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_50 + 3.2))), ((V)(4.1))), Arr(((V)(3.7)), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[42], _ln[42], ((V)("#8a4434")), ((V)(2.2))));
Call(ln_172, V.Undef, Arr(Arr(((V)(3.7)), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[43], _ln[43], ((V)("#8a4434")), ((V)(1.6))));
Call(ln_172, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)((-7.2))), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[44], _ln[44], ((V)("#8a4434")), ((V)(1.6))));
Call(q_171, V.Undef, Arr(Arr(((V)((-7.2))), ((V)(GZ_50)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_50)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_50)), ((V)(2.76))), Arr(((V)((-7.2))), ((V)(GZ_50)), ((V)(2.76)))), Lit(ref _sh[45], _ln[45], ((V)("#e7e2d8"))));
Call(wr_174, V.Undef, ((V)((-7D))), ((V)(2.5)), ((V)(3.5)), ((V)(2.68)), Lit(ref _sh[46], _ln[46], ((V)("#3a2a3a")), ((V)(0.08))));
Call(q_171, V.Undef, Arr(Arr(((V)((-1.9))), ((V)(GZ_50)), ((V)(2.7))), Arr(((V)(1.9)), ((V)(GZ_50)), ((V)(2.7))), Arr(((V)(0D)), ((V)(GZ_50)), ((V)(4.05)))), Lit(ref _sh[47], _ln[47], ((V)("#f6eedf")), ((V)("#4b3b22")), ((V)(1.4))));
{
Tup a_590 = default;
Tup b_591 = default;
Tup c_592 = default;
a_590 = CallT(wp_173, V.Undef, ((V)((-2.05))), ((V)(2.62)));
b_591 = CallT(wp_173, V.Undef, ((V)(0D)), ((V)(4.2)));
c_592 = CallT(wp_173, V.Undef, ((V)(2.05)), ((V)(2.62)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[48], _ln[48], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_590.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_590.Get(1))).S("L").V(Call(r2_20, V.Undef, b_591.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_591.Get(1))).S("L").V(Call(r2_20, V.Undef, c_592.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_592.Get(1))).End())), ((V)("none")), ((V)("#9a4e3e")), ((V)(4.5)), ((V)("round"))), sv_164);
}
if (!(Truthy(lo_165))) {
Tup v_593 = default;
v_593 = CallT(wp_173, V.Undef, ((V)(0D)), ((V)(3.35)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[49], _ln[49], Call(r2_20, V.Undef, v_593.Get(0)), Call(r2_20, V.Undef, v_593.Get(1)), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(k0_175))))), ((V)("#e4d6bf")), ((V)("#c9b89c")), ((V)(1D))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[50], _ln[50], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(v_593.Get(0)) - (0.16 * ToNum(k0_175))))))).S(" ").V(Call(r2_20, V.Undef, v_593.Get(1))).S("H").V(Call(r2_20, V.Undef, Add(v_593.Get(0), ((V)((0.16 * ToNum(k0_175))))))).S("M").V(Call(r2_20, V.Undef, v_593.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(v_593.Get(1)) - (0.16 * ToNum(k0_175))))))).S("V").V(Call(r2_20, V.Undef, Add(v_593.Get(1), ((V)((0.16 * ToNum(k0_175))))))).End())), ((V)("#c9b89c")), ((V)(1D))), sv_164);
}
Call(wr_174, V.Undef, ((V)(3.18)), ((V)(0.1)), ((V)(3.3)), ((V)(2.7)), Lit(ref _sh[51], _ln[51], ((V)("#e2ddd2")), ((V)("#c9c2b4")), ((V)(0.6))));
Call(wr_174, V.Undef, ((V)((-1.35))), ((V)(0D)), ((V)(1.35)), ((V)(2.22)), Lit(ref _sh[52], _ln[52], ((V)("#e6dccb"))));
Call(wr_174, V.Undef, ((V)((-1.25))), ((V)(0D)), ((V)(1.25)), ((V)(2.12)), Lit(ref _sh[53], _ln[53], ((V)("url(#hcDoor)"))));
{
double r_594 = 0;
r_594 = 0D;
while (true) {
if (!((r_594 < 4D))) break;
double y0_596 = 0;
double y1_597 = 0;
y0_596 = (r_594 * 0.53);
y1_597 = (y0_596 + 0.53);
if (Truthy((lo_165 is var _t598 && !Truthy(_t598) ? _t598 : ((r_594 < 3D) ? V.True : V.False)))) {
goto _cont595;
}
if (!(Truthy(lo_165))) {
Call(ln_172, V.Undef, Arr(Arr(((V)((-1.25))), ((V)(GZ_50)), ((V)(y1_597))), Arr(((V)(1.25)), ((V)(GZ_50)), ((V)(y1_597)))), Lit(ref _sh[54], _ln[54], ((V)("#d3c8b4")), ((V)(1.2))));
}
{
double c_599 = 0;
c_599 = 0D;
while (true) {
if (!((c_599 < 4D))) break;
double x0_601 = 0;
x0_601 = ((-1.18) + (c_599 * 0.6));
if ((r_594 == 3D)) {
Call(wr_174, V.Undef, ((V)((x0_601 + 0.05))), ((V)((y0_596 + 0.14))), ((V)((x0_601 + 0.5))), ((V)((y0_596 + 0.42))), Lit(ref _sh[55], _ln[55], ((V)("url(#hcGlass)")), ((V)("#cfc4b0")), ((V)(1D))));
} else {
Call(wr_174, V.Undef, ((V)((x0_601 + 0.05))), ((V)((y0_596 + 0.1))), ((V)((x0_601 + 0.5))), ((V)((y0_596 + 0.42))), Lit(ref _sh[56], _ln[56], ((V)("none")), ((V)("#d8cdb9")), ((V)(1D))));
}
c_599++;
}
}
_cont595: ;
r_594++;
}
}
if (!(Truthy(lo_165))) {
Call(wr_174, V.Undef, ((V)((-0.16))), ((V)(0.5)), ((V)(0.16)), ((V)(0.55)), Lit(ref _sh[57], _ln[57], ((V)("#9a9488")), ((V)(1D))));
}
Call(wr_174, V.Undef, ((V)((-2.45))), ((V)(0D)), ((V)((-1.75))), ((V)(2.08)), Lit(ref _sh[58], _ln[58], ((V)("#7fa3c4"))));
Call(wr_174, V.Undef, ((V)((-2.4))), ((V)(0D)), ((V)((-1.8))), ((V)(2.03)), Lit(ref _sh[59], _ln[59], ((V)("#8fb2d2"))));
Call(wr_174, V.Undef, ((V)((-2.3))), ((V)(1.3)), ((V)((-1.9))), ((V)(1.9)), Lit(ref _sh[60], _ln[60], ((V)("url(#hcGlass)"))));
{
Tup k_602 = default;
k_602 = CallT(wp_173, V.Undef, ((V)((-1.88))), ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[61], _ln[61], Call(r2_20, V.Undef, k_602.Get(0)), Call(r2_20, V.Undef, k_602.Get(1)), ((V)(1.6)), ((V)("#e6c060"))), sv_164);
}
Call(wr_174, V.Undef, ((V)((-4.9))), ((V)(0.95)), ((V)((-3.5))), ((V)(2.05)), Lit(ref _sh[62], _ln[62], ((V)("#ffffff"))));
Call(wr_174, V.Undef, ((V)((-4.83))), ((V)(1.02)), ((V)((-3.57))), ((V)(1.98)), Lit(ref _sh[63], _ln[63], ((V)("url(#hcGlass)"))));
Call(ln_172, V.Undef, Arr(Arr(((V)((-4.2))), ((V)(GZ_50)), ((V)(1.02))), Arr(((V)((-4.2))), ((V)(GZ_50)), ((V)(1.98)))), Lit(ref _sh[64], _ln[64], ((V)("#ffffff")), ((V)(1.6))));
Call(ln_172, V.Undef, Arr(Arr(((V)((-4.83))), ((V)(GZ_50)), ((V)(1.5))), Arr(((V)((-3.57))), ((V)(GZ_50)), ((V)(1.5)))), Lit(ref _sh[65], _ln[65], ((V)("#ffffff")), ((V)(1.6))));
Call(wr_174, V.Undef, ((V)((-5.25))), ((V)(0.95)), ((V)((-4.95))), ((V)(2.05)), Lit(ref _sh[66], _ln[66], ((V)("#6f8fb0"))));
Call(wr_174, V.Undef, ((V)((-3.45))), ((V)(0.95)), ((V)((-3.15))), ((V)(2.05)), Lit(ref _sh[67], _ln[67], ((V)("#6f8fb0"))));
Call(wr_174, V.Undef, ((V)((-4.95))), ((V)(0.8)), ((V)((-3.45))), ((V)(0.95)), Lit(ref _sh[68], _ln[68], ((V)("#a8764a"))));
if (!(Truthy(lo_165))) {
InvokeC(Arr(Arr(((V)((-4.8))), ((V)("#ff6f91"))), Arr(((V)((-4.55))), ((V)("#ffd84a"))), Arr(((V)((-4.3))), ((V)("#ff9fd0"))), Arr(((V)((-4.05))), ((V)("#ffffff"))), Arr(((V)((-3.8))), ((V)("#ff6f91"))), Arr(((V)((-3.6))), ((V)("#ffd84a")))), "forEach", ref _mc583[34], Fn((V _arrowThis614, int _argc603, V _a605, V _a606, V _a607, V _a608, V[] _rest604) => {
Tup p_615 = default;
V x_611 = default;
V col_613 = default;
{ V _t609 = ListOf(_a605);
{ V _t610 = GetIdx(_t609, 0D);
x_611 = _t610; }
{ V _t612 = GetIdx(_t609, 1D);
col_613 = _t612; }
}
p_615 = CallT(wp_173, V.Undef, x_611, ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[69], _ln[69], Call(r2_20, V.Undef, p_615.Get(0)), Call(r2_20, V.Undef, p_615.Get(1)), ((V)(2.4)), ((V)("#5fa84c"))), sv_164);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[70], _ln[70], Call(r2_20, V.Undef, p_615.Get(0)), Call(r2_20, V.Undef, ((V)((ToNum(p_615.Get(1)) - 1.5)))), ((V)(1.7)), col_613), sv_164);
return default;
}, 1, "", true));
}
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc583[35], Fn((V _arrowThis623, int _argc616, V x_622, V _a619, V _a620, V _a621, V[] _rest617) => {
Tup p_624 = default;
p_624 = CallT(wp_173, V.Undef, x_622, ((V)(1.95)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[71], _ln[71], Call(r2_20, V.Undef, ((V)((ToNum(p_624.Get(0)) - 2.2)))), Call(r2_20, V.Undef, ((V)((ToNum(p_624.Get(1)) - 4D)))), ((V)(4.4)), ((V)(7D)), ((V)(1.4)), ((V)("#3a3a44"))), sv_164);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[72], _ln[72], Call(r2_20, V.Undef, ((V)((ToNum(p_624.Get(0)) - 1.4)))), Call(r2_20, V.Undef, ((V)((ToNum(p_624.Get(1)) - 3D)))), ((V)(2.8)), ((V)(4.6)), ((V)(0.8)), ((V)("#fff2c4"))), sv_164);
return default;
}, 1, "", true));
return default;
}, 0, "", true));
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc378[38], Fn((V _arrowThis632, int _argc625, V x_631, V _a628, V _a629, V _a630, V[] _rest626) => {
return Call(prop_179, V.Undef, x_631, ((V)((GZ_50 - 0.25))), Fn((V _arrowThis639, int _argc633, V _a635, V _a636, V _a637, V _a638, V[] _rest634) => {
MC[] _mc656 = _mc;
Tup p_640 = default;
V k_641 = default;
p_640 = CallT(P_56, V.Undef, x_631, ((V)(0D)), ((V)((GZ_50 - 0.25))));
k_641 = p_640.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[73], _ln[73], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_640.Get(0)) - (0.16 * ToNum(k_641))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_640.Get(1)) - (0.3 * ToNum(k_641))))))).S("L").V(Call(r2_20, V.Undef, Add(p_640.Get(0), ((V)((0.16 * ToNum(k_641))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_640.Get(1)) - (0.3 * ToNum(k_641))))))).S("L").V(Call(r2_20, V.Undef, Add(p_640.Get(0), ((V)((0.12 * ToNum(k_641))))))).S(" ").V(Call(r2_20, V.Undef, p_640.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_640.Get(0)) - (0.12 * ToNum(k_641))))))).S(" ").V(Call(r2_20, V.Undef, p_640.Get(1))).S("Z").End())), ((V)("#c96a44"))), sv_164);
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.42))), ((V)(0.14))), Arr(((V)(0.08)), ((V)((-0.46))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.55))), ((V)(0.13)))), "forEach", ref _mc656[36], Fn((V _arrowThis655, int _argc642, V _a644, V _a645, V _a646, V _a647, V[] _rest643) => {
V a_650 = default;
V b_652 = default;
V r_654 = default;
{ V _t648 = ListOf(_a644);
{ V _t649 = GetIdx(_t648, 0D);
a_650 = _t649; }
{ V _t651 = GetIdx(_t648, 1D);
b_652 = _t651; }
{ V _t653 = GetIdx(_t648, 2D);
r_654 = _t653; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[74], _ln[74], Call(r2_20, V.Undef, Add(p_640.Get(0), ((V)((ToNum(a_650) * ToNum(k_641)))))), Call(r2_20, V.Undef, Add(p_640.Get(1), ((V)((ToNum(b_652) * ToNum(k_641)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_654) * ToNum(k_641))))), ((V)("#58a64a"))), sv_164);
}, 1, "", true));
if (!(Truthy(lo_165))) {
InvokeC(Arr(Arr(((V)((-0.08))), ((V)((-0.5)))), Arr(((V)(0.07)), ((V)((-0.56)))), Arr(((V)(0.02)), ((V)((-0.44))))), "forEach", ref _mc656[37], Fn((V _arrowThis669, int _argc657, V _a659, V i_663, V _a661, V _a662, V[] _rest658) => {
V a_666 = default;
V b_668 = default;
{ V _t664 = ListOf(_a659);
{ V _t665 = GetIdx(_t664, 0D);
a_666 = _t665; }
{ V _t667 = GetIdx(_t664, 1D);
b_668 = _t667; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[75], _ln[75], Call(r2_20, V.Undef, Add(p_640.Get(0), ((V)((ToNum(a_666) * ToNum(k_641)))))), Call(r2_20, V.Undef, Add(p_640.Get(1), ((V)((ToNum(b_668) * ToNum(k_641)))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_641))))), GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_663)), sv_164);
}, 2, "", true));
}
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-4.5))), ((V)((-16D)))), Arr(((V)(4.5)), ((V)(16D)))), "forEach", ref _mc378[46], Fn((V _arrowThis681, int _argc670, V _a672, V _a673, V _a674, V _a675, V[] _rest671) => {
V x0_678 = default;
V x1_680 = default;
{ V _t676 = ListOf(_a672);
{ V _t677 = GetIdx(_t676, 0D);
x0_678 = _t677; }
{ V _t679 = GetIdx(_t676, 1D);
x1_680 = _t679; }
}
{
double x_682 = 0;
x_682 = Min(ToNum(x0_678), ToNum(x1_680));
while (true) {
if (!((x_682 < Max(ToNum(x0_678), ToNum(x1_680))))) break;
double x2_684 = 0;
x2_684 = (x_682 + 0.2);
Call(prop_179, V.Undef, ((V)(x2_684)), ((V)((GZ_50 - 0.35))), Fn((V _arrowThis691, int _argc685, V _a687, V _a688, V _a689, V _a690, V[] _rest686) => {
MC[] _mc710 = _mc;
IC[] _ic711 = _ic;
Tup p_692 = default;
V k_693 = default;
V g_694 = default;
V HB_695 = default;
p_692 = CallT(P_56, V.Undef, ((V)(x2_684)), ((V)(0D)), ((V)((GZ_50 - 0.35))));
k_693 = p_692.Get(2);
g_694 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, sv_164);
HB_695 = Arr(Arr(((V)((-0.24))), ((V)((-0.34))), ((V)(0.3))), Arr(((V)(0.04)), ((V)((-0.46))), ((V)(0.34))), Arr(((V)(0.26)), ((V)((-0.32))), ((V)(0.28))));
if (!(Truthy(lo_165))) {
InvokeC(GetC(YG_16, "ST", ref _ic711[15]), "P", ref _mc710[41], g_694, InvokeC(InvokeC(HB_695, "map", ref _mc710[39], Fn((V _arrowThis709, int _argc696, V _a698, V _a699, V _a700, V _a701, V[] _rest697) => {
V a_704 = default;
V b_706 = default;
V r_708 = default;
{ V _t702 = ListOf(_a698);
{ V _t703 = GetIdx(_t702, 0D);
a_704 = _t703; }
{ V _t705 = GetIdx(_t702, 1D);
b_706 = _t705; }
{ V _t707 = GetIdx(_t702, 2D);
r_708 = _t707; }
}
return Call(circ_177, V.Undef, Add(p_692.Get(0), ((V)((ToNum(a_704) * ToNum(k_693))))), Add(p_692.Get(1), ((V)((ToNum(b_706) * ToNum(k_693))))), ((V)(((ToNum(r_708) * ToNum(k_693)) + 1.4))));
}, 1, "", true)), "join", ref _mc710[40], ((V)(""))), ((V)("#4b3b22")));
}
InvokeC(GetC(YG_16, "ST", ref _ic711[16]), "P", ref _mc710[44], g_694, InvokeC(InvokeC(HB_695, "map", ref _mc710[42], Fn((V _arrowThis725, int _argc712, V _a714, V _a715, V _a716, V _a717, V[] _rest713) => {
V a_720 = default;
V b_722 = default;
V r_724 = default;
{ V _t718 = ListOf(_a714);
{ V _t719 = GetIdx(_t718, 0D);
a_720 = _t719; }
{ V _t721 = GetIdx(_t718, 1D);
b_722 = _t721; }
{ V _t723 = GetIdx(_t718, 2D);
r_724 = _t723; }
}
return Call(circ_177, V.Undef, Add(p_692.Get(0), ((V)((ToNum(a_720) * ToNum(k_693))))), Add(p_692.Get(1), ((V)((ToNum(b_722) * ToNum(k_693))))), ((V)((ToNum(r_724) * ToNum(k_693)))));
}, 1, "", true)), "join", ref _mc710[43], ((V)(""))), ((V)("#3f9e37")));
if (!(Truthy(lo_165))) {
InvokeC(GetC(YG_16, "ST", ref _ic711[17]), "P", ref _mc710[45], g_694, Add(Call(circ_177, V.Undef, ((V)((ToNum(p_692.Get(0)) - (0.02 * ToNum(k_693))))), ((V)((ToNum(p_692.Get(1)) - (0.52 * ToNum(k_693))))), ((V)((0.2 * ToNum(k_693))))), Call(circ_177, V.Undef, ((V)((ToNum(p_692.Get(0)) - (0.28 * ToNum(k_693))))), ((V)((ToNum(p_692.Get(1)) - (0.4 * ToNum(k_693))))), ((V)((0.15 * ToNum(k_693)))))), ((V)("#6cc24f")));
}
return default;
}, 0, "", true));
x_682 = (x_682 + 0.42);
}
}
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(5.6)), ((V)(6.5))), Arr(((V)((-5.8))), ((V)(5.6))), Arr(((V)((-12.4))), ((V)(2.2))), Arr(((V)(12.6)), ((V)(0.6))), Arr(((V)((-10.6))), ((V)((-4.4)))), Arr(((V)(11.2)), ((V)((-5.4)))), Arr(((V)((-13.4))), ((V)((-1.4)))), Arr(((V)(13.2)), ((V)(4.6)))), "forEach", ref _mc378[47], Fn((V _arrowThis737, int _argc726, V _a728, V _a729, V _a730, V _a731, V[] _rest727) => {
V tx_734 = default;
V tz_736 = default;
{ V _t732 = ListOf(_a728);
{ V _t733 = GetIdx(_t732, 0D);
tx_734 = _t733; }
{ V _t735 = GetIdx(_t732, 1D);
tz_736 = _t735; }
}
return Call(prop_179, V.Undef, tx_734, tz_736, Fn((V _arrowThis744, int _argc738, V _a740, V _a741, V _a742, V _a743, V[] _rest739) => {
IC[] _ic747 = _ic;
Tup p_745 = default;
V k_746 = default;
p_745 = CallT(P_56, V.Undef, tx_734, ((V)(0D)), tz_736);
k_746 = p_745.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[76], _ln[76], Call(r2_20, V.Undef, ((V)((ToNum(p_745.Get(0)) - (0.4 * ToNum(k_746)))))), Call(r2_20, V.Undef, Add(p_745.Get(1), ((V)((0.05 * ToNum(k_746)))))), Call(r2_20, V.Undef, ((V)((1.1 * ToNum(k_746))))), Call(r2_20, V.Undef, ((V)((0.25 * ToNum(k_746))))), ((V)("#2a4a20")), ((V)(0.25))), sv_164);
Invoke(GetC(YG_16, "ST", ref _ic747[20]), "tree", sv_164, p_745.Get(0), p_745.Get(1), ((V)(((3.6 * ToNum(k_746)) / 140D))), GetC(GetC(YG_16, "ST", ref _ic747[18]), "LIVE", ref _ic747[19]), ((V)(Round((((ToNum(tx_734) * 7D) + (ToNum(tz_736) * 3D)) + 300D)))), GetIdx(Arr(((V)("apple")), ((V)("white")), ((V)("pink"))), (Round(System.Math.Abs(ToNum(Add(tx_734, tz_736)))) % 3D)));
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-5.4))), ((V)(1.6))), Arr(((V)(5.2)), ((V)(1.2))), Arr(((V)((-6.8))), ((V)(3.4))), Arr(((V)(6.4)), ((V)(3.6))), Arr(((V)((-9.5))), ((V)(0.2))), Arr(((V)(9.8)), ((V)((-1.2))))), "forEach", ref _mc378[52], Fn((V _arrowThis760, int _argc748, V _a750, V i_754, V _a752, V _a753, V[] _rest749) => {
V x_757 = default;
V z_759 = default;
{ V _t755 = ListOf(_a750);
{ V _t756 = GetIdx(_t755, 0D);
x_757 = _t756; }
{ V _t758 = GetIdx(_t755, 1D);
z_759 = _t758; }
}
return Call(prop_179, V.Undef, x_757, z_759, Fn((V _arrowThis767, int _argc761, V _a763, V _a764, V _a765, V _a766, V[] _rest762) => {
MC[] _mc777 = _mc;
Tup p_768 = default;
V k_769 = default;
V st_770 = default;
V fl_771 = default;
p_768 = CallT(P_56, V.Undef, x_757, ((V)(0D)), z_759);
k_769 = p_768.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[77], _ln[77], Call(r2_20, V.Undef, p_768.Get(0)), Call(r2_20, V.Undef, p_768.Get(1)), Call(r2_20, V.Undef, ((V)((0.7 * ToNum(k_769))))), Call(r2_20, V.Undef, ((V)((0.16 * ToNum(k_769))))), ((V)("#8a5a34")), ((V)(0.85))), sv_164);
st_770 = Arr();
fl_771 = NewObj(0).V;
{
double j_772 = 0;
j_772 = 0D;
while (true) {
if (!((j_772 < 7D))) break;
double a_774 = 0;
V c_775 = default;
double h_776 = 0;
a_774 = ((-0.55) + (j_772 * 0.18));
c_775 = GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#ff9fd0"))), (ToNum(Add(i_754, ((V)(j_772)))) % 4D));
h_776 = ((System.Math.Abs(FdLibm.Sin((j_772 * 1.7))) * 0.1) * ToNum(k_769));
PushC(st_770, ref _mc777[48], Call(circ_177, V.Undef, Add(p_768.Get(0), ((V)((a_774 * ToNum(k_769))))), ((V)(((ToNum(p_768.Get(1)) - (0.12 * ToNum(k_769))) - h_776))), ((V)((0.07 * ToNum(k_769))))));
PushC(SetK(fl_771, c_775, (GetK(fl_771, c_775) is var _t778 && Truthy(_t778) ? _t778 : Arr())), ref _mc777[49], Call(circ_177, V.Undef, Add(p_768.Get(0), ((V)((a_774 * ToNum(k_769))))), ((V)(((ToNum(p_768.Get(1)) - (0.2 * ToNum(k_769))) - h_776))), ((V)((0.055 * ToNum(k_769))))));
j_772++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[78], _ln[78], InvokeC(st_770, "join", ref _mc777[50], ((V)(""))), ((V)("#58a64a"))), sv_164);
{
foreach (V _k779 in ForInKeys(fl_771)) {
V c_780 = default;
c_780 = _k779;
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[79], _ln[79], InvokeC(GetK(fl_771, c_780), "join", ref _mc777[51], ((V)(""))), c_780), sv_164);
}
}
return default;
}, 0, "", true));
}, 2, "", true));
Call(prop_179, V.Undef, ((V)(4.9)), ((V)(4.6)), Fn((V _arrowThis787, int _argc781, V _a783, V _a784, V _a785, V _a786, V[] _rest782) => {
Tup p_788 = default;
V k_789 = default;
V b_790 = default;
p_788 = CallT(P_56, V.Undef, ((V)(4.9)), ((V)(0D)), ((V)(4.6)));
k_789 = p_788.Get(2);
b_790 = Fn((V _arrowThis799, int _argc791, V dx_797, V dy_798, V _a795, V _a796, V[] _rest792) => {
V cx_800 = default;
V cy_801 = default;
double r_802 = 0;
cx_800 = Add(p_788.Get(0), ((V)((ToNum(dx_797) * ToNum(k_789)))));
cy_801 = Add(p_788.Get(1), ((V)((ToNum(dy_798) * ToNum(k_789)))));
r_802 = (0.12 * ToNum(k_789));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[80], _ln[80], Call(r2_20, V.Undef, cx_800), Call(r2_20, V.Undef, cy_801), Call(r2_20, V.Undef, ((V)(r_802))), ((V)("url(#hcBall)"))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[81], _ln[81], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(cx_800) - r_802))))).S(" ").V(Call(r2_20, V.Undef, cy_801)).S("H").V(Call(r2_20, V.Undef, Add(cx_800, ((V)(r_802))))).S("M").V(Call(r2_20, V.Undef, cx_800)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(cy_801) - r_802))))).S("V").V(Call(r2_20, V.Undef, Add(cy_801, ((V)(r_802))))).End())), ((V)("none")), ((V)("#7a3410")), ((V)(0.7)), ((V)(0.8))), sv_164);
return default;
}, 2, "", true);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[82], _ln[82], Call(r2_20, V.Undef, ((V)((ToNum(p_788.Get(0)) - (0.1 * ToNum(k_789)))))), Call(r2_20, V.Undef, p_788.Get(1)), Call(r2_20, V.Undef, ((V)((0.4 * ToNum(k_789))))), Call(r2_20, V.Undef, ((V)((0.07 * ToNum(k_789))))), ((V)("#2a4a20")), ((V)(0.25))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_788.Get(0)) - (0.3 * ToNum(k_789))))))).S(" ").V(Call(r2_20, V.Undef, p_788.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_788.Get(1)) - (0.55 * ToNum(k_789))))))).S("M").V(Call(r2_20, V.Undef, Add(p_788.Get(0), ((V)((0.3 * ToNum(k_789))))))).S(" ").V(Call(r2_20, V.Undef, p_788.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_788.Get(1)) - (0.55 * ToNum(k_789))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_788.Get(0)) - (0.32 * ToNum(k_789))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_788.Get(1)) - (0.3 * ToNum(k_789))))))).S("H").V(Call(r2_20, V.Undef, Add(p_788.Get(0), ((V)((0.32 * ToNum(k_789))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_788.Get(0)) - (0.32 * ToNum(k_789))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_788.Get(1)) - (0.55 * ToNum(k_789))))))).S("H").V(Call(r2_20, V.Undef, Add(p_788.Get(0), ((V)((0.32 * ToNum(k_789))))))).End())), ((V)("#4a4a56")), ((V)(1.4)), ((V)("round"))), sv_164);
Call(b_790, V.Undef, ((V)((-0.14))), ((V)((-0.43))));
Call(b_790, V.Undef, ((V)(0.14)), ((V)((-0.43))));
Call(b_790, V.Undef, ((V)(0.02)), ((V)((-0.15))));
return default;
}, 0, "", true));
Call(prop_179, V.Undef, ((V)((-5D))), ((V)(5.2)), Fn((V _arrowThis809, int _argc803, V _a805, V _a806, V _a807, V _a808, V[] _rest804) => {
Tup p_810 = default;
V k_811 = default;
p_810 = CallT(P_56, V.Undef, ((V)((-5D))), ((V)(0D)), ((V)(5.2)));
k_811 = p_810.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[84], _ln[84], Call(r2_20, V.Undef, p_810.Get(0)), Call(r2_20, V.Undef, p_810.Get(1)), Call(r2_20, V.Undef, ((V)((0.3 * ToNum(k_811))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_811))))), ((V)("#2a4a20")), ((V)(0.22))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[85], _ln[85], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_810.Get(0)) - (0.28 * ToNum(k_811))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_810.Get(1)) - (0.02 * ToNum(k_811))))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(p_810.Get(0)) - (0.1 * ToNum(k_811))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_810.Get(1)) - (0.1 * ToNum(k_811))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_810.Get(0), ((V)((0.02 * ToNum(k_811))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_810.Get(1)) - (0.04 * ToNum(k_811))))))).S("L").V(Call(r2_20, V.Undef, Add(p_810.Get(0), ((V)((0.06 * ToNum(k_811))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_810.Get(1), ((V)((0.02 * ToNum(k_811))))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_810.Get(0)) - (0.3 * ToNum(k_811))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_810.Get(1), ((V)((0.04 * ToNum(k_811))))))).S("Z").End())), ((V)("#ff8fb8")), ((V)("#e0608e")), ((V)(0.8))), sv_164);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[86], _ln[86], Call(r2_20, V.Undef, Add(p_810.Get(0), ((V)((0.1 * ToNum(k_811)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_810.Get(1)) - (0.24 * ToNum(k_811)))))), Call(r2_20, V.Undef, ((V)((0.08 * ToNum(k_811))))), Call(r2_20, V.Undef, ((V)((0.24 * ToNum(k_811))))), ((V)(1.2)), ((V)("#5cc2ff")), ((V)("#2f86c8")), ((V)(0.7))), sv_164);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[87], _ln[87], Call(r2_20, V.Undef, Add(p_810.Get(0), ((V)((0.11 * ToNum(k_811)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_810.Get(1)) - (0.29 * ToNum(k_811)))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_811))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_811))))), ((V)(0.8)), ((V)("#f0f4f8"))), sv_164);
return default;
}, 0, "", true));
InvokeC(InvokeC(props_178, "sort", ref _mc378[53], Fn((V _arrowThis828, int _argc820, V a_826, V b_827, V _a824, V _a825, V[] _rest821) => {
return ((V)((ToNum(GetI(b_827, 0)) - ToNum(GetI(a_826, 0)))));
}, 2, "", true)), "forEach", ref _mc378[54], Fn((V _arrowThis819, int _argc812, V p_818, V _a815, V _a816, V _a817, V[] _rest813) => {
return InvokeK(p_818, ((V)(1D)));
}, 1, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[88], _ln[88], ((V)((-XM_182))), ((V)((-20D))), Add(W_39, ((V)((2D * XM_182)))), Add(H_40, ((V)(40D))), ((V)("url(#hcSun)")), ((V)(0.25)), ((V)("translate(-180 -300) scale(2.2)"))), sv_164);
return default;
}, 2, "drawCourt", false);
drawHoop_91 = Fn((V _self829, int _argc830, V t_836, V _a833, V _a834, V _a835, V[] _rest831) => {
MC[] _mc871 = _mc;
IC[] _ic861 = _ic;
V moving_837 = default;
V swaying_838 = default;
V sun_839 = default;
V gq_840 = default;
Tup pb_841 = default;
Tup pt_842 = default;
double pw_843 = 0;
Tup pd_844 = default;
Tup a1_845 = default;
Tup a2_846 = default;
Tup a3_847 = default;
Tup a4_848 = default;
V bp_849 = default;
V bq_850 = default;
V box_851 = default;
Tup br_852 = default;
Tup c_853 = default;
V arc_854 = default;
double sw_855 = 0;
JsStrBuf nd_856 = null;
V ring_857 = default;
V r0_858 = default;
V r1_859 = default;
V r2b_860 = default;
if (_self829.IsNullish) _self829 = GlobalV;
moving_837 = ((System.Math.Abs((ToNum(hx_87) - ToNum((lastHx_90.IsNullish ? ((V)(1000000000D)) : lastHx_90)))) > 0.0001) ? V.True : V.False);
swaying_838 = (((ToNum(t_836) - ToNum(netAt_89)) < 1600D) ? V.True : V.False);
if (((!(Truthy(moving_837)) && !(Truthy(swaying_838))) && !lastHx_90.IsNullish)) {
return default;
}
lastHx_90 = hx_87;
SetC(backG_82, "innerHTML", ((V)("")), ref _ic861[21]);
SetC(frontG_85, "innerHTML", ((V)("")), ref _ic861[22]);
InvokeC(InvokeC(shG_80, "querySelectorAll", ref _mc871[56], ((V)(".hs"))), "forEach", ref _mc871[57], Fn((V _arrowThis869, int _argc862, V e_868, V _a865, V _a866, V _a867, V[] _rest863) => {
MC[] _mc870 = _mc;
return InvokeC(e_868, "remove", ref _mc870[55]);
}, 1, "", true));
sun_839 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[89], _ln[89], ((V)("hs")), ((V)(0.2))), shG_80);
InvokeC(shG_80, "insertBefore", ref _mc871[58], sun_839, GetC(shG_80, "firstChild", ref _ic861[23]));
gq_840 = Fn((V _arrowThis879, int _argc872, V pts_878, V _a875, V _a876, V _a877, V[] _rest873) => {
MC[] _mc893 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_878, "map", ref _mc893[59], Fn((V _arrowThis891, int _argc880, V _a882, V _a883, V _a884, V _a885, V[] _rest881) => {
Tup s_892 = default;
V x_888 = default;
V z_890 = default;
{ V _t886 = ListOf(_a882);
{ V _t887 = GetIdx(_t886, 0D);
x_888 = _t887; }
{ V _t889 = GetIdx(_t886, 1D);
z_890 = _t889; }
}
s_892 = CallT(P_56, V.Undef, x_888, ((V)(0D)), z_890);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_892.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_892.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc893[60], ((V)("L")))).S("Z").End())), ((V)("#2a2034"))), sun_839);
}, 1, "", true);
Call(gq_840, V.Undef, Arr(Arr(((V)((ToNum(hx_87) - 0.06))), ((V)(PZ_49))), Arr(Add(hx_87, ((V)(0.06))), ((V)(PZ_49))), Arr(Add(hx_87, ((V)(1.05))), ((V)((PZ_49 - 3.2)))), Arr(Add(hx_87, ((V)(0.93))), ((V)((PZ_49 - 3.2))))));
Call(gq_840, V.Undef, Arr(Arr(Add(hx_87, ((V)(0.95))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_87, ((V)(2.55))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_87, ((V)(2.75))), ((V)((PZ_49 - 4.05)))), Arr(Add(hx_87, ((V)(1.15))), ((V)((PZ_49 - 4.05))))));
pb_841 = CallT(P_56, V.Undef, hx_87, ((V)(0D)), ((V)(PZ_49)));
pt_842 = CallT(P_56, V.Undef, hx_87, ((V)(3.6)), ((V)(PZ_49)));
pw_843 = (0.11 * ToNum(pb_841.Get(2)));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[91], _ln[91], Call(r2_20, V.Undef, pb_841.Get(0)), Call(r2_20, V.Undef, pb_841.Get(1)), Call(r2_20, V.Undef, ((V)((0.55 * ToNum(pb_841.Get(2)))))), Call(r2_20, V.Undef, ((V)((0.1 * ToNum(pb_841.Get(2)))))), ((V)("#2a2034")), ((V)(0.28))), backG_82);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[92], _ln[92], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_841.Get(0)) - (0.42 * ToNum(pb_841.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_841.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_841.Get(0)) - (0.36 * ToNum(pb_841.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_841.Get(1)) - (0.22 * ToNum(pb_841.Get(2)))))))).S("H").V(Call(r2_20, V.Undef, Add(pb_841.Get(0), ((V)((0.36 * ToNum(pb_841.Get(2)))))))).S("L").V(Call(r2_20, V.Undef, Add(pb_841.Get(0), ((V)((0.42 * ToNum(pb_841.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_841.Get(1))).S("Z").End())), ((V)("#b8862a")), ((V)("#4b3b22")), ((V)(1.4)), ((V)("round"))), backG_82);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[93], _ln[93], Call(r2_20, V.Undef, ((V)((ToNum(pb_841.Get(0)) - (pw_843 / 2D))))), Call(r2_20, V.Undef, pt_842.Get(1)), Call(r2_20, V.Undef, ((V)(pw_843))), Call(r2_20, V.Undef, ((V)((ToNum(pb_841.Get(1)) - ToNum(pt_842.Get(1)))))), ((V)("url(#hcPole)")), ((V)("#4b3b22")), ((V)(1.2))), backG_82);
pd_844 = CallT(P_56, V.Undef, hx_87, ((V)(1.5)), ((V)(PZ_49)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[94], _ln[94], Call(r2_20, V.Undef, ((V)((ToNum(pb_841.Get(0)) - (pw_843 * 0.9))))), Call(r2_20, V.Undef, pd_844.Get(1)), Call(r2_20, V.Undef, ((V)((pw_843 * 1.8)))), Call(r2_20, V.Undef, ((V)(((ToNum(pb_841.Get(1)) - (0.22 * ToNum(pb_841.Get(2)))) - ToNum(pd_844.Get(1)))))), ((V)(3D)), ((V)("url(#hcPad)"))), backG_82);
a1_845 = CallT(P_56, V.Undef, hx_87, ((V)(3.5)), ((V)(PZ_49)));
a2_846 = CallT(P_56, V.Undef, hx_87, ((V)(3.42)), ((V)((BZ_48 + 0.05))));
a3_847 = CallT(P_56, V.Undef, hx_87, ((V)(3.1)), ((V)(PZ_49)));
a4_848 = CallT(P_56, V.Undef, hx_87, ((V)(3D)), ((V)((BZ_48 + 0.05))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a1_845.Get(0))).S(" ").V(Call(r2_20, V.Undef, a1_845.Get(1))).S("L").V(Call(r2_20, V.Undef, a2_846.Get(0))).S(" ").V(Call(r2_20, V.Undef, a2_846.Get(1))).S("M").V(Call(r2_20, V.Undef, a3_847.Get(0))).S(" ").V(Call(r2_20, V.Undef, a3_847.Get(1))).S("L").V(Call(r2_20, V.Undef, a4_848.Get(0))).S(" ").V(Call(r2_20, V.Undef, a4_848.Get(1))).End())), ((V)("#b8862a")), ((V)(4D)), ((V)("round"))), backG_82);
bp_849 = Fn((V _arrowThis902, int _argc894, V u_900, V v_901, V _a898, V _a899, V[] _rest895) => {
return Call(P_56, V.Undef, ((V)(((ToNum(hx_87) - 0.9) + (1.8 * ToNum(u_900))))), ((V)((3.85 - (1.07 * ToNum(v_901))))), ((V)(BZ_48)));
}, 2, "", true);
bq_850 = Fn((V _arrowThis913, int _argc903, V pts_909, V a_910, V dx_911, V dy_912, V[] _rest904) => {
MC[] _mc930 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[96], _ln[96], ((V)(JsStrBuf.Begin().V(InvokeC(InvokeC(pts_909, "map", ref _mc930[61], Fn((V _arrowThis926, int _argc914, V _a916, V i_920, V _a918, V _a919, V[] _rest915) => {
Tup p_927 = default;
V u_923 = default;
V v_925 = default;
{ V _t921 = ListOf(_a916);
{ V _t922 = GetIdx(_t921, 0D);
u_923 = _t922; }
{ V _t924 = GetIdx(_t921, 1D);
v_925 = _t924; }
}
p_927 = CallT(bp_849, V.Undef, u_923, v_925);
return ((V)(JsStrBuf.Begin().S((Truthy(i_920) ? "L" : "M")).V(Call(r2_20, V.Undef, Add(p_927.Get(0), (dx_911 is var _t928 && Truthy(_t928) ? _t928 : ((V)(0D)))))).S(" ").V(Call(r2_20, V.Undef, Add(p_927.Get(1), (dy_912 is var _t929 && Truthy(_t929) ? _t929 : ((V)(0D)))))).End()));
return default;
}, 2, "", true)), "join", ref _mc930[62], ((V)("")))).S("Z").End()))), a_910), backG_82);
}, 4, "", true);
box_851 = Fn((V _arrowThis941, int _argc931, V u0_937, V v0_938, V u1_939, V v1_940, V[] _rest932) => {
return Arr(Arr(u0_937, v0_938), Arr(u1_939, v0_938), Arr(u1_939, v1_940), Arr(u0_937, v1_940));
}, 4, "", true);
Call(bq_850, V.Undef, Call(box_851, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[97], _ln[97], ((V)("#2a2034")), ((V)(0.25))), ((V)(2D)), ((V)(3D)));
Call(bq_850, V.Undef, Call(box_851, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[98], _ln[98], ((V)("url(#hcBoard)")), ((V)("#f4f6fa")), ((V)(4D)), ((V)("round"))));
Call(bq_850, V.Undef, Call(box_851, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[99], _ln[99], ((V)("none")), ((V)("#9aa4b4")), ((V)(1D))));
Call(bq_850, V.Undef, Arr(Arr(((V)(0.12)), ((V)(0.03))), Arr(((V)(0.3)), ((V)(0.03))), Arr(((V)(0.12)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.4)))), Lit(ref _sh[100], _ln[100], ((V)("#ffffff")), ((V)(0.6))));
Call(bq_850, V.Undef, Call(box_851, V.Undef, ((V)((1D / 3D))), ((V)(0.327)), ((V)((2D / 3D))), ((V)(0.72))), Lit(ref _sh[101], _ln[101], ((V)("none")), ((V)("#d4a52e")), ((V)(2.4))));
Call(bq_850, V.Undef, Call(box_851, V.Undef, ((V)(0D)), ((V)(0.965)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[102], _ln[102], ((V)("#d4a52e"))));
Call(bq_850, V.Undef, Call(box_851, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[103], _ln[103], ((V)("none")), ((V)("#4b3b22")), ((V)(1.2))), ((V)((-0D))), ((V)((-0D))));
br_852 = CallT(P_56, V.Undef, hx_87, ((V)((RY_46 - 0.02))), ((V)((BZ_48 - 0.01))));
c_853 = CallT(P_56, V.Undef, hx_87, ((V)(RY_46)), ((V)(RZ_47)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[104], _ln[104], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(br_852.Get(0)) - 3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_852.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(br_852.Get(0), ((V)(3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_852.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(c_853.Get(0), ((V)(2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_853.Get(1)) - 1D) - ((RR_44 * ToNum(c_853.Get(2))) * 0.3)))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(c_853.Get(0)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_853.Get(1)) - 1D) - ((RR_44 * ToNum(c_853.Get(2))) * 0.3)))))).S("Z").End())), ((V)("#c9962a")), ((V)("#4b3b22")), ((V)(1D))), backG_82);
arc_854 = Fn((V _arrowThis953, int _argc942, V a0_948, V a1_949, V w_950, V col_951, V[] _rest943) => {
JsStrBuf d_954 = null;
V g_952 = default;
g_952 = (_argc942 > 4 ? _rest943[0] : V.Undef);
d_954 = JsStrBuf.Local("");
{
double i_955 = 0;
i_955 = 0D;
while (true) {
if (!((i_955 <= 16D))) break;
V a_957 = default;
Tup s_958 = default;
a_957 = Add(a0_948, ((V)((((ToNum(a1_949) - ToNum(a0_948)) * i_955) / 16D))));
s_958 = CallT(P_56, V.Undef, Add(hx_87, ((V)((FdLibm.Cos(ToNum(a_957)) * RR_44)))), ((V)(RY_46)), ((V)((RZ_47 + (FdLibm.Sin(ToNum(a_957)) * RR_44)))));
d_954.S((NumTruthy(i_955) ? "L" : "M")).V(Call(r2_20, V.Undef, s_958.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_958.Get(1)));
i_955++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[105], _ln[105], ((V)(d_954.Str)), ((V)("none")), col_951, w_950, ((V)("round"))), g_952);
return default;
}, 5, "", true);
Call(arc_854, V.Undef, GetC(V_53, "a", ref _ic861[24]), Add(GetC(V_53, "a", ref _ic861[25]), ((V)(System.Math.PI))), ((V)(4.2)), ((V)("#4b3b22")), backG_82);
Call(arc_854, V.Undef, GetC(V_53, "a", ref _ic861[26]), Add(GetC(V_53, "a", ref _ic861[27]), ((V)(System.Math.PI))), ((V)(2.6)), ((V)("#c9962a")), backG_82);
sw_855 = ((netSw_88 * FdLibm.Sin(((ToNum(t_836) - ToNum(netAt_89)) / 70D))) * FdLibm.Exp(((-(ToNum(t_836) - ToNum(netAt_89))) / 500D)));
nd_856 = JsStrBuf.Local("");
ring_857 = Fn((V _arrowThis968, int _argc959, V yy_965, V rr_966, V k_967, V _a964, V[] _rest960) => {
MC[] _mc980 = _mc;
IC[] _ic979 = _ic;
return InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic979[28]), V.Undef, ((V)(12D)))).V, "map", ref _mc980[63], Fn((V _arrowThis977, int _argc969, V __975, V i_976, V _a973, V _a974, V[] _rest970) => {
double a_978 = 0;
a_978 = (((ToNum(i_976) / 12D) * System.Math.PI) * 2D);
return Call(P_56, V.Undef, Add(Add(hx_87, ((V)((FdLibm.Cos(a_978) * ToNum(rr_966))))), ((V)(((sw_855 * 0.05) * ToNum(k_967))))), yy_965, ((V)((RZ_47 + (FdLibm.Sin(a_978) * ToNum(rr_966))))));
return default;
}, 2, "", true));
}, 3, "", true);
r0_858 = Call(ring_857, V.Undef, ((V)(RY_46)), ((V)(RR_44)), ((V)(0D)));
r1_859 = Call(ring_857, V.Undef, ((V)((RY_46 - 0.22))), ((V)((RR_44 * 0.82))), ((V)(1D)));
r2b_860 = Call(ring_857, V.Undef, ((V)((RY_46 - 0.42))), ((V)((RR_44 * 0.6))), ((V)(2D)));
{
double i_981 = 0;
i_981 = 0D;
while (true) {
if (!((i_981 < 12D))) break;
double j_983 = 0;
j_983 = ((i_981 + 1D) % 12D);
nd_856.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_858, i_981), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_858, i_981), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_859, j_983), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_859, j_983), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_860, i_981), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_860, i_981), 1)));
nd_856.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_858, j_983), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_858, j_983), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_859, i_981), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_859, i_981), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_860, j_983), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_860, j_983), 1)));
i_981++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[106], _ln[106], ((V)(nd_856.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.95))), frontG_85);
Call(arc_854, V.Undef, Add(GetC(V_53, "a", ref _ic861[29]), ((V)(System.Math.PI))), Add(GetC(V_53, "a", ref _ic861[30]), ((V)((System.Math.PI * 2D)))), ((V)(4.6)), ((V)("#4b3b22")), frontG_85);
Call(arc_854, V.Undef, Add(GetC(V_53, "a", ref _ic861[31]), ((V)(System.Math.PI))), Add(GetC(V_53, "a", ref _ic861[32]), ((V)((System.Math.PI * 2D)))), ((V)(3D)), ((V)("#f2c24e")), frontG_85);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[107], _ln[107], Call(r2_20, V.Undef, c_853.Get(0)), Call(r2_20, V.Undef, c_853.Get(1)), Call(r2_20, V.Undef, ((V)((RR_44 * ToNum(c_853.Get(2)))))), Call(r2_20, V.Undef, ((V)(((RR_44 * ToNum(c_853.Get(2))) * 0.3)))), ((V)("none")), ((V)("#ffb070")), ((V)(0.8)), ((V)(0.6))), frontG_85);
return default;
}, 1, "drawHoop", false);
stepB_92 = Fn((V _self984, int _argc985, V b_991, V dt_992, V h_993, V t_994, V[] _rest986) => {
MC[] _mc1014 = _mc;
IC[] _ic1008 = _ic;
V py_996 = default;
double ins0_997 = 0;
double rx_998 = 0;
double rz_999 = 0;
V d_1000 = default;
V qx_1001 = default;
double qz_1002 = 0;
double ex_1003 = 0;
double ey_1004 = 0;
double ez_1005 = 0;
double dist_1006 = 0;
double din_1007 = 0;
V @out_995 = default;
if (_self984.IsNullish) _self984 = GlobalV;
@out_995 = (_argc985 > 4 ? _rest986[0] : V.Undef);
py_996 = GetC(b_991, "y", ref _ic1008[33]);
ins0_997 = Hypot((ToNum(GetC(b_991, "x", ref _ic1008[34])) - ToNum(h_993)), (ToNum(GetC(b_991, "z", ref _ic1008[35])) - RZ_47));
OpSetC(b_991, "vy", 1, ((V)((G_42 * ToNum(dt_992)))), ref _ic1008[36]);
OpSetC(b_991, "x", 0, ((V)((ToNum(GetC(b_991, "vx", ref _ic1008[37])) * ToNum(dt_992)))), ref _ic1008[38]);
OpSetC(b_991, "y", 0, ((V)((ToNum(GetC(b_991, "vy", ref _ic1008[39])) * ToNum(dt_992)))), ref _ic1008[40]);
OpSetC(b_991, "z", 0, ((V)((ToNum(GetC(b_991, "vz", ref _ic1008[41])) * ToNum(dt_992)))), ref _ic1008[42]);
rx_998 = (ToNum(GetC(b_991, "x", ref _ic1008[43])) - ToNum(h_993));
rz_999 = (ToNum(GetC(b_991, "z", ref _ic1008[44])) - RZ_47);
d_1000 = (((V)(Hypot(rx_998, rz_999))) is var _t1009 && Truthy(_t1009) ? _t1009 : ((V)(0.000001)));
qx_1001 = Add(h_993, ((V)(((RR_44 * rx_998) / ToNum(d_1000)))));
qz_1002 = (RZ_47 + ((RR_44 * rz_999) / ToNum(d_1000)));
ex_1003 = (ToNum(GetC(b_991, "x", ref _ic1008[45])) - ToNum(qx_1001));
ey_1004 = (ToNum(GetC(b_991, "y", ref _ic1008[46])) - RY_46);
ez_1005 = (ToNum(GetC(b_991, "z", ref _ic1008[47])) - qz_1002);
dist_1006 = Hypot(ex_1003, ey_1004, ez_1005);
if ((dist_1006 < (BR_43 + RT_45))) {
double nx_1010 = 0;
double ny_1011 = 0;
double nz_1012 = 0;
double vn_1013 = 0;
nx_1010 = (ex_1003 / dist_1006);
ny_1011 = (ey_1004 / dist_1006);
nz_1012 = (ez_1005 / dist_1006);
vn_1013 = (((ToNum(GetC(b_991, "vx", ref _ic1008[48])) * nx_1010) + (ToNum(GetC(b_991, "vy", ref _ic1008[49])) * ny_1011)) + (ToNum(GetC(b_991, "vz", ref _ic1008[50])) * nz_1012));
if ((vn_1013 < 0D)) {
OpSetC(b_991, "vx", 1, ((V)(((1.55 * vn_1013) * nx_1010))), ref _ic1008[51]);
OpSetC(b_991, "vy", 1, ((V)(((1.55 * vn_1013) * ny_1011))), ref _ic1008[52]);
OpSetC(b_991, "vz", 1, ((V)(((1.55 * vn_1013) * nz_1012))), ref _ic1008[53]);
OpSetC(b_991, "vx", 2, ((V)(0.92)), ref _ic1008[54]);
OpSetC(b_991, "vz", 2, ((V)(0.92)), ref _ic1008[55]);
IncM(b_991, "rim", 1D, false);
PushC(GetC(@out_995, "ev", ref _ic1008[56]), ref _mc1014[64], Arr(t_994, ((V)("rim"))));
}
SetC(b_991, "x", Add(qx_1001, ((V)((nx_1010 * (BR_43 + RT_45))))), ref _ic1008[57]);
SetC(b_991, "y", ((V)((RY_46 + (ny_1011 * (BR_43 + RT_45))))), ref _ic1008[58]);
SetC(b_991, "z", ((V)((qz_1002 + (nz_1012 * (BR_43 + RT_45))))), ref _ic1008[59]);
}
if ((((((GtN(GetC(b_991, "vz", ref _ic1008[60]), 0D) && GtN(Add(GetC(b_991, "z", ref _ic1008[61]), ((V)(BR_43))), BZ_48)) && LtN(GetC(b_991, "z", ref _ic1008[62]), (BZ_48 + 0.08))) && (System.Math.Abs((ToNum(GetC(b_991, "x", ref _ic1008[63])) - ToNum(h_993))) < (0.9 + (BR_43 * 0.5)))) && GtN(GetC(b_991, "y", ref _ic1008[64]), (2.78 - (BR_43 * 0.5)))) && LtN(GetC(b_991, "y", ref _ic1008[65]), (3.85 + (BR_43 * 0.5))))) {
SetC(b_991, "vz", ((V)(((-ToNum(GetC(b_991, "vz", ref _ic1008[66]))) * 0.6))), ref _ic1008[67]);
OpSetC(b_991, "vx", 2, ((V)(0.9)), ref _ic1008[68]);
SetC(b_991, "z", ((V)((BZ_48 - BR_43))), ref _ic1008[69]);
IncM(b_991, "board", 1D, false);
PushC(GetC(@out_995, "ev", ref _ic1008[70]), ref _mc1014[65], Arr(t_994, ((V)("board"))));
}
din_1007 = Hypot((ToNum(GetC(b_991, "x", ref _ic1008[71])) - ToNum(h_993)), (ToNum(GetC(b_991, "z", ref _ic1008[72])) - RZ_47));
if ((((LtN(GetC(b_991, "y", ref _ic1008[73]), RY_46) && GtN(GetC(b_991, "y", ref _ic1008[74]), (RY_46 - 0.45))) && (ins0_997 < RR_44)) && GeN(py_996, (RY_46 - 0.45)))) {
if ((din_1007 > ((RR_44 * 0.78) - (BR_43 * 0.4)))) {
double k_1015 = 0;
k_1015 = (((RR_44 * 0.78) - (BR_43 * 0.4)) / din_1007);
SetC(b_991, "x", Add(h_993, ((V)(((ToNum(GetC(b_991, "x", ref _ic1008[75])) - ToNum(h_993)) * k_1015)))), ref _ic1008[76]);
SetC(b_991, "z", ((V)((RZ_47 + ((ToNum(GetC(b_991, "z", ref _ic1008[77])) - RZ_47) * k_1015)))), ref _ic1008[78]);
}
OpSetC(b_991, "vx", 2, ((V)(0.9)), ref _ic1008[79]);
OpSetC(b_991, "vz", 2, ((V)(0.9)), ref _ic1008[80]);
OpSetC(b_991, "vy", 2, ((V)(0.97)), ref _ic1008[81]);
}
if (((((!(Truthy(GetC(b_991, "scored", ref _ic1008[82]))) && GeN(py_996, RY_46)) && LtN(GetC(b_991, "y", ref _ic1008[83]), RY_46)) && LtN(GetC(b_991, "vy", ref _ic1008[84]), 0D)) && (Hypot((ToNum(GetC(b_991, "x", ref _ic1008[85])) - ToNum(h_993)), (ToNum(GetC(b_991, "z", ref _ic1008[86])) - RZ_47)) < (RR_44 - 0.02)))) {
SetC(b_991, "scored", ((V)(1D)), ref _ic1008[87]);
SetC(@out_995, "scored", ((V)(1D)), ref _ic1008[88]);
SetC(@out_995, "swish", ((V)(((!(Truthy(GetC(b_991, "rim", ref _ic1008[89]))) && !(Truthy(GetC(b_991, "board", ref _ic1008[90])))) ? 1D : 0D))), ref _ic1008[91]);
SetC(@out_995, "tScore", t_994, ref _ic1008[92]);
PushC(GetC(@out_995, "ev", ref _ic1008[93]), ref _mc1014[66], Arr(t_994, ((V)("basket"))));
}
if (LtN(GetC(b_991, "y", ref _ic1008[94]), BR_43)) {
SetC(b_991, "y", ((V)(BR_43)), ref _ic1008[95]);
if ((System.Math.Abs(ToNum(GetC(b_991, "vy", ref _ic1008[96]))) > 1.2)) {
IncM(b_991, "bounces", 1D, false);
PushC(GetC(@out_995, "ev", ref _ic1008[97]), ref _mc1014[67], Arr(t_994, ((V)("ground"))));
if (LtN(GetC(@out_995, "tGround", ref _ic1008[98]), 0D)) {
SetC(@out_995, "tGround", t_994, ref _ic1008[99]);
}
}
SetC(b_991, "vy", ((V)(((-ToNum(GetC(b_991, "vy", ref _ic1008[100]))) * 0.55))), ref _ic1008[101]);
OpSetC(b_991, "vx", 2, ((V)(0.8)), ref _ic1008[102]);
OpSetC(b_991, "vz", 2, ((V)(0.8)), ref _ic1008[103]);
if ((System.Math.Abs(ToNum(GetC(b_991, "vy", ref _ic1008[104]))) < 0.6)) {
SetC(b_991, "vy", ((V)(0D)), ref _ic1008[105]);
}
}
return default;
}, 5, "stepB", false);
sim_93 = Fn((V _self1016, int _argc1017, V v_1023, V ph_1024, V tL_1025, V quick_1026, V[] _rest1018) => {
MC[] _mc1035 = _mc;
IC[] _ic1034 = _ic;
double ct_1027 = 0;
V b_1028 = default;
V @out_1029 = default;
double n_1030 = 0;
if (_self1016.IsNullish) _self1016 = GlobalV;
ct_1027 = FdLibm.Cos(TH_59);
b_1028 = Lit(ref _sh[108], _ln[108], GetI(REL_68, 0), GetI(REL_68, 1), GetI(REL_68, 2), ((V)(((FdLibm.Sin(ToNum(ph_1024)) * ToNum(v_1023)) * ct_1027))), ((V)(((FdLibm.Cos(ToNum(ph_1024)) * ToNum(v_1023)) * ct_1027))), ((V)((ToNum(v_1023) * FdLibm.Sin(TH_59)))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
@out_1029 = Lit(ref _sh[109], _ln[109], Arr(), Arr(), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)((-1D))), tL_1025);
n_1030 = Round((LIFE_63 / DT_62));
{
double i_1031 = 0;
i_1031 = 0D;
while (true) {
if (!((i_1031 <= n_1030))) break;
double t_1033 = 0;
t_1033 = (i_1031 * DT_62);
PushC(GetC(@out_1029, "pos", ref _ic1034[109]), ref _mc1035[68], Arr(GetC(b_1028, "x", ref _ic1034[106]), GetC(b_1028, "y", ref _ic1034[107]), GetC(b_1028, "z", ref _ic1034[108])));
Call(stepB_92, V.Undef, b_1028, ((V)(DT_62)), Call(hxAt_77, V.Undef, Add(tL_1025, ((V)((t_1033 * 1000D))))), ((V)(t_1033)), @out_1029);
if (Truthy((quick_1026 is var _t1038 && !Truthy(_t1038) ? _t1038 : ((GetC(@out_1029, "scored", ref _ic1034[110]) is var _t1036 && Truthy(_t1036) ? _t1036 : (GeN(GetC(@out_1029, "tGround", ref _ic1034[111]), 0D) ? V.True : V.False)) is var _t1037 && Truthy(_t1037) ? _t1037 : ((t_1033 > 2.4) ? V.True : V.False))))) {
break;
}
i_1031++;
}
}
return @out_1029;
return default;
}, 4, "sim", false);
aimAt_94 = Fn((V _self1039, int _argc1040, V d_1046, V tL_1047, V _a1044, V _a1045, V[] _rest1041) => {
double ct_1048 = 0;
double dy_1049 = 0;
V X_1050 = default;
V v_1051 = default;
V ph_1052 = default;
if (_self1039.IsNullish) _self1039 = GlobalV;
ct_1048 = FdLibm.Cos(TH_59);
dy_1049 = (RY_46 - ToNum(GetI(REL_68, 1)));
X_1050 = Add(Call(hxAt_77, V.Undef, tL_1047), d_1046);
v_1051 = vMid_71;
ph_1052 = PH0_70;
{
double i_1053 = 0;
i_1053 = 0D;
while (true) {
if (!((i_1053 < 3D))) break;
double dx_1055 = 0;
double dz_1056 = 0;
double L_1057 = 0;
dx_1055 = (ToNum(X_1050) - ToNum(GetI(REL_68, 0)));
dz_1056 = ((RZ_47 + 0.03) - ToNum(GetI(REL_68, 2)));
L_1057 = Hypot(dx_1055, dz_1056);
ph_1052 = ((V)(FdLibm.Atan2(dx_1055, dz_1056)));
v_1051 = ((V)(System.Math.Sqrt((((G_42 * L_1057) * L_1057) / (((2D * ct_1048) * ct_1048) * ((L_1057 * FdLibm.Tan(TH_59)) - dy_1049))))));
X_1050 = Add(Call(hxAt_77, V.Undef, Add(tL_1047, ((V)(((L_1057 / (ToNum(v_1051) * ct_1048)) * 1000D))))), d_1046);
i_1053++;
}
}
return Lit(ref _sh[110], _ln[110], v_1051, ph_1052);
return default;
}, 2, "aimAt", false);
mkBall_111 = Fn((V _self1058, int _argc1059, V layer_1065, V _a1062, V _a1063, V _a1064, V[] _rest1060) => {
V g_1066 = default;
V sh_1067 = default;
V b_1068 = default;
V sm_1069 = default;
V hl_1070 = default;
V fl_1071 = default;
if (_self1058.IsNullish) _self1058 = GlobalV;
g_1066 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, (layer_1065 is var _t1072 && Truthy(_t1072) ? _t1072 : slotH_86));
sh_1067 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[111], _ln[111], ((V)("#2a2034")), ((V)(0.18))), shG_80);
b_1068 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[112], _ln[112], ((V)(10D)), ((V)("url(#ygBall)"))), g_1066);
sm_1069 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], ((V)("none")), ((V)("#7a3410")), ((V)(1.4)), ((V)("round")), ((V)(0.85))), g_1066);
hl_1070 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[114], _ln[114], ((V)("#ffffff")), ((V)(0.35))), g_1066);
fl_1071 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[115], _ln[115], ((V)("none")), ((V)("#ffd84a")), ((V)(2D)), ((V)(0D))), g_1066);
return Lit(ref _sh[116], _ln[116], g_1066, sh_1067, b_1068, sm_1069, hl_1070, fl_1071, GetI(HOLD_67, 0), GetI(HOLD_67, 1), GetI(HOLD_67, 2), ((V)(0D)), tNow_107, ((V)(0D)));
return default;
}, 1, "mkBall", false);
drawBall_112 = Fn((V _self1073, int _argc1074, V o_1080, V t_1081, V _a1078, V _a1079, V[] _rest1075) => {
MC[] _mc1090 = _mc;
IC[] _ic1089 = _ic;
Tup s_1082 = default;
double r_1083 = 0;
V sp_1084 = default;
double c_1085 = 0;
double sn_1086 = 0;
Tup g0_1087 = default;
V hgt_1088 = default;
if (_self1073.IsNullish) _self1073 = GlobalV;
s_1082 = CallT(P_56, V.Undef, GetC(o_1080, "x", ref _ic1089[112]), GetC(o_1080, "y", ref _ic1089[113]), GetC(o_1080, "z", ref _ic1089[114]));
r_1083 = ((BR_43 * ToNum(s_1082.Get(2))) * ToNum((GetC(o_1080, "pop", ref _ic1089[116]).IsNullish ? ((V)(1D)) : GetC(o_1080, "pop", ref _ic1089[115]))));
InvokeC(GetC(o_1080, "b", ref _ic1089[117]), "setAttribute", ref _mc1090[69], ((V)("cx")), Call(r2_20, V.Undef, s_1082.Get(0)));
InvokeC(GetC(o_1080, "b", ref _ic1089[118]), "setAttribute", ref _mc1090[70], ((V)("cy")), Call(r2_20, V.Undef, s_1082.Get(1)));
InvokeC(GetC(o_1080, "b", ref _ic1089[119]), "setAttribute", ref _mc1090[71], ((V)("r")), Call(r2_20, V.Undef, ((V)(r_1083))));
sp_1084 = GetC(o_1080, "spin", ref _ic1089[120]);
c_1085 = FdLibm.Cos(ToNum(sp_1084));
sn_1086 = FdLibm.Sin(ToNum(sp_1084));
InvokeC(GetC(o_1080, "sm", ref _ic1089[121]), "setAttribute", ref _mc1090[72], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1082.Get(0)) - (r_1083 * c_1085)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1082.Get(1)) - (r_1083 * sn_1086)))))).S("L").V(Call(r2_20, V.Undef, Add(s_1082.Get(0), ((V)((r_1083 * c_1085)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1082.Get(1), ((V)((r_1083 * sn_1086)))))).S("M").V(Call(r2_20, V.Undef, Add(s_1082.Get(0), ((V)((r_1083 * sn_1086)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1082.Get(1)) - (r_1083 * c_1085)))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1082.Get(0)) - ((r_1083 * 0.25) * c_1085)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1082.Get(1)) - ((r_1083 * 0.25) * sn_1086)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1082.Get(0)) - (r_1083 * sn_1086)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1082.Get(1), ((V)((r_1083 * c_1085)))))).End())));
InvokeC(GetC(o_1080, "hl", ref _ic1089[122]), "setAttribute", ref _mc1090[73], ((V)("cx")), Call(r2_20, V.Undef, ((V)((ToNum(s_1082.Get(0)) - (r_1083 * 0.35))))));
InvokeC(GetC(o_1080, "hl", ref _ic1089[123]), "setAttribute", ref _mc1090[74], ((V)("cy")), Call(r2_20, V.Undef, ((V)((ToNum(s_1082.Get(1)) - (r_1083 * 0.4))))));
InvokeC(GetC(o_1080, "hl", ref _ic1089[124]), "setAttribute", ref _mc1090[75], ((V)("rx")), Call(r2_20, V.Undef, ((V)((r_1083 * 0.4)))));
InvokeC(GetC(o_1080, "hl", ref _ic1089[125]), "setAttribute", ref _mc1090[76], ((V)("ry")), Call(r2_20, V.Undef, ((V)((r_1083 * 0.25)))));
InvokeC(GetC(o_1080, "fl", ref _ic1089[126]), "setAttribute", ref _mc1090[77], ((V)("cx")), Call(r2_20, V.Undef, s_1082.Get(0)));
InvokeC(GetC(o_1080, "fl", ref _ic1089[127]), "setAttribute", ref _mc1090[78], ((V)("cy")), Call(r2_20, V.Undef, s_1082.Get(1)));
InvokeC(GetC(o_1080, "fl", ref _ic1089[128]), "setAttribute", ref _mc1090[79], ((V)("r")), Call(r2_20, V.Undef, ((V)((r_1083 + 2D)))));
InvokeC(GetC(o_1080, "fl", ref _ic1089[130]), "setAttribute", ref _mc1090[80], ((V)("opacity")), ((V)((Truthy(GetC(o_1080, "fire", ref _ic1089[129])) ? (0.5 + (0.4 * FdLibm.Sin((ToNum(t_1081) / 60D)))) : 0D))));
g0_1087 = CallT(P_56, V.Undef, GetC(o_1080, "x", ref _ic1089[131]), ((V)(0D)), GetC(o_1080, "z", ref _ic1089[132]));
hgt_1088 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(o_1080, "y", ref _ic1089[133])) / 4D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(GetC(o_1080, "sh", ref _ic1089[135]), "setAttribute", ref _mc1090[81], ((V)("cx")), Call(r2_20, V.Undef, Add(g0_1087.Get(0), ((V)((ToNum(GetC(o_1080, "y", ref _ic1089[134])) * 3D))))));
InvokeC(GetC(o_1080, "sh", ref _ic1089[136]), "setAttribute", ref _mc1090[82], ((V)("cy")), Call(r2_20, V.Undef, g0_1087.Get(1)));
InvokeC(GetC(o_1080, "sh", ref _ic1089[137]), "setAttribute", ref _mc1090[83], ((V)("rx")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_1087.Get(2))) * 1.1) * ToNum(hgt_1088))))));
InvokeC(GetC(o_1080, "sh", ref _ic1089[138]), "setAttribute", ref _mc1090[84], ((V)("ry")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_1087.Get(2))) * 0.3) * ToNum(hgt_1088))))));
InvokeC(GetC(o_1080, "sh", ref _ic1089[139]), "setAttribute", ref _mc1090[85], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.2 * ToNum(hgt_1088))))));
return default;
}, 2, "drawBall", false);
slideTarget_116 = Fn((V _self1091, int _argc1092, V t_1098, V _a1095, V _a1096, V _a1097, V[] _rest1093) => {
IC[] _ic1100 = _ic;
V dt_1099 = default;
if (_self1091.IsNullish) _self1091 = GlobalV;
if (GtN(GetC(tg_113, "stop", ref _ic1100[140]), 0D)) {
if (Lt(t_1098, GetC(tg_113, "stop", ref _ic1100[141]))) {
SetC(tg_113, "lt", t_1098, ref _ic1100[142]);
return default;
}
SetC(tg_113, "stop", ((V)(0D)), ref _ic1100[143]);
}
dt_1099 = (LtN(GetC(tg_113, "lt", ref _ic1100[145]), 0D) ? ((V)(0D)) : Call(cl_18, V.Undef, ((V)(((ToNum(t_1098) - ToNum(GetC(tg_113, "lt", ref _ic1100[144]))) / 1000D))), ((V)(0D)), ((V)(0.1))));
SetC(tg_113, "lt", t_1098, ref _ic1100[146]);
OpSetC(tg_113, "u", 0, ((V)(((ToNum(GetC(tg_113, "dir", ref _ic1100[147])) * ToNum(Call(TV_115, V.Undef))) * ToNum(dt_1099)))), ref _ic1100[148]);
if (GtN(GetC(tg_113, "u", ref _ic1100[149]), TA_114)) {
SetC(tg_113, "u", ((V)(((2D * TA_114) - ToNum(GetC(tg_113, "u", ref _ic1100[150]))))), ref _ic1100[151]);
SetC(tg_113, "dir", ((V)((-1D))), ref _ic1100[152]);
} else {
if (LtN(GetC(tg_113, "u", ref _ic1100[153]), (-TA_114))) {
SetC(tg_113, "u", ((V)((((-2D) * TA_114) - ToNum(GetC(tg_113, "u", ref _ic1100[154]))))), ref _ic1100[155]);
SetC(tg_113, "dir", ((V)(1D)), ref _ic1100[156]);
}
}
return default;
}, 1, "slideTarget", false);
judge_117 = Fn((V _self1101, int _argc1102, V t_1108, V _a1105, V _a1106, V _a1107, V[] _rest1103) => {
IC[] _ic1112 = _ic;
V was_1109 = default;
V A1_1110 = default;
V S1_1111 = default;
if (_self1101.IsNullish) _self1101 = GlobalV;
was_1109 = GetC(tg_113, "ok", ref _ic1112[157]);
SetC(tg_113, "ok", ((V)(0D)), ref _ic1112[158]);
SetC(tg_113, "tL", ((V)((-1D))), ref _ic1112[159]);
if (Truthy((((((!(Truthy(held_100)) ? V.True : V.False) is var _t1113 && Truthy(_t1113) ? _t1113 : thr_108) is var _t1114 && Truthy(_t1114) ? _t1114 : mv_132) is var _t1115 && Truthy(_t1115) ? _t1115 : wantMove_131) is var _t1116 && Truthy(_t1116) ? _t1116 : (!(Truthy(GetC(ctx_37, "playing", ref _ic1112[160]))) ? V.True : V.False)))) {
return default;
}
SetC(tg_113, "d", GetC(tg_113, "u", ref _ic1112[161]), ref _ic1112[162]);
SetC(tg_113, "tL", Add(t_1108, ((V)(THROW_60))), ref _ic1112[163]);
if ((System.Math.Abs(ToNum(GetC(tg_113, "d", ref _ic1112[164]))) > 0.5)) {
return default;
}
A1_1110 = Call(aimAt_94, V.Undef, GetC(tg_113, "d", ref _ic1112[165]), GetC(tg_113, "tL", ref _ic1112[166]));
S1_1111 = Call(sim_93, V.Undef, GetC(A1_1110, "v", ref _ic1112[167]), GetC(A1_1110, "ph", ref _ic1112[168]), GetC(tg_113, "tL", ref _ic1112[169]), (true ? V.True : V.False));
SetC(tg_113, "ok", ((V)((Truthy((GetC(S1_1111, "scored", ref _ic1112[170]) is var _t1118 && !Truthy(_t1118) ? _t1118 : (GetC(S1_1111, "swish", ref _ic1112[171]) is var _t1117 && Truthy(_t1117) ? _t1117 : was_1109))) ? 1D : 0D))), ref _ic1112[172]);
return default;
}, 1, "judge", false);
drawTarget_121 = Fn((V _self1119, int _argc1120, V t_1126, V _a1123, V _a1124, V _a1125, V[] _rest1121) => {
MC[] _mc1132 = _mc;
IC[] _ic1133 = _ic;
Tup c_1127 = default;
V stop_1128 = default;
double r_1129 = 0;
double pop_1130 = 0;
V ready_1131 = default;
if (_self1119.IsNullish) _self1119 = GlobalV;
if (Truthy(mv_132)) {
InvokeC(YG_16, "set", ref _mc1132[86], tgG_118, ((V)("visibility")), ((V)("hidden")));
return default;
}
c_1127 = CallT(P_56, V.Undef, Add(hx_87, GetC(tg_113, "u", ref _ic1133[173])), ((V)(RY_46)), ((V)(RZ_47)));
stop_1128 = (GtN(GetC(tg_113, "stop", ref _ic1133[174]), 0D) ? V.True : V.False);
r_1129 = (((RR_44 * ToNum(c_1127.Get(2))) * 0.55) + 2D);
pop_1130 = (Truthy(stop_1128) ? (1D + (0.4 * Max(0D, (1D - ((ToNum(t_1126) - ToNum(GetC(tg_113, "st", ref _ic1133[175]))) / 160D))))) : 1D);
ready_1131 = ((held_100 is var _t1134 && !Truthy(_t1134) ? _t1134 : (!(Truthy(thr_108)) ? V.True : V.False)) is var _t1135 && !Truthy(_t1135) ? _t1135 : (!(Truthy(wantMove_131)) ? V.True : V.False));
InvokeC(YG_16, "set", ref _mc1132[87], tgG_118, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc1132[88], tgG_118, ((V)("opacity")), ((V)((Truthy((stop_1128 is var _t1136 && Truthy(_t1136) ? _t1136 : ready_1131)) ? 1D : 0.45))));
InvokeC(YG_16, "set", ref _mc1132[89], tgG_118, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, c_1127.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(c_1127.Get(1)) - (r_1129 * 0.35)))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((r_1129 * pop_1130))))).S(")").End())));
InvokeC(YG_16, "set", ref _mc1132[90], tRed_119, ((V)("visibility")), ((V)((Truthy((stop_1128 is var _t1137 && Truthy(_t1137) ? _t1137 : (!(Truthy(GetC(tg_113, "ok", ref _ic1133[176]))) ? V.True : V.False))) ? "visible" : "hidden"))));
InvokeC(YG_16, "set", ref _mc1132[91], tGreen_120, ((V)("visibility")), ((V)((Truthy(((!(Truthy(stop_1128)) ? V.True : V.False) is var _t1138 && !Truthy(_t1138) ? _t1138 : GetC(tg_113, "ok", ref _ic1133[177]))) ? "visible" : "hidden"))));
return default;
}, 1, "drawTarget", false);
shoot_122 = Fn((V _self1139, int _argc1140, V _a1142, V _a1143, V _a1144, V _a1145, V[] _rest1141) => {
MC[] _mc1155 = _mc;
IC[] _ic1154 = _ic;
V d_1146 = default;
V tL_1147 = default;
V A1_1148 = default;
V S1_1149 = default;
V hit_1150 = default;
if (_self1139.IsNullish) _self1139 = GlobalV;
if (Truthy(((((!(Truthy(held_100)) ? V.True : V.False) is var _t1151 && Truthy(_t1151) ? _t1151 : thr_108) is var _t1152 && Truthy(_t1152) ? _t1152 : mv_132) is var _t1153 && Truthy(_t1153) ? _t1153 : wantMove_131))) {
return default;
}
d_1146 = (GtN(GetC(tg_113, "tL", ref _ic1154[180]), 0D) ? GetC(tg_113, "d", ref _ic1154[178]) : GetC(tg_113, "u", ref _ic1154[179]));
tL_1147 = (GtN(GetC(tg_113, "tL", ref _ic1154[182]), 0D) ? GetC(tg_113, "tL", ref _ic1154[181]) : Add(tNow_107, ((V)(THROW_60))));
A1_1148 = Call(aimAt_94, V.Undef, d_1146, tL_1147);
thr_108 = Lit(ref _sh[117], _ln[117], tNow_107, tL_1147, ((V)(READY_61)), Call(cl_18, V.Undef, ((V)((ToNum(d_1146) * 1.5))), ((V)((-1D))), ((V)(1D))), Call(sim_93, V.Undef, GetC(A1_1148, "v", ref _ic1154[183]), GetC(A1_1148, "ph", ref _ic1154[184]), tL_1147), Arr(GetC(held_100, "x", ref _ic1154[185]), GetC(held_100, "y", ref _ic1154[186]), GetC(held_100, "z", ref _ic1154[187])));
SetC(tg_113, "ok", ((V)(0D)), ref _ic1154[188]);
SetC(tg_113, "tL", ((V)((-1D))), ref _ic1154[189]);
InvokeC(SFX_21, "whoosh", ref _mc1155[92]);
S1_1149 = GetC(thr_108, "S", ref _ic1154[190]);
hit_1150 = (Truthy(GetLen(GetC(S1_1149, "ev", ref _ic1154[192]))) ? GetI(GetI(GetC(S1_1149, "ev", ref _ic1154[191]), 0), 0) : ((V)(1.6)));
SetC(tg_113, "u", d_1146, ref _ic1154[193]);
SetC(tg_113, "stop", Add(Add(tL_1147, ((V)((1000D * Min(ToNum((Truthy(GetC(S1_1149, "scored", ref _ic1154[195])) ? GetC(S1_1149, "tScore", ref _ic1154[194]) : hit_1150)), 1.6))))), ((V)(150D))), ref _ic1154[196]);
SetC(tg_113, "st", tNow_107, ref _ic1154[197]);
return default;
}, 0, "shoot", false);
launch_123 = Fn((V _self1156, int _argc1157, V _a1159, V _a1160, V _a1161, V _a1162, V[] _rest1158) => {
MC[] _mc1165 = _mc;
IC[] _ic1164 = _ic;
V b_1163 = default;
if (_self1156.IsNullish) _self1156 = GlobalV;
b_1163 = held_100;
held_100 = V.Null;
SetC(b_1163, "S", GetC(thr_108, "S", ref _ic1164[198]), ref _ic1164[199]);
SetC(b_1163, "tl", GetC(thr_108, "tL", ref _ic1164[200]), ref _ic1164[201]);
SetC(b_1163, "fired", ((V)(0D)), ref _ic1164[202]);
SetC(b_1163, "fire", ((V)(((fire_103 > 0D) ? 1D : 0D))), ref _ic1164[203]);
SetC(b_1163, "missed", ((V)(0D)), ref _ic1164[204]);
PushC(balls_99, ref _mc1165[93], b_1163);
lastThrow_109 = Lit(ref _sh[118], _ln[118], GetC(thr_108, "tL", ref _ic1164[205]), GetC(thr_108, "k", ref _ic1164[206]));
thr_108 = V.Null;
nextAt_101 = Max(ToNum(Add(tNow_107, ((V)(640D)))), ToNum(GetC(tg_113, "stop", ref _ic1164[207])));
return default;
}, 0, "launch", false);
basket_124 = Fn((V _self1166, int _argc1167, V b_1173, V _a1170, V _a1171, V _a1172, V[] _rest1168) => {
MC[] _mc1178 = _mc;
IC[] _ic1177 = _ic;
V sw_1174 = default;
double pts_1175 = 0;
Tup c_1176 = default;
if (_self1166.IsNullish) _self1166 = GlobalV;
made_106++;
if ((++atSpot_130 >= 3D)) {
wantMove_131 = (true ? V.True : V.False);
}
sw_1174 = GetC(GetC(b_1173, "S", ref _ic1177[208]), "swish", ref _ic1177[209]);
streak_102++;
if (((streak_102 >= 3D) && !(NumTruthy(fire_103)))) {
fire_103 = 1D;
Invoke(ctx_37, "toast", ((V)("On fire!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffb03a")), (true ? V.True : V.False));
InvokeC(SFX_21, "win", ref _mc1178[94]);
}
pts_1175 = ((Truthy(sw_1174) ? 3D : 2D) * (NumTruthy(fire_103) ? 2D : 1D));
c_1176 = CallT(P_56, V.Undef, hx_87, ((V)(RY_46)), ((V)(RZ_47)));
Invoke(ctx_37, "add", ((V)(pts_1175)), c_1176.Get(0), ((V)((ToNum(c_1176.Get(1)) - 30D))), ((V)(JsStrBuf.Begin().S((Truthy(sw_1174) ? "Swish! +" : "+")).N(pts_1175).End())), ((V)((Truthy(sw_1174) ? "#8fe0ff" : "#ffffff"))));
Invoke(ctx_37, "burst", c_1176.Get(0), Add(c_1176.Get(1), ((V)(8D))), ((V)("confetti")), ((V)(14D)), Lit(ref _sh[119], _ln[119], ((V)(120D)), ((V)(0.9))));
netSw_88 = 1D;
netAt_89 = tNow_107;
cheerT_104 = tNow_107;
InvokeC(SFX_21, "swish", ref _mc1178[95]);
Call(GV("setTimeout", ref _ic1177[212]), V.Undef, GetC(SFX_21, "score", ref _ic1177[211]), ((V)(80D)));
if (Truthy((GetC(ctx_37, "addTime", ref _ic1177[213]) is var _t1179 && !Truthy(_t1179) ? _t1179 : GetC(ctx_37, "playing", ref _ic1177[214])))) {
InvokeC(ctx_37, "addTime", ref _mc1178[96], ((V)(10D)));
InvokeC(ctx_37, "toast", ref _mc1178[97], ((V)("+10s")), ((V)((ToNum(W_39) - 64D))), ((V)(78D)), ((V)("#9dffb0")));
}
return default;
}, 1, "basket", false);
missed_125 = Fn((V _self1180, int _argc1181, V _a1183, V _a1184, V _a1185, V _a1186, V[] _rest1182) => {
MC[] _mc1187 = _mc;
if (_self1180.IsNullish) _self1180 = GlobalV;
missT_105 = tNow_107;
if (NumTruthy(streak_102)) {
streak_102 = 0D;
if (NumTruthy(fire_103)) {
fire_103 = 0D;
InvokeC(ctx_37, "toast", ref _mc1187[98], ((V)("Fire out")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffffff")));
}
}
return default;
}, 0, "missed", false);
schedule_126 = Fn((V _self1188, int _argc1189, V _a1191, V _a1192, V _a1193, V _a1194, V[] _rest1190) => {
MC[] _mc1205 = _mc;
IC[] _ic1206 = _ic;
V busyTo_1195 = default;
if (_self1188.IsNullish) _self1188 = GlobalV;
busyTo_1195 = Add(InvokeSpread(GV("Math", ref _ic1206[217]), "max", new ArrBuilder().Add(Add(Add(tNow_107, ((V)(THROW_60))), ((V)(2400D)))).Spread(InvokeC(balls_99, "map", ref _mc1205[99], Fn((V _arrowThis1203, int _argc1196, V b_1202, V _a1199, V _a1200, V _a1201, V[] _rest1197) => {
IC[] _ic1204 = _ic;
return Add(GetC(b_1202, "tl", ref _ic1204[215]), ((V)(2400D)));
}, 1, "", true))).Add((Truthy(thr_108) ? Add(GetC(thr_108, "tL", ref _ic1206[216]), ((V)(2400D))) : ((V)(0D)))).V), ((V)(300D)));
if (((GeN(GetC(ctx_37, "score", ref _ic1206[218]), 20D) && SEqN(GetC(M_76, "t1", ref _ic1206[219]), double.PositiveInfinity)) && !(Truthy(GetC(api_139, "_still", ref _ic1206[220]))))) {
SetC(M_76, "t1", busyTo_1195, ref _ic1206[221]);
Call(GV("setTimeout", ref _ic1206[226]), V.Undef, Fn((V _arrowThis1222, int _argc1216, V _a1218, V _a1219, V _a1220, V _a1221, V[] _rest1217) => {
MC[] _mc1224 = _mc;
IC[] _ic1223 = _ic;
if (Truthy(GetC(ctx_37, "playing", ref _ic1223[224]))) {
InvokeC(ctx_37, "toast", ref _mc1224[101], ((V)("The hoop moves! Keep shooting")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffe36e")));
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(M_76, "t1", ref _ic1206[225])) - ToNum(tNow_107))))));
}
if (((GeN(GetC(ctx_37, "score", ref _ic1206[227]), 50D) && LtN(GetC(M_76, "t1", ref _ic1206[228]), double.PositiveInfinity)) && SEqN(GetC(M_76, "t2", ref _ic1206[229]), double.PositiveInfinity))) {
SetC(M_76, "t2", ((V)(Max(ToNum(busyTo_1195), ToNum(Add(GetC(M_76, "t1", ref _ic1206[230]), ((V)(1500D))))))), ref _ic1206[231]);
}
return default;
}, 0, "schedule", false);
redraw_133 = Fn((V _self1225, int _argc1226, V lo_1232, V _a1229, V _a1230, V _a1231, V[] _rest1227) => {
IC[] _ic1233 = _ic;
if (_self1225.IsNullish) _self1225 = GlobalV;
SetC(court_78, "innerHTML", ((V)("")), ref _ic1233[232]);
Call(drawCourt_79, V.Undef, court_78, lo_1232);
return default;
}, 1, "redraw", false);
startMove_134 = Fn((V _self1234, int _argc1235, V t_1241, V _a1238, V _a1239, V _a1240, V[] _rest1236) => {
MC[] _mc1259 = _mc;
IC[] _ic1260 = _ic;
double to_1242 = 0;
V a1_1243 = default;
V d1_1244 = default;
if (_self1234.IsNullish) _self1234 = GlobalV;
to_1242 = ((spot_129 + 1D) % ToNum(GetLen(SPOTS_127)));
{ V _t1245 = GetIdx(SPOTS_127, to_1242);
{ V _t1246 = ListOf(_t1245);
{ V _t1247 = GetIdx(_t1246, 0D);
a1_1243 = _t1247; }
{ V _t1248 = GetIdx(_t1246, 1D);
d1_1244 = _t1248; }
} }
InvokeC(balls_99, "forEach", ref _mc1259[104], Fn((V _arrowThis1256, int _argc1249, V b_1255, V _a1252, V _a1253, V _a1254, V[] _rest1250) => {
MC[] _mc1258 = _mc;
IC[] _ic1257 = _ic;
InvokeC(GetC(b_1255, "g", ref _ic1257[233]), "remove", ref _mc1258[102]);
InvokeC(GetC(b_1255, "sh", ref _ic1257[234]), "remove", ref _mc1258[103]);
return default;
}, 1, "", true));
balls_99 = Arr();
mv_132 = Lit(ref _sh[120], _ln[120], t_1241, GetC(V_53, "a", ref _ic1260[235]), GetC(V_53, "d", ref _ic1260[236]), a1_1243, d1_1244, ((V)(Sign((ToNum(a1_1243) - ToNum(GetC(V_53, "a", ref _ic1260[237])))))), ((V)(H1261(ToNum(GetC(V_53, "a", ref _ic1260[238])), ToNum(a1_1243)))), ((V)(0D)));
spot_129 = to_1242;
atSpot_130 = 0D;
wantMove_131 = (false ? V.True : V.False);
SetC(tg_113, "stop", ((V)(0D)), ref _ic1260[239]);
InvokeC(GetC(court_78, "classList", ref _ic1260[240]), "add", ref _mc1259[105], ((V)("yg-cam")));
if (Truthy((GetC(ctx_37, "addTime", ref _ic1260[241]) is var _t1264 && !Truthy(_t1264) ? _t1264 : GetC(ctx_37, "playing", ref _ic1260[242])))) {
InvokeC(ctx_37, "addTime", ref _mc1259[106], ((V)((ToNum(GetC(mv_132, "ms", ref _ic1260[243])) / 1000D))));
}
InvokeC(ctx_37, "toast", ref _mc1259[107], ((V)("New spot!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.6))), ((V)("#ffe36e")));
return default;
}, 1, "startMove", false);
stepMove_135 = Fn((V _self1265, int _argc1266, V t_1272, V _a1269, V _a1270, V _a1271, V[] _rest1267) => {
MC[] _mc1276 = _mc;
IC[] _ic1275 = _ic;
V u_1273 = default;
V e_1274 = default;
if (_self1265.IsNullish) _self1265 = GlobalV;
if (!(Truthy(mv_132))) {
return default;
}
u_1273 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1272) - ToNum(GetC(mv_132, "t0", ref _ic1275[244]))) / ToNum(GetC(mv_132, "ms", ref _ic1275[245]))))), ((V)(0D)), ((V)(1D)));
e_1274 = Call(SM_64, V.Undef, u_1273);
Call(setView_72, V.Undef, Call(lerp_19, V.Undef, GetC(mv_132, "a0", ref _ic1275[246]), GetC(mv_132, "a1", ref _ic1275[247]), e_1274), Call(lerp_19, V.Undef, GetC(mv_132, "d0", ref _ic1275[248]), GetC(mv_132, "d1", ref _ic1275[249]), e_1274));
lastHx_90 = V.Null;
if (GeN(u_1273, 1D)) {
mv_132 = V.Null;
InvokeC(GetC(court_78, "classList", ref _ic1275[250]), "remove", ref _mc1276[108], ((V)("yg-cam")));
Call(redraw_133, V.Undef, (false ? V.True : V.False));
} else {
Call(redraw_133, V.Undef, (!(!(Truthy(GetC(YG_16, "camLite", ref _ic1275[251])))) ? V.True : V.False));
}
return default;
}, 1, "stepMove", false);
goSpot_136 = Fn((V _self1277, int _argc1278, V i_1284, V _a1281, V _a1282, V _a1283, V[] _rest1279) => {
MC[] _mc1288 = _mc;
IC[] _ic1287 = _ic;
V a_1285 = default;
V d_1286 = default;
if (_self1277.IsNullish) _self1277 = GlobalV;
if (Truthy(mv_132)) {
mv_132 = V.Null;
InvokeC(GetC(court_78, "classList", ref _ic1287[252]), "remove", ref _mc1288[109], ((V)("yg-cam")));
}
spot_129 = (ToNum(i_1284) % ToNum(GetLen(SPOTS_127)));
atSpot_130 = 0D;
wantMove_131 = (false ? V.True : V.False);
{ V _t1289 = GetIdx(SPOTS_127, spot_129);
{ V _t1290 = ListOf(_t1289);
{ V _t1291 = GetIdx(_t1290, 0D);
a_1285 = _t1291; }
{ V _t1292 = GetIdx(_t1290, 1D);
d_1286 = _t1292; }
} }
if (Truthy((((SEq(a_1285, GetC(V_53, "a", ref _ic1287[253])) && SEq(d_1286, GetC(V_53, "d", ref _ic1287[254]))) ? V.True : V.False) is var _t1293 && !Truthy(_t1293) ? _t1293 : GetC(court_78, "firstChild", ref _ic1287[255])))) {
return default;
}
Call(setView_72, V.Undef, a_1285, d_1286);
lastHx_90 = V.Null;
Call(redraw_133, V.Undef, (false ? V.True : V.False));
return default;
}, 1, "goSpot", false);
poseMe_137 = Fn((V _self1294, int _argc1295, V t_1301, V _a1298, V _a1299, V _a1300, V[] _rest1296) => {
MC[] _mc1323 = _mc;
IC[] _ic1309 = _ic;
V E_1302 = default;
double tc_1303 = 0;
double tm_1304 = 0;
double yw_1305 = 0;
if (_self1294.IsNullish) _self1294 = GlobalV;
E_1302 = Lit(ref _sh[121], _ln[121], ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
if (Truthy(thr_108)) {
V u_1306 = default;
V k_1307 = default;
V w_1308 = default;
u_1306 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1301) - ToNum(GetC(thr_108, "t0", ref _ic1309[256]))) / Max(1D, (ToNum(GetC(thr_108, "tL", ref _ic1309[257])) - ToNum(GetC(thr_108, "t0", ref _ic1309[258]))))))), ((V)(0D)), ((V)(1D)));
k_1307 = GetC(thr_108, "k", ref _ic1309[259]);
w_1308 = Lit(ref _sh[122], _ln[122], ((V)((128D - (34D * ToNum(k_1307))))), ((V)((128D - (34D * ToNum(k_1307))))), ((V)(((-1.6) * ToNum(k_1307)))), ((V)((0.12 * ToNum(k_1307)))));
E_1302 = Lit(ref _sh[123], _ln[123], Call(lerp_19, V.Undef, GetC(w_1308, "armL", ref _ic1309[260]), ((V)(172D)), ((V)(H1310(ToNum(u_1306))))), Call(lerp_19, V.Undef, GetC(w_1308, "armR", ref _ic1309[261]), ((V)(172D)), ((V)(H1310(ToNum(u_1306))))), Call(lerp_19, V.Undef, GetC(w_1308, "lift", ref _ic1309[262]), ((V)(7D)), ((V)(H1310(ToNum(u_1306))))), Call(lerp_19, V.Undef, GetC(w_1308, "sq", ref _ic1309[263]), ((V)((-0.1))), ((V)(H1310(ToNum(u_1306))))), ((V)(((ToNum(GetC(thr_108, "a", ref _ic1309[264])) * 6D) * (1D - ToNum(u_1306))))), ((V)(0D)));
} else {
if (Truthy((lastThrow_109 is var _t1312 && !Truthy(_t1312) ? _t1312 : (((ToNum(t_1301) - ToNum(GetC(lastThrow_109, "tL", ref _ic1309[265]))) < 900D) ? V.True : V.False)))) {
double tt_1313 = 0;
double up_1314 = 0;
tt_1313 = (ToNum(t_1301) - ToNum(GetC(lastThrow_109, "tL", ref _ic1309[266])));
up_1314 = ((tt_1313 < 360D) ? 1D : (1D - ToNum(Call(SM_64, V.Undef, ((V)(((tt_1313 - 360D) / 360D)))))));
SetC(E_1302, "armL", SetC(E_1302, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(172D)), ((V)(up_1314))), ref _ic1309[267]), ref _ic1309[268]);
SetC(E_1302, "lift", ((V)(((tt_1313 < 380D) ? ((7D + (FdLibm.Sin((Min(1D, (tt_1313 / 380D)) * System.Math.PI)) * 5D)) - (7D * ToNum(Call(SM_64, V.Undef, ((V)((tt_1313 / 380D))))))) : 0D))), ref _ic1309[269]);
SetC(E_1302, "sq", ((V)(((tt_1313 < 380D) ? ((-0.1) * (1D - (tt_1313 / 380D))) : (0.08 * FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)(((tt_1313 - 380D) / 260D))), ((V)(0D)), ((V)(1D)))) * System.Math.PI)))))), ref _ic1309[270]);
}
}
if (Truthy((held_100 is var _t1315 && !Truthy(_t1315) ? _t1315 : (!(Truthy(thr_108)) ? V.True : V.False)))) {
double k_1316 = 0;
V kk_1317 = default;
V born_1318 = default;
k_1316 = (Truthy(mv_132) ? 0D : READY_61);
kk_1317 = SetC(held_100, "kk", Call(lerp_19, V.Undef, (GetC(held_100, "kk", ref _ic1309[271]) is var _t1319 && Truthy(_t1319) ? _t1319 : ((V)(0D))), ((V)(k_1316)), ((V)(0.2))), ref _ic1309[272]);
born_1318 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1301) - ToNum(GetC(held_100, "born", ref _ic1309[273]))) / 260D))), ((V)(0D)), ((V)(1D)));
SetC(E_1302, "armL", Call(lerp_19, V.Undef, GetC(E_1302, "armL", ref _ic1309[274]), ((V)((128D - (34D * ToNum(kk_1317))))), born_1318), ref _ic1309[275]);
SetC(E_1302, "armR", Call(lerp_19, V.Undef, GetC(E_1302, "armR", ref _ic1309[276]), ((V)((128D - (34D * ToNum(kk_1317))))), born_1318), ref _ic1309[277]);
OpSetC(E_1302, "sq", 0, ((V)((0.12 * ToNum(kk_1317)))), ref _ic1309[278]);
OpSetC(E_1302, "lift", 0, ((V)(((-1.6) * ToNum(kk_1317)))), ref _ic1309[279]);
OpSetC(E_1302, "tilt", 0, ((V)(((ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(tg_113, "u", ref _ic1309[280])) * 1.5))), ((V)((-1D))), ((V)(1D)))) * 3D) * ToNum(born_1318)))), ref _ic1309[281]);
}
tc_1303 = (ToNum(t_1301) - ToNum(cheerT_104));
if ((tc_1303 < 700D)) {
double u_1320 = 0;
double s_1321 = 0;
u_1320 = (tc_1303 / 700D);
s_1321 = FdLibm.Sin((u_1320 * System.Math.PI));
OpSetC(E_1302, "lift", 0, ((V)((s_1321 * 9D))), ref _ic1309[282]);
SetC(E_1302, "armL", Call(lerp_19, V.Undef, GetC(E_1302, "armL", ref _ic1309[283]), ((V)((150D + (20D * FdLibm.Sin((tc_1303 / 60D)))))), ((V)(s_1321))), ref _ic1309[284]);
SetC(E_1302, "armR", Call(lerp_19, V.Undef, GetC(E_1302, "armR", ref _ic1309[285]), ((V)((150D - (20D * FdLibm.Sin((tc_1303 / 60D)))))), ((V)(s_1321))), ref _ic1309[286]);
SetC(E_1302, "smile", ((V)(s_1321)), ref _ic1309[287]);
}
tm_1304 = (ToNum(t_1301) - ToNum(missT_105));
if (((tm_1304 < 600D) && (tc_1303 > 700D))) {
double s_1322 = 0;
s_1322 = FdLibm.Sin(((tm_1304 / 600D) * System.Math.PI));
OpSetC(E_1302, "sq", 0, ((V)((0.05 * s_1322))), ref _ic1309[288]);
OpSetC(E_1302, "armL", 1, ((V)((14D * s_1322))), ref _ic1309[289]);
OpSetC(E_1302, "armR", 1, ((V)((14D * s_1322))), ref _ic1309[290]);
}
InvokeC(me_96, "pose", ref _mc1323[110], E_1302);
yw_1305 = (((180D - ((ToNum(Add(PH0_70, GetC(V_53, "a", ref _ic1309[291]))) * 57.3) * 0.8)) + (FdLibm.Sin((ToNum(t_1301) / 900D)) * 4D)) + (ToNum(GetC(E_1302, "tilt", ref _ic1309[292])) * 0.6));
if (Truthy(mv_132)) {
V u_1324 = default;
double w_1325 = 0;
u_1324 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1301) - ToNum(GetC(mv_132, "t0", ref _ic1309[293]))) / ToNum(GetC(mv_132, "ms", ref _ic1309[294]))))), ((V)(0D)), ((V)(1D)));
w_1325 = FdLibm.Sin((System.Math.PI * ToNum(u_1324)));
yw_1305 = (yw_1305 - ((ToNum(GetC(mv_132, "dir", ref _ic1309[295])) * 72D) * w_1325));
InvokeC(me_96, "walk", ref _mc1323[111], ((V)((ToNum(t_1301) - ToNum((GetC(mv_132, "lt", ref _ic1309[296]) is var _t1326 && Truthy(_t1326) ? _t1326 : t_1301))))), ((V)((0.4 + (0.6 * w_1325)))), ((V)(0D)));
SetC(mv_132, "lt", t_1301, ref _ic1309[297]);
}
InvokeC(me_96, "yaw", ref _mc1323[112], ((V)(yw_1305)));
return default;
}, 1, "poseMe", false);
pawsAt_138 = FnTup((V _self1327, int _argc1328, V _a1330, V _a1331, V _a1332, V _a1333, V[] _rest1329) => {
IC[] _ic1343 = _ic;
V I_1334 = default;
V L_1335 = default;
V R_1336 = default;
V sz_1337 = default;
double sx_1338 = 0;
double sy_1339 = 0;
V zc_1340 = default;
Tup p0_1341 = default;
Tup w_1342 = default;
if (_self1327.IsNullish) _self1327 = GlobalV;
I_1334 = GetC(me_96, "I", ref _ic1343[298]);
L_1335 = ((I_1334 is var _t1344 && !Truthy(_t1344) ? _t1344 : GetC(I_1334, "W", ref _ic1343[299])) is var _t1345 && !Truthy(_t1345) ? _t1345 : GetC(GetC(I_1334, "W", ref _ic1343[300]), "pawL", ref _ic1343[301]));
R_1336 = ((I_1334 is var _t1346 && !Truthy(_t1346) ? _t1346 : GetC(I_1334, "W", ref _ic1343[302])) is var _t1347 && !Truthy(_t1347) ? _t1347 : GetC(GetC(I_1334, "W", ref _ic1343[303]), "pawR", ref _ic1343[304]));
if (((!(Truthy(L_1335)) || !(Truthy(R_1336))) || !(IsFiniteV(Add(Add(Add(GetI(L_1335, 0), GetI(L_1335, 1)), GetI(R_1336, 0)), GetI(R_1336, 1)))))) {
return Tup.Of(V.Null);
}
sz_1337 = GetC(me_96, "size", ref _ic1343[305]);
sx_1338 = ((ToNum(GetC(me_96, "x", ref _ic1343[306])) - (ToNum(sz_1337) / 2D)) + ((ToNum(Add(GetI(L_1335, 0), GetI(R_1336, 0))) / 200D) * ToNum(sz_1337)));
sy_1339 = ((ToNum(GetC(me_96, "y", ref _ic1343[307])) - (ToNum(sz_1337) * 0.93)) + ((ToNum(Add(GetI(L_1335, 1), GetI(R_1336, 1))) / 200D) * ToNum(sz_1337)));
zc_1340 = CallT(toC_54, V.Undef, GetI(HOLD_67, 0), GetI(HOLD_67, 2)).Get(1);
p0_1341 = CallT(P0_41, V.Undef, ((V)(0D)), ((V)(0D)), zc_1340);
w_1342 = CallT(fromC_55, V.Undef, ((V)(((sx_1338 - ToNum(p0_1341.Get(0))) / ToNum(p0_1341.Get(2))))), zc_1340);
return new Tup(w_1342.Get(0), ((V)((((ToNum(p0_1341.Get(1)) - sy_1339) / ToNum(p0_1341.Get(2))) + (BR_43 * 0.3)))), w_1342.Get(1));
return default;
}, 0, "pawsAt", false);
{ V _t1348 = ctx_37;
if (_t1348.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1348));
{ V _t1349 = Get(_t1348, "bg");
bg_38 = _t1349; }
{ V _t1350 = Get(_t1348, "W");
W_39 = _t1350; }
{ V _t1351 = Get(_t1348, "H");
H_40 = _t1351; } }
P0_41 = InvokeC(YG_16, "cam", ref _mc1352[113], ((V)(2.4)), ((V)(1.9)), ((V)(166D)), ((V)(112D)));
G_42 = 9.8;
BR_43 = 0.12;
RR_44 = 0.23;
RT_45 = 0.018;
RY_46 = 3.05;
RZ_47 = 5D;
BZ_48 = 5.38;
PZ_49 = 5.72;
GZ_50 = 7.6;
DW_51 = 4.2;
D0_52 = (RZ_47 - 1.2);
V_53 = Lit(ref _sh[124], _ln[124], ((V)(0D)), ((V)(D0_52)), ((V)(1D)), ((V)(0D)));
toC_54 = FnTup((V _arrowThis1361, int _argc1353, V x_1359, V z_1360, V _a1357, V _a1358, V[] _rest1354) => {
IC[] _ic1363 = _ic;
double dz_1362 = 0;
dz_1362 = (ToNum(z_1360) - RZ_47);
return new Tup(((V)(((ToNum(x_1359) * ToNum(GetC(V_53, "c", ref _ic1363[308]))) + (dz_1362 * ToNum(GetC(V_53, "s", ref _ic1363[309])))))), ((V)((((ToNum(Add(((V)(RZ_47)), GetC(V_53, "d", ref _ic1363[310]))) - D0_52) - (ToNum(x_1359) * ToNum(GetC(V_53, "s", ref _ic1363[311])))) + (dz_1362 * ToNum(GetC(V_53, "c", ref _ic1363[312])))))));
return default;
}, 2, "", true);
fromC_55 = FnTup((V _arrowThis1372, int _argc1364, V x_1370, V z_1371, V _a1368, V _a1369, V[] _rest1365) => {
IC[] _ic1374 = _ic;
double zr_1373 = 0;
zr_1373 = (((ToNum(z_1371) - RZ_47) - ToNum(GetC(V_53, "d", ref _ic1374[313]))) + D0_52);
return new Tup(((V)(((ToNum(x_1370) * ToNum(GetC(V_53, "c", ref _ic1374[314]))) - (zr_1373 * ToNum(GetC(V_53, "s", ref _ic1374[315])))))), ((V)(((RZ_47 + (ToNum(x_1370) * ToNum(GetC(V_53, "s", ref _ic1374[316])))) + (zr_1373 * ToNum(GetC(V_53, "c", ref _ic1374[317])))))));
return default;
}, 2, "", true);
P_56 = Fn((V _arrowThis1384, int _argc1375, V x_1381, V y_1382, V z_1383, V _a1380, V[] _rest1376) => {
Tup c_1385 = default;
c_1385 = CallT(toC_54, V.Undef, x_1381, z_1383);
return Call(P0_41, V.Undef, c_1385.Get(0), y_1382, c_1385.Get(1));
return default;
}, 3, "", true);
FZ_57 = 0.95;
PX_58 = 0D;
TH_59 = ((62D * System.Math.PI) / 180D);
THROW_60 = 120D;
READY_61 = 0D;
DT_62 = (1D / 240D);
LIFE_63 = 3.2;
SM_64 = GetC(YG_16, "SM", ref _ic1386[318]);
eo_65 = Fn((V _arrowThis1393, int _argc1387, V u_1311, V _a1390, V _a1391, V _a1392, V[] _rest1388) => {
return ((V)((1D - ((1D - ToNum(u_1311)) * (1D - ToNum(u_1311))))));
}, 1, "", true);
ei_66 = Fn((V _arrowThis1401, int _argc1394, V u_1400, V _a1397, V _a1398, V _a1399, V[] _rest1395) => {
return ((V)((ToNum(u_1400) * ToNum(u_1400))));
}, 1, "", true);
HOLD_67 = V.Undef;
REL_68 = V.Undef;
L0_69 = V.Undef;
PH0_70 = V.Undef;
vMid_71 = V.Undef;
Call(setView_72, V.Undef, ((V)(0D)), ((V)(D0_52)));
AMP_73 = 0.75;
W1_74 = 0.9;
W2_75 = 1.35;
M_76 = Lit(ref _sh[125], _ln[125], ((V)(double.PositiveInfinity)), ((V)(double.PositiveInfinity)));
hxAt_77 = Fn((V _arrowThis1409, int _argc1402, V t_1408, V _a1405, V _a1406, V _a1407, V[] _rest1403) => {
IC[] _ic1412 = _ic;
double a_1410 = 0;
double ph_1411 = 0;
if (Truthy((GetC(api_139, "_still", ref _ic1412[319]) is var _t1413 && Truthy(_t1413) ? _t1413 : (Le(t_1408, GetC(M_76, "t1", ref _ic1412[320])) ? V.True : V.False)))) {
return ((V)(0D));
}
a_1410 = (AMP_73 * Min(1D, ((ToNum(t_1408) - ToNum(GetC(M_76, "t1", ref _ic1412[321]))) / 1500D)));
ph_1411 = (Le(t_1408, GetC(M_76, "t2", ref _ic1412[326])) ? (((ToNum(t_1408) - ToNum(GetC(M_76, "t1", ref _ic1412[322]))) / 1000D) * W1_74) : ((((ToNum(GetC(M_76, "t2", ref _ic1412[323])) - ToNum(GetC(M_76, "t1", ref _ic1412[324]))) / 1000D) * W1_74) + (((ToNum(t_1408) - ToNum(GetC(M_76, "t2", ref _ic1412[325]))) / 1000D) * W2_75)));
return ((V)((FdLibm.Sin(ph_1411) * a_1410)));
return default;
}, 1, "", true);
court_78 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[126], _ln[126], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_39).S(" ").V(H_40).End())), ((V)("yg-layer")), ((V)("none")), ((V)("overflow:visible"))));
InvokeC(GetC(bg_38, "parentNode", ref _ic1386[327]), "insertBefore", ref _mc1352[114], court_78, bg_38);
Call(drawCourt_79, V.Undef, court_78);
shG_80 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
hoopG_81 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
backG_82 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_81);
tgL_83 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_81);
slotB_84 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_81);
frontG_85 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_81);
slotH_86 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
{
V d_1414 = default;
d_1414 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_38);
SetC(d_1414, "innerHTML", ((V)(string.Concat("<linearGradient id=\"hcPole\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#a8781e\"/><stop offset=\"0.45\" stop-color=\"#f6d677\"/><stop offset=\"1\" stop-color=\"#a8781e\"/></linearGradient>", "<linearGradient id=\"hcPad\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#1f4fa8\"/><stop offset=\"0.45\" stop-color=\"#3f7fe0\"/><stop offset=\"1\" stop-color=\"#1f4fa8\"/></linearGradient>", "<linearGradient id=\"hcBoard\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.92\"/><stop offset=\"1\" stop-color=\"#d9ecf8\" stop-opacity=\"0.92\"/></linearGradient>"))), ref _ic1386[328]);
}
hx_87 = ((V)(0D));
netSw_88 = 0D;
netAt_89 = ((V)((-9D)));
lastHx_90 = V.Null;
posAt_95 = FnTup((V _arrowThis1423, int _argc1415, V S1_1421, V t_1422, V _a1419, V _a1420, V[] _rest1416) => {
IC[] _ic1429 = _ic;
V f_1424 = default;
double i_1425 = 0;
double u_1426 = 0;
V A_1427 = default;
V B_1428 = default;
f_1424 = Call(cl_18, V.Undef, ((V)((ToNum(t_1422) / DT_62))), ((V)(0D)), ((V)((ToNum(GetLen(GetC(S1_1421, "pos", ref _ic1429[329]))) - 1.001))));
i_1425 = System.Math.Floor(ToNum(f_1424));
u_1426 = (ToNum(f_1424) - i_1425);
A_1427 = GetIdx(GetC(S1_1421, "pos", ref _ic1429[330]), i_1425);
B_1428 = GetIdx(GetC(S1_1421, "pos", ref _ic1429[331]), (i_1425 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetI(A_1427, 0), GetI(B_1428, 0), ((V)(u_1426))), Call(lerp_19, V.Undef, GetI(A_1427, 1), GetI(B_1428, 1), ((V)(u_1426))), Call(lerp_19, V.Undef, GetI(A_1427, 2), GetI(B_1428, 2), ((V)(u_1426))));
return default;
}, 2, "", true);
me_96 = InvokeC(ctx_37, "creature", ref _mc1352[115], GetC(ctx_37, "playerKey", ref _ic1386[332]), Lit(ref _sh[127], _ln[127], ((V)(180D))));
f0_97 = CallT(P_56, V.Undef, ((V)(PX_58)), ((V)(0D)), ((V)((0.25 + FZ_57))));
InvokeC(me_96, "set", ref _mc1352[116], f0_97.Get(0), f0_97.Get(1), ((V)((1.12 * ToNum(f0_97.Get(2))))));
meSh_98 = Invoke(YG_16, "shadow", shG_80, Add(f0_97.Get(0), ((V)(((10D * ToNum(f0_97.Get(2))) / 101.4)))), ((V)((ToNum(f0_97.Get(1)) - 2D))), ((V)(((46D * ToNum(f0_97.Get(2))) / 101.4))), ((V)(0.2)));
balls_99 = Arr();
held_100 = V.Null;
nextAt_101 = 0D;
streak_102 = 0D;
fire_103 = 0D;
cheerT_104 = ((V)((-9D)));
missT_105 = ((V)((-9D)));
made_106 = 0D;
tNow_107 = ((V)(0D));
thr_108 = V.Null;
lastThrow_109 = V.Null;
clangAt_110 = ((V)(0D));
tg_113 = Lit(ref _sh[128], _ln[128], ((V)((-0.6))), ((V)(1D)), ((V)((-1D))), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)(0D)), ((V)(0D)));
TA_114 = 0.6;
TV_115 = Fn((V _arrowThis1436, int _argc1430, V _a1432, V _a1433, V _a1434, V _a1435, V[] _rest1431) => {
IC[] _ic1437 = _ic;
return ((V)((GeN(GetC(ctx_37, "score", ref _ic1437[334]), 50D) ? 0.8 : (LtN(GetC(M_76, "t1", ref _ic1437[333]), double.PositiveInfinity) ? 0.7 : 0.6))));
}, 0, "", true);
tgG_118 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[129], _ln[129], ((V)("hidden"))), tgL_83);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[130], _ln[130], ((V)(1.3)), ((V)(0.7)), ((V)(0.13)), ((V)("#3d1268")), ((V)(0.18))), tgG_118);
tRed_119 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tgG_118);
tGreen_120 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[131], _ln[131], ((V)("hidden"))), tgG_118);
InvokeC(Arr(Arr(tRed_119, ((V)("#e8332e"))), Arr(tGreen_120, ((V)("#2fbf5c")))), "forEach", ref _mc1352[118], Fn((V _arrowThis1449, int _argc1438, V _a1440, V _a1441, V _a1442, V _a1443, V[] _rest1439) => {
MC[] _mc1462 = _mc;
V g_1446 = default;
V red_1448 = default;
{ V _t1444 = ListOf(_a1440);
{ V _t1445 = GetIdx(_t1444, 0D);
g_1446 = _t1445; }
{ V _t1447 = GetIdx(_t1444, 1D);
red_1448 = _t1447; }
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[132], _ln[132], ((V)(1D)), red_1448, ((V)("#3d1268")), ((V)(0.14))), g_1446);
InvokeC(Arr(Arr(((V)(0.74)), ((V)("#ffffff"))), Arr(((V)(0.48)), red_1448), Arr(((V)(0.22)), ((V)("#ffffff"))), Arr(((V)(0.1)), red_1448)), "forEach", ref _mc1462[117], Fn((V _arrowThis1461, int _argc1450, V _a1452, V _a1453, V _a1454, V _a1455, V[] _rest1451) => {
V q_1458 = default;
V c_1460 = default;
{ V _t1456 = ListOf(_a1452);
{ V _t1457 = GetIdx(_t1456, 0D);
q_1458 = _t1457; }
{ V _t1459 = GetIdx(_t1456, 1D);
c_1460 = _t1459; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[133], _ln[133], q_1458, c_1460), g_1446);
}, 1, "", true));
return default;
}, 1, "", true));
SPOTS_127 = InvokeC(Arr(Arr(((V)(0D)), ((V)(D0_52))), Arr(((V)(32D)), ((V)(D0_52))), Arr(((V)(52D)), ((V)((D0_52 - 0.1)))), Arr(((V)(0D)), ((V)((D0_52 + 0.8)))), Arr(((V)((-52D))), ((V)((D0_52 - 0.1)))), Arr(((V)((-32D))), ((V)(D0_52)))), "map", ref _mc1352[119], FnTup((V _arrowThis1474, int _argc1463, V _a1465, V _a1466, V _a1467, V _a1468, V[] _rest1464) => {
V a_1471 = default;
V d_1473 = default;
{ V _t1469 = ListOf(_a1465);
{ V _t1470 = GetIdx(_t1469, 0D);
a_1471 = _t1470; }
{ V _t1472 = GetIdx(_t1469, 1D);
d_1473 = _t1472; }
}
return new Tup(((V)(((ToNum(a_1471) * System.Math.PI) / 180D))), d_1473);
}, 1, "", true));
moveMs_128 = Fn((V _arrowThis1481, int _argc1475, V a0_1263, V a1_1262, V _a1479, V _a1480, V[] _rest1476) => {
return ((V)(Round((700D + (((14D * System.Math.Abs((ToNum(a1_1262) - ToNum(a0_1263)))) * 180D) / System.Math.PI)))));
}, 2, "", true);
spot_129 = 0D;
atSpot_130 = 0D;
wantMove_131 = (false ? V.True : V.False);
mv_132 = V.Null;
api_139 = NewObj(19).Put("start", Fn((V _self1482, int _argc1483, V _a1485, V _a1486, V _a1487, V _a1488, V[] _rest1484) => {
MC[] _mc1499 = _mc;
IC[] _ic1500 = _ic;
if (_self1482.IsNullish) _self1482 = GlobalV;
Call(goSpot_136, V.Undef, ((V)(0D)));
if (!(Truthy(held_100))) {
held_100 = Call(mkBall_111, V.Undef);
}
InvokeC(balls_99, "forEach", ref _mc1499[122], Fn((V _arrowThis1496, int _argc1489, V b_1495, V _a1492, V _a1493, V _a1494, V[] _rest1490) => {
MC[] _mc1498 = _mc;
IC[] _ic1497 = _ic;
InvokeC(GetC(b_1495, "g", ref _ic1497[335]), "remove", ref _mc1498[120]);
InvokeC(GetC(b_1495, "sh", ref _ic1497[336]), "remove", ref _mc1498[121]);
return default;
}, 1, "", true));
balls_99 = Arr();
streak_102 = 0D;
fire_103 = 0D;
made_106 = 0D;
SetC(M_76, "t1", SetC(M_76, "t2", ((V)(double.PositiveInfinity)), ref _ic1500[337]), ref _ic1500[338]);
hx_87 = ((V)(0D));
lastHx_90 = V.Null;
thr_108 = V.Null;
SetC(tg_113, "u", ((V)((-0.6))), ref _ic1500[339]);
SetC(tg_113, "dir", ((V)(1D)), ref _ic1500[340]);
SetC(tg_113, "lt", ((V)((-1D))), ref _ic1500[341]);
SetC(tg_113, "ok", ((V)(0D)), ref _ic1500[342]);
SetC(tg_113, "tL", ((V)((-1D))), ref _ic1500[343]);
SetC(tg_113, "stop", ((V)(0D)), ref _ic1500[344]);
return default;
}, 0, "start", false)).Put("down", Fn((V _self1501, int _argc1502, V _a1504, V _a1505, V _a1506, V _a1507, V[] _rest1503) => {
IC[] _ic1508 = _ic;
if (_self1501.IsNullish) _self1501 = GlobalV;
if (Truthy((mv_132 is var _t1509 && Truthy(_t1509) ? _t1509 : (!(Truthy(GetC(ctx_37, "playing", ref _ic1508[345]))) ? V.True : V.False)))) {
return default;
}
Call(shoot_122, V.Undef);
return default;
}, 0, "down", false)).Put("key", Fn((V _self1510, int _argc1511, V k_1517, V dn_1518, V _a1515, V _a1516, V[] _rest1512) => {
IC[] _ic1520 = _ic;
if (_self1510.IsNullish) _self1510 = GlobalV;
if (Truthy((dn_1518 is var _t1519 && !Truthy(_t1519) ? _t1519 : ((SEqS(k_1517, " ") || SEqS(k_1517, "ArrowUp")) ? V.True : V.False)))) {
if (Truthy(GetC(ctx_37, "playing", ref _ic1520[346]))) {
Call(shoot_122, V.Undef);
}
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_shoot", Fn((V _arrowThis1527, int _argc1521, V _a1523, V _a1524, V _a1525, V _a1526, V[] _rest1522) => {
return Call(shoot_122, V.Undef);
}, 0, "_shoot", true)).Put("_tg", Fn((V _arrowThis1534, int _argc1528, V _a1530, V _a1531, V _a1532, V _a1533, V[] _rest1529) => {
IC[] _ic1535 = _ic;
return Lit(ref _sh[134], _ln[134], Add(hx_87, GetC(tg_113, "u", ref _ic1535[347])), GetC(tg_113, "u", ref _ic1535[348]), GetC(tg_113, "ok", ref _ic1535[349]), GetC(tg_113, "dir", ref _ic1535[350]));
}, 0, "_tg", true)).Put("_tgAt", Fn((V _arrowThis1543, int _argc1536, V u_1542, V _a1539, V _a1540, V _a1541, V[] _rest1537) => {
IC[] _ic1544 = _ic;
SetC(tg_113, "u", u_1542, ref _ic1544[351]);
return default;
}, 1, "_tgAt", true)).Put("_sim", Fn((V _arrowThis1552, int _argc1545, V d_1551, V _a1548, V _a1549, V _a1550, V[] _rest1546) => {
IC[] _ic1556 = _ic;
V tL_1553 = default;
V A1_1554 = default;
V S1_1555 = default;
tL_1553 = Add(tNow_107, ((V)(THROW_60)));
A1_1554 = Call(aimAt_94, V.Undef, d_1551, tL_1553);
S1_1555 = Call(sim_93, V.Undef, GetC(A1_1554, "v", ref _ic1556[352]), GetC(A1_1554, "ph", ref _ic1556[353]), tL_1553);
return Lit(ref _sh[135], _ln[135], GetC(S1_1555, "scored", ref _ic1556[354]), GetC(S1_1555, "swish", ref _ic1556[355]));
return default;
}, 1, "_sim", true)).Put("_balls", Fn((V _arrowThis1563, int _argc1557, V _a1559, V _a1560, V _a1561, V _a1562, V[] _rest1558) => {
MC[] _mc1573 = _mc;
return InvokeC(balls_99, "map", ref _mc1573[123], FnTup((V _arrowThis1571, int _argc1564, V b_1570, V _a1567, V _a1568, V _a1569, V[] _rest1565) => {
IC[] _ic1572 = _ic;
return new Tup(GetC(GetC(b_1570, "S", ref _ic1572[356]), "scored", ref _ic1572[357]), GetC(b_1570, "fired", ref _ic1572[358]));
}, 1, "", true));
}, 0, "_balls", true)).Put("_M", M_76).Put("_still", (false ? V.True : V.False)).Put("_ready", Fn((V _arrowThis1580, int _argc1574, V _a1576, V _a1577, V _a1578, V _a1579, V[] _rest1575) => {
return ((((!(!(Truthy(held_100))) && !(Truthy(thr_108))) && !(Truthy(mv_132))) && !(Truthy(wantMove_131))) ? V.True : V.False);
}, 0, "_ready", true)).Put("timeUp", Fn((V _self1581, int _argc1582, V _a1584, V _a1585, V _a1586, V _a1587, V[] _rest1583) => {
MC[] _mc1588 = _mc;
if (_self1581.IsNullish) _self1581 = GlobalV;
InvokeC(ctx_37, "finish", ref _mc1588[124], Lit(ref _sh[136], _ln[136], ((V)(JsStrBuf.Begin().N(made_106).S(" basket").S(((made_106 == 1D) ? "" : "s")).End()))));
return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1589, int _argc1590, V st_1596, V _a1593, V _a1594, V _a1595, V[] _rest1591) => {
if (_self1589.IsNullish) _self1589 = GlobalV;
if (GeN(st_1596, 2D)) {
cheerT_104 = tNow_107;
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self1597, int _argc1598, V _a1600, V _a1601, V _a1602, V _a1603, V[] _rest1599) => {
MC[] _mc1604 = _mc;
if (_self1597.IsNullish) _self1597 = GlobalV;
InvokeC(court_78, "remove", ref _mc1604[125]);
return default;
}, 0, "destroy", false)).Put("_spot", Fn((V _arrowThis1611, int _argc1605, V _a1607, V _a1608, V _a1609, V _a1610, V[] _rest1606) => {
IC[] _ic1612 = _ic;
return Lit(ref _sh[137], _ln[137], ((V)(spot_129)), ((V)(atSpot_130)), GetC(V_53, "a", ref _ic1612[359]), GetC(V_53, "d", ref _ic1612[360]), (!(!(Truthy(mv_132))) ? V.True : V.False), (Truthy(mv_132) ? GetC(mv_132, "ms", ref _ic1612[361]) : ((V)(0D))));
}, 0, "_spot", true)).Put("_goSpot", Fn((V _arrowThis1620, int _argc1613, V i_1619, V _a1616, V _a1617, V _a1618, V[] _rest1614) => {
return Call(goSpot_136, V.Undef, i_1619);
}, 1, "_goSpot", true)).Put("_walk", Fn((V _arrowThis1627, int _argc1621, V _a1623, V _a1624, V _a1625, V _a1626, V[] _rest1622) => {
if (!(Truthy(mv_132))) {
Call(startMove_134, V.Undef, tNow_107);
Call(stepMove_135, V.Undef, tNow_107);
}
return default;
}, 0, "_walk", true)).Put("_now", Fn((V _arrowThis1634, int _argc1628, V _a1630, V _a1631, V _a1632, V _a1633, V[] _rest1629) => {
return tNow_107;
}, 0, "_now", true)).Put("update", Fn((V _self1635, int _argc1636, V dt_1642, V t_1643, V _a1640, V _a1641, V[] _rest1637) => {
MC[] _mc1657 = _mc;
IC[] _ic1646 = _ic;
if (_self1635.IsNullish) _self1635 = GlobalV;
tNow_107 = t_1643;
hx_87 = Call(hxAt_77, V.Undef, t_1643);
Call(schedule_126, V.Undef);
if (Truthy(((((wantMove_131 is var _t1644 && !Truthy(_t1644) ? _t1644 : (!(Truthy(mv_132)) ? V.True : V.False)) is var _t1645 && !Truthy(_t1645) ? _t1645 : (!(Truthy(thr_108)) ? V.True : V.False)) is var _t1647 && !Truthy(_t1647) ? _t1647 : GetC(ctx_37, "playing", ref _ic1646[362])) is var _t1658 && !Truthy(_t1658) ? _t1658 : InvokeC(balls_99, "every", ref _mc1657[126], Fn((V _arrowThis1655, int _argc1648, V b_1654, V _a1651, V _a1652, V _a1653, V[] _rest1649) => {
IC[] _ic1656 = _ic;
return (Truthy(GetC(GetC(b_1654, "S", ref _ic1656[367]), "scored", ref _ic1656[368])) ? (Gt(((V)(((ToNum(t_1643) - ToNum(GetC(b_1654, "tl", ref _ic1656[363]))) / 1000D))), Add(GetC(GetC(b_1654, "S", ref _ic1656[364]), "tScore", ref _ic1656[365]), ((V)(0.45)))) ? V.True : V.False) : GetC(b_1654, "missed", ref _ic1656[366]));
}, 1, "", true))))) {
Call(startMove_134, V.Undef, t_1643);
}
Call(stepMove_135, V.Undef, t_1643);
if (Truthy(((((!(Truthy(held_100)) && !(Truthy(thr_108))) && GtN(t_1643, nextAt_101)) ? V.True : V.False) is var _t1659 && !Truthy(_t1659) ? _t1659 : GetC(ctx_37, "playing", ref _ic1646[369])))) {
held_100 = Call(mkBall_111, V.Undef);
SetC(held_100, "pop", ((V)(0D)), ref _ic1646[370]);
}
if (Truthy((held_100 is var _t1660 && !Truthy(_t1660) ? _t1660 : (!GetC(held_100, "pop", ref _ic1646[371]).IsNullish ? V.True : V.False)))) {
SetC(held_100, "pop", ((V)(Min(1D, ((ToNum(t_1643) - ToNum(GetC(held_100, "born", ref _ic1646[372]))) / 220D)))), ref _ic1646[373]);
if (GeN(GetC(held_100, "pop", ref _ic1646[374]), 1D)) {
SetC(held_100, "pop", V.Null, ref _ic1646[375]);
}
}
if (Truthy((thr_108 is var _t1661 && !Truthy(_t1661) ? _t1661 : (Ge(t_1643, GetC(thr_108, "tL", ref _ic1646[376])) ? V.True : V.False)))) {
Call(launch_123, V.Undef);
}
if (Truthy(held_100)) {
if (Truthy(thr_108)) {
V u_1662 = default;
double e_1663 = 0;
u_1662 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1643) - ToNum(GetC(thr_108, "t0", ref _ic1646[377]))) / Max(1D, (ToNum(GetC(thr_108, "tL", ref _ic1646[378])) - ToNum(GetC(thr_108, "t0", ref _ic1646[379]))))))), ((V)(0D)), ((V)(1D)));
e_1663 = H1664(ToNum(u_1662));
SetC(held_100, "x", Call(lerp_19, V.Undef, GetI(GetC(thr_108, "from", ref _ic1646[380]), 0), GetI(REL_68, 0), ((V)(e_1663))), ref _ic1646[381]);
SetC(held_100, "y", Call(lerp_19, V.Undef, GetI(GetC(thr_108, "from", ref _ic1646[382]), 1), GetI(REL_68, 1), ((V)(e_1663))), ref _ic1646[383]);
SetC(held_100, "z", Call(lerp_19, V.Undef, GetI(GetC(thr_108, "from", ref _ic1646[384]), 2), GetI(REL_68, 2), ((V)(e_1663))), ref _ic1646[385]);
} else {
V kk_1665 = default;
V pw_1666 = default;
kk_1665 = (GetC(held_100, "kk", ref _ic1646[386]) is var _t1667 && Truthy(_t1667) ? _t1667 : ((V)(0D)));
pw_1666 = Call(pawsAt_138, V.Undef);
if (Truthy(pw_1666)) {
SetC(held_100, "x", GetI(pw_1666, 0), ref _ic1646[387]);
SetC(held_100, "y", GetI(pw_1666, 1), ref _ic1646[388]);
SetC(held_100, "z", GetI(pw_1666, 2), ref _ic1646[389]);
} else {
SetC(held_100, "x", GetI(HOLD_67, 0), ref _ic1646[390]);
SetC(held_100, "y", ((V)(((ToNum(GetI(HOLD_67, 1)) - (0.22 * ToNum(kk_1665))) + ((FdLibm.Sin((ToNum(t_1643) / 400D)) * 0.012) * (1D - ToNum(kk_1665)))))), ref _ic1646[391]);
SetC(held_100, "z", ((V)((ToNum(GetI(HOLD_67, 2)) - (0.05 * ToNum(kk_1665))))), ref _ic1646[392]);
}
SetC(held_100, "fire", ((V)(((fire_103 > 0D) ? 1D : 0D))), ref _ic1646[393]);
}
}
{
foreach (V _k1668 in new JsIter(balls_99)) {
V b_1669 = default;
b_1669 = _k1668;
double tt_1670 = 0;
Tup p_1671 = default;
V behind_1672 = default;
V lay_1673 = default;
tt_1670 = ((ToNum(t_1643) - ToNum(GetC(b_1669, "tl", ref _ic1646[394]))) / 1000D);
p_1671 = CallT(posAt_95, V.Undef, GetC(b_1669, "S", ref _ic1646[395]), ((V)(tt_1670)));
SetC(b_1669, "x", p_1671.Get(0), ref _ic1646[396]);
SetC(b_1669, "y", p_1671.Get(1), ref _ic1646[397]);
SetC(b_1669, "z", p_1671.Get(2), ref _ic1646[398]);
SetC(b_1669, "spin", ((V)((tt_1670 * 9D))), ref _ic1646[399]);
while ((Lt(GetC(b_1669, "fired", ref _ic1646[400]), GetLen(GetC(GetC(b_1669, "S", ref _ic1646[401]), "ev", ref _ic1646[402]))) && LeN(GetI(GetK(GetC(GetC(b_1669, "S", ref _ic1646[403]), "ev", ref _ic1646[404]), GetC(b_1669, "fired", ref _ic1646[405])), 0), tt_1670))) {
V e_1674 = default;
e_1674 = GetI(GetIdx(GetC(GetC(b_1669, "S", ref _ic1646[406]), "ev", ref _ic1646[407]), IncM(b_1669, "fired", 1D, false)), 1);
if (SEqS(e_1674, "rim")) {
if (((ToNum(t_1643) - ToNum(clangAt_110)) > 120D)) {
InvokeC(SFX_21, "clang", ref _mc1657[127]);
clangAt_110 = t_1643;
}
} else {
if ((SEqS(e_1674, "board") || SEqS(e_1674, "ground"))) {
InvokeC(SFX_21, "thud", ref _mc1657[128]);
} else {
if (SEqS(e_1674, "basket")) {
Call(basket_124, V.Undef, b_1669);
}
}
}
}
if (((!(Truthy(GetC(GetC(b_1669, "S", ref _ic1646[408]), "scored", ref _ic1646[409]))) && !(Truthy(GetC(b_1669, "missed", ref _ic1646[410])))) && ((tt_1670 >= 2.2) || (GeN(GetC(GetC(b_1669, "S", ref _ic1646[411]), "tGround", ref _ic1646[412]), 0D) && Ge(((V)(tt_1670)), GetC(GetC(b_1669, "S", ref _ic1646[413]), "tGround", ref _ic1646[414])))))) {
SetC(b_1669, "missed", ((V)(1D)), ref _ic1646[415]);
Call(missed_125, V.Undef);
}
behind_1672 = ((GtN(CallT(toC_54, V.Undef, GetC(b_1669, "x", ref _ic1646[416]), GetC(b_1669, "z", ref _ic1646[417])).Get(1), (ToNum(CallT(toC_54, V.Undef, ((V)(0D)), ((V)(RZ_47))).Get(1)) - 0.3)) && LtN(GetC(b_1669, "y", ref _ic1646[418]), (RY_46 + 0.9))) ? V.True : V.False);
lay_1673 = (Truthy(behind_1672) ? slotB_84 : slotH_86);
if (!SEq(GetC(GetC(b_1669, "g", ref _ic1646[419]), "parentNode", ref _ic1646[420]), lay_1673)) {
InvokeC(lay_1673, "appendChild", ref _mc1657[129], GetC(b_1669, "g", ref _ic1646[421]));
}
if (Truthy(((GetC(b_1669, "fire", ref _ic1646[422]) is var _t1675 && !Truthy(_t1675) ? _t1675 : (LtN(InvokeC(GV("Math", ref _ic1646[423]), "random", ref _mc1657[130]), 0.5) ? V.True : V.False)) is var _t1676 && !Truthy(_t1676) ? _t1676 : ((tt_1670 < 1.2) ? V.True : V.False)))) {
Tup s_1677 = default;
s_1677 = CallT(P_56, V.Undef, GetC(b_1669, "x", ref _ic1646[424]), GetC(b_1669, "y", ref _ic1646[425]), GetC(b_1669, "z", ref _ic1646[426]));
Invoke(ctx_37, "burst", s_1677.Get(0), s_1677.Get(1), ((V)("spark")), ((V)(1D)), Lit(ref _sh[138], _ln[138], ((V)(30D)), ((V)(0.4)), ((V)((-40D))), ((V)("#ffb03a"))));
}
}
}
balls_99 = InvokeC(balls_99, "filter", ref _mc1657[133], Fn((V _arrowThis1685, int _argc1678, V b_1684, V _a1681, V _a1682, V _a1683, V[] _rest1679) => {
MC[] _mc1687 = _mc;
IC[] _ic1686 = _ic;
if ((((ToNum(t_1643) - ToNum(GetC(b_1684, "tl", ref _ic1686[427]))) / 1000D) > LIFE_63)) {
InvokeC(GetC(b_1684, "g", ref _ic1686[428]), "remove", ref _mc1687[131]);
InvokeC(GetC(b_1684, "sh", ref _ic1686[429]), "remove", ref _mc1687[132]);
return (false ? V.True : V.False);
}
return (true ? V.True : V.False);
return default;
}, 1, "", true));
Call(slideTarget_116, V.Undef, t_1643);
Call(judge_117, V.Undef, t_1643);
Call(drawTarget_121, V.Undef, t_1643);
Call(poseMe_137, V.Undef, t_1643);
Call(drawHoop_91, V.Undef, t_1643);
{
foreach (V _k1688 in new JsIter(new ArrBuilder().Add(held_100).Spread(balls_99).V)) {
V b_1689 = default;
b_1689 = _k1688;
if (Truthy(b_1689)) {
Call(drawBall_112, V.Undef, b_1689, t_1643);
}
}
}
return default;
}, 2, "update", false)).V;
Call(drawHoop_91, V.Undef, ((V)(0D)));
held_100 = Call(mkBall_111, V.Undef);
return api_139;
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
