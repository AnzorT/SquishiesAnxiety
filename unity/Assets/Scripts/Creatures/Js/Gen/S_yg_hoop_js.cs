// yg-hoop.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_hoop_js
    {

        // moveMs (yg-hoop.js:320), called directly
        static double H1278(double a0_1280, double a1_1279) { return Round((700D + (((14D * System.Math.Abs((a1_1279 - a0_1280))) * 180D) / System.Math.PI))); }
        // eo (yg-hoop.js:62), called directly
        static double H1327(double u_1328) { return (1D - ((1D - u_1328) * (1D - u_1328))); }
        // ei (yg-hoop.js:62), called directly
        static double H1681(double u_1417) { return (u_1417 * u_1417); }
        static bool GOLD_;   // (Unity, 2026-12-13) the Gold style picked (set in make)
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(417);
_mc = NewMC(131);
_sh = new Shape[143];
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
MC[] _mc1707 = _mc;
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
InvokeC(YG_16, "add", ref _mc1707[130], NewObj(13).Put("id", ((V)("hoop"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hoop Shot"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff9a4a"))).Put("icon", ICON_22).Put("dur", ((V)(45D))).Put("stars", Arr(((V)(30D)), ((V)(60D)), ((V)(100D)))).Put("coinK", ((V)(0.35))).Put("hint", ((V)("Tap when the target turns green"))).Put("how", Arr(((V)("A red and white target slides across the hoop. It turns GREEN when a shot would go in.")), ((V)("Tap anywhere while it's green: it stops and the ball comes down on it! Right in the middle = swish.")), ((V)("Swish 3, rim or bank 2. Every basket adds 10 seconds! Three in a row = on fire.")), ((V)("Every 3 baskets you move to a new spot. From 20 points the hoop moves too: keep shooting!")))).Put("options", Arr(NewObj(2).Put("id", ((V)("classic"))).Put("label", ((V)("Classic"))).V, NewObj(2).Put("id", ((V)("gold"))).Put("label", ((V)("Gold"))).V)).Put("make", Fn((V _self30, int _argc31, V ctx_37, V _a34, V _a35, V _a36, V[] _rest32) => {
MC[] _mc1369 = _mc;
IC[] _ic1403 = _ic;
// (Unity, 2026-12-13, the user: the gold hoop as a style in Hoop Shot; hand-edited, as the zip's yg-hoop.js isn't in the
// repo: UNITY_LEFT.md) the Gold style draws the pole, its base, the arm, the bracket, the backboard's square and the rim in gold
GOLD_ = SEqS(Get(Get(ctx_37, "G"), "_opt"), "gold");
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
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_164), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"hcSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fbaf2\"/><stop offset=\"0.6\" stop-color=\"#b6e0fb\"/><stop offset=\"1\" stop-color=\"#e8f6ff\"/></linearGradient>").S("<radialGradient id=\"hcSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"hcCon\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e9e4dc\"/><stop offset=\"1\" stop-color=\"#cdc5b8\"/></linearGradient>").S("<linearGradient id=\"hcLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8fcf62\"/><stop offset=\"1\" stop-color=\"#4f9a3c\"/></linearGradient>").S("<linearGradient id=\"hcWall\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f6eedf\"/><stop offset=\"1\" stop-color=\"#e9dcc6\"/></linearGradient>").S("<linearGradient id=\"hcDoor\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fdfaf3\"/><stop offset=\"1\" stop-color=\"#e8e0d0\"/></linearGradient>").S("<linearGradient id=\"hcRoof\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9a4e3e\"/><stop offset=\"1\" stop-color=\"#c0664e\"/></linearGradient>").S("<linearGradient id=\"hcGlass\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9d6f2\"/><stop offset=\"0.5\" stop-color=\"#6aa8d8\"/><stop offset=\"1\" stop-color=\"#3f7fb8\"/></linearGradient>").S("<linearGradient id=\"hcAO\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3a2a3a\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#3a2a3a\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"hcBall\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffb070\"/><stop offset=\"0.55\" stop-color=\"#f07a2e\"/><stop offset=\"1\" stop-color=\"#b44a14\"/></radialGradient>").S("<filter id=\"hcGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.85\" numOctaves=\"3\" seed=\"11\"/><feColorMatrix values=\"0 0 0 0 0.35  0 0 0 0 0.32  0 0 0 0 0.3  0 0 0 0.55 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").S("<filter id=\"hcBlur\" x=\"-20%\" y=\"-20%\" width=\"140%\" height=\"140%\"><feGaussianBlur stdDeviation=\"2\"/></filter>").S((Truthy(lo_165) ? "" : JsStrBuf.Begin().S("<clipPath id=\"").V(clipId_185).S("\"><path d=\"M").V(InvokeC(InvokeC(pad_184, "map", ref _mc378[18], spt_168), "join", ref _mc378[19], ((V)("L")))).S("Z\"/></clipPath>").End())).End())), ref _ic357[10]);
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
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[6], _ln[6], puffs_189, ((V)("#ffffff")), ((V)(0.9))), g_415);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], ((V)("M-44 18H52")), ((V)("#d6ecfe")), ((V)(6D)), ((V)("round"))), g_415);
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
Call(hills_190, V.Undef, Add(yF_187, ((V)(6D))), ((V)((ToNum(yF_187) - 22D))), ((V)((ToNum(yF_187) - 12D))), ((V)(14D)), ((V)(37D)), ((V)(23D)), ((V)(53D)), ((V)(11D)), Add(yT_188, ((V)(10D))), Lit(ref _sh[9], _ln[9], ((V)("#8fbf9a")), ((V)(0.75))));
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
Call(hills_190, V.Undef, Add(yT_188, ((V)(8D))), ((V)((ToNum(yT_188) - 18D))), ((V)((ToNum(yT_188) - 6D))), ((V)(18D)), ((V)(29D)), ((V)(19D)), ((V)(41D)), ((V)(9D)), Add(yT_188, ((V)(26D))), Lit(ref _sh[12], _ln[12], ((V)("#5f9e5a"))));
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
Call(q_171, V.Undef, Arr(Arr(ax_520, az_521, ((V)(0D))), Arr(bx_522, bz_523, ((V)(0D))), Arr(bx_522, bz_523, ((V)(1.7))), Arr(ax_520, az_521, ((V)(1.7)))), Lit(ref _sh[29], _ln[29], ((V)("#e9d8bd"))));
m_531 = (Truthy(lo_165) ? (-1D) : Round((Hypot((ToNum(bx_522) - ToNum(ax_520)), (ToNum(bz_523) - ToNum(az_521))) / 0.36)));
g_532 = (Truthy(lo_165) ? V.Null : Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)("#cdb796")), ((V)(1D))), sv_164));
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
Call(ln_172, V.Undef, Arr(Arr(ax_520, az_521, ((V)(1.3))), Arr(bx_522, bz_523, ((V)(1.3)))), Lit(ref _sh[31], _ln[31], ((V)("#cdb796")), ((V)(1.6))));
Call(ln_172, V.Undef, Arr(Arr(ax_520, az_521, ((V)(1.7))), Arr(bx_522, bz_523, ((V)(1.7)))), Lit(ref _sh[32], _ln[32], ((V)("#fff4e0")), ((V)(2D))));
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
InvokeC(Arr(Arr(((V)((-11.5))), ((V)((GZ_50 + 2.2))), ((V)(1.15))), Arr(((V)((-7.8))), ((V)((GZ_50 + 3.4))), ((V)(0.9))), Arr(((V)(7.2)), ((V)((GZ_50 + 2.6))), ((V)(1.2))), Arr(((V)(11.8)), ((V)((GZ_50 + 1.6))), ((V)(0.95)))), "forEach", ref _mc378[33], Fn((V _arrowThis550, int _argc537, V _a539, V _a540, V _a541, V _a542, V[] _rest538) => {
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
MC[] _mc576 = _mc;
Tup p_558 = default;
double k_559 = 0;
p_558 = CallT(P_56, V.Undef, x_545, ((V)(0D)), z_547);
k_559 = (ToNum(p_558.Get(2)) * ToNum(kk_549));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[33], _ln[33], Call(r2_20, V.Undef, ((V)((ToNum(p_558.Get(0)) - (0.12 * k_559))))), Call(r2_20, V.Undef, ((V)((ToNum(p_558.Get(1)) - (2.2 * k_559))))), Call(r2_20, V.Undef, ((V)((0.24 * k_559)))), Call(r2_20, V.Undef, ((V)((2.2 * k_559)))), ((V)("#7a5034"))), sv_164);
InvokeC(Arr(Arr(((V)((-0.7))), ((V)((-2.4))), ((V)(0.75)), ((V)("#4f9a3e"))), Arr(((V)(0.6)), ((V)((-2.5))), ((V)(0.8)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-3.2))), ((V)(0.9)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.7))), ((V)(0.55)), ((V)("#66b456")))), "forEach", ref _mc576[32], Fn((V _arrowThis575, int _argc560, V _a562, V _a563, V _a564, V _a565, V[] _rest561) => {
V a_568 = default;
V b_570 = default;
V r_572 = default;
V c_574 = default;
{ V _t566 = ListOf(_a562);
{ V _t567 = GetIdx(_t566, 0D);
a_568 = _t567; }
{ V _t569 = GetIdx(_t566, 1D);
b_570 = _t569; }
{ V _t571 = GetIdx(_t566, 2D);
r_572 = _t571; }
{ V _t573 = GetIdx(_t566, 3D);
c_574 = _t573; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[34], _ln[34], Call(r2_20, V.Undef, Add(p_558.Get(0), ((V)((ToNum(a_568) * k_559))))), Call(r2_20, V.Undef, Add(p_558.Get(1), ((V)((ToNum(b_570) * k_559))))), Call(r2_20, V.Undef, ((V)((ToNum(r_572) * k_559)))), c_574), sv_164);
}, 1, "", true));
return default;
}, 0, "", true));
}, 1, "", true));
Call(prop_179, V.Undef, ((V)((-1.75))), ((V)(GZ_50)), Fn((V _arrowThis583, int _argc577, V _a579, V _a580, V _a581, V _a582, V[] _rest578) => {
MC[] _mc599 = _mc;
InvokeC(Arr(Arr(((V)(3.5)), ((V)(1D))), Arr(((V)((-7D))), ((V)((-1D))))), "forEach", ref _mc599[34], Fn((V _arrowThis595, int _argc584, V _a586, V _a587, V _a588, V _a589, V[] _rest585) => {
V g_596 = default;
V x_592 = default;
V sd_594 = default;
{ V _t590 = ListOf(_a586);
{ V _t591 = GetIdx(_t590, 0D);
x_592 = _t591; }
{ V _t593 = GetIdx(_t590, 1D);
sd_594 = _t593; }
}
if ((((ToNum(cam_180.Get(0)) - ToNum(x_592)) * ToNum(sd_594)) <= 0.05)) {
return default;
}
Call(q_171, V.Undef, Arr(Arr(x_592, ((V)(GZ_50)), ((V)(0D))), Arr(x_592, ((V)((GZ_50 + 6.4))), ((V)(0D))), Arr(x_592, ((V)((GZ_50 + 6.4))), ((V)(2.75))), Arr(x_592, ((V)((GZ_50 + 3.2))), ((V)(4.1))), Arr(x_592, ((V)(GZ_50)), ((V)(2.75)))), Lit(ref _sh[35], _ln[35], ((V)("#eadcc4"))));
g_596 = (Truthy(lo_165) ? V.Null : Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[36], _ln[36], ((V)("#d6c6aa")), ((V)(0.8)), ((V)(0.9))), sv_164));
if (Truthy(g_596)) {
{
double y_597 = 0;
y_597 = 0.25;
while (true) {
if (!((y_597 < 2.7))) break;
Call(ln_172, V.Undef, Arr(Arr(x_592, ((V)(GZ_50)), ((V)(y_597))), Arr(x_592, ((V)((GZ_50 + 6.4))), ((V)(y_597)))), NewObj(0).V, g_596);
y_597 = (y_597 + 0.24);
}
}
}
Call(q_171, V.Undef, Arr(Arr(x_592, ((V)(GZ_50)), ((V)(0D))), Arr(x_592, ((V)((GZ_50 + 6.4))), ((V)(0D))), Arr(x_592, ((V)((GZ_50 + 6.4))), ((V)(0.16))), Arr(x_592, ((V)(GZ_50)), ((V)(0.16)))), Lit(ref _sh[37], _ln[37], ((V)("#b5ab9e"))));
return default;
}, 1, "", true));
Call(q_171, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(2.75))), Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(2.75)))), Lit(ref _sh[38], _ln[38], ((V)("url(#hcWall)"))));
if (!(Truthy(lo_165))) {
V g_600 = default;
g_600 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[39], _ln[39], ((V)("#dccdb3")), ((V)(0.8)), ((V)(0.9))), sv_164);
{
double y_601 = 0;
y_601 = 0.25;
while (true) {
if (!((y_601 < 2.7))) break;
Call(ln_172, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(y_601))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(y_601)))), NewObj(0).V, g_600);
y_601 = (y_601 + 0.24);
}
}
}
Call(q_171, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0.16))), Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0.16)))), Lit(ref _sh[40], _ln[40], ((V)("#bdb3a6"))));
Call(q_171, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_50 + 3.2))), ((V)(4.1))), Arr(((V)((-7.2))), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[41], _ln[41], ((V)("url(#hcRoof)"))));
if (!(Truthy(lo_165))) {
V g_603 = default;
g_603 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[42], _ln[42], ((V)("#8a4434")), ((V)(0.9)), ((V)(0.55))), sv_164);
{
double f_604 = 0;
f_604 = 0.14;
while (true) {
if (!((f_604 < 1D))) break;
Call(ln_172, V.Undef, Arr(Arr(((V)((-7.1))), ((V)(((GZ_50 - 0.15) + (3.35 * f_604)))), ((V)((2.72 + (1.38 * f_604))))), Arr(((V)(3.6)), ((V)(((GZ_50 - 0.15) + (3.35 * f_604)))), ((V)((2.72 + (1.38 * f_604)))))), NewObj(0).V, g_603);
f_604 = (f_604 + 0.16);
}
}
}
Call(ln_172, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_50 + 3.2))), ((V)(4.1))), Arr(((V)(3.7)), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[43], _ln[43], ((V)("#8a4434")), ((V)(2.2))));
Call(ln_172, V.Undef, Arr(Arr(((V)(3.7)), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)(3.7)), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[44], _ln[44], ((V)("#8a4434")), ((V)(1.6))));
Call(ln_172, V.Undef, Arr(Arr(((V)((-7.2))), ((V)((GZ_50 - 0.15))), ((V)(2.72))), Arr(((V)((-7.2))), ((V)((GZ_50 + 3.2))), ((V)(4.1)))), Lit(ref _sh[45], _ln[45], ((V)("#8a4434")), ((V)(1.6))));
Call(q_171, V.Undef, Arr(Arr(((V)((-7.2))), ((V)(GZ_50)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_50)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_50)), ((V)(2.76))), Arr(((V)((-7.2))), ((V)(GZ_50)), ((V)(2.76)))), Lit(ref _sh[46], _ln[46], ((V)("#e7e2d8"))));
Call(wr_174, V.Undef, ((V)((-7D))), ((V)(2.5)), ((V)(3.5)), ((V)(2.68)), Lit(ref _sh[47], _ln[47], ((V)("#3a2a3a")), ((V)(0.08))));
Call(q_171, V.Undef, Arr(Arr(((V)((-1.9))), ((V)(GZ_50)), ((V)(2.7))), Arr(((V)(1.9)), ((V)(GZ_50)), ((V)(2.7))), Arr(((V)(0D)), ((V)(GZ_50)), ((V)(4.05)))), Lit(ref _sh[48], _ln[48], ((V)("#f6eedf")), ((V)("#dccdb3")), ((V)(1D))));
{
Tup a_606 = default;
Tup b_607 = default;
Tup c_608 = default;
a_606 = CallT(wp_173, V.Undef, ((V)((-2.05))), ((V)(2.62)));
b_607 = CallT(wp_173, V.Undef, ((V)(0D)), ((V)(4.2)));
c_608 = CallT(wp_173, V.Undef, ((V)(2.05)), ((V)(2.62)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_606.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_606.Get(1))).S("L").V(Call(r2_20, V.Undef, b_607.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_607.Get(1))).S("L").V(Call(r2_20, V.Undef, c_608.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_608.Get(1))).End())), ((V)("none")), ((V)("#9a4e3e")), ((V)(4.5)), ((V)("round"))), sv_164);
}
if (!(Truthy(lo_165))) {
Tup v_609 = default;
v_609 = CallT(wp_173, V.Undef, ((V)(0D)), ((V)(3.35)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[50], _ln[50], Call(r2_20, V.Undef, v_609.Get(0)), Call(r2_20, V.Undef, v_609.Get(1)), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(k0_175))))), ((V)("#e4d6bf")), ((V)("#c9b89c")), ((V)(1D))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[51], _ln[51], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(v_609.Get(0)) - (0.16 * ToNum(k0_175))))))).S(" ").V(Call(r2_20, V.Undef, v_609.Get(1))).S("H").V(Call(r2_20, V.Undef, Add(v_609.Get(0), ((V)((0.16 * ToNum(k0_175))))))).S("M").V(Call(r2_20, V.Undef, v_609.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(v_609.Get(1)) - (0.16 * ToNum(k0_175))))))).S("V").V(Call(r2_20, V.Undef, Add(v_609.Get(1), ((V)((0.16 * ToNum(k0_175))))))).End())), ((V)("#c9b89c")), ((V)(1D))), sv_164);
}
Call(wr_174, V.Undef, ((V)(3.18)), ((V)(0.1)), ((V)(3.3)), ((V)(2.7)), Lit(ref _sh[52], _ln[52], ((V)("#e2ddd2")), ((V)("#c9c2b4")), ((V)(0.6))));
Call(wr_174, V.Undef, ((V)((-1.35))), ((V)(0D)), ((V)(1.35)), ((V)(2.22)), Lit(ref _sh[53], _ln[53], ((V)("#e6dccb"))));
Call(wr_174, V.Undef, ((V)((-1.25))), ((V)(0D)), ((V)(1.25)), ((V)(2.12)), Lit(ref _sh[54], _ln[54], ((V)("url(#hcDoor)"))));
{
double r_610 = 0;
r_610 = 0D;
while (true) {
if (!((r_610 < 4D))) break;
double y0_612 = 0;
double y1_613 = 0;
y0_612 = (r_610 * 0.53);
y1_613 = (y0_612 + 0.53);
if (Truthy((lo_165 is var _t614 && !Truthy(_t614) ? _t614 : ((r_610 < 3D) ? V.True : V.False)))) {
goto _cont611;
}
if (!(Truthy(lo_165))) {
Call(ln_172, V.Undef, Arr(Arr(((V)((-1.25))), ((V)(GZ_50)), ((V)(y1_613))), Arr(((V)(1.25)), ((V)(GZ_50)), ((V)(y1_613)))), Lit(ref _sh[55], _ln[55], ((V)("#d3c8b4")), ((V)(1.2))));
}
{
double c_615 = 0;
c_615 = 0D;
while (true) {
if (!((c_615 < 4D))) break;
double x0_617 = 0;
x0_617 = ((-1.18) + (c_615 * 0.6));
if ((r_610 == 3D)) {
Call(wr_174, V.Undef, ((V)((x0_617 + 0.05))), ((V)((y0_612 + 0.14))), ((V)((x0_617 + 0.5))), ((V)((y0_612 + 0.42))), Lit(ref _sh[56], _ln[56], ((V)("url(#hcGlass)")), ((V)("#cfc4b0")), ((V)(1D))));
} else {
Call(wr_174, V.Undef, ((V)((x0_617 + 0.05))), ((V)((y0_612 + 0.1))), ((V)((x0_617 + 0.5))), ((V)((y0_612 + 0.42))), Lit(ref _sh[57], _ln[57], ((V)("none")), ((V)("#d8cdb9")), ((V)(1D))));
}
c_615++;
}
}
_cont611: ;
r_610++;
}
}
if (!(Truthy(lo_165))) {
Call(wr_174, V.Undef, ((V)((-0.16))), ((V)(0.5)), ((V)(0.16)), ((V)(0.55)), Lit(ref _sh[58], _ln[58], ((V)("#9a9488")), ((V)(1D))));
}
Call(wr_174, V.Undef, ((V)((-2.45))), ((V)(0D)), ((V)((-1.75))), ((V)(2.08)), Lit(ref _sh[59], _ln[59], ((V)("#7fa3c4"))));
Call(wr_174, V.Undef, ((V)((-2.4))), ((V)(0D)), ((V)((-1.8))), ((V)(2.03)), Lit(ref _sh[60], _ln[60], ((V)("#8fb2d2"))));
Call(wr_174, V.Undef, ((V)((-2.3))), ((V)(1.3)), ((V)((-1.9))), ((V)(1.9)), Lit(ref _sh[61], _ln[61], ((V)("url(#hcGlass)"))));
{
Tup k_618 = default;
k_618 = CallT(wp_173, V.Undef, ((V)((-1.88))), ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[62], _ln[62], Call(r2_20, V.Undef, k_618.Get(0)), Call(r2_20, V.Undef, k_618.Get(1)), ((V)(1.6)), ((V)("#e6c060"))), sv_164);
}
Call(wr_174, V.Undef, ((V)((-4.9))), ((V)(0.95)), ((V)((-3.5))), ((V)(2.05)), Lit(ref _sh[63], _ln[63], ((V)("#ffffff"))));
Call(wr_174, V.Undef, ((V)((-4.83))), ((V)(1.02)), ((V)((-3.57))), ((V)(1.98)), Lit(ref _sh[64], _ln[64], ((V)("url(#hcGlass)"))));
Call(ln_172, V.Undef, Arr(Arr(((V)((-4.2))), ((V)(GZ_50)), ((V)(1.02))), Arr(((V)((-4.2))), ((V)(GZ_50)), ((V)(1.98)))), Lit(ref _sh[65], _ln[65], ((V)("#ffffff")), ((V)(1.6))));
Call(ln_172, V.Undef, Arr(Arr(((V)((-4.83))), ((V)(GZ_50)), ((V)(1.5))), Arr(((V)((-3.57))), ((V)(GZ_50)), ((V)(1.5)))), Lit(ref _sh[66], _ln[66], ((V)("#ffffff")), ((V)(1.6))));
Call(wr_174, V.Undef, ((V)((-5.25))), ((V)(0.95)), ((V)((-4.95))), ((V)(2.05)), Lit(ref _sh[67], _ln[67], ((V)("#6f8fb0"))));
Call(wr_174, V.Undef, ((V)((-3.45))), ((V)(0.95)), ((V)((-3.15))), ((V)(2.05)), Lit(ref _sh[68], _ln[68], ((V)("#6f8fb0"))));
Call(wr_174, V.Undef, ((V)((-4.95))), ((V)(0.8)), ((V)((-3.45))), ((V)(0.95)), Lit(ref _sh[69], _ln[69], ((V)("#a8764a"))));
if (!(Truthy(lo_165))) {
InvokeC(Arr(Arr(((V)((-4.8))), ((V)("#ff6f91"))), Arr(((V)((-4.55))), ((V)("#ffd84a"))), Arr(((V)((-4.3))), ((V)("#ff9fd0"))), Arr(((V)((-4.05))), ((V)("#ffffff"))), Arr(((V)((-3.8))), ((V)("#ff6f91"))), Arr(((V)((-3.6))), ((V)("#ffd84a")))), "forEach", ref _mc599[35], Fn((V _arrowThis630, int _argc619, V _a621, V _a622, V _a623, V _a624, V[] _rest620) => {
Tup p_631 = default;
V x_627 = default;
V col_629 = default;
{ V _t625 = ListOf(_a621);
{ V _t626 = GetIdx(_t625, 0D);
x_627 = _t626; }
{ V _t628 = GetIdx(_t625, 1D);
col_629 = _t628; }
}
p_631 = CallT(wp_173, V.Undef, x_627, ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[70], _ln[70], Call(r2_20, V.Undef, p_631.Get(0)), Call(r2_20, V.Undef, p_631.Get(1)), ((V)(2.4)), ((V)("#5fa84c"))), sv_164);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[71], _ln[71], Call(r2_20, V.Undef, p_631.Get(0)), Call(r2_20, V.Undef, ((V)((ToNum(p_631.Get(1)) - 1.5)))), ((V)(1.7)), col_629), sv_164);
return default;
}, 1, "", true));
}
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc599[36], Fn((V _arrowThis639, int _argc632, V x_638, V _a635, V _a636, V _a637, V[] _rest633) => {
Tup p_640 = default;
p_640 = CallT(wp_173, V.Undef, x_638, ((V)(1.95)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[72], _ln[72], Call(r2_20, V.Undef, ((V)((ToNum(p_640.Get(0)) - 2.2)))), Call(r2_20, V.Undef, ((V)((ToNum(p_640.Get(1)) - 4D)))), ((V)(4.4)), ((V)(7D)), ((V)(1.4)), ((V)("#3a3a44"))), sv_164);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[73], _ln[73], Call(r2_20, V.Undef, ((V)((ToNum(p_640.Get(0)) - 1.4)))), Call(r2_20, V.Undef, ((V)((ToNum(p_640.Get(1)) - 3D)))), ((V)(2.8)), ((V)(4.6)), ((V)(0.8)), ((V)("#fff2c4"))), sv_164);
return default;
}, 1, "", true));
return default;
}, 0, "", true));
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc378[39], Fn((V _arrowThis648, int _argc641, V x_647, V _a644, V _a645, V _a646, V[] _rest642) => {
return Call(prop_179, V.Undef, x_647, ((V)((GZ_50 - 0.25))), Fn((V _arrowThis655, int _argc649, V _a651, V _a652, V _a653, V _a654, V[] _rest650) => {
MC[] _mc672 = _mc;
Tup p_656 = default;
V k_657 = default;
p_656 = CallT(P_56, V.Undef, x_647, ((V)(0D)), ((V)((GZ_50 - 0.25))));
k_657 = p_656.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[74], _ln[74], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_656.Get(0)) - (0.16 * ToNum(k_657))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_656.Get(1)) - (0.3 * ToNum(k_657))))))).S("L").V(Call(r2_20, V.Undef, Add(p_656.Get(0), ((V)((0.16 * ToNum(k_657))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_656.Get(1)) - (0.3 * ToNum(k_657))))))).S("L").V(Call(r2_20, V.Undef, Add(p_656.Get(0), ((V)((0.12 * ToNum(k_657))))))).S(" ").V(Call(r2_20, V.Undef, p_656.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_656.Get(0)) - (0.12 * ToNum(k_657))))))).S(" ").V(Call(r2_20, V.Undef, p_656.Get(1))).S("Z").End())), ((V)("#c96a44"))), sv_164);
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.42))), ((V)(0.14))), Arr(((V)(0.08)), ((V)((-0.46))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.55))), ((V)(0.13)))), "forEach", ref _mc672[37], Fn((V _arrowThis671, int _argc658, V _a660, V _a661, V _a662, V _a663, V[] _rest659) => {
V a_666 = default;
V b_668 = default;
V r_670 = default;
{ V _t664 = ListOf(_a660);
{ V _t665 = GetIdx(_t664, 0D);
a_666 = _t665; }
{ V _t667 = GetIdx(_t664, 1D);
b_668 = _t667; }
{ V _t669 = GetIdx(_t664, 2D);
r_670 = _t669; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[75], _ln[75], Call(r2_20, V.Undef, Add(p_656.Get(0), ((V)((ToNum(a_666) * ToNum(k_657)))))), Call(r2_20, V.Undef, Add(p_656.Get(1), ((V)((ToNum(b_668) * ToNum(k_657)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_670) * ToNum(k_657))))), ((V)("#58a64a"))), sv_164);
}, 1, "", true));
if (!(Truthy(lo_165))) {
InvokeC(Arr(Arr(((V)((-0.08))), ((V)((-0.5)))), Arr(((V)(0.07)), ((V)((-0.56)))), Arr(((V)(0.02)), ((V)((-0.44))))), "forEach", ref _mc672[38], Fn((V _arrowThis685, int _argc673, V _a675, V i_679, V _a677, V _a678, V[] _rest674) => {
V a_682 = default;
V b_684 = default;
{ V _t680 = ListOf(_a675);
{ V _t681 = GetIdx(_t680, 0D);
a_682 = _t681; }
{ V _t683 = GetIdx(_t680, 1D);
b_684 = _t683; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[76], _ln[76], Call(r2_20, V.Undef, Add(p_656.Get(0), ((V)((ToNum(a_682) * ToNum(k_657)))))), Call(r2_20, V.Undef, Add(p_656.Get(1), ((V)((ToNum(b_684) * ToNum(k_657)))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_657))))), GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_679)), sv_164);
}, 2, "", true));
}
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-4.5))), ((V)((-16D)))), Arr(((V)(4.5)), ((V)(16D)))), "forEach", ref _mc378[41], Fn((V _arrowThis697, int _argc686, V _a688, V _a689, V _a690, V _a691, V[] _rest687) => {
V x0_694 = default;
V x1_696 = default;
{ V _t692 = ListOf(_a688);
{ V _t693 = GetIdx(_t692, 0D);
x0_694 = _t693; }
{ V _t695 = GetIdx(_t692, 1D);
x1_696 = _t695; }
}
{
double x_698 = 0;
x_698 = Min(ToNum(x0_694), ToNum(x1_696));
while (true) {
if (!((x_698 < Max(ToNum(x0_694), ToNum(x1_696))))) break;
double x2_700 = 0;
x2_700 = (x_698 + 0.2);
Call(prop_179, V.Undef, ((V)(x2_700)), ((V)((GZ_50 - 0.35))), Fn((V _arrowThis707, int _argc701, V _a703, V _a704, V _a705, V _a706, V[] _rest702) => {
MC[] _mc726 = _mc;
Tup p_708 = default;
V k_709 = default;
V g_710 = default;
p_708 = CallT(P_56, V.Undef, ((V)(x2_700)), ((V)(0D)), ((V)((GZ_50 - 0.35))));
k_709 = p_708.Get(2);
g_710 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, sv_164);
InvokeC(Arr(Arr(((V)((-0.24))), ((V)((-0.34))), ((V)(0.3))), Arr(((V)(0.04)), ((V)((-0.46))), ((V)(0.34))), Arr(((V)(0.26)), ((V)((-0.32))), ((V)(0.28)))), "forEach", ref _mc726[40], Fn((V _arrowThis725, int _argc711, V _a713, V i_717, V _a715, V _a716, V[] _rest712) => {
V a_720 = default;
V b_722 = default;
V r_724 = default;
{ V _t718 = ListOf(_a713);
{ V _t719 = GetIdx(_t718, 0D);
a_720 = _t719; }
{ V _t721 = GetIdx(_t718, 1D);
b_722 = _t721; }
{ V _t723 = GetIdx(_t718, 2D);
r_724 = _t723; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[77], _ln[77], Call(r2_20, V.Undef, Add(p_708.Get(0), ((V)((ToNum(a_720) * ToNum(k_709)))))), Call(r2_20, V.Undef, Add(p_708.Get(1), ((V)((ToNum(b_722) * ToNum(k_709)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_724) * ToNum(k_709))))), ((V)((SEqN(i_717, 1D) ? "#5aa24c" : "#4c9140")))), g_710);
}, 2, "", true));
if (!(Truthy(lo_165))) {
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[78], _ln[78], Call(r2_20, V.Undef, ((V)((ToNum(p_708.Get(0)) - (0.05 * ToNum(k_709)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_708.Get(1)) - (0.6 * ToNum(k_709)))))), Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_709))))), ((V)("#7cc46a")), ((V)(0.7))), g_710);
}
return default;
}, 0, "", true));
x_698 = (x_698 + 0.42);
}
}
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(5.6)), ((V)(6.5))), Arr(((V)((-5.8))), ((V)(5.6))), Arr(((V)((-12.4))), ((V)(2.2))), Arr(((V)(12.6)), ((V)(0.6))), Arr(((V)((-10.6))), ((V)((-4.4)))), Arr(((V)(11.2)), ((V)((-5.4)))), Arr(((V)((-13.4))), ((V)((-1.4)))), Arr(((V)(13.2)), ((V)(4.6)))), "forEach", ref _mc378[43], Fn((V _arrowThis738, int _argc727, V _a729, V _a730, V _a731, V _a732, V[] _rest728) => {
V tx_735 = default;
V tz_737 = default;
{ V _t733 = ListOf(_a729);
{ V _t734 = GetIdx(_t733, 0D);
tx_735 = _t734; }
{ V _t736 = GetIdx(_t733, 1D);
tz_737 = _t736; }
}
return Call(prop_179, V.Undef, tx_735, tz_737, Fn((V _arrowThis745, int _argc739, V _a741, V _a742, V _a743, V _a744, V[] _rest740) => {
MC[] _mc764 = _mc;
Tup p_746 = default;
V k_747 = default;
p_746 = CallT(P_56, V.Undef, tx_735, ((V)(0D)), tz_737);
k_747 = p_746.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[79], _ln[79], Call(r2_20, V.Undef, ((V)((ToNum(p_746.Get(0)) - (0.4 * ToNum(k_747)))))), Call(r2_20, V.Undef, Add(p_746.Get(1), ((V)((0.05 * ToNum(k_747)))))), Call(r2_20, V.Undef, ((V)((1.1 * ToNum(k_747))))), Call(r2_20, V.Undef, ((V)((0.25 * ToNum(k_747))))), ((V)("#2a4a20")), ((V)(0.25))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[80], _ln[80], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_746.Get(0)) - (0.1 * ToNum(k_747))))))).S(" ").V(Call(r2_20, V.Undef, p_746.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_746.Get(0)) - (0.06 * ToNum(k_747))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_746.Get(1)) - (2D * ToNum(k_747))))))).S("L").V(Call(r2_20, V.Undef, Add(p_746.Get(0), ((V)((0.06 * ToNum(k_747))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_746.Get(1)) - (2D * ToNum(k_747))))))).S("L").V(Call(r2_20, V.Undef, Add(p_746.Get(0), ((V)((0.12 * ToNum(k_747))))))).S(" ").V(Call(r2_20, V.Undef, p_746.Get(1))).S("Z").End())), ((V)("#7a5034"))), sv_164);
InvokeC(Arr(Arr(((V)((-0.6))), ((V)((-2.2))), ((V)(0.62)), ((V)("#4f9a3e"))), Arr(((V)(0.55)), ((V)((-2.3))), ((V)(0.66)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-2.9))), ((V)(0.75)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.3))), ((V)(0.5)), ((V)("#66b456"))), Arr(((V)(0.35)), ((V)((-3.2))), ((V)(0.48)), ((V)("#66b456"))), Arr(((V)(0.1)), ((V)((-2.5))), ((V)(0.6)), ((V)("#5aa84a")))), "forEach", ref _mc764[42], Fn((V _arrowThis763, int _argc748, V _a750, V _a751, V _a752, V _a753, V[] _rest749) => {
V a_756 = default;
V b_758 = default;
V r_760 = default;
V c_762 = default;
{ V _t754 = ListOf(_a750);
{ V _t755 = GetIdx(_t754, 0D);
a_756 = _t755; }
{ V _t757 = GetIdx(_t754, 1D);
b_758 = _t757; }
{ V _t759 = GetIdx(_t754, 2D);
r_760 = _t759; }
{ V _t761 = GetIdx(_t754, 3D);
c_762 = _t761; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[81], _ln[81], Call(r2_20, V.Undef, Add(p_746.Get(0), ((V)((ToNum(a_756) * ToNum(k_747)))))), Call(r2_20, V.Undef, Add(p_746.Get(1), ((V)((ToNum(b_758) * ToNum(k_747)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_760) * ToNum(k_747))))), c_762), sv_164);
}, 1, "", true));
return default;
}, 0, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-5.4))), ((V)(1.6))), Arr(((V)(5.2)), ((V)(1.2))), Arr(((V)((-6.8))), ((V)(3.4))), Arr(((V)(6.4)), ((V)(3.6))), Arr(((V)((-9.5))), ((V)(0.2))), Arr(((V)(9.8)), ((V)((-1.2))))), "forEach", ref _mc378[48], Fn((V _arrowThis777, int _argc765, V _a767, V i_771, V _a769, V _a770, V[] _rest766) => {
V x_774 = default;
V z_776 = default;
{ V _t772 = ListOf(_a767);
{ V _t773 = GetIdx(_t772, 0D);
x_774 = _t773; }
{ V _t775 = GetIdx(_t772, 1D);
z_776 = _t775; }
}
return Call(prop_179, V.Undef, x_774, z_776, Fn((V _arrowThis784, int _argc778, V _a780, V _a781, V _a782, V _a783, V[] _rest779) => {
MC[] _mc794 = _mc;
Tup p_785 = default;
V k_786 = default;
V st_787 = default;
V fl_788 = default;
p_785 = CallT(P_56, V.Undef, x_774, ((V)(0D)), z_776);
k_786 = p_785.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[82], _ln[82], Call(r2_20, V.Undef, p_785.Get(0)), Call(r2_20, V.Undef, p_785.Get(1)), Call(r2_20, V.Undef, ((V)((0.7 * ToNum(k_786))))), Call(r2_20, V.Undef, ((V)((0.16 * ToNum(k_786))))), ((V)("#8a5a34")), ((V)(0.85))), sv_164);
st_787 = Arr();
fl_788 = NewObj(0).V;
{
double j_789 = 0;
j_789 = 0D;
while (true) {
if (!((j_789 < 7D))) break;
double a_791 = 0;
V c_792 = default;
double h_793 = 0;
a_791 = ((-0.55) + (j_789 * 0.18));
c_792 = GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#ff9fd0"))), (ToNum(Add(i_771, ((V)(j_789)))) % 4D));
h_793 = ((System.Math.Abs(FdLibm.Sin((j_789 * 1.7))) * 0.1) * ToNum(k_786));
PushC(st_787, ref _mc794[44], Call(circ_177, V.Undef, Add(p_785.Get(0), ((V)((a_791 * ToNum(k_786))))), ((V)(((ToNum(p_785.Get(1)) - (0.12 * ToNum(k_786))) - h_793))), ((V)((0.07 * ToNum(k_786))))));
PushC(SetK(fl_788, c_792, (GetK(fl_788, c_792) is var _t795 && Truthy(_t795) ? _t795 : Arr())), ref _mc794[45], Call(circ_177, V.Undef, Add(p_785.Get(0), ((V)((a_791 * ToNum(k_786))))), ((V)(((ToNum(p_785.Get(1)) - (0.2 * ToNum(k_786))) - h_793))), ((V)((0.055 * ToNum(k_786))))));
j_789++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], InvokeC(st_787, "join", ref _mc794[46], ((V)(""))), ((V)("#58a64a"))), sv_164);
{
foreach (V _k796 in ForInKeys(fl_788)) {
V c_797 = default;
c_797 = _k796;
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[84], _ln[84], InvokeC(GetK(fl_788, c_797), "join", ref _mc794[47], ((V)(""))), c_797), sv_164);
}
}
return default;
}, 0, "", true));
}, 2, "", true));
Call(prop_179, V.Undef, ((V)(4.9)), ((V)(4.6)), Fn((V _arrowThis804, int _argc798, V _a800, V _a801, V _a802, V _a803, V[] _rest799) => {
Tup p_805 = default;
V k_806 = default;
V b_807 = default;
p_805 = CallT(P_56, V.Undef, ((V)(4.9)), ((V)(0D)), ((V)(4.6)));
k_806 = p_805.Get(2);
b_807 = Fn((V _arrowThis816, int _argc808, V dx_814, V dy_815, V _a812, V _a813, V[] _rest809) => {
V cx_817 = default;
V cy_818 = default;
double r_819 = 0;
cx_817 = Add(p_805.Get(0), ((V)((ToNum(dx_814) * ToNum(k_806)))));
cy_818 = Add(p_805.Get(1), ((V)((ToNum(dy_815) * ToNum(k_806)))));
r_819 = (0.12 * ToNum(k_806));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[85], _ln[85], Call(r2_20, V.Undef, cx_817), Call(r2_20, V.Undef, cy_818), Call(r2_20, V.Undef, ((V)(r_819))), ((V)("url(#hcBall)"))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(cx_817) - r_819))))).S(" ").V(Call(r2_20, V.Undef, cy_818)).S("H").V(Call(r2_20, V.Undef, Add(cx_817, ((V)(r_819))))).S("M").V(Call(r2_20, V.Undef, cx_817)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(cy_818) - r_819))))).S("V").V(Call(r2_20, V.Undef, Add(cy_818, ((V)(r_819))))).End())), ((V)("none")), ((V)("#7a3410")), ((V)(0.7)), ((V)(0.8))), sv_164);
return default;
}, 2, "", true);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[87], _ln[87], Call(r2_20, V.Undef, ((V)((ToNum(p_805.Get(0)) - (0.1 * ToNum(k_806)))))), Call(r2_20, V.Undef, p_805.Get(1)), Call(r2_20, V.Undef, ((V)((0.4 * ToNum(k_806))))), Call(r2_20, V.Undef, ((V)((0.07 * ToNum(k_806))))), ((V)("#2a4a20")), ((V)(0.25))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[88], _ln[88], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_805.Get(0)) - (0.3 * ToNum(k_806))))))).S(" ").V(Call(r2_20, V.Undef, p_805.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_805.Get(1)) - (0.55 * ToNum(k_806))))))).S("M").V(Call(r2_20, V.Undef, Add(p_805.Get(0), ((V)((0.3 * ToNum(k_806))))))).S(" ").V(Call(r2_20, V.Undef, p_805.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_805.Get(1)) - (0.55 * ToNum(k_806))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_805.Get(0)) - (0.32 * ToNum(k_806))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_805.Get(1)) - (0.3 * ToNum(k_806))))))).S("H").V(Call(r2_20, V.Undef, Add(p_805.Get(0), ((V)((0.32 * ToNum(k_806))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_805.Get(0)) - (0.32 * ToNum(k_806))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_805.Get(1)) - (0.55 * ToNum(k_806))))))).S("H").V(Call(r2_20, V.Undef, Add(p_805.Get(0), ((V)((0.32 * ToNum(k_806))))))).End())), ((V)("#4a4a56")), ((V)(1.4)), ((V)("round"))), sv_164);
Call(b_807, V.Undef, ((V)((-0.14))), ((V)((-0.43))));
Call(b_807, V.Undef, ((V)(0.14)), ((V)((-0.43))));
Call(b_807, V.Undef, ((V)(0.02)), ((V)((-0.15))));
return default;
}, 0, "", true));
Call(prop_179, V.Undef, ((V)((-5D))), ((V)(5.2)), Fn((V _arrowThis826, int _argc820, V _a822, V _a823, V _a824, V _a825, V[] _rest821) => {
Tup p_827 = default;
V k_828 = default;
p_827 = CallT(P_56, V.Undef, ((V)((-5D))), ((V)(0D)), ((V)(5.2)));
k_828 = p_827.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[89], _ln[89], Call(r2_20, V.Undef, p_827.Get(0)), Call(r2_20, V.Undef, p_827.Get(1)), Call(r2_20, V.Undef, ((V)((0.3 * ToNum(k_828))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_828))))), ((V)("#2a4a20")), ((V)(0.22))), sv_164);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_827.Get(0)) - (0.28 * ToNum(k_828))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_827.Get(1)) - (0.02 * ToNum(k_828))))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(p_827.Get(0)) - (0.1 * ToNum(k_828))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_827.Get(1)) - (0.1 * ToNum(k_828))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_827.Get(0), ((V)((0.02 * ToNum(k_828))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_827.Get(1)) - (0.04 * ToNum(k_828))))))).S("L").V(Call(r2_20, V.Undef, Add(p_827.Get(0), ((V)((0.06 * ToNum(k_828))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_827.Get(1), ((V)((0.02 * ToNum(k_828))))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_827.Get(0)) - (0.3 * ToNum(k_828))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_827.Get(1), ((V)((0.04 * ToNum(k_828))))))).S("Z").End())), ((V)("#ff8fb8")), ((V)("#e0608e")), ((V)(0.8))), sv_164);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[91], _ln[91], Call(r2_20, V.Undef, Add(p_827.Get(0), ((V)((0.1 * ToNum(k_828)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_827.Get(1)) - (0.24 * ToNum(k_828)))))), Call(r2_20, V.Undef, ((V)((0.08 * ToNum(k_828))))), Call(r2_20, V.Undef, ((V)((0.24 * ToNum(k_828))))), ((V)(1.2)), ((V)("#5cc2ff")), ((V)("#2f86c8")), ((V)(0.7))), sv_164);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[92], _ln[92], Call(r2_20, V.Undef, Add(p_827.Get(0), ((V)((0.11 * ToNum(k_828)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_827.Get(1)) - (0.29 * ToNum(k_828)))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_828))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_828))))), ((V)(0.8)), ((V)("#f0f4f8"))), sv_164);
return default;
}, 0, "", true));
InvokeC(InvokeC(props_178, "sort", ref _mc378[49], Fn((V _arrowThis845, int _argc837, V a_843, V b_844, V _a841, V _a842, V[] _rest838) => {
return ((V)((ToNum(GetI(b_844, 0)) - ToNum(GetI(a_843, 0)))));
}, 2, "", true)), "forEach", ref _mc378[50], Fn((V _arrowThis836, int _argc829, V p_835, V _a832, V _a833, V _a834, V[] _rest830) => {
return InvokeK(p_835, ((V)(1D)));
}, 1, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[93], _ln[93], ((V)((-XM_182))), ((V)((-20D))), Add(W_39, ((V)((2D * XM_182)))), Add(H_40, ((V)(40D))), ((V)("url(#hcSun)")), ((V)(0.25)), ((V)("translate(-180 -300) scale(2.2)"))), sv_164);
return default;
}, 2, "drawCourt", false);
drawHoop_91 = Fn((V _self846, int _argc847, V t_853, V _a850, V _a851, V _a852, V[] _rest848) => {
MC[] _mc888 = _mc;
IC[] _ic878 = _ic;
V moving_854 = default;
V swaying_855 = default;
V sun_856 = default;
V gq_857 = default;
Tup pb_858 = default;
Tup pt_859 = default;
double pw_860 = 0;
Tup pd_861 = default;
Tup a1_862 = default;
Tup a2_863 = default;
Tup a3_864 = default;
Tup a4_865 = default;
V bp_866 = default;
V bq_867 = default;
V box_868 = default;
Tup br_869 = default;
Tup c_870 = default;
V arc_871 = default;
double sw_872 = 0;
JsStrBuf nd_873 = null;
V ring_874 = default;
V r0_875 = default;
V r1_876 = default;
V r2b_877 = default;
if (_self846.IsNullish) _self846 = GlobalV;
moving_854 = ((System.Math.Abs((ToNum(hx_87) - ToNum((lastHx_90.IsNullish ? ((V)(1000000000D)) : lastHx_90)))) > 0.0001) ? V.True : V.False);
swaying_855 = (((ToNum(t_853) - ToNum(netAt_89)) < 1600D) ? V.True : V.False);
if (((!(Truthy(moving_854)) && !(Truthy(swaying_855))) && !lastHx_90.IsNullish)) {
return default;
}
lastHx_90 = hx_87;
SetC(backG_82, "innerHTML", ((V)("")), ref _ic878[12]);
SetC(frontG_85, "innerHTML", ((V)("")), ref _ic878[13]);
InvokeC(InvokeC(shG_80, "querySelectorAll", ref _mc888[52], ((V)(".hs"))), "forEach", ref _mc888[53], Fn((V _arrowThis886, int _argc879, V e_885, V _a882, V _a883, V _a884, V[] _rest880) => {
MC[] _mc887 = _mc;
return InvokeC(e_885, "remove", ref _mc887[51]);
}, 1, "", true));
sun_856 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[94], _ln[94], ((V)("hs")), ((V)(0.2))), shG_80);
InvokeC(shG_80, "insertBefore", ref _mc888[54], sun_856, GetC(shG_80, "firstChild", ref _ic878[14]));
gq_857 = Fn((V _arrowThis896, int _argc889, V pts_895, V _a892, V _a893, V _a894, V[] _rest890) => {
MC[] _mc910 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_895, "map", ref _mc910[55], Fn((V _arrowThis908, int _argc897, V _a899, V _a900, V _a901, V _a902, V[] _rest898) => {
Tup s_909 = default;
V x_905 = default;
V z_907 = default;
{ V _t903 = ListOf(_a899);
{ V _t904 = GetIdx(_t903, 0D);
x_905 = _t904; }
{ V _t906 = GetIdx(_t903, 1D);
z_907 = _t906; }
}
s_909 = CallT(P_56, V.Undef, x_905, ((V)(0D)), z_907);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_909.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_909.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc910[56], ((V)("L")))).S("Z").End())), ((V)("#2a2034"))), sun_856);
}, 1, "", true);
Call(gq_857, V.Undef, Arr(Arr(((V)((ToNum(hx_87) - 0.06))), ((V)(PZ_49))), Arr(Add(hx_87, ((V)(0.06))), ((V)(PZ_49))), Arr(Add(hx_87, ((V)(1.05))), ((V)((PZ_49 - 3.2)))), Arr(Add(hx_87, ((V)(0.93))), ((V)((PZ_49 - 3.2))))));
Call(gq_857, V.Undef, Arr(Arr(Add(hx_87, ((V)(0.95))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_87, ((V)(2.55))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_87, ((V)(2.75))), ((V)((PZ_49 - 4.05)))), Arr(Add(hx_87, ((V)(1.15))), ((V)((PZ_49 - 4.05))))));
pb_858 = CallT(P_56, V.Undef, hx_87, ((V)(0D)), ((V)(PZ_49)));
pt_859 = CallT(P_56, V.Undef, hx_87, ((V)(3.6)), ((V)(PZ_49)));
pw_860 = (0.11 * ToNum(pb_858.Get(2)));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[96], _ln[96], Call(r2_20, V.Undef, pb_858.Get(0)), Call(r2_20, V.Undef, pb_858.Get(1)), Call(r2_20, V.Undef, ((V)((0.55 * ToNum(pb_858.Get(2)))))), Call(r2_20, V.Undef, ((V)((0.1 * ToNum(pb_858.Get(2)))))), ((V)("#2a2034")), ((V)(0.28))), backG_82);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_858.Get(0)) - (0.42 * ToNum(pb_858.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_858.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_858.Get(0)) - (0.36 * ToNum(pb_858.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_858.Get(1)) - (0.22 * ToNum(pb_858.Get(2)))))))).S("H").V(Call(r2_20, V.Undef, Add(pb_858.Get(0), ((V)((0.36 * ToNum(pb_858.Get(2)))))))).S("L").V(Call(r2_20, V.Undef, Add(pb_858.Get(0), ((V)((0.42 * ToNum(pb_858.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_858.Get(1))).S("Z").End())), ((V)(GOLD_ ? "#b8862a" : "#3a3a46"))), backG_82);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[98], _ln[98], Call(r2_20, V.Undef, ((V)((ToNum(pb_858.Get(0)) - (pw_860 / 2D))))), Call(r2_20, V.Undef, pt_859.Get(1)), Call(r2_20, V.Undef, ((V)(pw_860))), Call(r2_20, V.Undef, ((V)((ToNum(pb_858.Get(1)) - ToNum(pt_859.Get(1)))))), ((V)("url(#hcPole)"))), backG_82);
pd_861 = CallT(P_56, V.Undef, hx_87, ((V)(1.5)), ((V)(PZ_49)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[99], _ln[99], Call(r2_20, V.Undef, ((V)((ToNum(pb_858.Get(0)) - (pw_860 * 0.9))))), Call(r2_20, V.Undef, pd_861.Get(1)), Call(r2_20, V.Undef, ((V)((pw_860 * 1.8)))), Call(r2_20, V.Undef, ((V)(((ToNum(pb_858.Get(1)) - (0.22 * ToNum(pb_858.Get(2)))) - ToNum(pd_861.Get(1)))))), ((V)(3D)), ((V)("url(#hcPad)"))), backG_82);
a1_862 = CallT(P_56, V.Undef, hx_87, ((V)(3.5)), ((V)(PZ_49)));
a2_863 = CallT(P_56, V.Undef, hx_87, ((V)(3.42)), ((V)((BZ_48 + 0.05))));
a3_864 = CallT(P_56, V.Undef, hx_87, ((V)(3.1)), ((V)(PZ_49)));
a4_865 = CallT(P_56, V.Undef, hx_87, ((V)(3D)), ((V)((BZ_48 + 0.05))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[100], _ln[100], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a1_862.Get(0))).S(" ").V(Call(r2_20, V.Undef, a1_862.Get(1))).S("L").V(Call(r2_20, V.Undef, a2_863.Get(0))).S(" ").V(Call(r2_20, V.Undef, a2_863.Get(1))).S("M").V(Call(r2_20, V.Undef, a3_864.Get(0))).S(" ").V(Call(r2_20, V.Undef, a3_864.Get(1))).S("L").V(Call(r2_20, V.Undef, a4_865.Get(0))).S(" ").V(Call(r2_20, V.Undef, a4_865.Get(1))).End())), ((V)(GOLD_ ? "#b8862a" : "#3a3a46")), ((V)(4D)), ((V)("round"))), backG_82);
bp_866 = Fn((V _arrowThis919, int _argc911, V u_917, V v_918, V _a915, V _a916, V[] _rest912) => {
return Call(P_56, V.Undef, ((V)(((ToNum(hx_87) - 0.9) + (1.8 * ToNum(u_917))))), ((V)((3.85 - (1.07 * ToNum(v_918))))), ((V)(BZ_48)));
}, 2, "", true);
bq_867 = Fn((V _arrowThis930, int _argc920, V pts_926, V a_927, V dx_928, V dy_929, V[] _rest921) => {
MC[] _mc947 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[101], _ln[101], ((V)(JsStrBuf.Begin().V(InvokeC(InvokeC(pts_926, "map", ref _mc947[57], Fn((V _arrowThis943, int _argc931, V _a933, V i_937, V _a935, V _a936, V[] _rest932) => {
Tup p_944 = default;
V u_940 = default;
V v_942 = default;
{ V _t938 = ListOf(_a933);
{ V _t939 = GetIdx(_t938, 0D);
u_940 = _t939; }
{ V _t941 = GetIdx(_t938, 1D);
v_942 = _t941; }
}
p_944 = CallT(bp_866, V.Undef, u_940, v_942);
return ((V)(JsStrBuf.Begin().S((Truthy(i_937) ? "L" : "M")).V(Call(r2_20, V.Undef, Add(p_944.Get(0), (dx_928 is var _t945 && Truthy(_t945) ? _t945 : ((V)(0D)))))).S(" ").V(Call(r2_20, V.Undef, Add(p_944.Get(1), (dy_929 is var _t946 && Truthy(_t946) ? _t946 : ((V)(0D)))))).End()));
return default;
}, 2, "", true)), "join", ref _mc947[58], ((V)("")))).S("Z").End()))), a_927), backG_82);
}, 4, "", true);
box_868 = Fn((V _arrowThis958, int _argc948, V u0_954, V v0_955, V u1_956, V v1_957, V[] _rest949) => {
return Arr(Arr(u0_954, v0_955), Arr(u1_956, v0_955), Arr(u1_956, v1_957), Arr(u0_954, v1_957));
}, 4, "", true);
Call(bq_867, V.Undef, Call(box_868, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[102], _ln[102], ((V)("#2a2034")), ((V)(0.25))), ((V)(2D)), ((V)(3D)));
Call(bq_867, V.Undef, Call(box_868, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[103], _ln[103], ((V)("url(#hcBoard)")), ((V)("#f4f6fa")), ((V)(4D)), ((V)("round"))));
Call(bq_867, V.Undef, Call(box_868, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[104], _ln[104], ((V)("none")), ((V)("#9aa4b4")), ((V)(1D))));
Call(bq_867, V.Undef, Arr(Arr(((V)(0.12)), ((V)(0.03))), Arr(((V)(0.3)), ((V)(0.03))), Arr(((V)(0.12)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.97))), Arr(((V)(0.02)), ((V)(0.4)))), Lit(ref _sh[105], _ln[105], ((V)("#ffffff")), ((V)(0.6))));
Call(bq_867, V.Undef, Call(box_868, V.Undef, ((V)((1D / 3D))), ((V)(0.327)), ((V)((2D / 3D))), ((V)(0.72))), Lit(ref _sh[106], _ln[106], ((V)("none")), ((V)(GOLD_ ? "#d4a52e" : "#e8483c")), ((V)(2.4))));
Call(bq_867, V.Undef, Call(box_868, V.Undef, ((V)(0D)), ((V)(0.965)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[107], _ln[107], ((V)(GOLD_ ? "#d4a52e" : "#e8483c"))));
br_869 = CallT(P_56, V.Undef, hx_87, ((V)((RY_46 - 0.02))), ((V)((BZ_48 - 0.01))));
c_870 = CallT(P_56, V.Undef, hx_87, ((V)(RY_46)), ((V)(RZ_47)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(br_869.Get(0)) - 3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_869.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(br_869.Get(0), ((V)(3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_869.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(c_870.Get(0), ((V)(2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_870.Get(1)) - 1D) - ((RR_44 * ToNum(c_870.Get(2))) * 0.3)))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(c_870.Get(0)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_870.Get(1)) - 1D) - ((RR_44 * ToNum(c_870.Get(2))) * 0.3)))))).S("Z").End())), ((V)(GOLD_ ? "#c9962a" : "#c8501e"))), backG_82);
arc_871 = Fn((V _arrowThis970, int _argc959, V a0_965, V a1_966, V w_967, V col_968, V[] _rest960) => {
JsStrBuf d_971 = null;
V g_969 = default;
g_969 = (_argc959 > 4 ? _rest960[0] : V.Undef);
d_971 = JsStrBuf.Local("");
{
double i_972 = 0;
i_972 = 0D;
while (true) {
if (!((i_972 <= 16D))) break;
V a_974 = default;
Tup s_975 = default;
a_974 = Add(a0_965, ((V)((((ToNum(a1_966) - ToNum(a0_965)) * i_972) / 16D))));
s_975 = CallT(P_56, V.Undef, Add(hx_87, ((V)((FdLibm.Cos(ToNum(a_974)) * RR_44)))), ((V)(RY_46)), ((V)((RZ_47 + (FdLibm.Sin(ToNum(a_974)) * RR_44)))));
d_971.S((NumTruthy(i_972) ? "L" : "M")).V(Call(r2_20, V.Undef, s_975.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_975.Get(1)));
i_972++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[109], _ln[109], ((V)(d_971.Str)), ((V)("none")), col_968, w_967, ((V)("round"))), g_969);
return default;
}, 5, "", true);
Call(arc_871, V.Undef, GetC(V_53, "a", ref _ic878[15]), Add(GetC(V_53, "a", ref _ic878[16]), ((V)(System.Math.PI))), ((V)(2.6)), ((V)(GOLD_ ? "#c9962a" : "#c8501e")), backG_82);
sw_872 = ((netSw_88 * FdLibm.Sin(((ToNum(t_853) - ToNum(netAt_89)) / 70D))) * FdLibm.Exp(((-(ToNum(t_853) - ToNum(netAt_89))) / 500D)));
nd_873 = JsStrBuf.Local("");
ring_874 = Fn((V _arrowThis985, int _argc976, V yy_982, V rr_983, V k_984, V _a981, V[] _rest977) => {
MC[] _mc997 = _mc;
IC[] _ic996 = _ic;
return InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic996[17]), V.Undef, ((V)(12D)))).V, "map", ref _mc997[59], Fn((V _arrowThis994, int _argc986, V __992, V i_993, V _a990, V _a991, V[] _rest987) => {
double a_995 = 0;
a_995 = (((ToNum(i_993) / 12D) * System.Math.PI) * 2D);
return Call(P_56, V.Undef, Add(Add(hx_87, ((V)((FdLibm.Cos(a_995) * ToNum(rr_983))))), ((V)(((sw_872 * 0.05) * ToNum(k_984))))), yy_982, ((V)((RZ_47 + (FdLibm.Sin(a_995) * ToNum(rr_983))))));
return default;
}, 2, "", true));
}, 3, "", true);
r0_875 = Call(ring_874, V.Undef, ((V)(RY_46)), ((V)(RR_44)), ((V)(0D)));
r1_876 = Call(ring_874, V.Undef, ((V)((RY_46 - 0.22))), ((V)((RR_44 * 0.82))), ((V)(1D)));
r2b_877 = Call(ring_874, V.Undef, ((V)((RY_46 - 0.42))), ((V)((RR_44 * 0.6))), ((V)(2D)));
{
double i_998 = 0;
i_998 = 0D;
while (true) {
if (!((i_998 < 12D))) break;
double j_1000 = 0;
j_1000 = ((i_998 + 1D) % 12D);
nd_873.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_875, i_998), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_875, i_998), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_876, j_1000), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_876, j_1000), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_877, i_998), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_877, i_998), 1)));
nd_873.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_875, j_1000), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_875, j_1000), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_876, i_998), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_876, i_998), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_877, j_1000), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_877, j_1000), 1)));
i_998++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[110], _ln[110], ((V)(nd_873.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.95))), frontG_85);
Call(arc_871, V.Undef, Add(GetC(V_53, "a", ref _ic878[18]), ((V)(System.Math.PI))), Add(GetC(V_53, "a", ref _ic878[19]), ((V)((System.Math.PI * 2D)))), ((V)(3D)), ((V)(GOLD_ ? "#f2c24e" : "#f07a2e")), frontG_85);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[111], _ln[111], Call(r2_20, V.Undef, c_870.Get(0)), Call(r2_20, V.Undef, c_870.Get(1)), Call(r2_20, V.Undef, ((V)((RR_44 * ToNum(c_870.Get(2)))))), Call(r2_20, V.Undef, ((V)(((RR_44 * ToNum(c_870.Get(2))) * 0.3)))), ((V)("none")), ((V)("#ffb070")), ((V)(0.8)), ((V)(0.6))), frontG_85);
return default;
}, 1, "drawHoop", false);
stepB_92 = Fn((V _self1001, int _argc1002, V b_1008, V dt_1009, V h_1010, V t_1011, V[] _rest1003) => {
MC[] _mc1031 = _mc;
IC[] _ic1025 = _ic;
V py_1013 = default;
double ins0_1014 = 0;
double rx_1015 = 0;
double rz_1016 = 0;
V d_1017 = default;
V qx_1018 = default;
double qz_1019 = 0;
double ex_1020 = 0;
double ey_1021 = 0;
double ez_1022 = 0;
double dist_1023 = 0;
double din_1024 = 0;
V @out_1012 = default;
if (_self1001.IsNullish) _self1001 = GlobalV;
@out_1012 = (_argc1002 > 4 ? _rest1003[0] : V.Undef);
py_1013 = GetC(b_1008, "y", ref _ic1025[20]);
ins0_1014 = Hypot((ToNum(GetC(b_1008, "x", ref _ic1025[21])) - ToNum(h_1010)), (ToNum(GetC(b_1008, "z", ref _ic1025[22])) - RZ_47));
OpSetC(b_1008, "vy", 1, ((V)((G_42 * ToNum(dt_1009)))), ref _ic1025[23]);
OpSetC(b_1008, "x", 0, ((V)((ToNum(GetC(b_1008, "vx", ref _ic1025[24])) * ToNum(dt_1009)))), ref _ic1025[25]);
OpSetC(b_1008, "y", 0, ((V)((ToNum(GetC(b_1008, "vy", ref _ic1025[26])) * ToNum(dt_1009)))), ref _ic1025[27]);
OpSetC(b_1008, "z", 0, ((V)((ToNum(GetC(b_1008, "vz", ref _ic1025[28])) * ToNum(dt_1009)))), ref _ic1025[29]);
rx_1015 = (ToNum(GetC(b_1008, "x", ref _ic1025[30])) - ToNum(h_1010));
rz_1016 = (ToNum(GetC(b_1008, "z", ref _ic1025[31])) - RZ_47);
d_1017 = (((V)(Hypot(rx_1015, rz_1016))) is var _t1026 && Truthy(_t1026) ? _t1026 : ((V)(0.000001)));
qx_1018 = Add(h_1010, ((V)(((RR_44 * rx_1015) / ToNum(d_1017)))));
qz_1019 = (RZ_47 + ((RR_44 * rz_1016) / ToNum(d_1017)));
ex_1020 = (ToNum(GetC(b_1008, "x", ref _ic1025[32])) - ToNum(qx_1018));
ey_1021 = (ToNum(GetC(b_1008, "y", ref _ic1025[33])) - RY_46);
ez_1022 = (ToNum(GetC(b_1008, "z", ref _ic1025[34])) - qz_1019);
dist_1023 = Hypot(ex_1020, ey_1021, ez_1022);
if ((dist_1023 < (BR_43 + RT_45))) {
double nx_1027 = 0;
double ny_1028 = 0;
double nz_1029 = 0;
double vn_1030 = 0;
nx_1027 = (ex_1020 / dist_1023);
ny_1028 = (ey_1021 / dist_1023);
nz_1029 = (ez_1022 / dist_1023);
vn_1030 = (((ToNum(GetC(b_1008, "vx", ref _ic1025[35])) * nx_1027) + (ToNum(GetC(b_1008, "vy", ref _ic1025[36])) * ny_1028)) + (ToNum(GetC(b_1008, "vz", ref _ic1025[37])) * nz_1029));
if ((vn_1030 < 0D)) {
OpSetC(b_1008, "vx", 1, ((V)(((1.55 * vn_1030) * nx_1027))), ref _ic1025[38]);
OpSetC(b_1008, "vy", 1, ((V)(((1.55 * vn_1030) * ny_1028))), ref _ic1025[39]);
OpSetC(b_1008, "vz", 1, ((V)(((1.55 * vn_1030) * nz_1029))), ref _ic1025[40]);
OpSetC(b_1008, "vx", 2, ((V)(0.92)), ref _ic1025[41]);
OpSetC(b_1008, "vz", 2, ((V)(0.92)), ref _ic1025[42]);
IncM(b_1008, "rim", 1D, false);
PushC(GetC(@out_1012, "ev", ref _ic1025[43]), ref _mc1031[60], Arr(t_1011, ((V)("rim"))));
}
SetC(b_1008, "x", Add(qx_1018, ((V)((nx_1027 * (BR_43 + RT_45))))), ref _ic1025[44]);
SetC(b_1008, "y", ((V)((RY_46 + (ny_1028 * (BR_43 + RT_45))))), ref _ic1025[45]);
SetC(b_1008, "z", ((V)((qz_1019 + (nz_1029 * (BR_43 + RT_45))))), ref _ic1025[46]);
}
if ((((((GtN(GetC(b_1008, "vz", ref _ic1025[47]), 0D) && GtN(Add(GetC(b_1008, "z", ref _ic1025[48]), ((V)(BR_43))), BZ_48)) && LtN(GetC(b_1008, "z", ref _ic1025[49]), (BZ_48 + 0.08))) && (System.Math.Abs((ToNum(GetC(b_1008, "x", ref _ic1025[50])) - ToNum(h_1010))) < (0.9 + (BR_43 * 0.5)))) && GtN(GetC(b_1008, "y", ref _ic1025[51]), (2.78 - (BR_43 * 0.5)))) && LtN(GetC(b_1008, "y", ref _ic1025[52]), (3.85 + (BR_43 * 0.5))))) {
SetC(b_1008, "vz", ((V)(((-ToNum(GetC(b_1008, "vz", ref _ic1025[53]))) * 0.6))), ref _ic1025[54]);
OpSetC(b_1008, "vx", 2, ((V)(0.9)), ref _ic1025[55]);
SetC(b_1008, "z", ((V)((BZ_48 - BR_43))), ref _ic1025[56]);
IncM(b_1008, "board", 1D, false);
PushC(GetC(@out_1012, "ev", ref _ic1025[57]), ref _mc1031[61], Arr(t_1011, ((V)("board"))));
}
din_1024 = Hypot((ToNum(GetC(b_1008, "x", ref _ic1025[58])) - ToNum(h_1010)), (ToNum(GetC(b_1008, "z", ref _ic1025[59])) - RZ_47));
if ((((LtN(GetC(b_1008, "y", ref _ic1025[60]), RY_46) && GtN(GetC(b_1008, "y", ref _ic1025[61]), (RY_46 - 0.45))) && (ins0_1014 < RR_44)) && GeN(py_1013, (RY_46 - 0.45)))) {
if ((din_1024 > ((RR_44 * 0.78) - (BR_43 * 0.4)))) {
double k_1032 = 0;
k_1032 = (((RR_44 * 0.78) - (BR_43 * 0.4)) / din_1024);
SetC(b_1008, "x", Add(h_1010, ((V)(((ToNum(GetC(b_1008, "x", ref _ic1025[62])) - ToNum(h_1010)) * k_1032)))), ref _ic1025[63]);
SetC(b_1008, "z", ((V)((RZ_47 + ((ToNum(GetC(b_1008, "z", ref _ic1025[64])) - RZ_47) * k_1032)))), ref _ic1025[65]);
}
OpSetC(b_1008, "vx", 2, ((V)(0.9)), ref _ic1025[66]);
OpSetC(b_1008, "vz", 2, ((V)(0.9)), ref _ic1025[67]);
OpSetC(b_1008, "vy", 2, ((V)(0.97)), ref _ic1025[68]);
}
if (((((!(Truthy(GetC(b_1008, "scored", ref _ic1025[69]))) && GeN(py_1013, RY_46)) && LtN(GetC(b_1008, "y", ref _ic1025[70]), RY_46)) && LtN(GetC(b_1008, "vy", ref _ic1025[71]), 0D)) && (Hypot((ToNum(GetC(b_1008, "x", ref _ic1025[72])) - ToNum(h_1010)), (ToNum(GetC(b_1008, "z", ref _ic1025[73])) - RZ_47)) < (RR_44 - 0.02)))) {
SetC(b_1008, "scored", ((V)(1D)), ref _ic1025[74]);
SetC(@out_1012, "scored", ((V)(1D)), ref _ic1025[75]);
SetC(@out_1012, "swish", ((V)(((!(Truthy(GetC(b_1008, "rim", ref _ic1025[76]))) && !(Truthy(GetC(b_1008, "board", ref _ic1025[77])))) ? 1D : 0D))), ref _ic1025[78]);
SetC(@out_1012, "tScore", t_1011, ref _ic1025[79]);
PushC(GetC(@out_1012, "ev", ref _ic1025[80]), ref _mc1031[62], Arr(t_1011, ((V)("basket"))));
}
if (LtN(GetC(b_1008, "y", ref _ic1025[81]), BR_43)) {
SetC(b_1008, "y", ((V)(BR_43)), ref _ic1025[82]);
if ((System.Math.Abs(ToNum(GetC(b_1008, "vy", ref _ic1025[83]))) > 1.2)) {
IncM(b_1008, "bounces", 1D, false);
PushC(GetC(@out_1012, "ev", ref _ic1025[84]), ref _mc1031[63], Arr(t_1011, ((V)("ground"))));
if (LtN(GetC(@out_1012, "tGround", ref _ic1025[85]), 0D)) {
SetC(@out_1012, "tGround", t_1011, ref _ic1025[86]);
}
}
SetC(b_1008, "vy", ((V)(((-ToNum(GetC(b_1008, "vy", ref _ic1025[87]))) * 0.55))), ref _ic1025[88]);
OpSetC(b_1008, "vx", 2, ((V)(0.8)), ref _ic1025[89]);
OpSetC(b_1008, "vz", 2, ((V)(0.8)), ref _ic1025[90]);
if ((System.Math.Abs(ToNum(GetC(b_1008, "vy", ref _ic1025[91]))) < 0.6)) {
SetC(b_1008, "vy", ((V)(0D)), ref _ic1025[92]);
}
}
return default;
}, 5, "stepB", false);
sim_93 = Fn((V _self1033, int _argc1034, V v_1040, V ph_1041, V tL_1042, V quick_1043, V[] _rest1035) => {
MC[] _mc1052 = _mc;
IC[] _ic1051 = _ic;
double ct_1044 = 0;
V b_1045 = default;
V @out_1046 = default;
double n_1047 = 0;
if (_self1033.IsNullish) _self1033 = GlobalV;
ct_1044 = FdLibm.Cos(TH_59);
b_1045 = Lit(ref _sh[112], _ln[112], GetI(REL_68, 0), GetI(REL_68, 1), GetI(REL_68, 2), ((V)(((FdLibm.Sin(ToNum(ph_1041)) * ToNum(v_1040)) * ct_1044))), ((V)(((FdLibm.Cos(ToNum(ph_1041)) * ToNum(v_1040)) * ct_1044))), ((V)((ToNum(v_1040) * FdLibm.Sin(TH_59)))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
@out_1046 = Lit(ref _sh[113], _ln[113], Arr(), Arr(), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)((-1D))), tL_1042);
n_1047 = Round((LIFE_63 / DT_62));
{
double i_1048 = 0;
i_1048 = 0D;
while (true) {
if (!((i_1048 <= n_1047))) break;
double t_1050 = 0;
t_1050 = (i_1048 * DT_62);
PushC(GetC(@out_1046, "pos", ref _ic1051[96]), ref _mc1052[64], Arr(GetC(b_1045, "x", ref _ic1051[93]), GetC(b_1045, "y", ref _ic1051[94]), GetC(b_1045, "z", ref _ic1051[95])));
Call(stepB_92, V.Undef, b_1045, ((V)(DT_62)), Call(hxAt_77, V.Undef, Add(tL_1042, ((V)((t_1050 * 1000D))))), ((V)(t_1050)), @out_1046);
if (Truthy((quick_1043 is var _t1055 && !Truthy(_t1055) ? _t1055 : ((GetC(@out_1046, "scored", ref _ic1051[97]) is var _t1053 && Truthy(_t1053) ? _t1053 : (GeN(GetC(@out_1046, "tGround", ref _ic1051[98]), 0D) ? V.True : V.False)) is var _t1054 && Truthy(_t1054) ? _t1054 : ((t_1050 > 2.4) ? V.True : V.False))))) {
break;
}
i_1048++;
}
}
return @out_1046;
return default;
}, 4, "sim", false);
aimAt_94 = Fn((V _self1056, int _argc1057, V d_1063, V tL_1064, V _a1061, V _a1062, V[] _rest1058) => {
double ct_1065 = 0;
double dy_1066 = 0;
V X_1067 = default;
V v_1068 = default;
V ph_1069 = default;
if (_self1056.IsNullish) _self1056 = GlobalV;
ct_1065 = FdLibm.Cos(TH_59);
dy_1066 = (RY_46 - ToNum(GetI(REL_68, 1)));
X_1067 = Add(Call(hxAt_77, V.Undef, tL_1064), d_1063);
v_1068 = vMid_71;
ph_1069 = PH0_70;
{
double i_1070 = 0;
i_1070 = 0D;
while (true) {
if (!((i_1070 < 3D))) break;
double dx_1072 = 0;
double dz_1073 = 0;
double L_1074 = 0;
dx_1072 = (ToNum(X_1067) - ToNum(GetI(REL_68, 0)));
dz_1073 = ((RZ_47 + 0.03) - ToNum(GetI(REL_68, 2)));
L_1074 = Hypot(dx_1072, dz_1073);
ph_1069 = ((V)(FdLibm.Atan2(dx_1072, dz_1073)));
v_1068 = ((V)(System.Math.Sqrt((((G_42 * L_1074) * L_1074) / (((2D * ct_1065) * ct_1065) * ((L_1074 * FdLibm.Tan(TH_59)) - dy_1066))))));
X_1067 = Add(Call(hxAt_77, V.Undef, Add(tL_1064, ((V)(((L_1074 / (ToNum(v_1068) * ct_1065)) * 1000D))))), d_1063);
i_1070++;
}
}
return Lit(ref _sh[114], _ln[114], v_1068, ph_1069);
return default;
}, 2, "aimAt", false);
mkBall_111 = Fn((V _self1075, int _argc1076, V layer_1082, V _a1079, V _a1080, V _a1081, V[] _rest1077) => {
V g_1083 = default;
V sh_1084 = default;
V b_1085 = default;
V sm_1086 = default;
V hl_1087 = default;
V fl_1088 = default;
if (_self1075.IsNullish) _self1075 = GlobalV;
g_1083 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, (layer_1082 is var _t1089 && Truthy(_t1089) ? _t1089 : slotH_86));
sh_1084 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[115], _ln[115], ((V)("#2a2034")), ((V)(0.18))), shG_80);
b_1085 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[116], _ln[116], ((V)(10D)), ((V)("url(#ygBall)"))), g_1083);
sm_1086 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], ((V)("none")), ((V)("#7a3410")), ((V)(1.4)), ((V)("round")), ((V)(0.85))), g_1083);
hl_1087 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[118], _ln[118], ((V)("#ffffff")), ((V)(0.35))), g_1083);
fl_1088 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[119], _ln[119], ((V)("none")), ((V)("#ffd84a")), ((V)(2D)), ((V)(0D))), g_1083);
return Lit(ref _sh[120], _ln[120], g_1083, sh_1084, b_1085, sm_1086, hl_1087, fl_1088, GetI(HOLD_67, 0), GetI(HOLD_67, 1), GetI(HOLD_67, 2), ((V)(0D)), tNow_107, ((V)(0D)));
return default;
}, 1, "mkBall", false);
drawBall_112 = Fn((V _self1090, int _argc1091, V o_1097, V t_1098, V _a1095, V _a1096, V[] _rest1092) => {
MC[] _mc1107 = _mc;
IC[] _ic1106 = _ic;
Tup s_1099 = default;
double r_1100 = 0;
V sp_1101 = default;
double c_1102 = 0;
double sn_1103 = 0;
Tup g0_1104 = default;
V hgt_1105 = default;
if (_self1090.IsNullish) _self1090 = GlobalV;
s_1099 = CallT(P_56, V.Undef, GetC(o_1097, "x", ref _ic1106[99]), GetC(o_1097, "y", ref _ic1106[100]), GetC(o_1097, "z", ref _ic1106[101]));
r_1100 = ((BR_43 * ToNum(s_1099.Get(2))) * ToNum((GetC(o_1097, "pop", ref _ic1106[103]).IsNullish ? ((V)(1D)) : GetC(o_1097, "pop", ref _ic1106[102]))));
InvokeC(GetC(o_1097, "b", ref _ic1106[104]), "setAttribute", ref _mc1107[65], ((V)("cx")), Call(r2_20, V.Undef, s_1099.Get(0)));
InvokeC(GetC(o_1097, "b", ref _ic1106[105]), "setAttribute", ref _mc1107[66], ((V)("cy")), Call(r2_20, V.Undef, s_1099.Get(1)));
InvokeC(GetC(o_1097, "b", ref _ic1106[106]), "setAttribute", ref _mc1107[67], ((V)("r")), Call(r2_20, V.Undef, ((V)(r_1100))));
sp_1101 = GetC(o_1097, "spin", ref _ic1106[107]);
c_1102 = FdLibm.Cos(ToNum(sp_1101));
sn_1103 = FdLibm.Sin(ToNum(sp_1101));
InvokeC(GetC(o_1097, "sm", ref _ic1106[108]), "setAttribute", ref _mc1107[68], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1099.Get(0)) - (r_1100 * c_1102)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1099.Get(1)) - (r_1100 * sn_1103)))))).S("L").V(Call(r2_20, V.Undef, Add(s_1099.Get(0), ((V)((r_1100 * c_1102)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1099.Get(1), ((V)((r_1100 * sn_1103)))))).S("M").V(Call(r2_20, V.Undef, Add(s_1099.Get(0), ((V)((r_1100 * sn_1103)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1099.Get(1)) - (r_1100 * c_1102)))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1099.Get(0)) - ((r_1100 * 0.25) * c_1102)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1099.Get(1)) - ((r_1100 * 0.25) * sn_1103)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_1099.Get(0)) - (r_1100 * sn_1103)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_1099.Get(1), ((V)((r_1100 * c_1102)))))).End())));
InvokeC(GetC(o_1097, "hl", ref _ic1106[109]), "setAttribute", ref _mc1107[69], ((V)("cx")), Call(r2_20, V.Undef, ((V)((ToNum(s_1099.Get(0)) - (r_1100 * 0.35))))));
InvokeC(GetC(o_1097, "hl", ref _ic1106[110]), "setAttribute", ref _mc1107[70], ((V)("cy")), Call(r2_20, V.Undef, ((V)((ToNum(s_1099.Get(1)) - (r_1100 * 0.4))))));
InvokeC(GetC(o_1097, "hl", ref _ic1106[111]), "setAttribute", ref _mc1107[71], ((V)("rx")), Call(r2_20, V.Undef, ((V)((r_1100 * 0.4)))));
InvokeC(GetC(o_1097, "hl", ref _ic1106[112]), "setAttribute", ref _mc1107[72], ((V)("ry")), Call(r2_20, V.Undef, ((V)((r_1100 * 0.25)))));
InvokeC(GetC(o_1097, "fl", ref _ic1106[113]), "setAttribute", ref _mc1107[73], ((V)("cx")), Call(r2_20, V.Undef, s_1099.Get(0)));
InvokeC(GetC(o_1097, "fl", ref _ic1106[114]), "setAttribute", ref _mc1107[74], ((V)("cy")), Call(r2_20, V.Undef, s_1099.Get(1)));
InvokeC(GetC(o_1097, "fl", ref _ic1106[115]), "setAttribute", ref _mc1107[75], ((V)("r")), Call(r2_20, V.Undef, ((V)((r_1100 + 2D)))));
InvokeC(GetC(o_1097, "fl", ref _ic1106[117]), "setAttribute", ref _mc1107[76], ((V)("opacity")), ((V)((Truthy(GetC(o_1097, "fire", ref _ic1106[116])) ? (0.5 + (0.4 * FdLibm.Sin((ToNum(t_1098) / 60D)))) : 0D))));
g0_1104 = CallT(P_56, V.Undef, GetC(o_1097, "x", ref _ic1106[118]), ((V)(0D)), GetC(o_1097, "z", ref _ic1106[119]));
hgt_1105 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(o_1097, "y", ref _ic1106[120])) / 4D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(GetC(o_1097, "sh", ref _ic1106[122]), "setAttribute", ref _mc1107[77], ((V)("cx")), Call(r2_20, V.Undef, Add(g0_1104.Get(0), ((V)((ToNum(GetC(o_1097, "y", ref _ic1106[121])) * 3D))))));
InvokeC(GetC(o_1097, "sh", ref _ic1106[123]), "setAttribute", ref _mc1107[78], ((V)("cy")), Call(r2_20, V.Undef, g0_1104.Get(1)));
InvokeC(GetC(o_1097, "sh", ref _ic1106[124]), "setAttribute", ref _mc1107[79], ((V)("rx")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_1104.Get(2))) * 1.1) * ToNum(hgt_1105))))));
InvokeC(GetC(o_1097, "sh", ref _ic1106[125]), "setAttribute", ref _mc1107[80], ((V)("ry")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_1104.Get(2))) * 0.3) * ToNum(hgt_1105))))));
InvokeC(GetC(o_1097, "sh", ref _ic1106[126]), "setAttribute", ref _mc1107[81], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.2 * ToNum(hgt_1105))))));
return default;
}, 2, "drawBall", false);
slideTarget_116 = Fn((V _self1108, int _argc1109, V t_1115, V _a1112, V _a1113, V _a1114, V[] _rest1110) => {
IC[] _ic1117 = _ic;
V dt_1116 = default;
if (_self1108.IsNullish) _self1108 = GlobalV;
if (GtN(GetC(tg_113, "stop", ref _ic1117[127]), 0D)) {
if (Lt(t_1115, GetC(tg_113, "stop", ref _ic1117[128]))) {
SetC(tg_113, "lt", t_1115, ref _ic1117[129]);
return default;
}
SetC(tg_113, "stop", ((V)(0D)), ref _ic1117[130]);
}
dt_1116 = (LtN(GetC(tg_113, "lt", ref _ic1117[132]), 0D) ? ((V)(0D)) : Call(cl_18, V.Undef, ((V)(((ToNum(t_1115) - ToNum(GetC(tg_113, "lt", ref _ic1117[131]))) / 1000D))), ((V)(0D)), ((V)(0.1))));
SetC(tg_113, "lt", t_1115, ref _ic1117[133]);
OpSetC(tg_113, "u", 0, ((V)(((ToNum(GetC(tg_113, "dir", ref _ic1117[134])) * ToNum(Call(TV_115, V.Undef))) * ToNum(dt_1116)))), ref _ic1117[135]);
if (GtN(GetC(tg_113, "u", ref _ic1117[136]), TA_114)) {
SetC(tg_113, "u", ((V)(((2D * TA_114) - ToNum(GetC(tg_113, "u", ref _ic1117[137]))))), ref _ic1117[138]);
SetC(tg_113, "dir", ((V)((-1D))), ref _ic1117[139]);
} else {
if (LtN(GetC(tg_113, "u", ref _ic1117[140]), (-TA_114))) {
SetC(tg_113, "u", ((V)((((-2D) * TA_114) - ToNum(GetC(tg_113, "u", ref _ic1117[141]))))), ref _ic1117[142]);
SetC(tg_113, "dir", ((V)(1D)), ref _ic1117[143]);
}
}
return default;
}, 1, "slideTarget", false);
judge_117 = Fn((V _self1118, int _argc1119, V t_1125, V _a1122, V _a1123, V _a1124, V[] _rest1120) => {
IC[] _ic1129 = _ic;
V was_1126 = default;
V A1_1127 = default;
V S1_1128 = default;
if (_self1118.IsNullish) _self1118 = GlobalV;
was_1126 = GetC(tg_113, "ok", ref _ic1129[144]);
SetC(tg_113, "ok", ((V)(0D)), ref _ic1129[145]);
SetC(tg_113, "tL", ((V)((-1D))), ref _ic1129[146]);
if (Truthy((((((!(Truthy(held_100)) ? V.True : V.False) is var _t1130 && Truthy(_t1130) ? _t1130 : thr_108) is var _t1131 && Truthy(_t1131) ? _t1131 : mv_132) is var _t1132 && Truthy(_t1132) ? _t1132 : wantMove_131) is var _t1133 && Truthy(_t1133) ? _t1133 : (!(Truthy(GetC(ctx_37, "playing", ref _ic1129[147]))) ? V.True : V.False)))) {
return default;
}
SetC(tg_113, "d", GetC(tg_113, "u", ref _ic1129[148]), ref _ic1129[149]);
SetC(tg_113, "tL", Add(t_1125, ((V)(THROW_60))), ref _ic1129[150]);
if ((System.Math.Abs(ToNum(GetC(tg_113, "d", ref _ic1129[151]))) > 0.5)) {
return default;
}
A1_1127 = Call(aimAt_94, V.Undef, GetC(tg_113, "d", ref _ic1129[152]), GetC(tg_113, "tL", ref _ic1129[153]));
S1_1128 = Call(sim_93, V.Undef, GetC(A1_1127, "v", ref _ic1129[154]), GetC(A1_1127, "ph", ref _ic1129[155]), GetC(tg_113, "tL", ref _ic1129[156]), (true ? V.True : V.False));
SetC(tg_113, "ok", ((V)((Truthy((GetC(S1_1128, "scored", ref _ic1129[157]) is var _t1135 && !Truthy(_t1135) ? _t1135 : (GetC(S1_1128, "swish", ref _ic1129[158]) is var _t1134 && Truthy(_t1134) ? _t1134 : was_1126))) ? 1D : 0D))), ref _ic1129[159]);
return default;
}, 1, "judge", false);
drawTarget_121 = Fn((V _self1136, int _argc1137, V t_1143, V _a1140, V _a1141, V _a1142, V[] _rest1138) => {
MC[] _mc1149 = _mc;
IC[] _ic1150 = _ic;
Tup c_1144 = default;
V stop_1145 = default;
double r_1146 = 0;
double pop_1147 = 0;
V ready_1148 = default;
if (_self1136.IsNullish) _self1136 = GlobalV;
if (Truthy(mv_132)) {
InvokeC(YG_16, "set", ref _mc1149[82], tgG_118, ((V)("visibility")), ((V)("hidden")));
return default;
}
c_1144 = CallT(P_56, V.Undef, Add(hx_87, GetC(tg_113, "u", ref _ic1150[160])), ((V)(RY_46)), ((V)(RZ_47)));
stop_1145 = (GtN(GetC(tg_113, "stop", ref _ic1150[161]), 0D) ? V.True : V.False);
r_1146 = ((RR_44 * ToNum(c_1144.Get(2))) + 4D);
pop_1147 = (Truthy(stop_1145) ? (1D + (0.4 * Max(0D, (1D - ((ToNum(t_1143) - ToNum(GetC(tg_113, "st", ref _ic1150[162]))) / 160D))))) : 1D);
ready_1148 = ((held_100 is var _t1151 && !Truthy(_t1151) ? _t1151 : (!(Truthy(thr_108)) ? V.True : V.False)) is var _t1152 && !Truthy(_t1152) ? _t1152 : (!(Truthy(wantMove_131)) ? V.True : V.False));
InvokeC(YG_16, "set", ref _mc1149[83], tgG_118, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc1149[84], tgG_118, ((V)("opacity")), ((V)((Truthy((stop_1145 is var _t1153 && Truthy(_t1153) ? _t1153 : ready_1148)) ? 1D : 0.45))));
InvokeC(YG_16, "set", ref _mc1149[85], tgG_118, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, c_1144.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_1144.Get(1)) - r_1146) - 2D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((r_1146 * pop_1147))))).S(")").End())));
InvokeC(YG_16, "set", ref _mc1149[86], tRed_119, ((V)("visibility")), ((V)((Truthy((stop_1145 is var _t1154 && Truthy(_t1154) ? _t1154 : (!(Truthy(GetC(tg_113, "ok", ref _ic1150[163]))) ? V.True : V.False))) ? "visible" : "hidden"))));
InvokeC(YG_16, "set", ref _mc1149[87], tGreen_120, ((V)("visibility")), ((V)((Truthy(((!(Truthy(stop_1145)) ? V.True : V.False) is var _t1155 && !Truthy(_t1155) ? _t1155 : GetC(tg_113, "ok", ref _ic1150[164]))) ? "visible" : "hidden"))));
return default;
}, 1, "drawTarget", false);
shoot_122 = Fn((V _self1156, int _argc1157, V _a1159, V _a1160, V _a1161, V _a1162, V[] _rest1158) => {
MC[] _mc1172 = _mc;
IC[] _ic1171 = _ic;
V d_1163 = default;
V tL_1164 = default;
V A1_1165 = default;
V S1_1166 = default;
V hit_1167 = default;
if (_self1156.IsNullish) _self1156 = GlobalV;
if (Truthy(((((!(Truthy(held_100)) ? V.True : V.False) is var _t1168 && Truthy(_t1168) ? _t1168 : thr_108) is var _t1169 && Truthy(_t1169) ? _t1169 : mv_132) is var _t1170 && Truthy(_t1170) ? _t1170 : wantMove_131))) {
return default;
}
d_1163 = (GtN(GetC(tg_113, "tL", ref _ic1171[167]), 0D) ? GetC(tg_113, "d", ref _ic1171[165]) : GetC(tg_113, "u", ref _ic1171[166]));
tL_1164 = (GtN(GetC(tg_113, "tL", ref _ic1171[169]), 0D) ? GetC(tg_113, "tL", ref _ic1171[168]) : Add(tNow_107, ((V)(THROW_60))));
A1_1165 = Call(aimAt_94, V.Undef, d_1163, tL_1164);
thr_108 = Lit(ref _sh[121], _ln[121], tNow_107, tL_1164, ((V)(READY_61)), Call(cl_18, V.Undef, ((V)((ToNum(d_1163) * 1.5))), ((V)((-1D))), ((V)(1D))), Call(sim_93, V.Undef, GetC(A1_1165, "v", ref _ic1171[170]), GetC(A1_1165, "ph", ref _ic1171[171]), tL_1164), Arr(GetC(held_100, "x", ref _ic1171[172]), GetC(held_100, "y", ref _ic1171[173]), GetC(held_100, "z", ref _ic1171[174])));
SetC(tg_113, "ok", ((V)(0D)), ref _ic1171[175]);
SetC(tg_113, "tL", ((V)((-1D))), ref _ic1171[176]);
InvokeC(SFX_21, "whoosh", ref _mc1172[88]);
S1_1166 = GetC(thr_108, "S", ref _ic1171[177]);
hit_1167 = (Truthy(GetLen(GetC(S1_1166, "ev", ref _ic1171[179]))) ? GetI(GetI(GetC(S1_1166, "ev", ref _ic1171[178]), 0), 0) : ((V)(1.6)));
SetC(tg_113, "u", d_1163, ref _ic1171[180]);
SetC(tg_113, "stop", Add(Add(tL_1164, ((V)((1000D * Min(ToNum((Truthy(GetC(S1_1166, "scored", ref _ic1171[182])) ? GetC(S1_1166, "tScore", ref _ic1171[181]) : hit_1167)), 1.6))))), ((V)(150D))), ref _ic1171[183]);
SetC(tg_113, "st", tNow_107, ref _ic1171[184]);
return default;
}, 0, "shoot", false);
launch_123 = Fn((V _self1173, int _argc1174, V _a1176, V _a1177, V _a1178, V _a1179, V[] _rest1175) => {
MC[] _mc1182 = _mc;
IC[] _ic1181 = _ic;
V b_1180 = default;
if (_self1173.IsNullish) _self1173 = GlobalV;
b_1180 = held_100;
held_100 = V.Null;
SetC(b_1180, "S", GetC(thr_108, "S", ref _ic1181[185]), ref _ic1181[186]);
SetC(b_1180, "tl", GetC(thr_108, "tL", ref _ic1181[187]), ref _ic1181[188]);
SetC(b_1180, "fired", ((V)(0D)), ref _ic1181[189]);
SetC(b_1180, "fire", ((V)(((fire_103 > 0D) ? 1D : 0D))), ref _ic1181[190]);
SetC(b_1180, "missed", ((V)(0D)), ref _ic1181[191]);
PushC(balls_99, ref _mc1182[89], b_1180);
lastThrow_109 = Lit(ref _sh[122], _ln[122], GetC(thr_108, "tL", ref _ic1181[192]), GetC(thr_108, "k", ref _ic1181[193]));
thr_108 = V.Null;
nextAt_101 = Max(ToNum(Add(tNow_107, ((V)(640D)))), ToNum(GetC(tg_113, "stop", ref _ic1181[194])));
return default;
}, 0, "launch", false);
basket_124 = Fn((V _self1183, int _argc1184, V b_1190, V _a1187, V _a1188, V _a1189, V[] _rest1185) => {
MC[] _mc1195 = _mc;
IC[] _ic1194 = _ic;
V sw_1191 = default;
double pts_1192 = 0;
Tup c_1193 = default;
if (_self1183.IsNullish) _self1183 = GlobalV;
made_106++;
if ((++atSpot_130 >= 3D)) {
wantMove_131 = (true ? V.True : V.False);
}
sw_1191 = GetC(GetC(b_1190, "S", ref _ic1194[195]), "swish", ref _ic1194[196]);
streak_102++;
if (((streak_102 >= 3D) && !(NumTruthy(fire_103)))) {
fire_103 = 1D;
Invoke(ctx_37, "toast", ((V)("On fire!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffb03a")), (true ? V.True : V.False));
InvokeC(SFX_21, "win", ref _mc1195[90]);
}
pts_1192 = ((Truthy(sw_1191) ? 3D : 2D) * (NumTruthy(fire_103) ? 2D : 1D));
c_1193 = CallT(P_56, V.Undef, hx_87, ((V)(RY_46)), ((V)(RZ_47)));
Invoke(ctx_37, "add", ((V)(pts_1192)), c_1193.Get(0), ((V)((ToNum(c_1193.Get(1)) - 30D))), ((V)(JsStrBuf.Begin().S((Truthy(sw_1191) ? "Swish! +" : "+")).N(pts_1192).End())), ((V)((Truthy(sw_1191) ? "#8fe0ff" : "#ffffff"))));
Invoke(ctx_37, "burst", c_1193.Get(0), Add(c_1193.Get(1), ((V)(8D))), ((V)("confetti")), ((V)(14D)), Lit(ref _sh[123], _ln[123], ((V)(120D)), ((V)(0.9))));
netSw_88 = 1D;
netAt_89 = tNow_107;
cheerT_104 = tNow_107;
InvokeC(SFX_21, "swish", ref _mc1195[91]);
Call(GV("setTimeout", ref _ic1194[199]), V.Undef, GetC(SFX_21, "score", ref _ic1194[198]), ((V)(80D)));
if (Truthy((GetC(ctx_37, "addTime", ref _ic1194[200]) is var _t1196 && !Truthy(_t1196) ? _t1196 : GetC(ctx_37, "playing", ref _ic1194[201])))) {
InvokeC(ctx_37, "addTime", ref _mc1195[92], ((V)(10D)));
InvokeC(ctx_37, "toast", ref _mc1195[93], ((V)("+10s")), ((V)((ToNum(W_39) - 64D))), ((V)(78D)), ((V)("#9dffb0")));
}
return default;
}, 1, "basket", false);
missed_125 = Fn((V _self1197, int _argc1198, V _a1200, V _a1201, V _a1202, V _a1203, V[] _rest1199) => {
MC[] _mc1204 = _mc;
if (_self1197.IsNullish) _self1197 = GlobalV;
missT_105 = tNow_107;
if (NumTruthy(streak_102)) {
streak_102 = 0D;
if (NumTruthy(fire_103)) {
fire_103 = 0D;
InvokeC(ctx_37, "toast", ref _mc1204[94], ((V)("Fire out")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffffff")));
}
}
return default;
}, 0, "missed", false);
schedule_126 = Fn((V _self1205, int _argc1206, V _a1208, V _a1209, V _a1210, V _a1211, V[] _rest1207) => {
MC[] _mc1222 = _mc;
IC[] _ic1223 = _ic;
V busyTo_1212 = default;
if (_self1205.IsNullish) _self1205 = GlobalV;
busyTo_1212 = Add(InvokeSpread(GV("Math", ref _ic1223[204]), "max", new ArrBuilder().Add(Add(Add(tNow_107, ((V)(THROW_60))), ((V)(2400D)))).Spread(InvokeC(balls_99, "map", ref _mc1222[95], Fn((V _arrowThis1220, int _argc1213, V b_1219, V _a1216, V _a1217, V _a1218, V[] _rest1214) => {
IC[] _ic1221 = _ic;
return Add(GetC(b_1219, "tl", ref _ic1221[202]), ((V)(2400D)));
}, 1, "", true))).Add((Truthy(thr_108) ? Add(GetC(thr_108, "tL", ref _ic1223[203]), ((V)(2400D))) : ((V)(0D)))).V), ((V)(300D)));
if (((GeN(GetC(ctx_37, "score", ref _ic1223[205]), 20D) && SEqN(GetC(M_76, "t1", ref _ic1223[206]), double.PositiveInfinity)) && !(Truthy(GetC(api_139, "_still", ref _ic1223[207]))))) {
SetC(M_76, "t1", busyTo_1212, ref _ic1223[208]);
Call(GV("setTimeout", ref _ic1223[213]), V.Undef, Fn((V _arrowThis1239, int _argc1233, V _a1235, V _a1236, V _a1237, V _a1238, V[] _rest1234) => {
MC[] _mc1241 = _mc;
IC[] _ic1240 = _ic;
if (Truthy(GetC(ctx_37, "playing", ref _ic1240[211]))) {
InvokeC(ctx_37, "toast", ref _mc1241[97], ((V)("The hoop moves! Keep shooting")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffe36e")));
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(M_76, "t1", ref _ic1223[212])) - ToNum(tNow_107))))));
}
if (((GeN(GetC(ctx_37, "score", ref _ic1223[214]), 50D) && LtN(GetC(M_76, "t1", ref _ic1223[215]), double.PositiveInfinity)) && SEqN(GetC(M_76, "t2", ref _ic1223[216]), double.PositiveInfinity))) {
SetC(M_76, "t2", ((V)(Max(ToNum(busyTo_1212), ToNum(Add(GetC(M_76, "t1", ref _ic1223[217]), ((V)(1500D))))))), ref _ic1223[218]);
}
return default;
}, 0, "schedule", false);
redraw_133 = Fn((V _self1242, int _argc1243, V lo_1249, V _a1246, V _a1247, V _a1248, V[] _rest1244) => {
IC[] _ic1250 = _ic;
if (_self1242.IsNullish) _self1242 = GlobalV;
SetC(court_78, "innerHTML", ((V)("")), ref _ic1250[219]);
Call(drawCourt_79, V.Undef, court_78, lo_1249);
return default;
}, 1, "redraw", false);
startMove_134 = Fn((V _self1251, int _argc1252, V t_1258, V _a1255, V _a1256, V _a1257, V[] _rest1253) => {
MC[] _mc1276 = _mc;
IC[] _ic1277 = _ic;
double to_1259 = 0;
V a1_1260 = default;
V d1_1261 = default;
if (_self1251.IsNullish) _self1251 = GlobalV;
to_1259 = ((spot_129 + 1D) % ToNum(GetLen(SPOTS_127)));
{ V _t1262 = GetIdx(SPOTS_127, to_1259);
{ V _t1263 = ListOf(_t1262);
{ V _t1264 = GetIdx(_t1263, 0D);
a1_1260 = _t1264; }
{ V _t1265 = GetIdx(_t1263, 1D);
d1_1261 = _t1265; }
} }
InvokeC(balls_99, "forEach", ref _mc1276[100], Fn((V _arrowThis1273, int _argc1266, V b_1272, V _a1269, V _a1270, V _a1271, V[] _rest1267) => {
MC[] _mc1275 = _mc;
IC[] _ic1274 = _ic;
InvokeC(GetC(b_1272, "g", ref _ic1274[220]), "remove", ref _mc1275[98]);
InvokeC(GetC(b_1272, "sh", ref _ic1274[221]), "remove", ref _mc1275[99]);
return default;
}, 1, "", true));
balls_99 = Arr();
mv_132 = Lit(ref _sh[124], _ln[124], t_1258, GetC(V_53, "a", ref _ic1277[222]), GetC(V_53, "d", ref _ic1277[223]), a1_1260, d1_1261, ((V)(Sign((ToNum(a1_1260) - ToNum(GetC(V_53, "a", ref _ic1277[224])))))), ((V)(H1278(ToNum(GetC(V_53, "a", ref _ic1277[225])), ToNum(a1_1260)))), ((V)(0D)));
spot_129 = to_1259;
atSpot_130 = 0D;
wantMove_131 = (false ? V.True : V.False);
SetC(tg_113, "stop", ((V)(0D)), ref _ic1277[226]);
InvokeC(GetC(court_78, "classList", ref _ic1277[227]), "add", ref _mc1276[101], ((V)("yg-cam")));
if (Truthy((GetC(ctx_37, "addTime", ref _ic1277[228]) is var _t1281 && !Truthy(_t1281) ? _t1281 : GetC(ctx_37, "playing", ref _ic1277[229])))) {
InvokeC(ctx_37, "addTime", ref _mc1276[102], ((V)((ToNum(GetC(mv_132, "ms", ref _ic1277[230])) / 1000D))));
}
InvokeC(ctx_37, "toast", ref _mc1276[103], ((V)("New spot!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.6))), ((V)("#ffe36e")));
return default;
}, 1, "startMove", false);
stepMove_135 = Fn((V _self1282, int _argc1283, V t_1289, V _a1286, V _a1287, V _a1288, V[] _rest1284) => {
MC[] _mc1293 = _mc;
IC[] _ic1292 = _ic;
V u_1290 = default;
V e_1291 = default;
if (_self1282.IsNullish) _self1282 = GlobalV;
if (!(Truthy(mv_132))) {
return default;
}
u_1290 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1289) - ToNum(GetC(mv_132, "t0", ref _ic1292[231]))) / ToNum(GetC(mv_132, "ms", ref _ic1292[232]))))), ((V)(0D)), ((V)(1D)));
e_1291 = Call(SM_64, V.Undef, u_1290);
Call(setView_72, V.Undef, Call(lerp_19, V.Undef, GetC(mv_132, "a0", ref _ic1292[233]), GetC(mv_132, "a1", ref _ic1292[234]), e_1291), Call(lerp_19, V.Undef, GetC(mv_132, "d0", ref _ic1292[235]), GetC(mv_132, "d1", ref _ic1292[236]), e_1291));
lastHx_90 = V.Null;
if (GeN(u_1290, 1D)) {
mv_132 = V.Null;
InvokeC(GetC(court_78, "classList", ref _ic1292[237]), "remove", ref _mc1293[104], ((V)("yg-cam")));
Call(redraw_133, V.Undef, (false ? V.True : V.False));
} else {
Call(redraw_133, V.Undef, (!(!(Truthy(GetC(YG_16, "camLite", ref _ic1292[238])))) ? V.True : V.False));
}
return default;
}, 1, "stepMove", false);
goSpot_136 = Fn((V _self1294, int _argc1295, V i_1301, V _a1298, V _a1299, V _a1300, V[] _rest1296) => {
MC[] _mc1305 = _mc;
IC[] _ic1304 = _ic;
V a_1302 = default;
V d_1303 = default;
if (_self1294.IsNullish) _self1294 = GlobalV;
if (Truthy(mv_132)) {
mv_132 = V.Null;
InvokeC(GetC(court_78, "classList", ref _ic1304[239]), "remove", ref _mc1305[105], ((V)("yg-cam")));
}
spot_129 = (ToNum(i_1301) % ToNum(GetLen(SPOTS_127)));
atSpot_130 = 0D;
wantMove_131 = (false ? V.True : V.False);
{ V _t1306 = GetIdx(SPOTS_127, spot_129);
{ V _t1307 = ListOf(_t1306);
{ V _t1308 = GetIdx(_t1307, 0D);
a_1302 = _t1308; }
{ V _t1309 = GetIdx(_t1307, 1D);
d_1303 = _t1309; }
} }
if (Truthy((((SEq(a_1302, GetC(V_53, "a", ref _ic1304[240])) && SEq(d_1303, GetC(V_53, "d", ref _ic1304[241]))) ? V.True : V.False) is var _t1310 && !Truthy(_t1310) ? _t1310 : GetC(court_78, "firstChild", ref _ic1304[242])))) {
return default;
}
Call(setView_72, V.Undef, a_1302, d_1303);
lastHx_90 = V.Null;
Call(redraw_133, V.Undef, (false ? V.True : V.False));
return default;
}, 1, "goSpot", false);
poseMe_137 = Fn((V _self1311, int _argc1312, V t_1318, V _a1315, V _a1316, V _a1317, V[] _rest1313) => {
MC[] _mc1340 = _mc;
IC[] _ic1326 = _ic;
V E_1319 = default;
double tc_1320 = 0;
double tm_1321 = 0;
double yw_1322 = 0;
if (_self1311.IsNullish) _self1311 = GlobalV;
E_1319 = Lit(ref _sh[125], _ln[125], ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
if (Truthy(thr_108)) {
V u_1323 = default;
V k_1324 = default;
V w_1325 = default;
u_1323 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1318) - ToNum(GetC(thr_108, "t0", ref _ic1326[243]))) / Max(1D, (ToNum(GetC(thr_108, "tL", ref _ic1326[244])) - ToNum(GetC(thr_108, "t0", ref _ic1326[245]))))))), ((V)(0D)), ((V)(1D)));
k_1324 = GetC(thr_108, "k", ref _ic1326[246]);
w_1325 = Lit(ref _sh[126], _ln[126], ((V)((128D - (34D * ToNum(k_1324))))), ((V)((128D - (34D * ToNum(k_1324))))), ((V)(((-1.6) * ToNum(k_1324)))), ((V)((0.12 * ToNum(k_1324)))));
E_1319 = Lit(ref _sh[127], _ln[127], Call(lerp_19, V.Undef, GetC(w_1325, "armL", ref _ic1326[247]), ((V)(172D)), ((V)(H1327(ToNum(u_1323))))), Call(lerp_19, V.Undef, GetC(w_1325, "armR", ref _ic1326[248]), ((V)(172D)), ((V)(H1327(ToNum(u_1323))))), Call(lerp_19, V.Undef, GetC(w_1325, "lift", ref _ic1326[249]), ((V)(7D)), ((V)(H1327(ToNum(u_1323))))), Call(lerp_19, V.Undef, GetC(w_1325, "sq", ref _ic1326[250]), ((V)((-0.1))), ((V)(H1327(ToNum(u_1323))))), ((V)(((ToNum(GetC(thr_108, "a", ref _ic1326[251])) * 6D) * (1D - ToNum(u_1323))))), ((V)(0D)));
} else {
if (Truthy((lastThrow_109 is var _t1329 && !Truthy(_t1329) ? _t1329 : (((ToNum(t_1318) - ToNum(GetC(lastThrow_109, "tL", ref _ic1326[252]))) < 900D) ? V.True : V.False)))) {
double tt_1330 = 0;
double up_1331 = 0;
tt_1330 = (ToNum(t_1318) - ToNum(GetC(lastThrow_109, "tL", ref _ic1326[253])));
up_1331 = ((tt_1330 < 360D) ? 1D : (1D - ToNum(Call(SM_64, V.Undef, ((V)(((tt_1330 - 360D) / 360D)))))));
SetC(E_1319, "armL", SetC(E_1319, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(172D)), ((V)(up_1331))), ref _ic1326[254]), ref _ic1326[255]);
SetC(E_1319, "lift", ((V)(((tt_1330 < 380D) ? ((7D + (FdLibm.Sin((Min(1D, (tt_1330 / 380D)) * System.Math.PI)) * 5D)) - (7D * ToNum(Call(SM_64, V.Undef, ((V)((tt_1330 / 380D))))))) : 0D))), ref _ic1326[256]);
SetC(E_1319, "sq", ((V)(((tt_1330 < 380D) ? ((-0.1) * (1D - (tt_1330 / 380D))) : (0.08 * FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)(((tt_1330 - 380D) / 260D))), ((V)(0D)), ((V)(1D)))) * System.Math.PI)))))), ref _ic1326[257]);
}
}
if (Truthy((held_100 is var _t1332 && !Truthy(_t1332) ? _t1332 : (!(Truthy(thr_108)) ? V.True : V.False)))) {
double k_1333 = 0;
V kk_1334 = default;
V born_1335 = default;
k_1333 = (Truthy(mv_132) ? 0D : READY_61);
kk_1334 = SetC(held_100, "kk", Call(lerp_19, V.Undef, (GetC(held_100, "kk", ref _ic1326[258]) is var _t1336 && Truthy(_t1336) ? _t1336 : ((V)(0D))), ((V)(k_1333)), ((V)(0.2))), ref _ic1326[259]);
born_1335 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1318) - ToNum(GetC(held_100, "born", ref _ic1326[260]))) / 260D))), ((V)(0D)), ((V)(1D)));
SetC(E_1319, "armL", Call(lerp_19, V.Undef, GetC(E_1319, "armL", ref _ic1326[261]), ((V)((128D - (34D * ToNum(kk_1334))))), born_1335), ref _ic1326[262]);
SetC(E_1319, "armR", Call(lerp_19, V.Undef, GetC(E_1319, "armR", ref _ic1326[263]), ((V)((128D - (34D * ToNum(kk_1334))))), born_1335), ref _ic1326[264]);
OpSetC(E_1319, "sq", 0, ((V)((0.12 * ToNum(kk_1334)))), ref _ic1326[265]);
OpSetC(E_1319, "lift", 0, ((V)(((-1.6) * ToNum(kk_1334)))), ref _ic1326[266]);
OpSetC(E_1319, "tilt", 0, ((V)(((ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(tg_113, "u", ref _ic1326[267])) * 1.5))), ((V)((-1D))), ((V)(1D)))) * 3D) * ToNum(born_1335)))), ref _ic1326[268]);
}
tc_1320 = (ToNum(t_1318) - ToNum(cheerT_104));
if ((tc_1320 < 700D)) {
double u_1337 = 0;
double s_1338 = 0;
u_1337 = (tc_1320 / 700D);
s_1338 = FdLibm.Sin((u_1337 * System.Math.PI));
OpSetC(E_1319, "lift", 0, ((V)((s_1338 * 9D))), ref _ic1326[269]);
SetC(E_1319, "armL", Call(lerp_19, V.Undef, GetC(E_1319, "armL", ref _ic1326[270]), ((V)((150D + (20D * FdLibm.Sin((tc_1320 / 60D)))))), ((V)(s_1338))), ref _ic1326[271]);
SetC(E_1319, "armR", Call(lerp_19, V.Undef, GetC(E_1319, "armR", ref _ic1326[272]), ((V)((150D - (20D * FdLibm.Sin((tc_1320 / 60D)))))), ((V)(s_1338))), ref _ic1326[273]);
SetC(E_1319, "smile", ((V)(s_1338)), ref _ic1326[274]);
}
tm_1321 = (ToNum(t_1318) - ToNum(missT_105));
if (((tm_1321 < 600D) && (tc_1320 > 700D))) {
double s_1339 = 0;
s_1339 = FdLibm.Sin(((tm_1321 / 600D) * System.Math.PI));
OpSetC(E_1319, "sq", 0, ((V)((0.05 * s_1339))), ref _ic1326[275]);
OpSetC(E_1319, "armL", 1, ((V)((14D * s_1339))), ref _ic1326[276]);
OpSetC(E_1319, "armR", 1, ((V)((14D * s_1339))), ref _ic1326[277]);
}
InvokeC(me_96, "pose", ref _mc1340[106], E_1319);
yw_1322 = (((180D - ((ToNum(Add(PH0_70, GetC(V_53, "a", ref _ic1326[278]))) * 57.3) * 0.8)) + (FdLibm.Sin((ToNum(t_1318) / 900D)) * 4D)) + (ToNum(GetC(E_1319, "tilt", ref _ic1326[279])) * 0.6));
if (Truthy(mv_132)) {
V u_1341 = default;
double w_1342 = 0;
u_1341 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1318) - ToNum(GetC(mv_132, "t0", ref _ic1326[280]))) / ToNum(GetC(mv_132, "ms", ref _ic1326[281]))))), ((V)(0D)), ((V)(1D)));
w_1342 = FdLibm.Sin((System.Math.PI * ToNum(u_1341)));
yw_1322 = (yw_1322 - ((ToNum(GetC(mv_132, "dir", ref _ic1326[282])) * 72D) * w_1342));
InvokeC(me_96, "walk", ref _mc1340[107], ((V)((ToNum(t_1318) - ToNum((GetC(mv_132, "lt", ref _ic1326[283]) is var _t1343 && Truthy(_t1343) ? _t1343 : t_1318))))), ((V)((0.4 + (0.6 * w_1342)))), ((V)(0D)));
SetC(mv_132, "lt", t_1318, ref _ic1326[284]);
}
InvokeC(me_96, "yaw", ref _mc1340[108], ((V)(yw_1322)));
return default;
}, 1, "poseMe", false);
pawsAt_138 = FnTup((V _self1344, int _argc1345, V _a1347, V _a1348, V _a1349, V _a1350, V[] _rest1346) => {
IC[] _ic1360 = _ic;
V I_1351 = default;
V L_1352 = default;
V R_1353 = default;
V sz_1354 = default;
double sx_1355 = 0;
double sy_1356 = 0;
V zc_1357 = default;
Tup p0_1358 = default;
Tup w_1359 = default;
if (_self1344.IsNullish) _self1344 = GlobalV;
I_1351 = GetC(me_96, "I", ref _ic1360[285]);
L_1352 = ((I_1351 is var _t1361 && !Truthy(_t1361) ? _t1361 : GetC(I_1351, "W", ref _ic1360[286])) is var _t1362 && !Truthy(_t1362) ? _t1362 : GetC(GetC(I_1351, "W", ref _ic1360[287]), "pawL", ref _ic1360[288]));
R_1353 = ((I_1351 is var _t1363 && !Truthy(_t1363) ? _t1363 : GetC(I_1351, "W", ref _ic1360[289])) is var _t1364 && !Truthy(_t1364) ? _t1364 : GetC(GetC(I_1351, "W", ref _ic1360[290]), "pawR", ref _ic1360[291]));
if (((!(Truthy(L_1352)) || !(Truthy(R_1353))) || !(IsFiniteV(Add(Add(Add(GetI(L_1352, 0), GetI(L_1352, 1)), GetI(R_1353, 0)), GetI(R_1353, 1)))))) {
return Tup.Of(V.Null);
}
sz_1354 = GetC(me_96, "size", ref _ic1360[292]);
sx_1355 = ((ToNum(GetC(me_96, "x", ref _ic1360[293])) - (ToNum(sz_1354) / 2D)) + ((ToNum(Add(GetI(L_1352, 0), GetI(R_1353, 0))) / 200D) * ToNum(sz_1354)));
sy_1356 = ((ToNum(GetC(me_96, "y", ref _ic1360[294])) - (ToNum(sz_1354) * 0.93)) + ((ToNum(Add(GetI(L_1352, 1), GetI(R_1353, 1))) / 200D) * ToNum(sz_1354)));
zc_1357 = CallT(toC_54, V.Undef, GetI(HOLD_67, 0), GetI(HOLD_67, 2)).Get(1);
p0_1358 = CallT(P0_41, V.Undef, ((V)(0D)), ((V)(0D)), zc_1357);
w_1359 = CallT(fromC_55, V.Undef, ((V)(((sx_1355 - ToNum(p0_1358.Get(0))) / ToNum(p0_1358.Get(2))))), zc_1357);
return new Tup(w_1359.Get(0), ((V)((((ToNum(p0_1358.Get(1)) - sy_1356) / ToNum(p0_1358.Get(2))) + (BR_43 * 0.3)))), w_1359.Get(1));
return default;
}, 0, "pawsAt", false);
{ V _t1365 = ctx_37;
if (_t1365.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1365));
{ V _t1366 = Get(_t1365, "bg");
bg_38 = _t1366; }
{ V _t1367 = Get(_t1365, "W");
W_39 = _t1367; }
{ V _t1368 = Get(_t1365, "H");
H_40 = _t1368; } }
P0_41 = InvokeC(YG_16, "cam", ref _mc1369[109], ((V)(2.4)), ((V)(1.9)), ((V)(166D)), ((V)(112D)));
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
V_53 = Lit(ref _sh[128], _ln[128], ((V)(0D)), ((V)(D0_52)), ((V)(1D)), ((V)(0D)));
toC_54 = FnTup((V _arrowThis1378, int _argc1370, V x_1376, V z_1377, V _a1374, V _a1375, V[] _rest1371) => {
IC[] _ic1380 = _ic;
double dz_1379 = 0;
dz_1379 = (ToNum(z_1377) - RZ_47);
return new Tup(((V)(((ToNum(x_1376) * ToNum(GetC(V_53, "c", ref _ic1380[295]))) + (dz_1379 * ToNum(GetC(V_53, "s", ref _ic1380[296])))))), ((V)((((ToNum(Add(((V)(RZ_47)), GetC(V_53, "d", ref _ic1380[297]))) - D0_52) - (ToNum(x_1376) * ToNum(GetC(V_53, "s", ref _ic1380[298])))) + (dz_1379 * ToNum(GetC(V_53, "c", ref _ic1380[299])))))));
return default;
}, 2, "", true);
fromC_55 = FnTup((V _arrowThis1389, int _argc1381, V x_1387, V z_1388, V _a1385, V _a1386, V[] _rest1382) => {
IC[] _ic1391 = _ic;
double zr_1390 = 0;
zr_1390 = (((ToNum(z_1388) - RZ_47) - ToNum(GetC(V_53, "d", ref _ic1391[300]))) + D0_52);
return new Tup(((V)(((ToNum(x_1387) * ToNum(GetC(V_53, "c", ref _ic1391[301]))) - (zr_1390 * ToNum(GetC(V_53, "s", ref _ic1391[302])))))), ((V)(((RZ_47 + (ToNum(x_1387) * ToNum(GetC(V_53, "s", ref _ic1391[303])))) + (zr_1390 * ToNum(GetC(V_53, "c", ref _ic1391[304])))))));
return default;
}, 2, "", true);
P_56 = Fn((V _arrowThis1401, int _argc1392, V x_1398, V y_1399, V z_1400, V _a1397, V[] _rest1393) => {
Tup c_1402 = default;
c_1402 = CallT(toC_54, V.Undef, x_1398, z_1400);
return Call(P0_41, V.Undef, c_1402.Get(0), y_1399, c_1402.Get(1));
return default;
}, 3, "", true);
FZ_57 = 0.95;
PX_58 = 0D;
TH_59 = ((62D * System.Math.PI) / 180D);
THROW_60 = 120D;
READY_61 = 0D;
DT_62 = (1D / 240D);
LIFE_63 = 3.2;
SM_64 = GetC(YG_16, "SM", ref _ic1403[305]);
eo_65 = Fn((V _arrowThis1410, int _argc1404, V u_1328, V _a1407, V _a1408, V _a1409, V[] _rest1405) => {
return ((V)((1D - ((1D - ToNum(u_1328)) * (1D - ToNum(u_1328))))));
}, 1, "", true);
ei_66 = Fn((V _arrowThis1418, int _argc1411, V u_1417, V _a1414, V _a1415, V _a1416, V[] _rest1412) => {
return ((V)((ToNum(u_1417) * ToNum(u_1417))));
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
M_76 = Lit(ref _sh[129], _ln[129], ((V)(double.PositiveInfinity)), ((V)(double.PositiveInfinity)));
hxAt_77 = Fn((V _arrowThis1426, int _argc1419, V t_1425, V _a1422, V _a1423, V _a1424, V[] _rest1420) => {
IC[] _ic1429 = _ic;
double a_1427 = 0;
double ph_1428 = 0;
if (Truthy((GetC(api_139, "_still", ref _ic1429[306]) is var _t1430 && Truthy(_t1430) ? _t1430 : (Le(t_1425, GetC(M_76, "t1", ref _ic1429[307])) ? V.True : V.False)))) {
return ((V)(0D));
}
a_1427 = (AMP_73 * Min(1D, ((ToNum(t_1425) - ToNum(GetC(M_76, "t1", ref _ic1429[308]))) / 1500D)));
ph_1428 = (Le(t_1425, GetC(M_76, "t2", ref _ic1429[313])) ? (((ToNum(t_1425) - ToNum(GetC(M_76, "t1", ref _ic1429[309]))) / 1000D) * W1_74) : ((((ToNum(GetC(M_76, "t2", ref _ic1429[310])) - ToNum(GetC(M_76, "t1", ref _ic1429[311]))) / 1000D) * W1_74) + (((ToNum(t_1425) - ToNum(GetC(M_76, "t2", ref _ic1429[312]))) / 1000D) * W2_75)));
return ((V)((FdLibm.Sin(ph_1428) * a_1427)));
return default;
}, 1, "", true);
court_78 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[130], _ln[130], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_39).S(" ").V(H_40).End())), ((V)("yg-layer")), ((V)("none")), ((V)("overflow:visible"))));
InvokeC(GetC(bg_38, "parentNode", ref _ic1403[314]), "insertBefore", ref _mc1369[110], court_78, bg_38);
Call(drawCourt_79, V.Undef, court_78);
shG_80 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
hoopG_81 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
backG_82 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_81);
tgL_83 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_81);
slotB_84 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_81);
frontG_85 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_81);
slotH_86 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
{
V d_1431 = default;
d_1431 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_38);
SetC(d_1431, "innerHTML", ((V)(string.Concat((GOLD_ ? "<linearGradient id=\"hcPole\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#a8781e\"/><stop offset=\"0.45\" stop-color=\"#f6d677\"/><stop offset=\"1\" stop-color=\"#a8781e\"/></linearGradient>" : "<linearGradient id=\"hcPole\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#2c2c36\"/><stop offset=\"0.45\" stop-color=\"#6a6a7a\"/><stop offset=\"1\" stop-color=\"#2c2c36\"/></linearGradient>"), "<linearGradient id=\"hcPad\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#1f4fa8\"/><stop offset=\"0.45\" stop-color=\"#3f7fe0\"/><stop offset=\"1\" stop-color=\"#1f4fa8\"/></linearGradient>", "<linearGradient id=\"hcBoard\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.92\"/><stop offset=\"1\" stop-color=\"#d9ecf8\" stop-opacity=\"0.92\"/></linearGradient>"))), ref _ic1403[315]);
}
hx_87 = ((V)(0D));
netSw_88 = 0D;
netAt_89 = ((V)((-9D)));
lastHx_90 = V.Null;
posAt_95 = FnTup((V _arrowThis1440, int _argc1432, V S1_1438, V t_1439, V _a1436, V _a1437, V[] _rest1433) => {
IC[] _ic1446 = _ic;
V f_1441 = default;
double i_1442 = 0;
double u_1443 = 0;
V A_1444 = default;
V B_1445 = default;
f_1441 = Call(cl_18, V.Undef, ((V)((ToNum(t_1439) / DT_62))), ((V)(0D)), ((V)((ToNum(GetLen(GetC(S1_1438, "pos", ref _ic1446[316]))) - 1.001))));
i_1442 = System.Math.Floor(ToNum(f_1441));
u_1443 = (ToNum(f_1441) - i_1442);
A_1444 = GetIdx(GetC(S1_1438, "pos", ref _ic1446[317]), i_1442);
B_1445 = GetIdx(GetC(S1_1438, "pos", ref _ic1446[318]), (i_1442 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetI(A_1444, 0), GetI(B_1445, 0), ((V)(u_1443))), Call(lerp_19, V.Undef, GetI(A_1444, 1), GetI(B_1445, 1), ((V)(u_1443))), Call(lerp_19, V.Undef, GetI(A_1444, 2), GetI(B_1445, 2), ((V)(u_1443))));
return default;
}, 2, "", true);
me_96 = InvokeC(ctx_37, "creature", ref _mc1369[111], GetC(ctx_37, "playerKey", ref _ic1403[319]), Lit(ref _sh[131], _ln[131], ((V)(180D))));
f0_97 = CallT(P_56, V.Undef, ((V)(PX_58)), ((V)(0D)), ((V)((0.25 + FZ_57))));
InvokeC(me_96, "set", ref _mc1369[112], f0_97.Get(0), f0_97.Get(1), ((V)((1.12 * ToNum(f0_97.Get(2))))));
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
tg_113 = Lit(ref _sh[132], _ln[132], ((V)((-0.6))), ((V)(1D)), ((V)((-1D))), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)(0D)), ((V)(0D)));
TA_114 = 0.6;
TV_115 = Fn((V _arrowThis1453, int _argc1447, V _a1449, V _a1450, V _a1451, V _a1452, V[] _rest1448) => {
IC[] _ic1454 = _ic;
return ((V)((GeN(GetC(ctx_37, "score", ref _ic1454[321]), 50D) ? 0.8 : (LtN(GetC(M_76, "t1", ref _ic1454[320]), double.PositiveInfinity) ? 0.7 : 0.6))));
}, 0, "", true);
tgG_118 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[133], _ln[133], ((V)("hidden"))), tgL_83);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[134], _ln[134], ((V)(1.3)), ((V)(0.7)), ((V)(0.13)), ((V)("#3d1268")), ((V)(0.18))), tgG_118);
tRed_119 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tgG_118);
tGreen_120 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[135], _ln[135], ((V)("hidden"))), tgG_118);
InvokeC(Arr(Arr(tRed_119, ((V)("#e8332e"))), Arr(tGreen_120, ((V)("#2fbf5c")))), "forEach", ref _mc1369[114], Fn((V _arrowThis1466, int _argc1455, V _a1457, V _a1458, V _a1459, V _a1460, V[] _rest1456) => {
MC[] _mc1479 = _mc;
V g_1463 = default;
V red_1465 = default;
{ V _t1461 = ListOf(_a1457);
{ V _t1462 = GetIdx(_t1461, 0D);
g_1463 = _t1462; }
{ V _t1464 = GetIdx(_t1461, 1D);
red_1465 = _t1464; }
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[136], _ln[136], ((V)(1D)), red_1465, ((V)("#3d1268")), ((V)(0.14))), g_1463);
InvokeC(Arr(Arr(((V)(0.74)), ((V)("#ffffff"))), Arr(((V)(0.48)), red_1465), Arr(((V)(0.22)), ((V)("#ffffff"))), Arr(((V)(0.1)), red_1465)), "forEach", ref _mc1479[113], Fn((V _arrowThis1478, int _argc1467, V _a1469, V _a1470, V _a1471, V _a1472, V[] _rest1468) => {
V q_1475 = default;
V c_1477 = default;
{ V _t1473 = ListOf(_a1469);
{ V _t1474 = GetIdx(_t1473, 0D);
q_1475 = _t1474; }
{ V _t1476 = GetIdx(_t1473, 1D);
c_1477 = _t1476; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[137], _ln[137], q_1475, c_1477), g_1463);
}, 1, "", true));
return default;
}, 1, "", true));
SPOTS_127 = InvokeC(Arr(Arr(((V)(0D)), ((V)(D0_52))), Arr(((V)(32D)), ((V)(D0_52))), Arr(((V)(52D)), ((V)((D0_52 - 0.1)))), Arr(((V)(0D)), ((V)((D0_52 + 0.8)))), Arr(((V)((-52D))), ((V)((D0_52 - 0.1)))), Arr(((V)((-32D))), ((V)(D0_52)))), "map", ref _mc1369[115], FnTup((V _arrowThis1491, int _argc1480, V _a1482, V _a1483, V _a1484, V _a1485, V[] _rest1481) => {
V a_1488 = default;
V d_1490 = default;
{ V _t1486 = ListOf(_a1482);
{ V _t1487 = GetIdx(_t1486, 0D);
a_1488 = _t1487; }
{ V _t1489 = GetIdx(_t1486, 1D);
d_1490 = _t1489; }
}
return new Tup(((V)(((ToNum(a_1488) * System.Math.PI) / 180D))), d_1490);
}, 1, "", true));
moveMs_128 = Fn((V _arrowThis1498, int _argc1492, V a0_1280, V a1_1279, V _a1496, V _a1497, V[] _rest1493) => {
return ((V)(Round((700D + (((14D * System.Math.Abs((ToNum(a1_1279) - ToNum(a0_1280)))) * 180D) / System.Math.PI)))));
}, 2, "", true);
spot_129 = 0D;
atSpot_130 = 0D;
wantMove_131 = (false ? V.True : V.False);
mv_132 = V.Null;
api_139 = NewObj(19).Put("start", Fn((V _self1499, int _argc1500, V _a1502, V _a1503, V _a1504, V _a1505, V[] _rest1501) => {
MC[] _mc1516 = _mc;
IC[] _ic1517 = _ic;
if (_self1499.IsNullish) _self1499 = GlobalV;
Call(goSpot_136, V.Undef, ((V)(0D)));
if (!(Truthy(held_100))) {
held_100 = Call(mkBall_111, V.Undef);
}
InvokeC(balls_99, "forEach", ref _mc1516[118], Fn((V _arrowThis1513, int _argc1506, V b_1512, V _a1509, V _a1510, V _a1511, V[] _rest1507) => {
MC[] _mc1515 = _mc;
IC[] _ic1514 = _ic;
InvokeC(GetC(b_1512, "g", ref _ic1514[322]), "remove", ref _mc1515[116]);
InvokeC(GetC(b_1512, "sh", ref _ic1514[323]), "remove", ref _mc1515[117]);
return default;
}, 1, "", true));
balls_99 = Arr();
streak_102 = 0D;
fire_103 = 0D;
made_106 = 0D;
SetC(M_76, "t1", SetC(M_76, "t2", ((V)(double.PositiveInfinity)), ref _ic1517[324]), ref _ic1517[325]);
hx_87 = ((V)(0D));
lastHx_90 = V.Null;
thr_108 = V.Null;
SetC(tg_113, "u", ((V)((-0.6))), ref _ic1517[326]);
SetC(tg_113, "dir", ((V)(1D)), ref _ic1517[327]);
SetC(tg_113, "lt", ((V)((-1D))), ref _ic1517[328]);
SetC(tg_113, "ok", ((V)(0D)), ref _ic1517[329]);
SetC(tg_113, "tL", ((V)((-1D))), ref _ic1517[330]);
SetC(tg_113, "stop", ((V)(0D)), ref _ic1517[331]);
return default;
}, 0, "start", false)).Put("down", Fn((V _self1518, int _argc1519, V _a1521, V _a1522, V _a1523, V _a1524, V[] _rest1520) => {
IC[] _ic1525 = _ic;
if (_self1518.IsNullish) _self1518 = GlobalV;
if (Truthy((mv_132 is var _t1526 && Truthy(_t1526) ? _t1526 : (!(Truthy(GetC(ctx_37, "playing", ref _ic1525[332]))) ? V.True : V.False)))) {
return default;
}
Call(shoot_122, V.Undef);
return default;
}, 0, "down", false)).Put("key", Fn((V _self1527, int _argc1528, V k_1534, V dn_1535, V _a1532, V _a1533, V[] _rest1529) => {
IC[] _ic1537 = _ic;
if (_self1527.IsNullish) _self1527 = GlobalV;
if (Truthy((dn_1535 is var _t1536 && !Truthy(_t1536) ? _t1536 : ((SEqS(k_1534, " ") || SEqS(k_1534, "ArrowUp")) ? V.True : V.False)))) {
if (Truthy(GetC(ctx_37, "playing", ref _ic1537[333]))) {
Call(shoot_122, V.Undef);
}
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_shoot", Fn((V _arrowThis1544, int _argc1538, V _a1540, V _a1541, V _a1542, V _a1543, V[] _rest1539) => {
return Call(shoot_122, V.Undef);
}, 0, "_shoot", true)).Put("_tg", Fn((V _arrowThis1551, int _argc1545, V _a1547, V _a1548, V _a1549, V _a1550, V[] _rest1546) => {
IC[] _ic1552 = _ic;
return Lit(ref _sh[138], _ln[138], Add(hx_87, GetC(tg_113, "u", ref _ic1552[334])), GetC(tg_113, "u", ref _ic1552[335]), GetC(tg_113, "ok", ref _ic1552[336]), GetC(tg_113, "dir", ref _ic1552[337]));
}, 0, "_tg", true)).Put("_tgAt", Fn((V _arrowThis1560, int _argc1553, V u_1559, V _a1556, V _a1557, V _a1558, V[] _rest1554) => {
IC[] _ic1561 = _ic;
SetC(tg_113, "u", u_1559, ref _ic1561[338]);
return default;
}, 1, "_tgAt", true)).Put("_sim", Fn((V _arrowThis1569, int _argc1562, V d_1568, V _a1565, V _a1566, V _a1567, V[] _rest1563) => {
IC[] _ic1573 = _ic;
V tL_1570 = default;
V A1_1571 = default;
V S1_1572 = default;
tL_1570 = Add(tNow_107, ((V)(THROW_60)));
A1_1571 = Call(aimAt_94, V.Undef, d_1568, tL_1570);
S1_1572 = Call(sim_93, V.Undef, GetC(A1_1571, "v", ref _ic1573[339]), GetC(A1_1571, "ph", ref _ic1573[340]), tL_1570);
return Lit(ref _sh[139], _ln[139], GetC(S1_1572, "scored", ref _ic1573[341]), GetC(S1_1572, "swish", ref _ic1573[342]));
return default;
}, 1, "_sim", true)).Put("_balls", Fn((V _arrowThis1580, int _argc1574, V _a1576, V _a1577, V _a1578, V _a1579, V[] _rest1575) => {
MC[] _mc1590 = _mc;
return InvokeC(balls_99, "map", ref _mc1590[119], FnTup((V _arrowThis1588, int _argc1581, V b_1587, V _a1584, V _a1585, V _a1586, V[] _rest1582) => {
IC[] _ic1589 = _ic;
return new Tup(GetC(GetC(b_1587, "S", ref _ic1589[343]), "scored", ref _ic1589[344]), GetC(b_1587, "fired", ref _ic1589[345]));
}, 1, "", true));
}, 0, "_balls", true)).Put("_M", M_76).Put("_still", (false ? V.True : V.False)).Put("_ready", Fn((V _arrowThis1597, int _argc1591, V _a1593, V _a1594, V _a1595, V _a1596, V[] _rest1592) => {
return ((((!(!(Truthy(held_100))) && !(Truthy(thr_108))) && !(Truthy(mv_132))) && !(Truthy(wantMove_131))) ? V.True : V.False);
}, 0, "_ready", true)).Put("timeUp", Fn((V _self1598, int _argc1599, V _a1601, V _a1602, V _a1603, V _a1604, V[] _rest1600) => {
MC[] _mc1605 = _mc;
if (_self1598.IsNullish) _self1598 = GlobalV;
InvokeC(ctx_37, "finish", ref _mc1605[120], Lit(ref _sh[140], _ln[140], ((V)(JsStrBuf.Begin().N(made_106).S(" basket").S(((made_106 == 1D) ? "" : "s")).End()))));
return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1606, int _argc1607, V st_1613, V _a1610, V _a1611, V _a1612, V[] _rest1608) => {
if (_self1606.IsNullish) _self1606 = GlobalV;
if (GeN(st_1613, 2D)) {
cheerT_104 = tNow_107;
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self1614, int _argc1615, V _a1617, V _a1618, V _a1619, V _a1620, V[] _rest1616) => {
MC[] _mc1621 = _mc;
if (_self1614.IsNullish) _self1614 = GlobalV;
InvokeC(court_78, "remove", ref _mc1621[121]);
return default;
}, 0, "destroy", false)).Put("_spot", Fn((V _arrowThis1628, int _argc1622, V _a1624, V _a1625, V _a1626, V _a1627, V[] _rest1623) => {
IC[] _ic1629 = _ic;
return Lit(ref _sh[141], _ln[141], ((V)(spot_129)), ((V)(atSpot_130)), GetC(V_53, "a", ref _ic1629[346]), GetC(V_53, "d", ref _ic1629[347]), (!(!(Truthy(mv_132))) ? V.True : V.False), (Truthy(mv_132) ? GetC(mv_132, "ms", ref _ic1629[348]) : ((V)(0D))));
}, 0, "_spot", true)).Put("_goSpot", Fn((V _arrowThis1637, int _argc1630, V i_1636, V _a1633, V _a1634, V _a1635, V[] _rest1631) => {
return Call(goSpot_136, V.Undef, i_1636);
}, 1, "_goSpot", true)).Put("_walk", Fn((V _arrowThis1644, int _argc1638, V _a1640, V _a1641, V _a1642, V _a1643, V[] _rest1639) => {
if (!(Truthy(mv_132))) {
Call(startMove_134, V.Undef, tNow_107);
Call(stepMove_135, V.Undef, tNow_107);
}
return default;
}, 0, "_walk", true)).Put("_now", Fn((V _arrowThis1651, int _argc1645, V _a1647, V _a1648, V _a1649, V _a1650, V[] _rest1646) => {
return tNow_107;
}, 0, "_now", true)).Put("update", Fn((V _self1652, int _argc1653, V dt_1659, V t_1660, V _a1657, V _a1658, V[] _rest1654) => {
MC[] _mc1674 = _mc;
IC[] _ic1663 = _ic;
if (_self1652.IsNullish) _self1652 = GlobalV;
tNow_107 = t_1660;
hx_87 = Call(hxAt_77, V.Undef, t_1660);
Call(schedule_126, V.Undef);
if (Truthy(((((wantMove_131 is var _t1661 && !Truthy(_t1661) ? _t1661 : (!(Truthy(mv_132)) ? V.True : V.False)) is var _t1662 && !Truthy(_t1662) ? _t1662 : (!(Truthy(thr_108)) ? V.True : V.False)) is var _t1664 && !Truthy(_t1664) ? _t1664 : GetC(ctx_37, "playing", ref _ic1663[349])) is var _t1675 && !Truthy(_t1675) ? _t1675 : InvokeC(balls_99, "every", ref _mc1674[122], Fn((V _arrowThis1672, int _argc1665, V b_1671, V _a1668, V _a1669, V _a1670, V[] _rest1666) => {
IC[] _ic1673 = _ic;
return (Truthy(GetC(GetC(b_1671, "S", ref _ic1673[354]), "scored", ref _ic1673[355])) ? (Gt(((V)(((ToNum(t_1660) - ToNum(GetC(b_1671, "tl", ref _ic1673[350]))) / 1000D))), Add(GetC(GetC(b_1671, "S", ref _ic1673[351]), "tScore", ref _ic1673[352]), ((V)(0.45)))) ? V.True : V.False) : GetC(b_1671, "missed", ref _ic1673[353]));
}, 1, "", true))))) {
Call(startMove_134, V.Undef, t_1660);
}
Call(stepMove_135, V.Undef, t_1660);
if (Truthy(((((!(Truthy(held_100)) && !(Truthy(thr_108))) && GtN(t_1660, nextAt_101)) ? V.True : V.False) is var _t1676 && !Truthy(_t1676) ? _t1676 : GetC(ctx_37, "playing", ref _ic1663[356])))) {
held_100 = Call(mkBall_111, V.Undef);
SetC(held_100, "pop", ((V)(0D)), ref _ic1663[357]);
}
if (Truthy((held_100 is var _t1677 && !Truthy(_t1677) ? _t1677 : (!GetC(held_100, "pop", ref _ic1663[358]).IsNullish ? V.True : V.False)))) {
SetC(held_100, "pop", ((V)(Min(1D, ((ToNum(t_1660) - ToNum(GetC(held_100, "born", ref _ic1663[359]))) / 220D)))), ref _ic1663[360]);
if (GeN(GetC(held_100, "pop", ref _ic1663[361]), 1D)) {
SetC(held_100, "pop", V.Null, ref _ic1663[362]);
}
}
if (Truthy((thr_108 is var _t1678 && !Truthy(_t1678) ? _t1678 : (Ge(t_1660, GetC(thr_108, "tL", ref _ic1663[363])) ? V.True : V.False)))) {
Call(launch_123, V.Undef);
}
if (Truthy(held_100)) {
if (Truthy(thr_108)) {
V u_1679 = default;
double e_1680 = 0;
u_1679 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1660) - ToNum(GetC(thr_108, "t0", ref _ic1663[364]))) / Max(1D, (ToNum(GetC(thr_108, "tL", ref _ic1663[365])) - ToNum(GetC(thr_108, "t0", ref _ic1663[366]))))))), ((V)(0D)), ((V)(1D)));
e_1680 = H1681(ToNum(u_1679));
SetC(held_100, "x", Call(lerp_19, V.Undef, GetI(GetC(thr_108, "from", ref _ic1663[367]), 0), GetI(REL_68, 0), ((V)(e_1680))), ref _ic1663[368]);
SetC(held_100, "y", Call(lerp_19, V.Undef, GetI(GetC(thr_108, "from", ref _ic1663[369]), 1), GetI(REL_68, 1), ((V)(e_1680))), ref _ic1663[370]);
SetC(held_100, "z", Call(lerp_19, V.Undef, GetI(GetC(thr_108, "from", ref _ic1663[371]), 2), GetI(REL_68, 2), ((V)(e_1680))), ref _ic1663[372]);
} else {
V kk_1682 = default;
V pw_1683 = default;
kk_1682 = (GetC(held_100, "kk", ref _ic1663[373]) is var _t1684 && Truthy(_t1684) ? _t1684 : ((V)(0D)));
pw_1683 = Call(pawsAt_138, V.Undef);
if (Truthy(pw_1683)) {
SetC(held_100, "x", GetI(pw_1683, 0), ref _ic1663[374]);
SetC(held_100, "y", GetI(pw_1683, 1), ref _ic1663[375]);
SetC(held_100, "z", GetI(pw_1683, 2), ref _ic1663[376]);
} else {
SetC(held_100, "x", GetI(HOLD_67, 0), ref _ic1663[377]);
SetC(held_100, "y", ((V)(((ToNum(GetI(HOLD_67, 1)) - (0.22 * ToNum(kk_1682))) + ((FdLibm.Sin((ToNum(t_1660) / 400D)) * 0.012) * (1D - ToNum(kk_1682)))))), ref _ic1663[378]);
SetC(held_100, "z", ((V)((ToNum(GetI(HOLD_67, 2)) - (0.05 * ToNum(kk_1682))))), ref _ic1663[379]);
}
SetC(held_100, "fire", ((V)(((fire_103 > 0D) ? 1D : 0D))), ref _ic1663[380]);
}
}
{
foreach (V _k1685 in new JsIter(balls_99)) {
V b_1686 = default;
b_1686 = _k1685;
double tt_1687 = 0;
Tup p_1688 = default;
V behind_1689 = default;
V lay_1690 = default;
tt_1687 = ((ToNum(t_1660) - ToNum(GetC(b_1686, "tl", ref _ic1663[381]))) / 1000D);
p_1688 = CallT(posAt_95, V.Undef, GetC(b_1686, "S", ref _ic1663[382]), ((V)(tt_1687)));
SetC(b_1686, "x", p_1688.Get(0), ref _ic1663[383]);
SetC(b_1686, "y", p_1688.Get(1), ref _ic1663[384]);
SetC(b_1686, "z", p_1688.Get(2), ref _ic1663[385]);
SetC(b_1686, "spin", ((V)((tt_1687 * 9D))), ref _ic1663[386]);
while ((Lt(GetC(b_1686, "fired", ref _ic1663[387]), GetLen(GetC(GetC(b_1686, "S", ref _ic1663[388]), "ev", ref _ic1663[389]))) && LeN(GetI(GetK(GetC(GetC(b_1686, "S", ref _ic1663[390]), "ev", ref _ic1663[391]), GetC(b_1686, "fired", ref _ic1663[392])), 0), tt_1687))) {
V e_1691 = default;
e_1691 = GetI(GetIdx(GetC(GetC(b_1686, "S", ref _ic1663[393]), "ev", ref _ic1663[394]), IncM(b_1686, "fired", 1D, false)), 1);
if (SEqS(e_1691, "rim")) {
if (((ToNum(t_1660) - ToNum(clangAt_110)) > 120D)) {
InvokeC(SFX_21, "clang", ref _mc1674[123]);
clangAt_110 = t_1660;
}
} else {
if ((SEqS(e_1691, "board") || SEqS(e_1691, "ground"))) {
InvokeC(SFX_21, "thud", ref _mc1674[124]);
} else {
if (SEqS(e_1691, "basket")) {
Call(basket_124, V.Undef, b_1686);
}
}
}
}
if (((!(Truthy(GetC(GetC(b_1686, "S", ref _ic1663[395]), "scored", ref _ic1663[396]))) && !(Truthy(GetC(b_1686, "missed", ref _ic1663[397])))) && ((tt_1687 >= 2.2) || (GeN(GetC(GetC(b_1686, "S", ref _ic1663[398]), "tGround", ref _ic1663[399]), 0D) && Ge(((V)(tt_1687)), GetC(GetC(b_1686, "S", ref _ic1663[400]), "tGround", ref _ic1663[401])))))) {
SetC(b_1686, "missed", ((V)(1D)), ref _ic1663[402]);
Call(missed_125, V.Undef);
}
behind_1689 = ((GtN(CallT(toC_54, V.Undef, GetC(b_1686, "x", ref _ic1663[403]), GetC(b_1686, "z", ref _ic1663[404])).Get(1), (ToNum(CallT(toC_54, V.Undef, ((V)(0D)), ((V)(RZ_47))).Get(1)) - 0.3)) && LtN(GetC(b_1686, "y", ref _ic1663[405]), (RY_46 + 0.9))) ? V.True : V.False);
lay_1690 = (Truthy(behind_1689) ? slotB_84 : slotH_86);
if (!SEq(GetC(GetC(b_1686, "g", ref _ic1663[406]), "parentNode", ref _ic1663[407]), lay_1690)) {
InvokeC(lay_1690, "appendChild", ref _mc1674[125], GetC(b_1686, "g", ref _ic1663[408]));
}
if (Truthy(((GetC(b_1686, "fire", ref _ic1663[409]) is var _t1692 && !Truthy(_t1692) ? _t1692 : (LtN(InvokeC(GV("Math", ref _ic1663[410]), "random", ref _mc1674[126]), 0.5) ? V.True : V.False)) is var _t1693 && !Truthy(_t1693) ? _t1693 : ((tt_1687 < 1.2) ? V.True : V.False)))) {
Tup s_1694 = default;
s_1694 = CallT(P_56, V.Undef, GetC(b_1686, "x", ref _ic1663[411]), GetC(b_1686, "y", ref _ic1663[412]), GetC(b_1686, "z", ref _ic1663[413]));
Invoke(ctx_37, "burst", s_1694.Get(0), s_1694.Get(1), ((V)("spark")), ((V)(1D)), Lit(ref _sh[142], _ln[142], ((V)(30D)), ((V)(0.4)), ((V)((-40D))), ((V)("#ffb03a"))));
}
}
}
balls_99 = InvokeC(balls_99, "filter", ref _mc1674[129], Fn((V _arrowThis1702, int _argc1695, V b_1701, V _a1698, V _a1699, V _a1700, V[] _rest1696) => {
MC[] _mc1704 = _mc;
IC[] _ic1703 = _ic;
if ((((ToNum(t_1660) - ToNum(GetC(b_1701, "tl", ref _ic1703[414]))) / 1000D) > LIFE_63)) {
InvokeC(GetC(b_1701, "g", ref _ic1703[415]), "remove", ref _mc1704[127]);
InvokeC(GetC(b_1701, "sh", ref _ic1703[416]), "remove", ref _mc1704[128]);
return (false ? V.True : V.False);
}
return (true ? V.True : V.False);
return default;
}, 1, "", true));
Call(slideTarget_116, V.Undef, t_1660);
Call(judge_117, V.Undef, t_1660);
Call(drawTarget_121, V.Undef, t_1660);
Call(poseMe_137, V.Undef, t_1660);
Call(drawHoop_91, V.Undef, t_1660);
{
foreach (V _k1705 in new JsIter(new ArrBuilder().Add(held_100).Spread(balls_99).V)) {
V b_1706 = default;
b_1706 = _k1705;
if (Truthy(b_1706)) {
Call(drawBall_112, V.Undef, b_1706, t_1660);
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
